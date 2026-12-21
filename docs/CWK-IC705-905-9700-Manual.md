# CWK for IC-705 / IC-905 / IC-9700 1.9 — User manual

**CW decoder, skimmer and keyer for the Icom IC-705, IC-905 and IC-9700, with a single USB cable.**

Version 1.9 · Developed by Ivan IZ0JNY, Yasu JI0VIF and Daniel DA6NEL, with IC8TEM · DeepCW decoding by e04 · <https://github.com/IZ0JNY/CWKey>

![CWK for IC-705 / IC-905 / IC-9700 in Skimmer mode](manual/ic705/en/ic705-skimmer.png)

<div class="toc" markdown="1">

**Contents**

**Part 1 — Getting started**

1\. CWK for IC-705 / IC-905 / IC-9700: what it does  
2\. Installation  
3\. Connecting the IC-705  
4\. Connecting the IC-905  
5\. Connecting the IC-9700  
6\. No cable: Wi-Fi and network (LAN)  
7\. CWK for microwave operators: transverters  
8\. First start: callsign, radio, language, contribution  

**Part 2 — Using CWK**

9\. The CWK window at a glance  
10\. Decode: listen to and decode one station  
11\. Skimmer: all the stations inside the filter  
12\. Pile Up: working a DX in split  
13\. Contest: Enter, contest macros and serial numbers  
14\. DX Alert: get notified when a DX shows up  
15\. Transmitting and macros  
16\. Log QSO, Log4OM and DX cluster  

**Part 3 — Settings and help**

17\. Settings (⚙)  
18\. Shortcuts and mouse  
19\. Common problems  
20\. Reporting a problem and sending the log  
21\. Supporting CWK  

</div>

<div class="pb"></div>

# Part 1 — Getting started

## 1. CWK for IC-705 / IC-905 / IC-9700: what it does

**CWK for IC-705 / IC-905 / IC-9700** is the CWK version made **only for the Icom IC-705, IC-905 and IC-9700**. The first time you open it you choose which of the three you have. It connects to the radio with **a single USB cable** and does three things:

- it **decodes** the CW of the station you are listening to, letter by letter, with the **DeepCW** neural network and the **enhanced engine** that reads whole callsigns even when they are weak;
- with the **skimmer** it lists all the stations it hears, with callsign, country, speed and text;
- it **transmits** CW with the F1–F8 macros and the text line, using the radio's keyer.

### One thing to know: the IC-705, IC-905 and IC-9700 send only audio to the PC

The IC-705, IC-905 and IC-9700 have no **IQ** output (the one radios like the IC-7610 or the SunSDRs have). On the USB cable they send only the receive **audio**. So:

- decoding and the skimmer see **only the stations inside the radio filter**, about **3 kHz** around the frequency;
- the **panorama** at the top of the skimmer shows **only this range** (about 3.5 kHz): what you see is what CWK decodes. For other stations turn the knob or change frequency.

Are you a **microwave operator**? This is also the version **for microwave operators**: with the **XVTR** button and the transverter offsets CWK works up to 241 GHz and shows the real frequency (chapter 7).

To make the decoded range as wide as possible, use the widest CW filter in the radio (FIL1).

### What you need

- A PC with **Windows 10 or 11, 64-bit**.
- The **IC-705** with a **USB data cable** (micro USB on the radio side), the **IC-905** with a **USB-C** data cable on the controller, or the **IC-9700** with a USB A-B cable (the printer kind). Some cables only charge: with those the PC does not see the radio.
- Icom's **USB Driver** for your radio (chapters 3, 4 and 5).

## 2. Installation

### With the installer (recommended)

1. Download **CWK-IC705-905-9700-Setup.exe**.
2. Double-click the file. If Windows shows "Windows protected your PC", press **More info › Run anyway**.
3. Choose the setup language and accept the licence.
4. If you like, tick **Desktop icon**. Press **Install**.
5. At the end leave **Start CWK for IC-705 / IC-905 / IC-9700** ticked and press **Finish**.

The installer always puts the program **in the same folder**, **C:\Program Files\CWK IC705-905-9700**, and creates the **CWK for IC-705 - IC-905 - IC-9700** icon in the Start menu. To update, just install the new version over the old one: **settings, macros and log are kept**. If the program is open, the installer closes it by itself.

Since the folder never changes, you can make CWK start with Windows: copy the Start menu icon into the **Startup** folder (**Windows + R**, type `shell:startup`, Enter).

### Without installing (zip)

1. Download **CWK-IC705-905-9700.zip**.
2. Open the zip and extract **CWK-IC705-905-9700.exe** to a folder of your choice.
3. Double-click **CWK-IC705-905-9700.exe**.

### Uninstalling

**Windows Settings › Apps › CWK for IC-705 / IC-905 / IC-9700 › Uninstall**. Settings and log stay on the PC: if you reinstall you find them again.

## 3. Connecting the IC-705

