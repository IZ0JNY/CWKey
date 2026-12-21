# Testi nuovi del manuale CWK PRO 1.4 in tedesco, francese, spagnolo e russo (come pro_text.py per IT/EN)
from pro_text import _sub, _chain

# Ritocchi comuni ai capitoli 28 (sessioni): niente Mac, nome del programma
def _sessions(first_old, first_new):
    return _chain(
        _sub(first_old, first_new),
        _sub("`CWKey.exe --session Skimmer2`", "`CWK-EESDR.exe --session Skimmer2` (`CWK-ICOM.exe`, `CWK-Flex.exe`)"),
    )

def _nomac(s):
    import re
    return re.sub(r' \((?:auf dem Mac|sur Mac|en Mac|на Mac) ?: `open -n -a CWKey --args --session Skimmer2`\)', '', s)

# ---------------------------------------------------------------- DEUTSCH
DE = {}
DE['head'] = """# CWK PRO 1.4 — Benutzerhandbuch

**Die CWK-PRO-Familie: CWK for EESDR (SunSDR, SunSDR MB1), CWK for ICOM (IC-7610, IC-7760, IC-7300) und CWK for Flex (FlexRadio). CW-Decoder, Skimmer und Keyer mit der verstärkten Engine.**

Version 1.4 · Entwickelt von Ivan IZ0JNY und Yasu JI0VIF, mit IC8TEM · DeepCW-Dekodierung von e04 · <https://github.com/IZ0JNY/CWKey>

![CWK for EESDR 1.4 im Modus Skimmer](manual/pro/de/pro-skimmer.png)"""
DE['index'] = 'Inhalt'
DE['part1'] = 'Teil 1 — Erste Schritte'
DE['part2'] = 'Teil 2 — Das Funkgerät verbinden'
DE['part3'] = 'Teil 3 — Die Betriebsarten'
DE['part4'] = 'Teil 4 — Die Einstellungen Gerät für Gerät'
DE['part5'] = 'Teil 5 — Weiteres'
DE['t3'] = 'Erster Start: Willkommen, Sprache, Unterstützung'
DE['t4'] = 'CWK for EESDR: eine SunSDR mit ExpertSDR3 verbinden (TCI)'
DE['t5'] = 'CWK for EESDR: eine SunSDR MB1 verbinden (TCI + CAT für die SPE-Endstufe)'
DE['t7'] = 'CWK for ICOM: ein IC-7610 oder IC-7760 verbinden (USB)'
DE['t27'] = 'CWK for ICOM: ein IC-7300 verbinden (USB)'
DE['t6'] = 'CWK for Flex: ein FlexRadio verbinden (SmartSDR)'
DE['t9'] = 'Das CWK-Fenster auf einen Blick'
DE['t17'] = 'CWK for EESDR: Einstellungen für SunSDR mit ExpertSDR3 (TCI)'
DE['t18'] = 'CWK for EESDR: Einstellungen für SunSDR MB1'
DE['t20'] = 'CWK for ICOM: Einstellungen für IC-7610 / IC-7760'
DE['t19'] = 'CWK for Flex: Einstellungen für FlexRadio (SmartSDR)'
DE['t25'] = 'CWK unterstützen'
DE['t28'] = 'Mehrere Kopien von CWK auf demselben PC'

DE['family'] = ('Die CWK-PRO-Familie: ein Programm für jedes Funkgerät', """Ab 1.4 ist CWK nicht mehr ein einziges Programm für alle Funkgeräte. Es ist eine **Familie aus drei Programmen**, eines für jede Funkgerätemarke. Jedes zeigt nur, was sein Funkgerät braucht: es ist einfacher zu installieren und zu bedienen und nutzt besser, was das Funkgerät kann.

Alle drei haben dasselbe Herz (**CWK Core**): DeepCW-Dekodierung mit der **verstärkten Engine**, Skimmer, Makros, Contest, Pile Up, DX Alert und Log. Dieses Handbuch beschreibt sie zusammen. Wo etwas nur für ein Programm gilt, sagt es der Kapiteltitel.

| Programm | Funkgeräte | Datei zum Herunterladen | Installationsordner |
|---|---|---|---|
| **CWK for EESDR** | SunSDR2 DX / PRO / QRP mit ExpertSDR3 (TCI), SunSDR MB1 | **CWK-EESDR-Setup.exe** (oder CWK-EESDR.zip) | C:\\Program Files\\CWK EESDR |
| **CWK for ICOM** | Icom IC-7610, IC-7760, IC-7300 | **CWK-ICOM-Setup.exe** (oder CWK-ICOM.zip) | C:\\Program Files\\CWK ICOM |
| **CWK for Flex** | FlexRadio Serie 6000 und 8000, Aurora (SmartSDR) | **CWK-Flex-Setup.exe** (oder CWK-Flex.zip) | C:\\Program Files\\CWK Flex |

Lade **nur das Programm für dein Funkgerät** herunter. Hast du Funkgeräte verschiedener Marken, kannst du mehrere installieren: jedes hat seinen eigenen Ordner und stört die anderen nicht.

> **Yaesu FTDX10 und Thetis (Hermes Lite 2, ANAN, Red Pitaya)**: für diese Funkgeräte gibt es noch kein CWK-PRO-Programm. Benutze weiter **CWKey 1.2**, das wie bisher funktioniert.

### Was gleich bleibt wie in CWKey 1.2

- **Einstellungen**, **Makros** und das **QSO-Log** (cwkey.adi) sind die von CWKey 1.2: wer von 1.2 kommt, findet alles wieder, ohne etwas neu einzurichten.
- Aufnahmen, Log und die Rufzeichen-Datenbank bleiben in **Dokumente › CWKey**.
- Dekodieren, Skimmer, Pile Up, Contest, DX Alert und die Makros funktionieren gleich.

### Die Versionen

Die Versionsnummer steht im **Fenstertitel**, zum Beispiel „CWK for ICOM 1.4 · sviluppato da Ivan IZ0JNY e Yasu JI0VIF“. Die Dateinamen sind dagegen **immer gleich** (CWK-EESDR-Setup.exe, CWK-ICOM-Setup.exe, CWK-Flex-Setup.exe): die neue Version wird über die alte installiert.
""")

DE['new14'] = ('Neu in 1.4', """### Die verstärkte Engine (alle drei Programme)

Die neue Dekodier-Engine von CWK Core ist **immer an**: es gibt nichts einzuschalten. Sie arbeitet nach DeepCW und hilft vor allem bei **schwachen Signalen**:

1. **Sie liest das ganze Rufzeichen**, nicht Buchstabe für Buchstabe. Ist ein Buchstabe unsicher, wählt sie die Lesart, die Sinn ergibt: ein echtes Rufzeichen aus der SCP-Datenbank (MASTER.SCP, schon im Programm), CQ, 5NN.
2. **Sie addiert die Wiederholungen**: eine Station gibt ihr Rufzeichen 2- oder 3-mal. Die Engine legt die Wiederholungen zusammen, statt jede einzeln zu beurteilen.
3. **Sie entfernt Impulsstörungen (QRN)** vor DeepCW.
4. Im Skimmer erscheinen auch die Stationen, die **nur DeepCW** lesen kann.

Die Zeile über der Skimmer-Liste zeigt in Klammern, dass die Engine an ist. In Tests mit dem simulierten Funkgerät, mit Signalen 3 dB über dem Rauschen, las die verstärkte Engine 39 von 40 Stationen, die alte Engine keine. Die Engine braucht etwa ein Viertel mehr CPU.

### Trust: nur gut dekodierte Zeilen (alle drei)

Neben den Skimmer-Filtern gibt es die Taste **Trust**, ab Werk an. Sie zeigt nur Zeilen, die gut dekodiert wurden: ein vertrauenswürdiges Rufzeichen oder lesbarer Text. Zeilen mit Rauschen und verstreuten Buchstaben verschwinden. Schalte sie aus, um alles zu sehen (Kapitel 12).

### Die Kästen rechts (alle drei)

- **CONTEST · CQ WW CW**: bei eingeschaltetem Contest erscheinen rechts die Zahl der QSOs, die Multiplikatoren, die Rate pro Stunde und die Punkte (Kapitel 14).
- **DX ALERT**: der DX, auf den du wartest, groß und blinkend, wenn er auftaucht; ein Klick und das Funkgerät geht zu ihm (Kapitel 15).
- **599 · NEXT**: im Pile Up die nächste Station, der du den Rapport gibst.

Bei eingeschaltetem Contest haben die Rufzeichen die Farben der Multiplikatoren: **grün** neues Land, **gelb** nur neue CQ-Zone, **weiß** kein Multiplikator, **grau** Dupe, **orange** der DX.

### AUTO (nur CWK for EESDR)

Die Taste **AUTO** führt CW-QSOs Schritt für Schritt wie WSJT-X: sie ruft CQ oder antwortet, gibt den Rapport, empfängt den der Gegenstation, verabschiedet sich und trägt das QSO ins Log ein. Dein eigenes Rufzeichen wird **rot**, wenn jemand es sendet. Alles in Kapitel 16.

### CWK for ICOM: die Bedienleiste von Yasu JI0VIF

CWK for ICOM hat eine eigene Leiste: Bänder von 160 bis 6 m mit einem Klick, Skimmer-Breite, Dual Watch, Skimmer auf dem SUB-Empfänger des IC-7760 und SPLIT bei +1 kHz. Alles in Kapitel 7.
""")

