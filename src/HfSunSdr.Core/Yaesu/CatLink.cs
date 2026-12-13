// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.IO.Ports;
using System.Text;

namespace HfSunSdr.Yaesu
{
    /// <summary>Canale CAT verso la radio (la porta seriale; nei test una radio finta).</summary>
    public interface ICatLink : IDisposable
    {
        /// <summary>Testo ricevuto dalla radio, a pezzi come arriva.</summary>
        event Action<string>? Received;
        void Write(string command);
        /// <summary>Cosa controllare quando la radio non risponde.</summary>
        string NoReplyHint => Lang.T("controlla porta e «CAT RATE»", "check the port and \"CAT RATE\"", "comprueba el puerto y «CAT RATE»", "vérifiez le port et «CAT RATE»", "проверьте порт и «CAT RATE»", "Port und «CAT RATE» prüfen");
    }

    /// <summary>Come passa in trasmissione la radio quando il CW è manipolato con DTR/RTS.</summary>
    public enum PttMode
    {
        /// <summary>Comando CAT TX1/TX0.</summary>
        Cat = 0,
        /// <summary>Linea DTR della porta di manipolazione.</summary>
        Dtr = 1,
        /// <summary>Linea RTS della porta di manipolazione.</summary>
        Rts = 2,
        /// <summary>Nessun PTT: ci pensa il break-in della radio.</summary>
        None = 3,
    }

    /// <summary>Linea che manipola il CW (DTR o RTS di una porta seriale), con l'eventuale PTT sull'altra linea.</summary>
    public interface IKeyLine : IDisposable
    {
        void SetKey(bool down);
        /// <summary>Il PTT è su una linea di questa porta (non via CAT).</summary>
        bool HasPtt => false;
        void SetPtt(bool on) { }
    }

    /// <summary>
    /// Porta CAT su seriale (sul FTDX10 la «Enhanced COM Port» del cavo USB). 8 bit, nessuna parità, 2 bit di stop
    /// come vuole Yaesu (la radio accetta anche 1); RTS alto perché la radio con «CAT RTS» acceso lo controlla.
    /// </summary>
    public sealed class SerialCatLink : ICatLink
    {
        private readonly SerialPort _port;
        private readonly object _writeLock = new();
        public event Action<string>? Received;
        public string PortName => _port.PortName;
        public int Baud => _port.BaudRate;

        public SerialCatLink(string port, int baud)
        {
            _port = new SerialPort(port, baud, Parity.None, 8, StopBits.Two)
            {
                Handshake = Handshake.None,
                Encoding = Encoding.ASCII,
                ReadTimeout = 500,
                WriteTimeout = 1000,
            };
            _port.DataReceived += (_, _) =>
            {
                try
                {
                    string s = _port.ReadExisting();
                    if (s.Length > 0) Received?.Invoke(s);
                }
                catch { }
            };
            _port.Open();
            // RTS alto dopo l'apertura: se la porta non ha le linee (porta virtuale) il CAT funziona lo stesso
            try { _port.RtsEnable = true; } catch { }
        }

        public void Write(string command)
        {
            lock (_writeLock) _port.Write(command);
        }

        public void Dispose()
        {
            try { _port.Close(); } catch { }
            _port.Dispose();
        }

        /// <summary>
        /// Porta CAT automatica: prova le porte (prima quelle che si chiamano «Enhanced», salta le «Standard») e le
        /// velocità del menu «CAT RATE» (prima quella scelta), con «ID;»; usa la prima porta dove risponde una radio Yaesu.
        /// </summary>
        /// <summary>Porta e velocità che <see cref="Find"/> sta provando adesso («COM5 · 19200»); null quando non cerca. Per la riga di stato.</summary>
        public static volatile string? Probing;

        public static SerialCatLink Find(int baud, int waitMs = 300)
        {
            try { return FindCore(baud, waitMs); }
            finally { Probing = null; }
        }

