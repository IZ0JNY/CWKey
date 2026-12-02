# CWKey — User Manual

**CW decoder, skimmer and keyer for SunSDR (TCI) and FlexRadio (SmartSDR)**

Version 0.6.5 (formerly SunKey) · Developed by IZ0JNY with IC8TEM · DeepCW decoding by e04 · GNU GPL 3.0 licence · <https://github.com/IZ0JNY/HF-Sun-SDR>

![CWKey decoding](manual/en/decode.png)

<div class="toc" markdown="1">

**Contents**

1. What CWKey is
2. How it connects: the diagram
3. Installation
4. First setup with a SunSDR
5. FlexRadio (SmartSDR): setup and differences
6. The settings (⚙) one by one
7. The Decode screen: every button
8. **How to make the text bigger and change colours**
9. The waterfall
10. The callsign: double click, orange click, box
11. The skimmer: every button
12. Pile-ups and split: XIT and the 599 arrows
13. Spots on the ExpertSDR3 or SmartSDR panorama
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

## 1. What CWKey is

CWKey (called **SunKey** up to version 0.5) is a lightweight CW program that works with two families of radios:

- **SunSDR** and the other radios run by **ExpertSDR3** (for example MB1), connected through **TCI**;
- **FlexRadio 6000 and 8000 series** (FLEX-6400, 6500, 6600, 6700, FLEX-8400, 8600 and Aurora) with **SmartSDR v3 or v4**, connected through the **SmartSDR API** over the network.

You choose the radio in **⚙ › Radio**. Either way you need no audio cables, virtual sound cards, serial ports or CAT. In one small window, which can sit transparent over the radio's panorama, you get:

- **decoding** of the signal you are listening to, with the **DeepCW** neural network or a classic decoder;
- a **horizontal waterfall** with the letters under the marks and the callsigns next to the signals;
- the **skimmer**, which decodes every CW signal in the visible band at the same time;
- the **keyer** with 16 macros, a line for typing by hand, and **XIT** for pile-ups;
- **spots** of callsigns and "599"s right on the ExpertSDR3 or SmartSDR panorama;
- **Log QSO** to Log4OM (the way JTDX does it) and to an ADIF file.

CWKey **never changes your receiver** on its own: it reads the pitch from the radio and the decoder follows the station by itself. The radio only moves when you ask for it (click on the waterfall or the skimmer, XIT, AFC).

### How DeepCW decodes

![How DeepCW works](manual/en/ill-deepcw.png)

DeepCW (by e04) does not time dots and dashes like classic decoders: it turns the audio into a picture (a spectrogram) and a neural network "reads" it. That is why it makes far fewer mistakes with noise, QSB, irregular hand keying and nearby stations. The price is a delay of about **2 seconds**: the latest letters show up grey first and turn white once they are certain. If you prefer an instant response, switch to the **classic** engine in ⚙.

## 2. How it connects: the diagram

This is the diagram with a **SunSDR**. With a **FlexRadio**, SmartSDR takes the place of ExpertSDR3 and the network API takes the place of TCI: that diagram is in chapter 5. Log4OM, the cluster and the ADIF file work the same way with both radios.

![Connections with a SunSDR](manual/en/ill-schema.png)

- **ExpertSDR3 ↔ CWKey (TCI, port 40001)**: the only link you really need. It brings receive audio, the IQ stream for the skimmer, frequency, mode and pitch. In the other direction CWKey sends the CW to transmit, the split (XIT) and the spots to draw on the panorama.
- **CWKey → Log4OM (UDP 2237)**: optional. Sends the callsign you are working and the logged QSOs, with the same protocol as WSJT-X and JTDX.
- **Log4OM → CWKey (telnet 7373)**: optional. DX cluster spots show up on the waterfall.
- **CWKey → other programs (telnet localhost:7300)**: optional. CWKey acts as a small DX cluster with the stations found by the skimmer.
- **cwkey.adi**: every logged QSO also goes into this file, in Documents › CWKey.

## 3. Installation

Download everything from the **Releases** page: <https://github.com/IZ0JNY/HF-Sun-SDR/releases/latest>

### Windows 10 and 11 (64-bit)

For Windows there is a single file, **CWKey-Setup.exe**: the installer. It first asks for the language (Italian or English), which is also the program's language. It creates the Start menu icon and, if you want, a desktop icon, and installs this manual too.

