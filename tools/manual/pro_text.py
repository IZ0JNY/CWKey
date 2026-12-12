# Testi nuovi del manuale CWK PRO 1.4 (italiano e inglese), usati da make_pro.py
import re

def _sub(old, new):
    def f(s):
        if old not in s:
            raise SystemExit('testo non trovato: ' + old[:60])
        return s.replace(old, new)
    return f

def _chain(*fs):
    def f(s):
        for g in fs: s = g(s)
        return s
    return f

IT = {}
IT['head'] = """# CWK PRO 1.4 — Manuale d'uso

**La famiglia CWK PRO: CWK for EESDR (SunSDR, SunSDR MB1), CWK for ICOM (IC-7610, IC-7760, IC-7300) e CWK for Flex (FlexRadio). Decodificatore, skimmer e keyer CW con il motore potenziato.**

Versione 1.4 · Sviluppato da Ivan IZ0JNY e Yasu JI0VIF, con IC8TEM · Decodifica DeepCW di e04 · <https://github.com/IZ0JNY/CWKey>

![CWK for EESDR 1.4 in modalità Skimmer](manual/pro/it/pro-skimmer.png)"""
IT['index'] = 'Indice'
IT['part1'] = 'Parte 1 — Per cominciare'
IT['part2'] = 'Parte 2 — Collegare la radio'
IT['part3'] = 'Parte 3 — Le modalità operative'
IT['part4'] = 'Parte 4 — Le impostazioni radio per radio'
IT['part5'] = 'Parte 5 — Altro'
IT['t3'] = 'La prima apertura: benvenuto, lingua, contributo'
IT['t4'] = 'CWK for EESDR: collegare un SunSDR con ExpertSDR3 (TCI)'
IT['t5'] = 'CWK for EESDR: collegare un SunSDR MB1 (TCI + CAT per l\'amplificatore SPE)'
IT['t7'] = 'CWK for ICOM: collegare un IC-7610 o un IC-7760 (USB)'
IT['t27'] = 'CWK for ICOM: collegare un IC-7300 (USB)'
IT['t6'] = 'CWK for Flex: collegare un FlexRadio (SmartSDR)'
IT['t9'] = 'La finestra di CWK in un colpo d\'occhio'
IT['t17'] = 'CWK for EESDR: impostazioni per SunSDR con ExpertSDR3 (TCI)'
IT['t18'] = 'CWK for EESDR: impostazioni per SunSDR MB1'
IT['t20'] = 'CWK for ICOM: impostazioni per IC-7610 / IC-7760'
IT['t19'] = 'CWK for Flex: impostazioni per FlexRadio (SmartSDR)'
IT['t25'] = 'Sostenere CWK'
IT['t28'] = 'Più copie di CWK sullo stesso PC'

IT['family'] = ('La famiglia CWK PRO: un programma per ogni radio', """Dalla 1.4 CWK non è più un unico programma per tutte le radio. È una **famiglia di tre programmi**, uno per ogni marca di radio. Ognuno mostra solo quello che serve alla sua radio: è più semplice da installare e da usare, e sfrutta meglio quello che la radio sa fare.

Tutti e tre hanno lo stesso cuore (**CWK Core**): decodifica DeepCW con il **motore potenziato**, skimmer, macro, Contest, Pile Up, DX Alert e log. Questo manuale li descrive insieme. Dove qualcosa vale solo per un programma, il titolo del capitolo lo dice.

| Programma | Radio | File da scaricare | Cartella di installazione |
|---|---|---|---|
| **CWK for EESDR** | SunSDR2 DX / PRO / QRP con ExpertSDR3 (TCI), SunSDR MB1 | **CWK-EESDR-Setup.exe** (oppure CWK-EESDR.zip) | C:\\Program Files\\CWK EESDR |
| **CWK for ICOM** | Icom IC-7610, IC-7760, IC-7300 | **CWK-ICOM-Setup.exe** (oppure CWK-ICOM.zip) | C:\\Program Files\\CWK ICOM |
| **CWK for Flex** | FlexRadio serie 6000 e 8000, Aurora (SmartSDR) | **CWK-Flex-Setup.exe** (oppure CWK-Flex.zip) | C:\\Program Files\\CWK Flex |

Scarica **solo il programma della tua radio**. Se hai radio di marche diverse puoi installarne più di uno: ognuno ha la sua cartella e non disturba gli altri.

> **Yaesu FTDX10 e Thetis (Hermes Lite 2, ANAN, Red Pitaya)**: per ora non c'è un programma CWK PRO per queste radio. Continua a usare **CWKey 1.2**, che funziona come prima.

### Cosa resta uguale a CWKey 1.2

- **Impostazioni**, **macro** e **log dei QSO** (cwkey.adi) sono quelli di CWKey 1.2: chi arriva dalla 1.2 ritrova tutto, senza rifare niente.
- Le registrazioni, il log e il database dei nominativi restano in **Documenti › CWKey**.
- Il funzionamento di Decode, Skimmer, Pile Up, Contest, DX Alert e delle macro è lo stesso.

### Le versioni

Il numero di versione si vede nel **titolo della finestra**, per esempio «CWK for ICOM 1.4 · sviluppato da Ivan IZ0JNY e Yasu JI0VIF». I nomi dei file invece sono **sempre gli stessi** (CWK-EESDR-Setup.exe, CWK-ICOM-Setup.exe, CWK-Flex-Setup.exe): la versione nuova si installa sopra la vecchia.
""")

