// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using HfSunSdr;
using HfSunSdr.Morse;

namespace HfSunSdr.App
{
    /// <summary>
    /// Modalità AUTO (come WSJT-X, in CW): tasto AUTO in alto, riquadro con i passi del QSO a destra del testo
    /// decodificato, e il mio nominativo in rosso. La logica dei passi è in <see cref="AutoQso"/>.
    /// </summary>
    public sealed partial class MainWindow
    {
        private static readonly IBrush MyCallRed = new SolidColorBrush(Color.FromRgb(255, 59, 59));
        private static readonly IBrush AutoTxBlue = new SolidColorBrush(Color.FromRgb(95, 184, 255));
        /// <summary>Quello che AUTO ha capito di lui (rapporto, nome, QTH), nel testo decodificato.</summary>
        private static readonly IBrush HeardGreen = new SolidColorBrush(Color.FromRgb(125, 255, 155));
        private static readonly IBrush HeardBack = new SolidColorBrush(Color.FromRgb(31, 59, 38));
        private static readonly IBrush AutoGreen = new SolidColorBrush(Color.FromRgb(30, 158, 74));
        private static readonly IBrush AutoDone = new SolidColorBrush(Color.FromRgb(127, 212, 146));
        private static readonly IBrush AutoTodo = new SolidColorBrush(Color.FromRgb(154, 161, 173));
        private static readonly IBrush LearnBack = new SolidColorBrush(Color.FromRgb(15, 34, 56));
        private static readonly IBrush LearnLine = new SolidColorBrush(Color.FromRgb(31, 77, 122));

        private readonly AutoQso _auto = new();
        private ToggleButton _autoBtn = null!;
        private Border _autoCard = null!;
        private StackPanel _autoSteps = null!;
        private TextBlock _autoWhy = null!;
        private bool _autoWired;

        private bool AutoOn => _autoBtn?.IsChecked == true;

        private Control BuildAutoButton()
        {
            _autoBtn = new ToggleButton { Content = "AUTO", Padding = new Thickness(7, 1), FontSize = 11 };
            foreach (var k in new[] { "ToggleButtonBackgroundChecked", "ToggleButtonBackgroundCheckedPointerOver", "ToggleButtonBackgroundCheckedPressed" })
                _autoBtn.Resources[k] = AutoGreen;
            ToolTip.SetTip(_autoBtn, Lang.T(
                "AUTO: ti aiuta nei QSO CW come WSJT-X. Acceso, premi F1 per chiamare CQ oppure fai doppio clic sul nominativo di chi chiama CQ: CWK passa il rapporto, aspetta il suo, saluta e salva nel log. Esc o Stop fermano subito",
                "AUTO: helps you in CW QSOs like WSJT-X. On, press F1 to call CQ or double-click the callsign of a station calling CQ: CWK sends the report, waits for theirs, says goodbye and logs. Esc or Stop halt at once"));
            _autoBtn.Click += (_, _) =>
            {
                if (AutoOn) { _auto.Clear(); ShowTab(0); }
                else AutoOff();
                UpdateAutoCard();
            };
            // AUTO solo in CWK for EESDR (provata solo lì)
            _autoBtn.IsVisible = HfSunSdr.Brand.OnlyExpertSdr;
            return _autoBtn;
        }

