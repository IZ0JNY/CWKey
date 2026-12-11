# CWK PRO 1.4 — User manual

**The CWK PRO family: CWK for EESDR (SunSDR, SunSDR MB1), CWK for ICOM (IC-7610, IC-7760, IC-7300) and CWK for Flex (FlexRadio). CW decoder, skimmer and keyer with the enhanced engine.**

Version 1.4 · Developed by Ivan IZ0JNY and Yasu JI0VIF, with IC8TEM · DeepCW decoding by e04 · <https://github.com/IZ0JNY/CWKey>

![CWK for EESDR 1.4 in Skimmer mode](manual/pro/en/pro-skimmer.png)

<div class="toc" markdown="1">

**Contents**

**Part 1 — Getting started**

1\. The CWK PRO family: one program for each radio  
2\. What's new in 1.4  
3\. Installation  
4\. First start: welcome, language, contribution  

**Part 2 — Connecting the radio**

5\. CWK for EESDR: connecting a SunSDR with ExpertSDR3 (TCI)  
6\. CWK for EESDR: connecting a SunSDR MB1 (TCI + CAT for the SPE amplifier)  
7\. CWK for ICOM: connecting an IC-7610 or IC-7760 (USB)  
8\. CWK for ICOM: connecting an IC-7300 (USB)  
9\. CWK for Flex: connecting a FlexRadio (SmartSDR)  
10\. The CWK window at a glance  

**Part 3 — Operating modes**

11\. Decode mode: listening to and decoding one station  
12\. Skimmer mode: the whole band at a glance  
13\. Pile Up mode: working a DX in split  
14\. Contest mode: Enter, contest macros and serial numbers  
15\. DX Alert: get notified when a DX shows up  
16\. AUTO: guided CW QSOs (CWK for EESDR only)  
17\. Transmitting and macros  
18\. Log QSO, Log4OM and DX cluster  

**Part 4 — Settings radio by radio**

19\. CWK for EESDR: settings for SunSDR with ExpertSDR3 (TCI)  
20\. CWK for EESDR: settings for SunSDR MB1  
21\. CWK for ICOM: settings for IC-7610 / IC-7760  
22\. CWK for Flex: settings for FlexRadio (SmartSDR)  

**Part 5 — More**

23\. Transparent window, background colour and zoom  
24\. Shortcuts and mouse  
25\. Common problems  
26\. Reporting a problem and sending the log file  
27\. Supporting CWK  
28\. Several copies of CWK on the same PC  

</div>

<div class="pb"></div>

<div class="pb"></div>

# Part 1 — Getting started

## 1. The CWK PRO family: one program for each radio

From 1.4 CWK is no longer one program for every radio. It is a **family of three programs**, one for each make of radio. Each one shows only what its radio needs: it is simpler to install and to use, and it makes better use of what the radio can do.

All three share the same heart (**CWK Core**): DeepCW decoding with the **enhanced engine**, skimmer, macros, Contest, Pile Up, DX Alert and log. This manual describes them together. Where something applies to one program only, the chapter title says so.

| Program | Radios | File to download | Install folder |
|---|---|---|---|
| **CWK for EESDR** | SunSDR2 DX / PRO / QRP with ExpertSDR3 (TCI), SunSDR MB1 | **CWK-EESDR-Setup.exe** (or CWK-EESDR.zip) | C:\Program Files\CWK EESDR |
| **CWK for ICOM** | Icom IC-7610, IC-7760, IC-7300 | **CWK-ICOM-Setup.exe** (or CWK-ICOM.zip) | C:\Program Files\CWK ICOM |
| **CWK for Flex** | FlexRadio 6000 and 8000 series, Aurora (SmartSDR) | **CWK-Flex-Setup.exe** (or CWK-Flex.zip) | C:\Program Files\CWK Flex |

Download **only the program for your radio**. If you have radios of different makes you can install more than one: each has its own folder and does not disturb the others.

> **Yaesu FTDX10 and Thetis (Hermes Lite 2, ANAN, Red Pitaya)**: for now there is no CWK PRO program for these radios. Keep using **CWKey 1.2**, which works as before.

### What stays the same as CWKey 1.2

- **Settings**, **macros** and the **QSO log** (cwkey.adi) are those of CWKey 1.2: if you come from 1.2 you find everything, with nothing to set up again.
- Recordings, log and the callsign database stay in **Documents › CWKey**.
- Decode, Skimmer, Pile Up, Contest, DX Alert and the macros work the same way.

### Versions

The version number shows in the **window title**, for example "CWK for ICOM 1.4 · developed by Ivan IZ0JNY and Yasu JI0VIF". The file names are **always the same** (CWK-EESDR-Setup.exe, CWK-ICOM-Setup.exe, CWK-Flex-Setup.exe): the new version installs over the old one.

## 2. What's new in 1.4

### The enhanced engine (all three programs)

The new decoding engine of CWK Core is **always on**: there is nothing to switch on. It works after DeepCW and helps above all with **weak signals**:

1. **It reads the whole callsign**, not letter by letter. When a letter is uncertain it picks the reading that makes sense: a real callsign from the SCP database (MASTER.SCP, already inside the program), CQ, 5NN.
2. **It adds up the repetitions**: a station sends its callsign 2 or 3 times. The engine puts the repetitions together instead of judging each one alone.
3. **It cleans impulse noise (QRN)** before DeepCW.
4. The skimmer also lists the stations that **only DeepCW** can read.

The words **(enhanced engine)** in the line above the skimmer list remind you that the engine is on. In tests with the simulated radio, with signals 3 dB above the noise, the enhanced engine read 39 stations out of 40, while the old engine read none. The engine uses about a quarter more CPU.

### Trust: only well decoded rows (all three)

Next to the skimmer filters there is the **Trust** button, on by default. It shows only rows that were decoded well: a trusted callsign, or readable text. Rows of noise and scattered letters disappear. Switch it off to see everything (chapter 12).

### The cards on the right (all three)

- **CONTEST · CQ WW CW**: with Contest on, the count of QSOs, multipliers, rate per hour and points appears on the right (chapter 14).
- **DX ALERT**: the DX you are waiting for, big and blinking when it shows up; one click and the radio goes to it (chapter 15).
- **599 · NEXT**: in Pile Up, the next station to give the report to.

With Contest on the callsigns take the multiplier colours: **green** new country, **yellow** new CQ zone only, **white** no multiplier, **grey** dupe, **orange** the DX.

### AUTO (CWK for EESDR only)

The **AUTO** button runs CW QSOs step by step like WSJT-X: it calls CQ or answers, sends the report, receives the other station's report, says goodbye and logs the QSO. Your own callsign turns **red** when someone sends it. All in chapter 16.

### CWK for ICOM: the control bar by Yasu JI0VIF

CWK for ICOM has a bar of its own: bands from 160 to 6 m with one click, skimmer width, Dual Watch, skimmer on the IC-7760 SUB receiver and SPLIT at +1 kHz. All in chapter 7.

### How DeepCW decodes

![How DeepCW works](manual/en/ill-deepcw.png)

DeepCW (by e04) does not measure the length of dots and dashes like classic decoders: it turns the audio into an image (spectrogram) and a neural network "reads" it. That is why it makes far fewer mistakes with noise, QSB, irregular hand keying and nearby stations. The price is a delay of about **2 seconds**: the last letters appear grey first and turn white when they are certain. If you prefer an immediate answer, switch to the **classic** engine in ⚙ › Decoding.

## 3. Installation

CWK PRO runs on **64-bit Windows 10 and 11**.

### With the installer (recommended)

1. Download the file for your program: **CWK-EESDR-Setup.exe**, **CWK-ICOM-Setup.exe** or **CWK-Flex-Setup.exe** (chapter 1).
2. Double-click the file. If Windows shows "Windows protected your PC", press **More info › Run anyway**.
3. Choose the setup language and accept the licence.
4. If you like, tick **Desktop icon**. Press **Install**.
5. At the end leave **Start CWK for …** ticked and press **Finish**.

