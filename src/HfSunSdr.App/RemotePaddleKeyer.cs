// CWK for ICOM - Remote paddle keyer
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Diagnostics;
using System.IO.Ports;
using System.Runtime.InteropServices;
using System.Threading;

namespace HfSunSdr.App
{
    internal sealed class RemotePaddleKeyer : IDisposable
    {
        [DllImport("winmm.dll")]
        private static extern uint timeBeginPeriod(uint period);

        [DllImport("winmm.dll")]
        private static extern uint timeEndPeriod(uint period);

        private readonly uint _midiId;
        private readonly string _portName;
        private readonly Func<int> _getWpm;
        private readonly Func<bool> _safe;
        private readonly Func<bool> _pause;
        private readonly Func<bool> _tryAcquire;
        private readonly Action<bool> _release;
        private readonly bool _reverse;
        private readonly bool _iambicB;
        private readonly bool _localSidetoneEnabled;
        private readonly string _localSidetoneDeviceId;
        private readonly int _localSidetoneFrequency;
        private readonly int _localSidetoneVolume;
        private readonly Thread _worker;

        private int _stop;
        private int _cancelKeying;
        private int _running = 1;
        private int _ready;
        private int _busy;
        private int _keyDown;

        private string? _error;

        public bool Running => Volatile.Read(ref _running) != 0;
        public bool Ready => Volatile.Read(ref _ready) != 0;
        public bool Busy => Volatile.Read(ref _busy) != 0;
        public bool KeyDown => Volatile.Read(ref _keyDown) != 0;
        public string? Error => Volatile.Read(ref _error);

        public RemotePaddleKeyer(
            uint midiId,
            string portName,
            Func<int> getWpm,
            Func<bool> safe,
            Func<bool> tryAcquire,
            Action<bool> release,
            bool reverse = false,
            bool iambicB = false,
            bool localSidetoneEnabled = false,
            string localSidetoneDeviceId = "",
            int localSidetoneFrequency = 600,
            int localSidetoneVolume = 20,
            Func<bool>? pause = null)
        {
            _midiId = midiId;
            _portName = portName;
            _getWpm = getWpm;
            _safe = safe;
            _pause = pause ?? (() => false);
            _tryAcquire = tryAcquire;
            _release = release;
            _reverse = reverse;
            _iambicB = iambicB;
            _localSidetoneEnabled = localSidetoneEnabled;
            _localSidetoneDeviceId = localSidetoneDeviceId;
            _localSidetoneFrequency = localSidetoneFrequency;
            _localSidetoneVolume = localSidetoneVolume;

            _worker = new Thread(Run)
            {
                IsBackground = true,
                Name = "CWK Remote Paddle",
                Priority = ThreadPriority.AboveNormal
            };

            _worker.Start();
        }

        private static int Opposite(int bit) =>
            bit == 1 ? 2 : 1;

        private int Map(int mask) =>
            !_reverse ? mask :
            ((mask & 1) << 1) | ((mask & 2) >> 1);

        public void RequestStop() =>
            Volatile.Write(ref _stop, 1);

        public void RequestCancelKeying() =>
            Interlocked.Exchange(ref _cancelKeying, 1);

