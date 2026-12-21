# python3 tools/manual/make_mb1.py it|en 064|065 out.md
# Manuale di SunKeyMB1 ricavato da quello di CWKey (docs/MANUALE.md / docs/MANUAL.md):
# niente FlexRadio, solo Windows, nomi e file di SunKeyMB1, capitolo 5 sul CAT Kenwood per l'amplificatore.
# Con 064 toglie le parti marcate <!--v065-->…<!--/v065--> e il tasto Scollega/Collega (arrivati con la 0.6.5).
import re, sys

lang, ver, out = sys.argv[1], sys.argv[2], sys.argv[3]
it = lang == 'it'
src = 'docs/MANUALE.md' if it else 'docs/MANUAL.md'
t = open(src, encoding='utf-8').read()
L = lambda a, b: a if it else b


def rep(old, new, count=1):
    global t
    n = t.count(old)
    assert n == count, f'{old[:70]!r}: {n} invece di {count}'
    t = t.replace(old, new)


def sub(pat, new, count=1, flags=re.S | re.M):
    global t
    t, n = re.subn(pat, new, t, flags=flags)
    assert n == count, f'{pat[:70]!r}: {n} invece di {count}'


def section(num):  # testo del capitolo «## num. …» fino al successivo
    m = re.search(rf'^## {num}\. .*?(?=^## )', t, re.S | re.M)
    assert m, num
    return m


# --- 0.6.4: via le novità della 0.6.5
if ver == '064':
    t = re.sub(r'<!--v065-->.*?<!--/v065-->\n?', '', t, flags=re.S)
    t = t.replace('Versione 0.6.5', 'Versione 0.6.4').replace('Version 0.6.5', 'Version 0.6.4')
    # tabella della schermata Decodifica: senza la riga 1 (Scollega/Collega) e numeri indietro di uno
    m = section(7)
    rows = m.group(0).split('\n')
    keep = []
    for r in rows:
        if re.match(r'\| 1 \| \*\*(Scollega|Disconnect)', r):
            continue
        r = re.sub(r'^\| (\d+) \|', lambda x: f'| {int(x.group(1)) - 1} |', r)
        keep.append(r)
    t = t[:m.start()] + '\n'.join(keep) + t[m.end():]
else:
    t = re.sub(r'<!--/?v065-->', '', t)

# --- titolo, sottotitolo, versione
rep('# CWKey — ' + L("Manuale d'uso", 'User Manual'), '# SunKeyMB1 — ' + L("Manuale d'uso", 'User Manual'))
sub(r'^\*\*' + L('Decodificatore, skimmer e keyer CW per SunSDR', 'CW decoder, skimmer and keyer for SunSDR') + r'.*?\*\*$',
    L("**Decodificatore, skimmer e keyer CW per l'Expert Electronics MB1 (ExpertSDR3, TCI), con CAT Kenwood per l'amplificatore**",
      '**CW decoder, skimmer and keyer for the Expert Electronics MB1 (ExpertSDR3, TCI), with Kenwood CAT for the amplifier**'))
rep(L(' (prima si chiamava SunKey) · ', ' (formerly SunKey) · '), L(" · Edizione di CWKey per l'MB1, solo Windows · ", ' · CWKey edition for the MB1, Windows only · '))

# --- indice
rep(L('4. Prima configurazione con un SunSDR', '4. First setup with a SunSDR'), L('4. Prima configurazione', '4. First setup'), 2)
rep(L('5. FlexRadio (SmartSDR): configurazione e differenze', '5. FlexRadio (SmartSDR): setup and differences'),
    L("5. CAT Kenwood su porta COM: l'amplificatore", '5. Kenwood CAT on a COM port: the amplifier'), 2)

