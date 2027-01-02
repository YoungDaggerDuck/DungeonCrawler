# What is left in a village that nobody lives in (milestone 31): a table that has given way, a chair on its side, a cupboard with its door hanging, a hearth gone cold, a roof that came down, a cart with one wheel, a sign by one nail, and webs in the corners.
#
#   python3 -W ignore tools/mockups/open/village.py out.png

import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
from space import Hull, Limb, Round, Stuff, drum, see, sheet, stone  # noqa: E402

STUFF = {
    "wood": Stuff("#40333a #5a4a4c #78665e #968474 #b4a28c #cebfa6", 1.0, 3.9, 1.2, 1.5, .8), "seam": Stuff("#362a32 #493b40 #5f4f50", .6, 1.6, .7, .9, .3), "dark": Stuff("#2e262e #41363c #574a4c #6e5f5c", .7, 2.6, 1.0, 1.2, .5), "roof": Stuff("#463238 #5f4644 #7c5e54 #987868 #b49480", .8, 3.6, 1.2, 1.4, 1.4),
    "stone": Stuff("#454956 #5d6270 #777c88 #9397a0 #b0b3b8 #c8cac8", 1.1, 4.0, 1.2, 1.6, 1.0), "soot": Stuff("#2a262c #38333a #4a444a", .6, 1.6, .5, .6, .3), "ash": Stuff("#6a666c #88848a #a6a2a4", .9, 1.8, .6, .7, .6), "iron": Stuff("#2e303a #444858 #5f6476 #80869a", .9, 3.0, 1.0, 1.2, .3),
    "cloth": Stuff("#5c4450 #7c5c64 #9c7a7c #bc9c98", 1.0, 2.8, .9, 1.1, .5), "clay": Stuff("#6c4840 #8e6454 #b0846c #cca48a", 1.0, 2.9, .9, 1.1, .4), "wax": Stuff("#a89c88 #ccc2aa #e8e0c8", 1.0, 1.8, .6, .7, .3), "moss": Stuff("#33503c #47704a #628c56 #84a868", .9, 3.0, 1.0, 1.1, .9), "web": Stuff("#9aa4b4 #c4ccd6 #eef2f6", 1.2, .8, .1, .1, .1),
    "paint": Stuff("#6c6450 #8c8468 #aca488", 1.0, 1.8, .6, .7, .3),
}


def plank(a, b, wide, thick, of="wood", own=.5, roll=0., marks=None):
    """A board from one place to another, so broad and so thick, turned that much about its own length."""
    a, b = np.array(a, float), np.array(b, float); e = b - a; long = np.linalg.norm(e); e /= long; s = np.cross((0, 0, 1), e) if abs(e[2]) < .95 else np.array([1., 0, 0]); s /= np.linalg.norm(s); u = np.cross(e, s); s, u = s * math.cos(roll) + u * math.sin(roll), u * math.cos(roll) - s * math.sin(roll)
    return Hull((a + b) / 2, [(e, long / 2), (-e, long / 2), (s, wide), (-s, wide), (u, thick), (-u, thick)], of, None, 0., own, marks)


def table(k=0):
    """Two of its legs have given way: it lies with one end on the ground, a plate and a candle still on it."""
    S = []; up = lambda x: 9.4 + (x - 12) * .33
    for i in range(4): y = -5.4 + 3.6 * i; S.append(plank((-13.4 + (i % 2) * .8, y, up(-13.4)), (13.0 - (i % 3) * .7, y, up(13)), 1.66, .62, own=(.5, .9, .3, .7)[i]))
    S += [plank((8.6, -6.6, up(8.6) - 1.1), (8.6, 6.4, up(8.6) - 1.1), 1.0, .5, of="dark")] + [Limb((9.6, y, 0), (9.4, y, up(9.4) - 1), 1.15, 1.05, of="wood", own=.4) for y in (-5.2, 5.2)]
    S += [Limb((-13.0, 8.6, .8), (-5.6, 9.8, .9), 1.1, .95, of="wood", own=.8), drum((5.6, -1.0, up(5.6) + .6), 2.9, .7, of="clay", n=12), Limb((10.2, 2.0, up(10.2) + .5), (10.2, 2.0, up(10.2) + 3.6), 1.15, 1.1, of="wax"), Round((10.4, 2.2, up(10.2) + .9), 1.9, 1.7, .5, of="wax")]
    return see(S, STUFF, (-19, 20, -20, 11))


