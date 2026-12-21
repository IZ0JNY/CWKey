# Testi del manuale di CWK for IC-705 (make_ic705.py). {c:chiave} = numero del capitolo.
IMG = 'manual/ic705/{l}/'

def _img(l, name, alt):
    return f'![{alt}](manual/ic705/{l}/{name}.png)'

TXT = {}

# ------------------------------------------------------------------------------------------------ italiano
L = 'it'
TXT['it'] = dict(
    head=f"""# CWK for IC-705 / IC-905 / IC-9700 1.9 — Manuale d'uso

**Decodificatore, skimmer e keyer CW per Icom IC-705, IC-905 e IC-9700, con un solo cavo USB.**

Versione 1.9 · Sviluppato da Ivan IZ0JNY, Yasu JI0VIF e Daniel DA6NEL, con IC8TEM · Decodifica DeepCW di e04 · <https://github.com/IZ0JNY/CWKey>

{_img(L, 'ic705-skimmer', "CWK for IC-705 / IC-905 / IC-9700 nella modalità Skimmer")}""",
    index='Indice',
    part1='Parte 1 — Per cominciare',
    part2='Parte 2 — Usare CWK',
    part3='Parte 3 — Impostazioni e aiuto',
    titles={11: 'Decodifica: ascoltare e decodificare una stazione', 13: 'Pile Up: lavorare un DX in split',
            14: 'Contest: Invio, macro del contest e numeri progressivi', 26: 'Segnalare un problema e mandare il registro'},
    what=("CWK for IC-705 / IC-905 / IC-9700: cosa fa", f"""
**CWK for IC-705 / IC-905 / IC-9700** è la versione di CWK fatta **solo per le Icom IC-705, IC-905 e IC-9700**. Alla prima apertura scegli quale delle tre hai. Si collega alla radio con **un solo cavo USB** e fa tre cose:

- **decodifica** il CW della stazione che stai ascoltando, lettera per lettera, con la rete neurale **DeepCW** e il **motore potenziato** che legge i nominativi interi anche quando sono deboli;
- con lo **skimmer** mette in una lista tutte le stazioni che sente, con nominativo, paese, velocità e testo;
- **trasmette** in CW con le macro F1–F8 e la riga di testo, usando il keyer della radio.

### Una cosa da sapere: IC-705, IC-905 e IC-9700 mandano al PC solo l'audio

IC-705, IC-905 e IC-9700 non hanno l'uscita **IQ** (quella che hanno per esempio IC-7610 o i SunSDR). Sul cavo USB mandano solo l'**audio** di ricezione. Per questo:

- la decodifica e lo skimmer vedono **solo le stazioni dentro il filtro della radio**, circa **3 kHz** attorno alla frequenza;
- il **panorama** in alto nello skimmer mostra **solo questa fascia** (circa 3,5 kHz): quello che vedi è quello che CWK decodifica. Per le altre stazioni giri la manopola o cambi frequenza.

Sei un **microondista**? Questa è anche la versione **per microondisti**: con il tasto **XVTR** e gli offset dei transverter CWK lavora fino a 241 GHz e mostra la frequenza vera (capitolo {{c:xvtr}}).

Per allargare il più possibile la zona decodificata, nella radio usa il filtro CW più largo (FIL1).

### Cosa serve

- Un PC con **Windows 10 o 11 a 64 bit**.
- L'**IC-705** con un **cavo USB dati** (micro USB dalla parte della radio), l'**IC-905** con un cavo **USB-C** dati sul controller, oppure l'**IC-9700** con un cavo USB A-B (quello delle stampanti). Alcuni cavi caricano soltanto: con quelli il PC non vede la radio.
- Il **USB Driver** di Icom per la tua radio (capitoli {{c:radio}}, {{c:radio905}} e {{c:radio9700}}).
"""),
    install=("Installazione", f"""
### Con l'installer (consigliato)

1. Scarica **CWK-IC705-905-9700-Setup.exe**.
2. Fai doppio clic sul file. Se Windows mostra «Windows ha protetto il PC», premi **Ulteriori informazioni › Esegui comunque**.
3. Scegli la lingua dell'installazione e accetta la licenza.
4. Se vuoi, spunta **Icona sul desktop**. Premi **Installa**.
5. Alla fine lascia spuntato **Avvia CWK for IC-705 / IC-905 / IC-9700** e premi **Fine**.

L'installer mette il programma **sempre nella stessa cartella**, **C:\\Program Files\\CWK IC705-905-9700**, e crea l'icona **CWK for IC-705 - IC-905 - IC-9700** nel menu Start. Per aggiornare basta installare la versione nuova sopra la vecchia: **impostazioni, macro e log restano**. Se il programma è aperto, l'installer lo chiude da solo.

Visto che la cartella non cambia mai, puoi far partire CWK da solo all'avvio di Windows: copia l'icona del menu Start nella cartella **Esecuzione automatica** (tasti **Windows + R**, scrivi `shell:startup`, Invio).

### Senza installare (zip)

1. Scarica **CWK-IC705-905-9700.zip**.
2. Apri lo zip ed estrai **CWK-IC705-905-9700.exe** in una cartella a tua scelta.
3. Fai doppio clic su **CWK-IC705-905-9700.exe**.

### Disinstallare

**Impostazioni di Windows › App › CWK for IC-705 / IC-905 / IC-9700 › Disinstalla**. Impostazioni e log restano sul PC: se reinstalli li ritrovi.
"""),
    radio=("Collegare l'IC-705", f"""
### 1. Il driver Icom

1. Sul sito Icom cerca **IC-705 › Supporto › Download** e scarica il **USB Driver** (lo stesso che serve per WSJT-X o per gli aggiornamenti).
2. Installalo **prima** di collegare il cavo.
3. Collega il cavo USB alla presa **[micro USB]** dell'IC-705 e accendi la radio.

Windows vede due porte COM, **IC-705 Serial Port A (CI-V)** e **IC-705 Serial Port B**, e una scheda audio **USB Audio CODEC**. CWK usa la porta **A** e la scheda audio: le trova da solo.

### 2. Nella radio

Con le impostazioni di fabbrica dell'IC-705 c'è **una sola cosa da controllare**:

| Dove | Voce | Valore |
|---|---|---|
| MENU › SET › Connectors › USB AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **A4h** (di fabbrica) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (di fabbrica) |
| Tasto **BK-IN** della radio | break-in | **SEMI** o **FULL**. Se è spento, CWK accende da solo il SEMI prima di trasmettere |

Se hai cambiato l'indirizzo CI-V non serve rimetterlo: CWK trova la radio anche con un altro indirizzo. All'IC-705, a differenza dell'IC-7300, **non serve** «CI-V USB Port» né «CI-V USB Baud Rate»: la porta USB è sempre veloce.

### 3. In CWK

1. Apri CWK. Alla prima apertura scrivi il nominativo e come radio scegli **Icom IC-705** (capitolo {{c:first}}).
2. CWK cerca la radio da solo: in alto a sinistra il **LED «Collegato»** diventa verde e sotto compare **IC-705**. Accanto c'è la frequenza in grande.
3. Al collegamento CWK mette la radio in **CW** e legge velocità del keyer e pitch.

{_img(L, 'ic705-decodifica', "CWK collegato all'IC-705")}

### I tasti delle bande dell'IC-705

Sotto la frequenza, la riga **RX BAND** cambia banda con un clic: **160m, 80m, 40m, 30m, 20m, 17m, 15m, 12m, 10m, 6m, 2m** e **70cm**. Ogni tasto **torna all'ultima frequenza che hai usato su quella banda**; la prima volta va all'inizio esatto della banda (1810, 3500, 7000, 10100, 14000, 18068, 21000, 24890, 28000, 50000, 144000, 432000 kHz). Il tasto della banda in cui sei è illuminato.

{_img(L, 'ic705-banda-70cm', "I tasti delle bande con l'IC-705, sui 70 cm")}

Se il pallino resta grigio, passa sopra con il mouse: compare cosa controllare passo per passo (vedi anche il capitolo {{c:problems}}).

### Usare l'IC-705 anche con un altro programma

Una porta COM la può tenere aperta **un programma alla volta**. Se usi anche un logger o WSJT-X sulla stessa porta, chiudilo prima di aprire CWK (oppure collega il logger a CWK con l'UDP, capitolo {{c:18}}).
"""),
    radio905=("Collegare l'IC-905", f"""
L'IC-905 lavora **solo da 144 MHz in su**: 2 m, 70 cm, 23 cm, 13 cm, 6 cm e, con l'opzione CX-10G, 3 cm (10 GHz). Niente HF. Il cavo va sul **controller** RC-905, non sull'unità RF.

### 1. Il driver Icom

1. Sul sito Icom cerca **IC-905 › Supporto › Download** e scarica il **USB Driver**.
2. Installalo **prima** di collegare il cavo.
3. Collega un cavo **USB-C dati** alla presa **[USB]** (Type-C) del controller e accendi la radio.

Windows vede due porte COM, **IC-905 Serial Port A (CI-V)** e **IC-905 Serial Port B**, e una scheda audio **USB Audio CODEC**. CWK usa la porta **A** e la scheda audio: le trova da solo.

### 2. Nella radio

| Dove | Voce | Valore |
|---|---|---|
| MENU › SET › Connectors › USB/AV-OUT AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **ACh** (di fabbrica) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (di fabbrica) |
| Tasto **BK-IN** della radio | break-in | **SEMI** o **FULL**. Se è spento, CWK accende da solo il SEMI prima di trasmettere |

### 3. In CWK

1. Apri CWK. Alla prima apertura scrivi il nominativo e come radio scegli **Icom IC-905** (capitolo {{c:first}}). Se avevi scelto il 705: **⚙ › Connessione › Tipo di radio › Icom IC-905** e **Salva**.
2. In alto a sinistra il **LED «Collegato»** diventa verde e sotto compare **IC-905**.
3. CWK mette la radio in **CW** e legge velocità del keyer e pitch.

### I tasti delle bande dell'IC-905

Con l'IC-905 la riga **RX BAND** mostra solo le sue bande: **2m**, **70cm**, **23cm**, **13cm**, **6cm** e **3cm**. Ogni tasto torna all'ultima frequenza usata su quella banda; la prima volta va all'inizio esatto (144.000, 432.000, 1296.000, 2320.000, 5760.000, 10368.000). Il tasto **3cm** funziona solo se nella radio c'è l'unità dei 10 GHz (CX-10G).

{_img(L, 'ic905-banda-3cm', "I tasti delle bande con l'IC-905, sui 10 GHz")}

Sui 10 GHz la radio usa per la frequenza un numero più lungo (6 byte invece di 5): CWK lo sa e lo gestisce da solo.
"""),
    radio9700=("Collegare l'IC-9700", f"""
L'IC-9700 lavora su **2 m, 70 cm e 23 cm**. Il cavo USB va nella presa **[USB]** sul retro della radio (cavo A-B, quello delle stampanti).

### 1. Il driver Icom

1. Sul sito Icom cerca **IC-9700 › Supporto › Download** e scarica il **USB Driver**.
2. Installalo **prima** di collegare il cavo.
3. Collega il cavo USB alla presa **[USB]** sul retro e accendi la radio.

Windows vede due porte COM, **IC-9700 Serial Port A (CI-V)** e **IC-9700 Serial Port B**, e una scheda audio **USB Audio CODEC**. CWK usa la porta **A** e la scheda audio: le trova da solo.

### 2. Nella radio

| Dove | Voce | Valore |
|---|---|---|
| MENU › SET › Connectors › USB AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **A2h** (di fabbrica) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (di fabbrica) |
| Tasto **BK-IN** della radio | break-in | **SEMI** o **FULL**. Se è spento, CWK accende da solo il SEMI prima di trasmettere |

CWK segue la banda **Main** (quella selezionata). La velocità della porta USB la trova da solo.

### 3. In CWK

1. Alla prima apertura scrivi il nominativo e come radio scegli **Icom IC-9700** (capitolo {{c:first}}). Se avevi un'altra radio: **⚙ › Connessione › Tipo di radio › Icom IC-9700** e **Salva**.
2. In alto a sinistra il **LED «Collegato»** diventa verde e sotto compare **IC-9700**.
3. CWK mette la radio in **CW** e legge velocità del keyer e pitch.

### I tasti delle bande dell'IC-9700

Con l'IC-9700 la riga **RX BAND** mostra **2m**, **70cm** e **23cm** (la prima volta 144.000, 432.000, 1296.000, poi l'ultima frequenza usata). Accanto c'è il tasto **XVTR** per i transverter (capitolo {{c:xvtr}}).

{_img(L, 'ic9700-banda-23cm', "I tasti delle bande con l'IC-9700, sui 23 cm")}
"""),
    rete=("Senza cavo: Wi-Fi e rete (LAN)", f"""
CWK può collegarsi alla radio **anche senza cavo USB**, attraverso la rete di casa: l'**IC-705** con il suo **Wi-Fi**, l'**IC-905** e l'**IC-9700** con la presa **LAN**. Passano in rete sia i comandi (CI-V: frequenza, bande, trasmissione CW) sia l'audio di ricezione che CWK decodifica. Il PC e la radio devono essere nella **stessa rete**.

### Nella radio

1. **IC-705**: MENU › SET › **WLAN Set**: collega la radio alla tua rete Wi-Fi, poi **Remote Settings**. **IC-905 / IC-9700**: MENU › SET › **Network** (cavo LAN collegato).
2. **Network Control** = **ON**. Vale dopo aver **spento e riacceso** la radio.
3. **Network User1 ID** e **Network User1 Password**: scegli un utente e una password. Sono quelli che scriverai in CWK.
4. Leggi l'**indirizzo IP** della radio (nel menu della rete, Connection Status), per esempio 192.168.1.50.

### In CWK

In **⚙ › Connessione**, alla voce **Collegamento**, scegli **Rete (Wi-Fi / LAN)** e scrivi l'indirizzo IP, l'utente e la password della radio. Premi **Salva**: CWK si collega e in alto compare «collegato in rete».

{_img(L, 'ic705-rete-impostazioni', "Collegamento in rete: indirizzo IP, utente e password della radio")}

Se l'utente o la password sono sbagliati, CWK lo scrive in alto e nel registro. Se la radio è già usata da un altro programma in rete (per esempio RS-BA1 o wfview), chiudilo prima.

Il collegamento in rete segue il protocollo Icom aperto e documentato da **wfview** (Elliott Liggett W6EL e Phil Taylor M0VSE, licenza GPL-3.0, <https://gitlab.com/eliggett/wfview>). Grazie!
"""),
    xvtr=("CWK per microondisti: i transverter", f"""
Questa è anche la versione di CWK **per microondisti**, con gli **offset dei transverter**. Se usi la radio come **frequenza intermedia (IF)** di un transverter, CWK mostra la **frequenza vera**. Per esempio, con il transverter dei 10 GHz e la radio su 144,000 MHz, CWK mostra **10368,000 MHz**.

Chi non usa transverter lascia il tasto **XVTR** spento e non deve fare niente: CWK lavora come con qualunque IC-705, IC-905 o IC-9700.

### Come si accende

1. Porta la radio sull'IF del transverter: **2 m (144)** o **70 cm (432)**.
2. Premi il tasto **XVTR** nella riga **RX BAND**. Diventa **arancione** e accanto compaiono i tasti delle bande dei tuoi transverter, cioè quelle spuntate in **⚙ › Connessione** (di serie solo **10G**; possibili 1,2G 2,4G 5,7G 10G 24G 47G 76G 122G 134G 241G).
3. Clicca la banda del transverter che usi, per esempio **10G**. Anche lei diventa **arancione** e CWK porta la radio sull'IF: la prima volta all'inizio esatto della banda (con 10G e offset 10224 la radio va su 144,000 e CWK mostra 10368,000), poi all'ultima frequenza che hai usato su quel transverter. Se sui 2 m hai più transverter (per esempio 10, 24 e 47 GHz), passi dall'uno all'altro con un clic.
4. Da quel momento la frequenza è quella vera **ovunque in CWK**: in alto, nello skimmer, negli spot, nel log e nel cluster. Sulla radio continui a vedere la frequenza di IF (per esempio 144,000).
5. Quando clicchi una stazione, uno spot o la frequenza, CWK **toglie da solo l'offset** e manda alla radio la frequenza di IF. Tu vedi e clicchi sempre la frequenza vera.
6. Per spegnere premi di nuovo **XVTR**. Anche un tasto banda della radio (2m, 70cm…) spegne il transverter.

{_img(L, 'ic705-xvtr-10ghz', "XVTR acceso sui 10 GHz: radio su 144,000, CWK mostra 10368,000")}

### Il transverter si accende solo sulla sua IF

Gli offset valgono **solo con IF 2 m (144 MHz) o 70 cm (432 MHz)**. Il transverter si accende solo se la radio è sulla sua IF. Se la radio è su un'altra banda, il transverter **resta spento**: il tasto della banda diventa **rosso**, passandoci sopra col mouse leggi per esempio «spento: porta la radio sui 2m», e la frequenza mostrata resta quella della radio. Quando porti la radio sull'IF, il transverter si accende da solo.

{_img(L, 'ic9700-xvtr-if-sbagliata', "XVTR con IF 144 e radio sui 23 cm: resta spento")}

### Gli offset: ognuno mette il suo

In **⚙ › Connessione** c'è **una riga per banda** (1,2 / 2,4 / 5,7 / 10 / 24 / 47 / 76 / 122 / 134 / 241 GHz). Per ognuna c'è una **spunta**: spunta le bande dei transverter che usi, e solo quelle compaiono accanto al tasto XVTR. Poi scrivi l'**offset** del tuo transverter in MHz, cioè il suo oscillatore locale (frequenza vera = frequenza della radio + offset), e scegli l'**IF**, **2m** o **70cm**: è solo la banda della radio, la frequenza esatta dell'IF la dà l'offset (per esempio IF 435 MHz per i 10 GHz: offset 9933). L'offset è libero, anche con i decimali: per esempio **10224**, **10223** o **10223,995**. Premi **Salva**.

Se la tua radio dice già la frequenza finale del transverter (per esempio l'IC-9700 con il firmware **SQ6EMM**, che mostra 10368 MHz), **lascia spento il tasto XVTR**: CWK legge la frequenza per intero, e con XVTR acceso l'offset si sommerebbe due volte.

All'inizio ogni riga è già compilata con l'offset più comune. Se cambi l'IF e l'offset era quello suggerito, CWK mette da solo il suggerito per la nuova IF.

| Banda | Offset con IF 144 MHz | Offset con IF 432 MHz |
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

{_img(L, 'ic9700-xvtr-impostazioni', "Gli offset dei transverter, una riga per banda, in ⚙ › Connessione")}

Con l'IC-905, che arriva da solo fino ai 10 GHz, il transverter serve di solito per **24, 47 e 76 GHz**.
"""),
    first=("La prima apertura: nominativo, radio, lingua, contributo", f"""
{_img(L, 'ic705-prima-apertura', "Finestra di benvenuto")}

La prima volta che apri CWK compare la finestra di benvenuto. Chiede solo due cose:

1. **Il tuo nominativo**. Mentre lo scrivi, sotto compaiono il paese e le tue **zone CQ e ITU**, riconosciute dal prefisso.
2. **La tua radio**: scegli **Icom IC-705**, **Icom IC-905** oppure **Icom IC-9700**. Sotto leggi in breve come collegarla e il limite dell'audio (capitolo {{c:what}}).
3. Premi **Comincia**.

Se cambi radio più avanti (per esempio passi dal 705 al 9700), scegli l'altra in **⚙ › Connessione › Tipo di radio** e premi **Salva**: CWK si ricollega e mostra i tasti delle bande della nuova radio.

{_img(L, 'ic705-elenco-radio', "La scelta della radio")}

In fondo alla finestra trovi i nomi dei **sostenitori** che aiutano CWK. Tutto si può cambiare dopo con il tasto **⚙**. Per rivedere questa finestra: **⚙ › Log e aggiornamenti › Configurazione iniziale…**

### La lingua

CWK parla **italiano, inglese, spagnolo, francese, russo e tedesco**. In **⚙ › Stazione › Lingua** scegli **Automatica** (la lingua dell'installer, o quella di Windows) oppure una lingua fissa. La nuova lingua vale **dal prossimo avvio**.

### La finestra del contributo

Dopo un po' che lo usi compare una volta la finestra del **contributo volontario**: se ti piace puoi mandare un piccolo contributo con il pulsante **Contributo con PayPal (a piacere)**, oppure chiuderla. Con **Non mostrare più** non torna. Non blocca niente: il programma funziona tutto in ogni caso (capitolo {{c:27}}).
"""),
    window=("La finestra di CWK in un colpo d'occhio", f"""
{_img(L, 'ic705-decodifica', "La finestra di CWK for IC-705 / IC-905 / IC-9700")}

**In alto, da sinistra:**

| Pulsante o zona | A cosa serve |
|---|---|
| **Scollega / Collega** | Chiude o riapre il collegamento con la radio senza chiudere CWK. Sotto, il **LED «Collegato»** e il modello (**IC-705**, **IC-905** o **IC-9700**). |
| **Pallino e frequenza** | Verde = collegato e in CW, arancione = la radio non è in CW, grigio = radio non trovata (passa sopra con il mouse per l'aiuto). **RX 14025.00 / CW** è la frequenza di ricezione. Con lo split compare sotto, in rosso, la riga **TX** con la frequenza di trasmissione. |
| **XIT** con freccette | Piccolo split di trasmissione per i pileup (capitolo {{c:11}}). |
| **SPLIT** | Split acceso o spento (capitolo {{c:13}}). |
| **WPM, rapporto, S/N** | Velocità della stazione ricevuta, rapporto linea/punto e segnale/rumore. |
| **Decodifica / Skimmer / Macro** | Le tre schede del programma. |
| **◐ 📌 © ⚙** | ◐ trasparenza dello sfondo; 📌 sempre in primo piano; © crediti; ⚙ impostazioni. |
| **RX BAND** | Un clic porta la radio su quella banda. IC-705: 160m … 6m, 2m, 70cm. IC-905: 2m, 70cm, 23cm, 13cm, 6cm, 3cm. IC-9700: 2m, 70cm, 23cm. |
| **XVTR** | Accende o spegne il transverter. Acceso, accanto compaiono i tasti delle bande spuntate (1,2G … 241G): quello in uso è arancione e la frequenza mostrata è quella vera; rosso se la radio non è sull'IF (capitolo {{c:xvtr}}). |

**Al centro** c'è la **cascata** con le lettere sotto i segni (scheda Decodifica) oppure il **panorama** e la lista delle stazioni (scheda Skimmer). Sotto la cascata: **DX Alert**, **Pile Up**, **Contest**, **599**, il cursore **☀**, **Cluster**, **AFC**, **● Rec** e **✕ Pulisci**.

Il cursore **☀** è la **luminosità**: a sinistra più scuro, a destra più acceso. C'è anche nella riga **SKIMMER** e vale per la cascata e per il panorama: muovi l'uno e si muove anche l'altro. Sulla cascata, **Maiusc + rotella** fa lo stesso, **Ctrl + rotella** cambia l'intensità e la **rotella** la velocità.

**In basso**: i tasti delle macro **F1 … F8**, la **riga di testo** da trasmettere (Invio), la casella **Nominativo**, la tua velocità **WPM**, **Log QSO** e **Stop** (Esc).
"""),
    skimmer=("Skimmer: tutte le stazioni dentro il filtro", f"""
Lo skimmer decodifica **tutti** i segnali CW che arrivano con l'audio della radio e li mette in una lista, mentre tu continui a lavorare. Con IC-705, IC-905 e IC-9700 vede le stazioni **dentro il filtro** (circa 3 kHz), e il **panorama** sopra la lista mostra proprio quella fascia: ogni picco è una stazione della lista.

{_img(L, 'ic705-skimmer', "Lo skimmer")}

### Passo passo

1. Premi la scheda **Skimmer**. Lo skimmer si accende da solo e dopo qualche secondo compaiono le righe.
2. Sul panorama, sotto ogni picco, una tacca verde segna la stazione; la riga sopra ricorda quante stazioni ci sono e che la decodifica è nel filtro (~3 kHz).
3. **Clic sul panorama** su un segnale: la radio va lì. **Clic destro**: trasmetti lì in split. Per vedere altre stazioni gira la manopola della radio.
4. Se vuoi meno righe, accendi **CQ only** (solo chi chiama CQ o TEST) e/o **New only** (solo stazioni nuove per te).
5. **Doppio clic su una riga**: la radio va su quella stazione e CWK passa alla Decodifica, con in cima il testo che lo skimmer aveva già letto.
6. Lo skimmer continua a lavorare dietro anche quando torni in Decodifica. Per fermarlo premi **ON** (diventa **OFF**).

### Le colonne della lista

| Colonna | Cosa mostra |
|---|---|
| **Frequenza** | La frequenza di ogni stazione. |
| **Nominativo** | Il nominativo riconosciuto, colorato secondo il tuo log (verde nuovo, giallo altra banda, grigio doppio). |
| **Paese** | Il prefisso del paese; passa il mouse per il nome. |
| **CQ** | Etichetta azzurra se la stazione chiama CQ o TEST. |
| **WPM** | La velocità di quella stazione. |
| **Testo** | Quello che la stazione trasmette, aggiornato in continuo. |

### Trust: solo le righe decodificate bene

Il tasto **Trust**, a destra sopra la lista, è **acceso di serie**: lo skimmer mostra solo le righe con un nominativo affidabile o con un testo leggibile. Spegnilo quando vuoi vedere tutto quello che lo skimmer sente, anche le stazioni più deboli e incerte.

Lo skimmer **nasconde da solo** le righe che sono quasi certamente rumore: lettere sparse, solo segni brevissimi, una portante («ESIESIESI») o un beacon che ripete sempre lo stesso blocco senza nominativo.
"""),
    settings=("Le impostazioni (⚙)", f"""
Il tasto **⚙** apre le impostazioni, divise in schede. **Salva** tiene le modifiche, **Annulla** le scarta.

### Connessione

{_img(L, 'ic705-impostazioni', "⚙ › Connessione con l'IC-705")}

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Tipo di radio** | **Icom IC-705**, **Icom IC-905** oppure **Icom IC-9700**. | Icom IC-705 |
| **Porta USB** | **Automatica (la trovo io)**: CWK prova le porte COM e usa quella dove risponde la radio. Scegli la COM a mano solo se l'automatica non la trova (in Gestione dispositivi è la «IC-705 Serial Port A (CI-V)» o la «IC-905 / IC-9700 Serial Port A (CI-V)»). | Automatica |
| **Offset XVTR 1,2 … 241 GHz** | Una riga per banda: la spunta (la banda compare accanto a XVTR), l'offset del tuo transverter in MHz (libero, anche coi decimali) e l'IF, 2m o 70cm (capitolo {{c:xvtr}}). | Offset comuni con IF 144 |
| **Scheda audio** | **Automatica**: la «USB Audio CODEC» della radio. Scegline un'altra solo se l'automatica sbaglia (per esempio con due radio Icom collegate). | Automatica |
| **Ritardo PTT → CW (ms)** | Con IC-705, IC-905 e IC-9700 il ritardo si regola nella radio (BK-IN Delay). | 30 |

### Stazione

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Lingua** | Automatica, Italiano, English, Español, Français, Русский o Deutsch. Vale dal prossimo avvio. | Automatica |
| **Il mio nominativo** | Va nelle macro al posto di `{{MYCALL}}`, nel log e nel login del cluster. | — |
| **Le mie zone (CQ, ITU)** | Si riconoscono da sole dal nominativo. | dal nominativo |
| **Il mio nome** | Va nelle macro al posto di `{{NAME}}`. | — |
| **Rapporto** | Va nelle macro al posto di `{{RST}}`. | 599 |

### Visualizzazione

Intensità della cascata, **luminosità** (☀), **zoom** di tutta la finestra (anche Ctrl + «+» / «−» / 0), carattere e grandezza del testo decodificato, dello skimmer e dei tasti macro, **colore del testo**, **colore dello sfondo**, **Testo grande** (una spunta sola per chi vede poco) e i **colori dal tuo log** (nuovo verde, altra banda giallo, doppio grigio). I colori si vedono subito nella finestra principale.

### Decodifica

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Motore** | Spunta = **DeepCW** (rete neurale, circa 2 s di ritardo, sbaglia molto meno). Senza spunta = classico (risponde subito). | DeepCW |
| **Pitch dalla radio** | Usa il pitch CW della radio. Lasciala accesa. | accesa |
| **Aggancio automatico** | Il decodificatore insegue la stazione anche se è qualche decina di Hz fuori. | accesa |
| **Autocentratura (AFC)** | Sposta il VFO per tenere il segnale sul pitch (anche con il tasto AFC). | spenta |
| **Cambio di frequenza** | Pulisce lo schermo quando cambi frequenza o banda. | accesa |
| **Database nominativi** | MASTER.SCP o simile; vuoto = quello dentro CWK. I nominativi noti diventano arancioni. | vuoto |

### Skimmer e spot

Con IC-705, IC-905 e IC-9700 lo skimmer usa l'audio del filtro: **Larghezza di banda**, **Spettro rovesciato** e i colori degli spot sul panorama della radio **non hanno effetto** (la radio non mostra spot). Valgono invece:

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Soglia di rilevamento (dB)** | Quanto deve sporgere un segnale dal rumore per essere decodificato. | 5 |
| **Segnali con DeepCW** | Quanti segnali decodificare con la rete neurale. | 48 |
| **Spot ai programmi di log** | Il piccolo DX cluster di CWK, server Telnet su localhost (porta **7300**). | acceso |
| **Cluster** / **Indirizzo** / **Porta** | Spot del DX cluster sulla cascata (Log4OM su `127.0.0.1:7373` o un nodo in rete). | spento |

### Contest

Numero progressivo (`{{NR}}`), **Riporta a 001**, numeri tagliati (0 → T, 9 → N) e le **macro del contest** F1–F8 e Maiusc + F1–F8 (capitolo {{c:14}}).

### Log e aggiornamenti

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Invio UDP** / **Formato** / **Indirizzo** / **Porta** | Manda il QSO al programma di log (Log4OM, come WSJT-X/JTDX) su `127.0.0.1:2237`. | acceso |
| **File ADIF** | Dove si aggiunge ogni QSO. Vuoto = Documenti › CWKey › cwkey.adi. | vuoto |
| **Registro per lo sviluppatore** | **Apri la cartella del registro** e **Copia rapporto** (capitolo {{c:26}}). | — |
| **Rivedi le finestre** | **Configurazione iniziale…** e **Finestra contributo…** | — |
"""),
    problems=("Problemi comuni", f"""
- **Pallino grigio, «IC-705 non trovato»**: il **USB Driver** di Icom è installato? Il cavo è un cavo **dati** (non solo di ricarica) ed è nella presa **[micro USB]**? La radio è accesa? Nessun altro programma (logger, WSJT-X, RS-BA1…) deve tenere aperta la porta COM. Prova a scegliere a mano la COM della «IC-705 Serial Port A (CI-V)» in **⚙ › Connessione**.
- **IC-905 non trovato**: il cavo **USB-C** va nel **controller** (RC-905), con il **USB Driver** dell'IC-905 installato; in **⚙ › Connessione** deve essere scelto **Icom IC-905**.
- **IC-9700 non trovato**: cavo nella presa **[USB]** sul retro, **USB Driver** dell'IC-9700 installato, e in **⚙ › Connessione** scelto **Icom IC-9700**.
- **Col transverter la frequenza è sbagliata di poco**: correggi l'offset della banda in **⚙ › Connessione** (Offset XVTR) (capitolo {{c:xvtr}}).
- **La radio non si trova dopo aver cambiato l'indirizzo CI-V**: CWK la cerca anche con altri indirizzi; se non basta rimetti nella radio **CI-V Address = A4h** (IC-705), **ACh** (IC-905) o **A2h** (IC-9700).
- **Frequenza giusta ma niente decodifica**: nella radio **MENU › SET › Connectors › USB AF/IF Output** (IC-905: **USB/AV-OUT AF/IF Output**) **› Output Select = AF**. In Windows controlla **Impostazioni › Privacy › Microfono › Consenti alle app desktop di accedere al microfono = Attivato**. In **⚙ › Connessione › Scheda audio** prova a scegliere a mano la «USB Audio CODEC».
- **Il pallino è arancione**: la radio non è in CW. CWK la mette in CW al collegamento; se la cambi a mano, rimettila in CW.
- **Il panorama dello skimmer è vuoto**: aspetta qualche secondo dopo il collegamento; se resta vuoto, scollega e ricollega con **Scollega / Collega**.
- **Lo skimmer non trova le stazioni che sento più in là**: è normale con IC-705, IC-905 e IC-9700, decodifica solo dentro il filtro (capitolo {{c:what}}). Gira la manopola per portarle nel filtro.
- **Le macro non trasmettono**: controlla che la radio sia in CW. Se il break-in è spento CWK accende da solo il SEMI (lo scrive in alto); se non trasmette ancora, metti **BK-IN** su SEMI o FULL a mano.
- **La trasmissione taglia il primo punto**: aumenta il **BK-IN Delay** nella radio.
- **Il testo decodificato è pieno di lettere a caso**: la stazione è troppo debole o c'è QRM; stringi il filtro della radio, oppure lascia acceso **Trust** nello skimmer.
"""),
    fix={
        11: [(r"Con un SunSDR o una MB1 l'XIT è uno \*\*split vero\*\*:.*?\*\*XIT della slice\*\*\.",
              "Con IC-705, IC-905 e IC-9700 l'XIT è uno **split vero**: CWK mette il **VFO B** a pochi Hz dal VFO A e accende lo **SPLIT** della radio. Ascolti su A, la tua chiamata esce da B."),
             (r" Nella 0\.7 il fondo è più pulito e i segnali più netti; è solo grafica e non cambia la decodifica\.", "")],
        13: [(r" Scegli una larghezza che comprenda anche lo split \(48 kHz basta quasi sempre\)\.", ""),
             (r"\*\*Con un Flex\*\* il Pile Up acceso.*?come con la SunSDR\.",
              "**Con IC-705, IC-905 e IC-9700** lo skimmer decodifica solo dentro il filtro (circa 3 kHz): Pile Up trova i 599 dei chiamanti solo se sono nel filtro. Usa il filtro CW più largo e tieni il DX sul bordo basso del filtro, così entrano anche le chiamate qualche kHz più su. Lo split usa il VFO B e il tasto SPLIT della radio."),
             (r"\n!\[Tasto SPLIT acceso e riga TX\]\([^)]*\)\n", "\n"),
             (r"Dalla 0\.7 Pile Up si accende", "Pile Up si accende")],
        15: [(r", o nello skimmer accanto a 48/96/192 kHz\)", ", o nello skimmer)"), (r"\*\*ovunque nel panorama\*\* dello skimmer", "**ovunque nello skimmer**"),
             (r"Assicurati che lo skimmer sia acceso \(\*\*Skimmer ON\*\*\): è lui che cerca il DX in tutta la banda\.",
              "Assicurati che lo skimmer sia acceso (**ON**): è lui che cerca il DX. Con IC-705, IC-905 e IC-9700 il DX deve passare **dentro il filtro** della radio."),
             (r"in qualunque punto del panorama", "nello skimmer")],
        17: [(r" \(con un Flex solo AR e BT\)", "")],
        26: [(r"\(SunSDR2 DX, MB1, FLEX-8600, IC-7610, IC-7760…\)", "(IC-705, IC-905 o IC-9700, con la versione del firmware)"),
             (r" Ogni copia di CWK \(capitolo \d+\) scrive il suo file, con il nome della sessione nel nome del file\.", ""),
             (r"`cwkey-log_IZ0JNY_Icom_", "`cwkey-log_IZ0JNY_IC-705_"),
             (r", i cambi di stato della radio e l'IQ ricevuto ogni minuto", " e i cambi di stato della radio")],
    },
    foot="CWK è fornito senza garanzie. Sviluppato da Ivan IZ0JNY, Yasu JI0VIF e Daniel DA6NEL, con IC8TEM (parti da IP-TRX-CTRL). DeepCW è di e04 (licenza MIT, <https://github.com/e04/web-deep-cw-decoder>). Il collegamento in rete segue il protocollo Icom documentato da wfview (W6EL e M0VSE, GPL-3.0, <https://gitlab.com/eliggett/wfview>). cty.dat è di AD1C (<https://www.country-files.com>). Le schermate di CWK for IC-705 / IC-905 / IC-9700 sono fatte con una radio simulata; alcuni ritagli vengono dalle altre versioni di CWK e possono avere piccole differenze. Per domande e problemi contattaci: <https://github.com/IZ0JNY/CWKey/issues> · ivan@iz0jny.it · gruppo Telegram <https://t.me/CWKeySupport>",
)

