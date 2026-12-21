# SunKeyMB1 — Manuale d'uso

**Decodificatore, skimmer e keyer CW per l'Expert Electronics MB1 (ExpertSDR3, TCI), con CAT Kenwood per l'amplificatore**

Versione 0.6.5 · Edizione di CWKey per l'MB1, solo Windows · Sviluppato da IZ0JNY con IC8TEM · Decodifica DeepCW di e04 · Licenza GNU GPL 3.0 · <https://github.com/IZ0JNY/HF-Sun-SDR>

![SunKeyMB1 in decodifica](manual/mb1/it/decode.png)

<div class="toc" markdown="1">

**Indice**

1. Cos'è SunKeyMB1
2. Come si collega: lo schema
3. Installazione
4. Prima configurazione
5. CAT Kenwood su porta COM: l'amplificatore
6. Le impostazioni (⚙) una per una
7. La schermata Decodifica: tutti i pulsanti
8. **Come ingrandire i caratteri e cambiare i colori**
9. La cascata
10. Il nominativo: doppio clic, clic sull'arancione, casella
11. Lo skimmer: tutti i pulsanti
12. Pileup e split: XIT e frecce del 599
13. Gli spot sul panorama di ExpertSDR3
14. Trasmissione e macro
15. Un QSO completo, passo per passo
16. Log4OM: nominativo e Log QSO
17. DX cluster sulla cascata
18. Database dei nominativi (SCP) e cty.dat
19. Finestra trasparente sopra il programma della radio
20. Aggiornamenti e crediti
21. Tasti rapidi
22. Problemi comuni
23. Segnalare un problema e mandare il registro
24. Offrimi un caffè

</div>

<div class="pb"></div>

## 1. Cos'è SunKeyMB1

SunKeyMB1 è l'edizione di **CWKey** per l'**Expert Electronics MB1**: gira sul PC interno dell'MB1 (Windows), accanto a **ExpertSDR3**, e si collega alla radio con il **TCI**. Funziona anche con le **SunSDR** e le altre radio gestite da ExpertSDR3. Rispetto a SunKeyMB1 ha in più una **porta CAT Kenwood** su una porta seriale COM del retro dell'MB1, per pilotare un **amplificatore** (per esempio SPE Expert 1K o 1.5K): è spiegata nel capitolo 5.

Per ricevere e trasmettere non servono cavi audio né schede audio virtuali. In un'unica piccola finestra, che può stare trasparente sopra il panorama della radio, hai:

- la **decodifica** del segnale che stai ascoltando, con la rete neurale **DeepCW** o con un decodificatore classico;
- una **cascata orizzontale** con le lettere sotto i segni e i nominativi accanto ai segnali;
- lo **skimmer**, che decodifica in parallelo tutti i segnali CW della banda visibile;
- il **keyer** con 16 macro, la riga per scrivere a mano e l'**XIT** per i pileup;
- gli **spot** dei nominativi e dei «599» direttamente sul panorama di ExpertSDR3;
- il **Log QSO** verso Log4OM (come fa JTDX) e su un file ADIF.

SunKeyMB1 **non cambia mai la tua ricezione** da solo: legge il pitch dalla radio e il decodificatore insegue da solo la stazione. La radio si muove solo quando sei tu a chiederlo (clic sulla cascata, sullo skimmer, XIT, AFC).

### Come decodifica DeepCW

![Come lavora DeepCW](manual/mb1/it/ill-deepcw.png)

DeepCW (di e04) non conta le lunghezze di punti e linee come i decodificatori classici: trasforma l'audio in un'immagine (spettrogramma) e una rete neurale la «legge». Per questo sbaglia molto meno con rumore, QSB, manipolazione a mano irregolare e stazioni vicine. Il prezzo è un ritardo di circa **2 secondi**: le ultime lettere compaiono prima in grigio e poi diventano bianche quando sono sicure. Se preferisci la risposta immediata puoi passare al motore **classico** in ⚙.

## 2. Come si collega: lo schema

SunKeyMB1 e ExpertSDR3 girano sullo stesso PC, quello interno dell'MB1. L'amplificatore, se c'è, si collega con un cavo seriale a una porta COM del retro (capitolo 5).

![Schema dei collegamenti](manual/mb1/it/ill-schema.png)

- **ExpertSDR3 ↔ SunKeyMB1 (TCI, porta 40001)**: è l'unico collegamento indispensabile. Da qui arrivano l'audio di ricezione, il flusso IQ per lo skimmer, frequenza, modo e pitch. Nella direzione opposta SunKeyMB1 manda il CW da trasmettere, lo split (XIT) e gli spot da disegnare sul panorama.
- **SunKeyMB1 → Log4OM (UDP 2237)**: facoltativo. Manda il nominativo che stai lavorando e i QSO registrati, con lo stesso protocollo di WSJT-X e JTDX.
- **Log4OM → SunKeyMB1 (telnet 7373)**: facoltativo. Gli spot del DX cluster compaiono sulla cascata.
- **SunKeyMB1 → altri programmi (telnet localhost:7300)**: facoltativo. SunKeyMB1 fa da piccolo DX cluster con le stazioni trovate dallo skimmer.
- **sunkeymb1.adi**: ogni QSO registrato finisce anche in questo file, in Documenti › SunKeyMB1.

