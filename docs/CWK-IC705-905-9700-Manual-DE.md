# CWK for IC-705 / IC-905 / IC-9700 1.9 — Benutzerhandbuch

**CW-Decoder, Skimmer und Keyer für die Icom IC-705, IC-905 und IC-9700, mit einem einzigen USB-Kabel.**

Version 1.9 · Entwickelt von Ivan IZ0JNY, Yasu JI0VIF und Daniel DA6NEL, mit IC8TEM · DeepCW-Dekodierung von e04 · <https://github.com/IZ0JNY/CWKey>

![CWK for IC-705 / IC-905 / IC-9700 im Skimmer-Modus](manual/ic705/de/ic705-skimmer.png)

<div class="toc" markdown="1">

**Inhalt**

**Teil 1 — Erste Schritte**

1\. CWK for IC-705 / IC-905 / IC-9700: was es macht  
2\. Installation  
3\. Die IC-705 anschließen  
4\. Die IC-905 anschließen  
5\. Die IC-9700 anschließen  
6\. Ohne Kabel: WLAN und Netzwerk (LAN)  
7\. CWK für Mikrowellen-Funker: Transverter  
8\. Erster Start: Rufzeichen, Funkgerät, Sprache, Beitrag  

**Teil 2 — CWK benutzen**

9\. Das CWK-Fenster auf einen Blick  
10\. Dekodieren: eine Station hören und dekodieren  
11\. Skimmer: alle Stationen im Filter  
12\. Pile Up: einen DX im Split arbeiten  
13\. Contest: Enter, Contest-Makros und laufende Nummern  
14\. DX Alert: Meldung, wenn ein DX auftaucht  
15\. Senden und Makros  
16\. Log QSO, Log4OM und DX-Cluster  

**Teil 3 — Einstellungen und Hilfe**

17\. Einstellungen (⚙)  
18\. Tastenkürzel und Maus  
19\. Häufige Probleme  
20\. Ein Problem melden und das Protokoll schicken  
21\. CWK unterstützen  

</div>

<div class="pb"></div>

# Teil 1 — Erste Schritte

## 1. CWK for IC-705 / IC-905 / IC-9700: was es macht

**CWK for IC-705 / IC-905 / IC-9700** ist die CWK-Version, die **nur für die Icom IC-705, IC-905 und IC-9700** gemacht ist. Beim ersten Start wählst du, welche der drei du hast. Sie verbindet sich mit dem Funkgerät über **ein einziges USB-Kabel** und macht drei Dinge:

- sie **dekodiert** das CW der Station, die du gerade hörst, Buchstabe für Buchstabe, mit dem neuronalen Netz **DeepCW** und der **verstärkten Engine**, die ganze Rufzeichen liest, auch wenn sie schwach sind;
- mit dem **Skimmer** listet sie alle Stationen auf, die sie hört, mit Rufzeichen, Land, Geschwindigkeit und Text;
- sie **sendet** CW mit den Makros F1–F8 und der Textzeile und benutzt dafür den Keyer des Funkgeräts.

### Gut zu wissen: IC-705, IC-905 und IC-9700 senden dem PC nur Audio

IC-705, IC-905 und IC-9700 haben keinen **I/Q**-Ausgang (den zum Beispiel die IC-7610 oder die SunSDR haben). Über das USB-Kabel senden sie nur das **Empfangs-Audio**. Deshalb:

- sehen Dekodierung und Skimmer **nur die Stationen im Filter des Funkgeräts**, etwa **3 kHz** um die Frequenz;
- zeigt das **Panorama** oben im Skimmer **nur diesen Ausschnitt** (etwa 3,5 kHz): was du siehst, dekodiert CWK. Für andere Stationen drehst du am Knopf oder wechselst die Frequenz.

Bist du **Mikrowellen-Funker**? Dies ist auch die Version **für Mikrowellen-Funker**: mit der Taste **XVTR** und den Transverter-Offsets arbeitet CWK bis 241 GHz und zeigt die echte Frequenz (Kapitel 7).

Damit der dekodierte Bereich so breit wie möglich ist, nimm im Funkgerät das breiteste CW-Filter (FIL1).

### Was du brauchst

- Einen PC mit **Windows 10 oder 11, 64 Bit**.
- Die **IC-705** mit einem **USB-Datenkabel** (Micro-USB auf der Seite des Funkgeräts), die **IC-905** mit einem **USB-C**-Datenkabel am Controller oder die **IC-9700** mit einem USB-A-B-Kabel (wie beim Drucker). Manche Kabel laden nur: mit diesen sieht der PC das Funkgerät nicht.
- Den **USB Driver** von Icom für dein Funkgerät (Kapitel 3, 4 und 5).

## 2. Installation

### Mit dem Installer (empfohlen)

1. Lade **CWK-IC705-905-9700-Setup.exe** herunter.
2. Doppelklicke auf die Datei. Wenn Windows «Der Computer wurde durch Windows geschützt» zeigt, drücke **Weitere Informationen › Trotzdem ausführen**.
3. Wähle die Sprache der Installation und nimm die Lizenz an.
4. Wenn du möchtest, setze den Haken bei **Desktop-Symbol**. Drücke **Installieren**.
5. Lass am Ende **CWK for IC-705 / IC-905 / IC-9700 starten** angehakt und drücke **Fertigstellen**.

Der Installer legt das Programm **immer in denselben Ordner**, **C:\Program Files\CWK IC705-905-9700**, und erstellt das Symbol **CWK for IC-705 - IC-905 - IC-9700** im Startmenü. Zum Aktualisieren installierst du einfach die neue Version über die alte: **Einstellungen, Makros und Log bleiben erhalten**. Ist das Programm offen, schließt der Installer es selbst.

Weil sich der Ordner nie ändert, kannst du CWK mit Windows starten lassen: kopiere das Symbol aus dem Startmenü in den Ordner **Autostart** (**Windows + R**, `shell:startup` eingeben, Enter).

### Ohne Installation (Zip)

1. Lade **CWK-IC705-905-9700.zip** herunter.
2. Öffne das Zip und entpacke **CWK-IC705-905-9700.exe** in einen Ordner deiner Wahl.
3. Doppelklicke auf **CWK-IC705-905-9700.exe**.

### Deinstallieren

**Windows-Einstellungen › Apps › CWK for IC-705 / IC-905 / IC-9700 › Deinstallieren**. Einstellungen und Log bleiben auf dem PC: wenn du neu installierst, findest du sie wieder.

## 3. Die IC-705 anschließen

### 1. Der Icom-Treiber

1. Suche auf der Icom-Website **IC-705 › Support › Downloads** und lade den **USB Driver** herunter (denselben, den man für WSJT-X oder Firmware-Updates braucht).
2. Installiere ihn, **bevor** du das Kabel anschließt.
3. Stecke das USB-Kabel in die Buchse **[micro USB]** der IC-705 und schalte das Funkgerät ein.

Windows sieht zwei COM-Ports, **IC-705 Serial Port A (CI-V)** und **IC-705 Serial Port B**, und eine Soundkarte **USB Audio CODEC**. CWK benutzt Port **A** und die Soundkarte: es findet sie selbst.

### 2. Im Funkgerät

Mit den Werkseinstellungen der IC-705 gibt es **nur eine Sache zu prüfen**:

| Wo | Eintrag | Wert |
|---|---|---|
| MENU › SET › Connectors › USB AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **A4h** (Werkseinstellung) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (Werkseinstellung) |
| Taste **BK-IN** des Funkgeräts | Break-in | **SEMI** oder **FULL**. Ist es aus, schaltet CWK vor dem Senden selbst SEMI ein |

Wenn du die CI-V-Adresse geändert hast, musst du sie nicht zurückstellen: CWK findet das Funkgerät auch mit einer anderen Adresse. Anders als die IC-7300 braucht die IC-705 **weder** «CI-V USB Port» noch «CI-V USB Baud Rate»: ihr USB-Port ist immer schnell.

### 3. In CWK

1. Öffne CWK. Beim ersten Start gibst du dein Rufzeichen ein und wählst als Funkgerät **Icom IC-705** (Kapitel 8).
2. CWK sucht das Funkgerät selbst: oben links wird die **LED «Verbunden»** grün und darunter erscheint **IC-705**. Daneben steht groß die Frequenz.
3. Beim Verbinden schaltet CWK das Funkgerät auf **CW** und liest Keyer-Geschwindigkeit und Tonhöhe.

![CWK mit der IC-705 verbunden](manual/ic705/de/ic705-decodifica.png)

### Die Bandtasten der IC-705

