// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace HfSunSdr.Icom
{
    /// <summary>
    /// Accesso alla presa [USB 2] dell'IC-7610 («IC-7610 SuperSpeed-FIFO Bridge», chip FTDI FT600) con la libreria D3XX di FTDI:
    /// FTD3XX.dll su Windows (driver FTDI D3XX, compreso nel «IC-7610 USB I/Q Package» di Icom), libftd3xx su Linux e macOS.
    /// Su macOS la libreria è dentro CWKey.app (Contents/MacOS/libftd3xx.dylib, universale) e non va installata.
    /// Tubi: comandi in uscita 0x02, risposte 0x82, IQ 0x84 (guida Icom «I/Q Port Reference»).
    /// Se la libreria non c'è nel sistema, su Windows si usa la copia a 64 bit inclusa nel programma.
    /// </summary>
    public sealed class Ftd3xx : IDisposable
    {
        public const byte CmdOut = 0x02, CmdIn = 0x82, IqIn = 0x84;
        private const uint FT_OK = 0, FT_TIMEOUT = 19, FT_OPEN_BY_INDEX = 0x10;

        [StructLayout(LayoutKind.Sequential)]
        private struct Node
        {
            public uint Flags, Type, ID, LocId;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)] public byte[] Serial;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)] public byte[] Description;
            public IntPtr Handle;
        }

        [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate uint CreateListFn(out uint count);
        [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate uint GetListFn([Out] Node[] nodes, ref uint count);
        [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate uint CreateFn(IntPtr arg, uint flags, out IntPtr handle);
        [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate uint CloseFn(IntPtr handle);
        // Windows: l'ultimo argomento è OVERLAPPED* (null = bloccante); Linux/macOS: è il timeout in ms
        [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate uint PipeFn(IntPtr handle, byte pipe, byte[] buf, uint len, out uint done, IntPtr last);
        [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate uint PipeOnlyFn(IntPtr handle, byte pipe);
        [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate uint TimeoutFn(IntPtr handle, byte pipe, uint ms);

        private static IntPtr _lib;
        private static string _libError = "";
        private static CreateListFn? _createList;
        private static GetListFn? _getList;
        private static CreateFn? _create;
        private static CloseFn? _close;
        private static PipeFn? _write, _read;
        private static PipeOnlyFn? _abort;
        private static TimeoutFn? _timeout;
        private static readonly object _libLock = new();

        public static string LibraryPath { get; private set; } = "";
        public static string LibraryError => _libError;

        /// <summary>Carica la libreria D3XX (una volta sola). false se manca: si spiega in <see cref="LibraryError"/>.</summary>
        public static bool Load()
        {
            lock (_libLock)
            {
                if (_lib != IntPtr.Zero) return true;
                foreach (var cand in Candidates())
                {
                    if (NativeLibrary.TryLoad(cand, out var h)) { _lib = h; LibraryPath = cand; break; }
                }
                if (_lib == IntPtr.Zero)
                {
                    _libError = OperatingSystem.IsWindows() ? "FTD3XX.dll non trovata" : "libftd3xx non trovata (installala da ftdichip.com)";
                    return false;
                }
                try
                {
                    T F<T>(string name) where T : Delegate => Marshal.GetDelegateForFunctionPointer<T>(NativeLibrary.GetExport(_lib, name));
                    _createList = F<CreateListFn>("FT_CreateDeviceInfoList");
                    _getList = F<GetListFn>("FT_GetDeviceInfoList");
                    _create = F<CreateFn>("FT_Create");
                    _close = F<CloseFn>("FT_Close");
                    _write = F<PipeFn>("FT_WritePipe");
                    _read = F<PipeFn>("FT_ReadPipe");
                    _abort = F<PipeOnlyFn>("FT_AbortPipe");
                    if (NativeLibrary.TryGetExport(_lib, "FT_SetPipeTimeout", out var t)) _timeout = Marshal.GetDelegateForFunctionPointer<TimeoutFn>(t);
                    return true;
                }
                catch (Exception ex)
                {
                    _libError = ex.Message;
                    _lib = IntPtr.Zero;
                    return false;
                }
            }
        }

        private static System.Collections.Generic.IEnumerable<string> Candidates()
        {
            if (OperatingSystem.IsWindows())
            {
                string here = AppContext.BaseDirectory;
                yield return Path.Combine(here, "FTD3XX.dll");
                yield return "FTD3XX.dll";   // System32 o PATH (driver FTDI installato)
                if (Extract() is { } x) yield return x;
            }
            else if (OperatingSystem.IsMacOS())
            {
                // copia FTDI (universale Intel + Apple Silicon) messa dentro CWKey.app accanto all'eseguibile
                yield return Path.Combine(AppContext.BaseDirectory, "libftd3xx.dylib");
                yield return "libftd3xx.dylib";
                yield return "/usr/local/lib/libftd3xx.dylib";
                yield return "/opt/homebrew/lib/libftd3xx.dylib";
            }
            else
            {
                yield return "libftd3xx.so";
                yield return "/usr/local/lib/libftd3xx.so";
                yield return "/usr/lib/libftd3xx.so";
            }
        }

        /// <summary>Copia la FTD3XX.dll inclusa (FTDI, 64 bit) nella cartella dei dati del programma.</summary>
        private static string? Extract()
        {
            try
            {
                using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("CWKey.FTD3XX.dll");
                if (s == null) return null;
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Brand.FileName, "ftd3xx");
                Directory.CreateDirectory(dir);
                string f = Path.Combine(dir, "FTD3XX.dll");
                if (!File.Exists(f) || new FileInfo(f).Length != s.Length)
                {
                    using var o = File.Create(f + ".tmp");
                    s.CopyTo(o);
                    o.Close();
                    File.Move(f + ".tmp", f, true);
                }
                return f;
            }
            catch { return null; }
        }

        /// <summary>
        /// Windows: il driver FTDI D3XX (FTDIBUS3.sys, installato dal «USB I/Q Package» di Icom) è nel sistema?
        /// Senza, la presa IQ dell'IC-7610/IC-7760 resta un «dispositivo sconosciuto». null su Linux e macOS (lì non serve).
        /// </summary>
        public static bool? WindowsDriverInstalled()
        {
            if (!OperatingSystem.IsWindows()) return null;
            try
            {
                string sys = Environment.GetFolderPath(Environment.SpecialFolder.System);
                if (string.IsNullOrEmpty(sys)) sys = Path.Combine(Environment.GetEnvironmentVariable("SystemRoot") ?? @"C:\Windows", "System32");
                return File.Exists(Path.Combine(sys, "drivers", "FTDIBUS3.sys"));
            }
            catch { return null; }
        }

        /// <summary>Dispositivi D3XX presenti: indice e descrizione (per esempio «IC-7610 SuperSpeed-FIFO Bridge»).</summary>
        public static (int index, string description, string serial)[] List()
        {
            if (!Load()) return Array.Empty<(int, string, string)>();
            if (_createList!(out uint n) != FT_OK || n == 0) return Array.Empty<(int, string, string)>();
            var nodes = new Node[n];
            for (int i = 0; i < n; i++) { nodes[i].Serial = new byte[16]; nodes[i].Description = new byte[32]; }
            if (_getList!(nodes, ref n) != FT_OK) return Array.Empty<(int, string, string)>();
            var res = new (int, string, string)[n];
            for (int i = 0; i < n; i++) res[i] = (i, Str(nodes[i].Description), Str(nodes[i].Serial));
            return res;
        }

        private static string Str(byte[]? b)
        {
            if (b == null) return "";
            int z = Array.IndexOf(b, (byte)0);
            return Encoding.ASCII.GetString(b, 0, z < 0 ? b.Length : z).Trim();
        }

        private IntPtr _h;
        public bool IsOpen => _h != IntPtr.Zero;

        public static Ftd3xx? Open(int index, out uint status)
        {
            status = 0xFFFF;
            if (!Load()) return null;
            status = _create!((IntPtr)index, FT_OPEN_BY_INDEX, out var h);
            if (status != FT_OK || h == IntPtr.Zero) return null;
            var d = new Ftd3xx { _h = h };
            d.SetTimeout(CmdIn, 300);
            d.SetTimeout(CmdOut, 300);
            d.SetTimeout(IqIn, 1000);
            return d;
        }

        public void SetTimeout(byte pipe, uint ms)
        {
            if (_h != IntPtr.Zero && _timeout != null) { try { _timeout(_h, pipe, ms); } catch { } }
        }

        private static IntPtr Last(uint timeoutMs) => OperatingSystem.IsWindows() ? IntPtr.Zero : (IntPtr)timeoutMs;

        public bool Write(byte pipe, byte[] data)
        {
            if (_h == IntPtr.Zero) return false;
            uint st = _write!(_h, pipe, data, (uint)data.Length, out uint done, Last(300));
            return st == FT_OK && done == data.Length;
        }

        /// <summary>Legge dal tubo; restituisce i byte letti (0 se nulla nel tempo), -1 se errore.</summary>
        public int Read(byte pipe, byte[] buf, uint timeoutMs)
        {
            if (_h == IntPtr.Zero) return -1;
            uint st = _read!(_h, pipe, buf, (uint)buf.Length, out uint done, Last(timeoutMs));
            if (st == FT_OK || (st == FT_TIMEOUT && done > 0)) return (int)done;
            if (st == FT_TIMEOUT) { try { _abort!(_h, pipe); } catch { } return 0; }
            LastStatus = st;
            return -1;
        }

        public uint LastStatus { get; private set; }

        public void Abort(byte pipe) { if (_h != IntPtr.Zero) { try { _abort!(_h, pipe); } catch { } } }

        public void Dispose()
        {
            var h = _h;
            _h = IntPtr.Zero;
            if (h == IntPtr.Zero) return;
            try { _abort!(h, IqIn); _abort!(h, CmdIn); _abort!(h, CmdOut); } catch { }
            try { _close!(h); } catch { }
        }
    }
}
