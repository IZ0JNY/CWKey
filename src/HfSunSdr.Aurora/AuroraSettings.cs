// CW via aurora: decodificatore per il CW a spettro allargato
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.IO;
using System.Text.Json;

namespace HfSunSdr.Aurora
{
    /// <summary>Impostazioni di questo programma: cartella propria, quelle di CWK non si toccano.</summary>
    public sealed class AuroraSettings
    {
        public static readonly string[] RadioKeys = { "ic705", "ic905", "ic9700" };
        public static readonly string[] RadioNames = { "IC-705", "IC-905", "IC-9700" };

        public string Radio { get; set; } = "ic9700";
        /// <summary>Collegamento: falso = cavo USB, vero = rete (Wi-Fi o LAN).</summary>
        public bool Net { get; set; }
        public string ComPort { get; set; } = "";
        public string AudioDevice { get; set; } = "";
        public string Host { get; set; } = "";
        public int NetPort { get; set; } = 50001;
        public string User { get; set; } = "";
        public string Password { get; set; } = "";
        /// <summary>Banda B in Hz, 0 = automatica.</summary>
        public int BandHz { get; set; }
        public int TxWpm { get; set; } = 15;
        public double Width { get; set; } = 820;
        public double Height { get; set; } = 430;

        public int RadioIndex => Math.Max(0, Array.IndexOf(RadioKeys, Radio));

        public static string? FileOverride { get; set; }
        private static string FilePath => FileOverride ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData, Environment.SpecialFolderOption.Create), "CW-Aurora", "settings.json");

        public static AuroraSettings Load()
        {
            AuroraSettings s;
            try { s = File.Exists(FilePath) ? JsonSerializer.Deserialize<AuroraSettings>(File.ReadAllText(FilePath)) ?? new() : new(); }
            catch { s = new(); }
            s.TxWpm = Math.Clamp(s.TxWpm, 6, 48);
            s.Width = Math.Clamp(s.Width, 640, 3000);
            s.Height = Math.Clamp(s.Height, 320, 2000);
            if (s.BandHz != 0) s.BandHz = Math.Clamp(s.BandHz, 200, 2000);
            return s;
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch { }
        }
    }
}
