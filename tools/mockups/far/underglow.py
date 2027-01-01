# What grows in the Underglow, the land of mushrooms (milestone 30), built in space (space.py): mushrooms as high as trees, in four colours and three shapes, each with light in its gills and in the spots of its cap; middling ones, small ones in rows and rings, puffballs, lanterns on bent stalks; and the shelves that grow out of the
# rock's face. It is dark there, and nothing else gives light.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/far/underglow.py        all of it on one board, /tmp/probe/lands/u1.png and u2.png; tools/mockups/export_far.py writes it out

import math
import os
import random
import sys

sys.dont_write_bytecode = True
sys.path[:0] = [os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))]
import numpy as np  # noqa: E402
from space import Hull, Limb, Round, Stuff, board, colours, drum, see, shade, sheet, stone  # noqa: E402,F401

CAPS = dict(blue="#1b2f60 #234580 #2f60a2 #4280c2 #62a2da #93c6ec", violet="#33245c #4a3484 #6549a6 #8365c4 #a587dc #c9b0ee", teal="#14404a #1b5c62 #287c7a #3e9e92 #66c0aa #9fe0c6", rose="#57244e #7c3468 #a24a82 #c66a9c #e292b4 #f6c0d0")
LIGHT = dict(blue="#6fd6f6 #b4f2ff #f2ffff", violet="#b78cff #dcc2ff #fbf2ff", teal="#5cf0c8 #aaffe4 #f0fff8", rose="#ff8cc0 #ffc4dc #fff0f4")
STUFF = dict(
    stem=Stuff("#5a5878 #7a7896 #9f9db6 #c4c1d2 #e6e2ea", base=.6, gain=4.0, dark=1.0, shut=1.0, vary=.3), under=Stuff("#4b3c62 #665480 #84709e #a690bc", base=.5, gain=3.0),
    soil=Stuff("#4a4560 #5c5676 #716a8e", base=1.0, gain=2.0), moss=Stuff("#1f5a5c #2f7f78 #4aa892 #84d4b4", base=.8, gain=3.0),
    **{k: Stuff(v, base=.5, gain=4.3, dark=1.2, shut=1.3, vary=.25) for k, v in CAPS.items()}, **{k + "-": Stuff(v, base=-.35, gain=4.1, dark=1.2, shut=1.3, vary=.25) for k, v in CAPS.items()},
    **{k + "*": Stuff(v, base=.7, gain=1.5, dark=.3, shut=.3, shines=True) for k, v in LIGHT.items()}, **{k + "'": Stuff(v, base=.3, gain=3.0, dark=.4, shut=.4) for k, v in dict(blue="#4a6a9c #6a9ac8 #98cdea #ccf0fb", violet="#6a5a9c #927cc8 #bca6ea #e2d4fb", teal="#3f7a80 #5faaa0 #92d8c4 #cef6e6", rose="#8a5484 #b87aa6 #e2a6c4 #fbd6e2").items()},
)


def spots(seed, n, r0=.10, r1=.19, low=.15):
    """Places on a cap that give light, more of them toward its top, none round: a mark for Round's own coordinates."""
    rng = random.Random(seed); at = []
    for k in range(n * 30):
        z = low + (.99 - low) * math.sqrt(rng.random()); a = rng.uniform(0, 6.283); s = math.sqrt(max(0, 1 - z * z)); p = (s * math.cos(a), s * math.sin(a), z); r = rng.uniform(r0, r1) * (1.15 - .45 * (1 - z)) * (1.5 if len(at) < n * .3 else 1)
        if all(math.dist(p, q) > (r + t) * 1.25 for q, t, _, _ in at): at.append((p, r, rng.uniform(0, 3.14), rng.uniform(.62, 1)))
        if len(at) == n: break
    def mark(q, m):
        on = np.zeros(len(q), bool)
        for p, r, w, flat in at: d = q - np.array(p); a = np.arctan2(d[:, 1], d[:, 0]); on |= np.sum(d * d, -1) < (r * (1 - (1 - flat) * np.cos(a - w) ** 2)) ** 2
        return on
    return mark


