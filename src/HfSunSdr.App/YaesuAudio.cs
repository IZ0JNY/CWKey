// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using HfSunSdr.Rig;

namespace HfSunSdr.App
{
    /// <summary>Audio del FTDX10 dal suo «USB Audio CODEC», con <see cref="SoundIn"/> (Windows winmm, Linux arecord).</summary>
    public sealed class SoundInSource : IAudioSource
    {
        private readonly SoundIn _in;
        public event Action<float[], int, int>? Samples;
        public SoundInSource(Action<string>? log, string device = "")
        {
            _in = new SoundIn { Match = "CODEC", Device = device ?? "" };
            _in.Samples += (x, n) => Samples?.Invoke(x, n, SoundIn.Rate);
            if (log != null) _in.Log += log;
        }
        public string Name => _in.DeviceName.Length > 0 ? _in.DeviceName : "USB Audio CODEC";
        public void Start() => _in.Start();
        public void Stop() => _in.Dispose();
        public void Dispose() => _in.Dispose();
    }
}
