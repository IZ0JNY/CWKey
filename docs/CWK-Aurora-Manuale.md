# CWK Aurora

**Un decoder per il CW riflesso dall'aurora. Come si usa, e perché funziona così.**

Ivan De Cesaris IZ0JNY · 24 dicembre 2026 · versione 1.0, di prova

![La finestra di CWK Aurora](manual/aurora/it/on4khg.png)

L'immagine è il programma vero dopo aver letto una registrazione vera di ON4KHG via aurora, aperta con **Apri file**.

## In breve

- Mike GD6ICR ha chiesto un decoder per il CW via aurora, dove la nota non è un tono ma un soffio. Questo programma è la mia risposta.
- I decoder CW normali ascoltano con un filtro stretto. Sull'aurora prendono solo una piccola parte del segnale, e quella parte sale e scende a caso. CWK Aurora invece **somma la potenza su tutta la larghezza del soffio**.
- Su due registrazioni dal vivo via aurora i decoder normali non leggono niente di utile. CWK Aurora legge una parte del testo: il rapporto, pezzi dei locatori e quasi tutti e due i nominativi. **Non legge tutto**, e questo documento mostra anche gli errori.
- Legge dal vivo dalla radio, e legge anche **registrazioni MP3 e WAV** senza nessuna radio.
- È un programma piccolo e separato, per Windows e per gli Icom **IC-705, IC-905 e IC-9700**.
- È una versione di prova. Non è pubblicata, ed è stata provata con radio simulate, non ancora con una vera.

# Parte 1. Usare il programma

## 1. Cosa serve

- Un PC con Windows a 64 bit.
- Per leggere una registrazione, nient'altro: vai al capitolo 5.
- Per leggere dal vivo, un IC-705, IC-905 o IC-9700, collegato con il cavo USB o in rete (Wi-Fi o LAN).
- Per il cavo USB, lo **USB Driver** della tua radio dal sito Icom. Va installato prima di collegare il cavo.

Il programma c'è in due forme: un installatore (**CWK-Aurora-Setup.exe**) e uno zip con il solo file **CWK-Aurora.exe**, che parte senza installare niente. Ha una cartella sua e impostazioni sue, quindi non tocca CWK né le sue impostazioni.

## 2. Preparare la radio

Queste due regolazioni contano più di qualsiasi cosa nel programma:

| Regolazione | Valore | Perché |
|---|---|---|
| Filtro di ricezione | **largo 2-3 kHz** | Un filtro CW stretto taglia quasi tutto il soffio prima che il programma lo senta |
| AGC | **lenta o spenta** | Un'AGC veloce alza il rumore nelle pause, e sono le pause a separare punti e linee |

Per il cavo USB controlla anche:

| Menu | Voce | Valore |
|---|---|---|
| SET › Connectors › USB AF/IF Output (905: USB/AV-OUT AF/IF Output) | Output Select | **AF** |
| SET › Connectors › CI-V | CI-V Address | quello di fabbrica (705: A4h, 905: ACh, 9700: A2h) |

Per la rete: accendi **Network Control** nella radio, scegli utente e password, spegni e riaccendi la radio e segnati il suo indirizzo IP.

## 3. Collegarsi

1. Premi **⚙**.
2. Scegli la radio e il collegamento: **Cavo USB** oppure **Rete (Wi-Fi / LAN)**.
3. Con il cavo lascia **Automatica**: il programma cerca da solo la porta COM e la scheda audio. In rete scrivi indirizzo, utente e password.
4. Premi **OK**, poi **Collega**. Quando la radio risponde, in alto compare la frequenza e il pallino in basso a sinistra diventa verde.

![Impostazioni del collegamento in rete](manual/aurora/it/on4khg-rete.png)

La porta COM la può usare un solo programma alla volta. Chiudi prima gli altri programmi che la usano.

## 4. Leggere

| Nella finestra | Cos'è |
|---|---|
| Cascata | L'audio ricevuto da 200 a 2900 Hz, con il tempo da sinistra a destra. Le due righe verdi sono la banda in uso |
| **Banda** | **Auto** trova da sola dov'è il segnale. Se sbaglia, scegli una larghezza da 200 a 2000 Hz e fai clic sulla cascata per mettere il centro |
| Lettere bianche | Le due letture interne sono d'accordo |
| Lettere grigie | Le ha trovate una lettura sola: sono dubbie |
| **✕ Pulisci** | Cancella il testo |
| **● Rec** | Salva l'ultimo minuto di audio in un file WAV in Documenti › CWK-Aurora |