DE['install'] = ('Installation', """CWK PRO läuft unter **Windows 10 und 11, 64 Bit**.

### Mit dem Installationsprogramm (empfohlen)

1. Lade die Datei deines Programms herunter: **CWK-EESDR-Setup.exe**, **CWK-ICOM-Setup.exe** oder **CWK-Flex-Setup.exe** (Kapitel 1).
2. Doppelklicke auf die Datei. Zeigt Windows „Der Computer wurde durch Windows geschützt“, drücke **Weitere Informationen › Trotzdem ausführen**.
3. Wähle die Sprache der Installation (Italienisch, Englisch oder Rumänisch) und nimm die Lizenz an.
4. Wenn du willst, hake **Desktop icon** an. Drücke **Install**.
5. Am Ende lass **Start CWK for …** angehakt und drücke **Finish**.

Das Installationsprogramm legt das Programm **immer in denselben Ordner** (zum Beispiel **C:\\Program Files\\CWK EESDR**) und erstellt das Symbol im Startmenü. Zum Aktualisieren installierst du einfach die neue Version über die alte: **Einstellungen, Makros und Log bleiben**. Ist das Programm offen, schließt das Installationsprogramm es selbst.

Da der Ordner sich nie ändert, kannst du CWK mit Windows starten lassen: kopiere das Symbol aus dem Startmenü in den Ordner **Autostart** (Tasten **Windows + R**, `shell:startup` eingeben, Enter).

### Ohne Installation (Zip)

1. Lade **CWK-EESDR.zip**, **CWK-ICOM.zip** oder **CWK-Flex.zip** herunter.
2. Öffne das Zip und entpacke die **.exe**-Datei in einen Ordner deiner Wahl.
3. Doppelklicke auf die .exe-Datei.

### Treiber für Icom-Funkgeräte

CWK for ICOM braucht die Treiber von Icom: den **USB Driver** (CI-V-Port und Audio) und, für IC-7610 und IC-7760, den IQ-Treiber aus dem Paket „USB I/Q Package for HDSDR“. Installiere sie **bevor** du die Kabel anschließt (Kapitel 7). Fehlt der IQ-Treiber, sagt CWK for ICOM das beim Start, mit einer Taste, die die Seite von Icom öffnet.

### Deinstallieren

**Windows-Einstellungen › Apps › CWK for … › Deinstallieren**. Einstellungen und Log bleiben auf dem PC: installierst du neu, findest du sie wieder.
""")

DE['auto'] = ('AUTO: geführte CW-QSOs (nur CWK for EESDR)', """**AUTO** hilft dir, CW-QSOs so zu fahren, wie WSJT-X es mit FT8 tut: CWK sendet, hört zu, versteht die Antwort und geht zum nächsten Schritt. Es ist vor allem für alle gedacht, die CW lernen. Die Taste **AUTO** ist oben, neben **Dekodieren**, und gibt es nur in **CWK for EESDR**.

Trage vorher dein Rufzeichen in **⚙ › Station** ein.

![AUTO während eines QSOs](manual/pro/de/pro-auto.png)

> Der Kasten **AUTO · QSO** ist in dieser Version nur auf Italienisch und Englisch: mit deutscher Oberfläche erscheint er auf Englisch, wie im Bild.

### CQ rufen (F1)

1. Drücke **AUTO**: die Taste wird grün und rechts neben dem Text erscheint der Kasten **AUTO · QSO** mit den 5 Schritten.
2. Drücke **F1**: CWK sendet dein Makro F1 (ab Werk **CQ CQ DE** und dein Rufzeichen **K**) und hört zu.
3. Antwortet eine Station mit deinem Rufzeichen, findet CWK sie und schreibt sie ins Rufzeichenfeld. Es gibt den Rapport: „**RUFZEICHEN DE DEINRUF UR 599 599 BK**“.
4. Es wartet auf den Rapport der Gegenstation und verabschiedet sich dann: „**TU 73 DE DEINRUF EE**“.
5. Das QSO kommt **von selbst ins Log**, wie mit **Log QSO**.

Antwortet niemand auf den CQ, wiederholt AUTO ihn ein paar Mal und hört dann auf.

### Einer Station antworten, die CQ ruft (Doppelklick)

1. Bei eingeschaltetem **AUTO** **doppelklicke** auf das Rufzeichen einer Station, die CQ ruft (im Text oder im Skimmer).
2. CWK ruft sie: „**RUFZEICHEN DE DEINRUF DEINRUF K**“.
3. Antwortet sie mit dem Rapport, gibt CWK deinen und verabschiedet sich: „**BK R TU UR 599 599 73 DE DEINRUF EE**“.
4. Das QSO kommt ins Log.

### Was du siehst

- Die von AUTO gesendeten Zeilen erscheinen **hellblau** mit „▶“ davor.
- Der laufende Schritt ist im Kasten **grün**; darunter erklärt **What is happening** in einfachen Worten, was CWK gerade tut und was die Abkürzungen bedeuten (CQ, DE, K, UR, BK, 73).
- **Dein Rufzeichen** erscheint jedes Mal **rot**, wenn jemand es sendet.
- Ist CWK nicht sicher, wer geantwortet hat, schreibt es das („maybe: …“) und wartet: stimmt es, doppelklicke auf das Rufzeichen und es geht weiter.

### AUTO anhalten

**Esc** oder **Stop** halten das Senden sofort an und schalten AUTO aus. Auch ein von Hand gedrücktes Makro (außer F1) hält AUTO an. Zum Ausschalten drücke noch einmal **AUTO**.

> Die QSO-Texte sind fest (außer dem CQ, das ist dein Makro F1). AUTO wurde mit dem simulierten Funkgerät ausprobiert: bleib beim ersten Mal in der Nähe des Funkgeräts und halte die Hand auf **Esc**.
""")

DE['icom_bar'] = """### Die Bedienleiste von CWK for ICOM

![Die Leiste von CWK for ICOM](manual/pro/de/pro-icom.png)

CWK for ICOM hat oben eine Leiste, die Yasu JI0VIF eigens für Icom-Funkgeräte gemacht hat:

- **RX BAND**: eine Taste für jedes Band von **160 bis 6 m**. Ein Klick und das Funkgerät geht auf dieses Band, in den CW-Bereich.
- **RX SPAN**: die Bandbreite des Skimmers, **48, 96 oder 192 kHz**.
- **TOOLS**: **DX Alert**, **Pile Up**, **Contest** und **599** (Kapitel 13, 14 und 15).
- **SKIMMER**: die Filter **CQ only** und **New only**, die Taste **ON**, die den Skimmer einschaltet, und **Trust** (Kapitel 12).
- In der obersten Zeile, bei verbundenem Funkgerät: die Frequenz **RX / TX**, **SPLIT** und **DUAL-W**.

### SPLIT bei +1 kHz

Drücke **SPLIT**: das Funkgerät geht in Split und die Sendefrequenz wird die Empfangsfrequenz **plus 1 kHz**. Danach kannst du sie wie immer mit den Pfeilen verschieben. Drücke noch einmal **SPLIT**, um zu Simplex zurückzukehren.

### Dual Watch und Skimmer auf dem SUB-Empfänger (IC-7760)

- **DUAL-W** schaltet das **Dual Watch** des Funkgeräts (MAIN und SUB zusammen) ein und aus.
- Am **IC-7760**, mit Dual Watch an und ohne Split, wählt die Taste **IQ: MAIN / IQ: SUB**, auf welchem Empfänger der Skimmer arbeitet. Mit **IQ: SUB** schaut der Skimmer auf das Band des SUB-Empfängers, den du für sich abstimmen kannst, während du auf MAIN hörst und sendest.
- Schaltest du Split ein oder Dual Watch aus, geht der Skimmer von selbst auf MAIN zurück.

Beim Verbinden stellt CWK for ICOM MAIN und SUB auf **CW** und wählt das Filter **FIL3**.
"""

