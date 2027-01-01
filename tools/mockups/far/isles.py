# What stands on the islands that have a land of their own (milestone 30), built in space (space.py): the isle of fire, the isle of ruins, the palm isle and the quiet isle.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/far/isles.py [fire|ruin|palm|quiet]        one of them on a board, /tmp/probe/lands/i.png; tools/mockups/export_far.py writes all of it out

import math
import os
import random
import sys

sys.dont_write_bytecode = True
sys.path[:0] = [os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))]
import numpy as np  # noqa: E402
import garden  # noqa: E402
import giantsword  # noqa: E402
from garden import ramp  # noqa: E402
from kit import Sheet  # noqa: E402
from space import Hull, Limb, Round, Stuff, board, colours, crystal, drum, see, shade, sheet, stone  # noqa: E402,F401

STUFF = dict(
    char=Stuff("#2a242b #3a3239 #4d434a #655a5f #82757a", base=.4, gain=3.6, dark=.9, shut=.9, vary=.4), coal=Stuff("#c0421c #f07a28 #ffc060", base=.4, gain=2.0, dark=.2, shut=.2, shines=True),
    glass=Stuff("#241f33 #352e4c #4d436c #73669a #aca0d4 #f2edff", base=.5, gain=4.4, dark=.8, shut=.8, vary=1.0), cinder=Stuff("#332d39 #443c4a #584e5d #706575 #8d8191", base=.5, gain=3.8, vary=.5),
    hot0=Stuff("#8e3324 #b5452a #d0603a", base=.3, gain=1.8, dark=.2, shut=.2, shines=True), hot1=Stuff("#e0622a #f58a36 #ffb25a", base=.3, gain=1.8, dark=.2, shut=.2, shines=True), hot2=Stuff("#ffb648 #ffdc80 #fff6c8", base=.3, gain=1.9, dark=.1, shut=.1, shines=True),
    iron=Stuff("#35333f #4b4a5a #686878 #8c8d9c #b6b9c6 #e2e6ee", base=.3, gain=4.6, dark=1.0, shut=.9, vary=.2), rust=Stuff("#4a2e2a #6b4034 #8c5640 #ae7452", base=.5, gain=3.0), gild=Stuff("#6a4a24 #96702e #c49c40 #e8c868 #fbeaa4", base=.5, gain=3.8),
    ivory=Stuff("#6c6459 #8d8475 #ada38e #cbc1a9 #e5dcc6 #f8f2e0", base=.6, gain=4.5, dark=1.1, shut=1.2, vary=.3), groove=Stuff("#5f574e #7b7265 #978d7b #b2a892 #cbc2ac", base=.4, gain=3.9, dark=1.0, shut=1.0, vary=.3),
    ivy=Stuff("#21442f #2e5f39 #437e44 #649f53 #94c467 #c6e28c", base=.6, gain=4.2, dark=.9, shut=.9, vary=1.3), cypress=Stuff("#1d3a33 #27503f #376a4e #50875e #78a672 #a9ca92", base=.5, gain=4.4, dark=1.0, shut=1.2, vary=.7),
    water=Stuff("#2a7f8a #3c9ea2 #63c0b8 #a6e4d4", base=1.0, gain=1.0, dark=.8, shut=.2), deep=Stuff("#1f5f70 #2b7682", base=.6, gain=.6), bark=Stuff("#4a3c36 #66544a #857060", base=.5, gain=2.6),
    frond=Stuff("#1b4a36 #28663e #3f8a46 #68ae4c #98cc58 #c9e67e", base=.6, gain=4.5, dark=1.2, shut=1.1, vary=.6), rib=Stuff("#5da04c #9ccb5a #d6ee92", base=.4, gain=2.4, dark=.7, shut=.5), young=Stuff("#3f7f3c #63a244 #90c24e #c0dc6a #e9f2a0", base=.6, gain=3.8, vary=.5),
    pulp=Stuff("#5a6a34 #7c8a42 #a0aa56 #c4c878", base=.5, gain=3.0, vary=.4), fruit=Stuff("#b07a1e #dca42e #f6cc4a #ffe98a", base=.5, gain=3.0), jungle=Stuff("#1b4636 #27603f #3a7e46 #5a9f4e #84bd59 #b6d878", base=.55, gain=4.3, dark=1.1, shut=1.3, vary=1.0),
    root=Stuff("#473a36 #63514a #836c5e #a58c76 #c6ae94", base=.5, gain=3.8, dark=1.0, shut=1.1, vary=.5), coral=Stuff("#8e2c48 #c04a58 #e8746a #ffa78e #ffd4bc", base=.6, gain=3.8, vary=.4), brain=Stuff("#8a6a2c #b8923c #dcb854 #f2dc88", base=.6, gain=3.0), ditch=Stuff("#7a5a28 #a07c34 #c29f48", base=.4, gain=2.4), sponge=Stuff("#4a3a86 #6c56b0 #947cd2 #c0aaec", base=.5, gain=3.2), mouth=Stuff("#2c2450 #3a3066", base=.3, gain=1),
    cloth=Stuff("#8a3a34 #b8523e #dc7850 #f2a878", base=.6, gain=3.0), white=Stuff("#a89a86 #d2c6ae #f2e8d2", base=.5, gain=2.4), cord=Stuff("#8a7454 #b89c70 #dcc698", base=.5, gain=2.2),
    chalk=Stuff("#8f94a6 #b4b9c6 #d5d9de #edefec #fbfbf5", base=.6, gain=3.9, dark=1.0, shut=1.0, vary=.1), brick=Stuff("#6e2230 #94303a #b8443f #d4624c #ec8c6c", base=.5, gain=3.9, dark=1.0, shut=1.0, vary=.1), slate=Stuff("#4c5566 #66728a #8592a8 #a9b5c6 #cdd6e0", base=.5, gain=3.7, vary=.3), seams=Stuff("#414a5a #58637a #748197 #94a1b4", base=.4, gain=3.0),
    lamp=Stuff("#f6b84a #ffdd84 #fff6cf", base=.5, gain=2.0, dark=.2, shut=.1, shines=True), pane=Stuff("#3a4660 #4d5c7c", base=.5, gain=1), plank=Stuff("#5a4232 #7c5c42 #a07c56 #c49e72", base=.5, gain=3.2),
    bone=Stuff("#6e625c #94877a #b9ac98 #dacfb8 #f4ecd8", base=.6, gain=3.9, dark=1.0, shut=1.1, vary=.2), dark=Stuff("#2a2328 #3a3036", base=.3, gain=1),
)


