# SunKeyMB1 — User Manual

**CW decoder, skimmer and keyer for the Expert Electronics MB1 (ExpertSDR3, TCI), with Kenwood CAT for the amplifier**

Version 0.6.5 · CWKey edition for the MB1, Windows only · Developed by IZ0JNY with IC8TEM · DeepCW decoding by e04 · GNU GPL 3.0 licence · <https://github.com/IZ0JNY/HF-Sun-SDR>

![SunKeyMB1 decoding](manual/mb1/en/decode.png)

<div class="toc" markdown="1">

**Contents**

1. What SunKeyMB1 is
2. How it connects: the diagram
3. Installation
4. First setup
5. Kenwood CAT on a COM port: the amplifier
6. The settings (⚙) one by one
7. The Decode screen: every button
8. **How to make the text bigger and change colours**
9. The waterfall
10. The callsign: double click, orange click, box
11. The skimmer: every button
12. Pile-ups and split: XIT and the 599 arrows
13. Spots on the ExpertSDR3 panorama
14. Transmitting and macros
15. A complete QSO, step by step
16. Log4OM: callsign and Log QSO
17. DX cluster on the waterfall
18. Callsign database (SCP) and cty.dat
19. Transparent window over the radio program
20. Updates and credits
21. Keyboard shortcuts
22. Troubleshooting
23. Reporting a problem and sending the log
24. Buy me a coffee

</div>

<div class="pb"></div>

## 1. What SunKeyMB1 is

SunKeyMB1 is the **CWKey** edition for the **Expert Electronics MB1**: it runs on the MB1's internal PC (Windows), next to **ExpertSDR3**, and talks to the radio through **TCI**. It also works with **SunSDR** and the other radios run by ExpertSDR3. Compared with SunKeyMB1 it adds a **Kenwood CAT port** on one of the serial COM ports at the back of the MB1, to drive an **amplifier** (for example SPE Expert 1K or 1.5K): see chapter 5.

To receive and transmit you need no audio cables or virtual sound cards. In one small window, which can sit transparent over the radio panorama, you get:

- **decoding** of the signal you are listening to, with the **DeepCW** neural network or a classic decoder;
- a **horizontal waterfall** with the letters under the marks and the callsigns next to the signals;
- the **skimmer**, which decodes every CW signal in the visible band at the same time;
- the **keyer** with 16 macros, a line for typing by hand, and **XIT** for pile-ups;
- **spots** of callsigns and "599"s right on the ExpertSDR3 panorama;
- **Log QSO** to Log4OM (the way JTDX does it) and to an ADIF file.

SunKeyMB1 **never changes your receiver** on its own: it reads the pitch from the radio and the decoder follows the station by itself. The radio only moves when you ask for it (click on the waterfall or the skimmer, XIT, AFC).

### How DeepCW decodes

![How DeepCW works](manual/mb1/en/ill-deepcw.png)

DeepCW (by e04) does not time dots and dashes like classic decoders: it turns the audio into a picture (a spectrogram) and a neural network "reads" it. That is why it makes far fewer mistakes with noise, QSB, irregular hand keying and nearby stations. The price is a delay of about **2 seconds**: the latest letters show up grey first and turn white once they are certain. If you prefer an instant response, switch to the **classic** engine in ⚙.

## 2. How it connects: the diagram

SunKeyMB1 and ExpertSDR3 run on the same PC, the MB1's internal one. The amplifier, if any, connects with a serial cable to a COM port at the back (chapter 5).

![Connections](manual/mb1/en/ill-schema.png)

- **ExpertSDR3 ↔ SunKeyMB1 (TCI, port 40001)**: the only link you really need. It brings receive audio, the IQ stream for the skimmer, frequency, mode and pitch. In the other direction SunKeyMB1 sends the CW to transmit, the split (XIT) and the spots to draw on the panorama.
- **SunKeyMB1 → Log4OM (UDP 2237)**: optional. Sends the callsign you are working and the logged QSOs, with the same protocol as WSJT-X and JTDX.
- **Log4OM → SunKeyMB1 (telnet 7373)**: optional. DX cluster spots show up on the waterfall.
- **SunKeyMB1 → other programs (telnet localhost:7300)**: optional. SunKeyMB1 acts as a small DX cluster with the stations found by the skimmer.
- **sunkeymb1.adi**: every logged QSO also goes into this file, in Documents › SunKeyMB1.

## 3. Installation

SunKeyMB1 is for **Windows 10 and 11 (64-bit)** and is meant for the MB1's internal PC, where ExpertSDR3 runs too. Download it from the project's **Releases** page, in the releases named **SunKeyMB1** (tags starting with `mb1-v`): <https://github.com/IZ0JNY/HF-Sun-SDR/releases>

