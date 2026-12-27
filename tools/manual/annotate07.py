# Numeri gialli sulle schermate vere della 0.7 (decodifica e skimmer) per le tabelle del manuale
# python3 tools/manual/annotate07.py <cartella anteprime> <cartella uscita>
import sys
from PIL import Image, ImageDraw, ImageFont
src, out = sys.argv[1], sys.argv[2]
F = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 22)
DEC = [(33,36),(118,36),(195,18),(330,36),(700,38),(850,38),(450,62),(30,117),(110,175),(862,98),
       (178,204),(612,220),(722,220),(420,227),(450,488),(260,590),(645,590),(725,590),(835,590)]
SKI = [(85,64),(215,64),(286,64),(339,64),(650,43),(745,64),(858,64),(300,95),(470,78),(566,96),
       (610,126),(55,290),(120,290),(185,290),(225,290),(255,290),(450,290),(450,488)]
def ann(name, pts, dst):
    im = Image.open(f'{src}/{name}.png').convert('RGB')
    S = 2
    im = im.resize((im.width*S, im.height*S), Image.LANCZOS)
    d = ImageDraw.Draw(im)
    for i, (x, y) in enumerate(pts, 1):
        x, y, r = x*S, y*S, 17
        d.ellipse((x-r, y-r, x+r, y+r), fill=(255, 214, 0), outline=(0, 0, 0), width=3)
        t = str(i); w = d.textlength(t, font=F)
        d.text((x - w/2, y - 13), t, fill=(0, 0, 0), font=F)
    im.save(f'{out}/{dst}.png')
ann('anteprima-decode-normale', DEC, 'v07-ann-decode')
ann('anteprima-skimmer-599-a', SKI, 'v07-ann-skimmer')
