// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace HfSunSdr.Logging
{
    /// <summary>
    /// Interfaccia «Remote Control» di Log4OM (UDP, messaggi XML RemoteControlRequest, documento
    /// RemoteControlInterface 1.1): imposta frequenza, modo e nominativo nella finestra di inserimento QSO.
    /// Log4OM ricava la banda dalla frequenza.
    /// </summary>
    public static class Log4omRemote
    {
        public static string Request(string message, string field = "", string value = "")
        {
            string body = field.Length > 0 ? $"<{field}>{System.Security.SecurityElement.Escape(value)}</{field}>" : "";
            return $"<RemoteControlRequest><MessageId>{Guid.NewGuid().ToString().ToUpperInvariant()}</MessageId><RemoteControlMessage>{message}</RemoteControlMessage>{body}</RemoteControlRequest>";
        }

        /// <summary>I messaggi mandati al doppio clic, nell'ordine: frequenza (anche con il nome scritto come nel documento), modo, nominativo.</summary>
        public static string[] Messages(string call, long hz, string mode = "CW")
        {
            string f = Math.Max(0, hz).ToString(System.Globalization.CultureInfo.InvariantCulture);
            return new[]
            {
                Request("SetTxFrequency", "Frequency", f),
                Request("SetTxFrequeny", "Frequency", f),
                Request("SetRxFrequency", "Frequency", f),
                Request("SetRxFrequeny", "Frequency", f),
                Request("SetMode", "Mode", mode),
                Request("SetCallsign", "Callsign", (call ?? "").ToUpperInvariant()),
            };
        }

        public static async Task SendAsync(string host, int port, string call, long hz, string mode = "CW")
        {
            using var udp = new UdpClient();
            foreach (var m in Messages(call, hz, mode))
            {
                byte[] b = Encoding.UTF8.GetBytes(m);
                await udp.SendAsync(b, b.Length, host, port);
                await Task.Delay(30);
            }
        }
    }
}