DE['fix'] = {
    3: _chain(
        _sub("""2. **Dein Funkgerät**: wähle **SunSDR mit ExpertSDR3 (TCI)**, **SunSDR MB1**, **FlexRadio (SmartSDR)** oder **Icom IC-7610 / IC-7760 (USB)**. Zwei Zeilen darunter sagen, was am Funkgerät zu tun ist, und das nötige Feld erscheint:""",
             """2. **Dein Funkgerät**. Jedes Programm zeigt nur seine Funkgeräte: CWK for EESDR **SunSDR mit ExpertSDR3 (TCI)** und **SunSDR MB1**; CWK for ICOM **Icom IC-7610 / IC-7760 (USB)** und **Icom IC-7300 (USB)**; CWK for Flex **FlexRadio (SmartSDR)**. Zwei Zeilen darunter sagen, was am Funkgerät zu tun ist, und das nötige Feld erscheint:"""),
        _sub("CWKey ist kostenlos. Nach einiger", "Nach einiger"),
        _sub("Das Handbuch gibt es in denselben sechs Sprachen.\n\n", ""),
    ),
    25: _sub("CWKey ist **für alle kostenlos** und aus der Leidenschaft für CW entstanden. Wenn es dir gefällt und du es regelmäßig benutzt, denk bitte an einen kleinen Beitrag für den Entwickler: auch eine kleine Geste hilft, es weiterzuentwickeln.",
             "CWK ist aus der Leidenschaft für CW entstanden. Wenn du es nützlich findest, hilft ein Beitrag Ivan IZ0JNY und Yasu JI0VIF, es weiterzuentwickeln."),
    28: _chain(_sessions("Ab 1.2 kannst du **mehrere", "Du kannst **mehrere"), _nomac),
}
DE['add'] = {
    7: DE['icom_bar'],
    11: """### Trust: nur gut dekodierte Zeilen

Die Taste **Trust**, rechts über der Liste, ist **ab Werk an**. Mit Trust zeigt der Skimmer nur gut dekodierte Zeilen: solche mit einem vertrauenswürdigen Rufzeichen (von der verstärkten Engine gelesen oder in der Datenbank gefunden) oder mit Text, der nach der Sicherheit von DeepCW und nach sinnvollen Wörtern lesbar ist. Zeilen mit Rauschen, mit „*“ oder mit verstreuten Buchstaben erscheinen nicht.

Schalte **Trust** aus, wenn du alles sehen willst, was der Skimmer hört, auch die schwächsten und unsichersten Stationen.
""",
    13: """### Der Kasten CONTEST · CQ WW CW

![Der Contest-Kasten](manual/pro/de/pro-contest.png)

Bei eingeschaltetem **Contest** erscheint rechts neben der Liste der Kasten **CONTEST · CQ WW CW**:

- **QSO**: die QSOs seit Beginn des Contests;
- **Mult.**: die Multiplikatoren, also Länder plus CQ-Zonen, Band für Band gezählt;
- **Rate**: die QSOs der letzten Stunde;
- **Punkte**: Punkte mal Multiplikatoren.

Die Zahlen kommen aus dem Log (cwkey.adi). Die Taste **↺** beginnt einen neuen Contest und setzt die Zählung zurück. Schaltest du Contest mehr als 4 Tage nach dem letzten Mal ein, beginnt die Zählung von selbst neu.

Bei eingeschaltetem Contest haben die Rufzeichen die Farben der Multiplikatoren: **grün** neues Land, **gelb** nur neue CQ-Zone, **weiß** kein Multiplikator, **grau** Dupe.
""",
    14: """### Der Kasten DX ALERT

Gibst du in **DX Alert** einen DX ein, erscheint rechts der Kasten **⚠ DX ALERT** mit dem Rufzeichen in großer Schrift. Hört der Skimmer den DX, blinkt der Kasten; **ein Klick** auf den Kasten bringt das Funkgerät auf seine Frequenz.
""",
}
DE['foot'] = """CWK wird ohne Gewähr geliefert. Entwickelt von Ivan IZ0JNY und Yasu JI0VIF, mit IC8TEM (Teile aus IP-TRX-CTRL). DeepCW ist von e04 (MIT-Lizenz, <https://github.com/e04/web-deep-cw-decoder>). cty.dat ist von AD1C (<https://www.country-files.com>). Einige Bilder stammen aus CWKey 1.2 und können leicht abweichen; die als „simuliert“ bezeichneten sind Nachbildungen der Oberfläche. Meldungen: <https://github.com/IZ0JNY/CWKey/issues>"""

# ---------------------------------------------------------------- FRANÇAIS
FR = {}
FR['head'] = """# CWK PRO 1.4 — Manuel d'utilisation

**La famille CWK PRO : CWK for EESDR (SunSDR, SunSDR MB1), CWK for ICOM (IC-7610, IC-7760, IC-7300) et CWK for Flex (FlexRadio). Décodeur, skimmer et manipulateur CW avec le moteur renforcé.**

Version 1.4 · Développé par Ivan IZ0JNY et Yasu JI0VIF, avec IC8TEM · Décodage DeepCW par e04 · <https://github.com/IZ0JNY/CWKey>

![CWK for EESDR 1.4 en mode Skimmer](manual/pro/fr/pro-skimmer.png)"""
FR['index'] = 'Sommaire'
FR['part1'] = 'Partie 1 — Pour commencer'
FR['part2'] = 'Partie 2 — Connecter la radio'
FR['part3'] = 'Partie 3 — Les modes de fonctionnement'
FR['part4'] = 'Partie 4 — Les réglages radio par radio'
FR['part5'] = 'Partie 5 — Divers'
FR['t3'] = 'Premier démarrage : bienvenue, langue, contribution'
FR['t4'] = 'CWK for EESDR : connecter un SunSDR avec ExpertSDR3 (TCI)'
FR['t5'] = "CWK for EESDR : connecter un SunSDR MB1 (TCI + CAT pour l'amplificateur SPE)"
FR['t7'] = 'CWK for ICOM : connecter un IC-7610 ou un IC-7760 (USB)'
FR['t27'] = 'CWK for ICOM : connecter un IC-7300 (USB)'
FR['t6'] = 'CWK for Flex : connecter une FlexRadio (SmartSDR)'
FR['t9'] = "La fenêtre de CWK en un coup d'œil"
FR['t17'] = 'CWK for EESDR : réglages pour SunSDR avec ExpertSDR3 (TCI)'
FR['t18'] = 'CWK for EESDR : réglages pour SunSDR MB1'
FR['t20'] = 'CWK for ICOM : réglages pour IC-7610 / IC-7760'
FR['t19'] = 'CWK for Flex : réglages pour FlexRadio (SmartSDR)'
FR['t25'] = 'Soutenir CWK'
FR['t28'] = 'Plusieurs copies de CWK sur le même PC'

FR['family'] = ('La famille CWK PRO : un programme pour chaque radio', """Depuis la 1.4, CWK n'est plus un seul programme pour toutes les radios. C'est une **famille de trois programmes**, un pour chaque marque de radio. Chacun ne montre que ce dont sa radio a besoin : il est plus simple à installer et à utiliser, et il exploite mieux ce que la radio sait faire.

Les trois ont le même cœur (**CWK Core**) : décodage DeepCW avec le **moteur renforcé**, skimmer, macros, Contest, Pile Up, DX Alert et log. Ce manuel les décrit ensemble. Quand quelque chose ne vaut que pour un programme, le titre du chapitre le dit.

| Programme | Radios | Fichier à télécharger | Dossier d'installation |
|---|---|---|---|
| **CWK for EESDR** | SunSDR2 DX / PRO / QRP avec ExpertSDR3 (TCI), SunSDR MB1 | **CWK-EESDR-Setup.exe** (ou CWK-EESDR.zip) | C:\\Program Files\\CWK EESDR |
| **CWK for ICOM** | Icom IC-7610, IC-7760, IC-7300 | **CWK-ICOM-Setup.exe** (ou CWK-ICOM.zip) | C:\\Program Files\\CWK ICOM |
| **CWK for Flex** | FlexRadio séries 6000 et 8000, Aurora (SmartSDR) | **CWK-Flex-Setup.exe** (ou CWK-Flex.zip) | C:\\Program Files\\CWK Flex |

Téléchargez **seulement le programme de votre radio**. Si vous avez des radios de marques différentes, vous pouvez en installer plusieurs : chacun a son dossier et ne gêne pas les autres.

> **Yaesu FTDX10 et Thetis (Hermes Lite 2, ANAN, Red Pitaya)** : pour l'instant il n'y a pas de programme CWK PRO pour ces radios. Continuez à utiliser **CWKey 1.2**, qui fonctionne comme avant.

### Ce qui reste comme dans CWKey 1.2

- Les **réglages**, les **macros** et le **log des QSO** (cwkey.adi) sont ceux de CWKey 1.2 : si vous venez de la 1.2 vous retrouvez tout, sans rien refaire.
- Les enregistrements, le log et la base des indicatifs restent dans **Documents › CWKey**.
- Décodage, Skimmer, Pile Up, Contest, DX Alert et les macros fonctionnent de la même façon.

### Les versions

Le numéro de version se voit dans le **titre de la fenêtre**, par exemple « CWK for ICOM 1.4 · sviluppato da Ivan IZ0JNY e Yasu JI0VIF ». Les noms des fichiers, eux, sont **toujours les mêmes** (CWK-EESDR-Setup.exe, CWK-ICOM-Setup.exe, CWK-Flex-Setup.exe) : la nouvelle version s'installe par-dessus l'ancienne.
""")

FR['new14'] = ('Les nouveautés de la 1.4', """### Le moteur renforcé (les trois programmes)

Le nouveau moteur de décodage de CWK Core est **toujours actif** : il n'y a rien à activer. Il travaille après DeepCW et aide surtout avec les **signaux faibles** :

1. **Il lit l'indicatif entier**, pas lettre par lettre. Quand une lettre est incertaine, il choisit la lecture qui a du sens : un vrai indicatif de la base SCP (MASTER.SCP, déjà dans le programme), CQ, 5NN.
2. **Il additionne les répétitions** : une station donne son indicatif 2 ou 3 fois. Le moteur met les répétitions ensemble au lieu de les juger une par une.
3. **Il nettoie les parasites impulsionnels (QRN)** avant DeepCW.
4. Le skimmer montre aussi les stations que **seul DeepCW** arrive à lire.

La ligne au-dessus de la liste du skimmer rappelle entre parenthèses que le moteur est actif. Dans les essais avec la radio simulée, avec des signaux 3 dB au-dessus du bruit, le moteur renforcé a lu 39 stations sur 40, l'ancien moteur aucune. Le moteur utilise environ un quart de CPU en plus.

### Trust : seulement les lignes bien décodées (les trois)

À côté des filtres du skimmer il y a le bouton **Trust**, actif par défaut. Il ne montre que les lignes bien décodées : un indicatif fiable ou un texte lisible. Les lignes de bruit et de lettres éparses disparaissent. Désactivez-le pour tout voir (chapitre 12).

### Les cadres à droite (les trois)

- **CONTEST · CQ WW CW** : avec Contest actif, le nombre de QSO, les multiplicateurs, le rythme à l'heure et les points apparaissent à droite (chapitre 14).
- **DX ALERT** : le DX que vous attendez, en grand et clignotant quand il apparaît ; un clic et la radio va sur lui (chapitre 15).
- **599 · NEXT** : en Pile Up, la prochaine station à qui passer le report.

Avec Contest actif, les indicatifs prennent les couleurs des multiplicateurs : **vert** nouveau pays, **jaune** seulement nouvelle zone CQ, **blanc** pas de multiplicateur, **gris** doublon, **orange** le DX.

### AUTO (seulement CWK for EESDR)

Le bouton **AUTO** fait les QSO CW pas à pas comme WSJT-X : il appelle CQ ou répond, passe le report, reçoit celui de l'autre, salue et met le QSO dans le log. Votre indicatif devient **rouge** quand quelqu'un le transmet. Tout est au chapitre 16.

### CWK for ICOM : la barre de commandes de Yasu JI0VIF

CWK for ICOM a sa propre barre : bandes de 160 à 6 m en un clic, largeur du skimmer, Dual Watch, skimmer sur le récepteur SUB de l'IC-7760 et SPLIT à +1 kHz. Tout est au chapitre 7.
""")

