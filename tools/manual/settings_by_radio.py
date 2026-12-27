# Parte 3 del manuale: un capitolo di impostazioni per ogni radio (SunSDR, MB1, Flex, Icom).
# Uso: python3 tools/manual/settings_by_radio.py docs/MANUALE.md it   (riscrive il file; da eseguire una sola volta per file)
import re, sys

RADIOS = ['sunsdr', 'mb1', 'flex', 'icom']
CONN_IMG = {'sunsdr': 'v07-set-radio', 'mb1': 'v07-set-mb1', 'flex': 'v07-set-flex', 'icom': 'v08-set-icom'}
SHORT = {'sunsdr': 'SunSDR', 'mb1': 'SunSDR MB1', 'flex': 'FlexRadio', 'icom': 'Icom'}
NAMES = {'sunsdr': 'SunSDR + ExpertSDR3 (TCI)', 'mb1': 'SunSDR MB1', 'flex': 'FlexRadio (SmartSDR)', 'icom': 'Icom IC-7610 / IC-7760'}

L = {
 'it': dict(part='Parte 3 — Le impostazioni radio per radio', ch='Impostazioni per', sing='capitolo', plur='capitoli',
   intro='**Ogni capitolo di questa parte è per una radio** e riporta tutte le impostazioni, scheda per scheda, come valgono per quella radio: leggi solo il capitolo della tua.',
   r={'sunsdr': 'Tutte le impostazioni di ⚙ con una SunSDR (SunSDR2 DX, PRO, QRP) collegata con il TCI di ExpertSDR3 (capitolo 4).',
      'mb1': 'Tutte le impostazioni di ⚙ con la SunSDR MB1: il TCI di ExpertSDR3 come le altre SunSDR, più la porta CAT per l\'amplificatore (capitolo 5).',
      'flex': 'Tutte le impostazioni di ⚙ con un FlexRadio serie 6000 o 8000 e SmartSDR (capitolo 6).',
      'icom': 'Tutte le impostazioni di ⚙ con un Icom IC-7610 o IC-7760 collegato via USB (capitolo 7).'}),
 'en': dict(part='Part 3 — Settings, radio by radio', ch='Settings for', sing='chapter', plur='chapters',
   intro='**Each chapter of this part is for one radio** and lists all the settings, tab by tab, as they apply to that radio: read only the chapter for yours.',
   r={'sunsdr': 'All the ⚙ settings with a SunSDR (SunSDR2 DX, PRO, QRP) connected through ExpertSDR3\'s TCI (chapter 4).',
      'mb1': 'All the ⚙ settings with the SunSDR MB1: ExpertSDR3\'s TCI like the other SunSDRs, plus the CAT port for the amplifier (chapter 5).',
      'flex': 'All the ⚙ settings with a FlexRadio 6000 or 8000 series and SmartSDR (chapter 6).',
      'icom': 'All the ⚙ settings with an Icom IC-7610 or IC-7760 connected over USB (chapter 7).'}),
 'es': dict(part='Parte 3 — Configuración, radio por radio', ch='Configuración para', sing='capítulo', plur='capítulos',
   intro='**Cada capítulo de esta parte es para una radio** y recoge todos los ajustes, pestaña por pestaña, tal como valen para esa radio: lee solo el capítulo de la tuya.',
   r={'sunsdr': 'Todos los ajustes de ⚙ con una SunSDR (SunSDR2 DX, PRO, QRP) conectada por el TCI de ExpertSDR3 (capítulo 4).',
      'mb1': 'Todos los ajustes de ⚙ con la SunSDR MB1: el TCI de ExpertSDR3 como las otras SunSDR, más el puerto CAT para el amplificador (capítulo 5).',
      'flex': 'Todos los ajustes de ⚙ con un FlexRadio de las series 6000 u 8000 y SmartSDR (capítulo 6).',
      'icom': 'Todos los ajustes de ⚙ con un Icom IC-7610 o IC-7760 conectado por USB (capítulo 7).'}),
 'fr': dict(part='Partie 3 — Paramètres, radio par radio', ch='Paramètres pour', sing='chapitre', plur='chapitres',
   intro='**Chaque chapitre de cette partie concerne une radio** et donne tous les paramètres, onglet par onglet, tels qu\'ils s\'appliquent à cette radio : lisez seulement le chapitre de la vôtre.',
   r={'sunsdr': 'Tous les paramètres de ⚙ avec une SunSDR (SunSDR2 DX, PRO, QRP) connectée par le TCI d\'ExpertSDR3 (chapitre 4).',
      'mb1': 'Tous les paramètres de ⚙ avec la SunSDR MB1 : le TCI d\'ExpertSDR3 comme les autres SunSDR, plus le port CAT pour l\'amplificateur (chapitre 5).',
      'flex': 'Tous les paramètres de ⚙ avec un FlexRadio des séries 6000 ou 8000 et SmartSDR (chapitre 6).',
      'icom': 'Tous les paramètres de ⚙ avec un Icom IC-7610 ou IC-7760 connecté en USB (chapitre 7).'}),
 'de': dict(part='Teil 3 — Einstellungen, Funkgerät für Funkgerät', ch='Einstellungen für', sing='Kapitel', plur='Kapiteln',
   intro='**Jedes Kapitel dieses Teils gilt für ein Funkgerät** und enthält alle Einstellungen, Reiter für Reiter, so wie sie für dieses Gerät gelten: lies nur das Kapitel für deins.',
   r={'sunsdr': 'Alle Einstellungen in ⚙ mit einer SunSDR (SunSDR2 DX, PRO, QRP), verbunden über TCI von ExpertSDR3 (Kapitel 4).',
      'mb1': 'Alle Einstellungen in ⚙ mit der SunSDR MB1: TCI von ExpertSDR3 wie bei den anderen SunSDR, dazu der CAT-Port für die Endstufe (Kapitel 5).',
      'flex': 'Alle Einstellungen in ⚙ mit einem FlexRadio der Serie 6000 oder 8000 und SmartSDR (Kapitel 6).',
      'icom': 'Alle Einstellungen in ⚙ mit einem Icom IC-7610 oder IC-7760 über USB (Kapitel 7).'}),
 'ru': dict(part='Часть 3 — Настройки для каждого трансивера', ch='Настройки для', sing='гл.', plur='гл.',
   intro='**Каждая глава этой части посвящена одному трансиверу** и содержит все настройки, вкладка за вкладкой, так, как они действуют для него: читайте только главу своего трансивера.',
   r={'sunsdr': 'Все настройки ⚙ для SunSDR (SunSDR2 DX, PRO, QRP), подключённого через TCI ExpertSDR3 (гл. 4).',
      'mb1': 'Все настройки ⚙ для SunSDR MB1: TCI ExpertSDR3, как у других SunSDR, плюс CAT-порт для усилителя (гл. 5).',
      'flex': 'Все настройки ⚙ для FlexRadio серий 6000 и 8000 со SmartSDR (гл. 6).',
      'icom': 'Все настройки ⚙ для Icom IC-7610 или IC-7760, подключённого по USB (гл. 7).'}),
}
SUN = {'it': 'SunSDR con ExpertSDR3 (TCI)', 'en': 'SunSDR with ExpertSDR3 (TCI)', 'es': 'SunSDR con ExpertSDR3 (TCI)',
       'fr': 'SunSDR avec ExpertSDR3 (TCI)', 'de': 'SunSDR mit ExpertSDR3 (TCI)', 'ru': 'SunSDR с ExpertSDR3 (TCI)'}