There is a single file, **SunKeyMB1-Setup.exe**: the installer. It first asks for the language (Italian or English), which is also the program language. It creates the Start menu icon and, if you want, a desktop icon, and installs this manual too.

The program is not digitally signed, so Windows SmartScreen may say "Windows protected your PC". Choose **More info** and then **Run anyway**.

The callsign database (SCP.DB) and the prefix list (cty.dat) are already inside the program: nothing else to download.

**SunKeyMB1 and CWKey can live on the same PC**: settings, macros and logs are separate (SunKeyMB1 uses Documents › SunKeyMB1). If you had an earlier SunKeyMB1, the installer updates it and everything is as before.

## 4. First setup

Do these steps once, the first time you use SunKeyMB1. They take about five minutes.

### Step 1 — Turn on TCI in ExpertSDR3

1. In ExpertSDR3 open **Options › TCI**.
2. Enable the TCI server (**Enable**). The default port is **40001**: leave it.
3. If SunKeyMB1 will run on another computer, TCI must accept network connections: note the IP address of the ExpertSDR3 PC (for example `192.168.1.20`).

### Step 2 — Put the radio in CW

Choose **CW** mode (CWU or CWL) and a normal CW filter. SunKeyMB1 reads frequency, mode and **pitch** by itself; the pitch comes from the centre of the ExpertSDR3 receive filter.

### Step 3 — Start SunKeyMB1 and check the dot

At first start SunKeyMB1 connects by itself to `127.0.0.1:40001`, that is ExpertSDR3 on the same PC. Look at the **dot** at the top left:

| Dot | Meaning | What to do |
|---|---|---|
| **green** | radio connected and in CW | nothing, all good |
| **orange** | connected but not in CW (or still waiting for the state) | put the radio in CW |
| **red** | you are transmitting | — |
| **grey** | not connected | check TCI and, with two PCs, IP address and firewall |

If ExpertSDR3 is on another PC, open **⚙**, enter the IP address from step 1 under **TCI connection**, then **Save**.

### Step 4 — Enter your details

Open **⚙** (top right) and fill in the **Operator** section: your **callsign**, **name**, **report** (usually 599) and the **serial number** for contests. Macros use them in place of `{MYCALL}`, `{NAME}`, `{RST}` and `{NR}`. Press **Save**.

### Step 5 — Try decoding

Tune a CW station and put it on the **blue line** of the waterfall: with the ExpertSDR3 knob or with **one click on the trace** in the SunKeyMB1 waterfall. After a couple of seconds the text appears below. At the top you see the speed (WPM), the dash/dot ratio and the signal-to-noise ratio.

### Step 6 — Try transmitting (carefully)

Use low power or a dummy load. Type `TEST` in the bottom line and press **Enter**: the radio goes into transmit and the text scrolls in orange as it goes out. **Esc** or **Stop** stop it at once. If the amplifier or antenna relay switches late, raise **PTT → CW delay** in ⚙ (30 ms by default).

### Step 7 — (optional) Log4OM and DX cluster

If you use Log4OM, follow chapter 16 for the callsign and Log QSO and chapter 17 for cluster spots. Without Log4OM, your QSOs are still saved in `Documents\SunKeyMB1\sunkeymb1.adi`.

### Step 8 — Arrange the window

Resize the window and put it over the ExpertSDR3 panorama. **◐** sets the background transparency and **📌** keeps it always on top (chapter 19). Position and size are remembered.

## 5. Kenwood CAT on a COM port: the amplifier

SunKeyMB1 has one thing more than CWKey: a **CAT port** that emulates a **Kenwood** radio on one of the serial **COM** ports at the back of the MB1. It is for devices that read the radio frequency and mode from a serial cable, above all **amplifiers** such as the **SPE Expert 1K or 1.5K**, which then change band by themselves when you change band in ExpertSDR3. The frequency comes from ExpertSDR3 over TCI and SunKeyMB1 passes it to the COM port: no other program is needed.

![The CAT section in the SunKeyMB1 settings](manual/mb1/en/cat.png)

### Step 1 — The cable

Connect a **serial cable** from a **COM** port at the back of the MB1 to the amplifier's **CAT** socket. To find the port number in Windows: right click **Start › Device Manager › Ports (COM & LPT)**.

### Step 2 — The settings in SunKeyMB1

Open **⚙**: right below the TCI connection there is the **Kenwood CAT on COM port (amplifier)** section, found only in SunKeyMB1.

