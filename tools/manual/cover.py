# Copertina del manuale, nello stile del blog iz0jny.it: barra in alto, grande titolo, schede, numeri, riquadri.
T = {
 'it': dict(sub='Manuale utente', tag='Tutto il CW della banda, in una finestra.',
   lead='Decodifica con rete neurale DeepCW, skimmer di banda e keyer con macro. Collegamento diretto alla radio, senza cavi audio.',
   radios='Per la tua radio', stats=[('8', 'tipi di radio'), ('7', 'lingue'), ('192 kHz', 'di banda nello skimmer'), ('32', 'macro, normali e contest')],
   cards=[('DECODIFICA', 'Una stazione, lettera per lettera'), ('SKIMMER', 'Tutta la banda in una lista'), ('CONTEST', 'Enter fa quasi tutto')],
   ver='Versione 1.2', foot='Sviluppato da IZ0JNY con IC8TEM · DeepCW di e04 · Software libero GPL 3.0'),
 'en': dict(sub='User manual', tag='All the CW on the band, in one window.',
   lead='Decoding with the DeepCW neural network, a band skimmer and a keyer with macros. Direct link to the radio, no audio cables.',
   radios='For your radio', stats=[('8', 'kinds of radio'), ('7', 'languages'), ('192 kHz', 'of band in the skimmer'), ('32', 'macros, normal and contest')],
   cards=[('DECODE', 'One station, letter by letter'), ('SKIMMER', 'The whole band in one list'), ('CONTEST', 'Enter does almost everything')],
   ver='Version 1.2', foot='Developed by IZ0JNY with IC8TEM · DeepCW by e04 · Free software GPL 3.0'),
 'es': dict(sub='Manual de usuario', tag='Todo el CW de la banda, en una ventana.',
   lead='Decodificación con la red neuronal DeepCW, skimmer de banda y manipulador con macros. Conexión directa a la radio, sin cables de audio.',
   radios='Para tu radio', stats=[('8', 'tipos de radio'), ('7', 'idiomas'), ('192 kHz', 'de banda en el skimmer'), ('32', 'macros, normales y de concurso')],
   cards=[('DECODIFICAR', 'Una estación, letra a letra'), ('SKIMMER', 'Toda la banda en una lista'), ('CONTEST', 'Enter lo hace casi todo')],
   ver='Versión 1.2', foot='Desarrollado por IZ0JNY con IC8TEM · DeepCW de e04 · Software libre GPL 3.0'),
 'fr': dict(sub='Manuel utilisateur', tag='Tout le CW de la bande, dans une fenêtre.',
   lead='Décodage par le réseau neuronal DeepCW, skimmer de bande et manipulateur avec macros. Liaison directe avec la radio, sans câbles audio.',
   radios='Pour votre radio', stats=[('8', 'types de radio'), ('7', 'langues'), ('192 kHz', 'de bande dans le skimmer'), ('32', 'macros, normales et concours')],
   cards=[('DÉCODAGE', 'Une station, lettre par lettre'), ('SKIMMER', 'Toute la bande dans une liste'), ('CONTEST', 'Entrée fait presque tout')],
   ver='Version 1.2', foot='Développé par IZ0JNY avec IC8TEM · DeepCW par e04 · Logiciel libre GPL 3.0'),
 'de': dict(sub='Benutzerhandbuch', tag='Das ganze CW des Bandes, in einem Fenster.',
   lead='Dekodierung mit dem neuronalen Netz DeepCW, Band-Skimmer und Keyer mit Makros. Direkte Verbindung zum Funkgerät, ohne Audiokabel.',
   radios='Für dein Funkgerät', stats=[('8', 'Arten von Funkgeräten'), ('7', 'Sprachen'), ('192 kHz', 'Band im Skimmer'), ('32', 'Makros, normal und Contest')],
   cards=[('DEKODIEREN', 'Eine Station, Buchstabe für Buchstabe'), ('SKIMMER', 'Das ganze Band in einer Liste'), ('CONTEST', 'Enter erledigt fast alles')],
   ver='Version 1.2', foot='Entwickelt von IZ0JNY mit IC8TEM · DeepCW von e04 · Freie Software GPL 3.0'),
 'ru': dict(sub='Руководство пользователя', tag='Весь CW диапазона — в одном окне.',
   lead='Декодирование нейросетью DeepCW, скиммер диапазона и ключ с макросами. Прямое подключение к трансиверу, без звуковых кабелей.',
   radios='Для вашего трансивера', stats=[('8', 'типов трансиверов'), ('7', 'языков'), ('192 кГц', 'полосы в скиммере'), ('32', 'макроса, обычные и Contest')],
   cards=[('ДЕКОДЕР', 'Одна станция, буква за буквой'), ('SKIMMER', 'Весь диапазон в одном списке'), ('CONTEST', 'Enter делает почти всё')],
   ver='Версия 1.2', foot='Разработчик IZ0JNY совместно с IC8TEM · DeepCW от e04 · Свободное ПО GPL 3.0'),
 'ro': dict(sub='Manual de utilizare', tag='Tot CW-ul din bandă, într-o singură fereastră.',
   lead='Decodare cu rețeaua neurală DeepCW, skimmer de bandă și keyer cu macro-uri. Legătură directă cu stația, fără cabluri audio.',
   radios='Pentru stația ta', stats=[('8', 'tipuri de stații'), ('7', 'limbi'), ('192 kHz', 'de bandă în skimmer'), ('32', 'macro-uri, normale și de concurs')],
   cards=[('DECODARE', 'O stație, literă cu literă'), ('SKIMMER', 'Toată banda într-o listă'), ('CONTEST', 'Enter face aproape totul')],
   ver='Versiunea 1.2', foot='Dezvoltat de IZ0JNY cu IC8TEM · Română: YO7SY · DeepCW de e04 · GPL 3.0'),
}
RADIOS = ['SunSDR · ExpertSDR3', 'SunSDR MB1', 'FlexRadio · SmartSDR', 'Icom IC-7610 / IC-7760', 'Icom IC-7300', 'Yaesu FTDX10', 'Hermes Lite 2 · Thetis']
NAV = ['Decode', 'Skimmer', 'Pile Up', 'Contest', 'DX Alert']
CARD_IMG = ['v07-decode', 'v07-skimmer-pileup', 'v07-decode-contest']

