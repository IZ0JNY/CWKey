// node tools/manual/render.js page.html out.pdf
// Se c'è page.cover.html (fatta da make_html.py) la copertina va davanti, senza margini e senza numero di pagina.
const { chromium } = require('playwright');
const fs = require('fs'), path = require('path'), { execFileSync } = require('child_process');
(async () => {
  const [src, out, name = 'CWKey'] = process.argv.slice(2);
  const b = await chromium.launch();
  const p = await b.newPage();
  await p.goto('file://' + path.resolve(src), { waitUntil: 'load' });
  await p.pdf({ path: out, format: 'A4', printBackground: true, preferCSSPageSize: true,
    displayHeaderFooter: true, headerTemplate: '<span></span>',
    footerTemplate: '<div style="font-size:8px;width:100%;text-align:center;color:#888">' + name + ' · <span class="pageNumber"></span>/<span class="totalPages"></span></div>' });
  const cov = src.replace(/\.html$/, '') + '.cover.html';
  if (fs.existsSync(cov)) {
    await p.goto('file://' + path.resolve(cov), { waitUntil: 'load' });
    const cpdf = out + '.cover.pdf';
    await p.pdf({ path: cpdf, format: 'A4', printBackground: true, preferCSSPageSize: true, pageRanges: '1' });
    execFileSync('python3', ['-c', 'import sys,pypdf\nw=pypdf.PdfWriter()\nfor f in sys.argv[1:3]: w.append(f)\nw.write(sys.argv[3])', cpdf, out, out + '.tmp']);
    fs.renameSync(out + '.tmp', out); fs.unlinkSync(cpdf);
  }
  await b.close();
})();