## 3. Installazione

SunKeyMB1 è per **Windows 10 e 11 (64 bit)** ed è pensato per il PC interno dell'MB1, dove gira anche ExpertSDR3. Si scarica dalla pagina **Releases** del progetto, nelle release che si chiamano **SunKeyMB1** (tag che cominciano con `mb1-v`): <https://github.com/IZ0JNY/HF-Sun-SDR/releases>

C'è un solo file, **SunKeyMB1-Setup.exe**: è l'installer. All'inizio chiede la lingua (italiano o inglese), che sarà anche la lingua del programma. Crea l'icona nel menu Start e, se vuoi, sul desktop, e installa anche questo manuale.

Il programma non è firmato digitalmente, quindi Windows SmartScreen può avvisare «Windows ha protetto il PC». Scegli **Ulteriori informazioni** e poi **Esegui comunque**.

Il database dei nominativi (SCP.DB) e l'elenco dei prefissi (cty.dat) sono già dentro il programma: non devi scaricare altro.

**SunKeyMB1 e CWKey possono stare sullo stesso PC**: impostazioni, macro e log sono separati (SunKeyMB1 usa Documenti › SunKeyMB1). Se avevi una versione precedente di SunKeyMB1, l'installer la aggiorna e ritrovi tutto come prima.

## 4. Prima configurazione

Segui questi passi una volta sola, la prima volta che usi SunKeyMB1. Servono circa cinque minuti.

### Passo 1 — Attiva il TCI in ExpertSDR3

1. In ExpertSDR3 apri **Options › TCI**.
2. Attiva il server TCI (**Enable**). La porta di serie è **40001**: lasciala così.
3. Se SunKeyMB1 girerà su un altro computer, il TCI deve accettare collegamenti dalla rete: annota l'indirizzo IP del PC con ExpertSDR3 (per esempio `192.168.1.20`).

### Passo 2 — Metti la radio in CW

Scegli il modo **CW** (CWU o CWL) e un filtro CW normale. SunKeyMB1 legge da solo frequenza, modo e **pitch**, che viene preso dal centro del filtro di ricezione di ExpertSDR3.

### Passo 3 — Avvia SunKeyMB1 e controlla il pallino

Al primo avvio SunKeyMB1 si collega da solo a `127.0.0.1:40001`, cioè a ExpertSDR3 sullo stesso PC. Guarda il **pallino** in alto a sinistra:

| Pallino | Significato | Cosa fare |
|---|---|---|
| **verde** | radio collegata e in CW | niente, è tutto a posto |
| **arancione** | collegata, ma non in CW (o ancora in attesa dello stato) | metti la radio in CW |
| **rosso** | stai trasmettendo | — |
| **grigio** | non collegata | controlla il TCI e, se usi due PC, indirizzo IP e firewall |

Se ExpertSDR3 è su un altro PC, apri **⚙** e in **Collegamento TCI** scrivi l'indirizzo IP annotato al passo 1, poi **Salva**.

### Passo 4 — Scrivi i tuoi dati

Apri **⚙** (in alto a destra) e compila la sezione **Operatore**: il tuo **nominativo**, il **nome**, il **rapporto** (di solito 599) e il **numero progressivo** per i contest. Le macro li usano al posto di `{MYCALL}`, `{NAME}`, `{RST}` e `{NR}`. Premi **Salva**.

### Passo 5 — Prova la decodifica

Sintonizza una stazione CW e portala sulla **riga blu** della cascata: puoi farlo con la manopola di ExpertSDR3 oppure con **un clic sulla traccia** nella cascata di SunKeyMB1. Dopo un paio di secondi il testo compare sotto. In alto vedi la velocità (WPM), il rapporto linea/punto e il segnale/rumore.

### Passo 6 — Prova la trasmissione (con calma)

Metti la potenza bassa o un carico fittizio. Scrivi `TEST` nella riga in basso e premi **Invio**: la radio va in trasmissione e il testo scorre in arancione mentre esce. **Esc** o **Stop** fermano subito. Se l'amplificatore o il relè d'antenna commutano in ritardo, aumenta **Ritardo PTT → CW** in ⚙ (di serie 30 ms).

### Passo 7 — (facoltativo) Log4OM e DX cluster

Se usi Log4OM segui il capitolo 16 per il nominativo e il Log QSO e il capitolo 17 per gli spot del cluster. Se non usi Log4OM, i QSO restano comunque nel file `Documenti\SunKeyMB1\sunkeymb1.adi`.

### Passo 8 — Sistema la finestra

Ridimensiona la finestra e mettila sopra il panorama di ExpertSDR3. Con **◐** regoli la trasparenza dello sfondo e con **📌** la tieni sempre in primo piano (capitolo 19). Posizione e dimensioni vengono ricordate.

## 5. CAT Kenwood su porta COM: l'amplificatore

SunKeyMB1 ha una cosa in più rispetto a CWKey: una **porta CAT** che emula una radio **Kenwood** su una delle porte seriali **COM** del retro dell'MB1. Serve agli apparati che leggono frequenza e modo della radio da un cavo seriale, prima di tutto gli **amplificatori** come lo **SPE Expert 1K o 1.5K**, che così cambiano banda da soli quando cambi banda su ExpertSDR3. La frequenza arriva da ExpertSDR3 con il TCI e SunKeyMB1 la passa sulla porta COM: non serve nessun altro programma.

