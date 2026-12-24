// SPDX-License-Identifier: GPL-3.0-or-later
// Collegamento in rete alle radio Icom. Protocollo UDP secondo wfview (https://gitlab.com/eliggett/wfview),
// Copyright (C) Elliott H. Liggett W6EL e Phil Taylor M0VSE, GPL-3.0: tipi e campi dei pacchetti
// (include/packettypes.h), sequenza di login/token/flussi (src/radio/icomudp*.cpp), tabella passcode().
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HfSunSdr.Icom
{
    /// <summary>
    /// Collegamento via rete (Wi-Fi / LAN) alle radio Icom con il server interno (IC-705, IC-905, IC-9700…):
    /// il protocollo UDP «RS-BA1» (porta di controllo 50001, poi un flusso CI-V e un flusso audio).
    /// Il protocollo è stato aperto e documentato dal progetto wfview (https://gitlab.com/eliggett/wfview, GPL-3.0):
    /// questa classe ne segue la descrizione (src/radio/icomudp*.cpp, include/packettypes.h).
    /// Solo ricezione audio (LPCM 16 bit mono) e CI-V; la trasmissione CW va col comando CI-V 17.
    /// </summary>
    public sealed class IcomNet : IDisposable
    {
        public const int DefaultPort = 50001;
        public const int AudioRate = 48000;

        public string Host { get; }
        public int Port { get; }
        public string User { get; }
        public string Pass { get; }
        /// <summary>Nome con cui CWK si presenta alla radio (massimo 16 caratteri).</summary>
        public string ClientName { get; init; } = "CWK";

        /// <summary>Frame CI-V completi (FE FE … FD) ricevuti dalla radio.</summary>
        public event Action<byte[]>? Civ;
        /// <summary>Audio di ricezione: campioni float (−1…1), numero di campioni, frequenza di campionamento.</summary>
        public event Action<float[], int, int>? Audio;
        /// <summary>Messaggi per il registro.</summary>
        public event Action<string>? Log;
        /// <summary>Cambiamento di stato (collegato, flussi aperti, errore).</summary>
        public event Action? StateChanged;

        public bool LoggedIn { get; private set; }
        public bool CivOpen => _civ?.Ready == true;
        public bool AudioOpen => _audio?.LastData > DateTime.MinValue;
        public string RadioName { get; private set; } = "";
        public byte RadioCiv { get; private set; }
        public string Error { get; private set; } = "";
        public DateTime LastHeard => _ctl?.LastHeard ?? DateTime.MinValue;

        private readonly CancellationTokenSource _cts = new();
        private Stream? _ctl, _civ, _audio;
        private IPAddress? _ip;
        private Task? _loop;
        private ushort _tokRequest, _authSeq;
        private uint _token;
        private bool _streamOpened;
        private byte[]? _mac, _guid;
        private bool _useGuid;
        private int _civLocal, _audioLocal;
        private DateTime _lastToken;
        private readonly HashSet<(int, ushort)> _seenOther = new();
        /// <summary>A che punto è il collegamento (per il registro quando non si apre).</summary>
        public string Stage => _civ != null ? "civ" : _streamOpened ? "flussi" : RadioName.Length > 0 ? "radio" : LoggedIn ? "login" : _ctl?.Here == true ? "risposta" : "nessuna risposta";

        public IcomNet(string host, int port, string user, string pass)
        {
            Host = (host ?? "").Trim();
            Port = port > 0 && port < 65536 ? port : DefaultPort;
            User = user ?? "";
            Pass = pass ?? "";
        }

        public void Start() => _loop ??= Task.Run(RunAsync);

        private void Say(string s) { try { Log?.Invoke(s); } catch { } }
        private void Changed() { try { StateChanged?.Invoke(); } catch { } }
        private static string L(string it, string en, string de) => Lang.T(it, en, null, null, null, de);

        private async Task RunAsync()
        {
            var ct = _cts.Token;
            try
            {
                _ip = await ResolveAsync(Host, ct);
                if (_ip == null) { Error = L($"indirizzo «{Host}» non valido", $"address \"{Host}\" not valid", $"Adresse «{Host}» ungültig"); Say(Error); Changed(); return; }
                _ctl = new Stream(this, "control", _ip, Port, 0);
                _ctl.Packet += OnControl;
                _ctl.Start(idle: true);
                Say(L($"rete: cerco la radio su {_ip}:{Port}", $"network: looking for the radio at {_ip}:{Port}", $"Netzwerk: suche das Funkgerät auf {_ip}:{Port}"));
                while (!ct.IsCancellationRequested)
                {
                    await Task.Delay(100, ct);
                    if (LoggedIn && (DateTime.UtcNow - _lastToken).TotalMilliseconds >= 60000) SendToken(0x05);
                    // la prima richiesta di login dopo l'avvio a volte resta senza risposta (IC-705 di IZ0JNY): la si ripete
                    if (!LoggedIn && Error.Length == 0 && _loginSent != DateTime.MinValue && (DateTime.UtcNow - _loginSent).TotalMilliseconds >= 1500 && _loginTries < 6)
                    {
                        Say(L("rete: nessuna risposta al login, riprovo", "network: no answer to the login, trying again", "Netzwerk: keine Antwort auf den Login, neuer Versuch"));
                        SendLogin();
                    }
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { Error = ex.Message; Say(L("rete: ", "network: ", "Netzwerk: ") + ex.Message); Changed(); }
        }

        private static async Task<IPAddress?> ResolveAsync(string host, CancellationToken ct)
        {
            if (IPAddress.TryParse(host, out var ip)) return ip;
            if (host.Length == 0) return null;
            try
            {
                foreach (var a in await Dns.GetHostAddressesAsync(host, ct))
                    if (a.AddressFamily == AddressFamily.InterNetwork) return a;
            }
            catch { }
            return null;
        }

        // ------------------------------------------------------------ flusso di controllo

        private void OnControl(byte[] r)
        {
            var s = _ctl!;
            ushort type = BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(4));
            switch (r.Length)
            {
                case 0x10:
                    if (type == 0x06 && !LoggedIn) SendLogin();
                    return;
                case 0x40:   // token
                    if (type == 0x01) return;
                    if (r[0x15] == 0x05 && r[0x14] == 0x02)
                    {
                        uint resp = BinaryPrimitives.ReadUInt32LittleEndian(r.AsSpan(0x30));
                        if (resp == 0) { if (!_streamOpened && RadioName.Length > 0) SendRequestStream(); }
                        else if (resp == 0xFFFFFFFF)
                        {
                            Say(L("rete: la radio ha rifiutato il rinnovo, chiedo di nuovo il collegamento", "network: the radio refused the renewal, asking to connect again", "Netzwerk: Funkgerät lehnt die Erneuerung ab, verbinde neu"));
                            _tokRequest = BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(0x1A));
                            _token = BinaryPrimitives.ReadUInt32LittleEndian(r.AsSpan(0x1C));
                            _streamOpened = false;
                            SendRequestStream();
                        }
                    }
                    return;
                case 0x50:   // stato
                {
                    if (type == 0x01) return;
                    uint err = BinaryPrimitives.ReadUInt32LittleEndian(r.AsSpan(0x30));
                    if (err == 0xFFFFFFFF && !_streamOpened)
                    {
                        Error = L("la radio ha rifiutato il collegamento (prova a spegnerla e riaccenderla)", "the radio refused the connection (try switching it off and on)", "das Funkgerät lehnt die Verbindung ab (aus- und wieder einschalten)"); Say(Error); Changed();
                    }
                    else if (err == 0 && r[0x40] == 0x01)
                    {
                        Say(L("rete: la radio ha chiuso il collegamento", "network: the radio closed the connection", "Netzwerk: das Funkgerät hat die Verbindung geschlossen"));
                        CloseStreams(); Changed();
                    }
                    else
                    {
                        int civPort = BinaryPrimitives.ReadUInt16BigEndian(r.AsSpan(0x42));
                        int audioPort = BinaryPrimitives.ReadUInt16BigEndian(r.AsSpan(0x46));
                        if (civPort == 0) return;
                        if (_civ == null)
                        {
                            Say(L($"rete: flussi CI-V {civPort} e audio {audioPort}", $"network: CI-V stream {civPort}, audio {audioPort}", $"Netzwerk: CI-V {civPort}, Audio {audioPort}"));
                            _civ = new Stream(this, "civ", _ip!, civPort, _civLocal);
                            _civ.Packet += OnCivPacket;
                            var cs = _civ;
                            cs.Ready6 += () => { bool first = !cs.Ready; cs.Ready = true; SendOpenClose(false); if (first) { Say(L("rete: CI-V aperto", "network: CI-V open", "Netzwerk: CI-V offen")); Changed(); } };
                            _civ.Start(idle: true);
                            _streamOpened = true;
                        }
                        if (_audio == null && audioPort != 0)
                        {
                            _audio = new Stream(this, "audio", _ip!, audioPort, _audioLocal);
                            _audio.Packet += OnAudioPacket;
                            _audio.Start(idle: false);
                        }
                        Changed();
                    }
                    return;
                }
                case 0x60:   // risposta al login
                {
                    if (type == 0x01) return;
                    string conn = Ascii(r, 0x40, 16);
                    uint err = BinaryPrimitives.ReadUInt32LittleEndian(r.AsSpan(0x30));
                    if (err == 0xFEFFFFFF)
                    {
                        Error = L("utente o password sbagliati (sono quelli di Network User nella radio)", "wrong user or password (the radio's Network User ones)", "Benutzer oder Passwort falsch (die des Network User im Funkgerät)"); Say(Error); Changed();
                    }
                    else if (err != 0 && !LoggedIn)
                    {
                        Error = L($"la radio rifiuta il login (codice {err:X8})", $"the radio refuses the login (code {err:X8})", $"das Funkgerät lehnt den Login ab (Code {err:X8})"); Say(Error); Changed();
                    }
                    else if (!LoggedIn && BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(0x1A)) == _tokRequest)
                    {
                        _token = BinaryPrimitives.ReadUInt32LittleEndian(r.AsSpan(0x1C));
                        LoggedIn = true; Error = "";
                        Say(L($"rete: login riuscito ({conn})", $"network: login OK ({conn})", $"Netzwerk: Login OK ({conn})"));
                        SendToken(0x02);
                        Changed();
                    }
                    else if (!LoggedIn) Say(L("rete: risposta al login non riconosciuta ", "network: login answer not recognised ", "Netzwerk: Login-Antwort nicht erkannt ") + Convert.ToHexString(r, 0, Math.Min(r.Length, 0x60)));
                    return;
                }
                case 0x90:   // conninfo: radio libera o occupata
                {
                    if (type == 0x01 || _streamOpened || RadioName.Length == 0) return;
                    uint busy = BinaryPrimitives.ReadUInt32LittleEndian(r.AsSpan(0x60));
                    string who = Ascii(r, 0x64, 16);
                    if (busy != 0 && who.Length > 0 && who != ClientName)
                    {
                        Error = L($"la radio è già usata da {who}", $"the radio is already in use by {who}", $"das Funkgerät wird schon von {who} benutzt"); Say(Error);
                        s.SendControl(false, 0x00, BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(6)));
                        Changed();
                    }
                    else if (busy == 0) SendRequestStream();
                    else
                    {
                        // occupata da noi stessi: è la sessione di prima di CWK (chiusa male o appena ricollegato), la si riprende
                        Say(L("rete: la radio ha ancora la sessione di prima di CWK, la riprendo", "network: the radio still holds CWK's previous session, taking it back", "Netzwerk: das Funkgerät hält noch die vorige CWK-Sitzung, übernehme sie"));
                        SendRequestStream();
                    }
                    return;
                }
            }
            // capacità: 0x42 + n × 0x66
            bool caps = r.Length > 0x42 && (r.Length - 0x42) % 0x66 == 0 && type != 0x01;
            if (!caps && _seenOther.Add((r.Length, type)) && _seenOther.Count < 20)
                Say(L("rete: pacchetto non previsto ", "network: unexpected packet ", "Netzwerk: unerwartetes Paket ") + $"{r.Length} B, tipo {type:X2}: {Convert.ToHexString(r, 0, Math.Min(r.Length, 0x50))}");
            if (caps)
            {
                int f = 0x42;
                var cap = r.AsSpan(f, 0x66);
                ushort common = BinaryPrimitives.ReadUInt16LittleEndian(cap.Slice(0x07));
                if (common == 0x8010) { _useGuid = false; _mac = cap.Slice(0x0A, 6).ToArray(); }
                else { _useGuid = true; _guid = cap.Slice(0, 16).ToArray(); }
                RadioName = Ascii(r, f + 0x10, 32);
                RadioCiv = cap[0x52];
                Say(L($"rete: radio «{RadioName}», CI-V {RadioCiv:X2}h", $"network: radio \"{RadioName}\", CI-V {RadioCiv:X2}h", $"Netzwerk: Funkgerät «{RadioName}», CI-V {RadioCiv:X2}h"));
                Changed();
            }
        }

        private static string Ascii(byte[] r, int at, int max)
        {
            int n = 0;
            while (n < max && at + n < r.Length && r[at + n] != 0) n++;
            return Encoding.ASCII.GetString(r, at, n).Trim();
        }

        /// <summary>Codifica di utente e password del protocollo Icom (tabella pubblicata da wfview).</summary>
        public static byte[] Passcode(string s)
        {
            ReadOnlySpan<byte> seq = new byte[]
            {
                0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,
                0x47,0x5d,0x4c,0x42,0x66,0x20,0x23,0x46,0x4e,0x57,0x45,0x3d,0x67,0x76,0x60,0x41,0x62,0x39,0x59,0x2d,0x68,0x7e,
                0x7c,0x65,0x7d,0x49,0x29,0x72,0x73,0x78,0x21,0x6e,0x5a,0x5e,0x4a,0x3e,0x71,0x2c,0x2a,0x54,0x3c,0x3a,0x63,0x4f,
                0x43,0x75,0x27,0x79,0x5b,0x35,0x70,0x48,0x6b,0x56,0x6f,0x34,0x32,0x6c,0x30,0x61,0x6d,0x7b,0x2f,0x4b,0x64,0x38,
                0x2b,0x2e,0x50,0x40,0x3f,0x55,0x33,0x37,0x25,0x77,0x24,0x26,0x74,0x6a,0x28,0x53,0x4d,0x69,0x22,0x5c,0x44,0x31,
                0x36,0x58,0x3b,0x7a,0x51,0x5f,0x52,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0
            };
            var a = Encoding.ASCII.GetBytes(s ?? "");
            var o = new List<byte>();
            for (int i = 0; i < a.Length && i < 16; i++)
            {
                int p = a[i] + i;
                if (p > 126) p = 32 + p % 127;
                o.Add(p < seq.Length ? seq[p] : (byte)0);
            }
            return o.ToArray();
        }

        private byte[] Header(int len)
        {
            var p = new byte[len];
            var s = _ctl!;
            BinaryPrimitives.WriteUInt32LittleEndian(p, (uint)len);
            BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(8), s.MyId);
            BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(12), s.RemoteId);
            BinaryPrimitives.WriteUInt32BigEndian(p.AsSpan(0x10), (uint)(len - 0x10));
            return p;
        }

        private void SendLogin()
        {
            if (_loginTries == 0) _tokRequest = (ushort)Random.Shared.Next(1, 65535);
            var p = Header(0x80);
            p[0x14] = 0x01; p[0x15] = 0x00;
            BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(0x16), _authSeq++);
            BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(0x1A), _tokRequest);
            Passcode(User).CopyTo(p, 0x40);
            Passcode(Pass).CopyTo(p, 0x50);
            var name = Encoding.ASCII.GetBytes(ClientName);
            Array.Copy(name, 0, p, 0x60, Math.Min(16, name.Length));
            if (_loginTries == 0) Say(L($"rete: la radio risponde, login come «{User}»", $"network: the radio answers, login as \"{User}\"", $"Netzwerk: das Funkgerät antwortet, Login als «{User}»"));
            _loginSent = DateTime.UtcNow; _loginTries++;
            _ctl!.SendTracked(p);
        }

        private DateTime _loginSent = DateTime.MinValue;
        private int _loginTries;

        private void SendToken(byte magic)
        {
            var p = Header(0x40);
            p[0x14] = 0x01; p[0x15] = magic;
            BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(0x16), _authSeq++);
            BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(0x1A), _tokRequest);
            BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(0x1C), _token);
            BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(0x24), 0x0798);
            _lastToken = DateTime.UtcNow;
            _ctl!.SendTracked(p);
        }

        private void SendRequestStream()
        {
            if (_civLocal == 0) _civLocal = FreePort();
            if (_audioLocal == 0) _audioLocal = FreePort();
            var p = Header(0x90);
            p[0x14] = 0x01; p[0x15] = 0x03;
            BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(0x16), _authSeq++);
            BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(0x1A), _tokRequest);
            BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(0x1C), _token);
            if (!_useGuid && _mac != null) { BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(0x27), 0x8010); _mac.CopyTo(p, 0x2A); }
            else if (_guid != null) _guid.CopyTo(p, 0x20);
            var name = Encoding.ASCII.GetBytes(RadioName);
            Array.Copy(name, 0, p, 0x40, Math.Min(32, name.Length));
            Passcode(User).CopyTo(p, 0x60);
            p[0x70] = 1;     // ricezione audio
            // anche l'audio di trasmissione, come wfview e kappanhang: senza, l'IC-705 può non mandare l'audio di ricezione
            // (CWK non manda audio: il CW va col CI-V)
            p[0x71] = 1;
            p[0x72] = 0x04;  // LPCM 1 canale 16 bit
            p[0x73] = 0x04;
            BinaryPrimitives.WriteUInt32BigEndian(p.AsSpan(0x74), AudioRate);
            BinaryPrimitives.WriteUInt32BigEndian(p.AsSpan(0x78), AudioRate);
            BinaryPrimitives.WriteUInt32BigEndian(p.AsSpan(0x7C), (uint)_civLocal);
            BinaryPrimitives.WriteUInt32BigEndian(p.AsSpan(0x80), (uint)_audioLocal);
            BinaryPrimitives.WriteUInt32BigEndian(p.AsSpan(0x84), 150);
            p[0x88] = 1;
            Say(L($"rete: chiedo CI-V e audio a «{RadioName}»", $"network: asking \"{RadioName}\" for CI-V and audio", $"Netzwerk: fordere CI-V und Audio von «{RadioName}» an"));
            _ctl!.SendTracked(p);
        }

        private static int FreePort()
        {
            using var u = new UdpClient(0);
            return ((IPEndPoint)u.Client.LocalEndPoint!).Port;
        }

        // ------------------------------------------------------------ flusso CI-V

        private ushort _civSeqB;
        private DateTime _openSent = DateTime.MinValue;

        private void SendOpenClose(bool close)
        {
            var s = _civ;
            if (s == null) return;
            var p = new byte[0x16];
            BinaryPrimitives.WriteUInt32LittleEndian(p, 0x16);
            BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(8), s.MyId);
            BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(12), s.RemoteId);
            BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(0x10), 0x01C0);
            BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(0x13), _civSeqB++);
            p[0x15] = (byte)(close ? 0x00 : 0x04);
            _openSent = DateTime.UtcNow;
            s.SendTracked(p);
        }

        private void OnCivPacket(byte[] r)
        {
            var s = _civ!;
            if (r.Length <= 0x15) return;
            if (BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(4)) == 0x01) return;
            int dlen = BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(0x11));
            if (((dlen + 0x15) & 0xFFFF) != (BinaryPrimitives.ReadUInt32LittleEndian(r) & 0xFFFF)) return;
            s.LastData = DateTime.UtcNow;
            var data = r.AsSpan(0x15).ToArray();
            try { Civ?.Invoke(data); } catch { }
        }

        /// <summary>Manda alla radio uno o più frame CI-V (FE FE … FD).</summary>
        public bool SendCiv(byte[] frame)
        {
            var s = _civ;
            if (s == null || !s.Ready) return false;
            var p = new byte[0x15 + frame.Length];
            BinaryPrimitives.WriteUInt32LittleEndian(p, (uint)p.Length);
            BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(8), s.MyId);
            BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(12), s.RemoteId);
            p[0x10] = 0xC1;
            BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(0x11), (ushort)frame.Length);
            BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(0x13), _civSeqB++);
            frame.CopyTo(p, 0x15);
            s.SendTracked(p);
            return true;
        }

        internal void CivWatchdog()
        {
            var s = _civ;
            if (s == null || s.RemoteId == 0) return;
            // niente dati CI-V da 2 s: si chiede di nuovo di aprire il flusso
            if ((DateTime.UtcNow - s.LastData).TotalMilliseconds > 2000 && (DateTime.UtcNow - _openSent).TotalMilliseconds > 500)
                SendOpenClose(false);
        }

        // ------------------------------------------------------------ flusso audio

        private float[] _abuf = new float[2048];
        private long _aPackets, _aOther;
        private float _aPeak;
        private DateTime _aStat = DateTime.MinValue, _aOpened = DateTime.MinValue;
        private bool _aWarned;

        /// <summary>Ogni secondo: controlla che l'audio arrivi e scrive nel registro quanto ne arriva.</summary>
        internal void AudioWatchdog()
        {
            var s = _audio;
            if (s == null) return;
            if (_aOpened == DateTime.MinValue) _aOpened = DateTime.UtcNow;
            var now = DateTime.UtcNow;
            if (s.LastData == DateTime.MinValue && !_aWarned && (now - _aOpened).TotalSeconds > 8)
            {
                _aWarned = true;
                Say(L($"rete: nessun audio dalla radio (flusso audio: risposta {(s.Here ? "sì" : "no")}, pronto {(s.Ready ? "sì" : "no")}, altri pacchetti {_aOther})",
                      $"network: no audio from the radio (audio stream: answered {(s.Here ? "yes" : "no")}, ready {(s.Ready ? "yes" : "no")}, other packets {_aOther})",
                      $"Netzwerk: kein Audio vom Funkgerät (Audiostrom: Antwort {(s.Here ? "ja" : "nein")}, bereit {(s.Ready ? "ja" : "nein")}, andere Pakete {_aOther})"));
            }
            if (_aStat == DateTime.MinValue) _aStat = now;
            if ((now - _aStat).TotalSeconds >= 60)
            {
                Say(L($"rete: audio {_aPackets} pacchetti nell'ultimo minuto, livello massimo {_aPeak * 100:0.0}%", $"network: audio {_aPackets} packets in the last minute, peak level {_aPeak * 100:0.0}%", $"Netzwerk: Audio {_aPackets} Pakete in der letzten Minute, Spitzenpegel {_aPeak * 100:0.0}%"));
                _aPackets = 0; _aStat = now; _aPeak = 0;
            }
        }

        private void OnAudioPacket(byte[] r)
        {
            var s = _audio!;
            if (r.Length < 0x20 || BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(4)) == 0x01) { _aOther++; return; }
            _aPackets++;
            int n = (r.Length - 0x18) / 2;
            if (n <= 0) return;
            if (s.LastData == DateTime.MinValue) { Say(L("rete: arriva l'audio", "network: audio arriving", "Netzwerk: Audio kommt an") + $" ({r.Length} B: {Convert.ToHexString(r, 0, Math.Min(r.Length, 0x30))})"); _aStat = DateTime.UtcNow.AddSeconds(-50); }
            s.LastData = DateTime.UtcNow;
            if (_abuf.Length < n) _abuf = new float[n];
            for (int i = 0; i < n; i++) _abuf[i] = BinaryPrimitives.ReadInt16LittleEndian(r.AsSpan(0x18 + 2 * i)) / 32768f;
            for (int i = 0; i < n; i++) { float v = Math.Abs(_abuf[i]); if (v > _aPeak) _aPeak = v; }
            try { Audio?.Invoke(_abuf, n, AudioRate); } catch { }
        }

        // ------------------------------------------------------------ chiusura

        private void CloseStreams()
        {
            _civ?.Dispose(); _civ = null;
            _audio?.Dispose(); _audio = null;
            _streamOpened = false;
        }

        public void Dispose()
        {
            try
            {
                if (_civ != null) SendOpenClose(true);
                if (LoggedIn) SendToken(0x01);
            }
            catch { }
            _cts.Cancel();
            try { _loop?.Wait(1000); } catch { }
            CloseStreams();
            _ctl?.Dispose(); _ctl = null;
        }

        // ============================================================ un flusso UDP (controllo, CI-V o audio)

        internal sealed class Stream : IDisposable
        {
            private readonly IcomNet _owner;
            private readonly string _name;
            private readonly UdpClient _udp;
            private readonly IPEndPoint _remote;
            private readonly CancellationTokenSource _cts = new();
            private readonly object _lock = new();
            private readonly Dictionary<ushort, byte[]> _sent = new();
            private ushort _seq, _pingSeq;
            private bool _here;
            public bool Here => _here;
            private DateTime _lastTracked = DateTime.MinValue;
            private Task? _rx, _timers;

            public uint MyId { get; }
            public uint RemoteId { get; private set; }
            public bool Ready { get; set; }
            public DateTime LastData { get; set; } = DateTime.MinValue;
            public DateTime LastHeard { get; private set; } = DateTime.MinValue;
            public event Action<byte[]>? Packet;
            /// <summary>La radio ha risposto «pronto» (0x06).</summary>
            public event Action? Ready6;

            public Stream(IcomNet owner, string name, IPAddress ip, int port, int localPort)
            {
                _owner = owner; _name = name;
                _remote = new IPEndPoint(ip, port);
                _udp = new UdpClient(new IPEndPoint(IPAddress.Any, localPort));
                try { _udp.Client.ReceiveBufferSize = 1 << 20; } catch { }
                int lport = ((IPEndPoint)_udp.Client.LocalEndPoint!).Port;
                byte[] local = LocalIp(ip).GetAddressBytes();
                MyId = (uint)(local[2] << 24 | local[3] << 16 | (lport & 0xFFFF));
            }

            private static IPAddress LocalIp(IPAddress remote)
            {
                try
                {
                    using var s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                    s.Connect(remote, 9);
                    return ((IPEndPoint)s.LocalEndPoint!).Address;
                }
                catch { return IPAddress.Loopback; }
            }

            public void Start(bool idle)
            {
                _rx = Task.Run(ReceiveLoop);
                _timers = Task.Run(() => TimerLoop(idle));
            }

            private async Task TimerLoop(bool idle)
            {
                var ct = _cts.Token;
                int tick = 0;
                try
                {
                    while (!ct.IsCancellationRequested)
                    {
                        if (!_here) { if (tick % 5 == 0) SendControl(false, 0x03, 0); }
                        else
                        {
                            if (tick % 5 == 0) SendPing();
                            if (idle && (DateTime.UtcNow - _lastTracked).TotalMilliseconds >= 100) SendControl(true, 0x00, 0);
                            if (_name == "civ") _owner.CivWatchdog();
                            if (_name == "audio" && tick % 10 == 0) _owner.AudioWatchdog();
                        }
                        tick++;
                        await Task.Delay(100, ct);
                    }
                }
                catch (OperationCanceledException) { }
            }

            private async Task ReceiveLoop()
            {
                var ct = _cts.Token;
                while (!ct.IsCancellationRequested)
                {
                    UdpReceiveResult res;
                    try { res = await _udp.ReceiveAsync(ct); }
                    catch (OperationCanceledException) { break; }
                    catch (SocketException) { continue; }   // ICMP «porta chiusa» su Windows
                    catch (ObjectDisposedException) { break; }
                    var r = res.Buffer;
                    if (r.Length < 0x10) continue;
                    LastHeard = DateTime.UtcNow;
                    try { Handle(r); } catch (Exception ex) { _owner.Say($"rete ({_name}): {ex.Message}"); }
                }
            }

            private void Handle(byte[] r)
            {
                uint len = BinaryPrimitives.ReadUInt32LittleEndian(r);
                ushort type = BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(4));
                ushort seq = BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(6));
                if (r.Length == 0x10)
                {
                    if (type == 0x01) Retransmit(seq);
                    else if (type == 0x04)
                    {
                        RemoteId = BinaryPrimitives.ReadUInt32LittleEndian(r.AsSpan(8));
                        _here = true;
                        SendControl(false, 0x06, 0x01);   // «sei pronta?»
                    }
                    else if (type == 0x06)
                    {
                        RemoteId = BinaryPrimitives.ReadUInt32LittleEndian(r.AsSpan(8));
                        if (_name == "audio") Ready = true;
                        try { Ready6?.Invoke(); } catch { }
                    }
                }
                else if (r.Length == 0x15 && type == 0x07)
                {
                    if (r[0x10] == 0x00)
                    {
                        var p = new byte[0x15];
                        BinaryPrimitives.WriteUInt32LittleEndian(p, 0x15);
                        BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(4), 0x07);
                        BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(6), seq);
                        BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(8), MyId);
                        BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(12), RemoteId);
                        p[0x10] = 0x01;
                        Array.Copy(r, 0x11, p, 0x11, 4);
                        Raw(p);
                    }
                    else if (r[0x10] == 0x01 && seq == _pingSeq) _pingSeq++;
                    return;
                }
                if (type == 0x01 && len != 0x10)
                {
                    for (int i = 0x10; i + 1 < r.Length; i += 2) Retransmit(BinaryPrimitives.ReadUInt16LittleEndian(r.AsSpan(i)));
                    return;
                }
                Packet?.Invoke(r);
            }

            private void Retransmit(ushort seq)
            {
                byte[]? d;
                lock (_lock) _sent.TryGetValue(seq, out d);
                if (d != null) Raw(d);
                else SendControl(false, 0x00, seq);
            }

            public void SendControl(bool tracked, ushort type, ushort seq)
            {
                var p = new byte[0x10];
                BinaryPrimitives.WriteUInt32LittleEndian(p, 0x10);
                BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(4), type);
                BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(8), MyId);
                BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(12), RemoteId);
                if (tracked) SendTracked(p);
                else { BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(6), seq); Raw(p); }
            }

            private void SendPing()
            {
                var p = new byte[0x15];
                BinaryPrimitives.WriteUInt32LittleEndian(p, 0x15);
                BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(4), 0x07);
                BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(6), _pingSeq);
                BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(8), MyId);
                BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(12), RemoteId);
                BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(0x11), (uint)DateTime.Now.TimeOfDay.TotalMilliseconds);
                Raw(p);
            }

            public void SendTracked(byte[] p)
            {
                lock (_lock)
                {
                    BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(6), _seq);
                    if (_seq == 0) _sent.Clear();
                    _sent[_seq] = p;
                    _sent.Remove((ushort)(_seq - 500));
                    _seq++;
                    _lastTracked = DateTime.UtcNow;
                }
                Raw(p);
            }

            private void Raw(byte[] p)
            {
                try { _udp.Send(p, p.Length, _remote); } catch { }
            }

            public void Dispose()
            {
                try { SendControl(false, 0x05, 0); } catch { }
                _cts.Cancel();
                try { _timers?.Wait(500); } catch { }
                try { _udp.Dispose(); } catch { }
            }
        }
    }
}
