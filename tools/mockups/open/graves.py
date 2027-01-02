# What stands where people are buried (milestone 31): headstones, no two alike and all of them old; the mounds before them, one of them open; a lamp on a post; candles; somebody of stone who mourns; a coffin of stone; a fence of iron; trees that are long dead.
#
#   python3 -W ignore tools/mockups/open/graves.py out.png

import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
from space import Hull, Limb, Round, Stuff, drum, see, sheet, stone  # noqa: E402

STUFF = {
    "slab": Stuff("#3e4250 #545a6c #6e7486 #8a909e #a6abb4 #c0c4c8", 1.0, 4.0, 1.2, 1.5, .9), "pale": Stuff("#565462 #706e7c #8c8a94 #a8a6ac #c2c0c2 #d8d6d2", 1.0, 4.0, 1.2, 1.5, .8), "cut": Stuff("#383c4a #4a4f60 #5e6476", .8, 1.6, .6, .8, .2), "damp": Stuff("#363c48 #48505c #5c6670 #747e84 #8c9494", 1.0, 3.2, 1.0, 1.3, .6),
    "moss": Stuff("#2c4634 #3c5c3c #527648 #6e9254 #8eac66", .9, 3.6, 1.0, 1.2, .9), "ivy": Stuff("#24402e #34563a #4a7044 #668c50", .9, 3.0, 1.0, 1.1, 1.2), "earth": Stuff("#3c2e2c #503e38 #685248 #80685a #98806c", 1.0, 3.6, 1.1, 1.3, .9), "deep": Stuff("#1e1a22 #28222a #342c32", .6, 1.4, .5, .6, .2),
    "grass": Stuff("#3c5448 #4c6455 #5c7661 #6b866d #7c967b #91a98b", 1.0, 3.6, 1.1, 1.2, .6), "iron": Stuff("#2e303c #42465a #5a6078 #7a8298 #9ca4b4", .9, 3.6, 1.0, 1.2, .5), "gold": Stuff("#8c6a34 #b89048 #dcb864 #f4dc94", .9, 2.9, .7, .9, .3),
    "flame": Stuff("#f09838 #ffc860 #fff0b4", .8, 1.6, .2, .2, .2, shines=True), "glass": Stuff("#e88c34 #ffb850 #ffe08c #fff6d0", 1.0, 2.0, .2, .2, .2, shines=True), "wax": Stuff("#a89878 #ccbc98 #e8dcbc #faf4de", 1.0, 2.8, .7, .9, .4),
    "bark": Stuff("#362c34 #4a3e46 #62545a #7c6c70 #988888 #b4a4a0", .9, 4.0, 1.2, 1.4, .7), "bloom": Stuff("#8c5c9c #b484c4 #d8b0e4 #f0dcf4", 1.0, 2.6, .7, .8, .6), "white": Stuff("#a8a4b0 #ccc8d0 #eceaec #ffffff", 1.0, 2.6, .7, .8, .5), "leaf": Stuff("#2c4a34 #40643e #5a8048 #7c9c58", .9, 3.0, .9, 1.0, .8),
    "ribbon": Stuff("#6c2c38 #94404a #b85c60", .9, 2.0, .7, .8, .3),
}


def tilt(sides, lean=0., turn=0.):
    """Planes of a thing that has come to lean to a side and is turned a little."""
    cl, sl, ct, st = math.cos(lean), math.sin(lean), math.cos(turn), math.sin(turn); out = []
    for n, d in sides: x, y, z = n; x, z = x * cl + z * sl, -x * sl + z * cl; out.append(((x * ct - y * st, x * st + y * ct, z), d))
    return out


