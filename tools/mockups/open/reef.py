# The reef that came up out of the sea (milestone 31, an idea for the islands of the people with tails): nobody has told it. Its weed stands upright and sways, its fans stand open, and what swam in it swims on, in the air. Built in space as the far lands' things are (far/space.py).
#
#   python3 -W ignore tools/mockups/open/reef.py out.png [names]

import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
from space import Hull, Limb, Round, Stuff, drum, see, sheet, stone  # noqa: E402

STUFF = {
    "kelp": Stuff("#1f4038 #2e5c44 #47804a #6ea250 #9cc05c #cfdc84", 1.5, 4.3, 1.2, 1.4, 1.0), "gold": Stuff("#64502e #8a7032 #b2923c #d2b650 #ead67a #f8eca8", 1.4, 4.2, 1.1, 1.3, .9), "stalk": Stuff("#2c4638 #46663e #6c8c48 #98b25c", .8, 3.0, 1.0, 1.2, .5), "bladder": Stuff("#6a7a3c #98a84c #c8cc68 #f0ecaa", 1.0, 2.8, .8, 1.0, .5),
    "violet": Stuff("#3c2a5c #5a3e84 #7c58ac #a47ccc #ccaae4 #ecd8f6", 1.0, 4.0, 1.1, 1.3, .6), "rose": Stuff("#6a2848 #96405e #c25e72 #e4848a #f8b4a8 #ffdccc", 1.0, 4.0, 1.1, 1.3, .6), "amber": Stuff("#6e3424 #9c5028 #cc7632 #eca04a #fac878 #fde8b4", 1.0, 4.0, 1.1, 1.3, .6), "blue": Stuff("#244468 #34649a #4e8ac4 #78b2e0 #acd6f0 #dcf2fa", 1.0, 4.0, 1.1, 1.3, .6),
    "pale": Stuff("#7a6c7c #a08e98 #c4b2b0 #e0d2c8 #f4eadc #fffaf0", 1.0, 4.0, 1.2, 1.4, .5), "stripe": Stuff("#8c5a6c #b47c84 #d4a09c #ecc4b4 #fae2d0", 1.0, 3.6, 1.1, 1.3, .4), "lip": Stuff("#a07a80 #ccA49c #eccabc #fce8da #fffaf2", 1.2, 3.2, 1.0, 1.1, .3),
    "deep": Stuff("#1c2038 #262c48 #343c5c", .5, 1.4, .4, .5, .1), "floor": Stuff("#6c6470 #948a88 #b8aca0", .9, 1.6, .5, .6, .2), "pearl": Stuff("#9cc8e0 #d0ecf6 #f6feff #ffffff", 1.0, 2.0, .2, .2, .1, shines=True), "rim": Stuff("#4c6ca0 #7098c4 #a4c8e0 #d8eef4", .9, 3.0, .8, 1.0, .4),
    "jelly": Stuff("#4a66b8 #6088d4 #7ca8ea #a0c8f8 #c4e2ff", .8, 3.2, .5, .6, .3, shines=True), "string": Stuff("#6c84d4 #94b4f0 #c4e0fc", .9, 1.6, .3, .4, .5, shines=True), "rosejelly": Stuff("#94508e #b86eac #d892c8 #eeb4de #fcd4ee", .8, 3.2, .5, .6, .3, shines=True), "rosestring": Stuff("#b870b4 #dc9cd0 #f8ccec", .9, 1.6, .3, .4, .5, shines=True),
    "tip": Stuff("#6cd8c8 #a8f4e0 #e8fff6", .9, 1.6, .2, .2, .4, shines=True), "root": Stuff("#2c5a64 #3e8088 #5aa8a4 #88ccbc", .9, 3.0, 1.0, 1.2, .5), "pole": Stuff("#4a3a3c #6c5650 #94796a #bc9f88 #dcc6ac", .9, 3.4, 1.1, 1.3, .5), "weed": Stuff("#2a5040 #3e7450 #5e9a58 #90bc68", .9, 3.0, 1.0, 1.2, .8), "brass": Stuff("#6a4428 #98682c #cc9a3c #f0cc5c #fff0a4", .9, 3.3, .9, 1.1, .3),
}


