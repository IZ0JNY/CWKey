// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HfSunSdr.Dsp;
using HfSunSdr.Icom;

namespace HfSunSdr.App
{
    /// <summary>
    /// Icom IC-7610 con due cavi USB, tutto preso dalla radio:
    /// • presa [USB 1] (porta COM del driver Icom): CI-V per frequenza, modo, split, TX, velocità e pitch CW, macro CW (comando 17);
    ///   porta, velocità e indirizzo CI-V si trovano da soli;
    /// • presa [USB 2] (cavo USB 3.0, driver FTDI D3XX del «IC-7610 USB I/Q Package»): IQ a 1,92 MHz centrato sulla frequenza
    ///   del ricevitore Main (comando 1A 0B 01). Da qui arrivano lo skimmer (ridotto a 48/96/192 kHz) e l'audio del decodificatore.
    /// </summary>
    public sealed class IcomClient : Rig.IRadio
    {
        public const int IqInRate = 1_920_000;
        private static readonly int[] Bauds = { 115200, 19200, 9600, 57600, 38400, 4800 };

        private readonly string _portChoice;
        private readonly CancellationTokenSource _cts = new();
        private readonly object _txLock = new();
        private SerialPort? _port;
        private byte _addr = CiV.Ic7610;
        private Task? _loop, _iqLoop;
        private Ftd3xx? _usb;
        private volatile bool _iqOn;

        /// <summary>
        /// IC-7300 (un solo cavo USB, nessuna uscita I/Q): CI-V sulla porta COM, audio di ricezione dalla scheda audio USB
        /// della radio («USB Audio CODEC»), panorama dallo scope della radio (comando 27 00). Lo skimmer vede solo la banda
        /// dell'audio (circa 3 kHz, il filtro della radio).
        /// </summary>
        public bool Ic7300 { get; }

        public IcomClient(string port, bool ic7300 = false)
        {
            _portChoice = (port ?? "").Trim();
            Ic7300 = ic7300;
            if (ic7300) { Device = "IC-7300"; _addr = CiV.Ic7300; _scope.Row += OnScopeRow; }
            Status = Lang.T($"{M}: cerco la radio sulle porte USB", $"{M}: looking for the radio on the USB ports", $"{M}: buscando la radio en los puertos USB", $"{M} : recherche de la radio sur les ports USB", $"{M}: поиск трансивера на USB-портах", $"{M}: suche das Funkgerät an den USB-Ports");
        }

        public event Action<string>? Log;
        public event Action? StateChanged;
        public event Action<float[], int, int>? RxAudio;
        public event Action<float[], int, int, long>? IqData;
        public event Action<string>? CwMonitor;
        public event Action? CwQueueEmpty;
        /// <summary>Righe solo per il file di registro.</summary>
        public event Action<string>? Trace;
        /// <summary>Windows: manca il driver FTDI D3XX del «USB I/Q Package» di Icom (una volta per collegamento); il modello come argomento.</summary>
        public event Action<string>? IqDriverMissing;

        public string LinkName => "CI-V";
        public string Endpoint => _port != null ? $"{_port.PortName} {_port.BaudRate}" : (_portChoice.Length > 0 ? _portChoice : "auto");
        public string Status { get; private set; }
        private long _catSeenTick;
        private long _iqSeenTick;

        private static bool IsRecent(long tick)
        {
            long age = Environment.TickCount64 - tick;
            return tick > 0 && age >= 0 && age <= 3000;
        }

        public bool CatOnline =>
            _port != null &&
            IsRecent(System.Threading.Interlocked.Read(ref _catSeenTick));

        public bool IqOnline =>
            _usb != null && IqActive &&
            IsRecent(System.Threading.Interlocked.Read(ref _iqSeenTick));

        public bool Connected => _port != null || _usb != null;
        public bool Ready => FreqA > 0;
        /// <summary>Il modello, dall'indirizzo CI-V che risponde o dal nome della presa IQ: IC-7610 (98h) o IC-7760 (B2h).</summary>
        public string Device { get; private set; } = "IC-7610/IC-7760";
        private string M => Device;
        /// <summary>Presa del cavo CI-V: [USB 1] sull'IC-7610, [USB B] sul controller dell'IC-7760.</summary>
        private string CatSocket => Ic7300 ? "[USB]" : Device switch { "IC-7610" => "[USB 1]", "IC-7760" => "[USB B]", _ => "[USB 1]/[USB B]" };
        /// <summary>Presa IQ (USB 3.0): [USB 2] sull'IC-7610, [USB] del deck RF sull'IC-7760.</summary>
        private string IqSocket => Device switch { "IC-7610" => "[USB 2]", "IC-7760" => "[USB] RF deck", _ => "[USB 2]/[USB] RF deck" };
        /// <summary>Indirizzo CI-V per i comandi sulla presa IQ (fisso: 98h IC-7610, B2h IC-7760).</summary>
        private byte _iqAddr = CiV.Ic7610;
        public long FreqA { get; private set; }
        public long FreqB { get; private set; }
        public string Modulation { get; private set; } = "";
        public bool Trx { get; private set; }
        public bool Split { get; private set; }
        public bool DualWatch { get; private set; }
        private volatile int _dualWatchPending = -1;
        public bool Xit => false;
        public bool IsCw => Modulation is "cw" or "cwr";
        public bool IsCwLower => Modulation == "cwr";
        public int CwMacrosSpeed { get; private set; }

        private sealed record KeyerSpeedState(int Wpm, long Seen);

        private volatile KeyerSpeedState? _keyerSpeedState;

        public (int Wpm, long Seen)? KeyerSpeedReport
        {
            get
            {
                var state = _keyerSpeedState;

                if (!Is7760 || !CatOnline || state == null)
                    return null;

                long age = Environment.TickCount64 - state.Seen;

                return age >= 0 && age <= 3500
                    ? (state.Wpm, state.Seen) : null;
            }
        }
        public int CwMacrosDelay { get; private set; } = -1;
        public int CwPitchHz { get; private set; }
        private sealed record ModeFilterState(
            byte Mode, byte Data, byte Filter, long Seen);

        private volatile ModeFilterState? _mainMfState;
        private volatile ModeFilterState? _subMfState;

        public string MainModeFilter { get; private set; } = "";
        public string SubModeFilter { get; private set; } = "";

        public bool RxFilterKnown => false;
        public int RxFilterLo => 0;
        public int RxFilterHi => 0;
        public float RxDbm => float.NaN;
        /// <summary>IQ dalla presa [USB 2] in arrivo.</summary>
        public bool IqActive { get; private set; }
        public int IqWanted { get; set; }

        public void Start()
        {
            _loop ??= Task.Run(CatLoopAsync);
            if (Ic7300) StartSound();
            else _iqLoop ??= Task.Run(IqLoop);
        }

        private void Write(string s) { try { Log?.Invoke(s); } catch { } }
        private void Changed() { try { StateChanged?.Invoke(); } catch { } }

        // ================================================================ CI-V sulla porta COM

