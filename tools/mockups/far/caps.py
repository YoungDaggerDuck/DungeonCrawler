# The mushrooms of the Underglow (the owner, 1 January 2027: "I think the big mushrooms in the shroom land can be a little better! A little more plumb and fitting!"; then, of a first round: "I like the "tall" shrooms in the underglow - but the round ball ones
# are maybe too round now - maybe those we go back to old ones? Or something in between?", and of three in between: "mix a b c, (SOME OF EACH). For the tall one, it has "groove shading" but no actual grooves on the buttom! Just add some small here please - very small").
# Thick stalks that swell at their foot, and caps of a few kinds: high and soft, as of cloth, its hem nicked where a fold comes down to it; and broad hats whose edge goes up and down, pleated to a boss, sunk in their middle with the edge rolled over, or flat with
# pale patches. Their light is under them: it shows as a line where the gills look at us, falls on the upper end of the stalk, and gathers at a hem in drops. One with a small one beside it, or three together, as high as trees; the same in little. And puffballs.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/far/caps.py <out.png> [great|middling|puff] [colour]

import math
import os
import random
import sys

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__)); MOCK = os.path.dirname(HERE); sys.path[:0] = [HERE, MOCK]
import numpy as np  # noqa: E402
from brush import field  # noqa: E402
from kit import h, ramp  # noqa: E402
from solid import seen  # noqa: E402
from space import Limb, Round, Stuff, row, see, sheet  # noqa: E402

F = np.float64; Y0 = -6.0
SKIN = dict(blue="#1b2a56 #24407a #30599c #4177b6 #5c97c8 #84b8d8 #b4d8e8", violet="#2c1e54 #40306f #58468f #7462ae #9382c4 #b4a6d8 #d6cdec", teal="#103640 #175052 #216a68 #33897c #55a892 #84c6ac #bce2cc", rose="#431c42 #632c55 #88406c #ab5a82 #c87c98 #dea2b2 #f2ccd2")
PATCH = dict(blue="#7593b8 #98b6d0 #bcd4e2 #dcebf0", violet="#8c80b6 #aca0cf #cdc4e4 #e9e3f2", teal="#6fa69c #94c4b4 #bbdecc #ddf2e6", rose="#b888a0 #d2a8b8 #e8c9d0 #f8e6e8")
GLOW = dict(blue="#4fb4ea #8fe2ff #defbff", violet="#9a72f0 #c8a8ff #f0e4ff", teal="#3fcfa8 #8af6d4 #e0fff4", rose="#f870aa #ffaccc #ffe6ef")
LIT = dict(blue="#4d6ea4 #6fa0d0 #9cd2ee #d6f6ff", violet="#6e5ba8 #947fd0 #bea8f0 #e8dcff", teal="#3f8484 #62b4a4 #94e2c8 #d8ffee", rose="#9a5a8a #c684ac #ecb0cc #ffe0ec")
STEM = "#4f4a70 #6b6690 #8b86ac #aca8c6 #cbc8dc #e6e4ee #faf8fb"


def stuffs(of):
    """What one of a colour is of: its skin, where a fold or a blotch makes it deeper and where a fold or its lip makes it lighter, patches and the shade under them, its light; its stalk, and how much of its light falls there."""
    skin = lambda base, more=3.8, **q: Stuff(SKIN[of], base=base, gain=more, **{**dict(dark=1.1, shut=1.3, vary=.3), **q}); half = [tuple(int(round(a * .55 + b * .45)) for a, b in zip(x, y)) for x, y in zip(row(STEM)[1:5], row(LIT[of]))]
    return dict(skin=skin(.85, 4.0), fold=skin(-.05), mott=skin(.35), lip=skin(1.45, dark=.9, shut=1.0), under=skin(-.9, 3.6, dark=1.0, shut=1.2, vary=.5), patch=Stuff(PATCH[of], base=-.2, gain=3.6, dark=.8, shut=.7, vary=0), glow=Stuff(GLOW[of], base=.2, gain=1.5, dark=.1, shut=.1, shines=True),
                lit=Stuff(LIT[of], base=.9, gain=2.4, dark=.3, shut=.3), dim=Stuff(half, base=.4, gain=2.9, dark=.4, shut=.4), stem=Stuff(STEM, base=.7, gain=3.7, dark=1.0, shut=.9, vary=.2), grain=Stuff(STEM, base=-.1, gain=3.6, dark=1.0, shut=.9, vary=.2))