def leaf(x, y, z, a, long, wide, rise=.7, of="kelp", own=.5, n=5, t=.25, face=1.0):
    """A leaf of weed in no wind and no weight: out to the side, and then up; its face to us, so that one sees all of it. Broad in its middle, a point at its end."""
    S = []; dx, dy = math.cos(a), math.sin(a); px, pz = 0., 0.; roll = face if dx >= 0 else -face
    for k in range(n):
        step = long / n; nx, nz = px + step * math.cos(t), pz + step * math.sin(t); f = (k + .5) / n; w = wide * math.sin(math.pi * (.16 + .80 * f)) ** .8 + .2
        S.append(Round((x + dx * (px + nx) / 2, y + dy * (px + nx) / 2, z + (pz + nz) / 2), step * .82, w, .62, yaw=a, pitch=-t, roll=roll, of=of, own=own)); px, pz = nx, nz; t += rise / n * 1.6
    return S


def kelp(k):
    """Weed as tall as a tree: two or three stalks out of one foot, each bent its own way, broad leaves to both sides of them all the way up, each whole and clear of the next."""
    rng = random.Random(20 + k); of = ("kelp", "kelp", "gold", "kelp")[k]; S = [Round((math.cos(a) * 3.2, math.sin(a) * 2.6, .6), 3.4, 1.1, 1.1, yaw=a, of="stalk", own=rng.random()) for a in (.3, 1.4, 2.5, 3.7, 5.0)]
    for i, (lx, high, sway, first) in enumerate((((-4.6, 46, 3.4, 1), (3.6, 62, -3.2, -1)), ((-6.0, 40, -2.6, -1), (.6, 66, 3.6, 1), (7.4, 47, -2.0, 1)), ((-3.6, 58, 3.2, -1), (5.4, 43, -3.0, 1)), ((.8, 61, -3.6, 1), (-6.4, 44, 2.6, -1)))[k]):
        y = (i - .6) * 3.2; pts = []; ph = rng.uniform(0, 6.283); n = max(4, round(high / 8.4))
        for j in range(25): f = j / 24; pts.append((lx * min(1, .2 + f * 1.3) + sway * math.sin(f * 4.0 + ph) * f, y + .8 * math.sin(f * 3 + ph), f * high))
        S += [Limb(a, b, 1.15 - .022 * j, 1.15 - .022 * (j + 1), of="stalk", own=.5) for j, (a, b) in enumerate(zip(pts, pts[1:]))]
        for j in range(n):
            f = (j + .9) / (n + .4); x, yy, z = pts[int(f * 24)]; side = first if j % 2 else -first; a = (0 if side > 0 else math.pi) + side * rng.uniform(-.1, .5); big = 1 - .42 * f
            S += leaf(x, yy + .6, z, a, 15.5 * big * rng.uniform(.92, 1.08), 3.5 * big + .5, rng.uniform(.75, 1.05), of, .2 + .6 * ((j * 2 + i) % 3) / 2, 6, rng.uniform(.0, .3)); S.append(Round((x + side * 1.7, yy + 1.6, z + .3), 1.3, 1.2, 1.4, of="bladder", own=.5))
        x, yy, z = pts[-1]; S += leaf(x, yy, z - 1.4, .5, 9, 2.3, .5, of, .9, 5, 1.0) + leaf(x, yy, z - 1.4, math.pi - .5, 8, 2.1, .5, of, .5, 5, .9)
    return see(S, STUFF, (-26, 27, -84, 8))


def ribbons(k):
    """Low weed, a tile of it: long leaves that stand, each clear of the next."""
    rng = random.Random(50 + k); S = []
    for i, (x, a, long, t) in enumerate(((-3.4, math.pi - .4, 12, 1.15), (3.2, .4, 12, 1.1), (-.8, math.pi - .3, 16, 1.42), (1.4, .5, 15, 1.35), (-4.6, math.pi - .2, 8.5, .75), (4.8, .2, 8, .8), (.2, 1.5, 10, 1.2))): S += leaf(x + rng.uniform(-.5, .5), (i % 3) - 1.0, .4, a, long * rng.uniform(.88, 1.08), 1.9, rng.uniform(.1, .4), ("kelp", "gold")[k % 2], .15 + .7 * (i % 3) / 2, 6, t + rng.uniform(-.1, .1), 1.2)
    return see(S, STUFF, (-13, 14, -24, 7))


