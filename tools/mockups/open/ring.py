# The ring of stones in the meadow (milestone 31): stones somebody set up, each with a sign that is almost gone; one that has fallen; a gate of three; and a table in the middle, with a hollow in it for something. And for the red wood: toadstools, a heap of leaves.
#
#   python3 -W ignore tools/mockups/open/ring.py out.png

import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
from space import Hull, Limb, Round, Stuff, see, sheet, stone  # noqa: E402

STUFF = {
    "stone": Stuff("#454a58 #5c6270 #767c88 #9095a0 #aaaeb4 #c4c6c6", 1.0, 4.0, 1.2, 1.5, .8), "low": Stuff("#3c4450 #4e5a62 #647074 #7c8886", 1.0, 3.2, 1.0, 1.3, .6), "sign": Stuff("#4a5470 #64749c #86a0cc #b4d4f4", .9, 2.2, .5, .6, .2), "crack": Stuff("#383c48 #474c5a #5a6070", .8, 1.6, .6, .8, .2),
    "moss": Stuff("#2e4a30 #41643a #5a8042 #789c50 #98b866", 1.0, 3.6, 1.0, 1.2, .9), "grass": Stuff("#3c6030 #54803a #74a046 #98bc58", .9, 3.0, .9, 1.0, 1.0), "white": Stuff("#b8b0b8 #d8d4d4 #f0eeea #ffffff", 1.0, 2.6, .7, .8, .5), "gold": Stuff("#b8802c #e0aa3c #f8d05c #ffec9c", .9, 2.8, .7, .8, .5), "rose": Stuff("#a84870 #d0708c #f0a0b0 #fcd0d4", 1.0, 2.6, .7, .8, .5),
    "water": Stuff("#2c5468 #3c7488 #5c9cac #98d0d4", .8, 1.4, .3, .4, .1), "red": Stuff("#641f2e #862834 #a83638 #c44a40 #d8664e", 1.0, 3.3, 1.0, 1.2, .5), "dot": Stuff("#b89c98 #d8c4b8 #f0e4d4", .6, 1.8, .6, .7, .2), "stem": Stuff("#a08c7c #c4b09c #e0d0bc #f4ead8", 1.0, 3.0, .8, 1.1, .4), "gill": Stuff("#8c6c60 #b49484", .6, 1.2, .5, .6, .2),
    "leafred": Stuff("#7c2c2c #a43c30 #c85838 #e47c48", 1.0, 2.8, .8, .9, 1.5), "leafgold": Stuff("#a0682c #c88c38 #e8b04c #f8d074", 1.0, 2.8, .8, .9, 1.4),
}


def tufts(places, seed):
    rng = random.Random(seed); S = []
    for x, y, n in places:
        for _ in range(n): S.append(Limb((x + rng.uniform(-1.6, 1.6), y + rng.uniform(-.5, .6), 0), (x + rng.uniform(-3.0, 3.0), y + rng.uniform(-.4, .9), rng.uniform(3.0, 5.0)), .62, .34, of="grass", own=rng.random()))
    return S


SIGNS = {                                                                # (each a few strokes: a spiral, a sun, a branch, an eye, a wave)
    0: lambda a, b: np.abs(np.hypot(a, b) - .9 - .42 * (np.arctan2(b, a) % 6.283)) < .40, 1: lambda a, b: (np.abs(np.hypot(a, b) - 1.6) < .5) | (np.abs(a) < .45) & (np.abs(b) > 2.4) & (np.abs(b) < 3.9) | (np.abs(b) < .45) & (np.abs(a) > 2.4) & (np.abs(a) < 3.9),
    2: lambda a, b: (np.abs(a) < .45) & (np.abs(b) < 4.0) | (np.abs(np.abs(a) - (b - .2)) < .5) & (b > 0) & (b < 3.0) | (np.abs(np.abs(a) - (b + 3.0)) < .5) & (b > -3.0) & (b < -.4), 3: lambda a, b: (np.abs(np.abs(b) - 2.0 * np.sqrt(np.maximum(0, 1 - (a / 3.4) ** 2))) < .5) | (np.hypot(a, b) < .9), 4: lambda a, b: np.abs(b - 1.1 * np.sin(a * 1.5)) < .5,
}


