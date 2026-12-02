// node tools/manual/render.js page.html out.pdf
const { chromium } = require('playwright');
(async () => {
  const [src, out, name = 'CWKey'] = process.argv.slice(2);
  const b = await chromium.launch();
  const p = await b.newPage();
  await p.goto('file://' + require('path').resolve(src), { waitUntil: 'load' });
  await p.pdf({ path: out, format: 'A4', printBackground: true, preferCSSPageSize: true,
    displayHeaderFooter: true, headerTemplate: '<span></span>',
    footerTemplate: '<div style="font-size:8px;width:100%;text-align:center;color:#888">' + name + ' · <span class="pageNumber"></span>/<span class="totalPages"></span></div>' });
  await b.close();
})();