Unter der Frequenz wechselt die Zeile **RX BAND** das Band mit einem Klick: **160m, 80m, 40m, 30m, 20m, 17m, 15m, 12m, 10m, 6m, 2m** und **70cm**. Jede Taste **kehrt zur letzten Frequenz zurück, die du auf diesem Band benutzt hast**; beim ersten Mal geht sie genau an den Bandanfang (1810, 3500, 7000, 10100, 14000, 18068, 21000, 24890, 28000, 50000, 144000, 432000 kHz). Die Taste des Bandes, auf dem du bist, leuchtet.

![Die Bandtasten mit der IC-705, auf 70 cm](manual/ic705/de/ic705-banda-70cm.png)

Bleibt der Punkt grau, fahre mit der Maus darüber: es erscheint Schritt für Schritt, was zu prüfen ist (siehe auch Kapitel 19).

### Die IC-705 auch mit einem anderen Programm benutzen

Einen COM-Port kann **immer nur ein Programm** offen halten. Benutzt du auch einen Logger oder WSJT-X am selben Port, schließe ihn, bevor du CWK öffnest (oder verbinde den Logger über UDP mit CWK, Kapitel 16).

## 4. Die IC-905 anschließen

Die IC-905 arbeitet **nur ab 144 MHz aufwärts**: 2 m, 70 cm, 23 cm, 13 cm, 6 cm und, mit der Option CX-10G, 3 cm (10 GHz). Kein KW. Das Kabel kommt an den **Controller** RC-905, nicht an die HF-Einheit.

### 1. Der Icom-Treiber

1. Suche auf der Icom-Website **IC-905 › Support › Downloads** und lade den **USB Driver** herunter.
2. Installiere ihn, **bevor** du das Kabel anschließt.
3. Stecke ein **USB-C-Datenkabel** in die Buchse **[USB]** (Typ C) des Controllers und schalte das Funkgerät ein.

Windows sieht zwei COM-Ports, **IC-905 Serial Port A (CI-V)** und **IC-905 Serial Port B**, und eine Soundkarte **USB Audio CODEC**. CWK benutzt Port **A** und die Soundkarte: es findet sie selbst.

### 2. Im Funkgerät

| Wo | Eintrag | Wert |
|---|---|---|
| MENU › SET › Connectors › USB/AV-OUT AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **ACh** (Werkseinstellung) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (Werkseinstellung) |
| Taste **BK-IN** des Funkgeräts | Break-in | **SEMI** oder **FULL**. Ist es aus, schaltet CWK vor dem Senden selbst SEMI ein |

### 3. In CWK

1. Öffne CWK. Beim ersten Start gibst du dein Rufzeichen ein und wählst als Funkgerät **Icom IC-905** (Kapitel 8). Hattest du die 705 gewählt: **⚙ › Verbindung › Funkgerätetyp › Icom IC-905** und **Speichern**.
2. Oben links wird die **LED «Verbunden»** grün und darunter erscheint **IC-905**.
3. CWK schaltet das Funkgerät auf **CW** und liest Keyer-Geschwindigkeit und Tonhöhe.

### Die Bandtasten der IC-905

Mit der IC-905 zeigt die Zeile **RX BAND** nur ihre Bänder: **2m**, **70cm**, **23cm**, **13cm**, **6cm** und **3cm**. Jede Taste kehrt zur letzten auf diesem Band benutzten Frequenz zurück; beim ersten Mal geht sie genau an den Bandanfang (144,000, 432,000, 1296,000, 2320,000, 5760,000, 10368,000). Die Taste **3cm** funktioniert nur, wenn das Funkgerät die 10-GHz-Einheit (CX-10G) hat.

![Die Bandtasten mit der IC-905, auf 10 GHz](manual/ic705/de/ic905-banda-3cm.png)

Auf 10 GHz benutzt das Funkgerät für die Frequenz eine längere Zahl (6 Byte statt 5): CWK weiß das und erledigt es selbst.

## 5. Die IC-9700 anschließen

Die IC-9700 arbeitet auf **2 m, 70 cm und 23 cm**. Das USB-Kabel kommt in die Buchse **[USB]** auf der Rückseite des Funkgeräts (A-B-Kabel, wie beim Drucker).

### 1. Der Icom-Treiber

1. Suche auf der Icom-Website **IC-9700 › Support › Downloads** und lade den **USB Driver** herunter.
2. Installiere ihn, **bevor** du das Kabel anschließt.
3. Stecke das USB-Kabel in die Buchse **[USB]** auf der Rückseite und schalte das Funkgerät ein.

Windows sieht zwei COM-Ports, **IC-9700 Serial Port A (CI-V)** und **IC-9700 Serial Port B**, und eine Soundkarte **USB Audio CODEC**. CWK benutzt Port **A** und die Soundkarte: es findet sie selbst.

### 2. Im Funkgerät

| Wo | Eintrag | Wert |
|---|---|---|
| MENU › SET › Connectors › USB AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **A2h** (Werkseinstellung) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (Werkseinstellung) |
| Taste **BK-IN** des Funkgeräts | Break-in | **SEMI** oder **FULL**. Ist es aus, schaltet CWK vor dem Senden selbst SEMI ein |

CWK folgt dem **Main**-Band (dem ausgewählten). Die Geschwindigkeit des USB-Ports findet es selbst.

**IC-9700 mit der Transverter-Firmware von SQ6EMM**: Mit dieser geänderten Firmware meldet das Funkgerät direkt die Endfrequenz des Transverters, zum Beispiel 10368 MHz. Ab 1.9 liest CWK auch diese Frequenz richtig (über 10 GHz benutzt das Funkgerät eine längere Zahl, 6 Byte statt 5). Lass in diesem Fall die Taste **XVTR** aus (Kapitel 7).

### 3. In CWK

1. Beim ersten Start gibst du dein Rufzeichen ein und wählst als Funkgerät **Icom IC-9700** (Kapitel 8). Hattest du ein anderes Funkgerät: **⚙ › Verbindung › Funkgerätetyp › Icom IC-9700** und **Speichern**.
2. Oben links wird die **LED «Verbunden»** grün und darunter erscheint **IC-9700**.
3. CWK schaltet das Funkgerät auf **CW** und liest Keyer-Geschwindigkeit und Tonhöhe.

### Die Bandtasten der IC-9700

Mit der IC-9700 zeigt die Zeile **RX BAND** **2m**, **70cm** und **23cm** (beim ersten Mal 144,000, 432,000, 1296,000, danach die zuletzt benutzte Frequenz). Daneben ist die Taste **XVTR** für Transverter (Kapitel 7).

![Die Bandtasten mit der IC-9700, auf 23 cm](manual/ic705/de/ic9700-banda-23cm.png)

## 6. Ohne Kabel: WLAN und Netzwerk (LAN)

CWK kann sich **auch ohne USB-Kabel** über dein Heimnetz mit dem Funkgerät verbinden: die **IC-705** über ihr **WLAN**, die **IC-905** und **IC-9700** über die **LAN**-Buchse. Über das Netz laufen sowohl die Befehle (CI-V: Frequenz, Bänder, CW-Senden) als auch das Empfangs-Audio, das CWK dekodiert. PC und Funkgerät müssen im **selben Netz** sein.

### Im Funkgerät

1. **IC-705**: MENU › SET › **WLAN Set**: verbinde das Funkgerät mit deinem WLAN, dann **Remote Settings**. **IC-905 / IC-9700**: MENU › SET › **Network** (LAN-Kabel eingesteckt).
2. **Network Control** = **ON**. Es gilt erst, nachdem du das Funkgerät **aus- und wieder eingeschaltet** hast.
3. **Network User1 ID** und **Network User1 Password**: wähle einen Benutzer und ein Passwort. Du gibst sie in CWK ein.
4. Lies die **IP-Adresse** des Funkgeräts ab (im Netzwerkmenü, Connection Status), zum Beispiel 192.168.1.50.

### In CWK

Wähle in **⚙ › Verbindung** unter **Verbindung** die Option **Netzwerk (WLAN / LAN)** und gib IP-Adresse, Benutzer und Passwort des Funkgeräts ein. Drücke **Speichern**: CWK verbindet sich und oben erscheint «über das Netzwerk verbunden».

![Netzwerkverbindung: IP-Adresse, Benutzer und Passwort des Funkgeräts](manual/ic705/de/ic705-rete-impostazioni.png)

Sind Benutzer oder Passwort falsch, sagt CWK das oben und im Protokoll. Wird das Funkgerät schon von einem anderen Netzwerkprogramm benutzt (zum Beispiel RS-BA1 oder wfview), schließe es vorher.

