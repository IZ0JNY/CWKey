// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Threading;
using System.Threading.Tasks;
using HfSunSdr.Dsp;
using HfSunSdr.Rig;

namespace HfSunSdr.Sdr
{
    /// <summary>
    /// La «radio» di CWK for RSP1A. Con una radio via CAT (<c>rig</c>) l'RSP1A dà solo l'IQ per lo skimmer e segue il
    /// VFO A; frequenza, audio e trasmissione restano della radio. Senza radio l'RSP1A fa tutto: il programma lo
    /// accorda e l'audio per il decodificatore viene dal suo IQ (CW, banda alta). Da solo non trasmette.
    /// </summary>
    public sealed class RspRadio : IRadio
    {
        private readonly IRadio? _rig;
        private readonly Func<int, long, ITunableIqSource> _open;
        private readonly int _pitch;
        private readonly object _lock = new();
        private readonly CancellationTokenSource _stop = new();
        private ITunableIqSource? _src;
        private CwDemodulator? _demod;
        private int _rate;
        private long _freq;
        private int _speed = 25, _delay = 30;
        private string _status = "", _lastError = "";
        private bool _started, _disposed;
        private long _lastIq;

        /// <param name="open">apre il ricevitore: frequenza di campionamento, centro in Hz</param>
        /// <param name="rate">banda dell'IQ: 48000, 96000 o 192000</param>
        /// <param name="freqHz">frequenza iniziale (senza radio)</param>
        /// <param name="pitchHz">nota CW dell'audio per il decodificatore (senza radio)</param>
        /// <param name="rig">radio via CAT, null se l'RSP1A lavora da solo</param>
        public RspRadio(Func<int, long, ITunableIqSource> open, int rate, long freqHz, int pitchHz, IRadio? rig = null)
        {
            _open = open; _rate = rate; _freq = freqHz; _pitch = pitchHz; _rig = rig;
            if (rig == null) return;
            rig.Log += Write;
            rig.StateChanged += () => { Follow(); StateChanged?.Invoke(); };
            rig.RxAudio += (x, n, r) => RxAudio?.Invoke(x, n, r);
            rig.CwMonitor += c => CwMonitor?.Invoke(c);
            rig.CwQueueEmpty += () => CwQueueEmpty?.Invoke();
        }

        public event Action<string>? Log;
        public event Action? StateChanged;
        public event Action<float[], int, int>? RxAudio;
        public event Action<float[], int, int, long>? IqData;
        public event Action<string>? CwMonitor;
        public event Action? CwQueueEmpty;

        /// <summary>La radio via CAT, se c'è.</summary>
        public IRadio? Rig => _rig;
        /// <summary>Il ricevitore è aperto e manda IQ.</summary>
        public bool RspOpen => _src != null;
        public string LinkName => _rig?.LinkName ?? "SDRplay";
        public string Endpoint => _rig?.Endpoint ?? "USB";
        public string Status => _rig?.Status ?? _status;
        public bool Connected => _rig?.Connected ?? _src != null;
        public bool Ready => _rig?.Ready ?? _src != null;
        public string Device => _rig == null ? _src?.Name ?? "" : _src == null ? _rig.Device : _rig.Device + " + RSP1A";
        public long FreqA => _rig?.FreqA ?? Interlocked.Read(ref _freq);
        public long FreqB => _rig?.FreqB ?? 0;
        public string Modulation => _rig?.Modulation ?? "cw";
        public bool Trx => _rig?.Trx ?? false;
        public bool Split => _rig?.Split ?? false;
        public bool Xit => _rig?.Xit ?? false;
        public bool IsCw => _rig?.IsCw ?? true;
        public bool IsCwLower => _rig?.IsCwLower ?? false;
        public int CwMacrosSpeed => _rig?.CwMacrosSpeed ?? _speed;
        public int CwMacrosDelay => _rig?.CwMacrosDelay ?? _delay;
        public int CwPitchHz => _rig?.CwPitchHz ?? _pitch;
        public bool RxFilterKnown => _rig?.RxFilterKnown ?? false;
        public int RxFilterLo => _rig?.RxFilterLo ?? 0;
        public int RxFilterHi => _rig?.RxFilterHi ?? 0;
        public float RxDbm => _rig?.RxDbm ?? float.NaN;

        public void Start()
        {
            if (_started) return;
            _started = true;
            _rig?.Start();
            _ = Task.Run(OpenLoop);
        }