        private static SerialCatLink FindCore(int baud, int waitMs)
        {
            var ports = ComPorts.List();
            ports.RemoveAll(p => p.IsStandard);
            ports.Sort((a, b) => b.IsEnhanced.CompareTo(a.IsEnhanced));
            var bauds = new System.Collections.Generic.List<int> { baud };
            foreach (int b in new[] { 38400, 19200, 9600, 4800 }) if (!bauds.Contains(b)) bauds.Add(b);
            foreach (var p in ports)
                foreach (int b in bauds)
                {
                    SerialCatLink? link = null;
                    Probing = $"{p.Port} · {b.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
                    try
                    {
                        link = new SerialCatLink(p.Port, b);
                        var got = new StringBuilder();
                        using var ev = new System.Threading.ManualResetEventSlim();
                        link.Received += t => { lock (got) { got.Append(t); if (got.ToString().Contains("ID0", StringComparison.Ordinal)) ev.Set(); } };
                        link.Write("ID;");
                        if (ev.Wait(waitMs)) return link;
                    }
                    catch { }
                    try { link?.Dispose(); } catch { }
                }
            throw new System.IO.IOException(Lang.T("nessuna porta risponde come una radio Yaesu (radio accesa, cavo USB, driver CP210x?)",
                "no port answers like a Yaesu radio (radio on, USB cable, CP210x driver?)",
                "ningún puerto responde como una radio Yaesu (¿radio encendida, cable USB, controlador CP210x?)",
                "aucun port ne répond comme une radio Yaesu (radio allumée, câble USB, pilote CP210x ?)",
                "ни один порт не отвечает как трансивер Yaesu (трансивер включён, USB-кабель, драйвер CP210x?)",
                "kein Port antwortet wie ein Yaesu-Funkgerät (Funkgerät an, USB-Kabel, CP210x-Treiber?)"));
        }

        /// <summary>Porte seriali del PC, in ordine.</summary>
        public static string[] Ports()
        {
            try { var p = SerialPort.GetPortNames(); Array.Sort(p, StringComparer.OrdinalIgnoreCase); return p; }
            catch { return Array.Empty<string>(); }
        }
    }

    /// <summary>
    /// Manipolazione con DTR o RTS di una porta seriale (sul FTDX10 la «Standard COM Port», con i menu della radio
    /// per KEYING e PTT sulle stesse linee); il PTT può stare sull'altra linea della stessa porta.
    /// </summary>
    public sealed class SerialKeyLine : IKeyLine
    {
        private readonly SerialPort _port;
        private readonly bool _rts;
        private readonly PttMode _ptt;
        public string PortName => _port.PortName;
        public bool HasPtt => _ptt is PttMode.Dtr or PttMode.Rts;

        public SerialKeyLine(string port, bool useRts, PttMode ptt = PttMode.Cat)
        {
            if ((ptt == PttMode.Rts && useRts) || (ptt == PttMode.Dtr && !useRts))
                throw new ArgumentException(Lang.T("KEY e PTT non possono stare sulla stessa linea", "KEY and PTT cannot share the same line", "KEY y PTT no pueden estar en la misma línea", "KEY et PTT ne peuvent pas être sur la même ligne", "KEY и PTT не могут быть на одной линии", "KEY und PTT können nicht auf derselben Leitung liegen"));
            _rts = useRts;
            _ptt = ptt;
            _port = new SerialPort(port, 9600, Parity.None, 8, StopBits.One) { Handshake = Handshake.None, DtrEnable = false, RtsEnable = false };
            _port.Open();
        }

        public void SetKey(bool down)
        {
            if (_rts) _port.RtsEnable = down; else _port.DtrEnable = down;
        }

        public void SetPtt(bool on)
        {
            if (_ptt == PttMode.Rts) _port.RtsEnable = on;
            else if (_ptt == PttMode.Dtr) _port.DtrEnable = on;
        }

        public void Dispose()
        {
            try { SetKey(false); } catch { }
            try { SetPtt(false); } catch { }
            try { _port.Close(); } catch { }
            _port.Dispose();
        }
    }
}