def chair(k=0):
    """A chair on its side."""
    S = [plank((-4.6, -1.4, 4.9), (3.2, -1.4, 4.9), 4.6, .6, own=.6, roll=1.35), plank((-5.0, 1.0, 1.0), (-5.0, -3.4, 9.0), .9, .6, own=.8)]
    for a, b in (((3.2, .8, 1.0), (9.6, 1.4, 1.0)), ((3.2, -3.4, 8.6), (9.6, -3.0, 8.4)), ((-4.8, .8, 1.0), (-11.0, 1.2, 1.1)), ((-4.8, -3.4, 8.8), (-11.0, -3.0, 9.0))): S.append(Limb(a, b, .95, .85, of="wood", own=.5))
    S += [plank((-8.6, .6, 1.4), (-8.6, -3.0, 8.6), 1.15, .5, own=.9), plank((-10.8, .8, 1.4), (-10.8, -3.0, 8.9), .95, .5, own=.3)]
    return see(S, STUFF, (-15, 15, -18, 7))


def cupboard(k=0):
    """A cupboard against the wall: one door hangs by its hinge, and there are still pots on its shelves."""
    S = [Hull((0, -2.0, 12.4), [((1, 0, 0), 8.0), ((-1, 0, 0), 8.0), ((0, 1, 0), 3.4), ((0, -1, 0), 3.4), ((0, 0, 1), 12.4), ((0, 0, -1), 12.4)], "wood", None, 0., .5, [("dark", lambda q, n: (n[:, 1] > .9) & (np.abs(q[:, 0]) < 6.4) & (q[:, 2] < 10.6) & (q[:, 2] > -10.8)), ("seam", lambda q, n: (n[:, 2] > .9) & (np.abs(q[:, 1] - .6) < .5))]),
         plank((-8.8, -2.0, 25.4), (8.8, -2.0, 25.4), 4.4, .8, own=.9)]
    S += [plank((-6.4, 1.2, z), (6.4, 1.2, z), .9, .5, own=.7) for z in (8.2, 15.4)] + [plank((-7.2, 1.6, 1.0), (7.2, 1.6, 1.0), 1.0, .9, own=.4)]
    S += [Round((-3.6, 2.2, 10.9), 2.0, 1.6, 2.3, of="clay", own=.6), Limb((-3.6, 2.2, 12.4), (-3.6, 2.2, 13.7), 1.1, 1.3, of="clay", own=.8), Round((1.2, 2.0, 10.2), 1.7, 1.4, 1.6, of="stone", own=.7), Round((3.4, 2.0, 17.2), 1.9, 1.5, 1.7, of="clay", own=.3), Limb((-3.8, 2.0, 16), (-3.8, 2.0, 19.6), 1.0, .75, of="iron", own=.7)]
    S += [plank((8.0, 2.6, 21.0), (10.2, 4.8, 3.6), 3.5, .55, own=.55, roll=-.5, marks=[("seam", lambda q, n: (np.abs(n[:, 2]) < .8) & (np.abs(np.abs(q @ np.array([.64, .77, 0])) - 1.1) < .34))])]
    return see(S, STUFF, (-13, 17, -34, 6))


def hearth(k=0):
    """A hearth against the wall, over two tiles: cold, with a kettle in it that has come off its hook."""
    rng = random.Random(4); S = []
    for side in (-1, 1):
        for r in range(4):
            for i in range(2): S.append(Hull((side * (11.4 + .4 * (r % 2)) + (i - .5) * 4.4, 0, 3.0 + r * 5.4), [((1, 0, 0), 2.2), ((-1, 0, 0), 2.2), ((0, 1, 0), 5.0), ((0, -1, 0), 5.0), ((0, 0, 1), 2.55), ((0, 0, -1), 2.6), ((.6, .5, .6), 4.4), ((-.6, .5, .6), 4.4)], "stone", "moss" if r == 3 and side < 0 else None, .3, rng.random()))
    S += [Hull((0, -3.6, 11), [((1, 0, 0), 9.6), ((-1, 0, 0), 9.6), ((0, 1, 0), 1.0), ((0, -1, 0), 1.0), ((0, 0, 1), 10.8), ((0, 0, -1), 11)], "soot"), Hull((.6, .6, 24.4), [((1, 0, .1), 16.2), ((-1, 0, .1), 16.0), ((0, 1, 0), 6.2), ((0, -1, 0), 6.0), ((0, 0, 1), 2.3), ((0, 0, -1), 2.3)], "stone", None, 0., .7, [("seam", lambda q, n: (n[:, 1] > .5) & (np.abs((q[:, 0] + 40) % 8.3 - 4) < .3))])]
    for r in range(3):
        for i in range(4 - r): S.append(Hull((-9.0 + i * 6.0 + r * 3.2 + rng.uniform(-.4, .4), -.6, 29.0 + r * 4.9), [((1, 0, 0), 2.9), ((-1, 0, 0), 2.9), ((0, 1, 0), 4.0), ((0, -1, 0), 4.0), ((0, 0, 1), 2.4), ((0, 0, -1), 2.4), ((.5, .4, .7), 3.9), ((-.5, .4, .7), 3.9)], "stone", None, 0., rng.random()))
    S += [Round((-1.0, 2.2, .6), 7.6, 4.2, 1.5, of="ash"), Limb((-6.0, 2.6, 1.8), (2.6, 4.2, 2.0), 1.2, 1.0, of="soot"), Limb((-3.6, 4.6, 1.8), (4.4, 1.6, 2.6), 1.1, .9, of="dark"), Round((5.2, 4.4, 3.4), 3.3, 3.0, 3.0, of="iron", above=-2, own=.5), Round((5.5, 5.0, 5.7), 2.2, 1.5, .8, of="soot")]
    return see(S, STUFF, (-20, 21, -48, 9))


