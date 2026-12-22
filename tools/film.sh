#!/usr/bin/env bash
# Joins a film's pictures and its sound (tests/Support/Film.cs) into one file that a phone plays. It needs ffmpeg, which nothing else here does.
#
#   SANDBOX_FILM=1 tools/check.sh TempleFilmTests        makes the pictures, a thirtieth of a second apart, and sound.wav
#   tools/film.sh build/shots/temple/film fight.mp4      joins them
set -euo pipefail
folder="$1" out="$2"
sound=()
[ -f "$folder/sound.wav" ] && sound=(-i "$folder/sound.wav" -c:a aac -b:a 160k -shortest)
ffmpeg -loglevel error -y -framerate 30 -i "$folder/%04d.png" "${sound[@]}" -c:v libx264 -preset slow -crf 20 -pix_fmt yuv420p -movflags +faststart "$out"
echo "$out"
