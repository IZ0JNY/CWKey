// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace HfSunSdr.Logging
{
    /// <summary>Stato di un nominativo rispetto al proprio log.</summary>
    public enum WorkedStatus
    {
        /// <summary>Mai collegato.</summary>
        New,
        /// <summary>Già collegato, ma su un'altra banda.</summary>
        OtherBand,
        /// <summary>Già collegato su questa banda (doppio).</summary>
        Dupe,
    }

    /// <summary>
    /// I nominativi già collegati, letti una volta sola dal file ADIF del programma (cwkey.adi) e tenuti in memoria:
    /// ogni ricerca è una sola lettura in un dizionario, niente accessi al disco mentre si decodifica.
    /// Ogni QSO registrato si aggiunge con <see cref="Add"/>. Non legge i log di altri programmi.
    /// </summary>
    public sealed class WorkedLog
    {
        private readonly object _lock = new();
        // nominativo → bande collegate ("" = banda sconosciuta: conta come «già collegato» su un'altra banda)
        private readonly Dictionary<string, HashSet<string>> _calls = new(StringComparer.Ordinal);

        public int Count { get { lock (_lock) return _calls.Count; } }

        /// <summary>Il file letto (vuoto se nessuno).</summary>
        public string Path { get; private set; } = "";

        /// <summary>Svuota e rilegge il file; un file mancante o illeggibile lascia il log vuoto. Restituisce i QSO letti.</summary>
        public int Load(string path)
        {
            var fresh = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
            int n = 0;
            try
            {
                if (File.Exists(path))
                {
                    string text;
                    using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                    using (var sr = new StreamReader(fs, Encoding.UTF8))
                        text = sr.ReadToEnd();
                    foreach (var (call, band) in Parse(text)) { AddTo(fresh, call, band); n++; }
                }
            }
            catch { }
            lock (_lock)
            {
                _calls.Clear();
                foreach (var kv in fresh) _calls[kv.Key] = kv.Value;
                Path = path;
            }
            return n;
        }

        /// <summary>Aggiunge un QSO appena registrato.</summary>
        public void Add(string call, string band)
        {
            lock (_lock) AddTo(_calls, call, band);
        }

        /// <summary>Stato del nominativo sulla banda indicata (per esempio «20m»; vuota = banda sconosciuta).</summary>
        public WorkedStatus Status(string call, string band)
        {
            string c = Normalize(call);
            if (c.Length == 0) return WorkedStatus.New;
            lock (_lock)
            {
                if (!_calls.TryGetValue(c, out var bands)) return WorkedStatus.New;
                return band.Length > 0 && bands.Contains(band) ? WorkedStatus.Dupe : WorkedStatus.OtherBand;
            }
        }

        private static void AddTo(Dictionary<string, HashSet<string>> d, string call, string band)
        {
            string c = Normalize(call);
            if (c.Length == 0) return;
            if (!d.TryGetValue(c, out var set)) d[c] = set = new HashSet<string>(StringComparer.Ordinal);
            set.Add((band ?? "").Trim().ToLowerInvariant());
        }

        /// <summary>Maiuscolo e senza spazi; il nominativo resta intero (IZ0JNY/P è diverso da IZ0JNY).</summary>
        public static string Normalize(string? call) => (call ?? "").Trim().ToUpperInvariant();

        /// <summary>
        /// Coppie (CALL, BAND) dei record ADIF; se manca BAND la banda si ricava da FREQ. Lettura minima: salta
        /// l'intestazione fino a &lt;EOH&gt; e rispetta le lunghezze dei campi.
        /// </summary>
        public static IEnumerable<(string call, string band)> Parse(string text)
        {
            int i = 0;
            int eoh = text.IndexOf("<EOH>", StringComparison.OrdinalIgnoreCase);
            if (eoh >= 0) i = eoh + 5;
            string call = "", band = "", freq = "";
            while (i < text.Length)
            {
                int lt = text.IndexOf('<', i);
                if (lt < 0) break;
                int gt = text.IndexOf('>', lt + 1);
                if (gt < 0) break;
                string tag = text.Substring(lt + 1, gt - lt - 1);
                i = gt + 1;
                if (tag.Equals("EOR", StringComparison.OrdinalIgnoreCase))
                {
                    if (call.Length > 0)
                    {
                        if (band.Length == 0 && double.TryParse(freq, NumberStyles.Float, CultureInfo.InvariantCulture, out double mhz))
                            band = Adif.Band((long)Math.Round(mhz * 1e6));
                        yield return (call, band);
                    }
                    call = band = freq = "";
                    continue;
                }
                var parts = tag.Split(':');
                if (parts.Length < 2 || !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int len) || len < 0) continue;
                // la lunghezza ADIF è in byte: per i campi che servono (ASCII) byte = caratteri; per gli altri basta saltarli
                len = Math.Min(len, text.Length - i);
                // con le lettere accentate i byte sono più dei caratteri: non si va oltre il campo successivo
                int next = text.IndexOf('<', i, len);
                if (next >= 0) len = next - i;
                string value = text.Substring(i, len);
                i += len;
                switch (parts[0].Trim().ToUpperInvariant())
                {
                    case "CALL": call = value.Trim(); break;
                    case "BAND": band = value.Trim(); break;
                    case "FREQ": freq = value.Trim(); break;
                }
            }
        }
    }
}