        private Control BuildAutoCard()
        {
            _autoSteps = new StackPanel { Spacing = 2, Margin = new Thickness(0, 6, 0, 0) };
            _autoWhy = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 12, Foreground = new SolidColorBrush(Color.FromRgb(217, 233, 255)) };
            var learn = new Border { Background = LearnBack, BorderBrush = LearnLine, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6), Padding = new Thickness(8, 6), Margin = new Thickness(0, 8, 0, 0), Child = _autoWhy };
            var stop = new TextBlock { FontSize = 11, Foreground = Brushes.Gray, Margin = new Thickness(0, 8, 0, 0), Text = Lang.T("Esc o Stop = ferma subito", "Esc or Stop = halt at once") };
            _autoCard = Card(new StackPanel { Children = { CardTitle("AUTO · QSO", Brushes.White), _autoSteps, learn, stop } }, CardBack);
            _autoCard.Width = 240;
            _autoCard.Margin = new Thickness(6, 4, 4, 4);
            _autoCard.VerticalAlignment = VerticalAlignment.Top;
            _autoCard.IsVisible = false;
            WireAuto();
            return _autoCard;
        }

        private void WireAuto()
        {
            if (_autoWired) return;
            _autoWired = true;
            _auto.IsCall = w => _engine.Cty?.Check(w).Valid == true;
            _auto.InDatabase = w => _engine.Calls?.Contains(w) == true;
            _auto.Transmit += t =>
            {
                if (_auto.Call.Length > 0 && !string.Equals(_s.Call, _auto.Call, StringComparison.OrdinalIgnoreCase)) _call!.Text = _auto.Call;
                SendText(t);
                // nel testo decodificato, su una riga sua: quello che ho trasmesso io; si scrive a fine trasmissione,
                // quando il decoder (che è un po' in ritardo) ha finito di scrivere quello che ha sentito prima
                if (_autoTxLine != null) AutoFlushTxLine();
                _autoTxLine = t.Trim(); _autoTxAt = DateTime.UtcNow;
                Log("AUTO TX: " + t);
            };
            _auto.Log += async (call, rst) =>
            {
                string name = _auto.HisName, qth = _auto.HisQth;
                if (!string.Equals(_s.Call, call, StringComparison.OrdinalIgnoreCase)) _call!.Text = call;
                Log($"AUTO: QSO {call} RST {_s.Rst}/{rst} {name} {qth} → log");
                await LogQsoAsync(true, rst, name, qth);
            };
            _auto.Changed += () =>
            {
                // il nominativo trovato va subito nella casella (come un doppio clic)
                if (_auto.Call.Length > 0 && !_auto.Finished && !string.Equals(_s.Call, _auto.Call, StringComparison.OrdinalIgnoreCase)) _call!.Text = _auto.Call;
                UpdateAutoCard();
                if (_auto.HisName != _heardName || _auto.HisQth != _heardQth || _auto.RstRaw != _heardRst) { _heardName = _auto.HisName; _heardQth = _auto.HisQth; _heardRst = _auto.RstRaw; RenderRx(); }
            };
        }

        private string _heardName = "", _heardQth = "", _heardRst = "";

        private bool AutoReady()
        {
            if (_s.MyCall.Trim().Length > 0) return true;
            Flash(Lang.T("Scrivi prima il tuo nominativo in ⚙ › Operatore", "First enter your callsign in ⚙ › Operator"), 6, error: true);
            return false;
        }

        private void AutoStartCq(string text)
        {
            if (!AutoReady()) return;
            AutoSetup();
            _auto.StartCq(text, DateTime.UtcNow);
            Log("AUTO: CQ");
        }

        /// <summary>Doppio clic su un nominativo con AUTO acceso: si riparte dal passo 1 con lui (anche a metà di un altro QSO).</summary>
        private void AutoPicked(string call)
        {
            if (!AutoOn || IsMe(call) || !AutoReady()) return;
            AutoCutTx();
            AutoSetup();
            _auto.StartAnswer(call, DateTime.UtcNow);
            Log("AUTO: chiamo " + call);
        }

        /// <summary>Un clic su un nominativo con AUTO acceso: da adesso AUTO lavora con lui, senza trasmettere.</summary>
        private void AutoSelect(string call)
        {
            if (!AutoOn || IsMe(call)) return;
            AutoSetup();
            _auto.SetCall(call, DateTime.UtcNow);
            Log("AUTO: lavoro con " + call);
        }

        /// <summary>Il nominativo nella casella è cambiato (clic, skimmer, scritto a mano): AUTO lavora con quello nuovo.</summary>
        private void AutoCallBoxChanged(string call)
        {
            if (!AutoOn || !AutoQso.LooksLikeCall(call) || IsMe(call) || string.Equals(call, _auto.Call, StringComparison.OrdinalIgnoreCase)) return;
            AutoSetup();
            _auto.SetCall(call, DateTime.UtcNow);
        }

        /// <summary>Clic su un passo del riquadro: AUTO rifà quel passo.</summary>
        private void AutoStepClicked(int n)
        {
            if (!AutoOn || !AutoReady()) return;
            // il CQ (passo 1 quando non c'è una stazione scelta) è la macro F1
            if (n == 1 && _auto.Mode != AutoQso.Flow.Answer && (_auto.Mode == AutoQso.Flow.Cq || _auto.Call.Length == 0))
            {
                AutoCutTx();
                AutoStartCq(_s.Expand(_s.ActiveMacros[0].Text));
                return;
            }
            // nessuna stazione in AUTO ma una nella casella: si usa quella
            if (_auto.Call.Length == 0 && _s.Call.Trim().Length > 0 && !IsMe(_s.Call)) _auto.SetCall(_s.Call, DateTime.UtcNow);
            AutoSetup();
            AutoCutTx();
            if (!_auto.DoStep(n, DateTime.UtcNow))
                Flash(Lang.T("Scegli prima la stazione: clic sul suo nominativo", "Pick the station first: click its callsign"), 5, error: true);
            else Log($"AUTO: passo {n} rifatto");
        }

        private bool IsMe(string call) => string.Equals(call.Trim(), _s.MyCall.Trim(), StringComparison.OrdinalIgnoreCase);

        private void AutoSetup()
        {
            _auto.MyCall = _s.MyCall.Trim().ToUpperInvariant();
            _auto.Rst = string.IsNullOrWhiteSpace(_s.Rst) ? "599" : _s.Rst.Trim().ToUpperInvariant();
            _auto.MyName = _s.Name.Trim();
            // macro AUTO (scheda Macro); vuote = testo di serie
            static string Or(string t, string d) => string.IsNullOrWhiteSpace(t) ? d : t;
            _auto.CallText = Or(_s.AutoCallText, AutoQso.DefaultCallText);
            _auto.AnswerReportText = Or(_s.AutoAnswerReportText, AutoQso.DefaultAnswerReportText);
            _auto.CqReportText = Or(_s.AutoCqReportText, AutoQso.DefaultCqReportText);
            _auto.ByeText = Or(_s.AutoByeText, AutoQso.DefaultByeText);
            _auto.Expand = t => _s.Expand(t);
        }

        /// <summary>Se la radio sta ancora trasmettendo il passo di prima, si ferma: parte quello nuovo.</summary>
        private void AutoCutTx()
        {
            if (_autoTxLine != null) AutoFlushTxLine();
            if (_engine.TxQueueEmpty && _engine.Tci?.Trx != true && _txSeq == null) return;
            _txSeq?.Cancel();
            _ = _engine.Tci?.StopCwAsync();
        }

        /// <summary>Trasmissione a mano (altra macro o testo) mentre AUTO lavora: AUTO si ferma.</summary>
        private void AutoManual()
        {
            if (_auto.Running) { _auto.Stop("manual"); Log("AUTO: fermato (trasmissione a mano)"); }
        }

        /// <summary>Esc, Stop o tasto AUTO spento.</summary>
        private void AutoOff()
        {
            if (_autoBtn == null) return;
            bool was = _auto.Running;
            _auto.Clear();
            _autoBtn.IsChecked = false;
            if (was) Log("AUTO: spento");
            UpdateAutoCard();
        }

        private void UpdateAutoCard()
        {
            if (_autoCard == null) return;
            _autoCard.IsVisible = AutoOn;
            if (!AutoOn) return;
            _autoSteps.Children.Clear();
            bool cq = _auto.Mode != AutoQso.Flow.Answer;
            string call = _auto.Call.Length > 0 ? _auto.Call : Lang.T("lui", "them");
            string S(int n) => _auto.Sent.TryGetValue(n, out var t) ? t : "";
            // rapporto · nome · QTH ricevuti da lui
            string got = string.Join(" · ", new[] { _auto.RstRcvd, _auto.HisName, _auto.HisQth }.Where(x => x.Length > 0));
            var steps = cq
                ? new (string title, string small)[]
                {
                    (Lang.T("Chiamo CQ", "I call CQ"), S(1)),
                    (Lang.T("Qualcuno risponde", "Someone answers"), _auto.Call.Length > 0 ? Lang.T("trovato: ", "found: ") + _auto.Call : _auto.Maybe.Length > 0 ? Lang.T("forse: ", "maybe: ") + _auto.Maybe : ""),
                    (Lang.T("Passo rapporto, nome e QTH", "I send report, name and QTH"), S(3)),
                    (Lang.T("Mi passa rapporto, nome e QTH", "They send report, name and QTH"), got),
                    (Lang.T("Saluti, 73 e log", "Goodbye, 73 and log"), S(5)),
                }
                : new (string title, string small)[]
                {
                    (Lang.T($"Chiamo {call}", $"I call {call}"), S(1)),
                    (Lang.T("Mi risponde: rapporto, nome, QTH", "They answer: report, name, QTH"), got),
                    (Lang.T("Passo rapporto, nome e QTH", "I send report, name and QTH"), S(3)),
                    (Lang.T("Saluti e 73", "Goodbye and 73"), S(4)),
                    (Lang.T("QSO nel log (con nome e QTH)", "QSO logged (with name and QTH)"), ""),
                };
            // in alto: quello che so di lui
            if (_auto.Call.Length > 0 && got.Length > 0)
            {
                var him = new TextBlock { FontSize = 12, TextWrapping = TextWrapping.Wrap, Foreground = Brushes.White };
                him.Inlines = new Avalonia.Controls.Documents.InlineCollection();
                void Part(string label, string val)
                {
                    if (val.Length == 0) return;
                    if (him.Inlines.Count > 0) him.Inlines.Add(new Avalonia.Controls.Documents.Run(" · "));
                    if (label.Length > 0) him.Inlines.Add(new Avalonia.Controls.Documents.Run(label + " "));
                    him.Inlines.Add(new Avalonia.Controls.Documents.Run(val) { FontWeight = FontWeight.Bold });
                }
                Part("", _auto.Call);
                Part(Lang.T("nome", "name"), _auto.HisName);
                Part("QTH", _auto.HisQth);
                Part(Lang.T("mi dà", "gives me"), _auto.RstRcvd);
                _autoSteps.Children.Add(new Border { Child = him, Background = new SolidColorBrush(Color.FromRgb(29, 35, 48)), BorderBrush = new SolidColorBrush(Color.FromRgb(58, 69, 96)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(5), Padding = new Thickness(6, 4), Margin = new Thickness(0, 0, 0, 3) });
            }
            int cur = _auto.Mode == AutoQso.Flow.None ? 0 : _auto.Step;
            for (int i = 0; i < steps.Length; i++)
            {
                int n = i + 1;
                bool done = _auto.Finished ? true : n < cur;
                bool now = !_auto.Finished && n == cur;
                var num = new Border
                {
                    Width = 18, Height = 18, CornerRadius = new CornerRadius(9), VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 1, 8, 0),
                    Background = now ? Brushes.White : done ? new SolidColorBrush(Color.FromRgb(30, 110, 55)) : new SolidColorBrush(Color.FromRgb(43, 49, 61)),
                    Child = new TextBlock { Text = n.ToString(), FontSize = 11, FontWeight = FontWeight.Bold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Foreground = now ? AutoGreen : Brushes.White },
                };
                var text = new StackPanel { Children = { new TextBlock { Text = steps[i].title, FontSize = 12, FontWeight = now ? FontWeight.SemiBold : FontWeight.Normal, Foreground = now ? Brushes.White : done ? AutoDone : AutoTodo, TextWrapping = TextWrapping.Wrap } } };
                if (steps[i].small.Length > 0 && (done || now))
                    text.Children.Add(new TextBlock { Text = steps[i].small, FontSize = 11, Foreground = new SolidColorBrush(Color.FromRgb(201, 206, 214)), TextWrapping = TextWrapping.Wrap });
                // ↻ a destra: un clic sul passo lo rifà
                var again = new TextBlock { Text = "↻", FontSize = 13, FontWeight = FontWeight.Bold, Foreground = Brushes.Gold, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(6, 0, 0, 0) };
                var row = new DockPanel { Children = { num, again, text } };
                DockPanel.SetDock(num, Dock.Left);
                DockPanel.SetDock(again, Dock.Right);
                var stepBox = new Border
                {
                    Child = row, CornerRadius = new CornerRadius(5), Padding = new Thickness(6, 4), Background = now ? AutoGreen : Brushes.Transparent,
                    BorderBrush = new SolidColorBrush(Color.FromRgb(58, 66, 82)), BorderThickness = new Thickness(now ? 0 : 1), Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand),
                };
                ToolTip.SetTip(stepBox, Lang.T("Clic: rifaccio questo passo (se lui non ha sentito) e AUTO riprende da qui", "Click: I redo this step (if they did not copy) and AUTO goes on from here"));
                int step = n;
                stepBox.PointerPressed += (_, e) => { e.Handled = true; AutoStepClicked(step); };
                _autoSteps.Children.Add(stepBox);
            }
            _autoWhy.Inlines = new Avalonia.Controls.Documents.InlineCollection
            {
                new Avalonia.Controls.Documents.Run(Lang.T("Cosa succede: ", "What is happening: ")) { FontWeight = FontWeight.Bold },
                new Avalonia.Controls.Documents.Run(AutoWhyText()),
            };
        }

        /// <summary>La spiegazione in parole semplici del passo attuale, per chi impara il CW.</summary>
        private string AutoWhyText()
        {
            string me = _s.MyCall.Trim().ToUpperInvariant();
            string call = _auto.Call;
            string rst = _s.Rst.Trim().Length > 0 ? _s.Rst.Trim().ToUpperInvariant() : "599";
            switch (_auto.Why)
            {
                case "cq":
                    return Lang.T($"chiamo CQ ({_auto.Calls} di {AutoQso.MaxCalls}). CQ = chiamata generale, DE = da, K = passo: chi mi sente può rispondere.",
                        $"I call CQ ({_auto.Calls} of {AutoQso.MaxCalls}). CQ = general call, DE = from, K = over: anyone who hears me may answer.");
                case "wait-reply":
                    return Lang.T($"ascolto: aspetto che qualcuno risponda con il tuo nominativo {me}.", $"listening: waiting for someone to answer with your callsign {me}.");
                case "found":
                    return Lang.T($"{call} ha sentito il tuo CQ e risponde: «{me} da {call}». Appena ha finito trasmetto il rapporto.",
                        $"{call} heard your CQ and answers: \"{me} from {call}\". As soon as they finish I send the report.");
                case "maybe":
                    return Lang.T($"forse risponde {_auto.Maybe}, ma non ne sono sicuro: se è giusto fai doppio clic sul nominativo, altrimenti aspetto.",
                        $"maybe {_auto.Maybe} is answering, but I am not sure: if it is right double-click the callsign, otherwise I wait.");
                case "maybe-stop":
                    return Lang.T($"non sono sicuro di chi ha risposto: mi fermo. Se era {_auto.Maybe}, fai doppio clic sul nominativo e continuo.",
                        $"I am not sure who answered: I stop. If it was {_auto.Maybe}, double-click the callsign and I go on.");
                case "report":
                    return Lang.T($"passo rapporto, nome e QTH: UR {rst} = il tuo segnale è {rst} ({RstWords(rst)}); OP = il mio nome; QTH = da dove trasmetto; HW CPY? = hai copiato?; K = passo a te.",
                        $"I send report, name and QTH: UR {rst} = your signal is {rst} ({RstWords(rst)}); OP = my name; QTH = where I am; HW CPY? = did you copy?; K = over.");
                case "asks":
                    return Lang.T($"{call} chiede di ripetere (CPY? = hai copiato?, AGN? = ancora, QTH? / NAME? = da dove / come ti chiami): ripeto il passo 3.",
                        $"{call} asks for a repeat (CPY? = did you copy?, AGN? = again, QTH? / NAME? = where / your name): I repeat step 3.");
                case "wait-bye":
                    return Lang.T($"ascolto: aspetto che {call} mi saluti (73, TU, EE). Se chiede CPY? o AGN? ripeto il passo 3.",
                        $"listening: waiting for {call} to say goodbye (73, TU, EE). If they ask CPY? or AGN? I repeat step 3.");
                case "no-bye":
                    return Lang.T($"{call} non ha più trasmesso: mi fermo. Clicca il passo 4 per salutare o il 3 per ripetere.",
                        $"{call} did not transmit again: I stop. Click step 4 to say goodbye or 3 to repeat.");
                case "wait-report":
                    return Lang.T($"ascolto: aspetto il rapporto di {call}.", $"listening: waiting for the report from {call}.");
                case "got-report":
                {
                    string raw = _auto.RstRaw.Length > 0 ? _auto.RstRaw : _auto.RstRcvd;
                    string nn = raw.Contains('N') ? Lang.T($" ({raw} è il modo veloce di battere {_auto.RstRcvd}: N vale 9)", $" ({raw} is the quick way to send {_auto.RstRcvd}: N means 9)") : "";
                    string nm = _auto.HisName.Length > 0 ? Lang.T($" Si chiama {_auto.HisName}", $" Their name is {_auto.HisName}") : "";
                    string qt = _auto.HisQth.Length > 0 ? Lang.T($", trasmette da {_auto.HisQth}", $", QTH {_auto.HisQth}") : "";
                    string end = nm.Length + qt.Length > 0 ? (nm.Length > 0 ? nm + qt : Lang.T(" Trasmette da " + _auto.HisQth, " QTH " + _auto.HisQth)) + "." : "";
                    return Lang.T($"{call} ti dà {raw}{nn}: {RstWords(_auto.RstRcvd)}.{end} Appena ha finito gli rispondo.",
                        $"{call} gives you {raw}{nn}: {RstWords(_auto.RstRcvd)}.{end} As soon as they finish I answer.");
                }
                case "final":
                    return Lang.T("saluto: TNX QSO = grazie del collegamento, 73 = cordiali saluti, EE = i due puntini di cortesia finali.", "goodbye: TNX QSO = thanks for the contact, 73 = best regards, EE = the two courtesy dots at the end.");
                case "logged":
                {
                    string extra = string.Join(", ", new[] { _auto.HisName, _auto.HisQth }.Where(x => x.Length > 0));
                    if (extra.Length > 0) extra = ", " + extra;
                    return Lang.T($"QSO con {call} finito e salvato nel log ({rst} dato, {_auto.RstRcvd} ricevuto{extra}). AUTO resta acceso: F1 per un nuovo CQ.",
                        $"QSO with {call} done and logged ({rst} sent, {_auto.RstRcvd} received{extra}). AUTO stays on: F1 for a new CQ.");
                }
                case "agn":
                    return Lang.T("non ho capito: chiedo AGN? = «ripeti, per favore».", "I did not get it: I ask AGN? = \"again, please\".");
                case "no-reply":
                    return Lang.T($"nessuno ha risposto a {AutoQso.MaxCalls} CQ: mi fermo. F1 per riprovare.", $"nobody answered {AutoQso.MaxCalls} CQs: I stop. F1 to try again.");
                case "no-report":
                    return Lang.T("non ho capito il suo rapporto: mi fermo. Continua tu a mano e poi premi Log QSO.", "I did not get their report: I stop. Go on by hand and then press Log QSO.");
                case "call":
                    return Lang.T($"chiamo {call} ({_auto.Calls} di {AutoQso.MaxCalls}): «{call} DE {me} {me} K» = «{call}, qui {me}, passo».",
                        $"I call {call} ({_auto.Calls} of {AutoQso.MaxCalls}): \"{call} DE {me} {me} K\" = \"{call}, this is {me}, over\".");
                case "wait-answer":
                    return Lang.T($"ascolto: aspetto che {call} risponda a te col rapporto.", $"listening: waiting for {call} to answer you with the report.");
                case "other":
                    return Lang.T($"{call} ha risposto a un'altra stazione: mi fermo. Riprova fra poco con un doppio clic.", $"{call} answered another station: I stop. Try again shortly with a double-click.");
                case "no-answer":
                    return Lang.T($"{call} non ti ha sentito dopo {AutoQso.MaxCalls} chiamate: mi fermo.", $"{call} did not hear you after {AutoQso.MaxCalls} calls: I stop.");
                case "picked":
                    return Lang.T($"hai scelto {call}: ora AUTO lavora con lui. Clicca un passo per trasmetterlo.", $"you picked {call}: AUTO now works with them. Click a step to send it.");
                case "wait-you":
                    return Lang.T($"{call} non ha ancora risposto: mi fermo. Clicca un passo per andare avanti.", $"{call} has not answered yet: I stop. Click a step to go on.");
                case "manual":
                    return Lang.T("hai trasmesso a mano: AUTO si ferma qui, continua tu.", "you transmitted by hand: AUTO stops here, go on yourself.");
                default:
                    return Lang.T("AUTO pronto. Premi F1 per chiamare CQ, oppure fai doppio clic sul nominativo di una stazione che chiama CQ.",
                        "AUTO ready. Press F1 to call CQ, or double-click the callsign of a station calling CQ.");
            }
        }

        private string? _autoTxLine;
        private DateTime _autoTxAt;

        /// <summary>Ogni 40 ms: la riga trasmessa da AUTO va nel testo quando la radio ha finito di trasmettere.</summary>
        private void AutoTick(bool busy)
        {
            if (_autoTxLine != null && !busy && DateTime.UtcNow - _autoTxAt > TimeSpan.FromSeconds(1.5)) AutoFlushTxLine();
        }

        private void AutoFlushTxLine()
        {
            if (_autoTxLine == null) return;
            if (_rxText.Length > 0 && _rxText[^1] != '\n') _rxText.Append('\n');
            _rxText.Append("▶ ").Append(_autoTxLine).Append('\n');
            _autoTxLine = null;
            RenderRx(); _rxScroll.ScrollToEnd();
        }

        /// <summary>599 → leggibilità 5, forza 9, tono 9.</summary>
        private static string RstWords(string rst)
        {
            if (rst.Length != 3) return "";
            return Lang.T($"leggibilità {rst[0]}, forza {rst[1]}, tono {rst[2]}", $"readability {rst[0]}, strength {rst[1]}, tone {rst[2]}");
        }
    }
}
