// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// Scheda delle macro ispirata a IP-TRX-CTRL (UI/KeyerWindows.cs), Copyright (C) 2026 Costantino Cerrotta IC8TEM
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using HfSunSdr.Settings;

namespace HfSunSdr.App
{
    /// <summary>
    /// Scheda MACRO: i messaggi dei tasti F1–F8 e Maiusc + F1–F8 (nome sul tasto e testo) e i dati che le macro usano
    /// ({MYCALL}, {NAME}, {RST}). Si salva da sola mentre si scrive.
    /// </summary>
    public sealed class MacroEditor : UserControl
    {
        public event Action? Changed;
        /// <summary>Salva o Annulla: si torna alla schermata di prima.</summary>
        public event Action<bool>? Done;
        private readonly AppSettings _s;
        private (string name, string text)[] _saved = Array.Empty<(string, string)>();

        /// <summary>Ricorda le macro com'erano all'apertura, per Annulla.</summary>
        public void BeginEdit()
        {
            _saved = new (string, string)[AppSettings.MacroCount];
            for (int i = 0; i < AppSettings.MacroCount; i++) _saved[i] = (_s.Macros[i].Name, _s.Macros[i].Text);
        }
        private readonly TextBox[] _names = new TextBox[AppSettings.MacroCount], _texts = new TextBox[AppSettings.MacroCount];
        private bool _loading;

        /// <summary>Riscrive i testi (dopo un cambio in ⚙ del nominativo, del nome o delle zone).</summary>
        public void Reload()
        {
            _loading = true;
            for (int i = 0; i < AppSettings.MacroCount; i++)
            {
                _names[i].Text = _s.ToFriendly(_s.Macros[i].Name);
                _texts[i].Text = _s.ToFriendly(_s.Macros[i].Text);
            }
            _loading = false;
        }

