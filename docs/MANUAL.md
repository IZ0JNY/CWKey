# CWKey — User manual

**CW decoder, skimmer and keyer for SunSDR (TCI), SunSDR MB1, FlexRadio (SmartSDR), Icom IC-7610 / IC-7760 / IC-7300 (USB), Yaesu FTDX10 (USB) and Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI)**

Version 1.2 · Developed by IZ0JNY with IC8TEM · DeepCW decoding by e04 · Hermes Lite 2 / Thetis support: YO7SY · GNU GPL 3.0 licence · <https://www.iz0jny.it/cwkey/> · <https://github.com/IZ0JNY/CWKey>

![CWKey in Decode mode](manual/en/v07-decode.png)

<div class="toc" markdown="1">

**Contents**

**Part 1 — Getting started**

1. What CWKey is and what is new in 1.2
2. Installation
3. First start: welcome, language, contribution
4. Connecting a SunSDR with ExpertSDR3 (TCI)
5. Connecting a SunSDR MB1 (TCI + CAT for the SPE amplifier)
6. Connecting a FlexRadio (SmartSDR)
7. Connecting an Icom IC-7610 or IC-7760 (USB)
8. Connecting a Hermes Lite 2, ANAN or Red Pitaya with Thetis (TCI)
9. The CWKey window at a glance

**Part 2 — Operating modes**

10. Decode mode: listening to and decoding one station
11. Skimmer mode: the whole band at a glance
12. Pile Up mode: working a DX in split
13. Contest mode: Enter, contest macros and serial numbers
14. DX Alert: get notified when a DX shows up
15. Transmitting and macros
16. Log QSO, Log4OM and DX cluster

**Part 3 — Settings, radio by radio**

17. Settings for SunSDR with ExpertSDR3 (TCI)
18. Settings for SunSDR MB1
19. Settings for FlexRadio (SmartSDR)
20. Settings for Icom IC-7610 / IC-7760

**Part 4 — More**

21. Transparent window, background colour and zoom
22. Shortcuts and mouse
23. Common problems
24. Reporting a problem and sending the log file
25. Voluntary contribution
26. Connecting a Yaesu FTDX10 (USB, CAT)
27. Connecting an Icom IC-7300 (USB)
28. Several copies of CWKey on the same PC

</div>

<div class="pb"></div>

## CWKey development stops here

![CWKey development stops here](manual/en/v12-fine.png)

With version 1.2, public development of CWKey stops here. There have been many requests, but time and contributions are scarce.

CWKey is already complete and working, and it will keep working as it is. The source code is free (GNU GPL 3.0) on GitHub: anyone who wishes can take it and carry on the development.

If you are interested in new developments and support, please write to the author: ivan@iz0jny.it

Heartfelt thanks to the donors who contributed: **Antonio I0NUM · Claudio IK0ZIO · Jabi EA2ARU · Franco I1FQH · Yasu JI0VIF**

73 and good DX, Ivan IZ0JNY

*This window appears once, the first time 1.2 starts, also for those who update from 1.1.*

<div class="pb"></div>

# Part 1 — Getting started

## 1. What CWKey is and what is new in 1.2

CWKey is a lightweight CW program. From version 0.8 it is **one program for four kinds of radio**:

- **SunSDR** radios (SunSDR2 DX, PRO, QRP) with **ExpertSDR3**, connected through **TCI**;
- the **SunSDR MB1**, connected through TCI like the other SunSDRs, plus a **Kenwood CAT port** on a serial port for the amplifier (for example **SPE Expert 1K / 1.5K**);
- **FlexRadio 6000 and 8000 series** (FLEX-6400, 6500, 6600, 6700, FLEX-8400, 8600 and Aurora) with **SmartSDR v3 or v4**, connected over the network with the **SmartSDR API**;
- the **Icom IC-7610** and **IC-7760**, connected with **two USB cables**: **CI-V** for frequency, mode and macros and the **IQ** socket (USB 3.0) for decoding and the skimmer.

Up to 0.6.5 the MB1 had a separate program (CWKeyMB1). Now you just pick the radio in the welcome window or in **⚙ › Connection**.

No audio cables, virtual sound cards or programs in between. In one window, which can sit transparent over the radio's panorama, you get:

- **decoding** of the signal you are listening to, with the **DeepCW** neural network or the classic decoder;
- a **horizontal waterfall** with the letters under the marks and the callsigns next to the signals;
- the **skimmer**, which decodes all the CW signals of the visible band together (48, 96 or 192 kHz);
- the **keyer** with 16 normal macros and 16 contest macros;
- three working modes that switch on with one button: **Pile Up**, **Contest** and **DX Alert**;
- **spots** of the callsigns and of the "599s" right on the ExpertSDR3 or SmartSDR panorama (with the Icoms spots stay in CWKey only);
- **Log QSO** to Log4OM and to an ADIF file.

CWKey **never changes your receive frequency** by itself: the radio moves only when you ask (click on the waterfall or the skimmer, XIT, AFC).

### What is new in 1.2

- **Yaesu FTDX10** with a single USB cable: CAT, decoding from the radio audio and macros with the radio keyer (chapter 26).
- **Icom IC-7300** with a single USB cable: CI-V, decoding from the radio audio, panorama from the radio scope and macros (chapter 27).
- **Hermes Lite 2 / ANAN / Red Pitaya with Thetis** and **other programs with a TCI server** (chapter 8).
- **SPLIT button** next to XIT and, with split on, a **red line** under the frequency with the transmit frequency and the UP/DOWN offset (chapter 12).
- When connecting, CWKey **puts the radio in CW** by itself, once, with all radios.
- **Sound card** choice for FTDX10 and IC-7300: on automatic CWKey takes the radio "USB Audio CODEC" even if the PC has other "CODEC" cards.
- **Several copies of CWKey on the same PC**, each with its own settings and spot port; the spot port can also be opened **to the other PCs on the network** (chapter 28).
- **Icom IC-7610 / IC-7760 on Windows**: if the Icom IQ driver is missing, a window explains what to install and opens the right page. **On Mac** the FTDI library for IQ is already inside CWKey.
- **Detailed log** for testing, in ⚙ › Log & updates (chapter 24).
- User interface and manual also in **Romanian** (YO7SY).
- **Yasu JI0VIF** joins the donors.

### What is new in 1.1

- **Mac**: CWKey no longer closes at startup on Apple Silicon Macs with macOS 27. Windows (⚙ Settings, ©, DX Alert, QSO) open in front even with 📌 on, and the menu bar shows the name «CWKey» again.
- **SunSDR**: the receiver in ⚙ is numbered 1 or 2, as in ExpertSDR3 (it was 0 or 1). A receiver you already chose stays the same.
- **SunSDR MB1**: with «Automatic send» the CAT port sends the transmit frequency continuously (VFO B with split or XIT) (every half second and at once on every change), as the amplifier expects.
- **Licences**: THIRD-PARTY-NOTICES.txt now contains the full licence texts of the included components, among them the MIT licence of DeepCW (e04).

### What is new in 1.0

| New | Where | Chapter |
|---|---|---|
| **Six languages**: Italian, English, Spanish, French, Russian and German, chosen by themselves from the system language | ⚙ › Station › Language | 3, 16–19 |
| **"Connected" LED** and **radio model** (SunSDR2 DX, SunSDR MB1, FLEX-8600, IC-7610, IC-7760…) under Connect / Disconnect | top left | 8 |
| **SunSDR**: checkbox "Allow CWKey to move the panorama centre": dragging the skimmer strip moves the ExpertSDR3 centre, the VFO does not change | ⚙ › Skimmer & spots | 16–19 |
| **IC-7610**: the COM port is found at once, also with radios that used to lose replies | ⚙ › Connection | 7 |
| **Donors** also in the welcome window; the list updates by itself from GitHub, without a new version | welcome window, © | 3, 24 |

### What is new in 0.9 and 0.9.1

| New | Where | Chapter |
|---|---|---|
| **599 button**: switches on or off the last and previous 599 arrows, the 599 spots and the 599 analysis | row below the waterfall, next to Contest | 11 |
| **Icom**: with the **Sub** band selected on the radio the green line stays on Main and the red one follows Sub | strip above the waterfall | 7 |
| **Icom**: the skimmer no longer empties when you move the VFO; the panorama stays still while the VFO stays inside it | Skimmer | 7 |
| **Icom**: in split the red **B TX** line sits on the transmit frequency read from the radio | strip above the waterfall | 7 |
| **IC-7760**: found even when another CI-V address answers on the same COM port | ⚙ › Connection | 7 |
| **Skimmer**: hides noise rows read as random letters (many `*`, only E I T S H) | Skimmer | 16–19 |
| **Log**: one file per start, with callsign, radio, date and time in the name | ⚙ › Log & updates | 23 |
| **Donors**: the list of those who contributed, in the credits and in the contribution window | © | 24 |

### What is new in 0.8

| New | Where | Chapter |
|---|---|---|
| **Icom IC-7610** and **IC-7760**: decoding, skimmer and macros with two USB cables, no HDSDR and no audio cables | ⚙ › Connection › Radio type | 7 |
| CWKey finds the COM port by itself and recognises the model from the CI-V address (98h IC-7610, B2h IC-7760) | ⚙ › Connection › USB port: Automatic | 7 |
| **Flex: two operators on the same radio**, each with their own CWKey and DAX IQ channel, without disturbing each other | ⚙ › Connection › DAX channel | 6 |
| **Flex: Pile Up opens VFO B** in SmartSDR (transmit slice 1 kHz up) and closes it when you switch it off | Pile Up button | 6, 11 |
| **Flex: XIT and split with a real transmit slice B**, like the SmartSDR SPLIT button | XIT button, Pile Up | 6, 9 |

### What was new in 0.7


| New | Where | Chapter |
|---|---|---|
| One program for SunSDR, MB1 and Flex | ⚙ › Connection › Radio type | 4, 5, 6 |
| Welcome window with callsign and radio | at first start, or ⚙ › Log & updates | 3 |
| Automatic, Italian or English language | ⚙ › Station | 16–19 |
| **DX Alert**, **Pile Up** and **Contest** buttons in the row under the waterfall | row under the waterfall | 11, 12, 13 |
| **Pile Up** is switched on by hand only and is red | Pile Up button | 11 |
| **DX Alert**: the DX callsign blinks when it is decoded | DX Alert button | 13 |
| Separate **contest macros**, in the ⚙ › Contest tab | ⚙ › Contest | 12, 16–19 |
| **Save** and **Cancel** buttons in the Macro tab | Macro tab | 14 |
| **48 / 96 / 192 kHz** buttons right in the skimmer | skimmer bar | 10 |
| **⌃ ⌄** arrows on XIT and WPM | top (XIT) and bottom (WPM) | 9, 14 |
| The XIT badge no longer moves | top | 9 |
| Choice of **background colour**, black by default | ⚙ › Display | 16–19, 20 |
| Colours chosen in ⚙ show at once | ⚙ › Display | 16–19 |
| Noise lines and beacons hidden in the skimmer | automatic | 10 |
| Cleaner waterfall and panorama (graphics only) | automatic | 9, 10 |
| Voluntary contribution window | after some use, or ⚙ › Log & updates | 24 |

### How DeepCW decodes

![How DeepCW works](manual/en/ill-deepcw.png)

DeepCW (by e04) does not measure the length of dots and dashes like classic decoders: it turns the audio into an image (spectrogram) and a neural network "reads" it. That is why it makes far fewer mistakes with noise, QSB, irregular hand keying and nearby stations. The price is a delay of about **2 seconds**: the last letters appear grey first and turn white when they are certain. If you prefer an immediate answer, switch to the **classic** engine in ⚙ › Decoding.

## 2. Installation

All files are on the **Releases** page: <https://github.com/IZ0JNY/CWKey/releases/latest>

| System | File to download |
|---|---|
| Windows 10 and 11 (64-bit) | **CWKey-1.2-Setup.exe** |
| Linux (x86_64) | **CWKey-1.2-x86_64.AppImage** |
| Mac with Apple chip (M1, M2, M3, M4) | **CWKey-1.2-macOS-AppleSilicon.zip** |
| Mac with Intel processor | **CWKey-1.2-macOS-Intel.zip** |
| Manual | **CWKey-Manual.pdf** (English), **CWKey-Manuale.pdf** (Italian), **CWKey-Manual-ES.pdf** (Spanish), **CWKey-Manual-FR.pdf** (French), **CWKey-Manual-DE.pdf** (German), **CWKey-Manual-RU.pdf** (Russian) |

The callsign database (**MASTER.SCP**) and the prefix list (**cty.dat**) are already inside the program: nothing else to download.

### Windows 10 and 11

1. Download **CWKey-1.2-Setup.exe** and double-click it.
2. The installer asks for the language (Italian or English). With the "Automatic" language CWKey will use the one chosen here.
3. Follow the steps: the installer creates the Start menu icon and, if you want, a desktop icon, and installs this manual too.
4. The program is not digitally signed, so Windows SmartScreen may say "Windows protected your PC". Press **More info** and then **Run anyway**.

**If you had CWKey 0.6 or SunKey**: the installer replaces it. Settings, macros and ADIF log stay as they were and you find them at first start.

**If you had CWKeyMB1** (the separate MB1 program, up to 0.6.5): at first start CWKey takes over its settings and macros by itself, with the radio already set to **SunSDR MB1** and the CAT port on. Once you have checked that everything works you can uninstall CWKeyMB1.

### Linux

1. Download **CWKey-1.2-x86_64.AppImage**.
2. Make it executable: right-click › Properties › Permissions › "Allow executing", or in a terminal `chmod +x CWKey-1.2-x86_64.AppImage`.
3. Double-click it.

### macOS

1. Download the right zip for your Mac. If you are not sure: Apple menu › **About This Mac**, under "Chip" (Apple M…) or "Processor" (Intel).
2. Unzip it and drag **CWKey** into the **Applications** folder.
3. The app is not signed by Apple, so the first time macOS may say it is "damaged". It is not: it is the macOS quarantine. Open **Terminal** (Applications › Utilities › Terminal), type this command and press Return:
    `xattr -cr /Applications/CWKey.app`