The installer always puts the program **in the same folder** (for example **C:\Program Files\CWK EESDR**) and creates the Start menu icon. To update, just install the new version over the old one: **settings, macros and log stay**. If the program is open, the installer closes it by itself.

Since the folder never changes, you can have CWK start with Windows: copy the Start menu icon into the **Startup** folder (keys **Windows + R**, type `shell:startup`, Enter).

### Without installing (zip)

1. Download **CWK-EESDR.zip**, **CWK-ICOM.zip** or **CWK-Flex.zip**.
2. Open the zip and extract the **.exe** file into a folder of your choice.
3. Double-click the .exe file.

### Drivers for Icom radios

CWK for ICOM needs Icom's drivers: the **USB Driver** (CI-V port and audio) and, for IC-7610 and IC-7760, the IQ driver from the "USB I/Q Package for HDSDR". Install them **before** connecting the cables (chapter 7). If the IQ driver is missing, CWK for ICOM says so at start with a button that opens Icom's page.

### Uninstalling

**Windows Settings › Apps › CWK for … › Uninstall**. Settings and log stay on the PC: if you install again you find them.

## 4. First start: welcome, language, contribution


### The welcome window

![Welcome window](manual/en/v07-firstrun.png)

The first time you open CWK the **Welcome to CWK** window appears. It asks only two things:

1. **Your callsign**. While you type, your country and your **CQ and ITU zones** appear underneath, recognised from the prefix: you do not have to type them.
2. **Your radio**. Each program shows only its own radios: CWK for EESDR **SunSDR with ExpertSDR3 (TCI)** and **SunSDR MB1**; CWK for ICOM **Icom IC-7610 / IC-7760 (USB)** and **Icom IC-7300 (USB)**; CWK for Flex **FlexRadio (SmartSDR)**. Two lines underneath say what to do on the radio, and the field you need appears:
    - SunSDR and MB1: the **TCI port** (default **40001**, it must be the same as in ExpertSDR3);
    - MB1: the TCI port as above; in addition CWK switches on the CAT port for the amplifier on **COM1 at 4800 baud** (port and speed can be changed in ⚙ › Connection);
    - Flex: nothing to type, CWK finds the radio on the network by itself (port 4992);
    - Icom: nothing to type, CWK finds the USB cable's COM port by itself (chapter 7).
3. Press **Start**.

At the bottom of the window you find the names of the **donors** who support CWK.

Everything you choose here can be changed later with the **⚙** button. To see this window again: **⚙ › Log & updates › First-run setup…**

### Language

CWK speaks **Italian, English, Spanish, French, Russian and German**. In **⚙ › Station › Language** choose:

- **Automatic**: the language chosen in the installer; if there is none, the Windows or system language (English if it is not one of the six).
- **Italiano**, **English**, **Español**, **Français**, **Русский** or **Deutsch**: always that language.

The new language applies **from the next start** of CWK.

### The contribution window

![Contribution window](manual/en/v07-support.png)

After you have used it for a while (more than 5 uses of the Contest button, or one month) the **voluntary contribution** window appears once: if you like CWK you can send a small contribution with the **Contribute with PayPal (as you wish)** button, or just close it. With **Don't show again** it will not come back. It blocks nothing and the whole program works in any case. It can be opened again from **⚙ › Log & updates › Contribution window…** (chapter 27).

<div class="pb"></div>

# Part 2 — Connecting the radio

## 5. CWK for EESDR: connecting a SunSDR with ExpertSDR3 (TCI)


![Connections with a SunSDR](manual/en/ill-schema.png)

- **ExpertSDR3 ↔ CWK (TCI, port 40001)**: the only link you really need. It carries receive audio, the IQ stream for the skimmer, frequency, mode and pitch. In the other direction CWK sends the CW to transmit, the split (XIT) and the spots to draw on the panorama.
- **CWK → Log4OM (UDP 2237)**: optional. The callsign you are working and the logged QSOs.
- **Log4OM → CWK (telnet 7373)**: optional. DX cluster spots on the waterfall.
- **CWK → other programs (telnet localhost:7300)**: optional. CWK acts as a small DX cluster with the skimmer stations.

### Step 1 — Enable TCI in ExpertSDR3

1. In ExpertSDR3 open **Options › TCI**.
2. Tick **Enable**. The default port is **40001**: leave it, or note the one shown.
3. If CWK runs on another computer, note the IP address of the ExpertSDR3 PC (for example `192.168.1.20`).

### Step 2 — Put the radio in CW

Choose **CW** mode (CWU or CWL) and a normal CW filter. CWK reads frequency, mode and **pitch** by itself; the pitch comes from the centre of the receive filter.

### Step 3 — Choose the radio in CWK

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

1. Tune a CW station and bring it onto the **blue line** of the waterfall (ExpertSDR3 knob, or click its trace in the CWK waterfall). After a couple of seconds the text appears.
2. Set low power or a dummy load. Type `TEST` in the bottom line and press **Enter**: the radio transmits and the text scrolls in orange. **Esc** or **Stop** stop at once.
3. If the amplifier or antenna relay switches late, increase **PTT → CW delay** in ⚙ › Connection (default 30 ms).

## 6. CWK for EESDR: connecting a SunSDR MB1 (TCI + CAT for the SPE amplifier)


The **MB1** connects to CWK exactly like the other SunSDRs, through ExpertSDR3's **TCI** (chapter 5, steps 1–5). In addition CWK has a **CAT port** that emulates a **Kenwood** radio on a serial **COM** port at the back of the MB1. It is for devices that read frequency and mode from a serial cable, above all **amplifiers** such as the **SPE Expert 1K or 1.5K**, which then change band by themselves when you change band in ExpertSDR3. The frequency comes from ExpertSDR3 through TCI and CWK passes it to the COM port: no other program is needed.

![Connection with the MB1](manual/en/v07-set-mb1.png)

### Step 1 — The cable

Connect a COM port at the back of the MB1 to the amplifier's **CAT** socket with a **serial cable**. To find the port number in Windows: right-click **Start › Device Manager › Ports (COM & LPT)**.

### Step 2 — The settings in CWK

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

In the amplifier's menu, for the CAT port you connected, choose **KENWOOD** and the **same speed** as in CWK (for example 4800). Then change band in ExpertSDR3: the amplifier must follow.

### What the CAT port understands

CWK answers the most used Kenwood commands: **FA** and **FB** (VFO A and B frequency), **IF** (full status), **MD** (mode), **ID** (model), **TX**/**RX**, **FT**/**FR** (transmit and receive VFO), **AI** (auto information), **KS** (CW speed), **KY** (CW text), **SM** (S-meter) and **PS** (power).

### If it does not work

- **The amplifier does not change band**: check that the CAT port is on and that COM port and speed match the amplifier, set to KENWOOD. The dot at the top must be green: without TCI no frequency arrives.
- **The port does not open**: another program is using it: close it, or pick another COM.
- **The COM number is not in the list**: check in Device Manager that Windows sees it; a USB-serial adapter shows up with its number once plugged in.
- **ExpertSDR3 shows SDR/PC/SPK greyed out** (no audio on the MB1): that is a PC audio driver problem, not CWK. On Realtek boards install the classic Realtek HD driver and disable the monitor's Intel audio (Intel Display Audio).

## 7. CWK for ICOM: connecting an IC-7610 or IC-7760 (USB)


CWK connects to the **IC-7610** and the **IC-7760** with **two USB cables**, without audio cables, virtual sound cards or HDSDR:

- the **CI-V cable** carries frequency, mode, split, CW speed and pitch, and the **macros**, which the radio sends with its own keyer;
- the **IQ cable (USB 3.0)** carries the radio's IQ signal (1.92 MHz): from it CWK makes **the decoder audio** and the **skimmer** at 48, 96 or 192 kHz.