IT['new14'] = ('Le novità della 1.4', """### Il motore potenziato (tutti e tre i programmi)

Il nuovo motore di decodifica di CWK Core è **sempre acceso**: non c'è niente da attivare. Lavora dopo DeepCW e serve soprattutto con i **segnali deboli**:

1. **Legge il nominativo intero**, non lettera per lettera. Quando una lettera è incerta sceglie la lettura che ha senso: un nominativo vero del database SCP (MASTER.SCP, già dentro il programma), CQ, 5NN.
2. **Somma le ripetizioni**: una stazione dice il suo nominativo 2 o 3 volte. Il motore mette insieme le ripetizioni invece di giudicarle una per una.
3. **Pulisce i disturbi a impulsi (QRN)** prima di DeepCW.
4. Nello skimmer compaiono anche le stazioni che **solo DeepCW** riesce a leggere.

Nella riga sopra la lista dello skimmer la scritta **(motore potenziato)** ricorda che il motore è acceso. Nelle prove con la radio simulata, con segnali a 3 dB sopra il rumore, il motore potenziato ha letto 39 stazioni su 40, mentre il motore vecchio non ne leggeva nessuna. Il motore usa circa un quarto di CPU in più.

### Trust: solo le righe decodificate bene (tutti e tre)

Accanto ai filtri dello skimmer c'è il tasto **Trust**, acceso di serie. Mostra solo le righe che sono state decodificate bene: un nominativo affidabile, oppure un testo leggibile. Le righe di rumore e di lettere sparse spariscono. Spegnilo per vedere tutto (capitolo 12).

### I riquadri a destra (tutti e tre)

- **CONTEST · CQ WW CW**: con Contest acceso, a destra compare il conto dei QSO, dei moltiplicatori, del ritmo all'ora e dei punti (capitolo 14).
- **DX ALERT**: il DX che aspetti, grande e lampeggiante quando passa; un clic e la radio va su di lui (capitolo 15).
- **599 · NEXT**: in Pile Up, la prossima stazione a cui passare il rapporto.

Con Contest acceso i nominativi hanno i colori dei moltiplicatori: **verde** paese nuovo, **giallo** solo zona CQ nuova, **bianco** nessun moltiplicatore, **grigio** doppio, **arancione** il DX.

### AUTO (solo CWK for EESDR)

Il tasto **AUTO** fa i QSO CW passo passo come WSJT-X: chiama CQ o risponde, passa il rapporto, riceve quello dell'altro, saluta e mette il QSO nel log. Il tuo nominativo, quando qualcuno lo trasmette, diventa **rosso**. Tutto nel capitolo 16.

### CWK for ICOM: la barra dei comandi di Yasu JI0VIF

CWK for ICOM ha una barra tutta sua: bande da 160 a 6 m con un clic, ampiezza dello skimmer, Dual Watch, skimmer sul ricevitore SUB dell'IC-7760 e SPLIT a +1 kHz. Tutto nel capitolo 7.
""")

