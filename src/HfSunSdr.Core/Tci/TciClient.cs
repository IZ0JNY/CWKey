// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// Derivato da IP-TRX-CTRL (Rig/TciLink.cs), Copyright (C) 2026 Costantino Cerrotta IC8TEM
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HfSunSdr.Tci
{
    /// <summary>
    /// Client TCI (Expert Electronics, specifica «TCI Protocol 2.1»: https://github.com/ExpertSDR3/TCI).
    /// WebSocket in chiaro verso ExpertSDR3 (di solito ws://127.0.0.1:40001), Thetis (ws://127.0.0.1:50001, dalla 2.10.3.13
    /// con audio, IQ e macro CW: Hermes Lite 2, ANAN, Red Pitaya) o un altro server TCI, comandi testuali «nome:argomenti;»
    /// e flussi binari con intestazione di 64 byte. Tiene lo stato del ricevitore 0 (frequenza, modo, TX,
    /// velocità CW, livello del segnale), riceve l'audio di ricezione e manda il testo CW al keyer della radio.
    /// Si ricollega da solo quando il collegamento cade.
    /// </summary>
    public sealed class TciClient : Rig.IRadio
    {
        private readonly string _host;
        private readonly int _port;
        private readonly int _receiver;
        private readonly CancellationTokenSource _cts = new();
        private readonly SemaphoreSlim _sendLock = new(1, 1);
        private ClientWebSocket? _ws;
        private string _lastError = "";
        private Task? _loop;
        private long _audioBlocks, _iqBlocks;
        private bool _iqCenterWarned;

        /// <summary>Frequenza di campionamento chiesta per l'audio (la specifica ammette 8, 12, 24 e 48 kHz).</summary>
        public int RequestedAudioRate { get; set; } = 8000;
        /// <summary>Accende l'audio di ricezione appena la radio è pronta.</summary>
        public bool AudioWanted { get; set; } = true;

        public TciClient(string host, int port, int receiver = 0)
        {
            _host = string.IsNullOrWhiteSpace(host) ? "127.0.0.1" : host.Trim();
            _port = port <= 0 ? 40001 : port;
            _receiver = Math.Max(0, receiver);
        }

        public string Endpoint => $"{_host}:{_port}";
        public string LinkName => "TCI";
        /// <summary>Il TCI non ha il pitch CW: si ricava dal filtro (vedi Engine.RadioPitch).</summary>
        public int CwPitchHz => 0;
        /// <summary>Ricevitore (TRX) a cui vanno i comandi.</summary>
        public int ReceiverIndex => _receiver;

        // ================================================================ eventi

        /// <summary>Righe di registro in italiano (collegamento, errori, comandi non interpretati).</summary>
        public event Action<string>? Log;
        /// <summary>Lo stato è cambiato (frequenza, modo, TX, collegamento…).</summary>
        public event Action? StateChanged;
        /// <summary>Audio ricevuto: campioni mono -1..1, quanti, frequenza di campionamento.</summary>
        public event Action<float[], int, int>? RxAudio;
        /// <summary>Flusso IQ del ricevitore: campioni I/Q alternati, coppie, frequenza di campionamento, centro (DDS) in Hz.</summary>
        public event Action<float[], int, int, long>? IqData;
        /// <summary>Carattere appena trasmesso dal keyer della radio (CW_MON), sincrono con l'aria.</summary>
        public event Action<string>? CwMonitor;
        /// <summary>La coda delle macro CW si è svuotata: sta partendo l'ultimo carattere (CW_MACROS_EMPTY).</summary>
        public event Action? CwQueueEmpty;
        /// <summary>Ogni comando testuale ricevuto, già diviso: nome in minuscolo e argomenti.</summary>
        public event Action<string, string[]>? Command;

        // ================================================================ stato

        public string Status { get; private set; } = Lang.T("TCI non collegato", "TCI not connected", "TCI no conectado", "TCI non connecté", "TCI не подключён", "TCI nicht verbunden");
        public bool Connected { get; private set; }
        /// <summary>ExpertSDR3 ha mandato tutti i comandi di inizializzazione («ready»).</summary>
        public bool Ready { get; private set; }
        public string Device { get; private set; } = "";
        public string Protocol { get; private set; } = "";
        public long FreqA { get; private set; }
        public long FreqB { get; private set; }
        /// <summary>Modo in minuscolo come lo manda ExpertSDR3 (cw, usb, lsb…).</summary>
        public string Modulation { get; private set; } = "";
        public bool Trx { get; private set; }
        public bool Split { get; private set; }
        public int CwMacrosSpeed { get; private set; }
        public int CwKeyerSpeed { get; private set; }
        public int AudioRate { get; private set; }
        /// <summary>Centro del panorama (DDS) del ricevitore: è il centro del flusso IQ.</summary>
        public long DdsHz { get; private set; }
        /// <summary>Centro del flusso IQ: il DDS o, se il server non lo manda, la frequenza del VFO A.</summary>
        public long IqCenterHz => DdsHz > 0 ? DdsHz : FreqA;
        /// <summary>Frequenza di campionamento chiesta per il flusso IQ dello skimmer (0 = spento).</summary>
        public int IqWanted { get; set; }
        public int IqRate { get; private set; }
        public int RxFilterLo { get; private set; }
        public int RxFilterHi { get; private set; }
        public bool RxFilterKnown { get; private set; }
        public IReadOnlyList<string> Modulations => _modulations;
        private readonly List<string> _modulations = new();

        private float _rxDbm = float.NaN;
        private DateTime _rxDbmAt;
        /// <summary>Livello del segnale nel filtro RX in dBm (NaN senza misure negli ultimi 3 s).</summary>
        public float RxDbm => DateTime.UtcNow - _rxDbmAt < TimeSpan.FromSeconds(3) ? _rxDbm : float.NaN;

        /// <summary>Modo CW (CW, CWU, CWL): il decodificatore lavora sull'audio del ricevitore.</summary>
        public bool IsCw => Modulation is "cw" or "cwu" or "cwl" or "cwr";
        /// <summary>CW sulla banda laterale inferiore: un tono più acuto è sotto la frequenza della radio.</summary>
        public bool IsCwLower => Modulation is "cwl" or "cwr";

        // ================================================================ collegamento

        public void Start()
        {
            _loop ??= Task.Run(LoopAsync);
        }

        private async Task LoopAsync()
        {
            var ct = _cts.Token;
            while (!ct.IsCancellationRequested)
            {
                var ws = new ClientWebSocket();
                try
                {
                    Status = Lang.T($"TCI {Endpoint}: collegamento in corso", $"TCI {Endpoint}: connecting", $"TCI {Endpoint}: conectando", $"TCI {Endpoint} : connexion en cours", $"TCI {Endpoint}: подключение", $"TCI {Endpoint}: verbinde");
                    Changed();
                    using (var t = CancellationTokenSource.CreateLinkedTokenSource(ct))
                    {
                        t.CancelAfter(5000);
                        await ws.ConnectAsync(new Uri($"ws://{_host}:{_port}"), t.Token);
                    }
                    _ws = ws;
                    Connected = true;
                    Ready = false;
                    _lastError = "";
                    Status = Lang.T($"TCI {Endpoint} collegato, attendo lo stato della radio", $"TCI {Endpoint} connected, waiting for the radio state", $"TCI {Endpoint} conectado, esperando el estado de la radio", $"TCI {Endpoint} connecté, en attente de l'état de la radio", $"TCI {Endpoint} подключён, ожидание состояния трансивера", $"TCI {Endpoint} verbunden, warte auf den Status des Funkgeräts");
                    Write(Lang.T($"TCI collegato a {Endpoint}", $"TCI connected to {Endpoint}", $"TCI conectado a {Endpoint}", $"TCI connecté à {Endpoint}", $"TCI подключён к {Endpoint}", $"TCI verbunden mit {Endpoint}"));
                    Changed();
                    _audioBlocks = 0; _iqBlocks = 0; _iqCenterWarned = false;
                    _ = WatchdogAsync(ws, ct);
                    await ReceiveLoopAsync(ws, ct);
                    if (!ct.IsCancellationRequested) Write(Lang.T($"TCI {Endpoint}: {Brand.RadioApp} ha chiuso il collegamento", $"TCI {Endpoint}: {Brand.RadioApp} closed the connection", $"TCI {Endpoint}: {Brand.RadioApp} cerró la conexión", $"TCI {Endpoint} : {Brand.RadioApp} a fermé la connexion", $"TCI {Endpoint}: {Brand.RadioApp} закрыл соединение", $"TCI {Endpoint}: {Brand.RadioApp} hat die Verbindung geschlossen"));
                }
                catch (Exception ex) when (!ct.IsCancellationRequested)
                {
                    string msg = ex.InnerException?.Message ?? ex.Message;
                    Status = Lang.T($"TCI {Endpoint} non raggiungibile: {msg}", $"TCI {Endpoint} not reachable: {msg}", $"TCI {Endpoint} no accesible: {msg}", $"TCI {Endpoint} injoignable : {msg}", $"TCI {Endpoint} недоступен: {msg}", $"TCI {Endpoint} nicht erreichbar: {msg}");
                    if (msg != _lastError) { _lastError = msg; Write(Status); }
                }
                catch { }
                Connected = false;
                Ready = false;
                _ws = null;
                Changed();
                try { ws.Abort(); } catch { }
                ws.Dispose();
                try { await Task.Delay(3000, ct); } catch { break; }
            }
        }

        /// <summary>
        /// Controlli dopo il collegamento. Alcuni server TCI (versioni di Thetis, deskHPSDR…) non mandano «ready;»:
        /// se dopo 4 s la frequenza è nota si parte lo stesso. Poi, se audio o IQ non arrivano, un consiglio nel registro.
        /// </summary>
        private async Task WatchdogAsync(ClientWebSocket ws, CancellationToken ct)
        {
            try
            {
                await Task.Delay(4000, ct);
                if (ws != _ws || ws.State != WebSocketState.Open) return;
                if (!Ready && FreqA > 0)
                {
                    string app = Brand.RadioApp;
                    Write(Lang.T($"TCI {Endpoint}: {app} non ha mandato «ready»: parto con lo stato ricevuto",
                                 $"TCI {Endpoint}: {app} did not send \"ready\": starting with the state received",
                                 $"TCI {Endpoint}: {app} no envió «ready»: empiezo con el estado recibido",
                                 $"TCI {Endpoint} : {app} n'a pas envoyé « ready » : je démarre avec l'état reçu",
                                 $"TCI {Endpoint}: {app} не прислал «ready»: начинаю с полученным состоянием",
                                 $"TCI {Endpoint}: {app} hat kein „ready“ gesendet: starte mit dem empfangenen Zustand"));
                    OnText("ready;");
                }
                await Task.Delay(6000, ct);
                if (ws != _ws || ws.State != WebSocketState.Open || !Ready) return;
                if (AudioWanted && Interlocked.Read(ref _audioBlocks) == 0)
                    Write(Brand.Thetis
                        ? Lang.T("TCI: nessun audio da Thetis. Serve Thetis 2.10.3.13 o più recente; in Setup › Network › TCI accendi «emulate ExpertSDR3»",
                                 "TCI: no audio from Thetis. Thetis 2.10.3.13 or newer is needed; in Setup › Network › TCI turn on \"emulate ExpertSDR3\"",
                                 "TCI: no llega audio de Thetis. Hace falta Thetis 2.10.3.13 o más reciente; en Setup › Network › TCI activa «emulate ExpertSDR3»",
                                 "TCI : pas d'audio de Thetis. Il faut Thetis 2.10.3.13 ou plus récent ; dans Setup › Network › TCI activez « emulate ExpertSDR3 »",
                                 "TCI: нет звука от Thetis. Нужен Thetis 2.10.3.13 или новее; в Setup › Network › TCI включите «emulate ExpertSDR3»",
                                 "TCI: kein Audio von Thetis. Thetis 2.10.3.13 oder neuer ist nötig; in Setup › Network › TCI „emulate ExpertSDR3“ einschalten")
                        : Lang.T($"TCI: nessun audio da {Brand.RadioApp}: il server forse non manda l'audio via TCI",
                                 $"TCI: no audio from {Brand.RadioApp}: the server may not send audio over TCI",
                                 $"TCI: no llega audio de {Brand.RadioApp}: quizá el servidor no envía audio por TCI",
                                 $"TCI : pas d'audio de {Brand.RadioApp} : le serveur n'envoie peut-être pas l'audio via TCI",
                                 $"TCI: нет звука от {Brand.RadioApp}: возможно, сервер не передаёт звук через TCI",
                                 $"TCI: kein Audio von {Brand.RadioApp}: der Server sendet vielleicht kein Audio über TCI"));
                if (IqWanted > 0 && Interlocked.Read(ref _iqBlocks) == 0)
                    Write(Lang.T($"TCI: nessun flusso IQ da {Brand.RadioApp}: lo skimmer resta fermo",
                                 $"TCI: no IQ stream from {Brand.RadioApp}: the skimmer stays idle",
                                 $"TCI: no llega flujo IQ de {Brand.RadioApp}: el skimmer queda parado",
                                 $"TCI : pas de flux IQ de {Brand.RadioApp} : le skimmer reste à l'arrêt",
                                 $"TCI: нет потока IQ от {Brand.RadioApp}: скиммер простаивает",
                                 $"TCI: kein IQ-Strom von {Brand.RadioApp}: der Skimmer bleibt untätig"));
            }
            catch { }
        }

        private async Task ReceiveLoopAsync(ClientWebSocket ws, CancellationToken ct)
        {
            var buf = new byte[65536];
            var msg = new MemoryStream();
            while (!ct.IsCancellationRequested && ws.State == WebSocketState.Open)
            {
                var r = await ws.ReceiveAsync(new ArraySegment<byte>(buf), ct);
                if (r.MessageType == WebSocketMessageType.Close) break;
                msg.Write(buf, 0, r.Count);
                if (!r.EndOfMessage) continue;
                byte[] data = msg.GetBuffer();
                int len = (int)msg.Length;
                try
                {
                    if (r.MessageType == WebSocketMessageType.Text) OnText(Encoding.UTF8.GetString(data, 0, len));
                    else OnBinary(data, len);
                }
                catch (Exception ex) { Write(Lang.T("TCI messaggio non interpretato: ", "TCI message not understood: ", "Mensaje TCI no comprendido: ", "Message TCI non compris : ", "Непонятное сообщение TCI: ", "TCI-Nachricht nicht verstanden: ") + ex.Message); }
                msg.SetLength(0);
            }
        }

        // ================================================================ comandi ricevuti

        /// <summary>Interpreta uno o più comandi testuali (pubblico per i test).</summary>
        public void OnText(string text)
        {
            bool changed = false;
            foreach (string raw in text.Split(';'))
            {
                string item = raw.Trim();
                if (item.Length == 0 && raw.Length > 0 && raw.TrimStart().Length == 0) continue;
                if (item.Length == 0) continue;
                int colon = item.IndexOf(':');
                string name = (colon < 0 ? item : item.Substring(0, colon)).Trim().ToLowerInvariant();
                string[] a = colon < 0 ? Array.Empty<string>() : item.Substring(colon + 1).Split(',');
                for (int i = 0; i < a.Length; i++) a[i] = a[i].Trim();
                if (name == "cw_mon")
                {
                    // il carattere può essere uno spazio o un carattere riservato (sostituito come nelle macro)
                    string ch = colon < 0 ? " " : raw.Substring(raw.IndexOf(':') + 1);
                    ch = ch.Length == 0 ? " " : ch.Replace('^', ':').Replace('~', ',').Replace('*', ';');
                    try { CwMonitor?.Invoke(ch); } catch { }
                }
                changed |= Handle(name, a);
                try { Command?.Invoke(name, a); } catch { }
            }
            if (changed) Changed();
        }

        private bool Handle(string name, string[] a)
        {
            switch (name)
            {
                case "protocol": Protocol = string.Join(" ", a); return true;
                case "device": if (a.Length > 0) Device = a[0]; return true;
                case "modulations_list":
                    _modulations.Clear();
                    foreach (var m in a) if (m.Length > 0) _modulations.Add(m.ToLowerInvariant());
                    return true;
                case "ready":
                    if (!Ready)
                    {
                        Ready = true;
                        Status = Lang.T($"TCI {Endpoint} · {(Device.Length > 0 ? Device : "radio")} pronta", $"TCI {Endpoint} · {(Device.Length > 0 ? Device : "radio")} ready", $"TCI {Endpoint} · {(Device.Length > 0 ? Device : "radio")} lista", $"TCI {Endpoint} · {(Device.Length > 0 ? Device : "radio")} prête", $"TCI {Endpoint} · {(Device.Length > 0 ? Device : "радио")} готов", $"TCI {Endpoint} · {(Device.Length > 0 ? Device : "Funkgerät")} bereit");
                        Write(Lang.T($"TCI pronto: {Device} {Protocol}", $"TCI ready: {Device} {Protocol}", $"TCI listo: {Device} {Protocol}", $"TCI prêt : {Device} {Protocol}", $"TCI готов: {Device} {Protocol}", $"TCI bereit: {Device} {Protocol}").Trim());
                        _ = OnReadyAsync();
                    }
                    return true;
                case "vfo":
                    // VFO:ricevitore,canale,frequenza;
                    if (a.Length >= 3 && Rx(a[0]) && TryLong(a[2], out long f))
                    {
                        if (a[1] == "0") FreqA = f; else if (a[1] == "1") FreqB = f;
                        return true;
                    }
                    return false;
                case "dds":
                    if (a.Length >= 2 && Rx(a[0]) && TryLong(a[1], out long dds)) { DdsHz = dds; return true; }
                    return false;
                case "iq_samplerate":
                    if (a.Length >= 1 && TryInt(a[0], out int iqr)) { IqRate = iqr; return true; }
                    return false;
                case "modulation":
                    if (a.Length >= 2 && Rx(a[0])) { Modulation = a[1].ToLowerInvariant(); return true; }
                    return false;
                case "trx":
                    if (a.Length >= 2 && Rx(a[0])) { Trx = IsTrue(a[1]); return true; }
                    return false;
                case "split_enable":
                    if (a.Length >= 2 && Rx(a[0])) { Split = IsTrue(a[1]); return true; }
                    return false;
                case "xit_enable":
                    if (a.Length >= 2 && Rx(a[0])) { Xit = IsTrue(a[1]); return true; }
                    return false;
                case "xit_offset":
                    if (a.Length >= 2 && Rx(a[0]) && TryInt(a[1], out int xo)) { XitHz = xo; return true; }
                    return false;
                case "cw_macros_speed":
                    if (a.Length >= 1 && TryInt(a[^1], out int ms) && ms > 0) { CwMacrosSpeed = ms; return true; }
                    return false;
                case "cw_macros_delay":
                    if (a.Length >= 1 && TryInt(a[^1], out int md) && md >= 0) { CwMacrosDelay = md; return true; }
                    return false;
                case "cw_keyer_speed":
                    if (a.Length >= 1 && TryInt(a[^1], out int ks) && ks > 0) { CwKeyerSpeed = ks; return true; }
                    return false;
                case "audio_samplerate":
                    if (a.Length >= 1 && TryInt(a[0], out int sr)) { AudioRate = sr; return true; }
                    return false;
                case "rx_filter_band":
                    if (a.Length >= 3 && Rx(a[0]) && TryInt(a[1], out int lo) && TryInt(a[2], out int hi))
                    {
                        RxFilterLo = lo; RxFilterHi = hi; RxFilterKnown = true;
                        return true;
                    }
                    return false;
                case "rx_sensors":
                    // TCI 2.x: RX_SENSORS:ricevitore,dBm;
                    if (a.Length >= 2 && Rx(a[0]) && TryFloat(a[1], out float dbm)) { _rxDbm = dbm; _rxDbmAt = DateTime.UtcNow; }
                    return false;
                case "rx_channel_sensors":
                case "rx_smeter":
                    // RX_CHANNEL_SENSORS / RX_SMETER (TCI 1.x): ricevitore,canale,dBm;
                    if (a.Length >= 3 && Rx(a[0]) && a[1] == "0" && TryFloat(a[2], out float d2)) { _rxDbm = d2; _rxDbmAt = DateTime.UtcNow; }
                    return false;
                case "cw_macros_empty":
                    if (a.Length == 0 || Rx(a[0])) { try { CwQueueEmpty?.Invoke(); } catch { } }
                    return false;
            }
            return false;
        }

        private async Task OnReadyAsync()
        {
            await SendAsync("rx_sensors_enable:true,200;");
            if (AudioWanted) await StartAudioAsync();
            if (IqWanted > 0) await StartIqAsync(IqWanted);
            Changed();
        }

        public async Task StartAudioAsync()
        {
            await SendAsync($"audio_samplerate:{I(RequestedAudioRate)};");
            await SendAsync("audio_stream_sample_type:float32;");
            await SendAsync("audio_stream_channels:1;");
            await SendAsync($"audio_start:{I(_receiver)};");
            Write($"TCI audio di ricezione avviato (chiesti {RequestedAudioRate} Hz mono float32)");
        }

        /// <summary>Flusso IQ per lo skimmer: 48, 96 o 192 kHz (IQ_SAMPLERATE, IQ_START).</summary>
        public async Task StartIqAsync(int rate)
        {
            IqWanted = rate;
            await SendAsync($"iq_samplerate:{I(rate)};");
            await SendAsync($"iq_start:{I(_receiver)};");
            Write($"TCI flusso IQ avviato (chiesti {rate} Hz)");
        }

        public Task<bool> StopIqAsync() { IqWanted = 0; return SendAsync($"iq_stop:{I(_receiver)};"); }

        public Task<bool> StopAudioAsync() => SendAsync($"audio_stop:{I(_receiver)};");

        // ================================================================ comandi da mandare

        public async Task<bool> SendAsync(string command)
        {
            var ws = _ws;
            if (ws == null || ws.State != WebSocketState.Open) return false;
            await _sendLock.WaitAsync();
            try
            {
                await ws.SendAsync(Encoding.ASCII.GetBytes(command), WebSocketMessageType.Text, true, _cts.Token);
                return true;
            }
            catch { return false; }
            finally { _sendLock.Release(); }
        }

        /// <summary>Sposta il centro del panorama di ExpertSDR3 (DDS) e quindi dell'IQ; il VFO non cambia.</summary>
        public Task<bool> SetDdsAsync(long hz) => hz > 0 ? SendAsync($"dds:{I(_receiver)},{I(hz)};") : Task.FromResult(false);
        public Task<bool> SetFreqAAsync(long hz) { FreqA = hz; return SendAsync($"vfo:{I(_receiver)},0,{I(hz)};"); }
        /// <summary>VFO B: la frequenza di trasmissione in split.</summary>
        public Task<bool> SetFreqBAsync(long hz) { FreqB = hz; return SendAsync($"vfo:{I(_receiver)},1,{I(hz)};"); }
        /// <summary>XIT acceso: la trasmissione è spostata di <see cref="XitHz"/> dalla ricezione (XIT_ENABLE).</summary>
        public bool Xit { get; private set; }
        /// <summary>Spostamento della trasmissione in Hz (XIT_OFFSET).</summary>
        public int XitHz { get; private set; }

        /// <summary>
        /// Piccolo split per i pileup: la trasmissione si sposta di <paramref name="hz"/> rispetto alla ricezione
        /// (XIT di ExpertSDR3), e segue da sola il VFO.
        /// </summary>
        public async Task<bool> SetXitAsync(bool on, int hz)
        {
            hz = Math.Clamp(hz, -9999, 9999);
            XitHz = hz; Xit = on;
            bool ok = await SendAsync($"xit_offset:{I(_receiver)},{I(hz)};");
            return await SendAsync($"xit_enable:{I(_receiver)},{(on ? "true" : "false")};") && ok;
        }

        public Task<bool> SetModulationAsync(string mode) => SendAsync($"modulation:{I(_receiver)},{mode};");
        public Task<bool> SetTrxAsync(bool tx) => SendAsync($"trx:{I(_receiver)},{(tx ? "true" : "false")};");

        public Task<bool> SetSplitAsync(bool on) => SendAsync($"split_enable:{I(_receiver)},{(on ? "true" : "false")};");

        /// <summary>Velocità del keyer delle macro (1…60 WPM, CW_MACROS_SPEED).</summary>
        public Task<bool> SetCwMacrosSpeedAsync(int wpm)
        {
            wpm = Math.Clamp(wpm, 1, 60);
            CwMacrosSpeed = wpm;
            return SendAsync($"cw_macros_speed:{I(wpm)};");
        }

        /// <summary>
        /// Ritardo tra il passaggio in trasmissione (PTT) e il primo segno delle macro, in ms (CW_MACROS_DELAY):
        /// dà tempo ai relè dell'amplificatore e dell'antenna di commutare prima del CW.
        /// </summary>
        public Task<bool> SetCwMacrosDelayAsync(int ms)
        {
            ms = Math.Clamp(ms, 0, 1000);
            CwMacrosDelay = ms;
            return SendAsync($"cw_macros_delay:{I(ms)};");
        }

        /// <summary>Ultimo ritardo PTT → CW mandato o annunciato dalla radio (-1 = non noto).</summary>
        public int CwMacrosDelay { get; private set; } = -1;

        /// <summary>
        /// Trasmette un testo CW con il keyer di ExpertSDR3 (CW_MACROS). Valgono le regole della specifica:
        /// |SK| per le abbreviazioni unite, «&gt;» e «&lt;» per cambiare la velocità di 5 WPM.
        /// I caratteri riservati vengono sostituiti come chiede la specifica (: → ^, , → ~, ; → *).
        /// Più macro mandate di fila vengono messe in coda da ExpertSDR3.
        /// </summary>
        public Task<bool> SendCwAsync(string text)
        {
            string t = EscapeCw(text);
            return t.Length == 0 ? Task.FromResult(false) : SendAsync($"cw_macros:{I(_receiver)},{t};");
        }

        /// <summary>Ferma subito la trasmissione delle macro (CW_MACROS_STOP).</summary>
        public Task<bool> StopCwAsync() => SendAsync("cw_macros_stop;");

        /// <summary>Mostra un nominativo sul panorama di ExpertSDR3 (SPOT), per 10 minuti.</summary>
        /// <summary>Toglie uno spot dal panorama (SPOT_DELETE).</summary>
        public Task<bool> SpotDeleteAsync(string call) => SendAsync($"spot_delete:{EscapeCw(call).Replace(" ", "")};");

        public Task<bool> SpotAsync(string call, long hz, uint argb = 0xFF22A447, string text = "")
        {
            string c = EscapeCw(call).Replace(" ", "");
            if (c.Length == 0 || hz <= 0) return Task.FromResult(false);
            return SendAsync($"spot:{c},CW,{I(hz)},{argb.ToString(CultureInfo.InvariantCulture)},{(text.Length > 0 ? EscapeCw(text) : Brand.FileName)};");
        }

        /// <summary>Testo CW pronto per il TCI: maiuscolo, una riga, caratteri riservati sostituiti.</summary>
        public static string EscapeCw(string text)
        {
            var sb = new StringBuilder();
            foreach (char ch in (text ?? "").ToUpperInvariant())
            {
                sb.Append(ch switch
                {
                    ':' => '^',
                    ',' => '~',
                    ';' => '*',
                    '\r' or '\n' or '\t' => ' ',
                    _ => ch
                });
            }
            return sb.ToString().Trim();
        }

        // ================================================================ flussi binari

        private static uint U(byte[] d, int o) => BitConverter.ToUInt32(d, o);
        private static int Bytes(uint format) => format switch { 0 => 2, 1 => 3, 2 => 4, 3 => 4, _ => 0 };

        /// <summary>Blocco binario: intestazione Stream di 64 byte e campioni (pubblico per i test).</summary>
        public void OnBinary(byte[] d, int len)
        {
            if (len < 64) return;
            uint receiver = U(d, 0), rate = U(d, 4), format = U(d, 8), type = U(d, 24), channels = U(d, 28);
            if (receiver != _receiver) return;
            if (rate == 0) rate = 48000;
            if (type == 0) { OnIq(d, len, rate, format); return; }
            if (type != 1) return;   // RX_AUDIO_STREAM
            if (channels != 1 && channels != 2) channels = 2;
            int bps = Bytes(format);
            if (bps == 0) return;
            int frames = (len - 64) / (bps * (int)channels);
            if (frames <= 0) return;
            var mono = new float[frames];
            for (int i = 0; i < frames; i++)
                mono[i] = ReadSample(d, 64 + i * (int)channels * bps, format);   // canale sinistro
            if (AudioRate != rate) { AudioRate = (int)rate; }
            if (Interlocked.Increment(ref _audioBlocks) == 1)
                Write(Lang.T($"TCI: arriva l'audio ({rate} Hz, {channels} can., formato {format})", $"TCI: audio arriving ({rate} Hz, {channels} ch, format {format})", $"TCI: llega audio ({rate} Hz, {channels} can., formato {format})", $"TCI : l'audio arrive ({rate} Hz, {channels} can., format {format})", $"TCI: поступает звук ({rate} Гц, {channels} кан., формат {format})", $"TCI: Audio kommt an ({rate} Hz, {channels} Kan., Format {format})"));
            try { RxAudio?.Invoke(mono, frames, (int)rate); } catch { }
        }

        private float[] _iqBuf = Array.Empty<float>();

        /// <summary>IQ_STREAM: coppie I/Q (due canali) nel formato dell'intestazione.</summary>
        private void OnIq(byte[] d, int len, uint rate, uint format)
        {
            if (IqData == null) return;
            int bps = Bytes(format);
            if (bps == 0) return;
            int pairs = (len - 64) / (bps * 2);
            if (pairs <= 0) return;
            if (_iqBuf.Length < pairs * 2) _iqBuf = new float[pairs * 2];
            if (format == 3) Buffer.BlockCopy(d, 64, _iqBuf, 0, pairs * 8);
            else for (int i = 0; i < pairs * 2; i++) _iqBuf[i] = ReadSample(d, 64 + i * bps, format);
            if (IqRate != rate) IqRate = (int)rate;
            if (Interlocked.Increment(ref _iqBlocks) == 1)
                Write(Lang.T($"TCI: arriva il flusso IQ ({rate} Hz, formato {format})", $"TCI: IQ stream arriving ({rate} Hz, format {format})", $"TCI: llega el flujo IQ ({rate} Hz, formato {format})", $"TCI : le flux IQ arrive ({rate} Hz, format {format})", $"TCI: поступает поток IQ ({rate} Гц, формат {format})", $"TCI: IQ-Strom kommt an ({rate} Hz, Format {format})"));
            long center = IqCenterHz;
            if (DdsHz <= 0 && !_iqCenterWarned && center > 0)
            {
                _iqCenterWarned = true;
                string app = Brand.RadioApp;
                Write(Lang.T($"TCI: {app} non dice il centro dell'IQ (DDS): uso la frequenza del VFO",
                             $"TCI: {app} does not report the IQ centre (DDS): using the VFO frequency",
                             $"TCI: {app} no indica el centro del IQ (DDS): uso la frecuencia del VFO",
                             $"TCI : {app} n'indique pas le centre de l'IQ (DDS) : j'utilise la fréquence du VFO",
                             $"TCI: {app} не сообщает центр IQ (DDS): использую частоту VFO",
                             $"TCI: {app} meldet die IQ-Mitte (DDS) nicht: ich nutze die VFO-Frequenz"));
            }
            if (center <= 0) return;
            try { IqData?.Invoke(_iqBuf, pairs, (int)rate, center); } catch { }
        }

        /// <summary>Costruisce un blocco IQ_STREAM float32 (simulatore e test).</summary>
        public static byte[] BuildIqBlock(int receiver, int rate, ReadOnlySpan<float> iq, uint count = 0)
        {
            var d = new byte[64 + iq.Length * 4];
            void H(int idx, uint v) => BitConverter.TryWriteBytes(d.AsSpan(idx * 4), v);
            H(0, (uint)receiver); H(1, (uint)rate); H(2, 3); H(5, (uint)iq.Length); H(6, 0); H(7, 2); H(8, count);
            System.Runtime.InteropServices.MemoryMarshal.AsBytes(iq).CopyTo(d.AsSpan(64));
            return d;
        }

        private static float ReadSample(byte[] d, int o, uint format) => format switch
        {
            0 => BitConverter.ToInt16(d, o) / 32768f,
            1 => ((d[o] | (d[o + 1] << 8) | (d[o + 2] << 16)) << 8 >> 8) / 8388608f,
            2 => BitConverter.ToInt32(d, o) / 2147483648f,
            _ => BitConverter.ToSingle(d, o)
        };

        /// <summary>Costruisce un blocco RX_AUDIO_STREAM float32 (usato dal simulatore e dai test).</summary>
        public static byte[] BuildAudioBlock(int receiver, int rate, float[] samples, int channels = 1, uint count = 0)
        {
            int frames = samples.Length;
            var d = new byte[64 + frames * channels * 4];
            void H(int idx, uint v) => BitConverter.TryWriteBytes(d.AsSpan(idx * 4), v);
            H(0, (uint)receiver); H(1, (uint)rate); H(2, 3); H(3, 0); H(4, 0); H(5, (uint)(frames * channels)); H(6, 1); H(7, (uint)channels); H(8, count);
            for (int i = 0; i < frames; i++)
                for (int c = 0; c < channels; c++)
                    BitConverter.TryWriteBytes(d.AsSpan(64 + (i * channels + c) * 4), samples[i]);
            return d;
        }

        // ================================================================ utilità

        private bool Rx(string s) => TryInt(s, out int r) && r == _receiver;
        private static bool IsTrue(string s) => s.Equals("true", StringComparison.OrdinalIgnoreCase) || s == "1";
        private static string I(long v) => v.ToString(CultureInfo.InvariantCulture);
        private static bool TryLong(string s, out long v)
        {
            if (long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) return true;
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double d)) { v = (long)Math.Round(d); return true; }
            return false;
        }
        private static bool TryInt(string s, out int v)
        {
            if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) return true;
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double d)) { v = (int)Math.Round(d); return true; }
            return false;
        }
        private static bool TryFloat(string s, out float v) => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v);

        private void Write(string s) { try { Log?.Invoke(s); } catch { } }
        private void Changed() { try { StateChanged?.Invoke(); } catch { } }

        public void Dispose()
        {
            _cts.Cancel();
            try { _ws?.Abort(); } catch { }
        }
    }
}
