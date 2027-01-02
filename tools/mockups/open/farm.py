# What grows and stands on an old farm (milestone 31, the small places): pumpkins and melons on their vines, maize, wheat, a scarecrow, bales of hay, crates, a well and a barrow. Built in space as the far lands' things are (far/space.py).
#
#   python3 -W ignore tools/mockups/open/farm.py out.png        all of it, enlarged

import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
from space import Hull, Limb, Round, Stuff, drum, see, sheet  # noqa: E402

STUFF = {
    "pumpkin": Stuff("#7e3320 #a54824 #c96228 #e0802e #f0a043 #f9c068", 1.2, 4.0, 1.2, 1.5, .5), "rib": Stuff("#6c2c20 #8c3a22 #ac5024 #c66c2a #dc8c38", .8, 3.6, 1.2, 1.4, .3), "stalk": Stuff("#4a4a28 #6a6a34 #8e9046 #b4b860 #d4d684", .8, 3.6, 1.1, 1.3, .6),
    "vine": Stuff("#2c4a2c #3e6434 #54803e #6e9c4a #90b860", .9, 3.4, 1.0, 1.2, .8), "leaf": Stuff("#264a30 #346238 #487c42 #62984c #84b45c #a8cc78", .8, 4.4, 1.3, 1.5, 1.1), "bloom": Stuff("#b8742a #e0a038 #f6c850 #ffe68a", .8, 3.0, .8, .9, .5),
    "melon": Stuff("#1f4230 #2a5838 #387044 #4c8850 #68a05c #8cba74", 1.0, 4.0, 1.2, 1.5, .4), "stripe": Stuff("#4c7c48 #689a56 #8cb868 #b0d082 #cce4a0", .9, 3.5, 1.1, 1.3, .3), "flesh": Stuff("#a8303c #cc4450 #e8626a #f88a88", 1.2, 2.2, .8, .8, .3), "rind": Stuff("#b8d48c #d8ecb0 #f0f8d4", 1.0, 1.4, .8, .8, .2),
    "maize": Stuff("#2e5230 #3e6c38 #54883f #70a44a #92bc5c #b6d47c", .9, 4.2, 1.2, 1.4, 1.0), "cob": Stuff("#a86c24 #d09630 #ecbc46 #fadc74 #fff0a8", 1.0, 3.2, .9, 1.1, .4), "silk": Stuff("#7c4c34 #a86c44 #cc9460 #e8bc88", .9, 2.8, .8, 1.0, .6), "tassel": Stuff("#8c6c34 #b49048 #d4b464 #ecd48c", .8, 3.0, .8, 1.0, .8),
    "straw": Stuff("#7c5a2c #a47c3c #c8a04e #e2c068 #f2d88c #fcecb4", 1.0, 4.0, 1.2, 1.5, .8), "ear": Stuff("#8c6428 #b88838 #daac4c #f0cc6c #fce498", 1.0, 3.6, 1.0, 1.2, .7), "sack": Stuff("#7c6248 #a08464 #c0a480 #d8c09c #ecdabc", 1.1, 3.6, 1.1, 1.4, .3),
    "coat": Stuff("#2c3a54 #3c5072 #506a90 #6a88ac #8caac8", 1.0, 3.6, 1.2, 1.5, .4), "patch": Stuff("#8c3c34 #b0544a #cc7464 #e49c88", .9, 2.8, .9, 1.1, .3), "hat": Stuff("#6c4a28 #94683a #b88c50 #d4ac6c #e8cc90", 1.0, 3.6, 1.1, 1.4, .3), "band": Stuff("#7c2c30 #a44440 #c86458", .8, 2.2, .7, .8, .2),
    "wood": Stuff("#4c3428 #6c4c36 #8c6848 #ac8860 #c8a880 #dec6a0", 1.0, 3.9, 1.2, 1.5, .8), "dark": Stuff("#3c2c28 #523c32 #6c5040 #886850", .8, 2.8, 1.0, 1.2, .5), "iron": Stuff("#3a3c48 #52566a #6e7488 #9098a8 #b8c0cc", .9, 3.5, 1.1, 1.3, .3),
    "stone": Stuff("#4c4c58 #666674 #828290 #a0a0ac #bcbcc4 #d6d6da", 1.1, 4.0, 1.2, 1.6, .9), "roof": Stuff("#4c2e30 #663c38 #825044 #9c6854 #b48468 #c8a084", .7, 3.7, 1.2, 1.5, .5), "seam": Stuff("#3c262a #4c2e30 #603a36 #744a40", .5, 2.2, .8, 1.0, .5), "deep": Stuff("#1c3444 #24485c #305f74 #4c8494", .6, 1.6, .5, .5, .1), "glint": Stuff("#8cc4cc #d4f0ec", .5, .8, .2, .2, .1),
    "apple": Stuff("#7c2430 #a83438 #cc4c44 #e87460 #f8a488", 1.1, 3.4, 1.0, 1.2, .5), "pear": Stuff("#6c7430 #94a03c #bcc454 #dce07c", 1.1, 2.9, .9, 1.1, .4), "earth": Stuff("#4a342a #5e4434 #745642 #8c6c52", .9, 2.8, 1.0, 1.1, .6), "black": Stuff("#2a2226 #3c3236", .5, .7, .2, .2, .1),
}


