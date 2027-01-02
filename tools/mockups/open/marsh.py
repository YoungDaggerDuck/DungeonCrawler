# What stands about a hut of reeds in the marsh (milestone 31): reeds cut and tied, traps for eels, a net hung to dry; and a hart that walks on the water, with reeds for antlers.
#
#   python3 -W ignore tools/mockups/open/marsh.py out.png

import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
from space import Hull, Limb, Round, Stuff, see, sheet  # noqa: E402

STUFF = {
    "reed": Stuff("#5c4c34 #7e6a44 #a48c5a #c8b074 #e4d094 #f6e8bc", 1.0, 3.9, 1.1, 1.3, 1.4), "head": Stuff("#4a2e28 #6e4434 #945e42 #b88058", .9, 2.8, .9, 1.0, .8), "tie": Stuff("#4c3a30 #7a5c40 #a8845a", .9, 2.0, .7, .8, .3), "wicker": Stuff("#4c3a32 #6c5240 #8e6e50 #b08e68 #d0b088", 1.0, 3.4, 1.1, 1.3, 1.0), "gap": Stuff("#2e2628 #3e3230", .5, .8, .3, .3, .1),
    "wood": Stuff("#44362f #64503f #86705a #a88f74 #c8b094", 1.0, 3.5, 1.1, 1.3, .6), "cork": Stuff("#9c5c34 #c8803e #ecaa58", 1.0, 2.0, .7, .8, .3),
    "coat": Stuff("#33505c #456c76 #5c8b90 #7aaaa8 #a0c8c0 #cce4d8", 1.0, 4.0, 1.1, 1.3, .4), "belly": Stuff("#7c9ca0 #a6c4c0 #d0e4da #f0f8ee", 1.1, 2.8, .9, 1.1, .3), "hoof": Stuff("#26363e #344a52 #48626a", .9, 2.0, .7, .8, .3), "stem": Stuff("#4c6c3c #6c9048 #94b45a #bcd47c", 1.0, 3.0, .8, .9, .8), "eye": Stuff("#16202a #223040", .5, .6, .1, .1, .1), "glow": Stuff("#8cf0d0 #ccfff0 #ffffff", 1.0, 1.0, .1, .1, .1, shines=True),
}


def sheaf(k=0):
    """Reeds, cut and tied about the middle, standing."""
    rng = random.Random(4 + k); S = []
    for i in range(38): a, q = rng.uniform(0, 6.283), math.sqrt(rng.random()); x, y = math.cos(a) * 5.4 * q, math.sin(a) * 4.4 * q; h = rng.uniform(19, 26); S.append(Limb((x, y, 0), (x * .52, y * .52, 11), .8, .7, of="reed", own=rng.random())); S.append(Limb((x * .52, y * .52, 11), (x * 1.5, y * 1.3, h), .7, .5, of="reed", own=rng.random())); (S.append(Limb((x * 1.5, y * 1.3, h - 1), (x * 1.62, y * 1.4, h + 3.4), 1.0, .85, of="head", own=rng.random())) if i % 4 == 0 else None)
    for i in range(14): a = 6.283 * i / 14; b = a + .46; S.append(Limb((math.cos(a) * 3.6, math.sin(a) * 3.0, 11), (math.cos(b) * 3.6, math.sin(b) * 3.0, 11), .85, .85, of="tie"))
    return see(S, STUFF, (-13, 14, -34, 7))