4. Start CWKey. If a warning still appears, go to **System Settings › Privacy & Security** and at the bottom press **Open Anyway**.

ExpertSDR3 and SmartSDR run on Windows. On Linux and macOS CWKey connects over the network: to the Windows PC running ExpertSDR3 (chapter 4) or directly to the FlexRadio (chapter 6).

## 3. First start: welcome, language, contribution

### The welcome window

![Welcome window](manual/en/v07-firstrun.png)

The first time you open CWKey the **Welcome to CWKey** window appears. It asks only two things:

1. **Your callsign**. While you type, your country and your **CQ and ITU zones** appear underneath, recognised from the prefix: you do not have to type them.
2. **Your radio**: pick **SunSDR with ExpertSDR3 (TCI)**, **SunSDR MB1**, **FlexRadio (SmartSDR)** or **Icom IC-7610 / IC-7760 (USB)**. Two lines underneath say what to do on the radio, and the field you need appears:
    - SunSDR and MB1: the **TCI port** (default **40001**, it must be the same as in ExpertSDR3);
    - MB1: the TCI port as above; in addition CWKey switches on the CAT port for the amplifier on **COM1 at 4800 baud** (port and speed can be changed in ⚙ › Connection);
    - Flex: nothing to type, CWKey finds the radio on the network by itself (port 4992);
    - Icom: nothing to type, CWKey finds the USB cable's COM port by itself (chapter 7).
3. Press **Start**.

At the bottom of the window you find the names of the **donors** who support CWKey.

Everything you choose here can be changed later with the **⚙** button. To see this window again: **⚙ › Log & updates › First-run setup…**

### Language

CWKey speaks **Italian, English, Spanish, French, Russian and German**. In **⚙ › Station › Language** choose:

- **Automatic**: the language chosen in the installer; if there is none, the Windows or system language (English if it is not one of the six).
- **Italiano**, **English**, **Español**, **Français**, **Русский** or **Deutsch**: always that language.

The manual is available in the same six languages.

The new language applies **from the next start** of CWKey.

### The contribution window

![Contribution window](manual/en/v07-support.png)

CWKey is free. After you have used it for a while (more than 5 uses of the Contest button, or one month) the **voluntary contribution** window appears once: if you like CWKey you can send a small contribution with the **Contribute with PayPal (as you wish)** button, or just close it. With **Don't show again** it will not come back. It blocks nothing and the whole program works in any case. It can be opened again from **⚙ › Log & updates › Contribution window…** (chapter 25).

## 4. Connecting a SunSDR with ExpertSDR3 (TCI)

![Connections with a SunSDR](manual/en/ill-schema.png)

- **ExpertSDR3 ↔ CWKey (TCI, port 40001)**: the only link you really need. It carries receive audio, the IQ stream for the skimmer, frequency, mode and pitch. In the other direction CWKey sends the CW to transmit, the split (XIT) and the spots to draw on the panorama.
- **CWKey → Log4OM (UDP 2237)**: optional. The callsign you are working and the logged QSOs.
- **Log4OM → CWKey (telnet 7373)**: optional. DX cluster spots on the waterfall.
- **CWKey → other programs (telnet localhost:7300)**: optional. CWKey acts as a small DX cluster with the skimmer stations.

### Step 1 — Enable TCI in ExpertSDR3

1. In ExpertSDR3 open **Options › TCI**.
2. Tick **Enable**. The default port is **40001**: leave it, or note the one shown.
3. If CWKey runs on another computer, note the IP address of the ExpertSDR3 PC (for example `192.168.1.20`).

### Step 2 — Put the radio in CW

Choose **CW** mode (CWU or CWL) and a normal CW filter. CWKey reads frequency, mode and **pitch** by itself; the pitch comes from the centre of the receive filter.

### Step 3 — Choose the radio in CWKey

In the welcome window (or in **⚙ › Connection**) choose **SunSDR with ExpertSDR3 (TCI)**. If ExpertSDR3 runs on the same PC leave the address at `127.0.0.1`; otherwise type the IP from step 1. The port must match ExpertSDR3. Press **Save**.

### Step 4 — Check the dot

The **dot** at the top left shows the connection state:

| Dot | Meaning | What to do |
|---|---|---|
| **green** | radio connected and in CW | nothing, all is fine |
| **orange** | connected, but not in CW (or still waiting) | put the radio in CW |
| **red** | you are transmitting | — |
| **grey** | not connected | check TCI, address and port; with two PCs also the firewall |

When it is not connected, a sentence next to the dot says what to check. **Hover over it** for the full help.

### Step 5 — Try decoding and transmitting

1. Tune a CW station and bring it onto the **blue line** of the waterfall (ExpertSDR3 knob, or click its trace in the CWKey waterfall). After a couple of seconds the text appears.
2. Set low power or a dummy load. Type `TEST` in the bottom line and press **Enter**: the radio transmits and the text scrolls in orange. **Esc** or **Stop** stop at once.
3. If the amplifier or antenna relay switches late, increase **PTT → CW delay** in ⚙ › Connection (default 30 ms).

## 5. Connecting a SunSDR MB1 (TCI + CAT for the SPE amplifier)

The **MB1** connects to CWKey exactly like the other SunSDRs, through ExpertSDR3's **TCI** (chapter 4, steps 1–5). In addition CWKey has a **CAT port** that emulates a **Kenwood** radio on a serial **COM** port at the back of the MB1. It is for devices that read frequency and mode from a serial cable, above all **amplifiers** such as the **SPE Expert 1K or 1.5K**, which then change band by themselves when you change band in ExpertSDR3. The frequency comes from ExpertSDR3 through TCI and CWKey passes it to the COM port: no other program is needed.

![Connection with the MB1](manual/en/v07-set-mb1.png)

### Step 1 — The cable

Connect a COM port at the back of the MB1 to the amplifier's **CAT** socket with a **serial cable**. To find the port number in Windows: right-click **Start › Device Manager › Ports (COM & LPT)**.

### Step 2 — The settings in CWKey

1. Open **⚙ › Connection** and in **Radio type** choose **SunSDR MB1**.
2. Under the TCI connection the **Kenwood CAT on COM port (amplifier, MB1 only)** section appears:

| Setting | What it does | Default |
|---|---|---|
| **CAT port** | tick **on (emulates a Kenwood radio)** to open the port | on if you chose the MB1 in the welcome window |
| **COM port** | the port of the cable: COM1…COM4 and the others found on the PC | COM1 |
| **Speed (baud)** | 1200 to 115200; always 8 bits, no parity, 1 stop bit (8N1), no flow control | 4800 |
| **Emulated radio** | TS-2000 (ID019), TS-480 (ID020), TS-590S (ID021) or TS-590SG (ID023): pick the one the device expects | TS-2000 |
| **Automatic send** | sends the transmit frequency (`IF;` command; with split or XIT the VFO B one) continuously: every half second and at once on every change of frequency, mode or band, for devices that listen without asking | on |

3. Press **Save**: the port opens at once.

### Step 3 — The amplifier

In the amplifier's menu, for the CAT port you connected, choose **KENWOOD** and the **same speed** as in CWKey (for example 4800). Then change band in ExpertSDR3: the amplifier must follow.

### What the CAT port understands

CWKey answers the most used Kenwood commands: **FA** and **FB** (VFO A and B frequency), **IF** (full status), **MD** (mode), **ID** (model), **TX**/**RX**, **FT**/**FR** (transmit and receive VFO), **AI** (auto information), **KS** (CW speed), **KY** (CW text), **SM** (S-meter) and **PS** (power).

### If it does not work

- **The amplifier does not change band**: check that the CAT port is on and that COM port and speed match the amplifier, set to KENWOOD. The dot at the top must be green: without TCI no frequency arrives.
- **The port does not open**: another program is using it: close it, or pick another COM.
- **The COM number is not in the list**: check in Device Manager that Windows sees it; a USB-serial adapter shows up with its number once plugged in.
- **ExpertSDR3 shows SDR/PC/SPK greyed out** (no audio on the MB1): that is a PC audio driver problem, not CWKey. On Realtek boards install the classic Realtek HD driver and disable the monitor's Intel audio (Intel Display Audio).

## 6. Connecting a FlexRadio (SmartSDR)

CWKey connects to **FlexRadio 6000 and 8000 series** radios with **SmartSDR v3 or v4**, over the network, with the **SmartSDR API** (port 4992). Everything else in this manual applies to the Flex too; here are the setup and the differences. The procedures were tested on a **FLEX-8600** with **SmartSDR v4.2**.

![How CWKey connects to a FlexRadio](manual/en/ill-schema-flex.png)

### Step 1 — Prepare SmartSDR

1. Switch the radio on and open **SmartSDR** (or use the **Maestro**). It must stay open: CWKey works on its slices.
2. Put the slice you want to use in **CW**, usually the one with **TX** (red TX label).
3. Turn on **break-in** (QSK or semi break-in) in the CW panel: CWKey transmits with the radio's **CWX**, and without break-in CWX does not transmit.
4. Set your preferred **CW pitch** in SmartSDR: CWKey reads it from there.

The **SmartSDR DAX** program is not needed: CWKey asks the radio for audio and IQ directly over the network. If SmartSDR DAX is open it may hold **DAX channel 1**: close it, or choose channel **2** in ⚙.

### Step 2 — Allow CWKey through the Windows firewall (required)

Flex audio and IQ arrive over **UDP**. With the Windows network set to **Public** the firewall blocks them: the dot turns green but waterfall and skimmer stay empty.

![Allowing CWKey through the Windows firewall (simulated)](manual/en/ill-firewall.png)

1. Find **CWKey.exe**: right-click the CWKey icon › **Open file location**.
2. Press **Start**, type **Allow an app through Windows Firewall** and open it.
3. Press **Change settings**.
4. Press **Allow another app…** › **Browse…**, choose **CWKey.exe** and press **Add**.
5. In the list tick **both** boxes for **CWKey**: **Private** and **Public**.
6. Press **OK** and **restart CWKey**.

If Windows shows "Windows Defender Firewall has blocked some features" by itself, tick private **and** public networks and press **Allow access**.

### Step 3 — Choose the radio in CWKey

![Connection with a FlexRadio](manual/en/v07-set-flex.png)

Open **⚙ › Connection** and in **Radio type** choose **FlexRadio (SmartSDR)**:

| Setting | What it is for |
|---|---|
| **Radio address** | Leave it **empty**: CWKey finds the radio on the home network. Type the IP only if the radio is on another network or is not found. |
| **Port** | **4992**, the SmartSDR API port. Do not change it. |
| **Slice** | **Automatic (TX slice)** follows the slice with TX. Or choose a fixed slice from A to H. |
| **DAX channel** | The channel for the audio. The skimmer uses DAX IQ with the same number (1–4). If channel 1 is busy, use **2**. With **two operators** on the same radio each one picks **their own** number (see below). |

Press **Save**.

### Step 4 — Check the dot and try it

| Dot | With a Flex | What to do |
|---|---|---|
| **grey** | radio not found or SmartSDR not reachable | SmartSDR open? address in ⚙? firewall (step 2)? |
| **orange** | connected, but the slice is not in CW | put the slice in CW |
| **green** | connected and slice in CW | all fine |
| **red** | you are transmitting | — |

1. Tune a CW station: it shows in the waterfall with the text below.
2. Open the **Skimmer**: it uses **DAX IQ** and is centred on the **centre of the SmartSDR panorama**, not on the slice frequency.
3. Try transmitting with low power: if it does not transmit check **break-in**, the slice with the **red TX**, in **Settings › Radio Setup › TX** that **TX Inhibit** is off and the interlock (**TX REQ**) does not block, and that RF power is not zero. The delay between PTT and the first element is set in SmartSDR: **Settings › Radio Setup › TX › TX Delay**.

### Two operators on the same radio (multi-operator)

From 0.8 two operators can use **the same Flex**, each with their own PC, SmartSDR and CWKey (for example a multi-operator station with two positions, left and right), without one CWKey taking the IQ away from the other.

1. On each PC open **SmartSDR** and connect it to the radio: each position has its own panadapter and slice.
2. In SmartSDR give each panadapter a **different DAX IQ**: for example **1** to the left position and **2** to the right one.
3. In CWKey, on each PC, open **⚙ › Connection** and set **DAX channel** to the **same number** as your position's DAX IQ (left **1**, right **2**). Leave **Slice: Automatic**.
4. Press **Save**.

What CWKey does:

- it binds to the SmartSDR station **of its own PC** (it recognises it from the computer name), not to the other operator's;
- with **Slice: Automatic** it follows the slice of the panadapter that already has **your** DAX IQ;
- it **never moves** a panadapter that another program is already receiving: the other operator's skimmer keeps decoding.

If a CWKey takes the wrong channel, check that the two DAX numbers in ⚙ are different and match those of the panadapters in SmartSDR.

### Pile Up and split with the Flex

With the Flex, split is a **real transmit slice B** on the same panadapter, as when you press **SPLIT** in SmartSDR:

- **Pile Up on**: CWKey opens **VFO B** (slice B, in CW, with TX) **1 kHz above** slice A. Then you move it by clicking the Pile Up line or right-clicking the panorama (chapter 12).
- **Pile Up off**: CWKey closes slice B and transmit goes back to slice A, unless **XIT** is on.
- **XIT**: uses the same slice B, a few Hz away from A. Switching XIT off while Pile Up is on, slice B stays and goes back 1 kHz up.

With SunSDR and MB1 Pile Up works as before (ExpertSDR3 VFO B and SPLIT when you click the line).

### What is different with a Flex

