# CWKey — Benutzerhandbuch

**CW-Decoder, Skimmer und Keyer für SunSDR (TCI), SunSDR MB1, FlexRadio (SmartSDR), Icom IC-7610 / IC-7760 / IC-7300 (USB), Yaesu FTDX10 (USB) und Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI)**

Version 1.2 · Entwickelt von IZ0JNY mit IC8TEM · DeepCW-Dekodierung von e04 · Unterstützung für Hermes Lite 2 / Thetis: YO7SY · Lizenz GNU GPL 3.0 · <https://www.iz0jny.it/cwkey/> · <https://github.com/IZ0JNY/CWKey>

![CWKey im Modus Dekodieren](manual/de/v07-decode.png)

<div class="toc" markdown="1">

**Inhalt**

**Teil 1 — Erste Schritte**

1. Was CWKey ist und was in 1.2 neu ist
2. Installation
3. Erster Start: Willkommen, Sprache, Unterstützung
4. Eine SunSDR mit ExpertSDR3 verbinden (TCI)
5. Eine SunSDR MB1 verbinden (TCI + CAT für die SPE-Endstufe)
6. Ein FlexRadio verbinden (SmartSDR)
7. Ein Icom IC-7610 oder IC-7760 verbinden (USB)
8. Hermes Lite 2, ANAN oder Red Pitaya mit Thetis (TCI) verbinden
9. Das CWKey-Fenster auf einen Blick

**Teil 2 — Betriebsarten**

10. Modus Dekodieren: eine Station hören und dekodieren
11. Modus Skimmer: das ganze Band auf einen Blick
12. Modus Pile Up: einen DX im Split arbeiten
13. Modus Contest: Enter, Contest-Makros und laufende Nummern
14. DX Alert: Hinweis, wenn ein DX auftaucht
15. Senden und Makros
16. Log QSO, Log4OM und DX-Cluster

**Teil 3 — Einstellungen, Funkgerät für Funkgerät**

17. Einstellungen für SunSDR mit ExpertSDR3 (TCI)
18. Einstellungen für SunSDR MB1
19. Einstellungen für FlexRadio (SmartSDR)
20. Einstellungen für Icom IC-7610 / IC-7760

**Teil 4 — Weiteres**

21. Transparentes Fenster, Hintergrundfarbe und Zoom
22. Tastenkürzel und Maus
23. Häufige Probleme
24. Ein Problem melden und die Protokolldatei senden
25. Freiwillige Unterstützung
26. Einen Yaesu FTDX10 anschließen (USB, CAT)
27. Einen Icom IC-7300 anschließen (USB)
28. Mehrere Kopien von CWKey auf demselben PC

</div>

<div class="pb"></div>

## Die Entwicklung von CWKey endet hier

![Die Entwicklung von CWKey endet hier](manual/de/v12-fine.png)

Mit Version 1.2 endet die öffentliche Entwicklung von CWKey. Es gab viele Wünsche, aber Zeit und Spenden sind knapp.

CWKey ist bereits vollständig und funktioniert, und es wird so weiter funktionieren, wie es ist. Der Quellcode ist frei (GNU GPL 3.0) auf GitHub: wer möchte, kann ihn übernehmen und die Entwicklung fortsetzen.

Wer an neuen Entwicklungen und Support interessiert ist, schreibt bitte dem Autor: ivan@iz0jny.it

Herzlichen Dank an die Unterstützer, die beigetragen haben: **Antonio I0NUM · Claudio IK0ZIO · Jabi EA2ARU · Franco I1FQH · Yasu JI0VIF**

73 und gute DX, Ivan IZ0JNY

*Dieses Fenster erscheint einmal beim ersten Start von 1.2, auch bei einem Update von 1.1.*

<div class="pb"></div>

# Teil 1 — Erste Schritte

## 1. Was CWKey ist und was in 1.2 neu ist

CWKey ist ein schlankes CW-Programm. Seit Version 0.8 ist es **ein einziges Programm für vier Arten von Funkgeräten**:

- **SunSDR**-Geräte (SunSDR2 DX, PRO, QRP) mit **ExpertSDR3**, verbunden über **TCI**;
- die **SunSDR MB1**, über TCI verbunden wie die anderen SunSDR, dazu ein **Kenwood-CAT-Port** an einer seriellen Schnittstelle für die Endstufe (zum Beispiel **SPE Expert 1K / 1.5K**);
- **FlexRadio Serie 6000 und 8000** (FLEX-6400, 6500, 6600, 6700, FLEX-8400, 8600 und Aurora) mit **SmartSDR v3 oder v4**, über das Netzwerk mit der **SmartSDR-API** verbunden;
- das **Icom IC-7610** und **IC-7760**, verbunden mit **zwei USB-Kabeln**: **CI-V** für Frequenz, Betriebsart und Makros und die **IQ**-Buchse (USB 3.0) für Dekodierung und Skimmer.

Bis 0.6.5 hatte die MB1 ein eigenes Programm (CWKeyMB1). Jetzt wählst du einfach das Funkgerät im Willkommensfenster oder unter **⚙ › Verbindung**.

Keine Audiokabel, keine virtuellen Soundkarten, keine Programme dazwischen. In einem einzigen Fenster, das transparent über dem Panorama des Funkgeräts liegen kann, hast du:

- die **Dekodierung** des Signals, das du hörst, mit dem neuronalen Netz **DeepCW** oder dem klassischen Decoder;
- einen **waagerechten Wasserfall** mit den Buchstaben unter den Zeichen und den Rufzeichen neben den Signalen;
- den **Skimmer**, der alle CW-Signale des sichtbaren Bandes gleichzeitig dekodiert (48, 96 oder 192 kHz);
- den **Keyer** mit 16 normalen und 16 Contest-Makros;
- drei Arbeitsweisen, die sich mit einer Taste einschalten: **Pile Up**, **Contest** und **DX Alert**;
- **Spots** der Rufzeichen und der „599“ direkt im Panorama von ExpertSDR3 oder SmartSDR (bei den Icom bleiben die Spots nur in CWKey);
- **Log QSO** an Log4OM und in eine ADIF-Datei.

CWKey **ändert deine Empfangsfrequenz nie von selbst**: das Funkgerät bewegt sich nur, wenn du es willst (Klick auf Wasserfall oder Skimmer, XIT, AFC).

### Neu in 1.2

- **Yaesu FTDX10** mit einem einzigen USB-Kabel: CAT, Dekodierung aus dem Audio des Funkgeräts und Makros über den Keyer des Funkgeräts (Kapitel 26).
- **Icom IC-7300** mit einem einzigen USB-Kabel: CI-V, Dekodierung aus dem Audio des Funkgeräts, Panorama aus dem Scope des Funkgeräts und Makros (Kapitel 27).
- **Hermes Lite 2 / ANAN / Red Pitaya mit Thetis** und **andere Programme mit TCI-Server** (Kapitel 8).
- **SPLIT-Taste** neben XIT und, bei eingeschaltetem Split, eine **rote Zeile** unter der Frequenz mit Sendefrequenz und UP/DOWN-Ablage (Kapitel 12).
- Beim Verbinden **schaltet CWKey das Funkgerät selbst auf CW**, einmal, bei allen Funkgeräten.
- **Soundkarte** wählbar für FTDX10 und IC-7300: auf Automatisch nimmt CWKey die «USB Audio CODEC» des Funkgeräts, auch wenn der PC andere «CODEC»-Karten hat.
- **Mehrere Kopien von CWKey auf demselben PC**, jede mit eigenen Einstellungen und eigenem Spot-Port; der Spot-Port kann **auch für andere PCs im Netzwerk** geöffnet werden (Kapitel 28).
- **Icom IC-7610 / IC-7760 unter Windows**: fehlt der IQ-Treiber von Icom, erklärt ein Fenster, was zu installieren ist, und öffnet die richtige Seite. **Auf dem Mac** ist die FTDI-Bibliothek für das IQ schon in CWKey enthalten.
- **Ausführliches Protokoll** für Tests, in ⚙ › Log und Updates (Kapitel 24).
- Oberfläche und Handbuch auch auf **Rumänisch** (YO7SY).
- **Yasu JI0VIF** ist neu bei den Unterstützern.

### Neu in 1.1

- **Mac**: CWKey schließt sich auf Apple-Silicon-Macs mit macOS 27 beim Start nicht mehr. Die Fenster (⚙ Einstellungen, ©, DX Alert, QSO) öffnen sich auch bei eingeschaltetem 📌 im Vordergrund, und in der Menüleiste steht wieder der Name „CWKey“.
- **SunSDR**: Der Empfänger in ⚙ heißt 1 oder 2, wie in ExpertSDR3 (vorher 0 oder 1). Ein bereits gewählter Empfänger bleibt derselbe.
- **SunSDR MB1**: Mit „Automatisch senden“ schickt der CAT die Sendefrequenz ständig (bei Split oder XIT die von VFO B) (jede halbe Sekunde und sofort bei jeder Änderung), wie es die Endstufe erwartet.
- **Lizenzen**: Die Datei THIRD-PARTY-NOTICES.txt enthält die vollständigen Lizenztexte der enthaltenen Komponenten, darunter die MIT-Lizenz von DeepCW (e04).

### Neu in 1.0

| Neu | Wo | Kapitel |
|---|---|---|
| **Sechs Sprachen**: Italienisch, Englisch, Spanisch, Französisch, Russisch und Deutsch, automatisch nach der Systemsprache gewählt | ⚙ › Station › Sprache | 3, 16–19 |
| **LED „Verbunden“** und **Funkgerätemodell** (SunSDR2 DX, SunSDR MB1, FLEX-8600, IC-7610, IC-7760…) unter Verbinden / Trennen | oben links | 8 |
| **SunSDR**: Kästchen „CWKey darf die Panoramamitte verschieben“: Ziehen am Skimmer-Streifen verschiebt die Mitte von ExpertSDR3, der VFO bleibt | ⚙ › Skimmer und Spots | 16–19 |
| **IC-7610**: der COM-Port wird sofort gefunden, auch bei Geräten, die früher Antworten verloren | ⚙ › Verbindung | 7 |
| **Unterstützer** auch im Willkommensfenster; die Liste aktualisiert sich selbst von GitHub, ohne neue Version | Willkommensfenster, © | 3, 24 |

### Neu in 0.9 und 0.9.1

| Neu | Wo | Kapitel |
|---|---|---|
| **Taste 599**: schaltet die Pfeile des letzten und vorletzten 599, die 599-Spots und die 599-Analyse ein oder aus | Zeile unter dem Wasserfall, neben Contest | 11 |
| **Icom**: mit dem am Gerät gewählten **Sub**-Band bleibt die grüne Linie auf Main und die rote folgt Sub | Streifen über dem Wasserfall | 7 |
| **Icom**: der Skimmer leert sich nicht mehr, wenn du den VFO bewegst; das Panorama bleibt stehen, solange der VFO darin bleibt | Skimmer | 7 |
| **Icom**: im Split liegt die rote Linie **B TX** auf der vom Gerät gelesenen Sendefrequenz | Streifen über dem Wasserfall | 7 |
| **IC-7760**: wird gefunden, auch wenn auf demselben COM-Port eine andere CI-V-Adresse antwortet | ⚙ › Verbindung | 7 |
| **Skimmer**: blendet Rauschzeilen aus, die als zufällige Buchstaben gelesen werden (viele `*`, nur E I T S H) | Skimmer | 16–19 |
| **Protokoll**: eine Datei pro Start, mit Rufzeichen, Funkgerät, Datum und Uhrzeit im Namen | ⚙ › Log und Updates | 23 |
| **Unterstützer**: die Liste derer, die beigetragen haben, in den Credits und im Unterstützungsfenster | © | 24 |

### Neu in 0.8

| Neu | Wo | Kapitel |
|---|---|---|
| **Icom IC-7610** und **IC-7760**: Dekodierung, Skimmer und Makros mit zwei USB-Kabeln, ohne HDSDR und ohne Audiokabel | ⚙ › Verbindung › Funkgerätetyp | 7 |
| CWKey findet den COM-Port selbst und erkennt das Modell an der CI-V-Adresse (98h IC-7610, B2h IC-7760) | ⚙ › Verbindung › USB-Port: Automatisch | 7 |
| **Flex: zwei Operatoren am selben Gerät**, jeder mit eigenem CWKey und eigenem DAX-IQ-Kanal, ohne sich zu stören | ⚙ › Verbindung › DAX-Kanal | 6 |
| **Flex: Pile Up öffnet VFO B** in SmartSDR (Sende-Slice 1 kHz höher) und schließt ihn beim Ausschalten | Taste Pile Up | 6, 11 |
| **Flex: XIT und Split mit einem echten Sende-Slice B**, wie die SPLIT-Taste von SmartSDR | Taste XIT, Pile Up | 6, 9 |

### Neu in 0.7

| Neu | Wo | Kapitel |
|---|---|---|
| Ein einziges Programm für SunSDR, MB1 und Flex | ⚙ › Verbindung › Funkgerätetyp | 4, 5, 6 |
| Willkommensfenster mit Rufzeichen und Funkgerät | beim ersten Start, oder ⚙ › Log und Updates | 3 |
| Sprache automatisch, Italienisch oder Englisch | ⚙ › Station | 16–19 |
| Tasten **DX Alert**, **Pile Up** und **Contest** in der Zeile unter dem Wasserfall | Zeile unter dem Wasserfall | 11, 12, 13 |
| **Pile Up** wird nur von Hand eingeschaltet und ist rot | Taste Pile Up | 11 |
| **DX Alert**: das Rufzeichen des DX blinkt, wenn es dekodiert wird | Taste DX Alert | 13 |
| Eigene **Contest-Makros** im Reiter ⚙ › Contest | ⚙ › Contest | 12, 16–19 |
| Tasten **Speichern** und **Abbrechen** im Reiter Macro | Reiter Macro | 14 |
| Tasten **48 / 96 / 192 kHz** direkt im Skimmer | Skimmer-Leiste | 10 |
| Pfeile **⌃ ⌄** bei XIT und WPM | oben (XIT) und unten (WPM) | 9, 14 |
| Das XIT-Feld bewegt sich nicht mehr | oben | 9 |
| Wahl der **Hintergrundfarbe**, Standard schwarz | ⚙ › Anzeige | 16–19, 20 |
| In ⚙ gewählte Farben sind sofort zu sehen | ⚙ › Anzeige | 16–19 |
| Rauschzeilen und Baken im Skimmer ausgeblendet | automatisch | 10 |
| Saubererer Wasserfall und Panorama (nur Grafik) | automatisch | 9, 10 |
| Fenster für freiwillige Unterstützung | nach einiger Nutzung, oder ⚙ › Log und Updates | 24 |

### Wie DeepCW dekodiert

![So arbeitet DeepCW](manual/de/ill-deepcw.png)

DeepCW (von e04) misst nicht wie klassische Decoder die Länge von Punkten und Strichen: es macht aus dem Audio ein Bild (Spektrogramm), und ein neuronales Netz „liest“ es. Deshalb macht es viel weniger Fehler bei Rauschen, QSB, unregelmäßiger Handtastung und nahen Stationen. Der Preis ist eine Verzögerung von etwa **2 Sekunden**: die letzten Buchstaben erscheinen zuerst grau und werden weiß, wenn sie sicher sind. Wenn dir eine sofortige Antwort lieber ist, wechsle in ⚙ › Dekodierung auf die **klassische** Engine.

## 2. Installation

Alle Dateien sind auf der Seite **Releases**: <https://github.com/IZ0JNY/CWKey/releases/latest>

| System | Herunterzuladende Datei |
|---|---|
| Windows 10 und 11 (64 Bit) | **CWKey-1.2-Setup.exe** |
| Linux (x86_64) | **CWKey-1.2-x86_64.AppImage** |
| Mac mit Apple-Chip (M1, M2, M3, M4) | **CWKey-1.2-macOS-AppleSilicon.zip** |
| Mac mit Intel-Prozessor | **CWKey-1.2-macOS-Intel.zip** |
| Handbuch | **CWKey-Manual-DE.pdf** (Deutsch), **CWKey-Manual.pdf** (Englisch), **CWKey-Manuale.pdf** (Italienisch), **CWKey-Manual-ES.pdf** (Spanisch), **CWKey-Manual-FR.pdf** (Französisch), **CWKey-Manual-RU.pdf** (Russisch) |

Die Rufzeichen-Datenbank (**MASTER.SCP**) und die Präfixliste (**cty.dat**) sind schon im Programm: sonst ist nichts herunterzuladen.

### Windows 10 und 11

1. Lade **CWKey-1.2-Setup.exe** herunter und doppelklicke darauf.
2. Das Installationsprogramm fragt nach der Sprache (Italienisch oder Englisch). Mit der Sprache „Automatisch“ nimmt CWKey die Systemsprache, wenn sie eine der sechs ist; sonst die hier gewählte.
3. Folge den Schritten: das Installationsprogramm legt das Symbol im Startmenü und auf Wunsch auf dem Desktop an und installiert auch dieses Handbuch.
4. Das Programm ist nicht digital signiert, daher kann Windows SmartScreen „Der Computer wurde durch Windows geschützt“ melden. Klicke auf **Weitere Informationen** und dann auf **Trotzdem ausführen**.

**Wenn du CWKey 0.6 oder SunKey hattest**: das Installationsprogramm ersetzt es. Einstellungen, Makros und ADIF-Log bleiben, wie sie waren, und sind beim ersten Start da.

**Wenn du CWKeyMB1 hattest** (das eigene Programm für die MB1, bis 0.6.5): beim ersten Start übernimmt CWKey selbst dessen Einstellungen und Makros, mit dem Funkgerät schon auf **SunSDR MB1** und eingeschaltetem CAT-Port. Wenn du geprüft hast, dass alles läuft, kannst du CWKeyMB1 deinstallieren.

### Linux

1. Lade **CWKey-1.2-x86_64.AppImage** herunter.
2. Mache es ausführbar: Rechtsklick › Eigenschaften › Berechtigungen › „Ausführen erlauben“, oder im Terminal `chmod +x CWKey-1.2-x86_64.AppImage`.
3. Doppelklicke darauf.

### macOS

1. Lade das passende Zip für deinen Mac herunter. Wenn du unsicher bist: Apple-Menü › **Über diesen Mac**, bei „Chip“ (Apple M…) oder „Prozessor“ (Intel).
2. Entpacke es und ziehe **CWKey** in den Ordner **Programme**.
3. Die App ist nicht von Apple signiert, daher kann macOS beim ersten Mal melden, sie sei „beschädigt“. Das ist sie nicht: es ist die Quarantäne von macOS. Öffne **Terminal** (Programme › Dienstprogramme › Terminal), tippe diesen Befehl und drücke die Eingabetaste:
    `xattr -cr /Applications/CWKey.app`
4. Starte CWKey. Wenn noch eine Warnung erscheint, gehe zu **Systemeinstellungen › Datenschutz & Sicherheit** und klicke unten auf **Dennoch öffnen**.

ExpertSDR3 und SmartSDR laufen unter Windows. Unter Linux und macOS verbindet sich CWKey über das Netzwerk: mit dem Windows-PC mit ExpertSDR3 (Kapitel 4) oder direkt mit dem FlexRadio (Kapitel 6).

