# CWKey — Manuale d'uso

**Decodificatore, skimmer e keyer CW per SunSDR (TCI), SunSDR MB1, FlexRadio (SmartSDR), Icom IC-7610 / IC-7760 / IC-7300 (USB), Yaesu FTDX10 (USB) e Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI)**

Versione 1.2 · Sviluppato da IZ0JNY con IC8TEM · Decodifica DeepCW di e04 · Supporto Hermes Lite 2 / Thetis: YO7SY · Licenza GNU GPL 3.0 · <https://www.iz0jny.it/cwkey/> · <https://github.com/IZ0JNY/CWKey>

![CWKey in modalità Decode](manual/it/v07-decode.png)

<div class="toc" markdown="1">

**Indice**

**Parte 1 — Per cominciare**

1. Cos'è CWKey e cosa c'è di nuovo nella 1.2
2. Installazione
3. La prima apertura: benvenuto, lingua, contributo
4. Collegare un SunSDR con ExpertSDR3 (TCI)
5. Collegare un SunSDR MB1 (TCI + CAT per l'amplificatore SPE)
6. Collegare un FlexRadio (SmartSDR)
7. Collegare un Icom IC-7610 o IC-7760 (USB)
8. Collegare un Hermes Lite 2, ANAN o Red Pitaya con Thetis (TCI)
9. La finestra di CWKey in un colpo d'occhio

**Parte 2 — Le modalità operative**

10. Modalità Decode: ascoltare e decodificare una stazione
11. Modalità Skimmer: tutta la banda in un colpo d'occhio
12. Modalità Pile Up: lavorare un DX in split
13. Modalità Contest: Invio, macro del contest e numeri progressivi
14. DX Alert: farsi avvisare quando passa un DX
15. Trasmissione e macro
16. Log QSO, Log4OM e DX cluster

**Parte 3 — Le impostazioni radio per radio**

17. Impostazioni per SunSDR con ExpertSDR3 (TCI)
18. Impostazioni per SunSDR MB1
19. Impostazioni per FlexRadio (SmartSDR)
20. Impostazioni per Icom IC-7610 / IC-7760

**Parte 4 — Altro**

21. Finestra trasparente, colore dello sfondo e zoom
22. Tasti rapidi e uso del mouse
23. Problemi comuni
24. Segnalare un problema e mandare il registro
25. Contributo volontario
26. Collegare uno Yaesu FTDX10 (USB, CAT)
27. Collegare un Icom IC-7300 (USB)
28. Più copie di CWKey sullo stesso PC

</div>

<div class="pb"></div>

## Lo sviluppo di CWKey si ferma qui

![Lo sviluppo di CWKey si ferma qui](manual/it/v12-fine.png)

Con la versione 1.2 lo sviluppo pubblico di CWKey si ferma qui. Le richieste sono state tante, ma il tempo e i contributi sono pochi.

CWKey è già completo e funzionante, e continuerà a funzionare così com'è. Il codice sorgente è libero (GNU GPL 3.0) su GitHub: chi vuole può prenderlo e portare avanti lo sviluppo.

Chi è interessato a nuovi sviluppi e al supporto può scrivere all'autore: ivan@iz0jny.it

Un grazie di cuore ai sostenitori che hanno contribuito: **Antonio I0NUM · Claudio IK0ZIO · Jabi EA2ARU · Franco I1FQH · Yasu JI0VIF**

73 e buoni DX, Ivan IZ0JNY

*Questa finestra compare una volta al primo avvio della 1.2, anche a chi aggiorna dalla 1.1.*

<div class="pb"></div>

# Parte 1 — Per cominciare

## 1. Cos'è CWKey e cosa c'è di nuovo nella 1.2

CWKey è un programma leggero per il CW. Dalla versione 0.8 è **un solo programma per quattro tipi di radio**:

- le **SunSDR** (SunSDR2 DX, PRO, QRP) con **ExpertSDR3**, collegate con il **TCI**;
- la **SunSDR MB1**, collegata con il TCI come le altre SunSDR, più una **porta CAT Kenwood** su porta seriale per l'amplificatore (per esempio **SPE Expert 1K / 1.5K**);
- i **FlexRadio serie 6000 e 8000** (FLEX-6400, 6500, 6600, 6700, FLEX-8400, 8600 e Aurora) con **SmartSDR v3 o v4**, collegati in rete con l'**API di SmartSDR**;
- gli **Icom IC-7610** e **IC-7760**, collegati con **due cavi USB**: il **CI-V** per frequenza, modo e macro e la presa **IQ** (USB 3.0) per decodifica e skimmer.

Fino alla 0.6.5 per la MB1 c'era un programma separato (CWKeyMB1). Ora basta scegliere la radio nella finestra di benvenuto o in **⚙ › Connessione**.

Non servono cavi audio, schede audio virtuali o programmi in mezzo. In un'unica finestra, che può stare trasparente sopra il panorama della radio, hai:

- la **decodifica** del segnale che ascolti, con la rete neurale **DeepCW** o con il decodificatore classico;
- una **cascata orizzontale** con le lettere sotto i segni e i nominativi accanto ai segnali;
- lo **skimmer**, che decodifica insieme tutti i segnali CW della banda visibile (48, 96 o 192 kHz);
- il **keyer** con 16 macro normali e 16 macro per il contest;
- tre modalità di lavoro che si accendono con un tasto: **Pile Up**, **Contest** e **DX Alert**;
- gli **spot** dei nominativi e dei «599» direttamente sul panorama di ExpertSDR3 o di SmartSDR (con gli Icom gli spot restano solo in CWKey);
- il **Log QSO** verso Log4OM e su un file ADIF.

CWKey **non cambia mai la tua ricezione** da solo: la radio si muove solo quando sei tu a chiederlo (clic sulla cascata o sullo skimmer, XIT, AFC).

### Le novità della 1.2

- **Yaesu FTDX10** con un solo cavo USB: CAT, decodifica dall'audio della radio e macro con il keyer della radio (capitolo 26).
- **Icom IC-7300** con un solo cavo USB: CI-V, decodifica dall'audio della radio, panorama dallo scope della radio e macro (capitolo 27).
- **Hermes Lite 2 / ANAN / Red Pitaya con Thetis** e **altri programmi con server TCI** (capitolo 8).
- **Tasto SPLIT** accanto a XIT e, con lo split acceso, una **riga rossa** sotto la frequenza con la frequenza di trasmissione e lo scarto UP/DOWN (capitolo 12).
- Al collegamento CWKey **mette la radio in CW** da sola, una volta, con tutte le radio.
- **Scheda audio** a scelta per FTDX10 e IC-7300: in automatico CWKey prende la «USB Audio CODEC» della radio anche se nel PC ci sono altre schede «CODEC».
- **Più copie di CWKey sullo stesso PC**, ognuna con le sue impostazioni e la sua porta spot; la porta spot può aprirsi **anche agli altri PC della rete** (capitolo 28).
- **Icom IC-7610 / IC-7760 su Windows**: se manca il driver IQ di Icom, una finestra spiega cosa installare e apre la pagina giusta. **Su Mac** la libreria FTDI per l'IQ è già dentro CWKey.
- **Registro dettagliato** per le prove, in ⚙ › Log e aggiornamenti (capitolo 24).
- Interfaccia e manuale anche in **romeno** (YO7SY).
- Nei sostenitori c'è anche **Yasu JI0VIF**.

### Le novità della 1.1

- **Mac**: CWKey non si chiude più all'avvio sui Mac Apple Silicon con macOS 27. Le finestre (⚙ Impostazioni, ©, DX Alert, QSO) si aprono davanti anche con il 📌 acceso, e nella barra dei menu c'è di nuovo il nome «CWKey».
- **SunSDR**: il ricevitore in ⚙ si chiama 1 o 2, come in ExpertSDR3 (prima 0 o 1). Chi aveva già scelto un ricevitore lo ritrova uguale.
- **SunSDR MB1**: con «Invio automatico» il CAT manda la frequenza di trasmissione di continuo, con split o XIT quella del VFO B (ogni mezzo secondo e subito a ogni cambio), come si aspetta l'amplificatore.
- **Licenze**: il file THIRD-PARTY-NOTICES.txt riporta il testo completo delle licenze dei componenti inclusi, tra cui la licenza MIT di DeepCW (e04).

### Le novità della 1.0 in breve

| Novità | Dove si trova | Capitolo |
|---|---|---|
| **Sei lingue**: italiano, inglese, spagnolo, francese, russo e tedesco, scelte da sole con la lingua del sistema | ⚙ › Stazione › Lingua | 3, 16–19 |
| **LED «Collegato»** e **modello della radio** (SunSDR2 DX, SunSDR MB1, FLEX-8600, IC-7610, IC-7760…) sotto Collega / Scollega | in alto a sinistra | 8 |
| **SunSDR**: casella «Permetti a CWKey di spostare il centro del panorama»: trascinando la striscia dello skimmer sposti il centro di ExpertSDR3, il VFO non cambia | ⚙ › Skimmer e spot | 16–19 |
| **IC-7610**: la porta COM viene trovata subito anche con le radio che perdevano le risposte | ⚙ › Connessione | 7 |
| **Sostenitori** anche nella finestra di benvenuto; la lista si aggiorna da sola da GitHub, senza nuova versione | finestra di benvenuto, © | 3, 24 |

### Le novità della 0.9 e 0.9.1 in breve

| Novità | Dove si trova | Capitolo |
|---|---|---|
| **Tasto 599**: accende o spegne le frecce dell'ultimo e penultimo 599, gli spot 599 e l'analisi dei 599 | riga sotto la cascata, accanto a Contest | 11 |
| **Icom**: con la banda **Sub** selezionata sulla radio la riga verde resta sul Main e la rossa segue il Sub | striscia sopra la cascata | 7 |
| **Icom**: lo skimmer non si svuota più quando muovi il VFO; il panorama resta fermo finché il VFO rimane al suo interno | Skimmer | 7 |
| **Icom**: in split la riga rossa **B TX** sta sulla frequenza di trasmissione letta dalla radio | striscia sopra la cascata | 7 |
| **IC-7760**: trovato anche quando sulla stessa porta COM risponde un altro indirizzo CI-V | ⚙ › Connessione | 7 |
| **Skimmer**: nasconde le righe di disturbo lette come lettere a caso (tanti `*`, solo E I T S H) | Skimmer | 16–19 |
| **Registro**: un file per ogni avvio, con nominativo, radio, data e ora nel nome | ⚙ › Log e aggiornamenti | 23 |
| **Sostenitori**: la lista di chi ha contribuito, nei crediti e nella finestra contributo | © | 24 |

### Le novità della 0.8

| Novità | Dove si trova | Capitolo |
|---|---|---|
| **Icom IC-7610** e **IC-7760**: decodifica, skimmer e macro con due cavi USB, senza HDSDR né cavi audio | ⚙ › Connessione › Tipo di radio | 7 |
| CWKey trova da solo la porta COM e riconosce il modello dall'indirizzo CI-V (98h IC-7610, B2h IC-7760) | ⚙ › Connessione › Porta USB: Automatica | 7 |
| **Flex: due operatori sulla stessa radio**, ognuno con il suo CWKey e il suo canale DAX IQ, senza disturbarsi | ⚙ › Connessione › Canale DAX | 6 |
| **Flex: Pile Up apre il VFO B** in SmartSDR (slice di trasmissione 1 kHz sopra) e lo chiude quando lo spegni | tasto Pile Up | 6, 11 |
| **Flex: XIT e split con una vera slice B** di trasmissione, come il tasto SPLIT di SmartSDR | tasto XIT, Pile Up | 6, 9 |

### Le novità della 0.7


| Novità | Dove si trova | Capitolo |
|---|---|---|
| Un solo programma per SunSDR, MB1 e Flex | ⚙ › Connessione › Tipo di radio | 4, 5, 6 |
| Finestra di benvenuto con nominativo e radio | al primo avvio, o ⚙ › Log e aggiornamenti | 3 |
| Lingua automatica, italiano o inglese | ⚙ › Stazione | 16–19 |
| Tasti **DX Alert**, **Pile Up** e **Contest** nella riga sotto la cascata | riga sotto la cascata | 11, 12, 13 |
| **Pile Up** si accende solo a mano ed è rosso | tasto Pile Up | 11 |
| **DX Alert**: il nominativo del DX lampeggia quando lo decodifica | tasto DX Alert | 13 |
| **Macro del contest** separate, nella scheda ⚙ › Contest | ⚙ › Contest | 12, 16–19 |
| Tasti **Salva** e **Annulla** nella scheda Macro | scheda Macro | 14 |
| Tasti **48 / 96 / 192 kHz** direttamente nello skimmer | barra dello skimmer | 10 |
| Freccette **⌃ ⌄** su XIT e WPM | in alto (XIT) e in basso (WPM) | 9, 14 |
| La targhetta XIT non si sposta più | in alto | 9 |
| **Colore dello sfondo** a scelta, di serie nero | ⚙ › Visualizzazione | 16–19, 20 |
| I colori scelti in ⚙ si vedono subito | ⚙ › Visualizzazione | 16–19 |
| Righe di rumore e beacon nascosti nello skimmer | automatico | 10 |
| Cascata e panorama più puliti (solo grafica) | automatico | 9, 10 |
| Finestra del contributo volontario | dopo un po' di uso, o ⚙ › Log e aggiornamenti | 24 |

### Come decodifica DeepCW

![Come lavora DeepCW](manual/it/ill-deepcw.png)

DeepCW (di e04) non conta le lunghezze di punti e linee come i decodificatori classici: trasforma l'audio in un'immagine (spettrogramma) e una rete neurale la «legge». Per questo sbaglia molto meno con rumore, QSB, manipolazione a mano irregolare e stazioni vicine. Il prezzo è un ritardo di circa **2 secondi**: le ultime lettere compaiono prima in grigio e poi diventano bianche quando sono sicure. Se preferisci la risposta immediata puoi passare al motore **classico** in ⚙ › Decodifica.

## 2. Installazione

Tutti i file si scaricano dalla pagina **Releases**: <https://github.com/IZ0JNY/CWKey/releases/latest>

| Sistema | File da scaricare |
|---|---|
| Windows 10 e 11 (64 bit) | **CWKey-1.2-Setup.exe** |
| Linux (x86_64) | **CWKey-1.2-x86_64.AppImage** |
| Mac con chip Apple (M1, M2, M3, M4) | **CWKey-1.2-macOS-AppleSilicon.zip** |
| Mac con processore Intel | **CWKey-1.2-macOS-Intel.zip** |
| Manuale | **CWKey-Manuale.pdf** (italiano), **CWKey-Manual.pdf** (inglese), **CWKey-Manual-ES.pdf** (spagnolo), **CWKey-Manual-FR.pdf** (francese), **CWKey-Manual-DE.pdf** (tedesco), **CWKey-Manual-RU.pdf** (russo) |

Il database dei nominativi (**MASTER.SCP**) e l'elenco dei prefissi (**cty.dat**) sono già dentro il programma: non devi scaricare altro.

### Windows 10 e 11

1. Scarica **CWKey-1.2-Setup.exe** e aprilo con un doppio clic.
2. L'installer chiede la lingua (italiano o inglese). Con la lingua «Automatica» CWKey userà quella scelta qui.
3. Segui i passi: l'installer crea l'icona nel menu Start e, se vuoi, sul desktop, e installa anche questo manuale.
4. Il programma non è firmato digitalmente, quindi Windows SmartScreen può dire «Windows ha protetto il PC». Premi **Ulteriori informazioni** e poi **Esegui comunque**.

**Se avevi CWKey 0.6 o SunKey**: l'installer prende il suo posto. Impostazioni, macro e log ADIF restano quelli di prima e li ritrovi al primo avvio.

**Se avevi CWKeyMB1** (il programma separato per la MB1, fino alla 0.6.5): al primo avvio CWKey riprende da solo le sue impostazioni e le sue macro, con la radio già su **SunSDR MB1** e la porta CAT accesa. Dopo aver controllato che tutto funzioni puoi disinstallare CWKeyMB1.

### Linux

1. Scarica **CWKey-1.2-x86_64.AppImage**.
2. Rendilo eseguibile: tasto destro › Proprietà › Permessi › «Consenti l'esecuzione», oppure dal terminale `chmod +x CWKey-1.2-x86_64.AppImage`.
3. Avvialo con un doppio clic.

### macOS

1. Scarica lo zip giusto per il tuo Mac. Se non sai quale hai: menu Apple › **Informazioni su questo Mac**, alla voce «Chip» (Apple M…) o «Processore» (Intel).
2. Scompatta lo zip e trascina **CWKey** nella cartella **Applicazioni**.
3. L'app non è firmata da Apple, quindi la prima volta macOS può dire che è «danneggiata». Non lo è: è la quarantena di macOS. Apri il **Terminale** (Applicazioni › Utility › Terminale), scrivi questo comando e premi Invio:
    `xattr -cr /Applications/CWKey.app`
4. Avvia CWKey. Se compare ancora un avviso, vai in **Impostazioni di Sistema › Privacy e sicurezza** e in fondo premi **Apri comunque**.

ExpertSDR3 e SmartSDR girano su Windows. Su Linux e macOS CWKey si collega in rete: al PC Windows dove gira ExpertSDR3 (capitolo 4) oppure direttamente al FlexRadio (capitolo 6).

## 3. La prima apertura: benvenuto, lingua, contributo

### La finestra di benvenuto

![Finestra di benvenuto](manual/it/v07-firstrun.png)

La prima volta che apri CWKey compare la finestra **Benvenuto in CWKey**. Chiede solo due cose:

1. **Il tuo nominativo**. Mentre lo scrivi, sotto compaiono il paese e le tue **zone CQ e ITU**, riconosciute dal prefisso: non devi scriverle tu.
2. **La tua radio**: scegli **SunSDR con ExpertSDR3 (TCI)**, **SunSDR MB1**, **FlexRadio (SmartSDR)** oppure **Icom IC-7610 / IC-7760 (USB)**. Sotto compare in due righe cosa fare sulla radio e il campo che serve:
    - SunSDR e MB1: la **porta TCI** (di serie **40001**, deve essere la stessa di ExpertSDR3);
    - MB1: la porta TCI come sopra; in più CWKey accende la porta CAT per l'amplificatore sulla **COM1 a 4800 baud** (porta e velocità si cambiano in ⚙ › Connessione);
    - Flex: niente da scrivere, CWKey trova la radio da solo in rete (porta 4992);
    - Icom: niente da scrivere, CWKey trova da solo la porta COM del cavo USB (capitolo 7).
3. Premi **Comincia**.

In fondo alla finestra trovi i nomi dei **sostenitori** che aiutano CWKey.

Tutto quello che scegli qui si può cambiare dopo con il tasto **⚙**. Per rivedere questa finestra: **⚙ › Log e aggiornamenti › Configurazione iniziale…**

### La lingua

CWKey parla **italiano, inglese, spagnolo, francese, russo e tedesco**. In **⚙ › Stazione › Lingua** scegli:

- **Automatica**: la lingua scelta nell'installer; se manca, quella di Windows o del sistema (se non è una delle sei, inglese).
- **Italiano**, **English**, **Español**, **Français**, **Русский** o **Deutsch**: sempre quella lingua.

Il manuale è disponibile nelle stesse sei lingue.

La nuova lingua vale **dal prossimo avvio** di CWKey.

### La finestra del contributo

![Finestra del contributo](manual/it/v07-support.png)

CWKey è gratuito. Dopo un po' che lo usi (più di 5 usi del tasto Contest, oppure un mese) compare una volta la finestra del **contributo volontario**: se ti piace puoi mandare un piccolo contributo con il pulsante **Contributo con PayPal (a piacere)**, oppure chiuderla. Con **Non mostrare più** non torna. Non blocca niente e il programma funziona tutto in ogni caso. Si può riaprire da **⚙ › Log e aggiornamenti › Finestra contributo…** (capitolo 25).

## 4. Collegare un SunSDR con ExpertSDR3 (TCI)

![Schema dei collegamenti con un SunSDR](manual/it/ill-schema.png)

- **ExpertSDR3 ↔ CWKey (TCI, porta 40001)**: l'unico collegamento indispensabile. Da qui arrivano audio di ricezione, flusso IQ per lo skimmer, frequenza, modo e pitch. Nell'altra direzione CWKey manda il CW da trasmettere, lo split (XIT) e gli spot da disegnare sul panorama.
- **CWKey → Log4OM (UDP 2237)**: facoltativo. Il nominativo che stai lavorando e i QSO registrati.
- **Log4OM → CWKey (telnet 7373)**: facoltativo. Gli spot del DX cluster sulla cascata.
- **CWKey → altri programmi (telnet localhost:7300)**: facoltativo. CWKey fa da piccolo DX cluster con le stazioni dello skimmer.

### Passo 1 — Attiva il TCI in ExpertSDR3

1. In ExpertSDR3 apri **Options › TCI**.
2. Metti la spunta su **Enable**. La porta di serie è **40001**: lasciala così, oppure annota quella che c'è.
3. Se CWKey gira su un altro computer, annota l'indirizzo IP del PC con ExpertSDR3 (per esempio `192.168.1.20`).

### Passo 2 — Metti la radio in CW

Scegli il modo **CW** (CWU o CWL) e un filtro CW normale. CWKey legge da solo frequenza, modo e **pitch**, che prende dal centro del filtro di ricezione.

### Passo 3 — Scegli la radio in CWKey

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

1. Sintonizza una stazione CW e portala sulla **riga blu** della cascata (manopola di ExpertSDR3 o clic sulla traccia nella cascata di CWKey). Dopo un paio di secondi il testo compare sotto.
2. Metti la potenza bassa o un carico fittizio. Scrivi `TEST` nella riga in basso e premi **Invio**: la radio trasmette e il testo scorre in arancione. **Esc** o **Stop** fermano subito.
3. Se l'amplificatore o il relè d'antenna commutano in ritardo, aumenta **Ritardo PTT → CW** in ⚙ › Connessione (di serie 30 ms).

## 5. Collegare un SunSDR MB1 (TCI + CAT per l'amplificatore SPE)

La **MB1** si collega a CWKey esattamente come le altre SunSDR, con il **TCI** di ExpertSDR3 (capitolo 4, passi 1–5). In più CWKey ha una **porta CAT** che emula una radio **Kenwood** su una porta seriale **COM** del retro della MB1. Serve agli apparati che leggono frequenza e modo da un cavo seriale, prima di tutto gli **amplificatori** come lo **SPE Expert 1K o 1.5K**, che così cambiano banda da soli quando cambi banda su ExpertSDR3. La frequenza arriva da ExpertSDR3 con il TCI e CWKey la passa sulla porta COM: non serve nessun altro programma.

![Connessione con la MB1](manual/it/v07-set-mb1.png)

### Passo 1 — Il cavo

Collega con un **cavo seriale** una porta **COM** del retro della MB1 alla presa **CAT** dell'amplificatore. Per sapere che numero ha la porta in Windows: tasto destro su **Start › Gestione dispositivi › Porte (COM e LPT)**.

### Passo 2 — Le impostazioni in CWKey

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

Nel menu dell'amplificatore, per la porta CAT collegata, scegli **KENWOOD** e la **stessa velocità** messa in CWKey (per esempio 4800). Poi cambia banda su ExpertSDR3: l'amplificatore deve seguirla.

### Cosa capisce la porta CAT

CWKey risponde ai comandi Kenwood più usati: **FA** e **FB** (frequenza dei VFO A e B), **IF** (stato completo), **MD** (modo), **ID** (modello), **TX**/**RX**, **FT**/**FR** (VFO di trasmissione e ricezione), **AI** (informazioni automatiche), **KS** (velocità CW), **KY** (testo CW), **SM** (S-meter) e **PS** (accensione).

### Se non funziona

- **L'amplificatore non cambia banda**: controlla che la porta CAT sia accesa e che porta COM e velocità siano le stesse dell'amplificatore, impostato su KENWOOD. Il pallino in alto deve essere verde: senza TCI la frequenza non arriva.
- **La porta non si apre**: un altro programma la sta usando: chiudilo, oppure scegli un'altra COM.
- **Il numero della COM non c'è nell'elenco**: guarda in Gestione dispositivi se Windows la vede; un adattatore USB-seriale compare con il suo numero dopo averlo collegato.
- **ExpertSDR3 ha SDR/PC/SPK in grigio** (niente audio sulla MB1): è un problema del driver audio del PC, non di CWKey. Sulle schede Realtek installa il driver Realtek HD classico e disattiva l'audio Intel del monitor (Intel Display Audio).

## 6. Collegare un FlexRadio (SmartSDR)

CWKey si collega ai **FlexRadio serie 6000 e 8000** con **SmartSDR v3 o v4**, in rete, con l'**API di SmartSDR** (porta 4992). Tutto il resto del manuale vale anche per il Flex; qui ci sono la configurazione e le differenze. Le procedure sono quelle provate su un **FLEX-8600** con **SmartSDR v4.2**.

![Come si collega CWKey a un FlexRadio](manual/it/ill-schema-flex.png)

### Passo 1 — Prepara SmartSDR

1. Accendi la radio e apri **SmartSDR** (o usa il **Maestro**). Deve restare aperto: CWKey lavora sulle sue slice.
2. Metti in **CW** la slice che vuoi usare, di solito quella con la **TX** (scritta TX rossa).
3. Accendi il **break-in** (QSK o semi break-in) nel pannello CW: CWKey trasmette con il **CWX** della radio e senza break-in il CWX non va in trasmissione.
4. Imposta in SmartSDR il **pitch CW** che preferisci: CWKey lo legge da lì.

Non serve il programma **SmartSDR DAX**: CWKey chiede alla radio audio e IQ direttamente in rete. Se SmartSDR DAX è aperto può occupare il **canale DAX 1**: chiudilo, oppure in ⚙ scegli il canale **2**.

### Passo 2 — Abilita CWKey nel firewall di Windows (obbligatorio)

Audio e IQ del Flex arrivano in **UDP**. Con la rete di Windows impostata come **Pubblica** il firewall li blocca: il pallino diventa verde ma cascata e skimmer restano vuoti.

![Consentire CWKey nel firewall di Windows (simulato)](manual/it/ill-firewall.png)

1. Trova **CWKey.exe**: clic destro sull'icona di CWKey › **Apri percorso file**.
2. Premi **Start**, scrivi **Consenti app attraverso Windows Firewall** e aprilo.
3. Premi **Modifica impostazioni**.
4. Premi **Consenti un'altra app…** › **Sfoglia…**, scegli **CWKey.exe** e premi **Aggiungi**.
5. Nell'elenco spunta per **CWKey** **tutte e due** le caselle: **Privata** e **Pubblica**.
6. Premi **OK** e **riavvia CWKey**.

Se Windows mostra da solo l'avviso «Windows Defender Firewall ha bloccato alcune funzionalità», spunta reti private **e** pubbliche e premi **Consenti accesso**.

### Passo 3 — Scegli la radio in CWKey

![Connessione con un FlexRadio](manual/it/v07-set-flex.png)

Apri **⚙ › Connessione** e in **Tipo di radio** scegli **FlexRadio (SmartSDR)**:

| Impostazione | A cosa serve |
|---|---|
| **Indirizzo della radio** | Lascialo **vuoto**: CWKey trova la radio sulla rete di casa. Scrivi l'IP solo se la radio è su un'altra rete o non viene trovata. |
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

Dalla 0.8 due operatori possono usare **lo stesso Flex** ognuno con il suo PC, il suo SmartSDR e il suo CWKey (per esempio una stazione multi-operatore con due postazioni, sinistra e destra), senza che un CWKey tolga l'IQ all'altro.

1. Su ogni PC apri **SmartSDR** e collegalo alla radio: ogni postazione ha il suo panorama e la sua slice.
2. In SmartSDR assegna a ogni panorama un **DAX IQ diverso**: per esempio **1** alla postazione di sinistra e **2** a quella di destra.
3. In CWKey, su ogni PC, apri **⚙ › Connessione** e metti nel **Canale DAX** lo **stesso numero** del DAX IQ della tua postazione (sinistra **1**, destra **2**). Lascia **Slice: Automatica**.
4. Premi **Salva**.

Cosa fa CWKey:

- si lega alla postazione SmartSDR **del suo PC** (la riconosce dal nome del computer), non a quella dell'altro operatore;
- con **Slice: Automatica** segue la slice del panorama che ha già il **tuo** DAX IQ;
- **non sposta mai** un panorama che un altro programma sta già ricevendo: lo skimmer dell'altro operatore continua a decodificare.

Se un CWKey prende il canale sbagliato, controlla che i due numeri DAX in ⚙ siano diversi e uguali a quelli dei panorami in SmartSDR.

### Pile Up e split con il Flex

Con il Flex lo split è una **vera slice di trasmissione B** sullo stesso panorama, come quando premi **SPLIT** in SmartSDR:

- **Pile Up acceso**: CWKey apre il **VFO B** (slice B, in CW, con la TX) **1 kHz sopra** la slice A. Poi la sposti con un clic sulla riga del Pile Up o con il clic destro sul panorama (capitolo 12).
- **Pile Up spento**: CWKey chiude la slice B e la trasmissione torna sulla slice A, a meno che l'**XIT** sia acceso.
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
| Ritardo PTT → CW | in ⚙ di CWKey | in SmartSDR: TX Delay |
| Abbreviazioni unite | tutte (`\|SK\|`, `\|KN\|`, `\|AR\|`, `\|BT\|`) | solo `\|AR\|` e `\|BT\|` |
| Spot e 599 | sul panorama di ExpertSDR3 | sul panadapter di SmartSDR |
| Porta CAT per l'amplificatore | solo con la MB1 | no |

## 7. Collegare un Icom IC-7610 o IC-7760 (USB)

CWKey si collega all'**IC-7610** e all'**IC-7760** con **due cavi USB**, senza cavi audio, senza schede audio virtuali e senza HDSDR:

- il **cavo CI-V** porta frequenza, modo, split, velocità e pitch CW, e le **macro** che la radio trasmette con il suo keyer;
- il **cavo IQ (USB 3.0)** porta il segnale IQ della radio (1,92 MHz): da qui CWKey ricava **l'audio del decodificatore** e lo **skimmer** a 48, 96 o 192 kHz.

![Come si collega CWKey a un Icom IC-7610 o IC-7760](manual/it/ill-schema-icom.png)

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
2. Scarica e installa il **USB I/Q Package for HDSDR** della tua radio (**IC-7610** o **IC-7760**): contiene il driver **FTDI D3XX** della presa IQ. CWKey **non usa HDSDR**: il pacchetto serve solo per il driver. Se l'installazione chiede HDSDR, installalo prima (è gratuito).
3. Collega i cavi **solo a installazione finita**, come chiede Icom. Sull'IC-7760 **spegni il controller** prima di collegare o staccare il cavo USB.
4. In **Gestione dispositivi**, sotto **Porte (COM e LPT)**, compare la porta COM della radio (sull'IC-7760 è «IC-7760 Serial Port A (CI-V)»).

### Passo 2 — Prepara la radio

1. **MENU › SET › Connectors › CI-V**:
    - **CI-V USB Baud Rate** (IC-7760: **CI-V Baud Rate**): **Auto**;
    - **CI-V Address**: lascia quello di fabbrica (**98h** IC-7610, **B2h** IC-7760). Se l'hai cambiato CWKey lo trova lo stesso;
    - **CI-V Transceive**: **ON**;
    - **CI-V USB Echo Back** (IC-7760: **CI-V USB (A) Echo Back**): **OFF**.
2. Metti la radio in **CW**.
3. Accendi il **break-in**: tasto **BK-IN** su **SEMI** o **FULL**. Senza break-in la radio non va in trasmissione da sola con le macro.
4. Il ritardo tra PTT e primo segno e il pitch si regolano **nella radio** (BK-IN Delay, CW Pitch): CWKey legge il pitch e la velocità del keyer dalla radio.

### Passo 3 — Scegli la radio in CWKey

![⚙ › Connessione con un Icom](manual/it/v08-set-icom.png)

Nella finestra di benvenuto, oppure in **⚙ › Connessione › Tipo di radio**, scegli **Icom IC-7610 / IC-7760 (USB)**:

| Impostazione | A cosa serve |
|---|---|
| **Porta USB** | Lascia **Automatica (la trovo io)**: CWKey prova le porte COM e le velocità e usa quella dove risponde la radio. Dall'indirizzo CI-V capisce anche il modello (98h IC-7610, B2h IC-7760). Scegli una COM a mano solo se vuoi fissarla. |

Premi **Salva**.

### Passo 4 — Controlla e prova

| Pallino | Con un Icom | Cosa fare |
|---|---|---|
| **grigio** | radio non trovata sulle porte COM | cavo CI-V sulla presa giusta? «USB Driver» installato? porta usata da un altro programma? |
| **arancione** | collegato, ma la radio non è in CW | metti la radio in CW |
| **verde** | collegato e in CW | tutto a posto |
| **rosso** | stai trasmettendo | — |

Passa il mouse sulla frequenza in alto: compare il modello trovato e la porta, per esempio «IC-7610 via CI-V COM5 115200».

1. Sintonizza una stazione CW: compare nella cascata e sotto il testo. **L'audio del decodificatore arriva dal cavo IQ**: senza il cavo USB 3.0 CWKey comanda la radio e trasmette le macro, ma non decodifica.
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
| Ritardo PTT → CW | in ⚙ di CWKey | nella radio (BK-IN Delay) |
| Abbreviazioni unite | tutte | tutte (`\|SK\|`, `\|KN\|`, `\|AR\|`, `\|BT\|`) |
| Spot e 599 | sul panorama di ExpertSDR3 | solo in CWKey (la radio non riceve spot) |

### Windows, Linux e macOS

I pacchetti Icom per l'IQ sono **per Windows**. Su Linux e macOS il CI-V funziona con la porta seriale del cavo USB, mentre per l'IQ serve la libreria **libftd3xx** di FTDI (ftdichip.com) installata nel sistema. Su Windows la libreria FTDI è già dentro CWKey e si usa se il sistema non ne ha una.

**IC-7760**: usa la stessa presa IQ e gli stessi comandi dell'IC-7610 (guida Icom «IC-7760 I/Q Output Reference Guide»); cambiano l'indirizzo CI-V (B2h) e le prese. CWKey è stato provato su IC-7610 e IC-7760 veri.

## 8. Collegare un Hermes Lite 2, ANAN o Red Pitaya con Thetis (TCI)

CWKey funziona anche con le radio **OpenHPSDR**: **Hermes Lite 2** (HL2 e HL2+), **ANAN** (Apache Labs) e **Red Pitaya** (con firmware compatibile HPSDR). CWKey non comanda la radio direttamente: la comanda **Thetis**, e CWKey si collega al **server TCI di Thetis**, come con ExpertSDR3. Thetis resta con tutto quello che ha; CWKey aggiunge decodifica, skimmer, Pile Up, Contest e macro.

> Provato su un **Hermes Lite 2 con Thetis**: collegamento, decodifica, skimmer e trasmissione. Non ancora provato con ANAN, Red Pitaya o altri programmi TCI: se qualcosa non va, manda il file di registro (capitolo 24).

### Cosa serve

- **Thetis 2.10.3.13 o più recente**. Solo da questa versione Thetis manda via TCI l'**audio** (decodifica) e il **flusso IQ** (skimmer) e accetta le **macro CW** (trasmissione). Le versioni precedenti via TCI fanno solo il controllo della radio.
- Per l'Hermes Lite 2 si usa di solito la versione di Thetis per l'HL2 (per esempio quella curata da MI0BOT): controlla nelle note di rilascio che abbia audio e IQ via TCI.
- **Un solo programma comanda la radio**: il protocollo OpenHPSDR ammette un solo «padrone» sull'HL2, ed è Thetis. CWKey parla solo con Thetis, quindi i due non si pestano i piedi.

### Passo 1 — Accendi il server TCI in Thetis

1. In Thetis apri **Setup** e cerca la sezione **TCI Server** (nelle versioni recenti in **Serial/Network/Midi CAT › Network**; il nome può cambiare un po' da una versione all'altra).
2. Accendi il server. La porta di Thetis di solito è **50001**. Se sullo stesso PC un altro server TCI usa la 50001 (per esempio un ExpertSDR3 recente), scegli un'altra porta, per esempio 50051.
3. Spunta **TCI emulate ExpertSDR3** (già spuntata nelle installazioni nuove da Thetis 2.10.3.14): così Thetis si comporta come ExpertSDR3 e CWKey riceve tutto quello che si aspetta.
4. Se CWKey gira su un altro PC, il server deve ascoltare sull'indirizzo di rete del PC, non solo su `127.0.0.1`.

### Passo 2 — Metti la radio in CW

In Thetis scegli **CWU** o **CWL** e un filtro CW normale. CWKey prende il pitch dal centro del filtro di ricezione dichiarato da Thetis: lascia spuntato **Pitch dalla radio**.

### Passo 3 — Scegli la radio in CWKey

Nella finestra di benvenuto (o in **⚙ › Collegamento**) scegli **Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI)**. La porta passa da sola a **50001**; l'indirizzo è `127.0.0.1` se Thetis è sullo stesso PC. **Ricevitore** 1 è l'RX1 di Thetis, 2 l'RX2. Premi **Salva**. Il pallino ha gli stessi colori che con un SunSDR (capitolo 4); quando non è collegato, passa sopra la frase accanto per i controlli da fare con Thetis.

Tutte le altre impostazioni sono uguali a quelle del SunSDR (capitolo 17), tranne **Permetti a CWKey di spostare il centro del panorama**, che funziona solo con ExpertSDR3.

### Passo 4 — Prova ricezione, skimmer e trasmissione

1. Sintonizza una stazione CW in Thetis: traccia e testo compaiono in CWKey.
2. Accendi lo skimmer: CWKey chiede a Thetis il flusso IQ con la larghezza scelta in ⚙ (48, 96 o 192 kHz). Se i nominativi compaiono **a specchio** (una stazione sopra appare sotto), spunta **Spettro invertito (scambia I e Q)** in ⚙ › Skimmer e spot.
3. Con poca potenza o un carico fittizio scrivi `TEST` e premi **Invio**: CWKey trasmette con le macro CW del TCI, che Thetis accetta dalla 2.10.3.13. Se non esce nulla, controlla il CW (break-in, keyer) in Thetis.

### Messaggi nel registro

| Messaggio | Cosa vuol dire |
|---|---|
| «TCI: arriva l'audio (…)» / «TCI: arriva il flusso IQ (…)» | Thetis manda audio / IQ: tutto bene |
| «Thetis non ha mandato «ready»: parto con lo stato ricevuto» | normale con alcune versioni; CWKey va avanti da solo |
| «Thetis non dice il centro dell'IQ (DDS): uso la frequenza del VFO» | lo skimmer prende il VFO A come centro. Con il CTUN acceso in Thetis (panorama spostato dal VFO) le frequenze dello skimmer possono risultare spostate: riporta il panorama sul VFO |
| «TCI: nessun audio da Thetis…» / «nessun flusso IQ…» | Thetis è troppo vecchio o «emulate ExpertSDR3» non è spuntato |

### Altri programmi con server TCI

Per **deskHPSDR**, **piHPSDR**, **Quisk**, **AetherSDR** o un altro programma con server TCI scegli **Altro programma con server TCI** e scrivi la sua porta (spesso 50001). CWKey usa solo comandi TCI standard; quanto funziona dipende da cosa manda ciascun programma. I messaggi del registro qui sopra mostrano cosa arriva.

## 9. La finestra di CWKey in un colpo d'occhio

![La finestra con i numeri](manual/it/v07-ann-decode.png)

| N. | Pulsante o zona | A cosa serve |
|---|---|---|
| 1 | **Scollega / Collega** | Chiude o riapre il collegamento con la radio senza chiudere CWKey. Sotto, il **LED «Collegato»** (verde acceso con la radio collegata, grigio altrimenti) e il **modello della radio** trovato da CWKey. |
| 2 | **Pallino, frequenza e modo** | Stato del collegamento (capitolo 4) e frequenza del VFO A. Compaiono **SPLIT** quando lo split è acceso e **TX** in trasmissione. |
| 3 | **XIT** con freccette **⌃ ⌄** | Piccolo split di trasmissione per i pileup, fino a ±50 Hz. Clic sulla targhetta: acceso/spento. Freccette o rotella: ±10 Hz. Maiusc + rotella: ±1 Hz. Clic destro: cambia il segno. Capitolo 12. |
| 4 | **WPM, rapporto, S/N** | Velocità della stazione ricevuta, rapporto linea/punto e segnale/rumore in dB. Senza segnale mostra il pitch. |
| 5 | **Decodifica / Skimmer / Macro** | Le tre schede del programma. |
| 6 | **◐ 📌 © ⚙** | ◐ trasparenza dello sfondo; 📌 sempre in primo piano (blu = acceso); © crediti e aggiornamenti; ⚙ impostazioni. Con una nuova versione compare anche il tasto verde **⬆**. |
| 7 | **Cascata** | Il segnale nel tempo, da sinistra (passato) a destra (presente). Scala a sinistra in Hz audio. |
| 8 | **Riga blu (pitch)** | Dove ascolta il decodificatore. Clic su un'altra traccia: la radio la porta qui. |
| 9 | **Lettere sotto i segni** | Ogni lettera sotto i segni che l'hanno prodotta: bianca se sicura, grigia mentre DeepCW ci lavora. |
| 10 | **Nominativi a destra** | Verdi quelli decodificati, azzurri con ◆ quelli del DX cluster. |
| 11 | **DX Alert · Pile Up · Contest** | I tasti delle tre modalità (capitoli 12, 13, 14). Nello skimmer stanno accanto a 48/96/192 kHz. |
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

# Parte 2 — Le modalità operative

CWKey ha due schermate principali, **Decodifica** e **Skimmer**, e tre modalità che si accendono con un tasto e si possono usare insieme:

| Modalità | Tasto | Quando si usa | Colore da accesa |
|---|---|---|---|
| **Decode** | scheda **Decodifica** | QSO normali: ascolti una stazione e la decodifichi | scheda blu |
| **Skimmer** | scheda **Skimmer** | vedere chi c'è in tutta la banda | scheda blu |
| **Pile Up** | **Pile Up** | lavorare un DX che ascolta in split («UP») | **rosso** |
| **Contest** | **Contest** | contest: Invio fa tutto, macro e numeri del contest | **blu** |
| **DX Alert** | **DX Alert** | aspettare un DX preciso e farsi avvisare | **giallo**, lampeggia quando passa |

## 10. Modalità Decode: ascoltare e decodificare una stazione

È la schermata di tutti i giorni: ascolti una stazione, la leggi e le rispondi.

![Modalità Decode](manual/it/v07-decode.png)

### Passo passo

1. Premi la scheda **Decodifica** in alto.
2. **Porta la stazione sulla riga blu**: gira la manopola della radio, oppure fai **un clic sulla sua traccia** nella cascata. La radio si sposta e mette quel segnale sul pitch.
3. Dopo circa 2 secondi il testo compare sotto la cascata e nella zona del testo. Le lettere grigie diventano bianche quando DeepCW è sicuro.
4. In alto leggi la **velocità** (WPM) della stazione, il rapporto linea/punto e il segnale/rumore.
5. Il **nominativo** della stazione è arancione se è nel database: **un clic** e va nella casella Nominativo in basso.
6. Rispondi con le macro (capitolo 15) e registra con **Log QSO** (capitolo 16).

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

2. **Doppio clic su una parola qualunque**: CWKey la controlla con **cty.dat**. Se è un nominativo valido va nella casella e in alto compare il paese con ✓; se non lo è (per esempio «CQ», «TEST», «5NN») compare un avviso rosso con il motivo.

![Nominativo valido](manual/it/dclick-ok.png)

3. **A mano**: scrivilo nella casella. Il testo è centrato e in grassetto.

Accanto alla casella CWKey ti dice se la stazione è **già nel tuo log** (file cwkey.adi): niente scritta se è nuova, «**altra banda**» se l'hai collegata su un'altra banda, «**DOPPIO**» se l'hai già collegata su questa banda. Anche il colore del nominativo cambia (di serie verde nuovo, giallo altra banda, grigio doppio; si cambiano in ⚙ › Visualizzazione).

### L'XIT: il piccolo split per i pileup

![XIT spento (sopra) e acceso (sotto)](manual/it/v07-xit.png)

1. **Clic sulla targhetta XIT**: si accende (blu) e la radio va in **SPLIT**. Un altro clic la spegne (grigia). La targhetta resta sempre nello stesso punto.
2. **Freccetta ⌃** o **rotella in su** sopra la targhetta: +10 Hz. **Freccetta ⌄** o **rotella in giù**: −10 Hz. La rotella funziona su tutta la targhetta, anche senza cliccarci.
3. **Maiusc + rotella**: ±1 Hz, per la regolazione fine.
4. **Clic destro** sulla targhetta: cambia il segno (+20 ↔ −20).
5. Il massimo è ±50 Hz.

Con un SunSDR o una MB1 l'XIT è uno **split vero**: CWKey mette il **VFO B** a pochi Hz dal VFO A e accende lo SPLIT di ExpertSDR3. Ascolti su A, la tua chiamata esce da B, e quando giri la manopola B segue A. Con un **Flex** CWKey usa l'**XIT della slice**.

### Gli altri tasti della riga sotto la cascata

- **Cluster**: mostra o nasconde i nominativi del DX cluster (azzurri con ◆).
- **AFC**: autocentratura. Accesa, CWKey sposta il VFO per tenere il segnale sul pitch. Di serie spenta: il decodificatore insegue da solo la stazione.
- **● Rec**: salva l'**ultimo minuto di audio** in un file WAV in Documenti › CWKey. Serve per mandare allo sviluppatore un segnale che non si decodifica bene.
- **✕ Pulisci** (Ctrl + Canc): svuota il testo e le lettere sotto la cascata.

### Cambio di frequenza

Quando giri la manopola o cambi banda (almeno 300 Hz, a manopola ferma) lo schermo si pulisce da solo. Se vai su un segnale che lo skimmer stava già seguendo, lo schermo riparte con il testo che lo skimmer aveva decodificato. I clic sulla cascata non puliscono. Si spegne in ⚙ › Decodifica › Cambio di frequenza.

## 11. Modalità Skimmer: tutta la banda in un colpo d'occhio

Lo skimmer decodifica **tutti** i segnali CW della banda ricevuta, mentre tu continui a lavorare. Usa il flusso IQ della radio (48, 96 o 192 kHz).

![Skimmer con i numeri](manual/it/v07-ann-skimmer.png)

| N. | Pulsante o zona | A cosa serve |
|---|---|---|
| 1 | **48 kHz · 96 kHz · 192 kHz** | Larghezza della banda controllata dallo skimmer. Un clic e riparte subito con la nuova larghezza. Più banda = più CPU. |
| 2 | **DX Alert** | Il DX che stai aspettando (capitolo 14). Giallo con il nominativo; lampeggia quando lo decodifica. |
| 3 | **Pile Up** | Modalità Pile Up, rossa da accesa (capitolo 12). |
| 4 | **Contest** | Modalità Contest, blu da accesa (capitolo 13). |
| 5 | **Riga di stato** | Quante stazioni ha trovato, la larghezza e quanti segnali decodifica con DeepCW. |
| 6 | **CQ only · New only** | CQ only: solo chi chiama CQ o TEST. New only: solo i nominativi mai collegati o collegati su un'altra banda (niente doppi). |
| 7 | **Skimmer ON** | Accende e spegne lo skimmer. Resta acceso anche in Decodifica e Macro. |
| 8 | **Panorama della banda** | Spettro con frequenze e segnali. Clic: ascolto su VFO A. Clic destro: trasmissione in split su VFO B. Rotella: zoom. |
| 9 | **Frecce rossa (1) e arancione (2)** | Ultimo e penultimo «599/5NN» decodificato (con Pile Up acceso). |
| 10 | **Freccia azzurra vuota «dopo?»** | Dove probabilmente ascolterà il DX la prossima volta. |
| 11 | **Riga del Pile Up** | Con Pile Up acceso: DX, penultimo, ultimo, direzione e prossimo (capitolo 12). |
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
4. **Doppio clic su una riga**: la radio va su quella stazione e CWKey passa alla Decodifica, con in cima il testo che lo skimmer aveva già letto.

![Dallo skimmer alla decodifica](manual/it/from-skimmer.png)

5. Lo skimmer continua a lavorare dietro anche quando torni in Decodifica. Per fermarlo premi **Skimmer ON**.

### Righe nascoste: rumore e beacon

Lo skimmer **non mostra** le righe che sono quasi certamente rumore: lettere sparse una alla volta, solo segni brevissimi (E, I, T, S…), lo stesso pezzetto ripetuto all'infinito (una portante: «ESIESIESI»), e dalla 0.7 anche **lo stesso blocco ripetuto uguale senza nessun nominativo**. È il caso dei **beacon automatici**: ripetono sempre lo stesso messaggio, e con i beacon FSK l'altro tono esce come lettere a caso, ma sempre uguali. Un CQ vero, che ha il nominativo, resta.

### Il panorama della banda

Il panorama ha lo sfondo sfumato, la traccia con un leggero alone e una griglia sulle tacche della scala. **Rotella** sopra il panorama: zoom avanti e indietro (il punto sotto il mouse resta fermo). **Clic**: la radio ascolta lì (VFO A). **Clic destro**: trasmetti lì in split (VFO B; con un Flex nell'XIT della slice, fino a ±99 kHz).

### Gli spot sul panorama di ExpertSDR3 o SmartSDR

![Spot di CWKey su ExpertSDR3 (simulato)](manual/it/ill-panorama.png)

CWKey può disegnare i suoi risultati **direttamente sul panorama della radio**:

- i **nominativi decodificati** dallo skimmer come spot (di serie verdi);
- l'**ultimo 599** come «599-NOMINATIVO» (di serie rosso) e il **penultimo** (arancione).

Un clic sullo spot in ExpertSDR3 o SmartSDR porta la radio su quella stazione. Dove vederli e i colori si scelgono in ⚙ › Skimmer e spot (capitoli 17–20).

## 12. Modalità Pile Up: lavorare un DX in split

Nei pileup DX il DX trasmette su una frequenza e ascolta i chiamanti un po' più su («UP»), ogni volta su una frequenza diversa. CWKey ti aiuta in due modi: con l'**XIT** per lo split stretto (pochi Hz, capitolo 10) e con la modalità **Pile Up** per lo split largo.

![Modalità Pile Up nello skimmer](manual/it/v07-skimmer-pileup.png)

### Come funziona

Lo skimmer decodifica anche i chiamanti. Chi manda «599» o «5NN» è la stazione che il DX **ha appena collegato**: quindi il DX in quel momento ascoltava lì. Con le ultime due frequenze CWKey capisce dove sta andando il DX.

Dalla 0.7 Pile Up si accende **solo a mano**: è CWKey che lavora per te quando glielo chiedi, senza falsi allarmi.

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

**Con un Flex** il Pile Up acceso apre subito il **VFO B** in SmartSDR (una slice di trasmissione 1 kHz sopra) e spegnendolo la slice B si chiude da sola (capitolo 6). **Con un Icom** lo split usa il VFO non selezionato e il tasto SPLIT della radio, come con la SunSDR.

### Tasto SPLIT e riga TX (dalla 1.2)

Accanto a **XIT** c'è il tasto **SPLIT**. Si accende quando lo split è attivo nella radio, anche se l'hai acceso dalla radio.

- **Premilo per accendere lo split**: la trasmissione (VFO B) resta dove l'hai messa con il clic destro sullo skimmer, se è entro 20 kHz; altrimenti va **1 kHz sopra** la ricezione.
- **Premilo di nuovo per spegnere lo split**: si spegne anche l'XIT.
- Con lo split acceso, sotto la frequenza compare una **riga rossa** con la frequenza di trasmissione e lo scarto, per esempio `TX 14027.50 · UP 2.50` (`DOWN` se trasmetti sotto).
- Clic sinistro sullo skimmer o sulla cascata: ricezione. Clic destro: trasmissione.

![Tasto SPLIT acceso e riga TX](manual/it/v12-split.png)

![Come si leggono le frecce del 599](manual/it/ill-pileup.png)

CWKey riconosce anche gli schemi più comuni del DX: **fisso**, **sale**, **scende**, **avanti e indietro** (come in questo esempio).

![Il DX va avanti e indietro](manual/it/v07-599-pattern.png)

## 13. Modalità Contest: Invio, macro del contest e numeri progressivi

In contest conta la velocità. Con il tasto **Contest** acceso basta il tasto **Invio** nella casella del nominativo per fare quasi tutto.

![Modalità Contest](manual/it/v07-decode-contest.png)

### Cosa cambia con Contest acceso

- Il tasto **Contest** è blu.
- I tasti **F1–F8** e **Maiusc + F1–F8** diventano le **macro del contest**, che scrivi in **⚙ › Contest** (capitoli 17–20). Le macro normali restano salve e tornano quando spegni Contest.
- **Invio** nella casella del nominativo manda la macro giusta.
- `{NR}`, il **numero progressivo**, si manda a tre cifre (001, 002…) e sale **solo dopo il log**.
- Se lo vuoi, i **numeri tagliati**: 0 → T e 9 → N (007 → TT7).

### Il flusso con Invio

| Situazione | Premi Invio e CWKey manda | Macro del contest |
|---|---|---|
| Casella del nominativo **vuota** | il **CQ** | F1 (di serie `CQ TEST {MYCALL} {MYCALL}`) |
| Hai scritto il **nominativo** | lo **scambio** | F2 (di serie `{CALL} 5NN {NR}`) |
| Ha risposto, premi ancora Invio | **TU**, il QSO si **registra da solo** e il numero sale | F3 (di serie `TU {MYCALL}`) |

### Passo passo per un contest

1. In **⚙ › Contest** premi **Riporta a 001** per ripartire da 001, e scegli se usare i **numeri tagliati**.
2. Controlla le **macro del contest** (si possono cambiare, capitoli 17–20). Premi **Salva**.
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

## 14. DX Alert: farsi avvisare quando passa un DX

Aspetti una DXpedition o una stazione rara? Scrivi il suo nominativo in **DX Alert** e CWKey ti avvisa appena lo decodifica, **ovunque nel panorama** dello skimmer.

![DX Alert: il nominativo da cercare](manual/it/v07-dxalert.png)

### Passo passo

1. Premi **DX Alert** (sotto la cascata, o nello skimmer accanto a 48/96/192 kHz).
2. Si apre una piccola finestra: scrivi il nominativo del DX (per esempio `9A44A`) e premi **OK**.
3. Il tasto diventa **giallo** e mostra **DX Alert 9A44A**.
4. Assicurati che lo skimmer sia acceso (**Skimmer ON**): è lui che cerca il DX in tutta la banda.
5. **Quando CWKey decodifica il DX** per la prima volta, in qualunque punto del panorama:
    - il tasto **DX Alert lampeggia** in giallo;
    - nello skimmer il suo **nominativo lampeggia** rosso e bianco nella **colonna dei nominativi** (il testo decodificato non lampeggia).
6. **Doppio clic sulla sua riga**: la radio va sul DX e passa alla Decodifica.
7. Se accendi anche **Pile Up**, la riga del Pile Up mostra il DX e la sua frequenza, e i 599 del DX stesso non vengono contati come chiamanti.
8. Per cambiare DX premi di nuovo **DX Alert** e scrivi un altro nominativo. Per spegnerlo, cancella il nominativo e premi **OK**: il tasto torna grigio.

Il lampeggio continua finché il DX si sente; se non lo decodifica più per due minuti si ferma e il tasto resta giallo fisso.

![Il nominativo del DX lampeggia nella colonna](manual/it/v07-skimmer-pileup-b.png)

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

Le macro del contest si cambiano invece in **⚙ › Contest** (capitoli 17–20).

### Cosa puoi scrivere nelle macro

| Scrivi | Diventa |
|---|---|
| `{MYCALL}` | il tuo nominativo |
| `{CALL}` | il nominativo nella casella in basso |
| `{RST}` | il rapporto (di solito 599) |
| `{NR}` | il numero progressivo a tre cifre (con i numeri tagliati se accesi, solo con Contest acceso) |
| `{NAME}` | il tuo nome |
| `\|SK\|` `\|KN\|` `\|AR\|` `\|BT\|` | abbreviazioni con le lettere unite (con un Flex solo AR e BT) |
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

CWKey parla con Log4OM con lo stesso protocollo UDP di **WSJT-X e JTDX**.

1. In Log4OM apri **Settings › Program Configuration › Software Integration › Connections**.
2. Aggiungi (se non c'è già) una connessione **UDP inbound** di tipo **JT_MESSAGE** sulla porta **2237**, attivala e salva.
3. In CWKey › ⚙ › Log e aggiornamenti lascia **Invio UDP** acceso, formato «come WSJT-X/JTDX», indirizzo `127.0.0.1`, porta `2237`.

Il nominativo che scrivi o prendi con un clic compare anche in Log4OM, che cerca i dati della stazione. Con un altro programma di log scegli il formato «ADIF in testo» o importa il file .adi.

### DX cluster sulla cascata

CWKey mostra sulla cascata e sul panorama dello skimmer anche i nominativi del **DX cluster**, azzurri con ◆:

- **Con Log4OM**: nelle impostazioni del cluster di Log4OM attiva il **Cluster server** interno e scrivi la sua porta in ⚙ › Skimmer e spot › DX cluster (di serie 7373, indirizzo `127.0.0.1`).
- **Con un cluster in rete**: scrivi indirizzo e porta telnet del nodo; il login è il tuo nominativo.

Il tasto **Cluster** sotto la cascata accende e spegne gli spot, che restano validi 20 minuti. Nell'altra direzione CWKey è un piccolo cluster: Log4OM e altri programmi possono collegarsi a `telnet://localhost:7300` e ricevere le stazioni dello skimmer.

<div class="pb"></div>

# Parte 3 — Le impostazioni radio per radio

Il tasto **⚙** in alto a destra apre le impostazioni. Sono divise in **sette schede**, nell'ordine: Stazione, Connessione, Visualizzazione, Decodifica, Skimmer e spot, Contest, Log e aggiornamenti. La finestra ha la misura della scheda più grande e non si scorre. In fondo ci sono **Salva** (tiene le modifiche) e **Annulla** (lascia tutto com'era). I colori si vedono subito mentre li scegli; Annulla li rimette come prima.

**Ogni capitolo di questa parte è per una radio** e riporta tutte le impostazioni, scheda per scheda, come valgono per quella radio: leggi solo il capitolo della tua.

## 17. Impostazioni per SunSDR con ExpertSDR3 (TCI)

Tutte le impostazioni di ⚙ con una SunSDR (SunSDR2 DX, PRO, QRP) collegata con il TCI di ExpertSDR3 (capitolo 4).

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
| **Database nominativi** | Il file MASTER.SCP, MASTER.DTA o SCP.DB da usare. Vuoto = quello dentro CWKey. Con il database i nominativi noti diventano arancioni e lo skimmer corregge quelli sbagliati di un punto o una linea. | vuoto |

### Skimmer e spot

![⚙ › Skimmer e spot](manual/it/v07-set-skim.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Larghezza di banda** | 48, 96 o 192 kHz. La stessa scelta dei tasti nello skimmer. | 48 kHz |
| **Soglia di rilevamento (dB)** | Quanto deve sporgere un segnale dal rumore per essere decodificato (4–20). Più alta = meno segnali deboli, meno CPU. | 5 |
| **Segnali con DeepCW** | Quanti dei segnali più forti decodificare con la rete neurale (ognuno circa lo 0,6 % di un core). | 48 |
| **Spettro rovesciato** | Scambia I e Q, se lo spettro arriva al contrario. | spenta |
| **Centro di ExpertSDR3** | «Permetti a CWKey di spostare il centro del panorama»: sulla striscia dello skimmer compare la manina e trascinando sposti il centro di ExpertSDR3, per esempio per far partire lo skimmer a 48 kHz da 14.000. Il VFO non cambia; un clic senza trascinare sposta l'ascolto come sempre. | spenta |
| **Nominativi decodificati** | Dove vedere i nominativi: solo su CWKey, solo su ExpertSDR3/SmartSDR o su entrambi. | entrambi |
| **Ultimo e penultimo 599** | Dove vedere le frecce dei 599: solo su CWKey, solo sulla radio o su entrambi. | entrambi |
| **Colore spot su ExpertSDR3 / SmartSDR** | Colore dei nominativi sul panorama della radio. Carattere e grandezza li decide il programma della radio. | verde |
| **Colore ultimo 599** / **penultimo 599** | Colori dei due 599 sul panorama della radio. | rosso / arancione |
| **Spot ai programmi di log** | Il piccolo DX cluster di CWKey, server Telnet su localhost. | acceso |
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
| **Macro del contest** | Due colonne: a sinistra **F1–F8**, a destra **Maiusc + F1–F8** (⇧). Per ogni tasto il nome e il testo. Con il tasto Contest acceso prendono il posto delle macro normali. | vedi capitolo 13 |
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
| **Registro per lo sviluppatore** | **Apri la cartella del registro** apre la cartella dei file del registro; **Copia rapporto** copia negli appunti versione, sistema, radio e ultime righe del registro (capitolo 24). | — |
| **Rivedi le finestre** | **Configurazione iniziale…** riapre la finestra di benvenuto; **Finestra contributo…** riapre quella del contributo. | — |

<div class="pb"></div>

## 18. Impostazioni per SunSDR MB1

Tutte le impostazioni di ⚙ con la SunSDR MB1: il TCI di ExpertSDR3 come le altre SunSDR, più la porta CAT per l'amplificatore (capitolo 5).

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
| **Database nominativi** | Il file MASTER.SCP, MASTER.DTA o SCP.DB da usare. Vuoto = quello dentro CWKey. Con il database i nominativi noti diventano arancioni e lo skimmer corregge quelli sbagliati di un punto o una linea. | vuoto |

### Skimmer e spot

![⚙ › Skimmer e spot](manual/it/v07-set-skim.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Larghezza di banda** | 48, 96 o 192 kHz. La stessa scelta dei tasti nello skimmer. | 48 kHz |
| **Soglia di rilevamento (dB)** | Quanto deve sporgere un segnale dal rumore per essere decodificato (4–20). Più alta = meno segnali deboli, meno CPU. | 5 |
| **Segnali con DeepCW** | Quanti dei segnali più forti decodificare con la rete neurale (ognuno circa lo 0,6 % di un core). | 48 |
| **Spettro rovesciato** | Scambia I e Q, se lo spettro arriva al contrario. | spenta |
| **Centro di ExpertSDR3** | «Permetti a CWKey di spostare il centro del panorama»: sulla striscia dello skimmer compare la manina e trascinando sposti il centro di ExpertSDR3, per esempio per far partire lo skimmer a 48 kHz da 14.000. Il VFO non cambia; un clic senza trascinare sposta l'ascolto come sempre. | spenta |
| **Nominativi decodificati** | Dove vedere i nominativi: solo su CWKey, solo su ExpertSDR3/SmartSDR o su entrambi. | entrambi |
| **Ultimo e penultimo 599** | Dove vedere le frecce dei 599: solo su CWKey, solo sulla radio o su entrambi. | entrambi |
| **Colore spot su ExpertSDR3 / SmartSDR** | Colore dei nominativi sul panorama della radio. Carattere e grandezza li decide il programma della radio. | verde |
| **Colore ultimo 599** / **penultimo 599** | Colori dei due 599 sul panorama della radio. | rosso / arancione |
| **Spot ai programmi di log** | Il piccolo DX cluster di CWKey, server Telnet su localhost. | acceso |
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
| **Macro del contest** | Due colonne: a sinistra **F1–F8**, a destra **Maiusc + F1–F8** (⇧). Per ogni tasto il nome e il testo. Con il tasto Contest acceso prendono il posto delle macro normali. | vedi capitolo 13 |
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
| **Registro per lo sviluppatore** | **Apri la cartella del registro** apre la cartella dei file del registro; **Copia rapporto** copia negli appunti versione, sistema, radio e ultime righe del registro (capitolo 24). | — |
| **Rivedi le finestre** | **Configurazione iniziale…** riapre la finestra di benvenuto; **Finestra contributo…** riapre quella del contributo. | — |

<div class="pb"></div>

## 19. Impostazioni per FlexRadio (SmartSDR)

Tutte le impostazioni di ⚙ con un FlexRadio serie 6000 o 8000 e SmartSDR (capitolo 6).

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
| **Indirizzo della radio** | Vuoto = CWKey trova la radio in rete. Scrivi l'IP solo se non la trova. | vuoto |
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
| **Database nominativi** | Il file MASTER.SCP, MASTER.DTA o SCP.DB da usare. Vuoto = quello dentro CWKey. Con il database i nominativi noti diventano arancioni e lo skimmer corregge quelli sbagliati di un punto o una linea. | vuoto |

### Skimmer e spot

![⚙ › Skimmer e spot](manual/it/v10-set-skim-flex.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Larghezza di banda** | 48, 96 o 192 kHz. La stessa scelta dei tasti nello skimmer. | 48 kHz |
| **Soglia di rilevamento (dB)** | Quanto deve sporgere un segnale dal rumore per essere decodificato (4–20). Più alta = meno segnali deboli, meno CPU. | 5 |
| **Segnali con DeepCW** | Quanti dei segnali più forti decodificare con la rete neurale (ognuno circa lo 0,6 % di un core). | 48 |
| **Spettro rovesciato** | Scambia I e Q, se lo spettro arriva al contrario. | spenta |
| **Nominativi decodificati** | Dove vedere i nominativi: solo su CWKey, solo su ExpertSDR3/SmartSDR o su entrambi. | entrambi |
| **Ultimo e penultimo 599** | Dove vedere le frecce dei 599: solo su CWKey, solo sulla radio o su entrambi. | entrambi |
| **Colore spot su ExpertSDR3 / SmartSDR** | Colore dei nominativi sul panorama della radio. Carattere e grandezza li decide il programma della radio. | verde |
| **Colore ultimo 599** / **penultimo 599** | Colori dei due 599 sul panorama della radio. | rosso / arancione |
| **Spot ai programmi di log** | Il piccolo DX cluster di CWKey, server Telnet su localhost. | acceso |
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
| **Macro del contest** | Due colonne: a sinistra **F1–F8**, a destra **Maiusc + F1–F8** (⇧). Per ogni tasto il nome e il testo. Con il tasto Contest acceso prendono il posto delle macro normali. | vedi capitolo 13 |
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
| **Registro per lo sviluppatore** | **Apri la cartella del registro** apre la cartella dei file del registro; **Copia rapporto** copia negli appunti versione, sistema, radio e ultime righe del registro (capitolo 24). | — |
| **Rivedi le finestre** | **Configurazione iniziale…** riapre la finestra di benvenuto; **Finestra contributo…** riapre quella del contributo. | — |

<div class="pb"></div>

## 20. Impostazioni per Icom IC-7610 / IC-7760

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
| **Porta USB** | **Automatica**: CWKey prova le porte COM e usa quella dove risponde la radio (velocità e indirizzo CI-V li trova da solo). Oppure scegli la COM del cavo CI-V. | Automatica |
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
| **Database nominativi** | Il file MASTER.SCP, MASTER.DTA o SCP.DB da usare. Vuoto = quello dentro CWKey. Con il database i nominativi noti diventano arancioni e lo skimmer corregge quelli sbagliati di un punto o una linea. | vuoto |

### Skimmer e spot

![⚙ › Skimmer e spot](manual/it/v10-set-skim-icom.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Larghezza di banda** | 48, 96 o 192 kHz. La stessa scelta dei tasti nello skimmer. | 48 kHz |
| **Soglia di rilevamento (dB)** | Quanto deve sporgere un segnale dal rumore per essere decodificato (4–20). Più alta = meno segnali deboli, meno CPU. | 5 |
| **Segnali con DeepCW** | Quanti dei segnali più forti decodificare con la rete neurale (ognuno circa lo 0,6 % di un core). | 48 |
| **Spettro rovesciato** | Scambia I e Q, se lo spettro arriva al contrario. | spenta |
| **Nominativi decodificati** | Dove vedere i nominativi: solo su CWKey, solo su ExpertSDR3/SmartSDR o su entrambi. | entrambi |
| **Ultimo e penultimo 599** | Dove vedere le frecce dei 599: solo su CWKey, solo sulla radio o su entrambi. | entrambi |
| **Colore spot su ExpertSDR3 / SmartSDR** | Colore dei nominativi sul panorama della radio. Carattere e grandezza li decide il programma della radio. | verde |
| **Colore ultimo 599** / **penultimo 599** | Colori dei due 599 sul panorama della radio. | rosso / arancione |
| **Spot ai programmi di log** | Il piccolo DX cluster di CWKey, server Telnet su localhost. | acceso |
| **Porta Telnet** | La porta di quel server. | 7300 |
| **Cluster** | Mostra gli spot del DX cluster sulla cascata (anche con il tasto Cluster). | spento |
| **Indirizzo** (cluster) | `127.0.0.1` = Log4OM su questo PC, oppure l'indirizzo di un nodo DX cluster. | 127.0.0.1 |
| **Porta Telnet** (cluster) | La porta del cluster (Log4OM: quella del suo Cluster server). | 7373 |

Lo skimmer **nasconde da solo le righe di disturbo**: quando il QRM viene letto come lettere a caso (tanti `*` e `<HH>`, oppure quasi solo E, I, T, S, H, N, 5) la riga non compare, così la lista mostra solo le stazioni vere.

Con un Icom gli spot restano solo in CWKey: la radio non li mostra, quindi le scelte per il panorama della radio non hanno effetto.

### Contest

![⚙ › Contest](manual/it/v07-set-contest.png)

| Impostazione | Cosa fa | Di serie |
|---|---|---|
| **Numero progressivo** | Il prossimo numero da mandare con `{NR}`, a tre cifre (001…; dopo 999 diventa 1000). Sale di uno a ogni QSO registrato con Contest acceso. | 1 |
| **Nuovo contest** | Il tasto **Riporta a 001** rimette il numero a 001. | — |
| **Numeri tagliati** | Nel progressivo 0 → T e 9 → N (007 → TT7). Vale solo per `{NR}` con Contest acceso. Il 599 diventa 5NN solo se lo scrivi così nella macro. | acceso |
| **Macro del contest** | Due colonne: a sinistra **F1–F8**, a destra **Maiusc + F1–F8** (⇧). Per ogni tasto il nome e il testo. Con il tasto Contest acceso prendono il posto delle macro normali. | vedi capitolo 13 |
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
| **Registro per lo sviluppatore** | **Apri la cartella del registro** apre la cartella dei file del registro; **Copia rapporto** copia negli appunti versione, sistema, radio e ultime righe del registro (capitolo 24). | — |
| **Rivedi le finestre** | **Configurazione iniziale…** riapre la finestra di benvenuto; **Finestra contributo…** riapre quella del contributo. | — |

<div class="pb"></div>

# Parte 4 — Altro

## 21. Finestra trasparente, colore dello sfondo e zoom

![CWKey trasparente sopra il panorama (simulato)](manual/it/ill-trasparenza.png)

CWKey è pensata per stare **sopra** ExpertSDR3 o SmartSDR senza coprirli.

- **Colore dello sfondo**: di serie **nero**. Si sceglie in ⚙ › Visualizzazione tra 14 colori scuri e si vede subito.
- **◐**: regola la **trasparenza** dello sfondo, sul colore che hai scelto. Clic: un passo (15 %) più trasparente; dopo il minimo torna opaco. Rotella sopra ◐: più o meno trasparente. Il testo, le lettere e i pulsanti restano pieni.
- **📌**: tiene la finestra **sempre in primo piano** (blu = acceso).
- **Zoom**: tieni premuto **Ctrl** e premi **+** per ingrandire tutto, **−** per rimpicciolire, **0** per tornare normale (sul Mac anche **Cmd**). Oppure ⚙ › Visualizzazione › Zoom interfaccia.

Posizione e dimensioni della finestra vengono ricordate.

## 22. Tasti rapidi e uso del mouse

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

## 23. Problemi comuni

- **SunSDR o MB1: il pallino resta grigio**: il TCI di ExpertSDR3 non è attivo, oppure indirizzo e porta in ⚙ › Connessione non sono giusti (la porta deve essere quella di ExpertSDR3, di solito 40001). Con due PC controlla anche il firewall.
- **Il pallino è arancione**: la radio non è in CW, oppure ExpertSDR3 non ha ancora mandato il suo stato.
- **Non decodifica niente**: il segnale deve essere vicino alla riga blu. Con **● Rec** salva l'audio e mandalo.
- **Le lettere arrivano in ritardo**: è normale con DeepCW (circa 2 s). Per la risposta immediata scegli il motore classico.
- **La trasmissione taglia il primo punto**: aumenta **Ritardo PTT → CW** (con un Flex il TX Delay in SmartSDR).
- **Lo skimmer rallenta il PC**: usa 48 kHz, alza la soglia di rilevamento o riduci i segnali con DeepCW.
- **Nello skimmer manca una stazione che sento**: forse è sotto la soglia di rilevamento, oppure è un beacon o una riga ripetuta senza nominativo (capitolo 11). Spegni CQ only e New only.
- **MB1: l'amplificatore non cambia banda**: vedi il capitolo 5, «Se non funziona».
- **Il QSO non arriva a Log4OM**: controlla la connessione UDP 2237 JT_MESSAGE in Log4OM e «Invio UDP» in CWKey. Il QSO è comunque nel file .adi.
- **Niente nominativi del cluster**: Cluster server di Log4OM attivo, porta in ⚙ e tasto **Cluster** acceso.
- **Niente spot su ExpertSDR3 o SmartSDR**: in ⚙ › Skimmer e spot scegli la radio o «entrambi», e tieni lo skimmer acceso.
- **Contest: il numero non sale**: sale solo dopo il log, con Contest acceso (terzo Invio o Log QSO).
- **Contest: escono le macro sbagliate**: con Contest acceso escono le macro di ⚙ › Contest; spegni Contest per quelle normali.
- **DX Alert non lampeggia**: lo skimmer deve essere acceso e il DX deve essere nella banda controllata (48/96/192 kHz).
- **Il programma è in inglese**: lingua «Automatica» con Windows in inglese. Scegli Italiano in ⚙ › Stazione e riavvia.
- **Flex: pallino grigio**: SmartSDR aperto e collegato? Prova a scrivere l'IP della radio in ⚙. Controlla il firewall (capitolo 6).
- **Flex: pallino verde ma cascata e skimmer vuoti**: il firewall blocca l'UDP. Segui il passo 2 del capitolo 6.
- **Flex: le macro non trasmettono**: accendi il break-in e controlla la slice con la TX.
- **Flex: niente audio**: il canale DAX è occupato; chiudi SmartSDR DAX o metti il canale 2.
- **Flex con due operatori: un CWKey ferma la decodifica dell'altro**: i due **Canale DAX** in ⚙ devono essere diversi e uguali ai DAX IQ dei due panorami in SmartSDR (capitolo 6).
- **Icom: pallino grigio, «non trovato sulle porte COM»**: cavo sulla presa giusta ([USB 1] IC-7610, [USB B] del controller IC-7760), «USB Driver» di Icom installato, nessun altro programma (logger, WSJT-X…) che tiene aperta la porta COM. Prova a scegliere la COM a mano in ⚙.
- **Icom: frequenza giusta ma niente decodifica e skimmer vuoto**: manca l'IQ. Cavo USB 3.0 sulla presa [USB 2] (IC-7610) o [USB] del deck RF (IC-7760), porta USB 3.0 del PC senza hub, «USB I/Q Package» installato, **HDSDR chiuso** (capitolo 7).
- **Icom: le macro non trasmettono**: metti **BK-IN** su SEMI o FULL e controlla che la radio sia in CW.
- **macOS dice che l'app è danneggiata**: usa `xattr -cr /Applications/CWKey.app` (capitolo 2).

## 24. Segnalare un problema e mandare il registro

Il modo più veloce per far sistemare un problema è mandare allo sviluppatore il **registro** di CWKey, un file di testo in cui CWKey scrive tutto quello che succede con la radio.

| Sistema | Cartella | File |
|---|---|---|
| Windows | `C:\Users\<nome>\Documents\CWKey` | **cwkey-log_…txt** |
| macOS | `~/Documents/CWKey` | **cwkey-log_…txt** |
| Linux | `~/Documents/CWKey` (o la home) | **cwkey-log_…txt** |

A ogni avvio CWKey apre un registro nuovo, con **nominativo, radio, data e ora** nel nome, per esempio `cwkey-log_IZ0JNY_Icom_2026-12-04_1325.txt`: chi lo riceve capisce subito di chi è e quando. CWKey tiene gli **ultimi 10** e cancella i più vecchi.

Non devi cercarlo: in **⚙ › Log e aggiornamenti** premi **Apri la cartella del registro**; il più recente è quello con data e ora più alte.

1. **Riproduci il problema**, così finisce nel registro.
2. Passa il mouse sul **pallino** e annota il messaggio.
3. In ⚙ › Log e aggiornamenti premi **Copia rapporto**: versione, sistema, radio e ultime righe del registro vanno negli appunti. Incollale (Ctrl + V) in un messaggio.
4. **Chiudi CWKey** e allega il **registro più recente** a una segnalazione su <https://github.com/IZ0JNY/CWKey/issues>, oppure mandalo a IZ0JNY.
5. Scrivi la **radio** (SunSDR2 DX, MB1, FLEX-8600, IC-7610, IC-7760…), il **sistema** (Windows 11, macOS…), la **versione di CWKey** (in ©) e **cosa hai fatto** prima del problema.

### Registro dettagliato (dalla 1.2)

In **⚙ › Log e aggiornamenti** c'è la casella **Registro dettagliato**. Accesa, nel registro finiscono anche ogni nominativo letto dallo skimmer (frequenza, dB, WPM e testo), ogni spot mandato sulla porta Telnet, i programmi che si collegano alla porta spot, i cambi di stato della radio e l'IQ ricevuto ogni minuto. Serve solo per le prove: accendila quando lo sviluppatore te lo chiede e spegnila dopo. Ogni copia di CWKey (capitolo 28) scrive il suo file, con il nome della sessione nel nome del file.

## 25. Contributo volontario

CWKey è **gratuito per tutti** e nasce dalla passione per il CW. Se ti piace e lo usi regolarmente, considera di mandare un piccolo contributo a chi lo ha sviluppato: anche un piccolo gesto aiuta a farlo crescere.

<div class="donate"><a class="pp free" href="https://paypal.me/IZ0JNY">Contributo con PayPal (a piacere)</a></div>

Nel programma la stessa finestra si apre da **©** (crediti) e da **⚙ › Log e aggiornamenti › Finestra contributo…**

In fondo alla finestra contributo e nei crediti c'è la lista dei **Sostenitori**, chi ha già contribuito: grazie! La lista c'è anche nella finestra di benvenuto e CWKey la aggiorna da solo da GitHub a ogni avvio.

![Crediti](manual/it/v09-credits.png)

Grazie! 73 de IZ0JNY.


## 26. Collegare uno Yaesu FTDX10 (USB, CAT)

Con il **FTDX10** basta **un cavo USB** tra la radio e il PC. Il driver **CP210x** di Silicon Labs crea due porte COM, **Enhanced COM Port** (CAT) e **Standard COM Port**, e la scheda audio **USB Audio CODEC** della radio.

> Il FTDX10 manda al PC **solo l'audio**, non l'IQ: la decodifica e lo skimmer funzionano sulle stazioni **dentro il filtro della radio**. Lo skimmer su tutta la banda non c'è. L'audio della radio funziona su **Windows e Linux**; sul Mac non ancora.

### Passo passo

1. Installa il driver **CP210x** (sito Yaesu o Silicon Labs), collega il cavo USB e accendi la radio.
2. Nel menu della radio guarda **CAT RATE** (di serie 38400).
3. In CWKey apri **⚙ › Connessione** e in **Tipo di radio** scegli **Yaesu FTDX10 (USB, CAT)**.
4. **Porta CAT**: lascia **Automatica** (CWKey prova le porte e usa quella dove risponde il FTDX10) oppure scegli la **Enhanced COM Port**.
5. **Velocità (CAT RATE)**: la stessa del menu della radio.
6. **Trasmissione CW**:
    - **Keyer della radio (via CAT)**: le macro partono dal keyer del FTDX10. CWKey scrive il testo in una **Memoria del keyer** (1–5): il messaggio che c'era viene letto prima e rimesso uguale dopo la trasmissione. Tieni acceso il **break-in**.
    - **DTR/RTS di una porta COM**: CWKey manipola con la linea DTR o RTS, di solito sulla **Standard COM Port**. Nel menu della radio imposta le stesse linee (PC KEYING). **PTT**: CAT, DTR, RTS o nessuno (break-in della radio).
7. **Scheda audio**: lascia **Automatica**. CWKey prende la «USB Audio CODEC» della radio, anche se nel PC ci sono altre schede «CODEC» (per esempio un microHAM). Scegline una dall'elenco solo se l'automatica sbaglia.
8. Premi **Salva**. Al collegamento CWKey mette la radio in CW.

![Impostazioni del FTDX10](manual/it/v12-ftdx10.png)

### Se non va

- «CAT … non raggiungibile»: radio accesa? cavo USB e driver CP210x? **CAT RATE** uguale in radio e in CWKey? Un altro programma (log, OmniRig) usa la stessa porta?
- Niente decodifica: nel registro (capitolo 24) cerca la riga «audio della radio da …» e controlla che sia la scheda della radio; altrimenti scegli la scheda giusta in ⚙ › Connessione › Scheda audio.

## 27. Collegare un Icom IC-7300 (USB)

Con l'**IC-7300** basta **un cavo USB** sulla presa **[USB]** dietro la radio. Il **USB Driver** di Icom crea la porta COM del CI-V e la scheda audio **USB Audio CODEC**.

> L'IC-7300 non ha l'uscita IQ: la decodifica e lo skimmer funzionano sulle stazioni **dentro il filtro della radio** (circa 3 kHz). Il panorama in CWKey è lo **scope della radio**, con i tasti di ampiezza ±10, 25, 50 e 100 kHz. L'audio della radio funziona su **Windows e Linux**; sul Mac non ancora.

### Passo passo

1. Installa il **USB Driver** dal sito Icom (Supporto › Download), collega il cavo e accendi la radio.
2. Nella radio: **MENU › SET › Connectors › CI-V**: **CI-V USB Port** = *Unlink from [REMOTE]* e **CI-V USB Baud Rate** = *115200*. In **Connectors**: **ACC/USB Output Select** = *AF*.
3. In CWKey apri **⚙ › Connessione** e in **Tipo di radio** scegli **Icom IC-7300 (USB)**.
4. **Porta USB**: lascia **Automatica** (CWKey trova da solo la porta dove risponde la radio).
5. **Scheda audio**: lascia **Automatica** (la «USB Audio CODEC» della radio); scegline una solo se l'automatica sbaglia.
6. Premi **Salva**. Al collegamento CWKey mette la radio in CW. Le macro partono dal keyer della radio.

## 28. Più copie di CWKey sullo stesso PC

Dalla 1.2 puoi aprire **più copie di CWKey insieme**, per esempio due skimmer su due ricevitori o su due radio. Ogni copia è una **sessione** con le sue impostazioni e la sua **porta spot**.

1. Apri CWKey come sempre.
2. Aprilo **una seconda volta**: compare la finestra **«Aprire un'altra copia di CWKey?»**.
3. Scegli una sessione già fatta oppure scrivi il nome di una **nuova sessione** (per esempio *Skimmer2*) e premi **Apri**.
4. La nuova sessione parte con una **copia delle impostazioni** di quella principale e con la **prima porta spot libera** (7301, 7302…). Cambia radio, ricevitore o porta in ⚙ come vuoi: le altre copie non cambiano.

Il nome della sessione si vede nel titolo della finestra e nel nome del file di registro. Il file dei QSO (cwkey.adi) è lo stesso per tutte le copie. Per aprire subito una sessione puoi creare un collegamento con `CWKey.exe --session Skimmer2` (sul Mac: `open -n -a CWKey --args --session Skimmer2`).

### Porta spot aperta alla rete

In **⚙ › Skimmer e spot**, accanto alla porta Telnet, la casella **Dalla rete** (spenta di serie) fa collegare alla porta spot **anche gli altri PC della rete**, per esempio un programma che raccoglie gli spot di più skimmer. La prima volta Windows chiede il permesso nel firewall: consenti l'accesso.

---

CWKey è software libero (GNU GPL 3.0) ed è fornito senza garanzie. Sviluppato da IZ0JNY con IC8TEM (parti da IP-TRX-CTRL). DeepCW è di e04 (licenza MIT, <https://github.com/e04/web-deep-cw-decoder>). cty.dat è di AD1C (<https://www.country-files.com>). Le immagini indicate come «simulate» sono ricostruzioni dell'interfaccia: nominativi e versioni sono esempi. Segnalazioni e idee: <https://github.com/IZ0JNY/CWKey/issues>