Il testo arriva circa **3 secondi dopo** il segnale, perché il programma aspetta di confrontare le due letture. Una lettera bianca è più affidabile, ma non è garantita.

## 5. Leggere una registrazione

1. Premi **Apri file** e scegli un file **MP3** o **WAV**. La radio non serve. Se è collegata, il programma la scollega.
2. Il file viene letto circa 10 volte più in fretta del vero: per mezzo minuto di registrazione servono 3 o 4 secondi. Non si sente nessun suono.
3. Il testo comincia su una riga nuova, così puoi aprire più file uno dopo l'altro e confrontarli. In alto c'è il nome del file, in basso a sinistra i secondi già letti.
4. Per provare un'altra larghezza, cambia **Banda** e riapri il file.

Lo stesso file con le stesse impostazioni dà sempre lo stesso testo. La stessa registrazione convertita in un altro formato può cambiare qualche lettera, perché il segnale è al limite.

## 6. Trasmettere

Scrivi il testo nella riga in basso e premi **Invio**. Lo trasmette il keyer della radio, alla velocità indicata in WPM. **Stop**, o il tasto **Esc** in quella riga, lo ferma. Se nella radio il break-in è spento, il programma accende il semi break-in, perché altrimenti la radio non trasmette.

# Parte 2. Perché funziona così

## 7. Il problema: il tono non c'è

Nel CW normale la nota è una riga sottile. Il decoder ci mette sopra un filtro stretto, e tutto quello che sta fuori è rumore da buttare. Dopo l'aurora lo stesso segnale è sparso su centinaia di hertz, forse più di 1 kHz a 144 MHz, e si sente come un soffio che si accende e si spegne.

Un filtro stretto su questo soffio ha due problemi:

- **Butta via il segnale.** Con 1000 Hz di soffio e un filtro da 40 Hz passa solo il 4 % circa dell'energia.
- **Quello che resta è casuale.** Dentro una fetta stretta il soffio sale e scende da solo, anche col tasto giù. Quei buchi sembrano pause tra i punti.

![Le stesse cinque lettere: spettro, filtro stretto, potenza sommata](manual/aurora/it/fig-sig.svg)

Questo è un pezzo vero della registrazione di ON4KHG. La riga arancione è quello che sente un filtro stretto: il Morse non si vede. La riga blu è lo stesso momento con la potenza sommata sulla banda, e a occhio si legge N J O 1 0.

## 8. L'idea: sommare la potenza, non rifare il tono

Viene voglia di ricostruire la nota originale. Non può funzionare: ogni fettina del soffio ha una fase casuale, quindi sommandole non si ottiene un tono, si cancellano tra loro. **La potenza non ha fase**, quindi si può sempre sommare.

E diventa anche più stabile. Una fettina da sola sale e scende molto. Tante fettine sommate no, perché è raro che calino tutte nello stesso momento. Così la larghezza del segnale, che per un decoder normale è un problema, qui diventa un vantaggio.