![How CWK connects to an Icom IC-7610 or IC-7760](manual/en/ill-schema-icom.png)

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
2. Download and install the **USB I/Q Package for HDSDR** for your radio (**IC-7610** or **IC-7760**): it contains the **FTDI D3XX** driver for the IQ socket. CWK **does not use HDSDR**: the package is needed only for the driver. If the installer asks for HDSDR, install it first (it is free).
3. Connect the cables **only after the installation has finished**, as Icom asks. On the IC-7760 **switch the controller off** before connecting or disconnecting the USB cable.
4. In **Device Manager**, under **Ports (COM & LPT)**, the radio's COM port appears (on the IC-7760 it is "IC-7760 Serial Port A (CI-V)").

### Step 2 — Prepare the radio

1. **MENU › SET › Connectors › CI-V**:
    - **CI-V USB Baud Rate** (IC-7760: **CI-V Baud Rate**): **Auto**;
    - **CI-V Address**: leave the factory one (**98h** IC-7610, **B2h** IC-7760). If you changed it, CWK finds it anyway;
    - **CI-V Transceive**: **ON**;
    - **CI-V USB Echo Back** (IC-7760: **CI-V USB (A) Echo Back**): **OFF**.
2. Put the radio in **CW**.
3. Turn on **break-in**: **BK-IN** button on **SEMI** or **FULL**. Without break-in the radio does not go into transmit by itself with the macros.
4. The delay between PTT and the first element and the pitch are set **in the radio** (BK-IN Delay, CW Pitch): CWK reads the pitch and the keyer speed from the radio.

### Step 3 — Choose the radio in CWK

![⚙ › Connection with an Icom](manual/en/v08-set-icom.png)

In the welcome window, or in **⚙ › Connection › Radio type**, choose **Icom IC-7610 / IC-7760 (USB)**:

| Setting | What it is for |
|---|---|
| **USB port** | Leave **Automatic (I find it)**: CWK tries the COM ports and the speeds and uses the one where the radio answers. From the CI-V address it also recognises the model (98h IC-7610, B2h IC-7760). Pick a COM port by hand only if you want to fix it. |

Press **Save**.

### Step 4 — Check and try it

| Dot | With an Icom | What to do |
|---|---|---|
| **grey** | radio not found on the COM ports | CI-V cable in the right socket? "USB Driver" installed? port used by another program? |
| **orange** | connected, but the radio is not in CW | put the radio in CW |
| **green** | connected and in CW | all fine |
| **red** | you are transmitting | — |

Hover over the frequency at the top: it shows the model found and the port, for example "IC-7610 via CI-V COM5 115200".