def slab(c, w, t, h, top="round", of="slab", lean=0., turn=0., own=.5, marks=None, over=None, share=0.):
    """A slab that stands: half as broad, thick and high as it is, and how its top is cut."""
    S = [((1, 0, 0), w), ((-1, 0, 0), w), ((0, 1, 0), t), ((0, -1, 0), t), ((0, 0, -1), h)]
    if top == "round": S += [((math.sin(a), 0, math.cos(a)), (h - w) * math.cos(a) + w) for a in (-1.25, -.85, -.42, 0, .42, .85, 1.25)]
    elif top == "gable": S += [((.55, 0, .835), h * .86), ((-.55, 0, .835), h * .86)]
    elif top == "broken": S += [((.48, .1, .87), h * .58), ((-.34, 0, .94), h * .80)]
    else: S += [((0, 0, 1), h), ((.62, 0, .78), h * .78 + w * .62 - 1.2), ((-.62, 0, .78), h * .78 + w * .62 - 1.2)]
    return Hull(c, tilt(S, lean, turn), of, over, share, own, marks)


def words(rows, wide=3.2):
    """Lines cut into it, that nobody can read now: each a little shorter or longer than the next."""
    return ("cut", lambda q, n: (n[:, 1] > .55) & np.any([(np.abs(q[:, 2] - r) < .56) & (np.abs(q[:, 0] + .5 * (i % 2)) < wide - .9 * (i % 3)) for i, r in enumerate(rows)], axis=0))


def damp(h, upto=-.25, seed=0):
    """Its foot is dark with wet, as high as that, and not in a line."""
    return ("damp", lambda q, n: (n[:, 2] < .6) & (q[:, 2] < h * (upto + .16 * np.sin(q[:, 0] * 1.7 + seed))))


def tuft(x, y, seed, many=5, high=4.2, of="grass"):
    rng = random.Random(seed); return [Limb((x + rng.uniform(-1.6, 1.6), y + rng.uniform(-.5, .6), 0), (x + rng.uniform(-3.0, 3.0), y + rng.uniform(-.4, .9), high * rng.uniform(.7, 1.1)), .62, .34, of=of, own=rng.random()) for _ in range(many)]


def headstones(k):
    S = [
        [slab((0, 0, 8.6), 5.4, 2.0, 8.6, "round", "slab", 0, 0, .6, [damp(8.6, -.35), words((3.4, 1.0, -1.4))], "moss", .16), slab((0, 0, 1.3), 6.8, 3.0, 1.3, "flat", "slab", own=.3)] + tuft(-5.8, 3.0, 1) + tuft(5.4, 3.2, 2, 4),
        [slab((.4, 0, 8.4), 4.9, 1.9, 9.4, "gable", "pale", .13, .10, .6, [damp(9.4, -.42, 2), words((2.4, 0))]), slab((0, 0, 1.0), 6.2, 2.7, 1.2, "flat", "pale", own=.3)] + tuft(5.6, 2.8, 3) + tuft(-5.4, 3.2, 4, 3),
        [slab((-.4, .2, 7.0), 5.8, 2.1, 7.2, "round", "slab", -.16, -.12, .5, [damp(7.2, -.1, 1), words((2.2,))], "moss", .5), Round((-3.6, 2.1, 7.0), 2.5, .8, 3.6, of="ivy", own=.8), Round((-1.6, 2.3, 3.4), 3.1, .8, 2.9, of="ivy", own=.4)] + tuft(4.8, 3.0, 5, 6) + tuft(-5.6, 3.0, 6),
        [slab((0, 0, 6.4), 5.2, 2.0, 7.6, "broken", "pale", 0, 0, .5, [damp(7.6, -.5, 3), words((.8, -1.6))]), slab((0, 0, 1.2), 6.6, 2.9, 1.2, "flat", "pale", own=.3), stone((5.6, 5.0, 1.7), 3.5, 2.2, 1.9, 4, of="pale", own=.7)] + tuft(-5.6, 3.2, 7),
        [slab((0, 0, 1.6), 5.2, 4.4, 1.6, "flat", "slab", own=.3), slab((0, 0, 3.8), 3.7, 3.2, .9, "flat", "slab", own=.7), Hull((0, 0, 4.4), [((1, 0, .14), 2.5), ((-1, 0, .14), 2.5), ((0, 1, .14), 2.5), ((0, -1, .14), 2.5), ((0, 0, -1), 0)] + [((math.cos(a) * .72, math.sin(a) * .72, .69), 11.5) for a in (0, 1.571, 3.142, 4.712)], "slab", None, 0., .6, [words((3.0, 5.2), 1.5)])] + tuft(4.8, 4.2, 8, 4),
        [slab((0, 1.0, 2.6), 6.3, 3.3, 2.8, "flat", "pale", 0, 0, .6, None, "moss", .10)] + tuft(-6.0, 3.6, 9, 4) + tuft(6.0, 3.8, 10, 3) + [Limb((-4.0, 4.6, 0), (-4.4, 4.9, 3.6), .45, .4, of="leaf"), Limb((-2.4, 4.8, 0), (-2.2, 5.0, 2.5), .45, .4, of="leaf"), Round((-4.4, 4.9, 4.3), 1.35, 1.2, 1.2, of="white"), Round((-2.2, 5.0, 3.1), 1.15, 1.0, 1.0, of="bloom")],
    ][k]
    return see(S, STUFF, (-12, 13, -28, 9))


