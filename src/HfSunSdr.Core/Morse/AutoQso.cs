// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace HfSunSdr.Morse
{
    /// <summary>
    /// Modalità AUTO, come WSJT-X ma in CW: il QSO lo fa partire l'operatore (CQ con F1 o doppio clic su una
    /// stazione), poi AUTO trasmette e ascolta un passo alla volta: chi risponde, rapporto dato, rapporto
    /// ricevuto, saluti e log. Non chiama mai da solo; se non è sicuro non trasmette e aspetta l'operatore.
    /// La classe non sa niente della radio né della finestra: riceve il testo decodificato e il tempo,
    /// e chiede di trasmettere e di registrare con due eventi.
    /// </summary>
    public sealed class AutoQso
    {
        public enum Flow { None, Cq, Answer }

        /// <summary>Quanti CQ (o chiamate) al massimo senza risposta, poi si ferma.</summary>
        public const int MaxCalls = 3;
        /// <summary>Attesa della risposta al CQ o alla chiamata, dopo la fine della trasmissione.</summary>
        public static readonly TimeSpan ReplyWait = TimeSpan.FromSeconds(15);
        /// <summary>Attesa del rapporto dell'altro, dopo la fine della trasmissione.</summary>
        public static readonly TimeSpan ReportWait = TimeSpan.FromSeconds(30);
        /// <summary>Silenzio dopo il testo utile: l'altro ha finito di trasmettere.</summary>
        public static readonly TimeSpan Quiet = TimeSpan.FromSeconds(2.5);
        /// <summary>Il decodificatore (DeepCW) scrive con un po' di ritardo: si comincia ad ascoltare un attimo dopo la fine del TX.</summary>
        public static readonly TimeSpan AfterTx = TimeSpan.FromMilliseconds(400);

        private enum St { Idle, Tx, Listen }
        private enum Want { Reply, Report, Answer, Bye }

        private St _st = St.Idle;
        private Want _want;
        private DateTime _txAt, _listenFrom, _deadline, _lastRx;
        private bool _sawBusy;
        private readonly StringBuilder _rx = new();
        private int _calls;
        private bool _agnSent;
        private string _cqText = "";
        private Action? _afterTx;

        public string MyCall { get; set; } = "";
        public string Rst { get; set; } = "599";
        /// <summary>Il mio nome (⚙), per {NAME} nei testi.</summary>
        public string MyName { get; set; } = "";

        // ---- i testi che AUTO trasmette (macro AUTO, modificabili). Segnaposto: {CALL} lui, {MYCALL} io,
        // {RST} rapporto dato, {NAME} il mio nome, {HISNAME} il suo nome letto, {QTH} il mio QTH (da scrivere).
        // Un segnaposto vuoto sparisce con la parola davanti (OP, NAME, QTH).
        public const string DefaultCallText = "{CALL} DE {MYCALL} {MYCALL} K";
        public const string DefaultAnswerReportText = "R TU {HISNAME} UR {RST} {RST} BT OP {NAME} QTH {QTH} BT HW CPY? {CALL} DE {MYCALL} K";
        public const string DefaultCqReportText = "{CALL} DE {MYCALL} GM TNX CALL BT UR {RST} {RST} BT OP {NAME} QTH {QTH} BT HW CPY? {CALL} DE {MYCALL} K";
        public const string DefaultByeText = "TNX QSO {HISNAME} 73 {CALL} DE {MYCALL} EE";
        /// <summary>Passo 1 quando chiamo io una stazione.</summary>
        public string CallText { get; set; } = DefaultCallText;
        /// <summary>Passo 3 quando ho chiamato io lui (dopo il suo rapporto).</summary>
        public string AnswerReportText { get; set; } = DefaultAnswerReportText;
        /// <summary>Passo 3 dopo il mio CQ (a chi mi ha risposto).</summary>
        public string CqReportText { get; set; } = DefaultCqReportText;
        /// <summary>Saluti e 73 (ultimo passo prima del log).</summary>
        public string ByeText { get; set; } = DefaultByeText;
        /// <summary>Gli altri segnaposto delle macro (zone, progressivo…), se servono.</summary>
        public Func<string, string> Expand { get; set; } = t => t;
        /// <summary>Nominativo valido (prefisso in cty.dat).</summary>
        public Func<string, bool> IsCall { get; set; } = _ => false;
        /// <summary>Nominativo noto nel database (MASTER.SCP ecc.).</summary>
        public Func<string, bool> InDatabase { get; set; } = _ => false;

        /// <summary>Chiede di trasmettere questo testo.</summary>
        public event Action<string>? Transmit;
        /// <summary>QSO finito: registrarlo (nominativo, rapporto ricevuto).</summary>
        public event Action<string, string>? Log;
        /// <summary>È cambiato qualcosa da mostrare.</summary>
        public event Action? Changed;

        public Flow Mode { get; private set; }
        /// <summary>Passo attuale (1…5 nel CQ, 1…4 nella risposta); 0 = niente in corso.</summary>
        public int Step { get; private set; }
        /// <summary>Tutti i passi fatti (QSO registrato).</summary>
        public bool Finished { get; private set; }
        public bool Running => _st != St.Idle;
        /// <summary>Nominativo dell'altro.</summary>
        public string Call { get; private set; } = "";
        /// <summary>Nominativo trovato ma non sicuro: l'operatore lo conferma con un doppio clic.</summary>
        public string Maybe { get; private set; } = "";
        public string RstRcvd { get; private set; } = "";
        /// <summary>Il rapporto come l'ha battuto lui (5NN).</summary>
        public string RstRaw { get; private set; } = "";
        /// <summary>Il suo nome (dopo OP o NAME) e il suo QTH, letti da quello che trasmette.</summary>
        public string HisName { get; private set; } = "";
        public string HisQth { get; private set; } = "";
        /// <summary>CQ o chiamate fatte finora.</summary>
        public int Calls => _calls;
        /// <summary>Che cosa sta succedendo, per chi impara (codice del messaggio, vedi <see cref="Why"/>).</summary>
        public string Why { get; private set; } = "";
        /// <summary>Testi trasmessi in ogni passo (per il riquadro).</summary>
        public Dictionary<int, string> Sent { get; } = new();

        // ---- comandi dell'operatore

        /// <summary>F1 con AUTO acceso: chiama CQ con il testo della macro F1.</summary>
        public void StartCq(string cqText, DateTime now)
        {
            Reset(Flow.Cq);
            _cqText = cqText;
            _calls = 0;
            SendCq(now);
        }

        /// <summary>Doppio clic su una stazione con AUTO acceso: la chiamo.</summary>
        public void StartAnswer(string call, DateTime now)
        {
            Reset(Flow.Answer);
            Call = call.ToUpperInvariant();
            _calls = 0;
            SendCall(now);
        }

        /// <summary>
        /// L'operatore ha scelto un nominativo (doppio clic o clic sul nominativo arancione) mentre AUTO aspettava
        /// chi risponde al CQ: è lui, si va avanti. Restituisce true se AUTO l'ha usato.
        /// </summary>
        public bool CallPicked(string call, DateTime now)
        {
            if (Mode != Flow.Cq || Step != 2 || (_st == St.Listen ? _want != Want.Reply : _st != St.Idle)) return false;
            Call = call.ToUpperInvariant();
            Maybe = "";
            SendReport(now);
            return true;
        }

        private bool _picked;

        /// <summary>
        /// Un clic su un nominativo: da adesso AUTO lavora con lui. Non trasmette niente; se AUTO sta ascoltando
        /// continua ad ascoltare (e va avanti quando lui ha finito il suo passaggio).
        /// </summary>
        public void SetCall(string call, DateTime now)
        {
            _now = now;
            call = call.Trim().ToUpperInvariant();
            if (call.Length == 0) return;
            if (Mode == Flow.None || Finished) { Reset(Flow.Answer); _st = St.Idle; _afterTx = null; }
            if (!string.Equals(Call, call, StringComparison.Ordinal)) { HisName = ""; HisQth = ""; RstRcvd = ""; RstRaw = ""; }
            Call = call; Maybe = ""; _picked = true; Why = "picked";
            Changed?.Invoke();
        }

        /// <summary>
        /// Clic su un passo del riquadro: AUTO rifà quel passo e riprende da lì. CQ: 1 CQ, 2 ascolto chi risponde,
        /// 3 rapporto nome e QTH, 4 ascolto il suo rapporto, 5 saluti e log. Risposta: 1 lo chiamo, 2 ascolto il suo
        /// rapporto, 3 rapporto nome e QTH, 4 saluti e 73, 5 log subito. False se serve un nominativo (o il testo del CQ) che non c'è.
        /// </summary>
        public bool DoStep(int n, DateTime now)
        {
            _now = now;
            if (Mode == Flow.None) Mode = Call.Length > 0 ? Flow.Answer : Flow.Cq;
            bool cq = Mode == Flow.Cq;
            if (cq ? (n == 1 ? _cqText.Length == 0 : n >= 3 && Call.Length == 0) : Call.Length == 0) return false;
            _st = St.Idle; _afterTx = null; Finished = false; _agnSent = false;
            if (cq)
                switch (n)
                {
                    case 1: _calls = 0; SendCq(now); return true;
                    case 2: Step = 2; Why = "wait-reply"; Listen(Want.Reply, now, ReplyWait); return true;
                    case 3: SendReport(now); return true;
                    case 4: Step = 4; Why = "wait-report"; Listen(Want.Report, now, ReportWait); return true;
                    case 5: SendFinal(now); return true;
                }
            else
                switch (n)
                {
                    case 1: _calls = 0; SendCall(now); return true;
                    case 2: Step = 2; Why = "wait-answer"; Listen(Want.Answer, now, ReplyWait); return true;
                    case 3: _cpySent = false; SendReport(now); return true;
                    case 4: SendFinal(now); return true;
                    case 5: Step = 5; Logged(); return true;
                }
            return false;
        }

        private string _loggedFor = "";

        /// <summary>QSO nel log, una volta sola per stazione (rifare il passo dei saluti non lo registra due volte).</summary>
        private void Logged()
        {
            _st = St.Idle; Finished = true; Why = "logged";
            if (!string.Equals(_loggedFor, Call, StringComparison.Ordinal))
            {
                _loggedFor = Call;
                Log?.Invoke(Call, RstRcvd.Length > 0 ? RstRcvd : "599");
            }
            Changed?.Invoke();
        }

        /// <summary>Esc, Stop o trasmissione a mano: si ferma tutto.</summary>
        public void Stop(string why)
        {
            if (_st == St.Idle && Mode == Flow.None) return;
            _st = St.Idle;
            _afterTx = null;
            Why = why;
            Changed?.Invoke();
        }

        /// <summary>AUTO spento: niente più riquadro.</summary>
        public void Clear()
        {
            _st = St.Idle; _afterTx = null; Mode = Flow.None; Step = 0; Finished = false; Call = ""; Maybe = ""; RstRcvd = ""; RstRaw = ""; HisName = ""; HisQth = ""; Why = ""; Sent.Clear();
            Changed?.Invoke();
        }

        // ---- testo e tempo

        /// <summary>Testo decodificato appena arrivato.</summary>
        public void AddRx(string text, DateTime now)
        {
            _now = now;
            if (_st != St.Listen || now < _listenFrom || string.IsNullOrEmpty(text)) return;
            _rx.Append(text);
            if (text.Any(char.IsLetterOrDigit)) _lastRx = now;
            Analyse(now, false);
        }

        /// <summary>Ogni 40 ms: <paramref name="txBusy"/> = la radio sta ancora trasmettendo.</summary>
        public void Tick(DateTime now, bool txBusy)
        {
            _now = now;
            if (_st == St.Tx)
            {
                if (txBusy) { _sawBusy = true; return; }
                // la radio dice «finito» (oppure non ha mai detto «sto trasmettendo» entro 3 s)
                if (!_sawBusy && now - _txAt < TimeSpan.FromSeconds(3)) return;
                var next = _afterTx; _afterTx = null;
                next?.Invoke();
                return;
            }
            if (_st == St.Listen) Analyse(now, true);
        }

        // ---- passi

        private void Reset(Flow f)
        {
            Mode = f; Step = 1; Finished = false; Call = ""; Maybe = ""; RstRcvd = ""; RstRaw = ""; HisName = ""; HisQth = ""; _agnSent = false; _cpySent = false; _picked = false; _loggedFor = ""; Sent.Clear();
        }

        private void Send(string text, DateTime now, Action after)
        {
            _st = St.Tx; _txAt = now; _sawBusy = false; _afterTx = after;
            Transmit?.Invoke(text);
            Changed?.Invoke();
        }

        private void Listen(Want w, DateTime now, TimeSpan wait)
        {
            _st = St.Listen; _want = w; _rx.Clear();
            _listenFrom = now + AfterTx; _deadline = now + wait; _lastRx = DateTime.MinValue;
            Changed?.Invoke();
        }

        private void SendCq(DateTime now)
        {
            _now = now;
            _calls++;
            Step = 1; Why = "cq";
            Sent[1] = _cqText;
            Send(_cqText, now, () => { Step = 2; Why = "wait-reply"; Listen(Want.Reply, DateTimeNow(), ReplyWait); });
        }

        private void SendCall(DateTime now)
        {
            _calls++;
            Step = 1; Why = "call";
            string t = Fill(CallText);
            Sent[1] = t;
            Send(t, now, () => { Step = 2; Why = "wait-answer"; Listen(Want.Answer, DateTimeNow(), ReplyWait); });
        }

        private bool _cpySent;

        /// <summary>Passo 3: rapporto, nome e QTH (dopo il CQ o dopo che lui mi ha risposto).</summary>
        private void SendReport(DateTime now)
        {
            Step = 3; Why = "report";
            string t = Fill(Mode == Flow.Cq ? CqReportText : AnswerReportText);
            Sent[3] = t;
            if (Mode == Flow.Cq)
                Send(t, now, () => { Step = 4; Why = "wait-report"; Listen(Want.Report, DateTimeNow(), ReportWait); });
            else
                Send(t, now, () => { Step = 3; Why = "wait-bye"; Listen(Want.Bye, DateTimeNow(), ReportWait); });
        }

        /// <summary>Saluti e 73, poi il log (CQ: passo 5; risposta: passo 4, log = passo 5).</summary>
        private void SendFinal(DateTime now)
        {
            Step = Mode == Flow.Cq ? 5 : 4;
            string t = Fill(ByeText);
            Why = "final";
            Sent[Step] = t;
            Send(t, now, () =>
            {
                if (Mode == Flow.Answer) Step = 5;
                Logged();
            });
        }

        private static readonly Regex Spaces = new(@"\s+", RegexOptions.Compiled);
        private static readonly Regex DoubleBt = new(@"(?:^|\s)BT(?:\s+BT)+(?=\s|$)", RegexOptions.Compiled);

        /// <summary>Riempie un testo AUTO: nominativi, rapporto, nomi; un segnaposto vuoto sparisce con la parola davanti.</summary>
        public string Fill(string text)
        {
            string t = (text ?? "").ToUpperInvariant();
            foreach (var (tok, val) in new[] { ("{HISNAME}", HisName), ("{NAME}", MyName), ("{QTH}", "") })
            {
                if (val.Trim().Length > 0) t = t.Replace(tok, val.Trim().ToUpperInvariant());
                else t = Regex.Replace(t, @"(?:\b(?:OP|NAME|NM|QTH)\s+)?" + Regex.Escape(tok), " ");
            }
            t = t.Replace("{CALL}", Call).Replace("{MYCALL}", MyCall).Replace("{RST}", Rst);
            t = Expand(t).ToUpperInvariant();
            t = Spaces.Replace(t, " ").Trim();
            t = DoubleBt.Replace(t, " BT");
            t = Regex.Replace(t, @"^BT\s+", "");
            t = Regex.Replace(t, @"\bR TU\s+UR\b", "R TU UR");
            return Spaces.Replace(t, " ").Trim();
        }

        // il tempo «adesso» per i passi che partono a fine trasmissione: quello dell'ultimo Tick
        private DateTime _now;
        private DateTime DateTimeNow() => _now;

        private void Analyse(DateTime now, bool fromTick)
        {
            _now = now;
            if (_st != St.Listen) return;
            string text = _rx.ToString();
            var words = Words(text);
            // nome e QTH solo dalle parole finite (il decodificatore scrive una lettera alla volta)
            _full = text.Length > 0 && char.IsWhiteSpace(text[^1]) ? words : words.Take(Math.Max(0, words.Count - 1)).ToList();
            bool quiet = _lastRx != DateTime.MinValue && now - _lastRx >= Quiet;
            bool over = words.Count > 0 && words[^1] is "K" or "KN" or "BK" or "AR" or "+" or "<AR>" or "<KN>" or "PSE" or "EE" or "TU";
            bool done = quiet || over;

            switch (_want)
            {
                case Want.Reply:
                {
                    // nominativo scelto con un clic: si va avanti quando lui (o qualcuno che chiama me) ha finito
                    if (_picked)
                    {
                        if (done && (Has(words, Call) || Has(words, MyCall))) { SendReport(now); return; }
                        if (now > _deadline && (_lastRx == DateTime.MinValue || quiet)) Stop("wait-you");
                        break;
                    }
                    var (call, sure) = ReplyCall(words);
                    if (call.Length > 0 && sure)
                    {
                        if (Call != call) { Call = call; Maybe = ""; Why = "found"; Changed?.Invoke(); }
                        if (done) { SendReport(now); return; }
                    }
                    else if (call.Length > 0 && Maybe != call) { Maybe = call; Why = "maybe"; _deadline = Max(_deadline, now + TimeSpan.FromSeconds(20)); Changed?.Invoke(); }
                    if (now > _deadline && (_lastRx == DateTime.MinValue || quiet))
                    {
                        if (Maybe.Length > 0) { Stop("maybe-stop"); return; }
                        if (_calls < MaxCalls) SendCq(now);
                        else Stop("no-reply");
                    }
                    break;
                }
                case Want.Answer:
                {
                    // risponde a me (il mio nominativo) e mi dà il rapporto
                    bool me = Has(words, MyCall);
                    string rst = Report(words);
                    bool other = words.Any(w => w != Call && w != MyCall && IsCallWord(w) && (InDatabase(w) || words.Count(x => x == w) >= 2));
                    if (rst.Length > 0 && (me || !other))
                    {
                        if (RstRcvd != rst) { RstRcvd = rst; RstRaw = RawReport(words); Why = "got-report"; Changed?.Invoke(); }
                        ReadNameQth(words);
                        if (done) { SendReport(now); return; }
                    }
                    if (now > _deadline && (_lastRx == DateTime.MinValue || quiet))
                    {
                        if (me && rst.Length == 0 && !_agnSent) { _agnSent = true; Send("AGN?", now, () => { Why = "wait-answer"; Listen(Want.Answer, DateTimeNow(), ReplyWait); }); Why = "agn"; return; }
                        if (_calls < MaxCalls) SendCall(now);
                        else Stop(other ? "other" : "no-answer");
                    }
                    break;
                }
                case Want.Report:
                {
                    string rst = Report(words);
                    if (rst.Length > 0)
                    {
                        if (RstRcvd != rst) { RstRcvd = rst; RstRaw = RawReport(words); Why = "got-report"; Changed?.Invoke(); }
                        ReadNameQth(words);
                        if (done) { SendFinal(now); return; }
                        break;
                    }
                    // mi chiede di ripetere (CPY? AGN? QTH? NAME?…): ripeto il passo 3 una volta
                    if (done && !_agnSent && Asks(words))
                    {
                        _agnSent = true; Why = "asks"; SendReport(now); return;
                    }
                    if (now > _deadline && (_lastRx == DateTime.MinValue || quiet))
                    {
                        if (!_agnSent) { _agnSent = true; Why = "agn"; Send("AGN?", now, () => { Step = 4; Why = "wait-report"; Listen(Want.Report, DateTimeNow(), ReportWait); }); return; }
                        Stop("no-report");
                    }
                    break;
                }
                case Want.Bye:
                {
                    // dopo il mio rapporto: aspetto i suoi saluti; se chiede CPY?, AGN?, QTH?… ripeto il passo 3 una volta
                    if (words.Count > 0) ReadNameQth(words);
                    if (done && words.Count > 0)
                    {
                        bool bye = words.Any(w => w.Trim('?', '.', ',') is "73" or "TU" or "EE" or "TNX" or "GB" or "GL" or "SK" or "<SK>" or "CUAGN" or "CUL");
                        if (Asks(words) && !bye)
                        {
                            if (!_cpySent) { _cpySent = true; Why = "asks"; SendReport(now); return; }
                            Stop("wait-you"); return;
                        }
                        SendFinal(now); return;
                    }
                    if (now > _deadline && (_lastRx == DateTime.MinValue || quiet)) Stop("no-bye");
                    break;
                }
            }
        }

        private static DateTime Max(DateTime a, DateTime b) => a > b ? a : b;

        /// <summary>Mi chiede di ripetere: CPY?, AGN?, QTH?, NAME?, RST?, ?…</summary>
        public static bool Asks(List<string> words) =>
            words.Any(w => w is "?" or "AGN" or "AGN?" or "CPY?" or "CPY" or "QTH?" or "NAME?" or "NM?" or "OP?" or "RST?" or "RPT" or "RPT?" or "PSE?" or "QRZ?" || (w.Length > 1 && w.EndsWith('?') && w.Length <= 5 && !w.StartsWith("HW")));

        private static readonly HashSet<string> NameSkip = new(StringComparer.Ordinal) { "IS", "HR", "HERE", "=", "BT", "<BT>", "NAME", "OP", "ES", "ID" };
        private static readonly HashSet<string> NotNames = new(StringComparer.Ordinal) { "QTH", "K", "KN", "BK", "HW", "HW?", "UR", "RST", "TNX", "TU", "CPY", "CPY?", "DE", "AR", "SK", "PSE", "FB", "GM", "GA", "GE", "GN", "OM", "DR", "ES", "RIG", "ANT", "WX", "CQ", "BT", "AGN", "QSL", "NR", "NC" };
        private static readonly HashSet<string> QthStop = new(StringComparer.Ordinal) { "BT", "<BT>", "=", "K", "KN", "BK", "HW", "HW?", "ES", "OP", "NAME", "NM", "RIG", "WX", "ANT", "UR", "RST", "TNX", "TU", "73", "CPY", "CPY?", "PSE", "AR", "SK", "+", "DE", "GM", "GA", "GE", "PWR", "TEMP", "HR", "QTH" };

        /// <summary>Legge il suo nome (dopo OP / NAME / NM) e il suo QTH (dopo QTH), se non li ho già.</summary>
        private List<string> _full = new();

        private void ReadNameQth(List<string> _)
        {
            var (name, qth) = NameQth(_full, MyCall, Call);
            bool ch = false;
            if (HisName.Length == 0 && name.Length > 0) { HisName = name; ch = true; }
            // il QTH arriva una parola alla volta: LIBERTY, poi LIBERTY NC
            if (qth.Length > HisQth.Length && qth.StartsWith(HisQth, StringComparison.Ordinal)) { HisQth = qth; ch = true; }
            if (ch) Changed?.Invoke();
        }

        /// <summary>Nome e QTH in un passaggio CW: «OP JOHN QTH LIBERTY NC BK» → (JOHN, LIBERTY NC).</summary>
        public static (string name, string qth) NameQth(List<string> words, string myCall = "", string hisCall = "")
        {
            string name = "", qth = "";
            for (int i = 0; i < words.Count; i++)
            {
                string w = words[i].Trim('.', ',');
                bool nameKey = w is "OP" or "NAME" or "NM";
                bool qthKey = w == "QTH" || (w.Length <= 5 && w.Length > 3 && w.EndsWith("QTH"));
                if (nameKey && name.Length == 0)
                {
                    int j = i + 1;
                    while (j < words.Count && NameSkip.Contains(words[j])) j++;
                    if (j < words.Count)
                    {
                        string n = words[j].Trim('.', ',');
                        if (n.Length >= 2 && n.Length <= 12 && n.All(char.IsAsciiLetterUpper) && !NotNames.Contains(n)) name = n;
                    }
                }
                else if (qthKey && qth.Length == 0)
                {
                    int j = i + 1;
                    while (j < words.Count && words[j] is "IS" or "HR" or "=" or "NR" or "IN") j++;
                    var parts = new List<string>();
                    for (; j < words.Count && parts.Count < 3; j++)
                    {
                        string q = words[j].Trim('.', ',');
                        if (QthStop.Contains(q) || q.Contains('?') || q.Length == 0 || !q.All(c => char.IsAsciiLetterOrDigit(c) || c == '-')) break;
                        if (q == myCall || q == hisCall || ReportWord(q).Length > 0) break;
                        if (parts.Count > 0 && q == parts[0]) break; // ripetuto: LIBERTY NC LIBERTY NC
                        parts.Add(q);
                    }
                    if (parts.Count > 0) qth = string.Join(" ", parts);
                }
            }
            return (name, qth);
        }

        // ---- lettura del testo

        public static List<string> Words(string text) =>
            text.ToUpperInvariant().Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).ToList();

        private static readonly HashSet<string> NotCalls = new(StringComparer.Ordinal) { "5NN", "599", "TU", "73", "CQ", "DE", "UR", "RST", "BK", "AGN", "TEST" };

        private bool IsCallWord(string w)
        {
            w = w.Trim('/', '?', '.', ',');
            if (w.Length < 3 || NotCalls.Contains(w) || ReportWord(w).Length > 0) return false;
            if (!w.Any(char.IsAsciiDigit) || !w.Any(char.IsAsciiLetter)) return false;
            if (string.Equals(w, MyCall, StringComparison.OrdinalIgnoreCase)) return false;
            return IsCall(w);
        }

        private bool Has(List<string> words, string call) =>
            call.Length > 0 && words.Any(w => string.Equals(w.Trim('/', '?', '.', ','), call, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Chi risponde al CQ: un nominativo valido diverso dal mio. Sicuro se è nel database, se arriva due volte,
        /// se c'è anche il mio nominativo o se viene dopo «DE»; altrimenti è solo un «forse».
        /// </summary>
        public (string call, bool sure) ReplyCall(List<string> words)
        {
            bool me = Has(words, MyCall);
            string best = ""; int bestScore = 0;
            for (int i = 0; i < words.Count; i++)
            {
                string w = words[i].Trim('/', '?', '.', ',');
                if (!IsCallWord(w)) continue;
                int score = 1;
                if (InDatabase(w)) score += 2;
                if (words.Count(x => x.Trim('/', '?', '.', ',') == w) >= 2) score += 2;
                if (i > 0 && words[i - 1] == "DE") score += 2;
                if (me) score += 2;
                if (score > bestScore) { best = w; bestScore = score; }
            }
            return (best, bestScore >= 3);
        }

        /// <summary>Il rapporto ricevuto (599, 5NN, 579…) normalizzato in cifre; "" se non c'è.</summary>
        public static string Report(List<string> words)
        {
            foreach (var w in words)
            {
                string r = ReportWord(w);
                if (r.Length > 0) return r;
            }
            return "";
        }

        private static string RawReport(List<string> words) => words.Select(w => w.Trim('/', '?', '.', ',')).FirstOrDefault(w => ReportWord(w).Length > 0) ?? "";

        private static readonly Regex CallRx = new(@"^(?:[A-Z0-9]{1,4}/)?[A-Z0-9]{1,3}[0-9][A-Z0-9]{0,3}[A-Z](?:/[A-Z0-9]{1,4})?$", RegexOptions.Compiled);

        /// <summary>Ha la forma di un nominativo (anche se non è nel database né in cty.dat): R85ZKP sì, 5NN, 599, TU no.</summary>
        public static bool LooksLikeCall(string w)
        {
            w = (w ?? "").Trim('/', '?', '.', ',').ToUpperInvariant();
            return w.Length >= 3 && w.Length <= 14 && ReportWord(w).Length == 0 && CallRx.IsMatch(w);
        }

        private static readonly Regex RstRx = new(@"^[1-5][1-9N][1-9N]$", RegexOptions.Compiled);

        private static string ReportWord(string w)
        {
            w = w.Trim('/', '?', '.', ',').ToUpperInvariant();
            // 5NN, 599, 57N; anche «ENN» (E al posto di 5 non si usa: niente)
            if (!RstRx.IsMatch(w)) return "";
            return w.Replace('N', '9');
        }
    }
}
