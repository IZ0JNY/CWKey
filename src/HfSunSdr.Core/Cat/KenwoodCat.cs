// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Globalization;
using System.Text;

namespace HfSunSdr.Cat
{
    /// <summary>Stato della radio visto dal CAT (di solito il client TCI) e i comandi che il CAT può dare.</summary>
    public interface ICatRig
    {
        long FreqA { get; }
        long FreqB { get; }
        /// <summary>Modo TCI in minuscolo (usb, lsb, cw, am, nfm, digu…).</summary>
        string Modulation { get; }
        bool Trx { get; }
        bool Split { get; }
        int CwSpeed { get; }
        /// <summary>Segnale in dBm (NaN se non noto).</summary>
        float RxDbm { get; }
        void SetFreqA(long hz);
        void SetFreqB(long hz);
        void SetModulation(string tciMode);
        void SetTrx(bool tx);
        void SetSplit(bool on);
        void SetCwSpeed(int wpm);
        void SendCw(string text);
    }

    /// <summary>
    /// Emulazione del protocollo CAT Kenwood (TS-2000 / TS-590, comandi «XX…;» in ASCII) sopra lo stato
    /// della radio: serve ad amplificatori, accordatori e programmi che parlano Kenwood su una porta seriale.
    /// Non tocca la porta: riceve i byte con <see cref="Feed"/> e restituisce le risposte da scrivere.
    /// </summary>
    public sealed class KenwoodCat
    {
        private readonly ICatRig _rig;
        private readonly StringBuilder _buf = new();

        public KenwoodCat(ICatRig rig) { _rig = rig; }

        /// <summary>Identità restituita a «ID;»: 019 TS-2000 (predefinito), 020 TS-480, 021 TS-590S, 023 TS-590SG.</summary>
        public string Id { get; set; } = "019";
        /// <summary>Informazione automatica (AI0 spenta, AI2 accesa): accesa, si manda IF; a ogni cambio.</summary>
        public int AutoInfo { get; set; }
        /// <summary>Comandi ricevuti da quando è aperto (per la barra di stato).</summary>
        public long Received { get; private set; }

        /// <summary>Byte arrivati dalla porta: risposte (anche vuote) per i comandi completi.</summary>
        public string Feed(string data)
        {
            var reply = new StringBuilder();
            foreach (char c in data)
            {
                if (c == ';')
                {
                    string cmd = _buf.ToString().Trim();
                    _buf.Clear();
                    if (cmd.Length > 0) { Received++; reply.Append(Process(cmd)); }
                }
                else if (c is '\r' or '\n' or '\0') { }
                else if (_buf.Length < 128) _buf.Append(c);
                else _buf.Clear();
            }
            return reply.ToString();
        }

        /// <summary>Un comando senza «;» finale; risposta con «;» o stringa vuota se il comando non ne vuole.</summary>
        public string Process(string cmd)
        {
            if (cmd.Length < 2) return "?;";
            string name = cmd.Substring(0, 2).ToUpperInvariant();
            string arg = cmd.Substring(2);
            bool query = arg.Length == 0;
            switch (name)
            {
                case "FA":
                    if (query) return "FA" + F11(_rig.FreqA) + ";";
                    if (TryLong(arg, out long fa) && fa > 0) _rig.SetFreqA(fa); else return "?;";
                    return "";
                case "FB":
                    if (query) return "FB" + F11(_rig.FreqB) + ";";
                    if (TryLong(arg, out long fb) && fb > 0) _rig.SetFreqB(fb); else return "?;";
                    return "";
                case "IF":
                    return query ? Info() : "?;";
                case "MD":
                    if (query) return "MD" + ModeDigit(_rig.Modulation) + ";";
                    string? m = TciMode(arg[0]);
                    if (m == null) return "?;";
                    _rig.SetModulation(m);
                    return "";
                case "TX":
                    _rig.SetTrx(true);
                    return "";
                case "RX":
                    _rig.SetTrx(false);
                    return "";
                case "TQ":
                    return "TQ" + (_rig.Trx ? "1" : "0") + ";";
                case "ID":
                    return "ID" + Id + ";";
                case "PS":
                    return query ? "PS1;" : "";
                case "AI":
                    if (query) return "AI" + AutoInfo.ToString(CultureInfo.InvariantCulture) + ";";
                    if (arg[0] is >= '0' and <= '4') AutoInfo = arg[0] - '0'; else return "?;";
                    return "";
                case "FR":
                    if (query) return "FR0;";
                    return "";
                case "FT":
                    if (query) return "FT" + (_rig.Split ? "1" : "0") + ";";
                    if (arg[0] is '0' or '1') _rig.SetSplit(arg[0] == '1'); else return "?;";
                    return "";
                case "SP":
                    if (query) return "SP" + (_rig.Split ? "1" : "0") + ";";
                    if (arg[0] is '0' or '1') _rig.SetSplit(arg[0] == '1');
                    return "";
                case "KS":
                    if (query) return "KS" + Math.Clamp(_rig.CwSpeed, 0, 999).ToString("D3", CultureInfo.InvariantCulture) + ";";
                    if (TryLong(arg, out long wpm)) _rig.SetCwSpeed((int)Math.Clamp(wpm, 4, 60)); else return "?;";
                    return "";
                case "KY":
                    if (query) return "KY0;"; // c'è posto nel buffer
                    // «KY testo;» (TS-590: uno spazio e 24 caratteri); «KY0;» ferma: non si trasmette
                    if (arg.Trim() == "0" || arg.Trim().Length == 0) return "";
                    _rig.SendCw(arg.Trim());
                    return "";
                case "SM":
                    return "SM0" + SMeter(_rig.RxDbm).ToString("D4", CultureInfo.InvariantCulture) + ";";
                case "RT":
                case "XT":
                case "RC":
                    return query ? name + "0;" : "";
                case "VX":
                case "BY":
                    return query ? name + "0;" : "";
                case "FW":
                    return query ? "FW0000;" : "";
                case "AN":
                    return query ? "AN1;" : "";
            }
            return "?;";
        }

