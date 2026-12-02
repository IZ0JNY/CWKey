**SunKeyMB1** è SunKey per il PC interno dell'**Expert Electronics MB1**: tutto quello che fa SunKey (decodifica DeepCW, skimmer, macro, 599, spot, log) più una **porta CAT Kenwood** su una delle COM del retro dell'MB1, per pilotare un amplificatore (per esempio SPE Expert 1K / 1.5K).

### Novità della 0.6.4
- Allineata a **CWKey 0.6.4**: stessa decodifica DeepCW, skimmer, macro, 599 e spot di CWKey, con il manuale di CWKey (CWKey-Manuale.pdf / CWKey-Manual.pdf).
- La larghezza di banda dello skimmer e il nominativo cambiati in ⚙ valgono subito.
- Registro del collegamento in Documenti › SunKeyMB1 › sunkeymb1-log.txt: è il file da mandare se qualcosa non va.

### Porta CAT Kenwood (⚙ Impostazioni › CAT Kenwood su porta COM)
- Porta COM1…COM4 (predefinita COM1) e velocità 1200…115200 baud (predefinita 4800), 8N1 senza controllo di flusso.
- Emula una radio Kenwood (TS-2000, TS-480, TS-590S o TS-590SG): risponde a FA, FB, IF, MD, ID, TX/RX, FT/FR, AI, KS, KY, SM, PS.
- La frequenza arriva da ExpertSDR3 via TCI. Con «Invio automatico» SunKeyMB1 manda IF; da solo a ogni cambio di frequenza, modo o banda, per gli apparati che ascoltano senza chiedere.
- Sull'amplificatore: CAT = KENWOOD e la stessa velocità.

SunKeyMB1 ha impostazioni e cartella in Documenti proprie (SunKeyMB1), quindi può stare sullo stesso PC di SunKey. Il database nominativi (SCP) è incluso nel programma.

Credits: IZ0JNY, IC8TEM (IP-TRX-CTRL); decodifica DeepCW di e04. Licenza GPL-3.0.
