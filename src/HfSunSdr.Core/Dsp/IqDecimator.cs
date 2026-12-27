// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;

namespace HfSunSdr.Dsp
{
    /// <summary>FIR complesso con decimazione intera (calcola solo i campioni di uscita).</summary>
    public sealed class FirDecimator
    {
        private readonly float[] _taps;
        private readonly float[] _hi, _hq;
        private readonly int _factor;
        private int _hp, _n;

        public int Factor => _factor;

        /// <param name="factor">decimazione</param>
        /// <param name="cutoff">frequenza di taglio relativa all'ingresso (0…0,5)</param>
        /// <param name="taps">lunghezza del filtro (dispari)</param>
        public FirDecimator(int factor, double cutoff, int taps)
        {
            _factor = Math.Max(1, factor);
            _taps = Design(cutoff, taps | 1);
            int n = _taps.Length;
            _hi = new float[n * 2]; _hq = new float[n * 2];
        }

        /// <summary>Passa basso a finestra di Blackman, guadagno 1 in continua.</summary>
        public static float[] Design(double cutoff, int n)
        {
            var t = new float[n];
            double sum = 0;
            for (int i = 0; i < n; i++)
            {
                double k = i - (n - 1) / 2.0;
                double sinc = k == 0 ? 2 * cutoff : Math.Sin(2 * Math.PI * cutoff * k) / (Math.PI * k);
                double w = 0.42 - 0.5 * Math.Cos(2 * Math.PI * i / (n - 1)) + 0.08 * Math.Cos(4 * Math.PI * i / (n - 1));
                t[i] = (float)(sinc * w); sum += t[i];
            }
            for (int i = 0; i < n; i++) t[i] = (float)(t[i] / sum);
            return t;
        }

        /// <summary>IQ alternati in ingresso, IQ alternati in uscita; restituisce le coppie scritte.</summary>
        public int Process(ReadOnlySpan<float> iq, int pairs, Span<float> output)
        {
            int n = _taps.Length, o = 0;
            for (int p = 0; p < pairs; p++)
            {
                float vi = iq[2 * p], vq = iq[2 * p + 1];
                _hi[_hp] = vi; _hi[_hp + n] = vi;
                _hq[_hp] = vq; _hq[_hp + n] = vq;
                _hp = (_hp + 1) % n;
                if (++_n < _factor) continue;
                _n = 0;
                float si = 0, sq = 0;
                for (int k = 0; k < n; k++) { float c = _taps[k]; si += c * _hi[_hp + k]; sq += c * _hq[_hp + k]; }
                output[2 * o] = si; output[2 * o + 1] = sq;
                o++;
            }
            return o;
        }
    }

    /// <summary>
    /// Sposta in frequenza un flusso IQ (moltiplica per e^(−j2π·f·t)): un segnale a <see cref="ShiftHz"/> finisce in continua.
    /// Oscillatore a rotazione con fase continua tra un blocco e l'altro.
    /// </summary>
    public sealed class IqShifter
    {
        private readonly int _rate;
        private double _c = 1, _s = 0;
        private int _renorm;
        public IqShifter(int rate) { _rate = rate; }
        public double ShiftHz { get; set; }

        /// <summary>Sposta sul posto le prime <paramref name="pairs"/> coppie IQ.</summary>
        public void Process(Span<float> iq, int pairs)
        {
            if (ShiftHz == 0) return;
            double w = -2 * Math.PI * ShiftHz / _rate, dc = Math.Cos(w), ds = Math.Sin(w);
            double c = _c, sn = _s;
            for (int p = 0; p < pairs; p++)
            {
                float i = iq[2 * p], q = iq[2 * p + 1];
                iq[2 * p] = (float)(i * c - q * sn);
                iq[2 * p + 1] = (float)(i * sn + q * c);
                double nc = c * dc - sn * ds; sn = c * ds + sn * dc; c = nc;
            }
            if (++_renorm >= 16) { double m = Math.Sqrt(c * c + sn * sn); c /= m; sn /= m; _renorm = 0; }
            _c = c; _s = sn;
        }
    }

    /// <summary>
    /// Porta un flusso IQ largo (per esempio 1,92 MHz dell'IC-7610) alla frequenza dello skimmer (48, 96 o 192 kHz)
    /// con una catena di FIR decimatori: prima ÷5 o ÷4, poi ÷2 quante volte serve.
    /// </summary>
    public sealed class IqDecimator
    {
        private readonly List<FirDecimator> _stages = new();
        private float[] _a = Array.Empty<float>(), _b = Array.Empty<float>();
        public int InRate { get; }
        public int OutRate { get; }