def mounds(k):
    """The mound before a stone, a tile broad and as long: fresh, grown over with something laid on it, and one that is open. Long and with corners, as what lies under it is."""
    rng = random.Random(60 + k); of = ("earth", "grass", "earth")[k]
    def bank(x, y): return max(0, 1 - max(abs(x) / 6.9, abs(y) / 11.0) ** 4)                 # (how high it is, place by place)
    S = []
    if k == 2:
        for i in range(44):
            t = i / 44 * 4; side, u = int(t), (t % 1) * 2 - 1; x, y = ((u * 6.6, -10.2), (6.6, u * 10.2), (-u * 6.6, 10.2), (-6.6, -u * 10.2))[side]; S.append(Round((x + rng.uniform(-.5, .5), y + rng.uniform(-.6, .6), .4), rng.uniform(1.4, 2.2), rng.uniform(1.3, 2.0), rng.uniform(.9, 1.7), yaw=rng.uniform(0, 3), of="earth", own=rng.random()))
        for i in range(10): S.append(Round((9.0 + rng.uniform(-1.6, 1.2), rng.uniform(-8, 8), 1.2), rng.uniform(1.8, 2.8), rng.uniform(1.6, 2.3), rng.uniform(1.6, 2.9), yaw=rng.uniform(0, 3), of="earth", own=rng.random()))
        P = see(S, STUFF, (-13, 15, -13, 12))
        for r in range(-7, 7):
            for c in range(-6, 6):
                if (r, c) not in P: P[r, c] = ("earth", 1 if (r + c) % 3 else 0, 0) if r < -3 else ("deep", 1 if r < -1 else 0, 0)
        return P
    for i in range(190):                                                       # (broad at its head, a little narrower at its foot, its corners round)
        x, y = rng.uniform(-6.9, 6.9), rng.uniform(-11, 11); w = 1.0 - .012 * (y + 11); e = (abs(x / w) / 6.5) ** 3.2 + (abs(y) / 10.6) ** 3.2
        if e < 1: S.append(Round((x, y, 3.6 * (1 - e) ** .55 - .55), rng.uniform(1.6, 2.6), rng.uniform(1.5, 2.4), rng.uniform(.9, 1.3), yaw=rng.uniform(0, 3), of=of, own=rng.random()))
    return see(S, STUFF, (-12, 13, -14, 12))


