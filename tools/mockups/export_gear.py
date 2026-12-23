# Writes what is worn on the explorer into the game (decision 0138), from gear.py, which the owner approved on 23 December 2026 ("New armor way better than old! Fix old in a better style like the new one!", "This is so fucking good!"):
#
#   src/Game.Client/Art/WornDrawings.g.cs     a head to a hat, a body with its arms to a robe, tones to what is on the legs: FigureLook.cs puts them on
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


def rows(r, deep="        "): return "\n".join([deep + "["] + [f'{deep}    "{q}",' for q in r] + [deep + "]"])


def head(name, piece, note):
    x, y, sides, colours = piece; order = [sides[k] for k in ("front", "side", "back")]; order = [q[2] if isinstance(q, tuple) else q for q in order]; (f, s, b), t = lettered(order, colours)
    return [f"    /// <summary>{note}</summary>", f"    public static readonly WornHead {name} = new({x}, {y},", rows(f) + ",", rows(s) + ",", rows(b) + ",", f'        "{t}");', ""]


def body(name, piece, note):
    sides, arms, colours = piece; order = [sides[k] for k in ("front", "side", "back")]; r, t = lettered([q[2] for q in order], colours); at = ", ".join(f"({q[0]}, {q[1]})" for q in order); arm = {c: colours[c] for c in "utTVyYsS" if c in colours}
    return [f"    /// <summary>{note}</summary>", f"    public static readonly WornBody {name} = new([{at}],"] + [rows(q) + "," for q in r] + ["        [" + ", ".join(f'"{a}"' for a in arms) + "],", f'        "{t}", "{" ".join(k + tone(v) for k, v in arm.items())}");', ""]


def legs(name, colours, note): return [f"    /// <summary>{note}</summary>", f'    public static readonly WornLegs {name} = new("{" ".join(k + tone(v) for k, v in colours.items())}");', ""]


out = [HEAD + "// FigureLook.cs puts a figure together from them.", "", "namespace Game.Art;", "", "static class WornDrawings", "{"]
out += head("BlossomHat", W.HAT, "The Blossom hat: straw, a ribbon, a blossom.") + head("MossHood", W.HOOD, "The moss hood, and a sprout on it.") + head("GlowcapCrown", W.crown(), "The crown of glowcaps, on the explorer's own hair.")
out += body("BlossomRobe", W.ROBE, "The Blossom robe: rose silk, fleece, a sash.") + body("MossTunic", W.JERKIN, "The moss tunic.")
out += legs("BlossomSandals", W.SANDALS, "The Blossom sandals, and the skirt over them.") + legs("MossLeggings", W.BOOTS, "The moss leggings and their boots.")
out[-1] = "}"
open("src/Game.Client/Art/WornDrawings.g.cs", "w", newline="\n").write("\n".join(out) + "\n")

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
print("worn and items written")

if len(sys.argv) > 1:
    from PIL import Image
    w = 18 * len(ITEMS) + 2; im = np.full((40, w, 3), 40.0); im[20:] = (120, 160, 90)
    for k, (_, (picture, colours)) in enumerate(ITEMS):
        for j, r in enumerate(picture):
            for i, c in enumerate(r):
                if c != ".": im[2 + j, 2 + 18 * k + i] = colours[c]; im[22 + j, 2 + 18 * k + i] = colours[c]
    Image.fromarray(im.astype(np.uint8)).resize((w * 8, 320), 0).save(sys.argv[1])
