using System;
using System.Linq;
using System.Text;
using HfSunSdr.Dsp;
using HfSunSdr.Morse;
using Xunit;

namespace HfSunSdr.Tests
{
    /// <summary>Modalità AURORA sul simulatore: CW moltiplicato per un soffio largo B, più rumore bianco.</summary>
    public class AuroraTests
    {
        private const string Msg = "CQ CQ DE IK0ABC IK0ABC PSE K UR RST 55A 55A QTH ROMA 73 TU";

        private static (string text, AuroraDetector det) Decode(float[] x, Action<AuroraDetector>? setup = null)
        {
            var d = new AuroraDetector();
            setup?.Invoke(d);
            var sb = new StringBuilder();
            d.Decoder.Text += s => sb.Append(s);
            for (int i = 0; i < x.Length; i += 160) { int n = Math.Min(160, x.Length - i); d.Process(x[i..(i + n)], n); }
            string t = Helpers.Normalize(sb.ToString());
            int k = t.IndexOf("CQ", StringComparison.Ordinal);
            return (k >= 0 ? t[k..] : t, d);
        }

        private static float[] Make(double b, double wpm, double snr, double center = 1100, int seed = 1) =>
            new AuroraSynth { SpreadHz = b, Wpm = wpm, SnrDb = snr, CenterHz = center, Seed = seed }.Generate("VVV VVV " + Msg);

        [Theory]
        [InlineData(200, 10, 10)]
        [InlineData(200, 20, 12)]
        [InlineData(500, 15, 10)]
        [InlineData(1000, 15, 12)]
        [InlineData(1000, 20, 15)]
        [InlineData(1500, 15, 15)]
        public void Reads_spread_cw(double b, double wpm, double snr)
        {
            double err = Enumerable.Range(1, 3).Average(seed => Helpers.ErrorRate(Msg, Decode(Make(b, wpm, snr, 1100, seed)).text));
            Assert.True(err < 0.05, $"errore {err:P1}");
        }

        [Fact]
        public void Normal_decoder_does_not_read_it()
        {
            var x = Make(500, 15, 10);
            Assert.True(Helpers.ErrorRate(Msg, Helpers.Decode(x, 8000, 1100)) > 0.5);
        }

        [Fact]
        public void Finds_the_band_where_the_signal_is()
        {
            var (_, d) = Decode(Make(400, 15, 12, 1900));
            Assert.InRange((d.BandLoHz + d.BandHiHz) / 2, 1750, 2050);
            Assert.InRange(d.BandHz, 300, 1000);
            Assert.True(d.SignalPresent);
        }

        /// <summary>Come nelle registrazioni vere: filtro della radio da 600 Hz e segnale tagliato sul bordo basso.</summary>
        private static float[] NarrowFilter(int seed) =>
            new AuroraSynth { SpreadHz = 300, Wpm = 16, SnrDb = 12, CenterHz = 480, FilterLoHz = 420, FilterHiHz = 1050, Seed = seed }.Generate("VVV VVV " + Msg);

        [Fact]
        public void Reads_a_signal_cut_by_a_narrow_radio_filter()
        {
            double err = Enumerable.Range(1, 3).Average(seed => Helpers.ErrorRate(Msg, Decode(NarrowFilter(seed)).text));
            Assert.True(err < 0.1, $"errore {err:P1}");
        }

        [Fact]
        public void Clicks_do_not_pull_the_band_outside_the_radio_filter()
        {
            var x = NarrowFilter(2);
            for (int i = 8000 * 5; i < x.Length; i += 8000 * 4) { x[i] += 3; x[i + 1] -= 3; }
            var (_, d) = Decode(x);
            Assert.True(d.SignalPresent);
            Assert.InRange((d.BandLoHz + d.BandHiHz) / 2, 200, 800);
        }

        [Fact]
        public void Recovers_when_the_audio_starts_almost_silent()
        {
            var x = Make(500, 15, 12);
            var rnd = new Random(1);
            var pre = Enumerable.Range(0, 8000 * 2).Select(_ => (float)(rnd.NextDouble() - 0.5) * 1e-4f);
            double err = Helpers.ErrorRate(Msg, Decode(pre.Concat(x).ToArray()).text);
            Assert.True(err < 0.1, $"errore {err:P1}");
        }

        private static (string merged, string classic, string deep) DecodeMerged(float[] x)
        {
            using var model = DeepCwModel.TryLoad();
            Assert.NotNull(model);
            var d = new AuroraDetector();
            var r = new AuroraReader(d, model);
            var m = new StringBuilder(); var c = new StringBuilder(); var p = new StringBuilder();
            d.Decoder.Text += t => c.Append(t);
            r.DeepText += t => p.Append(t);
            r.Chars += l => { foreach (var ch in l) m.Append(ch.Text); };
            for (int i = 0; i < x.Length; i += 160) { int n = Math.Min(160, x.Length - i); d.Process(x[i..(i + n)], n); }
            r.Flush();
            string Cut(StringBuilder sb) { string t = Helpers.Normalize(sb.ToString()); int k = t.IndexOf("CQ", StringComparison.Ordinal); return k >= 0 ? t[k..] : t; }
            return (Cut(m), Cut(c), Cut(p));
        }