PTT = {
 'it': {'flex': ('Con un Flex il ritardo si regola in SmartSDR: Settings › Radio Setup › TX › TX Delay.', 'in SmartSDR'), 'icom': ('Con un Icom il ritardo si regola nella radio (BK-IN Delay).', 'nella radio')},
 'en': {'flex': ('With a Flex the delay is set in SmartSDR: Settings › Radio Setup › TX › TX Delay.', 'in SmartSDR'), 'icom': ('With an Icom the delay is set in the radio (BK-IN Delay).', 'in the radio')},
 'es': {'flex': ('Con un Flex el retardo se ajusta en SmartSDR: Settings › Radio Setup › TX › TX Delay.', 'en SmartSDR'), 'icom': ('Con un Icom el retardo se ajusta en la radio (BK-IN Delay).', 'en la radio')},
 'fr': {'flex': ('Avec un Flex, le délai se règle dans SmartSDR : Settings › Radio Setup › TX › TX Delay.', 'dans SmartSDR'), 'icom': ('Avec un Icom, le délai se règle dans la radio (BK-IN Delay).', 'dans la radio')},
 'de': {'flex': ('Beim Flex wird die Verzögerung in SmartSDR eingestellt: Settings › Radio Setup › TX › TX Delay.', 'in SmartSDR'), 'icom': ('Beim Icom wird die Verzögerung im Funkgerät eingestellt (BK-IN Delay).', 'im Funkgerät')},
 'ru': {'flex': ('С Flex задержка задаётся в SmartSDR: Settings › Radio Setup › TX › TX Delay.', 'в SmartSDR'), 'icom': ('С Icom задержка задаётся в трансивере (BK-IN Delay).', 'в трансивере')},
}