| Function | SunSDR / MB1 (ExpertSDR3) | FlexRadio (SmartSDR) |
|---|---|---|
| Connection | TCI, port 40001 | SmartSDR API, port 4992, radio found automatically |
| Decoder audio | TCI audio stream | DAX stream over the network |
| Skimmer | TCI IQ stream | panorama DAX IQ (48, 96 or 192 kHz) |
| Transmit | ExpertSDR3 keyer | radio **CWX**, with break-in on |
| Pitch | from the receive filter | from the SmartSDR CW pitch |
| XIT / split | VFO B = VFO A + offset, SPLIT on | **transmit slice B** on the same panadapter |
| Pile Up on | VFO B only when you click the line | opens **slice B** 1 kHz up at once |
| Two operators | — | each with their own DAX IQ |
| PTT → CW delay | in CWKey ⚙ | in SmartSDR: TX Delay |
| Joined prosigns | all (`\|SK\|`, `\|KN\|`, `\|AR\|`, `\|BT\|`) | only `\|AR\|` and `\|BT\|` |
| Spots and 599s | on the ExpertSDR3 panorama | on the SmartSDR panadapter |
| CAT port for the amplifier | MB1 only | no |

## 7. Connecting an Icom IC-7610 or IC-7760 (USB)

CWKey connects to the **IC-7610** and the **IC-7760** with **two USB cables**, without audio cables, virtual sound cards or HDSDR:

- the **CI-V cable** carries frequency, mode, split, CW speed and pitch, and the **macros**, which the radio sends with its own keyer;
- the **IQ cable (USB 3.0)** carries the radio's IQ signal (1.92 MHz): from it CWKey makes **the decoder audio** and the **skimmer** at 48, 96 or 192 kHz.

![How CWKey connects to an Icom IC-7610 or IC-7760](manual/en/ill-schema-icom.png)

### Sockets and cables

| | IC-7610 | IC-7760 |
|---|---|---|
| **CI-V cable** (frequency, mode, macros) | **[USB 1]** socket on the back, USB A-B cable | **[USB B]** socket on the back of the **controller**, USB A-B cable |
| **IQ cable** (decoding and skimmer) | **[USB 2]** socket on the back, **USB 3.0 cable** | **[USB]** socket on the back of the **RF deck**, **USB 3.0 cable** |
| **PC port for IQ** | **USB 3.0** (usually blue), no hub | **USB 3.0**, no hub |
| **Factory CI-V address** | 98h | B2h |
| **Icom drivers** | "USB Driver" + "IC-7610 USB I/Q Package for HDSDR" | "USB Driver" + "IC-7760 USB I/Q Package for HDSDR" |

The IQ cable must be **USB 3.0** and go into a **USB 3.0 port** of the PC: over USB 2.0 the 1.92 MHz IQ does not get through. Icom advises against **USB hubs**: use a PC port and a short cable.

### Step 1 — Install the Icom drivers (before connecting the cables)

1. From the Icom website (Support › Downloads, look for your radio) download and install **USB Driver**: it creates the CI-V COM port.
2. Download and install the **USB I/Q Package for HDSDR** for your radio (**IC-7610** or **IC-7760**): it contains the **FTDI D3XX** driver for the IQ socket. CWKey **does not use HDSDR**: the package is needed only for the driver. If the installer asks for HDSDR, install it first (it is free).
3. Connect the cables **only after the installation has finished**, as Icom asks. On the IC-7760 **switch the controller off** before connecting or disconnecting the USB cable.
4. In **Device Manager**, under **Ports (COM & LPT)**, the radio's COM port appears (on the IC-7760 it is "IC-7760 Serial Port A (CI-V)").

### Step 2 — Prepare the radio

1. **MENU › SET › Connectors › CI-V**:
    - **CI-V USB Baud Rate** (IC-7760: **CI-V Baud Rate**): **Auto**;
    - **CI-V Address**: leave the factory one (**98h** IC-7610, **B2h** IC-7760). If you changed it, CWKey finds it anyway;
    - **CI-V Transceive**: **ON**;
    - **CI-V USB Echo Back** (IC-7760: **CI-V USB (A) Echo Back**): **OFF**.
2. Put the radio in **CW**.
3. Turn on **break-in**: **BK-IN** button on **SEMI** or **FULL**. Without break-in the radio does not go into transmit by itself with the macros.
4. The delay between PTT and the first element and the pitch are set **in the radio** (BK-IN Delay, CW Pitch): CWKey reads the pitch and the keyer speed from the radio.

### Step 3 — Choose the radio in CWKey

![⚙ › Connection with an Icom](manual/en/v08-set-icom.png)

In the welcome window, or in **⚙ › Connection › Radio type**, choose **Icom IC-7610 / IC-7760 (USB)**:

| Setting | What it is for |
|---|---|
| **USB port** | Leave **Automatic (I find it)**: CWKey tries the COM ports and the speeds and uses the one where the radio answers. From the CI-V address it also recognises the model (98h IC-7610, B2h IC-7760). Pick a COM port by hand only if you want to fix it. |

Press **Save**.

### Step 4 — Check and try it

| Dot | With an Icom | What to do |
|---|---|---|
| **grey** | radio not found on the COM ports | CI-V cable in the right socket? "USB Driver" installed? port used by another program? |
| **orange** | connected, but the radio is not in CW | put the radio in CW |
| **green** | connected and in CW | all fine |
| **red** | you are transmitting | — |

Hover over the frequency at the top: it shows the model found and the port, for example "IC-7610 via CI-V COM5 115200".

1. Tune a CW station: it shows in the waterfall with the text below. **The decoder audio comes from the IQ cable**: without the USB 3.0 cable CWKey controls the radio and sends the macros, but does not decode.
2. Open the **Skimmer**: it centres on the **Main receiver frequency** and covers 48, 96 or 192 kHz. When you move the VFO the panorama **stays still** and the decoded stations stay in the list; it re-centres only when the VFO leaves the panorama. The last few kHz at both edges are not used, because the signal reduced from 1.92 MHz drops there.
3. Try transmitting with low power: the macros go out with the radio's keyer. If it does not transmit check **BK-IN** (SEMI or FULL) and CW mode.
4. **Close HDSDR** if it is open: the IQ socket can be used by **one program at a time**.

### What is different with an Icom

| Function | SunSDR / MB1 (ExpertSDR3) | Icom IC-7610 / IC-7760 |
|---|---|---|
| Connection | TCI, port 40001 | CI-V on the USB cable's COM port, found automatically |
| Decoder audio | TCI audio stream | made from the **IQ** at the VFO frequency |
| Skimmer | TCI IQ stream | 1.92 MHz IQ from the USB 3.0 socket, reduced to 48/96/192 kHz |
| Transmit | ExpertSDR3 keyer | **radio keyer** (CI-V text, 30 characters at a time), with BK-IN on |
| Pitch and speed | from ExpertSDR3 | read from the radio |
| XIT / split | VFO B = VFO A + offset, SPLIT on | the radio's **SPLIT**; the red **B TX** line sits on the transmit frequency the radio reports |
| PTT → CW delay | in CWKey ⚙ | in the radio (BK-IN Delay) |
| Joined prosigns | all | all (`\|SK\|`, `\|KN\|`, `\|AR\|`, `\|BT\|`) |
| Spots and 599s | on the ExpertSDR3 panorama | in CWKey only (the radio does not take spots) |

### Windows, Linux and macOS

The Icom IQ packages are **for Windows**. On Linux and macOS CI-V works through the USB cable's serial port, while IQ needs FTDI's **libftd3xx** library (ftdichip.com) installed on the system. On Windows the FTDI library is already inside CWKey and is used if the system has none.

**IC-7760**: it uses the same IQ socket and the same commands as the IC-7610 (Icom "IC-7760 I/Q Output Reference Guide"); the CI-V address (B2h) and the sockets are different. CWKey has been tested on real IC-7610 and IC-7760 radios.

## 8. Connecting a Hermes Lite 2, ANAN or Red Pitaya with Thetis (TCI)

CWKey also works with **OpenHPSDR** radios: **Hermes Lite 2** (HL2 and HL2+), **ANAN** (Apache Labs) and **Red Pitaya** (with HPSDR-compatible firmware). CWKey does not drive the radio directly: **Thetis** does, and CWKey connects to the **Thetis TCI server**, just as with ExpertSDR3. You keep Thetis with everything it has; CWKey adds decoding, the skimmer, Pile Up, Contest and the macros.

> Tried on a **Hermes Lite 2 with Thetis**: connection, decoding, skimmer and transmit. Not yet tried with ANAN, Red Pitaya or other TCI programs: if something does not work, send the log file (chapter 24).

### What you need

- **Thetis 2.10.3.13 or newer**. Only from that version does Thetis send **audio** (decoder) and the **IQ stream** (skimmer) over TCI and accept **CW macros** (transmit). Older versions only do radio control over TCI.
- For the Hermes Lite 2 the HL2 build of Thetis is normally used (for example the one maintained by MI0BOT): check in its release notes that it has audio and IQ over TCI.
- **Only one program drives the radio**: the OpenHPSDR protocol allows one "master" on the HL2, and that is Thetis. CWKey only talks to Thetis, so the two do not fight.

### Step 1 — Turn on the TCI server in Thetis

1. In Thetis open **Setup** and find the **TCI Server** section (in recent versions under **Serial/Network/Midi CAT › Network**; the name may differ slightly between versions).
2. Turn the server on. The Thetis port is usually **50001**. If another TCI server uses 50001 on the same PC (for example a recent ExpertSDR3), choose another port, for example 50051.
3. Tick **TCI emulate ExpertSDR3** (already ticked in new installs from Thetis 2.10.3.14): Thetis then behaves like ExpertSDR3 and CWKey gets everything it expects.
4. If CWKey runs on another PC, the server must listen on the PC's network address, not only on `127.0.0.1`.

### Step 2 — Put the radio in CW

In Thetis choose **CWU** or **CWL** and a normal CW filter. CWKey takes the pitch from the centre of the receive filter that Thetis reports: leave **Pitch from the radio** ticked.

### Step 3 — Choose the radio in CWKey

In the welcome window (or in **⚙ › Connection**) choose **Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI)**. The port switches to **50001** by itself; the address is `127.0.0.1` if Thetis is on the same PC. **Receiver** 1 is Thetis RX1, 2 is RX2. Press **Save**. The dot has the same colours as with a SunSDR (chapter 4); when it is not connected, hover over the sentence next to it for the Thetis checklist.

All other settings are the same as for the SunSDR (chapter 17), except **Allow CWKey to move the panorama centre**, which works with ExpertSDR3 only.

### Step 4 — Try receiving, the skimmer and transmitting

1. Tune a CW station in Thetis: the trace and the text appear in CWKey.
2. Turn on the skimmer: CWKey asks Thetis for the IQ stream at the bandwidth chosen in ⚙ (48, 96 or 192 kHz). If callsigns appear **mirrored** (a station above shows up below), tick **Inverted spectrum (swap I and Q)** in ⚙ › Skimmer & spots.
3. With low power or a dummy load, type `TEST` and press **Enter**: CWKey transmits with the TCI CW macros, which Thetis accepts from 2.10.3.13. If nothing goes out, check CW (break-in, keyer) in Thetis.

### Messages in the log

| Message | What it means |
|---|---|
| "TCI: audio arriving (…)" / "TCI: IQ stream arriving (…)" | Thetis is sending audio / IQ: all is fine |
| "Thetis did not send "ready": starting with the state received" | normal with some versions; CWKey carries on by itself |
| "Thetis does not report the IQ centre (DDS): using the VFO frequency" | the skimmer assumes VFO A as centre. With CTUN on in Thetis (panorama away from the VFO) skimmer frequencies may be offset: bring the panorama back to the VFO |
| "TCI: no audio from Thetis…" / "no IQ stream…" | Thetis is too old or "emulate ExpertSDR3" is not ticked |

### Other programs with a TCI server

For **deskHPSDR**, **piHPSDR**, **Quisk**, **AetherSDR** or another program with a TCI server choose **Other program with a TCI server** and enter its port (often 50001). CWKey uses only standard TCI commands; how much works depends on what each program sends. The log messages above show what arrives.

## 9. The CWKey window at a glance

![The window with numbers](manual/en/v07-ann-decode.png)

| No. | Button or area | What it is for |
|---|---|---|
| 1 | **Disconnect / Connect** | Closes or reopens the link with the radio without closing CWKey. Below it, the **"Connected" LED** (lit green with the radio connected, grey otherwise) and the **radio model** CWKey found. |
| 2 | **Dot, frequency and mode** | Connection state (chapter 4) and VFO A frequency. **SPLIT** shows when split is on, **TX** while transmitting. |
| 3 | **XIT** with **⌃ ⌄** arrows | Small transmit split for pile-ups, up to ±50 Hz. Click the badge: on/off. Arrows or wheel: ±10 Hz. Shift + wheel: ±1 Hz. Right-click: change the sign. Chapter 12. |
| 4 | **WPM, ratio, S/N** | Speed of the received station, dash/dot ratio and signal-to-noise in dB. Without a signal it shows the pitch. |
| 5 | **Decode / Skimmer / Macro** | The three tabs of the program. |
| 6 | **◐ 📌 © ⚙** | ◐ background transparency; 📌 always on top (blue = on); © credits and updates; ⚙ settings. When a new version is out the green **⬆** button appears too. |
| 7 | **Waterfall** | The signal over time, from left (past) to right (now). Scale on the left in audio Hz. |
| 8 | **Blue line (pitch)** | Where the decoder listens. Click another trace: the radio brings it here. |
| 9 | **Letters under the marks** | Each letter under the marks that produced it: white when certain, grey while DeepCW works on it. |
| 10 | **Callsigns on the right** | Green the decoded ones, light blue with ◆ the DX cluster ones. |
| 11 | **DX Alert · Pile Up · Contest** | The buttons of the three modes (chapters 12, 13, 14). In the skimmer they sit next to 48/96/192 kHz. |
| 12 | **☀ (slider)** | How white the strong signals get in the waterfall. |
| 13 | **Cluster · AFC · ● Rec · ✕ Clear** | Cluster: cluster spots on/off. AFC: VFO auto-centering. ● Rec: saves the last minute of audio. ✕ Clear (Ctrl + Del): clears the screen. |
| 14 | **Decoded text** | Callsigns in the database are **orange**: one click copies them into the Callsign box. Double-click a word: check with cty.dat. |
| 15 | **F1 … F8** | The macros. Holding Shift they show the second bank. With Contest on they become the contest macros. |
| 16 | **Text line** | Type and press **Enter** to transmit. |
| 17 | **Callsign** | The station you are working. On its left it shows whether it is **already worked** ("other band", "DUPE"), and the colour says the same. |
| 18 | **WPM** with **⌃ ⌄** arrows | Your transmit speed: arrows or wheel, ±1 WPM. |
| 19 | **Log QSO · Stop** | Log QSO (Ctrl + Enter): logs the QSO. Stop (or Esc): stops transmitting at once. |