def lamp(k=0):
    """A lamp on a post with a crook: its light has never gone out."""
    S = [drum((0, 0, 0), 2.9, 2.2, of="iron", n=10), Limb((0, 0, 2), (0, 0, 30), 1.0, .85, of="iron")]
    hook = [(0, 0, 30), (.4, 0, 33.6), (3.0, 0, 35.6), (6.0, 0, 34.6), (7.2, 0, 31.6)]; S += [Limb(a, b, .8, .75, of="iron") for a, b in zip(hook, hook[1:])] + [Limb((0, 0, 24), (3.4, 0, 29.4), .6, .55, of="iron"), Limb((3.4, 0, 29.4), (6.6, 0, 33.8), .55, .5, of="iron")]
    x, z = 7.2, 24.6; S += [Hull((x, 0, z + 5.2), [((.62, 0, .78), 2.1), ((-.62, 0, .78), 2.1), ((0, .62, .78), 2.1), ((0, -.62, .78), 2.1), ((0, 0, -1), .5)], "iron"), Hull((x, 0, z + 1.4), [((1, 0, 0), 2.35), ((-1, 0, 0), 2.35), ((0, 1, 0), 2.35), ((0, -1, 0), 2.35), ((0, 0, 1), 3.1), ((0, 0, -1), 3.1)], "glass", None, 0., .5, [("iron", lambda q, n: (np.abs(np.abs(q[:, 0]) - 2.2) < .42) & (np.abs(np.abs(q[:, 1]) - 2.2) < .42))]), Hull((x, 0, z - 2.2), [((1, 0, 0), 2.8), ((-1, 0, 0), 2.8), ((0, 1, 0), 2.8), ((0, -1, 0), 2.8), ((0, 0, 1), .6), ((0, 0, -1), .6)], "iron"), Limb((x, 0, z + 7.0), (x, 0, 31.4), .5, .5, of="iron")]
    return see(S, STUFF, (-8, 14, -42, 7))


def candles(k):
    """Candles somebody has set down on the ground, or on a flat stone, and that are still burning."""
    rng = random.Random(30 + k); S = [stone((0, .4, .8), 6.8, 5.0, 1.5, 3 + k, of="slab", flat=.3)] if k == 0 else []
    for x, y, h in ((((-3.6, -.6, 7.6), (.2, -2.0, 9.8), (3.4, .2, 6.2), (-.8, 2.0, 4.6))), ((-2.4, .6, 6.6), (2.2, -.8, 8.2), (3.4, 2.2, 3.8)))[k]:
        b = 1.6 if k == 0 else 0; S += [Limb((x, y, b), (x, y, b + h), 1.35, 1.25, of="wax", own=rng.random()), Round((x + .5, y + .8, b + h * .7), .8, .6, 1.7, of="wax", own=.8), Limb((x, y, b + h), (x, y, b + h + .9), .35, .3, of="cut"), Round((x, y, b + h + 2.3), .85, .8, 1.7, of="flame")]
    return see(S, STUFF, (-11, 12, -20, 8))


def mourner(k=0):
    """Somebody of stone on a plinth, in a cloak with its hood drawn up, her hands laid together; ivy has got as far as her knees."""
    S = [slab((0, 0, 1.8), 8.2, 6.6, 1.8, "flat", "slab", own=.2), slab((0, 0, 5.4), 6.4, 5.0, 2.6, "flat", "slab", own=.6, marks=[damp(2.6, -.2), words((.9, -.9), 4.0)])]
    # The cloak: a bell of folds, each a limb from her shoulders to the plinth.
    for i in range(13): a = 6.283 * i / 13 + .1; S.append(Limb((math.cos(a) * 2.9, math.sin(a) * 2.2 - .2, 21.6), (math.cos(a) * 5.2, math.sin(a) * 4.1, 8.4), 1.5, 1.75, of="pale", own=(.15, .85, .5)[i % 3]))
    S += [Round((0, 0, 15), 4.4, 3.4, 7.6, of="pale", own=.4), Round((0, -.2, 21.8), 4.6, 3.2, 2.6, of="pale", own=.7), Round((0, .2, 27.2), 4.1, 3.9, 4.3, of="pale", own=.6, marks=[("cut", lambda q, n: (q[:, 1] > .45) & (np.abs(q[:, 0]) < .60) & (q[:, 2] < .45) & (q[:, 2] > -.78))]), Round((0, 3.0, 26.0), 1.9, 1.2, 1.9, of="slab", own=.3),
          Limb((-4.0, 1.6, 20.6), (-.9, 4.8, 17.6), 1.55, 1.1, of="pale", own=.9), Limb((4.0, 1.6, 20.6), (.9, 4.8, 17.6), 1.55, 1.1, of="pale", own=.2), Round((0, 5.1, 18.6), 1.1, .9, 1.9, of="pale", own=1.0)]
    rng = random.Random(6)
    for i in range(17): x = rng.uniform(-7.4, -1.6); z = rng.uniform(1, 13.5) * (1 - (x + 7.4) / 12); S.append(Round((x, 5.4 + rng.uniform(-.4, .8) - .1 * z, z), 1.5, .8, 1.2, yaw=rng.uniform(0, 3), of="ivy", own=rng.random()))
    return see(S, STUFF, (-13, 14, -40, 9))