def trap(k=0):
    """A trap for eels: a long basket, its mouth toward us."""
    def woven(q, n): return (np.sin(q[:, 0] * 15) * np.sin(np.arctan2(q[:, 1], q[:, 2]) * 8) > .30)
    yaw = (.9, 2.1)[k]; d = np.array([math.cos(yaw), math.sin(yaw)]); S = []
    for i in range(9): t = i / 8; r = 4.9 - 2.4 * t ** 1.6; c = -d * (t * 17 - 7); S.append(Round((c[0], c[1], r), 1.9, r, r, yaw=yaw, of="wicker", own=.3 + .5 * (i % 2), marks=[("tie", woven)]))
    c = d * 8.2; S += [Round((c[0], c[1], 4.9), .7, 4.4, 4.4, yaw=yaw, of="gap")]
    for i in range(14): a, b = 6.283 * i / 14, 6.283 * (i + 1) / 14; e = np.array([-d[1], d[0]]); p = lambda w: (c[0] + e[0] * math.cos(w) * 4.9, c[1] + e[1] * math.cos(w) * 4.9, 4.9 + math.sin(w) * 4.9); S.append(Limb(p(a), p(b), .95, .95, of="wicker", own=.8))
    return see(S, STUFF, (-15, 16, -18, 12))


def nets(k=0):
    """A net hung over a pole to dry, over two tiles; corks along its edge."""
    S = [Limb((-13.5, 0, 0), (-13.0, 0, 21), 1.2, 1.0, of="wood"), Limb((13.5, 0, 0), (13.0, 0, 21), 1.2, 1.0, of="wood", own=.3), Limb((-15, 0, 19.6), (15, 0, 19.2), .9, .8, of="wood", own=.8)]
    P = see(S, STUFF, (-19, 20, -26, 6)); rng = random.Random(3)
    for c in range(-11, 12):
        low = -4 - round(2.4 * math.sin((c + 11) / 22 * math.pi)) - (1 if c % 5 == 0 else 0)
        for r in range(-18, low + 3):
            if (r + c) % 4 == 0 or (r - c) % 4 == 0: P[r, c] = ("reed", 4 if (r + c) % 4 == 0 else 3, 0)
        if c % 4 == 0: P[low + 3, c] = ("cork", 2, 0); P[low + 4, c] = ("cork", 1, 0)
    return P


