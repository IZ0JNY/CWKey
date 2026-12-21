// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later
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
    /// frequenza (IF;) di continuo: subito quando la radio cambia frequenza, modo, split o TX, e
    /// comunque ogni 200 ms anche se non cambia niente.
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
        private long _lastSent;
        private readonly object _writeLock = new();
        private int _ticking;
        // per il registro: frequenze mandate, scritture fallite, ultimo riepilogo
        private long _sent, _failed, _lastReport = Environment.TickCount64, _sentAtReport, _rxAtReport;
        private bool _wasReady = true;
        /// <summary>Con l'invio automatico la frequenza si ripete almeno ogni 200 ms (Ivan: «il CAT deve mandare frequenza continuamente»;
        /// 2026-12-21: «mandiamogli la frequenza più frequentemente», prima era 500 ms).</summary>
        private const int RepeatMs = 200;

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
            // frequenza mandata da sola: controllo ogni 100 ms, si scrive subito se è cambiato qualcosa, altrimenti ogni 500 ms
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
            // un solo giro alla volta: se una scrittura è lenta il timer non ne avvia un altro sopra
            if (Interlocked.Exchange(ref _ticking, 1) == 1) return;
            try
            {
                long t = Environment.TickCount64;
                if (t - _lastReport >= 60_000)
                {
                    Log?.Invoke($"CAT {_port.PortName}: nell'ultimo minuto {_sent - _sentAtReport} frequenze mandate da sola, {_cat.Received - _rxAtReport} comandi ricevuti, scritture fallite in tutto {_failed}, porta {(_port.IsOpen ? "aperta" : "CHIUSA")}");
                    _lastReport = t; _sentAtReport = _sent; _rxAtReport = _cat.Received;
                }
                bool ready = _rig.Ready;
                if (ready != _wasReady) { _wasReady = ready; Log?.Invoke($"CAT {_port.PortName}: {(ready ? "radio di nuovo pronta, riprendo a mandare la frequenza" : "radio non pronta (TCI scollegato?): frequenza NON mandata finché non torna")}"); }
                if (!ready || !(_autoSend || _cat.AutoInfo > 0)) return;
                string info;
                lock (_lock) info = _cat.Info();
                long now = Environment.TickCount64;
                if (info == _last && now - _lastSent < RepeatMs - 50) return;   // il timer batte ogni 100 ms: margine per non slittare a 300 ms
                _last = info;
                _lastSent = now;
                if (Write(info)) _sent++;
            }
            catch (Exception ex) { Log?.Invoke($"CAT {_port.PortName}: {ex.Message}"); }
            finally { Volatile.Write(ref _ticking, 0); }
        }

        private bool Write(string s)
        {
            // risposte e invio automatico arrivano da due thread diversi: mai due comandi mescolati sul filo
            try { lock (_writeLock) { if (!_port.IsOpen) return false; _port.Write(s); return true; } }
            catch (Exception ex) { _failed++; Log?.Invoke($"CAT {_port.PortName}: scrittura fallita ({ex.Message})"); return false; }
        }

        public void Dispose()
        {
            _timer.Dispose();
            try { _port.DataReceived -= OnData; _port.Close(); } catch { }
            _port.Dispose();
        }
    }
}