def turned(sides, yaw=0., lean=0., roll=0.):
    """Planes turned about the ground's own axes: round (`yaw`), to the side (`lean`) and toward us (`roll`)."""
    cy, sy, cl, sl, cr, sr = math.cos(yaw), math.sin(yaw), math.cos(lean), math.sin(lean), math.cos(roll), math.sin(roll)
    M = np.array([[cl, 0, sl], [0, 1, 0], [-sl, 0, cl]]) @ np.array([[1, 0, 0], [0, cr, -sr], [0, sr, cr]]) @ np.array([[cy, -sy, 0], [sy, cy, 0], [0, 0, 1]]); return [(tuple(M @ np.array(n, float)), d) for n, d in sides], M


# ------------------------------------------------------------------------------------------------------------ the isle of fire
def burnt(seed, high=27):
    """A tree the fire has been through: black, its limbs short, and in the cracks of its trunk it is still hot."""
    rng = random.Random(seed); lean = rng.uniform(-3, 3); hot = lambda q, n: (np.sin(q[:, 1] * 3 + q[:, 0] * 9 + seed) > .78) & (np.abs(np.sin(q[:, 0] * 23 + q[:, 1])) > .35) & (q[:, 0] < .9)
    S = [Limb((0, 0, -1), (lean * .5, 0, high * .5), 4.0, 2.9, of='char', marks=[('coal', hot)]), Limb((lean * .5, 0, high * .5), (lean, 0, high), 2.9, 1.2, of='char', marks=[('coal', hot)])] + [Limb((a * 2.6, 2, -1), (a * 6.6, 3.8, -1.2), 1.9, .7, of='char') for a in (-1, 1)] + [Limb((lean + d * .5, 0, high - 1), (lean + d * 1.6, 0, high + u), 1.0, .4, of='char') for d, u in ((-1, 4.5), (.7, 3))]
    for n, (side, at, out, up) in enumerate(((-1, .50, 9, 8), (1, .64, 10, 7), (-1, .84, 6, 6), (1, .92, 4, 7))[:3 + seed % 2]):
        side *= -1 if seed % 2 else 1; z = high * at; x0 = lean * at; mid = (x0 + side * out * .6, rng.uniform(0, 2), z + up * .3); S += [Limb((x0, 0, z), mid, 1.6, 1.1, of='char'), Limb(mid, (x0 + side * out, rng.uniform(0, 3), z + up), 1.1, .5, of='char'), Limb(mid, (mid[0] + side * 4, mid[1] + 1, mid[2] + 1), .8, .4, of='char')]
    return see(S, STUFF, (-18, 19, -high - 14, 10))


def spikes(k):
    """Obsidian that broke up out of the ground: black glass, each side of it one flat light."""
    sets = [[(0, 0, 17, 3.4, 0, 0), (-4.6, 1, 11, 2.7, 2.9, .44), (4.6, 1.4, 12, 2.7, .3, .40), (1, 3.4, 7, 2.2, 1.4, .5)], [(-2, 0, 14, 3.2, 3.2, .20), (3.6, .4, 10, 2.6, .1, .34), (0, 3.4, 6.4, 2.1, 1.2, .55)], [(1, 0, 20, 3.8, .2, .12), (-4.4, 1, 12, 2.8, 3.0, .36), (5, 2, 8, 2.3, .6, .5), (-1.6, 3.6, 6, 2.0, 1.9, .5)]][k]
    return see([crystal((x, y, -1), l, w, a, e, of='glass', own=.15 + .7 * (i % 2), turn=.2 + .6 * i) for i, (x, y, l, w, a, e) in enumerate(sets)], STUFF, (-16, 17, -30, 11))


def vent(k):
    """A small cone the ground has breathed out through; it is hot down there."""
    S = [drum((0, 0, 0), 8.6, 5.4, of='cinder', n=11, lean=.62, top=None), Round((-6, 3.4, .6), 2.7, 2.2, 1.9, of='cinder', own=.9), Round((6.4, 2.6, .4), 2.2, 1.9, 1.5, of='cinder', own=.1)]; r = lambda q: np.hypot(q[:, 0], q[:, 1])
    S[0].marks = [('dark', lambda q, n: (n[:, 2] > .9) & (r(q) < 4.3)), ('hot0', lambda q, n: (n[:, 2] > .9) & (r(q) < 3.4) & (q[:, 1] < 1.6)), ('hot1', lambda q, n: (n[:, 2] > .9) & (r(q) < 2.4) & (q[:, 1] < .9))]
    return see(S, STUFF, (-13, 14, -13, 9))


def skull(k):
    """What is left of something that had horns: its skull, half in the ash."""
    eye = lambda q, n: (n[:, 1] > .1) & (((np.abs(q[:, 0]) - .46) ** 2 / .050 + (q[:, 2] - .02) ** 2 / .085) < 1); nose = lambda q, n: (n[:, 1] > .2) & (np.abs(q[:, 0]) < .30) & (q[:, 2] < .05) & (q[:, 2] > -.35) & (np.abs(q[:, 0]) > .07)
    S = [Round((0, 0, 5.6), 7.0, 6.2, 5.8, of='bone', marks=[('dark', eye)]), Round((0, 5.0, 3.0), 4.2, 3.8, 3.4, of='bone', marks=[('dark', nose)])]
    for d in (-1, 1): S += [Limb((d * 5.6, -1, 8.6), (d * 10.6, -1, 10.4), 2.3, 1.9, of='bone'), Limb((d * 10.6, -1, 10.4), (d * 13.0, 0, 14.6), 1.9, 1.2, of='bone'), Limb((d * 13.0, 0, 14.6), (d * 11.8, 1, 18.6), 1.2, .5, of='bone')]
    return see(S, STUFF, (-17, 18, -24, 9))


