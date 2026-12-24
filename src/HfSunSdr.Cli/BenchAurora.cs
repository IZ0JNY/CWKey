// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using HfSunSdr.Dsp;
using HfSunSdr.Morse;

namespace HfSunSdr.Cli
{
    /// <summary>Prove della modalità AURORA sul simulatore: errore sui caratteri contro classico e DeepCW attuali.</summary>
    internal static class BenchAurora
    {
        private const string Lead = "VVV VVV ", Msg = "CQ CQ DE GD6ICR GD6ICR PSE K UR RST 55A 55A QTH ROMA 73 TU";

        private static double D(Dictionary<string, string> o, string k, double def) =>
            o.TryGetValue(k, out var v) && double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out double x) ? x : def;
        private static double[] L(Dictionary<string, string> o, string k, params double[] def) =>
            o.TryGetValue(k, out var v) ? v.Split(',').Select(s => double.Parse(s, CultureInfo.InvariantCulture)).ToArray() : def;

        public static int Run(Dictionary<string, string> o)
        {
            using var deep = DeepCwModel.TryLoad();
            var spreads = L(o, "b", 200, 500, 1000, 1500);
            var speeds = L(o, "wpm", 10, 15, 20, 25);
            var snrs = L(o, "snr", 20, 15, 10, 7, 4, 1);
            int n = (int)D(o, "n", 8);
            double center = D(o, "center", 1100);
            bool fast = o.ContainsKey("fast"), csv = o.ContainsKey("csv");
            string[] names = o.ContainsKey("merge") ? new[] { "aurora", "tono+DCW", "unico" } : fast ? new[] { "aurora" } : new[] { "classico", "DeepCW", "aurora", "tono", "tono-pul", "tono+rum" };
            var jobs = (from b in spreads from w in speeds from s in snrs from seed in Enumerable.Range(1, n) select (b, w, s, seed)).ToList();
            var res = new double[jobs.Count][];
            Parallel.For(0, jobs.Count, i => res[i] = One(jobs[i].b, jobs[i].w, jobs[i].s, jobs[i].seed, center, deep, fast, o));
            Console.WriteLine(csv ? "B,WPM,SNR," + string.Join(",", names) : $"{n} prove per riga; errore sui caratteri (CER %)\n   B  WPM  SNR   " + string.Join("  ", names.Select(x => x.PadLeft(8))) + "   banda trovata");
            foreach (var g in jobs.Select((j, i) => (j, r: res[i])).GroupBy(t => (t.j.b, t.j.w, t.j.s)))
            {
                var m = Enumerable.Range(0, names.Length).Select(k => g.Average(t => t.r[k]) * 100).ToArray();
                double bw = g.Average(t => t.r[^1]);
                Console.WriteLine(csv
                    ? string.Create(CultureInfo.InvariantCulture, $"{g.Key.b},{g.Key.w},{g.Key.s},") + string.Join(",", m.Select(v => v.ToString("0.0", CultureInfo.InvariantCulture)))
                    : $"{g.Key.b,5} {g.Key.w,4} {g.Key.s,4}   " + string.Join("  ", m.Select(v => $"{v,8:0.0}")) + $"   {bw,6:0}");
            }
            Console.WriteLine((csv ? "# " : "") + "media: " + string.Join("  ", Enumerable.Range(0, names.Length).Select(k => $"{names[k]} {res.Average(r => r[k]) * 100:0.0}")));
            if (o.ContainsKey("merge")) Console.WriteLine($"lettere sicure: {_sureOk} giuste, {_sureBad} sbagliate; dubbie: {_doubtOk} giuste, {_doubtBad} sbagliate");
            return 0;
        }

        internal static AuroraReader Reader(AuroraDetector det, DeepCwModel? deep, Dictionary<string, string> o)
        {
            var r = new AuroraReader(det, deep);
            r.AgreeBonus = D(o, "agree", r.AgreeBonus);
            r.LetterCost = D(o, "cost", r.LetterCost);
            r.DeepWeight = D(o, "dw", r.DeepWeight);
            r.ClassicBonus = D(o, "cb", r.ClassicBonus);
            r.MinGapDots = D(o, "mingap", r.MinGapDots);
            r.MinContrast = D(o, "contrast", r.MinContrast);
            return r;
        }

        /// <summary>Il testo unico con le lettere dubbie in minuscolo tra parentesi quadre.</summary>
        internal static string Marked(IEnumerable<AuroraChar> l) =>
            string.Concat(l.Select(c => c.Sure || c.Text == " " ? c.Text : "[" + c.Text + "]")).Replace("][", "");