### 1. The Icom driver

1. On the Icom website look for **IC-705 › Support › Downloads** and download the **USB Driver** (the same one used for WSJT-X or firmware updates).
2. Install it **before** connecting the cable.
3. Connect the USB cable to the IC-705 **[micro USB]** socket and switch the radio on.

Windows sees two COM ports, **IC-705 Serial Port A (CI-V)** and **IC-705 Serial Port B**, and a **USB Audio CODEC** sound card. CWK uses port **A** and the sound card: it finds them by itself.

### 2. In the radio

With the IC-705 factory settings there is **only one thing to check**:

| Where | Item | Value |
|---|---|---|
| MENU › SET › Connectors › USB AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **A4h** (factory) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (factory) |
| Radio **BK-IN** key | break-in | **SEMI** or **FULL**. If it is off, CWK turns SEMI on by itself before transmitting |

If you changed the CI-V address you do not need to set it back: CWK finds the radio with another address too. Unlike the IC-7300, the IC-705 **does not need** "CI-V USB Port" or "CI-V USB Baud Rate": its USB port is always fast.

### 3. In CWK

1. Open CWK. The first time, type your callsign and choose **Icom IC-705** as the radio (chapter 8).
2. CWK looks for the radio by itself: at the top left the **"Connected" LED** turns green and **IC-705** appears under it. Next to it is the frequency in large digits.
3. When it connects, CWK puts the radio in **CW** and reads keyer speed and pitch.

![CWK connected to the IC-705](manual/ic705/en/ic705-decodifica.png)

### The IC-705 band buttons

Under the frequency, the **RX BAND** row changes band with one click: **160m, 80m, 40m, 30m, 20m, 17m, 15m, 12m, 10m, 6m, 2m** and **70cm**. Each button **goes back to the last frequency you used on that band**; the first time it goes to the exact band start (1810, 3500, 7000, 10100, 14000, 18068, 21000, 24890, 28000, 50000, 144000, 432000 kHz). The button of the band you are on is lit.

![The band buttons with the IC-705, on 70 cm](manual/ic705/en/ic705-banda-70cm.png)

If the dot stays grey, hover over it with the mouse: it shows what to check step by step (see also chapter 19).

### Using the IC-705 with another program too

A COM port can be held open by **one program at a time**. If you also use a logger or WSJT-X on the same port, close it before opening CWK (or connect the logger to CWK via UDP, chapter 16).

## 4. Connecting the IC-905

The IC-905 works **only from 144 MHz up**: 2 m, 70 cm, 23 cm, 13 cm, 6 cm and, with the CX-10G option, 3 cm (10 GHz). No HF. The cable goes on the **controller** RC-905, not on the RF unit.

### 1. Icom's driver

1. On the Icom website look for **IC-905 › Support › Downloads** and download the **USB Driver**.
2. Install it **before** connecting the cable.
3. Connect a **USB-C data** cable to the controller **[USB]** (Type-C) socket and switch the radio on.

Windows sees two COM ports, **IC-905 Serial Port A (CI-V)** and **IC-905 Serial Port B**, and a **USB Audio CODEC** sound card. CWK uses port **A** and the sound card: it finds them by itself.

### 2. In the radio

| Where | Item | Value |
|---|---|---|
| MENU › SET › Connectors › USB/AV-OUT AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **ACh** (factory) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (factory) |
| Radio **BK-IN** key | break-in | **SEMI** or **FULL**. If it is off, CWK turns SEMI on by itself before transmitting |

### 3. In CWK

1. Open CWK. The first time, type your callsign and choose **Icom IC-905** as the radio (chapter 8). If you had chosen the 705: **⚙ › Connection › Radio type › Icom IC-905** and **Save**.
2. At the top left the **"Connected" LED** turns green and **IC-905** appears under it.
3. CWK puts the radio in **CW** and reads the keyer speed and pitch.

### The IC-905 band buttons

With the IC-905 the **RX BAND** row shows only its bands: **2m**, **70cm**, **23cm**, **13cm**, **6cm** and **3cm**. Each button goes back to the last frequency used on that band; the first time it goes to the exact start (144.000, 432.000, 1296.000, 2320.000, 5760.000, 10368.000). The **3cm** button works only if the radio has the 10 GHz unit (CX-10G).

![The band buttons with the IC-905, on 10 GHz](manual/ic705/en/ic905-banda-3cm.png)

On 10 GHz the radio uses a longer number for the frequency (6 bytes instead of 5): CWK knows it and handles it by itself.

## 5. Connecting the IC-9700

The IC-9700 works on **2 m, 70 cm and 23 cm**. The USB cable goes into the **[USB]** socket on the back of the radio (A-B cable, the printer kind).

### 1. Icom's driver

1. On the Icom website look for **IC-9700 › Support › Downloads** and download the **USB Driver**.
2. Install it **before** connecting the cable.
3. Connect the USB cable to the **[USB]** socket on the back and switch the radio on.

