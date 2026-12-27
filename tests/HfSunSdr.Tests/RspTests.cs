using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using HfSunSdr.Rig;
using HfSunSdr.Sdr;
using HfSunSdr.Yaesu;
using Xunit;

namespace HfSunSdr.Tests
{
    public class RspTests
    {
        private sealed class FakeSource : ITunableIqSource
        {
            public FakeSource(int rate, long hz) { SampleRate = rate; CenterHz = hz; }
            public event Action<float[], int, int>? Iq;
            public event Action<string>? Log { add { } remove { } }
            public string Name => "RSP1A finto";
            public long CenterHz { get; private set; }
            public int SampleRate { get; }
            public int Tunes;
            public bool Disposed;
            public void Tune(long hz) { CenterHz = hz; Tunes++; }
            public void Start() { }
            public void Stop() { }
            public void Dispose() => Disposed = true;
            public void Send(float[] iq) => Iq?.Invoke(iq, iq.Length / 2, SampleRate);
        }

        private static float[] Tone(int rate, double hz, double seconds)
        {
            var x = new float[2 * (int)(rate * seconds)];
            for (int i = 0; i < x.Length / 2; i++) { double p = 2 * Math.PI * hz * i / rate; x[2 * i] = (float)Math.Cos(p); x[2 * i + 1] = (float)Math.Sin(p); }
            return x;
        }

        private static double Level(float[] a, int from, int n, double hz)
        {
            double c = 0, s = 0;
            for (int i = 0; i < n; i++) { double p = 2 * Math.PI * hz * i / 12000; c += a[from + i] * Math.Cos(p); s += a[from + i] * Math.Sin(p); }
            return 2 * Math.Sqrt(c * c + s * s) / n;
        }

        private static void Wait(Func<bool> cond, int ms = 8000)
        {
            var sw = Stopwatch.StartNew();
            while (!cond()) { if (sw.ElapsedMilliseconds > ms) throw new TimeoutException(); Thread.Sleep(5); }
        }

        /// <summary>La stazione alla frequenza ascoltata esce alla nota scelta; quella a specchio e quelle vicine no.</summary>
        [Theory]
        [InlineData(48000, 600)]
        [InlineData(96000, 600)]
        [InlineData(192000, 750)]
        public void Demodulatore_nota_giusta_senza_specchio(int rate, double pitch)
        {
            double Out(double fromCentre)
            {
                var d = new CwDemodulator(rate, pitch) { OffsetHz = 5000 };
                int n = d.Process(Tone(rate, fromCentre, 0.5), rate / 2, out var a);
                Assert.InRange(n, 5990, 6010);
                double f = fromCentre - 5000 + pitch;
                return Level(a, 2000, 3600, Math.Abs(f));
            }
            Assert.InRange(Out(5000), 0.9, 1.1);
            Assert.InRange(Out(5300), 0.9, 1.1);
            Assert.True(Out(5000 - 2 * pitch) < 0.01);
            Assert.True(Out(5000 + 6000) < 0.01);
            Assert.True(Out(-5000) < 0.01);
        }

        [Fact]
        public void Da_solo_si_accorda_e_non_trasmette()
        {
            var made = new List<FakeSource>();
            using var r = new RspRadio((rate, hz) => { var f = new FakeSource(rate, hz); made.Add(f); return f; }, 48000, 14_025_000, 600);
            r.Start();
            Wait(() => r.Ready);
            int audio = 0; long centre = 0;
            r.RxAudio += (_, n, _) => audio += n;
            r.IqData += (_, _, _, c) => centre = c;
            made[0].Send(new float[9600]);
            Assert.True(audio > 0);
            Assert.Equal(14_031_370, centre);                     // mai la stazione sulla continua
            Assert.True(r.SetFreqAAsync(14_035_000).Result);      // dentro la banda: il centro non si muove
            Assert.Equal(0, made[0].Tunes);
            Assert.True(r.SetFreqAAsync(7_025_000).Result);       // altra banda
            Assert.Equal(7_031_370, made[0].CenterHz);
            Assert.False(r.SendCwAsync("CQ").Result);
            Assert.False(r.SetTrxAsync(true).Result);
        }

        [Fact]
        public void Cambio_di_larghezza_riapre_il_ricevitore()
        {
            var made = new List<FakeSource>();
            using var r = new RspRadio((rate, hz) => { var f = new FakeSource(rate, hz); made.Add(f); return f; }, 48000, 14_025_000, 600);
            r.Start();
            Wait(() => r.Ready);
            r.StartIqAsync(192000).Wait();
            Assert.Equal(2, made.Count);
            Assert.True(made[0].Disposed);
            Assert.Equal(192000, made[1].SampleRate);
        }

