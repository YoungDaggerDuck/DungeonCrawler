#!/usr/bin/env python3
"""
Those one meets in the places where something is going on (step 7 of the plan): the light thieves, little ones of wax with a flame on their heads; the weaver of the larder; and the odd traders of the night market. Made as the
little folk are (little_folk.py), from rounds and cut to pixels.

    python3 -W ignore tools/mockups/oddfolk.py out.png [times]
"""

import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import little_folk as L  # noqa: E402
from little_folk import BOOT, BRASS, One, WOOD, boots, cuff, folds, knit, ramp  # noqa: E402
from sculpt import CUT, turn  # noqa: E402

WAXEN = ramp("6a4a4a 94706a c09c84 e2c6a0 f4e4c0 fdf6e0 ffffff")
FIRE = ramp("b83c10 e4681a ffa030 ffc850 ffe88c fff8d0 ffffff")
SEEN = dict(front=(-1, 1), side=(-1,), west=(1,), back=())


def wick(way="front", pose=None, carries="torch", lit=True):
    """A light thief: knee-high, of wax that has run down round its feet, a flame for hair, two great dark eyes; what it carries is yours."""
    o = One(way, (0, 1.4, 7.4), pose=pose, size=0.80, big=0.92, nod=-10); s, b, h_, n_ = o.s, o.body, o.head, o.neck; o.glows = 0.42; v = o.wave(0, 1.0)
    s.group(b, 1.6); s.turned((0, 0, 0), [(0.0, 6.6), (0.9, 6.2), (2.2, 4.4), (5.0, 3.9), (8.0, 3.4)], "wax", tone=0.1); [s.egg((5.6 * math.sin(math.radians(a)), 5.2 * math.cos(math.radians(a)), 0.5), (2.2, 2.0, 1.1), "wax", tone=0.5) for a in (20, 95, 165, 235, 310)]
    up = {1: 1.0} if carries else {}
    for x in (-1, 1): z = 9.8 if x in up else 4.0; o.sleeve(x, (x * 2.8, 0.2, 6.0, 1.3), (x * 5.2, 1.4, 5.6 if x not in up else 7.0, 1.2), (x * 5.6, 3.0, z, 1.25), "wax", tone=0.4)
    s.group(h_, 1.0); s.egg((0, 0, 0.6), (5.3, 5.0, 4.9), "wax", tone=0.3); [s.bent((x, y, 4.6, 1.1), (x * 1.5, y * 1.5, 2.0, 1.15), (x * 1.55, y * 1.55, -0.6 - 0.8 * (k % 2), 1.2), "wax", tone=0.8) for k, (x, y) in enumerate(((-3.0, 1.0), (3.0, -0.8), (0.8, -3.2), (-1.8, -2.6)))]
    s.group(h_, 0.1); s.limb((0, 0, 5.0, 0.5), (0, 0, 6.8, 0.45), "dark")
    if lit: s.group(h_, 0.5); s.bent((0, 0.2, 7.0, 2.0), (0.3 * v, 0.2, 9.8, 2.1), (0.9 * v + 0.6, 0.0, 14.0, 0.3), "fire", tone=0.6); s.group(h_, 0.05); s.egg((0, 1.6, 8.2), (0.9, 0.8, 1.7), "fire", tone=2.4)
    [o.at(h_, (x * 2.0 + a, 4.9, z), c) for x in SEEN[way] for a, z, c in ((-0.5, 1.2, "#ffffff"), (0.5, 1.2, "#2a1826"), (-0.5, 0.2, "#2a1826"), (0.5, 0.2, "#2a1826"))]; [o.at(h_, (x * 3.7, 4.0, -1.0), "#f0a080") for x in SEEN[way]]
    if carries == "torch":
        f = o.grip(1); s.group(f, 0.2); s.limb((6.6, 3.4, 6.4, 0.8), (8.6, 3.6, 13.0, 0.95), "wood", tone=0.6); s.limb((8.5, 3.6, 12.4, 1.3), (8.9, 3.6, 14.0, 1.3), "dark"); s.group(f, 0.4); s.bent((9.0, 3.8, 14.6, 1.9), (9.3, 3.8, 17.4, 1.9), (10.3, 3.6, 21.4, 0.3), "fire", tone=0.7)
    elif carries == "gem":
        f = o.grip(1); s.group(f, 0.2); s.egg((5.6, 3.6, 12.4), (2.5, 2.2, 2.7), "gem", tone=0.6)
    if lit: o.lit = [h_((0, 1.0, 5.6))]
    return o, dict(wax=WAXEN, fire=FIRE, dark=ramp("2a1826 34202e 402a36 4c343e 5a4048 684c52 78585c"), wood=WOOD, gem=ramp("103a4a 1a6474 2c9aa0 58d0c4 a0f2e0 e0fff6 ffffff"))