The **grey edge** between waterfall and text can be dragged with the mouse to make the waterfall taller or shorter.

<div class="pb"></div>

# Part 2 — Operating modes

CWKey has two main screens, **Decode** and **Skimmer**, and three modes that switch on with a button and can be used together:

| Mode | Button | When to use it | Colour when on |
|---|---|---|---|
| **Decode** | **Decode** tab | normal QSOs: you listen to one station and decode it | blue tab |
| **Skimmer** | **Skimmer** tab | see who is on the whole band | blue tab |
| **Pile Up** | **Pile Up** | working a DX listening in split ("UP") | **red** |
| **Contest** | **Contest** | contests: Enter does everything, contest macros and serials | **blue** |
| **DX Alert** | **DX Alert** | waiting for one particular DX and being told | **yellow**, blinks when it shows up |

## 10. Decode mode: listening to and decoding one station

This is the everyday screen: you listen to a station, read it and answer.

![Decode mode](manual/en/v07-decode.png)

### Step by step

1. Press the **Decode** tab at the top.
2. **Bring the station onto the blue line**: turn the radio knob, or **click its trace** in the waterfall. The radio moves and puts that signal on the pitch.
3. After about 2 seconds the text appears under the waterfall and in the text area. Grey letters turn white when DeepCW is sure.
4. At the top you read the station's **speed** (WPM), the dash/dot ratio and the signal-to-noise.
5. The station's **callsign** is orange when it is in the database: **one click** and it goes into the Callsign box at the bottom.
6. Answer with the macros (chapter 15) and log with **Log QSO** (chapter 16).

### The waterfall

![The waterfall explained](manual/en/ill-cascata.png)

The waterfall is **horizontal**: time runs from left to right and audio frequency is vertical. So the letters sit right under the dots and dashes that produced them. In 0.7 the background is cleaner and the signals sharper; it is graphics only and does not change decoding.

| What you do | What happens |
|---|---|
| **Click a trace** | the radio goes to that signal and brings it onto the blue line |
| **Wheel** | scrolling speed (top right: how many seconds it covers) |
| **Ctrl + wheel** | intensity |
| **Shift + wheel** | how white the strong signals get (like the ☀ slider) |
| **Drag the grey edge below** | taller or shorter waterfall |

### The callsign: three ways to get it

The **Callsign** box at the bottom is the heart of the QSO: the macros use it for `{CALL}`, Log QSO records it and Log4OM receives it at once.

1. **One click on an orange callsign** in the text: that callsign, and only that, goes into the box.

![One click on an orange callsign](manual/en/scp-click.png)

2. **Double-click any word**: CWKey checks it with **cty.dat**. If it is a valid callsign it goes into the box and the country with ✓ shows at the top; if not (for example "CQ", "TEST", "5NN") a red notice says why.

![Valid callsign](manual/en/dclick-ok.png)

3. **By hand**: type it into the box. The text is centred and bold.

Next to the box CWKey tells you whether the station is **already in your log** (cwkey.adi file): nothing if it is new, "**other band**" if you worked it on another band, "**DUPE**" if you already worked it on this band. The callsign colour changes too (by default green new, yellow other band, grey dupe; change them in ⚙ › Display).

### XIT: the small split for pile-ups

![XIT off (top) and on (bottom)](manual/en/v07-xit.png)

1. **Click the XIT badge**: it turns on (blue) and the radio goes to **SPLIT**. Another click turns it off (grey). The badge always stays in the same place.
2. **⌃ arrow** or **wheel up** over the badge: +10 Hz. **⌄ arrow** or **wheel down**: −10 Hz. The wheel works over the whole badge, without clicking it.
3. **Shift + wheel**: ±1 Hz, for fine tuning.
4. **Right-click** the badge: changes the sign (+20 ↔ −20).
5. The maximum is ±50 Hz.

With a SunSDR or an MB1 the XIT is a **real split**: CWKey puts **VFO B** a few Hz away from VFO A and turns on ExpertSDR3's SPLIT. You listen on A, your call goes out on B, and when you turn the knob B follows A. With a **Flex** CWKey uses the **slice XIT**.

### The other buttons in the row under the waterfall

- **Cluster**: shows or hides the DX cluster callsigns (light blue with ◆).
- **AFC**: auto-centering. When on, CWKey moves the VFO to keep the signal on the pitch. Off by default: the decoder follows the station by itself.
- **● Rec**: saves the **last minute of audio** to a WAV file in Documents › CWKey. Useful to send the developer a signal that does not decode well.
- **✕ Clear** (Ctrl + Del): clears the text and the letters under the waterfall.

### Frequency change

When you turn the knob or change band (at least 300 Hz, once the knob stops) the screen clears by itself. If you go to a signal the skimmer was already following, the screen starts with the text the skimmer had decoded. Clicks on the waterfall do not clear. It can be turned off in ⚙ › Decoding › Frequency change.

## 11. Skimmer mode: the whole band at a glance

The skimmer decodes **all** the CW signals in the received band while you keep working. It uses the radio's IQ stream (48, 96 or 192 kHz).

![Skimmer with numbers](manual/en/v07-ann-skimmer.png)

| No. | Button or area | What it is for |
|---|---|---|
| 1 | **48 kHz · 96 kHz · 192 kHz** | Width of the band the skimmer watches. One click and it restarts with the new width. More band = more CPU. |
| 2 | **DX Alert** | The DX you are waiting for (chapter 14). Yellow with the callsign; blinks when it is decoded. |
| 3 | **Pile Up** | Pile Up mode, red when on (chapter 12). |
| 4 | **Contest** | Contest mode, blue when on (chapter 13). |
| 5 | **Status line** | How many stations were found, the width and how many signals are decoded with DeepCW. |
| 6 | **CQ only · New only** | CQ only: only stations calling CQ or TEST. New only: only callsigns never worked or worked on another band (no dupes). |
| 7 | **Skimmer ON** | Turns the skimmer on and off. It stays on in Decode and Macro too. |
| 8 | **Band panorama** | Spectrum with frequencies and signals. Click: listen on VFO A. Right-click: transmit in split on VFO B. Wheel: zoom. |
| 9 | **Red (1) and orange (2) arrows** | Last and previous "599/5NN" decoded (with Pile Up on). |
| 10 | **Empty light-blue arrow "next?"** | Where the DX will probably listen next. |
| 11 | **Pile Up line** | With Pile Up on: DX, previous, last, direction and next (chapter 12). |
| 12 | **Frequency** | Frequency of each signal. |
| 13 | **Callsign** | The recognised callsign, coloured from your log (green new, yellow other band, grey dupe). |
| 14 | **Country** | The country prefix; hover for the name. |
| 15 | **CQ** | Light-blue label when the station calls CQ or TEST. |
| 16 | **WPM** | Speed of that station. |
| 17 | **Text** | What the station is sending, updated continuously. |
| 18 | **F1 … F8** | The macros, from the skimmer too (here the contest ones, because Contest is on). |

### Step by step

1. Press the **Skimmer** tab. The skimmer turns on by itself and after a few seconds the rows appear.
2. Choose the width with **48 / 96 / 192 kHz**. With a SunSDR it is centred on the radio frequency; with a Flex on the centre of the SmartSDR panorama.
3. If you want fewer rows, turn on **CQ only** (only stations calling) and/or **New only** (only stations new for you).
4. **Double-click a row**: the radio goes to that station and CWKey switches to Decode, with the text the skimmer had already read at the top.

![From the skimmer to Decode](manual/en/from-skimmer.png)

5. The skimmer keeps working in the background when you go back to Decode. To stop it press **Skimmer ON**.

### Hidden rows: noise and beacons

The skimmer **does not show** rows that are almost certainly noise: scattered single letters, only very short elements (E, I, T, S…), the same snippet repeated forever (a carrier: "ESIESIESI"), and from 0.7 also **the same block repeated identically with no callsign in it**. That is what **automatic beacons** do: they always repeat the same message, and with FSK beacons the other tone comes out as random letters, but always the same. A real CQ, which contains the callsign, stays.

### The band panorama

The panorama has a shaded background, a trace with a light glow and a grid on the scale ticks. **Wheel** over the panorama: zoom in and out (the point under the mouse stays put). **Click**: the radio listens there (VFO A). **Right-click**: you transmit there in split (VFO B; with a Flex in the slice XIT, up to ±99 kHz).

### Spots on the ExpertSDR3 or SmartSDR panorama

![CWKey spots on ExpertSDR3 (simulated)](manual/en/ill-panorama.png)

CWKey can draw its results **right on the radio's panorama**:

- the **callsigns decoded** by the skimmer as spots (green by default);
- the **last 599** as "599-CALL" (red by default) and the **previous** one (orange).

A click on the spot in ExpertSDR3 or SmartSDR takes the radio to that station. Where to show them and the colours are chosen in ⚙ › Skimmer & spots (chapters 17–20).

## 12. Pile Up mode: working a DX in split

In DX pile-ups the DX transmits on one frequency and listens to the callers a little higher ("UP"), each time on a different frequency. CWKey helps in two ways: with the **XIT** for a tight split (a few Hz, chapter 10) and with **Pile Up** mode for a wide split.

![Pile Up mode in the skimmer](manual/en/v07-skimmer-pileup.png)

### How it works

The skimmer also decodes the callers. The station sending "599" or "5NN" is the one the DX **has just worked**: so that is where the DX was listening. With the last two frequencies CWKey works out where the DX is going.

From 0.7 Pile Up is switched on **by hand only**: CWKey works for you when you ask, with no false alarms.

### Step by step

1. Tune the DX and open the **Skimmer** tab. Pick a width that also covers the split (48 kHz is almost always enough).
2. Press **Pile Up**: it turns **red** and stays on until you press it again.
3. Under the panorama **one single line** appears, for example:
    `PILE UP · previous 7027.40 · last 7028.50 · ↑ UP +1.10 kHz · next ≈ 7029.60`
    - **previous** and **last**: the frequencies of the last two 599s;
    - **↑ UP** or **↓ DOWN** with the offset: which way the DX is moving and by how much;
    - **next ≈**: where it will probably listen next.
    Until it has heard any 599 the line says "listening: no 599 decoded yet". If you put the DX in **DX Alert**, its callsign and frequency also appear at the start of the line.
4. On the panorama: the **red arrow (1)** is the last 599, the **orange one (2)** the previous one, the **empty light-blue arrow "next?"** the probable next one. The **599** button, next to Contest, switches this function on or off: off, no arrows, no 599 spots on the radio and no 599 analysis.
5. **Click the Pile Up line**: your transmit (VFO B, split) goes to the "next" frequency. Or **right-click the panorama** wherever you prefer.
6. Call with **F2** (your callsign) and watch the decoder: if the DX answers you see your callsign in the text.
7. At the end of the pile-up press **Pile Up** again to turn it off, and turn split off.

**With a Flex** switching Pile Up on opens **VFO B** in SmartSDR at once (a transmit slice 1 kHz up), and switching it off closes slice B by itself (chapter 6). **With an Icom** split uses the unselected VFO and the radio's SPLIT, as with the SunSDR.

### SPLIT button and TX line (from 1.2)

Next to **XIT** there is the **SPLIT** button. It lights up when split is on in the radio, even if you turned it on from the radio.

- **Press it to turn split on**: the transmit frequency (VFO B) stays where you put it with a right-click on the skimmer, if it is within 20 kHz; otherwise it goes **1 kHz up** from the receive frequency.
- **Press it again to turn split off**: XIT goes off too.
- With split on, a **red line** under the frequency shows the transmit frequency and the offset, for example `TX 14027.50 · UP 2.50` (`DOWN` when you transmit below).
- Left-click on the skimmer or the waterfall: receive. Right-click: transmit.

![SPLIT button on and TX line](manual/it/v12-split.png)

![How to read the 599 arrows](manual/en/ill-pileup.png)

CWKey also recognises the DX's most common patterns: **fixed**, **going up**, **going down**, **back and forth** (as in this example).

![The DX goes back and forth](manual/en/v07-599-pattern.png)

## 13. Contest mode: Enter, contest macros and serial numbers

In a contest speed counts. With the **Contest** button on, the **Enter** key in the callsign box does almost everything.

![Contest mode](manual/en/v07-decode-contest.png)

### What changes with Contest on

- The **Contest** button is blue.
- **F1–F8** and **Shift + F1–F8** become the **contest macros**, which you write in **⚙ › Contest** (chapters 17–20). The normal macros stay saved and come back when you turn Contest off.
- **Enter** in the callsign box sends the right macro.
- `{NR}`, the **serial number**, is sent with three digits (001, 002…) and goes up **only after logging**.
- If you want, **cut numbers**: 0 → T and 9 → N (007 → TT7).

### The Enter flow

| Situation | Press Enter and CWKey sends | Contest macro |
|---|---|---|
| Callsign box **empty** | the **CQ** | F1 (default `CQ TEST {MYCALL} {MYCALL}`) |
| You typed the **callsign** | the **exchange** | F2 (default `{CALL} 5NN {NR}`) |
| They answered, press Enter again | **TU**, the QSO is **logged by itself** and the serial goes up | F3 (default `TU {MYCALL}`) |

### Step by step for a contest

1. In **⚙ › Contest** press **Reset to 001** to start again from 001, and choose whether to use **cut numbers**.
2. Check the **contest macros** (they can be changed, chapters 17–20). Press **Save**.
3. Press **Contest** under the waterfall: it turns blue.
4. Click in the **Callsign** box and press **Enter**: the CQ goes out.
5. When someone answers, type their callsign. While you type, a **suggestion** from your log and the database appears next to the box (in grey), and a red **DUPE** notice if you already worked them on this band.

![Callsign half typed: the suggestion](manual/en/v07-contest-partial.png)