IT['install'] = ('Installazione', """CWK PRO gira su **Windows 10 e 11 a 64 bit**.

### Con l'installer (consigliato)

1. Scarica il file del tuo programma: **CWK-EESDR-Setup.exe**, **CWK-ICOM-Setup.exe** oppure **CWK-Flex-Setup.exe** (capitolo 1).
2. Fai doppio clic sul file. Se Windows mostra «Windows ha protetto il PC», premi **Ulteriori informazioni › Esegui comunque**.
3. Scegli la lingua dell'installazione e accetta la licenza.
4. Se vuoi, spunta **Icona sul desktop**. Premi **Installa**.
5. Alla fine lascia spuntato **Avvia CWK for …** e premi **Fine**.

L'installer mette il programma **sempre nella stessa cartella** (per esempio **C:\\Program Files\\CWK EESDR**) e crea l'icona nel menu Start. Per aggiornare basta installare la versione nuova sopra la vecchia: **impostazioni, macro e log restano**. Se il programma è aperto, l'installer lo chiude da solo.

Visto che la cartella non cambia mai, puoi far partire CWK da solo all'avvio di Windows: copia l'icona del menu Start nella cartella **Esecuzione automatica** (tasti **Windows + R**, scrivi `shell:startup`, Invio).

### Senza installare (zip)

1. Scarica **CWK-EESDR.zip**, **CWK-ICOM.zip** oppure **CWK-Flex.zip**.
2. Apri lo zip ed estrai il file **.exe** in una cartella a tua scelta.
3. Fai doppio clic sul file .exe.

### Driver per le radio Icom

Per CWK for ICOM servono i driver di Icom: il **USB Driver** (porta CI-V e audio) e, per IC-7610 e IC-7760, il driver IQ del pacchetto «USB I/Q Package for HDSDR». Installali **prima** di collegare i cavi (capitolo 7). Se manca il driver IQ, CWK for ICOM lo dice all'avvio con un pulsante che apre la pagina di Icom.

### Disinstallare

**Impostazioni di Windows › App › CWK for … › Disinstalla**. Impostazioni e log restano sul PC: se reinstalli li ritrovi.
""")

IT['auto'] = ('AUTO: QSO CW guidati (solo CWK for EESDR)', """**AUTO** ti aiuta a fare i QSO CW come fa WSJT-X con l'FT8: CWK trasmette, ascolta, capisce la risposta e passa al passo successivo. Serve soprattutto a chi sta imparando il CW. Il tasto **AUTO** è in alto, accanto a **Decodifica**, e c'è solo in **CWK for EESDR**.

Prima di cominciare scrivi il tuo nominativo in **⚙ › Stazione**.

![AUTO durante un QSO](manual/pro/it/pro-auto.png)

### Chiamare CQ (F1)

1. Premi **AUTO**: diventa verde e a destra del testo compare il riquadro **AUTO · QSO** con i 5 passi.
2. Premi **F1**: CWK trasmette la tua macro F1 (di serie **CQ CQ DE** e il tuo nominativo **K**) e si mette in ascolto.
3. Quando una stazione risponde con il tuo nominativo, CWK la trova e la scrive nella casella del nominativo. Passa il rapporto: «**NOMINATIVO DE TUONOMINATIVO UR 599 599 BK**».
4. Aspetta il rapporto dell'altro, poi saluta: «**TU 73 DE TUONOMINATIVO EE**».
5. Il QSO va **nel log da solo**, come con **Log QSO**.

Se dopo il CQ non risponde nessuno, AUTO ripete il CQ qualche volta e poi si ferma.

### Rispondere a chi chiama CQ (doppio clic)

1. Con **AUTO** acceso, fai **doppio clic** sul nominativo di una stazione che chiama CQ (nel testo o nello skimmer).
2. CWK lo chiama: «**NOMINATIVO DE TUONOMINATIVO TUONOMINATIVO K**».
3. Quando ti risponde con il rapporto, CWK passa il tuo e saluta: «**BK R TU UR 599 599 73 DE TUONOMINATIVO EE**».
4. Il QSO va nel log.

### Cosa vedi

- Le righe trasmesse da AUTO compaiono in **azzurro** con «▶» davanti.
- Il passo in corso è **verde** nel riquadro; sotto, **Cosa succede** spiega in parole semplici cosa sta facendo CWK e cosa vogliono dire le abbreviazioni (CQ, DE, K, UR, BK, 73).
- Il **tuo nominativo**, ogni volta che qualcuno lo trasmette, compare in **rosso**.
- Se CWK non è sicuro di chi ha risposto, lo scrive («forse: …») e aspetta: se è giusto fai doppio clic sul nominativo e continua.

### Fermare AUTO

**Esc** oppure **Stop** fermano subito la trasmissione e spengono AUTO. Anche una macro premuta a mano (diversa da F1) ferma AUTO. Per spegnerlo premi di nuovo **AUTO**.

> I testi del QSO sono fissi (tranne il CQ, che è la tua macro F1). AUTO è stato provato con la radio simulata: la prima volta stai vicino alla radio e tieni la mano su **Esc**.
""")