## 3. Erster Start: Willkommen, Sprache, Unterstützung

### Das Willkommensfenster

![Willkommensfenster](manual/de/v07-firstrun.png)

Beim ersten Öffnen von CWKey erscheint das Fenster **Willkommen bei CWKey**. Es fragt nur zwei Dinge:

1. **Dein Rufzeichen**. Während du tippst, erscheinen darunter dein Land und deine **CQ- und ITU-Zonen**, aus dem Präfix erkannt: du musst sie nicht eingeben.
2. **Dein Funkgerät**: wähle **SunSDR mit ExpertSDR3 (TCI)**, **SunSDR MB1**, **FlexRadio (SmartSDR)** oder **Icom IC-7610 / IC-7760 (USB)**. Zwei Zeilen darunter sagen, was am Funkgerät zu tun ist, und das nötige Feld erscheint:
    - SunSDR und MB1: der **TCI-Port** (Standard **40001**, er muss derselbe sein wie in ExpertSDR3);
    - MB1: der TCI-Port wie oben; zusätzlich schaltet CWKey den CAT-Port für die Endstufe auf **COM1 mit 4800 Baud** ein (Port und Geschwindigkeit lassen sich in ⚙ › Verbindung ändern);
    - Flex: nichts einzugeben, CWKey findet das Gerät im Netzwerk selbst (Port 4992);
    - Icom: nichts einzugeben, CWKey findet den COM-Port des USB-Kabels selbst (Kapitel 7).
3. Klicke auf **Los geht's**.

Unten im Fenster stehen die Namen der **Unterstützer**, die CWKey fördern.

Alles, was du hier wählst, kannst du später mit der Taste **⚙** ändern. Um dieses Fenster wieder zu sehen: **⚙ › Log und Updates › Ersteinrichtung…**

### Sprache

CWKey spricht **Italienisch, Englisch, Spanisch, Französisch, Russisch und Deutsch**. Wähle in **⚙ › Station › Sprache**:

- **Automatisch**: die Systemsprache, wenn sie eine der sechs ist; sonst die im Installationsprogramm gewählte (Englisch, wenn keine).
- **Italiano**, **English**, **Español**, **Français**, **Русский** oder **Deutsch**: immer diese Sprache.

Das Handbuch gibt es in denselben sechs Sprachen.

Die neue Sprache gilt **ab dem nächsten Start** von CWKey.

### Das Unterstützungsfenster

![Unterstützungsfenster](manual/de/v07-support.png)

CWKey ist kostenlos. Nach einiger Nutzung (mehr als 5 Mal die Taste Contest, oder ein Monat) erscheint einmal das Fenster für die **freiwillige Unterstützung**: wenn dir CWKey gefällt, kannst du mit der Taste **Mit PayPal unterstützen (nach Belieben)** einen kleinen Beitrag schicken, oder es einfach schließen. Mit **Nicht mehr anzeigen** kommt es nicht wieder. Es blockiert nichts, und das ganze Programm funktioniert in jedem Fall. Es lässt sich wieder öffnen unter **⚙ › Log und Updates › Unterstützungsfenster…** (Kapitel 25).

## 4. Eine SunSDR mit ExpertSDR3 verbinden (TCI)

![Verbindungen mit einer SunSDR](manual/de/ill-schema.png)

- **ExpertSDR3 ↔ CWKey (TCI, Port 40001)**: die einzige wirklich nötige Verbindung. Sie trägt das Empfangsaudio, den IQ-Stream für den Skimmer, Frequenz, Betriebsart und Pitch. In der Gegenrichtung schickt CWKey das zu sendende CW, den Split (XIT) und die Spots fürs Panorama.
- **CWKey → Log4OM (UDP 2237)**: optional. Das Rufzeichen, das du gerade arbeitest, und die geloggten QSOs.
- **Log4OM → CWKey (telnet 7373)**: optional. DX-Cluster-Spots auf dem Wasserfall.
- **CWKey → andere Programme (telnet localhost:7300)**: optional. CWKey arbeitet als kleiner DX-Cluster mit den Stationen des Skimmers.

### Schritt 1 — TCI in ExpertSDR3 einschalten

1. Öffne in ExpertSDR3 **Options › TCI**.
2. Hake **Enable** an. Der Standard-Port ist **40001**: lass ihn so oder notiere den angezeigten.
3. Läuft CWKey auf einem anderen Rechner, notiere die IP-Adresse des PCs mit ExpertSDR3 (zum Beispiel `192.168.1.20`).

### Schritt 2 — Das Funkgerät auf CW stellen

Wähle die Betriebsart **CW** (CWU oder CWL) und ein normales CW-Filter. CWKey liest Frequenz, Betriebsart und **Pitch** selbst; der Pitch kommt aus der Mitte des Empfangsfilters.

### Schritt 3 — Das Funkgerät in CWKey wählen

Wähle im Willkommensfenster (oder in **⚙ › Verbindung**) **SunSDR mit ExpertSDR3 (TCI)**. Läuft ExpertSDR3 auf demselben PC, lass die Adresse auf `127.0.0.1`; sonst gib die IP aus Schritt 1 ein. Der Port muss zu ExpertSDR3 passen. Klicke auf **Speichern**.

### Schritt 4 — Den Punkt ansehen

Der **Punkt** oben links zeigt den Verbindungszustand:

| Punkt | Bedeutung | Was tun |
|---|---|---|
| **grün** | Funkgerät verbunden und in CW | nichts, alles gut |
| **orange** | verbunden, aber nicht in CW (oder noch wartend) | Funkgerät auf CW stellen |
| **rot** | du sendest | — |
| **grau** | nicht verbunden | TCI, Adresse und Port prüfen; bei zwei PCs auch die Firewall |

Ist es nicht verbunden, sagt ein Satz neben dem Punkt, was zu prüfen ist. **Fahre mit der Maus darüber**, um die ganze Hilfe zu sehen.

### Schritt 5 — Dekodieren und Senden ausprobieren

1. Stimme eine CW-Station ab und bringe sie auf die **blaue Linie** des Wasserfalls (Knopf von ExpertSDR3, oder Klick auf ihre Spur im Wasserfall von CWKey). Nach ein paar Sekunden erscheint der Text.
2. Stelle wenig Leistung ein oder nimm eine Dummy-Load. Tippe `TEST` in die untere Zeile und drücke **Enter**: das Funkgerät sendet und der Text läuft orange mit. **Esc** oder **Stop** halten sofort an.
3. Schalten Endstufe oder Antennenrelais zu spät, erhöhe **Verzögerung PTT → CW** in ⚙ › Verbindung (Standard 30 ms).

## 5. Eine SunSDR MB1 verbinden (TCI + CAT für die SPE-Endstufe)

Die **MB1** wird genau wie die anderen SunSDR über das **TCI** von ExpertSDR3 mit CWKey verbunden (Kapitel 4, Schritte 1–5). Zusätzlich hat CWKey einen **CAT-Port**, der ein **Kenwood**-Funkgerät an einem seriellen **COM**-Port auf der Rückseite der MB1 nachbildet. Er ist für Geräte gedacht, die Frequenz und Betriebsart über ein serielles Kabel lesen, vor allem **Endstufen** wie die **SPE Expert 1K oder 1.5K**, die so von selbst das Band wechseln, wenn du in ExpertSDR3 das Band wechselst. Die Frequenz kommt über TCI von ExpertSDR3 und CWKey gibt sie an den COM-Port weiter: kein anderes Programm nötig.

![Verbindung mit der MB1](manual/de/v07-set-mb1.png)

### Schritt 1 — Das Kabel

Verbinde einen COM-Port auf der Rückseite der MB1 mit einem **seriellen Kabel** mit der **CAT**-Buchse der Endstufe. Die Portnummer findest du unter Windows so: Rechtsklick auf **Start › Geräte-Manager › Anschlüsse (COM & LPT)**.

### Schritt 2 — Die Einstellungen in CWKey

1. Öffne **⚙ › Verbindung** und wähle bei **Funkgerätetyp** **SunSDR MB1**.
2. Unter der TCI-Verbindung erscheint der Abschnitt **Kenwood-CAT am COM-Port (Endstufe, nur MB1)**:

| Einstellung | Was sie macht | Standard |
|---|---|---|
| **CAT-Port** | hake **an (emuliert ein Kenwood-Funkgerät)** an, um den Port zu öffnen | an, wenn du im Willkommensfenster die MB1 gewählt hast |
| **COM-Port** | der Port des Kabels: COM1…COM4 und die anderen am PC gefundenen | COM1 |
| **Geschwindigkeit (Baud)** | 1200 bis 115200; immer 8 Bit, keine Parität, 1 Stoppbit (8N1), keine Flusssteuerung | 4800 |
| **Emuliertes Funkgerät** | TS-2000 (ID019), TS-480 (ID020), TS-590S (ID021) oder TS-590SG (ID023): das, welches das Gerät erwartet | TS-2000 |
| **Automatisch senden** | sendet die Sendefrequenz (Befehl `IF;`; bei Split oder XIT die von VFO B) ständig: jede halbe Sekunde und sofort bei jeder Änderung von Frequenz, Betriebsart oder Band, für Geräte, die zuhören ohne zu fragen | an |

3. Klicke auf **Speichern**: der Port öffnet sich sofort.

### Schritt 3 — Die Endstufe

Wähle im Menü der Endstufe für den angeschlossenen CAT-Port **KENWOOD** und **dieselbe Geschwindigkeit** wie in CWKey (zum Beispiel 4800). Wechsle dann in ExpertSDR3 das Band: die Endstufe muss folgen.

### Was der CAT-Port versteht

CWKey beantwortet die gängigsten Kenwood-Befehle: **FA** und **FB** (Frequenz VFO A und B), **IF** (vollständiger Status), **MD** (Betriebsart), **ID** (Modell), **TX**/**RX**, **FT**/**FR** (Sende- und Empfangs-VFO), **AI** (automatische Information), **KS** (CW-Geschwindigkeit), **KY** (CW-Text), **SM** (S-Meter) und **PS** (Einschaltzustand).

### Wenn es nicht funktioniert

- **Die Endstufe wechselt das Band nicht**: prüfe, ob der CAT-Port an ist und COM-Port und Geschwindigkeit zur Endstufe passen, die auf KENWOOD steht. Der Punkt oben muss grün sein: ohne TCI kommt keine Frequenz an.
- **Der Port öffnet sich nicht**: ein anderes Programm benutzt ihn: schließe es oder wähle einen anderen COM.
- **Die COM-Nummer ist nicht in der Liste**: prüfe im Geräte-Manager, ob Windows ihn sieht; ein USB-Seriell-Adapter erscheint mit seiner Nummer, sobald er eingesteckt ist.
- **ExpertSDR3 zeigt SDR/PC/SPK grau** (kein Audio an der MB1): das ist ein Problem des Audiotreibers des PCs, nicht von CWKey. Bei Realtek-Boards installiere den klassischen Realtek-HD-Treiber und deaktiviere das Intel-Audio des Monitors (Intel Display Audio).

## 6. Ein FlexRadio verbinden (SmartSDR)

CWKey verbindet sich mit **FlexRadio Serie 6000 und 8000** mit **SmartSDR v3 oder v4** über das Netzwerk, mit der **SmartSDR-API** (Port 4992). Alles andere in diesem Handbuch gilt auch für den Flex; hier stehen die Einrichtung und die Unterschiede. Die Abläufe wurden an einem **FLEX-8600** mit **SmartSDR v4.2** getestet.

![Wie sich CWKey mit einem FlexRadio verbindet](manual/de/ill-schema-flex.png)

### Schritt 1 — SmartSDR vorbereiten

1. Schalte das Gerät ein und öffne **SmartSDR** (oder benutze den **Maestro**). Es muss offen bleiben: CWKey arbeitet mit seinen Slices.
2. Stelle den Slice, den du benutzen willst, auf **CW**, meistens den mit **TX** (rotes TX-Schild).
3. Schalte im CW-Bereich **Break-in** ein (QSK oder Semi-Break-in): CWKey sendet mit dem **CWX** des Geräts, und ohne Break-in sendet CWX nicht.
4. Stelle in SmartSDR deinen bevorzugten **CW-Pitch** ein: CWKey liest ihn dort.

Das Programm **SmartSDR DAX** ist nicht nötig: CWKey holt Audio und IQ direkt über das Netzwerk vom Gerät. Ist SmartSDR DAX offen, kann es **DAX-Kanal 1** belegen: schließe es oder wähle in ⚙ Kanal **2**.

### Schritt 2 — CWKey in der Windows-Firewall zulassen (nötig)

Audio und IQ des Flex kommen per **UDP**. Steht das Windows-Netzwerk auf **Öffentlich**, blockiert die Firewall sie: der Punkt wird grün, aber Wasserfall und Skimmer bleiben leer.

![CWKey in der Windows-Firewall zulassen (simuliert)](manual/de/ill-firewall.png)

1. Suche **CWKey.exe**: Rechtsklick auf das CWKey-Symbol › **Dateipfad öffnen**.
2. Klicke auf **Start**, tippe **App über Windows-Firewall zulassen** und öffne es.
3. Klicke auf **Einstellungen ändern**.
4. Klicke auf **Andere App zulassen…** › **Durchsuchen…**, wähle **CWKey.exe** und klicke auf **Hinzufügen**.
5. Hake in der Liste bei **CWKey** **beide** Kästchen an: **Privat** und **Öffentlich**.
6. Klicke auf **OK** und **starte CWKey neu**.

Zeigt Windows von selbst „Einige Funktionen dieser App wurden von der Windows Defender Firewall blockiert“, hake private **und** öffentliche Netzwerke an und klicke auf **Zugriff zulassen**.

### Schritt 3 — Das Funkgerät in CWKey wählen

![Verbindung mit einem FlexRadio](manual/de/v07-set-flex.png)

Öffne **⚙ › Verbindung** und wähle bei **Funkgerätetyp** **FlexRadio (SmartSDR)**:

| Einstellung | Wofür |
|---|---|
| **Adresse des Funkgeräts** | **Leer** lassen: CWKey findet das Gerät im Heimnetz. Gib die IP nur ein, wenn das Gerät in einem anderen Netz ist oder nicht gefunden wird. |
| **Port** | **4992**, der Port der SmartSDR-API. Nicht ändern. |
| **Slice** | **Automatisch (TX-Slice)** folgt dem Slice mit TX. Oder wähle einen festen Slice von A bis H. |
| **DAX-Kanal** | Der Kanal fürs Audio. Der Skimmer nutzt DAX IQ mit derselben Nummer (1–4). Ist Kanal 1 belegt, nimm **2**. Bei **zwei Operatoren** am selben Gerät wählt jeder **seine** Nummer (siehe unten). |

Klicke auf **Speichern**.

### Schritt 4 — Den Punkt ansehen und ausprobieren

| Punkt | Mit einem Flex | Was tun |
|---|---|---|
| **grau** | Gerät nicht gefunden oder SmartSDR nicht erreichbar | SmartSDR offen? Adresse in ⚙? Firewall (Schritt 2)? |
| **orange** | verbunden, aber der Slice ist nicht in CW | Slice auf CW stellen |
| **grün** | verbunden und Slice in CW | alles gut |
| **rot** | du sendest | — |

1. Stimme eine CW-Station ab: sie erscheint im Wasserfall mit dem Text darunter.
2. Öffne den **Skimmer**: er nutzt **DAX IQ** und ist auf die **Mitte des SmartSDR-Panoramas** zentriert, nicht auf die Frequenz des Slice.
3. Versuche mit wenig Leistung zu senden: sendet er nicht, prüfe **Break-in**, den Slice mit dem **roten TX**, unter **Settings › Radio Setup › TX** ob **TX Inhibit** aus ist und der Interlock (**TX REQ**) nicht sperrt, und ob die HF-Leistung nicht auf null steht. Die Verzögerung zwischen PTT und erstem Element stellst du in SmartSDR ein: **Settings › Radio Setup › TX › TX Delay**.

### Zwei Operatoren am selben Gerät (Multi-Operator)

Seit 0.8 können zwei Operatoren **denselben Flex** benutzen, jeder mit eigenem PC, SmartSDR und CWKey (zum Beispiel eine Multi-Operator-Station mit zwei Plätzen, links und rechts), ohne dass ein CWKey dem anderen das IQ wegnimmt.

1. Öffne auf jedem PC **SmartSDR** und verbinde es mit dem Gerät: jeder Platz hat seinen Panadapter und seinen Slice.
2. Gib in SmartSDR jedem Panadapter ein **anderes DAX IQ**: zum Beispiel **1** dem linken Platz und **2** dem rechten.
3. Öffne in CWKey auf jedem PC **⚙ › Verbindung** und stelle **DAX-Kanal** auf **dieselbe Nummer** wie das DAX IQ deines Platzes (links **1**, rechts **2**). Lass **Slice: Automatisch**.
4. Klicke auf **Speichern**.

Was CWKey tut:

- es bindet sich an die SmartSDR-Station **seines eigenen PCs** (es erkennt sie am Rechnernamen), nicht an die des anderen Operators;
- mit **Slice: Automatisch** folgt es dem Slice des Panadapters, der schon **dein** DAX IQ hat;
- es **verschiebt nie** einen Panadapter, den ein anderes Programm schon empfängt: der Skimmer des anderen Operators dekodiert weiter.

Nimmt ein CWKey den falschen Kanal, prüfe, ob die beiden DAX-Nummern in ⚙ verschieden sind und zu denen der Panadapter in SmartSDR passen.

### Pile Up und Split mit dem Flex

Beim Flex ist der Split ein **echter Sende-Slice B** auf demselben Panadapter, wie wenn du in SmartSDR **SPLIT** drückst:

- **Pile Up an**: CWKey öffnet **VFO B** (Slice B, in CW, mit TX) **1 kHz über** Slice A. Dann verschiebst du ihn mit einem Klick auf die Pile-Up-Zeile oder einem Rechtsklick aufs Panorama (Kapitel 12).
- **Pile Up aus**: CWKey schließt Slice B und gesendet wird wieder auf Slice A, außer **XIT** ist an.
- **XIT**: nutzt denselben Slice B, ein paar Hz von A entfernt. Schaltest du XIT bei eingeschaltetem Pile Up aus, bleibt Slice B und geht wieder 1 kHz nach oben.

Bei SunSDR und MB1 funktioniert Pile Up wie bisher (VFO B und SPLIT von ExpertSDR3, wenn du auf die Zeile klickst).

### Was beim Flex anders ist

| Funktion | SunSDR / MB1 (ExpertSDR3) | FlexRadio (SmartSDR) |
|---|---|---|
| Verbindung | TCI, Port 40001 | SmartSDR-API, Port 4992, Gerät wird automatisch gefunden |
| Decoder-Audio | TCI-Audiostream | DAX-Stream über das Netzwerk |
| Skimmer | TCI-IQ-Stream | DAX IQ des Panoramas (48, 96 oder 192 kHz) |
| Senden | Keyer von ExpertSDR3 | **CWX** des Geräts, mit eingeschaltetem Break-in |
| Pitch | vom Empfangsfilter | vom CW-Pitch in SmartSDR |
| XIT / Split | VFO B = VFO A + Ablage, SPLIT an | **Sende-Slice B** auf demselben Panadapter |
| Pile Up an | VFO B erst beim Klick auf die Zeile | öffnet sofort **Slice B** 1 kHz höher |
| Zwei Operatoren | — | jeder mit eigenem DAX IQ |
| Verzögerung PTT → CW | in ⚙ von CWKey | in SmartSDR: TX Delay |
| Zusammengezogene Betriebszeichen | alle (`\|SK\|`, `\|KN\|`, `\|AR\|`, `\|BT\|`) | nur `\|AR\|` und `\|BT\|` |
| Spots und 599 | im Panorama von ExpertSDR3 | im Panadapter von SmartSDR |
| CAT-Port für die Endstufe | nur MB1 | nein |

