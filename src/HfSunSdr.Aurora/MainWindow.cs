// CWK Aurora: decodificatore per il CW a spettro allargato
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using HfSunSdr.App;
using HfSunSdr.Dsp;

namespace HfSunSdr.Aurora
{
    /// <summary>L'unica finestra: collegamento, cascata con la banda B, testo unico e una riga per trasmettere.</summary>
    public sealed class MainWindow : Window
    {
        /// <summary>Nome scelto da Ivan (24/12/2026).</summary>
        public const string ProgramName = "CWK Aurora";
        private static readonly int[] Widths = { 0, 200, 300, 500, 700, 1000, 1500, 2000 };
        private static readonly FontFamily Mono = new("Consolas, Menlo, DejaVu Sans Mono, monospace");
        private static readonly IBrush Band = new SolidColorBrush(Color.FromRgb(120, 255, 190)), Grey = new SolidColorBrush(Color.FromRgb(125, 135, 150)),
            Soft = new SolidColorBrush(Color.FromRgb(170, 180, 190)), Blue = new SolidColorBrush(Color.FromRgb(0, 120, 215)), Amber = new SolidColorBrush(Color.FromRgb(255, 200, 40)),
            Green = new SolidColorBrush(Color.FromRgb(50, 205, 90)), Dark = new SolidColorBrush(Color.FromRgb(52, 52, 54)), Red = new SolidColorBrush(Color.FromRgb(150, 40, 40));

        private readonly AuroraSettings _s;
        public AuroraEngine Engine { get; }
        private readonly HWaterfall _wf = new() { MinHeight = 90, White = 40, Seconds = 10 };
        private readonly TextBlock _freq, _speed, _bandInfo, _status, _echo;
        private readonly SelectableTextBlock _rx;
        private readonly ScrollViewer _scroll;
        private readonly Button _connect;
        private readonly TextBox _tx;
        private readonly NumericUpDown _wpm;
        private readonly List<AuroraChar> _text = new();
        private readonly DispatcherTimer _timer;
        private int _ticks;

        public MainWindow(AuroraSettings s)
        {
            _s = s;
            Engine = new AuroraEngine(s);
            Title = $"{ProgramName} {typeof(MainWindow).Assembly.GetName().Version?.ToString(2)}";
            Width = s.Width; Height = s.Height; MinWidth = 640; MinHeight = 320;
            FontSize = 13;
            Background = Brushes.Black;
            using (var icon = typeof(MainWindow).Assembly.GetManifestResourceStream("icon.png")) if (icon != null) Icon = new WindowIcon(icon);

            TextBlock T(string t, IBrush? b = null, double size = 12) => new() { Text = t, FontSize = size, Foreground = b ?? Brushes.White, VerticalAlignment = VerticalAlignment.Center };
            Button B(string t, IBrush? b = null) => new() { Content = t, Background = b ?? Dark, Padding = new Thickness(10, 4), VerticalAlignment = VerticalAlignment.Center };

            // riga 1: collegamento, frequenza, velocità
            _connect = B(Lang.T("Collega", "Connect"), Blue);
            _connect.Click += (_, _) => ToggleConnection();
            _freq = T("", null, 18); _freq.FontFamily = Mono; _freq.MaxWidth = 330; _freq.TextTrimming = TextTrimming.CharacterEllipsis;
            _speed = T("", Band, 14); _speed.FontFamily = Mono;
            var file = B(Lang.T("Apri file", "Open file")); file.Click += async (_, _) => await ChooseFile();
            ToolTip.SetTip(file, Lang.T("Legge una registrazione MP3 o WAV, senza radio", "Reads an MP3 or WAV recording, without a radio"));
            var rec = B("● Rec"); rec.Click += (_, _) => SaveRecording();
            ToolTip.SetTip(rec, Lang.T("Salva l'ultimo minuto di audio in un file WAV (Documenti)", "Save the last minute of audio to a WAV file (Documents)"));
            var clear = B(Lang.T("✕ Pulisci", "✕ Clear")); clear.Click += (_, _) => { _text.Clear(); Render(); _wf.ClearChars(); };
            var set = B("⚙"); set.Click += async (_, _) => { if (await new SettingsWindow(_s).ShowDialog<bool>(this) && Engine.Radio != null) { Engine.Connect(); } };
            var left = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, Children = { _connect, _freq, _speed } };
            var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { file, rec, clear, set } };
            DockPanel.SetDock(right, Dock.Right);
            var top = new DockPanel { LastChildFill = true, Margin = new Thickness(8, 6), Children = { right, left } };