IT['icom_bar'] = """### La barra dei comandi di CWK for ICOM

![La barra di CWK for ICOM](manual/pro/it/pro-icom.png)

CWK for ICOM ha in alto una barra fatta apposta per le radio Icom da Yasu JI0VIF:

- **RX BAND**: un tasto per ogni banda da **160 a 6 m**. Un clic e la radio va su quella banda, nel tratto CW.
- **RX SPAN**: l'ampiezza di banda dello skimmer, **48, 96 o 192 kHz**.
- **TOOLS**: **DX Alert**, **Pile Up**, **Contest** e **599** (capitoli 13, 14 e 15).
- **SKIMMER**: i filtri **CQ only**, **New only**, il tasto **ON** che accende lo skimmer e **Trust** (capitolo 12).
- Nella riga in alto, a radio collegata: la frequenza **RX / TX**, **SPLIT** e **DUAL-W**.

### SPLIT a +1 kHz

Premi **SPLIT**: la radio va in split e la frequenza di trasmissione diventa quella di ricezione **più 1 kHz**. Puoi poi spostarla con le frecce come sempre. Premi di nuovo **SPLIT** per tornare in simplex.

### Dual Watch e skimmer sul ricevitore SUB (IC-7760)

- **DUAL-W** accende e spegne il **Dual Watch** della radio (MAIN e SUB insieme).
- Sull'**IC-7760**, con Dual Watch acceso e senza split, il tasto **IQ: MAIN / IQ: SUB** sceglie su quale ricevitore lavora lo skimmer. Con **IQ: SUB** lo skimmer guarda la banda del ricevitore SUB, che puoi sintonizzare per conto suo, mentre ascolti e trasmetti sul MAIN.
- Se accendi lo split o spegni il Dual Watch, lo skimmer torna da solo sul MAIN.

Al collegamento CWK for ICOM mette in **CW** sia il MAIN sia il SUB e sceglie il filtro **FIL3**.
"""

IT['fix'] = {
    3: _chain(
        _sub("""2. **La tua radio**: scegli **SunSDR con ExpertSDR3 (TCI)**, **SunSDR MB1**, **FlexRadio (SmartSDR)** oppure **Icom IC-7610 / IC-7760 (USB)**. Sotto compare in due righe cosa fare sulla radio e il campo che serve:""",
             """2. **La tua radio**. Ogni programma mostra solo le sue radio: CWK for EESDR **SunSDR con ExpertSDR3 (TCI)** e **SunSDR MB1**; CWK for ICOM **Icom IC-7610 / IC-7760 (USB)** e **Icom IC-7300 (USB)**; CWK for Flex **FlexRadio (SmartSDR)**. Sotto compare in due righe cosa fare sulla radio e il campo che serve:"""),
        _sub("CWKey è gratuito. Dopo un po'", "Dopo un po'"),
        _sub("Il manuale è disponibile nelle stesse sei lingue.\n\n", ""),
    ),
    25: _sub("CWKey è **gratuito per tutti** e nasce dalla passione per il CW. Se ti piace e lo usi regolarmente, considera di mandare un piccolo contributo a chi lo ha sviluppato: anche un piccolo gesto aiuta a farlo crescere.",
             "CWK nasce dalla passione per il CW. Se ti è utile, un contributo aiuta Ivan IZ0JNY e Yasu JI0VIF a continuare a svilupparlo."),
    28: _chain(
        _sub("Dalla 1.2 puoi", "Puoi"),
        _sub("Per aprire subito una sessione puoi creare un collegamento con `CWKey.exe --session Skimmer2` (sul Mac: `open -n -a CWKey --args --session Skimmer2`).",
             "Per aprire subito una sessione puoi creare un collegamento con il nome del programma seguito da `--session Skimmer2`, per esempio `CWK-EESDR.exe --session Skimmer2` (oppure `CWK-ICOM.exe`, `CWK-Flex.exe`)."),
    ),
}
IT['add'] = {
    7: IT['icom_bar'],
    11: """### Trust: solo le righe decodificate bene

Il tasto **Trust**, a destra sopra la lista, è **acceso di serie**. Con Trust acceso lo skimmer mostra solo le righe decodificate bene: quelle con un nominativo affidabile (letto dal motore potenziato o presente nel database), oppure con un testo leggibile secondo la sicurezza di DeepCW e le parole che hanno senso. Le righe di rumore, con «*» o con lettere sparse, non compaiono.

Spegni **Trust** quando vuoi vedere tutto quello che lo skimmer sente, anche le stazioni più deboli e incerte.
""",
    13: """### Il riquadro CONTEST · CQ WW CW

![Il riquadro Contest](manual/pro/it/pro-contest.png)

Con **Contest** acceso, a destra della lista compare il riquadro **CONTEST · CQ WW CW**:

- **QSO**: i QSO fatti dall'inizio del contest;
- **Molt.**: i moltiplicatori, cioè paesi più zone CQ, contati banda per banda;
- **Rate**: i QSO dell'ultima ora;
- **Punti**: punti per moltiplicatori.

I conti vengono dal log (cwkey.adi). Il tasto **↺** comincia un contest nuovo e azzera il conto. Se accendi Contest più di 4 giorni dopo l'ultima volta, il conto riparte da solo.

Con Contest acceso i nominativi hanno i colori dei moltiplicatori: **verde** paese nuovo, **giallo** solo zona CQ nuova, **bianco** nessun moltiplicatore, **grigio** doppio.
""",
    14: """### Il riquadro DX ALERT

Quando scrivi un DX in **DX Alert**, a destra compare il riquadro **⚠ DX ALERT** con il nominativo grande. Quando lo skimmer sente il DX il riquadro lampeggia; **un clic** sul riquadro porta la radio sulla sua frequenza.
""",
}
IT['foot'] = """CWK è fornito senza garanzie. Sviluppato da Ivan IZ0JNY e Yasu JI0VIF, con IC8TEM (parti da IP-TRX-CTRL). DeepCW è di e04 (licenza MIT, <https://github.com/e04/web-deep-cw-decoder>). cty.dat è di AD1C (<https://www.country-files.com>). Alcune immagini vengono da CWKey 1.2 e possono avere piccole differenze; quelle indicate come «simulate» sono ricostruzioni dell'interfaccia. Segnalazioni: <https://github.com/IZ0JNY/CWKey/issues>"""