## 7. Ein Icom IC-7610 oder IC-7760 verbinden (USB)

CWKey verbindet sich mit dem **IC-7610** und dem **IC-7760** über **zwei USB-Kabel**, ohne Audiokabel, virtuelle Soundkarten oder HDSDR:

- das **CI-V-Kabel** trägt Frequenz, Betriebsart, Split, CW-Geschwindigkeit und Pitch sowie die **Makros**, die das Gerät mit seinem eigenen Keyer sendet;
- das **IQ-Kabel (USB 3.0)** trägt das IQ-Signal des Geräts (1,92 MHz): daraus macht CWKey **das Decoder-Audio** und den **Skimmer** mit 48, 96 oder 192 kHz.

![Wie sich CWKey mit einem Icom IC-7610 oder IC-7760 verbindet](manual/de/ill-schema-icom.png)

### Buchsen und Kabel

| | IC-7610 | IC-7760 |
|---|---|---|
| **CI-V-Kabel** (Frequenz, Betriebsart, Makros) | Buchse **[USB 1]** hinten, USB-A-B-Kabel | Buchse **[USB B]** hinten am **Controller**, USB-A-B-Kabel |
| **IQ-Kabel** (Dekodierung und Skimmer) | Buchse **[USB 2]** hinten, **USB-3.0-Kabel** | Buchse **[USB]** hinten am **HF-Teil**, **USB-3.0-Kabel** |
| **PC-Port für IQ** | **USB 3.0** (meist blau), ohne Hub | **USB 3.0**, ohne Hub |
| **CI-V-Adresse ab Werk** | 98h | B2h |
| **Icom-Treiber** | „USB Driver“ + „IC-7610 USB I/Q Package for HDSDR“ | „USB Driver“ + „IC-7760 USB I/Q Package for HDSDR“ |

Das IQ-Kabel muss **USB 3.0** sein und in einen **USB-3.0-Port** des PCs: über USB 2.0 kommt das IQ mit 1,92 MHz nicht durch. Icom rät von **USB-Hubs** ab: nimm einen PC-Port und ein kurzes Kabel.

### Schritt 1 — Die Icom-Treiber installieren (bevor du die Kabel ansteckst)

1. Lade von der Icom-Website (Support › Downloads, dein Gerät suchen) den **USB Driver** herunter und installiere ihn: er legt den CI-V-COM-Port an.
2. Lade das **USB I/Q Package for HDSDR** für dein Gerät (**IC-7610** oder **IC-7760**) herunter und installiere es: es enthält den **FTDI-D3XX**-Treiber für die IQ-Buchse. CWKey **benutzt HDSDR nicht**: das Paket ist nur für den Treiber nötig. Verlangt das Installationsprogramm HDSDR, installiere es vorher (es ist kostenlos).
3. Stecke die Kabel **erst nach Ende der Installation** an, wie Icom es verlangt. Beim IC-7760 **schalte den Controller aus**, bevor du das USB-Kabel ansteckst oder abziehst.
4. Im **Geräte-Manager** erscheint unter **Anschlüsse (COM & LPT)** der COM-Port des Geräts (beim IC-7760 „IC-7760 Serial Port A (CI-V)“).

### Schritt 2 — Das Funkgerät vorbereiten

1. **MENU › SET › Connectors › CI-V**:
    - **CI-V USB Baud Rate** (IC-7760: **CI-V Baud Rate**): **Auto**;
    - **CI-V Address**: die Werkseinstellung lassen (**98h** IC-7610, **B2h** IC-7760). Hast du sie geändert, findet CWKey sie trotzdem;
    - **CI-V Transceive**: **ON**;
    - **CI-V USB Echo Back** (IC-7760: **CI-V USB (A) Echo Back**): **OFF**.
2. Stelle das Gerät auf **CW**.
3. Schalte **Break-in** ein: Taste **BK-IN** auf **SEMI** oder **FULL**. Ohne Break-in geht das Gerät mit den Makros nicht von selbst auf Senden.
4. Die Verzögerung zwischen PTT und erstem Element sowie der Pitch werden **im Gerät** eingestellt (BK-IN Delay, CW Pitch): CWKey liest Pitch und Keyer-Geschwindigkeit vom Gerät.

### Schritt 3 — Das Funkgerät in CWKey wählen

![⚙ › Verbindung mit einem Icom](manual/de/v08-set-icom.png)

Wähle im Willkommensfenster oder in **⚙ › Verbindung › Funkgerätetyp** **Icom IC-7610 / IC-7760 (USB)**:

| Einstellung | Wofür |
|---|---|
| **USB-Port** | Lass **Automatisch (ich suche ihn)**: CWKey probiert die COM-Ports und Geschwindigkeiten und nimmt den, an dem das Gerät antwortet. An der CI-V-Adresse erkennt es auch das Modell (98h IC-7610, B2h IC-7760). Wähle einen COM-Port nur von Hand, wenn du ihn festlegen willst. |

Klicke auf **Speichern**.

### Schritt 4 — Prüfen und ausprobieren

| Punkt | Mit einem Icom | Was tun |
|---|---|---|
| **grau** | Gerät an den COM-Ports nicht gefunden | CI-V-Kabel in der richtigen Buchse? „USB Driver“ installiert? Port von einem anderen Programm belegt? |
| **orange** | verbunden, aber das Gerät ist nicht in CW | Gerät auf CW stellen |
| **grün** | verbunden und in CW | alles gut |
| **rot** | du sendest | — |

Fahre mit der Maus über die Frequenz oben: sie zeigt das gefundene Modell und den Port, zum Beispiel „IC-7610 via CI-V COM5 115200“.

1. Stimme eine CW-Station ab: sie erscheint im Wasserfall mit dem Text darunter. **Das Decoder-Audio kommt über das IQ-Kabel**: ohne das USB-3.0-Kabel steuert CWKey das Gerät und sendet die Makros, dekodiert aber nicht.
2. Öffne den **Skimmer**: er zentriert sich auf die **Frequenz des Main-Empfängers** und deckt 48, 96 oder 192 kHz ab. Bewegst du den VFO, **bleibt das Panorama stehen** und die dekodierten Stationen bleiben in der Liste; neu zentriert wird erst, wenn der VFO das Panorama verlässt. Die letzten kHz an beiden Rändern werden nicht genutzt, weil das von 1,92 MHz heruntergerechnete Signal dort abfällt.
3. Versuche mit wenig Leistung zu senden: die Makros gehen mit dem Keyer des Geräts hinaus. Sendet es nicht, prüfe **BK-IN** (SEMI oder FULL) und die Betriebsart CW.
4. **Schließe HDSDR**, falls es offen ist: die IQ-Buchse kann nur **ein Programm zur Zeit** benutzen.

### Was beim Icom anders ist

| Funktion | SunSDR / MB1 (ExpertSDR3) | Icom IC-7610 / IC-7760 |
|---|---|---|
| Verbindung | TCI, Port 40001 | CI-V am COM-Port des USB-Kabels, automatisch gefunden |
| Decoder-Audio | TCI-Audiostream | aus dem **IQ** auf der VFO-Frequenz gewonnen |
| Skimmer | TCI-IQ-Stream | IQ mit 1,92 MHz von der USB-3.0-Buchse, auf 48/96/192 kHz reduziert |
| Senden | Keyer von ExpertSDR3 | **Keyer des Geräts** (CI-V-Text, je 30 Zeichen), mit BK-IN an |
| Pitch und Geschwindigkeit | von ExpertSDR3 | vom Gerät gelesen |
| XIT / Split | VFO B = VFO A + Ablage, SPLIT an | der **SPLIT** des Geräts; die rote Linie **B TX** liegt auf der Sendefrequenz, die das Gerät meldet |
| Verzögerung PTT → CW | in ⚙ von CWKey | im Gerät (BK-IN Delay) |
| Zusammengezogene Betriebszeichen | alle | alle (`\|SK\|`, `\|KN\|`, `\|AR\|`, `\|BT\|`) |
| Spots und 599 | im Panorama von ExpertSDR3 | nur in CWKey (das Gerät nimmt keine Spots an) |

### Windows, Linux und macOS

Die IQ-Pakete von Icom sind **für Windows**. Unter Linux und macOS läuft CI-V über den seriellen Port des USB-Kabels, das IQ braucht dagegen die Bibliothek **libftd3xx** von FTDI (ftdichip.com), im System installiert. Unter Windows ist die FTDI-Bibliothek schon in CWKey enthalten und wird benutzt, wenn das System keine hat.

**IC-7760**: es benutzt dieselbe IQ-Buchse und dieselben Befehle wie das IC-7610 (Icom „IC-7760 I/Q Output Reference Guide“); anders sind die CI-V-Adresse (B2h) und die Buchsen. CWKey wurde an echten IC-7610 und IC-7760 getestet.

## 8. Hermes Lite 2, ANAN oder Red Pitaya mit Thetis (TCI) verbinden

CWKey arbeitet auch mit **OpenHPSDR**-Funkgeräten: **Hermes Lite 2** (HL2 und HL2+), **ANAN** (Apache Labs) und **Red Pitaya** (mit HPSDR-kompatibler Firmware). CWKey steuert das Gerät nicht direkt: das macht **Thetis**, und CWKey verbindet sich mit dem **TCI-Server von Thetis**, genau wie mit ExpertSDR3. Thetis bleibt mit allem, was es kann; CWKey ergänzt Dekodierung, Skimmer, Pile Up, Contest und Makros.

> Ausprobiert an einem **Hermes Lite 2 mit Thetis**: Verbindung, Dekodierung, Skimmer und Senden. Mit ANAN, Red Pitaya oder anderen TCI-Programmen noch nicht ausprobiert: wenn etwas nicht geht, schicke die Protokolldatei (Kapitel 24).

### Was du brauchst

- **Thetis 2.10.3.13 oder neuer**. Erst ab dieser Version sendet Thetis über TCI das **Audio** (Decoder) und den **IQ-Strom** (Skimmer) und nimmt **CW-Makros** an (Senden). Ältere Versionen machen über TCI nur die Gerätesteuerung.
- Für den Hermes Lite 2 nimmt man meist die HL2-Version von Thetis (zum Beispiel die von MI0BOT): prüfe in ihren Versionshinweisen, dass sie Audio und IQ über TCI kann.
- **Nur ein Programm steuert das Funkgerät**: das OpenHPSDR-Protokoll erlaubt am HL2 nur einen „Master“, und das ist Thetis. CWKey spricht nur mit Thetis, die beiden kommen sich also nicht in die Quere.

### Schritt 1 — Den TCI-Server in Thetis einschalten

1. Öffne in Thetis **Setup** und suche den Bereich **TCI Server** (in neueren Versionen unter **Serial/Network/Midi CAT › Network**; der Name kann leicht abweichen).
2. Schalte den Server ein. Der Thetis-Port ist meist **50001**. Belegt ein anderer TCI-Server auf demselben PC die 50001 (zum Beispiel ein neues ExpertSDR3), wähle einen anderen Port, etwa 50051.
3. Hake **TCI emulate ExpertSDR3** an (bei Neuinstallationen ab Thetis 2.10.3.14 schon angehakt): dann verhält sich Thetis wie ExpertSDR3 und CWKey bekommt alles, was es erwartet.
4. Läuft CWKey auf einem anderen PC, muss der Server auf der Netzwerkadresse des PCs lauschen, nicht nur auf `127.0.0.1`.

### Schritt 2 — Das Funkgerät auf CW stellen

Wähle in Thetis **CWU** oder **CWL** und ein normales CW-Filter. CWKey nimmt den Ton aus der Mitte des Empfangsfilters, das Thetis meldet: lass **Ton vom Funkgerät** angehakt.

### Schritt 3 — Das Funkgerät in CWKey wählen

Im Begrüßungsfenster (oder in **⚙ › Verbindung**) **Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI)** wählen. Der Port springt von selbst auf **50001**; die Adresse ist `127.0.0.1`, wenn Thetis auf demselben PC läuft. **Empfänger** 1 ist RX1 von Thetis, 2 ist RX2. **Speichern** drücken. Der Punkt hat dieselben Farben wie beim SunSDR (Kapitel 4); ist keine Verbindung da, zeigt der Satz daneben beim Darüberfahren die Prüfliste für Thetis.

Alle anderen Einstellungen sind wie beim SunSDR (Kapitel 17), außer **CWKey darf die Panorama-Mitte verschieben**, das nur mit ExpertSDR3 funktioniert.

### Schritt 4 — Empfang, Skimmer und Senden ausprobieren

1. Stimme in Thetis eine CW-Station ab: Spur und Text erscheinen in CWKey.
2. Schalte den Skimmer ein: CWKey fordert bei Thetis den IQ-Strom mit der in ⚙ gewählten Breite an (48, 96 oder 192 kHz). Erscheinen Rufzeichen **gespiegelt**, hake **Invertiertes Spektrum (I und Q tauschen)** in ⚙ › Skimmer & Spots an.
3. Mit wenig Leistung oder Dummy-Load `TEST` tippen und **Enter** drücken: CWKey sendet mit den TCI-CW-Makros, die Thetis ab 2.10.3.13 annimmt. Geht nichts raus, prüfe CW (Break-in, Keyer) in Thetis.

### Meldungen im Protokoll

| Meldung | Bedeutung |
|---|---|
| „TCI: Audio kommt an (…)“ / „TCI: IQ-Strom kommt an (…)“ | Thetis sendet Audio / IQ: alles in Ordnung |
| „Thetis hat kein „ready“ gesendet: starte mit dem empfangenen Zustand“ | bei manchen Versionen normal; CWKey macht von selbst weiter |
| „Thetis meldet die IQ-Mitte (DDS) nicht: ich nutze die VFO-Frequenz“ | der Skimmer nimmt VFO A als Mitte. Mit CTUN in Thetis können die Skimmer-Frequenzen verschoben sein: Panorama zurück auf den VFO stellen |
| „TCI: kein Audio von Thetis…“ / „kein IQ-Strom…“ | Thetis ist zu alt oder „emulate ExpertSDR3“ nicht angehakt |

### Andere Programme mit TCI-Server

Für **deskHPSDR**, **piHPSDR**, **Quisk**, **AetherSDR** oder ein anderes Programm mit TCI-Server **Anderes Programm mit TCI-Server** wählen und dessen Port eintragen (oft 50001). CWKey nutzt nur Standard-TCI-Befehle; was funktioniert, hängt davon ab, was das Programm sendet. Die Protokollmeldungen oben zeigen, was ankommt.

## 9. Das CWKey-Fenster auf einen Blick

![Das Fenster mit Nummern](manual/de/v07-ann-decode.png)

| Nr. | Taste oder Bereich | Wofür |
|---|---|---|
| 1 | **Trennen / Verbinden** | Schließt oder öffnet die Verbindung zum Funkgerät, ohne CWKey zu schließen. Darunter die **LED „Verbunden“** (grün leuchtend bei verbundenem Gerät, sonst grau) und das **Funkgerätemodell**, das CWKey gefunden hat. |
| 2 | **Punkt, Frequenz und Betriebsart** | Verbindungszustand (Kapitel 4) und Frequenz von VFO A. **SPLIT** erscheint bei eingeschaltetem Split, **TX** beim Senden. |
| 3 | **XIT** mit Pfeilen **⌃ ⌄** | Kleiner Sende-Split für Pile-ups, bis ±50 Hz. Klick aufs Feld: ein/aus. Pfeile oder Mausrad: ±10 Hz. Umschalt + Mausrad: ±1 Hz. Rechtsklick: Vorzeichen wechseln. Kapitel 12. |
| 4 | **WPM, Verhältnis, S/N** | Geschwindigkeit der empfangenen Station, Strich-Punkt-Verhältnis und Signal-Rausch-Abstand in dB. Ohne Signal zeigt es den Pitch. |
| 5 | **Dekodieren / Skimmer / Macro** | Die drei Reiter des Programms. |
| 6 | **◐ 📌 © ⚙** | ◐ Transparenz des Hintergrunds; 📌 immer im Vordergrund (blau = an); © Credits und Updates; ⚙ Einstellungen. Ist eine neue Version erschienen, erscheint auch die grüne Taste **⬆**. |
| 7 | **Wasserfall** | Das Signal über die Zeit, von links (Vergangenheit) nach rechts (jetzt). Skala links in Audio-Hz. |
| 8 | **Blaue Linie (Pitch)** | Wo der Decoder hört. Klicke auf eine andere Spur: das Funkgerät holt sie hierher. |
| 9 | **Buchstaben unter den Zeichen** | Jeder Buchstabe unter den Zeichen, aus denen er entstand: weiß, wenn sicher, grau, solange DeepCW daran arbeitet. |
| 10 | **Rufzeichen rechts** | Grün die dekodierten, hellblau mit ◆ die vom DX-Cluster. |
| 11 | **DX Alert · Pile Up · Contest** | Die Tasten der drei Arbeitsweisen (Kapitel 12, 13, 14). Im Skimmer sitzen sie neben 48/96/192 kHz. |
| 12 | **☀ (Schieber)** | Wie weiß starke Signale im Wasserfall werden. |
| 13 | **Cluster · AFC · ● Rec · ✕ Löschen** | Cluster: Cluster-Spots ein/aus. AFC: automatische VFO-Nachführung. ● Rec: speichert die letzte Minute Audio. ✕ Löschen (Strg + Entf): leert die Anzeige. |
| 14 | **Dekodierter Text** | Rufzeichen aus der Datenbank sind **orange**: ein Klick kopiert sie ins Feld Rufzeichen. Doppelklick auf ein Wort: Prüfung mit cty.dat. |
| 15 | **F1 … F8** | Die Makros. Mit gedrückter Umschalttaste zeigen sie die zweite Bank. Mit Contest an werden es die Contest-Makros. |
| 16 | **Textzeile** | Tippen und **Enter** drücken, um zu senden. |
| 17 | **Rufzeichen** | Die Station, die du arbeitest. Links davon steht, ob sie **schon gearbeitet** ist („anderes Band“, „DUPE“), und die Farbe sagt dasselbe. |
| 18 | **WPM** mit Pfeilen **⌃ ⌄** | Deine Sendegeschwindigkeit: Pfeile oder Mausrad, ±1 WPM. |
| 19 | **Log QSO · Stop** | Log QSO (Strg + Enter): loggt das QSO. Stop (oder Esc): hört sofort auf zu senden. |

Den **grauen Rand** zwischen Wasserfall und Text kannst du mit der Maus ziehen, um den Wasserfall höher oder niedriger zu machen.

<div class="pb"></div>

# Teil 2 — Betriebsarten