![Dall'audio al testo](manual/aurora/it/fig-flow.svg)

## 9. Passo per passo

1. **Fette corte.** L'audio viene tagliato in fette da 16 ms, una ogni 5 ms. Sono abbastanza corte da vedere i punti, e ogni riga di frequenza è larga 62,5 Hz.
2. **Ogni riga ha il suo rumore.** Il rumore di ogni riga si misura dai suoi valori bassi negli ultimi 6 secondi, cioè quando il tasto è su. Ogni riga viene divisa per il suo rumore, così una riga rumorosa non domina.
3. **Trovare la banda.** Le righe del segnale salgono e scendono **insieme**, perché le muove lo stesso tasto. Quelle del rumore vanno ognuna per conto suo. Il programma cerca le righe che si muovono insieme, e quella è la banda. Non usa il pitch della radio, perché l'aurora può anche spostare il segnale.
4. **Le righe più forti contano di più.** Le righe dove il segnale è più forte hanno più peso. Al simulatore è andata meglio che con pesi uguali.
5. **Le stazioni strette restano fuori.** Una riga molto più forte delle vicine è una stazione normale dentro il soffio, e viene esclusa.
6. **Media su mezzo punto.** Ho provato da 0,3 a 0,5 punti: 0,5 è la migliore. Il risultato è l'inviluppo, la riga blu qui sopra.
7. **Una soglia più bassa.** Con la potenza sommata la differenza tra tasto giù e tasto su è piccola. La soglia del decoder normale si aprirebbe di rado, quindi qui è più bassa e segue la larghezza della banda.

## 10. Due letture, un testo

L'inviluppo viene letto in due modi:

- **Decoder classico**: misura punti, linee e pause.
- **DeepCW**, una rete neurale di e04. Conosce solo i toni veri, quindi con l'inviluppo si manipola una **nota pulita a 800 Hz**, che si dà a DeepCW. Si aggiunge un po' di rumore bianco, perché così DeepCW sbaglia meno che con una nota perfettamente pulita.

Al simulatore andava meglio il decoder classico. Sulle registrazioni vere andava meglio DeepCW. Nessuno dei due vince sempre, quindi il programma li confronta lettera per lettera con l'inviluppo: l'energia sta dove dovrebbero stare i punti e le linee di quella lettera? Tiene la sequenza di lettere che spiega meglio il segnale.

Le due letture non si vedono separate. Un testo solo è più comodo in radio, e le lettere grigie dicono già dove stare attenti.

## 11. Cosa è andato storto

- **La prima banda automatica sbagliava sui segnali veri.** Al simulatore funzionava, ma un filtro stretto della radio, i colpi e il quasi silenzio all'inizio la confondevano.
- **La banda saltava a metà messaggio**, e proprio lì si perdevano le lettere. Adesso cambia solo se quella nuova è chiaramente migliore.
- **L'inizio andava perso** mentre il programma cercava la banda. Adesso, appena trova il segnale, torna indietro e rilegge gli ultimi secondi, fino a 6.
- **Una media migliore nascondeva un risultato peggiore.** Una modifica migliorava il simulatore e peggiorava le registrazioni vere. Da allora tengo una modifica solo se nessuna delle due registrazioni peggiora.

# Parte 3. Cosa è stato misurato

## 12. Le due registrazioni dal vivo

Sono due QSO veri via aurora, registrati da IC8FAX. In una trasmette ON4KHG, nell'altra DF6NA. In tutte e due il filtro della radio era largo solo circa 600 Hz, e il segnale stava sul bordo basso, in parte tagliato.

**Come sono state lette.** Prima l'audio è passato nei decoder normali: niente di utile. Poi la potenza è stata sommata sulla banda, punti e linee sono stati letti a occhio sull'inviluppo, e il programma è stato regolato finché non ha trovato da solo la banda e il testo. I due nominativi si sono saputi solo **dopo** la lettura a occhio. Una parte delle regolazioni successive è stata fatta quando erano già noti.

### ON4KHG, 31 secondi

| | Testo |
|---|---|
| Programma | `ZFAXIC8R ADONWKHG5152AINJZ10XOJO10` |
| Letto a occhio | IC8FAX ? DE ON4KHG 52A ? JO10XO JO10XO |

- **Giusto nel testo del programma:** FAX, IC8, ON, KHG, 52A e gran parte del locatore, 10XO la prima volta e JO10 la seconda.
- **Sbagliato:** DE esce come AD, il 4 di ON4KHG come W, il primo locatore ha una Z al posto della O e il secondo perde le ultime due lettere.

### DF6NA, 24 secondi

| | Testo |
|---|---|
| Programma | `F 8F1DF6N1E R5152AMN 9 KBK` |
| Letto a occhio | IC8FAX ? DF6NA UR 52A 52A JN49XS BK |

- **Giusto nel testo del programma:** DF6N, 52A una volta, BK.
- **Sbagliato:** l'ultima lettera del nominativo esce come 1, UR come E R, e il locatore è quasi tutto perso.

![DF6NA nel programma](manual/aurora/it/df6na.png)

### Cosa è confermato e cosa no

| | Stato |
|---|---|
| I nominativi ON4KHG e DF6NA | **Confermati**: si sanno dalle registrazioni. A occhio ON4KHG era stato letto intero, DF6NA senza l'ultima lettera |
| Il rapporto 52A e il locatore JO10XO | Letti a occhio, ma **non controllati** su un log. In 52A il 5 viene in parte dal contesto |
| IC8FAX chiamato all'inizio | **Dedotto**: compaiono FAX, IC8 e 8F, e le registrazioni le ha fatte IC8FAX |
| XS di JN49XS, le parti segnate ? | **Dubbi** |

### Il conto degli errori

Sono le lettere sbagliate, mancanti o in più rispetto al testo che credo sia stato trasmesso (37 lettere per ON4KHG, 27 per DF6NA). Quel testo è in parte dedotto, quindi i numeri sono un'indicazione e non un punteggio esatto.

Ogni registrazione è stata letta 8 volte, con piccole modifiche innocue come un po' di rumore aggiunto prima. Il risultato si sposta un poco ogni volta, quindi la tabella dà il minimo e il massimo:

| | Solo classico | Solo DeepCW | **Testo unico** |
|---|---|---|---|
| ON4KHG (37 lettere) | da 15 a 17 | da 7 a 13 | **da 7 a 12** |
| DF6NA (27 lettere) | da 17 a 19 | da 11 a 16 | **da 11 a 13** |

Tutte e tre le colonne usano già la potenza sommata. In nessuna delle 16 letture il testo unico è andato peggio del migliore degli altri due, ma il guadagno è piccolo. Resta sbagliata tra un quinto e metà delle lettere.

## 13. Al simulatore

Ho fatto anche un simulatore: Morse che accende e spegne un soffio casuale della larghezza voluta, più rumore bianco, attraverso il filtro di una radio.

![Errori sulle lettere: decoder normale e CWK Aurora](manual/aurora/it/fig-err.svg)

| Larghezza del soffio | 9 dB | 6 dB | 3 dB |
|---|---|---|---|
| 200 Hz | 0 % | 0,6 % | 4 % |
| 500 Hz | 0 % | 1,1 % | 6,9 % |
| 1000 Hz | 0,6 % | 2,3 % | 51 % |
| 1500 Hz | 0 % | 5,7 % | 98 % |

*Lettere sbagliate nel testo unico, 15 WPM, 3 prove per valore, SNR in 500 Hz col tasto giù.*

- DeepCW usato direttamente sul soffio sbaglia quasi tutto (dal 99 al 100 % di errori) a tutte le larghezze e i livelli provati.
- Lettere bianche: 2269 giuste, 9 sbagliate. Lettere grigie: 420 giuste, 91 sbagliate.
- Con il solo rumore, senza segnale, il programma scrive circa una lettera inventata al minuto.

Il simulatore è più gentile della realtà. Non ha un filtro stretto che taglia il segnale, non ha colpi e la manipolazione è solo un po' irregolare, quindi **le registrazioni vere contano più di questi numeri**.

## 14. Cosa manca ancora

- **Registrazioni indipendenti.** Il programma è stato regolato su queste stesse due registrazioni. Solo altre, nuove, possono dire davvero quanto vale.
- **Una radio vera.** Il cavo USB con tutti e tre i modelli, la rete con l'IC-9700 e la trasmissione sono stati provati solo con radio simulate.
- **FAI.** È simile all'aurora, quindi lo stesso metodo probabilmente va bene, ma non è ancora stato provato.

## 15. Come aiutare

La cosa più utile è una registrazione di un segnale aurorale vero, anche debole:

- filtro della radio **2-3 kHz**, AGC **lenta o spenta**
- **WAV**, non MP3 se possibile, da qualche secondo prima che cominci il segnale
- i **nominativi, i rapporti e i locatori** dal log, così il testo si può controllare davvero
- data, frequenza e radio

Una registrazione la puoi controllare prima tu con **Apri file**. Quando ascolti dal vivo, il tasto **● Rec** salva l'ultimo minuto nel formato giusto.

## 16. Ringraziamenti

- **Ivan De Cesaris IZ0JNY**: il programma.
- **Mike GD6ICR** ha chiesto questo decoder. La finestra adesso mostra "in collaborazione con Mike GD6ICR": è una mia proposta, e la scritta resta solo se Mike è d'accordo.
- **IC8FAX**: le due registrazioni via aurora.
- **DeepCW** di e04 (licenza MIT), la rete neurale della seconda lettura.
- **NLayer** di Mark Heath e Andrew Ward (licenza MIT), per leggere i file MP3.
- **wfview**, di Elliott Liggett W6EL e Phil Taylor M0VSE, per il protocollo di rete Icom.
- Alcune parti vengono da CWK e da IP-TRX-CTRL di Costantino Cerrotta IC8TEM. CWK Aurora è software libero con licenza GPL-3.0.
