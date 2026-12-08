using System;
using HfSunSdr.Settings;
using HfSunSdr.Tci;
using Xunit;

namespace HfSunSdr.Tests
{
    /// <summary>Server TCI diversi da ExpertSDR3: Thetis (Hermes Lite 2, ANAN, Red Pitaya) e gli altri.</summary>
    public class ThetisTests
    {
        [Fact]
        public void Thetis_and_other_tci_radio_kinds()
        {
            Assert.Contains("thetis", AppSettings.RadioKeys);
            Assert.Contains("tci", AppSettings.RadioKeys);
            Assert.Equal(AppSettings.RadioKeys.Length, AppSettings.RadioNames.Length);
            var t = new AppSettings { Radio = "thetis" };
            Assert.True(t.IsThetis);
            Assert.False(t.IsExpertSdr);
            Assert.True(new AppSettings { Radio = "mb1" }.IsExpertSdr);
            Assert.Equal(50001, AppSettings.DefaultTciPort("thetis"));
            Assert.Equal(50001, AppSettings.DefaultTciPort("tci"));
            Assert.Equal(40001, AppSettings.DefaultTciPort("sunsdr"));
        }

        [Fact]
        public void Saved_thetis_port_survives_the_radio_list_flicking()
        {
            // Thetis salvato sulla porta 40001 (non quella di serie): la finestra non deve rimettere 50001
            int p = 40001;
            p = AppSettings.PortForRadio("sunsdr", "thetis", p, "thetis", 40001);
            p = AppSettings.PortForRadio("thetis", "sunsdr", p, "thetis", 40001);
            Assert.Equal(40001, p);
            // nessun cambio di radio: la porta resta
            Assert.Equal(40001, AppSettings.PortForRadio("thetis", "thetis", 40001, "thetis", 40001));
            // da SunSDR a Thetis la prima volta: porta di serie di Thetis
            Assert.Equal(50001, AppSettings.PortForRadio("thetis", "sunsdr", 40001, "sunsdr", 40001));
            // una porta scritta a mano resta com'è
            Assert.Equal(12345, AppSettings.PortForRadio("thetis", "sunsdr", 12345, "sunsdr", 40001));
            // da Thetis salvato su 50001 a SunSDR: 40001
            Assert.Equal(40001, AppSettings.PortForRadio("sunsdr", "thetis", 50001, "thetis", 50001));
        }

        [Fact]
        public void Iq_without_dds_uses_the_vfo_as_centre()
        {
            var c = new TciClient("127.0.0.1", 50001);
            c.OnText("vfo:0,0,14025000;modulation:0,cw;");
            long centre = 0;
            c.IqData += (_, _, _, ctr) => centre = ctr;
            var block = TciClient.BuildIqBlock(0, 48000, new float[256]);
            c.OnBinary(block, block.Length);
            Assert.Equal(14025000, centre);
            c.OnText("dds:0,14030000;");
            c.OnBinary(block, block.Length);
            Assert.Equal(14030000, centre);
        }

        [Fact]
        public void Int16_stereo_audio_is_read_as_mono()
        {
            var c = new TciClient("127.0.0.1", 50001);
            float second = 0; int got = 0, rate = 0;
            c.RxAudio += (x, n, r) => { second = x[1]; got = n; rate = r; };
            int frames = 100;
            var d = new byte[64 + frames * 2 * 2];
            BitConverter.TryWriteBytes(d.AsSpan(4), 48000u);
            BitConverter.TryWriteBytes(d.AsSpan(8), 0u);
            BitConverter.TryWriteBytes(d.AsSpan(24), 1u);
            BitConverter.TryWriteBytes(d.AsSpan(28), 2u);
            BitConverter.TryWriteBytes(d.AsSpan(64 + 4), (short)16384);
            c.OnBinary(d, d.Length);
            Assert.Equal(frames, got);
            Assert.Equal(48000, rate);
            Assert.Equal(0.5f, second, 3);
        }
    }
}
