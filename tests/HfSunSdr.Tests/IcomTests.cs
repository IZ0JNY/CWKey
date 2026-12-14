using System;
using System.Linq;
using HfSunSdr.Dsp;
using HfSunSdr.Icom;
using Xunit;

namespace HfSunSdr.Tests
{
    public class IcomTests
    {
        [Fact]
        public void Frequency_bcd_round_trip()
        {
            var b = CiV.FreqBcd(14_025_340);
            Assert.Equal(new byte[] { 0x40, 0x53, 0x02, 0x14, 0x00 }, b);
            Assert.Equal(14_025_340, CiV.BcdFreq(b));
        }

        [Fact]
        public void Levels_speed_and_pitch()
        {
            Assert.Equal(new byte[] { 0x01, 0x28 }, CiV.Level(128));
            Assert.Equal(128, CiV.LevelValue(new byte[] { 0x01, 0x28 }));
            Assert.Equal(600, CiV.LevelToPitch(128));
            Assert.Equal(6, CiV.LevelToWpm(0));
            Assert.Equal(48, CiV.LevelToWpm(255));
            Assert.Equal(25, CiV.LevelToWpm(CiV.WpmToLevel(25)));
        }

        [Fact]
        public void Frames_and_padding()
        {
            var f = CiV.Frame(0x98, 0x1A, 0x0B, 0x01);
            Assert.Equal(new byte[] { 0xFE, 0xFE, 0x98, 0xE0, 0x1A, 0x0B, 0x01, 0xFD }, f);
            Assert.Equal(new byte[] { 0xFE, 0xFE, 0x98, 0xE0, 0x1A, 0x0B, 0xFD, 0xFF }, CiV.Pad4(CiV.Frame(0x98, 0x1A, 0x0B)));
        }

        [Fact]
        public void Ic7760_address_and_model()
        {
            // dalla guida Icom «IC-7760 I/Q Output Reference Guide»: FE FE B2 E0 … FD, completato a 4 byte con FF
            Assert.Equal(new byte[] { 0xFE, 0xFE, 0xB2, 0xE0, 0x1A, 0x0B, 0x01, 0xFD }, CiV.Pad4(CiV.Frame(CiV.Ic7760, 0x1A, 0x0B, 0x01)));
            Assert.Equal("IC-7760", CiV.ModelName(0xB2, "?"));
            Assert.Equal("IC-7610", CiV.ModelName(0x98, "?"));
            Assert.Equal("IC-7300", CiV.ModelName(0x94, "?"));
            Assert.Equal("IC-7300 MkII", CiV.ModelName(0xB6, "?"));
            Assert.Equal((byte)0xB6, CiV.Ic7300Mk2);
            Assert.Equal("?", CiV.ModelName(0x70, "?"));
        }

        [Fact]
        public void Parser_splits_frames_across_reads_and_skips_padding()
        {
            var p = new CiV.Parser();
            var a = p.Feed(new byte[] { 0xFF, 0xFE, 0xFE, 0xE0, 0x98, 0x03, 0x00, 0x50 }).ToList();
            Assert.Empty(a);
            var b = p.Feed(new byte[] { 0x02, 0x14, 0x00, 0xFD, 0xFE, 0xFE, 0xE0, 0x98, 0xFB, 0xFD, 0xFF, 0xFF }).ToList();
            Assert.Equal(2, b.Count);
            Assert.Equal(0x03, b[0].Cmd);
            Assert.Equal(14_025_000, CiV.BcdFreq(b[0].Data.AsSpan(0, 5)));
            Assert.Equal(0x98, b[0].From);
            Assert.Equal(CiV.Ok, b[1].Cmd);
        }

        [Fact]
        public void Cw_text_is_cleaned_and_split_at_30()
        {
            var c = CiV.CwChunks("cq test de iz0jny |SK| ~~ " + new string('E', 40));
            Assert.All(c, x => Assert.True(x.Length <= 30));
            string all = string.Concat(c);
            Assert.StartsWith("CQ TEST DE IZ0JNY ^SK  ", all);
            Assert.DoesNotContain("~", all);
        }

