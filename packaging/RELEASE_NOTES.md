**CWKey** (prima si chiamava SunKey) è un decodificatore, skimmer e keyer CW leggero per **SunSDR2 DX** e le altre radio con **ExpertSDR3** (collegamento **TCI**) e, da questa versione, anche per i **FlexRadio serie 6000 e 8000** (FLEX-6400/6500/6600/6700, FLEX-8400/8600, Aurora) con l'**API di SmartSDR** v3/v4. Niente cavi audio e niente schede virtuali.

### Novità della 0.6.5
- **Aspetto del testo** in ⚙: carattere, dimensione del testo decodificato, dell'elenco dello skimmer e dei tasti macro, colore del testo.
- **Colori degli spot** sul panorama di ExpertSDR3 o SmartSDR, in ⚙ › Skimmer: nominativi decodificati, ultimo e penultimo 599 (carattere e dimensione li decide il programma della radio).
- Tasto **Collega / Scollega** in alto a sinistra: chiude o riapre il collegamento con la radio senza chiudere CWKey.
- In ⚙ il tasto **Apri la cartella del registro**: se qualcosa non va, manda allo sviluppatore il file cwkey-log.txt (nel manuale il capitolo «Segnalare un problema e mandare il registro»).
- Zoom dell'interfaccia: tieni premuto Ctrl (su Mac anche Cmd) e premi + o − per ingrandire o rimpicciolire, 0 per tornare normale.
- Manuale aggiornato con questi comandi.

### Novità della 0.6.4
- macOS: di nuovo due app, **CWKey-macOS-AppleSilicon.zip** per i Mac M1–M4 e **CWKey-macOS-Intel.zip** per i Mac Intel. L'app unica della 0.6.3 si chiudeva all'avvio.
- macOS: nella barra dei menu e negli avvisi il programma si chiama CWKey (non più «Avalonia Application»). Un eventuale errore all'avvio finisce nel registro Documenti › CWKey › cwkey-log.txt.

### Novità della 0.6.3
- FlexRadio **provato su un FLEX-8600 vero**: collegamento, decodifica e skimmer funzionano. Se il pallino è verde ma audio e IQ non arrivano, consenti CWKey nel firewall di Windows spuntando sia rete Privata sia Pubblica (spiegato nel manuale).
- La larghezza di banda dello skimmer scelta in ⚙ vale subito, senza spegnerlo e riaccenderlo. Con un Flex la porzione decodificata è centrata sul panorama di SmartSDR.
- Il nominativo, il nome e il rapporto cambiati in ⚙ compaiono subito anche nella scheda Macro.
- Manuale aggiornato.
- Pacchetti più semplici: per Windows solo l'installer **CWKey-Setup.exe**.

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
- ⚠️ La parte FlexRadio **non è ancora stata provata su una radio vera**: è stata provata con una radio simulata. Se qualcosa non va, mandaci il registro (passa il mouse sul pallino in alto).
- Manuale nuovo, CWKey-Manuale.pdf (in inglese CWKey-Manual.pdf), con il capitolo sul FlexRadio.

Sviluppato da **IZ0JNY** con **IC8TEM**. È software libero sotto licenza **GNU GPL 3.0**. Il riconoscimento CW usa la rete neurale **DeepCW** di e04 (licenza MIT).


## Download

| Sistema | File | Come si avvia |
|---|---|---|
| Windows 10/11 64 bit | **CWKey-Setup.exe** (installer) | Avvialo, scegli **italiano o inglese** e segui i passi. Windows avvisa che il programma non è firmato: scegli «Ulteriori informazioni» › «Esegui comunque». |
| Linux x86_64 | **CWKey-x86_64.AppImage** | Rendilo eseguibile con `chmod +x CWKey-x86_64.AppImage` (o da Proprietà › Permessi), poi doppio clic. |
| macOS Apple Silicon (M1–M4) | **CWKey-macOS-AppleSilicon.zip** | Scompatta e trascina CWKey in Applicazioni. La prima volta usa clic destro › «Apri». Se macOS dice che è danneggiata o corrotta: nel Terminale `xattr -cr /Applications/CWKey.app` (istruzioni nel file LEGGIMI dentro lo zip). |
| macOS Intel | **CWKey-macOS-Intel.zip** | Come sopra. |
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

CWKey (formerly SunKey) is a lightweight CW decoder, skimmer and keyer for SunSDR radios over TCI and FlexRadio 6000/8000 series over the SmartSDR API (choose the radio in ⚙; tested on a FLEX-8600). It uses the DeepCW neural decoder, offers a band skimmer, 16 macros and Log4OM integration, and runs on Windows, Linux and macOS. Download **CWKey-Setup.exe** for Windows and choose English in the installer, or get the AppImage or the macOS zip for your Mac (Apple Silicon or Intel). Then read **CWKey-Manual.pdf**.

Segnalazioni e idee / Issues and ideas: https://github.com/IZ0JNY/HF-Sun-SDR/issues