ICOMNOTE = {
 'it': 'Con un Icom gli spot restano solo in CWKey: la radio non li mostra, quindi le scelte per il panorama della radio non hanno effetto.',
 'en': 'With an Icom the spots stay in CWKey only: the radio does not show them, so the choices for the radio panorama have no effect.',
 'es': 'Con un Icom los spots se quedan solo en CWKey: la radio no los muestra, así que las opciones para el panorama de la radio no tienen efecto.',
 'fr': 'Avec un Icom, les spots restent seulement dans CWKey : la radio ne les affiche pas, donc les choix pour le panorama de la radio sont sans effet.',
 'de': 'Beim Icom bleiben die Spots nur in CWKey: das Funkgerät zeigt sie nicht, daher haben die Einstellungen für das Panorama des Funkgeräts keine Wirkung.',
 'ru': 'С Icom споты остаются только в CWKey: трансивер их не показывает, поэтому настройки для панорамы трансивера ни на что не влияют.',
}

def ptt_row(l, rd, lang):
    cells = l.split('|')
    if rd in ('flex', 'icom'):
        d, v = PTT[lang][rd]
        cells[2], cells[3] = f' {d} ', f' {v} '
    else:
        sent = re.split(r'(?<=\.) ', cells[2].strip())
        cells[2] = ' ' + ' '.join(x for x in sent if 'Flex' not in x) + ' '
    return '|'.join(cells)

# "Kapitel" in DE: in "(Kapitel 20)" il plurale resta "Kapitel"
L['de']['plur'] = 'Kapitel'

def newnum(n):
    if 16 <= n <= 22: return '16–19'
    if 23 <= n <= 27: return str(n - 3)
    return str(n)

def maplist(s):
    out = []
    for x in re.split(r',\s*', s.strip()):
        y = newnum(int(x))
        if y not in out: out.append(y)
    return ', '.join(out)

TAG = re.compile(r'^(\| \*\*[^|]*?\*\*) \(([^)]*(?:TCI|Flex|Icom|MB1|SunSDR)[^)]*)\)')

def radios_for(row, section):
    m = TAG.match(row)
    tag = m.group(2) if m else ''
    first = row.split('|')[1]
    if 'MB1' in tag: return {'mb1'}
    if 'SunSDR' in tag: return {'sunsdr', 'mb1'}
    if 'TCI' in tag or 'TRX' in first: return {'sunsdr', 'mb1'}
    if 'Flex' in tag: return {'flex'}
    if 'Icom' in tag: return {'icom'}
    return set(RADIOS)