def spots(seed, many, least, most, low=.05):
    """Places on a dome, as far from each other as they go: (direction, how broad, which way it is uneven)."""
    rng = random.Random(seed); S = []; off = rng.random() * 6.28
    for k in range(many): z = 1 - (k + .35) / many * (1 - low); th = off + k * 2.39996 + rng.uniform(-.25, .25); r = math.sqrt(max(0, 1 - z * z)); S.append((np.array([r * math.cos(th), r * math.sin(th), z]), rng.uniform(least, most) * (1.1 - .25 * k / many), rng.random() * 6.28))
    return S


def cap(c, R, H, seed, above, patches=None, folds=0, own=.5, whole=None, nick=0.):
    """A round of a cap, its edge rolled in under it, with patches on it or so many folds. `whole`: the middle and the size of all of the cap, which is put together of more than one round, so that what lies on it runs over from one to the next. `nick`: how many pixels its hem goes up where a fold comes down to it."""
    c = np.asarray(c, F); size = np.array([R, R * .90, H], F); C0, S0 = whole or (c, size); C0, S0 = np.asarray(C0, F), np.asarray(S0, F); P = spots(seed, *patches) if patches else []
    def unit(q): v = ((c + q * size) - C0) / S0; return v / np.maximum(np.linalg.norm(v, axis=1, keepdims=True), 1e-9)
    def up(q): return ((c + q * size)[:, 2] - C0[2]) / S0[2]
    def on(q, shift=0.):
        u = unit(q); m = np.zeros(len(u), bool)
        for d, r, a in P: e = d + np.array([.50, -.34, -.50]) * shift; e = e / np.linalg.norm(e); t = np.arctan2(u[:, 1] - e[1], u[:, 0] - e[0]); m |= np.arccos(np.clip(u @ e, -1, 1)) < r * (1 + .08 * np.cos(3 * t + a) + .05 * np.cos(5 * t + 2 * a))
        return m
    def run(q): u = unit(q); th = np.arctan2(u[:, 1], u[:, 0]); return np.cos(th * folds + seed + .5 * np.sin(th * 2 + seed)), u[:, 2]
    def hem(q): return nick / H * np.clip((-.10 - run(q)[0]) / .55, 0, 1) if nick else 0.
    def deep(q, n): w, z = run(q); return w < -.50 - .25 * np.clip((z - .3) * 2, 0, 1.6)
    def light(q, n): w, z = run(q); return (w > .45) & (z < .62)
    def lip(q, n): u = unit(q); return (up(q) < above + .30) & (np.cos(np.arctan2(u[:, 1], u[:, 0]) * max(9, int(S0[0] * .9)) + seed) > -.35)
    def mott(q, n): u = unit(q); return field(u[:, 0] * S0[0] * .9 + 60 + seed * 7, u[:, 1] * S0[0] * .9 + 60, 7.5, seed) > .62
    M = [("mott", mott)] + ([("lip", light), ("fold", deep)] if folds else [("lip", lip)]) + ([("under", lambda q, n: on(q, .10) & ~on(q)), ("patch", lambda q, n: on(q))] if P else []) + [("glow", lambda q, n: (up(q) < above + hem(q) + 1.7 / S0[2]) & (q[:, 1] > -.05))]
    return Round(c, R, R * .90, H, of="skin", own=own, marks=M, above=above, wave=hem if nick else None)


def stalk(x, y, top, r0, r1, bend=0., own=.4):
    """A thick stalk that swells at its foot, fibres down it; the light of the gills falls on its upper end."""
    a = np.array([x, y, -1.]); b = np.array([x + bend * .3, y, top * .34]); c = np.array([x + bend, y, top]); r = r0 * .45 + r1 * .55; grain = ("grain", lambda q, n: np.cos(q[:, 1] * r0 * 1.5 + abs(x) * 3.1) < -.72)
    return [Round((x, y, r0 * .30), r0 * 1.10, r0, r0 * .62, of="stem", own=own), Limb(a, b, r0 * 1.02, r, of="stem", own=own, marks=[grain, ("dim", lambda q, n: q[:, 0] > .40), ("lit", lambda q, n: q[:, 0] > .72)]), Limb(b, c, r, r1, of="lit", own=own)]