# --- capitolo 1
sub(L(r"^CWKey \(fino alla versione 0\.5.*?^La radio si sceglie in \*\*⚙ › Radio\*\*\. In tutti e due i casi non servono cavi audio, schede audio virtuali, porte seriali o CAT\. In un'unica piccola finestra, che può stare trasparente sopra il panorama della radio, hai:",
      r"^CWKey \(called \*\*SunKey\*\* up to version 0\.5.*?^You choose the radio in \*\*⚙ › Radio\*\*\. Either way you need no audio cables, virtual sound cards, serial ports or CAT\. In one small window, which can sit transparent over the radio's panorama, you get:"),
    L("SunKeyMB1 è l'edizione di **CWKey** per l'**Expert Electronics MB1**: gira sul PC interno dell'MB1 (Windows), accanto a **ExpertSDR3**, e si collega alla radio con il **TCI**. Funziona anche con le **SunSDR** e le altre radio gestite da ExpertSDR3. Rispetto a CWKey ha in più una **porta CAT Kenwood** su una porta seriale COM del retro dell'MB1, per pilotare un **amplificatore** (per esempio SPE Expert 1K o 1.5K): è spiegata nel capitolo 5.\n\nPer ricevere e trasmettere non servono cavi audio né schede audio virtuali. In un'unica piccola finestra, che può stare trasparente sopra il panorama della radio, hai:",
      "SunKeyMB1 is the **CWKey** edition for the **Expert Electronics MB1**: it runs on the MB1's internal PC (Windows), next to **ExpertSDR3**, and talks to the radio through **TCI**. It also works with **SunSDR** and the other radios run by ExpertSDR3. Compared with CWKey it adds a **Kenwood CAT port** on one of the serial COM ports at the back of the MB1, to drive an **amplifier** (for example SPE Expert 1K or 1.5K): see chapter 5.\n\nTo receive and transmit you need no audio cables or virtual sound cards. In one small window, which can sit transparent over the radio panorama, you get:"))

# --- capitolo 2
sub(L(r'^Questo è lo schema con un \*\*SunSDR\*\*\..*?$', r'^This is the diagram with a \*\*SunSDR\*\*\..*?$'),
    L("SunKeyMB1 e ExpertSDR3 girano sullo stesso PC, quello interno dell'MB1. L'amplificatore, se c'è, si collega con un cavo seriale a una porta COM del retro (capitolo 5).",
      "SunKeyMB1 and ExpertSDR3 run on the same PC, the MB1's internal one. The amplifier, if any, connects with a serial cable to a COM port at the back (chapter 5)."))
rep(L('Schema dei collegamenti con un SunSDR', 'Connections with a SunSDR'), L('Schema dei collegamenti', 'Connections'))

# --- capitolo 3: solo Windows
m = section(3)
t = t[:m.start()] + L(
"""## 3. Installazione

SunKeyMB1 è per **Windows 10 e 11 (64 bit)** ed è pensato per il PC interno dell'MB1, dove gira anche ExpertSDR3. Si scarica dalla pagina **Releases** del progetto, nelle release che si chiamano **SunKeyMB1** (tag che cominciano con `mb1-v`): <https://github.com/IZ0JNY/HF-Sun-SDR/releases>

C'è un solo file, **SunKeyMB1-Setup.exe**: è l'installer. All'inizio chiede la lingua (italiano o inglese), che sarà anche la lingua del programma. Crea l'icona nel menu Start e, se vuoi, sul desktop, e installa anche questo manuale.

Il programma non è firmato digitalmente, quindi Windows SmartScreen può avvisare «Windows ha protetto il PC». Scegli **Ulteriori informazioni** e poi **Esegui comunque**.

Il database dei nominativi (SCP.DB) e l'elenco dei prefissi (cty.dat) sono già dentro il programma: non devi scaricare altro.

**SunKeyMB1 e CWKey possono stare sullo stesso PC**: impostazioni, macro e log sono separati (SunKeyMB1 usa Documenti › SunKeyMB1). Se avevi una versione precedente di SunKeyMB1, l'installer la aggiorna e ritrovi tutto come prima.

""",
"""## 3. Installation

SunKeyMB1 is for **Windows 10 and 11 (64-bit)** and is meant for the MB1's internal PC, where ExpertSDR3 runs too. Download it from the project's **Releases** page, in the releases named **SunKeyMB1** (tags starting with `mb1-v`): <https://github.com/IZ0JNY/HF-Sun-SDR/releases>

There is a single file, **SunKeyMB1-Setup.exe**: the installer. It first asks for the language (Italian or English), which is also the program language. It creates the Start menu icon and, if you want, a desktop icon, and installs this manual too.

The program is not digitally signed, so Windows SmartScreen may say "Windows protected your PC". Choose **More info** and then **Run anyway**.

The callsign database (SCP.DB) and the prefix list (cty.dat) are already inside the program: nothing else to download.

**SunKeyMB1 and CWKey can live on the same PC**: settings, macros and logs are separate (SunKeyMB1 uses Documents › SunKeyMB1). If you had an earlier SunKeyMB1, the installer updates it and everything is as before.

""") + t[m.end():]