def weaver(way="front", pose=None, sleeps=False):
    """The weaver of the larder: a great dark spider with a pale mark on her back; from the front one sees the eyes first."""
    o = One(way, (0, 9.0, 8.6), size=1.0, big=1.0, nod=-6); s, b, h_ = o.s, o.body, o.head; o.glows = 0.16
    mark = lambda p, n, a: np.where((np.hypot(p[:, 0] * 0.9, p[:, 1] + 10.0) < 3.6) & (n[:, 2] > 0.2) & ~((np.hypot(np.abs(p[:, 0]) - 1.5, p[:, 1] + 10.2) < 1.0)), 2.6, np.where(np.mod(np.hypot(p[:, 0], p[:, 1] + 10) + 0.5 * p[:, 2], 4.4) < 0.9, -0.8, 0.0))
    s.group(b, 1.4); s.egg((0, -9.0, 10.6), (10.6, 11.6, 9.4), "body", tone=0.0, tex=mark); s.egg((0, 3.4, 8.0), (6.2, 6.0, 4.8), "body", tone=0.2)
    s.group(h_, 1.0); s.egg((0, 0.4, -0.8), (4.8, 4.2, 4.0), "body", tone=0.4); [s.bent((x * 2.0, 3.4, -2.8, 1.5), (x * 2.6, 5.2, -4.4, 1.3), (x * 1.2, 5.6, -7.2, 0.4), "fang", tone=0.8) for x in (-1, 1)]
    for x in (-1, 1):
        for k, (y0, yk, zk, yf, xk, xf) in enumerate(((5.0, 12.0, 17.0, 17.0, 11.0, 15.4), (3.6, 5.6, 19.0, 7.0, 15.0, 22.4), (1.6, -3.4, 19.0, -5.4, 15.4, 23.0), (0.0, -12.0, 17.4, -17.6, 12.4, 18.0))):
            s.group(b, 0.5); s.bent((x * 4.4, y0, 8.6, 1.7), (x * (xk + 4.4) / 2, (y0 + yk) / 2, zk * 0.86, 1.6), (x * xk, yk, zk, 1.5), "leg", tone=0.3); s.bent((x * xk, yk, zk, 1.5), (x * (xk + xf) / 2 + x * 1.0, (yk + yf) / 2, zk * 0.52, 1.2), (x * xf, yf, 0.4, 0.6), "leg", tone=-0.1); s.group(b, 0.15); s.egg((x * xk, yk, zk), (1.7, 1.7, 1.5), "band", tone=0.8)
    eyes = ((1.3, 4.2, 0.6, "#ffe0a0"), (3.0, 3.2, 1.2, "#ff9a4a"), (1.0, 4.0, 2.4, "#ff9a4a"), (2.4, 3.2, 2.9, "#d85a34"))
    if not sleeps: [o.at(h_, (x * a, y, z), c) for x in SEEN[way] for a, y, z, c in eyes]; o.lit = [h_((x * 1.6, 4.6, 1.0)) for x in SEEN[way]]
    return o, dict(body=ramp("1e1626 32223a 4a3250 664866 88667e ae8c9a dcc4c0"), leg=ramp("1e1626 32223a 4a3250 664866 88667e ae8c9a dcc4c0"), band=ramp("5a2a24 8a4430 bc6a3e e09a56 f6c67e ffe8b4 fffbe4"), fang=ramp("4a2c3a 7a4a50 aa7a6e d2aa90 ecd0b0 fbeed4 ffffff"))


