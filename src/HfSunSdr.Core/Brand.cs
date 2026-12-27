// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

namespace HfSunSdr
{
    /// <summary>
    /// Nome dell'edizione: CWKey (normale, prima si chiamava SunKey) o SunKeyMB1 (per il PC interno dell'Expert Electronics MB1),
    /// scelto alla compilazione con «-p:Edition=MB1». Tutto ciò che porta il nome del programma passa da qui.
    /// </summary>
    public static class Brand
    {
#if MB1
        /// <summary>Dalla 0.7 si chiama CWKeyMB1 (prima SunKeyMB1); impostazioni e installazione restano dov'erano.</summary>
        public const string Name = "CWKeyMB1";
        public const bool IsMB1 = true;
        /// <summary>Le release di SunKeyMB1 hanno tag «mb1-v0.5.6», così non si mescolano a quelle di SunKey.</summary>
        public const string TagPrefix = "mb1-v";
        /// <summary>Impostazioni in %APPDATA%: cartella propria, SunKey e SunKeyMB1 possono stare sullo stesso PC.</summary>
        public const string SettingsFolder = "SunKeyMB1";
        public const string AdiFile = "cwkeymb1.adi";
        /// <summary>Il log delle versioni con il vecchio nome: se c'è si continua a usare quello.</summary>
        public const string OldAdiPath = "SunKeyMB1/sunkeymb1.adi";
#elif EESDR
        /// <summary>CWK for EESDR (dalla 1.3): solo le radio Expert Electronics (SunSDR via TCI e SunSDR MB1).
        /// Stesse impostazioni, stesso log e stessa cartella Documenti di CWKey: chi viene dalla 1.2 ritrova tutto.</summary>
        public const string Name = "CWK for EESDR";
        public const bool IsMB1 = false;
        public const string TagPrefix = "eesdr-v";
        public const string SettingsFolder = "HF-Sun-SDR";
        public const string AdiFile = "cwkey.adi";
        public const string OldAdiPath = "SunKey/sunkey.adi";
        /// <summary>Nome senza spazi per file, cartelle e intestazioni (CWK-EESDR-1.3-Setup.exe).</summary>
        public const string FileName = "CWK-EESDR";
        public const string DocsFolder = "CWKey";
        public const bool IsSideEdition = true;
        /// <summary>Elenco delle radio ridotto ai SunSDR (prime due voci di AppSettings.RadioKeys).</summary>
        public const bool OnlyExpertSdr = true;
#elif ICOM
        public const string Name = "CWK for ICOM";
        public const bool IsMB1 = false;
        public const string TagPrefix = "icom-v";
        public const string SettingsFolder = "HF-Sun-SDR";
        public const string AdiFile = "cwkey.adi";
        public const string OldAdiPath = "SunKey/sunkey.adi";
        public const string FileName = "CWK-ICOM";
        public const string DocsFolder = "CWKey";
        public const bool IsSideEdition = true;
        public const bool OnlyExpertSdr = false;
#elif FLEX
        /// <summary>CWK for Flex (dalla 1.4): solo FlexRadio (API SmartSDR). Stesse impostazioni e stesso log di CWKey.</summary>
        public const string Name = "CWK for Flex";
        public const bool IsMB1 = false;
        public const string TagPrefix = "flex-v";
        public const string SettingsFolder = "HF-Sun-SDR";
        public const string AdiFile = "cwkey.adi";
        public const string OldAdiPath = "SunKey/sunkey.adi";
        public const string FileName = "CWK-Flex";
        public const string DocsFolder = "CWKey";
        public const bool IsSideEdition = true;
        public const bool OnlyExpertSdr = false;
#elif YAESU
        /// <summary>CWK for Yaesu (Yaesu edition di CWK PRO 1.4, Daniel DA6NEL): solo Yaesu via CAT USB (FTDX10, FTDX101, FT-710…).
        /// Stesse impostazioni e stesso log di CWKey.</summary>
        public const string Name = "CWK for Yaesu";
        public const bool IsMB1 = false;
        public const string TagPrefix = "yaesu-v";
        public const string SettingsFolder = "HF-Sun-SDR";
        public const string AdiFile = "cwkey.adi";
        public const string OldAdiPath = "SunKey/sunkey.adi";
        public const string FileName = "CWK-Yaesu";
        public const string DocsFolder = "CWKey";
        public const bool IsSideEdition = true;
        public const bool OnlyExpertSdr = false;
#elif RSP1A
        /// <summary>CWK for RSP1A: skimmer e decodifica dall'IQ di un ricevitore SDRplay RSP1A, da solo (solo ricezione)
        /// o insieme a una Yaesu via CAT. Impostazioni proprie, log di CWKey.</summary>
        public const string Name = "CWK for RSP1A";
        public const bool IsMB1 = false;
        public const string TagPrefix = "rsp1a-v";
        public const string SettingsFolder = "CWK-RSP1A";
        public const string AdiFile = "cwkey.adi";
        public const string OldAdiPath = "SunKey/sunkey.adi";
        public const string FileName = "CWK-RSP1A";
        public const string DocsFolder = "CWKey";
        public const bool IsSideEdition = true;
        public const bool OnlyExpertSdr = false;
#else
        public const string Name = "CWKey";
        public const bool IsMB1 = false;
        public const string TagPrefix = "v";
        /// <summary>Stessa cartella delle impostazioni di SunKey: chi aggiorna ritrova tutto.</summary>
        public const string SettingsFolder = "HF-Sun-SDR";
        public const string AdiFile = "cwkey.adi";
        public const string OldAdiPath = "SunKey/sunkey.adi";
#endif
#if !EESDR && !ICOM && !FLEX && !YAESU && !RSP1A
        public const string FileName = Name;
        /// <summary>Cartella in Documenti (registrazioni, log ADIF, MASTER.SCP scaricato).</summary>
        public const string DocsFolder = Name;
        /// <summary>Edizione con release proprie (tag con prefisso), che non sono la «latest» del repository.</summary>
        public const bool IsSideEdition = IsMB1;
        public const bool OnlyExpertSdr = false;
#endif