![Station already worked: DUPE](manual/en/v07-contest-dupe.png)

6. Press **Enter**: the exchange goes out (`{CALL} 5NN 007`).
7. When they have sent their report, press **Enter** again: **TU** goes out, the QSO goes to the log (Log4OM and cwkey.adi) and the serial goes up to 008. The box empties, ready for the next one.
8. For repeats use the keys: for example **F6 AGN?**, **F7 NR?**, **F8 CALL?**, **Shift + F1 NR** (`{NR} {NR}`).
9. At the end of the contest turn **Contest** off: the normal macros come back.

### Default contest macros

| Key | Name | Text |
|---|---|---|
| F1 | CQ | `CQ TEST {MYCALL} {MYCALL}` |
| F2 | Exchange | `{CALL} 5NN {NR}` |
| F3 | TU | `TU {MYCALL}` |
| F4 | (your callsign) | `{MYCALL}` |
| F5 | His call | `{CALL}` |
| F6 | AGN? | `AGN?` |
| F7 | NR? | `NR?` |
| F8 | CALL? | `CL?` |
| Shift + F1 | NR | `{NR} {NR}` |
| Shift + F2 | 5NN | `5NN {NR}` |
| Shift + F3 | QRZ? | `QRZ? {MYCALL}` |
| Shift + F4 | R | `R` |
| Shift + F5 … F8 | (free) | fill them as you like |

## 14. DX Alert: get notified when a DX shows up

Waiting for a DXpedition or a rare station? Type its callsign in **DX Alert** and CWKey tells you as soon as it decodes it, **anywhere in the skimmer panorama**.

![DX Alert: the callsign to look for](manual/en/v07-dxalert.png)

### Step by step

1. Press **DX Alert** (under the waterfall, or in the skimmer next to 48/96/192 kHz).
2. A small window opens: type the DX callsign (for example `9A44A`) and press **OK**.
3. The button turns **yellow** and shows **DX Alert 9A44A**.
4. Make sure the skimmer is on (**Skimmer ON**): it is the skimmer that looks for the DX across the band.
5. **When CWKey decodes the DX** for the first time, anywhere on the panorama:
    - the **DX Alert button blinks** yellow;
    - in the skimmer its **callsign blinks** red and white in the **callsign column** (the decoded text does not blink).
6. **Double-click its row**: the radio goes to the DX and switches to Decode.
7. If you also turn on **Pile Up**, the Pile Up line shows the DX and its frequency, and the DX's own 599s are not counted as callers.
8. To change DX press **DX Alert** again and type another callsign. To turn it off, delete the callsign and press **OK**: the button goes grey again.

Blinking continues while the DX is heard; if it is not decoded for two minutes it stops and the button stays steady yellow.

![The DX callsign blinks in the column](manual/en/v07-skimmer-pileup-b.png)

## 15. Transmitting and macros

At the bottom are the **F1–F8** keys, the text line, the **Callsign** box, the **WPM** speed, **Log QSO** and **Stop**.

- **Text line**: type and press **Enter** to transmit.
- **Speed**: **⌃ ⌄** arrows above and below the number, or the **wheel** over the WPM box: ±1 WPM per click or notch.
- **Esc** or **Stop**: stops transmitting at once.
- **F1…F8**: first bank. **Shift + F1…F8**: second bank. Holding Shift, the keys show the names of the second bank.
- The transmitted text scrolls in **orange** under the received text, in step with what goes on the air. Right-click the orange line to clear it.

### Default normal macros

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

### Editing the normal macros

![Macro tab](manual/en/v07-macro.png)

1. Press the **Macro** tab.
2. Each row has the **name** (what you read on the key) and the **text** to send. In the text you see the real words: your callsign instead of `{MYCALL}`, "CALL" instead of `{CALL}`, "SERIAL" instead of `{NR}`.
3. Hold **Shift** to see and edit the second bank.

![Macro tab, second bank](manual/en/v07-macro-shift.png)

4. Press **Save** to keep the changes, or **Cancel** to leave everything as it was. Either way you go back to the previous screen.

The contest macros are edited in **⚙ › Contest** instead (chapters 17–20).

### What you can write in macros

| Write | Becomes |
|---|---|
| `{MYCALL}` | your callsign |
| `{CALL}` | the callsign in the box at the bottom |
| `{RST}` | the report (usually 599) |
| `{NR}` | the three-digit serial number (with cut numbers if on, only with Contest on) |
| `{NAME}` | your name |
| `\|SK\|` `\|KN\|` `\|AR\|` `\|BT\|` | prosigns with joined letters (with a Flex only AR and BT) |
| `>` | from that point **+2 WPM** |
| `<` | from that point **−2 WPM** |

![Speed with > and <](manual/en/ill-speed.png)

With `>` and `<` you speed up or slow down part of a macro; at the end the speed goes back to the base one. Example: `5NN >TU<` sends "5NN" at normal speed and "TU" 2 WPM faster.

### A normal QSO step by step

1. **Hear the station**: bring it onto the blue line (click its trace or double-click in the skimmer).
2. **Get the callsign**: one click on the orange callsign (or double-click the word).
3. **Answer** with **F5** (Answer). If there is a pile-up turn on the **XIT** first.
4. **Send the report** with **F6** (Report) or, in a quick QSO, with **F3** (599 TU).
5. **Log** with **Ctrl + Enter** (Log QSO) and press **Log**.
6. **Sign off** with **F4** (TU 73 SK).

## 16. Log QSO, Log4OM and DX cluster

### Log QSO

**Log QSO** (or **Ctrl + Enter**) opens the QSO window with callsign, frequency, reports, name and times. Check and press **Log**: the QSO goes to Log4OM (if on) and is always appended to the file **Documents › CWKey › cwkey.adi**, which any logger can import. In Contest mode the QSO is logged by itself with the third Enter.

![Log QSO](manual/en/logqso.png)

### Log4OM

CWKey talks to Log4OM with the same UDP protocol as **WSJT-X and JTDX**.

1. In Log4OM open **Settings › Program Configuration › Software Integration › Connections**.
2. Add (if not already there) an **UDP inbound** connection of type **JT_MESSAGE** on port **2237**, enable it and save.
3. In CWKey › ⚙ › Log & updates leave **UDP send** on, format "like WSJT-X/JTDX", address `127.0.0.1`, port `2237`.

The callsign you type or click also shows in Log4OM, which looks up the station. With another logger choose the "plain ADIF text" format or import the .adi file.

### DX cluster on the waterfall

CWKey shows the **DX cluster** callsigns on the waterfall and on the skimmer panorama too, light blue with ◆:

- **With Log4OM**: in Log4OM's cluster settings enable the internal **Cluster server** and enter its port in ⚙ › Skimmer & spots › DX cluster (default 7373, address `127.0.0.1`).
- **With a network cluster**: enter the node's address and telnet port; the login is your callsign.

The **Cluster** button under the waterfall turns the spots on and off; they stay valid for 20 minutes. In the other direction CWKey is a small cluster: Log4OM and other programs can connect to `telnet://localhost:7300` and receive the skimmer stations.

<div class="pb"></div>

# Part 3 — Settings, radio by radio

The **⚙** button at the top right opens the settings. They are split into **seven tabs**, in this order: Station, Connection, Display, Decoding, Skimmer & spots, Contest, Log & updates. The window is sized for the largest tab and does not scroll. At the bottom are **Save** (keeps the changes) and **Cancel** (leaves everything as it was). Colours show at once while you choose them; Cancel puts them back.

**Each chapter of this part is for one radio** and lists all the settings, tab by tab, as they apply to that radio: read only the chapter for yours.

## 17. Settings for SunSDR with ExpertSDR3 (TCI)

All the ⚙ settings with a SunSDR (SunSDR2 DX, PRO, QRP) connected through ExpertSDR3's TCI (chapter 4).

### Station

![⚙ › Station](manual/en/v07-set-station.png)

| Setting | What it does | Default |
|---|---|---|
| **Lingua / Language / Idioma** | Automatic (installer or system language), Italiano, English, Español, Français, Русский or Deutsch. Applies from the next start. | Automatic |
| **My callsign** | Your callsign: used in macros for `{MYCALL}`, in the log and in the cluster login. | — |
| **My zones (CQ, ITU)** | Detected from the callsign; change them only if you are in a different zone from your prefix. | from the callsign |
| **My name** | Used in macros for `{NAME}`. | — |
| **Report** | Used in macros for `{RST}`. | 599 |

### Connection

![⚙ › Connection (SunSDR)](manual/en/v07-set-radio.png)

| Setting | What it does | Default |
|---|---|---|
| **Radio type** | SunSDR with ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) or Icom IC-7610 / IC-7760 (USB). The rows below change with the radio. | SunSDR |
| **Address** | Where ExpertSDR3 runs: `127.0.0.1` on the same PC, otherwise its IP. | 127.0.0.1 |
| **Port** | The TCI port, the same as in ExpertSDR3 › Options › TCI. | 40001 |
| **Receiver (TRX)** | Which ExpertSDR3 receiver to use, numbered as in ExpertSDR3 (1 = the first, 2 = the second). | 1 |
| **PTT → CW delay (ms)** | Wait between switching to transmit and the first element, for amplifier and antenna relays. | 30 |

### Display

![⚙ › Display](manual/en/v07-set-look.png)

| Setting | What it does | Default |
|---|---|---|
| **Waterfall intensity** | How bright the waterfall is. Also Ctrl + wheel on the waterfall. | 50 |
| **White of strong signals** | Towards the left very strong signals stay green and do not dazzle. Also Shift + wheel or the ☀ slider. | 40 |
| **Interface zoom** | Enlarges the whole window: Automatic, 100 %…250 %. Also Ctrl + "+", Ctrl + "−", Ctrl + 0. | Automatic |
| **Font** | Font of the decoded text, the skimmer list, the macro keys and the transmit line. A monospaced one keeps the columns aligned. | monospace |
| **Decode size** | Size of the decoded text (8–48). | 15 |
| **Skimmer size** | Size of the skimmer list (8–36). | 12 |
| **Macro button size** | Size of the labels on F1–F8 (8–28). | 11 |
| **Text colour** | Decoded text and skimmer list: white, green, yellow, amber and more. Orange callsigns stay orange. | white |
| **Background colour** | The window background: black, charcoal, dark grey, slate grey, medium grey, midnight blue, dark blue, navy blue, teal, dark green, forest green, dark purple, dark burgundy, dark brown. The ◐ transparency applies to this colour. | black |
| **Large text** | One tick for those who see poorly: larger, bold letters and callsigns, taller waterfall, text at least 22 and skimmer at least 16. | off |
| **Colours from my log** | Colours callsigns from your cwkey.adi file (read once at startup; every logged QSO is added at once). | on |
| **Never worked** | Colour of new callsigns. | green |
| **Worked on another band** | Colour of callsigns already worked on another band. | yellow |
| **Dupe (this band)** | Colour of callsigns already worked on this band. | grey |

**Colours show at once**: when you pick a colour the main window takes it immediately, so you see whether you like it. **Save** keeps it, **Cancel** (or closing the window) puts back the previous one.

![Large text](manual/en/v07-bigtext.png)

### Decoding

![⚙ › Decoding](manual/en/v07-set-decode.png)

| Setting | What it does | Default |
|---|---|---|
| **Engine** | Ticked = **DeepCW** (neural network, far fewer errors, about 2 s delay). Unticked = **classic** (immediate, less robust). | DeepCW |
| **Pitch from the radio** | Reads the pitch from the ExpertSDR3 receive filter or from the SmartSDR CW pitch. Leave it on. | on |
| **CW pitch (Hz)** | The pitch to use when "Pitch from the radio" is off (200–1500). | 600 |
| **Automatic lock** | The decoder follows the station even a few tens of Hz off. Leave it on. | on |
| **Threshold (classic)** | Classic engine only: sensitivity (0.25–0.75). | 0.45 |
| **Auto-centering (AFC)** | Moves the VFO to keep the signal on the pitch. Off: the decoder follows by itself. Also with the AFC button. | off |
| **Fixed RX speed (classic)** | Classic only; 0 = automatic. | 0 |
| **Frequency change** | Clears the screen when you turn the knob or change band (at least 300 Hz). | on |
| **Callsign database** | The MASTER.SCP, MASTER.DTA or SCP.DB file to use. Empty = the one inside CWKey. With the database known callsigns turn orange and the skimmer fixes callsigns off by one dot or dash. | empty |

### Skimmer & spots

![⚙ › Skimmer & spots](manual/en/v07-set-skim.png)

| Setting | What it does | Default |
|---|---|---|
| **Bandwidth** | 48, 96 or 192 kHz. The same as the buttons in the skimmer. | 48 kHz |
| **Detection threshold (dB)** | How far a signal must stand out of the noise to be decoded (4–20). Higher = fewer weak signals, less CPU. | 5 |
| **Signals with DeepCW** | How many of the strongest signals to decode with the neural network (each about 0.6 % of one core). | 48 |
| **Inverted spectrum** | Swaps I and Q, if the spectrum arrives upside down. | off |
| **ExpertSDR3 centre** | "Allow CWKey to move the panorama centre": a hand appears on the skimmer strip and dragging moves the ExpertSDR3 centre, for example to start the 48 kHz skimmer at 14.000. The VFO does not change; a click without dragging tunes as always. | off |
| **Decoded callsigns** | Where to show callsigns: on CWKey only, on ExpertSDR3/SmartSDR only, or on both. | both |
| **Last and previous 599** | Where to show the 599 arrows: on CWKey only, on the radio only, or on both. | both |
| **Spot colour on ExpertSDR3 / SmartSDR** | Colour of the callsigns on the radio panorama. Font and size are set by the radio program. | green |
| **Last 599 colour** / **Previous 599 colour** | Colours of the two 599s on the radio panorama. | red / orange |
| **Spots to logging programs** | CWKey's small DX cluster, Telnet server on localhost. | on |
| **Telnet port** | The port of that server. | 7300 |
| **Cluster** | Shows the DX cluster spots on the waterfall (also with the Cluster button). | off |
| **Address** (cluster) | `127.0.0.1` = Log4OM on this PC, or the address of a DX cluster node. | 127.0.0.1 |
| **Telnet port** (cluster) | The cluster port (Log4OM: its Cluster server port). | 7373 |

