// CWK PRO — CQ automatico su F1 (Daniel DA6NEL; idea di Rien PA7RA)
// ICOM IC-7760 integration: JI0VIF.
// SPDX-License-Identifier: GPL-3.0-or-later
//
// La logica è in HfSunSdr.Morse.CqRepeat (senza interfaccia, lingua né radio).
// Qui solo il collegamento: ↻ piccolo nel tasto F1 (o Ctrl + F1), riga verde sopra le macro, barra della pausa nel tasto,
// e i punti in cui l'automatico si ferma.

using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using HfSunSdr.Morse;

namespace HfSunSdr.App
{
    public sealed partial class MainWindow
    {
        private readonly CqRepeat _cq = new();
        private readonly CqListen _cqHeard = new();
        private DateTime _cqHoldUntilUtc;
        private long _cqFreq;
        private bool _cqSending, _cqSawTx, _cqInFlight;
        private IcomClient? _cqRadio;
        private string? _cqMode;
        private CancellationTokenSource? _cqCts;
        private Task<bool>? _cqSendTask;
        private int _cqManualSendPending;
        private DateTime _cqSentAt;
        private ToggleButton _cqToggle = null!;
        private Border _cqProgress = null!, _cqBar = null!;
        private Grid _cqTrack = null!;
        private TextBlock _cqTitle = null!, _cqText = null!, _cqHelp = null!;
        private Button _cqStop = null!;
        private Path _cqIcon = null!;
        private DateTime _cqBarUntil;

        private static readonly IBrush CqGreen = new SolidColorBrush(Color.FromRgb(0x3F, 0xB9, 0x50));
        private static readonly IBrush CqBg = new SolidColorBrush(Color.FromRgb(0x07, 0x17, 0x0C));
        private static readonly IBrush CqLine = new SolidColorBrush(Color.FromRgb(0x23, 0x86, 0x36));
        private static readonly IBrush CqF1Bg = new SolidColorBrush(Color.FromRgb(0x0B, 0x1F, 0x10));
        private static readonly IBrush CqAmber = new SolidColorBrush(Color.FromRgb(0xD2, 0x99, 0x22));
        private static readonly IBrush CqAmberBg = new SolidColorBrush(Color.FromRgb(0x1C, 0x14, 0x05));
        private static readonly IBrush CqAmberLine = new SolidColorBrush(Color.FromRgb(0x9E, 0x6A, 0x03));

        /// <summary>Freccia circolare (↻) disegnata: uguale con ogni carattere.</summary>
        private static Path LoopIcon(IBrush brush, double size, double stroke) => new()
        {
            Data = Geometry.Parse("M21,12 A9,9 0 1 1 18,5.3 M21,3 L21,9 L15,9"),
            Stroke = brush, StrokeThickness = stroke, StrokeLineCap = PenLineCap.Round, StrokeJoin = PenLineJoin.Round,
            Width = size, Height = size, Stretch = Stretch.Uniform,
        };

        /// <summary>Altezza del ↻: quella delle maiuscole del carattere delle macro (≈ 0,72 × dimensione).</summary>
        private double CqIconSize => Math.Max(6, Math.Round(Math.Clamp(_s.MacroFontSize, 8, 28) * 0.72));

