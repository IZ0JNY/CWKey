// CWKey SpotFusion — finestra
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace CWKey.Aggregator
{
    public sealed class MainWindow : Window
    {
        private readonly Settings _st = Settings.Load();
        private Session? _session;
        private readonly StackPanel _srcPanel = new() { Spacing = 4 };
        private readonly List<(TextBox name, TextBox host, TextBox port, TextBox login, Ellipse led, TextBlock status, Button run)> _rows = new();
        private readonly TextBox _outHost = Box(130), _outPort = Box(60), _tol = Box(45), _win = Box(45), _login = Box(80), _hold = Box(45), _silence = Box(45);
        private readonly Border _alarm = new() { Background = new SolidColorBrush(Color.Parse("#c0392b")), Padding = new Thickness(10, 6), IsVisible = false, CornerRadius = new CornerRadius(3) };
        private readonly TextBlock _alarmText = new() { Foreground = Brushes.White, FontWeight = FontWeight.Bold, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
        private readonly Button _alarmOk = new() { Content = "Ho visto" };
        private readonly HashSet<int> _alarmed = new();
        private bool _alarmMuted;
        private DateTime _lastBeep = DateTime.MinValue;
        private readonly TextBox _black = new() { AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Height = 60, Width = 560,
            Watermark = "un nominativo per riga o separati da spazi, es. EI9P TI9P" };
        private readonly Ellipse _outLed = Led();
        private readonly TextBlock _outStatus = new() { VerticalAlignment = VerticalAlignment.Center };
        private readonly WrapPanel _stats = new();
        private readonly StackPanel _list = new();
        private readonly CheckBox _sendSingle = new() { Content = "Manda al log gli spot di una sola sorgente (marcati col suo nome, es. 40RUN)" };
        private readonly CheckBox _sendConf = new() { Content = "Manda al log gli spot confermati (++, +++…)" };
        private readonly Button _start = new() { Content = "Avvia" }, _stop = new() { Content = "Ferma", IsEnabled = false };
        private readonly Button _add = new() { Content = "+ Aggiungi sorgente" };
        private readonly CheckBox _debug = new() { Content = "Registro dettagliato (ogni spot ricevuto, ogni decisione, collegamenti ed errori): da mandarci dopo la prova" };
        private readonly CheckBox _frag = new() { Content = "Scarta i frammenti: un nominativo che è un pezzo di un altro sulla stessa frequenza (es. G9O quando c'è G9OBI)" };
        private readonly Button _folder = new() { Content = "Apri la cartella dei registri" };
        private readonly TextBlock _foot = new() { Foreground = Brushes.DimGray, TextWrapping = TextWrapping.Wrap };

        private static readonly IBrush Blue = new SolidColorBrush(Color.Parse("#0b5ed7"));
        private static readonly IBrush Green = new SolidColorBrush(Color.Parse("#198754"));
        private static readonly IBrush[] SrcColors =
        {
            new SolidColorBrush(Color.Parse("#0b5ed7")), new SolidColorBrush(Color.Parse("#b8860b")),
            new SolidColorBrush(Color.Parse("#8e44ad")), new SolidColorBrush(Color.Parse("#c0392b")),
            new SolidColorBrush(Color.Parse("#16a085")), new SolidColorBrush(Color.Parse("#7f8c8d")),
        };

        private static TextBox Box(double w) => new() { Width = w, MinHeight = 26, Padding = new Thickness(4, 2), VerticalContentAlignment = VerticalAlignment.Center };
        private static Ellipse Led() => new() { Width = 11, Height = 11, Fill = Brushes.Gray, VerticalAlignment = VerticalAlignment.Center };
        private static TextBlock Lbl(string t, double w = 0) { var b = new TextBlock { Text = t, VerticalAlignment = VerticalAlignment.Center }; if (w > 0) b.Width = w; return b; }
        private static StackPanel Row(params Control[] c) { var p = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 }; foreach (var x in c) p.Children.Add(x); return p; }

        public MainWindow()
        {
            Title = "CWKey SpotFusion " + Session.Version + " · special version for IT9EQO · developed by IZ0JNY";
            Width = 980; Height = 860; MinWidth = 760;
            Background = new SolidColorBrush(Color.Parse("#f3f3f3"));
            FontSize = 13;

            foreach (var s in _st.Sources) AddRow(s);
            _outHost.Text = _st.OutHost; _outPort.Text = _st.OutPort.ToString();
            _tol.Text = _st.ToleranceKhz.ToString("0.0#", CultureInfo.InvariantCulture);
            _win.Text = _st.WindowMin.ToString("0", CultureInfo.InvariantCulture);
            _login.Text = _st.Login;
            _hold.Text = _st.HoldSeconds.ToString("0", CultureInfo.InvariantCulture);
            _silence.Text = _st.SilenceAlarmMin.ToString("0", CultureInfo.InvariantCulture);
            _alarmOk.Click += (_, _) => { _alarmMuted = true; };
            var ag = new DockPanel();
            DockPanel.SetDock(_alarmOk, Dock.Right); ag.Children.Add(_alarmOk); ag.Children.Add(_alarmText);
            _alarm.Child = ag;
            _black.Text = string.Join(" ", _st.Blacklist);
            _debug.IsChecked = _st.DebugLog;
            _frag.IsChecked = _st.FragmentFilter;
            _folder.Click += (_, _) => OpenFolder();
            _sendSingle.IsChecked = _st.SendSingle; _sendConf.IsChecked = _st.SendConfirmed;

            _add.Click += (_, _) => AddRow(new SourceDef { Name = "", Host = "", Port = 7300 });
            _start.Click += (_, _) => Start();
            _stop.Click += (_, _) => Stop();

            var root = new StackPanel { Margin = new Thickness(14), Spacing = 8 };
            root.Children.Add(new TextBlock { Text = "CWKey SpotFusion " + Session.Version + " · special version for IT9EQO · developed by IZ0JNY", FontWeight = FontWeight.Bold,
                Foreground = new SolidColorBrush(Color.Parse("#c0392b")), FontSize = 14 });
            root.Children.Add(_alarm);
            root.Children.Add(Lbl("Sorgenti di spot (Telnet): skimmer locali o remoti. Indirizzo = IP o nome del PC, porta = quella del suo server Telnet."));
            root.Children.Add(_srcPanel);
            root.Children.Add(_add);
            root.Children.Add(Row(Lbl("Uscita per il log", 150), _outHost, _outPort, _outLed, _outStatus));
            root.Children.Add(Row(Lbl("Stesso spot se", 150), Lbl("frequenza entro"), _tol, Lbl("kHz e tempo entro"), _win, Lbl("min"),
                Lbl("   Login generale"), _login));
            root.Children.Add(Row(Lbl("Attesa conferma", 150), _hold,
                Lbl("secondi: uno spot di una sola sorgente aspetta; se arriva la conferma va al log solo ++ / +++")));
            root.Children.Add(Row(Lbl("Allarme", 150), Lbl("se una sorgente avviata resta senza spot per"), _silence,
                Lbl("minuti (0 = solo quando si scollega)")));
            root.Children.Add(Row(Lbl("Black list", 150), _black, Lbl("questi nominativi\nnon vanno mai al log")));
            root.Children.Add(Row(_frag));
            root.Children.Add(Row(_debug));
            root.Children.Add(Row(_start, _stop, _folder));
            root.Children.Add(_stats);
            root.Children.Add(Row(_sendSingle, _sendConf));
            root.Children.Add(Lbl("Ultimi spot mandati al log (il più recente in alto):"));

            var list = new Border { Background = Brushes.White, BorderBrush = Brushes.Silver, BorderThickness = new Thickness(1),
                Child = new ScrollViewer { Content = _list, Height = 200 } };
            root.Children.Add(list);
            root.Children.Add(_foot);
            Content = new ScrollViewer { Content = root };

            _foot.Text = "Nel log (DXLog, N1MM+…) aggiungi un cluster Telnet con questo indirizzo e porta; si possono collegare più programmi di log insieme. "
                + "nome della sorgente (es. 40RUN) = visto solo da quella sorgente; ++ / +++ / ++++ = confermato da 2 / 3 / 4 sorgenti.";
            RefreshStats();
            DispatcherTimer.Run(() => { Tick(); return true; }, TimeSpan.FromSeconds(1));
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "--start") >= 0) Dispatcher.UIThread.Post(Start);
            Closing += (_, _) => { SaveSettings(); _session?.Dispose(); };
        }

        private const string ThisPc = "Questo PC";

        // "Questo PC" e localhost = 127.0.0.1; il resto passa così com'è
        private static string RealHost(string? t)
        {
            t = (t ?? "").Trim();
            return t.Equals(ThisPc, StringComparison.OrdinalIgnoreCase) || t.Equals("localhost", StringComparison.OrdinalIgnoreCase) ? "127.0.0.1" : t;
        }

        // vuoto = riga non usata (va bene); solo cifre e punti = 4 numeri 0-255; altrimenti nome di un PC
        private static bool HostOk(string? t)
        {
            string h = RealHost(t);
            if (h == "") return true;
            bool digits = true;
            foreach (char c in h) if (!char.IsDigit(c) && c != '.') { digits = false; break; }
            if (digits)
            {
                var parts = h.Split('.');
                if (parts.Length != 4) return false;
                foreach (var x in parts) if (x.Length == 0 || x.Length > 3 || int.Parse(x) > 255) return false;
                return true;
            }
            foreach (char c in h) if (!(char.IsLetterOrDigit(c) && c < 128) && c != '.' && c != '-') return false;
            return true;
        }

        private const string BadHost = "⚠ indirizzo non valido: scegli \"Questo PC\" o scrivi 4 numeri, es. 192.168.10.206";

        private void CheckHost(TextBox host, TextBlock status)
        {
            bool ok = HostOk(host.Text);
            if (ok) { host.ClearValue(TextBox.BorderBrushProperty); host.ClearValue(TextBox.BorderThicknessProperty); }
            else { host.BorderBrush = Brushes.Red; host.BorderThickness = new Thickness(2); }
            if (_session != null) return;
            if (!ok) { status.Text = BadHost; status.Foreground = Brushes.Red; status.TextWrapping = TextWrapping.Wrap; status.Width = 330; }
            else if (status.Text == BadHost) { status.Text = "Fermo"; status.ClearValue(TextBlock.ForegroundProperty); status.TextWrapping = TextWrapping.NoWrap; status.Width = 230; }
        }

        private Control HostPicker(TextBox host)
        {
            var btn = new Button { Content = "▾", Padding = new Thickness(6, 1), MinHeight = 26, VerticalAlignment = VerticalAlignment.Center };
            ToolTip.SetTip(btn, "Scegli dove si trova la sorgente");
            var menu = new MenuFlyout { Placement = PlacementMode.BottomEdgeAlignedLeft };
            btn.Click += (_, _) =>
            {
                var items = new List<object>();
                var mi = new MenuItem { Header = ThisPc + " (127.0.0.1)" };
                mi.Click += (_, _) => host.Text = ThisPc;
                items.Add(mi);
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "127.0.0.1" };
                bool head = false;
                foreach (var r in _rows)
                {
                    string h = RealHost(r.host.Text);
                    if (h == "" || !HostOk(h) || !seen.Add(h)) continue;
                    if (!head) { items.Add(new Separator()); items.Add(new MenuItem { Header = "indirizzi già usati", IsEnabled = false }); head = true; }
                    string nm = (r.name.Text ?? "").Trim();
                    var u = new MenuItem { Header = (nm != "" ? nm + " · " : "") + h };
                    u.Click += (_, _) => host.Text = h;
                    items.Add(u);
                }
                items.Add(new Separator());
                var other = new MenuItem { Header = "Un altro PC… (scrivi l'indirizzo IP)" };
                other.Click += (_, _) => { host.Text = ""; host.Watermark = "es. 192.168.10.206"; host.Focus(); };
                items.Add(other);
                menu.Items.Clear();
                foreach (var it in items) menu.Items.Add(it);
                menu.ShowAt(host);
            };
            return new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2, Children = { host, btn } };
        }

        private void AddRow(SourceDef s)
        {
            var name = Box(110); var host = Box(150); var port = Box(60); var login = Box(80); var led = Led();
            name.Watermark = "nome"; host.Watermark = "indirizzo"; login.Watermark = "login";
            var status = new TextBlock { VerticalAlignment = VerticalAlignment.Center, Width = 230, TextTrimming = TextTrimming.CharacterEllipsis };
            string h0 = (s.Host ?? "").Trim();
            name.Text = s.Name; host.Text = RealHost(h0) == "127.0.0.1" ? ThisPc : h0; port.Text = s.Port.ToString(); login.Text = s.Login;
            host.TextChanged += (_, _) => CheckHost(host, status);
            var num = Lbl("", 28); num.FontWeight = FontWeight.Bold;
            var del = new Button { Content = "✕", Padding = new Thickness(6, 1) };
            var run = new Button { Content = "Ferma", Padding = new Thickness(6, 1), IsVisible = false, MinWidth = 60 };
            ToolTip.SetTip(run, "Avvia o ferma solo questa sorgente");
            var row = Row(num, name, HostPicker(host), port, login, led, status, run, del);
            var tuple = (name, host, port, login, led, status, run);
            run.Click += (_, _) => ToggleSource(_rows.IndexOf(tuple));
            del.Click += (_, _) => { if (_session != null) return; _rows.Remove(tuple); _srcPanel.Children.Remove(row); Renumber(); };
            _rows.Add(tuple); _srcPanel.Children.Add(row);
            Renumber();
            CheckHost(host, status);
        }

        private void Renumber()
        {
            int i = 0;
            foreach (var c in _srcPanel.Children)
                if (c is StackPanel p && p.Children[0] is TextBlock t) { t.Text = "#" + (i + 1); t.Foreground = SrcColors[i % SrcColors.Length]; i++; }
        }

        private void SaveSettings()
        {
            _st.Sources.Clear();
            foreach (var r in _rows)
                _st.Sources.Add(new SourceDef { Name = r.name.Text ?? "", Host = RealHost(r.host.Text), Port = int.TryParse(r.port.Text, out int p) ? p : 0, Login = (r.login.Text ?? "").Trim() });
            _st.OutHost = (_outHost.Text ?? "127.0.0.1").Trim();
            _st.OutPort = int.TryParse(_outPort.Text, out int op) ? op : 7400;
            _st.ToleranceKhz = double.TryParse((_tol.Text ?? "").Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double t) ? t : 0.5;
            _st.WindowMin = double.TryParse((_win.Text ?? "").Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double w) ? w : 10;
            _st.Login = string.IsNullOrWhiteSpace(_login.Text) ? "AGG" : _login.Text.Trim().ToUpperInvariant();
            _st.SilenceAlarmMin = double.TryParse((_silence.Text ?? "").Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double sm) ? sm : 10;
            _st.HoldSeconds = double.TryParse((_hold.Text ?? "").Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double h) ? h : 15;
            _st.Blacklist = new List<string>((_black.Text ?? "").Split(new[] { ' ', '\n', '\r', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries));
            _st.DebugLog = _debug.IsChecked == true;
            _st.FragmentFilter = _frag.IsChecked == true;
            _st.SendSingle = _sendSingle.IsChecked == true; _st.SendConfirmed = _sendConf.IsChecked == true;
            _st.Save();
        }

        private void Start()
        {
            int bad = _rows.FindIndex(r => !HostOk(r.host.Text));
            if (bad >= 0)
            {
                _outStatus.Text = $"Non parte: indirizzo non valido nella sorgente #{bad + 1}, correggilo"; _outLed.Fill = Brushes.Red;
                CheckHost(_rows[bad].host, _rows[bad].status);
                return;
            }
            SaveSettings();
            try
            {
                var s = new Session(_st);
                s.Spot += o => Dispatcher.UIThread.Post(() => AddSpot(o));
                s.Start();
                _session = s;
                _start.IsEnabled = false; _stop.IsEnabled = true; _add.IsEnabled = false;
                _alarmed.Clear(); _alarmMuted = false;
                for (int i = 0; i < _rows.Count; i++) { _rows[i].run.IsVisible = UsedIndex(i) >= 0; _rows[i].run.Content = "Ferma"; }
                _list.Children.Clear();
                _foot.Text = "File della serata: " + s.CsvPath + (s.DebugPath != "" ? "\nRegistro dettagliato: " + s.DebugPath : "");
                _debug.IsEnabled = false; _frag.IsEnabled = false;
            }
            catch (Exception ex) { _outStatus.Text = "Non parte: " + ex.Message; _outLed.Fill = Brushes.Red; }
        }

        private void Stop()
        {
            _session?.Dispose(); _session = null;
            foreach (var r in _rows) r.run.IsVisible = false;
            _alarm.IsVisible = false; _alarmed.Clear();
            _start.IsEnabled = true; _stop.IsEnabled = false; _add.IsEnabled = true; _debug.IsEnabled = true; _frag.IsEnabled = true;
        }

        private static void OpenFolder()
        {
            try
            {
                System.IO.Directory.CreateDirectory(Settings.Folder);
                var psi = OperatingSystem.IsWindows() ? new System.Diagnostics.ProcessStartInfo("explorer.exe", "\"" + Settings.Folder + "\"")
                    : new System.Diagnostics.ProcessStartInfo(OperatingSystem.IsMacOS() ? "open" : "xdg-open", Settings.Folder);
                psi.UseShellExecute = false;
                System.Diagnostics.Process.Start(psi);
            }
            catch { }
        }

        private void AddSpot(OutSpot o)
        {
            var t = new TextBlock { FontFamily = new FontFamily("Consolas,Menlo,DejaVu Sans Mono,monospace"), Margin = new Thickness(6, 1) };
            string name = _session != null && o.Source < _session.Names.Count ? _session.Names[o.Source] : "";
            t.Inlines!.Add(new Avalonia.Controls.Documents.Run($"{o.Utc:HHmm}Z  {o.Khz.ToString("0.00", CultureInfo.InvariantCulture),9}  {o.Call,-12} "));
            t.Inlines.Add(new Avalonia.Controls.Documents.Run($"{o.Mark,-5}")
            { FontWeight = FontWeight.Bold, Foreground = o.Sources >= 2 ? Green : SrcColors[o.Source % SrcColors.Length] });
            t.Inlines.Add(new Avalonia.Controls.Documents.Run($" {o.Comment}" + (o.Sources >= 2 ? "" : $"   ({name})")));
            _list.Children.Insert(0, t);
            while (_list.Children.Count > 300) _list.Children.RemoveAt(_list.Children.Count - 1);
        }

        private void ToggleSource(int row)
        {
            var s = _session; if (s == null || row < 0) return;
            int idx = UsedIndex(row); if (idx < 0) return;
            if (s.Clients[idx].Running) { s.StopSource(idx); _rows[row].run.Content = "Avvia"; _alarmed.Remove(idx); }
            else { s.StartSource(idx); _rows[row].run.Content = "Ferma"; }
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool MessageBeep(uint type);

        private void CheckAlarms(Session s)
        {
            var now = DateTime.UtcNow;
            var msgs = new List<string>();
            for (int i = 0; i < s.Clients.Count; i++)
            {
                var c = s.Clients[i];
                string? why = null;
                if (!c.Running) { _alarmed.Remove(i); continue; }
                if (!c.Connected && now - s.LastSpot[i] > TimeSpan.FromSeconds(15)) why = "non è collegata";
                else if (c.Connected && _st.SilenceAlarmMin > 0 && now - s.LastSpot[i] > TimeSpan.FromMinutes(_st.SilenceAlarmMin))
                    why = $"nessuno spot da {(now - s.LastSpot[i]).TotalMinutes:0} min";
                if (why == null) { if (_alarmed.Remove(i)) s.Dbg($"ALLARME FINITO #{i + 1} {s.Names[i]}"); continue; }
                msgs.Add($"#{i + 1} {s.Names[i]}: {why}");
                if (_alarmed.Add(i)) { s.Dbg($"ALLARME #{i + 1} {s.Names[i]}: {why}"); _alarmMuted = false; }
            }
            _alarm.IsVisible = msgs.Count > 0;
            _alarmText.Text = "⚠ Sorgente ferma: " + string.Join(" · ", msgs);
            if (msgs.Count > 0 && !_alarmMuted && now - _lastBeep > TimeSpan.FromSeconds(20))
            {
                _lastBeep = now;
                if (OperatingSystem.IsWindows()) { try { MessageBeep(0x30); } catch { } }
            }
        }

        private void Tick()
        {
            var s = _session;
            if (s != null) CheckAlarms(s);
            for (int i = 0; i < _rows.Count; i++)
            {
                var r = _rows[i];
                if (s == null) { r.led.Fill = Brushes.Gray; if (r.status.Text != BadHost) r.status.Text = "Fermo"; continue; }
                // le righe vuote o spente non sono tra le sorgenti: si cerca per posizione tra quelle usate
                int idx = UsedIndex(i);
                if (idx < 0) { r.led.Fill = Brushes.Gray; r.status.Text = "Non usata (manca indirizzo o porta)"; continue; }
                var c = s.Clients[idx];
                r.led.Fill = !c.Running ? Brushes.Gray : _alarmed.Contains(idx) ? Brushes.Red : c.Connected ? Brushes.LimeGreen : Brushes.Red;
                r.status.Text = c.Status + (c.Connected ? $" · {s.Agg.SpotsIn[idx]} spot" : "");
            }
            if (s == null) { _outLed.Fill = Brushes.Gray; if (_outStatus.Text?.StartsWith("Non parte") != true) _outStatus.Text = "Fermo"; }
            else
            {
                int n = s.Out.ClientCount;
                _outLed.Fill = n > 0 ? Brushes.LimeGreen : Brushes.Orange;
                _outStatus.Text = n == 0 ? "In attesa del programma di log" : n == 1 ? "1 programma collegato" : $"{n} programmi collegati";
            }
            RefreshStats();
        }

        private int UsedIndex(int row)
        {
            int k = 0;
            for (int i = 0; i < _st.Sources.Count && i < _rows.Count; i++)
            {
                var d = _st.Sources[i];
                bool used = d.Enabled && !string.IsNullOrWhiteSpace(d.Host) && d.Port > 0;
                if (i == row) return used ? k : -1;
                if (used) k++;
            }
            return -1;
        }

        private void RefreshStats()
        {
            _stats.Children.Clear();
            var s = _session;
            int n = s?.Clients.Count ?? _rows.Count;
            for (int i = 0; i < n; i++)
            {
                string name = s != null ? s.Names[i] : (_rows[i].name.Text ?? "");
                _stats.Children.Add(Tile($"#{i + 1} {name}", s == null ? "–" : s.Agg.SpotsIn[i].ToString(),
                    s == null ? "spot" : $"spot · {s.Agg.Only[i]} solo suoi", SrcColors[i % SrcColors.Length]));
            }
            if (s != null && s.Agg.Fragments > 0)
                _stats.Children.Add(Tile("Frammenti", s.Agg.Fragments.ToString(), "scartati", Brushes.Gray));
            if (s != null && s.Agg.Blacklisted > 0)
                _stats.Children.Add(Tile("Black list", s.Agg.Blacklisted.ToString(), "spot scartati", Brushes.Gray));
            for (int k = 2; k <= Math.Max(2, n); k++)
                _stats.Children.Add(Tile($"{new string('+', k)} confermati da {k}", s == null || k >= s.Agg.Confirmed.Length ? "–" : s.Agg.Confirmed[k].ToString(), "nominativi", Green));
        }

        private static Control Tile(string head, string big, string sub, IBrush color)
        {
            var p = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
            p.Children.Add(new TextBlock { Text = head, Foreground = color, FontWeight = FontWeight.SemiBold, HorizontalAlignment = HorizontalAlignment.Center });
            p.Children.Add(new TextBlock { Text = big, FontSize = 24, FontWeight = FontWeight.Bold, Foreground = color, HorizontalAlignment = HorizontalAlignment.Center });
            p.Children.Add(new TextBlock { Text = sub, Foreground = Brushes.DimGray, HorizontalAlignment = HorizontalAlignment.Center });
            return new Border { Background = Brushes.White, BorderBrush = Brushes.Silver, BorderThickness = new Thickness(1), Padding = new Thickness(10, 6),
                Margin = new Thickness(0, 0, 8, 8), MinWidth = 140, Child = p };
        }
    }
}
