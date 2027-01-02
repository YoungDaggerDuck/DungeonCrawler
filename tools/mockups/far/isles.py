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
import ember  # noqa: E402
import garden  # noqa: E402
import giantsword  # noqa: E402
import quietly  # noqa: E402
import ruins  # noqa: E402
import tropics  # noqa: E402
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


def leaves(rng, where, many, r=(1.5, 2.6)):
    """Ivy: leaves in clumps along a line of places, some of them a little way off it."""
    S = []
    for k in range(many):
        t = rng.random() * (len(where) - 1); i = min(len(where) - 2, int(t)); p = np.array(where[i]) * (1 - t + i) + np.array(where[i + 1]) * (t - i); w = rng.uniform(*r); S.append(Round(p + np.array([rng.uniform(-1.6, 1.6), rng.uniform(-.6, 1.2), rng.uniform(-1.6, 1.6)]), w, w * .8, w * .7, of='ivy', own=rng.random()))
    return S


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
FIG = [(-8, 84, 15, 9, -26), (18, 82, 15, 9, -24), (-34, 70, 16, 11.5, -12), (36, 69, 16, 11.5, -11), (1, 73, 24, 14, -10), (-52, 57, 11, 9, 0), (53, 56, 11, 9, 1), (-22, 58, 18, 13, 6), (21, 57, 19, 13, 7), (-42, 45, 14, 10.5, 16), (43, 44, 14, 10.5, 17), (0, 47, 20, 12.5, 20), (-22, 40, 13, 9, 26), (23, 40, 13, 9, 26)]
BEARDS = [(-50, 42, 4, 13), (-41, 36, 6, 20), (-34, 35, 4, 11), (-24, 33, 5, 15), (-9, 35, 4, 10), (10, 35, 5, 12), (25, 33, 4, 13), (37, 35, 6, 19), (44, 36, 4, 12), (52, 42, 4, 11)]


def banyan(k=0):
    """An old fig that has walked: from its boughs roots came down and stood, and now it is a small wood of its own under one crown, as broad as six tiles. A Sheet: its crown is built as all leaf trees' are (leafcrowns.py), and what stands under it lies in its shade."""
    import leafcrowns as C
    rng = random.Random(350); S = []
    for x, y, r in ((0, 0, 6.4), (-15, 4, 3.0), (14, 5, 3.3), (-24, -2, 2.2), (25, -1, 2.3), (-7, 8, 1.8), (8, 9, 1.9), (19, 7, 1.5)):
        S += [Limb((x, y, -1), (x * .93, y * .6, 16), r * 1.25, r * .9, of='root', own=rng.random()), Limb((x * .93, y * .6, 16), (x * .55, y * .2 - 2, 31), r * .9, r * .8, of='root', own=rng.random())]
        S += [Limb((x + math.cos(a) * r, y + math.sin(a) * r * .8, .6), (x + math.cos(a) * r * 2.1, y + math.sin(a) * r * 1.6, -.6), r * .42, .5, of='root', own=rng.random()) for a in (.4, 1.5, 2.6)]
    for n in range(16): x = rng.uniform(-27, 27); y = rng.uniform(3, 11); z = 33 - abs(x) * .15; S.append(Limb((x, y, z), (x + rng.uniform(-1, 1), y + .6, z - rng.uniform(7, 19)), .8, .5, of='root', own=rng.random()))
    for p in S: p.__init__(p.p * 1.34, p.q * 1.34, p.r0 * 1.24, p.r1 * 1.24, of=p.of, own=p.own)        # (drawn at two thirds, and stood up to its full height here)
    r = sheet(see(S, STUFF, (-58, 59, -88, 22)), STUFF); c = C.Canvas([d[:4] for d in FIG], 7, across=140, high=130, foot=24).lay(C.crown(FIG, 7, C.JUNGLE))
    for n, (x, y, wide, long) in enumerate(BEARDS): c.beard(x, y, wide, long, 7 + n * 3)
    o = Sheet(c.W, c.H, c.ox, c.oy); rgb = np.zeros(o.rgb.shape); i0, j0 = np.nonzero(r.on); i, j = i0 - r.oy + c.oy, j0 - r.ox + c.ox; ok = (i >= 0) & (i < c.H) & (j >= 0) & (j < c.W); o.on[i[ok], j[ok]] = True; rgb[i[ok], j[ok]] = np.asarray(r.rgb, float)[i0[ok], j0[ok]]; far = np.full(c.on.shape, 99)
    for d in range(12, 0, -1): far[np.roll(c.on, d, 0) & ~c.on] = d
    m = o.on & ~c.on; rgb[m] *= np.where(far[m][:, None] < 99, (.52 + .04 * far[m])[:, None] * np.array([1, 1, 1.06]), 1); o.rgb[:] = np.clip(np.round(rgb), 0, 255); T = np.asarray(C.ramp(*C.JUNGLE.split()), float); o.rgb[c.on] = T[np.clip(np.round(c.t[c.on]).astype(int), 0, 6)]; o.on |= c.on; return o


