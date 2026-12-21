// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace HfSunSdr.Morse
{
    /// <summary>
    /// «&gt;» e «&lt;» nelle macro, come in N1MM: da quel punto la velocità sale o scende di <see cref="Step"/> WPM;
    /// alla fine della macro si torna alla velocità di base. Il testo si divide in pezzi, ognuno con la sua velocità.
    /// </summary>
    public static class CwSpeed
    {
        public const int Step = 2, Min = 5, Max = 60;

        public static List<(string text, int wpm)> Split(string text, int baseWpm, int step = Step)
        {
            var parts = new List<(string text, int wpm)>();
            var sb = new StringBuilder();
            int wpm = baseWpm;
            void Flush()
            {
                if (sb.Length == 0) return;
                string t = sb.ToString();
                sb.Clear();
                if (t.Trim().Length == 0 && parts.Count > 0) { parts[^1] = (parts[^1].text + t, parts[^1].wpm); return; }
                if (parts.Count > 0 && parts[^1].wpm == wpm) parts[^1] = (parts[^1].text + t, wpm);
                else parts.Add((t, wpm));
            }
            foreach (char c in text)
            {
                if (c is '>' or '<')
                {
                    Flush();
                    wpm = Math.Clamp(wpm + (c == '>' ? step : -step), Min, Max);
                    continue;
                }
                sb.Append(c);
            }
            Flush();
            return parts;
        }
    }
}