def fan(k):
    """A sea fan: one flat tree in one plane, its twigs so close that it is a lattice."""
    of = ("violet", "amber", "rose")[k]; rng = random.Random(30 + k); S = [stone((0, .6, 1.2), 4.6, 3.4, 2.0, 3 + k, of="root")]
    def grow(x, z, a, long, r, n):
        nx, nz = x + math.sin(a) * long, z + math.cos(a) * long; S.append(Limb((x, -.1 * z, z), (nx, -.1 * nz, nz), r, r * .74, of=of, own=.3 + .5 * rng.random()))
        if n: [grow(nx, nz, a * .96 + d + rng.uniform(-.08, .08), long * .84, r * .76, n - 1) for d in ((-.34, .0, .34) if n in (4, 2) else (-.26, .26))]
    grow(0, 1.5, 0, 7.4, 1.75, 4); [grow(0, 4.5, s * .95, 6.0, 1.35, 3) for s in (-1, 1)]
    return see(S, STUFF, (-22, 23, -46, 7))


def horns(k):
    """A coral like antlers, light at its ends."""
    of = ("pale", "blue", "rose")[k]; rng = random.Random(44 + k); S = [stone((0, 0, 1.2), 5.2, 4.0, 2.2, 8 + k, of=of)]
    def grow(x, y, z, a, e, long, r, n):
        q = (x + math.cos(a) * math.cos(e) * long, y + math.sin(a) * math.cos(e) * long, z + math.sin(e) * long); S.append(Limb((x, y, z), q, r, r * .86, of=of, own=.3 + .5 * rng.random()))
        if n: [grow(*q, a + d + rng.uniform(-.3, .3), min(1.5, e + rng.uniform(-.1, .35)), long * .82, r * .84, n - 1) for d in (-.75, .75)]
        else: S.append(Round(q, r * .96, r * .96, r * 1.05, of="lip", own=.9))
    for i in range(6): a = 6.283 * i / 6 + .3; grow(math.cos(a) * 1.6, math.sin(a) * 1.3, 2.0, a, .72, 6.4, 1.55, 2)
    return see(S, STUFF, (-18, 19, -28, 9))


def plates(k):
    """A coral like a table: plates on one foot, one over another."""
    of, lip = (("violet", "rose"), ("amber", "pale"))[k]; S = [Limb((0, 0, 0), (0, 0, 12), 3.0, 2.2, of=of, own=.3)]
    for z, r, x, y in ((6.0, 9.4, -2.6, 1.6), (10.0, 7.6, 3.6, -1.0), (14.2, 8.6, -.6, -1.6)): S += [Round((x, y, z), r, r * .92, 1.5, of=of, own=.5), Round((x, y, z + .35), r * .86, r * .78, 1.5, of=lip if z > 12 else of, own=.8)]
    return see(S, STUFF, (-15, 16, -26, 10))


def anemone(k):
    """It holds all its arms up, and the ends of them shine."""
    rng = random.Random(60 + k); S = [Round((0, 0, 1.6), 5.4, 4.8, 3.0, of=("root", "violet")[k], own=.5)]
    for ring, n, r, h in ((0, 12, 4.6, 6.6), (1, 9, 2.9, 8.8), (2, 5, 1.2, 10.2)):
        for i in range(n): a = 6.283 * (i + .4 * ring) / n + rng.uniform(-.1, .1); b = (math.cos(a) * r, math.sin(a) * r * .9, 2.6); t = (math.cos(a) * r * 1.75, math.sin(a) * r * 1.6, h + rng.uniform(-.6, .8)); S += [Limb(b, t, 1.0, .85, of=("root", "violet")[k], own=.5 + .4 * (i % 2)), Round(t, 1.15, 1.15, 1.15, of="tip" if k == 0 else "rosestring", own=rng.random())]
    return see(S, STUFF, (-13, 14, -18, 9))


