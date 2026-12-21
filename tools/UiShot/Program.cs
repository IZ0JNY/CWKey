// Schermate della finestra con la radio simulata (Avalonia headless), per la documentazione e le verifiche.
using System;
using System.Diagnostics;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Threading;
using HfSunSdr.App;
using HfSunSdr.Settings;
using HfSunSdr.Tci;

public static class Shot
{
    public static void Main(string[] args)
    {
        if (args.Length >= 3 && args[0] == "proskimmer") { Manual.ProSkimmer(args[1], args[2]); return; }
        if (args.Length >= 3 && args[0] == "proauto") { Manual.ProAuto(args[1], args[2]); return; }
        if (args.Length >= 3 && args[0] == "proicom") { Manual.ProIcom(args[1], args[2]); return; }
        if (args.Length >= 3 && args[0] == "procontest") { Manual.ProContest(args[1], args[2]); return; }
        if (args.Length >= 3 && args[0] == "manual") { Manual.Make(args[1], args[2]); return; }
        if (args.Length >= 3 && args[0] == "icomsim") { Manual.SimIcom(args[1], args[2]); return; }
        if (args.Length >= 3 && args[0] == "ic7300sim") { Manual.SimIc7300(args[1], args[2]); return; }
        if (args.Length >= 3 && args[0] == "ic705sim") { Manual.SimIc7300(args[1], args[2], "ic705", args.Length > 3 ? args[3] : "it"); return; }
        if (args.Length >= 3 && args[0] == "ic905sim") { Manual.SimIc7300(args[1], args[2], "ic905", args.Length > 3 ? args[3] : "it"); return; }
        if (args.Length >= 3 && args[0] == "ic9700sim") { Manual.SimIc7300(args[1], args[2], "ic9700", args.Length > 3 ? args[3] : "it"); return; }
        if (args.Length >= 2 && args[0] == "icom") { Manual.PreviewIcom(args[1], args.Length >= 3 ? args[2] : "it"); return; }
        if (args.Length >= 2 && args[0] == "forzacw") { Manual.ForceCw(args[1]); return; }
        if (args.Length >= 2 && args[0] == "ftdx10") { Manual.PreviewFtdx10(args[1], args.Length >= 3 ? args[2] : "it"); return; }
        if (args.Length >= 3 && args[0] == "ftdx10sim") { Manual.SimFtdx10(args[1], args[2]); return; }
        if (args.Length >= 1 && args[0] == "audiopick")
        {
            var cases = new[] {
                (new[] { "Microphone (Realtek Audio)", "Line (microHAM CODEC)", "Line (USB AUDIO  CODEC)" }, ""),
                (new[] { "Line (microHAM CODEC)", "Microfono (USB Audio CODEC )" }, ""),
                (new[] { "Line (microHAM CODEC)", "Line (USB AUDIO  CODEC)" }, "Line (microHAM CODEC)"),
                (new[] { "Line (microHAM CODEC)", "Line (USB AUDIO  CODEC)" }, "Line (Missing)"),
                (new[] { "Realtek", "Line (microHAM CODEC)" }, ""),
                (new[] { "Realtek" }, "") };
            foreach (var (names, dev) in cases) { int i = HfSunSdr.App.SoundIn.Pick(names, dev, "CODEC", out bool miss); Console.WriteLine($"[{string.Join(" | ", names)}] scelta «{dev}» -> {(i < 0 ? "nessuna" : names[i])}{(miss ? " (scelta non trovata)" : "")}"); }
            return;
        }
        if (args.Length >= 2 && args[0] == "audio") { Manual.PreviewAudio(args[1]); return; }
        if (args.Length >= 2 && args[0] == "dettagliato") { Manual.PreviewDetailed(args[1]); return; }
        if (args.Length >= 2 && args[0] == "sessioni") { Manual.PreviewSessions(args[1]); return; }
        if (args.Length >= 2 && args[0] == "v12") { Manual.Preview12(args[1]); return; }
        if (args.Length >= 2 && args[0] == "led") { Manual.Led(args[1]); return; }
        if (args.Length >= 2 && args[0] == "dragdds") { Manual.DragDds(args[1]); return; }
        if (args.Length >= 1 && args[0] == "donors") { HfSunSdr.Update.Donors.RefreshAsync().GetAwaiter().GetResult(); Console.WriteLine(string.Join(" | ", HfSunSdr.Update.Donors.List)); return; }
        if (args.Length >= 2 && args[0] == "welcome") { Manual.PreviewWelcome(args[1]); return; }
        if (args.Length >= 2 && args[0] == "credits") { Manual.PreviewCredits(args[1]); return; }
        if (args.Length >= 2 && args[0] == "preview") { Manual.Preview(args[1], args.Length >= 3 ? args[2] : "it"); return; }
        string outDir = args.Length > 0 ? args[0] : ".";
        int port = 40777;
        double snr = args.Length > 1 ? double.Parse(args[1], System.Globalization.CultureInfo.InvariantCulture) : 14;
        using var sim = new TciSimulator(port) { Text = "CQ CQ DE IK0ABC IK0ABC K", Wpm = 24, PitchHz = 640, SnrDb = snr };
        sim.Start();
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        // un piccolo DX cluster finto con qualche spot vicino alla frequenza del simulatore
        var cl = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 7399);
        cl.Start();
        _ = System.Threading.Tasks.Task.Run(async () =>
        {
            using var c = await cl.AcceptTcpClientAsync();
            var st = c.GetStream();
            await st.WriteAsync(System.Text.Encoding.ASCII.GetBytes("login: "));
            await st.ReadAsync(new byte[64]);
            foreach (var (f, call) in new[] { ("7024.7", "OH2BH"), ("7025.3", "K1ABC"), ("7025.5", "EA8XX"), ("7024.6", "DL1AA"), ("7035.0", "VK2ZZ") })
                await st.WriteAsync(System.Text.Encoding.ASCII.GetBytes($"DX de IK0XYZ:   {f}  {call}   CQ   0930Z\r\n"));
            await System.Threading.Tasks.Task.Delay(60000);
        });
        var s = new AppSettings { TciPort = port, MyCall = "IZ0JNY", FirstRunDone = true, IqRate = 48000, ClusterHost = "127.0.0.1", ClusterPort = 7399 };
        // terzo e quarto argomento facoltativi: bianco della cascata (0…100) e zoom dell'interfaccia
        if (args.Length > 2) s.WaterfallWhite = double.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture);
        if (args.Length > 3) s.UiScale = double.Parse(args[3], System.Globalization.CultureInfo.InvariantCulture);
        var w = new MainWindow(s);
        w.Show();
        void Run(double seconds)
        {
            using var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(seconds));
            var t = new DispatcherTimer(TimeSpan.FromMilliseconds(30), DispatcherPriority.Render, (_, _) => AvaloniaHeadlessPlatform.ForceRenderTimerTick());
            t.Start();
            Dispatcher.UIThread.MainLoop(cts.Token);
            t.Stop();
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        }
        Run(12);
        Console.WriteLine("ricevuti dal simulatore: " + string.Join(" | ", sim.Received));
        w.CaptureRenderedFrame()?.Save(System.IO.Path.Combine(outDir, "decodifica.png"));
        // doppio clic su una parola del testo: nominativo valido → casella, altrimenti avviso
        {
            var bfx = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            var rx = (Avalonia.Controls.SelectableTextBlock)typeof(MainWindow).GetField("_rx", bfx)!.GetValue(w)!;
            var callBox = (Avalonia.Controls.TextBox)typeof(MainWindow).GetField("_call", bfx)!.GetValue(w)!;
            var status = (Avalonia.Controls.TextBlock)typeof(MainWindow).GetField("_status", bfx)!.GetValue(w)!;
            string txt = rx.Inlines!.Text ?? "";
            foreach (var word in new[] { "IK0ABC", "CQ" })
            {
                int at = txt.LastIndexOf(word, StringComparison.Ordinal);
                if (at < 0) { Console.WriteLine($"«{word}» non nel testo: {txt}"); continue; }
                rx.SelectionStart = at + 1; rx.SelectionEnd = at + 2;
                typeof(MainWindow).GetMethod("PickCall", bfx)!.Invoke(w, null);
                Run(0.3);
                Console.WriteLine($"doppio clic su «{word}»: casella «{callBox.Text}», stato «{status.Text}»");
                w.CaptureRenderedFrame()?.Save(System.IO.Path.Combine(outDir, $"dclic-{word}.png"));
            }
        }
        // skimmer
        var skimBtn = FindButton(w, "Skimmer");
        skimBtn?.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Run(22);
        w.CaptureRenderedFrame()?.Save(System.IO.Path.Combine(outDir, "skimmer.png"));
        // doppio clic su un segnale dello skimmer (il primo con un nominativo): si passa alla decodifica
        var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        var rows = (System.Collections.Generic.IEnumerable<SkimmerRow>)typeof(MainWindow).GetField("_rows", bf)!.GetValue(w)!;
        SkimmerRow? pick = null;
        foreach (var r in rows) if (pick == null || (pick.Call == "" && r.Call != "")) pick = r;
        if (pick != null)
        {
            Console.WriteLine($"doppio clic su {pick.Freq} {pick.Call}: «{pick.FullText}»");
            typeof(MainWindow).GetMethod("OpenFromSkimmer", bf)!.Invoke(w, new object[] { pick });
            Run(6);
            w.CaptureRenderedFrame()?.Save(System.IO.Path.Combine(outDir, "da-skimmer.png"));
            Console.WriteLine("ricevuti dal simulatore: " + string.Join(" | ", sim.Received));
        }
        typeof(MainWindow).GetMethod("SetShiftBank", bf)!.Invoke(w, new object[] { true });
        FindButton(w, "Macro")?.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Run(1);
        w.CaptureRenderedFrame()?.Save(System.IO.Path.Combine(outDir, "macro.png"));
        Console.WriteLine("ok");
        Environment.Exit(0);
    }

    private static Avalonia.Controls.Primitives.ToggleButton? FindButton(Avalonia.Visual root, string text)
    {
        foreach (var v in Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(root))
            if (v is Avalonia.Controls.Primitives.ToggleButton b && b.Content as string == text) return b;
        return null;
    }
}