def menhir(x, y, a, b, h, seed, lean=(0., 0.), of="stone", sign=None, moss=.18, turn=0.):
    """A stone that somebody set on its end: a rough slab, hardly narrower above than below, its front nearly flat, its top broken off as it broke. Its middle is half as high as it stands."""
    rng = random.Random(seed); S = [((0, 0, -1), h)]
    for w, e in ((1.571 - .24, b * 1.02), (1.571 + .30, b * 1.04), (-1.571, b), (0, a), (3.142, a), (.75, .86 * math.hypot(a, b) * .96), (2.39, .86 * math.hypot(a, b) * .98), (-.75, .9 * math.hypot(a, b)), (-2.39, .9 * math.hypot(a, b))): w += rng.uniform(-.10, .10); S.append(((math.cos(w), math.sin(w), rng.uniform(.015, .085)), e * rng.uniform(.95, 1.04)))
    side = rng.choice((-1, 1)); S += [((math.cos(t) * .9, math.sin(t) * .9, u), math.hypot(a * math.cos(t), b * math.sin(t)) * f + abs(u) * h * g) for t, u, f, g in ((1.2, .22, .97, .30), (2.1, .34, .93, .62), (.5, .30, .90, .34), (2.7, -.20, .92, .55), (1.0, -.26, .95, .66))]; S += [((side * rng.uniform(.16, .34), rng.uniform(.10, .26), 1), h * .96), ((-side * rng.uniform(.55, .9), rng.uniform(0, .3), 1), h * 1.06 + a * .18), ((side * rng.uniform(.9, 1.4), .1, 1), h * 1.12 + a * .55), ((0, .8, 1), h * 1.02 + b * .45)]
    S = [((n[0] + lean[0] * n[2], n[1] + lean[1] * n[2], n[2] - lean[0] * n[0] - lean[1] * n[1]), d) for n, d in S]
    marks = [("low", lambda q, n: (n[:, 2] < .6) & (q[:, 2] < -h * (.66 + .05 * np.sin(q[:, 0] * .8 + seed) + .05 * np.sin(q[:, 0] * 2.1 + 2 * seed)))), ("crack", lambda q, n: (n[:, 1] > .3) & (np.abs(q[:, 0] - 1.2 * np.sin(q[:, 2] * .36 + seed) - side * a * .52) < .34) & (q[:, 2] > -h * .2) & (q[:, 2] < h * .62))]
    if sign is not None: marks.append(("sign", lambda q, n: (n[:, 1] > .45) & SIGNS[sign]((q[:, 0] + side * .8) * .86, (q[:, 2] - h * .18) * .86)))
    return Hull((x, y, h * .97), S, of, "moss", moss, rng.random() * .6 + .2, marks)


def menhirs(k):
    S = [
        [menhir(0, 0, 8.2, 5.2, 17.0, 3, (.04, 0), sign=0)] + tufts(((-8.0, 3.6, 5), (7.8, 3.2, 5)), 1),
        [menhir(.4, 0, 7.4, 5.0, 14.0, 8, (-.09, 0), sign=1, moss=.30)] + tufts(((-7.4, 3.8, 5), (7.2, 3.8, 4)), 2) + [Round((-6.4, 5.2, 3.4), 1.3, 1.2, 1.2, of="white"), Limb((-6.4, 5, 0), (-6.4, 5.2, 3), .4, .4, of="grass")],
        [menhir(-.4, .2, 9.0, 5.4, 12.0, 13, (.06, 0), sign=2, moss=.22)] + tufts(((-8.8, 3.2, 4), (8.4, 3.6, 6)), 3),
        [menhir(0, 0, 7.0, 4.8, 19.5, 21, (-.03, 0), sign=3, moss=.16)] + tufts(((-7.0, 3.8, 5), (6.8, 3.8, 5)), 4) + [Round((6.6, 5.4, 3.0), 1.3, 1.2, 1.1, of="gold"), Limb((6.6, 5.2, 0), (6.6, 5.4, 2.6), .4, .4, of="grass")],
        [menhir(.2, 0, 8.6, 5.2, 8.4, 34, (.04, 0), sign=4, moss=.34), stone((7.4, 5.6, 1.7), 3.4, 2.5, 1.9, 7, of="stone")] + tufts(((-8.4, 3.4, 6),), 5),
    ][k]
    return see(S, STUFF, (-15, 16, -46, 9))