        /// <summary>
        /// Nuovo motore di decodifica del Core (dalla 1.3, acceso in tutte le versioni: Ivan, 2026-12-10): nominativi riletti
        /// con il database, ripetizioni sommate, pulizia del QRN, segnali letti solo da DeepCW nell'elenco dello skimmer.
        /// OLD_ENGINE solo per le prove di confronto.
        /// </summary>
#if OLD_ENGINE
        public const bool NewEngine = false;
#else
        public const bool NewEngine = true;
#endif

        /// <summary>La radio scelta nelle impostazioni è un FlexRadio (API SmartSDR) invece di un SunSDR (TCI).</summary>
        public static volatile bool Flex;
#if ICOM
        public const bool OnlyIcom = true;
#else
        public const bool OnlyIcom = false;
#endif
#if FLEX
        public const bool OnlyFlex = true;
#else
        public const bool OnlyFlex = false;
#endif
#if YAESU
        public const bool OnlyYaesu = true;
#else
        public const bool OnlyYaesu = false;
#endif

#if RSP1A
        public const bool OnlyRsp = true;
#else
        public const bool OnlyRsp = false;
#endif
        /// <summary>L'RSP1A lavora da solo, senza una radio via CAT: si riceve soltanto.</summary>
        public static volatile bool RspAlone;

        /// <summary>Il programma della radio su cui vanno gli spot: ExpertSDR3 o SmartSDR.</summary>
        /// <summary>La radio scelta è un Icom IC-7610 / IC-7760 (CI-V e IQ via USB).</summary>
        public static volatile bool Icom;
        /// <summary>La radio scelta è una Yaesu FTDX10 (CAT e audio sul cavo USB).</summary>
        public static volatile bool Yaesu;
        /// <summary>Il modello Yaesu letto dalla risposta a «ID;» (FTDX101MP, FT-710…); vuoto finché non è collegata.</summary>
        public static volatile string YaesuModel = "";
        /// <summary>Yaesu FT-991A collegata via Hamlib rigctld invece che col CAT diretto (DA6NEL).</summary>
        public static volatile bool Rigctld;
        /// <summary>La radio scelta è collegata via TCI a Thetis (Hermes Lite 2, ANAN, Red Pitaya).</summary>
        public static volatile bool Thetis;
        /// <summary>La radio scelta è collegata via TCI a un altro programma (deskHPSDR, piHPSDR, Quisk…).</summary>
        public static volatile bool OtherTci;
        public static string RadioApp => RspAlone ? "RSP1A" : Flex ? "SmartSDR" : Icom ? "Icom" : Yaesu ? (YaesuModel.Length > 0 ? YaesuModel : "Yaesu") : Thetis ? "Thetis" : OtherTci ? Lang.T("il programma TCI", "the TCI program", "el programa TCI", "le programme TCI", "программа TCI", "das TCI-Programm") : "ExpertSDR3";
        /// <summary>Testi con «CWKey» scritto dentro: nelle altre edizioni diventa il loro nome (CWK for EESDR).</summary>
        public static string N(string s) => Name == "CWKey" ? s : s.Replace("CWKey", Name);
        /// <summary>«sviluppato da …» sotto il nome e nel titolo: dalla 1.3 (CWK for EESDR) Ivan IZ0JNY e Yasu JI0VIF.</summary>
        public static string DevelopedBy => OnlyExpertSdr || OnlyIcom || OnlyFlex
            ? Lang.T("sviluppato da Ivan IZ0JNY e Yasu JI0VIF", "developed by Ivan IZ0JNY and Yasu JI0VIF", "desarrollado por Ivan IZ0JNY y Yasu JI0VIF", "développé par Ivan IZ0JNY et Yasu JI0VIF", "разработчики Ivan IZ0JNY и Yasu JI0VIF", "entwickelt von Ivan IZ0JNY und Yasu JI0VIF")
            : OnlyYaesu ? Lang.T("sviluppato da IZ0JNY · Yaesu edition DA6NEL", "developed by IZ0JNY · Yaesu edition DA6NEL", "desarrollado por IZ0JNY · Yaesu edition DA6NEL", "développé par IZ0JNY · Yaesu edition DA6NEL", "разработчик IZ0JNY · Yaesu edition DA6NEL", "entwickelt von IZ0JNY · Yaesu-Edition DA6NEL")
            : Lang.T("sviluppato da IZ0JNY", "developed by IZ0JNY", "desarrollado por IZ0JNY", "développé par IZ0JNY", "разработчик IZ0JNY", "entwickelt von IZ0JNY");
        /// <summary>Il collegamento con la radio: TCI o l'API di SmartSDR.</summary>
        public static string Link => RspAlone ? "SDRplay" : Flex ? "SmartSDR" : Icom ? "CI-V" : Yaesu ? (Rigctld ? "rigctld" : "CAT") : "TCI";
    }
}