def lampseller(way="front", pose=None):
    """The lamp seller of the night market: long and thin, in a coat to the floor, a paper lantern where others have a head, more of them hung about him."""
    o = One(way, (0, 2.0, 27.0), pose=pose, size=0.92, big=1.0, nod=-6); s, b, h_, n_ = o.s, o.body, o.head, o.neck; o.glows = 0.10; v = o.wave(0, 0.6)
    s.group(b, 2.0); s.turned((0, 0, 0), [(0.0, 7.6), (1.6, 7.2), (8.0, 5.4), (16.0, 4.6), (22.0, 5.0), (24.6, 2.6)], "coat", tex=folds(6, 1.1, 18), tone=0.0); s.group(b, 0.3); [s.egg((0, 4.9 + 0.12 * k, 18.5 - 3.4 * k), (0.8, 0.6, 0.8), "gold", tone=1.4) for k in range(4)]
    for x in (-1, 1): o.sleeve(x, (x * 4.2, 0.0, 22.0, 2.0), (x * 9.6, 1.6, 19.4, 2.0), (x * 11.6, 3.4, 24.6 if x > 0 else 14.6, 1.9), "coat", tex=cuff(), tone=0.2)
    s.group(b, 0.4); [s.at(o.wrist(x)).egg((x * 11.8, 4.2, 26.2 if x > 0 else 13.0), (1.5, 1.5, 1.7), "glove", tone=0.8) for x in (-1, 1)]
    s.group(b, 0.8); s.ring((0, 0.6, 24.4), 3.4, 1.5, "scarf", tone=0.8); s.bent((1.6, 3.4, 23.6, 1.5), (2.6, 4.8, 20.0, 1.5), (3.0 + v, 5.0, 16.0, 0.9), "scarf", tone=0.6)
    ribs = lambda every: (lambda p, n, a: np.where(np.mod(p[:, 2] + 40, every) < 0.55, -1.3, 0.3))
    s.group(h_, 0.6); s.egg((0, 0, 1.0), (7.4, 7.0, 6.4), "paper", tone=-0.9, tex=ribs(2.4)); s.group(h_, 0.2); s.disc((0, 0, 7.0), 3.8, 0.9, "wood", tone=0.4).disc((0, 0, -5.0), 3.4, 0.8, "wood", tone=0.0); s.limb((0, 0, 7.4, 0.4), (0, 0, 9.6, 0.4), "wood"); 
    [o.at(h_, (x * 2.4 + a, 6.9, z), "#4a1a24") for x in SEEN[way] for a, z in ((-0.5, 2.0), (0.5, 2.6))]; [o.at(h_, (x * t, 7.0 - 0.1 * t, -1.6 + 0.22 * t), "#7a2430") for x in SEEN[way] for t in (0.5, 1.5, 2.5)]; o.lit = [h_((0, 4.0, 1.0))]
    # three small ones on a crook over his shoulder, and one in his hand
    f = o.grip(1); s.group(f, 0.2); s.bent((11.8, 4.4, 12.0, 0.7), (12.2, 4.4, 28.0, 0.75), (13.6, 4.2, 42.0, 0.6), "wood", tone=0.6); s.bent((13.6, 4.2, 41.6, 0.6), (16.6, 4.2, 45.4, 0.6), (20.4, 4.4, 41.6, 0.45), "wood", tone=0.6)
    for (a, z, r, of) in ((20.4, 36.6, 3.1, "red"), (15.8, 32.4, 2.6, "blue")): s.group(f, 0.1); s.limb((a, 4.4, z + 6.6 if of == "blue" else 41.0, 0.25), (a, 4.4, z + r, 0.25), "wood"); s.egg((a + 0.3 * v, 4.6, z), (r, r, r * 1.1), of, tone=0.2, tex=ribs(1.8))
    g = o.grip(-1); s.group(g, 0.1); s.limb((-11.8, 4.8, 12.0, 0.25), (-11.8, 4.8, 9.6, 0.25), "wood"); s.egg((-11.8, 5.0, 7.0), (2.8, 2.8, 2.9), "gold2", tone=0.0, tex=ribs(1.8))
    return o, dict(coat=ramp("1c1a34 2a2a50 3c4070 545c90 7480b0 9caad0 ccd8ec"), scarf=ramp("4a1030 7a1c3c b03044 dc5450 f88a68 ffc09a ffecd0"), paper=ramp("b05a24 dc8a34 f8ba54 ffdc80 fff0b4 fffade ffffff"), gold=BRASS, glove=ramp("3a3040 5a4a5a 8a7878 b8a8a0 dccfc0 f2ead8 ffffff"), wood=WOOD, red=ramp("8a1c24 bc3430 e85c40 ff8c58 ffc088 ffe8c4 ffffff"), blue=ramp("14506a 1e7c90 34acb0 68d8c8 a8f4e0 e0fff6 ffffff"), gold2=ramp("a05818 d08824 f4b840 ffdc70 fff2ac fffde0 ffffff"))