def pumpkin(x, y, r, seed=0, lie=0., tall=.80, ribs=8):
    """A pumpkin: lobes side by side round its stalk, so that it has grooves where they meet."""
    rng = random.Random(seed); S = []; z = r * tall * .92
    for k in range(ribs):
        a = 6.283 * k / ribs + .2 + seed; S.append(Round((x + math.cos(a) * r * .42, y + math.sin(a) * r * .42, z), r * .60, r * .40, r * tall, yaw=a, of="pumpkin", own=.35 + .3 * (k % 2)))
    S += [Limb((x, y, z + r * tall * .66), (x + .6 + lie, y - .2, z + r * tall + 1.7), 1.05, .8, of="stalk"), Limb((x + .6 + lie, y - .2, z + r * tall + 1.7), (x + 2.2 + lie, y + .5, z + r * tall + 2.5), .8, .65, of="stalk")]; return S


def leafed(x, y, a, size=3.6, z=2.4, up=.25, own=.5):
    """A broad leaf on a stalk, lying on the air a little over the ground: two halves that fall to each side of its rib."""
    dx, dy = math.cos(a), math.sin(a); px, py = -dy, dx
    return [Round((x + px * size * .36, y + py * size * .36, z), size, size * .62, .75, yaw=a, pitch=-up, roll=.38, of="leaf", own=own), Round((x - px * size * .36, y - py * size * .36, z), size, size * .62, .75, yaw=a, pitch=-up, roll=-.38, of="leaf", own=own - .2)]


def vine(pts, r=.75):
    return [Limb((*a, .8), (*b, .8), r, r, of="vine") for a, b in zip(pts, pts[1:])]


def pumpkins(k):
    P = [
        pumpkin(0, .5, 6.3, 0) + vine([(-7.4, 4), (-5, 1), (-1, -5), (6.5, -5.4)]) + leafed(-5.6, -4.2, 2.6, 3.7, 3.2, own=.7) + leafed(6.2, -4.4, .5, 3.3, 2.8, own=.4),
        pumpkin(-3.2, 2.2, 4.3, 1) + pumpkin(4.0, -2.6, 3.5, 2, -.8) + vine([(-7, -3), (-2.6, -4.6), (4, -5.6), (7.4, -1)]) + leafed(-4.4, -5.2, 2.3, 3.5, 3.0, own=.7) + leafed(4.8, 3.6, .7, 3.3, 2.0, own=.5),
        pumpkin(2.4, .4, 5.2, 3, tall=.98) + vine([(-7.4, 3.4), (-4, 0), (0, -5)]) + leafed(-4.6, 2.6, 2.8, 3.8, 2.4, own=.75) + leafed(-3.6, -4.2, 2.2, 3.4, 3.2, own=.45),
        vine([(-7.4, 1), (-3, 2.6), (2, .6), (7.4, 2.4)]) + leafed(-4.8, -1.2, 2.5, 3.9, 3.4, own=.7) + leafed(1.4, 3.8, .6, 3.6, 2.4, own=.4) + leafed(5.0, -2.4, .2, 3.6, 3.2, own=.6) + leafed(-1.0, -4.0, 1.9, 3.2, 3.6, own=.9) + [Round((-.6, .8, 3.2), 1.9, 1.6, 1.1, of="bloom"), Limb((-.6, .8, 1), (-.6, .8, 3), .5, .5, of="vine")] + pumpkin(5.4, 3.6, 2.1, 4),
        pumpkin(-.6, 1.6, 5.4, 5, .5, .70) + vine([(-7.4, -2), (-2, -5.4), (4, -4.6), (7.4, -6)]) + leafed(4.8, -3.2, .5, 3.9, 3.2, own=.7) + leafed(-5.6, 5.0, 2.7, 2.9, 1.8, own=.5),
    ][k]
    return see(P, STUFF, (-11, 12, -20, 9))


