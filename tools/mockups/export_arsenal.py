# Writes the arms for every way of fighting into the game (arsenal.py draws them; decision 0285):
#
#   src/Game.Client/Art/ItemArt.Arsenal.g.cs      rows of letters, sixteen pixels each way (an arrow twelve), one after the other as Items.Arsenal.cs has them; and after them what is seen in the air and in the hand
#
#   python3 -W ignore tools/mockups/export_arsenal.py
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(HERE)); sys.dont_write_bytecode = True; sys.path.insert(0, HERE)
from arsenal import PARTS, THINGS  # noqa: E402

HELD = ("walking-stick", "sling-staff", "blunderbuss", "long-gun", "opal-staff")     # of the things themselves, those that are seen in the hand as they are in the bag
name = lambda n: "".join(w.capitalize() for w in n.split("-"))
out = ["// Arms for every way of fighting, as they lie in the bag, and what of them is seen in the air and in the hand (decision 0285). Written by tools/mockups/export_arsenal.py from arsenal.py. Never edited by hand.", "", "#nullable enable", "", "using Engine.Graphics;", "using Game.Content;", "",
       "namespace Game.Art;", "", "public static partial class ItemArt", "{",
       "    // One of them by its number, as they stand in Items.Arsenal.cs; null for what is none.", "    static PixelCanvas? Arsenal(ushort item) => !Items.IsArsenal(item) ? null : (item - Items.FireflyTwig) switch", "    {"]
out += [f"        {k} => {name(n)}()," for k, n in enumerate(THINGS)] + ["        _ => null,", "    };", ""]
for n, (rows, tones) in (THINGS | PARTS).items():
    rows = rows.split("\n"); assert len({len(r) for r in rows}) == 1 and (n in PARTS or len(rows) in (12, 16)), (n, [len(r) for r in rows])
    pal = ", ".join("{ '%s', \"#%s\" }" % (t[0], t[1:]) for t in tones.split())
    out += [f"    {'internal ' if n in PARTS or n in HELD else ''}static PixelCanvas {name(n)}() => Sprites.Sprite(", "    ["] + [f'        "{r}",' for r in rows] + ["    ], new Pal { " + pal + " });", ""]
out[-1] = "}"
with open(os.path.join(ROOT, "src/Game.Client/Art/ItemArt.Arsenal.g.cs"), "w", encoding="utf-8") as f: f.write("\n".join(out) + "\n")
print(len(THINGS), "written, and", len(PARTS), "parts")