| Setting | What it does | Default |
|---|---|---|
| **CAT port** | tick **on (emulates a Kenwood radio)** to open the port | off |
| **COM port** | the cable's port: COM1…COM4 and any others found on the PC | COM1 |
| **Speed (baud)** | 1200 to 115200; always 8 bits, no parity, 1 stop bit (8N1), no flow control | 4800 |
| **Emulated radio** | TS-2000 (ID019), TS-480 (ID020), TS-590S (ID021) or TS-590SG (ID023): pick the one the device expects | TS-2000 |
| **Automatic send** | sends the frequency (`IF;` command) on every frequency, mode or band change, for devices that listen without asking | on |

Press **Save**: the port opens straight away.

### Step 3 — The amplifier

In the amplifier's setup menu, for the CAT port you connected, choose **KENWOOD** and the **same speed** set in SunKeyMB1 (for example 4800). Then change band in ExpertSDR3: the amplifier should follow.

### What the CAT port understands

SunKeyMB1 answers the most common Kenwood commands, both to read and to control the radio: **FA** and **FB** (VFO A and B frequency), **IF** (full status), **MD** (mode), **ID** (model), **TX**/**RX** (transmit and receive), **FT**/**FR** (transmit and receive VFO), **AI** (auto information), **KS** (CW speed), **KY** (CW text to send), **SM** (S-meter) and **PS** (power).

### If it does not work

- **The amplifier does not change band**: check that the CAT port is on in SunKeyMB1 and that COM port and speed match the amplifier, set to KENWOOD. The dot at the top must be green: without TCI no frequency comes in.
- **The port does not open**: another program is using it (for example other CAT software): close it, or pick another COM.
- **The COM number is not in the list**: check in Device Manager that Windows sees it; a USB-serial adapter shows up with its number once plugged in.

## 6. The settings (⚙) one by one

The **⚙** button at the top right opens the settings. The window scrolls: here it is split into four parts. Changes apply after **Save**.

![Settings, part one](manual/mb1/en/settings-1.png)

- **Lingua / Language**: Italian, English or automatic, which means the installer's choice or, without one, the system language. It applies from the next start.
- **Radio › Radio type**: leave **SunSDR (ExpertSDR3, TCI)**, which is the MB1's.
- **Kenwood CAT on COM port (amplifier)**: only in SunKeyMB1, see chapter 5.
- **TCI connection**: ExpertSDR3 address and port. `127.0.0.1` on the same PC, otherwise the IP of the radio PC. **Receiver** picks TRX 0 or 1 (the first or second ExpertSDR3 receiver).
- **Operator**: callsign, name, report and serial number used by the macros.
- **PTT → CW delay**: the time between switching to transmit and the first CW element, to give amplifier and antenna relays time. 30 ms by default.
![Settings, part two](manual/mb1/en/settings-2.png)

- **Log QSO (Log4OM)**: UDP sending, format, address, port and ADIF file (chapter 16).

- **Decoder**:
    - **DeepCW** engine: neural network, far fewer mistakes with noise, QSB and nearby stations; the text arrives about 2 seconds late;
    - **classic** engine: instant, but less robust.
- **Pitch from the radio** and **Automatic lock**: leave them on. The first reads the pitch from ExpertSDR3, the second lets the decoder follow the station even when it is a few tens of Hz off.
- **Auto-centre (AFC)**: off by default. When on, SunKeyMB1 moves the VFO to keep the signal on the pitch.
- **Intensity**, **White of strong signals** and **Interface zoom**: adjust the waterfall and the size of the whole window (chapter 8).
![Settings, part three](manual/mb1/en/settings-3.png)

- **Text appearance** (from 0.6.5): font, decode, skimmer and macro button sizes, text colour (chapter 8).

![Settings, part four](manual/mb1/en/settings-4.png)

- **Skimmer**: the IQ stream bandwidth (48, 96 or 192 kHz) and how many signals to decode with DeepCW. More bandwidth and more signals need more CPU. From 0.6.5 this is also where you choose the colours of spots and of the two 599s on the radio's panorama (chapter 8).

- **Decoded callsigns** and **Last and previous 599**: where to show them, **on SunKeyMB1 only**, **on the radio program only** (ExpertSDR3) or **on both** (default: both). See chapter 13.
- **Spots to logging programs**: SunKeyMB1's small DX cluster on `telnet://localhost:7300` with the skimmer stations.
- **DX cluster**: address and port of the cluster to take spots from (default `127.0.0.1:7373`, chapter 17).
- **Frequency change**: clears the decode screen when you change frequency.
- **Updates**: checks for new versions at startup and then every 2 hours.
- **Log for the developer**: the **Open the log folder** button opens the folder with sunkeymb1-log.txt (chapter 23).