# --- capitolo 4
sub(L(r' \*\*Se hai un FlexRadio\*\*, fai i passi del capitolo 5.*?tutto il resto è uguale\.', r' \*\*If you have a FlexRadio\*\*, do the steps in chapter 5.*?everything else is the same\.'), '')

# --- capitolo 5: via il Flex, dentro il CAT
m = section(5)
cat = L(
"""## 5. CAT Kenwood su porta COM: l'amplificatore

SunKeyMB1 ha una cosa in più rispetto a CWKey: una **porta CAT** che emula una radio **Kenwood** su una delle porte seriali **COM** del retro dell'MB1. Serve agli apparati che leggono frequenza e modo della radio da un cavo seriale, prima di tutto gli **amplificatori** come lo **SPE Expert 1K o 1.5K**, che così cambiano banda da soli quando cambi banda su ExpertSDR3. La frequenza arriva da ExpertSDR3 con il TCI e SunKeyMB1 la passa sulla porta COM: non serve nessun altro programma.

![La sezione CAT nelle impostazioni di SunKeyMB1](manual/IMG/cat.png)

### Passo 1 — Il cavo

Collega con un **cavo seriale** una porta **COM** del retro dell'MB1 alla presa **CAT** dell'amplificatore. Per sapere che numero ha la porta in Windows: tasto destro su **Start › Gestione dispositivi › Porte (COM e LPT)**.

### Passo 2 — Le impostazioni in SunKeyMB1

Apri **⚙**: subito sotto il collegamento TCI c'è la sezione **CAT Kenwood su porta COM (amplificatore)**, che c'è solo in SunKeyMB1.

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Porta CAT** | spunta **accesa (emula una radio Kenwood)** per aprire la porta | spenta |
| **Porta COM** | la porta del cavo: COM1…COM4 e le altre trovate nel PC | COM1 |
| **Velocità (baud)** | da 1200 a 115200; sempre 8 bit, nessuna parità, 1 bit di stop (8N1), senza controllo di flusso | 4800 |
| **Radio emulata** | TS-2000 (ID019), TS-480 (ID020), TS-590S (ID021) o TS-590SG (ID023): scegli quella che l'apparato si aspetta | TS-2000 |
| **Invio automatico** | manda la frequenza (comando `IF;`) a ogni cambio di frequenza, modo o banda, per gli apparati che ascoltano senza fare domande | acceso |

Premi **Salva**: la porta si apre subito.

### Passo 3 — L'amplificatore

Nel menu di configurazione dell'amplificatore, per la porta CAT che hai collegato, scegli **KENWOOD** e la **stessa velocità** messa in SunKeyMB1 (per esempio 4800). Poi cambia banda su ExpertSDR3: l'amplificatore deve seguirla.

### Cosa capisce la porta CAT

SunKeyMB1 risponde ai comandi Kenwood più usati, sia per leggere sia per comandare la radio: **FA** e **FB** (frequenza dei VFO A e B), **IF** (stato completo), **MD** (modo), **ID** (modello), **TX**/**RX** (trasmissione e ricezione), **FT**/**FR** (VFO di trasmissione e di ricezione), **AI** (informazioni automatiche), **KS** (velocità CW), **KY** (testo CW da trasmettere), **SM** (S-meter) e **PS** (accensione).

### Se non funziona

- **L'amplificatore non cambia banda**: controlla che in SunKeyMB1 la porta CAT sia accesa e che porta COM e velocità siano le stesse dell'amplificatore, impostato su KENWOOD. Il pallino in alto deve essere verde: senza TCI la frequenza non arriva.
- **La porta non si apre**: un altro programma la sta usando (per esempio un altro software CAT): chiudilo, oppure scegli un'altra COM.
- **Il numero della COM non c'è nell'elenco**: guarda in Gestione dispositivi se Windows la vede; un adattatore USB-seriale compare con il suo numero dopo averlo collegato.

""",
"""## 5. Kenwood CAT on a COM port: the amplifier

SunKeyMB1 has one thing more than CWKey: a **CAT port** that emulates a **Kenwood** radio on one of the serial **COM** ports at the back of the MB1. It is for devices that read the radio frequency and mode from a serial cable, above all **amplifiers** such as the **SPE Expert 1K or 1.5K**, which then change band by themselves when you change band in ExpertSDR3. The frequency comes from ExpertSDR3 over TCI and SunKeyMB1 passes it to the COM port: no other program is needed.

![The CAT section in the SunKeyMB1 settings](manual/IMG/cat.png)

### Step 1 — The cable

Connect a **serial cable** from a **COM** port at the back of the MB1 to the amplifier's **CAT** socket. To find the port number in Windows: right click **Start › Device Manager › Ports (COM & LPT)**.

### Step 2 — The settings in SunKeyMB1

Open **⚙**: right below the TCI connection there is the **Kenwood CAT on COM port (amplifier)** section, found only in SunKeyMB1.

| Setting | What it does | Default |
|---|---|---|
| **CAT port** | tick **on (emulates a Kenwood radio)** to open the port | off |
| **COM port** | the cable's port: COM1…COM4 and any others found on the PC | COM1 |
| **Speed (baud)** | 1200 to 115200; always 8 bits, no parity, 1 stop bit (8N1), no flow control | 4800 |
| **Emulated radio** | TS-2000 (ID019), TS-480 (ID020), TS-590S (ID021) or TS-590SG (ID023): pick the one the device expects | TS-2000 |
| **Automatic send** | sends the frequency (`IF;` command) on every frequency, mode or band change, for devices that listen without asking | on |

Press **Save**: the port opens straight away.

### Step 3 — The amplifier

In the amplifier's setup menu, for the CAT port you connected, choose **KENWOOD** and the **same speed** set in SunKeyMB1 (for example 4800). Then change band in ExpertSDR3: the amplifier should follow.

### What the CAT port understands

SunKeyMB1 answers the most common Kenwood commands, both to read and to control the radio: **FA** and **FB** (VFO A and B frequency), **IF** (full status), **MD** (mode), **ID** (model), **TX**/**RX** (transmit and receive), **FT**/**FR** (transmit and receive VFO), **AI** (auto information), **KS** (CW speed), **KY** (CW text to send), **SM** (S-meter) and **PS** (power).

### If it does not work

- **The amplifier does not change band**: check that the CAT port is on in SunKeyMB1 and that COM port and speed match the amplifier, set to KENWOOD. The dot at the top must be green: without TCI no frequency comes in.
- **The port does not open**: another program is using it (for example other CAT software): close it, or pick another COM.
- **The COM number is not in the list**: check in Device Manager that Windows sees it; a USB-serial adapter shows up with its number once plugged in.

""")
t = t[:m.start()] + cat + t[m.end():]