Windows sees two COM ports, **IC-9700 Serial Port A (CI-V)** and **IC-9700 Serial Port B**, and a **USB Audio CODEC** sound card. CWK uses port **A** and the sound card: it finds them by itself.

### 2. In the radio

| Where | Item | Value |
|---|---|---|
| MENU › SET › Connectors › USB AF/IF Output | **Output Select** | **AF** |
| MENU › SET › Connectors › CI-V | **CI-V Address** | **A2h** (factory) |
| MENU › SET › Connectors › CI-V | **CI-V Transceive** | **ON** (factory) |
| Radio **BK-IN** key | break-in | **SEMI** or **FULL**. If it is off, CWK turns SEMI on by itself before transmitting |

CWK follows the **Main** band (the selected one). It finds the USB port speed by itself.

### 3. In CWK

1. The first time, type your callsign and choose **Icom IC-9700** as the radio (chapter 8). If you had another radio: **⚙ › Connection › Radio type › Icom IC-9700** and **Save**.
2. At the top left the **"Connected" LED** turns green and **IC-9700** appears under it.
3. CWK puts the radio in **CW** and reads the keyer speed and pitch.

### The IC-9700 band buttons

With the IC-9700 the **RX BAND** row shows **2m**, **70cm** and **23cm** (the first time 144.000, 432.000, 1296.000, then the last frequency used). Next to them is the **XVTR** button for transverters (chapter 7).

![The band buttons with the IC-9700, on 23 cm](manual/ic705/en/ic9700-banda-23cm.png)

## 6. No cable: Wi-Fi and network (LAN)

CWK can connect to the radio **without the USB cable too**, through your home network: the **IC-705** with its **Wi-Fi**, the **IC-905** and **IC-9700** with the **LAN** socket. Both the commands (CI-V: frequency, bands, CW transmission) and the receive audio that CWK decodes go over the network. PC and radio must be on the **same network**.

### In the radio

1. **IC-705**: MENU › SET › **WLAN Set**: connect the radio to your Wi-Fi network, then **Remote Settings**. **IC-905 / IC-9700**: MENU › SET › **Network** (LAN cable connected).
2. **Network Control** = **ON**. It takes effect after switching the radio **off and on**.
3. **Network User1 ID** and **Network User1 Password**: choose a user and a password. You will type them in CWK.
4. Read the radio's **IP address** (in the network menu, Connection Status), for example 192.168.1.50.

### In CWK

In **⚙ › Connection**, under **Connection**, choose **Network (Wi-Fi / LAN)** and type the radio's IP address, user and password. Press **Save**: CWK connects and "connected over the network" appears at the top.

