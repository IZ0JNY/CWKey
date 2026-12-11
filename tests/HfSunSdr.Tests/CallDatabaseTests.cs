// SPDX-License-Identifier: GPL-3.0-or-later
using System.IO;
using System.Linq;
using System.Text;
using HfSunSdr.Morse;
using Xunit;

namespace HfSunSdr.Tests
{
    public class CallDatabaseTests
    {
        [Fact]
        public void ReadsMasterDta()
        {
            // indice binario e poi nominativi separati da zeri, come in MASTER.DTA
            var bytes = new byte[] { 0x10, 0x27, 0, 0, 0xFF, 0x01 }
                .Concat(Encoding.ASCII.GetBytes("IK0ABC\0DL1XYZ\0EA8/OH2BH\0ABC\0123\0")).ToArray();
            var calls = CallDatabase.ReadDta(bytes).ToList();
            Assert.Equal(new[] { "IK0ABC", "DL1XYZ", "EA8/OH2BH" }, calls);

            string path = Path.Combine(Path.GetTempPath(), "sunkey-test-MASTER.DTA");
            File.WriteAllBytes(path, bytes);
            try
            {
                var db = CallDatabase.Load(path)!;
                Assert.True(db.Contains("IK0ABC"));
                Assert.True(db.Contains("DL1XYZ/P"));
                Assert.False(db.Contains("IK0ABD"));
            }
            finally { File.Delete(path); }
        }

        [Fact]
        public void BundledScpIsEmbedded()
        {
            using var res = typeof(CallDatabase).Assembly.GetManifestResourceStream("Scp.SCP.DB");
            Assert.NotNull(res);
            Assert.True(res!.Length > 100_000);
        }
    }
}