        [Fact]
        public void Decimator_keeps_inband_and_rejects_far_signals()
        {
            const int inRate = 1_920_000;
            var d = new IqDecimator(inRate, 192000);
            Assert.Equal(192000, d.OutRate);
            double Power(double hz)
            {
                var dec = new IqDecimator(inRate, 192000);
                int n = 192_000;
                var iq = new float[2 * n];
                double total = 0; int cnt = 0;
                for (int blk = 0; blk < 5; blk++)
                {
                    for (int i = 0; i < n; i++) { double ph = 2 * Math.PI * hz * (blk * n + i) / inRate; iq[2 * i] = (float)Math.Cos(ph); iq[2 * i + 1] = (float)Math.Sin(ph); }
                    var o = dec.Process(iq, n, out int m);
                    if (blk < 2) continue;
                    for (int i = 0; i < m; i++) { total += o[2 * i] * o[2 * i] + o[2 * i + 1] * o[2 * i + 1]; cnt++; }
                }
                return total / cnt;
            }
            Assert.InRange(Power(30_000), 0.9, 1.1);
            Assert.InRange(Power(-80_000), 0.8, 1.1);
            Assert.True(Power(400_000) < 1e-4, "segnale a 400 kHz non respinto");
            Assert.True(Power(150_000) < 1e-3, "segnale a 150 kHz (ripiegherebbe a -42 kHz) non respinto");
        }

        [Fact]
        public void Audio_from_iq_puts_vfo_signal_at_pitch()
        {
            const int rate = 192000;
            var a = new IqToAudio(rate) { PitchHz = 600 };
            int n = rate;
            var iq = new float[2 * n];
            double off = 100;   // segnale 100 Hz sopra il VFO → tono a 700 Hz
            for (int i = 0; i < n; i++) { double ph = 2 * Math.PI * off * i / rate; iq[2 * i] = (float)Math.Cos(ph); iq[2 * i + 1] = (float)Math.Sin(ph); }
            var audio = a.Process(iq, n).ToArray();
            Assert.Equal(12000, a.OutRate);
            // stima della frequenza dagli attraversamenti dello zero (seconda metà)
            int z = 0; int start = audio.Length / 2;
            for (int i = start + 1; i < audio.Length; i++) if (audio[i - 1] < 0 && audio[i] >= 0) z++;
            double hz = z / ((audio.Length - start) / 12000.0);
            Assert.InRange(hz, 690, 710);
        }

        [Fact]
        public void Audio_follows_vfo_offset_from_fixed_center()
        {
            // skimmer fermo: il VFO è 3 kHz sopra il centro del flusso; un segnale 100 Hz sopra il VFO dà sempre 700 Hz
            const int rate = 192000;
            var a = new IqToAudio(rate) { PitchHz = 600, OffsetHz = 3000 };
            int n = rate;
            var iq = new float[2 * n];
            double off = 3100;
            for (int i = 0; i < n; i++) { double ph = 2 * Math.PI * off * i / rate; iq[2 * i] = (float)Math.Cos(ph); iq[2 * i + 1] = (float)Math.Sin(ph); }
            var audio = a.Process(iq, n).ToArray();
            int z = 0; int start = audio.Length / 2;
            for (int i = start + 1; i < audio.Length; i++) if (audio[i - 1] < 0 && audio[i] >= 0) z++;
            Assert.InRange(z / ((audio.Length - start) / 12000.0), 690, 710);
        }

        [Fact]
        public void Shifter_moves_signal_to_dc()
        {
            const int rate = 1920000;
            var sh = new IqShifter(rate) { ShiftHz = 5000 };
            int n = 19200;
            var iq = new float[2 * n];
            for (int i = 0; i < n; i++) { double ph = 2 * Math.PI * 5000 * i / rate; iq[2 * i] = (float)Math.Cos(ph); iq[2 * i + 1] = (float)Math.Sin(ph); }
            sh.Process(iq, n);
            for (int i = 100; i < n; i += 997) { Assert.InRange(iq[2 * i], 0.99, 1.01); Assert.InRange(iq[2 * i + 1], -0.01, 0.01); }
        }
    }
}
