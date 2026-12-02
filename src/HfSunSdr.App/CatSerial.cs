// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later
#if MB1
using System;
using System.IO.Ports;
using System.Text;
using System.Threading;
using HfSunSdr.Cat;

namespace HfSunSdr.App
{
    /// <summary>
    /// Solo SunKeyMB1: porta CAT Kenwood su una COM fisica del retro dell'MB1 (per esempio verso un
    /// amplificatore SPE Expert). Risponde ai comandi che arrivano e, se chiesto, manda da sé la
    /// frequenza (IF;) ogni volta che la radio cambia frequenza, modo, split o TX.
    /// </summary>
    public sealed class CatSerial : IDisposable
    {
        private readonly SerialPort _port;
        private readonly KenwoodCat _cat;
        private readonly TciCatRig _rig;
        private readonly bool _autoSend;
        private readonly Timer _timer;
        private readonly object _lock = new();
        private string _last = "";

        public string PortName => _port.PortName;
        public int Baud => _port.BaudRate;
        public long Received => _cat.Received;
        public event Action<string>? Log;

        public CatSerial(TciCatRig rig, string port, int baud, string id, bool autoSend)
        {
            _rig = rig;
            _cat = new KenwoodCat(rig) { Id = string.IsNullOrWhiteSpace(id) ? "019" : id.Trim() };
            _autoSend = autoSend;
            // 8N1 senza controllo di flusso, come le radio Kenwood con il cavo dritto RS-232
            _port = new SerialPort(port, baud, Parity.None, 8, StopBits.One)
            {
                Handshake = Handshake.None,
                Encoding = Encoding.ASCII,
                DtrEnable = false,
                RtsEnable = false,
                ReadTimeout = 500,
                WriteTimeout = 1000,
            };
            _port.DataReceived += OnData;
            _port.Open();
            // frequenza mandata da sola: controllo ogni 100 ms, si scrive solo se è cambiato qualcosa
            _timer = new Timer(_ => Tick(), null, 500, 100);
        }

        /// <summary>Porte seriali presenti nel PC (COM1…COM4 sul retro dell'MB1).</summary>
        public static string[] Ports()
        {
            try { var p = SerialPort.GetPortNames(); Array.Sort(p, StringComparer.OrdinalIgnoreCase); return p; }
            catch { return Array.Empty<string>(); }
        }

        private void OnData(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string data = _port.ReadExisting();
                string reply;
                lock (_lock) reply = _cat.Feed(data);
                if (reply.Length > 0) Write(reply);
            }
            catch (Exception ex) { Log?.Invoke($"CAT {_port.PortName}: {ex.Message}"); }
        }

        private void Tick()
        {
            if (!_rig.Ready || !(_autoSend || _cat.AutoInfo > 0)) return;
            string info;
            lock (_lock) info = _cat.Info();
            if (info == _last) return;
            _last = info;
            Write(info);
        }

        private void Write(string s)
        {
            try { if (_port.IsOpen) _port.Write(s); }
            catch (Exception ex) { Log?.Invoke($"CAT {_port.PortName}: {ex.Message}"); }
        }

        public void Dispose()
        {
            _timer.Dispose();
            try { _port.DataReceived -= OnData; _port.Close(); } catch { }
            _port.Dispose();
        }
    }
}
#endif
