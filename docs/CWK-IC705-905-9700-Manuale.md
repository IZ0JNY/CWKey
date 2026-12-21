# CWK for IC-705 / IC-905 / IC-9700 1.9 — Manuale d'uso

**Decodificatore, skimmer e keyer CW per Icom IC-705, IC-905 e IC-9700, con un solo cavo USB.**

Versione 1.9 · Sviluppato da Ivan IZ0JNY, Yasu JI0VIF e Daniel DA6NEL, con IC8TEM · Decodifica DeepCW di e04 · <https://github.com/IZ0JNY/CWKey>

![CWK for IC-705 / IC-905 / IC-9700 nella modalità Skimmer](manual/ic705/it/ic705-skimmer.png)

<div class="toc" markdown="1">

**Indice**

**Parte 1 — Per cominciare**

1\. CWK for IC-705 / IC-905 / IC-9700: cosa fa  
2\. Installazione  
3\. Collegare l'IC-705  
4\. Collegare l'IC-905  
5\. Collegare l'IC-9700  
6\. Senza cavo: Wi-Fi e rete (LAN)  
7\. CWK per microondisti: i transverter  
8\. La prima apertura: nominativo, radio, lingua, contributo  

**Parte 2 — Usare CWK**

9\. La finestra di CWK in un colpo d'occhio  
10\. Decodifica: ascoltare e decodificare una stazione  
11\. Skimmer: tutte le stazioni dentro il filtro  
12\. Pile Up: lavorare un DX in split  
13\. Contest: Invio, macro del contest e numeri progressivi  
14\. DX Alert: farsi avvisare quando passa un DX  
15\. Trasmissione e macro  
16\. Log QSO, Log4OM e DX cluster  

**Parte 3 — Impostazioni e aiuto**

17\. Le impostazioni (⚙)  
18\. Tasti rapidi e uso del mouse  
19\. Problemi comuni  
20\. Segnalare un problema e mandare il registro  
21\. Sostenere CWK  

</div>

<div class="pb"></div>

# Parte 1 — Per cominciare

## 1. CWK for IC-705 / IC-905 / IC-9700: cosa fa

**CWK for IC-705 / IC-905 / IC-9700** è la versione di CWK fatta **solo per le Icom IC-705, IC-905 e IC-9700**. Alla prima apertura scegli quale delle tre hai. Si collega alla radio con **un solo cavo USB** e fa tre cose:

- **decodifica** il CW della stazione che stai ascoltando, lettera per lettera, con la rete neurale **DeepCW** e il **motore potenziato** che legge i nominativi interi anche quando sono deboli;
- con lo **skimmer** mette in una lista tutte le stazioni che sente, con nominativo, paese, velocità e testo;
- **trasmette** in CW con le macro F1–F8 e la riga di testo, usando il keyer della radio.

### Una cosa da sapere: IC-705, IC-905 e IC-9700 mandano al PC solo l'audio

IC-705, IC-905 e IC-9700 non hanno l'uscita **IQ** (quella che hanno per esempio IC-7610 o i SunSDR). Sul cavo USB mandano solo l'**audio** di ricezione. Per questo:

- la decodifica e lo skimmer vedono **solo le stazioni dentro il filtro della radio**, circa **3 kHz** attorno alla frequenza;
- il **panorama** in alto nello skimmer mostra **solo questa fascia** (circa 3,5 kHz): quello che vedi è quello che CWK decodifica. Per le altre stazioni giri la manopola o cambi frequenza.

Sei un **microondista**? Questa è anche la versione **per microondisti**: con il tasto **XVTR** e gli offset dei transverter CWK lavora fino a 241 GHz e mostra la frequenza vera (capitolo 7).

Per allargare il più possibile la zona decodificata, nella radio usa il filtro CW più largo (FIL1).

### Cosa serve

- Un PC con **Windows 10 o 11 a 64 bit**.
- L'**IC-705** con un **cavo USB dati** (micro USB dalla parte della radio), l'**IC-905** con un cavo **USB-C** dati sul controller, oppure l'**IC-9700** con un cavo USB A-B (quello delle stampanti). Alcuni cavi caricano soltanto: con quelli il PC non vede la radio.
- Il **USB Driver** di Icom per la tua radio (capitoli 3, 4 e 5).

## 2. Installazione

### Con l'installer (consigliato)

1. Scarica **CWK-IC705-905-9700-Setup.exe**.
2. Fai doppio clic sul file. Se Windows mostra «Windows ha protetto il PC», premi **Ulteriori informazioni › Esegui comunque**.
3. Scegli la lingua dell'installazione e accetta la licenza.
4. Se vuoi, spunta **Icona sul desktop**. Premi **Installa**.
5. Alla fine lascia spuntato **Avvia CWK for IC-705 / IC-905 / IC-9700** e premi **Fine**.

L'installer mette il programma **sempre nella stessa cartella**, **C:\Program Files\CWK IC705-905-9700**, e crea l'icona **CWK for IC-705 - IC-905 - IC-9700** nel menu Start. Per aggiornare basta installare la versione nuova sopra la vecchia: **impostazioni, macro e log restano**. Se il programma è aperto, l'installer lo chiude da solo.

Visto che la cartella non cambia mai, puoi far partire CWK da solo all'avvio di Windows: copia l'icona del menu Start nella cartella **Esecuzione automatica** (tasti **Windows + R**, scrivi `shell:startup`, Invio).

### Senza installare (zip)

1. Scarica **CWK-IC705-905-9700.zip**.
2. Apri lo zip ed estrai **CWK-IC705-905-9700.exe** in una cartella a tua scelta.
3. Fai doppio clic su **CWK-IC705-905-9700.exe**.

### Disinstallare

**Impostazioni di Windows › App › CWK for IC-705 / IC-905 / IC-9700 › Disinstalla**. Impostazioni e log restano sul PC: se reinstalli li ritrovi.

## 3. Collegare l'IC-705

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

1. Apri CWK. Alla prima apertura scrivi il nominativo e come radio scegli **Icom IC-705** (capitolo 8).
2. CWK cerca la radio da solo: in alto a sinistra il **LED «Collegato»** diventa verde e sotto compare **IC-705**. Accanto c'è la frequenza in grande.
3. Al collegamento CWK mette la radio in **CW** e legge velocità del keyer e pitch.