        public MacroEditor(AppSettings s)
        {
            _s = s;
            var mono = new FontFamily("Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace");
            TextBox Box(string? text)
            {
                return new TextBox { Text = text, FontFamily = mono, Padding = new Thickness(4, 1), MinHeight = 22, FontSize = 12, Margin = new Thickness(0, 1, 4, 1) };
            }
            TextBox? last = null;
            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,96,*") };
            for (int i = 0; i < AppSettings.MacroCount; i++)
            {
                int idx = i;
                g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                var l = new TextBlock { Text = i < 8 ? $"F{i + 1}" : $"⇧F{i - 7}", VerticalAlignment = VerticalAlignment.Center, FontSize = 11, Margin = new Thickness(0, i == 8 ? 8 : 0, 4, 0), Foreground = i < 8 ? Brushes.White : Brushes.LightSkyBlue };
                var n = _names[i] = Box(s.ToFriendly(s.Macros[i].Name));
                var t = _texts[i] = Box(s.ToFriendly(s.Macros[i].Text));
                n.TextChanged += (_, _) => { if (_loading) return; s.Macros[idx].Name = s.FromFriendly(n.Text ?? "").Trim(); Changed?.Invoke(); };
                t.TextChanged += (_, _) => { if (_loading) return; s.Macros[idx].Text = s.FromFriendly(t.Text ?? ""); Changed?.Invoke(); };
                t.GotFocus += (_, _) => last = t;
                Grid.SetRow(l, i); Grid.SetRow(n, i); Grid.SetRow(t, i);
                Grid.SetColumn(n, 1); Grid.SetColumn(t, 2);
                g.Children.Add(l); g.Children.Add(n); g.Children.Add(t);
            }
            // i due campi che cambiano a ogni QSO si aggiungono con un tasto, dove c'è il cursore
            var bar = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Margin = new Thickness(0, 2, 0, 4) };
            bar.Children.Add(new TextBlock { Text = Lang.T("Aggiungi nel messaggio:", "Add to the message:", "Añadir al mensaje:", "Ajouter au message :", "Добавить в сообщение:", "Zur Nachricht hinzufügen:"), FontSize = 11, Foreground = Brushes.Gray, VerticalAlignment = VerticalAlignment.Center });
            foreach (var (label, field) in new[] { (Lang.T("nominativo del corrispondente", "the other station's call", "indicativo del corresponsal", "indicatif du correspondant", "позывной корреспондента", "Rufzeichen der Gegenstation"), AppSettings.CallField), (Lang.T("numero progressivo", "serial number", "número de serie", "numéro de série", "порядковый номер", "Seriennummer"), AppSettings.SerialField) })
            {
                var b = new Button { Content = "+ " + label, FontSize = 11, Padding = new Thickness(6, 1) };
                b.Click += (_, _) =>
                {
                    var box = last ?? _texts[0];
                    int at = Math.Clamp(box.CaretIndex, 0, (box.Text ?? "").Length);
                    string txt = box.Text ?? "";
                    string ins = (at > 0 && txt[at - 1] != ' ' ? " " : "") + field + " ";
                    box.Text = txt.Insert(at, ins);
                    box.CaretIndex = at + ins.Length;
                    box.Focus();
                };
                bar.Children.Add(b);
            }
            var help = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap, FontSize = 10, Foreground = Brushes.Gray, Margin = new Thickness(0, 4, 0, 0),
                Text = Lang.T($"Scrivi i messaggi come li trasmetti: il tuo nominativo, il nome e le zone sono già quelli di ⚙. Solo {AppSettings.CallField} (la casella in basso) e {AppSettings.SerialField} (001, 002…, con il tasto Contest) cambiano a ogni QSO. ", $"Write the messages as you send them: your call, name and zones are already those in ⚙. Only {AppSettings.CallField} (the box at the bottom) and {AppSettings.SerialField} (001, 002…, with the Contest button) change every QSO. ", $"Escribe los mensajes tal como los transmites: tu indicativo, nombre y zonas ya son los de ⚙. Solo {AppSettings.CallField} (la casilla de abajo) y {AppSettings.SerialField} (001, 002…, con el botón Contest) cambian en cada QSO. ", $"Écrivez les messages comme vous les transmettez : votre indicatif, nom et zones sont déjà ceux de ⚙. Seuls {AppSettings.CallField} (la case en bas) et {AppSettings.SerialField} (001, 002…, avec le bouton Contest) changent à chaque QSO. ", $"Пишите сообщения так, как передаёте их: ваш позывной, имя и зоны уже взяты из ⚙. Только {AppSettings.CallField} (поле внизу) и {AppSettings.SerialField} (001, 002…, с кнопкой Contest) меняются в каждой связи. ", $"Schreibe die Nachrichten so, wie du sie sendest: dein Rufzeichen, Name und Zonen kommen schon aus ⚙. Nur {AppSettings.CallField} (das Feld unten) und {AppSettings.SerialField} (001, 002…, mit der Contest-Taste) ändern sich bei jedem QSO. ") +
                       Lang.T("⇧F1–⇧F8: secondo banco, con Maiusc + F1…F8 o Maiusc + clic sul tasto. ", "⇧F1–⇧F8: second bank, with Shift + F1…F8 or Shift + click on the key. ", "⇧F1–⇧F8: segundo banco, con Mayús + F1…F8 o Mayús + clic en la tecla. ", "⇧F1–⇧F8 : deuxième banque, avec Maj + F1…F8 ou Maj + clic sur la touche. ", "⇧F1–⇧F8: второй банк, Shift + F1…F8 или Shift + щелчок по кнопке. ", "⇧F1–⇧F8: zweite Bank, mit Umschalt + F1…F8 oder Umschalt + Klick auf die Taste. ") +
                       Lang.T("|SK| |KN| |AR| |BT| abbreviazioni unite; > alza e < abbassa la velocità di 2 WPM da quel punto (5NN >TU<).", "|SK| |KN| |AR| |BT| joined prosigns; > raises and < lowers the speed by 2 WPM from that point (5NN >TU<).", "|SK| |KN| |AR| |BT| prosignos unidos; > sube y < baja la velocidad 2 WPM desde ese punto (5NN >TU<).", "|SK| |KN| |AR| |BT| procédures liées ; > augmente et < diminue la vitesse de 2 WPM à partir de ce point (5NN >TU<).", "|SK| |KN| |AR| |BT| слитные служебные знаки; > повышает и < понижает скорость на 2 WPM с этого места (5NN >TU<).", "|SK| |KN| |AR| |BT| zusammengezogene Betriebszeichen; > erhöht und < senkt das Tempo ab dieser Stelle um 2 WPM (5NN >TU<).")
            };
            var save = new Button { Content = Lang.T("Salva", "Save", "Guardar", "Enregistrer", "Сохранить", "Speichern"), Padding = new Thickness(14, 4), FontSize = 13 };
            var cancel = new Button { Content = Lang.T("Annulla", "Cancel", "Cancelar", "Annuler", "Отмена", "Abbrechen"), Padding = new Thickness(14, 4), FontSize = 13 };
            save.Click += (_, _) => Done?.Invoke(true);
            cancel.Click += (_, _) =>
            {
                if (_saved.Length == AppSettings.MacroCount)
                    for (int i = 0; i < AppSettings.MacroCount; i++) { _s.Macros[i].Name = _saved[i].name; _s.Macros[i].Text = _saved[i].text; }
                Reload();
                Changed?.Invoke();
                Done?.Invoke(false);
            };
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 6, 0, 6) };
            buttons.Children.Add(save); buttons.Children.Add(cancel);
            // CQ automatico (F1): pausa, limiti, fermarsi alla risposta (Yaesu edition)
            NumericUpDown Num(int v, int min, int max) => new() { Value = v, Minimum = min, Maximum = max, Increment = 1, FormatString = "0", Width = 110, FontSize = 12, Margin = new Thickness(0, 1, 6, 1) };
            var cqPause = Num(s.CqPauseS, 2, 60); var cqCalls = Num(s.CqMaxCalls, 1, 99); var cqMin = Num(s.CqMaxMin, 1, 60);
            cqPause.ValueChanged += (_, _) => { s.CqPauseS = (int)(cqPause.Value ?? 5); Changed?.Invoke(); };
            cqCalls.ValueChanged += (_, _) => { s.CqMaxCalls = (int)(cqCalls.Value ?? 10); Changed?.Invoke(); };
            cqMin.ValueChanged += (_, _) => { s.CqMaxMin = (int)(cqMin.Value ?? 10); Changed?.Invoke(); };
            var cqAnswer = new CheckBox { IsChecked = s.CqStopOnAnswer, FontSize = 12, Content = Lang.T("Fermarsi quando qualcuno risponde (il nominativo va nella casella)", "Stop when someone answers (the callsign goes into the box)", "Detenerse cuando alguien responde (el indicativo va a la casilla)", "S'arrêter quand quelqu'un répond (l'indicatif va dans la case)", "Остановиться, когда кто-то ответит (позывной попадёт в поле)", "Stoppen, wenn jemand antwortet (Rufzeichen kommt ins Feld)") };
            cqAnswer.IsCheckedChanged += (_, _) => { s.CqStopOnAnswer = cqAnswer.IsChecked == true; Changed?.Invoke(); };
            var cqGrid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,Auto,*"), Margin = new Thickness(0, 2, 0, 0) };
            void CqRow(int r, string label, Control box, string unit)
            {
                cqGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                var l = new TextBlock { Text = label, FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
                var u = new TextBlock { Text = unit, FontSize = 11, Foreground = Brushes.Gray, VerticalAlignment = VerticalAlignment.Center };
                Grid.SetRow(l, r); Grid.SetRow(box, r); Grid.SetRow(u, r); Grid.SetColumn(box, 1); Grid.SetColumn(u, 2);
                cqGrid.Children.Add(l); cqGrid.Children.Add(box); cqGrid.Children.Add(u);
            }
            CqRow(0, Lang.T("Pausa d'ascolto", "Listening pause", "Pausa de escucha", "Pause d'écoute", "Пауза для приёма", "Hörpause"), cqPause, Lang.T("secondi dopo ogni chiamata", "seconds after each call", "segundos tras cada llamada", "secondes après chaque appel", "секунд после каждого вызова", "Sekunden nach jedem Ruf"));
            CqRow(1, Lang.T("Al massimo", "At most", "Como máximo", "Au plus", "Не более", "Höchstens"), cqCalls, Lang.T("chiamate", "calls", "llamadas", "appels", "вызовов", "Rufe"));
            CqRow(2, Lang.T("Al massimo", "At most", "Como máximo", "Au plus", "Не более", "Höchstens"), cqMin, Lang.T("minuti", "minutes", "minutos", "minutes", "минут", "Minuten"));
            var cqBox = new StackPanel { Margin = new Thickness(0, 10, 0, 0) };
            cqBox.Children.Add(new TextBlock { Text = Lang.T("CQ automatico (F1)", "CQ automatic (F1)", "CQ automático (F1)", "CQ automatique (F1)", "Авто-CQ (F1)", "CQ-Automatik (F1)"), FontSize = 13, FontWeight = FontWeight.SemiBold });
            cqBox.Children.Add(new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 10, Foreground = Brushes.Gray, Margin = new Thickness(0, 2, 0, 2),
                Text = Lang.T("Il ↻ nel tasto F1 (o Ctrl + F1) ripete F1 con una pausa d'ascolto. Esc, testo, un'altra macro, la sintonia o il log lo fermano.", "The ↻ in the F1 key (or Ctrl + F1) repeats F1 with a listening pause. Esc, typing, another macro, tuning or logging stops it.", "El ↻ de la tecla F1 (o Ctrl + F1) repite F1 con una pausa de escucha. Esc, escribir, otra macro, sintonizar o registrar lo detienen.", "Le ↻ de la touche F1 (ou Ctrl + F1) répète F1 avec une pause d'écoute. Échap, la saisie, une autre macro, l'accord ou le log l'arrêtent.", "↻ на кнопке F1 (или Ctrl + F1) повторяет F1 с паузой для приёма. Esc, ввод текста, другой макрос, перестройка или запись в журнал останавливают.", "Das ↻ in der F1-Taste (oder Strg + F1) wiederholt F1 mit Hörpause. Esc, Tippen, ein anderes Makro, Abstimmen oder Loggen stoppt.") });
            cqBox.Children.Add(cqGrid);
            cqBox.Children.Add(cqAnswer);
            var root = new StackPanel();
            root.Children.AddRange(new Control[] { bar, g, help, cqBox });
            var dock = new DockPanel();
            DockPanel.SetDock(buttons, Dock.Bottom);
            dock.Children.Add(buttons);
            dock.Children.Add(new ScrollViewer { Content = root });
            Content = dock;
        }
    }

    /// <summary>Log QSO: dati del collegamento da mandare al programma di log (Log4OM) in ADIF.</summary>
    /// <summary>Autori, licenza e componenti di terzi.</summary>
    public sealed class CreditsWindow : Window
    {
        /// <summary>Sostenitori del progetto, nell'ordine voluto da Ivan (il primo in cima): file donors.txt su GitHub, copia locale o lista interna.</summary>
        public static string[] Supporters => HfSunSdr.Update.Donors.List;

        public static Version AppVersion => typeof(CreditsWindow).Assembly.GetName().Version ?? new Version(0, 0, 0);

        /// <summary>Apre un indirizzo nel browser del sistema.</summary>
        public static void Open(Visual from, string url)
        {
            try { _ = TopLevel.GetTopLevel(from)?.Launcher.LaunchUriAsync(new Uri(url)); } catch { }
        }

        public CreditsWindow()
        {
            Title = "Credits";
            Width = 460; SizeToContent = SizeToContent.Height;
            FontSize = 12;
            CanResize = false;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            string ver = AppVersion.ToString(3);
            var p = new StackPanel { Margin = new Thickness(16), Spacing = 6 };
            TextBlock T(string s, double size = 12, FontWeight w = FontWeight.Normal, IBrush? fg = null) =>
                new() { Text = s, FontSize = size, FontWeight = w, TextWrapping = TextWrapping.Wrap, Foreground = fg ?? Brushes.White };
            var grey = new SolidColorBrush(Color.FromRgb(170, 180, 190));
            p.Children.Add(SupportWindow.Header(this, ver));
            p.Children.Add(T(HfSunSdr.Brand.OnlyExpertSdr ? Lang.T("Decodificatore, skimmer e keyer CW per SunSDR (TCI) e SunSDR MB1", "CW decoder, skimmer and keyer for SunSDR (TCI) and SunSDR MB1", "Decodificador, skimmer y manipulador CW para SunSDR (TCI) y SunSDR MB1", "Décodeur, skimmer et manipulateur CW pour SunSDR (TCI) et SunSDR MB1", "CW-декодер, скиммер и манипулятор для SunSDR (TCI) и SunSDR MB1", "CW-Decoder, Skimmer und Keyer für SunSDR (TCI) und SunSDR MB1") : HfSunSdr.Brand.OnlyRsp ? Lang.T("Decodificatore e skimmer CW per SDRplay RSP1A, da solo o insieme a una Yaesu via CAT", "CW decoder and skimmer for the SDRplay RSP1A, alone or with a Yaesu via CAT", "Decodificador y skimmer CW para SDRplay RSP1A, solo o con una Yaesu por CAT", "Décodeur et skimmer CW pour SDRplay RSP1A, seul ou avec une Yaesu via CAT", "CW-декодер и скиммер для SDRplay RSP1A, отдельно или с Yaesu через CAT", "CW-Decoder und Skimmer für SDRplay RSP1A, allein oder mit einem Yaesu über CAT") : HfSunSdr.Brand.OnlyFlex ? Lang.T("Decodificatore, skimmer e keyer CW per FlexRadio serie 6000 e 8000 (API SmartSDR)", "CW decoder, skimmer and keyer for FlexRadio 6000 and 8000 series (SmartSDR API)", "Decodificador CW, skimmer y manipulador para FlexRadio series 6000 y 8000 (API SmartSDR)", "Décodeur CW, skimmer et manipulateur pour FlexRadio séries 6000 et 8000 (API SmartSDR)", "CW-декодер, скиммер и электронный ключ для FlexRadio серий 6000 и 8000 (API SmartSDR)", "CW-Decoder, Skimmer und Keyer für FlexRadio Serie 6000 und 8000 (SmartSDR-API)") : Lang.T("Decodificatore, skimmer e keyer CW per SunSDR (TCI), SunSDR MB1, FlexRadio serie 6000 e 8000 (API SmartSDR) e Icom IC-7610 / IC-7760 (USB)", "CW decoder, skimmer and keyer for SunSDR (TCI), SunSDR MB1, FlexRadio 6000 and 8000 series (SmartSDR API) and Icom IC-7610 / IC-7760 (USB)", "Decodificador CW, skimmer y manipulador para SunSDR (TCI), SunSDR MB1, FlexRadio series 6000 y 8000 (API SmartSDR) e Icom IC-7610 / IC-7760 (USB)", "Décodeur CW, skimmer et manipulateur pour SunSDR (TCI), SunSDR MB1, FlexRadio séries 6000 et 8000 (API SmartSDR) et Icom IC-7610 / IC-7760 (USB)", "CW-декодер, скиммер и электронный ключ для SunSDR (TCI), SunSDR MB1, FlexRadio серий 6000 и 8000 (API SmartSDR) и Icom IC-7610 / IC-7760 (USB)", "CW-Decoder, Skimmer und Keyer für SunSDR (TCI), SunSDR MB1, FlexRadio Serie 6000 und 8000 (SmartSDR-API) und Icom IC-7610 / IC-7760 (USB)")));
            p.Children.Add(T(HfSunSdr.Brand.OnlyExpertSdr || HfSunSdr.Brand.OnlyFlex ? Lang.T("Sviluppato da Ivan IZ0JNY e Yasu JI0VIF, con IC8TEM (Costantino Cerrotta) come co-sviluppatore: collegamento TCI, decodificatore, cascata e macro vengono dal suo IP-TRX-CTRL.", "Developed by Ivan IZ0JNY and Yasu JI0VIF, with IC8TEM (Costantino Cerrotta) as co-developer: TCI link, decoder, waterfall and macros come from his IP-TRX-CTRL.", "Desarrollado por Ivan IZ0JNY y Yasu JI0VIF, con IC8TEM (Costantino Cerrotta) como codesarrollador: el enlace TCI, el decodificador, la cascada y las macros proceden de su IP-TRX-CTRL.", "Développé par Ivan IZ0JNY et Yasu JI0VIF, avec IC8TEM (Costantino Cerrotta) comme co-développeur : la liaison TCI, le décodeur, la cascade et les macros viennent de son IP-TRX-CTRL.", "Разработчики Ivan IZ0JNY и Yasu JI0VIF, соразработчик IC8TEM (Costantino Cerrotta): связь TCI, декодер, водопад и макросы взяты из его IP-TRX-CTRL.", "Entwickelt von Ivan IZ0JNY und Yasu JI0VIF, mit IC8TEM (Costantino Cerrotta) als Mitentwickler: TCI-Verbindung, Decoder, Wasserfall und Makros stammen aus seinem IP-TRX-CTRL.") : Lang.T("Sviluppato da IZ0JNY, con IC8TEM (Costantino Cerrotta) come co-sviluppatore: collegamento TCI, decodificatore, cascata e macro vengono dal suo IP-TRX-CTRL. Supporto Hermes Lite 2 / Thetis: YO7SY.", "Developed by IZ0JNY, with IC8TEM (Costantino Cerrotta) as co-developer: TCI link, decoder, waterfall and macros come from his IP-TRX-CTRL. Hermes Lite 2 / Thetis support: YO7SY.", "Desarrollado por IZ0JNY, con IC8TEM (Costantino Cerrotta) como codesarrollador: el enlace TCI, el decodificador, la cascada y las macros proceden de su IP-TRX-CTRL. Soporte de Hermes Lite 2 / Thetis: YO7SY.", "Développé par IZ0JNY, avec IC8TEM (Costantino Cerrotta) comme co-développeur : la liaison TCI, le décodeur, la cascade et les macros viennent de son IP-TRX-CTRL. Prise en charge de l'Hermes Lite 2 / Thetis : YO7SY.", "Разработчик IZ0JNY, соразработчик IC8TEM (Costantino Cerrotta): связь TCI, декодер, водопад и макросы взяты из его IP-TRX-CTRL. Поддержка Hermes Lite 2 / Thetis: YO7SY.", "Entwickelt von IZ0JNY, mit IC8TEM (Costantino Cerrotta) als Mitentwickler: TCI-Verbindung, Decoder, Wasserfall und Makros stammen aus seinem IP-TRX-CTRL. Unterstützung für Hermes Lite 2 / Thetis: YO7SY."), 12, FontWeight.SemiBold));
            if (HfSunSdr.Brand.OnlyRsp) p.Children.Add(T(Lang.T("Collegamento SDRplay e CAT FTDX10: Eugen YO9VA. Edizione Yaesu: Daniel DA6NEL.", "SDRplay link and FTDX10 CAT: Eugen YO9VA. Yaesu edition: Daniel DA6NEL.", "Enlace SDRplay y CAT FTDX10: Eugen YO9VA. Edición Yaesu: Daniel DA6NEL.", "Liaison SDRplay et CAT FTDX10 : Eugen YO9VA. Édition Yaesu : Daniel DA6NEL.", "Связь SDRplay и CAT FTDX10: Eugen YO9VA. Версия Yaesu: Daniel DA6NEL.", "SDRplay-Anbindung und FTDX10-CAT: Eugen YO9VA. Yaesu-Edition: Daniel DA6NEL."), 12, FontWeight.SemiBold));
            p.Children.Add(T(Lang.T("Sostenitori", "Donors", "Donantes", "Donateurs", "Спонсоры", "Unterstützer"), 13, FontWeight.Bold));
            p.Children.Add(T(string.Join("\n", Supporters), 12, FontWeight.SemiBold));
            p.Children.Add(T(Lang.T("Software libero sotto licenza GNU General Public License 3.0 o successiva (GPL 3.0). Senza alcuna garanzia.\nCodice sorgente: https://github.com/IZ0JNY/CWKey", "Free software under the GNU General Public License 3.0 or later (GPL 3.0). No warranty.\nSource code: https://github.com/IZ0JNY/CWKey", "Software libre bajo la GNU General Public License 3.0 o posterior (GPL 3.0). Sin garantía.\nCódigo fuente: https://github.com/IZ0JNY/CWKey", "Logiciel libre sous GNU General Public License 3.0 ou ultérieure (GPL 3.0). Aucune garantie.\nCode source : https://github.com/IZ0JNY/CWKey", "Свободное ПО под лицензией GNU General Public License 3.0 или новее (GPL 3.0). Без гарантий.\nИсходный код: https://github.com/IZ0JNY/CWKey", "Freie Software unter der GNU General Public License 3.0 oder neuer (GPL 3.0). Keine Gewährleistung.\nQuellcode: https://github.com/IZ0JNY/CWKey")));
            p.Children.Add(T(Lang.T("Componenti di terzi", "Third-party components", "Componentes de terceros", "Composants tiers", "Сторонние компоненты", "Komponenten von Dritten"), 13, FontWeight.Bold));
            p.Children.Add(T("• IP-TRX-CTRL — IC8TEM: github.com/ic8tem/IP-TRX-CTRL\n" +
                             Lang.T("• DeepCW, rete neurale per il CW — e04, licenza MIT: github.com/e04/web-deep-cw-decoder e github.com/e04/deepcw-engine (modello model_narrow.onnx)\n", "• DeepCW, neural network for CW — e04, MIT license: github.com/e04/web-deep-cw-decoder and github.com/e04/deepcw-engine (model model_narrow.onnx)\n", "• DeepCW, red neuronal para CW — e04, licencia MIT: github.com/e04/web-deep-cw-decoder y github.com/e04/deepcw-engine (modelo model_narrow.onnx)\n", "• DeepCW, réseau neuronal pour la CW — e04, licence MIT : github.com/e04/web-deep-cw-decoder et github.com/e04/deepcw-engine (modèle model_narrow.onnx)\n", "• DeepCW, нейросеть для CW — e04, лицензия MIT: github.com/e04/web-deep-cw-decoder и github.com/e04/deepcw-engine (модель model_narrow.onnx)\n", "• DeepCW, neuronales Netz für CW — e04, MIT-Lizenz: github.com/e04/web-deep-cw-decoder und github.com/e04/deepcw-engine (Modell model_narrow.onnx)\n") +
                             Lang.T("• cty.dat (prefissi DXCC) — AD1C, country-files.com\n", "• cty.dat (DXCC prefixes) — AD1C, country-files.com\n", "• cty.dat (prefijos DXCC) — AD1C, country-files.com\n", "• cty.dat (préfixes DXCC) — AD1C, country-files.com\n", "• cty.dat (префиксы DXCC) — AD1C, country-files.com\n", "• cty.dat (DXCC-Präfixe) — AD1C, country-files.com\n") +
                             Lang.T("• Specifica TCI — Expert Electronics, MIT\n", "• TCI specification — Expert Electronics, MIT\n", "• Especificación TCI — Expert Electronics, MIT\n", "• Spécification TCI — Expert Electronics, MIT\n", "• Спецификация TCI — Expert Electronics, MIT\n", "• TCI-Spezifikation — Expert Electronics, MIT\n") +
                             Lang.T("• Avalonia UI, .NET, ONNX Runtime, Microsoft.Data.Sqlite — MIT; SQLite — pubblico dominio", "• Avalonia UI, .NET, ONNX Runtime, Microsoft.Data.Sqlite — MIT; SQLite — public domain", "• Avalonia UI, .NET, ONNX Runtime, Microsoft.Data.Sqlite — MIT; SQLite — dominio público", "• Avalonia UI, .NET, ONNX Runtime, Microsoft.Data.Sqlite — MIT ; SQLite — domaine public", "• Avalonia UI, .NET, ONNX Runtime, Microsoft.Data.Sqlite — MIT; SQLite — общественное достояние", "• Avalonia UI, .NET, ONNX Runtime, Microsoft.Data.Sqlite — MIT; SQLite — gemeinfrei"), 11, FontWeight.Normal, grey));
            var result = T("", 11, FontWeight.Normal, grey);
            var check = new Button { Content = Lang.T("Controlla aggiornamenti", "Check for updates", "Buscar actualizaciones", "Rechercher des mises à jour", "Проверить обновления", "Nach Updates suchen") };
            var get = new Button { Content = Lang.T("Vai alla release", "Go to the release", "Ir a la versión", "Aller à la version", "Перейти к версии", "Zur Version"), IsVisible = false, Background = new SolidColorBrush(Color.FromRgb(40, 110, 60)) };
            var page = new Button { Content = Lang.T("Pagina del progetto", "Project page", "Página del proyecto", "Page du projet", "Страница проекта", "Projektseite") };
            page.Click += (_, _) => Open(this, "https://github.com/IZ0JNY/CWKey");
            string? url = null;
            get.Click += (_, _) => { if (url != null) Open(this, url); };
            check.Click += async (_, _) =>
            {
                result.Text = Lang.T("Controllo su GitHub…", "Checking GitHub…", "Consultando GitHub…", "Consultation de GitHub…", "Проверка GitHub…", "Frage GitHub ab…"); check.IsEnabled = false;
                try
                {
                    var u = await HfSunSdr.Update.UpdateCheck.CheckAsync(AppVersion);
                    if (u == null) result.Text = Lang.T($"Hai già l'ultima versione ({ver}).", $"You already have the latest version ({ver}).", $"Ya tienes la última versión ({ver}).", $"Vous avez déjà la dernière version ({ver}).", $"У вас уже последняя версия ({ver}).", $"Du hast schon die neueste Version ({ver}).");
                    else { url = u.PageUrl; get.IsVisible = true; result.Text = Lang.T($"È uscita la versione {u.Version.ToString(3)}", $"Version {u.Version.ToString(3)} is out", $"Ha salido la versión {u.Version.ToString(3)}", $"La version {u.Version.ToString(3)} est sortie", $"Вышла версия {u.Version.ToString(3)}", $"Version {u.Version.ToString(3)} ist erschienen"); }
                }
                catch (Exception ex) { result.Text = Lang.T("GitHub non risponde: ", "GitHub is not answering: ", "GitHub no responde: ", "GitHub ne répond pas : ", "GitHub не отвечает: ", "GitHub antwortet nicht: ") + ex.Message; }
                check.IsEnabled = true;
            };
            var payPanel = SupportWindow.Panel(this);
            payPanel.Margin = new Thickness(0, 10, 0, 0);
            p.Children.Add(payPanel);
            var ok = new Button { Content = Lang.T("Chiudi", "Close", "Cerrar", "Fermer", "Закрыть", "Schließen"), IsDefault = true, IsCancel = true };
            ok.Click += (_, _) => Close();
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(0, 8, 0, 0) };
            row.Children.AddRange(new Control[] { check, get, page, ok });
            p.Children.Add(row);
            p.Children.Add(result);
            Content = p;
        }
    }

    public sealed class QsoWindow : Window
    {
        public QsoWindow(HfSunSdr.Logging.Qso q)
        {
            Title = "Log QSO";
            Width = 340; SizeToContent = SizeToContent.Height;
            FontSize = 12;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var mono = new FontFamily("Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace");
            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("110,*"), Margin = new Thickness(12) };
            int row = 0;
            TextBox Add(string label, string value)
            {
                g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                var l = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 3, 8, 3) };
                var t = new TextBox { Text = value, FontFamily = mono, Margin = new Thickness(0, 2) };
                Grid.SetRow(l, row); Grid.SetRow(t, row); Grid.SetColumn(t, 1);
                g.Children.Add(l); g.Children.Add(t);
                row++;
                return t;
            }
            var call = Add(Lang.T("Nominativo", "Callsign", "Indicativo", "Indicatif", "Позывной", "Rufzeichen"), q.Call);
            var sent = Add(Lang.T("RST dato", "RST sent", "RST enviado", "RST envoyé", "RST передан", "RST gesendet"), q.RstSent);
            var rcvd = Add(Lang.T("RST ricevuto", "RST received", "RST recibido", "RST reçu", "RST принят", "RST empfangen"), q.RstRcvd);
            var name = Add(Lang.T("Nome", "Name", "Nombre", "Nom", "Имя", "Name"), q.Name);
            var comment = Add(Lang.T("Note", "Notes", "Notas", "Notes", "Заметки", "Notizen"), q.Comment);
            string qrg = (q.FrequencyHz / 1000.0).ToString("0.00", CultureInfo.InvariantCulture);
            string split = q.TxFrequencyHz > 0 && q.TxFrequencyHz != q.FrequencyHz ? $" (TX {(q.TxFrequencyHz / 1000.0).ToString("0.00", CultureInfo.InvariantCulture)})" : "";
            var info = new TextBlock
            {
                Text = Lang.T($"{qrg} kHz{split} {HfSunSdr.Logging.Adif.Band(q.TxFrequencyHz > 0 ? q.TxFrequencyHz : q.FrequencyHz)} {q.Mode} · inizio {q.StartUtc:HH:mm} UTC, fine {q.EndUtc:HH:mm} UTC", $"{qrg} kHz{split} {HfSunSdr.Logging.Adif.Band(q.TxFrequencyHz > 0 ? q.TxFrequencyHz : q.FrequencyHz)} {q.Mode} · start {q.StartUtc:HH:mm} UTC, end {q.EndUtc:HH:mm} UTC", $"{qrg} kHz{split} {HfSunSdr.Logging.Adif.Band(q.TxFrequencyHz > 0 ? q.TxFrequencyHz : q.FrequencyHz)} {q.Mode} · inicio {q.StartUtc:HH:mm} UTC, fin {q.EndUtc:HH:mm} UTC", $"{qrg} kHz{split} {HfSunSdr.Logging.Adif.Band(q.TxFrequencyHz > 0 ? q.TxFrequencyHz : q.FrequencyHz)} {q.Mode} · début {q.StartUtc:HH:mm} UTC, fin {q.EndUtc:HH:mm} UTC", $"{qrg} кГц{split} {HfSunSdr.Logging.Adif.Band(q.TxFrequencyHz > 0 ? q.TxFrequencyHz : q.FrequencyHz)} {q.Mode} · начало {q.StartUtc:HH:mm} UTC, конец {q.EndUtc:HH:mm} UTC", $"{qrg} kHz{split} {HfSunSdr.Logging.Adif.Band(q.TxFrequencyHz > 0 ? q.TxFrequencyHz : q.FrequencyHz)} {q.Mode} · Beginn {q.StartUtc:HH:mm} UTC, Ende {q.EndUtc:HH:mm} UTC"),
                Foreground = Brushes.Gray, FontSize = 11, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(12, 0, 12, 8)
            };
            var ok = new Button { Content = "Log", IsDefault = true, Margin = new Thickness(0, 0, 6, 0) };
            var cancel = new Button { Content = Lang.T("Annulla", "Cancel", "Cancelar", "Annuler", "Отмена", "Abbrechen"), IsCancel = true };
            ok.Click += (_, _) =>
            {
                q.Call = (call.Text ?? "").Trim().ToUpperInvariant();
                q.RstSent = (sent.Text ?? "").Trim().ToUpperInvariant();
                q.RstRcvd = (rcvd.Text ?? "").Trim().ToUpperInvariant();
                q.Name = (name.Text ?? "").Trim();
                q.Comment = (comment.Text ?? "").Trim();
                if (q.Call.Length == 0) { call.Focus(); return; }
                Close(true);
            };
            cancel.Click += (_, _) => Close(false);
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(12, 0, 12, 12) };
            buttons.Children.AddRange(new Control[] { ok, cancel });
            var root = new StackPanel();
            root.Children.AddRange(new Control[] { g, info, buttons });
            Content = root;
            Opened += (_, _) => { (call.Text?.Length > 0 ? rcvd : call).Focus(); };
        }
    }

    /// <summary>Impostazioni: collegamento TCI, decodificatore, skimmer, dati dell'operatore.</summary>
    /// <summary>
    /// Prima apertura: il proprio nominativo, il nome e la radio, con le parole più semplici possibili. Si può cambiare
    /// tutto dopo in ⚙.
    /// </summary>
    /// <summary>Testi per chi sceglie lo Yaesu FTDX10: come collegarlo e il suo limite (solo audio, niente I/Q).</summary>
    public static class Ftdx10Text
    {
        public static string Head => Lang.T("Collegamento Yaesu (USB, CAT)", "Yaesu connection (USB, CAT)", "Conexión Yaesu (USB, CAT)", "Connexion Yaesu (USB, CAT)", "Подключение Yaesu (USB, CAT)", "Yaesu-Verbindung (USB, CAT)") + (HfSunSdr.Brand.YaesuModel.Length > 0 ? Lang.T(" · trovata: ", " · found: ", " · encontrada: ", " · trouvée : ", " · найден: ", " · gefunden: ") + HfSunSdr.Brand.YaesuModel : "");
        public static string Help => Lang.T(
            $"Un solo cavo USB tra la radio e il PC (driver «CP210x» di Silicon Labs installato): la radio dà due porte COM (Enhanced e Standard) e la scheda audio «USB Audio CODEC». {HfSunSdr.Brand.Name} trova da solo la porta CAT e prende l'audio dalla radio. La velocità del menu della radio «CAT RATE» deve essere la stessa di ⚙ › Radio (38400 se non la cambi). Le macro CW partono dal keyer della radio: tieni acceso il break-in.",
            $"A single USB cable between the radio and the PC (Silicon Labs \"CP210x\" driver installed): the radio shows two COM ports (Enhanced and Standard) and the \"USB Audio CODEC\" sound card. {HfSunSdr.Brand.Name} finds the CAT port by itself and takes the audio from the radio. The speed of the radio menu \"CAT RATE\" must be the same as in ⚙ › Radio (38400 unless you change it). CW macros are sent by the radio keyer: keep break-in on.",
            $"Un solo cable USB entre la radio y el PC (controlador «CP210x» de Silicon Labs instalado): la radio ofrece dos puertos COM (Enhanced y Standard) y la tarjeta de sonido «USB Audio CODEC». {HfSunSdr.Brand.Name} encuentra solo el puerto CAT y toma el audio de la radio. La velocidad del menú de la radio «CAT RATE» debe ser la misma que en ⚙ › Radio (38400 si no la cambias). Las macros CW las envía el keyer de la radio: deja el break-in activado.",
            $"Un seul câble USB entre la radio et le PC (pilote Silicon Labs «CP210x» installé) : la radio présente deux ports COM (Enhanced et Standard) et la carte son «USB Audio CODEC». {HfSunSdr.Brand.Name} trouve tout seul le port CAT et prend l'audio de la radio. La vitesse du menu de la radio «CAT RATE» doit être la même que dans ⚙ › Radio (38400 si vous ne la changez pas). Les macros CW sont émises par le keyer de la radio : laissez le break-in activé.",
            $"Один USB-кабель между трансивером и ПК (установлен драйвер Silicon Labs «CP210x»): трансивер даёт два COM-порта (Enhanced и Standard) и звуковую карту «USB Audio CODEC». {HfSunSdr.Brand.Name} сам находит CAT-порт и берёт звук от трансивера. Скорость в меню трансивера «CAT RATE» должна совпадать с ⚙ › Трансивер (38400, если не меняли). CW-макросы передаёт ключ трансивера: держите break-in включённым.",
            $"Ein einziges USB-Kabel zwischen Funkgerät und PC (Silicon-Labs-Treiber «CP210x» installiert): das Funkgerät zeigt zwei COM-Ports (Enhanced und Standard) und die Soundkarte «USB Audio CODEC». {HfSunSdr.Brand.Name} findet den CAT-Port selbst und nimmt das Audio vom Funkgerät. Die Geschwindigkeit im Menü des Funkgeräts «CAT RATE» muss dieselbe sein wie in ⚙ › Funkgerät (38400, wenn du sie nicht änderst). CW-Makros sendet der Keyer des Funkgeräts: lass Break-in eingeschaltet.");
        public static string Limit => Lang.T(
            "Attenzione: lo Yaesu (FTDX10, FTDX101, FT-710) manda al PC solo l'audio, non l'I/Q. La decodifica funziona sulle stazioni dentro il filtro della radio; lo skimmer su tutta la banda non c'è.",
            "Note: the Yaesu (FTDX10, FTDX101, FT-710) sends only audio to the PC, not I/Q. Decoding works on the stations inside the radio filter; there is no full-band skimmer.",
            "Atención: la Yaesu (FTDX10, FTDX101, FT-710) envía al PC solo el audio, no el I/Q. La decodificación funciona con las estaciones dentro del filtro de la radio; no hay skimmer de toda la banda.",
            "Attention : la Yaesu (FTDX10, FTDX101, FT-710) n'envoie au PC que l'audio, pas l'I/Q. Le décodage fonctionne sur les stations dans le filtre de la radio ; il n'y a pas de skimmer sur toute la bande.",
            "Внимание: Yaesu (FTDX10, FTDX101, FT-710) передаёт на ПК только звук, без I/Q. Декодирование работает по станциям внутри фильтра трансивера; скиммера по всему диапазону нет.",
            "Achtung: das Yaesu (FTDX10, FTDX101, FT-710) sendet nur Audio an den PC, kein I/Q. Die Dekodierung arbeitet mit den Stationen im Filter des Funkgeräts; einen Skimmer über das ganze Band gibt es nicht.");
        public static string Hint => Lang.T(
            "Radio Yaesu non trovata: cavo USB collegato e «CAT RATE» uguale? (passa sopra per l'aiuto)",
            "Yaesu radio not found: USB cable connected and same \"CAT RATE\"? (hover for help)",
            "Radio Yaesu no encontrada: ¿cable USB conectado y mismo «CAT RATE»? (pasa el ratón para ayuda)",
            "Radio Yaesu introuvable : câble USB branché et même «CAT RATE» ? (survolez pour l'aide)",
            "Трансивер Yaesu не найден: USB-кабель подключён и «CAT RATE» совпадает? (наведите для подсказки)",
            "Yaesu-Funkgerät nicht gefunden: USB-Kabel angeschlossen und gleiche «CAT RATE»? (Maus darüber für Hilfe)");
        public static string Steps => Lang.T(
            "1. Accendi la radio e collega il cavo USB (driver «CP210x» di Silicon Labs installato).\n2. Guarda nella radio il menu «CAT RATE» e metti la stessa velocità in ⚙ › Radio.\n3. Porta CAT: lascia Automatica, oppure scegli quella che si chiama «Enhanced COM Port».\n4. Chiudi gli altri programmi che usano la stessa porta (log, CW Skimmer).",
            "1. Switch on the radio and connect the USB cable (Silicon Labs \"CP210x\" driver installed).\n2. Check the radio menu \"CAT RATE\" and set the same speed in ⚙ › Radio.\n3. CAT port: leave Automatic, or choose the one called \"Enhanced COM Port\".\n4. Close other programs using the same port (logger, CW Skimmer).",
            "1. Enciende la radio y conecta el cable USB (controlador «CP210x» de Silicon Labs instalado).\n2. Mira en la radio el menú «CAT RATE» y pon la misma velocidad en ⚙ › Radio.\n3. Puerto CAT: deja Automático, o elige el que se llama «Enhanced COM Port».\n4. Cierra los otros programas que usan el mismo puerto (log, CW Skimmer).",
            "1. Allumez la radio et branchez le câble USB (pilote Silicon Labs «CP210x» installé).\n2. Regardez dans la radio le menu «CAT RATE» et mettez la même vitesse dans ⚙ › Radio.\n3. Port CAT : laissez Automatique, ou choisissez celui qui s'appelle «Enhanced COM Port».\n4. Fermez les autres logiciels qui utilisent le même port (log, CW Skimmer).",
            "1. Включите трансивер и подключите USB-кабель (установлен драйвер Silicon Labs «CP210x»).\n2. Посмотрите в трансивере меню «CAT RATE» и поставьте ту же скорость в ⚙ › Трансивер.\n3. CAT-порт: оставьте «Автоматически» или выберите тот, что называется «Enhanced COM Port».\n4. Закройте другие программы, использующие этот порт (журнал, CW Skimmer).",
            "1. Schalte das Funkgerät ein und schließe das USB-Kabel an (Silicon-Labs-Treiber «CP210x» installiert).\n2. Sieh im Funkgerät im Menü «CAT RATE» nach und stelle dieselbe Geschwindigkeit in ⚙ › Funkgerät ein.\n3. CAT-Port: Automatisch lassen oder den wählen, der «Enhanced COM Port» heißt.\n4. Schließe andere Programme, die denselben Port benutzen (Logprogramm, CW Skimmer).");
    }

    /// <summary>Testi per chi sceglie lo Yaesu FT-991A (dalla FT-991A Edition di DA6NEL): CAT diretto o rigctld, skimmer sull'audio.</summary>
    public static class RspText
    {
        public static string Head => "SDRplay RSP1A";
        public static string Help => Lang.T(
            "Collega l'RSP1A a una presa USB del PC e installa la SDRplay API 3.x (gratuita, dal sito sdrplay.com). Tieni chiuso SDRuno: l'RSP1A lo usa un programma alla volta.",
            "Connect the RSP1A to a USB port of the PC and install the SDRplay API 3.x (free, from sdrplay.com). Keep SDRuno closed: only one program at a time can use the RSP1A.", "Conecta el RSP1A a un puerto USB del PC e instala la SDRplay API 3.x (gratuita, en sdrplay.com). Mantén SDRuno cerrado: el RSP1A solo lo puede usar un programa a la vez.", "Branchez le RSP1A sur un port USB du PC et installez la SDRplay API 3.x (gratuite, sur sdrplay.com). Gardez SDRuno fermé : un seul logiciel à la fois peut utiliser le RSP1A.", "Подключите RSP1A к USB-порту ПК и установите SDRplay API 3.x (бесплатно, sdrplay.com). SDRuno должен быть закрыт: RSP1A может использовать только одна программа.", "RSP1A an einen USB-Anschluss des PCs anschließen und die SDRplay API 3.x installieren (kostenlos, sdrplay.com). SDRuno geschlossen lassen: nur ein Programm kann den RSP1A gleichzeitig nutzen.");
        public static string Antenna => Lang.T(
            "Se RSP1A e radio usano la stessa antenna, l'RSP1A va protetto mentre la radio trasmette.",
            "If the RSP1A and the radio share the same antenna, the RSP1A must be protected while the radio transmits.", "Si el RSP1A y la radio usan la misma antena, hay que proteger el RSP1A mientras la radio transmite.", "Si le RSP1A et la radio partagent la même antenne, le RSP1A doit être protégé pendant l'émission.", "Если RSP1A и трансивер работают на одну антенну, RSP1A нужно защитить во время передачи.", "Wenn RSP1A und Funkgerät dieselbe Antenne nutzen, muss der RSP1A beim Senden geschützt werden.");
        public static string Hint => Lang.T("RSP1A non trovato: è collegato, con la SDRplay API installata? (passa sopra per l'aiuto)", "RSP1A not found: is it connected, with the SDRplay API installed? (hover for help)", "RSP1A no encontrado: ¿está conectado, con la SDRplay API instalada? (pasa el ratón para ayuda)", "RSP1A introuvable : est-il branché, avec la SDRplay API installée ? (survolez pour l'aide)", "RSP1A не найден: он подключён, SDRplay API установлена? (наведите для подсказки)", "RSP1A nicht gefunden: angeschlossen und SDRplay API installiert? (Maus darüber für Hilfe)");
    }

    public static class Ft991Text
    {
        public static string Head => Lang.T("Collegamento Yaesu FT-991A (CAT / rigctld)", "Yaesu FT-991A connection (CAT / rigctld)", "Conexión Yaesu FT-991A (CAT / rigctld)", "Connexion Yaesu FT-991A (CAT / rigctld)", "Подключение Yaesu FT-991A (CAT / rigctld)", "Yaesu FT-991A – Verbindung (CAT / rigctld)");
        public static string CwHead => Lang.T("FT-991A – trasmissione CW", "FT-991A – CW sending", "FT-991A – transmisión CW", "FT-991A – émission CW", "FT-991A – передача CW", "FT-991A – CW senden");
        public static string Help => Lang.T(
            $"Un solo cavo USB (driver «CP210x» di Silicon Labs): la «Enhanced COM Port» per il CAT, la «Standard COM Port» per DTR/RTS e la scheda «USB Audio CODEC». CAT diretto: la porta è solo di {HfSunSdr.Brand.Name}. rigctld (Hamlib): la radio si condivide con WSJT-X, il log ecc. (rigctld -m 1035 -r COM5 -s 38400). Menu 031 CAT RATE uguale alla velocità qui. Lo skimmer lavora sull'audio (largo come il filtro, max 3 kHz).",
            $"A single USB cable (Silicon Labs \"CP210x\" driver): the \"Enhanced COM Port\" for CAT, the \"Standard COM Port\" for DTR/RTS and the \"USB Audio CODEC\" sound card. Direct CAT: the port belongs to {HfSunSdr.Brand.Name} alone. rigctld (Hamlib): the radio is shared with WSJT-X, the logger etc. (rigctld -m 1035 -r COM5 -s 38400). Menu 031 CAT RATE must match the speed here. The skimmer works on the audio (as wide as the filter, max 3 kHz).",
            $"Un solo cable USB (controlador «CP210x» de Silicon Labs): el «Enhanced COM Port» para el CAT, el «Standard COM Port» para DTR/RTS y la tarjeta «USB Audio CODEC». CAT directo: el puerto es solo de {HfSunSdr.Brand.Name}. rigctld (Hamlib): la radio se comparte con WSJT-X, el log, etc. (rigctld -m 1035 -r COM5 -s 38400). El menú 031 CAT RATE igual a la velocidad de aquí. El skimmer trabaja sobre el audio (tan ancho como el filtro, máx. 3 kHz).",
            $"Un seul câble USB (pilote Silicon Labs «CP210x») : le «Enhanced COM Port» pour le CAT, le «Standard COM Port» pour DTR/RTS et la carte «USB Audio CODEC». CAT direct : le port appartient à {HfSunSdr.Brand.Name} seul. rigctld (Hamlib) : la radio est partagée avec WSJT-X, le log, etc. (rigctld -m 1035 -r COM5 -s 38400). Menu 031 CAT RATE identique à la vitesse ici. Le skimmer travaille sur l'audio (aussi large que le filtre, max 3 kHz).",
            $"Один USB-кабель (драйвер Silicon Labs «CP210x»): «Enhanced COM Port» для CAT, «Standard COM Port» для DTR/RTS и звуковая карта «USB Audio CODEC». Прямой CAT: порт занимает только {HfSunSdr.Brand.Name}. rigctld (Hamlib): трансивер делится с WSJT-X, журналом и т. д. (rigctld -m 1035 -r COM5 -s 38400). Меню 031 CAT RATE должно совпадать со скоростью здесь. Скиммер работает по звуку (ширина фильтра, макс. 3 кГц).",
            $"Ein einziges USB-Kabel (Silicon-Labs-Treiber «CP210x»): der «Enhanced COM Port» für CAT, der «Standard COM Port» für DTR/RTS und die Soundkarte «USB Audio CODEC». CAT direkt: die Schnittstelle gehört nur {HfSunSdr.Brand.Name}. rigctld (Hamlib): das Gerät wird mit WSJT-X, dem Logprogramm usw. geteilt (rigctld -m 1035 -r COM5 -s 38400). Menü 031 CAT RATE wie die Geschwindigkeit hier. Der Skimmer arbeitet auf dem Empfangsaudio (so breit wie das Filter, max. 3 kHz).");
        public static string Hint => HfSunSdr.Brand.Rigctld
            ? Lang.T("rigctld non risponde: è avviato e collegato al FT-991A? (passa sopra per l'aiuto)", "rigctld does not answer: is it running and connected to the FT-991A? (hover for help)", "rigctld no responde: ¿está en marcha y conectado al FT-991A? (pasa el ratón para ayuda)", "rigctld ne répond pas : est-il lancé et relié au FT-991A ? (survolez pour l'aide)", "rigctld не отвечает: запущен и подключён к FT-991A? (наведите для подсказки)", "rigctld antwortet nicht: läuft es und hängt das FT-991A daran? (Maus darüber für Hilfe)")
            : Lang.T("FT-991A non trovato: cavo USB, porta «Enhanced» e menu 031 CAT RATE? (passa sopra per l'aiuto)", "FT-991A not found: USB cable, \"Enhanced\" port and menu 031 CAT RATE? (hover for help)", "FT-991A no encontrado: ¿cable USB, puerto «Enhanced» y menú 031 CAT RATE? (pasa el ratón para ayuda)", "FT-991A introuvable : câble USB, port «Enhanced» et menu 031 CAT RATE ? (survolez pour l'aide)", "FT-991A не найден: USB-кабель, порт «Enhanced» и меню 031 CAT RATE? (наведите для подсказки)", "FT-991A nicht gefunden: USB-Kabel, «Enhanced»-Port und Menü 031 CAT RATE? (Maus darüber für Hilfe)");
        public static string Steps => Lang.T(
            "1. Accendi la radio e collega il cavo USB (driver «CP210x» di Silicon Labs).\n2. Menu 031 CAT RATE: la stessa velocità di ⚙ › Radio (38400).\n3. Porta CAT: Automatica o quella «Enhanced COM Port». Con rigctld: avvialo prima (rigctld -m 1035 -r COM5 -s 38400).\n4. Keyer della radio: menu 017–021 della memoria usata su TEXT; break-in acceso.\n5. Chiudi gli altri programmi sulla stessa porta (con rigctld non serve).",
            "1. Switch on the radio and connect the USB cable (Silicon Labs \"CP210x\" driver).\n2. Menu 031 CAT RATE: the same speed as in ⚙ › Radio (38400).\n3. CAT port: Automatic or the \"Enhanced COM Port\". With rigctld: start it first (rigctld -m 1035 -r COM5 -s 38400).\n4. Radio keyer: set the used memory to TEXT in menu 017–021; break-in on.\n5. Close other programs on the same port (not needed with rigctld).",
            "1. Enciende la radio y conecta el cable USB (controlador «CP210x» de Silicon Labs).\n2. Menú 031 CAT RATE: la misma velocidad que en ⚙ › Radio (38400).\n3. Puerto CAT: Automático o el «Enhanced COM Port». Con rigctld: arráncalo antes (rigctld -m 1035 -r COM5 -s 38400).\n4. Keyer de la radio: la memoria usada en TEXT en los menús 017–021; break-in activado.\n5. Cierra los otros programas en el mismo puerto (con rigctld no hace falta).",
            "1. Allumez la radio et branchez le câble USB (pilote Silicon Labs «CP210x»).\n2. Menu 031 CAT RATE : la même vitesse que dans ⚙ › Radio (38400).\n3. Port CAT : Automatique ou le «Enhanced COM Port». Avec rigctld : lancez-le d'abord (rigctld -m 1035 -r COM5 -s 38400).\n4. Keyer de la radio : la mémoire utilisée sur TEXT dans les menus 017–021 ; break-in activé.\n5. Fermez les autres logiciels sur le même port (inutile avec rigctld).",
            "1. Включите трансивер и подключите USB-кабель (драйвер Silicon Labs «CP210x»).\n2. Меню 031 CAT RATE: та же скорость, что в ⚙ › Трансивер (38400).\n3. CAT-порт: «Автоматически» или «Enhanced COM Port». С rigctld: сначала запустите его (rigctld -m 1035 -r COM5 -s 38400).\n4. Ключ трансивера: используемая память в меню 017–021 на TEXT; break-in включён.\n5. Закройте другие программы на этом порту (с rigctld не нужно).",
            "1. Schalte das Funkgerät ein und schließe das USB-Kabel an (Silicon-Labs-Treiber «CP210x»).\n2. Menü 031 CAT RATE: dieselbe Geschwindigkeit wie in ⚙ › Funkgerät (38400).\n3. CAT-Port: Automatisch oder den «Enhanced COM Port». Mit rigctld: vorher starten (rigctld -m 1035 -r COM5 -s 38400).\n4. Keyer des Geräts: den benutzten Speicher in Menü 017–021 auf TEXT stellen; Break-in an.\n5. Andere Programme auf derselben Schnittstelle schließen (mit rigctld nicht nötig).");
    }

    /// <summary>Testi per chi sceglie l'IC-7300: come collegarlo e il suo limite (solo audio, niente I/Q).</summary>
    public static class Ic7300Text
    {
        public static string Help => Lang.T(
            $"Un solo cavo USB sulla presa [USB] dietro la radio (driver «USB Driver» di Icom installato): {HfSunSdr.Brand.Name} trova da solo la porta COM e la scheda audio «USB Audio CODEC». Nella radio: MENU › SET › Connectors › CI-V › «CI-V USB Port» = Unlink from [REMOTE] e «CI-V USB Baud Rate» = 115200; «ACC/USB Output Select» = AF.",
            $"A single USB cable on the [USB] socket on the back of the radio (Icom \"USB Driver\" installed): {HfSunSdr.Brand.Name} finds the COM port and the \"USB Audio CODEC\" sound card by itself. In the radio: MENU › SET › Connectors › CI-V › \"CI-V USB Port\" = Unlink from [REMOTE] and \"CI-V USB Baud Rate\" = 115200; \"ACC/USB Output Select\" = AF.",
            $"Un solo cable USB en la toma [USB] de detrás de la radio (controlador «USB Driver» de Icom instalado): {HfSunSdr.Brand.Name} encuentra por sí solo el puerto COM y la tarjeta de sonido «USB Audio CODEC». En la radio: MENU › SET › Connectors › CI-V › «CI-V USB Port» = Unlink from [REMOTE] y «CI-V USB Baud Rate» = 115200; «ACC/USB Output Select» = AF.",
            $"Un seul câble USB sur la prise [USB] à l'arrière de la radio (pilote Icom «USB Driver» installé) : {HfSunSdr.Brand.Name} trouve tout seul le port COM et la carte son «USB Audio CODEC». Dans la radio : MENU › SET › Connectors › CI-V › «CI-V USB Port» = Unlink from [REMOTE] et «CI-V USB Baud Rate» = 115200 ; «ACC/USB Output Select» = AF.",
            $"Один USB-кабель в разъём [USB] на задней панели трансивера (установлен драйвер Icom «USB Driver»): {HfSunSdr.Brand.Name} сам найдёт COM-порт и звуковую карту «USB Audio CODEC». В трансивере: MENU › SET › Connectors › CI-V › «CI-V USB Port» = Unlink from [REMOTE] и «CI-V USB Baud Rate» = 115200; «ACC/USB Output Select» = AF.",
            $"Ein einziges USB-Kabel an der Buchse [USB] auf der Rückseite des Funkgeräts (Icom-Treiber «USB Driver» installiert): {HfSunSdr.Brand.Name} findet den COM-Port und die Soundkarte «USB Audio CODEC» selbst. Im Funkgerät: MENU › SET › Connectors › CI-V › «CI-V USB Port» = Unlink from [REMOTE] und «CI-V USB Baud Rate» = 115200; «ACC/USB Output Select» = AF.");
        public static string Limit => Lang.T(
            "Attenzione: l'IC-7300 manda al PC solo l'audio, non l'I/Q. Decodifica e skimmer vedono solo le stazioni dentro il filtro della radio (circa 3 kHz). Il panorama in alto è l'immagine dello scope della radio: le stazioni fuori dal filtro si vedono ma non si decodificano finché non ci vai sopra. Senza un SDR esterno non si può vedere e decodificare tutta la banda.",
            "Note: the IC-7300 sends only audio to the PC, not I/Q. The decoder and the skimmer see only the stations inside the radio filter (about 3 kHz). The panorama at the top is the image of the radio scope: stations outside the filter are visible but are not decoded until you tune onto them. Without an external SDR you cannot see and decode the whole band.",
            "Atención: el IC-7300 envía al PC solo el audio, no el I/Q. El decodificador y el skimmer ven solo las estaciones dentro del filtro de la radio (unos 3 kHz). El panorama de arriba es la imagen del scope de la radio: las estaciones fuera del filtro se ven, pero no se decodifican hasta que sintonizas encima. Sin un SDR externo no se puede ver y decodificar toda la banda.",
            "Attention : l'IC-7300 n'envoie au PC que l'audio, pas l'I/Q. Le décodeur et le skimmer ne voient que les stations dans le filtre de la radio (environ 3 kHz). Le panorama en haut est l'image du scope de la radio : les stations hors du filtre sont visibles mais ne sont décodées que si vous vous accordez dessus. Sans SDR externe, on ne peut pas voir et décoder toute la bande.",
            "Внимание: IC-7300 передаёт на ПК только звук, без I/Q. Декодер и скиммер видят только станции внутри фильтра трансивера (около 3 кГц). Панорама вверху — это изображение спектроскопа трансивера: станции вне фильтра видны, но не декодируются, пока вы на них не настроитесь. Без внешнего SDR нельзя увидеть и декодировать весь диапазон.",
            "Achtung: der IC-7300 sendet nur Audio an den PC, kein I/Q. Decoder und Skimmer sehen nur die Stationen innerhalb des Filters des Funkgeräts (etwa 3 kHz). Das Panorama oben ist das Bild des Scopes des Funkgeräts: Stationen außerhalb des Filters sind sichtbar, werden aber erst dekodiert, wenn du darauf abstimmst. Ohne externes SDR kann man nicht das ganze Band sehen und dekodieren.");
        public static string Head => Lang.T("Collegamento Icom IC-7300 (USB)", "Icom IC-7300 connection (USB)", "Conexión Icom IC-7300 (USB)", "Connexion Icom IC-7300 (USB)", "Подключение Icom IC-7300 (USB)", "Icom IC-7300 Verbindung (USB)");
    }

    public sealed class FirstRunWindow : Window
    {
        private static HfSunSdr.Morse.CtyDat? _cty;
        /// <summary>Zone CQ e ITU del nominativo (cty.dat interno); null se il prefisso non si riconosce.</summary>
        public static (string cq, string itu, string country)? Zones(string call)
        {
            try
            {
                _cty ??= HfSunSdr.Morse.CtyDat.Load();
                var e = call.Trim().Length >= 3 ? _cty.Lookup(call.Trim().ToUpperInvariant()) : null;
                return e == null ? null : (e.CqZone.ToString("D2", CultureInfo.InvariantCulture), e.ItuZone.ToString("D2", CultureInfo.InvariantCulture), e.Name);
            }
            catch { return null; }
        }

        public FirstRunWindow(AppSettings s)
        {
            Title = Lang.T($"Benvenuto in {HfSunSdr.Brand.Name}", $"Welcome to {HfSunSdr.Brand.Name}", $"Bienvenido a {HfSunSdr.Brand.Name}", $"Bienvenue dans {HfSunSdr.Brand.Name}", $"Добро пожаловать в {HfSunSdr.Brand.Name}", $"Willkommen bei {HfSunSdr.Brand.Name}");
            Width = 500; SizeToContent = SizeToContent.Height;
            FontSize = 15;
            CanResize = false;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var p = new StackPanel { Margin = new Thickness(16), Spacing = 6 };
            p.Children.Add(new TextBlock { Text = Lang.T("Prima di cominciare, due cose:", "Before you start, two things:", "Antes de empezar, dos cosas:", "Avant de commencer, deux choses :", "Перед началом — две вещи:", "Bevor es losgeht, zwei Dinge:"), FontWeight = FontWeight.SemiBold });
            p.Children.Add(new TextBlock { Text = Lang.T("1. Il tuo nominativo (va nelle macro e nel log)", "1. Your callsign (used in the macros and the log)", "1. Tu indicativo (se usa en las macros y en el log)", "1. Votre indicatif (utilisé dans les macros et le log)", "1. Ваш позывной (для макросов и журнала)", "1. Dein Rufzeichen (für die Makros und das Log)") });
            var call = new TextBox { Text = s.MyCall, Watermark = Lang.T("per esempio IK0ABC", "for example IK0ABC", "por ejemplo EA4ABC", "par exemple F4ABC", "например UA3ABC", "zum Beispiel DL1ABC"), FontFamily = new FontFamily("Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace"), Width = 160, HorizontalAlignment = HorizontalAlignment.Left };
            p.Children.Add(call);
            var zones = new TextBlock { Foreground = Brushes.Gray, FontSize = 14 };
            void ShowZones()
            {
                var z = Zones(call.Text ?? "");
                zones.Text = z is { } v ? Lang.T($"{v.country} · zona CQ {v.cq} · zona ITU {v.itu} (riconosciute dal nominativo)", $"{v.country} · CQ zone {v.cq} · ITU zone {v.itu} (from the callsign)", $"{v.country} · zona CQ {v.cq} · zona ITU {v.itu} (según el indicativo)", $"{v.country} · zone CQ {v.cq} · zone ITU {v.itu} (d'après l'indicatif)", $"{v.country} · зона CQ {v.cq} · зона ITU {v.itu} (по позывному)", $"{v.country} · CQ-Zone {v.cq} · ITU-Zone {v.itu} (aus dem Rufzeichen)") : "";
            }
            call.TextChanged += (_, _) => ShowZones();
            ShowZones();
            p.Children.Add(zones);
            p.Children.Add(new TextBlock { Text = Lang.T("2. La tua radio", "2. Your radio", "2. Tu radio", "2. Votre radio", "2. Ваш трансивер", "2. Dein Funkgerät") });
            var radio = new ComboBox { ItemsSource = AppSettings.RadioNames, SelectedIndex = s.RadioIndex, MinWidth = 300 };
            p.Children.Add(radio);
            var help = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brushes.Gray, FontSize = 14 };
            p.Children.Add(help);
            var limit = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brushes.Orange, FontSize = 14, IsVisible = false };
            p.Children.Add(limit);
            var portRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
            portRow.Children.Add(new TextBlock { Text = Lang.T("Porta TCI", "TCI port", "Puerto TCI", "Port TCI", "Порт TCI", "TCI-Port"), VerticalAlignment = VerticalAlignment.Center });
            var port = new NumericUpDown { Value = s.TciPort, Minimum = 1, Maximum = 65535, Increment = 1, FormatString = "0", Width = 130 };
            portRow.Children.Add(port);
            p.Children.Add(portRow);
            string shownKey = AppSettings.RadioKeys[Math.Clamp(s.RadioIndex, 0, AppSettings.RadioKeys.Length - 1)];
            void Help()
            {
                string selectedKey = AppSettings.RadioKeys[Math.Clamp(radio.SelectedIndex, 0, AppSettings.RadioKeys.Length - 1)];
                bool flex = selectedKey == "flex", mb1 = selectedKey == "mb1", icom = selectedKey == "icom", ic7300 = selectedKey == "ic7300", ftdx10 = selectedKey == "ftdx10", ft991 = selectedKey == "ft991",
                     thetis = selectedKey == "thetis", otherTci = selectedKey == "tci", rsp = selectedKey == "rsp";
                portRow.IsVisible = !rsp && !flex && !icom && !ic7300 && !ftdx10 && !ft991;
                limit.IsVisible = ic7300 || ftdx10;
                limit.Text = HfSunSdr.Brand.OnlyRsp ? RspText.Antenna : ftdx10 ? Ftdx10Text.Limit : Ic7300Text.Limit;
                // porta di serie del nuovo programma, se quella scritta era la porta di serie del precedente
                string key = AppSettings.RadioKeys[Math.Clamp(radio.SelectedIndex, 0, AppSettings.RadioKeys.Length - 1)];
                if (key != shownKey && (int)(port.Value ?? 0) == AppSettings.DefaultTciPort(shownKey)) port.Value = AppSettings.DefaultTciPort(key);
                shownKey = key;
                help.Text = HfSunSdr.Brand.OnlyRsp
                    ? RspText.Help + (ftdx10 ? "\n" + Ftdx10Text.Help : "")
                    : ft991
                    ? Ft991Text.Help
                    : ftdx10
                    ? Ftdx10Text.Help
                    : ic7300
                    ? Ic7300Text.Help
                    : thetis
                    ? Lang.T($"Apri Thetis (2.10.3.13 o più recente) e in Setup accendi il server TCI (Serial/Network/Midi CAT › Network), con la spunta su «emulate ExpertSDR3». La porta di Thetis di solito è 50001: deve essere la stessa qui sotto. Metti la radio in CWU o CWL.",
                              $"Open Thetis (2.10.3.13 or newer) and in Setup turn on the TCI server (Serial/Network/Midi CAT › Network), with \"emulate ExpertSDR3\" ticked. The Thetis port is usually 50001: it must be the same as below. Put the radio in CWU or CWL.",
                              $"Abre Thetis (2.10.3.13 o más reciente) y en Setup activa el servidor TCI (Serial/Network/Midi CAT › Network), marcando «emulate ExpertSDR3». El puerto de Thetis suele ser 50001: debe ser el mismo de abajo. Pon la radio en CWU o CWL.",
                              $"Ouvrez Thetis (2.10.3.13 ou plus récent) et dans Setup activez le serveur TCI (Serial/Network/Midi CAT › Network), en cochant « emulate ExpertSDR3 ». Le port de Thetis est en général 50001 : il doit être le même ci-dessous. Mettez la radio en CWU ou CWL.",
                              $"Откройте Thetis (2.10.3.13 или новее) и в Setup включите сервер TCI (Serial/Network/Midi CAT › Network), отметив «emulate ExpertSDR3». Порт Thetis обычно 50001: он должен совпадать с указанным ниже. Включите CWU или CWL.",
                              $"Öffne Thetis (2.10.3.13 oder neuer) und schalte in Setup den TCI-Server ein (Serial/Network/Midi CAT › Network), mit Haken bei „emulate ExpertSDR3“. Der Thetis-Port ist meist 50001: er muss derselbe wie unten sein. Stelle CWU oder CWL ein.")
                    : otherTci
                    ? Lang.T("Accendi il server TCI del programma della radio (deskHPSDR, piHPSDR, Quisk…) e scrivi qui sotto la sua porta (spesso 50001).", "Turn on the TCI server of the radio program (deskHPSDR, piHPSDR, Quisk…) and enter its port below (often 50001).", "Activa el servidor TCI del programa de la radio (deskHPSDR, piHPSDR, Quisk…) y escribe abajo su puerto (a menudo 50001).", "Activez le serveur TCI du programme de la radio (deskHPSDR, piHPSDR, Quisk…) et saisissez son port ci-dessous (souvent 50001).", "Включите сервер TCI программы трансивера (deskHPSDR, piHPSDR, Quisk…) и укажите ниже его порт (часто 50001).", "Schalte den TCI-Server des Funkgeräte-Programms ein (deskHPSDR, piHPSDR, Quisk…) und trage unten seinen Port ein (oft 50001).")
                    : icom
                    ? Lang.T($"Collega il cavo USB alla presa [USB 1] dell'IC-7610 (sull'IC-7760: presa [USB B] del controller): {HfSunSdr.Brand.Name} trova da solo la porta e prende tutto dalla radio. Per lo skimmer collega anche il cavo USB 3.0 alla presa [USB 2] (IC-7760: presa [USB] del deck RF) e installa il driver Icom «USB I/Q Package» della tua radio.", $"Connect the USB cable to the IC-7610 [USB 1] socket (on the IC-7760: the controller [USB B] socket): {HfSunSdr.Brand.Name} finds the port by itself and takes everything from the radio. For the skimmer also connect the USB 3.0 cable to the [USB 2] socket (IC-7760: the RF deck [USB] socket) and install the Icom \"USB I/Q Package\" driver for your radio.", $"Conecta el cable USB a la toma [USB 1] del IC-7610 (en el IC-7760: la toma [USB B] del controlador): {HfSunSdr.Brand.Name} encuentra el puerto por sí solo y lo toma todo de la radio. Para el skimmer conecta también el cable USB 3.0 a la toma [USB 2] (IC-7760: la toma [USB] del módulo RF) e instala el controlador Icom «USB I/Q Package» de tu radio.", $"Branchez le câble USB sur la prise [USB 1] de l'IC-7610 (sur l'IC-7760 : la prise [USB B] du contrôleur) : {HfSunSdr.Brand.Name} trouve le port tout seul et prend tout de la radio. Pour le skimmer branchez aussi le câble USB 3.0 sur la prise [USB 2] (IC-7760 : la prise [USB] du module RF) et installez le pilote Icom «USB I/Q Package» de votre radio.", $"Подключите USB-кабель к разъёму [USB 1] IC-7610 (на IC-7760 — к разъёму [USB B] контроллера): {HfSunSdr.Brand.Name} сам найдёт порт и всё возьмёт у трансивера. Для скиммера подключите также кабель USB 3.0 к разъёму [USB 2] (IC-7760 — к разъёму [USB] RF-блока) и установите драйвер Icom «USB I/Q Package» для вашего трансивера.", $"Verbinde das USB-Kabel mit der Buchse [USB 1] des IC-7610 (beim IC-7760: Buchse [USB B] des Controllers): {HfSunSdr.Brand.Name} findet den Port selbst und holt alles vom Funkgerät. Für den Skimmer verbinde auch das USB-3.0-Kabel mit der Buchse [USB 2] (IC-7760: Buchse [USB] des HF-Teils) und installiere den Icom-Treiber «USB I/Q Package» für dein Funkgerät.")
                    : mb1
                    ? Lang.T($"Come per la SunSDR: in ExpertSDR3 vai in Opzioni › TCI e metti la spunta su «Enable» (porta di solito 40001). In più {HfSunSdr.Brand.Name} manda la frequenza all'amplificatore (per esempio SPE Expert) come una radio Kenwood, sulla COM1 a 4800 baud: porta e velocità si cambiano in ⚙ › Connessione.", $"As for the SunSDR: in ExpertSDR3 go to Options › TCI and tick \"Enable\" (port usually 40001). In addition {HfSunSdr.Brand.Name} sends the frequency to the amplifier (for example SPE Expert) like a Kenwood radio, on COM1 at 4800 baud: port and speed can be changed in ⚙ › Connection.", $"Como con la SunSDR: en ExpertSDR3 ve a Opciones › TCI y marca «Enable» (puerto normalmente 40001). Además {HfSunSdr.Brand.Name} envía la frecuencia al amplificador (por ejemplo SPE Expert) como una radio Kenwood, por COM1 a 4800 baudios: puerto y velocidad se cambian en ⚙ › Conexión.", $"Comme pour la SunSDR : dans ExpertSDR3 allez dans Options › TCI et cochez «Enable» (port habituel 40001). En plus {HfSunSdr.Brand.Name} envoie la fréquence à l'amplificateur (par exemple SPE Expert) comme une radio Kenwood, sur COM1 à 4800 bauds : port et vitesse se changent dans ⚙ › Connexion.", $"Как для SunSDR: в ExpertSDR3 откройте Options › TCI и отметьте «Enable» (порт обычно 40001). Кроме того, {HfSunSdr.Brand.Name} передаёт частоту усилителю (например SPE Expert) как трансивер Kenwood, по COM1 на 4800 бод: порт и скорость меняются в ⚙ › Подключение.", $"Wie bei der SunSDR: in ExpertSDR3 unter Options › TCI «Enable» anhaken (Port meist 40001). Zusätzlich sendet {HfSunSdr.Brand.Name} die Frequenz wie ein Kenwood-Funkgerät an die Endstufe (zum Beispiel SPE Expert), über COM1 mit 4800 Baud: Port und Geschwindigkeit lassen sich in ⚙ › Verbindung ändern.")
                    : flex
                    ? Lang.T($"Accendi il Flex e apri SmartSDR: {HfSunSdr.Brand.Name} trova la radio da solo in rete. Su Windows, se te lo chiede, consenti {HfSunSdr.Brand.Name} nel firewall per le reti private e pubbliche.", $"Switch on the Flex and open SmartSDR: {HfSunSdr.Brand.Name} finds the radio on the network by itself. On Windows, if asked, allow {HfSunSdr.Brand.Name} through the firewall for private and public networks.", $"Enciende la Flex y abre SmartSDR: {HfSunSdr.Brand.Name} encuentra la radio en la red por sí solo. En Windows, si se te pide, permite {HfSunSdr.Brand.Name} en el cortafuegos para redes privadas y públicas.", $"Allumez la Flex et ouvrez SmartSDR : {HfSunSdr.Brand.Name} trouve la radio sur le réseau tout seul. Sous Windows, si on vous le demande, autorisez {HfSunSdr.Brand.Name} dans le pare-feu pour les réseaux privés et publics.", $"Включите Flex и откройте SmartSDR: {HfSunSdr.Brand.Name} сам найдёт трансивер в сети. В Windows, если спросят, разрешите {HfSunSdr.Brand.Name} в брандмауэре для частных и общественных сетей.", $"Schalte den Flex ein und öffne SmartSDR: {HfSunSdr.Brand.Name} findet das Funkgerät im Netzwerk selbst. Unter Windows erlaube {HfSunSdr.Brand.Name}, falls gefragt, in der Firewall für private und öffentliche Netzwerke.")
                    : Lang.T("In ExpertSDR3 vai in Opzioni › TCI e metti la spunta su «Enable». La porta di solito è 40001: deve essere la stessa qui sotto.", "In ExpertSDR3 go to Options › TCI and tick \"Enable\". The port is usually 40001: it must be the same as below.", "En ExpertSDR3 ve a Opciones › TCI y marca «Enable». El puerto normalmente es 40001: debe ser el mismo que aquí abajo.", "Dans ExpertSDR3 allez dans Options › TCI et cochez «Enable». Le port est d'habitude 40001 : il doit être le même que ci-dessous.", "В ExpertSDR3 откройте Options › TCI и отметьте «Enable». Порт обычно 40001: он должен совпадать с указанным ниже.", "In ExpertSDR3 unter Options › TCI «Enable» anhaken. Der Port ist meist 40001: er muss derselbe sein wie unten.");
            }
            radio.SelectionChanged += (_, _) => Help();
            Help();
            var err = new TextBlock { Foreground = Brushes.OrangeRed, IsVisible = false, Text = Lang.T("Scrivi il tuo nominativo", "Enter your callsign", "Introduce tu indicativo", "Saisissez votre indicatif", "Введите свой позывной", "Gib dein Rufzeichen ein") };
            p.Children.Add(err);
            var ok = new Button { Content = Lang.T("Comincia", "Start", "Empezar", "Commencer", "Начать", "Los geht's"), IsDefault = true, HorizontalAlignment = HorizontalAlignment.Right, Padding = new Thickness(14, 4), Margin = new Thickness(0, 6, 0, 0) };
            ok.Click += (_, _) =>
            {
                string c = (call.Text ?? "").Trim().ToUpperInvariant();
                if (c.Length < 3) { err.IsVisible = true; call.Focus(); return; }
                s.MyCall = c;
                if (Zones(c) is { } z) { s.CqZone = z.cq; s.ItuZone = z.itu; }
                s.Radio = AppSettings.RadioKeys[Math.Max(0, radio.SelectedIndex)];
                if (s.IsMb1) s.CatEnabled = true;
                s.TciPort = (int)(port.Value ?? 40001);
                s.FirstRunDone = true;
                Close(true);
            };
            p.Children.Add(ok);
            p.Children.Add(new TextBlock { Text = Lang.T("Grazie ai sostenitori di", "Thanks to the donors of", "Gracias a los donantes de", "Merci aux donateurs de", "Спасибо спонсорам", "Danke an die Unterstützer von") + " " + HfSunSdr.Brand.Name + ":", FontSize = 13, FontWeight = FontWeight.Bold, Margin = new Thickness(0, 6, 0, 0) });
            p.Children.Add(new TextBlock { Text = string.Join(" · ", CreditsWindow.Supporters), FontSize = 13, TextWrapping = TextWrapping.Wrap, Foreground = new SolidColorBrush(Color.FromRgb(255, 196, 57)) });
            p.Children.Add(new TextBlock { Text = Lang.T("Tutto si può cambiare dopo con il tasto ⚙.", "You can change everything later with the ⚙ button.", "Puedes cambiarlo todo más tarde con el botón ⚙.", "Vous pourrez tout changer plus tard avec le bouton ⚙.", "Всё можно изменить позже кнопкой ⚙.", "Alles lässt sich später mit der Taste ⚙ ändern."), Foreground = Brushes.Gray, FontSize = 13 });
            Content = p;
            Opened += (_, _) => call.Focus();
        }
    }

    /// <summary>
    /// Dopo 5 accensioni del modo contest o un mese di utilizzo: CWKey è gratuito, e chi lo trova utile può sostenerne lo sviluppo con PayPal
    /// (25 € in evidenza, gli altri importi facoltativi). Non blocca nulla: «Continua» chiude e il contest resta acceso; «Non mostrare più» la spegne per sempre.
    /// </summary>
    /// <summary>Hunt DX: il nominativo del DX da cercare (vuoto = nessuno).</summary>
    public sealed class HuntWindow : Window
    {
        public string Call { get; private set; } = "";

        public HuntWindow(string current)
        {
            Title = "DX Alert";
            Width = 340; SizeToContent = SizeToContent.Height;
            CanResize = false;
            FontSize = 14;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var p = new StackPanel { Margin = new Thickness(16), Spacing = 8 };
            p.Children.Add(new TextBlock { Text = Lang.T("Nominativo del DX da cercare", "Callsign of the DX to hunt", "Indicativo del DX a cazar", "Indicatif du DX à chasser", "Позывной DX для охоты", "Rufzeichen des gesuchten DX"), FontWeight = FontWeight.SemiBold });
            var box = new TextBox { Text = current, FontFamily = new FontFamily("Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace"), FontSize = 16 };
            p.Children.Add(box);
            p.Children.Add(new TextBlock { Text = Lang.T("Quando lo skimmer lo decodifica, in qualunque punto del panorama, il tasto DX Alert lampeggia. Vuoto: nessun DX.", "When the skimmer decodes it anywhere in the panorama, the DX Alert button blinks. Empty: no DX.", "Cuando el skimmer lo decodifica en cualquier punto del panorama, el botón DX Alert parpadea. Vacío: ningún DX.", "Quand le skimmer le décode n'importe où dans le panorama, le bouton DX Alert clignote. Vide : aucun DX.", "Когда скиммер декодирует его в любом месте панорамы, кнопка DX Alert мигает. Пусто: без DX.", "Wenn der Skimmer es irgendwo im Panorama dekodiert, blinkt die Taste DX Alert. Leer: kein DX."), Foreground = Brushes.Gray, FontSize = 12, TextWrapping = TextWrapping.Wrap });
            var ok = new Button { Content = "OK", IsDefault = true, Padding = new Thickness(14, 4) };
            var cancel = new Button { Content = Lang.T("Annulla", "Cancel", "Cancelar", "Annuler", "Отмена", "Abbrechen"), IsCancel = true, Padding = new Thickness(14, 4) };
            ok.Click += (_, _) => { Call = (box.Text ?? "").Trim().ToUpperInvariant(); Close(true); };
            cancel.Click += (_, _) => Close(false);
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, HorizontalAlignment = HorizontalAlignment.Right };
            row.Children.Add(ok); row.Children.Add(cancel);
            p.Children.Add(row);
            Content = p;
            Opened += (_, _) => { box.Focus(); box.SelectAll(); };
        }
    }

    public sealed class SupportWindow : Window
    {
        /// <summary>Spuntato «Non mostrare più».</summary>
        public bool DontShowAgain { get; private set; }
        internal const string PayPal = "https://paypal.me/IZ0JNY";

        /// <summary>Intestazione grande: nome del programma, chi l'ha sviluppato e il sito (uguale nel contributo e nei credits).</summary>
        internal static StackPanel Header(Visual owner, string? version = null)
        {
            var h = new StackPanel { Spacing = 2 };
            h.Children.Add(new TextBlock { Text = HfSunSdr.Brand.Name + (version != null ? " " + version : ""), FontSize = 26, FontWeight = FontWeight.Bold });
            h.Children.Add(new TextBlock { Text = HfSunSdr.Brand.DevelopedBy, FontSize = 17, FontWeight = FontWeight.SemiBold });
            var site = new Button { Content = "www.iz0jny.it/cwkey", Padding = new Thickness(0), Background = Brushes.Transparent, BorderThickness = new Thickness(0), Foreground = Brushes.LightSkyBlue, FontSize = 14, Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand) };
            site.Click += (_, _) => CreditsWindow.Open(owner, "https://www.iz0jny.it/cwkey/");
            h.Children.Add(site);
            return h;
        }

        /// <summary>Testo e tasto PayPal del contributo (uguale nel contributo e nei credits).</summary>
        internal static StackPanel Panel(Visual owner)
        {
            var p = new StackPanel { Spacing = 8 };
            p.Children.Add(new TextBlock
            {
                TextWrapping = TextWrapping.Wrap, FontSize = 13,
                Text = Lang.T($"{HfSunSdr.Brand.Name} è gratuito e nasce dalla passione per il CW. Se ti piace e lo usi regolarmente, considera di mandare un piccolo contributo a chi lo ha sviluppato: anche un piccolo gesto aiuta a farlo crescere.",
                    $"{HfSunSdr.Brand.Name} is free and was born from a passion for CW. If you like it and use it regularly, please consider sending a small contribution to its developer: even a small gesture helps it grow.", $"{HfSunSdr.Brand.Name} es gratuito y nace de la pasión por el CW. Si te gusta y lo usas con regularidad, considera enviar una pequeña contribución a quien lo ha desarrollado: incluso un pequeño gesto ayuda a que crezca.", $"{HfSunSdr.Brand.Name} est gratuit et né de la passion pour la CW. S'il vous plaît et que vous l'utilisez régulièrement, pensez à envoyer une petite contribution à son développeur : même un petit geste l'aide à grandir.", $"{HfSunSdr.Brand.Name} бесплатен и создан из любви к телеграфу. Если он вам нравится и вы пользуетесь им регулярно, подумайте о небольшом пожертвовании разработчику: даже маленький жест помогает ему расти.", $"{HfSunSdr.Brand.Name} ist kostenlos und aus Leidenschaft für CW entstanden. Wenn es dir gefällt und du es regelmäßig benutzt, denk über einen kleinen Beitrag an den Entwickler nach: auch eine kleine Geste hilft, es weiterzuentwickeln."),
            });
            var main = new Button
            {
                Content = Lang.T("Contributo con PayPal (a piacere)", "Contribute with PayPal (as you wish)", "Contribuir con PayPal (lo que quieras)", "Contribuer avec PayPal (à votre gré)", "Поддержать через PayPal (сколько хотите)", "Mit PayPal unterstützen (nach Belieben)"), HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center,
                Padding = new Thickness(10, 7), FontSize = 14, FontWeight = FontWeight.SemiBold, Foreground = Brushes.Black, Background = new SolidColorBrush(Color.FromRgb(255, 196, 57)),
            };
            main.Click += (_, _) => CreditsWindow.Open(owner, PayPal);
            p.Children.Add(main);
            p.Children.Add(new TextBlock { Text = Lang.T("Contatto: ivan@iz0jny.it", "Contact: ivan@iz0jny.it", "Contacto: ivan@iz0jny.it", "Contact : ivan@iz0jny.it", "Контакт: ivan@iz0jny.it", "Kontakt: ivan@iz0jny.it"), Foreground = Brushes.LightGray, FontSize = 12, HorizontalAlignment = HorizontalAlignment.Center });
            p.Children.Add(new TextBlock { Text = Lang.T("Grazie e buoni DX! 73 de IZ0JNY", "Thank you and good DX! 73 de IZ0JNY", "¡Gracias y buenos DX! 73 de IZ0JNY", "Merci et bons DX ! 73 de IZ0JNY", "Спасибо и хороших DX! 73 de IZ0JNY", "Danke und gute DX! 73 de IZ0JNY"), Foreground = Brushes.Gray, FontSize = 12 });
            return p;
        }

        public SupportWindow()
        {
            Title = Lang.T($"Contributo volontario per {HfSunSdr.Brand.Name}", $"Voluntary contribution to {HfSunSdr.Brand.Name}", $"Contribución voluntaria a {HfSunSdr.Brand.Name}", $"Contribution volontaire à {HfSunSdr.Brand.Name}", $"Добровольная поддержка {HfSunSdr.Brand.Name}", $"Freiwilliger Beitrag zu {HfSunSdr.Brand.Name}");
            Width = 440; SizeToContent = SizeToContent.Height;
            CanResize = false;
            FontSize = 13;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var p = new StackPanel { Margin = new Thickness(18), Spacing = 10 };
            p.Children.Add(Header(this));
            p.Children.Add(Panel(this));
            var donors = new StackPanel { Spacing = 2 };
            donors.Children.Add(new TextBlock { Text = Lang.T("Sostenitori", "Donors", "Donantes", "Donateurs", "Спонсоры", "Unterstützer"), FontSize = 13, FontWeight = FontWeight.Bold });
            donors.Children.Add(new TextBlock { Text = string.Join("\n", CreditsWindow.Supporters), FontSize = 12, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap });
            p.Children.Add(donors);
            var never = new CheckBox { Content = Lang.T("Non mostrare più", "Don't show again", "No volver a mostrar", "Ne plus afficher", "Больше не показывать", "Nicht mehr anzeigen"), FontSize = 12 };
            never.IsCheckedChanged += (_, _) => DontShowAgain = never.IsChecked == true;
            var cont = new Button { Content = Lang.T("Continua", "Continue", "Continuar", "Continuer", "Продолжить", "Weiter"), IsDefault = true, IsCancel = true, HorizontalAlignment = HorizontalAlignment.Right, Padding = new Thickness(14, 4) };
            cont.Click += (_, _) => Close();
            var bottom = new DockPanel();
            DockPanel.SetDock(cont, Dock.Right);
            bottom.Children.Add(cont);
            bottom.Children.Add(never);
            p.Children.Add(bottom);
            Content = p;
        }
    }

    /// <summary>
    /// CWKey è già aperto su questo PC: si sceglie (o si crea) una sessione per aprirne un'altra copia,
    /// con le sue impostazioni, la sua porta spot e il suo registro.
    /// </summary>
    public sealed class SessionWindow : Window
    {
        public event Action<string>? Chosen;

        public SessionWindow()
        {
            Title = HfSunSdr.Brand.N(Lang.T("CWKey è già aperto", "CWKey is already open", "CWKey ya está abierto", "CWKey est déjà ouvert", "CWKey уже открыт", "CWKey ist schon geöffnet"));
            Width = 460; SizeToContent = SizeToContent.Height;
            CanResize = false;
            FontSize = 13;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Topmost = true;   // la copia già aperta di solito è «sempre in primo piano»: questa finestra deve stare sopra
            var p = new StackPanel { Margin = new Thickness(18), Spacing = 10 };
            p.Children.Add(new TextBlock { Text = HfSunSdr.Brand.N(Lang.T("Aprire un'altra copia di CWKey?", "Open another copy of CWKey?", "¿Abrir otra copia de CWKey?", "Ouvrir une autre copie de CWKey ?", "Открыть ещё одну копию CWKey?", "Eine weitere Kopie von CWKey öffnen?")), FontSize = 16, FontWeight = FontWeight.Bold });
            p.Children.Add(new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                Text = HfSunSdr.Brand.N(Lang.T("CWKey è già aperto su questo PC. Per aprirne un'altra copia (per esempio un secondo skimmer su un'altra radio o un altro ricevitore) scegli una sessione: ogni sessione ha le sue impostazioni, la sua porta spot e il suo registro.",
                    "CWKey is already open on this PC. To open another copy (for example a second skimmer on another radio or receiver) choose a session: each session has its own settings, spot port and log.",
                    "CWKey ya está abierto en este PC. Para abrir otra copia (por ejemplo un segundo skimmer en otra radio u otro receptor) elige una sesión: cada sesión tiene sus propios ajustes, su puerto de spots y su registro.",
                    "CWKey est déjà ouvert sur ce PC. Pour en ouvrir une autre copie (par exemple un second skimmer sur une autre radio ou un autre récepteur), choisissez une session : chaque session a ses propres réglages, son port de spots et son journal.",
                    "CWKey уже открыт на этом ПК. Чтобы открыть ещё одну копию (например, второй скиммер на другом трансивере или приёмнике), выберите сеанс: у каждого сеанса свои настройки, свой порт спотов и свой журнал.",
                    "CWKey ist auf diesem PC schon geöffnet. Um eine weitere Kopie zu öffnen (zum Beispiel einen zweiten Skimmer an einem anderen Funkgerät oder Empfänger), wähle eine Sitzung: jede Sitzung hat ihre eigenen Einstellungen, ihren Spot-Port und ihr Protokoll.")),
            });
            var names = Settings.AppSettings.Sessions();
            var list = new ListBox { MaxHeight = 160 };
            foreach (var n in names)
            {
                bool busy = Instances.InUse(n);
                list.Items.Add(new ListBoxItem { Content = busy ? n + Lang.T("  (già aperta)", "  (already open)", "  (ya abierta)", "  (déjà ouverte)", "  (уже открыт)", "  (schon geöffnet)") : n, Tag = n, IsEnabled = !busy });
            }
            if (names.Length > 0)
            {
                p.Children.Add(new TextBlock { Text = Lang.T("Sessioni", "Sessions", "Sesiones", "Sessions", "Сеансы", "Sitzungen"), FontWeight = FontWeight.SemiBold });
                p.Children.Add(list);
            }
            var newRow = new DockPanel();
            var lbl = new TextBlock { Text = Lang.T("Nuova sessione:", "New session:", "Nueva sesión:", "Nouvelle session :", "Новый сеанс:", "Neue Sitzung:"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
            DockPanel.SetDock(lbl, Dock.Left);
            int k = 2; while (System.Linq.Enumerable.Contains(names, $"Skimmer{k}", StringComparer.OrdinalIgnoreCase)) k++;
            var name = new TextBox { Text = names.Length == 0 ? "Skimmer2" : "", Watermark = $"Skimmer{k}", MaxLength = 24 };
            newRow.Children.Add(lbl);
            newRow.Children.Add(name);
            p.Children.Add(newRow);
            p.Children.Add(new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brushes.Gray, FontSize = 12,
                Text = Lang.T("Una sessione nuova parte dalle impostazioni di adesso (nominativo, macro, colori) con la porta spot successiva libera (7301, 7302…). Poi in ⚙ scegli la radio, il ricevitore o la slice.",
                    "A new session starts from the current settings (callsign, macros, colours) with the next free spot port (7301, 7302…). Then choose the radio, receiver or slice in ⚙.",
                    "Una sesión nueva parte de los ajustes actuales (indicativo, macros, colores) con el siguiente puerto de spots libre (7301, 7302…). Luego elige en ⚙ la radio, el receptor o la slice.",
                    "Une nouvelle session part des réglages actuels (indicatif, macros, couleurs) avec le port de spots libre suivant (7301, 7302…). Choisissez ensuite dans ⚙ la radio, le récepteur ou la slice.",
                    "Новый сеанс начинается с текущих настроек (позывной, макросы, цвета) и следующего свободного порта спотов (7301, 7302…). Затем выберите в ⚙ трансивер, приёмник или slice.",
                    "Eine neue Sitzung beginnt mit den jetzigen Einstellungen (Rufzeichen, Makros, Farben) und dem nächsten freien Spot-Port (7301, 7302…). Dann in ⚙ Funkgerät, Empfänger oder Slice wählen.") });
            var err = new TextBlock { Foreground = Brushes.OrangeRed, IsVisible = false, TextWrapping = TextWrapping.Wrap };
            p.Children.Add(err);
            var open = new Button { Content = Lang.T("Apri", "Open", "Abrir", "Ouvrir", "Открыть", "Öffnen"), IsDefault = true, Padding = new Thickness(18, 4) };
            var cancel = new Button { Content = Lang.T("Annulla", "Cancel", "Cancelar", "Annuler", "Отмена", "Abbrechen"), IsCancel = true, Padding = new Thickness(14, 4), Margin = new Thickness(0, 0, 8, 0) };
            list.SelectionChanged += (_, _) => { if (list.SelectedItem != null) name.Text = ""; };
            name.TextChanged += (_, _) => { if (!string.IsNullOrWhiteSpace(name.Text)) list.SelectedItem = null; };
            open.Click += (_, _) =>
            {
                string pick = list.SelectedItem is ListBoxItem li && li.Tag is string t ? t : Settings.AppSettings.SafeSession(string.IsNullOrWhiteSpace(name.Text) ? name.Watermark : name.Text);
                if (pick.Length == 0) return;
                if (!Instances.TryTake(pick))
                {
                    err.Text = Lang.T($"La sessione «{pick}» è già aperta: scegline un'altra.", $"Session \"{pick}\" is already open: choose another one.", $"La sesión «{pick}» ya está abierta: elige otra.", $"La session «{pick}» est déjà ouverte : choisissez-en une autre.", $"Сеанс «{pick}» уже открыт: выберите другой.", $"Die Sitzung «{pick}» ist schon geöffnet: wähle eine andere.");
                    err.IsVisible = true;
                    return;
                }
                Chosen?.Invoke(pick);
            };
            cancel.Click += (_, _) => Close();
            var bottom = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            bottom.Children.Add(cancel);
            bottom.Children.Add(open);
            p.Children.Add(bottom);
            Content = p;
        }
    }

    /// <summary>Avviso alla prima apertura di ogni versione nuova: lo sviluppo pubblico si ferma qui, per nuovi sviluppi e supporto scrivere all'autore; grazie ai sostenitori.</summary>
    public sealed class EndNoticeWindow : Window
    {
        internal const string Source = "https://github.com/IZ0JNY/CWKey";

        public static string Head => Lang.T("Lo sviluppo di CWKey si ferma qui", "CWKey development stops here", "El desarrollo de CWKey termina aquí", "Le développement de CWKey s'arrête ici", "Разработка CWKey на этом завершена", "Die Entwicklung von CWKey endet hier");
        public static string Body => Lang.T(
            "Con la versione 1.2 lo sviluppo pubblico di CWKey si ferma qui. Le richieste sono state tante, ma il tempo e i contributi sono pochi.\n\nCWKey è già completo e funzionante, e continuerà a funzionare così com'è. Il codice sorgente è libero (GNU GPL 3.0) su GitHub: chi vuole può prenderlo e portare avanti lo sviluppo.\n\nChi è interessato a nuovi sviluppi e al supporto può scrivere all'autore: ivan@iz0jny.it",
            "With version 1.2, public development of CWKey stops here. There have been many requests, but time and contributions are scarce.\n\nCWKey is already complete and working, and it will keep working as it is. The source code is free (GNU GPL 3.0) on GitHub: anyone who wishes can take it and carry on the development.\n\nIf you are interested in new developments and support, please write to the author: ivan@iz0jny.it",
            "Con la versión 1.2, el desarrollo público de CWKey termina aquí. Las peticiones han sido muchas, pero el tiempo y las contribuciones son pocos.\n\nCWKey ya está completo y funciona, y seguirá funcionando tal como está. El código fuente es libre (GNU GPL 3.0) en GitHub: quien quiera puede tomarlo y continuar el desarrollo.\n\nQuien esté interesado en nuevos desarrollos y soporte puede escribir al autor: ivan@iz0jny.it",
            "Avec la version 1.2, le développement public de CWKey s'arrête ici. Les demandes ont été nombreuses, mais le temps et les contributions sont rares.\n\nCWKey est déjà complet et fonctionne, et il continuera à fonctionner tel quel. Le code source est libre (GNU GPL 3.0) sur GitHub : qui le souhaite peut le reprendre et poursuivre le développement.\n\nSi vous êtes intéressé par de nouveaux développements et du support, écrivez à l'auteur : ivan@iz0jny.it",
            "Версией 1.2 публичная разработка CWKey завершается. Пожеланий было много, но времени и пожертвований мало.\n\nCWKey уже готов и работает, и будет работать так же и дальше. Исходный код свободный (GNU GPL 3.0) и лежит на GitHub: любой желающий может взять его и продолжить разработку.\n\nЕсли вас интересуют новые разработки и поддержка, пишите автору: ivan@iz0jny.it",
            "Mit Version 1.2 endet die öffentliche Entwicklung von CWKey. Es gab viele Wünsche, aber Zeit und Spenden sind knapp.\n\nCWKey ist bereits vollständig und funktioniert, und es wird so weiter funktionieren, wie es ist. Der Quellcode ist frei (GNU GPL 3.0) auf GitHub: wer möchte, kann ihn übernehmen und die Entwicklung fortsetzen.\n\nWer an neuen Entwicklungen und Support interessiert ist, schreibt bitte dem Autor: ivan@iz0jny.it");
        public static string Thanks => Lang.T("Un grazie di cuore ai sostenitori che hanno contribuito:", "Heartfelt thanks to the donors who contributed:", "Un sincero agradecimiento a los donantes que han contribuido:", "Un grand merci aux donateurs qui ont contribué :", "Сердечное спасибо всем, кто поддержал проект:", "Herzlichen Dank an die Unterstützer, die beigetragen haben:");
        public static string Bye => Lang.T("73 e buoni DX, Ivan IZ0JNY", "73 and good DX, Ivan IZ0JNY", "73 y buenos DX, Ivan IZ0JNY", "73 et bons DX, Ivan IZ0JNY", "73 и хороших DX, Иван IZ0JNY", "73 und gute DX, Ivan IZ0JNY");

        public EndNoticeWindow()
        {
            Title = Head;
            Width = 480; SizeToContent = SizeToContent.Height;
            CanResize = false;
            FontSize = 13;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var p = new StackPanel { Margin = new Thickness(18), Spacing = 10 };
            p.Children.Add(SupportWindow.Header(this, "1.2"));
            p.Children.Add(new TextBlock { Text = Head, FontSize = 16, FontWeight = FontWeight.Bold, TextWrapping = TextWrapping.Wrap });
            p.Children.Add(new TextBlock { Text = Body, TextWrapping = TextWrapping.Wrap });
            var thanks = new StackPanel { Spacing = 3 };
            thanks.Children.Add(new TextBlock { Text = Thanks, TextWrapping = TextWrapping.Wrap });
            thanks.Children.Add(new TextBlock { Text = string.Join(" · ", CreditsWindow.Supporters), FontSize = 14, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap, Foreground = new SolidColorBrush(Color.FromRgb(255, 196, 57)) });
            p.Children.Add(thanks);
            p.Children.Add(new TextBlock { Text = Bye, FontWeight = FontWeight.SemiBold });
            var ok = new Button { Content = "OK", IsDefault = true, IsCancel = true, Padding = new Thickness(18, 4) };
            ok.Click += (_, _) => Close();
            var src = new Button { Content = Lang.T("Codice sorgente su GitHub", "Source code on GitHub", "Código fuente en GitHub", "Code source sur GitHub", "Исходный код на GitHub", "Quellcode auf GitHub"), HorizontalAlignment = HorizontalAlignment.Left };
            src.Click += (_, _) => CreditsWindow.Open(this, Source);
            var bottom = new DockPanel();
            DockPanel.SetDock(ok, Dock.Right);
            bottom.Children.Add(ok);
            bottom.Children.Add(src);
            p.Children.Add(bottom);
            Content = p;
        }
    }

    /// <summary>IC-7610/IC-7760 su Windows: manca il driver IQ di Icom («USB I/Q Package for HDSDR»), cosa fare.</summary>
    public sealed class IcomDriverWindow : Window
    {
        // pagine Icom del «USB I/Q Package for HDSDR» (driver della presa IQ e ExtIO per HDSDR)
        internal const string Ic7610Page = "https://www.icomjapan.com/support/firmware_driver/1956/";
        internal const string Ic7760Page = "https://www.icomjapan.com/support/firmware_driver/4190/";

        public IcomDriverWindow(string model)
        {
            string b = HfSunSdr.Brand.Name;
            string iq = model switch { "IC-7610" => "[USB 2]", "IC-7760" => "[USB] (RF deck)", _ => "[USB 2] (IC-7610) / [USB] (IC-7760 RF deck)" };
            Title = Lang.T("Driver IQ Icom non installato", "Icom IQ driver not installed", "Controlador IQ de Icom no instalado", "Pilote IQ Icom non installé", "Драйвер IQ Icom не установлен", "Icom-IQ-Treiber nicht installiert");
            Width = 480; SizeToContent = SizeToContent.Height;
            CanResize = false;
            FontSize = 13;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var p = new StackPanel { Margin = new Thickness(18), Spacing = 10 };
            p.Children.Add(new TextBlock { Text = Lang.T("Manca il driver IQ di Icom", "The Icom IQ driver is missing", "Falta el controlador IQ de Icom", "Le pilote IQ d'Icom manque", "Нет драйвера IQ от Icom", "Der Icom-IQ-Treiber fehlt"), FontSize = 18, FontWeight = FontWeight.Bold, Foreground = new SolidColorBrush(Color.FromRgb(255, 196, 57)) });
            p.Children.Add(new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                Text = Lang.T($"Su questo PC non c'è il driver Icom per la presa IQ {iq} dell'{model}. {b} si collega lo stesso (frequenza, macro e trasmissione), ma lo skimmer e il decodificatore restano senza segnale.",
                    $"This PC does not have the Icom driver for the {iq} IQ socket of the {model}. {b} still connects (frequency, macros and transmit), but the skimmer and the decoder get no signal.",
                    $"Este PC no tiene el controlador de Icom para la toma IQ {iq} del {model}. {b} se conecta igualmente (frecuencia, macros y transmisión), pero el skimmer y el decodificador se quedan sin señal.",
                    $"Ce PC n'a pas le pilote Icom pour la prise IQ {iq} de l'{model}. {b} se connecte quand même (fréquence, macros et émission), mais le skimmer et le décodeur ne reçoivent aucun signal.",
                    $"На этом ПК нет драйвера Icom для разъёма IQ {iq} трансивера {model}. {b} всё равно подключается (частота, макросы и передача), но скиммер и декодер остаются без сигнала.",
                    $"Auf diesem PC fehlt der Icom-Treiber für die IQ-Buchse {iq} des {model}. {b} verbindet sich trotzdem (Frequenz, Makros und Senden), aber Skimmer und Decoder bekommen kein Signal."),
            });
            p.Children.Add(new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                Text = Lang.T($"1. Scarica dal sito Icom il «USB I/Q Package for HDSDR» dell'{model}.\n2. Apri lo zip e installa il driver che c'è dentro.\n3. Collega il cavo USB 3.0 alla presa {iq} della radio e a una porta USB 3.0 del PC.\n{b} trova la presa da solo, senza riavviare.",
                    $"1. Download the \"USB I/Q Package for HDSDR\" for the {model} from the Icom website.\n2. Open the zip and install the driver inside it.\n3. Connect the USB 3.0 cable to the radio's {iq} socket and to a USB 3.0 port on the PC.\n{b} finds the socket by itself, no restart needed.",
                    $"1. Descarga de la web de Icom el «USB I/Q Package for HDSDR» del {model}.\n2. Abre el zip e instala el controlador que contiene.\n3. Conecta el cable USB 3.0 a la toma {iq} de la radio y a un puerto USB 3.0 del PC.\n{b} encuentra la toma solo, sin reiniciar.",
                    $"1. Téléchargez sur le site Icom le «USB I/Q Package for HDSDR» de l'{model}.\n2. Ouvrez le zip et installez le pilote qu'il contient.\n3. Branchez le câble USB 3.0 sur la prise {iq} de la radio et sur un port USB 3.0 du PC.\n{b} trouve la prise tout seul, sans redémarrer.",
                    $"1. Скачайте с сайта Icom «USB I/Q Package for HDSDR» для {model}.\n2. Откройте zip и установите драйвер из него.\n3. Подключите кабель USB 3.0 к разъёму {iq} трансивера и к порту USB 3.0 ПК.\n{b} сам найдёт разъём, перезапуск не нужен.",
                    $"1. Das «USB I/Q Package for HDSDR» für den {model} von der Icom-Website herunterladen.\n2. Das Zip öffnen und den enthaltenen Treiber installieren.\n3. Das USB-3.0-Kabel an die Buchse {iq} des Funkgeräts und an einen USB-3.0-Port des PCs anschließen.\n{b} findet die Buchse von selbst, ohne Neustart."),
            });
            var ok = new Button { Content = "OK", IsDefault = true, IsCancel = true, Padding = new Thickness(18, 4) };
            ok.Click += (_, _) => Close();
            var bottom = new DockPanel();
            DockPanel.SetDock(ok, Dock.Right);
            bottom.Children.Add(ok);
            var page = new Button { Content = Lang.T("Apri la pagina Icom", "Open the Icom page", "Abrir la página de Icom", "Ouvrir la page Icom", "Открыть страницу Icom", "Icom-Seite öffnen"), HorizontalAlignment = HorizontalAlignment.Left, Padding = new Thickness(12, 4) };
            page.Click += (_, _) => CreditsWindow.Open(this, model == "IC-7760" ? Ic7760Page : Ic7610Page);
            bottom.Children.Add(page);
            p.Children.Add(bottom);
            Content = p;
        }
    }

    public sealed class SettingsWindow : Window
    {
        /// <summary>Colori proposti in ⚙ (testo e spot).</summary>
        private static readonly (string name, uint argb)[] BackPalette =
        {
            (Lang.T("Nero", "Black", "Negro", "Noir", "Чёрный", "Schwarz"), 0xFF000000), (Lang.T("Grigio antracite", "Charcoal", "Carbón", "Anthracite", "Угольный", "Anthrazit"), 0xFF0A0E14), (Lang.T("Grigio scuro", "Dark grey", "Gris oscuro", "Gris foncé", "Тёмно-серый", "Dunkelgrau"), 0xFF1E2126),
            (Lang.T("Grigio ardesia", "Slate grey", "Gris pizarra", "Gris ardoise", "Сине-серый", "Schiefergrau"), 0xFF2B3138), (Lang.T("Grigio medio", "Medium grey", "Gris medio", "Gris moyen", "Серый средний", "Mittelgrau"), 0xFF3A3F46),
            (Lang.T("Blu notte", "Midnight blue", "Azul medianoche", "Bleu nuit", "Полуночно-синий", "Mitternachtsblau"), 0xFF0A1428), (Lang.T("Blu scuro", "Dark blue", "Azul oscuro", "Bleu foncé", "Тёмно-синий", "Dunkelblau"), 0xFF0E2244), (Lang.T("Blu marino", "Navy blue", "Azul marino", "Bleu marine", "Морской синий", "Marineblau"), 0xFF14305A),
            (Lang.T("Petrolio", "Teal", "Verde azulado", "Bleu sarcelle", "Сине-зелёный", "Petrol"), 0xFF0A2A30), (Lang.T("Verde scuro", "Dark green", "Verde oscuro", "Vert foncé", "Тёмно-зелёный", "Dunkelgrün"), 0xFF0A1E14), (Lang.T("Verde bosco", "Forest green", "Verde bosque", "Vert forêt", "Лесной зелёный", "Waldgrün"), 0xFF143820),
            (Lang.T("Viola scuro", "Dark purple", "Morado oscuro", "Violet foncé", "Тёмно-фиолетовый", "Dunkelviolett"), 0xFF1E1030), (Lang.T("Bordeaux scuro", "Dark burgundy", "Burdeos oscuro", "Bordeaux foncé", "Тёмно-бордовый", "Dunkles Bordeaux"), 0xFF22090E), (Lang.T("Marrone scuro", "Dark brown", "Marrón oscuro", "Brun foncé", "Тёмно-коричневый", "Dunkelbraun"), 0xFF2A1A0E),
        };
        private static readonly (string name, uint argb)[] Palette =
        {
            (Lang.T("Bianco", "White", "Blanco", "Blanc", "Белый", "Weiß"), 0xFFFFFFFF), (Lang.T("Grigio chiaro", "Light grey", "Gris claro", "Gris clair", "Светло-серый", "Hellgrau"), 0xFFC8C8C8), (Lang.T("Grigio", "Grey", "Gris", "Gris", "Серый", "Grau"), 0xFF8A929A),
            (Lang.T("Verde", "Green", "Verde", "Vert", "Зелёный", "Grün"), 0xFF22A447), (Lang.T("Verde chiaro", "Light green", "Verde claro", "Vert clair", "Светло-зелёный", "Hellgrün"), 0xFF7CFC00),
            (Lang.T("Giallo", "Yellow", "Amarillo", "Jaune", "Жёлтый", "Gelb"), 0xFFFFE135), (Lang.T("Oro", "Gold", "Oro", "Or", "Золотой", "Gold"), 0xFFFFD700),
            (Lang.T("Arancione", "Orange", "Naranja", "Orange", "Оранжевый", "Orange"), 0xFFFFAA28), (Lang.T("Rosso", "Red", "Rojo", "Rouge", "Красный", "Rot"), 0xFFFF4040),
            (Lang.T("Rosa", "Pink", "Rosa", "Rose", "Розовый", "Rosa"), 0xFFFF77C8), (Lang.T("Viola", "Purple", "Morado", "Violet", "Фиолетовый", "Violett"), 0xFFB070FF),
            (Lang.T("Blu", "Blue", "Azul", "Bleu", "Синий", "Blau"), 0xFF3C8CFF), (Lang.T("Azzurro", "Light blue", "Azul claro", "Bleu clair", "Голубой", "Hellblau"), 0xFF87CEFA),
            (Lang.T("Ciano", "Cyan", "Cian", "Cyan", "Бирюзовый", "Cyan"), 0xFF00E5FF), (Lang.T("Ambra", "Amber", "Ámbar", "Ambre", "Янтарный", "Bernstein"), 0xFFFFBF00),
        };

        /// <summary>Chiamata quando si sceglie un colore: la finestra principale lo mostra subito (Annulla torna indietro).</summary>
        public Action? LivePreview { get; set; }

        /// <summary>Finestra da aprire dopo la chiusura ("firstrun", "support" o vuoto).</summary>
        public string ShowAfter { get; private set; } = "";

        public SettingsWindow(AppSettings s)
        {
            Title = Lang.T("Impostazioni", "Settings", "Configuración", "Paramètres", "Настройки", "Einstellungen");
            Width = 900; Height = 620;
            FontSize = 14;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            // schede: ogni gruppo di impostazioni ha la sua (Stazione, Connessione, Visualizzazione, Decodifica, Skimmer e spot, Log e aggiornamenti)
            var tabs = new TabControl { Margin = new Thickness(6, 4, 6, 0) };
            var grids = new Dictionary<string, (Grid grid, int row)>();
            foreach (var (key, title) in new[]
            {
                ("station", Lang.T("Stazione", "Station", "Estación", "Station", "Станция", "Station")), ("radio", Lang.T("Connessione", "Connection", "Conexión", "Connexion", "Подключение", "Verbindung")), ("look", Lang.T("Visualizzazione", "Display", "Visualización", "Affichage", "Вид", "Anzeige")),
                ("decode", Lang.T("Decodifica", "Decoding", "Decodificación", "Décodage", "Декодирование", "Dekodierung")), ("skim", Lang.T("Skimmer e spot", "Skimmer & spots", "Skimmer y spots", "Skimmer et spots", "Скиммер и споты", "Skimmer und Spots")), ("contest", "Contest"), ("log", Lang.T("Log e aggiornamenti", "Log & updates", "Log y actualizaciones", "Log et mises à jour", "Журнал и обновления", "Log und Updates")),
            })
            {
                var gr = new Grid { ColumnDefinitions = new ColumnDefinitions("220,*"), Margin = new Thickness(8, 8, 12, 8) };
                grids[key] = (gr, 0);
                tabs.Items.Add(new TabItem { Header = new TextBlock { Text = title, FontSize = 14 }, Content = new ScrollViewer { Content = gr, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled } });
            }
            var g = grids["station"].grid;
            int row = 0;
            string curTab = "station";
            // da qui in poi Add e Head scrivono nella scheda scelta
            void Tab(string key)
            {
                grids[curTab] = (g, row);
                curTab = key;
                (g, row) = grids[key];
            }
            var labels = new System.Collections.Generic.Dictionary<Control, TextBlock>();
            T Add<T>(string label, T c) where T : Control
            {
                g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                var l = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 3, 8, 3) };
                Grid.SetRow(l, row); Grid.SetRow(c, row); Grid.SetColumn(c, 1);
                c.Margin = new Thickness(0, 2);
                g.Children.Add(l); g.Children.Add(c);
                labels[c] = l;
                row++;
                return c;
            }
            TextBlock Head(string text)
            {
                g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                var h = new TextBlock { Text = text, FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, row == 0 ? 0 : 10, 0, 2), Foreground = Brushes.LightSkyBlue };
                Grid.SetRow(h, row); Grid.SetColumnSpan(h, 2);
                g.Children.Add(h);
                row++;
                return h;
            }
            // righe che si vedono solo per un tipo di radio (con la loro etichetta)
            void SetRowVisible(Control c, bool v)
            {
                c.IsVisible = v;
                if (labels.TryGetValue(c, out var l)) l.IsVisible = v;
            }
            NumericUpDown Num(double v, double min, double max, double inc, string fmt = "0") =>
                new() { Value = (decimal)v, Minimum = (decimal)min, Maximum = (decimal)max, Increment = (decimal)inc, FormatString = fmt };

            Head("Lingua / Language / Idioma");
            // le sei lingue scritte nel codice, poi quelle da file (per esempio il romeno)
            var langCodes = new List<string> { "", "it", "en", "es", "fr", "ru", "de" };
            var langNames = new List<string> { "Automatica / Automatic / Automático", "Italiano", "English", "Español", "Français", "Русский", "Deutsch" };
            foreach (var fl in Lang.FileLanguages) { langCodes.Add(fl.Code); langNames.Add(fl.Name); }
            var lang = Add("Lingua / Language / Idioma", new ComboBox { ItemsSource = langNames, SelectedIndex = Math.Max(0, langCodes.IndexOf(s.Language ?? "")) });
            ToolTip.SetTip(lang, Lang.T($"La nuova lingua vale dal prossimo avvio di {HfSunSdr.Brand.Name}", $"The new language applies from the next start of {HfSunSdr.Brand.Name}", $"El nuevo idioma se aplica desde el próximo inicio de {HfSunSdr.Brand.Name}", $"La nouvelle langue s'applique au prochain démarrage de {HfSunSdr.Brand.Name}", $"Новый язык будет применён при следующем запуске {HfSunSdr.Brand.Name}", $"Die neue Sprache gilt ab dem nächsten Start von {HfSunSdr.Brand.Name}"));

            Tab("radio");
            Head(Lang.T("Radio", "Radio", "Radio", "Radio", "Трансивер", "Funkgerät"));
            var radio = Add(Lang.T("Tipo di radio", "Radio type", "Tipo de radio", "Type de radio", "Тип трансивера", "Funkgerätetyp"), new ComboBox { ItemsSource = AppSettings.RadioNames, SelectedIndex = s.RadioIndex });
            ToolTip.SetTip(radio, HfSunSdr.Brand.OnlyExpertSdr ? Lang.T("SunSDR2 DX/PRO/QRP con ExpertSDR3 (collegamento TCI); MB1: come la SunSDR più la porta CAT Kenwood per l'amplificatore", "SunSDR2 DX/PRO/QRP with ExpertSDR3 (TCI link); MB1: like the SunSDR plus the Kenwood CAT port for the amplifier", "SunSDR2 DX/PRO/QRP con ExpertSDR3 (enlace TCI); MB1: como la SunSDR más el puerto CAT Kenwood para el amplificador", "SunSDR2 DX/PRO/QRP avec ExpertSDR3 (liaison TCI) ; MB1 : comme la SunSDR plus le port CAT Kenwood pour l'amplificateur", "SunSDR2 DX/PRO/QRP с ExpertSDR3 (связь TCI); MB1: как SunSDR плюс порт CAT Kenwood для усилителя", "SunSDR2 DX/PRO/QRP mit ExpertSDR3 (TCI-Verbindung); MB1: wie die SunSDR plus der Kenwood-CAT-Port für die Endstufe") : HfSunSdr.Brand.OnlyFlex ? Lang.T("FLEX-6400/6500/6600/6700, FLEX-8400/8600 e Aurora con SmartSDR v3 o v4 (API in rete)", "FLEX-6400/6500/6600/6700, FLEX-8400/8600 and Aurora with SmartSDR v3 or v4 (network API)", "FLEX-6400/6500/6600/6700, FLEX-8400/8600 y Aurora con SmartSDR v3 o v4 (API de red)", "FLEX-6400/6500/6600/6700, FLEX-8400/8600 et Aurora avec SmartSDR v3 ou v4 (API réseau)", "FLEX-6400/6500/6600/6700, FLEX-8400/8600 и Aurora со SmartSDR v3 или v4 (сетевой API)", "FLEX-6400/6500/6600/6700, FLEX-8400/8600 und Aurora mit SmartSDR v3 oder v4 (Netzwerk-API)") : Lang.T("SunSDR2 DX/PRO/QRP con ExpertSDR3 (collegamento TCI); MB1: come la SunSDR più la porta CAT Kenwood per l'amplificatore; oppure FLEX-6400/6500/6600/6700, FLEX-8400/8600 e Aurora con SmartSDR v3 o v4 (API in rete); Hermes Lite 2, ANAN o Red Pitaya con Thetis 2.10.3.13 o più recente (TCI)", "SunSDR2 DX/PRO/QRP with ExpertSDR3 (TCI link); MB1: like the SunSDR plus the Kenwood CAT port for the amplifier; or FLEX-6400/6500/6600/6700, FLEX-8400/8600 and Aurora with SmartSDR v3 or v4 (network API); Hermes Lite 2, ANAN or Red Pitaya with Thetis 2.10.3.13 or newer (TCI)", "SunSDR2 DX/PRO/QRP con ExpertSDR3 (enlace TCI); MB1: como la SunSDR más el puerto CAT Kenwood para el amplificador; o FLEX-6400/6500/6600/6700, FLEX-8400/8600 y Aurora con SmartSDR v3 o v4 (API de red); Hermes Lite 2, ANAN o Red Pitaya con Thetis 2.10.3.13 o más reciente (TCI)", "SunSDR2 DX/PRO/QRP avec ExpertSDR3 (liaison TCI) ; MB1 : comme la SunSDR plus le port CAT Kenwood pour l'amplificateur ; ou FLEX-6400/6500/6600/6700, FLEX-8400/8600 et Aurora avec SmartSDR v3 ou v4 (API réseau); Hermes Lite 2, ANAN ou Red Pitaya avec Thetis 2.10.3.13 ou plus récent (TCI)", "SunSDR2 DX/PRO/QRP с ExpertSDR3 (связь TCI); MB1: как SunSDR плюс CAT-порт Kenwood для усилителя; или FLEX-6400/6500/6600/6700, FLEX-8400/8600 и Aurora со SmartSDR v3 или v4 (сетевой API); Hermes Lite 2, ANAN или Red Pitaya с Thetis 2.10.3.13 или новее (TCI)", "SunSDR2 DX/PRO/QRP mit ExpertSDR3 (TCI-Verbindung); MB1: wie die SunSDR plus Kenwood-CAT-Port für die Endstufe; oder FLEX-6400/6500/6600/6700, FLEX-8400/8600 und Aurora mit SmartSDR v3 oder v4 (Netzwerk-API); Hermes Lite 2, ANAN oder Red Pitaya mit Thetis 2.10.3.13 oder neuer (TCI)"));

            var tciHead = Head(Lang.T("Collegamento TCI (ExpertSDR3 › Opzioni › TCI)", "TCI connection (ExpertSDR3 › Options › TCI)", "Conexión TCI (ExpertSDR3 › Opciones › TCI)", "Connexion TCI (ExpertSDR3 › Options › TCI)", "Подключение TCI (ExpertSDR3 › Options › TCI)", "TCI-Verbindung (ExpertSDR3 › Options › TCI)"));
            var host = Add(Lang.T("Indirizzo", "Address", "Dirección", "Adresse", "Адрес", "Adresse"), new TextBox { Text = s.TciHost });
            var port = Add(Lang.T("Porta", "Port", "Puerto", "Port", "Порт", "Port"), Num(s.TciPort, 1, 65535, 1));
            var rx = Add(Lang.T("Ricevitore (TRX)", "Receiver (TRX)", "Receptor (TRX)", "Récepteur (TRX)", "Приёмник (TRX)", "Empfänger (TRX)"), Num(s.Receiver + 1, 1, 4, 1));   // come ExpertSDR: TRX 1 e 2 (in TCI sono 0 e 1)

            var flexHead = Head(Lang.T("Collegamento SmartSDR (FlexRadio)", "SmartSDR connection (FlexRadio)", "Conexión SmartSDR (FlexRadio)", "Connexion SmartSDR (FlexRadio)", "Подключение SmartSDR (FlexRadio)", "SmartSDR-Verbindung (FlexRadio)"));
            var flexHost = Add(Lang.T("Indirizzo della radio", "Radio address", "Dirección de la radio", "Adresse de la radio", "Адрес трансивера", "Adresse des Funkgeräts"), new TextBox { Text = s.FlexHost, Watermark = Lang.T("vuoto = la trovo in rete", "empty = find it on the network", "vacío = buscarla en la red", "vide = la chercher sur le réseau", "пусто = найти в сети", "leer = im Netzwerk suchen") });
            ToolTip.SetTip(flexHost, Lang.T($"Indirizzo IP del FlexRadio (lo vedi in SmartSDR nella finestra di scelta della radio). Vuoto: {HfSunSdr.Brand.Name} cerca la radio sulla rete locale", $"IP address of the FlexRadio (shown in SmartSDR's radio chooser). Empty: {HfSunSdr.Brand.Name} looks for the radio on the local network", $"Dirección IP de la FlexRadio (se ve en el selector de radio de SmartSDR). Vacío: {HfSunSdr.Brand.Name} busca la radio en la red local", $"Adresse IP de la FlexRadio (visible dans le sélecteur de radio de SmartSDR). Vide : {HfSunSdr.Brand.Name} cherche la radio sur le réseau local", $"IP-адрес FlexRadio (виден в окне выбора радио SmartSDR). Пусто: {HfSunSdr.Brand.Name} ищет трансивер в локальной сети", $"IP-Adresse des FlexRadio (in der Funkgeräteauswahl von SmartSDR zu sehen). Leer: {HfSunSdr.Brand.Name} sucht das Funkgerät im lokalen Netzwerk"));
            var flexPort = Add(Lang.T("Porta", "Port", "Puerto", "Port", "Порт", "Port"), Num(s.FlexPort, 1, 65535, 1));
            var sliceNames = new[] { Lang.T("Automatica (slice TX)", "Automatic (TX slice)", "Automática (slice TX)", "Automatique (slice TX)", "Автоматически (slice TX)", "Automatisch (TX-Slice)"), "A", "B", "C", "D", "E", "F", "G", "H" };
            var slice = Add("Slice", new ComboBox { ItemsSource = sliceNames, SelectedIndex = Math.Clamp(s.FlexSlice, 0, 8) });
            ToolTip.SetTip(slice, Lang.T($"La slice che {HfSunSdr.Brand.Name} ascolta e accorda. Automatica: quella con la trasmissione (TX) in SmartSDR", $"The slice {HfSunSdr.Brand.Name} listens to and tunes. Automatic: the one with transmit (TX) in SmartSDR", $"La slice que {HfSunSdr.Brand.Name} escucha y sintoniza. Automática: la que tiene la transmisión (TX) en SmartSDR", $"La slice que {HfSunSdr.Brand.Name} écoute et accorde. Automatique : celle qui a l'émission (TX) dans SmartSDR", $"Slice, который {HfSunSdr.Brand.Name} слушает и перестраивает. Автоматически: тот, что с передачей (TX) в SmartSDR", $"Der Slice, den {HfSunSdr.Brand.Name} hört und abstimmt. Automatisch: der mit Senden (TX) in SmartSDR"));
            var dax = Add(Lang.T("Canale DAX", "DAX channel", "Canal DAX", "Canal DAX", "Канал DAX", "DAX-Kanal"), Num(Math.Clamp(s.DaxChannel, 1, 8), 1, 8, 1));
            ToolTip.SetTip(dax, Lang.T("Canale DAX per l'audio del decodificatore, se la slice non ne ha già uno (l'audio arriva in rete, non serve il programma DAX). Lo skimmer usa il DAX IQ con lo stesso numero (1–4)", "DAX channel for the decoder audio, if the slice has none yet (the audio comes over the network, the DAX program is not needed). The skimmer uses DAX IQ with the same number (1–4)", "Canal DAX para el audio del decodificador, si la slice aún no tiene uno (el audio llega por la red, no hace falta el programa DAX). El skimmer usa DAX IQ con el mismo número (1–4)", "Canal DAX pour l'audio du décodeur, si la slice n'en a pas encore (l'audio arrive par le réseau, le programme DAX n'est pas nécessaire). Le skimmer utilise DAX IQ avec le même numéro (1–4)", "Канал DAX для звука декодера, если у slice его ещё нет (звук идёт по сети, программа DAX не нужна). Скиммер использует DAX IQ с тем же номером (1–4)", "DAX-Kanal für das Decoder-Audio, falls der Slice noch keinen hat (das Audio kommt übers Netzwerk, das DAX-Programm ist nicht nötig). Der Skimmer nutzt DAX IQ mit derselben Nummer (1–4)"));

            // Icom IC-7610: tutto dalla radio, si sceglie solo la porta USB (Automatica = la trova da sola)
            var icomHead = Head(Lang.T("Collegamento Icom IC-7610 / IC-7760 (USB)", "Icom IC-7610 / IC-7760 connection (USB)", "Conexión Icom IC-7610 / IC-7760 (USB)", "Connexion Icom IC-7610 / IC-7760 (USB)", "Подключение Icom IC-7610 / IC-7760 (USB)", "Icom IC-7610 / IC-7760 Verbindung (USB)"));
            var icomPorts = new System.Collections.Generic.List<string> { Lang.T("Automatica (la trovo io)", "Automatic (I find it)", "Automático (lo busco yo)", "Automatique (je le trouve)", "Автоматически (найду сам)", "Automatisch (ich suche ihn)") };
            foreach (var pn in CatSerial.Ports()) if (!System.Linq.Enumerable.Contains(icomPorts, pn, StringComparer.OrdinalIgnoreCase)) icomPorts.Add(pn);
            if (!string.IsNullOrWhiteSpace(s.IcomPort) && !System.Linq.Enumerable.Contains(icomPorts, s.IcomPort, StringComparer.OrdinalIgnoreCase)) icomPorts.Add(s.IcomPort);
            var icomPort = Add(Lang.T("Porta USB", "USB port", "Puerto USB", "Port USB", "USB-порт", "USB-Port"), new ComboBox { ItemsSource = icomPorts, SelectedIndex = string.IsNullOrWhiteSpace(s.IcomPort) ? 0 : Math.Max(0, icomPorts.FindIndex(x => string.Equals(x, s.IcomPort, StringComparison.OrdinalIgnoreCase))) });
            ToolTip.SetTip(icomPort, Lang.T("La porta COM del cavo USB della radio. Automatica: CWKey prova le porte e usa quella dove risponde la radio (indirizzo e velocità li prende dalla radio)", "The COM port of the radio's USB cable. Automatic: CWKey tries the ports and uses the one where the radio answers (address and speed are taken from the radio)", "El puerto COM del cable USB de la radio. Automático: CWKey prueba los puertos y usa aquel en el que responde la radio (dirección y velocidad se toman de la radio)", "Le port COM du câble USB de la radio. Automatique : CWKey essaie les ports et utilise celui où la radio répond (adresse et vitesse sont prises de la radio)", "COM-порт USB-кабеля трансивера. Автоматически: CWKey перебирает порты и использует тот, где отвечает трансивер (адрес и скорость берутся у трансивера)", "Der COM-Port des USB-Kabels des Funkgeräts. Automatisch: CWKey probiert die Ports und nimmt den, an dem das Funkgerät antwortet (Adresse und Geschwindigkeit kommen vom Funkgerät)"));
            string icom7610Note = Lang.T("Cavo USB normale sulla presa [USB 1] (IC-7760: [USB B] del controller): frequenza, modo e macro CW.\nPer lo skimmer: cavo USB 3.0 sulla presa [USB 2] (IC-7760: [USB] del deck RF) e driver Icom «USB I/Q Package».",
                              "Normal USB cable on the [USB 1] socket (IC-7760: controller [USB B]): frequency, mode and CW macros.\nFor the skimmer: USB 3.0 cable on the [USB 2] socket (IC-7760: RF deck [USB]) and the Icom \"USB I/Q Package\" driver.", "Cable USB normal en la toma [USB 1] (IC-7760: [USB B] del controlador): frecuencia, modo y macros CW.\nPara el skimmer: cable USB 3.0 en la toma [USB 2] (IC-7760: [USB] del módulo RF) y controlador Icom «USB I/Q Package».", "Câble USB normal sur la prise [USB 1] (IC-7760 : [USB B] du contrôleur) : fréquence, mode et macros CW.\nPour le skimmer : câble USB 3.0 sur la prise [USB 2] (IC-7760 : [USB] du module RF) et pilote Icom «USB I/Q Package».", "Обычный USB-кабель в разъём [USB 1] (IC-7760: [USB B] контроллера): частота, вид излучения и CW-макросы.\nДля скиммера: кабель USB 3.0 в разъём [USB 2] (IC-7760: [USB] RF-блока) и драйвер Icom «USB I/Q Package».", "Normales USB-Kabel an Buchse [USB 1] (IC-7760: [USB B] des Controllers): Frequenz, Betriebsart und CW-Makros.\nFür den Skimmer: USB-3.0-Kabel an Buchse [USB 2] (IC-7760: [USB] des HF-Teils) und Icom-Treiber «USB I/Q Package».");
            var icomNote = new TextBlock { Text = icom7610Note, Foreground = Brushes.Gray, FontSize = 12, TextWrapping = TextWrapping.Wrap };
            Add("", icomNote);
            var icomLimit = new TextBlock { Text = Ic7300Text.Limit, Foreground = Brushes.Orange, FontSize = 12, TextWrapping = TextWrapping.Wrap };
            Add("", icomLimit);
            string icom7610Head = (string)(icomHead.Text ?? "");

            // CWK for RSP1A: guadagno e taratura del ricevitore
            var rspHead = Head(RspText.Head);
            var rspLna = Add(Lang.T("LNA (0 = guadagno massimo)", "LNA (0 = maximum gain)", "LNA (0 = ganancia máxima)", "LNA (0 = gain maximal)", "LNA (0 = макс. усиление)", "LNA (0 = max. Verstärkung)"), Num(Math.Clamp(s.RspLna, 0, 6), 0, 6, 1));
            var rspGr = Add(Lang.T("Riduzione guadagno (dB)", "Gain reduction (dB)", "Reducción de ganancia (dB)", "Réduction de gain (dB)", "Снижение усиления (дБ)", "Verstärkung senken (dB)"), Num(Math.Clamp(s.RspGainReduction, 20, 59), 20, 59, 1));
            ToolTip.SetTip(rspGr, Lang.T("Aumentala se il registro dice che il segnale è troppo forte", "Increase it if the log says the signal is too strong", "Auméntala si el registro dice que la señal es demasiado fuerte", "Augmentez-la si le journal indique un signal trop fort", "Увеличьте, если журнал сообщает о слишком сильном сигнале", "Erhöhen, wenn das Protokoll ein zu starkes Signal meldet"));
            var rspPpm = Add(Lang.T("Correzione frequenza (ppm)", "Frequency correction (ppm)", "Corrección de frecuencia (ppm)", "Correction de fréquence (ppm)", "Коррекция частоты (ppm)", "Frequenzkorrektur (ppm)"), Num(s.RspPpm, -100, 100, 0.1, "0.0"));
            var rspNotch = Add(Lang.T("Filtri broadcast", "Broadcast filters", "Filtros de broadcast", "Filtres radiodiffusion", "Фильтры вещания", "Rundfunkfilter"), new CheckBox { IsChecked = s.RspNotch, Content = Lang.T("attenua le stazioni AM, FM e DAB", "attenuate AM, FM and DAB stations", "atenúa las emisoras AM, FM y DAB", "atténue les stations AM, FM et DAB", "ослабляет станции AM, FM и DAB", "dämpft AM-, FM- und DAB-Sender") });
            var rspNote = new TextBlock { Text = RspText.Help, Foreground = Brushes.Gray, FontSize = 12, TextWrapping = TextWrapping.Wrap };
            Add("", rspNote);
            var rspRows = new Control[] { rspHead, rspLna, rspGr, rspPpm, rspNotch, rspNote };

            // Yaesu FTDX10: porta CAT (Automatica = la trova da sola), CAT RATE e come trasmettere il CW
            var yHead = Head(Ftdx10Text.Head);
            var yPortList = HfSunSdr.Yaesu.ComPorts.List();
            var yPorts = new System.Collections.Generic.List<string> { Lang.T("Automatica (la trovo io)", "Automatic (I find it)", "Automático (lo busco yo)", "Automatique (je le trouve)", "Автоматически (найду сам)", "Automatisch (ich suche ihn)") };
            var yPortKeys = new System.Collections.Generic.List<string> { "" };
            foreach (var pi in yPortList) { yPorts.Add(pi.Label); yPortKeys.Add(pi.Port); }
            if (!string.IsNullOrWhiteSpace(s.YaesuCatPort) && !yPortKeys.Contains(s.YaesuCatPort)) { yPorts.Add(s.YaesuCatPort); yPortKeys.Add(s.YaesuCatPort); }
            var yCat = Add(Lang.T("Porta CAT", "CAT port", "Puerto CAT", "Port CAT", "CAT-порт", "CAT-Port"), new ComboBox { ItemsSource = yPorts, SelectedIndex = Math.Max(0, yPortKeys.IndexOf(s.YaesuCatPort ?? "")) });
            // porta trovata da sola e salvata (Yaesu edition): lo si dice sotto la casella
            if (HfSunSdr.Brand.OnlyYaesu && !string.IsNullOrWhiteSpace(s.YaesuCatPort))
                Add("", new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 11, Foreground = new SolidColorBrush(Color.FromRgb(0x3F, 0xB9, 0x50)),
                    Text = Lang.T("Trovata da sola e salvata. «Automatica» per cercarla di nuovo (per esempio con un'altra radio).", "Found automatically and saved. Choose \"Automatic\" to search again (for example with another radio).", "Encontrado automáticamente y guardado. «Automático» para buscarlo de nuevo (por ejemplo con otra radio).", "Trouvé automatiquement et enregistré. «Automatique» pour le chercher à nouveau (par exemple avec une autre radio).", "Найден автоматически и сохранён. «Автоматически» — искать снова (например, с другим трансивером).", "Automatisch gefunden und gespeichert. «Automatisch» wählen, um neu zu suchen (z. B. mit einem anderen Funkgerät).") });
            ToolTip.SetTip(yCat, Lang.T("La «Enhanced COM Port» del cavo USB della radio. Automatica: CWKey prova le porte e usa quella dove risponde la radio Yaesu", "The \"Enhanced COM Port\" of the radio USB cable. Automatic: CWKey tries the ports and uses the one where the Yaesu radio answers", "El «Enhanced COM Port» del cable USB de la radio. Automático: CWKey prueba los puertos y usa aquel en el que responde la radio Yaesu", "Le «Enhanced COM Port» du câble USB de la radio. Automatique : CWKey essaie les ports et utilise celui où le FTDX10 répond", "«Enhanced COM Port» USB-кабеля трансивера. Автоматически: CWKey перебирает порты и использует тот, где отвечает FTDX10", "Der «Enhanced COM Port» des USB-Kabels des Funkgeräts. Automatisch: CWKey probiert die Ports und nimmt den, an dem das Yaesu-Funkgerät antwortet"));
            int[] yBauds = { 4800, 9600, 19200, 38400 };
            var yBaud = Add(Lang.T("Velocità (CAT RATE)", "Speed (CAT RATE)", "Velocidad (CAT RATE)", "Vitesse (CAT RATE)", "Скорость (CAT RATE)", "Geschwindigkeit (CAT RATE)"), new ComboBox { ItemsSource = yBauds, SelectedIndex = Array.IndexOf(yBauds, s.YaesuBaud) is int bi && bi >= 0 ? bi : 3 });
            ToolTip.SetTip(yBaud, Lang.T("La stessa del menu della radio «CAT RATE»", "The same as the radio menu \"CAT RATE\"", "La misma que el menú de la radio «CAT RATE»", "La même que le menu de la radio «CAT RATE»", "Та же, что в меню трансивера «CAT RATE»", "Dieselbe wie im Menü des Funkgeräts «CAT RATE»"));
            var yTx = Add(Lang.T("Trasmissione CW", "CW transmission", "Transmisión CW", "Émission CW", "Передача CW", "CW-Senden"), new ComboBox
            {
                ItemsSource = new[] { Lang.T("Keyer della radio (via CAT)", "Radio keyer (via CAT)", "Keyer de la radio (vía CAT)", "Keyer de la radio (via CAT)", "Ключ трансивера (через CAT)", "Keyer des Funkgeräts (über CAT)"), Lang.T("DTR/RTS di una porta COM", "DTR/RTS of a COM port", "DTR/RTS de un puerto COM", "DTR/RTS d'un port COM", "DTR/RTS COM-порта", "DTR/RTS eines COM-Ports") },
                SelectedIndex = string.IsNullOrWhiteSpace(s.YaesuKeyPort) ? 0 : 1,
            });
            var yMem = Add(Lang.T("Memoria del keyer", "Keyer memory", "Memoria del keyer", "Mémoire du keyer", "Память ключа", "Keyer-Speicher"), new ComboBox { ItemsSource = new[] { "1", "2", "3", "4", "5" }, SelectedIndex = Math.Clamp(s.YaesuKeyerMemory, 1, 5) - 1 });
            ToolTip.SetTip(yMem, Lang.T($"La memoria di testo della radio (1–5) dove {HfSunSdr.Brand.Name} scrive le macro. Il messaggio che c'era viene letto prima e rimesso uguale dopo la trasmissione", $"The radio text memory (1–5) where {HfSunSdr.Brand.Name} writes the macros. The message that was there is read first and put back unchanged after transmitting", $"La memoria de texto de la radio (1–5) donde {HfSunSdr.Brand.Name} escribe las macros. El mensaje que había se lee antes y se repone igual tras transmitir", $"La mémoire de texte de la radio (1–5) où {HfSunSdr.Brand.Name} écrit les macros. Le message présent est lu avant et remis à l'identique après l'émission", $"Текстовая память трансивера (1–5), куда {HfSunSdr.Brand.Name} пишет макросы. Прежнее сообщение читается заранее и восстанавливается после передачи", $"Der Textspeicher des Funkgeräts (1–5), in den {HfSunSdr.Brand.Name} die Makros schreibt. Die vorhandene Nachricht wird vorher gelesen und nach dem Senden unverändert zurückgeschrieben"));
            var yKeyPorts = new System.Collections.Generic.List<string>();
            var yKeyKeys = new System.Collections.Generic.List<string>();
            foreach (var pi in yPortList) { yKeyPorts.Add(pi.Label); yKeyKeys.Add(pi.Port); }
            if (!string.IsNullOrWhiteSpace(s.YaesuKeyPort) && !yKeyKeys.Contains(s.YaesuKeyPort)) { yKeyPorts.Add(s.YaesuKeyPort); yKeyKeys.Add(s.YaesuKeyPort); }
            int yKeyDefault = Math.Max(0, yPortList.FindIndex(pi => pi.IsStandard));
            var yKey = Add(Lang.T("Porta KEY", "KEY port", "Puerto KEY", "Port KEY", "Порт KEY", "KEY-Port"), new ComboBox { ItemsSource = yKeyPorts, SelectedIndex = yKeyKeys.Count == 0 ? -1 : string.IsNullOrWhiteSpace(s.YaesuKeyPort) ? yKeyDefault : Math.Max(0, yKeyKeys.IndexOf(s.YaesuKeyPort)) });
            ToolTip.SetTip(yKey, Lang.T("Di solito la «Standard COM Port» del cavo USB. Nella radio imposta le stesse linee nei menu della porta USB (PC KEYING)", "Usually the \"Standard COM Port\" of the USB cable. On the radio set the same lines in the USB port menus (PC KEYING)", "Normalmente el «Standard COM Port» del cable USB. En la radio pon las mismas líneas en los menús del puerto USB (PC KEYING)", "En général le «Standard COM Port» du câble USB. Dans la radio réglez les mêmes lignes dans les menus du port USB (PC KEYING)", "Обычно «Standard COM Port» USB-кабеля. В трансивере задайте те же линии в меню USB-порта (PC KEYING)", "Meist der «Standard COM Port» des USB-Kabels. Im Funkgerät dieselben Leitungen in den Menüs des USB-Ports einstellen (PC KEYING)"));
            var yLine = Add(Lang.T("Linea KEY", "KEY line", "Línea KEY", "Ligne KEY", "Линия KEY", "KEY-Leitung"), new ComboBox { ItemsSource = new[] { "DTR", "RTS" }, SelectedIndex = s.YaesuKeyRts ? 1 : 0 });
            var yPtt = Add("PTT", new ComboBox { ItemsSource = new[] { "CAT (TX1)", "DTR", "RTS", Lang.T("Nessuno (break-in della radio)", "None (radio break-in)", "Ninguno (break-in de la radio)", "Aucun (break-in de la radio)", "Нет (break-in трансивера)", "Keiner (Break-in des Funkgeräts)") }, SelectedIndex = Math.Clamp(s.YaesuPtt, 0, 3) });
            // FTDX10 / IC-7300: scheda audio della radio (Automatica = «USB Audio CODEC»)
            var audioNames = new System.Collections.Generic.List<string> { Lang.T("Automatica (USB Audio CODEC della radio)", "Automatic (radio USB Audio CODEC)", "Automática (USB Audio CODEC de la radio)", "Automatique (USB Audio CODEC de la radio)", "Автоматически (USB Audio CODEC трансивера)", "Automatisch (USB Audio CODEC des Funkgeräts)") };
            var audioKeys = new System.Collections.Generic.List<string> { "" };
            foreach (var (_, an) in SoundIn.WindowsDevices()) if (!audioKeys.Contains(an)) { audioNames.Add(an); audioKeys.Add(an); }
            if (!string.IsNullOrWhiteSpace(s.AudioDevice) && !audioKeys.Contains(s.AudioDevice)) { audioNames.Add(s.AudioDevice); audioKeys.Add(s.AudioDevice); }
            var audioDev = Add(Lang.T("Scheda audio", "Sound card", "Tarjeta de sonido", "Carte son", "Звуковая карта", "Soundkarte"), new ComboBox { ItemsSource = audioNames, SelectedIndex = Math.Max(0, audioKeys.IndexOf(s.AudioDevice ?? "")) });
            ToolTip.SetTip(audioDev, Lang.T("Da dove arriva l'audio della radio per il decodificatore e lo skimmer. Automatica: la scheda «USB Audio CODEC» della radio, anche se nel PC ci sono altre schede «CODEC» (per esempio microHAM). Scegline una solo se l'automatica sbaglia", "Where the radio audio for the decoder and the skimmer comes from. Automatic: the radio \"USB Audio CODEC\" card, even if the PC has other \"CODEC\" cards (for example microHAM). Pick one only if automatic gets it wrong", "De dónde llega el audio de la radio para el decodificador y el skimmer. Automática: la tarjeta «USB Audio CODEC» de la radio, aunque el PC tenga otras tarjetas «CODEC» (por ejemplo microHAM). Elige una solo si la automática se equivoca", "D'où vient l'audio de la radio pour le décodeur et le skimmer. Automatique : la carte «USB Audio CODEC» de la radio, même si le PC a d'autres cartes «CODEC» (par exemple microHAM). N'en choisissez une que si l'automatique se trompe", "Откуда берётся звук трансивера для декодера и скиммера. Автоматически: карта «USB Audio CODEC» трансивера, даже если в ПК есть другие карты «CODEC» (например microHAM). Выбирайте вручную, только если автоматика ошибается", "Woher das Audio des Funkgeräts für Decoder und Skimmer kommt. Automatisch: die Karte «USB Audio CODEC» des Funkgeräts, auch wenn der PC andere «CODEC»-Karten hat (zum Beispiel microHAM). Nur wählen, wenn die Automatik falsch liegt"));
            var yNote = new TextBlock { Text = HfSunSdr.Brand.OnlyRsp ? RspText.Antenna : Ftdx10Text.Limit, Foreground = Brushes.Orange, FontSize = 12, TextWrapping = TextWrapping.Wrap };
            Add("", yNote);

            // Yaesu FT-991A (dalla FT-991A Edition di DA6NEL): CAT diretto o Hamlib rigctld, audio PortAudio, CW in quattro modi
            var fHead = Head(Ft991Text.Head);
            var fLink = Add(Lang.T("Collegamento", "Connection", "Conexión", "Connexion", "Подключение", "Verbindung"), new ComboBox { ItemsSource = new[] { Lang.T("CAT diretto (porta COM)", "Direct CAT (COM port)", "CAT directo (puerto COM)", "CAT direct (port COM)", "Прямой CAT (COM-порт)", "CAT direkt (COM-Schnittstelle)"), "Hamlib rigctld (TCP)" }, SelectedIndex = Math.Clamp(s.Ft991Link, 0, 1) });
            ToolTip.SetTip(fLink, Lang.T("Diretto: la porta COM è solo di questo programma. rigctld: la radio si condivide con WSJT-X, Log4OM ecc. (rigctld -m 1035 -r COM5 -s 38400)", "Direct: the COM port belongs to this program alone. rigctld: the radio is shared with WSJT-X, Log4OM etc. (rigctld -m 1035 -r COM5 -s 38400)", "Directo: el puerto COM es solo de este programa. rigctld: la radio se comparte con WSJT-X, Log4OM, etc. (rigctld -m 1035 -r COM5 -s 38400)", "Direct : le port COM appartient à ce programme seul. rigctld : la radio est partagée avec WSJT-X, Log4OM, etc. (rigctld -m 1035 -r COM5 -s 38400)", "Напрямую: COM-порт занимает только эта программа. rigctld: трансивер делится с WSJT-X, Log4OM и т. д. (rigctld -m 1035 -r COM5 -s 38400)", "Direkt: die COM-Schnittstelle gehört nur diesem Programm. rigctld: das Gerät wird mit WSJT-X, Log4OM usw. geteilt (rigctld -m 1035 -r COM5 -s 38400)"));
            var fPorts = new System.Collections.Generic.List<string> { Lang.T("Automatica («Enhanced COM Port»)", "Automatic (\"Enhanced COM Port\")", "Automático («Enhanced COM Port»)", "Automatique («Enhanced COM Port»)", "Автоматически («Enhanced COM Port»)", "Automatisch («Enhanced COM Port»)") };
            var fPortKeys = new System.Collections.Generic.List<string> { "" };
            foreach (var pi in yPortList) { fPorts.Add(pi.Label); fPortKeys.Add(pi.Port); }
            if (!string.IsNullOrWhiteSpace(s.Ft991CatPort) && !fPortKeys.Contains(s.Ft991CatPort)) { fPorts.Add(s.Ft991CatPort); fPortKeys.Add(s.Ft991CatPort); }
            var fCat = Add(Lang.T("Porta CAT", "CAT port", "Puerto CAT", "Port CAT", "CAT-порт", "CAT-Port"), new ComboBox { ItemsSource = fPorts, SelectedIndex = Math.Max(0, fPortKeys.IndexOf(s.Ft991CatPort ?? "")) });
            ToolTip.SetTip(fCat, Lang.T("La «Enhanced COM Port» del driver Silicon Labs CP210x (Gestione dispositivi)", "The \"Enhanced COM Port\" of the Silicon Labs CP210x driver (Device Manager)", "El «Enhanced COM Port» del controlador Silicon Labs CP210x (Administrador de dispositivos)", "Le «Enhanced COM Port» du pilote Silicon Labs CP210x (Gestionnaire de périphériques)", "«Enhanced COM Port» драйвера Silicon Labs CP210x (Диспетчер устройств)", "Der «Enhanced COM Port» des Silicon-Labs-CP210x-Treibers (Geräte-Manager)"));
            int[] fBauds = { 4800, 9600, 19200, 38400 };
            var fBaud = Add(Lang.T("Velocità (menu 031 CAT RATE)", "Speed (menu 031 CAT RATE)", "Velocidad (menú 031 CAT RATE)", "Vitesse (menu 031 CAT RATE)", "Скорость (меню 031 CAT RATE)", "Geschwindigkeit (Menü 031 CAT RATE)"), new ComboBox { ItemsSource = fBauds, SelectedIndex = Array.IndexOf(fBauds, s.Ft991Baud) is int fbi && fbi >= 0 ? fbi : 3 });
            var rigHost = Add(Lang.T("Indirizzo rigctld", "rigctld address", "Dirección rigctld", "Adresse rigctld", "Адрес rigctld", "rigctld-Adresse"), new TextBox { Text = s.RigctldHost });
            var rigPort = Add(Lang.T("Porta rigctld", "rigctld port", "Puerto rigctld", "Port rigctld", "Порт rigctld", "rigctld-Port"), Num(s.RigctldPort, 1, 65535, 1));
            ToolTip.SetTip(rigPort, Lang.T("Di solito 4532", "Usually 4532", "Normalmente 4532", "En général 4532", "Обычно 4532", "Meist 4532"));
            var fInNames = new System.Collections.Generic.List<string>();
            try { fInNames.AddRange(HfSunSdr.Audio.AudioInput.InputDevices()); } catch { }
            if (!string.IsNullOrWhiteSpace(s.Ft991Audio) && !fInNames.Exists(a => a.Contains(s.Ft991Audio, StringComparison.OrdinalIgnoreCase))) fInNames.Insert(0, s.Ft991Audio);
            var fAudio = Add(Lang.T("Ingresso audio", "Audio input", "Entrada de audio", "Entrée audio", "Аудиовход", "Audio-Eingang"), new ComboBox { ItemsSource = fInNames.ToArray(), SelectedItem = fInNames.Find(a => a.Contains(s.Ft991Audio ?? "", StringComparison.OrdinalIgnoreCase)) ?? (fInNames.Count > 0 ? fInNames[0] : null) });
            ToolTip.SetTip(fAudio, Lang.T("L'audio di ricezione della radio per decodificatore, cascata e skimmer: «USB Audio CODEC»", "The radio's receive audio for decoder, waterfall and skimmer: \"USB Audio CODEC\"", "El audio de recepción de la radio para decodificador, cascada y skimmer: «USB Audio CODEC»", "L'audio de réception de la radio pour le décodeur, la cascade et le skimmer : «USB Audio CODEC»", "Звук приёма трансивера для декодера, водопада и скиммера: «USB Audio CODEC»", "Das Empfangsaudio des Geräts für Decoder, Wasserfall und Skimmer: «USB Audio CODEC»"));
            var fCwHead = Head(Ft991Text.CwHead);
            var fKeying = Add(Lang.T("Trasmissione CW", "CW sending", "Transmisión CW", "Émission CW", "Передача CW", "CW senden"), new ComboBox
            {
                ItemsSource = new[] { Lang.T("Keyer della radio (CAT)", "Radio keyer (CAT)", "Keyer de la radio (CAT)", "Keyer de la radio (CAT)", "Ключ трансивера (CAT)", "Keyer des Geräts (CAT)"), Lang.T("DTR (2ª porta COM)", "DTR (2nd COM port)", "DTR (2.º puerto COM)", "DTR (2e port COM)", "DTR (2-й COM-порт)", "DTR (2. COM)"), Lang.T("RTS (2ª porta COM)", "RTS (2nd COM port)", "RTS (2.º puerto COM)", "RTS (2e port COM)", "RTS (2-й COM-порт)", "RTS (2. COM)"), Lang.T("Tono audio (DATA)", "Audio tone (DATA)", "Tono de audio (DATA)", "Tonalité audio (DATA)", "Звуковой тон (DATA)", "Ton über Soundkarte (DATA)") },
                SelectedIndex = Math.Clamp(s.Ft991Keying, 0, 3),
            });
            ToolTip.SetTip(fKeying, Lang.T("Keyer della radio: il testo va in una memoria TEXT (KM) e parte con KY; con rigctld usa send_morse. DTR/RTS: menu 060 PC KEYING, porta «Standard COM Port». Tono: menu 070 = REAR, 071 = DAKY, 072 = USB",
                "Radio keyer: the text goes into a TEXT memory (KM) and is played with KY; with rigctld it uses send_morse. DTR/RTS: menu 060 PC KEYING, \"Standard COM Port\". Tone: menu 070 = REAR, 071 = DAKY, 072 = USB",
                "Keyer de la radio: el texto va a una memoria TEXT (KM) y se envía con KY; con rigctld usa send_morse. DTR/RTS: menú 060 PC KEYING, «Standard COM Port». Tono: menú 070 = REAR, 071 = DAKY, 072 = USB",
                "Keyer de la radio : le texte va dans une mémoire TEXT (KM) et part avec KY ; avec rigctld, send_morse. DTR/RTS : menu 060 PC KEYING, «Standard COM Port». Tonalité : menu 070 = REAR, 071 = DAKY, 072 = USB",
                "Ключ трансивера: текст пишется в память TEXT (KM) и передаётся командой KY; с rigctld — send_morse. DTR/RTS: меню 060 PC KEYING, «Standard COM Port». Тон: меню 070 = REAR, 071 = DAKY, 072 = USB",
                "Keyer des Geräts: der Text kommt in einen TEXT-Speicher (KM) und wird mit KY gesendet; bei rigctld über send_morse. DTR/RTS: Menü 060 PC KEYING, «Standard COM Port». Ton: Menü 070 = REAR, 071 = DAKY, 072 = USB"));
            var fKeyPorts = new System.Collections.Generic.List<string> { Lang.T("Automatica («Standard COM Port»)", "Automatic (\"Standard COM Port\")", "Automático («Standard COM Port»)", "Automatique («Standard COM Port»)", "Автоматически («Standard COM Port»)", "Automatisch («Standard COM Port»)") };
            var fKeyKeys = new System.Collections.Generic.List<string> { "" };
            foreach (var pi in yPortList) { fKeyPorts.Add(pi.Label); fKeyKeys.Add(pi.Port); }
            if (!string.IsNullOrWhiteSpace(s.Ft991KeyPort) && !fKeyKeys.Contains(s.Ft991KeyPort)) { fKeyPorts.Add(s.Ft991KeyPort); fKeyKeys.Add(s.Ft991KeyPort); }
            var fKey = Add(Lang.T("Porta COM DTR/RTS", "DTR/RTS COM port", "Puerto COM DTR/RTS", "Port COM DTR/RTS", "COM-порт DTR/RTS", "COM-Schnittstelle DTR/RTS"), new ComboBox { ItemsSource = fKeyPorts, SelectedIndex = Math.Max(0, fKeyKeys.IndexOf(s.Ft991KeyPort ?? "")) });
            var fMem = Add(Lang.T("Memoria TEXT usata", "TEXT memory used", "Memoria TEXT usada", "Mémoire TEXT utilisée", "Используемая память TEXT", "Benutzter TEXT-Speicher"), new ComboBox { ItemsSource = new[] { "1", "2", "3", "4", "5" }, SelectedIndex = Math.Clamp(s.Ft991Memory, 1, 5) - 1 });
            ToolTip.SetTip(fMem, Lang.T("Questa memoria (1–5) viene sovrascritta; nel menu 017–021 va impostata su TEXT", "This memory (1–5) gets overwritten; set it to TEXT in menu 017–021", "Esta memoria (1–5) se sobrescribe; en los menús 017–021 debe estar en TEXT", "Cette mémoire (1–5) est écrasée ; réglez-la sur TEXT dans les menus 017–021", "Эта память (1–5) перезаписывается; в меню 017–021 установите её на TEXT", "Dieser Speicher (1–5) wird überschrieben; im Menü 017–021 auf TEXT stellen"));
            var fOutNames = new System.Collections.Generic.List<string>();
            try { fOutNames.AddRange(HfSunSdr.Audio.AudioInput.OutputDevices()); } catch { }
            if (!string.IsNullOrWhiteSpace(s.Ft991AudioOut) && !fOutNames.Exists(a => a.Contains(s.Ft991AudioOut, StringComparison.OrdinalIgnoreCase))) fOutNames.Insert(0, s.Ft991AudioOut);
            var fOut = Add(Lang.T("Uscita audio (tono CW)", "Audio output (CW tone)", "Salida de audio (tono CW)", "Sortie audio (tonalité CW)", "Аудиовыход (тон CW)", "Audio-Ausgang (CW-Ton)"), new ComboBox { ItemsSource = fOutNames.ToArray(), SelectedItem = fOutNames.Find(a => a.Contains(s.Ft991AudioOut ?? "", StringComparison.OrdinalIgnoreCase)) ?? (fOutNames.Count > 0 ? fOutNames[0] : null) });
            var fLevel = Add(Lang.T("Livello del tono (%)", "Tone level (%)", "Nivel del tono (%)", "Niveau de la tonalité (%)", "Уровень тона (%)", "Tonpegel (%)"), Num(Math.Clamp(s.Ft991ToneLevel, 1, 100), 1, 100, 5));
            ToolTip.SetTip(fLevel, Lang.T("Regolalo finché l'ALC della radio quasi non si muove", "Set it so the radio's ALC barely moves", "Ajústalo hasta que el ALC de la radio apenas se mueva", "Réglez-le pour que l'ALC de la radio bouge à peine", "Подберите так, чтобы ALC трансивера почти не двигался", "So einstellen, dass die ALC-Anzeige kaum ausschlägt"));
            var fEdge = Add(Lang.T("Fronti (ms)", "Edges (ms)", "Flancos (ms)", "Fronts (ms)", "Фронты (мс)", "Flanken (ms)"), Num(Math.Clamp(s.Ft991EdgeMs, 1, 20), 1, 20, 1));
            ToolTip.SetTip(fEdge, Lang.T("4–6 ms: morbido e senza click", "4–6 ms: soft and click-free", "4–6 ms: suave y sin clics", "4–6 ms : doux et sans clics", "4–6 мс: мягко и без щелчков", "4–6 ms: weich und ohne Klicks"));
            var fAutoCw = Add(Lang.T("Modo CW automatico", "Automatic CW mode", "Modo CW automático", "Mode CW automatique", "Автоматический режим CW", "Automatisch auf CW"), new ComboBox
            {
                ItemsSource = new[] { Lang.T("no", "no", "no", "non", "нет", "nein"), Lang.T("CW-U (tono: DATA-U)", "CW-U (tone: DATA-U)", "CW-U (tono: DATA-U)", "CW-U (tonalité : DATA-U)", "CW-U (тон: DATA-U)", "CW-U (bei Ton: DATA-U)"), Lang.T("CW-L (tono: DATA-L)", "CW-L (tone: DATA-L)", "CW-L (tono: DATA-L)", "CW-L (tonalité : DATA-L)", "CW-L (тон: DATA-L)", "CW-L (bei Ton: DATA-L)") },
                SelectedIndex = Math.Clamp(s.Ft991AutoCw, 0, 2),
            });
            ToolTip.SetTip(fAutoCw, Lang.T("Alla connessione e prima di trasmettere la radio passa a questo modo", "On connecting and before sending, the radio is switched to this mode", "Al conectar y antes de transmitir, la radio pasa a este modo", "À la connexion et avant d'émettre, la radio passe dans ce mode", "При подключении и перед передачей трансивер переключается в этот режим", "Beim Verbinden und vor dem Senden wird das Funkgerät auf diese Betriebsart gestellt"));
            var fDirect = Add(Lang.T("Menu 059 DIRECT FREQ", "Menu 059 DIRECT FREQ", "Menú 059 DIRECT FREQ", "Menu 059 DIRECT FREQ", "Меню 059 DIRECT FREQ", "Menü 059 DIRECT FREQ"), new CheckBox { IsChecked = s.Ft991CwDirectFreq });
            ToolTip.SetTip(fDirect, Lang.T("Acceso solo se nella radio il menu 059 è su DIRECT FREQ", "On only if menu 059 on the radio is DIRECT FREQ", "Activado solo si en la radio el menú 059 está en DIRECT FREQ", "Activé seulement si le menu 059 de la radio est sur DIRECT FREQ", "Включайте, только если в меню 059 трансивера выбрано DIRECT FREQ", "Nur an, wenn am Gerät Menü 059 auf DIRECT FREQ steht"));
            var fNote = new TextBlock { Text = Ft991Text.Help, Foreground = Brushes.Gray, FontSize = 12, TextWrapping = TextWrapping.Wrap };
            Add("", fNote);

            var tciRows = new Control[] { tciHead, host, port, rx };
            string tciHeadText = tciHead.Text ?? "";
            string shownRadioKey = AppSettings.RadioKeys[Math.Clamp(s.RadioIndex, 0, AppSettings.RadioKeys.Length - 1)];
            var flexRows = new Control[] { flexHead, flexHost, flexPort, slice, dax };
            var icomRows = new Control[] { icomHead, icomPort, icomNote };
            void ShowRadio()
            {
                string radioKey = AppSettings.RadioKeys[Math.Clamp(radio.SelectedIndex, 0, AppSettings.RadioKeys.Length - 1)];
                bool flex = radioKey == "flex", ic7300 = radioKey == "ic7300", icom = radioKey == "icom" || ic7300, ftdx10 = radioKey == "ftdx10", ft991 = radioKey == "ft991";
                foreach (var c in tciRows) SetRowVisible(c, !HfSunSdr.Brand.OnlyRsp && !flex && !icom && !ftdx10 && !ft991);
                foreach (var c in rspRows) SetRowVisible(c, HfSunSdr.Brand.OnlyRsp);
                string key = AppSettings.RadioKeys[Math.Clamp(radio.SelectedIndex, 0, AppSettings.RadioKeys.Length - 1)];
                tciHead.Text = key switch
                {
                    "thetis" => Lang.T("Collegamento TCI (Thetis › Setup › Network › TCI Server)", "TCI connection (Thetis › Setup › Network › TCI Server)", "Conexión TCI (Thetis › Setup › Network › TCI Server)", "Connexion TCI (Thetis › Setup › Network › TCI Server)", "Подключение TCI (Thetis › Setup › Network › TCI Server)", "TCI-Verbindung (Thetis › Setup › Network › TCI Server)"),
                    "tci" => Lang.T("Collegamento TCI (server TCI del programma)", "TCI connection (the program's TCI server)", "Conexión TCI (servidor TCI del programa)", "Connexion TCI (serveur TCI du programme)", "Подключение TCI (сервер TCI программы)", "TCI-Verbindung (TCI-Server des Programms)"),
                    _ => tciHeadText,
                };
                if (key != shownRadioKey && (int)(port.Value ?? 0) == AppSettings.DefaultTciPort(shownRadioKey)) port.Value = AppSettings.DefaultTciPort(key);
                shownRadioKey = key;
                foreach (var c in flexRows) SetRowVisible(c, flex);
                foreach (var c in icomRows) SetRowVisible(c, icom);
                SetRowVisible(icomLimit, ic7300);
                icomHead.Text = ic7300 ? Ic7300Text.Head : icom7610Head;
                icomNote.Text = ic7300 ? Ic7300Text.Help : icom7610Note;
                bool lines = yTx.SelectedIndex == 1;
                foreach (var c in new Control[] { yHead, yCat, yBaud, yTx, yNote }) SetRowVisible(c, ftdx10);
                SetRowVisible(yMem, ftdx10 && !lines);
                foreach (var c in new Control[] { yKey, yLine, yPtt }) SetRowVisible(c, ftdx10 && lines);
                SetRowVisible(audioDev, ftdx10 || ic7300);
                bool rig = fLink.SelectedIndex == 1;
                int fk = fKeying.SelectedIndex;
                foreach (var c in new Control[] { fHead, fLink, fAudio, fCwHead, fKeying, fAutoCw, fDirect, fNote }) SetRowVisible(c, ft991);
                SetRowVisible(fCat, ft991 && !rig);
                SetRowVisible(fBaud, ft991 && !rig);
                SetRowVisible(rigHost, ft991 && rig);
                SetRowVisible(rigPort, ft991 && rig);
                SetRowVisible(fMem, ft991 && !rig && fk == 0);
                SetRowVisible(fKey, ft991 && fk is 1 or 2);
                foreach (var c in new Control[] { fOut, fLevel, fEdge }) SetRowVisible(c, ft991 && fk == 3);
            }
            radio.SelectionChanged += (_, _) => ShowRadio();
            yTx.SelectionChanged += (_, _) => ShowRadio();
            fLink.SelectionChanged += (_, _) => ShowRadio();
            fKeying.SelectionChanged += (_, _) => ShowRadio();
            ShowRadio();

            var catHead = Head(Lang.T("CAT Kenwood su porta COM (amplificatore, solo MB1)", "Kenwood CAT on COM port (amplifier, MB1 only)", "CAT Kenwood en puerto COM (amplificador, solo MB1)", "CAT Kenwood sur port COM (amplificateur, MB1 seulement)", "CAT Kenwood на COM-порту (усилитель, только MB1)", "Kenwood-CAT am COM-Port (Endstufe, nur MB1)"));
            var catOn = Add(Lang.T("Porta CAT", "CAT port", "Puerto CAT", "Port CAT", "CAT-порт", "CAT-Port"), new CheckBox { IsChecked = s.CatEnabled, Content = Lang.T("accesa (emula una radio Kenwood)", "on (emulates a Kenwood radio)", "activado (emula una radio Kenwood)", "activé (émule une radio Kenwood)", "включено (эмулирует трансивер Kenwood)", "an (emuliert ein Kenwood-Funkgerät)") });
            ToolTip.SetTip(catOn, Lang.T("Per amplificatori come SPE Expert 1K / 1.5K: sull'ampli scegli CAT KENWOOD e la stessa velocità. La frequenza arriva da ExpertSDR3 via TCI", "For amplifiers such as SPE Expert 1K / 1.5K: on the amp choose CAT KENWOOD and the same speed. The frequency comes from ExpertSDR3 via TCI", "Para amplificadores como SPE Expert 1K / 1.5K: en el amplificador elige CAT KENWOOD y la misma velocidad. La frecuencia llega de ExpertSDR3 por TCI", "Pour les amplificateurs comme SPE Expert 1K / 1.5K : sur l'ampli choisissez CAT KENWOOD et la même vitesse. La fréquence vient d'ExpertSDR3 par TCI", "Для усилителей типа SPE Expert 1K / 1.5K: на усилителе выберите CAT KENWOOD и ту же скорость. Частота приходит из ExpertSDR3 по TCI", "Für Endstufen wie SPE Expert 1K / 1.5K: an der PA CAT KENWOOD und dieselbe Geschwindigkeit wählen. Die Frequenz kommt über TCI aus ExpertSDR3"));
            var ports = new System.Collections.Generic.List<string> { "COM1", "COM2", "COM3", "COM4" };
            foreach (var pn in CatSerial.Ports()) if (!System.Linq.Enumerable.Contains(ports, pn, StringComparer.OrdinalIgnoreCase)) ports.Add(pn);
            if (!string.IsNullOrWhiteSpace(s.CatPort) && !System.Linq.Enumerable.Contains(ports, s.CatPort, StringComparer.OrdinalIgnoreCase)) ports.Add(s.CatPort);
            var catPort = Add(Lang.T("Porta COM", "COM port", "Puerto COM", "Port COM", "COM-порт", "COM-Port"), new ComboBox { ItemsSource = ports, SelectedIndex = Math.Max(0, ports.FindIndex(x => string.Equals(x, s.CatPort, StringComparison.OrdinalIgnoreCase))) });
            int[] bauds = { 1200, 2400, 4800, 9600, 19200, 38400, 57600, 115200 };
            var catBaud = Add(Lang.T("Velocità (baud)", "Speed (baud)", "Velocidad (baudios)", "Vitesse (bauds)", "Скорость (бод)", "Geschwindigkeit (Baud)"), new ComboBox { ItemsSource = bauds, SelectedIndex = Math.Max(0, Array.IndexOf(bauds, s.CatBaud)) });
            if (catBaud.SelectedIndex == 0 && s.CatBaud != 1200) catBaud.SelectedIndex = 2;
            ToolTip.SetTip(catBaud, Lang.T("8 bit, nessuna parità, 1 bit di stop, senza controllo di flusso", "8 bits, no parity, 1 stop bit, no flow control", "8 bits, sin paridad, 1 bit de parada, sin control de flujo", "8 bits, sans parité, 1 bit d'arrêt, sans contrôle de flux", "8 бит, без чётности, 1 стоп-бит, без управления потоком", "8 Bit, keine Parität, 1 Stoppbit, keine Flusskontrolle"));
            string[] ids = { "TS-2000 (ID019)", "TS-480 (ID020)", "TS-590S (ID021)", "TS-590SG (ID023)" };
            string[] idVals = { "019", "020", "021", "023" };
            var catId = Add(Lang.T("Radio emulata", "Emulated radio", "Radio emulada", "Radio émulée", "Эмулируемый трансивер", "Emuliertes Funkgerät"), new ComboBox { ItemsSource = ids, SelectedIndex = Math.Max(0, Array.IndexOf(idVals, s.CatId)) });
            var catAuto = Add(Lang.T("Invio automatico", "Automatic send", "Envío automático", "Envoi automatique", "Автоматическая передача", "Automatisch senden"), new CheckBox { IsChecked = s.CatAutoSend, Content = Lang.T("manda la frequenza di continuo", "send the frequency continuously", "enviar la frecuencia continuamente", "envoyer la fréquence en continu", "передавать частоту постоянно", "Frequenz ständig senden") });
            ToolTip.SetTip(catAuto, Lang.T("Oltre a rispondere quando l'ampli chiede (FA; IF;), manda IF; da solo di continuo, ogni mezzo secondo e subito quando cambi frequenza, modo o banda: serve agli apparati che ascoltano senza chiedere", "Besides answering when the amp asks (FA; IF;), sends IF; by itself continuously, every half second and at once when you change frequency, mode or band: needed by devices that listen without asking", "Además de responder cuando el amplificador pregunta (FA; IF;), envía IF; por sí mismo continuamente, cada medio segundo y enseguida cuando cambias frecuencia, modo o banda: lo necesitan los aparatos que escuchan sin preguntar", "En plus de répondre quand l'ampli le demande (FA; IF;), envoie IF; de lui-même en continu, toutes les demi-secondes et aussitôt quand vous changez de fréquence, de mode ou de bande : nécessaire pour les appareils qui écoutent sans demander", "Кроме ответа на запросы усилителя (FA; IF;), сам постоянно передаёт IF; каждые полсекунды и сразу при смене частоты, вида излучения или диапазона: нужно устройствам, которые слушают без запросов", "Außer auf Anfragen der PA zu antworten (FA; IF;), sendet es IF; ständig von selbst, jede halbe Sekunde und sofort, wenn du Frequenz, Betriebsart oder Band wechselst: nötig für Geräte, die nur zuhören, ohne zu fragen"));
            var catRows = new Control[] { catHead, catOn, catPort, catBaud, catId, catAuto };
            void ShowCat() { foreach (var c in catRows) SetRowVisible(c, AppSettings.RadioKeys[Math.Clamp(radio.SelectedIndex, 0, AppSettings.RadioKeys.Length - 1)] == "mb1"); }
            radio.SelectionChanged += (_, _) => { ShowCat(); if (AppSettings.RadioKeys[Math.Clamp(radio.SelectedIndex, 0, AppSettings.RadioKeys.Length - 1)] == "mb1" && !s.IsMb1) catOn.IsChecked = true; };
            ShowCat();


            Tab("station");
            Head(Lang.T("Operatore", "Operator", "Operador", "Opérateur", "Оператор", "Operator"));
            var my = Add(Lang.T("Il mio nominativo", "My callsign", "Mi indicativo", "Mon indicatif", "Мой позывной", "Mein Rufzeichen"), new TextBox { Text = s.MyCall });
            var zoneRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
            var cqz = new TextBox { Text = s.CqZone, Width = 44 };
            var ituz = new TextBox { Text = s.ItuZone, Width = 44 };
            zoneRow.Children.Add(new TextBlock { Text = "CQ", VerticalAlignment = VerticalAlignment.Center });
            zoneRow.Children.Add(cqz);
            zoneRow.Children.Add(new TextBlock { Text = "ITU", VerticalAlignment = VerticalAlignment.Center });
            zoneRow.Children.Add(ituz);
            Add(Lang.T("Le mie zone", "My zones", "Mis zonas", "Mes zones", "Мои зоны", "Meine Zonen"), zoneRow);
            ToolTip.SetTip(zoneRow, Lang.T("Si riconoscono da sole dal nominativo; correggile solo se sei in una zona diversa da quella del prefisso", "Detected automatically from the callsign; change them only if you are in a different zone from your prefix", "Se detectan automáticamente a partir del indicativo; cámbialas solo si estás en una zona distinta de la de tu prefijo", "Détectées automatiquement d'après l'indicatif ; changez-les seulement si vous êtes dans une zone différente de celle de votre préfixe", "Определяются автоматически по позывному; меняйте их, только если вы в другой зоне, чем ваш префикс", "Werden automatisch aus dem Rufzeichen ermittelt; nur ändern, wenn du in einer anderen Zone bist als dein Präfix"));
            if (s.CqZone.Length == 0 && FirstRunWindow.Zones(s.MyCall) is { } z0) { cqz.Text = z0.cq; ituz.Text = z0.itu; }
            // le zone si ricalcolano solo quando il nominativo cambia davvero: Avalonia manda TextChanged anche un attimo
            // dopo l'apertura della finestra, e prima rimetteva le zone del prefisso sopra quelle salvate dall'utente
            string lastCall = (s.MyCall ?? "").Trim().ToUpperInvariant();
            my.TextChanged += (_, _) =>
            {
                string c = (my.Text ?? "").Trim().ToUpperInvariant();
                if (c == lastCall) return;
                lastCall = c;
                if (FirstRunWindow.Zones(c) is { } z) { cqz.Text = z.cq; ituz.Text = z.itu; }
            };
            var name = Add(Lang.T("Il mio nome", "My name", "Mi nombre", "Mon nom", "Моё имя", "Mein Name"), new TextBox { Text = s.Name });
            var rst = Add(Lang.T("Rapporto", "Report", "Reporte", "Report", "Рапорт", "Rapport"), new TextBox { Text = s.Rst });
            Tab("contest");
            Head("Contest");
            var nr = Add(Lang.T("Numero progressivo", "Serial number", "Número de serie", "Numéro de série", "Порядковый номер", "Seriennummer"), Num(s.Nr, 1, 99999, 1));
            ToolTip.SetTip(nr, Lang.T("Numero progressivo del contest, mandato con tre cifre: 001, 002… (dopo 999 diventa 1000). Sale di uno a ogni QSO registrato in modo contest", "Contest serial number, sent with three digits: 001, 002… (after 999 it becomes 1000). Goes up by one for every QSO logged in contest mode", "Número de serie del concurso, enviado con tres cifras: 001, 002… (después de 999 pasa a 1000). Sube en uno con cada QSO registrado en modo contest", "Numéro de série du concours, envoyé sur trois chiffres : 001, 002… (après 999 il passe à 1000). Augmente de un à chaque QSO enregistré en mode contest", "Порядковый номер в соревновании, передаётся тремя цифрами: 001, 002… (после 999 становится 1000). Увеличивается на один с каждой связью, записанной в режиме contest", "Contest-Seriennummer, dreistellig gesendet: 001, 002… (nach 999 kommt 1000). Steigt mit jedem im Contest-Modus geloggten QSO um eins"));
            var nrReset = new Button { Content = Lang.T("Riporta a 001", "Reset to 001", "Volver a 001", "Remettre à 001", "Сбросить на 001", "Auf 001 zurücksetzen"), Padding = new Thickness(8, 2) };
            nrReset.Click += (_, _) => nr.Value = 1;
            Add(Lang.T("Nuovo contest", "New contest", "Nuevo concurso", "Nouveau concours", "Новое соревнование", "Neuer Contest"), nrReset);
            var cut = Add(Lang.T("Numeri tagliati", "Cut numbers", "Números cortos", "Chiffres abrégés", "Сокращённые цифры", "Kurze Ziffern"), new CheckBox { IsChecked = s.CutNumbers, Content = Lang.T("nel progressivo 0 → T e 9 → N (007 → TT7)", "in the serial 0 → T and 9 → N (007 → TT7)", "en el número 0 → T y 9 → N (007 → TT7)", "dans le numéro 0 → T et 9 → N (007 → TT7)", "в номере 0 → T и 9 → N (007 → TT7)", "in der Nummer 0 → T und 9 → N (007 → TT7)") });
            ToolTip.SetTip(cut, Lang.T("Vale solo per {NR} con il tasto Contest acceso; il rapporto 599 diventa comunque 5NN solo se lo scrivi così nella macro", "Only for {NR} with the Contest button on; the 599 report becomes 5NN only if you write it that way in the macro", "Solo para {NR} con el botón Contest activado; el reporte 599 se convierte en 5NN solo si lo escribes así en la macro", "Seulement pour {NR} avec le bouton Contest activé ; le report 599 devient 5NN seulement si vous l'écrivez ainsi dans la macro", "Только для {NR} при включённой кнопке Contest; рапорт 599 становится 5NN, только если так написать в макросе", "Nur für {NR} bei eingeschalteter Contest-Taste; der Rapport 599 wird nur zu 5NN, wenn du ihn so ins Makro schreibst"));
            // macro del contest: con il tasto Contest acceso prendono il posto di F1–F8 e ⇧F1–⇧F8
            Head(Lang.T("Macro del contest (al posto di quelle normali con il tasto Contest acceso)", "Contest macros (replace the normal ones with the Contest button on)", "Macros de concurso (sustituyen a las normales con el botón Contest activado)", "Macros de concours (remplacent les normales avec le bouton Contest activé)", "Контестовые макросы (заменяют обычные при включённой кнопке Contest)", "Contest-Makros (ersetzen die normalen bei eingeschalteter Contest-Taste)"));
            var cNames = new TextBox[AppSettings.MacroCount];
            var cTexts = new TextBox[AppSettings.MacroCount];
            TextBox? cLast = null;
            var cMono = new FontFamily("Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace");
            var insRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };
            foreach (var (label, field) in new[] { (Lang.T("nominativo del corrispondente", "the other station's call", "indicativo del corresponsal", "indicatif du correspondant", "позывной корреспондента", "Rufzeichen der Gegenstation"), AppSettings.CallField), (Lang.T("numero progressivo", "serial number", "número de serie", "numéro de série", "порядковый номер", "Seriennummer"), AppSettings.SerialField) })
            {
                var b = new Button { Content = "+ " + label, Padding = new Thickness(6, 1), FontSize = 12 };
                b.Click += (_, _) =>
                {
                    var box = cLast ?? cTexts[0];
                    int at = Math.Clamp(box.CaretIndex, 0, (box.Text ?? "").Length);
                    string txt = box.Text ?? "";
                    string ins = (at > 0 && txt[at - 1] != ' ' ? " " : "") + field + " ";
                    box.Text = txt.Insert(at, ins);
                    box.CaretIndex = at + ins.Length;
                    box.Focus();
                };
                insRow.Children.Add(b);
            }
            Add(Lang.T("Aggiungi nel messaggio", "Add to the message", "Añadir al mensaje", "Ajouter au message", "Добавить в сообщение", "Zur Nachricht hinzufügen"), insRow);
            // due colonne: F1–F8 a sinistra, ⇧F1–⇧F8 a destra, così la scheda non scorre
            var mg = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,84,*,14,Auto,84,*"), Margin = new Thickness(0, 4, 0, 0) };
            for (int r = 0; r < 8; r++) mg.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            for (int i = 0; i < AppSettings.MacroCount; i++)
            {
                var m = s.ContestMacros[i];
                int col = i < 8 ? 0 : 4, r = i % 8;
                var key = new TextBlock { Text = i < 8 ? $"F{i + 1}" : $"⇧F{i - 7}", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0), Foreground = i < 8 ? Brushes.White : Brushes.LightSkyBlue };
                var n = cNames[i] = new TextBox { Text = s.ToFriendly(m.Name), FontFamily = cMono, FontSize = 13, Padding = new Thickness(4, 1), MinHeight = 24, Margin = new Thickness(0, 2, 4, 2) };
                var t = cTexts[i] = new TextBox { Text = s.ToFriendly(m.Text), FontFamily = cMono, FontSize = 13, Padding = new Thickness(4, 1), MinHeight = 24, Margin = new Thickness(0, 2) };
                t.GotFocus += (_, _) => cLast = t;
                Grid.SetRow(key, r); Grid.SetRow(n, r); Grid.SetRow(t, r);
                Grid.SetColumn(key, col); Grid.SetColumn(n, col + 1); Grid.SetColumn(t, col + 2);
                mg.Children.Add(key); mg.Children.Add(n); mg.Children.Add(t);
            }
            g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Grid.SetRow(mg, row); Grid.SetColumnSpan(mg, 2);
            g.Children.Add(mg);
            row++;
            g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var enterNote = new TextBlock { Text = Lang.T("Invio con il Contest acceso: F1 CQ, poi F2 scambio, poi F3 TU e registra il QSO.", "Enter with Contest on: F1 CQ, then F2 exchange, then F3 TU and log the QSO.", "Intro con Contest activado: F1 CQ, después F2 intercambio, después F3 TU y registra el QSO.", "Entrée avec Contest activé : F1 CQ, puis F2 échange, puis F3 TU et enregistre le QSO.", "Enter при включённом Contest: F1 CQ, затем F2 контрольный номер, затем F3 TU и связь записывается.", "Enter bei eingeschaltetem Contest: F1 CQ, dann F2 Austausch, dann F3 TU und das QSO wird geloggt."), Foreground = Brushes.Gray, FontSize = 12, Margin = new Thickness(0, 6, 0, 0), TextWrapping = TextWrapping.Wrap };
            Grid.SetRow(enterNote, row); Grid.SetColumnSpan(enterNote, 2);
            g.Children.Add(enterNote);
            row++;
            Tab("radio");
            Head(Lang.T("Trasmissione CW", "CW transmit", "Transmisión CW", "Émission CW", "Передача CW", "CW-Senden"));
            var ptt = Add(Lang.T("Ritardo PTT → CW (ms)", "PTT → CW delay (ms)", "Retardo PTT → CW (ms)", "Délai PTT → CW (ms)", "Задержка PTT → CW (мс)", "Verzögerung PTT → CW (ms)"), Num(s.PttDelayMs, 0, 1000, 5));

            Tab("log");
            Head("Log QSO (Log4OM)");
            var logUdp = Add(Lang.T("Invio UDP", "UDP send", "Envío UDP", "Envoi UDP", "Передача по UDP", "UDP-Versand"), new CheckBox { IsChecked = s.LogUdpOn, Content = Lang.T("manda il QSO al programma di log", "send the QSO to the logging program", "enviar el QSO al programa de log", "envoyer le QSO au logiciel de log", "отправлять связь в аппаратный журнал", "QSO an das Logprogramm senden") });
            var logFmt = Add(Lang.T("Formato", "Format", "Formato", "Format", "Формат", "Format"), new ComboBox { ItemsSource = new[] { Lang.T("come WSJT-X/JTDX (Logged ADIF)", "like WSJT-X/JTDX (Logged ADIF)", "como WSJT-X/JTDX (Logged ADIF)", "comme WSJT-X/JTDX (Logged ADIF)", "как WSJT-X/JTDX (Logged ADIF)", "wie WSJT-X/JTDX (Logged ADIF)"), Lang.T("come WSJT-X (QSO Logged)", "like WSJT-X (QSO Logged)", "como WSJT-X (QSO Logged)", "comme WSJT-X (QSO Logged)", "как WSJT-X (QSO Logged)", "wie WSJT-X (QSO Logged)"), Lang.T("ADIF in testo", "plain ADIF text", "texto ADIF simple", "texte ADIF simple", "простой текст ADIF", "reiner ADIF-Text") }, SelectedIndex = s.LogFormat });
            ToolTip.SetTip(logFmt, Lang.T("Come WSJT-X/JTDX: va bene la connessione UDP in ingresso di Log4OM che già usi per JTDX (tipo JT_MESSAGE, di solito porta 2237). ", "Like WSJT-X/JTDX: works with the Log4OM inbound UDP connection you already use for JTDX (type JT_MESSAGE, usually port 2237). ", "Como WSJT-X/JTDX: funciona con la conexión UDP de entrada de Log4OM que ya usas para JTDX (tipo JT_MESSAGE, normalmente puerto 2237). ", "Comme WSJT-X/JTDX : fonctionne avec la connexion UDP entrante de Log4OM que vous utilisez déjà pour JTDX (type JT_MESSAGE, port habituel 2237). ", "Как WSJT-X/JTDX: работает с входящим UDP-подключением Log4OM, которое вы уже используете для JTDX (тип JT_MESSAGE, обычно порт 2237). ", "Wie WSJT-X/JTDX: funktioniert mit der eingehenden UDP-Verbindung von Log4OM, die du schon für JTDX nutzt (Typ JT_MESSAGE, meist Port 2237). ") +
                Lang.T("ADIF in testo: serve una connessione di tipo ADIF_MESSAGE (per esempio sulla porta 2333)", "Plain ADIF text: needs a connection of type ADIF_MESSAGE (for example on port 2333)", "Texto ADIF simple: necesita una conexión de tipo ADIF_MESSAGE (por ejemplo en el puerto 2333)", "Texte ADIF simple : nécessite une connexion de type ADIF_MESSAGE (par exemple sur le port 2333)", "Простой текст ADIF: нужно подключение типа ADIF_MESSAGE (например, на порту 2333)", "Reiner ADIF-Text: braucht eine Verbindung vom Typ ADIF_MESSAGE (zum Beispiel auf Port 2333)"));
            var logHost = Add(Lang.T("Indirizzo", "Address", "Dirección", "Adresse", "Адрес", "Adresse"), new TextBox { Text = s.LogUdpHost });
            var logPort = Add(Lang.T("Porta UDP", "UDP port", "Puerto UDP", "Port UDP", "UDP-порт", "UDP-Port"), Num(s.LogUdpPort, 1, 65535, 1));
            var logFile = Add(Lang.T("File ADIF", "ADIF file", "Archivo ADIF", "Fichier ADIF", "Файл ADIF", "ADIF-Datei"), new TextBox { Text = s.LogFile, Watermark = Lang.T($"Documenti › {HfSunSdr.Brand.DocsFolder} › {HfSunSdr.Brand.AdiFile}", $"Documents › {HfSunSdr.Brand.DocsFolder} › {HfSunSdr.Brand.AdiFile}", $"Documentos › {HfSunSdr.Brand.DocsFolder} › {HfSunSdr.Brand.AdiFile}", $"Documents › {HfSunSdr.Brand.DocsFolder} › {HfSunSdr.Brand.AdiFile}", $"Документы › {HfSunSdr.Brand.DocsFolder} › {HfSunSdr.Brand.AdiFile}", $"Dokumente › {HfSunSdr.Brand.DocsFolder} › {HfSunSdr.Brand.AdiFile}") });
            ToolTip.SetTip(logFile, Lang.T("Ogni QSO si aggiunge anche a questo file: si importa in qualunque log se l'invio UDP non è arrivato", "Every QSO is also appended to this file: any logger can import it if the UDP send did not arrive", "Cada QSO se añade también a este archivo: cualquier programa de log puede importarlo si el envío UDP no ha llegado", "Chaque QSO est aussi ajouté à ce fichier : n'importe quel logiciel de log peut l'importer si l'envoi UDP n'est pas arrivé", "Каждая связь также дописывается в этот файл: любая программа-журнал может его импортировать, если UDP не дошёл", "Jedes QSO wird auch an diese Datei angehängt: jedes Logprogramm kann sie importieren, falls der UDP-Versand nicht angekommen ist"));
            ToolTip.SetTip(ptt, Lang.T("Attesa tra il passaggio in trasmissione e il primo segno CW, per dare tempo ai relè di amplificatore e antenna (" + (s.IsFlex ? "su un Flex si regola in SmartSDR: Settings › Radio Setup › TX › TX Delay" : "CW_MACROS_DELAY di ExpertSDR3") + ")", "Wait between switching to transmit and the first CW element, to give amplifier and antenna relays time (" + (s.IsFlex ? "on a Flex it is set in SmartSDR: Settings › Radio Setup › TX › TX Delay" : "ExpertSDR3 CW_MACROS_DELAY") + ")", "Espera entre el paso a transmisión y el primer signo CW, para dar tiempo a los relés del amplificador y de la antena (" + (s.IsFlex ? "en una Flex se ajusta en SmartSDR: Settings › Radio Setup › TX › TX Delay" : "CW_MACROS_DELAY de ExpertSDR3") + ")", "Attente entre le passage en émission et le premier signe CW, pour laisser le temps aux relais de l'amplificateur et de l'antenne (" + (s.IsFlex ? "sur une Flex il se règle dans SmartSDR : Settings › Radio Setup › TX › TX Delay" : "CW_MACROS_DELAY d'ExpertSDR3") + ")", "Пауза между переходом на передачу и первым знаком CW, чтобы успели сработать реле усилителя и антенны (" + (s.IsFlex ? "на Flex настраивается в SmartSDR: Settings › Radio Setup › TX › TX Delay" : "CW_MACROS_DELAY в ExpertSDR3") + ")", "Wartezeit zwischen dem Umschalten auf Senden und dem ersten CW-Zeichen, damit die Relais von Endstufe und Antenne Zeit haben (" + (s.IsFlex ? "beim Flex wird das in SmartSDR eingestellt: Settings › Radio Setup › TX › TX Delay" : "CW_MACROS_DELAY von ExpertSDR3") + ")"));

            Tab("decode");
            Head(Lang.T("Decodificatore", "Decoder", "Decodificador", "Décodeur", "Декодер", "Decoder"));
            var deep = Add(Lang.T("Motore", "Engine", "Motor", "Moteur", "Движок", "Engine"), new CheckBox { IsChecked = s.UseDeep, Content = Lang.T("DeepCW, rete neurale (se no: classico)", "DeepCW neural network (otherwise: classic)", "Red neuronal DeepCW (si no: clásico)", "Réseau neuronal DeepCW (sinon : classique)", "Нейросеть DeepCW (иначе: классический)", "Neuronales Netz DeepCW (sonst: klassisch)") });
            ToolTip.SetTip(deep, Lang.T("DeepCW sbaglia molto meno con rumore, QSB e stazioni vicine; il testo arriva con circa 2 secondi di ritardo", "DeepCW makes far fewer errors with noise, QSB and nearby stations; the text arrives about 2 seconds late", "DeepCW comete muchos menos errores con ruido, QSB y estaciones cercanas; el texto llega unos 2 segundos más tarde", "DeepCW fait beaucoup moins d'erreurs avec le bruit, le QSB et les stations proches ; le texte arrive environ 2 secondes plus tard", "DeepCW делает гораздо меньше ошибок при шумах, QSB и близких станциях; текст появляется примерно на 2 секунды позже", "DeepCW macht bei Rauschen, QSB und nahen Stationen viel weniger Fehler; der Text kommt etwa 2 Sekunden später"));
            var autoPitch = Add(Lang.T("Pitch dalla radio", "Pitch from the radio", "Tono desde la radio", "Tonalité de la radio", "Тон от трансивера", "Tonhöhe vom Funkgerät"), new CheckBox { IsChecked = s.AutoPitch, Content = s.IsFlex ? Lang.T("dal pitch CW di SmartSDR", "from the SmartSDR CW pitch", "del tono CW de SmartSDR", "depuis la tonalité CW de SmartSDR", "по тону CW в SmartSDR", "aus der CW-Tonhöhe von SmartSDR") : Lang.T("dal filtro di ricezione di ExpertSDR3", "from the ExpertSDR3 receive filter", "del filtro de recepción de ExpertSDR3", "depuis le filtre de réception d'ExpertSDR3", "по фильтру приёма ExpertSDR3", "aus dem Empfangsfilter von ExpertSDR3") });
            var pitch = Add("Pitch CW (Hz)", Num(s.PitchHz, 200, 1500, 10));
            var track = Add(Lang.T("Aggancio automatico", "Automatic lock", "Enganche automático", "Accrochage automatique", "Автозахват", "Automatisch einrasten"), new CheckBox { IsChecked = s.AutoTrack, Content = Lang.T("segue il segnale vicino al pitch", "follows the signal near the pitch", "sigue la señal cerca del tono", "suit le signal proche de la tonalité", "следит за сигналом возле тона", "folgt dem Signal nahe der Tonhöhe") });
            var thr = Add(Lang.T("Soglia (classico, 0,25–0,75)", "Threshold (classic, 0.25–0.75)", "Umbral (clásico, 0,25–0,75)", "Seuil (classique, 0,25–0,75)", "Порог (классический, 0,25–0,75)", "Schwelle (klassisch, 0,25–0,75)"), Num(s.Threshold, 0.25, 0.75, 0.05, "0.00"));
            var afc = Add(Lang.T("Autocentratura (AFC)", "Auto-centering (AFC)", "Centrado automático (AFC)", "Centrage automatique (AFC)", "Автоподстройка (AFC)", "Automatisch zentrieren (AFC)"), new CheckBox { IsChecked = s.AutoCenter, Content = Lang.T("sposta il VFO per tenere il segnale sul pitch (spenta: il decodificatore insegue da solo)", "moves the VFO to keep the signal on the pitch (off: the decoder follows by itself)", "mueve el VFO para mantener la señal en el tono (desactivado: el decodificador la sigue por sí solo)", "déplace le VFO pour garder le signal sur la tonalité (désactivé : le décodeur suit tout seul)", "сдвигает VFO, чтобы держать сигнал на тоне (выкл.: декодер следит сам)", "verschiebt den VFO, um das Signal auf der Tonhöhe zu halten (aus: der Decoder folgt selbst)") });
            var wpm = Add(Lang.T("Velocità RX fissa (classico)", "Fixed RX speed (classic)", "Velocidad RX fija (clásico)", "Vitesse RX fixe (classique)", "Фиксированная скорость RX (классический)", "Feste RX-Geschwindigkeit (klassisch)"), Num(s.FixedRxWpm, 0, 60, 1));
            ToolTip.SetTip(wpm, Lang.T("Solo per il decodificatore classico; 0 = automatica. DeepCW trova la velocità da solo", "Classic decoder only; 0 = automatic. DeepCW finds the speed by itself", "Solo decodificador clásico; 0 = automático. DeepCW encuentra la velocidad por sí solo", "Décodeur classique seulement ; 0 = automatique. DeepCW trouve la vitesse tout seul", "Только классический декодер; 0 = автоматически. DeepCW сам определяет скорость", "Nur klassischer Decoder; 0 = automatisch. DeepCW findet das Tempo selbst"));
            Tab("look");
            Head(Lang.T("Cascata e zoom", "Waterfall and zoom", "Cascada y zoom", "Cascade et zoom", "Водопад и масштаб", "Wasserfall und Zoom"));
            var inten = Add(Lang.T("Intensità cascata", "Waterfall intensity", "Intensidad de la cascada", "Intensité de la cascade", "Яркость водопада", "Helligkeit des Wasserfalls"), new Slider { Minimum = 0, Maximum = 100, Value = s.Intensity });
            ToolTip.SetTip(inten, Lang.T("Anche con Ctrl + rotella sulla cascata; la rotella da sola cambia la velocità", "Also with Ctrl + wheel on the waterfall; the wheel alone changes the speed", "También con Ctrl + rueda sobre la cascada; la rueda sola cambia la velocidad", "Aussi avec Ctrl + molette sur la cascade ; la molette seule change la vitesse", "Также Ctrl + колесо на водопаде; само колесо меняет скорость", "Auch mit Strg + Mausrad auf dem Wasserfall; das Mausrad allein ändert die Geschwindigkeit"));
            var white = Add(Lang.T("Bianco dei segnali forti", "White of strong signals", "Blanco de las señales fuertes", "Blanc des signaux forts", "Белый у сильных сигналов", "Weiß starker Signale"), new Slider { Minimum = 0, Maximum = 100, Value = s.WaterfallWhite });
            ToolTip.SetTip(white, Lang.T("A sinistra i segnali fortissimi restano verdi e non abbagliano; anche con Maiusc + rotella sulla cascata", "To the left very strong signals stay green and do not dazzle; also with Shift + wheel on the waterfall", "Hacia la izquierda las señales muy fuertes se quedan verdes y no deslumbran; también con Mayús + rueda sobre la cascada", "Vers la gauche les signaux très forts restent verts et n'éblouissent pas ; aussi avec Maj + molette sur la cascade", "Влево — очень сильные сигналы остаются зелёными и не слепят; также Shift + колесо на водопаде", "Nach links bleiben sehr starke Signale grün und blenden nicht; auch mit Umschalt + Mausrad auf dem Wasserfall"));
            var zoom = Add(Lang.T("Zoom interfaccia", "Interface zoom", "Zoom de la interfaz", "Zoom de l'interface", "Масштаб интерфейса", "Zoom der Oberfläche"), new ComboBox { ItemsSource = new[] { Lang.T("Automatico", "Automatic", "Automático", "Automatique", "Автоматически", "Automatisch"), "100 %", "125 %", "150 %", "175 %", "200 %", "250 %" }, SelectedIndex = s.UiScale switch { <= 0 => 0, < 1.13 => 1, < 1.38 => 2, < 1.63 => 3, < 1.88 => 4, < 2.25 => 5, _ => 6 } });
            ToolTip.SetTip(zoom, Lang.T("Per gli schermi grandi ad alta risoluzione; anche con Ctrl + «+», Ctrl + «−» e Ctrl + 0", "For large high-resolution screens; also with Ctrl + \"+\", Ctrl + \"−\" and Ctrl + 0", "Para pantallas grandes de alta resolución; también con Ctrl + «+», Ctrl + «−» y Ctrl + 0", "Pour les grands écrans haute résolution ; aussi avec Ctrl + «+», Ctrl + «−» et Ctrl + 0", "Для больших экранов высокого разрешения; также Ctrl + «+», Ctrl + «−» и Ctrl + 0", "Für große, hochauflösende Bildschirme; auch mit Strg + «+», Strg + «−» und Strg + 0"));

            // colori a scelta: un quadratino del colore e il nome; un colore fuori elenco resta come «attuale»
            ComboBox ColorBox(uint current, (string name, uint argb)[]? palette = null)
            {
                var list = new List<(string name, uint argb)>(palette ?? Palette);
                int idx = list.FindIndex(x => (x.argb | 0xFF000000u) == (current | 0xFF000000u));
                if (idx < 0) { list.Add((Lang.T("attuale", "current", "actual", "actuel", "текущий", "aktuell"), current)); idx = list.Count - 1; }
                var items = new List<Control>();
                foreach (var (name, argb) in list)
                {
                    var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Tag = argb };
                    row.Children.Add(new Border { Width = 14, Height = 14, CornerRadius = new CornerRadius(2), Background = new SolidColorBrush(Color.FromUInt32(argb | 0xFF000000u)), BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1) });
                    row.Children.Add(new TextBlock { Text = name, VerticalAlignment = VerticalAlignment.Center });
                    items.Add(row);
                }
                return new ComboBox { ItemsSource = items, SelectedIndex = idx, MinWidth = 170 };
            }
            static uint ColorOf(ComboBox c, uint fallback) => c.SelectedItem is Control { Tag: uint v } ? v : fallback;

            Head(Lang.T("Aspetto del testo", "Text appearance", "Aspecto del texto", "Aspect du texte", "Вид текста", "Textdarstellung"));
            var fonts = new List<string> { Lang.T("Predefinito (monospazio)", "Default (monospace)", "Predeterminada (monoespaciada)", "Par défaut (à chasse fixe)", "По умолчанию (моноширинный)", "Standard (Festbreite)") };
            try { foreach (var ff in Avalonia.Media.FontManager.Current.SystemFonts) fonts.Add(ff.Name); } catch { }
            fonts = fonts.Take(1).Concat(fonts.Skip(1).Distinct().OrderBy(x => x, StringComparer.OrdinalIgnoreCase)).ToList();
            int fi = string.IsNullOrWhiteSpace(s.TextFont) ? 0 : fonts.FindIndex(x => string.Equals(x, s.TextFont, StringComparison.OrdinalIgnoreCase));
            if (fi < 0) { fonts.Add(s.TextFont); fi = fonts.Count - 1; }
            var font = Add(Lang.T("Carattere", "Font", "Fuente", "Police", "Шрифт", "Schriftart"), new ComboBox { ItemsSource = fonts, SelectedIndex = fi, MaxDropDownHeight = 400 });
            ToolTip.SetTip(font, Lang.T("Per il testo decodificato, l'elenco dello skimmer, i tasti delle macro e la casella di trasmissione. Un carattere monospazio tiene allineate le colonne", "For the decoded text, the skimmer list, the macro buttons and the transmit box. A monospaced font keeps the columns aligned", "Para el texto decodificado, la lista del skimmer, los botones de las macros y la casilla de transmisión. Una fuente monoespaciada mantiene las columnas alineadas", "Pour le texte décodé, la liste du skimmer, les boutons des macros et la case d'émission. Une police à chasse fixe garde les colonnes alignées", "Для декодированного текста, списка скиммера, кнопок макросов и поля передачи. Моноширинный шрифт держит колонки ровными", "Für den dekodierten Text, die Skimmer-Liste, die Makrotasten und das Sendefeld. Eine Festbreitenschrift hält die Spalten bündig"));
            var decSize = Add(Lang.T("Dimensione decodifica", "Decode size", "Tamaño decodificación", "Taille décodage", "Размер декодера", "Größe Dekodierung"), Num(s.DecodeFontSize, 8, 48, 1));
            var skimSize = Add(Lang.T("Dimensione skimmer", "Skimmer size", "Tamaño skimmer", "Taille skimmer", "Размер скиммера", "Größe Skimmer"), Num(s.SkimFontSize, 8, 36, 1));
            var macroSize = Add(Lang.T("Dimensione tasti macro", "Macro button size", "Tamaño botones macro", "Taille boutons macro", "Размер кнопок макросов", "Größe Makrotasten"), Num(s.MacroFontSize, 8, 28, 1));
            var textColor = Add(Lang.T("Colore del testo", "Text colour", "Color del texto", "Couleur du texte", "Цвет текста", "Textfarbe"), ColorBox(s.TextColor));
            ToolTip.SetTip(textColor, Lang.T("Testo decodificato e testo dell'elenco dello skimmer", "Decoded text and the text in the skimmer list", "Texto decodificado y texto de la lista del skimmer", "Texte décodé et texte de la liste du skimmer", "Декодированный текст и текст в списке скиммера", "Dekodierter Text und Text in der Skimmer-Liste"));
            var bgColor = Add(Lang.T("Colore dello sfondo", "Background colour", "Color de fondo", "Couleur de fond", "Цвет фона", "Hintergrundfarbe"), ColorBox(s.BackgroundColor, BackPalette));
            ToolTip.SetTip(bgColor, Lang.T("Sfondo della finestra quando è opaca (di serie nero). Con il tasto ◐ lo sfondo diventa trasparente", "Window background when it is opaque (black by default). With the ◐ button the background becomes transparent", "Fondo de la ventana cuando es opaca (negro por defecto). Con el botón ◐ el fondo se vuelve transparente", "Fond de la fenêtre quand elle est opaque (noir par défaut). Avec le bouton ◐ le fond devient transparent", "Фон окна, когда оно непрозрачное (по умолчанию чёрный). Кнопкой ◐ фон становится прозрачным", "Fensterhintergrund, wenn es deckend ist (standardmäßig schwarz). Mit der Taste ◐ wird der Hintergrund durchsichtig"));
            var bigText = Add(Lang.T("Testo grande", "Large text", "Texto grande", "Grand texte", "Крупный текст", "Großer Text"), new CheckBox { IsChecked = s.BigText, Content = Lang.T("testo, lettere e nominativi più grandi", "larger text, letters and callsigns", "texto, letras e indicativos más grandes", "texte, lettres et indicatifs plus grands", "крупнее текст, буквы и позывные", "größerer Text, Buchstaben und Rufzeichen") });
            ToolTip.SetTip(bigText, Lang.T("Una sola scelta per chi vede poco o tiene il monitor lontano: lettere sotto la cascata e nominativi più grandi (in grassetto), cascata più alta, testo decodificato almeno a 22 punti e skimmer almeno a 16. Toglila per tornare alle dimensioni scelte sopra", "One switch for those who see poorly or sit far from the monitor: larger letters under the waterfall and larger callsigns (bold), taller waterfall, decoded text at least 22 points and skimmer at least 16. Untick it to go back to the sizes chosen above", "Un solo interruptor para quien ve poco o está lejos del monitor: letras más grandes bajo la cascada e indicativos más grandes (en negrita), cascada más alta, texto decodificado de al menos 22 puntos y skimmer de al menos 16. Desmárcalo para volver a los tamaños elegidos arriba", "Un seul interrupteur pour ceux qui voient mal ou sont loin de l'écran : lettres plus grandes sous la cascade et indicatifs plus grands (en gras), cascade plus haute, texte décodé d'au moins 22 points et skimmer d'au moins 16. Décochez pour revenir aux tailles choisies ci-dessus", "Один переключатель для тех, кто плохо видит или сидит далеко от монитора: крупнее буквы под водопадом и позывные (жирные), выше водопад, декодированный текст не меньше 22 пунктов и скиммер не меньше 16. Снимите отметку, чтобы вернуть размеры, выбранные выше", "Ein Schalter für alle, die schlecht sehen oder weit vom Bildschirm sitzen: größere Buchstaben unter dem Wasserfall und größere Rufzeichen (fett), höherer Wasserfall, dekodierter Text mindestens 22 Punkt und Skimmer mindestens 16. Abhaken, um zu den oben gewählten Größen zurückzukehren"));

            Head(Lang.T("Nominativi già collegati", "Callsigns already worked", "Indicativos ya trabajados", "Indicatifs déjà contactés", "Уже сработанные позывные", "Schon gearbeitete Rufzeichen"));
            var workedOn = Add(Lang.T("Colori dal mio log", "Colours from my log", "Colores según mi log", "Couleurs selon mon log", "Цвета по моему журналу", "Farben aus meinem Log"), new CheckBox { IsChecked = s.WorkedColorsOn, Content = Lang.T($"usa {HfSunSdr.Brand.AdiFile}", $"use {HfSunSdr.Brand.AdiFile}", $"usar {HfSunSdr.Brand.AdiFile}", $"utiliser {HfSunSdr.Brand.AdiFile}", $"использовать {HfSunSdr.Brand.AdiFile}", $"{HfSunSdr.Brand.AdiFile} verwenden") });
            ToolTip.SetTip(workedOn, Lang.T($"{HfSunSdr.Brand.Name} legge una volta sola, all'avvio, il suo file dei QSO ({HfSunSdr.Brand.AdiFile}, quello di Log QSO) e lo tiene in memoria; ogni QSO registrato si aggiunge subito. Non legge i log di altri programmi e non rallenta la decodifica", $"{HfSunSdr.Brand.Name} reads its own QSO file ({HfSunSdr.Brand.AdiFile}, the Log QSO one) once at startup and keeps it in memory; every QSO you log is added at once. It does not read other programs' logs and does not slow down decoding", $"{HfSunSdr.Brand.Name} lee su propio archivo de QSO ({HfSunSdr.Brand.AdiFile}, el de Log QSO) una vez al arrancar y lo mantiene en memoria; cada QSO que registras se añade enseguida. No lee los logs de otros programas y no ralentiza la decodificación", $"{HfSunSdr.Brand.Name} lit son propre fichier de QSO ({HfSunSdr.Brand.AdiFile}, celui de Log QSO) une fois au démarrage et le garde en mémoire ; chaque QSO enregistré y est ajouté tout de suite. Il ne lit pas les logs des autres programmes et ne ralentit pas le décodage", $"{HfSunSdr.Brand.Name} читает свой файл связей ({HfSunSdr.Brand.AdiFile}, от Log QSO) один раз при запуске и держит его в памяти; каждая записанная связь добавляется сразу. Журналы других программ он не читает и декодирование не замедляет", $"{HfSunSdr.Brand.Name} liest seine eigene QSO-Datei ({HfSunSdr.Brand.AdiFile}, die von Log QSO) einmal beim Start und behält sie im Speicher; jedes geloggte QSO kommt sofort dazu. Logs anderer Programme liest es nicht, und die Dekodierung wird nicht langsamer"));
            var newColor = Add(Lang.T("Mai collegato", "Never worked", "Nunca trabajado", "Jamais contacté", "Ещё не сработан", "Nie gearbeitet"), ColorBox(s.WorkedNewColor));
            var bandColor = Add(Lang.T("Collegato su altra banda", "Worked on another band", "Trabajado en otra banda", "Contacté sur une autre bande", "Сработан на другом диапазоне", "Auf anderem Band gearbeitet"), ColorBox(s.WorkedBandColor));
            var dupeColor = Add(Lang.T("Doppio (questa banda)", "Dupe (this band)", "Duplicado (esta banda)", "Doublon (cette bande)", "Повтор (этот диапазон)", "Dupe (dieses Band)"), ColorBox(s.WorkedDupeColor));
            // i colori si vedono subito sulla finestra principale; Annulla (o la chiusura senza Salva) rimette quelli di prima
            var origColors = (s.TextColor, s.BackgroundColor, s.WorkedNewColor, s.WorkedBandColor, s.WorkedDupeColor);
            void Live()
            {
                s.TextColor = ColorOf(textColor, s.TextColor);
                s.BackgroundColor = ColorOf(bgColor, s.BackgroundColor);
                s.WorkedNewColor = ColorOf(newColor, s.WorkedNewColor);
                s.WorkedBandColor = ColorOf(bandColor, s.WorkedBandColor);
                s.WorkedDupeColor = ColorOf(dupeColor, s.WorkedDupeColor);
                LivePreview?.Invoke();
            }
            foreach (var cb in new[] { textColor, bgColor, newColor, bandColor, dupeColor }) cb.SelectionChanged += (_, _) => Live();
            bool saved = false;
            Closed += (_, _) =>
            {
                if (saved) return;
                (s.TextColor, s.BackgroundColor, s.WorkedNewColor, s.WorkedBandColor, s.WorkedDupeColor) = origColors;
                LivePreview?.Invoke();
            };

            Tab("skim");
            Head(Lang.T("Skimmer (flusso IQ)", "Skimmer (IQ stream)", "Skimmer (flujo IQ)", "Skimmer (flux IQ)", "Скиммер (поток IQ)", "Skimmer (IQ-Stream)"));
            var iq = Add(Lang.T("Larghezza di banda", "Bandwidth", "Ancho de banda", "Largeur de bande", "Полоса", "Bandbreite"), new ComboBox { ItemsSource = new[] { "48 kHz", "96 kHz", "192 kHz" }, SelectedIndex = s.IqRate switch { 48000 => 0, 192000 => 2, _ => 1 } });
            var det = Add(Lang.T("Soglia di rilevamento (dB)", "Detection threshold (dB)", "Umbral de detección (dB)", "Seuil de détection (dB)", "Порог обнаружения (дБ)", "Erkennungsschwelle (dB)"), Num(s.SkimmerDetectDb, 4, 20, 1));
            var deepN = Add(Lang.T("Segnali con DeepCW", "Signals with DeepCW", "Señales con DeepCW", "Signaux avec DeepCW", "Сигналы через DeepCW", "Signale mit DeepCW"), Num(s.SkimmerDeepChannels, 0, 200, 4));
            ToolTip.SetTip(deepN, Lang.T("I segnali più forti dello skimmer decodificati con la rete neurale; ognuno costa circa lo 0,6 % di un core (i calcoli si dividono sui core del PC)", "The strongest skimmer signals decoded with the neural network; each costs about 0.6 % of one core (the work is spread over the PC cores)", "Las señales más fuertes del skimmer decodificadas con la red neuronal; cada una cuesta alrededor del 0,6 % de un núcleo (el trabajo se reparte entre los núcleos del PC)", "Les signaux les plus forts du skimmer décodés avec le réseau neuronal ; chacun coûte environ 0,6 % d'un cœur (le travail est réparti sur les cœurs du PC)", "Самые сильные сигналы скиммера декодируются нейросетью; каждый стоит около 0,6 % одного ядра (работа распределяется по ядрам ПК)", "Die stärksten Skimmer-Signale werden mit dem neuronalen Netz dekodiert; jedes kostet etwa 0,6 % eines Kerns (die Arbeit wird auf die Kerne des PCs verteilt)"));
            var mir = Add(Lang.T("Spettro rovesciato", "Inverted spectrum", "Espectro invertido", "Spectre inversé", "Инвертированный спектр", "Invertiertes Spektrum"), new CheckBox { IsChecked = s.SkimmerMirror, Content = Lang.T("scambia I e Q", "swap I and Q", "intercambiar I y Q", "inverser I et Q", "поменять местами I и Q", "I und Q tauschen") });
            var moveDds = new CheckBox { IsChecked = s.MoveDdsCenter, Content = new StackPanel { Children = { new TextBlock { Text = HfSunSdr.Brand.N(Lang.T("Permetti a CWKey di spostare il centro del panorama", "Allow CWKey to move the panorama centre", "Permitir que CWKey mueva el centro del panorama", "Autoriser CWKey à déplacer le centre du panorama", "Разрешить CWKey сдвигать центр панорамы", "CWKey darf die Panoramamitte verschieben")) }, new TextBlock { Text = Lang.T("Trascina la striscia con il mouse. Il VFO non cambia.", "Drag the strip with the mouse. The VFO does not change.", "Arrastra la franja con el ratón. El VFO no cambia.", "Faites glisser la bande avec la souris. Le VFO ne change pas.", "Перетащите полосу мышью. VFO не меняется.", "Streifen mit der Maus ziehen. Der VFO ändert sich nicht."), Foreground = Brushes.Gray, FontSize = 11 } } } };
            ToolTip.SetTip(moveDds, HfSunSdr.Brand.N(Lang.T("Solo SunSDR / ExpertSDR3. Spuntata: sulla striscia dello skimmer compare la manina; trascinando, CWKey chiede a ExpertSDR3 di spostare il centro del panorama (e dello skimmer). Un clic senza trascinare sposta ancora l'ascolto. Spenta: CWKey non tocca il panorama", "SunSDR / ExpertSDR3 only. Ticked: a hand appears on the skimmer strip; dragging, CWKey asks ExpertSDR3 to move the panorama (and skimmer) centre. A click without dragging still moves the listening frequency. Off: CWKey does not touch the panorama", "Solo SunSDR / ExpertSDR3. Marcada: en la franja del skimmer aparece la mano; al arrastrar, CWKey pide a ExpertSDR3 que mueva el centro del panorama. Un clic sin arrastrar sigue moviendo la escucha. Desmarcada: CWKey no toca el panorama", "SunSDR / ExpertSDR3 uniquement. Cochée : une main apparaît sur la bande du skimmer ; en glissant, CWKey demande à ExpertSDR3 de déplacer le centre du panorama. Un clic sans glisser déplace toujours l'écoute. Décochée : CWKey ne touche pas au panorama", "Только SunSDR / ExpertSDR3. Включено: на полосе скиммера появляется рука; при перетаскивании CWKey просит ExpertSDR3 сдвинуть центр панорамы. Щелчок без перетаскивания по-прежнему меняет частоту приёма. Выключено: CWKey не трогает панораму", "Nur SunSDR / ExpertSDR3. Aktiv: auf dem Skimmer-Streifen erscheint eine Hand; beim Ziehen bittet CWKey ExpertSDR3, die Panoramamitte zu verschieben. Ein Klick ohne Ziehen stellt weiter die Empfangsfrequenz ein. Aus: CWKey ändert das Panorama nicht")));
            if (s.IsExpertSdr) Add(Lang.T("Centro di ExpertSDR3", "ExpertSDR3 centre", "Centro de ExpertSDR3", "Centre d'ExpertSDR3", "Центр ExpertSDR3", "ExpertSDR3-Mitte"), moveDds);
            // solo MB1 (richiesta IS0CAK): il clic su una stazione lontana dal centro porta lì anche il centro del panorama
            var clickCenterKHz = Num(Math.Clamp(s.CenterOnClickKHz, 1, 100), 1, 100, 1);
            clickCenterKHz.Width = 110;
            var clickCenter = new CheckBox { IsChecked = s.CenterOnClick, Content = Lang.T("Al clic su una stazione, porta il panorama su di lei", "On a click on a station, move the panorama to it", "Al hacer clic en una estación, lleva el panorama hacia ella", "Au clic sur une station, amener le panorama sur elle", "По щелчку на станции переносить панораму на неё", "Beim Klick auf eine Station das Panorama dorthin bringen") };
            var clickCenterBox = new StackPanel { Children = {
                clickCenter,
                new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(28, 2, 0, 0), Spacing = 6, Children = {
                    new TextBlock { Text = Lang.T("solo se è a più di", "only if it is more than", "solo si está a más de", "seulement si elle est à plus de", "только если она дальше", "nur wenn sie mehr als"), VerticalAlignment = VerticalAlignment.Center },
                    clickCenterKHz,
                    new TextBlock { Text = Lang.T("kHz dal centro", "kHz from the centre", "kHz del centro", "kHz du centre", "кГц от центра", "kHz von der Mitte entfernt ist"), VerticalAlignment = VerticalAlignment.Center } } },
                new TextBlock { Text = Lang.T("Lo skimmer si sposta con il panorama e ricomincia l'ascolto.", "The skimmer moves with the panorama and starts listening again.", "El skimmer se mueve con el panorama y vuelve a empezar la escucha.", "Le skimmer se déplace avec le panorama et recommence l'écoute.", "Скиммер сдвигается вместе с панорамой и начинает приём заново.", "Der Skimmer wandert mit dem Panorama und beginnt neu zu hören."), Foreground = Brushes.Gray, FontSize = 11, Margin = new Thickness(28, 2, 0, 0) } } };
            ToolTip.SetTip(clickCenter, Lang.T("Solo SunSDR MB1. Utile quando lo schermo dell'MB1 è zoomato e mostra meno banda dello skimmer: la stazione cliccata resta al centro dello schermo. Le stazioni vicine al centro non spostano niente.", "SunSDR MB1 only. Useful when the MB1 screen is zoomed in and shows less than the skimmer: the clicked station stays in the middle of the screen. Stations near the centre move nothing.", "Solo SunSDR MB1. Útil cuando la pantalla del MB1 tiene zoom y muestra menos banda que el skimmer: la estación pulsada queda en el centro. Las estaciones cercanas al centro no mueven nada.", "SunSDR MB1 uniquement. Utile quand l'écran du MB1 est zoomé et montre moins de bande que le skimmer : la station cliquée reste au centre. Les stations proches du centre ne déplacent rien.", "Только SunSDR MB1. Полезно, когда экран MB1 увеличен и показывает меньше полосы, чем скиммер: выбранная станция остаётся в центре. Станции рядом с центром ничего не сдвигают.", "Nur SunSDR MB1. Nützlich, wenn der MB1-Bildschirm gezoomt ist und weniger Band zeigt als der Skimmer: die angeklickte Station bleibt in der Mitte. Stationen nahe der Mitte verschieben nichts."));
            if (s.IsMb1) Add("", clickCenterBox);
            string[] where = { Lang.T($"solo su {HfSunSdr.Brand.Name}", $"on {HfSunSdr.Brand.Name} only", $"solo en {HfSunSdr.Brand.Name}", $"sur {HfSunSdr.Brand.Name} seulement", $"только в {HfSunSdr.Brand.Name}", $"nur in {HfSunSdr.Brand.Name}"), Lang.T($"solo su {HfSunSdr.Brand.RadioApp}", $"on {HfSunSdr.Brand.RadioApp} only", $"solo en {HfSunSdr.Brand.RadioApp}", $"sur {HfSunSdr.Brand.RadioApp} seulement", $"только в {HfSunSdr.Brand.RadioApp}", $"nur in {HfSunSdr.Brand.RadioApp}"), Lang.T($"su {HfSunSdr.Brand.Name} ed {HfSunSdr.Brand.RadioApp}", $"on {HfSunSdr.Brand.Name} and {HfSunSdr.Brand.RadioApp}", $"en {HfSunSdr.Brand.Name} y {HfSunSdr.Brand.RadioApp}", $"sur {HfSunSdr.Brand.Name} et {HfSunSdr.Brand.RadioApp}", $"в {HfSunSdr.Brand.Name} и в {HfSunSdr.Brand.RadioApp}", $"in {HfSunSdr.Brand.Name} und {HfSunSdr.Brand.RadioApp}") };
            var spotsWhere = Add(Lang.T("Nominativi decodificati", "Decoded callsigns", "Indicativos decodificados", "Indicatifs décodés", "Декодированные позывные", "Dekodierte Rufzeichen"), new ComboBox { ItemsSource = where, SelectedIndex = s.SpotsWhere });
            ToolTip.SetTip(spotsWhere, Lang.T($"{HfSunSdr.Brand.Name}: in verde sulla cascata. {HfSunSdr.Brand.RadioApp}: spot verdi sul panorama della radio (via {HfSunSdr.Brand.Link})", $"{HfSunSdr.Brand.Name}: in green on the waterfall. {HfSunSdr.Brand.RadioApp}: green spots on the radio panorama (via {HfSunSdr.Brand.Link})", $"{HfSunSdr.Brand.Name}: en verde sobre la cascada. {HfSunSdr.Brand.RadioApp}: spots verdes en el panorama de la radio (vía {HfSunSdr.Brand.Link})", $"{HfSunSdr.Brand.Name} : en vert sur la cascade. {HfSunSdr.Brand.RadioApp} : spots verts sur le panorama de la radio (via {HfSunSdr.Brand.Link})", $"{HfSunSdr.Brand.Name}: зелёным на водопаде. {HfSunSdr.Brand.RadioApp}: зелёные споты на панораме трансивера (через {HfSunSdr.Brand.Link})", $"{HfSunSdr.Brand.Name}: grün auf dem Wasserfall. {HfSunSdr.Brand.RadioApp}: grüne Spots im Panorama des Funkgeräts (über {HfSunSdr.Brand.Link})"));
            var where599 = Add(Lang.T("Ultimo e penultimo 599", "Last and previous 599", "Último y penúltimo 599", "Dernier et avant-dernier 599", "Последний и предпоследний 599", "Letztes und vorletztes 599"), new ComboBox { ItemsSource = where, SelectedIndex = s.Where599 });
            ToolTip.SetTip(where599, Lang.T($"{HfSunSdr.Brand.Name}: frecce rossa e arancione nello skimmer. {HfSunSdr.Brand.RadioApp}: spot «599-NOMINATIVO» rosso e arancione sul panorama", $"{HfSunSdr.Brand.Name}: red and orange arrows in the skimmer. {HfSunSdr.Brand.RadioApp}: red and orange \"599-CALL\" spots on the panorama", $"{HfSunSdr.Brand.Name}: flechas roja y naranja en el skimmer. {HfSunSdr.Brand.RadioApp}: spots «599-INDICATIVO» rojo y naranja en el panorama", $"{HfSunSdr.Brand.Name} : flèches rouge et orange dans le skimmer. {HfSunSdr.Brand.RadioApp} : spots «599-INDICATIF» rouge et orange sur le panorama", $"{HfSunSdr.Brand.Name}: красная и оранжевая стрелки в скиммере. {HfSunSdr.Brand.RadioApp}: красный и оранжевый споты «599-ПОЗЫВНОЙ» на панораме", $"{HfSunSdr.Brand.Name}: roter und oranger Pfeil im Skimmer. {HfSunSdr.Brand.RadioApp}: rote und orange Spots «599-RUFZEICHEN» im Panorama"));
            var spotColor = Add(Lang.T($"Colore spot su {HfSunSdr.Brand.RadioApp}", $"Spot colour on {HfSunSdr.Brand.RadioApp}", $"Color de los spots en {HfSunSdr.Brand.RadioApp}", $"Couleur des spots sur {HfSunSdr.Brand.RadioApp}", $"Цвет спотов в {HfSunSdr.Brand.RadioApp}", $"Spotfarbe in {HfSunSdr.Brand.RadioApp}"), ColorBox(s.SpotColor));
            ToolTip.SetTip(spotColor, Lang.T($"Colore dei nominativi decodificati sul panorama di {HfSunSdr.Brand.RadioApp}. Carattere e dimensione li decide {HfSunSdr.Brand.RadioApp}", $"Colour of the decoded callsigns on the {HfSunSdr.Brand.RadioApp} panorama. Font and size are set by {HfSunSdr.Brand.RadioApp}", $"Color de los indicativos decodificados en el panorama de {HfSunSdr.Brand.RadioApp}. Fuente y tamaño los decide {HfSunSdr.Brand.RadioApp}", $"Couleur des indicatifs décodés sur le panorama de {HfSunSdr.Brand.RadioApp}. Police et taille sont décidées par {HfSunSdr.Brand.RadioApp}", $"Цвет декодированных позывных на панораме {HfSunSdr.Brand.RadioApp}. Шрифт и размер задаёт {HfSunSdr.Brand.RadioApp}", $"Farbe der dekodierten Rufzeichen im Panorama von {HfSunSdr.Brand.RadioApp}. Schriftart und Größe bestimmt {HfSunSdr.Brand.RadioApp}"));
            var last599Color = Add(Lang.T("Colore ultimo 599", "Last 599 colour", "Color último 599", "Couleur dernier 599", "Цвет последнего 599", "Farbe letztes 599"), ColorBox(s.Spot599LastColor));
            var prev599Color = Add(Lang.T("Colore penultimo 599", "Previous 599 colour", "Color penúltimo 599", "Couleur avant-dernier 599", "Цвет предпоследнего 599", "Farbe vorletztes 599"), ColorBox(s.Spot599PrevColor));
            var spotOn = Add(Lang.T("Spot ai programmi di log", "Spots to logging programs", "Spots a los programas de log", "Spots vers les logiciels de log", "Споты для программ-журналов", "Spots an Logprogramme"), new CheckBox { IsChecked = s.SpotServerOn, Content = Lang.T("server Telnet su localhost", "Telnet server on localhost", "Servidor telnet en localhost", "Serveur telnet sur localhost", "Telnet-сервер на localhost", "Telnet-Server auf localhost") });
            var spotPort = Add(Lang.T("Porta Telnet", "Telnet port", "Puerto telnet", "Port telnet", "Порт telnet", "Telnet-Port"), Num(s.SpotServerPort, 1, 65535, 1));
            var spotLan = Add(Lang.T("Dalla rete", "From the network", "Desde la red", "Depuis le réseau", "Из сети", "Aus dem Netzwerk"), new CheckBox { IsChecked = s.SpotServerLan, Content = Lang.T("anche gli altri PC possono collegarsi", "other PCs can connect too", "también otros PC pueden conectarse", "les autres PC peuvent aussi se connecter", "другие ПК тоже могут подключаться", "auch andere PCs können sich verbinden") });
            ToolTip.SetTip(spotLan, HfSunSdr.Brand.N(Lang.T("Spento: la porta degli spot risponde solo ai programmi su questo PC. Acceso: anche agli altri PC della rete (per esempio un aggregatore di spot su un altro computer). Su Windows, la prima volta, consenti CWKey nel firewall.",
                "Off: the spot port answers only programs on this PC. On: also the other PCs on the network (for example a spot aggregator on another computer). On Windows, the first time, allow CWKey through the firewall.",
                "Desactivado: el puerto de spots responde solo a los programas de este PC. Activado: también a los otros PC de la red (por ejemplo un agregador de spots en otro ordenador). En Windows, la primera vez, permite CWKey en el cortafuegos.",
                "Désactivé : le port de spots ne répond qu'aux logiciels de ce PC. Activé : aussi aux autres PC du réseau (par exemple un agrégateur de spots sur un autre ordinateur). Sous Windows, la première fois, autorisez CWKey dans le pare-feu.",
                "Выключено: порт спотов отвечает только программам на этом ПК. Включено: также другим ПК в сети (например, агрегатору спотов на другом компьютере). В Windows в первый раз разрешите CWKey в брандмауэре.",
                "Aus: der Spot-Port antwortet nur Programmen auf diesem PC. An: auch den anderen PCs im Netzwerk (zum Beispiel einem Spot-Aggregator auf einem anderen Computer). Unter Windows beim ersten Mal CWKey in der Firewall erlauben.")));
            Head(Lang.T("DX cluster (nominativi sulla cascata)", "DX cluster (callsigns on the waterfall)", "DX cluster (indicativos en la cascada)", "DX cluster (indicatifs sur la cascade)", "DX-кластер (позывные на водопаде)", "DX-Cluster (Rufzeichen auf dem Wasserfall)"));
            var clOn = Add("Cluster", new CheckBox { IsChecked = s.ClusterOn, Content = Lang.T("mostra gli spot del cluster", "show the cluster spots", "mostrar los spots del cluster", "afficher les spots du cluster", "показывать споты кластера", "Cluster-Spots anzeigen") });
            var clHost = Add(Lang.T("Indirizzo", "Address", "Dirección", "Adresse", "Адрес", "Adresse"), new TextBox { Text = s.ClusterHost, Watermark = Lang.T("127.0.0.1 = Log4OM su questo PC", "127.0.0.1 = Log4OM on this PC", "127.0.0.1 = Log4OM en este PC", "127.0.0.1 = Log4OM sur ce PC", "127.0.0.1 = Log4OM на этом ПК", "127.0.0.1 = Log4OM auf diesem PC") });
            var clPort = Add(Lang.T("Porta Telnet", "Telnet port", "Puerto telnet", "Port telnet", "Порт telnet", "Telnet-Port"), Num(s.ClusterPort, 1, 65535, 1));
            ToolTip.SetTip(clHost, Lang.T("In Log4OM: Impostazioni › Cluster › attiva il «Cluster server» interno (rimanda gli spot che Log4OM riceve) e scrivi qui la sua porta. Va bene anche un DX cluster qualunque (host e porta telnet): il login è il tuo nominativo", "In Log4OM: Settings › Cluster › enable the internal \"Cluster server\" (it forwards the spots Log4OM receives) and enter its port here. Any DX cluster works too (telnet host and port): the login is your callsign", "En Log4OM: Ajustes › Cluster › activa el «Cluster server» interno (reenvía los spots que recibe Log4OM) y escribe aquí su puerto. También vale cualquier DX cluster (host y puerto telnet): el login es tu indicativo", "Dans Log4OM : Settings › Cluster › activez le «Cluster server» interne (il renvoie les spots que Log4OM reçoit) et saisissez ici son port. N'importe quel DX cluster convient aussi (hôte et port telnet) : l'identifiant est votre indicatif", "В Log4OM: Settings › Cluster › включите встроенный «Cluster server» (он пересылает споты, которые получает Log4OM) и укажите здесь его порт. Подойдёт и любой DX-кластер (хост и порт telnet): логин — ваш позывной", "In Log4OM: Settings › Cluster › den internen «Cluster server» aktivieren (er gibt die Spots weiter, die Log4OM empfängt) und hier seinen Port eintragen. Jeder DX-Cluster geht auch (Telnet-Host und -Port): der Login ist dein Rufzeichen"));
            Tab("decode");
            Head(Lang.T("Altro", "Other", "Otros", "Autres", "Прочее", "Sonstiges"));
            var qsyClear = Add(Lang.T("Cambio di frequenza", "Frequency change", "Cambio de frecuencia", "Changement de fréquence", "Смена частоты", "Frequenzwechsel"), new CheckBox { IsChecked = s.ClearOnQsy, Content = Lang.T("pulisci lo schermo di decodifica", "clear the decode screen", "borrar la pantalla de decodificación", "effacer l'écran de décodage", "очищать экран декодера", "Dekodieranzeige löschen") });
            ToolTip.SetTip(qsyClear, Lang.T("Quando giri la manopola o cambi banda (spostamenti da 300 Hz in su, a manopola ferma) il testo decodificato si cancella. Non vale per i clic sulla cascata e per il doppio clic nello skimmer", "When you turn the knob or change band (moves of 300 Hz or more, once the knob stops) the decoded text is cleared. Clicks on the waterfall and skimmer double-clicks do not count", "Cuando giras el mando o cambias de banda (movimientos de 300 Hz o más, una vez parado el mando) el texto decodificado se borra. Los clics en la cascada y los dobles clics en el skimmer no cuentan", "Quand vous tournez le bouton ou changez de bande (déplacements de 300 Hz ou plus, une fois le bouton arrêté) le texte décodé est effacé. Les clics sur la cascade et les doubles clics du skimmer ne comptent pas", "Когда вы крутите ручку или меняете диапазон (сдвиг на 300 Гц и больше, после остановки ручки), декодированный текст стирается. Щелчки по водопаду и двойные щелчки в скиммере не считаются", "Wenn du am Knopf drehst oder das Band wechselst (Sprünge ab 300 Hz, sobald der Knopf steht), wird der dekodierte Text gelöscht. Klicks auf den Wasserfall und Doppelklicks im Skimmer zählen nicht"));
            Tab("log");
            Head(Lang.T("Aggiornamenti e registro", "Updates and log file", "Actualizaciones y archivo de log", "Mises à jour et fichier journal", "Обновления и файл журнала", "Updates und Protokolldatei"));
            var upd = Add(Lang.T("Aggiornamenti", "Updates", "Actualizaciones", "Mises à jour", "Обновления", "Updates"), new CheckBox { IsChecked = s.CheckUpdates, Content = Lang.T("controlla su GitHub all'avvio e ogni 2 ore", "check GitHub at startup and every 2 hours", "consultar GitHub al arrancar y cada 2 horas", "consulter GitHub au démarrage et toutes les 2 heures", "проверять GitHub при запуске и каждые 2 часа", "beim Start und alle 2 Stunden auf GitHub nachsehen") });
            var logBtn = new Button { Content = Lang.T("Apri la cartella del registro", "Open the log folder", "Abrir la carpeta del log", "Ouvrir le dossier du journal", "Открыть папку журнала", "Protokollordner öffnen"), Padding = new Thickness(8, 2) };
            ToolTip.SetTip(logBtn, Lang.T($"Se qualcosa non va, manda allo sviluppatore il file {System.IO.Path.GetFileName(Engine.LogPath)} che trovi in questa cartella ({Engine.LogFolder})", $"If something goes wrong, send the developer the file {System.IO.Path.GetFileName(Engine.LogPath)} found in this folder ({Engine.LogFolder})", $"Si algo va mal, envía al desarrollador el archivo {System.IO.Path.GetFileName(Engine.LogPath)} que está en esta carpeta ({Engine.LogFolder})", $"En cas de problème, envoyez au développeur le fichier {System.IO.Path.GetFileName(Engine.LogPath)} qui se trouve dans ce dossier ({Engine.LogFolder})", $"Если что-то пошло не так, отправьте разработчику файл {System.IO.Path.GetFileName(Engine.LogPath)} из этой папки ({Engine.LogFolder})", $"Wenn etwas schiefgeht, schicke dem Entwickler die Datei {System.IO.Path.GetFileName(Engine.LogPath)} aus diesem Ordner ({Engine.LogFolder})"));
            logBtn.Click += (_, _) =>
            {
                try
                {
                    System.IO.Directory.CreateDirectory(Engine.LogFolder);
                    _ = Avalonia.Platform.Storage.LauncherExtensions.LaunchDirectoryInfoAsync(Launcher, new System.IO.DirectoryInfo(Engine.LogFolder));
                }
                catch { }
            };
            var copyBtn = new Button { Content = Lang.T("Copia rapporto", "Copy report", "Copiar informe", "Copier le rapport", "Копировать отчёт", "Bericht kopieren"), Padding = new Thickness(8, 2), Margin = new Thickness(6, 0, 0, 0) };
            ToolTip.SetTip(copyBtn, Lang.T("Copia negli appunti versione, sistema, radio e ultime righe del registro: incollale in un messaggio o in una e-mail allo sviluppatore (Ctrl + V)", "Copies version, system, radio and the last log lines to the clipboard: paste them into a message or e-mail to the developer (Ctrl + V)", "Copia versión, sistema, radio y las últimas líneas del log al portapapeles: pégalos en un mensaje o correo al desarrollador (Ctrl + V)", "Copie la version, le système, la radio et les dernières lignes du journal dans le presse-papiers : collez-les dans un message ou un e-mail au développeur (Ctrl + V)", "Копирует версию, систему, трансивер и последние строки журнала в буфер обмена: вставьте их в сообщение или письмо разработчику (Ctrl + V)", "Kopiert Version, System, Funkgerät und die letzten Protokollzeilen in die Zwischenablage: in eine Nachricht oder E-Mail an den Entwickler einfügen (Strg + V)"));
            copyBtn.Click += async (_, _) =>
            {
                try
                {
                    if (Clipboard != null) await Clipboard.SetTextAsync(Engine.Report(s));
                    copyBtn.Content = Lang.T("Copiato ✓", "Copied ✓", "Copiado ✓", "Copié ✓", "Скопировано ✓", "Kopiert ✓");
                }
                catch { copyBtn.Content = Lang.T("Non riuscito", "Failed", "Error", "Échec", "Ошибка", "Fehlgeschlagen"); }
            };
            var logRow = new StackPanel { Orientation = Orientation.Horizontal };
            logRow.Children.Add(logBtn); logRow.Children.Add(copyBtn);
            Add(Lang.T("Registro per lo sviluppatore", "Log for the developer", "Log para el desarrollador", "Journal pour le développeur", "Журнал для разработчика", "Protokoll für den Entwickler"), logRow);
            var detailed = Add(Lang.T("Registro dettagliato", "Detailed log", "Log detallado", "Journal détaillé", "Подробный журнал", "Ausführliches Protokoll"), new CheckBox { IsChecked = s.DetailedLog, Content = Lang.T("scrivi anche spot, programmi collegati e eventi della radio", "also write spots, connected programs and radio events", "escribir también spots, programas conectados y eventos de la radio", "écrire aussi les spots, les programmes connectés et les événements de la radio", "записывать также споты, подключённые программы и события трансивера", "auch Spots, verbundene Programme und Funkgerät-Ereignisse schreiben") });
            ToolTip.SetTip(detailed, Lang.T("Per le prove: nel registro finiscono ogni nominativo letto dallo skimmer (frequenza, dB, WPM e testo decodificato), ogni spot mandato sulla porta Telnet, i programmi che si collegano o si scollegano, i cambi di stato della radio e l'IQ ricevuto ogni minuto. Ogni copia (sessione) scrive il suo file. Dopo la prova manda il file allo sviluppatore con «Apri la cartella del registro», poi spegnilo", "For testing: the log gets every callsign read by the skimmer (frequency, dB, WPM and decoded text), every spot sent on the Telnet port, the programs that connect or disconnect, radio state changes and the IQ received each minute. Each copy (session) writes its own file. After the test send the file to the developer with \"Open the log folder\", then turn it off", "Para las pruebas: en el log quedan cada indicativo leído por el skimmer (frecuencia, dB, WPM y texto decodificado), cada spot enviado por el puerto Telnet, los programas que se conectan o desconectan, los cambios de estado de la radio y el IQ recibido cada minuto. Cada copia (sesión) escribe su propio archivo. Después de la prueba envía el archivo al desarrollador con «Abrir la carpeta del log» y luego desactívalo", "Pour les essais : le journal reçoit chaque indicatif lu par le skimmer (fréquence, dB, WPM et texte décodé), chaque spot envoyé sur le port Telnet, les programmes qui se connectent ou se déconnectent, les changements d'état de la radio et l'IQ reçu chaque minute. Chaque copie (session) écrit son propre fichier. Après l'essai envoyez le fichier au développeur avec « Ouvrir le dossier du journal », puis désactivez-le", "Для испытаний: в журнал попадают каждый позывной, прочитанный скиммером (частота, дБ, WPM и декодированный текст), каждый спот, отправленный на порт Telnet, подключение и отключение программ, изменения состояния трансивера и IQ, полученный за каждую минуту. Каждая копия (сессия) пишет свой файл. После испытания отправьте файл разработчику кнопкой «Открыть папку журнала», затем выключите", "Für Tests: ins Protokoll kommen jedes vom Skimmer gelesene Rufzeichen (Frequenz, dB, WPM und dekodierter Text), jeder auf dem Telnet-Port gesendete Spot, Programme, die sich verbinden oder trennen, Zustandsänderungen des Funkgeräts und das jede Minute empfangene IQ. Jede Kopie (Sitzung) schreibt ihre eigene Datei. Nach dem Test die Datei mit «Protokollordner öffnen» an den Entwickler schicken, dann ausschalten"));
            // per rivedere le finestre che compaiono da sole una volta sola (prima apertura, contributo)
            var firstBtn = new Button { Content = Lang.T("Configurazione iniziale…", "First-run setup…", "Configuración inicial…", "Configuration initiale…", "Первоначальная настройка…", "Ersteinrichtung…"), Padding = new Thickness(8, 2) };
            firstBtn.Click += (_, _) => { ShowAfter = "firstrun"; Close(false); };
            var supBtn = new Button { Content = Lang.T("Finestra contributo…", "Contribution window…", "Ventana de contribución…", "Fenêtre de contribution…", "Окно поддержки…", "Unterstützungsfenster…"), Padding = new Thickness(8, 2), Margin = new Thickness(6, 0, 0, 0) };
            supBtn.Click += (_, _) => { ShowAfter = "support"; Close(false); };
            var againRow = new StackPanel { Orientation = Orientation.Horizontal };
            againRow.Children.Add(firstBtn); againRow.Children.Add(supBtn);
            Add(Lang.T("Rivedi le finestre", "Show again", "Mostrar de nuevo", "Afficher de nouveau", "Показать снова", "Wieder anzeigen"), againRow);
            Tab("decode");
            var scp = Add(Lang.T("Database nominativi", "Callsign database", "Base de datos de indicativos", "Base d'indicatifs", "База позывных", "Rufzeichen-Datenbank"), new TextBox { Text = s.ScpPath, Watermark = Lang.T("SCP.DB o MASTER.SCP (vuoto: accanto al programma)", "SCP.DB or MASTER.SCP (empty: next to the program)", "SCP.DB o MASTER.SCP (vacío: junto al programa)", "SCP.DB ou MASTER.SCP (vide : à côté du programme)", "SCP.DB или MASTER.SCP (пусто: рядом с программой)", "SCP.DB oder MASTER.SCP (leer: neben dem Programm)") });
            ToolTip.SetTip(scp, Lang.T("Percorso del file SCP.DB (SQLite) o MASTER.SCP: lo skimmer preferisce i nominativi noti e corregge quelli quasi giusti", "Path of the SCP.DB (SQLite) or MASTER.SCP file: the skimmer prefers known callsigns and fixes nearly-right ones", "Ruta del archivo SCP.DB (SQLite) o MASTER.SCP: el skimmer prefiere los indicativos conocidos y corrige los casi correctos", "Chemin du fichier SCP.DB (SQLite) ou MASTER.SCP : le skimmer préfère les indicatifs connus et corrige ceux presque justes", "Путь к файлу SCP.DB (SQLite) или MASTER.SCP: скиммер предпочитает известные позывные и исправляет почти верные", "Pfad der Datei SCP.DB (SQLite) oder MASTER.SCP: der Skimmer bevorzugt bekannte Rufzeichen und korrigiert fast richtige"));

            var ok = new Button { Content = Lang.T("Salva", "Save", "Guardar", "Enregistrer", "Сохранить", "Speichern"), IsDefault = true, Margin = new Thickness(0, 0, 6, 0) };
            var cancel = new Button { Content = Lang.T("Annulla", "Cancel", "Cancelar", "Annuler", "Отмена", "Abbrechen"), IsCancel = true };
            ok.Click += (_, _) =>
            {
                s.Radio = AppSettings.RadioKeys[Math.Max(0, radio.SelectedIndex)];
                s.TciHost = (host.Text ?? "127.0.0.1").Trim();
                s.TciPort = (int)(port.Value ?? 40001);
                s.Receiver = Math.Clamp((int)(rx.Value ?? 1) - 1, 0, 3);
                s.FlexHost = (flexHost.Text ?? "").Trim();
                s.FlexPort = (int)(flexPort.Value ?? 4992);
                s.FlexSlice = Math.Max(0, slice.SelectedIndex);
                s.DaxChannel = (int)(dax.Value ?? 1);
                s.IcomPort = icomPort.SelectedIndex <= 0 ? "" : icomPort.SelectedItem as string ?? "";
                s.YaesuCatPort = yCat.SelectedIndex <= 0 || yCat.SelectedIndex >= yPortKeys.Count ? "" : yPortKeys[yCat.SelectedIndex];
                s.YaesuBaud = yBaud.SelectedItem is int yb ? yb : 38400;
                s.YaesuKeyPort = yTx.SelectedIndex == 1 && yKey.SelectedIndex >= 0 && yKey.SelectedIndex < yKeyKeys.Count ? yKeyKeys[yKey.SelectedIndex] : "";
                s.RspLna = (int)(rspLna.Value ?? 3);
                s.RspGainReduction = (int)(rspGr.Value ?? 40);
                s.RspPpm = (double)(rspPpm.Value ?? 0);
                s.RspNotch = rspNotch.IsChecked == true;
                s.YaesuKeyRts = yLine.SelectedIndex == 1;
                s.YaesuPtt = Math.Max(0, yPtt.SelectedIndex);
                s.YaesuKeyerMemory = Math.Max(0, yMem.SelectedIndex) + 1;
                s.AudioDevice = audioDev.SelectedIndex <= 0 || audioDev.SelectedIndex >= audioKeys.Count ? "" : audioKeys[audioDev.SelectedIndex];
                s.Ft991Link = Math.Max(0, fLink.SelectedIndex);
                s.Ft991CatPort = fCat.SelectedIndex <= 0 || fCat.SelectedIndex >= fPortKeys.Count ? "" : fPortKeys[fCat.SelectedIndex];
                s.Ft991Baud = fBaud.SelectedItem is int fb ? fb : 38400;
                s.RigctldHost = string.IsNullOrWhiteSpace(rigHost.Text) ? "127.0.0.1" : rigHost.Text.Trim();
                s.RigctldPort = (int)(rigPort.Value ?? 4532);
                if (fAudio.SelectedItem is string fa) s.Ft991Audio = fa;
                s.Ft991Keying = Math.Max(0, fKeying.SelectedIndex);
                s.Ft991KeyPort = fKey.SelectedIndex <= 0 || fKey.SelectedIndex >= fKeyKeys.Count ? "" : fKeyKeys[fKey.SelectedIndex];
                s.Ft991Memory = Math.Max(0, fMem.SelectedIndex) + 1;
                if (fOut.SelectedItem is string fo) s.Ft991AudioOut = fo;
                s.Ft991ToneLevel = (int)(fLevel.Value ?? 50);
                s.Ft991EdgeMs = (int)(fEdge.Value ?? 5);
                s.Ft991AutoCw = Math.Max(0, fAutoCw.SelectedIndex);
                s.Ft991CwDirectFreq = fDirect.IsChecked == true;
                s.CatEnabled = catOn.IsChecked == true;
                s.CatPort = catPort.SelectedItem as string ?? "COM1";
                s.CatBaud = catBaud.SelectedItem is int b ? b : 4800;
                s.CatId = idVals[Math.Max(0, catId.SelectedIndex)];
                s.CatAutoSend = catAuto.IsChecked == true;
                s.MyCall = (my.Text ?? "").Trim().ToUpperInvariant();
                if (s.MyCall.Length > 0) s.FirstRunDone = true;
                s.CqZone = (cqz.Text ?? "").Trim();
                s.ItuZone = (ituz.Text ?? "").Trim();
                s.Name = (name.Text ?? "").Trim().ToUpperInvariant();
                s.Rst = (rst.Text ?? "599").Trim().ToUpperInvariant();
                s.Nr = (int)(nr.Value ?? 1);
                s.PttDelayMs = (int)(ptt.Value ?? 30);
                s.LogUdpOn = logUdp.IsChecked == true;
                s.LogFormat = Math.Max(0, logFmt.SelectedIndex);
                s.LogUdpHost = string.IsNullOrWhiteSpace(logHost.Text) ? "127.0.0.1" : logHost.Text.Trim();
                s.LogUdpPort = (int)(logPort.Value ?? 2237);
                s.LogFile = (logFile.Text ?? "").Trim().Trim('"');
                s.PitchHz = (double)(pitch.Value ?? 600);
                s.UseDeep = deep.IsChecked == true;
                s.AutoPitch = autoPitch.IsChecked == true;
                s.ScpPath = (scp.Text ?? "").Trim().Trim('"');
                s.AutoTrack = track.IsChecked == true;
                s.AutoCenter = afc.IsChecked == true;
                s.Threshold = (double)(thr.Value ?? 0.45m);
                s.FixedRxWpm = (int)(wpm.Value ?? 0);
                s.Intensity = inten.Value;
                s.WaterfallWhite = Math.Round(white.Value);
                s.UiScale = zoom.SelectedIndex switch { 0 => 0, 1 => 1, 2 => 1.25, 3 => 1.5, 4 => 1.75, 5 => 2, _ => 2.5 };
                s.IqRate = iq.SelectedIndex switch { 0 => 48000, 2 => 192000, _ => 96000 };
                s.SkimmerDetectDb = (double)(det.Value ?? 8);
                s.SkimmerMirror = mir.IsChecked == true;
                s.MoveDdsCenter = moveDds.IsChecked == true;
                s.CenterOnClick = clickCenter.IsChecked == true;
                s.CenterOnClickKHz = (int)(clickCenterKHz.Value ?? 10);
                s.SkimmerDeepChannels = (int)(deepN.Value ?? 48);
                s.SpotsWhere = Math.Max(0, spotsWhere.SelectedIndex);
                s.Where599 = Math.Max(0, where599.SelectedIndex);
                s.SpotServerOn = spotOn.IsChecked == true;
                s.SpotServerPort = (int)(spotPort.Value ?? 7300);
                s.SpotServerLan = spotLan.IsChecked == true;
                s.ClusterOn = clOn.IsChecked == true;
                s.CheckUpdates = upd.IsChecked == true;
                s.DetailedLog = detailed.IsChecked == true;
                s.ClearOnQsy = qsyClear.IsChecked == true;
                s.Language = langCodes[Math.Clamp(lang.SelectedIndex, 0, langCodes.Count - 1)];
                s.ClusterHost = string.IsNullOrWhiteSpace(clHost.Text) ? "127.0.0.1" : clHost.Text.Trim();
                s.ClusterPort = (int)(clPort.Value ?? 7373);
                s.TextFont = font.SelectedIndex <= 0 ? "" : font.SelectedItem as string ?? "";
                s.DecodeFontSize = (double)(decSize.Value ?? 15);
                s.SkimFontSize = (double)(skimSize.Value ?? 12);
                s.MacroFontSize = (double)(macroSize.Value ?? 11);
                s.TextColor = ColorOf(textColor, s.TextColor);
                s.BackgroundColor = ColorOf(bgColor, s.BackgroundColor);
                s.SpotColor = ColorOf(spotColor, s.SpotColor);
                s.Spot599LastColor = ColorOf(last599Color, s.Spot599LastColor);
                s.Spot599PrevColor = ColorOf(prev599Color, s.Spot599PrevColor);
                s.BigText = bigText.IsChecked == true;
                s.WorkedColorsOn = workedOn.IsChecked == true;
                s.WorkedNewColor = ColorOf(newColor, s.WorkedNewColor);
                s.WorkedBandColor = ColorOf(bandColor, s.WorkedBandColor);
                s.WorkedDupeColor = ColorOf(dupeColor, s.WorkedDupeColor);
                s.CutNumbers = cut.IsChecked == true;
                for (int i = 0; i < AppSettings.MacroCount; i++)
                {
                    s.ContestMacros[i].Name = s.FromFriendly(cNames[i].Text ?? "").Trim();
                    s.ContestMacros[i].Text = s.FromFriendly(cTexts[i].Text ?? "");
                }
                saved = true;
                Close(true);
            };
            cancel.Click += (_, _) => Close(false);
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(12, 0, 12, 12) };
            buttons.Children.Add(ok); buttons.Children.Add(cancel);
            buttons.Margin = new Thickness(12, 8, 12, 12);
            var root = new DockPanel();
            DockPanel.SetDock(buttons, Dock.Bottom);
            root.Children.Add(buttons);
            root.Children.Add(tabs);
            Content = root;
            // altezza fissa, presa dalla scheda più lunga (Connessione con le righe dell'MB1): nessuna scheda scorre
            Opened += (_, _) =>
            {
                int selTab = tabs.SelectedIndex, selRadio = radio.SelectedIndex;
                bool catWas = catOn.IsChecked == true;
                if (!HfSunSdr.Brand.OnlyIcom && !HfSunSdr.Brand.OnlyFlex && !HfSunSdr.Brand.OnlyYaesu && !HfSunSdr.Brand.OnlyRsp) radio.SelectedIndex = 1;
                double need = 0;
                for (int i = 0; i < tabs.ItemCount; i++)
                {
                    tabs.SelectedIndex = i;
                    tabs.UpdateLayout();
                    if (tabs.Items[i] is TabItem { Content: ScrollViewer sv }) need = Math.Max(need, sv.Extent.Height - sv.Viewport.Height);
                }
                radio.SelectedIndex = selRadio; catOn.IsChecked = catWas;
                tabs.SelectedIndex = selTab;
                if (need > 0)
                {
                    double max = (Screens.ScreenFromWindow(this) ?? Screens.Primary) is { } sc ? sc.WorkingArea.Height / sc.Scaling - 40 : 1000;
                    Height = Math.Min(max, Height + need + 8);
                }
            };
        }
    }
}