def melon(x, y, a, b, h, yaw, seed=0):
    """A long melon with stripes that run from end to end, each ragged."""
    def stripes(q, n):
        import numpy as np; w = np.arctan2(q[:, 1], q[:, 2]); return np.sin(w * 8.5 + .8 * np.sin(q[:, 0] * 6 + seed) + seed * 1.7 + .9) > .62
    return [Round((x, y, h * .94), a, b, h, yaw=yaw, of="melon", own=.5, marks=[("stripe", stripes)]), Limb((x - math.cos(yaw) * a * .96, y - math.sin(yaw) * a * .96, h), (x - math.cos(yaw) * (a + 2), y - math.sin(yaw) * (a + 2) - .8, h + .6), .6, .5, of="stalk")]


def melons(k):
    P = [
        melon(.6, .8, 7.0, 5.0, 4.9, .25, 0) + vine([(-7.4, -3), (-3, -5), (5, -5.4)]) + leafed(-5.0, -4.4, 2.5, 3.4, 3.0, own=.7) + leafed(5.4, -4.6, .6, 3.2, 2.8, own=.45),
        melon(-2.6, 2.2, 5.2, 4.1, 4.1, -.4, 1) + melon(4.4, -3.0, 4.2, 3.4, 3.4, .5, 2) + vine([(-7, -3), (-1, -5), (6, -6.4)]) + leafed(-5.2, -4.0, 2.4, 3.3, 3.0, own=.7) + leafed(5.0, 3.8, .5, 3.0, 2.0, own=.5),
        vine([(-7.4, 1), (-2, 2.4), (3, .4), (7.4, 2)]) + leafed(-4.4, -1.2, 2.4, 3.8, 3.4, own=.7) + leafed(1.2, 4.0, .7, 3.4, 2.2, own=.4) + leafed(5.0, -1.8, .1, 3.5, 3.0, own=.6) + melon(-.6, .2, 3.2, 2.5, 2.4, .3, 3) + [Round((3.2, 1.4, 2.8), 1.6, 1.4, 1.0, of="bloom")],
    ][k]
    return see(P, STUFF, (-11, 12, -18, 9))


def blade(x, y, z, a, long, wide, droop, of="maize", own=.5, n=5):
    """A long leaf that goes up out of a stalk and hangs over: pieces one behind the other, each flatter than it is broad."""
    S = []; dx, dy = math.cos(a), math.sin(a); px, pz = 0., 0.; t = 1.05
    for k in range(n):
        step = long / n; nx, nz = px + step * math.cos(t), pz + step * math.sin(t); w = wide * (1 - (k / n) ** 1.6) * (.72 if k == 0 else 1) + .28
        S.append(Round((x + dx * (px + nx) / 2, y + dy * (px + nx) / 2, z + (pz + nz) / 2), step * .72, w, .55, yaw=a, pitch=-t, of=of, own=own)); px, pz = nx, nz; t -= droop / n * (1 + .5 * k)
    return S