EN = {}
EN['head'] = """# CWK PRO 1.4 — User manual

**The CWK PRO family: CWK for EESDR (SunSDR, SunSDR MB1), CWK for ICOM (IC-7610, IC-7760, IC-7300) and CWK for Flex (FlexRadio). CW decoder, skimmer and keyer with the enhanced engine.**

Version 1.4 · Developed by Ivan IZ0JNY and Yasu JI0VIF, with IC8TEM · DeepCW decoding by e04 · <https://github.com/IZ0JNY/CWKey>

![CWK for EESDR 1.4 in Skimmer mode](manual/pro/en/pro-skimmer.png)"""
EN['index'] = 'Contents'
EN['part1'] = 'Part 1 — Getting started'
EN['part2'] = 'Part 2 — Connecting the radio'
EN['part3'] = 'Part 3 — Operating modes'
EN['part4'] = 'Part 4 — Settings radio by radio'
EN['part5'] = 'Part 5 — More'
EN['t3'] = 'First start: welcome, language, contribution'
EN['t4'] = 'CWK for EESDR: connecting a SunSDR with ExpertSDR3 (TCI)'
EN['t5'] = 'CWK for EESDR: connecting a SunSDR MB1 (TCI + CAT for the SPE amplifier)'
EN['t7'] = 'CWK for ICOM: connecting an IC-7610 or IC-7760 (USB)'
EN['t27'] = 'CWK for ICOM: connecting an IC-7300 (USB)'
EN['t6'] = 'CWK for Flex: connecting a FlexRadio (SmartSDR)'
EN['t9'] = 'The CWK window at a glance'
EN['t17'] = 'CWK for EESDR: settings for SunSDR with ExpertSDR3 (TCI)'
EN['t18'] = 'CWK for EESDR: settings for SunSDR MB1'
EN['t20'] = 'CWK for ICOM: settings for IC-7610 / IC-7760'
EN['t19'] = 'CWK for Flex: settings for FlexRadio (SmartSDR)'
EN['t25'] = 'Supporting CWK'
EN['t28'] = 'Several copies of CWK on the same PC'