COVER_CSS = """
.cover { width: 210mm; height: 297mm; box-sizing: border-box; background: #0a0f1a; color: #e9eef6; position: relative; overflow: hidden; font-family: 'DejaVu Sans', Arial, sans-serif; }
.cover .nav { display: flex; align-items: center; justify-content: space-between; padding: 9mm 14mm 0; font-size: 9pt; color: #9fb0c8; }
.cover .brand { font-weight: bold; font-size: 13pt; color: #fff; letter-spacing: .5pt; }
.cover .brand span { color: #ffc439; }
.cover .links span { margin-left: 11pt; }
.cover .hero { padding: 16mm 14mm 0; }
.cover .kicker { font-size: 9pt; letter-spacing: 2pt; color: #ffc439; text-transform: uppercase; font-weight: bold; }
.cover h1.ct { font-size: 56pt; line-height: 1; margin: 4pt 0 0; color: #fff; border: 0; }
.cover .morse { font-family: 'DejaVu Sans Mono', monospace; color: #3c8de0; font-size: 14pt; letter-spacing: 3pt; margin: 4pt 0 6pt; }
.cover .tag { font-size: 20pt; font-weight: bold; color: #fff; margin: 4pt 0 6pt; line-height: 1.2; }
.cover .lead { font-size: 11pt; color: #b8c6da; max-width: 150mm; margin: 0; }
.cover .rlabel { font-size: 8.5pt; color: #8193ad; margin: 9pt 0 4pt; text-transform: uppercase; letter-spacing: 1pt; }
.cover .tabs span { display: inline-block; padding: 4pt 10pt; margin: 0 5pt 5pt 0; border: 1px solid #2d4466; border-radius: 14pt; font-size: 9.5pt; color: #dbe6f5; background: #111a2b; }
.cover .tabs span:first-child { background: #3c8de0; border-color: #3c8de0; color: #fff; }
.cover .shot { margin: 8mm 14mm 0; border-radius: 8pt; overflow: hidden; border: 1px solid #22324d; box-shadow: 0 10pt 30pt rgba(0,0,0,.6); height: 72mm; }
.cover .shot img { width: 100%; height: 72mm; object-fit: cover; object-position: top; border: 0; margin: 0; max-height: none; border-radius: 0; }
.cover .stats { display: flex; margin: 8mm 14mm 0; border-top: 1px solid #22324d; border-bottom: 1px solid #22324d; }
.cover .stat { flex: 1; padding: 6pt 0; text-align: center; }
.cover .stat b { display: block; font-size: 18pt; color: #ffc439; }
.cover .stat span { font-size: 8pt; color: #9fb0c8; }
.cover .cards { display: flex; gap: 5mm; margin: 7mm 14mm 0; }
.cover .card { flex: 1; background: #111a2b; border: 1px solid #22324d; border-radius: 6pt; overflow: hidden; }
.cover .card img { width: 100%; height: 24mm; object-fit: cover; object-position: top; border: 0; margin: 0; max-height: none; border-radius: 0; }
.cover .card div { padding: 4pt 7pt 6pt; }
.cover .card i { font-style: normal; font-size: 7pt; font-weight: bold; letter-spacing: 1pt; color: #0a0f1a; background: #ffc439; padding: 1pt 4pt; border-radius: 3pt; }
.cover .card p { margin: 3pt 0 0; font-size: 9pt; color: #dbe6f5; }
.cover .foot { position: absolute; left: 14mm; right: 14mm; bottom: 9mm; display: flex; justify-content: space-between; font-size: 8pt; color: #8193ad; border-top: 1px solid #22324d; padding-top: 5pt; }
.cover .foot b { color: #ffc439; }
"""

