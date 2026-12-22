# Writes the items drawn in look_items.py into the game (decision 0115), as rows of letters in
# src/Game.Client/Art/ItemArt.g.cs. Run from the repository's root: python3 -I tools/mockups/export_items.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
from look_items import BENCH, CAP, goods, sprite

# The mushroom is the meadow's own, so it keeps the colours it has there (Palette.Mushroom).
TAN = dict(zip("67890z", ramp("#554621", "#81682f", "#a6853e", "#cdab54", "#e7d6af", "#f6ecd0")))
LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"

out = ["// Written by tools/mockups/export_items.py from the items drawn in tools/mockups/look_items.py. Never edited by hand.",
       "// ItemArt.cs is the hub.", "", "using Engine.Graphics;", "", "namespace Game.Art;", "", "public static partial class ItemArt", "{"]
pictures = dict(goods())
pictures["mushroom"] = sprite(CAP, TAN)
pictures["workbench"] = sprite(BENCH, {"m": hexc("#744434")})
for name, s in pictures.items():
    seen, rows = {}, []
    for y in range(s.rgb.shape[0]):
        row = ""
        for x in range(s.rgb.shape[1]):
            if not s.on[y, x]: row += "."; continue
            c = "#%02x%02x%02x" % tuple(int(round(v)) for v in s.rgb[y, x])
            if c not in seen: seen[c] = LETTERS[len(seen)]
            row += seen[c]
        rows.append(row)
    method = "".join(w.capitalize() for w in name.split())
    out += [f"    internal static PixelCanvas {method}() => Sprites.Sprite(", "    ["] + [f'        "{r}",' for r in rows]
    out += ["    ], new Pal { " + ", ".join("{ '%s', \"%s\" }" % (ch, c) for c, ch in seen.items()) + " });", ""]
out[-1] = "}"
open("src/Game.Client/Art/ItemArt.g.cs", "w").write("\n".join(out) + "\n")