def toad(way="front", pose=None):
    """The toad who deals in luck: as broad as he is high, a waistcoat that will not close, a small tall hat, a ring on every finger."""
    o = One(way, (0, 3.4, 13.6), pose=pose, size=1.06, big=1.0, nod=-8); s, b, h_, n_ = o.s, o.body, o.head, o.neck; warts = lambda p, n, a: np.where(np.mod(np.floor(p[:, 0] * 0.8 + 40) * 7 + np.floor(p[:, 2] * 0.8 + 40) * 13, 11) < 1, 0.9, 0.0)
    s.group(b, 2.4); s.egg((0, 0, 7.4), (9.4, 8.0, 7.8), "skin", tone=0.0, tex=warts); s.egg((0, 4.6, 6.4), (6.8, 5.2, 6.4), "belly", tone=0.4)
    s.group(b, 0.8); [s.egg((x * 6.4, 1.4, 8.4), (4.4, 7.0, 7.0), "vest", tone=0.2, tex=lambda p, n, a: np.where(np.mod(p[:, 0] + 40, 2.6) < 0.8, -0.8, 0.2)) for x in (-1, 1)]; s.egg((0, 9.6, 7.0), (4.6, 6.0, 9.0), "vest", op=CUT, k=0.5); s.group(b, 0.3); [s.egg((x * 4.4, 7.6, 7.6 - 2.6 * k), (0.8, 0.6, 0.8), "gold", tone=1.4) for x in (-1, 1) for k in range(2)]
    for x in (-1, 1): o.sleeve(x, (x * 7.6, 0.0, 10.4, 2.9), (x * 11.0, 3.0, 7.0, 2.8), (x * 6.0, 8.4, 5.6, 2.4), "skin", tone=0.2, tex=warts); s.group(b, 0.6); s.at(o.wrist(x)).egg((x * 4.6, 9.6, 5.4), (2.3, 1.6, 1.9), "skin", tone=0.7); s.at(b)
    [s.egg((x * 7.4, 4.4, 1.6), (4.6, 5.4, 2.0), "skin", tone=0.4) for x in (-1, 1)]
    s.group(h_, 1.6); s.egg((0, 0.2, 0.2), (9.0, 7.4, 5.4), "skin", tone=0.3, tex=warts).egg((0, 3.4, -3.2), (7.6, 5.0, 3.2), "belly", tone=0.6); [s.egg((x * 4.6, 1.4, 5.0), (3.1, 3.0, 3.1), "skin", tone=0.6) for x in (-1, 1)]; s.group(h_, 0.15); s.bent((-7.2, 5.0, -0.6, 0.35), (0, 8.4, -1.9, 0.35), (7.2, 5.0, -0.6, 0.35), "dark", tone=0.0)
    s.group(h_, 0.2); [s.egg((x * 4.6, 3.4, 5.4), (2.1, 1.6, 2.1), "eye", tone=1.0) for x in (-1, 1)]; [o.at(h_, (x * 4.6 + a, 5.1, 5.2), "#2a1826") for x in SEEN[way] for a in (-0.6, 0.4)]
    s.group(h_, 0.4); s.disc((0.6, -2.4, 6.4), 4.6, 0.8, "hat", tone=0.2, roll=6); s.turned((0.9, -2.6, 0), [(6.6, 3.0), (12.4, 3.4)], "hat", tone=0.2, roll=6); s.group(h_, 0.2); s.turned((0.8, -2.6, 0), [(6.9, 3.25), (8.4, 3.35)], "vest", tone=1.2, roll=6)
    return o, dict(skin=ramp("1e2c22 33482c 4e6a34 708e40 98b254 c4d47c e8f0b8"), belly=ramp("5a5030 847648 b0a062 d4c684 ecdfa8 faf4d0 ffffff"), vest=ramp("3a1030 5c1a44 86285a b0406e d66c88 f2a4ac ffdcd8"), gold=BRASS, dark=ramp("1e2018 262a1e 303424 3c402c 484c36 565a42 646850"), eye=ramp("8a5a18 bc8424 e8b43c ffdc6c fff0a4 fffbd8 ffffff"), hat=ramp("1c1826 2c2638 40384c 5a5064 7a7084 a098a8 d0cad0"))


