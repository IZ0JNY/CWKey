# Figure del manuale CWK Aurora: segnale vero (registrazione ON4KHG), schema, errori al simulatore.
# python3 tools/manual/aurora_figures.py on4khg.wav  ->  docs/manual/aurora/<lingua>/fig-*.svg
import sys, os, wave, zlib, struct, base64
import numpy as np
out = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'docs', 'manual', 'aurora')
INK, SOFT, GRID, BLUE, ORANGE, AQUA = '#191919', '#666666', '#e3e6ea', '#257de0', '#f47230', '#00b894'
F = "font-family=\"'DejaVu Sans',Arial,sans-serif\""

def png(rgb):
    h, w, _ = rgb.shape
    raw = b''.join(b'\0' + rgb[y].tobytes() for y in range(h))
    c = lambda t, d: struct.pack('>I', len(d)) + t + d + struct.pack('>I', zlib.crc32(t + d))
    return b'\x89PNG\r\n\x1a\n' + c(b'IHDR', struct.pack('>IIBBBBB', w, h, 8, 2, 0, 0, 0)) + c(b'IDAT', zlib.compress(raw)) + c(b'IEND', b'')

w = wave.open(sys.argv[1]); x = np.frombuffer(w.readframes(w.getnframes()), np.int16).astype(float)
T0, T1 = 18.75, 23.6
n = (len(x) - 128) // 40
P = np.abs(np.fft.rfft(np.stack([x[i*40:i*40+128] for i in range(n)]) * np.hanning(128))) ** 2
N = np.percentile(P, 25, axis=0)
E = np.sqrt(np.convolve((P[:, 8:13] / N[8:13]).mean(1), np.ones(6) / 6, 'same'))           # 469-781 Hz sommati
t = np.arange(len(x)) / 8000                                                              # filtro stretto da circa 75 Hz sul centro
z = x * np.exp(-2j * np.pi * 625 * t); k = np.hanning(214); nb = np.abs(np.convolve(z, k / k.sum(), 'same'))[64::40][:n]
S = np.log10(np.abs(np.fft.rfft(np.stack([x[i*40:i*40+256] * np.hanning(256) for i in range(n - 4)]), 512)) ** 2 + 1)[:, 13:96]
a, b = int(T0 * 200), int(T1 * 200)
s = S[a:b].T[::-1]; lo, hi = np.percentile(s, 45), np.percentile(s, 99.7); v = np.clip((s - lo) / (hi - lo), 0, 1)
v = np.repeat(np.repeat(v, 3, 0), 1, 1)[..., None]
img = (np.array([245, 248, 252]) * (1 - v) + np.array([14, 61, 126]) * v).astype(np.uint8)
IMG = base64.b64encode(png(img)).decode()
LETTERS = [('N', 18.95, 19.27), ('J', 19.36, 20.13), ('O', 20.4, 21.12), ('1', 21.28, 22.12), ('0', 22.36, 23.42)]

def signal(L):
    W, X0, X1 = 760, 92, 750
    px = lambda tt: X0 + (tt - T0) / (T1 - T0) * (X1 - X0)
    def line(y, top, h, col):
        q = y[a:b]; m = np.percentile(q, 1); q = np.clip((q - m) / (np.percentile(q, 99.5) - m), 0, 1.05)
        return f'<polyline fill="none" stroke="{col}" stroke-width="1.6" points="' + ' '.join(f'{X0 + i / (b - a) * (X1 - X0):.1f},{top + h - v * h:.1f}' for i, v in enumerate(q)) + '"/>'
    o = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {W} 420" {F}>']
    o.append(f'<text x="0" y="14" font-size="12" font-weight="bold" fill="{INK}">{L[0]}</text>')
    o.append(f'<image x="{X0}" y="22" width="{X1-X0}" height="120" preserveAspectRatio="none" href="data:image/png;base64,{IMG}"/>')
    for hz in (500, 1000):
        y = 22 + 120 * (1 - (hz / 15.625 - 13) / 83); o.append(f'<text x="{X0-6}" y="{y+4:.0f}" font-size="11" fill="{SOFT}" text-anchor="end">{hz} Hz</text>')
    o.append(f'<text x="0" y="170" font-size="12" font-weight="bold" fill="{INK}">{L[1]}</text>' + line(nb, 180, 70, ORANGE))
    o.append(f'<text x="0" y="280" font-size="12" font-weight="bold" fill="{INK}">{L[2]}</text>' + line(E, 290, 70, BLUE))
    for y in (250, 360): o.append(f'<line x1="{X0}" x2="{X1}" y1="{y}" y2="{y}" stroke="{GRID}"/>')
    for c, s0, s1 in LETTERS:
        o.append(f'<line x1="{px(s0):.0f}" x2="{px(s1):.0f}" y1="370" y2="370" stroke="{INK}" stroke-width="1.5"/><text x="{(px(s0)+px(s1))/2:.0f}" y="390" font-size="16" font-weight="bold" fill="{INK}" text-anchor="middle">{c}</text>')
    o.append(f'<text x="{X0}" y="412" font-size="11" fill="{SOFT}">{L[3]}</text></svg>')
    return ''.join(o)

