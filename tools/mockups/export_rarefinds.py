# Writes what only one kind of creature leaves into the game (rarefinds.py draws it; decision 0284):
#
#   src/Game.Client/Art/ItemArt.Rares.g.cs      rows of letters, sixteen pixels each way, one after the other as Items.Rares.cs has them; and after them what is seen in the air and in the hand
#
#   python3 -W ignore tools/mockups/export_rarefinds.py
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(HERE)); sys.dont_write_bytecode = True; sys.path.insert(0, HERE)
from rarefinds import PARTS, THINGS  # noqa: E402

HELD = ("glued-vase", "brutes-maul", "powder-pick", "goblin-oar", "captains-foil", "fang-dagger", "boarding-axe", "gravediggers-spade", "ice-hatchet", "anchor-and-chain")     # of the things themselves, those that are seen in the hand, or otherwise or in the air as they are
name = lambda n: "".join(w.capitalize() for w in n.split("-"))
out = ["// What only one kind of creature leaves, as it lies in the bag, and what of it is seen in the air and in the hand (decision 0284). Written by tools/mockups/export_rarefinds.py from rarefinds.py. Never edited by hand.", "", "#nullable enable", "", "using Engine.Graphics;", "using Game.Content;", "",
       "namespace Game.Art;", "", "public static partial class ItemArt", "{",
       "    // One of them by its number, as they stand in Items.Rares.cs; null for what is none.", "    static PixelCanvas? Rare(ushort item) => !Items.IsRare(item) ? null : (item - Items.SlimeSoles) switch", "    {"]
out += [f"        {k} => {name(n)}()," for k, n in enumerate(THINGS)] + ["        _ => null,", "    };", ""]
for n, (rows, tones) in (THINGS | PARTS).items():
    rows = rows.split("\n"); assert len({len(r) for r in rows}) == 1 and (n in PARTS or len(rows) == 16), (n, [len(r) for r in rows]); told = dict((t[0], t[1:]) for t in tones.split())
    # (A flask is of whatever is in it: three tones are asked for.)
    asks = {"x": "dark", "y": "mid", "z": "light"} if n == "flask" else {}
    pal = ", ".join("{ '%s', %s }" % (c, asks[c] if c in asks else f'"#{t}"') for c, t in told.items())
    out += [f"    {'internal ' if n in PARTS or n in HELD else ''}static PixelCanvas {name(n)}({', '.join('string ' + v for v in asks.values())}) => Sprites.Sprite(", "    ["] + [f'        "{r}",' for r in rows] + ["    ], new Pal { " + pal + " });", ""]
out[-1] = "}"
with open(os.path.join(ROOT, "src/Game.Client/Art/ItemArt.Rares.g.cs"), "w", encoding="utf-8") as f: f.write("\n".join(out) + "\n")
print(len(THINGS), "written, and", len(PARTS), "parts")
