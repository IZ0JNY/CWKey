using HfSunSdr.Morse;
using Xunit;

namespace HfSunSdr.Tests
{
    public class CwSpeedTests
    {
        [Fact]
        public void Senza_parentesi_un_pezzo()
        {
            var p = CwSpeed.Split("CQ DE IZ0JNY K", 22);
            Assert.Single(p);
            Assert.Equal(("CQ DE IZ0JNY K", 22), p[0]);
        }

        [Fact]
        public void Piu_veloce_tra_le_parentesi()
        {
            var p = CwSpeed.Split("5NN >TU<", 22);
            Assert.Equal(2, p.Count);
            Assert.Equal(("5NN ", 22), p[0]);
            Assert.Equal(("TU", 24), p[1]);
        }

        [Fact]
        public void Piu_passi_e_limiti()
        {
            var p = CwSpeed.Split("<<A>>>B", 7);
            Assert.Equal(("A", 5), p[0]);
            Assert.Equal(("B", 11), p[1]);
            Assert.Equal(60, CwSpeed.Split(">>>>X", 58)[0].wpm);
        }
    }
}