        private async Task CatLoopAsync()
        {
            var ct = _cts.Token;
            string lastErr = "";
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    var found = await FindPortAsync(ct);
                    if (found == null)
                    {
                        string msg = _portChoice.Length > 0
                            ? Lang.T($"{M} non risponde su {_portChoice}", $"{M} does not answer on {_portChoice}", $"{M} no responde en {_portChoice}", $"{M} ne répond pas sur {_portChoice}", $"{M} не отвечает на {_portChoice}", $"{M} antwortet nicht auf {_portChoice}")
                            : Lang.T($"{M} non trovato sulle porte COM (cavo USB sulla presa {CatSocket}, driver Icom installato?)", $"{M} not found on the COM ports (USB cable on the {CatSocket} socket, Icom driver installed?)", $"{M} no encontrada en los puertos COM (¿cable USB en la toma {CatSocket}, controlador Icom instalado?)", $"{M} introuvable sur les ports COM (câble USB sur la prise {CatSocket}, pilote Icom installé ?)", $"{M} не найден на COM-портах (USB-кабель в разъёме {CatSocket}, драйвер Icom установлен?)", $"{M} an den COM-Ports nicht gefunden (USB-Kabel an Buchse {CatSocket}, Icom-Treiber installiert?)");
                        if (_usb == null) Status = msg;
                        if (msg != lastErr) { lastErr = msg; Write(msg); }
                        Changed();
                        await Task.Delay(3000, ct);
                        continue;
                    }
                    if (Is7760)
                    {
                        _xfcRequested = false;
                        _xfcActive = true;
                    }
                    System.Threading.Interlocked.Exchange(ref _catSeenTick, 0);
                    _port = found;
                    lastErr = "";
                    Status = Lang.T($"{M} collegato su {found.PortName} ({found.BaudRate} baud, CI-V {_addr:X2}h)", $"{M} connected on {found.PortName} ({found.BaudRate} baud, CI-V {_addr:X2}h)", $"{M} conectada en {found.PortName} ({found.BaudRate} baudios, CI-V {_addr:X2}h)", $"{M} connectée sur {found.PortName} ({found.BaudRate} bauds, CI-V {_addr:X2}h)", $"{M} подключён на {found.PortName} ({found.BaudRate} бод, CI-V {_addr:X2}h)", $"{M} verbunden an {found.PortName} ({found.BaudRate} Baud, CI-V {_addr:X2}h)");
                    Write(Status);
                    Changed();
                    await RunPortAsync(found, ct);
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex)
                {
                    string msg = Lang.T($"{M}: {ex.Message}", $"{M}: {ex.Message}", $"{M}: {ex.Message}", $"{M} : {ex.Message}", $"{M}: {ex.Message}", $"{M}: {ex.Message}");
                    if (msg != lastErr) { lastErr = msg; Write(msg); }
                }
                if (Is7760)
                {
                    _xfcRequested = false;
                    _xfcActive = true;
                    Send(0x1C, 0x02, 0x00);
                }
                var p = _port;
                _ = StopCwAsync();
                _port = null;
                try { p?.Close(); p?.Dispose(); } catch { }
                if (_usb == null) { FreqA = 0; }
                Changed();
                try { await Task.Delay(2000, ct); } catch { break; }
            }
        }

        /// <summary>Prova le porte (o quella scelta) e le velocità: la prima dove l'IC-7610 risponde alla lettura della frequenza.</summary>
        private async Task<SerialPort?> FindPortAsync(CancellationToken ct)
        {
            var ports = _portChoice.Length > 0 ? new[] { _portChoice } : CatSerial.Ports();
            foreach (var name in ports)
                foreach (int baud in Bauds)
                {
                    ct.ThrowIfCancellationRequested();
                    SerialPort? sp = null;
                    try
                    {
                        sp = new SerialPort(name, baud, Parity.None, 8, StopBits.One) { Handshake = Handshake.None, DtrEnable = false, RtsEnable = false, ReadTimeout = 50, WriteTimeout = 500 };
                        try { sp.Open(); }
                        catch (Exception ex)
                        {
                            // occupata o inesistente: inutile riprovarla alle altre velocità
                            Trace?.Invoke($"{M}: {name}: {ex.Message}");
                            try { sp.Dispose(); } catch { }
                            break;
                        }
                        sp.DiscardInBuffer();
                        // lettura della frequenza agli indirizzi di fabbrica (98h IC-7610, B2h IC-7760) e domanda generale (00h):
                        // la radio è trovata solo quando risponde davvero con la frequenza. Un «FA» (comando rifiutato) non basta:
                        // con l'IC-7760 sulla porta COM può rispondere FA un altro indirizzo (A4h nel registro di IZ0JNY).
                        // una domanda alla volta, aspettando la risposta: con più comandi di fila l'IC-7610 di IK5ZUL perdeva
                        // la risposta alla frequenza (rispondeva solo all'ultimo, l'ID 19) e la porta veniva scartata
                        var parser = new CiV.Parser();
                        var others = new List<byte>();
                        var seen = new List<string>();
                        _idAddr = null;
                        sp.Write(CiV.Frame(Ic7300 ? CiV.Ic7300 : CiV.Ic7610, 0x03), 0, 6);
                        byte? found = Listen(sp, parser, 350, others, seen);
                        if (found == null && Ic7300)
                        {
                            sp.Write(CiV.Frame(CiV.Ic7300Mk2, 0x03), 0, 6);
                            found = Listen(sp, parser, 350, others, seen);
                        }
                        if (found == null && !Ic7300) { sp.Write(CiV.Frame(CiV.Ic7760, 0x03), 0, 6); found = Listen(sp, parser, 350, others, seen); }
                        if (found == null) { sp.Write(CiV.Frame(0x00, 0x19, 0x00), 0, 7); found = Listen(sp, parser, 350, others, seen); }
                                                // un indirizzo che ha detto il suo ID (19) o ha risposto FA: gli si chiede la frequenza
                        if (found == null)
                            foreach (var a in others.Distinct().ToList())
                            {
                                if (a == 0x00 || a == CiV.Pc) continue;
                                for (int k = 0; k < 2 && found == null; k++)
                                {
                                    sp.Write(CiV.Frame(a, 0x03), 0, 6);
                                    found = Listen(sp, parser, 500, null, seen);
                                }
                                if (found != null) break;
                            }
                        // la radio ha detto il suo indirizzo con l'ID (19 00 xx): è una risposta vera, non un FA; la frequenza arriverà poi
                        if (found == null && _idAddr is byte id && (Ic7300 ? (id == CiV.Ic7300 || id == CiV.Ic7300Mk2) : id == CiV.Ic7610 || id == CiV.Ic7760))
                        {
                            Trace?.Invoke($"{M}: su {name} la radio dice il suo indirizzo {id:X2}h (ID) ma non ha risposto alla frequenza: la uso lo stesso");
                            found = id;
                        }
                        _idAddr = null;
                        if (seen.Count > 0) Trace?.Invoke($"{M}: {name} {baud} baud, risposte: {string.Join(" | ", seen.Take(8))}");
                        if (found is byte addr)
                        {
                            _addr = addr; _subSel = false; _mainKnown = false; _txKnown = false;
                            System.Threading.Interlocked.Exchange(ref _txSeenTick, 0);
                            System.Threading.Interlocked.Exchange(ref _selectionSeenTick, 0);
                            _mainMfState = null;
                            _subMfState = null;
                            MainModeFilter = "";
                            SubModeFilter = "";
                            if (Ic7300)
                                Device = _addr == CiV.Ic7300Mk2 ? "IC-7300 MkII" : "IC-7300";
                            else
                                Device = CiV.ModelName(_addr, Device);
                            Trace?.Invoke($"{M} trovato su {name} a {baud} baud, indirizzo {_addr:X2}h");
                            sp.ReadTimeout = 200;
                            return sp;
                        }
                        if (seen.Count > 0) Trace?.Invoke($"{M}: su {name} nessuna risposta con la frequenza (solo comandi rifiutati), provo oltre");
                    }
                    catch (Exception ex) { Trace?.Invoke($"{M}: {name} {baud}: {ex.Message}"); }
                    try { sp?.Close(); sp?.Dispose(); } catch { }
                    await Task.Yield();
                }
            return null;
        }

        /// <summary>
        /// Ascolta per <paramref name="ms"/> ms: restituisce l'indirizzo di chi risponde con la frequenza (comando 03, 5 byte).
        /// Gli indirizzi che rispondono in altro modo (ID con 19, FA) finiscono in <paramref name="others"/>.
        /// </summary>
        [ThreadStatic] private static byte? _idAddr;
        private static byte? Listen(SerialPort sp, CiV.Parser parser, int ms, List<byte>? others, List<string> seen)
        {
            var buf = new byte[256];
            var until = DateTime.UtcNow.AddMilliseconds(ms);
            while (DateTime.UtcNow < until)
            {
                int n = 0;
                try { n = sp.Read(buf, 0, buf.Length); } catch (TimeoutException) { }
                if (n <= 0) continue;
                foreach (var f in parser.Feed(buf.AsSpan(0, n)))
                {
                    if (f.From == CiV.Pc) continue;          // eco dei nostri comandi
                    if (seen.Count < 16) seen.Add(f.ToString());
                    if (f.To != CiV.Pc && f.To != 0x00) continue;
                    if ((f.Cmd == 0x03 || f.Cmd == 0x00) && f.Data.Length >= 5 && CiV.BcdFreq(f.Data.AsSpan(0, 5)) > 0) return f.From;
                    if (others != null)
                    {
                        if (f.Cmd == 0x19 && f.Data.Length >= 2) { others.Add(f.Data[1]); if (f.From == f.Data[1]) _idAddr = f.Data[1]; }
                        others.Add(f.From);
                    }
                }
            }
            return null;
        }

        private async Task RunPortAsync(SerialPort sp, CancellationToken ct)
        {
            var parser = new CiV.Parser();
            var reader = Task.Run(() =>
            {
                var buf = new byte[512];
                while (!ct.IsCancellationRequested && sp.IsOpen)
                {
                    int n;
                    try { n = sp.Read(buf, 0, buf.Length); }
                    catch (TimeoutException) { continue; }
                    catch { break; }
                    if (n <= 0) continue;
                    foreach (var f in parser.Feed(buf.AsSpan(0, n)))
                    {
                        if (f.From == _addr &&
                            (f.To == CiV.Pc || f.To == 0x00))
                            System.Threading.Interlocked.Exchange(
                                ref _catSeenTick, Environment.TickCount64);

                        OnFrame(f);
                    }
                }
            }, ct);
            if (Is7760)
            {
                Send(0x1C, 0x02, 0x00);
                Send(0x1C, 0x02);
            }
            _keyerSpeedState = null;

            Send(0x14, 0x09);   // pitch CW
            Send(0x14, 0x0C);   // velocità del keyer
            bool scope = Ic7300 && sp.BaudRate >= 57600;
            if (Ic7300)
            {
                if (scope) { Send(0x27, 0x10, 0x01); Send(0x27, 0x11, 0x01); Trace?.Invoke($"{M}: scope via CI-V acceso a {sp.BaudRate} baud"); }
                else Write(Lang.T($"{M}: per il panorama metti nella radio MENU › SET › Connectors › CI-V › «CI-V USB Port» = «Unlink from [REMOTE]» e «CI-V USB Baud Rate» = 115200 (adesso {sp.BaudRate} baud)",
                                  $"{M}: for the panorama set in the radio MENU › SET › Connectors › CI-V › \"CI-V USB Port\" = Unlink from [REMOTE] and \"CI-V USB Baud Rate\" = 115200 (now {sp.BaudRate} baud)",
                                  $"{M}: para el panorama pon en la radio MENU › SET › Connectors › CI-V › «CI-V USB Port» = Unlink from [REMOTE] y «CI-V USB Baud Rate» = 115200 (ahora {sp.BaudRate} baudios)",
                                  $"{M} : pour le panorama réglez dans la radio MENU › SET › Connectors › CI-V › «CI-V USB Port» = Unlink from [REMOTE] et «CI-V USB Baud Rate» = 115200 (actuellement {sp.BaudRate} bauds)",
                                  $"{M}: для панорамы установите в трансивере MENU › SET › Connectors › CI-V › «CI-V USB Port» = Unlink from [REMOTE] и «CI-V USB Baud Rate» = 115200 (сейчас {sp.BaudRate} бод)",
                                  $"{M}: für das Panorama im Funkgerät MENU › SET › Connectors › CI-V › «CI-V USB Port» = Unlink from [REMOTE] und «CI-V USB Baud Rate» = 115200 einstellen (jetzt {sp.BaudRate} Baud)"));
            }
            bool catWasOnline = false;
            int tick = 0;
            DateTime lastAnswer = DateTime.UtcNow;
            _lastRx = DateTime.UtcNow;
            while (!ct.IsCancellationRequested && !reader.IsCompleted)
            {
                // IC-7760: la riga verde è sempre la banda Main (25 00), anche quando sulla radio è selezionato il Sub
                Send(0x03); if (Is7760) Send(0x25, 0x00);
                if (!Ic7300) Send(0x07, 0xD2);
                if (Is7760 && !Trx && tick % 4 == 0) Send(0x07, 0xC2);
                if (Is7760 && tick % 4 == 0)
                {
                    if (!_xfcRequested && _xfcActive)
                        Send(0x1C, 0x02, 0x00);

                    Send(0x1C, 0x02);
                }
                if (tick % 4 == 0) { Send(0x04); if (Is7760) { Send(0x26, 0x00); Send(0x26, 0x01); } Send(0x0F); Send(0x25, 0x01); if (Split || Is7760) Send(0x1C, 0x03); }
                if (tick % 4 == 0 || (Is7760 && Trx))
                    Send(0x1C, 0x00);
                if (Is7760 && !Trx && tick % 4 == 0)
                    Send(0x14, 0x0C);

                if (tick % 20 == 0)
                {
                    if (!Is7760) Send(0x14, 0x0C);
                    Send(0x14, 0x09);
                    if (scope) Send(0x27, 0x11, 0x01);
                }
                tick++;
                await Task.Delay(250, ct);

                bool catNowOnline = CatOnline;

                if (catWasOnline && !catNowOnline)
                {
                    _keyerSpeedState = null;

                    await StopCwAsync();
                    Trace?.Invoke("CAT OFF: CW queue cancelled");
                    Changed();
                }

                catWasOnline = catNowOnline;
                if ((DateTime.UtcNow - _lastRx).TotalSeconds > 6) throw new Exception(Lang.T("la radio non risponde più sulla porta COM", "the radio stopped answering on the COM port", "la radio ha dejado de responder en el puerto COM", "la radio ne répond plus sur le port COM", "трансивер перестал отвечать на COM-порту", "das Funkgerät antwortet nicht mehr am COM-Port"));
            }
        }

        private DateTime _lastRx;
        private DateTime _lastSend;
        private long _txHz, _subHz;
        private bool _txKnown;
        private bool _subSel, _mainKnown;
        private long _aBefore;
        private DateTime _aChangedAt;
        private bool Is7760 => _addr == CiV.Ic7760;
        private DateTime _ngLogged = DateTime.MinValue;
        private int _ngCount;
        private string _lastCmd = "";

        private void Send(byte cmd, params byte[] data)
        {
            var sp = _port;
            if (sp == null) return;
            var f = CiV.Frame(_addr, cmd, data);
            _lastCmd = BitConverter.ToString(f).Replace('-', ' ');
            lock (_txLock)
            {
                // un comando ogni 20 ms: comandi attaccati possono far perdere le risposte (IC-7610 di IK5ZUL)
                var wait = 20 - (DateTime.UtcNow - _lastSend).TotalMilliseconds;
                if (wait > 0) Thread.Sleep((int)Math.Ceiling(wait));
                try { sp.Write(f, 0, f.Length); } catch { }
                _lastSend = DateTime.UtcNow;
            }
        }

        private void OnFrame(CivFrame f)
        {
            if (f.From == CiV.Pc) return;                   // eco dei nostri comandi
            if (f.To != CiV.Pc && f.To != 0x00) return;
            // solo la radio trovata: altri indirizzi sulla stessa porta (l'A4h che risponde FA con l'IC-7760) si ignorano
            if (_port != null && f.From != _addr) return;
            // un «FA» non vuol dire che la radio ci ascolta: se arrivano solo FA, dopo 6 s si cerca di nuovo la radio
            if (f.Cmd != CiV.Ng) _lastRx = DateTime.UtcNow;
            bool changed = false;
            switch (f.Cmd)
            {
                case 0x07:
                    if (f.Sub == 0xC2 && f.Data.Length >= 2 && f.Data[1] <= 1)
                    {
                        bool dual = f.Data[1] == 1;
                        if (dual != DualWatch)
                        {
                            DualWatch = dual;
                            changed = true;
                        }
                        if (_dualWatchPending == (dual ? 1 : 0))
                            _dualWatchPending = -1;
                    }
                    // 07 D2: banda selezionata sulla radio (00 Main, 01 Sub)
                    if (f.Sub == 0xD2 && f.Data.Length >= 2 && f.Data[1] <= 1)
                    {
                        bool sub = f.Data[1] == 1;
                        System.Threading.Interlocked.Exchange(ref _selectionSeenTick, Environment.TickCount64);
                        if (sub != _subSel)
                        {
                            _subSel = sub; Trace?.Invoke($"{M}: selezionata la banda {(sub ? "Sub" : "Main")}");
                            // la radio manda subito la frequenza del Sub come frequenza di lavoro: se è appena arrivata, si torna al Main
                            if (sub && !Is7760 && _aBefore > 0 && (DateTime.UtcNow - _aChangedAt).TotalSeconds < 1.5) { FreqA = _aBefore; changed = true; }
                        }
                    }
                    break;
                case 0x00:
                case 0x03:
                    // la frequenza «di lavoro» è quella della banda selezionata: con il Sub selezionato non è il VFO A (Main)
                    if (_subSel || Is7760 && _mainKnown) break;
                    if (f.Data.Length >= 5) { long hz = CiV.BcdFreq(f.Data.AsSpan(0, 5)); if (hz > 0 && hz != FreqA) { _aBefore = FreqA; _aChangedAt = DateTime.UtcNow; FreqA = hz; changed = true; } }
                    break;
                case 0x01:
                case 0x04:
                    if (f.Data.Length >= 1) { string m = CiV.ModeName(f.Data[0]); if (m.Length > 0 && m != Modulation) { Modulation = m; changed = true; } }
                    break;
                case 0x0F:
                    if (f.Data.Length >= 1 && f.Data[0] <= 1)
                    {
                        bool s = f.Data[0] == 1;
                        if (s != Split)
                        {
                            Split = s; changed = true;
                            Trace?.Invoke($"{M}: split {(s ? "acceso" : "spento")}");
                            if (s) { _txKnown = false; Send(0x1C, 0x03); }
                        }
                    }
                    break;
                case 0x1C:
                    if (f.Sub == 0x00 && f.Data.Length >= 2) { bool t = f.Data[1] == 1; if (t != Trx) { Trx = t; changed = true; } }
                    else if (f.Sub == 0x02 && f.Data.Length >= 2)
                    {
                        _xfcActive = f.Data[1] == 1;
                        changed = true;
                    }
                    else if (f.Sub == 0x03 && f.Data.Length >= 6)
                    {
                        // frequenza di trasmissione: in split è la riga rossa, qualunque sia la banda o il VFO che la radio usa per trasmettere
                        long hz = CiV.BcdFreq(f.Data.AsSpan(1, 5));
                        if (hz > 0)
                        {
                            if (!_txKnown || hz != _txHz) Trace?.Invoke($"{M}: split, TX su {hz} Hz (1C 03); banda Sub (25 01) {_subHz} Hz");
                            _txHz = hz; _txKnown = true;
                            System.Threading.Interlocked.Exchange(ref _txSeenTick, Environment.TickCount64);
                            if (Split && hz != FreqB) { FreqB = hz; changed = true; }
                        }
                    }
                    break;
                case 0x14:
                    if (f.Data.Length >= 3)
                    {
                        int v = CiV.LevelValue(f.Data.AsSpan(1, 2));
                        if (v < 0) break;
                        if (f.Sub == 0x0C)
                        {
                            if (v > 255) break;

                            int w = CiV.LevelToWpm(v);

                            if (Is7760)
                                _keyerSpeedState = new KeyerSpeedState(
                                    w, Environment.TickCount64);

                            if (w != CwMacrosSpeed)
                            {
                                CwMacrosSpeed = w;
                                changed = true;
                            }
                        }
                        else if (f.Sub == 0x09) { int p = CiV.LevelToPitch(v); if (p != CwPitchHz) { CwPitchHz = p; changed = true; } }
                    }
                    break;
                case 0x26:
                    if (Is7760 && f.Data.Length >= 4
                        && f.Data[0] <= 1
                        && f.Data[3] >= 1
                        && f.Data[3] <= 3)
                    {
                        string mf = CiV.ModeName(f.Data[1]).ToUpperInvariant();
                        if (mf.Length == 0) break;
                        if (f.Data[2] >= 1 && f.Data[2] <= 3)
                            mf += $"-D{f.Data[2]}";
                        mf += $" FIL{f.Data[3]}";

                        var mfState = new ModeFilterState(
                            f.Data[1],
                            f.Data[2],
                            f.Data[3],
                            Environment.TickCount64);

                        if (f.Data[0] == 0)
                            _mainMfState = mfState;
                        else
                            _subMfState = mfState;

                        if (f.Data[0] == 0)
                        {
                            if (MainModeFilter != mf)
                            {
                                MainModeFilter = mf;
                                changed = true;
                            }
                        }
                        else
                        {
                            if (SubModeFilter != mf)
                            {
                                SubModeFilter = mf;
                                changed = true;
                            }
                        }
                    }
                    break;
                case 0x25:
                    if (f.Data.Length >= 6)
                    {
                        long hz = CiV.BcdFreq(f.Data.AsSpan(1, 5));
                        if (hz > 0)
                        {
                            if (f.Data[0] == 0x01)
                            {
                                _subHz = hz;
                                // se la radio dice la frequenza di trasmissione (1C 03), in split vale quella
                                if (!(Split && _txKnown) && hz != FreqB) { FreqB = hz; changed = true; }
                            }
                            else if (f.Data[0] == 0x00)
                            {
                                if (Is7760) _mainKnown = true;
                                if (hz != FreqA) { FreqA = hz; changed = true; }
                            }
                        }
                    }
                    break;
                case 0x27:
                    if (Ic7300 && f.Sub == 0x00 && f.Data.Length > 1) _scope.Feed(f.Data.AsSpan(1));
                    break;
                case CiV.Ng:
                    _ngCount++;
                    if ((DateTime.UtcNow - _ngLogged).TotalSeconds >= 10)
                    {
                        Trace?.Invoke($"{M}: comando rifiutato (FA) da {f.From:X2}h, {_ngCount} volte; ultimo comando {_lastCmd}");
                        _ngLogged = DateTime.UtcNow; _ngCount = 0;
                    }
                    break;
            }
            if (changed) Changed();
        }

        public Task<bool> TuneDxClusterAsync(long hz)
        {
            lock (_cwLock)
            {
                if (!Is7760 || !CatOnline || !Ready ||
                    _port == null || Trx || XfcBusy ||
                    Xit || Split || DualWatch ||
                    SubIqRequested || SubIqActive ||
                    SubSelected != false ||
                    !_mainKnown || !_txKnown ||
                    (RemotePaddleTxBlocked || _cwEnd > DateTime.UtcNow) ||
                    !IsRecent(System.Threading.Interlocked.Read(
                        ref _txSeenTick)) ||
                    hz < 1000000 || hz > 60000000)
                {
                    Trace?.Invoke("DX CLUSTER: tuning blocked");
                    return Task.FromResult(false);
                }

                var d = new byte[6];
                d[0] = 0x00;

                Array.Copy(CiV.FreqBcd(hz), 0, d, 1, 5);

                Send(0x25, d);
                Send(0x25, 0x00);

                return Task.FromResult(true);
            }
        }

        public Task<bool> SetFreqAAsync(long hz)
        {
            if (!CatOnline) return Task.FromResult(false);

            if (hz <= 0) return Task.FromResult(false);
            if (Is7760) { var d = new byte[6]; d[0] = 0x00; Array.Copy(CiV.FreqBcd(hz), 0, d, 1, 5); Send(0x25, d); }   // banda Main
            else Send(0x05, CiV.FreqBcd(hz));
            FreqA = hz;
            return Task.FromResult(_port != null);
        }

        /// <summary>Frequenza di trasmissione in split: il VFO non selezionato (comando 25 01).</summary>
        public Task<bool> SetFreqBAsync(long hz)
        {
            if (!CatOnline) return Task.FromResult(false);

            if (hz <= 0) return Task.FromResult(false);
            var d = new byte[6]; d[0] = 0x01; Array.Copy(CiV.FreqBcd(hz), 0, d, 1, 5);
            Send(0x25, d);
            FreqB = hz;
            return Task.FromResult(_port != null);
        }

        private static readonly bool SubIqRxTestOnly = false;
        private long _txSeenTick;
        private long _selectionSeenTick;

        public bool? SubSelected
        {
            get
            {
                long seen = System.Threading.Interlocked.Read(
                    ref _selectionSeenTick);
                long age = Environment.TickCount64 - seen;

                if (!Is7760 || !CatOnline ||
                    seen <= 0 || age < 0 || age > 2000)
                    return null;

                return _subSel;
            }
        }

                public Task<bool> TuneWheelAsync(bool sub, long deltaHz)
        {
            lock (_cwLock)
            {
                string? blocked = null;

                if (!Is7760) blocked = "Not IC-7760";
                else if (!CatOnline) blocked = "CAT offline";
                else if (!Ready) blocked = "Not ready";
                else if (Trx) blocked = "TX active";
                else if (XfcBusy) blocked = "XFC busy";
                else if (Xit) blocked = "XIT active";
                else if ((RemotePaddleTxBlocked || _cwEnd > DateTime.UtcNow)) blocked = "CW tail";
                else if (SubSelected == null) blocked = "SUB selection unknown";
                else if (!_mainKnown) blocked = "MAIN frequency unknown";
                else if (!_txKnown) blocked = "TX frequency unknown";
                else if (SubIqRequested != SubIqActive) blocked = "SUB IQ transition";
                else if (deltaHz == 0 || deltaHz < -60000000L || deltaHz > 60000000L) blocked = "Invalid delta";

                if (blocked != null)
                {
                    Trace?.Invoke(
                        $"WHEEL BLOCK: {blocked} | SPLIT={Split} SUB={sub} " +
                        $"Selected={SubSelected} DualWatch={DualWatch} " +
                        $"FreqB={FreqB} TX={Trx} XIT={Xit} " +
                        $"TXKnown={_txKnown} MAINKnown={_mainKnown}");

                    return Task.FromResult(false);
                }

                if (SubIqActive)
                {
                    long hz = SubRxHz + deltaHz;

                    if (!sub || hz <= 0 || hz > 60000000L || hz == FreqA)
                    {
                        Trace?.Invoke("WHEEL BLOCK: SUB IQ target invalid");
                        return Task.FromResult(false);
                    }

                    return SetSubRxFreqAsync(hz);
                }

                if (Split)
                {
                    if (SubSelected != sub)
                        blocked = "VFO selection mismatch";
                    else if (DualWatch)
                        blocked = "DualWatch active";
                    else if (FreqB <= 0)
                        blocked = "TX frequency invalid";
                }
                else
                {
                    if (!IsRecent(System.Threading.Interlocked.Read(ref _txSeenTick)))
                        blocked = "TX information stale";
                    else if (SubSelected != sub)
                        blocked = "VFO selection mismatch";
                }

                if (blocked != null)
                {
                    Trace?.Invoke(
                        $"WHEEL BLOCK: {blocked} | SPLIT={Split} " +
                        $"SUB={sub} Selected={SubSelected} " +
                        $"DualWatch={DualWatch} FreqB={FreqB}");

                    return Task.FromResult(false);
                }

                long current = sub ? SubRxHz : FreqA;
                long target = current + deltaHz;

                if (current <= 0 || target <= 0 || target > 60000000)
                {
                    Trace?.Invoke(
                        $"WHEEL BLOCK: Frequency range | current={current} target={target}");

                    return Task.FromResult(false);
                }

                var d = new byte[6];
                d[0] = (byte)(sub ? 0x01 : 0x00);
                Array.Copy(CiV.FreqBcd(target), 0, d, 1, 5);

                Send(0x25, d);
                Send(0x25, d[0]);

                return Task.FromResult(true);
            }
        }