        /// <summary>Apre l'RSP1A e, se manca o è occupato, riprova ogni 3 secondi.</summary>
        private async Task OpenLoop()
        {
            while (!_stop.IsCancellationRequested)
            {
                // staccato dall'USB o fermo da 5 secondi: si chiude e si riapre
                if (_src != null && Environment.TickCount64 - Interlocked.Read(ref _lastIq) > 5000)
                {
                    Write(Lang.T("L'RSP1A non manda più dati: lo riapro", "The RSP1A sends no more data: reopening it", "El RSP1A ya no envía datos: lo vuelvo a abrir", "Le RSP1A n'envoie plus de données : je le rouvre", "RSP1A больше не передаёт данные: открываю снова", "Der RSP1A sendet keine Daten mehr: wird neu geöffnet"));
                    CloseSource();
                    StateChanged?.Invoke();
                }
                long f = FreqA;
                // con la radio si aspetta la sua frequenza prima di accordare
                if (_src == null && f > 0) TryOpen(f);
                try { await Task.Delay(_src == null && f <= 0 ? 300 : 3000, _stop.Token); } catch { return; }
            }
        }

        private void TryOpen(long freq)
        {
            try
            {
                lock (_lock)
                {
                    if (_disposed || _src != null) return;
                    var s = _open(_rate, Centre(freq, _rate));
                    s.Iq += OnIq;
                    s.Log += Write;
                    if (_rig == null) _demod = new CwDemodulator(s.SampleRate, _pitch);
                    try { s.Start(); } catch { s.Dispose(); _demod = null; throw; }
                    Interlocked.Exchange(ref _lastIq, Environment.TickCount64);
                    _src = s;
                }
                _lastError = ""; _status = _src.Name;
                Write(Lang.T($"{_src.Name} aperto, {_rate / 1000} kHz", $"{_src.Name} open, {_rate / 1000} kHz", $"{_src.Name} abierto, {_rate / 1000} kHz", $"{_src.Name} ouvert, {_rate / 1000} kHz", $"{_src.Name} открыт, {_rate / 1000} кГц", $"{_src.Name} geöffnet, {_rate / 1000} kHz"));
                Follow();
            }
            catch (Exception ex)
            {
                _status = ex.Message;
                if (ex.Message != _lastError) { _lastError = ex.Message; Write(ex.Message); }
            }
            StateChanged?.Invoke();
        }

        /// <summary>
        /// Il ricevitore si centra un ottavo di banda sopra la frequenza ascoltata: proprio al centro c'è la continua
        /// dell'RSP1A (IF zero), che coprirebbe la stazione, e lo skimmer lì non legge. I 370 Hz evitano i kHz tondi, dove le stazioni stanno più spesso.
        /// </summary>
        public static long Centre(long hz, int rate) => hz + rate / 8 + 370;

        /// <summary>
        /// Il centro resta fermo finché la frequenza ascoltata sta nell'80 % centrale della banda: così lo skimmer non
        /// ricomincia a ogni piccolo spostamento.
        /// </summary>
        private void Follow()
        {
            long f = FreqA;
            var s = _src;
            if (s == null || f <= 0 || Math.Abs(f - s.CenterHz) <= 0.4 * s.SampleRate) return;
            try { s.Tune(Centre(f, s.SampleRate)); } catch (Exception ex) { Write($"SDRplay: {ex.Message}"); }
        }

        private void OnIq(float[] iq, int pairs, int rate)
        {
            var s = _src;
            if (s == null) return;
            Interlocked.Exchange(ref _lastIq, Environment.TickCount64);
            long center = s.CenterHz;
            var d = _demod;
            if (d != null)
            {
                d.OffsetHz = FreqA - center;
                int n = d.Process(iq, pairs, out var audio);
                if (n > 0) RxAudio?.Invoke(audio, n, d.OutRate);
            }
            IqData?.Invoke(iq, pairs, rate, center);
        }

        private void Write(string s) => Log?.Invoke(s);

        public Task<bool> SetFreqAAsync(long hz)
        {
            if (_rig != null) return _rig.SetFreqAAsync(hz);
            if (hz < 10_000 || hz > 2_000_000_000) return Task.FromResult(false);
            Interlocked.Exchange(ref _freq, hz);
            Follow();
            StateChanged?.Invoke();
            return Task.FromResult(true);
        }

