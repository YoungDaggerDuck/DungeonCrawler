# Writes what the far lands give into the game (harvest.py draws it; decision 0282):
#
#   src/Game.Client/Art/ItemArt.Harvest.g.cs      rows of letters, sixteen pixels each way, an arrow twelve; one after the other as Items.Harvest.cs has them
#
#   python3 -W ignore tools/mockups/export_harvest.py
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(HERE)); sys.dont_write_bytecode = True; sys.path.insert(0, HERE)
from harvest import THINGS  # noqa: E402

name = lambda n: "".join(w.capitalize() for w in n.split("-"))
out = ["// What the far lands give, as it lies in the bag (decision 0282). Written by tools/mockups/export_harvest.py from harvest.py. Never edited by hand.", "", "#nullable enable", "", "using Engine.Graphics;", "using Game.Content;", "", "namespace Game.Art;", "", "public static partial class ItemArt", "{",
       "    // One of them by its number, as they stand in Items.Harvest.cs; null for what is none.", "    static PixelCanvas? Harvest(ushort item) => !Items.IsHarvest(item) ? null : (item - Items.Snowball) switch", "    {"]
out += [f"        {k} => {name(n)}()," for k, n in enumerate(THINGS)] + ["        _ => null,", "    };", ""]
for n, (rows, tones) in THINGS.items():
    rows = rows.split("\n"); assert len({len(r) for r in rows}) == 1 and len(rows) in (12, 16), n
    out += [f"    static PixelCanvas {name(n)}() => Sprites.Sprite(", "    ["] + [f'        "{r}",' for r in rows] + ["    ], new Pal { " + ", ".join("{ '%s', \"#%s\" }" % (t[0], t[1:]) for t in tones.split()) + " });", ""]
out[-1] = "}"
with open(os.path.join(ROOT, "src/Game.Client/Art/ItemArt.Harvest.g.cs"), "w", encoding="utf-8") as f: f.write("\n".join(out) + "\n")
print(len(THINGS), "written")
