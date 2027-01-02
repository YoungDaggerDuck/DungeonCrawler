#!/usr/bin/env python3
"""
Writes out the swords as they are in the hand (decision 0244; tools/mockups/swordart/hand.py: each a relief that the light falls on as it is turned), and those there is only one of as they lie in the bag (bag.py), into
src/Game.Client/Art/SwordDrawings.g.cs. SwordPicture.cs paints the first, SwordArt.cs says which is which. (The designs the owner chose from are swordart/s01.py to s12.py, common.py and living.py.)

    PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/export_swordart.py
"""

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(HERE, "swordart")]
import numpy as np  # noqa: E402
from export_temple import drawing  # noqa: E402
from kit import Sheet  # noqa: E402
import bag, hand  # noqa: E402,E401
from lattice import rgb  # noqa: E402

ART = os.path.join(os.path.dirname(os.path.dirname(HERE)), "src", "Game.Client", "Art"); LEAST = 41.0
# In the order of SwordArt.cs: those anybody can make, those there is only one of, and two nets (decision 0270).
EACH = ("wood", "stone", "copper", "bronze", "iron", "steel", "tooth", "quill", "gulper", "lamp", "ember", "geode", "star", "tide", "petal", "honey", "rail", "bone", "net", "silknet")


def lighter(c):
    """Nothing near black: in the bag it lies on a dark well."""
    v = np.array(rgb(c), float); light = float(v @ np.array([0.299, 0.587, 0.114])); return np.clip(np.round(v * (LEAST / max(light, 1.0) if light < LEAST else 1)), 0, 255).astype(int)


def in_the_bag(art):
    """One as a sheet, its foot the middle of it. Eighteen pixels square and no more, or it lies over the edge of its slot: what of its rim would stand out past them is left off."""
    pad = 3; a = Sheet(art.w + 2 * pad, art.h + 2 * pad, 12, 12); high = [y for _, y in art.px]; down = 1 if min(high) < 0 and max(high) < 17 else 0
    for (x, y), c in [*art.rims.items(), *((at, c) for at, (c, _) in art.px.items())]:
        if 0 <= x < 18 and 0 <= y + down < 18: a.on[y + down + pad, x + pad] = True; a.rgb[y + down + pad, x + pad] = lighter(c)
    return a


def relief(name, frame):
    long, back, side, ramps, faces, rows = hand.written(hand.made(name, frame)); own = name.capitalize() + str(frame)
    return own, ["    public static readonly SwordRelief %s = new(%.2f, %d, %d, [%s]," % (own, long, back, side, ", ".join('"%s"' % r for r in ramps)), '        "%s",' % faces, "        ["] + ['            "%s",' % r for r in rows] + ["        ]);", ""]


if __name__ == "__main__":
    text = ["// Written by tools/mockups/export_swordart.py from tools/mockups/swordart (hand.py, bag.py). Never edited by hand: change those and run it again. SwordPicture.cs paints those for the hand, SwordArt.cs says which is which.", "", "namespace Game.Art;", "", "static class SwordDrawings", "{"]
    lines = []
    for name in EACH:
        own = []
        for frame in range(len(hand.FRAMES.get(name, (0,)))): n, t = relief(name, frame); own.append(n); text += t
        lines.append("        [%s]," % ", ".join(own))
    text += ["    /// <summary>Those anybody can make, of wood, stone, copper, bronze, iron and steel, and those there is only one of: each in as many pictures as it takes to be alive.</summary>", "    public static SwordRelief[][] Reliefs =>", "    ["] + lines + ["    ];", ""]
    for k, (n, f) in enumerate(bag.ALL): text += drawing("Held%d" % k, in_the_bag(f()), note="As the bag shows them, eighteen pixels square." if k == 0 else "")
    text += ["    public static Drawing[] Held => [%s];" % ", ".join("Held%d" % k for k in range(len(bag.ALL))), "}"]
    open(os.path.join(ART, "SwordDrawings.g.cs"), "w", newline="\n").write("\n".join(text) + "\n"); print(len(text), "lines,", sum(len(q) for q in text), "letters")