# ------------------------------------------------------------------------------------------------ English
L = 'en'
TXT['en'] = dict(
    head=f"""# CWK for IC-705 / IC-905 / IC-9700 1.9 — User manual

**CW decoder, skimmer and keyer for the Icom IC-705, IC-905 and IC-9700, with a single USB cable.**

Version 1.9 · Developed by Ivan IZ0JNY, Yasu JI0VIF and Daniel DA6NEL, with IC8TEM · DeepCW decoding by e04 · <https://github.com/IZ0JNY/CWKey>

{_img(L, 'ic705-skimmer', "CWK for IC-705 / IC-905 / IC-9700 in Skimmer mode")}""",
    index='Contents',
    part1='Part 1 — Getting started',
    part2='Part 2 — Using CWK',
    part3='Part 3 — Settings and help',
    titles={11: 'Decode: listen to and decode one station', 13: 'Pile Up: working a DX in split',
            14: 'Contest: Enter, contest macros and serial numbers', 26: 'Reporting a problem and sending the log'},
    what=("CWK for IC-705 / IC-905 / IC-9700: what it does", f"""
**CWK for IC-705 / IC-905 / IC-9700** is the CWK version made **only for the Icom IC-705, IC-905 and IC-9700**. The first time you open it you choose which of the three you have. It connects to the radio with **a single USB cable** and does three things:

- it **decodes** the CW of the station you are listening to, letter by letter, with the **DeepCW** neural network and the **enhanced engine** that reads whole callsigns even when they are weak;
- with the **skimmer** it lists all the stations it hears, with callsign, country, speed and text;
- it **transmits** CW with the F1–F8 macros and the text line, using the radio's keyer.

### One thing to know: the IC-705, IC-905 and IC-9700 send only audio to the PC

The IC-705, IC-905 and IC-9700 have no **IQ** output (the one radios like the IC-7610 or the SunSDRs have). On the USB cable they send only the receive **audio**. So:

- decoding and the skimmer see **only the stations inside the radio filter**, about **3 kHz** around the frequency;
- the **panorama** at the top of the skimmer shows **only this range** (about 3.5 kHz): what you see is what CWK decodes. For other stations turn the knob or change frequency.

Are you a **microwave operator**? This is also the version **for microwave operators**: with the **XVTR** button and the transverter offsets CWK works up to 241 GHz and shows the real frequency (chapter {{c:xvtr}}).

To make the decoded range as wide as possible, use the widest CW filter in the radio (FIL1).

### What you need

- A PC with **Windows 10 or 11, 64-bit**.
- The **IC-705** with a **USB data cable** (micro USB on the radio side), the **IC-905** with a **USB-C** data cable on the controller, or the **IC-9700** with a USB A-B cable (the printer kind). Some cables only charge: with those the PC does not see the radio.
- Icom's **USB Driver** for your radio (chapters {{c:radio}}, {{c:radio905}} and {{c:radio9700}}).
"""),
    install=("Installation", f"""
### With the installer (recommended)

1. Download **CWK-IC705-905-9700-Setup.exe**.
2. Double-click the file. If Windows shows "Windows protected your PC", press **More info › Run anyway**.
3. Choose the setup language and accept the licence.
4. If you like, tick **Desktop icon**. Press **Install**.
5. At the end leave **Start CWK for IC-705 / IC-905 / IC-9700** ticked and press **Finish**.

The installer always puts the program **in the same folder**, **C:\\Program Files\\CWK IC705-905-9700**, and creates the **CWK for IC-705 - IC-905 - IC-9700** icon in the Start menu. To update, just install the new version over the old one: **settings, macros and log are kept**. If the program is open, the installer closes it by itself.

Since the folder never changes, you can make CWK start with Windows: copy the Start menu icon into the **Startup** folder (**Windows + R**, type `shell:startup`, Enter).

### Without installing (zip)

1. Download **CWK-IC705-905-9700.zip**.
2. Open the zip and extract **CWK-IC705-905-9700.exe** to a folder of your choice.
3. Double-click **CWK-IC705-905-9700.exe**.

### Uninstalling

**Windows Settings › Apps › CWK for IC-705 / IC-905 / IC-9700 › Uninstall**. Settings and log stay on the PC: if you reinstall you find them again.
"""),
    radio=("Connecting the IC-705", f"""
### 1. The Icom driver

1. On the Icom website look for **IC-705 › Support › Downloads** and download the **USB Driver** (the same one used for WSJT-X or firmware updates).
2. Install it **before** connecting the cable.
3. Connect the USB cable to the IC-705 **[micro USB]** socket and switch the radio on.

Windows sees two COM ports, **IC-705 Serial Port A (CI-V)** and **IC-705 Serial Port B**, and a **USB Audio CODEC** sound card. CWK uses port **A** and the sound card: it finds them by itself.

### 2. In the radio

With the IC-705 factory settings there is **only one thing to check**:

| Where | Item | Value |
|---|---|---|
| MENU › SET › Connectors › USB AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **A4h** (factory) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (factory) |
| Radio **BK-IN** key | break-in | **SEMI** or **FULL**. If it is off, CWK turns SEMI on by itself before transmitting |

If you changed the CI-V address you do not need to set it back: CWK finds the radio with another address too. Unlike the IC-7300, the IC-705 **does not need** "CI-V USB Port" or "CI-V USB Baud Rate": its USB port is always fast.

### 3. In CWK

1. Open CWK. The first time, type your callsign and choose **Icom IC-705** as the radio (chapter {{c:first}}).
2. CWK looks for the radio by itself: at the top left the **"Connected" LED** turns green and **IC-705** appears under it. Next to it is the frequency in large digits.
3. When it connects, CWK puts the radio in **CW** and reads keyer speed and pitch.

{_img(L, 'ic705-decodifica', "CWK connected to the IC-705")}

### The IC-705 band buttons

Under the frequency, the **RX BAND** row changes band with one click: **160m, 80m, 40m, 30m, 20m, 17m, 15m, 12m, 10m, 6m, 2m** and **70cm**. Each button **goes back to the last frequency you used on that band**; the first time it goes to the exact band start (1810, 3500, 7000, 10100, 14000, 18068, 21000, 24890, 28000, 50000, 144000, 432000 kHz). The button of the band you are on is lit.

{_img(L, 'ic705-banda-70cm', "The band buttons with the IC-705, on 70 cm")}

If the dot stays grey, hover over it with the mouse: it shows what to check step by step (see also chapter {{c:problems}}).

### Using the IC-705 with another program too

A COM port can be held open by **one program at a time**. If you also use a logger or WSJT-X on the same port, close it before opening CWK (or connect the logger to CWK via UDP, chapter {{c:18}}).
"""),
    radio905=("Connecting the IC-905", f"""
The IC-905 works **only from 144 MHz up**: 2 m, 70 cm, 23 cm, 13 cm, 6 cm and, with the CX-10G option, 3 cm (10 GHz). No HF. The cable goes on the **controller** RC-905, not on the RF unit.

### 1. Icom's driver

1. On the Icom website look for **IC-905 › Support › Downloads** and download the **USB Driver**.
2. Install it **before** connecting the cable.
3. Connect a **USB-C data** cable to the controller **[USB]** (Type-C) socket and switch the radio on.

Windows sees two COM ports, **IC-905 Serial Port A (CI-V)** and **IC-905 Serial Port B**, and a **USB Audio CODEC** sound card. CWK uses port **A** and the sound card: it finds them by itself.

### 2. In the radio

| Where | Item | Value |
|---|---|---|
| MENU › SET › Connectors › USB/AV-OUT AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **ACh** (factory) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (factory) |
| Radio **BK-IN** key | break-in | **SEMI** or **FULL**. If it is off, CWK turns SEMI on by itself before transmitting |

### 3. In CWK

1. Open CWK. The first time, type your callsign and choose **Icom IC-905** as the radio (chapter {{c:first}}). If you had chosen the 705: **⚙ › Connection › Radio type › Icom IC-905** and **Save**.
2. At the top left the **"Connected" LED** turns green and **IC-905** appears under it.
3. CWK puts the radio in **CW** and reads the keyer speed and pitch.

### The IC-905 band buttons

With the IC-905 the **RX BAND** row shows only its bands: **2m**, **70cm**, **23cm**, **13cm**, **6cm** and **3cm**. Each button goes back to the last frequency used on that band; the first time it goes to the exact start (144.000, 432.000, 1296.000, 2320.000, 5760.000, 10368.000). The **3cm** button works only if the radio has the 10 GHz unit (CX-10G).

{_img(L, 'ic905-banda-3cm', "The band buttons with the IC-905, on 10 GHz")}

On 10 GHz the radio uses a longer number for the frequency (6 bytes instead of 5): CWK knows it and handles it by itself.
"""),
    radio9700=("Connecting the IC-9700", f"""
The IC-9700 works on **2 m, 70 cm and 23 cm**. The USB cable goes into the **[USB]** socket on the back of the radio (A-B cable, the printer kind).

### 1. Icom's driver

1. On the Icom website look for **IC-9700 › Support › Downloads** and download the **USB Driver**.
2. Install it **before** connecting the cable.
3. Connect the USB cable to the **[USB]** socket on the back and switch the radio on.

Windows sees two COM ports, **IC-9700 Serial Port A (CI-V)** and **IC-9700 Serial Port B**, and a **USB Audio CODEC** sound card. CWK uses port **A** and the sound card: it finds them by itself.

### 2. In the radio

| Where | Item | Value |
|---|---|---|
| MENU › SET › Connectors › USB AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **A2h** (factory) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (factory) |
| Radio **BK-IN** key | break-in | **SEMI** or **FULL**. If it is off, CWK turns SEMI on by itself before transmitting |

CWK follows the **Main** band (the selected one). It finds the USB port speed by itself.

### 3. In CWK

1. The first time, type your callsign and choose **Icom IC-9700** as the radio (chapter {{c:first}}). If you had another radio: **⚙ › Connection › Radio type › Icom IC-9700** and **Save**.
2. At the top left the **"Connected" LED** turns green and **IC-9700** appears under it.
3. CWK puts the radio in **CW** and reads the keyer speed and pitch.

### The IC-9700 band buttons

With the IC-9700 the **RX BAND** row shows **2m**, **70cm** and **23cm** (the first time 144.000, 432.000, 1296.000, then the last frequency used). Next to them is the **XVTR** button for transverters (chapter {{c:xvtr}}).

{_img(L, 'ic9700-banda-23cm', "The band buttons with the IC-9700, on 23 cm")}
"""),
    rete=("No cable: Wi-Fi and network (LAN)", f"""
CWK can connect to the radio **without the USB cable too**, through your home network: the **IC-705** with its **Wi-Fi**, the **IC-905** and **IC-9700** with the **LAN** socket. Both the commands (CI-V: frequency, bands, CW transmission) and the receive audio that CWK decodes go over the network. PC and radio must be on the **same network**.

### In the radio

1. **IC-705**: MENU › SET › **WLAN Set**: connect the radio to your Wi-Fi network, then **Remote Settings**. **IC-905 / IC-9700**: MENU › SET › **Network** (LAN cable connected).
2. **Network Control** = **ON**. It takes effect after switching the radio **off and on**.
3. **Network User1 ID** and **Network User1 Password**: choose a user and a password. You will type them in CWK.
4. Read the radio's **IP address** (in the network menu, Connection Status), for example 192.168.1.50.

### In CWK

In **⚙ › Connection**, under **Connection**, choose **Network (Wi-Fi / LAN)** and type the radio's IP address, user and password. Press **Save**: CWK connects and "connected over the network" appears at the top.

{_img(L, 'ic705-rete-impostazioni', "Network link: the radio's IP address, user and password")}

If the user or password is wrong, CWK says so at the top and in the log. If the radio is already used by another network program (for example RS-BA1 or wfview), close it first.

The network link follows the Icom protocol opened and documented by **wfview** (Elliott Liggett W6EL and Phil Taylor M0VSE, GPL-3.0 license, <https://gitlab.com/eliggett/wfview>). Thank you!
"""),
    xvtr=("CWK for microwave operators: transverters", f"""
This is also the CWK version **for microwave operators**, with **transverter offsets**. If you use the radio as the **intermediate frequency (IF)** of a transverter, CWK shows the **real frequency**. For example, with the 10 GHz transverter and the radio on 144.000 MHz, CWK shows **10368.000 MHz**.

If you use no transverter, leave the **XVTR** button off and do nothing: CWK works as with any IC-705, IC-905 or IC-9700.

### Turning it on

1. Take the radio to the transverter IF: **2 m (144)** or **70 cm (432)**.
2. Press the **XVTR** button in the **RX BAND** row. It turns **orange** and the buttons for your transverter bands appear next to it, that is the bands ticked in **⚙ › Connection** (by default only **10G**; possible 1,2G 2,4G 5,7G 10G 24G 47G 76G 122G 134G 241G).
3. Click the band of the transverter you use, for example **10G**. It turns **orange** too and CWK takes the radio to the IF: the first time to the exact band start (with 10G and offset 10224 the radio goes to 144.000 and CWK shows 10368.000), then to the last frequency you used on that transverter. If you have several transverters on 2 m (for example 10, 24 and 47 GHz), you switch between them with one click.
4. From then on the frequency is the real one **everywhere in CWK**: at the top, in the skimmer, in spots, in the log and in the cluster. On the radio you still see the IF frequency (for example 144.000).
5. When you click a station, a spot or the frequency, CWK **subtracts the offset by itself** and sends the IF frequency to the radio. You always see and click the real frequency.
6. To turn it off press **XVTR** again. A radio band button (2m, 70cm…) also turns the transverter off.

{_img(L, 'ic705-xvtr-10ghz', "XVTR on 10 GHz: radio on 144.000, CWK shows 10368.000")}

### The transverter turns on only on its IF

Offsets work **only with a 2 m (144 MHz) or 70 cm (432 MHz) IF**. The transverter turns on only if the radio is on its IF. If the radio is on another band, the transverter **stays off**: the band button turns **red**, hovering over it you read for example "off: tune the radio to 2m", and the frequency shown stays the radio's. When you take the radio to the IF, the transverter turns on by itself.

{_img(L, 'ic9700-xvtr-if-sbagliata', "XVTR with IF 144 and radio on 23 cm: it stays off")}

### Offsets: everyone sets their own

In **⚙ › Connection** there is **one row per band** (1.2 / 2.4 / 5.7 / 10 / 24 / 47 / 76 / 122 / 134 / 241 GHz). Each one has a **tick box**: tick the bands of the transverters you use, and only those appear next to the XVTR button. Then type your transverter **offset** in MHz, that is its local oscillator (real frequency = radio frequency + offset), and choose the **IF**, **2m** or **70cm**: it is only the radio band, the offset gives the exact IF frequency (for example IF 435 MHz for 10 GHz: offset 9933). The offset is free, decimals too: for example **10224**, **10223** or **10223.995**. Press **Save**.

If your radio already reports the final transverter frequency (for example the IC-9700 with the **SQ6EMM** firmware, showing 10368 MHz), **leave the XVTR button off**: CWK reads the full frequency, and with XVTR on the offset would be added twice.

At first every row is filled with the most common offset. If you change the IF and the offset was the suggested one, CWK puts in the suggested one for the new IF.

| Band | Offset with IF 144 MHz | Offset with IF 432 MHz |
|---|---|---|
| 1.2 GHz (1296) | 1152 | 864 |
| 2.4 GHz (2320) | 2176 | 1888 |
| 5.7 GHz (5760) | 5616 | 5328 |
| 10 GHz (10368) | 10224 | 9936 |
| 24 GHz (24048) | 23904 | 23616 |
| 47 GHz (47088) | 46944 | 46656 |
| 76 GHz (76032) | 75888 | 75600 |
| 122 GHz (122250) | 122106 | 121818 |
| 134 GHz (134928) | 134784 | 134496 |
| 241 GHz (241920) | 241776 | 241488 |

{_img(L, 'ic9700-xvtr-impostazioni', "Transverter offsets, one row per band, in ⚙ › Connection")}

With the IC-905, which reaches 10 GHz by itself, the transverter is usually for **24, 47 and 76 GHz**.
"""),
    first=("First start: callsign, radio, language, contribution", f"""
{_img(L, 'ic705-prima-apertura', "Welcome window")}

The first time you open CWK the welcome window appears. It asks only two things:

1. **Your callsign**. While you type it, the country and your **CQ and ITU zones** appear below, recognised from the prefix.
2. **Your radio**: choose **Icom IC-705**, **Icom IC-905** or **Icom IC-9700**. Below you read briefly how to connect it and the audio limit (chapter {{c:what}}).
3. Press **Start**.

If you change radio later (for example from the 705 to the 9700), choose the other one in **⚙ › Connection › Radio type** and press **Save**: CWK reconnects and shows the band buttons of the new radio.

{_img(L, 'ic705-elenco-radio', "Choosing the radio")}

At the bottom of the window you find the names of the **donors** who help CWK. Everything can be changed later with the **⚙** button. To see this window again: **⚙ › Log & updates › Initial setup…**

### Language

CWK speaks **Italian, English, Spanish, French, Russian and German**. In **⚙ › Station › Language** choose **Automatic** (the installer language, or the Windows one) or a fixed language. The new language applies **from the next start**.

### The contribution window

After you have used it for a while, the **voluntary contribution** window appears once: if you like CWK you can send a small contribution with the **Contribute with PayPal (as you like)** button, or just close it. With **Don't show again** it does not come back. It blocks nothing: the program works fully in any case (chapter {{c:27}}).
"""),
    window=("The CWK window at a glance", f"""
{_img(L, 'ic705-decodifica', "The CWK for IC-705 / IC-905 / IC-9700 window")}

**At the top, from the left:**

| Button or area | What it is for |
|---|---|
| **Disconnect / Connect** | Closes or reopens the link with the radio without closing CWK. Below it, the **"Connected" LED** and the model (**IC-705**, **IC-905** or **IC-9700**). |
| **Dot and frequency** | Green = connected and in CW, orange = the radio is not in CW, grey = radio not found (hover for help). **RX 14025.00 / CW** is the receive frequency. With split, a red **TX** line with the transmit frequency appears below. |
| **XIT** with arrows | Small transmit split for pile-ups (chapter {{c:11}}). |
| **SPLIT** | Split on or off (chapter {{c:13}}). |
| **WPM, ratio, S/N** | Speed of the received station, dash/dot ratio and signal/noise. |
| **Decode / Skimmer / Macro** | The three tabs of the program. |
| **◐ 📌 © ⚙** | ◐ background transparency; 📌 always on top; © credits; ⚙ settings. |
| **RX BAND** | One click takes the radio to that band. IC-705: 160m … 6m, 2m, 70cm. IC-905: 2m, 70cm, 23cm, 13cm, 6cm, 3cm. IC-9700: 2m, 70cm, 23cm. |
| **XVTR** | Turns the transverter on or off. When on, the buttons of the ticked bands (1,2G … 241G) appear next to it: the one in use is orange and the frequency shown is the real one; red if the radio is not on the IF (chapter {{c:xvtr}}). |

**In the middle** is the **waterfall** with the letters under the signals (Decode tab) or the **panorama** and the list of stations (Skimmer tab). Under the waterfall: **DX Alert**, **Pile Up**, **Contest**, **599**, the **☀** slider, **Cluster**, **AFC**, **● Rec** and **✕ Clear**.

The **☀** slider is the **brightness**: darker to the left, brighter to the right. It is also in the **SKIMMER** row and works for both the waterfall and the panorama: move one and the other follows. On the waterfall, **Shift + wheel** does the same, **Ctrl + wheel** changes the intensity and the **wheel** the speed.

**At the bottom**: the macro keys **F1 … F8**, the **text line** to transmit (Enter), the **Callsign** box, your speed **WPM**, **Log QSO** and **Stop** (Esc).
"""),
    skimmer=("Skimmer: all the stations inside the filter", f"""
The skimmer decodes **all** the CW signals arriving with the radio audio and lists them, while you keep working. With the IC-705, IC-905 and IC-9700 it sees the stations **inside the filter** (about 3 kHz), and the **panorama** above the list shows exactly that range: each peak is a station in the list.

{_img(L, 'ic705-skimmer', "The skimmer")}

### Step by step

1. Press the **Skimmer** tab. The skimmer turns on by itself and after a few seconds the rows appear.
2. On the panorama, a green tick under each peak marks the station; the line above tells how many stations there are and that decoding is inside the filter (~3 kHz).
3. **Click on the panorama** on a signal: the radio goes there. **Right-click**: you transmit there in split. To see other stations turn the radio knob.
4. If you want fewer rows, turn on **CQ only** (only stations calling CQ or TEST) and/or **New only** (only stations new for you).
5. **Double-click a row**: the radio goes to that station and CWK switches to Decode, with the text the skimmer had already read at the top.
6. The skimmer keeps working in the background when you go back to Decode. To stop it press **ON** (it becomes **OFF**).

### The list columns

| Column | What it shows |
|---|---|
| **Frequency** | The frequency of each station. |
| **Callsign** | The recognised callsign, coloured from your log (green new, yellow other band, grey dupe). |
| **Country** | The country prefix; hover for the name. |
| **CQ** | Light-blue label when the station calls CQ or TEST. |
| **WPM** | The speed of that station. |
| **Text** | What the station is sending, updated continuously. |

### Trust: only well decoded rows

The **Trust** button, on the right above the list, is **on by default**: the skimmer shows only rows with a trusted callsign or readable text. Switch it off when you want to see everything the skimmer hears, even the weakest and most uncertain stations.

The skimmer **hides by itself** rows that are almost certainly noise: scattered letters, only very short elements, a carrier ("ESIESIESI") or a beacon that always repeats the same block with no callsign.
"""),
    settings=("Settings (⚙)", f"""
The **⚙** button opens the settings, split into tabs. **Save** keeps the changes, **Cancel** discards them.

### Connection

{_img(L, 'ic705-impostazioni', "⚙ › Connection with the IC-705")}

| Setting | What it does | Default |
|---|---|---|
| **Radio type** | **Icom IC-705**, **Icom IC-905** or **Icom IC-9700**. | Icom IC-705 |
| **USB port** | **Automatic (I'll find it)**: CWK tries the COM ports and uses the one where the radio answers. Choose the COM port by hand only if automatic does not find it (in Device Manager it is "IC-705 Serial Port A (CI-V)", or "IC-905 / IC-9700 Serial Port A (CI-V)"). | Automatic |
| **XVTR offset 1.2 … 241 GHz** | One row per band: the tick box (the band appears next to XVTR), your transverter offset in MHz (free, decimals too) and the IF, 2m or 70cm (chapter {{c:xvtr}}). | Common offsets with IF 144 |
| **Sound card** | **Automatic**: the radio's "USB Audio CODEC". Choose another only if automatic picks the wrong one (for example with two Icom radios connected). | Automatic |
| **PTT → CW delay (ms)** | With the IC-705, IC-905 and IC-9700 the delay is set in the radio (BK-IN Delay). | 30 |

### Station

| Setting | What it does | Default |
|---|---|---|
| **Language** | Automatic, Italiano, English, Español, Français, Русский or Deutsch. Applies from the next start. | Automatic |
| **My callsign** | Goes into the macros in place of `{{MYCALL}}`, into the log and into the cluster login. | — |
| **My zones (CQ, ITU)** | Recognised by themselves from the callsign. | from callsign |
| **My name** | Goes into the macros in place of `{{NAME}}`. | — |
| **Report** | Goes into the macros in place of `{{RST}}`. | 599 |

### Display

Waterfall intensity, **brightness** (☀), **zoom** of the whole window (also Ctrl + "+" / "−" / 0), font and size of decoded text, skimmer and macro keys, **text colour**, **background colour**, **Large text** (one tick for those who see poorly) and **colours from your log** (new green, other band yellow, dupe grey). Colours show at once in the main window.

### Decoding

| Setting | What it does | Default |
|---|---|---|
| **Engine** | Ticked = **DeepCW** (neural network, about 2 s delay, far fewer errors). Unticked = classic (answers at once). | DeepCW |
| **Pitch from the radio** | Uses the radio CW pitch. Leave it on. | on |
| **Auto lock** | The decoder follows the station even a few tens of Hz off. | on |
| **Auto-centre (AFC)** | Moves the VFO to keep the signal on the pitch (also with the AFC button). | off |
| **Frequency change** | Clears the screen when you change frequency or band. | on |
| **Callsign database** | MASTER.SCP or similar; empty = the one inside CWK. Known callsigns turn orange. | empty |

### Skimmer & spots

With the IC-705, IC-905 and IC-9700 the skimmer uses the filter audio: **Bandwidth**, **Inverted spectrum** and the spot colours on the radio panorama **have no effect** (the radio shows no spots). These do apply:

| Setting | What it does | Default |
|---|---|---|
| **Detection threshold (dB)** | How far a signal must stand above the noise to be decoded. | 5 |
| **Signals with DeepCW** | How many signals to decode with the neural network. | 48 |
| **Spots to logging programs** | CWK's small DX cluster, a Telnet server on localhost (port **7300**). | on |
| **Cluster** / **Address** / **Port** | DX cluster spots on the waterfall (Log4OM on `127.0.0.1:7373` or a node on the network). | off |

### Contest

Serial number (`{{NR}}`), **Reset to 001**, cut numbers (0 → T, 9 → N) and the **contest macros** F1–F8 and Shift + F1–F8 (chapter {{c:14}}).

### Log & updates

| Setting | What it does | Default |
|---|---|---|
| **UDP send** / **Format** / **Address** / **Port** | Sends the QSO to the logging program (Log4OM, like WSJT-X/JTDX) on `127.0.0.1:2237`. | on |
| **ADIF file** | Where each QSO is appended. Empty = Documents › CWKey › cwkey.adi. | empty |
| **Log for the developer** | **Open the log folder** and **Copy report** (chapter {{c:26}}). | — |
| **See the windows again** | **Initial setup…** and **Contribution window…** | — |
"""),
    problems=("Common problems", f"""
- **Grey dot, "IC-705 not found"**: is Icom's **USB Driver** installed? Is the cable a **data** cable (not charge-only) in the **[micro USB]** socket? Is the radio on? No other program (logger, WSJT-X, RS-BA1…) may hold the COM port open. Try choosing the "IC-705 Serial Port A (CI-V)" COM port by hand in **⚙ › Connection**.
- **IC-905 not found**: the **USB-C** cable goes into the **controller** (RC-905), with the IC-905 **USB Driver** installed; in **⚙ › Connection** **Icom IC-905** must be chosen.
- **IC-9700 not found**: cable in the **[USB]** socket on the back, IC-9700 **USB Driver** installed, and **Icom IC-9700** chosen in **⚙ › Connection**.
- **With the transverter the frequency is slightly off**: correct that band's offset in **⚙ › Connection** (XVTR offset) (chapter {{c:xvtr}}).
- **The radio is not found after changing the CI-V address**: CWK looks for it with other addresses too; if that is not enough set **CI-V Address = A4h** (IC-705), **ACh** (IC-905) or **A2h** (IC-9700) in the radio.
- **Right frequency but no decoding**: in the radio **MENU › SET › Connectors › USB AF/IF Output** (IC-905: **USB/AV-OUT AF/IF Output**) **› Output Select = AF**. In Windows check **Settings › Privacy › Microphone › Let desktop apps access your microphone = On**. In **⚙ › Connection › Sound card** try choosing "USB Audio CODEC" by hand.
- **The dot is orange**: the radio is not in CW. CWK puts it in CW when it connects; if you change it by hand, put it back in CW.
- **The skimmer panorama is empty**: wait a few seconds after connecting; if it stays empty, disconnect and reconnect with **Disconnect / Connect**.
- **The skimmer does not find stations I hear further away**: that is normal with the IC-705, IC-905 and IC-9700, it decodes only inside the filter (chapter {{c:what}}). Turn the knob to bring them into the filter.
- **Macros do not transmit**: check that the radio is in CW. If break-in is off CWK turns SEMI on by itself (it says so at the top); if it still does not transmit, set **BK-IN** to SEMI or FULL by hand.
- **The first dot is cut when transmitting**: increase **BK-IN Delay** in the radio.
- **The decoded text is full of random letters**: the station is too weak or there is QRM; narrow the radio filter, or keep **Trust** on in the skimmer.
"""),
    fix={
        11: [(r"With a SunSDR or an MB1 the XIT is a \*\*real split\*\*:.*?\*\*slice XIT\*\*\.",
              "With the IC-705, IC-905 and IC-9700 the XIT is a **real split**: CWK puts **VFO B** a few Hz away from VFO A and turns on the radio's **SPLIT**. You listen on A, your call goes out on B."),
             (r" In 0\.7 the background is cleaner and the signals sharper; it is graphics only and does not change decoding\.", "")],
        13: [(r" Pick a width that also covers the split \(48 kHz is almost always enough\)\.", ""),
             (r"\*\*With a Flex\*\* switching Pile Up on.*?as with the SunSDR\.",
              "**With the IC-705, IC-905 and IC-9700** the skimmer decodes only inside the filter (about 3 kHz): Pile Up finds the callers' 599s only if they are in the filter. Use the widest CW filter and keep the DX at the low edge of the filter, so calls a few kHz up get in too. Split uses VFO B and the radio's SPLIT."),
             (r"\n!\[SPLIT button on and TX line\]\([^)]*\)\n", "\n"),
             (r"From 0\.7 Pile Up is switched on", "Pile Up is switched on")],
        15: [(r", or in the skimmer next to 48/96/192 kHz\)", ", or in the skimmer)"), (r"\*\*anywhere in the skimmer panorama\*\*", "**anywhere in the skimmer**"),
             (r"Make sure the skimmer is on \(\*\*Skimmer ON\*\*\): it is the skimmer that looks for the DX across the band\.",
              "Make sure the skimmer is on (**ON**): it is the skimmer that looks for the DX. With the IC-705, IC-905 and IC-9700 the DX must pass **inside the radio filter**."),
             (r"anywhere on the panorama", "in the skimmer")],
        17: [(r" \(with a Flex only AR and BT\)", "")],
        26: [(r"\(SunSDR2 DX, MB1, FLEX-8600, IC-7610, IC-7760…\)", "(IC-705, IC-905 or IC-9700, with its firmware version)"),
             (r" Each copy of CWK \(chapter \d+\) writes its own file, with the session name in the file name\.", ""),
             (r"`cwkey-log_IZ0JNY_Icom_", "`cwkey-log_IZ0JNY_IC-705_"),
             (r", radio state changes and the IQ received each minute", " and radio state changes")],
    },
    foot="CWK comes with no warranty. Developed by Ivan IZ0JNY, Yasu JI0VIF and Daniel DA6NEL, with IC8TEM (parts from IP-TRX-CTRL). DeepCW is by e04 (MIT licence, <https://github.com/e04/web-deep-cw-decoder>). The network link follows the Icom protocol documented by wfview (W6EL and M0VSE, GPL-3.0, <https://gitlab.com/eliggett/wfview>). cty.dat is by AD1C (<https://www.country-files.com>). The CWK for IC-705 / IC-905 / IC-9700 screenshots are made with a simulated radio; some crops come from the other CWK versions and may differ slightly. For questions and problems contact us: <https://github.com/IZ0JNY/CWKey/issues> · ivan@iz0jny.it · Telegram group <https://t.me/CWKeySupport>",
)