EN['family'] = ('The CWK PRO family: one program for each radio', """From 1.4 CWK is no longer one program for every radio. It is a **family of three programs**, one for each make of radio. Each one shows only what its radio needs: it is simpler to install and to use, and it makes better use of what the radio can do.

All three share the same heart (**CWK Core**): DeepCW decoding with the **enhanced engine**, skimmer, macros, Contest, Pile Up, DX Alert and log. This manual describes them together. Where something applies to one program only, the chapter title says so.

| Program | Radios | File to download | Install folder |
|---|---|---|---|
| **CWK for EESDR** | SunSDR2 DX / PRO / QRP with ExpertSDR3 (TCI), SunSDR MB1 | **CWK-EESDR-Setup.exe** (or CWK-EESDR.zip) | C:\\Program Files\\CWK EESDR |
| **CWK for ICOM** | Icom IC-7610, IC-7760, IC-7300 | **CWK-ICOM-Setup.exe** (or CWK-ICOM.zip) | C:\\Program Files\\CWK ICOM |
| **CWK for Flex** | FlexRadio 6000 and 8000 series, Aurora (SmartSDR) | **CWK-Flex-Setup.exe** (or CWK-Flex.zip) | C:\\Program Files\\CWK Flex |

Download **only the program for your radio**. If you have radios of different makes you can install more than one: each has its own folder and does not disturb the others.

> **Yaesu FTDX10 and Thetis (Hermes Lite 2, ANAN, Red Pitaya)**: for now there is no CWK PRO program for these radios. Keep using **CWKey 1.2**, which works as before.

### What stays the same as CWKey 1.2

- **Settings**, **macros** and the **QSO log** (cwkey.adi) are those of CWKey 1.2: if you come from 1.2 you find everything, with nothing to set up again.
- Recordings, log and the callsign database stay in **Documents › CWKey**.
- Decode, Skimmer, Pile Up, Contest, DX Alert and the macros work the same way.

### Versions

The version number shows in the **window title**, for example "CWK for ICOM 1.4 · developed by Ivan IZ0JNY and Yasu JI0VIF". The file names are **always the same** (CWK-EESDR-Setup.exe, CWK-ICOM-Setup.exe, CWK-Flex-Setup.exe): the new version installs over the old one.
""")

EN['new14'] = ("What's new in 1.4", """### The enhanced engine (all three programs)

The new decoding engine of CWK Core is **always on**: there is nothing to switch on. It works after DeepCW and helps above all with **weak signals**:

1. **It reads the whole callsign**, not letter by letter. When a letter is uncertain it picks the reading that makes sense: a real callsign from the SCP database (MASTER.SCP, already inside the program), CQ, 5NN.
2. **It adds up the repetitions**: a station sends its callsign 2 or 3 times. The engine puts the repetitions together instead of judging each one alone.
3. **It cleans impulse noise (QRN)** before DeepCW.
4. The skimmer also lists the stations that **only DeepCW** can read.

The words **(enhanced engine)** in the line above the skimmer list remind you that the engine is on. In tests with the simulated radio, with signals 3 dB above the noise, the enhanced engine read 39 stations out of 40, while the old engine read none. The engine uses about a quarter more CPU.

### Trust: only well decoded rows (all three)

Next to the skimmer filters there is the **Trust** button, on by default. It shows only rows that were decoded well: a trusted callsign, or readable text. Rows of noise and scattered letters disappear. Switch it off to see everything (chapter 12).

### The cards on the right (all three)

- **CONTEST · CQ WW CW**: with Contest on, the count of QSOs, multipliers, rate per hour and points appears on the right (chapter 14).
- **DX ALERT**: the DX you are waiting for, big and blinking when it shows up; one click and the radio goes to it (chapter 15).
- **599 · NEXT**: in Pile Up, the next station to give the report to.

With Contest on the callsigns take the multiplier colours: **green** new country, **yellow** new CQ zone only, **white** no multiplier, **grey** dupe, **orange** the DX.

### AUTO (CWK for EESDR only)

The **AUTO** button runs CW QSOs step by step like WSJT-X: it calls CQ or answers, sends the report, receives the other station's report, says goodbye and logs the QSO. Your own callsign turns **red** when someone sends it. All in chapter 16.

### CWK for ICOM: the control bar by Yasu JI0VIF

CWK for ICOM has a bar of its own: bands from 160 to 6 m with one click, skimmer width, Dual Watch, skimmer on the IC-7760 SUB receiver and SPLIT at +1 kHz. All in chapter 7.
""")