def bonnet(x, y, z, R, H, seed, folds, own=.5):
    """High and soft, as of cloth, with a hem that stands out, and is nicked where a fold comes down to it."""
    return [cap((x, y, z), R, H * .46, seed, -.36, folds=folds, own=own, nick=1.9 if R > 12 else 1.5 if R > 7 else 1.), cap((x, y - R * .03, z + H * .06), R * .90, H, seed, -.02, folds=folds, own=own, whole=((x, y, z), (R, R * .90, H)))]


class Hat:
    """A broad cap whose edge goes up and down and in and out. How high its skin lies is told for every place of it, by how far out it is and which way; a ray is walked to it in steps of half a pixel."""
    over, share = None, 0.

    def __init__(s, c, R, H, seed, sag=3.2, roll=2.6, boss=(2.2, .22), full=(2.3, .58), wavy=1., folds=0, own=.5, patches=None, deep=.9):
        s.of, s.c, s.R, s.H, s.seed, s.sag, s.roll, s.boss, s.full, s.wavy, s.folds, s.own, s.deep = "skin", np.array(c, F), R, H, seed, sag, roll, boss, full, wavy, folds, own, deep
        s.j = [h(seed, k, 31) * 6.2832 for k in range(5)]; s.P = spots(seed, *patches) if patches else []; s.marks = s.drawn()

    def polar(s, x, y): u, v = x - s.c[0], (y - s.c[1]) / .92; return np.hypot(u, v) + 1e-6, np.arctan2(v, u)
    def edge(s, th): return s.R * (1 + s.wavy * (.035 * np.cos(3 * th + s.j[0]) + .028 * np.cos(5 * th + s.j[1]) + .016 * np.cos(8 * th + s.j[2])))
    def run(s, th): return np.cos(th * s.folds + s.seed + .5 * np.sin(th * 2 + s.seed)) if s.folds else np.cos(th * 5 + s.j[1])
    def hem(s, th): return s.c[2] - s.sag * (.5 + .32 * np.cos(4 * th + s.j[3]) + .18 * np.cos(7 * th + s.j[1])) * s.wavy
    def low(s, q, th): return s.hem(th) - s.roll * np.clip(1 - np.clip(q, 0, 1) ** 6, 0, 1) ** .5

    def top(s, q, th):
        k = np.clip(1 - np.clip(q, 0, 1) ** s.full[0], 0, 1) ** s.full[1]
        return s.hem(th) * (1 - k) + (s.c[2] + s.H) * k + s.boss[0] * np.exp(-(q / s.boss[1]) ** 2) + s.deep * s.run(th) * np.clip((q - .25) / .75, 0, 1) * np.clip(k * 2, 0, 1)

    def inside(s, Q): r, th = s.polar(Q[:, 0], Q[:, 1]); q = r / s.edge(th); return (q < 1) & (Q[:, 2] < s.top(q, th)) & (Q[:, 2] > s.low(q, th))

    def hit(s, P, way):
        big = Round(s.c + np.array([0, 0, s.H * .3]), s.R * 1.12, s.R * 1.08, s.H * 1.05 + s.sag + s.roll + abs(s.boss[0])); q = (P - big.c) @ big.M.T; d = big.M @ way; A = d @ d; B = q @ d; disc = B * B - A * ((q * q).sum(-1) - 1); root = np.sqrt(np.maximum(disc, 0))
        out = np.full(len(P), -1e9); live = np.where(disc > 0)[0]; step = .5 / np.linalg.norm(way); t, end = ((-B + root) / A)[live], ((-B - root) / A)[live]
        while len(live):
            at = s.inside(P[live] + t[:, None] * way)
            if at.any():
                k = live[at]; a, b = t[at], t[at] + step
                for _ in range(5): m = (a + b) / 2; into = s.inside(P[k] + m[:, None] * way); a, b = np.where(into, m, a), np.where(into, b, m)
                out[k] = a
            on = ~at & (t > end); live, t, end = live[on], t[on] - step, end[on]
        return out

    def normal(s, P):
        r, th = s.polar(P[:, 0], P[:, 1]); q = r / s.edge(th); up = P[:, 2] > np.minimum((s.top(q, th) + s.low(q, th)) / 2, s.hem(th)) - .05; e = .35; N = []
        def z(x, y, f): r_, th_ = s.polar(x, y); return f(np.minimum(r_ / s.edge(th_), .999), th_)
        for f, sign in ((s.top, 1), (s.low, -1)):
            n = np.stack([(z(P[:, 0] - e, P[:, 1], f) - z(P[:, 0] + e, P[:, 1], f)) / (2 * e), (z(P[:, 0], P[:, 1] - e, f) - z(P[:, 0], P[:, 1] + e, f)) / (2 * e), np.ones(len(P))], -1) * sign; N.append(n / np.linalg.norm(n, axis=1, keepdims=True))
        return np.where(up[:, None], *N)

    def local(s, P): r, th = s.polar(P[:, 0], P[:, 1]); return np.stack([r / s.edge(th), th, P[:, 2] - s.hem(th)], -1)

    def drawn(s):
        """What is drawn on it, by how far out a place is, which way, and how far over the hem: blotches, pleats, patches, the dark of its pit, and its light."""
        def on(l, shift=0.):
            u = np.stack([l[:, 0] * np.cos(l[:, 1]), l[:, 0] * np.sin(l[:, 1]), np.sqrt(np.clip(1 - l[:, 0] ** 2, 0, 1))], -1); m = np.zeros(len(u), bool)
            for d, r, a in s.P: e = d + np.array([.5, -.34, -.5]) * shift; e = e / np.linalg.norm(e); t = np.arctan2(u[:, 1] - e[1], u[:, 0] - e[0]); m |= np.arccos(np.clip(u @ e, -1, 1)) < r * (1 + .08 * np.cos(3 * t + a) + .05 * np.cos(5 * t + 2 * a))
            return m
        M = [("mott", lambda l, n: field(l[:, 0] * np.cos(l[:, 1]) * s.R * .9 + 60 + s.seed * 7, l[:, 0] * np.sin(l[:, 1]) * s.R * .9 + 60, 7.5, s.seed) > .62)]
        if s.folds: M += [("lip", lambda l, n: (s.run(l[:, 1]) > .50) & (l[:, 0] > .46) & (l[:, 0] < .93)), ("fold", lambda l, n: (s.run(l[:, 1]) < -.58 - .9 * np.clip(.62 - l[:, 0], 0, 1)) & (l[:, 0] > .26))]
        if s.P: M += [("under", lambda l, n: on(l, .10) & ~on(l)), ("patch", lambda l, n: on(l))]
        if s.boss[0] < 0: M += [("fold", lambda l, n: l[:, 0] < .30), ("under", lambda l, n: l[:, 0] < .17)]
        return M + [("glow", lambda l, n: (l[:, 2] < (.60 if s.R > 12 else .12 if s.R > 7 else -.10)) & (np.sin(l[:, 1]) > -.25))]


