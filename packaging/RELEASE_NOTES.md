## Lo sviluppo di CWKey si ferma qui

Con la versione 1.2 lo sviluppo pubblico di CWKey si ferma qui. Le richieste sono state tante, ma il tempo e i contributi sono pochi.

CWKey è già completo e funzionante, e continuerà a funzionare così com'è. Il codice sorgente è libero (GNU GPL 3.0) su GitHub: chi vuole può prenderlo e portare avanti lo sviluppo.

Chi è interessato a nuovi sviluppi e al supporto può scrivere all'autore: ivan@iz0jny.it

Un grazie di cuore ai sostenitori che hanno contribuito: **Antonio I0NUM · Claudio IK0ZIO · Jabi EA2ARU · Franco I1FQH · Yasu JI0VIF**

73 e buoni DX, Ivan IZ0JNY

---

**CWKey** è un decodificatore, skimmer e keyer CW leggero, **un solo programma per otto tipi di radio**, in sette lingue: **SunSDR** con ExpertSDR3 (collegamento **TCI**), **SunSDR MB1** (TCI più CAT seriale per l'amplificatore), **FlexRadio** serie 6000 e 8000 con l'API di SmartSDR, **Icom IC-7610 / IC-7760** con due cavi USB (CI-V e IQ), **Icom IC-7300** e **Yaesu FTDX10** con un cavo USB, **Hermes Lite 2 / ANAN / Red Pitaya** con Thetis e altri programmi con server TCI. Niente cavi audio e niente schede virtuali.

Scarica **CWKey-1.2-Setup.exe** per Windows, **CWKey-1.2-x86_64.AppImage** per Linux, **CWKey-1.2-macOS-AppleSilicon.zip** (Mac M1–M4) o **CWKey-1.2-macOS-Intel.zip**. Il manuale dettagliato è allegato in sette lingue: italiano (**CWKey-Manuale.pdf**), inglese (**CWKey-Manual.pdf**), spagnolo (**CWKey-Manual-ES.pdf**), francese (**CWKey-Manual-FR.pdf**), tedesco (**CWKey-Manual-DE.pdf**), russo (**CWKey-Manual-RU.pdf**) e romeno (**CWKey-Manual-RO.pdf**).

### Novità della 1.2
- **Yaesu FTDX10** con un solo cavo USB: CAT (porta trovata da sola), decodifica dall'audio della radio e macro con il keyer della radio (la memoria usata viene rimessa uguale dopo la trasmissione) oppure con DTR/RTS. Il FTDX10 non ha l'IQ: decodifica e skimmer lavorano dentro il filtro della radio. CAT e macro provati su un FTDX10 vero.
- **Icom IC-7300** con un solo cavo USB: CI-V, decodifica dall'audio della radio, panorama dallo scope della radio (ampiezza ±10/25/50/100 kHz) e macro. Anche qui niente IQ: lo skimmer lavora dentro il filtro della radio.
- **Scheda audio** per FTDX10 e IC-7300: in automatico CWKey prende la «USB Audio CODEC» della radio anche se nel PC ci sono altre schede «CODEC» (per esempio microHAM); in ⚙ › Connessione si può scegliere a mano. L'audio della radio funziona su Windows e Linux.
- **Hermes Lite 2 / ANAN / Red Pitaya con Thetis** (TCI) e **altri programmi con server TCI**, grazie a YO7SY. Provato su un Hermes Lite 2.
- **Tasto SPLIT** accanto a XIT: si accende quando lo split è attivo nella radio; premuto accende lo split (trasmissione dove l'hai messa col clic destro o 1 kHz sopra) e lo spegne. Con lo split acceso una **riga rossa** sotto la frequenza mostra la frequenza di trasmissione e lo scarto, per esempio `TX 14027.50 · UP 2.50`. Provato su un IC-7760 vero, anche da remoto.
- Al collegamento CWKey **mette la radio in CW** da sola, una volta, con tutte le radio.
- **Più copie di CWKey sullo stesso PC**: aprendolo una seconda volta si sceglie o si crea una sessione, con impostazioni e porta spot sue (7301, 7302…). La porta spot può aprirsi **anche agli altri PC della rete** (⚙ › Skimmer e spot › Dalla rete).
- **Icom IC-7610 / IC-7760 su Windows**: se manca il driver IQ di Icom, una finestra spiega cosa installare e apre la pagina Icom giusta.
- **Mac, IQ degli Icom**: la libreria FTDI (libftd3xx) è già dentro CWKey.app, non serve più installarla a mano.
- **Registro dettagliato** per le prove (⚙ › Log e aggiornamenti): spot, programmi collegati alla porta spot, stato della radio.
- **Romeno**: interfaccia e manuale (CWKey-Manual-RO.pdf), di YO7SY.
- Una finestra al primo avvio della 1.2 annuncia la fine dello sviluppo pubblico.
- Manuali in sette lingue aggiornati, con i capitoli nuovi su FTDX10, IC-7300, SPLIT e più copie.

### Novità della 1.1
- **Mac, chiusura all'avvio**: sui Mac Apple Silicon con macOS 27 CWKey poteva chiudersi da solo appena aperto. Era un difetto di .NET con i programmi compressi in un unico file: ora l'app per Mac non è più compressa (lo zip da scaricare pesa come prima).
- **Mac, finestre dietro**: con il 📌 acceso le finestre di ⚙ Impostazioni, ©, DX Alert e QSO si aprivano dietro la finestra principale e CWKey sembrava bloccato. Ora si aprono davanti.
- **Mac**: nella barra dei menu c'è di nuovo il nome **CWKey** al posto di «Avalonia Application».
- **SunSDR**: il ricevitore in ⚙ › Connessione si chiama **1 o 2**, come in ExpertSDR3 (prima 0 o 1). Chi aveva già scelto un ricevitore lo ritrova uguale.
- **SunSDR MB1, CAT per l'amplificatore**: con «Invio automatico» acceso la frequenza di **trasmissione** (`IF;`; con split o XIT quella del VFO B) parte di continuo, ogni mezzo secondo e subito a ogni cambio, come si aspettano gli ampli SPE (prima solo quando cambiava qualcosa, ed era sempre la frequenza del VFO A).
- **Licenze**: THIRD-PARTY-NOTICES.txt (nell'installer, nell'AppImage e negli zip per Mac) riporta il testo completo delle licenze di tutti i componenti inclusi, tra cui la **licenza MIT di DeepCW** di e04.
- Manuale in sei lingue aggiornato.

### Novità della 1.0
- **Sei lingue**: italiano, inglese, spagnolo, francese, russo e tedesco, scelte da sole con la lingua del sistema o in ⚙ › Stazione.
- **LED «Collegato»** e **modello della radio** (SunSDR2 DX, SunSDR MB1, FLEX-8600, IC-7610, IC-7760…) sotto Collega / Scollega.
- **SunSDR**: nuova casella «Permetti a CWKey di spostare il centro del panorama» (⚙ › Skimmer e spot, spenta di serie): trascinando la striscia dello skimmer sposti il centro di ExpertSDR3, per esempio per avere lo skimmer a 48 kHz da 14.000. Il VFO non cambia.
- **IC-7610**: la porta COM viene trovata subito (prima con alcune radio serviva qualche minuto).
- **Sostenitori anche nella finestra di benvenuto**; la lista si aggiorna da sola da GitHub, senza nuova versione.
- **Sostenitori**: grazie ad Antonio I0NUM, Claudio IK0ZIO, Jabi EA2ARU e Franco I1FQH!
- **Manuale in sei lingue**, con le schermate in ogni lingua; le impostazioni hanno un capitolo per ogni radio (SunSDR, MB1, Flex, Icom).

### Novità della 0.9.1
- **Tasto 599** accanto a Contest: accende o spegne le frecce dell'ultimo (1, rossa) e penultimo (2) 599, gli spot 599 sulla radio e l'analisi dei 599 per il Pile Up.
- **Icom IC-7760 e IC-7610, split con il Sub**: con la banda Sub selezionata sulla radio la riga verde resta sulla frequenza del Main e la rossa segue il Sub.

### Novità della 0.9
- **Icom IC-7610 e IC-7760, skimmer**: quando muovi il VFO lo skimmer non si svuota più; il panorama resta fermo finché il VFO rimane al suo interno e le stazioni decodificate restano in lista.
- **Icom, split**: la riga rossa **B TX** sta sulla frequenza di trasmissione letta dalla radio, accanto alla riga verde del VFO A.
- **IC-7760**: la radio viene trovata anche quando sulla stessa porta COM risponde un altro indirizzo CI-V; CWKey segue la frequenza e trasmette.
- **Skimmer**: le righe di disturbo lette come lettere a caso (tanti `*` e `<HH>`, quasi solo E I T S H) non compaiono più.
- **Registro**: un file per ogni avvio, con nominativo, radio, data e ora nel nome (per esempio `cwkey-log_IZ0JNY_Icom_2026-12-04_1325.txt`); restano gli ultimi 10.
- **Sostenitori**: la lista di chi ha contribuito nei crediti e nella finestra contributo. Grazie ad Antonio I0NUM!
- Il repository ora si chiama **IZ0JNY/CWKey**: link e controllo aggiornamenti puntano al nuovo indirizzo.
- Manuale IT/EN aggiornato.

### Novità della 0.8
- **Icom IC-7610 e IC-7760**: nuovo tipo di radio «Icom IC-7610 / IC-7760 (USB)». Cavo USB sulla presa CI-V ([USB 1] dell'IC-7610, [USB B] del controller dell'IC-7760) per frequenza, modo e macro; cavo **USB 3.0** sulla presa IQ ([USB 2] dell'IC-7610, [USB] del deck RF dell'IC-7760) per decodifica e skimmer a 48/96/192 kHz. Senza HDSDR e senza cavi audio. Servono i driver Icom «USB Driver» e «USB I/Q Package»; per le macro il BK-IN su SEMI o FULL. CWKey trova da solo la porta COM e riconosce il modello dall'indirizzo CI-V.
- **FlexRadio, due operatori sulla stessa radio**: ogni CWKey si lega alla postazione SmartSDR del suo PC e usa il suo canale DAX IQ, senza togliere l'IQ all'altro.
- **FlexRadio, Pile Up apre il VFO B** in SmartSDR (slice di trasmissione 1 kHz sopra) e lo chiude quando lo spegni. XIT e split usano una vera slice B di trasmissione.
- **Provato su radio vere**: SunSDR, SunSDR MB1, FlexRadio, Icom IC-7610 e IC-7760.
- Manuale IT/EN aggiornato: nuovo capitolo 7 sugli Icom, multi-operatore e Pile Up con il Flex nel capitolo 6.

### Novità della 0.7
- **Una sola versione per SunSDR, MB1 e Flex**: la radio si sceglie nella finestra di benvenuto o in ⚙ › Collegamento. Chi usava SunKeyMB1 ritrova le sue impostazioni.
- **Finestra di benvenuto** al primo avvio: tipo di radio, nominativo (zone CQ e ITU automatiche), lingua.
- **Lingua** automatica, italiano o inglese in ⚙ › Stazione.
- Nuovi tasti **DX Alert**, **Pile Up** e **Contest** nella riga sotto il panorama (decodifica e skimmer).
- **Pile Up** automatico o manuale, con una riga che indica dove trasmettere (su +1,10 kHz, penultimo e ultimo 599, prossimo previsto).
- **Contest**: numero progressivo 001, numeri tagliati, flusso con Invio come N1MM, macro dedicate e doppi segnalati.
- Nominativi **lavorati e doppi colorati** (verde, giallo, grigio).
- **DX Alert**: avviso quando il DX scelto compare in decodifica o nello skimmer.
- Filtri dello skimmer per **paese** e **solo CQ / solo nuovi**; tasti larghezza banda **48 / 96 / 192 kHz**.
- **Freccette e rotella del mouse** su XIT e WPM; il riquadro XIT non si sposta più quando compare SPLIT.
- **Colore dello sfondo** a scelta (14 colori) con la trasparenza applicata sopra; i colori scelti in ⚙ si vedono subito, Annulla torna indietro.
- Impostazioni divise in schede con **Salva** e **Annulla**.
- Filtro del **rumore e dei beacon automatici**: le righe ripetute senza nominativo non compaiono più.
- Panorama e waterfall più puliti, senza consumare più CPU.
- Casella del nominativo più compatta e centrata.
- Manuale nuovo, molto più dettagliato, diviso per modalità operative, in italiano e in inglese.

### Novità della 0.6.5
- **Aspetto del testo** in ⚙: carattere, dimensione del testo decodificato, dell'elenco dello skimmer e dei tasti macro, colore del testo.
- **Colori degli spot** sul panorama di ExpertSDR3 o SmartSDR, in ⚙ › Skimmer: nominativi decodificati, ultimo e penultimo 599 (carattere e dimensione li decide il programma della radio).
- Tasto **Collega / Scollega** in alto a sinistra: chiude o riapre il collegamento con la radio senza chiudere CWKey.
- In ⚙ il tasto **Apri la cartella del registro**: se qualcosa non va, manda allo sviluppatore il file cwkey-log.txt (nel manuale il capitolo «Segnalare un problema e mandare il registro»).
- Zoom dell'interfaccia: tieni premuto Ctrl (su Mac anche Cmd) e premi + o − per ingrandire o rimpicciolire, 0 per tornare normale.
- Manuale aggiornato con questi comandi.

### Novità della 0.6.4
- macOS: di nuovo due app, **CWKey-1.1-macOS-AppleSilicon.zip** per i Mac M1–M4 e **CWKey-1.1-macOS-Intel.zip** per i Mac Intel. L'app unica della 0.6.3 si chiudeva all'avvio.
- macOS: nella barra dei menu e negli avvisi il programma si chiama CWKey (non più «Avalonia Application»). Un eventuale errore all'avvio finisce nel registro Documenti › CWKey › cwkey-log.txt.

### Novità della 0.6.3
- FlexRadio **provato su un FLEX-8600 vero**: collegamento, decodifica e skimmer funzionano. Se il pallino è verde ma audio e IQ non arrivano, consenti CWKey nel firewall di Windows spuntando sia rete Privata sia Pubblica (spiegato nel manuale).
- La larghezza di banda dello skimmer scelta in ⚙ vale subito, senza spegnerlo e riaccenderlo. Con un Flex la porzione decodificata è centrata sul panorama di SmartSDR.
- Il nominativo, il nome e il rapporto cambiati in ⚙ compaiono subito anche nella scheda Macro.
- Manuale aggiornato.
- Pacchetti più semplici: per Windows solo l'installer **CWKey-1.1-Setup.exe**.

### Novità della 0.6.2
- FlexRadio: audio e IQ arrivano anche con il firewall di Windows acceso. CWKey manda alla radio un piccolo pacchetto ogni 5 secondi dalla sua porta UDP, così il firewall lascia passare i flussi di ritorno (come fanno gli altri programmi per Flex).
- FlexRadio: porta UDP sempre libera (la 4991 la usano già SmartSDR e DAX), scelta migliore della postazione SmartSDR a cui legarsi, registro più dettagliato con i comandi e i pacchetti ricevuti.

### Novità della 0.6.1
- FlexRadio: lo skimmer accetta il flusso DAX IQ anche se l'identificativo è diverso da quello atteso e, se il centro del panorama non è ancora noto, usa la frequenza della slice (prima i dati IQ potevano essere scartati senza avviso).
- FlexRadio: messaggi chiari quando il DAX IQ non parte o non arriva nulla sulla porta UDP (con il conteggio dei pacchetti audio e IQ ricevuti).
- Registro del collegamento in **Documenti › CWKey › cwkey-log.txt**: è il file da mandare se qualcosa non va.

### Novità della 0.6.0
- **Nuovo nome: CWKey.** Chi aggiorna da SunKey ritrova impostazioni, macro e log ADIF. L'installer sostituisce SunKey.
- **FlexRadio**: in ⚙ › Radio scegli «FlexRadio (SmartSDR)». Indirizzo vuoto = la radio si trova da sola in rete. Segue la slice con la TX (o la slice A…H che scegli), l'audio arriva come flusso DAX in rete (non serve aprire DAX), il keyer usa il **CWX** della radio (accendi il break-in in SmartSDR), lo skimmer usa il **DAX IQ** del panorama, spot e 599 vanno sul panorama di SmartSDR, l'XIT è quello della slice. SmartSDR o Maestro devono essere aperti.
- Manuale nuovo, CWKey-Manuale.pdf (in inglese CWKey-Manual.pdf), con il capitolo sul FlexRadio.

Sviluppato da **IZ0JNY** con **IC8TEM**. È software libero sotto licenza **GNU GPL 3.0**. Il riconoscimento CW usa la rete neurale **DeepCW** di e04 (licenza MIT).


## Download

| Sistema | File | Come si avvia |
|---|---|---|
| Windows 10/11 64 bit | **CWKey-1.1-Setup.exe** (installer) | Avvialo, scegli **italiano o inglese** e segui i passi. Windows avvisa che il programma non è firmato: scegli «Ulteriori informazioni» › «Esegui comunque». |
| Linux x86_64 | **CWKey-1.1-x86_64.AppImage** | Rendilo eseguibile con `chmod +x CWKey-1.1-x86_64.AppImage` (o da Proprietà › Permessi), poi doppio clic. |
| macOS Apple Silicon (M1–M4) | **CWKey-1.1-macOS-AppleSilicon.zip** | Scompatta e trascina CWKey in Applicazioni. La prima volta usa clic destro › «Apri». Se macOS dice che è danneggiata o corrotta: nel Terminale `xattr -cr /Applications/CWKey.app` (istruzioni nel file LEGGIMI dentro lo zip). |
| macOS Intel | **CWKey-1.1-macOS-Intel.zip** | Come sopra. |
| Manuale in italiano | **CWKey-Manuale.pdf** | Installazione, configurazione di ExpertSDR3 e Log4OM, tutte le funzioni con le schermate. |
| Manual in English | **CWKey-Manual.pdf** | The same manual in English. |

## Come si collega

1. In ExpertSDR3 attiva il server TCI: Options › TCI, di solito sulla porta 40001.
2. Avvia CWKey. Si collega da solo a `127.0.0.1:40001`. Su Linux e macOS, in ⚙ metti l'indirizzo del PC Windows dove gira ExpertSDR3.
3. Metti la radio in CW. Il pitch viene letto dalla radio e CWKey non cambia la tua ricezione.

## Cosa fa

- Decodifica con **DeepCW** o con il decodificatore classico. Velocità e rapporto linea/punto si adattano da soli.
- Cascata orizzontale con le lettere sotto i segni. I nominativi decodificati sono in verde, quelli del **DX cluster** (via Log4OM) in azzurro.
- Database nominativi **SCP.DB** già incluso. Nel testo i nominativi del database sono in arancione: un clic e vanno nella casella del nominativo.
- Doppio clic su un nominativo nel testo: CWKey lo controlla con **cty.dat** e, se è valido, lo copia nella casella del nominativo e in Log4OM.
- **Skimmer** su tutta la banda, fino a 192 kHz. Resta acceso anche mentre decodifichi, così gli spot continuano ad arrivare. Con un doppio clic su un segnale la radio va su quella stazione e ritrovi il testo già decodificato.
- Lo schermo si pulisce da solo quando cambi frequenza.
- Nominativi decodificati e ultimi due **599** anche sul panorama di **ExpertSDR3** come spot: in ⚙ scegli solo CWKey, solo ExpertSDR3 o entrambi.
- **Keyer** con 16 macro (F1–F8 e Maiusc + F1–F8). `>` e `<` alzano e abbassano la velocità di 2 WPM. C'è un ritardo PTT impostabile e un **XIT** di ±50 Hz per i pileup.
- **Log QSO** verso Log4OM, sulla stessa connessione UDP di JTDX (porta 2237), e su un file .adi.
- Interfaccia in **italiano e inglese**. Controlla da solo gli aggiornamenti su GitHub, all'avvio e ogni 2 ore.

## In English

CWKey (formerly SunKey) is a lightweight CW decoder, skimmer and keyer for SunSDR radios over TCI and FlexRadio 6000/8000 series over the SmartSDR API (choose the radio in ⚙; tested on a FLEX-8600). It uses the DeepCW neural decoder, offers a band skimmer, 16 macros and Log4OM integration, and runs on Windows, Linux and macOS. Download **CWKey-1.1-Setup.exe** for Windows and choose English in the installer, or get the AppImage or the macOS zip for your Mac (Apple Silicon or Intel). Then read **CWKey-Manual.pdf**.

Segnalazioni e idee / Issues and ideas: https://github.com/IZ0JNY/CWKey/issues
