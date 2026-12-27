# Schermate del manuale in una lingua: python3 tools/manual/shots_lang.py <it|en|es|fr|de|ru>
# Fa girare UiShot (anteprime, manuale, Icom) e copia le immagini con i nomi usati dal manuale in docs/manual/<lingua>/
import os, shutil, subprocess, sys
from PIL import Image
lang = sys.argv[1]
root = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
tmp = f'/tmp/cwkey-shots-{lang}'
out = os.path.join(root, 'docs', 'manual', lang)
os.makedirs(out, exist_ok=True)
dll = os.path.join(root, 'tools/UiShot/bin/Release/net8.0/UiShot.dll')
for cmd in (['preview', f'{tmp}/pv', lang], ['manual', f'{tmp}/mk', lang], ['icom', f'{tmp}/ic', lang]):
    done = os.path.join(cmd[1], '.ok')
    if os.path.exists(done): continue
    subprocess.run(['dotnet', dll] + cmd, check=True, cwd=root, stdout=subprocess.DEVNULL)
    open(done, 'w').close()
MAP = {
    'pv/anteprima-decode-normale': 'v07-decode', 'pv/anteprima-decodifica': 'v07-decode-contest',
    'pv/anteprima-testo-grande': 'v07-bigtext', 'pv/anteprima-contest-doppio': 'v07-contest-dupe',
    'pv/anteprima-contest-parziale': 'v07-contest-partial', 'pv/anteprima-macro': 'v07-macro',
    'pv/anteprima-macro-shift': 'v07-macro-shift', 'pv/anteprima-599-avanti-indietro': 'v07-599-pattern',
    'pv/anteprima-skimmer-599': 'v07-skimmer-pileup', 'pv/anteprima-skimmer-599-b': 'v07-skimmer-pileup-b',
    'pv/anteprima-hunt-dx': 'v07-dxalert', 'pv/anteprima-impostazioni-stazione': 'v07-set-station',
    'pv/anteprima-impostazioni-connessione': 'v07-set-radio', 'pv/anteprima-impostazioni-mb1': 'v07-set-mb1',
    'pv/anteprima-impostazioni-flex': 'v07-set-flex', 'pv/anteprima-impostazioni-decodifica': 'v07-set-decode',
    'pv/anteprima-impostazioni-skimmer': 'v07-set-skim', 'pv/anteprima-impostazioni-contest': 'v07-set-contest',
    'pv/anteprima-impostazioni-visualizzazione': 'v07-set-look', 'pv/anteprima-impostazioni-log': 'v07-set-log',
    'pv/anteprima-prima-apertura': 'v07-firstrun', 'pv/anteprima-contributo': 'v07-support',
    'pv/anteprima-credits': 'v09-credits', 'ic/anteprima-icom-impostazioni': 'v08-set-icom',
    'ic/anteprima-icom-skimmer': 'v10-set-skim-icom', 'ic/anteprima-flex-skimmer': 'v10-set-skim-flex',
    'mk/decode': 'decode', 'mk/skimmer': 'skimmer', 'mk/scp-click': 'scp-click', 'mk/logqso': 'logqso', 'mk/from-skimmer': 'from-skimmer', 'mk/dclick-ok': 'dclick-ok',
}
only = sys.argv[2:]  # nomi da copiare (vuoto = tutti)
for src, dst in MAP.items():
    if only and dst not in only: continue
    shutil.copy(f'{tmp}/{src}.png', f'{out}/{dst}.png')
if not only or 'v07-xit' in only:
    # XIT spento e acceso: la riga in alto, ingrandita 2 volte
    a = Image.open(f'{tmp}/pv/anteprima-xit-spento.png').crop((0, 0, 620, 37))
    b = Image.open(f'{tmp}/pv/anteprima-xit-acceso.png').crop((0, 0, 620, 37))
    im = Image.new('RGB', (620, 74)); im.paste(a, (0, 0)); im.paste(b, (0, 37))
    im.resize((1240, 148), Image.LANCZOS).save(f'{out}/v07-xit.png')
if not only or 'v07-ann-decode' in only:
    subprocess.run([sys.executable, os.path.join(root, 'tools/manual/annotate07.py'), f'{tmp}/pv', out], check=True)
print('ok', lang)