# Rocks that stand in the magma: the coast's own (garden.stone, the owner's kind of rock), of the isle's stuff. What looks up is dark and cool under the smoke; what looks at us has the fire's light on it, and the more the nearer it is to that.
LAVA_ROCK = (ramp("#2f262f", "#3b2f39", "#5a3a3e", "#7c4a46", "#6f5f6c", "#88747f", "#a58f97", "#c2acb0"), ramp("#8f5650", "#ac6a58", "#c48266", "#d69c7c", "#e6bc9a"))
LAVA_ROCKS = [
    [(0, -5, 16, 8, 9)], [(-1, -6, 7, 7, 6)], [(-2, -6, 40, 6, 6), (4, -2, 1, 4, 3)], [(1, -6, 19, 7, 10)], [(2, -4, 28, 6, 5), (-4, -8, 13, 4, 4)], [(0, -5, 31, 8, 11)], [(-3, -4, 34, 5, 4), (3, -8, 22, 5, 5)], [(0, -5, 11, 8, 8)], [(-1, -6, 5, 6, 5)],
]
LAVA_CRAGS = [
    [(-3, -6, 7, 13, 20), (7, -2, 10, 8, 8)], [(2, -5, 10, 14, 15), (-9, -2, 40, 6, 6)], [(-4, -5, 19, 12, 17), (6, -3, 52, 9, 9), (12, -1, 5, 4, 3)], [(1, -6, 22, 14, 18), (-8, -1, 55, 7, 6), (10, -2, 8, 5, 5)], [(-5, -4, 4, 11, 11), (5, -7, 13, 9, 14), (9, -1, 2, 5, 4)],
]


def in_magma(stones):
    """The stones of one thing, the farther first, and along the foot of each the heat in it."""
    s = Sheet(96, 128, 48, 108)
    for (dx, dy, seed, r, high) in sorted(stones, key=lambda q: q[1]):
        st = garden.stone(seed, r, high); a, b = s.ox + dx - st.ox, s.oy + dy - st.oy; h, w = st.on.shape; rgb = np.asarray(st.rgb, float); new = rgb.copy()
        for old, to in ((garden.LAVENDER, LAVA_ROCK[0]), (garden.RIDGE, LAVA_ROCK[1]), (garden.WARMER, LAVA_ROCK[0]), (garden.RIDGE_WARM, LAVA_ROCK[1])):
            for p, q in zip(np.asarray(old, float), np.asarray(to, float)): new[(np.abs(rgb - p) < 1.5).all(-1)] = q
        for x in range(w):
            on = np.where(st.on[:, x])[0]
            if len(on) == 0: continue
            low = on.max()
            for k, (hot, much) in enumerate((("#ffb65e", .78), ("#e8743e", .62), ("#c8553a", .46), ("#b04c3c", .26), ("#9c4840", .12))):
                if low - k in on: new[low - k, x] = new[low - k, x] * (1 - much) + np.array([int(hot[i:i + 2], 16) for i in (1, 3, 5)], float) * much
        s.rgb[b:b + h, a:a + w][st.on] = new[st.on]; s.on[b:b + h, a:a + w] |= st.on
    return s


def lava_rocks(): return [in_magma(q) for q in LAVA_ROCKS]


def lava_crags(): return [in_magma(q) for q in LAVA_CRAGS]


# ------------------------------------------------------------------------------------------------------------ the isle of ruins
def box(c, a, b, h, of='ivory', over=None, share=0., own=.5, marks=None, turn=0.):
    """A box: so long, broad and high to each side of its middle; its foot at c's height."""
    u, v = (math.cos(turn), math.sin(turn), 0), (-math.sin(turn), math.cos(turn), 0); neg = lambda q: tuple(-w for w in q); return Hull((c[0], c[1], c[2] + h), [(u, a), (neg(u), a), (v, b), (neg(v), b), ((0, 0, 1), h), ((0, 0, -1), h)], of, over, share, own, marks)


flutes = lambda many, at=0.: (lambda q, n: (np.cos(np.arctan2(n[:, 1], n[:, 0]) * many + at) < -.25) & (np.abs(n[:, 2]) < .5))
def leaves(rng, where, many, r=(1.5, 2.6)):
    """Ivy: leaves in clumps along a line of places, some of them a little way off it."""
    S = []
    for k in range(many):
        t = rng.random() * (len(where) - 1); i = min(len(where) - 2, int(t)); p = np.array(where[i]) * (1 - t + i) + np.array(where[i + 1]) * (t - i); w = rng.uniform(*r); S.append(Round(p + np.array([rng.uniform(-1.6, 1.6), rng.uniform(-.6, 1.2), rng.uniform(-1.6, 1.6)]), w, w * .8, w * .7, of='ivy', own=rng.random()))
    return S


def column(k):
    """Columns: one that still stands, with what it held; two broken off; each with ivy up it."""
    rng = random.Random(130 + k); high = (37, 21, 12)[k]; S = [box((0, 0, 0), 7.6, 7.2, 1.3), drum((0, 0, 2.6), 6.3, 1.8, of='ivory', n=16), drum((0, 0, 4.2), 5.1, high - 4, of='ivory', n=18, lean=.012)]
    S[2].marks = [('groove', flutes(9)), ('groove', lambda q, n: (np.abs(q[:, 2] - 15.5) < .5) | (np.abs(q[:, 2] - 27) < .5))]
    if k == 0: S += [drum((0, 0, high), 6.0, 1.8, of='ivory', n=16), box((0, 0, high + 1.8), 7.8, 7.2, 1.7)]
    else: S[2].n = np.vstack([S[2].n, np.array([[.46 * (1 if k == 1 else -1), .12, .88]]) / np.linalg.norm([.46, .12, .88])]); S[2].d = np.append(S[2].d, (high - 6.5) * .88); S += [stone((8.5, 5.5, 1.2), 3.4, 2.8, 2.4, 3 + k, of='ivory'), stone((-8, 6.5, .9), 2.4, 2.0, 1.7, 8 + k, of='ivory')]
    way = [(-5.2, 3.0, 1), (-3.4, 5.0, 6), (1.0, 5.6, 11), (4.6, 3.4, 15), (4.8, 1.4, 20)] if k != 1 else [(5.0, 3, 1), (3.0, 5, 5), (-1, 5.6, 9), (-4.6, 3.4, 13)]; S += leaves(rng, way[:3 if k == 2 else 9], (26, 20, 12)[k]); return see(S, STUFF, (-16, 17, -52, 12))