EN['install'] = ('Installation', """CWK PRO runs on **64-bit Windows 10 and 11**.

### With the installer (recommended)

1. Download the file for your program: **CWK-EESDR-Setup.exe**, **CWK-ICOM-Setup.exe** or **CWK-Flex-Setup.exe** (chapter 1).
2. Double-click the file. If Windows shows "Windows protected your PC", press **More info › Run anyway**.
3. Choose the setup language and accept the licence.
4. If you like, tick **Desktop icon**. Press **Install**.
5. At the end leave **Start CWK for …** ticked and press **Finish**.

The installer always puts the program **in the same folder** (for example **C:\\Program Files\\CWK EESDR**) and creates the Start menu icon. To update, just install the new version over the old one: **settings, macros and log stay**. If the program is open, the installer closes it by itself.

Since the folder never changes, you can have CWK start with Windows: copy the Start menu icon into the **Startup** folder (keys **Windows + R**, type `shell:startup`, Enter).

### Without installing (zip)

1. Download **CWK-EESDR.zip**, **CWK-ICOM.zip** or **CWK-Flex.zip**.
2. Open the zip and extract the **.exe** file into a folder of your choice.
3. Double-click the .exe file.

### Drivers for Icom radios

CWK for ICOM needs Icom's drivers: the **USB Driver** (CI-V port and audio) and, for IC-7610 and IC-7760, the IQ driver from the "USB I/Q Package for HDSDR". Install them **before** connecting the cables (chapter 7). If the IQ driver is missing, CWK for ICOM says so at start with a button that opens Icom's page.

### Uninstalling

**Windows Settings › Apps › CWK for … › Uninstall**. Settings and log stay on the PC: if you install again you find them.
""")

EN['auto'] = ('AUTO: guided CW QSOs (CWK for EESDR only)', """**AUTO** helps you make CW QSOs the way WSJT-X does with FT8: CWK transmits, listens, understands the answer and moves to the next step. It is meant above all for those who are learning CW. The **AUTO** button is at the top, next to **Decode**, and exists only in **CWK for EESDR**.

Before you start, enter your callsign in **⚙ › Station**.

![AUTO during a QSO](manual/pro/en/pro-auto.png)

### Calling CQ (F1)

1. Press **AUTO**: it turns green and the **AUTO · QSO** card with the 5 steps appears to the right of the text.
2. Press **F1**: CWK sends your F1 macro (by default **CQ CQ DE** and your callsign **K**) and listens.
3. When a station answers with your callsign, CWK finds it and puts it in the callsign box. It sends the report: "**CALL DE YOURCALL UR 599 599 BK**".
4. It waits for the other station's report, then says goodbye: "**TU 73 DE YOURCALL EE**".
5. The QSO goes **into the log by itself**, as with **Log QSO**.

If nobody answers the CQ, AUTO repeats it a few times and then stops.

### Answering a station calling CQ (double-click)

1. With **AUTO** on, **double-click** the callsign of a station calling CQ (in the text or in the skimmer).
2. CWK calls it: "**CALL DE YOURCALL YOURCALL K**".
3. When it answers with the report, CWK sends yours and says goodbye: "**BK R TU UR 599 599 73 DE YOURCALL EE**".
4. The QSO goes into the log.

### What you see

- Lines sent by AUTO show in **light blue** with "▶" in front.
- The current step is **green** in the card; below it, **What is happening** explains in plain words what CWK is doing and what the abbreviations mean (CQ, DE, K, UR, BK, 73).
- **Your callsign**, whenever someone sends it, shows in **red**.
- If CWK is not sure who answered, it says so ("maybe: …") and waits: if it is right, double-click the callsign and it carries on.

### Stopping AUTO

**Esc** or **Stop** halt the transmission at once and switch AUTO off. A macro pressed by hand (other than F1) also stops AUTO. To switch it off press **AUTO** again.

> The QSO texts are fixed (except the CQ, which is your F1 macro). AUTO was tested with the simulated radio: the first time stay close to the radio and keep a hand on **Esc**.
""")

EN['icom_bar'] = """### The CWK for ICOM control bar

![The CWK for ICOM bar](manual/pro/en/pro-icom.png)

At the top CWK for ICOM has a bar made for Icom radios by Yasu JI0VIF:

- **RX BAND**: one button for each band from **160 to 6 m**. One click and the radio goes to that band, in the CW segment.
- **RX SPAN**: the skimmer bandwidth, **48, 96 or 192 kHz**.
- **TOOLS**: **DX Alert**, **Pile Up**, **Contest** and **599** (chapters 13, 14 and 15).
- **SKIMMER**: the **CQ only** and **New only** filters, the **ON** button that switches the skimmer on, and **Trust** (chapter 12).
- In the top line, with the radio connected: the **RX / TX** frequency, **SPLIT** and **DUAL-W**.

### SPLIT at +1 kHz

Press **SPLIT**: the radio goes into split and the transmit frequency becomes the receive frequency **plus 1 kHz**. You can then move it with the arrows as usual. Press **SPLIT** again to go back to simplex.

### Dual Watch and the skimmer on the SUB receiver (IC-7760)

- **DUAL-W** switches the radio's **Dual Watch** (MAIN and SUB together) on and off.
- On the **IC-7760**, with Dual Watch on and no split, the **IQ: MAIN / IQ: SUB** button chooses which receiver the skimmer works on. With **IQ: SUB** the skimmer watches the band of the SUB receiver, which you can tune on its own, while you listen and transmit on MAIN.
- If you switch split on or Dual Watch off, the skimmer goes back to MAIN by itself.

When it connects, CWK for ICOM puts both MAIN and SUB in **CW** and picks the **FIL3** filter.
"""

