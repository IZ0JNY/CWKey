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
        private readonly ToneSource _source;
        private readonly WasapiOut _output;
        private readonly MMDevice _device;

        public LocalSidetone(string deviceId, int frequency, int volume)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
                throw new ArgumentException("Select an audio output device.");

            _source = new ToneSource(frequency, volume);

            using var enumerator = new MMDeviceEnumerator();
            _device = enumerator.GetDevice(deviceId);

            try
            {
                if (_device.State != DeviceState.Active ||
                    _device.DataFlow != DataFlow.Render)
                    throw new InvalidOperationException(
                        "Audio output device is unavailable.");

                _output = new WasapiOut(
                    _device, AudioClientShareMode.Shared, true, 10);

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
            catch
            {
                _device.Dispose();
                throw;
            }
        }

        public void SetKey(bool down)
        {
            _source.SetKey(down);
        }

        public sealed record OutputDevice(string Id, string Name)
        {
            public override string ToString() => Name;
        }

        public static OutputDevice[] GetOutputDevices()
        {
            if (!OperatingSystem.IsWindows())
                return Array.Empty<OutputDevice>();

            using var enumerator = new MMDeviceEnumerator();

            var result = new System.Collections.Generic.List<OutputDevice>();

            foreach (var device in enumerator.EnumerateAudioEndPoints(
                DataFlow.Render, DeviceState.Active))
            {
                using (device)
                {
                    result.Add(new OutputDevice(
                        device.ID, device.FriendlyName));
                }
            }

            return result.ToArray();
        }

        public void Dispose()
        {
            _source.SetKey(false);
            try { _output.Stop(); }
            finally
            {
                try { _output.Dispose(); }
                finally { _device.Dispose(); }
            }
        }

        private sealed class ToneSource : ISampleProvider
        {
            private int _key;
            private double _phase;
            private double _level;
            private readonly double _step;
            private readonly double _volume;

            public ToneSource(int frequency, int volume)
            {
                _step = 2 * Math.PI *
                    Math.Clamp(frequency, 400, 1000) / 48000;
                _volume = Math.Clamp(volume, 0, 100) / 100.0;
            }

            public WaveFormat WaveFormat { get; } =
                WaveFormat.CreateIeeeFloatWaveFormat(48000, 1);

            public void SetKey(bool down) =>
                Volatile.Write(ref _key, down ? 1 : 0);

            public int Read(float[] buffer, int offset, int count)
            {

                const double ramp = 1.0 / 96;

                for (int i = 0; i < count; i++)
                {
                    double target =
                        Volatile.Read(ref _key) != 0 ? 1 : 0;

                    _level += Math.Clamp(
                        target - _level, -ramp, ramp);

                    buffer[offset + i] =
                        (float)(Math.Sin(_phase) * _level * _volume);

                    _phase += _step;
                    if (_phase >= 2 * Math.PI)
                        _phase -= 2 * Math.PI;
                }

                return count;
            }
        }
    }
}