def fallen(k=0):
    """One that has fallen, over two tiles, and that the meadow is getting over."""
    rng = random.Random(41); S = [((0, 0, 1), 4.6), ((0, 0, -1), 5), ((1, .1, .3), 15.5), ((-1, .05, .25), 15.0), ((0, 1, .22), 5.8), ((0, -1, .22), 6.0), ((.4, 1, .5), 9.4), ((-.5, 1, .4), 10.2), ((.8, -.5, .6), 12.0), ((-.7, -.5, .7), 11.0), ((.5, .2, 1), 9.0), ((-.35, .3, 1), 8.2)]
    marks = [("low", lambda q, n: (n[:, 2] < .6) & (q[:, 2] < -1.0 + .7 * np.sin(q[:, 0] * .9))), ("sign", lambda q, n: (n[:, 2] > .8) & SIGNS[0]((q[:, 0] + 4) * .9, q[:, 1] * .9)), ("crack", lambda q, n: np.abs(q[:, 0] - 5.5 - .9 * np.sin(q[:, 1] * .8)) < .36)]
    T = [Hull((0, 0, 3.6), S, "stone", "moss", .05, .5, marks)] + [Round((rng.uniform(-14, -4), rng.uniform(-3, 5), rng.uniform(6.4, 7.6)), rng.uniform(1.6, 3.2), rng.uniform(1.2, 2.2), .9, of="moss", own=rng.random()) for _ in range(6)] + tufts(((-13, 6, 6), (-5, 7.4, 4), (4, 7.2, 5), (13, 6, 6)), 6)
    return see(T, STUFF, (-20, 21, -18, 10))


def gate(k=0):
    """Two that stand and one that lies across them: three tiles broad, and one walks through."""
    T = [menhir(-16.0, 0, 6.8, 5.2, 16.4, 52, (.01, 0), sign=1, moss=.0), menhir(16.2, 0, 7.0, 5.2, 16.4, 57, (-.02, 0), sign=3, moss=.0)]
    L = [((0, 0, 1), 3.9), ((0, 0, -1), 3.8), ((1, 0, .2), 24.5), ((-1, .1, .25), 24.0), ((0, 1, .1), 6.2), ((0, -1, .15), 6.0), ((.35, .2, 1), 9.6), ((-.3, .1, 1), 8.8), ((.5, 1, .4), 14.5), ((-.6, 1, .3), 16.0)]
    T += [Hull((0, 0, 34.6), L, "stone", "moss", .10, .6, [("low", lambda q, n: (n[:, 1] > .5) & (q[:, 2] < -2.0 + .6 * np.sin(q[:, 0] * .7))), ("sign", lambda q, n: (n[:, 1] > .5) & SIGNS[4](((q[:, 0] + 40) % 9) - 4.5, q[:, 2] - .4) & (np.abs(q[:, 0]) < 14))])]
    rng = random.Random(9)
    for i in range(9): x = rng.uniform(-22, 20); T.append(Limb((x, 6.3, 32.5), (x + rng.uniform(-1, 1), 6.9, 32.5 - rng.uniform(3, 9)), .8, .45, of="moss", own=rng.random()))
    return see(T + tufts(((-22, 4, 5), (-9, 4, 4), (9, 4.4, 4), (22.4, 4, 5)), 7), STUFF, (-28, 29, -46, 9))


def table(k=0):
    """The table in the middle, over two tiles: a slab on two blocks, a ring cut in it, and in the middle a hollow with rain in it, for whatever is to be laid there."""
    f = [("sign", lambda q, n: (n[:, 2] > .9) & (np.abs(np.hypot(q[:, 0] / 1.5, q[:, 1]) - 5.0) < .46) | (n[:, 1] > .6) & SIGNS[4](((q[:, 0] + 40) % 8) - 4, q[:, 2] * 1.0) & (np.abs(q[:, 0]) < 11)), ("water", lambda q, n: (n[:, 2] > .9) & (np.hypot(q[:, 0] / 1.25, q[:, 1]) < 2.7)), ("crack", lambda q, n: (n[:, 2] > .9) & (np.hypot(q[:, 0] / 1.25, q[:, 1]) < 3.5) | (np.abs(q[:, 0] + 9.4 - .8 * np.sin(q[:, 1])) < .34) & (q[:, 1] > -1))]
    S = [((0, 0, 1), 1.9), ((0, 0, -1), 1.9), ((1, .12, .1), 15.0), ((-1, .1, .1), 15.2), ((0, 1, .06), 7.8), ((0, -1, .06), 7.6), ((.8, 1, .1), 17.2), ((-.8, 1, .1), 17.6), ((.9, -1, .1), 17.6), ((-.7, -1, .1), 16.8)]
    T = [stone((-8.6, 0, 3.4), 4.4, 5.6, 4.2, 5, of="low", flat=.3), stone((8.4, .2, 3.4), 4.6, 5.4, 4.2, 6, of="low", flat=.3), Hull((0, 0, 9.0), S, "stone", None, 0., .6, f)] + tufts(((-12, 6.4, 6), (0, 6.4, 4), (11.6, 6.6, 5)), 8) + [Round((-4.0, 8.0, 3.4), 1.3, 1.2, 1.2, of="rose"), Limb((-4, 7.8, 0), (-4, 8, 3), .4, .4, of="grass"), Round((5.0, 8.2, 2.8), 1.3, 1.2, 1.2, of="white"), Limb((5, 8, 0), (5, 8.2, 2.4), .4, .4, of="grass")]
    return see(T, STUFF, (-20, 21, -20, 11))