        private static Task<bool> No => Task.FromResult(false);
        public Task<bool> SetFreqBAsync(long hz) => _rig?.SetFreqBAsync(hz) ?? No;
        public Task<bool> SetSplitAsync(bool on) => _rig?.SetSplitAsync(on) ?? No;
        public Task<bool> SetXitAsync(bool on, int hz) => _rig?.SetXitAsync(on, hz) ?? No;
        public Task<bool> SetModulationAsync(string mode) => _rig?.SetModulationAsync(mode) ?? No;
        public Task<bool> SetTrxAsync(bool tx) => _rig?.SetTrxAsync(tx) ?? No;
        public Task<bool> SetCwMacrosSpeedAsync(int wpm) { if (_rig != null) return _rig.SetCwMacrosSpeedAsync(wpm); _speed = wpm; return Task.FromResult(true); }
        public Task<bool> SetCwMacrosDelayAsync(int ms) { if (_rig != null) return _rig.SetCwMacrosDelayAsync(ms); _delay = ms; return Task.FromResult(true); }
        public Task<bool> SendCwAsync(string text) => _rig?.SendCwAsync(text) ?? No;
        public Task<bool> StopCwAsync() => _rig?.StopCwAsync() ?? No;
        public Task<bool> SpotAsync(string call, long hz, uint argb = 0xFF22A447, string text = "") => _rig?.SpotAsync(call, hz, argb, text) ?? No;
        public Task<bool> SpotDeleteAsync(string call) => _rig?.SpotDeleteAsync(call) ?? No;

        /// <summary>Banda dello skimmer: se cambia, il ricevitore si riapre con la nuova.</summary>
        public Task StartIqAsync(int rate) => Task.Run(() =>
        {
            if (rate == _rate || rate <= 0) return;
            CloseSource();
            _rate = rate;
            if (_started && FreqA > 0) TryOpen(FreqA);
        });

        /// <summary>L'IQ resta acceso: senza radio serve anche al decodificatore.</summary>
        public Task<bool> StopIqAsync() => Task.FromResult(true);

        private void CloseSource()
        {
            ITunableIqSource? s;
            lock (_lock) { s = _src; _src = null; _demod = null; }
            if (s == null) return;
            s.Iq -= OnIq; s.Log -= Write;
            s.Dispose();
        }

        public void Dispose()
        {
            lock (_lock) { if (_disposed) return; _disposed = true; }
            _stop.Cancel();
            CloseSource();
            _rig?.Dispose();
        }
    }

    /// <summary>
    /// Da IQ ad audio CW: porta la stazione a <see cref="OffsetHz"/> dal centro in continua, filtra a ±1,3 kHz circa e la
    /// rimette alla nota scelta. Si tiene solo la banda laterale alta, quindi non c'è immagine a specchio.
    /// </summary>
    public sealed class CwDemodulator
    {
        private readonly IqShifter _down;
        private readonly IqShifter _up;
        private readonly FirDecimator _first, _second;
        private readonly double _pitch;
        private float[] _a = Array.Empty<float>(), _b = Array.Empty<float>(), _c = Array.Empty<float>(), _audio = Array.Empty<float>();

        public int OutRate => 12000;
        public double OffsetHz { get => _down.ShiftHz + _bias; set => _down.ShiftHz = value - _bias; }
        // il filtro è centrato 700 Hz sopra la nota: l'audio va da circa zero a 2,6 kHz, mai sotto lo zero
        private readonly double _bias;

        public CwDemodulator(int rate, double pitchHz)
        {
            if (rate % 24000 != 0) throw new ArgumentException($"IQ a {rate} Hz non previsto");
            _pitch = pitchHz;
            const double mid = 1350;
            _bias = pitchHz - mid;
            _down = new IqShifter(rate);
            _up = new IqShifter(OutRate) { ShiftHz = -mid };
            _first = new FirDecimator(rate / 24000, 0.36 * 24000 / rate, rate / 24000 * 24 + 1);
            _second = new FirDecimator(2, 1300.0 / 24000, 161);
        }

        /// <summary>Restituisce i campioni audio (mono, 12 kHz) pronti in <paramref name="audio"/>.</summary>
        public int Process(float[] iq, int pairs, out float[] audio)
        {
            int need = 2 * pairs;
            if (_a.Length < need) { _a = new float[need]; _b = new float[need + 2]; _c = new float[need + 2]; _audio = new float[pairs + 1]; }
            Array.Copy(iq, _a, need);
            _down.Process(_a, pairs);
            int n = _first.Process(_a, pairs, _b);
            n = _second.Process(_b, n, _c);
            _up.Process(_c, n);
            for (int i = 0; i < n; i++) _audio[i] = _c[2 * i];
            audio = _audio;
            return n;
        }
    }
}