![La sezione CAT nelle impostazioni di SunKeyMB1](manual/mb1/it/cat.png)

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

## 6. Le impostazioni (⚙) una per una

Il tasto **⚙** in alto a destra apre le impostazioni. La finestra si scorre: qui sotto è divisa in quattro parti. Le modifiche valgono dopo **Salva**.

![Impostazioni, prima parte](manual/mb1/it/settings-1.png)

- **Lingua / Language**: italiano, inglese o automatica, cioè quella scelta nell'installer o, se manca, quella del sistema. Vale dal prossimo avvio.
- **Radio › Tipo di radio**: lascia **SunSDR (ExpertSDR3, TCI)**, che è quella dell'MB1.
- **CAT Kenwood su porta COM (amplificatore)**: c'è solo in SunKeyMB1, vedi il capitolo 5.
- **Collegamento TCI**: indirizzo e porta di ExpertSDR3. `127.0.0.1` se è sullo stesso PC, altrimenti l'IP del PC con la radio. Con **Ricevitore** scegli TRX 0 o 1 (il primo o il secondo ricevitore di ExpertSDR3).
- **Operatore**: nominativo, nome, rapporto e numero progressivo usati dalle macro.
- **Ritardo PTT → CW**: il tempo tra la commutazione in trasmissione e il primo segno CW, per dare tempo ai relè di amplificatore e antenna. Di serie 30 ms.
![Impostazioni, seconda parte](manual/mb1/it/settings-2.png)

- **Log QSO (Log4OM)**: invio UDP, formato, indirizzo, porta e file ADIF (capitolo 16).

- **Decodificatore**:
    - motore **DeepCW**: rete neurale, sbaglia molto meno con rumore, QSB e stazioni vicine; il testo arriva con circa 2 secondi di ritardo;
    - motore **classico**: risponde subito, ma è meno robusto.
- **Pitch dalla radio** e **Aggancio automatico**: lasciali accesi. Il primo legge il pitch da ExpertSDR3, il secondo fa inseguire al decodificatore la stazione anche se è qualche decina di Hz fuori.
- **Autocentratura (AFC)**: spenta di serie. Se la accendi, SunKeyMB1 sposta il VFO per tenere il segnale sul pitch.
- **Intensità**, **Bianco dei segnali forti** e **Zoom interfaccia**: regolano la cascata e la dimensione di tutta la finestra (capitolo 8).
![Impostazioni, terza parte](manual/mb1/it/settings-3.png)

- **Aspetto del testo** (dalla 0.6.5): carattere, dimensioni di decodifica, skimmer e tasti macro, colore del testo (capitolo 8).

![Impostazioni, quarta parte](manual/mb1/it/settings-4.png)

- **Skimmer**: la larghezza di banda del flusso IQ (48, 96 o 192 kHz) e quanti segnali decodificare con DeepCW. Più banda e più segnali chiedono più CPU. Dalla 0.6.5 qui scegli anche i colori degli spot e dei due 599 sul panorama della radio (capitolo 8).

- **Nominativi decodificati** e **Ultimo e penultimo 599**: dove vederli, **solo su SunKeyMB1**, **solo sul programma della radio** (ExpertSDR3) o **su entrambi** (di serie: entrambi). Vedi il capitolo 13.
- **Spot ai programmi di log**: il piccolo DX cluster di SunKeyMB1 su `telnet://localhost:7300` con le stazioni dello skimmer.
- **DX cluster**: indirizzo e porta del cluster da cui prendere gli spot (di serie `127.0.0.1:7373`, capitolo 17).
- **Cambio di frequenza**: pulisce lo schermo di decodifica quando cambi frequenza.
- **Aggiornamenti**: controllo delle nuove versioni all'avvio e poi ogni 2 ore.
- **Registro per lo sviluppatore**: il tasto **Apri la cartella del registro** apre la cartella con sunkeymb1-log.txt (capitolo 23).

- **Database nominativi**: il file SCP.DB, MASTER.SCP o MASTER.DTA da usare (capitolo 18). Vuoto = SunKeyMB1 usa quello che ha già dentro.

## 7. La schermata Decodifica: tutti i pulsanti

![Schermata Decodifica con i numeri](manual/mb1/it/ann-decode.png)

