#!/usr/bin/env python3
"""
The Unkindness: thieves of the caves, little folk in hoods of black feathers with a beak of wood tied on before their faces (step 7 of the plan, their camps; brought forward from step 25). Made as the little folk of
the tavern are (little_folk.py), from rounds and cut to pixels, so that each is the same from every side. Four sorts: a thief with a knife, one with a crossbow, one twice as broad with a club, and a captain
with a hat, a sash and the key.

    python3 -W ignore tools/mockups/ravenfolk.py out.png [times]
"""

import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import little_folk as L  # noqa: E402
from little_folk import BOOT, BRASS, One, SKIN, WOOD, boots, cuff, folds, plumes, ramp  # noqa: E402
from sculpt import CUT, turn  # noqa: E402

FEATHER = ramp("1e1c2a 262638 30344c 3c4662 4e5e7c 6a809a a2bcc8")
CLOTH = dict(thief=ramp("2c1a2e 45283c 63384a 845054 a87064 cc9a80 ecccac"), bow=ramp("1c2a2c 29403c 3a5c4e 527c5e 749e70 a2c28c d8e4b8"), brute=ramp("2a1e1c 44302a 64483a 886650 ac8a6c ceb290 ecdcc0"), captain=ramp("3a1020 5c1628 881f2e b43434 d85a44 f09064 ffd0a0"))
BEAK = dict(thief=ramp("4a2c22 6e442c 96643a bc8a50 dcb474 f2d8a0 fff2d0"), bow=ramp("3e2e28 604a3a 86694e ac8e6a ceb48c e8d6b2 faf0da"), brute=ramp("2a2c38 40444f 5c616a 7e8488 a4aaaa ccd0cc f0f2ea"), captain=ramp("5a3410 885416 b87c20 e0a834 f8d05a ffea98 fffbdc"))
LEATHERS = ramp("241618 3c2622 5a3a2c 7c543a a0744e c49c70 e6cca0")
STEEL = ramp("2c3044 454c60 667084 8e9aaa b8c4cc dee8ea ffffff")


