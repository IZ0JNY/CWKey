// Schermate per il manuale (italiano e inglese): UiShot manual <cartella> <it|en>
using System;
using System.IO;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using HfSunSdr;
using HfSunSdr.App;
using HfSunSdr.Settings;
using HfSunSdr.Tci;

public static class Manual
{
    private const BindingFlags Bf = BindingFlags.NonPublic | BindingFlags.Instance;

    private static void Run(double seconds)
    {
        using var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(seconds));
        var t = new DispatcherTimer(TimeSpan.FromMilliseconds(30), DispatcherPriority.Render, (_, _) => AvaloniaHeadlessPlatform.ForceRenderTimerTick());
        t.Start();
        Dispatcher.UIThread.MainLoop(cts.Token);
        t.Stop();
        Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
    }

    private static void Save(Window w, string dir, string name)
    {
        Run(0.4);
        w.CaptureRenderedFrame()?.Save(Path.Combine(dir, name + ".png"));
        Console.WriteLine("  " + name);
    }

    private static T F<T>(object o, string field) => (T)o.GetType().GetField(field, Bf)!.GetValue(o)!;

    private static string WriteScp()
    {
        string p = Path.Combine(Path.GetTempPath(), "sunkey-manual-MASTER.SCP");
        File.WriteAllLines(p, new[] { "IK0ABC", "OH2BH", "DL1XYZ", "EA4ZZ", "F5XX", "I0JX" });
        return p;
    }

    public static void Make(string dir, string lang)
    {
        Directory.CreateDirectory(dir);
        Lang.Code = lang;
        int port = 40778;
        using var sim = new TciSimulator(port) { Text = "CQ CQ DE IK0ABC IK0ABC K", Wpm = 24, PitchHz = 640, SnrDb = 16 };
        sim.Start();
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        var cl = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 7398);
        cl.Start();
        _ = System.Threading.Tasks.Task.Run(async () =>
        {
            using var c = await cl.AcceptTcpClientAsync();
            var st = c.GetStream();
            await st.WriteAsync(System.Text.Encoding.ASCII.GetBytes("login: "));
            await st.ReadAsync(new byte[64]);
            foreach (var (f, call) in new[] { ("7024.7", "OH2BH"), ("7025.3", "K1ABC"), ("7025.5", "EA8XX"), ("7024.5", "DL1AA"), ("7035.0", "VK2ZZ"), ("7018.8", "DL1XYZ"), ("7027.3", "I0JX") })
                await st.WriteAsync(System.Text.Encoding.ASCII.GetBytes($"DX de IK0XYZ:   {f}  {call}   CQ   0930Z\r\n"));
            await System.Threading.Tasks.Task.Delay(120000);
        });
        var s = new AppSettings
        {
            TciPort = port, MyCall = "IZ0JNY", FirstRunDone = true, Name = "IVAN", IqRate = 48000, ClusterHost = "127.0.0.1", ClusterPort = 7398,
            ScpPath = WriteScp(), WinW = 900, WinH = 600, WaterfallHeight = 150, XitOn = true, XitHz = 20, CheckUpdates = false, UiScale = 1,
        };
        s.LocalizeMacroNames();
        var w = new MainWindow(s);
        w.Show();
        Run(14);
        Console.WriteLine($"  sim: A={sim.Frequency} B={sim.FrequencyB} split={sim.Split}");
        Save(w, dir, "decode");

        // doppio clic su un nominativo valido e su una parola qualunque
        var rx = F<SelectableTextBlock>(w, "_rx");
        string txt = rx.Inlines!.Text ?? "";
        foreach (var (word, name) in new[] { ("IK0ABC", "dclick-ok"), ("CQ", "dclick-no") })
        {
            int at = txt.LastIndexOf(word, StringComparison.Ordinal);
            if (at < 0) continue;
            rx.SelectionStart = at + 1; rx.SelectionEnd = at + 2;
            typeof(MainWindow).GetMethod("PickCall", Bf)!.Invoke(w, null);
            Save(w, dir, name);
        }
        // clic semplice su un nominativo arancione (del database): va nella casella
        F<TextBox>(w, "_call").Text = "";
        int o = txt.IndexOf("IK0ABC", StringComparison.Ordinal);
        if (o >= 0)
        {
            rx.SelectionStart = rx.SelectionEnd = o + 2;
            typeof(MainWindow).GetMethod("PickScpCall", Bf)!.Invoke(w, null);
            Console.WriteLine("  scp click -> " + F<TextBox>(w, "_call").Text);
            Save(w, dir, "scp-click");
        }

        // skimmer
        typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 1 });
        Run(24);
        Save(w, dir, "skimmer");
        var rows = (System.Collections.Generic.IEnumerable<SkimmerRow>)typeof(MainWindow).GetField("_rows", Bf)!.GetValue(w)!;
        SkimmerRow? pick = null;
        foreach (var r in rows) if (pick == null || (pick.Call == "" && r.Call != "")) pick = r;
        if (pick != null)
        {
            typeof(MainWindow).GetMethod("OpenFromSkimmer", Bf)!.Invoke(w, new object[] { pick });
            int before = System.Linq.Enumerable.Count(sim.Received);
            Run(6);
            Save(w, dir, "from-skimmer");
            Run(10);
            Console.WriteLine($"  skimmer in decodifica: on={F<Engine>(w, "_engine").SkimmerOn}, comandi spot dopo il passaggio: {System.Linq.Enumerable.Count(System.Linq.Enumerable.Skip(sim.Received, before), r => r.StartsWith("spot:", StringComparison.Ordinal))}");
        }

        // macro: primo banco e, con Maiusc, secondo banco
        typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 2 });
        Save(w, dir, "macro");
        typeof(MainWindow).GetMethod("SetShiftBank", Bf)!.Invoke(w, new object[] { true });
        Save(w, dir, "macro-shift");
        typeof(MainWindow).GetMethod("SetShiftBank", Bf)!.Invoke(w, new object[] { false });
        typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 0 });

        // aspetto del testo (⚙ › Aspetto del testo): caratteri grandi e colore ambra
        if (typeof(MainWindow).GetMethod("ApplyLook", Bf) is { } look)
        {
            s.DecodeFontSize = 26; s.MacroFontSize = 15; s.TextColor = 0xFFFFB000;
            look.Invoke(w, null);
            Save(w, dir, "look-big");
            s.DecodeFontSize = 15; s.MacroFontSize = 11; s.TextColor = 0xFFFFFFFF;
            look.Invoke(w, null);
        }

        // (le schermate delle impostazioni si fanno con «preview»)
        var cr = new CreditsWindow();
        cr.Show();
        Save(cr, dir, "credits");
        cr.Close();

        var q = new HfSunSdr.Logging.Qso
        {
            Call = "IK0ABC", FrequencyHz = 7_025_000, RstSent = "599", RstRcvd = "579", Name = "MARIO", StationCall = "IZ0JNY",
            StartUtc = DateTime.UtcNow.AddMinutes(-3), EndUtc = DateTime.UtcNow,
        };
        var qw = new QsoWindow(q);
        qw.Show();
        Save(qw, dir, "logqso");
        qw.Close();
        // prova di «>» e «<» nelle macro: la velocità cambia a pezzi e torna a quella di base
        typeof(MainWindow).GetMethod("SendText", Bf)!.Invoke(w, new object[] { "5NN >TU<" });
        Run(4);
        foreach (var r in sim.Received) if (r.StartsWith("cw_macros", StringComparison.Ordinal) || r.StartsWith("spot", StringComparison.Ordinal)) Console.WriteLine("  sim: " + r);
        Console.WriteLine("ok " + lang);
        Environment.Exit(0);
    }

    /// <summary>Anteprima delle novità 0.6.6: colori dei lavorati, CQ e paese nello skimmer, schema dei 599, contest, testo grande, prima apertura.</summary>
    /// <summary>Ritaglio «riquadro Contest» del manuale CWK PRO in ogni lingua (edizione EESDR): UiShot procontest cartella lingua</summary>
    // CWK PRO 1.4: skimmer pieno (pro-skimmer), AUTO a metà QSO (pro-auto), barra ICOM (pro-icom)
    public static void ProSkimmer(string dir, string lang)
    {
        Directory.CreateDirectory(dir);
        Lang.Code = lang;
        int port = 40782;
        using var sim = new TciSimulator(port) { Text = "CQ TEST DE OH2BH OH2BH", Wpm = 26, PitchHz = 640, SnrDb = 16 };
        sim.IqStations.Clear();
        var st = new[] { "HA8AAM", "KD3BEL", "PA1G", "PY4VA", "RA4UDC", "EA1R", "TM5CD", "N5ITG", "YV5KAJ", "M0GBP", "R3PW", "PY2PI", "MB4J", "E74Y", "KW4NJA", "F5PSI", "ZV2TO", "DJ6QL", "SQ5LTL", "JA5WIM" };
        for (int i = 0; i < st.Length; i++)
            sim.IqStations.Add((-19000 + i * 2000, 19 + (i * 7) % 17, $"TEST CQ TEST {st[i]} {st[i]} TEST CQ"));
        sim.Start();
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        string scp = Path.Combine(Path.GetTempPath(), "cwk-proskim-MASTER.SCP");
        File.WriteAllLines(scp, st);
        string adi = Path.Combine(Path.GetTempPath(), "cwk-proskim.adi");
        File.WriteAllText(adi, HfSunSdr.Logging.Adif.Header);
        var s = new AppSettings
        {
            TciPort = port, MyCall = "IZ0JNY", FirstRunDone = true, Name = "IVAN", IqRate = 48000, ClusterOn = false,
            ScpPath = scp, WinW = 1020, WinH = 740, WaterfallHeight = 150, CheckUpdates = false, UiScale = 1, LogFile = adi,
        };
        s.LocalizeMacroNames();
        var w = new MainWindow(s);
        w.Show();
        Run(4);
        typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 1 });
        Run(45);
        Save(w, dir, "pro-skimmer");
        Console.WriteLine("ok proskimmer");
        Environment.Exit(0);
    }

    public static void ProAuto(string dir, string lang)
    {
        Directory.CreateDirectory(dir);
        Lang.Code = lang;
        int port = 40783;
        using var sim = new TciSimulator(port) { Text = "", Wpm = 22, PitchHz = 640, SnrDb = 18, Partner = "OH2BH" };
        sim.IqStations.Clear();
        sim.Start();
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        string adi = Path.Combine(Path.GetTempPath(), "cwk-proauto.adi");
        File.WriteAllText(adi, HfSunSdr.Logging.Adif.Header);
        var s = new AppSettings
        {
            TciPort = port, MyCall = "IZ0JNY", FirstRunDone = true, Name = "IVAN", IqRate = 48000, ClusterOn = false,
            ScpPath = WriteScp(), WinW = 1020, WinH = 740, WaterfallHeight = 150, CheckUpdates = false, UiScale = 1, LogFile = adi,
        };
        s.LocalizeMacroNames();
        var w = new MainWindow(s);
        w.Show();
        Run(4);
        var auto = F<Avalonia.Controls.Primitives.ToggleButton>(w, "_autoBtn");
        typeof(Avalonia.Controls.Button).GetMethod("OnClick", Bf)!.Invoke(auto, null);
        Run(1);
        typeof(MainWindow).GetMethod("SendMacro", Bf)!.Invoke(w, new object[] { 0 });
        var q = F<HfSunSdr.Morse.AutoQso>(w, "_auto");
        for (int k = 0; k < 240 && !(q.Step == 4 && q.Sent.ContainsKey(3)); k++) Run(0.5);
        Run(2.5);
        Save(w, dir, "pro-auto");
        Console.WriteLine($"ok proauto step {q.Step}");
        Environment.Exit(0);
    }

    public static void ProIcom(string dir, string lang)
    {
        Directory.CreateDirectory(dir);
        Lang.Code = lang;
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        var s = new AppSettings { Radio = "icom", FirstRunDone = true, MyCall = "IZ0JNY", WinW = 1020, WinH = 740, CheckUpdates = false, UiScale = 1, ClusterOn = false };
        s.LocalizeMacroNames();
        var w = new MainWindow(s);
        w.Show();
        Run(4);
        typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 1 });
        Run(4);
        Save(w, dir, "pro-icom-full");
        Console.WriteLine("ok proicom");
        Environment.Exit(0);
    }

    public static void ProContest(string dir, string lang)
    {
        Directory.CreateDirectory(dir);
        Lang.Code = lang;
        int port = 40781;
        using var sim = new TciSimulator(port) { Text = "CQ TEST DE OH2BH OH2BH", Wpm = 26, PitchHz = 640, SnrDb = 16 };
        sim.IqStations.Clear();
        var st = new[] { "JA1XYZ", "K3ZO", "OK1XX", "SP9ZZ", "G4ABC", "VP8DX", "UA3ABC", "HB9XYZ", "IK0ABC", "EA4ZZ", "YO7AB", "S57AA", "F5XX", "LZ1QQ" };
        for (int i = 0; i < st.Length; i++)
            sim.IqStations.Add((-21000 + i * 2400, 20 + (i * 7) % 18, i % 3 == 2 ? $"{st[i]} 5NN 14 TU {st[i]} 5NN 14 TU" : $"CQ TEST {st[i]} {st[i]} TEST"));
        sim.Start();
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        string adi = Path.Combine(Path.GetTempPath(), "cwk-procontest.adi");
        var sb = new System.Text.StringBuilder(HfSunSdr.Logging.Adif.Header);
        string[] calls = { "DL1AAA","F6BBB","G3CCC","EA3DDD","I2EEE","OH1FFF","SM5GGG","LA1HHH","OZ1III","PA3JJJ","ON4KKK","HB9LLL","OE1MMM","OK2NNN","SP3OOO","HA5PPP","YU1QQQ","9A2RRR","S51SSS","LZ2TTT","YO3UUU","SV1VVV","CT1WWW","EI2XXX","GM4YYY","UA1ZZZ","UR5AAB","ES1BBC","YL2CCD","LY1DDE","K1EEF","W3FFG","VE3GGH","JA3HHI","VK2IIJ","ZS6JJK","PY2KKL","LU1LLM","4X1MMN","UA9NNO" };
        for (int i = 0; i < calls.Length; i++)
        {
            var t = DateTime.UtcNow.AddMinutes(-(calls.Length - i) * (i < 28 ? 6 : 4));
            sb.Append(HfSunSdr.Logging.Adif.Record(new HfSunSdr.Logging.Qso { Call = calls[i], FrequencyHz = (i % 2 == 0 ? 7_010_000 : 14_020_000) + i * 100, StartUtc = t, EndUtc = t })).Append('\n');
        }
        File.WriteAllText(adi, sb.ToString());
        var s = new AppSettings
        {
            TciPort = port, MyCall = "IZ0JNY", FirstRunDone = true, Name = "IVAN", IqRate = 48000, ClusterOn = false,
            ScpPath = WriteScp(), WinW = 1020, WinH = 740, WaterfallHeight = 150, CheckUpdates = false, UiScale = 1,
            LogFile = adi, ContestMode = true, ContestStartUtc = DateTime.UtcNow.AddHours(-5),
        };
        s.LocalizeMacroNames();
        var w = new MainWindow(s);
        w.Show();
        Run(4);
        typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 1 });
        Run(40);
        Save(w, dir, "pro-contest");
        Console.WriteLine("ok procontest");
        Environment.Exit(0);
    }
    public static void Preview(string dir, string lang = "it")
    {
        Directory.CreateDirectory(dir);
        Lang.Code = lang;
        int port = 40779;
        using var sim = new TciSimulator(port) { Text = "CQ TEST DE OH2BH OH2BH", Wpm = 26, PitchHz = 640, SnrDb = 16 };
        // un DX che lavora in split: dice UP e fa QSO brevi (lo skimmer accende da solo Pile Up)
        sim.IqStations.Add((-3400, 30, "9A44A UP 5NN TU 9A44A UP IK0ABC 5NN TU 9A44A UP"));
        sim.Start();
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        // log finto: DL1XYZ già fatto su 40 m (doppio), I0JX e OH2BH su 20 m (altra banda)
        string adi = Path.Combine(Path.GetTempPath(), "cwkey-preview.adi");
        File.WriteAllText(adi, HfSunSdr.Logging.Adif.Header
            + HfSunSdr.Logging.Adif.Record(new HfSunSdr.Logging.Qso { Call = "DL1XYZ", FrequencyHz = 7_018_000 }) + "\n"
            + HfSunSdr.Logging.Adif.Record(new HfSunSdr.Logging.Qso { Call = "I0JX", FrequencyHz = 14_025_000 }) + "\n"
            + HfSunSdr.Logging.Adif.Record(new HfSunSdr.Logging.Qso { Call = "OH2BH", FrequencyHz = 14_030_000 }) + "\n");
        var s = new AppSettings
        {
            TciPort = port, MyCall = "IZ0JNY", FirstRunDone = true, Name = "IVAN", IqRate = 48000, ClusterOn = false,
            ScpPath = WriteScp(), WinW = 900, WinH = 600, WaterfallHeight = 150, CheckUpdates = false, UiScale = 1,
            LogFile = adi, ContestMode = true, Nr = 7, Call = "CT9/DK6SP",
        };
        s.LocalizeMacroNames();
        var w = new MainWindow(s);
        w.Show();
        Run(14);
        Save(w, dir, "anteprima-decodifica");
        // XIT: clic vero sulla targhetta (OnClick), spento -> acceso -> spento
        {
            var xit = F<Avalonia.Controls.Primitives.ToggleButton>(w, "_xit");
            var onClick = typeof(Avalonia.Controls.Button).GetMethod("OnClick", Bf)!;
            Save(w, dir, "anteprima-xit-spento");
            onClick.Invoke(xit, null); Run(1.5);
            Save(w, dir, "anteprima-xit-acceso");
            onClick.Invoke(xit, null); Run(1.5);
            Save(w, dir, "anteprima-xit-spento2");
        }
        // decodifica senza contest (macro normali)
        {
            var sset = F<AppSettings>(w, "_s");
            sset.ContestMode = false;
            F<Avalonia.Controls.Primitives.ToggleButton>(w, "_contest").IsChecked = false;
            typeof(MainWindow).GetMethod("UpdateContestLook", Bf)!.Invoke(w, null);
            typeof(MainWindow).GetMethod("RefreshMacros", Bf)!.Invoke(w, null);
            F<TextBox>(w, "_call").Text = "OH2BH";
            Run(1);
            Save(w, dir, "anteprima-decode-normale");
            sset.ContestMode = true;
            F<Avalonia.Controls.Primitives.ToggleButton>(w, "_contest").IsChecked = true;
            typeof(MainWindow).GetMethod("UpdateContestLook", Bf)!.Invoke(w, null);
            typeof(MainWindow).GetMethod("RefreshMacros", Bf)!.Invoke(w, null);
            F<TextBox>(w, "_call").Text = "CT9/DK6SP";
            Run(0.5);
        }
        // skimmer con i colori, il paese e i CQ; poi una serie di 599 che sale di circa 1,1 kHz
        typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 1 });
        Run(24);
        typeof(MainWindow).GetField("_dx", Bf)!.SetValue(w, "9A44A");
        Run(2);
        typeof(MainWindow).GetField("_pileManual", Bf)!.SetValue(w, (bool?)true);
        typeof(MainWindow).GetMethod("UpdatePileLook", Bf)!.Invoke(w, null);
        var on599 = typeof(MainWindow).GetMethod("On599", Bf)!;
        F<HfSunSdr.Spots.Pileup599>(w, "_pile").Clear();
        foreach (long hz in new long[] { 7_026_300, 7_027_400, 7_028_500 })
            on599.Invoke(w, new object[] { hz, "" });
        Run(1);
        Save(w, dir, "anteprima-skimmer-599");
        // secondo fotogramma del lampeggio: solo il tasto e il nominativo cambiano, il resto è identico
        var hbf = typeof(MainWindow).GetField("_huntBlink", Bf)!;
        bool hb = !(bool)hbf.GetValue(w)!;
        hbf.SetValue(w, hb);
        typeof(MainWindow).GetMethod("UpdateHuntLook", Bf)!.Invoke(w, null);
        var dxb = (Avalonia.Media.IBrush)typeof(MainWindow).GetField("DxBlink", Bf | System.Reflection.BindingFlags.Static)!.GetValue(null)!;
        foreach (var row in (System.Collections.IEnumerable)typeof(MainWindow).GetField("_rows", Bf)!.GetValue(w)!)
            if (row is SkimmerRow sr && sr.IsDx) sr.CallBrush = hb ? dxb : Avalonia.Media.Brushes.White;
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        w.CaptureRenderedFrame()?.Save(Path.Combine(dir, "anteprima-skimmer-599-b.png"));
        hbf.SetValue(w, !hb);
        typeof(MainWindow).GetMethod("UpdateHuntLook", Bf)!.Invoke(w, null);
        foreach (var row in (System.Collections.IEnumerable)typeof(MainWindow).GetField("_rows", Bf)!.GetValue(w)!)
            if (row is SkimmerRow sr && sr.IsDx) sr.CallBrush = !hb ? dxb : Avalonia.Media.Brushes.White;
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        w.CaptureRenderedFrame()?.Save(Path.Combine(dir, "anteprima-skimmer-599-a.png"));
        var hw = new HuntWindow("9A44A");
        hw.Show(); Run(0.4); Save(hw, dir, "anteprima-hunt-dx"); hw.Close();
        F<HfSunSdr.Spots.Pileup599>(w, "_pile").Clear();
        foreach (long hz in new long[] { 7_026_300, 7_028_600, 7_026_400, 7_028_500 })
            on599.Invoke(w, new object[] { hz, "" });
        Run(1);
        Save(w, dir, "anteprima-599-avanti-indietro");
        // contest: nominativo scritto a metà, suggerimenti e doppio
        typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 0 });
        F<TextBox>(w, "_call").Text = "DL1X";
        Run(0.5);
        Save(w, dir, "anteprima-contest-parziale");
        F<TextBox>(w, "_call").Text = "DL1XYZ";
        Run(0.5);
        Save(w, dir, "anteprima-contest-doppio");
        F<TextBox>(w, "_call").Text = "";
        // testo grande
        s.BigText = true;
        typeof(MainWindow).GetMethod("ApplyLook", Bf)!.Invoke(w, null);
        Run(3);
        Save(w, dir, "anteprima-testo-grande");
        // macro: solo il testo vero, con «NOMINATIVO» e «NUMERO»
        s.BigText = false;
        typeof(MainWindow).GetMethod("ApplyLook", Bf)!.Invoke(w, null);
        typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 2 });
        Run(0.5);
        Save(w, dir, "anteprima-macro");
        typeof(MainWindow).GetMethod("SetShiftBank", Bf)!.Invoke(w, new object[] { true });
        Save(w, dir, "anteprima-macro-shift");
        typeof(MainWindow).GetMethod("SetShiftBank", Bf)!.Invoke(w, new object[] { false });
        // impostazioni a schede
        var set = new SettingsWindow(s);
        set.Show();
        Run(0.5);
        set.Height = 760; Run(0.3);   // senza schermo vero la finestra non si misura da sola
        var tc = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<TabControl>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(set)));
        string[] names = { "stazione", "connessione", "visualizzazione", "decodifica", "skimmer", "contest", "log" };
        for (int i = 0; i < names.Length; i++) { tc.SelectedIndex = i; Run(0.4); Save(set, dir, "anteprima-impostazioni-" + names[i]); }
        // connessione con la radio MB1 scelta
        tc.SelectedIndex = 1; Run(0.2);
        var radioBox = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<ComboBox>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(set)));
        radioBox.SelectedIndex = 1; Run(0.4);
        Save(set, dir, "anteprima-impostazioni-mb1");
        radioBox.SelectedIndex = 2; Run(0.4);
        Save(set, dir, "anteprima-impostazioni-flex");
        set.Close();
        var sup = new SupportWindow();
        sup.Show();
        Run(0.5);
        Save(sup, dir, "anteprima-contributo");
        var cr2 = new CreditsWindow();
        cr2.Show();
        Run(0.5);
        Save(cr2, dir, "anteprima-credits");
        cr2.Close();
        // prima apertura
        var fr = new FirstRunWindow(new AppSettings { MyCall = "IZ0JNY" });
        fr.Show();
        Run(0.5);
        Save(fr, dir, "anteprima-prima-apertura");
        Console.WriteLine("ok anteprima");
        Environment.Exit(0);
    }
    /// <summary>Anteprima della finestra Credits in italiano e in inglese.</summary>
    /// <summary>Prova del trascinamento della striscia: CWKey chiede a ExpertSDR3 (simulato) di spostare il centro.</summary>
    public static void DragDds(string dir)
    {
        Directory.CreateDirectory(dir);
        int port = 40781;
        using var sim = new TciSimulator(port) { Text = "CQ CQ DE IK0ABC IK0ABC K", Wpm = 24, PitchHz = 640, SnrDb = 16, Frequency = 14_030_000 };
        sim.Start();
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        foreach (bool on in new[] { false, true })
        {
            var s = new AppSettings { TciPort = port, MyCall = "IZ0JNY", FirstRunDone = true, IqRate = 48000, ClusterOn = false, WinW = 900, WinH = 400, WaterfallHeight = 120, CheckUpdates = false, UiScale = 1, MoveDdsCenter = on };
            var w = new MainWindow(s);
            w.Show();
            typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 1 });
            Run(8);
            var strip = F<BandStrip>(w, "_strip");
            var p0 = strip.TranslatePoint(new Point(strip.Bounds.Width / 2, 30), w)!.Value;
            long vfo0 = sim.Frequency, dds0 = sim.DdsHz;
            Save(w, dir, $"drag-{(on ? "on" : "off")}-prima");
            w.MouseDown(p0, Avalonia.Input.MouseButton.Left);
            for (int i = 1; i <= 10; i++) { w.MouseMove(p0 + new Point(30 * i, 0)); Run(0.05); }
            Save(w, dir, $"drag-{(on ? "on" : "off")}-durante");
            w.MouseUp(p0 + new Point(300, 0), Avalonia.Input.MouseButton.Left);
            Run(3);
            Save(w, dir, $"drag-{(on ? "on" : "off")}-dopo");
            Console.WriteLine($"casella {(on ? "ON" : "OFF")}: VFO {vfo0} -> {sim.Frequency}, DDS chiesto {dds0} -> {sim.DdsHz}");
            // clic senza trascinare: ascolto
            w.MouseDown(p0 + new Point(-100, 0), Avalonia.Input.MouseButton.Left); w.MouseUp(p0 + new Point(-100, 0), Avalonia.Input.MouseButton.Left); Run(1.5);
            Console.WriteLine($"casella {(on ? "ON" : "OFF")}: dopo un clic semplice VFO {sim.Frequency}, DDS {sim.DdsHz}");
            w.Close(); Run(1);
        }
        Environment.Exit(0);
    }

    /// <summary>Anteprima del LED «Collegato» e del modello della radio sotto Collega/Scollega.</summary>
    public static void Led(string dir)
    {
        Directory.CreateDirectory(dir);
        int port = 40782;
        using var sim = new TciSimulator(port) { Text = "CQ CQ DE IK0ABC IK0ABC K", Wpm = 24, PitchHz = 640, SnrDb = 16, Frequency = 14_030_000 };
        sim.Start();
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        var s = new AppSettings { TciPort = port, MyCall = "IZ0JNY", FirstRunDone = true, IqRate = 48000, ClusterOn = false, WinW = 900, WinH = 300, WaterfallHeight = 120, CheckUpdates = false, UiScale = 1 };
        var w = new MainWindow(s);
        w.Show();
        Run(6);
        Save(w, dir, "led-sunsdr-vero");
        var set = typeof(MainWindow).GetMethod("SetLed", Bf)!;
        foreach (var (on, m, n) in new[] { (true, "SunSDR MB1", "mb1"), (true, "FLEX-8600", "flex"), (true, "IC-7610", "ic7610"), (true, "IC-7760", "ic7760"), (false, "", "scollegato") })
        {
            set.Invoke(w, new object[] { on, m });
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            w.CaptureRenderedFrame()?.Save(Path.Combine(dir, "led-" + n + ".png"));
        }
        Environment.Exit(0);
    }

    /// <summary>Verifica: radio simulata in USB → al collegamento CWKey la mette in CW; poi l'utente torna in USB e CWKey non la tocca.</summary>
    public static void ForceCw(string dir)
    {
        Directory.CreateDirectory(dir);
        int port = 40783;
        var cmds = new System.Collections.Generic.List<string>();
        using var sim = new TciSimulator(port) { Text = "CQ CQ DE IK0ABC IK0ABC K", Wpm = 24, PitchHz = 640, SnrDb = 16, Frequency = 14_025_000, Modulation = "usb" };
        sim.CommandReceived += c => { lock (cmds) cmds.Add(c); };
        sim.Start();
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        var s = new AppSettings { TciPort = port, MyCall = "IZ0JNY", FirstRunDone = true, IqRate = 48000, ClusterOn = false, WinW = 900, WinH = 300, WaterfallHeight = 120, CheckUpdates = false, UiScale = 1 };
        var w = new MainWindow(s);
        w.Show();
        for (int i = 0; i < 30 && sim.Modulation != "cw"; i++) Run(0.1);
        Run(0.5);
        Save(w, dir, "forza-cw-1-messaggio");
        Run(3);
        Console.WriteLine("dopo il collegamento: sim=" + sim.Modulation + " comandi modulation: " + string.Join(" | ", cmds.FindAll(c => c.StartsWith("modulation"))));
        Run(4);
        Save(w, dir, "forza-cw-2-normale");
        Run(4);
        Console.WriteLine("dopo altri 8 s (deve restare un solo comando): sim=" + sim.Modulation + " comandi modulation: " + string.Join(" | ", cmds.FindAll(c => c.StartsWith("modulation"))));
        Environment.Exit(0);
    }

    /// <summary>Anteprime 1.2: riga TX + UP/DOWN e tasto SPLIT (TCI finta), avviso di fine sviluppo in 7 lingue. UiShot v12 cartella</summary>
    public static void Preview12(string dir)
    {
        Directory.CreateDirectory(dir);
        int port = 40784;
        using var sim = new TciSimulator(port) { Text = "CQ CQ DE JA1ABC JA1ABC K", Wpm = 24, PitchHz = 640, SnrDb = 16, Frequency = 14_025_000, FrequencyB = 14_025_000, Modulation = "cw" };
        sim.Start();
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        foreach (var lang in new[] { "it", "en", "es", "fr", "de", "ru", "ro" })
        {
            Lang.Code = lang;
            var en = new EndNoticeWindow();
            en.Show(); Run(0.5);
            Save(en, dir, "fine-sviluppo-" + lang);
            en.Close();
        }
        Lang.Code = "it";
        var s = new AppSettings { TciPort = port, MyCall = "IZ0JNY", FirstRunDone = true, EndNoticeShownFor = typeof(MainWindow).Assembly.GetName().Version?.ToString() ?? "", IqRate = 48000, ClusterOn = false, WinW = 900, WinH = 300, WaterfallHeight = 120, CheckUpdates = false, UiScale = 1 };
        var w = new MainWindow(s);
        w.Show();
        Run(4);
        Save(w, dir, "split-1-spento");
        typeof(MainWindow).GetMethod("ToggleSplit", Bf)!.Invoke(w, null);
        Run(2);
        Console.WriteLine($"dopo SPLIT: sim split={sim.Split} B={sim.FrequencyB}");
        Save(w, dir, "split-2-acceso-up1");
        var eng = (Engine)typeof(MainWindow).GetField("_engine", Bf)!.GetValue(w)!;
        _ = eng.Tci!.SetFreqBAsync(14_027_500);
        Run(2);
        Save(w, dir, "split-3-up2.5");
        _ = eng.Tci!.SetFreqBAsync(14_023_000);
        Run(2);
        Save(w, dir, "split-4-down2");
        typeof(MainWindow).GetMethod("ToggleSplit", Bf)!.Invoke(w, null);
        Run(2);
        Console.WriteLine($"dopo SPLIT spento: sim split={sim.Split}");
        Save(w, dir, "split-5-rispento");
        Environment.Exit(0);
    }

    /// <summary>Anteprima: finestra delle sessioni (CWKey già aperto) e titolo con la sessione. UiShot sessioni cartella</summary>
    public static void PreviewAudio(string dir)
    {
        Directory.CreateDirectory(dir);
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        foreach (var lang in new[] { "it", "en" })
        {
            Lang.Code = lang;
            var set = new SettingsWindow(new AppSettings { MyCall = "YO9VA", FirstRunDone = true, Radio = "ftdx10", CheckUpdates = false, UiScale = 1 });
            set.Show(); Run(0.5); set.Height = 760; Run(0.3);
            var tc = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<TabControl>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(set)));
            tc.SelectedIndex = 1; Run(0.5);
            Save(set, dir, "scheda-audio-ftdx10-" + lang);
            set.Close();
        }
        Environment.Exit(0);
    }

    public static void PreviewDetailed(string dir)
    {
        Directory.CreateDirectory(dir);
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        foreach (var lang in new[] { "it", "en", "ro" })
        {
            Lang.Code = lang;
            var set = new SettingsWindow(new AppSettings { MyCall = "IZ0JNY", FirstRunDone = true, DetailedLog = true, CheckUpdates = false, UiScale = 1 });
            set.Show(); Run(0.5); set.Height = 760; Run(0.3);
            var tc = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<TabControl>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(set)));
            tc.SelectedIndex = 6; Run(0.5);
            Save(set, dir, "registro-dettagliato-" + lang);
            set.Close();
        }
        Lang.Code = "it";
        int port = 40783;
        using var sim = new TciSimulator(port) { Text = "CQ CQ DE IK0ABC IK0ABC K", Wpm = 24, PitchHz = 640, SnrDb = 16, Frequency = 7_025_000 };
        sim.Start();
        AppSettings.Session = "Skimmer2";
        var s = new AppSettings { TciPort = port, MyCall = "IZ0JNY", FirstRunDone = true, IqRate = 48000, ClusterOn = false, SkimmerOn = true, SpotServerOn = true, SpotServerPort = 7389, DetailedLog = true,
            ScpPath = WriteScp(), EndNoticeShownFor = typeof(MainWindow).Assembly.GetName().Version?.ToString() ?? "", WinW = 900, WinH = 500, WaterfallHeight = 120, CheckUpdates = false, UiScale = 1 };
        var w = new MainWindow(s);
        w.Show();
        Run(3);
        var got = new System.Text.StringBuilder();
        var task = System.Threading.Tasks.Task.Run(async () =>
        {
            using var c = new System.Net.Sockets.TcpClient();
            await c.ConnectAsync("127.0.0.1", 7389);
            var st = c.GetStream();
            var buf = new byte[4096];
            await st.ReadAsync(buf);
            await st.WriteAsync(System.Text.Encoding.ASCII.GetBytes("IT9EQO\r\n"));
            var end = DateTime.UtcNow.AddSeconds(25);
            st.ReadTimeout = 1000;
            while (DateTime.UtcNow < end)
            {
                var cts = new System.Threading.CancellationTokenSource(1000);
                try { int n = await st.ReadAsync(buf, cts.Token); if (n <= 0) break; lock (got) got.Append(System.Text.Encoding.ASCII.GetString(buf, 0, n)); } catch { }
            }
        });
        Run(30);
        task.Wait(5000);
        Run(2);
        Console.WriteLine("=== ricevuto dal client telnet ===\n" + got);
        Console.WriteLine("=== registro: " + Engine.LogPath);
        foreach (var l in File.ReadAllLines(Engine.LogPath)) Console.WriteLine(l);
        Environment.Exit(0);
    }

    public static void PreviewSessions(string dir)
    {
        Directory.CreateDirectory(dir);
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        foreach (var lang in new[] { "it", "en" })
        {
            Lang.Code = lang;
            var w = new SessionWindow();
            w.Show(); Run(0.5);
            Save(w, dir, "sessioni-" + lang);
            w.Close();
        }
        Lang.Code = "it";
        {
            var set = new SettingsWindow(new AppSettings { MyCall = "IZ0JNY", FirstRunDone = true, SpotServerPort = 7301, SpotServerLan = true, CheckUpdates = false, UiScale = 1 });
            set.Show(); Run(0.5); set.Height = 980; Run(0.3);
            var tc = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<TabControl>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(set)));
            tc.SelectedIndex = 4; Run(0.5);
            Save(set, dir, "sessione-porta-spot");
            set.Close();
        }
        AppSettings.Session = "Skimmer2";
        var mw = new MainWindow(new AppSettings { MyCall = "IZ0JNY", FirstRunDone = true, EndNoticeShownFor = typeof(MainWindow).Assembly.GetName().Version?.ToString() ?? "", ClusterOn = false, WinW = 900, WinH = 300, WaterfallHeight = 120, CheckUpdates = false, UiScale = 1, TciPort = 40999 });
        mw.Show(); Run(1);
        Console.WriteLine("titolo: " + mw.Title);
        Save(mw, dir, "sessione-titolo");
        Environment.Exit(0);
    }

    public static void PreviewCredits(string dir)
    {
        Directory.CreateDirectory(dir);
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        foreach (var lang in new[] { "it", "en" })
        {
            Lang.English = lang == "en";
            var cr = new CreditsWindow();
            cr.Show();
            Run(0.5);
            Save(cr, dir, "anteprima-credits-sostenitori-" + lang);
            cr.Close();
            var sup = new SupportWindow();
            sup.Show();
            Run(0.5);
            Save(sup, dir, "anteprima-contributo-sostenitori-" + lang);
            sup.Close();
        }
        Environment.Exit(0);
    }
    /// <summary>Anteprima 1.0: prima apertura con i sostenitori e finestra contributo, in tutte le lingue.</summary>
    public static void PreviewWelcome(string dir)
    {
        Directory.CreateDirectory(dir);
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        foreach (var lang in new[] { "it", "en", "es", "fr", "de", "ru" })
        {
            Lang.Code = lang;
            var fr = new FirstRunWindow(new AppSettings { MyCall = "IZ0JNY" });
            fr.Show(); Run(0.5);
            Save(fr, dir, "benvenuto-" + lang);
            fr.Close();
            var sup = new SupportWindow();
            sup.Show(); Run(0.5);
            Save(sup, dir, "contributo-" + lang);
            sup.Close();
        }
        Environment.Exit(0);
    }
    /// <summary>Anteprima della scelta Icom IC-7610: ⚙ › Connessione e prima apertura.</summary>
    public static void PreviewIcom(string dir, string lang = "it")
    {
        Directory.CreateDirectory(dir);
        Lang.Code = lang;
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        var s = new AppSettings { MyCall = "IZ0JNY", FirstRunDone = true, Radio = "icom", CheckUpdates = false, UiScale = 1 };
        var set = new SettingsWindow(s);
        set.Show();
        Run(0.5);
        set.Height = 560; Run(0.3);
        var tc = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<TabControl>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(set)));
        tc.SelectedIndex = 1; Run(0.4);
        Save(set, dir, "anteprima-icom-impostazioni");
        var cbs = System.Linq.Enumerable.ToList(System.Linq.Enumerable.OfType<ComboBox>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(set)));
        cbs[0].IsDropDownOpen = true; Run(0.4);
        Save(set, dir, "anteprima-icom-elenco-radio");
        cbs[0].IsDropDownOpen = false;
        set.Close();
        // scheda Skimmer e spot con Icom e con Flex: senza la riga "Centro di ExpertSDR3"
        foreach (var radio in new[] { "icom", "flex" })
        {
            HfSunSdr.Brand.Flex = radio == "flex"; HfSunSdr.Brand.Icom = radio == "icom";
            var sk = new SettingsWindow(new AppSettings { MyCall = "IZ0JNY", FirstRunDone = true, Radio = radio, CheckUpdates = false, UiScale = 1 });
            sk.Show(); Run(0.5); sk.Height = 760; Run(0.3);
            var tcs = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<TabControl>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(sk)));
            tcs.SelectedIndex = 4; Run(0.4);
            Save(sk, dir, $"anteprima-{radio}-skimmer");
            sk.Close();
        }
        var fr = new FirstRunWindow(new AppSettings { MyCall = "IZ0JNY", Radio = "icom" });
        fr.Show();
        Run(0.5);
        Save(fr, dir, "anteprima-icom-prima-apertura");
        Console.WriteLine("ok anteprima icom");
        Environment.Exit(0);
    }


    /// <summary>Prova dell'IC-7610 con una radio finta (porta COM pty e libftd3xx finta): UiShot icomsim cartella porta</summary>
    public static void SimIcom(string dir, string port)
    {
        Directory.CreateDirectory(dir);
        Lang.English = false;
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        var s = new AppSettings { MyCall = "IZ0JNY", FirstRunDone = true, Radio = "icom", IcomPort = port, IqRate = 192000, CheckUpdates = false, UiScale = 1, WinW = 900, WinH = 600, ClusterOn = false, ContestMode = false };
        s.LocalizeMacroNames();
        var w = new MainWindow(s);
        w.Show();
        Run(3);
        var eng = F<Engine>(w, "_engine");
        void Info(string when)
        {
            var t = eng.Tci;
            Console.WriteLine($"[{when}] radio={t?.GetType().Name} status=«{t?.Status}» ready={t?.Ready} freqA={t?.FreqA} freqB={t?.FreqB} mode={t?.Modulation} pitch={t?.CwPitchHz} wpm={t?.CwMacrosSpeed} split={t?.Split} iq={(t as IcomClient)?.IqActive} skimmerCh={eng.Skimmer?.ChannelCount}");
            while (eng.LogLines.TryDequeue(out var l)) Console.WriteLine("   log: " + l);
        }
        Info("3 s");
        Run(22);
        Info("25 s");
        Save(w, dir, "icom-decodifica");
        typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 1 });
        Run(15);
        Info("40 s");
        if (eng.Skimmer != null) foreach (var ch in eng.Skimmer.Channels) Console.WriteLine($"   skimmer {ch.FrequencyHz} «{ch.Text}»");
        Save(w, dir, "icom-skimmer");
        typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 0 });
        typeof(MainWindow).GetMethod("SendText", Bf)!.Invoke(w, new object[] { "CQ TEST DE IZ0JNY |SK|" });
        Run(1);
        Save(w, dir, "icom-trasmissione");
        Run(7);
        Save(w, dir, "icom-dopo-trasmissione");
        _ = eng.Tci!.SetFreqAAsync(14_030_000);
        Run(1.5);
        Info("freq 14030");
        Console.WriteLine("ok icomsim");
        Environment.Exit(0);
    }

    /// <summary>Prova dell'IC-7300 con una radio finta (porta COM pty) e audio da un file (CWKEY_TEST_AUDIO): UiShot ic7300sim cartella porta</summary>
    public static void SimIc7300(string dir, string port, string radio = "ic7300", string lang = "it")
    {
        Directory.CreateDirectory(dir);
        Lang.Code = lang;
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        // impostazioni e prima apertura con l'IC-7300 scelto (la nota sul limite)
        {
            var s0 = new AppSettings { MyCall = "IZ0JNY", FirstRunDone = true, Radio = radio, CheckUpdates = false, UiScale = 1 };
            var set = new SettingsWindow(s0);
            set.Show();
            Run(0.5);
            set.Height = 600; Run(0.3);
            var tc = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<TabControl>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(set)));
            tc.SelectedIndex = 1; Run(0.4);
            Save(set, dir, radio + "-impostazioni");
            var cbs = System.Linq.Enumerable.ToList(System.Linq.Enumerable.OfType<ComboBox>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(set)));
            cbs[0].IsDropDownOpen = true; Run(0.4);
            Save(set, dir, radio + "-elenco-radio");
            cbs[0].IsDropDownOpen = false;
            set.Close();
            var fr = new FirstRunWindow(new AppSettings { MyCall = "IZ0JNY", Radio = radio });
            fr.Show();
            Run(0.5);
            Save(fr, dir, radio + "-prima-apertura");
            fr.Close();
        }
        var s = new AppSettings { MyCall = "IZ0JNY", FirstRunDone = true, Radio = radio, IcomPort = port, IqRate = 96000, CheckUpdates = false, UiScale = 1, WinW = 900, WinH = 600, ClusterOn = false, ContestMode = false };
        s.LocalizeMacroNames();
        // CWK_NET=1: collegamento in rete alla radio finta fakenet.py (127.0.0.1:50001, utente ivan, password segreta)
        if (Environment.GetEnvironmentVariable("CWK_NET") == "1") { s.IcomNet = true; s.IcomHost = "127.0.0.1"; s.IcomUser = "ivan"; s.IcomPass = Environment.GetEnvironmentVariable("CWK_NETPASS") ?? "segreta"; }
        var w = new MainWindow(s);
        w.Show();
        Run(3);
        var eng = F<Engine>(w, "_engine");
        void Info(string when)
        {
            var t = eng.Tci as IcomClient;
            Console.WriteLine($"[{when}] status=«{t?.Status}» device={t?.Device} ready={t?.Ready} freqA={t?.FreqA} mode={t?.Modulation} pitch={t?.CwPitchHz} wpm={t?.CwMacrosSpeed} audio={t?.AudioActive} scope={(t?.Scope is { } sc ? $"{sc.row.Length} punti {sc.lo}-{sc.hi}" : "no")} skimmerCh={eng.Skimmer?.ChannelCount}");
            while (eng.LogLines.TryDequeue(out var l)) Console.WriteLine("   log: " + l);
        }
        Info("3 s");
        Run(25);
        Info("28 s");
        Save(w, dir, radio + "-decodifica");
        if (Environment.GetEnvironmentVariable("CWK_LUM") == "1")
        {
            // prova luminosità della cascata: intensità (Ctrl + rotella) e bianco (☀ / Maiusc + rotella)
            var wf = F<HfSunSdr.App.HWaterfall>(w, "_wf");
            var w1s = F<Avalonia.Controls.Slider>(w, "_white");
            foreach (var (ii, ww, tag) in new[] { (50.0, 0.0, "lum0"), (50.0, 100.0, "lum100"), (50.0, 40.0, "normale") })
            {
                wf.Intensity = ii; w1s.Value = ww; wf.InvalidateVisual(); Run(1.5);
                Save(w, dir, radio + "-lum-" + tag);
            }
            wf.White = 40;
            foreach (var bt in System.Linq.Enumerable.OfType<Avalonia.Controls.Primitives.ToggleButton>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(w)))
                if (bt.Content as string == "Skimmer") bt.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
            Run(1.5);
            var w2 = F<Avalonia.Controls.Slider>(w, "_white2");
            foreach (var (v, tag) in new[] { (0.0, "sk-lum0"), (100.0, "sk-lum100"), (40.0, "sk-lum40") })
            {
                w2.Value = v; Run(1.5);
                Save(w, dir, radio + "-" + tag);
            }
            var w1 = F<Avalonia.Controls.Slider>(w, "_white");
            Console.WriteLine($"cursori legati: _white={w1.Value} _white2={w2.Value} wf={wf.White}");
        }
        typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 1 });
        Run(30);
        Info("58 s");
        if (eng.Skimmer != null) foreach (var ch in eng.Skimmer.Channels) Console.WriteLine($"   skimmer {ch.FrequencyHz} «{ch.Text}»");
        Save(w, dir, radio + "-skimmer");
        // tasto ±50 kHz: lo scope della radio si allarga
        foreach (var (b, h) in F<System.Collections.Generic.List<(Avalonia.Controls.Primitives.ToggleButton b, int half)>>(w, "_spanButtons"))
            if (h == 50000) b.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Run(3);
        Info("span 50");
        Save(w, dir, radio + "-skimmer-50k");
        typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 0 });
        typeof(MainWindow).GetMethod("SendText", Bf)!.Invoke(w, new object[] { "CQ TEST DE IZ0JNY |SK|" });
        Run(1);
        Save(w, dir, radio + "-trasmissione");
        _ = eng.Tci!.SetFreqAAsync(14_030_000);
        Run(1.5);
        Info("freq 14030");
        // tasto RX BAND 40m: la radio deve andare su 7025 kHz
        foreach (var bt in System.Linq.Enumerable.OfType<Avalonia.Controls.Button>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(w)))
            if (bt.Content as string == "40m") bt.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Run(2);
        Info("tasto 40m");
        Save(w, dir, radio + "-banda-40m");
        foreach (var bt in System.Linq.Enumerable.OfType<Avalonia.Controls.Button>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(w)))
            if (bt.Content as string == "2m") bt.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Run(2);
        Info("tasto 2m");
        Save(w, dir, radio + "-banda-2m");
        foreach (var bt in System.Linq.Enumerable.OfType<Avalonia.Controls.Button>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(w)))
            if (bt.Content as string == "70cm") bt.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Run(2);
        Info("tasto 70cm");
        Save(w, dir, radio + "-banda-70cm");
        foreach (var lb in new[] { "23cm", "3cm" })
        {
            foreach (var bt in System.Linq.Enumerable.OfType<Avalonia.Controls.Button>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(w)))
                if (bt.Content as string == lb) bt.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
            Run(2);
            Info("tasto " + lb);
            Save(w, dir, radio + "-banda-" + lb);
        }
        // transverter dei 10 GHz con la radio sui 2 m: frequenza vera = radio + 10224 MHz
        if (radio is "ic9700" or "ic705" or "ic905")
        {
            foreach (var bt in System.Linq.Enumerable.OfType<Avalonia.Controls.Button>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(w)))
                if (bt.Content as string == "2m") bt.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
            Run(1.5);
            var xs = F<AppSettings>(w, "_s");
            xs.XvtrUse = new[] { false, false, true, true, true, false, false, false, false, true }; xs.XvtrBand = 2; xs.XvtrOn = true;
            Run(2);
            Info("XVTR 10 GHz");
            Save(w, dir, radio + "-xvtr-10ghz");
            _ = eng.Tci!.SetFreqAAsync(10_368_100_000);
            Run(2);
            Info("XVTR clic 10368.100");
            // radio sui 23 cm: il transverter con IF 144 non si accende
            xs.XvtrOn = false; Run(1);
            _ = eng.Tci!.SetFreqAAsync(1_296_050_000); Run(1.5);
            xs.XvtrOn = true; Run(2);
            Info("XVTR IF sbagliata (radio 1296)");
            Save(w, dir, radio + "-xvtr-if-sbagliata");
            // tasti banda del transverter: la radio va sull'IF (24G: 24048,050 − 23904 = 144,050; 2,4G: 2320,050 − 2176)
            foreach (var lb in new[] { "24G", "2,4G", "10G" })
            {
                foreach (var bt in System.Linq.Enumerable.ToList(System.Linq.Enumerable.OfType<Avalonia.Controls.Button>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(w))))
                    if (bt.Content as string == lb) bt.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
                Run(2.5);
                Info("XVTR tasto " + lb);
            }
            Save(w, dir, radio + "-xvtr-tasto-10g");
            if (Environment.GetEnvironmentVariable("CWK_ALLXV") == "1")
            {
                // prova di tutti i tasti del transverter: radio prima su un'altra banda, poi clic; deve andare sull'IF
                xs.XvtrUse = new[] { true, true, true, true, true, true, true, true, true, true };
                Run(1);
                foreach (int ifm in new[] { 144, 432 })
                {
                Console.WriteLine($"GIRO IF {ifm}");
                xs.XvtrIf = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Repeat(ifm, 10));
                xs.XvtrLo = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(System.Linq.Enumerable.Range(0, 10), k => AppSettings.XvtrSuggested(k, ifm)));
                foreach (int bi in AppSettings.XvtrOrder)
                {
                    string lb = AppSettings.XvtrBandNames[bi].Replace(" GHz", "G");
                    xs.XvtrOn = false; Run(0.6);
                    _ = eng.Tci!.SetFreqAAsync(ifm == 144 ? 432_100_000 : 144_100_000); Run(1.5);
                    xs.XvtrOn = true; Run(0.6);
                    foreach (var bt in System.Linq.Enumerable.ToList(System.Linq.Enumerable.OfType<Avalonia.Controls.Button>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(w))))
                        if (bt.Content as string == lb) bt.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
                    Run(2.5);
                    var ic = (HfSunSdr.App.IcomClient)eng.Tci!;
                    Console.WriteLine($"TASTO {lb,-5} CWK mostra {ic.FreqA} Hz, radio (IF) {ic.FreqA - ic.XvtrOffset} Hz, offset {ic.XvtrOffset}");
                }
                }
                Save(w, dir, radio + "-xvtr-tutti");
                // memoria per banda: torna all'ultima frequenza usata
                void Click(string lb) { foreach (var bt in System.Linq.Enumerable.ToList(System.Linq.Enumerable.OfType<Avalonia.Controls.Button>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(w)))) if (bt.Content as string == lb) bt.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.Button.ClickEvent)); Run(2.5); }
                var icm = (HfSunSdr.App.IcomClient)eng.Tci!;
                xs.XvtrIf = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Repeat(144, 10));
                xs.XvtrLo = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(System.Linq.Enumerable.Range(0, 10), k => AppSettings.XvtrSuggested(k, 144)));
                xs.BandLast = null;
                Click("10G"); Console.WriteLine($"MEMORIA 10G prima volta: {icm.FreqA}");
                _ = icm.SetFreqAAsync(10_368_123_000); Run(2);
                Click("24G"); Console.WriteLine($"MEMORIA 24G prima volta: {icm.FreqA}");
                Click("10G"); Console.WriteLine($"MEMORIA 10G di nuovo (atteso 10368123000): {icm.FreqA}");
                string b1 = radio == "ic705" ? "40m" : "2m", b2 = radio == "ic705" ? "20m" : "70cm";
                Click(b1); Console.WriteLine($"MEMORIA {b1} prima volta: {icm.FreqA}");
                long tune = icm.FreqA + 12_340;
                _ = icm.SetFreqAAsync(tune); Run(2);
                Click(b2); Console.WriteLine($"MEMORIA {b2} prima volta: {icm.FreqA}");
                Click(b1); Console.WriteLine($"MEMORIA {b1} di nuovo (atteso {tune}): {icm.FreqA}");
            }
            xs.IcomPort = "COM4"; var set = new SettingsWindow(xs); set.Show(); Run(0.5); set.Height = 700; Run(0.3);
            var tc = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<TabControl>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(set)));
            tc.SelectedIndex = 1; Run(0.4);
            Save(set, dir, radio + "-xvtr-impostazioni"); set.Close();
            if (Environment.GetEnvironmentVariable("CWK_NETPREV") == "1")
            {
                var ns = new AppSettings { MyCall = "IZ0JNY", FirstRunDone = true, Radio = radio, CheckUpdates = false, UiScale = 1, IcomNet = true, IcomHost = "192.168.1.50", IcomUser = "iz0jny", IcomPass = "segreta" };
                var nset = new SettingsWindow(ns); nset.Show(); Run(0.5); nset.Height = 700; Run(0.3);
                var ntc = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<TabControl>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(nset)));
                ntc.SelectedIndex = 1; Run(0.4);
                Save(nset, dir, radio + "-rete-impostazioni"); nset.Close();
            }
        }
        Console.WriteLine($"ok {radio}sim");
        Environment.Exit(0);
    }

    /// <summary>Anteprime FTDX10: impostazioni (keyer della radio e DTR/RTS), elenco radio, prima apertura. UiShot ftdx10 cartella [lingua]</summary>
    public static void PreviewFtdx10(string dir, string lang = "it")
    {
        Directory.CreateDirectory(dir);
        Lang.Code = lang;
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        HfSunSdr.Brand.Yaesu = true;
        foreach (var lines in new[] { false, true })
        {
            var s = new AppSettings { MyCall = "IZ0JNY", FirstRunDone = true, Radio = "ftdx10", CheckUpdates = false, UiScale = 1, YaesuKeyPort = lines ? "COM6" : "" };
            var set = new SettingsWindow(s);
            set.Show(); Run(0.5); set.Height = 620; Run(0.3);
            var tc = System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<TabControl>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(set)));
            tc.SelectedIndex = 1; Run(0.4);
            Save(set, dir, lines ? $"ftdx10-impostazioni-dtr-{lang}" : $"ftdx10-impostazioni-{lang}");
            if (!lines)
            {
                var cbs = System.Linq.Enumerable.ToList(System.Linq.Enumerable.OfType<ComboBox>(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(set)));
                cbs[0].IsDropDownOpen = true; Run(0.4);
                Save(set, dir, $"ftdx10-elenco-radio-{lang}");
                cbs[0].IsDropDownOpen = false;
            }
            set.Close();
        }
        var fr = new FirstRunWindow(new AppSettings { MyCall = "IZ0JNY", Radio = "ftdx10" });
        fr.Show(); Run(0.5);
        Save(fr, dir, $"ftdx10-prima-apertura-{lang}");
        Console.WriteLine("ok anteprima ftdx10");
        Environment.Exit(0);
    }

    /// <summary>Prova del FTDX10 con una radio finta su pty e l'audio da un .wav (CWKEY_TEST_AUDIO). UiShot ftdx10sim cartella porta</summary>
    public static void SimFtdx10(string dir, string port)
    {
        Directory.CreateDirectory(dir);
        Lang.Code = "it";
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        var s = new AppSettings { MyCall = "IZ0JNY", FirstRunDone = true, Radio = "ftdx10", YaesuCatPort = port, YaesuBaud = 38400, YaesuKeyerMemory = 1, CheckUpdates = false, UiScale = 1, WinW = 900, WinH = 600, ClusterOn = false, ContestMode = false };
        s.LocalizeMacroNames();
        var w = new MainWindow(s);
        w.Show();
        Run(3);
        var eng = F<Engine>(w, "_engine");
        void Info(string when)
        {
            var t = eng.Tci;
            Console.WriteLine($"[{when}] radio={t?.GetType().Name} device={t?.Device} status=«{t?.Status}» ready={t?.Ready} freqA={t?.FreqA} freqB={t?.FreqB} mode={t?.Modulation} pitch={t?.CwPitchHz} wpm={t?.CwMacrosSpeed} split={t?.Split} trx={t?.Trx}");
            while (eng.LogLines.TryDequeue(out var l)) Console.WriteLine("   log: " + l);
        }
        Info("3 s");
        Run(25);
        Info("28 s");
        Save(w, dir, "ftdx10-decodifica");
        typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 1 });
        Run(2);
        Save(w, dir, "ftdx10-skimmer");
        typeof(MainWindow).GetMethod("ShowTab", Bf)!.Invoke(w, new object[] { 0 });
        typeof(MainWindow).GetMethod("SendText", Bf)!.Invoke(w, new object[] { "CQ TEST DE IZ0JNY K" });
        Run(1.5);
        Info("TX");
        Save(w, dir, "ftdx10-trasmissione");
        Run(9);
        Info("dopo TX");
        _ = eng.Tci!.SetFreqAAsync(14_030_000);
        Run(1.5);
        Info("freq 14030");
        Console.WriteLine("ok ftdx10sim");
        Environment.Exit(0);
    }
}