CWKey hat zwei Hauptansichten, **Dekodieren** und **Skimmer**, und drei Arbeitsweisen, die sich mit einer Taste einschalten und zusammen nutzen lassen:

| Arbeitsweise | Taste | Wann | Farbe, wenn an |
|---|---|---|---|
| **Dekodieren** | Reiter **Dekodieren** | normale QSOs: eine Station hören und dekodieren | blauer Reiter |
| **Skimmer** | Reiter **Skimmer** | sehen, wer auf dem ganzen Band ist | blauer Reiter |
| **Pile Up** | **Pile Up** | einen DX arbeiten, der im Split hört („UP“) | **rot** |
| **Contest** | **Contest** | Contests: Enter macht alles, Contest-Makros und Nummern | **blau** |
| **DX Alert** | **DX Alert** | auf einen bestimmten DX warten und benachrichtigt werden | **gelb**, blinkt, wenn er auftaucht |

## 10. Modus Dekodieren: eine Station hören und dekodieren

Das ist die Alltagsansicht: du hörst eine Station, liest sie und antwortest.

![Modus Dekodieren](manual/de/v07-decode.png)

### Schritt für Schritt

1. Klicke oben auf den Reiter **Dekodieren**.
2. **Bringe die Station auf die blaue Linie**: dreh am Knopf des Funkgeräts oder **klicke auf ihre Spur** im Wasserfall. Das Gerät bewegt sich und legt dieses Signal auf den Pitch.
3. Nach etwa 2 Sekunden erscheint der Text unter dem Wasserfall und im Textbereich. Graue Buchstaben werden weiß, wenn DeepCW sicher ist.
4. Oben liest du die **Geschwindigkeit** der Station (WPM), das Strich-Punkt-Verhältnis und den Signal-Rausch-Abstand.
5. Das **Rufzeichen** der Station ist orange, wenn es in der Datenbank steht: **ein Klick**, und es kommt ins Feld Rufzeichen unten.
6. Antworte mit den Makros (Kapitel 15) und logge mit **Log QSO** (Kapitel 16).

### Der Wasserfall

![Der Wasserfall erklärt](manual/de/ill-cascata.png)

Der Wasserfall ist **waagerecht**: die Zeit läuft von links nach rechts, die Audiofrequenz ist senkrecht. So stehen die Buchstaben genau unter den Punkten und Strichen, aus denen sie entstanden. Seit 0.7 ist der Hintergrund sauberer und die Signale schärfer; das ist nur Grafik und ändert die Dekodierung nicht.

| Was du tust | Was passiert |
|---|---|
| **Klick auf eine Spur** | das Funkgerät geht auf dieses Signal und bringt es auf die blaue Linie |
| **Mausrad** | Laufgeschwindigkeit (oben rechts: wie viele Sekunden er zeigt) |
| **Strg + Mausrad** | Helligkeit |
| **Umschalt + Mausrad** | wie weiß starke Signale werden (wie der Schieber ☀) |
| **Unteren grauen Rand ziehen** | Wasserfall höher oder niedriger |

### Das Rufzeichen: drei Wege

Das Feld **Rufzeichen** unten ist das Herz des QSOs: die Makros nutzen es für `{CALL}`, Log QSO speichert es und Log4OM bekommt es sofort.

1. **Ein Klick auf ein oranges Rufzeichen** im Text: dieses Rufzeichen, und nur dieses, kommt ins Feld.

![Ein Klick auf ein oranges Rufzeichen](manual/de/scp-click.png)

2. **Doppelklick auf ein beliebiges Wort**: CWKey prüft es mit **cty.dat**. Ist es ein gültiges Rufzeichen, kommt es ins Feld und oben erscheint das Land mit ✓; wenn nicht (zum Beispiel „CQ“, „TEST“, „5NN“), sagt ein roter Hinweis warum.

![Gültiges Rufzeichen](manual/de/dclick-ok.png)

3. **Von Hand**: tippe es ins Feld. Der Text steht zentriert und fett.

Neben dem Feld sagt dir CWKey, ob die Station **schon in deinem Log** ist (Datei cwkey.adi): nichts, wenn sie neu ist, „**anderes Band**“, wenn du sie auf einem anderen Band gearbeitet hast, „**DUPE**“, wenn du sie auf diesem Band schon gearbeitet hast. Auch die Farbe des Rufzeichens ändert sich (Standard grün neu, gelb anderes Band, grau Dupe; änderbar in ⚙ › Anzeige).

### XIT: der kleine Split für Pile-ups

![XIT aus (oben) und an (unten)](manual/de/v07-xit.png)

1. **Klicke auf das XIT-Feld**: es geht an (blau) und das Gerät geht auf **SPLIT**. Ein weiterer Klick schaltet es aus (grau). Das Feld bleibt immer an derselben Stelle.
2. **Pfeil ⌃** oder **Mausrad nach oben** über dem Feld: +10 Hz. **Pfeil ⌄** oder **Mausrad nach unten**: −10 Hz. Das Mausrad wirkt auf dem ganzen Feld, ohne Klick.
3. **Umschalt + Mausrad**: ±1 Hz, zum Feineinstellen.
4. **Rechtsklick** aufs Feld: wechselt das Vorzeichen (+20 ↔ −20).
5. Höchstens ±50 Hz.

Mit einer SunSDR oder MB1 ist XIT ein **echter Split**: CWKey legt **VFO B** ein paar Hz neben VFO A und schaltet SPLIT von ExpertSDR3 ein. Du hörst auf A, dein Anruf geht auf B hinaus, und drehst du am Knopf, folgt B dem A. Bei einem **Flex** nutzt CWKey das **XIT des Slice**.

### Die anderen Tasten in der Zeile unter dem Wasserfall

- **Cluster**: zeigt oder verbirgt die Rufzeichen des DX-Clusters (hellblau mit ◆).
- **AFC**: automatische Nachführung. Eingeschaltet bewegt CWKey den VFO, damit das Signal auf dem Pitch bleibt. Standardmäßig aus: der Decoder folgt der Station selbst.
- **● Rec**: speichert die **letzte Minute Audio** als WAV-Datei in Dokumente › CWKey. Nützlich, um dem Entwickler ein Signal zu schicken, das schlecht dekodiert wird.
- **✕ Löschen** (Strg + Entf): löscht den Text und die Buchstaben unter dem Wasserfall.

### Frequenzwechsel

Wenn du am Knopf drehst oder das Band wechselst (mindestens 300 Hz, wenn der Knopf stillsteht), leert sich die Anzeige von selbst. Gehst du auf ein Signal, das der Skimmer schon verfolgte, beginnt die Anzeige mit dem Text, den der Skimmer dekodiert hatte. Klicks auf den Wasserfall löschen nicht. Abschaltbar in ⚙ › Dekodierung › Frequenzwechsel.

## 11. Modus Skimmer: das ganze Band auf einen Blick

Der Skimmer dekodiert **alle** CW-Signale des empfangenen Bandes, während du weiterarbeitest. Er nutzt den IQ-Stream des Geräts (48, 96 oder 192 kHz).

![Skimmer mit Nummern](manual/de/v07-ann-skimmer.png)

| Nr. | Taste oder Bereich | Wofür |
|---|---|---|
| 1 | **48 kHz · 96 kHz · 192 kHz** | Breite des Bandes, das der Skimmer überwacht. Ein Klick, und er startet mit der neuen Breite neu. Mehr Band = mehr CPU. |
| 2 | **DX Alert** | Der DX, auf den du wartest (Kapitel 14). Gelb mit dem Rufzeichen; blinkt, wenn er dekodiert wird. |
| 3 | **Pile Up** | Modus Pile Up, rot, wenn an (Kapitel 12). |
| 4 | **Contest** | Modus Contest, blau, wenn an (Kapitel 13). |
| 5 | **Statuszeile** | Wie viele Stationen gefunden wurden, die Breite und wie viele Signale mit DeepCW dekodiert werden. |
| 6 | **CQ only · New only** | CQ only: nur Stationen, die CQ oder TEST rufen. New only: nur nie gearbeitete oder auf einem anderen Band gearbeitete Rufzeichen (keine Dupes). |
| 7 | **Skimmer ON** | Schaltet den Skimmer ein und aus. Er bleibt auch in Dekodieren und Macro an. |
| 8 | **Bandpanorama** | Spektrum mit Frequenzen und Signalen. Klick: auf VFO A hören. Rechtsklick: im Split auf VFO B senden. Mausrad: Zoom. |
| 9 | **Rote (1) und orange (2) Pfeile** | Letztes und vorletztes dekodiertes „599/5NN“ (mit Pile Up an). |
| 10 | **Leerer hellblauer Pfeil „nächster?“** | Wo der DX wahrscheinlich als Nächstes hört. |
| 11 | **Pile-Up-Zeile** | Mit Pile Up an: DX, vorletzter, letzter, Richtung und nächster (Kapitel 12). |
| 12 | **Frequenz** | Frequenz jedes Signals. |
| 13 | **Rufzeichen** | Das erkannte Rufzeichen, nach deinem Log eingefärbt (grün neu, gelb anderes Band, grau Dupe). |
| 14 | **Land** | Das Länderpräfix; mit der Maus darüber der Name. |
| 15 | **CQ** | Hellblaues Schild, wenn die Station CQ oder TEST ruft. |
| 16 | **WPM** | Geschwindigkeit dieser Station. |
| 17 | **Text** | Was die Station sendet, laufend aktualisiert. |
| 18 | **F1 … F8** | Die Makros, auch aus dem Skimmer (hier die Contest-Makros, weil Contest an ist). |

### Schritt für Schritt

1. Klicke auf den Reiter **Skimmer**. Der Skimmer geht von selbst an und nach ein paar Sekunden erscheinen die Zeilen.
2. Wähle die Breite mit **48 / 96 / 192 kHz**. Bei einer SunSDR ist er auf die Frequenz des Geräts zentriert; bei einem Flex auf die Mitte des SmartSDR-Panoramas.
3. Willst du weniger Zeilen, schalte **CQ only** (nur rufende Stationen) und/oder **New only** (nur für dich neue Stationen) ein.
4. **Doppelklick auf eine Zeile**: das Gerät geht auf diese Station und CWKey wechselt zu Dekodieren, oben mit dem Text, den der Skimmer schon gelesen hatte.

![Vom Skimmer zu Dekodieren](manual/de/from-skimmer.png)

5. Der Skimmer arbeitet im Hintergrund weiter, wenn du zu Dekodieren zurückgehst. Zum Anhalten klicke auf **Skimmer ON**.

### Ausgeblendete Zeilen: Rauschen und Baken

Der Skimmer **zeigt keine** Zeilen, die fast sicher Rauschen sind: verstreute einzelne Buchstaben, nur sehr kurze Elemente (E, I, T, S…), dasselbe Stück endlos wiederholt (ein Träger: „ESIESIESI“) und seit 0.7 auch **denselben Block, identisch wiederholt, ohne Rufzeichen darin**. Das machen **automatische Baken**: sie wiederholen immer dieselbe Nachricht, und bei FSK-Baken kommt der andere Ton als zufällige Buchstaben heraus, aber immer dieselben. Ein echtes CQ, das das Rufzeichen enthält, bleibt.

### Das Bandpanorama

Das Panorama hat einen schattierten Hintergrund, eine Kurve mit leichtem Schein und ein Gitter an den Skalenstrichen. **Mausrad** über dem Panorama: hinein- und herauszoomen (der Punkt unter der Maus bleibt stehen). **Klick**: das Gerät hört dort (VFO A). **Rechtsklick**: du sendest dort im Split (VFO B; beim Flex im XIT des Slice, bis ±99 kHz).

### Spots im Panorama von ExpertSDR3 oder SmartSDR

![CWKey-Spots in ExpertSDR3 (simuliert)](manual/de/ill-panorama.png)

CWKey kann seine Ergebnisse **direkt ins Panorama des Funkgeräts** zeichnen:

- die vom Skimmer **dekodierten Rufzeichen** als Spots (standardmäßig grün);
- das **letzte 599** als „599-CALL“ (standardmäßig rot) und das **vorletzte** (orange).

Ein Klick auf den Spot in ExpertSDR3 oder SmartSDR bringt das Gerät zu dieser Station. Wo sie erscheinen und die Farben wählst du in ⚙ › Skimmer und Spots (Kapitel 17–20).

## 12. Modus Pile Up: einen DX im Split arbeiten

Bei DX-Pile-ups sendet der DX auf einer Frequenz und hört die Anrufer etwas höher („UP“), jedes Mal auf einer anderen Frequenz. CWKey hilft auf zwei Arten: mit **XIT** für einen engen Split (ein paar Hz, Kapitel 10) und mit dem Modus **Pile Up** für einen weiten Split.

![Modus Pile Up im Skimmer](manual/de/v07-skimmer-pileup.png)

### Wie es funktioniert

Der Skimmer dekodiert auch die Anrufer. Die Station, die „599“ oder „5NN“ sendet, ist die, die der DX **gerade gearbeitet hat**: dort hat der DX also gehört. Aus den letzten beiden Frequenzen errechnet CWKey, wohin der DX geht.

Seit 0.7 wird Pile Up **nur von Hand** eingeschaltet: CWKey arbeitet für dich, wenn du es willst, ohne Fehlalarme.

### Schritt für Schritt

1. Stimme den DX ab und öffne den Reiter **Skimmer**. Wähle eine Breite, die auch den Split abdeckt (48 kHz reicht fast immer).
2. Klicke auf **Pile Up**: es wird **rot** und bleibt an, bis du es wieder drückst.
3. Unter dem Panorama erscheint **eine einzige Zeile**, zum Beispiel:
    `PILE UP · vorletztes 7027.40 · letztes 7028.50 · ↑ AUFWÄRTS +1.10 kHz · nächste ≈ 7029.60`
    - **vorletztes** und **letztes**: die Frequenzen der letzten beiden 599;
    - **↑ AUFWÄRTS** oder **↓ ABWÄRTS** mit der Ablage: wohin und wie weit der DX wandert;
    - **nächste ≈**: wo er wahrscheinlich als Nächstes hört.
    Solange noch kein 599 gehört wurde, steht in der Zeile „höre: noch kein 599 dekodiert“. Setzt du den DX in **DX Alert**, erscheinen auch sein Rufzeichen und seine Frequenz am Anfang der Zeile.
4. Im Panorama: der **rote Pfeil (1)** ist das letzte 599, der **orange (2)** das vorletzte, der **leere hellblaue Pfeil „nächster?“** der wahrscheinlich nächste. Die Taste **599** neben Contest schaltet diese Funktion ein oder aus: aus heißt keine Pfeile, keine 599-Spots am Gerät und keine 599-Analyse.
5. **Klicke auf die Pile-Up-Zeile**: dein Sender (VFO B, Split) geht auf die Frequenz „nächste“. Oder **Rechtsklick aufs Panorama**, wo du willst.
6. Rufe mit **F2** (dein Rufzeichen) und beobachte den Decoder: antwortet dir der DX, siehst du dein Rufzeichen im Text.
7. Am Ende des Pile-ups klicke wieder auf **Pile Up**, um es auszuschalten, und schalte den Split aus.

**Beim Flex** öffnet das Einschalten von Pile Up sofort **VFO B** in SmartSDR (einen Sende-Slice 1 kHz höher), und das Ausschalten schließt Slice B von selbst (Kapitel 6). **Beim Icom** nutzt der Split den nicht gewählten VFO und den SPLIT des Geräts, wie bei der SunSDR.

### SPLIT-Taste und TX-Zeile (ab 1.2)

Neben **XIT** gibt es die Taste **SPLIT**. Sie leuchtet, wenn im Funkgerät Split eingeschaltet ist, auch wenn du ihn am Funkgerät eingeschaltet hast.

- **Drücken schaltet Split ein**: die Sendefrequenz (VFO B) bleibt dort, wo du sie mit Rechtsklick im Skimmer gesetzt hast, wenn sie innerhalb von 20 kHz liegt; sonst geht sie **1 kHz über** die Empfangsfrequenz.
- **Nochmal drücken schaltet Split aus**: auch XIT geht aus.
- Bei eingeschaltetem Split zeigt eine **rote Zeile** unter der Frequenz die Sendefrequenz und die Ablage, zum Beispiel `TX 14027.50 · UP 2.50` (`DOWN`, wenn du darunter sendest).
- Linksklick in Skimmer oder Wasserfall: Empfang. Rechtsklick: Senden.

![SPLIT-Taste an und TX-Zeile](manual/it/v12-split.png)

![So liest man die 599-Pfeile](manual/de/ill-pileup.png)

CWKey erkennt auch die häufigsten Muster des DX: **fest**, **aufwärts**, **abwärts**, **hin und her** (wie in diesem Beispiel).

![Der DX geht hin und her](manual/de/v07-599-pattern.png)

## 13. Modus Contest: Enter, Contest-Makros und laufende Nummern

Im Contest zählt Tempo. Mit eingeschalteter Taste **Contest** erledigt die Taste **Enter** im Rufzeichenfeld fast alles.

![Modus Contest](manual/de/v07-decode-contest.png)

### Was sich mit Contest an ändert

- Die Taste **Contest** ist blau.
- **F1–F8** und **Umschalt + F1–F8** werden zu den **Contest-Makros**, die du in **⚙ › Contest** schreibst (Kapitel 17–20). Die normalen Makros bleiben gespeichert und kommen zurück, wenn du Contest ausschaltest.
- **Enter** im Rufzeichenfeld sendet das passende Makro.
- `{NR}`, die **laufende Nummer**, wird dreistellig gesendet (001, 002…) und steigt **erst nach dem Loggen**.
- Wenn du willst, **kurze Ziffern**: 0 → T und 9 → N (007 → TT7).

### Der Ablauf mit Enter

| Lage | Du drückst Enter und CWKey sendet | Contest-Makro |
|---|---|---|
| Rufzeichenfeld **leer** | das **CQ** | F1 (Standard `CQ TEST {MYCALL} {MYCALL}`) |
| Du hast das **Rufzeichen** getippt | den **Austausch** | F2 (Standard `{CALL} 5NN {NR}`) |
| Er hat geantwortet, noch einmal Enter | **TU**, das QSO **wird von selbst geloggt** und die Nummer steigt | F3 (Standard `TU {MYCALL}`) |

### Schritt für Schritt im Contest

1. Klicke in **⚙ › Contest** auf **Auf 001 zurücksetzen**, um wieder bei 001 zu beginnen, und wähle, ob du **kurze Ziffern** nutzt.
2. Prüfe die **Contest-Makros** (änderbar, Kapitel 17–20). Klicke auf **Speichern**.
3. Klicke unter dem Wasserfall auf **Contest**: es wird blau.
4. Klicke ins Feld **Rufzeichen** und drücke **Enter**: das CQ geht hinaus.
5. Antwortet jemand, tippe sein Rufzeichen. Während du tippst, erscheint neben dem Feld (grau) ein **Vorschlag** aus deinem Log und der Datenbank und ein roter Hinweis **DUPE**, wenn du ihn auf diesem Band schon gearbeitet hast.

![Rufzeichen halb getippt: der Vorschlag](manual/de/v07-contest-partial.png)

![Station schon gearbeitet: DUPE](manual/de/v07-contest-dupe.png)

