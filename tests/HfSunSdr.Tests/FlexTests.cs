using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using HfSunSdr.Flex;
using HfSunSdr.Update;
using Xunit;

namespace HfSunSdr.Tests
{
    public class FlexTests
    {
        [Fact]
        public void Pacchetto_audio_DAX_in_mono()
        {
            var pay = new byte[8 * 3];
            float[] l = { 0.5f, -0.25f, 0.125f };
            for (int i = 0; i < 3; i++)
            {
                BinaryPrimitives.WriteSingleBigEndian(pay.AsSpan(i * 8), l[i]);
                BinaryPrimitives.WriteSingleBigEndian(pay.AsSpan(i * 8 + 4), 0.9f);
            }
            var d = Vita49.Build(0x04000008, Vita49.DaxAudio, pay);
            Assert.True(Vita49.TryParse(d, out var p));
            Assert.Equal(0x04000008u, p.StreamId);
            Assert.Equal(Vita49.DaxAudio, p.ClassCode);
            Assert.Equal(28, p.PayloadOffset);
            float[] mono = Array.Empty<float>();
            int n = Vita49.DaxToMono(d.AsSpan(p.PayloadOffset, p.PayloadLength), p.ClassCode, ref mono);
            Assert.Equal(3, n);
            Assert.Equal(l, mono[..3]);
        }

        [Fact]
        public void Discovery_letto()
        {
            var txt = Encoding.ASCII.GetBytes("discovery_protocol_version=3.0.0.2 model=FLEX-8600 serial=1234 version=4.1.3.39644 nickname=IZ0JNY callsign=IZ0JNY ip=192.168.1.50 port=4992 status=Available\0\0");
            var r = FlexRadioInfo.Parse(Vita49.DiscoveryText(Vita49.Build(0x800, Vita49.Discovery, txt)));
            Assert.NotNull(r);
            Assert.Equal("FLEX-8600", r!.Model);
            Assert.Equal("192.168.1.50", r.Ip);
            Assert.Equal(4992, r.Port);
        }

        [Fact]
        public void Testo_CWX()
        {
            Assert.Equal("CQ TEST +", FlexClient.CwxText("cq test |AR|"));
            Assert.Equal("5NN =", FlexClient.CwxText("5nn\n|BT|"));
        }

        [Theory]
        [InlineData("flex-v0.5.6", "flex-v", true)]
        [InlineData("v0.5.6", "flex-v", false)]
        [InlineData("mb1-v0.5.6", "flex-v", false)]
        [InlineData("flex-v0.5.6", "v", false)]
        [InlineData("flex-v0.5.6", "mb1-v", false)]
        [InlineData("mb1-v0.5.6", "mb1-v", true)]
        public void Tag_delle_edizioni(string tag, string prefix, bool own) => Assert.Equal(own, UpdateCheck.IsOwnTag(tag, prefix));

        [Fact]
        public void Versione_dal_tag_flex() => Assert.Equal(new Version(0, 5, 6), UpdateCheck.ParseTag("flex-v0.5.6"));