![Network link: the radio's IP address, user and password](manual/ic705/en/ic705-rete-impostazioni.png)

If the user or password is wrong, CWK says so at the top and in the log. If the radio is already used by another network program (for example RS-BA1 or wfview), close it first.

The network link follows the Icom protocol opened and documented by **wfview** (Elliott Liggett W6EL and Phil Taylor M0VSE, GPL-3.0 license, <https://gitlab.com/eliggett/wfview>). Thank you!

## 7. CWK for microwave operators: transverters

This is also the CWK version **for microwave operators**, with **transverter offsets**. If you use the radio as the **intermediate frequency (IF)** of a transverter, CWK shows the **real frequency**. For example, with the 10 GHz transverter and the radio on 144.000 MHz, CWK shows **10368.000 MHz**.

If you use no transverter, leave the **XVTR** button off and do nothing: CWK works as with any IC-705, IC-905 or IC-9700.

### Turning it on

1. Take the radio to the transverter IF: **2 m (144)** or **70 cm (432)**.
2. Press the **XVTR** button in the **RX BAND** row. It turns **orange** and the buttons for your transverter bands appear next to it, that is the bands ticked in **⚙ › Connection** (by default only **10G**; possible 1,2G 2,4G 5,7G 10G 24G 47G 76G 122G 134G 241G).
3. Click the band of the transverter you use, for example **10G**. It turns **orange** too and CWK takes the radio to the IF: the first time to the exact band start (with 10G and offset 10224 the radio goes to 144.000 and CWK shows 10368.000), then to the last frequency you used on that transverter. If you have several transverters on 2 m (for example 10, 24 and 47 GHz), you switch between them with one click.
4. From then on the frequency is the real one **everywhere in CWK**: at the top, in the skimmer, in spots, in the log and in the cluster. On the radio you still see the IF frequency (for example 144.000).
5. When you click a station, a spot or the frequency, CWK **subtracts the offset by itself** and sends the IF frequency to the radio. You always see and click the real frequency.
6. To turn it off press **XVTR** again. A radio band button (2m, 70cm…) also turns the transverter off.

![XVTR on 10 GHz: radio on 144.000, CWK shows 10368.000](manual/ic705/en/ic705-xvtr-10ghz.png)

### The transverter turns on only on its IF

Offsets work **only with a 2 m (144 MHz) or 70 cm (432 MHz) IF**. The transverter turns on only if the radio is on its IF. If the radio is on another band, the transverter **stays off**: the band button turns **red**, hovering over it you read for example "off: tune the radio to 2m", and the frequency shown stays the radio's. When you take the radio to the IF, the transverter turns on by itself.

![XVTR with IF 144 and radio on 23 cm: it stays off](manual/ic705/en/ic9700-xvtr-if-sbagliata.png)

### Offsets: everyone sets their own

In **⚙ › Connection** there is **one row per band** (1.2 / 2.4 / 5.7 / 10 / 24 / 47 / 76 / 122 / 134 / 241 GHz). Each one has a **tick box**: tick the bands of the transverters you use, and only those appear next to the XVTR button. Then type your transverter **offset** in MHz, that is its local oscillator (real frequency = radio frequency + offset), and choose the **IF**, **2m** or **70cm**: it is only the radio band, the offset gives the exact IF frequency (for example IF 435 MHz for 10 GHz: offset 9933). The offset is free, decimals too: for example **10224**, **10223** or **10223.995**. Press **Save**.

If your radio already reports the final transverter frequency (for example the IC-9700 with the **SQ6EMM** firmware, showing 10368 MHz), **leave the XVTR button off**: CWK reads the full frequency, and with XVTR on the offset would be added twice.

At first every row is filled with the most common offset. If you change the IF and the offset was the suggested one, CWK puts in the suggested one for the new IF.

| Band | Offset with IF 144 MHz | Offset with IF 432 MHz |
|---|---|---|
| 1.2 GHz (1296) | 1152 | 864 |
| 2.4 GHz (2320) | 2176 | 1888 |
| 5.7 GHz (5760) | 5616 | 5328 |
| 10 GHz (10368) | 10224 | 9936 |
| 24 GHz (24048) | 23904 | 23616 |
| 47 GHz (47088) | 46944 | 46656 |
| 76 GHz (76032) | 75888 | 75600 |
| 122 GHz (122250) | 122106 | 121818 |
| 134 GHz (134928) | 134784 | 134496 |
| 241 GHz (241920) | 241776 | 241488 |

![Transverter offsets, one row per band, in ⚙ › Connection](manual/ic705/en/ic9700-xvtr-impostazioni.png)

With the IC-905, which reaches 10 GHz by itself, the transverter is usually for **24, 47 and 76 GHz**.

## 8. First start: callsign, radio, language, contribution

![Welcome window](manual/ic705/en/ic705-prima-apertura.png)

The first time you open CWK the welcome window appears. It asks only two things:

1. **Your callsign**. While you type it, the country and your **CQ and ITU zones** appear below, recognised from the prefix.
2. **Your radio**: choose **Icom IC-705**, **Icom IC-905** or **Icom IC-9700**. Below you read briefly how to connect it and the audio limit (chapter 1).
3. Press **Start**.

If you change radio later (for example from the 705 to the 9700), choose the other one in **⚙ › Connection › Radio type** and press **Save**: CWK reconnects and shows the band buttons of the new radio.

![Choosing the radio](manual/ic705/en/ic705-elenco-radio.png)

At the bottom of the window you find the names of the **donors** who help CWK. Everything can be changed later with the **⚙** button. To see this window again: **⚙ › Log & updates › Initial setup…**

### Language

CWK speaks **Italian, English, Spanish, French, Russian and German**. In **⚙ › Station › Language** choose **Automatic** (the installer language, or the Windows one) or a fixed language. The new language applies **from the next start**.

### The contribution window

After you have used it for a while, the **voluntary contribution** window appears once: if you like CWK you can send a small contribution with the **Contribute with PayPal (as you like)** button, or just close it. With **Don't show again** it does not come back. It blocks nothing: the program works fully in any case (chapter 21).

<div class="pb"></div>

# Part 2 — Using CWK

## 9. The CWK window at a glance

![The CWK for IC-705 / IC-905 / IC-9700 window](manual/ic705/en/ic705-decodifica.png)

**At the top, from the left:**

| Button or area | What it is for |
|---|---|
| **Disconnect / Connect** | Closes or reopens the link with the radio without closing CWK. Below it, the **"Connected" LED** and the model (**IC-705**, **IC-905** or **IC-9700**). |
| **Dot and frequency** | Green = connected and in CW, orange = the radio is not in CW, grey = radio not found (hover for help). **RX 14025.00 / CW** is the receive frequency. With split, a red **TX** line with the transmit frequency appears below. |
| **XIT** with arrows | Small transmit split for pile-ups (chapter 10). |
| **SPLIT** | Split on or off (chapter 12). |
| **WPM, ratio, S/N** | Speed of the received station, dash/dot ratio and signal/noise. |
| **Decode / Skimmer / Macro** | The three tabs of the program. |
| **◐ 📌 © ⚙** | ◐ background transparency; 📌 always on top; © credits; ⚙ settings. |
| **RX BAND** | One click takes the radio to that band. IC-705: 160m … 6m, 2m, 70cm. IC-905: 2m, 70cm, 23cm, 13cm, 6cm, 3cm. IC-9700: 2m, 70cm, 23cm. |
| **XVTR** | Turns the transverter on or off. When on, the buttons of the ticked bands (1,2G … 241G) appear next to it: the one in use is orange and the frequency shown is the real one; red if the radio is not on the IF (chapter 7). |

**In the middle** is the **waterfall** with the letters under the signals (Decode tab) or the **panorama** and the list of stations (Skimmer tab). Under the waterfall: **DX Alert**, **Pile Up**, **Contest**, **599**, the **☀** slider, **Cluster**, **AFC**, **● Rec** and **✕ Clear**.

The **☀** slider is the **brightness**: darker to the left, brighter to the right. It is also in the **SKIMMER** row and works for both the waterfall and the panorama: move one and the other follows. On the waterfall, **Shift + wheel** does the same, **Ctrl + wheel** changes the intensity and the **wheel** the speed.

**At the bottom**: the macro keys **F1 … F8**, the **text line** to transmit (Enter), the **Callsign** box, your speed **WPM**, **Log QSO** and **Stop** (Esc).

## 10. Decode: listen to and decode one station

This is the everyday screen: you listen to a station, read it and answer.

### Step by step

1. Press the **Decode** tab at the top.
2. **Bring the station onto the blue line**: turn the radio knob, or **click its trace** in the waterfall. The radio moves and puts that signal on the pitch.
3. After about 2 seconds the text appears under the waterfall and in the text area. Grey letters turn white when DeepCW is sure.
4. At the top you read the station's **speed** (WPM), the dash/dot ratio and the signal-to-noise.
5. The station's **callsign** is orange when it is in the database: **one click** and it goes into the Callsign box at the bottom.
6. Answer with the macros (chapter 15) and log with **Log QSO** (chapter 16).

### The waterfall

![The waterfall explained](manual/en/ill-cascata.png)

The waterfall is **horizontal**: time runs from left to right and audio frequency is vertical. So the letters sit right under the dots and dashes that produced them.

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

With the IC-705, IC-905 and IC-9700 the XIT is a **real split**: CWK puts **VFO B** a few Hz away from VFO A and turns on the radio's **SPLIT**. You listen on A, your call goes out on B.

### The other buttons in the row under the waterfall

- **Cluster**: shows or hides the DX cluster callsigns (light blue with ◆).
- **AFC**: auto-centering. When on, CWK moves the VFO to keep the signal on the pitch. Off by default: the decoder follows the station by itself.
- **● Rec**: saves the **last minute of audio** to a WAV file in Documents › CWK. Useful to send the developer a signal that does not decode well.
- **✕ Clear** (Ctrl + Del): clears the text and the letters under the waterfall.

### Frequency change

When you turn the knob or change band (at least 300 Hz, once the knob stops) the screen clears by itself. If you go to a signal the skimmer was already following, the screen starts with the text the skimmer had decoded. Clicks on the waterfall do not clear. It can be turned off in ⚙ › Decoding › Frequency change.

## 11. Skimmer: all the stations inside the filter

The skimmer decodes **all** the CW signals arriving with the radio audio and lists them, while you keep working. With the IC-705, IC-905 and IC-9700 it sees the stations **inside the filter** (about 3 kHz), and the **panorama** above the list shows exactly that range: each peak is a station in the list.

![The skimmer](manual/ic705/en/ic705-skimmer.png)

### Step by step

1. Press the **Skimmer** tab. The skimmer turns on by itself and after a few seconds the rows appear.
2. On the panorama, a green tick under each peak marks the station; the line above tells how many stations there are and that decoding is inside the filter (~3 kHz).
3. **Click on the panorama** on a signal: the radio goes there. **Right-click**: you transmit there in split. To see other stations turn the radio knob.
4. If you want fewer rows, turn on **CQ only** (only stations calling CQ or TEST) and/or **New only** (only stations new for you).
5. **Double-click a row**: the radio goes to that station and CWK switches to Decode, with the text the skimmer had already read at the top.
6. The skimmer keeps working in the background when you go back to Decode. To stop it press **ON** (it becomes **OFF**).

### The list columns

| Column | What it shows |
|---|---|
| **Frequency** | The frequency of each station. |
| **Callsign** | The recognised callsign, coloured from your log (green new, yellow other band, grey dupe). |
| **Country** | The country prefix; hover for the name. |
| **CQ** | Light-blue label when the station calls CQ or TEST. |
| **WPM** | The speed of that station. |
| **Text** | What the station is sending, updated continuously. |

### Trust: only well decoded rows

The **Trust** button, on the right above the list, is **on by default**: the skimmer shows only rows with a trusted callsign or readable text. Switch it off when you want to see everything the skimmer hears, even the weakest and most uncertain stations.

The skimmer **hides by itself** rows that are almost certainly noise: scattered letters, only very short elements, a carrier ("ESIESIESI") or a beacon that always repeats the same block with no callsign.

## 12. Pile Up: working a DX in split

In DX pile-ups the DX transmits on one frequency and listens to the callers a little higher ("UP"), each time on a different frequency. CWK helps in two ways: with the **XIT** for a tight split (a few Hz, chapter 10) and with **Pile Up** mode for a wide split.

### How it works

The skimmer also decodes the callers. The station sending "599" or "5NN" is the one the DX **has just worked**: so that is where the DX was listening. With the last two frequencies CWK works out where the DX is going.

Pile Up is switched on **by hand only**: CWK works for you when you ask, with no false alarms.

### Step by step

1. Tune the DX and open the **Skimmer** tab.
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

**With the IC-705, IC-905 and IC-9700** the skimmer decodes only inside the filter (about 3 kHz): Pile Up finds the callers' 599s only if they are in the filter. Use the widest CW filter and keep the DX at the low edge of the filter, so calls a few kHz up get in too. Split uses VFO B and the radio's SPLIT.

### SPLIT button and TX line

Next to **XIT** there is the **SPLIT** button. It lights up when split is on in the radio, even if you turned it on from the radio.

- **Press it to turn split on**: the transmit frequency (VFO B) stays where you put it with a right-click on the skimmer, if it is within 20 kHz; otherwise it goes **1 kHz up** from the receive frequency.
- **Press it again to turn split off**: XIT goes off too.
- With split on, a **red line** under the frequency shows the transmit frequency and the offset, for example `TX 14027.50 · UP 2.50` (`DOWN` when you transmit below).
- Left-click on the skimmer or the waterfall: receive. Right-click: transmit.

![How to read the 599 arrows](manual/en/ill-pileup.png)

CWK also recognises the DX's most common patterns: **fixed**, **going up**, **going down**, **back and forth** (as in this example).

![The DX goes back and forth](manual/en/v07-599-pattern.png)

## 13. Contest: Enter, contest macros and serial numbers

In a contest speed counts. With the **Contest** button on, the **Enter** key in the callsign box does almost everything.

### What changes with Contest on

- The **Contest** button is blue.
- **F1–F8** and **Shift + F1–F8** become the **contest macros**, which you write in **⚙ › Contest** (chapter 17). The normal macros stay saved and come back when you turn Contest off.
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
2. Check the **contest macros** (they can be changed, chapter 17). Press **Save**.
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

## 14. DX Alert: get notified when a DX shows up

Waiting for a DXpedition or a rare station? Type its callsign in **DX Alert** and CWK tells you as soon as it decodes it, **anywhere in the skimmer**.

![DX Alert: the callsign to look for](manual/en/v07-dxalert.png)

### Step by step

1. Press **DX Alert** (under the waterfall, or in the skimmer).
2. A small window opens: type the DX callsign (for example `9A44A`) and press **OK**.
3. The button turns **yellow** and shows **DX Alert 9A44A**.
4. Make sure the skimmer is on (**ON**): it is the skimmer that looks for the DX. With the IC-705, IC-905 and IC-9700 the DX must pass **inside the radio filter**.
5. **When CWK decodes the DX** for the first time, in the skimmer:
    - the **DX Alert button blinks** yellow;
    - in the skimmer its **callsign blinks** red and white in the **callsign column** (the decoded text does not blink).
6. **Double-click its row**: the radio goes to the DX and switches to Decode.
7. If you also turn on **Pile Up**, the Pile Up line shows the DX and its frequency, and the DX's own 599s are not counted as callers.
8. To change DX press **DX Alert** again and type another callsign. To turn it off, delete the callsign and press **OK**: the button goes grey again.

Blinking continues while the DX is heard; if it is not decoded for two minutes it stops and the button stays steady yellow.

### The DX ALERT card

When you type a DX in **DX Alert**, the **⚠ DX ALERT** card with the callsign in big letters appears on the right. When the skimmer hears the DX the card blinks; **one click** on the card takes the radio to its frequency.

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

The contest macros are edited in **⚙ › Contest** instead (chapter 17).

### What you can write in macros

| Write | Becomes |
|---|---|
| `{MYCALL}` | your callsign |
| `{CALL}` | the callsign in the box at the bottom |
| `{RST}` | the report (usually 599) |
| `{NR}` | the three-digit serial number (with cut numbers if on, only with Contest on) |
| `{NAME}` | your name |
| <code>&#124;SK&#124;</code> <code>&#124;KN&#124;</code> <code>&#124;AR&#124;</code> <code>&#124;BT&#124;</code> | prosigns with joined letters |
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

# Part 3 — Settings and help

## 17. Settings (⚙)

The **⚙** button opens the settings, split into tabs. **Save** keeps the changes, **Cancel** discards them.

### Connection

![⚙ › Connection with the IC-705](manual/ic705/en/ic705-impostazioni.png)

| Setting | What it does | Default |
|---|---|---|
| **Radio type** | **Icom IC-705**, **Icom IC-905** or **Icom IC-9700**. | Icom IC-705 |
| **USB port** | **Automatic (I'll find it)**: CWK tries the COM ports and uses the one where the radio answers. Choose the COM port by hand only if automatic does not find it (in Device Manager it is "IC-705 Serial Port A (CI-V)", or "IC-905 / IC-9700 Serial Port A (CI-V)"). | Automatic |
| **XVTR offset 1.2 … 241 GHz** | One row per band: the tick box (the band appears next to XVTR), your transverter offset in MHz (free, decimals too) and the IF, 2m or 70cm (chapter 7). | Common offsets with IF 144 |
| **Sound card** | **Automatic**: the radio's "USB Audio CODEC". Choose another only if automatic picks the wrong one (for example with two Icom radios connected). | Automatic |
| **PTT → CW delay (ms)** | With the IC-705, IC-905 and IC-9700 the delay is set in the radio (BK-IN Delay). | 30 |

### Station

| Setting | What it does | Default |
|---|---|---|
| **Language** | Automatic, Italiano, English, Español, Français, Русский or Deutsch. Applies from the next start. | Automatic |
| **My callsign** | Goes into the macros in place of `{MYCALL}`, into the log and into the cluster login. | — |
| **My zones (CQ, ITU)** | Recognised by themselves from the callsign. | from callsign |
| **My name** | Goes into the macros in place of `{NAME}`. | — |
| **Report** | Goes into the macros in place of `{RST}`. | 599 |

### Display

Waterfall intensity, **brightness** (☀), **zoom** of the whole window (also Ctrl + "+" / "−" / 0), font and size of decoded text, skimmer and macro keys, **text colour**, **background colour**, **Large text** (one tick for those who see poorly) and **colours from your log** (new green, other band yellow, dupe grey). Colours show at once in the main window.

### Decoding

| Setting | What it does | Default |
|---|---|---|
| **Engine** | Ticked = **DeepCW** (neural network, about 2 s delay, far fewer errors). Unticked = classic (answers at once). | DeepCW |
| **Pitch from the radio** | Uses the radio CW pitch. Leave it on. | on |
| **Auto lock** | The decoder follows the station even a few tens of Hz off. | on |
| **Auto-centre (AFC)** | Moves the VFO to keep the signal on the pitch (also with the AFC button). | off |
| **Frequency change** | Clears the screen when you change frequency or band. | on |
| **Callsign database** | MASTER.SCP or similar; empty = the one inside CWK. Known callsigns turn orange. | empty |

### Skimmer & spots

With the IC-705, IC-905 and IC-9700 the skimmer uses the filter audio: **Bandwidth**, **Inverted spectrum** and the spot colours on the radio panorama **have no effect** (the radio shows no spots). These do apply:

| Setting | What it does | Default |
|---|---|---|
| **Detection threshold (dB)** | How far a signal must stand above the noise to be decoded. | 5 |
| **Signals with DeepCW** | How many signals to decode with the neural network. | 48 |
| **Spots to logging programs** | CWK's small DX cluster, a Telnet server on localhost (port **7300**). | on |
| **Cluster** / **Address** / **Port** | DX cluster spots on the waterfall (Log4OM on `127.0.0.1:7373` or a node on the network). | off |

### Contest

Serial number (`{NR}`), **Reset to 001**, cut numbers (0 → T, 9 → N) and the **contest macros** F1–F8 and Shift + F1–F8 (chapter 13).

### Log & updates

| Setting | What it does | Default |
|---|---|---|
| **UDP send** / **Format** / **Address** / **Port** | Sends the QSO to the logging program (Log4OM, like WSJT-X/JTDX) on `127.0.0.1:2237`. | on |
| **ADIF file** | Where each QSO is appended. Empty = Documents › CWKey › cwkey.adi. | empty |
| **Log for the developer** | **Open the log folder** and **Copy report** (chapter 20). | — |
| **See the windows again** | **Initial setup…** and **Contribution window…** | — |

## 18. Shortcuts and mouse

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

## 19. Common problems

- **Grey dot, "IC-705 not found"**: is Icom's **USB Driver** installed? Is the cable a **data** cable (not charge-only) in the **[micro USB]** socket? Is the radio on? No other program (logger, WSJT-X, RS-BA1…) may hold the COM port open. Try choosing the "IC-705 Serial Port A (CI-V)" COM port by hand in **⚙ › Connection**.
- **IC-905 not found**: the **USB-C** cable goes into the **controller** (RC-905), with the IC-905 **USB Driver** installed; in **⚙ › Connection** **Icom IC-905** must be chosen.
- **IC-9700 not found**: cable in the **[USB]** socket on the back, IC-9700 **USB Driver** installed, and **Icom IC-9700** chosen in **⚙ › Connection**.
- **With the transverter the frequency is slightly off**: correct that band's offset in **⚙ › Connection** (XVTR offset) (chapter 7).
- **The radio is not found after changing the CI-V address**: CWK looks for it with other addresses too; if that is not enough set **CI-V Address = A4h** (IC-705), **ACh** (IC-905) or **A2h** (IC-9700) in the radio.
- **Right frequency but no decoding**: in the radio **MENU › SET › Connectors › USB AF/IF Output** (IC-905: **USB/AV-OUT AF/IF Output**) **› Output Select = AF**. In Windows check **Settings › Privacy › Microphone › Let desktop apps access your microphone = On**. In **⚙ › Connection › Sound card** try choosing "USB Audio CODEC" by hand.
- **The dot is orange**: the radio is not in CW. CWK puts it in CW when it connects; if you change it by hand, put it back in CW.
- **The skimmer panorama is empty**: wait a few seconds after connecting; if it stays empty, disconnect and reconnect with **Disconnect / Connect**.
- **The skimmer does not find stations I hear further away**: that is normal with the IC-705, IC-905 and IC-9700, it decodes only inside the filter (chapter 1). Turn the knob to bring them into the filter.
- **Macros do not transmit**: check that the radio is in CW. If break-in is off CWK turns SEMI on by itself (it says so at the top); if it still does not transmit, set **BK-IN** to SEMI or FULL by hand.
- **The first dot is cut when transmitting**: increase **BK-IN Delay** in the radio.
- **The decoded text is full of random letters**: the station is too weak or there is QRM; narrow the radio filter, or keep **Trust** on in the skimmer.

## 20. Reporting a problem and sending the log

The fastest way to get a problem fixed is to send the developer CWK's **log file**, a text file where CWK writes everything that happens with the radio.

| System | Folder | File |
|---|---|---|
| Windows | `C:\Users\<name>\Documents\CWKey` | **cwkey-log_…txt** |

At every start CWK opens a new log, with **callsign, radio, date and time** in the name, for example `cwkey-log_IZ0JNY_IC-705_2026-12-04_1325.txt`: whoever receives it knows at once whose it is and when. CWK keeps the **last 10** and deletes older ones.

You do not have to look for it: in **⚙ › Log & updates** press **Open the log folder**; the newest is the one with the latest date and time.

1. **Reproduce the problem**, so it ends up in the log.
2. Hover over the **dot** and note the message.
3. In ⚙ › Log & updates press **Copy report**: version, system, radio and the last log lines go to the clipboard. Paste them (Ctrl + V) into a message.
4. **Close CWK** and attach the **newest log** to an issue at <https://github.com/IZ0JNY/CWKey/issues>, or send it to IZ0JNY.
5. Write the **radio** (IC-705, IC-905 or IC-9700, with its firmware version), the **system** (Windows 10, Windows 11), the **CWK version** (in ©) and **what you did** before the problem.

### Detailed log

In **⚙ › Log & updates** there is the **Detailed log** box. When it is on, the log also gets every callsign read by the skimmer (frequency, dB, WPM and text), every spot sent on the Telnet port, the programs that connect to the spot port and radio state changes. It is only for testing: turn it on when the developer asks you to and turn it off afterwards.

## 21. Supporting CWK

CWK was born from a passion for CW. If you find it useful, a contribution helps Ivan IZ0JNY and Yasu JI0VIF keep developing it.

<div class="donate"><a class="pp free" href="https://paypal.me/IZ0JNY">Contribute with PayPal (as you wish)</a></div>

In the program the same window opens from **©** (credits) and from **⚙ › Log & updates › Contribution window…**

At the bottom of the contribution window and in the credits there is the list of **Donors**, those who have already contributed: thank you! The list is also in the welcome window and CWK updates it by itself from GitHub at every start.

Thank you! 73 de IZ0JNY.


---

CWK comes with no warranty. Developed by Ivan IZ0JNY, Yasu JI0VIF and Daniel DA6NEL, with IC8TEM (parts from IP-TRX-CTRL). DeepCW is by e04 (MIT licence, <https://github.com/e04/web-deep-cw-decoder>). The network link follows the Icom protocol documented by wfview (W6EL and M0VSE, GPL-3.0, <https://gitlab.com/eliggett/wfview>). cty.dat is by AD1C (<https://www.country-files.com>). The CWK for IC-705 / IC-905 / IC-9700 screenshots are made with a simulated radio; some crops come from the other CWK versions and may differ slightly. For questions and problems contact us: <https://github.com/IZ0JNY/CWKey/issues> · ivan@iz0jny.it · Telegram group <https://t.me/CWKeySupport>