FR['install'] = ('Installation', """CWK PRO fonctionne sous **Windows 10 et 11, 64 bits**.

### Avec l'installateur (conseillé)

1. Téléchargez le fichier de votre programme : **CWK-EESDR-Setup.exe**, **CWK-ICOM-Setup.exe** ou **CWK-Flex-Setup.exe** (chapitre 1).
2. Double-cliquez sur le fichier. Si Windows affiche « Windows a protégé votre ordinateur », appuyez sur **Informations complémentaires › Exécuter quand même**.
3. Choisissez la langue de l'installation (italien, anglais ou roumain) et acceptez la licence.
4. Si vous voulez, cochez **Desktop icon**. Appuyez sur **Install**.
5. À la fin laissez **Start CWK for …** coché et appuyez sur **Finish**.

L'installateur met le programme **toujours dans le même dossier** (par exemple **C:\\Program Files\\CWK EESDR**) et crée l'icône dans le menu Démarrer. Pour mettre à jour, installez simplement la nouvelle version par-dessus l'ancienne : **réglages, macros et log restent**. Si le programme est ouvert, l'installateur le ferme tout seul.

Comme le dossier ne change jamais, vous pouvez faire démarrer CWK avec Windows : copiez l'icône du menu Démarrer dans le dossier **Démarrage** (touches **Windows + R**, tapez `shell:startup`, Entrée).

### Sans installer (zip)

1. Téléchargez **CWK-EESDR.zip**, **CWK-ICOM.zip** ou **CWK-Flex.zip**.
2. Ouvrez le zip et extrayez le fichier **.exe** dans un dossier de votre choix.
3. Double-cliquez sur le fichier .exe.

### Pilotes pour les radios Icom

CWK for ICOM a besoin des pilotes d'Icom : le **USB Driver** (port CI-V et audio) et, pour l'IC-7610 et l'IC-7760, le pilote IQ du paquet « USB I/Q Package for HDSDR ». Installez-les **avant** de brancher les câbles (chapitre 7). S'il manque le pilote IQ, CWK for ICOM le dit au démarrage avec un bouton qui ouvre la page d'Icom.

### Désinstaller

**Paramètres de Windows › Applications › CWK for … › Désinstaller**. Les réglages et le log restent sur le PC : si vous réinstallez, vous les retrouvez.
""")

FR['auto'] = ('AUTO : QSO CW guidés (seulement CWK for EESDR)', """**AUTO** vous aide à faire des QSO CW comme WSJT-X le fait en FT8 : CWK émet, écoute, comprend la réponse et passe à l'étape suivante. C'est surtout pour ceux qui apprennent la CW. Le bouton **AUTO** est en haut, à côté de **Décodage**, et n'existe que dans **CWK for EESDR**.

Avant de commencer, saisissez votre indicatif dans **⚙ › Station**.

![AUTO pendant un QSO](manual/pro/fr/pro-auto.png)

> Le cadre **AUTO · QSO** n'existe pour l'instant qu'en italien et en anglais : avec l'interface en français il apparaît en anglais, comme sur l'image.

### Appeler CQ (F1)

1. Appuyez sur **AUTO** : il devient vert et le cadre **AUTO · QSO** avec les 5 étapes apparaît à droite du texte.
2. Appuyez sur **F1** : CWK émet votre macro F1 (par défaut **CQ CQ DE** et votre indicatif **K**) et se met à l'écoute.
3. Quand une station répond avec votre indicatif, CWK la trouve et l'écrit dans la case de l'indicatif. Il passe le report : « **INDICATIF DE VOTREINDICATIF UR 599 599 BK** ».
4. Il attend le report de l'autre, puis salue : « **TU 73 DE VOTREINDICATIF EE** ».
5. Le QSO va **tout seul dans le log**, comme avec **Log QSO**.

Si personne ne répond au CQ, AUTO le répète quelques fois puis s'arrête.

### Répondre à une station qui appelle CQ (double-clic)

1. Avec **AUTO** actif, **double-cliquez** sur l'indicatif d'une station qui appelle CQ (dans le texte ou dans le skimmer).
2. CWK l'appelle : « **INDICATIF DE VOTREINDICATIF VOTREINDICATIF K** ».
3. Quand elle répond avec le report, CWK passe le vôtre et salue : « **BK R TU UR 599 599 73 DE VOTREINDICATIF EE** ».
4. Le QSO va dans le log.

### Ce que vous voyez

- Les lignes émises par AUTO apparaissent en **bleu clair** avec « ▶ » devant.
- L'étape en cours est **verte** dans le cadre ; dessous, **What is happening** explique simplement ce que fait CWK et ce que veulent dire les abréviations (CQ, DE, K, UR, BK, 73).
- **Votre indicatif**, chaque fois que quelqu'un le transmet, apparaît en **rouge**.
- Si CWK n'est pas sûr de qui a répondu, il l'écrit (« maybe: … ») et attend : si c'est juste, double-cliquez sur l'indicatif et il continue.

### Arrêter AUTO

**Échap** ou **Stop** arrêtent tout de suite l'émission et désactivent AUTO. Une macro appuyée à la main (autre que F1) arrête aussi AUTO. Pour le désactiver, appuyez de nouveau sur **AUTO**.

> Les textes du QSO sont fixes (sauf le CQ, qui est votre macro F1). AUTO a été essayé avec la radio simulée : la première fois restez près de la radio et gardez la main sur **Échap**.
""")

FR['icom_bar'] = """### La barre de commandes de CWK for ICOM

![La barre de CWK for ICOM](manual/pro/fr/pro-icom.png)

En haut, CWK for ICOM a une barre faite exprès pour les radios Icom par Yasu JI0VIF :

- **RX BAND** : un bouton pour chaque bande de **160 à 6 m**. Un clic et la radio va sur cette bande, dans la portion CW.
- **RX SPAN** : la largeur de bande du skimmer, **48, 96 ou 192 kHz**.
- **TOOLS** : **DX Alert**, **Pile Up**, **Contest** et **599** (chapitres 13, 14 et 15).
- **SKIMMER** : les filtres **CQ only** et **New only**, le bouton **ON** qui active le skimmer, et **Trust** (chapitre 12).
- Sur la ligne du haut, radio connectée : la fréquence **RX / TX**, **SPLIT** et **DUAL-W**.

### SPLIT à +1 kHz

Appuyez sur **SPLIT** : la radio passe en split et la fréquence d'émission devient la fréquence de réception **plus 1 kHz**. Vous pouvez ensuite la déplacer avec les flèches comme d'habitude. Appuyez de nouveau sur **SPLIT** pour revenir en simplex.

### Dual Watch et skimmer sur le récepteur SUB (IC-7760)

- **DUAL-W** active et désactive le **Dual Watch** de la radio (MAIN et SUB ensemble).
- Sur l'**IC-7760**, avec Dual Watch actif et sans split, le bouton **IQ: MAIN / IQ: SUB** choisit le récepteur sur lequel travaille le skimmer. Avec **IQ: SUB** le skimmer regarde la bande du récepteur SUB, que vous pouvez accorder de son côté, pendant que vous écoutez et émettez sur le MAIN.
- Si vous activez le split ou désactivez le Dual Watch, le skimmer revient tout seul sur le MAIN.

À la connexion, CWK for ICOM met le MAIN et le SUB en **CW** et choisit le filtre **FIL3**.
"""