def mushroom(c, of, high, cap, tall, lean=(0, 0), stem=3.2, foot=1.35, seed=0, dots=12, flat=0., skirt=True, own=.5):
    """One of them: where it stands, its colour, how high its cap lies, how broad that is and how tall; `flat`: how far its edge is turned down over its gills (0 a dome, under 0 a bell). Fine lines run down its cap to the edge, and under that there is light: it falls on the stalk."""
    x, y = c; t = (x + lean[0], y + lean[1], high); up = lambda q, m: q[:, 0] > .52
    S = [Limb((x, y, -1), (x + lean[0] * .35, y + lean[1] * .35, high * .5), stem * foot, stem, of='stem', own=own), Limb((x + lean[0] * .35, y + lean[1] * .35, high * .5), t, stem, stem * .86, of='stem', own=own, marks=[(of + "'", lambda q, m: q[:, 0] > .30)])]
    if skirt: S.append(Round((x + lean[0] * .8, y + lean[1] * .8, high * .74), stem * 1.7, stem * 1.45, 1.4, of=of + "'", own=own + .2))
    edge = flat + .10; rng = random.Random(seed * 7 + 1); many = max(7, int(cap * .95)); turn = rng.uniform(0, 6.28)
    lines = lambda q, m: (np.cos(np.arctan2(q[:, 1], q[:, 0]) * many + turn) > .55 + .7 * np.clip((q[:, 2] - flat - .35) * 2.2, 0, 1)) & (q[:, 2] < flat + .78)
    S.append(Round(t, cap, cap * .90, tall, of=of, own=own, above=flat, marks=[(of + "-", lines), (of + "-", lambda q, m: q[:, 2] < edge + .11), (of + "*", spots(seed, dots, low=flat + .30)), (of + "*", lambda q, m: q[:, 2] < edge - .02)])); return S


def dome(k, of):
    """Three that stand as trees do: a great dome with a small one at its foot; a broad parasol; a bell on a high stalk."""
    rng = random.Random(77 + k)
    if k == 0: S = mushroom((1, 0), of, 30, 20, 17, (-1, 0), 4.6, 1.5, 5, 17) + mushroom((-14, 7), of, 11, 7.2, 6.4, (-1, 0), 2.1, 1.3, 9, 6, skirt=False, own=.8)
    elif k == 1: S = mushroom((0, 0), of, 38, 23, 12, (1.5, 0), 4.0, 1.6, 15, 20) + mushroom((12, 7), of, 14, 8.5, 5.4, (1.5, 1), 1.9, 1.3, 19, 7, skirt=False, own=.3)
    else: S = mushroom((0, 0), of, 32, 14.5, 21, (0, 0), 3.9, 1.6, 25, 15, flat=-.28) + mushroom((11, 6), of, 15, 7, 10, (1, 0), 2.0, 1.3, 29, 6, flat=-.28, skirt=False, own=.7) + mushroom((-10, 8), of, 8, 5, 7, (-1, 0), 1.6, 1.3, 31, 4, flat=-.28, skirt=False, own=.2)
    return see(S, STUFF, (-30, 31, -62, 16))


def middling(k, of):
    sets = [[(-3, 0, 15, 9.5, 8.5, 0), (7, 4, 8, 5.6, 5.0, 0)], [(0, 0, 19, 10.5, 6.2, 0), (-8, 5, 9, 5.4, 4.0, 0), (8, 6, 6, 4.0, 3.4, 0)], [(2, 0, 16, 7.4, 11, -.28), (-7, 4, 9, 4.8, 7, -.28)]][k]; S = []
    for n, (x, y, h_, r, t, f) in enumerate(sets): S += mushroom((x, y), of, h_, r, t, (0, 0), 2.3 - .4 * n, 1.35, 40 + 7 * k + n, 10 - 2 * n, flat=f, skirt=n == 0, own=.3 + .3 * n)
    return see(S, STUFF, (-17, 18, -34, 12))


def small(k, of):
    """Small ones that come up side by side, as broad together as a tile."""
    rng = random.Random(300 + k); S = []
    for n in range(4 + k % 2):
        x, y = (-5 + 2.9 * n + rng.uniform(-.8, .8), rng.uniform(-1.5, 3.2)); h_ = rng.uniform(3.4, 8.2); r = rng.uniform(2.5, 3.9); S += mushroom((x, y), of, h_, r, r * rng.uniform(.8, 1.15), (rng.uniform(-.6, .6), 0), 1.0, 1.15, 60 + 9 * k + n, 2, skirt=False, own=rng.random())
    return see(S, STUFF, (-11, 12, -18, 9))


def puff(k):
    """Puffballs: pale and round, one with its top burst open."""
    S = [[Round((-3, 0, 4), 5.2, 4.8, 4.9, of='stem'), Round((4.6, 2.4, 2.5), 3.3, 3.1, 3.2, of='stem', own=.9)], [Round((1, 0, 4.6), 5.8, 5.3, 5.4, of='stem', marks=[('under', lambda q, m: (q[:, 2] > .80))]), Round((-6, 3, 2), 2.9, 2.7, 2.8, of='stem', own=.1)], [Round((-5, 1, 2.8), 3.6, 3.3, 3.5, of='stem'), Round((1.4, -1, 3.4), 4.2, 3.9, 4.2, of='stem', own=.8), Round((6, 2.6, 2.0), 2.7, 2.5, 2.6, of='stem', own=.2)]][k]
    return see(S, STUFF, (-12, 13, -14, 9))