        // quanto valgono le lettere sicure e quelle dubbie: allineamento col testo vero
        private static int _sureOk, _sureBad, _doubtOk, _doubtBad;
        private static void Certainty(List<AuroraChar> got)
        {
            string want = Lead + Msg;
            int n = want.Length, m = got.Count;
            var d = new int[n + 1, m + 1];
            for (int i = 0; i <= n; i++) for (int j = 0; j <= m; j++)
                d[i, j] = i == 0 ? j : j == 0 ? i : Math.Min(Math.Min(d[i - 1, j], d[i, j - 1]) + 1, d[i - 1, j - 1] + (want[i - 1].ToString() == got[j - 1].Text ? 0 : 1));
            for (int i = n, j = m; j > 0;)
            {
                bool eq = i > 0 && want[i - 1].ToString() == got[j - 1].Text;
                if (i > 0 && d[i, j] == d[i - 1, j - 1] + (eq ? 0 : 1)) { Count(got[j - 1], eq); i--; j--; }
                else if (i > 0 && d[i, j] == d[i - 1, j] + 1) i--;
                else { Count(got[j - 1], false); j--; }
            }
        }
        private static void Count(AuroraChar c, bool ok)
        {
            if (c.Text == " ") return;
            if (c.Sure) { if (ok) Interlocked.Increment(ref _sureOk); else Interlocked.Increment(ref _sureBad); }
            else if (ok) Interlocked.Increment(ref _doubtOk); else Interlocked.Increment(ref _doubtBad);
        }

        internal static AuroraDetector Make(Dictionary<string, string> o)
        {
            var d = new AuroraDetector { ManualWidthHz = D(o, "manual", 0), Weighted = !o.ContainsKey("w1") };
            d.AverageDots = D(o, "avg", d.AverageDots);
            d.PresenceFactor = D(o, "pres", d.PresenceFactor);
            d.SkirtLevel = D(o, "skirt", d.SkirtLevel);
            d.BandHold = D(o, "hold", d.BandHold);
            d.CapFactor = D(o, "cap", d.CapFactor);
            d.SquelchFactor = D(o, "squelch", d.SquelchFactor);
            d.Decoder.ThresholdFactor = D(o, "thr", d.Decoder.ThresholdFactor);
            d.Decoder.CharGapDots = D(o, "gap", d.Decoder.CharGapDots);
            d.Decoder.ReleaseFactor = D(o, "rel", d.Decoder.ReleaseFactor);
            return d;
        }

        private static double[] One(double b, double wpm, double snr, int seed, double center, DeepCwModel? deep, bool fast, Dictionary<string, string> o)
        {
            var x = new AuroraSynth { SpreadHz = b, Wpm = wpm, SnrDb = snr, Seed = seed, CenterHz = center }.Generate(Lead + Msg);
            // stazione stretta dentro la banda: --narrow dB sopra il soffio, a 150 Hz dal centro
            if (o.ContainsKey("narrow"))
            {
                var t = new MorseSynth { Wpm = 24, PitchHz = center + 150, Amplitude = 0.2 * Math.Pow(10, D(o, "narrow", 0) / 20), Seed = seed + 9 }.Generate("TEST DL1ABC DL1ABC 5NN 001 TU QRZ TEST DL1ABC DL1ABC TEST DL1ABC DL1ABC TEST");
                for (int i = 0; i < x.Length; i++) x[i] += t[i % t.Length];
            }
            var det = Make(o);
            var sa = new StringBuilder();
            det.Decoder.Text += s => sa.Append(s);
            if (o.ContainsKey("merge"))
            {
                var rd = Reader(det, deep, o);
                var su = new StringBuilder(); var sd = new StringBuilder(); var all = new List<AuroraChar>();
                rd.Chars += l => { all.AddRange(l); foreach (var c in l) su.Append(c.Text); };
                rd.DeepText += s => sd.Append(s);
                for (int i = 0; i < x.Length; i += 160) { int c = Math.Min(160, x.Length - i); det.Process(x[i..(i + c)], c); }
                rd.Flush();
                if (o.ContainsKey("v")) lock (Lead) Console.WriteLine($"{b} {wpm} {snr} #{seed}\n   C {sa}\n   D {sd}\n   U {Marked(all)}");
                Certainty(all);
                return new[] { Score(sa.ToString()), Score(sd.ToString()), Score(su.ToString()), det.BandHz };
            }
            var env = new List<double>();
            det.Envelope += env.Add;
            for (int i = 0; i < x.Length; i += 160) { int c = Math.Min(160, x.Length - i); det.Process(x[i..(i + c)], c); }
            double ea = Score(sa.ToString());
            if (o.ContainsKey("v")) lock (Lead) Console.WriteLine($"{b} {wpm} {snr} #{seed} {ea * 100:0} banda {det.BandLoHz:0}-{det.BandHiHz:0} {det.Decoder.Wpm:0} WPM picco/rumore {det.Decoder.SnrDb:0.0} dB soglia {20 * Math.Log10(det.Decoder.MinPeakToNoise):0.0}: {sa}");
            if (fast) return new[] { ea, det.BandHz };

            // classico e DeepCW di oggi, col pitch sul centro del soffio (il caso più favorevole per loro)
            var rx = new CwReceiver(Math.Min(1500, center), 100, deep);
            var s1 = new StringBuilder(); var s2 = new StringBuilder();
            rx.Decoder.Text += s => s1.Append(s);
            if (rx.Deep != null) rx.Deep.Text += s => s2.Append(s);
            for (int i = 0; i < x.Length; i += 160) { int c = Math.Min(160, x.Length - i); rx.Process(x[i..(i + c)], c, 8000); }
            rx.Deep?.Flush();
            if (o.ContainsKey("v")) lock (Lead) Console.WriteLine($"   classico: {s1}\n   DeepCW: {s2}");
            double t1 = 1, t2 = 1, t3 = 1;
            if (deep != null)
            {
                t1 = Score(Tone(env, deep, false, 0, seed));
                t2 = Score(Tone(env, deep, true, 0, seed));
                t3 = Score(Tone(env, deep, true, D(o, "tn", 3), seed));
            }
            return new[] { Score(s1.ToString()), Score(s2.ToString()), ea, t1, t2, t3, det.BandHz };
        }