The program is not digitally signed, so Windows SmartScreen may say "Windows protected your PC". Choose **More info** and then **Run anyway**.

The callsign database (SCP.DB) and the prefix list (cty.dat) are built in: there is nothing else to download.

**If you had SunKey**: the CWKey installer replaces it. Your settings, macros and ADIF log stay as they were and are there at first start.

### Linux (x86_64)

1. Download **CWKey-x86_64.AppImage**.
2. Make it executable: right click › Properties › Permissions › "Allow executing", or in a terminal `chmod +x CWKey-x86_64.AppImage`.
3. Double-click it.

### macOS (Apple Silicon and Intel)

1. Download **CWKey-macOS-AppleSilicon.zip** for Macs with an Apple chip (M1, M2, M3 or M4), or **CWKey-macOS-Intel.zip** for Intel Macs. If you are not sure: Apple menu › **About This Mac**, look at "Chip" (Apple M…) or "Processor" (Intel).
2. Unzip it and drag **CWKey** into Applications.
3. The app is not signed by Apple, so the first time macOS blocks it and may say it is "damaged". It is not: it is macOS quarantine. Open Terminal (Applications › Utilities › Terminal), type this command and press Return:
    `xattr -cr /Applications/CWKey.app`
4. Start CWKey. If a warning still appears, go to **System Settings › Privacy & Security** and press **Open Anyway** at the bottom.

ExpertSDR3 and SmartSDR run on Windows. On Linux and macOS CWKey connects over the network: to the Windows PC running ExpertSDR3 (see step 3 of chapter 4) or straight to the FlexRadio (chapter 5).

## 4. First setup with a SunSDR

Do these steps once, the first time you use CWKey. They take about five minutes. **If you have a FlexRadio**, do the steps in chapter 5 instead of steps 1–3 (including the Windows firewall), then come back here from step 4: everything else is the same.

### Step 1 — Turn on TCI in ExpertSDR3

1. In ExpertSDR3 open **Options › TCI**.
2. Enable the TCI server (**Enable**). The default port is **40001**: leave it.
3. If CWKey will run on another computer, TCI must accept network connections: note the IP address of the ExpertSDR3 PC (for example `192.168.1.20`).

### Step 2 — Put the radio in CW

Choose **CW** mode (CWU or CWL) and a normal CW filter. CWKey reads frequency, mode and **pitch** by itself; the pitch comes from the centre of the ExpertSDR3 receive filter.

### Step 3 — Start CWKey and check the dot

At first start CWKey connects by itself to `127.0.0.1:40001`, that is ExpertSDR3 on the same PC. Look at the **dot** at the top left:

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

Tune a CW station and put it on the **blue line** of the waterfall: with the ExpertSDR3 knob or with **one click on the trace** in the CWKey waterfall. After a couple of seconds the text appears below. At the top you see the speed (WPM), the dash/dot ratio and the signal-to-noise ratio.

### Step 6 — Try transmitting (carefully)

Use low power or a dummy load. Type `TEST` in the bottom line and press **Enter**: the radio goes into transmit and the text scrolls in orange as it goes out. **Esc** or **Stop** stop it at once. If the amplifier or antenna relay switches late, raise **PTT → CW delay** in ⚙ (30 ms by default).

### Step 7 — (optional) Log4OM and DX cluster

If you use Log4OM, follow chapter 16 for the callsign and Log QSO and chapter 17 for cluster spots. Without Log4OM, your QSOs are still saved in `Documents\CWKey\cwkey.adi`.

### Step 8 — Arrange the window

Resize the window and put it over the ExpertSDR3 panorama. **◐** sets the background transparency and **📌** keeps it always on top (chapter 19). Position and size are remembered.

## 5. FlexRadio (SmartSDR): setup and differences

From version 0.6 CWKey also works with **FlexRadio 6000 and 8000 series** (FLEX-6400, 6500, 6600, 6700, FLEX-8400, 8600 and Aurora) running **SmartSDR v3 or v4**. It talks to the radio over the network through the **SmartSDR API** (port 4992). Decoding, skimmer, macros, spots, Log QSO and the rest of this manual apply to the Flex too; below are the setup and the few differences.

![How CWKey connects to a FlexRadio](manual/en/ill-schema-flex.png)

