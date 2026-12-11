#!/bin/sh
# CWKey.app per macOS: packaging/macos/build-app.sh <cartella del publish osx-*> <versione> <zip di uscita>
set -e
PUB="$1"; VER="$2"; OUT="$3"
HERE="$(cd "$(dirname "$0")" && pwd)"
WORK="$(mktemp -d)"
APP="$WORK/CWKey.app"
mkdir -p "$APP/Contents/MacOS" "$APP/Contents/Resources"
cp -R "$PUB"/. "$APP/Contents/MacOS/"
sed "s/@VERSION@/$VER/g" "$HERE/Info.plist" > "$APP/Contents/Info.plist"
# icona .icns dalla png
SET="$WORK/CWKey.iconset"; mkdir -p "$SET"
for s in 16 32 128 256 512; do
  sips -z $s $s "$HERE/../icon.png" --out "$SET/icon_${s}x${s}.png" >/dev/null
  d=$((s * 2)); if [ $d -le 512 ]; then sips -z $d $d "$HERE/../icon.png" --out "$SET/icon_${s}x${s}@2x.png" >/dev/null; fi
done
iconutil -c icns "$SET" -o "$APP/Contents/Resources/CWKey.icns"
chmod +x "$APP/Contents/MacOS/CWKey"
# firma ad hoc: senza firma un programma arm64 non parte del tutto
codesign --force --deep --sign - "$APP"
(cd "$WORK" && ditto -c -k --sequesterRsrc --keepParent "CWKey.app" "$OUT")
