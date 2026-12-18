// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Buffers.Binary;
using System.Text;

namespace HfSunSdr.Flex
{
    /// <summary>Un pacchetto VITA-49 dei FlexRadio: identificativo del flusso, codice di classe e dati.</summary>
    public readonly record struct VitaPacket(uint StreamId, ushort ClassCode, int PayloadOffset, int PayloadLength);

    /// <summary>
    /// Pacchetti VITA-49 dei FlexRadio (UDP). Intestazione big-endian: parola 0 (tipo, bit C della classe,
    /// bit T della coda, TSI, TSF, contatore, lunghezza in parole), identificativo del flusso, due parole di classe
    /// (OUI 0x001C2D e codice di classe nelle 16 cifre basse), poi i timestamp; di solito 28 byte in tutto.
    /// </summary>
    public static class Vita49
    {
        /// <summary>Audio DAX: float32 big-endian stereo a 24 kHz.</summary>
        public const ushort DaxAudio = 0x03E3;
        /// <summary>Audio DAX a banda ridotta: int16 big-endian mono.</summary>
        public const ushort DaxAudioReduced = 0x0123;
        /// <summary>DAX IQ a 24, 48, 96 e 192 kHz: float32 little-endian, I e Q alternati.</summary>
        public const ushort Iq24 = 0x02E3, Iq48 = 0x02E4, Iq96 = 0x02E5, Iq192 = 0x02E6;
        /// <summary>Pacchetto di discovery (testo «chiave=valore» mandato in broadcast sulla porta 4992).</summary>
        public const ushort Discovery = 0xFFFF;

        public static int IqRate(ushort classCode) => classCode switch
        {
            Iq24 => 24000, Iq48 => 48000, Iq96 => 96000, Iq192 => 192000, _ => 0
        };

        /// <summary>Legge l'intestazione; false se il pacchetto non è VITA-49 o è troncato.</summary>
        public static bool TryParse(ReadOnlySpan<byte> d, out VitaPacket p)
        {
            p = default;
            if (d.Length < 8) return false;
            uint w0 = BinaryPrimitives.ReadUInt32BigEndian(d);
            int type = (int)(w0 >> 28);
            bool hasClass = (w0 & 0x08000000u) != 0;
            bool hasTrailer = (w0 & 0x04000000u) != 0;
            int tsi = (int)((w0 >> 22) & 3), tsf = (int)((w0 >> 20) & 3);
            int words = (int)(w0 & 0xFFFF);
            int len = Math.Min(d.Length, words > 0 ? words * 4 : d.Length);
            int o = 4;
            uint stream = 0;
            if (type == 1 || type == 3 || type == 4 || type == 5) { stream = BinaryPrimitives.ReadUInt32BigEndian(d[o..]); o += 4; }
            ushort cls = 0;
            if (hasClass)
            {
                if (len < o + 8) return false;
                cls = (ushort)(BinaryPrimitives.ReadUInt32BigEndian(d[(o + 4)..]) & 0xFFFF);
                o += 8;
            }
            if (tsi != 0) o += 4;
            if (tsf != 0) o += 8;
            int end = len - (hasTrailer ? 4 : 0);
            if (end < o) return false;
            p = new VitaPacket(stream, cls, o, end - o);
            return true;
        }

        /// <summary>Audio DAX in mono (canale sinistro); restituisce i campioni scritti in <paramref name="mono"/>.</summary>
        public static int DaxToMono(ReadOnlySpan<byte> payload, ushort classCode, ref float[] mono)
        {
            if (classCode == DaxAudio)
            {
                int frames = payload.Length / 8;
                if (mono.Length < frames) mono = new float[frames];
                for (int i = 0; i < frames; i++)
                    mono[i] = BinaryPrimitives.ReadSingleBigEndian(payload[(i * 8)..]);
                return frames;
            }
            if (classCode == DaxAudioReduced)
            {
                int n = payload.Length / 2;
                if (mono.Length < n) mono = new float[n];
                for (int i = 0; i < n; i++) mono[i] = BinaryPrimitives.ReadInt16BigEndian(payload[(i * 2)..]) / 32768f;
                return n;
            }
            return 0;
        }

        /// <summary>DAX IQ: coppie I/Q float32 little-endian; restituisce le coppie.</summary>
        public static int IqToFloats(ReadOnlySpan<byte> payload, ref float[] iq)
        {
            int pairs = payload.Length / 8;
            if (iq.Length < pairs * 2) iq = new float[pairs * 2];
            for (int i = 0; i < pairs * 2; i++) iq[i] = BinaryPrimitives.ReadSingleLittleEndian(payload[(i * 4)..]);
            return pairs;
        }

        /// <summary>Costruisce un pacchetto (test e simulatore): tipo 3 con classe e timestamp, 28 byte d'intestazione.</summary>
        public static byte[] Build(uint streamId, ushort classCode, ReadOnlySpan<byte> payload)
        {
            int padded = (payload.Length + 3) / 4 * 4;
            var d = new byte[28 + padded];
            uint w0 = (3u << 28) | 0x08000000u | (1u << 22) | (1u << 20) | (uint)(d.Length / 4);
            BinaryPrimitives.WriteUInt32BigEndian(d, w0);
            BinaryPrimitives.WriteUInt32BigEndian(d.AsSpan(4), streamId);
            BinaryPrimitives.WriteUInt32BigEndian(d.AsSpan(8), 0x001C2D);
            BinaryPrimitives.WriteUInt32BigEndian(d.AsSpan(12), 0x534C0000u | classCode);
            payload.CopyTo(d.AsSpan(28));
            return d;
        }

        /// <summary>Testo di un pacchetto di discovery (senza intestazione e senza zeri finali).</summary>
        public static string DiscoveryText(ReadOnlySpan<byte> d)
        {
            if (TryParse(d, out var p) && p.ClassCode == Discovery) d = d.Slice(p.PayloadOffset, p.PayloadLength);
            return Encoding.ASCII.GetString(d).Replace('\0', ' ').Trim();
        }
    }
}
