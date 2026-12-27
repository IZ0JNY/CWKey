using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using HfSunSdr.Rig;
using HfSunSdr.Yaesu;
using Xunit;

namespace HfSunSdr.Tests
{
    public class YaesuTests
    {
        /// <summary>FTDX10 finto: risponde alle domande CAT e ricorda i comandi ricevuti.</summary>
        private sealed class FakeFtdx10 : ICatLink
        {
            public long FA = 14_025_000, FB = 14_027_000;
            public char Mode = '3';
            public int Ks = 25, Kp = 30;
            public bool Tx, Split, Xt;
            public volatile bool Mute;
            public readonly string[] Memories = { "", "", "", "", "" };
            public readonly List<string> Commands = new();
            public event Action<string>? Received;

            public void Write(string command)
            {
                var sb = new StringBuilder();
                foreach (var c in command.Split(';', StringSplitOptions.RemoveEmptyEntries))
                {
                    lock (Commands) Commands.Add(c);
                    string a = c.Length > 2 ? c.Substring(2) : "";
                    switch (c.Substring(0, 2))
                    {
                        case "ID": sb.Append("ID0761;"); break;
                        case "FA": if (a.Length > 0) FA = long.Parse(a, CultureInfo.InvariantCulture); else sb.Append($"FA{FA:D9};"); break;
                        case "FB": if (a.Length > 0) FB = long.Parse(a, CultureInfo.InvariantCulture); else sb.Append($"FB{FB:D9};"); break;
                        case "MD": if (a.Length > 1) Mode = a[1]; else sb.Append($"MD0{Mode};"); break;
                        case "TX": if (a.Length > 0) Tx = a != "0"; else sb.Append(Tx ? "TX1;" : "TX0;"); break;
                        case "ST": if (a.Length > 0) Split = a != "0"; else sb.Append(Split ? "ST1;" : "ST0;"); break;
                        case "XT": if (a.Length > 0) Xt = a != "0"; else sb.Append(Xt ? "XT1;" : "XT0;"); break;
                        case "KS": if (a.Length > 0) Ks = int.Parse(a, CultureInfo.InvariantCulture); else sb.Append($"KS{Ks:D3};"); break;
                        case "KP": if (a.Length > 0) Kp = int.Parse(a, CultureInfo.InvariantCulture); else sb.Append($"KP{Kp:D2};"); break;
                        case "KM":
                            {
                                int m = a[0] - '1';
                                // come il FTDX10: la risposta è il testo allungato con spazi a 50 caratteri
                                if (a.Length == 1) sb.Append($"KM{a}{Memories[m].PadRight(50)};");
                                else Memories[m] = a.Substring(1).TrimEnd('}').TrimEnd();
                                break;
                            }
                    }
                }
                if (sb.Length > 0 && !Mute)
                {
                    // le risposte arrivano a pezzi, come dalla seriale
                    string r = sb.ToString();
                    int half = r.Length / 2;
                    Received?.Invoke(r.Substring(0, half));
                    Received?.Invoke(r.Substring(half));
                }
            }

            public bool Has(string cmd) { lock (Commands) return Commands.Contains(cmd); }
            public void Dispose() { }
        }

        private sealed class FakeKey : IKeyLine
        {
            public readonly Stopwatch Clock = Stopwatch.StartNew();
            public readonly List<(bool down, double ms)> Edges = new();
            /// <summary>Tutto in ordine: «K1»/«K0» tasto, «P1»/«P0» PTT.</summary>
            public readonly List<string> Events = new();
            public bool PttLine;
            public bool HasPtt => PttLine;
            public void SetKey(bool down) { lock (Edges) { Edges.Add((down, Clock.Elapsed.TotalMilliseconds)); Events.Add(down ? "K1" : "K0"); } }
            public void SetPtt(bool on) { lock (Edges) Events.Add(on ? "P1" : "P0"); }
            public void Dispose() { }
        }

