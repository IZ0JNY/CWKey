// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;

namespace HfSunSdr.Dsp
{
    /// <summary>
    /// Radio senza uscita I/Q (Icom IC-7300): l'audio di ricezione della scheda audio USB (reale, mono) diventa un flusso IQ
    /// alla stessa frequenza di campionamento, centrato sulla frequenza della radio, così lo skimmer lo può leggere.
    /// Si tiene solo la metà positiva dello spettro audio (filtro complesso 150–3450 Hz) e la si sposta in modo che ogni
    /// tono cada alla sua frequenza radio: in CW un tono uguale al pitch cade sul VFO.
    /// Fuori dalla banda dell'audio c'è solo un fruscio piccolissimo (−40 dB dal livello dell'audio): lo skimmer lì non trova niente.
    /// </summary>
    public sealed class AudioToIq
    {
        public const double LowHz = 150, HighHz = 3450;
        private readonly int _rate;
        private readonly float[] _hr, _hi;   // filtro complesso (parte reale e immaginaria)
        private readonly float[] _buf;
        private int _bp;
        private double _ph;
        private float[] _out = Array.Empty<float>();
        private double _rms = 1e-3;
        private uint _rnd = 0x12345678;

        public int Rate => _rate;
        /// <summary>
        /// Spostamento in Hz fra il tono audio e la frequenza radio: radio = VFO + segno × tono + <see cref="ShiftHz"/>.
        /// CW: segno +1, spostamento −pitch. CW-R: segno −1, +pitch. USB: +1, 0. LSB: −1, 0.
        /// </summary>
        public double ShiftHz { get; set; }
        public bool Lower { get; set; }

        public AudioToIq(int rate = 48000, int taps = 511)
        {
            _rate = rate;
            taps |= 1;
            double fc = (LowHz + HighHz) / 2 / rate, half = (HighHz - LowHz) / 2 / rate;
            var lp = FirDecimator.Design(half, taps);
            _hr = new float[taps]; _hi = new float[taps];
            for (int i = 0; i < taps; i++)
            {
                double k = i - (taps - 1) / 2.0;
                // guadagno 2: la metà negativa dello spettro sparisce, l'ampiezza dei toni resta quella dell'audio
                _hr[i] = (float)(2 * lp[i] * Math.Cos(2 * Math.PI * fc * k));
                _hi[i] = (float)(2 * lp[i] * Math.Sin(2 * Math.PI * fc * k));
            }
            _buf = new float[taps * 2];
        }

        /// <summary>Per il modo della radio: «cw», «cwr», «usb», «lsb» (gli altri come USB) e il pitch CW in Hz.</summary>
        public void SetMode(string mode, int pitchHz)
        {
            if (pitchHz is < 200 or > 1200) pitchHz = 600;
            switch (mode)
            {
                case "cw": Lower = false; ShiftHz = -pitchHz; break;
                case "cwr": Lower = true; ShiftHz = pitchHz; break;
                case "lsb": Lower = true; ShiftHz = 0; break;
                default: Lower = false; ShiftHz = 0; break;
            }
        }

        /// <summary>Audio mono in ingresso; IQ alternati in uscita (coppie = campioni audio).</summary>
        public ReadOnlySpan<float> Process(ReadOnlySpan<float> audio)
        {
            int n = audio.Length, taps = _hr.Length;
            if (_out.Length < 2 * n) _out = new float[2 * n];
            double step = 2 * Math.PI * ShiftHz / _rate;
            double sq = 0;
            for (int p = 0; p < n; p++)
            {
                float x = audio[p];
                sq += x * x;
                _buf[_bp] = x; _buf[_bp + taps] = x;
                _bp = (_bp + 1) % taps;
                float re = 0, im = 0;
                // il campione più vecchio è in _buf[_bp]: il filtro è simmetrico nel modulo, la fase va letta al contrario
                for (int k = 0; k < taps; k++) { float v = _buf[_bp + k]; re += _hr[taps - 1 - k] * v; im += _hi[taps - 1 - k] * v; }
                if (Lower) im = -im;
                double c = Math.Cos(_ph), s = Math.Sin(_ph);
                _ph += step;
                if (_ph > Math.PI) _ph -= 2 * Math.PI; else if (_ph < -Math.PI) _ph += 2 * Math.PI;
                float d = (float)(_rms * 0.01);
                _out[2 * p] = (float)(re * c - im * s) + d * Noise();
                _out[2 * p + 1] = (float)(re * s + im * c) + d * Noise();
            }
            if (n > 0) _rms = 0.95 * _rms + 0.05 * Math.Sqrt(sq / n + 1e-12);
            return _out.AsSpan(0, 2 * n);
        }

        /// <summary>Rumore uniforme −1…1 (veloce, sempre uguale da un avvio all'altro).</summary>
        private float Noise()
        {
            _rnd ^= _rnd << 13; _rnd ^= _rnd >> 17; _rnd ^= _rnd << 5;
            return (_rnd & 0xFFFFFF) / (float)0x800000 - 1f;
        }
    }
}
