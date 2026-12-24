# CWK Aurora

**A CW decoder for signals reflected by the aurora. How to use it, and why it works this way.**

Ivan De Cesaris IZ0JNY · 24 December 2026 · version 1.0, a test version

![The CWK Aurora window](manual/aurora/en/on4khg.png)

This picture is the real program after reading a real recording of ON4KHG via aurora, opened with **Open file**.

## In short

- Mike GD6ICR asked for a decoder for aurora CW, where the note is not a tone but a hiss. This program is my answer.
- Normal CW decoders listen through a narrow filter. On aurora they catch only a small part of the signal, and what they catch jumps up and down at random. CWK Aurora **adds up the power over the whole width of the hiss** instead.
- On two live aurora recordings the normal decoders read nothing useful. CWK Aurora reads part of the text: the report, parts of the locators and most of both callsigns. **It does not read everything**, and this document shows the errors too.
- It reads live from the radio, and it also reads **MP3 and WAV recordings** without any radio.
- It is a small, separate program for Windows and the Icom **IC-705, IC-905 and IC-9700**.
- It is a test version. It has not been published, and it has been tried with simulated radios, not yet with a real one.

# Part 1. Using the program

## 1. What you need

- A PC with 64-bit Windows.
- To read a recording, nothing else: go straight to chapter 5.
- To read live, an IC-705, IC-905 or IC-9700, connected by USB cable or over the network (Wi-Fi or LAN).
- For the USB cable, the **USB Driver** for your radio from the Icom website. Install it before connecting the cable.

The program comes in two forms: an installer (**CWK-Aurora-Setup.exe**) and a zip with the single file **CWK-Aurora.exe**, which runs without installing. It has its own folder and its own settings, so it does not touch CWK or its settings.

## 2. Setting up the radio

These two settings matter more than anything in the program:

| Setting | Value | Why |
|---|---|---|
| Receive filter | **2 to 3 kHz wide** | A narrow CW filter cuts away most of the hiss before the program can hear it |
| AGC | **slow or off** | A fast AGC raises the noise in the gaps, and the gaps are what separates dots from dashes |

For the USB cable, check also:

| Menu | Item | Value |
|---|---|---|
| SET › Connectors › USB AF/IF Output (905: USB/AV-OUT AF/IF Output) | Output Select | **AF** |
| SET › Connectors › CI-V | CI-V Address | the factory one (705: A4h, 905: ACh, 9700: A2h) |

For the network: switch **Network Control** on in the radio, set a user and a password, switch the radio off and on, and note its IP address.

## 3. Connecting

1. Press **⚙**.
2. Choose the radio and the link: **USB cable** or **Network (Wi-Fi / LAN)**.
3. With the cable leave **Automatic**: the program looks for the COM port and the sound card by itself. With the network type the address, user and password.
4. Press **OK**, then **Connect**. When the radio answers, the frequency appears at the top and the dot at the bottom left turns green.

![Network link settings](manual/aurora/en/on4khg-rete.png)

Only one program at a time can use the COM port. Close other programs that use it first.

## 4. Reading

| In the window | What it is |
|---|---|
| Waterfall | The received audio from 200 to 2900 Hz, time from left to right. The two green lines are the band in use |
| **Band** | **Auto** finds where the signal is. If it gets it wrong, choose a width from 200 to 2000 Hz and click on the waterfall to set the centre |
| White letters | Both internal readings agree |
| Grey letters | Only one of the two readings found this letter: treat it as doubtful |
| **✕ Clear** | Empties the text |
| **● Rec** | Saves the last minute of audio as a WAV file in Documents › CWK-Aurora |

The text comes about **3 seconds after** the signal, because the program waits to compare the two readings. A white letter is more reliable but not guaranteed.

## 5. Reading a recording

1. Press **Open file** and choose an **MP3** or **WAV** file. No radio is needed. If one is connected, the program disconnects it.
2. The file is read about 10 times faster than real time: half a minute of recording takes 3 to 4 seconds. No sound is played.
3. The text starts on a new line, so you can open several files one after the other and compare them. The file name is at the top and the seconds already read are at the bottom left.
4. To try another band width, change **Band** and open the file again.

The same file with the same settings always gives the same text. The same recording converted to another format can change a few letters, because the signal is at the limit.

## 6. Transmitting

Type the text in the bottom line and press **Enter**. The radio's own keyer sends it, at the speed shown in WPM. **Stop**, or the **Esc** key in that line, stops it. If break-in is off in the radio, the program switches on semi break-in, because otherwise the radio does not transmit.

# Part 2. Why it works this way

