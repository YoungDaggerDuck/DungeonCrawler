# Writes the ten useful things for iron and steel into the game (aids.py draws them; decision 0286):
#
#   src/Game.Client/Art/ItemArt.Aids.g.cs      rows of letters, sixteen pixels each way, one after the other as Items.Aids.cs has them; and after them what is seen in the hand and on a line
#
#   python3 -W ignore tools/mockups/export_aids.py
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(HERE)); sys.dont_write_bytecode = True; sys.path.insert(0, HERE)
from aids import PARTS, THINGS  # noqa: E402

name = lambda n: "".join(w.capitalize() for w in n.split("-"))
out = ["// Ten useful things for iron and steel, as they lie in the bag, and what of them is seen in the hand and on a line (decision 0286). Written by tools/mockups/export_aids.py from aids.py. Never edited by hand.", "", "#nullable enable", "", "using Engine.Graphics;", "using Game.Content;", "",
       "namespace Game.Art;", "", "public static partial class ItemArt", "{",
       "    // One of them by its number, as they stand in Items.Aids.cs; null for what is none.", "    static PixelCanvas? Aid(ushort item) => !Items.IsAid(item) ? null : (item - Items.Spyglass) switch", "    {"]
out += [f"        {k} => {name(n)}()," for k, n in enumerate(THINGS)] + ["        _ => null,", "    };", ""]
for n, (rows, tones) in (THINGS | PARTS).items():
    rows = rows.split("\n"); assert len({len(r) for r in rows}) == 1 and (n in PARTS or len(rows) == 16), (n, [len(r) for r in rows])
    pal = ", ".join("{ '%s', \"#%s\" }" % (t[0], t[1:]) for t in tones.split())
    out += [f"    {'internal ' if n in PARTS else ''}static PixelCanvas {name(n)}() => Sprites.Sprite(", "    ["] + [f'        "{r}",' for r in rows] + ["    ], new Pal { " + pal + " });", ""]
out[-1] = "}"
with open(os.path.join(ROOT, "src/Game.Client/Art/ItemArt.Aids.g.cs"), "w", encoding="utf-8") as f: f.write("\n".join(out) + "\n")
print(len(THINGS), "written, and", len(PARTS), "parts")