def corn(k):
    """Maize: two or three stalks, as high as somebody and a half, with cobs in their husks."""
    rng = random.Random(40 + k); S = []
    for x, y, h in (((-3.2, -1.6, 26), (3.4, 1.8, 24)), ((-.4, 1.2, 27), (-5.0, -2.6, 22), (4.8, -2.4, 24)), ((-3.6, 1.8, 25), (3.2, -1.8, 27)))[k]:
        S.append(Limb((x, y, 0), (x + .5, y, h), 1.05, .7, of="maize", own=.3)); a = rng.uniform(0, 6.283)
        for i in range(6):
            z = 3.4 + i * (h - 8) / 5.6; q = a + i * 2.5 + rng.uniform(-.3, .3); S += blade(x, y, z, q, rng.uniform(8.0, 10.0) * (1 - .05 * i), 1.35, 2.3, own=.3 + .12 * i)
        side = 1 if rng.random() < .5 else -1
        for zz, sd in ((h * .46, side), (h * .62, -side)):
            S += [Round((x + sd * 2.0, y + 1.3, zz), 3.3, 1.45, 1.45, yaw=0 if sd > 0 else 3.1416, pitch=-1.15, of="cob", own=.5), Round((x + sd * 1.5, y + .9, zz - 1.5), 2.6, 1.6, 1.5, yaw=0 if sd > 0 else 3.1416, pitch=-1.05, of="maize", own=.9), Limb((x + sd * 3.2, y + 1.8, zz + 3.0), (x + sd * 4.0, y + 2.0, zz + 4.2), .5, .4, of="silk")]
        S += [Limb((x + .5, y, h - 1), (x + .5 + dx, y + dy, h + 4.4 - abs(dx) * .4), .5, .42, of="tassel") for dx, dy in ((0, 0), (-1.9, .6), (1.9, .4), (-.9, -1.4), (1.1, 1.6))]
    return see(S, STUFF, (-15, 16, -38, 8))


def wheat(k):
    """A tile of wheat: so many ears, each bent its own way, and all a little the same way."""
    rng = random.Random(70 + k); S = []
    for i in range(26):
        x, y = rng.uniform(-7.2, 7.2), rng.uniform(-6.6, 5.4); h = rng.uniform(10.5, 14.0); bx, by = 1.5 + rng.uniform(-.9, 1.0), rng.uniform(-.7, .9)
        S.append(Limb((x, y, 0), (x + bx * .55, y + by * .5, h), .55, .45, of="straw", own=rng.random())); S.append(Round((x + bx * 1.0, y + by, h + 1.5), 2.35, .95, .95, yaw=math.atan2(by, bx), pitch=-1.05, of="ear", own=rng.random()))
    return see(S, STUFF, (-12, 13, -24, 7))


def scarecrow(k=0):
    """Somebody of straw in somebody's old coat: a sack for a head, a hat with a broken brim; and a bird that is not afraid of him."""
    S = [Limb((0, 0, 0), (0, 0, 26), 1.1, 1.0, of="wood"), Limb((-11.4, .4, 20.4), (11.4, -.2, 21.4), .95, .95, of="wood"),
         Round((0, 0, 15.4), 4.5, 3.4, 5.9, of="coat", marks=[("patch", lambda q, n: (abs(q[:, 0] + .42) < .24) & (abs(q[:, 2] + .30) < .24) & (n[:, 1] > .2)), ("dark", lambda q, n: (abs(q[:, 0]) < .09) & (n[:, 1] > .35))]),
         Limb((-3.4, .2, 19.6), (-9.4, .5, 20.0), 2.2, 2.0, of="coat", own=.7), Limb((3.4, .2, 19.6), (9.4, 0, 20.6), 2.2, 2.0, of="coat", own=.3), Round((0, .8, 20.4), 3.9, 3.0, 1.5, of="band"),
         Round((.3, .9, 24.8), 4.3, 4.0, 4.3, of="sack"), drum((.3, -2.0, 28.0), 6.2, .9, of="hat", n=14), drum((.3, -2.2, 28.6), 3.8, 3.7, of="hat", n=12, lean=.16), drum((.3, -2.2, 28.8), 3.95, 1.1, of="band", n=12)]
    rng = random.Random(5)
    for sx in (-1, 1):
        for i in range(5): S.append(Limb((sx * 10.2, .2, 20.4 + .5 * (sx > 0)), (sx * (13.2 + rng.uniform(-.8, 1.2)), rng.uniform(-1.4, 2.2), 20.0 + rng.uniform(-3.0, 2.4)), .55, .4, of="straw", own=rng.random()))
    for i in range(9): a = rng.uniform(-3.4, 3.4); S.append(Limb((a * .8, 1.2, 10.8), (a * 1.25, 1.6 + rng.uniform(-.4, .8), 7.0 + rng.uniform(-1.2, .8)), .6, .42, of="straw", own=rng.random()))
    P = see(S, STUFF, (-17, 18, -38, 6))
    for (r, c) in ((-25, -2), (-25, 2), (-24, -2), (-24, 2)): P[r, c] = ("black", 0, 0)
    for c in (-1, 0, 1, 2): P[-21, c] = ("sack", 0, 0)
    return P


