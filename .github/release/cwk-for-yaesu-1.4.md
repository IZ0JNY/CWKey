## CWK for Yaesu 1.4

**English**

The Yaesu member of the CWK PRO 1.4 family: the same **enhanced engine** for weak signals and the **Trust** filter, for Yaesu radios over USB CAT.

| Radio | Installer | Without installing |
|---|---|---|
| Yaesu FTDX10, FTDX101D, FTDX101MP, FT-710 (USB, CAT) | **CWK-Yaesu-Setup.exe** | CWK-Yaesu.zip |

Windows 10 and 11 (64-bit) only. CWKey 1.2 settings, macros and log are kept.

**New in the Yaesu edition**
- **CQ automatic on F1:** the small ↻ in the F1 key (or Ctrl + F1) repeats your CQ with a listening pause. A green bar shows the call count and the time left. Esc, typing, another macro, tuning or logging stops it; if someone answers, it stops and the callsign goes into the box. Pause, maximum calls and maximum minutes are set under ⚙ › Macros. Idea: Rien PA7RA.
- **Port search you can see:** while CWK looks for the radio, the status line shows the port and speed it is trying.
- **The port is remembered:** once the radio answers, port and speed are saved, so the next start sends no more "ID;" to other devices. If that port is gone, CWK searches again by itself. Choose "Automatic" to search again (for example with another radio).
- **Your radio by name:** CWK shows the model it detected (FTDX101MP, FT-710 …) instead of a fixed "FTDX10".
- **Your own callsign** (even when decoded with one wrong character) is never taken as an answer or shown as a waterfall label.

**Setup:** one USB cable (Silicon Labs "CP210x" driver). The radio menu "CAT RATE" must match ⚙ › Radio (38400 unless you change it). CW macros are sent by the radio keyer: keep break-in on. The radio sends only audio to the PC, so CWK decodes the stations inside the radio filter (no full-band skimmer). Manual: see CWK PRO 1.4 (https://github.com/IZ0JNY/CWKey/releases/tag/v1.4).

Yaesu edition by Daniel DA6NEL, based on CWK PRO 1.4 by Ivan IZ0JNY and Yasu JI0VIF.

---

**Italiano**

Il membro Yaesu della famiglia CWK PRO 1.4: lo stesso **motore potenziato** per i segnali deboli e il filtro **Trust**, per le radio Yaesu via CAT USB.

| Radio | Installer | Senza installare |
|---|---|---|
| Yaesu FTDX10, FTDX101D, FTDX101MP, FT-710 (USB, CAT) | **CWK-Yaesu-Setup.exe** | CWK-Yaesu.zip |

Solo per Windows 10 e 11 (64 bit). Impostazioni, macro e log di CWKey 1.2 restano.

**Novità della Yaesu edition**
- **CQ automatico su F1:** il piccolo ↻ nel tasto F1 (o Ctrl + F1) ripete il CQ con una pausa d'ascolto. Una riga verde mostra le chiamate e il tempo rimasto. Esc, testo, un'altra macro, la sintonia o il log lo fermano; se qualcuno risponde si ferma e il nominativo va nella casella. Pausa, chiamate e minuti massimi in ⚙ › Macro. Idea: Rien PA7RA.
- **La ricerca della porta si vede:** mentre CWK cerca la radio, la riga di stato mostra porta e velocità che sta provando.
- **La porta resta salvata:** quando la radio risponde, porta e velocità restano salvate e al prossimo avvio non si manda più «ID;» ad altri apparecchi. Se la porta non c'è più, CWK cerca di nuovo da solo. «Automatica» per cercare di nuovo (per esempio con un'altra radio).
- **La radio con il suo nome:** CWK mostra il modello trovato (FTDX101MP, FT-710 …) invece di «FTDX10».
- **Il proprio nominativo** (anche letto con un carattere sbagliato) non conta mai come risposta né come etichetta nel waterfall.

**Collegamento:** un solo cavo USB (driver «CP210x» di Silicon Labs). Il menu della radio «CAT RATE» deve essere uguale a ⚙ › Radio (38400 se non la cambi). Le macro CW partono dal keyer della radio: tieni acceso il break-in. La radio manda al PC solo l'audio: CWK decodifica le stazioni dentro il filtro della radio (niente skimmer di banda). Manuale: vedi CWK PRO 1.4 (https://github.com/IZ0JNY/CWKey/releases/tag/v1.4).

Yaesu edition di Daniel DA6NEL, sulla base di CWK PRO 1.4 di Ivan IZ0JNY e Yasu JI0VIF.

---

**Deutsch**

Das Yaesu-Mitglied der CWK-PRO-1.4-Familie: derselbe **verbesserte Decoder** für schwache Signale und der **Trust**-Filter, für Yaesu-Geräte über USB-CAT (FTDX10, FTDX101D, FTDX101MP, FT-710). Neu: CQ-Automatik auf F1 (↻ oder Strg + F1), sichtbare Portsuche, gemerkter CAT-Port, erkanntes Modell statt „FTDX10“, eigenes Rufzeichen wird nicht als Antwort gewertet. Einrichtung: ein USB-Kabel, „CAT RATE“ am Gerät wie unter ⚙ › Funkgerät, Break-in an.
