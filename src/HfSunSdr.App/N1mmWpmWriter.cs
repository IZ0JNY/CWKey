using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace HfSunSdr.App
{
    internal sealed class N1mmWpmWriter
    {
        private const uint WM_KEYDOWN = 0x0100;
        private const uint WM_KEYUP = 0x0101;

        private const int VK_PRIOR = 0x21;
        private const int VK_NEXT = 0x22;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool PostMessage(
            IntPtr hwnd, uint msg,
            IntPtr wParam, IntPtr lParam);

        private readonly N1mmWpmReader _reader;

        public N1mmWpmWriter(N1mmWpmReader reader)
        {
            _reader = reader;
        }

        public bool TryWriteWpm(int targetWpm)
        {
            targetWpm = Math.Clamp(targetWpm, 6, 48);

            if (!_reader.TryReadWpm(out int currentWpm))
                return false;

            int difference = targetWpm - currentWpm;

            if (difference == 0)
                return true;

            IntPtr hwnd = IntPtr.Zero;

            foreach (var process in
                Process.GetProcessesByName("N1MMLogger.net"))
            {
                try
                {
                    if (process.MainWindowHandle != IntPtr.Zero)
                    {
                        hwnd = process.MainWindowHandle;
                        break;
                    }
                }
                finally
                {
                    process.Dispose();
                }
            }

            if (hwnd == IntPtr.Zero)
                return false;

            int vk = difference > 0 ? VK_PRIOR : VK_NEXT;
            int scan = difference > 0 ? 0x49 : 0x51;

            int count = Math.Abs(difference);

            for (int i = 0; i < count; i++)
            {
                IntPtr down = (IntPtr)(1 | (scan << 16));
                IntPtr up = (IntPtr)(unchecked(
                    (int)0xC0000001 | (scan << 16)));

                if (!PostMessage(
                    hwnd, WM_KEYDOWN, (IntPtr)vk, down))
                    return false;

                if (!PostMessage(
                    hwnd, WM_KEYUP, (IntPtr)vk, up))
                    return false;
            }

            return true;
        }
    }
}
