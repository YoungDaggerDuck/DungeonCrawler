#!/usr/bin/env bash
# Joins a film's pictures and its sound (tests/Support/Film.cs) into one file that a phone plays. It needs ffmpeg, which nothing else here does.
#
#   SANDBOX_FILM=1 tools/check.sh TempleFilmTests        makes the pictures, a thirtieth of a second apart, and sound.wav
#   tools/film.sh build/shots/temple/film fight.mp4      joins them
#
# With SANDBOX_FPS=60 for both of them it has sixty pictures a second, as the game has.
#
# A film in scenes is a folder of folders: each scene dissolves into the next over half a second, in the order of their names.
set -euo pipefail
folder="$1" out="$2" over=0.5 rate="${SANDBOX_FPS:-30}"
code=(-c:v libx264 -preset medium -crf 20 -pix_fmt yuv420p -movflags +faststart)
if [ -f "$folder/0000.png" ]; then
    sound=()
    [ -f "$folder/sound.wav" ] && sound=(-i "$folder/sound.wav" -c:a aac -b:a 160k -shortest)
    ffmpeg -loglevel error -y -framerate "$rate" -i "$folder/%04d.png" "${sound[@]}" "${code[@]}" "$out"
    echo "$out"
    exit
fi
inputs=() graph="" at=0 n=0
for scene in "$folder"/*/; do
    [ -f "$scene/0000.png" ] || continue
    long=$(find "$scene" -name '[0-9][0-9][0-9][0-9].png' | wc -l | awk -v rate="$rate" '{ printf "%.4f", $1 / rate }')
    inputs+=(-framerate "$rate" -i "$scene/%04d.png" -i "$scene/sound.wav")
    graph+="[$((2 * n)):v]settb=1/$rate,format=yuv420p[p$n];[$((2 * n + 1)):a]apad,atrim=0:$long,asetpts=PTS-STARTPTS[s$n];"
    if [ $n -eq 0 ]; then
        graph+="[p0]null[v0];[s0]anull[a0];"
        at=$long
    else
        begins=$(awk "BEGIN { printf \"%.4f\", $at - $over }")
        graph+="[v$((n - 1))][p$n]xfade=transition=fade:duration=$over:offset=$begins[v$n];[a$((n - 1))][s$n]acrossfade=d=$over:c1=tri:c2=tri[a$n];"
        at=$(awk "BEGIN { printf \"%.4f\", $begins + $long }")
    fi
    n=$((n + 1))
done
last=$((n - 1)) ends=$(awk "BEGIN { printf \"%.4f\", $at - 1.6 }")
graph+="[v$last]fade=t=out:st=$ends:d=1.6[v];[a$last]afade=t=out:st=$ends:d=1.6,volume=1.5[a]"
ffmpeg -loglevel error -y "${inputs[@]}" -filter_complex "$graph" -map "[v]" -map "[a]" "${code[@]}" -c:a aac -b:a 160k "$out"
echo "$out, $n scenes, $at s"