- **Callsign database**: the SCP.DB, MASTER.SCP or MASTER.DTA file to use (chapter 18). Empty = SunKeyMB1 uses its built-in one.

## 7. The Decode screen: every button

![Decode screen with numbers](manual/mb1/en/ann-decode.png)

| No. | Button or area | What it does |
|---|---|---|
| 1 | **Disconnect / Connect** | Closes or reopens the link to the radio without closing SunKeyMB1. While disconnected the status line says "Radio disconnected (Connect button)". (from 0.6.5) |
| 2 | **Dot, frequency and mode** | Connection state (green, orange, red, grey: see chapter 4) and VFO A frequency. **SPLIT** appears when split is on and **TX** while transmitting. |
| 3 | **XIT** | Small transmit split for pile-ups, up to ±50 Hz. Click: on/off. Wheel: ±10 Hz. Shift + wheel: ±1 Hz. Right click: change sign. Details in chapter 12. |
| 4 | **WPM, ratio, S/N** | Speed of the received station, dash/dot ratio (adapts from 2:1 to 4:1) and signal-to-noise in dB. |
| 5 | **Decode / Skimmer / Macro** | The three tabs. While the skimmer runs in the background its tab shows a dot (**Skimmer ●**). |
| 6 | **◐ 📌 © ⚙** | ◐ window transparency; 📌 always on top (blue = on); © credits and update check; ⚙ settings. When a new version is out, a green **⬆** button appears too. |
| 7 | **Waterfall** | The signal over time, from left (past) to right (now). The scale on the left is audio Hz. See chapter 9. |
| 8 | **Blue line (pitch)** | The audio frequency the decoder listens on. Click another trace: the radio brings it here. |
| 9 | **Letters under the marks** | Each letter appears under the marks that produced it: white when certain, grey while DeepCW is working on it. |
| 10 | **Callsigns on the right** | Decoded callsigns in green, DX cluster ones in cyan with ◆, at the height of their frequency. |
| 11 | **☀ (slider)** | How white strong signals get in the waterfall. Useful with very strong stations. |
| 12 | **Cluster · AFC · ● Rec · ✕ Clear** | Cluster: shows or hides cluster spots. AFC: VFO auto-centre. ● Rec: saves the last minute of audio to a WAV in Documents › SunKeyMB1. ✕ Clear (Ctrl + Del): empties the screen. |
| 13 | **Decoded text** | Callsigns found in the database turn **orange**: one click copies them into the Callsign box. Double click on a word: check against cty.dat (chapter 10). |
| 14 | **F1 … F8** | First macro bank. With Shift held down the buttons show the second bank (Shift + F1 … F8). |
| 15 | **Text line** | Type and press **Enter** to send what you typed. |
| 16 | **Callsign** | The callsign of the station you are working. It replaces `{CALL}` in macros and also goes to Log4OM. |
| 17 | **WPM** | Your transmit speed. Wheel or up/down arrows to change it. |
| 18 | **Log QSO · Stop** | Log QSO (Ctrl + Enter): opens the QSO window to log it. Stop (or Esc): stops transmitting at once. |

Below the text, drag the **grey edge** between waterfall and text to make the waterfall taller or shorter.

## 8. How to make the text bigger and change colours

### Make everything bigger (interface zoom)

Zoom makes the **whole** SunKeyMB1 window bigger or smaller: text, waterfall, buttons.

- **To make everything bigger**: hold down the **Ctrl** key and press the **+** (plus) key.
- **To make it smaller**: hold down **Ctrl** and press the **−** (minus) key.
- **To go back to normal size**: hold down **Ctrl** and press **0** (zero).
- The **+** and **−** keys on the numeric keypad work too. On a Mac, from 0.6.5, you can also use the **Cmd (⌘)** key instead of Ctrl.
- Or: open **⚙**, under **Interface zoom** choose **125 %**, **150 %**, **200 %**… (or **Automatic**) and press **Save** at the bottom.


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

![Bigger decoded text in amber](manual/mb1/en/look-big.png)

### Spot colours on the radio's panorama

In **⚙ › Skimmer** choose the colours of the callsigns SunKeyMB1 draws on the ExpertSDR3 panorama (chapter 13):

- **Spot colour on ExpertSDR3**: decoded callsigns (green by default);
- **Last 599 colour** (red by default) and **Previous 599 colour** (orange by default).