def cover_html(lang, base):
    t = T.get(lang, T['en'])
    import os
    folder = lang if os.path.isdir(os.path.join(base, 'manual', lang)) else 'en'
    img = lambda n: f'file://{base}/manual/{folder}/{n}.png'
    nav = ''.join(f'<span>{n}</span>' for n in NAV)
    tabs = ''.join(f'<span>{r}</span>' for r in RADIOS)
    stats = ''.join(f'<div class="stat"><b>{a}</b><span>{b}</span></div>' for a, b in t['stats'])
    cards = ''.join(f'<div class="card"><img src="{img(CARD_IMG[i])}"><div><i>{k}</i><p>{v}</p></div></div>' for i, (k, v) in enumerate(t['cards']))
    return f"""<div class="cover">
<div class="nav"><div class="brand">IZ<span>Ø</span>JNY</div><div class="links">{nav}</div></div>
<div class="hero"><div class="kicker">{t['sub']} · {t['ver']}</div>
<h1 class="ct">CWKey</h1><div class="morse">-.-. .-- -.- . -.--</div>
<div class="tag">{t['tag']}</div><p class="lead">{t['lead']}</p>
<div class="rlabel">{t['radios']}</div><div class="tabs">{tabs}</div></div>
<div class="shot"><img src="{img('v07-decode')}"></div>
<div class="stats">{stats}</div>
<div class="cards">{cards}</div>
<div class="foot"><span>{t['foot']}</span><b>iz0jny.it/cwkey</b></div>
</div>"""