def lamp(k=0):
    """A shell that stands open, and in it a pearl that gives light: what they have where we have torches."""
    S = [stone((0, 1.0, 1.0), 7.0, 5.0, 1.8, 5, of="root")]
    def ribbed(q, n): return np.sin(np.arctan2(q[:, 1], q[:, 0]) * 9) > .1
    for i in range(9): a = math.pi * (i + .5) / 9; S.append(Limb((0, -3.4, 4.0), (math.cos(a) * 9.4, -3.6 - 1.4 * math.sin(a), 4.6 + math.sin(a) * 11.0), 1.5, 2.3, of="pale", own=.25 + .6 * (i % 2)))
    for i in range(9): a = math.pi * (i + .5) / 9; S.append(Limb((0, -2.6, 3.0), (math.cos(a) * 9.0, -2.0 + math.sin(a) * 8.4, 3.4 + 1.5 * (1 - math.sin(a))), 1.4, 2.0, of="stripe", own=.25 + .6 * (i % 2)))
    S.append(Round((0, .2, 7.4), 3.6, 3.5, 3.5, of="pearl")); return see(S, STUFF, (-14, 15, -24, 9))


def jelly(k):
    """One that swims in the air over there, its bell lit from in it. Its foot is its shade on the ground."""
    of, st = (("jelly", "string"), ("rosejelly", "rosestring"))[k % 2]; z = 24 + 2 * (k // 2); S = [Round((0, 0, z), 6.6, 6.2, 6.0, of=of, above=-.12, own=.5, marks=[(st, lambda q, n: (np.sin(np.arctan2(q[:, 1], q[:, 0]) * 8) > .80) & (q[:, 2] < .74))]), Round((0, 0, z - .6), 7.2, 6.7, 1.6, of=of, own=.2)]; rng = random.Random(70 + k)
    for i in range(9): a = 6.283 * i / 9; r = 4.9; x, y = math.cos(a) * r, math.sin(a) * r * .9; p = rng.uniform(0, 6); pts = [(x + 1.0 * math.sin(p + j * 1.1), y, z - 1 - j * 2.3) for j in range(rng.choice((4, 5, 6)))]; S += [Limb(a_, b_, .58, .48, of=st, own=rng.random()) for a_, b_ in zip(pts, pts[1:])]
    for i in range(4): a = 6.283 * i / 4 + .4; S.append(Limb((math.cos(a) * 1.8, math.sin(a) * 1.6, z - 1), (math.cos(a) * 1.4, math.sin(a) * 1.4, z - 9), 1.2, .5, of=of, own=.9))
    return see(S, STUFF, (-11, 12, -36, 6))


def house(k=0):
    """Where they live: a shell as large as a room, set down with its point up, and a way in cut where it was widest. Three tiles broad, two deep."""
    S = []; whorls = ((15.5, 21.5, 19.0), (28.5, 17.0, 13.0), (38.5, 12.6, 9.4), (46.2, 8.8, 7.0), (52.0, 5.6, 5.0), (56.6, 3.0, 4.2)); tone = ("pale", "stripe")
    def banded(q, n): return np.sin(np.arctan2(q[:, 1], q[:, 0]) * 3 + q[:, 2] * 5.2) > .74
    S.append(Round((0, -4, 8), 23.0, 19.0, 15.0, of="pale", own=.45, marks=[("stripe", banded)]))
    for i, (z, r, h) in enumerate(whorls[1:]): S.append(Round((-.9 * (i + 1) * .5, -4 - .5 * i, z - 5), r, r * .86, h, of="pale", own=.4 + .14 * (i % 2), marks=[("stripe", banded)]))
    S += [Limb((-4.0, -6.4, 51), (-4.6, -6.6, 58.5), 2.0, .5, of="lip", own=.9)]
    for i in range(7): a = 2.2 + 6.283 * i / 7; S.append(Limb((math.cos(a) * 17.6, -4 + math.sin(a) * 14.6, 21.0), (math.cos(a) * 22.0, -4 + math.sin(a) * 18.2, 27.0), 2.0, .5, of="lip", own=.7)) if not (1.1 < a % 6.283 < 2.1) else None
    # The way in: its edge stands out and is thick; within it goes back, its floor light where one steps in and the rest in the dark.
    arch = [(-8.4, 13.6, 0), (-8.9, 14.6, 6), (-7.6, 14.9, 12.0), (-4.2, 14.2, 16.4), (0, 13.8, 18.0), (4.2, 14.2, 16.4), (7.6, 14.9, 12.0), (8.9, 14.6, 6), (8.4, 13.6, 0)]; S += [Limb(a, b, 2.5, 2.5, of="lip", own=.5 + .3 * (i % 2)) for i, (a, b) in enumerate(zip(arch, arch[1:]))]
    P = see(S, STUFF, (-28, 29, -76, 16))
    for r in range(-10, 16):
        for c in range(-7, 8):
            h = 8.6 - r                                                          # (how high over the sill a pixel of the opening is)
            if (r, c) in P and P[r, c][0] == "lip": continue
            if -1 <= h < 16.4 - .16 * c * c - (0 if abs(c) < 5 else 1.5): P[r, c] = ("floor", 2 if h < 1.5 else 1, 0) if h < 3.4 - .03 * c * c else ("deep", 2 if h < 5.2 else 1 if h < 9 else 0, 0)
    return P


def totem(k=0):
    """A pole with what they are proud of on it: a great jaw, a pearl, weed hung from a bone."""
    S = [stone((0, 0, 1.0), 4.6, 3.6, 1.9, 2, of="root"), Limb((0, 0, 0), (.4, 0, 34), 1.35, 1.1, of="pole"), Limb((-8.6, .4, 26.6), (8.8, .4, 27.6), 1.1, 1.0, of="pale", own=.7), Round((.4, 0, 37.4), 2.6, 2.5, 2.6, of="pearl")]
    S += [Limb((.4, .2, 34), (-4.4, .4, 38.8), 1.0, .5, of="brass"), Limb((.4, .2, 34), (5.2, .4, 38.8), 1.0, .5, of="brass")]; rng = random.Random(4)
    for x in (-7.8, -6.0, -4.2, 4.6, 6.4, 8.0): n = rng.uniform(9, 15); S.append(Limb((x, .8, 27), (x + rng.uniform(-.8, .8), 1.0, 27 - n), .95, .55, of="weed", own=rng.random()))
    S += [Round((0, 1.6, 20.6), 3.9, 2.0, 3.0, of="pale", own=.6, marks=[("deep", lambda q, n: (np.hypot(np.abs(q[:, 0]) - .46, q[:, 2] - .1) < .27) & (n[:, 1] > .1))]), Limb((-2.6, 2.0, 18.4), (-4.8, 2.6, 15.0), .8, .35, of="pale"), Limb((2.6, 2.0, 18.4), (4.8, 2.6, 15.0), .8, .35, of="pale")]
    return see(S, STUFF, (-13, 14, -46, 7))


def star(k):
    """A star, flat on the sand."""
    of = ("amber", "violet", "rose")[k]; S = [Round((0, 0, .8), 2.2, 2.0, 1.2, of=of)] + [Limb((0, 0, .9), (math.cos(a) * 5.6, math.sin(a) * 6.4, .6), 1.6, .6, of=of, own=.3 + .1 * i) for i, a in enumerate([.3 + k + 6.283 * j / 5 for j in range(5)])]; return see(S, STUFF, (-9, 10, -7, 8))


def things(f, n): return lambda: [sheet(f(k), STUFF) for k in range(n)]


WRITTEN = [("KelpTrees", things(kelp, 4), "Weed as tall as a tree."), ("KelpTufts", things(ribbons, 4), "Low weed."), ("SeaFans", things(fan, 3), "Sea fans."), ("HornCorals", things(horns, 3), "Corals like antlers."), ("PlateCorals", things(plates, 2), "Corals like tables."), ("Anemones", things(anemone, 2), "Their ends shine."),
           ("PearlLamps", things(lamp, 1), "A shell with a pearl that gives light."), ("Jellies", things(jelly, 4), "They swim in the air over there."), ("ShellHouses", things(house, 1), "A shell as large as a room, three tiles broad and two deep."), ("ReefTotems", things(totem, 1), "A pole with what they are proud of."), ("SeaStars", things(star, 3), "Stars on the sand.")]

if __name__ == "__main__":
    exec(compile(open(os.path.join(HERE, "farm.py")).read().split('if __name__ == "__main__":')[1].replace("\n    ", "\n"), "farm.py", "exec"), {"WRITTEN": WRITTEN, "sys": sys})
