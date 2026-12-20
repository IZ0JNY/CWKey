# Manuale: Markdown → HTML stampabile (poi render.js lo trasforma in PDF con Chromium)
# python3 tools/manual/make_html.py docs/MANUALE.md out.html
import sys, os, markdown
src, out = sys.argv[1], sys.argv[2]
base = os.path.abspath(os.path.dirname(src))
md = open(src, encoding='utf-8').read()
body = markdown.markdown(md, extensions=['tables', 'md_in_html'])
body = body.replace('src="manual/', f'src="file://{base}/manual/')
css = """
@page { size: A4; margin: 16mm 15mm 18mm 15mm; }
body { font-family: 'DejaVu Sans', 'Segoe UI', Arial, sans-serif; font-size: 10.5pt; line-height: 1.45; color: #1a1d24; }
h1 { font-size: 24pt; color: #0b2a5c; margin: 0 0 4pt; }
h1 + p strong { font-size: 13pt; color: #2c4a7a; }
h2 { font-size: 15pt; color: #0b2a5c; border-bottom: 2px solid #3c8de0; padding-bottom: 2pt; margin-top: 18pt; page-break-after: avoid; }
h3 { font-size: 12pt; color: #2c4a7a; margin-top: 12pt; page-break-after: avoid; }
img { max-width: 100%; max-height: 95mm; display: block; margin: 8pt auto; border: 1px solid #c8cfd9; border-radius: 4px; page-break-inside: avoid; }
p:has(img) { page-break-inside: avoid; text-align: center; }
table { border-collapse: collapse; margin: 6pt 0; page-break-inside: avoid; }
th, td { border: 1px solid #c8cfd9; padding: 3pt 8pt; text-align: left; vertical-align: top; }
th { background: #e8eef7; }
code { font-family: 'DejaVu Sans Mono', Consolas, monospace; font-size: 9.5pt; background: #eef1f5; padding: 0 3pt; border-radius: 3px; }
hr { border: 0; border-top: 1px solid #c8cfd9; margin: 12pt 0; }
a { color: #1c5fb8; text-decoration: none; }
li { margin: 2pt 0; }
.pb { page-break-after: always; }
.donate { margin: 10pt 0 14pt; }
.donate a.pp { display: inline-block; margin: 3pt 4pt 3pt 0; padding: 6pt 12pt; border-radius: 16pt; background: #0070ba; color: #fff; font-weight: bold; font-size: 11pt; }
.donate a.free { background: #003087; }
.toc { columns: 2; column-gap: 24pt; font-size: 10.5pt; margin-top: 10pt; }
.toc ol { margin: 0; padding-left: 18pt; }
h2 { page-break-before: auto; }
"""
import re as _re
_m = _re.search(r'manual/(\w\w)/', md)
lang = _m.group(1) if _m else 'en'
# il manuale romeno usa le immagini inglesi: la lingua si riconosce dal nome del file (MANUAL-RO.md)
if os.path.basename(src).upper().endswith('-RO.MD'): lang = 'ro'
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from cover import cover_html, cover_pro_html, cover_ic705_html, COVER_CSS
title = md.splitlines()[0].lstrip('# ').strip()
html = f"<!doctype html><html><head><meta charset='utf-8'><title>{title}</title><style>{css}</style></head><body>{body}</body></html>"
open(out, 'w', encoding='utf-8').write(html)
# copertina a parte (pagina intera senza margini): render.js la mette davanti
cov = f"<!doctype html><html><head><meta charset='utf-8'><style>@page {{ size: A4; margin: 0; }} body {{ margin: 0; }} {COVER_CSS}</style></head><body>{(cover_ic705_html if title.startswith('CWK for IC-705') else cover_pro_html if title.startswith('CWK PRO') else cover_html)(lang, base)}</body></html>"
open(out[:-5] + '.cover.html' if out.endswith('.html') else out + '.cover.html', 'w', encoding='utf-8').write(cov)