FR['fix'] = {
    3: _chain(
        _sub("""2. **Votre radio** : choisissez **SunSDR avec ExpertSDR3 (TCI)**, **SunSDR MB1**, **FlexRadio (SmartSDR)** ou **Icom IC-7610 / IC-7760 (USB)**. Deux lignes dessous disent quoi faire sur la radio, et le champ nécessaire apparaît :""",
             """2. **Votre radio**. Chaque programme ne montre que ses radios : CWK for EESDR **SunSDR avec ExpertSDR3 (TCI)** et **SunSDR MB1** ; CWK for ICOM **Icom IC-7610 / IC-7760 (USB)** et **Icom IC-7300 (USB)** ; CWK for Flex **FlexRadio (SmartSDR)**. Deux lignes dessous disent quoi faire sur la radio, et le champ nécessaire apparaît :"""),
        _sub("CWKey est gratuit. Après", "Après"),
        _sub("Le manuel existe dans les mêmes six langues.\n\n", ""),
    ),
    25: _sub("CWKey est **gratuit pour tous** et il est né de la passion pour la CW. S'il vous plaît et que vous l'utilisez régulièrement, pensez à envoyer une petite contribution à celui qui l'a développé : même un petit geste l'aide à grandir.",
             "CWK est né de la passion pour la CW. Si vous le trouvez utile, une contribution aide Ivan IZ0JNY et Yasu JI0VIF à continuer à le développer."),
    28: _chain(_sessions("Depuis la 1.2 vous pouvez", "Vous pouvez"), _nomac),
}
FR['add'] = {
    7: FR['icom_bar'],
    11: """### Trust : seulement les lignes bien décodées

Le bouton **Trust**, à droite au-dessus de la liste, est **actif par défaut**. Avec Trust, le skimmer ne montre que les lignes bien décodées : celles avec un indicatif fiable (lu par le moteur renforcé ou trouvé dans la base) ou avec un texte lisible selon la confiance de DeepCW et des mots qui ont du sens. Les lignes de bruit, avec « * » ou avec des lettres éparses, n'apparaissent pas.

Désactivez **Trust** quand vous voulez voir tout ce que le skimmer entend, même les stations les plus faibles et les plus incertaines.
""",
    13: """### Le cadre CONTEST · CQ WW CW

![Le cadre Contest](manual/pro/fr/pro-contest.png)

Avec **Contest** actif, le cadre **CONTEST · CQ WW CW** apparaît à droite de la liste :

- **QSO** : les QSO faits depuis le début du contest ;
- **Mult.** : les multiplicateurs, c'est-à-dire pays plus zones CQ, comptés bande par bande ;
- **Rate** : les QSO de la dernière heure ;
- **Points** : points multipliés par les multiplicateurs.

Les comptes viennent du log (cwkey.adi). Le bouton **↺** commence un nouveau contest et remet le compte à zéro. Si vous activez Contest plus de 4 jours après la dernière fois, le compte repart tout seul.

Avec Contest actif, les indicatifs prennent les couleurs des multiplicateurs : **vert** nouveau pays, **jaune** seulement nouvelle zone CQ, **blanc** pas de multiplicateur, **gris** doublon.
""",
    14: """### Le cadre DX ALERT

Quand vous saisissez un DX dans **DX Alert**, le cadre **⚠ DX ALERT** avec l'indicatif en grand apparaît à droite. Quand le skimmer entend le DX, le cadre clignote ; **un clic** sur le cadre amène la radio sur sa fréquence.
""",
}
FR['foot'] = """CWK est fourni sans garantie. Développé par Ivan IZ0JNY et Yasu JI0VIF, avec IC8TEM (parties de IP-TRX-CTRL). DeepCW est de e04 (licence MIT, <https://github.com/e04/web-deep-cw-decoder>). cty.dat est de AD1C (<https://www.country-files.com>). Certaines images viennent de CWKey 1.2 et peuvent différer un peu ; celles indiquées comme « simulées » sont des reconstructions de l'interface. Signalements : <https://github.com/IZ0JNY/CWKey/issues>"""

# ---------------------------------------------------------------- ESPAÑOL
ES = {}
ES['head'] = """# CWK PRO 1.4 — Manual de uso

**La familia CWK PRO: CWK for EESDR (SunSDR, SunSDR MB1), CWK for ICOM (IC-7610, IC-7760, IC-7300) y CWK for Flex (FlexRadio). Decodificador, skimmer y manipulador CW con el motor potenciado.**

Versión 1.4 · Desarrollado por Ivan IZ0JNY y Yasu JI0VIF, con IC8TEM · Decodificación DeepCW de e04 · <https://github.com/IZ0JNY/CWKey>

![CWK for EESDR 1.4 en modo Skimmer](manual/pro/es/pro-skimmer.png)"""
ES['index'] = 'Índice'
ES['part1'] = 'Parte 1 — Para empezar'
ES['part2'] = 'Parte 2 — Conectar la radio'
ES['part3'] = 'Parte 3 — Los modos de trabajo'
ES['part4'] = 'Parte 4 — Los ajustes radio por radio'
ES['part5'] = 'Parte 5 — Otros'
ES['t3'] = 'El primer arranque: bienvenida, idioma, contribución'
ES['t4'] = 'CWK for EESDR: conectar un SunSDR con ExpertSDR3 (TCI)'
ES['t5'] = 'CWK for EESDR: conectar un SunSDR MB1 (TCI + CAT para el amplificador SPE)'
ES['t7'] = 'CWK for ICOM: conectar un IC-7610 o un IC-7760 (USB)'
ES['t27'] = 'CWK for ICOM: conectar un IC-7300 (USB)'
ES['t6'] = 'CWK for Flex: conectar una FlexRadio (SmartSDR)'
ES['t9'] = 'La ventana de CWK de un vistazo'
ES['t17'] = 'CWK for EESDR: ajustes para SunSDR con ExpertSDR3 (TCI)'
ES['t18'] = 'CWK for EESDR: ajustes para SunSDR MB1'
ES['t20'] = 'CWK for ICOM: ajustes para IC-7610 / IC-7760'
ES['t19'] = 'CWK for Flex: ajustes para FlexRadio (SmartSDR)'
ES['t25'] = 'Apoyar CWK'
ES['t28'] = 'Varias copias de CWK en el mismo PC'

ES['family'] = ('La familia CWK PRO: un programa para cada radio', """Desde la 1.4 CWK ya no es un único programa para todas las radios. Es una **familia de tres programas**, uno para cada marca de radio. Cada uno muestra solo lo que necesita su radio: es más sencillo de instalar y de usar, y aprovecha mejor lo que la radio sabe hacer.

Los tres tienen el mismo corazón (**CWK Core**): decodificación DeepCW con el **motor potenciado**, skimmer, macros, Contest, Pile Up, DX Alert y log. Este manual los describe juntos. Cuando algo vale solo para un programa, el título del capítulo lo dice.

| Programa | Radios | Archivo para descargar | Carpeta de instalación |
|---|---|---|---|
| **CWK for EESDR** | SunSDR2 DX / PRO / QRP con ExpertSDR3 (TCI), SunSDR MB1 | **CWK-EESDR-Setup.exe** (o CWK-EESDR.zip) | C:\\Program Files\\CWK EESDR |
| **CWK for ICOM** | Icom IC-7610, IC-7760, IC-7300 | **CWK-ICOM-Setup.exe** (o CWK-ICOM.zip) | C:\\Program Files\\CWK ICOM |
| **CWK for Flex** | FlexRadio series 6000 y 8000, Aurora (SmartSDR) | **CWK-Flex-Setup.exe** (o CWK-Flex.zip) | C:\\Program Files\\CWK Flex |

Descarga **solo el programa de tu radio**. Si tienes radios de marcas distintas puedes instalar más de uno: cada uno tiene su carpeta y no molesta a los otros.

> **Yaesu FTDX10 y Thetis (Hermes Lite 2, ANAN, Red Pitaya)**: por ahora no hay un programa CWK PRO para estas radios. Sigue usando **CWKey 1.2**, que funciona como antes.

### Lo que queda igual que en CWKey 1.2

- Los **ajustes**, las **macros** y el **log de QSO** (cwkey.adi) son los de CWKey 1.2: si vienes de la 1.2 lo encuentras todo, sin rehacer nada.
- Las grabaciones, el log y la base de indicativos siguen en **Documentos › CWKey**.
- Decodificar, Skimmer, Pile Up, Contest, DX Alert y las macros funcionan igual.

### Las versiones

El número de versión se ve en el **título de la ventana**, por ejemplo «CWK for ICOM 1.4 · sviluppato da Ivan IZ0JNY e Yasu JI0VIF». Los nombres de los archivos en cambio son **siempre los mismos** (CWK-EESDR-Setup.exe, CWK-ICOM-Setup.exe, CWK-Flex-Setup.exe): la versión nueva se instala encima de la vieja.
""")

ES['new14'] = ('Las novedades de la 1.4', """### El motor potenciado (los tres programas)

El nuevo motor de decodificación de CWK Core está **siempre activo**: no hay nada que activar. Trabaja después de DeepCW y ayuda sobre todo con las **señales débiles**:

1. **Lee el indicativo entero**, no letra por letra. Cuando una letra es dudosa elige la lectura que tiene sentido: un indicativo real de la base SCP (MASTER.SCP, ya dentro del programa), CQ, 5NN.
2. **Suma las repeticiones**: una estación da su indicativo 2 o 3 veces. El motor junta las repeticiones en vez de juzgarlas una por una.
3. **Limpia las interferencias de impulsos (QRN)** antes de DeepCW.
4. En el skimmer aparecen también las estaciones que **solo DeepCW** consigue leer.

La línea encima de la lista del skimmer recuerda entre paréntesis que el motor está activo. En las pruebas con la radio simulada, con señales 3 dB por encima del ruido, el motor potenciado leyó 39 estaciones de 40, el motor viejo ninguna. El motor usa más o menos un cuarto más de CPU.

### Trust: solo las líneas bien decodificadas (los tres)

Junto a los filtros del skimmer está el botón **Trust**, activado de serie. Muestra solo las líneas bien decodificadas: un indicativo fiable o un texto legible. Las líneas de ruido y de letras sueltas desaparecen. Desactívalo para verlo todo (capítulo 12).

### Los recuadros de la derecha (los tres)

- **CONTEST · CQ WW CW**: con Contest activado, a la derecha aparecen el número de QSO, los multiplicadores, el ritmo por hora y los puntos (capítulo 14).
- **DX ALERT**: el DX que esperas, grande y parpadeando cuando aparece; un clic y la radio va a él (capítulo 15).
- **599 · NEXT**: en Pile Up, la próxima estación a la que pasar el reporte.

Con Contest activado los indicativos toman los colores de los multiplicadores: **verde** país nuevo, **amarillo** solo zona CQ nueva, **blanco** sin multiplicador, **gris** duplicado, **naranja** el DX.

### AUTO (solo CWK for EESDR)

El botón **AUTO** hace los QSO CW paso a paso como WSJT-X: llama CQ o contesta, pasa el reporte, recibe el del otro, se despide y pone el QSO en el log. Tu indicativo, cuando alguien lo transmite, se vuelve **rojo**. Todo en el capítulo 16.

### CWK for ICOM: la barra de mandos de Yasu JI0VIF

CWK for ICOM tiene una barra propia: bandas de 160 a 6 m con un clic, anchura del skimmer, Dual Watch, skimmer en el receptor SUB del IC-7760 y SPLIT a +1 kHz. Todo en el capítulo 7.
""")