            // riga 2: banda
            var width = new ComboBox { FontSize = 12, MinWidth = 90, VerticalAlignment = VerticalAlignment.Center };
            foreach (int hz in Widths) width.Items.Add(hz == 0 ? "Auto" : $"{hz} Hz");
            width.SelectedIndex = Math.Max(0, Array.IndexOf(Widths, s.BandHz));
            width.SelectionChanged += (_, _) =>
            {
                _s.BandHz = Widths[Math.Max(0, width.SelectedIndex)];
                Engine.Detector.ManualCenterHz = double.NaN;
                Engine.Detector.ManualWidthHz = _s.BandHz;
                _s.Save();
            };
            _bandInfo = T("", Band); _bandInfo.FontFamily = Mono;
            var band = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(8, 4), Children = { T(Lang.T("Banda", "Band"), Band), width, _bandInfo, T(Lang.T("⚠ Filtro della radio largo (2-3 kHz), AGC lenta o spenta", "⚠ Wide radio filter (2-3 kHz), slow or no AGC"), Amber) } };
            // con la banda a mano un clic sulla cascata sceglie il centro
            _wf.FrequencyClicked += hz => { if (_s.BandHz > 0) Engine.Detector.ManualCenterHz = hz; };

            // testo
            _rx = new SelectableTextBlock { FontFamily = Mono, FontSize = 22, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(10, 4), Inlines = new InlineCollection() };
            _scroll = new ScrollViewer { Content = _rx };

            // trasmissione
            _tx = new TextBox { Watermark = Lang.T("Testo da trasmettere (Invio)", "Text to send (Enter)"), FontFamily = Mono, FontSize = 15 };
            _tx.KeyDown += (_, e) => { if (e.Key == Key.Enter) { Send(); e.Handled = true; } else if (e.Key == Key.Escape) Stop(); };
            _wpm = new NumericUpDown { Minimum = 6, Maximum = 48, Increment = 1, Value = s.TxWpm, FormatString = "0", Width = 105, FontSize = 14 };
            _wpm.ValueChanged += (_, _) => { _s.TxWpm = (int)(_wpm.Value ?? 15); _ = Engine.Radio?.SetCwMacrosSpeedAsync(_s.TxWpm); };
            var stop = B("Stop", Red); stop.Click += (_, _) => Stop();
            var txRight = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(6, 0, 0, 0), Children = { _wpm, T("WPM", Soft), stop } };
            DockPanel.SetDock(txRight, Dock.Right);
            var tx = new DockPanel { Margin = new Thickness(8, 4), Children = { txRight, _tx } };

            // ultima riga: stato e collaborazione
            _status = T("", Soft, 11); _echo = T("", Amber, 11);
            var credit = T(Lang.T("in collaborazione con Mike GD6ICR", "in collaboration with Mike GD6ICR"), Soft, 11);
            DockPanel.SetDock(credit, Dock.Right);
            var foot = new DockPanel { Margin = new Thickness(10, 2, 10, 6), Children = { credit, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, Children = { _status, _echo } } } };

            var g = new Grid { RowDefinitions = new RowDefinitions("Auto,3*,Auto,2*,Auto,Auto") };
            void Put(Control c, int r) { Grid.SetRow(c, r); g.Children.Add(c); }
            Put(top, 0); Put(_wf, 1); Put(band, 2); Put(_scroll, 3); Put(tx, 4); Put(foot, 5);
            Content = g;

            _timer = new DispatcherTimer(TimeSpan.FromMilliseconds(40), DispatcherPriority.Background, (_, _) => Tick());
            _timer.Start();
            Closing += (_, _) => { _s.Width = Width; _s.Height = Height; _s.Save(); _timer.Stop(); Engine.Dispose(); };
            Status();
        }

        public void ToggleConnection()
        {
            if (Engine.Radio != null) Engine.Disconnect(); else { Engine.Connect(); _ = Engine.Radio?.SetCwMacrosSpeedAsync(_s.TxWpm); }
            Status();
        }

        private async Task ChooseFile()
        {
            var f = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = Lang.T("Apri una registrazione", "Open a recording"),
                FileTypeFilter = new[] { new FilePickerFileType("MP3, WAV") { Patterns = new[] { "*.mp3", "*.wav", "*.MP3", "*.WAV" } } },
            });
            if (f.Count > 0 && f[0].TryGetLocalPath() is { } path) await OpenFile(path);
        }

        /// <summary>Legge una registrazione; il testo comincia su una riga nuova.</summary>
        public async Task OpenFile(string path)
        {
            _echo.Text = "";
            try
            {
                var x = await Task.Run(() => AudioFile.Read(path));      // se non si legge, la radio resta collegata
                if (_text.Count > 0) { _text.Add(new AuroraChar("\n", true, 0)); Render(); }
                await Engine.ReadFileAsync(Path.GetFileName(path), x);
            }
            catch (Exception ex) { _echo.Text = $"{Path.GetFileName(path)}: {ex.Message}"; }
            Status();
        }

        private void Send()
        {
            if (SendText(_tx.Text ?? "")) _tx.Text = "";
        }

        /// <summary>Trasmette il testo in CW, se la radio è collegata.</summary>
        public bool SendText(string text)
        {
            string t = text.Trim().ToUpperInvariant();
            if (t.Length == 0 || Engine.Radio is not { Ready: true } r) return false;
            _ = r.SetCwMacrosSpeedAsync(_s.TxWpm);
            _ = r.SendCwAsync(t);
            _echo.Text = "TX › ";
            return true;
        }

        private void Stop() => _ = Engine.Radio?.StopCwAsync();

        private void SaveRecording()
        {
            try
            {
                var a = Engine.LastAudio(60);
                if (a.Length == 0) return;
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CWK-Aurora");
                Directory.CreateDirectory(dir);
                string f = Path.Combine(dir, $"aurora-{DateTime.UtcNow:yyyy-MM-dd-HHmmss}.wav");
                WavFile.WriteMono16(f, a, AuroraEngine.Rate);
                _echo.Text = "✓ " + f;
            }
            catch (Exception ex) { _echo.Text = ex.Message; }
        }

        private void Tick()
        {
            bool any = false, txt = false;
            while (Engine.Rows.TryDequeue(out var r)) { _wf.Add(r.row, r.t); any = true; }
            while (Engine.Marks.TryDequeue(out var c)) _wf.AddChars(new[] { c });
            while (Engine.Text.TryDequeue(out var l)) { _text.AddRange(l); txt = true; }
            while (Engine.Sent.TryDequeue(out var e)) _echo.Text += e;
            while (Engine.Log.TryDequeue(out var line)) if (Engine.Radio is not { Ready: true }) _echo.Text = line;
            var d = Engine.Detector;
            _wf.AuroraBand = d.SignalPresent || _s.BandHz > 0 ? (d.BandLoHz, d.BandHiHz) : null;
            if (any) _wf.InvalidateVisual();
            if (txt) { if (_text.Count > 5000) _text.RemoveRange(0, 1000); Render(); _scroll.ScrollToEnd(); }
            if (++_ticks % 6 == 0) Status();
        }

        /// <summary>Il testo e l'ultimo messaggio, per le prove.</summary>
        public string PlainText => string.Concat(_text.ConvertAll(c => c.Text));
        public string Message => _echo.Text ?? "";

        /// <summary>Lettere sicure in bianco, dubbie in grigio.</summary>
        private void Render()
        {
            var inl = _rx.Inlines!;
            inl.Clear();
            for (int i = 0; i < _text.Count;)
            {
                bool sure = _text[i].Sure;
                var sb = new StringBuilder();
                while (i < _text.Count && _text[i].Sure == sure) sb.Append(_text[i++].Text);
                inl.Add(new Run(sb.ToString()) { Foreground = sure ? Brushes.White : Grey });
            }
        }

        private void Status()
        {
            var r = Engine.Radio;
            var d = Engine.Detector;
            _connect.Content = r == null ? Lang.T("Collega", "Connect") : Lang.T("Scollega", "Disconnect");
            _connect.Background = r == null ? Blue : Dark;
            bool file = r == null && Engine.FileName.Length > 0;
            _freq.Text = file ? Engine.FileName : r is { Ready: true } ? (r.FreqA / 1000.0).ToString("0.00", CultureInfo.InvariantCulture) + " " + r.Modulation.ToUpperInvariant() : AuroraSettings.RadioNames[_s.RadioIndex];
            _speed.Text = (r != null || file) && d.SignalPresent ? $"{d.Decoder.Wpm:0} WPM" : "";
            _bandInfo.Text = d.SignalPresent || _s.BandHz > 0 ? $"{d.BandLoHz:0}-{d.BandHiHz:0} Hz" : "";
            _status.Text = file ? $"● File {Engine.FileAt:0} / {Engine.FileLength:0} s" : r == null ? Lang.T("Non collegato", "Not connected") : r.Ready ? "● " + r.Device : r.Status;
            _status.Foreground = file || r is { Ready: true } ? Green : Soft;
        }
    }
}
