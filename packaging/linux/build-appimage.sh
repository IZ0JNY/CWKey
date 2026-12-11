#!/bin/sh
# AppImage di CWKey: packaging/linux/build-appimage.sh <cartella del publish linux-x64> <appimagetool> <uscita>
set -e
PUB="$1"; TOOL="$2"; OUT="$3"
HERE="$(dirname "$(readlink -f "$0")")"
APPDIR="$(mktemp -d)/CWKey.AppDir"
mkdir -p "$APPDIR/usr/bin" "$APPDIR/usr/share/applications" "$APPDIR/usr/share/icons/hicolor/512x512/apps"
cp -R "$PUB"/. "$APPDIR/usr/bin/"
chmod +x "$APPDIR/usr/bin/CWKey"
cp "$HERE/AppRun" "$APPDIR/AppRun"; chmod +x "$APPDIR/AppRun"
cp "$HERE/cwkey.desktop" "$APPDIR/cwkey.desktop"
cp "$HERE/cwkey.desktop" "$APPDIR/usr/share/applications/"
cp "$HERE/../icon.png" "$APPDIR/cwkey.png"
cp "$HERE/../icon.png" "$APPDIR/usr/share/icons/hicolor/512x512/apps/cwkey.png"
ln -sf cwkey.png "$APPDIR/.DirIcon"
ARCH=x86_64 "$TOOL" --appimage-extract-and-run --no-appstream "$APPDIR" "$OUT"