def toadstools(k):
    """Red ones with white on them, two or three together."""
    rng = random.Random(80 + k); T = []
    for x, y, h, r in (((-2.6, .6, 7.0, 4.6), (4.0, 1.8, 4.2, 3.1)), ((1.8, 0, 8.4, 4.8), (-4.0, 2.0, 5.0, 3.4), (4.6, 4.0, 2.8, 2.1)), ((-.2, .8, 5.6, 5.2),))[k]:
        T.append(Limb((x, y, 0), (x + .3, y, h), r * .36, r * .28, of="stem", own=rng.random())); T.append(Round((x + .3, y, h - .2), r * .9, r * .84, r * .24, of="gill"))
        # Its white spots lie where one sees them: some low toward us, one on top, a few at its rim.
        spots = [(.20, .10, .24), (-.52, .46, .19), (.30, .62, .22), (.78, .22, .17), (-.18, .90, .15), (-.80, -.10, .16), (.10, -.62, .18)][:7 if r > 4 else 4]; c, w = math.cos(k * 1.3 + x), math.sin(k * 1.3 + x); c, w = (1, 0) if r > 4.4 else (c, w)
        T.append(Round((x + .3, y, h), r, r * .94, r * .86, of="red", above=.02, own=.35, marks=[("dot", (lambda sp, c, w: lambda q, n: np.any([(np.hypot(q[:, 0] - (u * c - v * w), q[:, 1] - (u * w + v * c)) < s) & (q[:, 2] > .05) for u, v, s in sp], axis=0))(spots, c, w))]))
    return see(T + tufts(((-5, 4, 2), (5, 4.6, 2)), 30 + k), STUFF, (-12, 13, -20, 8))


def heap(k):
    """Leaves the wind has brought together."""
    rng = random.Random(95 + k); T = []
    for i in range(70): a, s = rng.uniform(0, 6.283), math.sqrt(rng.random()); x, y = math.cos(a) * 7.2 * s, math.sin(a) * 6.4 * s; T.append(Round((x, y, 3.4 * (1 - s * s) + rng.uniform(.2, .9)), 1.7, 1.1, .35, yaw=rng.uniform(0, 3.14), pitch=rng.uniform(-.5, .5), roll=rng.uniform(-.5, .5), of="leafred" if rng.random() < (.66, .4)[k] else "leafgold", own=rng.random()))
    return see(T, STUFF, (-11, 12, -11, 9))


def things(f, n): return lambda: [sheet(f(k), STUFF) for k in range(n)]


WRITTEN = [("Menhirs", things(menhirs, 5), "Stones that somebody set up, each with a sign on it."), ("FallenMenhirs", things(fallen, 1), "One that has fallen, over two tiles."), ("StoneGates", things(gate, 1), "Two that stand and one across them, three tiles broad."), ("StoneTables", things(table, 1), "The table in the middle, over two tiles."), ("Toadstools", things(toadstools, 3), "Toadstools."), ("LeafHeaps", things(heap, 2), "Leaves in a heap.")]

if __name__ == "__main__":
    exec(compile(open(os.path.join(HERE, "farm.py")).read().split('if __name__ == "__main__":')[1].replace("\n    ", "\n"), "farm.py", "exec"), {"WRITTEN": WRITTEN, "sys": sys})
