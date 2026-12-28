using System;
using System.IO;
using System.Text;
using HfSunSdr.Dsp;
using HfSunSdr.Morse;
using Xunit;
using Xunit.Abstractions;

namespace HfSunSdr.Tests
{
    public class DeepCwTests
    {
        private readonly ITestOutputHelper _out;
        public DeepCwTests(ITestOutputHelper o) { _out = o; }
        private static readonly Lazy<DeepCwModel> Model = new(() => DeepCwModel.TryLoad() ?? throw new Exception("modello mancante"));
        private const string Msg = "CQ CQ DE IZ0JNY IZ0JNY PSE K";

        private static string Norm(string s) => string.Join(' ', s.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        private string Run(float[] x, double pitch)
        {
            var rx = new CwReceiver(pitch, 100, Model.Value);
            var sb = new StringBuilder();
            rx.Deep!.Text += t => sb.Append(t);
            for (int i = 0; i < x.Length; i += 400) { int n = Math.Min(400, x.Length - i); rx.Process(x[i..(i + n)], n, 8000); }
            rx.Deep.Flush();
            _out.WriteLine(sb.ToString());
            return Norm(sb.ToString());
        }

        [Fact]
        public void IlModelloInternoSiCarica() => Assert.True(Model.Value.Narrow);

        [Theory]
        [InlineData(15, 0)]
        [InlineData(25, 0)]
        [InlineData(35, 3)]
        public void DecodificaSottoIlRumore(double wpm, double snr)
        {
            var x = new MorseSynth { Wpm = wpm, SnrDb = snr, Jitter = 0.08, Seed = 4 }.Generate("VVV " + Msg);
            Assert.Contains("CQ DE IZ0JNY IZ0JNY PSE", Run(x, 600));
        }

        [Fact]
        public void NonSiFaRubareLAgganciodaUnaStazioneForteVicina()
        {
            // bersaglio debole a 600 Hz, stazione 30 dB più forte a 700 Hz, manipolazione morbida
            var a = new MorseSynth { Wpm = 22, SnrDb = 10, Jitter = 0.05, Seed = 2, PitchHz = 600 }.Generate("VVV " + Msg);
            var b = new MorseSynth { Wpm = 30, Amplitude = 15.8, RiseMs = 6, Seed = 9, PitchHz = 900, LeadInMs = 200 }.Generate("TEST DL1ABC DL1ABC TEST DL1ABC DL1ABC TEST");
            for (int i = 0; i < a.Length && i < b.Length; i++) a[i] += b[i];
            var got = Run(a, 610);
            Assert.Contains("IZ0JNY", got);
            Assert.DoesNotContain("DL1ABC", got);
        }

        [Fact]
        public void PitchDalFiltroDellaRadio()
        {
            // rumore che ha passato un filtro di 500 Hz centrato su 700 Hz, più un fondo 30 dB sotto
            var rnd = new Random(1);
            int n = 8000 * 6;
            var x = new float[n];
            for (int k = 0; k < 120; k++)
            {
                double f = 450 + k * 500.0 / 120 + rnd.NextDouble() * 3, ph = rnd.NextDouble() * 6.28;
                for (int i = 0; i < n; i++) x[i] += (float)(0.02 * Math.Sin(2 * Math.PI * f * i / 8000 + ph));
            }
            for (int i = 0; i < n; i++) x[i] += (float)(0.003 * (rnd.NextDouble() - 0.5));
            var rx = new CwReceiver(600, 100);
            for (int i = 0; i < n; i += 400) rx.Process(x[i..(i + 400)], 400, 8000);
            _out.WriteLine($"centro {rx.Passband.CenterHz} larghezza {rx.Passband.WidthHz}");
            Assert.InRange(rx.Passband.CenterHz, 690, 710);
        }

        [Fact]
        public void UnSegnaleFortissimoNonSembraUnFiltro()
        {
            // segnale CW 60 dB sopra il rumore, nessun filtro: il pitch non deve spostarsi sul segnale
            var x = new MorseSynth { Wpm = 24, SnrDb = 60, PitchHz = 640, Seed = 2 }.Generate("CQ CQ DE IK0ABC IK0ABC K CQ CQ DE IK0ABC IK0ABC K");
            var rx = new CwReceiver(600, 100);
            for (int i = 0; i + 400 <= x.Length; i += 400) rx.Process(x[i..(i + 400)], 400, 8000);
            Assert.True(double.IsNaN(rx.Passband.CenterHz), $"centro {rx.Passband.CenterHz}");
        }

        [Fact]
        public void DatabaseNominativiCorreggeUnCarattere()
        {
            string p = Path.Combine(Path.GetTempPath(), "hfsun-test-master.scp");
            File.WriteAllLines(p, new[] { "# prova", "IZ0JNY", "DL1ABC", "EA4ZZ", "K1ABC" });
            var db = CallDatabase.Load(p)!;
            Assert.Equal(4, db.Count);
            Assert.Equal("IZ0JNY", db.Correct("IZ0JNY"));
            Assert.Equal("IZ0JNY", db.Correct("IZ0JNK"));        // ultima lettera senza un punto (K invece di Y)
            Assert.Equal("DL1ABC/P", db.Correct("DL1ABTC/P") ?? "");   // una T in più, /P resta
            Assert.Null(db.Correct("JA1XYZ"));
            // nel testo dello skimmer: noto anche se visto una volta sola
            Assert.Equal("EA4ZZ", Callsign.Find("CQ TEST EA4ZZ TEST", db));
            Assert.Equal("IZ0JNY", Callsign.Find("CQ DE IZ0JNK IZ0JNY K", db));
        }
    }
}

namespace HfSunSdr.Tests
{
    public class SkimmerDeepTests
    {
        [Fact]
        public void LoSkimmerConDeepCwDecodificaSegnaliDeboli()
        {
            const int rate = 48000;
            var iq = new float[rate * 22 * 2];
            var calls = new[] { ("DL1ABC", -9000.0), ("EA4ZZ", -3100.0), ("K3LR", 4200.0), ("OH2BH", 11800.0) };
            int seed = 1;
            foreach (var (call, off) in calls)
                new MorseSynth { SampleRate = rate, Wpm = 22 + seed * 3, Amplitude = 0.02, Seed = seed++, Jitter = 0.03 }
                    .AddToIq(iq, $"CQ DE {call} {call} CQ DE {call} {call} K", off, 300);
            MorseSynth.AddNoise(iq, rate, 0.02, 3);
            var sk = new Skimmer(rate) { DetectDb = 5, DeepModel = DeepCwModel.TryLoad() };
            for (int i = 0; i < iq.Length / 2; i += 960) sk.Process(iq.AsSpan(2 * i, 2 * 960), 960);
            var chans = sk.Channels;
            foreach (var (call, off) in calls)
                Assert.Contains(chans, c => Math.Abs(c.OffsetHz - off) < 60 && c.HasDeep && c.Text.Contains(call));
        }
    }
}
