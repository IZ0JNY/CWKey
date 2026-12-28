// CWK for ICOM - Experimental local CW sidetone
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Threading;
using NAudio.Wave;
using NAudio.CoreAudioApi;

namespace HfSunSdr.App
{
    internal sealed class LocalSidetone : IDisposable
    {
        private readonly ToneSource _source = new();
        private readonly WasapiOut _output;

        public LocalSidetone()
        {
            _output = new WasapiOut(
                AudioClientShareMode.Shared, true, 10);

            try
            {
                _output.Init(_source.ToWaveProvider());
                _output.Play();
            }
            catch
            {
                _output.Dispose();
                throw;
            }
        }

        public void SetKey(bool down)
        {
            _source.SetKey(down);
        }

        public void Dispose()
        {
            _source.SetKey(false);
            try { _output.Stop(); }
            finally { _output.Dispose(); }
        }

        private sealed class ToneSource : ISampleProvider
        {
            private int _key;
            private double _phase;
            private double _level;

            public WaveFormat WaveFormat { get; } =
                WaveFormat.CreateIeeeFloatWaveFormat(48000, 1);

            public void SetKey(bool down) =>
                Volatile.Write(ref _key, down ? 1 : 0);

            public int Read(float[] buffer, int offset, int count)
            {
                const double step = 2 * Math.PI * 600 / 48000;
                const double ramp = 1.0 / 96;

                for (int i = 0; i < count; i++)
                {
                    double target =
                        Volatile.Read(ref _key) != 0 ? 1 : 0;

                    _level += Math.Clamp(
                        target - _level, -ramp, ramp);

                    buffer[offset + i] =
                        (float)(Math.Sin(_phase) * _level * 0.2);

                    _phase += step;
                    if (_phase >= 2 * Math.PI)
                        _phase -= 2 * Math.PI;
                }

                return count;
            }
        }
    }
}