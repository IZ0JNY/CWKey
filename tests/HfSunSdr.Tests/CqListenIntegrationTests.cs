using System;
using HfSunSdr.Morse;
using Xunit;

namespace HfSunSdr.Tests
{
    public class CqListenIntegrationTests
    {
        private static readonly DateTime T0 =
            new(2026, 12, 28, 0, 0, 0, DateTimeKind.Utc);

        [Theory]
        [InlineData("IU3NAP ", "IU3NAP")]
        [InlineData("DL5FCW ", "DL5FCW")]
        [InlineData("IU3NAP IU3", "IU3NAP")]
        [InlineData("EA8A", null)]
        [InlineData("E T E T 599", null)]
        public void FinalCheckBeforeRepeat(
            string heard, string? expected)
        {
            var cq = new CqRepeat();
            var listen = new CqListen();
            int sends = 0;

            cq.SendRequested += () => sends++;
            cq.Start(T0);
            cq.TxFinished(T0.AddSeconds(10));

            var now = T0.AddSeconds(25);
            listen.Add(heard, now);

            bool pending = true;
            string complete = listen.Complete(now, pending);

            Assert.False(listen.Hold(
                now, pending, TimeSpan.FromSeconds(10)));

            cq.Heard(complete, now,
                text => CqListen.Answer(
                    text, null, true, _ => true));

            if (cq.Active)
                cq.Tick(now);

            if (expected != null)
            {
                Assert.Equal(expected, cq.AnswerCall);
                Assert.Equal(CqRepeat.StopReason.Answer, cq.LastStop);
                Assert.Equal(1, sends);
            }
            else
            {
                Assert.True(cq.Active);
                Assert.Equal(2, sends);
            }
        }
    }
}