def coffin(k):
    """A coffin of stone over two tiles; the lid of one is pushed aside, and there is nobody in it."""
    B = lambda c, a, b, h, own, of=("pale" if k == 0 else "slab"), m=None, t=0.: Hull(c, tilt([((1, 0, 0), a), ((-1, 0, 0), a), ((0, 1, 0), b), ((0, -1, 0), b), ((0, 0, 1), h), ((0, 0, -1), h)], 0, t), of, None, 0., own, m)
    panel = [("cut", lambda q, n: (n[:, 1] > .5) & (np.abs(np.abs(q[:, 2] + .2) - 2.3) < .42) & (((q[:, 0] + 14) % 9.3) > 1.4) | (n[:, 1] > .5) & (np.abs(q[:, 2] + .2) < 2.4) & (np.abs(((q[:, 0] + 14) % 9.3) - 1.4) < .42))]
    S = [B((0, 0, 1.2), 15.2, 6.8, 1.2, .3)]
    if k == 0: S += [B((0, 0, 5.8), 14.0, 5.7, 3.6, .55, m=panel), B((0, 0, 10.2), 15.0, 6.5, 1.0, .8), B((0, 0, 11.7), 11.0, 3.6, .7, .6), Round((9.0, 0, 12.6), 2.0, 2.2, 1.3, of="pale", own=.7)]
    else: S += [B((0, 5.1, 5.8), 14.0, .9, 3.6, .55, m=panel), B((0, -5.1, 5.8), 14.0, .9, 3.6, .4), B((-13.1, 0, 5.8), .9, 5.0, 3.6, .7), B((13.1, 0, 5.8), .9, 5.0, 3.6, .3), B((0, 0, 2.6), 12.6, 4.6, .3, .2, "deep"), B((2.6, 1.6, 10.3), 13.6, 5.8, 1.0, .85, t=.20)]
    rng = random.Random(12 + k); S += tuft(-14, 7.0, 21, 5) + tuft(12.6, 7.2, 22, 4) + [Round((rng.uniform(-14, -5), 6.4, rng.uniform(1, 7)), 1.5, .7, 1.2, of="moss", own=rng.random()) for _ in range(7)]
    return see(S, STUFF, (-19, 20, -24, 9))


def tree(k):
    """A tree that has been dead for longer than anybody here: a twisted trunk, and a few branches like hands."""
    rng = random.Random((7, 19)[k]); S = []; flip = 1 if k == 0 else -1
    pts = [(0, 0, 0, 4.1), (.8 * flip, 0, 7, 3.3), (-.6 * flip, .2, 14, 2.9), (1.2 * flip, .2, 21, 2.5), (.2 * flip, 0, 28, 2.1)]
    for (x, y, z, r), (x2, y2, z2, r2) in zip(pts, pts[1:]):
        for i in range(3): a = i * 2.094 + z * .09; S.append(Limb((x + math.cos(a) * r * .45, y + math.sin(a) * r * .45, z), (x2 + math.cos(a + .6) * r2 * .45, y2 + math.sin(a + .6) * r2 * .45, z2), r * .68, r2 * .68, of="bark", own=.25 + .25 * i))
    for a in (.5, 1.5, 2.6, 3.8, 5.4): S.append(Limb((math.cos(a) * 2.4, math.sin(a) * 2.2, 3.0), (math.cos(a) * 7.6, math.sin(a) * 6.4, .2), 1.9, .8, of="bark", own=rng.random()))
    def branch(p, a, e, long, r, n):
        x, y, z = p
        for i in range(n):
            s = long / n; q = (x + math.cos(a) * math.cos(e) * s, y + math.sin(a) * math.cos(e) * s * .6, z + math.sin(e) * s); S.append(Limb((x, y, z), q, r, r * .74, of="bark", own=rng.random())); x, y, z = q; r *= .74; e += rng.uniform(-.42, .5); a += rng.uniform(-.3, .3)
            if i in (1, 2) and long > 9: branch((x, y, z), a + rng.choice((-1, 1)) * .9, e + .5, long * .52, r * .8, 3)
    for z, a, e, long, r in ((17, 3.0 if flip > 0 else .1, .35, 15, 1.7), (21, .1 if flip > 0 else 3.0, .45, 16, 1.8), (27, 2.5, .95, 15, 1.7), (28, .9, .75, 15, 1.6), (26, 4.8, 1.1, 9, 1.3)): branch((0, 0, z), a, e, long, r, 4)
    return see(S, STUFF, (-24, 25, -52, 8))