def bale(k=0):
    """A round bale, its end toward us: straw wound about itself, and two cords round it."""
    import numpy as np; yaw = (1.571, 1.16)[k]; d = np.array([math.cos(yaw), math.sin(yaw), 0]); R = 7.9; S = []
    def wound(q, n): r = np.hypot(q[:, 1], q[:, 2]); a = np.arctan2(q[:, 1], q[:, 2]); return (q[:, 0] > 0) & (np.abs(n @ d) > .7) & (((r * R + a * .46) % 2.9) < 1.0)
    for i in range(9): c = d * (-7.6 + 1.9 * i); S.append(Hull((c[0], c[1], R * .97), [(d, 1.0), (-d, 1.0)] + [((-d[1] * math.cos(t), d[0] * math.cos(t), math.sin(t)), R - (.35 if i % 2 else 0)) for t in [6.283 * j / 22 for j in range(22)]], "band" if i in (2, 6) else "straw", None, 0., .25 + .5 * ((i * 5) % 3) / 2))
    end = S[-1]; end.marks = [("ear", lambda q, n: (n @ d > .7) & ((np.hypot(q @ np.array([-d[1], d[0], 0]), q[:, 2]) + .46 * np.arctan2(q[:, 2], q @ np.array([-d[1], d[0], 0]))) % 2.9 < 1.15))]
    rng = random.Random(8 + k)
    for i in range(9): x = rng.uniform(-8, 8); y = 8.6 + rng.uniform(0, 1.6); S.append(Limb((x, y, .5), (x + rng.uniform(-2, 2), y + rng.uniform(-.8, .8), .4), .5, .4, of="straw", own=rng.random()))
    return see(S, STUFF, (-15, 16, -26, 10))


def box(c, a, b, h, of='wood', own=.5, marks=None, turn=0.):
    cs, sn = math.cos(turn), math.sin(turn); return Hull(c, [((cs, sn, 0), a), ((-cs, -sn, 0), a), ((-sn, cs, 0), b), ((sn, -cs, 0), b), ((0, 0, 1), h), ((0, 0, -1), h)], of, None, 0., own, marks)


def crate(k):
    """A crate of slats, heaped with apples, with pears, or with small pumpkins."""
    rng = random.Random(20 + k); slats = [("dark", lambda q, n: (abs(n[:, 2]) < .5) & (((q[:, 2] + 3.5) % 2.5) < .85))]
    S = [box((0, 5.0, 3.6), 6.9, .7, 3.5, own=.5, marks=slats), box((0, -5.0, 3.6), 6.9, .7, 3.5, own=.4, marks=slats), box((-6.3, 0, 3.6), .7, 5.0, 3.5, own=.6), box((6.3, 0, 3.6), .7, 5.0, 3.5, own=.3), box((0, 0, 2.4), 6.0, 4.6, 1.9, of="dark")] + [box((sx * 6.3, sy * 5.0, 3.9), 1.0, 1.0, 3.9, own=.9) for sx in (-1, 1) for sy in (-1, 1)]
    if k == 2:
        for x, y, r, n in ((-2.9, 1.0, 3.1, 7), (3.0, -.6, 3.3, 8)):
            for s in pumpkin(x, y, r, n): S.append(Round(s.c + [0, 0, 4.0], *s.size, yaw=math.atan2(s.axes[0][1], s.axes[0][0]), of="pumpkin", own=s.own) if isinstance(s, Round) else Limb(s.p + [0, 0, 4.0], s.q + [0, 0, 4.0], s.r0, s.r1, of=s.of))
    else:
        for x, y, z in ((-4.1, 2.6, 6.2), (0, 2.8, 6.4), (4.1, 2.5, 6.2), (-4.2, -2.4, 6.2), (-.1, -2.6, 6.4), (4.2, -2.3, 6.2), (-2.1, .3, 8.5), (2.1, .2, 8.6)):
            S += [Round((x, y, z), 2.25, 2.2, 2.2, of=("apple", "pear")[k] if rng.random() < .86 else ("pear", "apple")[k], own=rng.random())]
    return see(S, STUFF, (-11, 12, -18, 9))