def hart(k=0, step=0.):
    """He walks on the water. Reeds grow where another has antlers, and a few lights stay about them. From the side (0), and as he looks at us (1)."""
    S = []; L = lambda *a, **q: S.append(Limb(*a, **q)); rng = random.Random(5)
    if k == 0:
        S += [Round((-4.2, 0, 15.6), 7.2, 4.2, 4.6, of="coat", own=.5), Round((4.8, 0, 16.6), 5.6, 4.2, 5.2, of="coat", own=.6), Round((0, 1.2, 13.4), 7.6, 3.4, 2.8, of="belly", own=.5), Round((7.6, .9, 15.2), 2.9, 2.9, 4.2, of="belly", own=.6)]
        for x, y, a, b in ((-8.4, 1.8, -1.6, 1.2), (-6.8, -1.8, 1.8, -1.0), (6.2, 1.8, 1.4, -.6), (7.6, -1.8, -1.8, 1.6)): L((x, y, 14), (x + a, y, 7.4), 1.9, 1.15, of="coat", own=.5 if y > 0 else .1); L((x + a, y, 7.4), (x + a + b * .5, y, 1.4), 1.0, .8, of="coat", own=.5 if y > 0 else .1); L((x + a + b * .5, y, 1.5), (x + a + b * .5 + .5, y, .4), 1.05, 1.0, of="hoof")
        L((7.6, 0, 18.6), (11.0, 0, 26.6), 3.0, 2.1, of="coat", own=.6); L((9.2, .9, 18.4), (11.6, .9, 24.4), 1.9, 1.3, of="belly"); S += [Round((12.6, 0, 28.4), 3.5, 2.5, 2.6, yaw=0, pitch=.28, of="coat", own=.7), Round((15.8, 0, 27.3), 2.0, 1.6, 1.5, of="belly"), Round((-11.4, 0, 17.6), 1.7, 1.5, 2.5, of="belly", own=.8)]
        L((10.4, 1.2, 30.2), (7.6, 2.0, 32.0), 1.1, .5, of="coat", own=.9); ant = ((11.0, 1.0, 30.6), (11.6, -1.0, 30.6)); way = 0
    else:
        S += [Round((0, -5.0, 15.6), 4.6, 6.6, 4.6, of="coat", own=.4), Round((0, 2.0, 16.4), 4.5, 4.6, 5.2, of="coat", own=.6), Round((0, 4.8, 15.2), 3.0, 2.4, 4.6, of="belly", own=.6)]
        for x, y in ((-2.7, 3.6), (2.7, 4.6), (-2.5, -8), (2.5, -8)): L((x, y, 13), (x * 1.06, y, 7), 1.9, 1.1, of="coat", own=.5 if y > 0 else .1); L((x * 1.06, y, 7), (x * 1.06, y + .4, 1.4), 1.0, .8, of="coat", own=.5 if y > 0 else .1); L((x * 1.06, y + .4, 1.4), (x * 1.06, y + .8, .4), 1.1, 1.0, of="hoof")
        L((0, 3.4, 18.6), (0, 5.4, 26.4), 3.1, 2.3, of="coat", own=.6); L((0, 5.6, 18), (0, 6.6, 24), 2.0, 1.4, of="belly"); S += [Round((0, 6.4, 28.2), 2.9, 3.3, 2.8, of="coat", own=.7), Round((0, 9.0, 26.9), 1.7, 1.9, 1.5, of="belly")]; [L((d * 2.2, 5.4, 29.8), (d * 5.0, 5.2, 31.2), 1.15, .5, of="coat", own=.9) for d in (-1, 1)]; ant = ((-1.5, 5.4, 30.6), (1.5, 5.4, 30.6)); way = 1
    for j, (x, y, z) in enumerate(ant):
        d = (-1, 1)[j] if way else -1
        pts = [(x, y, z), (x + d * (2.6 if way else 1.4), y - .6, z + 4.4), (x + d * (4.6 if way else 4.0), y - 1.0, z + 9.0), (x + d * (4.4 if way else 4.6), y - 1.0, z + 13.4)]; [L(a, b, 1.0 - .16 * i, .88 - .16 * i, of="stem", own=.5) for i, (a, b) in enumerate(zip(pts, pts[1:]))]
        for i, (dx, dz) in ((1, (4.4, 4.6)), (1, (-3.4, 3.6)), (2, (4.0, 5.0)), (2, (-3.0, 4.6)), (3, (2.4, 4.0))): a = pts[i]; e = (a[0] + dx * .9, a[1], a[2] + dz); L(a, e, .65, .45, of="stem", own=rng.random()); (L((e[0], e[1], e[2] - .6), (e[0] + dx * .14, e[1], e[2] + 2.4), .95, .8, of="head", own=rng.random()) if (i + j) % 2 else None)
        L((pts[3][0], y - 1, pts[3][2]), (pts[3][0] + .3, y - 1, pts[3][2] + 3.0), 1.0, .8, of="head")
    P = see(S, STUFF, (-18, 22, -54, 7))
    for r, c in (((-29, 13), (-29, 14)) if k == 0 else ((-25, -2), (-25, 1))): P[r, c] = ("eye", 0, 0)
    for r, c in (((-44, 1), (-48, 9), (-39, 4), (-36, 15)) if k == 0 else ((-43, -9), (-47, 2), (-38, 8), (-40, -3))): P[r, c] = ("glow", 2, 0)
    return P


def things(f, n): return lambda: [sheet(f(k), STUFF) for k in range(n)]


WRITTEN = [("ReedSheaves", things(sheaf, 2), "Reeds, cut and tied."), ("EelTraps", things(trap, 2), "Traps for eels."), ("DryingNets", things(nets, 1), "A net hung up to dry, over two tiles.")]

if __name__ == "__main__":
    exec(compile(open(os.path.join(HERE, "farm.py")).read().split('if __name__ == "__main__":')[1].replace("\n    ", "\n"), "farm.py", "exec"), {"WRITTEN": WRITTEN + [("Harts", things(hart, 2), "")], "sys": sys})