        /// <summary>Frequenza su cui si trasmette: VFO B con lo split acceso (anche l'XIT di CWKey è uno split), altrimenti VFO A.</summary>
        public long TxFreq => _rig.Split && _rig.FreqB > 0 ? _rig.FreqB : _rig.FreqA;

        /// <summary>Risposta a «IF;» del TS-2000 (38 caratteri con il «;»).</summary>
        public string Info()
        {
            var sb = new StringBuilder("IF", 40);
            // P1: la frequenza di TRASMISSIONE, quella che serve all'ampli (Ivan): con split o XIT è il VFO B
            sb.Append(F11(TxFreq));
            sb.Append("     ");                     // P2 passo
            sb.Append("+0000");                     // P3 RIT/XIT
            sb.Append('0').Append('0');             // P4 RIT, P5 XIT
            sb.Append('0').Append("00");            // P6 banco, P7 memoria
            sb.Append(_rig.Trx ? '1' : '0');        // P8 TX
            sb.Append(ModeDigit(_rig.Modulation));  // P9 modo
            sb.Append('0');                         // P10 VFO A
            sb.Append('0');                         // P11 scansione
            sb.Append(_rig.Split ? '1' : '0');      // P12 split
            sb.Append('0').Append("00").Append('0'); // P13 tono, P14 numero, P15
            sb.Append(';');
            return sb.ToString();
        }

        private static string F11(long hz) => Math.Clamp(hz, 0, 99_999_999_999).ToString("D11", CultureInfo.InvariantCulture);

        /// <summary>Modo Kenwood: 1 LSB, 2 USB, 3 CW, 4 FM, 5 AM, 6 FSK, 7 CW-R, 9 FSK-R.</summary>
        public static char ModeDigit(string tci) => (tci ?? "").ToLowerInvariant() switch
        {
            "lsb" => '1',
            "usb" => '2',
            "cw" or "cwu" => '3',
            "cwl" or "cwr" => '7',
            "fm" or "nfm" or "wfm" => '4',
            "am" or "sam" or "dsb" or "drm" => '5',
            "digu" => '2',
            "digl" => '1',
            _ => '2',
        };

        public static string? TciMode(char k) => k switch
        {
            '1' => "lsb",
            '2' => "usb",
            '3' or '7' => "cw",
            '4' => "nfm",
            '5' => "am",
            '6' => "digu",
            '9' => "digl",
            _ => null,
        };

        /// <summary>S-meter Kenwood 0..30: 0..15 fino a S9 (-73 dBm), poi fino a S9+60.</summary>
        public static int SMeter(float dbm)
        {
            if (float.IsNaN(dbm)) return 0;
            double v = dbm <= -73 ? (dbm + 127) / 54.0 * 15 : 15 + (dbm + 73) / 60.0 * 15;
            return (int)Math.Clamp(Math.Round(v), 0, 30);
        }

        private static bool TryLong(string s, out long v) => long.TryParse(s.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out v);
    }
}
