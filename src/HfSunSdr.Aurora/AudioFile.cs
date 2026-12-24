// CWK Aurora: decodificatore per il CW a spettro allargato
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.IO;
using HfSunSdr.Dsp;
using NLayer;

namespace HfSunSdr.Aurora
{
    /// <summary>Una registrazione MP3 o WAV, mono e già alla frequenza di campionamento del decodificatore.</summary>
    public static class AudioFile
    {
        public static float[] Read(string path)
        {
            // il contenuto decide, non l'estensione
            var head = new byte[4];
            int got;
            using (var f = File.OpenRead(path)) got = f.ReadAtLeast(head, 4, false);
            bool riff = got == 4 && head[0] == 'R' && head[1] == 'I' && head[2] == 'F' && head[3] == 'F';
            bool mp3 = got == 4 && ((head[0] == 'I' && head[1] == 'D' && head[2] == '3') || (head[0] == 0xFF && (head[1] & 0xE0) == 0xE0)
                || path.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase));
            float[] x;
            try { x = riff ? Wav(path) : mp3 ? Mp3(path) : Array.Empty<float>(); }
            catch (Exception ex) when (ex is not (IOException or UnauthorizedAccessException) || ex is InvalidDataException or EndOfStreamException) { x = Array.Empty<float>(); }
            if (x.Length == 0) throw new InvalidDataException(Lang.T("non è un file MP3 o WAV leggibile", "not a readable MP3 or WAV file"));
            return x;
        }

        private static float[] Wav(string path)
        {
            var (x, rate) = WavFile.ReadMono(path);
            return rate == AuroraEngine.Rate ? x : new StreamResampler(rate, AuroraEngine.Rate).Process(x, x.Length);
        }

        private static float[] Mp3(string path)
        {
            using var m = new MpegFile(path);
            int ch = m.Channels;
            var rs = new StreamResampler(m.SampleRate, AuroraEngine.Rate);
            var buf = new float[4096 * ch];
            var mono = new float[4096];
            var res = new List<float>();
            int n;
            while ((n = m.ReadSamples(buf, 0, buf.Length) / ch) > 0)
            {
                for (int i = 0; i < n; i++)
                {
                    float s = 0;
                    for (int c = 0; c < ch; c++) s += buf[i * ch + c];
                    mono[i] = s / ch;
                }
                res.AddRange(rs.Process(mono, n));
            }
            return res.ToArray();
        }
    }
}
