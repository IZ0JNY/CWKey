// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Threading.Tasks;

namespace HfSunSdr.Rig
{
    /// <summary>
    /// La radio vista dal programma: frequenza, modo, TX, keyer CW, audio di ricezione e flusso IQ.
    /// Con un SunSDR si usa il TCI di ExpertSDR3 (<see cref="Tci.TciClient"/>),
    /// con un FlexRadio l'API SmartSDR dei FlexRadio serie 6000 e 8000 (<see cref="Flex.FlexClient"/>).
    /// </summary>
    public interface IRadio : IDisposable
    {
        /// <summary>Righe di registro (collegamento, errori).</summary>
        event Action<string>? Log;
        event Action? StateChanged;
        /// <summary>Audio ricevuto: campioni mono -1..1, quanti, frequenza di campionamento.</summary>
        event Action<float[], int, int>? RxAudio;
        /// <summary>Flusso IQ: campioni I/Q alternati, coppie, frequenza di campionamento, centro in Hz.</summary>
        event Action<float[], int, int, long>? IqData;
        /// <summary>Carattere appena trasmesso dal keyer della radio.</summary>
        event Action<string>? CwMonitor;
        /// <summary>La coda del testo CW si è svuotata.</summary>
        event Action? CwQueueEmpty;

        /// <summary>Nome del collegamento per i messaggi: «TCI» o «SmartSDR».</summary>
        string LinkName { get; }
        string Endpoint { get; }
        string Status { get; }
        bool Connected { get; }
        bool Ready { get; }
        string Device { get; }
        long FreqA { get; }
        /// <summary>Frequenza di trasmissione in split.</summary>
        long FreqB { get; }
        /// <summary>Modo in minuscolo (cw, usb, lsb…).</summary>
        string Modulation { get; }
        bool Trx { get; }
        bool Split { get; }
        bool Xit { get; }
        bool IsCw { get; }
        bool IsCwLower { get; }
        int CwMacrosSpeed { get; }
        int CwMacrosDelay { get; }
        /// <summary>Pitch CW dichiarato dalla radio in Hz (0 = la radio non lo dice).</summary>
        int CwPitchHz { get; }
        bool RxFilterKnown { get; }
        int RxFilterLo { get; }
        int RxFilterHi { get; }
        /// <summary>Livello del segnale in dBm (NaN se non noto).</summary>
        float RxDbm { get; }

        void Start();
        Task<bool> SetFreqAAsync(long hz);
        Task<bool> SetFreqBAsync(long hz);
        Task<bool> SetSplitAsync(bool on);
        Task<bool> SetXitAsync(bool on, int hz);
        Task<bool> SetModulationAsync(string mode);
        Task<bool> SetTrxAsync(bool tx);
        Task<bool> SetCwMacrosSpeedAsync(int wpm);
        Task<bool> SetCwMacrosDelayAsync(int ms);
        Task<bool> SendCwAsync(string text);
        Task<bool> StopCwAsync();
        Task<bool> SpotAsync(string call, long hz, uint argb = 0xFF22A447, string text = "");
        Task<bool> SpotDeleteAsync(string call);
        Task StartIqAsync(int rate);
        Task<bool> StopIqAsync();
    }
}