        /// <summary>Il posto di F1: il tasto della macro, a destra il ↻, in basso la barra della pausa.</summary>
        private Control BuildCqSlot(Button f1)
        {
            f1.Padding = new Thickness(4, 1, 18, 1);
            _cqToggle = new ToggleButton
            {
                MinWidth = 0, MinHeight = 0, Padding = new Thickness(0), CornerRadius = new CornerRadius(2),
                Background = Brushes.Transparent, BorderThickness = new Thickness(0),
                HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 5, 0),
                HorizontalContentAlignment = HorizontalAlignment.Center, VerticalContentAlignment = VerticalAlignment.Center,
            };
            foreach (var k in new[] { "ToggleButtonBackgroundChecked", "ToggleButtonBackgroundCheckedPointerOver", "ToggleButtonBackgroundCheckedPressed", "ToggleButtonBackgroundPointerOver", "ToggleButtonBackgroundPressed", "ToggleButtonBorderBrushChecked", "ToggleButtonBorderBrushCheckedPointerOver", "ToggleButtonBorderBrushPointerOver" })
                _cqToggle.Resources[k] = Brushes.Transparent;
            ToolTip.SetTip(_cqToggle, Lang.T("CQ automatico: ripete F1 con una pausa d'ascolto (Ctrl + F1). Esc ferma",
                "CQ automatic: repeats F1 with a listening pause (Ctrl + F1). Esc stops",
                "CQ automático: repite F1 con una pausa de escucha (Ctrl + F1). Esc detiene",
                "CQ automatique : répète F1 avec une pause d'écoute (Ctrl + F1). Échap arrête",
                "Авто-CQ: повторяет F1 с паузой для приёма (Ctrl + F1). Esc останавливает",
                "CQ-Automatik: wiederholt F1 mit Hörpause (Strg + F1). Esc stoppt"));
            _cqToggle.Click += (_, _) => ToggleCq();
            _cqProgress = new Border { Height = 2, Width = 0, HorizontalAlignment = HorizontalAlignment.Left, Background = CqGreen };
            _cqTrack = new Grid { Height = 2, IsHitTestVisible = false, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(6, 0, 6, 2), IsVisible = false, ClipToBounds = true };
            _cqTrack.Children.Add(_cqProgress);
            var slot = new Grid { Margin = f1.Margin };
            f1.Margin = new Thickness(0);
            slot.Children.Add(f1);
            slot.Children.Add(_cqToggle);
            slot.Children.Add(_cqTrack);
            _cq.SendRequested += CqSend;
            _cq.Stopped += CqStopped;
            _cq.Changed += UpdateCqLook;
            UpdateCqLook();
            return slot;
        }

