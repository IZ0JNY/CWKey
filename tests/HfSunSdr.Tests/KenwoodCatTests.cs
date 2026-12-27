using System.Collections.Generic;
using HfSunSdr.Cat;
using Xunit;

namespace HfSunSdr.Tests
{
    public class KenwoodCatTests
    {
        private sealed class FakeRig : ICatRig
        {
            public long FreqA { get; set; } = 14_025_000;
            public long FreqB { get; set; } = 14_030_000;
            public string Modulation { get; set; } = "cw";
            public bool Trx { get; set; }
            public bool Split { get; set; }
            public int CwSpeed { get; set; } = 28;
            public float RxDbm { get; set; } = -73;
            public readonly List<string> Sent = new();
            public void SetFreqA(long hz) => FreqA = hz;
            public void SetFreqB(long hz) => FreqB = hz;
            public void SetModulation(string m) => Modulation = m;
            public void SetTrx(bool tx) => Trx = tx;
            public void SetSplit(bool on) => Split = on;
            public void SetCwSpeed(int wpm) => CwSpeed = wpm;
            public void SendCw(string text) => Sent.Add(text);
        }

        [Fact]
        public void Frequenza_letta_e_scritta()
        {
            var r = new FakeRig(); var c = new KenwoodCat(r);
            Assert.Equal("FA00014025000;", c.Feed("FA;"));
            Assert.Equal("FB00014030000;", c.Feed("FB;"));
            Assert.Equal("", c.Feed("FA00007000000;"));
            Assert.Equal(7_000_000, r.FreqA);
        }

        [Fact]
        public void IF_lungo_38_caratteri()
        {
            var r = new FakeRig { Trx = true, Split = true };
            string s = new KenwoodCat(r).Feed("IF;");
            Assert.Equal(38, s.Length);
            Assert.Equal("IF00014030000     +000000000130010000;", s);   // con lo split: frequenza di TX (VFO B)
        }

        [Fact]
        public void IF_senza_split_frequenza_VFO_A()
        {
            string s = new KenwoodCat(new FakeRig()).Feed("IF;");
            Assert.StartsWith("IF00014025000", s);
        }

        [Fact]
        public void Comandi_spezzati_e_insieme()
        {
            var c = new KenwoodCat(new FakeRig());
            Assert.Equal("", c.Feed("I"));
            Assert.Equal("ID019;MD3;", c.Feed("D;MD;"));
        }

        [Theory]
        [InlineData("usb", '2')]
        [InlineData("lsb", '1')]
        [InlineData("cw", '3')]
        [InlineData("am", '5')]
        [InlineData("nfm", '4')]
        [InlineData("digu", '2')]
        public void Modi(string tci, char k) => Assert.Equal(k, KenwoodCat.ModeDigit(tci));

        [Fact]
        public void Trasmissione_modo_split_e_sconosciuti()
        {
            var r = new FakeRig(); var c = new KenwoodCat(r);
            c.Feed("TX;"); Assert.True(r.Trx);
            c.Feed("RX;"); Assert.False(r.Trx);
            c.Feed("MD2;"); Assert.Equal("usb", r.Modulation);
            c.Feed("FT1;"); Assert.True(r.Split);
            Assert.Equal("?;", c.Feed("ZZ;"));
            Assert.Equal("PS1;", c.Feed("PS;"));
            Assert.Equal("", c.Feed("AI2;"));
            Assert.Equal("AI2;", c.Feed("AI;"));
            Assert.Equal("KS028;", c.Feed("KS;"));
            c.Feed("KY CQ TEST              ;");
            Assert.Equal("CQ TEST", Assert.Single(r.Sent));
        }

        [Fact]
        public void S_meter() => Assert.Equal(15, KenwoodCat.SMeter(-73));
    }
}