| N. | Pulsante o zona | A cosa serve |
|---|---|---|
| 1 | **Scollega / Collega** | Chiude o riapre il collegamento con la radio senza chiudere SunKeyMB1. Da scollegato la riga di stato dice «Radio scollegata (tasto Collega)». (dalla 0.6.5) |
| 2 | **Pallino, frequenza e modo** | Stato del collegamento (verde, arancione, rosso, grigio: vedi capitolo 4) e frequenza del VFO A. Compaiono **SPLIT** quando è attivo lo split e **TX** in trasmissione. |
| 3 | **XIT** | Piccolo split in trasmissione per i pileup, fino a ±50 Hz. Clic: acceso/spento. Rotella: ±10 Hz. Maiusc + rotella: ±1 Hz. Clic destro: cambia il segno. Dettagli nel capitolo 12. |
| 4 | **WPM, rapporto, S/N** | Velocità della stazione ricevuta, rapporto linea/punto (si adatta da 2:1 a 4:1) e segnale/rumore in dB. |
| 5 | **Decodifica / Skimmer / Macro** | Le tre schede del programma. Quando lo skimmer lavora dietro, la sua scheda mostra un pallino (**Skimmer ●**). |
| 6 | **◐ 📌 © ⚙** | ◐ trasparenza della finestra; 📌 sempre in primo piano (blu = acceso); © crediti e controllo aggiornamenti; ⚙ impostazioni. Quando c'è una nuova versione compare anche il tasto verde **⬆**. |
| 7 | **Cascata** | Il segnale nel tempo, da sinistra (passato) a destra (presente). La scala a sinistra è in Hz audio. Vedi capitolo 9. |
| 8 | **Riga blu (pitch)** | La frequenza audio su cui il decodificatore ascolta. Clic su un'altra traccia: la radio la porta qui. |
| 9 | **Lettere sotto i segni** | Ogni lettera compare sotto i segni che l'hanno prodotta: bianca se sicura, grigia mentre DeepCW ci lavora. |
| 10 | **Nominativi a destra** | In verde i nominativi decodificati, in azzurro con ◆ quelli del DX cluster, all'altezza della loro frequenza. |
| 11 | **☀ (cursore)** | Quanto diventano bianchi i segnali forti nella cascata. Utile con stazioni molto forti. |
| 12 | **Cluster · AFC · ● Rec · ✕ Pulisci** | Cluster: mostra o nasconde gli spot del cluster. AFC: autocentratura del VFO. ● Rec: salva l'ultimo minuto di audio in un WAV in Documenti › SunKeyMB1. ✕ Pulisci (Ctrl + Canc): svuota lo schermo. |
| 13 | **Testo decodificato** | I nominativi presenti nel database diventano **arancioni**: un clic li copia nella casella Nominativo. Doppio clic su una parola: controllo con cty.dat (capitolo 10). |
| 14 | **F1 … F8** | Le macro del primo banco. Con Maiusc premuto i tasti mostrano il secondo banco (Maiusc + F1 … F8). |
| 15 | **Riga di testo** | Scrivi e premi **Invio** per trasmettere quello che hai scritto. |
| 16 | **Nominativo** | Il nominativo della stazione che stai lavorando. Va nelle macro al posto di `{CALL}` e anche in Log4OM. |
| 17 | **WPM** | La tua velocità di trasmissione. Rotella o frecce su/giù per cambiarla. |
| 18 | **Log QSO · Stop** | Log QSO (Ctrl + Invio): apre la finestra del QSO da registrare. Stop (o Esc): ferma subito la trasmissione. |

Sotto il testo, il **bordo grigio** tra cascata e testo si trascina con il mouse per allargare o stringere la cascata.

## 8. Come ingrandire i caratteri e cambiare i colori

### Ingrandire tutto (zoom dell'interfaccia)

Lo zoom ingrandisce o rimpicciolisce **tutta** la finestra di SunKeyMB1: testo, cascata, pulsanti.

- **Per ingrandire tutto**: tieni premuto il tasto **Ctrl** e premi il tasto **+** (più).
- **Per rimpicciolire**: tieni premuto **Ctrl** e premi il tasto **−** (meno).
- **Per tornare alla grandezza normale**: tieni premuto **Ctrl** e premi **0** (zero).
- Va bene anche il **+** e il **−** del tastierino numerico. Sul Mac, dalla 0.6.5, puoi usare anche il tasto **Cmd (⌘)** al posto di Ctrl.
- In alternativa: apri **⚙**, alla voce **Zoom interfaccia** scegli **125 %**, **150 %**, **200 %**… (oppure **Automatico**) e premi **Salva** in fondo.


### Solo il testo più grande, un altro carattere o un altro colore (dalla 0.6.5)

Se vuoi ingrandire **solo il testo** senza ingrandire tutto il resto, apri **⚙ › Aspetto del testo**:

| Impostazione | Cosa cambia | Valori |
|---|---|---|
| **Carattere** | il carattere del testo decodificato, dell'elenco dello skimmer e dei tasti macro | **Predefinito (monospazio)** oppure uno dei caratteri installati sul PC |
| **Dimensione decodifica** | la grandezza del testo decodificato | da 8 a 48 (di serie 15) |
| **Dimensione skimmer** | la grandezza del testo nell'elenco dello skimmer | da 8 a 36 (di serie 12) |
| **Dimensione tasti macro** | la grandezza delle scritte sui tasti F1–F8 | da 8 a 28 (di serie 11) |
| **Colore del testo** | il colore del testo decodificato e dell'elenco dello skimmer | bianco, verde, giallo, ambra e altri |

Premi **Salva**: il cambio vale subito. I nominativi arancioni del database restano arancioni, così si riconoscono sempre.

![Testo decodificato più grande e in ambra](manual/mb1/it/look-big.png)

### I colori degli spot sul panorama della radio

In **⚙ › Skimmer** scegli i colori dei nominativi che SunKeyMB1 disegna sul panorama di ExpertSDR3 (capitolo 13):

- **Colore spot su ExpertSDR3**: i nominativi decodificati (di serie verde);
- **Colore ultimo 599** (di serie rosso) e **Colore penultimo 599** (di serie arancione).

