// CWK for RSP1A — RSP1A da solo: bande e solo ricezione
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace HfSunSdr.App
{
    public sealed partial class MainWindow
    {
        private static readonly (string label, long hz)[] RspBandList =
        {
            ("160m", 1_825_000), ("80m", 3_525_000), ("40m", 7_025_000), ("30m", 10_110_000), ("20m", 14_025_000), ("17m", 18_080_000),
            ("15m", 21_025_000), ("12m", 24_900_000), ("10m", 28_025_000), ("6m", 50_095_000),
        };
        private Control? _rspBands, _macroRow;

        /// <summary>Senza radio la banda si sceglie qui; dentro la banda si clicca sullo skimmer o sulla cascata.</summary>
        private Control BuildRspBands()
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Spacing = 3, Margin = new Thickness(6, 0, 6, 3) };
            row.Children.Add(new TextBlock { Text = "RX BAND", FontSize = 11, FontWeight = FontWeight.Bold, Foreground = new SolidColorBrush(Color.FromRgb(145, 190, 220)), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) });
            var normal = new SolidColorBrush(Color.FromRgb(36, 60, 82));
            var active = new SolidColorBrush(Color.FromRgb(56, 103, 138));
            var buttons = new Button[RspBandList.Length];
            for (int i = 0; i < buttons.Length; i++)
            {
                var (label, hz) = RspBandList[i];
                var b = buttons[i] = new Button { Content = label, FontSize = 11, Width = 40, Padding = new Thickness(4, 1), HorizontalContentAlignment = HorizontalAlignment.Center, Foreground = new SolidColorBrush(Color.FromRgb(190, 215, 235)), Background = normal };
                ToolTip.SetTip(b, $"{hz / 1000.0:0.###} kHz");
                b.Click += async (_, _) =>
                {
                    if (!_s.IsRspAlone || _engine.Tci is not { Ready: true } t) return;
                    _afcHold = DateTime.UtcNow.AddSeconds(3);
                    SelfQsy();
                    await t.SetFreqAAsync(hz);
                };
                row.Children.Add(b);
            }
            new DispatcherTimer(TimeSpan.FromMilliseconds(250), DispatcherPriority.Background, (_, _) =>
            {
                if (!_s.IsRspAlone) return;
                string band = _engine.Tci?.Ready == true ? CurrentBand() : "";
                for (int i = 0; i < buttons.Length; i++)
                    buttons[i].Background = string.Equals(band, RspBandList[i].label, StringComparison.OrdinalIgnoreCase) ? active : normal;
                // si riparte dall'ultima frequenza ascoltata
                if (_engine.Tci is { Ready: true, FreqA: > 0 } t && t.FreqA != _s.RspFreqHz) { _s.RspFreqHz = t.FreqA; _dirty = true; }
            }).Start();
            return _rspBands = row;
        }

        /// <summary>RSP1A da solo: ci sono le bande e non ci sono le macro (non può trasmettere).</summary>
        private void UpdateRspLook()
        {
            if (!HfSunSdr.Brand.OnlyRsp) return;
            if (_rspBands != null) _rspBands.IsVisible = _s.IsRspAlone;
            if (_macroRow != null) _macroRow.IsVisible = !_s.IsRspAlone;
        }
    }
}