## 7. The problem: there is no tone

In normal CW the note is a thin line. A decoder puts a narrow filter on it, and everything outside is noise to throw away. After the aurora, the same signal is spread over hundreds of hertz, perhaps more than 1 kHz on 144 MHz, and sounds like a hiss that switches on and off.

A narrow filter on this hiss has two problems:

- **It throws the signal away.** With 1000 Hz of hiss and a 40 Hz filter, only about 4 % of the energy gets through.
- **What is left is random.** Inside a narrow slice the hiss rises and falls by itself, even while the key is down. Those dips look like gaps between dots.

![The same five letters: spectrum, narrow filter, summed power](manual/aurora/en/fig-sig.svg)

This is a real piece of the ON4KHG recording. The orange line is what a narrow filter hears: no Morse is visible. The blue line is the same moment with the power summed over the band, and now N J O 1 0 can be read by eye.

## 8. The idea: add power, do not rebuild a tone

It is tempting to try to rebuild the original note. It cannot work: each slice of the hiss has its own random phase, so the slices do not add up to a tone, they cancel each other. **Power has no phase**, so it can always be added.

It also becomes steadier. One slice alone goes up and down wildly. Many slices added together do not, because they rarely fade at the same moment. So the wide signal, which is a problem for a normal decoder, becomes an advantage here.

![From the audio to the text](manual/aurora/en/fig-flow.svg)

## 9. Step by step

1. **Short slices.** The audio is cut into slices of 16 ms, one every 5 ms. Short enough to see the dots, and each frequency row is 62.5 Hz wide.
2. **Every row has its own noise.** The noise of each row is measured from its low values over the last 6 seconds, that is when the key is up. Each row is divided by its own noise, so a noisy row does not dominate.
3. **Finding the band.** The rows of the signal go up and down **together**, because the same key moves them. Noise rows each go their own way. The program looks for the rows that move together, and that is the band. It does not use the radio's pitch, because the aurora can also shift the signal.
4. **Stronger rows count more.** Rows where the signal is stronger get more weight. In the simulator this was better than equal weights.
5. **Narrow stations are left out.** A row much stronger than its neighbours is a normal station inside the hiss, and it is excluded.
6. **Averaging over half a dot.** I tried 0.3 to 0.5 dots: 0.5 was the best. The result is the envelope, the blue line above.
7. **A lower threshold.** With summed power the difference between key down and key up is small. The threshold of the normal decoder would rarely open, so here it is lower, and it follows the width of the band.

## 10. Two readings, one text

The envelope is read in two ways:

- **Classic decoder**: measures dots, dashes and gaps.
- **DeepCW**, a neural network by e04. It only knows real tones, so the envelope is used to key a **clean 800 Hz tone**, which is given to DeepCW. A little white noise is added, because DeepCW made fewer errors with it than with a perfectly clean tone.

In the simulator the classic decoder was better. On the real recordings DeepCW was better. Neither wins every time, so the program compares both, letter by letter, with the envelope: does the energy sit where the dots and dashes of that letter should be? It keeps the sequence of letters that explains the signal best.

The two readings are not shown separately. One text is easier to use on the air, and the grey letters already say where to be careful.

## 11. What went wrong on the way

- **The first automatic band failed on real signals.** It worked in the simulator, but a narrow radio filter, clicks and near-silence at the start confused it.
- **The band jumped in the middle of a message**, and exactly there letters were lost. Now it changes only when the new band is clearly better.
- **The beginning was lost** while the program was looking for the band. Now, as soon as it finds the signal, it goes back and reads the last seconds again, up to 6.
- **A better average hid a worse result.** One change improved the simulator and made the real recordings worse. Since then I keep a change only if neither recording gets worse.

# Part 3. What was measured

## 12. The two live recordings

Both are live aurora QSOs, recorded by IC8FAX. In one ON4KHG is transmitting, in the other DF6NA. In both the radio filter was only about 600 Hz wide, and the signal sat at its lower edge, partly cut off.

**How they were read.** First the audio went through the normal decoders: they gave nothing useful. Then the power was summed over the band, the dots and dashes were read by eye on the envelope, and the program was adjusted until it found the band and the text by itself. The two callsigns were learned only **after** the reading by eye. Part of the later adjustment was done when they were already known.

### ON4KHG, 31 seconds

| | Text |
|---|---|
| Program | `ZFAXIC8R ADONWKHG5152AINJZ10XOJO10` |
| Read by eye | IC8FAX ? DE ON4KHG 52A ? JO10XO JO10XO |

