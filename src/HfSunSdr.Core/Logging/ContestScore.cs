// CWK — decodificatore e keyer CW
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using HfSunSdr.Morse;

namespace HfSunSdr.Logging
{
    /// <summary>Un nominativo sentito, rispetto al contest in corso (regole CQ WW CW).</summary>
    public enum MultStatus
    {
        /// <summary>Nessun moltiplicatore nuovo (bianco).</summary>
        None,
        /// <summary>Paese nuovo su questa banda (verde), con o senza zona nuova.</summary>
        NewCountry,
        /// <summary>Solo la zona CQ è nuova su questa banda (giallo).</summary>
        NewZone,
        /// <summary>Già collegato su questa banda nel contest (grigio).</summary>
        Dupe,
    }

    /// <summary>
    /// Punteggio del contest con le regole del CQ WW CW: moltiplicatori = paesi DXCC + zone CQ, contati una volta per banda;
    /// punti per QSO = 3 con un altro continente, 1 con lo stesso continente (2 tra stazioni del Nord America), 0 con il proprio paese.
    /// Punteggio = punti × moltiplicatori. I paesi e le zone vengono da cty.dat.
    /// </summary>
    public sealed class ContestScore
    {
        private readonly object _lock = new();
        private readonly CtyDat? _cty;
        private readonly CtyEntity? _me;
        private readonly HashSet<string> _worked = new(StringComparer.Ordinal);      // banda|nominativo
        private readonly HashSet<string> _countries = new(StringComparer.Ordinal);   // banda|paese
        private readonly HashSet<string> _zones = new(StringComparer.Ordinal);       // banda|zona
        private readonly List<DateTime> _times = new();
        private int _points;

        public ContestScore(CtyDat? cty, string myCall)
        {
            _cty = cty;
            _me = cty != null && !string.IsNullOrWhiteSpace(myCall) ? cty.Lookup(myCall.Trim().ToUpperInvariant()) : null;
        }

        public int Qsos { get { lock (_lock) return _times.Count; } }
        public int Countries { get { lock (_lock) return _countries.Count; } }
        public int Zones { get { lock (_lock) return _zones.Count; } }
        public int Mults { get { lock (_lock) return _countries.Count + _zones.Count; } }
        public int Points { get { lock (_lock) return _points; } }
        public long Score { get { lock (_lock) return (long)_points * (_countries.Count + _zones.Count); } }

        /// <summary>QSO negli ultimi 60 minuti (rate all'ora).</summary>
        public int Rate(DateTime nowUtc)
        {
            lock (_lock) return _times.Count(t => t > nowUtc.AddHours(-1) && t <= nowUtc.AddMinutes(1));
        }

        private static string Key(string band, string s) => band.Trim().ToLowerInvariant() + "|" + s;

        /// <summary>Aggiunge un QSO. Un doppio sulla stessa banda non conta. Restituisce false per un doppio o un nominativo vuoto.</summary>
        public bool Add(string call, string band, DateTime utc)
        {
            string c = WorkedLog.Normalize(call);
            if (c.Length == 0) return false;
            var ent = _cty?.Lookup(c);
            lock (_lock)
            {
                if (!_worked.Add(Key(band, c))) return false;
                _times.Add(utc);
                if (ent == null) return true;
                _countries.Add(Key(band, ent.Name));
                if (ent.CqZone > 0) _zones.Add(Key(band, ent.CqZone.ToString(CultureInfo.InvariantCulture)));
                _points += QsoPoints(_me, ent);
                return true;
            }
        }

        /// <summary>Punti di un QSO secondo il CQ WW: 0 stesso paese, 1 stesso continente (2 in Nord America), 3 altro continente.</summary>
        public static int QsoPoints(CtyEntity? me, CtyEntity other)
        {
            if (me == null) return 1;
            if (me.Name == other.Name) return 0;
            if (me.Continent != other.Continent) return 3;
            return me.Continent == "NA" ? 2 : 1;
        }

        /// <summary>Cosa porta il nominativo sulla banda indicata: doppio, paese nuovo, solo zona nuova o niente.</summary>
        public MultStatus Status(string call, string band)
        {
            string c = WorkedLog.Normalize(call);
            if (c.Length == 0) return MultStatus.None;
            var ent = _cty?.Lookup(c);
            lock (_lock)
            {
                if (_worked.Contains(Key(band, c))) return MultStatus.Dupe;
                if (ent == null) return MultStatus.None;
                if (!_countries.Contains(Key(band, ent.Name))) return MultStatus.NewCountry;
                if (ent.CqZone > 0 && !_zones.Contains(Key(band, ent.CqZone.ToString(CultureInfo.InvariantCulture)))) return MultStatus.NewZone;
                return MultStatus.None;
            }
        }

        /// <summary>Punteggio dai QSO del file .adi fatti dall'ora indicata in poi (l'inizio del contest).</summary>
        public static ContestScore FromFile(string path, DateTime sinceUtc, CtyDat? cty, string myCall)
        {
            var s = new ContestScore(cty, myCall);
            try
            {
                if (!File.Exists(path)) return s;
                string text;
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (var sr = new StreamReader(fs, Encoding.UTF8))
                    text = sr.ReadToEnd();
                foreach (var (call, band, utc) in Parse(text))
                    if (utc >= sinceUtc) s.Add(call, band, utc);
            }
            catch { }
            return s;
        }

        /// <summary>Terne (CALL, BAND, ora UTC) dei record ADIF; se manca BAND si ricava da FREQ; senza data il QSO non si conta.</summary>
        public static IEnumerable<(string call, string band, DateTime utc)> Parse(string text)
        {
            int i = 0;
            int eoh = text.IndexOf("<EOH>", StringComparison.OrdinalIgnoreCase);
            if (eoh >= 0) i = eoh + 5;
            string call = "", band = "", freq = "", date = "", time = "";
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
                    if (call.Length > 0 && DateTime.TryParseExact(date + (time + "000000")[..6], "yyyyMMddHHmmss", CultureInfo.InvariantCulture,
                            DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var utc))
                    {
                        if (band.Length == 0 && double.TryParse(freq, NumberStyles.Float, CultureInfo.InvariantCulture, out double mhz))
                            band = Adif.Band((long)Math.Round(mhz * 1e6));
                        yield return (call, band.ToLowerInvariant(), utc);
                    }
                    call = band = freq = date = time = "";
                    continue;
                }
                var parts = tag.Split(':');
                if (parts.Length < 2 || !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int len) || len < 0) continue;
                len = Math.Min(len, text.Length - i);
                int next = text.IndexOf('<', i, len);
                if (next >= 0) len = next - i;
                string value = text.Substring(i, len).Trim();
                i += len;
                switch (parts[0].Trim().ToUpperInvariant())
                {
                    case "CALL": call = value; break;
                    case "BAND": band = value; break;
                    case "FREQ": freq = value; break;
                    case "QSO_DATE": date = value; break;
                    case "TIME_ON": time = value; break;
                }
            }
        }
    }
}