The font and size of those labels are decided by ExpertSDR3: TCI does not allow changing them.


## 9. The waterfall

![The waterfall explained](manual/mb1/en/ill-cascata.png)

The SunKeyMB1 waterfall is **horizontal**: time runs from left to right and audio frequency is vertical. That way the decoded letters sit right under the dots and dashes that produced them, and you see at once whether the decoder is following the right station.

- **Click a trace**: the radio moves to that signal and puts it on the pitch line.
- **Wheel**: scroll speed (the top right shows how many seconds the waterfall covers).
- **Ctrl + wheel**: intensity.
- **Shift + wheel**: how white strong signals get (same as the ☀ slider).
- Callsigns on the right: **green** for those decoded by SunKeyMB1, **cyan with ◆** for DX cluster ones.

## 10. The callsign: double click, orange click, box

The **Callsign** box at the bottom is the "centre" of the QSO: macros use it for `{CALL}`, Log QSO logs it, and Log4OM receives it at once and looks up the station. There are three ways to fill it.

### One click on an orange callsign

When a callsign found in the **database** (SCP) appears in the decoded text, it is shown in **orange**. **One click** is enough: that callsign, and only that one, goes into the box.

![Click on an orange callsign](manual/mb1/en/scp-click.png)

### Double click on any word

A double click checks the word against **cty.dat**, the DXCC prefix list also used by N1MM+, Log4OM and WSJT-X:

- if it is a **valid callsign**, it goes into the box and the country appears at the top with ✓;

![Valid callsign](manual/mb1/en/dclick-ok.png)

- if it is **not a callsign** (for example "CQ", "TEST", "5NN"), it is discarded and a **red** notice at the top says why.

![Word discarded](manual/mb1/en/dclick-no.png)

### By hand

Type straight into the box. The callsign still reaches Log4OM.

### Frequency change

When you turn the knob or change band, the decode screen clears by itself (moves of at least 300 Hz, once the knob stops). If you land on a signal the **skimmer** was already following, the screen restarts with the text the skimmer had decoded. Clicks on the waterfall do not clear the screen. Turn this off in ⚙ › Frequency change.

## 11. The skimmer: every button

The skimmer decodes **every** CW signal in the received band, using the IQ stream (48, 96 or 192 kHz), while you keep working.

![Skimmer with numbers](manual/mb1/en/ann-skimmer.png)

| No. | Button or area | What it does |
|---|---|---|
| 1 | **Status line** | How many stations it found, the bandwidth and how many signals it decodes with DeepCW. |
| 2 | **Skimmer on** | Turns the skimmer on and off. It stays on when you switch to Decode or Macro. |
| 3 | **Band strip** | Band spectrum with frequencies, VFOs and found callsigns (cluster ones in cyan). Click: listen on VFO A. Right click: transmit in split on VFO B. Wheel: zoom. |
| 4 | **Red (1) and orange (2) arrows** | Last and previous decoded "599/5NN": in pile-ups they show where the DX is listening (chapter 12). |
| 5 | **Dashed TX line** | Where you transmit when in split. |
| 6 | **▶ left of the rows** | Marks the rows with a 599 (red the last, orange the previous). |
| 7 | **Frequency** | Frequency of each signal. |
| 8 | **Callsign** | The recognised callsign, in yellow. With the SCP database the skimmer corrects callsigns that are off by a single dot or dash. |
| 9 | **WPM** | That station's speed. |
| 10 | **Text** | What the station is sending, updated continuously. |

**Double click on a row**: the radio moves to that signal and SunKeyMB1 switches to the Decode tab, with the text the skimmer had already decoded at the top. The skimmer keeps working in the background.

![From the skimmer to decoding](manual/mb1/en/from-skimmer.png)

## 12. Pile-ups and split: XIT and the 599 arrows

### XIT: split for a "tight" pile-up

![XIT as split on VFO B](manual/mb1/en/ill-xit.png)

When many stations call on the same frequency, moving 20–30 Hz is often enough to get through. SunKeyMB1's **XIT** does exactly that, and it is a **real split**: SunKeyMB1 puts **VFO B** a few Hz from VFO A and turns on ExpertSDR3 **SPLIT**. You keep listening on A; your call goes out on B. When you turn the knob, VFO B follows VFO A keeping the offset.

- **Click** on XIT: on/off.
- **Wheel**: ±10 Hz. **Shift + wheel**: ±1 Hz. Maximum ±50 Hz.
- **Right click**: change sign (+20 ↔ −20).

### The 599 arrows for a "wide" split

![How to read the 599 arrows](manual/mb1/en/ill-pileup.png)

