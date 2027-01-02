# Writes what the enemies leave into the game (foes/spoils.py draws it; decision 0256):
#
#   src/Game.Client/Art/ItemArt.Spoils.g.cs      rows of letters, sixteen pixels each way, an arrow twelve
#
#   python3 -I tools/mockups/export_spoils.py

import importlib.util
import os

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(HERE)); LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
spec = importlib.util.spec_from_file_location("spoils", os.path.join(HERE, "foes", "spoils.py")); spoils = importlib.util.module_from_spec(spec); spec.loader.exec_module(spoils)
out = ["// What the enemies leave, as it lies in the bag (decision 0256). Written by tools/mockups/export_spoils.py from foes/spoils.py. Never edited by hand.", "", "using Engine.Graphics;", "", "namespace Game.Art;", "", "public static partial class ItemArt", "{"]
for name in spoils.SPOILS:
    im = spoils.painted(name); side = 12 if len(spoils.SPOILS[name][0]) == 12 else 16; letters = {}; rows = []
    for r in range(side):
        row = ""
        for c in range(side):
            tone = im.get((r, c))
            if tone is None: row += "."; continue
            if tone not in letters: letters[tone] = LETTERS[len(letters)]
            row += letters[tone]
        rows.append(row)
    out += [f"    internal static PixelCanvas {name}() => Sprites.Sprite(", "    ["] + [f'        "{row}",' for row in rows] + ["    ], new Pal { " + ", ".join("{ '%s', \"%s\" }" % (l, t) for t, l in letters.items()) + " });", ""]
out[-1] = "}"
with open(os.path.join(ROOT, "src/Game.Client/Art/ItemArt.Spoils.g.cs"), "w", encoding="utf-8") as f: f.write("\n".join(out) + "\n")
print(len(spoils.SPOILS), "written")
