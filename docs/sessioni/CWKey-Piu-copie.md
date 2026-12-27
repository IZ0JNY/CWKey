# CWKey Multi-Session — Più copie sullo stesso PC

**Le sessioni: due o più CWKey aperti insieme, ognuno con la sua radio, le sue impostazioni e la sua porta spot**

CWKey Multi-Session · special version for IT9EQO · versione 1.2 di prova · IZ0JNY

---

## 1. A cosa serve

Con le **sessioni** puoi tenere aperte più copie di CWKey sullo stesso computer. Per esempio:

- due skimmer sulla stessa SunSDR, uno sul ricevitore 1 e uno sul ricevitore 2;
- un FlexRadio con due slice, una copia di CWKey per slice;
- due radio diverse collegate allo stesso PC;
- più skimmer che mandano gli spot a un aggregatore (collettore di spot).

Ogni copia ha **le sue impostazioni**, **la sua porta spot** e **il suo registro**. La prima copia che apri resta quella di sempre: non cambia niente rispetto a prima.

## 2. Aprire la seconda copia, passo passo

1. Apri CWKey come al solito. Questa è la copia normale.
2. Apri CWKey **un'altra volta**, con un doppio clic sulla stessa icona.
3. Siccome CWKey è già aperto, compare la finestra **«Aprire un'altra copia di CWKey?»**.

![La finestra delle sessioni, la prima volta](manual/sessioni-prima-volta.png)

4. In **Nuova sessione** c'è già un nome proposto (Skimmer2). Puoi lasciarlo o scriverne un altro, per esempio `RX2`, `SliceB` o `40m`.
5. Premi **Apri**. Si apre la seconda copia di CWKey. Il nome della sessione compare nel titolo della finestra, così sai sempre quale copia stai guardando.

![Due copie aperte: nel titolo della seconda c'è il nome della sessione](manual/due-copie.png)

6. Nella seconda copia premi **⚙** e scegli che cosa deve ascoltare:
   - **SunSDR con ExpertSDR3:** ⚙ › Connessione › **Ricevitore (TRX)** = 2 (la prima copia resta sul ricevitore 1).
   - **FlexRadio:** ⚙ › Connessione › **Slice** = B e **Canale DAX** = 2 (la prima copia resta sulla slice A, canale DAX 1).
   - **Un'altra radio:** ⚙ › Connessione › **Tipo di radio**, poi la sua porta.
7. Premi **Salva**. Da ora in poi quella sessione si ricorda tutto da sola.

Una sessione nuova parte dalle impostazioni della copia normale: nominativo, macro, colori e zone sono già pronti.

## 3. Riaprire una sessione

La volta dopo apri CWKey due volte come prima. Nella finestra c'è l'elenco **Sessioni**: scegli la tua (per esempio Skimmer2) e premi **Apri**.

![Le sessioni già create nell'elenco](manual/sessioni-it.png)

Una sessione già aperta in un'altra copia compare con la scritta **(già aperta)** e non si può scegliere: così due copie non usano mai le stesse impostazioni.

Per una terza o quarta copia fai lo stesso: apri CWKey un'altra volta e crea una sessione nuova (Skimmer3, Skimmer4…).

## 4. La porta degli spot di ogni copia

Ogni copia manda gli spot dello skimmer su una sua porta Telnet:

| Copia | Porta spot |
|---|---|
| copia normale | 7300 |
| prima sessione nuova | 7301 |
| seconda sessione nuova | 7302 |
| e così via | 7303, 7304… |

CWKey sceglie da solo la prima porta libera quando crei la sessione. La vedi e la puoi cambiare in **⚙ › Skimmer e spot › Porta Telnet**.

Nel programma di log, o nell'aggregatore di spot, aggiungi un collegamento Telnet per ogni copia: indirizzo `127.0.0.1` (se è sullo stesso PC) e la porta di quella copia.

## 5. Mandare gli spot a un altro PC (aggregatore in rete)

Di serie la porta spot risponde **solo ai programmi sullo stesso PC**. Se l'aggregatore di spot gira su un altro computer:

1. In ogni copia di CWKey apri **⚙ › Skimmer e spot**.
2. Metti la spunta su **Dalla rete: anche gli altri PC possono collegarsi**.
3. Premi **Salva**.
4. Su Windows, la prima volta, compare la domanda del firewall: consenti CWKey, sulle reti private (e pubbliche se la tua rete è segnata come pubblica).
5. Nell'aggregatore, sull'altro PC, scrivi l'indirizzo IP del PC con CWKey (per esempio `192.168.1.20`) e la porta di ogni copia (7300, 7301…).

![⚙ › Skimmer e spot: la porta Telnet e la casella «Dalla rete»](manual/sessione-porta-spot.png)

## 6. Aprire una sessione direttamente (collegamento sul desktop)

Se usi sempre le stesse sessioni puoi farti un'icona per ognuna:

1. Clic destro sull'icona di CWKey sul desktop › **Copia**, poi **Incolla**.
2. Clic destro sulla copia › **Proprietà**.
3. Nella casella **Destinazione**, dopo `CWKey.exe"`, aggiungi uno spazio e `--session Skimmer2`.
4. **OK**. Con un doppio clic su quell'icona si apre subito la sessione Skimmer2, senza la finestra di scelta.

**Sul Mac** la seconda copia si apre dal Terminale con: `open -n -a CWKey` (la finestra delle sessioni compare come su Windows).

## 7. Dove stanno i file

- **Impostazioni** della copia normale: `%APPDATA%\HF-Sun-SDR\settings.json`.
- **Impostazioni di ogni sessione:** `%APPDATA%\HF-Sun-SDR\sessions\NOME\settings.json`.
- **Registro** (da mandare se qualcosa non va): Documenti › CWKey › `cwkey-log_NOMINATIVO_RADIO_NOME_data.txt`. Il nome della sessione è dentro il nome del file.
- **Log dei QSO** (`cwkey.adi`): è **uno solo per tutte le copie**.

Per **cancellare una sessione** chiudi la sua copia di CWKey e cancella la cartella `%APPDATA%\HF-Sun-SDR\sessions\NOME`.

## 8. Problemi comuni

| Cosa vedi | Cosa fare |
|---|---|
| «La sessione … è già aperta: scegline un'altra» | Quella sessione è già aperta in un'altra copia: scegline un'altra o creane una nuova. |
| Nel registro: «Server degli spot non avviato» | Quella porta spot la usa già un altro programma o un'altra copia: cambia la porta in ⚙ › Skimmer e spot › Porta Telnet. |
| Due copie mostrano la stessa cosa | Nella seconda copia scegli un altro ricevitore (SunSDR) o un'altra slice e un altro canale DAX (Flex). |
| L'aggregatore sull'altro PC non si collega | Spunta «Dalla rete» in ogni copia e consenti CWKey nel firewall di Windows. Controlla indirizzo IP e porta. |
| Sul Mac si apre sempre la stessa finestra | Apri la seconda copia dal Terminale con `open -n -a CWKey`. |

73 e buoni DX — IZ0JNY
