// CWKey SpotFusion — unisce gli spot dello skimmer di CWKey e di SDC
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace CWKey.Aggregator
{
    /// <summary>Uno spot letto da una riga «DX de …».</summary>
    public sealed record InSpot(double Khz, string Call, string Comment);

    /// <summary>Uno spot da mandare al programma di log. <see cref="Sources"/> = quante sorgenti diverse lo confermano;
    /// <see cref="Source"/> = la sorgente (da 0) quando è una sola.</summary>
    public sealed record OutSpot(double Khz, string Call, int Source, int Sources, string Comment, DateTime Utc, string? SourceName = null)
    {
        /// <summary>Il nome della sorgente (es. 40RUN; «#1» se non ha nome) se lo vede una sola sorgente;
        /// «++», «+++», «++++»… se lo confermano 2, 3, 4 sorgenti.</summary>
        public string Mark => Sources <= 1 ? (string.IsNullOrWhiteSpace(SourceName) ? "#" + (Source + 1) : SourceName!) : new string('+', Sources);
    }

    /// <summary>
    /// Il cuore dell'aggregatore: riceve gli spot di N sorgenti (skimmer locali o remoti) e decide che cosa mandare
    /// al log. Uno spot esce subito come #n (la sorgente che l'ha visto); se altre sorgenti decodificano lo stesso
    /// nominativo vicino in frequenza ed entro la finestra di tempo, esce di nuovo come ++ / +++ / ++++.
    /// Lo stesso nominativo con lo stesso marchio non si ripete prima di <see cref="Repeat"/>; il marchio non scende.
    /// </summary>
    public sealed class Aggregator
    {
        private static readonly Regex Line = new(
            @"DX de\s+(?<spotter>[A-Z0-9/#\-]+):?\s+(?<freq>\d+(?:\.\d+)?)\s+(?<call>[A-Z0-9/]+)\s+(?<comment>.*?)\s*(?<time>\d{4})Z",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private sealed class Entry
        {
            public string Call = "";
            public double Khz;
            public DateTime[] Seen = Array.Empty<DateTime>();
            public DateTime Last;
            public int First;          // prima sorgente che l'ha visto
            public int Level;          // numero più alto di sorgenti raggiunto (0 = non ancora mandato)
            public string SentMark = "";
            public DateTime Sent = DateTime.MinValue;
            public bool Dropped;       // tolto perché frammento di un nominativo più lungo
            public OutSpot? Pending;   // spot di una sola sorgente in attesa di conferma
            public DateTime PendingSince;
        }

        private readonly List<Entry> _entries = new();
        private readonly object _lock = new();

        public int SourceCount { get; }
        /// <summary>Nomi delle sorgenti, per il marchio degli spot di una sola sorgente.</summary>
        public string[]? Names { get; set; }
        private string? NameOf(int i) => Names != null && i < Names.Length ? Names[i] : null;
        public double ToleranceKhz { get; set; } = 0.5;
        public TimeSpan Window { get; set; } = TimeSpan.FromMinutes(10);
        public TimeSpan Repeat { get; set; } = TimeSpan.FromMinutes(10);
        /// <summary>Quanto aspetta uno spot di una sola sorgente prima di mandarlo come #n: se nel frattempo arriva
        /// la conferma, esce solo ++ / +++. Se la conferma arriva dopo, il ++ prende il posto del #n nel bandmap.</summary>
        public TimeSpan Hold { get; set; } = TimeSpan.FromSeconds(15);
        private readonly HashSet<string> _black = new(StringComparer.OrdinalIgnoreCase);
        /// <summary>Spot scartati perché il nominativo è nella black list.</summary>
        public long Blacklisted { get; private set; }
        /// <summary>Scarta i frammenti: un nominativo che è un pezzo di un altro visto sulla stessa frequenza
        /// (entro la tolleranza) negli ultimi <see cref="FragmentWindow"/> (G9O quando c'è G9OBI).</summary>
        public bool FragmentFilter { get; set; } = true;
        public TimeSpan FragmentWindow { get; set; } = TimeSpan.FromMinutes(2);
        /// <summary>Spot scartati o tolti perché frammenti.</summary>
        public long Fragments { get; private set; }
        /// <summary>Spiega ogni decisione (per il registro dettagliato).</summary>
        public Action<string>? Trace { get; set; }

        /// <summary>Black list: nominativi che non vanno mai al log (errori noti, es. EI9P / TI9P quando si trasmette II9P).</summary>
        public void SetBlacklist(IEnumerable<string> calls)
        {
            lock (_lock)
            {
                _black.Clear();
                foreach (var c in calls) { var t = c.Trim().ToUpperInvariant(); if (t.Length > 0) _black.Add(t); }
            }
        }

        /// <summary>Spot ricevuti da ogni sorgente.</summary>
        public long[] SpotsIn { get; }
        /// <summary>Nominativi visti solo da ogni sorgente (indice = sorgente).</summary>
        public int[] Only { get; }
        /// <summary>Nominativi confermati: indice = numero di sorgenti (2, 3, 4…).</summary>
        public int[] Confirmed { get; }
        public int ConfirmedTotal { get { int t = 0; foreach (var c in Confirmed) t += c; return t; } }

        public Aggregator(int sources)
        {
            SourceCount = Math.Max(1, sources);
            SpotsIn = new long[SourceCount];
            Only = new int[SourceCount];
            Confirmed = new int[SourceCount + 1];
        }

        /// <summary>Legge una riga di cluster; null se non è uno spot.</summary>
        public static InSpot? Parse(string line)
        {
            var m = Line.Match(line);
            if (!m.Success) return null;
            if (!double.TryParse(m.Groups["freq"].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double khz)) return null;
            if (khz < 1000 || khz > 1_000_000) return null;
            string comment = m.Groups["comment"].Value.Trim();
            comment = Regex.Replace(comment, @"\bSDC\b", "");                  // il marchio di SDC non serve
            comment = Regex.Replace(comment, @"^\s*(#\d+|\+{2,})\s*", "");     // nel caso arrivi già marcato
            comment = Regex.Replace(comment, @"\s+", " ").Trim();
            return new InSpot(khz, m.Groups["call"].Value.ToUpperInvariant(), comment);
        }

        /// <summary>Uno spot dalla sorgente <paramref name="src"/> (da 0) all'ora <paramref name="now"/>.
        /// Restituisce lo spot da mandare al log, o null se non c'è niente di nuovo.</summary>
        public OutSpot? Add(int src, InSpot s, DateTime now)
        {
            if (src < 0 || src >= SourceCount) return null;
            lock (_lock)
            {
                SpotsIn[src]++;
                if (_black.Contains(s.Call)) { Blacklisted++; Trace?.Invoke($"BLACKLIST #{src + 1} {s.Call} {s.Khz:0.00}: scartato"); return null; }
                if (_entries.Count > 1000) _entries.RemoveAll(e => now - e.Last > Repeat + Window);

                if (FragmentFilter)
                {
                    // è un pezzo di un nominativo più lungo appena visto qui vicino?
                    foreach (var x in _entries)
                        if (!x.Dropped && x.Call.Length > s.Call.Length && x.Call.Contains(s.Call, StringComparison.Ordinal)
                            && Math.Abs(x.Khz - s.Khz) <= ToleranceKhz && now - x.Last <= FragmentWindow)
                        {
                            Fragments++;
                            Trace?.Invoke($"FRAMMENTO #{src + 1} {s.Call} {s.Khz:0.00}: pezzo di {x.Call} visto {Math.Max(0, (now - x.Last).TotalSeconds):0}s fa: scartato");
                            return null;
                        }
                    // è più lungo di frammenti già visti da una sola sorgente: quelli si tolgono
                    foreach (var x in _entries)
                        if (!x.Dropped && x.Level == 1 && x.Call.Length < s.Call.Length && s.Call.Contains(x.Call, StringComparison.Ordinal)
                            && Math.Abs(x.Khz - s.Khz) <= ToleranceKhz && now - x.Last <= FragmentWindow)
                        {
                            x.Dropped = true; Only[x.First]--; Fragments++;
                            Trace?.Invoke($"FRAMMENTO {x.Call} {x.Khz:0.00}: pezzo di {s.Call} (#{src + 1}): tolto"
                                + (x.Pending != null ? " prima di andare al log" : x.SentMark.Length > 0 ? " (era già andato al log)" : ""));
                            x.Pending = null;
                        }
                }

                Entry? e = null;
                foreach (var x in _entries)
                    if (!x.Dropped && x.Call == s.Call && Math.Abs(x.Khz - s.Khz) <= ToleranceKhz && now - x.Last <= Repeat + Window)
                    { e = x; break; }
                if (e == null)
                {
                    e = new Entry { Call = s.Call, Khz = s.Khz, First = src, Seen = new DateTime[SourceCount] };
                    for (int i = 0; i < SourceCount; i++) e.Seen[i] = DateTime.MinValue;
                    _entries.Add(e);
                }
                e.Seen[src] = now; e.Last = now; e.Khz = s.Khz;

                int n = 0;
                for (int i = 0; i < SourceCount; i++)
                    if (e.Seen[i] != DateTime.MinValue && now - e.Seen[i] <= Window) n++;
                int level = Math.Max(n, e.Level);

                // conteggi: ogni nominativo conta una volta, al livello più alto raggiunto
                if (e.Level == 0) { if (level == 1) Only[e.First]++; else Confirmed[level]++; }
                else if (level > e.Level)
                {
                    if (e.Level == 1) Only[e.First]--; else Confirmed[e.Level]--;
                    Confirmed[level]++;
                }
                e.Level = level;

                var o = new OutSpot(s.Khz, s.Call, src, level, s.Comment, now, NameOf(src));
                if (Trace != null)
                {
                    var who = new List<string>();
                    for (int i = 0; i < SourceCount; i++)
                        if (e.Seen[i] != DateTime.MinValue)
                            who.Add($"#{i + 1}{(now - e.Seen[i] <= Window ? "" : "(vecchio)")} {Math.Max(0, (now - e.Seen[i]).TotalSeconds):0}s fa");
                    Trace($"SPOT #{src + 1} {s.Call} {s.Khz:0.00}: visto da {n} sorgenti in finestra [{string.Join(", ", who)}] → {o.Mark}"
                        + (o.Mark == e.SentMark && now - e.Sent < Repeat ? $" (già mandato {(now - e.Sent).TotalSeconds:0}s fa, non ripeto)"
                        : level >= 2 ? (e.Pending != null ? $" (conferma dopo {Math.Max(0, (now - e.PendingSince).TotalSeconds):0}s di attesa: il #n non va al log)" : "")
                        : Hold > TimeSpan.Zero ? (e.Pending == null ? $" (in attesa di conferma per {Hold.TotalSeconds:0}s)" : " (già in attesa)") : ""));
                }
                if (o.Mark == e.SentMark && now - e.Sent < Repeat) return null;
                if (level >= 2) { e.Pending = null; return Mark(e, o, now); }
                if (Hold <= TimeSpan.Zero) return Mark(e, o, now);
                if (e.Pending == null) { e.Pending = o; e.PendingSince = now; }
                return null;
            }
        }

        private static OutSpot Mark(Entry e, OutSpot o, DateTime now) { e.SentMark = o.Mark; e.Sent = now; return o; }

        /// <summary>Spot di una sola sorgente che hanno atteso <see cref="Hold"/> senza conferma: vanno mandati ora come #n.</summary>
        public List<OutSpot> Flush(DateTime now)
        {
            var list = new List<OutSpot>();
            lock (_lock)
                foreach (var e in _entries)
                    if (e.Pending != null && now - e.PendingSince >= Hold)
                    {
                        var p = e.Pending with { Utc = now };
                        e.Pending = null;
                        if (!(p.Mark == e.SentMark && now - e.Sent < Repeat) && e.Level < 2)
                        {
                            Trace?.Invoke($"ATTESA FINITA {p.Call} {p.Khz:0.00}: nessuna conferma in {Hold.TotalSeconds:0}s → {p.Mark}");
                            list.Add(Mark(e, p, now));
                        }
                    }
            return list;
        }

        /// <summary>Riga di cluster per il programma di log: il marchio (#1, ++, +++…) è all'inizio del commento.</summary>
        public static string Format(string spotter, OutSpot o)
        {
            string de = (spotter + "-#:").PadRight(10);
            string f = o.Khz.ToString("0.0", CultureInfo.InvariantCulture).PadLeft(8);
            string comment = $"{o.Mark} {o.Comment}";
            if (comment.Length > 30) comment = comment[..30];
            return $"DX de {de}{f}  {o.Call,-12} {comment,-30} {o.Utc:HHmm}Z";
        }
    }
}
