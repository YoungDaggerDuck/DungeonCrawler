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


WRITTEN = [
    ("BurntTrees", lambda: [sheet(burnt(k), STUFF) for k in (1, 2, 4)], "Trees the fire has been through."), ("GlassSpikes", lambda: [sheet(spikes(k), STUFF) for k in range(3)], "Obsidian that broke up out of the ground."), ("Vents", lambda: [sheet(vent(0), STUFF)], "A small cone the ground breathes out through."),
    ("HornedSkulls", lambda: [sheet(skull(0), STUFF)], "A skull with horns."), ("GreatSwords", lambda: [sheet(greatsword(), STUFF)], "A sword for somebody as high as a house, over three tiles."),
]


if __name__ == "__main__":
    which = sys.argv[1] if len(sys.argv) > 1 else "fire"
    sets = dict(fire=lambda: [burnt(1), burnt(2), burnt(4), spikes(0), spikes(1), spikes(2), vent(0), skull(0), greatsword()])
    print(board([colours(p, STUFF) for p in sets[which]()], "/tmp/probe/lands/i.png", 5, ground=(84, 74, 88)))
