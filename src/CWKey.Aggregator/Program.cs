// CWKey Aggregatore — unisce gli spot di più skimmer (CWKey, SDC, skimmer remoti) per il programma di log
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace CWKey.Aggregator
{
    public static class Program
    {
        [STAThread]
        public static int Main(string[] args)
        {
            if (args.Length >= 2 && args[0] == "--replay") return Replay(args.Skip(1).ToArray());
            if (args.Length >= 1 && args[0] == "--headless") return Headless(args.Length > 1 ? int.Parse(args[1]) : 60);
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
            return 0;
        }

        public static AppBuilder BuildAvaloniaApp() =>
            AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();

        /// <summary>Senza finestra, con le impostazioni salvate, per <paramref name="seconds"/> secondi (per le prove).</summary>
        private static int Headless(int seconds)
        {
            using var s = new Session(Settings.Load());
            s.Start();
            System.Threading.Thread.Sleep(seconds * 1000);
            for (int i = 0; i < s.Clients.Count; i++) Console.WriteLine($"#{i + 1} {s.Names[i]}: {s.Clients[i].Status}");
            Console.WriteLine(s.Summary());
            Console.WriteLine("CSV: " + s.CsvPath);
            return 0;
        }

        /// <summary>Prova senza rete: rilegge file di spot già salvati (uno per sorgente) in ordine di ora «HHmmZ».</summary>
        private static int Replay(string[] files)
        {
            var agg = new Aggregator(files.Length);
            var all = new List<(DateTime t, int src, int seq, string line)>();
            for (int i = 0; i < files.Length; i++)
            {
                DateTime day = new DateTime(2026, 1, 1); int last = -1, seq = 0;
                foreach (var l in File.ReadLines(files[i]))
                {
                    var m = System.Text.RegularExpressions.Regex.Match(l, @"(\d{2})(\d{2})Z\s*$");
                    if (!m.Success || Aggregator.Parse(l) == null) continue;
                    int mins = int.Parse(m.Groups[1].Value) * 60 + int.Parse(m.Groups[2].Value);
                    if (last >= 0 && mins < last - 600) day = day.AddDays(1);
                    last = mins;
                    all.Add((day.AddMinutes(mins), i, seq++, l));
                }
            }
            var marks = new Dictionary<string, int>();
            int printed = 0;
            var bl = Environment.GetEnvironmentVariable("AGG_BLACK");
            if (!string.IsNullOrEmpty(bl)) agg.SetBlacklist(bl.Split(','));
            void Emit(OutSpot o)
            {
                marks[o.Mark] = marks.GetValueOrDefault(o.Mark) + 1;
                if (printed++ < 40) Console.WriteLine(Aggregator.Format("AGG", o));
            }
            // l'ora dei file è al minuto: dentro lo stesso minuto le righe si spargono di qualche secondo
            DateTime prev = DateTime.MinValue; int k = 0;
            foreach (var x in all.OrderBy(a => a.t).ThenBy(a => a.seq))
            {
                k = x.t == prev ? k + 1 : 0; prev = x.t;
                var now = x.t.AddSeconds(Math.Min(59, k * 3));
                foreach (var f in agg.Flush(now)) Emit(f);
                var o = agg.Add(x.src, Aggregator.Parse(x.line)!, now);
                if (o != null) Emit(o);
            }
            foreach (var f in agg.Flush(DateTime.MaxValue.AddDays(-1))) Emit(f);
            Console.WriteLine($"scartati dalla black list: {agg.Blacklisted}");
            Console.WriteLine();
            for (int i = 0; i < files.Length; i++) Console.WriteLine($"#{i + 1} {Path.GetFileName(files[i])}: {agg.SpotsIn[i]} spot, {agg.Only[i]} nominativi solo suoi");
            for (int q = 2; q < agg.Confirmed.Length; q++) Console.WriteLine($"{new string((char)43, q)}: {agg.Confirmed[q]} nominativi");
            Console.WriteLine("righe mandate al log per marchio: " + string.Join(", ", marks.OrderBy(k => k.Key).Select(k => $"{k.Key}={k.Value}")));
            return 0;
        }
    }

    public sealed class App : Application
    {
        public override void Initialize()
        {
            Styles.Add(new FluentTheme());
            RequestedThemeVariant = ThemeVariant.Light;
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime d) d.MainWindow = new MainWindow();
            base.OnFrameworkInitializationCompleted();
        }
    }
}