def pleated(x, y, z, R, H, seed, own=.5):
    """Folds run from a boss in its middle down to its hem."""
    k = R / 22.; return [Hat((x, y, z), R, H * (1 if R > 13 else .82), seed, folds=max(5, int(round(4.6 + R * .29))), sag=5. * k + .9, boss=(2.6 * k + .5, .20), full=(2., .74), own=own, deep=.9 if R > 13 else .7)]


def dish(x, y, z, R, H, seed, own=.5):
    """Its middle has sunk in, and its edge is rolled over."""
    k = R / 22.; return [Hat((x, y, z - .8 * k), R, H * (1.05 if R > 13 else .92), seed, folds=max(6, int(round(3.4 + R * .25))), sag=5.4 * k + .4, roll=3.1 * k + .5, boss=(-7. * k, .36), full=(3.1, .50), wavy=1.2, deep=1.1 * k + .25, own=own)]


def spotted(x, y, z, R, H, seed, own=.5):
    """Flat and smooth, a few pale patches round a low boss."""
    k = R / 22.; return [Hat((x, y, z), R * 1.03, H * .80, seed, sag=5.8 * k + .7, boss=(2.4 * k + .5, .30), full=(2., .80), own=own, patches=(11, .11, .20) if R > 16 else (8, .14, .24) if R > 11 else (5, .22, .32))]