def well(k=0):
    """A well over two tiles each way: a ring of stones, water far down in it, a roof on two posts, and a bucket on its rim."""
    S = []; rng = random.Random(3)
    for ring, z in ((0, 2.7), (1, 7.2)):
        for i in range(13): a = 6.283 * (i + .5 * ring) / 13; S.append(Round((11.6 * math.cos(a), -2 + 10.6 * math.sin(a), z), 3.5, 2.5, 2.75, yaw=a + 1.571, of="stone", own=rng.random()))
    S.append(drum((0, -2, 0), 9.6, 3.0, of="deep", n=18))
    for sx in (-1, 1): S += [Limb((sx * 11.6, -2, 8), (sx * 11.6, -2, 29), 1.35, 1.25, of="wood", own=.5 + .2 * sx)]
    S += [Limb((-11.6, -2, 23.6), (11.6, -2, 23.6), 1.2, 1.2, of="wood"), Limb((0, -2, 23), (0, -2, 12), .5, .5, of="sack"), Round((0, -2, 23.6), 3.2, 1.9, 1.9, of="sack")]
    # The roof: shingles in rows, each row a little off the next, on the side toward us and the side away.
    slope = .70
    for side in (1, -1):
        n = (0, side * math.sin(slope), math.cos(slope)); S.append(Hull((0, -2 + side * 5.0, 31.2), [((1, 0, 0), 16.4), ((-1, 0, 0), 16.4), (n, .8), ((0, -n[1], -n[2]), .8), ((0, side * math.cos(slope), -math.sin(slope)), 6.6), ((0, -side * math.cos(slope), math.sin(slope)), 6.4)], "roof", None, 0., .6))
    S += [Limb((-17.2, -2, 35.9), (17.2, -2, 35.9), 1.0, 1.0, of="wood", own=.8)]
    S += [drum((9.8, 9.2, 8.6), 2.9, 4.6, of="wood", n=12, lean=-.10), drum((9.8, 9.2, 13.0), 2.5, .2, of="deep", n=12), Round((9.8, 9.2, 9.8), 3.2, 3.2, .5, of="iron"), Round((9.8, 9.2, 12.2), 3.35, 3.35, .5, of="iron")]
    P = see(S, STUFF, (-20, 21, -50, 14)); top = min(r for (r, c), v in P.items() if v[0] == "roof"); rng = random.Random(4); tones = {}
    for (r, c), (o, t, w) in list(P.items()):
        if o != "roof": continue
        n, at = divmod(r - top, 4); x = c + 40 + (3 if n % 2 else 0); tile, seam = divmod(x, 6)
        t = tones.setdefault((n, tile), 2 + (rng.random() < .55) + (rng.random() < .2)); P[r, c] = ("roof", max(0, t - 2) if at == 3 else max(1, t - 1) if seam == 5 else min(5, t + 1) if at == 0 else t, w)
    return P



