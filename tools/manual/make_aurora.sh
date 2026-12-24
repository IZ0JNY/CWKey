#!/bin/sh
# PDF del manuale CWK Aurora, inglese e italiano: sh tools/manual/make_aurora.sh   (pip: markdown, pypdf; node: playwright)
cd "$(dirname "$0")/../.."
for n in Manual Manuale; do
  python3 tools/manual/make_html.py docs/CWK-Aurora-$n.md /tmp/aurora-$n.html
  rm -f /tmp/aurora-$n.cover.html
  # niente copertina; le parti cominciano con un titolo più piccolo di quello del documento
  sed -i 's#</style>#h1:not(:first-of-type){font-size:18pt;margin-top:22pt;page-break-after:avoid} h1:nth-of-type(3){page-break-before:always} h2{font-size:14pt} table{width:100%} td code{white-space:nowrap} img[src$=".svg"]{border:0;max-height:none;width:100%}</style>#' /tmp/aurora-$n.html
  node tools/manual/render.js /tmp/aurora-$n.html docs/CWK-Aurora-$n.pdf 'CWK Aurora'
done
