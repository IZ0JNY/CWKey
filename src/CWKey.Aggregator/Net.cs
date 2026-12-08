// CWKey SpotFusion — collegamenti Telnet
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace CWKey.Aggregator
{
    /// <summary>Cliente Telnet di una sorgente di spot (CWKey o SDC): login con il nominativo, legge le righe, si ricollega da solo.</summary>
    public sealed class SourceClient : IDisposable
    {
        private readonly CancellationTokenSource _cts = new();
        public string Host { get; }
        public int Port { get; }
        public string Login { get; }
        public bool Connected { get; private set; }
        public string Status { get; private set; } = "";
        public event Action<string>? LineReceived;

        public SourceClient(string host, int port, string login) { Host = host; Port = port; Login = login; }

        public void Start() => _ = Task.Run(() => Loop(_cts.Token));

        private async Task Loop(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    using var tcp = new TcpClient();
                    Status = "collegamento…";
                    using (var t = CancellationTokenSource.CreateLinkedTokenSource(ct))
                    {
                        t.CancelAfter(TimeSpan.FromSeconds(8));
                        await tcp.ConnectAsync(Host, Port, t.Token);
                    }
                    Connected = true; Status = "Collegato";
                    using var s = tcp.GetStream();
                    var buf = new byte[4096];
                    var sb = new StringBuilder();
                    bool logged = false;
                    while (!ct.IsCancellationRequested)
                    {
                        var rt = s.ReadAsync(buf, ct).AsTask();
                        if (!logged && await Task.WhenAny(rt, Task.Delay(3000, ct)) != rt) { await SendLogin(s, ct); logged = true; }
                        int n = await rt;
                        if (n <= 0) break;
                        sb.Append(Encoding.Latin1.GetString(buf, 0, n));
                        string text = sb.ToString();
                        if (!logged && Regex.IsMatch(text, @"(login|call|callsign|nominativo)\s*:?\s*$", RegexOptions.IgnoreCase))
                        { await SendLogin(s, ct); logged = true; sb.Clear(); continue; }
                        int nl;
                        while ((nl = text.IndexOf('\n')) >= 0)
                        {
                            string line = text[..nl].TrimEnd('\r');
                            text = text[(nl + 1)..];
                            try { LineReceived?.Invoke(line); } catch { }
                        }
                        sb.Clear().Append(text);
                    }
                    Status = "Scollegato: la sorgente ha chiuso";
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex) { Status = "Non raggiungibile (" + ex.Message + ")"; }
                Connected = false;
                try { await Task.Delay(5000, ct); } catch { break; }
            }
            Connected = false;
        }

        private async Task SendLogin(NetworkStream s, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(Login)) return;
            await s.WriteAsync(Encoding.ASCII.GetBytes(Login.Trim().ToUpperInvariant() + "\r\n"), ct);
        }

        public void Dispose() { _cts.Cancel(); Connected = false; }
    }

    /// <summary>Server Telnet in stile DX cluster per il programma di log (DXLog, N1MM+, Log4OM…).</summary>
    public sealed class OutServer : IDisposable
    {
        private readonly TcpListener _listener;
        private readonly CancellationTokenSource _cts = new();
        private readonly List<NetworkStream> _clients = new();
        public string Spotter { get; }
        public int ClientCount { get { lock (_clients) return _clients.Count; } }

        public OutServer(string bind, int port, string spotter)
        {
            var ip = string.IsNullOrWhiteSpace(bind) ? IPAddress.Loopback : IPAddress.Parse(bind.Trim());
            _listener = new TcpListener(ip, port);
            Spotter = spotter;
        }

        public void Start() { _listener.Start(); _ = Task.Run(Accept); }

        private async Task Accept()
        {
            while (!_cts.IsCancellationRequested)
            {
                TcpClient c;
                try { c = await _listener.AcceptTcpClientAsync(_cts.Token); } catch { break; }
                _ = Task.Run(() => Serve(c));
            }
        }

        private async Task Serve(TcpClient c)
        {
            using (c)
            {
                var s = c.GetStream();
                try
                {
                    await Write(s, "CWKey SpotFusion - special version for IT9EQO - developed by IZ0JNY\r\nPlease enter your call: ");
                    var buf = new byte[256];
                    await s.ReadAsync(buf, _cts.Token);
                    await Write(s, $"\r\nHello, {Spotter}-# here. #n = one source, ++ +++ ++++ = confirmed by 2 3 4 sources\r\n{Spotter}-#>\r\n");
                    lock (_clients) _clients.Add(s);
                    while (!_cts.IsCancellationRequested && await s.ReadAsync(buf, _cts.Token) > 0) { }
                }
                catch { }
                lock (_clients) _clients.Remove(s);
            }
        }

        private static Task Write(NetworkStream s, string t) => s.WriteAsync(Encoding.ASCII.GetBytes(t)).AsTask();

        public void Send(string line)
        {
            byte[] b = Encoding.ASCII.GetBytes(line + "\r\n");
            List<NetworkStream> list;
            lock (_clients) list = new List<NetworkStream>(_clients);
            foreach (var s in list) { try { s.Write(b); } catch { } }
        }

        public void Dispose()
        {
            _cts.Cancel();
            try { _listener.Stop(); } catch { }
            lock (_clients) foreach (var s in _clients) try { s.Dispose(); } catch { }
        }
    }

    /// <summary>Una sorgente di spot (skimmer locale o remoto).</summary>
    public sealed class SourceDef
    {
        public string Name { get; set; } = "";
        public string Host { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 7300;
        /// <summary>Nominativo per il login su questa sorgente (vuoto = quello generale).</summary>
        public string Login { get; set; } = "";
        public bool Enabled { get; set; } = true;
    }

    /// <summary>Impostazioni salvate tra un avvio e l'altro.</summary>
    public sealed class Settings
    {
        public List<SourceDef> Sources { get; set; } = new()
        {
            new SourceDef { Name = "CWKey", Host = "127.0.0.1", Port = 7300 },
            new SourceDef { Name = "SDC", Host = "127.0.0.1", Port = 7373 },
        };
        public string OutHost { get; set; } = "127.0.0.1";
        public int OutPort { get; set; } = 7400;
        public string Login { get; set; } = "AGG";
        public double ToleranceKhz { get; set; } = 0.5;
        public double WindowMin { get; set; } = 10;
        public bool SendSingle { get; set; } = true;
        public bool SendConfirmed { get; set; } = true;
        public double HoldSeconds { get; set; } = 60;
        public List<string> Blacklist { get; set; } = new();

        public static string Folder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CWKey-SpotFusion");
        private static string FilePath => Path.Combine(Folder, "impostazioni.json");

        public static Settings Load()
        {
            try
            {
                var st = System.Text.Json.JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new Settings();
                if (st.Sources.Count == 0) st.Sources = new Settings().Sources;
                return st;
            }
            catch { return new Settings(); }
        }

        public void Save()
        {
            try { Directory.CreateDirectory(Folder); File.WriteAllText(FilePath, System.Text.Json.JsonSerializer.Serialize(this, new System.Text.Json.JsonSerializerOptions { WriteIndented = true })); }
            catch { }
        }
    }

    /// <summary>Una serata: le sorgenti, l'aggregatore, l'uscita per il log e il file CSV.</summary>
    public sealed class Session : IDisposable
    {
        public readonly Aggregator Agg;
        public readonly List<SourceClient> Clients = new();
        public readonly List<string> Names = new();
        public readonly OutServer Out;
        private readonly Settings _st;
        private readonly StreamWriter? _csv;
        private readonly object _csvLock = new();
        public string CsvPath { get; } = "";
        public event Action<OutSpot>? Spot;

        public Session(Settings st)
        {
            _st = st;
            var used = st.Sources.FindAll(x => x.Enabled && !string.IsNullOrWhiteSpace(x.Host) && x.Port > 0);
            Agg = new Aggregator(used.Count) { ToleranceKhz = st.ToleranceKhz, Window = TimeSpan.FromMinutes(st.WindowMin), Hold = TimeSpan.FromSeconds(st.HoldSeconds) };
            Agg.SetBlacklist(st.Blacklist);
            for (int i = 0; i < used.Count; i++)
            {
                int idx = i;
                var c = new SourceClient(used[i].Host.Trim(), used[i].Port, string.IsNullOrWhiteSpace(used[i].Login) ? st.Login : used[i].Login.Trim());
                c.LineReceived += l => OnLine(idx, l);
                Clients.Add(c);
                Names.Add(string.IsNullOrWhiteSpace(used[i].Name) ? $"Sorgente {i + 1}" : used[i].Name.Trim());
            }
            Out = new OutServer(st.OutHost, st.OutPort, st.Login);
            try
            {
                Directory.CreateDirectory(Settings.Folder);
                CsvPath = Path.Combine(Settings.Folder, $"spotfusion-{DateTime.UtcNow:yyyyMMdd-HHmm}Z.csv");
                _csv = new StreamWriter(CsvPath, false, new UTF8Encoding(false)) { AutoFlush = true };
                _csv.WriteLine("utc;sorgente;khz;nominativo;marchio;commento");
            }
            catch { _csv = null; }
        }

        private System.Threading.Timer? _flush;

        public void Start()
        {
            Out.Start(); foreach (var c in Clients) c.Start();
            _flush = new System.Threading.Timer(_ => { foreach (var o in Agg.Flush(DateTime.UtcNow)) Emit(o); }, null, 1000, 1000);
        }

        private void Emit(OutSpot o)
        {
            if ((o.Sources >= 2 && _st.SendConfirmed) || (o.Sources < 2 && _st.SendSingle)) Out.Send(Aggregator.Format(_st.Login, o));
            lock (_csvLock)
                _csv?.WriteLine(string.Join(";", o.Utc.ToString("yyyy-MM-dd HH:mm:ss"), "→ log",
                    o.Khz.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), o.Call, o.Mark, o.Comment));
            try { Spot?.Invoke(o); } catch { }
        }

        /// <summary>Una riga da una sorgente (pubblica per le prove).</summary>
        public void OnLine(int src, string line)
        {
            var s = Aggregator.Parse(line);
            if (s == null) return;
            var now = DateTime.UtcNow;
            var o = Agg.Add(src, s, now);
            lock (_csvLock)
                _csv?.WriteLine(string.Join(";", now.ToString("yyyy-MM-dd HH:mm:ss"), $"#{src + 1} {Names[src]}",
                    s.Khz.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), s.Call, "", s.Comment));
            if (o != null) Emit(o);
        }

        public string Summary()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < Names.Count; i++) sb.Append($"#{i + 1} {Names[i]}: {Agg.SpotsIn[i]} spot, {Agg.Only[i]} solo suoi; ");
            for (int k = 2; k < Agg.Confirmed.Length; k++) sb.Append($"{new string('+', k)}: {Agg.Confirmed[k]}; ");
            sb.Append($"scartati dalla black list: {Agg.Blacklisted}");
            return sb.ToString();
        }

        public void Dispose()
        {
            _flush?.Dispose();
            foreach (var c in Clients) c.Dispose();
            Out.Dispose();
            lock (_csvLock)
            {
                if (_csv != null) { _csv.WriteLine("# riepilogo;" + Summary()); _csv.Dispose(); }
            }
        }
    }
}