def pair(way, a, b, seeds, flip=1):
    """One of them with a small one at its foot: (how high, how broad, how deep its cap; its stalk, below and above) of each."""
    (z, R, H, r0, r1), (z2, R2, H2, q0, q1, x2, y2) = a, b; return [*stalk(0, 0, z - 1, r0, r1, bend=-.03 * R * flip), *way(-.03 * R * flip, 0, z, R, H, seeds[0]), *stalk(-x2 * flip, y2, z2 - .8, q0, q1, bend=-.08 * x2 * flip, own=.7), *way(-1.09 * x2 * flip, y2, z2, R2, H2, seeds[1], own=.7)]


def three(way, by, seeds):
    """Three together, each (where its foot is, across and toward us; how high, broad and deep; its stalk, below and above; how far it leans)."""
    return [p for (x, y, z, R, H, r0, r1, lean), seed, own in zip(by, seeds, (.5, .6, .3)) for p in (*stalk(x, y, z - .6, r0, r1, bend=lean, own=own), *way(x + lean, y, z, R, H, seed, own=own))]


def tall(k, big):
    """The high soft ones: one with a small one to its right, one higher with one to its left, and two beside each other."""
    if big: return ([*stalk(0, 0, 22, 8.2, 6.4, bend=.6), *bonnet(.6, 0, 23, 18.5, 23, 12, 9), *stalk(14.5, 6.5, 8, 4.4, 3.2, bend=1., own=.7), *bonnet(15.6, 6.5, 8.6, 8.6, 10.4, 25, 7, own=.7)],
                    [*stalk(1, 0, 25, 7.6, 5.8, bend=-.8), *bonnet(.2, 0, 26, 16.6, 25, 15, 8), *stalk(-13.5, 5.5, 10, 4.8, 3.6, bend=-1., own=.7), *bonnet(-14.5, 5.5, 10.8, 9.6, 12.4, 27, 7, own=.7)],
                    [*stalk(-7, -3, 23, 7., 5.4, bend=-1.4), *bonnet(-8.4, -3, 24, 15.2, 21.5, 19, 8), *stalk(9, 3, 15, 6.2, 4.8, bend=1.6, own=.65), *bonnet(10.6, 3, 15.8, 12.6, 16.6, 29, 8, own=.65)])[k]
    return ([*stalk(0, 0, 11, 4.7, 3.7, bend=.4), *bonnet(.4, 0, 11.8, 9.8, 12.2, 55, 7), *stalk(-8.6, 4.4, 4.4, 2.8, 2.1, bend=-.6, own=.7), *bonnet(-9.2, 4.4, 4.9, 5.2, 6.2, 57, 5, own=.7)],
            [*stalk(.6, 0, 12.6, 4.3, 3.3, bend=-.4), *bonnet(.2, 0, 13.4, 8.8, 13, 58, 7), *stalk(8.2, 3.8, 5.4, 3., 2.3, bend=.6, own=.7), *bonnet(8.8, 3.8, 6, 5.8, 7.2, 59, 5, own=.7)],
            [*stalk(-4, -1.6, 11.4, 4., 3.1, bend=-.8), *bonnet(-4.8, -1.6, 12.2, 8.2, 11.2, 62, 7), *stalk(5, 1.6, 7.4, 3.5, 2.7, bend=.9, own=.65), *bonnet(5.9, 1.6, 8, 7., 8.8, 64, 6, own=.65)])[k]