# --- capitolo 6
sub(L(r'^- \*\*Radio › Tipo di radio\*\*:.*?$', r'^- \*\*Radio › Radio type\*\*:.*?$'),
    L("- **Radio › Tipo di radio**: lascia **SunSDR (ExpertSDR3, TCI)**, che è quella dell'MB1.\n- **CAT Kenwood su porta COM (amplificatore)**: c'è solo in SunKeyMB1, vedi il capitolo 5.",
      "- **Radio › Radio type**: leave **SunSDR (ExpertSDR3, TCI)**, which is the MB1's.\n- **Kenwood CAT on COM port (amplifier)**: only in SunKeyMB1, see chapter 5."))
rep(L('- **Collegamento TCI** (solo SunSDR): ', '- **TCI connection** (SunSDR only): '), L('- **Collegamento TCI**: ', '- **TCI connection**: '))
sub(L(r' Con un Flex questo valore si regola in SmartSDR \(TX Delay\)\.', r' With a Flex this is set in SmartSDR \(TX Delay\)\.'), '')
# schermate delle impostazioni: in SunKeyMB1 la finestra è più lunga (c'è la sezione CAT)
rep(L('![Impostazioni, seconda parte](manual/it/settings-2.png)\n\n', '![Settings, part two](manual/en/settings-2.png)\n\n'), '')
rep(L('![Impostazioni, terza parte](manual/it/settings-3.png)\n\n', '![Settings, part three](manual/en/settings-3.png)\n\n'), '')
rep(L('- **Log QSO (Log4OM)**', '- **Log QSO (Log4OM)**'),
    L('![Impostazioni, seconda parte](manual/it/settings-2.png)\n\n- **Log QSO (Log4OM)**', '![Settings, part two](manual/en/settings-2.png)\n\n- **Log QSO (Log4OM)**'))