def lantern(k, of):
    """A stalk that bows, and a lantern of light hanging from its end."""
    d = -1 if k else 1; P = [(0, 0, -1), (-d * 1.2, 0, 8), (-d * .4, 0, 15), (d * 3.4, .3, 18.5), (d * 7, .6, 16.6)]; R = (2.0, 1.5, 1.2, 1.0, .7); S = [Limb(p, q, a, b, of='stem') for p, q, a, b in zip(P, P[1:], R, R[1:])]
    S += [Round((d * 7.4, .8, 12.2), 3.3, 3.1, 4.0, of=of + "*"), Round((d * 7.3, .7, 15.6), 2.6, 2.4, 1.5, of=of), Round((-d * 2.4, 2.4, 1.4), 2.0, 1.8, 1.9, of=of, own=.8), Round((d * 2.6, 2.6, 1.0), 1.5, 1.4, 1.4, of=of, own=.2)]
    return see(S, STUFF, (-13, 14, -26, 8))


def shelf(k, of):
    """Shelves that grow out of a rock's face, one over another, each round and flat, seen from above, light along its edge and some of it on the rock under it: as they are laid over the front of a block, a tile wide."""
    from kit import Sheet; ramp = STUFF[of].tones; lit = STUFF[of + "*"].tones; low = STUFF[of + "'"].tones; s = Sheet(16, 18, 8, 18); g = Sheet(16, 18, 8, 18)
    at = [[(5.2, 4.6, 5.0), (11.4, 9.0, 4.2), (4.4, 12.6, 3.4)], [(10.4, 4.4, 4.6), (4.8, 9.2, 4.6), (11.6, 13.0, 3.4)], [(8, 6.4, 5.8), (11.8, 12.4, 3.6)], [(4.2, 7.4, 3.8), (10.8, 11.2, 4.8)]][k % 4]
    for x0, y0, r in at:
        for y in range(18):
            for x in range(16):
                u, v = (x + .5 - x0) / r, (y + .5 - y0) / (r * .60); d = u * u + v * v
                if v < -.10 and abs(u) > .97 or v < -.72 or d > 1: continue
                under = u * u + ((y + 1.5 - y0) / (r * .60)) ** 2 > 1                       # its edge: one row of light, where it turns down
                s.put(x - 8, y - 18, lit[1 if abs(u) < .5 else 0] if under else ramp[5 if v < -.3 and u < .2 else 4 if v < .25 else 3])
                if under: g.put(x - 8, y - 18, lit[1 if abs(u) < .5 else 0])
        for x in range(16):                                                                  # what falls of its light on the rock under it
            u = (x + .5 - x0) / r
            if abs(u) > .82: continue
            y = int(y0 - .5 + r * .60 * math.sqrt(1 - u * u)) + 1
            while y < 18 and s.get(x - 8, y - 18) is not None and y < y0 + r: y += 1
            if 0 <= y < 18 and s.get(x - 8, y - 18) is None: s.put(x - 8, y - 18, low[0])
    s.lit = g.on; return s


def fern(k):
    """A fern with no green in it: it has never seen the sun."""
    import greenery as G; G.G.update(pale=[tuple(int(c[i:i + 2], 16) for i in (1, 3, 5)) for c in "#3d4468 #515b84 #6b77a0 #8d9abc #b3bfd6 #d8e2ee #f6fbff".split()]); return G.fern(k, "pale", .9)


COATS = ("blue", "violet", "teal", "rose")
WRITTEN = [("GreatCaps", lambda: [sheet(dome(k, c), STUFF) for c in COATS for k in range(3)], "Mushrooms as high as trees: three to a colour, blue, violet, teal and rose."), ("MiddlingCaps", lambda: [sheet(middling(k, c), STUFF) for c in COATS for k in range(3)], "Middling ones, likewise."),
           ("SmallCaps", lambda: [sheet(small(k, c), STUFF) for c in COATS for k in range(3)], "And small ones, a tile of them together."), ("Puffballs", lambda: [sheet(puff(k), STUFF) for k in range(3)], "Puffballs."), ("LanternStalks", lambda: [sheet(lantern(k, c), STUFF) for c in ("teal", "violet") for k in range(2)], "Lanterns on bent stalks, teal and violet."),
           ("PaleFerns", lambda: [fern(k) for k in range(3)], "Ferns with no green in them."), ("Shelves", lambda: [shelf(k, c) for c in COATS for k in range(4)], "Shelves that grow out of a rock's face: four to a colour.")]


if __name__ == "__main__":
    one = [colours(dome(k, c), STUFF) for k, c in ((0, "blue"), (1, "violet"), (2, "teal"), (0, "rose"), (1, "blue"), (2, "violet"))]
    two = [colours(middling(k, c), STUFF) for k, c in ((0, "teal"), (1, "blue"), (2, "rose"))] + [colours(small(k, c), STUFF) for k, c in ((0, "blue"), (1, "violet"), (2, "teal"), (3, "rose"))] + [colours(puff(k), STUFF) for k in range(3)] + [colours(lantern(k, c), STUFF) for k, c in ((0, "teal"), (1, "violet"))]
    print(board(one, "/tmp/probe/lands/u1.png", 5, ground=(66, 60, 88)), board(two, "/tmp/probe/lands/u2.png", 6, ground=(66, 60, 88)))