        /// <summary>Cavo audio virtuale finto con l'IQ dell'SDR.</summary>
        private static YaesuClient Connect(FakeFtdx10 radio, IKeyLine? key = null)
        {
            var c = new YaesuClient(() => radio, key == null ? null : () => key, null, "TEST") { PollMs = 20 };
            c.Start();
            Wait(() => c.Ready && c.Device.Length > 0 && c.CwPitchHz > 0 && c.CwMacrosSpeed > 0);
            return c;
        }

        private static void Wait(Func<bool> cond, int ms = 3000)
        {
            var sw = Stopwatch.StartNew();
            while (!cond())
            {
                if (sw.ElapsedMilliseconds > ms) throw new TimeoutException();
                Thread.Sleep(5);
            }
        }

        // ---------------------------------------------------------------- protocollo

        [Fact]
        public void Formati_dei_comandi()
        {
            Assert.Equal("FA014025000;", YaesuCat.SetFreq('A', 14_025_000));
            Assert.Equal("FB007001500;", YaesuCat.SetFreq('b', 7_001_500));
            Assert.Equal("KS025;", YaesuCat.SetKeyerSpeed(25));
            Assert.Equal("KS060;", YaesuCat.SetKeyerSpeed(99));
            Assert.Equal("MD03;", YaesuCat.SetMode("cw"));
            Assert.Equal("MD07;", YaesuCat.SetMode("cw", cwLower: true));
            Assert.Equal("MD0C;", YaesuCat.SetMode("digu"));
            Assert.Equal(600, YaesuCat.PitchFromKp(30));
            Assert.Equal("FTDX10", YaesuCat.Model("0761"));
        }

        [Fact]
        public void Modi_letti()
        {
            Assert.Equal("cw", YaesuCat.ParseMode('3', out bool l)); Assert.False(l);
            Assert.Equal("cw", YaesuCat.ParseMode('7', out l)); Assert.True(l);
            Assert.Equal("usb", YaesuCat.ParseMode('2', out _));
            Assert.Equal("digu", YaesuCat.ParseMode('C', out _));
        }

        [Fact]
        public void Risposte_a_pezzi()
        {
            var b = new StringBuilder();
            Assert.Empty(YaesuCat.Split(b, "FA0140"));
            Assert.Equal(new[] { "FA014025000", "MD03" }, YaesuCat.Split(b, "25000;MD03;TX"));
            Assert.Equal(new[] { "TX0" }, YaesuCat.Split(b, "0;"));
            Assert.Equal(0, b.Length);
        }

        [Fact]
        public void Testo_per_il_keyer_della_radio()
        {
            Assert.Equal("CQ TEST IZ0JNY +", YaesuCat.KeyerText("cq  test\r\nIZ0JNY |AR|"));
            Assert.Equal("5NN TU", YaesuCat.KeyerText("5NN; TU}"));
            var parts = YaesuCat.SplitMessage(string.Join(" ", Enumerable.Repeat("CQ TEST", 10)), 50);
            Assert.All(parts, p => Assert.True(p.Length <= 50));
            Assert.Equal(string.Join(" ", Enumerable.Repeat("CQ TEST", 10)), string.Concat(parts));
        }

        [Fact]
        public void PARIS_dura_50_punti()
        {
            Assert.Equal(50, CwTimeline.Build("PARIS ").Sum(s => s.Units));
            Assert.Equal(1000, CwTimeline.DurationMs("PARIS ", 60), 3);
            var echo = CwTimeline.Build("E |SK|").Where(s => s.Echo != null).Select(s => s.Echo).ToList();
            Assert.Equal(new[] { "E", " ", "SK" }, echo);
        }

        // ---------------------------------------------------------------- client

