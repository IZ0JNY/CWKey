// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;

namespace HfSunSdr.Icom
{
    /// <summary>
    /// Spettro dello scope dell'IC-7300 via CI-V (comando 27 00, «waveform data»): la radio lo manda a pezzi.
    /// Pezzo 1: modo (00 centro, 01 fisso, 02/03 scroll), frequenza 1 e 2 in BCD (centro e semi-larghezza,
    /// oppure bordo basso e bordo alto), fuori scala; i pezzi dopo: ampiezze 0…160, in tutto 475 punti.
    /// Con un solo pezzo (in rete) intestazione e ampiezze stanno nella stessa trama.
    /// </summary>
    public sealed class ScopeAssembler
    {
        public const int MaxAmp = 160;
        private readonly List<byte> _amps = new(512);
        private long _lo, _hi;
        private int _expect = 1;

        /// <summary>Spettro completo: ampiezze (0…160), frequenza del primo e dell'ultimo punto in Hz.</summary>
        public event Action<byte[], long, long>? Row;

        /// <summary>Modo dello scope letto dalla radio: true = centrato sul VFO.</summary>
        public bool CenterMode { get; private set; }
        /// <summary>Semi-larghezza dello scope in modo centro (Hz).</summary>
        public long HalfSpan { get; private set; }

        /// <summary>Dati della trama 27 00 dopo il sottocomando: [ricevitore] numero-pezzo pezzi-totali [dati].</summary>
        public void Feed(ReadOnlySpan<byte> d)
        {
            // IC-7300: 00 (ricevitore principale) poi numero e totale in BCD
            if (d.Length < 3) return;
            int seq = Bcd(d[1]), max = Bcd(d[2]);
            var p = d.Slice(3);
            if (seq < 1 || max < 1 || seq > max) return;
            if (seq == 1)
            {
                _amps.Clear();
                _expect = 2;
                if (p.Length < 11) { _expect = 0; return; }
                int mode = p[0];
                long f1 = CiV.BcdFreq(p.Slice(1, 5)), f2 = CiV.BcdFreq(p.Slice(6, 5));
                if (f1 < 0 || f2 < 0) { _expect = 0; return; }
                CenterMode = mode is 0 or 2;
                if (CenterMode) { HalfSpan = f2; _lo = f1 - f2; _hi = f1 + f2; }
                else { _lo = f1; _hi = f2; }
                if (max == 1)
                {
                    // tutto in una trama: dopo l'intestazione (12 byte con il «fuori scala») le ampiezze
                    if (p.Length > 12) { foreach (var b in p.Slice(12)) _amps.Add(b); Emit(); }
                    _expect = 0;
                }
                return;
            }
            if (seq != _expect) { _expect = 0; return; }   // pezzo perso: si aspetta il prossimo spettro
            foreach (var b in p) _amps.Add(b);
            _expect++;
            if (seq == max) { Emit(); _expect = 0; }
        }

        private void Emit()
        {
            if (_amps.Count < 16 || _hi <= _lo) return;
            try { Row?.Invoke(_amps.ToArray(), _lo, _hi); } catch { }
        }

        private static int Bcd(byte b) => (b >> 4) * 10 + (b & 0x0F);

        /// <summary>Larghezze dello scope in modo centro (±Hz) dell'IC-7300.</summary>
        public static readonly int[] HalfSpans = { 2500, 5000, 10000, 25000, 50000, 100000, 250000, 500000 };
    }
}