In DX pile-ups working "UP", the DX listens to one station at a time on a different frequency. The skimmer also decodes the callers and recognises who sends "599" or "5NN": that is the station the DX **has just worked**, so that is where the DX is listening right now.

1. Open the **Skimmer** tab and watch the arrows: the **red (1)** is the last 599, the **orange (2)** the previous one.
2. If the arrows keep moving the same way, the DX is tuning up or down: get slightly ahead of it.
3. **Right click** on the strip where you want to be: VFO B goes there and you transmit in split.
4. Call with **F2** (your callsign) and watch the decoder: if the DX answers you, you will see your callsign in the text.

## 13. Spots on the ExpertSDR3 panorama

SunKeyMB1 can draw its results **right on the radio's panorama** as spots. You keep your eyes on the panorama and SunKeyMB1 can even stay small.

![SunKeyMB1 spots on ExpertSDR3 (simulated)](manual/mb1/en/ill-panorama.png)

- **Decoded callsigns** from the skimmer appear as **green** spots.
- The **last 599** appears as "599-CALL" in **red**, the **previous** one in **orange**.
- Clicking a spot in ExpertSDR3 tunes the radio to that station, as with any spot.

Spot colours are changed in ⚙ › Skimmer (chapter 8). In ⚙ choose, separately for callsigns and for 599s, whether to show them **on SunKeyMB1 only**, **on ExpertSDR3 only** or **on both** (both by default).

## 14. Transmitting and macros

At the bottom are the **F1–F8** macro buttons, the line for typing by hand, the **Callsign** box, the WPM speed, **Log QSO** and **Stop**.

- **Text line**: type and press **Enter** to send.
- **Speed**: wheel or up/down arrows on the WPM box.
- **Esc** or **Stop**: stop transmitting at once.
- **F1…F8**: first macro bank. **Shift + F1…F8**: second bank. Holding Shift, the buttons show the second bank's names.
- The sent text scrolls in **orange** under the received text, in step with what goes on the air. Right click the orange line to clear it.

### Default macros

| Key | Name | Text |
|---|---|---|
| F1 | CQ | `CQ CQ DE {MYCALL} {MYCALL} K` |
| F2 | (your callsign) | `{MYCALL}` |
| F3 | 599 | `599 TU` |
| F4 | 73 | `TU 73 \|SK\|` |
| F5 | Answer | `{CALL} DE {MYCALL} {MYCALL} K` |
| F6 | Report | `{CALL} DE {MYCALL} TNX FER CALL UR RST {RST} {RST} = OP {NAME} = HW? {CALL} DE {MYCALL} K` |
| F7 | AGN? | `AGN?` |
| F8 | QRZ? | `QRZ? DE {MYCALL} K` |
| Shift + F1 | TEST | `TEST {MYCALL} {MYCALL}` |
| Shift + F2 | Exchange | `{CALL} 5NN {NR}` |
| Shift + F3 | TU | `TU` |
| Shift + F4 | R | `R` |
| Shift + F5 | NR? | `NR?` |
| Shift + F6 | CALL? | `CL?` |
| Shift + F7 | QRL? | `QRL?` |
| Shift + F8 | Name/QTH | `{CALL} DE {MYCALL} = NAME {NAME} = HW? {CALL} DE {MYCALL} KN` |

### Editing macros

Open the **Macro** tab. Each macro has a name, shown on its button, and a text. Changes are saved automatically.

![Macros, first bank](manual/mb1/en/macro.png)

![Macros, second bank (Shift)](manual/mb1/en/macro-shift.png)

| Type | Becomes |
|---|---|
| `{MYCALL}` | your callsign |
| `{CALL}` | the callsign in the bottom box |
| `{RST}` | the report (usually 599) |
| `{NR}` | the three-digit serial number |
| `{NAME}` | your name |
| `\|SK\|` `\|KN\|` `\|AR\|` `\|BT\|` | prosigns with the letters joined |
| `>` | **+2 WPM** from that point |
| `<` | **−2 WPM** from that point |

### Changing speed inside a macro

![Speed with > and <](manual/mb1/en/ill-speed.png)

With `>` and `<` you can speed up or slow down part of a macro. At the end of the macro the speed always returns to the base speed. Example: `5NN >TU<` sends "5NN" at normal speed and "TU" 2 WPM faster, as many contesters do.

## 15. A complete QSO, step by step

![A QSO in five steps (simulated)](manual/mb1/en/ill-qso.png)