def rubble(k):
    """Where the roof came down: beams across each other, and shingles."""
    rng = random.Random(14 + k); S = []
    for i in range(34): a, s = rng.uniform(0, 6.283), math.sqrt(rng.random()); x, y = math.cos(a) * 14 * s, math.sin(a) * 8 * s; S.append(Hull((x, y, 1.0 + 3.6 * (1 - s * s) + rng.uniform(0, .8)), [((math.cos(w := rng.uniform(0, 3.1)), math.sin(w), 0), 2.5), ((-math.cos(w), -math.sin(w), 0), 2.5), ((-math.sin(w), math.cos(w), 0), 2.0), ((math.sin(w), -math.cos(w), 0), 2.0), ((rng.uniform(-.4, .4), rng.uniform(-.4, .4), 1), .55), ((0, 0, -1), .9)], "roof", None, 0., rng.random()))
    beams = (((-14, -3, 2.0), (13.0, 4.0, 7.0), 1.9), ((-9, 7.0, 1.6), (10, -5.0, 9.6), 1.7), ((2.6, 7.6, 1.4), (-5.0, -6.4, 8.0), 1.5)) if k == 0 else (((-13, 5, 1.8), (13.6, -2.0, 4.0), 1.9), ((-7.0, -5, 6.4), (8.6, 7.0, 1.6), 1.7))
    for a, b, w in beams: S.append(plank(a, b, w, w * .9, own=.5 + .4 * rng.random(), marks=[("seam", lambda q, n: np.abs(np.abs(q[:, 1] * .9 + q[:, 2] * .2) - .9) < .22)]))
    S += [Round((rng.uniform(-10, 10), rng.uniform(2, 7), rng.uniform(1.6, 3.4)), 2.2, 1.4, .8, of="moss", own=rng.random()) for _ in range(4)]
    return see(S, STUFF, (-20, 21, -18, 10))


def wheel(c, r, lean, own=.5):
    """A wheel: a rim, a hub and six spokes, leaning that much."""
    u, v = np.array([1., 0, 0]), np.array([0, math.sin(lean), math.cos(lean)]); S = []; c = np.array(c, float); n = 16
    for i in range(n): a, b = 6.283 * i / n, 6.283 * (i + 1) / n; S.append(Limb(c + (u * math.cos(a) + v * math.sin(a)) * r, c + (u * math.cos(b) + v * math.sin(b)) * r, .95, .95, of="wood", own=own + .2 * (i % 2)))
    return S + [Limb(c, c + (u * math.cos(a) + v * math.sin(a)) * r, .55, .5, of="wood", own=own) for a in [6.283 * i / 6 + .3 for i in range(6)]] + [Round(c, 1.7, 1.7, 1.7, of="dark")]


def cart(k=0):
    """A cart that got no farther: one wheel off and lying beside it, grass up through its boards."""
    S = []; up = lambda x: 8.6 + x * .20
    for i in range(5): y = -6.0 + 3.0 * i; S.append(plank((-12.6, y, up(-12.6)), (11.6 - (i % 2) * 1.2, y, up(11.6)), 1.36, .6, own=(.5, .9, .3, .7, .45)[i]))
    for y, o in ((-7.0, .5), (7.0, .7)): S += [plank((-12.4, y, up(-12.4) + 2.4), (11.0, y, up(11) + 2.4), 1.0, .55, own=o, roll=1.57)] + [Limb((x, y, up(x)), (x, y, up(x) + 4.2), .7, .6, of="dark") for x in (-11, 0, 10)]
    S += [Limb((11, y, up(11)), (19.4, y * .8, 13.6), 1.0, .8, of="wood", own=.6) for y in (-4.4, 4.4)] + wheel((3.6, 8.8, 6.9), 6.3, .10, .6) + [Limb((3.6, -8, 7.2), (3.6, 9, 7.2), .9, .9, of="dark")] + [Round(w.p, .01, .01, .01, of="wood") for w in ()]
    S += [Limb((-9.0, 2.0, 0), (-9.4, 2.4, up(-9) - .6), 1.3, 1.2, of="dark")]
    P = see(S, STUFF, (-20, 24, -24, 12)); return P


