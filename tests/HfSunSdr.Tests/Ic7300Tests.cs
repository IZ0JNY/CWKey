using System;
using System.Linq;
using HfSunSdr.Dsp;
using HfSunSdr.Icom;
using Xunit;

namespace HfSunSdr.Tests
{
    public class Ic7300Tests
    {
        [Fact]
        public void Scope_frames_make_one_row_of_475_points()
        {
            var sc = new ScopeAssembler();
            byte[]? got = null; long lo = 0, hi = 0;
            sc.Row += (a, l, h) => { got = a; lo = l; hi = h; };
            // pezzo 1: centro 14.025 MHz, ±25 kHz
            sc.Feed(new byte[] { 0x00, 0x01, 0x11, 0x00 }.Concat(CiV.FreqBcd(14_025_000)).Concat(CiV.FreqBcd(25_000)).Concat(new byte[] { 0 }).ToArray());
            for (int k = 0; k < 10; k++)
            {
                int seq = k + 2, n = k < 9 ? 50 : 25;
                sc.Feed(new byte[] { 0x00, (byte)((seq / 10) << 4 | seq % 10), 0x11 }.Concat(Enumerable.Repeat((byte)k, n)).ToArray());
            }
            Assert.NotNull(got);
            Assert.Equal(475, got!.Length);
            Assert.Equal(14_000_000, lo);
            Assert.Equal(14_050_000, hi);
            Assert.True(sc.CenterMode);
            Assert.Equal(25_000, sc.HalfSpan);
        }

        [Fact]
        public void Scope_lost_piece_drops_the_row()
        {
            var sc = new ScopeAssembler();
            int rows = 0;
            sc.Row += (_, _, _) => rows++;
            sc.Feed(new byte[] { 0x00, 0x01, 0x11, 0x01 }.Concat(CiV.FreqBcd(14_000_000)).Concat(CiV.FreqBcd(14_100_000)).Concat(new byte[] { 0 }).ToArray());
            sc.Feed(new byte[] { 0x00, 0x02, 0x11 }.Concat(new byte[50]).ToArray());
            sc.Feed(new byte[] { 0x00, 0x04, 0x11 }.Concat(new byte[50]).ToArray());   // manca il 3
            for (int seq = 5; seq <= 11; seq++) sc.Feed(new byte[] { 0x00, (byte)((seq / 10) << 4 | seq % 10), 0x11 }.Concat(new byte[50]).ToArray());
            Assert.Equal(0, rows);
        }

        /// <summary>Frequenza (Hz dal centro) del picco dello spettro dell'IQ.</summary>
        private static double PeakHz(ReadOnlySpan<float> iq, int rate)
        {
            int n = 8192;
            var re = new float[n]; var im = new float[n];
            int off = iq.Length / 2 - n;
            for (int i = 0; i < n; i++) { re[i] = iq[2 * (off + i)]; im[i] = iq[2 * (off + i) + 1]; }
            new Fft(n).Forward(re, im);
            int best = 0; double bp = 0;
            for (int k = 0; k < n; k++) { double p = re[k] * re[k] + im[k] * im[k]; if (p > bp) { bp = p; best = k; } }
            return (best < n / 2 ? best : best - n) * (double)rate / n;
        }

        [Theory]
        [InlineData("cw", 900, 300)]     // 300 Hz sopra il VFO
        [InlineData("cw", 600, 0)]       // sul VFO
        [InlineData("cwr", 900, -300)]   // CW-R: banda invertita
        [InlineData("usb", 1500, 1500)]
        [InlineData("lsb", 1500, -1500)]
        public void Audio_tone_lands_on_its_radio_frequency(string mode, double toneHz, double expectHz)
        {
            const int rate = 48000;
            var c = new AudioToIq(rate);
            c.SetMode(mode, 600);
            var x = new float[rate];
            for (int i = 0; i < x.Length; i++) x[i] = (float)(0.3 * Math.Sin(2 * Math.PI * toneHz * i / rate));
            var iq = c.Process(x).ToArray();
            Assert.InRange(PeakHz(iq, rate), expectHz - 12, expectHz + 12);
        }
    }
}