The skimmer **hides noise rows by itself**: when QRM is read as random letters (many `*` and `<HH>`, or almost only E, I, T, S, H, N, 5) the row is not shown, so the list holds only real stations.

### Contest

![⚙ › Contest](manual/en/v07-set-contest.png)

| Setting | What it does | Default |
|---|---|---|
| **Serial number** | The next number sent with `{NR}`, with three digits (001…; after 999 it becomes 1000). Goes up by one for every QSO logged with Contest on. | 1 |
| **New contest** | The **Reset to 001** button puts the number back to 001. | — |
| **Cut numbers** | In the serial 0 → T and 9 → N (007 → TT7). Only for `{NR}` with Contest on. 599 becomes 5NN only if you write it that way in the macro. | on |
| **Contest macros** | Two columns: on the left **F1–F8**, on the right **Shift + F1–F8** (⇧). For each key the name and the text. With the Contest button on they replace the normal macros. | see chapter 13 |
| **Add to the message** | The **+ the other station's call** and **+ serial number** buttons insert "CALL" or "SERIAL" where you are typing. | — |

Under the macros is a reminder of the flow: **Enter with Contest on: F1 CQ, then F2 exchange, then F3 TU and log the QSO.** Press **Save** to keep the macros.

### Log & updates

![⚙ › Log & updates](manual/en/v07-set-log.png)

| Setting | What it does | Default |
|---|---|---|
| **UDP send** | Sends the QSO to the logging program (Log4OM). | on |
| **Format** | Like WSJT-X/JTDX (Logged ADIF), like WSJT-X (QSO Logged) or plain ADIF text. | WSJT-X/JTDX |
| **Address** | Where the logging program runs. | 127.0.0.1 |
| **UDP port** | The port of the Log4OM connection. | 2237 |
| **ADIF file** | The file every QSO is appended to. Empty = Documents › CWKey › cwkey.adi. | empty |
| **Updates** | Checks GitHub at startup and every 2 hours for a new version. | on |
| **Log for the developer** | **Open the log folder** opens the folder with the log files; **Copy report** copies version, system, radio and the last log lines to the clipboard (chapter 24). | — |
| **Show again** | **First-run setup…** reopens the welcome window; **Contribution window…** reopens the contribution window. | — |

<div class="pb"></div>

## 18. Settings for SunSDR MB1

All the ⚙ settings with the SunSDR MB1: ExpertSDR3's TCI like the other SunSDRs, plus the CAT port for the amplifier (chapter 5).

### Station

![⚙ › Station](manual/en/v07-set-station.png)

| Setting | What it does | Default |
|---|---|---|
| **Lingua / Language / Idioma** | Automatic (installer or system language), Italiano, English, Español, Français, Русский or Deutsch. Applies from the next start. | Automatic |
| **My callsign** | Your callsign: used in macros for `{MYCALL}`, in the log and in the cluster login. | — |
| **My zones (CQ, ITU)** | Detected from the callsign; change them only if you are in a different zone from your prefix. | from the callsign |
| **My name** | Used in macros for `{NAME}`. | — |
| **Report** | Used in macros for `{RST}`. | 599 |

### Connection

![⚙ › Connection (SunSDR MB1)](manual/en/v07-set-mb1.png)

| Setting | What it does | Default |
|---|---|---|
| **Radio type** | SunSDR with ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) or Icom IC-7610 / IC-7760 (USB). The rows below change with the radio. | SunSDR |
| **Address** | Where ExpertSDR3 runs: `127.0.0.1` on the same PC, otherwise its IP. | 127.0.0.1 |
| **Port** | The TCI port, the same as in ExpertSDR3 › Options › TCI. | 40001 |
| **Receiver (TRX)** | Which ExpertSDR3 receiver to use, numbered as in ExpertSDR3 (1 = the first, 2 = the second). | 1 |
| **CAT port** | Turns on the Kenwood CAT port for the amplifier. | on if MB1 chosen at welcome |
| **COM port** | The serial port of the cable to the amplifier. | COM1 |
| **Speed (baud)** | 1200…115200, 8N1, no flow control. Same as the amplifier. | 4800 |
| **Emulated radio** | TS-2000, TS-480, TS-590S or TS-590SG. | TS-2000 |
| **Automatic send** | Sends the transmit frequency continuously (every half second and at once on every change), without waiting to be asked. | on |
| **PTT → CW delay (ms)** | Wait between switching to transmit and the first element, for amplifier and antenna relays. | 30 |

### Display

![⚙ › Display](manual/en/v07-set-look.png)

| Setting | What it does | Default |
|---|---|---|
| **Waterfall intensity** | How bright the waterfall is. Also Ctrl + wheel on the waterfall. | 50 |
| **White of strong signals** | Towards the left very strong signals stay green and do not dazzle. Also Shift + wheel or the ☀ slider. | 40 |
| **Interface zoom** | Enlarges the whole window: Automatic, 100 %…250 %. Also Ctrl + "+", Ctrl + "−", Ctrl + 0. | Automatic |
| **Font** | Font of the decoded text, the skimmer list, the macro keys and the transmit line. A monospaced one keeps the columns aligned. | monospace |
| **Decode size** | Size of the decoded text (8–48). | 15 |
| **Skimmer size** | Size of the skimmer list (8–36). | 12 |
| **Macro button size** | Size of the labels on F1–F8 (8–28). | 11 |
| **Text colour** | Decoded text and skimmer list: white, green, yellow, amber and more. Orange callsigns stay orange. | white |
| **Background colour** | The window background: black, charcoal, dark grey, slate grey, medium grey, midnight blue, dark blue, navy blue, teal, dark green, forest green, dark purple, dark burgundy, dark brown. The ◐ transparency applies to this colour. | black |
| **Large text** | One tick for those who see poorly: larger, bold letters and callsigns, taller waterfall, text at least 22 and skimmer at least 16. | off |
| **Colours from my log** | Colours callsigns from your cwkey.adi file (read once at startup; every logged QSO is added at once). | on |
| **Never worked** | Colour of new callsigns. | green |
| **Worked on another band** | Colour of callsigns already worked on another band. | yellow |
| **Dupe (this band)** | Colour of callsigns already worked on this band. | grey |

**Colours show at once**: when you pick a colour the main window takes it immediately, so you see whether you like it. **Save** keeps it, **Cancel** (or closing the window) puts back the previous one.

![Large text](manual/en/v07-bigtext.png)

### Decoding

![⚙ › Decoding](manual/en/v07-set-decode.png)

| Setting | What it does | Default |
|---|---|---|
| **Engine** | Ticked = **DeepCW** (neural network, far fewer errors, about 2 s delay). Unticked = **classic** (immediate, less robust). | DeepCW |
| **Pitch from the radio** | Reads the pitch from the ExpertSDR3 receive filter or from the SmartSDR CW pitch. Leave it on. | on |
| **CW pitch (Hz)** | The pitch to use when "Pitch from the radio" is off (200–1500). | 600 |
| **Automatic lock** | The decoder follows the station even a few tens of Hz off. Leave it on. | on |
| **Threshold (classic)** | Classic engine only: sensitivity (0.25–0.75). | 0.45 |
| **Auto-centering (AFC)** | Moves the VFO to keep the signal on the pitch. Off: the decoder follows by itself. Also with the AFC button. | off |
| **Fixed RX speed (classic)** | Classic only; 0 = automatic. | 0 |
| **Frequency change** | Clears the screen when you turn the knob or change band (at least 300 Hz). | on |
| **Callsign database** | The MASTER.SCP, MASTER.DTA or SCP.DB file to use. Empty = the one inside CWKey. With the database known callsigns turn orange and the skimmer fixes callsigns off by one dot or dash. | empty |

### Skimmer & spots

![⚙ › Skimmer & spots](manual/en/v07-set-skim.png)

| Setting | What it does | Default |
|---|---|---|
| **Bandwidth** | 48, 96 or 192 kHz. The same as the buttons in the skimmer. | 48 kHz |
| **Detection threshold (dB)** | How far a signal must stand out of the noise to be decoded (4–20). Higher = fewer weak signals, less CPU. | 5 |
| **Signals with DeepCW** | How many of the strongest signals to decode with the neural network (each about 0.6 % of one core). | 48 |
| **Inverted spectrum** | Swaps I and Q, if the spectrum arrives upside down. | off |
| **ExpertSDR3 centre** | "Allow CWKey to move the panorama centre": a hand appears on the skimmer strip and dragging moves the ExpertSDR3 centre, for example to start the 48 kHz skimmer at 14.000. The VFO does not change; a click without dragging tunes as always. | off |
| **Decoded callsigns** | Where to show callsigns: on CWKey only, on ExpertSDR3/SmartSDR only, or on both. | both |
| **Last and previous 599** | Where to show the 599 arrows: on CWKey only, on the radio only, or on both. | both |
| **Spot colour on ExpertSDR3 / SmartSDR** | Colour of the callsigns on the radio panorama. Font and size are set by the radio program. | green |
| **Last 599 colour** / **Previous 599 colour** | Colours of the two 599s on the radio panorama. | red / orange |
| **Spots to logging programs** | CWKey's small DX cluster, Telnet server on localhost. | on |
| **Telnet port** | The port of that server. | 7300 |
| **Cluster** | Shows the DX cluster spots on the waterfall (also with the Cluster button). | off |
| **Address** (cluster) | `127.0.0.1` = Log4OM on this PC, or the address of a DX cluster node. | 127.0.0.1 |
| **Telnet port** (cluster) | The cluster port (Log4OM: its Cluster server port). | 7373 |

The skimmer **hides noise rows by itself**: when QRM is read as random letters (many `*` and `<HH>`, or almost only E, I, T, S, H, N, 5) the row is not shown, so the list holds only real stations.

### Contest

![⚙ › Contest](manual/en/v07-set-contest.png)

| Setting | What it does | Default |
|---|---|---|
| **Serial number** | The next number sent with `{NR}`, with three digits (001…; after 999 it becomes 1000). Goes up by one for every QSO logged with Contest on. | 1 |
| **New contest** | The **Reset to 001** button puts the number back to 001. | — |
| **Cut numbers** | In the serial 0 → T and 9 → N (007 → TT7). Only for `{NR}` with Contest on. 599 becomes 5NN only if you write it that way in the macro. | on |
| **Contest macros** | Two columns: on the left **F1–F8**, on the right **Shift + F1–F8** (⇧). For each key the name and the text. With the Contest button on they replace the normal macros. | see chapter 13 |
| **Add to the message** | The **+ the other station's call** and **+ serial number** buttons insert "CALL" or "SERIAL" where you are typing. | — |

Under the macros is a reminder of the flow: **Enter with Contest on: F1 CQ, then F2 exchange, then F3 TU and log the QSO.** Press **Save** to keep the macros.

### Log & updates

![⚙ › Log & updates](manual/en/v07-set-log.png)

| Setting | What it does | Default |
|---|---|---|
| **UDP send** | Sends the QSO to the logging program (Log4OM). | on |
| **Format** | Like WSJT-X/JTDX (Logged ADIF), like WSJT-X (QSO Logged) or plain ADIF text. | WSJT-X/JTDX |
| **Address** | Where the logging program runs. | 127.0.0.1 |
| **UDP port** | The port of the Log4OM connection. | 2237 |
| **ADIF file** | The file every QSO is appended to. Empty = Documents › CWKey › cwkey.adi. | empty |
| **Updates** | Checks GitHub at startup and every 2 hours for a new version. | on |
| **Log for the developer** | **Open the log folder** opens the folder with the log files; **Copy report** copies version, system, radio and the last log lines to the clipboard (chapter 24). | — |
| **Show again** | **First-run setup…** reopens the welcome window; **Contribution window…** reopens the contribution window. | — |

<div class="pb"></div>

## 19. Settings for FlexRadio (SmartSDR)

All the ⚙ settings with a FlexRadio 6000 or 8000 series and SmartSDR (chapter 6).

### Station

![⚙ › Station](manual/en/v07-set-station.png)

| Setting | What it does | Default |
|---|---|---|
| **Lingua / Language / Idioma** | Automatic (installer or system language), Italiano, English, Español, Français, Русский or Deutsch. Applies from the next start. | Automatic |
| **My callsign** | Your callsign: used in macros for `{MYCALL}`, in the log and in the cluster login. | — |
| **My zones (CQ, ITU)** | Detected from the callsign; change them only if you are in a different zone from your prefix. | from the callsign |
| **My name** | Used in macros for `{NAME}`. | — |
| **Report** | Used in macros for `{RST}`. | 599 |

### Connection

![⚙ › Connection (FlexRadio)](manual/en/v07-set-flex.png)

| Setting | What it does | Default |
|---|---|---|
| **Radio type** | SunSDR with ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) or Icom IC-7610 / IC-7760 (USB). The rows below change with the radio. | SunSDR |
| **Radio address** | Empty = CWKey finds the radio on the network. Type the IP only if it is not found. | empty |
| **Port** | The SmartSDR API port. | 4992 |
| **Slice** | Automatic (the one with TX) or a fixed slice from A to H. | Automatic |
| **DAX channel** | The DAX channel for the audio; the skimmer uses DAX IQ with the same number (1–4). With two operators on the same radio, each their own. | 1 |
| **PTT → CW delay (ms)** | With a Flex the delay is set in SmartSDR: Settings › Radio Setup › TX › TX Delay. | in SmartSDR |

### Display

![⚙ › Display](manual/en/v07-set-look.png)