        /// <summary>RSP1A assente all'inizio e poi staccato: si riprova da soli.</summary>
        [Fact]
        public void Riapre_se_manca_o_smette()
        {
            int tries = 0; var made = new List<FakeSource>();
            using var r = new RspRadio((rate, hz) => { if (++tries == 1) throw new InvalidOperationException("nessun ricevitore"); var f = new FakeSource(rate, hz); lock (made) made.Add(f); return f; }, 48000, 14_025_000, 600);
            r.Start();
            Wait(() => r.Status == "nessun ricevitore");
            Assert.False(r.Ready);
            Wait(() => r.Ready);
            Wait(() => { lock (made) return made.Count == 2; }, 15000);   // non manda niente: si riapre
            Assert.True(made[0].Disposed);
        }

        private sealed class FakeCat : ICatLink
        {
            public long FA = 14_025_000; public readonly List<string> Commands = new();
            public event Action<string>? Received;
            public void Write(string command)
            {
                foreach (var c in command.Split(';', StringSplitOptions.RemoveEmptyEntries))
                {
                    lock (Commands) Commands.Add(c);
                    if (c == "ID") Received?.Invoke("ID0761;");
                    else if (c == "FA") Received?.Invoke($"FA{FA:D9};");
                    else if (c.StartsWith("FA")) FA = long.Parse(c[2..]);
                    else if (c == "FB") Received?.Invoke("FB014027000;");
                    else if (c == "MD0") Received?.Invoke("MD03;");
                    else if (c == "TX") Received?.Invoke("TX0;");
                    else if (c == "ST") Received?.Invoke("ST0;");
                    else if (c == "KS") Received?.Invoke("KS025;");
                    else if (c == "KP") Received?.Invoke("KP30;");
                }
            }
            public void Dispose() { }
        }

        /// <summary>Con l'FTDX10: l'RSP1A segue il VFO della radio, frequenza e trasmissione vanno alla radio.</summary>
        [Fact]
        public void Con_FTDX10_segue_la_radio()
        {
            var cat = new FakeCat(); FakeSource? src = null;
            using var r = new RspRadio((rate, hz) => src = new FakeSource(rate, hz), 48000, 14_025_000, 600, new YaesuClient(() => cat, null, null, "TEST") { PollMs = 20 });
            r.Start();
            Wait(() => r.Ready && r.RspOpen);
            Assert.Contains("FTDX10", r.Device);
            int audio = 0; r.RxAudio += (_, n, _) => audio += n;
            int iq = 0; r.IqData += (_, n, _, _) => iq += n;
            src!.Send(new float[960]);
            Assert.Equal(480, iq);
            Assert.Equal(0, audio);                               // l'audio è quello della radio
            cat.FA = 7_020_000;                                   // manopola della radio su un'altra banda
            Wait(() => src.CenterHz == 7_026_370);
            Assert.True(r.SetFreqAAsync(7_030_000).Result);
            Wait(() => cat.FA == 7_030_000);
            Assert.True(r.SendCwAsync("TEST").Result);
            Wait(() => { lock (cat.Commands) return cat.Commands.Any(c => c.StartsWith("KM") && c.Contains("TEST")); });
        }

        /// <summary>Le posizioni nelle strutture della SDRplay API, ricavate dall'ordine dei campi della specifica 3.15 (x64).</summary>
        [Fact]
        public void Strutture_della_API()
        {
            Assert.Equal(96, SdrPlayApi.DeviceSize);
            Assert.Equal((0, 8, 44, 45), (SdrPlayApi.DpPpm, SdrPlayApi.DpFsHz, SdrPlayApi.DpRsp1aRfNotch, SdrPlayApi.DpRsp1aDabNotch));
            Assert.Equal((0, 12, 16, 40), (SdrPlayApi.RxBwType, SdrPlayApi.RxGainGrdB, SdrPlayApi.RxGainLna, SdrPlayApi.RxRfHz));
            Assert.Equal((72, 74, 80, 84), (SdrPlayApi.RxDcEnable, SdrPlayApi.RxDecEnable, SdrPlayApi.RxAgcEnable, SdrPlayApi.RxAgcSetPoint));
        }
    }
}
