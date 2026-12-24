// CW via aurora: decodificatore per il CW a spettro allargato
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace HfSunSdr.Aurora
{
    public static class Program
    {
        [STAThread]
        public static void Main(string[] args) =>
            AppBuilder.Configure<AuroraApp>().UsePlatformDetect().WithInterFont().LogToTrace().StartWithClassicDesktopLifetime(args);
    }

    public sealed class AuroraApp : Application
    {
        public override void Initialize()
        {
            Name = MainWindow.ProgramName;
            Styles.Add(new FluentTheme());
            RequestedThemeVariant = ThemeVariant.Dark;
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime d)
            {
                Lang.Init(null);
                d.MainWindow = new MainWindow(AuroraSettings.Load());
            }
            base.OnFrameworkInitializationCompleted();
        }
    }
}