The procedures below are the ones tested on a **FLEX-8600** with **SmartSDR v4.2**.

### Step 1 — Prepare SmartSDR

1. Turn on the radio and open **SmartSDR** (or use the **Maestro**). It must stay open: CWKey is not a full station, it "binds" to the SmartSDR or Maestro station and works on its slices.
2. Put the slice you want to use in **CW**. Usually it is the one with **TX**: in SmartSDR that slice's TX label is **red**.
3. Turn on **break-in** (QSK or semi break-in) in the SmartSDR CW panel. CWKey transmits with the radio's **CWX**, and without break-in CWX does not key the transmitter.
4. Set the **CW pitch** you like in SmartSDR: CWKey reads it from there.

You do not need the **SmartSDR DAX** program, and you need no cables or sound cards: CWKey asks the radio for the audio and IQ streams straight over the network. In fact, if SmartSDR DAX is open it may hold **DAX channel 1**: close it, or choose DAX channel **2** in ⚙ (step 3).

### Step 2 — Allow CWKey through the Windows firewall (required)

This step is **required** on the Windows PC running CWKey. Flex audio and IQ arrive over **UDP**, and when the Windows network is set to **Public** the firewall blocks them: the dot turns green, but the waterfall and the skimmer stay empty.

![Allowing CWKey through the Windows firewall (simulated)](manual/en/ill-firewall.png)

1. Find where **CWKey.exe** is: right-click the CWKey icon (desktop or Start menu) › **Open file location**. Leave that folder open.
2. Press **Start**, type **Allow an app through Windows Firewall** and open it.
3. Press **Change settings** (administrator needed).
4. Press **Allow another app…** › **Browse…**, pick **CWKey.exe** in the folder from point 1 and press **Add**.
5. Find **CWKey** in the list and tick **both** boxes: **Private** and **Public**.
6. Press **OK** and **restart CWKey**.

If at first start Windows shows "Windows Defender Firewall has blocked some features" by itself, tick private **and** public networks and press **Allow access**: same result.

### Step 3 — Choose the radio in CWKey

Open **⚙** and under **Radio › Radio type** choose **FlexRadio (SmartSDR)**. The TCI rows disappear and the SmartSDR rows appear:

![Settings with a FlexRadio](manual/en/settings-flex.png)