        [Fact]
        public void Stato_letto_dalla_radio()
        {
            var radio = new FakeFtdx10 { Mode = '7', Kp = 40, Ks = 28 };
            using var c = Connect(radio);
            Assert.Equal("FTDX10", c.Device);
            Assert.Equal(14_025_000, c.FreqA);
            Assert.True(c.IsCw);
            Assert.True(c.IsCwLower);
            Assert.Equal(700, c.CwPitchHz);
            Assert.Equal(28, c.CwMacrosSpeed);
            Assert.True(radio.Has("AI0"));

            // la manopola gira: il programma lo vede al giro successivo
            radio.FA = 7_012_340;
            Wait(() => c.FreqA == 7_012_340);
        }

        [Fact]
        public void Comandi_alla_radio()
        {
            var radio = new FakeFtdx10();
            using var c = Connect(radio);
            Assert.True(c.SetFreqAAsync(14_030_500).Result);
            Assert.Equal(14_030_500, radio.FA);
            c.SetFreqBAsync(14_031_000).Wait();
            c.SetSplitAsync(true).Wait();
            Assert.True(radio.Split);
            Assert.Equal(14_031_000, radio.FB);
            c.SetCwMacrosSpeedAsync(32).Wait();
            Assert.Equal(32, radio.Ks);
            c.SetXitAsync(true, -40).Wait();
            Assert.True(radio.Has("RD0040"));
            Assert.True(radio.Xt);
            c.SetModulationAsync("usb").Wait();
            Assert.Equal('2', radio.Mode);
        }

        [Fact]
        public void Radio_muta_si_riapre()
        {
            var radio = new FakeFtdx10();
            var c = new YaesuClient(() => radio, null, null, "TEST") { PollMs = 20, ReplyTimeout = TimeSpan.FromMilliseconds(200) };
            var log = new List<string>();
            c.Log += l => { lock (log) log.Add(l); };
            using (c)
            {
                c.Start();
                Wait(() => c.Ready);
                radio.Mute = true;
                Wait(() => !c.Ready);
                lock (log) Assert.Contains(log, l => l.Contains("CAT RATE"));
            }
        }

        [Fact]
        public void CW_con_il_keyer_della_radio()
        {
            var radio = new FakeFtdx10 { Ks = 60 };
            using var c = Connect(radio);
            var echo = new StringBuilder();
            var empty = new ManualResetEventSlim();
            c.CwMonitor += ch => { lock (echo) echo.Append(ch); };
            c.CwQueueEmpty += () => empty.Set();
            Assert.True(c.SendCwAsync("tu 5nn |bt|").Result);
            Assert.True(empty.Wait(5000));
            Assert.True(radio.Has("KM1TU 5NN =}"));
            Assert.True(radio.Has("KY6"));
            lock (echo) Assert.Equal("TU 5NN BT", echo.ToString());
        }

        [Fact]
        public void Memoria_del_keyer_rimessa_dopo_la_trasmissione()
        {
            var radio = new FakeFtdx10 { Ks = 60 };
            radio.Memories[2] = "UR 5NN 5NN TU";
            using var c = new YaesuClient(() => radio, null, null, "TEST") { PollMs = 20, KeyerMemory = 3 };
            c.Start();
            Wait(() => c.Ready && c.CwMacrosSpeed > 0);
            var empty = new ManualResetEventSlim();
            c.CwQueueEmpty += () => empty.Set();
            c.SendCwAsync("TEST").Wait();
            Assert.True(empty.Wait(5000));
            Assert.True(radio.Has("KM3"));          // letta prima
            Assert.True(radio.Has("KM3TEST}"));     // usata
            Assert.True(radio.Has("KY8"));
            Assert.False(radio.Has("KM1TEST}"));    // la memoria 1 non si tocca
            Wait(() => radio.Memories[2] == "UR 5NN 5NN TU");
            Assert.True(radio.Has("KM3" + "UR 5NN 5NN TU".PadRight(50)));   // rimessa byte per byte, con gli spazi
            Assert.Equal("", radio.Memories[0]);
        }

