// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Linq;

namespace HfSunSdr.Spots
{
    /// <summary>Come si muove il DX in split, dai 599 decodificati.</summary>
    public enum PileupPattern
    {
        /// <summary>Troppo pochi 599 per dire qualcosa.</summary>
        None,
        /// <summary>Ascolta sempre lì (spostamenti sotto i 150 Hz).</summary>
        Fixed,
        /// <summary>Sale a passi regolari.</summary>
        StepUp,
        /// <summary>Scende a passi regolari.</summary>
        StepDown,
        /// <summary>Va su e giù tra due zone.</summary>
        ZigZag,
        /// <summary>Si sposta senza una regola.</summary>
        Random,
    }

    /// <summary>
    /// Storia dei 599 di un pile-up in split: spaziatura e direzione tra gli ultimi due e, con almeno tre 599, lo schema con cui
    /// il DX sposta l'ascolto (fisso, a passi in su o in giù, avanti e indietro) e dove probabilmente ascolterà dopo.
    /// </summary>
    public sealed class Pileup599
    {
        /// <summary>Sotto questa distanza due 599 sono «lo stesso posto».</summary>
        public const long SameHz = 150;
        /// <summary>Quanti 599 si tengono.</summary>
        public const int Keep = 8;
        /// <summary>Dopo questo tempo senza 599 la storia ricomincia (nuovo DX o nuovo pile-up).</summary>
        public static readonly TimeSpan Forget = TimeSpan.FromMinutes(10);

        private readonly List<(long hz, DateTime utc)> _h = new();   // [0] = il più recente

        public IReadOnlyList<(long hz, DateTime utc)> History => _h;

        public void Clear() => _h.Clear();

        /// <summary>Nuovo 599: se è a meno di 80 Hz dall'ultimo lo aggiorna, altrimenti lo aggiunge in cima.</summary>
        public void Add(long hz, DateTime utc)
        {
            if (_h.Count > 0 && utc - _h[0].utc > Forget) _h.Clear();
            if (_h.Count > 0 && Math.Abs(_h[0].hz - hz) < 80) { _h[0] = (hz, utc); return; }
            _h.Insert(0, (hz, utc));
            if (_h.Count > Keep) _h.RemoveAt(Keep);
        }

        /// <summary>Ultimo meno penultimo, in Hz (positivo = è salito); null con meno di due 599.</summary>
        public long? Spacing => _h.Count >= 2 ? _h[0].hz - _h[1].hz : null;

        /// <summary>Lo schema riconosciuto, il passo tipico in Hz e la frequenza prevista per il prossimo ascolto (0 = nessuna).</summary>
        public (PileupPattern pattern, long stepHz, long nextHz) Analyze()
        {
            if (_h.Count < 3) return (PileupPattern.None, 0, 0);
            // passi dal più vecchio al più recente, al massimo gli ultimi 5
            var pts = _h.Take(6).Reverse().Select(x => x.hz).ToList();
            var d = new List<long>();
            for (int i = 1; i < pts.Count; i++) d.Add(pts[i] - pts[i - 1]);
            long last = pts[^1];
            if (d.All(x => Math.Abs(x) < SameHz)) return (PileupPattern.Fixed, 0, last);
            var abs = d.Select(Math.Abs).OrderBy(x => x).ToList();
            long med = abs[abs.Count / 2];
            bool similar = d.All(x => Math.Abs(Math.Abs(x) - med) <= Math.Max(SameHz, med * 0.4));
            if (similar && d.All(x => x > 0)) return (PileupPattern.StepUp, med, last + med);
            if (similar && d.All(x => x < 0)) return (PileupPattern.StepDown, med, last - med);
            bool alternating = true;
            for (int i = 1; i < d.Count; i++) if (Math.Sign(d[i]) == Math.Sign(d[i - 1]) || Math.Abs(d[i]) < SameHz) alternating = false;
            if (alternating && Math.Abs(d[0]) >= SameHz) return (PileupPattern.ZigZag, med, pts[^2]);
            return (PileupPattern.Random, med, 0);
        }
    }
}