1. **Hear the station**: put it on the blue line (click the trace or double-click it in the skimmer). The text appears below; a callsign in the database is orange.
2. **Take the callsign**: one click on the orange callsign (or a double click on the word). It goes into the box and to Log4OM.
3. **Answer** with **F5** (Answer). In a pile-up, turn on **XIT** first.
4. **Send the report** with **F6** (Report) or, in a quick QSO, with **F3** (599 TU).
5. **Log it** with **Ctrl + Enter** (Log QSO): check the reports and press **Log**. The QSO goes to Log4OM and into sunkeymb1.adi.
6. **Sign off** with **F4** (TU 73 SK) and move to the next station: the screen clears by itself when you change frequency.

## 16. Log4OM: callsign and Log QSO

SunKeyMB1 talks to Log4OM with the same UDP protocol as **WSJT-X and JTDX**, so the connection you already use for JTDX is fine.

1. In Log4OM open **Settings › Program Configuration › Software Integration › Connections**.
2. If it is not there yet, add a **UDP inbound** connection of type **JT_MESSAGE** on port **2237**, enable it and save.
3. In SunKeyMB1 › ⚙ › Log QSO leave **UDP sending** on, with the "like WSJT-X/JTDX" format, address `127.0.0.1` and port `2237`.

The result:

- the **callsign** you type or pick with a click also appears in Log4OM, which looks up the station;
- **Log QSO** (or **Ctrl + Enter**) opens the QSO window. Check the reports and press **Log**: the QSO goes to Log4OM and is appended to `Documents\SunKeyMB1\sunkeymb1.adi`, which any logger can import.

![Log QSO](manual/mb1/en/logqso.png)

With another logging program, choose the "ADIF text" format and, in Log4OM, an ADIF_MESSAGE connection. Otherwise import the .adi file.

## 17. DX cluster on the waterfall

SunKeyMB1 can also show **DX cluster** callsigns on the waterfall and on the skimmer strip, in cyan with ◆:

- **With Log4OM**: in Log4OM's cluster settings turn on the internal **Cluster server**, which forwards the spots Log4OM receives to SunKeyMB1. Enter its port in ⚙ › DX cluster (7373 by default); the address is `127.0.0.1`.
- **With a network cluster**: enter the cluster's telnet address and port, for example a DX Spider node. The login is your callsign.

The **Cluster** button above the text turns spots on and off. Spots stay valid for 20 minutes.

In the other direction SunKeyMB1 is a small cluster too: logging and contest programs (N1MM+, Log4OM and others) can connect to `telnet://localhost:7300` and receive the stations found by the skimmer.

## 18. Callsign database (SCP) and cty.dat

- **Callsign database** (Super Check Partial): SunKeyMB1 has a built-in **SCP.DB** and uses it by itself. If you prefer your own file (SCP.DB, MASTER.SCP or MASTER.DTA), put it next to the program or in Documents › SunKeyMB1, or pick it in ⚙. With the database:
    - known callsigns in the decoded text are **orange** and copy with one click;
    - the skimmer prefers known callsigns and corrects those off by a single dot or dash.