Die Netzwerkverbindung folgt dem Icom-Protokoll, das **wfview** offengelegt und dokumentiert hat (Elliott Liggett W6EL und Phil Taylor M0VSE, Lizenz GPL-3.0, <https://gitlab.com/eliggett/wfview>). Vielen Dank!

## 7. CWK für Mikrowellen-Funker: Transverter

Dies ist auch die CWK-Version **für Mikrowellen-Funker**, mit **Transverter-Offsets**. Benutzt du das Funkgerät als **Zwischenfrequenz (ZF)** eines Transverters, zeigt CWK die **echte Frequenz**. Zum Beispiel zeigt CWK mit dem 10-GHz-Transverter und dem Funkgerät auf 144,000 MHz **10368,000 MHz**.

Benutzt du keinen Transverter, lass die Taste **XVTR** aus und tu nichts: CWK arbeitet wie mit jeder IC-705, IC-905 oder IC-9700.

### Einschalten

1. Bring das Funkgerät auf die ZF des Transverters: **2 m (144)** oder **70 cm (432)**.
2. Drücke die Taste **XVTR** in der Zeile **RX BAND**. Sie wird **orange**, und daneben erscheinen die Tasten deiner Transverter-Bänder, also der in **⚙ › Verbindung** angehakten Bänder (ab Werk nur **10G**; möglich sind 1,2G 2,4G 5,7G 10G 24G 47G 76G 122G 134G 241G).
3. Klicke das Band des Transverters, den du benutzt, zum Beispiel **10G**. Auch diese Taste wird **orange** und CWK bringt das Funkgerät auf die ZF: beim ersten Mal genau an den Bandanfang (mit 10G und Offset 10224 geht das Funkgerät auf 144,000 und CWK zeigt 10368,000), danach auf die letzte Frequenz, die du mit diesem Transverter benutzt hast. Hast du auf 2 m mehrere Transverter (zum Beispiel 10, 24 und 47 GHz), wechselst du mit einem Klick zwischen ihnen.
4. Ab dann ist die Frequenz **überall in CWK** die echte: oben, im Skimmer, in den Spots, im Log und im Cluster. Am Funkgerät siehst du weiter die ZF (zum Beispiel 144,000).
5. Klickst du eine Station, einen Spot oder die Frequenz, **zieht CWK den Offset selbst ab** und schickt dem Funkgerät die ZF. Du siehst und klickst immer die echte Frequenz.
6. Zum Ausschalten drückst du wieder **XVTR**. Auch eine Bandtaste des Funkgeräts (2m, 70cm…) schaltet den Transverter aus.

![XVTR auf 10 GHz: Funkgerät auf 144,000, CWK zeigt 10368,000](manual/ic705/de/ic705-xvtr-10ghz.png)

### Der Transverter schaltet sich nur auf seiner ZF ein

Die Offsets gelten **nur mit ZF 2 m (144 MHz) oder 70 cm (432 MHz)**. Der Transverter schaltet sich nur ein, wenn das Funkgerät auf seiner ZF ist. Ist das Funkgerät auf einem anderen Band, **bleibt der Transverter aus**: die Bandtaste wird **rot**, mit der Maus darüber liest du zum Beispiel «aus: Funkgerät auf 2m stellen», und die angezeigte Frequenz bleibt die des Funkgeräts. Bringst du das Funkgerät auf die ZF, schaltet sich der Transverter selbst ein.

![XVTR mit ZF 2m und Funkgerät auf 23 cm: er bleibt aus](manual/ic705/de/ic9700-xvtr-if-sbagliata.png)

### Offsets: jeder stellt seine eigenen ein

In **⚙ › Verbindung** gibt es **eine Zeile pro Band** (1,2 / 2,4 / 5,7 / 10 / 24 / 47 / 76 / 122 / 134 / 241 GHz). Jede hat ein **Häkchen**: hake die Bänder der Transverter an, die du benutzt, und nur diese erscheinen neben der Taste XVTR. Dann gib den **Offset** deines Transverters in MHz ein, also seinen Lokaloszillator (echte Frequenz = Frequenz des Funkgeräts + Offset), und wähle die **ZF** (im Programm «IF»), **2m** (144 MHz) oder **70cm** (432 MHz). Der Offset ist frei, auch mit Nachkommastellen: zum Beispiel **10224**, **10223** oder **10223,995**. Drücke **Speichern**.

Die ZF gibt nur das Band des Funkgeräts an: die genaue Frequenz ergibt sich aus dem Offset. Zum Beispiel wählst du bei einem 10-GHz-Transverter mit ZF 435 MHz die ZF **70cm** und den Offset **9933** (10368 − 435).

Meldet dein Funkgerät schon die Endfrequenz des Transverters (zum Beispiel die IC-9700 mit der Firmware **SQ6EMM**, die 10368 MHz zeigt), **lass die Taste XVTR aus**: CWK liest die volle Frequenz, und mit XVTR an würde der Offset doppelt addiert.

Am Anfang ist jede Zeile schon mit dem häufigsten Offset ausgefüllt. Änderst du die ZF und war der Offset der vorgeschlagene, setzt CWK selbst den Vorschlag für die neue ZF ein.

| Band | Offset mit ZF 144 MHz | Offset mit ZF 432 MHz |
|---|---|---|
| 1,2 GHz (1296) | 1152 | 864 |
| 2,4 GHz (2320) | 2176 | 1888 |
| 5,7 GHz (5760) | 5616 | 5328 |
| 10 GHz (10368) | 10224 | 9936 |
| 24 GHz (24048) | 23904 | 23616 |
| 47 GHz (47088) | 46944 | 46656 |
| 76 GHz (76032) | 75888 | 75600 |
| 122 GHz (122250) | 122106 | 121818 |
| 134 GHz (134928) | 134784 | 134496 |
| 241 GHz (241920) | 241776 | 241488 |

![Transverter-Offsets, eine Zeile pro Band, in ⚙ › Verbindung](manual/ic705/de/ic9700-xvtr-impostazioni.png)

Mit der IC-905, die selbst bis 10 GHz geht, ist der Transverter meist für **24, 47 und 76 GHz**.

## 8. Erster Start: Rufzeichen, Funkgerät, Sprache, Beitrag

![Begrüßungsfenster](manual/ic705/de/ic705-prima-apertura.png)

Beim ersten Öffnen von CWK erscheint das Begrüßungsfenster. Es fragt nur zwei Dinge:

1. **Dein Rufzeichen**. Während du es eingibst, erscheinen darunter das Land und deine **CQ- und ITU-Zonen**, erkannt am Präfix.
2. **Dein Funkgerät**: wähle **Icom IC-705**, **Icom IC-905** oder **Icom IC-9700**. Darunter liest du kurz, wie man es anschließt, und die Audio-Grenze (Kapitel 1).
3. Drücke **Los geht's**.

Wechselst du später das Funkgerät (zum Beispiel von der 705 zur 9700), wähle das andere in **⚙ › Verbindung › Funkgerätetyp** und drücke **Speichern**: CWK verbindet sich neu und zeigt die Bandtasten des neuen Funkgeräts.

![Das Funkgerät wählen](manual/ic705/de/ic705-elenco-radio.png)

Unten im Fenster stehen die Namen der **Unterstützer**, die CWK helfen. Alles lässt sich später mit der Taste **⚙** ändern. Um dieses Fenster wieder zu sehen: **⚙ › Log und Updates › Ersteinrichtung…**

### Sprache

CWK spricht **Italienisch, Englisch, Spanisch, Französisch, Russisch und Deutsch**. Wähle in **⚙ › Station › Sprache** **Automatisch** (die Sprache des Installers oder die von Windows) oder eine feste Sprache. Die neue Sprache gilt **ab dem nächsten Start**.

### Das Beitragsfenster

Wenn du CWK eine Weile benutzt hast, erscheint einmal das Fenster für einen **freiwilligen Beitrag**: wenn dir CWK gefällt, kannst du mit der PayPal-Taste einen kleinen Beitrag schicken (wie viel du möchtest), oder es einfach schließen. Mit **Nicht mehr anzeigen** kommt es nicht wieder. Es sperrt nichts: das Programm funktioniert in jedem Fall vollständig (Kapitel 21).

<div class="pb"></div>

# Teil 2 — CWK benutzen

## 9. Das CWK-Fenster auf einen Blick

![Das Fenster von CWK for IC-705 / IC-905 / IC-9700](manual/ic705/de/ic705-decodifica.png)

**Oben, von links:**

| Taste oder Bereich | Wozu sie dient |
|---|---|
| **Trennen / Verbinden** | Schließt oder öffnet die Verbindung zum Funkgerät, ohne CWK zu schließen. Darunter die **LED «Verbunden»** und das Modell (**IC-705**, **IC-905** oder **IC-9700**). |
| **Punkt und Frequenz** | Grün = verbunden und in CW, orange = das Funkgerät ist nicht in CW, grau = Funkgerät nicht gefunden (Maus darüber für Hilfe). **RX 14025.00 / CW** ist die Empfangsfrequenz. Mit Split erscheint darunter eine rote **TX**-Zeile mit der Sendefrequenz. |
| **XIT** mit Pfeilen | Kleines Sende-Split für Pile-ups (Kapitel 10). |
| **SPLIT** | Split ein oder aus (Kapitel 12). |
| **WPM, Verhältnis, S/N** | Geschwindigkeit der empfangenen Station, Strich/Punkt-Verhältnis und Signal/Rausch. |
| **Dekodieren / Skimmer / Macro** | Die drei Registerkarten des Programms. |
| **◐ 📌 © ⚙** | ◐ Transparenz des Hintergrunds; 📌 immer im Vordergrund; © Credits; ⚙ Einstellungen. |
| **RX BAND** | Ein Klick bringt das Funkgerät auf dieses Band. IC-705: 160m … 6m, 2m, 70cm. IC-905: 2m, 70cm, 23cm, 13cm, 6cm, 3cm. IC-9700: 2m, 70cm, 23cm. |
| **XVTR** | Schaltet den Transverter ein oder aus. Eingeschaltet erscheinen daneben die Tasten der angehakten Bänder (1,2G … 241G): die benutzte ist orange und die angezeigte Frequenz ist die echte; rot, wenn das Funkgerät nicht auf der ZF ist (Kapitel 7). |

**In der Mitte** ist der **Wasserfall** mit den Buchstaben unter den Signalen (Registerkarte Dekodieren) oder das **Panorama** und die Liste der Stationen (Registerkarte Skimmer). Unter dem Wasserfall: **DX Alert**, **Pile Up**, **Contest**, **599**, der Schieber **☀**, **Cluster**, **AFC**, **● Rec** und **✕ Löschen**.

Der Schieber **☀** ist die **Helligkeit**: links dunkler, rechts heller. Es gibt ihn auch in der Zeile **SKIMMER**, und er wirkt auf Wasserfall und Panorama: bewegst du einen, folgt der andere. Auf dem Wasserfall macht **Umschalt + Mausrad** dasselbe, **Strg + Mausrad** ändert die Intensität und das **Mausrad** die Geschwindigkeit.

**Unten**: die Makrotasten **F1 … F8**, die **Textzeile** zum Senden (Enter), das Feld **Rufzeichen**, deine Geschwindigkeit **WPM**, **Log QSO** und **Stop** (Esc).

## 10. Dekodieren: eine Station hören und dekodieren

Das ist der Bildschirm für jeden Tag: du hörst eine Station, liest sie und antwortest.

### Schritt für Schritt

1. Drücke oben die Registerkarte **Dekodieren**.
2. **Bring die Station auf die blaue Linie**: dreh am Knopf des Funkgeräts oder **klicke ihre Spur** im Wasserfall. Das Funkgerät stellt sich so ein, dass das Signal auf der Tonhöhe liegt.
3. Nach etwa 2 Sekunden erscheint der Text unter dem Wasserfall und im Textbereich. Graue Buchstaben werden weiß, wenn DeepCW sicher ist.
4. Oben liest du die **Geschwindigkeit** der Station (WPM), das Strich/Punkt-Verhältnis und den Signal-Rausch-Abstand.
5. Das **Rufzeichen** der Station ist orange, wenn es in der Datenbank steht: **ein Klick** und es kommt unten ins Feld Rufzeichen.
6. Antworte mit den Makros (Kapitel 15) und logge mit **Log QSO** (Kapitel 16).

### Der Wasserfall

![Der Wasserfall erklärt](manual/de/ill-cascata.png)

Der Wasserfall ist **waagerecht**: die Zeit läuft von links nach rechts und die Audiofrequenz ist senkrecht. So stehen die Buchstaben genau unter den Punkten und Strichen, die sie erzeugt haben.

| Was du tust | Was passiert |
|---|---|
| **Eine Spur anklicken** | das Funkgerät geht auf dieses Signal und bringt es auf die blaue Linie |
| **Mausrad** | Laufgeschwindigkeit (oben rechts: wie viele Sekunden er zeigt) |
| **Strg + Mausrad** | Intensität |
| **Umschalt + Mausrad** | wie weiß die starken Signale werden (wie der Schieber ☀) |
| **Den grauen Rand unten ziehen** | höherer oder niedrigerer Wasserfall |

### Das Rufzeichen: drei Wege, es zu bekommen

Das Feld **Rufzeichen** unten ist das Herz des QSO: die Makros benutzen es für `{CALL}`, Log QSO speichert es und Log4OM bekommt es sofort.

1. **Ein Klick auf ein oranges Rufzeichen** im Text: genau dieses Rufzeichen kommt ins Feld.

![Ein Klick auf ein oranges Rufzeichen](manual/de/scp-click.png)

2. **Doppelklick auf ein beliebiges Wort**: CWK prüft es mit **cty.dat**. Ist es ein gültiges Rufzeichen, kommt es ins Feld und oben erscheint das Land mit ✓; wenn nicht (zum Beispiel «CQ», «TEST», «5NN»), sagt ein roter Hinweis warum.

![Gültiges Rufzeichen](manual/de/dclick-ok.png)

3. **Von Hand**: tippe es ins Feld. Der Text ist zentriert und fett.

Neben dem Feld sagt CWK dir, ob die Station **schon in deinem Log** ist (Datei cwkey.adi): nichts, wenn sie neu ist, «**anderes Band**», wenn du sie auf einem anderen Band gearbeitet hast, «**DUPE**», wenn du sie auf diesem Band schon gearbeitet hast. Auch die Farbe des Rufzeichens ändert sich (ab Werk grün neu, gelb anderes Band, grau Dupe; änderbar in ⚙ › Anzeige).

### XIT: das kleine Split für Pile-ups

![XIT aus (oben) und ein (unten)](manual/de/v07-xit.png)

1. **Klicke das XIT-Schild**: es schaltet sich ein (blau) und das Funkgerät geht auf **SPLIT**. Ein weiterer Klick schaltet es aus (grau). Das Schild bleibt immer an derselben Stelle.
2. **Pfeil ⌃** oder **Mausrad nach oben** über dem Schild: +10 Hz. **Pfeil ⌄** oder **Mausrad nach unten**: −10 Hz. Das Mausrad wirkt über dem ganzen Schild, ohne zu klicken.
3. **Umschalt + Mausrad**: ±1 Hz, zum Feinabstimmen.
4. **Rechtsklick** auf das Schild: wechselt das Vorzeichen (+20 ↔ −20).
5. Das Maximum ist ±50 Hz.

Mit IC-705, IC-905 und IC-9700 ist das XIT ein **echtes Split**: CWK setzt **VFO B** ein paar Hz neben VFO A und schaltet das **SPLIT** des Funkgeräts ein. Du hörst auf A, dein Anruf geht über B hinaus.

### Die anderen Tasten in der Zeile unter dem Wasserfall

- **Cluster**: zeigt oder verbirgt die Rufzeichen des DX-Clusters (hellblau mit ◆).
- **AFC**: automatische Zentrierung. Eingeschaltet verschiebt CWK den VFO, damit das Signal auf der Tonhöhe bleibt. Ab Werk aus: der Decoder folgt der Station von selbst.
- **● Rec**: speichert die **letzte Minute Audio** in eine WAV-Datei in Dokumente › CWK. Nützlich, um dem Entwickler ein Signal zu schicken, das schlecht dekodiert wird.
- **✕ Löschen** (Strg + Entf): löscht den Text und die Buchstaben unter dem Wasserfall.

### Frequenzwechsel

Drehst du am Knopf oder wechselst das Band (mindestens 300 Hz, sobald der Knopf stillsteht), leert sich der Bildschirm von selbst. Gehst du auf ein Signal, das der Skimmer schon verfolgte, beginnt der Bildschirm mit dem Text, den der Skimmer dekodiert hatte. Klicks auf den Wasserfall löschen nicht. Abschaltbar in ⚙ › Dekodierung › Frequenzwechsel.

## 11. Skimmer: alle Stationen im Filter

Der Skimmer dekodiert **alle** CW-Signale, die mit dem Audio des Funkgeräts ankommen, und listet sie auf, während du weiterarbeitest. Mit IC-705, IC-905 und IC-9700 sieht er die Stationen **im Filter** (etwa 3 kHz), und das **Panorama** über der Liste zeigt genau diesen Ausschnitt: jede Spitze ist eine Station in der Liste.

![Der Skimmer](manual/ic705/de/ic705-skimmer.png)

### Schritt für Schritt

1. Drücke die Registerkarte **Skimmer**. Der Skimmer schaltet sich selbst ein und nach ein paar Sekunden erscheinen die Zeilen.
2. Auf dem Panorama markiert ein grüner Strich unter jeder Spitze die Station; die Zeile darüber sagt, wie viele Stationen es sind und dass im Filter dekodiert wird (~3 kHz).
3. **Klicke auf dem Panorama** auf ein Signal: das Funkgerät geht dorthin. **Rechtsklick**: du sendest dort im Split. Um andere Stationen zu sehen, dreh am Knopf des Funkgeräts.
4. Willst du weniger Zeilen, schalte **CQ only** ein (nur Stationen, die CQ oder TEST rufen) und/oder **New only** (nur für dich neue Stationen).
5. **Doppelklick auf eine Zeile**: das Funkgerät geht auf diese Station und CWK wechselt zu Dekodieren, oben mit dem Text, den der Skimmer schon gelesen hatte.
6. Der Skimmer arbeitet im Hintergrund weiter, wenn du zu Dekodieren zurückgehst. Zum Anhalten drücke **ON** (es wird **OFF**).

### Die Spalten der Liste

| Spalte | Was sie zeigt |
|---|---|
| **Frequenz** | Die Frequenz jeder Station. |
| **Rufzeichen** | Das erkannte Rufzeichen, gefärbt nach deinem Log (grün neu, gelb anderes Band, grau Dupe). |
| **Land** | Das Präfix des Landes; Maus darüber für den Namen. |
| **CQ** | Hellblaues Schild, wenn die Station CQ oder TEST ruft. |
| **WPM** | Die Geschwindigkeit dieser Station. |
| **Text** | Was die Station sendet, laufend aktualisiert. |

### Trust: nur gut dekodierte Zeilen

Die Taste **Trust** rechts über der Liste ist **ab Werk eingeschaltet**: der Skimmer zeigt nur Zeilen mit einem verlässlichen Rufzeichen oder lesbarem Text. Schalte sie aus, wenn du alles sehen willst, was der Skimmer hört, auch die schwächsten und unsichersten Stationen.

Der Skimmer **blendet von selbst** Zeilen aus, die fast sicher Rauschen sind: verstreute Buchstaben, nur sehr kurze Elemente, ein Träger («ESIESIESI») oder eine Bake, die immer denselben Block ohne Rufzeichen wiederholt.

## 12. Pile Up: einen DX im Split arbeiten

In DX-Pile-ups sendet der DX auf einer Frequenz und hört die Anrufer etwas höher («UP»), jedes Mal auf einer anderen Frequenz. CWK hilft auf zwei Arten: mit dem **XIT** für ein enges Split (ein paar Hz, Kapitel 10) und mit dem Modus **Pile Up** für ein weites Split.

### Wie es funktioniert

Der Skimmer dekodiert auch die Anrufer. Die Station, die «599» oder «5NN» sendet, ist die, die der DX **gerade gearbeitet hat**: dort hat der DX also gehört. Mit den letzten zwei Frequenzen rechnet CWK aus, wohin der DX wandert.

Pile Up wird **nur von Hand** eingeschaltet: CWK arbeitet für dich, wenn du es verlangst, ohne Fehlalarme.

### Schritt für Schritt

1. Stimme den DX ab und öffne die Registerkarte **Skimmer**.
2. Drücke **Pile Up**: die Taste wird **rot** und bleibt an, bis du sie wieder drückst.
3. Unter dem Panorama erscheint **eine einzige Zeile**, zum Beispiel:
    `PILE UP · vorletzte 7027.40 · letzte 7028.50 · ↑ UP +1.10 kHz · nächste ≈ 7029.60`
    - **vorletzte** und **letzte**: die Frequenzen der letzten zwei 599;
    - **↑ UP** oder **↓ DOWN** mit dem Abstand: in welche Richtung der DX wandert und wie weit;
    - **nächste ≈**: wo er wahrscheinlich als Nächstes hört.
    Solange noch kein 599 gehört wurde, steht in der Zeile «höre: noch kein 599 dekodiert». Hast du den DX in **DX Alert** eingetragen, stehen am Anfang der Zeile auch sein Rufzeichen und seine Frequenz.
4. Auf dem Panorama: der **rote Pfeil (1)** ist das letzte 599, der **orange (2)** das vorletzte, der **leere hellblaue Pfeil «next?»** das wahrscheinlich nächste. Die Taste **599** neben Contest schaltet diese Funktion ein oder aus: aus heißt keine Pfeile, keine 599-Spots am Funkgerät und keine 599-Auswertung.
5. **Klicke die Pile-Up-Zeile**: deine Sendefrequenz (VFO B, Split) geht auf die «nächste» Frequenz. Oder **Rechtsklick auf das Panorama**, wo du willst.
6. Rufe mit **F2** (dein Rufzeichen) und beobachte den Decoder: antwortet dir der DX, siehst du dein Rufzeichen im Text.
7. Am Ende des Pile-ups drücke wieder **Pile Up**, um es auszuschalten, und schalte das Split aus.

**Mit IC-705, IC-905 und IC-9700** dekodiert der Skimmer nur im Filter (etwa 3 kHz): Pile Up findet die 599 der Anrufer nur, wenn sie im Filter sind. Nimm das breiteste CW-Filter und halte den DX am unteren Rand des Filters, damit auch Anrufe ein paar kHz höher hineinpassen. Das Split benutzt VFO B und das SPLIT des Funkgeräts.

### Taste SPLIT und TX-Zeile

Neben **XIT** ist die Taste **SPLIT**. Sie leuchtet, wenn im Funkgerät Split eingeschaltet ist, auch wenn du es am Funkgerät eingeschaltet hast.

- **Drücke sie, um Split einzuschalten**: die Sendefrequenz (VFO B) bleibt dort, wo du sie mit einem Rechtsklick im Skimmer hingesetzt hast, wenn sie innerhalb von 20 kHz liegt; sonst geht sie **1 kHz höher** als die Empfangsfrequenz.
- **Drücke sie noch einmal, um Split auszuschalten**: auch das XIT geht aus.
- Mit Split zeigt eine **rote Zeile** unter der Frequenz die Sendefrequenz und den Abstand, zum Beispiel `TX 14027.50 · UP 2.50` (`DOWN`, wenn du tiefer sendest).
- Linksklick auf Skimmer oder Wasserfall: Empfang. Rechtsklick: Senden.

![Wie man die 599-Pfeile liest](manual/de/ill-pileup.png)

CWK erkennt auch die häufigsten Muster des DX: **fest**, **aufwärts**, **abwärts**, **hin und her** (wie in diesem Beispiel).

![Der DX geht hin und her](manual/de/v07-599-pattern.png)

## 13. Contest: Enter, Contest-Makros und laufende Nummern

Im Contest zählt Schnelligkeit. Mit eingeschalteter Taste **Contest** erledigt die Taste **Enter** im Rufzeichenfeld fast alles.

### Was sich mit Contest ändert

- Die Taste **Contest** ist blau.
- **F1–F8** und **Umschalt + F1–F8** werden zu den **Contest-Makros**, die du in **⚙ › Contest** schreibst (Kapitel 17). Die normalen Makros bleiben gespeichert und kommen zurück, wenn du Contest ausschaltest.
- **Enter** im Rufzeichenfeld sendet das richtige Makro.
- `{NR}`, die **laufende Nummer**, wird dreistellig gesendet (001, 002…) und steigt **erst nach dem Loggen**.
- Wenn du möchtest, **kurze Ziffern**: 0 → T und 9 → N (007 → TT7).

### Der Ablauf mit Enter

| Situation | Enter drücken und CWK sendet | Contest-Makro |
|---|---|---|
| Rufzeichenfeld **leer** | den **CQ** | F1 (ab Werk `CQ TEST {MYCALL} {MYCALL}`) |
| Du hast das **Rufzeichen** eingegeben | den **Austausch** | F2 (ab Werk `{CALL} 5NN {NR}`) |
| Er hat geantwortet, noch einmal Enter | **TU**, das QSO wird **von selbst geloggt** und die Nummer steigt | F3 (ab Werk `TU {MYCALL}`) |

### Schritt für Schritt für einen Contest

1. Drücke in **⚙ › Contest** **Auf 001 zurücksetzen**, um wieder bei 001 zu beginnen, und wähle, ob du **kurze Ziffern** willst.
2. Prüfe die **Contest-Makros** (sie sind änderbar, Kapitel 17). Drücke **Speichern**.
3. Drücke **Contest** unter dem Wasserfall: die Taste wird blau.
4. Klicke ins Feld **Rufzeichen** und drücke **Enter**: der CQ geht hinaus.
5. Antwortet jemand, tippe sein Rufzeichen. Während du tippst, erscheint neben dem Feld (grau) ein **Vorschlag** aus deinem Log und der Datenbank, und ein roter Hinweis **DUPE**, wenn du ihn auf diesem Band schon gearbeitet hast.

![Halb eingegebenes Rufzeichen: der Vorschlag](manual/de/v07-contest-partial.png)

![Schon gearbeitete Station: DUPE](manual/de/v07-contest-dupe.png)

6. Drücke **Enter**: der Austausch geht hinaus (`{CALL} 5NN 007`).
7. Hat er seinen Rapport gesendet, drücke wieder **Enter**: **TU** geht hinaus, das QSO kommt ins Log (Log4OM und cwkey.adi) und die Nummer steigt auf 008. Das Feld leert sich, bereit für den Nächsten.
8. Für Wiederholungen benutze die Tasten: zum Beispiel **F6 AGN?**, **F7 NR?**, **F8 CALL?**, **Umschalt + F1 NR** (`{NR} {NR}`).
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

### Die Karte CONTEST · CQ WW CW

![Die Contest-Karte](manual/pro/de/pro-contest.png)

Mit eingeschaltetem **Contest** erscheint rechts neben der Liste die Karte **CONTEST · CQ WW CW**:

- **QSO**: die QSOs seit Beginn des Contests;
- **Mult.**: die Multiplikatoren, also Länder plus CQ-Zonen, Band für Band gezählt;
- **Rate**: die QSOs der letzten Stunde;
- **Punkte**: Punkte mal Multiplikatoren.

Die Zählung kommt aus dem Log (cwkey.adi). Die Taste **↺** beginnt einen neuen Contest und setzt die Zählung zurück. Schaltest du Contest mehr als 4 Tage nach dem letzten Mal ein, beginnt die Zählung von selbst neu.

Mit Contest haben die Rufzeichen die Farben der Multiplikatoren: **grün** neues Land, **gelb** nur neue CQ-Zone, **weiß** kein Multiplikator, **grau** Dupe.

## 14. DX Alert: Meldung, wenn ein DX auftaucht

Wartest du auf eine DXpedition oder eine seltene Station? Gib ihr Rufzeichen in **DX Alert** ein und CWK meldet sich, sobald es sie dekodiert, **überall im Skimmer**.

![DX Alert: das gesuchte Rufzeichen](manual/de/v07-dxalert.png)

### Schritt für Schritt

1. Drücke **DX Alert** (unter dem Wasserfall oder im Skimmer).
2. Ein kleines Fenster öffnet sich: gib das Rufzeichen des DX ein (zum Beispiel `9A44A`) und drücke **OK**.
3. Die Taste wird **gelb** und zeigt **DX Alert 9A44A**.
4. Sorge dafür, dass der Skimmer an ist (**ON**): der Skimmer sucht den DX. Mit IC-705, IC-905 und IC-9700 muss der DX **im Filter des Funkgeräts** vorbeikommen.
5. **Wenn CWK den DX** zum ersten Mal im Skimmer **dekodiert**:
    - **blinkt die Taste DX Alert** gelb;
    - blinkt im Skimmer sein **Rufzeichen** rot und weiß in der **Rufzeichenspalte** (der dekodierte Text blinkt nicht).
6. **Doppelklick auf seine Zeile**: das Funkgerät geht auf den DX und wechselt zu Dekodieren.
7. Schaltest du auch **Pile Up** ein, zeigt die Pile-Up-Zeile den DX und seine Frequenz, und die 599 des DX selbst werden nicht als Anrufer gezählt.
8. Um den DX zu wechseln, drücke wieder **DX Alert** und gib ein anderes Rufzeichen ein. Zum Ausschalten lösche das Rufzeichen und drücke **OK**: die Taste wird wieder grau.

Das Blinken dauert, solange der DX gehört wird; wird er zwei Minuten nicht dekodiert, hört es auf und die Taste bleibt ruhig gelb.

### Die Karte DX ALERT

Gibst du einen DX in **DX Alert** ein, erscheint rechts die Karte **⚠ DX ALERT** mit dem Rufzeichen in großer Schrift. Hört der Skimmer den DX, blinkt die Karte; **ein Klick** auf die Karte bringt das Funkgerät auf seine Frequenz.

## 15. Senden und Makros

Unten sind die Tasten **F1–F8**, die Textzeile, das Feld **Rufzeichen**, die Geschwindigkeit **WPM**, **Log QSO** und **Stop**.

- **Textzeile**: tippen und **Enter** drücken, um zu senden.
- **Geschwindigkeit**: Pfeile **⌃ ⌄** über und unter der Zahl oder das **Mausrad** über dem WPM-Feld: ±1 WPM pro Klick oder Rastung.
- **Esc** oder **Stop**: hört sofort auf zu senden.
- **F1…F8**: erste Bank. **Umschalt + F1…F8**: zweite Bank. Hältst du Umschalt gedrückt, zeigen die Tasten die Namen der zweiten Bank.
- Der gesendete Text läuft **orange** unter dem empfangenen Text mit, im Takt dessen, was auf die Luft geht. Rechtsklick auf die orange Zeile löscht sie.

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

### Die normalen Makros ändern

![Registerkarte Macro](manual/de/v07-macro.png)

1. Drücke die Registerkarte **Macro**.
2. Jede Zeile hat den **Namen** (was auf der Taste steht) und den zu sendenden **Text**. Im Text siehst du die echten Wörter: dein Rufzeichen statt `{MYCALL}`, «RUFZEICHEN» statt `{CALL}`, «NUMMER» statt `{NR}`.
3. Halte **Umschalt** gedrückt, um die zweite Bank zu sehen und zu ändern.

![Registerkarte Macro, zweite Bank](manual/de/v07-macro-shift.png)

4. Drücke **Speichern**, um die Änderungen zu behalten, oder **Abbrechen**, um alles zu lassen, wie es war. In beiden Fällen kehrst du zum vorigen Bildschirm zurück.

Die Contest-Makros änderst du dagegen in **⚙ › Contest** (Kapitel 17).

### Was du in Makros schreiben kannst

| Schreibe | Wird zu |
|---|---|
| `{MYCALL}` | dein Rufzeichen |
| `{CALL}` | das Rufzeichen im Feld unten |
| `{RST}` | der Rapport (meist 599) |
| `{NR}` | die dreistellige laufende Nummer (mit kurzen Ziffern, wenn eingeschaltet, nur mit Contest) |
| `{NAME}` | dein Name |
| <code>&#124;SK&#124;</code> <code>&#124;KN&#124;</code> <code>&#124;AR&#124;</code> <code>&#124;BT&#124;</code> | Betriebszeichen mit zusammengezogenen Buchstaben |
| `>` | ab dieser Stelle **+2 WPM** |
| `<` | ab dieser Stelle **−2 WPM** |

![Geschwindigkeit mit > und <](manual/de/ill-speed.png)

Mit `>` und `<` beschleunigst oder verlangsamst du einen Teil eines Makros; am Ende kehrt die Geschwindigkeit zur Grundgeschwindigkeit zurück. Beispiel: `5NN >TU<` sendet «5NN» in normaler Geschwindigkeit und «TU» 2 WPM schneller.

### Ein normales QSO Schritt für Schritt

1. **Höre die Station**: bring sie auf die blaue Linie (Spur anklicken oder Doppelklick im Skimmer).
2. **Hol das Rufzeichen**: ein Klick auf das orange Rufzeichen (oder Doppelklick auf das Wort).
3. **Antworte** mit **F5** (Antwort). Ist ein Pile-up, schalte vorher das **XIT** ein.
4. **Gib den Rapport** mit **F6** (Rapport) oder, im schnellen QSO, mit **F3** (599 TU).
5. **Logge** mit **Strg + Enter** (Log QSO) und drücke **Loggen**.
6. **Verabschiede dich** mit **F4** (TU 73 SK).

## 16. Log QSO, Log4OM und DX-Cluster

### Log QSO

**Log QSO** (oder **Strg + Enter**) öffnet das QSO-Fenster mit Rufzeichen, Frequenz, Rapporten, Name und Zeiten. Prüfe und drücke **Loggen**: das QSO geht an Log4OM (wenn eingeschaltet) und wird immer an die Datei **Dokumente › CWKey › cwkey.adi** angehängt, die jeder Logger importieren kann. Im Contest-Modus wird das QSO mit dem dritten Enter von selbst geloggt.

![Log QSO](manual/de/logqso.png)

### Log4OM

CWK spricht mit Log4OM über dasselbe UDP-Protokoll wie **WSJT-X und JTDX**.

1. Öffne in Log4OM **Settings › Program Configuration › Software Integration › Connections**.
2. Füge (falls noch nicht vorhanden) eine Verbindung **UDP inbound** vom Typ **JT_MESSAGE** auf Port **2237** hinzu, aktiviere sie und speichere.
3. Lass in CWK › ⚙ › Log und Updates **UDP-Versand** eingeschaltet, Format «wie WSJT-X/JTDX», Adresse `127.0.0.1`, Port `2237`.

Das Rufzeichen, das du tippst oder anklickst, erscheint auch in Log4OM, das die Station nachschlägt. Mit einem anderen Logger wähle das Format «einfacher ADIF-Text» oder importiere die .adi-Datei.

### DX-Cluster auf dem Wasserfall

CWK zeigt die Rufzeichen des **DX-Clusters** auch auf dem Wasserfall und auf dem Panorama des Skimmers, hellblau mit ◆:

- **Mit Log4OM**: aktiviere in den Cluster-Einstellungen von Log4OM den internen **Cluster server** und gib seinen Port in ⚙ › Skimmer und Spots › DX-Cluster ein (ab Werk 7373, Adresse `127.0.0.1`).
- **Mit einem Cluster im Netz**: gib Adresse und Telnet-Port des Knotens ein; das Login ist dein Rufzeichen.

Die Taste **Cluster** unter dem Wasserfall schaltet die Spots ein und aus; sie bleiben 20 Minuten gültig. In der anderen Richtung ist CWK selbst ein kleiner Cluster: Log4OM und andere Programme können sich mit `telnet://localhost:7300` verbinden und bekommen die Stationen des Skimmers.

<div class="pb"></div>

# Teil 3 — Einstellungen und Hilfe

## 17. Einstellungen (⚙)

Die Taste **⚙** öffnet die Einstellungen, aufgeteilt in Registerkarten. **Speichern** behält die Änderungen, **Abbrechen** verwirft sie.

### Verbindung

![⚙ › Verbindung mit der IC-705](manual/ic705/de/ic705-impostazioni.png)

| Einstellung | Was sie macht | Ab Werk |
|---|---|---|
| **Funkgerätetyp** | **Icom IC-705**, **Icom IC-905** oder **Icom IC-9700**. | Icom IC-705 |
| **USB-Port** | **Automatisch (ich suche ihn)**: CWK probiert die COM-Ports und nimmt den, an dem das Funkgerät antwortet. Wähle den COM-Port nur von Hand, wenn Automatisch ihn nicht findet (im Geräte-Manager heißt er «IC-705 Serial Port A (CI-V)» oder «IC-905 / IC-9700 Serial Port A (CI-V)»). | Automatisch |
| **Verbindung** | **USB-Kabel** oder **Netzwerk (WLAN / LAN)** mit IP-Adresse, Benutzer und Passwort (Kapitel 6). | USB-Kabel |
| **XVTR-Offset 1,2 … 241 GHz** | Eine Zeile pro Band: das Häkchen (das Band erscheint neben XVTR), der Offset deines Transverters in MHz (frei, auch mit Nachkommastellen) und die ZF, 2m oder 70cm (Kapitel 7). | Übliche Offsets mit ZF 2m |
| **Soundkarte** | **Automatisch**: der «USB Audio CODEC» des Funkgeräts. Wähle nur dann eine andere, wenn Automatisch die falsche nimmt (zum Beispiel mit zwei angeschlossenen Icom-Geräten). | Automatisch |
| **Verzögerung PTT → CW (ms)** | Mit IC-705, IC-905 und IC-9700 wird die Verzögerung im Funkgerät eingestellt (BK-IN Delay). | 30 |

### Station

| Einstellung | Was sie macht | Ab Werk |
|---|---|---|
| **Sprache** | Automatisch, Italiano, English, Español, Français, Русский oder Deutsch. Gilt ab dem nächsten Start. | Automatisch |
| **Mein Rufzeichen** | Kommt in die Makros anstelle von `{MYCALL}`, ins Log und ins Cluster-Login. | — |
| **Meine Zonen (CQ, ITU)** | Werden selbst aus dem Rufzeichen erkannt. | aus dem Rufzeichen |
| **Mein Name** | Kommt in die Makros anstelle von `{NAME}`. | — |
| **Rapport** | Kommt in die Makros anstelle von `{RST}`. | 599 |

### Anzeige

Intensität des Wasserfalls, **Helligkeit** (☀), **Zoom** des ganzen Fensters (auch Strg + «+» / «−» / 0), Schrift und Größe des dekodierten Textes, des Skimmers und der Makrotasten, **Textfarbe**, **Hintergrundfarbe**, **Große Schrift** (ein Häkchen für alle, die schlecht sehen) und **Farben aus deinem Log** (neu grün, anderes Band gelb, Dupe grau). Die Farben sieht man sofort im Hauptfenster.

### Dekodierung

| Einstellung | Was sie macht | Ab Werk |
|---|---|---|
| **Engine** | Angehakt = **DeepCW** (neuronales Netz, etwa 2 s Verzögerung, viel weniger Fehler). Nicht angehakt = klassisch (antwortet sofort). | DeepCW |
| **Tonhöhe vom Funkgerät** | Benutzt die CW-Tonhöhe des Funkgeräts. Eingeschaltet lassen. | ein |
| **Automatisch einrasten** | Der Decoder folgt der Station auch ein paar zehn Hz daneben. | ein |
| **Automatische Zentrierung (AFC)** | Verschiebt den VFO, damit das Signal auf der Tonhöhe bleibt (auch mit der Taste AFC). | aus |
| **Frequenzwechsel** | Leert den Bildschirm, wenn du Frequenz oder Band wechselst. | ein |
| **Rufzeichen-Datenbank** | MASTER.SCP oder ähnlich; leer = die in CWK eingebaute. Bekannte Rufzeichen werden orange. | leer |

### Skimmer und Spots

Mit IC-705, IC-905 und IC-9700 benutzt der Skimmer das Audio des Filters: **Bandbreite**, **Invertiertes Spektrum** und die Farben der Spots auf dem Panorama des Funkgeräts **haben keine Wirkung** (das Funkgerät zeigt keine Spots). Diese gelten:

| Einstellung | Was sie macht | Ab Werk |
|---|---|---|
| **Erkennungsschwelle (dB)** | Wie weit ein Signal über dem Rauschen liegen muss, um dekodiert zu werden. | 5 |
| **Signale mit DeepCW** | Wie viele Signale mit dem neuronalen Netz dekodiert werden. | 48 |
| **Spots an Log-Programme** | Der kleine DX-Cluster von CWK, ein Telnet-Server auf localhost (Port **7300**). | ein |
| **Cluster** / **Adresse** / **Port** | Spots des DX-Clusters auf dem Wasserfall (Log4OM auf `127.0.0.1:7373` oder ein Knoten im Netz). | aus |

### Contest

Laufende Nummer (`{NR}`), **Auf 001 zurücksetzen**, kurze Ziffern (0 → T, 9 → N) und die **Contest-Makros** F1–F8 und Umschalt + F1–F8 (Kapitel 13).

### Log und Updates

| Einstellung | Was sie macht | Ab Werk |
|---|---|---|
| **UDP-Versand** / **Format** / **Adresse** / **Port** | Schickt das QSO an das Log-Programm (Log4OM, wie WSJT-X/JTDX) auf `127.0.0.1:2237`. | ein |
| **ADIF-Datei** | Wohin jedes QSO angehängt wird. Leer = Dokumente › CWKey › cwkey.adi. | leer |
| **Protokoll für den Entwickler** | **Protokollordner öffnen** und **Bericht kopieren** (Kapitel 20). | — |
| **Wieder anzeigen** | **Ersteinrichtung…** und das **Beitragsfenster** | — |

## 18. Tastenkürzel und Maus

| Taste oder Geste | Was sie macht |
|---|---|
| F1…F8 | Makros der ersten Bank (mit Contest: Contest-Makros) |
| Umschalt + F1…F8 | Makros der zweiten Bank |
| Enter in der Textzeile | sendet den getippten Text |
| Enter im Rufzeichenfeld (Contest an) | CQ, dann Austausch, dann TU und Log |
| Esc | hört auf zu senden |
| Strg + Enter | Log QSO |
| Strg + Entf | leert den Dekodier-Bildschirm |
| Strg + «+» / «−» / 0 | vergrößern / verkleinern / normale Größe |
| Klick auf den Wasserfall | das Funkgerät geht auf dieses Signal |
| Mausrad auf dem Wasserfall | Geschwindigkeit (Strg: Intensität, Umschalt: Weiß) |
| Klick auf das XIT-Schild | XIT ein / aus |
| Pfeile ⌃ ⌄ oder Mausrad auf XIT | ±10 Hz (Umschalt + Mausrad: ±1 Hz) |
| Rechtsklick auf XIT | wechselt das Vorzeichen des Splits |
| Pfeile ⌃ ⌄ oder Mausrad auf WPM | ±1 WPM |
| Klick auf das Panorama des Skimmers | auf VFO A hören |
| Rechtsklick auf das Panorama | im Split auf VFO B senden |
| Mausrad auf dem Panorama | Zoom |
| Klick auf die Pile-Up-Zeile | auf der «nächsten» Frequenz senden |
| Doppelklick auf eine Skimmer-Zeile | geht auf diese Station und öffnet Dekodieren |
| Klick auf ein oranges Rufzeichen | kopiert es ins Rufzeichenfeld |
| Doppelklick auf ein Wort | prüft es mit cty.dat und kopiert es, wenn es ein Rufzeichen ist |
| Rechtsklick auf die orange TX-Zeile | löscht den Sendeverlauf |
| Mausrad oder Klick auf ◐ | Transparenz des Hintergrunds |

## 19. Häufige Probleme

- **Grauer Punkt, «IC-705 nicht gefunden»**: Ist der **USB Driver** von Icom installiert? Ist das Kabel ein **Datenkabel** (nicht nur zum Laden) in der Buchse **[micro USB]**? Ist das Funkgerät an? Kein anderes Programm (Logger, WSJT-X, RS-BA1…) darf den COM-Port offen halten. Versuche, in **⚙ › Verbindung** den COM-Port «IC-705 Serial Port A (CI-V)» von Hand zu wählen.
- **IC-905 nicht gefunden**: das **USB-C**-Kabel gehört in den **Controller** (RC-905), mit installiertem **USB Driver** der IC-905; in **⚙ › Verbindung** muss **Icom IC-905** gewählt sein.
- **IC-9700 nicht gefunden**: Kabel in der Buchse **[USB]** auf der Rückseite, **USB Driver** der IC-9700 installiert und **Icom IC-9700** in **⚙ › Verbindung** gewählt.
- **Mit dem Transverter stimmt die Frequenz nicht ganz**: korrigiere den Offset dieses Bandes in **⚙ › Verbindung** (XVTR-Offset) (Kapitel 7).
- **Das Funkgerät wird nach Änderung der CI-V-Adresse nicht gefunden**: CWK sucht es auch mit anderen Adressen; reicht das nicht, stelle im Funkgerät **CI-V Address = A4h** (IC-705), **ACh** (IC-905) oder **A2h** (IC-9700) ein.
- **Richtige Frequenz, aber keine Dekodierung**: im Funkgerät **MENU › SET › Connectors › USB AF/IF Output** (IC-905: **USB/AV-OUT AF/IF Output**) **› Output Select = AF**. Prüfe in Windows **Einstellungen › Datenschutz › Mikrofon › Desktop-Apps Zugriff auf das Mikrofon erlauben = Ein**. Versuche in **⚙ › Verbindung › Soundkarte**, «USB Audio CODEC» von Hand zu wählen.
- **Der Punkt ist orange**: das Funkgerät ist nicht in CW. CWK schaltet beim Verbinden auf CW; änderst du es von Hand, stell es wieder auf CW.
- **Das Panorama des Skimmers ist leer**: warte nach dem Verbinden ein paar Sekunden; bleibt es leer, trenne und verbinde neu mit **Trennen / Verbinden**.
- **Der Skimmer findet Stationen nicht, die ich weiter weg höre**: das ist normal mit IC-705, IC-905 und IC-9700, es wird nur im Filter dekodiert (Kapitel 1). Dreh am Knopf, um sie ins Filter zu holen.
- **Die Makros senden nicht**: prüfe, dass das Funkgerät in CW ist. Ist Break-in aus, schaltet CWK selbst SEMI ein (es sagt das oben); sendet es immer noch nicht, stelle **BK-IN** von Hand auf SEMI oder FULL.
- **Beim Senden wird der erste Punkt abgeschnitten**: erhöhe **BK-IN Delay** im Funkgerät.
- **Der dekodierte Text ist voller zufälliger Buchstaben**: die Station ist zu schwach oder es gibt QRM; mach das Filter des Funkgeräts enger oder lass **Trust** im Skimmer eingeschaltet.

## 20. Ein Problem melden und das Protokoll schicken

Am schnellsten wird ein Problem gelöst, wenn du dem Entwickler die **Protokolldatei** von CWK schickst, eine Textdatei, in die CWK alles schreibt, was mit dem Funkgerät passiert.

| System | Ordner | Datei |
|---|---|---|
| Windows | `C:\Users\<Name>\Documents\CWKey` | **cwkey-log_…txt** |

Bei jedem Start öffnet CWK ein neues Protokoll, mit **Rufzeichen, Funkgerät, Datum und Uhrzeit** im Namen, zum Beispiel `cwkey-log_IZ0JNY_IC-705_2026-12-04_1325.txt`: wer es bekommt, weiß sofort, von wem und von wann es ist. CWK behält die **letzten 10** und löscht ältere.

Du musst es nicht suchen: drücke in **⚙ › Log und Updates** **Protokollordner öffnen**; das neueste ist das mit dem spätesten Datum und der spätesten Uhrzeit.

1. **Lass das Problem noch einmal auftreten**, damit es im Protokoll steht.
2. Fahre mit der Maus über den **Punkt** und notiere die Meldung.
3. Drücke in ⚙ › Log und Updates **Bericht kopieren**: Version, System, Funkgerät und die letzten Zeilen des Protokolls kommen in die Zwischenablage. Füge sie (Strg + V) in eine Nachricht ein.
4. **Schließe CWK** und hänge das **neueste Protokoll** an ein Issue auf <https://github.com/IZ0JNY/CWKey/issues> an oder schicke es an IZ0JNY.
5. Schreibe das **Funkgerät** (IC-705, IC-905 oder IC-9700, mit seiner Firmware-Version), das **System** (Windows 10, Windows 11), die **CWK-Version** (unter ©) und **was du** vor dem Problem gemacht hast.

### Ausführliches Protokoll

In **⚙ › Log und Updates** gibt es das Kästchen **Ausführliches Protokoll**. Ist es eingeschaltet, kommen ins Protokoll auch jedes vom Skimmer gelesene Rufzeichen (Frequenz, dB, WPM und Text), jeder über den Telnet-Port geschickte Spot, die Programme, die sich mit dem Spot-Port verbinden, und die Zustandswechsel des Funkgeräts. Es ist nur für Tests: schalte es ein, wenn der Entwickler dich darum bittet, und danach wieder aus.

## 21. CWK unterstützen

CWK ist aus der Leidenschaft für CW entstanden. Wenn es dir nützlich ist, hilft ein Beitrag Ivan IZ0JNY und Yasu JI0VIF, es weiterzuentwickeln.

<div class="donate"><a class="pp free" href="https://paypal.me/IZ0JNY">Mit PayPal beitragen (wie viel du möchtest)</a></div>

Im Programm öffnet sich dasselbe Fenster über **©** (Credits) und über **⚙ › Log und Updates**.

Unten im Beitragsfenster und in den Credits steht die Liste der **Unterstützer**, die schon beigetragen haben: danke! Die Liste steht auch im Begrüßungsfenster und CWK aktualisiert sie bei jedem Start selbst von GitHub.

Danke! 73 de IZ0JNY.


---

CWK wird ohne Gewährleistung geliefert. Entwickelt von Ivan IZ0JNY, Yasu JI0VIF und Daniel DA6NEL, mit IC8TEM (Teile aus IP-TRX-CTRL). DeepCW ist von e04 (MIT-Lizenz, <https://github.com/e04/web-deep-cw-decoder>). Die Netzwerkverbindung folgt dem von wfview dokumentierten Icom-Protokoll (W6EL und M0VSE, GPL-3.0, <https://gitlab.com/eliggett/wfview>). cty.dat ist von AD1C (<https://www.country-files.com>). Die Bildschirmfotos von CWK for IC-705 / IC-905 / IC-9700 sind mit einem simulierten Funkgerät gemacht; einige Ausschnitte stammen aus den anderen CWK-Versionen und können leicht abweichen. Für Fragen und Probleme schreib uns: <https://github.com/IZ0JNY/CWKey/issues> · ivan@iz0jny.it · Telegram-Gruppe <https://t.me/CWKeySupport>
