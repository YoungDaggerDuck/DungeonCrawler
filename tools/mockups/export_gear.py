# Writes the items the Blushgrove gives into the game (decision 0138) from gear.py, which the owner approved on 23 December 2026 ("New armor way better than old! Fix old in a better style like the new one!"). How they are worn is export_figure.py's (0144).
#
#   src/Game.Client/Art/ItemArt.Grove.g.cs    the items the Blushgrove gives
#
# Run from the repository's root: python3 -I tools/mockups/export_gear.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import gear as W  # noqa: E402
import numpy as np  # noqa: E402
from kit import ramp  # noqa: E402

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"
HEAD = "// Written by tools/mockups/export_gear.py from what is worn in tools/mockups/gear.py. Never edited by hand.\n"
tone = lambda c: "%02x%02x%02x" % tuple(int(round(float(v))) for v in c)


def lettered(sides, colours):
    """The rows of a few pictures with letters of their own, and what each stands for."""
    seen = {}
    def of(ch):
        if ch == ".": return "."
        if ch not in seen: seen[ch] = LETTERS[len(seen)]
        return seen[ch]
    out = [["".join(of(c) for c in r) for r in rows] for rows in sides]; return out, " ".join(l + tone(colours[c]) for c, l in seen.items())


# A sprig of young tea, two leaves and a bud, and a smaller one beside it.
TEA = (["................",
        "..........55....",
        ".........554....",
        "...44....543....",
        "..4554...43.44..",
        "..45543..424554.",
        "..344432.324543.",
        "...344322244433.",
        "....23322243322.",
        ".....222212221..",
        "......1221111...",
        ".......121......",
        "......112.......",
        ".....112........",
        ".....11.........",
        "................"], dict(zip("12345", ramp("#3f6d34", "#5b8a3c", "#86b44a", "#b6d662", "#e2f299"))))
ITEMS = [("TeaLeaves", TEA)] + [(n, W.ITEMS[k]) for n, k in (("TeaFlask", "Flask of tea"), ("BlossomHat", "Blossom hat"), ("BlossomRobe", "Blossom robe"), ("BlossomSandals", "Blossom sandals"), ("KoiPearl", "Koi pearl"), ("CherryHeart", "Heart of the old cherry"))]
out = [HEAD + "// ItemArt.cs is the hub.", "", "using Engine.Graphics;", "", "namespace Game.Art;", "", "public static partial class ItemArt", "{"]
for name, (picture, colours) in ITEMS:
    (r,), t = lettered([picture], colours); out += [f"    internal static PixelCanvas {name}() => Sprites.Sprite(", "    ["] + [f'        "{q}",' for q in r] + ["    ], new Pal { " + ", ".join("{ '%s', \"#%s\" }" % (q[0], q[1:]) for q in t.split(" ")) + " });", ""]
out[-1] = "}"
open("src/Game.Client/Art/ItemArt.Grove.g.cs", "w", newline="\n").write("\n".join(out) + "\n")
print("items written")

if len(sys.argv) > 1:
    from PIL import Image
    w = 18 * len(ITEMS) + 2; im = np.full((40, w, 3), 40.0); im[20:] = (120, 160, 90)
    for k, (_, (picture, colours)) in enumerate(ITEMS):
        for j, r in enumerate(picture):
            for i, c in enumerate(r):
                if c != ".": im[2 + j, 2 + 18 * k + i] = colours[c]; im[22 + j, 2 + 18 * k + i] = colours[c]
    Image.fromarray(im.astype(np.uint8)).resize((w * 8, 320), 0).save(sys.argv[1])
