#!/usr/bin/env bash
set -eu
cd "$(dirname "$0")/.."
editor="${UNITY:-/Applications/Unity/Hub/Editor/6000.3.29f1/Unity.app/Contents/MacOS/Unity}"
mkdir -p Builds
target="${1:-StandaloneOSX}"
method="${2:-Build.Player}"
log="Builds/${target}-${method}.log"
"$editor" -batchmode -nographics -quit -projectPath "$PWD/Game" -buildTarget "$target" -executeMethod "NightShift.Editor.$method" -logFile "$PWD/$log" || {
  grep -i -A6 -B2 -E 'error|exception|failed' "$log" | tail -90
  exit 1
}
grep -E '(Packed all|Night Shift|Build completed|Build result|Succeeded|Exiting batchmode)' "$log" | tail -14
