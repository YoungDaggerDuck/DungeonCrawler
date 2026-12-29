#!/usr/bin/env python3
"""
Somebody who lives by himself in the small places (step 7 of the plan): made as the little folk of the tavern are (little_folk.py), from rounds and cut to pixels, so that he is the same from every side.

    python3 -W ignore tools/mockups/hermit.py out.png
"""

import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import little_folk as L  # noqa: E402
from little_folk import BOOT, One, ROSY, SKIN, WOOD, beard, boots, cuff, folds, ramp, skull  # noqa: E402

GREENED = ramp("4e5a4a 6a7a5c 8e9c78 b4bc98 d8dcbe f0f0da fbfbee")
CAP = ramp("341a2c 56253a 82343f b04a46 d06e54 eca076 ffd4a8")
ROBE = ramp("2e2c3a 40404e 565a62 727a78 929c90 b6bea8 dadcc4")


def hermit(way="front", pose=None):
    """Old Mads under the glowcaps: a mushroom for a hat, with a snail on it, a beard gone green at its ends, and a light in a jar."""
    o = One(way, (0, 1.9, 18.0), pose=pose, size=0.84, big=0.98, nod=-12); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 3.2, 1.9, "boot", (2.8, 4.0, 2.2), "robe", 5.0, 2.8)
    s.group(b, 2.4); s.turned((0, 0, 0), [(1.8, 7.8), (3.6, 7.6), (8.0, 6.6), (12.2, 5.6), (14.8, 3.6)], "robe", tex=folds(7, 1.0, 11), tone=0.2)
    o.sleeve(-1, (-4.6, -0.4, 13.2, 2.7), (-8.4, 0.8, 10.0, 2.9), (-6.4, 5.2, 8.0, 2.4), "robe", tex=cuff()); o.sleeve(1, (4.6, -0.4, 13.2, 2.7), (8.8, 1.2, 11.0, 2.9), (8.2, 5.4, 11.2, 2.4), "robe", tex=cuff())
    s.group(b, 0.8); s.at(o.wrist(-1)).egg((-6.0, 6.4, 7.0), (2.2, 2.0, 2.1), "skin", tone=0.4).at(o.wrist(1)).egg((8.2, 6.6, 11.8), (2.2, 2.0, 2.1), "skin", tone=0.4)
    f = o.grip(1); s.group(f, 0.3); s.limb((8.4, 7.8, 12.4, 0.5), (8.4, 8.0, 10.6, 0.5), "wood", tone=0.8); s.turned((8.4, 8.2, 0), [(3.4, 2.4), (4.4, 3.1), (8.4, 3.1), (9.6, 2.3)], "glass", tone=1.0); s.turned((8.4, 8.2, 0), [(9.4, 2.6), (10.6, 2.4)], "wood", tone=0.8)
    s.group(f, 0.2); s.egg((8.4, 10.6, 6.6), (2.0, 1.2, 1.5), "light", tone=1.6)
    skull(s, h_, (6.6, 6.2, 5.8), (2.4, 2.2, 1.9), -1.6, 1.1)
    beard(s, n_, ((-5.2, -7.6, 1.8), (-3.2, -11.6, 2.0), (-0.9, -14.0, 2.1), (1.3, -13.2, 2.1), (3.4, -10.8, 2.0), (5.2, -7.2, 1.8)), root=4.2, belly=7.6, tip=0.5, tone=0.35)
    s.group(h_, 0.7); [s.bent((x * 0.6, 8.0, -3.2, 1.5), (x * 4.0, 7.8, -3.8, 1.6), (x * 7.8, 5.4, -5.6, 0.5), "hair", tone=0.9) for x in (-1, 1)]
    s.group(h_, 1.2); s.disc((0, -0.8, 2.8), 11.6, 1.1, "cap", hang=2.6, pitch=-10, tone=0.1).egg((0, -1.2, 4.6), (9.6, 9.0, 6.2), "cap", tone=0.3)
    s.group(h_, 0.2); [s.egg((x, y, z), (r, r, r * 0.6), "pale", tone=0.9) for x, y, z, r in ((-4.6, 4.6, 8.0, 1.7), (2.4, 5.8, 8.2, 1.4), (6.6, 2.0, 7.4, 1.5), (-1.0, 0.6, 10.6, 1.7), (-8.4, 0.6, 5.6, 1.4), (5.0, -4.6, 8.6, 1.6), (-4.0, -5.6, 8.6, 1.5))]
    s.group(h_, 0.4); s.egg((3.4, -0.6, 11.8), (2.3, 2.0, 2.1), "shell", tone=0.7, tex=lambda p, n, a: np.where(np.mod(np.hypot(p[:, 0] - 3.4, p[:, 2] - 11.8) * 1.1, 1) < 0.4, -0.7, 0.3)).bent((1.6, -0.2, 10.6, 0.8), (-0.4, 0.2, 10.8, 0.8), (-1.2, 0.4, 12.6, 0.5), "snail", tone=0.8)
    o.eyes("shine", 2.8, 0.0, iris="#3a5a4a", painted=0, near=7.0); [o.spot("blush", x * 4.8, -2.4, "#ee7e6c") for x in (-1, 1)]
    return o, dict(face=ROSY, skin=SKIN, hair=GREENED, robe=ROBE, boot=BOOT, wood=WOOD, cap=CAP, pale=ramp("a08a78 c8b490 e6d6b0 f6ecca fdf8e0 fffcf0 ffffff"), glass=ramp("2c5a64 3c7a80 5aa0a0 86c8bc b8e8d4 e0fbea ffffff"), light=ramp("4ac8c0 7ae4d2 a8f6e0 d0fff0 eafff8 ffffff ffffff"), shell=ramp("6a3a30 8c5440 b0765a d09c78 e8c29c f6e0c0 fff6e6"), snail=ramp("6a6058 8a7e70 aa9c88 c8bca4 e2d8c0 f2ecda fffaf0"))


L.PEOPLE["hermit"] = hermit

if __name__ == "__main__":
    cells = []
    for n in ("hermit", "knud", "explorer"):
        for way in ("front", "side", "back"): o, dress = L.PEOPLE[n](way); cells.append(o.draw(dress))
    L.show(cells, sys.argv[1], int(sys.argv[2]) if len(sys.argv) > 2 else 12, across=9)