if ver == '065':
    rep(L('- **Aspetto del testo**', '- **Text appearance**'),
        L('![Impostazioni, terza parte](manual/it/settings-3.png)\n\n- **Aspetto del testo**', '![Settings, part three](manual/en/settings-3.png)\n\n- **Text appearance**'))
    rep('- **Skimmer**: ', L('![Impostazioni, quarta parte](manual/it/settings-4.png)\n\n- **Skimmer**: ', '![Settings, part four](manual/en/settings-4.png)\n\n- **Skimmer**: '))
    rep(L('qui sotto è divisa in tre parti', 'qui sotto è divisa in tre parti'), L('qui sotto è divisa in quattro parti', 'qui sotto è divisa in quattro parti')) if it else None
else:
    rep('- **Skimmer**: ', L('![Impostazioni, terza parte](manual/it/settings-3.png)\n\n- **Skimmer**: ', '![Settings, part three](manual/en/settings-3.png)\n\n- **Skimmer**: '))
if not it and ver == '065':
    t = re.sub(r'(three|3) parts', 'four parts', t, count=1)

# --- capitoli 12, 13, 14: frasi sul Flex
sub(L(r'^Con un \*\*FlexRadio\*\* CWKey usa invece.*?\n\n', r'^With a \*\*FlexRadio\*\*, CWKey uses the \*\*slice XIT\*\*.*?\n\n'), '')
sub(L(r" Con un Flex lo scarto va nell'XIT della slice \(fino a ±99 kHz\)\.", r' With a Flex the offset goes into the slice XIT \(up to ±99 kHz\)\.'), '')
sub(r'^!\[[^\]]*\]\(manual/(it|en)/ill-panorama-flex\.png\)\n\n', '')
sub(L(r' \(con un Flex solo AR e BT, vedi capitolo 5\)', r' \(on a Flex only AR and BT, see chapter 5\)'), '')
sub(L(r"il TCI e l'API del Flex non permettono di cambiarli", r'TCI and the Flex API do not allow changing them'), L('il TCI non permette di cambiarli', 'TCI does not allow changing them'), 1 if ver == '065' else 0)

# --- capitolo 20: aggiornamenti
sub(L(r'dove scegli il file per il tuo sistema \(per esempio l\'installer CWKey-Setup\.exe\)\.', r'where you pick the file for your system \(for example the CWKey-Setup\.exe installer\)\.'),
    L("dove scarichi l'installer SunKeyMB1-Setup.exe. SunKeyMB1 guarda solo le release di SunKeyMB1 (tag `mb1-v…`), non quelle di CWKey.",
      'where you download the SunKeyMB1-Setup.exe installer. SunKeyMB1 only looks at SunKeyMB1 releases (`mb1-v…` tags), not at CWKey ones.'))

