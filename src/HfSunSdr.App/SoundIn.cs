// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace HfSunSdr.App
{
    /// <summary>
    /// Audio di ricezione dalla scheda audio USB della radio («USB Audio CODEC» dell'IC-7300), mono 16 bit a 48 kHz.
    /// Windows: winmm (waveIn), nessuna libreria in più. Linux: arecord (ALSA). Per le prove senza radio:
    /// variabile d'ambiente CWKEY_TEST_AUDIO con un file .wav che viene letto in tempo reale, in ciclo.
    /// </summary>
    public sealed class SoundIn : IDisposable
    {
        public const int Rate = 48000;
        private const int Block = 2400;   // 50 ms
        private readonly CancellationTokenSource _cts = new();
        private Thread? _thread;

        /// <summary>Campioni mono −1…1, quanti.</summary>
        public event Action<float[], int>? Samples;
        public event Action<string>? Log;
        /// <summary>Nome della scheda audio aperta.</summary>
        public string DeviceName { get; private set; } = "";
        /// <summary>Parte del nome da cercare fra le schede audio.</summary>
        public string Match { get; init; } = "CODEC";
        /// <summary>Scheda audio scelta in ⚙ (nome esatto); vuoto = automatica.</summary>
        public string Device { get; init; } = "";

        private static string Norm(string s) => System.Text.RegularExpressions.Regex.Replace(s ?? "", @"\s+", " ").Trim();

        /// <summary>
        /// Quale scheda aprire: quella scelta in ⚙ se c'è; altrimenti prima quella col nome «USB Audio CODEC»
        /// (Windows la chiama anche «USB AUDIO  CODEC», con due spazi), poi la prima con «CODEC» nel nome.
        /// Così un'altra scheda «CODEC» (per esempio microHAM) non passa davanti a quella della radio.
        /// </summary>
        public static int Pick(IList<string> names, string device, string match, out bool chosenMissing)
        {
            chosenMissing = false;
            if (!string.IsNullOrWhiteSpace(device))
            {
                for (int i = 0; i < names.Count; i++) if (string.Equals(Norm(names[i]), Norm(device), StringComparison.OrdinalIgnoreCase)) return i;
                chosenMissing = true;
            }
            for (int i = 0; i < names.Count; i++) if (Norm(names[i]).Contains("USB AUDIO CODEC", StringComparison.OrdinalIgnoreCase)) return i;
            for (int i = 0; i < names.Count; i++) if (names[i].Contains(match, StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }

        public void Start()
        {
            _thread = new Thread(Run) { IsBackground = true, Name = "SoundIn" };
            _thread.Start();
        }

        private void Say(string s) { try { Log?.Invoke(s); } catch { } }

        private void Run()
        {
            var ct = _cts.Token;
            string last = "";
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    string? test = Environment.GetEnvironmentVariable("CWKEY_TEST_AUDIO");
                    if (!string.IsNullOrWhiteSpace(test)) RunWav(test, ct);
                    else if (OperatingSystem.IsWindows()) RunWinMm(ct);
                    else if (OperatingSystem.IsLinux()) RunArecord(ct);
                    else { Say(Lang.T("audio dalla scheda USB della radio non ancora disponibile su questo sistema", "audio from the radio USB sound card not available yet on this system", "el audio de la tarjeta USB de la radio aún no está disponible en este sistema", "l'audio de la carte son USB de la radio n'est pas encore disponible sur ce système", "звук с USB-звуковой карты трансивера пока недоступен в этой системе", "Audio von der USB-Soundkarte des Funkgeräts auf diesem System noch nicht verfügbar")); return; }
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex)
                {
                    if (ex.Message != last) { last = ex.Message; Say(ex.Message); }
                }
                DeviceName = "";
                ct.WaitHandle.WaitOne(3000);
            }
        }

        private void Emit(short[] pcm, int n)
        {
            var f = new float[n];
            for (int i = 0; i < n; i++) f[i] = pcm[i] / 32768f;
            try { Samples?.Invoke(f, n); } catch { }
        }

        // ---------------------------------------------------------------- file .wav per le prove

        private void RunWav(string path, CancellationToken ct)
        {
            var (x, rate) = HfSunSdr.Dsp.WavFile.ReadMono(path);
            if (rate != Rate) throw new Exception($"CWKEY_TEST_AUDIO: {rate} Hz, serve {Rate}");
            DeviceName = "test: " + System.IO.Path.GetFileName(path);
            Say(Lang.T($"audio di prova da {DeviceName}", $"test audio from {DeviceName}", $"audio de prueba de {DeviceName}", $"audio de test de {DeviceName}", $"тестовый звук из {DeviceName}", $"Testaudio von {DeviceName}"));
            var sw = Stopwatch.StartNew();
            long sent = 0;
            int pos = 0;
            while (!ct.IsCancellationRequested)
            {
                long due = sw.ElapsedMilliseconds * Rate / 1000;
                while (sent + Block <= due)
                {
                    var b = new float[Block];
                    for (int i = 0; i < Block; i++) { b[i] = x[pos]; if (++pos >= x.Length) pos = 0; }
                    try { Samples?.Invoke(b, Block); } catch { }
                    sent += Block;
                }
                ct.WaitHandle.WaitOne(20);
            }
        }

        // ---------------------------------------------------------------- Linux: arecord

        private void RunArecord(CancellationToken ct)
        {
            string dev = Environment.GetEnvironmentVariable("CWKEY_ALSA_DEVICE") ?? "plughw:CARD=CODEC,DEV=0";
            var psi = new ProcessStartInfo("arecord", $"-q -D {dev} -f S16_LE -r {Rate} -c 1 -t raw") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
            using var p = Process.Start(psi) ?? throw new Exception("arecord non parte");
            DeviceName = dev;
            Say(Lang.T($"audio della radio da {dev}", $"radio audio from {dev}", $"audio de la radio de {dev}", $"audio de la radio depuis {dev}", $"звук трансивера с {dev}", $"Audio des Funkgeräts von {dev}"));
            var s = p.StandardOutput.BaseStream;
            var buf = new byte[Block * 2];
            var pcm = new short[Block];
            int have = 0;
            using var reg = ct.Register(() => { try { p.Kill(); } catch { } });
            while (!ct.IsCancellationRequested)
            {
                int n = s.Read(buf, have, buf.Length - have);
                if (n <= 0) break;
                have += n;
                if (have < buf.Length) continue;
                Buffer.BlockCopy(buf, 0, pcm, 0, buf.Length);
                Emit(pcm, Block);
                have = 0;
            }
            string err = "";
            try { err = p.StandardError.ReadToEnd().Trim(); } catch { }
            throw new Exception(Lang.T($"scheda audio {dev} non disponibile {err}", $"sound card {dev} not available {err}", $"tarjeta de sonido {dev} no disponible {err}", $"carte son {dev} non disponible {err}", $"звуковая карта {dev} недоступна {err}", $"Soundkarte {dev} nicht verfügbar {err}").Trim());
        }

        // ---------------------------------------------------------------- Windows: winmm waveIn

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct WaveInCaps
        {
            public ushort wMid, wPid;
            public uint vDriverVersion;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string szPname;
            public uint dwFormats;
            public ushort wChannels, wReserved1;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WaveFormatEx
        {
            public ushort wFormatTag, nChannels;
            public uint nSamplesPerSec, nAvgBytesPerSec;
            public ushort nBlockAlign, wBitsPerSample, cbSize;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WaveHdr
        {
            public IntPtr lpData;
            public uint dwBufferLength, dwBytesRecorded;
            public IntPtr dwUser;
            public uint dwFlags, dwLoops;
            public IntPtr lpNext, reserved;
        }

        [DllImport("winmm.dll")] private static extern uint waveInGetNumDevs();
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)] private static extern int waveInGetDevCapsW(IntPtr id, out WaveInCaps caps, uint size);
        [DllImport("winmm.dll")] private static extern int waveInOpen(out IntPtr h, uint id, ref WaveFormatEx fmt, IntPtr cb, IntPtr inst, uint flags);
        [DllImport("winmm.dll")] private static extern int waveInPrepareHeader(IntPtr h, IntPtr hdr, uint size);
        [DllImport("winmm.dll")] private static extern int waveInUnprepareHeader(IntPtr h, IntPtr hdr, uint size);
        [DllImport("winmm.dll")] private static extern int waveInAddBuffer(IntPtr h, IntPtr hdr, uint size);
        [DllImport("winmm.dll")] private static extern int waveInStart(IntPtr h);
        [DllImport("winmm.dll")] private static extern int waveInReset(IntPtr h);
        [DllImport("winmm.dll")] private static extern int waveInClose(IntPtr h);

        private const uint CallbackEvent = 0x00050000, WhdrDone = 1;

        /// <summary>Schede audio di registrazione di Windows (numero e nome).</summary>
        public static List<(uint id, string name)> WindowsDevices()
        {
            var l = new List<(uint, string)>();
            if (!OperatingSystem.IsWindows()) return l;
            uint n = waveInGetNumDevs();
            for (uint i = 0; i < n; i++)
                if (waveInGetDevCapsW((IntPtr)i, out var c, (uint)Marshal.SizeOf<WaveInCaps>()) == 0) l.Add((i, c.szPname ?? ""));
            return l;
        }

        private void RunWinMm(CancellationToken ct)
        {
            var devs = WindowsDevices();
            int idx = Pick(devs.ConvertAll(d => d.name), Device, Match, out bool missing);
            if (missing) Say(Lang.T($"scheda audio «{Device}» scelta in ⚙ non trovata: scelgo da solo", $"sound card \"{Device}\" chosen in ⚙ not found: choosing automatically", $"tarjeta de sonido «{Device}» elegida en ⚙ no encontrada: elijo automáticamente", $"carte son «{Device}» choisie dans ⚙ introuvable : choix automatique", $"звуковая карта «{Device}», выбранная в ⚙, не найдена: выбираю сам", $"in ⚙ gewählte Soundkarte «{Device}» nicht gefunden: wähle automatisch"));
            if (idx < 0)
                throw new Exception(Lang.T($"scheda audio «USB Audio CODEC» della radio non trovata (schede: {string.Join(", ", devs.ConvertAll(d => d.name))})", $"radio \"USB Audio CODEC\" sound card not found (cards: {string.Join(", ", devs.ConvertAll(d => d.name))})", $"tarjeta de sonido «USB Audio CODEC» de la radio no encontrada (tarjetas: {string.Join(", ", devs.ConvertAll(d => d.name))})", $"carte son «USB Audio CODEC» de la radio introuvable (cartes : {string.Join(", ", devs.ConvertAll(d => d.name))})", $"звуковая карта трансивера «USB Audio CODEC» не найдена (карты: {string.Join(", ", devs.ConvertAll(d => d.name))})", $"Soundkarte «USB Audio CODEC» des Funkgeräts nicht gefunden (Karten: {string.Join(", ", devs.ConvertAll(d => d.name))})"));
            var (id, name) = devs[idx];
            var fmt = new WaveFormatEx { wFormatTag = 1, nChannels = 1, nSamplesPerSec = Rate, wBitsPerSample = 16, nBlockAlign = 2, nAvgBytesPerSec = Rate * 2, cbSize = 0 };
            using var ev = new AutoResetEvent(false);
            int r = waveInOpen(out IntPtr h, id, ref fmt, ev.SafeWaitHandle.DangerousGetHandle(), IntPtr.Zero, CallbackEvent);
            if (r != 0) throw new Exception(Lang.T($"non riesco ad aprire la scheda audio «{name}» (errore {r})", $"cannot open the sound card \"{name}\" (error {r})", $"no puedo abrir la tarjeta de sonido «{name}» (error {r})", $"impossible d'ouvrir la carte son «{name}» (erreur {r})", $"не удаётся открыть звуковую карту «{name}» (ошибка {r})", $"Soundkarte «{name}» lässt sich nicht öffnen (Fehler {r})"));
            const int NBuf = 8;
            uint hsz = (uint)Marshal.SizeOf<WaveHdr>();
            var hdrs = new IntPtr[NBuf];
            var data = new IntPtr[NBuf];
            try
            {
                for (int i = 0; i < NBuf; i++)
                {
                    data[i] = Marshal.AllocHGlobal(Block * 2);
                    hdrs[i] = Marshal.AllocHGlobal((int)hsz);
                    Marshal.StructureToPtr(new WaveHdr { lpData = data[i], dwBufferLength = Block * 2 }, hdrs[i], false);
                    waveInPrepareHeader(h, hdrs[i], hsz);
                    waveInAddBuffer(h, hdrs[i], hsz);
                }
                if (waveInStart(h) != 0) throw new Exception(Lang.T($"la scheda audio «{name}» non parte", $"the sound card \"{name}\" does not start", $"la tarjeta de sonido «{name}» no arranca", $"la carte son «{name}» ne démarre pas", $"звуковая карта «{name}» не запускается", $"Soundkarte «{name}» startet nicht"));
                DeviceName = name;
                Say(Lang.T($"schede audio: {string.Join(", ", devs.ConvertAll(d => d.name))}", $"sound cards: {string.Join(", ", devs.ConvertAll(d => d.name))}", $"tarjetas de sonido: {string.Join(", ", devs.ConvertAll(d => d.name))}", $"cartes son : {string.Join(", ", devs.ConvertAll(d => d.name))}", $"звуковые карты: {string.Join(", ", devs.ConvertAll(d => d.name))}", $"Soundkarten: {string.Join(", ", devs.ConvertAll(d => d.name))}"));
                Say(Lang.T($"audio della radio da «{name}» (48 kHz)", $"radio audio from \"{name}\" (48 kHz)", $"audio de la radio de «{name}» (48 kHz)", $"audio de la radio depuis «{name}» (48 kHz)", $"звук трансивера с «{name}» (48 кГц)", $"Audio des Funkgeräts von «{name}» (48 kHz)"));
                var pcm = new short[Block];
                int next = 0;
                var lastData = DateTime.UtcNow;
                while (!ct.IsCancellationRequested)
                {
                    ev.WaitOne(200);
                    while (true)
                    {
                        var hd = Marshal.PtrToStructure<WaveHdr>(hdrs[next]);
                        if ((hd.dwFlags & WhdrDone) == 0) break;
                        int n = (int)hd.dwBytesRecorded / 2;
                        if (n > 0) { Marshal.Copy(data[next], pcm, 0, n); Emit(pcm, n); lastData = DateTime.UtcNow; }
                        waveInUnprepareHeader(h, hdrs[next], hsz);
                        Marshal.StructureToPtr(new WaveHdr { lpData = data[next], dwBufferLength = Block * 2 }, hdrs[next], false);
                        waveInPrepareHeader(h, hdrs[next], hsz);
                        waveInAddBuffer(h, hdrs[next], hsz);
                        next = (next + 1) % NBuf;
                    }
                    if ((DateTime.UtcNow - lastData).TotalSeconds > 5) throw new Exception(Lang.T($"la scheda audio «{name}» non manda più audio", $"the sound card \"{name}\" stopped sending audio", $"la tarjeta de sonido «{name}» ha dejado de enviar audio", $"la carte son «{name}» n'envoie plus d'audio", $"звуковая карта «{name}» перестала передавать звук", $"Soundkarte «{name}» sendet kein Audio mehr"));
                }
            }
            finally
            {
                waveInReset(h);
                for (int i = 0; i < NBuf; i++) if (hdrs[i] != IntPtr.Zero) waveInUnprepareHeader(h, hdrs[i], hsz);
                waveInClose(h);
                for (int i = 0; i < NBuf; i++) { if (hdrs[i] != IntPtr.Zero) Marshal.FreeHGlobal(hdrs[i]); if (data[i] != IntPtr.Zero) Marshal.FreeHGlobal(data[i]); }
            }
        }

        public void Dispose()
        {
            _cts.Cancel();
            try { _thread?.Join(1500); } catch { }
        }
    }
}