        [Fact]
        public void Memoria_del_keyer_rimessa_alla_chiusura()
        {
            var radio = new FakeFtdx10 { Ks = 5 };   // lento: si chiude mentre trasmette
            radio.Memories[0] = "CQ CQ DE YO9VA K";
            var c = new YaesuClient(() => radio, null, null, "TEST") { PollMs = 20 };
            c.Start();
            Wait(() => c.Ready && c.CwMacrosSpeed > 0);
            c.SendCwAsync("PARIS PARIS").Wait();
            Wait(() => radio.Memories[0] == "PARIS PARIS");
            c.Dispose();
            Assert.Equal("CQ CQ DE YO9VA K", radio.Memories[0]);
        }

        [Fact]
        public void CW_lungo_a_pezzi_di_50()
        {
            var radio = new FakeFtdx10 { Ks = 60 };
            using var c = Connect(radio);
            var empty = new ManualResetEventSlim();
            c.CwQueueEmpty += () => empty.Set();
            c.SendCwAsync("CQ CQ CQ DE IZ0JNY IZ0JNY IZ0JNY CQ CQ CQ DE IZ0JNY IZ0JNY K").Wait();
            Assert.True(empty.Wait(20000));
            List<string> km;
            lock (radio.Commands) km = radio.Commands.Where(x => x.StartsWith("KM1") && x.Contains("IZ0JNY")).ToList();
            Assert.Equal(2, km.Count);
            Assert.All(km, k => Assert.True(k.Length - 4 <= 50));
        }

        [Fact]
        public void CW_con_DTR_tempi_giusti()
        {
            var radio = new FakeFtdx10 { Ks = 30 };   // punto di 40 ms
            var key = new FakeKey();
            using var c = Connect(radio, key);
            Assert.True(c.KeyLineActive);
            c.SetCwMacrosDelayAsync(0).Wait();
            var empty = new ManualResetEventSlim();
            c.CwQueueEmpty += () => empty.Set();
            var echo = new StringBuilder();
            c.CwMonitor += ch => { lock (echo) echo.Append(ch); };
            c.SendCwAsync("TE").Wait();
            Assert.True(empty.Wait(5000));
            lock (echo) Assert.Equal("TE", echo.ToString());
            // PTT via CAT prima e dopo
            Assert.True(radio.Has("TX1"));
            Assert.True(radio.Has("TX0"));
            List<(bool down, double ms)> e;
            lock (key.Edges) e = key.Edges.ToList();
            // T: giù 3 punti, su 3; E: giù 1 punto, su 3
            Assert.True(e[0].down); Assert.False(e[1].down); Assert.True(e[2].down); Assert.False(e[3].down);
            // tempi contati dall'inizio (il keyer recupera i ritardi, non li somma): linea 120 ms, pausa 120 ms, punto 40 ms
            Assert.InRange(e[1].ms - e[0].ms, 115, 160);
            Assert.InRange(e[2].ms - e[0].ms, 235, 280);
            Assert.InRange(e[3].ms - e[0].ms, 275, 320);
        }

        [Fact]
        public void Stop_ferma_subito()
        {
            var radio = new FakeFtdx10 { Ks = 10 };
            var key = new FakeKey();
            using var c = Connect(radio, key);
            c.SetCwMacrosDelayAsync(0).Wait();
            c.SendCwAsync("CQ CQ CQ CQ CQ").Wait();
            Thread.Sleep(300);
            c.StopCwAsync().Wait();
            Thread.Sleep(300);
            lock (key.Edges) Assert.False(key.Edges[^1].down);
            Assert.False(radio.Tx);
        }

        // ---------------------------------------------------------------- SDR sul tap RF

        private static List<string> SendWithKey(FakeFtdx10 radio, FakeKey key, PttMode ptt, string text)
        {
            using var c = new YaesuClient(() => radio, () => key, null, "TEST") { PollMs = 20, Ptt = ptt };
            c.Start();
            Wait(() => c.Ready && c.CwMacrosSpeed > 0);
            c.SetCwMacrosDelayAsync(20).Wait();
            var empty = new ManualResetEventSlim();
            c.CwQueueEmpty += () => empty.Set();
            c.SendCwAsync(text).Wait();
            Assert.True(empty.Wait(5000));
            lock (key.Edges) return key.Events.ToList();
        }

