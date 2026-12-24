// CWK for ICOM - HaliKey MIDI paddle input
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace HfSunSdr.App
{
    internal sealed class HaliKeyMidiInput : IDisposable
    {
        public const int Dit = 1;
        public const int Dah = 2;

        private const uint CallbackFunction = 0x00030000;
        private const uint MimClose = 0x3C2;
        private const uint MimData = 0x3C3;
        private const uint MimError = 0x3C5;

        public readonly record struct Device(
            uint Id, string Name);

        [StructLayout(LayoutKind.Sequential,
            CharSet = CharSet.Unicode)]
        private struct MidiInCaps
        {
            public ushort Mid;
            public ushort Pid;
            public uint DriverVersion;

            [MarshalAs(UnmanagedType.ByValTStr,
                SizeConst = 32)]
            public string Name;

            public uint Support;
        }

        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate void MidiInProc(
            IntPtr handle,
            uint message,
            UIntPtr instance,
            UIntPtr param1,
            UIntPtr param2);

        [DllImport("winmm.dll")]
        private static extern uint midiInGetNumDevs();

        [DllImport("winmm.dll", ExactSpelling = true)]
        private static extern uint midiInGetDevCapsW(
            UIntPtr deviceId,
            out MidiInCaps caps,
            uint size);

        [DllImport("winmm.dll")]
        private static extern uint midiInOpen(
            out IntPtr handle,
            uint deviceId,
            MidiInProc callback,
            UIntPtr instance,
            uint flags);

        [DllImport("winmm.dll")]
        private static extern uint midiInStart(IntPtr handle);

        [DllImport("winmm.dll")]
        private static extern uint midiInStop(IntPtr handle);

        [DllImport("winmm.dll")]
        private static extern uint midiInReset(IntPtr handle);

        [DllImport("winmm.dll")]
        private static extern uint midiInClose(IntPtr handle);

        private readonly MidiInProc _callback;
        private GCHandle _root;
        private IntPtr _handle;

        private int _pressed;
        private int _latched;
        private int _disposed;
        private int _faulted;
        private readonly string _usbDeviceId;
        private Timer? _usbMonitor;
        private int _usbChecking;
        private string? _faultReason;

        public string? FaultReason =>
            Volatile.Read(ref _faultReason);

        public bool Faulted =>
            Volatile.Read(ref _faulted) != 0;

        public int Pressed =>
            Faulted || Volatile.Read(ref _disposed) != 0
                ? 0 : Volatile.Read(ref _pressed);

        public int TakePressedEdges() =>
            Interlocked.Exchange(ref _latched, 0);

        public static List<Device> Devices()
        {
            var result = new List<Device>();

            if (!OperatingSystem.IsWindows())
                return result;

            uint count = midiInGetNumDevs();
            uint size = (uint)Marshal.SizeOf<MidiInCaps>();

            for (uint i = 0; i < count; i++)
            {
                if (midiInGetDevCapsW(
                    new UIntPtr(i), out var caps, size) == 0)
                {
                    result.Add(new Device(i, caps.Name));
                }
            }

            return result;
        }

        public HaliKeyMidiInput(uint deviceId)
        {
            if (!OperatingSystem.IsWindows())
                throw new PlatformNotSupportedException();

            _callback = Receive;
            _usbDeviceId = HaliKeyUsbPresence.Capture();
            _root = GCHandle.Alloc(this);

            try
            {
                Check(midiInOpen(
                    out _handle,
                    deviceId,
                    _callback,
                    UIntPtr.Zero,
                    CallbackFunction),
                    "midiInOpen");

                Check(midiInStart(_handle), "midiInStart");

                _usbMonitor = new Timer(
                    CheckUsbPresence, null, 250, 250);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        private void MarkFault(string reason)
        {
            Volatile.Write(ref _faultReason, reason);
            Volatile.Write(ref _faulted, 1);

            Interlocked.Exchange(ref _pressed, 0);
            Interlocked.Exchange(ref _latched, 0);
        }

        private void CheckUsbPresence(object? state)
        {
            if (Volatile.Read(ref _disposed) != 0 || Faulted ||
                Interlocked.Exchange(ref _usbChecking, 1) != 0)
                return;

            try
            {
                if (!HaliKeyUsbPresence.IsPresent(_usbDeviceId))
                    MarkFault("HaliKey USB disconnected");
            }
            catch
            {
                MarkFault("HaliKey USB monitoring failed");
            }
            finally
            {
                Volatile.Write(ref _usbChecking, 0);
            }
        }

        private static void Check(uint result, string operation)
        {
            if (result != 0)
                throw new InvalidOperationException(
                    $"{operation}: MIDI error {result}");
        }

        private void Receive(
            IntPtr handle,
            uint message,
            UIntPtr instance,
            UIntPtr param1,
            UIntPtr param2)
        {
            if (Volatile.Read(ref _disposed) != 0)
                return;

            if (message == MimClose || message == MimError)
            {
                MarkFault(message == MimClose
                    ? "MIDI device closed"
                    : "MIDI device error");

                return;
            }

            if (message != MimData || Faulted)
                return;

            uint data = (uint)param1.ToUInt64();

            int status = (int)(data & 0xF0);
            int note = (int)((data >> 8) & 0x7F);
            int velocity = (int)((data >> 16) & 0x7F);

            int bit = note switch
            {
                20 => Dit,
                21 => Dah,
                _ => 0
            };

            // Note 31 (PTT) and other notes are ignored.
            if (bit == 0)
                return;

            if (status == 0x90 && velocity != 0)
            {
                int old = Interlocked.Or(ref _pressed, bit);

                if ((old & bit) == 0)
                    Interlocked.Or(ref _latched, bit);
            }
            else if (status == 0x80 ||
                     (status == 0x90 && velocity == 0))
            {
                Interlocked.And(ref _pressed, ~bit);
            }
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
                return;

            Interlocked.Exchange(
                ref _usbMonitor, null)?.Dispose();

            Interlocked.Exchange(ref _pressed, 0);
            Interlocked.Exchange(ref _latched, 0);

            bool closed = true;

            if (_handle != IntPtr.Zero)
            {
                midiInStop(_handle);
                midiInReset(_handle);
                closed = midiInClose(_handle) == 0;
                _handle = IntPtr.Zero;
            }

            if (closed && _root.IsAllocated)
                _root.Free();

            GC.KeepAlive(_callback);
        }
    }
}