6. Drücke **Enter**: der Austausch geht hinaus (`{CALL} 5NN 007`).
7. Hat er seinen Rapport gegeben, drücke wieder **Enter**: **TU** geht hinaus, das QSO kommt ins Log (Log4OM und cwkey.adi) und die Nummer steigt auf 008. Das Feld leert sich, bereit für den Nächsten.
8. Für Wiederholungen nimm die Tasten: zum Beispiel **F6 AGN?**, **F7 NR?**, **F8 CALL?**, **Umschalt + F1 NR** (`{NR} {NR}`).
9. Am Ende des Contests schalte **Contest** aus: die normalen Makros kommen zurück.

### Contest-Makros ab Werk

| Taste | Name | Text |
|---|---|---|
| F1 | CQ | `CQ TEST {MYCALL} {MYCALL}` |
| F2 | Austausch | `{CALL} 5NN {NR}` |
| F3 | TU | `TU {MYCALL}` |
| F4 | (dein Rufzeichen) | `{MYCALL}` |
| F5 | Sein Call | `{CALL}` |
| F6 | AGN? | `AGN?` |
| F7 | NR? | `NR?` |
| F8 | CALL? | `CL?` |
| Umschalt + F1 | NR | `{NR} {NR}` |
| Umschalt + F2 | 5NN | `5NN {NR}` |
| Umschalt + F3 | QRZ? | `QRZ? {MYCALL}` |
| Umschalt + F4 | R | `R` |
| Umschalt + F5 … F8 | (frei) | belege sie, wie du willst |

## 14. DX Alert: Hinweis, wenn ein DX auftaucht

Wartest du auf eine DXpedition oder eine seltene Station? Tippe ihr Rufzeichen in **DX Alert**, und CWKey sagt dir Bescheid, sobald es sie dekodiert, **irgendwo im Skimmer-Panorama**.

![DX Alert: das gesuchte Rufzeichen](manual/de/v07-dxalert.png)

### Schritt für Schritt

1. Klicke auf **DX Alert** (unter dem Wasserfall oder im Skimmer neben 48/96/192 kHz).
2. Ein kleines Fenster öffnet sich: tippe das Rufzeichen des DX (zum Beispiel `9A44A`) und klicke auf **OK**.
3. Die Taste wird **gelb** und zeigt **DX Alert 9A44A**.
4. Achte darauf, dass der Skimmer an ist (**Skimmer ON**): der Skimmer sucht den DX auf dem Band.
5. **Wenn CWKey den DX** zum ersten Mal dekodiert, irgendwo im Panorama:
    - **blinkt die Taste DX Alert** gelb;
    - im Skimmer **blinkt sein Rufzeichen** rot und weiß in der **Rufzeichenspalte** (der dekodierte Text blinkt nicht).
6. **Doppelklick auf seine Zeile**: das Gerät geht auf den DX und wechselt zu Dekodieren.
7. Schaltest du auch **Pile Up** ein, zeigt die Pile-Up-Zeile den DX und seine Frequenz, und die eigenen 599 des DX zählen nicht als Anrufer.
8. Um den DX zu wechseln, klicke wieder auf **DX Alert** und tippe ein anderes Rufzeichen. Zum Ausschalten lösche das Rufzeichen und klicke auf **OK**: die Taste wird wieder grau.

Das Blinken dauert an, solange der DX zu hören ist; wird er zwei Minuten lang nicht dekodiert, hört es auf und die Taste bleibt ruhig gelb.

![Das Rufzeichen des DX blinkt in der Spalte](manual/de/v07-skimmer-pileup-b.png)

## 15. Senden und Makros

Unten sind die Tasten **F1–F8**, die Textzeile, das Feld **Rufzeichen**, die Geschwindigkeit **WPM**, **Log QSO** und **Stop**.

- **Textzeile**: tippen und **Enter** drücken, um zu senden.
- **Geschwindigkeit**: Pfeile **⌃ ⌄** über und unter der Zahl oder das **Mausrad** über dem WPM-Feld: ±1 WPM pro Klick oder Raste.
- **Esc** oder **Stop**: hört sofort auf zu senden.
- **F1…F8**: erste Bank. **Umschalt + F1…F8**: zweite Bank. Bei gedrückter Umschalttaste zeigen die Tasten die Namen der zweiten Bank.
- Der gesendete Text läuft **orange** unter dem empfangenen Text, im Takt dessen, was hinausgeht. Rechtsklick auf die orange Zeile löscht sie.

### Normale Makros ab Werk

| Taste | Name | Text |
|---|---|---|
| F1 | CQ | `CQ CQ DE {MYCALL} {MYCALL} K` |
| F2 | (dein Rufzeichen) | `{MYCALL}` |
| F3 | 599 | `599 TU` |
| F4 | 73 | `TU 73 \|SK\|` |
| F5 | Antwort | `{CALL} DE {MYCALL} {MYCALL} K` |
| F6 | Rapport | `{CALL} DE {MYCALL} TNX FER CALL UR RST {RST} {RST} = OP {NAME} = HW? {CALL} DE {MYCALL} K` |
| F7 | AGN? | `AGN?` |
| F8 | QRZ? | `QRZ? DE {MYCALL} K` |
| Umschalt + F1 | TEST | `TEST {MYCALL} {MYCALL}` |
| Umschalt + F2 | Austausch | `{CALL} 5NN {NR}` |
| Umschalt + F3 | TU | `TU` |
| Umschalt + F4 | R | `R` |
| Umschalt + F5 | NR? | `NR?` |
| Umschalt + F6 | CALL? | `CL?` |
| Umschalt + F7 | QRL? | `QRL?` |
| Umschalt + F8 | Name/QTH | `{CALL} DE {MYCALL} = NAME {NAME} = HW? {CALL} DE {MYCALL} KN` |

### Die normalen Makros bearbeiten

![Reiter Macro](manual/de/v07-macro.png)

1. Klicke auf den Reiter **Macro**.
2. Jede Zeile hat den **Namen** (was auf der Taste steht) und den zu sendenden **Text**. Im Text siehst du die echten Wörter: dein Rufzeichen statt `{MYCALL}`, „RUFZEICHEN“ statt `{CALL}`, „NUMMER“ statt `{NR}`.
3. Halte die **Umschalttaste**, um die zweite Bank zu sehen und zu bearbeiten.

![Reiter Macro, zweite Bank](manual/de/v07-macro-shift.png)

4. Klicke auf **Speichern**, um die Änderungen zu behalten, oder auf **Abbrechen**, um alles zu lassen, wie es war. In beiden Fällen kehrst du zur vorherigen Ansicht zurück.

Die Contest-Makros bearbeitest du dagegen in **⚙ › Contest** (Kapitel 17–20).

### Was du in Makros schreiben kannst

| Schreibe | Wird zu |
|---|---|
| `{MYCALL}` | dein Rufzeichen |
| `{CALL}` | das Rufzeichen im Feld unten |
| `{RST}` | der Rapport (meist 599) |
| `{NR}` | die dreistellige laufende Nummer (mit kurzen Ziffern, wenn an; nur mit Contest an) |
| `{NAME}` | dein Name |
| `\|SK\|` `\|KN\|` `\|AR\|` `\|BT\|` | Betriebszeichen mit zusammengezogenen Buchstaben (beim Flex nur AR und BT) |
| `>` | ab dieser Stelle **+2 WPM** |
| `<` | ab dieser Stelle **−2 WPM** |

![Geschwindigkeit mit > und <](manual/de/ill-speed.png)

Mit `>` und `<` beschleunigst oder bremst du einen Teil eines Makros; am Ende kehrt die Geschwindigkeit zur Grundgeschwindigkeit zurück. Beispiel: `5NN >TU<` sendet „5NN“ in normalem Tempo und „TU“ 2 WPM schneller.

### Ein normales QSO Schritt für Schritt

1. **Höre die Station**: bringe sie auf die blaue Linie (Klick auf ihre Spur oder Doppelklick im Skimmer).
2. **Hole das Rufzeichen**: ein Klick auf das orange Rufzeichen (oder Doppelklick auf das Wort).
3. **Antworte** mit **F5** (Antwort). Bei einem Pile-up schalte vorher **XIT** ein.
4. **Gib den Rapport** mit **F6** (Rapport) oder, bei einem schnellen QSO, mit **F3** (599 TU).
5. **Logge** mit **Strg + Enter** (Log QSO) und klicke auf **Log**.
6. **Verabschiede dich** mit **F4** (TU 73 SK).

## 16. Log QSO, Log4OM und DX-Cluster

### Log QSO

**Log QSO** (oder **Strg + Enter**) öffnet das QSO-Fenster mit Rufzeichen, Frequenz, Rapporten, Name und Zeiten. Prüfe und klicke auf **Log**: das QSO geht an Log4OM (wenn eingeschaltet) und wird immer an die Datei **Dokumente › CWKey › cwkey.adi** angehängt, die jedes Logprogramm importieren kann. Im Modus Contest wird das QSO mit dem dritten Enter von selbst geloggt.

![Log QSO](manual/de/logqso.png)

### Log4OM

CWKey spricht mit Log4OM über dasselbe UDP-Protokoll wie **WSJT-X und JTDX**.

1. Öffne in Log4OM **Settings › Program Configuration › Software Integration › Connections**.
2. Füge (falls nicht vorhanden) eine **UDP inbound**-Verbindung vom Typ **JT_MESSAGE** auf Port **2237** hinzu, aktiviere sie und speichere.
3. Lass in CWKey › ⚙ › Log und Updates **UDP-Versand** an, Format „wie WSJT-X/JTDX“, Adresse `127.0.0.1`, Port `2237`.

Das Rufzeichen, das du tippst oder anklickst, erscheint auch in Log4OM, das die Station nachschlägt. Mit einem anderen Logprogramm wähle das Format „reiner ADIF-Text“ oder importiere die .adi-Datei.

### DX-Cluster auf dem Wasserfall

CWKey zeigt die Rufzeichen des **DX-Clusters** auf dem Wasserfall und auch im Skimmer-Panorama, hellblau mit ◆:

- **Mit Log4OM**: schalte in den Cluster-Einstellungen von Log4OM den internen **Cluster server** ein und trage seinen Port in ⚙ › Skimmer und Spots › DX-Cluster ein (Standard 7373, Adresse `127.0.0.1`).
- **Mit einem Cluster im Netz**: trage Adresse und Telnet-Port des Knotens ein; das Login ist dein Rufzeichen.

Die Taste **Cluster** unter dem Wasserfall schaltet die Spots ein und aus; sie gelten 20 Minuten. In der Gegenrichtung ist CWKey ein kleiner Cluster: Log4OM und andere Programme können sich mit `telnet://localhost:7300` verbinden und die Stationen des Skimmers empfangen.

<div class="pb"></div>


# Teil 3 — Einstellungen, Funkgerät für Funkgerät

Die Taste **⚙** oben rechts öffnet die Einstellungen. Sie sind in **sieben Reiter** aufgeteilt, in dieser Reihenfolge: Station, Verbindung, Anzeige, Dekodierung, Skimmer und Spots, Contest, Log und Updates. Das Fenster ist für den größten Reiter bemessen und scrollt nicht. Unten sind **Speichern** (behält die Änderungen) und **Abbrechen** (lässt alles wie es war). Farben erscheinen sofort, während du sie wählst; Abbrechen stellt sie zurück.

**Jedes Kapitel dieses Teils gilt für ein Funkgerät** und enthält alle Einstellungen, Reiter für Reiter, so wie sie für dieses Gerät gelten: lies nur das Kapitel für deins.

## 17. Einstellungen für SunSDR mit ExpertSDR3 (TCI)

Alle Einstellungen in ⚙ mit einer SunSDR (SunSDR2 DX, PRO, QRP), verbunden über TCI von ExpertSDR3 (Kapitel 4).

### Station

