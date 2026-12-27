# Prova del CQ automatico (CWK for IC-705/905/9700) senza radio

`radio.py` è una radio Icom finta: CI-V su pty, stato TX vero (tempi Morse, BK-IN semi/full), audio con sidetone e una stazione che risponde al CQ.
`bin/arecord` porta quell'audio al programma. Serve `python3` con numpy, `xvfb` e UiShot compilato:

    dotnet build -c Release tools/UiShot -p:Edition=IC705 -o tools/UiShot/bin-ic705/Release/net8.0
    CALLWPM=16 CALLS=K0LB,IU3NAP bash tools/cqsim/go.sh prova1 risposte   # ogni nominativo deve fermare il CQ ed essere giusto
    bash tools/cqsim/go.sh prova2 regole                                  # limiti, Esc, testo, sintonia, F1, tasto a mano, foto

Con `NET=1 CWK_NET=1` la stessa radio finta è in rete (`net.py`, utente ivan, password segreta) invece che su USB; `NET=1 python3 radio.py cartella` va anche su Windows.

Altre variabili: ADDR/RADIO/FREQ (A2 ic9700, AC ic905), BKIN (1 semi, 2 full), NOTX=1 (la radio non trasmette), SEED, SNR, DELAY, LNG.
Risultati in `/tmp/cqsim/<nome>/`.
