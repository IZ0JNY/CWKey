// CWK for ICOM - Physical HaliKey presence detection
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace HfSunSdr.App
{
    internal static class HaliKeyUsbPresence
    {
        private const uint DigcfPresent = 2;
        private const uint FriendlyName = 12;
        private const uint DeviceDesc = 0;

        [StructLayout(LayoutKind.Sequential)]
        private struct DeviceInfo
        {
            public uint Size;
            public Guid ClassGuid;
            public uint DevInst;
            public UIntPtr Reserved;
        }

        [DllImport("setupapi.dll",
            CharSet = CharSet.Unicode,
            ExactSpelling = true,
            SetLastError = true)]
        private static extern IntPtr SetupDiGetClassDevsW(
            ref Guid classGuid,
            string? enumerator,
            IntPtr parent,
            uint flags);

        [DllImport("setupapi.dll", SetLastError = true)]
        private static extern bool SetupDiEnumDeviceInfo(
            IntPtr set,
            uint index,
            ref DeviceInfo info);

        [DllImport("setupapi.dll",
            CharSet = CharSet.Unicode,
            ExactSpelling = true,
            SetLastError = true)]
        private static extern bool
            SetupDiGetDeviceRegistryPropertyW(
                IntPtr set,
                ref DeviceInfo info,
                uint property,
                out uint type,
                [Out] byte[] buffer,
                uint size,
                out uint required);

        [DllImport("setupapi.dll",
            CharSet = CharSet.Unicode,
            ExactSpelling = true,
            SetLastError = true)]
        private static extern bool SetupDiGetDeviceInstanceIdW(
            IntPtr set,
            ref DeviceInfo info,
            StringBuilder id,
            uint size,
            out uint required);

        [DllImport("setupapi.dll")]
        private static extern bool SetupDiDestroyDeviceInfoList(
            IntPtr set);

        [DllImport("cfgmgr32.dll",
            CharSet = CharSet.Unicode,
            ExactSpelling = true)]
        private static extern uint CM_Locate_DevNodeW(
            out uint devInst,
            string deviceId,
            uint flags);

        private static string ReadProperty(
            IntPtr set, ref DeviceInfo info, uint property)
        {
            byte[] buffer = new byte[1024];

            if (!SetupDiGetDeviceRegistryPropertyW(
                set, ref info, property, out _,
                buffer, (uint)buffer.Length, out uint size))
                return "";

            return Encoding.Unicode.GetString(
                buffer, 0,
                (int)Math.Min(size, (uint)buffer.Length))
                .TrimEnd('\0');
        }

        public static string Capture()
        {
            Guid media = new Guid(
                "4d36e96c-e325-11ce-bfc1-08002be10318");

            IntPtr set = SetupDiGetClassDevsW(
                ref media, null, IntPtr.Zero, DigcfPresent);

            if (set == new IntPtr(-1))
                throw new InvalidOperationException(
                    "Cannot enumerate USB devices");

            var ids = new List<string>();

            try
            {
                for (uint i = 0; ; i++)
                {
                    var info = new DeviceInfo
                    {
                        Size = (uint)Marshal.SizeOf<DeviceInfo>()
                    };

                    if (!SetupDiEnumDeviceInfo(set, i, ref info))
                    {
                        if (Marshal.GetLastWin32Error() != 259)
                            throw new InvalidOperationException(
                                "USB enumeration failed");

                        break;
                    }

                    string name = ReadProperty(
                        set, ref info, FriendlyName);

                    string desc = ReadProperty(
                        set, ref info, DeviceDesc);

                    if (name.IndexOf("HaliKey",
                        StringComparison.OrdinalIgnoreCase) < 0 &&
                        desc.IndexOf("HaliKey",
                        StringComparison.OrdinalIgnoreCase) < 0)
                        continue;

                    var id = new StringBuilder(512);

                    if (SetupDiGetDeviceInstanceIdW(
                        set, ref info, id,
                        (uint)id.Capacity, out _))
                        ids.Add(id.ToString());
                }
            }
            finally
            {
                SetupDiDestroyDeviceInfoList(set);
            }

            if (ids.Count != 1)
                throw new InvalidOperationException(
                    $"Expected one physical HaliKey, found {ids.Count}");

            return ids[0];
        }

        public static bool IsPresent(string id)
        {
            return !string.IsNullOrWhiteSpace(id) &&
                CM_Locate_DevNodeW(out _, id, 0) == 0;
        }
    }
}