def hammock(k=0):
    """Somebody has found out how to live here: a hammock between two posts, over three tiles."""
    S = [Limb((-21, 0, -1), (-22.6, 0, 19), 1.7, 1.4, of='root'), Limb((21, 0, -1), (22.6, 0, 19), 1.7, 1.4, of='root', own=.8)]; n = 15; P = [np.array([-14 + 28 * i / (n - 1), .6, 8.2 + 5.4 * ((i / (n - 1) - .5) * 2) ** 2]) for i in range(n)]
    for a, b in ((np.array([-22.2, 0, 16]), P[0]), (np.array([22.2, 0, 16]), P[-1])):
        for y in (-3.0, 0, 3.2): S.append(Limb(a, b + np.array([0, y, .8]), .45, .45, of='cord'))
    for i in range(n - 1):
        d = P[i + 1] - P[i]; w = 5.4 * (1 - .32 * abs((i + .5) / (n - 1) - .5) * 2); S.append(Round((P[i] + P[i + 1]) / 2, np.linalg.norm(d) * .8, w, 1.5, pitch=-math.atan2(d[2], d[0]), of=('cloth', 'cloth', 'white', 'cloth', 'white', 'cloth', 'cloth')[i % 7], own=.5))
    S.append(Round((-9.6, .2, 12.4), 3.4, 3.9, 1.6, of='white', own=.9, pitch=.35)); return see(S, STUFF, (-28, 29, -24, 9))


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
    ("BurntTrees", lambda: [ember.tree(k) for k in range(4)], "Trees the fire has been through, and is in still: two that stand and two snapped off."), ("GlassSpikes", lambda: [ember.glass(k) for k in range(5)], "Obsidian that broke up out of the ground."), ("Vents", lambda: [ember.vent(k) for k in range(3)], "Mouths the ground breathes through, in a ring of stones."),
    ("Columns", lambda: [ruins.column(k) for k in range(5)], "Two columns that stand and three broken off, ivy up them."), ("FallenColumns", lambda: [ruins.fallen()], "A length of one that lies, and a drum beside it, over two tiles."), ("Arches", lambda: [ruins.gate()], "The gate of the city, one shoulder of it down, over three tiles."), ("Cypresses", lambda: [sheet(cypress(k), STUFF) for k in range(3)], "Cypresses."),
    ("StoneFaces", lambda: [sheet(face(), STUFF)], "A head of stone on its back in the grass, over four tiles."), ("Basins", lambda: [ruins.basin()], "A basin that still holds its water, over three tiles."),
    ("Bananas", lambda: [tropics.banana(k) for k in range(3)], "Banana plants, two of them bearing."), ("BananasPicked", lambda: [tropics.banana(k, False) for k in range(3)], "The same with nobody's fruit on them."), ("ShieldLeaves", lambda: [tropics.shield(k) for k in range(3)], "Shield leaf: hearts on stalks of their own."), ("Pineapples", lambda: [tropics.pineapple(k) for k in range(3)], "Pineapples."),
    ("Banyans", lambda: [banyan()], "An old fig that is a small wood of its own, over four tiles at its foot."), ("Corals", lambda: [tropics.coral(k) for k in range(6)], "What grows on the bottom of the shallows: a fan of red twigs, a thing like a brain, a bundle of tubes; two of each."), ("Hammocks", lambda: [sheet(hammock(), STUFF)], "A hammock between two posts, over three tiles."),
    ("Hibiscus", lambda: [tropics.hibiscus(k) for k in range(3)] + [tropics.gold(k) for k in range(3)], "Hibiscus, three red and three gold."),
    ("Lighthouses", lambda: [quietly.lighthouse()], "A lighthouse, over three tiles at its foot."), ("Benches", lambda: [quietly.bench()], "A bench to look at the sea from, over two tiles."),
    ("LavaRocks", lava_rocks, "Rocks that stand in the magma."), ("LavaCrags", lava_crags, "And great ones, over two tiles."),
    ("Pumices", lambda: [ember.pumice(k) for k in range(4)], "Pale stones so light that they float."),
    ("HornedSkulls", lambda: [sheet(skull(0), STUFF)], "A skull with horns."), ("GreatSwords", lambda: [giantsword.sword(False)], "A sword for somebody as high as a house, over three tiles."), ("GreatSwordsFull", lambda: [giantsword.sword(True)], "And as it is when the magma has climbed all the way up in it."),
]


if __name__ == "__main__":
    which = sys.argv[1] if len(sys.argv) > 1 else "fire"
    sets = dict(fire=lambda: [skull(0)], ruin=lambda: [face(), cypress(0), cypress(1)], palm=lambda: [banyan(), hammock()], quiet=lambda: [lighthouse(), bench()])
    print(board([colours(p, STUFF) for p in sets[which]()], "/tmp/probe/lands/i.png", 5, ground=dict(fire=(84, 74, 88), ruin=(136, 150, 84), palm=(226, 204, 150), quiet=(128, 168, 74))[which]))