        private void Run()
        {
            HaliKeyMidiInput? midi = null;
            LocalSidetone? tone = null;
            SerialPort? port = null;

            bool timer = false;
            bool acquired = false;
            bool released = true;

            try
            {
                if (!_safe())
                    throw new InvalidOperationException(
                        "Radio is not ready for CW paddle");

                midi = new HaliKeyMidiInput(_midiId);

                port = new SerialPort(
                    _portName, 9600,
                    Parity.None, 8, StopBits.One)
                {
                    Handshake = Handshake.None,
                    DtrEnable = false,
                    RtsEnable = false
                };

                port.Open();

                if (OperatingSystem.IsWindows() &&
                    _localSidetoneEnabled)
                {
                    try
                    {
                        tone = new LocalSidetone(
                            _localSidetoneDeviceId,
                            _localSidetoneFrequency,
                            _localSidetoneVolume);
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException(
                            "Local sidetone unavailable: " + ex.Message, ex);
                    }
                }

                timer = timeBeginPeriod(1) == 0;

                Volatile.Write(ref _ready, 1);

                var clock = Stopwatch.StartNew();

                int state = 0;
                int pending = 0;
                int last = 2;
                int previous = 0;

                double unit = 60;
                double deadline = 0;
                double ditSince = 0;
                double dahSince = 0;

                bool requireRelease = true;
                bool squeeze = false;

                while (Volatile.Read(ref _stop) == 0)
                {
                    if (!_safe())
                        throw new InvalidOperationException(
                            "Radio state changed: paddle stopped");

                    if (midi.Faulted)
                        throw new InvalidOperationException(
                            midi.FaultReason ?? "MIDI input fault");

                    if (Interlocked.Exchange(
                        ref _cancelKeying, 0) != 0 || _pause())
                    {
                        if (state == 1 || !released)
                        {
                            tone?.SetKey(false);
                            port.DtrEnable = false;
                            released = true;
                        }

                        Volatile.Write(ref _keyDown, 0);

                        if (acquired)
                        {
                            _release(true);
                            acquired = false;
                        }

                        Volatile.Write(ref _busy, 0);

                        state = 0;
                        pending = 0;
                        squeeze = false;
                        requireRelease = true;

                        midi.TakePressedEdges();

                        Thread.Sleep(1);
                        continue;
                    }

                    double now = clock.Elapsed.TotalMilliseconds;

                    int pressed = Map(midi.Pressed);
                    int edges = Map(midi.TakePressedEdges());

                    if ((pressed & 1) != 0 &&
                        (previous & 1) == 0)
                        ditSince = now;

                    if ((pressed & 2) != 0 &&
                        (previous & 2) == 0)
                        dahSince = now;

                    previous = pressed;

                    if (((pressed & 1) != 0 &&
                         now - ditSince > 3000) ||
                        ((pressed & 2) != 0 &&
                         now - dahSince > 3000))
                    {
                        throw new InvalidOperationException(
                            "Paddle held too long");
                    }

                    if (requireRelease)
                    {
                        pending = 0;

                        if (pressed == 0 && edges == 0)
                            requireRelease = false;

                        Thread.Sleep(1);
                        continue;
                    }

                    pending |= edges;

                    if (state != 0)
                    {
                        if (pressed == 3)
                            squeeze = true;

                        if (squeeze && pressed == 0)
                        {
                            pending = _iambicB
                                ? Opposite(last) : 0;

                            squeeze = false;
                        }
                    }

                    if (state == 1 && now >= deadline)
                    {
                        tone?.SetKey(false);
                        port.DtrEnable = false;
                        released = true;

                        Volatile.Write(ref _keyDown, 0);

                        state = 2;
                        deadline =
                            now + unit;
                    }

                    if (state == 2 && now >= deadline)
                        state = 0;

                    if (state == 0)
                    {
                        pressed = Map(midi.Pressed);
                        pending |= Map(midi.TakePressedEdges());
                        int request = pending | pressed;

                        if (request == 0)
                        {
                            if (acquired)
                            {
                                _release(true);
                                acquired = false;
                                Volatile.Write(ref _busy, 0);
                            }
                        }
                        else
                        {
                            if (!acquired)
                            {
                                if (!_tryAcquire())
                                {
                                    requireRelease = true;
                                    pending = 0;
                                    Thread.Sleep(1);
                                    continue;
                                }

                                acquired = true;
                                Volatile.Write(ref _busy, 1);
                            }

                            if (Volatile.Read(ref _stop) != 0 ||
                                !_safe())
                                break;

                            if (_pause())
                            {
                                RequestCancelKeying();
                                continue;
                            }

                            int element = request == 3
                                ? Opposite(last)
                                : (request & 1) != 0 ? 1 : 2;

                            pending &= ~element;
                            last = element;
                            squeeze = pressed == 3;

                            int wpm = Math.Clamp(
                                _getWpm(), 5, 60);

                            unit = 1200.0 / wpm;

                            double keyStart = clock.Elapsed.TotalMilliseconds;
                            released = false;
                            tone?.SetKey(true);
                            port.DtrEnable = true;

                            Volatile.Write(ref _keyDown, 1);

                            state = 1;

                            deadline =
                                keyStart +
                                unit * (element == 1 ? 1 : 3);
                        }
                    }

                    double remaining =
                        deadline - clock.Elapsed.TotalMilliseconds;

                    if (state != 0 && remaining <= 1.5)
                        Thread.SpinWait(100);
                    else
                        Thread.Sleep(1);
                }
            }
            catch (Exception ex)
            {
                Volatile.Write(ref _error, ex.Message);
            }
            finally
            {
                tone?.SetKey(false);
                Volatile.Write(ref _ready, 0);

                if (port != null)
                {
                    try
                    {
                        if (port.IsOpen)
                        {
                            tone?.SetKey(false);
                            port.DtrEnable = false;
                            port.RtsEnable = false;
                            released = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        released = false;
                        Volatile.Write(ref _error,
                            "Key release failed: " + ex.Message);
                    }

                    try { port.Dispose(); }
                    catch { }
                }

                Volatile.Write(ref _keyDown, 0);

                if (acquired)
                {
                    try { _release(released); }
                    catch { }
                }

                try { tone?.Dispose(); }
                catch { }

                try { midi?.Dispose(); }
                catch { }

                if (timer) timeEndPeriod(1);

                Volatile.Write(ref _busy, 0);
                Volatile.Write(ref _running, 0);
            }
        }

        public void Dispose()
        {
            RequestStop();

            if (Thread.CurrentThread != _worker)
                _worker.Join(1000);
        }
    }
}