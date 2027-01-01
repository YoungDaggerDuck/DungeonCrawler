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
from space import Hull, Limb, Round, Stuff, board, colours, crystal, drum, see, shade, sheet, stone  # noqa: E402,F401

STUFF = dict(
    char=Stuff("#2a242b #3a3239 #4d434a #655a5f #82757a", base=.4, gain=3.6, dark=.9, shut=.9, vary=.4), coal=Stuff("#c0421c #f07a28 #ffc060", base=.4, gain=2.0, dark=.2, shut=.2, shines=True),
    glass=Stuff("#241f33 #352e4c #4d436c #73669a #aca0d4 #f2edff", base=.5, gain=4.4, dark=.8, shut=.8, vary=1.0), cinder=Stuff("#332d39 #443c4a #584e5d #706575 #8d8191", base=.5, gain=3.8, vary=.5),
    hot0=Stuff("#8e3324 #b5452a #d0603a", base=.3, gain=1.8, dark=.2, shut=.2, shines=True), hot1=Stuff("#e0622a #f58a36 #ffb25a", base=.3, gain=1.8, dark=.2, shut=.2, shines=True), hot2=Stuff("#ffb648 #ffdc80 #fff6c8", base=.3, gain=1.9, dark=.1, shut=.1, shines=True),
    iron=Stuff("#35333f #4b4a5a #686878 #8c8d9c #b6b9c6 #e2e6ee", base=.3, gain=4.6, dark=1.0, shut=.9, vary=.2), rust=Stuff("#4a2e2a #6b4034 #8c5640 #ae7452", base=.5, gain=3.0), gild=Stuff("#6a4a24 #96702e #c49c40 #e8c868 #fbeaa4", base=.5, gain=3.8),
    ivory=Stuff("#6c6459 #8d8475 #ada38e #cbc1a9 #e5dcc6 #f8f2e0", base=.6, gain=4.5, dark=1.1, shut=1.2, vary=.3), groove=Stuff("#5f574e #7b7265 #978d7b #b2a892 #cbc2ac", base=.4, gain=3.9, dark=1.0, shut=1.0, vary=.3),
    ivy=Stuff("#21442f #2e5f39 #437e44 #649f53 #94c467 #c6e28c", base=.6, gain=4.2, dark=.9, shut=.9, vary=1.3), cypress=Stuff("#1d3a33 #27503f #376a4e #50875e #78a672 #a9ca92", base=.5, gain=4.4, dark=1.0, shut=1.2, vary=.7),
    water=Stuff("#2a7f8a #3c9ea2 #63c0b8 #a6e4d4", base=1.0, gain=1.0, dark=.8, shut=.2), deep=Stuff("#1f5f70 #2b7682", base=.6, gain=.6), bark=Stuff("#4a3c36 #66544a #857060", base=.5, gain=2.6),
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


def greatsword():
    """A sword for somebody as high as a house, where it was left: point down in the fire, hot where it goes in."""
    lean, roll, yaw = .16, -.05, .22; w, t, long = 7.2, 2.7, 64.0; bevel = 1 / math.hypot(w, t)
    sides = [((t, w, 0), w * t * bevel), ((-t, w, 0), w * t * bevel), ((t, -w, 0), w * t * bevel), ((-t, -w, 0), w * t * bevel), ((0, 0, 1), long), ((0, 0, -1), 8)]
    P, M = turned(sides, yaw, lean, roll); at = lambda x, y, z: tuple(M @ np.array([x, y, z], float)); own = lambda q: q @ M
    S = [Hull((0, 0, 0), P, of='iron', marks=[('rust', lambda q, n: (np.sin(own(q)[:, 2] * .55 + own(q)[:, 0] * .9) + np.sin(own(q)[:, 2] * .23 - own(q)[:, 0] * .5) > 1.35) & (own(q)[:, 2] > 26)), ('iron', lambda q, n: np.zeros(len(q), bool)), ('hot0', lambda q, n: own(q)[:, 2] < 21 + 2.5 * np.sin(own(q)[:, 0])), ('hot1', lambda q, n: own(q)[:, 2] < 13 + 1.6 * np.sin(own(q)[:, 0] * 1.3)), ('hot2', lambda q, n: own(q)[:, 2] < 5.5)])]
    g, _ = turned([((1, 0, 0), 15), ((-1, 0, 0), 15), ((0, 1, 0), 3.4), ((0, -1, 0), 3.4), ((0, 0, 1), 2.6), ((0, 0, -1), 2.6)], yaw, lean, roll); S += [Hull(at(0, 0, long + 2), g, of='gild')] + [Round(at(d * 15.6, 0, long + 2), 3.3, 3.3, 3.6, of='gild') for d in (-1, 1)]
    S += [Limb(at(0, 0, long + 4), at(0, 0, long + 20), 2.5, 2.3, of='rust', marks=[('dark', lambda q, n: np.abs((q[:, 0] * 16) % 3.2) < .9)]), Round(at(0, 0, long + 23), 4.0, 3.7, 4.0, of='gild'), Round(at(0, 2.8, long + 2), 2.6, 1.9, 2.4, of='coal')]
    S += [Round((.6, .4, -.4), 11.5, 7.6, 1.2, of='hot2'), Round((.4, 1.2, -.7), 15.5, 10.4, 1.2, of='hot1')]                  # (and round it the fire is the brighter for it)
    return see(S, STUFF, (-22, 34, -98, 12))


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


WRITTEN = [
    ("BurntTrees", lambda: [sheet(burnt(k), STUFF) for k in (1, 2, 4)], "Trees the fire has been through."), ("GlassSpikes", lambda: [sheet(spikes(k), STUFF) for k in range(3)], "Obsidian that broke up out of the ground."), ("Vents", lambda: [sheet(vent(0), STUFF)], "A small cone the ground breathes out through."),
    ("Columns", lambda: [sheet(column(k), STUFF) for k in range(3)], "A column that stands and two broken off, ivy up them."), ("FallenColumns", lambda: [sheet(fallen(0), STUFF)], "One that lies where it fell, over two tiles."), ("Arches", lambda: [sheet(arch(0), STUFF)], "A gate with nothing left behind it, over three tiles."),
    ("StoneFaces", lambda: [sheet(face(), STUFF)], "A head of stone on its back in the grass, over four tiles."), ("Basins", lambda: [sheet(basin(0), STUFF)], "A basin that still holds its water, over three tiles."), ("Cypresses", lambda: [sheet(cypress(k), STUFF) for k in range(3)], "Cypresses."),
    ("HornedSkulls", lambda: [sheet(skull(0), STUFF)], "A skull with horns."), ("GreatSwords", lambda: [sheet(greatsword(), STUFF)], "A sword for somebody as high as a house, over three tiles."),
]


if __name__ == "__main__":
    which = sys.argv[1] if len(sys.argv) > 1 else "fire"
    sets = dict(fire=lambda: [burnt(1), burnt(2), burnt(4), spikes(0), spikes(1), spikes(2), vent(0), skull(0), greatsword()], ruin=lambda: [column(0), column(1), column(2), fallen(0), arch(0), face(), basin(0), cypress(0), cypress(1)])
    print(board([colours(p, STUFF) for p in sets[which]()], "/tmp/probe/lands/i.png", 5, ground=dict(fire=(84, 74, 88), ruin=(136, 150, 84), palm=(226, 204, 150), quiet=(128, 168, 74))[which]))