# Copertina della famiglia CWK PRO (1.4): stesso stile, tre programmi invece delle radio
T_PRO = {
 'it': dict(sub='Manuale utente', ver='Versione 1.4', tag='Un programma per ogni radio. Lo stesso motore potenziato.',
   lead='Decodifica DeepCW con il motore potenziato per i segnali deboli, skimmer di banda, Trust, Contest, Pile Up, DX Alert e keyer con macro.',
   radios='Tre programmi', eds=['CWK for EESDR · SunSDR, MB1', 'CWK for ICOM · IC-7610, IC-7760, IC-7300', 'CWK for Flex · FlexRadio'],
   stats=[('3', 'programmi, uno per radio'), ('39/40', 'stazioni lette a 3 dB*'), ('192 kHz', 'di banda nello skimmer'), ('AUTO', 'QSO guidati (EESDR)')],
   cards=[('MOTORE POTENZIATO', 'Nominativi letti interi, anche deboli'), ('CONTEST', 'QSO, moltiplicatori e punti'), ('AUTO', 'Il QSO CW passo passo')],
   foot='Sviluppato da Ivan IZ0JNY e Yasu JI0VIF · con IC8TEM · DeepCW di e04 · *prova con radio simulata'),
 'en': dict(sub='User manual', ver='Version 1.4', tag='One program for each radio. The same enhanced engine.',
   lead='DeepCW decoding with the enhanced engine for weak signals, band skimmer, Trust, Contest, Pile Up, DX Alert and a keyer with macros.',
   radios='Three programs', eds=['CWK for EESDR · SunSDR, MB1', 'CWK for ICOM · IC-7610, IC-7760, IC-7300', 'CWK for Flex · FlexRadio'],
   stats=[('3', 'programs, one per radio'), ('39/40', 'stations read at 3 dB*'), ('192 kHz', 'of band in the skimmer'), ('AUTO', 'guided QSOs (EESDR)')],
   cards=[('ENHANCED ENGINE', 'Whole callsigns, even weak ones'), ('CONTEST', 'QSOs, multipliers and points'), ('AUTO', 'The CW QSO step by step')],
   foot='Developed by Ivan IZ0JNY and Yasu JI0VIF · with IC8TEM · DeepCW by e04 · *test with simulated radio'),
 'de': dict(sub='Benutzerhandbuch', ver='Version 1.4', tag='Ein Programm für jedes Funkgerät. Dieselbe verstärkte Engine.',
   lead='DeepCW-Dekodierung mit der verstärkten Engine für schwache Signale, Band-Skimmer, Trust, Contest, Pile Up, DX Alert und Keyer mit Makros.',
   radios='Drei Programme', eds=['CWK for EESDR · SunSDR, MB1', 'CWK for ICOM · IC-7610, IC-7760, IC-7300', 'CWK for Flex · FlexRadio'],
   stats=[('3', 'Programme, eins pro Funkgerät'), ('39/40', 'Stationen gelesen bei 3 dB*'), ('192 kHz', 'Band im Skimmer'), ('AUTO', 'geführte QSOs (EESDR)')],
   cards=[('VERSTÄRKTE ENGINE', 'Ganze Rufzeichen, auch schwache'), ('CONTEST', 'QSOs, Multiplikatoren und Punkte'), ('AUTO', 'Das CW-QSO Schritt für Schritt')],
   foot='Entwickelt von Ivan IZ0JNY und Yasu JI0VIF · mit IC8TEM · DeepCW von e04 · *Test mit simuliertem Funkgerät'),
 'fr': dict(sub="Manuel d'utilisation", ver='Version 1.4', tag='Un programme pour chaque radio. Le même moteur renforcé.',
   lead='Décodage DeepCW avec le moteur renforcé pour les signaux faibles, skimmer de bande, Trust, Contest, Pile Up, DX Alert et manipulateur avec macros.',
   radios='Trois programmes', eds=['CWK for EESDR · SunSDR, MB1', 'CWK for ICOM · IC-7610, IC-7760, IC-7300', 'CWK for Flex · FlexRadio'],
   stats=[('3', 'programmes, un par radio'), ('39/40', 'stations lues à 3 dB*'), ('192 kHz', 'de bande dans le skimmer'), ('AUTO', 'QSO guidés (EESDR)')],
   cards=[('MOTEUR RENFORCÉ', 'Indicatifs faibles, en entier'), ('CONTEST', 'QSO, multiplicateurs et points'), ('AUTO', 'Le QSO CW pas à pas')],
   foot='Développé par Ivan IZ0JNY et Yasu JI0VIF · avec IC8TEM · DeepCW par e04 · *essai avec radio simulée'),
 'es': dict(sub='Manual de uso', ver='Versión 1.4', tag='Un programa para cada radio. El mismo motor potenciado.',
   lead='Decodificación DeepCW con el motor potenciado para señales débiles, skimmer de banda, Trust, Contest, Pile Up, DX Alert y manipulador con macros.',
   radios='Tres programas', eds=['CWK for EESDR · SunSDR, MB1', 'CWK for ICOM · IC-7610, IC-7760, IC-7300', 'CWK for Flex · FlexRadio'],
   stats=[('3', 'programas, uno por radio'), ('39/40', 'estaciones leídas a 3 dB*'), ('192 kHz', 'de banda en el skimmer'), ('AUTO', 'QSO guiados (EESDR)')],
   cards=[('MOTOR POTENCIADO', 'Indicativos débiles, enteros'), ('CONTEST', 'QSO, multiplicadores y puntos'), ('AUTO', 'El QSO CW paso a paso')],
   foot='Desarrollado por Ivan IZ0JNY y Yasu JI0VIF · con IC8TEM · DeepCW de e04 · *prueba con radio simulada'),
 'ru': dict(sub='Руководство пользователя', ver='Версия 1.4', tag='Своя программа для каждого трансивера. Один усиленный движок.',
   lead='Декодирование DeepCW с усиленным движком для слабых сигналов, скиммер диапазона, Trust, Contest, Pile Up, DX Alert и манипулятор с макросами.',
   radios='Три программы', eds=['CWK for EESDR · SunSDR, MB1', 'CWK for ICOM · IC-7610, IC-7760, IC-7300', 'CWK for Flex · FlexRadio'],
   stats=[('3', 'программы, по одной на трансивер'), ('39/40', 'станций прочитано при 3 дБ*'), ('192 кГц', 'полосы в скиммере'), ('AUTO', 'связи с подсказками (EESDR)')],
   cards=[('УСИЛЕННЫЙ ДВИЖОК', 'Читает слабые позывные'), ('CONTEST', 'Связи, множители и очки'), ('AUTO', 'Связь CW шаг за шагом')],
   foot='Разработчики Ivan IZ0JNY и Yasu JI0VIF · при участии IC8TEM · DeepCW от e04 · *испытание с имитацией трансивера'),
}