Il carattere e la grandezza di quelle scritte li decide ExpertSDR3: il TCI non permette di cambiarli.


## 9. La cascata

![La cascata spiegata](manual/mb1/it/ill-cascata.png)

La cascata di SunKeyMB1 è **orizzontale**: il tempo scorre da sinistra a destra e la frequenza audio è in verticale. Così le lettere decodificate possono stare proprio sotto i punti e le linee che le hanno prodotte, e vedi subito se il decodificatore sta seguendo la stazione giusta.

- **Clic su una traccia**: la radio va su quel segnale e lo porta sulla riga del pitch.
- **Rotella**: velocità di scorrimento (in alto a destra compare quanti secondi copre la cascata).
- **Ctrl + rotella**: intensità.
- **Maiusc + rotella**: quanto diventano bianchi i segnali forti (lo stesso del cursore ☀).
- I nominativi a destra: **verdi** quelli decodificati da SunKeyMB1, **azzurri con ◆** quelli del DX cluster.

## 10. Il nominativo: doppio clic, clic sull'arancione, casella

La casella **Nominativo** in basso è il «centro» del QSO: le macro la usano al posto di `{CALL}`, il Log QSO la registra e Log4OM la riceve subito e cerca i dati della stazione. Ci sono tre modi per riempirla.

### Un clic su un nominativo arancione

Quando nel testo decodificato compare un nominativo che si trova nel **database** (SCP), è scritto in **arancione**. Basta **un clic**: quel nominativo, e solo quello, va nella casella.

![Clic su un nominativo arancione](manual/mb1/it/scp-click.png)

### Doppio clic su una parola qualunque

Il doppio clic su una parola la controlla con **cty.dat**, l'elenco dei prefissi DXCC usato anche da N1MM+, Log4OM e WSJT-X:

- se è un **nominativo valido**, va nella casella e in alto compare il paese con ✓;

![Nominativo valido](manual/mb1/it/dclick-ok.png)

- se **non è un nominativo** (per esempio «CQ», «TEST», «5NN»), viene scartato e in alto compare un avviso in **rosso** con il motivo.

![Parola scartata](manual/mb1/it/dclick-no.png)

### A mano

Scrivi direttamente nella casella. Anche così il nominativo arriva a Log4OM.

### Cambio di frequenza

Quando giri la manopola o cambi banda, lo schermo di decodifica si pulisce da solo (spostamenti di almeno 300 Hz, a manopola ferma). Se vai su un segnale che lo **skimmer** stava già seguendo, lo schermo riparte con il testo che lo skimmer aveva decodificato. I clic sulla cascata non puliscono lo schermo. L'opzione si spegne in ⚙ › Cambio di frequenza.

## 11. Lo skimmer: tutti i pulsanti

Lo skimmer decodifica **tutti** i segnali CW della banda ricevuta, usando il flusso IQ del TCI (48, 96 o 192 kHz), mentre tu continui a lavorare.

![Skimmer con i numeri](manual/mb1/it/ann-skimmer.png)

