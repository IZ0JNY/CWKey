using HfSunSdr.Morse;
using Xunit;

namespace HfSunSdr.Tests
{
    public class DecodeQualityTests
    {
        [Fact]
        public void ReadableTextScoresHigh() => Assert.True(DecodeQuality.Score("CQ CQ DE IZ0JNY IZ0JNY K", null) >= DecodeQuality.Threshold);

        [Fact]
        public void GarbageScoresLow()
        {
            Assert.True(DecodeQuality.Score("/YGQT Q", null) < DecodeQuality.Threshold);
            Assert.True(DecodeQuality.Score("**6WO T", null) < DecodeQuality.Threshold);
            Assert.True(DecodeQuality.Score("EKB5 EIY59 K M6M TKE ET TM6", null) < DecodeQuality.Threshold);
        }
    }
}