def cover_pro_html(lang, base):
    t = T_PRO.get(lang, T_PRO['en'])
    img = lambda n: f'file://{base}/manual/pro/{lang}/{n}.png'
    nav = ''.join(f'<span>{n}</span>' for n in NAV)
    tabs = ''.join(f'<span>{r}</span>' for r in t['eds'])
    stats = ''.join(f'<div class="stat"><b>{a}</b><span>{b}</span></div>' for a, b in t['stats'])
    imgs = ['pro-skimmer', 'pro-contest', 'pro-auto']
    cards = ''.join(f'<div class="card"><img src="{img(imgs[i])}"><div><i>{k}</i><p>{v}</p></div></div>' for i, (k, v) in enumerate(t['cards']))
    return f"""<div class="cover">
<div class="nav"><div class="brand">IZ<span>Ø</span>JNY · JI<span>Ø</span>VIF</div><div class="links">{nav}</div></div>
<div class="hero"><div class="kicker">{t['sub']} · {t['ver']}</div>
<h1 class="ct">CWK <span style="color:#ffc439">PRO</span></h1><div class="morse">-.-. .-- -.-   .--. .-. ---</div>
<div class="tag">{t['tag']}</div><p class="lead">{t['lead']}</p>
<div class="rlabel">{t['radios']}</div><div class="tabs">{tabs}</div></div>
<div class="shot"><img src="{img('pro-skimmer')}"></div>
<div class="stats">{stats}</div>
<div class="cards">{cards}</div>
<div class="foot"><span>{t['foot']}</span><b>github.com/IZ0JNY/CWKey</b></div>
</div>"""


