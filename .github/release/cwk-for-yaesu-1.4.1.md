## CWK for Yaesu 1.4.1

**English**

CWK for Yaesu now also drives the **Yaesu FT-991A**, with the CAT control from the CWKey FT-991A Edition (DA6NEL). Everything from 1.4 stays the same for the FTDX10, FTDX101 and FT-710.

| Radio | Installer | Without installing |
|---|---|---|
| Yaesu FTDX10, FTDX101D, FTDX101MP, FT-710 (USB, CAT) | **CWK-Yaesu-Setup.exe** | CWK-Yaesu.zip |
| Yaesu FT-991A (USB CAT or Hamlib rigctld) | **CWK-Yaesu-Setup.exe** | CWK-Yaesu.zip |

Windows 10 and 11 (64-bit) only. Settings, macros and log are kept.

**New in 1.4.1: Yaesu FT-991A**
- **Choose it under ⚙ › Radio:** "Yaesu FT-991A (CAT / rigctld)".
- **Two ways to connect:** direct CAT on the "Enhanced COM Port" (Automatic finds it), or **Hamlib rigctld**, so the radio can be shared with WSJT-X, the logger and other programs.
- **Commands made for the FT-991A:** split with FT3/FT2, a running keyer memory is stopped safely (Esc switches break-in off and on), break-in is switched on by itself.
- **Four ways to send CW:** the radio keyer (TEXT memory, or send_morse with rigctld), DTR or RTS on the "Standard COM Port", or CW as an audio tone in DATA mode.
- **Skimmer on the receive audio:** the FT-991A has no I/Q output, so the skimmer works on the "USB Audio CODEC" audio, as wide as the radio filter (max. 3 kHz; tip: CW width 3000 Hz).
- **Automatic CW mode:** on connecting and before sending, the radio can be set to CW-U or CW-L.

**FT-991A setup:** one USB cable (Silicon Labs "CP210x" driver). Menu 031 CAT RATE = the speed under ⚙ › Radio (38400). Radio keyer: set the used memory to TEXT in menu 017–021. With rigctld: start it first, e.g. `rigctld -m 1035 -r COM5 -s 38400`.

FT-991A control by Daniel DA6NEL, taken from the CWKey FT-991A Edition. Based on CWK PRO 1.4 by Ivan IZ0JNY and Yasu JI0VIF.

---

**Italiano**

CWK for Yaesu ora gestisce anche lo **Yaesu FT-991A**, con il controllo CAT della CWKey FT-991A Edition (DA6NEL). Per FTDX10, FTDX101 e FT-710 resta tutto come nella 1.4.

| Radio | Installer | Senza installare |
|---|---|---|
| Yaesu FTDX10, FTDX101D, FTDX101MP, FT-710 (USB, CAT) | **CWK-Yaesu-Setup.exe** | CWK-Yaesu.zip |
| Yaesu FT-991A (CAT USB o Hamlib rigctld) | **CWK-Yaesu-Setup.exe** | CWK-Yaesu.zip |

Solo per Windows 10 e 11 (64 bit). Impostazioni, macro e log restano.

**Novità della 1.4.1: Yaesu FT-991A**
- **Si sceglie in ⚙ › Radio:** «Yaesu FT-991A (CAT / rigctld)».
- **Due collegamenti:** CAT diretto sulla «Enhanced COM Port» (Automatica la trova da sola) oppure **Hamlib rigctld**, per condividere la radio con WSJT-X, il log e altri programmi.
- **Comandi fatti per il FT-991A:** split con FT3/FT2, una memoria del keyer in corso si ferma in modo sicuro (Esc spegne e riaccende il break-in), il break-in si accende da solo.
- **Quattro modi per il CW:** keyer della radio (memoria TEXT, o send_morse con rigctld), DTR o RTS sulla «Standard COM Port», oppure CW come tono audio in DATA.
- **Skimmer sull'audio di ricezione:** il FT-991A non ha uscita I/Q, quindi lo skimmer lavora sull'audio del «USB Audio CODEC», largo come il filtro della radio (max 3 kHz; consiglio: larghezza CW 3000 Hz).
- **Modo CW automatico:** alla connessione e prima di trasmettere la radio può passare in CW-U o CW-L.

**Collegamento del FT-991A:** un solo cavo USB (driver «CP210x» di Silicon Labs). Menu 031 CAT RATE = la velocità in ⚙ › Radio (38400). Keyer della radio: la memoria usata su TEXT nei menu 017–021. Con rigctld: avvialo prima, per esempio `rigctld -m 1035 -r COM5 -s 38400`.

Controllo del FT-991A di Daniel DA6NEL, dalla CWKey FT-991A Edition. Sulla base di CWK PRO 1.4 di Ivan IZ0JNY e Yasu JI0VIF.

---

**Deutsch**

CWK for Yaesu steuert jetzt auch das **Yaesu FT-991A**, mit der CAT-Steuerung aus der CWKey FT-991A Edition (DA6NEL). Für FTDX10, FTDX101 und FT-710 bleibt alles wie in 1.4.

- **Auswahl unter ⚙ › Funkgerät:** „Yaesu FT-991A (CAT / rigctld)“.
- **Zwei Verbindungsarten:** CAT direkt über den „Enhanced COM Port“ (Automatisch findet ihn) oder **Hamlib rigctld**, damit sich WSJT-X, Logprogramm und CWK das Gerät teilen.
- **Befehle für das FT-991A:** Split über FT3/FT2, ein laufender Keyer-Speicher wird sicher gestoppt (Esc schaltet Break-in kurz aus und wieder ein), Break-in wird automatisch eingeschaltet.
- **CW auf vier Wegen:** Keyer des Geräts (TEXT-Speicher bzw. send_morse bei rigctld), DTR oder RTS am „Standard COM Port“ oder als Ton über die Soundkarte (DATA).
- **Skimmer auf dem Empfangsaudio:** das FT-991A hat keinen I/Q-Ausgang; der Skimmer arbeitet auf dem Audio des „USB Audio CODEC“, so breit wie das Filter (max. 3 kHz; Tipp: CW-Bandbreite 3000 Hz).
- **Einrichtung:** ein USB-Kabel, Menü 031 CAT RATE wie unter ⚙ › Funkgerät (38400), benutzten Keyer-Speicher in Menü 017–021 auf TEXT. Mit rigctld: vorher starten, z. B. `rigctld -m 1035 -r COM5 -s 38400`.
