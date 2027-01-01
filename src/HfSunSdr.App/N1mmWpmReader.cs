using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace HfSunSdr.App
{
    internal sealed class N1mmWpmReader
    {
        private const int WM_GETTEXT = 0x000D;
        private const uint SMTO_ABORTIFHUNG = 0x0002;

        private const int MinWpm = 6;
        private const int MaxWpm = 48;

        private delegate bool EnumWindowsProc(
            IntPtr hwnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(
            EnumWindowsProc callback, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumChildWindows(
            IntPtr parent, EnumWindowsProc callback,
            IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(
            IntPtr hwnd, out uint processId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(
            IntPtr hwnd, StringBuilder className, int maxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessageTimeout(
            IntPtr hwnd, int msg, IntPtr wParam,
            StringBuilder lParam, uint flags,
            uint timeout, out IntPtr result);

        public bool TryReadWpm(out int wpm)
        {
            wpm = 0;

            var candidates = new System.Collections.Generic.List<int>();

            try
            {
                var processes =
                    System.Diagnostics.Process.GetProcessesByName(
                        "N1MMLogger.net");

                if (processes.Length == 0)
                    return false;

                var pids = new System.Collections.Generic.HashSet<uint>();

                foreach (var process in processes)
                {
                    try { pids.Add((uint)process.Id); }
                    finally { process.Dispose(); }
                }

                EnumWindows((window, _) =>
                {
                    GetWindowThreadProcessId(window, out uint pid);

                    if (!pids.Contains(pid))
                        return true;

                    EnumChildWindows(window, (child, _) =>
                    {
                        var cls = new StringBuilder(128);

                        if (GetClassName(child, cls, cls.Capacity) == 0)
                            return true;

                        if (!cls.ToString().StartsWith(
                            "WindowsForms10.EDIT.",
                            StringComparison.OrdinalIgnoreCase))
                            return true;

                        var buffer = new StringBuilder(64);

                        SendMessageTimeout(
                            child,
                            WM_GETTEXT,
                            (IntPtr)buffer.Capacity,
                            buffer,
                            SMTO_ABORTIFHUNG,
                            100,
                            out _);

                        if (int.TryParse(
                            buffer.ToString(),
                            NumberStyles.Integer,
                            CultureInfo.InvariantCulture,
                            out int value) &&
                            value >= MinWpm &&
                            value <= MaxWpm)
                        {
                            candidates.Add(value);
                        }

                        return true;
                    }, IntPtr.Zero);

                    return true;
                }, IntPtr.Zero);

                if (candidates.Count != 1)
                    return false;

                wpm = candidates[0];
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