        public IqDecimator(int inRate, int outRate)
        {
            InRate = inRate;
            int total = Math.Max(1, (int)Math.Round((double)inRate / outRate));
            OutRate = inRate / total;
            // fattori: prima 5 e 3 (stadi larghi e corti), poi i ÷2; l'ultimo stadio fa la pulizia fine
            var factors = new List<int>();
            int left = total;
            foreach (int f in new[] { 5, 3 }) while (left % f == 0 && left > f) { factors.Add(f); left /= f; }
            while (left % 2 == 0 && left > 1) { factors.Add(2); left /= 2; }
            if (left > 1) factors.Add(left);
            int rate = inRate;
            // banda utile finale: ±0,45 dell'uscita
            double keep = 0.45 * OutRate;
            for (int i = 0; i < factors.Count; i++)
            {
                int f = factors[i];
                int outR = rate / f;
                bool last = i == factors.Count - 1;
                double cut, trans;
                if (last) { cut = 0.46 * outR / (double)rate; trans = 0.08 * outR; }
                else { cut = Math.Min(0.5 / f, (outR - keep) / (double)rate); trans = outR - 2 * keep; }
                _stages.Add(new FirDecimator(f, cut, Taps(rate, trans, last ? 63 : 31)));
                rate = outR;
            }
        }

        private static int Taps(int rate, double transitionHz, int min)
        {
            if (transitionHz <= 0) return 127;
            int n = (int)Math.Ceiling(5.5 * rate / transitionHz);
            return Math.Clamp(n, min, 255) | 1;
        }

        public int Stages => _stages.Count;

        /// <summary>IQ alternati; restituisce l'uscita (valida fino alla chiamata successiva) e le sue coppie.</summary>
        public ReadOnlySpan<float> Process(ReadOnlySpan<float> iq, int pairs, out int outPairs)
        {
            if (_stages.Count == 0) { outPairs = pairs; return iq.Slice(0, 2 * pairs); }
            if (_a.Length < 2 * pairs) { _a = new float[2 * pairs]; _b = new float[2 * pairs]; }
            ReadOnlySpan<float> src = iq;
            int n = pairs;
            bool toA = true;
            foreach (var st in _stages)
            {
                var dst = toA ? _a : _b;
                n = st.Process(src, n, dst);
                src = dst;
                toA = !toA;
            }
            outPairs = n;
            return src.Slice(0, 2 * n);
        }
    }

    /// <summary>
    /// Audio per il decodificatore preso dall'IQ: il segnale sulla frequenza del VFO (centro del flusso) diventa un tono al
    /// pitch CW, come lo farebbe la radio. Passa basso complesso stretto, poi spostamento al pitch e parte reale.
    /// </summary>
    public sealed class IqToAudio
    {
        private readonly IqDecimator _dec;
        private readonly FirDecimator _narrow;
        private float[] _tmp = Array.Empty<float>();
        private float[] _audio = Array.Empty<float>();
        private double _ph;
        public int OutRate { get; }
        /// <summary>Pitch in Hz; negativo per CW-R (banda invertita).</summary>
        public double PitchHz { get; set; } = 600;
        /// <summary>Dove sta il VFO rispetto al centro del flusso in ingresso (Hz): lì si prende l'audio.</summary>
        public double OffsetHz { get => _shift.ShiftHz; set => _shift.ShiftHz = value; }
        private readonly IqShifter _shift;
        private float[] _in = Array.Empty<float>();

        public IqToAudio(int inRate, int outRate = 12000)
        {
            _dec = new IqDecimator(inRate, outRate);
            _shift = new IqShifter(inRate);
            OutRate = _dec.OutRate;
            // ±600 Hz attorno al VFO: abbastanza per seguire chi chiama un po' fuori, senza ripiegare l'altra metà
            _narrow = new FirDecimator(1, 600.0 / OutRate, 255);
        }

        public ReadOnlySpan<float> Process(ReadOnlySpan<float> iq, int pairs)
        {
            if (OffsetHz != 0)
            {
                if (_in.Length < 2 * pairs) _in = new float[2 * pairs];
                iq.Slice(0, 2 * pairs).CopyTo(_in);
                _shift.Process(_in, pairs);
                iq = _in;
            }
            var d = _dec.Process(iq, pairs, out int n);
            if (_tmp.Length < 2 * n) _tmp = new float[2 * n];
            int m = _narrow.Process(d, n, _tmp);
            if (_audio.Length < m) _audio = new float[m];
            double w = 2 * Math.PI * PitchHz / OutRate;
            for (int i = 0; i < m; i++)
            {
                double c = Math.Cos(_ph), s = Math.Sin(_ph);
                _audio[i] = (float)(_tmp[2 * i] * c - _tmp[2 * i + 1] * s);
                _ph += w;
                if (_ph > Math.PI) _ph -= 2 * Math.PI; else if (_ph < -Math.PI) _ph += 2 * Math.PI;
            }
            return _audio.AsSpan(0, m);
        }
    }
}
