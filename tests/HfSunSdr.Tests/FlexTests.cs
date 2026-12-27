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
        public void Modello_dalla_risposta_info()
        {
            Assert.Equal("FLEX-8600", FlexClient.ModelFromInfo("model=\"FLEX-8600\",chassis_serial=\"1234\",name=\"x\""));
            Assert.Equal("FLEX-6400", FlexClient.ModelFromInfo("name=a,model=FLEX-6400"));
            Assert.Equal("", FlexClient.ModelFromInfo("name=a"));
        }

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
                await w.WriteLineAsync("S5A5A0001|radio slices=4 panadapters=4");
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
                    if (cmd == "info") body = "model=\"FLEX-8600\",chassis_serial=\"1234-5678\",name=\"FLEX\",callsign=\"IZ0JNY\"";
                    if (cmd.StartsWith("stream create type=dax_rx")) body = "04000008";
                    if (cmd.StartsWith("cwx send")) body = "10,1";
                    if (cmd.StartsWith("slice create")) body = "2";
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
            // split = slice B di trasmissione sullo stesso panorama (VFO B in SmartSDR)
            Assert.True(await flex.SetFreqBAsync(14_031_500));
            Assert.True(await flex.SetSplitAsync(true));
            Assert.True(Has(cmds, "slice create pan=0x40000000 freq=14.031500 mode=CW"));
            Assert.True(Has(cmds, "slice set 2 tx=1"));
            Assert.True(flex.Split);
            Assert.Equal(14_031_500, flex.FreqB);
            Assert.Equal(1, flex.SliceIndex);   // si resta sulla slice di ricezione
            Assert.True(await flex.SetFreqBAsync(14_032_000));
            Assert.True(Has(cmds, "slice tune 2 14.032000"));
            Assert.True(await flex.SetSplitAsync(false));
            Assert.True(Has(cmds, "slice set 1 tx=1"));
            Assert.True(Has(cmds, "slice remove 2"));
            Assert.False(flex.Split);

            // audio DAX in UDP alla porta registrata
            Assert.True(udpPort > 0);
            var pay = new byte[8 * 64];
            using (var u = new UdpClient())
                await u.SendAsync(Vita49.Build(0x04000008, Vita49.DaxAudio, pay), new IPEndPoint(IPAddress.Loopback, udpPort));
            Assert.Same(gotAudio.Task, await Task.WhenAny(gotAudio.Task, Task.Delay(3000)));
            Assert.Equal(24000, await gotAudio.Task);
            listener.Stop();
        }

        /// <summary>
        /// Due operatori sulla stessa radio (MultiFlex, come II9P): postazione di sinistra con il panorama su DAX IQ 1
        /// e lo skimmer di un'altra copia di CWKey acceso, postazione di destra (questo PC) con DAX IQ 2 scelto.
        /// CWKey di destra deve legarsi alla postazione di destra, seguire la sua slice e non toccare DAX IQ 1.
        /// </summary>
        [Theory]
        [InlineData(true)]    // la postazione di destra ha il nome di questo PC
        [InlineData(false)]   // nomi qualsiasi: decide il panorama già su DAX IQ 2
        public async Task Due_operatori_DAX_IQ_2(bool stationIsThisPc)
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            int port = ((IPEndPoint)listener.LocalEndpoint).Port;
            var cmds = new List<string>();
            string right = stationIsThisPc ? Environment.MachineName : "DESTRA";
            var radio = Task.Run(async () =>
            {
                using var c = await listener.AcceptTcpClientAsync();
                var st = c.GetStream();
                var w = new System.IO.StreamWriter(st) { AutoFlush = true, NewLine = "\n" };
                var rd = new System.IO.StreamReader(st);
                await w.WriteLineAsync("V3.4.0.0");
                await w.WriteLineAsync("H5A5A0009");
                await w.WriteLineAsync("S5A5A0009|client 0x11111111 connected local_ptt=1 client_id=LEFT-1 program=SmartSDR-Win station=SINISTRA");
                await w.WriteLineAsync($"S5A5A0009|client 0x22222222 connected local_ptt=1 client_id=RIGHT-2 program=SmartSDR-Win station={right}");
                await w.WriteLineAsync("S5A5A0009|radio model=FLEX-6600 slices=4");
                await w.WriteLineAsync("S5A5A0009|display pan 0x40000000 center=14.020000 bandwidth=0.2 daxiq_channel=1 client_handle=0x11111111");
                await w.WriteLineAsync("S5A5A0009|display pan 0x40000001 center=7.020000 bandwidth=0.2 daxiq_channel=" + (stationIsThisPc ? "0" : "2") + " client_handle=0x22222222");
                await w.WriteLineAsync("S5A5A0009|stream 0x20000000 type=dax_iq daxiq_channel=1 pan=0x40000000 daxiq_rate=48000 client_handle=0x33333333");
                await w.WriteLineAsync("S5A5A0009|slice 0 in_use=1 RF_frequency=14.025000 mode=CW index_letter=A client_handle=0x11111111 tx=1 pan=0x40000000 dax=1");
                await w.WriteLineAsync("S5A5A0009|slice 1 in_use=1 RF_frequency=7.015000 mode=CW index_letter=A client_handle=0x22222222 tx=1 pan=0x40000001 dax=0");
                string? line;
                while ((line = await rd.ReadLineAsync()) != null)
                {
                    int bar = line.IndexOf('|');
                    string seq = line[1..bar], cmd = line[(bar + 1)..];
                    lock (cmds) cmds.Add(cmd);
                    string body = "";
                    if (cmd.StartsWith("stream create type=dax_rx")) body = "04000008";
                    if (cmd.StartsWith("stream create type=dax_iq")) body = "20000001";
                    await w.WriteLineAsync($"R{seq}|0|{body}");
                }
            });

            using var flex = new FlexClient("127.0.0.1", port, 0, 2) { IqWanted = 48000 };
            flex.Start();
            for (int i = 0; i < 100 && !flex.Ready; i++) await Task.Delay(50);
            Assert.True(flex.Ready);
            for (int i = 0; i < 60 && !Has(cmds, "stream set 0x20000001 daxiq_rate=48000"); i++) await Task.Delay(50);
            Assert.True(Has(cmds, "client bind client_id=RIGHT-2"));
            Assert.False(Has(cmds, "client bind client_id=LEFT-1"));
            Assert.Equal(1, flex.SliceIndex);
            Assert.Equal(7_015_000, flex.FreqA);
            Assert.True(Has(cmds, "slice set 1 dax=2"));
            Assert.True(Has(cmds, "stream create type=dax_iq daxiq_channel=2"));
            // il panorama di sinistra (DAX IQ 1) non si tocca
            lock (cmds) Assert.DoesNotContain(cmds, x => x.StartsWith("display pan set 0x40000000"));
            if (stationIsThisPc) Assert.True(Has(cmds, "display pan set 0x40000001 daxiq_channel=2"));
            else lock (cmds) Assert.DoesNotContain(cmds, x => x.StartsWith("display pan set"));
            listener.Stop();
        }

        /// <summary>Una sola postazione con due panorami: la slice seguita in automatico è quella del panorama su DAX IQ 2.</summary>
        [Fact]
        public async Task Una_postazione_segue_il_panorama_del_DAX_IQ()
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            int port = ((IPEndPoint)listener.LocalEndpoint).Port;
            var cmds = new List<string>();
            var radio = Task.Run(async () =>
            {
                using var c = await listener.AcceptTcpClientAsync();
                var st = c.GetStream();
                var w = new System.IO.StreamWriter(st) { AutoFlush = true, NewLine = "\n" };
                var rd = new System.IO.StreamReader(st);
                await w.WriteLineAsync("V3.4.0.0");
                await w.WriteLineAsync("H5A5A0009");
                await w.WriteLineAsync("S5A5A0009|client 0x11111111 connected local_ptt=1 client_id=ONE-1 program=SmartSDR-Win station=II9P");
                await w.WriteLineAsync("S5A5A0009|display pan 0x40000000 center=14.020000 daxiq_channel=1 client_handle=0x11111111");
                await w.WriteLineAsync("S5A5A0009|display pan 0x40000001 center=7.020000 daxiq_channel=2 client_handle=0x11111111");
                await w.WriteLineAsync("S5A5A0009|slice 0 in_use=1 RF_frequency=14.025000 mode=CW index_letter=A client_handle=0x11111111 tx=1 pan=0x40000000 dax=1");
                await w.WriteLineAsync("S5A5A0009|slice 1 in_use=1 RF_frequency=7.015000 mode=CW index_letter=B client_handle=0x11111111 tx=0 pan=0x40000001 dax=2");
                string? line;
                while ((line = await rd.ReadLineAsync()) != null)
                {
                    int bar = line.IndexOf('|');
                    string seq = line[1..bar], cmd = line[(bar + 1)..];
                    lock (cmds) cmds.Add(cmd);
                    string body = cmd.StartsWith("stream create type=dax_rx") ? "04000008" : cmd.StartsWith("stream create type=dax_iq") ? "20000001" : "";
                    await w.WriteLineAsync($"R{seq}|0|{body}");
                }
            });
            using var flex = new FlexClient("127.0.0.1", port, 0, 2) { IqWanted = 48000 };
            flex.Start();
            for (int i = 0; i < 100 && !flex.Ready; i++) await Task.Delay(50);
            for (int i = 0; i < 60 && !Has(cmds, "stream set 0x20000001 daxiq_rate=48000"); i++) await Task.Delay(50);
            Assert.Equal(1, flex.SliceIndex);
            Assert.True(Has(cmds, "stream create type=dax_rx dax_channel=2"));
            Assert.True(Has(cmds, "stream create type=dax_iq daxiq_channel=2"));
            lock (cmds) Assert.DoesNotContain(cmds, x => x.StartsWith("display pan set"));
            listener.Stop();
        }

        [Fact]
        public void Discovery_indirizzi_postazioni()
        {
            var m = FlexClient.ParseGuiClientIps("model=FLEX-6600 ip=192.168.1.50 gui_client_programs=SmartSDR-Win,SmartSDR-Win gui_client_handles=0x11111111,0x22222222 gui_client_ips=192.168.1.10,192.168.1.11", "192.168.1.50");
            Assert.Equal(IPAddress.Parse("192.168.1.11"), m[0x22222222]);
            Assert.Empty(FlexClient.ParseGuiClientIps("ip=192.168.1.99 gui_client_handles=0x1 gui_client_ips=1.2.3.4", "192.168.1.50"));
        }

        private static bool Has(List<string> cmds, string c) { lock (cmds) return cmds.Contains(c); }
    }
}