def barrow(k=0):
    """A barrow somebody has left standing, half full: one wheel, two shafts, and pumpkins in it."""
    S = [Round((-12.2, 0, 4.4), 4.5, .95, 4.5, of="iron", marks=[("wood", lambda q, n: (q[:, 0] ** 2 + q[:, 2] ** 2) < .62)]), box((-1.0, 0, 7.2), 7.6, 5.0, .7, of="wood"), box((-1.0, 5.0, 9.0), 8.2, .65, 2.4, of="wood", own=.6, marks=[("dark", lambda q, n: (abs(n[:, 2]) < .5) & (abs(q[:, 2]) < .42))]), box((-1.0, -5.0, 9.0), 8.2, .65, 2.4, of="wood", own=.4), box((-8.8, 0, 9.0), .65, 5.2, 2.4, of="wood", own=.8), box((7.0, 0, 9.0), .65, 5.2, 2.4, of="wood", own=.3),
         Limb((-10.5, 2.4, 5.0), (15.4, 4.4, 9.6), .95, .9, of="wood"), Limb((-10.5, -2.4, 5.0), (15.4, -4.4, 9.6), .95, .9, of="wood"), Limb((6.2, 3.6, 7.2), (7.0, 4.2, 0), .9, .85, of="dark"), Limb((6.2, -3.6, 7.2), (7.0, -4.2, 0), .9, .85, of="dark")]
    for x, y, r, n in ((-4.6, .8, 3.8, 11), (2.6, -1.0, 4.2, 12)):
        for s in pumpkin(x, y, r, n): S.append(Round(s.c + [0, 0, 7.4], *s.size, yaw=math.atan2(s.axes[0][1], s.axes[0][0]), of=s.of, own=s.own) if isinstance(s, Round) else Limb(s.p + [0, 0, 7.4], s.q + [0, 0, 7.4], s.r0, s.r1, of=s.of))
    return see(S, STUFF, (-20, 20, -24, 9))


def turnips(k):
    """The tops of turnips in a row: round leaves on pale stalks, and a shoulder of each out of the earth. One does not see which of them is somebody."""
    rng = random.Random(90 + k); S = []
    for x, y in (((-4, 1), (4, -.5)), ((-3.6, -.6), (4.2, 1.2)), ((0, .4),))[k]:
        S += [Round((x, y, 1.2), 2.9, 2.6, 2.3, of="turnip")]
        for i in range(6): a = .5 + i * 1.05 + rng.uniform(-.2, .2); S += blade(x, y, 2.2, a, rng.uniform(6.4, 7.8), 1.55, 1.5, of="leaf", own=.35 + .1 * i, n=4)
    return see(S, STUFF, (-13, 14, -20, 9))


STUFF["turnip"] = Stuff("#7c3c64 #a4588c #c880ac #e4b0cc #f8e0e8", 1.0, 3.4, 1.0, 1.1, .4)


def things(f, n): return lambda: [sheet(f(k), STUFF) for k in range(n)]


WRITTEN = [
    ("Pumpkins", things(pumpkins, 5), "Pumpkins on their vines, and a vine on which there are hardly any yet."), ("Melons", things(melons, 3), "Melons with stripes."), ("Maize", things(corn, 3), "Maize, as high as somebody and a half."), ("Wheat", things(wheat, 3), "Wheat, a tile of it."),
    ("Turnips", things(turnips, 3), "The tops of turnips."), ("Scarecrows", things(scarecrow, 1), "A scarecrow."), ("Bales", things(bale, 2), "A round bale of hay."), ("Crates", things(crate, 3), "A crate of apples, of pears, of small pumpkins."), ("Wells", things(well, 1), "A well, two tiles each way."), ("Barrows", things(barrow, 1), "A barrow with pumpkins in it, over two tiles."),
]

if __name__ == "__main__":
    from PIL import Image
    only = sys.argv[2:]; rows = []
    for name, f, note in WRITTEN:
        if only and name not in only: continue
        rows.append([s for s in f()])
    Z = 6; W = max(sum(s.on.shape[1] + 3 for s in r) for r in rows); H = sum(max(s.on.shape[0] for s in r) + 3 for r in rows); im = Image.new("RGB", (W, H), (112, 142, 70)); px = im.load(); y = 2
    for r in rows:
        x = 2; h = max(s.on.shape[0] for s in r)
        for s in r:
            for a in range(s.on.shape[0]):
                for b in range(s.on.shape[1]):
                    if s.on[a, b]: px[x + b, y + h - s.on.shape[0] + a] = tuple(int(v) for v in s.rgb[a, b])
            x += s.on.shape[1] + 3
        y += h + 3
    im.resize((W * Z, H * Z), 0).save(sys.argv[1]); print(im.size)
