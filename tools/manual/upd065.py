import re, sys
def renum(s, f):
    s=re.sub(r'^## (\d+)\. ', lambda m: f'## {f(int(m.group(1)))}. ', s, flags=re.M)
    a=s.index('<div class="toc"'); b=s.index('</div>', a)
    toc=re.sub(r'^(\d+)\. ', lambda m: f'{f(int(m.group(1)))}. ', s[a:b], flags=re.M)
    s=s[:a]+toc+s[b:]
    s=re.sub(r'((?:capitol[oi]|chapters?) )(\d+)', lambda m: m.group(1)+str(f(int(m.group(2)))), s)
    s=re.sub(r'(e il |and )(\d+)( per | for )', lambda m: m.group(1)+str(f(int(m.group(2))))+m.group(3), s)
    return s
def rep(s,a,b):
    assert a in s, a[:80]; return s.replace(a,b)
def table_shift(s, head):
    # numbers in the ann-decode table: shift rows by +1 and insert row 1
    i=s.index(head); j=s.index('\n\n', i)
    t=s[i:j]
    t=re.sub(r'^\| (\d+) \|', lambda m: f'| {int(m.group(1))+1} |', t, flags=re.M)
    return s[:i]+t+s[j:]

L=sys.argv[1]
p='docs/MANUALE.md' if L=='it' else 'docs/MANUAL.md'
s=open(p).read()
f=lambda n: n+1 if n>=8 else n
s=renum(s,f)   # now: 8 = new chapter slot is free; problems=22, coffee=23
s=renum(s, lambda n: n+1 if n>=23 else n)  # coffee=24, 23 free for report chapter
V='Versione 0.6.4' if L=='it' else 'Version 0.6.4'
s=rep(s, V, V.replace('0.6.4','0.6.5'))
if L=='it':
    s=rep(s,"7. La schermata Decodifica: tutti i pulsanti\n","7. La schermata Decodifica: tutti i pulsanti\n8. **Come ingrandire i caratteri e cambiare i colori**\n")
    s=rep(s,"22. Problemi comuni\n","22. Problemi comuni\n23. Segnalare un problema e mandare il registro\n")
    # table
    s=table_shift(s,"| N. | Pulsante o zona | A cosa serve |")
    s=rep(s,"| N. | Pulsante o zona | A cosa serve |\n|---|---|---|\n","| N. | Pulsante o zona | A cosa serve |\n|---|---|---|\n| 1 | **Scollega / Collega** | Chiude o riapre il collegamento con la radio senza chiudere CWKey. Da scollegato la riga di stato dice «Radio scollegata (tasto Collega)». <!--v065-->(dalla 0.6.5)<!--/v065--> |\n")
    s=rep(s,"(verde, arancione, rosso, grigio: vedi capitolo 4)","(verde, arancione, rosso, grigio: vedi capitolo 4)")
    newch=r"""## 8. Come ingrandire i caratteri e cambiare i colori

### Ingrandire tutto (zoom dell'interfaccia)

Lo zoom ingrandisce o rimpicciolisce **tutta** la finestra di CWKey: testo, cascata, pulsanti.

- **Per ingrandire tutto**: tieni premuto il tasto **Ctrl** e premi il tasto **+** (più).
- **Per rimpicciolire**: tieni premuto **Ctrl** e premi il tasto **−** (meno).
- **Per tornare alla grandezza normale**: tieni premuto **Ctrl** e premi **0** (zero).
- Va bene anche il **+** e il **−** del tastierino numerico. <!--v065-->Sul Mac, dalla 0.6.5, puoi usare anche il tasto **Cmd (⌘)** al posto di Ctrl.<!--/v065-->
- In alternativa: apri **⚙**, alla voce **Zoom interfaccia** scegli **125 %**, **150 %**, **200 %**… (oppure **Automatico**) e premi **Salva** in fondo.

<!--v065-->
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

![Testo decodificato più grande e in ambra](manual/it/look-big.png)

### I colori degli spot sul panorama della radio

In **⚙ › Skimmer** scegli i colori dei nominativi che CWKey disegna sul panorama di ExpertSDR3 o SmartSDR (capitolo 13):

- **Colore spot su ExpertSDR3/SmartSDR**: i nominativi decodificati (di serie verde);
- **Colore ultimo 599** (di serie rosso) e **Colore penultimo 599** (di serie arancione).

Il carattere e la grandezza di quelle scritte li decide ExpertSDR3 o SmartSDR: il TCI e l'API del Flex non permettono di cambiarli.
<!--/v065-->

"""
    i=s.index("## 9. La cascata"); s=s[:i]+newch+s[i:]
    report=r"""## 23. Segnalare un problema e mandare il registro

Se qualcosa non funziona, il modo più veloce per farlo sistemare è mandare allo sviluppatore il **registro** di CWKey: un file di testo in cui CWKey scrive tutto quello che succede con la radio (collegamento, slice, flussi audio e IQ, errori).

### Dove si trova il registro

| Sistema | Cartella | File |
|---|---|---|
| Windows | `C:\Users\<nome>\Documents\CWKey` (Documenti › CWKey) | **cwkey-log.txt** |
| macOS | `~/Documents/CWKey` (Documenti › CWKey) | **cwkey-log.txt** |
| Linux | `~/Documents/CWKey` (o la home se manca la cartella Documenti) | **cwkey-log.txt** |

<!--v065-->Dalla 0.6.5 non devi cercarlo: in **⚙** premi **Apri la cartella del registro** e la cartella si apre da sola.<!--/v065--> Il file riparte da capo quando supera 1 MB, quindi contiene sempre le ultime ore.

### Come segnalare il problema

1. **Riproduci il problema**: fai di nuovo quello che non funziona, così finisce nel registro.
2. Passa il mouse sul **pallino** in alto: il suggerimento mostra l'ultimo messaggio del collegamento. Annotalo.
3. **Chiudi CWKey**, così il registro è completo.
4. Apri una segnalazione su <https://github.com/IZ0JNY/HF-Sun-SDR/issues> e **allega cwkey-log.txt**, oppure mandalo direttamente a IZ0JNY.
5. Scrivi anche: **radio** (per esempio SunSDR2 DX, FLEX-8600), **sistema operativo** (Windows 11, macOS…), **versione di CWKey** (la vedi in ©) e **cosa hai fatto** prima del problema.

**Sul Mac**, se CWKey si chiude appena lo apri, macOS mostra una finestra con il pulsante **Segnala…** (Report…): copia il testo che compare e mandalo insieme al registro, è utile quanto il registro.

"""
    i=s.index("## 24. Offrimi un caffè"); s=s[:i]+report+s[i:]
    # settings
    s=rep(s,"- **Intensità**, **Bianco dei segnali forti** e **Zoom interfaccia**: regolano la cascata e la dimensione di testi e pulsanti. Lo zoom è utile sugli schermi grandi ad alta risoluzione.",
      "- **Intensità**, **Bianco dei segnali forti** e **Zoom interfaccia**: regolano la cascata e la dimensione di tutta la finestra (capitolo 8).\n<!--v065-->- **Aspetto del testo** (dalla 0.6.5): carattere, dimensioni di decodifica, skimmer e tasti macro, colore del testo (capitolo 8).\n<!--/v065-->")
    s=rep(s,"- **Skimmer**: la larghezza di banda del flusso IQ (48, 96 o 192 kHz) e quanti segnali decodificare con DeepCW. Più banda e più segnali chiedono più CPU.",
      "- **Skimmer**: la larghezza di banda del flusso IQ (48, 96 o 192 kHz) e quanti segnali decodificare con DeepCW. Più banda e più segnali chiedono più CPU.<!--v065--> Dalla 0.6.5 qui scegli anche i colori degli spot e dei due 599 sul panorama della radio (capitolo 8).<!--/v065-->")
    s=rep(s,"- **Aggiornamenti**: controllo delle nuove versioni all'avvio e poi ogni 2 ore.",
      "- **Aggiornamenti**: controllo delle nuove versioni all'avvio e poi ogni 2 ore.\n<!--v065-->- **Registro per lo sviluppatore**: il tasto **Apri la cartella del registro** apre la cartella con cwkey-log.txt (capitolo 23).\n<!--/v065-->")
    s=rep(s,"- **Zoom interfaccia** (⚙, oppure Ctrl + «+», Ctrl + «−», Ctrl + 0): ingrandisce o rimpicciolisce tutto, utile sugli schermi 4K.",
      "- **Zoom interfaccia**: ingrandisce o rimpicciolisce tutto, utile sugli schermi 4K. Come si fa è spiegato passo per passo nel capitolo 8.")
    s=rep(s,"| Ctrl + «+» / «−» / 0 | zoom dell'interfaccia |","| tieni Ctrl e premi + | ingrandisce tutto |\n| tieni Ctrl e premi − | rimpicciolisce tutto |\n| tieni Ctrl e premi 0 | grandezza normale |")
    s=rep(s,"CWKey scrive tutto quello che succede con la radio (radio trovata, slice seguita, flussi audio e IQ, pacchetti ricevuti, errori) nel file **Documenti › CWKey › cwkey-log.txt**. Se qualcosa non va, è il file da mandare con la segnalazione.",
      "CWKey scrive tutto quello che succede con la radio (radio trovata, slice seguita, flussi audio e IQ, pacchetti ricevuti, errori) nel file **Documenti › CWKey › cwkey-log.txt**. Se qualcosa non va, è il file da mandare con la segnalazione: come fare è spiegato nel capitolo 23.")
    s=rep(s,"In ⚙ scegli, separatamente per i nominativi e per i 599,","<!--v065-->I colori degli spot si cambiano in ⚙ › Skimmer (capitolo 8). <!--/v065-->In ⚙ scegli, separatamente per i nominativi e per i 599,")