def fallen(k):
    """A column that lies where it fell, in two pieces, over two tiles."""
    rng = random.Random(150 + k); ring = [((0, math.cos(6.283 * q / 16), math.sin(6.283 * q / 16)), 5.0) for q in range(16)]; fl = lambda q, n: (np.cos(np.arctan2(n[:, 2], n[:, 1]) * 9) < -.25) & (np.abs(n[:, 0]) < .5)
    S = [Hull((-7.5, 0, 4.6), ring + [((1, .1, .12), 8.0), ((-1, .05, 0), 8.2)], of='ivory', marks=[('groove', fl)], over='ivy', share=.10), Hull((9.4, 1.4, 4.4), ring + [((1, -.06, 0), 5.4), ((-1, .12, -.1), 6.2)], of='ivory', marks=[('groove', fl)], own=.8), stone((1.4, 7, .9), 2.6, 2.1, 1.8, 5, of='ivory')]; return see(S + leaves(rng, [(-15, 3, 2), (-10, 3.6, 7), (-4, 4, 9)], 16), STUFF, (-21, 22, -16, 11))


def arch(k):
    """A gate with nothing left behind it: two piers, and the arch between them still up, all but one end."""
    rng = random.Random(171 + k); S = []; joint = lambda q, n: (np.abs((q[:, 2] + 9) % 6.2) < .9) & (np.abs(n[:, 2]) < .5)
    for d in (-1, 1): S += [box((d * 17, 0, 0), 6.0, 5.6, 1.6), box((d * 17, 0, 3.2), 4.9, 4.7, 11.4, marks=[('groove', joint)], own=.4 + .1 * d), box((d * 17, 0, 26), 5.9, 5.5, 1.5)]
    many = 9
    for n in range(many):
        a = math.pi * (n + .5) / many
        if n == 1: continue
        x, z = math.cos(a) * 17, 29 + math.sin(a) * 15.5; c, s_ = math.cos(a), math.sin(a); S.append(Hull((x, 0, z), [((c, 0, s_), 4.7), ((-c, 0, -s_), 4.3), ((-s_, 0, c), 2.9 + .55), ((s_, 0, -c), 2.9 + .55), ((0, 1, 0), 4.5), ((0, -1, 0), 4.5)], of='ivory', own=rng.random()))
    S += [stone((9, 7.5, 1.6), 4.4, 3.4, 3.2, 21, of='ivory'), stone((3, 9.5, .9), 2.4, 2.0, 1.7, 22, of='ivory')]
    S += leaves(rng, [(-22, 4, 1), (-21, 5, 12), (-19, 5, 24), (-15, 5, 36), (-8, 5, 44), (0, 5, 48)], 74) + leaves(rng, [(-9, 5, 44), (-9.5, 5, 36), (-9, 5, 30)], 14, (1.2, 2.0)) + leaves(rng, [(1, 5, 47), (1.5, 5, 41)], 8, (1.2, 2.0)) + leaves(rng, [(20, 5, 1), (20, 5, 11)], 12)
    return see(S, STUFF, (-28, 29, -60, 14))


def face():
    """Somebody the city once thought a great deal of: a head of stone as broad as three tiles, on its back in the grass, its eyes shut."""
    roll = .92; cr, sr = math.cos(roll), math.sin(roll); M = np.array([[1, 0, 0], [0, cr, -sr], [0, sr, cr]]); T = np.array([0., 2.0, 7.0]); at = lambda x, up, out: tuple(M @ np.array([x, out, up], float) + T)        # x across the face, up toward its crown, out of it
    R_ = lambda x, up, out, a, h, b, of='ivory', **k: Round(at(x, up, out), a, b, h, roll=roll, of=of, **k); rng = random.Random(9)
    crack = lambda q, n: np.abs(q[:, 0] - .36 - .10 * np.sin(q[:, 2] * 9) - .18 * q[:, 2]) < .022
    S = [R_(0, 0, 0, 19, 25, 13, marks=[('groove', crack)]), R_(0, -16, 1.5, 12.5, 9.5, 11), R_(0, -19.6, 6.4, 5.4, 4.2, 5.6)]                                # the skull, the jaw, the chin
    S += [Limb(at(-1.0, 6.4, 12.2), at(0, -3.4, 16.6), 1.9, 2.9, of='ivory'), R_(-2.6, -4.2, 14.4, 2.1, 1.9, 2.3), R_(2.6, -4.2, 14.4, 2.1, 1.9, 2.3)]           # the nose
    for d in (-1, 1): S += [Limb(at(d * 2.2, 8.2, 12.6), at(d * 9.4, 9.2, 10.4), 1.9, 1.7, of='ivory'), Limb(at(d * 9.4, 9.2, 10.4), at(d * 14.0, 6.2, 6.6), 1.7, 1.2, of='ivory'), R_(d * 7.3, 3.4, 9.6, 4.6, 2.6, 2.9, marks=[('groove', lambda q, n: np.abs(q[:, 2] + .42) < .17)]), R_(d * 9.6, -4.6, 7.4, 5.4, 5.6, 4.0)]
    S += [R_(0, -9.6, 11.8, 5.8, 1.75, 2.4), R_(0, -12.9, 11.2, 4.9, 1.9, 2.5), Limb(at(-5.4, -11.2, 11.0), at(5.4, -11.2, 11.0), .75, .75, of='groove')]                          # the lips
    for n in range(11): a = math.pi * (n + .5) / 11; S.append(R_(math.cos(a) * 19.2, 12.0 + math.sin(a) * 14.0, 3.4, 4.5, 4.3, 5.2, own=rng.random(), marks=[('groove', lambda q, m: np.abs(np.hypot(q[:, 0], q[:, 2]) - .52) < .13)]))      # curls round its brow
    for n in range(10): a = math.pi * (n + .5) / 10; S.append(R_(math.cos(a) * 15.6, 11.0 + math.sin(a) * 9.4, 8.4, 3.2, 3.0, 3.8, own=rng.random(), marks=[('groove', lambda q, m: np.abs(np.hypot(q[:, 0], q[:, 2]) - .50) < .15)]))
    S += leaves(rng, [(-21, 2, 5), (-20, 11, 4), (-16, 20, 2), (-8, 26, 1)], 46, (1.8, 3.0)) + leaves(rng, [(21, 5, 4), (19, 14, 3), (13, 23, 1)], 30, (1.8, 3.0)) + leaves(rng, [(-22, 2, 6), (-20, -4, 14), (-17, -9, 21)], 20, (1.5, 2.4))
    return see(S, STUFF, (-33, 34, -44, 20))


