#!/usr/bin/env bash
# Paints the grass test stretch in every style of Look.GrassStyle in turn (decision 0088), for the owner to choose:
# build/shots/tiles/grass-<style>.png each, then the style the source names is put back.
set -euo pipefail
cd "$(dirname "$0")/.."
look=src/Game.Client/Art/Look.cs
chosen=$(grep -o 'GrassStyle = Terrain.TileStyle.[A-Za-z]*' "$look" | sed 's/.*\.//')
trap 'sed -i "s/GrassStyle = Terrain.TileStyle.[A-Za-z]*;/GrassStyle = Terrain.TileStyle.$chosen;/" "$look"' EXIT
for style in Tufts Motifs Weave; do
    sed -i "s/GrassStyle = Terrain.TileStyle.[A-Za-z]*;/GrassStyle = Terrain.TileStyle.$style;/" "$look"
    tools/check.sh --plain GrassIsPaintedInTheStyleChosen > /dev/null
done
echo "grass-styles: build/shots/tiles/grass-tufts.png, grass-motifs.png and grass-weave.png; $chosen is the game's"