ONE = dict(great=((29.5, 22.5, 12.5, 8.2, 6.0), (8.8, 9.8, 6.4, 4.4, 3.2, 15, 8)), middling=((14, 11.8, 7.0, 4.6, 3.5), (4.8, 6.2, 4.2, 2.9, 2.1, 8.6, 4.4)))
ALL = dict(great=((-5, -2, 31.5, 17.6, 10.4, 7.2, 5.4, -3), (6.4, 1, 17.4, 14.2, 8.6, 6.4, 4.8, 4.6), (-14, 8, 5.4, 7.2, 4.8, 3.6, 2.7, -1)), middling=((-3.4, -1, 15.6, 9.4, 5.8, 4.3, 3.2, -2), (4.6, 1, 8.8, 8.0, 5.0, 3.9, 3.0, 2.4), (-9, 5.4, 3.0, 4.3, 3.0, 2.4, 1.7, -.4)))
# Nine of each: three high ones, one with a small one at its foot of each kind of hat, and three together of each. (Each with the numbers its edge and its pleats are drawn by.)
SEEDS = dict(great=((11, 23), (17, 27), (14, 23), (31, 37, 43), (33, 41, 43), (35, 39, 43)), middling=((51, 53), (59, 53), (55, 53), (61, 63, 69), (67, 63, 69), (65, 63, 69)))
DROPS = dict(great=[((-12, 3), (-9, 5), (-5, 2), (1, 3), (5, 5), (10, 3)), ((-10, 4), (-4, 2), (3, 4), (9, 2)), ((-18, 2), (-11, 4), (-4, 3), (7, 2), (13, 3)), ((-13, 3), (-7, 2), (4, 4), (11, 2)), (), (), ((-16, 2), (-4, 3), (9, 3), (17, 2)), (), ()],
             middling=[((-5, 3), (-1, 2), (5, 3)), ((-4, 2), (3, 3)), ((-8, 2), (-2, 2), (8, 2)), ((-6, 2), (2, 3)), (), (), ((-8, 2), (6, 2)), (), ()])
MANY = 9


def parts(kind, k):
    if k < 3: return tall(k, kind == "great")
    way = (pleated, dish, spotted)[k % 3]; seeds = SEEDS[kind][k - 3]; return pair(way, *ONE[kind], seeds, flip=-1 if k == 4 else 1) if k < 6 else three(way, ALL[kind], seeds)


def hemmed(o):
    """The light along a nicked hem is a line of one pixel that goes up and down with it: deep where a stalk, which is light, is behind it, so that the nicks are seen there too."""
    new = dict(o); STALK = ("stem", "lit", "grain", "dim")
    for (r, c), (s, t, i) in o.items():
        if s != "glow": continue
        below = o.get((r + 1, c), ("", 0, -1)); sides = [o.get((r, c + d), ("", 0, -1))[2] != i and o.get((r - 1, c + d), ("", 0, -1))[2] != i for d in (-1, 1)]
        if below[2] == i and not any(sides):                                # (not its lowest pixel: skin, as what is over it)
            a = r - 1
            while o.get((a, c), ("",))[0] == "glow": a -= 1
            over = o.get((a, c)); new[r, c] = (over[0], over[1], i) if over and over[2] == i else ("skin", 2, i)
        else: new[r, c] = ("glow", 0 if below[0] in STALK else t, i)
    for (r, c), (s, t, i) in o.items():
        if s in STALK and o.get((r - 1, c), ("",))[0] == "glow": new[r, c] = ("lit", 2, i)
    # And over a nick the fold is a tone deeper: what comes down to it is a groove, no stripe.
    low = {}
    for (r, c), (s, t, i) in new.items():
        if s == "glow": low[i, c] = max(r, low.get((i, c), -999))
    for (i, c), r in low.items():
        left, right = (max((low.get((i, c + d * n), -999) for n in (1, 2, 3)), default=-999) for d in (-1, 1)); over = new.get((r - 1, c))
        if left > r and right > r and over and over[2] == i and over[0] != "glow": new[r - 1, c] = ("fold", max(0, over[1] - 1), i)
    return new


def made(kind, k, of):
    U = stuffs(of); big = kind == "great"; P = see(parts(kind, k), U, (-38, 39, -72, 14) if big else (-21, 22, -42, 10), sub=2 if big else 3, far=.8); o = {}
    for (r, c), (s, t, i) in P.items():
        down, side, up, left = (q not in P for q in ((r + 1, c), (r, c + 1), (r - 1, c), (r, c - 1)))
        if s != "glow":
            if s in ("stem", "lit", "grain") and P.get((r - 1, c), ("",))[0] == "glow": s, t = "lit", 3             # (right under its edge)
            if (down or side) and not (up or left): t = max(0, t - 1)
        o[r, c] = (s, t, i)
    if k < 3: o = hemmed(o)
    for x, long in DROPS[kind][k]:
        at = [r for (r, c), v in o.items() if c == x and v[0] == "glow"]
        if not at: continue
        r = min(at)
        while o.get((r + 1, x), ("",))[0] == "glow": r += 1
        for n in range(1, long + 1):
            if o.get((r + n, x), ("",))[0] in ("skin", "lip", "fold", "mott", "patch", "under"): break
            o[r + n, x] = ("glow", 0 if n < long - 1 else 1 if n < long else 2, -1)
    return sheet(o, U)


