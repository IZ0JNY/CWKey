// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Numerics;

namespace HfSunSdr.Dsp
{
    /// <summary>
    /// FFT complessa radice 2 in place, con tabelle di permutazione e di fattori precalcolate:
    /// nessuna allocazione e nessun seno o coseno durante il calcolo.
    /// </summary>
    public sealed class Fft
    {
        public int Size { get; }
        private readonly int[] _rev;
        private readonly float[] _cos, _sin;

        public Fft(int size)
        {
            if (size < 2 || !BitOperations.IsPow2(size)) throw new ArgumentException("La dimensione della FFT deve essere una potenza di 2");
            Size = size;
            int bits = BitOperations.Log2((uint)size);
            _rev = new int[size];
            for (int i = 0; i < size; i++)
            {
                int r = 0;
                for (int b = 0; b < bits; b++) if ((i & (1 << b)) != 0) r |= 1 << (bits - 1 - b);
                _rev[i] = r;
            }
            _cos = new float[size / 2]; _sin = new float[size / 2];
            for (int i = 0; i < size / 2; i++)
            {
                _cos[i] = (float)Math.Cos(-2 * Math.PI * i / size);
                _sin[i] = (float)Math.Sin(-2 * Math.PI * i / size);
            }
        }

        /// <summary>Trasformata diretta di <paramref name="re"/> e <paramref name="im"/> (lunghezza Size).</summary>
        public void Forward(Span<float> re, Span<float> im)
        {
            int n = Size;
            for (int i = 0; i < n; i++)
            {
                int j = _rev[i];
                if (i < j) { (re[i], re[j]) = (re[j], re[i]); (im[i], im[j]) = (im[j], im[i]); }
            }
            for (int len = 2; len <= n; len <<= 1)
            {
                int half = len >> 1, step = n / len;
                for (int i = 0; i < n; i += len)
                {
                    for (int k = 0, t = 0; k < half; k++, t += step)
                    {
                        int a = i + k, b = a + half;
                        float wr = _cos[t], wi = _sin[t];
                        float tr = re[b] * wr - im[b] * wi, ti = re[b] * wi + im[b] * wr;
                        re[b] = re[a] - tr; im[b] = im[a] - ti;
                        re[a] += tr; im[a] += ti;
                    }
                }
            }
        }
    }
}