        [Fact]
        public void PTT_sull_altra_linea()
        {
            var radio = new FakeFtdx10 { Ks = 60 };
            var key = new FakeKey { PttLine = true };
            var ev = SendWithKey(radio, key, PttMode.Rts, "E");
            // PTT prima del primo segno, tolto dopo l'ultimo
            Assert.Equal("P1", ev.First());
            Assert.Equal("K1", ev[1]);
            Assert.Equal("P0", ev.Last());
            Assert.Equal("K0", ev[^2]);
            Assert.False(radio.Has("TX1"));   // niente PTT via CAT
        }

        [Fact]
        public void PTT_nessuno_solo_break_in()
        {
            var radio = new FakeFtdx10 { Ks = 60 };
            var key = new FakeKey();
            var ev = SendWithKey(radio, key, PttMode.None, "E");
            Assert.DoesNotContain("P1", ev);
            Assert.False(radio.Has("TX1"));
            Assert.Contains("K1", ev);
        }

        [Fact]
        public void PTT_via_CAT()
        {
            var radio = new FakeFtdx10 { Ks = 60 };
            var key = new FakeKey();
            SendWithKey(radio, key, PttMode.Cat, "E");
            Assert.True(radio.Has("TX1"));
            Assert.True(radio.Has("TX0"));
        }

        [Fact]
        public void KEY_e_PTT_non_sulla_stessa_linea()
        {
            Assert.Throws<ArgumentException>(() => new SerialKeyLine("COM99", useRts: true, ptt: PttMode.Rts));
            Assert.Throws<ArgumentException>(() => new SerialKeyLine("COM99", useRts: false, ptt: PttMode.Dtr));
        }

        // ---------------------------------------------------------------- nomi delle porte

        [Fact]
        public void Nomi_delle_porte_del_CP2105()
        {
            Assert.Equal("Silicon Labs CP2105 Dual USB to UART Bridge Controller Enhanced COM Port",
                ComPorts.Describe("usb-Silicon_Labs_CP2105_Dual_USB_to_UART_Bridge_Controller_01A2B3C4-if00-port0"));
            Assert.Equal("Silicon Labs CP2105 Dual USB to UART Bridge Controller Standard COM Port",
                ComPorts.Describe("usb-Silicon_Labs_CP2105_Dual_USB_to_UART_Bridge_Controller_01A2B3C4-if01-port0"));
            Assert.Equal("FTDI FT232R USB UART (if00)", ComPorts.Describe("usb-FTDI_FT232R_USB_UART_A50285BI-if00-port0"));
            var p = new ComPortInfo("COM6", "Silicon Labs Dual CP2105 USB to UART Bridge: Standard COM Port");
            Assert.True(p.IsStandard);
            Assert.False(p.IsEnhanced);
            Assert.Equal("COM6 – Silicon Labs Dual CP2105 USB to UART Bridge: Standard COM Port", p.ToString());
            Assert.Equal("COM7", new ComPortInfo("COM7", "").ToString());
        }

        [Fact]
        public void Porte_lette_da_by_id()
        {
            if (OperatingSystem.IsWindows()) return;
            string dir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "byid-" + Guid.NewGuid().ToString("N"));
            System.IO.Directory.CreateDirectory(dir);
            try
            {
                System.IO.File.CreateSymbolicLink(System.IO.Path.Combine(dir, "usb-Silicon_Labs_CP2105_Dual_USB_to_UART_Bridge_Controller_01A2B3C4-if01-port0"), "../../ttyUSB1");
                var names = new Dictionary<string, string>();
                ComPorts.FromById(names, dir);
                var full = System.IO.Path.GetFullPath(System.IO.Path.Combine(dir, "../../ttyUSB1"));
                Assert.Contains("Standard COM Port", names[full]);
            }
            finally { System.IO.Directory.Delete(dir, true); }
        }

    }
}