        /// <summary>
        /// Una radio finta sul TCP: SunKey_Flex si presenta, si lega a SmartSDR, segue la slice TX, crea il flusso DAX,
        /// accorda, manda il CWX e riceve l'eco dei caratteri e l'audio DAX in UDP.
        /// </summary>
        [Fact]
        public async Task Sessione_con_radio_finta()
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            int port = ((IPEndPoint)listener.LocalEndpoint).Port;
            var cmds = new List<string>();
            int udpPort = 0;
            var radio = Task.Run(async () =>
            {
                using var c = await listener.AcceptTcpClientAsync();
                var st = c.GetStream();
                var w = new System.IO.StreamWriter(st) { AutoFlush = true, NewLine = "\n" };
                var rd = new System.IO.StreamReader(st);
                await w.WriteLineAsync("V1.4.0.0");
                await w.WriteLineAsync("H5A5A0001");
                await w.WriteLineAsync("S5A5A0001|client 0x11223344 connected local_ptt=1 client_id=ABCD-1234 program=SmartSDR-Win station=IZ0JNY");
                await w.WriteLineAsync("S5A5A0001|radio model=FLEX-8600 slices=4");
                await w.WriteLineAsync("S5A5A0001|transmit freq=14.025 pitch=650 speed=28");
                await w.WriteLineAsync("S5A5A0001|display pan 0x40000000 center=14.050000 bandwidth=0.2");
                await w.WriteLineAsync("S5A5A0001|slice 0 in_use=1 RF_frequency=7.010000 mode=LSB index_letter=A client_handle=0x11223344 tx=0 pan=0x40000000 dax=0");
                await w.WriteLineAsync("S5A5A0001|slice 1 in_use=1 RF_frequency=14.025000 mode=CW index_letter=B client_handle=0x11223344 tx=1 pan=0x40000000 dax=0");
                string? line;
                while ((line = await rd.ReadLineAsync()) != null)
                {
                    int bar = line.IndexOf('|');
                    string seq = line[1..bar], cmd = line[(bar + 1)..];
                    lock (cmds) cmds.Add(cmd);
                    string body = "";
                    if (cmd.StartsWith("client udpport ")) udpPort = int.Parse(cmd[15..]);
                    if (cmd.StartsWith("stream create type=dax_rx")) body = "04000008";
                    if (cmd.StartsWith("cwx send")) body = "10,1";
                    await w.WriteLineAsync($"R{seq}|0|{body}");
                    if (cmd.StartsWith("cwx send"))
                        await w.WriteLineAsync("S5A5A0001|cwx sent=15");
                }
            });

            using var flex = new FlexClient("127.0.0.1", port);
            var echo = new StringBuilder();
            var gotAudio = new TaskCompletionSource<int>();
            bool empty = false;
            flex.CwMonitor += ch => { lock (echo) echo.Append(ch); };
            flex.CwQueueEmpty += () => empty = true;
            flex.RxAudio += (x, n, r) => gotAudio.TrySetResult(r);
            flex.Start();
            for (int i = 0; i < 100 && !flex.Ready; i++) await Task.Delay(50);
            Assert.True(flex.Ready);
            Assert.Equal("FLEX-8600", flex.Device);
            Assert.Equal(1, flex.SliceIndex);
            Assert.Equal(14_025_000, flex.FreqA);
            Assert.True(flex.IsCw);
            Assert.Equal(650, flex.CwPitchHz);
            for (int i = 0; i < 40 && !Has(cmds, "stream create type=dax_rx"); i++) await Task.Delay(50);
            Assert.True(Has(cmds, "client bind client_id=ABCD-1234"));
            Assert.True(Has(cmds, "slice set 1 dax=1"));
            Assert.True(Has(cmds, "stream create type=dax_rx dax_channel=1"));

            Assert.True(await flex.SetFreqAAsync(14_030_500));
            Assert.True(Has(cmds, "slice tune 1 14.030500"));
            Assert.True(await flex.SendCwAsync("TU 5NN"));
            Assert.True(Has(cmds, "cwx send \"TU\u007f5NN\" 1"));
            for (int i = 0; i < 40 && !empty; i++) await Task.Delay(50);
            Assert.True(empty);
            Assert.Equal("TU 5NN", echo.ToString());
            Assert.True(await flex.SetFreqBAsync(14_031_500));
            Assert.True(await flex.SetSplitAsync(true));
            Assert.True(Has(cmds, "slice set 1 xit_freq=1000"));
            Assert.True(Has(cmds, "slice set 1 xit_on=1"));

            // audio DAX in UDP alla porta registrata
            Assert.True(udpPort > 0);
            var pay = new byte[8 * 64];
            using (var u = new UdpClient())
                await u.SendAsync(Vita49.Build(0x04000008, Vita49.DaxAudio, pay), new IPEndPoint(IPAddress.Loopback, udpPort));
            Assert.Same(gotAudio.Task, await Task.WhenAny(gotAudio.Task, Task.Delay(3000)));
            Assert.Equal(24000, await gotAudio.Task);
            listener.Stop();
        }

        private static bool Has(List<string> cmds, string c) { lock (cmds) return cmds.Contains(c); }
    }
}