        /// <summary>
        /// Esperimento: l'inviluppo modula un tono pulito a 800 Hz che va a DeepCW. «tono» = inviluppo così com'è,
        /// «tono-pul» = tolto il fondo, «tono+rum» = tolto il fondo e aggiunto un po' di rumore bianco, come DeepCW è abituato a vedere.
        /// </summary>
        internal static string Tone(List<double> env, DeepCwModel deep, bool subtract, double noise, int seed)
        {
            const int rate = DeepCwModel.SampleRate, per = rate / 200;
            var y = new float[env.Count * per];
            for (int i = 0; i + 1 < env.Count; i++)
                for (int k = 0; k < per; k++)
                {
                    double e = env[i] + (env[i + 1] - env[i]) * k / per;
                    double a = subtract ? Math.Sqrt(Math.Max(0, e * e - 1.2)) : e;
                    int t = i * per + k;
                    y[t] = (float)(0.1 * a * Math.Sin(2 * Math.PI * 800 * t / rate));
                }
            if (noise > 0)
            {
                // rumore bianco come attorno a un tono vero: scarto pari a 0,07 volte noise, rispetto al fondo dell'inviluppo a 0,1
                var rnd = new Random(seed);
                double std = 0.0707 * noise;
                for (int i = 0; i < y.Length; i++)
                    y[i] += (float)(std * Math.Sqrt(-2 * Math.Log(1 - rnd.NextDouble())) * Math.Cos(2 * Math.PI * rnd.NextDouble()));
            }
            var st = new DeepCwStream(deep, 800, 0.5);
            var sb = new StringBuilder();
            st.Text += s => sb.Append(s);
            st.Process(y); st.Flush();
            return sb.ToString();
        }

        /// <summary>Solo rumore: quanti caratteri inventati al minuto.</summary>
        public static int Noise(Dictionary<string, string> o)
        {
            int n = (int)D(o, "n", 24), chars = 0, merged = 0; double sec = 0;
            using var deep = o.ContainsKey("merge") ? DeepCwModel.TryLoad() : null;
            Parallel.For(1, n + 1, seed =>
            {
                var x = new AuroraSynth { SnrDb = -60, Seed = seed, Wpm = 12 }.Generate(Lead + Msg);
                var det = Make(o); int c = 0, mc = 0;
                det.Decoder.Text += s => { if (s != " ") c++; };
                AuroraReader? rd = null;
                if (o.ContainsKey("merge")) { c = 0; rd = Reader(det, deep, o); rd.Chars += l => { foreach (var a in l) if (a.Text != " ") mc++; }; }
                for (int i = 0; i < x.Length; i += 160) { int k = Math.Min(160, x.Length - i); det.Process(x[i..(i + k)], k); }
                rd?.Flush();
                Interlocked.Add(ref merged, mc);
                Interlocked.Add(ref chars, c);
                lock (o) sec += x.Length / 8000.0;
            });
            Console.WriteLine($"solo rumore: {chars} caratteri in {sec / 60:0.0} minuti = {chars / (sec / 60):0.0} al minuto");
            if (deep != null) Console.WriteLine($"testo unico: {merged} = {merged / (sec / 60):0.0} al minuto");
            return 0;
        }

        private static double Score(string got)
        {
            got = string.Join(' ', got.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            // si perdona l'inizio (banda e velocità si stanno agganciando sui VVV): distanza migliore da qualunque punto di partenza
            var prev = new int[got.Length + 1];
            for (int i = 1; i <= Msg.Length; i++)
            {
                var cur = new int[got.Length + 1];
                cur[0] = i;
                for (int j = 1; j <= got.Length; j++)
                    cur[j] = Math.Min(Math.Min(prev[j] + 1, cur[j - 1] + 1), prev[j - 1] + (Msg[i - 1] == got[j - 1] ? 0 : 1));
                prev = cur;
            }
            return Math.Min(1, prev[got.Length] / (double)Msg.Length);
        }
    }
}
