// CWKey SpotFusion — collegamenti Telnet
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Linq;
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
        private CancellationTokenSource? _cts;
        public bool Running => _cts != null;
        public string Host { get; }
        public int Port { get; }
        public string Login { get; }
        public bool Connected { get; private set; }
        public string Status { get; private set; } = "";
        public event Action<string>? LineReceived;
        public event Action<string>? Event;
        private void Ev(string t) { Status = t; try { Event?.Invoke(t); } catch { } }

        public SourceClient(string host, int port, string login) { Host = host; Port = port; Login = login; }

        public void Start()
        {
            if (_cts != null) return;
            var c = new CancellationTokenSource(); _cts = c;
            _ = Task.Run(() => Loop(c.Token));
        }

        public void Stop()
        {
            var c = _cts; _cts = null;
            if (c == null) return;
            c.Cancel(); Connected = false; Ev("Ferma (fermata a mano)");
        }

        private async Task Loop(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    using var tcp = new TcpClient();
                    Ev($"collegamento a {Host}:{Port}…");
                    using (var t = CancellationTokenSource.CreateLinkedTokenSource(ct))
                    {
                        t.CancelAfter(TimeSpan.FromSeconds(8));
                        await tcp.ConnectAsync(Host, Port, t.Token);
                    }
                    Connected = true; Ev("Collegato");
                    using var s = tcp.GetStream();
                    var buf = new byte[4096];
                    var sb = new StringBuilder();
                    bool logged = false;
                    while (!ct.IsCancellationRequested)
                    {
                        var rt = s.ReadAsync(buf, ct).AsTask();
                        if (!logged && await Task.WhenAny(rt, Task.Delay(3000, ct)) != rt) { await SendLogin(s, ct); logged = true; try { Event?.Invoke("login mandato (nessuna domanda in 3 s)"); } catch { } }
                        int n = await rt;
                        if (n <= 0) break;
                        sb.Append(Encoding.Latin1.GetString(buf, 0, n));
                        string text = sb.ToString();
                        if (!logged && Regex.IsMatch(text, @"(login|call|callsign|nominativo)\s*:?\s*$", RegexOptions.IgnoreCase))
                        { await SendLogin(s, ct); logged = true; try { Event?.Invoke("login mandato"); } catch { } sb.Clear(); continue; }
                        int nl;
                        while ((nl = text.IndexOf('\n')) >= 0)
                        {
                            string line = text[..nl].TrimEnd('\r');
                            text = text[(nl + 1)..];
                            try { LineReceived?.Invoke(line); } catch { }
                        }
                        sb.Clear().Append(text);
                    }
                    Ev("Scollegato: la sorgente ha chiuso");
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex) { Ev("Non raggiungibile (" + ex.Message + ")"); }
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

        public void Dispose() { _cts?.Cancel(); _cts = null; Connected = false; }
    }

    /// <summary>Server Telnet in stile DX cluster per il programma di log (DXLog, N1MM+, Log4OM…).</summary>
    public sealed class OutServer : IDisposable
    {
        private readonly TcpListener _listener;
        private readonly CancellationTokenSource _cts = new();
        private readonly List<NetworkStream> _clients = new();
        public string Spotter { get; }
        public int ClientCount { get { lock (_clients) return _clients.Count; } }
        public event Action<string>? Event;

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
            string who = c.Client.RemoteEndPoint?.ToString() ?? "?";
            try { Event?.Invoke($"programma di log collegato da {who}"); } catch { }
            using (c)
            {
                var s = c.GetStream();
                try
                {
                    await Write(s, "CWKey SpotFusion " + Session.Version + " - special version for IT9EQO - developed by IZ0JNY\r\nPlease enter your call: ");
                    var buf = new byte[256];
                    int n0 = await s.ReadAsync(buf, _cts.Token);
                    try { Event?.Invoke($"login del programma di log ({who}): {Encoding.ASCII.GetString(buf, 0, Math.Max(0, n0)).Trim()}"); } catch { }
                    await Write(s, $"\r\nHello, {Spotter}-# here. #n = one source, ++ +++ ++++ = confirmed by 2 3 4 sources\r\n{Spotter}-#>\r\n");
                    lock (_clients) _clients.Add(s);
                    while (!_cts.IsCancellationRequested && await s.ReadAsync(buf, _cts.Token) > 0) { }
                }
                catch (Exception ex) { try { Event?.Invoke($"programma di log {who}: {ex.Message}"); } catch { } }
                lock (_clients) _clients.Remove(s);
            }
            try { Event?.Invoke($"programma di log scollegato ({who})"); } catch { }
        }

        private static Task Write(NetworkStream s, string t) => s.WriteAsync(Encoding.ASCII.GetBytes(t)).AsTask();

        public void Send(string line)
        {
            byte[] b = Encoding.ASCII.GetBytes(line + "\r\n");
            List<NetworkStream> list;
            lock (_clients) list = new List<NetworkStream>(_clients);
            foreach (var s in list) { try { s.Write(b); } catch (Exception ex) { try { Event?.Invoke("invio al programma di log fallito: " + ex.Message); } catch { } } }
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
        public double HoldSeconds { get; set; } = 15;
        public bool DebugLog { get; set; } = true;
        public bool FragmentFilter { get; set; } = true;
        /// <summary>Allarme se una sorgente avviata resta senza spot per tanti minuti (0 = solo quando si scollega).</summary>
        public double SilenceAlarmMin { get; set; } = 10;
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
        public const string Version = "1.3";
        public readonly Aggregator Agg;
        public readonly List<SourceClient> Clients = new();
        public readonly List<string> Names = new();
        public readonly OutServer Out;
        private readonly Settings _st;
        private readonly StreamWriter? _csv;
        private readonly object _csvLock = new();
        public string CsvPath { get; } = "";
        public string DebugPath { get; } = "";
        private readonly StreamWriter? _dbg;
        private readonly object _dbgLock = new();
        public event Action<OutSpot>? Spot;

        /// <summary>Una riga nel registro dettagliato (se acceso), con ora al millisecondo.</summary>
        public void Dbg(string text)
        {
            if (_dbg == null) return;
            lock (_dbgLock) { try { _dbg.WriteLine($"{DateTime.UtcNow:HH:mm:ss.fff}Z {text}"); } catch { } }
        }

        public Session(Settings st)
        {
            _st = st;
            var used = st.Sources.FindAll(x => x.Enabled && !string.IsNullOrWhiteSpace(x.Host) && x.Port > 0);
            Agg = new Aggregator(used.Count) { ToleranceKhz = st.ToleranceKhz, Window = TimeSpan.FromMinutes(st.WindowMin), Hold = TimeSpan.FromSeconds(st.HoldSeconds) };
            Agg.SetBlacklist(st.Blacklist);
            Agg.FragmentFilter = st.FragmentFilter;
            for (int i = 0; i < used.Count; i++)
            {
                int idx = i;
                var c = new SourceClient(used[i].Host.Trim(), used[i].Port, string.IsNullOrWhiteSpace(used[i].Login) ? st.Login : used[i].Login.Trim());
                c.LineReceived += l => OnLine(idx, l);
                c.Event += t => Dbg($"SORGENTE #{idx + 1} {Names.ElementAtOrDefault(idx)}: {t}");
                Clients.Add(c);
                Names.Add(string.IsNullOrWhiteSpace(used[i].Name) ? $"Sorgente {i + 1}" : used[i].Name.Trim());
            }
            Agg.Names = Names.Select(n => System.Text.RegularExpressions.Regex.Replace(n, @"\s+", "-")).ToArray();
            LastSpot = new DateTime[used.Count];
            Out = new OutServer(st.OutHost, st.OutPort, st.Login);
            Out.Event += t => Dbg("LOG: " + t);
            if (st.DebugLog)
            {
                try
                {
                    Directory.CreateDirectory(Settings.Folder);
                    DebugPath = Path.Combine(Settings.Folder, $"spotfusion-registro-{DateTime.UtcNow:yyyyMMdd-HHmm}Z.txt");
                    _dbg = new StreamWriter(DebugPath, false, new UTF8Encoding(false)) { AutoFlush = true };
                    Agg.Trace = Dbg;
                    Dbg($"AVVIO CWKey SpotFusion {Version} (special version for IT9EQO) · {Environment.OSVersion} · tolleranza {st.ToleranceKhz} kHz, finestra {st.WindowMin} min, attesa {st.HoldSeconds} s, "
                        + $"manda singoli {st.SendSingle}, manda confermati {st.SendConfirmed}, filtro frammenti {st.FragmentFilter}, uscita {st.OutHost}:{st.OutPort}, login {st.Login}, black list [{string.Join(" ", st.Blacklist)}]");
                    for (int i = 0; i < used.Count; i++) Dbg($"SORGENTE #{i + 1} {Names[i]} = {used[i].Host}:{used[i].Port} login {(string.IsNullOrWhiteSpace(used[i].Login) ? st.Login : used[i].Login)}");
                }
                catch { _dbg = null; }
            }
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

        /// <summary>Ora dell'ultimo spot di ogni sorgente (o di quando è stata avviata).</summary>
        public DateTime[] LastSpot = Array.Empty<DateTime>();

        public void StartSource(int i) { if (i < 0 || i >= Clients.Count) return; LastSpot[i] = DateTime.UtcNow; Clients[i].Start(); Dbg($"SORGENTE #{i + 1} {Names[i]}: avviata"); }
        public void StopSource(int i) { if (i < 0 || i >= Clients.Count) return; Clients[i].Stop(); Dbg($"SORGENTE #{i + 1} {Names[i]}: fermata a mano"); }

        public void Start()
        {
            Out.Start(); for (int i = 0; i < Clients.Count; i++) { LastSpot[i] = DateTime.UtcNow; Clients[i].Start(); }
            _flush = new System.Threading.Timer(_ => { foreach (var o in Agg.Flush(DateTime.UtcNow)) Emit(o); }, null, 1000, 1000);
        }

        private void Emit(OutSpot o)
        {
            bool send = (o.Sources >= 2 && _st.SendConfirmed) || (o.Sources < 2 && _st.SendSingle);
            string line = Aggregator.Format(_st.Login, o);
            if (send) Out.Send(line);
            Dbg((send ? $"TX → log ({Out.ClientCount} collegati): " : "NON MANDATO (casella spenta): ") + line);
            lock (_csvLock)
                _csv?.WriteLine(string.Join(";", o.Utc.ToString("yyyy-MM-dd HH:mm:ss"), "→ log",
                    o.Khz.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), o.Call, o.Mark, o.Comment));
            try { Spot?.Invoke(o); } catch { }
        }

        /// <summary>Una riga da una sorgente (pubblica per le prove).</summary>
        public void OnLine(int src, string line)
        {
            Dbg($"RX #{src + 1}: {line}");
            var s = Aggregator.Parse(line);
            if (s == null) return;
            var now = DateTime.UtcNow;
            if (src < LastSpot.Length) LastSpot[src] = now;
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
            sb.Append($"scartati dalla black list: {Agg.Blacklisted}; frammenti scartati: {Agg.Fragments}");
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
            Dbg("FERMATO · " + Summary());
            lock (_dbgLock) _dbg?.Dispose();
        }
    }
}
