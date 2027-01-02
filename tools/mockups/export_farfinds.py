# Writes what the far lands' chests alone hold into the game (farfinds.py draws it; decision 0283):
#
#   src/Game.Client/Art/ItemArt.FarFinds.g.cs      rows of letters, sixteen pixels each way, an arrow twelve; one after the other as Items.FarFinds.cs has them
#
#   python3 -W ignore tools/mockups/export_farfinds.py
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(HERE)); sys.dont_write_bytecode = True; sys.path.insert(0, HERE)
from farfinds import PARTS, THINGS  # noqa: E402

name = lambda n: "".join(w.capitalize() for w in n.split("-"))
out = ["// What the far lands' chests alone hold, as it lies in the bag (decision 0283). Written by tools/mockups/export_farfinds.py from farfinds.py. Never edited by hand.", "", "#nullable enable", "", "using Engine.Graphics;", "using Game.Content;", "", "namespace Game.Art;", "", "public static partial class ItemArt", "{",
       "    // One of them by its number, as they stand in Items.FarFinds.cs; null for what is none.", "    static PixelCanvas? FarFinds(ushort item) => !Items.IsFarFind(item) ? null : (item - Items.SnowSling) switch", "    {"]
out += [f"        {k} => {name(n)}()," for k, n in enumerate(THINGS)] + ["        _ => null,", "    };", ""]
for n, (rows, tones) in (THINGS | PARTS).items():
    rows = rows.split("\n"); assert len({len(r) for r in rows}) == 1 and (n in PARTS or len(rows) in (12, 16)), (n, [len(r) for r in rows])
    out += [f"    {'internal ' if n in PARTS or n in ('discus', 'bog-club', 'hand-cannon') else ''}static PixelCanvas {name(n)}() => Sprites.Sprite(", "    ["] + [f'        "{r}",' for r in rows] + ["    ], new Pal { " + ", ".join("{ '%s', \"#%s\" }" % (t[0], t[1:]) for t in tones.split()) + " });", ""]
out[-1] = "}"
with open(os.path.join(ROOT, "src/Game.Client/Art/ItemArt.FarFinds.g.cs"), "w", encoding="utf-8") as f: f.write("\n".join(out) + "\n")
print(len(THINGS), "written")