# Copertina di CWK for IC-705 / IC-905 / IC-9700 (1.9): stesso stile
T_IC705 = {
 'it': dict(sub='Manuale utente', ver='Versione 1.9', tag="Il CW di IC-705, IC-905 e IC-9700. Anche per microondisti.",
   lead="Decodifica DeepCW con il motore potenziato, skimmer delle stazioni nel filtro, panorama della fascia decodificata, Contest, Pile Up, DX Alert e keyer con macro.",
   radios='Per la tua radio', eds=['IC-705 · HF … 70 cm', 'IC-905 · 2 m … 10 GHz', 'IC-9700 · 2 m … 23 cm', 'XVTR fino a 241 GHz'],
   stats=[('1', 'cavo USB, niente altro'), ('3', 'radio Icom, CI-V trovato da solo'), ('3,5 kHz', 'di panorama, tutto decodificato'), ('6', 'lingue')],
   cards=[('DECODIFICA', 'Una stazione, lettera per lettera'), ('SKIMMER', 'Le stazioni nel filtro in una lista'), ('MACRO', 'Il keyer della radio da F1 a F8')],
   foot='Sviluppato da Ivan IZ0JNY, Yasu JI0VIF e Daniel DA6NEL · con IC8TEM · DeepCW di e04 · schermate con radio simulata'),
 'en': dict(sub='User manual', ver='Version 1.9', tag='CW for the IC-705, IC-905 and IC-9700. For microwave operators too.',
   lead="DeepCW decoding with the enhanced engine, a skimmer of the stations in the filter, a panorama of the decoded range, Contest, Pile Up, DX Alert and a keyer with macros.",
   radios='For your radio', eds=['IC-705 · HF … 70 cm', 'IC-905 · 2 m … 10 GHz', 'IC-9700 · 2 m … 23 cm', 'XVTR up to 241 GHz'],
   stats=[('1', 'USB cable, nothing else'), ('3', 'Icom radios, CI-V found by itself'), ('3.5 kHz', 'of panorama, all decoded'), ('6', 'languages')],
   cards=[('DECODE', 'One station, letter by letter'), ('SKIMMER', 'The stations in the filter in one list'), ('MACROS', 'The radio keyer from F1 to F8')],
   foot='Developed by Ivan IZ0JNY, Yasu JI0VIF and Daniel DA6NEL · with IC8TEM · DeepCW by e04 · screenshots with simulated radio'),
 'de': dict(sub='Benutzerhandbuch', ver='Version 1.9', tag='CW für IC-705, IC-905 und IC-9700. Auch für Mikrowellen-Funker.',
   lead="DeepCW-Dekodierung mit der verstärkten Engine, Skimmer der Stationen im Filter, Panorama des dekodierten Bereichs, Contest, Pile Up, DX Alert und Keyer mit Makros.",
   radios='Für dein Funkgerät', eds=['IC-705 · KW … 70 cm', 'IC-905 · 2 m … 10 GHz', 'IC-9700 · 2 m … 23 cm', 'XVTR bis 241 GHz'],
   stats=[('1', 'USB-Kabel, sonst nichts'), ('3', 'Icom-Geräte, CI-V selbst gefunden'), ('3,5 kHz', 'Panorama, alles dekodiert'), ('6', 'Sprachen')],
   cards=[('DEKODIEREN', 'Eine Station, Buchstabe für Buchstabe'), ('SKIMMER', 'Die Stationen im Filter in einer Liste'), ('MAKROS', 'Der Keyer des Funkgeräts von F1 bis F8')],
   foot='Entwickelt von Ivan IZ0JNY, Yasu JI0VIF und Daniel DA6NEL · mit IC8TEM · DeepCW von e04 · Bilder mit simuliertem Funkgerät'),
 'fr': dict(sub="Manuel d'utilisation", ver='Version 1.9', tag="Le CW de l'IC-705, l'IC-905 et l'IC-9700. Aussi pour les hyperfréquences.",
   lead="Décodage DeepCW avec le moteur renforcé, skimmer des stations dans le filtre, panorama de la tranche décodée, Contest, Pile Up, DX Alert et manipulateur avec macros.",
   radios='Pour votre radio', eds=['IC-705 · HF … 70 cm', 'IC-905 · 2 m … 10 GHz', 'IC-9700 · 2 m … 23 cm', "XVTR jusqu'à 241 GHz"],
   stats=[('1', 'câble USB, rien d’autre'), ('3', 'radios Icom, CI-V trouvé seul'), ('3,5 kHz', 'de panorama, tout décodé'), ('6', 'langues')],
   cards=[('DÉCODAGE', 'Une station, lettre par lettre'), ('SKIMMER', 'Les stations du filtre dans une liste'), ('MACROS', 'Le manipulateur de la radio de F1 à F8')],
   foot='Développé par Ivan IZ0JNY, Yasu JI0VIF et Daniel DA6NEL · avec IC8TEM · DeepCW de e04 · captures avec radio simulée'),
 'es': dict(sub='Manual de uso', ver='Versión 1.9', tag='El CW del IC-705, el IC-905 y el IC-9700. También para microondas.',
   lead="Decodificación DeepCW con el motor potenciado, skimmer de las estaciones en el filtro, panorama de la franja decodificada, Contest, Pile Up, DX Alert y manipulador con macros.",
   radios='Para tu radio', eds=['IC-705 · HF … 70 cm', 'IC-905 · 2 m … 10 GHz', 'IC-9700 · 2 m … 23 cm', 'XVTR hasta 241 GHz'],
   stats=[('1', 'cable USB, nada más'), ('3', 'radios Icom, CI-V encontrado solo'), ('3,5 kHz', 'de panorama, todo decodificado'), ('6', 'idiomas')],
   cards=[('DECODIFICAR', 'Una estación, letra por letra'), ('SKIMMER', 'Las estaciones del filtro en una lista'), ('MACROS', 'El manipulador de la radio de F1 a F8')],
   foot='Desarrollado por Ivan IZ0JNY, Yasu JI0VIF y Daniel DA6NEL · con IC8TEM · DeepCW de e04 · capturas con radio simulada'),
 'ru': dict(sub='Руководство пользователя', ver='Версия 1.9', tag='CW для IC-705, IC-905 и IC-9700. И для СВЧ-любителей.',
   lead="Декодирование DeepCW с усиленным движком, скиммер станций в фильтре, панорама декодируемой полосы, Contest, Pile Up, DX Alert и манипулятор с макросами.",
   radios='Для вашего трансивера', eds=['IC-705 · КВ … 70 см', 'IC-905 · 2 м … 10 ГГц', 'IC-9700 · 2 м … 23 см', 'XVTR до 241 ГГц'],
   stats=[('1', 'USB-кабель, больше ничего'), ('3', 'трансивера Icom, CI-V находится сам'), ('3,5 кГц', 'панорамы, всё декодируется'), ('6', 'языков')],
   cards=[('ДЕКОДЕР', 'Одна станция, буква за буквой'), ('СКИММЕР', 'Станции в фильтре одним списком'), ('МАКРОСЫ', 'Манипулятор трансивера от F1 до F8')],
   foot='Разработано Ivan IZ0JNY, Yasu JI0VIF и Daniel DA6NEL · при участии IC8TEM · DeepCW от e04 · снимки с имитацией трансивера')
}