def great(k, of): return made("great", k, of)
def middling(k, of): return made("middling", k, of)


PUFF = ramp("#564c6c", "#756a8a", "#9a8ea6", "#bfb2be", "#ded2d2", "#f3e9e2", "#fffaf4")
PUFFS = [[(-3.0, 0, 6.2, 4.6, 1), (5.6, 2.8, 4.0, 3.0, 0)], [(.6, -.8, 7.2, 5.2, 1), (-7.2, 2.6, 3.6, 2.7, 0), (7.4, 3.6, 2.9, 2.2, 0)], [(-4.8, .4, 4.8, 3.6, 0), (3.2, -1.6, 5.8, 4.3, 1), (7.6, 3.4, 3.0, 2.3, 0), (-.8, 4.2, 2.8, 2.1, 0)]]


def puff(k):
    """Puffballs: round and pale, as soft as bread, small warts all over them in rows that come together at the top, where the old ones have torn open and what is in them is dark."""
    P = PUFFS[k]
    def parts(x, y, z): return [(x - a, (y - Y0 - b) / .80, z - t * .74, r, t, old) for a, b, r, t, old in P]
    def f(x, y, z):
        d = np.full(np.shape(x), 99.)
        for u, v, w, r, t, old in parts(x, y, z):
            s_ = np.sqrt(u * u + v * v + (w * r / t) ** 2) - r
            if old: hole = np.hypot(u, v) - r * .20 * (1 + .45 * np.cos(5 * np.arctan2(v, u) + k)); s_ = np.maximum(s_, -np.maximum(hole, t * .45 - w))
            d = np.minimum(d, s_)
        return d
    def dress(x, y, z, n):
        t, which = np.zeros(np.shape(x)), np.zeros(np.shape(x), int)
        for m, (u, v, w, r, top, old) in enumerate(parts(x, y, z)):
            on = np.abs(np.sqrt(u * u + v * v + (w * r / top) ** 2) - r) < .6; up = np.arccos(np.clip(w / top, -1, 1)); row = np.floor(up * r / 2.1 + .5); many = np.maximum(3, np.round(6.2832 * np.sin(np.clip(row * 2.1 / r, .2, 3)) * r / 2.3)); a = (np.arctan2(v, u) / 6.2832 + .5 * np.mod(row, 2) / many) * many; wart = (np.abs(np.mod(a, 1) - .5) < .24) & (np.abs(up * r / 2.1 - row) < .26) & (up > .30)
            t = np.where(on & wart, t - 1.15, t)
            if old: rim = np.hypot(u, v) - r * .20 * (1 + .45 * np.cos(5 * np.arctan2(v, u) + k)); t = np.where((rim < 1.1) & (rim > -.2) & (w > 0), t + .7, t); within = (rim < .1) & (w > 0); t = np.where(within, -1.2, t); which = np.where(within, 1, which)
        return t, which
    s = seen(f, 28, 16, 8, 16, [PUFF, ramp("#3a2f4c", "#4a3d5e", "#5e4f72", "#74648a")], dress, fine=4, base=.7, sun=3.9, fill=1.3, close=1.6, shade=.46, cast=False, stride=.7, steps=110); return s


if __name__ == "__main__":
    from crowns import board
    what = sys.argv[2] if len(sys.argv) > 2 else "great"; big = what == "great"; of = sys.argv[3] if len(sys.argv) > 3 else "blue"; L = [(puff(k), .1) for k in range(3)] if what == "puff" else [(globals()[what](k, of), .1) for k in range(MANY)]
    print(board(L, sys.argv[1], ground="/tmp/edit/trees/thread.png", apart=70 if big else 44 if what == "middling" else 26, zoom=4 if big else 5, high=92 if big else 52 if what == "middling" else 32))