def basin(k):
    """A basin of stone that still holds its water, a bowl in its middle, over three tiles."""
    r = lambda q: np.hypot(q[:, 0], q[:, 1]); up = lambda n: n[:, 2] > .9; rng = random.Random(210)
    S = [drum((0, 0, 0), 20.5, 2.4, of='ivory', n=12), drum((0, 0, 2.4), 18.6, 5.2, of='ivory', n=12, marks=None) if False else drum((0, 0, 2.4), 18.6, 5.2, of='ivory', n=12)]
    S[1].marks = [('water', lambda q, n: up(n) & (r(q) < 15.4)), ('deep', lambda q, n: up(n) & (r(q) < 15.4) & (q[:, 1] < -7.4 + .010 * q[:, 0] ** 2)), ('groove', lambda q, n: up(n) & (r(q) >= 15.4) & (r(q) < 16.3)), ('groove', lambda q, n: (np.abs(n[:, 2]) < .5) & (np.abs(q[:, 2] - 1.0) < .5))]
    S += [drum((0, 0, 6), 3.6, 7.5, of='ivory', n=12), drum((0, 0, 13.5), 3.2, 1.8, of='ivory', n=12, lean=-.9), drum((0, 0, 15.3), 7.2, 1.9, of='ivory', n=14, lean=-.3)]; S[4].marks = [('water', lambda q, n: up(n) & (r(q) < 5.7))]
    return see(S + leaves(rng, [(-20, 4, 1), (-17, 10, 4), (-12, 14, 6)], 24, (1.6, 2.6)) + leaves(rng, [(17, 9, 2), (19, 2, 3)], 10, (1.6, 2.6)), STUFF, (-26, 27, -24, 17))


