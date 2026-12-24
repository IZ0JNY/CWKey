# Manuale di CWK for IC-705 / IC-905 (italiano e inglese).
# python3 tools/manual/make_ic705.py it|en  ->  docs/CWK-IC705-Manuale.md / docs/CWK-IC705-Manual.md
# Capitoli scritti per l'IC-705 più alcuni capitoli comuni presi dal manuale CWK PRO 1.4 (docs/CWK-PRO-Manuale.md),
# ripuliti dalle altre radio e rinumerati. Immagini: docs/manual/ic705/<lingua>/ (radio simulata, UiShot ic705sim)
# e solo i ritagli del manuale PRO che non mostrano un'altra radio.
import re, sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ic705_text import TXT

lang = sys.argv[1]
T = TXT[lang]
root = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'docs')
src = open(os.path.join(root, 'CWK-PRO-Manuale.md' if lang == 'it' else 'CWK-PRO-Manual.md'), encoding='utf-8').read()
chap = {}
for m in re.finditer(r'^## (\d+)\. (.*?)$\n(.*?)(?=^## \d+\. |^# |\Z)', src, re.S | re.M):
    chap[int(m.group(1))] = (m.group(2), m.group(3).replace('<div class="pb"></div>', '').strip() + '\n')

# (chiave: numero del capitolo PRO o testo nuovo, parte che comincia qui)
plan = [
    ('what', T['part1']), ('install', None), ('radio', None), ('radio905', None), ('radio9700', None), ('rete', None), ('xvtr', None), ('first', None),
    ('window', T['part2']), (11, None), ('skimmer', None), (13, None), (14, None), (15, None), (17, None), (18, None),
    ('settings', T['part3']), (24, None), ('problems', None), (26, None), (27, None),
]
num = {key: i + 1 for i, (key, _) in enumerate(plan)}
# rimandi del manuale PRO: capitolo vecchio -> nuovo
old2new = {11: num[11], 12: num['skimmer'], 13: num[13], 14: num[14], 15: num[15], 17: num[17], 18: num[18],
           19: num['settings'], 20: num['settings'], 21: num['settings'], 7: num['radio'], 8: num['radio'], 27: num[27]}

KEEP_IMG = {'ill-cascata', 'scp-click', 'dclick-ok', 'v07-xit', 'v07-macro', 'v07-macro-shift', 'ill-speed', 'logqso',
            'v07-support', 'v07-contest-partial', 'v07-contest-dupe', 'pro-contest', 'ill-pileup', 'v07-599-pattern',
            'v07-dxalert'}

def renum(text):
    def grp(m):
        nums = re.sub(r'\d+', lambda d: str(old2new.get(int(d.group(0)), int(d.group(0)))), m.group(2))
        # «capitoli 13–13» dopo la rinumerazione: un capitolo solo
        nums = re.sub(r'^(\d+)\s*[–-]\s*\1$', r'\1', nums)
        word = m.group(1)
        if re.fullmatch(r'\d+', nums): word = {'capitoli': 'capitolo', 'chapters': 'chapter'}.get(word, word)
        return word + ' ' + nums
    return re.sub(r'\b(capitol[oi]|chapters?) (\d+(?:\s*(?:–|-|,)\s*\d+)*)', grp, text)

def images(text):
    def one(m):
        name = os.path.splitext(os.path.basename(m.group(2)))[0]
        return m.group(0) if name in KEEP_IMG else ''
    text = re.sub(r'!\[([^\]]*)\]\(([^)]*)\)\n?', one, text)
    return re.sub(r'\n{3,}', '\n\n', text)

def refs(text):
    return re.sub(r'\{c:(\w+)\}', lambda m: str(num[int(m.group(1)) if m.group(1).isdigit() else m.group(1)]), text)

out, toc = [], []
for key, part in plan:
    if part:
        toc.append(f'\n**{part}**\n')
        out.append(f'<div class="pb"></div>\n\n# {part}\n')
    if isinstance(key, int):
        title, txt = chap[key]
        title = T['titles'].get(key, title)
        for a, b in T['fix'].get(key, []):
            txt, k = re.subn(a, b, txt, flags=re.S)
            if not k: print(f'  ritocco senza effetto nel capitolo {key}:', a[:60])
        txt = images(renum(txt))
    else:
        title, txt = T[key]
    txt = refs(txt)
    toc.append(f'{num[key]}\\. {title}  ')
    out.append(f'## {num[key]}. {title}\n')
    out.append(txt.strip() + '\n')

head_toc = '<div class="toc" markdown="1">\n\n**' + T['index'] + '**\n' + '\n'.join(toc) + '\n\n</div>\n'
doc = refs(T['head']) + '\n\n' + head_toc + '\n' + '\n'.join(out) + '\n\n---\n\n' + T['foot'] + '\n'
dst = os.path.join(root, 'CWK-IC705-905-9700-Manuale.md' if lang == 'it' else 'CWK-IC705-905-9700-Manual.md')
open(dst, 'w', encoding='utf-8').write(doc)
print(dst, len(doc.splitlines()), 'righe ·', len(plan), 'capitoli')
for bad in ('SunSDR', 'ExpertSDR', 'MB1', 'Flex', 'SmartSDR', 'IC-7610', 'IC-7760', 'IC-7300', 'Thetis', 'FTDX', 'EESDR', '192', 'IQ', 'macOS', 'AUTO'):
    for l in doc.splitlines():
        if bad in l: print(f'  ancora {bad}: {l[:140]}')