        [Fact]
        public void One_text_from_two_readings_is_not_worse_than_the_best()
        {
            double m = 0, c = 0, p = 0;
            for (int seed = 1; seed <= 4; seed++)
            {
                var r = DecodeMerged(Make(500, 20, 6, 1100, seed));
                m += Helpers.ErrorRate(Msg, r.merged) / 4; c += Helpers.ErrorRate(Msg, r.classic) / 4; p += Helpers.ErrorRate(Msg, r.deep) / 4;
            }
            Assert.True(m <= Math.Min(c, p) + 0.01, $"unico {m:P1}, classico {c:P1}, DeepCW {p:P1}");
            Assert.True(m < 0.08, $"errore {m:P1}");
        }

        [Fact]
        public void The_beginning_is_read_again_once_the_band_is_known()
        {
            // senza preambolo: il nominativo passa mentre la banda si sta ancora cercando
            var x = new AuroraSynth { SpreadHz = 300, Wpm = 16, SnrDb = 12, CenterHz = 1900, Seed = 3 }.Generate("IK0ABC DE IZ0JNY IZ0JNY K");
            var d = new AuroraDetector();
            int rewound = 0; var sb = new StringBuilder();
            d.Rewound += _ => { rewound++; sb.Clear(); };
            d.Decoder.Text += t => sb.Append(t);
            d.Process(x, x.Length);
            Assert.Equal(1, rewound);
            Assert.True(Helpers.ErrorRate("IK0ABC DE IZ0JNY IZ0JNY K", Helpers.Normalize(sb.ToString())) < 0.15, sb.ToString());
        }

        [Fact]
        public void Manual_band_is_respected()
        {
            var (text, d) = Decode(Make(500, 15, 12), a => { a.ManualWidthHz = 500; a.ManualCenterHz = 1100; });
            Assert.InRange(d.BandHz, 440, 560);
            Assert.InRange((d.BandLoHz + d.BandHiHz) / 2, 1050, 1150);
            Assert.True(Helpers.ErrorRate(Msg, text) < 0.05, text);
        }

        [Fact]
        public void Narrow_station_inside_the_band_is_excluded()
        {
            var x = Make(1000, 15, 15);
            var t = new MorseSynth { Wpm = 24, PitchHz = 1250, Amplitude = 0.6 }.Generate(string.Concat(Enumerable.Repeat("TEST DL1ABC DL1ABC ", 8)));
            for (int i = 0; i < x.Length; i++) x[i] += t[i % t.Length];
            var (text, d) = Decode(x);
            Assert.True(d.IsRejected(1250));
            Assert.False(d.IsRejected(900));
            Assert.True(Helpers.ErrorRate(Msg, text) < 0.1, text);
        }

        [Fact]
        public void Noise_alone_stays_almost_silent()
        {
            var x = new AuroraSynth { SnrDb = -60, Wpm = 8 }.Generate(Msg);
            var (text, _) = Decode(x);
            Assert.True(text.Count(c => c != ' ') <= 8, text);
        }

        [Fact]
        public void Silence_from_the_radio_does_not_break_it()
        {
            var x = Make(500, 15, 15);
            var y = new float[x.Length + 8000 * 10];
            Array.Copy(x, 0, y, y.Length - x.Length, x.Length);
            var (text, _) = Decode(y);
            Assert.True(Helpers.ErrorRate(Msg, text) < 0.05, text);
        }

        [Fact]
        public void Normal_decoders_are_the_same_with_aurora_on()
        {
            var x = new MorseSynth { Wpm = 22, SnrDb = 8, Seed = 4 }.Generate("VVV " + Msg);
            string Run(bool aurora)
            {
                var rx = new CwReceiver(600, 100) { AuroraOn = aurora };
                var sb = new StringBuilder();
                rx.Decoder.Text += s => sb.Append(s);
                int rowLen = 0;
                rx.SpectrumRow += (r, _) => rowLen = r.Length;
                for (int i = 0; i + 160 <= x.Length; i += 160) rx.Process(x[i..(i + 160)], 160, 8000);
                Assert.Equal(aurora ? Spectrum.WideBins : Spectrum.Bins, rowLen);
                return sb.ToString();
            }
            string off = Run(false);
            Assert.Contains("IK0ABC", off);
            Assert.Equal(off, Run(true));
        }
    }
}
