#!/usr/bin/env bash
# Export web encodings of the original illustrations and a Unity gameplay frame.
set -eu
cd "$(dirname "$0")/.."
art=Game/Assets/Graphics
mkdir -p Site/art Site/play/assets
cwebp -quiet -m 6 -q 95 -alpha_q 100 "$art/Illustrated.png" -o Site/art/collection.webp
cwebp -quiet -m 6 -q 92 "$art/Views.jpg" -o Site/art/districts.webp
cwebp -quiet -m 6 -q 95 "$art/Skyline.png" -o Site/art/skyline.webp
cwebp -quiet -m 6 -q 97 -alpha_q 100 "$art/Title.png" -o Site/art/title.webp
if [[ -f Builds/release-shots/crowd.png ]]; then
  cwebp -quiet -m 6 -q 94 Builds/release-shots/crowd.png -o Site/media/rooftop.webp
fi
cp Site/art/{gizmo,app-192,app-512}.png Site/play/assets/
node Tools/site-data.mjs