- **Right in the program's text:** FAX, IC8, ON, KHG, 52A, and most of the locator, 10XO the first time and JO10 the second.
- **Wrong:** DE comes out as AD, the 4 of ON4KHG as W, the first locator has Z instead of O and the second loses its last two letters.

### DF6NA, 24 seconds

| | Text |
|---|---|
| Program | `F 8F1DF6N1E R5152AMN 9 KBK` |
| Read by eye | IC8FAX ? DF6NA UR 52A 52A JN49XS BK |

- **Right in the program's text:** DF6N, 52A once, BK.
- **Wrong:** the last letter of the callsign comes out as 1, UR as E R, and the locator is mostly lost.

![DF6NA in the program](manual/aurora/en/df6na.png)

### What is confirmed and what is not

| | Status |
|---|---|
| The callsigns ON4KHG and DF6NA | **Confirmed**: known from the recordings. By eye ON4KHG was read complete, DF6NA without its last letter |
| The report 52A and the locator JO10XO | Read by eye, but **not checked** against a log. In 52A the 5 is partly taken from the context |
| IC8FAX being called at the start | **Inferred**: FAX, IC8 and 8F appear, and IC8FAX made the recordings |
| The XS of JN49XS, the parts marked ? | **Doubtful** |

### Counting the errors

These are the wrong, missing or extra letters against the text I believe was sent (37 letters for ON4KHG, 27 for DF6NA). That text is partly inferred, so the numbers are a guide and not an exact score.

Each recording was read 8 times, with small harmless changes such as some noise added before it. The result moves a little each time, so the table gives the range:

| | Classic alone | DeepCW alone | **Single text** |
|---|---|---|---|
| ON4KHG (37 letters) | 15 to 17 | 7 to 13 | **7 to 12** |
| DF6NA (27 letters) | 17 to 19 | 11 to 16 | **11 to 13** |

All three columns already use the summed power. In none of the 16 readings was the single text worse than the better of the other two, but the gain is small. Between a fifth and a half of the letters are still wrong.

## 13. In the simulator

I also built a simulator: Morse that switches a random hiss of a chosen width, plus white noise, through a radio filter.

![Letter errors: normal decoder and CWK Aurora](manual/aurora/en/fig-err.svg)

| Width of the hiss | 9 dB | 6 dB | 3 dB |
|---|---|---|---|
| 200 Hz | 0 % | 0.6 % | 4 % |
| 500 Hz | 0 % | 1.1 % | 6.9 % |
| 1000 Hz | 0.6 % | 2.3 % | 51 % |
| 1500 Hz | 0 % | 5.7 % | 98 % |

*Wrong letters in the single text, 15 WPM, 3 runs per value, SNR in 500 Hz with the key down.*

- DeepCW used directly on the hiss fails almost completely (99 to 100 % errors) at every width and level tried.
- White letters: 2269 right, 9 wrong. Grey letters: 420 right, 91 wrong.
- With only noise and no signal, the program writes about one invented letter per minute.

The simulator is kinder than reality. It has no narrow filter cutting the signal, no clicks and only slightly irregular keying, so **the real recordings count more than these numbers**.

## 14. What is still missing

- **Independent recordings.** The program was adjusted on these same two recordings. Only new ones can really tell how good it is.
- **A real radio.** USB with all three models, network with the IC-9700, and transmission have been tried with simulated radios only.
- **FAI.** It is similar to aurora, so the same method is likely to suit it, but it has not been tested yet.

## 15. How to help

The most useful thing is a recording of a real aurora signal, even a weak one:

- radio filter **2 to 3 kHz**, AGC **slow or off**
- **WAV**, not MP3 if possible, from a few seconds before the signal starts
- the **callsigns, reports and locators** from the log, so that the text can really be checked
- date, frequency and radio

You can check a recording yourself first with **Open file**. When listening live, the **● Rec** button saves the last minute in the right format.

## 16. Credits

- **Ivan De Cesaris IZ0JNY**: the program.
- **Mike GD6ICR** asked for this decoder. The window now shows "in collaboration with Mike GD6ICR": this is my proposal, and the line stays only if Mike agrees.
- **IC8FAX**: the two aurora recordings.
- **DeepCW** by e04 (MIT licence), the neural network used for the second reading.
- **NLayer** by Mark Heath and Andrew Ward (MIT licence), to read MP3 files.
- **wfview**, by Elliott Liggett W6EL and Phil Taylor M0VSE, for the Icom network protocol.
- Parts come from CWK and from IP-TRX-CTRL by Costantino Cerrotta IC8TEM. CWK Aurora is free software under the GPL-3.0 licence.