![⚙ › Station](manual/de/v07-set-station.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Lingua / Language / Idioma** | Automatisch (Sprache des Installationsprogramms oder des Systems), Italiano, English, Español, Français, Русский oder Deutsch. Gilt ab dem nächsten Start. | Automatisch |
| **Mein Rufzeichen** | Dein Rufzeichen: in Makros für `{MYCALL}`, im Log und beim Cluster-Login. | — |
| **Meine Zonen (CQ, ITU)** | Aus dem Rufzeichen ermittelt; ändere sie nur, wenn du in einer anderen Zone als dein Präfix bist. | aus dem Rufzeichen |
| **Mein Name** | In Makros für `{NAME}`. | — |
| **Rapport** | In Makros für `{RST}`. | 599 |

### Verbindung

![⚙ › Verbindung (SunSDR)](manual/de/v07-set-radio.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Funkgerätetyp** | SunSDR mit ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) oder Icom IC-7610 / IC-7760 (USB). Die Zeilen darunter wechseln mit dem Funkgerät. | SunSDR |
| **Adresse** | Wo ExpertSDR3 läuft: `127.0.0.1` auf demselben PC, sonst seine IP. | 127.0.0.1 |
| **Port** | Der TCI-Port, derselbe wie in ExpertSDR3 › Options › TCI. | 40001 |
| **Empfänger (TRX)** | Welcher ExpertSDR3-Empfänger benutzt wird, gezählt wie in ExpertSDR3 (1 = der erste, 2 = der zweite). | 1 |
| **Verzögerung PTT → CW (ms)** | Wartezeit zwischen dem Umschalten auf Senden und dem ersten Element, für Endstufen- und Antennenrelais. | 30 |

### Anzeige

![⚙ › Anzeige](manual/de/v07-set-look.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Helligkeit des Wasserfalls** | Wie hell der Wasserfall ist. Auch Strg + Mausrad auf dem Wasserfall. | 50 |
| **Weiß starker Signale** | Nach links bleiben sehr starke Signale grün und blenden nicht. Auch Umschalt + Mausrad oder der Regler ☀. | 40 |
| **Zoom der Oberfläche** | Vergrößert das ganze Fenster: Automatisch, 100 %…250 %. Auch Strg + „+“, Strg + „−“, Strg + 0. | Automatisch |
| **Schriftart** | Schrift des dekodierten Textes, der Skimmer-Liste, der Makrotasten und der Sendezeile. Eine nichtproportionale Schrift hält die Spalten ausgerichtet. | monospace |
| **Größe Dekodierung** | Größe des dekodierten Textes (8–48). | 15 |
| **Größe Skimmer** | Größe der Skimmer-Liste (8–36). | 12 |
| **Größe Makrotasten** | Größe der Beschriftung auf F1–F8 (8–28). | 11 |
| **Textfarbe** | Dekodierter Text und Skimmer-Liste: Weiß, Grün, Gelb, Bernstein und mehr. Orange Rufzeichen bleiben orange. | Weiß |
| **Hintergrundfarbe** | Der Fensterhintergrund: Schwarz, Anthrazit, Dunkelgrau, Schiefergrau, Mittelgrau, Mitternachtsblau, Dunkelblau, Marineblau, Petrol, Dunkelgrün, Waldgrün, Dunkelviolett, Dunkles Bordeaux, Dunkelbraun. Die Transparenz ◐ gilt für diese Farbe. | Schwarz |
| **Großer Text** | Ein Häkchen für alle, die schlecht sehen: größere, fette Buchstaben und Rufzeichen, höherer Wasserfall, Text mindestens 22 und Skimmer mindestens 16. | aus |
| **Farben aus meinem Log** | Färbt Rufzeichen nach deiner Datei cwkey.adi (beim Start einmal gelesen; jedes geloggte QSO kommt sofort dazu). | an |
| **Nie gearbeitet** | Farbe neuer Rufzeichen. | Grün |
| **Auf anderem Band gearbeitet** | Farbe von Rufzeichen, die schon auf einem anderen Band gearbeitet wurden. | Gelb |
| **Dupe (dieses Band)** | Farbe von Rufzeichen, die auf diesem Band schon gearbeitet wurden. | Grau |

**Farben erscheinen sofort**: wählst du eine Farbe, übernimmt das Hauptfenster sie sofort, so siehst du, ob sie dir gefällt. **Speichern** behält sie, **Abbrechen** (oder das Schließen des Fensters) stellt die vorige wieder her.

![Großer Text](manual/de/v07-bigtext.png)

### Dekodierung

![⚙ › Dekodierung](manual/de/v07-set-decode.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Engine** | Angehakt = **DeepCW** (neuronales Netz, viel weniger Fehler, etwa 2 s Verzögerung). Nicht angehakt = **klassisch** (sofort, weniger robust). | DeepCW |
| **Tonhöhe vom Funkgerät** | Liest die Tonhöhe aus dem Empfangsfilter von ExpertSDR3 oder dem CW-Pitch von SmartSDR. Eingeschaltet lassen. | an |
| **CW-Tonhöhe (Hz)** | Die Tonhöhe, wenn „Tonhöhe vom Funkgerät“ aus ist (200–1500). | 600 |
| **Automatisch einrasten** | Der Decoder folgt der Station auch einige zehn Hz daneben. Eingeschaltet lassen. | an |
| **Schwelle (klassisch)** | Nur klassische Engine: Empfindlichkeit (0,25–0,75). | 0,45 |
| **Automatisch zentrieren (AFC)** | Verschiebt den VFO, damit das Signal auf der Tonhöhe bleibt. Aus: der Decoder folgt von selbst. Auch mit der Taste AFC. | aus |
| **Feste RX-Geschwindigkeit (klassisch)** | Nur klassisch; 0 = automatisch. | 0 |
| **Frequenzwechsel** | Leert den Bildschirm, wenn du am Knopf drehst oder das Band wechselst (mindestens 300 Hz). | an |
| **Rufzeichen-Datenbank** | Die zu nutzende Datei MASTER.SCP, MASTER.DTA oder SCP.DB. Leer = die in CWKey enthaltene. Mit der Datenbank werden bekannte Rufzeichen orange, und der Skimmer korrigiert Rufzeichen mit einem Punkt oder Strich daneben. | leer |

### Skimmer und Spots

![⚙ › Skimmer und Spots](manual/de/v07-set-skim.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Bandbreite** | 48, 96 oder 192 kHz. Wie die Tasten im Skimmer. | 48 kHz |
| **Erkennungsschwelle (dB)** | Wie weit ein Signal aus dem Rauschen ragen muss, um dekodiert zu werden (4–20). Höher = weniger schwache Signale, weniger CPU. | 5 |
| **Signale mit DeepCW** | Wie viele der stärksten Signale mit dem neuronalen Netz dekodiert werden (jedes etwa 0,6 % eines Kerns). | 48 |
| **Invertiertes Spektrum** | Vertauscht I und Q, falls das Spektrum verkehrt herum ankommt. | aus |
| **ExpertSDR3-Mitte** | „CWKey darf die Panoramamitte verschieben“: auf dem Skimmer-Streifen erscheint eine Hand, und Ziehen verschiebt die Mitte von ExpertSDR3, zum Beispiel damit der 48-kHz-Skimmer bei 14.000 beginnt. Der VFO ändert sich nicht; ein Klick ohne Ziehen stimmt wie immer ab. | aus |
| **Dekodierte Rufzeichen** | Wo die Rufzeichen erscheinen: nur in CWKey, nur in ExpertSDR3/SmartSDR oder in beiden. | beide |
| **Letztes und vorletztes 599** | Wo die 599-Pfeile erscheinen: nur in CWKey, nur im Funkgerät oder in beiden. | beide |
| **Spotfarbe in ExpertSDR3 / SmartSDR** | Farbe der Rufzeichen im Panorama des Funkgeräts. Schrift und Größe bestimmt das Programm des Funkgeräts. | Grün |
| **Farbe letztes 599** / **Farbe vorletztes 599** | Farben der beiden 599 im Panorama des Funkgeräts. | Rot / Orange |
| **Spots an Logprogramme** | Der kleine DX-Cluster von CWKey, Telnet-Server auf localhost. | an |
| **Telnet-Port** | Der Port dieses Servers. | 7300 |
| **Cluster** | Zeigt die DX-Cluster-Spots auf dem Wasserfall (auch mit der Taste Cluster). | aus |
| **Adresse** (Cluster) | `127.0.0.1` = Log4OM auf diesem PC, oder die Adresse eines DX-Cluster-Knotens. | 127.0.0.1 |
| **Telnet-Port** (Cluster) | Der Cluster-Port (Log4OM: der Port seines Cluster-Servers). | 7373 |

Der Skimmer **blendet Rauschzeilen von selbst aus**: wird QRM als zufällige Buchstaben gelesen (viele `*` und `<HH>`, oder fast nur E, I, T, S, H, N, 5), erscheint die Zeile nicht, so stehen in der Liste nur echte Stationen.

### Contest

![⚙ › Contest](manual/de/v07-set-contest.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Laufende Nummer** | Die nächste mit `{NR}` gesendete Nummer, dreistellig (001…; nach 999 wird sie 1000). Steigt um eins bei jedem QSO, das mit Contest an geloggt wird. | 1 |
| **Neuer Contest** | Die Taste **Auf 001 zurücksetzen** setzt die Nummer auf 001 zurück. | — |
| **Kurze Ziffern** | In der Nummer 0 → T und 9 → N (007 → TT7). Nur für `{NR}` mit Contest an. 599 wird nur 5NN, wenn du es im Makro so schreibst. | an |
| **Contest-Makros** | Zwei Spalten: links **F1–F8**, rechts **Umschalt + F1–F8** (⇧). Für jede Taste Name und Text. Mit der Taste Contest an ersetzen sie die normalen Makros. | siehe Kapitel 13 |
| **Zur Nachricht hinzufügen** | Die Tasten **+ Rufzeichen der Gegenstation** und **+ laufende Nummer** fügen „CALL“ oder „SERIAL“ dort ein, wo du schreibst. | — |

Unter den Makros steht eine Erinnerung an den Ablauf: **Enter mit Contest an: F1 CQ, dann F2 Austausch, dann F3 TU und das QSO loggen.** Drücke **Speichern**, um die Makros zu behalten.

### Log und Updates

![⚙ › Log und Updates](manual/de/v07-set-log.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **UDP-Versand** | Schickt das QSO an das Logprogramm (Log4OM). | an |
| **Format** | Wie WSJT-X/JTDX (Logged ADIF), wie WSJT-X (QSO Logged) oder reiner ADIF-Text. | WSJT-X/JTDX |
| **Adresse** | Wo das Logprogramm läuft. | 127.0.0.1 |
| **UDP-Port** | Der Port der Log4OM-Verbindung. | 2237 |
| **ADIF-Datei** | Die Datei, an die jedes QSO angehängt wird. Leer = Dokumente › CWKey › cwkey.adi. | leer |
| **Updates** | Prüft beim Start und alle 2 Stunden auf GitHub, ob es eine neue Version gibt. | an |
| **Protokoll für den Entwickler** | **Protokollordner öffnen** öffnet den Ordner mit den Protokolldateien; **Bericht kopieren** kopiert Version, System, Funkgerät und die letzten Protokollzeilen in die Zwischenablage (Kapitel 24). | — |
| **Wieder anzeigen** | **Ersteinrichtung…** öffnet das Willkommensfenster erneut; **Unterstützungsfenster…** öffnet das Unterstützungsfenster erneut. | — |

<div class="pb"></div>

## 18. Einstellungen für SunSDR MB1

Alle Einstellungen in ⚙ mit der SunSDR MB1: TCI von ExpertSDR3 wie bei den anderen SunSDR, dazu der CAT-Port für die Endstufe (Kapitel 5).

### Station

![⚙ › Station](manual/de/v07-set-station.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Lingua / Language / Idioma** | Automatisch (Sprache des Installationsprogramms oder des Systems), Italiano, English, Español, Français, Русский oder Deutsch. Gilt ab dem nächsten Start. | Automatisch |
| **Mein Rufzeichen** | Dein Rufzeichen: in Makros für `{MYCALL}`, im Log und beim Cluster-Login. | — |
| **Meine Zonen (CQ, ITU)** | Aus dem Rufzeichen ermittelt; ändere sie nur, wenn du in einer anderen Zone als dein Präfix bist. | aus dem Rufzeichen |
| **Mein Name** | In Makros für `{NAME}`. | — |
| **Rapport** | In Makros für `{RST}`. | 599 |

### Verbindung

![⚙ › Verbindung (SunSDR MB1)](manual/de/v07-set-mb1.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Funkgerätetyp** | SunSDR mit ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) oder Icom IC-7610 / IC-7760 (USB). Die Zeilen darunter wechseln mit dem Funkgerät. | SunSDR |
| **Adresse** | Wo ExpertSDR3 läuft: `127.0.0.1` auf demselben PC, sonst seine IP. | 127.0.0.1 |
| **Port** | Der TCI-Port, derselbe wie in ExpertSDR3 › Options › TCI. | 40001 |
| **Empfänger (TRX)** | Welcher ExpertSDR3-Empfänger benutzt wird, gezählt wie in ExpertSDR3 (1 = der erste, 2 = der zweite). | 1 |
| **CAT-Port** | Schaltet den Kenwood-CAT-Port für die Endstufe ein. | an, wenn MB1 im Willkommensfenster gewählt |
| **COM-Port** | Der serielle Port des Kabels zur Endstufe. | COM1 |
| **Geschwindigkeit (Baud)** | 1200…115200, 8N1, ohne Flusskontrolle. Wie an der Endstufe. | 4800 |
| **Emuliertes Funkgerät** | TS-2000, TS-480, TS-590S oder TS-590SG. | TS-2000 |
| **Automatisch senden** | Sendet die Sendefrequenz ständig (jede halbe Sekunde und sofort bei jeder Änderung), ohne auf eine Anfrage zu warten. | an |
| **Verzögerung PTT → CW (ms)** | Wartezeit zwischen dem Umschalten auf Senden und dem ersten Element, für Endstufen- und Antennenrelais. | 30 |

### Anzeige

![⚙ › Anzeige](manual/de/v07-set-look.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Helligkeit des Wasserfalls** | Wie hell der Wasserfall ist. Auch Strg + Mausrad auf dem Wasserfall. | 50 |
| **Weiß starker Signale** | Nach links bleiben sehr starke Signale grün und blenden nicht. Auch Umschalt + Mausrad oder der Regler ☀. | 40 |
| **Zoom der Oberfläche** | Vergrößert das ganze Fenster: Automatisch, 100 %…250 %. Auch Strg + „+“, Strg + „−“, Strg + 0. | Automatisch |
| **Schriftart** | Schrift des dekodierten Textes, der Skimmer-Liste, der Makrotasten und der Sendezeile. Eine nichtproportionale Schrift hält die Spalten ausgerichtet. | monospace |
| **Größe Dekodierung** | Größe des dekodierten Textes (8–48). | 15 |
| **Größe Skimmer** | Größe der Skimmer-Liste (8–36). | 12 |
| **Größe Makrotasten** | Größe der Beschriftung auf F1–F8 (8–28). | 11 |
| **Textfarbe** | Dekodierter Text und Skimmer-Liste: Weiß, Grün, Gelb, Bernstein und mehr. Orange Rufzeichen bleiben orange. | Weiß |
| **Hintergrundfarbe** | Der Fensterhintergrund: Schwarz, Anthrazit, Dunkelgrau, Schiefergrau, Mittelgrau, Mitternachtsblau, Dunkelblau, Marineblau, Petrol, Dunkelgrün, Waldgrün, Dunkelviolett, Dunkles Bordeaux, Dunkelbraun. Die Transparenz ◐ gilt für diese Farbe. | Schwarz |
| **Großer Text** | Ein Häkchen für alle, die schlecht sehen: größere, fette Buchstaben und Rufzeichen, höherer Wasserfall, Text mindestens 22 und Skimmer mindestens 16. | aus |
| **Farben aus meinem Log** | Färbt Rufzeichen nach deiner Datei cwkey.adi (beim Start einmal gelesen; jedes geloggte QSO kommt sofort dazu). | an |
| **Nie gearbeitet** | Farbe neuer Rufzeichen. | Grün |
| **Auf anderem Band gearbeitet** | Farbe von Rufzeichen, die schon auf einem anderen Band gearbeitet wurden. | Gelb |
| **Dupe (dieses Band)** | Farbe von Rufzeichen, die auf diesem Band schon gearbeitet wurden. | Grau |

**Farben erscheinen sofort**: wählst du eine Farbe, übernimmt das Hauptfenster sie sofort, so siehst du, ob sie dir gefällt. **Speichern** behält sie, **Abbrechen** (oder das Schließen des Fensters) stellt die vorige wieder her.

![Großer Text](manual/de/v07-bigtext.png)

### Dekodierung

![⚙ › Dekodierung](manual/de/v07-set-decode.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Engine** | Angehakt = **DeepCW** (neuronales Netz, viel weniger Fehler, etwa 2 s Verzögerung). Nicht angehakt = **klassisch** (sofort, weniger robust). | DeepCW |
| **Tonhöhe vom Funkgerät** | Liest die Tonhöhe aus dem Empfangsfilter von ExpertSDR3 oder dem CW-Pitch von SmartSDR. Eingeschaltet lassen. | an |
| **CW-Tonhöhe (Hz)** | Die Tonhöhe, wenn „Tonhöhe vom Funkgerät“ aus ist (200–1500). | 600 |
| **Automatisch einrasten** | Der Decoder folgt der Station auch einige zehn Hz daneben. Eingeschaltet lassen. | an |
| **Schwelle (klassisch)** | Nur klassische Engine: Empfindlichkeit (0,25–0,75). | 0,45 |
| **Automatisch zentrieren (AFC)** | Verschiebt den VFO, damit das Signal auf der Tonhöhe bleibt. Aus: der Decoder folgt von selbst. Auch mit der Taste AFC. | aus |
| **Feste RX-Geschwindigkeit (klassisch)** | Nur klassisch; 0 = automatisch. | 0 |
| **Frequenzwechsel** | Leert den Bildschirm, wenn du am Knopf drehst oder das Band wechselst (mindestens 300 Hz). | an |
| **Rufzeichen-Datenbank** | Die zu nutzende Datei MASTER.SCP, MASTER.DTA oder SCP.DB. Leer = die in CWKey enthaltene. Mit der Datenbank werden bekannte Rufzeichen orange, und der Skimmer korrigiert Rufzeichen mit einem Punkt oder Strich daneben. | leer |

### Skimmer und Spots

![⚙ › Skimmer und Spots](manual/de/v07-set-skim.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Bandbreite** | 48, 96 oder 192 kHz. Wie die Tasten im Skimmer. | 48 kHz |
| **Erkennungsschwelle (dB)** | Wie weit ein Signal aus dem Rauschen ragen muss, um dekodiert zu werden (4–20). Höher = weniger schwache Signale, weniger CPU. | 5 |
| **Signale mit DeepCW** | Wie viele der stärksten Signale mit dem neuronalen Netz dekodiert werden (jedes etwa 0,6 % eines Kerns). | 48 |
| **Invertiertes Spektrum** | Vertauscht I und Q, falls das Spektrum verkehrt herum ankommt. | aus |
| **ExpertSDR3-Mitte** | „CWKey darf die Panoramamitte verschieben“: auf dem Skimmer-Streifen erscheint eine Hand, und Ziehen verschiebt die Mitte von ExpertSDR3, zum Beispiel damit der 48-kHz-Skimmer bei 14.000 beginnt. Der VFO ändert sich nicht; ein Klick ohne Ziehen stimmt wie immer ab. | aus |
| **Dekodierte Rufzeichen** | Wo die Rufzeichen erscheinen: nur in CWKey, nur in ExpertSDR3/SmartSDR oder in beiden. | beide |
| **Letztes und vorletztes 599** | Wo die 599-Pfeile erscheinen: nur in CWKey, nur im Funkgerät oder in beiden. | beide |
| **Spotfarbe in ExpertSDR3 / SmartSDR** | Farbe der Rufzeichen im Panorama des Funkgeräts. Schrift und Größe bestimmt das Programm des Funkgeräts. | Grün |
| **Farbe letztes 599** / **Farbe vorletztes 599** | Farben der beiden 599 im Panorama des Funkgeräts. | Rot / Orange |
| **Spots an Logprogramme** | Der kleine DX-Cluster von CWKey, Telnet-Server auf localhost. | an |
| **Telnet-Port** | Der Port dieses Servers. | 7300 |
| **Cluster** | Zeigt die DX-Cluster-Spots auf dem Wasserfall (auch mit der Taste Cluster). | aus |
| **Adresse** (Cluster) | `127.0.0.1` = Log4OM auf diesem PC, oder die Adresse eines DX-Cluster-Knotens. | 127.0.0.1 |
| **Telnet-Port** (Cluster) | Der Cluster-Port (Log4OM: der Port seines Cluster-Servers). | 7373 |

Der Skimmer **blendet Rauschzeilen von selbst aus**: wird QRM als zufällige Buchstaben gelesen (viele `*` und `<HH>`, oder fast nur E, I, T, S, H, N, 5), erscheint die Zeile nicht, so stehen in der Liste nur echte Stationen.

### Contest

![⚙ › Contest](manual/de/v07-set-contest.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Laufende Nummer** | Die nächste mit `{NR}` gesendete Nummer, dreistellig (001…; nach 999 wird sie 1000). Steigt um eins bei jedem QSO, das mit Contest an geloggt wird. | 1 |
| **Neuer Contest** | Die Taste **Auf 001 zurücksetzen** setzt die Nummer auf 001 zurück. | — |
| **Kurze Ziffern** | In der Nummer 0 → T und 9 → N (007 → TT7). Nur für `{NR}` mit Contest an. 599 wird nur 5NN, wenn du es im Makro so schreibst. | an |
| **Contest-Makros** | Zwei Spalten: links **F1–F8**, rechts **Umschalt + F1–F8** (⇧). Für jede Taste Name und Text. Mit der Taste Contest an ersetzen sie die normalen Makros. | siehe Kapitel 13 |
| **Zur Nachricht hinzufügen** | Die Tasten **+ Rufzeichen der Gegenstation** und **+ laufende Nummer** fügen „CALL“ oder „SERIAL“ dort ein, wo du schreibst. | — |

Unter den Makros steht eine Erinnerung an den Ablauf: **Enter mit Contest an: F1 CQ, dann F2 Austausch, dann F3 TU und das QSO loggen.** Drücke **Speichern**, um die Makros zu behalten.

### Log und Updates

![⚙ › Log und Updates](manual/de/v07-set-log.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **UDP-Versand** | Schickt das QSO an das Logprogramm (Log4OM). | an |
| **Format** | Wie WSJT-X/JTDX (Logged ADIF), wie WSJT-X (QSO Logged) oder reiner ADIF-Text. | WSJT-X/JTDX |
| **Adresse** | Wo das Logprogramm läuft. | 127.0.0.1 |
| **UDP-Port** | Der Port der Log4OM-Verbindung. | 2237 |
| **ADIF-Datei** | Die Datei, an die jedes QSO angehängt wird. Leer = Dokumente › CWKey › cwkey.adi. | leer |
| **Updates** | Prüft beim Start und alle 2 Stunden auf GitHub, ob es eine neue Version gibt. | an |
| **Protokoll für den Entwickler** | **Protokollordner öffnen** öffnet den Ordner mit den Protokolldateien; **Bericht kopieren** kopiert Version, System, Funkgerät und die letzten Protokollzeilen in die Zwischenablage (Kapitel 24). | — |
| **Wieder anzeigen** | **Ersteinrichtung…** öffnet das Willkommensfenster erneut; **Unterstützungsfenster…** öffnet das Unterstützungsfenster erneut. | — |

<div class="pb"></div>

## 19. Einstellungen für FlexRadio (SmartSDR)

Alle Einstellungen in ⚙ mit einem FlexRadio der Serie 6000 oder 8000 und SmartSDR (Kapitel 6).

### Station

![⚙ › Station](manual/de/v07-set-station.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Lingua / Language / Idioma** | Automatisch (Sprache des Installationsprogramms oder des Systems), Italiano, English, Español, Français, Русский oder Deutsch. Gilt ab dem nächsten Start. | Automatisch |
| **Mein Rufzeichen** | Dein Rufzeichen: in Makros für `{MYCALL}`, im Log und beim Cluster-Login. | — |
| **Meine Zonen (CQ, ITU)** | Aus dem Rufzeichen ermittelt; ändere sie nur, wenn du in einer anderen Zone als dein Präfix bist. | aus dem Rufzeichen |
| **Mein Name** | In Makros für `{NAME}`. | — |
| **Rapport** | In Makros für `{RST}`. | 599 |

### Verbindung

![⚙ › Verbindung (FlexRadio)](manual/de/v07-set-flex.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Funkgerätetyp** | SunSDR mit ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) oder Icom IC-7610 / IC-7760 (USB). Die Zeilen darunter wechseln mit dem Funkgerät. | SunSDR |
| **Adresse des Funkgeräts** | Leer = CWKey findet das Gerät im Netz. Die IP nur eintragen, wenn es nicht gefunden wird. | leer |
| **Port** | Der Port der SmartSDR-API. | 4992 |
| **Slice** | Automatisch (der mit TX) oder ein fester Slice von A bis H. | Automatisch |
| **DAX-Kanal** | Der DAX-Kanal für das Audio; der Skimmer nutzt DAX IQ mit derselben Nummer (1–4). Bei zwei Operatoren am selben Gerät jeder seinen eigenen. | 1 |
| **Verzögerung PTT → CW (ms)** | Beim Flex wird die Verzögerung in SmartSDR eingestellt: Settings › Radio Setup › TX › TX Delay. | in SmartSDR |

### Anzeige

![⚙ › Anzeige](manual/de/v07-set-look.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Helligkeit des Wasserfalls** | Wie hell der Wasserfall ist. Auch Strg + Mausrad auf dem Wasserfall. | 50 |
| **Weiß starker Signale** | Nach links bleiben sehr starke Signale grün und blenden nicht. Auch Umschalt + Mausrad oder der Regler ☀. | 40 |
| **Zoom der Oberfläche** | Vergrößert das ganze Fenster: Automatisch, 100 %…250 %. Auch Strg + „+“, Strg + „−“, Strg + 0. | Automatisch |
| **Schriftart** | Schrift des dekodierten Textes, der Skimmer-Liste, der Makrotasten und der Sendezeile. Eine nichtproportionale Schrift hält die Spalten ausgerichtet. | monospace |
| **Größe Dekodierung** | Größe des dekodierten Textes (8–48). | 15 |
| **Größe Skimmer** | Größe der Skimmer-Liste (8–36). | 12 |
| **Größe Makrotasten** | Größe der Beschriftung auf F1–F8 (8–28). | 11 |
| **Textfarbe** | Dekodierter Text und Skimmer-Liste: Weiß, Grün, Gelb, Bernstein und mehr. Orange Rufzeichen bleiben orange. | Weiß |
| **Hintergrundfarbe** | Der Fensterhintergrund: Schwarz, Anthrazit, Dunkelgrau, Schiefergrau, Mittelgrau, Mitternachtsblau, Dunkelblau, Marineblau, Petrol, Dunkelgrün, Waldgrün, Dunkelviolett, Dunkles Bordeaux, Dunkelbraun. Die Transparenz ◐ gilt für diese Farbe. | Schwarz |
| **Großer Text** | Ein Häkchen für alle, die schlecht sehen: größere, fette Buchstaben und Rufzeichen, höherer Wasserfall, Text mindestens 22 und Skimmer mindestens 16. | aus |
| **Farben aus meinem Log** | Färbt Rufzeichen nach deiner Datei cwkey.adi (beim Start einmal gelesen; jedes geloggte QSO kommt sofort dazu). | an |
| **Nie gearbeitet** | Farbe neuer Rufzeichen. | Grün |
| **Auf anderem Band gearbeitet** | Farbe von Rufzeichen, die schon auf einem anderen Band gearbeitet wurden. | Gelb |
| **Dupe (dieses Band)** | Farbe von Rufzeichen, die auf diesem Band schon gearbeitet wurden. | Grau |

**Farben erscheinen sofort**: wählst du eine Farbe, übernimmt das Hauptfenster sie sofort, so siehst du, ob sie dir gefällt. **Speichern** behält sie, **Abbrechen** (oder das Schließen des Fensters) stellt die vorige wieder her.

![Großer Text](manual/de/v07-bigtext.png)

### Dekodierung

![⚙ › Dekodierung](manual/de/v07-set-decode.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Engine** | Angehakt = **DeepCW** (neuronales Netz, viel weniger Fehler, etwa 2 s Verzögerung). Nicht angehakt = **klassisch** (sofort, weniger robust). | DeepCW |
| **Tonhöhe vom Funkgerät** | Liest die Tonhöhe aus dem Empfangsfilter von ExpertSDR3 oder dem CW-Pitch von SmartSDR. Eingeschaltet lassen. | an |
| **CW-Tonhöhe (Hz)** | Die Tonhöhe, wenn „Tonhöhe vom Funkgerät“ aus ist (200–1500). | 600 |
| **Automatisch einrasten** | Der Decoder folgt der Station auch einige zehn Hz daneben. Eingeschaltet lassen. | an |
| **Schwelle (klassisch)** | Nur klassische Engine: Empfindlichkeit (0,25–0,75). | 0,45 |
| **Automatisch zentrieren (AFC)** | Verschiebt den VFO, damit das Signal auf der Tonhöhe bleibt. Aus: der Decoder folgt von selbst. Auch mit der Taste AFC. | aus |
| **Feste RX-Geschwindigkeit (klassisch)** | Nur klassisch; 0 = automatisch. | 0 |
| **Frequenzwechsel** | Leert den Bildschirm, wenn du am Knopf drehst oder das Band wechselst (mindestens 300 Hz). | an |
| **Rufzeichen-Datenbank** | Die zu nutzende Datei MASTER.SCP, MASTER.DTA oder SCP.DB. Leer = die in CWKey enthaltene. Mit der Datenbank werden bekannte Rufzeichen orange, und der Skimmer korrigiert Rufzeichen mit einem Punkt oder Strich daneben. | leer |

### Skimmer und Spots

![⚙ › Skimmer und Spots](manual/de/v10-set-skim-flex.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Bandbreite** | 48, 96 oder 192 kHz. Wie die Tasten im Skimmer. | 48 kHz |
| **Erkennungsschwelle (dB)** | Wie weit ein Signal aus dem Rauschen ragen muss, um dekodiert zu werden (4–20). Höher = weniger schwache Signale, weniger CPU. | 5 |
| **Signale mit DeepCW** | Wie viele der stärksten Signale mit dem neuronalen Netz dekodiert werden (jedes etwa 0,6 % eines Kerns). | 48 |
| **Invertiertes Spektrum** | Vertauscht I und Q, falls das Spektrum verkehrt herum ankommt. | aus |
| **Dekodierte Rufzeichen** | Wo die Rufzeichen erscheinen: nur in CWKey, nur in ExpertSDR3/SmartSDR oder in beiden. | beide |
| **Letztes und vorletztes 599** | Wo die 599-Pfeile erscheinen: nur in CWKey, nur im Funkgerät oder in beiden. | beide |
| **Spotfarbe in ExpertSDR3 / SmartSDR** | Farbe der Rufzeichen im Panorama des Funkgeräts. Schrift und Größe bestimmt das Programm des Funkgeräts. | Grün |
| **Farbe letztes 599** / **Farbe vorletztes 599** | Farben der beiden 599 im Panorama des Funkgeräts. | Rot / Orange |
| **Spots an Logprogramme** | Der kleine DX-Cluster von CWKey, Telnet-Server auf localhost. | an |
| **Telnet-Port** | Der Port dieses Servers. | 7300 |
| **Cluster** | Zeigt die DX-Cluster-Spots auf dem Wasserfall (auch mit der Taste Cluster). | aus |
| **Adresse** (Cluster) | `127.0.0.1` = Log4OM auf diesem PC, oder die Adresse eines DX-Cluster-Knotens. | 127.0.0.1 |
| **Telnet-Port** (Cluster) | Der Cluster-Port (Log4OM: der Port seines Cluster-Servers). | 7373 |

Der Skimmer **blendet Rauschzeilen von selbst aus**: wird QRM als zufällige Buchstaben gelesen (viele `*` und `<HH>`, oder fast nur E, I, T, S, H, N, 5), erscheint die Zeile nicht, so stehen in der Liste nur echte Stationen.

### Contest

![⚙ › Contest](manual/de/v07-set-contest.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Laufende Nummer** | Die nächste mit `{NR}` gesendete Nummer, dreistellig (001…; nach 999 wird sie 1000). Steigt um eins bei jedem QSO, das mit Contest an geloggt wird. | 1 |
| **Neuer Contest** | Die Taste **Auf 001 zurücksetzen** setzt die Nummer auf 001 zurück. | — |
| **Kurze Ziffern** | In der Nummer 0 → T und 9 → N (007 → TT7). Nur für `{NR}` mit Contest an. 599 wird nur 5NN, wenn du es im Makro so schreibst. | an |
| **Contest-Makros** | Zwei Spalten: links **F1–F8**, rechts **Umschalt + F1–F8** (⇧). Für jede Taste Name und Text. Mit der Taste Contest an ersetzen sie die normalen Makros. | siehe Kapitel 13 |
| **Zur Nachricht hinzufügen** | Die Tasten **+ Rufzeichen der Gegenstation** und **+ laufende Nummer** fügen „CALL“ oder „SERIAL“ dort ein, wo du schreibst. | — |

Unter den Makros steht eine Erinnerung an den Ablauf: **Enter mit Contest an: F1 CQ, dann F2 Austausch, dann F3 TU und das QSO loggen.** Drücke **Speichern**, um die Makros zu behalten.

### Log und Updates

![⚙ › Log und Updates](manual/de/v07-set-log.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **UDP-Versand** | Schickt das QSO an das Logprogramm (Log4OM). | an |
| **Format** | Wie WSJT-X/JTDX (Logged ADIF), wie WSJT-X (QSO Logged) oder reiner ADIF-Text. | WSJT-X/JTDX |
| **Adresse** | Wo das Logprogramm läuft. | 127.0.0.1 |
| **UDP-Port** | Der Port der Log4OM-Verbindung. | 2237 |
| **ADIF-Datei** | Die Datei, an die jedes QSO angehängt wird. Leer = Dokumente › CWKey › cwkey.adi. | leer |
| **Updates** | Prüft beim Start und alle 2 Stunden auf GitHub, ob es eine neue Version gibt. | an |
| **Protokoll für den Entwickler** | **Protokollordner öffnen** öffnet den Ordner mit den Protokolldateien; **Bericht kopieren** kopiert Version, System, Funkgerät und die letzten Protokollzeilen in die Zwischenablage (Kapitel 24). | — |
| **Wieder anzeigen** | **Ersteinrichtung…** öffnet das Willkommensfenster erneut; **Unterstützungsfenster…** öffnet das Unterstützungsfenster erneut. | — |

<div class="pb"></div>

## 20. Einstellungen für Icom IC-7610 / IC-7760

Alle Einstellungen in ⚙ mit einem Icom IC-7610 oder IC-7760 über USB (Kapitel 7).

### Station

![⚙ › Station](manual/de/v07-set-station.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Lingua / Language / Idioma** | Automatisch (Sprache des Installationsprogramms oder des Systems), Italiano, English, Español, Français, Русский oder Deutsch. Gilt ab dem nächsten Start. | Automatisch |
| **Mein Rufzeichen** | Dein Rufzeichen: in Makros für `{MYCALL}`, im Log und beim Cluster-Login. | — |
| **Meine Zonen (CQ, ITU)** | Aus dem Rufzeichen ermittelt; ändere sie nur, wenn du in einer anderen Zone als dein Präfix bist. | aus dem Rufzeichen |
| **Mein Name** | In Makros für `{NAME}`. | — |
| **Rapport** | In Makros für `{RST}`. | 599 |

### Verbindung

![⚙ › Verbindung (Icom)](manual/de/v08-set-icom.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Funkgerätetyp** | SunSDR mit ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) oder Icom IC-7610 / IC-7760 (USB). Die Zeilen darunter wechseln mit dem Funkgerät. | SunSDR |
| **USB-Port** | **Automatisch**: CWKey probiert die COM-Ports durch und nimmt den, an dem das Gerät antwortet (Geschwindigkeit und CI-V-Adresse findet es selbst). Oder wähle den COM-Port des CI-V-Kabels. | Automatisch |
| **Verzögerung PTT → CW (ms)** | Beim Icom wird die Verzögerung im Funkgerät eingestellt (BK-IN Delay). | im Funkgerät |

### Anzeige

![⚙ › Anzeige](manual/de/v07-set-look.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Helligkeit des Wasserfalls** | Wie hell der Wasserfall ist. Auch Strg + Mausrad auf dem Wasserfall. | 50 |
| **Weiß starker Signale** | Nach links bleiben sehr starke Signale grün und blenden nicht. Auch Umschalt + Mausrad oder der Regler ☀. | 40 |
| **Zoom der Oberfläche** | Vergrößert das ganze Fenster: Automatisch, 100 %…250 %. Auch Strg + „+“, Strg + „−“, Strg + 0. | Automatisch |
| **Schriftart** | Schrift des dekodierten Textes, der Skimmer-Liste, der Makrotasten und der Sendezeile. Eine nichtproportionale Schrift hält die Spalten ausgerichtet. | monospace |
| **Größe Dekodierung** | Größe des dekodierten Textes (8–48). | 15 |
| **Größe Skimmer** | Größe der Skimmer-Liste (8–36). | 12 |
| **Größe Makrotasten** | Größe der Beschriftung auf F1–F8 (8–28). | 11 |
| **Textfarbe** | Dekodierter Text und Skimmer-Liste: Weiß, Grün, Gelb, Bernstein und mehr. Orange Rufzeichen bleiben orange. | Weiß |
| **Hintergrundfarbe** | Der Fensterhintergrund: Schwarz, Anthrazit, Dunkelgrau, Schiefergrau, Mittelgrau, Mitternachtsblau, Dunkelblau, Marineblau, Petrol, Dunkelgrün, Waldgrün, Dunkelviolett, Dunkles Bordeaux, Dunkelbraun. Die Transparenz ◐ gilt für diese Farbe. | Schwarz |
| **Großer Text** | Ein Häkchen für alle, die schlecht sehen: größere, fette Buchstaben und Rufzeichen, höherer Wasserfall, Text mindestens 22 und Skimmer mindestens 16. | aus |
| **Farben aus meinem Log** | Färbt Rufzeichen nach deiner Datei cwkey.adi (beim Start einmal gelesen; jedes geloggte QSO kommt sofort dazu). | an |
| **Nie gearbeitet** | Farbe neuer Rufzeichen. | Grün |
| **Auf anderem Band gearbeitet** | Farbe von Rufzeichen, die schon auf einem anderen Band gearbeitet wurden. | Gelb |
| **Dupe (dieses Band)** | Farbe von Rufzeichen, die auf diesem Band schon gearbeitet wurden. | Grau |

**Farben erscheinen sofort**: wählst du eine Farbe, übernimmt das Hauptfenster sie sofort, so siehst du, ob sie dir gefällt. **Speichern** behält sie, **Abbrechen** (oder das Schließen des Fensters) stellt die vorige wieder her.

![Großer Text](manual/de/v07-bigtext.png)

### Dekodierung

![⚙ › Dekodierung](manual/de/v07-set-decode.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Engine** | Angehakt = **DeepCW** (neuronales Netz, viel weniger Fehler, etwa 2 s Verzögerung). Nicht angehakt = **klassisch** (sofort, weniger robust). | DeepCW |
| **Tonhöhe vom Funkgerät** | Liest die Tonhöhe aus dem Empfangsfilter von ExpertSDR3 oder dem CW-Pitch von SmartSDR. Eingeschaltet lassen. | an |
| **CW-Tonhöhe (Hz)** | Die Tonhöhe, wenn „Tonhöhe vom Funkgerät“ aus ist (200–1500). | 600 |
| **Automatisch einrasten** | Der Decoder folgt der Station auch einige zehn Hz daneben. Eingeschaltet lassen. | an |
| **Schwelle (klassisch)** | Nur klassische Engine: Empfindlichkeit (0,25–0,75). | 0,45 |
| **Automatisch zentrieren (AFC)** | Verschiebt den VFO, damit das Signal auf der Tonhöhe bleibt. Aus: der Decoder folgt von selbst. Auch mit der Taste AFC. | aus |
| **Feste RX-Geschwindigkeit (klassisch)** | Nur klassisch; 0 = automatisch. | 0 |
| **Frequenzwechsel** | Leert den Bildschirm, wenn du am Knopf drehst oder das Band wechselst (mindestens 300 Hz). | an |
| **Rufzeichen-Datenbank** | Die zu nutzende Datei MASTER.SCP, MASTER.DTA oder SCP.DB. Leer = die in CWKey enthaltene. Mit der Datenbank werden bekannte Rufzeichen orange, und der Skimmer korrigiert Rufzeichen mit einem Punkt oder Strich daneben. | leer |

### Skimmer und Spots

![⚙ › Skimmer und Spots](manual/de/v10-set-skim-icom.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Bandbreite** | 48, 96 oder 192 kHz. Wie die Tasten im Skimmer. | 48 kHz |
| **Erkennungsschwelle (dB)** | Wie weit ein Signal aus dem Rauschen ragen muss, um dekodiert zu werden (4–20). Höher = weniger schwache Signale, weniger CPU. | 5 |
| **Signale mit DeepCW** | Wie viele der stärksten Signale mit dem neuronalen Netz dekodiert werden (jedes etwa 0,6 % eines Kerns). | 48 |
| **Invertiertes Spektrum** | Vertauscht I und Q, falls das Spektrum verkehrt herum ankommt. | aus |
| **Dekodierte Rufzeichen** | Wo die Rufzeichen erscheinen: nur in CWKey, nur in ExpertSDR3/SmartSDR oder in beiden. | beide |
| **Letztes und vorletztes 599** | Wo die 599-Pfeile erscheinen: nur in CWKey, nur im Funkgerät oder in beiden. | beide |
| **Spotfarbe in ExpertSDR3 / SmartSDR** | Farbe der Rufzeichen im Panorama des Funkgeräts. Schrift und Größe bestimmt das Programm des Funkgeräts. | Grün |
| **Farbe letztes 599** / **Farbe vorletztes 599** | Farben der beiden 599 im Panorama des Funkgeräts. | Rot / Orange |
| **Spots an Logprogramme** | Der kleine DX-Cluster von CWKey, Telnet-Server auf localhost. | an |
| **Telnet-Port** | Der Port dieses Servers. | 7300 |
| **Cluster** | Zeigt die DX-Cluster-Spots auf dem Wasserfall (auch mit der Taste Cluster). | aus |
| **Adresse** (Cluster) | `127.0.0.1` = Log4OM auf diesem PC, oder die Adresse eines DX-Cluster-Knotens. | 127.0.0.1 |
| **Telnet-Port** (Cluster) | Der Cluster-Port (Log4OM: der Port seines Cluster-Servers). | 7373 |

Der Skimmer **blendet Rauschzeilen von selbst aus**: wird QRM als zufällige Buchstaben gelesen (viele `*` und `<HH>`, oder fast nur E, I, T, S, H, N, 5), erscheint die Zeile nicht, so stehen in der Liste nur echte Stationen.

Beim Icom bleiben die Spots nur in CWKey: das Funkgerät zeigt sie nicht, daher haben die Einstellungen für das Panorama des Funkgeräts keine Wirkung.

### Contest

![⚙ › Contest](manual/de/v07-set-contest.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **Laufende Nummer** | Die nächste mit `{NR}` gesendete Nummer, dreistellig (001…; nach 999 wird sie 1000). Steigt um eins bei jedem QSO, das mit Contest an geloggt wird. | 1 |
| **Neuer Contest** | Die Taste **Auf 001 zurücksetzen** setzt die Nummer auf 001 zurück. | — |
| **Kurze Ziffern** | In der Nummer 0 → T und 9 → N (007 → TT7). Nur für `{NR}` mit Contest an. 599 wird nur 5NN, wenn du es im Makro so schreibst. | an |
| **Contest-Makros** | Zwei Spalten: links **F1–F8**, rechts **Umschalt + F1–F8** (⇧). Für jede Taste Name und Text. Mit der Taste Contest an ersetzen sie die normalen Makros. | siehe Kapitel 13 |
| **Zur Nachricht hinzufügen** | Die Tasten **+ Rufzeichen der Gegenstation** und **+ laufende Nummer** fügen „CALL“ oder „SERIAL“ dort ein, wo du schreibst. | — |

Unter den Makros steht eine Erinnerung an den Ablauf: **Enter mit Contest an: F1 CQ, dann F2 Austausch, dann F3 TU und das QSO loggen.** Drücke **Speichern**, um die Makros zu behalten.

### Log und Updates

![⚙ › Log und Updates](manual/de/v07-set-log.png)

| Einstellung | Was sie tut | Standard |
|---|---|---|
| **UDP-Versand** | Schickt das QSO an das Logprogramm (Log4OM). | an |
| **Format** | Wie WSJT-X/JTDX (Logged ADIF), wie WSJT-X (QSO Logged) oder reiner ADIF-Text. | WSJT-X/JTDX |
| **Adresse** | Wo das Logprogramm läuft. | 127.0.0.1 |
| **UDP-Port** | Der Port der Log4OM-Verbindung. | 2237 |
| **ADIF-Datei** | Die Datei, an die jedes QSO angehängt wird. Leer = Dokumente › CWKey › cwkey.adi. | leer |
| **Updates** | Prüft beim Start und alle 2 Stunden auf GitHub, ob es eine neue Version gibt. | an |
| **Protokoll für den Entwickler** | **Protokollordner öffnen** öffnet den Ordner mit den Protokolldateien; **Bericht kopieren** kopiert Version, System, Funkgerät und die letzten Protokollzeilen in die Zwischenablage (Kapitel 24). | — |
| **Wieder anzeigen** | **Ersteinrichtung…** öffnet das Willkommensfenster erneut; **Unterstützungsfenster…** öffnet das Unterstützungsfenster erneut. | — |

<div class="pb"></div>

# Teil 4 — Weiteres

## 21. Transparentes Fenster, Hintergrundfarbe und Zoom

![CWKey transparent über dem Panorama (simuliert)](manual/de/ill-trasparenza.png)

CWKey ist dafür gemacht, **über** ExpertSDR3 oder SmartSDR zu liegen, ohne sie zu verdecken.

- **Hintergrundfarbe**: standardmäßig **Schwarz**. Wähle unter 14 dunklen Farben in ⚙ › Anzeige; du siehst sie sofort.
- **◐**: stellt die **Transparenz** des Hintergrunds ein, auf der gewählten Farbe. Klick: eine Stufe (15 %) durchsichtiger; nach dem Minimum geht es zurück auf deckend. Mausrad über ◐: mehr oder weniger durchsichtig. Text, Buchstaben und Tasten bleiben deckend.
- **📌**: hält das Fenster **immer im Vordergrund** (blau = an).
- **Zoom**: halte **Strg** und drücke **+**, um alles zu vergrößern, **−** zum Verkleinern, **0** für die normale Größe (auf dem Mac auch **Cmd**). Oder ⚙ › Anzeige › Zoom der Oberfläche.

Position und Größe des Fensters werden gespeichert.

## 22. Tastenkürzel und Maus

| Taste oder Geste | Was sie tut |
|---|---|
| F1…F8 | Makros der ersten Reihe (mit Contest an: Contest-Makros) |
| Umschalt + F1…F8 | Makros der zweiten Reihe |
| Enter in der Textzeile | sendet den getippten Text |
| Enter im Feld Rufzeichen (Contest an) | CQ, dann Austausch, dann TU und loggen |
| Esc | stoppt das Senden |
| Strg + Enter | Log QSO |
| Strg + Entf | leert den Dekodier-Bildschirm |
| Strg + „+“ / „−“ / 0 | vergrößern / verkleinern / normale Größe |
| Klick auf den Wasserfall | das Funkgerät geht auf dieses Signal |
| Mausrad auf dem Wasserfall | Geschwindigkeit (Strg: Helligkeit, Umschalt: Weiß) |
| Klick auf das Feld XIT | XIT an / aus |
| Pfeile ⌃ ⌄ oder Mausrad auf XIT | ±10 Hz (Umschalt + Mausrad: ±1 Hz) |
| Rechtsklick auf XIT | wechselt das Vorzeichen des Splits |
| Pfeile ⌃ ⌄ oder Mausrad auf WPM | ±1 WPM |
| Klick auf das Skimmer-Panorama | hören auf VFO A |
| Rechtsklick auf das Panorama | senden im Split auf VFO B |
| Mausrad auf dem Panorama | Zoom |
| Klick auf die Pile-Up-Zeile | senden auf der Frequenz „nächster“ |
| Doppelklick auf eine Skimmer-Zeile | geht zu dieser Station und öffnet Dekodieren |
| Klick auf ein oranges Rufzeichen | kopiert es ins Feld Rufzeichen |
| Doppelklick auf ein Wort | prüft es mit cty.dat und kopiert es, wenn es ein Rufzeichen ist |
| Rechtsklick auf die orange TX-Zeile | löscht den Sendeverlauf |
| Mausrad oder Klick auf ◐ | Transparenz des Hintergrunds |

## 23. Häufige Probleme

- **SunSDR oder MB1: der Punkt bleibt grau**: TCI in ExpertSDR3 ist nicht eingeschaltet, oder Adresse und Port in ⚙ › Verbindung stimmen nicht (der Port muss mit ExpertSDR3 übereinstimmen, meist 40001). Bei zwei PCs auch die Firewall prüfen.
- **Der Punkt ist orange**: das Funkgerät ist nicht in CW, oder ExpertSDR3 hat seinen Zustand noch nicht gesendet.
- **Nichts wird dekodiert**: das Signal muss nahe an der blauen Linie sein. Speichere das Audio mit **● Rec** und schicke es.
- **Die Buchstaben kommen spät**: normal mit DeepCW (etwa 2 s). Für eine sofortige Antwort wähle die klassische Engine.
- **Beim Senden wird der erste Punkt abgeschnitten**: erhöhe die **Verzögerung PTT → CW** (beim Flex das TX Delay in SmartSDR).
- **Der Skimmer bremst den PC**: nimm 48 kHz, erhöhe die Erkennungsschwelle oder senke die Signale mit DeepCW.
- **Eine Station, die ich höre, fehlt im Skimmer**: sie liegt vielleicht unter der Erkennungsschwelle, oder es ist eine Bake oder eine wiederholte Zeile ohne Rufzeichen (Kapitel 11). Schalte CQ only und New only aus.
- **MB1: die Endstufe wechselt das Band nicht**: siehe Kapitel 5, „Wenn es nicht funktioniert“.
- **Das QSO kommt nicht in Log4OM an**: prüfe die Verbindung UDP 2237 JT_MESSAGE in Log4OM und „UDP-Versand“ in CWKey. Das QSO steht in jedem Fall in der .adi-Datei.
- **Keine Cluster-Rufzeichen**: Cluster-Server von Log4OM eingeschaltet, Port in ⚙ und Taste **Cluster** an.
- **Keine Spots in ExpertSDR3 oder SmartSDR**: wähle in ⚙ › Skimmer und Spots das Funkgerät oder „beide“, und lass den Skimmer an.
- **Contest: die Nummer steigt nicht**: sie steigt erst nach dem Loggen, mit Contest an (drittes Enter oder Log QSO).
- **Contest: es gehen die falschen Makros raus**: mit Contest an werden die Makros aus ⚙ › Contest benutzt; schalte Contest aus für die normalen.
- **DX Alert blinkt nicht**: der Skimmer muss an sein und der DX im beobachteten Bereich liegen (48/96/192 kHz).
- **Das Programm ist auf Englisch, ich will es auf Deutsch**: wähle Deutsch in ⚙ › Station und starte neu.
- **Flex: grauer Punkt**: SmartSDR offen und verbunden? Versuche, die IP des Geräts in ⚙ einzutragen. Prüfe die Firewall (Kapitel 6).
- **Flex: grüner Punkt, aber Wasserfall und Skimmer leer**: die Firewall blockiert UDP. Folge Schritt 2 von Kapitel 6.
- **Flex: die Makros senden nicht**: schalte Break-in ein und prüfe den Slice mit TX.
- **Flex: kein Audio**: der DAX-Kanal ist belegt; schließe SmartSDR DAX oder nimm Kanal 2.
- **Flex mit zwei Operatoren: ein CWKey stoppt die Dekodierung des anderen**: die beiden Werte **DAX-Kanal** in ⚙ müssen verschieden sein und zum DAX IQ der beiden Panadapter in SmartSDR passen (Kapitel 6).
- **Icom: grauer Punkt, „an den COM-Ports nicht gefunden“**: Kabel in der richtigen Buchse ([USB 1] IC-7610, Controller [USB B] IC-7760), Icom „USB Driver“ installiert, kein anderes Programm (Logprogramm, WSJT-X…) belegt den COM-Port. Versuche, den COM-Port in ⚙ von Hand zu wählen.
- **Icom: richtige Frequenz, aber keine Dekodierung und leerer Skimmer**: IQ fehlt. USB-3.0-Kabel in der Buchse [USB 2] (IC-7610) oder [USB] am RF-Deck (IC-7760), ein USB-3.0-Port am PC ohne Hub, „USB I/Q Package“ installiert, **HDSDR geschlossen** (Kapitel 7).
- **Icom: die Makros senden nicht**: stelle **BK-IN** auf SEMI oder FULL und prüfe, dass das Gerät in CW ist.
- **macOS sagt, die App sei beschädigt**: benutze `xattr -cr /Applications/CWKey.app` (Kapitel 2).

## 24. Ein Problem melden und die Protokolldatei senden

Am schnellsten wird ein Problem behoben, wenn du dem Entwickler die **Protokolldatei** von CWKey schickst, eine Textdatei, in die CWKey alles schreibt, was mit dem Funkgerät passiert.

| System | Ordner | Datei |
|---|---|---|
| Windows | `C:\Users\<Name>\Documents\CWKey` | **cwkey-log_…txt** |
| macOS | `~/Documents/CWKey` | **cwkey-log_…txt** |
| Linux | `~/Documents/CWKey` (oder Home) | **cwkey-log_…txt** |

Bei jedem Start legt CWKey ein neues Protokoll an, mit **Rufzeichen, Funkgerät, Datum und Uhrzeit** im Namen, zum Beispiel `cwkey-log_IZ0JNY_Icom_2026-12-04_1325.txt`: wer es bekommt, weiß sofort, von wem und von wann es ist. CWKey behält die **letzten 10** und löscht die älteren.

Du musst es nicht suchen: in **⚙ › Log und Updates** drücke **Protokollordner öffnen**; das neueste ist das mit dem jüngsten Datum und der jüngsten Uhrzeit.

1. **Lass das Problem erneut auftreten**, damit es im Protokoll landet.
2. Fahre mit der Maus über den **Punkt** und notiere die Meldung.
3. Drücke in ⚙ › Log und Updates **Bericht kopieren**: Version, System, Funkgerät und die letzten Protokollzeilen kommen in die Zwischenablage. Füge sie (Strg + V) in eine Nachricht ein.
4. **Schließe CWKey** und hänge das **neueste Protokoll** an ein Issue auf <https://github.com/IZ0JNY/CWKey/issues>, oder schicke es an IZ0JNY.
5. Schreibe das **Funkgerät** (SunSDR2 DX, MB1, FLEX-8600, IC-7610, IC-7760…), das **System** (Windows 11, macOS…), die **CWKey-Version** (unter ©) und **was du getan hast**, bevor das Problem auftrat.

### Ausführliches Protokoll (ab 1.2)

In **⚙ › Log und Updates** gibt es das Kästchen **Ausführliches Protokoll**. Eingeschaltet kommen ins Protokoll auch jedes vom Skimmer gelesene Rufzeichen (Frequenz, dB, WPM und Text), jeder auf dem Telnet-Port gesendete Spot, die Programme, die sich mit dem Spot-Port verbinden, Zustandsänderungen des Funkgeräts und das jede Minute empfangene IQ. Es ist nur für Tests: schalte es ein, wenn der Entwickler darum bittet, und danach wieder aus. Jede Kopie von CWKey (Kapitel 28) schreibt ihre eigene Datei, mit dem Sitzungsnamen im Dateinamen.

## 25. Freiwillige Unterstützung

CWKey ist **für alle kostenlos** und aus der Leidenschaft für CW entstanden. Wenn es dir gefällt und du es regelmäßig benutzt, denk bitte an einen kleinen Beitrag für den Entwickler: auch eine kleine Geste hilft, es weiterzuentwickeln.

<div class="donate"><a class="pp free" href="https://paypal.me/IZ0JNY">Mit PayPal unterstützen (nach Belieben)</a></div>

Im Programm öffnet sich dasselbe Fenster über **©** (Credits) und über **⚙ › Log und Updates › Unterstützungsfenster…**

Unten im Unterstützungsfenster und in den Credits steht die Liste der **Unterstützer**, die schon beigetragen haben: danke! Die Liste steht auch im Willkommensfenster, und CWKey aktualisiert sie bei jedem Start von selbst über GitHub.

![Credits](manual/de/v09-credits.png)

Danke! 73 de IZ0JNY.


## 26. Einen Yaesu FTDX10 anschließen (USB, CAT)

Beim **FTDX10** genügt **ein USB-Kabel** zwischen Funkgerät und PC. Der Silicon-Labs-Treiber **CP210x** legt zwei COM-Ports an, **Enhanced COM Port** (CAT) und **Standard COM Port**, und die Soundkarte **USB Audio CODEC** des Funkgeräts.

> Der FTDX10 schickt dem PC **nur Audio**, kein IQ: Dekodierung und Skimmer arbeiten mit den Stationen **innerhalb des Filters des Funkgeräts**. Einen Skimmer über das ganze Band gibt es nicht. Das Audio des Funkgeräts funktioniert unter **Windows und Linux**; auf dem Mac noch nicht.

### Schritt für Schritt

1. Installiere den Treiber **CP210x** (Website von Yaesu oder Silicon Labs), schließe das USB-Kabel an und schalte das Funkgerät ein.
2. Sieh im Menü des Funkgeräts bei **CAT RATE** nach (ab Werk 38400).
3. Öffne in CWKey **⚙ › Verbindung** und wähle bei **Funkgerätetyp** **Yaesu FTDX10 (USB, CAT)**.
4. **CAT-Port**: lass **Automatisch** (CWKey probiert die Ports und nimmt den, an dem der FTDX10 antwortet) oder wähle den **Enhanced COM Port**.
5. **Geschwindigkeit (CAT RATE)**: dieselbe wie im Menü des Funkgeräts.
6. **CW-Senden**:
    - **Keyer des Funkgeräts (über CAT)**: die Makros sendet der Keyer des FTDX10. CWKey schreibt den Text in einen **Keyer-Speicher** (1–5): die vorhandene Nachricht wird vorher gelesen und nach dem Senden unverändert zurückgeschrieben. Lass **Break-in** eingeschaltet.
    - **DTR/RTS eines COM-Ports**: CWKey tastet mit der Leitung DTR oder RTS, meist am **Standard COM Port**. Stelle im Menü des Funkgeräts dieselben Leitungen ein (PC KEYING). **PTT**: CAT, DTR, RTS oder keiner (Break-in des Funkgeräts).
7. **Soundkarte**: lass **Automatisch**. CWKey nimmt die «USB Audio CODEC» des Funkgeräts, auch wenn der PC andere «CODEC»-Karten hat (zum Beispiel ein microHAM). Wähle nur dann eine aus der Liste, wenn die Automatik falsch liegt.
8. Drücke **Speichern**. Beim Verbinden schaltet CWKey das Funkgerät auf CW.

![Einstellungen des FTDX10](manual/en/v12-ftdx10.png)

### Wenn es nicht geht

- «CAT … nicht erreichbar»: Funkgerät an? USB-Kabel und Treiber CP210x? Gleiche **CAT RATE** im Funkgerät und in CWKey? Nutzt ein anderes Programm (Logbuch, OmniRig) denselben Port?
- Keine Dekodierung: suche im Protokoll (Kapitel 24) die Zeile «Audio des Funkgeräts von …» und prüfe, ob es die Karte des Funkgeräts ist; sonst wähle die richtige Karte in ⚙ › Verbindung › Soundkarte.

## 27. Einen Icom IC-7300 anschließen (USB)

Beim **IC-7300** genügt **ein USB-Kabel** an der Buchse **[USB]** hinten am Funkgerät. Der **USB Driver** von Icom legt den CI-V-COM-Port und die Soundkarte **USB Audio CODEC** an.

> Der IC-7300 hat keinen IQ-Ausgang: Dekodierung und Skimmer arbeiten mit den Stationen **innerhalb des Filters des Funkgeräts** (etwa 3 kHz). Das Panorama in CWKey ist das **Scope des Funkgeräts**, mit Breitentasten ±10, 25, 50 und 100 kHz. Das Audio des Funkgeräts funktioniert unter **Windows und Linux**; auf dem Mac noch nicht.

### Schritt für Schritt

1. Installiere den **USB Driver** von der Icom-Website (Support › Downloads), schließe das Kabel an und schalte das Funkgerät ein.
2. Im Funkgerät: **MENU › SET › Connectors › CI-V**: **CI-V USB Port** = *Unlink from [REMOTE]* und **CI-V USB Baud Rate** = *115200*. Unter **Connectors**: **ACC/USB Output Select** = *AF*.
3. Öffne in CWKey **⚙ › Verbindung** und wähle bei **Funkgerätetyp** **Icom IC-7300 (USB)**.
4. **USB-Port**: lass **Automatisch** (CWKey findet den Port, an dem das Funkgerät antwortet, selbst).
5. **Soundkarte**: lass **Automatisch** (die «USB Audio CODEC» des Funkgeräts); wähle nur dann eine, wenn die Automatik falsch liegt.
6. Drücke **Speichern**. Beim Verbinden schaltet CWKey das Funkgerät auf CW. Die Makros sendet der Keyer des Funkgeräts.

## 28. Mehrere Kopien von CWKey auf demselben PC

Ab 1.2 kannst du **mehrere Kopien von CWKey gleichzeitig** öffnen, zum Beispiel zwei Skimmer auf zwei Empfängern oder zwei Funkgeräten. Jede Kopie ist eine **Sitzung** mit eigenen Einstellungen und eigenem **Spot-Port**.

1. Öffne CWKey wie immer.
2. Öffne es **ein zweites Mal**: es erscheint das Fenster **«Eine weitere Kopie von CWKey öffnen?»**.
3. Wähle eine vorhandene Sitzung oder gib den Namen einer **neuen Sitzung** ein (zum Beispiel *Skimmer2*) und drücke **Öffnen**.
4. Die neue Sitzung startet mit einer **Kopie der Einstellungen** der Hauptsitzung und mit dem **ersten freien Spot-Port** (7301, 7302…). Ändere Funkgerät, Empfänger oder Port in ⚙ nach Belieben: die anderen Kopien ändern sich nicht.

Der Sitzungsname steht im Fenstertitel und im Namen der Protokolldatei. Die QSO-Datei (cwkey.adi) ist für alle Kopien dieselbe. Um eine Sitzung direkt zu öffnen, kannst du eine Verknüpfung mit `CWKey.exe --session Skimmer2` anlegen (auf dem Mac: `open -n -a CWKey --args --session Skimmer2`).

### Spot-Port für das Netzwerk offen

In **⚙ › Skimmer und Spots** lässt das Kästchen **Aus dem Netzwerk** neben dem Telnet-Port (ab Werk aus) **auch andere PCs im Netzwerk** mit dem Spot-Port verbinden, zum Beispiel ein Programm, das die Spots mehrerer Skimmer sammelt. Beim ersten Mal fragt Windows in der Firewall um Erlaubnis: Zugriff erlauben.

---

CWKey ist freie Software (GNU GPL 3.0) und kommt ohne jede Garantie. Entwickelt von IZ0JNY mit IC8TEM (Teile aus IP-TRX-CTRL). DeepCW stammt von e04 (MIT-Lizenz, <https://github.com/e04/web-deep-cw-decoder>). cty.dat stammt von AD1C (<https://www.country-files.com>). Als „simuliert“ markierte Bilder sind Nachbildungen der Oberfläche: Rufzeichen und Versionen sind Beispiele. Meldungen und Ideen: <https://github.com/IZ0JNY/CWKey/issues>