def moth(way="front", pose=None):
    """The moth lady: grey fur to her chin, her wings folded about her like a cloak, two combs on her brow; she buys what shines."""
    o = One(way, (0, 2.4, 18.4), pose=pose, size=0.90, big=0.98, nod=-10); s, b, h_, n_ = o.s, o.body, o.head, o.neck; o.glows = 0.0
    rings_ = lambda p, n, a: np.where(np.hypot(np.abs(p[:, 0]) - 6.8, (p[:, 2] - 8.6) * 0.9) < 2.0, -2.8, np.where(np.hypot(np.abs(p[:, 0]) - 6.8, (p[:, 2] - 8.6) * 0.9) < 3.2, 2.0, np.where(np.mod(p[:, 2] + 0.3 * np.abs(p[:, 0]) + 40, 5.2) < 1.0, -0.9, 0.0)))
    s.group(b, 2.0); s.turned((0, 0, 0), [(0.6, 11.4), (2.0, 11.6), (8.0, 9.4), (13.0, 6.8), (16.0, 3.6)], "wing", tex=rings_, tone=0.1); [s.egg((12.4 * math.sin(math.radians(a)), 11.6 * math.cos(math.radians(a)), 0.0), (2.2, 2.2, 2.4), "wing", op=CUT, k=0.4) for a in range(10, 360, 40)]
    s.group(b, 0.4); s.limb((0, 9.2, 1.0, 0.5), (0, 5.6, 14.0, 0.5), "dark", tone=0.0)
    for x in (-1, 1): s.group(b, 0.4); s.bent((x * 1.4, 7.6, 11.0, 1.1), (x * 3.0, 10.0, 9.6, 1.0), (x * 1.0, 11.6, 10.2, 1.0), "fur", tone=0.6)
    s.group(b, 1.0); [s.egg((5.2 * math.sin(math.radians(a)), 1.0 + 4.6 * math.cos(math.radians(a)), 14.8), (2.7, 2.5, 2.3), "fur", tone=0.5 + 0.3 * (k % 2)) for k, a in enumerate(range(0, 360, 45))]
    s.group(h_, 1.0); s.egg((0, 0, 0.4), (6.4, 6.0, 5.8), "fur", tone=0.4)
    for x in (-1, 1):
        s.group(h_, 0.2); s.bent((x * 2.0, 1.8, 5.0, 0.6), (x * 4.4, 2.6, 9.6, 0.55), (x * 9.4, 2.0, 12.6, 0.35), "comb", tone=0.4)
        for k in range(5): t = 0.2 + 0.19 * k; X, Z = x * (2.0 + 4.6 * t + 2.8 * t * t), 5.0 + 9.4 * t - 1.8 * t * t; s.limb((X, 2.3, Z, 0.4), (X + x * 2.4, 2.3, Z - 1.6 + 0.4 * k, 0.3), "comb", tone=0.8); s.limb((X, 2.3, Z, 0.4), (X - x * 1.0, 2.3, Z + 2.4 - 0.3 * k, 0.3), "comb", tone=0.8)
    s.group(h_, 0.2); [s.egg((x * 2.9, 4.6, 0.2), (2.0, 1.7, 2.3), "eye", tone=0.0) for x in (-1, 1)]; [o.at(h_, (x * 2.9 - 0.6, 6.3, 1.0), "#ffffff") for x in SEEN[way]]
    return o, dict(wing=ramp("3a2c3c 5c4650 846a66 ae9080 d2b89c ead8bc faf2de"), fur=ramp("6a5c64 90828a b6a8a8 d6cac2 ece4d8 faf6ec ffffff"), dark=ramp("3a2c3c 443446 503e50 5e4a5c 6c5868 7c6676 8c7684"), comb=ramp("6a4430 94643c c08a4c e2b468 f6d890 fff0c4 ffffff"), eye=ramp("1c1430 281c44 382a5c 503e7c 7460a4 a898cc e0d8f0"))


for n_, f_ in dict(wick=wick, weaver=weaver, lampseller=lampseller, toad=toad, moth=moth).items(): L.PEOPLE[n_] = f_

if __name__ == "__main__":
    cells = []
    for n in ("wick", "weaver", "lampseller", "toad", "moth"):
        for way in ("front", "side", "back"): o, dress = L.PEOPLE[n](way); cells.append(o.draw(dress))
    L.show(cells, sys.argv[1], int(sys.argv[2]) if len(sys.argv) > 2 else 8, cell=58, high=60, across=5)