1. Tune a CW station: it shows in the waterfall with the text below. **The decoder audio comes from the IQ cable**: without the USB 3.0 cable CWK controls the radio and sends the macros, but does not decode.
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
| PTT → CW delay | in CWK ⚙ | in the radio (BK-IN Delay) |
| Joined prosigns | all | all (<code>&#124;SK&#124;</code>, <code>&#124;KN&#124;</code>, <code>&#124;AR&#124;</code>, <code>&#124;BT&#124;</code>) |
| Spots and 599s | on the ExpertSDR3 panorama | in CWK only (the radio does not take spots) |

**IC-7760**: it uses the same IQ socket and the same commands as the IC-7610 (Icom "IC-7760 I/Q Output Reference Guide"); the CI-V address (B2h) and the sockets are different. CWK has been tested on real IC-7610 and IC-7760 radios.

### The CWK for ICOM control bar

![The CWK for ICOM bar](manual/pro/en/pro-icom.png)

At the top CWK for ICOM has a bar made for Icom radios by Yasu JI0VIF:

- **RX BAND**: one button for each band from **160 to 6 m**. One click and the radio goes to that band, in the CW segment.
- **RX SPAN**: the skimmer bandwidth, **48, 96 or 192 kHz**.
- **TOOLS**: **DX Alert**, **Pile Up**, **Contest** and **599** (chapters 13, 14 and 15).
- **SKIMMER**: the **CQ only** and **New only** filters, the **ON** button that switches the skimmer on, and **Trust** (chapter 12).
- In the top line, with the radio connected: the **RX / TX** frequency, **SPLIT** and **DUAL-W**.

### SPLIT at +1 kHz

Press **SPLIT**: the radio goes into split and the transmit frequency becomes the receive frequency **plus 1 kHz**. You can then move it with the arrows as usual. Press **SPLIT** again to go back to simplex.

### Dual Watch and the skimmer on the SUB receiver (IC-7760)

- **DUAL-W** switches the radio's **Dual Watch** (MAIN and SUB together) on and off.
- On the **IC-7760**, with Dual Watch on and no split, the **IQ: MAIN / IQ: SUB** button chooses which receiver the skimmer works on. With **IQ: SUB** the skimmer watches the band of the SUB receiver, which you can tune on its own, while you listen and transmit on MAIN.
- If you switch split on or Dual Watch off, the skimmer goes back to MAIN by itself.

When it connects, CWK for ICOM puts both MAIN and SUB in **CW** and picks the **FIL3** filter.

## 8. CWK for ICOM: connecting an IC-7300 (USB)


With the **IC-7300** a **single USB cable** on the **[USB]** socket on the back of the radio is enough. The Icom **USB Driver** creates the CI-V COM port and the **USB Audio CODEC** sound card.

> The IC-7300 has no IQ output: decoding and the skimmer work on the stations **inside the radio filter** (about 3 kHz). The panorama in CWK is the **radio scope**, with span buttons ±10, 25, 50 and 100 kHz.

### Step by step

1. Install the **USB Driver** from the Icom website (Support › Downloads), connect the cable and switch the radio on.
2. In the radio: **MENU › SET › Connectors › CI-V**: **CI-V USB Port** = *Unlink from [REMOTE]* and **CI-V USB Baud Rate** = *115200*. In **Connectors**: **ACC/USB Output Select** = *AF*.
3. In CWK open **⚙ › Connection** and in **Radio type** choose **Icom IC-7300 (USB)**.
4. **USB port**: leave **Automatic** (CWK finds the port where the radio answers by itself).
5. **Sound card**: leave **Automatic** (the radio "USB Audio CODEC"); pick one only if automatic gets it wrong.
6. Press **Save**. When connecting, CWK puts the radio in CW. Macros are sent by the radio keyer.

## 9. CWK for Flex: connecting a FlexRadio (SmartSDR)


CWK connects to **FlexRadio 6000 and 8000 series** radios with **SmartSDR v3 or v4**, over the network, with the **SmartSDR API** (port 4992). Everything else in this manual applies to the Flex too; here are the setup and the differences. The procedures were tested on a **FLEX-8600** with **SmartSDR v4.2**.

![How CWK connects to a FlexRadio](manual/en/ill-schema-flex.png)

### Step 1 — Prepare SmartSDR

1. Switch the radio on and open **SmartSDR** (or use the **Maestro**). It must stay open: CWK works on its slices.
2. Put the slice you want to use in **CW**, usually the one with **TX** (red TX label).
3. Turn on **break-in** (QSK or semi break-in) in the CW panel: CWK transmits with the radio's **CWX**, and without break-in CWX does not transmit.
4. Set your preferred **CW pitch** in SmartSDR: CWK reads it from there.

The **SmartSDR DAX** program is not needed: CWK asks the radio for audio and IQ directly over the network. If SmartSDR DAX is open it may hold **DAX channel 1**: close it, or choose channel **2** in ⚙.

### Step 2 — Allow CWK through the Windows firewall (required)

Flex audio and IQ arrive over **UDP**. With the Windows network set to **Public** the firewall blocks them: the dot turns green but waterfall and skimmer stay empty.

![Allowing CWK through the Windows firewall (simulated)](manual/en/ill-firewall.png)

1. Find **CWK-Flex.exe**: right-click the CWK icon › **Open file location**.
2. Press **Start**, type **Allow an app through Windows Firewall** and open it.
3. Press **Change settings**.
4. Press **Allow another app…** › **Browse…**, choose **CWK-Flex.exe** and press **Add**.
5. In the list tick **both** boxes for **CWK**: **Private** and **Public**.
6. Press **OK** and **restart CWK**.

If Windows shows "Windows Defender Firewall has blocked some features" by itself, tick private **and** public networks and press **Allow access**.

### Step 3 — Choose the radio in CWK

![Connection with a FlexRadio](manual/en/v07-set-flex.png)

Open **⚙ › Connection** and in **Radio type** choose **FlexRadio (SmartSDR)**:

| Setting | What it is for |
|---|---|
| **Radio address** | Leave it **empty**: CWK finds the radio on the home network. Type the IP only if the radio is on another network or is not found. |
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

From 0.8 two operators can use **the same Flex**, each with their own PC, SmartSDR and CWK (for example a multi-operator station with two positions, left and right), without one CWK taking the IQ away from the other.

1. On each PC open **SmartSDR** and connect it to the radio: each position has its own panadapter and slice.
2. In SmartSDR give each panadapter a **different DAX IQ**: for example **1** to the left position and **2** to the right one.
3. In CWK, on each PC, open **⚙ › Connection** and set **DAX channel** to the **same number** as your position's DAX IQ (left **1**, right **2**). Leave **Slice: Automatic**.
4. Press **Save**.

What CWK does:

- it binds to the SmartSDR station **of its own PC** (it recognises it from the computer name), not to the other operator's;
- with **Slice: Automatic** it follows the slice of the panadapter that already has **your** DAX IQ;
- it **never moves** a panadapter that another program is already receiving: the other operator's skimmer keeps decoding.

If a CWK takes the wrong channel, check that the two DAX numbers in ⚙ are different and match those of the panadapters in SmartSDR.

### Pile Up and split with the Flex

With the Flex, split is a **real transmit slice B** on the same panadapter, as when you press **SPLIT** in SmartSDR:

- **Pile Up on**: CWK opens **VFO B** (slice B, in CW, with TX) **1 kHz above** slice A. Then you move it by clicking the Pile Up line or right-clicking the panorama (chapter 13).
- **Pile Up off**: CWK closes slice B and transmit goes back to slice A, unless **XIT** is on.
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
| PTT → CW delay | in CWK ⚙ | in SmartSDR: TX Delay |
| Joined prosigns | all (<code>&#124;SK&#124;</code>, <code>&#124;KN&#124;</code>, <code>&#124;AR&#124;</code>, <code>&#124;BT&#124;</code>) | only <code>&#124;AR&#124;</code> and <code>&#124;BT&#124;</code> |
| Spots and 599s | on the ExpertSDR3 panorama | on the SmartSDR panadapter |
| CAT port for the amplifier | MB1 only | no |

## 10. The CWK window at a glance


![The window with numbers](manual/en/v07-ann-decode.png)

| No. | Button or area | What it is for |
|---|---|---|
| 1 | **Disconnect / Connect** | Closes or reopens the link with the radio without closing CWK. Below it, the **"Connected" LED** (lit green with the radio connected, grey otherwise) and the **radio model** CWK found. |
| 2 | **Dot, frequency and mode** | Connection state (chapter 5) and VFO A frequency. **SPLIT** shows when split is on, **TX** while transmitting. |
| 3 | **XIT** with **⌃ ⌄** arrows | Small transmit split for pile-ups, up to ±50 Hz. Click the badge: on/off. Arrows or wheel: ±10 Hz. Shift + wheel: ±1 Hz. Right-click: change the sign. Chapter 12. |
| 4 | **WPM, ratio, S/N** | Speed of the received station, dash/dot ratio and signal-to-noise in dB. Without a signal it shows the pitch. |
| 5 | **Decode / Skimmer / Macro** | The three tabs of the program. |
| 6 | **◐ 📌 © ⚙** | ◐ background transparency; 📌 always on top (blue = on); © credits and updates; ⚙ settings. When a new version is out the green **⬆** button appears too. |
| 7 | **Waterfall** | The signal over time, from left (past) to right (now). Scale on the left in audio Hz. |
| 8 | **Blue line (pitch)** | Where the decoder listens. Click another trace: the radio brings it here. |
| 9 | **Letters under the marks** | Each letter under the marks that produced it: white when certain, grey while DeepCW works on it. |
| 10 | **Callsigns on the right** | Green the decoded ones, light blue with ◆ the DX cluster ones. |
| 11 | **DX Alert · Pile Up · Contest** | The buttons of the three modes (chapters 13, 14, 15). In the skimmer they sit next to 48/96/192 kHz. |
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

<div class="pb"></div>

# Part 3 — Operating modes

## 11. Decode mode: listening to and decoding one station


This is the everyday screen: you listen to a station, read it and answer.

![Decode mode](manual/en/v07-decode.png)

### Step by step

1. Press the **Decode** tab at the top.
2. **Bring the station onto the blue line**: turn the radio knob, or **click its trace** in the waterfall. The radio moves and puts that signal on the pitch.
3. After about 2 seconds the text appears under the waterfall and in the text area. Grey letters turn white when DeepCW is sure.
4. At the top you read the station's **speed** (WPM), the dash/dot ratio and the signal-to-noise.
5. The station's **callsign** is orange when it is in the database: **one click** and it goes into the Callsign box at the bottom.
6. Answer with the macros (chapter 17) and log with **Log QSO** (chapter 18).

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

2. **Double-click any word**: CWK checks it with **cty.dat**. If it is a valid callsign it goes into the box and the country with ✓ shows at the top; if not (for example "CQ", "TEST", "5NN") a red notice says why.

![Valid callsign](manual/en/dclick-ok.png)

3. **By hand**: type it into the box. The text is centred and bold.

Next to the box CWK tells you whether the station is **already in your log** (cwkey.adi file): nothing if it is new, "**other band**" if you worked it on another band, "**DUPE**" if you already worked it on this band. The callsign colour changes too (by default green new, yellow other band, grey dupe; change them in ⚙ › Display).

### XIT: the small split for pile-ups

![XIT off (top) and on (bottom)](manual/en/v07-xit.png)

1. **Click the XIT badge**: it turns on (blue) and the radio goes to **SPLIT**. Another click turns it off (grey). The badge always stays in the same place.
2. **⌃ arrow** or **wheel up** over the badge: +10 Hz. **⌄ arrow** or **wheel down**: −10 Hz. The wheel works over the whole badge, without clicking it.
3. **Shift + wheel**: ±1 Hz, for fine tuning.
4. **Right-click** the badge: changes the sign (+20 ↔ −20).
5. The maximum is ±50 Hz.

With a SunSDR or an MB1 the XIT is a **real split**: CWK puts **VFO B** a few Hz away from VFO A and turns on ExpertSDR3's SPLIT. You listen on A, your call goes out on B, and when you turn the knob B follows A. With a **Flex** CWK uses the **slice XIT**.

### The other buttons in the row under the waterfall

- **Cluster**: shows or hides the DX cluster callsigns (light blue with ◆).
- **AFC**: auto-centering. When on, CWK moves the VFO to keep the signal on the pitch. Off by default: the decoder follows the station by itself.
- **● Rec**: saves the **last minute of audio** to a WAV file in Documents › CWK. Useful to send the developer a signal that does not decode well.
- **✕ Clear** (Ctrl + Del): clears the text and the letters under the waterfall.

### Frequency change

When you turn the knob or change band (at least 300 Hz, once the knob stops) the screen clears by itself. If you go to a signal the skimmer was already following, the screen starts with the text the skimmer had decoded. Clicks on the waterfall do not clear. It can be turned off in ⚙ › Decoding › Frequency change.

## 12. Skimmer mode: the whole band at a glance


The skimmer decodes **all** the CW signals in the received band while you keep working. It uses the radio's IQ stream (48, 96 or 192 kHz).

![Skimmer with numbers](manual/en/v07-ann-skimmer.png)

| No. | Button or area | What it is for |
|---|---|---|
| 1 | **48 kHz · 96 kHz · 192 kHz** | Width of the band the skimmer watches. One click and it restarts with the new width. More band = more CPU. |
| 2 | **DX Alert** | The DX you are waiting for (chapter 15). Yellow with the callsign; blinks when it is decoded. |
| 3 | **Pile Up** | Pile Up mode, red when on (chapter 13). |
| 4 | **Contest** | Contest mode, blue when on (chapter 14). |
| 5 | **Status line** | How many stations were found, the width and how many signals are decoded with DeepCW. |
| 6 | **CQ only · New only** | CQ only: only stations calling CQ or TEST. New only: only callsigns never worked or worked on another band (no dupes). |
| 7 | **Skimmer ON** | Turns the skimmer on and off. It stays on in Decode and Macro too. |
| 8 | **Band panorama** | Spectrum with frequencies and signals. Click: listen on VFO A. Right-click: transmit in split on VFO B. Wheel: zoom. |
| 9 | **Red (1) and orange (2) arrows** | Last and previous "599/5NN" decoded (with Pile Up on). |
| 10 | **Empty light-blue arrow "next?"** | Where the DX will probably listen next. |
| 11 | **Pile Up line** | With Pile Up on: DX, previous, last, direction and next (chapter 13). |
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
4. **Double-click a row**: the radio goes to that station and CWK switches to Decode, with the text the skimmer had already read at the top.

![From the skimmer to Decode](manual/en/from-skimmer.png)

5. The skimmer keeps working in the background when you go back to Decode. To stop it press **Skimmer ON**.

### Hidden rows: noise and beacons

The skimmer **does not show** rows that are almost certainly noise: scattered single letters, only very short elements (E, I, T, S…), the same snippet repeated forever (a carrier: "ESIESIESI"), and from 0.7 also **the same block repeated identically with no callsign in it**. That is what **automatic beacons** do: they always repeat the same message, and with FSK beacons the other tone comes out as random letters, but always the same. A real CQ, which contains the callsign, stays.

### The band panorama

The panorama has a shaded background, a trace with a light glow and a grid on the scale ticks. **Wheel** over the panorama: zoom in and out (the point under the mouse stays put). **Click**: the radio listens there (VFO A). **Right-click**: you transmit there in split (VFO B; with a Flex in the slice XIT, up to ±99 kHz).

### Spots on the ExpertSDR3 or SmartSDR panorama

![CWK spots on ExpertSDR3 (simulated)](manual/en/ill-panorama.png)

CWK can draw its results **right on the radio's panorama**:

- the **callsigns decoded** by the skimmer as spots (green by default);
- the **last 599** as "599-CALL" (red by default) and the **previous** one (orange).

A click on the spot in ExpertSDR3 or SmartSDR takes the radio to that station. Where to show them and the colours are chosen in ⚙ › Skimmer & spots (chapters 19–21).

### Trust: only well decoded rows

The **Trust** button, on the right above the list, is **on by default**. With Trust on, the skimmer shows only well decoded rows: those with a trusted callsign (read by the enhanced engine or found in the database), or with text that is readable by DeepCW's confidence and by words that make sense. Rows of noise, with "*" or with scattered letters, do not show.

Switch **Trust** off when you want to see everything the skimmer hears, even the weakest and most uncertain stations.

## 13. Pile Up mode: working a DX in split


In DX pile-ups the DX transmits on one frequency and listens to the callers a little higher ("UP"), each time on a different frequency. CWK helps in two ways: with the **XIT** for a tight split (a few Hz, chapter 11) and with **Pile Up** mode for a wide split.

![Pile Up mode in the skimmer](manual/en/v07-skimmer-pileup.png)

### How it works

The skimmer also decodes the callers. The station sending "599" or "5NN" is the one the DX **has just worked**: so that is where the DX was listening. With the last two frequencies CWK works out where the DX is going.

From 0.7 Pile Up is switched on **by hand only**: CWK works for you when you ask, with no false alarms.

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

**With a Flex** switching Pile Up on opens **VFO B** in SmartSDR at once (a transmit slice 1 kHz up), and switching it off closes slice B by itself (chapter 9). **With an Icom** split uses the unselected VFO and the radio's SPLIT, as with the SunSDR.

### SPLIT button and TX line

Next to **XIT** there is the **SPLIT** button. It lights up when split is on in the radio, even if you turned it on from the radio.

- **Press it to turn split on**: the transmit frequency (VFO B) stays where you put it with a right-click on the skimmer, if it is within 20 kHz; otherwise it goes **1 kHz up** from the receive frequency.
- **Press it again to turn split off**: XIT goes off too.
- With split on, a **red line** under the frequency shows the transmit frequency and the offset, for example `TX 14027.50 · UP 2.50` (`DOWN` when you transmit below).
- Left-click on the skimmer or the waterfall: receive. Right-click: transmit.

![SPLIT button on and TX line](manual/it/v12-split.png)

![How to read the 599 arrows](manual/en/ill-pileup.png)

CWK also recognises the DX's most common patterns: **fixed**, **going up**, **going down**, **back and forth** (as in this example).

![The DX goes back and forth](manual/en/v07-599-pattern.png)

## 14. Contest mode: Enter, contest macros and serial numbers


In a contest speed counts. With the **Contest** button on, the **Enter** key in the callsign box does almost everything.

![Contest mode](manual/en/v07-decode-contest.png)

### What changes with Contest on

- The **Contest** button is blue.
- **F1–F8** and **Shift + F1–F8** become the **contest macros**, which you write in **⚙ › Contest** (chapters 19–21). The normal macros stay saved and come back when you turn Contest off.
- **Enter** in the callsign box sends the right macro.
- `{NR}`, the **serial number**, is sent with three digits (001, 002…) and goes up **only after logging**.
- If you want, **cut numbers**: 0 → T and 9 → N (007 → TT7).

### The Enter flow

| Situation | Press Enter and CWK sends | Contest macro |
|---|---|---|
| Callsign box **empty** | the **CQ** | F1 (default `CQ TEST {MYCALL} {MYCALL}`) |
| You typed the **callsign** | the **exchange** | F2 (default `{CALL} 5NN {NR}`) |
| They answered, press Enter again | **TU**, the QSO is **logged by itself** and the serial goes up | F3 (default `TU {MYCALL}`) |

### Step by step for a contest

1. In **⚙ › Contest** press **Reset to 001** to start again from 001, and choose whether to use **cut numbers**.
2. Check the **contest macros** (they can be changed, chapters 19–21). Press **Save**.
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

### The CONTEST · CQ WW CW card

![The Contest card](manual/pro/en/pro-contest.png)

With **Contest** on, the **CONTEST · CQ WW CW** card appears to the right of the list:

- **QSO**: the QSOs made since the start of the contest;
- **Mults**: the multipliers, that is countries plus CQ zones, counted band by band;
- **Rate**: the QSOs of the last hour;
- **Points**: points times multipliers.

The counts come from the log (cwkey.adi). The **↺** button starts a new contest and resets the count. If you switch Contest on more than 4 days after the last time, the count starts again by itself.

With Contest on the callsigns take the multiplier colours: **green** new country, **yellow** new CQ zone only, **white** no multiplier, **grey** dupe.

## 15. DX Alert: get notified when a DX shows up


Waiting for a DXpedition or a rare station? Type its callsign in **DX Alert** and CWK tells you as soon as it decodes it, **anywhere in the skimmer panorama**.

![DX Alert: the callsign to look for](manual/en/v07-dxalert.png)

### Step by step

1. Press **DX Alert** (under the waterfall, or in the skimmer next to 48/96/192 kHz).
2. A small window opens: type the DX callsign (for example `9A44A`) and press **OK**.
3. The button turns **yellow** and shows **DX Alert 9A44A**.
4. Make sure the skimmer is on (**Skimmer ON**): it is the skimmer that looks for the DX across the band.
5. **When CWK decodes the DX** for the first time, anywhere on the panorama:
    - the **DX Alert button blinks** yellow;
    - in the skimmer its **callsign blinks** red and white in the **callsign column** (the decoded text does not blink).
6. **Double-click its row**: the radio goes to the DX and switches to Decode.
7. If you also turn on **Pile Up**, the Pile Up line shows the DX and its frequency, and the DX's own 599s are not counted as callers.
8. To change DX press **DX Alert** again and type another callsign. To turn it off, delete the callsign and press **OK**: the button goes grey again.

Blinking continues while the DX is heard; if it is not decoded for two minutes it stops and the button stays steady yellow.

![The DX callsign blinks in the column](manual/en/v07-skimmer-pileup-b.png)

### The DX ALERT card

When you type a DX in **DX Alert**, the **⚠ DX ALERT** card with the callsign in big letters appears on the right. When the skimmer hears the DX the card blinks; **one click** on the card takes the radio to its frequency.

## 16. AUTO: guided CW QSOs (CWK for EESDR only)

**AUTO** helps you make CW QSOs the way WSJT-X does with FT8: CWK transmits, listens, understands the answer and moves to the next step. It is meant above all for those who are learning CW. The **AUTO** button is at the top, next to **Decode**, and exists only in **CWK for EESDR**.

Before you start, enter your callsign in **⚙ › Station**.

![AUTO during a QSO](manual/pro/en/pro-auto.png)

### Calling CQ (F1)

1. Press **AUTO**: it turns green and the **AUTO · QSO** card with the 5 steps appears to the right of the text.
2. Press **F1**: CWK sends your F1 macro (by default **CQ CQ DE** and your callsign **K**) and listens.
3. When a station answers with your callsign, CWK finds it and puts it in the callsign box. It sends the report: "**CALL DE YOURCALL UR 599 599 BK**".
4. It waits for the other station's report, then says goodbye: "**TU 73 DE YOURCALL EE**".
5. The QSO goes **into the log by itself**, as with **Log QSO**.

If nobody answers the CQ, AUTO repeats it a few times and then stops.

### Answering a station calling CQ (double-click)

1. With **AUTO** on, **double-click** the callsign of a station calling CQ (in the text or in the skimmer).
2. CWK calls it: "**CALL DE YOURCALL YOURCALL K**".
3. When it answers with the report, CWK sends yours and says goodbye: "**BK R TU UR 599 599 73 DE YOURCALL EE**".
4. The QSO goes into the log.

### What you see

- Lines sent by AUTO show in **light blue** with "▶" in front.
- The current step is **green** in the card; below it, **What is happening** explains in plain words what CWK is doing and what the abbreviations mean (CQ, DE, K, UR, BK, 73).
- **Your callsign**, whenever someone sends it, shows in **red**.
- If CWK is not sure who answered, it says so ("maybe: …") and waits: if it is right, double-click the callsign and it carries on.

### Stopping AUTO

**Esc** or **Stop** halt the transmission at once and switch AUTO off. A macro pressed by hand (other than F1) also stops AUTO. To switch it off press **AUTO** again.

> The QSO texts are fixed (except the CQ, which is your F1 macro). AUTO was tested with the simulated radio: the first time stay close to the radio and keep a hand on **Esc**.

## 17. Transmitting and macros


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

The contest macros are edited in **⚙ › Contest** instead (chapters 19–21).

### What you can write in macros

| Write | Becomes |
|---|---|
| `{MYCALL}` | your callsign |
| `{CALL}` | the callsign in the box at the bottom |
| `{RST}` | the report (usually 599) |
| `{NR}` | the three-digit serial number (with cut numbers if on, only with Contest on) |
| `{NAME}` | your name |
| <code>&#124;SK&#124;</code> <code>&#124;KN&#124;</code> <code>&#124;AR&#124;</code> <code>&#124;BT&#124;</code> | prosigns with joined letters (with a Flex only AR and BT) |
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

## 18. Log QSO, Log4OM and DX cluster


### Log QSO

**Log QSO** (or **Ctrl + Enter**) opens the QSO window with callsign, frequency, reports, name and times. Check and press **Log**: the QSO goes to Log4OM (if on) and is always appended to the file **Documents › CWKey › cwkey.adi**, which any logger can import. In Contest mode the QSO is logged by itself with the third Enter.

![Log QSO](manual/en/logqso.png)

### Log4OM

CWK talks to Log4OM with the same UDP protocol as **WSJT-X and JTDX**.

1. In Log4OM open **Settings › Program Configuration › Software Integration › Connections**.
2. Add (if not already there) an **UDP inbound** connection of type **JT_MESSAGE** on port **2237**, enable it and save.
3. In CWK › ⚙ › Log & updates leave **UDP send** on, format "like WSJT-X/JTDX", address `127.0.0.1`, port `2237`.

The callsign you type or click also shows in Log4OM, which looks up the station. With another logger choose the "plain ADIF text" format or import the .adi file.

### DX cluster on the waterfall

CWK shows the **DX cluster** callsigns on the waterfall and on the skimmer panorama too, light blue with ◆:

- **With Log4OM**: in Log4OM's cluster settings enable the internal **Cluster server** and enter its port in ⚙ › Skimmer & spots › DX cluster (default 7373, address `127.0.0.1`).
- **With a network cluster**: enter the node's address and telnet port; the login is your callsign.

The **Cluster** button under the waterfall turns the spots on and off; they stay valid for 20 minutes. In the other direction CWK is a small cluster: Log4OM and other programs can connect to `telnet://localhost:7300` and receive the skimmer stations.

<div class="pb"></div>

<div class="pb"></div>

# Part 4 — Settings radio by radio

## 19. CWK for EESDR: settings for SunSDR with ExpertSDR3 (TCI)


All the ⚙ settings with a SunSDR (SunSDR2 DX, PRO, QRP) connected through ExpertSDR3's TCI (chapter 5).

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
| **Callsign database** | The MASTER.SCP, MASTER.DTA or SCP.DB file to use. Empty = the one inside CWK. With the database known callsigns turn orange and the skimmer fixes callsigns off by one dot or dash. | empty |

### Skimmer & spots

![⚙ › Skimmer & spots](manual/en/v07-set-skim.png)

| Setting | What it does | Default |
|---|---|---|
| **Bandwidth** | 48, 96 or 192 kHz. The same as the buttons in the skimmer. | 48 kHz |
| **Detection threshold (dB)** | How far a signal must stand out of the noise to be decoded (4–20). Higher = fewer weak signals, less CPU. | 5 |
| **Signals with DeepCW** | How many of the strongest signals to decode with the neural network (each about 0.6 % of one core). | 48 |
| **Inverted spectrum** | Swaps I and Q, if the spectrum arrives upside down. | off |
| **ExpertSDR3 centre** | "Allow CWK to move the panorama centre": a hand appears on the skimmer strip and dragging moves the ExpertSDR3 centre, for example to start the 48 kHz skimmer at 14.000. The VFO does not change; a click without dragging tunes as always. | off |
| **Decoded callsigns** | Where to show callsigns: on CWK only, on ExpertSDR3/SmartSDR only, or on both. | both |
| **Last and previous 599** | Where to show the 599 arrows: on CWK only, on the radio only, or on both. | both |
| **Spot colour on ExpertSDR3 / SmartSDR** | Colour of the callsigns on the radio panorama. Font and size are set by the radio program. | green |
| **Last 599 colour** / **Previous 599 colour** | Colours of the two 599s on the radio panorama. | red / orange |
| **Spots to logging programs** | CWK's small DX cluster, Telnet server on localhost. | on |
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
| **Contest macros** | Two columns: on the left **F1–F8**, on the right **Shift + F1–F8** (⇧). For each key the name and the text. With the Contest button on they replace the normal macros. | see chapter 14 |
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
| **Log for the developer** | **Open the log folder** opens the folder with the log files; **Copy report** copies version, system, radio and the last log lines to the clipboard (chapter 26). | — |
| **Show again** | **First-run setup…** reopens the welcome window; **Contribution window…** reopens the contribution window. | — |

<div class="pb"></div>

## 20. CWK for EESDR: settings for SunSDR MB1


All the ⚙ settings with the SunSDR MB1: ExpertSDR3's TCI like the other SunSDRs, plus the CAT port for the amplifier (chapter 6).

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
| **Callsign database** | The MASTER.SCP, MASTER.DTA or SCP.DB file to use. Empty = the one inside CWK. With the database known callsigns turn orange and the skimmer fixes callsigns off by one dot or dash. | empty |

### Skimmer & spots

![⚙ › Skimmer & spots](manual/en/v07-set-skim.png)

| Setting | What it does | Default |
|---|---|---|
| **Bandwidth** | 48, 96 or 192 kHz. The same as the buttons in the skimmer. | 48 kHz |
| **Detection threshold (dB)** | How far a signal must stand out of the noise to be decoded (4–20). Higher = fewer weak signals, less CPU. | 5 |
| **Signals with DeepCW** | How many of the strongest signals to decode with the neural network (each about 0.6 % of one core). | 48 |
| **Inverted spectrum** | Swaps I and Q, if the spectrum arrives upside down. | off |
| **ExpertSDR3 centre** | "Allow CWK to move the panorama centre": a hand appears on the skimmer strip and dragging moves the ExpertSDR3 centre, for example to start the 48 kHz skimmer at 14.000. The VFO does not change; a click without dragging tunes as always. | off |
| **Decoded callsigns** | Where to show callsigns: on CWK only, on ExpertSDR3/SmartSDR only, or on both. | both |
| **Last and previous 599** | Where to show the 599 arrows: on CWK only, on the radio only, or on both. | both |
| **Spot colour on ExpertSDR3 / SmartSDR** | Colour of the callsigns on the radio panorama. Font and size are set by the radio program. | green |
| **Last 599 colour** / **Previous 599 colour** | Colours of the two 599s on the radio panorama. | red / orange |
| **Spots to logging programs** | CWK's small DX cluster, Telnet server on localhost. | on |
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
| **Contest macros** | Two columns: on the left **F1–F8**, on the right **Shift + F1–F8** (⇧). For each key the name and the text. With the Contest button on they replace the normal macros. | see chapter 14 |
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
| **Log for the developer** | **Open the log folder** opens the folder with the log files; **Copy report** copies version, system, radio and the last log lines to the clipboard (chapter 26). | — |
| **Show again** | **First-run setup…** reopens the welcome window; **Contribution window…** reopens the contribution window. | — |

<div class="pb"></div>

## 21. CWK for ICOM: settings for IC-7610 / IC-7760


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
| **USB port** | **Automatic**: CWK tries the COM ports and uses the one where the radio answers (it finds speed and CI-V address by itself). Or pick the CI-V cable's COM port. | Automatic |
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
| **Callsign database** | The MASTER.SCP, MASTER.DTA or SCP.DB file to use. Empty = the one inside CWK. With the database known callsigns turn orange and the skimmer fixes callsigns off by one dot or dash. | empty |

### Skimmer & spots

![⚙ › Skimmer & spots](manual/en/v10-set-skim-icom.png)

| Setting | What it does | Default |
|---|---|---|
| **Bandwidth** | 48, 96 or 192 kHz. The same as the buttons in the skimmer. | 48 kHz |
| **Detection threshold (dB)** | How far a signal must stand out of the noise to be decoded (4–20). Higher = fewer weak signals, less CPU. | 5 |
| **Signals with DeepCW** | How many of the strongest signals to decode with the neural network (each about 0.6 % of one core). | 48 |
| **Inverted spectrum** | Swaps I and Q, if the spectrum arrives upside down. | off |
| **Decoded callsigns** | Where to show callsigns: on CWK only, on ExpertSDR3/SmartSDR only, or on both. | both |
| **Last and previous 599** | Where to show the 599 arrows: on CWK only, on the radio only, or on both. | both |
| **Spot colour on ExpertSDR3 / SmartSDR** | Colour of the callsigns on the radio panorama. Font and size are set by the radio program. | green |
| **Last 599 colour** / **Previous 599 colour** | Colours of the two 599s on the radio panorama. | red / orange |
| **Spots to logging programs** | CWK's small DX cluster, Telnet server on localhost. | on |
| **Telnet port** | The port of that server. | 7300 |
| **Cluster** | Shows the DX cluster spots on the waterfall (also with the Cluster button). | off |
| **Address** (cluster) | `127.0.0.1` = Log4OM on this PC, or the address of a DX cluster node. | 127.0.0.1 |
| **Telnet port** (cluster) | The cluster port (Log4OM: its Cluster server port). | 7373 |

The skimmer **hides noise rows by itself**: when QRM is read as random letters (many `*` and `<HH>`, or almost only E, I, T, S, H, N, 5) the row is not shown, so the list holds only real stations.

With an Icom the spots stay in CWK only: the radio does not show them, so the choices for the radio panorama have no effect.

### Contest

![⚙ › Contest](manual/en/v07-set-contest.png)

| Setting | What it does | Default |
|---|---|---|
| **Serial number** | The next number sent with `{NR}`, with three digits (001…; after 999 it becomes 1000). Goes up by one for every QSO logged with Contest on. | 1 |
| **New contest** | The **Reset to 001** button puts the number back to 001. | — |
| **Cut numbers** | In the serial 0 → T and 9 → N (007 → TT7). Only for `{NR}` with Contest on. 599 becomes 5NN only if you write it that way in the macro. | on |
| **Contest macros** | Two columns: on the left **F1–F8**, on the right **Shift + F1–F8** (⇧). For each key the name and the text. With the Contest button on they replace the normal macros. | see chapter 14 |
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
| **Log for the developer** | **Open the log folder** opens the folder with the log files; **Copy report** copies version, system, radio and the last log lines to the clipboard (chapter 26). | — |
| **Show again** | **First-run setup…** reopens the welcome window; **Contribution window…** reopens the contribution window. | — |

<div class="pb"></div>

## 22. CWK for Flex: settings for FlexRadio (SmartSDR)


All the ⚙ settings with a FlexRadio 6000 or 8000 series and SmartSDR (chapter 9).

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
| **Radio address** | Empty = CWK finds the radio on the network. Type the IP only if it is not found. | empty |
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
| **Callsign database** | The MASTER.SCP, MASTER.DTA or SCP.DB file to use. Empty = the one inside CWK. With the database known callsigns turn orange and the skimmer fixes callsigns off by one dot or dash. | empty |

### Skimmer & spots

![⚙ › Skimmer & spots](manual/en/v10-set-skim-flex.png)

| Setting | What it does | Default |
|---|---|---|
| **Bandwidth** | 48, 96 or 192 kHz. The same as the buttons in the skimmer. | 48 kHz |
| **Detection threshold (dB)** | How far a signal must stand out of the noise to be decoded (4–20). Higher = fewer weak signals, less CPU. | 5 |
| **Signals with DeepCW** | How many of the strongest signals to decode with the neural network (each about 0.6 % of one core). | 48 |
| **Inverted spectrum** | Swaps I and Q, if the spectrum arrives upside down. | off |
| **Decoded callsigns** | Where to show callsigns: on CWK only, on ExpertSDR3/SmartSDR only, or on both. | both |
| **Last and previous 599** | Where to show the 599 arrows: on CWK only, on the radio only, or on both. | both |
| **Spot colour on ExpertSDR3 / SmartSDR** | Colour of the callsigns on the radio panorama. Font and size are set by the radio program. | green |
| **Last 599 colour** / **Previous 599 colour** | Colours of the two 599s on the radio panorama. | red / orange |
| **Spots to logging programs** | CWK's small DX cluster, Telnet server on localhost. | on |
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
| **Contest macros** | Two columns: on the left **F1–F8**, on the right **Shift + F1–F8** (⇧). For each key the name and the text. With the Contest button on they replace the normal macros. | see chapter 14 |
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
| **Log for the developer** | **Open the log folder** opens the folder with the log files; **Copy report** copies version, system, radio and the last log lines to the clipboard (chapter 26). | — |
| **Show again** | **First-run setup…** reopens the welcome window; **Contribution window…** reopens the contribution window. | — |

<div class="pb"></div>

<div class="pb"></div>

# Part 5 — More

## 23. Transparent window, background colour and zoom


![CWK transparent over the panorama (simulated)](manual/en/ill-trasparenza.png)

CWK is designed to sit **over** ExpertSDR3 or SmartSDR without hiding them.

- **Background colour**: **black** by default. Choose among 14 dark colours in ⚙ › Display; you see it at once.
- **◐**: sets the background **transparency**, on the colour you chose. Click: one step (15 %) more transparent; after the minimum it goes back to opaque. Wheel over ◐: more or less transparent. Text, letters and buttons stay solid.
- **📌**: keeps the window **always on top** (blue = on).
- **Zoom**: hold **Ctrl** and press **+** to enlarge everything, **−** to shrink, **0** to go back to normal. Or ⚙ › Display › Interface zoom.

Window position and size are remembered.

## 24. Shortcuts and mouse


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

## 25. Common problems


- **SunSDR or MB1: the dot stays grey**: ExpertSDR3's TCI is not enabled, or address and port in ⚙ › Connection are wrong (the port must match ExpertSDR3, usually 40001). With two PCs also check the firewall.
- **The dot is orange**: the radio is not in CW, or ExpertSDR3 has not sent its state yet.
- **Nothing decodes**: the signal must be close to the blue line. Save the audio with **● Rec** and send it.
- **Letters arrive late**: normal with DeepCW (about 2 s). For an immediate answer choose the classic engine.
- **The first dot is cut when transmitting**: increase **PTT → CW delay** (with a Flex the TX Delay in SmartSDR).
- **The skimmer slows the PC down**: use 48 kHz, raise the detection threshold or lower the signals with DeepCW.
- **A station I hear is missing in the skimmer**: it may be below the detection threshold, or it is a beacon or a repeated line without a callsign (chapter 12). Turn off CQ only and New only.
- **MB1: the amplifier does not change band**: see chapter 6, "If it does not work".
- **The QSO does not reach Log4OM**: check the UDP 2237 JT_MESSAGE connection in Log4OM and "UDP send" in CWK. The QSO is in the .adi file anyway.
- **No cluster callsigns**: Log4OM Cluster server enabled, port in ⚙ and **Cluster** button on.
- **No spots on ExpertSDR3 or SmartSDR**: in ⚙ › Skimmer & spots choose the radio or "both", and keep the skimmer on.
- **Contest: the serial does not go up**: it goes up only after logging, with Contest on (third Enter or Log QSO).
- **Contest: the wrong macros go out**: with Contest on the ⚙ › Contest macros are used; turn Contest off for the normal ones.
- **DX Alert does not blink**: the skimmer must be on and the DX must be inside the watched band (48/96/192 kHz).
- **The program is in English but I want Italian**: choose Italiano in ⚙ › Station and restart.
- **Flex: grey dot**: SmartSDR open and connected? Try typing the radio IP in ⚙. Check the firewall (chapter 9).
- **Flex: green dot but empty waterfall and skimmer**: the firewall blocks UDP. Follow step 2 of chapter 9.
- **Flex: macros do not transmit**: turn on break-in and check the slice with TX.
- **Flex: no audio**: the DAX channel is busy; close SmartSDR DAX or use channel 2.
- **Flex with two operators: one CWK stops the other's decoding**: the two **DAX channel** values in ⚙ must be different and match the DAX IQ of the two panadapters in SmartSDR (chapter 9).
- **Icom: grey dot, "not found on the COM ports"**: cable in the right socket ([USB 1] IC-7610, controller [USB B] IC-7760), Icom "USB Driver" installed, no other program (logger, WSJT-X…) holding the COM port. Try choosing the COM port by hand in ⚙.
- **Icom: right frequency but no decoding and empty skimmer**: IQ is missing. USB 3.0 cable in the [USB 2] socket (IC-7610) or the RF deck [USB] (IC-7760), a USB 3.0 PC port without hub, "USB I/Q Package" installed, **HDSDR closed** (chapter 7).
- **Icom: macros do not transmit**: set **BK-IN** to SEMI or FULL and check the radio is in CW.

## 26. Reporting a problem and sending the log file


The fastest way to get a problem fixed is to send the developer CWK's **log file**, a text file where CWK writes everything that happens with the radio.

| System | Folder | File |
|---|---|---|
| Windows | `C:\Users\<name>\Documents\CWKey` | **cwkey-log_…txt** |

At every start CWK opens a new log, with **callsign, radio, date and time** in the name, for example `cwkey-log_IZ0JNY_Icom_2026-12-04_1325.txt`: whoever receives it knows at once whose it is and when. CWK keeps the **last 10** and deletes older ones.

You do not have to look for it: in **⚙ › Log & updates** press **Open the log folder**; the newest is the one with the latest date and time.

1. **Reproduce the problem**, so it ends up in the log.
2. Hover over the **dot** and note the message.
3. In ⚙ › Log & updates press **Copy report**: version, system, radio and the last log lines go to the clipboard. Paste them (Ctrl + V) into a message.
4. **Close CWK** and attach the **newest log** to an issue at <https://github.com/IZ0JNY/CWKey/issues>, or send it to IZ0JNY.
5. Write the **radio** (SunSDR2 DX, MB1, FLEX-8600, IC-7610, IC-7760…), the **system** (Windows 10, Windows 11), the **CWK version** (in ©) and **what you did** before the problem.

### Detailed log

In **⚙ › Log & updates** there is the **Detailed log** box. When it is on, the log also gets every callsign read by the skimmer (frequency, dB, WPM and text), every spot sent on the Telnet port, the programs that connect to the spot port, radio state changes and the IQ received each minute. It is only for testing: turn it on when the developer asks you to and turn it off afterwards. Each copy of CWK (chapter 28) writes its own file, with the session name in the file name.

## 27. Supporting CWK


CWK was born from a passion for CW. If you find it useful, a contribution helps Ivan IZ0JNY and Yasu JI0VIF keep developing it.

<div class="donate"><a class="pp free" href="https://paypal.me/IZ0JNY">Contribute with PayPal (as you wish)</a></div>

In the program the same window opens from **©** (credits) and from **⚙ › Log & updates › Contribution window…**

At the bottom of the contribution window and in the credits there is the list of **Donors**, those who have already contributed: thank you! The list is also in the welcome window and CWK updates it by itself from GitHub at every start.

![Credits](manual/en/v09-credits.png)

Thank you! 73 de IZ0JNY.

## 28. Several copies of CWK on the same PC


You can open **several copies of CWK at the same time**, for example two skimmers on two receivers or on two radios. Each copy is a **session** with its own settings and its own **spot port**.

1. Open CWK as usual.
2. Open it **a second time**: the window **"Open another copy of CWK?"** appears.
3. Choose an existing session or type the name of a **new session** (for example *Skimmer2*) and press **Open**.
4. The new session starts with a **copy of the settings** of the main one and with the **first free spot port** (7301, 7302…). Change radio, receiver or port in ⚙ as you like: the other copies do not change.

The session name shows in the window title and in the log file name. The QSO file (cwkey.adi) is shared by all copies. To open a session directly you can make a shortcut with the program name followed by `--session Skimmer2`, for example `CWK-EESDR.exe --session Skimmer2` (or `CWK-ICOM.exe`, `CWK-Flex.exe`).

### Spot port open to the network

In **⚙ › Skimmer & spots**, next to the Telnet port, the **From the network** box (off by default) lets **the other PCs on the network** connect to the spot port too, for example a program that collects the spots of several skimmers. The first time Windows asks for permission in the firewall: allow access.


---

CWK comes with no warranty. Developed by Ivan IZ0JNY and Yasu JI0VIF, with IC8TEM (parts from IP-TRX-CTRL). DeepCW is by e04 (MIT licence, <https://github.com/e04/web-deep-cw-decoder>). cty.dat is by AD1C (<https://www.country-files.com>). Some images come from CWKey 1.2 and may differ slightly; those marked "simulated" are reconstructions of the interface. Reports: <https://github.com/IZ0JNY/CWKey/issues>