ES['install'] = ('Instalación', """CWK PRO funciona en **Windows 10 y 11 de 64 bits**.

### Con el instalador (recomendado)

1. Descarga el archivo de tu programa: **CWK-EESDR-Setup.exe**, **CWK-ICOM-Setup.exe** o **CWK-Flex-Setup.exe** (capítulo 1).
2. Haz doble clic en el archivo. Si Windows muestra «Windows protegió su PC», pulsa **Más información › Ejecutar de todas formas**.
3. Elige el idioma de la instalación (italiano, inglés o rumano) y acepta la licencia.
4. Si quieres, marca **Desktop icon**. Pulsa **Install**.
5. Al final deja marcado **Start CWK for …** y pulsa **Finish**.

El instalador pone el programa **siempre en la misma carpeta** (por ejemplo **C:\\Program Files\\CWK EESDR**) y crea el icono en el menú Inicio. Para actualizar basta con instalar la versión nueva encima de la vieja: **ajustes, macros y log se quedan**. Si el programa está abierto, el instalador lo cierra solo.

Como la carpeta no cambia nunca, puedes hacer que CWK arranque con Windows: copia el icono del menú Inicio en la carpeta **Inicio** (teclas **Windows + R**, escribe `shell:startup`, Intro).

### Sin instalar (zip)

1. Descarga **CWK-EESDR.zip**, **CWK-ICOM.zip** o **CWK-Flex.zip**.
2. Abre el zip y extrae el archivo **.exe** en una carpeta que elijas.
3. Haz doble clic en el archivo .exe.

### Drivers para las radios Icom

CWK for ICOM necesita los drivers de Icom: el **USB Driver** (puerto CI-V y audio) y, para IC-7610 e IC-7760, el driver IQ del paquete «USB I/Q Package for HDSDR». Instálalos **antes** de conectar los cables (capítulo 7). Si falta el driver IQ, CWK for ICOM lo dice al arrancar con un botón que abre la página de Icom.

### Desinstalar

**Configuración de Windows › Aplicaciones › CWK for … › Desinstalar**. Los ajustes y el log se quedan en el PC: si vuelves a instalar los encuentras.
""")

ES['auto'] = ('AUTO: QSO CW guiados (solo CWK for EESDR)', """**AUTO** te ayuda a hacer QSO en CW como hace WSJT-X con el FT8: CWK transmite, escucha, entiende la respuesta y pasa al paso siguiente. Sirve sobre todo a quien está aprendiendo CW. El botón **AUTO** está arriba, junto a **Decodificar**, y existe solo en **CWK for EESDR**.

Antes de empezar escribe tu indicativo en **⚙ › Estación**.

![AUTO durante un QSO](manual/pro/es/pro-auto.png)

> El recuadro **AUTO · QSO** de momento está solo en italiano y en inglés: con la interfaz en español aparece en inglés, como en la imagen.

### Llamar CQ (F1)

1. Pulsa **AUTO**: se pone verde y a la derecha del texto aparece el recuadro **AUTO · QSO** con los 5 pasos.
2. Pulsa **F1**: CWK transmite tu macro F1 (de serie **CQ CQ DE** y tu indicativo **K**) y se pone a escuchar.
3. Cuando una estación contesta con tu indicativo, CWK la encuentra y la escribe en la casilla del indicativo. Pasa el reporte: «**INDICATIVO DE TUINDICATIVO UR 599 599 BK**».
4. Espera el reporte del otro y luego se despide: «**TU 73 DE TUINDICATIVO EE**».
5. El QSO va **solo al log**, como con **Log QSO**.

Si después del CQ no contesta nadie, AUTO repite el CQ unas veces y luego se para.

### Contestar a quien llama CQ (doble clic)

1. Con **AUTO** activado, haz **doble clic** en el indicativo de una estación que llama CQ (en el texto o en el skimmer).
2. CWK la llama: «**INDICATIVO DE TUINDICATIVO TUINDICATIVO K**».
3. Cuando te contesta con el reporte, CWK pasa el tuyo y se despide: «**BK R TU UR 599 599 73 DE TUINDICATIVO EE**».
4. El QSO va al log.

### Lo que ves

- Las líneas transmitidas por AUTO aparecen en **azul claro** con «▶» delante.
- El paso en curso está en **verde** en el recuadro; debajo, **What is happening** explica con palabras sencillas qué está haciendo CWK y qué significan las abreviaturas (CQ, DE, K, UR, BK, 73).
- **Tu indicativo**, cada vez que alguien lo transmite, aparece en **rojo**.
- Si CWK no está seguro de quién ha contestado, lo escribe («maybe: …») y espera: si es correcto haz doble clic en el indicativo y sigue.

### Parar AUTO

**Esc** o **Stop** paran enseguida la transmisión y desactivan AUTO. También una macro pulsada a mano (distinta de F1) para AUTO. Para desactivarlo pulsa otra vez **AUTO**.

> Los textos del QSO son fijos (menos el CQ, que es tu macro F1). AUTO se ha probado con la radio simulada: la primera vez quédate cerca de la radio y ten la mano en **Esc**.
""")

ES['icom_bar'] = """### La barra de mandos de CWK for ICOM

![La barra de CWK for ICOM](manual/pro/es/pro-icom.png)

Arriba CWK for ICOM tiene una barra hecha a propósito para las radios Icom por Yasu JI0VIF:

- **RX BAND**: un botón para cada banda de **160 a 6 m**. Un clic y la radio va a esa banda, en el tramo de CW.
- **RX SPAN**: la anchura de banda del skimmer, **48, 96 o 192 kHz**.
- **TOOLS**: **DX Alert**, **Pile Up**, **Contest** y **599** (capítulos 13, 14 y 15).
- **SKIMMER**: los filtros **CQ only** y **New only**, el botón **ON** que activa el skimmer, y **Trust** (capítulo 12).
- En la línea de arriba, con la radio conectada: la frecuencia **RX / TX**, **SPLIT** y **DUAL-W**.

### SPLIT a +1 kHz

Pulsa **SPLIT**: la radio pasa a split y la frecuencia de transmisión se vuelve la de recepción **más 1 kHz**. Luego puedes moverla con las flechas como siempre. Pulsa otra vez **SPLIT** para volver a simplex.

### Dual Watch y skimmer en el receptor SUB (IC-7760)

- **DUAL-W** activa y desactiva el **Dual Watch** de la radio (MAIN y SUB a la vez).
- En el **IC-7760**, con Dual Watch activado y sin split, el botón **IQ: MAIN / IQ: SUB** elige en qué receptor trabaja el skimmer. Con **IQ: SUB** el skimmer mira la banda del receptor SUB, que puedes sintonizar por su cuenta, mientras escuchas y transmites en el MAIN.
- Si activas el split o desactivas el Dual Watch, el skimmer vuelve solo al MAIN.

Al conectarse CWK for ICOM pone en **CW** tanto el MAIN como el SUB y elige el filtro **FIL3**.
"""

ES['fix'] = {
    3: _chain(
        _sub("""2. **Tu radio**: elige **SunSDR con ExpertSDR3 (TCI)**, **SunSDR MB1**, **FlexRadio (SmartSDR)** o **Icom IC-7610 / IC-7760 (USB)**. Dos líneas debajo dicen qué hacer en la radio, y aparece el campo que hace falta:""",
             """2. **Tu radio**. Cada programa muestra solo sus radios: CWK for EESDR **SunSDR con ExpertSDR3 (TCI)** y **SunSDR MB1**; CWK for ICOM **Icom IC-7610 / IC-7760 (USB)** e **Icom IC-7300 (USB)**; CWK for Flex **FlexRadio (SmartSDR)**. Dos líneas debajo dicen qué hacer en la radio, y aparece el campo que hace falta:"""),
        _sub("CWKey es gratuito. Después", "Después"),
        _sub("El manual está disponible en los mismos seis idiomas.\n\n", ""),
    ),
    25: _sub("CWKey es **gratuito para todos** y nace de la pasión por el CW. Si te gusta y lo usas con regularidad, considera enviar una pequeña contribución a quien lo ha desarrollado: hasta un pequeño gesto ayuda a que crezca.",
             "CWK nace de la pasión por el CW. Si te resulta útil, una contribución ayuda a Ivan IZ0JNY y Yasu JI0VIF a seguir desarrollándolo."),
    28: _chain(_sessions("Desde la 1.2 puedes", "Puedes"), _nomac),
}
ES['add'] = {
    7: ES['icom_bar'],
    11: """### Trust: solo las líneas bien decodificadas

El botón **Trust**, a la derecha encima de la lista, está **activado de serie**. Con Trust el skimmer muestra solo las líneas bien decodificadas: las que tienen un indicativo fiable (leído por el motor potenciado o encontrado en la base) o un texto legible según la confianza de DeepCW y palabras que tienen sentido. Las líneas de ruido, con «*» o con letras sueltas, no aparecen.

Desactiva **Trust** cuando quieras ver todo lo que oye el skimmer, también las estaciones más débiles y dudosas.
""",
    13: """### El recuadro CONTEST · CQ WW CW

![El recuadro Contest](manual/pro/es/pro-contest.png)

Con **Contest** activado, a la derecha de la lista aparece el recuadro **CONTEST · CQ WW CW**:

- **QSO**: los QSO hechos desde el inicio del concurso;
- **Mult.**: los multiplicadores, es decir países más zonas CQ, contados banda por banda;
- **Rate**: los QSO de la última hora;
- **Puntos**: puntos por multiplicadores.

Las cuentas salen del log (cwkey.adi). El botón **↺** empieza un concurso nuevo y pone la cuenta a cero. Si activas Contest más de 4 días después de la última vez, la cuenta vuelve a empezar sola.

Con Contest activado los indicativos toman los colores de los multiplicadores: **verde** país nuevo, **amarillo** solo zona CQ nueva, **blanco** sin multiplicador, **gris** duplicado.
""",
    14: """### El recuadro DX ALERT

Cuando escribes un DX en **DX Alert**, a la derecha aparece el recuadro **⚠ DX ALERT** con el indicativo en grande. Cuando el skimmer oye el DX el recuadro parpadea; **un clic** en el recuadro lleva la radio a su frecuencia.
""",
}
ES['foot'] = """CWK se entrega sin garantías. Desarrollado por Ivan IZ0JNY y Yasu JI0VIF, con IC8TEM (partes de IP-TRX-CTRL). DeepCW es de e04 (licencia MIT, <https://github.com/e04/web-deep-cw-decoder>). cty.dat es de AD1C (<https://www.country-files.com>). Algunas imágenes vienen de CWKey 1.2 y pueden tener pequeñas diferencias; las indicadas como «simuladas» son reconstrucciones de la interfaz. Avisos: <https://github.com/IZ0JNY/CWKey/issues>"""

