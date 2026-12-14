#!/usr/bin/env bash
set -eu
cd "$(dirname "$0")/.."
dir="$PWD/Builds/reel-hd"
mkdir -p "$dir" Site/media
if [[ "${1:-capture}" != encode ]]; then
  Tools/unity.sh StandaloneOSX Build.TestPlayer
  app=Builds/QA/Mac/GizmosNightShift.app
  bin="$(find "$app/Contents/MacOS" -type f -perm -111 | head -1)"
  "$bin" -batchmode -force-metal -screen-fullscreen 0 -screen-width 1280 -screen-height 720 \
    -logFile "$dir/unity.log" --night-movie "$dir"
fi
node Tools/reel-audio.mjs
ffmpeg -loglevel error -y -framerate 30 -i "$dir/%04d.jpg" -f s16le -ar 32000 -ac 2 -i "$dir/track.pcm" \
  -c:v libx264 -preset medium -crf 21 -pix_fmt yuv420p -profile:v high -level 4.0 -movflags +faststart \
  -metadata title="Gizmo's Night Shift | Gameplay" -c:a aac -b:a 144k -ar 48000 -shortest Site/media/gameplay.mp4
ffmpeg -loglevel error -y -i Game/Assets/Resources/Audio/themeWindow.wav -c:a libmp3lame -q:a 2 -ar 44100 \
  -metadata title="Window Seat" -metadata album="Gizmo's Night Shift" Site/media/window-seat.mp3
ffprobe -v error -show_entries stream=codec_name,width,height,nb_frames,duration -of compact Site/media/gameplay.mp4