public Task<bool> SelectBandAsync(bool sub)
        {
            lock (_cwLock)
            {
                if (!Is7760 || !CatOnline || !Ready ||
                    Trx || XfcBusy ||
                    SubIqRequested || SubIqActive ||
                    (RemotePaddleTxBlocked || _cwEnd > DateTime.UtcNow) ||
                    !IsRecent(System.Threading.Interlocked.Read(ref _txSeenTick)) ||
                    SubSelected == null)
                    return Task.FromResult(false);

                if (SubSelected == sub)
                    return Task.FromResult(true);

                Send(0x07, (byte)(sub ? 0xD1 : 0xD0));
                Send(0x07, 0xD2);

                return Task.FromResult(true);
            }
        }

        public Task<bool> SetSubBandAsync(long hz)
        {
            if (!CatOnline) return Task.FromResult(false);

            lock (_cwLock)
            {
                long now = Environment.TickCount64;
                long txSeen = System.Threading.Interlocked.Read(ref _txSeenTick);
                long selSeen = System.Threading.Interlocked.Read(ref _selectionSeenTick);

                if (txSeen <= 0 || selSeen <= 0
                    || now - txSeen < 0 || now - txSeen > 2000
                    || now - selSeen < 0 || now - selSeen > 2000)
                    return Task.FromResult(false);

                if (!Is7760 || !Connected || !Ready
                    || _port == null || hz <= 0
                    || Trx || Split || Xit || XfcBusy
                    || (RemotePaddleTxBlocked || _cwEnd > DateTime.UtcNow)
                    || _subSel || !_mainKnown
                    || !_txKnown || _txHz != FreqA
                    || SubIqRequested != SubIqActive)
                    return Task.FromResult(false);

                var d = new byte[6];
                d[0] = 0x01;
                Array.Copy(CiV.FreqBcd(hz), 0, d, 1, 5);

                Send(0x25, d);
                Send(0x26, 0x01, 0x03, 0x00, 0x03);

                return Task.FromResult(true);
            }
        }

        public Task<bool> SetSubRxFreqAsync(long hz)
        {
            if (!CatOnline) return Task.FromResult(false);

            long now = Environment.TickCount64;
            long txSeen = System.Threading.Interlocked.Read(ref _txSeenTick);
            long selSeen = System.Threading.Interlocked.Read(ref _selectionSeenTick);

            if (txSeen <= 0 || selSeen <= 0
                || now - txSeen < 0 || now - txSeen > 2000
                || now - selSeen < 0 || now - selSeen > 2000)
                return Task.FromResult(false);

            if (SubIqRxTestOnly)
                return Task.FromResult(false);
            if (!Is7760 || !Ready || Trx || Split || !DualWatch
                || !IqActive || !_subIqActive || !_subIqRequested
                || _port == null || hz <= 0
                || _subSel || !_mainKnown
                || !_txKnown || _txHz != FreqA
                || FreqA == SubRxHz)
                return Task.FromResult(false);

            var d = new byte[6];
            d[0] = 0x01;
            Array.Copy(CiV.FreqBcd(hz), 0, d, 1, 5);
            Send(0x25, d);
            return Task.FromResult(true);
        }

        private volatile bool _xfcRequested;
        private volatile bool _xfcActive;

        public bool XfcBusy => _xfcRequested || _xfcActive;

        public Task<bool> SetXfcAsync(bool on)
        {
            if (on && !CatOnline) return Task.FromResult(false);

            if (!Is7760 || _port == null)
                return Task.FromResult(false);

            lock (_cwLock)
            {
                if (on && (!Ready || Trx || !Split || DualWatch
                    || Xit || SubIqRequested || SubIqActive
                    || (RemotePaddleTxBlocked || _cwEnd > DateTime.UtcNow)))
                    return Task.FromResult(false);

                _xfcRequested = on;

                Send(0x1C, 0x02, (byte)(on ? 1 : 0));
                Send(0x1C, 0x02);
            }

            return Task.FromResult(true);
        }

        public Task<bool> SetDualWatchAsync(bool on)
        {
            if (!CatOnline) return Task.FromResult(false);

            if (!Ready || Trx || !Is7760 || _port == null)
                return Task.FromResult(false);

            lock (_cwLock)
            {
                if (!CatOnline || !Ready || Trx || XfcBusy ||
                    RemotePaddleTxBlocked ||
                    _cwEnd > DateTime.UtcNow)
                    return Task.FromResult(false);

                _dualWatchPending = on ? 1 : 0;
                Send(0x07, (byte)(on ? 0xC1 : 0xC0));
                Send(0x07, 0xC2);
                return Task.FromResult(true);
            }
        }

        public Task<bool> SetSplitAsync(bool on)
        {
            if (!CatOnline) return Task.FromResult(false);

            if (Is7760 && (!Ready || Trx || _port == null))
                return Task.FromResult(false);

            if (Is7760 && on && !Split)
                Send(0x26, 0x01, 0x03, 0x00, 0x03);

            Send(0x0F, (byte)(on ? 1 : 0));
            Split = on;
            return Task.FromResult(_port != null);
        }

        /// <summary>XIT della radio (ΔTX, comandi 21 00 e 21 02); il programma usa lo split, qui serve solo a spegnerlo.</summary>
        public Task<bool> SetXitAsync(bool on, int hz)
        {
            if (!on) Send(0x21, 0x02, 0x00);
            return Task.FromResult(_port != null);
        }

        public bool SupportsSmartCw => Is7760;

        public bool SupportsSubIq => Is7760;

        private volatile bool _subIqRequested;
        private volatile bool _subIqActive;

        public bool SubIqRequested => _subIqRequested;
        public bool SubIqActive => _subIqActive;

        public bool RequestSubIq(bool on)
        {
            if (!SupportsSubIq || !Ready || Trx || !IqActive)
                return false;

            if (on && (!DualWatch || Split || SubRxHz <= 0))
                return false;

            _subIqRequested = on;
            return true;
        }
        public long SubRxHz => System.Threading.Interlocked.Read(ref _subHz);

        public Task<bool> SetBandModeFilterAsync(
            bool sub, byte? mode, byte? data, byte? filter)
        {
            lock (_cwLock)
            {
                if (!Is7760 || !CatOnline || !Ready ||
                    Trx || Split || XfcBusy ||
                    SubIqRequested || SubIqActive ||
                    (RemotePaddleTxBlocked || _cwEnd > DateTime.UtcNow) ||
                    !IsRecent(System.Threading.Interlocked.Read(ref _txSeenTick)))
                    return Task.FromResult(false);

                var state = sub ? _subMfState : _mainMfState;

                if (state == null || !IsRecent(state.Seen))
                    return Task.FromResult(false);

                byte m = mode ?? state.Mode;
                byte d = data ?? state.Data;
                byte f = filter ?? state.Filter;

                if (f < 1 || f > 3 || d > 3)
                    return Task.FromResult(false);

                byte band = (byte)(sub ? 1 : 0);

                Send(0x26, band, m, d, f);
                Send(0x26, band);

                return Task.FromResult(true);
            }
        }

        public Task<bool> SetMainCwFil3Async()
        {
            if (!CatOnline) return Task.FromResult(false);

            if (!Is7760 || !Ready || Trx || _port == null
                || Split || Xit || SubIqRequested || SubIqActive)
                return Task.FromResult(false);

            Send(0x26, 0x00, 0x03, 0x00, 0x03);
            return Task.FromResult(true);
        }

        public Task<bool> SetBothCwFil3Async()
        {
            if (!CatOnline) return Task.FromResult(false);

            if (!Is7760 || !Ready || Trx || _port == null)
                return Task.FromResult(false);

            Send(0x26, 0x00, 0x03, 0x00, 0x03);
            Send(0x26, 0x01, 0x03, 0x00, 0x03);
            return Task.FromResult(true);
        }