# ---------------------------------------------------------------- РУССКИЙ
RU = {}
RU['head'] = """# CWK PRO 1.4 — Руководство пользователя

**Семейство CWK PRO: CWK for EESDR (SunSDR, SunSDR MB1), CWK for ICOM (IC-7610, IC-7760, IC-7300) и CWK for Flex (FlexRadio). Декодер CW, скиммер и манипулятор с усиленным движком.**

Версия 1.4 · Разработчики Ivan IZ0JNY и Yasu JI0VIF, при участии IC8TEM · Декодирование DeepCW от e04 · <https://github.com/IZ0JNY/CWKey>

![CWK for EESDR 1.4 в режиме Skimmer](manual/pro/ru/pro-skimmer.png)"""
RU['index'] = 'Содержание'
RU['part1'] = 'Часть 1 — Начало работы'
RU['part2'] = 'Часть 2 — Подключение трансивера'
RU['part3'] = 'Часть 3 — Режимы работы'
RU['part4'] = 'Часть 4 — Настройки для каждого трансивера'
RU['part5'] = 'Часть 5 — Прочее'
RU['t3'] = 'Первый запуск: приветствие, язык, поддержка'
RU['t4'] = 'CWK for EESDR: подключение SunSDR с ExpertSDR3 (TCI)'
RU['t5'] = 'CWK for EESDR: подключение SunSDR MB1 (TCI + CAT для усилителя SPE)'
RU['t7'] = 'CWK for ICOM: подключение IC-7610 или IC-7760 (USB)'
RU['t27'] = 'CWK for ICOM: подключение IC-7300 (USB)'
RU['t6'] = 'CWK for Flex: подключение FlexRadio (SmartSDR)'
RU['t9'] = 'Окно CWK с первого взгляда'
RU['t17'] = 'CWK for EESDR: настройки для SunSDR с ExpertSDR3 (TCI)'
RU['t18'] = 'CWK for EESDR: настройки для SunSDR MB1'
RU['t20'] = 'CWK for ICOM: настройки для IC-7610 / IC-7760'
RU['t19'] = 'CWK for Flex: настройки для FlexRadio (SmartSDR)'
RU['t25'] = 'Поддержать CWK'
RU['t28'] = 'Несколько копий CWK на одном ПК'

RU['family'] = ('Семейство CWK PRO: своя программа для каждого трансивера', """С версии 1.4 CWK — это уже не одна программа для всех трансиверов. Это **семейство из трёх программ**, по одной на каждую марку трансивера. Каждая показывает только то, что нужно её трансиверу: её проще установить и проще с ней работать, и она лучше использует возможности трансивера.

У всех трёх одно сердце (**CWK Core**): декодирование DeepCW с **усиленным движком**, скиммер, макросы, Contest, Pile Up, DX Alert и журнал. Это руководство описывает их вместе. Если что-то относится только к одной программе, это сказано в названии главы.

| Программа | Трансиверы | Файл для скачивания | Папка установки |
|---|---|---|---|
| **CWK for EESDR** | SunSDR2 DX / PRO / QRP с ExpertSDR3 (TCI), SunSDR MB1 | **CWK-EESDR-Setup.exe** (или CWK-EESDR.zip) | C:\\Program Files\\CWK EESDR |
| **CWK for ICOM** | Icom IC-7610, IC-7760, IC-7300 | **CWK-ICOM-Setup.exe** (или CWK-ICOM.zip) | C:\\Program Files\\CWK ICOM |
| **CWK for Flex** | FlexRadio серий 6000 и 8000, Aurora (SmartSDR) | **CWK-Flex-Setup.exe** (или CWK-Flex.zip) | C:\\Program Files\\CWK Flex |

Скачайте **только программу для своего трансивера**. Если у вас трансиверы разных марок, можно установить несколько программ: у каждой своя папка, и они не мешают друг другу.

> **Yaesu FTDX10 и Thetis (Hermes Lite 2, ANAN, Red Pitaya)**: пока программы CWK PRO для этих трансиверов нет. Продолжайте пользоваться **CWKey 1.2**, она работает как раньше.

### Что осталось как в CWKey 1.2

- **Настройки**, **макросы** и **журнал связей** (cwkey.adi) — те же, что в CWKey 1.2: перейдя с 1.2, вы найдёте всё на месте, ничего не нужно настраивать заново.
- Записи, журнал и база позывных остаются в **Документы › CWKey**.
- Декодер, Skimmer, Pile Up, Contest, DX Alert и макросы работают так же.

### Версии

Номер версии виден в **заголовке окна**, например «CWK for ICOM 1.4 · sviluppato da Ivan IZ0JNY e Yasu JI0VIF». Имена файлов при этом **всегда одни и те же** (CWK-EESDR-Setup.exe, CWK-ICOM-Setup.exe, CWK-Flex-Setup.exe): новая версия устанавливается поверх старой.
""")

RU['new14'] = ('Что нового в 1.4', """### Усиленный движок (все три программы)

Новый движок декодирования CWK Core **всегда включён**: включать ничего не нужно. Он работает после DeepCW и помогает прежде всего со **слабыми сигналами**:

1. **Он читает позывной целиком**, а не по буквам. Если буква сомнительна, он выбирает прочтение, которое имеет смысл: настоящий позывной из базы SCP (MASTER.SCP, уже встроена в программу), CQ, 5NN.
2. **Он складывает повторы**: станция передаёт свой позывной 2 или 3 раза. Движок объединяет повторы, а не оценивает каждый по отдельности.
3. **Он убирает импульсные помехи (QRN)** до DeepCW.
4. В скиммере появляются и станции, которые может прочитать **только DeepCW**.

Строка над списком скиммера напоминает в скобках, что движок включён. В испытаниях с имитацией трансивера, при сигналах на 3 дБ выше шума, усиленный движок прочитал 39 станций из 40, а старый — ни одной. Движок нагружает процессор примерно на четверть больше.

### Trust: только хорошо декодированные строки (все три)

Рядом с фильтрами скиммера есть кнопка **Trust**, по умолчанию включённая. Она показывает только хорошо декодированные строки: с надёжным позывным или с читаемым текстом. Строки шума и разрозненных букв исчезают. Выключите её, чтобы видеть всё (гл. 12).

### Панели справа (все три)

- **CONTEST · CQ WW CW**: при включённом Contest справа появляются число связей, множители, темп в час и очки (гл. 14).
- **DX ALERT**: DX, которого вы ждёте, — крупно и мигая, когда он появляется; один щелчок — и трансивер переходит на него (гл. 15).
- **599 · NEXT**: в Pile Up — следующая станция, которой передать рапорт.

При включённом Contest позывные окрашиваются по множителям: **зелёный** новая страна, **жёлтый** только новая зона CQ, **белый** без множителя, **серый** повтор, **оранжевый** DX.

### AUTO (только CWK for EESDR)

Кнопка **AUTO** проводит связи CW шаг за шагом, как WSJT-X: зовёт CQ или отвечает, передаёт рапорт, принимает рапорт корреспондента, прощается и заносит связь в журнал. Ваш позывной становится **красным**, когда его кто-то передаёт. Всё — в гл. 16.

### CWK for ICOM: панель управления от Yasu JI0VIF

У CWK for ICOM своя панель: диапазоны от 160 до 6 м одним щелчком, ширина скиммера, Dual Watch, скиммер на приёмнике SUB у IC-7760 и SPLIT на +1 кГц. Всё — в гл. 7.
""")

RU['install'] = ('Установка', """CWK PRO работает в **Windows 10 и 11, 64 бит**.

### С установщиком (рекомендуется)

1. Скачайте файл своей программы: **CWK-EESDR-Setup.exe**, **CWK-ICOM-Setup.exe** или **CWK-Flex-Setup.exe** (гл. 1).
2. Дважды щёлкните по файлу. Если Windows покажет «Система Windows защитила ваш компьютер», нажмите **Подробнее › Выполнить в любом случае**.
3. Выберите язык установки (итальянский, английский или румынский) и примите лицензию.
4. По желанию отметьте **Desktop icon**. Нажмите **Install**.
5. В конце оставьте отмеченным **Start CWK for …** и нажмите **Finish**.

Установщик всегда кладёт программу **в одну и ту же папку** (например **C:\\Program Files\\CWK EESDR**) и создаёт значок в меню «Пуск». Для обновления просто установите новую версию поверх старой: **настройки, макросы и журнал сохраняются**. Если программа открыта, установщик сам её закроет.

Поскольку папка никогда не меняется, CWK можно запускать вместе с Windows: скопируйте значок из меню «Пуск» в папку **Автозагрузка** (клавиши **Windows + R**, введите `shell:startup`, Enter).

### Без установки (zip)

1. Скачайте **CWK-EESDR.zip**, **CWK-ICOM.zip** или **CWK-Flex.zip**.
2. Откройте zip и извлеките файл **.exe** в любую папку.
3. Дважды щёлкните по файлу .exe.

### Драйверы для трансиверов Icom

CWK for ICOM нужны драйверы Icom: **USB Driver** (порт CI-V и звук) и, для IC-7610 и IC-7760, драйвер IQ из пакета «USB I/Q Package for HDSDR». Установите их **до** подключения кабелей (гл. 7). Если драйвера IQ нет, CWK for ICOM сообщит об этом при запуске и покажет кнопку, открывающую страницу Icom.

### Удаление

**Параметры Windows › Приложения › CWK for … › Удалить**. Настройки и журнал остаются на ПК: при повторной установке вы их найдёте.
""")