| Setting | What it is for |
|---|---|
| **Radio address** | Leave it **empty**: CWKey finds the radio on your home network by itself (automatic discovery). Enter the IP address (shown in SmartSDR's radio chooser) only if the radio is on another network or is not found. |
| **Port** | **4992**, the SmartSDR API port. Do not change it. |
| **Slice** | **Automatic** follows the slice with TX: if you move TX to another slice in SmartSDR, CWKey follows. Or pick a fixed slice from A to H. |
| **DAX channel** | The DAX channel CWKey receives the slice audio on. The skimmer uses DAX IQ with the same number (1 to 4). If channel 1 is held by the SmartSDR DAX program or another program (for example WSJT-X), use **2**. |

Scroll to the bottom of the ⚙ window and press **Save**: without Save the changes do not apply.

### Step 4 — Check the dot

| Dot | Meaning with a Flex | What to do |
|---|---|---|
| **grey** | radio not found or SmartSDR not reachable | check that SmartSDR is open, the address in ⚙ and the firewall (step 2) |
| **orange** | connected to SmartSDR but the slice is not in CW (or CWKey is still waiting for the radio) | put the slice in CW |
| **green** | connected and slice in CW | all good |
| **red** | you are transmitting | — |

**Hover over the dot**: the tooltip tells you why (for example "radio found", the slice followed, or the last error).

### Step 5 — Try receiving and the skimmer

1. Tune a CW station in SmartSDR: the trace shows up in the CWKey waterfall with the decoded text below.
2. Open the **Skimmer** tab: the skimmer uses the **DAX IQ** of the SmartSDR panadapter and is **centred on the centre of the SmartSDR panadapter**, not on the slice frequency. If you move the panadapter, the skimmer moves with it.
3. Choose the width in **⚙ › Skimmer (IQ stream) › Bandwidth**: **48, 96 or 192 kHz**. From 0.6.3 the new width applies as soon as you press **Save**; with 0.6.2 or earlier, turn the skimmer off and on again (**Skimmer on** button).

If the waterfall or the skimmer stay empty with a green dot, go back to step 2 (firewall) and check the DAX channel (step 3).

### Step 6 — Try transmitting

Use low power or a dummy load, type `TEST` in the bottom line and press **Enter**. If the radio does not transmit, check in SmartSDR:

- **break-in** is on in the CW panel (step 1);
- the slice with the **red TX** is the one CWKey follows;
- in **Settings › Radio Setup › TX**: **TX Inhibit** is off and the interlock inputs (**TX REQ**) are not holding transmit, for example an amplifier that is off but wired to the interlock;
- **RF power** is not at zero.

The delay between PTT and the first element is set in SmartSDR, **Settings › Radio Setup › TX › TX Delay**.

### Step 7 — Callsign and macros

Enter your callsign in **⚙ › Operator** and press **Save**: from 0.6.3 the macros and the Macro tab use the new callsign at once. With 0.6.2 or earlier, **restart CWKey** after changing it.

### The log: cwkey-log.txt

CWKey writes everything that happens with the radio (radio found, slice followed, audio and IQ streams, packets received, errors) to **Documents › CWKey › cwkey-log.txt**. If something goes wrong, that is the file to send with your report: chapter 23 explains how.

### What is different with a Flex

| Feature | SunSDR (ExpertSDR3) | FlexRadio (SmartSDR) |
|---|---|---|
| Link | TCI, port 40001 | SmartSDR API, port 4992, radio found automatically |
| Decoder audio | TCI audio stream | DAX stream over the network (no DAX program needed) |
| Skimmer | TCI IQ stream | DAX IQ of the slice's panadapter (48, 96 or 192 kHz) |
| Transmit | ExpertSDR3 keyer | the radio's **CWX**, with break-in on in SmartSDR |
| Pitch | from the receive filter | from the SmartSDR CW pitch |
| XIT / split | VFO B = VFO A + offset, SPLIT on | **slice XIT**: transmit stays on the same slice |
| PTT → CW delay | in CWKey ⚙ | in SmartSDR: Settings › Radio Setup › TX › **TX Delay** |
| Joined prosigns | all (`\|SK\|`, `\|KN\|`, `\|AR\|`, `\|BT\|`) | only `\|AR\|` and `\|BT\|`; `\|SK\|` and `\|KN\|` go out as separate letters |
| Spots and 599 | on the ExpertSDR3 panorama | on the SmartSDR panadapter |

If something does not work, hover over the dot to read why and send the **cwkey-log.txt** file with your report (chapter 23).

## 6. The settings (⚙) one by one

The **⚙** button at the top right opens the settings. The window scrolls: here it is split into three parts. Changes apply after **Save**.

![Settings, part one](manual/en/settings-1.png)

- **Lingua / Language**: Italian, English or automatic, which means the installer's choice or, without one, the system language. It applies from the next start.
- **Radio › Radio type**: **SunSDR (ExpertSDR3, TCI)** or **FlexRadio (SmartSDR)**. The rows below change with the radio; for the Flex see chapter 5.
- **TCI connection** (SunSDR only): ExpertSDR3 address and port. `127.0.0.1` on the same PC, otherwise the IP of the radio PC. **Receiver** picks TRX 0 or 1 (the first or second ExpertSDR3 receiver).
- **Operator**: callsign, name, report and serial number used by the macros.
- **PTT → CW delay**: the time between switching to transmit and the first CW element, to give amplifier and antenna relays time. 30 ms by default. With a Flex this is set in SmartSDR (TX Delay).
- **Log QSO (Log4OM)**: UDP sending, format, address, port and ADIF file (chapter 16).

![Settings, part two](manual/en/settings-2.png)

- **Decoder**:
    - **DeepCW** engine: neural network, far fewer mistakes with noise, QSB and nearby stations; the text arrives about 2 seconds late;
    - **classic** engine: instant, but less robust.
- **Pitch from the radio** and **Automatic lock**: leave them on. The first reads the pitch from ExpertSDR3 or SmartSDR, the second lets the decoder follow the station even when it is a few tens of Hz off.
- **Auto-centre (AFC)**: off by default. When on, CWKey moves the VFO to keep the signal on the pitch.
- **Intensity**, **White of strong signals** and **Interface zoom**: adjust the waterfall and the size of the whole window (chapter 8).
<!--v065-->- **Text appearance** (from 0.6.5): font, decode, skimmer and macro button sizes, text colour (chapter 8).
<!--/v065-->
- **Skimmer**: the IQ stream bandwidth (48, 96 or 192 kHz) and how many signals to decode with DeepCW. More bandwidth and more signals need more CPU.<!--v065--> From 0.6.5 this is also where you choose the colours of spots and of the two 599s on the radio's panorama (chapter 8).<!--/v065-->

![Settings, part three](manual/en/settings-3.png)

- **Decoded callsigns** and **Last and previous 599**: where to show them, **on CWKey only**, **on the radio program only** (ExpertSDR3 or SmartSDR) or **on both** (default: both). See chapter 13.
- **Spots to logging programs**: CWKey's small DX cluster on `telnet://localhost:7300` with the skimmer stations.
- **DX cluster**: address and port of the cluster to take spots from (default `127.0.0.1:7373`, chapter 17).
- **Frequency change**: clears the decode screen when you change frequency.
- **Updates**: checks for new versions at startup and then every 2 hours.
<!--v065-->- **Log for the developer**: the **Open the log folder** button opens the folder with cwkey-log.txt (chapter 23).
<!--/v065-->
- **Callsign database**: the SCP.DB, MASTER.SCP or MASTER.DTA file to use (chapter 18). Empty = CWKey uses its built-in one.

## 7. The Decode screen: every button

![Decode screen with numbers](manual/en/ann-decode.png)

| No. | Button or area | What it does |
|---|---|---|
| 1 | **Disconnect / Connect** | Closes or reopens the link to the radio without closing CWKey. While disconnected the status line says "Radio disconnected (Connect button)". <!--v065-->(from 0.6.5)<!--/v065--> |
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
| 12 | **Cluster · AFC · ● Rec · ✕ Clear** | Cluster: shows or hides cluster spots. AFC: VFO auto-centre. ● Rec: saves the last minute of audio to a WAV in Documents › CWKey. ✕ Clear (Ctrl + Del): empties the screen. |
| 13 | **Decoded text** | Callsigns found in the database turn **orange**: one click copies them into the Callsign box. Double click on a word: check against cty.dat (chapter 10). |
| 14 | **F1 … F8** | First macro bank. With Shift held down the buttons show the second bank (Shift + F1 … F8). |
| 15 | **Text line** | Type and press **Enter** to send what you typed. |
| 16 | **Callsign** | The callsign of the station you are working. It replaces `{CALL}` in macros and also goes to Log4OM. |
| 17 | **WPM** | Your transmit speed. Wheel or up/down arrows to change it. |
| 18 | **Log QSO · Stop** | Log QSO (Ctrl + Enter): opens the QSO window to log it. Stop (or Esc): stops transmitting at once. |

Below the text, drag the **grey edge** between waterfall and text to make the waterfall taller or shorter.

## 8. How to make the text bigger and change colours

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

## 9. The waterfall

![The waterfall explained](manual/en/ill-cascata.png)

The CWKey waterfall is **horizontal**: time runs from left to right and audio frequency is vertical. That way the decoded letters sit right under the dots and dashes that produced them, and you see at once whether the decoder is following the right station.

- **Click a trace**: the radio moves to that signal and puts it on the pitch line.
- **Wheel**: scroll speed (the top right shows how many seconds the waterfall covers).
- **Ctrl + wheel**: intensity.
- **Shift + wheel**: how white strong signals get (same as the ☀ slider).
- Callsigns on the right: **green** for those decoded by CWKey, **cyan with ◆** for DX cluster ones.

## 10. The callsign: double click, orange click, box

The **Callsign** box at the bottom is the "centre" of the QSO: macros use it for `{CALL}`, Log QSO logs it, and Log4OM receives it at once and looks up the station. There are three ways to fill it.

### One click on an orange callsign

When a callsign found in the **database** (SCP) appears in the decoded text, it is shown in **orange**. **One click** is enough: that callsign, and only that one, goes into the box.

![Click on an orange callsign](manual/en/scp-click.png)

### Double click on any word

A double click checks the word against **cty.dat**, the DXCC prefix list also used by N1MM+, Log4OM and WSJT-X:

- if it is a **valid callsign**, it goes into the box and the country appears at the top with ✓;

![Valid callsign](manual/en/dclick-ok.png)

- if it is **not a callsign** (for example "CQ", "TEST", "5NN"), it is discarded and a **red** notice at the top says why.

![Word discarded](manual/en/dclick-no.png)

### By hand

Type straight into the box. The callsign still reaches Log4OM.

### Frequency change

When you turn the knob or change band, the decode screen clears by itself (moves of at least 300 Hz, once the knob stops). If you land on a signal the **skimmer** was already following, the screen restarts with the text the skimmer had decoded. Clicks on the waterfall do not clear the screen. Turn this off in ⚙ › Frequency change.

## 11. The skimmer: every button

The skimmer decodes **every** CW signal in the received band, using the IQ stream (48, 96 or 192 kHz), while you keep working.

![Skimmer with numbers](manual/en/ann-skimmer.png)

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

**Double click on a row**: the radio moves to that signal and CWKey switches to the Decode tab, with the text the skimmer had already decoded at the top. The skimmer keeps working in the background.

![From the skimmer to decoding](manual/en/from-skimmer.png)

## 12. Pile-ups and split: XIT and the 599 arrows

### XIT: split for a "tight" pile-up

![XIT as split on VFO B](manual/en/ill-xit.png)

When many stations call on the same frequency, moving 20–30 Hz is often enough to get through. CWKey's **XIT** does exactly that, and it is a **real split**: CWKey puts **VFO B** a few Hz from VFO A and turns on ExpertSDR3 **SPLIT**. You keep listening on A; your call goes out on B. When you turn the knob, VFO B follows VFO A keeping the offset.

With a **FlexRadio**, CWKey uses the **slice XIT** instead: transmit stays on the same slice, shifted by the chosen offset, and you see XIT on in the SmartSDR slice panel. The controls are the same.

- **Click** on XIT: on/off.
- **Wheel**: ±10 Hz. **Shift + wheel**: ±1 Hz. Maximum ±50 Hz.
- **Right click**: change sign (+20 ↔ −20).

### The 599 arrows for a "wide" split

![How to read the 599 arrows](manual/en/ill-pileup.png)

In DX pile-ups working "UP", the DX listens to one station at a time on a different frequency. The skimmer also decodes the callers and recognises who sends "599" or "5NN": that is the station the DX **has just worked**, so that is where the DX is listening right now.

1. Open the **Skimmer** tab and watch the arrows: the **red (1)** is the last 599, the **orange (2)** the previous one.
2. If the arrows keep moving the same way, the DX is tuning up or down: get slightly ahead of it.
3. **Right click** on the strip where you want to be: VFO B goes there and you transmit in split. With a Flex the offset goes into the slice XIT (up to ±99 kHz).
4. Call with **F2** (your callsign) and watch the decoder: if the DX answers you, you will see your callsign in the text.

## 13. Spots on the ExpertSDR3 or SmartSDR panorama

CWKey can draw its results **right on the radio's panorama** as spots. You keep your eyes on the panorama and CWKey can even stay small.

![CWKey spots on ExpertSDR3 (simulated)](manual/en/ill-panorama.png)

![CWKey spots on the SmartSDR panadapter (simulated)](manual/en/ill-panorama-flex.png)

- **Decoded callsigns** from the skimmer appear as **green** spots.
- The **last 599** appears as "599-CALL" in **red**, the **previous** one in **orange**.
- Clicking a spot in ExpertSDR3 or SmartSDR tunes the radio to that station, as with any spot.

<!--v065-->Spot colours are changed in ⚙ › Skimmer (chapter 8). <!--/v065-->In ⚙ choose, separately for callsigns and for 599s, whether to show them **on CWKey only**, **on ExpertSDR3/SmartSDR only** or **on both** (both by default).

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

![Macros, first bank](manual/en/macro.png)

![Macros, second bank (Shift)](manual/en/macro-shift.png)

| Type | Becomes |
|---|---|
| `{MYCALL}` | your callsign |
| `{CALL}` | the callsign in the bottom box |
| `{RST}` | the report (usually 599) |
| `{NR}` | the three-digit serial number |
| `{NAME}` | your name |
| `\|SK\|` `\|KN\|` `\|AR\|` `\|BT\|` | prosigns with the letters joined (on a Flex only AR and BT, see chapter 5) |
| `>` | **+2 WPM** from that point |
| `<` | **−2 WPM** from that point |

### Changing speed inside a macro

![Speed with > and <](manual/en/ill-speed.png)

With `>` and `<` you can speed up or slow down part of a macro. At the end of the macro the speed always returns to the base speed. Example: `5NN >TU<` sends "5NN" at normal speed and "TU" 2 WPM faster, as many contesters do.

## 15. A complete QSO, step by step

![A QSO in five steps (simulated)](manual/en/ill-qso.png)

1. **Hear the station**: put it on the blue line (click the trace or double-click it in the skimmer). The text appears below; a callsign in the database is orange.
2. **Take the callsign**: one click on the orange callsign (or a double click on the word). It goes into the box and to Log4OM.
3. **Answer** with **F5** (Answer). In a pile-up, turn on **XIT** first.
4. **Send the report** with **F6** (Report) or, in a quick QSO, with **F3** (599 TU).
5. **Log it** with **Ctrl + Enter** (Log QSO): check the reports and press **Log**. The QSO goes to Log4OM and into cwkey.adi.
6. **Sign off** with **F4** (TU 73 SK) and move to the next station: the screen clears by itself when you change frequency.

## 16. Log4OM: callsign and Log QSO

CWKey talks to Log4OM with the same UDP protocol as **WSJT-X and JTDX**, so the connection you already use for JTDX is fine.

1. In Log4OM open **Settings › Program Configuration › Software Integration › Connections**.
2. If it is not there yet, add a **UDP inbound** connection of type **JT_MESSAGE** on port **2237**, enable it and save.
3. In CWKey › ⚙ › Log QSO leave **UDP sending** on, with the "like WSJT-X/JTDX" format, address `127.0.0.1` and port `2237`.

The result:

- the **callsign** you type or pick with a click also appears in Log4OM, which looks up the station;
- **Log QSO** (or **Ctrl + Enter**) opens the QSO window. Check the reports and press **Log**: the QSO goes to Log4OM and is appended to `Documents\CWKey\cwkey.adi`, which any logger can import.

![Log QSO](manual/en/logqso.png)

With another logging program, choose the "ADIF text" format and, in Log4OM, an ADIF_MESSAGE connection. Otherwise import the .adi file.

## 17. DX cluster on the waterfall

CWKey can also show **DX cluster** callsigns on the waterfall and on the skimmer strip, in cyan with ◆:

- **With Log4OM**: in Log4OM's cluster settings turn on the internal **Cluster server**, which forwards the spots Log4OM receives to CWKey. Enter its port in ⚙ › DX cluster (7373 by default); the address is `127.0.0.1`.
- **With a network cluster**: enter the cluster's telnet address and port, for example a DX Spider node. The login is your callsign.

The **Cluster** button above the text turns spots on and off. Spots stay valid for 20 minutes.

In the other direction CWKey is a small cluster too: logging and contest programs (N1MM+, Log4OM and others) can connect to `telnet://localhost:7300` and receive the stations found by the skimmer.

## 18. Callsign database (SCP) and cty.dat

- **Callsign database** (Super Check Partial): CWKey has a built-in **SCP.DB** and uses it by itself. If you prefer your own file (SCP.DB, MASTER.SCP or MASTER.DTA), put it next to the program or in Documents › CWKey, or pick it in ⚙. With the database:
    - known callsigns in the decoded text are **orange** and copy with one click;
    - the skimmer prefers known callsigns and corrects those off by a single dot or dash.
- **cty.dat** is built into CWKey and is used for double-clicking callsigns (country and validity). To update it, put a newer `cty.dat` (from <https://www.country-files.com>) next to the program or in Documents › CWKey.

## 19. Transparent window over the radio program

![CWKey transparent over the panorama (simulated)](manual/en/ill-trasparenza.png)

CWKey is made to sit **over** ExpertSDR3 or SmartSDR without hiding them:

- **◐**: sets the **background** transparency. Text, letters and buttons stay solid and readable; you see the panorama underneath.
- **📌**: keeps the window **always on top** (blue = on), even when you click on ExpertSDR3 or SmartSDR.
- **Interface zoom**: makes everything bigger or smaller, handy on 4K screens. Chapter 8 explains it step by step.

## 20. Updates and credits

![Update available (simulated)](manual/en/ill-update.png)

At startup, and then **every 2 hours** while it is open, CWKey checks GitHub for a new version. The notice appears **only once** per new version. When there is one, a green **⬆** button with the version number appears at the top: one click opens the release page on GitHub, where you pick the file for your system (for example the CWKey-Setup.exe installer). Your settings and macros stay as they were.

You can also check by hand with **©** › **Check for updates**. Turn off the automatic check in ⚙ › Updates.

![Credits](manual/en/credits.png)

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

- **SunSDR: the dot stays grey**: ExpertSDR3 TCI is not on, or the address and port in ⚙ are wrong. If CWKey runs on another PC, also check the Windows firewall on port 40001.
- **The dot is orange**: the radio is not in CW, or ExpertSDR3 has not sent its state yet.
- **Nothing is decoded**: make sure the signal is near the blue line and the pitch in ⚙ matches the radio's. With **● Rec** you can save the audio and send it for analysis.
- **Letters arrive late**: normal with DeepCW (about 2 s). For an instant response choose the classic engine.
- **The first dot is cut off when transmitting**: raise **PTT → CW delay** in ⚙ (on a Flex, TX Delay in SmartSDR).
- **The skimmer slows the PC down**: lower the IQ bandwidth (48 kHz) or the number of DeepCW signals in ⚙.
- **The QSO does not reach Log4OM**: check that the UDP 2237 JT_MESSAGE connection is enabled in Log4OM and that "UDP sending" is on in CWKey. The QSO is saved in the .adi file anyway.
- **No cluster callsigns**: check that Log4OM's Cluster server is on, the port in ⚙ and the **Cluster** button.
- **No spots on ExpertSDR3 or SmartSDR**: in ⚙ check that callsigns and 599 are set to the radio program or "both", and that the skimmer is on.
- **Flex: the dot stays grey**: SmartSDR (or Maestro) must be open and connected to the radio. If the radio is not found automatically, enter its IP address in ⚙ › Radio. Check the Windows firewall as in step 2 of chapter 5.
- **Flex: macros do not transmit**: turn on break-in (QSK or semi) in SmartSDR and check that the followed slice is the one with TX.
- **Flex: green dot but no audio or IQ (empty waterfall and skimmer)**: the Windows firewall is blocking the radio's UDP streams, usually because the network is set to "Public". Follow step 2 of chapter 5: add CWKey.exe in "Allow an app through Windows Firewall" with both Private **and** Public ticked, then restart CWKey.
- **Flex: nothing decoded although the radio is connected**: the DAX channel chosen in ⚙ may already be used by the SmartSDR DAX program or another program; close it or use channel 2.
- **Flex: macros send the old callsign**: with 0.6.2 or earlier restart CWKey after changing the callsign in ⚙.
- **Flex: the radio does not transmit**: see step 6 of chapter 5 (break-in, TX Inhibit, TX REQ interlock, RF power, slice with red TX).
- **Flex: CWKey follows the wrong slice**: in ⚙ › Slice pick the right letter instead of "Automatic".
- **macOS says the app is damaged**: use the `xattr -cr /Applications/CWKey.app` command from chapter 3.

## 23. Reporting a problem and sending the log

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

## 24. Buy me a coffee

CWKey is **free for everyone**. But if you use it, like it and want to contribute to its development and to the hours spent making it, even a token amount via **PayPal** is appreciated. Just click one of the buttons below (they are live links in the PDF):

<div class="donate"><a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=5&currency_code=EUR&item_name=CWKey">PayPal · 5 €</a> <a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=10&currency_code=EUR&item_name=CWKey">PayPal · 10 €</a> <a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=25&currency_code=EUR&item_name=CWKey">PayPal · 25 €</a> <a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=50&currency_code=EUR&item_name=CWKey">PayPal · 50 €</a> <a class="pp free" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&currency_code=EUR&item_name=CWKey">PayPal · any amount</a></div>

Thank you! 73 de IZ0JNY.

---

CWKey is free software (GNU GPL 3.0) and comes with no warranty. Developed by IZ0JNY with IC8TEM (parts from IP-TRX-CTRL). DeepCW is by e04 (MIT licence, <https://github.com/e04/web-deep-cw-decoder>). cty.dat is by AD1C (<https://www.country-files.com>). Images marked "simulated" are reconstructions of the interface: callsigns and versions are examples. Reports and ideas: <https://github.com/IZ0JNY/HF-Sun-SDR/issues>