| Setting | What it does | Default |
|---|---|---|
| **Waterfall intensity** | How bright the waterfall is. Also Ctrl + wheel on the waterfall. | 50 |
| **White of strong signals** | Towards the left very strong signals stay green and do not dazzle. Also Shift + wheel or the ☀ slider. | 40 |
| **Interface zoom** | Enlarges the whole window: Automatic, 100 %…250 %. Also Ctrl + "+", Ctrl + "−", Ctrl + 0. | Automatic |
| **Font** | Font of the decoded text, the skimmer list, the macro keys and the transmit line. A monospaced one keeps the columns aligned. | monospace |
| **Decode size** | Size of the decoded text (8–48). | 15 |
| **Skimmer size** | Size of the skimmer list (8–36). | 12 |
| **Macro button size** | Size of the labels on F1–F8 (8–28). | 11 |
| **Text colour** | Decoded text and skimmer list: white, green, yellow, amber and more. Orange callsigns stay orange. | white |
| **Background colour** | The window background: black, charcoal, dark grey, slate grey, medium grey, midnight blue, dark blue, navy blue, teal, dark green, forest green, dark purple, dark burgundy, dark brown. The ◐ transparency applies to this colour. | black |
| **Large text** | One tick for those who see poorly: larger, bold letters and callsigns, taller waterfall, text at least 22 and skimmer at least 16. | off |
| **Colours from my log** | Colours callsigns from your cwkey.adi file (read once at startup; every logged QSO is added at once). | on |
| **Never worked** | Colour of new callsigns. | green |
| **Worked on another band** | Colour of callsigns already worked on another band. | yellow |
| **Dupe (this band)** | Colour of callsigns already worked on this band. | grey |

**Colours show at once**: when you pick a colour the main window takes it immediately, so you see whether you like it. **Save** keeps it, **Cancel** (or closing the window) puts back the previous one.

![Large text](manual/en/v07-bigtext.png)

### Decoding

![⚙ › Decoding](manual/en/v07-set-decode.png)

| Setting | What it does | Default |
|---|---|---|
| **Engine** | Ticked = **DeepCW** (neural network, far fewer errors, about 2 s delay). Unticked = **classic** (immediate, less robust). | DeepCW |
| **Pitch from the radio** | Reads the pitch from the ExpertSDR3 receive filter or from the SmartSDR CW pitch. Leave it on. | on |
| **CW pitch (Hz)** | The pitch to use when "Pitch from the radio" is off (200–1500). | 600 |
| **Automatic lock** | The decoder follows the station even a few tens of Hz off. Leave it on. | on |
| **Threshold (classic)** | Classic engine only: sensitivity (0.25–0.75). | 0.45 |
| **Auto-centering (AFC)** | Moves the VFO to keep the signal on the pitch. Off: the decoder follows by itself. Also with the AFC button. | off |
| **Fixed RX speed (classic)** | Classic only; 0 = automatic. | 0 |
| **Frequency change** | Clears the screen when you turn the knob or change band (at least 300 Hz). | on |
| **Callsign database** | The MASTER.SCP, MASTER.DTA or SCP.DB file to use. Empty = the one inside CWKey. With the database known callsigns turn orange and the skimmer fixes callsigns off by one dot or dash. | empty |

### Skimmer & spots

![⚙ › Skimmer & spots](manual/en/v10-set-skim-flex.png)

| Setting | What it does | Default |
|---|---|---|
| **Bandwidth** | 48, 96 or 192 kHz. The same as the buttons in the skimmer. | 48 kHz |
| **Detection threshold (dB)** | How far a signal must stand out of the noise to be decoded (4–20). Higher = fewer weak signals, less CPU. | 5 |
| **Signals with DeepCW** | How many of the strongest signals to decode with the neural network (each about 0.6 % of one core). | 48 |
| **Inverted spectrum** | Swaps I and Q, if the spectrum arrives upside down. | off |
| **Decoded callsigns** | Where to show callsigns: on CWKey only, on ExpertSDR3/SmartSDR only, or on both. | both |
| **Last and previous 599** | Where to show the 599 arrows: on CWKey only, on the radio only, or on both. | both |
| **Spot colour on ExpertSDR3 / SmartSDR** | Colour of the callsigns on the radio panorama. Font and size are set by the radio program. | green |
| **Last 599 colour** / **Previous 599 colour** | Colours of the two 599s on the radio panorama. | red / orange |
| **Spots to logging programs** | CWKey's small DX cluster, Telnet server on localhost. | on |
| **Telnet port** | The port of that server. | 7300 |
| **Cluster** | Shows the DX cluster spots on the waterfall (also with the Cluster button). | off |
| **Address** (cluster) | `127.0.0.1` = Log4OM on this PC, or the address of a DX cluster node. | 127.0.0.1 |
| **Telnet port** (cluster) | The cluster port (Log4OM: its Cluster server port). | 7373 |

The skimmer **hides noise rows by itself**: when QRM is read as random letters (many `*` and `<HH>`, or almost only E, I, T, S, H, N, 5) the row is not shown, so the list holds only real stations.

### Contest

![⚙ › Contest](manual/en/v07-set-contest.png)

| Setting | What it does | Default |
|---|---|---|
| **Serial number** | The next number sent with `{NR}`, with three digits (001…; after 999 it becomes 1000). Goes up by one for every QSO logged with Contest on. | 1 |
| **New contest** | The **Reset to 001** button puts the number back to 001. | — |
| **Cut numbers** | In the serial 0 → T and 9 → N (007 → TT7). Only for `{NR}` with Contest on. 599 becomes 5NN only if you write it that way in the macro. | on |
| **Contest macros** | Two columns: on the left **F1–F8**, on the right **Shift + F1–F8** (⇧). For each key the name and the text. With the Contest button on they replace the normal macros. | see chapter 13 |
| **Add to the message** | The **+ the other station's call** and **+ serial number** buttons insert "CALL" or "SERIAL" where you are typing. | — |

Under the macros is a reminder of the flow: **Enter with Contest on: F1 CQ, then F2 exchange, then F3 TU and log the QSO.** Press **Save** to keep the macros.

### Log & updates

![⚙ › Log & updates](manual/en/v07-set-log.png)

| Setting | What it does | Default |
|---|---|---|
| **UDP send** | Sends the QSO to the logging program (Log4OM). | on |
| **Format** | Like WSJT-X/JTDX (Logged ADIF), like WSJT-X (QSO Logged) or plain ADIF text. | WSJT-X/JTDX |
| **Address** | Where the logging program runs. | 127.0.0.1 |
| **UDP port** | The port of the Log4OM connection. | 2237 |
| **ADIF file** | The file every QSO is appended to. Empty = Documents › CWKey › cwkey.adi. | empty |
| **Updates** | Checks GitHub at startup and every 2 hours for a new version. | on |
| **Log for the developer** | **Open the log folder** opens the folder with the log files; **Copy report** copies version, system, radio and the last log lines to the clipboard (chapter 24). | — |
| **Show again** | **First-run setup…** reopens the welcome window; **Contribution window…** reopens the contribution window. | — |

<div class="pb"></div>

## 20. Settings for Icom IC-7610 / IC-7760

All the ⚙ settings with an Icom IC-7610 or IC-7760 connected over USB (chapter 7).

### Station

![⚙ › Station](manual/en/v07-set-station.png)

| Setting | What it does | Default |
|---|---|---|
| **Lingua / Language / Idioma** | Automatic (installer or system language), Italiano, English, Español, Français, Русский or Deutsch. Applies from the next start. | Automatic |
| **My callsign** | Your callsign: used in macros for `{MYCALL}`, in the log and in the cluster login. | — |
| **My zones (CQ, ITU)** | Detected from the callsign; change them only if you are in a different zone from your prefix. | from the callsign |
| **My name** | Used in macros for `{NAME}`. | — |
| **Report** | Used in macros for `{RST}`. | 599 |

### Connection

![⚙ › Connection (Icom)](manual/en/v08-set-icom.png)

| Setting | What it does | Default |
|---|---|---|
| **Radio type** | SunSDR with ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR) or Icom IC-7610 / IC-7760 (USB). The rows below change with the radio. | SunSDR |
| **USB port** | **Automatic**: CWKey tries the COM ports and uses the one where the radio answers (it finds speed and CI-V address by itself). Or pick the CI-V cable's COM port. | Automatic |
| **PTT → CW delay (ms)** | With an Icom the delay is set in the radio (BK-IN Delay). | in the radio |

### Display

![⚙ › Display](manual/en/v07-set-look.png)

| Setting | What it does | Default |
|---|---|---|
| **Waterfall intensity** | How bright the waterfall is. Also Ctrl + wheel on the waterfall. | 50 |
| **White of strong signals** | Towards the left very strong signals stay green and do not dazzle. Also Shift + wheel or the ☀ slider. | 40 |
| **Interface zoom** | Enlarges the whole window: Automatic, 100 %…250 %. Also Ctrl + "+", Ctrl + "−", Ctrl + 0. | Automatic |
| **Font** | Font of the decoded text, the skimmer list, the macro keys and the transmit line. A monospaced one keeps the columns aligned. | monospace |
| **Decode size** | Size of the decoded text (8–48). | 15 |
| **Skimmer size** | Size of the skimmer list (8–36). | 12 |
| **Macro button size** | Size of the labels on F1–F8 (8–28). | 11 |
| **Text colour** | Decoded text and skimmer list: white, green, yellow, amber and more. Orange callsigns stay orange. | white |
| **Background colour** | The window background: black, charcoal, dark grey, slate grey, medium grey, midnight blue, dark blue, navy blue, teal, dark green, forest green, dark purple, dark burgundy, dark brown. The ◐ transparency applies to this colour. | black |
| **Large text** | One tick for those who see poorly: larger, bold letters and callsigns, taller waterfall, text at least 22 and skimmer at least 16. | off |
| **Colours from my log** | Colours callsigns from your cwkey.adi file (read once at startup; every logged QSO is added at once). | on |
| **Never worked** | Colour of new callsigns. | green |
| **Worked on another band** | Colour of callsigns already worked on another band. | yellow |
| **Dupe (this band)** | Colour of callsigns already worked on this band. | grey |

**Colours show at once**: when you pick a colour the main window takes it immediately, so you see whether you like it. **Save** keeps it, **Cancel** (or closing the window) puts back the previous one.

![Large text](manual/en/v07-bigtext.png)

### Decoding

![⚙ › Decoding](manual/en/v07-set-decode.png)

| Setting | What it does | Default |
|---|---|---|
| **Engine** | Ticked = **DeepCW** (neural network, far fewer errors, about 2 s delay). Unticked = **classic** (immediate, less robust). | DeepCW |
| **Pitch from the radio** | Reads the pitch from the ExpertSDR3 receive filter or from the SmartSDR CW pitch. Leave it on. | on |
| **CW pitch (Hz)** | The pitch to use when "Pitch from the radio" is off (200–1500). | 600 |
| **Automatic lock** | The decoder follows the station even a few tens of Hz off. Leave it on. | on |
| **Threshold (classic)** | Classic engine only: sensitivity (0.25–0.75). | 0.45 |
| **Auto-centering (AFC)** | Moves the VFO to keep the signal on the pitch. Off: the decoder follows by itself. Also with the AFC button. | off |
| **Fixed RX speed (classic)** | Classic only; 0 = automatic. | 0 |
| **Frequency change** | Clears the screen when you turn the knob or change band (at least 300 Hz). | on |
| **Callsign database** | The MASTER.SCP, MASTER.DTA or SCP.DB file to use. Empty = the one inside CWKey. With the database known callsigns turn orange and the skimmer fixes callsigns off by one dot or dash. | empty |

### Skimmer & spots

![⚙ › Skimmer & spots](manual/en/v10-set-skim-icom.png)

| Setting | What it does | Default |
|---|---|---|
| **Bandwidth** | 48, 96 or 192 kHz. The same as the buttons in the skimmer. | 48 kHz |
| **Detection threshold (dB)** | How far a signal must stand out of the noise to be decoded (4–20). Higher = fewer weak signals, less CPU. | 5 |
| **Signals with DeepCW** | How many of the strongest signals to decode with the neural network (each about 0.6 % of one core). | 48 |
| **Inverted spectrum** | Swaps I and Q, if the spectrum arrives upside down. | off |
| **Decoded callsigns** | Where to show callsigns: on CWKey only, on ExpertSDR3/SmartSDR only, or on both. | both |
| **Last and previous 599** | Where to show the 599 arrows: on CWKey only, on the radio only, or on both. | both |
| **Spot colour on ExpertSDR3 / SmartSDR** | Colour of the callsigns on the radio panorama. Font and size are set by the radio program. | green |
| **Last 599 colour** / **Previous 599 colour** | Colours of the two 599s on the radio panorama. | red / orange |
| **Spots to logging programs** | CWKey's small DX cluster, Telnet server on localhost. | on |
| **Telnet port** | The port of that server. | 7300 |
| **Cluster** | Shows the DX cluster spots on the waterfall (also with the Cluster button). | off |
| **Address** (cluster) | `127.0.0.1` = Log4OM on this PC, or the address of a DX cluster node. | 127.0.0.1 |
| **Telnet port** (cluster) | The cluster port (Log4OM: its Cluster server port). | 7373 |

The skimmer **hides noise rows by itself**: when QRM is read as random letters (many `*` and `<HH>`, or almost only E, I, T, S, H, N, 5) the row is not shown, so the list holds only real stations.

With an Icom the spots stay in CWKey only: the radio does not show them, so the choices for the radio panorama have no effect.

### Contest

![⚙ › Contest](manual/en/v07-set-contest.png)

| Setting | What it does | Default |
|---|---|---|
| **Serial number** | The next number sent with `{NR}`, with three digits (001…; after 999 it becomes 1000). Goes up by one for every QSO logged with Contest on. | 1 |
| **New contest** | The **Reset to 001** button puts the number back to 001. | — |
| **Cut numbers** | In the serial 0 → T and 9 → N (007 → TT7). Only for `{NR}` with Contest on. 599 becomes 5NN only if you write it that way in the macro. | on |
| **Contest macros** | Two columns: on the left **F1–F8**, on the right **Shift + F1–F8** (⇧). For each key the name and the text. With the Contest button on they replace the normal macros. | see chapter 13 |
| **Add to the message** | The **+ the other station's call** and **+ serial number** buttons insert "CALL" or "SERIAL" where you are typing. | — |

Under the macros is a reminder of the flow: **Enter with Contest on: F1 CQ, then F2 exchange, then F3 TU and log the QSO.** Press **Save** to keep the macros.

### Log & updates

![⚙ › Log & updates](manual/en/v07-set-log.png)