RU['auto'] = ('AUTO: связи CW с подсказками (только CWK for EESDR)', """**AUTO** помогает проводить связи CW так, как WSJT-X делает это в FT8: CWK передаёт, слушает, понимает ответ и переходит к следующему шагу. Это прежде всего для тех, кто учится CW. Кнопка **AUTO** находится вверху, рядом с **Декодер**, и есть только в **CWK for EESDR**.

Перед началом впишите свой позывной в **⚙ › Станция**.

![AUTO во время связи](manual/pro/ru/pro-auto.png)

> Панель **AUTO · QSO** пока есть только на итальянском и английском: при русском интерфейсе она показывается по-английски, как на картинке.

### Позвать CQ (F1)

1. Нажмите **AUTO**: кнопка станет зелёной, и справа от текста появится панель **AUTO · QSO** с 5 шагами.
2. Нажмите **F1**: CWK передаст ваш макрос F1 (по умолчанию **CQ CQ DE**, ваш позывной и **K**) и начнёт слушать.
3. Когда станция ответит с вашим позывным, CWK найдёт её и впишет в поле позывного. Передаст рапорт: «**ПОЗЫВНОЙ DE ВАШПОЗЫВНОЙ UR 599 599 BK**».
4. Дождётся рапорта корреспондента и попрощается: «**TU 73 DE ВАШПОЗЫВНОЙ EE**».
5. Связь **сама попадёт в журнал**, как при **Log QSO**.

Если на CQ никто не ответил, AUTO повторит его несколько раз и остановится.

### Ответить станции, зовущей CQ (двойной щелчок)

1. При включённом **AUTO** **дважды щёлкните** по позывному станции, зовущей CQ (в тексте или в скиммере).
2. CWK позовёт её: «**ПОЗЫВНОЙ DE ВАШПОЗЫВНОЙ ВАШПОЗЫВНОЙ K**».
3. Когда она ответит с рапортом, CWK передаст ваш и попрощается: «**BK R TU UR 599 599 73 DE ВАШПОЗЫВНОЙ EE**».
4. Связь попадёт в журнал.

### Что вы видите

- Строки, переданные AUTO, показаны **голубым** со знаком «▶» впереди.
- Текущий шаг на панели — **зелёный**; ниже **What is happening** простыми словами объясняет, что делает CWK и что значат сокращения (CQ, DE, K, UR, BK, 73).
- **Ваш позывной** каждый раз, когда его кто-то передаёт, показан **красным**.
- Если CWK не уверен, кто ответил, он пишет об этом («maybe: …») и ждёт: если верно, дважды щёлкните по позывному, и он продолжит.

### Остановить AUTO

**Esc** или **Stop** сразу прекращают передачу и выключают AUTO. Макрос, нажатый вручную (кроме F1), тоже останавливает AUTO. Чтобы выключить его, снова нажмите **AUTO**.

> Тексты связи фиксированы (кроме CQ — это ваш макрос F1). AUTO проверен с имитацией трансивера: в первый раз будьте рядом с трансивером и держите руку на **Esc**.
""")

RU['icom_bar'] = """### Панель управления CWK for ICOM

![Панель CWK for ICOM](manual/pro/ru/pro-icom.png)

Вверху у CWK for ICOM есть панель, которую Yasu JI0VIF сделал специально для трансиверов Icom:

- **RX BAND**: кнопка для каждого диапазона от **160 до 6 м**. Один щелчок — и трансивер переходит на этот диапазон, в участок CW.
- **RX SPAN**: полоса скиммера, **48, 96 или 192 кГц**.
- **TOOLS**: **DX Alert**, **Pile Up**, **Contest** и **599** (гл. 13, 14 и 15).
- **SKIMMER**: фильтры **CQ only** и **New only**, кнопка **ON**, включающая скиммер, и **Trust** (гл. 12).
- В верхней строке, при подключённом трансивере: частота **RX / TX**, **SPLIT** и **DUAL-W**.

### SPLIT на +1 кГц

Нажмите **SPLIT**: трансивер переходит в сплит, и частота передачи становится частотой приёма **плюс 1 кГц**. Потом её можно сдвигать стрелками, как обычно. Нажмите **SPLIT** ещё раз, чтобы вернуться в симплекс.

### Dual Watch и скиммер на приёмнике SUB (IC-7760)

- **DUAL-W** включает и выключает **Dual Watch** трансивера (MAIN и SUB вместе).
- На **IC-7760**, при включённом Dual Watch и без сплита, кнопка **IQ: MAIN / IQ: SUB** выбирает, на каком приёмнике работает скиммер. С **IQ: SUB** скиммер смотрит диапазон приёмника SUB, который можно настраивать отдельно, а вы слушаете и передаёте на MAIN.
- Если включить сплит или выключить Dual Watch, скиммер сам вернётся на MAIN.

При подключении CWK for ICOM ставит MAIN и SUB в **CW** и выбирает фильтр **FIL3**.
"""

RU['fix'] = {
    3: _chain(
        _sub("""2. **Ваш трансивер**: выберите **SunSDR с ExpertSDR3 (TCI)**, **SunSDR MB1**, **FlexRadio (SmartSDR)** или **Icom IC-7610 / IC-7760 (USB)**. Две строки ниже подсказывают, что сделать на трансивере, и появляется нужное поле:""",
             """2. **Ваш трансивер**. Каждая программа показывает только свои трансиверы: CWK for EESDR — **SunSDR с ExpertSDR3 (TCI)** и **SunSDR MB1**; CWK for ICOM — **Icom IC-7610 / IC-7760 (USB)** и **Icom IC-7300 (USB)**; CWK for Flex — **FlexRadio (SmartSDR)**. Две строки ниже подсказывают, что сделать на трансивере, и появляется нужное поле:"""),
        _sub("CWKey бесплатен. После", "После"),
        _sub("(гл. 24)", "(гл. 25)"),
        _sub("Руководство есть на тех же шести языках.\n\n", ""),
    ),
    25: _sub("CWKey **бесплатен для всех** и родился из любви к CW. Если он вам нравится и вы пользуетесь им регулярно, пожалуйста, подумайте о небольшом взносе разработчику: даже маленький жест помогает развивать программу.",
             "CWK родился из любви к CW. Если он вам полезен, взнос помогает Ivan IZ0JNY и Yasu JI0VIF развивать его дальше."),
    28: _chain(_sessions("С версии 1.2 можно", "Можно"), _nomac),
}
RU['add'] = {
    7: RU['icom_bar'],
    11: """### Trust: только хорошо декодированные строки

Кнопка **Trust**, справа над списком, **по умолчанию включена**. С Trust скиммер показывает только хорошо декодированные строки: с надёжным позывным (прочитанным усиленным движком или найденным в базе) или с текстом, читаемым по уверенности DeepCW и по осмысленным словам. Строки шума, со «*» или с разрозненными буквами не показываются.

Выключите **Trust**, когда хотите видеть всё, что слышит скиммер, даже самые слабые и сомнительные станции.
""",
    13: """### Панель CONTEST · CQ WW CW

![Панель Contest](manual/pro/ru/pro-contest.png)

При включённом **Contest** справа от списка появляется панель **CONTEST · CQ WW CW**:

- **QSO**: связи с начала соревнования;
- **Множ.**: множители, то есть страны плюс зоны CQ, по каждому диапазону;
- **Rate**: связи за последний час;
- **Очки**: очки, умноженные на множители.

Счёт берётся из журнала (cwkey.adi). Кнопка **↺** начинает новое соревнование и обнуляет счёт. Если включить Contest больше чем через 4 дня после прошлого раза, счёт начнётся заново сам.

При включённом Contest позывные окрашиваются по множителям: **зелёный** новая страна, **жёлтый** только новая зона CQ, **белый** без множителя, **серый** повтор.
""",
    14: """### Панель DX ALERT

Когда вы вписываете DX в **DX Alert**, справа появляется панель **⚠ DX ALERT** с крупным позывным. Когда скиммер слышит DX, панель мигает; **один щелчок** по панели переводит трансивер на его частоту.
""",
}
RU['foot'] = """CWK поставляется без гарантий. Разработчики Ivan IZ0JNY и Yasu JI0VIF, при участии IC8TEM (части из IP-TRX-CTRL). DeepCW — автор e04 (лицензия MIT, <https://github.com/e04/web-deep-cw-decoder>). cty.dat — автор AD1C (<https://www.country-files.com>). Некоторые картинки взяты из CWKey 1.2 и могут немного отличаться; отмеченные как «имитация» — реконструкции интерфейса. Сообщения об ошибках: <https://github.com/IZ0JNY/CWKey/issues>"""

MORE = {'de': DE, 'fr': FR, 'es': ES, 'ru': RU}
