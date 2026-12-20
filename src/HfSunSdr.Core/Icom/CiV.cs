// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace HfSunSdr.Icom
{
    /// <summary>Una trama CI-V già separata: destinatario, mittente, comando e dati (senza FE FE e FD).</summary>
    public readonly record struct CivFrame(byte To, byte From, byte Cmd, byte[] Data)
    {
        public byte Sub => Data.Length > 0 ? Data[0] : (byte)0xFF;
        public override string ToString() => $"{To:X2}<{From:X2} {Cmd:X2} {BitConverter.ToString(Data).Replace('-', ' ')}";
    }

    /// <summary>
    /// Protocollo CI-V delle radio Icom: trame FE FE «a» «da» «comando» [dati] FD; frequenze in BCD a 5 byte
    /// con la cifra meno significativa per prima (10 Hz e 1 Hz nel primo byte).
    /// </summary>
    public static class CiV
    {
        public const byte Preamble = 0xFE, End = 0xFD, Ok = 0xFB, Ng = 0xFA;
        /// <summary>Indirizzo del PC (controller) usato da tutti i programmi.</summary>
        public const byte Pc = 0xE0;
        /// <summary>Indirizzo CI-V di fabbrica dell'IC-7610.</summary>
        public const byte Ic7610 = 0x98;
        /// <summary>Indirizzo CI-V di fabbrica dell'IC-7760 (B2h, lo stesso usato dalla sua presa IQ).</summary>
        public const byte Ic7760 = 0xB2;
        /// <summary>Indirizzo CI-V di fabbrica dell'IC-7300.</summary>
        public const byte Ic7300 = 0x94;
        /// <summary>Indirizzo CI-V di fabbrica dell'IC-705.</summary>
        public const byte Ic705 = 0xA4;
        /// <summary>IC-905: indirizzo CI-V ACh (frequenze di 6 byte da 5,85 GHz in su, banda dei 10 GHz).</summary>
        public const byte Ic905 = 0xAC;
        /// <summary>IC-9700: indirizzo CI-V A2h (2 m, 70 cm, 23 cm).</summary>
        public const byte Ic9700 = 0xA2;

        /// <summary>Il modello dall'indirizzo CI-V di fabbrica; un indirizzo cambiato dall'utente lascia il nome com'era.</summary>
        public static string ModelName(byte addr, string fallback) => addr switch { Ic7610 => "IC-7610", Ic7760 => "IC-7760", Ic7300 => "IC-7300", Ic705 => "IC-705", Ic905 => "IC-905", Ic9700 => "IC-9700", _ => fallback };

        public static byte[] Frame(byte to, byte cmd, params byte[] data)
        {
            var b = new byte[6 + data.Length];
            b[0] = Preamble; b[1] = Preamble; b[2] = to; b[3] = Pc; b[4] = cmd;
            Array.Copy(data, 0, b, 5, data.Length);
            b[^1] = End;
            return b;
        }

        /// <summary>Per la presa [USB 2] (IQ) ogni comando va completato con FF fino a un multiplo di 4 byte.</summary>
        public static byte[] Pad4(byte[] frame)
        {
            int n = (frame.Length + 3) / 4 * 4;
            if (n == frame.Length) return frame;
            var b = new byte[n];
            Array.Copy(frame, b, frame.Length);
            for (int i = frame.Length; i < n; i++) b[i] = 0xFF;
            return b;
        }

        /// <summary>Frequenza in Hz → 5 byte BCD (prima i 10/1 Hz).</summary>
        public static byte[] FreqBcd(long hz) => FreqBcd(hz, 5);

        /// <summary>Frequenza in Hz → n byte BCD (IC-905 sui 10 GHz: 6 byte).</summary>
        public static byte[] FreqBcd(long hz, int n)
        {
            hz = Math.Clamp(hz, 0, n >= 6 ? 999_999_999_999L : 9_999_999_999L);
            var b = new byte[n];
            for (int i = 0; i < n; i++)
            {
                int lo = (int)(hz % 10); hz /= 10;
                int hi = (int)(hz % 10); hz /= 10;
                b[i] = (byte)(hi << 4 | lo);
            }
            return b;
        }

        public static long BcdFreq(ReadOnlySpan<byte> b)
        {
            long hz = 0, mul = 1;
            for (int i = 0; i < b.Length; i++)
            {
                int lo = b[i] & 0x0F, hi = b[i] >> 4;
                if (lo > 9 || hi > 9) return -1;
                hz += lo * mul; mul *= 10;
                hz += hi * mul; mul *= 10;
            }
            return hz;
        }

        /// <summary>Numero 0…9999 → 2 byte BCD con la cifra più significativa per prima (livelli, velocità, pitch).</summary>
        public static byte[] Level(int v)
        {
            v = Math.Clamp(v, 0, 9999);
            return new[] { (byte)((v / 1000) << 4 | (v / 100 % 10)), (byte)((v / 10 % 10) << 4 | (v % 10)) };
        }

        public static int LevelValue(ReadOnlySpan<byte> b)
        {
            int v = 0;
            foreach (byte x in b)
            {
                int hi = x >> 4, lo = x & 0x0F;
                if (hi > 9 || lo > 9) return -1;
                v = v * 100 + hi * 10 + lo;
            }
            return v;
        }

        /// <summary>Velocità del keyer (comando 14 0C): 0000…0255 = 6…48 WPM.</summary>
        public static int WpmToLevel(int wpm) => (int)Math.Round((Math.Clamp(wpm, 6, 48) - 6) * 255.0 / 42.0);
        public static int LevelToWpm(int level) => (int)Math.Round(6 + Math.Clamp(level, 0, 255) * 42.0 / 255.0);
        /// <summary>Pitch CW (comando 14 09): 0000…0255 = 300…900 Hz.</summary>
        public static int LevelToPitch(int level) => (int)Math.Round((300 + Math.Clamp(level, 0, 255) * 600.0 / 255.0) / 5) * 5;

        /// <summary>Modo Icom (comandi 01/04/06) → nome come in TCI.</summary>
        public static string ModeName(byte m) => m switch
        {
            0x00 => "lsb", 0x01 => "usb", 0x02 => "am", 0x03 => "cw", 0x04 => "rtty", 0x05 => "fm", 0x07 => "cwr", 0x08 => "rttyr", 0x12 => "psk", 0x13 => "pskr",
            _ => "",
        };

        public static byte ModeCode(string name) => (name ?? "").Trim().ToLowerInvariant() switch
        {
            "lsb" => 0x00, "usb" => 0x01, "am" => 0x02, "cwr" or "cwl" or "cw-r" => 0x07, "rtty" => 0x04, "fm" => 0x05, "digl" => 0x00, "digu" => 0x01,
            _ => 0x03,
        };

        /// <summary>
        /// Testo per il comando 17 (messaggio CW): maiuscolo, solo i caratteri che la radio conosce; le abbreviazioni unite
        /// del TCI («|SK|») diventano «^SK». Al massimo 30 caratteri per comando: si divide il testo in pezzi.
        /// </summary>
        public static List<string> CwChunks(string text, int max = 30)
        {
            var sb = new StringBuilder();
            string t = (text ?? "").ToUpperInvariant().Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
            for (int i = 0; i < t.Length; i++)
            {
                char c = t[i];
                if (c == '|')
                {
                    int j = t.IndexOf('|', i + 1);
                    if (j == i + 3) { sb.Append('^').Append(t, i + 1, 2); i = j; continue; }
                    continue;
                }
                if ((c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || " /?.-,:'()=+\"@".IndexOf(c) >= 0) sb.Append(c);
            }
            var parts = new List<string>();
            string s = sb.ToString();
            int p = 0;
            while (p < s.Length)
            {
                int n = Math.Min(max, s.Length - p);
                // non spezzare «^AR»
                if (p + n < s.Length)
                {
                    int caret = s.LastIndexOf('^', p + n - 1, n);
                    if (caret >= 0 && caret > p + n - 3) n = caret - p;
                    if (n <= 0) n = Math.Min(max, s.Length - p);
                }
                parts.Add(s.Substring(p, n));
                p += n;
            }
            return parts;
        }

        /// <summary>Separa le trame CI-V da un flusso di byte (seriale o USB): restituisce quelle complete e tiene il resto.</summary>
        public sealed class Parser
        {
            private readonly List<byte> _buf = new();

            public IEnumerable<CivFrame> Feed(ReadOnlySpan<byte> data)
            {
                foreach (byte b in data) _buf.Add(b);
                var res = new List<CivFrame>();
                while (true)
                {
                    int start = -1;
                    for (int i = 0; i + 1 < _buf.Count; i++) if (_buf[i] == Preamble && _buf[i + 1] == Preamble) { start = i; break; }
                    if (start < 0) { if (_buf.Count > 0 && _buf[^1] != Preamble) _buf.Clear(); else if (_buf.Count > 1) _buf.RemoveRange(0, _buf.Count - 1); break; }
                    if (start > 0) _buf.RemoveRange(0, start);
                    // salta FE in più (alcune radio ne mandano tre)
                    int k = 2;
                    while (k < _buf.Count && _buf[k] == Preamble) k++;
                    int end = _buf.IndexOf(End, k);
                    if (end < 0) { if (_buf.Count > 256) _buf.Clear(); break; }
                    if (end - k >= 3)
                    {
                        var d = new byte[end - k - 3];
                        for (int i = 0; i < d.Length; i++) d[i] = _buf[k + 3 + i];
                        res.Add(new CivFrame(_buf[k], _buf[k + 1], _buf[k + 2], d));
                    }
                    _buf.RemoveRange(0, end + 1);
                }
                return res;
            }
        }
    }
}
