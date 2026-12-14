#!/usr/bin/env bash
# Signing material stays outside the checkout. Keep a private backup to sign updates.
set -eu
cd "$(dirname "$0")/.."
umask 077
root="${NIGHT_SHIFT_SIGNING:-$HOME/.config/gizmos-night-shift/signing}"
player="${ANDROID_PLAYER:-/Applications/Unity/Hub/Editor/6000.3.29f1/PlaybackEngines/AndroidPlayer}"
export JAVA_HOME="${NIGHT_SHIFT_JAVA_HOME:-$player/OpenJDK}"
mkdir -p "$root"
export NIGHT_SHIFT_SIGNING="$(cd "$root" && pwd -P)"
case "$NIGHT_SHIFT_SIGNING/" in
  "$PWD/"*) echo "Use a signing directory outside this project." >&2; exit 1 ;;
esac
store="$root/nightshift.keystore"
password="$root/passphrase"
if [[ ! -f "$store" && ! -f "$password" ]]; then
  openssl rand -hex 32 > "$password"
  "$JAVA_HOME/bin/keytool" -genkeypair -noprompt -alias nightshift -keyalg RSA -keysize 3072 \
    -sigalg SHA256withRSA -validity 14600 -keystore "$store" -storetype PKCS12 \
    -storepass:file "$password" -keypass:file "$password" -dname "CN=Gizmos Night Shift, O=Nearbycoder"
fi
[[ -s "$store" && -s "$password" ]] || { echo "The signing folder is incomplete." >&2; exit 1; }
Tools/unity.sh Android Build.Player
"${APKSIGNER:-$player/SDK/build-tools/36.0.0/apksigner}" verify --verbose Builds/Android/GizmosNightShift.apk