def cover_ic705_html(lang, base):
    t = T_IC705.get(lang, T_IC705['en'])
    img = lambda n: f'file://{base}/manual/ic705/{lang}/{n}.png'
    nav = ''.join(f'<span>{n}</span>' for n in NAV)
    tabs = ''.join(f'<span>{r}</span>' for r in t['eds'])
    stats = ''.join(f'<div class="stat"><b>{a}</b><span>{b}</span></div>' for a, b in t['stats'])
    imgs = ['ic705-decodifica', 'ic705-skimmer', 'ic705-trasmissione']
    cards = ''.join(f'<div class="card"><img src="{img(imgs[i])}"><div><i>{k}</i><p>{v}</p></div></div>' for i, (k, v) in enumerate(t['cards']))
    return f"""<div class="cover">
<div class="nav"><div class="brand">IZ<span>Ø</span>JNY · JI<span>Ø</span>VIF</div><div class="links">{nav}</div></div>
<div class="hero"><div class="kicker">{t['sub']} · {t['ver']}</div>
<h1 class="ct" style="font-size:40pt;white-space:nowrap">CWK <span style="color:#ffc439">705 · 905 · 9700</span></h1><div class="morse">-.-. .-- -.-   --... ----- .....</div>
<div class="tag">{t['tag']}</div><p class="lead">{t['lead']}</p>
<div class="rlabel">{t['radios']}</div><div class="tabs">{tabs}</div></div>
<div class="shot"><img src="{img('ic705-skimmer')}"></div>
<div class="stats">{stats}</div>
<div class="cards">{cards}</div>
<div class="foot"><span>{t['foot']}</span><b>github.com/IZ0JNY/CWKey</b></div>
</div>"""