public Task<bool> SetModulationAsync(string mode)
        {
            if (!CatOnline) return Task.FromResult(false);

            if (string.IsNullOrWhiteSpace(mode)) return Task.FromResult(false);
            Send(0x06, CiV.ModeCode(mode));
            return Task.FromResult(_port != null);
        }

        public Task<bool> SetTrxAsync(bool tx) {
            if (tx && !CatOnline) return Task.FromResult(false);
 if (tx && XfcBusy) return Task.FromResult(false); Send(0x1C, 0x00, (byte)(tx ? 1 : 0)); return Task.FromResult(_port != null); }

        public Task<bool> SetCwMacrosSpeedAsync(int wpm)
        {
            if (!CatOnline) return Task.FromResult(false);

            wpm = Math.Clamp(wpm, 6, 48);
            var d = new byte[3]; d[0] = 0x0C; Array.Copy(CiV.Level(CiV.WpmToLevel(wpm)), 0, d, 1, 2);
            Send(0x14, d);
            CwMacrosSpeed = wpm;
            return Task.FromResult(_port != null);
        }

        private bool _delayNoted;
        /// <summary>Il ritardo PTT → CW di un IC-7610 è il «BK-IN Delay» / le impostazioni della radio: il programma non lo cambia.</summary>
        public Task<bool> SetCwMacrosDelayAsync(int ms)
        {
            CwMacrosDelay = Math.Clamp(ms, 0, 1000);
            if (!_delayNoted) { _delayNoted = true; Write(Lang.T($"{M}: il ritardo tra PTT e CW si regola nella radio", $"{M}: the PTT to CW delay is set in the radio", $"{M}: el retardo PTT → CW se ajusta en la radio", $"{M} : le délai PTT → CW se règle dans la radio", $"{M}: задержка PTT → CW настраивается в трансивере", $"{M}: die Verzögerung PTT → CW wird im Funkgerät eingestellt")); }
            return Task.FromResult(true);
        }

        // ---------------------------------------------------------------- macro CW (comando 17)

        private CancellationTokenSource? _cwCts;
        private readonly object _cwLock = new();
        private DateTime _cwEnd = DateTime.MinValue;

        private volatile bool _remotePaddleClaimed;
        private volatile bool _remotePaddleFault;
        private DateTime _remotePaddleRxUntil = DateTime.MinValue;

        public bool RemotePaddleTxBlocked =>
            _remotePaddleClaimed || _remotePaddleFault;

        public bool RemotePaddleFault => _remotePaddleFault;

        public string RemotePaddleCatPort =>
            _port?.PortName ?? "";

        public string RemotePaddleBlockReason
        {
            get
            {
                if (!Is7760) return "Not IC-7760";
                if (!CatOnline) return "CAT offline";
                if (!Ready) return "Radio not ready";
                if (Trx) return "TX active";
                if (XfcBusy) return "XFC busy";
                if (Xit) return "XIT ON";
                if (DualWatch) return "DUAL-W ON";
                if (SubSelected != false) return "MAIN not confirmed";
                if (SubIqActive || SubIqRequested) return "SUB IQ active";
                if (_remotePaddleFault) return "MIDI fault";
                if (_cts.IsCancellationRequested) return "Radio closing";

                if (!Split)
                    return IsCw ? "" : "MAIN is not CW";

                var sub = _subMfState;

                if (sub == null) return "SUB mode unknown";
                if (!IsRecent(sub.Seen)) return "SUB mode data stale";
                if (sub.Mode != 0x03 && sub.Mode != 0x07) return "SUB is not CW/CWR";
                if (sub.Data != 0) return "SUB DATA is ON";
                if (sub.Filter != 3) return "SUB filter is not FIL3";
                if (!_txKnown) return "TX frequency unknown";
                if (FreqB <= 0) return "TX frequency invalid";
                if (!IsRecent(System.Threading.Interlocked.Read(ref _txSeenTick)))
                    return "TX frequency data stale";

                return "";
            }
        }
        public bool RemotePaddleSessionAllowed =>
            Is7760 && CatOnline && Ready &&
            !_remotePaddleFault &&
            !_cts.IsCancellationRequested;

        public bool RemotePaddleStateAllowed
        {
            get
            {
                if (!Is7760 ||
                    !CatOnline || !Ready ||
                    XfcBusy || Xit || (DualWatch && Split) || _dualWatchPending >= 0 ||
                    SubSelected != false ||
                    SubIqActive || SubIqRequested ||
                    _remotePaddleFault ||
                    _cts.IsCancellationRequested)
                    return false;

                if (!Split)
                    return IsCw;

                var sub = _subMfState;

                return sub != null &&
                    IsRecent(sub.Seen) &&
                    (sub.Mode == 0x03 || sub.Mode == 0x07) &&
                    sub.Data == 0 &&
                    sub.Filter == 3 &&
                    _txKnown &&
                    FreqB > 0 &&
                    IsRecent(
                        System.Threading.Interlocked.Read(
                            ref _txSeenTick));
            }
        }
        public bool TryAcquireRemotePaddle()
        {
            lock (_cwLock)
            {
                if (!RemotePaddleStateAllowed ||
                    _remotePaddleClaimed ||
                    _cwEnd > DateTime.UtcNow)
                    return false;

                _remotePaddleClaimed = true;
                return true;
            }
        }

        public void ReleaseRemotePaddle(bool released)
        {
            lock (_cwLock)
            {
                if (!released)
                    _remotePaddleFault = true;

                _remotePaddleClaimed = false;

                _remotePaddleRxUntil =
                    DateTime.UtcNow.AddMilliseconds(250);
            }
        }

        public bool CwRxDecodeBusy
        {
            get
            {
                lock (_cwLock)
                    return Trx ||
                        _remotePaddleClaimed ||
                        _remotePaddleRxUntil > DateTime.UtcNow ||
                        _cwEnd > DateTime.UtcNow;
            }
        }
        public Func<(bool Enabled, string DeviceId, int Frequency, int Volume)>?
            MacroSidetoneSettings { get; init; }

        private LocalSidetone? CreateMacroSidetone()
        {
            if (!OperatingSystem.IsWindows())
                return null;

            try
            {
                var settings = MacroSidetoneSettings?.Invoke();

                if (settings == null || !settings.Value.Enabled)
                    return null;

                var cfg = settings.Value;

                if (string.IsNullOrWhiteSpace(cfg.DeviceId))
                    return null;

                return new LocalSidetone(
                    cfg.DeviceId, cfg.Frequency, cfg.Volume);
            }
            catch (Exception ex)
            {
                try
                {
                    Trace?.Invoke(
                        "Macro sidetone unavailable: " + ex.Message);
                }
                catch { }

                return null;
            }
        }

        private sealed class SafeMacroTone : IDisposable
        {
            public LocalSidetone Tone { get; }

            public SafeMacroTone(LocalSidetone tone)
            {
                Tone = tone;
            }

            public void Dispose()
            {
                try { Tone.Dispose(); }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Macro sidetone disposal: " + ex.Message);
                }
            }
        }

        private Task _smartCwTail = Task.CompletedTask;

        /// <summary>
        /// Manda il testo con il comando 17 (al massimo 30 caratteri per volta). La radio non dice quali caratteri ha già
        /// trasmesso: l'eco e la fine della coda si calcolano dalla velocità (tempi Morse standard).
        /// La radio trasmette da sola solo con il break-in acceso (BK-IN semi o full).
        /// </summary>
        private Task<bool> SendSmartCwAsync(string text)
        {
            var chunks = CiV.CwChunks(text, 30);
            if (chunks.Count == 0) return Task.FromResult(false);

            lock (_cwLock)
            {
                var port = _port;
                if (port == null || !CatOnline || !Ready || XfcBusy ||
                    RemotePaddleTxBlocked ||
                    _cts.IsCancellationRequested)
                    return Task.FromResult(false);

                _cwCts ??= new CancellationTokenSource();
                var ct = _cwCts.Token;
                var previous = _smartCwTail;

                _cwEnd = DateTime.MaxValue;

                _smartCwTail = Task.Run(async () =>
                {
                    try
                    {
                        await previous;
                        ct.ThrowIfCancellationRequested();

                        using var macroTone = CreateMacroSidetone() is { } tone
                            ? new SafeMacroTone(tone)
                            : null;

                        foreach (var chunk in chunks)
                        {
                            double unitMs;

                            lock (_cwLock)
                            {
                                ct.ThrowIfCancellationRequested();

                                if (!ReferenceEquals(_port, port) ||
                                    !CatOnline || !Ready || XfcBusy ||
                                    _cts.IsCancellationRequested)
                                    return;

                                int wpm = CwMacrosSpeed > 0
                                    ? CwMacrosSpeed : 25;

                                unitMs = 1200.0 / wpm;

                                Send(0x17,
                                    System.Text.Encoding.ASCII.GetBytes(chunk));
                            }

                            var clock = System.Diagnostics.Stopwatch.StartNew();
                            using var toneCts =
                                CancellationTokenSource.CreateLinkedTokenSource(
                                    ct, _cts.Token);

                            var toneTask = macroTone == null
                                ? Task.CompletedTask
                                : MacroSidetone.PlayAsync(
                                    macroTone.Tone, chunk, unitMs,
                                    clock, toneCts.Token);

                            try
                            {
                            double targetMs = 0;

                            for (int i = 0; i < chunk.Length; i++)
                            {
                                string ch = chunk[i].ToString();
                                double u = Units(ch);

                                if (chunk[i] == '^' &&
                                    i + 2 < chunk.Length)
                                {
                                    ch = chunk.Substring(i + 1, 2);
                                    u = Units("^" + ch);
                                    i += 2;
                                }

                                targetMs += u * unitMs;

                                double remainingMs =
                                    targetMs - clock.Elapsed.TotalMilliseconds;

                                if (remainingMs > 0)
                                    await Task.Delay(
                                        Math.Max(1, (int)Math.Ceiling(remainingMs)),
                                        ct);

                                ct.ThrowIfCancellationRequested();

                                try { CwMonitor?.Invoke(ch); }
                                catch { }
                            }

                            }
                            finally
                            {
                                toneCts.Cancel();
                                try { await toneTask; }
                                catch (OperationCanceledException) { }
                                catch (Exception ex)
                                {
                                    try
                                    {
                                        Trace?.Invoke(
                                            "Macro sidetone error: " + ex.Message);
                                    }
                                    catch { }
                                }
                            }

                            await Task.Delay(50, ct);
                        }
                    }
                    catch (OperationCanceledException) { }
                });

                var current = _smartCwTail;

                _ = current.ContinueWith(_ =>
                {
                    lock (_cwLock)
                    {
                        if (ct.IsCancellationRequested ||
                            !ReferenceEquals(_smartCwTail, current))
                            return;

                        _cwEnd = DateTime.MinValue;
                        try { CwQueueEmpty?.Invoke(); } catch { }
                    }
                });

                return Task.FromResult(true);
            }
        }

        public Task<bool> SendCwAsync(string text)
        {
            if (_port == null || !CatOnline || XfcBusy) return Task.FromResult(false);
            if (Is7760) return SendSmartCwAsync(text);
            var chunks = CiV.CwChunks(text);
            if (chunks.Count == 0) return Task.FromResult(false);
            int wpm = CwMacrosSpeed > 0 ? CwMacrosSpeed : 25;
            double unitMs = 1200.0 / wpm;
            CancellationToken ct;
            DateTime start;
            lock (_cwLock)
            {
                if (XfcBusy) return Task.FromResult(false);
                _cwCts ??= new CancellationTokenSource();
                ct = _cwCts.Token;
                start = _cwEnd > DateTime.UtcNow ? _cwEnd : DateTime.UtcNow;
                double total = 0;
                foreach (var c in chunks) total += Units(c) * unitMs;
                _cwEnd = start.AddMilliseconds(total);
            }
            foreach (var c in chunks) Send(0x17, System.Text.Encoding.ASCII.GetBytes(c));
            _ = Task.Run(async () =>
            {
                try
                {
                    var t = start;
                    string all = string.Concat(chunks);
                    for (int i = 0; i < all.Length; i++)
                    {
                        string ch;
                        double u;
                        if (all[i] == '^' && i + 2 < all.Length) { ch = all.Substring(i + 1, 2); u = Units("^" + ch); i += 2; }
                        else { ch = all[i].ToString(); u = Units(ch); }
                        t = t.AddMilliseconds(u * unitMs);
                        var wait = t - DateTime.UtcNow;
                        if (wait > TimeSpan.Zero) await Task.Delay(wait, ct);
                        try { CwMonitor?.Invoke(ch == " " ? " " : ch); } catch { }
                    }
                    bool empty;
                    lock (_cwLock) empty = DateTime.UtcNow >= _cwEnd.AddMilliseconds(-50);
                    if (empty) { try { CwQueueEmpty?.Invoke(); } catch { } }
                }
                catch (OperationCanceledException) { }
            });
            return Task.FromResult(true);
        }

        /// <summary>Durata in unità Morse (punto = 1) di un testo, con le pause fra i caratteri.</summary>
        public static double Units(string s)
        {
            double u = 0;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == ' ') { u += 4; continue; }   // 7 in tutto con i 3 dopo il carattere precedente
                if (c == '^' && i + 2 < s.Length)
                {
                    string a = Morse.MorseCode.Encode.TryGetValue(s[i + 1], out var x) ? x : "", b = Morse.MorseCode.Encode.TryGetValue(s[i + 2], out var y) ? y : "";
                    u += Sym(a + b) + 3; i += 2; continue;
                }
                u += (Morse.MorseCode.Encode.TryGetValue(c, out var sym) ? Sym(sym) : 5) + 3;
            }
            return u;
            static double Sym(string sy) { double r = 0; foreach (char k in sy) r += k == '-' ? 4 : 2; return Math.Max(0, r - 1); }
        }

        public Task<bool> StopCwAsync()
        {

            lock (_cwLock)
            {
                _cwCts?.Cancel();
                _cwCts = null;
                _smartCwTail = Task.CompletedTask;
                _cwEnd = DateTime.MinValue;
                Send(0x17, 0xFF);
            }
            try { CwQueueEmpty?.Invoke(); } catch { }
            return Task.FromResult(_port != null);
        }

        public Task<bool> SpotAsync(string call, long hz, uint argb = 0xFF22A447, string text = "") => Task.FromResult(false);
        public Task<bool> SpotDeleteAsync(string call) => Task.FromResult(false);

        // ================================================================ IC-7300: audio USB e scope CI-V

        private SoundIn? _sound;
        /// <summary>IC-7300: scheda audio scelta in ⚙ ("" = automatica).</summary>
        public string AudioDevice { get; init; } = "";
        private AudioToIq? _toIq;
        private readonly ScopeAssembler _scope = new();

        /// <summary>Ultimo spettro dello scope della radio: valori in dB (0…80), frequenza del primo e dell'ultimo punto, ora.</summary>
        public (float[] row, long lo, long hi, DateTime at)? Scope { get; private set; }
        /// <summary>Semi-larghezza dello scope in modo centro (0 = modo fisso o non ancora letto).</summary>
        public long ScopeHalfSpan => _scope.CenterMode ? _scope.HalfSpan : 0;
        /// <summary>Scheda audio della radio aperta.</summary>
        public bool AudioActive { get; private set; }

        private void OnScopeRow(byte[] amps, long lo, long hi)
        {
            var row = new float[amps.Length];
            for (int i = 0; i < amps.Length; i++) row[i] = Math.Min(amps[i], (byte)ScopeAssembler.MaxAmp) * 0.5f;
            Scope = (row, lo, hi, DateTime.UtcNow);
        }

        /// <summary>Scope della radio centrato sul VFO, larghezza ±<paramref name="halfSpanHz"/> (comandi 27 14 e 27 15).</summary>
        public void SetScopeSpan(int halfSpanHz)
        {
            Send(0x27, 0x14, 0x00, 0x00);
            var d = new byte[7]; d[0] = 0x15; d[1] = 0x00; Array.Copy(CiV.FreqBcd(halfSpanHz), 0, d, 2, 5);
            Send(0x27, d);
        }

        private void StartSound()
        {
            if (_sound != null) return;
            var s = new SoundIn { Device = AudioDevice };
            s.Log += l => Write($"{M}: {l}");
            s.Samples += OnAudio;
            _sound = s;
            s.Start();
        }

        private const int IqOffsetHz = 6000;

        private void OnAudio(float[] x, int n)
        {
            if (!AudioActive) { AudioActive = true; Changed(); }
            try { RxAudio?.Invoke(x, n, SoundIn.Rate); } catch { }
            if (IqWanted <= 0 || FreqA <= 0) return;
            var c = _toIq ??= new AudioToIq(SoundIn.Rate);
            // tutto spostato di 6 kHz: il VFO non deve cadere sulla riga 0 dell'FFT, che lo skimmer salta
            c.SetMode(Modulation, CwPitchHz);
            c.ShiftHz -= IqOffsetHz;
            var iq = c.Process(x.AsSpan(0, n)).ToArray();
            try { IqData?.Invoke(iq, n, SoundIn.Rate, FreqA + IqOffsetHz); } catch { }
        }

        // ================================================================ IQ dalla presa [USB 2]

        public Task StartIqAsync(int rate) { IqWanted = Ic7300 ? SoundIn.Rate : rate; return Task.CompletedTask; }
        public Task<bool> StopIqAsync() { IqWanted = 0; return Task.FromResult(true); }

        private bool _iqEverReceived = false;

        private void IqLoop()
        {
            var ct = _cts.Token;
            string lastErr = "";
            bool libNoted = false, driverNoted = false;
            var started = DateTime.UtcNow;
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    if (!Ftd3xx.Load())
                    {
                        if (!libNoted) { libNoted = true; Write(Lang.T($"{M}: IQ non disponibile ({Ftd3xx.LibraryError}); lo skimmer e il decodificatore hanno bisogno del cavo USB 3.0", $"{M}: IQ not available ({Ftd3xx.LibraryError}); the skimmer and the decoder need the USB 3.0 cable", $"{M}: IQ no disponible ({Ftd3xx.LibraryError}); el skimmer y el decodificador necesitan el cable USB 3.0", $"{M} : IQ non disponible ({Ftd3xx.LibraryError}) ; le skimmer et le décodeur ont besoin du câble USB 3.0", $"{M}: IQ недоступен ({Ftd3xx.LibraryError}); скиммеру и декодеру нужен кабель USB 3.0", $"{M}: IQ nicht verfügbar ({Ftd3xx.LibraryError}); Skimmer und Decoder brauchen das USB-3.0-Kabel")); }
                        ct.WaitHandle.WaitOne(10000);
                        continue;
                    }
                    if (!libNoted) { libNoted = true; Trace?.Invoke($"D3XX: {Ftd3xx.LibraryPath}"); }
                    var devs = Ftd3xx.List();
                    var dev = devs.FirstOrDefault(d => d.description.Contains("7610", StringComparison.OrdinalIgnoreCase) || d.description.Contains("7760", StringComparison.OrdinalIgnoreCase) || d.description.Contains("FIFO", StringComparison.OrdinalIgnoreCase));
                    if (dev.description == null)
                    {
                        // nessuna presa IQ e su Windows manca proprio il driver Icom: si avvisa con la finestra (dopo qualche secondo, per sapere il modello)
                        if (!_iqEverReceived && !driverNoted && Ftd3xx.WindowsDriverInstalled() == false && (Device != "IC-7610/IC-7760" || DateTime.UtcNow - started > TimeSpan.FromSeconds(10)))
                        {
                            driverNoted = true;
                            Trace?.Invoke("D3XX: FTDIBUS3.sys assente (driver IQ Icom non installato)");
                            try { IqDriverMissing?.Invoke(Device); } catch { }
                        }
                        string msg = Lang.T($"{M}: presa {IqSocket} (IQ) non trovata: cavo USB 3.0 collegato e driver «{M} USB I/Q Package» installato?", $"{M}: {IqSocket} socket (IQ) not found: USB 3.0 cable connected and \"{M} USB I/Q Package\" driver installed?", $"{M}: toma {IqSocket} (IQ) no encontrada: ¿cable USB 3.0 conectado y controlador «{M} USB I/Q Package» instalado?", $"{M} : prise {IqSocket} (IQ) introuvable : câble USB 3.0 branché et pilote «{M} USB I/Q Package» installé ?", $"{M}: разъём {IqSocket} (IQ) не найден: кабель USB 3.0 подключён и драйвер «{M} USB I/Q Package» установлен?", $"{M}: Buchse {IqSocket} (IQ) nicht gefunden: USB-3.0-Kabel angeschlossen und Treiber «{M} USB I/Q Package» installiert?");
                        if (msg != lastErr) { lastErr = msg; Write(msg); }
                        ct.WaitHandle.WaitOne(3000);
                        continue;
                    }
                    var usb = Ftd3xx.Open(dev.index, out uint st);
                    if (usb == null)
                    {
                        string msg = Lang.T($"{M}: non riesco ad aprire «{dev.description}» (codice {st}); è aperto da un altro programma (HDSDR)?", $"{M}: cannot open \"{dev.description}\" (code {st}); is another program (HDSDR) using it?", $"{M}: no puedo abrir «{dev.description}» (código {st}); ¿lo está usando otro programa (HDSDR)?", $"{M} : impossible d'ouvrir «{dev.description}» (code {st}) ; un autre programme (HDSDR) l'utilise-t-il ?", $"{M}: не удаётся открыть «{dev.description}» (код {st}); его использует другая программа (HDSDR)?", $"{M}: kann «{dev.description}» nicht öffnen (Code {st}); benutzt es ein anderes Programm (HDSDR)?");
                        if (msg != lastErr) { lastErr = msg; Write(msg); }
                        ct.WaitHandle.WaitOne(3000);
                        continue;
                    }
                    // «IC-7760 SuperSpeed-FIFO Bridge» o «IC-7610 SuperSpeed-FIFO Bridge»: il modello decide l'indirizzo dei comandi
                    if (dev.description.Contains("7760", StringComparison.OrdinalIgnoreCase)) { _iqAddr = CiV.Ic7760; if (_port == null) Device = "IC-7760"; }
                    else if (dev.description.Contains("7610", StringComparison.OrdinalIgnoreCase)) { _iqAddr = CiV.Ic7610; if (_port == null) Device = "IC-7610"; }
                    else _iqAddr = Device == "IC-7760" ? CiV.Ic7760 : CiV.Ic7610;
                    _usb = usb;
                    lastErr = "";
                    RunIq(usb, dev.description, ct);
                }
                catch (Exception ex)
                {
                    _subIqRequested = false;
                    string msg = $"{M} IQ: {ex.Message}";
                    if (msg != lastErr) { lastErr = msg; Write(msg); }
                }
                var u = _usb;
                _usb = null;
                IqActive = false;
                _subIqActive = false;
                if (u != null) { try { UsbCmd(u, 0x1A, 0x0B, 0x00); } catch { } u.Dispose(); }
                Changed();
                ct.WaitHandle.WaitOne(2000);
            }
        }

        /// <summary>Centro fisso dello skimmer (Hz): resta finché il VFO non esce dalla parte utile della banda.</summary>
        private long _anchor;
        private readonly CiV.Parser _usbParser = new();
        private readonly object _usbLock = new();

        /// <summary>Comando CI-V sulla presa [USB 2] (completato a 4 byte); restituisce le trame di risposta.</summary>
        private List<CivFrame> UsbCmd(Ftd3xx usb, byte cmd, params byte[] data)
        {
            lock (_usbLock)
            {
                var res = new List<CivFrame>();
                if (!usb.Write(Ftd3xx.CmdOut, CiV.Pad4(CiV.Frame(_iqAddr, cmd, data)))) return res;
                var buf = new byte[64];
                int n = usb.Read(Ftd3xx.CmdIn, buf, 300);
                if (n > 0) foreach (var f in _usbParser.Feed(buf.AsSpan(0, n))) res.Add(f);
                return res;
            }
        }

        private void RunIq(Ftd3xx usb, string name, CancellationToken ct)
        {
            // IQ dal ricevitore Main
            bool useSub = Is7760 && _subIqRequested && Ready && DualWatch && !Split && !Trx && SubRxHz > 0;
            var r = UsbCmd(usb, 0x1A, 0x0B, (byte)(useSub ? 0x02 : 0x01));

            if (useSub && !r.Any(f => f.Cmd == CiV.Ok))
            {
                _subIqRequested = false;
                _subIqActive = false;
                throw new Exception("SUB IQ: no confirmation");
            }

            _subIqActive = useSub;
            _anchor = 0;
            bool ok = r.Any(f => f.Cmd == CiV.Ok);
            Write(Lang.T($"{M}: IQ acceso su «{name}» ({(ok ? "OK" : "nessuna conferma")})", $"{M}: IQ on via \"{name}\" ({(ok ? "OK" : "no confirmation")})", $"{M}: IQ activado en «{name}» ({(ok ? "OK" : "sin confirmación")})", $"{M} : IQ activé sur «{name}» ({(ok ? "OK" : "sans confirmation")})", $"{M}: IQ включён через «{name}» ({(ok ? "OK" : "без подтверждения")})", $"{M}: IQ an über «{name}» ({(ok ? "OK" : "ohne Bestätigung")})"));
            if (_port == null) Status = Lang.T($"{M}: solo IQ (manca la porta COM per frequenza e macro)", $"{M}: IQ only (no COM port for frequency and macros)", $"{M}: solo IQ (sin puerto COM para frecuencia y macros)", $"{M} : IQ seulement (pas de port COM pour la fréquence et les macros)", $"{M}: только IQ (нет COM-порта для частоты и макросов)", $"{M}: nur IQ (kein COM-Port für Frequenz und Makros)");
            var buf = new byte[256 * 1024];
            float[] iq = new float[buf.Length / 2];
            int carry = 0;
            var carryBuf = new byte[4];
            IqDecimator? dec = null;
            var shifter = new IqShifter(IqInRate);
            IqToAudio? audio = null;
            var lastFreqPoll = DateTime.MinValue;
            long bytes = 0;
            var since = DateTime.UtcNow;
            int zeroReads = 0;
            while (!ct.IsCancellationRequested)
            {
                // senza porta COM la frequenza si legge dalla presa [USB 2] (comando 25 00)
                if (_port == null && (DateTime.UtcNow - lastFreqPoll).TotalMilliseconds > 500)
                {
                    lastFreqPoll = DateTime.UtcNow;
                    foreach (var f in UsbCmd(usb, 0x25, 0x00)) OnFrame(f);
                }
                if (Is7760)
                {
                    if (!Ready || !DualWatch || Split || SubRxHz <= 0)
                        _subIqRequested = false;

                    if (_subIqRequested != useSub)
                    {
                        if (Trx) { ct.WaitHandle.WaitOne(100); continue; }

                        IqActive = false;
                        _subIqActive = false;
                        Changed();
                        return;
                    }
                }

                int n = usb.Read(Ftd3xx.IqIn, buf, 1000);
                if (n < 0) throw new Exception(Lang.T($"lettura IQ non riuscita (codice {usb.LastStatus})", $"IQ read failed (code {usb.LastStatus})", $"Lectura IQ fallida (código {usb.LastStatus})", $"Lecture IQ échouée (code {usb.LastStatus})", $"Ошибка чтения IQ (код {usb.LastStatus})", $"IQ-Lesen fehlgeschlagen (Code {usb.LastStatus})"));
                if (n == 0) { if (++zeroReads == 3) Write(Lang.T($"{M}: la presa {IqSocket} non manda IQ", $"{M}: the {IqSocket} socket sends no IQ", $"{M}: la toma {IqSocket} no envía IQ", $"{M} : la prise {IqSocket} n'envoie pas d'IQ", $"{M}: разъём {IqSocket} не передаёт IQ", $"{M}: die Buchse {IqSocket} liefert kein IQ")); continue; }
                zeroReads = 0;
                System.Threading.Interlocked.Exchange(
                    ref _iqSeenTick, Environment.TickCount64);

                _iqEverReceived = true;
                if (!IqActive) { IqActive = true; Changed(); }
                bytes += n;
                // campioni da 4 byte: I e Q a 16 bit little-endian; un pezzo di campione resta per la lettura successiva
                int pairs = 0, i = 0;
                if (carry > 0)
                {
                    while (carry < 4 && i < n) carryBuf[carry++] = buf[i++];
                    if (carry == 4)
                    {
                        iq[0] = (short)(carryBuf[0] | carryBuf[1] << 8) / 32768f;
                        iq[1] = (short)(carryBuf[2] | carryBuf[3] << 8) / 32768f;
                        pairs = 1; carry = 0;
                    }
                }
                for (; i + 3 < n; i += 4)
                {
                    iq[2 * pairs] = (short)(buf[i] | buf[i + 1] << 8) / 32768f;
                    iq[2 * pairs + 1] = (short)(buf[i + 2] | buf[i + 3] << 8) / 32768f;
                    pairs++;
                }
                while (i < n) carryBuf[carry++] = buf[i++];

                int want = IqWanted > 0 ? IqWanted : 192000;
                if (dec == null || dec.OutRate != IqInRate / Math.Max(1, (int)Math.Round((double)IqInRate / want)))
                {
                    dec = new IqDecimator(IqInRate, want);
                    _anchor = 0;
                    audio = new IqToAudio(dec.OutRate);
                    Trace?.Invoke($"{M}: IQ 1,92 MHz → {dec.OutRate} Hz ({dec.Stages} stadi)");
                }
                // L'IQ dell'Icom è centrato sul VFO e si sposta con lui. Lo skimmer invece resta fermo su un centro fisso
                // (come il panorama di ExpertSDR3 o SmartSDR): il flusso largo si sposta di (centro − VFO) prima di ridurlo,
                // così girando la manopola l'elenco non si svuota. Il centro si sposta solo quando il VFO esce dalla parte utile.
                long vfo = useSub ? SubRxHz : FreqA;
                if (vfo > 0)
                {
                    double usable = 0.40 * dec.OutRate;
                    if (_anchor <= 0 || Math.Abs(vfo - _anchor) > usable) _anchor = vfo;
                    shifter.ShiftHz = _anchor - vfo;
                    shifter.Process(iq, pairs);
                }
                var narrow = dec.Process(iq, pairs, out int np);
                long center = vfo > 0 ? _anchor : 0;
                if (IqWanted > 0 && center > 0 && np > 0)
                {
                    var arr = narrow.ToArray();
                    try { IqData?.Invoke(arr, np, dec.OutRate, center); } catch { }
                }
                if (audio != null && np > 0)
                {
                    int pitch = CwPitchHz is >= 200 and <= 1200 ? CwPitchHz : 600;
                    var subMode = _subMfState;

                    bool cwLower = useSub
                        ? subMode?.Mode == 0x07
                        : IsCwLower;

                    audio.PitchHz = cwLower ? -pitch : pitch;
                    audio.OffsetHz = vfo > 0 ? vfo - _anchor : 0;
                    var a = audio.Process(narrow, np);
                    if (a.Length > 0) { var arr = a.ToArray(); try { RxAudio?.Invoke(arr, arr.Length, audio.OutRate); } catch { } }
                }
                if ((DateTime.UtcNow - since).TotalSeconds >= 60)
                {
                    Trace?.Invoke($"{M}: IQ {bytes / 4 / (DateTime.UtcNow - since).TotalSeconds / 1000:0} kS/s");
                    bytes = 0; since = DateTime.UtcNow;
                }
            }
        }

        public void Dispose()
        {
            _cts.Cancel();
            _ = StopCwAsync();
            if (Is7760 && _port != null && XfcBusy)
                Send(0x1C, 0x02, 0x00);
            if (Ic7300 && _port != null) Send(0x27, 0x11, 0x00);
            _sound?.Dispose(); _sound = null;
            _cts.Cancel();
            try { _loop?.Wait(1500); } catch { }
            try { _iqLoop?.Wait(2500); } catch { }
            var p = _port; _port = null;
            try { p?.Close(); p?.Dispose(); } catch { }
            var u = _usb; _usb = null;
            if (u != null) { try { UsbCmd(u, 0x1A, 0x0B, 0x00); } catch { } u.Dispose(); }
        }
    }
}
