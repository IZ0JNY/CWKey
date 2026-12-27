// node tools/manual/shoot.js [it|en] [mb1] : salva le illustrazioni di figures.html in docs/manual/<lingua>/
// (con mb1: nomi e file di CWKeyMB1, in docs/manual/mb1/<lingua>/, senza le figure del Flex)
const { chromium } = require('playwright');
const path = require('path');
const EN = {
  '← radio: slice B di trasmissione (split)': '← radio: transmit slice B (split)',
  'o IC-7760': 'or IC-7760', 'CW · BK-IN SEMI o FULL': 'CW · BK-IN SEMI or FULL', 'Porta USB: Automatica': 'USB port: Automatic',
  'nessun HDSDR, nessun cavo audio': 'no HDSDR, no audio cables', 'Cavo USB · CI-V': 'USB cable · CI-V', 'Cavo USB 3.0 · IQ 1,92 MHz': 'USB 3.0 cable · IQ 1.92 MHz',
  'Dove vanno i cavi': 'Where the cables go', 'CI-V: presa [USB 1] sul retro': 'CI-V: [USB 1] socket on the back',
  'IQ: presa [USB 2] sul retro (cavo USB 3.0)': 'IQ: [USB 2] socket on the back (USB 3.0 cable)', 'CI-V: presa [USB B] del controller': 'CI-V: controller [USB B] socket',
  'IQ: presa [USB] del deck RF (cavo USB 3.0)': 'IQ: RF deck [USB] socket (USB 3.0 cable)', 'IQ su una porta USB 3.0 del PC, senza hub.': 'IQ on a USB 3.0 PC port, no hub.',
  'Driver: USB Driver + USB I/Q Package di Icom.': 'Drivers: Icom USB Driver + USB I/Q Package.', 'Cosa passa': 'What goes through',
  'CI-V → CWKey: frequenza, modo, split, pitch, WPM': 'CI-V → CWKey: frequency, mode, split, pitch, WPM',
  'CI-V ← radio: macro CW con il keyer della radio': 'CI-V ← radio: CW macros with the radio keyer',
  'CI-V ← radio: VFO B e SPLIT (XIT, Pile Up)': 'CI-V ← radio: VFO B and SPLIT (XIT, Pile Up)',
  'IQ → CWKey: audio del decodificatore': 'IQ → CWKey: decoder audio', 'IQ → CWKey: skimmer a 48, 96 o 192 kHz': 'IQ → CWKey: skimmer at 48, 96 or 192 kHz',
  'centrato sulla frequenza del ricevitore Main': 'centred on the Main receiver frequency',
  'Senza il cavo IQ: macro e frequenza sì,': 'Without the IQ cable: macros and frequency yes,',
  'decodifica e skimmer no. Chiudi HDSDR.': 'decoding and skimmer no. Close HDSDR.',
  'Radio SunSDR / MB1': 'SunSDR / MB1 radio', 'rete / USB': 'network / USB', 'Server TCI, porta 40001': 'TCI server, port 40001',
  ': un solo collegamento, nessun cavo audio': ': one link, no audio cables',
  '→ CWKey: audio RX, flusso IQ, frequenza, modo, pitch': '→ CWKey: RX audio, IQ stream, frequency, mode, pitch',
  '← ExpertSDR3: CW da trasmettere, split, spot sul panorama': '← ExpertSDR3: CW to send, split, spots on the panorama',
  'decodifica · skimmer': 'decoder · skimmer', 'connessione JT_MESSAGE': 'JT_MESSAGE connection', '(la stessa di JTDX)': '(the same as JTDX)',
  'UDP 2237 · nominativo e QSO': 'UDP 2237 · callsign and QSO', 'telnet 7373 · spot cluster': 'telnet 7373 · cluster spots',
  'Spot dello skimmer: telnet://localhost:7300': 'Skimmer spots: telnet://localhost:7300', 'per Log4OM e altri programmi': 'for Log4OM and other programs',
  'Documenti\\CWKey': 'Documents\\CWKey', 'immagine simulata': 'simulated image',
  '◐ trasparenza': '◐ transparency', '📌 sempre sopra': '📌 always on top', 'il testo resta pieno': 'text stays solid',
  'Clic: acceso / spento': 'Click: on / off', 'Rotella: ±10 Hz · Maiusc + rotella: ±1 Hz': 'Wheel: ±10 Hz · Shift + wheel: ±1 Hz',
  'Clic destro: cambia segno (+20 ↔ −20)': 'Right click: change sign (+20 ↔ −20)', 'frequenza →': 'frequency →', 'tutti chiamano qui': 'everybody calls here',
  'Esempio: ascolti la stazione che lavora il DX su VFO A; la tua chiamata esce 20 Hz più su, fuori dal mucchio. Massimo ±50 Hz.': 'Example: you listen on VFO A; your call goes out 20 Hz higher, away from the crowd. Maximum ±50 Hz.',
  'Come si legge': 'How to read it',
  'Il DX (VP8DX) trasmette su 1.820 e ascolta «UP». Lo skimmer decodifica anche i chiamanti.': 'The DX (VP8DX) transmits on 1.820 and listens "UP". The skimmer also decodes the callers.',
  '▼ 1 rossa': '▼ 1 red', ": l'ultima stazione che ha mandato «599/5NN»: è quella che il DX ha appena collegato,": ': the last station that sent "599/5NN": the one the DX has just worked,',
  'quindi il DX in questo momento ascolta lì.': 'so that is where the DX is listening right now.',
  '▼ 2 arancione': '▼ 2 orange', ': il 599 precedente. La distanza tra 2 e 1 ti dice in che direzione si sposta il DX.': ': the previous 599. The distance from 2 to 1 tells you which way the DX is moving.',
  'Clic destro sulla striscia vicino alla freccia rossa: il tuo VFO B (TX, linea tratteggiata) va lì in split.': 'Right click on the strip near the red arrow: your VFO B (TX, dashed line) goes there in split.',
  'Le stesse frecce arrivano sul panorama di ExpertSDR3 o SmartSDR come spot «599-NOMINATIVO».': 'The same arrows show up on the ExpertSDR3 or SmartSDR panorama as "599-CALL" spots.',
  'il tempo scorre da sinistra a destra · il presente è a destra': 'time runs left to right · now is on the right',
  'riga blu': 'blue line', '◆ azzurro': '◆ cyan', 'verde =': 'green =', 'decodificato': 'decoded',
  'Lettere': 'Letters', 'bianche': 'white', '= sicure · lettere': '= certain · letters', 'grigie': 'grey',
  '= DeepCW ci sta ancora lavorando (circa 2 s). Clic su una traccia: la radio la porta sul pitch.': '= DeepCW still working on them (about 2 s). Click a trace: the radio puts it on the pitch.',
  'Senti la stazione': 'Hear the station', 'Il nominativo noto è arancione': 'A known callsign is orange', "Un clic sull'arancione": 'One click on the orange call',
  'Va nella casella Nominativo e in Log4OM': 'It goes to the Callsign box and to Log4OM', 'Rispondi: F5': 'Answer: F5', 'F5 Risposta': 'F5 Answer',
  '{CALL} diventa OH2BH; TX in arancione': '{CALL} becomes OH2BH; TX in orange', 'Rapporto: F6 (o F3 «599 TU»)': 'Report: F6 (or F3 "599 TU")',
  'Ctrl + Invio: Log QSO': 'Ctrl + Enter: Log QSO', '→ Log4OM e cwkey.adi': '→ Log4OM and cwkey.adi',
  "Alla fine F4 «TU 73 SK». Se giri la manopola su un'altra stazione, lo schermo si pulisce da solo.": 'Finish with F4 "TU 73 SK". When you tune to another station the screen clears by itself.',
  'Immagine simulata: i nominativi sono esempi.': 'Simulated image: callsigns are examples.',
  'con velocità di base 22 WPM': 'with base speed 22 WPM', 'a fine macro torna sempre a 22': 'always back to 22 at the end of the macro',
  'Decodifica': 'Decode', 'Nuova versione CWKey 0.6.5: clic su ⬆ in alto': 'New version CWKey 0.6.5: click ⬆ at the top',
  "CWKey controlla all'avvio e poi ogni 2 ore.": 'CWKey checks at startup and then every 2 hours.',
  "L'avviso compare una volta sola per versione.": 'The notice appears only once per version.',
  'Il tasto ⬆ apre la pagina della release:': 'The ⬆ button opens the release page:', 'scegli il file per il tuo sistema.': 'pick the file for your system.',
  'Immagine simulata: il numero di versione è un esempio.': 'Simulated image: the version number is an example.',
  'audio dalla radio': 'audio from the radio', 'spettrogramma (3200 Hz)': 'spectrogram (3200 Hz)', 'rete neurale DeepCW': 'DeepCW neural network',
  'testo, circa 2 s dopo': 'text, about 2 s later',
  "La rete guarda il segnale come un'immagine: per questo regge meglio rumore, QSB, manipolazione irregolare e stazioni vicine.": 'The network looks at the signal as a picture: that is why it copes better with noise, QSB, irregular keying and nearby stations.',
  'rete di casa (LAN)': 'home network (LAN)', 'SmartSDR o Maestro': 'SmartSDR or Maestro', 'deve essere aperto: CWKey si lega a lui': 'must be open: CWKey binds to it',
  'indirizzo vuoto = trova la radio': 'empty address = finds the radio', 'slice: automatica (quella con TX)': 'slice: automatic (the TX one)',
  'API SmartSDR (porta 4992)': 'SmartSDR API (port 4992)', '→ CWKey: frequenza, modo, slice, pitch': '→ CWKey: frequency, mode, slice, pitch',
  '→ CWKey: audio DAX in rete': '→ CWKey: DAX audio over the network', '(non serve il programma DAX)': '(no DAX program needed)',
  '→ CWKey: DAX IQ per lo skimmer': '→ CWKey: DAX IQ for the skimmer', '← radio: CW con il CWX': '← radio: CW through CWX',
  '← radio: XIT della slice (split)': '← radio: slice XIT (split)', '← SmartSDR: spot e 599 sul panorama': '← SmartSDR: spots, 599 on panadapter',
  'Il break-in (QSK o semi) va acceso': 'Break-in (QSK or semi) must be on', 'in SmartSDR, se no il CWX non trasmette.': 'in SmartSDR, or CWX will not transmit.',
  'CWKey può girare sullo stesso PC di SmartSDR': 'CWKey can run on the SmartSDR PC', 'o su un altro PC della stessa rete.': 'or on another PC on the same network.',
  '📄 CWKey-Manuale.pdf': '📄 CWKey-Manual.pdf', 'App consentite': 'Allowed apps', 'Consenti alle app di comunicare attraverso Windows Defender Firewall': 'Allow apps to communicate through Windows Defender Firewall',
  '🛡 Modifica impostazioni': '🛡 Change settings', 'App e funzionalità consentite:': 'Allowed apps and features:', 'Nome': 'Name', 'Privata': 'Private', 'Pubblica': 'Public',
  'Condivisione file e stampanti': 'File and Printer Sharing', 'Desktop remoto': 'Remote Desktop', 'Strumentazione gestione Windows': 'Windows Management Instrumentation',
  "Consenti un'altra app…": 'Allow another app…', 'Annulla': 'Cancel', 'Modifica impostazioni': 'Change settings', "(serve l'amministratore)": '(administrator needed)',
  '› Sfoglia › CWKey.exe › Aggiungi': '› Browse › CWKey.exe › Add', 'Spunta Privata': 'Tick Private', 'e Pubblica': 'and Public', 'OK, poi riavvia CWKey': 'OK, then restart CWKey',
};
(async () => {
  const lang = ['en', 'es', 'fr', 'de', 'ru'].includes(process.argv[2]) ? process.argv[2] : 'it';
  const MAP = lang === 'en' ? EN : lang === 'it' ? null : require('./figures-i18n.json')[lang];
  const b = await chromium.launch();
  const p = await b.newPage({ deviceScaleFactor: 2, viewport: { width: 1000, height: 800 } });
  await p.goto('file://' + path.resolve(__dirname, 'figures.html'), { waitUntil: 'load' });
  if (MAP) {
    const missing = await p.evaluate(async ([map, lang]) => {
      for (const img of document.images) img.src = img.src.replace('/manual/it/', '/manual/' + lang + '/');
      for (const e of document.querySelectorAll('.sh')) e.style.left = (parseFloat(e.style.left) + 13) + 'px';
      for (const e of document.querySelectorAll('[data-enw]')) e.style.width = e.dataset.enw + 'px';
      await Promise.all([...document.images].map(i => i.complete ? 0 : new Promise(r => { i.onload = i.onerror = r; })));
      const w = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT); let n; const miss = [];
      while (n = w.nextNode()) { const s = n.nodeValue.trim(); if (!s) continue; if (map[s] !== undefined) n.nodeValue = n.nodeValue.replace(s, map[s]); else if (/[àèéìòù]|\b(il|la|di|che|del|della|sul|sulla)\b/.test(s)) miss.push(s); }
      return miss;
    }, [MAP, lang]);
    if (missing.length) console.log('senza traduzione:', missing);
  }
  const mb1 = process.argv[3] === 'mb1';
  if (mb1) {
    await p.evaluate((lang) => {
      const u = document.getElementById('ill-update');
      const files = u.querySelector('g[font-size="11"]');
      files.innerHTML = '<text x="660" y="112">📦 CWKeyMB1-Setup.exe</text><text x="660" y="132">📄 CWKeyMB1-' + (lang === 'en' ? 'Manual' : 'Manuale') + '.pdf</text>';
      for (const e of u.querySelectorAll('rect[fill="#2f9e44"], rect[fill="#2f9e44"] + text')) e.remove();
      const w = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT); let n;
      while (n = w.nextNode()) {
        n.nodeValue = n.nodeValue.replace('scegli il file per il tuo sistema.', 'scarica CWKeyMB1-Setup.exe.').replace('pick the file for your system.', 'download CWKeyMB1-Setup.exe.')
          .replace(/CWKey/g, 'CWKeyMB1').replace(/cwkey/g, 'cwkeymb1');
      }
    }, lang);
  }
  const outDir = mb1 ? path.resolve(__dirname, '../../docs/manual/mb1', lang) : path.resolve(__dirname, '../../docs/manual', lang);
  require('fs').mkdirSync(outDir, { recursive: true });
  for (const id of await p.$$eval('.fig', e => e.map(x => x.id))) {
    if (mb1 && /flex|firewall/.test(id)) continue;
    await (await p.$('#' + id)).screenshot({ path: path.join(outDir, id + '.png') });
  }
  console.log('ok', lang);
  await b.close();
})();
