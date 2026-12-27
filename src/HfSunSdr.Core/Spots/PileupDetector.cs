// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace HfSunSdr.Spots
{
    /// <summary>Un pile-up riconosciuto: il DX, da che parte ascolta e chi ha appena collegato.</summary>
    public sealed record PileupInfo(long DxHz, string DxCall, bool Up, int Callers, string LastWorked);

    /// <summary>
    /// Riconosce un pile-up dai segnali dello skimmer: una stazione che dice UP (o DOWN/DWN) oppure fa QSO brevi
    /// (5NN … TU) e, appena sopra (o sotto) di lei, tante stazioni che chiamano. Serve ad accendere da solo il tasto Pile Up.
    /// </summary>
    public static class PileupDetector
    {
        /// <summary>Quante stazioni devono chiamare dalla stessa parte perché sia un pile-up.</summary>
        public const int MinCallers = 4;
        /// <summary>Dove si cercano i chiamanti: da 300 Hz a 15 kHz dal DX.</summary>
        public const long NearHz = 300, FarHz = 15_000;

        private static readonly Regex UpWord = new(@"(?<![A-Z0-9])(UP|U P)(?![A-Z0-9])", RegexOptions.Compiled);
        private static readonly Regex DownWord = new(@"(?<![A-Z0-9])(DOWN|DWN)(?![A-Z0-9])", RegexOptions.Compiled);
        private static readonly Regex Report = new(@"(?<![A-Z0-9])(5NN|599)(?![A-Z0-9])", RegexOptions.Compiled);
        private static readonly Regex Tu = new(@"(?<![A-Z0-9])(TU|TNX)(?![A-Z0-9])", RegexOptions.Compiled);
        private static readonly Regex BeforeUp = new(@"(?<![A-Z0-9/])([A-Z0-9]{1,3}[0-9][A-Z0-9/]{1,6})\s+(UP|DOWN|DWN)(?![A-Z0-9])", RegexOptions.Compiled);
        private static readonly Regex Worked = new(@"(?<![A-Z0-9/])([A-Z0-9]{1,3}[0-9][A-Z0-9/]{1,6})\s+(5NN|599)(?![A-Z0-9])", RegexOptions.Compiled);

        /// <summary>Il pile-up più grosso tra i segnali (frequenza, testo decodificato, nominativo), o null.</summary>
        public static PileupInfo? Detect(IReadOnlyList<(long hz, string text, string? call)> chans)
        {
            PileupInfo? best = null;
            foreach (var c in chans)
            {
                string t = c.text.Length > 120 ? c.text[^120..] : c.text;
                // il DX deve dirlo chiaramente: UP (o DOWN) almeno due volte, oppure una volta insieme a 5NN o TU;
                // un «UP» isolato in mezzo a lettere a caso non basta. Senza UP: almeno due 5NN e due TU (QSO brevi).
                int nUp = UpWord.Matches(t).Count, nDown = DownWord.Matches(t).Count, nRep = Report.Matches(t).Count, nTu = Tu.Matches(t).Count;
                // molto severo: meglio perderne uno che segnalarne uno falso
                if (HfSunSdr.Morse.NoiseText.IsNoise(t, c.call != null)) continue;
                bool qso = nRep >= 1 && nTu >= 1;
                bool up = nUp >= 2 && qso;
                bool down = nDown >= 2 && qso;
                bool shortQsos = nRep >= 2 && nTu >= 2 && nUp + nDown >= 1;
                if (!up && !down && !shortQsos) continue;
                string dx0 = c.call ?? "";
                var bu0 = BeforeUp.Matches(t);
                if (bu0.Count > 0) dx0 = bu0[^1].Groups[1].Value;
                if (dx0.Length == 0) continue;
                // chiamanti: stazioni diverse, con un nominativo decodificato, dalla stessa parte
                var aboveCalls = new HashSet<string>(StringComparer.Ordinal);
                var belowCalls = new HashSet<string>(StringComparer.Ordinal);
                foreach (var o in chans)
                {
                    if (o.call == null || o.call == dx0) continue;
                    long d = o.hz - c.hz;
                    if (d > NearHz && d <= FarHz) aboveCalls.Add(o.call);
                    else if (-d > NearHz && -d <= FarHz) belowCalls.Add(o.call);
                }
                int above = aboveCalls.Count, below = belowCalls.Count;
                bool isUp = up || (!down && above >= below);
                int callers = isUp ? above : below;
                if (callers < MinCallers) continue;
                // il DX è il nominativo che dice UP (o DOWN); chi è passato è quello prima del 5NN
                string dx = c.call ?? "";
                var bu = BeforeUp.Matches(t);
                if (bu.Count > 0) dx = bu[^1].Groups[1].Value;
                string worked = "";
                var ms = Worked.Matches(t);
                if (ms.Count > 0) worked = ms[^1].Groups[1].Value;
                if (worked == dx) worked = "";
                if (best == null || callers > best.Callers) best = new PileupInfo(c.hz, dx, isUp, callers, worked);
            }
            return best;
        }
    }
}
