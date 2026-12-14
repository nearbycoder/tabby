#!/usr/bin/env bash
# Run on a Linux host with xvfb, xdotool and scrot in PATH.
set -eu
cd "${1:-Linux}"
export LIBGL_ALWAYS_SOFTWARE=1
export MESA_GL_VERSION_OVERRIDE=4.5
export SDL_AUDIODRIVER=dummy
timeout 75 xvfb-run -a -s "-screen 0 1280x720x24 +extension GLX" bash -se <<'GIZMO'
./GizmosNightShift.x86_64 -force-glcore -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$PWD/player.log" >/dev/null 2>&1 &
pid=$!
trap 'kill "$pid" 2>/dev/null || true' EXIT
window=$(timeout 40 xdotool search --sync --onlyvisible --name "Gizmo" |head -1)
test -n "$window"
xdotool windowfocus "$window"
scrot -o -d 4 title.png
xdotool key --delay 250 Return
xdotool keydown d
scrot -o -d 1 play.png
xdotool keyup d
xdotool key --delay 175 space
xdotool key --delay 190 p
scrot -o -d 1 pause.png
test -s pause.png
GIZMO
if grep -Eq 'Exception:|Shader error|NullReference|Shader .*not supported' player.log; then exit 1; fi