def lying(k=0):
    """The wheel that came off it, flat in the grass."""
    return see(wheel((0, 0, 1.2), 6.9, 1.45, .6) + [Limb((x, y, 0), (x + .6, y + .2, 3.2), .5, .3, of="moss", own=.5) for x, y in ((-3, 2), (2, 4), (4, -3), (-1, -4), (6, 6))], STUFF, (-11, 12, -10, 10))


def sign(k=0):
    """A sign at the way in, by one nail: nobody can read now what the place was called."""
    S = [Limb((-4.4, 0, 0), (-3.8, 0, 24.6), 1.35, 1.2, of="wood", own=.6), Limb((-5.2, .2, 21.4), (8.6, .2, 22.4), .95, .85, of="wood", own=.8)]
    d = np.array([math.cos(.42), 0, -math.sin(.42)]); c = np.array([3.2, 1.0, 15.0]); u = np.array([d[2], 0, -d[0]]) * -1
    S += [Hull(c, [(d, 7.0), (-d, 7.0), (u, 3.5), (-u, 3.5), ((0, 1, 0), .8), ((0, -1, 0), .8)], "wood", None, 0., .5, [("paint", lambda q, n: (n[:, 1] > .9) & (np.abs(np.abs(q @ u) - 1.1) < .45) & (np.abs(q @ d + .6) < 4.6) & (((q @ d + 20) % 2.6) > .7))]), Limb((-2.0, .6, 21.4), (-2.4, 1.0, 18.4), .4, .4, of="iron")]
    S += [Limb((-4.4 + a, 1.0, 0), (-4.4 + a * 2.4, 1.6, 4.4 - abs(a)), .6, .34, of="moss", own=.5 + .2 * a) for a in (-1.6, -.6, .5, 1.5)]
    return see(S, STUFF, (-13, 15, -32, 6))


WEB = (("ww..........w..", "w.ww....www....", ".w..wwww..w....", ".w...w....w....", "..w..w....w....", "..w.w.wwwww....", "...ww...w......", "..w.w...w......", ".w..w..w.......", ".w...www.......", ".w...w.........", "w..www.........", "w.w............", "ww.............", "w.............."),
       ("www....ww.....", "w..wwww..w....", "w...w....w....", ".w..w...w.....", ".w.w.www......", "..ww..w.......", ".w..w.w.......", "w....w........", "w..ww.........", "www...........", "w............."))


def webs(k):
    """A web in the corner of a room: to the left, to the right, a large one and a small one. Its threads are a pixel broad and pale."""
    from kit import Sheet; rows = WEB[k // 2]; w, h = len(rows[0]), len(rows); s = Sheet(16, h + 2, 8, h + 9 + (0 if k < 2 else 3))
    for y, row in enumerate(rows):
        for x, ch in enumerate(row):
            if ch != "w": continue
            c = x if k % 2 == 0 else 15 - x; far = (x + y) / (w + h); s.on[y, c] = True; s.rgb[y, c] = ((226, 232, 238), (196, 204, 214), (158, 168, 182))[min(2, int(far * 3.2))]
    return s


def things(f, n): return lambda: [sheet(f(k), STUFF) for k in range(n)]


WRITTEN = [("BrokenTables", things(table, 1), "A table that has given way, over two tiles."), ("ToppledChairs", things(chair, 1), "A chair on its side."), ("OldCupboards", things(cupboard, 1), "A cupboard, one door hanging."), ("ColdHearths", things(hearth, 1), "A hearth gone cold, over two tiles."), ("FallenRoofs", things(rubble, 2), "Beams and shingles, over two tiles."),
           ("BrokenCarts", things(cart, 1), "A cart with one wheel, over two tiles."), ("LyingWheels", things(lying, 1), "The wheel that came off it."), ("OldSigns", things(sign, 1), "A sign by one nail."), ("Cobwebs", lambda: [webs(k) for k in range(4)], "Webs for a corner to the left and to the right, large and small.")]

if __name__ == "__main__":
    exec(compile(open(os.path.join(HERE, "farm.py")).read().split('if __name__ == "__main__":')[1].replace("\n    ", "\n"), "farm.py", "exec"), {"WRITTEN": WRITTEN, "sys": sys})