        /// <summary>Riga sottile sopra le macro: chiamata, tempo, Stop.</summary>
        private Control BuildCqBar()
        {
            _cqIcon = LoopIcon(CqGreen, 11, 1.6);
            _cqTitle = new TextBlock { FontSize = 12, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 8, 0) };
            _cqText = new TextBlock { FontFamily = Mono, FontSize = 12, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
            _cqHelp = new TextBlock { FontSize = 10, Foreground = Brushes.Gray, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 8, 0), TextTrimming = TextTrimming.CharacterEllipsis };
            _cqStop = new Button { Content = "Stop", FontSize = 11, FontWeight = FontWeight.SemiBold, Padding = new Thickness(8, 0), MinHeight = 0, Background = new SolidColorBrush(Color.FromRgb(150, 40, 40)), Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center };
            _cqStop.Click += (_, _) => { if (_cq.Active) _cq.Stop(CqRepeat.StopReason.User); else HideCqBar(); };
            var dock = new DockPanel();
            DockPanel.SetDock(_cqIcon, Dock.Left); DockPanel.SetDock(_cqTitle, Dock.Left);
            DockPanel.SetDock(_cqStop, Dock.Right); DockPanel.SetDock(_cqHelp, Dock.Right);
            dock.Children.AddRange(new Control[] { _cqIcon, _cqTitle, _cqStop, _cqHelp, _cqText });
            _cqBar = new Border { Child = dock, CornerRadius = new CornerRadius(3), BorderThickness = new Thickness(1), Padding = new Thickness(6, 2, 3, 2), Margin = new Thickness(1, 3, 1, 0), IsVisible = false };
            return _cqBar;
        }

        // IC-7760 first: allow idle MIDI paddle; do not automate SPLIT, SUB, DUAL-W or XFC.
        private bool CqRadioAllowed(IcomClient radio) =>
            HfSunSdr.Brand.OnlyIcom && radio.SupportsSmartCw &&
            ReferenceEquals(_engine.Tci, radio) &&
            radio.RemotePaddleStateAllowed && !radio.RemotePaddleTxBlocked &&
            !radio.Split && !radio.DualWatch && !_remotePaddleStopping &&
            _remotePaddleWindow == null;

        private bool CqRadioUnchanged(IcomClient radio) =>
            CqRadioAllowed(radio) && radio.Modulation == _cqMode &&
            _cqFreq > 0 && Math.Abs(radio.FreqA - _cqFreq) <= 100;

        // Called after every awaited setup step, immediately before sending CW.
        private bool CqMaySend(CancellationToken token, HfSunSdr.Rig.IRadio t) =>
            !token.CanBeCanceled ||
            (!token.IsCancellationRequested && _cq.Active &&
             t is IcomClient radio && ReferenceEquals(_cqRadio, radio) &&
             CqRadioUnchanged(radio));

        private bool CqDispatchPending => _cqSendTask is { IsCompleted: false };

        private void ToggleCq()
        {
            if (!HfSunSdr.Brand.OnlyIcom || _cqToggle == null) return;
            if (_cq.Active) { _cq.Stop(CqRepeat.StopReason.User); return; }

            if (_engine.Tci is not IcomClient radio || !CqRadioAllowed(radio))
            {
                Flash("Auto CQ: use IC-7760 MAIN CW, SPLIT/DUAL-W/XFC OFF, paddle idle", 5, error: true);
                UpdateCqLook();
                return;
            }
            if (radio.CwRxDecodeBusy || !_engine.TxQueueEmpty ||
                _engine.IcomMacroSequenceActive || _txSeq != null || CqDispatchPending ||
                _cqManualSendPending != 0)
            {
                Flash("Auto CQ: CW transmission busy", 4, error: true);
                UpdateCqLook();
                return;
            }
            if (_macroPanel.IsVisible || _shiftBank ||
                !string.IsNullOrWhiteSpace(_tx.Text) ||
                string.IsNullOrWhiteSpace(_s.ActiveMacros[0].Text))
            {
                Flash("Auto CQ: set F1 to CQ and clear the send field first", 5, error: true);
                UpdateCqLook();
                return;
            }
            if (AutoOn) AutoOff();
            _cqRadio = radio;
            _cqMode = radio.Modulation;
            _cqFreq = radio.FreqA;
            _cqHeard.Clear();
            _cq.Pause = TimeSpan.FromSeconds(Math.Clamp(_s.CqPauseS, 2, 60));
            _cq.MaxCalls = Math.Clamp(_s.CqMaxCalls, 1, 99);
            _cq.MaxTime = TimeSpan.FromMinutes(Math.Clamp(_s.CqMaxMin, 1, 60));
            _cq.StopOnAnswer = _s.CqStopOnAnswer;
            _cqCts?.Dispose();
            _cqCts = new CancellationTokenSource();
            _cq.Start(DateTime.UtcNow);
        }

        // Reuse the normal F1 expansion and ICOM CW send path.
        private void CqSend()
        {
            if (_cqRadio is not { } radio || !CqRadioUnchanged(radio) ||
                radio.CwRxDecodeBusy || !_engine.TxQueueEmpty ||
                _engine.IcomMacroSequenceActive || _txSeq != null || CqDispatchPending ||
                _cqManualSendPending != 0)
            {
                _cq.Stop(CqRepeat.StopReason.TxFailed);
                return;
            }

            _cqSawTx = false;
            _cqInFlight = true;
            _cqSentAt = DateTime.UtcNow;
            _cqSendTask = null;
            _cqSending = true;
            try { SendMacro(0); } finally { _cqSending = false; }
            // An empty/invalid macro may never reach SendText.
            if (_cqSendTask == null) _cq.Stop(CqRepeat.StopReason.TxFailed);
        }

        private async Task<bool> CqDispatchAsync(string text, CancellationToken token)
        {
            try { return await SendTextCoreAsync(text, token); }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Log("AUTO CQ: " + ex.Message);
                return false;
            }
        }

        // Even manual F1 ends repeat: it is a normal, single macro again.
        private void CqOtherSend()
        {
            if (_cq.Active && !_cqSending) _cq.Stop(CqRepeat.StopReason.OtherMacro);
        }

        private void CqTick(bool txBusy, string newText)
        {
            if (_cqBar == null) return;
            var now = DateTime.UtcNow;
            if (_cq.Active)
            {
                if (_cqRadio is not { } radio || !CqRadioAllowed(radio))
                { _cq.Stop(CqRepeat.StopReason.TxFailed); return; }

                if (radio.Modulation != _cqMode || Math.Abs(radio.FreqA - _cqFreq) > 100)
                { _cq.Stop(CqRepeat.StopReason.Tuned); return; }

                if (_cq.Current == CqRepeat.Phase.Waiting && now - _cq.StartedUtc >= _cq.MaxTime)
                { _cq.Stop(CqRepeat.StopReason.MaxTime); return; }

                // The software queue alone is not proof of RF TX (BK-IN may be off).
                // Wait for actual CAT TX and for both queue and radio to become idle.
                bool busy = txBusy || radio.CwRxDecodeBusy ||
                            _engine.IcomMacroSequenceActive || _txSeq != null;

                if (_cq.Current == CqRepeat.Phase.Sending)
                {
                    if (radio.Trx) _cqSawTx = true;
                    if (_cqSendTask is { IsCompleted: true } sent &&
                        (!sent.IsCompletedSuccessfully || !sent.Result))
                    { _cq.Stop(CqRepeat.StopReason.TxFailed); return; }

                    if (!_cqSawTx && now - _cqSentAt >= TimeSpan.FromSeconds(5))
                    { _cq.Stop(CqRepeat.StopReason.TxFailed); return; }

                    if (_cqSawTx && _cqSendTask is { IsCompletedSuccessfully: true } &&
                        !busy)
                    {
                        _cqInFlight = false;
                        _cqHeard.Clear();
                        _cqHoldUntilUtc = now + _cq.Pause + _cqHeard.MaxHold;
                        _cq.TxFinished(now);
                    }
                }
                else if (_cq.Current == CqRepeat.Phase.Waiting)
                {
                    // Unexpected TX, e.g. a hand key on the radio: never queue another CQ.
                    if (busy) { _cq.Stop(CqRepeat.StopReason.OtherMacro); return; }
                    _cqHeard.Add(newText, now);
                }

                if (_cq.Current == CqRepeat.Phase.Waiting)
                {
                    bool pending = _engine.Pending is { } rx &&
                                   !string.IsNullOrWhiteSpace(rx.text);

                    bool finished = _cqHeard.Finished(now, pending);
                    string complete = _cqHeard.Complete(now, pending);
                    string sentText = _s.Expand(_s.ActiveMacros[0].Text);

                    string? FindAnswer(string text, bool done)
                    {
                        var call = CqListen.Answer(
                            StripOwnCall(text), _engine.Calls, done,
                            c => !NearOwnCall(c) &&
                                 _engine.Cty?.Check(c).Valid != false,
                            sentText);

                        return call != null && !NearOwnCall(call)
                            ? call : null;
                    }

                    _cq.Heard(complete, now,
                        text => FindAnswer(text, finished));

                    if (!_cq.Active) return;

                    if (_cq.PauseLeft(now) == TimeSpan.Zero)
                    {
                        if (_cq.StopOnAnswer &&
                            now < _cqHoldUntilUtc &&
                            !finished)
                        {
                            UpdateCqLook();
                            return;
                        }

                        // Final check before another CQ.
                        _cq.Heard(complete, now,
                            text => FindAnswer(text, true));

                        if (!_cq.Active) return;

                        _cq.Tick(now);
                    }
                }
                UpdateCqLook();
            }
            else if (_cqBar.IsVisible && now > _cqBarUntil) HideCqBar();
        }

        /// <summary>Il proprio nominativo, anche letto male mentre si trasmette (DA6NED per DA6NEL), non è una risposta.</summary>
        private string StripOwnCall(string text)
        {
            if (_s.MyCall.Length < 3) return text;
            var sb = new StringBuilder();
            foreach (var w in text.Split(' ', '\n', '\r', '\t'))
                if (w.Length > 0 && !NearOwnCall(w)) sb.Append(w).Append(' ');
            return sb.ToString();
        }

        /// <summary>Uguale al proprio nominativo o diverso di un solo carattere (scambiato, in più o in meno).</summary>
        private bool NearOwnCall(string w)
        {
            string a = w.Trim().ToUpperInvariant(), b = _s.MyCall.ToUpperInvariant();
            if (b.Length < 3 || Math.Abs(a.Length - b.Length) > 1) return false;
            int i = 0, j = 0, diff = 0;
            while (i < a.Length && j < b.Length)
            {
                if (a[i] == b[j]) { i++; j++; continue; }
                if (++diff > 1) return false;
                if (a.Length > b.Length) i++; else if (b.Length > a.Length) j++; else { i++; j++; }
            }
            return diff + (a.Length - i) + (b.Length - j) <= 1;
        }

        private void CqStopped(CqRepeat.StopReason r)
        {
            // Cancel pending async preparation as well as a CQ already in the radio.
            bool cut = _cqInFlight;
            _cqInFlight = false;
            _cqCts?.Cancel();
            if (cut)
            {
                _txSeq?.Cancel();
                if (_cqRadio is { } radio && ReferenceEquals(_engine.Tci, radio))
                    _ = radio.StopCwAsync();
            }
            _cqRadio = null;
            try
            {
                string dir = System.IO.Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "CWK-ICOM", "Logs");

                System.IO.Directory.CreateDirectory(dir);

                string heard = _cqHeard.Text
                    .Replace("\r", " ").Replace("\n", " ");

                string line =
                    $"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC | " +
                    $"Reason={r} | Calls={_cq.Calls} | " +
                    $"Answer={_cq.AnswerCall} | RX={heard}";

                string logPath = System.IO.Path.Combine(dir, "AutoCQ.log");

                if (System.IO.File.Exists(logPath) &&
                    new System.IO.FileInfo(logPath).Length >= 1024 * 1024)
                {
                    System.IO.File.Move(
                        logPath, logPath + ".old", true);
                }

                System.IO.File.AppendAllText(
                    logPath, line + Environment.NewLine);
            }
            catch
            {
                // Diagnostic logging must not affect TX safety.
            }
            if (r == CqRepeat.StopReason.Answer)
            {
                _call.Text = _cq.AnswerCall;
                ShowCqBar(Lang.T("CQ automatico finito", "CQ automatic ended", "CQ automático terminado", "CQ automatique terminé", "Авто-CQ завершён", "CQ-Automatik beendet"),
                    Lang.T($"dopo la {_cq.Calls}ª chiamata: risposta di {_cq.AnswerCall}", $"after call {_cq.Calls}: answer from {_cq.AnswerCall}", $"tras la llamada {_cq.Calls}: respuesta de {_cq.AnswerCall}",
                        $"après l'appel {_cq.Calls} : réponse de {_cq.AnswerCall}", $"после вызова {_cq.Calls}: ответ от {_cq.AnswerCall}", $"nach dem {_cq.Calls}. Ruf: Antwort von {_cq.AnswerCall}"),
                    Lang.T("il nominativo è nella casella", "the callsign is in the box", "el indicativo está en la casilla", "l'indicatif est dans la case", "позывной в поле", "Rufzeichen steht im Feld"),
                    amber: true, seconds: 20);
            }
            else
            {
                string why = r switch
                {
                    CqRepeat.StopReason.MaxCalls => Lang.T($"{_cq.Calls} chiamate fatte", $"{_cq.Calls} calls made", $"{_cq.Calls} llamadas hechas", $"{_cq.Calls} appels faits", $"{_cq.Calls} вызовов сделано", $"{_cq.Calls} Rufe gesendet"),
                    CqRepeat.StopReason.MaxTime => Lang.T("tempo massimo raggiunto", "maximum time reached", "tiempo máximo alcanzado", "durée maximale atteinte", "достигнуто максимальное время", "Höchstdauer erreicht"),
                    CqRepeat.StopReason.Typing => Lang.T("testo digitato", "text typed", "texto escrito", "texte saisi", "введён текст", "Text getippt"),
                    CqRepeat.StopReason.OtherMacro => Lang.T("altra macro", "other macro", "otra macro", "autre macro", "другой макрос", "anderes Makro"),
                    CqRepeat.StopReason.Logged => Lang.T("QSO registrato", "QSO logged", "QSO registrado", "QSO enregistré", "QSO записан в журнал", "QSO geloggt"),
                    CqRepeat.StopReason.Tuned => Lang.T("frequenza cambiata", "frequency changed", "frecuencia cambiada", "fréquence changée", "частота изменена", "Frequenz verstellt"),
                    CqRepeat.StopReason.TxFailed => "TX not confirmed / radio unavailable (check BK-IN and CAT)",
                    _ => Lang.T("fermato", "stopped", "detenido", "arrêté", "остановлен", "gestoppt"),
                };
                HideCqBar();
                Flash(Lang.T($"CQ automatico finito: {why}", $"CQ automatic ended: {why}", $"CQ automático terminado: {why}", $"CQ automatique terminé : {why}", $"Авто-CQ завершён: {why}", $"CQ-Automatik beendet: {why}"), 6, error: r == CqRepeat.StopReason.TxFailed);
            }
            UpdateCqLook();
        }

        private void ShowCqBar(string title, string text, string help, bool amber, double seconds)
        {
            _cqTitle.Text = title;
            _cqTitle.Foreground = amber ? CqAmber : CqGreen;
            _cqIcon.Stroke = amber ? CqAmber : CqGreen;
            _cqText.Text = text;
            _cqHelp.Text = help;
            _cqBar.Background = amber ? CqAmberBg : CqBg;
            _cqBar.BorderBrush = amber ? CqAmberLine : CqLine;
            _cqStop.IsVisible = !amber;
            _cqBar.IsVisible = true;
            _cqBarUntil = seconds > 0 ? DateTime.UtcNow.AddSeconds(seconds) : DateTime.MaxValue;
        }

        private void HideCqBar() { if (_cqBar != null) _cqBar.IsVisible = false; }

        /// <summary>Tasto, barra e riga secondo lo stato.</summary>
        private void UpdateCqLook()
        {
            if (_cqToggle == null || _macroButtons[0] == null) return;
            var now = DateTime.UtcNow;
            bool on = _cq.Active;
            double sz = CqIconSize;
            _cqToggle.IsChecked = on;
            _cqToggle.IsVisible = !_shiftBank && _engine.Tci is IcomClient { SupportsSmartCw: true };   // solo sul banco normale
            _cqToggle.Width = _cqToggle.Height = sz + 6;
            _cqToggle.Content = LoopIcon(on ? CqGreen : Brushes.Gray, sz, 1.3);
            var f1 = _macroButtons[0];
            f1.Padding = new Thickness(4, 1, _cqToggle.IsVisible ? sz + 12 : 4, 1);
            if (on) { f1.BorderBrush = CqGreen; f1.BorderThickness = new Thickness(1); f1.Background = CqF1Bg; }
            else { f1.ClearValue(Button.BorderBrushProperty); f1.ClearValue(Button.BorderThicknessProperty); f1.ClearValue(Button.BackgroundProperty); }
            _cqTrack.IsVisible = on && _cq.Current == CqRepeat.Phase.Waiting;
            if (_cqTrack.IsVisible) _cqProgress.Width = Math.Max(0, _cqTrack.Bounds.Width) * _cq.PauseProgress(now);
            if (!on) return;
            int left = _cq.CallsLeft, min = (int)Math.Ceiling(_cq.TimeLeft(now).TotalMinutes), n = _cq.Calls;
            int s = (int)Math.Ceiling(_cq.PauseLeft(now).TotalSeconds);
            string text = _cq.Current == CqRepeat.Phase.Waiting
                ? Lang.T($"{n}ª chiamata · prossima tra {s} s · ancora {left} chiamate / {min} min", $"call {n} · next in {s} s · {left} calls / {min} min left", $"llamada {n} · siguiente en {s} s · quedan {left} llamadas / {min} min",
                    $"appel {n} · suivant dans {s} s · encore {left} appels / {min} min", $"вызов {n} · следующий через {s} с · осталось {left} вызовов / {min} мин", $"{n}. Ruf · nächster in {s} s · noch {left} Rufe / {min} min")
                : Lang.T($"{n}ª chiamata in trasmissione · ancora {left} chiamate / {min} min", $"sending call {n} · {left} calls / {min} min left", $"transmitiendo llamada {n} · quedan {left} llamadas / {min} min",
                    $"appel {n} en émission · encore {left} appels / {min} min", $"передаётся вызов {n} · осталось {left} вызовов / {min} мин", $"{n}. Ruf wird gesendet · noch {left} Rufe / {min} min");
            ShowCqBar(Lang.T("CQ automatico", "CQ automatic", "CQ automático", "CQ automatique", "Авто-CQ", "CQ-Automatik"), text,
                Lang.T("Esc, testo, altra macro o sintonia ferma", "Esc, typing, other macro or tuning stops", "Esc, escribir, otra macro o sintonizar detiene", "Échap, saisie, autre macro ou accord arrête", "Esc, ввод текста, другой макрос или перестройка останавливают", "Esc, Tippen, anderes Makro oder Abstimmen stoppt"),
                amber: false, seconds: 0);
        }
    }
}