else:
    s=rep(s,"7. The Decode screen: every button\n","7. The Decode screen: every button\n8. **How to make the text bigger and change colours**\n")
    s=rep(s,"22. Troubleshooting\n","22. Troubleshooting\n23. Reporting a problem and sending the log\n")
    s=table_shift(s,"| No. | Button or area | What it does |")
    s=rep(s,"| No. | Button or area | What it does |\n|---|---|---|\n","| No. | Button or area | What it does |\n|---|---|---|\n| 1 | **Disconnect / Connect** | Closes or reopens the link to the radio without closing CWKey. While disconnected the status line says \"Radio disconnected (Connect button)\". <!--v065-->(from 0.6.5)<!--/v065--> |\n")
    newch=r"""## 8. How to make the text bigger and change colours

### Make everything bigger (interface zoom)

Zoom makes the **whole** CWKey window bigger or smaller: text, waterfall, buttons.

- **To make everything bigger**: hold down the **Ctrl** key and press the **+** (plus) key.
- **To make it smaller**: hold down **Ctrl** and press the **−** (minus) key.
- **To go back to normal size**: hold down **Ctrl** and press **0** (zero).
- The **+** and **−** keys on the numeric keypad work too. <!--v065-->On a Mac, from 0.6.5, you can also use the **Cmd (⌘)** key instead of Ctrl.<!--/v065-->
- Or: open **⚙**, under **Interface zoom** choose **125 %**, **150 %**, **200 %**… (or **Automatic**) and press **Save** at the bottom.

<!--v065-->
### Only bigger text, another font or another colour (from 0.6.5)

To make **only the text** bigger without enlarging everything else, open **⚙ › Text appearance**:

| Setting | What it changes | Values |
|---|---|---|
| **Font** | the font of the decoded text, the skimmer list and the macro buttons | **Default (monospace)** or any font installed on the PC |
| **Decode size** | size of the decoded text | 8 to 48 (default 15) |
| **Skimmer size** | size of the skimmer list text | 8 to 36 (default 12) |
| **Macro button size** | size of the labels on F1–F8 | 8 to 28 (default 11) |
| **Text colour** | colour of the decoded text and the skimmer list | white, green, yellow, amber and more |

Press **Save**: the change applies at once. Orange database callsigns stay orange, so you can always spot them.

![Bigger decoded text in amber](manual/en/look-big.png)

### Spot colours on the radio's panorama

In **⚙ › Skimmer** choose the colours of the callsigns CWKey draws on the ExpertSDR3 or SmartSDR panorama (chapter 13):

- **Spot colour on ExpertSDR3/SmartSDR**: decoded callsigns (green by default);
- **Last 599 colour** (red by default) and **Previous 599 colour** (orange by default).

The font and size of those labels are decided by ExpertSDR3 or SmartSDR: TCI and the Flex API do not allow changing them.
<!--/v065-->

"""
    i=s.index("## 9. The waterfall"); s=s[:i]+newch+s[i:]
    report=r"""## 23. Reporting a problem and sending the log

If something does not work, the quickest way to get it fixed is to send the developer CWKey's **log**: a text file where CWKey writes everything that happens with the radio (connection, slice, audio and IQ streams, errors).

### Where the log is

| System | Folder | File |
|---|---|---|
| Windows | `C:\Users\<name>\Documents\CWKey` (Documents › CWKey) | **cwkey-log.txt** |
| macOS | `~/Documents/CWKey` (Documents › CWKey) | **cwkey-log.txt** |
| Linux | `~/Documents/CWKey` (or your home folder if there is no Documents folder) | **cwkey-log.txt** |

<!--v065-->From 0.6.5 you do not need to look for it: in **⚙** press **Open the log folder** and the folder opens by itself.<!--/v065--> The file starts over once it passes 1 MB, so it always holds the latest hours.

### How to report the problem

1. **Reproduce the problem**: do again what does not work, so it ends up in the log.
2. Hover over the **dot** at the top: the tooltip shows the latest connection message. Note it down.
3. **Close CWKey**, so the log is complete.
4. Open an issue at <https://github.com/IZ0JNY/HF-Sun-SDR/issues> and **attach cwkey-log.txt**, or send it straight to IZ0JNY.
5. Also write: **radio** (for example SunSDR2 DX, FLEX-8600), **operating system** (Windows 11, macOS…), **CWKey version** (shown under ©) and **what you did** before the problem.

**On a Mac**, if CWKey closes as soon as you open it, macOS shows a window with a **Report…** button: copy the text that appears and send it with the log, it is as useful as the log.

"""
    i=s.index("## 24. Buy me a coffee"); s=s[:i]+report+s[i:]
    s=rep(s,"- **Intensity**, **White of strong signals** and **Interface zoom**: adjust the waterfall and the size of text and buttons. Zoom helps on large high-resolution screens.",
      "- **Intensity**, **White of strong signals** and **Interface zoom**: adjust the waterfall and the size of the whole window (chapter 8).\n<!--v065-->- **Text appearance** (from 0.6.5): font, decode, skimmer and macro button sizes, text colour (chapter 8).\n<!--/v065-->")
    s=rep(s,"- **Skimmer**: the IQ stream bandwidth (48, 96 or 192 kHz) and how many signals to decode with DeepCW. More bandwidth and more signals need more CPU.",
      "- **Skimmer**: the IQ stream bandwidth (48, 96 or 192 kHz) and how many signals to decode with DeepCW. More bandwidth and more signals need more CPU.<!--v065--> From 0.6.5 this is also where you choose the colours of spots and of the two 599s on the radio's panorama (chapter 8).<!--/v065-->")
    s=rep(s,"- **Updates**: checks for new versions at startup and then every 2 hours.",
      "- **Updates**: checks for new versions at startup and then every 2 hours.\n<!--v065-->- **Log for the developer**: the **Open the log folder** button opens the folder with cwkey-log.txt (chapter 23).\n<!--/v065-->")
    s=rep(s,"- **Interface zoom** (⚙, or Ctrl + \"+\", Ctrl + \"−\", Ctrl + 0): makes everything bigger or smaller, handy on 4K screens.",
      "- **Interface zoom**: makes everything bigger or smaller, handy on 4K screens. Chapter 8 explains it step by step.")
    s=rep(s,"| Ctrl + \"+\" / \"−\" / 0 | interface zoom |","| hold Ctrl and press + | everything bigger |\n| hold Ctrl and press − | everything smaller |\n| hold Ctrl and press 0 | normal size |")
    s=rep(s,"to **Documents › CWKey › cwkey-log.txt**. If something goes wrong, that is the file to send with your report.",
      "to **Documents › CWKey › cwkey-log.txt**. If something goes wrong, that is the file to send with your report: chapter 23 explains how.")
    s=rep(s,"In ⚙ choose, separately for callsigns and for 599s,","<!--v065-->Spot colours are changed in ⚙ › Skimmer (chapter 8). <!--/v065-->In ⚙ choose, separately for callsigns and for 599s,")
open(p,'w').write(s)