def main(path, lang):
    t = L[lang]
    NAME = lambda rd: SUN[lang] if rd == 'sunsdr' else NAMES[rd]
    lines = open(path, encoding='utf-8').read().split('\n')
    h1 = [i for i, l in enumerate(lines) if l.startswith('# ')]
    p3, p4 = h1[3], h1[4]          # h1[0] = titolo
    # fine della parte 3: il separatore di pagina prima della parte 4
    end = p4
    while end > p3 and lines[end - 1].strip() in ('', '<div class="pb"></div>'): end -= 1
    body = lines[p3 + 1:end]
    # introduzione (fino al primo ##) e sezioni
    first = next(i for i, l in enumerate(body) if l.startswith('## '))
    intro = body[:first]
    while intro and intro[-1] == '': intro.pop()
    secs, cur = [], None
    for l in body[first:]:
        if l.startswith('## '):
            cur = [re.sub(r'^## \d+\. ', '', l), []]; secs.append(cur)
        elif cur[1] or l: cur[1].append(l)
    out = ['# ' + t['part']] + intro
    out += ['', t['intro'], '']
    for k, rd in enumerate(RADIOS):
        out += [f'## {16 + k}. {t["ch"]} {NAME(rd)}', '', t['r'][rd], '']
        for si, (title, sl) in enumerate(secs):
            out += [f'### {title}', '']
            conn = si == 1
            for l in sl:
                if l.startswith('!['):
                    if si == 4 and rd in ('flex', 'icom'):
                        l = re.sub(r'v07-set-skim\.png', f'v10-set-skim-{rd}.png', l)
                    if conn:
                        l = re.sub(r'manual/(\w+)/[\w-]+\.png', lambda m: f'manual/{m.group(1)}/{CONN_IMG[rd]}.png', l)
                        l = l.replace('(SunSDR)', f'({SHORT[rd]})')
                    out.append(l); continue
                if l.startswith('| **'):
                    if rd not in radios_for(l, si): continue
                    l = TAG.sub(r'\1', l)
                    if 'PTT' in l.split('|')[1]: l = ptt_row(l, rd, lang)
                    out.append(l); continue
                if conn and l and not l.startswith('|'): continue   # "Le schermate per la MB1..." non serve più
                out.append(l)
            while out[-1] == '': out.pop()
            out.append('')
            if si == 4 and rd == 'icom': out += [ICOMNOTE[lang], '']
        if k < 3: out += ['<div class="pb"></div>', '']
    out += ['<div class="pb"></div>', '']
    lines = lines[:p3] + out + lines[p4:]
    # numeri dei capitoli della parte 4
    lines = [re.sub(r'^## (2[3-7])\. ', lambda m: f'## {int(m.group(1)) - 3}. ', l) for l in lines]
    # indice
    toc_s = next(i for i, l in enumerate(lines) if 'class="toc"' in l)
    toc_e = next(i for i in range(toc_s, len(lines)) if lines[i].strip() == '</div>')
    toc = []
    for l in lines[toc_s:toc_e]:
        m = re.match(r'^(\d+)\. ', l)
        if l.startswith('**') and ('3 —' in l or '3 —' in l) and not l.startswith('**' + t['part']):
            toc.append(f'**{t["part"]}**'); continue
        if m and 16 <= int(m.group(1)) <= 22:
            if int(m.group(1)) == 16:
                toc += [f'{16 + k}. {t["ch"]} {NAME(rd)}' for k, rd in enumerate(RADIOS)]
            continue
        if m and 23 <= int(m.group(1)) <= 27:
            l = f'{int(m.group(1)) - 3}. ' + l[len(m.group(0)):]
        toc.append(l)
    lines = lines[:toc_s] + toc + lines[toc_e:]
    text = '\n'.join(lines)
    # rimandi nel testo: "capitolo 20" -> "capitoli 16–19", "capitolo 27" -> "capitolo 24"
    def ref(m):
        word, n = m.group(1), int(m.group(2))
        y = newnum(n)
        if '–' in y:
            w = t['plur'] if word[0].islower() else t['plur'][0].upper() + t['plur'][1:]
            return f'{w} {y}'
        return f'{word} {y}'
    words = '|'.join(re.escape(w) for w in {t['sing'], t['sing'].capitalize()})
    text = re.sub(rf'({words}) (\d+)\b', ref, text)
    # colonna "Capitolo" delle tabelle delle novità
    def row(l):
        if not l.startswith('|'): return l
        cells = l.split('|')
        last = cells[-2]
        if re.fullmatch(r'\s*\d+(,\s*\d+)*\s*', last) and len(cells) >= 5:
            cells[-2] = ' ' + maplist(last) + ' '
        return '|'.join(cells)
    tl = text.split('\n')
    c2 = next(i for i, l in enumerate(tl) if l.startswith('## 2. '))
    text = '\n'.join([row(l) for l in tl[:c2]] + tl[c2:])
    open(path, 'w', encoding='utf-8').write(text)
    print('ok', path)

if __name__ == '__main__':
    main(sys.argv[1], sys.argv[2])
