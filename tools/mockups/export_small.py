# Writes the small things that have slots of their own beside the bag into the game (smallthings.py draws them; decision 0250):
#
#   src/Game.Client/Art/ItemArt.Small.g.cs      rows of letters, coins nine pixels each way, the arrow twelve
#
#   python3 -I tools/mockups/export_small.py

import importlib.util
import os

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(HERE)); LETTERS = "abcdefghijklmnopqrstuvwxyz"
spec = importlib.util.spec_from_file_location("smallthings", os.path.join(HERE, "smallthings.py")); small = importlib.util.module_from_spec(spec); spec.loader.exec_module(small)

ITEMS = [("CopperCoin", small.coin("copper"), 9), ("SilverCoin", small.coin("silver"), 9), ("GoldCoin", small.coin("gold"), 9), ("Arrow", small.arrow(), 12), ("TinyCopper", small.tiny("copper"), 5), ("TinySilver", small.tiny("silver"), 5), ("TinyGold", small.tiny("gold"), 5)]

out = ["// Coins of three kinds and the arrow, as they lie in their slots and on the ground (decision 0250). Written by tools/mockups/export_small.py from smallthings.py. Never edited by hand.", "", "using Engine.Graphics;", "", "namespace Game.Art;", "", "public static partial class ItemArt", "{"]
for name, im, side in ITEMS:
    letters = {}; rows = []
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
with open(os.path.join(ROOT, "src/Game.Client/Art/ItemArt.Small.g.cs"), "w", encoding="utf-8") as f: f.write("\n".join(out) + "\n")
print(len(ITEMS), "written")