def iron(sides):
    """A tile of an iron fence: rods with points, two rails, a post of stone where it ends or turns. `sides`: 1 north, 2 east, 4 south, 8 west."""
    n, e, s, w = [bool(sides & b) for b in (1, 2, 4, 8)]; straight = sides in (5, 10); S = []
    def rod(x, y): S.extend([Limb((x, y, 0), (x, y, 12.6), .62, .58, of="iron", own=.5), Hull((x, y, 13.4), [((.8, 0, .45), .8), ((-.8, 0, .45), .8), ((0, 1, .3), .7), ((0, -1, .3), .7), ((0, 0, -1), .8)], "iron", None, 0., .9)])
    half = 12.5                                                          # (a tile is 25 long in space along y: row = .64 y)
    if e or w or straight and sides == 10:
        a, b = (-8 if w else 0), (8 if e else 0); S.extend(Limb((a, 0, z), (b, 0, z), .6, .6, of="iron", own=.4) for z in (3.6, 10.2)); [rod(x, 0) for x in (-6, -2, 2, 6) if a <= x <= b]
    if n or s:
        a, b = (-half if n else 0), (half if s else 0); S.extend(Limb((0, a, z), (0, b, z), .6, .6, of="iron", own=.4) for z in (3.6, 10.2)); [rod(0, y) for y in (-9.4, -3.1, 3.1, 9.4) if a <= y <= b]
    if not straight: S += [slab((0, 0, 6.4), 2.9, 2.9, 7.0, "flat", "slab", own=.5, marks=[damp(7.0, -.45, sides)]), slab((0, 0, 14.0), 3.9, 3.9, 1.0, "flat", "pale", own=.8), Round((0, 0, 16.2), 2.1, 2.1, 2.0, of="pale", own=.6)]
    return see(S, STUFF, (-9, 10, -30, 10))


def things(f, n): return lambda: [sheet(f(k), STUFF) for k in range(n)]


WRITTEN = [
    ("Headstones", things(headstones, 6), "Headstones, all of them old."), ("Mounds", things(mounds, 3), "The mound before one: fresh, grown over, and open."), ("GraveLamps", things(lamp, 1), "A lamp on a post."), ("GraveCandles", things(candles, 2), "Candles that are still burning."), ("Mourners", things(mourner, 1), "Somebody of stone."),
    ("Coffins", things(coffin, 2), "A coffin of stone, over two tiles: shut, and open."), ("DeadTrees", things(tree, 2), "Trees that are long dead."), ("IronFences", things(iron, 16), "A tile of an iron fence, by the sides it goes on to, as FenceShape numbers them."),
]

if __name__ == "__main__":
    import farm; farm.STUFF = STUFF; farm.WRITTEN = WRITTEN; exec(compile(open(os.path.join(HERE, "farm.py")).read().split('if __name__ == "__main__":')[1].replace("\n    ", "\n"), "farm.py", "exec"), {**farm.__dict__, "WRITTEN": WRITTEN, "sys": sys})
