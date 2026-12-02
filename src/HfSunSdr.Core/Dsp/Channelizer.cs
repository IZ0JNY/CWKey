// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;

namespace HfSunSdr.Dsp
{
    /// <summary>
    /// Estrae un canale dal flusso IQ e lo porta in audio a 3200 Hz con il segnale a 800 Hz, come lo vuole DeepCW:
    /// conversione con un fasore rotante, CIC del terzo ordine fino a circa 16 kHz, FIR passa basso (±400 Hz) con
    /// decimazione fino a 3200 Hz, poi spostamento di +800 Hz e parte reale (a 3200 Hz è una rotazione di un quarto di giro).
    /// </summary>
    public sealed class ChannelDownconverter
    {
        public const int OutRate = DeepCwModel.SampleRate;
        public const double AudioHz = 800;
        private readonly int _r1, _r2;
        private readonly double _gain1;
        private double _c = 1, _s, _wc, _ws;
        private int _renorm;
        // CIC: tre integratori e tre derivatori per I e Q, in interi a 64 bit (il traboccamento si annulla
        // nei derivatori: è aritmetica modulo 2^64, esatta per sempre; in virgola mobile si perderebbe precisione)
        private const double Scale = 1 << 28;
        private long _i1, _i2, _i3, _q1, _q2, _q3;
        private long _di1, _di2, _di3, _dq1, _dq2, _dq3;
        private int _n1;
        // FIR a ~16 kHz
        private readonly float[] _taps;
        private readonly float[] _hi, _hq;
        private int _hp, _n2;
        private int _quarter;
        private float[] _out = new float[256];

        /// <summary>Frequenza del canale nel flusso IQ (Hz dal centro, senza tener conto dello specchio).</summary>
        public double MixHz { get; }

        public ChannelDownconverter(int inRate, double mixHz)
        {
            MixHz = mixHz;
            _r1 = Math.Max(1, (int)Math.Round(inRate / 16000.0));
            double mid = (double)inRate / _r1;
            _r2 = Math.Max(1, (int)Math.Round(mid / OutRate));
            _gain1 = 1.0 / ((double)_r1 * _r1 * _r1) / Scale;
            double w = -2 * Math.PI * mixHz / inRate;
            _wc = Math.Cos(w); _ws = Math.Sin(w);
            int n = 127;
            _taps = new float[n];
            double fc = 400 / mid, sum = 0;
            for (int i = 0; i < n; i++)
            {
                double k = i - (n - 1) / 2.0;
                double sinc = k == 0 ? 2 * fc : Math.Sin(2 * Math.PI * fc * k) / (Math.PI * k);
                double win = 0.54 - 0.46 * Math.Cos(2 * Math.PI * i / (n - 1));
                _taps[i] = (float)(sinc * win); sum += _taps[i];
            }
            for (int i = 0; i < n; i++) _taps[i] = (float)(_taps[i] / sum);
            _hi = new float[n * 2]; _hq = new float[n * 2];   // doppio per leggere senza modulo
        }

        /// <summary>IQ alternati; restituisce l'audio prodotto (valido fino alla chiamata successiva).</summary>
        public ReadOnlySpan<float> Process(ReadOnlySpan<float> iq, int pairs)
        {
            int need = pairs / Math.Max(1, _r1 * _r2) + 4;
            if (_out.Length < need) _out = new float[need * 2];
            int o = 0, n = _taps.Length;
            for (int p = 0; p < pairs; p++)
            {
                double x = iq[2 * p], y = iq[2 * p + 1];
                double re = x * _c - y * _s, im = x * _s + y * _c;
                double nc = _c * _wc - _s * _ws; _s = _c * _ws + _s * _wc; _c = nc;
                if (++_renorm >= 4096) { _renorm = 0; double g = 1 / Math.Sqrt(_c * _c + _s * _s); _c *= g; _s *= g; }
                long li = (long)(re * Scale), lq = (long)(im * Scale);
                unchecked
                {
                    _i1 += li; _i2 += _i1; _i3 += _i2;
                    _q1 += lq; _q2 += _q1; _q3 += _q2;
                }
                if (++_n1 < _r1) continue;
                _n1 = 0;
                long a, b, ci, cq;
                unchecked
                {
                    a = _i3 - _di1; _di1 = _i3; b = a - _di2; _di2 = a; ci = b - _di3; _di3 = b;
                    a = _q3 - _dq1; _dq1 = _q3; b = a - _dq2; _dq2 = a; cq = b - _dq3; _dq3 = b;
                }
                float vi = (float)(ci * _gain1), vq = (float)(cq * _gain1);
                _hi[_hp] = vi; _hi[_hp + n] = vi;
                _hq[_hp] = vq; _hq[_hp + n] = vq;
                _hp = (_hp + 1) % n;
                if (++_n2 < _r2) continue;
                _n2 = 0;
                float si = 0, sq = 0;
                for (int k = 0; k < n; k++) { float t = _taps[k]; si += t * _hi[_hp + k]; sq += t * _hq[_hp + k]; }
                // ×e^{jπn/2} e parte reale
                float v = (_quarter & 3) switch { 0 => si, 1 => -sq, 2 => -si, _ => sq };
                _quarter++;
                _out[o++] = v;
            }
            return _out.AsSpan(0, o);
        }
    }
}