# --- capitolo 22: problemi comuni
t = re.sub(r'^- \*\*Flex: .*\n', '', t, flags=re.M)
t = re.sub(r'^- \*\*macOS .*\n', '', t, flags=re.M)
rep(L('- **SunSDR: il pallino resta grigio**', '- **SunSDR: the dot stays grey**'), L('- **Il pallino resta grigio**', '- **The dot stays grey**'))
sub(L(r' \(con un Flex, il TX Delay in SmartSDR\)', r' \(on a Flex, TX Delay in SmartSDR\)'), '')
sub(L(r'(- \*\*Niente spot su ExpertSDR3 o SmartSDR\*\*.*?\n)', r'(- \*\*No spots on ExpertSDR3 or SmartSDR\*\*.*?\n)'),
    r'\1' + L("- **L'amplificatore non cambia banda**: vedi «Se non funziona» nel capitolo 5.\n", '- **The amplifier does not change band**: see "If it does not work" in chapter 5.\n'))

# --- capitolo 23: registro
t = re.sub(r'^\| (macOS|Linux) \|.*\n', '', t, flags=re.M)
rep(L('(per esempio SunSDR2 DX, FLEX-8600)', '(for example SunSDR2 DX, FLEX-8600)'), L("(MB1, oppure SunSDR2 DX…)", '(MB1, or SunSDR2 DX…)'))
rep(L('(Windows 11, macOS…)', '(Windows 11, macOS…)'), L('(Windows 10 o 11)', '(Windows 10 or 11)'))
sub(L(r'^\*\*Sul Mac\*\*.*?\n\n', r'^\*\*On a Mac\*\*.*?\n\n'), '')
rep(L('(collegamento, slice, flussi audio e IQ, errori)', '(connection, slice, audio and IQ streams, errors)'),
    L('(collegamento, flussi audio e IQ, porta CAT, errori)', '(connection, audio and IQ streams, CAT port, errors)'))

# --- SmartSDR rimasto nelle frasi comuni
for a in ([' o da SmartSDR', ' o di SmartSDR', ' o in SmartSDR', ' o SmartSDR', '/SmartSDR'] if it else [' or SmartSDR', '/SmartSDR']):
    t = t.replace(a, '')

# --- nomi e file
t = t.replace('cwkey-log.txt', 'sunkeymb1-log.txt').replace('cwkey.adi', 'sunkeymb1.adi').replace('CWKey', 'SunKeyMB1')
t = t.replace('item_name=SunKeyMB1', 'item_name=CWKey')  # le offerte restano per il progetto CWKey
t = t.replace("SunKeyMB1 è l'edizione di **SunKeyMB1**", "SunKeyMB1 è l'edizione di **CWKey**").replace('SunKeyMB1 is the **SunKeyMB1** edition', 'SunKeyMB1 is the **CWKey** edition')
t = t.replace('Edizione di SunKeyMB1 per', 'Edizione di CWKey per').replace('SunKeyMB1 edition for the MB1', 'CWKey edition for the MB1')
t = t.replace('rispetto a SunKeyMB1', 'rispetto a CWKey').replace('more than SunKeyMB1', 'more than CWKey')
t = t.replace('**SunKeyMB1 e SunKeyMB1 possono', '**SunKeyMB1 e CWKey possono').replace('**SunKeyMB1 and SunKeyMB1 can', '**SunKeyMB1 and CWKey can')
t = t.replace('non quelle di SunKeyMB1.', 'non quelle di CWKey.').replace('not at SunKeyMB1 ones.', 'not at CWKey ones.')
t = t.replace('**SunKeyMB1-Manuale.pdf**', '**SunKeyMB1-Manuale.pdf**')

# --- immagini dell'edizione MB1
t = t.replace(f'](manual/{lang}/', f'](manual/IMG/')
t = t.replace('manual/IMG/', f'manual/mb1{"-064" if ver == "064" else ""}/{lang}/')

left = [l for l in t.split('\n') if re.search(r'Flex|SmartSDR|macOS|Linux|AppImage', l)]
if left:
    print('da controllare:', *left, sep='\n  ')
open(out, 'w', encoding='utf-8').write(t)
print('ok', out)
