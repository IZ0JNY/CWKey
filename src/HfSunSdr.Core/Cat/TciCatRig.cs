// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using HfSunSdr.Rig;

namespace HfSunSdr.Cat
{
    /// <summary>La radio vista dal CAT è il collegamento attuale (TCI o SmartSDR) (cambia quando ci si ricollega).</summary>
    public sealed class TciCatRig : ICatRig
    {
        private readonly Func<IRadio?> _tci;
        public TciCatRig(Func<IRadio?> tci) { _tci = tci; }

        private IRadio? T => _tci() is { Ready: true } t ? t : null;

        public bool Ready => T != null;
        public long FreqA => T?.FreqA ?? 0;
        public long FreqB => T?.FreqB ?? 0;
        public string Modulation => T?.Modulation ?? "";
        public bool Trx => T?.Trx ?? false;
        public bool Split => T?.Split ?? false;
        public int CwSpeed => T?.CwMacrosSpeed ?? 0;
        public float RxDbm => T?.RxDbm ?? float.NaN;

        public void SetFreqA(long hz) => _ = T?.SetFreqAAsync(hz);
        public void SetFreqB(long hz) => _ = T?.SetFreqBAsync(hz);
        public void SetModulation(string m) => _ = T?.SetModulationAsync(m);
        public void SetTrx(bool tx) => _ = T?.SetTrxAsync(tx);
        public void SetSplit(bool on) => _ = T?.SetSplitAsync(on);
        public void SetCwSpeed(int wpm) => _ = T?.SetCwMacrosSpeedAsync(wpm);
        public void SendCw(string text) => _ = T?.SendCwAsync(text);
    }
}
