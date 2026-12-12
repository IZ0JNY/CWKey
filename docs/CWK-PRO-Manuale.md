# CWK PRO 1.4 — Manuale d'uso

**La famiglia CWK PRO: CWK for EESDR (SunSDR, SunSDR MB1), CWK for ICOM (IC-7610, IC-7760, IC-7300) e CWK for Flex (FlexRadio). Decodificatore, skimmer e keyer CW con il motore potenziato.**

Versione 1.4 · Sviluppato da Ivan IZ0JNY e Yasu JI0VIF, con IC8TEM · Decodifica DeepCW di e04 · <https://github.com/IZ0JNY/CWKey>

![CWK for EESDR 1.4 in modalità Skimmer](manual/pro/it/pro-skimmer.png)

<div class="toc" markdown="1">

**Indice**

**Parte 1 — Per cominciare**

1\. La famiglia CWK PRO: un programma per ogni radio  
2\. Le novità della 1.4  
3\. Installazione  
4\. La prima apertura: benvenuto, lingua, contributo  

**Parte 2 — Collegare la radio**

5\. CWK for EESDR: collegare un SunSDR con ExpertSDR3 (TCI)  
6\. CWK for EESDR: collegare un SunSDR MB1 (TCI + CAT per l'amplificatore SPE)  
7\. CWK for ICOM: collegare un IC-7610 o un IC-7760 (USB)  
8\. CWK for ICOM: collegare un IC-7300 (USB)  
9\. CWK for Flex: collegare un FlexRadio (SmartSDR)  
10\. La finestra di CWK in un colpo d'occhio  

**Parte 3 — Le modalità operative**

11\. Modalità Decode: ascoltare e decodificare una stazione  
12\. Modalità Skimmer: tutta la banda in un colpo d'occhio  
13\. Modalità Pile Up: lavorare un DX in split  
14\. Modalità Contest: Invio, macro del contest e numeri progressivi  
15\. DX Alert: farsi avvisare quando passa un DX  
16\. AUTO: QSO CW guidati (solo CWK for EESDR)  
17\. Trasmissione e macro  
18\. Log QSO, Log4OM e DX cluster  

**Parte 4 — Le impostazioni radio per radio**

19\. CWK for EESDR: impostazioni per SunSDR con ExpertSDR3 (TCI)  
20\. CWK for EESDR: impostazioni per SunSDR MB1  
21\. CWK for ICOM: impostazioni per IC-7610 / IC-7760  
22\. CWK for Flex: impostazioni per FlexRadio (SmartSDR)  

**Parte 5 — Altro**

23\. Finestra trasparente, colore dello sfondo e zoom  
24\. Tasti rapidi e uso del mouse  
25\. Problemi comuni  
26\. Segnalare un problema e mandare il registro  
27\. Sostenere CWK  
28\. Più copie di CWK sullo stesso PC  

</div>

<div class="pb"></div>

<div class="pb"></div>

# Parte 1 — Per cominciare

## 1. La famiglia CWK PRO: un programma per ogni radio

Dalla 1.4 CWK non è più un unico programma per tutte le radio. È una **famiglia di tre programmi**, uno per ogni marca di radio. Ognuno mostra solo quello che serve alla sua radio: è più semplice da installare e da usare, e sfrutta meglio quello che la radio sa fare.

Tutti e tre hanno lo stesso cuore (**CWK Core**): decodifica DeepCW con il **motore potenziato**, skimmer, macro, Contest, Pile Up, DX Alert e log. Questo manuale li descrive insieme. Dove qualcosa vale solo per un programma, il titolo del capitolo lo dice.

| Programma | Radio | File da scaricare | Cartella di installazione |
|---|---|---|---|
| **CWK for EESDR** | SunSDR2 DX / PRO / QRP con ExpertSDR3 (TCI), SunSDR MB1 | **CWK-EESDR-Setup.exe** (oppure CWK-EESDR.zip) | C:\Program Files\CWK EESDR |
| **CWK for ICOM** | Icom IC-7610, IC-7760, IC-7300 | **CWK-ICOM-Setup.exe** (oppure CWK-ICOM.zip) | C:\Program Files\CWK ICOM |
| **CWK for Flex** | FlexRadio serie 6000 e 8000, Aurora (SmartSDR) | **CWK-Flex-Setup.exe** (oppure CWK-Flex.zip) | C:\Program Files\CWK Flex |

Scarica **solo il programma della tua radio**. Se hai radio di marche diverse puoi installarne più di uno: ognuno ha la sua cartella e non disturba gli altri.

> **Yaesu FTDX10 e Thetis (Hermes Lite 2, ANAN, Red Pitaya)**: per ora non c'è un programma CWK PRO per queste radio. Continua a usare **CWKey 1.2**, che funziona come prima.

### Cosa resta uguale a CWKey 1.2

- **Impostazioni**, **macro** e **log dei QSO** (cwkey.adi) sono quelli di CWKey 1.2: chi arriva dalla 1.2 ritrova tutto, senza rifare niente.
- Le registrazioni, il log e il database dei nominativi restano in **Documenti › CWKey**.
- Il funzionamento di Decode, Skimmer, Pile Up, Contest, DX Alert e delle macro è lo stesso.

### Le versioni

Il numero di versione si vede nel **titolo della finestra**, per esempio «CWK for ICOM 1.4 · sviluppato da Ivan IZ0JNY e Yasu JI0VIF». I nomi dei file invece sono **sempre gli stessi** (CWK-EESDR-Setup.exe, CWK-ICOM-Setup.exe, CWK-Flex-Setup.exe): la versione nuova si installa sopra la vecchia.

## 2. Le novità della 1.4

### Il motore potenziato (tutti e tre i programmi)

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

### Come decodifica DeepCW

![Come lavora DeepCW](manual/it/ill-deepcw.png)

DeepCW (di e04) non conta le lunghezze di punti e linee come i decodificatori classici: trasforma l'audio in un'immagine (spettrogramma) e una rete neurale la «legge». Per questo sbaglia molto meno con rumore, QSB, manipolazione a mano irregolare e stazioni vicine. Il prezzo è un ritardo di circa **2 secondi**: le ultime lettere compaiono prima in grigio e poi diventano bianche quando sono sicure. Se preferisci la risposta immediata puoi passare al motore **classico** in ⚙ › Decodifica.

## 3. Installazione

CWK PRO gira su **Windows 10 e 11 a 64 bit**.

### Con l'installer (consigliato)

1. Scarica il file del tuo programma: **CWK-EESDR-Setup.exe**, **CWK-ICOM-Setup.exe** oppure **CWK-Flex-Setup.exe** (capitolo 1).
2. Fai doppio clic sul file. Se Windows mostra «Windows ha protetto il PC», premi **Ulteriori informazioni › Esegui comunque**.
3. Scegli la lingua dell'installazione e accetta la licenza.
4. Se vuoi, spunta **Icona sul desktop**. Premi **Installa**.
5. Alla fine lascia spuntato **Avvia CWK for …** e premi **Fine**.

L'installer mette il programma **sempre nella stessa cartella** (per esempio **C:\Program Files\CWK EESDR**) e crea l'icona nel menu Start. Per aggiornare basta installare la versione nuova sopra la vecchia: **impostazioni, macro e log restano**. Se il programma è aperto, l'installer lo chiude da solo.

Visto che la cartella non cambia mai, puoi far partire CWK da solo all'avvio di Windows: copia l'icona del menu Start nella cartella **Esecuzione automatica** (tasti **Windows + R**, scrivi `shell:startup`, Invio).

### Senza installare (zip)

1. Scarica **CWK-EESDR.zip**, **CWK-ICOM.zip** oppure **CWK-Flex.zip**.
2. Apri lo zip ed estrai il file **.exe** in una cartella a tua scelta.
3. Fai doppio clic sul file .exe.

### Driver per le radio Icom

Per CWK for ICOM servono i driver di Icom: il **USB Driver** (porta CI-V e audio) e, per IC-7610 e IC-7760, il driver IQ del pacchetto «USB I/Q Package for HDSDR». Installali **prima** di collegare i cavi (capitolo 7). Se manca il driver IQ, CWK for ICOM lo dice all'avvio con un pulsante che apre la pagina di Icom.

### Disinstallare

**Impostazioni di Windows › App › CWK for … › Disinstalla**. Impostazioni e log restano sul PC: se reinstalli li ritrovi.

## 4. La prima apertura: benvenuto, lingua, contributo


### La finestra di benvenuto

![Finestra di benvenuto](manual/it/v07-firstrun.png)

La prima volta che apri CWK compare la finestra **Benvenuto in CWK**. Chiede solo due cose:

1. **Il tuo nominativo**. Mentre lo scrivi, sotto compaiono il paese e le tue **zone CQ e ITU**, riconosciute dal prefisso: non devi scriverle tu.
2. **La tua radio**. Ogni programma mostra solo le sue radio: CWK for EESDR **SunSDR con ExpertSDR3 (TCI)** e **SunSDR MB1**; CWK for ICOM **Icom IC-7610 / IC-7760 (USB)** e **Icom IC-7300 (USB)**; CWK for Flex **FlexRadio (SmartSDR)**. Sotto compare in due righe cosa fare sulla radio e il campo che serve:
    - SunSDR e MB1: la **porta TCI** (di serie **40001**, deve essere la stessa di ExpertSDR3);
    - MB1: la porta TCI come sopra; in più CWK accende la porta CAT per l'amplificatore sulla **COM1 a 4800 baud** (porta e velocità si cambiano in ⚙ › Connessione);
    - Flex: niente da scrivere, CWK trova la radio da solo in rete (porta 4992);
    - Icom: niente da scrivere, CWK trova da solo la porta COM del cavo USB (capitolo 7).
3. Premi **Comincia**.

In fondo alla finestra trovi i nomi dei **sostenitori** che aiutano CWK.

Tutto quello che scegli qui si può cambiare dopo con il tasto **⚙**. Per rivedere questa finestra: **⚙ › Log e aggiornamenti › Configurazione iniziale…**

### La lingua

CWK parla **italiano, inglese, spagnolo, francese, russo e tedesco**. In **⚙ › Stazione › Lingua** scegli:

- **Automatica**: la lingua scelta nell'installer; se manca, quella di Windows o del sistema (se non è una delle sei, inglese).
- **Italiano**, **English**, **Español**, **Français**, **Русский** o **Deutsch**: sempre quella lingua.

La nuova lingua vale **dal prossimo avvio** di CWK.

### La finestra del contributo

![Finestra del contributo](manual/it/v07-support.png)

Dopo un po' che lo usi (più di 5 usi del tasto Contest, oppure un mese) compare una volta la finestra del **contributo volontario**: se ti piace puoi mandare un piccolo contributo con il pulsante **Contributo con PayPal (a piacere)**, oppure chiuderla. Con **Non mostrare più** non torna. Non blocca niente e il programma funziona tutto in ogni caso. Si può riaprire da **⚙ › Log e aggiornamenti › Finestra contributo…** (capitolo 27).

<div class="pb"></div>

# Parte 2 — Collegare la radio

## 5. CWK for EESDR: collegare un SunSDR con ExpertSDR3 (TCI)


![Schema dei collegamenti con un SunSDR](manual/it/ill-schema.png)

- **ExpertSDR3 ↔ CWK (TCI, porta 40001)**: l'unico collegamento indispensabile. Da qui arrivano audio di ricezione, flusso IQ per lo skimmer, frequenza, modo e pitch. Nell'altra direzione CWK manda il CW da trasmettere, lo split (XIT) e gli spot da disegnare sul panorama.
- **CWK → Log4OM (UDP 2237)**: facoltativo. Il nominativo che stai lavorando e i QSO registrati.
- **Log4OM → CWK (telnet 7373)**: facoltativo. Gli spot del DX cluster sulla cascata.
- **CWK → altri programmi (telnet localhost:7300)**: facoltativo. CWK fa da piccolo DX cluster con le stazioni dello skimmer.

### Passo 1 — Attiva il TCI in ExpertSDR3

1. In ExpertSDR3 apri **Options › TCI**.
2. Metti la spunta su **Enable**. La porta di serie è **40001**: lasciala così, oppure annota quella che c'è.
3. Se CWK gira su un altro computer, annota l'indirizzo IP del PC con ExpertSDR3 (per esempio `192.168.1.20`).

### Passo 2 — Metti la radio in CW

Scegli il modo **CW** (CWU o CWL) e un filtro CW normale. CWK legge da solo frequenza, modo e **pitch**, che prende dal centro del filtro di ricezione.

### Passo 3 — Scegli la radio in CWK

Nella finestra di benvenuto (o in **⚙ › Connessione**) scegli **SunSDR con ExpertSDR3 (TCI)**. Se ExpertSDR3 è sullo stesso PC lascia l'indirizzo `127.0.0.1`; altrimenti scrivi l'IP annotato al passo 1. La porta deve essere uguale a quella di ExpertSDR3. Premi **Salva**.

### Passo 4 — Controlla il pallino

Il **pallino** in alto a sinistra dice com'è il collegamento:

| Pallino | Significato | Cosa fare |
|---|---|---|
| **verde** | radio collegata e in CW | niente, è tutto a posto |
| **arancione** | collegata, ma non in CW (o ancora in attesa) | metti la radio in CW |
| **rosso** | stai trasmettendo | — |
| **grigio** | non collegata | controlla il TCI, indirizzo e porta; con due PC anche il firewall |

Quando non è collegata, accanto al pallino compare una frase che spiega cosa controllare. **Passa il mouse sopra** per l'aiuto completo.

### Passo 5 — Prova la decodifica e la trasmissione

1. Sintonizza una stazione CW e portala sulla **riga blu** della cascata (manopola di ExpertSDR3 o clic sulla traccia nella cascata di CWK). Dopo un paio di secondi il testo compare sotto.
2. Metti la potenza bassa o un carico fittizio. Scrivi `TEST` nella riga in basso e premi **Invio**: la radio trasmette e il testo scorre in arancione. **Esc** o **Stop** fermano subito.
3. Se l'amplificatore o il relè d'antenna commutano in ritardo, aumenta **Ritardo PTT → CW** in ⚙ › Connessione (di serie 30 ms).

## 6. CWK for EESDR: collegare un SunSDR MB1 (TCI + CAT per l'amplificatore SPE)


La **MB1** si collega a CWK esattamente come le altre SunSDR, con il **TCI** di ExpertSDR3 (capitolo 5, passi 1–5). In più CWK ha una **porta CAT** che emula una radio **Kenwood** su una porta seriale **COM** del retro della MB1. Serve agli apparati che leggono frequenza e modo da un cavo seriale, prima di tutto gli **amplificatori** come lo **SPE Expert 1K o 1.5K**, che così cambiano banda da soli quando cambi banda su ExpertSDR3. La frequenza arriva da ExpertSDR3 con il TCI e CWK la passa sulla porta COM: non serve nessun altro programma.

![Connessione con la MB1](manual/it/v07-set-mb1.png)

### Passo 1 — Il cavo

Collega con un **cavo seriale** una porta **COM** del retro della MB1 alla presa **CAT** dell'amplificatore. Per sapere che numero ha la porta in Windows: tasto destro su **Start › Gestione dispositivi › Porte (COM e LPT)**.

### Passo 2 — Le impostazioni in CWK

1. Apri **⚙ › Connessione** e in **Tipo di radio** scegli **SunSDR MB1**.
2. Sotto il collegamento TCI compare la sezione **CAT Kenwood su porta COM (amplificatore, solo MB1)**:

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Porta CAT** | spunta **accesa (emula una radio Kenwood)** per aprire la porta | accesa se hai scelto la MB1 nella finestra di benvenuto |
| **Porta COM** | la porta del cavo: COM1…COM4 e le altre trovate nel PC | COM1 |
| **Velocità (baud)** | da 1200 a 115200; sempre 8 bit, nessuna parità, 1 bit di stop (8N1), senza controllo di flusso | 4800 |
| **Radio emulata** | TS-2000 (ID019), TS-480 (ID020), TS-590S (ID021) o TS-590SG (ID023): scegli quella che l'apparato si aspetta | TS-2000 |
| **Invio automatico** | manda la frequenza di trasmissione (comando `IF;`; con split o XIT quella del VFO B) di continuo: ogni mezzo secondo e subito a ogni cambio di frequenza, modo o banda, per gli apparati che ascoltano senza fare domande | acceso |

3. Premi **Salva**: la porta si apre subito.

### Passo 3 — L'amplificatore

Nel menu dell'amplificatore, per la porta CAT collegata, scegli **KENWOOD** e la **stessa velocità** messa in CWK (per esempio 4800). Poi cambia banda su ExpertSDR3: l'amplificatore deve seguirla.

### Cosa capisce la porta CAT

CWK risponde ai comandi Kenwood più usati: **FA** e **FB** (frequenza dei VFO A e B), **IF** (stato completo), **MD** (modo), **ID** (modello), **TX**/**RX**, **FT**/**FR** (VFO di trasmissione e ricezione), **AI** (informazioni automatiche), **KS** (velocità CW), **KY** (testo CW), **SM** (S-meter) e **PS** (accensione).

### Se non funziona

- **L'amplificatore non cambia banda**: controlla che la porta CAT sia accesa e che porta COM e velocità siano le stesse dell'amplificatore, impostato su KENWOOD. Il pallino in alto deve essere verde: senza TCI la frequenza non arriva.
- **La porta non si apre**: un altro programma la sta usando: chiudilo, oppure scegli un'altra COM.
- **Il numero della COM non c'è nell'elenco**: guarda in Gestione dispositivi se Windows la vede; un adattatore USB-seriale compare con il suo numero dopo averlo collegato.
- **ExpertSDR3 ha SDR/PC/SPK in grigio** (niente audio sulla MB1): è un problema del driver audio del PC, non di CWK. Sulle schede Realtek installa il driver Realtek HD classico e disattiva l'audio Intel del monitor (Intel Display Audio).

## 7. CWK for ICOM: collegare un IC-7610 o un IC-7760 (USB)


CWK si collega all'**IC-7610** e all'**IC-7760** con **due cavi USB**, senza cavi audio, senza schede audio virtuali e senza HDSDR:

- il **cavo CI-V** porta frequenza, modo, split, velocità e pitch CW, e le **macro** che la radio trasmette con il suo keyer;
- il **cavo IQ (USB 3.0)** porta il segnale IQ della radio (1,92 MHz): da qui CWK ricava **l'audio del decodificatore** e lo **skimmer** a 48, 96 o 192 kHz.

![Come si collega CWK a un Icom IC-7610 o IC-7760](manual/it/ill-schema-icom.png)

### Le prese e i cavi

| | IC-7610 | IC-7760 |
|---|---|---|
| **Cavo CI-V** (frequenza, modo, macro) | presa **[USB 1]** sul retro, cavo USB A-B | presa **[USB B]** sul retro del **controller**, cavo USB A-B |
| **Cavo IQ** (decodifica e skimmer) | presa **[USB 2]** sul retro, **cavo USB 3.0** | presa **[USB]** sul retro del **deck RF**, **cavo USB 3.0** |
| **Porta del PC per l'IQ** | **USB 3.0** (di solito blu), senza hub | **USB 3.0**, senza hub |
| **Indirizzo CI-V di fabbrica** | 98h | B2h |
| **Driver Icom** | «USB Driver» + «IC-7610 USB I/Q Package for HDSDR» | «USB Driver» + «IC-7760 USB I/Q Package for HDSDR» |

Il cavo IQ deve essere **USB 3.0** e andare in una **porta USB 3.0** del PC: con USB 2.0 l'IQ a 1,92 MHz non passa. Icom sconsiglia gli **hub USB**: usa una porta del PC e un cavo corto.

### Passo 1 — Installa i driver Icom (prima di collegare i cavi)

1. Dal sito Icom (Supporto › Download, cerca la tua radio) scarica e installa **USB Driver**: crea la porta COM del CI-V.
2. Scarica e installa il **USB I/Q Package for HDSDR** della tua radio (**IC-7610** o **IC-7760**): contiene il driver **FTDI D3XX** della presa IQ. CWK **non usa HDSDR**: il pacchetto serve solo per il driver. Se l'installazione chiede HDSDR, installalo prima (è gratuito).
3. Collega i cavi **solo a installazione finita**, come chiede Icom. Sull'IC-7760 **spegni il controller** prima di collegare o staccare il cavo USB.
4. In **Gestione dispositivi**, sotto **Porte (COM e LPT)**, compare la porta COM della radio (sull'IC-7760 è «IC-7760 Serial Port A (CI-V)»).

### Passo 2 — Prepara la radio

1. **MENU › SET › Connectors › CI-V**:
    - **CI-V USB Baud Rate** (IC-7760: **CI-V Baud Rate**): **Auto**;
    - **CI-V Address**: lascia quello di fabbrica (**98h** IC-7610, **B2h** IC-7760). Se l'hai cambiato CWK lo trova lo stesso;
    - **CI-V Transceive**: **ON**;
    - **CI-V USB Echo Back** (IC-7760: **CI-V USB (A) Echo Back**): **OFF**.
2. Metti la radio in **CW**.
3. Accendi il **break-in**: tasto **BK-IN** su **SEMI** o **FULL**. Senza break-in la radio non va in trasmissione da sola con le macro.
4. Il ritardo tra PTT e primo segno e il pitch si regolano **nella radio** (BK-IN Delay, CW Pitch): CWK legge il pitch e la velocità del keyer dalla radio.

### Passo 3 — Scegli la radio in CWK

![⚙ › Connessione con un Icom](manual/it/v08-set-icom.png)

Nella finestra di benvenuto, oppure in **⚙ › Connessione › Tipo di radio**, scegli **Icom IC-7610 / IC-7760 (USB)**:

| Impostazione | A cosa serve |
|---|---|
| **Porta USB** | Lascia **Automatica (la trovo io)**: CWK prova le porte COM e le velocità e usa quella dove risponde la radio. Dall'indirizzo CI-V capisce anche il modello (98h IC-7610, B2h IC-7760). Scegli una COM a mano solo se vuoi fissarla. |

Premi **Salva**.

### Passo 4 — Controlla e prova

| Pallino | Con un Icom | Cosa fare |
|---|---|---|
| **grigio** | radio non trovata sulle porte COM | cavo CI-V sulla presa giusta? «USB Driver» installato? porta usata da un altro programma? |
| **arancione** | collegato, ma la radio non è in CW | metti la radio in CW |
| **verde** | collegato e in CW | tutto a posto |
| **rosso** | stai trasmettendo | — |

Passa il mouse sulla frequenza in alto: compare il modello trovato e la porta, per esempio «IC-7610 via CI-V COM5 115200».

1. Sintonizza una stazione CW: compare nella cascata e sotto il testo. **L'audio del decodificatore arriva dal cavo IQ**: senza il cavo USB 3.0 CWK comanda la radio e trasmette le macro, ma non decodifica.
2. Apri lo **Skimmer**: si centra sulla **frequenza del ricevitore Main** e copre 48, 96 o 192 kHz. Quando muovi il VFO il panorama **resta fermo** e le stazioni decodificate restano in lista; si ricentra solo quando il VFO esce dal panorama. Gli ultimi kHz ai due bordi non si usano, perché lì il segnale ridotto da 1,92 MHz cala.
3. Prova la trasmissione con poca potenza: le macro partono con il keyer della radio. Se non trasmette controlla **BK-IN** (SEMI o FULL) e il modo CW.
4. **Chiudi HDSDR** se è aperto: la presa IQ la può usare **un programma alla volta**.

### Cosa cambia con un Icom

| Funzione | SunSDR / MB1 (ExpertSDR3) | Icom IC-7610 / IC-7760 |
|---|---|---|
| Collegamento | TCI, porta 40001 | CI-V sulla porta COM del cavo USB, trovata da sola |
| Audio per il decodificatore | flusso audio del TCI | ricavato dall'**IQ** sulla frequenza del VFO |
| Skimmer | flusso IQ del TCI | IQ a 1,92 MHz dalla presa USB 3.0, ridotto a 48/96/192 kHz |
| Trasmissione | keyer di ExpertSDR3 | **keyer della radio** (testo CI-V, 30 caratteri per volta), con BK-IN acceso |
| Pitch e velocità | da ExpertSDR3 | letti dalla radio |
| XIT / split | VFO B = VFO A + scarto, SPLIT acceso | **SPLIT** della radio; la riga rossa **B TX** sta sulla frequenza di trasmissione che dice la radio |
| Ritardo PTT → CW | in ⚙ di CWK | nella radio (BK-IN Delay) |
| Abbreviazioni unite | tutte | tutte (<code>&#124;SK&#124;</code>, <code>&#124;KN&#124;</code>, <code>&#124;AR&#124;</code>, <code>&#124;BT&#124;</code>) |
| Spot e 599 | sul panorama di ExpertSDR3 | solo in CWK (la radio non riceve spot) |

**IC-7760**: usa la stessa presa IQ e gli stessi comandi dell'IC-7610 (guida Icom «IC-7760 I/Q Output Reference Guide»); cambiano l'indirizzo CI-V (B2h) e le prese. CWK è stato provato su IC-7610 e IC-7760 veri.

### La barra dei comandi di CWK for ICOM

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

## 8. CWK for ICOM: collegare un IC-7300 (USB)


Con l'**IC-7300** basta **un cavo USB** sulla presa **[USB]** dietro la radio. Il **USB Driver** di Icom crea la porta COM del CI-V e la scheda audio **USB Audio CODEC**.

> L'IC-7300 non ha l'uscita IQ: la decodifica e lo skimmer funzionano sulle stazioni **dentro il filtro della radio** (circa 3 kHz). Il panorama in CWK è lo **scope della radio**, con i tasti di ampiezza ±10, 25, 50 e 100 kHz.

### Passo passo

1. Installa il **USB Driver** dal sito Icom (Supporto › Download), collega il cavo e accendi la radio.
2. Nella radio: **MENU › SET › Connectors › CI-V**: **CI-V USB Port** = *Unlink from [REMOTE]* e **CI-V USB Baud Rate** = *115200*. In **Connectors**: **ACC/USB Output Select** = *AF*.
3. In CWK apri **⚙ › Connessione** e in **Tipo di radio** scegli **Icom IC-7300 (USB)**.
4. **Porta USB**: lascia **Automatica** (CWK trova da solo la porta dove risponde la radio).
5. **Scheda audio**: lascia **Automatica** (la «USB Audio CODEC» della radio); scegline una solo se l'automatica sbaglia.
6. Premi **Salva**. Al collegamento CWK mette la radio in CW. Le macro partono dal keyer della radio.

## 9. CWK for Flex: collegare un FlexRadio (SmartSDR)


CWK si collega ai **FlexRadio serie 6000 e 8000** con **SmartSDR v3 o v4**, in rete, con l'**API di SmartSDR** (porta 4992). Tutto il resto del manuale vale anche per il Flex; qui ci sono la configurazione e le differenze. Le procedure sono quelle provate su un **FLEX-8600** con **SmartSDR v4.2**.

![Come si collega CWK a un FlexRadio](manual/it/ill-schema-flex.png)

### Passo 1 — Prepara SmartSDR

1. Accendi la radio e apri **SmartSDR** (o usa il **Maestro**). Deve restare aperto: CWK lavora sulle sue slice.
2. Metti in **CW** la slice che vuoi usare, di solito quella con la **TX** (scritta TX rossa).
3. Accendi il **break-in** (QSK o semi break-in) nel pannello CW: CWK trasmette con il **CWX** della radio e senza break-in il CWX non va in trasmissione.
4. Imposta in SmartSDR il **pitch CW** che preferisci: CWK lo legge da lì.

Non serve il programma **SmartSDR DAX**: CWK chiede alla radio audio e IQ direttamente in rete. Se SmartSDR DAX è aperto può occupare il **canale DAX 1**: chiudilo, oppure in ⚙ scegli il canale **2**.

### Passo 2 — Abilita CWK nel firewall di Windows (obbligatorio)

Audio e IQ del Flex arrivano in **UDP**. Con la rete di Windows impostata come **Pubblica** il firewall li blocca: il pallino diventa verde ma cascata e skimmer restano vuoti.

![Consentire CWK nel firewall di Windows (simulato)](manual/it/ill-firewall.png)

1. Trova **CWK-Flex.exe**: clic destro sull'icona di CWK › **Apri percorso file**.
2. Premi **Start**, scrivi **Consenti app attraverso Windows Firewall** e aprilo.
3. Premi **Modifica impostazioni**.
4. Premi **Consenti un'altra app…** › **Sfoglia…**, scegli **CWK-Flex.exe** e premi **Aggiungi**.
5. Nell'elenco spunta per **CWK** **tutte e due** le caselle: **Privata** e **Pubblica**.
6. Premi **OK** e **riavvia CWK**.

Se Windows mostra da solo l'avviso «Windows Defender Firewall ha bloccato alcune funzionalità», spunta reti private **e** pubbliche e premi **Consenti accesso**.

### Passo 3 — Scegli la radio in CWK

![Connessione con un FlexRadio](manual/it/v07-set-flex.png)

Apri **⚙ › Connessione** e in **Tipo di radio** scegli **FlexRadio (SmartSDR)**:

| Impostazione | A cosa serve |
|---|---|
| **Indirizzo della radio** | Lascialo **vuoto**: CWK trova la radio sulla rete di casa. Scrivi l'IP solo se la radio è su un'altra rete o non viene trovata. |
| **Porta** | **4992**, la porta dell'API di SmartSDR. Non cambiarla. |
| **Slice** | **Automatica (slice TX)** segue la slice con la TX. Oppure scegli una slice fissa da A a H. |
| **Canale DAX** | Il canale su cui arriva l'audio. Lo skimmer usa il DAX IQ con lo stesso numero (1–4). Se il canale 1 è occupato, metti **2**. Con **due operatori** sulla stessa radio ognuno sceglie il **suo** numero (vedi sotto). |

Premi **Salva**.

### Passo 4 — Controlla il pallino e prova

| Pallino | Con un Flex | Cosa fare |
|---|---|---|
| **grigio** | radio non trovata o SmartSDR non raggiungibile | SmartSDR aperto? indirizzo in ⚙? firewall (passo 2)? |
| **arancione** | collegato, ma la slice non è in CW | metti la slice in CW |
| **verde** | collegato e slice in CW | tutto a posto |
| **rosso** | stai trasmettendo | — |

1. Sintonizza una stazione CW: compare nella cascata e sotto il testo.
2. Apri lo **Skimmer**: usa il **DAX IQ** ed è centrato sul **centro del panorama** di SmartSDR, non sulla frequenza della slice.
3. Prova la trasmissione con poca potenza: se non trasmette controlla il **break-in**, la slice con la **TX rossa**, in **Settings › Radio Setup › TX** che **TX Inhibit** sia spento e che l'interlock (**TX REQ**) non blocchi, e che la potenza RF non sia a zero. Il ritardo tra PTT e primo segno si regola in SmartSDR: **Settings › Radio Setup › TX › TX Delay**.

### Due operatori sulla stessa radio (multi-operatore)

Dalla 0.8 due operatori possono usare **lo stesso Flex** ognuno con il suo PC, il suo SmartSDR e il suo CWK (per esempio una stazione multi-operatore con due postazioni, sinistra e destra), senza che un CWK tolga l'IQ all'altro.

1. Su ogni PC apri **SmartSDR** e collegalo alla radio: ogni postazione ha il suo panorama e la sua slice.
2. In SmartSDR assegna a ogni panorama un **DAX IQ diverso**: per esempio **1** alla postazione di sinistra e **2** a quella di destra.
3. In CWK, su ogni PC, apri **⚙ › Connessione** e metti nel **Canale DAX** lo **stesso numero** del DAX IQ della tua postazione (sinistra **1**, destra **2**). Lascia **Slice: Automatica**.
4. Premi **Salva**.

Cosa fa CWK:

- si lega alla postazione SmartSDR **del suo PC** (la riconosce dal nome del computer), non a quella dell'altro operatore;
- con **Slice: Automatica** segue la slice del panorama che ha già il **tuo** DAX IQ;
- **non sposta mai** un panorama che un altro programma sta già ricevendo: lo skimmer dell'altro operatore continua a decodificare.

Se un CWK prende il canale sbagliato, controlla che i due numeri DAX in ⚙ siano diversi e uguali a quelli dei panorami in SmartSDR.

### Pile Up e split con il Flex

Con il Flex lo split è una **vera slice di trasmissione B** sullo stesso panorama, come quando premi **SPLIT** in SmartSDR:

- **Pile Up acceso**: CWK apre il **VFO B** (slice B, in CW, con la TX) **1 kHz sopra** la slice A. Poi la sposti con un clic sulla riga del Pile Up o con il clic destro sul panorama (capitolo 13).
- **Pile Up spento**: CWK chiude la slice B e la trasmissione torna sulla slice A, a meno che l'**XIT** sia acceso.
- **XIT**: usa la stessa slice B, spostata di pochi Hz rispetto alla A. Spegnendo l'XIT con Pile Up acceso, la slice B resta e torna 1 kHz sopra.

Con SunSDR e MB1 il Pile Up funziona come prima (VFO B e SPLIT di ExpertSDR3 quando clicchi la riga).

### Cosa cambia con il Flex

| Funzione | SunSDR / MB1 (ExpertSDR3) | FlexRadio (SmartSDR) |
|---|---|---|
| Collegamento | TCI, porta 40001 | API di SmartSDR, porta 4992, radio trovata da sola |
| Audio per il decodificatore | flusso audio del TCI | flusso DAX in rete |
| Skimmer | flusso IQ del TCI | DAX IQ del panorama (48, 96 o 192 kHz) |
| Trasmissione | keyer di ExpertSDR3 | **CWX** della radio, con break-in acceso |
| Pitch | dal filtro di ricezione | dal pitch CW di SmartSDR |
| XIT / split | VFO B = VFO A + scarto, SPLIT acceso | **slice B di trasmissione** sullo stesso panorama |
| Pile Up acceso | VFO B solo quando clicchi la riga | apre subito la **slice B** 1 kHz sopra |
| Due operatori | — | ognuno con il suo DAX IQ |
| Ritardo PTT → CW | in ⚙ di CWK | in SmartSDR: TX Delay |
| Abbreviazioni unite | tutte (<code>&#124;SK&#124;</code>, <code>&#124;KN&#124;</code>, <code>&#124;AR&#124;</code>, <code>&#124;BT&#124;</code>) | solo <code>&#124;AR&#124;</code> e <code>&#124;BT&#124;</code> |
| Spot e 599 | sul panorama di ExpertSDR3 | sul panadapter di SmartSDR |
| Porta CAT per l'amplificatore | solo con la MB1 | no |

## 10. La finestra di CWK in un colpo d'occhio


![La finestra con i numeri](manual/it/v07-ann-decode.png)

| N. | Pulsante o zona | A cosa serve |
|---|---|---|
| 1 | **Scollega / Collega** | Chiude o riapre il collegamento con la radio senza chiudere CWK. Sotto, il **LED «Collegato»** (verde acceso con la radio collegata, grigio altrimenti) e il **modello della radio** trovato da CWK. |
| 2 | **Pallino, frequenza e modo** | Stato del collegamento (capitolo 5) e frequenza del VFO A. Compaiono **SPLIT** quando lo split è acceso e **TX** in trasmissione. |
| 3 | **XIT** con freccette **⌃ ⌄** | Piccolo split di trasmissione per i pileup, fino a ±50 Hz. Clic sulla targhetta: acceso/spento. Freccette o rotella: ±10 Hz. Maiusc + rotella: ±1 Hz. Clic destro: cambia il segno. Capitolo 12. |
| 4 | **WPM, rapporto, S/N** | Velocità della stazione ricevuta, rapporto linea/punto e segnale/rumore in dB. Senza segnale mostra il pitch. |
| 5 | **Decodifica / Skimmer / Macro** | Le tre schede del programma. |
| 6 | **◐ 📌 © ⚙** | ◐ trasparenza dello sfondo; 📌 sempre in primo piano (blu = acceso); © crediti e aggiornamenti; ⚙ impostazioni. Con una nuova versione compare anche il tasto verde **⬆**. |
| 7 | **Cascata** | Il segnale nel tempo, da sinistra (passato) a destra (presente). Scala a sinistra in Hz audio. |
| 8 | **Riga blu (pitch)** | Dove ascolta il decodificatore. Clic su un'altra traccia: la radio la porta qui. |
| 9 | **Lettere sotto i segni** | Ogni lettera sotto i segni che l'hanno prodotta: bianca se sicura, grigia mentre DeepCW ci lavora. |
| 10 | **Nominativi a destra** | Verdi quelli decodificati, azzurri con ◆ quelli del DX cluster. |
| 11 | **DX Alert · Pile Up · Contest** | I tasti delle tre modalità (capitoli 13, 14, 15). Nello skimmer stanno accanto a 48/96/192 kHz. |
| 12 | **☀ (cursore)** | Quanto diventano bianchi i segnali forti nella cascata. |
| 13 | **Cluster · AFC · ● Rec · ✕ Pulisci** | Cluster: spot del cluster sì/no. AFC: autocentratura del VFO. ● Rec: salva l'ultimo minuto di audio. ✕ Pulisci (Ctrl + Canc): svuota lo schermo. |
| 14 | **Testo decodificato** | I nominativi del database sono **arancioni**: un clic li copia nella casella Nominativo. Doppio clic su una parola: controllo con cty.dat. |
| 15 | **F1 … F8** | Le macro. Con Maiusc premuto mostrano il secondo banco. Con Contest acceso diventano le macro del contest. |
| 16 | **Riga di testo** | Scrivi e premi **Invio** per trasmettere. |
| 17 | **Nominativo** | La stazione che stai lavorando. A sinistra compare se è **già collegata** («altra banda», «DOPPIO») e il colore lo ripete. |
| 18 | **WPM** con freccette **⌃ ⌄** | La tua velocità di trasmissione: freccette o rotella, ±1 WPM. |
| 19 | **Log QSO · Stop** | Log QSO (Ctrl + Invio): registra il QSO. Stop (o Esc): ferma subito la trasmissione. |

Il **bordo grigio** tra cascata e testo si trascina con il mouse per allargare o stringere la cascata.

<div class="pb"></div>

<div class="pb"></div>

# Parte 3 — Le modalità operative

## 11. Modalità Decode: ascoltare e decodificare una stazione


È la schermata di tutti i giorni: ascolti una stazione, la leggi e le rispondi.

![Modalità Decode](manual/it/v07-decode.png)

### Passo passo

1. Premi la scheda **Decodifica** in alto.
2. **Porta la stazione sulla riga blu**: gira la manopola della radio, oppure fai **un clic sulla sua traccia** nella cascata. La radio si sposta e mette quel segnale sul pitch.
3. Dopo circa 2 secondi il testo compare sotto la cascata e nella zona del testo. Le lettere grigie diventano bianche quando DeepCW è sicuro.
4. In alto leggi la **velocità** (WPM) della stazione, il rapporto linea/punto e il segnale/rumore.
5. Il **nominativo** della stazione è arancione se è nel database: **un clic** e va nella casella Nominativo in basso.
6. Rispondi con le macro (capitolo 17) e registra con **Log QSO** (capitolo 18).

### La cascata

![La cascata spiegata](manual/it/ill-cascata.png)

La cascata è **orizzontale**: il tempo scorre da sinistra a destra e la frequenza audio è in verticale. Così le lettere stanno proprio sotto i punti e le linee che le hanno prodotte. Nella 0.7 il fondo è più pulito e i segnali più netti; è solo grafica e non cambia la decodifica.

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

Con un SunSDR o una MB1 l'XIT è uno **split vero**: CWK mette il **VFO B** a pochi Hz dal VFO A e accende lo SPLIT di ExpertSDR3. Ascolti su A, la tua chiamata esce da B, e quando giri la manopola B segue A. Con un **Flex** CWK usa l'**XIT della slice**.

### Gli altri tasti della riga sotto la cascata

- **Cluster**: mostra o nasconde i nominativi del DX cluster (azzurri con ◆).
- **AFC**: autocentratura. Accesa, CWK sposta il VFO per tenere il segnale sul pitch. Di serie spenta: il decodificatore insegue da solo la stazione.
- **● Rec**: salva l'**ultimo minuto di audio** in un file WAV in Documenti › CWK. Serve per mandare allo sviluppatore un segnale che non si decodifica bene.
- **✕ Pulisci** (Ctrl + Canc): svuota il testo e le lettere sotto la cascata.

### Cambio di frequenza

Quando giri la manopola o cambi banda (almeno 300 Hz, a manopola ferma) lo schermo si pulisce da solo. Se vai su un segnale che lo skimmer stava già seguendo, lo schermo riparte con il testo che lo skimmer aveva decodificato. I clic sulla cascata non puliscono. Si spegne in ⚙ › Decodifica › Cambio di frequenza.

## 12. Modalità Skimmer: tutta la banda in un colpo d'occhio


Lo skimmer decodifica **tutti** i segnali CW della banda ricevuta, mentre tu continui a lavorare. Usa il flusso IQ della radio (48, 96 o 192 kHz).

![Skimmer con i numeri](manual/it/v07-ann-skimmer.png)

| N. | Pulsante o zona | A cosa serve |
|---|---|---|
| 1 | **48 kHz · 96 kHz · 192 kHz** | Larghezza della banda controllata dallo skimmer. Un clic e riparte subito con la nuova larghezza. Più banda = più CPU. |
| 2 | **DX Alert** | Il DX che stai aspettando (capitolo 15). Giallo con il nominativo; lampeggia quando lo decodifica. |
| 3 | **Pile Up** | Modalità Pile Up, rossa da accesa (capitolo 13). |
| 4 | **Contest** | Modalità Contest, blu da accesa (capitolo 14). |
| 5 | **Riga di stato** | Quante stazioni ha trovato, la larghezza e quanti segnali decodifica con DeepCW. |
| 6 | **CQ only · New only** | CQ only: solo chi chiama CQ o TEST. New only: solo i nominativi mai collegati o collegati su un'altra banda (niente doppi). |
| 7 | **Skimmer ON** | Accende e spegne lo skimmer. Resta acceso anche in Decodifica e Macro. |
| 8 | **Panorama della banda** | Spettro con frequenze e segnali. Clic: ascolto su VFO A. Clic destro: trasmissione in split su VFO B. Rotella: zoom. |
| 9 | **Frecce rossa (1) e arancione (2)** | Ultimo e penultimo «599/5NN» decodificato (con Pile Up acceso). |
| 10 | **Freccia azzurra vuota «dopo?»** | Dove probabilmente ascolterà il DX la prossima volta. |
| 11 | **Riga del Pile Up** | Con Pile Up acceso: DX, penultimo, ultimo, direzione e prossimo (capitolo 13). |
| 12 | **Frequenza** | Frequenza di ogni segnale. |
| 13 | **Nominativo** | Il nominativo riconosciuto, colorato secondo il tuo log (verde nuovo, giallo altra banda, grigio doppio). |
| 14 | **Paese** | Il prefisso del paese; passa il mouse per il nome. |
| 15 | **CQ** | Etichetta azzurra se la stazione chiama CQ o TEST. |
| 16 | **WPM** | Velocità di quella stazione. |
| 17 | **Testo** | Quello che la stazione trasmette, aggiornato in continuo. |
| 18 | **F1 … F8** | Le macro, anche dallo skimmer (qui quelle del contest, perché Contest è acceso). |

### Passo passo

1. Premi la scheda **Skimmer**. Lo skimmer si accende da solo e dopo qualche secondo compaiono le righe.
2. Scegli la larghezza con **48 / 96 / 192 kHz**. Con un SunSDR è centrata sulla frequenza della radio; con un Flex sul centro del panorama di SmartSDR.
3. Se vuoi meno righe, accendi **CQ only** (solo chi chiama) e/o **New only** (solo stazioni nuove per te).
4. **Doppio clic su una riga**: la radio va su quella stazione e CWK passa alla Decodifica, con in cima il testo che lo skimmer aveva già letto.

![Dallo skimmer alla decodifica](manual/it/from-skimmer.png)

5. Lo skimmer continua a lavorare dietro anche quando torni in Decodifica. Per fermarlo premi **Skimmer ON**.

### Righe nascoste: rumore e beacon

Lo skimmer **non mostra** le righe che sono quasi certamente rumore: lettere sparse una alla volta, solo segni brevissimi (E, I, T, S…), lo stesso pezzetto ripetuto all'infinito (una portante: «ESIESIESI»), e dalla 0.7 anche **lo stesso blocco ripetuto uguale senza nessun nominativo**. È il caso dei **beacon automatici**: ripetono sempre lo stesso messaggio, e con i beacon FSK l'altro tono esce come lettere a caso, ma sempre uguali. Un CQ vero, che ha il nominativo, resta.

### Il panorama della banda

Il panorama ha lo sfondo sfumato, la traccia con un leggero alone e una griglia sulle tacche della scala. **Rotella** sopra il panorama: zoom avanti e indietro (il punto sotto il mouse resta fermo). **Clic**: la radio ascolta lì (VFO A). **Clic destro**: trasmetti lì in split (VFO B; con un Flex nell'XIT della slice, fino a ±99 kHz).

### Gli spot sul panorama di ExpertSDR3 o SmartSDR

![Spot di CWK su ExpertSDR3 (simulato)](manual/it/ill-panorama.png)

CWK può disegnare i suoi risultati **direttamente sul panorama della radio**:

- i **nominativi decodificati** dallo skimmer come spot (di serie verdi);
- l'**ultimo 599** come «599-NOMINATIVO» (di serie rosso) e il **penultimo** (arancione).

Un clic sullo spot in ExpertSDR3 o SmartSDR porta la radio su quella stazione. Dove vederli e i colori si scelgono in ⚙ › Skimmer e spot (capitoli 19–21).

### Trust: solo le righe decodificate bene

Il tasto **Trust**, a destra sopra la lista, è **acceso di serie**. Con Trust acceso lo skimmer mostra solo le righe decodificate bene: quelle con un nominativo affidabile (letto dal motore potenziato o presente nel database), oppure con un testo leggibile secondo la sicurezza di DeepCW e le parole che hanno senso. Le righe di rumore, con «*» o con lettere sparse, non compaiono.

Spegni **Trust** quando vuoi vedere tutto quello che lo skimmer sente, anche le stazioni più deboli e incerte.

## 13. Modalità Pile Up: lavorare un DX in split


Nei pileup DX il DX trasmette su una frequenza e ascolta i chiamanti un po' più su («UP»), ogni volta su una frequenza diversa. CWK ti aiuta in due modi: con l'**XIT** per lo split stretto (pochi Hz, capitolo 11) e con la modalità **Pile Up** per lo split largo.

![Modalità Pile Up nello skimmer](manual/it/v07-skimmer-pileup.png)

### Come funziona

Lo skimmer decodifica anche i chiamanti. Chi manda «599» o «5NN» è la stazione che il DX **ha appena collegato**: quindi il DX in quel momento ascoltava lì. Con le ultime due frequenze CWK capisce dove sta andando il DX.

Dalla 0.7 Pile Up si accende **solo a mano**: è CWK che lavora per te quando glielo chiedi, senza falsi allarmi.

### Passo passo

1. Sintonizza il DX e apri la scheda **Skimmer**. Scegli una larghezza che comprenda anche lo split (48 kHz basta quasi sempre).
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

**Con un Flex** il Pile Up acceso apre subito il **VFO B** in SmartSDR (una slice di trasmissione 1 kHz sopra) e spegnendolo la slice B si chiude da sola (capitolo 9). **Con un Icom** lo split usa il VFO non selezionato e il tasto SPLIT della radio, come con la SunSDR.

### Tasto SPLIT e riga TX

Accanto a **XIT** c'è il tasto **SPLIT**. Si accende quando lo split è attivo nella radio, anche se l'hai acceso dalla radio.

- **Premilo per accendere lo split**: la trasmissione (VFO B) resta dove l'hai messa con il clic destro sullo skimmer, se è entro 20 kHz; altrimenti va **1 kHz sopra** la ricezione.
- **Premilo di nuovo per spegnere lo split**: si spegne anche l'XIT.
- Con lo split acceso, sotto la frequenza compare una **riga rossa** con la frequenza di trasmissione e lo scarto, per esempio `TX 14027.50 · UP 2.50` (`DOWN` se trasmetti sotto).
- Clic sinistro sullo skimmer o sulla cascata: ricezione. Clic destro: trasmissione.

![Tasto SPLIT acceso e riga TX](manual/it/v12-split.png)

![Come si leggono le frecce del 599](manual/it/ill-pileup.png)

CWK riconosce anche gli schemi più comuni del DX: **fisso**, **sale**, **scende**, **avanti e indietro** (come in questo esempio).

![Il DX va avanti e indietro](manual/it/v07-599-pattern.png)

## 14. Modalità Contest: Invio, macro del contest e numeri progressivi


In contest conta la velocità. Con il tasto **Contest** acceso basta il tasto **Invio** nella casella del nominativo per fare quasi tutto.

![Modalità Contest](manual/it/v07-decode-contest.png)

### Cosa cambia con Contest acceso

- Il tasto **Contest** è blu.
- I tasti **F1–F8** e **Maiusc + F1–F8** diventano le **macro del contest**, che scrivi in **⚙ › Contest** (capitoli 19–21). Le macro normali restano salve e tornano quando spegni Contest.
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
2. Controlla le **macro del contest** (si possono cambiare, capitoli 19–21). Premi **Salva**.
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

## 15. DX Alert: farsi avvisare quando passa un DX


Aspetti una DXpedition o una stazione rara? Scrivi il suo nominativo in **DX Alert** e CWK ti avvisa appena lo decodifica, **ovunque nel panorama** dello skimmer.

![DX Alert: il nominativo da cercare](manual/it/v07-dxalert.png)

### Passo passo

1. Premi **DX Alert** (sotto la cascata, o nello skimmer accanto a 48/96/192 kHz).
2. Si apre una piccola finestra: scrivi il nominativo del DX (per esempio `9A44A`) e premi **OK**.
3. Il tasto diventa **giallo** e mostra **DX Alert 9A44A**.
4. Assicurati che lo skimmer sia acceso (**Skimmer ON**): è lui che cerca il DX in tutta la banda.
5. **Quando CWK decodifica il DX** per la prima volta, in qualunque punto del panorama:
    - il tasto **DX Alert lampeggia** in giallo;
    - nello skimmer il suo **nominativo lampeggia** rosso e bianco nella **colonna dei nominativi** (il testo decodificato non lampeggia).
6. **Doppio clic sulla sua riga**: la radio va sul DX e passa alla Decodifica.
7. Se accendi anche **Pile Up**, la riga del Pile Up mostra il DX e la sua frequenza, e i 599 del DX stesso non vengono contati come chiamanti.
8. Per cambiare DX premi di nuovo **DX Alert** e scrivi un altro nominativo. Per spegnerlo, cancella il nominativo e premi **OK**: il tasto torna grigio.

Il lampeggio continua finché il DX si sente; se non lo decodifica più per due minuti si ferma e il tasto resta giallo fisso.

![Il nominativo del DX lampeggia nella colonna](manual/it/v07-skimmer-pileup-b.png)

### Il riquadro DX ALERT

Quando scrivi un DX in **DX Alert**, a destra compare il riquadro **⚠ DX ALERT** con il nominativo grande. Quando lo skimmer sente il DX il riquadro lampeggia; **un clic** sul riquadro porta la radio sulla sua frequenza.

## 16. AUTO: QSO CW guidati (solo CWK for EESDR)

**AUTO** ti aiuta a fare i QSO CW come fa WSJT-X con l'FT8: CWK trasmette, ascolta, capisce la risposta e passa al passo successivo. Serve soprattutto a chi sta imparando il CW. Il tasto **AUTO** è in alto, accanto a **Decodifica**, e c'è solo in **CWK for EESDR**.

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

## 17. Trasmissione e macro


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

Le macro del contest si cambiano invece in **⚙ › Contest** (capitoli 19–21).

### Cosa puoi scrivere nelle macro

| Scrivi | Diventa |
|---|---|
| `{MYCALL}` | il tuo nominativo |
| `{CALL}` | il nominativo nella casella in basso |
| `{RST}` | il rapporto (di solito 599) |
| `{NR}` | il numero progressivo a tre cifre (con i numeri tagliati se accesi, solo con Contest acceso) |
| `{NAME}` | il tuo nome |
| <code>&#124;SK&#124;</code> <code>&#124;KN&#124;</code> <code>&#124;AR&#124;</code> <code>&#124;BT&#124;</code> | abbreviazioni con le lettere unite (con un Flex solo AR e BT) |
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

## 18. Log QSO, Log4OM e DX cluster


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

<div class="pb"></div>

# Parte 4 — Le impostazioni radio per radio

## 19. CWK for EESDR: impostazioni per SunSDR con ExpertSDR3 (TCI)


Tutte le impostazioni di ⚙ con una SunSDR (SunSDR2 DX, PRO, QRP) collegata con il TCI di ExpertSDR3 (capitolo 5).

### Stazione

![⚙ › Stazione](manual/it/v07-set-station.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Lingua / Language / Idioma** | Automatica (lingua dell'installer o del sistema), Italiano, English, Español, Français, Русский o Deutsch. Vale dal prossimo avvio. | Automatica |
| **Il mio nominativo** | Il tuo nominativo: va nelle macro al posto di `{MYCALL}`, nel log e nel login del cluster. | — |
| **Le mie zone (CQ, ITU)** | Si riconoscono da sole dal nominativo; correggile solo se sei in una zona diversa da quella del prefisso. | dal nominativo |
| **Il mio nome** | Va nelle macro al posto di `{NAME}`. | — |
| **Rapporto** | Va nelle macro al posto di `{RST}`. | 599 |

### Connessione

![⚙ › Connessione (SunSDR)](manual/it/v07-set-radio.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Tipo di radio** | SunSDR con ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) oppure Icom IC-7610 / IC-7760 (USB). Le righe sotto cambiano secondo la radio. | SunSDR |
| **Indirizzo** | Dove gira ExpertSDR3: `127.0.0.1` se è sullo stesso PC, altrimenti il suo IP. | 127.0.0.1 |
| **Porta** | La porta del TCI, uguale a quella di ExpertSDR3 › Options › TCI. | 40001 |
| **Ricevitore (TRX)** | Quale ricevitore di ExpertSDR3 usare, come in ExpertSDR3 (1 = il primo, 2 = il secondo). | 1 |
| **Ritardo PTT → CW (ms)** | Attesa tra il passaggio in trasmissione e il primo segno, per i relè di amplificatore e antenna. | 30 |

### Visualizzazione

![⚙ › Visualizzazione](manual/it/v07-set-look.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Intensità cascata** | Quanto è luminosa la cascata. Anche con Ctrl + rotella sulla cascata. | 50 |
| **Bianco dei segnali forti** | Verso sinistra i segnali fortissimi restano verdi e non abbagliano. Anche con Maiusc + rotella o con il cursore ☀. | 40 |
| **Zoom interfaccia** | Ingrandisce tutta la finestra: Automatico, 100 %…250 %. Anche con Ctrl + «+», Ctrl + «−», Ctrl + 0. | Automatico |
| **Carattere** | Il carattere del testo decodificato, dell'elenco dello skimmer, dei tasti macro e della riga di trasmissione. Uno monospazio tiene allineate le colonne. | monospazio |
| **Dimensione decodifica** | Grandezza del testo decodificato (8–48). | 15 |
| **Dimensione skimmer** | Grandezza dell'elenco dello skimmer (8–36). | 12 |
| **Dimensione tasti macro** | Grandezza delle scritte su F1–F8 (8–28). | 11 |
| **Colore del testo** | Testo decodificato ed elenco dello skimmer: bianco, verde, giallo, ambra e altri. I nominativi arancioni restano arancioni. | bianco |
| **Colore dello sfondo** | Lo sfondo della finestra: nero, antracite, grigio scuro, ardesia, grigio medio, blu notte, blu scuro, blu marino, petrolio, verde scuro, verde bosco, viola scuro, bordeaux scuro, marrone scuro. La trasparenza del tasto ◐ si applica a questo colore. | nero |
| **Testo grande** | Una sola spunta per chi vede poco: lettere e nominativi più grandi e in grassetto, cascata più alta, testo almeno 22 e skimmer almeno 16. | spenta |
| **Colori dal mio log** | Colora i nominativi secondo il tuo file cwkey.adi (letto una volta all'avvio; ogni QSO registrato si aggiunge subito). | accesa |
| **Mai collegato** | Colore dei nominativi nuovi. | verde |
| **Collegato su altra banda** | Colore dei nominativi già collegati su un'altra banda. | giallo |
| **Doppio (questa banda)** | Colore dei nominativi già collegati su questa banda. | grigio |

**I colori si vedono subito**: quando scegli un colore la finestra principale lo prende all'istante, così vedi se ti piace. **Salva** lo tiene, **Annulla** (o la chiusura della finestra) rimette quello di prima.

![Testo grande](manual/it/v07-bigtext.png)

### Decodifica

![⚙ › Decodifica](manual/it/v07-set-decode.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Motore** | Spunta = **DeepCW** (rete neurale, sbaglia molto meno, circa 2 s di ritardo). Senza spunta = **classico** (risponde subito, meno robusto). | DeepCW |
| **Pitch dalla radio** | Legge il pitch dal filtro di ricezione di ExpertSDR3 o dal pitch CW di SmartSDR. Lasciala accesa. | accesa |
| **Pitch CW (Hz)** | Il pitch da usare se «Pitch dalla radio» è spenta (200–1500). | 600 |
| **Aggancio automatico** | Il decodificatore insegue la stazione anche se è qualche decina di Hz fuori. Lasciala accesa. | accesa |
| **Soglia (classico)** | Solo per il motore classico: sensibilità (0,25–0,75). | 0,45 |
| **Autocentratura (AFC)** | Sposta il VFO per tenere il segnale sul pitch. Spenta: il decodificatore insegue da solo. Anche con il tasto AFC. | spenta |
| **Velocità RX fissa (classico)** | Solo per il classico; 0 = automatica. | 0 |
| **Cambio di frequenza** | Pulisce lo schermo quando giri la manopola o cambi banda (almeno 300 Hz). | accesa |
| **Database nominativi** | Il file MASTER.SCP, MASTER.DTA o SCP.DB da usare. Vuoto = quello dentro CWK. Con il database i nominativi noti diventano arancioni e lo skimmer corregge quelli sbagliati di un punto o una linea. | vuoto |

### Skimmer e spot

![⚙ › Skimmer e spot](manual/it/v07-set-skim.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Larghezza di banda** | 48, 96 o 192 kHz. La stessa scelta dei tasti nello skimmer. | 48 kHz |
| **Soglia di rilevamento (dB)** | Quanto deve sporgere un segnale dal rumore per essere decodificato (4–20). Più alta = meno segnali deboli, meno CPU. | 5 |
| **Segnali con DeepCW** | Quanti dei segnali più forti decodificare con la rete neurale (ognuno circa lo 0,6 % di un core). | 48 |
| **Spettro rovesciato** | Scambia I e Q, se lo spettro arriva al contrario. | spenta |
| **Centro di ExpertSDR3** | «Permetti a CWK di spostare il centro del panorama»: sulla striscia dello skimmer compare la manina e trascinando sposti il centro di ExpertSDR3, per esempio per far partire lo skimmer a 48 kHz da 14.000. Il VFO non cambia; un clic senza trascinare sposta l'ascolto come sempre. | spenta |
| **Nominativi decodificati** | Dove vedere i nominativi: solo su CWK, solo su ExpertSDR3/SmartSDR o su entrambi. | entrambi |
| **Ultimo e penultimo 599** | Dove vedere le frecce dei 599: solo su CWK, solo sulla radio o su entrambi. | entrambi |
| **Colore spot su ExpertSDR3 / SmartSDR** | Colore dei nominativi sul panorama della radio. Carattere e grandezza li decide il programma della radio. | verde |
| **Colore ultimo 599** / **penultimo 599** | Colori dei due 599 sul panorama della radio. | rosso / arancione |
| **Spot ai programmi di log** | Il piccolo DX cluster di CWK, server Telnet su localhost. | acceso |
| **Porta Telnet** | La porta di quel server. | 7300 |
| **Cluster** | Mostra gli spot del DX cluster sulla cascata (anche con il tasto Cluster). | spento |
| **Indirizzo** (cluster) | `127.0.0.1` = Log4OM su questo PC, oppure l'indirizzo di un nodo DX cluster. | 127.0.0.1 |
| **Porta Telnet** (cluster) | La porta del cluster (Log4OM: quella del suo Cluster server). | 7373 |

Lo skimmer **nasconde da solo le righe di disturbo**: quando il QRM viene letto come lettere a caso (tanti `*` e `<HH>`, oppure quasi solo E, I, T, S, H, N, 5) la riga non compare, così la lista mostra solo le stazioni vere.

### Contest

![⚙ › Contest](manual/it/v07-set-contest.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Numero progressivo** | Il prossimo numero da mandare con `{NR}`, a tre cifre (001…; dopo 999 diventa 1000). Sale di uno a ogni QSO registrato con Contest acceso. | 1 |
| **Nuovo contest** | Il tasto **Riporta a 001** rimette il numero a 001. | — |
| **Numeri tagliati** | Nel progressivo 0 → T e 9 → N (007 → TT7). Vale solo per `{NR}` con Contest acceso. Il 599 diventa 5NN solo se lo scrivi così nella macro. | acceso |
| **Macro del contest** | Due colonne: a sinistra **F1–F8**, a destra **Maiusc + F1–F8** (⇧). Per ogni tasto il nome e il testo. Con il tasto Contest acceso prendono il posto delle macro normali. | vedi capitolo 14 |
| **Aggiungi nel messaggio** | I tasti **+ nominativo del corrispondente** e **+ numero progressivo** inseriscono «NOMINATIVO» o «NUMERO» nel punto dove stai scrivendo. | — |

Sotto le macro c'è il promemoria del flusso: **Invio con Contest acceso: F1 CQ, poi F2 scambio, poi F3 TU e registra il QSO.** Premi **Salva** per tenere le macro.

### Log e aggiornamenti

![⚙ › Log e aggiornamenti](manual/it/v07-set-log.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Invio UDP** | Manda il QSO al programma di log (Log4OM). | acceso |
| **Formato** | Come WSJT-X/JTDX (Logged ADIF), come WSJT-X (QSO Logged) oppure ADIF in testo. | WSJT-X/JTDX |
| **Indirizzo** | Dove gira il programma di log. | 127.0.0.1 |
| **Porta UDP** | La porta della connessione di Log4OM. | 2237 |
| **File ADIF** | Il file dove si aggiunge ogni QSO. Vuoto = Documenti › CWKey › cwkey.adi. | vuoto |
| **Aggiornamenti** | Controlla su GitHub all'avvio e ogni 2 ore se c'è una nuova versione. | acceso |
| **Registro per lo sviluppatore** | **Apri la cartella del registro** apre la cartella dei file del registro; **Copia rapporto** copia negli appunti versione, sistema, radio e ultime righe del registro (capitolo 26). | — |
| **Rivedi le finestre** | **Configurazione iniziale…** riapre la finestra di benvenuto; **Finestra contributo…** riapre quella del contributo. | — |

<div class="pb"></div>

## 20. CWK for EESDR: impostazioni per SunSDR MB1


Tutte le impostazioni di ⚙ con la SunSDR MB1: il TCI di ExpertSDR3 come le altre SunSDR, più la porta CAT per l'amplificatore (capitolo 6).

### Stazione

![⚙ › Stazione](manual/it/v07-set-station.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Lingua / Language / Idioma** | Automatica (lingua dell'installer o del sistema), Italiano, English, Español, Français, Русский o Deutsch. Vale dal prossimo avvio. | Automatica |
| **Il mio nominativo** | Il tuo nominativo: va nelle macro al posto di `{MYCALL}`, nel log e nel login del cluster. | — |
| **Le mie zone (CQ, ITU)** | Si riconoscono da sole dal nominativo; correggile solo se sei in una zona diversa da quella del prefisso. | dal nominativo |
| **Il mio nome** | Va nelle macro al posto di `{NAME}`. | — |
| **Rapporto** | Va nelle macro al posto di `{RST}`. | 599 |

### Connessione

![⚙ › Connessione (SunSDR MB1)](manual/it/v07-set-mb1.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Tipo di radio** | SunSDR con ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) oppure Icom IC-7610 / IC-7760 (USB). Le righe sotto cambiano secondo la radio. | SunSDR |
| **Indirizzo** | Dove gira ExpertSDR3: `127.0.0.1` se è sullo stesso PC, altrimenti il suo IP. | 127.0.0.1 |
| **Porta** | La porta del TCI, uguale a quella di ExpertSDR3 › Options › TCI. | 40001 |
| **Ricevitore (TRX)** | Quale ricevitore di ExpertSDR3 usare, come in ExpertSDR3 (1 = il primo, 2 = il secondo). | 1 |
| **Porta CAT** | Accende la porta CAT Kenwood per l'amplificatore. | accesa se scelta la MB1 al benvenuto |
| **Porta COM** | La porta seriale del cavo verso l'amplificatore. | COM1 |
| **Velocità (baud)** | 1200…115200, 8N1, senza controllo di flusso. Uguale all'amplificatore. | 4800 |
| **Radio emulata** | TS-2000, TS-480, TS-590S o TS-590SG. | TS-2000 |
| **Invio automatico** | Manda la frequenza di trasmissione di continuo (ogni mezzo secondo e subito a ogni cambio), senza aspettare la domanda. | acceso |
| **Ritardo PTT → CW (ms)** | Attesa tra il passaggio in trasmissione e il primo segno, per i relè di amplificatore e antenna. | 30 |

### Visualizzazione

![⚙ › Visualizzazione](manual/it/v07-set-look.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Intensità cascata** | Quanto è luminosa la cascata. Anche con Ctrl + rotella sulla cascata. | 50 |
| **Bianco dei segnali forti** | Verso sinistra i segnali fortissimi restano verdi e non abbagliano. Anche con Maiusc + rotella o con il cursore ☀. | 40 |
| **Zoom interfaccia** | Ingrandisce tutta la finestra: Automatico, 100 %…250 %. Anche con Ctrl + «+», Ctrl + «−», Ctrl + 0. | Automatico |
| **Carattere** | Il carattere del testo decodificato, dell'elenco dello skimmer, dei tasti macro e della riga di trasmissione. Uno monospazio tiene allineate le colonne. | monospazio |
| **Dimensione decodifica** | Grandezza del testo decodificato (8–48). | 15 |
| **Dimensione skimmer** | Grandezza dell'elenco dello skimmer (8–36). | 12 |
| **Dimensione tasti macro** | Grandezza delle scritte su F1–F8 (8–28). | 11 |
| **Colore del testo** | Testo decodificato ed elenco dello skimmer: bianco, verde, giallo, ambra e altri. I nominativi arancioni restano arancioni. | bianco |
| **Colore dello sfondo** | Lo sfondo della finestra: nero, antracite, grigio scuro, ardesia, grigio medio, blu notte, blu scuro, blu marino, petrolio, verde scuro, verde bosco, viola scuro, bordeaux scuro, marrone scuro. La trasparenza del tasto ◐ si applica a questo colore. | nero |
| **Testo grande** | Una sola spunta per chi vede poco: lettere e nominativi più grandi e in grassetto, cascata più alta, testo almeno 22 e skimmer almeno 16. | spenta |
| **Colori dal mio log** | Colora i nominativi secondo il tuo file cwkey.adi (letto una volta all'avvio; ogni QSO registrato si aggiunge subito). | accesa |
| **Mai collegato** | Colore dei nominativi nuovi. | verde |
| **Collegato su altra banda** | Colore dei nominativi già collegati su un'altra banda. | giallo |
| **Doppio (questa banda)** | Colore dei nominativi già collegati su questa banda. | grigio |

**I colori si vedono subito**: quando scegli un colore la finestra principale lo prende all'istante, così vedi se ti piace. **Salva** lo tiene, **Annulla** (o la chiusura della finestra) rimette quello di prima.

![Testo grande](manual/it/v07-bigtext.png)

### Decodifica

![⚙ › Decodifica](manual/it/v07-set-decode.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Motore** | Spunta = **DeepCW** (rete neurale, sbaglia molto meno, circa 2 s di ritardo). Senza spunta = **classico** (risponde subito, meno robusto). | DeepCW |
| **Pitch dalla radio** | Legge il pitch dal filtro di ricezione di ExpertSDR3 o dal pitch CW di SmartSDR. Lasciala accesa. | accesa |
| **Pitch CW (Hz)** | Il pitch da usare se «Pitch dalla radio» è spenta (200–1500). | 600 |
| **Aggancio automatico** | Il decodificatore insegue la stazione anche se è qualche decina di Hz fuori. Lasciala accesa. | accesa |
| **Soglia (classico)** | Solo per il motore classico: sensibilità (0,25–0,75). | 0,45 |
| **Autocentratura (AFC)** | Sposta il VFO per tenere il segnale sul pitch. Spenta: il decodificatore insegue da solo. Anche con il tasto AFC. | spenta |
| **Velocità RX fissa (classico)** | Solo per il classico; 0 = automatica. | 0 |
| **Cambio di frequenza** | Pulisce lo schermo quando giri la manopola o cambi banda (almeno 300 Hz). | accesa |
| **Database nominativi** | Il file MASTER.SCP, MASTER.DTA o SCP.DB da usare. Vuoto = quello dentro CWK. Con il database i nominativi noti diventano arancioni e lo skimmer corregge quelli sbagliati di un punto o una linea. | vuoto |

### Skimmer e spot

![⚙ › Skimmer e spot](manual/it/v07-set-skim.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Larghezza di banda** | 48, 96 o 192 kHz. La stessa scelta dei tasti nello skimmer. | 48 kHz |
| **Soglia di rilevamento (dB)** | Quanto deve sporgere un segnale dal rumore per essere decodificato (4–20). Più alta = meno segnali deboli, meno CPU. | 5 |
| **Segnali con DeepCW** | Quanti dei segnali più forti decodificare con la rete neurale (ognuno circa lo 0,6 % di un core). | 48 |
| **Spettro rovesciato** | Scambia I e Q, se lo spettro arriva al contrario. | spenta |
| **Centro di ExpertSDR3** | «Permetti a CWK di spostare il centro del panorama»: sulla striscia dello skimmer compare la manina e trascinando sposti il centro di ExpertSDR3, per esempio per far partire lo skimmer a 48 kHz da 14.000. Il VFO non cambia; un clic senza trascinare sposta l'ascolto come sempre. | spenta |
| **Nominativi decodificati** | Dove vedere i nominativi: solo su CWK, solo su ExpertSDR3/SmartSDR o su entrambi. | entrambi |
| **Ultimo e penultimo 599** | Dove vedere le frecce dei 599: solo su CWK, solo sulla radio o su entrambi. | entrambi |
| **Colore spot su ExpertSDR3 / SmartSDR** | Colore dei nominativi sul panorama della radio. Carattere e grandezza li decide il programma della radio. | verde |
| **Colore ultimo 599** / **penultimo 599** | Colori dei due 599 sul panorama della radio. | rosso / arancione |
| **Spot ai programmi di log** | Il piccolo DX cluster di CWK, server Telnet su localhost. | acceso |
| **Porta Telnet** | La porta di quel server. | 7300 |
| **Cluster** | Mostra gli spot del DX cluster sulla cascata (anche con il tasto Cluster). | spento |
| **Indirizzo** (cluster) | `127.0.0.1` = Log4OM su questo PC, oppure l'indirizzo di un nodo DX cluster. | 127.0.0.1 |
| **Porta Telnet** (cluster) | La porta del cluster (Log4OM: quella del suo Cluster server). | 7373 |

Lo skimmer **nasconde da solo le righe di disturbo**: quando il QRM viene letto come lettere a caso (tanti `*` e `<HH>`, oppure quasi solo E, I, T, S, H, N, 5) la riga non compare, così la lista mostra solo le stazioni vere.

### Contest

![⚙ › Contest](manual/it/v07-set-contest.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Numero progressivo** | Il prossimo numero da mandare con `{NR}`, a tre cifre (001…; dopo 999 diventa 1000). Sale di uno a ogni QSO registrato con Contest acceso. | 1 |
| **Nuovo contest** | Il tasto **Riporta a 001** rimette il numero a 001. | — |
| **Numeri tagliati** | Nel progressivo 0 → T e 9 → N (007 → TT7). Vale solo per `{NR}` con Contest acceso. Il 599 diventa 5NN solo se lo scrivi così nella macro. | acceso |
| **Macro del contest** | Due colonne: a sinistra **F1–F8**, a destra **Maiusc + F1–F8** (⇧). Per ogni tasto il nome e il testo. Con il tasto Contest acceso prendono il posto delle macro normali. | vedi capitolo 14 |
| **Aggiungi nel messaggio** | I tasti **+ nominativo del corrispondente** e **+ numero progressivo** inseriscono «NOMINATIVO» o «NUMERO» nel punto dove stai scrivendo. | — |

Sotto le macro c'è il promemoria del flusso: **Invio con Contest acceso: F1 CQ, poi F2 scambio, poi F3 TU e registra il QSO.** Premi **Salva** per tenere le macro.

### Log e aggiornamenti

![⚙ › Log e aggiornamenti](manual/it/v07-set-log.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Invio UDP** | Manda il QSO al programma di log (Log4OM). | acceso |
| **Formato** | Come WSJT-X/JTDX (Logged ADIF), come WSJT-X (QSO Logged) oppure ADIF in testo. | WSJT-X/JTDX |
| **Indirizzo** | Dove gira il programma di log. | 127.0.0.1 |
| **Porta UDP** | La porta della connessione di Log4OM. | 2237 |
| **File ADIF** | Il file dove si aggiunge ogni QSO. Vuoto = Documenti › CWKey › cwkey.adi. | vuoto |
| **Aggiornamenti** | Controlla su GitHub all'avvio e ogni 2 ore se c'è una nuova versione. | acceso |
| **Registro per lo sviluppatore** | **Apri la cartella del registro** apre la cartella dei file del registro; **Copia rapporto** copia negli appunti versione, sistema, radio e ultime righe del registro (capitolo 26). | — |
| **Rivedi le finestre** | **Configurazione iniziale…** riapre la finestra di benvenuto; **Finestra contributo…** riapre quella del contributo. | — |

<div class="pb"></div>

## 21. CWK for ICOM: impostazioni per IC-7610 / IC-7760


Tutte le impostazioni di ⚙ con un Icom IC-7610 o IC-7760 collegato via USB (capitolo 7).

### Stazione

![⚙ › Stazione](manual/it/v07-set-station.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Lingua / Language / Idioma** | Automatica (lingua dell'installer o del sistema), Italiano, English, Español, Français, Русский o Deutsch. Vale dal prossimo avvio. | Automatica |
| **Il mio nominativo** | Il tuo nominativo: va nelle macro al posto di `{MYCALL}`, nel log e nel login del cluster. | — |
| **Le mie zone (CQ, ITU)** | Si riconoscono da sole dal nominativo; correggile solo se sei in una zona diversa da quella del prefisso. | dal nominativo |
| **Il mio nome** | Va nelle macro al posto di `{NAME}`. | — |
| **Rapporto** | Va nelle macro al posto di `{RST}`. | 599 |

### Connessione

![⚙ › Connessione (Icom)](manual/it/v08-set-icom.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Tipo di radio** | SunSDR con ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) oppure Icom IC-7610 / IC-7760 (USB). Le righe sotto cambiano secondo la radio. | SunSDR |
| **Porta USB** | **Automatica**: CWK prova le porte COM e usa quella dove risponde la radio (velocità e indirizzo CI-V li trova da solo). Oppure scegli la COM del cavo CI-V. | Automatica |
| **Ritardo PTT → CW (ms)** | Con un Icom il ritardo si regola nella radio (BK-IN Delay). | nella radio |

### Visualizzazione

![⚙ › Visualizzazione](manual/it/v07-set-look.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Intensità cascata** | Quanto è luminosa la cascata. Anche con Ctrl + rotella sulla cascata. | 50 |
| **Bianco dei segnali forti** | Verso sinistra i segnali fortissimi restano verdi e non abbagliano. Anche con Maiusc + rotella o con il cursore ☀. | 40 |
| **Zoom interfaccia** | Ingrandisce tutta la finestra: Automatico, 100 %…250 %. Anche con Ctrl + «+», Ctrl + «−», Ctrl + 0. | Automatico |
| **Carattere** | Il carattere del testo decodificato, dell'elenco dello skimmer, dei tasti macro e della riga di trasmissione. Uno monospazio tiene allineate le colonne. | monospazio |
| **Dimensione decodifica** | Grandezza del testo decodificato (8–48). | 15 |
| **Dimensione skimmer** | Grandezza dell'elenco dello skimmer (8–36). | 12 |
| **Dimensione tasti macro** | Grandezza delle scritte su F1–F8 (8–28). | 11 |
| **Colore del testo** | Testo decodificato ed elenco dello skimmer: bianco, verde, giallo, ambra e altri. I nominativi arancioni restano arancioni. | bianco |
| **Colore dello sfondo** | Lo sfondo della finestra: nero, antracite, grigio scuro, ardesia, grigio medio, blu notte, blu scuro, blu marino, petrolio, verde scuro, verde bosco, viola scuro, bordeaux scuro, marrone scuro. La trasparenza del tasto ◐ si applica a questo colore. | nero |
| **Testo grande** | Una sola spunta per chi vede poco: lettere e nominativi più grandi e in grassetto, cascata più alta, testo almeno 22 e skimmer almeno 16. | spenta |
| **Colori dal mio log** | Colora i nominativi secondo il tuo file cwkey.adi (letto una volta all'avvio; ogni QSO registrato si aggiunge subito). | accesa |
| **Mai collegato** | Colore dei nominativi nuovi. | verde |
| **Collegato su altra banda** | Colore dei nominativi già collegati su un'altra banda. | giallo |
| **Doppio (questa banda)** | Colore dei nominativi già collegati su questa banda. | grigio |

**I colori si vedono subito**: quando scegli un colore la finestra principale lo prende all'istante, così vedi se ti piace. **Salva** lo tiene, **Annulla** (o la chiusura della finestra) rimette quello di prima.

![Testo grande](manual/it/v07-bigtext.png)

### Decodifica

![⚙ › Decodifica](manual/it/v07-set-decode.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Motore** | Spunta = **DeepCW** (rete neurale, sbaglia molto meno, circa 2 s di ritardo). Senza spunta = **classico** (risponde subito, meno robusto). | DeepCW |
| **Pitch dalla radio** | Legge il pitch dal filtro di ricezione di ExpertSDR3 o dal pitch CW di SmartSDR. Lasciala accesa. | accesa |
| **Pitch CW (Hz)** | Il pitch da usare se «Pitch dalla radio» è spenta (200–1500). | 600 |
| **Aggancio automatico** | Il decodificatore insegue la stazione anche se è qualche decina di Hz fuori. Lasciala accesa. | accesa |
| **Soglia (classico)** | Solo per il motore classico: sensibilità (0,25–0,75). | 0,45 |
| **Autocentratura (AFC)** | Sposta il VFO per tenere il segnale sul pitch. Spenta: il decodificatore insegue da solo. Anche con il tasto AFC. | spenta |
| **Velocità RX fissa (classico)** | Solo per il classico; 0 = automatica. | 0 |
| **Cambio di frequenza** | Pulisce lo schermo quando giri la manopola o cambi banda (almeno 300 Hz). | accesa |
| **Database nominativi** | Il file MASTER.SCP, MASTER.DTA o SCP.DB da usare. Vuoto = quello dentro CWK. Con il database i nominativi noti diventano arancioni e lo skimmer corregge quelli sbagliati di un punto o una linea. | vuoto |

### Skimmer e spot

![⚙ › Skimmer e spot](manual/it/v10-set-skim-icom.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Larghezza di banda** | 48, 96 o 192 kHz. La stessa scelta dei tasti nello skimmer. | 48 kHz |
| **Soglia di rilevamento (dB)** | Quanto deve sporgere un segnale dal rumore per essere decodificato (4–20). Più alta = meno segnali deboli, meno CPU. | 5 |
| **Segnali con DeepCW** | Quanti dei segnali più forti decodificare con la rete neurale (ognuno circa lo 0,6 % di un core). | 48 |
| **Spettro rovesciato** | Scambia I e Q, se lo spettro arriva al contrario. | spenta |
| **Nominativi decodificati** | Dove vedere i nominativi: solo su CWK, solo su ExpertSDR3/SmartSDR o su entrambi. | entrambi |
| **Ultimo e penultimo 599** | Dove vedere le frecce dei 599: solo su CWK, solo sulla radio o su entrambi. | entrambi |
| **Colore spot su ExpertSDR3 / SmartSDR** | Colore dei nominativi sul panorama della radio. Carattere e grandezza li decide il programma della radio. | verde |
| **Colore ultimo 599** / **penultimo 599** | Colori dei due 599 sul panorama della radio. | rosso / arancione |
| **Spot ai programmi di log** | Il piccolo DX cluster di CWK, server Telnet su localhost. | acceso |
| **Porta Telnet** | La porta di quel server. | 7300 |
| **Cluster** | Mostra gli spot del DX cluster sulla cascata (anche con il tasto Cluster). | spento |
| **Indirizzo** (cluster) | `127.0.0.1` = Log4OM su questo PC, oppure l'indirizzo di un nodo DX cluster. | 127.0.0.1 |
| **Porta Telnet** (cluster) | La porta del cluster (Log4OM: quella del suo Cluster server). | 7373 |

Lo skimmer **nasconde da solo le righe di disturbo**: quando il QRM viene letto come lettere a caso (tanti `*` e `<HH>`, oppure quasi solo E, I, T, S, H, N, 5) la riga non compare, così la lista mostra solo le stazioni vere.

Con un Icom gli spot restano solo in CWK: la radio non li mostra, quindi le scelte per il panorama della radio non hanno effetto.

### Contest

![⚙ › Contest](manual/it/v07-set-contest.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Numero progressivo** | Il prossimo numero da mandare con `{NR}`, a tre cifre (001…; dopo 999 diventa 1000). Sale di uno a ogni QSO registrato con Contest acceso. | 1 |
| **Nuovo contest** | Il tasto **Riporta a 001** rimette il numero a 001. | — |
| **Numeri tagliati** | Nel progressivo 0 → T e 9 → N (007 → TT7). Vale solo per `{NR}` con Contest acceso. Il 599 diventa 5NN solo se lo scrivi così nella macro. | acceso |
| **Macro del contest** | Due colonne: a sinistra **F1–F8**, a destra **Maiusc + F1–F8** (⇧). Per ogni tasto il nome e il testo. Con il tasto Contest acceso prendono il posto delle macro normali. | vedi capitolo 14 |
| **Aggiungi nel messaggio** | I tasti **+ nominativo del corrispondente** e **+ numero progressivo** inseriscono «NOMINATIVO» o «NUMERO» nel punto dove stai scrivendo. | — |

Sotto le macro c'è il promemoria del flusso: **Invio con Contest acceso: F1 CQ, poi F2 scambio, poi F3 TU e registra il QSO.** Premi **Salva** per tenere le macro.

### Log e aggiornamenti

![⚙ › Log e aggiornamenti](manual/it/v07-set-log.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Invio UDP** | Manda il QSO al programma di log (Log4OM). | acceso |
| **Formato** | Come WSJT-X/JTDX (Logged ADIF), come WSJT-X (QSO Logged) oppure ADIF in testo. | WSJT-X/JTDX |
| **Indirizzo** | Dove gira il programma di log. | 127.0.0.1 |
| **Porta UDP** | La porta della connessione di Log4OM. | 2237 |
| **File ADIF** | Il file dove si aggiunge ogni QSO. Vuoto = Documenti › CWKey › cwkey.adi. | vuoto |
| **Aggiornamenti** | Controlla su GitHub all'avvio e ogni 2 ore se c'è una nuova versione. | acceso |
| **Registro per lo sviluppatore** | **Apri la cartella del registro** apre la cartella dei file del registro; **Copia rapporto** copia negli appunti versione, sistema, radio e ultime righe del registro (capitolo 26). | — |
| **Rivedi le finestre** | **Configurazione iniziale…** riapre la finestra di benvenuto; **Finestra contributo…** riapre quella del contributo. | — |

<div class="pb"></div>

## 22. CWK for Flex: impostazioni per FlexRadio (SmartSDR)


Tutte le impostazioni di ⚙ con un FlexRadio serie 6000 o 8000 e SmartSDR (capitolo 9).

### Stazione

![⚙ › Stazione](manual/it/v07-set-station.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Lingua / Language / Idioma** | Automatica (lingua dell'installer o del sistema), Italiano, English, Español, Français, Русский o Deutsch. Vale dal prossimo avvio. | Automatica |
| **Il mio nominativo** | Il tuo nominativo: va nelle macro al posto di `{MYCALL}`, nel log e nel login del cluster. | — |
| **Le mie zone (CQ, ITU)** | Si riconoscono da sole dal nominativo; correggile solo se sei in una zona diversa da quella del prefisso. | dal nominativo |
| **Il mio nome** | Va nelle macro al posto di `{NAME}`. | — |
| **Rapporto** | Va nelle macro al posto di `{RST}`. | 599 |

### Connessione

![⚙ › Connessione (FlexRadio)](manual/it/v07-set-flex.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Tipo di radio** | SunSDR con ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) oppure Icom IC-7610 / IC-7760 (USB). Le righe sotto cambiano secondo la radio. | SunSDR |
| **Indirizzo della radio** | Vuoto = CWK trova la radio in rete. Scrivi l'IP solo se non la trova. | vuoto |
| **Porta** | La porta dell'API di SmartSDR. | 4992 |
| **Slice** | Automatica (quella con la TX) oppure una slice fissa da A a H. | Automatica |
| **Canale DAX** | Il canale DAX per l'audio; lo skimmer usa il DAX IQ con lo stesso numero (1–4). Con due operatori sulla stessa radio, ognuno il suo. | 1 |
| **Ritardo PTT → CW (ms)** | Con un Flex il ritardo si regola in SmartSDR: Settings › Radio Setup › TX › TX Delay. | in SmartSDR |

### Visualizzazione

![⚙ › Visualizzazione](manual/it/v07-set-look.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Intensità cascata** | Quanto è luminosa la cascata. Anche con Ctrl + rotella sulla cascata. | 50 |
| **Bianco dei segnali forti** | Verso sinistra i segnali fortissimi restano verdi e non abbagliano. Anche con Maiusc + rotella o con il cursore ☀. | 40 |
| **Zoom interfaccia** | Ingrandisce tutta la finestra: Automatico, 100 %…250 %. Anche con Ctrl + «+», Ctrl + «−», Ctrl + 0. | Automatico |
| **Carattere** | Il carattere del testo decodificato, dell'elenco dello skimmer, dei tasti macro e della riga di trasmissione. Uno monospazio tiene allineate le colonne. | monospazio |
| **Dimensione decodifica** | Grandezza del testo decodificato (8–48). | 15 |
| **Dimensione skimmer** | Grandezza dell'elenco dello skimmer (8–36). | 12 |
| **Dimensione tasti macro** | Grandezza delle scritte su F1–F8 (8–28). | 11 |
| **Colore del testo** | Testo decodificato ed elenco dello skimmer: bianco, verde, giallo, ambra e altri. I nominativi arancioni restano arancioni. | bianco |
| **Colore dello sfondo** | Lo sfondo della finestra: nero, antracite, grigio scuro, ardesia, grigio medio, blu notte, blu scuro, blu marino, petrolio, verde scuro, verde bosco, viola scuro, bordeaux scuro, marrone scuro. La trasparenza del tasto ◐ si applica a questo colore. | nero |
| **Testo grande** | Una sola spunta per chi vede poco: lettere e nominativi più grandi e in grassetto, cascata più alta, testo almeno 22 e skimmer almeno 16. | spenta |
| **Colori dal mio log** | Colora i nominativi secondo il tuo file cwkey.adi (letto una volta all'avvio; ogni QSO registrato si aggiunge subito). | accesa |
| **Mai collegato** | Colore dei nominativi nuovi. | verde |
| **Collegato su altra banda** | Colore dei nominativi già collegati su un'altra banda. | giallo |
| **Doppio (questa banda)** | Colore dei nominativi già collegati su questa banda. | grigio |

**I colori si vedono subito**: quando scegli un colore la finestra principale lo prende all'istante, così vedi se ti piace. **Salva** lo tiene, **Annulla** (o la chiusura della finestra) rimette quello di prima.

![Testo grande](manual/it/v07-bigtext.png)

### Decodifica

![⚙ › Decodifica](manual/it/v07-set-decode.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Motore** | Spunta = **DeepCW** (rete neurale, sbaglia molto meno, circa 2 s di ritardo). Senza spunta = **classico** (risponde subito, meno robusto). | DeepCW |
| **Pitch dalla radio** | Legge il pitch dal filtro di ricezione di ExpertSDR3 o dal pitch CW di SmartSDR. Lasciala accesa. | accesa |
| **Pitch CW (Hz)** | Il pitch da usare se «Pitch dalla radio» è spenta (200–1500). | 600 |
| **Aggancio automatico** | Il decodificatore insegue la stazione anche se è qualche decina di Hz fuori. Lasciala accesa. | accesa |
| **Soglia (classico)** | Solo per il motore classico: sensibilità (0,25–0,75). | 0,45 |
| **Autocentratura (AFC)** | Sposta il VFO per tenere il segnale sul pitch. Spenta: il decodificatore insegue da solo. Anche con il tasto AFC. | spenta |
| **Velocità RX fissa (classico)** | Solo per il classico; 0 = automatica. | 0 |
| **Cambio di frequenza** | Pulisce lo schermo quando giri la manopola o cambi banda (almeno 300 Hz). | accesa |
| **Database nominativi** | Il file MASTER.SCP, MASTER.DTA o SCP.DB da usare. Vuoto = quello dentro CWK. Con il database i nominativi noti diventano arancioni e lo skimmer corregge quelli sbagliati di un punto o una linea. | vuoto |

### Skimmer e spot

![⚙ › Skimmer e spot](manual/it/v10-set-skim-flex.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Larghezza di banda** | 48, 96 o 192 kHz. La stessa scelta dei tasti nello skimmer. | 48 kHz |
| **Soglia di rilevamento (dB)** | Quanto deve sporgere un segnale dal rumore per essere decodificato (4–20). Più alta = meno segnali deboli, meno CPU. | 5 |
| **Segnali con DeepCW** | Quanti dei segnali più forti decodificare con la rete neurale (ognuno circa lo 0,6 % di un core). | 48 |
| **Spettro rovesciato** | Scambia I e Q, se lo spettro arriva al contrario. | spenta |
| **Nominativi decodificati** | Dove vedere i nominativi: solo su CWK, solo su ExpertSDR3/SmartSDR o su entrambi. | entrambi |
| **Ultimo e penultimo 599** | Dove vedere le frecce dei 599: solo su CWK, solo sulla radio o su entrambi. | entrambi |
| **Colore spot su ExpertSDR3 / SmartSDR** | Colore dei nominativi sul panorama della radio. Carattere e grandezza li decide il programma della radio. | verde |
| **Colore ultimo 599** / **penultimo 599** | Colori dei due 599 sul panorama della radio. | rosso / arancione |
| **Spot ai programmi di log** | Il piccolo DX cluster di CWK, server Telnet su localhost. | acceso |
| **Porta Telnet** | La porta di quel server. | 7300 |
| **Cluster** | Mostra gli spot del DX cluster sulla cascata (anche con il tasto Cluster). | spento |
| **Indirizzo** (cluster) | `127.0.0.1` = Log4OM su questo PC, oppure l'indirizzo di un nodo DX cluster. | 127.0.0.1 |
| **Porta Telnet** (cluster) | La porta del cluster (Log4OM: quella del suo Cluster server). | 7373 |

Lo skimmer **nasconde da solo le righe di disturbo**: quando il QRM viene letto come lettere a caso (tanti `*` e `<HH>`, oppure quasi solo E, I, T, S, H, N, 5) la riga non compare, così la lista mostra solo le stazioni vere.

### Contest

![⚙ › Contest](manual/it/v07-set-contest.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Numero progressivo** | Il prossimo numero da mandare con `{NR}`, a tre cifre (001…; dopo 999 diventa 1000). Sale di uno a ogni QSO registrato con Contest acceso. | 1 |
| **Nuovo contest** | Il tasto **Riporta a 001** rimette il numero a 001. | — |
| **Numeri tagliati** | Nel progressivo 0 → T e 9 → N (007 → TT7). Vale solo per `{NR}` con Contest acceso. Il 599 diventa 5NN solo se lo scrivi così nella macro. | acceso |
| **Macro del contest** | Due colonne: a sinistra **F1–F8**, a destra **Maiusc + F1–F8** (⇧). Per ogni tasto il nome e il testo. Con il tasto Contest acceso prendono il posto delle macro normali. | vedi capitolo 14 |
| **Aggiungi nel messaggio** | I tasti **+ nominativo del corrispondente** e **+ numero progressivo** inseriscono «NOMINATIVO» o «NUMERO» nel punto dove stai scrivendo. | — |

Sotto le macro c'è il promemoria del flusso: **Invio con Contest acceso: F1 CQ, poi F2 scambio, poi F3 TU e registra il QSO.** Premi **Salva** per tenere le macro.

### Log e aggiornamenti

![⚙ › Log e aggiornamenti](manual/it/v07-set-log.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Invio UDP** | Manda il QSO al programma di log (Log4OM). | acceso |
| **Formato** | Come WSJT-X/JTDX (Logged ADIF), come WSJT-X (QSO Logged) oppure ADIF in testo. | WSJT-X/JTDX |
| **Indirizzo** | Dove gira il programma di log. | 127.0.0.1 |
| **Porta UDP** | La porta della connessione di Log4OM. | 2237 |
| **File ADIF** | Il file dove si aggiunge ogni QSO. Vuoto = Documenti › CWKey › cwkey.adi. | vuoto |
| **Aggiornamenti** | Controlla su GitHub all'avvio e ogni 2 ore se c'è una nuova versione. | acceso |
| **Registro per lo sviluppatore** | **Apri la cartella del registro** apre la cartella dei file del registro; **Copia rapporto** copia negli appunti versione, sistema, radio e ultime righe del registro (capitolo 26). | — |
| **Rivedi le finestre** | **Configurazione iniziale…** riapre la finestra di benvenuto; **Finestra contributo…** riapre quella del contributo. | — |

<div class="pb"></div>

<div class="pb"></div>

# Parte 5 — Altro

## 23. Finestra trasparente, colore dello sfondo e zoom


![CWK trasparente sopra il panorama (simulato)](manual/it/ill-trasparenza.png)

CWK è pensata per stare **sopra** ExpertSDR3 o SmartSDR senza coprirli.

- **Colore dello sfondo**: di serie **nero**. Si sceglie in ⚙ › Visualizzazione tra 14 colori scuri e si vede subito.
- **◐**: regola la **trasparenza** dello sfondo, sul colore che hai scelto. Clic: un passo (15 %) più trasparente; dopo il minimo torna opaco. Rotella sopra ◐: più o meno trasparente. Il testo, le lettere e i pulsanti restano pieni.
- **📌**: tiene la finestra **sempre in primo piano** (blu = acceso).
- **Zoom**: tieni premuto **Ctrl** e premi **+** per ingrandire tutto, **−** per rimpicciolire, **0** per tornare normale. Oppure ⚙ › Visualizzazione › Zoom interfaccia.

Posizione e dimensioni della finestra vengono ricordate.

## 24. Tasti rapidi e uso del mouse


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

## 25. Problemi comuni


- **SunSDR o MB1: il pallino resta grigio**: il TCI di ExpertSDR3 non è attivo, oppure indirizzo e porta in ⚙ › Connessione non sono giusti (la porta deve essere quella di ExpertSDR3, di solito 40001). Con due PC controlla anche il firewall.
- **Il pallino è arancione**: la radio non è in CW, oppure ExpertSDR3 non ha ancora mandato il suo stato.
- **Non decodifica niente**: il segnale deve essere vicino alla riga blu. Con **● Rec** salva l'audio e mandalo.
- **Le lettere arrivano in ritardo**: è normale con DeepCW (circa 2 s). Per la risposta immediata scegli il motore classico.
- **La trasmissione taglia il primo punto**: aumenta **Ritardo PTT → CW** (con un Flex il TX Delay in SmartSDR).
- **Lo skimmer rallenta il PC**: usa 48 kHz, alza la soglia di rilevamento o riduci i segnali con DeepCW.
- **Nello skimmer manca una stazione che sento**: forse è sotto la soglia di rilevamento, oppure è un beacon o una riga ripetuta senza nominativo (capitolo 12). Spegni CQ only e New only.
- **MB1: l'amplificatore non cambia banda**: vedi il capitolo 6, «Se non funziona».
- **Il QSO non arriva a Log4OM**: controlla la connessione UDP 2237 JT_MESSAGE in Log4OM e «Invio UDP» in CWK. Il QSO è comunque nel file .adi.
- **Niente nominativi del cluster**: Cluster server di Log4OM attivo, porta in ⚙ e tasto **Cluster** acceso.
- **Niente spot su ExpertSDR3 o SmartSDR**: in ⚙ › Skimmer e spot scegli la radio o «entrambi», e tieni lo skimmer acceso.
- **Contest: il numero non sale**: sale solo dopo il log, con Contest acceso (terzo Invio o Log QSO).
- **Contest: escono le macro sbagliate**: con Contest acceso escono le macro di ⚙ › Contest; spegni Contest per quelle normali.
- **DX Alert non lampeggia**: lo skimmer deve essere acceso e il DX deve essere nella banda controllata (48/96/192 kHz).
- **Il programma è in inglese**: lingua «Automatica» con Windows in inglese. Scegli Italiano in ⚙ › Stazione e riavvia.
- **Flex: pallino grigio**: SmartSDR aperto e collegato? Prova a scrivere l'IP della radio in ⚙. Controlla il firewall (capitolo 9).
- **Flex: pallino verde ma cascata e skimmer vuoti**: il firewall blocca l'UDP. Segui il passo 2 del capitolo 9.
- **Flex: le macro non trasmettono**: accendi il break-in e controlla la slice con la TX.
- **Flex: niente audio**: il canale DAX è occupato; chiudi SmartSDR DAX o metti il canale 2.
- **Flex con due operatori: un CWK ferma la decodifica dell'altro**: i due **Canale DAX** in ⚙ devono essere diversi e uguali ai DAX IQ dei due panorami in SmartSDR (capitolo 9).
- **Icom: pallino grigio, «non trovato sulle porte COM»**: cavo sulla presa giusta ([USB 1] IC-7610, [USB B] del controller IC-7760), «USB Driver» di Icom installato, nessun altro programma (logger, WSJT-X…) che tiene aperta la porta COM. Prova a scegliere la COM a mano in ⚙.
- **Icom: frequenza giusta ma niente decodifica e skimmer vuoto**: manca l'IQ. Cavo USB 3.0 sulla presa [USB 2] (IC-7610) o [USB] del deck RF (IC-7760), porta USB 3.0 del PC senza hub, «USB I/Q Package» installato, **HDSDR chiuso** (capitolo 7).
- **Icom: le macro non trasmettono**: metti **BK-IN** su SEMI o FULL e controlla che la radio sia in CW.

## 26. Segnalare un problema e mandare il registro


Il modo più veloce per far sistemare un problema è mandare allo sviluppatore il **registro** di CWK, un file di testo in cui CWK scrive tutto quello che succede con la radio.

| Sistema | Cartella | File |
|---|---|---|
| Windows | `C:\Users\<nome>\Documents\CWKey` | **cwkey-log_…txt** |

A ogni avvio CWK apre un registro nuovo, con **nominativo, radio, data e ora** nel nome, per esempio `cwkey-log_IZ0JNY_Icom_2026-12-04_1325.txt`: chi lo riceve capisce subito di chi è e quando. CWK tiene gli **ultimi 10** e cancella i più vecchi.

Non devi cercarlo: in **⚙ › Log e aggiornamenti** premi **Apri la cartella del registro**; il più recente è quello con data e ora più alte.

1. **Riproduci il problema**, così finisce nel registro.
2. Passa il mouse sul **pallino** e annota il messaggio.
3. In ⚙ › Log e aggiornamenti premi **Copia rapporto**: versione, sistema, radio e ultime righe del registro vanno negli appunti. Incollale (Ctrl + V) in un messaggio.
4. **Chiudi CWK** e allega il **registro più recente** a una segnalazione su <https://github.com/IZ0JNY/CWKey/issues>, oppure mandalo a IZ0JNY.
5. Scrivi la **radio** (SunSDR2 DX, MB1, FLEX-8600, IC-7610, IC-7760…), il **sistema** (Windows 10, Windows 11), la **versione di CWK** (in ©) e **cosa hai fatto** prima del problema.

### Registro dettagliato

In **⚙ › Log e aggiornamenti** c'è la casella **Registro dettagliato**. Accesa, nel registro finiscono anche ogni nominativo letto dallo skimmer (frequenza, dB, WPM e testo), ogni spot mandato sulla porta Telnet, i programmi che si collegano alla porta spot, i cambi di stato della radio e l'IQ ricevuto ogni minuto. Serve solo per le prove: accendila quando lo sviluppatore te lo chiede e spegnila dopo. Ogni copia di CWK (capitolo 28) scrive il suo file, con il nome della sessione nel nome del file.

## 27. Sostenere CWK


CWK nasce dalla passione per il CW. Se ti è utile, un contributo aiuta Ivan IZ0JNY e Yasu JI0VIF a continuare a svilupparlo.

<div class="donate"><a class="pp free" href="https://paypal.me/IZ0JNY">Contributo con PayPal (a piacere)</a></div>

Nel programma la stessa finestra si apre da **©** (crediti) e da **⚙ › Log e aggiornamenti › Finestra contributo…**

In fondo alla finestra contributo e nei crediti c'è la lista dei **Sostenitori**, chi ha già contribuito: grazie! La lista c'è anche nella finestra di benvenuto e CWK la aggiorna da solo da GitHub a ogni avvio.

![Crediti](manual/it/v09-credits.png)

Grazie! 73 de IZ0JNY.

## 28. Più copie di CWK sullo stesso PC


Puoi aprire **più copie di CWK insieme**, per esempio due skimmer su due ricevitori o su due radio. Ogni copia è una **sessione** con le sue impostazioni e la sua **porta spot**.

1. Apri CWK come sempre.
2. Aprilo **una seconda volta**: compare la finestra **«Aprire un'altra copia di CWK?»**.
3. Scegli una sessione già fatta oppure scrivi il nome di una **nuova sessione** (per esempio *Skimmer2*) e premi **Apri**.
4. La nuova sessione parte con una **copia delle impostazioni** di quella principale e con la **prima porta spot libera** (7301, 7302…). Cambia radio, ricevitore o porta in ⚙ come vuoi: le altre copie non cambiano.

Il nome della sessione si vede nel titolo della finestra e nel nome del file di registro. Il file dei QSO (cwkey.adi) è lo stesso per tutte le copie. Per aprire subito una sessione puoi creare un collegamento con il nome del programma seguito da `--session Skimmer2`, per esempio `CWK-EESDR.exe --session Skimmer2` (oppure `CWK-ICOM.exe`, `CWK-Flex.exe`).

### Porta spot aperta alla rete

In **⚙ › Skimmer e spot**, accanto alla porta Telnet, la casella **Dalla rete** (spenta di serie) fa collegare alla porta spot **anche gli altri PC della rete**, per esempio un programma che raccoglie gli spot di più skimmer. La prima volta Windows chiede il permesso nel firewall: consenti l'accesso.


---

CWK è fornito senza garanzie. Sviluppato da Ivan IZ0JNY e Yasu JI0VIF, con IC8TEM (parti da IP-TRX-CTRL). DeepCW è di e04 (licenza MIT, <https://github.com/e04/web-deep-cw-decoder>). cty.dat è di AD1C (<https://www.country-files.com>). Alcune immagini vengono da CWKey 1.2 e possono avere piccole differenze; quelle indicate come «simulate» sono ricostruzioni dell'interfaccia. Segnalazioni: <https://github.com/IZ0JNY/CWKey/issues>