EN['fix'] = {
    3: _chain(
        _sub("""2. **Your radio**: pick **SunSDR with ExpertSDR3 (TCI)**, **SunSDR MB1**, **FlexRadio (SmartSDR)** or **Icom IC-7610 / IC-7760 (USB)**. Two lines underneath say what to do on the radio, and the field you need appears:""",
             """2. **Your radio**. Each program shows only its own radios: CWK for EESDR **SunSDR with ExpertSDR3 (TCI)** and **SunSDR MB1**; CWK for ICOM **Icom IC-7610 / IC-7760 (USB)** and **Icom IC-7300 (USB)**; CWK for Flex **FlexRadio (SmartSDR)**. Two lines underneath say what to do on the radio, and the field you need appears:"""),
        _sub("CWKey is free. After you", "After you"),
        _sub("The manual is available in the same six languages.\n\n", ""),
    ),
    25: _sub("CWKey is **free for everyone** and was born from a passion for CW. If you like it and use it regularly, please consider sending a small contribution to its developer: even a small gesture helps it grow.",
             "CWK was born from a passion for CW. If you find it useful, a contribution helps Ivan IZ0JNY and Yasu JI0VIF keep developing it."),
    28: _chain(
        _sub("From 1.2 you can", "You can"),
        _sub("To open a session directly you can make a shortcut with `CWKey.exe --session Skimmer2` (on Mac: `open -n -a CWKey --args --session Skimmer2`).",
             "To open a session directly you can make a shortcut with the program name followed by `--session Skimmer2`, for example `CWK-EESDR.exe --session Skimmer2` (or `CWK-ICOM.exe`, `CWK-Flex.exe`)."),
    ),
}
EN['add'] = {
    7: EN['icom_bar'],
    11: """### Trust: only well decoded rows

The **Trust** button, on the right above the list, is **on by default**. With Trust on, the skimmer shows only well decoded rows: those with a trusted callsign (read by the enhanced engine or found in the database), or with text that is readable by DeepCW's confidence and by words that make sense. Rows of noise, with "*" or with scattered letters, do not show.

Switch **Trust** off when you want to see everything the skimmer hears, even the weakest and most uncertain stations.
""",
    13: """### The CONTEST · CQ WW CW card

![The Contest card](manual/pro/en/pro-contest.png)

With **Contest** on, the **CONTEST · CQ WW CW** card appears to the right of the list:

- **QSO**: the QSOs made since the start of the contest;
- **Mults**: the multipliers, that is countries plus CQ zones, counted band by band;
- **Rate**: the QSOs of the last hour;
- **Points**: points times multipliers.

The counts come from the log (cwkey.adi). The **↺** button starts a new contest and resets the count. If you switch Contest on more than 4 days after the last time, the count starts again by itself.

With Contest on the callsigns take the multiplier colours: **green** new country, **yellow** new CQ zone only, **white** no multiplier, **grey** dupe.
""",
    14: """### The DX ALERT card

When you type a DX in **DX Alert**, the **⚠ DX ALERT** card with the callsign in big letters appears on the right. When the skimmer hears the DX the card blinks; **one click** on the card takes the radio to its frequency.
""",
}
EN['foot'] = """CWK comes with no warranty. Developed by Ivan IZ0JNY and Yasu JI0VIF, with IC8TEM (parts from IP-TRX-CTRL). DeepCW is by e04 (MIT licence, <https://github.com/e04/web-deep-cw-decoder>). cty.dat is by AD1C (<https://www.country-files.com>). Some images come from CWKey 1.2 and may differ slightly; those marked "simulated" are reconstructions of the interface. Reports: <https://github.com/IZ0JNY/CWKey/issues>"""

TXT = {'it': IT, 'en': EN}
