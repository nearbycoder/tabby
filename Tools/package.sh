#!/usr/bin/env bash
# Assemble tested release builds on macOS. All temporary copies are isolated.
set -euo pipefail
cd "$(dirname "$0")/.."
export COPYFILE_DISABLE=1
mkdir -p Builds Release
work=$(mktemp -d "$PWD/Builds/package.XXXXXXXX")
trap 'rm -rf "$work"' EXIT
out="$work/out"
mkdir -p "$out" "$work/desktop" "$work/phone/Payload" "$work/sim" "$work/web" "$work/music"
prefix=GizmosNightShift
player="$prefix.app"
copy_runtime() {
  mkdir -p "$2"
  rsync -a --exclude='.DS_Store' --exclude='*.pdb' --exclude='*.dSYM' --exclude='*.log' \
    --exclude='*BackUpThisFolder*' --exclude='*DoNotShip*' "$1/" "$2/"
}

package_web() {
  node Tools/export-site.mjs
  copy_runtime Builds/Pages/play "$work/web/$prefix-Web"
  cp docs/Web.txt "$work/web/$prefix-Web/README.txt"
  (cd "$work/web"; zip -Xqr "$out/$prefix-Web.zip" "$prefix-Web")
}

# Repackage the web shell without changing a single byte in the native
# downloads. Start with a verified, complete release and stage everything.
if [[ "${1:-}" == --web-only ]]; then
  (cd Release && shasum -a 256 -c SHA256SUMS.txt)
  for asset in macOS.zip Windows.zip Linux.tar.gz Android.apk iOS-Simulator.zip iOS-unsigned.ipa Soundtrack.zip; do
    cp "Release/$prefix-$asset" "$out/"
  done
  package_web
  (
    cd "$out"
    unzip -tq "$prefix-Web.zip"
    shasum -a 256 "$prefix"-* > SHA256SUMS.txt
    shasum -a 256 -c SHA256SUMS.txt
  )
  cp "$out/$prefix-Web.zip" "$out/SHA256SUMS.txt" Release/
  exit 0
fi
if (( $# )); then echo "Usage: $0 [--web-only]" >&2; exit 2; fi

mac="$PWD/Builds/Mac/$player"
sim="$PWD/Builds/Derived-Simulator/Build/Products/Release-iphonesimulator/$player"
device="$PWD/Builds/Derived-iOS/Build/Products/Release-iphoneos/$player"
apk="$PWD/Builds/Android/$prefix.apk"
test -s Builds/Windows/$prefix.exe
test -x Builds/Linux/$prefix.x86_64
test -s "$sim/$prefix" && test -s "$device/$prefix"
codesign --verify --deep --strict "$mac"
archs=$(lipo -archs "$mac/Contents/MacOS/Gizmo's Night Shift")
[[ " $archs " == *" arm64 "* && " $archs " == *" x86_64 "* ]]
ditto -c -k --keepParent --norsrc --noextattr --noqtn "$mac" "$out/$prefix-macOS.zip"

copy_runtime Builds/Windows "$work/desktop/$prefix"
(cd "$work/desktop"; zip -Xqr "$out/$prefix-Windows.zip" "$prefix")
copy_runtime Builds/Linux "$work/linux/$prefix"
chmod +x "$work/linux/$prefix/$prefix.x86_64"
(cd "$work/linux"; tar --no-xattrs --no-mac-metadata --uid 0 --gid 0 --uname root --gname root -czf "$out/$prefix-Linux.tar.gz" "$prefix")

android="${ANDROID_PLAYER:-/Applications/Unity/Hub/Editor/6000.3.29f1/PlaybackEngines/AndroidPlayer}"
export JAVA_HOME="${NIGHT_SHIFT_JAVA_HOME:-$android/OpenJDK}"
"${APKSIGNER:-$android/SDK/build-tools/36.0.0/apksigner}" verify "$apk"
install -m 644 "$apk" "$out/$prefix-Android.apk"

# Only the device app goes into the IPA. There are no development profiles.
copy_runtime "$device" "$work/phone/Payload/$player"
copy_runtime "$sim" "$work/sim/$player"
for app in "$work/phone/Payload/$player" "$work/sim/$player"; do
  test ! -e "$app/embedded.mobileprovision"
  test ! -e "$app/_CodeSignature"
  xcrun strip -S "$app/$prefix"
  [[ "$(lipo -archs "$app/$prefix")" == arm64 ]]
done
(cd "$work/phone"; zip -Xqr "$out/$prefix-iOS-unsigned.ipa" Payload)
(cd "$work/sim"; zip -Xqr "$out/$prefix-iOS-Simulator.zip" "$player")

package_web

score=Game/Assets/Resources/Audio
tracks="$work/music/$prefix-Soundtrack"
mkdir -p "$tracks"
cp "$score/themeWindow.wav" "$tracks/01 Window Seat.wav"
cp "$score/themeRoof.wav" "$tracks/02 Lantern Row.wav"
cp "$score/themeCanal.wav" "$tracks/03 Koi Canal.wav"
cp "$score/themeOni.wav" "$tracks/04 The Midnight Parade.wav"
cp "$score/themeTea.wav" "$tracks/05 Tea at the Night Market.wav"
(cd "$work/music"; zip -Xqr "$out/$prefix-Soundtrack.zip" "$prefix-Soundtrack")

# Check the extraction as well as the original Mac signature.
ditto -x -k "$out/$prefix-macOS.zip" "$work/macos"
codesign --verify --deep --strict "$work/macos/$player"
(
  cd "$out"
  for archive in *.zip *.ipa *.apk; do unzip -tq "$archive" >/dev/null; done
  tar -tzf "$prefix-Linux.tar.gz" >/dev/null
  shasum -a 256 "$prefix"-* > SHA256SUMS.txt
  shasum -a 256 -c SHA256SUMS.txt
)
cp "$out"/* Release/
echo "Packaged eight downloads and SHA256SUMS.txt in Release/"