def rook(way="front", pose=None, sort="thief"):
    """One of them. sort: thief, bow, brute or captain."""
    wide = dict(thief=1.0, bow=0.98, brute=1.34, captain=1.08)[sort]; tall = dict(thief=0.0, bow=0.4, brute=2.0, captain=1.4)[sort]; size = dict(thief=0.84, bow=0.84, brute=1.0, captain=0.90)[sort]; w = wide
    o = One(way, (0, 3.0, 17.2 + tall), pose=pose, size=size, big=dict(brute=0.92).get(sort, 1.0), nod=-9); s, b, h_, n_ = o.s, o.body, o.head, o.neck; t = tall; o.glows = 0.10; v = 0.35 * o.wave(0, 1.0)
    boots(o, 3.0 * w, 1.6, "boot", (2.7 * w, 3.9, 2.1), "cloth", 5.6, 2.6 * w)
    # a coat to the knees, a belt, and what each has on it
    s.group(b, 2.2); s.turned((0, 0, 0), [(3.0, 7.0 * w), (4.4, 6.8 * w), (8.4, 5.9 * w), (12.6 + t, 5.4 * w), (15.0 + t, 3.2 * w)], "cloth", tex=folds(6, 1.0, 9), tone=0.1)
    s.group(b, 0.6); s.ring((0, 0.1, 8.2), 5.7 * w, 1.15, "leather", tone=0.4); s.egg((0, 6.4 * w, 8.2), (1.5, 0.8, 1.4), "brass", tone=1.1)
    # arms
    for x in (-1, 1): o.sleeve(x, (x * 4.6 * w, 0.0, 13.0 + t, 2.7 * w), (x * 7.8 * w, 2.2, 9.8 + t * 0.6, 2.7 * w), (x * 6.6 * w, 6.4, 8.8 + t * 0.6, 2.1 * w), "cloth", tex=cuff(), tone=0.1)
    s.group(b, 0.7); [s.at(o.wrist(x)).egg((x * 6.3 * w, 7.6, 8.6 + t * 0.6), (1.9 * w, 1.8, 1.8 * w), "leather", tone=0.9) for x in (-1, 1)]
    # a short cape of feathers, longest behind, its ends hanging free
    s.group(b, 1.4); s.turned((0, -0.8, 0), [(8.2 + t, 8.7 * w), (10.0 + t, 8.6 * w), (13.6 + t, 7.4 * w), (16.4 + t, 4.6 * w)], "feather", tex=plumes(3.6, 3.6, 8.6 * w, 1.4), tone=0.1).egg((0, 9.4 * w, 8.6 + t), (4.8 * w, 6.0, 7.0), "feather", op=CUT, k=0.8)
    s.group(b, 0.3)
    for k in range(9): a = math.radians(-112 + 224 * k / 8 + 180); l = 2.5 + 1.2 * ((k * 5) % 3) / 2; s.egg((8.2 * w * math.sin(a), -0.8 + 7.6 * w * math.cos(a), 8.4 + t - 0.6 * l + (v if k % 2 else -v)), (1.35, 0.8, l), "feather", tone=(0.4 if k % 2 else -0.4), yaw=math.degrees(a))
    # a scarf in his colour under the beak
    s.group(b, 0.7); s.ring((0, 1.0, 14.8 + t), 4.0 * w, 1.9, "scarf", tone=0.7)
    # the hood: feathers laid back over his head to a tuft
    s.group(h_, 1.6); s.egg((0, -0.9, 0.9), (7.2, 7.0, 6.8), "feather", tone=0.0, tex=plumes(3.6, 3.4, 7.6, 1.2) if way != "back" else plumes(3.4, 2.7, 7.6, 1.0)); s.egg((0, 7.4, -1.6), (5.3, 5.6, 5.4), "feather", op=CUT, k=0.7); s.group(h_, 0.5); s.egg((0, 0.6, -0.9), (5.9, 4.9, 5.9), "dark")
    if sort != "captain":
        s.group(h_, 0.3); [s.bent((x * 1.5, -0.8, 6.2 - 0.5 * abs(x), 1.4), (x * 2.5, -4.0, 8.0 - 0.6 * abs(x), 1.4), (x * 3.6, -8.2, 8.4 - 1.3 * abs(x) + v, 0.4), "feather", tone=0.5 - 0.7 * (k % 2)) for k, x in enumerate((-1.3, 1.3, 0.0))]
    # the mask: a plate over the brow and a long beak, two round glasses in it that take the light
    s.group(h_, 1.0); s.egg((0, 3.6, 0.6), (5.0, 3.0, 4.0), "beak", tone=0.2).bent((0, 5.4, -0.6, 2.5), (0, 9.0, -1.8, 1.7), (0, 12.0, -5.2, 0.45), "beak", tone=0.6); s.group(h_, 0.2); [s.egg((x * 2.6, 5.6, 1.1), (1.75, 1.1, 1.75), "leather", tone=-0.6) for x in (-1, 1)]
    if sort == "brute": s.group(h_, 0.2); [s.egg((x * 3.4, 5.2, 3.4), (0.6, 0.6, 0.6), "steel", tone=2.0) for x in (-1, 0, 1)]
    seen_ = dict(front=(-1, 1), side=(-1,), west=(1,), back=())[way]
    o.near = (2.6, 6.9, 1.1)
    if o.pose.eyes != "shut": [o.at(h_, (x * 2.6 + a, 6.9, 1.1 + z), c) for x in seen_ for a, z, c in ((-0.5, 0.6, "#fff6c0"), (0.5, 0.6, "#ffd257"), (-0.5, -0.4, "#ffd257"), (0.5, -0.4, "#e88a2c"))]; o.lit = [h_((x * 2.6, 6.8, 1.1)) for x in seen_]
    else: [o.at(h_, (x * 2.6 + a, 6.9, 0.7), "#2a1826") for x in seen_ for a in (-0.5, 0.5)]
    # what each carries
    f = o.grip(1); g = o.grip(-1); X, Y, Z = 6.3 * w, 8.6, 8.8 + t * 0.6
    if sort == "thief":
        s.group(f, 0.25); s.limb((X, Y, Z + 0.6, 0.8), (X + 1.4, Y + 2.8, Z + 7.4, 0.35), "steel", tone=1.2); s.limb((X - 1.5, Y, Z + 0.8, 0.6), (X + 1.5, Y, Z + 0.8, 0.6), "brass", tone=0.8)
        s.group(b, 0.6); s.egg((-3.4, -7.4, 10.0 + t), (4.6, 4.2, 5.0), "sack", tone=0.2).egg((-2.6, -6.6, 15.4 + t), (1.7, 1.6, 1.7), "sack", tone=0.4)
    elif sort == "bow":
        s.group(f, 0.3); s.box((X - 1.4, Y + 1.6, Z + 1.6), (0.9, 5.4, 0.9), "wood", soft=0.4, tone=0.6, pitch=8); s.bent((X - 7.0, Y + 4.2, Z + 1.6, 0.6), (X - 1.4, Y + 6.8, Z + 2.2, 0.95), (X + 4.2, Y + 4.2, Z + 1.6, 0.6), "steel", tone=0.6); s.group(f, 0.1); s.limb((X - 7.0, Y + 4.2, Z + 1.8, 0.22), (X + 4.2, Y + 4.2, Z + 1.8, 0.22), "bone", tone=1.0)
        s.group(b, 0.4); s.limb((4.6, -6.8, 8.6 + t, 1.9), (7.0, -7.4, 16.0 + t, 1.9), "leather", tone=0.4); [s.limb((6.6 + 0.9 * k, -7.4, 15.4 + t, 0.3), (7.6 + 1.0 * k, -7.6, 19.0 + t, 0.6), "scarf", tone=1.0) for k in (-1, 0, 1)]
    elif sort == "brute":
        s.group(f, 0.6); s.bent((X, Y, Z - 2.0, 0.9), (X + 1.6, Y + 0.6, Z + 5.0, 1.5), (X + 3.0, Y + 0.6, Z + 11.6, 2.7), "wood", tone=0.3); s.group(f, 0.15); [s.egg((X + 3.0 + 2.7 * math.cos(a), Y + 0.6 + 2.4 * math.sin(a), Z + 10.0 + 1.6 * (k % 2)), (0.7, 0.7, 0.7), "steel", tone=1.6) for k, a in enumerate(np.linspace(0, 5.4, 7))]
    else:
        # a wide hat with one long feather, a red sash, a sabre, and the key that everybody can see
        s.group(h_, 0.8); s.disc((0, -0.6, 4.4), 10.2, 0.9, "hat", hang=-1.0, pitch=-6, tone=0.2); s.egg((0, -1.0, 6.0), (6.2, 5.8, 5.2), "hat", tone=0.1); s.group(h_, 0.3); s.ring((0, -0.8, 5.4), 6.1, 0.8, "cloth", tone=1.0); s.group(h_, 0.2); s.bent((5.2, -1.0, 5.6, 1.1), (10.6, -3.6, 10.6, 1.7), (12.8, -8.6, 8.2 + v, 0.4), "red", tone=1.0)
        s.group(b, 0.4); s.bent((-5.6, 4.0, 14.4 + t, 1.5), (0.2, 7.0, 11.4 + t, 1.6), (5.8, 3.6, 8.4, 1.5), "red", tone=0.8)
        s.group(f, 0.2); s.bent((X, Y, Z + 0.6, 0.8), (X + 2.6, Y + 3.0, Z + 6.8, 0.9), (X + 1.4, Y + 5.2, Z + 12.6, 0.3), "steel", tone=1.2); s.ring((X + 0.2, Y + 0.6, Z + 0.6), 1.7, 0.45, "brass", tone=1.0, pitch=60)
        s.group(b, 0.2); s.ring((-4.6, 6.0, 6.6), 1.2, 0.5, "brass", tone=1.8, pitch=80); s.limb((-4.6, 6.4, 5.4, 0.45), (-4.6, 6.4, 2.2, 0.45), "brass", tone=1.8); s.limb((-4.6, 6.4, 2.6, 0.4), (-3.2, 6.4, 2.6, 0.4), "brass", tone=1.8)
    return o, dict(cloth=CLOTH[sort], feather=FEATHER, scarf=dict(thief=ramp("4a1030 741a3c a82a42 d44a4a f07c60 ffb48c ffe4c4"), bow=ramp("5a3a10 865818 b88024 e0ac3c f6d068 ffea9c fffbd8"), brute=ramp("1a2c4c 24446c 34648e 4c88ae 74aeca a8d2e0 e0f2f2"), captain=ramp("3a3040 5a4a5a 8a7878 b8a8a0 dccfc0 f2ead8 ffffff"))[sort],
                    dark=ramp("1c1826 201c2c 262234 2c283c 322e44 38344c 3e3a54"), beak=BEAK[sort], leather=LEATHERS, boot=BOOT, brass=BRASS, wood=WOOD, steel=STEEL, bone=ramp("6a6078 938a98 b8b0b2 d6d0c4 ebe5d6 f8f4e8 ffffff"),
                    sack=ramp("3c2c28 5c4638 80664e a48a68 c4ae88 e0d0ac f6ecd0"), hat=ramp("20202e 2c2a3e 3a3650 4a4664 645e80 8a84a2 bcb8cc"), red=ramp("4a0e1c 7a1624 b02430 dc4038 f8704c ffa878 ffe0b8"))


for sort_ in ("thief", "bow", "brute", "captain"): L.PEOPLE["rook_" + sort_] = lambda way="front", pose=None, sort_=sort_: rook(way, pose, sort_)

if __name__ == "__main__":
    cells = []
    for n in ("thief", "bow", "brute", "captain"):
        for way in ("front", "side", "back"): o, dress = rook(way, None, n); cells.append(o.draw(dress))
    o, dress = L.PEOPLE["explorer"]("front"); cells[3:3] = []
    L.show(cells, sys.argv[1], int(sys.argv[2]) if len(sys.argv) > 2 else 9, cell=40, high=46, across=6)