![CWK collegato all'IC-705](manual/ic705/it/ic705-decodifica.png)

### I tasti delle bande dell'IC-705

Sotto la frequenza, la riga **RX BAND** cambia banda con un clic: **160m, 80m, 40m, 30m, 20m, 17m, 15m, 12m, 10m, 6m, 2m** e **70cm**. Ogni tasto **torna all'ultima frequenza che hai usato su quella banda**; la prima volta va all'inizio esatto della banda (1810, 3500, 7000, 10100, 14000, 18068, 21000, 24890, 28000, 50000, 144000, 432000 kHz). Il tasto della banda in cui sei è illuminato.

![I tasti delle bande con l'IC-705, sui 70 cm](manual/ic705/it/ic705-banda-70cm.png)

Se il pallino resta grigio, passa sopra con il mouse: compare cosa controllare passo per passo (vedi anche il capitolo 19).

### Usare l'IC-705 anche con un altro programma

Una porta COM la può tenere aperta **un programma alla volta**. Se usi anche un logger o WSJT-X sulla stessa porta, chiudilo prima di aprire CWK (oppure collega il logger a CWK con l'UDP, capitolo 16).

## 4. Collegare l'IC-905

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

1. Apri CWK. Alla prima apertura scrivi il nominativo e come radio scegli **Icom IC-905** (capitolo 8). Se avevi scelto il 705: **⚙ › Connessione › Tipo di radio › Icom IC-905** e **Salva**.
2. In alto a sinistra il **LED «Collegato»** diventa verde e sotto compare **IC-905**.
3. CWK mette la radio in **CW** e legge velocità del keyer e pitch.

### I tasti delle bande dell'IC-905

Con l'IC-905 la riga **RX BAND** mostra solo le sue bande: **2m**, **70cm**, **23cm**, **13cm**, **6cm** e **3cm**. Ogni tasto torna all'ultima frequenza usata su quella banda; la prima volta va all'inizio esatto (144.000, 432.000, 1296.000, 2320.000, 5760.000, 10368.000). Il tasto **3cm** funziona solo se nella radio c'è l'unità dei 10 GHz (CX-10G).

![I tasti delle bande con l'IC-905, sui 10 GHz](manual/ic705/it/ic905-banda-3cm.png)

Sui 10 GHz la radio usa per la frequenza un numero più lungo (6 byte invece di 5): CWK lo sa e lo gestisce da solo.

## 5. Collegare l'IC-9700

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

1. Alla prima apertura scrivi il nominativo e come radio scegli **Icom IC-9700** (capitolo 8). Se avevi un'altra radio: **⚙ › Connessione › Tipo di radio › Icom IC-9700** e **Salva**.
2. In alto a sinistra il **LED «Collegato»** diventa verde e sotto compare **IC-9700**.
3. CWK mette la radio in **CW** e legge velocità del keyer e pitch.

### I tasti delle bande dell'IC-9700

Con l'IC-9700 la riga **RX BAND** mostra **2m**, **70cm** e **23cm** (la prima volta 144.000, 432.000, 1296.000, poi l'ultima frequenza usata). Accanto c'è il tasto **XVTR** per i transverter (capitolo 7).

![I tasti delle bande con l'IC-9700, sui 23 cm](manual/ic705/it/ic9700-banda-23cm.png)

## 6. Senza cavo: Wi-Fi e rete (LAN)

CWK può collegarsi alla radio **anche senza cavo USB**, attraverso la rete di casa: l'**IC-705** con il suo **Wi-Fi**, l'**IC-905** e l'**IC-9700** con la presa **LAN**. Passano in rete sia i comandi (CI-V: frequenza, bande, trasmissione CW) sia l'audio di ricezione che CWK decodifica. Il PC e la radio devono essere nella **stessa rete**.

### Nella radio

1. **IC-705**: MENU › SET › **WLAN Set**: collega la radio alla tua rete Wi-Fi, poi **Remote Settings**. **IC-905 / IC-9700**: MENU › SET › **Network** (cavo LAN collegato).
2. **Network Control** = **ON**. Vale dopo aver **spento e riacceso** la radio.
3. **Network User1 ID** e **Network User1 Password**: scegli un utente e una password. Sono quelli che scriverai in CWK.
4. Leggi l'**indirizzo IP** della radio (nel menu della rete, Connection Status), per esempio 192.168.1.50.

### In CWK

In **⚙ › Connessione**, alla voce **Collegamento**, scegli **Rete (Wi-Fi / LAN)** e scrivi l'indirizzo IP, l'utente e la password della radio. Premi **Salva**: CWK si collega e in alto compare «collegato in rete».

![Collegamento in rete: indirizzo IP, utente e password della radio](manual/ic705/it/ic705-rete-impostazioni.png)

Se l'utente o la password sono sbagliati, CWK lo scrive in alto e nel registro. Se la radio è già usata da un altro programma in rete (per esempio RS-BA1 o wfview), chiudilo prima.

Il collegamento in rete segue il protocollo Icom aperto e documentato da **wfview** (Elliott Liggett W6EL e Phil Taylor M0VSE, licenza GPL-3.0, <https://gitlab.com/eliggett/wfview>). Grazie!

## 7. CWK per microondisti: i transverter

Questa è anche la versione di CWK **per microondisti**, con gli **offset dei transverter**. Se usi la radio come **frequenza intermedia (IF)** di un transverter, CWK mostra la **frequenza vera**. Per esempio, con il transverter dei 10 GHz e la radio su 144,000 MHz, CWK mostra **10368,000 MHz**.

Chi non usa transverter lascia il tasto **XVTR** spento e non deve fare niente: CWK lavora come con qualunque IC-705, IC-905 o IC-9700.

### Come si accende

1. Porta la radio sull'IF del transverter: **2 m (144)** o **70 cm (432)**.
2. Premi il tasto **XVTR** nella riga **RX BAND**. Diventa **arancione** e accanto compaiono i tasti delle bande dei tuoi transverter, cioè quelle spuntate in **⚙ › Connessione** (di serie solo **10G**; possibili 1,2G 2,4G 5,7G 10G 24G 47G 76G 122G 134G 241G).
3. Clicca la banda del transverter che usi, per esempio **10G**. Anche lei diventa **arancione** e CWK porta la radio sull'IF: la prima volta all'inizio esatto della banda (con 10G e offset 10224 la radio va su 144,000 e CWK mostra 10368,000), poi all'ultima frequenza che hai usato su quel transverter. Se sui 2 m hai più transverter (per esempio 10, 24 e 47 GHz), passi dall'uno all'altro con un clic.
4. Da quel momento la frequenza è quella vera **ovunque in CWK**: in alto, nello skimmer, negli spot, nel log e nel cluster. Sulla radio continui a vedere la frequenza di IF (per esempio 144,000).
5. Quando clicchi una stazione, uno spot o la frequenza, CWK **toglie da solo l'offset** e manda alla radio la frequenza di IF. Tu vedi e clicchi sempre la frequenza vera.
6. Per spegnere premi di nuovo **XVTR**. Anche un tasto banda della radio (2m, 70cm…) spegne il transverter.

![XVTR acceso sui 10 GHz: radio su 144,000, CWK mostra 10368,000](manual/ic705/it/ic705-xvtr-10ghz.png)

### Il transverter si accende solo sulla sua IF

Gli offset valgono **solo con IF 2 m (144 MHz) o 70 cm (432 MHz)**. Il transverter si accende solo se la radio è sulla sua IF. Se la radio è su un'altra banda, il transverter **resta spento**: il tasto della banda diventa **rosso**, passandoci sopra col mouse leggi per esempio «spento: porta la radio sui 2m», e la frequenza mostrata resta quella della radio. Quando porti la radio sull'IF, il transverter si accende da solo.

![XVTR con IF 144 e radio sui 23 cm: resta spento](manual/ic705/it/ic9700-xvtr-if-sbagliata.png)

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

![Gli offset dei transverter, una riga per banda, in ⚙ › Connessione](manual/ic705/it/ic9700-xvtr-impostazioni.png)

Con l'IC-905, che arriva da solo fino ai 10 GHz, il transverter serve di solito per **24, 47 e 76 GHz**.

## 8. La prima apertura: nominativo, radio, lingua, contributo

![Finestra di benvenuto](manual/ic705/it/ic705-prima-apertura.png)

La prima volta che apri CWK compare la finestra di benvenuto. Chiede solo due cose:

1. **Il tuo nominativo**. Mentre lo scrivi, sotto compaiono il paese e le tue **zone CQ e ITU**, riconosciute dal prefisso.
2. **La tua radio**: scegli **Icom IC-705**, **Icom IC-905** oppure **Icom IC-9700**. Sotto leggi in breve come collegarla e il limite dell'audio (capitolo 1).
3. Premi **Comincia**.

Se cambi radio più avanti (per esempio passi dal 705 al 9700), scegli l'altra in **⚙ › Connessione › Tipo di radio** e premi **Salva**: CWK si ricollega e mostra i tasti delle bande della nuova radio.

![La scelta della radio](manual/ic705/it/ic705-elenco-radio.png)

In fondo alla finestra trovi i nomi dei **sostenitori** che aiutano CWK. Tutto si può cambiare dopo con il tasto **⚙**. Per rivedere questa finestra: **⚙ › Log e aggiornamenti › Configurazione iniziale…**

### La lingua

CWK parla **italiano, inglese, spagnolo, francese, russo e tedesco**. In **⚙ › Stazione › Lingua** scegli **Automatica** (la lingua dell'installer, o quella di Windows) oppure una lingua fissa. La nuova lingua vale **dal prossimo avvio**.

### La finestra del contributo

Dopo un po' che lo usi compare una volta la finestra del **contributo volontario**: se ti piace puoi mandare un piccolo contributo con il pulsante **Contributo con PayPal (a piacere)**, oppure chiuderla. Con **Non mostrare più** non torna. Non blocca niente: il programma funziona tutto in ogni caso (capitolo 21).

<div class="pb"></div>

# Parte 2 — Usare CWK

## 9. La finestra di CWK in un colpo d'occhio

![La finestra di CWK for IC-705 / IC-905 / IC-9700](manual/ic705/it/ic705-decodifica.png)

**In alto, da sinistra:**

| Pulsante o zona | A cosa serve |
|---|---|
| **Scollega / Collega** | Chiude o riapre il collegamento con la radio senza chiudere CWK. Sotto, il **LED «Collegato»** e il modello (**IC-705**, **IC-905** o **IC-9700**). |
| **Pallino e frequenza** | Verde = collegato e in CW, arancione = la radio non è in CW, grigio = radio non trovata (passa sopra con il mouse per l'aiuto). **RX 14025.00 / CW** è la frequenza di ricezione. Con lo split compare sotto, in rosso, la riga **TX** con la frequenza di trasmissione. |
| **XIT** con freccette | Piccolo split di trasmissione per i pileup (capitolo 10). |
| **SPLIT** | Split acceso o spento (capitolo 12). |
| **WPM, rapporto, S/N** | Velocità della stazione ricevuta, rapporto linea/punto e segnale/rumore. |
| **Decodifica / Skimmer / Macro** | Le tre schede del programma. |
| **◐ 📌 © ⚙** | ◐ trasparenza dello sfondo; 📌 sempre in primo piano; © crediti; ⚙ impostazioni. |
| **RX BAND** | Un clic porta la radio su quella banda. IC-705: 160m … 6m, 2m, 70cm. IC-905: 2m, 70cm, 23cm, 13cm, 6cm, 3cm. IC-9700: 2m, 70cm, 23cm. |
| **XVTR** | Accende o spegne il transverter. Acceso, accanto compaiono i tasti delle bande spuntate (1,2G … 241G): quello in uso è arancione e la frequenza mostrata è quella vera; rosso se la radio non è sull'IF (capitolo 7). |

**Al centro** c'è la **cascata** con le lettere sotto i segni (scheda Decodifica) oppure il **panorama** e la lista delle stazioni (scheda Skimmer). Sotto la cascata: **DX Alert**, **Pile Up**, **Contest**, **599**, il cursore **☀**, **Cluster**, **AFC**, **● Rec** e **✕ Pulisci**.

Il cursore **☀** è la **luminosità**: a sinistra più scuro, a destra più acceso. C'è anche nella riga **SKIMMER** e vale per la cascata e per il panorama: muovi l'uno e si muove anche l'altro. Sulla cascata, **Maiusc + rotella** fa lo stesso, **Ctrl + rotella** cambia l'intensità e la **rotella** la velocità.

**In basso**: i tasti delle macro **F1 … F8**, la **riga di testo** da trasmettere (Invio), la casella **Nominativo**, la tua velocità **WPM**, **Log QSO** e **Stop** (Esc).

## 10. Decodifica: ascoltare e decodificare una stazione

È la schermata di tutti i giorni: ascolti una stazione, la leggi e le rispondi.

### Passo passo

1. Premi la scheda **Decodifica** in alto.
2. **Porta la stazione sulla riga blu**: gira la manopola della radio, oppure fai **un clic sulla sua traccia** nella cascata. La radio si sposta e mette quel segnale sul pitch.
3. Dopo circa 2 secondi il testo compare sotto la cascata e nella zona del testo. Le lettere grigie diventano bianche quando DeepCW è sicuro.
4. In alto leggi la **velocità** (WPM) della stazione, il rapporto linea/punto e il segnale/rumore.
5. Il **nominativo** della stazione è arancione se è nel database: **un clic** e va nella casella Nominativo in basso.
6. Rispondi con le macro (capitolo 15) e registra con **Log QSO** (capitolo 16).

### La cascata

![La cascata spiegata](manual/it/ill-cascata.png)

La cascata è **orizzontale**: il tempo scorre da sinistra a destra e la frequenza audio è in verticale. Così le lettere stanno proprio sotto i punti e le linee che le hanno prodotte.

| Cosa fai | Cosa succede |
|---|---|
| **Clic su una traccia** | la radio va su quel segnale e lo porta sulla riga blu |
| **Rotella** | velocità di scorrimento (in alto a destra: quanti secondi copre) |
| **Ctrl + rotella** | intensità |
| **Maiusc + rotella** | quanto diventano bianchi i segnali forti (come il cursore ☀) |
| **Trascini il bordo grigio sotto** | cascata più alta o più bassa |

### Il nominativo: tre modi per prenderlo

La casella **Nominativo** in basso è il centro del QSO: le macro la usano al posto di `{CALL}`, il Log QSO la registra e Log4OM la riceve subito.

1. **Un clic su un nominativo arancione** nel testo: va nella casella, solo quello.

![Clic su un nominativo arancione](manual/it/scp-click.png)

2. **Doppio clic su una parola qualunque**: CWK la controlla con **cty.dat**. Se è un nominativo valido va nella casella e in alto compare il paese con ✓; se non lo è (per esempio «CQ», «TEST», «5NN») compare un avviso rosso con il motivo.

![Nominativo valido](manual/it/dclick-ok.png)

3. **A mano**: scrivilo nella casella. Il testo è centrato e in grassetto.

Accanto alla casella CWK ti dice se la stazione è **già nel tuo log** (file cwkey.adi): niente scritta se è nuova, «**altra banda**» se l'hai collegata su un'altra banda, «**DOPPIO**» se l'hai già collegata su questa banda. Anche il colore del nominativo cambia (di serie verde nuovo, giallo altra banda, grigio doppio; si cambiano in ⚙ › Visualizzazione).

### L'XIT: il piccolo split per i pileup

![XIT spento (sopra) e acceso (sotto)](manual/it/v07-xit.png)

1. **Clic sulla targhetta XIT**: si accende (blu) e la radio va in **SPLIT**. Un altro clic la spegne (grigia). La targhetta resta sempre nello stesso punto.
2. **Freccetta ⌃** o **rotella in su** sopra la targhetta: +10 Hz. **Freccetta ⌄** o **rotella in giù**: −10 Hz. La rotella funziona su tutta la targhetta, anche senza cliccarci.
3. **Maiusc + rotella**: ±1 Hz, per la regolazione fine.
4. **Clic destro** sulla targhetta: cambia il segno (+20 ↔ −20).
5. Il massimo è ±50 Hz.

Con IC-705, IC-905 e IC-9700 l'XIT è uno **split vero**: CWK mette il **VFO B** a pochi Hz dal VFO A e accende lo **SPLIT** della radio. Ascolti su A, la tua chiamata esce da B.

### Gli altri tasti della riga sotto la cascata

- **Cluster**: mostra o nasconde i nominativi del DX cluster (azzurri con ◆).
- **AFC**: autocentratura. Accesa, CWK sposta il VFO per tenere il segnale sul pitch. Di serie spenta: il decodificatore insegue da solo la stazione.
- **● Rec**: salva l'**ultimo minuto di audio** in un file WAV in Documenti › CWK. Serve per mandare allo sviluppatore un segnale che non si decodifica bene.
- **✕ Pulisci** (Ctrl + Canc): svuota il testo e le lettere sotto la cascata.

### Cambio di frequenza

Quando giri la manopola o cambi banda (almeno 300 Hz, a manopola ferma) lo schermo si pulisce da solo. Se vai su un segnale che lo skimmer stava già seguendo, lo schermo riparte con il testo che lo skimmer aveva decodificato. I clic sulla cascata non puliscono. Si spegne in ⚙ › Decodifica › Cambio di frequenza.

## 11. Skimmer: tutte le stazioni dentro il filtro

Lo skimmer decodifica **tutti** i segnali CW che arrivano con l'audio della radio e li mette in una lista, mentre tu continui a lavorare. Con IC-705, IC-905 e IC-9700 vede le stazioni **dentro il filtro** (circa 3 kHz), e il **panorama** sopra la lista mostra proprio quella fascia: ogni picco è una stazione della lista.

![Lo skimmer](manual/ic705/it/ic705-skimmer.png)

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

## 12. Pile Up: lavorare un DX in split

Nei pileup DX il DX trasmette su una frequenza e ascolta i chiamanti un po' più su («UP»), ogni volta su una frequenza diversa. CWK ti aiuta in due modi: con l'**XIT** per lo split stretto (pochi Hz, capitolo 10) e con la modalità **Pile Up** per lo split largo.

### Come funziona

Lo skimmer decodifica anche i chiamanti. Chi manda «599» o «5NN» è la stazione che il DX **ha appena collegato**: quindi il DX in quel momento ascoltava lì. Con le ultime due frequenze CWK capisce dove sta andando il DX.

Pile Up si accende **solo a mano**: è CWK che lavora per te quando glielo chiedi, senza falsi allarmi.

### Passo passo

1. Sintonizza il DX e apri la scheda **Skimmer**.
2. Premi **Pile Up**: diventa **rosso** e resta acceso finché non lo premi di nuovo.
3. Sotto il panorama compare **una riga sola**, per esempio:
    `PILE UP · penultimo 7027,40 · ultimo 7028,50 · ↑ SU +1,10 kHz · prossimo ≈ 7029,60`
    - **penultimo** e **ultimo**: le frequenze degli ultimi due 599;
    - **↑ SU** o **↓ GIÙ** con lo scarto: da che parte si sposta il DX e di quanto;
    - **prossimo ≈**: dove probabilmente ascolterà dopo.
    Finché non ha sentito nessun 599 la riga dice «in ascolto: ancora nessun 599 decodificato». Se hai messo il DX in **DX Alert**, all'inizio della riga compaiono anche il suo nominativo e la sua frequenza.
4. Sul panorama: la **freccia rossa (1)** è l'ultimo 599, l'**arancione (2)** il penultimo, la **freccia azzurra vuota «dopo?»** il prossimo probabile. Il tasto **599**, accanto a Contest, accende o spegne questa funzione: spento, niente frecce, niente spot 599 sulla radio e niente analisi dei 599.
5. **Clic sulla riga del Pile Up**: la tua trasmissione (VFO B, split) va sulla frequenza «prossimo». Oppure **clic destro sul panorama** nel punto che preferisci.
6. Chiama con **F2** (il tuo nominativo) e guarda la decodifica: se il DX ti risponde vedi il tuo nominativo nel testo.
7. A fine pileup premi di nuovo **Pile Up** per spegnerlo e spegni lo split.

**Con IC-705, IC-905 e IC-9700** lo skimmer decodifica solo dentro il filtro (circa 3 kHz): Pile Up trova i 599 dei chiamanti solo se sono nel filtro. Usa il filtro CW più largo e tieni il DX sul bordo basso del filtro, così entrano anche le chiamate qualche kHz più su. Lo split usa il VFO B e il tasto SPLIT della radio.

### Tasto SPLIT e riga TX

Accanto a **XIT** c'è il tasto **SPLIT**. Si accende quando lo split è attivo nella radio, anche se l'hai acceso dalla radio.

- **Premilo per accendere lo split**: la trasmissione (VFO B) resta dove l'hai messa con il clic destro sullo skimmer, se è entro 20 kHz; altrimenti va **1 kHz sopra** la ricezione.
- **Premilo di nuovo per spegnere lo split**: si spegne anche l'XIT.
- Con lo split acceso, sotto la frequenza compare una **riga rossa** con la frequenza di trasmissione e lo scarto, per esempio `TX 14027.50 · UP 2.50` (`DOWN` se trasmetti sotto).
- Clic sinistro sullo skimmer o sulla cascata: ricezione. Clic destro: trasmissione.

![Come si leggono le frecce del 599](manual/it/ill-pileup.png)

CWK riconosce anche gli schemi più comuni del DX: **fisso**, **sale**, **scende**, **avanti e indietro** (come in questo esempio).

![Il DX va avanti e indietro](manual/it/v07-599-pattern.png)

## 13. Contest: Invio, macro del contest e numeri progressivi

In contest conta la velocità. Con il tasto **Contest** acceso basta il tasto **Invio** nella casella del nominativo per fare quasi tutto.

### Cosa cambia con Contest acceso

- Il tasto **Contest** è blu.
- I tasti **F1–F8** e **Maiusc + F1–F8** diventano le **macro del contest**, che scrivi in **⚙ › Contest** (capitolo 17). Le macro normali restano salve e tornano quando spegni Contest.
- **Invio** nella casella del nominativo manda la macro giusta.
- `{NR}`, il **numero progressivo**, si manda a tre cifre (001, 002…) e sale **solo dopo il log**.
- Se lo vuoi, i **numeri tagliati**: 0 → T e 9 → N (007 → TT7).

### Il flusso con Invio

| Situazione | Premi Invio e CWK manda | Macro del contest |
|---|---|---|
| Casella del nominativo **vuota** | il **CQ** | F1 (di serie `CQ TEST {MYCALL} {MYCALL}`) |
| Hai scritto il **nominativo** | lo **scambio** | F2 (di serie `{CALL} 5NN {NR}`) |
| Ha risposto, premi ancora Invio | **TU**, il QSO si **registra da solo** e il numero sale | F3 (di serie `TU {MYCALL}`) |

### Passo passo per un contest

1. In **⚙ › Contest** premi **Riporta a 001** per ripartire da 001, e scegli se usare i **numeri tagliati**.
2. Controlla le **macro del contest** (si possono cambiare, capitolo 17). Premi **Salva**.
3. Premi **Contest** sotto la cascata: diventa blu.
4. Clic nella casella **Nominativo** e premi **Invio**: parte il CQ.
5. Quando qualcuno risponde, scrivi il suo nominativo. Mentre scrivi, accanto alla casella compare un **suggerimento** preso dal tuo log e dal database (in grigio), e un avviso **DOPPIO** in rosso se l'hai già collegato su questa banda.

![Nominativo scritto a metà: il suggerimento](manual/it/v07-contest-partial.png)

![Stazione già collegata: DOPPIO](manual/it/v07-contest-dupe.png)

6. Premi **Invio**: parte lo scambio (`{CALL} 5NN 007`).
7. Quando ti ha passato il suo rapporto, premi ancora **Invio**: parte **TU**, il QSO va nel log (Log4OM e cwkey.adi) e il numero sale a 008. La casella si svuota, pronta per il prossimo.
8. Se ti serve una ripetizione usa i tasti: per esempio **F6 AGN?**, **F7 NR?**, **F8 CALL?**, **Maiusc + F1 NR** (`{NR} {NR}`).
9. A fine contest spegni **Contest**: tornano le macro normali.

### Le macro del contest di serie

| Tasto | Nome | Testo |
|---|---|---|
| F1 | CQ | `CQ TEST {MYCALL} {MYCALL}` |
| F2 | Scambio | `{CALL} 5NN {NR}` |
| F3 | TU | `TU {MYCALL}` |
| F4 | (tuo nominativo) | `{MYCALL}` |
| F5 | Suo call | `{CALL}` |
| F6 | AGN? | `AGN?` |
| F7 | NR? | `NR?` |
| F8 | CALL? | `CL?` |
| Maiusc + F1 | NR | `{NR} {NR}` |
| Maiusc + F2 | 5NN | `5NN {NR}` |
| Maiusc + F3 | QRZ? | `QRZ? {MYCALL}` |
| Maiusc + F4 | R | `R` |
| Maiusc + F5 … F8 | (liberi) | da riempire come vuoi |

### Il riquadro CONTEST · CQ WW CW

![Il riquadro Contest](manual/pro/it/pro-contest.png)

Con **Contest** acceso, a destra della lista compare il riquadro **CONTEST · CQ WW CW**:

- **QSO**: i QSO fatti dall'inizio del contest;
- **Molt.**: i moltiplicatori, cioè paesi più zone CQ, contati banda per banda;
- **Rate**: i QSO dell'ultima ora;
- **Punti**: punti per moltiplicatori.

I conti vengono dal log (cwkey.adi). Il tasto **↺** comincia un contest nuovo e azzera il conto. Se accendi Contest più di 4 giorni dopo l'ultima volta, il conto riparte da solo.

Con Contest acceso i nominativi hanno i colori dei moltiplicatori: **verde** paese nuovo, **giallo** solo zona CQ nuova, **bianco** nessun moltiplicatore, **grigio** doppio.

## 14. DX Alert: farsi avvisare quando passa un DX

Aspetti una DXpedition o una stazione rara? Scrivi il suo nominativo in **DX Alert** e CWK ti avvisa appena lo decodifica, **ovunque nello skimmer**.

![DX Alert: il nominativo da cercare](manual/it/v07-dxalert.png)

### Passo passo

1. Premi **DX Alert** (sotto la cascata, o nello skimmer).
2. Si apre una piccola finestra: scrivi il nominativo del DX (per esempio `9A44A`) e premi **OK**.
3. Il tasto diventa **giallo** e mostra **DX Alert 9A44A**.
4. Assicurati che lo skimmer sia acceso (**ON**): è lui che cerca il DX. Con IC-705, IC-905 e IC-9700 il DX deve passare **dentro il filtro** della radio.
5. **Quando CWK decodifica il DX** per la prima volta, nello skimmer:
    - il tasto **DX Alert lampeggia** in giallo;
    - nello skimmer il suo **nominativo lampeggia** rosso e bianco nella **colonna dei nominativi** (il testo decodificato non lampeggia).
6. **Doppio clic sulla sua riga**: la radio va sul DX e passa alla Decodifica.
7. Se accendi anche **Pile Up**, la riga del Pile Up mostra il DX e la sua frequenza, e i 599 del DX stesso non vengono contati come chiamanti.
8. Per cambiare DX premi di nuovo **DX Alert** e scrivi un altro nominativo. Per spegnerlo, cancella il nominativo e premi **OK**: il tasto torna grigio.

Il lampeggio continua finché il DX si sente; se non lo decodifica più per due minuti si ferma e il tasto resta giallo fisso.

### Il riquadro DX ALERT

Quando scrivi un DX in **DX Alert**, a destra compare il riquadro **⚠ DX ALERT** con il nominativo grande. Quando lo skimmer sente il DX il riquadro lampeggia; **un clic** sul riquadro porta la radio sulla sua frequenza.

## 15. Trasmissione e macro

In basso ci sono i tasti **F1–F8**, la riga per scrivere, la casella **Nominativo**, la velocità **WPM**, **Log QSO** e **Stop**.

- **Riga di testo**: scrivi e premi **Invio** per trasmettere.
- **Velocità**: freccette **⌃ ⌄** sopra e sotto il numero, oppure **rotella** sopra la casella WPM: ±1 WPM a ogni clic o scatto.
- **Esc** o **Stop**: ferma subito la trasmissione.
- **F1…F8**: primo banco. **Maiusc + F1…F8**: secondo banco. Tenendo premuto Maiusc i tasti mostrano i nomi del secondo banco.
- Il testo trasmesso scorre in **arancione** sotto il testo ricevuto, in sincrono con quello che va in aria. Clic destro sulla riga arancione per cancellarla.

### Le macro normali di serie

| Tasto | Nome | Testo |
|---|---|---|
| F1 | CQ | `CQ CQ DE {MYCALL} {MYCALL} K` |
| F2 | (tuo nominativo) | `{MYCALL}` |
| F3 | 599 | `599 TU` |
| F4 | 73 | `TU 73 \|SK\|` |
| F5 | Risposta | `{CALL} DE {MYCALL} {MYCALL} K` |
| F6 | Rapporto | `{CALL} DE {MYCALL} TNX FER CALL UR RST {RST} {RST} = OP {NAME} = HW? {CALL} DE {MYCALL} K` |
| F7 | AGN? | `AGN?` |
| F8 | QRZ? | `QRZ? DE {MYCALL} K` |
| Maiusc + F1 | TEST | `TEST {MYCALL} {MYCALL}` |
| Maiusc + F2 | Scambio | `{CALL} 5NN {NR}` |
| Maiusc + F3 | TU | `TU` |
| Maiusc + F4 | R | `R` |
| Maiusc + F5 | NR? | `NR?` |
| Maiusc + F6 | CALL? | `CL?` |
| Maiusc + F7 | QRL? | `QRL?` |
| Maiusc + F8 | Nome/QTH | `{CALL} DE {MYCALL} = NAME {NAME} = HW? {CALL} DE {MYCALL} KN` |

### Modificare le macro normali

![Scheda Macro](manual/it/v07-macro.png)

1. Premi la scheda **Macro**.
2. Ogni riga ha il **nome** (quello che si legge sul tasto) e il **testo** da trasmettere. Nel testo vedi le parole vere: il tuo nominativo al posto di `{MYCALL}`, «NOMINATIVO» al posto di `{CALL}`, «NUMERO» al posto di `{NR}`.
3. Tieni premuto **Maiusc** per vedere e modificare il secondo banco.

![Scheda Macro, secondo banco](manual/it/v07-macro-shift.png)

4. Premi **Salva** per tenere le modifiche, oppure **Annulla** per lasciare tutto com'era. In tutti e due i casi torni alla schermata di prima.

Le macro del contest si cambiano invece in **⚙ › Contest** (capitolo 17).

### Cosa puoi scrivere nelle macro

| Scrivi | Diventa |
|---|---|
| `{MYCALL}` | il tuo nominativo |
| `{CALL}` | il nominativo nella casella in basso |
| `{RST}` | il rapporto (di solito 599) |
| `{NR}` | il numero progressivo a tre cifre (con i numeri tagliati se accesi, solo con Contest acceso) |
| `{NAME}` | il tuo nome |
| <code>&#124;SK&#124;</code> <code>&#124;KN&#124;</code> <code>&#124;AR&#124;</code> <code>&#124;BT&#124;</code> | abbreviazioni con le lettere unite |
| `>` | da quel punto **+2 WPM** |
| `<` | da quel punto **−2 WPM** |

![Velocità con > e <](manual/it/ill-speed.png)

Con `>` e `<` acceleri o rallenti un pezzo della macro; alla fine la velocità torna a quella di base. Esempio: `5NN >TU<` manda «5NN» alla velocità normale e «TU» 2 WPM più veloce.

### Un QSO normale passo passo

1. **Senti la stazione**: portala sulla riga blu (clic sulla traccia o doppio clic nello skimmer).
2. **Prendi il nominativo**: un clic sul nominativo arancione (o doppio clic sulla parola).
3. **Rispondi** con **F5** (Risposta). Se c'è un pileup accendi prima l'**XIT**.
4. **Passa il rapporto** con **F6** (Rapporto) oppure, in un QSO veloce, con **F3** (599 TU).
5. **Registra** con **Ctrl + Invio** (Log QSO) e premi **Log**.
6. **Saluta** con **F4** (TU 73 SK).

## 16. Log QSO, Log4OM e DX cluster

### Log QSO

**Log QSO** (o **Ctrl + Invio**) apre la finestra del QSO con nominativo, frequenza, rapporti, nome e orari. Controlla e premi **Log**: il QSO va a Log4OM (se acceso) e si aggiunge sempre al file **Documenti › CWKey › cwkey.adi**, che si importa in qualunque log. In modalità Contest il QSO si registra da solo con il terzo Invio.

![Log QSO](manual/it/logqso.png)

### Log4OM

CWK parla con Log4OM con lo stesso protocollo UDP di **WSJT-X e JTDX**.

1. In Log4OM apri **Settings › Program Configuration › Software Integration › Connections**.
2. Aggiungi (se non c'è già) una connessione **UDP inbound** di tipo **JT_MESSAGE** sulla porta **2237**, attivala e salva.
3. In CWK › ⚙ › Log e aggiornamenti lascia **Invio UDP** acceso, formato «come WSJT-X/JTDX», indirizzo `127.0.0.1`, porta `2237`.

Il nominativo che scrivi o prendi con un clic compare anche in Log4OM, che cerca i dati della stazione. Con un altro programma di log scegli il formato «ADIF in testo» o importa il file .adi.

### DX cluster sulla cascata

CWK mostra sulla cascata e sul panorama dello skimmer anche i nominativi del **DX cluster**, azzurri con ◆:

- **Con Log4OM**: nelle impostazioni del cluster di Log4OM attiva il **Cluster server** interno e scrivi la sua porta in ⚙ › Skimmer e spot › DX cluster (di serie 7373, indirizzo `127.0.0.1`).
- **Con un cluster in rete**: scrivi indirizzo e porta telnet del nodo; il login è il tuo nominativo.

Il tasto **Cluster** sotto la cascata accende e spegne gli spot, che restano validi 20 minuti. Nell'altra direzione CWK è un piccolo cluster: Log4OM e altri programmi possono collegarsi a `telnet://localhost:7300` e ricevere le stazioni dello skimmer.

<div class="pb"></div>

# Parte 3 — Impostazioni e aiuto

## 17. Le impostazioni (⚙)

Il tasto **⚙** apre le impostazioni, divise in schede. **Salva** tiene le modifiche, **Annulla** le scarta.

### Connessione

![⚙ › Connessione con l'IC-705](manual/ic705/it/ic705-impostazioni.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Tipo di radio** | **Icom IC-705**, **Icom IC-905** oppure **Icom IC-9700**. | Icom IC-705 |
| **Porta USB** | **Automatica (la trovo io)**: CWK prova le porte COM e usa quella dove risponde la radio. Scegli la COM a mano solo se l'automatica non la trova (in Gestione dispositivi è la «IC-705 Serial Port A (CI-V)» o la «IC-905 / IC-9700 Serial Port A (CI-V)»). | Automatica |
| **Offset XVTR 1,2 … 241 GHz** | Una riga per banda: la spunta (la banda compare accanto a XVTR), l'offset del tuo transverter in MHz (libero, anche coi decimali) e l'IF, 2m o 70cm (capitolo 7). | Offset comuni con IF 144 |
| **Scheda audio** | **Automatica**: la «USB Audio CODEC» della radio. Scegline un'altra solo se l'automatica sbaglia (per esempio con due radio Icom collegate). | Automatica |
| **Ritardo PTT → CW (ms)** | Con IC-705, IC-905 e IC-9700 il ritardo si regola nella radio (BK-IN Delay). | 30 |

### Stazione

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Lingua** | Automatica, Italiano, English, Español, Français, Русский o Deutsch. Vale dal prossimo avvio. | Automatica |
| **Il mio nominativo** | Va nelle macro al posto di `{MYCALL}`, nel log e nel login del cluster. | — |
| **Le mie zone (CQ, ITU)** | Si riconoscono da sole dal nominativo. | dal nominativo |
| **Il mio nome** | Va nelle macro al posto di `{NAME}`. | — |
| **Rapporto** | Va nelle macro al posto di `{RST}`. | 599 |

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

Numero progressivo (`{NR}`), **Riporta a 001**, numeri tagliati (0 → T, 9 → N) e le **macro del contest** F1–F8 e Maiusc + F1–F8 (capitolo 13).

### Log e aggiornamenti

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Invio UDP** / **Formato** / **Indirizzo** / **Porta** | Manda il QSO al programma di log (Log4OM, come WSJT-X/JTDX) su `127.0.0.1:2237`. | acceso |
| **File ADIF** | Dove si aggiunge ogni QSO. Vuoto = Documenti › CWKey › cwkey.adi. | vuoto |
| **Registro per lo sviluppatore** | **Apri la cartella del registro** e **Copia rapporto** (capitolo 20). | — |
| **Rivedi le finestre** | **Configurazione iniziale…** e **Finestra contributo…** | — |

## 18. Tasti rapidi e uso del mouse

| Tasto o gesto | Cosa fa |
|---|---|
| F1…F8 | macro del primo banco (con Contest acceso: macro del contest) |
| Maiusc + F1…F8 | macro del secondo banco |
| Invio nella riga di testo | trasmette il testo scritto |
| Invio nella casella Nominativo (Contest acceso) | CQ, poi scambio, poi TU e log |
| Esc | ferma la trasmissione |
| Ctrl + Invio | Log QSO |
| Ctrl + Canc | pulisce lo schermo di decodifica |
| Ctrl + «+» / «−» / 0 | ingrandisce / rimpicciolisce / grandezza normale |
| Clic sulla cascata | la radio va su quel segnale |
| Rotella sulla cascata | velocità (Ctrl: intensità, Maiusc: bianco) |
| Clic sulla targhetta XIT | XIT acceso / spento |
| Freccette ⌃ ⌄ o rotella su XIT | ±10 Hz (Maiusc + rotella: ±1 Hz) |
| Clic destro su XIT | cambia il segno dello split |
| Freccette ⌃ ⌄ o rotella su WPM | ±1 WPM |
| Clic sul panorama dello skimmer | ascolto su VFO A |
| Clic destro sul panorama | trasmissione in split su VFO B |
| Rotella sul panorama | zoom |
| Clic sulla riga del Pile Up | trasmissione sulla frequenza «prossimo» |
| Doppio clic su una riga dello skimmer | va su quella stazione e apre la Decodifica |
| Clic su un nominativo arancione | lo copia nella casella Nominativo |
| Doppio clic su una parola | controllo con cty.dat e copia se è un nominativo |
| Clic destro sulla riga arancione del TX | cancella lo storico trasmesso |
| Rotella o clic su ◐ | trasparenza dello sfondo |

## 19. Problemi comuni

- **Pallino grigio, «IC-705 non trovato»**: il **USB Driver** di Icom è installato? Il cavo è un cavo **dati** (non solo di ricarica) ed è nella presa **[micro USB]**? La radio è accesa? Nessun altro programma (logger, WSJT-X, RS-BA1…) deve tenere aperta la porta COM. Prova a scegliere a mano la COM della «IC-705 Serial Port A (CI-V)» in **⚙ › Connessione**.
- **IC-905 non trovato**: il cavo **USB-C** va nel **controller** (RC-905), con il **USB Driver** dell'IC-905 installato; in **⚙ › Connessione** deve essere scelto **Icom IC-905**.
- **IC-9700 non trovato**: cavo nella presa **[USB]** sul retro, **USB Driver** dell'IC-9700 installato, e in **⚙ › Connessione** scelto **Icom IC-9700**.
- **Col transverter la frequenza è sbagliata di poco**: correggi l'offset della banda in **⚙ › Connessione** (Offset XVTR) (capitolo 7).
- **La radio non si trova dopo aver cambiato l'indirizzo CI-V**: CWK la cerca anche con altri indirizzi; se non basta rimetti nella radio **CI-V Address = A4h** (IC-705), **ACh** (IC-905) o **A2h** (IC-9700).
- **Frequenza giusta ma niente decodifica**: nella radio **MENU › SET › Connectors › USB AF/IF Output** (IC-905: **USB/AV-OUT AF/IF Output**) **› Output Select = AF**. In Windows controlla **Impostazioni › Privacy › Microfono › Consenti alle app desktop di accedere al microfono = Attivato**. In **⚙ › Connessione › Scheda audio** prova a scegliere a mano la «USB Audio CODEC».
- **Il pallino è arancione**: la radio non è in CW. CWK la mette in CW al collegamento; se la cambi a mano, rimettila in CW.
- **Il panorama dello skimmer è vuoto**: aspetta qualche secondo dopo il collegamento; se resta vuoto, scollega e ricollega con **Scollega / Collega**.
- **Lo skimmer non trova le stazioni che sento più in là**: è normale con IC-705, IC-905 e IC-9700, decodifica solo dentro il filtro (capitolo 1). Gira la manopola per portarle nel filtro.
- **Le macro non trasmettono**: controlla che la radio sia in CW. Se il break-in è spento CWK accende da solo il SEMI (lo scrive in alto); se non trasmette ancora, metti **BK-IN** su SEMI o FULL a mano.
- **La trasmissione taglia il primo punto**: aumenta il **BK-IN Delay** nella radio.
- **Il testo decodificato è pieno di lettere a caso**: la stazione è troppo debole o c'è QRM; stringi il filtro della radio, oppure lascia acceso **Trust** nello skimmer.

## 20. Segnalare un problema e mandare il registro

Il modo più veloce per far sistemare un problema è mandare allo sviluppatore il **registro** di CWK, un file di testo in cui CWK scrive tutto quello che succede con la radio.

| Sistema | Cartella | File |
|---|---|---|
| Windows | `C:\Users\<nome>\Documents\CWKey` | **cwkey-log_…txt** |

A ogni avvio CWK apre un registro nuovo, con **nominativo, radio, data e ora** nel nome, per esempio `cwkey-log_IZ0JNY_IC-705_2026-12-04_1325.txt`: chi lo riceve capisce subito di chi è e quando. CWK tiene gli **ultimi 10** e cancella i più vecchi.

Non devi cercarlo: in **⚙ › Log e aggiornamenti** premi **Apri la cartella del registro**; il più recente è quello con data e ora più alte.

1. **Riproduci il problema**, così finisce nel registro.
2. Passa il mouse sul **pallino** e annota il messaggio.
3. In ⚙ › Log e aggiornamenti premi **Copia rapporto**: versione, sistema, radio e ultime righe del registro vanno negli appunti. Incollale (Ctrl + V) in un messaggio.
4. **Chiudi CWK** e allega il **registro più recente** a una segnalazione su <https://github.com/IZ0JNY/CWKey/issues>, oppure mandalo a IZ0JNY.
5. Scrivi la **radio** (IC-705, IC-905 o IC-9700, con la versione del firmware), il **sistema** (Windows 10, Windows 11), la **versione di CWK** (in ©) e **cosa hai fatto** prima del problema.

### Registro dettagliato

In **⚙ › Log e aggiornamenti** c'è la casella **Registro dettagliato**. Accesa, nel registro finiscono anche ogni nominativo letto dallo skimmer (frequenza, dB, WPM e testo), ogni spot mandato sulla porta Telnet, i programmi che si collegano alla porta spot e i cambi di stato della radio. Serve solo per le prove: accendila quando lo sviluppatore te lo chiede e spegnila dopo.

## 21. Sostenere CWK

CWK nasce dalla passione per il CW. Se ti è utile, un contributo aiuta Ivan IZ0JNY e Yasu JI0VIF a continuare a svilupparlo.

<div class="donate"><a class="pp free" href="https://paypal.me/IZ0JNY">Contributo con PayPal (a piacere)</a></div>

Nel programma la stessa finestra si apre da **©** (crediti) e da **⚙ › Log e aggiornamenti › Finestra contributo…**

In fondo alla finestra contributo e nei crediti c'è la lista dei **Sostenitori**, chi ha già contribuito: grazie! La lista c'è anche nella finestra di benvenuto e CWK la aggiorna da solo da GitHub a ogni avvio.

Grazie! 73 de IZ0JNY.


---

CWK è fornito senza garanzie. Sviluppato da Ivan IZ0JNY, Yasu JI0VIF e Daniel DA6NEL, con IC8TEM (parti da IP-TRX-CTRL). DeepCW è di e04 (licenza MIT, <https://github.com/e04/web-deep-cw-decoder>). Il collegamento in rete segue il protocollo Icom documentato da wfview (W6EL e M0VSE, GPL-3.0, <https://gitlab.com/eliggett/wfview>). cty.dat è di AD1C (<https://www.country-files.com>). Le schermate di CWK for IC-705 / IC-905 / IC-9700 sono fatte con una radio simulata; alcuni ritagli vengono dalle altre versioni di CWK e possono avere piccole differenze. Per domande e problemi contattaci: <https://github.com/IZ0JNY/CWKey/issues> · ivan@iz0jny.it · gruppo Telegram <https://t.me/CWKeySupport>
