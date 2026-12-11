# Manuale della famiglia CWK PRO (CWK for EESDR, CWK for ICOM, CWK for Flex) dal manuale di CWKey 1.2.
# python3 tools/manual/make_pro.py it|en  ->  docs/CWK-PRO-Manuale.md / docs/CWK-PRO-Manual.md
# Prende i capitoli comuni del manuale 1.2, toglie le radio che non ci sono (Thetis, FTDX10), rinumera
# e aggiunge i capitoli nuovi (famiglia, novità 1.4, installazione, AUTO, barra ICOM, Trust, riquadro Contest).
import re, sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pro_text import TXT

lang = sys.argv[1]
T = TXT[lang]
root = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'docs')
src = open(os.path.join(root, 'MANUALE.md' if lang == 'it' else 'MANUAL.md'), encoding='utf-8').read()

# footer (dopo l'ultimo ---) e capitoli
body, _, _foot = src.rpartition('\n---\n')
chap = {}
for m in re.finditer(r'^## (\d+)\. (.*?)$\n(.*?)(?=^## \d+\. |^# |\Z)', body, re.S | re.M):
    chap[int(m.group(1))] = (m.group(2), m.group(3).rstrip() + '\n')

# il pezzo «Come decodifica DeepCW» del vecchio capitolo 1
deep = re.search(r'(### (?:Come decodifica DeepCW|How DeepCW decodes).*)', chap[1][1], re.S).group(1)

# nuovo ordine: (numero vecchio o chiave del testo nuovo, titolo nuovo o None, parte che comincia qui)
plan = [
    ('family', None, T['part1']), ('new14', None, None), ('install', None, None), (3, T['t3'], None),
    (4, T['t4'], T['part2']), (5, T['t5'], None), (7, T['t7'], None), (27, T['t27'], None), (6, T['t6'], None), (9, T['t9'], None),
    (10, None, T['part3']), (11, None, None), (12, None, None), (13, None, None), (14, None, None), ('auto', None, None), (15, None, None), (16, None, None),
    (17, T['t17'], T['part4']), (18, T['t18'], None), (20, T['t20'], None), (19, T['t19'], None),
    (21, None, T['part5']), (22, None, None), (23, None, None), (24, None, None), (25, T['t25'], None), (28, T['t28'], None),
]
newnum = {}
n = 0
for key, _, _ in plan:
    n += 1
    if isinstance(key, int): newnum[key] = n
newnum[1] = newnum[9]   # rimandi al vecchio capitolo 1: ora c'è la panoramica della finestra


# ritocchi finali: solo Windows, niente Mac/Linux; il Flex si chiama CWK-Flex.exe
POST = [
    (r'\*\*CWKey\.exe\*\*', '**CWK-Flex.exe**'),
    (r'### Windows, Linux (?:e|and) macOS\n\n[^\n]*\n\n', ''),
    (r'\n- \*\*macOS [^\n]*', ''),
    (r'\n\| (?:macOS|Linux) \| `~/Documents/CWKey`[^\n]*', ''),
    (r' \((?:sul Mac anche|on the Mac also) \*\*Cmd\*\*\)', ''),
    (r'\(Windows 11, macOS…\)', '(Windows 10, Windows 11)'),
    (r' \((?:dalla|from) 1\.2\)', ''),
    (r'`\\\|(\w\w)\\\|`', r'<code>&#124;\1&#124;</code>'),
    (r'(?<!Documenti )(?<!Documents )(?<!› )CWKey ›', 'CWK ›'),
    (r" L'audio della radio funziona su \*\*Windows e Linux\*\*; sul Mac non ancora\.", ''),
    (r' Radio audio works on \*\*Windows and Linux\*\*; not yet on Mac\.', ''),
]

def renum(text):
    def one(m):
        old = int(m.group(0))
        return str(newnum.get(old, old))
    # «capitolo 4», «capitoli 17–20», «chapter 4», «chapters 17-20», «capitoli 12 e 13»
    return re.sub(r'\b(capitol[oi]|chapters?) (\d+(?:\s*(?:–|-|e|and|o|or|,)\s*\d+)*)',
                  lambda m: m.group(1) + ' ' + re.sub(r'\d+', one, m.group(2)), text)

def brand(text):
    # «CWKey» come nome del programma diventa «CWK»; restano cartelle, file, indirizzi e il gruppo Telegram
    text = re.sub(r'(?<![/\\\w-])CWKey(?![\w/\\-]|\.(?:exe|app|adi)|\s*›| \*\*t)', 'CWK', text)
    text = text.replace('› CWK ›', '› CWKey ›')
    return text

out = [T['head'], '']
toc = []
for key, title, part in plan:
    if part:
        toc.append(f'\n**{part}**\n')
    if isinstance(key, int):
        t0, txt = chap[key]
        t = brand(title or t0)
        txt = renum(brand(T['fix'].get(key, lambda s: s)(txt)))
        if key in T['add']: txt = txt.rstrip() + '\n\n' + T['add'][key]
    else:
        t, txt = T[key]
        if key == 'new14':
            txt = txt + '\n' + renum(brand(deep))
    num = newnum[key] if isinstance(key, int) else plan.index((key, title, part)) + 1
    toc.append(f'{num}\\. {t}  ')
    if part:
        out.append(f'<div class="pb"></div>\n\n# {part}\n')
    out.append(f'## {num}. {t}\n')
    out.append(txt)

head_toc = '<div class="toc" markdown="1">\n\n**' + T['index'] + '**\n' + '\n'.join(toc) + '\n\n</div>\n\n<div class="pb"></div>\n'
doc = out[0] + '\n\n' + head_toc + '\n' + '\n'.join(out[2:]) + '\n\n---\n\n' + T['foot'] + '\n'
for a, b in POST:
    doc, k = re.subn(a, b, doc)
    if not k: print('  ritocco senza effetto:', a)
dst = os.path.join(root, 'CWK-PRO-Manuale.md' if lang == 'it' else 'CWK-PRO-Manual.md')
open(dst, 'w', encoding='utf-8').write(doc)
left = sorted(set(re.findall(r'(?<![/\\\w-])CWKey(?![\w/\\.-])', doc)))
print(dst, len(doc.splitlines()), 'righe', '· chapters', len(plan))
for bad in ('Thetis', 'FTDX10', 'Yaesu', 'macOS', 'AppImage'):
    c = len(re.findall(bad, doc))
    if c: print('  ancora', bad, c)
