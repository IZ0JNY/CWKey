// CWK Aurora: decodificatore per il CW a spettro allargato
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using HfSunSdr.App;
using HfSunSdr.Dsp;
using HfSunSdr.Rig;

namespace HfSunSdr.Aurora
{
    /// <summary>Audio della radio → testo: solo la catena AURORA, niente skimmer e niente decodificatore normale.</summary>
    public sealed class AuroraEngine : IDisposable
    {
        public const int Rate = AuroraDetector.Rate;
        private readonly AuroraSettings _s;
        private readonly DeepCwModel? _model;
        private StreamResampler? _rs;
        private long _samples;
        private readonly float[] _rec = new float[Rate * 90];
        private int _recPos;
        private volatile bool _reset;

        public AuroraDetector Detector { get; } = new();
        public AuroraReader Reader { get; }
        public Spectrum Spectrum { get; } = new() { Wide = true };
        public IRadio? Radio { get; private set; }
        /// <summary>Per le prove: una radio finta al posto dell'Icom.</summary>
        public Func<IRadio>? RadioFactory { get; set; }

        public readonly ConcurrentQueue<IReadOnlyList<AuroraChar>> Text = new();
        public readonly ConcurrentQueue<DeepCwChar> Marks = new();
        public readonly ConcurrentQueue<(float[] row, double t)> Rows = new();
        public readonly ConcurrentQueue<string> Sent = new();
        public readonly ConcurrentQueue<string> Log = new();

        public AuroraEngine(AuroraSettings s)
        {
            _s = s;
            try { _model = DeepCwModel.TryLoad(); } catch (Exception ex) { Log.Enqueue(ex.Message); }
            Detector.ManualWidthHz = s.BandHz;
            Reader = new AuroraReader(Detector, _model);
            Reader.Chars += l =>
            {
                Text.Enqueue(l);
                double now = (double)_samples / Rate;
                foreach (var c in l) if (c.Text != " ") Marks.Enqueue(new DeepCwChar(c.Text, now - (Detector.Ticks - c.Tick) * AuroraDetector.TickMs / 1000));
            };
            Spectrum.Row += r => { if (Rows.Count < 128) Rows.Enqueue(((float[])(Spectrum.WideRow ?? r).Clone(), (double)_samples / Rate)); };
        }

        // ---- registrazione da file, al posto della radio
        /// <summary>Quante volte più in fretta del vero si legge una registrazione.</summary>
        public const int FileSpeed = 10;
        private CancellationTokenSource? _file;
        /// <summary>Nome del file aperto (vuoto = nessuno), secondi già letti e durata.</summary>
        public string FileName { get; private set; } = "";
        public double FileAt { get; private set; }
        public double FileLength { get; private set; }

        /// <summary>Legge una registrazione (<see cref="AudioFile"/>): la radio si scollega, il testo esce come da un segnale vivo. Finisce quando il file è finito.</summary>
        public async Task ReadFileAsync(string name, float[] x)
        {
            Disconnect();
            var cts = _file = new CancellationTokenSource();
            FileName = name; FileAt = 0; FileLength = (double)x.Length / Rate;
            _reset = true;
            await Task.Run(async () =>
            {
                const int block = Rate / 50;
                var sw = Stopwatch.StartNew();
                for (int i = 0; i < x.Length && !cts.IsCancellationRequested; i += block)
                {
                    int n = Math.Min(block, x.Length - i);
                    OnAudio(x[i..(i + n)], n, Rate);
                    FileAt = (double)(i + n) / Rate;
                    double ahead = FileAt * 1000 / FileSpeed - sw.ElapsedMilliseconds;
                    if (ahead > 15) await Task.Delay((int)ahead);
                }
                if (!cts.IsCancellationRequested) lock (_audio) Reader.Flush();   // le ultime lettere, che dal vivo aspettano altro audio
            });
        }

        public void Connect()
        {
            Disconnect();
            _reset = true;
            var r = RadioFactory != null ? RadioFactory() : new IcomClient(_s.ComPort, false, _s.Radio is "ic705" or "ic9700", _s.Radio == "ic905", _s.Radio == "ic9700")
            {
                AudioDevice = _s.AudioDevice,
                NetHost = _s.Net ? _s.Host.Trim() : "", NetPort = _s.NetPort, NetUser = _s.User, NetPass = _s.Password,
            };
            r.Log += l => Log.Enqueue(l);
            r.CwMonitor += c => Sent.Enqueue(c);
            r.RxAudio += OnAudio;
            Radio = r;
            r.Start();
        }

        /// <summary>Scollega la radio e chiude il file, se ce n'è uno.</summary>
        public void Disconnect()
        {
            _file?.Cancel(); _file = null; FileName = "";
            var r = Radio;
            Radio = null;
            r?.Dispose();
        }

        private readonly object _audio = new();

        private void OnAudio(float[] x, int count, int rate) { lock (_audio) Process(x, count, rate); }

        private void Process(float[] x, int count, int rate)
        {
            float[] y;
            if (rate == Rate) y = count == x.Length ? x : x[..count];
            else
            {
                if (_rs == null || _rs.InRate != rate) _rs = new StreamResampler(rate, Rate);
                y = _rs.Process(x, count);
            }
            _samples += y.Length;
            lock (_rec) foreach (float v in y) { _rec[_recPos] = v; _recPos = (_recPos + 1) % _rec.Length; }
            Spectrum.Process(y, y.Length);
            if (Radio?.Trx == true) return;              // in trasmissione l'audio non è quello della banda
            if (_reset) { _reset = false; Detector.Reset(); Reader.Restart(); }
            Detector.Process(y, y.Length);
        }

        /// <summary>Gli ultimi secondi di audio ricevuto.</summary>
        public float[] LastAudio(int seconds)
        {
            lock (_rec)
            {
                int n = (int)Math.Min(_rec.Length, Math.Min(_samples, (long)seconds * Rate));
                var a = new float[n];
                for (int i = 0; i < n; i++) a[i] = _rec[(_recPos - n + i + _rec.Length) % _rec.Length];
                return a;
            }
        }

        /// <summary>Il modello non si libera qui: l'ultimo blocco di audio può essere ancora in lavorazione, e il programma sta per chiudersi.</summary>
        public void Dispose() => Disconnect();
    }
}