def flow(L):
    o = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="-2 0 764 250" {F}><defs><marker id="a" markerWidth="8" markerHeight="8" refX="7" refY="4" orient="auto"><path d="M0,0 L8,4 L0,8 z" fill="{SOFT}"/></marker></defs>']
    def box(x, y, w, h, title, sub, col=BLUE):
        o.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="6" fill="#fff" stroke="{col}" stroke-width="1.5"/><text x="{x+w/2}" y="{y+22}" font-size="12.5" font-weight="bold" fill="{INK}" text-anchor="middle">{title}</text>')
        for i, l in enumerate(sub): o.append(f'<text x="{x+w/2}" y="{y+40+i*15}" font-size="11" fill="{SOFT}" text-anchor="middle">{l}</text>')
    def arr(d): o.append(f'<path d="{d}" fill="none" stroke="{SOFT}" stroke-width="1.5" marker-end="url(#a)"/>')
    box(0, 85, 125, 80, *L[0]); box(150, 85, 150, 80, *L[1]); box(325, 85, 125, 80, *L[2])
    box(480, 10, 135, 80, *L[3], ORANGE); box(480, 160, 135, 80, *L[4], ORANGE); box(645, 85, 113, 80, *L[5], AQUA)
    for d in ('M125,125 H148', 'M300,125 H323', 'M450,115 C468,115 462,50 478,50', 'M450,135 C468,135 462,200 478,200', 'M615,50 C632,50 628,115 643,115', 'M615,200 C632,200 628,135 643,135'): arr(d)
    return ''.join(o) + '</svg>'

SNR = [15, 12, 9, 6, 3]
CER = [('c', [72.7, 99.7, 99.7, 99.7, 99.7], SOFT), ('u', [0.0, 0.0, 0.6, 2.3, 51.1], BLUE)]
def errors(L):
    X = lambda i: 70 + i * 125; Y = lambda v: 30 + (100 - v) * 2
    o = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 760 285" {F}>']
    for g in (0, 25, 50, 75, 100): o.append(f'<line x1="60" x2="590" y1="{Y(g)}" y2="{Y(g)}" stroke="{GRID}"/><text x="52" y="{Y(g)+4}" font-size="11" fill="{SOFT}" text-anchor="end">{g} %</text>')
    for i, sn in enumerate(SNR): o.append(f'<text x="{X(i)}" y="250" font-size="11" fill="{SOFT}" text-anchor="middle">{sn} dB</text>')
    for (k, v, col), name in zip(CER, L[:2]):
        o.append(f'<polyline fill="none" stroke="{col}" stroke-width="2" points="' + ' '.join(f'{X(i)},{Y(q)}' for i, q in enumerate(v)) + '"/>')
        for i, q in enumerate(v): o.append(f'<circle cx="{X(i)}" cy="{Y(q)}" r="4" fill="{col}" stroke="#fff" stroke-width="2"/>')
        for j, t in enumerate(name): o.append(f'<text x="600" y="{Y(v[-1])+4+j*15}" font-size="12" font-weight="{"bold" if j == 0 else "normal"}" fill="{INK if j == 0 else SOFT}">{t}</text>')
        o += [f'<text x="{X(i)}" y="{Y(q)-10}" font-size="11" fill="{INK}" text-anchor="middle">{str(q).replace(".", L[3])}</text>' for i, q in enumerate(v) if k == 'u' or i == 0]
    o.append(f'<text x="60" y="275" font-size="11" fill="{SOFT}">{L[2]}</text></svg>')
    return ''.join(o)

TXT = {
 'en': dict(sig=['The received signal: a band of hiss, not a line', 'What a normal narrow filter (about 75 Hz) hears', 'Power summed over the whole band (469-781 Hz)', 'Real recording, ON4KHG, 4.85 s out of 31. The letters were read by eye on the blue trace.'],
  flow=[('Radio audio', ['filter 2-3 kHz', '16 ms slices,', 'one every 5 ms']), ('Sum the power', ['each slice row divided', 'by its own noise,', 'only inside band B']), ('Envelope', ['key down /', 'key up']), ('Reading 1', ['classic decoder on', 'the envelope']), ('Reading 2', ['clean 800 Hz tone', 'to DeepCW']), ('One text', ['white = both', 'grey = one only'])],
  err=[('Normal decoder', 'classic, tuned on it'), ('CWK Aurora', 'the single text'), 'Simulated signal 1000 Hz wide, 15 WPM. SNR in 500 Hz with the key down. Average of 3 runs per point.', '.']),
 'it': dict(sig=['Il segnale ricevuto: una fascia di soffio, non una riga', 'Quello che sente un filtro stretto normale (circa 75 Hz)', 'Potenza sommata su tutta la banda (469-781 Hz)', 'Registrazione vera, ON4KHG, 4,85 s su 31. Le lettere sono lette a occhio sulla traccia blu.'],
  flow=[('Audio radio', ['filtro 2-3 kHz', 'fette da 16 ms,', 'una ogni 5 ms']), ('Somma potenza', ['ogni riga divisa per', 'il suo rumore, solo', 'dentro la banda B']), ('Inviluppo', ['tasto giù /', 'tasto su']), ('Lettura 1', ['decoder classico', 'sull\'inviluppo']), ('Lettura 2', ['nota pulita a 800 Hz', 'per DeepCW']), ('Un testo', ['bianche: 2 su 2', 'grigie: 1 su 2'])],
  err=[('Decoder normale', 'classico, già centrato'), ('CWK Aurora', 'il testo unico'), 'Segnale simulato largo 1000 Hz, 15 WPM. SNR in 500 Hz col tasto giù. Media di 3 prove per punto.', ',']),
}
for l, t in TXT.items():
    for name, fn in (('sig', signal), ('flow', flow), ('err', errors)):
        open(os.path.join(out, l, f'fig-{name}.svg'), 'w', encoding='utf-8').write(fn(t[name]))
