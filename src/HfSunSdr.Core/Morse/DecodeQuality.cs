// CWK Core — qualità della decodifica di una riga dello skimmer (pulsante «Trust»)
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using HfSunSdr.Dsp;

namespace HfSunSdr.Morse
{
    /// <summary>
    /// Quanto è leggibile il testo di una riga (0–100). Mette insieme due cose:
    /// la sicurezza di DeepCW sui caratteri decisi (probabilità della lettera scelta nel suo punto migliore)
    /// e la parte del testo fatta di parole sensate (parole CW comuni, nominativi, numeri, rapporti).
    /// </summary>
    public static class DecodeQuality
    {
        /// <summary>Sotto questo punteggio la riga non si mostra con «Trust» acceso (se non ha un nominativo affidabile).</summary>
        public static double Threshold { get; set; } = 50;
        /// <summary>Quanti caratteri recenti si guardano.</summary>
        public const int Window = 60;

        private static readonly HashSet<string> Words = new(StringComparer.OrdinalIgnoreCase)
        {
            "CQ","DE","K","KN","TU","TEST","QRZ","QSL","QRL","QRS","QRQ","QSB","QRM","QRN","QSY","QTH","QRP","QRO","AGN","PSE","TNX","TKS","TX","RX",
            "R","RR","OK","FB","OM","YL","ES","HR","UR","GM","GA","GE","GN","GL","BK","BT","AR","SK","HW","CPY","CFM","NR","NW","SO","DR","WX","RIG","ANT",
            "NAME","OP","RST","5NN","599","579","589","569","559","549","539","73","88","CUL","CU","BCNU","SRI","HPE","AND","THE","IS","MY","YOUR","TO","FER","FOR",
            "HERE","WE","HAVE","OF","OVER","CW","ON","IN","AT","WITH","VY","VERY","GUD","GOOD","GD","DX","UP","DWN","DOWN","QRV","TKU","ALL","PWR","W","WATTS",
            "ABT","AM","AS","BUT","NOT","NO","YES","HI","LOOP","DIPOLE","YAGI","VERT","BEAM","SUNNY","RAIN","CLOUDY","TEMP","C","F","QSO","ZONE","ITU","CWT","NAQP"
        };
        private static readonly Regex CallShape = new(@"^(?:[A-Z]{1,2}|[0-9][A-Z]|[A-Z][0-9])[0-9]{1,2}[A-Z]{1,4}(?:/[A-Z0-9]{1,4})?$", RegexOptions.Compiled);
        private static readonly Regex Number = new(@"^(?:\d{1,4}|5[1-9N][9N]|[TN0-9]{2,4})$", RegexOptions.Compiled);

        private sealed class Cache { public long Version = -1; public double Conf = double.NaN; }
        private static readonly ConditionalWeakTable<DeepCwStream, Cache> _cache = new();

        /// <summary>Punteggio 0–100 della riga. <paramref name="deep"/> può mancare (decodificatore classico): conta allora solo il testo.</summary>
        public static double Score(string? text, DeepCwStream? deep)
        {
            double words = WordScore(text);
            if (double.IsNaN(words)) return 0;
            double conf = deep == null ? double.NaN : Confidence(deep);
            if (double.IsNaN(conf)) return words * 100;
            return 100 * (0.5 * words + 0.5 * conf);
        }

        /// <summary>Riga abbastanza buona da mostrare con «Trust».</summary>
        public static bool Acceptable(string? text, DeepCwStream? deep) => Score(text, deep) >= Threshold;

        /// <summary>Parte (0–1) dei caratteri recenti che sta in parole sensate; NaN se c'è troppo poco testo.</summary>
        public static double WordScore(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return double.NaN;
            string t = text.Length > Window ? text[^Window..] : text;
            var ws = t.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            // la prima parola può essere tagliata a metà dalla finestra: non conta
            int from = text.Length > Window && ws.Length > 1 ? 1 : 0;
            int good = 0, all = 0;
            for (int i = from; i < ws.Length; i++)
            {
                string w = ws[i].ToUpperInvariant();
                all += w.Length;
                if (Words.Contains(w) || CallShape.IsMatch(w) || Number.IsMatch(w) || (w.StartsWith("DE") && CallShape.IsMatch(w[2..]))) good += w.Length;
            }
            return all < 4 ? double.NaN : (double)good / all;
        }

        /// <summary>Sicurezza media di DeepCW (0–1) sugli ultimi caratteri decisi; NaN se ancora niente.</summary>
        public static double Confidence(DeepCwStream st)
        {
            var c = _cache.GetOrCreateValue(st);
            if (c.Version == st.Version) return c.Conf;
            var snap = st.Snapshot();
            c.Conf = Confidence(snap);
            c.Version = snap.Version;
            return c.Conf;
        }

        public static double Confidence(DecodedSnapshot snap)
        {
            double sum = 0; int n = 0;
            var spans = snap.Spans;
            for (int i = spans.Count - 1; i >= 0 && n < 40; i--)
            {
                var s = spans[i];
                if (s.Char == ' ') continue;
                double best = 0;
                for (int f = s.Start; f <= s.End; f++)
                {
                    var row = snap.Row(f);
                    if (row == null) continue;
                    for (int k = 0; k < row.Length - 2; k++) best = Math.Max(best, Math.Exp(row[k]));   // le ultime due classi sono lo spazio e il «vuoto» del CTC
                }
                if (best <= 0) continue;
                sum += best; n++;
            }
            return n < 4 ? double.NaN : sum / n;
        }
    }
}
