#!/bin/sh
# CWKey.app per macOS preparato su Linux: packaging/macos/build-app-linux.sh <publish osx-*> <versione> <rcodesign> <zip di uscita>
# L'icona .icns si fa con Pillow; la firma ad hoc (necessaria su Apple Silicon) con rcodesign.
set -e
PUB="$1"; VER="$2"; SIGN="$3"; OUT="$4"
HERE="$(cd "$(dirname "$0")" && pwd)"
WORK="$(mktemp -d)"
APP="$WORK/CWKey.app"
mkdir -p "$APP/Contents/MacOS" "$APP/Contents/Resources"
cp -R "$PUB"/. "$APP/Contents/MacOS/"
# in Contents/MacOS ci va solo codice (eseguibile single-file e dylib): altri file perdono la firma nello zip e macOS dice che l'app è danneggiata
for f in "$APP/Contents/MacOS/"*.txt "$APP/Contents/MacOS/"*.md "$APP/Contents/MacOS/"*.pdb; do
  [ -e "$f" ] || continue
  case "$f" in *.pdb) rm -f "$f" ;; *) mv "$f" "$APP/Contents/Resources/" ;; esac
done
sed "s/@VERSION@/$VER/g" "$HERE/Info.plist" > "$APP/Contents/Info.plist"
printf 'APPL????' > "$APP/Contents/PkgInfo"
python3 -c "from PIL import Image; Image.open('$HERE/../icon.png').save('$APP/Contents/Resources/CWKey.icns')"
find "$APP/Contents/MacOS" -type f -exec chmod 755 {} +
"$SIGN" sign "$APP"
"$SIGN" verify "$APP" || true
cp "$HERE/LEGGIMI.txt" "$WORK/LEGGIMI - README.txt"
# licenze anche fuori dall'app, accanto al LEGGIMI (dentro restano in Contents/Resources)
cp "$APP/Contents/Resources/LICENSE.txt" "$APP/Contents/Resources/THIRD-PARTY-NOTICES.txt" "$WORK/"
(cd "$WORK" && zip -q -r -y "$OUT" "CWKey.app" "LEGGIMI - README.txt" "LICENSE.txt" "THIRD-PARTY-NOTICES.txt")
