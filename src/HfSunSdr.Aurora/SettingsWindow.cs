// CW via aurora: decodificatore per il CW a spettro allargato
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using HfSunSdr.App;

namespace HfSunSdr.Aurora
{
    /// <summary>Solo quello che serve per collegarsi: radio, cavo USB o rete.</summary>
    public sealed class SettingsWindow : Window
    {
        public SettingsWindow(AuroraSettings s)
        {
            Title = Lang.T("Collegamento", "Connection");
            Width = 420; SizeToContent = SizeToContent.Height; CanResize = false; FontSize = 13;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var p = new StackPanel { Margin = new Thickness(16), Spacing = 8 };
            var usb = new StackPanel { Spacing = 8 };
            var net = new StackPanel { Spacing = 8 };
            void Row(Panel to, string label, Control c)
            {
                var g = new Grid { ColumnDefinitions = new ColumnDefinitions("130,*") };
                g.Children.Add(new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center });
                c.HorizontalAlignment = HorizontalAlignment.Stretch;
                Grid.SetColumn(c, 1); g.Children.Add(c);
                to.Children.Add(g);
            }
            string auto = Lang.T("Automatica", "Automatic");
            var radio = new ComboBox { ItemsSource = AuroraSettings.RadioNames, SelectedIndex = s.RadioIndex };
            var link = new ComboBox { ItemsSource = new[] { Lang.T("Cavo USB", "USB cable"), Lang.T("Rete (Wi-Fi / LAN)", "Network (Wi-Fi / LAN)") }, SelectedIndex = s.Net ? 1 : 0 };
            var com = new ComboBox(); com.Items.Add(auto);
            try { foreach (var n in System.IO.Ports.SerialPort.GetPortNames()) com.Items.Add(n); } catch { }
            if (s.ComPort.Length > 0 && !com.Items.Contains(s.ComPort)) com.Items.Add(s.ComPort);
            com.SelectedItem = s.ComPort.Length > 0 ? s.ComPort : auto;
            var audio = new ComboBox(); audio.Items.Add(auto);
            if (OperatingSystem.IsWindows()) foreach (var (_, n) in SoundIn.WindowsDevices()) audio.Items.Add(n);
            if (s.AudioDevice.Length > 0 && !audio.Items.Contains(s.AudioDevice)) audio.Items.Add(s.AudioDevice);
            audio.SelectedItem = s.AudioDevice.Length > 0 ? s.AudioDevice : auto;
            var host = new TextBox { Text = s.Host, Watermark = "192.168.1.50" };
            var port = new TextBox { Text = s.NetPort.ToString() };
            var user = new TextBox { Text = s.User };
            var pass = new TextBox { Text = s.Password, PasswordChar = '•' };
            Row(p, "Radio", radio);
            Row(p, Lang.T("Collegamento", "Link"), link);
            Row(usb, Lang.T("Porta COM", "COM port"), com);
            Row(usb, Lang.T("Scheda audio", "Sound card"), audio);
            Row(net, Lang.T("Indirizzo", "Address"), host);
            Row(net, Lang.T("Porta", "Port"), port);
            Row(net, Lang.T("Utente", "User"), user);
            Row(net, "Password", pass);
            p.Children.Add(usb); p.Children.Add(net);
            void Show() { net.IsVisible = link.SelectedIndex == 1; usb.IsVisible = !net.IsVisible; }
            link.SelectionChanged += (_, _) => Show();
            Show();
            var ok = new Button { Content = "OK", IsDefault = true, Background = new SolidColorBrush(Color.FromRgb(0, 120, 215)) };
            var no = new Button { Content = Lang.T("Annulla", "Cancel"), IsCancel = true };
            ok.Click += (_, _) =>
            {
                s.Radio = AuroraSettings.RadioKeys[Math.Max(0, radio.SelectedIndex)];
                s.Net = link.SelectedIndex == 1;
                s.ComPort = com.SelectedIndex > 0 ? (string)com.SelectedItem! : "";
                s.AudioDevice = audio.SelectedIndex > 0 ? (string)audio.SelectedItem! : "";
                s.Host = (host.Text ?? "").Trim();
                s.NetPort = int.TryParse(port.Text, out int n) && n is > 0 and < 65536 ? n : 50001;
                s.User = (user.Text ?? "").Trim(); s.Password = pass.Text ?? "";
                s.Save();
                Close(true);
            };
            no.Click += (_, _) => Close(false);
            p.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { ok, no } });
            Content = p;
        }
    }
}
