#!/usr/bin/env bash
# macOS. Run Tools/unity.sh StandaloneOSX Build.TestPlayer first.
set -eu
cd "$(dirname "$0")/.."
width="${1:-1280}"; height="${2:-720}"; folder="${3:-cap}"
dir="$PWD/Builds/$folder"
mkdir -p "$dir"
app=Builds/QA/Mac/GizmosNightShift.app
bin="$(find "$app/Contents/MacOS" -type f -perm -111 | head -1)"
"$bin" -batchmode -force-metal -screen-fullscreen 0 -screen-width "$width" -screen-height "$height" -logFile "$dir/player.log" --night-capture "$dir"
grep -E 'Captured|Exception|Error:|Shader error|error CS' "$dir/player.log" | cut -c1-240
test -s "$dir/records.png"
