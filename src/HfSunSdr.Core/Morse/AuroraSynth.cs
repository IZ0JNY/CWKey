// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using HfSunSdr.Dsp;

namespace HfSunSdr.Morse
{
    /// <summary>
    /// Simulatore di CW riflesso dall'aurora, finché non ci sono registrazioni vere: l'inviluppo di <see cref="MorseSynth"/>
    /// moltiplica rumore gaussiano complesso con spettro a campana largo <see cref="SpreadHz"/> (a metà potenza), più
    /// rumore bianco; tutto passa nel filtro della radio.
    /// </summary>
    public sealed class AuroraSynth
    {
        public const int SampleRate = 8000;
        public double SpreadHz { get; set; } = 500;
        /// <summary>Centro del segnale nell'audio, già spostato rispetto al pitch.</summary>
        public double CenterHz { get; set; } = 1000;
        public double Wpm { get; set; } = 15;
        public double Jitter { get; set; } = 0.05;
        /// <summary>Potenza del segnale col tasto giù rispetto al rumore in 500 Hz, come in <see cref="MorseSynth"/>.</summary>
        public double SnrDb { get; set; } = 10;
        public double FilterLoHz { get; set; } = 200;
        public double FilterHiHz { get; set; } = 2900;
        public int Seed { get; set; } = 1;
        public double LeadInMs { get; set; } = 1000;

        public float[] Generate(string text)
        {
            var m = new MorseSynth { SampleRate = SampleRate, Wpm = Wpm, Jitter = Jitter, Seed = Seed, LeadInMs = LeadInMs, TailMs = 2000 };
            m.Generate(text);
            var env = m.LastEnvelope;
            int n = env.Length, size = (int)System.Numerics.BitOperations.RoundUpToPowerOf2((uint)n);
            var rnd = new Random(Seed * 7919 + 13);
            var fft = new Fft(size);

            // soffio: rumore bianco complesso, spettro a campana attorno al centro, potenza media 1
            var re = new float[size]; var im = new float[size];
            double sigma = SpreadHz / 2.3548, p = 0;
            for (int k = 0; k < size; k++)
            {
                double f = (k < size / 2 ? k : k - size) * (double)SampleRate / size;
                double g = Math.Exp(-0.25 * (f / sigma) * (f / sigma));
                re[k] = (float)(g * Gauss(rnd)); im[k] = (float)(g * Gauss(rnd));
                p += re[k] * (double)re[k] + im[k] * (double)im[k];
            }
            fft.Forward(re, im);
            float norm = (float)(1 / Math.Sqrt(p));
            // audio reale: potenza media col tasto giù = 1/2, rumore bianco con la densità giusta
            double std = Math.Sqrt(0.5 / Math.Pow(10, SnrDb / 10) * (SampleRate / 2.0) / 500), w = 2 * Math.PI * CenterHz / SampleRate;
            for (int i = 0; i < size; i++)
            {
                double s = i < n ? env[i] * norm * (re[i] * Math.Cos(w * i) - im[i] * Math.Sin(w * i)) : 0;
                re[i] = (float)(s + std * Gauss(rnd));
                im[i] = 0;
            }

            // filtro della radio, bordi di 100 Hz; fuori resta un rumore 50 dB più basso
            fft.Forward(re, im);
            for (int k = 0; k < size; k++)
            {
                double f = Math.Abs((k < size / 2 ? k : k - size) * (double)SampleRate / size);
                double g = Math.Clamp(Math.Min((f - FilterLoHz) / 100 + 0.5, (FilterHiHz - f) / 100 + 0.5), 0.003, 1);
                re[k] = (float)(re[k] * g); im[k] = (float)(-im[k] * g);     // coniugato: la diretta fa da inversa
            }
            fft.Forward(re, im);
            var x = new float[n];
            for (int i = 0; i < n; i++) x[i] = re[i] / size * 0.2f;
            return x;
        }

        private static double Gauss(Random r)
        {
            double u1 = 1.0 - r.NextDouble(), u2 = r.NextDouble();
            return Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2);
        }
    }
}