| Setting | What it does | Default |
|---|---|---|
| **UDP send** | Sends the QSO to the logging program (Log4OM). | on |
| **Format** | Like WSJT-X/JTDX (Logged ADIF), like WSJT-X (QSO Logged) or plain ADIF text. | WSJT-X/JTDX |
| **Address** | Where the logging program runs. | 127.0.0.1 |
| **UDP port** | The port of the Log4OM connection. | 2237 |
| **ADIF file** | The file every QSO is appended to. Empty = Documents › CWKey › cwkey.adi. | empty |
| **Updates** | Checks GitHub at startup and every 2 hours for a new version. | on |
| **Log for the developer** | **Open the log folder** opens the folder with the log files; **Copy report** copies version, system, radio and the last log lines to the clipboard (chapter 24). | — |
| **Show again** | **First-run setup…** reopens the welcome window; **Contribution window…** reopens the contribution window. | — |

<div class="pb"></div>

# Part 4 — More

## 21. Transparent window, background colour and zoom

![CWKey transparent over the panorama (simulated)](manual/en/ill-trasparenza.png)

CWKey is designed to sit **over** ExpertSDR3 or SmartSDR without hiding them.

- **Background colour**: **black** by default. Choose among 14 dark colours in ⚙ › Display; you see it at once.
- **◐**: sets the background **transparency**, on the colour you chose. Click: one step (15 %) more transparent; after the minimum it goes back to opaque. Wheel over ◐: more or less transparent. Text, letters and buttons stay solid.
- **📌**: keeps the window **always on top** (blue = on).
- **Zoom**: hold **Ctrl** and press **+** to enlarge everything, **−** to shrink, **0** to go back to normal (on the Mac also **Cmd**). Or ⚙ › Display › Interface zoom.

Window position and size are remembered.

## 22. Shortcuts and mouse

| Key or gesture | What it does |
|---|---|
| F1…F8 | first-bank macros (with Contest on: contest macros) |
| Shift + F1…F8 | second-bank macros |
| Enter in the text line | sends the typed text |
| Enter in the Callsign box (Contest on) | CQ, then exchange, then TU and log |
| Esc | stops transmitting |
| Ctrl + Enter | Log QSO |
| Ctrl + Del | clears the decode screen |
| Ctrl + "+" / "−" / 0 | enlarge / shrink / normal size |
| Click on the waterfall | the radio goes to that signal |
| Wheel on the waterfall | speed (Ctrl: intensity, Shift: white) |
| Click on the XIT badge | XIT on / off |
| ⌃ ⌄ arrows or wheel on XIT | ±10 Hz (Shift + wheel: ±1 Hz) |
| Right-click on XIT | changes the split sign |
| ⌃ ⌄ arrows or wheel on WPM | ±1 WPM |
| Click on the skimmer panorama | listen on VFO A |
| Right-click on the panorama | transmit in split on VFO B |
| Wheel on the panorama | zoom |
| Click on the Pile Up line | transmit on the "next" frequency |
| Double-click a skimmer row | goes to that station and opens Decode |
| Click an orange callsign | copies it into the Callsign box |
| Double-click a word | checks it with cty.dat and copies it if it is a callsign |
| Right-click the orange TX line | clears the transmit history |
| Wheel or click on ◐ | background transparency |

## 23. Common problems

- **SunSDR or MB1: the dot stays grey**: ExpertSDR3's TCI is not enabled, or address and port in ⚙ › Connection are wrong (the port must match ExpertSDR3, usually 40001). With two PCs also check the firewall.
- **The dot is orange**: the radio is not in CW, or ExpertSDR3 has not sent its state yet.
- **Nothing decodes**: the signal must be close to the blue line. Save the audio with **● Rec** and send it.
- **Letters arrive late**: normal with DeepCW (about 2 s). For an immediate answer choose the classic engine.
- **The first dot is cut when transmitting**: increase **PTT → CW delay** (with a Flex the TX Delay in SmartSDR).
- **The skimmer slows the PC down**: use 48 kHz, raise the detection threshold or lower the signals with DeepCW.
- **A station I hear is missing in the skimmer**: it may be below the detection threshold, or it is a beacon or a repeated line without a callsign (chapter 11). Turn off CQ only and New only.
- **MB1: the amplifier does not change band**: see chapter 5, "If it does not work".
- **The QSO does not reach Log4OM**: check the UDP 2237 JT_MESSAGE connection in Log4OM and "UDP send" in CWKey. The QSO is in the .adi file anyway.
- **No cluster callsigns**: Log4OM Cluster server enabled, port in ⚙ and **Cluster** button on.
- **No spots on ExpertSDR3 or SmartSDR**: in ⚙ › Skimmer & spots choose the radio or "both", and keep the skimmer on.
- **Contest: the serial does not go up**: it goes up only after logging, with Contest on (third Enter or Log QSO).
- **Contest: the wrong macros go out**: with Contest on the ⚙ › Contest macros are used; turn Contest off for the normal ones.
- **DX Alert does not blink**: the skimmer must be on and the DX must be inside the watched band (48/96/192 kHz).
- **The program is in English but I want Italian**: choose Italiano in ⚙ › Station and restart.
- **Flex: grey dot**: SmartSDR open and connected? Try typing the radio IP in ⚙. Check the firewall (chapter 6).
- **Flex: green dot but empty waterfall and skimmer**: the firewall blocks UDP. Follow step 2 of chapter 6.
- **Flex: macros do not transmit**: turn on break-in and check the slice with TX.
- **Flex: no audio**: the DAX channel is busy; close SmartSDR DAX or use channel 2.
- **Flex with two operators: one CWKey stops the other's decoding**: the two **DAX channel** values in ⚙ must be different and match the DAX IQ of the two panadapters in SmartSDR (chapter 6).
- **Icom: grey dot, "not found on the COM ports"**: cable in the right socket ([USB 1] IC-7610, controller [USB B] IC-7760), Icom "USB Driver" installed, no other program (logger, WSJT-X…) holding the COM port. Try choosing the COM port by hand in ⚙.
- **Icom: right frequency but no decoding and empty skimmer**: IQ is missing. USB 3.0 cable in the [USB 2] socket (IC-7610) or the RF deck [USB] (IC-7760), a USB 3.0 PC port without hub, "USB I/Q Package" installed, **HDSDR closed** (chapter 7).
- **Icom: macros do not transmit**: set **BK-IN** to SEMI or FULL and check the radio is in CW.
- **macOS says the app is damaged**: use `xattr -cr /Applications/CWKey.app` (chapter 2).

## 24. Reporting a problem and sending the log file

The fastest way to get a problem fixed is to send the developer CWKey's **log file**, a text file where CWKey writes everything that happens with the radio.

| System | Folder | File |
|---|---|---|
| Windows | `C:\Users\<name>\Documents\CWKey` | **cwkey-log_…txt** |
| macOS | `~/Documents/CWKey` | **cwkey-log_…txt** |
| Linux | `~/Documents/CWKey` (or home) | **cwkey-log_…txt** |

At every start CWKey opens a new log, with **callsign, radio, date and time** in the name, for example `cwkey-log_IZ0JNY_Icom_2026-12-04_1325.txt`: whoever receives it knows at once whose it is and when. CWKey keeps the **last 10** and deletes older ones.

You do not have to look for it: in **⚙ › Log & updates** press **Open the log folder**; the newest is the one with the latest date and time.

1. **Reproduce the problem**, so it ends up in the log.
2. Hover over the **dot** and note the message.
3. In ⚙ › Log & updates press **Copy report**: version, system, radio and the last log lines go to the clipboard. Paste them (Ctrl + V) into a message.
4. **Close CWKey** and attach the **newest log** to an issue at <https://github.com/IZ0JNY/CWKey/issues>, or send it to IZ0JNY.
5. Write the **radio** (SunSDR2 DX, MB1, FLEX-8600, IC-7610, IC-7760…), the **system** (Windows 11, macOS…), the **CWKey version** (in ©) and **what you did** before the problem.

### Detailed log (from 1.2)

In **⚙ › Log & updates** there is the **Detailed log** box. When it is on, the log also gets every callsign read by the skimmer (frequency, dB, WPM and text), every spot sent on the Telnet port, the programs that connect to the spot port, radio state changes and the IQ received each minute. It is only for testing: turn it on when the developer asks you to and turn it off afterwards. Each copy of CWKey (chapter 28) writes its own file, with the session name in the file name.

## 25. Voluntary contribution

CWKey is **free for everyone** and was born from a passion for CW. If you like it and use it regularly, please consider sending a small contribution to its developer: even a small gesture helps it grow.

<div class="donate"><a class="pp free" href="https://paypal.me/IZ0JNY">Contribute with PayPal (as you wish)</a></div>

In the program the same window opens from **©** (credits) and from **⚙ › Log & updates › Contribution window…**

At the bottom of the contribution window and in the credits there is the list of **Donors**, those who have already contributed: thank you! The list is also in the welcome window and CWKey updates it by itself from GitHub at every start.

![Credits](manual/en/v09-credits.png)

Thank you! 73 de IZ0JNY.


## 26. Connecting a Yaesu FTDX10 (USB, CAT)

With the **FTDX10** a **single USB cable** between the radio and the PC is enough. The Silicon Labs **CP210x** driver creates two COM ports, **Enhanced COM Port** (CAT) and **Standard COM Port**, and the radio **USB Audio CODEC** sound card.

> The FTDX10 sends **only audio** to the PC, not IQ: decoding and the skimmer work on the stations **inside the radio filter**. There is no whole-band skimmer. Radio audio works on **Windows and Linux**; not yet on Mac.

### Step by step

1. Install the **CP210x** driver (Yaesu or Silicon Labs website), connect the USB cable and switch the radio on.
2. In the radio menu look at **CAT RATE** (38400 by default).
3. In CWKey open **⚙ › Connection** and in **Radio type** choose **Yaesu FTDX10 (USB, CAT)**.
4. **CAT port**: leave **Automatic** (CWKey tries the ports and uses the one where the FTDX10 answers) or choose the **Enhanced COM Port**.
5. **Speed (CAT RATE)**: the same as in the radio menu.
6. **CW transmission**:
    - **Radio keyer (via CAT)**: macros are sent by the FTDX10 keyer. CWKey writes the text into a **Keyer memory** (1–5): the message that was there is read first and put back unchanged after transmitting. Keep **break-in** on.
    - **DTR/RTS of a COM port**: CWKey keys with the DTR or RTS line, usually on the **Standard COM Port**. In the radio menu set the same lines (PC KEYING). **PTT**: CAT, DTR, RTS or none (radio break-in).
7. **Sound card**: leave **Automatic**. CWKey takes the radio "USB Audio CODEC", even if the PC has other "CODEC" cards (for example a microHAM). Pick one from the list only if automatic gets it wrong.
8. Press **Save**. When connecting, CWKey puts the radio in CW.

![FTDX10 settings](manual/en/v12-ftdx10.png)

### If it does not work

- "CAT … not reachable": is the radio on? USB cable and CP210x driver? Same **CAT RATE** in the radio and in CWKey? Is another program (logger, OmniRig) using the same port?
- No decoding: in the log (chapter 24) look for the line "radio audio from …" and check it is the radio card; otherwise choose the right card in ⚙ › Connection › Sound card.

## 27. Connecting an Icom IC-7300 (USB)

With the **IC-7300** a **single USB cable** on the **[USB]** socket on the back of the radio is enough. The Icom **USB Driver** creates the CI-V COM port and the **USB Audio CODEC** sound card.

> The IC-7300 has no IQ output: decoding and the skimmer work on the stations **inside the radio filter** (about 3 kHz). The panorama in CWKey is the **radio scope**, with span buttons ±10, 25, 50 and 100 kHz. Radio audio works on **Windows and Linux**; not yet on Mac.

### Step by step

1. Install the **USB Driver** from the Icom website (Support › Downloads), connect the cable and switch the radio on.
2. In the radio: **MENU › SET › Connectors › CI-V**: **CI-V USB Port** = *Unlink from [REMOTE]* and **CI-V USB Baud Rate** = *115200*. In **Connectors**: **ACC/USB Output Select** = *AF*.
3. In CWKey open **⚙ › Connection** and in **Radio type** choose **Icom IC-7300 (USB)**.
4. **USB port**: leave **Automatic** (CWKey finds the port where the radio answers by itself).
5. **Sound card**: leave **Automatic** (the radio "USB Audio CODEC"); pick one only if automatic gets it wrong.
6. Press **Save**. When connecting, CWKey puts the radio in CW. Macros are sent by the radio keyer.

## 28. Several copies of CWKey on the same PC

From 1.2 you can open **several copies of CWKey at the same time**, for example two skimmers on two receivers or on two radios. Each copy is a **session** with its own settings and its own **spot port**.

1. Open CWKey as usual.
2. Open it **a second time**: the window **"Open another copy of CWKey?"** appears.
3. Choose an existing session or type the name of a **new session** (for example *Skimmer2*) and press **Open**.
4. The new session starts with a **copy of the settings** of the main one and with the **first free spot port** (7301, 7302…). Change radio, receiver or port in ⚙ as you like: the other copies do not change.

The session name shows in the window title and in the log file name. The QSO file (cwkey.adi) is shared by all copies. To open a session directly you can make a shortcut with `CWKey.exe --session Skimmer2` (on Mac: `open -n -a CWKey --args --session Skimmer2`).

### Spot port open to the network

In **⚙ › Skimmer & spots**, next to the Telnet port, the **From the network** box (off by default) lets **the other PCs on the network** connect to the spot port too, for example a program that collects the spots of several skimmers. The first time Windows asks for permission in the firewall: allow access.

---

CWKey is free software (GNU GPL 3.0) and comes with no warranty. Developed by IZ0JNY with IC8TEM (parts from IP-TRX-CTRL). DeepCW is by e04 (MIT licence, <https://github.com/e04/web-deep-cw-decoder>). cty.dat is by AD1C (<https://www.country-files.com>). Images marked "simulated" are reconstructions of the interface: callsigns and versions are examples. Reports and ideas: <https://github.com/IZ0JNY/CWKey/issues>