- **cty.dat** is built into SunKeyMB1 and is used for double-clicking callsigns (country and validity). To update it, put a newer `cty.dat` (from <https://www.country-files.com>) next to the program or in Documents › SunKeyMB1.

## 19. Transparent window over the radio program

![SunKeyMB1 transparent over the panorama (simulated)](manual/mb1/en/ill-trasparenza.png)

SunKeyMB1 is made to sit **over** ExpertSDR3 without hiding them:

- **◐**: sets the **background** transparency. Text, letters and buttons stay solid and readable; you see the panorama underneath.
- **📌**: keeps the window **always on top** (blue = on), even when you click on ExpertSDR3.
- **Interface zoom**: makes everything bigger or smaller, handy on 4K screens. Chapter 8 explains it step by step.

## 20. Updates and credits

![Update available (simulated)](manual/mb1/en/ill-update.png)

At startup, and then **every 2 hours** while it is open, SunKeyMB1 checks GitHub for a new version. The notice appears **only once** per new version. When there is one, a green **⬆** button with the version number appears at the top: one click opens the release page on GitHub, where you download the SunKeyMB1-Setup.exe installer. SunKeyMB1 only looks at SunKeyMB1 releases (`mb1-v…` tags), not at CWKey ones. Your settings and macros stay as they were.

You can also check by hand with **©** › **Check for updates**. Turn off the automatic check in ⚙ › Updates.

![Credits](manual/mb1/en/credits.png)

## 21. Keyboard shortcuts

| Key | What it does |
|---|---|
| F1…F8 | first macro bank |
| Shift + F1…F8 | second macro bank |
| Enter | sends the typed text |
| Esc | stops transmitting |
| Ctrl + Enter | Log QSO |
| Ctrl + Del | clears the decode screen |
| hold Ctrl and press + | everything bigger |
| hold Ctrl and press − | everything smaller |
| hold Ctrl and press 0 | normal size |
| Wheel on the waterfall | speed (Ctrl: intensity, Shift: white) |
| Wheel on XIT | ±10 Hz (Shift: ±1 Hz) |
| Right click on XIT | changes the split sign |
| Click on the skimmer strip | listen on VFO A |
| Right click on the strip | transmit in split on VFO B |
| Double click on a skimmer row | goes to that station and opens Decode |

## 22. Troubleshooting

- **The dot stays grey**: ExpertSDR3 TCI is not on, or the address and port in ⚙ are wrong. If SunKeyMB1 runs on another PC, also check the Windows firewall on port 40001.
- **The dot is orange**: the radio is not in CW, or ExpertSDR3 has not sent its state yet.
- **Nothing is decoded**: make sure the signal is near the blue line and the pitch in ⚙ matches the radio's. With **● Rec** you can save the audio and send it for analysis.
- **Letters arrive late**: normal with DeepCW (about 2 s). For an instant response choose the classic engine.
- **The first dot is cut off when transmitting**: raise **PTT → CW delay** in ⚙.
- **The skimmer slows the PC down**: lower the IQ bandwidth (48 kHz) or the number of DeepCW signals in ⚙.
- **The QSO does not reach Log4OM**: check that the UDP 2237 JT_MESSAGE connection is enabled in Log4OM and that "UDP sending" is on in SunKeyMB1. The QSO is saved in the .adi file anyway.
- **No cluster callsigns**: check that Log4OM's Cluster server is on, the port in ⚙ and the **Cluster** button.
- **No spots on ExpertSDR3**: in ⚙ check that callsigns and 599 are set to the radio program or "both", and that the skimmer is on.
- **The amplifier does not change band**: see "If it does not work" in chapter 5.

## 23. Reporting a problem and sending the log

If something does not work, the quickest way to get it fixed is to send the developer SunKeyMB1's **log**: a text file where SunKeyMB1 writes everything that happens with the radio (connection, audio and IQ streams, CAT port, errors).

### Where the log is

| System | Folder | File |
|---|---|---|
| Windows | `C:\Users\<name>\Documents\SunKeyMB1` (Documents › SunKeyMB1) | **sunkeymb1-log.txt** |

From 0.6.5 you do not need to look for it: in **⚙** press **Open the log folder** and the folder opens by itself. The file starts over once it passes 1 MB, so it always holds the latest hours.

### How to report the problem

1. **Reproduce the problem**: do again what does not work, so it ends up in the log.
2. Hover over the **dot** at the top: the tooltip shows the latest connection message. Note it down.
3. **Close SunKeyMB1**, so the log is complete.
4. Open an issue at <https://github.com/IZ0JNY/HF-Sun-SDR/issues> and **attach sunkeymb1-log.txt**, or send it straight to IZ0JNY.
5. Also write: **radio** (MB1, or SunSDR2 DX…), **operating system** (Windows 10 or 11), **SunKeyMB1 version** (shown under ©) and **what you did** before the problem.

## 24. Buy me a coffee

SunKeyMB1 is **free for everyone**. But if you use it, like it and want to contribute to its development and to the hours spent making it, even a token amount via **PayPal** is appreciated. Just click one of the buttons below (they are live links in the PDF):

<div class="donate"><a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=5&currency_code=EUR&item_name=CWKey">PayPal · 5 €</a> <a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=10&currency_code=EUR&item_name=CWKey">PayPal · 10 €</a> <a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=25&currency_code=EUR&item_name=CWKey">PayPal · 25 €</a> <a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=50&currency_code=EUR&item_name=CWKey">PayPal · 50 €</a> <a class="pp free" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&currency_code=EUR&item_name=CWKey">PayPal · any amount</a></div>

Thank you! 73 de IZ0JNY.

---

SunKeyMB1 is free software (GNU GPL 3.0) and comes with no warranty. Developed by IZ0JNY with IC8TEM (parts from IP-TRX-CTRL). DeepCW is by e04 (MIT licence, <https://github.com/e04/web-deep-cw-decoder>). cty.dat is by AD1C (<https://www.country-files.com>). Images marked "simulated" are reconstructions of the interface: callsigns and versions are examples. Reports and ideas: <https://github.com/IZ0JNY/HF-Sun-SDR/issues>