| N. | Pulsante o zona | A cosa serve |
|---|---|---|
| 1 | **Riga di stato** | Quante stazioni ha trovato, la larghezza di banda e quanti segnali sta decodificando con DeepCW. |
| 2 | **Skimmer acceso** | Accende e spegne lo skimmer. Resta acceso anche quando passi a Decodifica o Macro. |
| 3 | **Striscia della banda** | Spettro della banda con frequenze, VFO e nominativi trovati (in azzurro quelli del cluster). Clic: ascolto su VFO A. Clic destro: trasmissione in split su VFO B. Rotella: zoom. |
| 4 | **Frecce rossa (1) e arancione (2)** | Ultimo e penultimo «599/5NN» decodificato: nei pileup ti dicono dove ascolta il DX (capitolo 12). |
| 5 | **Linea tratteggiata TX** | Dove trasmetti tu quando sei in split. |
| 6 | **▶ a sinistra delle righe** | Segna le righe che contengono il 599 (rossa l'ultima, arancione la penultima). |
| 7 | **Frequenza** | Frequenza di ogni segnale. |
| 8 | **Nominativo** | Il nominativo riconosciuto, in giallo. Con il database SCP lo skimmer corregge i nominativi sbagliati di un solo punto o linea. |
| 9 | **WPM** | Velocità di quella stazione. |
| 10 | **Testo** | Quello che la stazione sta trasmettendo, aggiornato in continuo. |

**Doppio clic su una riga**: la radio va su quel segnale e SunKeyMB1 passa alla scheda Decodifica, con in cima il testo che lo skimmer aveva già decodificato. Lo skimmer continua a lavorare dietro.

![Dallo skimmer alla decodifica](manual/mb1/it/from-skimmer.png)

## 12. Pileup e split: XIT e frecce del 599

### XIT: lo split per un pileup «stretto»

![XIT come split su VFO B](manual/mb1/it/ill-xit.png)

Quando molti chiamano sulla stessa frequenza, spostarsi di 20–30 Hz basta spesso per farsi sentire. L'**XIT** di SunKeyMB1 fa proprio questo, ed è uno **split vero**: SunKeyMB1 mette il **VFO B** a pochi Hz dal VFO A e accende lo **SPLIT** di ExpertSDR3. Tu continui ad ascoltare su A; la tua chiamata esce da B. Quando giri la manopola, il VFO B segue il VFO A mantenendo lo scarto.

- **Clic** su XIT: acceso/spento.
- **Rotella**: ±10 Hz. **Maiusc + rotella**: ±1 Hz. Massimo ±50 Hz.
- **Clic destro**: cambia il segno (+20 ↔ −20).

### Le frecce del 599 per uno split «largo»

![Come si leggono le frecce del 599](manual/mb1/it/ill-pileup.png)

Nei pileup DX con «UP», il DX ascolta una stazione alla volta su una frequenza diversa. Lo skimmer decodifica anche i chiamanti e riconosce chi manda «599» o «5NN»: quella è la stazione che il DX **ha appena collegato**, quindi il DX in questo momento ascolta lì.

1. Apri la scheda **Skimmer** e guarda le frecce: la **rossa (1)** è l'ultimo 599, l'**arancione (2)** il penultimo.
2. Se le frecce si spostano sempre nella stessa direzione, il DX sta «salendo» o «scendendo»: anticipalo di poco.
3. **Clic destro** sulla striscia nel punto scelto: il VFO B va lì e trasmetti in split.
4. Chiama con **F2** (il tuo nominativo) e guarda la decodifica: se il DX ti risponde, vedrai il tuo nominativo nel testo.

## 13. Gli spot sul panorama di ExpertSDR3

SunKeyMB1 può disegnare i suoi risultati **direttamente sul panorama della radio**, come spot. Così tieni gli occhi sul panorama e SunKeyMB1 può anche stare ridotta.

![Spot di SunKeyMB1 su ExpertSDR3 (simulato)](manual/mb1/it/ill-panorama.png)

- I **nominativi decodificati** dallo skimmer compaiono come spot **verdi**.
- L'**ultimo 599** compare come «599-NOMINATIVO» in **rosso**, il **penultimo** in **arancione**.
- Un clic sullo spot in ExpertSDR3 porta la radio su quella stazione, come fai di solito con gli spot.

I colori degli spot si cambiano in ⚙ › Skimmer (capitolo 8). In ⚙ scegli, separatamente per i nominativi e per i 599, se vederli **solo su SunKeyMB1**, **solo su ExpertSDR3** o **su entrambi** (di serie entrambi).

## 14. Trasmissione e macro

In basso ci sono i tasti delle macro **F1–F8**, la riga per scrivere a mano, la casella **Nominativo**, la velocità in WPM, **Log QSO** e **Stop**.

- **Riga di testo**: scrivi e premi **Invio** per trasmettere.
- **Velocità**: rotella o frecce su e giù sulla casella WPM.
- **Esc** o **Stop**: ferma subito la trasmissione.
- **F1…F8**: primo banco di macro. **Maiusc + F1…F8**: secondo banco. Tenendo premuto Maiusc, i tasti mostrano i nomi del secondo banco.
- Il testo trasmesso scorre in **arancione** sotto il testo ricevuto, in sincrono con quello che va in aria. Clic destro sulla riga arancione per cancellarla.

### Le macro di serie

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

### Modificare le macro

Apri la scheda **Macro**. Ogni macro ha un nome, che compare sul tasto, e un testo. Le modifiche si salvano da sole.

![Macro, primo banco](manual/mb1/it/macro.png)

![Macro, secondo banco (Maiusc)](manual/mb1/it/macro-shift.png)

| Scrivi | Diventa |
|---|---|
| `{MYCALL}` | il tuo nominativo |
| `{CALL}` | il nominativo nella casella in basso |
| `{RST}` | il rapporto (di solito 599) |
| `{NR}` | il numero progressivo a tre cifre |
| `{NAME}` | il tuo nome |
| `\|SK\|` `\|KN\|` `\|AR\|` `\|BT\|` | abbreviazioni con le lettere unite |
| `>` | da quel punto **+2 WPM** |
| `<` | da quel punto **−2 WPM** |

### Cambiare velocità dentro una macro

![Velocità con > e <](manual/mb1/it/ill-speed.png)

Con `>` e `<` puoi accelerare o rallentare un pezzo della macro. Alla fine della macro la velocità torna sempre a quella di base. Esempio: `5NN >TU<` manda «5NN» alla velocità normale e «TU» 2 WPM più veloce, come fanno molti contester.

## 15. Un QSO completo, passo per passo

![Un QSO in cinque passi (simulato)](manual/mb1/it/ill-qso.png)

1. **Senti la stazione**: sintonizzala sulla riga blu (clic sulla traccia o doppio clic nello skimmer). Il testo compare sotto; se il nominativo è nel database è arancione.
2. **Prendi il nominativo**: un clic sul nominativo arancione (o doppio clic sulla parola). Va nella casella e in Log4OM.
3. **Rispondi** con **F5** (Risposta). Se c'è un pileup, accendi prima l'**XIT**.
4. **Passa il rapporto** con **F6** (Rapporto) oppure, in un QSO veloce, con **F3** (599 TU).
5. **Registra** con **Ctrl + Invio** (Log QSO): controlla i rapporti e premi **Log**. Il QSO va a Log4OM e nel file sunkeymb1.adi.
6. **Saluta** con **F4** (TU 73 SK) e passa alla stazione successiva: lo schermo si pulisce da solo quando cambi frequenza.

## 16. Log4OM: nominativo e Log QSO

SunKeyMB1 parla con Log4OM con lo stesso protocollo UDP di **WSJT-X e JTDX**, quindi va bene la connessione che usi già per JTDX.

1. In Log4OM apri **Settings › Program Configuration › Software Integration › Connections**.
2. Se non c'è già, aggiungi una connessione **UDP inbound** di tipo **JT_MESSAGE** sulla porta **2237**, poi attivala e salva.
3. In SunKeyMB1 › ⚙ › Log QSO lascia attivo **Invio UDP**, con il formato «come WSJT-X/JTDX», indirizzo `127.0.0.1` e porta `2237`.

Il risultato:

- il **nominativo** che scrivi o prendi con un clic compare anche in Log4OM, che cerca i dati della stazione;
- **Log QSO** (o **Ctrl + Invio**) apre la finestra del QSO. Controlla i rapporti e premi **Log**: il QSO va a Log4OM e si aggiunge al file `Documenti\SunKeyMB1\sunkeymb1.adi`, che si importa in qualunque log.

![Log QSO](manual/mb1/it/logqso.png)

Se usi un altro programma di log, scegli il formato «ADIF in testo» e, in Log4OM, una connessione di tipo ADIF_MESSAGE. Altrimenti importa il file .adi.

## 17. DX cluster sulla cascata

SunKeyMB1 può mostrare sulla cascata e sulla striscia dello skimmer anche i nominativi del **DX cluster**, in azzurro con ◆:

- **Con Log4OM**: nelle impostazioni del cluster di Log4OM attiva il **Cluster server** interno, che rimanda a SunKeyMB1 gli spot ricevuti da Log4OM. Scrivi la sua porta in ⚙ › DX cluster (di serie 7373); l'indirizzo è `127.0.0.1`.
- **Con un cluster in rete**: scrivi l'indirizzo e la porta telnet del cluster, per esempio un nodo DX Spider. Il login è il tuo nominativo.

Il tasto **Cluster** sopra il testo accende e spegne gli spot. Gli spot restano validi 20 minuti.

Nella direzione opposta, SunKeyMB1 è anche un piccolo cluster: i programmi di log o di contest (N1MM+, Log4OM e altri) possono collegarsi a `telnet://localhost:7300` e ricevere le stazioni trovate dallo skimmer.

## 18. Database dei nominativi (SCP) e cty.dat

- **Database nominativi** (Super Check Partial): SunKeyMB1 ha già dentro un **SCP.DB** e lo usa da solo. Se preferisci il tuo file (SCP.DB, MASTER.SCP o MASTER.DTA), mettilo accanto al programma o in Documenti › SunKeyMB1, oppure sceglilo in ⚙. Con il database:
    - nel testo decodificato i nominativi noti sono **arancioni** e si copiano con un clic;
    - lo skimmer preferisce i nominativi noti e corregge quelli sbagliati di un solo punto o linea.
- **cty.dat** è già dentro SunKeyMB1 e serve per il doppio clic sui nominativi (paese e validità). Per aggiornarlo, metti un `cty.dat` più recente (da <https://www.country-files.com>) accanto al programma o in Documenti › SunKeyMB1.

## 19. Finestra trasparente sopra il programma della radio

![SunKeyMB1 trasparente sopra il panorama (simulato)](manual/mb1/it/ill-trasparenza.png)

SunKeyMB1 è pensata per stare **sopra** ExpertSDR3 senza coprirli:

- **◐**: regola la trasparenza dello **sfondo**. Il testo, le lettere e i pulsanti restano pieni e leggibili; sotto si vede il panorama.
- **📌**: tiene la finestra **sempre in primo piano** (blu = acceso), anche quando clicchi su ExpertSDR3.
- **Zoom interfaccia**: ingrandisce o rimpicciolisce tutto, utile sugli schermi 4K. Come si fa è spiegato passo per passo nel capitolo 8.

## 20. Aggiornamenti e crediti

![Aggiornamento disponibile (simulato)](manual/mb1/it/ill-update.png)

All'avvio, e poi **ogni 2 ore** finché resta aperto, SunKeyMB1 controlla su GitHub se è uscita una nuova versione. L'avviso compare **una volta sola** per ogni versione nuova. Se la trova, in alto compare un tasto verde **⬆** con il numero della versione: un clic apre la pagina della release su GitHub, dove scarichi l'installer SunKeyMB1-Setup.exe. SunKeyMB1 guarda solo le release di SunKeyMB1 (tag `mb1-v…`), non quelle di CWKey. Le impostazioni e le macro restano quelle che avevi.

Puoi controllare anche a mano con **©** › **Controlla aggiornamenti**. Il controllo automatico si spegne in ⚙ › Aggiornamenti.

![Crediti](manual/mb1/it/credits.png)

## 21. Tasti rapidi

| Tasto | Cosa fa |
|---|---|
| F1…F8 | macro del primo banco |
| Maiusc + F1…F8 | macro del secondo banco |
| Invio | trasmette il testo scritto |
| Esc | ferma la trasmissione |
| Ctrl + Invio | Log QSO |
| Ctrl + Canc | pulisce lo schermo di decodifica |
| tieni Ctrl e premi + | ingrandisce tutto |
| tieni Ctrl e premi − | rimpicciolisce tutto |
| tieni Ctrl e premi 0 | grandezza normale |
| Rotella sulla cascata | velocità (Ctrl: intensità, Maiusc: bianco) |
| Rotella su XIT | ±10 Hz (Maiusc: ±1 Hz) |
| Clic destro su XIT | cambia il segno dello split |
| Clic sulla striscia dello skimmer | ascolto su VFO A |
| Clic destro sulla striscia | trasmissione in split su VFO B |
| Doppio clic su una riga dello skimmer | va su quella stazione e apre la decodifica |

## 22. Problemi comuni

- **Il pallino resta grigio**: il TCI di ExpertSDR3 non è attivo, oppure indirizzo e porta in ⚙ non sono giusti. Se SunKeyMB1 gira su un altro PC, controlla anche il firewall di Windows sulla porta 40001.
- **Il pallino è arancione**: la radio non è in CW, oppure ExpertSDR3 non ha ancora mandato il suo stato.
- **Non decodifica niente**: controlla che il segnale sia vicino alla riga blu e che il pitch in ⚙ corrisponda a quello della radio. Con **● Rec** puoi salvare l'audio e mandarlo per un'analisi.
- **Le lettere arrivano in ritardo**: è normale con DeepCW (circa 2 s). Per la risposta immediata scegli il motore classico.
- **La trasmissione taglia il primo punto**: aumenta **Ritardo PTT → CW** in ⚙.
- **Lo skimmer rallenta il PC**: riduci la banda IQ (48 kHz) o il numero di segnali DeepCW in ⚙.
- **Il QSO non arriva a Log4OM**: controlla che la connessione UDP 2237 di tipo JT_MESSAGE sia attiva in Log4OM e che in SunKeyMB1 ci sia «Invio UDP». In ogni caso il QSO è salvato nel file .adi.
- **Niente nominativi del cluster**: controlla che il Cluster server di Log4OM sia attivo, la porta in ⚙ e il tasto **Cluster**.
- **Niente spot su ExpertSDR3**: in ⚙ controlla che nominativi e 599 siano impostati sul programma della radio o su «entrambi», e che lo skimmer sia acceso.
- **L'amplificatore non cambia banda**: vedi «Se non funziona» nel capitolo 5.

## 23. Segnalare un problema e mandare il registro

Se qualcosa non funziona, il modo più veloce per farlo sistemare è mandare allo sviluppatore il **registro** di SunKeyMB1: un file di testo in cui SunKeyMB1 scrive tutto quello che succede con la radio (collegamento, flussi audio e IQ, porta CAT, errori).

### Dove si trova il registro

| Sistema | Cartella | File |
|---|---|---|
| Windows | `C:\Users\<nome>\Documents\SunKeyMB1` (Documenti › SunKeyMB1) | **sunkeymb1-log.txt** |

Dalla 0.6.5 non devi cercarlo: in **⚙** premi **Apri la cartella del registro** e la cartella si apre da sola. Il file riparte da capo quando supera 1 MB, quindi contiene sempre le ultime ore.

### Come segnalare il problema

1. **Riproduci il problema**: fai di nuovo quello che non funziona, così finisce nel registro.
2. Passa il mouse sul **pallino** in alto: il suggerimento mostra l'ultimo messaggio del collegamento. Annotalo.
3. **Chiudi SunKeyMB1**, così il registro è completo.
4. Apri una segnalazione su <https://github.com/IZ0JNY/HF-Sun-SDR/issues> e **allega sunkeymb1-log.txt**, oppure mandalo direttamente a IZ0JNY.
5. Scrivi anche: **radio** (MB1, oppure SunSDR2 DX…), **sistema operativo** (Windows 10 o 11), **versione di SunKeyMB1** (la vedi in ©) e **cosa hai fatto** prima del problema.

## 24. Offrimi un caffè

SunKeyMB1 è **gratuito per tutti**. Però, se lo usi, ti piace e vuoi contribuire allo sviluppo e alle ore spese per realizzarlo, è apprezzata una quota anche simbolica con **PayPal**. Basta un clic su uno dei pulsanti qui sotto (nel PDF sono collegamenti attivi):

<div class="donate"><a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=5&currency_code=EUR&item_name=CWKey">PayPal · 5 €</a> <a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=10&currency_code=EUR&item_name=CWKey">PayPal · 10 €</a> <a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=25&currency_code=EUR&item_name=CWKey">PayPal · 25 €</a> <a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=50&currency_code=EUR&item_name=CWKey">PayPal · 50 €</a> <a class="pp free" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&currency_code=EUR&item_name=CWKey">PayPal · offerta libera</a></div>

Grazie! 73 de IZ0JNY.

---

SunKeyMB1 è software libero (GNU GPL 3.0) ed è fornito senza garanzie. Sviluppato da IZ0JNY con IC8TEM (parti da IP-TRX-CTRL). DeepCW è di e04 (licenza MIT, <https://github.com/e04/web-deep-cw-decoder>). cty.dat è di AD1C (<https://www.country-files.com>). Le immagini indicate come «simulate» sono ricostruzioni dell'interfaccia: nominativi e versioni sono esempi. Segnalazioni e idee: <https://github.com/IZ0JNY/HF-Sun-SDR/issues>