def cypress(k):
    """A cypress: a flame of dark green."""
    rng = random.Random(230 + k); high = (50, 43, 56)[k % 3]; S = [Limb((0, 0, -1), (0, 0, 7), 2.0, 1.7, of='bark')]; many = int(high * 1.5)
    for n in range(many):
        u = n / (many - 1); z = 4 + (high - 4) * u; r = 7.2 * (math.sin(math.pi * min(1, (u * .86 + .16))) ** .75) * (1 - .30 * u); a = n * 2.39996 + rng.uniform(-.3, .3); S.append(Round((math.cos(a) * r * .55, math.sin(a) * r * .55, z), max(1.1, r * .62), max(1.1, r * .58), max(2.4, r * .95), of='cypress', own=rng.random()))
    P = see(S, STUFF, (-12, 13, -high - 8, 9)); o = dict(P)
    for (r, c), (w, t, i) in P.items():
        if w == 'cypress': f = ((r // 2) * 7 + ((c + (r // 2) % 2) // 2) * 13 + i * 5) % 7; o[r, c] = (w, max(0, min(5, t - 1 if f < 2 else t + 1 if f == 5 else t)), i)
    return o


# ------------------------------------------------------------------------------------------------------------ the palm isle
def blade(p0, way, long, rise, droop, wide, of='frond', own=.5, n=9, rib='rib'):
    """A great leaf: from a place that way over the ground (an angle), so long, up first and then over; as broad in its middle as that. Flat, light down its middle."""
    S, c, s_ = [], math.cos(way), math.sin(way); P = []
    for k in range(n): u = k / (n - 1); P.append(np.array([p0[0] + c * long * u, p0[1] + s_ * long * u * .8, p0[2] + rise * math.sin(u * 1.9) - droop * u * u]))
    for k in range(n - 1):
        u = (k + .5) / (n - 1); d = P[k + 1] - P[k]; w = wide * (math.sin(math.pi * min(1, u * .84 + .13)) ** .8); S.append(Round((P[k] + P[k + 1]) / 2, np.linalg.norm(d) * .72, max(.7, w), .75, yaw=math.atan2(d[1], d[0]), pitch=-math.atan2(d[2], math.hypot(d[0], d[1])), of=of, own=own, marks=[(rib, lambda q, m: np.abs(q[:, 1]) < .17)] if rib else None))
    return S


def banana(k):
    """A banana plant: a stem of old leaves, and the living ones from its head out over everything round it, each as long as a man; one of the three has fruit."""
    rng = random.Random(310 + k); top = (19, 15, 17)[k]; S = [Limb((0, 0, -1), (.6, 0, top * .6), 3.1, 2.5, of='pulp'), Limb((.6, 0, top * .6), (0, 0, top), 2.5, 1.5, of='pulp')]
    # Two that stand, behind; two that lie out to the sides; two that hang forward: each whole, and air between them.
    for n, (w, l, r, d, b) in enumerate(((-2.0, 11, 20, 4, 4.0), (-1.0, 12, 19, 5, 4.2), (-3.0, 20, 15, 16, 4.6), (-.12, 20, 15, 16, 4.6), (2.25, 15, 10, 18, 4.6), (.85, 15, 10, 18, 4.6))[:6 - (k == 1)]): S += blade((0, 0, top - 1), w + rng.uniform(-.16, .16), l * rng.uniform(.92, 1.05), r, d, b, own=(.15, .6, .35, .85, .5, .95)[n], n=10)
    if k == 0: S += [Limb((1, 3, top), (1.4, 6.2, top - 4), .8, .7, of='pulp')] + [Round((1.5 + 1.8 * math.cos(a), 6.6 + 1.3 * math.sin(a), top - 6.5 - 2.3 * (n // 5)), 1.15, 1.0, 2.2, of='fruit', own=rng.random()) for n in range(10) for a in [n * 1.2566 + .3]]
    return see(S, STUFF, (-28, 29, -48, 15))


def leafy(k):
    """Low, its leaves as broad as shields, each held up on a stalk and slit from its edge toward its middle: one behind, two out to the sides, two that come forward."""
    rng = random.Random(330 + k); S = []; slit = lambda q, m: (np.abs(np.sin(np.arctan2(q[:, 1], q[:, 0] + .25) * 4.5)) > .93) & (q[:, 0] ** 2 + q[:, 1] ** 2 > .40)
    for n, (x, y, z, a, r) in enumerate(((-2.6, -4.5, 10.5, -2.1, 5.0), (3.4, -4.2, 11.5, -1.0, 4.8), (-7.6, .2, 7.4, 3.1, 5.4), (7.8, .6, 7.0, .05, 5.4), (-4.6, 5.6, 4.6, 2.4, 5.2), (5.0, 6.0, 4.2, .75, 5.2), (.2, 2.4, 9.0, 1.4, 4.6))[:7 - (k == 1)]):
        x += rng.uniform(-.6, .6); z += rng.uniform(-.8, .8); S += [Limb((x * .15, y * .15, 0), (x * .8, y * .8, z), .7, .6, of='frond', own=.0), Round((x, y, z), r, r * .80, 1.0, yaw=a, pitch=.30, of='frond', own=(.2, .35, .6, .3, .8, .5, .95)[n], marks=[('rib', lambda q, m: (np.abs(q[:, 1]) < .10) & (q[:, 0] > -.75)), ('jungle', slit)])]
    return see(S, STUFF, (-17, 18, -24, 13))


def pineapple(k):
    """A pineapple, where it grows: on the ground, in the middle of a rosette of swords."""
    rng = random.Random(340 + k); S = []
    for n in range(13): a = n * 2.39996 + k; S += blade((0, 0, .5), a, rng.uniform(7.0, 9.4), 7.5, 4.5, 1.35, of='young' if n % 3 else 'frond', own=rng.random(), n=5, rib=None)
    eyes = lambda q, m: (np.cos(np.arctan2(q[:, 1], q[:, 0]) * 7 + q[:, 2] * 9) * np.cos(np.arctan2(q[:, 1], q[:, 0]) * 7 - q[:, 2] * 9)) < -.05
    S += [Round((0, 0, 8.4), 3.5, 3.3, 4.6, of='fruit', marks=[('ditch', eyes)])] + [Limb((0, 0, 12), (math.cos(a) * 3.2, math.sin(a) * 2.6, 16.6 - 1.2 * (n % 2)), 1.0, .4, of='frond', own=n / 7) for n in range(7) for a in [n * .8976]]; return see(S, STUFF, (-13, 14, -22, 9))


def banyan(k=0):
    """An old fig that has walked: from its boughs roots came down and stood, and now it is a small wood of its own under one crown, as broad as six tiles."""
    rng = random.Random(350); S = []
    for x, y, r in ((0, 0, 6.4), (-15, 4, 3.0), (14, 5, 3.3), (-24, -2, 2.2), (25, -1, 2.3), (-7, 8, 1.8), (8, 9, 1.9), (19, 7, 1.5)):
        S += [Limb((x, y, -1), (x * .93, y * .6, 16), r * 1.25, r * .9, of='root', own=rng.random()), Limb((x * .93, y * .6, 16), (x * .55, y * .2 - 2, 31), r * .9, r * .8, of='root', own=rng.random())] + [Limb((x + math.cos(a) * r, y + math.sin(a) * r * .8, .6), (x + math.cos(a) * r * 2.1, y + math.sin(a) * r * 1.6, -.6), r * .42, .5, of='root', own=rng.random()) for a in (.4, 1.5, 2.6)]
    for x, y, r in ((0, -6, 15), (-17, -3, 12.5), (17, -4, 12.5), (-30, 0, 9), (30, 0, 9), (-9, 5, 11.5), (10, 6, 11.5), (-22, 7, 9), (23, 7, 9), (0, 9, 10)):
        z = 37 + (8 if r > 12 else 3) - abs(x) * .17; S.append(Round((x, y, z), r, r * .86, r * .62, of='jungle', own=rng.random()))
        for n in range(int(r * 1.9)): a, u = rng.uniform(0, 6.283), rng.uniform(.25, 1.0); S.append(Round((x + math.cos(a) * r * u, y + math.sin(a) * r * .84 * u, z + r * .56 * math.sqrt(max(0, 1 - u * u)) + rng.uniform(-.6, 1.2)), rng.uniform(3.0, 4.6), rng.uniform(2.6, 3.8), rng.uniform(1.8, 2.6), of='jungle', own=rng.random()))
    for n in range(22): x = rng.uniform(-27, 27); y = rng.uniform(3, 11); z = 33 - abs(x) * .15; S.append(Limb((x, y, z), (x + rng.uniform(-1, 1), y + .6, z - rng.uniform(7, 19)), .8, .5, of='root' if n % 3 else 'jungle', own=rng.random()))
    for p in S:                                                                 # (drawn at two thirds, and stood up to its full height here)
        if isinstance(p, Limb): p.__init__(p.p * 1.34, p.q * 1.34, p.r0 * 1.24, p.r1 * 1.24, of=p.of, own=p.own)
        else: p.__init__(p.c * 1.34, *(p.size * 1.34), of=p.of, own=p.own)
    P = see(S, STUFF, (-58, 59, -88, 22)); o = dict(P)
    for (r, c), (w, t, i) in P.items():
        if w == 'jungle': f = ((r // 2) * 7 + ((c + (r // 2) % 2) // 2) * 13 + i * 5) % 9; o[r, c] = (w, max(0, min(5, t - 1 if f < 2 else t + 1 if f == 5 else t)), i)
    return o


def corals(k):
    """What grows on the bottom of the shallows: a small tree of red, a round one with furrows, and tubes."""
    rng = random.Random(360 + k); S = []
    if k == 0:
        def grow(p, d, r, n):
            q = p + d * (4.4 if n > 1 else 3.2); S.append(Limb(p, q, r, r * .8, of='coral', own=rng.random()))
            if n > 0:
                for a in (-.55, .5): e = np.array([d[0] + a + rng.uniform(-.15, .15), d[1] * .6 + rng.uniform(-.2, .25), d[2]]); grow(q, e / np.linalg.norm(e), r * .8, n - 1)
        for x, y, a in ((-3.4, 0, -.35), (2.6, .6, .30), (.2, 2.4, 0)): grow(np.array([x, y, -.5]), np.array([a, .05, .95]), 1.4, 2)
    elif k == 1: S = [Round((-1.4, 0, 1.4), 6.4, 5.6, 5.6, of='brain', marks=[('ditch', lambda q, m: np.abs(np.sin(q[:, 0] * 7 + 2.2 * np.sin(q[:, 1] * 6 + q[:, 2] * 3))) < .34)]), Round((6, 3, .6), 3.1, 2.8, 2.8, of='brain', own=.9, marks=[('ditch', lambda q, m: np.abs(np.sin(q[:, 0] * 5 + 2 * np.sin(q[:, 1] * 5))) < .36)])]
    else:
        for x, y, h_, r in ((-4, 0, 9, 2.1), (0, -1, 12.5, 2.5), (4.4, .6, 8, 2.0), (-1.6, 3, 6, 1.8), (2.8, 3.6, 4.6, 1.6)): S.append(drum((x, y, -.5), r, h_, of='sponge', own=rng.random(), n=10, lean=-.05, top=None)); S[-1].marks = [('mouth', lambda q, m, r=r: (m[:, 2] > .9) & (np.hypot(q[:, 0], q[:, 1]) < r * .66))]
    return see(S, STUFF, (-13, 14, -18, 9))


def hammock(k=0):
    """Somebody has found out how to live here: a hammock between two posts, over three tiles."""
    S = [Limb((-21, 0, -1), (-22.6, 0, 19), 1.7, 1.4, of='root'), Limb((21, 0, -1), (22.6, 0, 19), 1.7, 1.4, of='root', own=.8)]; n = 15; P = [np.array([-14 + 28 * i / (n - 1), .6, 8.2 + 5.4 * ((i / (n - 1) - .5) * 2) ** 2]) for i in range(n)]
    for a, b in ((np.array([-22.2, 0, 16]), P[0]), (np.array([22.2, 0, 16]), P[-1])):
        for y in (-3.0, 0, 3.2): S.append(Limb(a, b + np.array([0, y, .8]), .45, .45, of='cord'))
    for i in range(n - 1):
        d = P[i + 1] - P[i]; w = 5.4 * (1 - .32 * abs((i + .5) / (n - 1) - .5) * 2); S.append(Round((P[i] + P[i + 1]) / 2, np.linalg.norm(d) * .8, w, 1.5, pitch=-math.atan2(d[2], d[0]), of=('cloth', 'cloth', 'white', 'cloth', 'white', 'cloth', 'cloth')[i % 7], own=.5))
    S.append(Round((-9.6, .2, 12.4), 3.4, 3.9, 1.6, of='white', own=.9, pitch=.35)); return see(S, STUFF, (-28, 29, -24, 9))


def blossoms(k, of="red"):
    """Hibiscus: great open flowers over dark leaves."""
    from greenery import Plant; import greenery as G; p = Plant(); rng = random.Random(380 + k); tones = lambda s_: [tuple(int(c[i:i + 2], 16) for i in (1, 3, 5)) for c in s_.split()]
    for a, b, c in ((-6.6, 4, 7), (6.4, 3.6, 6.4), (-4.4, 8, 11.5), (4.6, 8, 11), (0, 9, 13.5), (-7, 1.6, 2.4), (7, 1.5, 2)): p.leaf([(a * .2, 0), (a * .6, b), (a, c)], 3, rng.uniform(-.3, .3), .9, dark=.16)
    F = (["..aBa..", ".aBBCa.", "aBBoCCa", ".abYcb.", "aabYbba", ".aa.aa."], [".aBa.", "aBBCa", "abYCb", ".aYb.", "aa.ab"])
    for n, (x, y) in enumerate([[(-3.6, 7.6), (3.4, 11.0)], [(2.8, 7.4), (-3.2, 11.4), (-5.6, 4.0)], [(0, 9.6), (5.2, 5.2)]][k % 3]): p.stamp(F[(n + k) % 2], x, y, {"a": 1, "b": 2, "c": 2, "B": 3, "C": 3, "o": 0, "Y": 6}, 1)
    p.settle(); return p.sheet(tones("#17402f #1f5238 #2a683f #3c8447 #5da250 #92c466 #cfe79c"), tones(dict(red="#7c1830 #b02a3c #dc4846 #f77c64 #ffae92 #ffd24a #ffe88a", gold="#9a5a14 #cc8420 #f0b030 #ffd75a #ffeb9a #d8502e #f07a40")[of]))


# ------------------------------------------------------------------------------------------------------------ the quiet isle
def lighthouse(k=0):
    """A lighthouse, red and white, six tiles high: a foot of grey stone, a gallery with a rail, a lamp behind glass under a red cap. Seen from far out on the sea of a night."""
    taper = .082; tower = drum((0, 0, 5), 15.4, 76, n=26, lean=taper, of='chalk'); z = lambda q: q[:, 2]; front = lambda q, x, w: (np.abs(q[:, 0] - x) < w) & (q[:, 1] > 0)
    tower.marks = [('brick', lambda q, n: ((z(q) + 1) // 15.4).astype(int) % 2 == 1), ('pane', lambda q, n: front(q, -2.5, 2.1) & (np.abs(z(q) - 24) < 3.4)), ('lamp', lambda q, n: front(q, -2.5, 1.3) & (np.abs(z(q) - 24) < 2.5)), ('pane', lambda q, n: front(q, 2.5, 2.0) & (np.abs(z(q) - 54.5) < 3.2)), ('lamp', lambda q, n: front(q, 2.5, 1.2) & (np.abs(z(q) - 54.5) < 2.3))]
    blocks = lambda q, n: (np.abs(n[:, 2]) < .6) & ((np.abs(z(q) % 3.4) < .55) | (np.cos(np.arctan2(q[:, 1], q[:, 0]) * 15 + 3.14 * (z(q) // 3.4)) > .93))
    S = [drum((0, 0, 0), 19.0, 6.8, n=18, lean=.10, of='slate'), tower, drum((0, 0, 79), 12.6, 2.6, n=22, of='slate'), drum((0, 0, 81.6), 7.0, 11.0, n=14, of='lamp'), drum((0, 0, 92.6), 9.4, 1.4, n=18, of='brick'), drum((0, 0, 94), 8.6, 8.4, n=18, lean=.92, of='brick'), Round((0, 0, 102.4), 1.7, 1.7, 1.9, of='chalk')]
    S[0].marks = [('seams', blocks)]; S[3].marks = [('pane', lambda q, n: (np.abs(n[:, 2]) < .5) & ((np.abs(np.abs(q[:, 0]) - 2.6) < .5) | (np.abs(np.abs(q[:, 0]) - 6.0) < .45)))]
    for n in range(16): a = 6.2832 * n / 16; S.append(Limb((math.cos(a) * 11.6, math.sin(a) * 11.6, 81), (math.cos(a) * 11.6, math.sin(a) * 11.6, 86.2), .45, .45, of='seams'))
    for n in range(40): a, b = 6.2832 * n / 40, 6.2832 * (n + 1) / 40; S.append(Limb((math.cos(a) * 11.6, math.sin(a) * 11.6, 86.4), (math.cos(b) * 11.6, math.sin(b) * 11.6, 86.4), .55, .55, of='slate', own=.9))
    return see(S, STUFF, (-26, 27, -112, 15))


def bench(k=0):
    """A bench to look at the sea from, over two tiles."""
    S = []
    for x in (-10, 10): S += [box((x, 2.4, 0), .9, .9, 2.4, of='plank'), box((x, -2.2, 0), .9, .9, 5.6, of='plank')]
    S += [box((0, 1.8, 4.8), 12.4, 1.0, .5, of='plank', own=.9), box((0, -.4, 4.8), 12.4, 1.0, .5, of='plank', own=.3), box((0, -2.2, 7.6), 12.4, .5, .9, of='plank', own=.7), box((0, -2.2, 10.6), 12.4, .5, .9, of='plank', own=.4)]; return see(S, STUFF, (-17, 18, -18, 8))


WRITTEN = [
    ("BurntTrees", lambda: [sheet(burnt(k), STUFF) for k in (1, 2, 4)], "Trees the fire has been through."), ("GlassSpikes", lambda: [sheet(spikes(k), STUFF) for k in range(3)], "Obsidian that broke up out of the ground."), ("Vents", lambda: [sheet(vent(0), STUFF)], "A small cone the ground breathes out through."),
    ("Columns", lambda: [sheet(column(k), STUFF) for k in range(3)], "A column that stands and two broken off, ivy up them."), ("FallenColumns", lambda: [sheet(fallen(0), STUFF)], "One that lies where it fell, over two tiles."), ("Arches", lambda: [sheet(arch(0), STUFF)], "A gate with nothing left behind it, over three tiles."),
    ("StoneFaces", lambda: [sheet(face(), STUFF)], "A head of stone on its back in the grass, over four tiles."), ("Basins", lambda: [sheet(basin(0), STUFF)], "A basin that still holds its water, over three tiles."), ("Cypresses", lambda: [sheet(cypress(k), STUFF) for k in range(3)], "Cypresses."),
    ("Bananas", lambda: [sheet(banana(k), STUFF) for k in range(3)], "Banana plants, one with fruit."), ("ShieldLeaves", lambda: [sheet(leafy(k), STUFF) for k in range(3)], "Low, with leaves like shields."), ("Pineapples", lambda: [sheet(pineapple(k), STUFF) for k in range(2)], "Pineapples where they grow."),
    ("Banyans", lambda: [sheet(banyan(), STUFF)], "An old fig that is a small wood of its own, over four tiles at its foot."), ("Corals", lambda: [sheet(corals(k), STUFF) for k in range(3)], "What grows on the bottom of the shallows."), ("Hammocks", lambda: [sheet(hammock(), STUFF)], "A hammock between two posts, over three tiles."),
    ("Hibiscus", lambda: [blossoms(k) for k in range(3)] + [blossoms(k, "gold") for k in range(3)], "Hibiscus, three red and three gold."),
    ("Lighthouses", lambda: [sheet(lighthouse(), STUFF)], "A lighthouse, over three tiles at its foot."), ("Benches", lambda: [sheet(bench(), STUFF)], "A bench to look at the sea from, over two tiles."),
    ("LavaRocks", lava_rocks, "Rocks that stand in the magma."), ("LavaCrags", lava_crags, "And great ones, over two tiles."),
    ("HornedSkulls", lambda: [sheet(skull(0), STUFF)], "A skull with horns."), ("GreatSwords", lambda: [giantsword.sword(False)], "A sword for somebody as high as a house, over three tiles."), ("GreatSwordsFull", lambda: [giantsword.sword(True)], "And as it is when the magma has climbed all the way up in it."),
]


if __name__ == "__main__":
    which = sys.argv[1] if len(sys.argv) > 1 else "fire"
    sets = dict(fire=lambda: [burnt(1), burnt(2), burnt(4), spikes(0), spikes(1), spikes(2), vent(0), skull(0)], ruin=lambda: [column(0), column(1), column(2), fallen(0), arch(0), face(), basin(0), cypress(0), cypress(1)], palm=lambda: [banana(0), banana(1), leafy(0), leafy(1), pineapple(0), banyan(), corals(0), corals(1), corals(2), hammock()], quiet=lambda: [lighthouse(), bench()])
    print(board([colours(p, STUFF) for p in sets[which]()], "/tmp/probe/lands/i.png", 5, ground=dict(fire=(84, 74, 88), ruin=(136, 150, 84), palm=(226, 204, 150), quiet=(128, 168, 74))[which]))
