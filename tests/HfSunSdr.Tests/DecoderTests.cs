using HfSunSdr.Dsp;
using HfSunSdr.Morse;
using Xunit;
using Xunit.Abstractions;

namespace HfSunSdr.Tests
{
    public class DecoderTests
    {
        private readonly ITestOutputHelper _out;
        public DecoderTests(ITestOutputHelper o) { _out = o; }

        // il primo carattere può perdersi mentre la soglia si assesta: si mette un preambolo «VVV»
        private const string Pre = "VVV ";
        private const string Msg = "CQ CQ DE IZ0JNY IZ0JNY PSE K";

        private string Run(MorseSynth s, string text, double pitch = 600, bool track = false, double width = 100)
        {
            var x = s.Generate(Pre + text);
            string got = Helpers.Decode(x, s.SampleRate, pitch, width, track);
            _out.WriteLine($"{s.Wpm} WPM, SNR {s.SnrDb} dB, jitter {s.Jitter}: «{got}»");
            int i = got.IndexOf(text.Split(' ')[0]);
            return i >= 0 ? got[i..] : got;
        }

        [Theory]
        [InlineData(12)]
        [InlineData(20)]
        [InlineData(28)]
        [InlineData(35)]
        [InlineData(45)]
        public void Decodes_clean_signal_at_many_speeds(double wpm)
        {
            var s = new MorseSynth { Wpm = wpm, PitchHz = 600 };
            string got = Run(s, Msg);
            Assert.True(Helpers.ErrorRate(Msg, got) <= 0.04, got);
        }

        [Theory]
        [InlineData(20, 10)]
        [InlineData(25, 6)]
        public void Decodes_noisy_signal(double wpm, double snr)
        {
            var s = new MorseSynth { Wpm = wpm, PitchHz = 600, SnrDb = snr, Seed = 7 };
            string got = Run(s, Msg);
            Assert.True(Helpers.ErrorRate(Msg, got) <= 0.10, got);
        }

        [Theory]
        [InlineData(2.0, 0.0, 22)]
        [InlineData(2.5, 0.0, 30)]
        [InlineData(3.5, 0.0, 22)]
        [InlineData(4.0, 0.0, 18)]
        [InlineData(3.0, 0.3, 25)]
        [InlineData(3.0, -0.25, 25)]
        [InlineData(3.0, -0.3, 40)]
        [InlineData(2.0, 0.15, 25)]
        [InlineData(2.2, 0.2, 35)]
        public void Adapts_to_dash_ratio_and_weight(double ratio, double weight, double wpm)
        {
            var s = new MorseSynth { Wpm = wpm, PitchHz = 600, DashRatio = ratio, Weight = weight, SnrDb = 15, Seed = 5 };
            string got = Run(s, Msg + " " + Msg);
            Assert.True(Helpers.ErrorRate(Msg + " " + Msg, got) <= 0.05, got);
        }

        [Fact]
        public void Follows_hand_keying()
        {
            var s = new MorseSynth { Wpm = 16, PitchHz = 600, Jitter = 0.12, SnrDb = 15, Seed = 3 };
            string got = Run(s, Msg);
            Assert.True(Helpers.ErrorRate(Msg, got) <= 0.12, got);
        }

        [Fact]
        public void Adapts_to_speed_change()
        {
            var slow = new MorseSynth { Wpm = 14, TailMs = 0 }.Generate(Pre + "QRS QRS");
            var fast = new MorseSynth { Wpm = 34, LeadInMs = 400 }.Generate("TEST IZ0JNY 5NN 001 TU");
            var x = new float[slow.Length + fast.Length];
            slow.CopyTo(x, 0); fast.CopyTo(x, slow.Length);
            string got = Helpers.Decode(x, 8000);
            _out.WriteLine(got);
            Assert.Contains("IZ0JNY 5NN 001 TU", got);
        }

        [Fact]
        public void Decodes_prosigns()
        {
            var s = new MorseSynth { Wpm = 22 };
            string got = Run(s, "TNX FER QSO 73 |SK| <KN>");
            Assert.EndsWith("73 <SK> <KN>", got);
        }

        [Fact]
        public void Works_on_48k_audio_through_resampler()
        {
            var s = new MorseSynth { Wpm = 24, SampleRate = 48000, SnrDb = 12 };
            string got = Run(s, Msg);
            Assert.True(Helpers.ErrorRate(Msg, got) <= 0.06, got);
        }

        [Fact]
        public void Auto_track_finds_signal_off_pitch()
        {
            // pitch impostato a 600 Hz, la stazione è a 660 Hz (si aggancia entro ±70 Hz: il pitch arriva dalla radio)
            var s = new MorseSynth { Wpm = 20, PitchHz = 660, SnrDb = 12 };
            var x = s.Generate(Pre + Pre + Msg);
            string got = Helpers.Decode(x, 8000, 600, 100, autoTrack: true);
            _out.WriteLine(got);
            int i = got.IndexOf("CQ");
            Assert.True(i >= 0, got);
            Assert.True(Helpers.ErrorRate(Msg, got[i..]) <= 0.06, got);
        }

        [Fact]
        public void Without_auto_track_off_pitch_signal_is_not_decoded()
        {
            var s = new MorseSynth { Wpm = 20, PitchHz = 900, SnrDb = 12 };
            string got = Helpers.Decode(s.Generate(Pre + Msg), 8000, 600, 100, autoTrack: false);
            Assert.DoesNotContain("IZ0JNY", got);
        }

        [Fact]
        public void Wav_round_trip()
        {
            var s = new MorseSynth { Wpm = 20, SampleRate = 12000 };
            var x = s.Generate("TEST");
            string path = System.IO.Path.GetTempFileName();
            WavFile.WriteMono16(path, x, 12000);
            var (y, rate) = WavFile.ReadMono(path);
            System.IO.File.Delete(path);
            Assert.Equal(12000, rate);
            Assert.Equal(x.Length, y.Length);
            Assert.InRange(y[x.Length / 2] - x[x.Length / 2], -0.001f, 0.001f);
        }

        [Fact]
        public void Symbols_for_text()
        {
            Assert.Equal(".- / -...", MorseCode.ToSymbols("A B"));
            Assert.Equal("...-.-", MorseCode.ToSymbols("|SK|"));
        }
    }
}

namespace HfSunSdr.Tests
{
    public class CallsignTests
    {
        [Theory]
        [InlineData("CQ CQ DE IZ0JNY IZ0JNY K", "IZ0JNY")]
        [InlineData("TEST DL1XYZ DL1XYZ", "DL1XYZ")]
        [InlineData("UR RST 5NN 5NN TU", null)]
        [InlineData("CQ DE 9A1AA K", "9A1AA")]
        [InlineData("DE IK0ABC/P IK0ABC/P", "IK0ABC/P")]
        [InlineData("EEE AB3 XQ", null)]
        [InlineData("Q DE EA4ZZ EA4ZZ K CQ DE EA4Z", "EA4ZZ")]
        public void Finds_callsign(string text, string? expected)
        {
            Assert.Equal(expected, HfSunSdr.Morse.Callsign.Find(text));
        }
    }
}
