#!/usr/bin/env python3
"""
Writes out the five things that shoot which there is only one of (decision 0247): as they are in the hand (shooterart/designs.py, each a relief that the light falls on as it is turned), as they lie in the bag (shooterart/bag.py), and the cranes of paper as they fly (flying.py), into
src/Game.Client/Art/ShooterDrawings.g.cs. SwordPicture.cs paints the first, ShooterArt.cs says which is which, ShooterPictures.cs has what flies.

    PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/export_shooters.py
"""

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(HERE, "shooterart"), os.path.join(HERE, "swordart")]
import numpy as np  # noqa: E402
from export_temple import drawing  # noqa: E402
from kit import Sheet  # noqa: E402
import designs, flying, hand  # noqa: E402,E401
from importlib import util  # noqa: E402

# (Its own bag.py, not the swords'.)
spec = util.spec_from_file_location("shooters_bag", os.path.join(HERE, "shooterart", "bag.py")); bag = util.module_from_spec(spec); spec.loader.exec_module(bag)
OUT = os.path.join(os.path.dirname(os.path.dirname(HERE)), "src", "Game.Client", "Art", "ShooterDrawings.g.cs"); LEAST = 41.0


def lighter(c):
    """Nothing near black: in the bag it lies on a dark well."""
    v = np.array(c, float); light = float(v @ np.array([0.299, 0.587, 0.114])); return np.clip(np.round(v * (LEAST / max(light, 1.0) if light < LEAST else 1)), 0, 255).astype(int)


def sheet_of(px, foot):
    a = Sheet(40, 40, *foot)
    for (x, y), c in px.items(): a.on[y, x] = True; a.rgb[y, x] = c
    return a


def relief(name, h, back):
    long, back_, side, ramps, faces, rows = hand.written(h, back)
    return ["    public static readonly SwordRelief %s = new(%.2f, %d, %d, [%s]," % (name, long, back_, side, ", ".join('"%s"' % r for r in ramps)), '        "%s",' % faces, "        ["] + ['            "%s",' % r for r in rows] + ["        ]);", ""]


if __name__ == "__main__":
    text = ["// Written by tools/mockups/export_shooters.py from tools/mockups/shooterart. Never edited by hand: change those and run it again. ShooterArt.cs says which is which, SwordPicture.cs paints the reliefs.", "", "namespace Game.Art;", "", "static class ShooterDrawings", "{"]
    for name, h, back in (("Crossbow", designs.blackbeak(), 11), ("CrossbowEmpty", designs.blackbeak(False), 11), ("Moth", designs.moonbow(), 8), ("Shell", designs.skimmer(), 15), ("Legs", designs.weaver(), 8)): text += relief(name, h, back)
    for k, (n, f) in enumerate(bag.ALL):
        px = {p: lighter(c) for p, c in f().items()}; text += drawing("Held%d" % k, sheet_of(px, (9, 9)), box=(0, 0, 18, 18), note="As the bag shows them, eighteen pixels square, in the order of the items." if k == 0 else "")
    text += ["    public static Drawing[] Held => [%s];" % ", ".join("Held%d" % k for k in range(len(bag.ALL))), ""]
    for k, (n, px) in enumerate(flying.CRANES):
        a = sheet_of(px, (flying.MIDDLE, flying.MIDDLE)); text += drawing("Crane%d" % k, a, a, note="A crane of lantern paper that flies to the right: its wings up, level and down, and as it dives. All of it shines." if k == 0 else "")
    text += ["    public static Drawing[] Cranes => [%s];" % ", ".join("Crane%d" % k for k in range(len(flying.CRANES))), "}"]
    open(OUT, "w", newline="\n").write("\n".join(text) + "\n"); print(len(text), "lines,", sum(len(q) for q in text), "letters")
