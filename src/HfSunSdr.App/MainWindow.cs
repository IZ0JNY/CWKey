// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using HfSunSdr.Morse;
using HfSunSdr.Settings;

namespace HfSunSdr.App
{
    /// <summary>Riga dell'elenco dello skimmer.</summary>
    public sealed class SkimmerRow : INotifyPropertyChanged
    {
        public int Id { get; init; }
        public long FrequencyHz { get; set; }
        private string _freq = "", _call = "", _wpm = "", _text = "", _m1 = "", _m2 = "";
        /// <summary>«▶1» se qui è stato decodificato l'ultimo 599.</summary>
        public string Mark1 { get => _m1; set => Set(ref _m1, value, nameof(Mark1)); }
        /// <summary>«▶2» se qui è stato decodificato il penultimo 599.</summary>
        public string Mark2 { get => _m2; set => Set(ref _m2, value, nameof(Mark2)); }
        public string Freq { get => _freq; set => Set(ref _freq, value, nameof(Freq)); }
        public string Call { get => _call; set => Set(ref _call, value, nameof(Call)); }
        private string _displayCall = "";
        public string DisplayCall
        {
            get => _displayCall;
            set => Set(ref _displayCall, value, nameof(DisplayCall));
        }
        public string Wpm { get => _wpm; set => Set(ref _wpm, value, nameof(Wpm)); }
        public string Text { get => _text; set => Set(ref _text, value, nameof(Text)); }
        private string _pfx = "", _cq = "";
        /// <summary>Prefisso del paese (cty.dat), con il nome nel suggerimento.</summary>
        public string Pfx { get => _pfx; set => Set(ref _pfx, value, nameof(Pfx)); }
        /// <summary>«CQ» se la stazione chiama CQ.</summary>
        public string Cq { get => _cq; set => Set(ref _cq, value, nameof(Cq)); }
        private IBrush _cqBack = CqBlue;
        /// <summary>Sfondo del badge: azzurro per CQ, arancione per il DX di DX Alert.</summary>
        public IBrush CqBack { get => _cqBack; set { if (ReferenceEquals(_cqBack, value)) return; _cqBack = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CqBack))); } }
        public static readonly IBrush CqBlue = new SolidColorBrush(Color.FromRgb(0, 200, 230));
        private string _country = "";
        public string Country { get => _country; set => Set(ref _country, value, nameof(Country)); }
        private IBrush _callBrush = Brushes.Gold;
        /// <summary>Colore del nominativo: secondo il log (nuovo, altra banda, doppio) oppure oro.</summary>
        public IBrush CallBrush { get => _callBrush; set { if (ReferenceEquals(_callBrush, value)) return; _callBrush = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CallBrush))); } }
        /// <summary>Tutto il testo decodificato dallo skimmer per questo segnale (si riporta nella decodifica).</summary>
        public string FullText { get; set; } = "";
        /// <summary>È la stazione scritta in «DX Track»: il nominativo lampeggia.</summary>
        public bool IsDx { get; set; }
        public IBrush NormalBrush { get; set; } = Brushes.Gold;
        public event PropertyChangedEventHandler? PropertyChanged;
        private void Set(ref string f, string v, string n)
        {
            if (f == v) return;
            f = v;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
        }
    }

    /// <summary>
    /// Finestra principale, piccola: stato della radio, cascata e testo decodificato (oppure l'elenco dello
    /// skimmer), tasti F1–F8 delle macro, riga per scrivere e trasmettere.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        private readonly AppSettings _s;
        private readonly Engine _engine;
        private readonly HWaterfall _wf = new();
        private readonly Slider _white = new() { Minimum = 0, Maximum = 100, Width = 70, MinHeight = 0, Height = 20, Padding = new Thickness(0), Margin = new Thickness(0, -6, 0, -6), VerticalAlignment = VerticalAlignment.Center };
        private LayoutTransformControl? _zoomHost;
        private readonly TextBox _tx, _call;
        private TextBox _nameBox = null!;
        private TextBox _rstBox = null!;
        private TextBox _myRstBox = null!;

        private sealed record IcomSkimmerSelection(
            SkimmerRow Row, IcomClient Radio, bool SubIq);

        private IcomSkimmerSelection? _icomSkimmerSelection;

        private (string Call, string Name, string His, string My)?
            _icomSkimmerRestore;
        private readonly TextBlock _rx;
        private readonly ScrollViewer _rxScroll;
        private readonly Avalonia.Controls.Documents.Run _rxPending = new() { Foreground = new SolidColorBrush(Color.FromRgb(140, 150, 160)) };
        private readonly NumericUpDown _txWpm;
        private readonly TextBlock _status, _rxInfo, _echo;

        private readonly TextBlock _catStatus = new()
        {
            Text = "● CAT OFF",
            FontSize = 11,
            FontWeight = FontWeight.Normal,
            Foreground = Brushes.Gray,
            IsVisible = false
        };

        private readonly TextBlock _iqStatus = new()
        {
            Text = "● IQ OFF",
            FontSize = 11,
            FontWeight = FontWeight.Normal,
            Foreground = Brushes.Gray,
            IsVisible = false
        };

        private readonly TextBlock _mainFil = new()
        {
            FontSize = 11,
            FontWeight = FontWeight.Normal
        };

        private readonly TextBlock _subFil = new()
        {
            FontSize = 11,
            FontWeight = FontWeight.Normal
        };

        private readonly TextBlock _mainModeFilter = new()
        {
            FontSize = 11,
            FontWeight = FontWeight.Normal,
            HorizontalAlignment = HorizontalAlignment.Center,
            Foreground = Brushes.LightGreen
        };

        private readonly TextBlock _subModeFilter = new()
        {
            FontSize = 11,
            FontWeight = FontWeight.Normal,
            HorizontalAlignment = HorizontalAlignment.Center,
            Foreground = Brushes.LightSkyBlue
        };

        private readonly TextBlock _mainFreqLabel = new()
        {
            Text = "MAIN RX", FontSize = 11,
            Foreground = Brushes.LightGreen
        };

        private readonly TextBlock _mainFreqValue = new()
        {
            Text = "---", FontFamily = Mono, FontSize = 21,
            FontWeight = FontWeight.Bold,
            Foreground = Brushes.LightGreen
        };

        private readonly TextBlock _subFreqLabel = new()
        {
            Text = "SUB RX", FontSize = 11,
            Foreground = Brushes.LightSkyBlue
        };

        private readonly TextBlock _subFreqValue = new()
        {
            Text = "---", FontFamily = Mono, FontSize = 21,
            FontWeight = FontWeight.Bold,
            Foreground = Brushes.LightSkyBlue
        };
        /// <summary>Sotto la frequenza, con lo split acceso: frequenza di trasmissione e scarto UP/DOWN in kHz.</summary>
        private readonly TextBlock _txInfo = new() { FontFamily = Mono, FontSize = 11, Foreground = Brushes.IndianRed, IsVisible = false };
        private ToggleButton _split = null!;
        private ToggleButton _dualWatch = null!;
        private ToggleButton _iqSelect = null!;
        private readonly Border _dot;
        private double _statusFixedW;
        private readonly StackPanel _modeBox = new() { Orientation = Orientation.Horizontal, Spacing = 3, VerticalAlignment = VerticalAlignment.Center };
        private readonly StackPanel _modeHostDecode = new() { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
        private readonly StackPanel _modeHostSkim = new() { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

        /// <summary>Mette due freccette piccole sopra e sotto il valore di un controllo: ▲ chiama step(+1), ▼ step(−1).</summary>
        private void XitWheel(PointerWheelEventArgs e)
        {
            int step = (e.KeyModifiers & KeyModifiers.Shift) != 0 ? 1 : 10;
            double d = e.Delta.Y != 0 ? e.Delta.Y : e.Delta.X;
            e.Handled = true;
            if (d == 0) return;
            _s.XitHz = Math.Clamp(_s.XitHz + (d > 0 ? step : -step), -AppSettings.MaxXitHz, AppSettings.MaxXitHz);
            ApplyXit();
        }

        /// <param name="wheel">la rotella sopra le freccette fa come sopra la casella (null = un passo per scatto)</param>
        private static Grid WithArrows(Control inner, Action<int> step, HorizontalAlignment ha, Thickness margin, Action<PointerWheelEventArgs>? wheel = null)
        {
            RepeatButton Arrow(string glyph, int dir, VerticalAlignment va)
            {
                var b = new RepeatButton
                {
                    // chevron sottile in stile Windows 11 (⌃ ⌄), disegnato e non un triangolo pieno
                    Content = new Avalonia.Controls.Shapes.Path
                    {
                        Data = Geometry.Parse(dir > 0 ? "M0,3.5 L3.5,0 L7,3.5" : "M0,0 L3.5,3.5 L7,0"),
                        Stroke = new SolidColorBrush(Color.FromArgb(220, 225, 225, 225)), StrokeThickness = 1.2,
                        StrokeLineCap = PenLineCap.Round, StrokeJoin = PenLineJoin.Round,
                    },
                    Width = 18, Height = 9, MinHeight = 0, MinWidth = 0, Padding = new Thickness(0), Delay = 400, Interval = 120,
                    Background = Brushes.Transparent, BorderThickness = new Thickness(0), Foreground = new SolidColorBrush(Color.FromArgb(210, 230, 230, 230)),
                    HorizontalAlignment = ha, VerticalAlignment = va, Margin = new Thickness(margin.Left, va == VerticalAlignment.Top ? 1 : 0, margin.Right, va == VerticalAlignment.Bottom ? 1 : 0),
                    HorizontalContentAlignment = HorizontalAlignment.Center, VerticalContentAlignment = VerticalAlignment.Center,
                };
                b.Click += (_, _) => step(dir);
                return b;
            }
            var grid = new Grid { Background = Brushes.Transparent, Children = { inner, Arrow("▲", 1, VerticalAlignment.Top), Arrow("▼", -1, VerticalAlignment.Bottom) } };
            // rotella su tutta la casella (valore e freccette), anche senza cliccarci dentro: un passo per scatto
            grid.AddHandler(PointerWheelChangedEvent, (_, e) =>
            {
                if (wheel != null) { wheel(e); return; }
                double d = e.Delta.Y != 0 ? e.Delta.Y : e.Delta.X;
                if (d != 0) step(d > 0 ? 1 : -1);
                e.Handled = true;
            }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
            return grid;
        }
        private readonly Button _link;
        private readonly Button _icomModelBadge = new() { Content = "Icom", Padding = new Thickness(5, 0), FontSize = 10, Foreground = Brushes.LightGray, Focusable = false, IsHitTestVisible = false, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left };
        // sotto Collega/Scollega: LED «Collegato» e il modello della radio trovata
        private readonly Border _led = new() { Width = 7, Height = 7, CornerRadius = new CornerRadius(4), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 3, 0) };
        private readonly TextBlock _ledText = new() { FontSize = 9, VerticalAlignment = VerticalAlignment.Center };
        private readonly TextBlock _radioName = new() { FontSize = 9, Foreground = Brushes.Gray, HorizontalAlignment = HorizontalAlignment.Center };
        private readonly ListBox _skimList;
        private readonly SolidColorBrush _textBrush = new(Colors.White);
        private readonly ProgressBar _level;
        private readonly ToggleButton _tabDecode, _tabSkim, _tabMacro, _pin;
        private readonly List<string> _sent599 = new();
        private readonly Panel _decodePanel, _skimPanel;
        private readonly MacroEditor _macroPanel;
        private readonly BandStrip _strip = new() { Height = 64 };
        private readonly List<(long hz, string call, DateTime utc)> _reports = new();
        // schema dei 599 (spaziatura, direzione, dove ascolterà dopo)
        private readonly HfSunSdr.Spots.Pileup599 _pile = new();
        private readonly TextBlock _info599 = new() { FontSize = 11, Margin = new Thickness(4, 1, 4, 2), TextTrimming = TextTrimming.CharacterEllipsis };
        // nominativi già collegati, dal proprio file .adi (in memoria)
        private readonly HfSunSdr.Logging.WorkedLog _worked = new();
        private readonly SolidColorBrush _newBrush = new(Colors.LawnGreen), _bandBrush = new(Colors.Yellow), _dupeBrush = new(Colors.Gray);
        private readonly ToggleButton _contest, _b599, _onlyCq, _onlyNew, _onlyCalls, _pileBtn;
        // pile-up: riconosciuto dallo skimmer (si spegne da solo un minuto dopo) oppure acceso/spento a mano col tasto
        private bool? _pileManual;
        private HfSunSdr.Spots.PileupInfo? _pileInfo;
        private DateTime _pileSeen = DateTime.MinValue;
        /// <summary>Riconoscimento automatico del pile-up: spento (Ivan, 0.7). Pile Up si accende solo a mano.</summary>
        private const bool AutoPileup = false;
        private bool PileAuto => AutoPileup && _pileInfo != null && DateTime.UtcNow - _pileSeen < TimeSpan.FromSeconds(60);
        private bool PileActive => _pileManual ?? PileAuto;
        private bool _blinkOn;
        private Button _hunt = null!;
        private static readonly IBrush HuntYellow = new SolidColorBrush(Color.FromRgb(255, 205, 40));
        private static readonly IBrush HuntYellowDim = new SolidColorBrush(Color.FromRgb(110, 90, 20));
        private string _dx = "";
        private bool _huntBlink;
        private long _dxHz;
        private DateTime _dxSeen;
        private bool DxHeard => _dx.Length > 0 && DateTime.UtcNow - _dxSeen < TimeSpan.FromSeconds(120);
        private List<(ToggleButton b, int rate)> _bwButtons = new();
        private readonly List<(ToggleButton b, int half)> _spanButtons = new();
        private int _scopeWanted;
        private int _displaySpanHz;
        private readonly List<(ToggleButton b, int hz)> _zoomButtons = new();
        private static readonly IBrush DxBlink = new SolidColorBrush(Color.FromRgb(255, 60, 60));
        private static readonly IBrush DxOrange = new SolidColorBrush(Color.FromRgb(255, 160, 30));
        private volatile HfSunSdr.Logging.ContestScore? _score;
        private double _dxWpm;
        private static readonly IBrush PileRed = new SolidColorBrush(Color.FromRgb(220, 40, 40));
        private static readonly IBrush PileRedDim = new SolidColorBrush(Color.FromRgb(90, 20, 20));
        private readonly TextBlock _callHint = new() { FontSize = 10, Foreground = Brushes.Gray, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(2, 0) };
        /// <summary>Modo contest: 0 = si aspetta un nominativo, 1 = scambio mandato (il prossimo Invio manda TU e registra).</summary>
        private int _contestStep;
        private readonly Button[] _macroButtons = new Button[8];
        private bool _shiftBank;
        private readonly ObservableCollection<SkimmerRow> _rows = new();
        private readonly Dictionary<int, SkimmerRow> _rowById = new();
        private readonly Dictionary<int, string> _spotted = new();
        private readonly Dictionary<int, string> _detailCalls = new();
        private readonly StringBuilder _rxText = new();
        private readonly StringBuilder _echoText = new();
        private int _icomTxTail = -1;
        private readonly ToggleButton _xit;
        private bool _xitSent;
        private int _ticks;
        private int _sentWpm = -1;

        private IcomClient? _icomWpmRadio;

        private (IcomClient Radio, int Wpm)? _icomPendingWpm;

        private bool _icomWpmFromRadio;
        private bool _icomWpmSyncRunning;

        private DateTime _icomWpmHoldUntil;

        private long _icomWpmReadAfter;

        private readonly N1mmWpmReader _n1mmWpmReader = new();
        private readonly N1mmWpmWriter _n1mmWpmWriter;
        private int _lastN1mmWpm = -1;
        private DateTime _n1mmWpmLastSeenUtc;
        private bool _n1mmWpmActive;
        private DateTime _n1mmWpmWriteHoldUntil;
        private DateTime _qsoStart = DateTime.UtcNow;
        private DateTime _callSentAt = DateTime.MaxValue, _statusAt = DateTime.MinValue;
        private string? _lastStatusCall;
        private long _lastStatusHz;

        private static readonly FontFamily Mono = new("Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace");

        public MainWindow(AppSettings s)
        {
            _n1mmWpmWriter = new N1mmWpmWriter(_n1mmWpmReader);
            _s = s;
            _engine = new Engine(s);
            _engine.IcomDriverMissing += m => Avalonia.Threading.Dispatcher.UIThread.Post(() => ShowIcomDriver(m));
            Title = $"{HfSunSdr.Brand.Name} · {HfSunSdr.Brand.DevelopedBy}";
            if (AppSettings.Session.Length > 0) Title = $"{HfSunSdr.Brand.Name} · {AppSettings.Session} · " + Title[(HfSunSdr.Brand.Name.Length + 3)..];   // la sessione nel titolo, per distinguere le copie
            // build di prova riservata a una persona: la scritta (per esempio «IZ0JNY per IT9EQO, uso esclusivo») nel titolo
            foreach (var md in System.Reflection.CustomAttributeExtensions.GetCustomAttributes<System.Reflection.AssemblyMetadataAttribute>(typeof(MainWindow).Assembly))
                if (md.Key == "TestMark" && !string.IsNullOrWhiteSpace(md.Value)) Title = Title.Insert(HfSunSdr.Brand.Name.Length, " · " + md.Value);
            // nome della build di prova dopo «CWKey» (per esempio «CWKey Multi-Session»)
            foreach (var md in System.Reflection.CustomAttributeExtensions.GetCustomAttributes<System.Reflection.AssemblyMetadataAttribute>(typeof(MainWindow).Assembly))
                if (md.Key == "TestName" && !string.IsNullOrWhiteSpace(md.Value)) Title = Title.Insert(HfSunSdr.Brand.Name.Length, " " + md.Value);
            // edizioni per radio (CWK for EESDR / ICOM / Flex): la versione nel titolo, «CWK for ICOM 1.4»
            if (HfSunSdr.Brand.OnlyExpertSdr || HfSunSdr.Brand.OnlyIcom || HfSunSdr.Brand.OnlyFlex)
            {
                var av = typeof(MainWindow).Assembly.GetName().Version;
                if (av != null) Title = Title.Insert(HfSunSdr.Brand.Name.Length, " " + (av.Build > 0 ? $"{av.Major}.{av.Minor}.{av.Build}" : $"{av.Major}.{av.Minor}"));
            }
            Width = s.WinW; Height = s.WinH;
            try { using var ico = typeof(MainWindow).Assembly.GetManifestResourceStream("SunKey.icon.png"); if (ico != null) Icon = new WindowIcon(ico); } catch { }
            MinWidth = HfSunSdr.Brand.OnlyIcom ? 1000 : 400; MinHeight = 300;
            FontSize = 12;
            Topmost = s.Topmost;
            // sfondo regolabile in trasparenza: si appoggia sopra ExpertSDR3 e sotto si vedono cascata e segnali
            TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent, WindowTransparencyLevel.None };
            Background = Brushes.Transparent;
            Styles.Add(new Avalonia.Styling.Style(x => x.OfType<ListBoxItem>())
            {
                Setters = { new Avalonia.Styling.Setter(PaddingProperty, new Thickness(4, 1)), new Avalonia.Styling.Setter(MinHeightProperty, 0.0) }
            });
            if (!double.IsNaN(s.WinX) && !double.IsNaN(s.WinY)) { WindowStartupLocation = WindowStartupLocation.Manual; Position = new PixelPoint((int)s.WinX, (int)s.WinY); }

            // ---- riga di stato
            _dot = new Border { Width = 9, Height = 9, CornerRadius = new CornerRadius(5), Background = Brushes.Gray, Margin = new Thickness(0, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center };
            _status = new TextBlock { Text = Lang.T($"{HfSunSdr.Brand.Link} non collegato", $"{HfSunSdr.Brand.Link} not connected", $"{HfSunSdr.Brand.Link} no conectado", $"{HfSunSdr.Brand.Link} non connecté", $"{HfSunSdr.Brand.Link} не подключён", $"{HfSunSdr.Brand.Link} nicht verbunden"), VerticalAlignment = VerticalAlignment.Center, FontFamily = Mono, TextTrimming = TextTrimming.CharacterEllipsis };
            _rxInfo = new TextBlock { VerticalAlignment = VerticalAlignment.Center, FontFamily = Mono, Foreground = Brushes.LightGreen, Margin = new Thickness(6, 0) };
            _link = new Button { Padding = new Thickness(5, 0), FontSize = 10, Margin = new Thickness(0, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center };
            _link.Click += (_, _) =>
            {
                _cq.Stop(CqRepeat.StopReason.User);
                if (_engine.Tci != null) { _engine.Disconnect(); _sent599.Clear(); _spotted.Clear(); }
                else _engine.Connect();
                UpdateLink();
            };
            _tabDecode = Seg(Lang.T("Decodifica", "Decode", "Decodificar", "Décodage", "Декодер", "Dekodieren"), true);
            _tabSkim = Seg("Skimmer", false);
            _tabMacro = Seg("Macro", false);
            _tabDecode.Click += (_, _) => ShowTab(0);
            _tabSkim.Click += (_, _) => ShowTab(1);
            _tabMacro.Click += (_, _) => ShowTab(2);
            _pin = new ToggleButton { Content = "📌", IsChecked = s.Topmost, Padding = new Thickness(5, 1), FontSize = 11 };
            ToolTip.SetTip(_pin, Lang.T("Sempre in primo piano", "Always on top", "Siempre encima", "Toujours au premier plan", "Поверх всех окон", "Immer im Vordergrund"));
            _pin.Click += (_, _) => { Topmost = _s.Topmost = _pin.IsChecked == true; };
            _opacity = new Button { Content = "◐", Padding = new Thickness(6, 1), FontSize = 12 };
            _opacity.Click += (_, _) => StepOpacity(-0.15, wrap: true);
            _opacity.PointerWheelChanged += (_, e) => { StepOpacity(e.Delta.Y > 0 ? 0.05 : -0.05, wrap: false); e.Handled = true; };
            var credits = new Button { Content = "©", Padding = new Thickness(6, 1), FontSize = 12 };
            ToolTip.SetTip(credits, Lang.T("Credits: autori, licenza e controllo degli aggiornamenti", "Credits: authors, license and update check", "Créditos: autores, licencia y búsqueda de actualizaciones", "Crédits : auteurs, licence et recherche de mises à jour", "О программе: авторы, лицензия и проверка обновлений", "Credits: Autoren, Lizenz und Update-Suche"));
            credits.Click += async (_, _) => await new CreditsWindow { Topmost = Topmost }.ShowDialog(this);
            // versione nuova su GitHub: tasto verde che porta al file da scaricare
            _update = new Button { IsVisible = false, Padding = new Thickness(6, 1), FontSize = 11, Background = new SolidColorBrush(Color.FromRgb(40, 110, 60)) };
            _update.Click += (_, _) => { if (_updateInfo != null) CreditsWindow.Open(this, _updateInfo.PageUrl); };
            var gear = new Button { Content = "⚙", Padding = new Thickness(6, 1), FontSize = 12 };
            ToolTip.SetTip(gear, Lang.T("Impostazioni", "Settings", "Configuración", "Paramètres", "Настройки", "Einstellungen"));
            gear.Click += async (_, _) =>
            {
                _cq.Stop(CqRepeat.StopReason.User);
                var old = (_s.Radio, _s.TciHost, _s.TciPort, _s.Receiver, _s.FlexHost, _s.FlexPort, _s.FlexSlice, _s.DaxChannel, _s.IcomPort, (_s.YaesuCatPort, _s.YaesuBaud, _s.YaesuKeyPort, _s.YaesuKeyRts, _s.YaesuPtt, _s.YaesuKeyerMemory, _s.AudioDevice));
                var oldCat = (_s.CatActive, _s.CatPort, _s.CatBaud, _s.CatId, _s.CatAutoSend);
                string oldScp = _s.ScpPath, oldLang = _s.Language, oldLog = LogFilePath();
                int oldIq = _s.IqRate;
                var sw = new SettingsWindow(_s) { LivePreview = ApplyLook, Topmost = Topmost };
                bool ok = await sw.ShowDialog<bool>(this);
                if (sw.ShowAfter == "firstrun") { await ShowFirstRunAsync(); return; }
                if (sw.ShowAfter == "support") { await ShowSupportAsync(); return; }
                if (ok)
                {
                    ApplySettings();
                    _macroPanel.Reload();
                    ApplySpotPlaces();
                    if (old != (_s.Radio, _s.TciHost, _s.TciPort, _s.Receiver, _s.FlexHost, _s.FlexPort, _s.FlexSlice, _s.DaxChannel, _s.IcomPort, (_s.YaesuCatPort, _s.YaesuBaud, _s.YaesuKeyPort, _s.YaesuKeyRts, _s.YaesuPtt, _s.YaesuKeyerMemory, _s.AudioDevice))) { if (_engine.Tci != null) _engine.Connect(); }
                    // nuova larghezza di banda dello skimmer: subito, senza spegnerlo e riaccenderlo
                    else if (oldIq != _s.IqRate && _engine.SkimmerOn) _engine.SetSkimmer(true);
                    _engine.StartSpotServer();
                    if (oldCat != (_s.CatActive, _s.CatPort, _s.CatBaud, _s.CatId, _s.CatAutoSend)) _engine.StartCat();
                    _engine.StartCluster(); _cluster.IsChecked = _s.ClusterOn;
                    if (oldScp != _s.ScpPath) _engine.LoadCalls();
                    if (oldLog != LogFilePath()) ReloadWorked();
                    UpdateContestLook(); UpdateLabels(); UpdateSkimmer();
                    foreach (var (bb, rr) in _bwButtons) bb.IsChecked = rr == _s.IqRate;
                    if (oldLang != _s.Language) Flash(Lang.T($"Riavvia {HfSunSdr.Brand.Name} per la nuova lingua", $"Restart {HfSunSdr.Brand.Name} for the new language", $"Reinicia {HfSunSdr.Brand.Name} para el nuevo idioma", $"Redémarrez {HfSunSdr.Brand.Name} pour la nouvelle langue", $"Перезапустите {HfSunSdr.Brand.Name} для нового языка", $"{HfSunSdr.Brand.Name} für die neue Sprache neu starten"), 8);
                    _s.Save();
                }
            };
            // piccolo split per i pileup: la trasmissione si sposta di pochi Hz (XIT della radio); clic accende e spegne,
            // rotella ±10 Hz (Maiusc + rotella ±1 Hz), clic destro inverte il segno
            if (HfSunSdr.Brand.OnlyIcom)
                _s.XitOn = false;

            _xit = new ToggleButton { IsChecked = s.XitOn, Padding = new Thickness(5, 1), FontSize = 11, FontFamily = Mono };
            ToolTip.SetTip(_xit, Lang.T("Split di pochi Hz per i pileup (XIT): clic accende/spegne, rotella ±10 Hz, Maiusc + rotella ±1 Hz, clic destro cambia il segno; al massimo ±50 Hz. Vale solo in trasmissione: in ricezione il decodificatore insegue la stazione da solo", "Split of a few Hz for pileups (XIT): click on/off, wheel ±10 Hz, Shift + wheel ±1 Hz, right-click flips the sign; at most ±50 Hz. Transmit only: in receive the decoder follows the station by itself", "Split de pocos Hz para los pileups (XIT): clic activa/desactiva, rueda ±10 Hz, Mayús + rueda ±1 Hz, clic derecho invierte el signo; como máximo ±50 Hz. Solo en transmisión: en recepción el decodificador sigue la estación por sí solo", "Split de quelques Hz pour les pile-ups (XIT) : clic active/désactive, molette ±10 Hz, Maj + molette ±1 Hz, clic droit inverse le signe ; au maximum ±50 Hz. En émission seulement : en réception le décodeur suit la station tout seul", "Расстройка на несколько Гц для пайлапов (XIT): щелчок вкл/выкл, колесо ±10 Гц, Shift + колесо ±1 Гц, правый щелчок меняет знак; не больше ±50 Гц. Только на передачу: на приёме декодер следит за станцией сам", "Split von wenigen Hz für Pile-ups (XIT): Klick an/aus, Mausrad ±10 Hz, Umschalt + Mausrad ±1 Hz, Rechtsklick kehrt das Vorzeichen um; höchstens ±50 Hz. Nur beim Senden: beim Empfang folgt der Decoder der Station selbst"));
            UpdateXitLabel();
            _xit.Click += (_, _) =>
            {
                if (SubIqGuard)
                {
                    _xit.IsChecked = _s.XitOn;
                    return;
                }
                _s.XitOn = _xit.IsChecked == true;
                ApplyXit();
            };
            _xit.PointerPressed += (_, e) =>
            {
                if (!e.GetCurrentPoint(_xit).Properties.IsRightButtonPressed) return;
                _s.XitHz = -_s.XitHz; e.Handled = true; ApplyXit();
            };
            _contest = new ToggleButton { Content = "Contest", IsChecked = s.ContestMode, Padding = new Thickness(6, 1), FontSize = 11 };
            ToolTip.SetTip(_contest, Lang.T("Modo contest. Acceso: Invio nella casella del nominativo manda la macro giusta (vuota → CQ con F1; con il nominativo → lo scambio con Maiusc + F2; ancora Invio → TU con Maiusc + F3 e il QSO si registra da solo). Il progressivo {NR} sale solo dopo il log. Spento: tutto come prima", "Contest mode. On: Enter in the callsign box sends the right macro (empty → CQ with F1; with a callsign → the exchange with Shift + F2; Enter again → TU with Shift + F3 and the QSO is logged by itself). The serial {NR} goes up only after logging. Off: everything as before", "Modo contest. Activado: Intro en la casilla del indicativo envía la macro adecuada (vacía → CQ con F1; con un indicativo → el intercambio con Mayús + F2; Intro otra vez → TU con Mayús + F3 y el QSO se registra solo). El número {NR} sube solo después del registro. Desactivado: todo como antes", "Mode contest. Activé : Entrée dans la case de l'indicatif envoie la bonne macro (vide → CQ avec F1 ; avec un indicatif → l'échange avec Maj + F2 ; Entrée encore → TU avec Maj + F3 et le QSO est enregistré tout seul). Le numéro {NR} n'augmente qu'après l'enregistrement. Désactivé : tout comme avant", "Режим contest. Вкл.: Enter в поле позывного передаёт нужный макрос (пусто → CQ кнопкой F1; с позывным → контрольный номер кнопкой Shift + F2; ещё Enter → TU кнопкой Shift + F3, и связь записывается сама). Номер {NR} растёт только после записи. Выкл.: всё как раньше", "Contest-Modus. An: Enter im Rufzeichenfeld sendet das passende Makro (leer → CQ mit F1; mit Rufzeichen → den Austausch mit Umschalt + F2; nochmals Enter → TU mit Umschalt + F3 und das QSO wird von selbst geloggt). Die Nummer {NR} steigt erst nach dem Loggen. Aus: alles wie bisher"));
            _contest.Click += async (_, _) =>
            {
                _cq.Stop(CqRepeat.StopReason.User);
                _s.ContestMode = _contest.IsChecked == true; _contestStep = 0; _dirty = true;
                // un contest nuovo se l'ultimo è iniziato più di 4 giorni fa (il CQ WW dura 48 ore)
                if (_s.ContestMode && (_s.ContestStartUtc is not { } cs || DateTime.UtcNow - cs > TimeSpan.FromDays(4))) { _s.ContestStartUtc = DateTime.UtcNow; ReloadWorked(); }
                UpdateContestLook(); RefreshMacros(); UpdateSkimmer();
                // contributo volontario: dopo 5 usi del contest o un mese, finché non si spunta «Non mostrare più»; non blocca nulla
                if (_s.ContestMode)
                {
                    _s.ContestUses++;
                    if (_s.SupportDue(DateTime.UtcNow)) await ShowSupportAsync();
                }
            };
            // SPLIT: scritta fissa, il tasto si accende quando lo split della radio è acceso
            _split = new ToggleButton { Content = "SPLIT", Padding = new Thickness(6, 1), FontSize = 11, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 0, 0) };
            ToolTip.SetTip(_split, Lang.T("Split acceso / spento. Acceso: trasmetti sulla frequenza TX scritta sotto la frequenza (se non c'è, 1 kHz sopra). Si accende anche con il clic destro sullo skimmer",
                "Split on / off. On: you transmit on the TX frequency shown under the frequency (if none, 1 kHz up). It also turns on with a right-click on the skimmer",
                "Split activado / desactivado. Activado: transmites en la frecuencia TX que aparece bajo la frecuencia (si no hay, 1 kHz arriba). También se activa con el clic derecho en el skimmer",
                "Split activé / désactivé. Activé : vous émettez sur la fréquence TX affichée sous la fréquence (sinon 1 kHz au-dessus). Il s'active aussi avec un clic droit sur le skimmer",
                "Split вкл / выкл. Включён: передача на частоте TX, показанной под частотой (если её нет — на 1 кГц выше). Включается также правым щелчком на скиммере",
                "Split an / aus. An: du sendest auf der TX-Frequenz unter der Frequenz (falls keine, 1 kHz höher). Geht auch mit Rechtsklick auf den Skimmer an"));
            _split.Click += (_, _) => ToggleSplit();
            var _xfcButton = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(53, 53, 53)),
                CornerRadius = new CornerRadius(3),
                Padding = new Thickness(8, 3),
                Margin = new Thickness(4, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center,
                IsVisible = HfSunSdr.Brand.OnlyIcom
            };

            var xfcLabel = new TextBlock
            {
                Text = "XFC",
                FontSize = 11,
                FontWeight = FontWeight.Bold,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center
            };

            _xfcButton.Child = xfcLabel;
            ToolTip.SetTip(_xfcButton, "Hold to listen on TX frequency");

            IcomClient? xfcOwner = null;

            async void ReleaseXfc()
            {
                var radio = xfcOwner;
                xfcOwner = null;

                _xfcButton.Background =
                    new SolidColorBrush(Color.FromRgb(53, 53, 53));
                xfcLabel.Foreground = Brushes.White;

                if (radio != null)
                    await radio.SetXfcAsync(false);
            }

            _xfcButton.PointerPressed += async (_, e) =>
            {
                if (HfSunSdr.Brand.OnlyIcom &&
                    !(_engine.Tci is IcomClient catRadio && catRadio.CatOnline))
                    return;

                if (!e.GetCurrentPoint(_xfcButton).Properties.IsLeftButtonPressed)
                    return;

                if (xfcOwner != null || _s.XitOn || _xitSplit)
                    return;

                if (_engine.Tci is not IcomClient icom
                    || !icom.SupportsSmartCw || !icom.Ready
                    || icom.Trx || !icom.Split || icom.DualWatch
                    || icom.XfcBusy)
                    return;

                xfcOwner = icom;
                e.Pointer.Capture(_xfcButton);
                e.Handled = true;

                if (await icom.SetXfcAsync(true))
                {
                    _xfcButton.Background =
                        new SolidColorBrush(Color.FromRgb(255, 119, 119));
                    xfcLabel.Foreground = Brushes.Black;
                }
                else
                {
                    ReleaseXfc();
                    e.Pointer.Capture(null);
                }
            };

            _xfcButton.PointerReleased += (_, e) =>
            {
                ReleaseXfc();
                e.Pointer.Capture(null);
                e.Handled = true;
            };

            _xfcButton.PointerCaptureLost += (_, _) => ReleaseXfc();
            Deactivated += (_, _) => ReleaseXfc();
            Closing += (_, _) => ReleaseXfc();

            _dualWatch = new ToggleButton
            {
                Content = "DUAL-W",
                Padding = new Thickness(6, 1),
                FontSize = 11,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(4, 0, 0, 0),
                IsEnabled = false
            };
            ToolTip.SetTip(_dualWatch, "Dual Watch ON / OFF");
            _dualWatch.Click += async (_, _) =>
            {
                if (_engine.Tci is IcomClient icom && icom.Ready && !icom.Trx)
                {
                    await icom.SetDualWatchAsync(!icom.DualWatch);
                    _dualWatch.IsChecked = icom.DualWatch;
                    _iqSelect.IsVisible = icom.SupportsSubIq;
                    _iqSelect.IsEnabled = icom.SupportsSubIq
                        && icom.Ready && !icom.Trx && icom.IqActive
                        && icom.SubIqRequested == icom.SubIqActive
                        && (icom.SubIqActive || (icom.DualWatch && !icom.Split && icom.SubRxHz > 0));

                    _iqSelect.IsChecked = icom.IqActive && icom.SubIqActive;
                    _iqSelect.Content = !icom.Ready || !icom.IqActive
                        ? "IQ: --"
                        : icom.SubIqRequested != icom.SubIqActive
                            ? "IQ: WAIT"
                            : icom.SubIqActive ? "IQ: SUB" : "IQ: MAIN";
                }
                else
                {
                    _dualWatch.IsChecked = false;
                }
            };
            _iqSelect = new ToggleButton
            {
                Content = "IQ: MAIN",
                Padding = new Thickness(6, 1),
                FontSize = 11,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(4, 0, 0, 0),
                IsEnabled = false,
                IsVisible = false
            };
            ToolTip.SetTip(_iqSelect, "Select MAIN or SUB receiver for IQ Skimmer");

            _iqSelect.Click += (_, _) =>
            {
                if (_engine.Tci is IcomClient icom)
                {
                    if (!icom.SubIqRequested && (_s.XitOn || _xitSplit))
                    {
                        _iqSelect.IsChecked = icom.SubIqActive;
                        return;
                    }
                    icom.RequestSubIq(!icom.SubIqRequested);
                    _iqSelect.IsChecked = icom.SubIqActive;
                }
            };

_b599 = new ToggleButton { Content = "599", IsChecked = s.Show599, Padding = new Thickness(6, 1), FontSize = 11 };
            ToolTip.SetTip(_b599, HfSunSdr.Brand.N(Lang.T("Funzione 599: acceso, CWKey segna con le frecce rossa (1, ultimo) e arancione (2, penultimo) dove ha sentito gli ultimi rapporti 599 o 5NN, e li usa per il Pile Up. Spento: niente frecce, niente spot 599 e niente analisi dei 599", "599 function: on, CWKey marks with the red (1, last) and orange (2, previous) arrows where it heard the last 599 or 5NN reports, and uses them for Pile Up. Off: no arrows, no 599 spots and no 599 analysis", "Función 599: activada, CWKey marca con las flechas roja (1, último) y naranja (2, penúltimo) dónde ha oído los últimos reportes 599 o 5NN, y los usa para Pile Up. Desactivada: sin flechas, sin spots 599 y sin análisis 599", "Fonction 599 : activée, CWKey marque avec les flèches rouge (1, dernier) et orange (2, avant-dernier) où il a entendu les derniers reports 599 ou 5NN, et les utilise pour Pile Up. Désactivée : pas de flèches, pas de spots 599 et pas d'analyse des 599", "Функция 599: включена — CWKey отмечает красной (1, последний) и оранжевой (2, предпоследний) стрелками, где он слышал последние рапорты 599 или 5NN, и использует их для Pile Up. Выключена: без стрелок, без спотов 599 и без анализа 599", "599-Funktion: an, markiert CWKey mit dem roten (1, letztes) und orangen (2, vorletztes) Pfeil, wo es die letzten 599- oder 5NN-Rapporte gehört hat, und nutzt sie für Pile Up. Aus: keine Pfeile, keine 599-Spots und keine 599-Auswertung")));
            _b599.Click += (_, _) =>
            {
                _s.Show599 = _b599.IsChecked == true; _dirty = true;
                if (!_s.Show599) { _reports.Clear(); Show599(); }
            };
            _pileBtn = new ToggleButton { Content = "Pile Up", Padding = new Thickness(6, 1), FontSize = 11 };
            ToolTip.SetTip(_pileBtn, Lang.T("Pile Up: clic per accenderlo o spegnerlo. Acceso, sotto la striscia dello skimmer vedi dove sono passati il penultimo e l'ultimo (i 599), se si sale o si scende, di quanto, e la frequenza probabile del prossimo", "Pile Up: click to turn it on or off. On, below the skimmer strip you see where the previous and the last station got through (the 599s), whether it moves up or down, by how much, and the likely next frequency", "Pile Up: clic para activarlo o desactivarlo. Activado, bajo la franja del skimmer ves dónde pasaron la penúltima y la última estación (los 599), si sube o baja, cuánto, y la próxima frecuencia probable", "Pile Up : clic pour l'activer ou le désactiver. Activé, sous la bande du skimmer vous voyez où sont passées l'avant-dernière et la dernière station (les 599), s'il monte ou descend, de combien, et la prochaine fréquence probable", "Pile Up: щелчок включает или выключает. Когда включено, под полосой скиммера видно, где прошли предпоследняя и последняя станции (599), вверх или вниз он идёт, на сколько, и вероятную следующую частоту", "Pile Up: Klick schaltet ein oder aus. Eingeschaltet siehst du unter dem Skimmer-Streifen, wo die vorletzte und die letzte Station durchkamen (die 599), ob er nach oben oder unten wandert, um wie viel, und die wahrscheinlich nächste Frequenz"));
            // Pile Up acceso: rosso fisso (non blu)
            foreach (var k in new[] { "ToggleButtonBackgroundChecked", "ToggleButtonBackgroundCheckedPointerOver", "ToggleButtonBackgroundCheckedPressed" })
                _pileBtn.Resources[k] = PileRed;
            _pileBtn.Click += (_, _) => { _pileManual = _pileBtn.IsChecked == true; UpdatePileLook(); Update599Info(); FlexPileSplit(PileActive); };
            // DX Alert: il tasto lampeggia giallo da quando lo skimmer decodifica il DX
            new DispatcherTimer(TimeSpan.FromMilliseconds(500), DispatcherPriority.Background, (_, _) =>
            {
                bool blink = _pileManual == null && PileAuto;
                _huntBlink = DxHeard && !_huntBlink;
                UpdateHuntLook();
                // solo il nominativo nella colonna lampeggia; il testo decodificato resta fermo
                foreach (var row in _rows) if (row.IsDx) row.CallBrush = _huntBlink ? Brushes.White : DxOrange;
                UpdateCards();
            }).Start();

            var top = new DockPanel { Margin = new Thickness(6, 4, 6, 2) };
            var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 3 };
            // Hunt DX: il nominativo da cercare; giallo quando è impostato, lampeggia da quando lo skimmer lo decodifica
            _hunt = new Button { Content = "DX Alert", Padding = new Thickness(6, 1), FontSize = 11 };
            ToolTip.SetTip(_hunt, Lang.T("DX Alert: clic e scrivi il nominativo del DX che cerchi. Il tasto diventa giallo; quando lo skimmer lo decodifica, in qualunque punto del panorama, il tasto e il suo nominativo nella colonna lampeggiano. Con Pile Up acceso la riga sotto la striscia segue lui", "DX Alert: click and type the callsign of the DX you are looking for. The button turns yellow; when the skimmer decodes it anywhere in the panorama, the button and its callsign in the column blink. With Pile Up on, the line below the strip follows it", "DX Alert: haz clic y escribe el indicativo del DX que buscas. El botón se pone amarillo; cuando el skimmer lo decodifica en cualquier punto del panorama, el botón y su indicativo en la columna parpadean. Con Pile Up activado, la línea bajo la franja lo sigue", "DX Alert : cliquez et tapez l'indicatif du DX que vous cherchez. Le bouton devient jaune ; quand le skimmer le décode n'importe où dans le panorama, le bouton et son indicatif dans la colonne clignotent. Avec Pile Up activé, la ligne sous la bande le suit", "DX Alert: щёлкните и введите позывной нужного DX. Кнопка станет жёлтой; когда скиммер декодирует его в любом месте панорамы, кнопка и его позывной в колонке мигают. При включённом Pile Up строка под полосой следит за ним", "DX Alert: klicken und das Rufzeichen des gesuchten DX eingeben. Die Taste wird gelb; wenn der Skimmer es irgendwo im Panorama dekodiert, blinken die Taste und sein Rufzeichen in der Spalte. Mit Pile Up an folgt ihm die Zeile unter dem Streifen"));
            _hunt.Click += async (_, _) =>
            {
                var hw = new HuntWindow(_dx) { Topmost = Topmost };
                if (!await hw.ShowDialog<bool>(this)) return;
                _dx = hw.Call; _dxSeen = default; _dxHz = 0;
                UpdateHuntLook(); Update599Info(); UpdateSkimmer();
            };
            right.Children.AddRange(new Control[] { _update, BuildAutoButton(), _tabDecode, _tabSkim, _tabMacro, _opacity, _pin, credits, gear });
            DockPanel.SetDock(right, Dock.Right);
            top.Children.Add(right);
            var left = new DockPanel { ClipToBounds = true };
            DockPanel.SetDock(_link, Dock.Left);
            DockPanel.SetDock(_dot, Dock.Left);
            // la frequenza ha la precedenza: velocità e S/N si accorciano se manca spazio
            DockPanel.SetDock(_status, Dock.Left);
            // XIT con le freccette sopra e sotto il valore: ▲ +10 Hz, ▼ −10 Hz (come la rotella); la targhetta non si sposta
            _xit.Padding = new Thickness(5, 7);
            var xitBox = WithArrows(_xit, st =>
            {
                _s.XitHz = Math.Clamp(_s.XitHz + st * 10, -AppSettings.MaxXitHz, AppSettings.MaxXitHz);
                ApplyXit();
            }, HorizontalAlignment.Right, new Thickness(0, 0, 4, 0), XitWheel);
            DockPanel.SetDock(xitBox, Dock.Left);
            xitBox.Margin = new Thickness(6, 0, 0, 0);
            xitBox.VerticalAlignment = VerticalAlignment.Center;
            xitBox.IsVisible = !HfSunSdr.Brand.OnlyIcom;
            _rxInfo.TextTrimming = TextTrimming.CharacterEllipsis;
            // in alto a sinistra: frequenza e modo, poi lo split di trasmissione, poi velocità e S/N
            var ledRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 1, 0, 0), Children = { _led, _ledText } };
            var linkBox = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0), Children = { _link, ledRow, _radioName } };
            _link.Margin = new Thickness(0);

            if (HfSunSdr.Brand.OnlyIcom)
            {
                linkBox.Children.Insert(2, _catStatus);
                linkBox.Children.Insert(3, _iqStatus);
            }
            if (HfSunSdr.Brand.OnlyIcom)
            {
                ledRow.IsVisible = false;
                linkBox.Children.Remove(_radioName);
                linkBox.Children.Insert(0, _icomModelBadge);
                _link.HorizontalAlignment = HorizontalAlignment.Stretch;
                _link.HorizontalContentAlignment = HorizontalAlignment.Left;
                linkBox.HorizontalAlignment = HorizontalAlignment.Left;
                linkBox.Spacing = 0;
                _catStatus.HorizontalAlignment = HorizontalAlignment.Left;
                _iqStatus.HorizontalAlignment = HorizontalAlignment.Left;
                _catStatus.FontSize = _radioName.FontSize;
                _iqStatus.FontSize = _radioName.FontSize;
                _catStatus.FontWeight = FontWeight.Normal;
                _iqStatus.FontWeight = FontWeight.Normal;
                _radioName.HorizontalAlignment = HorizontalAlignment.Left;
                _radioName.TextAlignment = TextAlignment.Left;
            }
            SetLed(false, "");
            // frequenza e modo, sotto (solo con lo split) la frequenza di trasmissione e lo scarto
            var freqBox = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Children = { _status, _txInfo } };
            _status.VerticalAlignment = VerticalAlignment.Top;

            if (HfSunSdr.Brand.OnlyIcom)
            {
                _status.FontSize = 16;
                _status.FontWeight = FontWeight.Bold;
                _txInfo.FontSize = 16;
                _txInfo.FontWeight = FontWeight.Bold;
                _txInfo.Foreground = new SolidColorBrush(Color.FromRgb(255, 119, 119));
            }
            if (HfSunSdr.Brand.OnlyIcom)
            {
                freqBox.Children.Clear();

                var mainFreq = new StackPanel
                {
                    Width = 116,
                    Children = {
                        _mainFreqLabel, _mainFreqValue,
                        new StackPanel {
                            Orientation = Orientation.Horizontal,
                            HorizontalAlignment = HorizontalAlignment.Center,
                            Spacing = 6,
                            Children = { _mainModeFilter, _mainFil }
                        }
                    }
                };

                var subFreq = new StackPanel
                {
                    Width = 116,
                    Children = {
                        _subFreqLabel, _subFreqValue,
                        new StackPanel {
                            Orientation = Orientation.Horizontal,
                            HorizontalAlignment = HorizontalAlignment.Center,
                            Spacing = 6,
                            Children = { _subModeFilter, _subFil }
                        }
                    }
                };

                _mainFreqValue.Cursor = new Cursor(StandardCursorType.Hand);
                _subFreqValue.Cursor = new Cursor(StandardCursorType.Hand);

                ToolTip.SetTip(_mainFreqValue, "Click to select MAIN");
                ToolTip.SetTip(_subFreqValue, "Click to select SUB");

                long wheelGeneration = 0;
                long wheelDelta = 0;
                bool wheelSub = false;

                static long DigitWheelStep(
                    TextBlock field, PointerWheelEventArgs e)
                {
                    string text = field.Text ?? "";
                    int point = text.IndexOf('.');

                    if (point < 1 || point != text.Length - 3)
                        return 10;

                    double x = e.GetPosition(field).X -
                        field.Padding.Left;

                    for (int i = 0; i < text.Length; i++)
                    {
                        if (!char.IsAsciiDigit(text[i]))
                            continue;

                        foreach (var rect in
                            field.TextLayout.HitTestTextRange(i, 1))
                        {
                            if (x < rect.Left || x >= rect.Right)
                                continue;

                            long digitStep = 10;

                            for (int j = i + 1; j < text.Length; j++)
                            {
                                if (char.IsAsciiDigit(text[j]))
                                    digitStep *= 10;
                            }

                            return digitStep;
                        }
                    }

                    return 10;
                }

                async System.Threading.Tasks.Task WheelTuneAsync(
                    bool sub, PointerWheelEventArgs e)
                {
                    e.Handled = true;

                    if (e.Delta.Y == 0)
                        return;

                    if (_engine.Tci is not IcomClient radio ||
                        !radio.CatOnline || !radio.Ready ||
                        radio.Trx || radio.XfcBusy)
                    {
                        wheelGeneration++;
                        wheelDelta = 0;
                        return;
                    }

                    long step =
                        (e.KeyModifiers & KeyModifiers.Control) != 0 ? 1000 :
                        (e.KeyModifiers & KeyModifiers.Shift) != 0 ? 100 :
                        DigitWheelStep(
                            sub ? _subFreqValue : _mainFreqValue, e);

                    long delta = e.Delta.Y > 0 ? step : -step;

                    if (wheelSub != sub)
                        wheelDelta = 0;

                    wheelSub = sub;
                    wheelDelta = Math.Clamp(wheelDelta + delta, -60000000L, 60000000L);

                    long generation = ++wheelGeneration;
                    bool split = radio.Split;
                    bool? selected = radio.SubSelected;
                    bool subIq = radio.SubIqActive;
                    long originalHz = sub ? radio.SubRxHz : radio.FreqA;

                    await System.Threading.Tasks.Task.Delay(200);

                    if (generation != wheelGeneration)
                        return;

                    long change = wheelDelta;
                    wheelDelta = 0;

                    if (!ReferenceEquals(_engine.Tci, radio) ||
                        !radio.CatOnline || radio.Trx ||
                        radio.XfcBusy || radio.Split != split ||
                        radio.SubSelected != selected ||
                        radio.SubIqActive != subIq ||
                        originalHz != (sub ? radio.SubRxHz : radio.FreqA))
                        return;

                    if (change == 0)
                        return;

                    if (_cq.Active && !sub &&
                        Math.Abs(originalHz + change - _cqFreq) > 100)
                        _cq.Stop(CqRepeat.StopReason.Tuned);

                    if (!await radio.TuneWheelAsync(sub, change))
                    {
                        Flash("Wheel tuning blocked", 2, error: true);
                        return;
                    }

                    _afcHold = DateTime.UtcNow.AddSeconds(2);
                }

                _mainFreqValue.PointerWheelChanged += async (_, e) =>
                    await WheelTuneAsync(false, e);

                _subFreqValue.PointerWheelChanged += async (_, e) =>
                    await WheelTuneAsync(true, e);

                ToolTip.SetTip(_mainFreqValue,
                    "Click: select MAIN | Wheel over digit | Shift: 100 Hz | Ctrl: 1 kHz");

                ToolTip.SetTip(_subFreqValue,
                    "Click: select SUB | Wheel over digit | Shift: 100 Hz | Ctrl: 1 kHz");

                _mainFreqValue.PointerPressed += async (_, e) =>
                {
                    if (!e.GetCurrentPoint(_mainFreqValue).Properties.IsLeftButtonPressed)
                        return;

                    e.Handled = true;

                    if (_engine.Tci is IcomClient radio &&
                        await radio.SelectBandAsync(false))
                        return;

                    Flash("MAIN selection blocked", 3, error: true);
                };

                _subFreqValue.PointerPressed += async (_, e) =>
                {
                    if (!e.GetCurrentPoint(_subFreqValue).Properties.IsLeftButtonPressed)
                        return;

                    e.Handled = true;

                    if (_engine.Tci is IcomClient radio &&
                        await radio.SelectBandAsync(true))
                        return;

                    Flash("SUB selection blocked", 3, error: true);
                };

                void AttachModeFilMenu(TextBlock target, bool sub, bool isFilter)
                {
                    target.Cursor = new Cursor(StandardCursorType.Hand);

                    var menu = new ContextMenu();
                    var items = new List<MenuItem>();

                    void AddItem(string label, byte? mode, byte? data, byte? fil)
                    {
                        var item = new MenuItem { Header = label };

                        item.Click += async (_, _) =>
                        {
                            if (_engine.Tci is IcomClient radio &&
                                await radio.SetBandModeFilterAsync(
                                    sub, mode, data, fil))
                                return;

                            Flash("Mode / FIL change blocked", 3, error: true);
                        };

                        items.Add(item);
                    }

                    if (isFilter)
                    {
                        AddItem("FIL1", null, null, 1);
                        AddItem("FIL2", null, null, 2);
                        AddItem("FIL3", null, null, 3);
                    }
                    else
                    {
                        AddItem("CW",    0x03, 0, null);
                        AddItem("CW-R",  0x07, 0, null);
                        AddItem("USB",   0x01, 0, null);
                        AddItem("LSB",   0x00, 0, null);
                        AddItem("AM",    0x02, 0, null);
                        AddItem("FM",    0x05, 0, null);
                        AddItem("RTTY",  0x04, 0, null);
                        AddItem("USB-D1", 0x01, 1, null);
                        AddItem("LSB-D1", 0x00, 1, null);
                    }

                    menu.ItemsSource = items;
                    target.ContextMenu = menu;

                    target.PointerPressed += (_, e) =>
                    {
                        if (!e.GetCurrentPoint(target).Properties.IsLeftButtonPressed)
                            return;

                        if (string.IsNullOrWhiteSpace(target.Text))
                            return;

                        e.Handled = true;
                        menu.Open(target);
                    };
                }

                AttachModeFilMenu(_mainModeFilter, false, false);
                AttachModeFilMenu(_mainFil, false, true);
                AttachModeFilMenu(_subModeFilter, true, false);
                AttachModeFilMenu(_subFil, true, true);

                var freqRow = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 8,
                    Children = { mainFreq, subFreq }
                };

                _status.FontSize = 10;
                _status.FontWeight = FontWeight.Normal;
                _status.MaxWidth = 240;

                freqBox.Children.Add(freqRow);
                freqBox.Children.Add(_status);
            }

            DockPanel.SetDock(freqBox, Dock.Left);
            DockPanel.SetDock(_split, Dock.Left);
            DockPanel.SetDock(_xfcButton, Dock.Left);
            DockPanel.SetDock(_dualWatch, Dock.Left);
            DockPanel.SetDock(_iqSelect, Dock.Left);
            left.Children.AddRange(new Control[] { linkBox, _dot, freqBox, xitBox, _split, _xfcButton, _dualWatch, _iqSelect, _rxInfo });
            top.Children.Add(left);

            // ---- decodifica
            // testo: definitivo in bianco, provvisorio (ultimi 2 s di DeepCW) in grigio subito dopo
            _rx = HfSunSdr.Brand.OnlyIcom
                ? new TextBlock()
                : new SelectableTextBlock();

            _rx.TextWrapping = TextWrapping.Wrap;
            _rx.FontFamily = Mono;
            _rx.FontSize = 15;
            _rx.Padding = new Thickness(6, 4);
            _rx.Foreground = Brushes.White;

            if (HfSunSdr.Brand.OnlyIcom)
            {
                var copyDecode = new MenuItem
                {
                    Header = "Copy decode history"
                };

                copyDecode.Click += async (_, _) =>
                {
                    if (TopLevel.GetTopLevel(_rx)?.Clipboard is { } clipboard)
                        await clipboard.SetTextAsync(
                            _rxText.ToString() + (_rxPending.Text ?? ""));
                };

                _rx.ContextMenu = new ContextMenu
                {
                    ItemsSource = new[] { copyDecode }
                };
            }
            _rx.Inlines!.Add(_rxPending);
            if (HfSunSdr.Brand.OnlyIcom)
            {
                _rx.AddHandler(
                    Avalonia.Input.InputElement.PointerPressedEvent,
                    (_, e) =>
                    {
                        if (!e.GetCurrentPoint(_rx).Properties.IsLeftButtonPressed ||
                            (e.KeyModifiers & KeyModifiers.Control) != 0)
                            return;

                        PickCall(e.GetPosition(_rx));
                        e.Handled = true;
                    },
                    Avalonia.Interactivity.RoutingStrategies.Tunnel);
            }
            else
                _rx.Tapped += (_, _) => PickScpCall();
            // doppio clic su una parola: se cty.dat la riconosce come nominativo va nella casella in basso (e a Log4OM)
            if (!HfSunSdr.Brand.OnlyIcom)
                _rx.DoubleTapped += (_, e) => PickCall(e.GetPosition(_rx));
            ToolTip.SetTip(_rx, Lang.T("Doppio clic su un nominativo: se è valido (prefisso in cty.dat) va nella casella del nominativo e in Log4OM", "Double-click a callsign: if valid (prefix in cty.dat) it goes to the callsign box and to Log4OM", "Doble clic en un indicativo: si es válido (prefijo en cty.dat) va a la casilla del indicativo y a Log4OM", "Double-clic sur un indicatif : s'il est valide (préfixe dans cty.dat) il va dans la case de l'indicatif et dans Log4OM", "Двойной щелчок по позывному: если он верный (префикс есть в cty.dat), он идёт в поле позывного и в Log4OM", "Doppelklick auf ein Rufzeichen: wenn gültig (Präfix in cty.dat), kommt es ins Rufzeichenfeld und zu Log4OM"));
            _rxScroll = new ScrollViewer { Content = _rx, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
            _level = new ProgressBar { Height = 3, MinHeight = 3, Minimum = 0, Maximum = 1, Margin = new Thickness(0, 1, 0, 0) };
            _wf.PitchHz = s.PitchHz;
            _wf.Intensity = s.Intensity;
            _wf.Seconds = s.WaterfallSeconds;
            _wf.White = s.WaterfallWhite;
            _white.Value = s.WaterfallWhite;
            _wf.ViewChanged += () => { _s.WaterfallSeconds = _wf.Seconds; _s.Intensity = _wf.Intensity; _s.WaterfallWhite = _wf.White; _white.Value = _wf.White; _dirty = true; };
            _white.PropertyChanged += (_, e) =>
            {
                if (e.Property != RangeBase.ValueProperty || Math.Abs(_white.Value - _wf.White) < 0.5) return;
                _wf.White = Math.Round(_white.Value); _s.WaterfallWhite = _wf.White; _dirty = true; _wf.InvalidateVisual();
            };
            ToolTip.SetTip(_white, Lang.T("Bianco dei segnali forti nella cascata: a sinistra i picchi restano verdi e non abbagliano, a destra arrivano al bianco (anche Maiusc + rotella sulla cascata)", "White of strong signals in the waterfall: to the left peaks stay green and do not dazzle, to the right they reach white (also Shift + wheel on the waterfall)", "Blanco de las señales fuertes en la cascada: hacia la izquierda los picos se quedan verdes y no deslumbran, hacia la derecha llegan al blanco (también Mayús + rueda sobre la cascada)", "Blanc des signaux forts dans la cascade : vers la gauche les pics restent verts et n'éblouissent pas, vers la droite ils atteignent le blanc (aussi Maj + molette sur la cascade)", "Белый у сильных сигналов на водопаде: влево пики остаются зелёными и не слепят, вправо доходят до белого (также Shift + колесо на водопаде)", "Weiß starker Signale im Wasserfall: nach links bleiben Spitzen grün und blenden nicht, nach rechts werden sie weiß (auch Umschalt + Mausrad auf dem Wasserfall)"));
            _wf.FrequencyClicked += async hz =>
            {
                if (SubIqGuard) return;
                var t = _engine.Tci;
                if (t != null && t.Ready && t.IsCw && !t.Trx)
                {
                    // un clic su una traccia: la radio si sposta e il segnale cade sul pitch
                    double off = hz - _engine.Receiver.PitchHz;
                    _engine.Receiver.SetPitch(_engine.Receiver.PitchHz);
                    if (SubIqGuard) return; SelfQsy(); await t.SetFreqAAsync(t.FreqA + (long)Math.Round(t.IsCwLower ? -off : off));
                    _afcHold = DateTime.UtcNow.AddSeconds(2);
                    return;
                }
                // senza radio: si decodifica quel segnale (il pitch non si tocca più per 20 s)
                _s.PitchHz = Math.Clamp(hz, 200, 1500);
                _engine.Receiver.SetPitch(_s.PitchHz);
                _wf.PitchHz = _s.PitchHz;
                _manualPitchUntil = DateTime.UtcNow.AddSeconds(20);
            };
            ToolTip.SetTip(_wf, Lang.T("Clic su una traccia: la radio va su quel segnale e lo mette sul pitch. Rotella: velocità della cascata; Ctrl + rotella: intensità; Maiusc + rotella: bianco dei segnali forti. Il bordo sotto la cascata si trascina per allargarla. Le lettere compaiono sotto i segni che le hanno prodotte (grigie finché non sono sicure)", "Click a trace: the radio goes to that signal and puts it on the pitch. Wheel: waterfall speed; Ctrl + wheel: intensity; Shift + wheel: white of strong signals. Drag the edge below the waterfall to enlarge it. Letters appear under the marks that produced them (grey until they are certain)", "Clic en una traza: la radio va a esa señal y la pone en el tono. Rueda: velocidad de la cascada; Ctrl + rueda: intensidad; Mayús + rueda: blanco de las señales fuertes. Arrastra el borde bajo la cascada para agrandarla. Las letras aparecen bajo las marcas que las produjeron (grises hasta que son seguras)", "Clic sur une trace : la radio va sur ce signal et le met sur la tonalité. Molette : vitesse de la cascade ; Ctrl + molette : intensité ; Maj + molette : blanc des signaux forts. Tirez le bord sous la cascade pour l'agrandir. Les lettres apparaissent sous les traits qui les ont produites (grises tant qu'elles ne sont pas sûres)", "Щелчок по следу: трансивер переходит на этот сигнал и ставит его на тон. Колесо: скорость водопада; Ctrl + колесо: яркость; Shift + колесо: белый у сильных сигналов. Потяните край под водопадом, чтобы увеличить его. Буквы появляются под знаками, из которых они получены (серые, пока не уверены)", "Klick auf eine Spur: das Funkgerät geht auf dieses Signal und legt es auf die Tonhöhe. Mausrad: Wasserfall-Geschwindigkeit; Strg + Mausrad: Helligkeit; Umschalt + Mausrad: Weiß starker Signale. Den Rand unter dem Wasserfall ziehen, um ihn zu vergrößern. Buchstaben erscheinen unter den Zeichen, aus denen sie entstanden (grau, solange sie unsicher sind)"));
            var clear = new Button { Content = Lang.T("✕ Pulisci", "✕ Clear", "✕ Borrar", "✕ Effacer", "✕ Очистить", "✕ Löschen"), Padding = new Thickness(6, 0), FontSize = 10, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 2, 2, 0) };
            ToolTip.SetTip(clear, Lang.T("Pulisce lo schermo di decodifica: testo e lettere sotto la cascata (Ctrl + Canc)", "Clears the decode screen: text and letters under the waterfall (Ctrl + Del)", "Borra la pantalla de decodificación: texto y letras bajo la cascada (Ctrl + Supr)", "Efface l'écran de décodage : texte et lettres sous la cascade (Ctrl + Suppr)", "Очищает экран декодера: текст и буквы под водопадом (Ctrl + Del)", "Löscht die Dekodieranzeige: Text und Buchstaben unter dem Wasserfall (Strg + Entf)"));
            clear.Click += (_, _) => ClearDecode();
            _afc = new ToggleButton { Content = "AFC", IsChecked = s.AutoCenter, Padding = new Thickness(6, 0), FontSize = 10, Opacity = 0.8 };
            ToolTip.SetTip(_afc, Lang.T("Autocentratura: la radio segue il segnale decodificato e lo tiene sul pitch", "Auto-centering: the radio follows the decoded signal and keeps it on the pitch", "Centrado automático: la radio sigue la señal decodificada y la mantiene en el tono", "Centrage automatique : la radio suit le signal décodé et le garde sur la tonalité", "Автоподстройка: трансивер следит за декодируемым сигналом и держит его на тоне", "Automatisch zentrieren: das Funkgerät folgt dem dekodierten Signal und hält es auf der Tonhöhe"));
            _afc.Click += (_, _) => { _s.AutoCenter = _afc.IsChecked == true; _dirty = true; };
            _cluster = new ToggleButton { Content = "Cluster", IsChecked = s.ClusterOn, Padding = new Thickness(6, 0), FontSize = 10, Opacity = 0.8, Foreground = ClusterTextBrush };
            ToolTip.SetTip(_cluster, Lang.T("Cluster sì / no: nominativi del DX cluster (via Log4OM) sulla cascata in azzurro ◆, accanto a quelli decodificati in verde. Indirizzo e porta in ⚙", "Cluster on / off: DX cluster callsigns (via Log4OM) on the waterfall in light blue ◆, next to the decoded ones in green. Address and port in ⚙", "Cluster activado / desactivado: indicativos del DX cluster (vía Log4OM) en la cascada en azul claro ◆, junto a los decodificados en verde. Dirección y puerto en ⚙", "Cluster activé / désactivé : indicatifs du DX cluster (via Log4OM) sur la cascade en bleu clair ◆, à côté des décodés en vert. Adresse et port dans ⚙", "Кластер вкл/выкл: позывные DX-кластера (через Log4OM) на водопаде голубым ◆ рядом с декодированными зелёными. Адрес и порт в ⚙", "Cluster an / aus: Rufzeichen aus dem DX-Cluster (über Log4OM) auf dem Wasserfall in Hellblau ◆, neben den dekodierten in Grün. Adresse und Port in ⚙"));
            _cluster.Click += (_, _) => { _s.ClusterOn = _cluster.IsChecked == true; _dirty = true; _engine.StartCluster(); UpdateLabels(); };
            var rec = new Button { Content = "● Rec", Padding = new Thickness(6, 0), FontSize = 10, Opacity = 0.8, Foreground = Brushes.IndianRed };
            ToolTip.SetTip(rec, Lang.T($"Salva l'ultimo minuto di audio in un file WAV (Documenti › {HfSunSdr.Brand.DocsFolder}): mandalo se qualcosa non decodifica bene", $"Saves the last minute of audio to a WAV file (Documents › {HfSunSdr.Brand.DocsFolder}): send it if something does not decode well", $"Guarda el último minuto de audio en un archivo WAV (Documentos › {HfSunSdr.Brand.DocsFolder}): envíalo si algo no se decodifica bien", $"Enregistre la dernière minute d'audio dans un fichier WAV (Documents › {HfSunSdr.Brand.DocsFolder}) : envoyez-le si quelque chose se décode mal", $"Сохраняет последнюю минуту звука в WAV-файл (Документы › {HfSunSdr.Brand.DocsFolder}): пришлите его, если что-то плохо декодируется", $"Speichert die letzte Minute Audio in eine WAV-Datei (Dokumente › {HfSunSdr.Brand.DocsFolder}): schick sie, wenn etwas schlecht dekodiert wird"));
            rec.Click += (_, _) => SaveRecording();
            var tools = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 3, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 2, 2, 0) };
            clear.Margin = new Thickness(0);
            var whiteLabel = new TextBlock { Text = "☀", FontSize = 11, Foreground = Brushes.Gray, VerticalAlignment = VerticalAlignment.Center };
            if (HfSunSdr.Brand.OnlyIcom)
                _cluster.IsVisible = false;

            tools.Children.AddRange(new Control[] { whiteLabel, _white, _cluster, _afc, rec, clear });
            // DX Alert, Pile Up e Contest stanno nella riga sotto la barra (a sinistra), sia in Decodifica sia in Skimmer
            foreach (var mb in new TemplatedControl[] { _hunt, _pileBtn, _contest, _b599 }) mb.FontSize = 10;
            _modeBox.Children.AddRange(new Control[] { _hunt, _pileBtn, _contest, _b599 });
            _modeHostDecode.Children.Add(_modeBox);
            // cascata | bordo da trascinare | livello | testo
            var dp = new Grid { RowDefinitions = new RowDefinitions($"{s.WaterfallHeight.ToString(CultureInfo.InvariantCulture)},5,Auto,*") };
            var split = new GridSplitter { ResizeDirection = GridResizeDirection.Rows, Background = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)), MinHeight = 5 };
            ToolTip.SetTip(split, Lang.T("Trascina per allargare o stringere la cascata", "Drag to enlarge or shrink the waterfall", "Arrastra para agrandar o reducir la cascada", "Tirez pour agrandir ou réduire la cascade", "Потяните, чтобы увеличить или уменьшить водопад", "Ziehen, um den Wasserfall zu vergrößern oder zu verkleinern"));
            Grid.SetRow(_wf, 0); Grid.SetRow(split, 1); Grid.SetRow(_level, 2);
            dp.Children.Add(_wf);
            dp.Children.Add(split);
            dp.Children.Add(_level);
            dp.RowDefinitions[0].MinHeight = 60;
            dp.RowDefinitions[3].MinHeight = 40;
            split.DragCompleted += (_, _) => { _s.WaterfallHeight = Math.Round(dp.RowDefinitions[0].ActualHeight); _dirty = true; };
            // pulsanti su un rigo loro, sopra il testo: non lo coprono più
            var rxGrid = new Grid { RowDefinitions = new RowDefinitions("Auto,*"), ColumnDefinitions = new ColumnDefinitions("*,Auto") };
            Grid.SetRow(tools, 0); Grid.SetRow(_rxScroll, 1);
            _modeHostDecode.Margin = new Thickness(2, 2, 0, 1);
            Grid.SetRow(_modeHostDecode, 0);
            rxGrid.Children.Add(_modeHostDecode);
            tools.Margin = new Thickness(0, 2, 2, 1);
            rxGrid.Children.Add(tools);
            rxGrid.Children.Add(_rxScroll);
            // modalità AUTO: riquadro con i passi del QSO a destra del testo
            var autoCard = BuildAutoCard();
            Grid.SetRow(autoCard, 1); Grid.SetColumn(autoCard, 1);
            rxGrid.Children.Add(autoCard);
            Grid.SetColumnSpan(_modeHostDecode, 2); Grid.SetColumnSpan(tools, 2);
            Grid.SetRow(rxGrid, 3);
            dp.Children.Add(rxGrid);
            _decodePanel = dp;

            // ---- skimmer
            var list = _skimList = new ListBox { ItemsSource = _rows, FontFamily = Mono, FontSize = 12, Background = Brushes.Transparent };
            list.ItemTemplate = new FuncDataTemplate<SkimmerRow>((r, _) =>
            {
                var g = new Grid { ColumnDefinitions = new ColumnDefinitions("20,70,76,40,26,24,*") };
                g.Children.Add(Cell("Mark1", 0, BandStrip.LastBrush));
                g.Children.Add(Cell("Mark2", 0, BandStrip.PrevBrush));
                g.Children.Add(Cell("Freq", 1, Brushes.LightSkyBlue));
                var call = Cell(HfSunSdr.Brand.OnlyIcom ? "DisplayCall" : "Call", 2, Brushes.Gold);
                call.FontWeight = FontWeight.Bold;
                call.Bind(TextBlock.ForegroundProperty, new Binding("CallBrush"));
                g.Children.Add(call);
                var pfx = Cell("Pfx", 3, Brushes.LightGray);
                pfx.Bind(ToolTip.TipProperty, new Binding("Country"));
                g.Children.Add(pfx);
                var cq = Cell("Cq", 4, Brushes.Black);
                cq.Bind(TextBlock.BackgroundProperty, new Binding("CqBack"));
                cq.FontWeight = FontWeight.Bold;
                cq.HorizontalAlignment = HorizontalAlignment.Left;
                cq.Bind(IsVisibleProperty, new Binding("Cq") { Converter = Avalonia.Data.Converters.StringConverters.IsNotNullOrEmpty });
                g.Children.Add(cq);
                g.Children.Add(Cell("Wpm", 5, Brushes.Gray));
                var decoded = Cell("Text", 6, _textBrush);

                if (HfSunSdr.Brand.OnlyIcom)
                {
                    call.Tapped += (_, ev) =>
                    {
                        if (g.DataContext is not SkimmerRow row ||
                            SubIqGuard)
                            return;

                        // Confirmed callsign: keep the existing ICOM capture.
                        if (!string.IsNullOrWhiteSpace(row.Call) &&
                            _engine.Tci is IcomClient radio &&
                            radio.SupportsSubIq)
                        {
                            ev.Handled = true;

                            CaptureIcomSkimmerFields(
                                row, radio, call: row.Call);

                            Flash($"CALL: {row.Call}", 3);
                            return;
                        }

                        // Provisional callsign: copy only to the editable CALL field.
                        if (string.IsNullOrWhiteSpace(row.Call) &&
                            !string.IsNullOrWhiteSpace(row.DisplayCall))
                        {
                            ev.Handled = true;
                            _call.Text = row.DisplayCall.Trim().ToUpperInvariant();
                            Flash($"CALL? {_call.Text}", 3);
                        }
                    };

                    decoded.Tapped += (_, ev) =>
                    {
                        if (_engine.Tci is IcomClient radio &&
                            radio.SupportsSubIq &&
                            g.DataContext is SkimmerRow row &&
                            !SubIqGuard)
                        {
                            ev.Handled = true;

                            CaptureIcomSkimmerWord(
                                row, radio, decoded,
                                ev.GetPosition(decoded));
                        }
                    };

                    call.DoubleTapped += (_, ev) =>
                    {
                        ev.Handled = true;
                        if (g.DataContext is SkimmerRow row &&
                            !string.IsNullOrWhiteSpace(row.Call) &&
                            !SubIqGuard)
                        {
                            if (_engine.Tci is IcomClient radio &&
                                radio.SupportsSubIq)
                            {
                                CaptureIcomSkimmerFields(
                                    row, radio, call: row.Call);

                                OpenFromSkimmer(row);
                            }
                            else
                            {
                                _call.Text = row.Call;
                                Flash($"CALL: {row.Call}", 3);
                            }
                        }
                    };

                    decoded.DoubleTapped += (_, ev) =>
                    {
                        ev.Handled = true;
                        if (SubIqGuard) return;
                        if (g.DataContext is not SkimmerRow row) return;

                        if (_engine.Tci is IcomClient captureRadio &&
                            captureRadio.SupportsSubIq)
                        {
                            CaptureIcomSkimmerWord(
                                row, captureRadio, decoded,
                                ev.GetPosition(decoded));

                            OpenFromSkimmer(row);
                            return;
                        }

                        bool matchingQso =
                            !string.IsNullOrWhiteSpace(_call.Text) &&
                            (string.Equals(row.Call, _call.Text.Trim(),
                                StringComparison.OrdinalIgnoreCase) ||
                             (_engine.Tci is IcomClient selectedRadio &&
                              selectedRadio.SupportsSubIq &&
                              selectedRadio.Ready && selectedRadio.CatOnline &&
                              !selectedRadio.SubIqActive &&
                              selectedRadio.FreqA > 0 &&
                              row.FrequencyHz > 0 &&
                              Math.Abs(selectedRadio.FreqA - row.FrequencyHz) <= 60));

                        string text = decoded.Text ?? "";
                        if (text.Length == 0) return;

                        var layout = decoded.TextLayout;

                        var position = ev.GetPosition(decoded);
                        var point = new Avalonia.Point(
                            position.X - decoded.Padding.Left,
                            position.Y - decoded.Padding.Top);

                        var hit = layout.HitTestPoint(point);

                        if (hit.TextPosition < 0 ||
                            hit.TextPosition > text.Length)
                            return;

                        int i = Math.Clamp(
                            hit.TextPosition, 0, text.Length - 1);

                        static bool InWord(char ch) =>
                            char.IsAsciiLetterOrDigit(ch) || ch == '/';

                        if (!InWord(text[i])) return;

                        int a = i, b = i;
                        while (a > 0 && InWord(text[a - 1])) a--;
                        while (b + 1 < text.Length && InWord(text[b + 1])) b++;

                        bool overWord = layout.HitTestTextRange(
                            a, b - a + 1).Any(box =>
                                point.X >= box.Left &&
                                point.X <= box.Right &&
                                point.Y >= box.Top - 2 &&
                                point.Y <= box.Bottom + 2);

                        if (!overWord) return;

                        string word = text[a..(b + 1)]
                            .Trim('/').ToUpperInvariant();

                        if (NormalizeMyRst(word) is { } report)
                        {
                            if (matchingQso)
                            {
                                _myRstBox.Text = report;
                                Flash($"MYRST: {report}", 3);
                            }
                            return;
                        }

                        if (word.Any(char.IsAsciiDigit))
                        {
                            if (!word.Any(char.IsAsciiLetter))
                                return;

                            string? verifiedCall = null;

                            if (_engine.Cty is { } cty)
                            {
                                var result = cty.Check(word);
                                if (result.Valid)
                                    verifiedCall = result.Call;
                            }

                            if (_engine.Tci is IcomClient radio &&
                                radio.SupportsSubIq)
                            {
                                if (verifiedCall == null)
                                    Flash($"CALL: {word} (unverified)", 3);

                                OpenFromSkimmer(
                                    row, openDecode: false,
                                    pickedCall: verifiedCall ?? word);
                            }
                            else if (verifiedCall != null)
                            {
                                _call.Text = verifiedCall;
                                Flash($"CALL: {verifiedCall}", 3);
                            }
                            return;
                        }

                        if (!System.Text.RegularExpressions.Regex.IsMatch(word, "^[A-Z]{2,24}$"))
                            return;

                        const string excluded =
                            " CQ DE TU TNX TKS R RR UR RST NAME IS MY SKIMMER FROM TX RX HW BK K KN SK AR AS GM GA GE GN OM YL XYL QSL QTH QRM QRN QSB QRS QRZ QRL QSY QRT QRP PSE AGN RIG ANT WX FB DX TEST CONTEST UP DOWN SAME HERE FOR AND THE YOU GOOD VERY NICE BEST HPE CU FER BT NNN NN ";

                        if (excluded.Contains(" " + word + " ")) return;

                        if (string.IsNullOrWhiteSpace(_call.Text)) return;

                        if (!matchingQso)
                        {
                            Flash("Select the matching callsign first", 3);
                            return;
                        }

                        _nameBox.Text = word;
                        Flash($"NAME: {word}", 3);
                    };
                }

                g.Children.Add(decoded);
                return g;
            });
            list.DoubleTapped += (_, ev) =>
            {
                if (!ev.Handled && list.SelectedItem is SkimmerRow r)
                    OpenFromSkimmer(r);
            };

            if (HfSunSdr.Brand.OnlyIcom)
                ToolTip.SetTip(list, "IC-7760: single-click CALL, NAME or RST to capture; double-click to tune and open Decode");
            else
            ToolTip.SetTip(list, Lang.T("Doppio clic: la radio va sul segnale e si passa alla decodifica, con il testo che lo skimmer aveva già decodificato", "Double-click: the radio goes to the signal and switches to Decode, with the text the skimmer had already decoded", "Doble clic: la radio va a la señal y pasa a Decodificar, con el texto que el skimmer ya había decodificado", "Double-clic : la radio va sur le signal et passe en Décodage, avec le texte que le skimmer avait déjà décodé", "Двойной щелчок: трансивер переходит на сигнал и включает Декодер с текстом, который скиммер уже декодировал", "Doppelklick: das Funkgerät geht auf das Signal und wechselt zu Dekodieren, mit dem Text, den der Skimmer schon dekodiert hatte"));
            var skimInfo = new TextBlock { Name = "skimInfo", FontSize = 10, Foreground = Brushes.Gray, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0) };
            var skBar = new DockPanel { Margin = new Thickness(0, 0, 0, 2) };
            _skimOn = new ToggleButton { Content = HfSunSdr.Brand.OnlyIcom ? "ON" : "Skimmer ON", IsChecked = true, FontSize = 10, Padding = new Thickness(6, 1) };
            ToolTip.SetTip(_skimOn, Lang.T("Lo skimmer continua a lavorare anche quando passi alla decodifica o alle macro (spot verdi e 599 compresi). Spegnilo qui se non ti serve", "The skimmer keeps working when you switch to Decode or Macros (green spots and 599s included). Turn it off here when you don't need it", "El skimmer sigue funcionando cuando pasas a Decodificar o Macros (spots verdes y 599 incluidos). Apágalo aquí cuando no lo necesites", "Le skimmer continue de fonctionner quand vous passez en Décodage ou Macro (spots verts et 599 compris). Éteignez-le ici quand vous n'en avez pas besoin", "Скиммер продолжает работать, когда вы переходите в Декодер или Макросы (включая зелёные споты и 599). Выключите его здесь, когда он не нужен", "Der Skimmer läuft weiter, wenn du zu Dekodieren oder Makros wechselst (grüne Spots und 599 inklusive). Hier ausschalten, wenn du ihn nicht brauchst"));
            _skimOn.Click += (_, _) => SetSkimmerOn(_skimOn.IsChecked == true);
            DockPanel.SetDock(_skimOn, Dock.Right);
            skBar.Children.Add(_skimOn);
            _onlyNew = new ToggleButton { Content = "New only", IsChecked = s.SkimOnlyNew, FontSize = 10, Padding = new Thickness(6, 1), Margin = new Thickness(0, 0, 3, 0) };
            ToolTip.SetTip(_onlyNew, Lang.T("Mostra solo i nominativi mai collegati e quelli collegati su un'altra banda (niente doppi), secondo il tuo log", "Shows only callsigns never worked and those worked on another band (no dupes), from your log", "Muestra solo los indicativos nunca trabajados y los trabajados en otra banda (sin duplicados), según tu log", "N'affiche que les indicatifs jamais contactés et ceux contactés sur une autre bande (sans doublons), d'après votre log", "Показывает только ещё не сработанные позывные и сработанные на другом диапазоне (без повторов), по вашему журналу", "Zeigt nur nie gearbeitete Rufzeichen und auf anderem Band gearbeitete (keine Dupes), laut deinem Log"));
            _onlyNew.Click += (_, _) => { _s.SkimOnlyNew = _onlyNew.IsChecked == true; _dirty = true; UpdateSkimmer(); };
            _onlyCq = new ToggleButton { Content = "CQ only", IsChecked = s.SkimOnlyCq, FontSize = 10, Padding = new Thickness(6, 1), Margin = new Thickness(0, 0, 3, 0) };
            ToolTip.SetTip(_onlyCq, Lang.T("Mostra solo le stazioni che chiamano CQ (o TEST)", "Shows only stations calling CQ (or TEST)", "Muestra solo las estaciones que llaman CQ (o TEST)", "N'affiche que les stations qui appellent CQ (ou TEST)", "Показывает только станции, дающие CQ (или TEST)", "Zeigt nur Stationen, die CQ (oder TEST) rufen"));
            _onlyCq.Click += (_, _) => { _s.SkimOnlyCq = _onlyCq.IsChecked == true; _dirty = true; UpdateSkimmer(); };
            _onlyCalls = new ToggleButton { Content = "Trust", IsChecked = s.SkimTrust, FontSize = 10, Padding = new Thickness(6, 1), Margin = new Thickness(0, 0, 3, 0) };
            ToolTip.SetTip(_onlyCalls, Lang.T("Trust: mostra solo le righe decodificate bene (nominativo affidabile, oppure testo leggibile secondo la sicurezza di DeepCW e le parole sensate). Spento: si vedono tutte", "Trust: shows only well decoded rows (trusted callsign, or readable text by DeepCW confidence and sensible words). Off: all rows are shown", "Trust: muestra solo las filas bien decodificadas (indicativo fiable, o texto legible según la seguridad de DeepCW y las palabras con sentido). Apagado: se ven todas", "Trust : n'affiche que les lignes bien décodées (indicatif fiable, ou texte lisible selon la confiance de DeepCW et les mots sensés). Éteint : toutes les lignes s'affichent", "Trust: показывает только хорошо декодированные строки (надёжный позывной или читаемый текст по уверенности DeepCW и осмысленным словам). Выкл.: видны все", "Trust: zeigt nur gut dekodierte Zeilen (verlässliches Rufzeichen oder lesbarer Text nach DeepCW-Sicherheit und sinnvollen Wörtern). Aus: alle Zeilen sichtbar"));
            _onlyCalls.Click += (_, _) => { _s.SkimTrust = _onlyCalls.IsChecked == true; _dirty = true; UpdateSkimmer(); };

            DockPanel.SetDock(_onlyNew, Dock.Right);
            DockPanel.SetDock(_onlyCq, Dock.Right);
            DockPanel.SetDock(_onlyCalls, Dock.Right);
            skBar.Children.Add(_onlyNew);
            skBar.Children.Add(_onlyCq);
            skBar.Children.Add(_onlyCalls);
            // larghezza di banda dello skimmer: un clic e riparte con la nuova larghezza
            var bwButtons = new List<(ToggleButton b, int rate)>();
            foreach (int rate in new[] { 48000, 96000, 192000 })
            {
                var b = new ToggleButton { Content = $"{rate / 1000} kHz", IsChecked = _s.IqRate == rate, FontSize = 10, Padding = new Thickness(6, 1), Margin = new Thickness(0, 0, 3, 0) };
                ToolTip.SetTip(b, Lang.T("Larghezza di banda dello skimmer", "Skimmer bandwidth", "Ancho de banda del skimmer", "Largeur de bande du skimmer", "Полоса скиммера", "Skimmer-Bandbreite"));
                int r = rate;
                b.Click += (_, _) =>
                {
                    _s.IqRate = r; _dirty = true;
                    foreach (var (bb, rr) in bwButtons) bb.IsChecked = rr == r;
                    if (_engine.SkimmerOn) _engine.SetSkimmer(true);
                };
                if (HfSunSdr.Brand.OnlyIcom)
                {
                    b.Height = double.NaN;
                    b.Padding = new Thickness(4, 1);
                    b.HorizontalContentAlignment = HorizontalAlignment.Center;
                    b.Foreground = new SolidColorBrush(Color.FromRgb(194, 222, 219));
                    b.Background = new SolidColorBrush(Color.FromRgb(35, 62, 67));
                    b.BorderBrush = new SolidColorBrush(Color.FromRgb(64, 94, 99));
                    b.ClearValue(Button.BorderThicknessProperty);

                    foreach (var key in new[]
                    {
                        "ToggleButtonBackgroundChecked",
                        "ToggleButtonBackgroundCheckedPointerOver",
                        "ToggleButtonBackgroundCheckedPressed"
                    })
                        b.Resources[key] = new SolidColorBrush(Color.FromRgb(0, 120, 215));

                    foreach (var key in new[]
                    {
                        "ToggleButtonForegroundChecked",
                        "ToggleButtonForegroundCheckedPointerOver",
                        "ToggleButtonForegroundCheckedPressed"
                    })
                        b.Resources[key] = Brushes.White;
                }

                bwButtons.Add((b, rate));
                DockPanel.SetDock(b, Dock.Left);
                skBar.Children.Add(b);
            }
            _bwButtons = bwButtons;
            // IC-7300: niente I/Q, al posto delle larghezze dello skimmer quelle dello scope della radio (panorama)
            foreach (int half in new[] { 10000, 25000, 50000, 100000 })
            {
                var b = new ToggleButton { Content = $"±{half / 1000} kHz", FontSize = 10, Padding = new Thickness(6, 1), Margin = new Thickness(0, 0, 3, 0), IsVisible = false };
                ToolTip.SetTip(b, Lang.T("Larghezza del panorama (scope della radio). La decodifica resta dentro il filtro della radio, circa 3 kHz", "Panorama width (radio scope). Decoding stays inside the radio filter, about 3 kHz", "Ancho del panorama (scope de la radio). La decodificación se queda dentro del filtro de la radio, unos 3 kHz", "Largeur du panorama (scope de la radio). Le décodage reste dans le filtre de la radio, environ 3 kHz", "Ширина панорамы (спектроскоп трансивера). Декодирование остаётся внутри фильтра трансивера, около 3 кГц", "Breite des Panoramas (Scope des Funkgeräts). Die Dekodierung bleibt im Filter des Funkgeräts, etwa 3 kHz"));
                int h = half;
                b.Click += (_, _) =>
                {
                    if (_engine.Tci is IcomClient { Ic7300: true } ic) ic.SetScopeSpan(h);
                    _scopeWanted = h;
                    foreach (var (bb, hh) in _spanButtons) bb.IsChecked = hh == h;
                };
                _spanButtons.Add((b, half));
                DockPanel.SetDock(b, Dock.Left);
                skBar.Children.Add(b);
            }
            DockPanel.SetDock(_modeHostSkim, Dock.Left);
            _modeHostSkim.Margin = new Thickness(6, 0, 0, 0);
            skBar.Children.Add(_modeHostSkim);
            skBar.Children.Add(skimInfo);
            var sp = new DockPanel { IsVisible = false };
            DockPanel.SetDock(skBar, Dock.Top);
            DockPanel.SetDock(_strip, Dock.Top);
            DockPanel.SetDock(_info599, Dock.Top);
            sp.Children.Add(skBar);
            var cards = BuildCards();
            DockPanel.SetDock(cards, Dock.Right);
            sp.Children.Add(cards);
            sp.Children.Add(_strip);
            sp.Children.Add(_info599);
            _info599.IsVisible = false;
            ToolTip.SetTip(_info599, Lang.T("Ultimi due 599 del DX: frequenze, distanza tra loro e direzione. Con tre o più 599 riconosce lo schema (fisso, sale, scende, avanti e indietro) e indica con la freccia azzurra vuota dove probabilmente ascolterà dopo. Clic: la trasmissione (VFO B, split) va lì", "The DX's last two 599s: frequencies, spacing and direction. With three or more 599s it recognises the pattern (fixed, going up, going down, back and forth) and shows with the empty cyan arrow where it will probably listen next. Click: transmit (VFO B, split) goes there", "Los dos últimos 599 del DX: frecuencias, separación y dirección. Con tres o más 599 reconoce el patrón (fijo, subiendo, bajando, adelante y atrás) y muestra con la flecha cian vacía dónde escuchará probablemente después. Clic: la transmisión (VFO B, split) va allí", "Les deux derniers 599 du DX : fréquences, écart et direction. Avec trois 599 ou plus il reconnaît le schéma (fixe, en montée, en descente, aller-retour) et montre avec la flèche cyan vide où il écoutera probablement ensuite. Clic : l'émission (VFO B, split) y va", "Два последних 599 у DX: частоты, разнос и направление. При трёх и более 599 распознаёт схему (на месте, вверх, вниз, туда-обратно) и пустой голубой стрелкой показывает, где он, вероятно, будет слушать дальше. Щелчок: передача (VFO B, split) идёт туда", "Die letzten zwei 599 des DX: Frequenzen, Abstand und Richtung. Ab drei 599 erkennt es das Muster (fest, aufwärts, abwärts, hin und her) und zeigt mit dem leeren cyanfarbenen Pfeil, wo er wahrscheinlich als Nächstes hört. Klick: Senden (VFO B, Split) geht dorthin"));
            _info599.PointerPressed += async (_, _) =>
            {
                long next = _strip.NextHz;
                if (SubIqGuard || next <= 0 || _engine.Tci == null) return;
                if (_s.XitOn) { _s.XitOn = false; _xitSplit = false; _xit.IsChecked = false; _dirty = true; }
                await _engine.Tci.SetFreqBAsync(next);
                if (!_engine.Tci.Split) await _engine.Tci.SetSplitAsync(true);
            };
            ToolTip.SetTip(_strip, Lang.T("Frecce: rossa = ultimo 599, arancione = penultimo. Clic: ascolto (VFO A). Clic destro: trasmissione in split (VFO B). Rotella: zoom", "Arrows: red = last 599, orange = the one before. Click: listen (VFO A). Right-click: transmit in split (VFO B). Wheel: zoom", "Flechas: roja = último 599, naranja = el anterior. Clic: escucha (VFO A). Clic derecho: transmisión en split (VFO B). Rueda: zoom", "Flèches : rouge = dernier 599, orange = le précédent. Clic : écoute (VFO A). Clic droit : émission en split (VFO B). Molette : zoom", "Стрелки: красная = последний 599, оранжевая = предыдущий. Щелчок: приём (VFO A). Правый щелчок: передача в split (VFO B). Колесо: масштаб", "Pfeile: rot = letztes 599, orange = das davor. Klick: Hören (VFO A). Rechtsklick: Senden im Split (VFO B). Mausrad: Zoom"));
            _strip.DragMovesCenter = _s.MoveDdsCenter && _s.IsExpertSdr;
            _strip.CenterDragged += async delta =>
            {
                if (_engine.Tci is HfSunSdr.Tci.TciClient tci && tci.DdsHz > 0)
                {
                    long to = tci.DdsHz + delta;
                    Engine.LogToFile($"Centro di ExpertSDR3 spostato da CWKey: {tci.DdsHz} → {to} Hz");
                    await tci.SetDdsAsync(to);
                }
            };
            _strip.LeftClicked += async hz =>
            {
                if (_engine.Tci is IcomClient icom && icom.SupportsSubIq)
                {
                    if (!icom.Ready || icom.Trx || !icom.IqActive
                        || icom.SubIqRequested != icom.SubIqActive
                        || _engine.SkimmerSubIq != icom.SubIqActive)
                        return;

                    if (icom.SubIqActive)
                    {
                        await icom.SetSubRxFreqAsync(hz);
                        return;
                    }
                }

                if (_engine.Tci != null)
                {
                    await _engine.Tci.SetFreqAAsync(hz);
                    await CenterOnClickAsync(hz);
                }
            };
            _strip.RightClicked += async hz =>
            {
                if (_engine.Tci is IcomClient icom && icom.SupportsSubIq
                    && (icom.SubIqActive || icom.SubIqRequested
                        || !icom.IqActive || !icom.Ready || icom.Trx))
                    return;
                if (_engine.Tci == null) return;
                // uno split scelto a mano sulla striscia prende il posto dell'XIT
                if (_s.XitOn) { _s.XitOn = false; _xitSplit = false; _xit.IsChecked = false; _dirty = true; }
                await _engine.Tci.SetFreqBAsync(hz);
                if (!_engine.Tci.Split) await _engine.Tci.SetSplitAsync(true);
            };
            sp.Children.Add(list);
            _skimPanel = sp;
            _skimInfo = skimInfo;

            // ---- trasmissione
            var macros = new UniformGrid { Columns = 4, Rows = 2, Margin = new Thickness(0, 3, 0, 0) };
            for (int i = 0; i < 8; i++)
            {
                int idx = i;
                var b = new Button { Padding = new Thickness(4, 1), FontSize = 11, HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(1), HorizontalContentAlignment = HorizontalAlignment.Left };
                b.Click += (_, _) => SendMacro(_shiftBank ? idx + 8 : idx);
                b.AddHandler(PointerPressedEvent, (_, e) => SetShiftBank((e.KeyModifiers & KeyModifiers.Shift) != 0), Avalonia.Interactivity.RoutingStrategies.Tunnel);
                _macroButtons[i] = b;
                macros.Children.Add(i == 0 && HfSunSdr.Brand.OnlyIcom ? BuildCqSlot(b) : b);
            }
            _tx = new TextBox { Watermark = Lang.T("Testo da trasmettere (Invio)", "Text to send (Enter)", "Texto a enviar (Intro)", "Texte à envoyer (Entrée)", "Текст для передачи (Enter)", "Zu sendender Text (Enter)"), FontFamily = Mono, Padding = new Thickness(4, 0), MinHeight = 34, VerticalContentAlignment = VerticalAlignment.Center };
            static void ForceUppercase(TextBox box)
            {
                string text = box.Text ?? "";
                string upper = text.ToUpperInvariant();

                if (text == upper)
                    return;

                int caret = box.CaretIndex;
                int start = box.SelectionStart;
                int end = box.SelectionEnd;

                box.Text = upper;

                box.CaretIndex =
                    Math.Clamp(caret, 0, upper.Length);

                box.SelectionStart =
                    Math.Clamp(start, 0, upper.Length);

                box.SelectionEnd =
                    Math.Clamp(end, 0, upper.Length);
            }

            if (HfSunSdr.Brand.OnlyIcom)
            {
                _tx.TextChanged += (_, _) =>
                {
                    if (!string.IsNullOrEmpty(_tx.Text))
                        _cq.Stop(CqRepeat.StopReason.Typing);
                    ForceUppercase(_tx);
                };
            }

            _tx.KeyDown += (_, e) => { if (e.Key == Key.Enter) { AutoManual(); if (HfSunSdr.Brand.OnlyIcom) ForceUppercase(_tx); SendText(_tx.Text ?? ""); _tx.Text = ""; e.Handled = true; } };
            _txWpm = new NumericUpDown { Minimum = 5, Maximum = 60, Value = s.TxWpm, Increment = 1, FormatString = "0", Width = 40, MinWidth = 40, MinHeight = 24, Padding = new Thickness(4, 0), ShowButtonSpinner = false, FontFamily = Mono, HorizontalContentAlignment = HorizontalAlignment.Center };
            ToolTip.SetTip(_txWpm, Lang.T("Velocità di trasmissione in WPM (rotella o frecce su e giù)", "Transmit speed in WPM (wheel or up/down arrows)", "Velocidad de transmisión en WPM (rueda o flechas arriba/abajo)", "Vitesse d'émission en WPM (molette ou flèches haut/bas)", "Скорость передачи в WPM (колесо или стрелки вверх/вниз)", "Sendetempo in WPM (Mausrad oder Pfeile auf/ab)"));
            _txWpm.ValueChanged += (_, _) => OnTxWpmChanged();
            _call = new TextBox { Watermark = Lang.T("Nominativo", "Callsign", "Indicativo", "Indicatif", "Позывной", "Rufzeichen"), Text = s.Call, Width = 112, FontFamily = Mono, FontSize = 15, FontWeight = FontWeight.SemiBold, Padding = new Thickness(4, 0), MinHeight = 34, Height = 34,
                VerticalContentAlignment = VerticalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center, HorizontalContentAlignment = HorizontalAlignment.Center };
            _nameBox = new TextBox
            {
                Watermark = "NAME",
                Width = 90,
                MaxLength = 24,
                FontFamily = Mono,
                FontSize = 15,
                FontWeight = FontWeight.SemiBold,
                Foreground = Brushes.LightGreen,
                Padding = new Thickness(4, 0),
                Height = 34,
                VerticalContentAlignment = VerticalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                IsVisible = HfSunSdr.Brand.OnlyIcom
            };

            _rstBox = new TextBox
            {
                Watermark = "RST",
                Text = "599",
                Width = 48,
                MaxLength = 3,
                FontFamily = Mono,
                FontSize = 15,
                FontWeight = FontWeight.SemiBold,
                Foreground = Brushes.Gold,
                Padding = new Thickness(2, 0),
                Height = 34,
                VerticalContentAlignment = VerticalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                IsVisible = HfSunSdr.Brand.OnlyIcom
            };

            _myRstBox = new TextBox
            {
                Watermark = "MYRST",
                Text = "599",
                Width = 48,
                MaxLength = 3,
                FontFamily = Mono,
                FontSize = 15,
                FontWeight = FontWeight.SemiBold,
                Foreground = Brushes.LightSkyBlue,
                Padding = new Thickness(2, 0),
                Height = 34,
                VerticalContentAlignment = VerticalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                IsVisible = HfSunSdr.Brand.OnlyIcom
            };

            if (HfSunSdr.Brand.OnlyIcom)
                HfSunSdr.SmartRstInput.Attach(_myRstBox);

            ToolTip.SetTip(_myRstBox,
                "MYRST: received report. Double-click decoded RST or type manually.");

            ToolTip.SetTip(_nameBox, "Operator name: double-click or type manually");
            ToolTip.SetTip(_rstBox, "RST sent to the other station (default 599)");
            if (HfSunSdr.Brand.OnlyIcom) HfSunSdr.SmartRstInput.Attach(_rstBox);

            if (HfSunSdr.Brand.OnlyIcom)
            {
                ForceUppercase(_call);
                _call.TextChanged += (_, _) => ForceUppercase(_call);

                ForceUppercase(_nameBox);
                _nameBox.TextChanged += (_, _) => ForceUppercase(_nameBox);
            }

            _call.TextChanged += (_, _) =>
            {
                _cq.Stop(CqRepeat.StopReason.Typing);
                string c = (_call.Text ?? "").Trim().ToUpperInvariant();
                // un nominativo nuovo (non la correzione di quello scritto) fa partire l'ora d'inizio del QSO
                bool fresh = c.Length > 0 && (_s.Call.Length == 0 || (!c.StartsWith(_s.Call, StringComparison.Ordinal) && !_s.Call.StartsWith(c, StringComparison.Ordinal)));
                if (fresh) _qsoStart = DateTime.UtcNow;
                if (HfSunSdr.Brand.OnlyIcom &&
                    !string.Equals(c, _s.Call, StringComparison.OrdinalIgnoreCase))
                {
                    var restore = _icomSkimmerRestore;
                    _icomSkimmerRestore = null;

                    if (restore is { } saved &&
                        string.Equals(c, saved.Call,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        _nameBox.Text = saved.Name;
                        _rstBox.Text = saved.His;
                        _myRstBox.Text = saved.My;
                    }
                    else
                    {
                        _icomSkimmerSelection = null;
                    }
                }
                _s.Call = c;
                _callSentAt = DateTime.UtcNow.AddMilliseconds(400);   // a Log4OM appena si smette di scrivere
                UpdateCallHint();
            };
            _call.KeyDown += (_, e) => { if (e.Key == Key.Enter && e.KeyModifiers == KeyModifiers.None && _s.ContestMode) { ContestEnter(); e.Handled = true; } };
            var log = new Button { Content = "Log QSO", Padding = new Thickness(8, 1), Background = new SolidColorBrush(Color.FromRgb(40, 100, 60)) };
            ToolTip.SetTip(log, Lang.T("Registra il QSO: lo manda in ADIF a Log4OM (UDP) e lo aggiunge al file .adi (Ctrl + Invio)", "Logs the QSO: sends it as ADIF to Log4OM (UDP) and appends it to the .adi file (Ctrl + Enter)", "Registra el QSO: lo envía como ADIF a Log4OM (UDP) y lo añade al archivo .adi (Ctrl + Intro)", "Enregistre le QSO : l'envoie en ADIF à Log4OM (UDP) et l'ajoute au fichier .adi (Ctrl + Entrée)", "Записывает связь: отправляет её в ADIF в Log4OM (UDP) и дописывает в файл .adi (Ctrl + Enter)", "Loggt das QSO: sendet es als ADIF an Log4OM (UDP) und hängt es an die .adi-Datei an (Strg + Enter)"));
            log.Click += (_, _) => LogQso();
            var clearQso = new Button
            {
                Content = "Clear",
                Width = 44,
                Height = 24,
                MinWidth = 0,
                MinHeight = 0,
                FontSize = 11,
                Padding = new Thickness(2, 0),
                HorizontalContentAlignment = HorizontalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Background = new SolidColorBrush(
                    Color.FromRgb(65, 65, 65)),
                IsVisible = HfSunSdr.Brand.OnlyIcom
            };

            ToolTip.SetTip(clearQso,
                "Clear QSO fields and reset both reports to 599");

            clearQso.Click += (_, _) =>
            {
                ClearQsoInputs();
                Flash("QSO fields cleared", 2);
            };

            var stop = new Button { Content = "Stop", Padding = new Thickness(8, 1), Background = new SolidColorBrush(Color.FromRgb(150, 40, 40)) };
            ToolTip.SetTip(stop, Lang.T("Ferma la trasmissione (Esc)", "Stops transmitting (Esc)", "Detiene la transmisión (Esc)", "Arrête l'émission (Échap)", "Останавливает передачу (Esc)", "Stoppt das Senden (Esc)"));
            stop.Click += (_, _) => StopTx();
            var txRow = new DockPanel { Margin = new Thickness(0, 3, 0, 0) };
            var txRight = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 3, Margin = new Thickness(3, 0, 0, 0) };

            if (HfSunSdr.Brand.OnlyIcom)
            {
                var midiPaddle = CreateRemotePaddleButton();

                midiPaddle.Margin = new Thickness(0, 0, 3, 0);

                txRight.Spacing = 2;
                txRight.Margin = new Thickness(2, 0, 0, 0);

                _call!.MinWidth = 0;
                _call.Width = 98;

                _nameBox.MinWidth = 0;
                _nameBox.Width = 74;

                _rstBox.MinWidth = 0;
                _rstBox.Width = 55;

                _myRstBox.MinWidth = 0;
                _myRstBox.Width = 55;

                DockPanel.SetDock(midiPaddle, Dock.Left);
                txRow.Children.Add(midiPaddle);

                foreach (var b in new[] { log, stop })
                {
                    b.Width = 62;
                    b.Height = 24;
                    b.MinWidth = 0;
                    b.MinHeight = 0;
                    b.Padding = new Thickness(3, 1);

                    b.HorizontalContentAlignment =
                        HorizontalAlignment.Center;

                    b.VerticalContentAlignment =
                        VerticalAlignment.Center;

                    b.VerticalAlignment =
                        VerticalAlignment.Center;
                }
            }
            var wpmLabel = new TextBlock { Text = "WPM", FontSize = 10, Foreground = Brushes.Gray, VerticalAlignment = VerticalAlignment.Center };
            // freccette sopra e sotto il numero, dentro la casella WPM: ▲ +1, ▼ −1 (tenendo premuto continua); la rotella c'era già
            _txWpm.MinHeight = 34; _txWpm.Height = 34; _txWpm.VerticalAlignment = VerticalAlignment.Center; _txWpm.VerticalContentAlignment = VerticalAlignment.Center;
            var wpmBox = WithArrows(_txWpm, st => _txWpm.Value = Math.Clamp((_txWpm.Value ?? 22) + st, _txWpm.Minimum, _txWpm.Maximum),
                HorizontalAlignment.Center, new Thickness(0));
            var hisLabel = new TextBlock
            {
                Text = "HIS",
                FontSize = 10,
                Foreground = Brushes.Gold,
                VerticalAlignment = VerticalAlignment.Center,
                IsVisible = HfSunSdr.Brand.OnlyIcom
            };

            var myLabel = new TextBlock
            {
                Text = "MY",
                FontSize = 10,
                Foreground = Brushes.LightSkyBlue,
                VerticalAlignment = VerticalAlignment.Center,
                IsVisible = HfSunSdr.Brand.OnlyIcom
            };

            txRight.Children.AddRange(new Control[] { _callHint, _call, _nameBox, hisLabel, _rstBox, myLabel, _myRstBox, wpmBox, wpmLabel, clearQso, log, stop });
            DockPanel.SetDock(txRight, Dock.Right);
            txRow.Children.Add(txRight);
            txRow.Children.Add(_tx);
            _echo = new TextBlock { FontFamily = Mono, FontSize = 11, Foreground = Brushes.Orange, TextWrapping = TextWrapping.NoWrap, Text = " " };

            var bottom = new StackPanel { Margin = new Thickness(6, 0, 6, 6) };
            // la riga arancione con lo storico di ciò che è stato trasmesso: clic destro la cancella
            _echo.Background = Brushes.Transparent;
            ToolTip.SetTip(_echo, Lang.T("Testo trasmesso. Clic destro: cancella lo storico", "Transmitted text. Right-click: clears the history", "Texto transmitido. Clic derecho: borra el historial", "Texte émis. Clic droit : efface l'historique", "Переданный текст. Правый щелчок: очищает историю", "Gesendeter Text. Rechtsklick: löscht den Verlauf"));
            _echo.PointerPressed += (_, e) =>
            {
                if (!e.GetCurrentPoint(_echo).Properties.IsRightButtonPressed) return;
                _echoText.Clear(); _echo.Text = " "; e.Handled = true;
            };
            var echoPrefix = new TextBlock
            {
                Text = "TX › ",
                FontFamily = Mono,
                FontSize = 11,
                Foreground = Brushes.Orange
            };
            var echoScroll = new ScrollViewer
            {
                Content = _echo,
                HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Hidden,
                VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled
            };
            echoScroll.LayoutUpdated += (_, _) =>
            {
                double x = Math.Max(0, echoScroll.Extent.Width - echoScroll.Viewport.Width);
                if (Math.Abs(echoScroll.Offset.X - x) > 0.5)
                    echoScroll.Offset = new Avalonia.Vector(x, 0);
            };
            var echoRow = new DockPanel
            {
                Margin = new Thickness(2, 2, 0, 0),
                ClipToBounds = true
            };
            DockPanel.SetDock(echoPrefix, Dock.Left);
            echoRow.Children.Add(echoPrefix);
            echoRow.Children.Add(echoScroll);
            if (HfSunSdr.Brand.OnlyIcom) bottom.Children.Add(BuildCqBar());
            bottom.Children.AddRange(new Control[] { macros, txRow, echoRow });

            var editor = new MacroEditor(_s) { IsVisible = false };
            editor.Changed += () => { RefreshMacros(); _dirty = true; };
            editor.Done += ok => { if (ok) _s.Save(); ShowTab(_tabBeforeMacro); };
            _macroPanel = editor;
            var center = new Grid { Margin = new Thickness(6, 0) };
            center.Children.Add(_decodePanel);
            center.Children.Add(_skimPanel);
            center.Children.Add(_macroPanel);

            var root = new DockPanel { Background = _rootBrush };
            DockPanel.SetDock(top, Dock.Top);
            DockPanel.SetDock(bottom, Dock.Bottom);
            root.Children.Add(top);

            if (HfSunSdr.Brand.OnlyIcom)
            {
                var bandRow = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Spacing = 3,
                    Margin = new Thickness(6, 0, 6, 3)
                };

                bandRow.Children.Add(new TextBlock
                {
                    Text = "RX BAND",
                    Width = 76,
                    FontSize = 11,
                    FontWeight = FontWeight.Bold,
                    Foreground = new SolidColorBrush(Color.FromRgb(145, 190, 220)),
                    VerticalAlignment = VerticalAlignment.Center
                });

                var bands = new (string Label, long Hz)[]
                {
                    ("160m", 1825000),
                    ("80m",  3525000),
                    ("40m",  7025000),
                    ("30m", 10110000),
                    ("20m", 14025000),
                    ("17m", 18075000),
                    ("15m", 21025000),
                    ("12m", 24900000),
                    ("10m", 28025000), ("6m", 50095000)
                };

                foreach (var band in bands)
                {
                    long hz = band.Hz;
                    var button = new Button
                    {
                        Content = band.Label,
                        FontSize = 11,
                        Padding = new Thickness(8, 2)
                    };

                    ToolTip.SetTip(button,
                        $"{hz / 1000.0:0.###} kHz | Left: MAIN | Right: SUB");

                    button.PointerPressed += async (_, e) =>
                    {
                        if (!e.GetCurrentPoint(button).Properties.IsRightButtonPressed)
                            return;

                        e.Handled = true;

                        if (_engine.Tci is not IcomClient icom
                            || !icom.SupportsSmartCw
                            || _s.XitOn || _xitSplit
                            || !await icom.SetSubBandAsync(hz))
                        {
                            Flash("SUB Band Jump blocked", 3, error: true);
                            return;
                        }

                        Flash($"SUB QSY requested: {Qrg(hz)}", 3);
                    };

                    button.Click += async (_, _) =>
                    {
                        if (_engine.Tci is not IcomClient icom
                            || !icom.SupportsSmartCw
                            || !icom.Ready || icom.Trx
                            || icom.Split || icom.Xit
                            || _s.XitOn || _xitSplit
                            || SubIqGuard)
                            return;

                        _afcHold = DateTime.UtcNow.AddSeconds(3);
                        SelfQsy();
                        if (await icom.SetFreqAAsync(hz))
                            await icom.SetMainCwFil3Async();
                    };

                    button.Width = 38;
                    button.Height = double.NaN;
                    button.Padding = new Thickness(4, 1);
                    button.HorizontalContentAlignment = HorizontalAlignment.Center;
                    button.Foreground = new SolidColorBrush(Color.FromRgb(190, 215, 235));
                    button.Background = new SolidColorBrush(Color.FromRgb(36, 60, 82));
                    button.BorderBrush = new SolidColorBrush(Color.FromRgb(64, 92, 116));
                    button.ClearValue(Button.BorderThicknessProperty);

                    var normalBrush = button.Background;
                    var normalBorder = button.BorderBrush;
                    var normalForeground = button.Foreground;

                    var mainBrush = new SolidColorBrush(Color.FromRgb(40, 98, 61));
                    var subBrush = new SolidColorBrush(Color.FromRgb(23, 92, 136));
                    var txBrush = new SolidColorBrush(Color.FromRgb(130, 45, 45));
                    var mainBorder = Brushes.LightGreen;
                    var subBorder = Brushes.LightSkyBlue;
                    var txBorder = Brushes.IndianRed;

                    string bandName = band.Label;

                    button.BorderThickness = new Thickness(1.5);

                    new DispatcherTimer(TimeSpan.FromMilliseconds(250),
                        DispatcherPriority.Background, (_, _) =>
                    {
                        var t = _engine.Tci;

                        bool ready = t != null && t.Connected && t.Ready;

                        long mainHz = ready ? t!.FreqA : 0;

                        bool split = ready && t!.Split;

                        long subHz = 0;

                        if (ready && t is IcomClient icom && icom.SupportsSmartCw)
                            subHz = split ? t.FreqB : icom.SubRxHz;

                        bool isMain = mainHz > 0 &&
                            string.Equals(
                                HfSunSdr.Logging.Adif.Band(mainHz),
                                bandName,
                                StringComparison.OrdinalIgnoreCase);

                        bool isSub = subHz > 0 &&
                            string.Equals(
                                HfSunSdr.Logging.Adif.Band(subHz),
                                bandName,
                                StringComparison.OrdinalIgnoreCase);

                        button.Background =
                            isMain ? mainBrush :
                            isSub ? (split ? txBrush : subBrush) :
                            normalBrush;

                        button.Foreground =
                            (isMain || isSub) ? Brushes.White : normalForeground;

                        button.BorderBrush =
                            isSub ? (split ? txBorder : subBorder) :
                            isMain ? mainBorder :
                            normalBorder;

                    }).Start();

                    bandRow.Children.Add(button);
                }

                var spanRow = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Spacing = 3,
                    Margin = new Thickness(6, 0, 6, 3),
                    IsVisible = !_s.IsIc7300
                };

                spanRow.Children.Add(new TextBlock
                {
                    Text = "RX SPAN",
                    Width = 76,
                    FontSize = 11,
                    FontWeight = FontWeight.Bold,
                    Foreground = new SolidColorBrush(Color.FromRgb(143, 203, 201)),
                    VerticalAlignment = VerticalAlignment.Center
                });

                foreach (int hz in new[] { 3000, 6000, 12000, 24000 })
                {
                    var z = new ToggleButton
                    {
                        Content = $"{hz / 1000}k",
                        Width = 40,
                        FontSize = 11,
                        Padding = new Thickness(4, 1),
                        HorizontalContentAlignment = HorizontalAlignment.Center,
                        Foreground = new SolidColorBrush(Color.FromRgb(194, 222, 219)),
                        Background = new SolidColorBrush(Color.FromRgb(35, 62, 67)),
                        BorderBrush = new SolidColorBrush(Color.FromRgb(64, 94, 99))
                    };

                    foreach (var key in new[]
                    {
                        "ToggleButtonBackgroundChecked",
                        "ToggleButtonBackgroundCheckedPointerOver",
                        "ToggleButtonBackgroundCheckedPressed"
                    })
                        z.Resources[key] = new SolidColorBrush(Color.FromRgb(0, 120, 215));

                    foreach (var key in new[]
                    {
                        "ToggleButtonForegroundChecked",
                        "ToggleButtonForegroundCheckedPointerOver",
                        "ToggleButtonForegroundCheckedPressed"
                    })
                        z.Resources[key] = Brushes.White;

                    ToolTip.SetTip(z, $"{hz / 1000} kHz display / 48 kHz IQ");

                    z.Click += (_, _) =>
                    {
                        _displaySpanHz = hz;

                        bool changed = _s.IqRate != 48000;
                        _s.IqRate = 48000;
                        _dirty = true;

                        foreach (var (bb, rr) in _bwButtons)
                            bb.IsChecked = false;

                        foreach (var (bb, zz) in _zoomButtons)
                            bb.IsChecked = zz == hz;

                        if (changed && _engine.SkimmerOn)
                            _engine.SetSkimmer(true);

                        _strip.SetDisplaySpan(hz);
                    };

                    _zoomButtons.Add((z, hz));
                    spanRow.Children.Add(z);
                }

                foreach (var (b, rate) in _bwButtons)
                {
                    skBar.Children.Remove(b);
                    b.Width = 40;
                    b.Content = $"{rate / 1000}k";
                    b.Click += (_, _) =>
                    {
                        _displaySpanHz = 0;
                        foreach (var (zz, _) in _zoomButtons)
                            zz.IsChecked = false;

                        _strip.SetDisplaySpan(0);
                    };
                    b.Margin = new Thickness(0);
                    b.FontSize = 11;
                    spanRow.Children.Add(b);
                }

                Grid EqualRow(StackPanel source)
                {
                    var g = new Grid
                    {

                        VerticalAlignment = VerticalAlignment.Center
                    };

                    var items = source.Children.ToArray();
                    source.Children.Clear();

                    for (int i = 0; i < items.Length; i++)
                    {
                        g.ColumnDefinitions.Add(
                            new ColumnDefinition(
                                i == 0 && items[i] is TextBlock
                                ? new GridLength(76)
                                : new GridLength(1, GridUnitType.Star)));

                        var c = items[i];
                        if (c is Button b)
                        {
                            b.Width = double.NaN;
                            b.MinWidth = 0;
                            b.HorizontalAlignment = HorizontalAlignment.Stretch;
                            b.HorizontalContentAlignment = HorizontalAlignment.Center;
                            b.Margin = new Thickness(0);
                            b.Padding = new Thickness(2, 1);
                        }

                        c.Margin = new Thickness(0, 0, 3, 0);
                        Grid.SetColumn(c, i);
                        g.Children.Add(c);
                    }

                    return g;
                }

                var bandGrid = EqualRow(bandRow);
                var spanGrid = EqualRow(spanRow);
                spanGrid.IsVisible = !_s.IsIc7300;

                var upperTools = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitions("76,*"),

                };

                var dxClusterButton = new Button
                {
                    Content = "DX Cluster",
                    FontSize = 11,
                    Padding = new Thickness(3, 1),
                    Margin = new Thickness(0, 0, 3, 0),
                    Foreground = ClusterTextBrush,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                ToolTip.SetTip(dxClusterButton,
                    "Open DX Cluster spot list");

                dxClusterButton.Click += (_, _) => OpenDxClusterWindow();
                upperTools.Children.Add(dxClusterButton);

                skBar.Children.Remove(_modeHostSkim);
                _modeHostSkim.Margin = new Thickness(0);
                _modeHostSkim.Width = double.NaN;
                Grid.SetColumn(_modeHostSkim, 1);
                upperTools.Children.Add(_modeHostSkim);

                var modeGrid = EqualRow(_modeBox);
                _modeBox.Children.Add(modeGrid);

                var skimmerTools = new StackPanel();
                skimmerTools.Children.Add(new TextBlock
                {
                    Text = "SKIMMER",
                    FontSize = 11,
                    FontWeight = FontWeight.Bold,
                    Foreground = new SolidColorBrush(Color.FromRgb(143, 203, 201)),
                    VerticalAlignment = VerticalAlignment.Center
                });

                foreach (var b in new[] { _onlyCalls, _onlyCq, _onlyNew, _skimOn })
                {
                    skBar.Children.Remove(b);
                    b.FontSize = 11;
                    skimmerTools.Children.Add(b);
                }

                var skimmerLabel = skimmerTools.Children[0];
                skimmerTools.Children.RemoveAt(0);

                var lowerModeGrid = EqualRow(skimmerTools);

                var skimmerGrid = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitions("76,*"),
                    VerticalAlignment = VerticalAlignment.Center
                };

                skimmerLabel.Margin = new Thickness(0, 0, 3, 0);

                Grid.SetColumn(skimmerLabel, 0);
                Grid.SetColumn(lowerModeGrid, 1);

                skimmerGrid.Children.Add(skimmerLabel);
                skimmerGrid.Children.Add(lowerModeGrid);

                var controlRow = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitions("3*,24,2*"),

                    Margin = new Thickness(6, 0, 6, 3)
                };

                Grid.SetColumn(upperTools, 2);
                controlRow.Children.Add(bandGrid);
                controlRow.Children.Add(upperTools);

                DockPanel.SetDock(controlRow, Dock.Top);
                root.Children.Add(controlRow);

                var toolRow = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitions("3*,24,2*"),

                };

                Grid.SetColumn(skimmerGrid, 2);
                toolRow.Children.Add(spanGrid);
                toolRow.Children.Add(skimmerGrid);

                upperTools.SizeChanged += (_, _) =>
                {
                    modeGrid.Width = Math.Max(0,
                        upperTools.Bounds.Width - 76);

                    lowerModeGrid.Width = modeGrid.Width;
                };

                skBar.Children.Remove(skimInfo);

                var toolPanel = new StackPanel
                {
                    Spacing = 2,
                    Margin = new Thickness(6, 0, 6, 2)
                };

                toolPanel.Margin = new Thickness(0, 0, 0, 2);
                toolRow.Margin = new Thickness(6, 0, 6, 2);

                toolRow.Bind(IsVisibleProperty,
                    new Binding("IsVisible")
                    {
                        Source = _skimPanel
                    });

                DockPanel.SetDock(toolRow, Dock.Top);
                root.Children.Add(toolRow);
                skimInfo.HorizontalAlignment = HorizontalAlignment.Left;
                skimInfo.Margin = new Thickness(0);
                toolPanel.Children.Add(skimInfo);
                skBar.Children.Add(toolPanel);
            }
            root.Children.Add(bottom);
            root.Children.Add(center);
            // ingrandimento di tutta l'interfaccia (Ctrl + «+» / «−» / «0»), per gli schermi grandi ad alta risoluzione
            _zoomHost = new LayoutTransformControl { Child = root };
            Content = _zoomHost;
            Opened += (_, _) => ApplyZoom();
            // prima apertura: nominativo e radio, così nessuno trasmette col nominativo di un altro
            Opened += async (_, _) =>
            {
#if PROVA
                await ShowFirstRunAsync();
                await ShowSupportAsync();
#else
                if (!(_s.FirstRunDone && _s.MyCall.Length > 0)) await ShowFirstRunAsync();
                // 1.2: una volta sola, l'avviso che lo sviluppo si ferma qui (con il grazie ai sostenitori)
                string ver = typeof(MainWindow).Assembly.GetName().Version?.ToString() ?? "";
                // CWK for EESDR (1.3): lo sviluppo continua, l'avviso di fine sviluppo pubblico della 1.2 non si mostra
                if (!HfSunSdr.Brand.OnlyExpertSdr && !HfSunSdr.Brand.OnlyIcom && !HfSunSdr.Brand.OnlyFlex && _s.EndNoticeShownFor != ver)
                {
                    var en = new EndNoticeWindow { Topmost = Topmost };
                    en.Opened += (_, _) => en.Activate();
                    await en.ShowDialog(this);
                    _s.EndNoticeShownFor = ver; _s.Save();
                }
#endif
            };

            _opacityValue = s.BackgroundOpacity;
            ApplyOpacity();
            ApplyLook();
            RefreshMacros();
            KeyDown += OnKey;
            AddHandler(KeyDownEvent, OnKeyTunnel, Avalonia.Interactivity.RoutingStrategies.Tunnel);
            AddHandler(KeyUpEvent, (_, e) => { if (e.Key is Key.LeftShift or Key.RightShift) SetShiftBank(false); }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
            Deactivated += (_, _) => SetShiftBank(false);

            var timer = new DispatcherTimer(TimeSpan.FromMilliseconds(40), DispatcherPriority.Background, (_, _) => Tick());
            timer.Start();
            _engine.Connect();
            UpdateLink();
            _engine.StartSpotServer();
            _engine.StartCat();
            _engine.StartCluster();
            _engine.LoadCalls();
            _engine.LoadCty();
            _wf.CallColor = WorkedBrush;
            _strip.CallColor = WorkedBrush;
            ReloadWorked();
            UpdateContestLook();
            // aggiornamenti: all'avvio e poi ogni 2 ore finché SunKey è aperto
            _ = HfSunSdr.Update.Donors.RefreshAsync();   // sostenitori da donors.txt su GitHub (senza ricompilare)
            DispatcherTimer.RunOnce(() => { if (_s.CheckUpdates) CheckForUpdate(); }, TimeSpan.FromSeconds(4));
            new DispatcherTimer(TimeSpan.FromHours(2), DispatcherPriority.Background, (_, _) => { if (_s.CheckUpdates) CheckForUpdate(); }).Start();
            if (_s.SkimmerOn) ShowTab(1);
            Closing += (_, e) =>
            {
                _cq.Stop(CqRepeat.StopReason.User);
                StopRemotePaddle();

                var keyer = _remotePaddleKeyer;
                keyer?.Dispose();

                if (keyer?.Running == true)
                {
                    e.Cancel = true;
                    Flash("Waiting for paddle shutdown",
                        5, error: true);
                    return;
                }

                if (keyer?.Error != null &&
                    _engine.Tci is IcomClient radio &&
                    radio.RemotePaddleFault)
                {
                    e.Cancel = true;
                    Flash("Paddle fault: check radio",
                        5, error: true);
                    return;
                }

                _s.WinX = Position.X; _s.WinY = Position.Y; _s.WinW = Width; _s.WinH = Height;
                _s.Save();
                _engine.Dispose();
            };
        }


        // ---- riquadri a destra dello skimmer (aspetto PRO): DX Alert grande, Contest, 599 · NEXT
        private Border _dxCard = null!, _contestCard = null!, _nextCard = null!;
        private StackPanel? _cardsHost;
        private TextBlock _dxCardCall = null!, _dxCardInfo = null!, _dxCardTitle = null!;
        private TextBlock _cQso = null!, _cMult = null!, _cRate = null!, _cPoints = null!;
        private TextBlock _n2 = null!, _n1 = null!, _nNext = null!;
        private static readonly IBrush CardBack = new SolidColorBrush(Color.FromRgb(17, 24, 34));
        private static readonly IBrush CardLine = new SolidColorBrush(Color.FromArgb(50, 255, 255, 255));
        private static readonly IBrush DxCardBack = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops = { new GradientStop(Color.FromRgb(255, 205, 40), 0), new GradientStop(Color.FromRgb(245, 150, 25), 1) },
        };
        private static readonly IBrush DxCardDim = new SolidColorBrush(Color.FromRgb(150, 95, 20));

        private static Border Card(Control content, IBrush back) => new()
        {
            Child = content, Background = back, BorderBrush = CardLine, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 8), Margin = new Thickness(0, 0, 0, 8),
        };

        private static TextBlock CardTitle(string t, IBrush b) => new() { Text = t, FontSize = 10, FontWeight = FontWeight.Bold, Foreground = b, LetterSpacing = 1 };

        private Control BuildCards()
        {
            var col = new StackPanel { Width = 200, Margin = new Thickness(8, 0, 0, 0) };
            _cardsHost = col;
            // DX Alert
            _dxCardTitle = CardTitle("⚠ DX ALERT", Brushes.Black);
            _dxCardCall = new TextBlock { FontSize = 24, FontWeight = FontWeight.Bold, Foreground = Brushes.Black, FontFamily = Mono };
            _dxCardInfo = new TextBlock { FontSize = 11, Foreground = Brushes.Black, TextWrapping = TextWrapping.Wrap };
            _dxCard = Card(new StackPanel { Children = { _dxCardTitle, _dxCardCall, _dxCardInfo } }, DxCardBack);
            _dxCard.Cursor = new Cursor(StandardCursorType.Hand);
            ToolTip.SetTip(_dxCard, Lang.T("DX Alert: clic = la radio va sul DX (VFO A)", "DX Alert: click = the radio goes to the DX (VFO A)", "DX Alert: clic = la radio va al DX (VFO A)", "DX Alert : clic = la radio va sur le DX (VFO A)", "DX Alert: щелчок = трансивер на DX (VFO A)", "DX Alert: Klick = Funkgerät auf den DX (VFO A)"));
            _dxCard.PointerPressed += async (_, _) => { if (_dxHz > 0 && _engine.Tci != null) { await _engine.Tci.SetFreqAAsync(_dxHz); await CenterOnClickAsync(_dxHz); } };
            // Contest
            Grid Line(string label, TextBlock value)
            {
                var g = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Thickness(0, 1) };
                g.Children.Add(new TextBlock { Text = label, FontSize = 11, Foreground = Brushes.LightGray });
                Grid.SetColumn(value, 1);
                g.Children.Add(value);
                return g;
            }
            TextBlock Val(IBrush b) => new() { FontSize = 11, FontWeight = FontWeight.Bold, Foreground = b, FontFamily = Mono };
            _cQso = new TextBlock { FontSize = 24, FontWeight = FontWeight.Bold, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Right, FontFamily = Mono };
            _cMult = Val(Brushes.White); _cRate = Val(Brushes.LightGreen); _cPoints = Val(Brushes.White);
            var reset = new Button { Content = "↺", FontSize = 10, Padding = new Thickness(5, 0), MinHeight = 0, Height = 18, VerticalAlignment = VerticalAlignment.Center };
            ToolTip.SetTip(reset, Lang.T("Nuovo contest: il conteggio riparte da zero adesso (i QSO restano nel file .adi)", "New contest: the count restarts from zero now (the QSOs stay in the .adi file)", "Nuevo contest: el recuento empieza de cero ahora (los QSO se quedan en el archivo .adi)", "Nouveau contest : le comptage repart de zéro maintenant (les QSO restent dans le fichier .adi)", "Новый контест: счёт начинается с нуля сейчас (связи остаются в файле .adi)", "Neuer Contest: die Zählung beginnt jetzt bei null (die QSOs bleiben in der .adi-Datei)"));
            reset.Click += (_, _) => { _s.ContestStartUtc = DateTime.UtcNow; _dirty = true; ReloadWorked(); };
            var head = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
            head.Children.Add(CardTitle("CONTEST · CQ WW CW", Brushes.White));
            Grid.SetColumn(reset, 1); head.Children.Add(reset);
            var qsoLine = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Thickness(0, 2, 0, 2) };
            qsoLine.Children.Add(new TextBlock { Text = "QSO", FontSize = 11, Foreground = Brushes.LightGray, VerticalAlignment = VerticalAlignment.Top });
            Grid.SetColumn(_cQso, 1); qsoLine.Children.Add(_cQso);
            _contestCard = Card(new StackPanel { Children = { head, qsoLine, Line(Lang.T("Molt.", "Mult.", "Mult.", "Mult.", "Множ.", "Mult."), _cMult), Line("Rate", _cRate), Line(Lang.T("Punti", "Points", "Puntos", "Points", "Очки", "Punkte"), _cPoints) } }, CardBack);
            // 599 · NEXT
            TextBlock F(IBrush b) => new() { FontSize = 11, Foreground = b, FontFamily = Mono };
            Grid Row(string mark, IBrush mb, string label, TextBlock value)
            {
                var g = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Thickness(0, 1) };
                g.Children.Add(new TextBlock { Text = mark + label, FontSize = 11, Foreground = mb });
                Grid.SetColumn(value, 1); g.Children.Add(value);
                return g;
            }
            _n2 = F(Brushes.LightGray); _n1 = F(Brushes.LightGray); _nNext = F(BandStrip.NextBrush);
            var nextRow = Row("▽ ", BandStrip.NextBrush, Lang.T("prossimo", "next", "próximo", "suivant", "следующий", "nächste"), _nNext);
            nextRow.Background = Brushes.Transparent;
            nextRow.Cursor = new Cursor(StandardCursorType.Hand);
            ToolTip.SetTip(nextRow, Lang.T("Clic: la trasmissione (VFO B, split) va sulla frequenza prevista", "Click: transmit (VFO B, split) goes to the predicted frequency", "Clic: la transmisión (VFO B, split) va a la frecuencia prevista", "Clic : l'émission (VFO B, split) va sur la fréquence prévue", "Щелчок: передача (VFO B, split) на предсказанную частоту", "Klick: Senden (VFO B, Split) geht auf die vorhergesagte Frequenz"));
            nextRow.PointerPressed += async (_, _) =>
            {
                long next = _strip.NextHz;
                if (next <= 0 || _engine.Tci == null) return;
                if (_s.XitOn) { _s.XitOn = false; _xitSplit = false; _xit.IsChecked = false; _dirty = true; }
                await _engine.Tci.SetFreqBAsync(next);
                if (!_engine.Tci.Split) await _engine.Tci.SetSplitAsync(true);
            };
            _nextCard = Card(new StackPanel { Children = { CardTitle("599 · NEXT", Brushes.White), Row("▼", BandStrip.PrevBrush, "2", _n2), Row("▼", BandStrip.LastBrush, "1", _n1), nextRow } }, CardBack);
            col.Children.AddRange(new Control[] { _dxCard, _contestCard, _nextCard });
            UpdateCards();
            return col;
        }

        /// <summary>Migliaia separate da uno spazio sottile (1 284), uguale in tutte le lingue.</summary>
        private static string Grp(long n) => n.ToString("#,0", CultureInfo.InvariantCulture).Replace(',', '\u2009');

        /// <summary>Riempie i riquadri; ognuno si vede solo con la sua funzione accesa (DX Alert con un nominativo, Contest, Pile Up).</summary>
        private void UpdateCards()
        {
            if (_dxCard == null) return;
            // DX Alert
            _dxCard.IsVisible = _dx.Length > 0;
            if (_dx.Length > 0)
            {
                _dxCardCall.Text = _dx;
                if (DxHeard)
                {
                    string side = "";
                    var offs = _reports.Select(r => (r.hz - _dxHz) / 1000.0).Where(o => Math.Abs(o) >= 0.2 && Math.Abs(o) <= 10).ToList();   // lo split di un DX sta entro 10 kHz
                    if (offs.Count > 0)
                    {
                        bool up = offs.Average() > 0;
                        int a = (int)Math.Floor(offs.Min(Math.Abs)), b = (int)Math.Ceiling(offs.Max(Math.Abs));
                        if (a < 1) a = 1;
                        side = " · " + (up ? "UP " : "DOWN ") + (b > a ? $"{a}–{b}" : $"{b}");
                    }
                    _dxCardInfo.Text = Qrg(_dxHz) + side + (_dxWpm > 0 ? $" · {_dxWpm:0} WPM" : "");
                    _dxCard.Background = _huntBlink ? DxCardDim : DxCardBack;
                }
                else
                {
                    _dxCardInfo.Text = Lang.T("in ascolto: non ancora sentito", "listening: not heard yet", "escuchando: aún no oído", "à l'écoute : pas encore entendu", "слушаю: ещё не слышно", "höre: noch nicht gehört");
                    _dxCard.Background = DxCardBack;
                }
            }
            // Contest
            _contestCard.IsVisible = _s.ContestMode;
            if (_s.ContestMode)
            {
                var sc = _score;
                int qso = sc?.Qsos ?? 0;
                _cQso.Text = Grp(qso);
                _cMult.Text = (sc?.Mults ?? 0).ToString(CultureInfo.InvariantCulture);
                ToolTip.SetTip(_cMult, Lang.T($"{sc?.Countries ?? 0} paesi + {sc?.Zones ?? 0} zone (una volta per banda)", $"{sc?.Countries ?? 0} countries + {sc?.Zones ?? 0} zones (once per band)", $"{sc?.Countries ?? 0} países + {sc?.Zones ?? 0} zonas (una vez por banda)", $"{sc?.Countries ?? 0} pays + {sc?.Zones ?? 0} zones (une fois par bande)", $"{sc?.Countries ?? 0} стран + {sc?.Zones ?? 0} зон (раз на диапазон)", $"{sc?.Countries ?? 0} Länder + {sc?.Zones ?? 0} Zonen (einmal pro Band)"));
                _cRate.Text = Lang.T($"{sc?.Rate(DateTime.UtcNow) ?? 0}/ora", $"{sc?.Rate(DateTime.UtcNow) ?? 0}/h", $"{sc?.Rate(DateTime.UtcNow) ?? 0}/h", $"{sc?.Rate(DateTime.UtcNow) ?? 0}/h", $"{sc?.Rate(DateTime.UtcNow) ?? 0}/ч", $"{sc?.Rate(DateTime.UtcNow) ?? 0}/h");
                _cPoints.Text = Grp(sc?.Score ?? 0);
                ToolTip.SetTip(_cPoints, Lang.T($"{sc?.Points ?? 0} punti QSO × {sc?.Mults ?? 0} moltiplicatori · dal {_s.ContestStartUtc?.ToLocalTime():dd/MM HH:mm}", $"{sc?.Points ?? 0} QSO points × {sc?.Mults ?? 0} multipliers · since {_s.ContestStartUtc?.ToLocalTime():dd/MM HH:mm}", $"{sc?.Points ?? 0} puntos QSO × {sc?.Mults ?? 0} multiplicadores · desde {_s.ContestStartUtc?.ToLocalTime():dd/MM HH:mm}", $"{sc?.Points ?? 0} points QSO × {sc?.Mults ?? 0} multiplicateurs · depuis {_s.ContestStartUtc?.ToLocalTime():dd/MM HH:mm}", $"{sc?.Points ?? 0} очков × {sc?.Mults ?? 0} множителей · с {_s.ContestStartUtc?.ToLocalTime():dd/MM HH:mm}", $"{sc?.Points ?? 0} QSO-Punkte × {sc?.Mults ?? 0} Multiplikatoren · seit {_s.ContestStartUtc?.ToLocalTime():dd/MM HH:mm}"));
            }
            // 599 · NEXT
            _nextCard.IsVisible = PileActive && _s.Show599 && AppSettings.InSunKey(_s.Where599);
            if (HfSunSdr.Brand.OnlyIcom && _cardsHost != null)
                _cardsHost.IsVisible =
                    _dxCard.IsVisible ||
                    _contestCard.IsVisible ||
                    _nextCard.IsVisible;
            _n2.Text = _reports.Count > 1 ? Qrg(_reports[1].hz) : "—";
            _n1.Text = _reports.Count > 0 ? Qrg(_reports[0].hz) : "—";
            _nNext.Text = _strip.NextHz > 0 ? Qrg(_strip.NextHz) : "—";
        }
        private readonly TextBlock _skimInfo;
        private ToggleButton? _skimOn;
        private readonly Button _opacity;
        private double _opacityValue;

        // clic: 100 → 85 → 70 → … → 25 % e di nuovo 100 %; rotella del mouse: passi del 5 %
        private void StepOpacity(double delta, bool wrap)
        {
            double v = Math.Round(_opacityValue + delta, 2);
            if (v < 0.15) v = wrap ? 1 : 0.15;
            _opacityValue = Math.Clamp(v, 0.15, 1);
            ApplyOpacity();
        }
        private readonly SolidColorBrush _rootBrush = new(Color.FromRgb(10, 14, 20));

        private void ApplyOpacity()
        {
            _s.BackgroundOpacity = _opacityValue;
            var bc = Color.FromUInt32(_s.BackgroundColor | 0xFF000000u);
            _rootBrush.Color = Color.FromArgb((byte)Math.Round(255 * _opacityValue), bc.R, bc.G, bc.B);
            _wf.BitmapOpacity = Math.Max(0.35, _opacityValue);
            ToolTip.SetTip(_opacity, Lang.T($"Sfondo opaco al {_opacityValue * 100:0} % (clic o rotella per la trasparenza)", $"Background {_opacityValue * 100:0} % opaque (click or wheel for transparency)", $"Fondo {_opacityValue * 100:0} % opaco (clic o rueda para la transparencia)", $"Fond opaque à {_opacityValue * 100:0} % (clic ou molette pour la transparence)", $"Фон {_opacityValue * 100:0} % непрозрачный (щелчок или колесо — прозрачность)", $"Hintergrund {_opacityValue * 100:0} % deckend (Klick oder Mausrad für Transparenz)"));
        }

        private static ToggleButton Seg(string text, bool on) => new() { Content = text, IsChecked = on, Padding = new Thickness(7, 1), FontSize = 11 };

        private static TextBlock Cell(string path, int col, IBrush brush)
        {
            var t = new TextBlock { Foreground = brush, TextTrimming = TextTrimming.CharacterEllipsis, [!TextBlock.TextProperty] = new Binding(path) };
            Grid.SetColumn(t, col);
            return t;
        }

        /// <summary>
        /// Doppio clic su un segnale dello skimmer: la radio va lì, si passa alla decodifica e nel testo compare
        /// prima quello che lo skimmer aveva già decodificato su quella frequenza.
        /// </summary>
        private bool SameIcomSkimmerRow(
            SkimmerRow row, IcomClient radio)
        {
            return _icomSkimmerSelection is { } selected &&
                ReferenceEquals(selected.Row, row) &&
                ReferenceEquals(selected.Radio, radio) &&
                selected.SubIq == radio.SubIqActive;
        }

        private void CaptureIcomSkimmerFields(
            SkimmerRow row, IcomClient radio,
            string? call = null,
            string? name = null,
            string? myRst = null)
        {
            if (row.FrequencyHz <= 0) return;

            string nextCall = (call ?? _call.Text ?? "")
                .Trim().ToUpperInvariant();

            string nextName = name ?? _nameBox.Text ?? "";

            string nextHis = _rstBox.Text ?? "599";

            string nextMy = myRst ?? _myRstBox.Text ?? "599";

            if (call != null)
            {
                _icomSkimmerSelection = new IcomSkimmerSelection(
                    row, radio, radio.SubIqActive);
            }

            _icomSkimmerRestore =
                !string.Equals(nextCall, _s.Call,
                    StringComparison.OrdinalIgnoreCase)
                ? (nextCall, nextName, nextHis, nextMy)
                : null;

            if (call != null) _call.Text = nextCall;
            if (name != null) _nameBox.Text = nextName;
            if (myRst != null) _myRstBox.Text = nextMy;
        }

        private void CaptureIcomSkimmerWord(
            SkimmerRow row, IcomClient radio,
            TextBlock decoded, Avalonia.Point position)
        {
            string text = decoded.Text ?? "";

            if (text.Length == 0) return;

            var point = new Avalonia.Point(
                position.X - decoded.Padding.Left,
                position.Y - decoded.Padding.Top);

            var layout = decoded.TextLayout;
            var hit = layout.HitTestPoint(point);

            if (hit.TextPosition < 0 ||
                hit.TextPosition > text.Length)
                return;

            int i = Math.Clamp(hit.TextPosition, 0, text.Length - 1);

            static bool InWord(char ch) =>
                char.IsAsciiLetterOrDigit(ch) || ch == '/';

            if (!InWord(text[i]) && i > 0 && InWord(text[i - 1]))
                i--;

            if (!InWord(text[i])) return;

            int a = i, b = i;

            while (a > 0 && InWord(text[a - 1])) a--;
            while (b + 1 < text.Length && InWord(text[b + 1])) b++;

            bool overWord = layout.HitTestTextRange(
                a, b - a + 1).Any(box =>
                    point.X >= box.Left &&
                    point.X <= box.Right &&
                    point.Y >= box.Top - 2 &&
                    point.Y <= box.Bottom + 2);

            if (!overWord) return;

            string word = text[a..(b + 1)]
                .Trim('/').ToUpperInvariant();

            // RST has priority: 5NN, 57N, 55N, etc.

            if (NormalizeMyRst(word) is { } report)
            {
                CaptureIcomSkimmerFields(
                    row, radio, myRst: report);

                Flash($"MYRST: {report}", 3);
                return;
            }

            // Callsign: manual selection, even if unverified.

            if (word.Any(char.IsAsciiDigit))
            {
                if (!word.Any(char.IsAsciiLetter)) return;

                string chosen = word;

                if (_engine.Cty is { } cty)
                {
                    var result = cty.Check(word);
                    if (result.Valid) chosen = result.Call;
                }

                CaptureIcomSkimmerFields(
                    row, radio, call: chosen);

                Flash($"CALL: {chosen}", 3);
                return;
            }

            // NAME candidate

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                    word, "^[A-Z]{2,24}$"))
                return;

            const string excluded =
                " CQ DE TU TNX TKS R RR UR RST NAME IS MY SKIMMER FROM TX RX HW BK K KN SK AR AS GM GA GE GN OM YL XYL QSL QTH QRM QRN QSB QRS QRZ QRL QSY QRT QRP PSE AGN RIG ANT WX FB DX TEST CONTEST UP DOWN SAME HERE FOR AND THE YOU GOOD VERY NICE BEST HPE CU FER BT NNN NN ";

            if (excluded.Contains(" " + word + " ")) return;

            CaptureIcomSkimmerFields(
                row, radio, name: word);

            Flash($"NAME: {word}", 3);
        }

        internal async void OpenFromSkimmer(SkimmerRow r, bool openDecode = true, string? pickedCall = null)
        {
            if (r.FrequencyHz <= 0) return;

            string? chosenCall = pickedCall ?? r.Call;

            if (_engine.Tci is IcomClient icom && icom.SupportsSubIq)
            {
                if (pickedCall == null &&
                    SameIcomSkimmerRow(r, icom) &&
                    !string.IsNullOrWhiteSpace(_call.Text))
                {
                    chosenCall = _call.Text.Trim();
                }
                if (!icom.Ready || icom.Trx || !icom.IqActive
                    || icom.SubIqRequested != icom.SubIqActive
                        || _engine.SkimmerSubIq != icom.SubIqActive)
                    return;

                if (icom.SubIqActive)
                {
                    long oldSubHz = icom.SubRxHz;

                    if (!await icom.SetSubRxFreqAsync(r.FrequencyHz))
                    {
                        Flash("SUB tuning blocked", 3, error: true);
                        return;
                    }


                    if (_s.ClearOnQsy &&
                        Math.Abs(oldSubHz - r.FrequencyHz) >= QsyMinHz)
                        ClearDecode();

                    CopyFromSkimmer(r.FrequencyHz, chosenCall, r.FullText);
                    _afcHold = DateTime.UtcNow.AddSeconds(2);
                    if (openDecode) ShowTab(0);
                    _rxScroll.ScrollToEnd();
                    return;
                }

                if (!icom.CatOnline || icom.XfcBusy ||
                    !_engine.TxQueueEmpty ||
                    r.FrequencyHz > 60000000)
                {
                    Flash("MAIN tuning blocked", 3, error: true);
                    return;
                }

                long oldMainHz = icom.FreqA;

                _afcHold = DateTime.UtcNow.AddSeconds(2);
                SelfQsy();

                if (!await icom.SetFreqAAsync(r.FrequencyHz))
                {
                    Flash("MAIN tuning blocked", 3, error: true);
                    return;
                }


                if (_s.ClearOnQsy &&
                    Math.Abs(oldMainHz - r.FrequencyHz) >= QsyMinHz)
                    ClearDecode();

                CopyFromSkimmer(r.FrequencyHz, chosenCall, r.FullText);

                if (openDecode) ShowTab(0);

                _rxScroll.ScrollToEnd();
                return;
            }

            if (!string.IsNullOrEmpty(chosenCall)) _call!.Text = chosenCall;
            // nella decodifica: prima il testo che lo skimmer aveva già decodificato su quella frequenza,
            // poi continua la decodifica dal vivo (lo skimmer resta acceso dietro, l'elenco non si perde)
            // con il cambio di frequenza lo schermo si pulisce (se l'opzione è accesa) e riparte dal testo dello skimmer
            if (_s.ClearOnQsy && Math.Abs((_engine.Tci?.FreqA ?? 0) - r.FrequencyHz) >= QsyMinHz) ClearDecode();
            CopyFromSkimmer(r.FrequencyHz, chosenCall, r.FullText);
            ShowTab(0);
            _rxScroll.ScrollToEnd();
            if (_engine.Tci != null)
            {
                _afcHold = DateTime.UtcNow.AddSeconds(2);
                SelfQsy();
                await _engine.Tci.SetFreqAAsync(r.FrequencyHz);
                await CenterOnClickAsync(r.FrequencyHz);
            }
            }

        /// <summary>Solo MB1, con la casella accesa: se la stazione cliccata è lontana dal centro del panorama, porta lì anche il centro (DDS) di ExpertSDR3.</summary>
        private async System.Threading.Tasks.Task CenterOnClickAsync(long hz)
        {
            if (!_s.IsMb1 || !_s.CenterOnClick || hz <= 0) return;
            if (_engine.Tci is not HfSunSdr.Tci.TciClient tci || tci.DdsHz <= 0) return;
            long limit = Math.Clamp(_s.CenterOnClickKHz, 1, 100) * 1000L;
            if (Math.Abs(hz - tci.DdsHz) <= limit) return;
            Engine.LogToFile($"Clic su {hz} Hz, a più di {limit / 1000} kHz dal centro: centro del panorama {tci.DdsHz} → {hz} Hz");
            await tci.SetDdsAsync(hz);
        }

        /// <summary>Aggiunge allo schermo di decodifica il testo che lo skimmer aveva già decodificato su quella frequenza.</summary>
        private void CopyFromSkimmer(long hz, string? call, string text)
        {
            string head = Lang.T($"[{Qrg(hz)}{(string.IsNullOrEmpty(call) ? "" : " " + call)} dallo skimmer]", $"[{Qrg(hz)}{(string.IsNullOrEmpty(call) ? "" : " " + call)} from the skimmer]", $"[{Qrg(hz)}{(string.IsNullOrEmpty(call) ? "" : " " + call)} desde el skimmer]", $"[{Qrg(hz)}{(string.IsNullOrEmpty(call) ? "" : " " + call)} depuis le skimmer]", $"[{Qrg(hz)}{(string.IsNullOrEmpty(call) ? "" : " " + call)} из скиммера]", $"[{Qrg(hz)}{(string.IsNullOrEmpty(call) ? "" : " " + call)} vom Skimmer]");
            if (_rxText.Length > 0 && _rxText[^1] != '\n') _rxText.Append('\n');
            _rxText.Append(head).Append(' ').Append(text.Trim()).Append('\n');
            _rxPending.Text = "";
            RenderRx();
            _wf.ClearChars();
            _rxScroll.ScrollToEnd();
        }

        private int _tabBeforeMacro;

        private void ShowTab(int tab)
        {
            if (tab == 2) _cq.Stop(CqRepeat.StopReason.User);
            if (tab == 2 && !_macroPanel.IsVisible) { _tabBeforeMacro = _skimPanel.IsVisible ? 1 : 0; _macroPanel.BeginEdit(); }
            _tabDecode.IsChecked = tab == 0;
            _tabSkim.IsChecked = tab == 1;
            _tabMacro.IsChecked = tab == 2;
            _decodePanel.IsVisible = tab == 0;
            _skimPanel.IsVisible = tab == 1;
            _macroPanel.IsVisible = tab == 2;
            // i tasti DX Alert / Pile Up / Contest seguono la scheda (decodifica o skimmer)
            var host = tab == 1 ? _modeHostSkim : tab == 0 ? _modeHostDecode : null;
            if (host != null && _modeBox.Parent != host)
            {
                (_modeBox.Parent as Panel)?.Children.Remove(_modeBox);
                host.Children.Add(_modeBox);
            }
            // lo skimmer si accende aprendo la sua scheda e poi resta acceso anche nella decodifica e nelle macro:
            // l'elenco, gli spot verdi e i 599 continuano ad arrivare. Si spegne solo con il suo tasto.
            if (tab == 1 && !_engine.SkimmerOn) SetSkimmerOn(true);
        }

        private Window? _dxClusterWindow;

        private bool _dxClusterTuning;

        private async System.Threading.Tasks.Task OpenDxClusterSpotAsync(
            HfSunSdr.Spots.ClusterSpot spot)
        {
            if (_dxClusterTuning) return;

            if (_engine.Tci is not IcomClient radio ||
                !radio.SupportsSubIq ||
                !radio.Ready || !radio.CatOnline ||
                !_engine.TxQueueEmpty ||
                radio.Trx || radio.Split ||
                radio.XfcBusy || radio.Xit ||
                radio.DualWatch || SubIqGuard ||
                radio.SubSelected != false)
            {
                Flash("DX Cluster: select MAIN RX, SPLIT and DUAL-W OFF", 4, error: true);
                return;
            }

            if (spot.FrequencyHz < 1000000 ||
                spot.FrequencyHz > 60000000)
                return;

            _dxClusterTuning = true;

            try
            {
                long oldHz = radio.FreqA;

                _afcHold = DateTime.UtcNow.AddSeconds(3);
                SelfQsy();

                if (!await radio.TuneDxClusterAsync(spot.FrequencyHz))
                {
                    Flash("DX Cluster tuning blocked", 3, error: true);
                    return;
                }

                for (int i = 0; i < 15 &&
                    radio.FreqA != spot.FrequencyHz; i++)
                {
                    await System.Threading.Tasks.Task.Delay(100);

                    if (!ReferenceEquals(_engine.Tci, radio) ||
                        !radio.CatOnline || radio.Trx)
                        return;
                }

                if (!ReferenceEquals(_engine.Tci, radio) ||
                    !radio.CatOnline || radio.Trx ||
                    radio.FreqA != spot.FrequencyHz)
                {
                    Flash("DX Cluster frequency not confirmed", 4, error: true);
                    return;
                }

                SelfQsy();
                _afcHold = DateTime.UtcNow.AddSeconds(2);

                SetIcomCallPreservingFields(spot.Call);

                if (_s.ClearOnQsy &&
                    Math.Abs(oldHz - spot.FrequencyHz) >= QsyMinHz)
                    ClearDecode();

                ShowTab(0);

                Flash($"DX CLUSTER: {spot.Call}  {Qrg(spot.FrequencyHz)}", 4);
            }
            finally
            {
                _dxClusterTuning = false;
            }
        }

        private void OpenDxClusterWindow()
        {
            if (_dxClusterWindow is { } existing)
            {
                existing.Activate();
                return;
            }

            var win = new Window
            {
                Title = "CWK - DX Cluster",
                Width = 800,
                Height = 420,
                MinWidth = 600,
                MinHeight = 250,
                Topmost = true,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var status = new TextBlock
            {
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(6, 4)
            };

            var connect = new Button
            {
                Content = "Connect",
                Padding = new Thickness(8, 3)
            };

            var topmost = new CheckBox
            {
                Content = "Always on top",
                IsChecked = true
            };

            topmost.Click += (_, _) =>
                win.Topmost = topmost.IsChecked == true;

            connect.Click += (_, _) =>
            {
                _s.ClusterOn = !_s.ClusterOn;
                _cluster.IsChecked = _s.ClusterOn;
                _dirty = true;
                _engine.StartCluster();
            };

            var controls = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                Margin = new Thickness(6)
            };

            controls.Children.Add(connect);
            controls.Children.Add(topmost);
            controls.Children.Add(status);

            var cwOnly = new CheckBox
            {
                Content = "CW candidates",
                IsChecked = true
            };

            var bandOnly = new CheckBox
            {
                Content = "Current band",
                IsChecked = false
            };

            ToolTip.SetTip(cwOnly,
                "Estimate CW spots from frequency and comment");

            ToolTip.SetTip(bandOnly,
                "Show only the current MAIN RX band");

            var filters = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 12,
                Margin = new Thickness(6, 0, 6, 3)
            };

            filters.Children.Add(cwOnly);
            filters.Children.Add(bandOnly);

            static (long Low, long High, long CwHigh) BandOf(long hz)
            {
                return hz switch
                {
                    >= 1800000 and <= 2000000 =>
                        (1800000L, 2000000L, 1850000L),
                    >= 3500000 and <= 4000000 =>
                        (3500000L, 4000000L, 3570000L),
                    >= 7000000 and <= 7300000 =>
                        (7000000L, 7300000L, 7070000L),
                    >= 10100000 and <= 10150000 =>
                        (10100000L, 10150000L, 10135000L),
                    >= 14000000 and <= 14350000 =>
                        (14000000L, 14350000L, 14070000L),
                    >= 18068000 and <= 18168000 =>
                        (18068000L, 18168000L, 18100000L),
                    >= 21000000 and <= 21450000 =>
                        (21000000L, 21450000L, 21070000L),
                    >= 24890000 and <= 24990000 =>
                        (24890000L, 24990000L, 24915000L),
                    >= 28000000 and <= 29700000 =>
                        (28000000L, 29700000L, 28070000L),
                    >= 50000000 and <= 54000000 =>
                        (50000000L, 54000000L, 50100000L),
                    _ => (0L, 0L, 0L)
                };
            }

            static bool IsCwCandidate(
                HfSunSdr.Spots.ClusterSpot spot)
            {
                string comment = spot.Comment ?? "";

                var options =
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase;

                if (System.Text.RegularExpressions.Regex.IsMatch(
                    comment,
                    @"\b(?:FT8|FT4|RTTY|PSK\d*|JS8|SSB|USB|LSB|FM|AM|SSTV|DIGITAL|PHONE)\b",
                    options))
                    return false;

                var band = BandOf(spot.FrequencyHz);

                if (band.Low == 0) return false;

                if (System.Text.RegularExpressions.Regex.IsMatch(
                    comment, @"\b(?:CW|WPM)\b", options))
                    return true;

                if (spot.FrequencyHz >= 1907500 &&
                    spot.FrequencyHz <= 1912500)
                    return true;

                return spot.FrequencyHz < band.CwHigh;
            }

            Grid MakeRow(string utc, string freq,
                string call, string comment, string spotter,
                bool header = false)
            {
                var row = new Grid
                {
                    ColumnDefinitions =
                        new ColumnDefinitions("58,95,100,*,100"),
                    MinWidth = 550,
                    Margin = new Thickness(4, 1)
                };

                string[] values =
                    { utc, freq, call, comment, spotter };

                for (int i = 0; i < values.Length; i++)
                {
                    var cell = new TextBlock
                    {
                        Text = values[i],
                        FontFamily = Mono,
                        FontSize = 12,
                        Margin = new Thickness(3, 1),
                        TextTrimming = TextTrimming.CharacterEllipsis
                    };

                    if (header)
                    {
                        cell.FontWeight = FontWeight.Bold;
                        cell.Foreground = Brushes.LightSkyBlue;
                    }
                    else if (i == 2)
                    {
                        cell.Foreground = Brushes.Gold;
                        cell.FontWeight = FontWeight.Bold;
                    }

                    Grid.SetColumn(cell, i);
                    row.Children.Add(cell);
                }

                return row;
            }

            var headerRow = MakeRow(
                "RX UTC", "kHz", "CALL", "COMMENT", "SPOTTER", true);

            var spots = new ListBox
            {
                FontFamily = Mono,
                FontSize = 12
            };

            spots.ContainerPrepared += (_, e) =>
            {
                if (e.Container is ListBoxItem item)
                {
                    item.MinHeight = 0;
                    item.Height = 22;
                    item.Padding = new Thickness(0);
                    item.Margin = new Thickness(0);
                    item.HorizontalContentAlignment =
                        HorizontalAlignment.Stretch;
                }
            };

            spots.ItemTemplate =
                new FuncDataTemplate<HfSunSdr.Spots.ClusterSpot>((r, _) =>
                {
                    if (r == null) return new TextBlock();

                    var row = MakeRow(
                        r.Utc.ToString("HH:mm"),
                        (r.FrequencyHz / 1000.0).ToString(
                            "0.0##",
                            System.Globalization.CultureInfo.InvariantCulture),
                        r.Call, r.Comment, r.Spotter);

                    row.Background = Brushes.Transparent;

                    row.Tapped += (_, e) =>
                    {
                        e.Handled = true;
                        SetIcomCallPreservingFields(r.Call);
                        Flash($"CALL: {r.Call}", 3);
                    };

                    row.DoubleTapped += async (_, e) =>
                    {
                        e.Handled = true;
                        await OpenDxClusterSpotAsync(r);
                    };

                    ToolTip.SetTip(row,
                        "Click: capture callsign | Double-click: tune MAIN RX");

                    return row;
                });

            var panel = new DockPanel();

            DockPanel.SetDock(controls, Dock.Top);
            DockPanel.SetDock(filters, Dock.Top);
            DockPanel.SetDock(headerRow, Dock.Top);

            panel.Children.Add(controls);
            panel.Children.Add(filters);
            panel.Children.Add(headerRow);
            panel.Children.Add(spots);

            win.Content = panel;

            var previous =
                new List<HfSunSdr.Spots.ClusterSpot>();

            void RefreshSpots()
            {
                var cl = _engine.Cluster;

                connect.Content =
                    _s.ClusterOn ? "Disconnect" : "Connect";

                if (cl == null)
                {
                    status.Text = "Cluster OFF";
                    status.Foreground = Brushes.Gray;
                    if (previous.Count != 0)
                    {
                        previous.Clear();
                        spots.ItemsSource = null;
                    }
                    return;
                }

                var allRows = cl.Spots(1000000, 60000000);

                var currentBand =
                    BandOf(_engine.Tci?.FreqA ?? 0L);

                var rows = allRows
                    .Where(r =>
                        (cwOnly.IsChecked != true ||
                         IsCwCandidate(r)) &&
                        (bandOnly.IsChecked != true ||
                         (currentBand.Low > 0 &&
                          r.FrequencyHz >= currentBand.Low &&
                          r.FrequencyHz <= currentBand.High)))
                    .OrderByDescending(r => r.Utc)
                    .ToList();

                status.Text = cl.Connected
                    ? $"Connected | {cl.Host}:{cl.Port} | {rows.Count}/{allRows.Count} spots"
                    : $"Waiting | {cl.Host}:{cl.Port}";

                status.Foreground = cl.Connected
                    ? Brushes.LightGreen : Brushes.Orange;

                ToolTip.SetTip(status, cl.Status);

                if (spots.IsPointerOver && previous.Count > 0)
                    return;

                if (!previous.SequenceEqual(rows))
                {
                    previous = rows;
                    spots.ItemsSource = rows;
                }
            }

            cwOnly.Click += (_, _) => RefreshSpots();
            bandOnly.Click += (_, _) => RefreshSpots();

            var timer = new Avalonia.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            timer.Tick += (_, _) => RefreshSpots();

            win.Closed += (_, _) =>
            {
                timer.Stop();

                if (ReferenceEquals(_dxClusterWindow, win))
                    _dxClusterWindow = null;
            };

            _dxClusterWindow = win;

            RefreshSpots();
            timer.Start();
            win.Show(this);
        }

        private void SetSkimmerOn(bool on)
        {
            _s.SkimmerOn = on;
            _dirty = true;
            if (_engine.SkimmerOn != on) _engine.SetSkimmer(on);
            if (_skimOn != null)
            {
                _skimOn.IsChecked = on;
                if (HfSunSdr.Brand.OnlyIcom)
                    _skimOn.Content = on ? "ON" : "OFF";
            }
            _tabSkim.Content = "Skimmer";
        }

        private bool _dirty;

        private void ApplySettings()
        {
            Engine.Detailed = _s.DetailedLog;
            _strip.DragMovesCenter = _s.MoveDdsCenter && _s.IsExpertSdr;
            var rx = _engine.Receiver;
            rx.AutoTrack = _s.AutoTrack;
            rx.UseDeep = _s.UseDeep;
            rx.SetWidth(_s.FilterHz);
            rx.SetPitch(_s.PitchHz);
            rx.Decoder.ThresholdFactor = _s.Threshold;
            rx.Decoder.FixedWpm = _s.FixedRxWpm;
            _wf.PitchHz = _s.PitchHz;
            _wf.Intensity = _s.Intensity;
            _wf.White = _s.WaterfallWhite; _white.Value = _s.WaterfallWhite;
            _wf.InvalidateVisual();
            ApplyZoom();
            _afc.IsChecked = _s.AutoCenter;
            if (_engine.Skimmer is { } sk) { sk.DetectDb = _s.SkimmerDetectDb; sk.Mirror = _s.SkimmerMirror; sk.MaxDeepChannels = _s.SkimmerDeepChannels; sk.DeepModel = _s.UseDeep ? _engine.Model : null; }
            ApplyLook();
            RefreshMacros();
        }

        /// <summary>Tasto Collega / Scollega: testo e suggerimento secondo lo stato.</summary>
        private void UpdateLink()
        {
            bool on = _engine.Tci != null;
            _link.Content = on ? Lang.T("Scollega", "Disconnect", "Desconectar", "Déconnecter", "Отключить", "Trennen") : Lang.T("Collega", "Connect", "Conectar", "Connecter", "Подключить", "Verbinden");
            ToolTip.SetTip(_link, on
                ? Lang.T($"Chiude il collegamento con {HfSunSdr.Brand.RadioApp} senza chiudere {HfSunSdr.Brand.Name}", $"Closes the link to {HfSunSdr.Brand.RadioApp} without closing {HfSunSdr.Brand.Name}", $"Cierra el enlace con {HfSunSdr.Brand.RadioApp} sin cerrar {HfSunSdr.Brand.Name}", $"Ferme la liaison avec {HfSunSdr.Brand.RadioApp} sans fermer {HfSunSdr.Brand.Name}", $"Закрывает связь с {HfSunSdr.Brand.RadioApp}, не закрывая {HfSunSdr.Brand.Name}", $"Schließt die Verbindung zu {HfSunSdr.Brand.RadioApp}, ohne {HfSunSdr.Brand.Name} zu schließen")
                : Lang.T($"Si collega a {HfSunSdr.Brand.RadioApp} con le impostazioni di ⚙", $"Connects to {HfSunSdr.Brand.RadioApp} with the settings in ⚙", $"Se conecta a {HfSunSdr.Brand.RadioApp} con la configuración de ⚙", $"Se connecte à {HfSunSdr.Brand.RadioApp} avec les paramètres de ⚙", $"Подключается к {HfSunSdr.Brand.RadioApp} с настройками из ⚙", $"Verbindet mit {HfSunSdr.Brand.RadioApp} mit den Einstellungen aus ⚙"));
            _link.Foreground = on ? Brushes.LightGray : Brushes.LightGreen;
        }

        /// <summary>Carattere, dimensioni e colore del testo scelti in ⚙ › Aspetto.</summary>
        private void ApplyLook()
        {
            FontFamily f = Mono;
            if (!string.IsNullOrWhiteSpace(_s.TextFont)) { try { f = new FontFamily(_s.TextFont + ", " + Mono.Name); } catch { } }
            _rx.FontFamily = f;
            bool big = _s.BigText;
            _rx.FontSize = Math.Clamp(big ? Math.Max(_s.DecodeFontSize, 22) : _s.DecodeFontSize, 8, 48);
            _rx.FontWeight = big ? FontWeight.SemiBold : FontWeight.Normal;
            _wf.TextScale = big ? 1.5 : 1;
            if (_decodePanel is Grid dpg && dpg.RowDefinitions.Count > 0)
                dpg.RowDefinitions[0].Height = new GridLength(big ? Math.Max(_s.WaterfallHeight, 180) : _s.WaterfallHeight);
            _info599.FontSize = big ? 15 : 11;
            _newBrush.Color = Color.FromUInt32(_s.WorkedNewColor | 0xFF000000u);
            _bandBrush.Color = Color.FromUInt32(_s.WorkedBandColor | 0xFF000000u);
            _dupeBrush.Color = Color.FromUInt32(_s.WorkedDupeColor | 0xFF000000u);
            _wf.InvalidateVisual();
            _textBrush.Color = Color.FromUInt32(_s.TextColor | 0xFF000000u);
            if (_opacity != null) ApplyOpacity();   // colore dello sfondo scelto in ⚙ Visualizzazione
            _rx.Foreground = _textBrush;
            _skimList.FontFamily = f;
            _skimList.FontSize = Math.Clamp(big ? Math.Max(_s.SkimFontSize, 16) : _s.SkimFontSize, 8, 36);
            _tx.FontFamily = f;
            foreach (var b in _macroButtons)
            {
                if (b == null) continue;
                b.FontSize = Math.Clamp(_s.MacroFontSize, 8, 28);
                // i tasti restano col carattere dell'interfaccia finché non se ne sceglie uno
                if (string.IsNullOrWhiteSpace(_s.TextFont)) b.ClearValue(Button.FontFamilyProperty); else b.FontFamily = f;
            }
            UpdateCqLook();
        }

        private void RefreshMacros()
        {
            // tenendo premuto Maiusc i tasti mostrano il secondo banco (Maiusc + F1…F8)
            for (int i = 0; i < 8; i++)
            {
                var m = _s.ActiveMacros[_shiftBank ? i + 8 : i];
                var other = _s.ActiveMacros[_shiftBank ? i : i + 8];
                string Label(CwMacro x) => _s.ToFriendly(x.Name);
                _macroButtons[i].Content = $"{(_shiftBank ? "⇧" : "")}F{i + 1} {Label(m)}";
                _macroButtons[i].Foreground = _shiftBank ? Brushes.LightSkyBlue : Brushes.White;
                ToolTip.SetTip(_macroButtons[i], (string.IsNullOrWhiteSpace(m.Text) ? Lang.T("(vuota)", "(empty)", "(vacía)", "(vide)", "(пусто)", "(leer)") : _s.ToFriendly(m.Text)) +
                    $"\n{(_shiftBank ? "" : "⇧")}F{i + 1} {Label(other)}: {(string.IsNullOrWhiteSpace(other.Text) ? Lang.T("(vuota)", "(empty)", "(vacía)", "(vide)", "(пусто)", "(leer)") : _s.ToFriendly(other.Text))}");
            }
            UpdateCqLook();
        }

        private void SetShiftBank(bool on)
        {
            if (_shiftBank == on) return;
            _shiftBank = on;
            RefreshMacros();
        }

        // F1–F8 ed Esc funzionano anche con il cursore nella casella di testo
        private void OnKeyTunnel(object? sender, KeyEventArgs e)
        {
            if (e.Key is Key.LeftShift or Key.RightShift) SetShiftBank(true);
            if (HfSunSdr.Brand.OnlyIcom && e.Key == Key.F1 &&
                (e.KeyModifiers & KeyModifiers.Control) != 0 &&
                (e.KeyModifiers & KeyModifiers.Shift) == 0)
            { ToggleCq(); e.Handled = true; }
            else if (e.Key >= Key.F1 && e.Key <= Key.F8) { SendMacro(e.Key - Key.F1 + ((e.KeyModifiers & KeyModifiers.Shift) != 0 ? 8 : 0)); e.Handled = true; }
            else if (e.Key == Key.Escape) { StopTx(); e.Handled = true; }
            else if ((e.KeyModifiers & KeyModifiers.Control) != 0 && e.Key == Key.Enter) { LogQso(); e.Handled = true; }
            else if ((e.KeyModifiers & KeyModifiers.Control) != 0 && e.Key == Key.Delete) { ClearDecode(); e.Handled = true; }
            else if ((e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Meta)) != 0 && e.Key is Key.OemPlus or Key.Add) { StepZoom(1); e.Handled = true; }
            else if ((e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Meta)) != 0 && e.Key is Key.OemMinus or Key.Subtract) { StepZoom(-1); e.Handled = true; }
            else if ((e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Meta)) != 0 && e.Key is Key.D0 or Key.NumPad0) { StepZoom(0); e.Handled = true; }
        }

        private void OnKey(object? sender, KeyEventArgs e) { }

        /// <summary>Ingrandimento effettivo: quello scelto, o in automatico secondo la larghezza dello schermo.</summary>
        private double Zoom
        {
            get
            {
                if (_s.UiScale > 0) return _s.UiScale;
                // automatico: Windows scala già con i DPI; se lo schermo resta molto largo in punti logici
                // (4K al 100 %, 1440p al 100 % su un monitor grande) si ingrandisce un po'
                var sc = Screens.ScreenFromWindow(this) ?? Screens.Primary;
                if (sc == null) return 1;
                double logical = sc.Bounds.Width / sc.Scaling;
                return logical >= 3400 ? 1.75 : logical >= 2500 ? 1.4 : logical >= 1900 ? 1.15 : 1;
            }
        }

        internal void ApplyZoom()
        {
            if (_zoomHost == null) return;
            double z = Zoom;
            _zoomHost.LayoutTransform = Math.Abs(z - 1) < 0.01 ? null : new ScaleTransform(z, z);
        }

        private void StepZoom(int dir)
        {
            double z = dir == 0 ? 1 : Math.Clamp(Math.Round((Zoom + dir * 0.1) * 10) / 10, 0.8, 3);
            _s.UiScale = z; _dirty = true;
            ApplyZoom();
            _flash = $"Zoom {z * 100:0} %"; _flashUntil = DateTime.UtcNow.AddSeconds(3); _status.Text = _flash;
        }

        private void SendMacro(int i)
        {
            CqOtherSend();
            if (HfSunSdr.Brand.OnlyIcom &&
                !(_engine.Tci is IcomClient ic && ic.CatOnline))
            {
                Flash("CAT OFF: CW TX blocked", 4, error: true);
                return;
            }
            var m = _s.ActiveMacros[i];
            if (string.IsNullOrWhiteSpace(m.Text)) return;
            if (_s.MyCall.Length == 0 && m.Text.Contains("{MYCALL}", StringComparison.OrdinalIgnoreCase))
            {
                Flash(Lang.T("Scrivi prima il tuo nominativo in ⚙ › Operatore", "First enter your callsign in ⚙ › Operator", "Primero introduce tu indicativo en ⚙ › Operador", "Saisissez d'abord votre indicatif dans ⚙ › Opérateur", "Сначала введите свой позывной в ⚙ › Оператор", "Gib zuerst dein Rufzeichen in ⚙ › Operator ein"), 6, error: true);
                return;
            }
            if ((_s.CqZone.Length == 0 || _s.ItuZone.Length == 0) && _engine.Cty?.Lookup(_s.MyCall) is { } me) { _s.CqZone = me.CqZone.ToString("D2", CultureInfo.InvariantCulture); _s.ItuZone = me.ItuZone.ToString("D2", CultureInfo.InvariantCulture); }
            if (!HfSunSdr.Brand.OnlyIcom)
            {
                if (AutoOn && i == 0)
                {
                    AutoStartCq(_s.Expand(m.Text));
                    return;
                }
                AutoManual();
            }

            string macroText = m.Text;

            if (HfSunSdr.Brand.OnlyIcom)
            {
                string hisName = (_nameBox.Text ?? "").Trim().ToUpperInvariant();
                string rst = (_rstBox.Text ?? "").Trim();

                if (macroText.Contains("{HISRST}", StringComparison.OrdinalIgnoreCase))
                {
                    if (!System.Text.RegularExpressions.Regex.IsMatch(rst, @"^[1-5][1-9][1-9]$"))
                    {
                        Flash("Invalid RST: enter a valid CW report", 4, error: true);
                        _rstBox.Focus();
                        return;
                    }

                    macroText = macroText.Replace("{HISRST}", rst,
                        StringComparison.OrdinalIgnoreCase);
                }

                if (macroText.Contains("{HISNAME}", StringComparison.OrdinalIgnoreCase))
                {
                    if (hisName.Length > 0 &&
                        !System.Text.RegularExpressions.Regex.IsMatch(hisName, @"^[A-Z]+(?:[ -][A-Z]+)*$"))
                    {
                        Flash("Invalid operator name", 4, error: true);
                        _nameBox.Focus();
                        return;
                    }

                    macroText = macroText.Replace("{HISNAME}", hisName,
                        StringComparison.OrdinalIgnoreCase);
                }
            }

            string expanded = _s.Expand(macroText);

            if (HfSunSdr.Brand.OnlyIcom)
                expanded = System.Text.RegularExpressions.Regex
                    .Replace(expanded, @"[ \t]+", " ").Trim();

            SendText(expanded);

            // in modo contest il progressivo sale solo quando il QSO si registra
            if (!_s.ContestMode && m.Text.Contains("{NR}", StringComparison.OrdinalIgnoreCase)) _s.Nr++;
        }

        private async void SendText(string text)
        {
            if (_cqSending && _cqCts != null)
            {
                _cqSendTask = CqDispatchAsync(text, _cqCts.Token);
                return;
            }

            CqOtherSend();
            if (CqDispatchPending)
            {
                Flash("CQ stopping: try again in a moment", 3, error: true);
                return;
            }

            _cqManualSendPending++;
            try { await SendTextCoreAsync(text); }
            finally { _cqManualSendPending--; }
        }

        private async System.Threading.Tasks.Task<bool> SendTextCoreAsync(
            string text, System.Threading.CancellationToken cqToken = default)
        {
            if (HfSunSdr.Brand.OnlyIcom &&
                !(_engine.Tci is IcomClient ic && ic.CatOnline))
            {
                Flash("CAT OFF: CW TX blocked", 4, error: true);
                return false;
            }
            var t = _engine.Tci;
            text = text.Trim();
            if (t == null || text.Length == 0 || !CqMaySend(cqToken, t)) return false;

            if (t is IcomClient paddleRadio &&
                paddleRadio.RemotePaddleTxBlocked)
            {
                Flash("CW TX blocked: paddle busy or fault",
                    4, error: true);
                return false;
            }
            if (!t.Ready) { Log(Lang.T("Radio non collegata: niente trasmissione", "Radio not connected: nothing sent", "Radio no conectada: no se ha enviado nada", "Radio non connectée : rien n'a été envoyé", "Трансивер не подключён: ничего не передано", "Funkgerät nicht verbunden: nichts gesendet")); return false; }
            if (t is IcomClient speedRadio &&
                speedRadio.SupportsSubIq)
                await SyncIcomKeyerSpeedAsync();
            if (!CqMaySend(cqToken, t)) return false;

            if (_sentWpm != _s.TxWpm || t.CwMacrosSpeed != _s.TxWpm)
            {
                await t.SetCwMacrosSpeedAsync(_s.TxWpm);
                if (!CqMaySend(cqToken, t)) return false;
                _sentWpm = _s.TxWpm;
            }
            // ritardo tra PTT e CW (relè dell'amplificatore), mandato quando cambia o se la radio ne ha un altro
            if (t.CwMacrosDelay != _s.PttDelayMs) await t.SetCwMacrosDelayAsync(_s.PttDelayMs);
            // «>» e «<» come in N1MM: ±2 WPM da quel punto; il testo va a pezzi, ognuno quando il precedente è finito
            if (!CqMaySend(cqToken, t)) return false;
            if (cqToken.CanBeCanceled && t is IcomClient cqRadio &&
                (cqRadio.CwRxDecodeBusy || !_engine.TxQueueEmpty)) return false;
            var parts = HfSunSdr.Morse.CwSpeed.Split(text, _s.TxWpm);
            if (parts.Count <= 1 || parts.TrueForAll(p => p.wpm == _s.TxWpm))
            {
                // dopo il testo c'è uno spazio: le macro di fila non si attaccano
                bool sent = await t.SendCwAsync(
                    string.Concat(parts.ConvertAll(
                        p => p.text)).Trim() + " ");

                if (!sent && HfSunSdr.Brand.OnlyIcom)
                {
                    Flash("CW TX blocked", 4, error: true);
                    return false;
                }

                _engine.TxQueueEmpty = false;
                return sent;
            }
            _txSeq?.Cancel();
            var cts = _txSeq = cqToken.CanBeCanceled
                ? System.Threading.CancellationTokenSource.CreateLinkedTokenSource(cqToken)
                : new System.Threading.CancellationTokenSource();

            _engine.IcomMacroSequenceActive =
                HfSunSdr.Brand.OnlyIcom && t is IcomClient;

            try
            {
                for (int i = 0; i < parts.Count && !cts.IsCancellationRequested; i++)
                {
                    var (seg, wpm) = parts[i];
                    if (t.CwMacrosSpeed != wpm) await t.SetCwMacrosSpeedAsync(wpm);
                    if (cts.IsCancellationRequested || !CqMaySend(cqToken, t)) return false;
                    var done = new System.Threading.Tasks.TaskCompletionSource();
                    void Empty() => done.TrySetResult();
                    t.CwQueueEmpty += Empty;
                    try
                    {
                          bool sent = await t.SendCwAsync(
                              i == parts.Count - 1
                                  ? seg.TrimEnd() + " " : seg);

                          if (!sent && HfSunSdr.Brand.OnlyIcom)
                          {
                              Flash("CW TX blocked", 4, error: true);
                              if (cqToken.CanBeCanceled) return false;
                              break;
                          }

                          _engine.TxQueueEmpty = false;
                        // al massimo il tempo del pezzo a quella velocità (50 punti per parola di 5 lettere) più un margine
                        double ms = seg.Length * 1200.0 / Math.Max(5, wpm) * 10 + 1500;
                        var completed = await System.Threading.Tasks.Task.WhenAny(done.Task, System.Threading.Tasks.Task.Delay((int)ms, cts.Token));
                        if (cqToken.CanBeCanceled &&
                            (completed != done.Task || cts.IsCancellationRequested)) return false;
                    }
                    finally { t.CwQueueEmpty -= Empty; }
                }
            }
            catch (OperationCanceledException) { return false; }
            finally
            {
                try
                {
                    if (_sentWpm != t.CwMacrosSpeed)
                        await t.SetCwMacrosSpeedAsync(_s.TxWpm);
                }
                finally
                {
                    if (ReferenceEquals(_txSeq, cts))
                    {
                        _txSeq = null;
                        _engine.IcomMacroSequenceActive = false;
                    }
                }
            }
            return !cts.IsCancellationRequested;
        }
        private System.Threading.CancellationTokenSource? _txSeq;

        private RemotePaddleKeyer? _remotePaddleKeyer;
        private Button? _remotePaddleButton;
        private TextBlock? _remotePaddleLabel;
        private Avalonia.Controls.Shapes.Path? _remotePaddlePcIcon;
        private Window? _remotePaddleWindow;
        private int _remotePaddleWpm = 18;
        private bool _remotePaddleStopping;

        private static readonly IBrush PaddleOffBrush =
            new SolidColorBrush(Color.FromRgb(24, 24, 24));

        private static readonly IBrush PaddleAccentBrush =
            new SolidColorBrush(Color.FromRgb(245, 203, 54));

        private static readonly IBrush PaddleOnBrush =
            new SolidColorBrush(Color.FromRgb(20, 120, 70));

        private static readonly IBrush PaddleErrorBrush =
            new SolidColorBrush(Color.FromRgb(150, 40, 40));

        private Button CreateRemotePaddleButton()
        {
            var icon = new Avalonia.Controls.Shapes.Path
            {
                Data = Avalonia.Media.Geometry.Parse(
                    "M 1,2 L 15,2 L 15,11 L 1,11 Z " +
                    "M 8,11 L 8,14 M 4,14 L 12,14"),

                Stroke = PaddleAccentBrush,
                StrokeThickness = 1.4,
                Width = 14,
                Height = 14,
                Stretch = Avalonia.Media.Stretch.Uniform,

                VerticalAlignment =
                    VerticalAlignment.Center
            };

            var label = new TextBlock
            {
                Text = "MIDI Paddle",
                FontSize = 11,
                FontWeight = FontWeight.Bold,
                Foreground = PaddleAccentBrush,
                VerticalAlignment =
                    VerticalAlignment.Center
            };

            var content = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 4,
                VerticalAlignment =
                    VerticalAlignment.Center
            };

            content.Children.Add(icon);
            content.Children.Add(label);

            _remotePaddlePcIcon = icon;
            _remotePaddleLabel = label;

            var button = new Button
            {
                Content = content,
                Width = 110,
                Height = 24,
                MinWidth = 0,
                MinHeight = 0,
                Padding = new Thickness(3, 1),
                Foreground = PaddleAccentBrush,
                Background = PaddleOffBrush,
                BorderBrush = PaddleAccentBrush,
                BorderThickness = new Thickness(1),

                HorizontalContentAlignment =
                    HorizontalAlignment.Center,

                VerticalContentAlignment =
                    VerticalAlignment.Center,

                VerticalAlignment =
                    VerticalAlignment.Center,

                IsVisible = false
            };

            _remotePaddleButton = button;

            ToolTip.SetTip(button,
                "Optional MIDI paddle. Not required for normal CW operation. " +
                "Click to configure; click again to stop.");

            button.Click += (_, _) =>
            {
                _cq.Stop(CqRepeat.StopReason.User);
                if (_remotePaddleKeyer?.Running == true)
                    StopRemotePaddle();
                else
                    OpenRemotePaddleWindow();

                UpdateRemotePaddle();
            };

            return button;
        }

        private void StopRemotePaddle()
        {
            if (_remotePaddleKeyer?.Running == true)
            {
                _remotePaddleStopping = true;
                _remotePaddleKeyer.RequestStop();
            }
        }

        private void UpdateRemotePaddle()
        {
            System.Threading.Volatile.Write(
                ref _remotePaddleWpm, _s.TxWpm);

            var keyer = _remotePaddleKeyer;

            if (keyer != null && !keyer.Running)
            {
                _remotePaddleKeyer = null;
                _remotePaddleStopping = false;

                if (!string.IsNullOrEmpty(keyer.Error))
                {
                    Log("PADDLE: " + keyer.Error);

                    Flash("Paddle stopped: " + keyer.Error,
                        6, error: true);
                }

                keyer = null;
            }

            if (_remotePaddleButton == null)
                return;

            var radio = _engine.Tci as IcomClient;

            _remotePaddleButton.IsVisible =
                radio?.SupportsSmartCw == true ||
                keyer?.Running == true;

            bool fault = radio?.RemotePaddleFault == true;
            bool running = keyer?.Running == true;
            bool ready = keyer?.Ready == true;

            string label = fault ? "MIDI ERR" :
                _remotePaddleStopping ? "MIDI Stopping" :
                ready ? "MIDI Paddle ON" :
                running ? "MIDI Starting" : "MIDI Paddle";

            bool active = ready && !_remotePaddleStopping;

            IBrush foreground = fault
                ? Brushes.White
                : active ? Brushes.Black : PaddleAccentBrush;

            if (_remotePaddleLabel != null)
            {
                if (_remotePaddleLabel.Text != label)
                    _remotePaddleLabel.Text = label;

                _remotePaddleLabel.Foreground = foreground;
            }

            if (_remotePaddlePcIcon != null)
                _remotePaddlePcIcon.Stroke = foreground;

            _remotePaddleButton.Foreground = foreground;

            _remotePaddleButton.Background =
                fault ? PaddleErrorBrush :
                active ? PaddleAccentBrush : PaddleOffBrush;

            _remotePaddleButton.BorderBrush =
                fault ? PaddleErrorBrush : PaddleAccentBrush;
        }

        private void OpenRemotePaddleWindow()
        {
            if (_remotePaddleWindow != null)
            {
                _remotePaddleWindow.Activate();
                return;
            }

            if (_engine.Tci is not IcomClient radio ||
                !radio.SupportsSmartCw)
            {
                Flash("Connect IC-7760 first", 4, error: true);
                return;
            }

            var win = new Window
            {
                Title = "CWK - Remote Paddle",
                Width = 430,
                Height = 650,
                CanResize = false,
                WindowStartupLocation =
                    WindowStartupLocation.CenterOwner
            };

            _remotePaddleWindow = win;

            var panel = new StackPanel
            {
                Margin = new Thickness(16),
                Spacing = 7
            };

            var midiBox = new ComboBox
            {
                HorizontalAlignment =
                    HorizontalAlignment.Stretch
            };

            var portBox = new ComboBox
            {
                HorizontalAlignment =
                    HorizontalAlignment.Stretch
            };

            var modeBox = new ComboBox
            {
                ItemsSource = new[] { "Iambic A", "Iambic B" },
                SelectedIndex = 0,
                HorizontalAlignment =
                    HorizontalAlignment.Stretch
            };

            var reverse = new CheckBox
            {
                Content = "Reverse paddles",
                IsChecked = false
            };

            var status = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                FontSize = 11,
                Foreground = Brushes.Gray
            };

            var refresh = new Button
            {
                Content = "Refresh"
            };

            var start = new Button
            {
                Content = "Start Paddle",
                Background = PaddleOnBrush
            };

            var devices =
                new System.Collections.Generic.List<
                    HaliKeyMidiInput.Device>();

            void Refresh()
            {
                try
                {
                    devices = HaliKeyMidiInput.Devices()
                        .Where(d => d.Name.IndexOf(
                            "HaliKey",
                            StringComparison.OrdinalIgnoreCase) >= 0)
                        .ToList();

                    midiBox.ItemsSource =
                        devices.Select(d => d.Name).ToArray();

                    midiBox.SelectedIndex =
                        devices.Count == 1 ? 0 : -1;

                    string catPort = radio.RemotePaddleCatPort;

                    portBox.ItemsSource =
                        System.IO.Ports.SerialPort.GetPortNames()
                            .Where(port => !string.Equals(
                                port, catPort,
                                StringComparison.OrdinalIgnoreCase))
                            .OrderBy(port => port)
                            .ToArray();

                    portBox.SelectedIndex = -1;

                    status.Text = devices.Count == 0
                        ? "HaliKey MIDI not found on this PC."
                        : "Select IC-7760 Serial Port B (DTR).";

                    start.IsEnabled = devices.Count > 0;
                }
                catch (Exception ex)
                {
                    status.Text = ex.Message;
                    start.IsEnabled = false;
                }
            }

            refresh.Click += (_, _) => Refresh();

            var localTone = new CheckBox
            {
                Content = "Enable Local Sidetone",
                IsChecked = _s.LocalSidetoneEnabled
            };

            var audioBox = new ComboBox
            {
                HorizontalAlignment = HorizontalAlignment.Stretch
            };

            var toneFrequency = new NumericUpDown
            {
                Minimum = 400,
                Maximum = 1000,
                Increment = 50,
                Value = _s.LocalSidetoneFrequency
            };

            var toneVolume = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 100,
                Increment = 5,
                Value = _s.LocalSidetoneVolume
            };

            start.Click += (_, _) =>
            {
                _cq.Stop(CqRepeat.StopReason.User);
                if (CqDispatchPending)
                {
                    status.Text = "Auto CQ stopping. Try again.";
                    return;
                }
                if (_remotePaddleKeyer?.Running == true)
                    return;

                if (!ReferenceEquals(_engine.Tci, radio))
                {
                    status.Text = "ICOM connection changed.";
                    return;
                }

                if (!radio.RemotePaddleStateAllowed || radio.Trx)
                {
                    status.Text = "MIDI blocked: " +
                        (radio.RemotePaddleBlockReason.Length > 0
                            ? radio.RemotePaddleBlockReason
                            : "Radio state not allowed");
                    return;
                }

                if (radio.RemotePaddleTxBlocked ||
                    _engine.IcomMacroSequenceActive ||
                    !_engine.TxQueueEmpty)
                {
                    status.Text = "CW transmission busy or fault.";
                    return;
                }

                if (midiBox.SelectedIndex < 0 ||
                    midiBox.SelectedIndex >= devices.Count)
                {
                    status.Text = "Select HaliKey MIDI.";
                    return;
                }

                if (portBox.SelectedItem is not string port ||
                    string.IsNullOrWhiteSpace(
                        radio.RemotePaddleCatPort) ||
                    string.Equals(
                        port, radio.RemotePaddleCatPort,
                        StringComparison.OrdinalIgnoreCase))
                {
                    status.Text =
                        "Select the separate CW keying port.";
                    return;
                }

                try
                {
                    System.Threading.Volatile.Write(
                        ref _remotePaddleWpm, _s.TxWpm);

                    _remotePaddleStopping = false;

                    bool toneEnabled = localTone.IsChecked == true;
                    var output = audioBox.SelectedItem
                        as LocalSidetone.OutputDevice;

                    if (toneEnabled && output == null)
                    {
                        status.Text = "Select an audio output device.";
                        return;
                    }

                    int frequency = Math.Clamp(
                        (int)(toneFrequency.Value ?? 600), 400, 1000);
                    int volume = Math.Clamp(
                        (int)(toneVolume.Value ?? 20), 0, 100);

                    _s.LocalSidetoneEnabled = toneEnabled;
                    _s.LocalSidetoneDeviceId =
                        output?.Id ?? _s.LocalSidetoneDeviceId;
                    _s.LocalSidetoneFrequency = frequency;
                    _s.LocalSidetoneVolume = volume;
                    _s.Save();

                    _remotePaddleKeyer = new RemotePaddleKeyer(
                        devices[midiBox.SelectedIndex].Id,
                        port,
                        () => System.Threading.Volatile.Read(
                            ref _remotePaddleWpm),
                        () => ReferenceEquals(_engine.Tci, radio) &&
                              radio.RemotePaddleSessionAllowed,
                        () => !_engine.IcomMacroSequenceActive &&
                              _engine.TxQueueEmpty &&
                              radio.TryAcquireRemotePaddle(),
                        radio.ReleaseRemotePaddle,
                        reverse.IsChecked == true,
                        modeBox.SelectedIndex == 1,
                        toneEnabled,
                        _s.LocalSidetoneDeviceId,
                        frequency,
                        volume,
                        () => !radio.RemotePaddleStateAllowed);

                    UpdateRemotePaddle();
                    win.Close();
                }
                catch (Exception ex)
                {
                    status.Text = ex.Message;
                }
            };

            panel.Children.Add(new TextBlock
            {
                Text = "HaliKey MIDI device",
                FontWeight = FontWeight.Bold
            });
            panel.Children.Add(midiBox);

            panel.Children.Add(new TextBlock
            {
                Text = "CW keying port (DTR)",
                FontWeight = FontWeight.Bold
            });
            panel.Children.Add(portBox);

            panel.Children.Add(new TextBlock
            {
                Text = "Keyer mode"
            });
            panel.Children.Add(modeBox);
            panel.Children.Add(reverse);

            panel.Children.Add(new TextBlock
            {
                Text = "Speed follows CWK WPM",
                Foreground = Brushes.Gray
            });

            void RefreshAudioDevices()
            {
                string selectedId =
                    (audioBox.SelectedItem as LocalSidetone.OutputDevice)?.Id
                    ?? _s.LocalSidetoneDeviceId;

                try
                {
                    var outputs = LocalSidetone.GetOutputDevices();

                    audioBox.ItemsSource = outputs;
                    audioBox.SelectedItem = outputs.FirstOrDefault(
                        d => d.Id == selectedId);
                }
                catch (Exception ex)
                {
                    audioBox.ItemsSource =
                        Array.Empty<LocalSidetone.OutputDevice>();
                    audioBox.SelectedIndex = -1;
                    status.Text = "Audio devices: " + ex.Message;
                }
            }

            refresh.Click += (_, _) => RefreshAudioDevices();

            panel.Children.Add(new Separator());
            panel.Children.Add(localTone);
            panel.Children.Add(new TextBlock
            {
                Text = "Audio output device"
            });
            panel.Children.Add(audioBox);
            panel.Children.Add(new TextBlock
            {
                Text = "Frequency (Hz)"
            });
            panel.Children.Add(toneFrequency);
            panel.Children.Add(new TextBlock
            {
                Text = "Volume (%)"
            });
            panel.Children.Add(toneVolume);

            var testTone = new Button
            {
                Content = "Test Tone"
            };

            LocalSidetone? preview = null;

            testTone.Click += async (_, _) =>
            {
                if (preview != null) return;

                if (audioBox.SelectedItem is not
                    LocalSidetone.OutputDevice output)
                {
                    status.Text = "Select an audio output device.";
                    return;
                }

                if (output.Name.IndexOf("USB AUDIO",
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    status.Text = "Select a PC speaker or headphones.";
                    return;
                }

                bool startWasEnabled = start.IsEnabled;
                testTone.IsEnabled = false;
                start.IsEnabled = false;
                refresh.IsEnabled = false;

                try
                {
                    preview = new LocalSidetone(
                        output.Id,
                        (int)(toneFrequency.Value ?? 600),
                        (int)(toneVolume.Value ?? 20));

                    preview.SetKey(true);

                    await System.Threading.Tasks.Task.Delay(500);

                    status.Text = "Test tone completed.";
                }
                catch (Exception ex)
                {
                    status.Text = "Test tone: " + ex.Message;
                }
                finally
                {
                    preview?.SetKey(false);
                    preview?.Dispose();
                    preview = null;

                    testTone.IsEnabled = true;
                    start.IsEnabled = startWasEnabled;
                    refresh.IsEnabled = true;
                }
            };

            win.Closed += (_, _) =>
            {
                preview?.SetKey(false);
                preview?.Dispose();
                preview = null;
            };

            panel.Children.Add(testTone);

            panel.Children.Add(status);

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8
            };

            buttons.Children.Add(refresh);
            buttons.Children.Add(start);
            panel.Children.Add(buttons);

            win.Content = panel;

            win.Closed += (_, _) =>
                _remotePaddleWindow = null;

            Refresh();
            RefreshAudioDevices();
            win.Show(this);
        }
        private void StopTx()
        {
            bool cqCut = _cq.Active && _cqInFlight;
            _cq.Stop(CqRepeat.StopReason.User);
            _remotePaddleKeyer?.RequestCancelKeying();
            _txSeq?.Cancel();
            if (!cqCut) _ = _engine.Tci?.StopCwAsync();
            AutoOff();
        }

        /// <summary>Log QSO: finestra con i dati, poi ADIF a Log4OM via UDP e in coda al file .adi.</summary>
        private async void LogQso() => await LogQsoAsync(false);

        /// <summary>Registra il QSO; <paramref name="quiet"/> (modo contest) senza la finestra di conferma.</summary>
        private void ClearQsoInputs()
        {
            _cq.Stop(CqRepeat.StopReason.User);
            _icomSkimmerSelection = null;
            _icomSkimmerRestore = null;

            _tx.Text = "";
            _call.Text = "";
            _s.Call = "";
            _nameBox.Text = "";
            _rstBox.Text = "599";
            _myRstBox.Text = "599";

            _qsoStart = DateTime.UtcNow;
            _contestStep = 0;
        }

        private async System.Threading.Tasks.Task LogQsoAsync(bool quiet, string? rstRcvd = null)
        {
            _cq.Stop(CqRepeat.StopReason.Logged);
            var t = _engine.Tci;
            long rx = t?.FreqA ?? 0;
            string qsoName = "";
            string qsoRst = _s.Rst;
            string qsoMyRst = rstRcvd ?? "599";

            if (HfSunSdr.Brand.OnlyIcom)
            {
                qsoMyRst = (_myRstBox.Text ?? "").Trim();

                if (!System.Text.RegularExpressions.Regex
                    .IsMatch(qsoMyRst, @"^[1-5][1-9][1-9]$"))
                {
                    Flash("Invalid MYRST: check received report", 4, error: true);
                    _myRstBox.Focus();
                    return;
                }
            }

            if (HfSunSdr.Brand.OnlyIcom)
            {
                qsoName = (_nameBox.Text ?? "").Trim().ToUpperInvariant();
                qsoRst = (_rstBox.Text ?? "").Trim();

                if (!System.Text.RegularExpressions.Regex.IsMatch(qsoRst, @"^[1-5][1-9][1-9]$"))
                {
                    Flash("Invalid RST: check the report", 4, error: true);
                    _rstBox.Focus();
                    return;
                }
            }

            var qsoInputs = HfSunSdr.Brand.OnlyIcom
                ? (_call.Text, _nameBox.Text, _rstBox.Text,
                    _myRstBox.Text, _tx.Text, _qsoStart)
                : default;

            var q = new HfSunSdr.Logging.Qso
            {
                Call = _s.Call, StartUtc = _qsoStart, EndUtc = DateTime.UtcNow, FrequencyHz = rx,
                TxFrequencyHz = t != null && t.Split ? t.FreqB : 0, RstSent = qsoRst, RstRcvd = qsoMyRst, StationCall = _s.MyCall, Name = qsoName,

            };
            if (q.StartUtc > q.EndUtc || (q.EndUtc - q.StartUtc).TotalHours > 6) q.StartUtc = q.EndUtc;
            if (quiet && q.Call.Length == 0) { Flash(Lang.T("Scrivi prima il nominativo", "Type the callsign first", "Escribe primero el indicativo", "Tapez d'abord l'indicatif", "Сначала введите позывной", "Zuerst das Rufzeichen eingeben"), 4); return; }
            if (_s.ContestMode) q.SerialSent = _s.Nr.ToString("D3", CultureInfo.InvariantCulture);
            if (!quiet && !await new QsoWindow(q) { Topmost = Topmost }.ShowDialog<bool>(this)) return;
            string rec = HfSunSdr.Logging.Adif.Record(q);
            string file = string.IsNullOrWhiteSpace(_s.LogFile)
                ? DefaultLogFile()
                : _s.LogFile;
            var parts = new List<string>();
            bool fileSaved = false;
            try
            {
                HfSunSdr.Logging.Adif.AppendToFile(rec, file);
                fileSaved = true;
                parts.Add("file");
            }
            catch (Exception ex) { Log("File ADIF: " + ex.Message); }
            // subito nei colori dei nominativi (anche se il file non si è potuto scrivere)
            _worked.Add(q.Call, HfSunSdr.Logging.Adif.Band(q.TxFrequencyHz > 0 ? q.TxFrequencyHz : q.FrequencyHz));
            if (_s.ContestMode) _score?.Add(q.Call, HfSunSdr.Logging.Adif.Band(q.TxFrequencyHz > 0 ? q.TxFrequencyHz : q.FrequencyHz), q.StartUtc);
            if (_s.ContestMode) { _s.Nr++; _dirty = true; UpdateContestLook(); }
            _contestStep = 0;
            if (_s.LogUdpOn)
            {
                try
                {
                    // come JTDX (protocollo WSJT-X, connessione JT_MESSAGE di Log4OM) oppure ADIF in testo (ADIF_MESSAGE)
                    if (_s.LogFormat == 2) await HfSunSdr.Logging.Adif.SendUdpAsync(rec, _s.LogUdpHost, _s.LogUdpPort);
                    else await HfSunSdr.Logging.WsjtxUdp.SendAsync(q, _s.LogUdpHost, _s.LogUdpPort, qsoLoggedMessage: _s.LogFormat == 1);
                    parts.Add($"Log4OM (UDP {_s.LogUdpPort})");
                }
                catch (Exception ex) { Log(Lang.T("Invio UDP: ", "UDP send: ", "Envío UDP: ", "Envoi UDP : ", "Передача по UDP: ", "UDP-Versand: ") + ex.Message); }
            }
            _flash = parts.Count > 0 ? Lang.T($"QSO con {q.Call} registrato: {string.Join(" e ", parts)}", $"QSO with {q.Call} logged: {string.Join(" and ", parts)}", $"QSO con {q.Call} registrado: {string.Join(" y ", parts)}", $"QSO avec {q.Call} enregistré : {string.Join(" et ", parts)}", $"Связь с {q.Call} записана: {string.Join(" и ", parts)}", $"QSO mit {q.Call} geloggt: {string.Join(" und ", parts)}") : Lang.T($"QSO con {q.Call} NON registrato", $"QSO with {q.Call} NOT logged", $"QSO con {q.Call} NO registrado", $"QSO avec {q.Call} NON enregistré", $"Связь с {q.Call} НЕ записана", $"QSO mit {q.Call} NICHT geloggt");
            _flashUntil = DateTime.UtcNow.AddSeconds(6); _status.Text = _flash;
            Log($"QSO {q.Call} {Qrg(q.FrequencyHz)} → {string.Join(", ", parts)}");
            if (HfSunSdr.Brand.OnlyIcom)
            {
                if (fileSaved &&
                    qsoInputs == (_call.Text, _nameBox.Text,
                        _rstBox.Text, _myRstBox.Text,
                        _tx.Text, _qsoStart))
                {
                    ClearQsoInputs();
                }
                else if (!fileSaved)
                {
                    Flash("ADIF save failed: QSO fields retained",
                        6, error: true);
                }
            }
            else
            {
                _call!.Text = "";
            }
        }

        private static readonly IBrush ScpBrush = new SolidColorBrush(Color.FromRgb(255, 165, 40));
        private string _rxShown = "";
        private readonly List<(int start, int end, string call)> _scpHits = new();

        /// <summary>
        /// Riscrive il testo decodificato: le parole che sono nominativi del database (MASTER.SCP, MASTER.DTA o
        /// SCP.DB) vanno in arancione; un clic su una di queste la copia nella casella del nominativo.
        /// </summary>
        private void RenderRx()
        {
            string text = _rxText.ToString();
            _rxShown = text;
            _scpHits.Clear();
            var inl = _rx.Inlines!;
            inl.Clear();
            var db = _engine.Calls;
            int last = 0;
            string me = _s.MyCall.Trim().ToUpperInvariant();
            if (HfSunSdr.Brand.OnlyIcom || db != null || me.Length > 0)
            {
                static bool In(char c) => char.IsAsciiLetterOrDigit(c) || c == '/';
                int i = 0;
                while (i < text.Length)
                {
                    // riga trasmessa da AUTO («▶ …»): in azzurro, come nell'anteprima
                    if (text[i] == '▶')
                    {
                        int eol = text.IndexOf('\n', i);
                        if (eol < 0) eol = text.Length;
                        if (i > last) inl.Add(new Avalonia.Controls.Documents.Run(text[last..i]));
                        inl.Add(new Avalonia.Controls.Documents.Run(text[i..eol]) { Foreground = AutoTxBlue });
                        last = i = eol;
                        continue;
                    }
                    if (HfSunSdr.Brand.OnlyIcom &&
                        (i == 0 || text[i - 1] == '\n') &&
                        text.AsSpan(i).StartsWith("TX \u203A ", StringComparison.Ordinal))
                    {
                        int eol = text.IndexOf('\n', i);
                        if (eol < 0) eol = text.Length;
                        if (i > last)
                            inl.Add(new Avalonia.Controls.Documents.Run(text[last..i]));
                        inl.Add(new Avalonia.Controls.Documents.Run(text[i..eol])
                        {
                            Foreground = Brushes.Red
                        });
                        last = i = eol;
                        continue;
                    }
                    if (!In(text[i])) { i++; continue; }
                    int s = i;
                    while (i < text.Length && In(text[i])) i++;
                    string w = text[s..i].Trim('/');
                    // il mio nominativo, ogni volta che il decoder lo legge: rosso
                    if (HfSunSdr.Brand.OnlyExpertSdr && me.Length > 0 && string.Equals(w, me, StringComparison.OrdinalIgnoreCase))
                    {
                        if (s > last) inl.Add(new Avalonia.Controls.Documents.Run(text[last..s]));
                        inl.Add(new Avalonia.Controls.Documents.Run(text[s..i]) { Foreground = MyCallRed, FontWeight = FontWeight.Bold });
                        last = i;
                        continue;
                    }
                    if (db == null || w.Length < 3 || !w.Any(char.IsAsciiDigit) || !w.Any(char.IsAsciiLetter) || !db.Contains(w)) continue;
                    if (s > last) inl.Add(new Avalonia.Controls.Documents.Run(text[last..s]));
                    inl.Add(new Avalonia.Controls.Documents.Run(text[s..i]) { Foreground = ScpBrush, FontWeight = FontWeight.Bold });
                    _scpHits.Add((s, i, w));
                    last = i;
                }
            }
            if (last < text.Length) inl.Add(new Avalonia.Controls.Documents.Run(text[last..]));
            inl.Add(_rxPending);
        }

        /// <summary>Clic su un nominativo arancione (del database): si copia solo quello nella casella del nominativo.</summary>
        private void PickScpCall()
        {
            if (_rx is not SelectableTextBlock selectable ||
                selectable.SelectionEnd != selectable.SelectionStart ||
                _scpHits.Count == 0) return;

            int at = selectable.SelectionStart;
            foreach (var h in _scpHits)
                if (at >= h.start && at <= h.end)
                {
                    _call!.Text = h.call;
                    Flash(Lang.T($"✓ {h.call} (dal database nominativi)", $"✓ {h.call} (from the callsign database)", $"✓ {h.call} (de la base de datos de indicativos)", $"✓ {h.call} (de la base d'indicatifs)", $"✓ {h.call} (из базы позывных)", $"✓ {h.call} (aus der Rufzeichen-Datenbank)"), 4);
                    return;
                }
        }

        /// <summary>La parola sotto il doppio clic, controllata con cty.dat: valida → casella del nominativo, altrimenti avviso.</summary>
        private static string? NormalizeMyRst(string word)
        {
            string rst = word.ToUpperInvariant()
                .Replace('N', '9');

            return System.Text.RegularExpressions.Regex
                .IsMatch(rst, @"^[1-5][1-9][1-9]$")
                ? rst : null;
        }

        private void SetIcomCallPreservingFields(string call)
        {
            string c = call.Trim().ToUpperInvariant();

            _icomSkimmerRestore =
                !string.Equals(c, _s.Call,
                    StringComparison.OrdinalIgnoreCase)
                ? (c, _nameBox.Text ?? "",
                    _rstBox.Text ?? "599",
                    _myRstBox.Text ?? "599")
                : null;

            _call!.Text = c;
        }

private void PickCall(Avalonia.Point position)
        {
            string text = _rxShown + (_rxPending.Text ?? "");
            int a = 0, b = 0;

            if (_rx is SelectableTextBlock selectable)
            {
                a = Math.Min(selectable.SelectionStart, selectable.SelectionEnd);
                b = Math.Max(selectable.SelectionStart, selectable.SelectionEnd);
            }

            if (HfSunSdr.Brand.OnlyIcom)
            {
                var point = new Avalonia.Point(
                    position.X - _rx.Padding.Left,
                    position.Y - _rx.Padding.Top);

                var hit = _rx.TextLayout.HitTestPoint(point);

                if (hit.TextPosition < 0 || hit.TextPosition > text.Length) return;

                a = b = hit.TextPosition;
            }
            if (text.Length == 0 || a < 0 || a > text.Length) return;
            static bool In(char c) => char.IsAsciiLetterOrDigit(c) || c == '/';
            int i = Math.Min(a, text.Length - 1);
            if (!In(text[i]) && i > 0 && In(text[i - 1])) i--;
            if (!In(text[i])) return;
            int s = i, e = Math.Max(i, Math.Min(b, text.Length) - 1);
            while (s > 0 && In(text[s - 1])) s--;
            while (e + 1 < text.Length && In(text[e + 1])) e++;
            string word = text[s..(e + 1)].Trim('/');

            if (HfSunSdr.Brand.OnlyIcom)
            {
                var clickPoint = new Avalonia.Point(
                    position.X - _rx.Padding.Left,
                    position.Y - _rx.Padding.Top);

                var boxes = _rx.TextLayout
                    .HitTestTextRange(s, e - s + 1)
                    .ToArray();

                bool overWord = boxes.Any(box =>
                    clickPoint.X >= box.Left &&
                    clickPoint.X <= box.Right &&
                    clickPoint.Y >= box.Top - 2 &&
                    clickPoint.Y <= box.Bottom + 2);


                if (!overWord) return;
            }
            if (HfSunSdr.Brand.OnlyIcom)
            {
                word = word.ToUpperInvariant();

                if (NormalizeMyRst(word) is { } report)
                {
                    _myRstBox.Text = report;
                    Flash($"MYRST: {report}", 3);

                    return;
                }

                if (System.Text.RegularExpressions.Regex.IsMatch(word, "^[A-Z]{2,24}$"))
                {
                    const string excluded =
                        " CQ DE TU TNX TKS R RR UR RST NAME IS MY SKIMMER FROM TX RX HW BK K KN SK AR AS GM GA GE GN OM YL XYL QSL QTH QRM QRN QSB QRS QRZ QRL QSY QRT QRP PSE AGN RIG ANT WX FB DX TEST CONTEST UP DOWN SAME HERE FOR AND THE YOU GOOD VERY NICE BEST HPE CU FER BT NNN NN ";

                    if (!excluded.Contains(" " + word + " "))
                    {
                        _nameBox.Text = word;
                        Flash($"NAME: {word}", 3);
                    }

                    return;
                }

                if (!System.Text.RegularExpressions.Regex.IsMatch(word, "[A-Z]") ||
                    !System.Text.RegularExpressions.Regex.IsMatch(word, "[0-9]"))
                {
                    return;
                }
            }

            var cty = _engine.Cty;

            if (HfSunSdr.Brand.OnlyIcom && cty == null)
            {
                SetIcomCallPreservingFields(word);
                Flash($"CALL: {word} (unverified)", 5, error: true);
                return;
            }
            if (cty == null) { Flash(Lang.T("cty.dat non ancora caricato", "cty.dat not loaded yet", "cty.dat aún no cargado", "cty.dat pas encore chargé", "cty.dat ещё не загружен", "cty.dat noch nicht geladen"), 3); return; }
            var r = cty.Check(word);
            if (r.Valid)
            {
                if (HfSunSdr.Brand.OnlyIcom)
                    SetIcomCallPreservingFields(r.Call);
                else
                    _call!.Text = r.Call;

                AutoPicked(r.Call);
                Flash($"✓ {r.Call} · {r.Entity!.Name} ({r.Entity.Continent}, CQ {r.Entity.CqZone})", 5);
                Log(Lang.T($"Nominativo dal testo: {r.Call} ({r.Entity.Name})", $"Callsign from the text: {r.Call} ({r.Entity.Name})", $"Indicativo del texto: {r.Call} ({r.Entity.Name})", $"Indicatif du texte : {r.Call} ({r.Entity.Name})", $"Позывной из текста: {r.Call} ({r.Entity.Name})", $"Rufzeichen aus dem Text: {r.Call} ({r.Entity.Name})"));
            }
            else
            {
                if (HfSunSdr.Brand.OnlyIcom)
                {
                    SetIcomCallPreservingFields(word);
                    Flash($"CALL: {word} (unverified: {r.Reason})", 5, error: true);
                    return;
                }

                Flash($"✗ {r.Call}: {r.Reason}", 5, error: true);
                Log(Lang.T($"«{r.Call}» non è un nominativo valido: {r.Reason}", $"\"{r.Call}\" is not a valid callsign: {r.Reason}", $"«{r.Call}» no es un indicativo válido: {r.Reason}", $"«{r.Call}» n'est pas un indicatif valide : {r.Reason}", $"«{r.Call}» — неверный позывной: {r.Reason}", $"«{r.Call}» ist kein gültiges Rufzeichen: {r.Reason}"));
            }
            if (_rx is SelectableTextBlock selection) selection.ClearSelection();
        }

        private void Flash(string text, double seconds, bool error = false)
        {
            _flash = text; _flashUntil = DateTime.UtcNow.AddSeconds(seconds); _status.Text = text;
            if (error) _status.Foreground = Brushes.OrangeRed; else _status.ClearValue(TextBlock.ForegroundProperty);
            _flashError = error;
        }

        /// <summary>Documenti › CWKey › cwkey.adi; il log delle versioni con i vecchi nomi (SunKey, HF-Sun-CW) continua dov'era.</summary>
        private static string DefaultLogFile()
        {
            string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string now = System.IO.Path.Combine(docs, HfSunSdr.Brand.DocsFolder, HfSunSdr.Brand.AdiFile), old = System.IO.Path.Combine(docs, "HF-Sun-CW", "hfsun-cw.adi");
            if (System.IO.File.Exists(now)) return now;
            string sunkey = System.IO.Path.Combine(docs, HfSunSdr.Brand.OldAdiPath);
            if (HfSunSdr.Brand.IsSideEdition) return System.IO.File.Exists(sunkey) ? sunkey : now;
            if (System.IO.File.Exists(sunkey)) return sunkey;
            return System.IO.File.Exists(old) ? old : now;
        }

        // pulizia dello schermo quando si cambia frequenza (non per i piccoli ritocchi e non per i nostri spostamenti)
        private long _qsyBase, _qsyPending;
        private DateTime _qsyAt, _selfQsyUntil;
        private const long QsyMinHz = 300;
        private void SelfQsy()
        {
            _cq.Stop(CqRepeat.StopReason.Tuned);
            _selfQsyUntil = DateTime.UtcNow.AddSeconds(2);
        }

        private void WatchQsy()
        {
            var t = _engine.Tci;
            long f = t?.Ready == true ? t.FreqA : 0;
            if (f <= 0) return;
            var now = DateTime.UtcNow;
            if (_qsyBase == 0 || now < _selfQsyUntil) { _qsyBase = f; _qsyPending = 0; return; }
            if (Math.Abs(f - _qsyBase) < QsyMinHz) { _qsyPending = 0; return; }
            // si aspetta che la manopola si fermi (0,8 s sulla stessa frequenza)
            if (f != _qsyPending) { _qsyPending = f; _qsyAt = now.AddMilliseconds(800); return; }
            if (now < _qsyAt) return;
            if (_s.ClearOnQsy)
            {
                if (_rxText.Length > 0) ClearDecode();
                // un segnale che lo skimmer stava già seguendo: si riparte dal suo testo
                var ch = _engine.SkimmerOn ? _engine.Skimmer?.Channels.Where(c => Math.Abs(c.FrequencyHz - f) <= 60 && c.CharCount >= 3)
                    .OrderBy(c => Math.Abs(c.FrequencyHz - f)).FirstOrDefault() : null;
                if (ch != null)
                {
                    string text = ch.Text.Trim();
                    CopyFromSkimmer(ch.FrequencyHz, _engine.CallOf(ch, text), text);
                }
                Log(Lang.T($"Nuova frequenza {Qrg(f)}: schermo pulito", $"New frequency {Qrg(f)}: screen cleared", $"Nueva frecuencia {Qrg(f)}: pantalla borrada", $"Nouvelle fréquence {Qrg(f)} : écran effacé", $"Новая частота {Qrg(f)}: экран очищен", $"Neue Frequenz {Qrg(f)}: Anzeige gelöscht") + (ch != null ? Lang.T(", testo dallo skimmer", ", text from the skimmer", ", texto desde el skimmer", ", texte depuis le skimmer", ", текст из скиммера", ", Text vom Skimmer") : ""));
            }
            _qsyBase = f; _qsyPending = 0;
        }

        /// <summary>Riga TX sotto la frequenza e tasto SPLIT acceso/spento, come la radio.</summary>
        private bool _catWasOnline = false;

        private void UpdateConnectionStatus(HfSunSdr.Rig.IRadio? t)
        {
            if (!HfSunSdr.Brand.OnlyIcom) return;

            var ic = t as IcomClient;
            bool cat = ic?.CatOnline == true;

            if (_catWasOnline && !cat)
            {
                StopRemotePaddle();
                StopTx();
                Flash("CAT OFF: CW transmission cancelled", 5, error: true);
            }

            _catWasOnline = cat;
            bool iq = ic?.IqOnline == true;

            bool canSendCw = cat && ic?.Ready == true;

            foreach (var b in _macroButtons)
            {
                if (b != null)
                    b.IsEnabled = canSendCw;
            }

            if (_tx != null)
                _tx.IsEnabled = canSendCw;

            _catStatus.IsVisible = true;
            _iqStatus.IsVisible = true;

            _catStatus.Text = cat ? "● CAT OK" : "● CAT OFF";
            _iqStatus.Text = iq ? "● IQ OK" : "● IQ OFF";

            _catStatus.Foreground =
                cat ? Brushes.LightGreen : Brushes.IndianRed;

            _iqStatus.Foreground =
                iq ? Brushes.LightGreen : Brushes.IndianRed;
        }

        private void UpdateDualFrequency(HfSunSdr.Rig.IRadio? t)
        {
            if (!HfSunSdr.Brand.OnlyIcom) return;

            bool ready = t is IcomClient c && (c.CatOnline || c.IqOnline) && c.Ready;
            bool cat = t is IcomClient c2 && c2.CatOnline; bool split = ready && cat && t!.Split;

            long main = ready ? t!.FreqA : 0;
            long sub = 0;

            if (ready && cat)
            {
                sub = split
                    ? t!.FreqB
                    : t is IcomClient icom ? icom.SubRxHz : 0;
            }

            _mainFreqLabel.Text = "MAIN RX";
            _mainFreqValue.Text = main > 0 ? Qrg(main) : "---";

            _subFreqLabel.Text = split ? "SUB TX" : "SUB RX";
            _subFreqValue.Text = sub > 0 ? Qrg(sub) : "---";

            _mainFreqLabel.Foreground =
                _mainFreqValue.Foreground =
                    ready ? Brushes.LightGreen : Brushes.Gray;

            _subFreqLabel.Foreground =
                _subFreqValue.Foreground =
                    !ready || sub <= 0 ? Brushes.Gray :
                    split ? Brushes.IndianRed : Brushes.LightSkyBlue;

            _mainModeFilter.Text =
                ready && cat && t is IcomClient mc
                    ? mc.MainModeFilter : "";

            _subModeFilter.Text =
                ready && cat && sub > 0 && t is IcomClient sc
                    ? sc.SubModeFilter : "";

            void SplitModeFil(TextBlock mode, TextBlock fil)
            {
                string value = mode.Text ?? "";
                int pos = value.LastIndexOf(" FIL", StringComparison.Ordinal);

                if (pos >= 0)
                {
                    fil.Text = value.Substring(pos + 1) + " ▾";
                    mode.Text = value.Substring(0, pos) + " ▾";
                }
                else
                {
                    fil.Text = "";
                }
            }

            SplitModeFil(_mainModeFilter, _mainFil);
            SplitModeFil(_subModeFilter, _subFil);

            _mainFil.Foreground = _mainFreqValue.Foreground;
            _subFil.Foreground = _subFreqValue.Foreground;

            _mainModeFilter.Foreground = _mainFreqValue.Foreground;
            _subModeFilter.Foreground = _subFreqValue.Foreground;

            bool? subSelected =
                ready && cat && t is IcomClient sr
                    ? sr.SubSelected : null;

            double mainOpacity = subSelected == true ? 0.45 : 1.0;
            double subOpacity = subSelected == false ? 0.45 : 1.0;

            _mainFreqLabel.Opacity = mainOpacity;
            _mainFreqValue.Opacity = mainOpacity;
            _mainModeFilter.Opacity = mainOpacity;

            _subFreqLabel.Opacity = subOpacity;
            _subFreqValue.Opacity = split ? 1.0 : subOpacity;
            _subModeFilter.Opacity = subOpacity;
            _mainFil.Opacity = mainOpacity;
            _subFil.Opacity = subOpacity;

            if (split && main > 0 && sub > 0)
            {
                long delta = sub - main;
                string off = (Math.Abs(delta) / 1000.0)
                    .ToString("0.00", CultureInfo.InvariantCulture);

                _subFreqLabel.Text =
                    $"SUB TX {(delta >= 0 ? "UP" : "DN")} {off}";
            }
        }

        private void UpdateTxInfo(HfSunSdr.Rig.IRadio t)
        {
            bool on = t.Ready && t.Split && t.FreqB > 0 && t.FreqA > 0;
            _split.IsChecked = on;
            _split.IsEnabled = t.Ready && (!HfSunSdr.Brand.OnlyIcom || (t is IcomClient catRadio && catRadio.CatOnline));
            _txInfo.IsVisible = on;
            if (!on) return;
            long d = t.FreqB - t.FreqA;
            string off = (Math.Abs(d) / 1000.0).ToString("0.00", CultureInfo.InvariantCulture);
            _txInfo.Text = $"TX {Qrg(t.FreqB)}{(HfSunSdr.Brand.OnlyIcom ? " / " : " · ")}{(d >= 0 ? "UP" : "DOWN")} {off}";
        }

        /// <summary>
        /// Tasto SPLIT. Spento → acceso: il VFO B resta dov'è se è già entro 20 kHz dal VFO A (per esempio messo
        /// con il clic destro sullo skimmer), altrimenti va 1 kHz sopra. Acceso → spento: split spento (e XIT spento).
        /// </summary>
        private bool SubIqGuard =>
            _engine.Tci is IcomClient icom
            && icom.SupportsSubIq
            && (icom.SubIqRequested || icom.SubIqActive);

        private async void ToggleSplit()
        {
            if (SubIqGuard) { _split.IsChecked = _engine.Tci?.Split == true; return; }
            var t = _engine.Tci;
            if (t == null || !t.Ready || t.FreqA <= 0) { _split.IsChecked = false; return; }
            if (t.Split)
            {
                if (_s.XitOn) { _s.XitOn = false; _xit.IsChecked = false; _dirty = true; }
                _xitSplit = false;
                await t.SetSplitAsync(false);
                Log(Lang.T("Split spento", "Split off", "Split desactivado", "Split désactivé", "Split выключен", "Split aus"));
            }
            else
            {
                long d = t.FreqB - t.FreqA;
                if (t is IcomClient icom && icom.SupportsSmartCw)
                {
                    if (icom.Trx || !await t.SetFreqBAsync(t.FreqA + 1000))
                    {
                        _split.IsChecked = t.Split;
                        return;
                    }
                }
                else if (t.FreqB <= 0 || d == 0 || Math.Abs(d) > 20_000)
                    await t.SetFreqBAsync(t.FreqA + 1000);
                await t.SetSplitAsync(true);
                Log(Lang.T("Split acceso", "Split on", "Split activado", "Split activé", "Split включён", "Split an"));
            }
            _split.IsChecked = t.Split;
        }

        private void UpdateXitLabel() => _xit.Content = $"XIT {_s.XitHz:+0;-0;0}";

        /// <summary>
        /// Manda lo spostamento di trasmissione alla radio. L'XIT di ExpertSDR3 via TCI non agisce su tutte le versioni,
        /// quindi si usa lo split vero: VFO B = VFO A ± pochi Hz e SPLIT acceso; il VFO B segue il VFO A (WatchXit).
        /// </summary>
        private async void ApplyXit(bool quiet = false)
        {
            if (HfSunSdr.Brand.OnlyIcom) return;
            if (SubIqGuard) return;
            UpdateXitLabel();
            _dirty = true;
            var t = _engine.Tci;
            if (t == null || !t.Ready || t.FreqA <= 0) return;
            if (t.Xit) await t.SetXitAsync(false, 0);   // niente XIT della radio insieme allo split
            if (_s.XitOn)
            {
                _xitBase = t.FreqA;
                await t.SetFreqBAsync(t.FreqA + _s.XitHz);
                if (!t.Split || !_xitSplit) await t.SetSplitAsync(true);
                _xitSplit = true;
            }
            else if (_xitSplit)
            {
                // Flex con Pile Up acceso: il VFO B aperto dal Pile Up resta (torna 1 kHz sopra)
                if (_pileSplit && PileActive && t is HfSunSdr.Flex.FlexClient) await t.SetFreqBAsync(t.FreqA + 1000);
                else await t.SetSplitAsync(false);
                _xitSplit = false;
            }
            _xitSent = true;
            _xitAt = DateTime.UtcNow;
            // niente scritta lunga al posto della frequenza: lo stato lo dice il tasto XIT stesso (acceso/spento), che così non si sposta
        }
        /// <summary>
        /// Flex: Pile Up acceso apre il VFO B in SmartSDR (slice di trasmissione 1 kHz sopra, come il tasto SPLIT);
        /// spento, chiude lo split aperto qui (non quello dell'XIT). Le altre radio restano come prima.
        /// </summary>
        private async void FlexPileSplit(bool on)
        {
            if (_engine.Tci is not HfSunSdr.Flex.FlexClient f || !f.Ready || f.FreqA <= 0) return;
            if (on)
            {
                if (f.Split) return;
                await f.SetFreqBAsync(f.FreqA + 1000);
                _pileSplit = await f.SetSplitAsync(true);
            }
            else if (_pileSplit)
            {
                _pileSplit = false;
                if (!_s.XitOn && f.Split) await f.SetSplitAsync(false);
            }
        }
        private bool _pileSplit;
        private long _xitBase;
        private bool _xitSplit;
        private DateTime _xitAt;

        /// <summary>Con l'XIT acceso il VFO B segue il VFO A; se lo split si spegne dalla radio, si spegne anche l'XIT.</summary>
        private void WatchXit(HfSunSdr.Rig.IRadio t)
        {
            if (HfSunSdr.Brand.OnlyIcom) return;
            if (SubIqGuard) return;
            if (!t.Ready) { _xitSent = false; return; }
            if (!_s.XitOn) return;
            if (!_xitSent) { ApplyXit(quiet: true); return; }
            if (t.FreqA > 0 && t.FreqA != _xitBase) { ApplyXit(quiet: true); return; }
            if (_xitSplit && !t.Split && (DateTime.UtcNow - _xitAt).TotalSeconds > 2)
            {
                _s.XitOn = false; _xitSplit = false; _xit.IsChecked = false; _dirty = true;
                Flash(Lang.T("Split spento dalla radio: XIT spento", "Split turned off on the radio: XIT off", "Split desactivado en la radio: XIT desactivado", "Split désactivé sur la radio : XIT désactivé", "Split выключен на трансивере: XIT выключен", "Split am Funkgerät ausgeschaltet: XIT aus"), 3);
            }
        }

        /// <summary>
        /// Stato a Log4OM come fa JTDX (messaggio Status sulla stessa porta del Log QSO): il nominativo scritto
        /// qui compare nella casella di Log4OM. Si manda quando cambia il nominativo o la frequenza, e ogni 15 s.
        /// </summary>
        private async void SendLogStatus()
        {
            if (!_s.LogUdpOn || _s.LogFormat == 2) return;
            var now = DateTime.UtcNow;
            long hz = _engine.Tci?.Ready == true ? _engine.Tci.FreqA : 0;
            bool callDue = now >= _callSentAt;
            bool changed = _lastStatusCall != _s.Call && callDue || Math.Abs(hz - _lastStatusHz) >= 100;
            if (!changed && now - _statusAt < TimeSpan.FromSeconds(15)) return;
            if (_lastStatusCall != _s.Call && !callDue) return;   // si sta ancora scrivendo
            _callSentAt = DateTime.MaxValue;
            _lastStatusCall = _s.Call; _lastStatusHz = hz; _statusAt = now;
            try { await HfSunSdr.Logging.WsjtxUdp.SendStatusAsync(_s.LogUdpHost, _s.LogUdpPort, hz, _s.Call, _s.MyCall, _engine.Tci?.Trx == true); }
            catch (Exception ex) { Log(Lang.T("Stato a Log4OM: ", "Status to Log4OM: ", "Estado a Log4OM: ", "État vers Log4OM : ", "Состояние в Log4OM: ", "Status an Log4OM: ") + ex.Message); }
        }

        private void TrimRxHistory()
        {
            if (_rxText.Length <= 6000) return;

            int remove = _rxText.Length - 5000;

            if (_icomTxTail > 0)
            {
                int start = _icomTxTail - 2;
                while (start >= 0 && _rxText[start] != '\n')
                    start--;

                _icomTxTail = remove <= start + 1
                    ? _icomTxTail - remove
                    : -1;
            }

            _rxText.Remove(0, remove);
        }

        private void ClearDecode()
        {
            _icomTxTail = -1; _rxText.Clear(); _rxPending.Text = ""; RenderRx(); _wf.ClearChars();
            if (_engine.Receiver.Deep is { } d) _engine.MainFromFrame = HfSunSdr.Morse.CallReader.LastFrame(d) + 1;

        }

        private void Log(string l) => _engine.LogLines.Enqueue($"{DateTime.Now:HH:mm:ss} {l}");

        private void OnTxWpmChanged()
        {
            if (_icomWpmFromRadio) return;

            int wpm = (int)(_txWpm.Value ?? 22);

            if (_engine.Tci is IcomClient radio &&
                radio.SupportsSubIq &&
                radio.CatOnline && radio.Ready)
            {
                wpm = Math.Clamp(wpm, 6, 48);
                _icomPendingWpm = (radio, wpm);
            }

            _s.TxWpm = wpm;

            // CWK -> N1MM. Suppress readback while N1MM processes keys.
            if (HfSunSdr.Brand.OnlyIcom)
            {
                _n1mmWpmWriteHoldUntil =
                    DateTime.UtcNow.AddMilliseconds(1200);

                if (!_n1mmWpmWriter.TryWriteWpm(wpm))
                {
                    _n1mmWpmWriteHoldUntil = DateTime.MinValue;
                    Log($"N1MM WPM write failed: {wpm}");
                }
            }
        }

        private async System.Threading.Tasks.Task SyncIcomKeyerSpeedAsync()
        {
            if (_icomWpmSyncRunning) return;

            _icomWpmSyncRunning = true;

            try
            {
                if (_engine.Tci is not IcomClient radio ||
                    !radio.SupportsSubIq ||
                    !radio.Ready || !radio.CatOnline)
                {
                    _icomPendingWpm = null;

                    if (_icomWpmRadio != null)
                    {
                        _icomWpmRadio = null;

                        _icomWpmFromRadio = true;
                        try
                        {
                            _txWpm.Minimum = 5;
                            _txWpm.Maximum = 60;
                        }
                        finally { _icomWpmFromRadio = false; }
                    }

                    return;
                }

                if (!ReferenceEquals(_icomWpmRadio, radio))
                {
                    _icomWpmRadio = radio;
                    _icomWpmHoldUntil = DateTime.MinValue;
                    _icomWpmReadAfter = 0;
                    _sentWpm = -1;

                    _icomWpmFromRadio = true;
                    try
                    {
                        _txWpm.Minimum = 6;
                        _txWpm.Maximum = 48;
                    }
                    finally { _icomWpmFromRadio = false; }
                }

                // Never adopt temporary macro speeds during TX.

                if (radio.Trx || radio.XfcBusy ||
                    !_engine.TxQueueEmpty || _txSeq != null)
                {
                    _icomWpmHoldUntil =
                        DateTime.UtcNow.AddMilliseconds(1800);

                    _icomWpmReadAfter =
                        Environment.TickCount64;

                    return;
                }

                // An explicit CWK speed change takes priority.

                if (_icomPendingWpm is { } pending)
                {
                    _icomPendingWpm = null;

                    if (ReferenceEquals(pending.Radio, radio))
                    {
                        _icomWpmReadAfter =
                            Environment.TickCount64;

                        _icomWpmHoldUntil =
                            DateTime.UtcNow.AddSeconds(2);

                        if (await radio.SetCwMacrosSpeedAsync(pending.Wpm))
                        {
                            _sentWpm = pending.Wpm;
                        }
                        else
                        {
                            Flash("KEY SPEED change failed", 3, error: true);
                        }

                        return;
                    }
                }

                // Ignore old replies after a write or temporary TX speed.

                if (DateTime.UtcNow < _icomWpmHoldUntil)
                    return;

                if (radio.KeyerSpeedReport is not { } actual ||
                    actual.Seen < _icomWpmReadAfter)
                    return;

                int speed = actual.Wpm;

                // Accept radio-originated speed changes after
                // pending writes and temporary TX speeds settle.
                if (_n1mmWpmActive)
                {
                    if (_sentWpm < 0 ||
                        speed == _sentWpm ||
                        DateTime.UtcNow < _n1mmWpmWriteHoldUntil)
                        return;

                    _n1mmWpmWriteHoldUntil =
                        DateTime.UtcNow.AddMilliseconds(1200);

                    if (_n1mmWpmWriter.TryWriteWpm(speed))
                    {
                        _lastN1mmWpm = speed;
                        Log($"ICOM -> N1MM WPM: {speed}");
                    }
                    else
                    {
                        _n1mmWpmWriteHoldUntil = DateTime.MinValue;
                        Log($"ICOM -> N1MM WPM write failed: {speed}");
                        return;
                    }
                }

                _icomWpmFromRadio = true;

                try
                {
                    _s.TxWpm = speed;

                    if (_txWpm.Value != speed)
                        _txWpm.Value = speed;

                    _sentWpm = speed;
                }
                finally
                {
                    _icomWpmFromRadio = false;
                }
            }
            finally
            {
                _icomWpmSyncRunning = false;
            }
        }

        private void SyncN1mmWpm()
        {
            if (!HfSunSdr.Brand.OnlyIcom ||
                _engine.Tci is not IcomClient radio ||
                !radio.SupportsSubIq ||
                !radio.Ready || !radio.CatOnline)
            {
                _n1mmWpmActive = false;
                _lastN1mmWpm = -1;
                _n1mmWpmLastSeenUtc = DateTime.MinValue;
                return;
            }

            if (DateTime.UtcNow < _n1mmWpmWriteHoldUntil)
                return;

            if (_n1mmWpmReader.TryReadWpm(out int wpm))
            {
                _n1mmWpmLastSeenUtc = DateTime.UtcNow;
                _n1mmWpmActive = true;

                if (wpm == _lastN1mmWpm)
                    return;

                _lastN1mmWpm = wpm;

                // N1MM is the master speed source.
                _icomPendingWpm = (radio, wpm);
                _s.TxWpm = wpm;

                _icomWpmFromRadio = true;

                try
                {
                    if (_txWpm.Value != wpm)
                        _txWpm.Value = wpm;
                }
                finally
                {
                    _icomWpmFromRadio = false;
                }

                Log($"N1MM WPM: {wpm}");
                return;
            }

            // Keep N1MM priority briefly during transient read failures.
            if (_n1mmWpmActive &&
                DateTime.UtcNow - _n1mmWpmLastSeenUtc >
                    TimeSpan.FromSeconds(3))
            {
                _n1mmWpmActive = false;
                _lastN1mmWpm = -1;
                Log("N1MM WPM source lost");
            }
        }
        private void Tick()
        {
            _ticks++;
            UpdateRemotePaddle();
            bool any = false;
            while (_engine.Rows.TryDequeue(out var row)) { _wf.Add(row.row, row.t); any = true; }
            while (_engine.DeepChars.TryDequeue(out var chars)) _wf.AddChars(chars);
            _wf.DecodeHz = _engine.Receiver.DecodeHz;
            if (_ticks % 25 == 0) AutoPitch();

            if (_ticks % 5 == 0)
                SyncN1mmWpm();

            if (_ticks % 5 == 2)
                _ = SyncIcomKeyerSpeedAsync();
            if (_ticks % 10 == 0) AutoCenter();
            if (_ticks % 5 == 0) SendLogStatus();
            if (_ticks % 5 == 1) WatchQsy();
            if (_ticks % (HfSunSdr.Brand.OnlyIcom ? 5 : 25) == 3) UpdateLabels();
            if (any && _decodePanel.IsVisible) _wf.InvalidateVisual();

            bool txt = false;
            var cqNew = new StringBuilder();
            while (_engine.RxText.TryDequeue(out var t))
            {
                _rxText.Append(t); txt = true; _auto.AddRx(t, DateTime.UtcNow);
                if (_cq.Current == CqRepeat.Phase.Waiting) cqNew.Append(t);
            }
            bool txBusy = !_engine.TxQueueEmpty || _engine.Tci?.Trx == true;
            CqTick(txBusy, cqNew.ToString());
            if (_cqToggle != null &&
                _cqToggle.IsVisible != (!_shiftBank &&
                    _engine.Tci is IcomClient { SupportsSmartCw: true }))
                UpdateCqLook();
            _auto.Tick(DateTime.UtcNow, txBusy);
            AutoTick(txBusy);
            if (txt)
            {
                TrimRxHistory();
                RenderRx();
            }
            var pend = _engine.Pending;
            if (pend is { } pv && !ReferenceEquals(pv.chars, _lastPendingChars))
            {
                _lastPendingChars = pv.chars;
                _rxPending.Text = pv.text;
                _wf.SetPending(pv.chars);
                txt = true;
            }
            if (!_engine.DeepActive && _rxPending.Text?.Length > 0) _rxPending.Text = "";
            if (txt) _rxScroll.ScrollToEnd();
            int echoStart = _echoText.Length;
            bool echo = false;
            while (_engine.TxEcho.TryDequeue(out var c)) { _echoText.Append(c); echo = true; }
            if (echo)
            {
                if (HfSunSdr.Brand.OnlyIcom)
                {
                    string sent = _echoText.ToString(echoStart, _echoText.Length - echoStart)
                        .Replace('\r', ' ').Replace('\n', ' ');

                    if (_icomTxTail > 0 &&
                        _icomTxTail <= _rxText.Length &&
                        _rxText[_icomTxTail - 1] == '\n')
                    {
                        _rxText.Insert(_icomTxTail - 1, sent);
                        _icomTxTail += sent.Length;
                    }
                    else
                    {
                        if (_rxText.Length > 0 && _rxText[^1] != '\n')
                            _rxText.Append('\n');

                        _rxText.Append("TX \u203A ").Append(sent).Append('\n');
                        _icomTxTail = _rxText.Length;
                    }

                    TrimRxHistory();
                    RenderRx();
                    _rxScroll.ScrollToEnd();
                }

                if (_echoText.Length > 200) _echoText.Remove(0, _echoText.Length - 200);
                _echo.Text = _echoText.ToString();
            }
            if (_engine.TxQueueEmpty && _engine.Tci?.Trx != true) _icomTxTail = -1;
            _level.Value = _engine.Receiver.Decoder.Level;

            if (_dirty && _ticks % 50 == 0) { _dirty = false; _s.Save(); }
            while (_engine.Reports.TryDequeue(out var rep)) On599(rep.hz, rep.call);
            if (_ticks % 6 == 0) UpdateStatus();
            if (_ticks % 12 == 0 && (_skimPanel.IsVisible || _engine.SkimmerOn)) UpdateSkimmer();
        }

        private string? _lastLog;
        private DateTime _manualPitchUntil, _afcHold;
        private object? _lastPendingChars;
        private string _flash = "";
        private DateTime _flashUntil;
        private bool _flashError;
        private readonly ToggleButton _afc;
        private readonly ToggleButton _cluster;
        private readonly Button _update;
        private HfSunSdr.Update.UpdateInfo? _updateInfo;

        /// <summary>Controllo degli aggiornamenti su GitHub (in silenzio se la rete non risponde).</summary>
        private async void CheckForUpdate()
        {
            try
            {
                var u = await HfSunSdr.Update.UpdateCheck.CheckAsync(CreditsWindow.AppVersion);
                if (u == null) return;
                bool fresh = _updateInfo == null || _updateInfo.Version != u.Version;   // si avvisa una volta sola per versione
                _updateInfo = u;
                _update.Content = $"⬆ {u.Version.ToString(3)}";
                ToolTip.SetTip(_update, Lang.T($"È uscito {HfSunSdr.Brand.Name} {u.Version.ToString(3)}: clic per aprire la pagina della release e scegliere il file", $"{HfSunSdr.Brand.Name} {u.Version.ToString(3)} is out: click to open the release page and pick the file", $"Ha salido {HfSunSdr.Brand.Name} {u.Version.ToString(3)}: haz clic para abrir la página de la versión y elegir el archivo", $"{HfSunSdr.Brand.Name} {u.Version.ToString(3)} est sorti : cliquez pour ouvrir la page de la version et choisir le fichier", $"Вышел {HfSunSdr.Brand.Name} {u.Version.ToString(3)}: щёлкните, чтобы открыть страницу версии и выбрать файл", $"{HfSunSdr.Brand.Name} {u.Version.ToString(3)} ist erschienen: klicken, um die Versionsseite zu öffnen und die Datei zu wählen"));
                _update.IsVisible = true;
                if (!fresh) return;
                Flash(Lang.T($"Nuova versione {HfSunSdr.Brand.Name} {u.Version.ToString(3)}: clic su ⬆ in alto", $"New version {HfSunSdr.Brand.Name} {u.Version.ToString(3)}: click ⬆ at the top", $"Nueva versión {HfSunSdr.Brand.Name} {u.Version.ToString(3)}: haz clic en ⬆ arriba", $"Nouvelle version {HfSunSdr.Brand.Name} {u.Version.ToString(3)} : cliquez sur ⬆ en haut", $"Новая версия {HfSunSdr.Brand.Name} {u.Version.ToString(3)}: нажмите ⬆ вверху", $"Neue Version {HfSunSdr.Brand.Name} {u.Version.ToString(3)}: oben auf ⬆ klicken"), 8);
                Log(Lang.T($"Aggiornamento disponibile: {u.Tag} → {u.DownloadUrl}", $"Update available: {u.Tag} → {u.DownloadUrl}", $"Actualización disponible: {u.Tag} → {u.DownloadUrl}", $"Mise à jour disponible : {u.Tag} → {u.DownloadUrl}", $"Доступно обновление: {u.Tag} → {u.DownloadUrl}", $"Update verfügbar: {u.Tag} → {u.DownloadUrl}"));
            }
            catch (Exception ex) { Log(Lang.T("Controllo aggiornamenti non riuscito: ", "Update check failed: ", "Búsqueda de actualizaciones fallida: ", "Recherche de mise à jour échouée : ", "Ошибка проверки обновлений: ", "Update-Suche fehlgeschlagen: ") + ex.Message); }
        }
        private static readonly IBrush ClusterTextBrush = new SolidColorBrush(Color.FromRgb(90, 210, 255));
        private double _afcLast = double.NaN;
        private int _afcSame;

        /// <summary>
        /// Autocentratura: se il segnale decodificato sta fuori dal pitch di più di 8 Hz, in modo stabile per
        /// 0,8 s, la radio si sposta di quanto serve (VFO A); in CWL lo spostamento è al contrario.
        /// </summary>
        private async void AutoCenter()
        {
            var t = _engine.Tci;
            var rx = _engine.Receiver;
            if (!_s.AutoCenter || t == null || !t.Ready || !t.IsCw || t.Trx || DateTime.UtcNow < _afcHold) { _afcSame = 0; return; }
            double off = rx.DecodeHz - rx.PitchHz;
            if (Math.Abs(off) < 8 || rx.Decoder.SnrDb < 8) { _afcSame = 0; _afcLast = double.NaN; return; }
            _afcSame = !double.IsNaN(_afcLast) && Math.Abs(off - _afcLast) < 6 ? _afcSame + 1 : 0;
            _afcLast = off;
            if (_afcSame < 2) return;
            _afcSame = 0; _afcLast = double.NaN;
            _afcHold = DateTime.UtcNow.AddSeconds(1.5);
            rx.SetPitch(rx.PitchHz);   // il decodificatore torna sul pitch: il segnale ci arriva con la radio
            if (SubIqGuard) return; SelfQsy(); await t.SetFreqAAsync(t.FreqA + (long)Math.Round(t.IsCwLower ? -off : off));
        }

        private void SaveRecording()
        {
            try
            {
                var a = _engine.Receiver.LastAudio(60);
                if (a.Length < 8000) { Log(Lang.T("Niente da registrare: manca l'audio della radio", "Nothing to record: no audio from the radio", "Nada que grabar: no llega audio de la radio", "Rien à enregistrer : pas d'audio de la radio", "Нечего записывать: нет звука от трансивера", "Nichts aufzunehmen: kein Audio vom Funkgerät")); return; }
                string dir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), HfSunSdr.Brand.DocsFolder);
                System.IO.Directory.CreateDirectory(dir);
                long qrg = _engine.Tci?.FreqA ?? 0;
                string path = System.IO.Path.Combine(dir, $"rx-{DateTime.Now:yyyyMMdd-HHmmss}-{qrg / 1000.0:0.00}kHz-pitch{_engine.Receiver.PitchHz:0}.wav".Replace(',', '.'));
                HfSunSdr.Dsp.WavFile.WriteMono16(path, a, HfSunSdr.Dsp.CwReceiver.Rate);
                Log(Lang.T($"Registrato: {path}", $"Recorded: {path}", $"Grabado: {path}", $"Enregistré : {path}", $"Записано: {path}", $"Aufgenommen: {path}"));
                _flash = Lang.T($"Salvato in Documenti › {HfSunSdr.Brand.DocsFolder}: ", $"Saved in Documents › {HfSunSdr.Brand.DocsFolder}: ", $"Guardado en Documentos › {HfSunSdr.Brand.DocsFolder}: ", $"Enregistré dans Documents › {HfSunSdr.Brand.DocsFolder} : ", $"Сохранено в Документы › {HfSunSdr.Brand.DocsFolder}: ", $"Gespeichert in Dokumente › {HfSunSdr.Brand.DocsFolder}: ") + System.IO.Path.GetFileName(path);
                _flashUntil = DateTime.UtcNow.AddSeconds(8);
                _status.Text = _flash;
            }
            catch (Exception ex) { Log(Lang.T("Registrazione non riuscita: ", "Recording failed: ", "Grabación fallida: ", "Enregistrement échoué : ", "Ошибка записи: ", "Aufnahme fehlgeschlagen: ") + ex.Message); }
        }

        /// <summary>Pitch preso dalla radio: si segue se cambia di almeno 8 Hz.</summary>
        private void AutoPitch()
        {
            if (!_s.AutoPitch || DateTime.UtcNow < _manualPitchUntil) return;
            var p = _engine.RadioPitch(out string src);
            if (p is not double hz || Math.Abs(hz - _engine.Receiver.PitchHz) < 8) return;
            _s.PitchHz = hz;
            _engine.Receiver.SetPitch(hz);
            _wf.PitchHz = hz;
            Log($"Pitch {hz:0} Hz ({src})");
            _dirty = true;
        }

        /// <summary>
        /// 599 sul panorama di ExpertSDR3: «599-NOMINATIVO» rosso per l'ultimo e arancione per il penultimo. I vecchi si
        /// tolgono; con l'opzione spenta si tolgono tutti.
        /// </summary>
        private void Send599Spots()
        {
            var t = _engine.Tci;
            if (t == null || !t.Ready) return;
            foreach (var old in _sent599) _ = t.SpotDeleteAsync(old);
            _sent599.Clear();
            if (!AppSettings.InExpert(_s.Where599)) return;
            for (int i = 0; i < _reports.Count; i++)
            {
                string label = "599-" + (string.IsNullOrEmpty(_reports[i].call) ? (i + 1).ToString(CultureInfo.InvariantCulture) : _reports[i].call);
                _ = t.SpotAsync(label, _reports[i].hz, i == 0 ? _s.Spot599LastColor : _s.Spot599PrevColor, i == 0 ? Lang.T("ultimo 599", "last 599", "último 599", "dernier 599", "последний 599", "letztes 599") : Lang.T("penultimo 599", "previous 599", "penúltimo 599", "avant-dernier 599", "предпоследний 599", "vorletztes 599"));
                _sent599.Add(label);
            }
        }

        /// <summary>Frecce del 599 nella striscia (se si vedono su SunKey) e spot su ExpertSDR3 (se scelto).</summary>
        private void Show599()
        {
            _strip.Reports.Clear();
            if (AppSettings.InSunKey(_s.Where599)) _strip.Reports.AddRange(_reports);
            Update599Info();
            _strip.InvalidateVisual();
            Send599Spots();
        }

        /// <summary>Dopo le impostazioni: toglie da ExpertSDR3 gli spot che non ci devono più stare e rimette il resto.</summary>
        private void ApplySpotPlaces()
        {
            if (!AppSettings.InExpert(_s.SpotsWhere) && _engine.Tci is { Ready: true } t)
                foreach (var call in _spotted.Values.Distinct()) _ = t.SpotDeleteAsync(call);
            _spotted.Clear();
            Show599();
            UpdateLabels();
        }

        /// <summary>Nuovo 599: diventa l'ultimo; il precedente diventa il penultimo (se su un'altra frequenza).</summary>
        private void On599(long hz, string call)
        {
            if (!_s.Show599) return;   // tasto 599 spento
            // in un pile-up riconosciuto contano solo i 599 dalla parte dove il DX ascolta (non quelli del DX stesso o dall'altra parte)
            if (PileAuto && _pileInfo is { } pi && (pi.Up ? hz <= pi.DxHz + HfSunSdr.Spots.PileupDetector.NearHz : hz >= pi.DxHz - HfSunSdr.Spots.PileupDetector.NearHz)) return;
            // con il DX Track sentito, il 599 del DX stesso non conta: contano quelli di chi passa
            if (DxHeard && Math.Abs(hz - _dxHz) <= HfSunSdr.Spots.PileupDetector.NearHz) return;
            _pile.Add(hz, DateTime.UtcNow);
            if (_reports.Count > 0 && Math.Abs(_reports[0].hz - hz) < 80) _reports[0] = (hz, call, DateTime.UtcNow);
            else
            {
                _reports.Insert(0, (hz, call, DateTime.UtcNow));
                if (_reports.Count > 2) _reports.RemoveAt(2);
            }
            Show599();
            _strip.InvalidateVisual();
        }

        /// <summary>LED «Collegato» sotto Collega/Scollega: acceso verde con la radio pronta, spento altrimenti; sotto, il modello.</summary>
        private void SetLed(bool on, string model)
        {
            _led.Background = on ? Brushes.LimeGreen : new SolidColorBrush(Color.FromRgb(60, 60, 60));
            _led.BoxShadow = on ? new BoxShadows(new BoxShadow { Blur = 5, Color = Color.FromArgb(200, 50, 255, 50) }) : default;
            _ledText.Text = Lang.T("Collegato", "Connected", "Conectado", "Connecté", "Подключено", "Verbunden");
            _ledText.Foreground = on ? Brushes.LimeGreen : Brushes.DimGray;
            _radioName.Text = model;
            if (HfSunSdr.Brand.OnlyIcom && model.Length > 0) _icomModelBadge.Content = model;
            _radioName.IsVisible = model.Length > 0;
        }

        /// <summary>Modello della radio: dal TCI (SunSDR2DX → «SunSDR2 DX»), MB1, dal Flex (FLEX-8600) o dall'indirizzo CI-V (IC-7610 / IC-7760).</summary>
        private string RadioModel(Rig.IRadio t)
        {
            string d = (t.Device ?? "").Trim();
            if (_s.IsMb1 || d.Contains("MB1", StringComparison.OrdinalIgnoreCase)) return "SunSDR MB1";
            if (_s.IsFlex && d.Length == 0) return "FlexRadio";     // modello non ancora arrivato dalla radio
            if (d.Contains('/')) return _s.IsIcom ? "Icom" : d;      // modello Icom non ancora riconosciuto
            foreach (var suf in new[] { "DX", "PRO", "QRP" })
                if (d.StartsWith("SunSDR", StringComparison.OrdinalIgnoreCase) && d.EndsWith(suf, StringComparison.OrdinalIgnoreCase) && d.Length > suf.Length && d[d.Length - suf.Length - 1] != ' ')
                    return d[..^suf.Length] + " " + d[^suf.Length..];
            return d;
        }

        private void UpdateStatus()
        {
            var t = _engine.Tci;
            while (_engine.LogLines.TryDequeue(out var l)) _lastLog = l;
            UpdateConnectionStatus(t);
            UpdateDualFrequency(t);
            if (t == null)
            {
                if (DateTime.UtcNow < _flashUntil) _status.Text = _flash;
                else _status.Text = Lang.T("Radio scollegata (tasto Collega)", "Radio disconnected (Connect button)", "Radio desconectada (botón Conectar)", "Radio déconnectée (bouton Connecter)", "Трансивер отключён (кнопка Подключить)", "Funkgerät getrennt (Taste Verbinden)");
                _dot.Background = Brushes.Gray;
                ToolTip.SetTip(_dot, Lang.T("Scollegato", "Disconnected", "Desconectado", "Déconnecté", "Отключено", "Getrennt"));
                SetLed(false, "");
                _cwChecked = false;
                return;
            }
            var d = _engine.Receiver.Decoder;
            WatchXit(t);
            ForceCwOnConnect(t);
            if (_flashError && DateTime.UtcNow >= _flashUntil) { _flashError = false; _status.ClearValue(TextBlock.ForegroundProperty); }
            if (DateTime.UtcNow < _flashUntil) _status.Text = _flash;
            else if (t.Ready)
            {
                _notReadySince = DateTime.MaxValue;
                string mode = t.Modulation.ToUpperInvariant();
                _status.Text = $"{(HfSunSdr.Brand.OnlyIcom ? "RX " : "")}{Qrg(t.FreqA)}{(HfSunSdr.Brand.OnlyIcom ? " / " : " ")}{mode}{(t.Split ? " SPLIT" : "")}{(t.Trx ? " TX" : "")}";
                if (HfSunSdr.Brand.OnlyIcom)
                {
                    _status.Text = t.Trx ? "TX" : "";
                    _status.Foreground = Brushes.LightGreen;
                }
                ToolTip.SetTip(_status, $"{t.Device} via {t.LinkName} {t.Endpoint}" + (t.Split ? Lang.T($" · TX su {Qrg(t.FreqB)}", $" · TX on {Qrg(t.FreqB)}", $" · TX en {Qrg(t.FreqB)}", $" · TX sur {Qrg(t.FreqB)}", $" · TX на {Qrg(t.FreqB)}", $" · TX auf {Qrg(t.FreqB)}") : ""));
                _dot.Background = t.Trx ? Brushes.Red : t.IsCw ? (HfSunSdr.Brand.OnlyIcom ? Brushes.Transparent : Brushes.LimeGreen) : Brushes.Orange;
                ToolTip.SetTip(_dot, t.IsCw ? Lang.T("Collegato, modo CW", "Connected, CW mode", "Conectado, modo CW", "Connecté, mode CW", "Подключено, режим CW", "Verbunden, Betriebsart CW") : Lang.T("Collegato: per decodificare metti la radio in CW", "Connected: put the radio in CW to decode", "Conectado: pon la radio en CW para decodificar", "Connecté : mettez la radio en CW pour décoder", "Подключено: переведите трансивер в CW для декодирования", "Verbunden: Funkgerät zum Dekodieren auf CW stellen"));
                SetLed(true, RadioModel(t));
                UpdateTxInfo(t);
                if (t is IcomClient icom)
                {
                    _dualWatch.IsEnabled = icom.CatOnline && icom.Ready && !icom.Trx;
                    _dualWatch.IsChecked = icom.DualWatch;
                    _iqSelect.IsVisible = icom.SupportsSubIq;
                    _iqSelect.IsEnabled = icom.SupportsSubIq
                        && icom.Ready && !icom.Trx && icom.IqActive
                        && icom.SubIqRequested == icom.SubIqActive
                        && (icom.SubIqActive || (icom.DualWatch && !icom.Split && icom.SubRxHz > 0));

                    _iqSelect.IsChecked = icom.IqActive && icom.SubIqActive;
                    _iqSelect.Content = !icom.Ready || !icom.IqActive
                        ? "IQ: --"
                        : icom.SubIqRequested != icom.SubIqActive
                            ? "IQ: WAIT"
                            : icom.SubIqActive ? "IQ: SUB" : "IQ: MAIN";
                }
                else
                {
                    _dualWatch.IsEnabled = false;
                    _iqSelect.IsVisible = false;
                    _iqSelect.IsEnabled = false;
                    _iqSelect.IsChecked = false;
                    _iqSelect.Content = "IQ: --";
                    _dualWatch.IsChecked = false;
                }
            }
            else
            {
                if (_notReadySince == DateTime.MaxValue) _notReadySince = DateTime.UtcNow;
                // dopo qualche secondo senza radio: cosa controllare, in parole semplici
                string? hint = (DateTime.UtcNow - _notReadySince).TotalSeconds > 6 ? ConnectionHint(t.Connected) : null;
                _status.Text = hint ?? (t.Connected ? Lang.T($"{t.LinkName} collegato, attendo la radio", $"{t.LinkName} connected, waiting for the radio", $"{t.LinkName} conectado, esperando la radio", $"{t.LinkName} connecté, en attente de la radio", $"{t.LinkName} подключён, ожидание трансивера", $"{t.LinkName} verbunden, warte auf das Funkgerät") : Lang.T($"{t.LinkName} {t.Endpoint} non raggiungibile", $"{t.LinkName} {t.Endpoint} not reachable", $"{t.LinkName} {t.Endpoint} no accesible", $"{t.LinkName} {t.Endpoint} injoignable", $"{t.LinkName} {t.Endpoint} недоступен", $"{t.LinkName} {t.Endpoint} nicht erreichbar"));
                ToolTip.SetTip(_status, hint != null ? ConnectionHelp(t.Connected) : null);
                _dot.Background = t.Connected ? Brushes.Orange : Brushes.Gray;
                ToolTip.SetTip(_dot, _lastLog ?? t.Status);
                SetLed(false, "");
                UpdateTxInfo(t);
                if (t is IcomClient icom)
                {
                    _dualWatch.IsEnabled = icom.CatOnline && icom.Ready && !icom.Trx;
                    _dualWatch.IsChecked = icom.DualWatch;
                    _iqSelect.IsVisible = icom.SupportsSubIq;
                    _iqSelect.IsEnabled = icom.SupportsSubIq
                        && icom.Ready && !icom.Trx && icom.IqActive
                        && icom.SubIqRequested == icom.SubIqActive
                        && (icom.SubIqActive || (icom.DualWatch && !icom.Split && icom.SubRxHz > 0));

                    _iqSelect.IsChecked = icom.IqActive && icom.SubIqActive;
                    _iqSelect.Content = !icom.Ready || !icom.IqActive
                        ? "IQ: --"
                        : icom.SubIqRequested != icom.SubIqActive
                            ? "IQ: WAIT"
                            : icom.SubIqActive ? "IQ: SUB" : "IQ: MAIN";
                }
                else
                {
                    _dualWatch.IsEnabled = false;
                    _iqSelect.IsVisible = false;
                    _iqSelect.IsEnabled = false;
                    _iqSelect.IsChecked = false;
                    _iqSelect.Content = "IQ: --";
                    _dualWatch.IsChecked = false;
                }
            }
            // con la radio pronta la scritta frequenza/modo ha larghezza fissa (posto per "28025.00 CW SPLIT"):
            // così la targhetta XIT resta sempre nello stesso punto, anche quando compare SPLIT o TX
            if (t.Ready)
            {
                if (_statusFixedW <= 0)
                {
                    var probe = new TextBlock { FontFamily = _status.FontFamily, FontSize = _status.FontSize, FontWeight = _status.FontWeight, Text = HfSunSdr.Brand.OnlyIcom ? "RX 50095.00 / CW SPLIT TX" : "28025.00 CW SPLIT" };
                    probe.Measure(Size.Infinity);
                    _statusFixedW = Math.Ceiling(probe.DesiredSize.Width) ;
                }
                _status.Width = _statusFixedW;
            }
            else _status.Width = double.NaN;
            // con un segnale: velocità, rapporto linea/punto misurato e S/N (il pitch passa nel suggerimento)
            string ratio = d.DashRatio.ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ',');
            _rxInfo.Text = d.SnrDb > 6 ? $"{d.Wpm:0} WPM {ratio}:1 {d.SnrDb:0} dB" : $"{_engine.Receiver.PitchHz:0} Hz";
            ToolTip.SetTip(_rxInfo, (_engine.DeepActive ? Lang.T("Decodifica DeepCW", "DeepCW decoding", "Decodificación DeepCW", "Décodage DeepCW", "Декодирование DeepCW", "DeepCW-Dekodierung") : Lang.T("Decodifica classica", "Classic decoding", "Decodificación clásica", "Décodage classique", "Классическое декодирование", "Klassische Dekodierung")) + Lang.T($" · pitch {_engine.Receiver.PitchHz:0} Hz, segnale a {_engine.Receiver.DecodeHz:0} Hz · linea/punto {ratio}:1 (si adatta da 2:1 a 4:1), peso {d.Weight * 100:+0;-0;0} %", $" · pitch {_engine.Receiver.PitchHz:0} Hz, signal at {_engine.Receiver.DecodeHz:0} Hz · dash/dot {ratio}:1 (adapts from 2:1 to 4:1), weight {d.Weight * 100:+0;-0;0} %", $" · tono {_engine.Receiver.PitchHz:0} Hz, señal a {_engine.Receiver.DecodeHz:0} Hz · raya/punto {ratio}:1 (se adapta de 2:1 a 4:1), peso {d.Weight * 100:+0;-0;0} %", $" · tonalité {_engine.Receiver.PitchHz:0} Hz, signal à {_engine.Receiver.DecodeHz:0} Hz · trait/point {ratio}:1 (s'adapte de 2:1 à 4:1), poids {d.Weight * 100:+0;-0;0} %", $" · тон {_engine.Receiver.PitchHz:0} Гц, сигнал на {_engine.Receiver.DecodeHz:0} Гц · тире/точка {ratio}:1 (подстраивается от 2:1 до 4:1), вес {d.Weight * 100:+0;-0;0} %", $" · Tonhöhe {_engine.Receiver.PitchHz:0} Hz, Signal bei {_engine.Receiver.DecodeHz:0} Hz · Strich/Punkt {ratio}:1 (passt sich von 2:1 bis 4:1 an), Gewichtung {d.Weight * 100:+0;-0;0} %"));
        }

        /// <summary>
        /// Nominativi sulla cascata: quelli del cluster (se acceso) e quelli decodificati (skimmer e decodificatore
        /// principale), alla loro frequenza audio = pitch ± (frequenza − VFO A).
        /// </summary>
        private void UpdateLabels()
        {
            _wf.Labels.Clear();
            var tci = _engine.Tci;
            long dial = tci?.FreqA ?? 0;
            if (dial > 0)
            {
                double pitch = _engine.Receiver.PitchHz;
                int sign = tci!.IsCwLower ? -1 : 1;
                double Audio(long hz) => pitch + sign * (hz - dial);
                long span = (long)(HWaterfall.MaxHz - HWaterfall.MinHz);
                if (_s.ClusterOn && _engine.Cluster is { } cl)
                    foreach (var sp in cl.Spots(dial - span, dial + span))
                    {
                        double a = Audio(sp.FrequencyHz);
                        if (a >= HWaterfall.MinHz && a <= HWaterfall.MaxHz) _wf.Labels.Add((a, sp.Call, true));
                    }
                bool show = AppSettings.InSunKey(_s.SpotsWhere);
                if (_engine.Skimmer is { } sk)
                    foreach (var c in sk.Channels)
                    {
                        double a = Audio(c.FrequencyHz);
                        if (a < HWaterfall.MinHz || a > HWaterfall.MaxHz) continue;
                        if (show && _engine.CallOf(c, c.Text) is { } call) _wf.Labels.Add((a, call, false));
                    }
            }
            // il decodificatore principale: l'ultimo nominativo nel testo recente, sul segnale che sta seguendo
            int n = Math.Min(_rxText.Length, 160);
            if (n > 0 && AppSettings.InSunKey(_s.SpotsWhere) && _engine.MainCall(_rxText.ToString(_rxText.Length - n, n)) is { } mine
                && !_wf.Labels.Any(l => !l.cluster && l.call == mine))
                _wf.Labels.Add((_engine.Receiver.DecodeHz, mine, false));
            if (_decodePanel.IsVisible) _wf.InvalidateVisual();
        }

        private bool _lastUiSubIq;

        private void UpdateSkimmer()
        {
            bool subIq = _engine.Tci is IcomClient icomIq && icomIq.SubIqActive;

            if (_lastUiSubIq != subIq)
            {
                _lastUiSubIq = subIq;
                _strip.ClearSpectrum();
                _rows.Clear();
                _rowById.Clear();
                _detailCalls.Clear();
                _spotted.Clear();
                _reports.Clear();
                _strip.Stations.Clear();
                _strip.ClusterSpots.Clear();
                _pileInfo = null;
                _pileSeen = DateTime.MinValue;
                _dxSeen = default;
                _dxHz = 0;
                _strip.InvalidateVisual();
            }

            if (_engine.Tci is IcomClient iqRadio
                && iqRadio.SupportsSubIq
                && (!iqRadio.IqActive
                    || iqRadio.SubIqRequested != iqRadio.SubIqActive
                    || _engine.SkimmerSubIq != iqRadio.SubIqActive))
            {
                _strip.ClearSpectrum();
                _rows.Clear();
                _rowById.Clear();
                _detailCalls.Clear();
                _spotted.Clear();
                _reports.Clear();
                return;
            }

            bool ic7300 = _s.IsIc7300;
            foreach (var (b, _) in _bwButtons) b.IsVisible = !ic7300;
            var ic73 = _engine.Tci as IcomClient;
            if (ic73 is { Ic7300: false }) ic73 = null;
            long scopeHalf = ic73?.ScopeHalfSpan ?? 0;
            foreach (var (b, h) in _spanButtons) { b.IsVisible = ic7300; b.IsChecked = scopeHalf > 0 ? h == scopeHalf : h == _scopeWanted; }
            var sk = _engine.Skimmer;
            if (sk == null && _s.IsFtdx10) { _skimInfo.Text = Lang.T("FTDX10: niente I/Q dalla radio, skimmer non disponibile", "FTDX10: no I/Q from the radio, skimmer not available", "FTDX10: sin I/Q de la radio, skimmer no disponible", "FTDX10 : pas d'I/Q de la radio, skimmer indisponible", "FTDX10: нет I/Q от трансивера, скиммер недоступен", "FTDX10: kein I/Q vom Funkgerät, Skimmer nicht verfügbar"); return; }
            if (sk == null) { _skimInfo.Text = _engine.Tci?.Ready == true ? Lang.T("attendo il flusso IQ…", "waiting for the IQ stream…", "esperando el flujo IQ…", "en attente du flux IQ…", "ожидание потока IQ…", "warte auf den IQ-Stream…") : Lang.T("radio non collegata", "radio not connected", "radio no conectada", "radio non connectée", "трансивер не подключён", "Funkgerät nicht verbunden"); return; }
            var chans = sk.Channels;
            var seen = new HashSet<int>();
            var cty = _engine.Cty;
            string band = CurrentBand();
            var stationCalls = new Dictionary<int, string>();
            foreach (var c in chans)
            {
                if (c.CharCount < 3) continue;   // niente righe per i segnali che non hanno ancora dato testo
                string text0 = c.Text;
                string? call0 = _engine.CallOf(c, text0.Trim());
                if (call0 != null) stationCalls[c.Id] = call0;
                // righe di solo rumore («I EI EEE EE IE»): non si mostrano
                {
                    string tail = (text0.Length > 60 ? text0[^60..] : text0);
                    if (call0 != null) tail = tail.Replace(call0, " ");
                    if (HfSunSdr.Morse.NoiseText.IsNoise(tail, call0 != null)) { stationCalls.Remove(c.Id); continue; }
                }
                bool isCq = IsCq(text0);
                // filtri «solo CQ» e «solo nuovi» (i doppi su questa banda spariscono)
                if (_s.SkimOnlyCq && !isCq) continue;
                if (_s.SkimTrust && HfSunSdr.Morse.DecodeQuality.Score(text0, c.DeepStream, _engine.Calls) < (call0 != null ? HfSunSdr.Morse.DecodeQuality.CallThreshold : HfSunSdr.Morse.DecodeQuality.Threshold)) continue;   // «Trust»: solo righe decodificate bene (con un nominativo basta meno)

                if (_s.SkimOnlyNew && (call0 == null || _worked.Status(call0, HfSunSdr.Logging.Adif.Band(c.FrequencyHz)) == HfSunSdr.Logging.WorkedStatus.Dupe)) continue;
                seen.Add(c.Id);
                if (!_rowById.TryGetValue(c.Id, out var r))
                {
                    r = new SkimmerRow { Id = c.Id };
                    _rowById[c.Id] = r;
                    int pos = 0;
                    while (pos < _rows.Count && _rows[pos].FrequencyHz < c.FrequencyHz) pos++;
                    _rows.Insert(pos, r);
                }
                r.FrequencyHz = c.FrequencyHz;
                r.Freq = Qrg(c.FrequencyHz);
                string text = c.Text.Trim();
                string? call = _engine.CallOf(c, text);
                r.Call = call ?? "";
                r.IsDx = _dx.Length > 0 && (call == _dx || System.Text.RegularExpressions.Regex.IsMatch(text.Length > 80 ? text[^80..] : text, $@"(?<![A-Z0-9/]){System.Text.RegularExpressions.Regex.Escape(_dx)}(?![A-Z0-9/])"));
                if (r.IsDx) { call = _dx; r.Call = _dx; _dxHz = c.FrequencyHz; _dxSeen = DateTime.UtcNow; }
                r.NormalBrush = (call != null ? WorkedBrush(call, HfSunSdr.Logging.Adif.Band(c.FrequencyHz)) : null) ?? Brushes.Gold;
                string? provisional = call == null
                    ? _engine.ProvisionalCallOf(c)
                    : null;

                r.DisplayCall = r.Call.Length > 0
                    ? r.Call
                    : provisional ?? "";

                r.CallBrush = provisional != null
                    ? Brushes.Gray
                    : r.IsDx ? (_huntBlink ? Brushes.White : DxOrange) : r.NormalBrush;
                var ent = call != null ? cty?.Lookup(call) : null;
                r.Pfx = ent?.Prefix ?? "";
                r.Country = ent != null ? $"{ent.Name} · {ent.Continent} · CQ {ent.CqZone}" : "";
                r.Cq = r.IsDx ? "DX" : IsCq(text) ? "CQ" : "";
                r.CqBack = r.IsDx ? DxOrange : SkimmerRow.CqBlue;
                if (r.IsDx) _dxWpm = c.Wpm;
                r.Wpm = c.Wpm.ToString("0", CultureInfo.InvariantCulture);
                int displayChars = HfSunSdr.Brand.OnlyIcom ? 120 : 60;
                r.Text = text.Length > displayChars
                    ? text[^displayChars..] : text;
                r.FullText = text;
                if (call != null) _engine.SpotServer?.Spot(c.FrequencyHz, call, c.SnrDb, c.Wpm, text.Contains("CQ"));
                // registro dettagliato: ogni nominativo nuovo letto da un canale dello skimmer, col testo decodificato
                if (call != null && Engine.Detailed && (!_detailCalls.TryGetValue(c.Id, out var dc) || dc != call))
                {
                    _detailCalls[c.Id] = call;
                    if (_detailCalls.Count > 3000) _detailCalls.Clear();
                    Engine.LogDetail(string.Create(CultureInfo.InvariantCulture, $"SKIMMER {c.FrequencyHz / 1000.0:0.0} kHz {call} {c.SnrDb:0} dB {c.Wpm:0} WPM | {(text.Length > 80 ? text[^80..] : text).Trim()}"));
                }
                if (call != null && AppSettings.InExpert(_s.SpotsWhere) && _engine.Tci?.Ready == true && (!_spotted.TryGetValue(c.Id, out var sc) || sc != call))
                {
                    // il nominativo si completa man mano (IK0A → IK0ABC): lo spot parziale si toglie
                    if (sc != null && !_spotted.Where(kv => kv.Key != c.Id).Any(kv => kv.Value == sc)) _ = _engine.Tci.SpotDeleteAsync(sc);
                    _spotted[c.Id] = call;
                    _ = _engine.Tci.SpotAsync(call, c.FrequencyHz, _s.SpotColor, $"{c.Wpm:0}WPM");
                }
            }
            for (int i = _rows.Count - 1; i >= 0; i--)
                if (!seen.Contains(_rows[i].Id)) { _rowById.Remove(_rows[i].Id); _spotted.Remove(_rows[i].Id); _rows.RemoveAt(i); }
            // frecce 599 nell'elenco e striscia della banda
            bool arrows = AppSettings.InSunKey(_s.Where599);
            foreach (var r in _rows)
            {
                r.Mark1 = arrows && _reports.Count > 0 && Math.Abs(_reports[0].hz - r.FrequencyHz) < 80 ? "▶" : "";
                r.Mark2 = arrows && r.Mark1 == "" && _reports.Count > 1 && Math.Abs(_reports[1].hz - r.FrequencyHz) < 80 ? "▶" : "";
            }
            _strip.Stations.Clear();
            foreach (var c in chans) _strip.Stations.Add((c.FrequencyHz, stationCalls.TryGetValue(c.Id, out var sc2) ? sc2 : ""));
            // pile-up riconosciuto dai segnali dello skimmer
            var pile = !AutoPileup ? null : HfSunSdr.Spots.PileupDetector.Detect(chans.Select(c => (c.FrequencyHz, c.Text, stationCalls.TryGetValue(c.Id, out var pc) ? pc : (string?)null)).ToList());
            bool wasActive = PileActive;
            if (pile != null) { _pileInfo = pile; _pileSeen = DateTime.UtcNow; }
            UpdatePileLook();
            if (pile != null || wasActive != PileActive) Update599Info();
            _strip.ClusterSpots.Clear();
            // IC-7300: il panorama è lo scope della radio (se arriva), non lo spettro dello skimmer
            var scope = ic73?.Scope is { } scv && (DateTime.UtcNow - scv.at).TotalSeconds < 3 ? scv : ((float[] row, long lo, long hi, DateTime at)?)null;
            long panLo = scope?.lo ?? sk.CenterHz - sk.SampleRate / 2, panHi = scope?.hi ?? sk.CenterHz + sk.SampleRate / 2;
            if (_s.ClusterOn && _engine.Cluster is { } cl)
                foreach (var sp in cl.Spots(panLo, panHi)) _strip.ClusterSpots.Add((sp.FrequencyHz, sp.Call));
            if (scope is { } sv) _strip.SetSpectrum(sv.row, (sv.lo + sv.hi) / 2, (int)((sv.hi - sv.lo) / 0.96));
            else if (_engine.LastSkimmerRow is { } row) _strip.SetSpectrum(row, sk.CenterHz, sk.SampleRate);
            if (_engine.Tci is { } tci)
            {
                if (tci is IcomClient icom && icom.SubIqActive)
                {
                    _strip.VfoA = icom.SubRxHz;
                    _strip.VfoB = 0;
                    _strip.Split = false;
                }
                else
                {
                    _strip.VfoA = tci.FreqA;
                    _strip.VfoB = tci.FreqB;
                    _strip.Split = tci.Split;
                }
            }
            if (HfSunSdr.Brand.OnlyIcom && _displaySpanHz > 0 && !ic7300)
                _strip.SetDisplaySpan(_displaySpanHz);
            _strip.InvalidateVisual();
            int logs = _engine.SpotServer?.ClientCount ?? 0;
            int deepN = sk.DeepChannelCount;
            _skimInfo.Text = ic73 != null
                ? Lang.T($"{_rows.Count} stazioni · decodifica nel filtro (~3 kHz)", $"{_rows.Count} stations · decoding in the filter (~3 kHz)", $"{_rows.Count} estaciones · decodificación en el filtro (~3 kHz)", $"{_rows.Count} stations · décodage dans le filtre (~3 kHz)", $"{_rows.Count} станций · декодирование в фильтре (~3 кГц)", $"{_rows.Count} Stationen · Dekodierung im Filter (~3 kHz)") + (scope == null ? Lang.T(" · scope non ricevuto", " · no scope data", " · sin datos del scope", " · pas de données du scope", " · нет данных спектроскопа", " · keine Scope-Daten") : "")
                : Lang.T($"{_rows.Count} stazioni · {sk.SampleRate / 1000} kHz · {chans.Count} segnali", $"{_rows.Count} stations · {sk.SampleRate / 1000} kHz · {chans.Count} signals", $"{_rows.Count} estaciones · {sk.SampleRate / 1000} kHz · {chans.Count} señales", $"{_rows.Count} stations · {sk.SampleRate / 1000} kHz · {chans.Count} signaux", $"{_rows.Count} станций · {sk.SampleRate / 1000} кГц · {chans.Count} сигналов", $"{_rows.Count} Stationen · {sk.SampleRate / 1000} kHz · {chans.Count} Signale") + (HfSunSdr.Brand.NewEngine ? Lang.T("  (motore potenziato)", "  (enhanced engine)", "  (motor mejorado)", "  (moteur renforcé)", "  (усиленный движок)", "  (verstärkte Engine)") : deepN > 0 ? $" ({deepN} DeepCW)" : "") + (logs > 0 ? Lang.T($" · {logs} log collegati", $" · {logs} loggers connected", $" · {logs} programas de log conectados", $" · {logs} logiciels de log connectés", $" · подключено журналов: {logs}", $" · {logs} Logprogramme verbunden") : "");
        }

        /// <summary>Il file .adi dei QSO: quello scelto in ⚙ oppure Documenti › CWKey › cwkey.adi.</summary>
        private string LogFilePath() => string.IsNullOrWhiteSpace(_s.LogFile) ? DefaultLogFile() : _s.LogFile;

        /// <summary>Rilegge (in sottofondo) il proprio file .adi per i colori dei nominativi già collegati.</summary>
        private void ReloadWorked()
        {
            string path = LogFilePath();
            System.Threading.Tasks.Task.Run(() =>
            {
                int n = _worked.Load(path);
                Engine.LogToFile($"Log per i colori: {path} ({n} QSO, {_worked.Count} nominativi)");
                // il contest in corso: i QSO dall'inizio del contest, con paesi e zone da cty.dat (atteso se non è ancora caricato)
                for (int k = 0; k < 50 && _engine.Cty == null; k++) System.Threading.Thread.Sleep(100);
                var sc = HfSunSdr.Logging.ContestScore.FromFile(path, _s.ContestStartUtc ?? DateTime.UtcNow, _engine.Cty, _s.MyCall);
                _score = sc;
                Engine.LogToFile($"Contest dal {_s.ContestStartUtc:yyyy-MM-dd HH:mm}Z: {sc.Qsos} QSO, {sc.Countries} paesi + {sc.Zones} zone, {sc.Points} punti");
                Dispatcher.UIThread.Post(() => { UpdateLabels(); UpdateSkimmer(); UpdateCallHint(); });
            });
        }

        private DateTime _notReadySince = DateTime.MaxValue;
        private bool _cwChecked;

        /// <summary>
        /// Solo al collegamento: appena la radio dice in che modo è, se non è in CW (USB, LSB…) CWKey la mette in CW.
        /// Dopo non la tocca più: se l'operatore passa a mano in USB, resta in USB. Si riarma a ogni nuovo collegamento.
        /// </summary>
        private void ForceCwOnConnect(HfSunSdr.Rig.IRadio t)
        {
            if (!t.Ready) { _cwChecked = false; return; }
            if (_cwChecked || string.IsNullOrEmpty(t.Modulation)) return;
            if (t is IcomClient icom && icom.SupportsSmartCw)
            {
                if (t.Trx) return;

                _cwChecked = true;
                _ = icom.SetBothCwFil3Async();
                Flash("Radio switched to CW / FIL3", 3);
                Log("IC-7760: MAIN and SUB set to CW / FIL3");
                return;
            }

            _cwChecked = true;
            if (t.IsCw || t.Trx) return;
            string old = t.Modulation.ToUpperInvariant();
            _ = t.SetModulationAsync("cw");
            Flash(Lang.T("Radio messa in CW", "Radio switched to CW", "Radio puesta en CW", "Radio passée en CW", "Трансивер переведён в CW", "Funkgerät auf CW umgeschaltet"), 3);
            Log(Lang.T($"La radio era in {old}: messa in CW", $"The radio was in {old}: switched to CW", $"La radio estaba en {old}: puesta en CW", $"La radio était en {old} : passée en CW", $"Трансивер был в {old}: переведён в CW", $"Das Funkgerät war in {old}: auf CW umgeschaltet"));
        }

        /// <summary>Riga di stato quando la radio non risponde: la cosa da controllare.</summary>
        private string ConnectionHint(bool connected)
        {
            if (_s.IsFtdx10) return Ftdx10Text.Hint;
            if (_s.IsIc7300)
                return Lang.T("IC-7300 non trovato: cavo USB sulla presa [USB] della radio? (passa sopra per l'aiuto)", "IC-7300 not found: USB cable on the radio [USB] socket? (hover for help)", "IC-7300 no encontrada: ¿cable USB en la toma [USB] de la radio? (pasa el ratón para ayuda)", "IC-7300 introuvable : câble USB sur la prise [USB] de la radio ? (survolez pour l'aide)", "IC-7300 не найден: USB-кабель в разъёме [USB] трансивера? (наведите для подсказки)", "IC-7300 nicht gefunden: USB-Kabel an der Buchse [USB] des Funkgeräts? (Maus darüber für Hilfe)");
            if (_s.IsIcom)
                return Lang.T("Icom non trovato: cavo USB sulla presa [USB 1] (IC-7610) o [USB B] (IC-7760)? (passa sopra per l'aiuto)", "Icom not found: USB cable on the [USB 1] (IC-7610) or [USB B] (IC-7760) socket? (hover for help)", "Icom no encontrada: ¿cable USB en la toma [USB 1] (IC-7610) o [USB B] (IC-7760)? (pasa el ratón para ayuda)", "Icom introuvable : câble USB sur la prise [USB 1] (IC-7610) ou [USB B] (IC-7760) ? (survolez pour l'aide)", "Icom не найден: USB-кабель в разъёме [USB 1] (IC-7610) или [USB B] (IC-7760)? (наведите для подсказки)", "Icom nicht gefunden: USB-Kabel an Buchse [USB 1] (IC-7610) oder [USB B] (IC-7760)? (Maus darüber für Hilfe)");
            if (_s.IsFlex)
                return connected
                    ? Lang.T("Flex collegato: apri SmartSDR o Maestro (passa sopra per l'aiuto)", "Flex connected: open SmartSDR or Maestro (hover for help)", "Flex conectada: abre SmartSDR o Maestro (pasa el ratón para ayuda)", "Flex connectée : ouvrez SmartSDR ou Maestro (survolez pour l'aide)", "Flex подключён: откройте SmartSDR или Maestro (наведите для подсказки)", "Flex verbunden: SmartSDR oder Maestro öffnen (Maus darüber für Hilfe)")
                    : Lang.T("FlexRadio non trovato: è acceso e in rete? (passa sopra per l'aiuto)", "FlexRadio not found: is it on and on the network? (hover for help)", "FlexRadio no encontrada: ¿está encendida y en la red? (pasa el ratón para ayuda)", "FlexRadio introuvable : est-elle allumée et sur le réseau ? (survolez pour l'aide)", "FlexRadio не найден: он включён и в сети? (наведите для подсказки)", "FlexRadio nicht gefunden: ist es an und im Netzwerk? (Maus darüber für Hilfe)");
            if (_s.IsThetis || _s.IsOtherTci)
                return connected
                    ? Lang.T($"TCI collegato: aspetto lo stato da {HfSunSdr.Brand.RadioApp} (passa sopra per l'aiuto)", $"TCI connected: waiting for the state from {HfSunSdr.Brand.RadioApp} (hover for help)", $"TCI conectado: esperando el estado de {HfSunSdr.Brand.RadioApp} (pasa el ratón para ayuda)", $"TCI connecté : en attente de l'état de {HfSunSdr.Brand.RadioApp} (survolez pour l'aide)", $"TCI подключён: жду состояние от {HfSunSdr.Brand.RadioApp} (наведите для справки)", $"TCI verbunden: warte auf den Zustand von {HfSunSdr.Brand.RadioApp} (Maus darüber für Hilfe)")
                    : Lang.T($"{HfSunSdr.Brand.RadioApp} non risponde: è aperto, con il server TCI acceso? (passa sopra per l'aiuto)", $"{HfSunSdr.Brand.RadioApp} does not answer: is it open, with the TCI server on? (hover for help)", $"{HfSunSdr.Brand.RadioApp} no responde: ¿está abierto, con el servidor TCI activo? (pasa el ratón para ayuda)", $"{HfSunSdr.Brand.RadioApp} ne répond pas : est-il ouvert, avec le serveur TCI actif ? (survolez pour l'aide)", $"{HfSunSdr.Brand.RadioApp} не отвечает: он открыт и сервер TCI включён? (наведите для справки)", $"{HfSunSdr.Brand.RadioApp} antwortet nicht: ist es offen und der TCI-Server an? (Maus darüber für Hilfe)");
            return connected
                ? Lang.T("TCI collegato: premi Start in ExpertSDR3 (passa sopra per l'aiuto)", "TCI connected: press Start in ExpertSDR3 (hover for help)", "TCI conectado: pulsa Start en ExpertSDR3 (pasa el ratón para ayuda)", "TCI connecté : appuyez sur Start dans ExpertSDR3 (survolez pour l'aide)", "TCI подключён: нажмите Start в ExpertSDR3 (наведите для подсказки)", "TCI verbunden: in ExpertSDR3 Start drücken (Maus darüber für Hilfe)")
                : Lang.T($"ExpertSDR3 non risponde: è aperto, con il TCI acceso? (passa sopra per l'aiuto)", $"ExpertSDR3 does not answer: is it open, with TCI on? (hover for help)", $"ExpertSDR3 no responde: ¿está abierto, con TCI activado? (pasa el ratón para ayuda)", $"ExpertSDR3 ne répond pas : est-il ouvert, avec TCI activé ? (survolez pour l'aide)", $"ExpertSDR3 не отвечает: он открыт и TCI включён? (наведите для подсказки)", $"ExpertSDR3 antwortet nicht: ist es offen und TCI eingeschaltet? (Maus darüber für Hilfe)");
        }

        /// <summary>Spiegazione passo per passo nel suggerimento della riga di stato.</summary>
        private string ConnectionHelp(bool connected)
        {
            if (_s.IsFtdx10) return Ftdx10Text.Steps;
            if (_s.IsIc7300)
                return Lang.T($"1. Accendi la radio e collega il cavo USB alla presa [USB] sul retro (driver «USB Driver» di Icom installato).\n2. Nella radio: MENU › SET › Connectors › CI-V › «CI-V USB Port» = Unlink from [REMOTE], «CI-V USB Baud Rate» = 115200; «ACC/USB Output Select» = AF.\n3. {HfSunSdr.Brand.Name} trova da solo la porta COM e la scheda audio «USB Audio CODEC».\n4. Per le macro CW metti il break-in (BK-IN) su SEMI o FULL.\n\n", $"1. Switch on the radio and connect the USB cable to the [USB] socket on the back (Icom \"USB Driver\" installed).\n2. In the radio: MENU › SET › Connectors › CI-V › \"CI-V USB Port\" = Unlink from [REMOTE], \"CI-V USB Baud Rate\" = 115200; \"ACC/USB Output Select\" = AF.\n3. {HfSunSdr.Brand.Name} finds the COM port and the \"USB Audio CODEC\" sound card by itself.\n4. For CW macros set break-in (BK-IN) to SEMI or FULL.\n\n", $"1. Enciende la radio y conecta el cable USB a la toma [USB] de detrás (controlador «USB Driver» de Icom instalado).\n2. En la radio: MENU › SET › Connectors › CI-V › «CI-V USB Port» = Unlink from [REMOTE], «CI-V USB Baud Rate» = 115200; «ACC/USB Output Select» = AF.\n3. {HfSunSdr.Brand.Name} encuentra por sí solo el puerto COM y la tarjeta de sonido «USB Audio CODEC».\n4. Para las macros CW pon el break-in (BK-IN) en SEMI o FULL.\n\n", $"1. Allumez la radio et branchez le câble USB sur la prise [USB] à l'arrière (pilote Icom «USB Driver» installé).\n2. Dans la radio : MENU › SET › Connectors › CI-V › «CI-V USB Port» = Unlink from [REMOTE], «CI-V USB Baud Rate» = 115200 ; «ACC/USB Output Select» = AF.\n3. {HfSunSdr.Brand.Name} trouve tout seul le port COM et la carte son «USB Audio CODEC».\n4. Pour les macros CW mettez le break-in (BK-IN) sur SEMI ou FULL.\n\n", $"1. Включите трансивер и подключите USB-кабель к разъёму [USB] на задней панели (установлен драйвер Icom «USB Driver»).\n2. В трансивере: MENU › SET › Connectors › CI-V › «CI-V USB Port» = Unlink from [REMOTE], «CI-V USB Baud Rate» = 115200; «ACC/USB Output Select» = AF.\n3. {HfSunSdr.Brand.Name} сам найдёт COM-порт и звуковую карту «USB Audio CODEC».\n4. Для CW-макросов установите break-in (BK-IN) в SEMI или FULL.\n\n", $"1. Schalte das Funkgerät ein und verbinde das USB-Kabel mit der Buchse [USB] auf der Rückseite (Icom-Treiber «USB Driver» installiert).\n2. Im Funkgerät: MENU › SET › Connectors › CI-V › «CI-V USB Port» = Unlink from [REMOTE], «CI-V USB Baud Rate» = 115200; «ACC/USB Output Select» = AF.\n3. {HfSunSdr.Brand.Name} findet den COM-Port und die Soundkarte «USB Audio CODEC» selbst.\n4. Für CW-Makros stelle Break-in (BK-IN) auf SEMI oder FULL.\n\n") + Ic7300Text.Limit;
            if (_s.IsIcom)
                return Lang.T($"1. Accendi la radio e collega il cavo USB alla presa [USB 1] sul retro dell'IC-7610, o alla presa [USB B] sul retro del controller dell'IC-7760 (driver «USB Driver» di Icom installato).\n2. {HfSunSdr.Brand.Name} prova da solo le porte COM; se vuoi, sceglila in ⚙ › Connessione.\n3. Per skimmer e decodificatore collega anche il cavo USB 3.0 alla presa [USB 2] dell'IC-7610, o alla presa [USB] del deck RF dell'IC-7760, e installa il «USB I/Q Package» di Icom per la tua radio. Chiudi HDSDR se è aperto.\n4. Per le macro CW metti il break-in (BK-IN) su SEMI o FULL.", $"1. Switch on the radio and connect the USB cable to the [USB 1] socket on the back of the IC-7610, or to the [USB B] socket on the back of the IC-7760 controller (Icom \"USB Driver\" installed).\n2. {HfSunSdr.Brand.Name} tries the COM ports by itself; if you like, choose it in ⚙ › Connection.\n3. For the skimmer and the decoder also connect the USB 3.0 cable to the [USB 2] socket of the IC-7610, or to the [USB] socket of the IC-7760 RF deck, and install the Icom \"USB I/Q Package\" for your radio. Close HDSDR if it is open.\n4. For CW macros set break-in (BK-IN) to SEMI or FULL.", $"1. Enciende la radio y conecta el cable USB a la toma [USB 1] de la parte trasera del IC-7610, o a la toma [USB B] de la parte trasera del controlador del IC-7760 (controlador «USB Driver» de Icom instalado).\n2. {HfSunSdr.Brand.Name} prueba los puertos COM por sí solo; si quieres, elígelo en ⚙ › Conexión.\n3. Para el skimmer y el decodificador conecta también el cable USB 3.0 a la toma [USB 2] del IC-7610, o a la toma [USB] del módulo RF del IC-7760, e instala el «USB I/Q Package» de Icom para tu radio. Cierra HDSDR si está abierto.\n4. Para las macros CW pon el break-in (BK-IN) en SEMI o FULL.", $"1. Allumez la radio et branchez le câble USB sur la prise [USB 1] à l'arrière de l'IC-7610, ou sur la prise [USB B] à l'arrière du contrôleur de l'IC-7760 (pilote Icom «USB Driver» installé).\n2. {HfSunSdr.Brand.Name} essaie les ports COM tout seul ; si vous voulez, choisissez-le dans ⚙ › Connexion.\n3. Pour le skimmer et le décodeur branchez aussi le câble USB 3.0 sur la prise [USB 2] de l'IC-7610, ou sur la prise [USB] du module RF de l'IC-7760, et installez le «USB I/Q Package» d'Icom pour votre radio. Fermez HDSDR s'il est ouvert.\n4. Pour les macros CW mettez le break-in (BK-IN) sur SEMI ou FULL.", $"1. Включите трансивер и подключите USB-кабель к разъёму [USB 1] на задней панели IC-7610 или к разъёму [USB B] на задней панели контроллера IC-7760 (драйвер Icom «USB Driver» установлен).\n2. {HfSunSdr.Brand.Name} сам перебирает COM-порты; при желании выберите порт в ⚙ › Подключение.\n3. Для скиммера и декодера подключите также кабель USB 3.0 к разъёму [USB 2] IC-7610 или к разъёму [USB] RF-блока IC-7760 и установите «USB I/Q Package» от Icom для вашего трансивера. Закройте HDSDR, если он открыт.\n4. Для CW-макросов установите break-in (BK-IN) в SEMI или FULL.", $"1. Funkgerät einschalten und das USB-Kabel an die Buchse [USB 1] auf der Rückseite des IC-7610 oder an die Buchse [USB B] auf der Rückseite des IC-7760-Controllers anschließen (Icom-Treiber «USB Driver» installiert).\n2. {HfSunSdr.Brand.Name} probiert die COM-Ports selbst; wenn du willst, wähle ihn in ⚙ › Verbindung.\n3. Für Skimmer und Decoder auch das USB-3.0-Kabel an die Buchse [USB 2] des IC-7610 oder an die Buchse [USB] des HF-Teils des IC-7760 anschließen und das Icom «USB I/Q Package» für dein Funkgerät installieren. HDSDR schließen, falls offen.\n4. Für CW-Makros Break-in (BK-IN) auf SEMI oder FULL stellen.");
            if (_s.IsFlex)
                return connected
                    ? Lang.T($"{HfSunSdr.Brand.Name} è collegato alla radio ma aspetta una postazione SmartSDR o Maestro a cui agganciarsi.\n1. Apri SmartSDR (o accendi Maestro) e collegalo alla radio.\n2. Controlla che ci sia una slice in CW.\n3. Se audio o skimmer non arrivano: su Windows aggiungi {HfSunSdr.Brand.Name} alle app consentite dal firewall, sia per le reti private sia per quelle pubbliche.", $"{HfSunSdr.Brand.Name} is connected to the radio but is waiting for a SmartSDR or Maestro station to bind to.\n1. Open SmartSDR (or switch on Maestro) and connect it to the radio.\n2. Check there is a slice in CW.\n3. If audio or the skimmer do not arrive: on Windows add {HfSunSdr.Brand.Name} to the apps allowed through the firewall, for both private and public networks.", $"{HfSunSdr.Brand.Name} está conectado a la radio pero espera una estación SmartSDR o Maestro a la que enlazarse.\n1. Abre SmartSDR (o enciende Maestro) y conéctalo a la radio.\n2. Comprueba que hay una slice en CW.\n3. Si no llegan el audio o el skimmer: en Windows añade {HfSunSdr.Brand.Name} a las aplicaciones permitidas en el cortafuegos, para redes privadas y públicas.", $"{HfSunSdr.Brand.Name} est connecté à la radio mais attend une station SmartSDR ou Maestro à laquelle se lier.\n1. Ouvrez SmartSDR (ou allumez Maestro) et connectez-le à la radio.\n2. Vérifiez qu'il y a une slice en CW.\n3. Si l'audio ou le skimmer n'arrivent pas : sous Windows ajoutez {HfSunSdr.Brand.Name} aux applications autorisées par le pare-feu, pour les réseaux privés et publics.", $"{HfSunSdr.Brand.Name} подключён к трансиверу, но ждёт станцию SmartSDR или Maestro для привязки.\n1. Откройте SmartSDR (или включите Maestro) и подключите его к трансиверу.\n2. Проверьте, что есть slice в CW.\n3. Если нет звука или скиммера: в Windows добавьте {HfSunSdr.Brand.Name} в разрешённые приложения брандмауэра для частных и общественных сетей.", $"{HfSunSdr.Brand.Name} ist mit dem Funkgerät verbunden, wartet aber auf eine SmartSDR- oder Maestro-Station zum Binden.\n1. SmartSDR öffnen (oder Maestro einschalten) und mit dem Funkgerät verbinden.\n2. Prüfen, dass es einen Slice in CW gibt.\n3. Wenn Audio oder Skimmer nicht ankommen: unter Windows {HfSunSdr.Brand.Name} zu den in der Firewall zugelassenen Apps hinzufügen, für private und öffentliche Netzwerke.")
                    : Lang.T($"1. Controlla che il FlexRadio sia acceso e collegato alla stessa rete del PC.\n2. In ⚙ › Radio lascia vuoto l'indirizzo per cercarlo da solo, oppure scrivi l'IP che vedi in SmartSDR.\n3. Su Windows aggiungi {HfSunSdr.Brand.Name} alle app consentite dal firewall (reti private e pubbliche).\n4. Poi premi Collega.", $"1. Check the FlexRadio is on and on the same network as the PC.\n2. In ⚙ › Radio leave the address empty to find it automatically, or type the IP shown in SmartSDR.\n3. On Windows add {HfSunSdr.Brand.Name} to the apps allowed through the firewall (private and public networks).\n4. Then press Connect.", $"1. Comprueba que la FlexRadio está encendida y en la misma red que el PC.\n2. En ⚙ › Radio deja la dirección vacía para encontrarla automáticamente, o escribe la IP que muestra SmartSDR.\n3. En Windows añade {HfSunSdr.Brand.Name} a las aplicaciones permitidas en el cortafuegos (redes privadas y públicas).\n4. Después pulsa Conectar.", $"1. Vérifiez que la FlexRadio est allumée et sur le même réseau que le PC.\n2. Dans ⚙ › Radio laissez l'adresse vide pour la trouver automatiquement, ou tapez l'IP affichée dans SmartSDR.\n3. Sous Windows ajoutez {HfSunSdr.Brand.Name} aux applications autorisées par le pare-feu (réseaux privés et publics).\n4. Puis appuyez sur Connecter.", $"1. Проверьте, что FlexRadio включён и в той же сети, что и ПК.\n2. В ⚙ › Трансивер оставьте адрес пустым для автопоиска или введите IP, показанный в SmartSDR.\n3. В Windows добавьте {HfSunSdr.Brand.Name} в разрешённые приложения брандмауэра (частные и общественные сети).\n4. Затем нажмите Подключить.", $"1. Prüfen, dass das FlexRadio eingeschaltet und im selben Netzwerk wie der PC ist.\n2. In ⚙ › Funkgerät die Adresse leer lassen, damit es automatisch gefunden wird, oder die in SmartSDR angezeigte IP eintippen.\n3. Unter Windows {HfSunSdr.Brand.Name} zu den in der Firewall zugelassenen Apps hinzufügen (private und öffentliche Netzwerke).\n4. Dann Verbinden drücken.");
            if (_s.IsThetis)
                return Lang.T($"1. Apri Thetis (2.10.3.13 o più recente) e accendi la radio con Power.\n2. In Thetis › Setup cerca la sezione TCI Server (Serial/Network/Midi CAT › Network): accendi il server e spunta «emulate ExpertSDR3».\n3. La porta lì (di solito 50001) deve essere la stessa di ⚙ › Collegamento in {HfSunSdr.Brand.Name} (ora {_s.TciPort}); l'indirizzo è 127.0.0.1 se Thetis è su questo PC.\n4. Metti la radio in CWU o CWL, poi premi Collega.",
                              $"1. Open Thetis (2.10.3.13 or newer) and switch the radio on with Power.\n2. In Thetis › Setup find the TCI Server section (Serial/Network/Midi CAT › Network): turn the server on and tick \"emulate ExpertSDR3\".\n3. The port there (usually 50001) must be the same as in ⚙ › Connection in {HfSunSdr.Brand.Name} (now {_s.TciPort}); the address is 127.0.0.1 if Thetis is on this PC.\n4. Put the radio in CWU or CWL, then press Connect.",
                              $"1. Abre Thetis (2.10.3.13 o más reciente) y enciende la radio con Power.\n2. En Thetis › Setup busca la sección TCI Server (Serial/Network/Midi CAT › Network): activa el servidor y marca «emulate ExpertSDR3».\n3. El puerto allí (normalmente 50001) debe ser el mismo que en ⚙ › Conexión de {HfSunSdr.Brand.Name} (ahora {_s.TciPort}); la dirección es 127.0.0.1 si Thetis está en este PC.\n4. Pon la radio en CWU o CWL y pulsa Conectar.",
                              $"1. Ouvrez Thetis (2.10.3.13 ou plus récent) et allumez la radio avec Power.\n2. Dans Thetis › Setup cherchez la section TCI Server (Serial/Network/Midi CAT › Network) : activez le serveur et cochez « emulate ExpertSDR3 ».\n3. Le port (en général 50001) doit être le même que dans ⚙ › Connexion de {HfSunSdr.Brand.Name} (actuellement {_s.TciPort}) ; l'adresse est 127.0.0.1 si Thetis est sur ce PC.\n4. Mettez la radio en CWU ou CWL, puis appuyez sur Connecter.",
                              $"1. Откройте Thetis (2.10.3.13 или новее) и включите трансивер кнопкой Power.\n2. В Thetis › Setup найдите раздел TCI Server (Serial/Network/Midi CAT › Network): включите сервер и отметьте «emulate ExpertSDR3».\n3. Порт там (обычно 50001) должен совпадать с ⚙ › Подключение в {HfSunSdr.Brand.Name} (сейчас {_s.TciPort}); адрес 127.0.0.1, если Thetis на этом ПК.\n4. Включите CWU или CWL и нажмите «Подключить».",
                              $"1. Öffne Thetis (2.10.3.13 oder neuer) und schalte das Funkgerät mit Power ein.\n2. Suche in Thetis › Setup den Bereich TCI Server (Serial/Network/Midi CAT › Network): Server einschalten und „emulate ExpertSDR3“ anhaken.\n3. Der Port dort (meist 50001) muss derselbe sein wie in ⚙ › Verbindung in {HfSunSdr.Brand.Name} (jetzt {_s.TciPort}); die Adresse ist 127.0.0.1, wenn Thetis auf diesem PC läuft.\n4. Stelle CWU oder CWL ein und drücke Verbinden.");
            if (_s.IsOtherTci)
                return Lang.T($"1. Apri il programma della radio e accendi il suo server TCI.\n2. La porta del server (spesso 50001) deve essere la stessa di ⚙ › Collegamento in {HfSunSdr.Brand.Name} (ora {_s.TciPort}).\n3. Poi premi Collega. Il registro dice se arrivano audio e IQ.",
                              $"1. Open the radio program and turn on its TCI server.\n2. The server port (often 50001) must be the same as in ⚙ › Connection in {HfSunSdr.Brand.Name} (now {_s.TciPort}).\n3. Then press Connect. The log tells you whether audio and IQ arrive.",
                              $"1. Abre el programa de la radio y activa su servidor TCI.\n2. El puerto del servidor (a menudo 50001) debe ser el mismo que en ⚙ › Conexión de {HfSunSdr.Brand.Name} (ahora {_s.TciPort}).\n3. Luego pulsa Conectar. El registro indica si llegan audio e IQ.",
                              $"1. Ouvrez le programme de la radio et activez son serveur TCI.\n2. Le port du serveur (souvent 50001) doit être le même que dans ⚙ › Connexion de {HfSunSdr.Brand.Name} (actuellement {_s.TciPort}).\n3. Puis appuyez sur Connecter. Le journal indique si l'audio et l'IQ arrivent.",
                              $"1. Откройте программу трансивера и включите её сервер TCI.\n2. Порт сервера (часто 50001) должен совпадать с ⚙ › Подключение в {HfSunSdr.Brand.Name} (сейчас {_s.TciPort}).\n3. Затем нажмите «Подключить». Журнал покажет, приходят ли звук и IQ.",
                              $"1. Öffne das Programm des Funkgeräts und schalte seinen TCI-Server ein.\n2. Der Server-Port (oft 50001) muss derselbe sein wie in ⚙ › Verbindung in {HfSunSdr.Brand.Name} (jetzt {_s.TciPort}).\n3. Dann Verbinden drücken. Das Protokoll zeigt, ob Audio und IQ ankommen.");
            return connected
                ? HfSunSdr.Brand.N(Lang.T("Il TCI risponde ma la radio non è partita.\n1. In ExpertSDR3 premi il tasto Start (in alto a sinistra) per accendere la radio.\n2. Aspetta che compaia la cascata: CWKey si aggancia da solo.", "TCI answers but the radio has not started.\n1. In ExpertSDR3 press the Start button (top left) to switch the radio on.\n2. Wait for the waterfall to appear: CWKey connects by itself.", "TCI responde pero la radio no ha arrancado.\n1. En ExpertSDR3 pulsa el botón Start (arriba a la izquierda) para encender la radio.\n2. Espera a que aparezca la cascada: CWKey se conecta por sí solo.", "TCI répond mais la radio n'a pas démarré.\n1. Dans ExpertSDR3 appuyez sur le bouton Start (en haut à gauche) pour allumer la radio.\n2. Attendez que la cascade apparaisse : CWKey se connecte tout seul.", "TCI отвечает, но трансивер не запущен.\n1. В ExpertSDR3 нажмите кнопку Start (вверху слева), чтобы включить трансивер.\n2. Дождитесь появления водопада: CWKey подключится сам.", "TCI antwortet, aber das Funkgerät ist nicht gestartet.\n1. In ExpertSDR3 die Taste Start (oben links) drücken, um das Funkgerät einzuschalten.\n2. Warten, bis der Wasserfall erscheint: CWKey verbindet sich selbst."))
                : Lang.T($"1. Apri ExpertSDR3.\n2. In ExpertSDR3 vai in Opzioni › TCI e metti la spunta su «Enable».\n3. La porta lì deve essere la stessa di ⚙ › Radio in {HfSunSdr.Brand.Name} (adesso {_s.TciPort}); l'indirizzo è 127.0.0.1 se ExpertSDR3 è su questo PC.\n4. Poi premi Collega.", $"1. Open ExpertSDR3.\n2. In ExpertSDR3 go to Options › TCI and tick \"Enable\".\n3. The port there must be the same as in ⚙ › Radio in {HfSunSdr.Brand.Name} (now {_s.TciPort}); the address is 127.0.0.1 if ExpertSDR3 is on this PC.\n4. Then press Connect.", $"1. Abre ExpertSDR3.\n2. En ExpertSDR3 ve a Opciones › TCI y marca «Enable».\n3. El puerto allí debe ser el mismo que en ⚙ › Radio de {HfSunSdr.Brand.Name} (ahora {_s.TciPort}); la dirección es 127.0.0.1 si ExpertSDR3 está en este PC.\n4. Después pulsa Conectar.", $"1. Ouvrez ExpertSDR3.\n2. Dans ExpertSDR3 allez dans Options › TCI et cochez «Enable».\n3. Le port doit être le même que dans ⚙ › Radio de {HfSunSdr.Brand.Name} (actuellement {_s.TciPort}) ; l'adresse est 127.0.0.1 si ExpertSDR3 est sur ce PC.\n4. Puis appuyez sur Connecter.", $"1. Откройте ExpertSDR3.\n2. В ExpertSDR3 откройте Options › TCI и отметьте «Enable».\n3. Порт там должен совпадать с портом в ⚙ › Трансивер в {HfSunSdr.Brand.Name} (сейчас {_s.TciPort}); адрес 127.0.0.1, если ExpertSDR3 на этом ПК.\n4. Затем нажмите Подключить.", $"1. ExpertSDR3 öffnen.\n2. In ExpertSDR3 unter Options › TCI «Enable» anhaken.\n3. Der Port dort muss derselbe sein wie in ⚙ › Funkgerät in {HfSunSdr.Brand.Name} (jetzt {_s.TciPort}); die Adresse ist 127.0.0.1, wenn ExpertSDR3 auf diesem PC läuft.\n4. Dann Verbinden drücken.");
        }

        /// <summary>Banda su cui si sta ascoltando (dal VFO A).</summary>
        private string CurrentBand() => HfSunSdr.Logging.Adif.Band(_engine.Tci?.FreqA ?? 0);

        /// <summary>Colore di un nominativo secondo il log: nuovo, collegato su un'altra banda, doppio; null con i colori spenti.</summary>
        private IBrush? WorkedBrush(string call) => WorkedBrush(call, null);

        private IBrush? WorkedBrush(string call, string? band)
        {
            if (!_s.WorkedColorsOn || string.IsNullOrEmpty(call)) return null;
            // Contest acceso: i colori dicono i moltiplicatori (verde paese nuovo, giallo solo zona nuova, bianco niente, grigio doppio)
            if (_s.ContestMode && _score != null)
                return _score.Status(call, band ?? CurrentBand()) switch
                {
                    HfSunSdr.Logging.MultStatus.Dupe => _dupeBrush,
                    HfSunSdr.Logging.MultStatus.NewCountry => _newBrush,
                    HfSunSdr.Logging.MultStatus.NewZone => _bandBrush,
                    _ => Brushes.White,
                };
            return _worked.Status(call, band ?? CurrentBand()) switch
            {
                HfSunSdr.Logging.WorkedStatus.Dupe => _dupeBrush,
                HfSunSdr.Logging.WorkedStatus.OtherBand => _bandBrush,
                _ => _newBrush,
            };
        }

        /// <summary>Accanto alla casella del nominativo: doppio / altra banda e i nominativi noti che contengono quello scritto.</summary>
        private void UpdateCallHint()
        {
            string c = (_call.Text ?? "").Trim().ToUpperInvariant();
            if (c.Length == 0) { _callHint.Text = ""; _call.ClearValue(TextBox.ForegroundProperty); return; }
            var st = _worked.Status(c, CurrentBand());
            string label = st switch
            {
                HfSunSdr.Logging.WorkedStatus.Dupe => Lang.T("DOPPIO", "DUPE", "DUPLICADO", "DOUBLON", "ПОВТОР", "DUPE"),
                HfSunSdr.Logging.WorkedStatus.OtherBand => Lang.T("altra banda", "other band", "otra banda", "autre bande", "другой диапазон", "anderes Band"),
                _ => "",
            };
            if (_s.WorkedColorsOn && st != HfSunSdr.Logging.WorkedStatus.New) _call.Foreground = st == HfSunSdr.Logging.WorkedStatus.Dupe ? _dupeBrush : _bandBrush;
            else _call.ClearValue(TextBox.ForegroundProperty);
            var db = _engine.Calls;
            var part = db != null && (_s.ContestMode || c.Length >= 3) ? db.Partial(c, 3) : new List<string>();
            part.Remove(c);
            _callHint.Text = string.Join("  ", new[] { label }.Concat(part).Where(x => x.Length > 0));
            _callHint.Foreground = st == HfSunSdr.Logging.WorkedStatus.Dupe ? Brushes.OrangeRed : Brushes.Gray;
        }

        /// <summary>Tasto Pile Up: acceso (da solo o a mano) e colore arancione quando l'ha riconosciuto lo skimmer.</summary>
        /// <summary>Hunt DX: grigio senza nominativo, giallo con il nominativo, lampeggia da quando lo skimmer lo decodifica.</summary>
        private void UpdateHuntLook()
        {
            if (_dx.Length == 0) { _hunt.ClearValue(Button.BackgroundProperty); _hunt.ClearValue(Button.ForegroundProperty); _hunt.Content = "DX Alert"; return; }
            _hunt.Content = "DX Alert " + _dx;
            _hunt.Foreground = Brushes.Black;
            _hunt.Background = DxHeard && _huntBlink ? HuntYellowDim : HuntYellow;
        }

        private void UpdatePileLook()
        {
            _pileBtn.IsChecked = PileActive;
            // il tasto resta «Pile Up»: acceso o spento lo dice solo il colore, come gli altri tasti
            _pileBtn.Content = "Pile Up";
        }

        /// <summary>Tasto Contest: colore e casella del nominativo.</summary>
        private void UpdateContestLook()
        {
            bool on = _s.ContestMode;
            _contest.IsChecked = on;
            _contest.Foreground = on ? Brushes.Gold : Brushes.LightGray;
            _contest.Content = "Contest";
            _call.Watermark = Lang.T("Nominativo", "Callsign", "Indicativo", "Indicatif", "Позывной", "Rufzeichen");
            UpdateCallHint();
        }

        /// <summary>
        /// Invio nella casella del nominativo in modo contest (come l'ESM di N1MM): vuota → CQ (F1); con un nominativo →
        /// scambio (Maiusc + F2); di nuovo → TU (Maiusc + F3), il QSO si registra e il progressivo sale.
        /// </summary>
        private async void ContestEnter()
        {
            string c = (_call.Text ?? "").Trim();
            if (c.Length == 0) { _contestStep = 0; SendMacro(0); return; }
            // macro del contest: F2 scambio, F3 TU
            if (_contestStep == 0) { SendMacro(1); _contestStep = 1; return; }
            SendMacro(2);
            await LogQsoAsync(true);
            UpdateContestLook();
        }

        /// <summary>Riga dei 599 sotto la striscia: ultimi due, spaziatura, direzione e schema riconosciuto.</summary>
        private void Update599Info()
        {
            // l'analisi dei 599 si vede con il tasto Pile Up acceso (da solo o a mano)
            var pi = PileAuto ? _pileInfo : null;
            bool show = PileActive && AppSettings.InSunKey(_s.Where599);
            _info599.IsVisible = show;
            _strip.NextHz = 0;
            if (!show) { UpdateCards(); return; }
            var inl = new Avalonia.Controls.Documents.InlineCollection();
            void Add(string t, IBrush b, bool bold = false) => inl.Add(new Avalonia.Controls.Documents.Run(t) { Foreground = b, FontWeight = bold ? FontWeight.Bold : FontWeight.Normal });
            // una riga sola, poche cose: chi, dove, da che parte ascolta, chi è passato, ultimo 599, prossimo
            char dec = Lang.T(",", ".", ".", ",", ",", ",")[0];
            if (pi != null)
            {
                Add("PILE UP  ", Brushes.Orange, true);
                Add($"{(pi.DxCall.Length > 0 ? pi.DxCall + " " : "DX ")}{Qrg(pi.DxHz)}  ", Brushes.Gold, true);
                Add(pi.Up ? Lang.T("↑ SU", "↑ UP", "↑ ARRIBA", "↑ MONTE", "↑ ВВЕРХ", "↑ AUFWÄRTS") : Lang.T("↓ GIÙ", "↓ DOWN", "↓ ABAJO", "↓ DESCEND", "↓ ВНИЗ", "↓ ABWÄRTS"), Brushes.LightGreen, true);
                if (_reports.Count > 0) Add("   ·   ", Brushes.Gray);
            }
            else
            {
                Add("PILE UP  ", Brushes.Orange, true);
                if (DxHeard) Add($"{_dx} {Qrg(_dxHz)}   ·   ", Brushes.Gold, true);
                else if (_dx.Length > 0) Add(_dx + Lang.T(" non ancora sentito   ·   ", " not heard yet   ·   ", " aún no oído   ·   ", " pas encore entendu   ·   ", " ещё не слышно   ·   ", " noch nicht gehört   ·   "), Brushes.Gold, true);
            }
            if (_reports.Count == 0)
                Add(Lang.T("in ascolto: ancora nessun 599 decodificato", "listening: no 599 decoded yet", "escuchando: aún ningún 599 decodificado", "écoute : aucun 599 décodé pour l'instant", "слушаю: ещё ни одного 599", "höre: noch kein 599 dekodiert"), Brushes.LightGray);
            if (_reports.Count > 0)
            {
                if (_reports.Count > 1)
                {
                    Add(Lang.T("penultimo ", "previous ", "penúltimo ", "avant-dernier ", "предпоследний ", "vorletztes "), Brushes.Gray);
                    Add(Qrg(_reports[1].hz), BandStrip.PrevBrush, true);
                    Add("   ·   ", Brushes.Gray);
                }
                Add(Lang.T("ultimo ", "last ", "último ", "dernier ", "последний ", "letztes "), Brushes.Gray);
                Add(Qrg(_reports[0].hz), BandStrip.LastBrush, true);
                if (_reports.Count > 1)
                {
                    long d = _reports[0].hz - _reports[1].hz;
                    string delta = (Math.Abs(d) / 1000.0).ToString("0.00", CultureInfo.InvariantCulture).Replace('.', dec);
                    if (Math.Abs(d) < HfSunSdr.Spots.Pileup599.SameHz) Add(Lang.T("   ·   = fermo", "   ·   = same", "   ·   = igual", "   ·   = identique", "   ·   = на месте", "   ·   = gleich"), Brushes.LightGray, true);
                    else
                    {
                        Add("   ·   " + (d > 0 ? Lang.T("↑ SU", "↑ UP", "↑ ARRIBA", "↑ MONTE", "↑ ВВЕРХ", "↑ AUFWÄRTS") : Lang.T("↓ GIÙ", "↓ DOWN", "↓ ABAJO", "↓ DESCEND", "↓ ВНИЗ", "↓ ABWÄRTS")), d > 0 ? Brushes.LightGreen : Brushes.Orange, true);
                        Add($" {(d > 0 ? "+" : "−")}{delta} kHz", Brushes.White, true);
                    }
                }
                var (pat, _, next) = _pile.Analyze();
                if (pat == HfSunSdr.Spots.PileupPattern.Fixed) Add(Lang.T("   ·   sempre lì", "   ·   same spot", "   ·   mismo punto", "   ·   même point", "   ·   то же место", "   ·   gleiche Stelle"), Brushes.LightGray);
                else if (next > 0)
                {
                    Add(Lang.T("   ·   prossimo ≈ ", "   ·   next ≈ ", "   ·   próximo ≈ ", "   ·   suivant ≈ ", "   ·   следующий ≈ ", "   ·   nächste ≈ "), BandStrip.NextBrush);
                    Add(Qrg(next), BandStrip.NextBrush, true);
                    _strip.NextHz = next;
                }
            }
            _info599.Inlines = inl;
            UpdateCards();
        }

        private async System.Threading.Tasks.Task ShowFirstRunAsync()
        {
            var oldRadio = (_s.Radio, _s.TciHost, _s.TciPort, _s.FlexHost, _s.IcomPort);
            var fw = new FirstRunWindow(_s) { Topmost = Topmost };
            fw.Opened += (_, _) => fw.Activate();   // in primo piano e attiva, anche con 📌 acceso
            await fw.ShowDialog(this);
            _s.Save();
            RefreshMacros();
            _macroPanel.Reload();
            if (oldRadio != (_s.Radio, _s.TciHost, _s.TciPort, _s.FlexHost, _s.IcomPort)) { _engine.Connect(); UpdateLink(); }
            _engine.StartCat();
        }

        private static bool _icomDriverShown;

        /// <summary>IC-7610/IC-7760 senza driver IQ di Icom su Windows: la finestra con cosa fare, una volta per avvio del programma.</summary>
        private void ShowIcomDriver(string model)
        {
            if (_icomDriverShown) return;
            _icomDriverShown = true;
            var w = new IcomDriverWindow(model) { Topmost = Topmost };
            w.Opened += (_, _) => w.Activate();
            w.Show(this);
        }

        private async System.Threading.Tasks.Task ShowSupportAsync()
        {
            var w = new SupportWindow { Topmost = Topmost };
            w.Opened += (_, _) => w.Activate();
            await w.ShowDialog(this);
            if (w.DontShowAgain) { _s.SupportHidden = true; _s.Save(); }
        }

        /// <summary>La stazione chiama CQ (o TEST, nei contest) negli ultimi caratteri decodificati.</summary>
        private static bool IsCq(string text)
        {
            string t = text.Length > 40 ? text[^40..] : text;
            return t.Contains("CQ", StringComparison.Ordinal) || t.Contains("TEST", StringComparison.Ordinal);
        }

        private static string Qrg(long hz) => hz <= 0 ? "—" : (hz / 1000.0).ToString("0.00", CultureInfo.InvariantCulture);
    }
}
