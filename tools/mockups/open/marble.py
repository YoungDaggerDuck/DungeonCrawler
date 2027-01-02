# What somebody has begun in the marble and not finished (milestone 31; the owner, 30 December 2026: "Marble - like half-sculpted face etc."): a face that is half out of its block, a hand, somebody as far as the shoulders, a scaffold, tools, chips.
#
#   python3 -W ignore tools/mockups/open/marble.py out.png

import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
from space import Hull, Limb, Round, Stuff, drum, see, sheet, stone  # noqa: E402

STUFF = {
    "marble": Stuff("#7c7e96 #9a9cb2 #b8bacb #d2d4e0 #e8e9ef #f8f8fb", 1.0, 4.1, 1.2, 1.5, .25), "rough": Stuff("#70728c #8c8ea6 #a8aabe #c2c4d2 #dadce4 #eeeef3", .9, 4.1, 1.2, 1.5, .9), "cut": Stuff("#686a84 #82849c #9c9eb4", .9, 1.8, .7, .8, .3), "vein": Stuff("#8c8ea8 #a6a8be #bec0d0", 1.0, 2.4, .8, 1.0, .2),
    "wood": Stuff("#4a382e #6c523e #907052 #b4926c #d4b48c", 1.0, 3.5, 1.1, 1.3, .7), "rope": Stuff("#8a7250 #b49a70 #dcc69a", 1.0, 2.0, .7, .8, .3), "iron": Stuff("#3c404e #5a6072 #7e8698 #aab2c0", .9, 3.0, .9, 1.0, .3), "cloth": Stuff("#6c3a3c #92504a #b87260 #d89c80", 1.0, 2.8, .9, 1.0, .4),
}


def broken(places, seed, of="rough"):
    """Stones close together, as a block is where nobody has smoothed it yet."""
    rng = random.Random(seed); return [stone((x, y, z), a, b, h, seed * 7 + i, of=of, own=rng.random(), flat=.05, rough=.16) for i, (x, y, z, a, b, h) in enumerate(places)]


def face(k=0):
    """A face as high as two people: brow, nose and mouth are there, one eye is shut, curls to one side; the other half of it is rock still. Four tiles broad, two deep."""
    c = -5.0; S = [Round((c, 4, 27), 17.5, 12.5, 23.0, of="marble", own=.5), Round((c, 8.4, 41), 13.0, 7.0, 8.0, of="marble", own=.6), Round((c, 10.5, 11.0), 7.0, 5.4, 6.2, of="marble", own=.55)]
    S += [Limb((c - 11, 12.6, 35.0), (c - 5.4, 16.6, 36.4), 2.2, 2.0, of="marble", own=.8), Limb((c - 5.4, 16.6, 36.4), (c - .8, 16.8, 34.4), 2.0, 2.2, of="marble", own=.8), Limb((c + 1.2, 16.8, 34.4), (c + 6.2, 16.4, 36.4), 2.2, 2.0, of="marble", own=.7)]
    S += [Limb((c, 16.0, 35.0), (c, 20.4, 24.4), 2.0, 3.0, of="marble", own=.9), Round((c - 2.9, 18.4, 23.2), 2.1, 2.2, 1.9, of="marble", own=.5), Round((c + 2.9, 18.4, 23.2), 2.1, 2.2, 1.9, of="marble", own=.3)]
    for s in (-1, 1): S += [Round((c + s * 6.6, 14.8, 31.0), 4.6, 3.0, 3.0, of="marble", own=.6), Limb((c + s * 2.9, 16.6, 29.8), (c + s * 6.8, 17.4, 28.9), .75, .8, of="cut"), Limb((c + s * 6.8, 17.4, 28.9), (c + s * 10.6, 14.6, 30.2), .8, .6, of="cut"), Round((c + s * 9.6, 11.4, 21.6), 5.0, 4.4, 5.6, of="marble", own=.55)]
    S += [Limb((c - 5.0, 16.2, 16.4), (c, 18.6, 17.4), 1.3, 1.9, of="marble", own=.7), Limb((c, 18.6, 17.4), (c + 5.0, 16.2, 16.4), 1.9, 1.3, of="marble", own=.6), Limb((c - 4.4, 17.0, 14.9), (c + 4.4, 17.0, 14.9), .7, .7, of="cut"), Limb((c - 3.6, 16.2, 12.7), (c + 3.6, 16.2, 12.7), 1.7, 1.7, of="marble", own=.75)]
    rng = random.Random(5)
    for i, (x, y, z, r) in enumerate(((-19, 6, 44, 5.0), (-22.5, 4, 36.5, 5.0), (-23.5, 4, 28.5, 4.8), (-23.5, 5, 20.5, 4.6), (-22.5, 6, 12.8, 4.5), (-21.5, 8, 5.4, 4.3), (-14, 9, 48.5, 5.0), (-7, 10.4, 50.5, 5.0), (0, 10.2, 50.0, 4.8), (-17, 0, 51, 5.4), (-9, 2, 55, 5.4), (-1, 2, 55, 5.0))):
        S.append(Round((x, y, z), r, r * .95, r, of="marble", own=.3 + .5 * (i % 2))); S += [Limb((x + math.cos(a) * r * .5, y + r * .82, z + math.sin(a) * r * .5), (x + math.cos(a + .9) * r * .5, y + r * .82, z + math.sin(a + .9) * r * .5), .6, .6, of="cut") for a in (.6, 1.5, 2.4, 3.3)]
    # Its block: behind it, and over all of it to our right, where the chisel has not been.
    S += broken(((-14, -8, 14, 16, 10, 16), (4, -8, 16, 16, 10, 18), (-10, -9, 38, 17, 9, 16), (8, -8, 42, 15, 10, 16)), 3); S += broken(((15, 3, 9, 12, 13, 11), (22, 0, 22, 9, 13, 14), (14, 3, 26, 10, 14, 12), (20, 1, 40, 11, 12, 13), (12.6, 4, 44, 9, 11, 11), (16, -1, 54, 13, 10, 8), (24, 4, 6, 7, 10, 8), (9.5, 9, 5, 7, 7, 6)), 9)
    return see(S, STUFF, (-34, 36, -76, 18))


def hand(k=0):
    """A hand that comes up out of a low block, two tiles broad, its fingers a little bent."""
    S = broken(((-7, 0, 4, 9, 8, 6), (6, 1, 4, 9, 8, 5.4), (0, -3, 5, 10, 7, 6)), 21); S += [Limb((0, 0, 4), (0, 0, 16), 5.2, 4.6, of="marble", own=.5), Round((0, 0, 21), 7.0, 4.2, 7.0, of="marble", own=.55)]
    for x, h, b, o in ((-5.2, 11.0, -1.4, .7), (-1.9, 13.6, -.4, .5), (1.7, 13.0, .5, .6), (5.0, 10.0, 1.6, .4)): S += [Limb((x, 0, 25), (x + b * .7, .6, 25 + h * .55), 1.95, 1.7, of="marble", own=o), Limb((x + b * .7, .6, 25 + h * .55), (x + b * 1.1, 2.6, 25 + h), 1.7, 1.3, of="marble", own=o)]
    S += [Limb((-5.6, 1.0, 18), (-10.6, 2.6, 22.6), 2.3, 1.9, of="marble", own=.8), Limb((-10.6, 2.6, 22.6), (-11.6, 3.6, 28.4), 1.9, 1.4, of="marble", own=.8), Limb((-4, 3.9, 20.5), (4.2, 3.9, 23.2), .6, .6, of="cut"), Limb((-3.4, 4.0, 17.6), (1.8, 4.1, 20.2), .5, .5, of="cut")]
    return see(S, STUFF, (-20, 21, -44, 10))


def bust(k=0):
    """Somebody as far as the shoulders, on a plinth, with no face yet."""
    box = lambda c, a, b, h, own: Hull(c, [((1, 0, 0), a), ((-1, 0, 0), a), ((0, 1, 0), b), ((0, -1, 0), b), ((0, 0, 1), h), ((0, 0, -1), h)], "marble", None, 0., own)
    S = [box((0, 0, 1.4), 7.4, 6.2, 1.4, .3), box((0, 0, 7.6), 5.8, 4.8, 5.0, .55), box((0, 0, 13.4), 6.8, 5.6, 1.0, .9), Round((0, 0, 18.4), 7.4, 4.6, 4.6, of="marble", own=.5), Limb((0, .4, 21), (0, .8, 26), 2.6, 2.3, of="marble", own=.5), Round((0, 1.0, 30.4), 4.4, 4.2, 5.3, of="marble", own=.6)] + broken(((1.0, 3.4, 30, 3.4, 2.6, 4.2),), 31)
    for a in range(7): w = math.pi * (a + .5) / 7; S.append(Round((math.cos(w) * 4.2, -.4, 31.8 + math.sin(w) * 4.6), 1.9, 2.0, 1.9, of="marble", own=.3 + .5 * (a % 2)))
    return see(S, STUFF, (-11, 12, -40, 7))


def scaffold(k=0):
    """Poles, boards, a ladder: three tiles broad and as high as the face."""
    S = []
    for x in (-19, 0, 19):
        for y in (-5, 5): S.append(Limb((x, y, 0), (x, y, 52), 1.15, 1.0, of="wood", own=.4 + .02 * x))
    for z in (20, 40):
        for y in (-5, 5): S.append(Limb((-21.5, y, z), (21.5, y, z), 1.0, 1.0, of="wood", own=.7))
        for i in range(4): y = -4.6 + 3.1 * i; S.append(Hull((0, y, z + 1.6), [((1, 0, 0), 20.8 - (i % 2) * .8), ((-1, 0, 0), 20.4 + (i % 3) * .5), ((0, 1, 0), 1.45), ((0, -1, 0), 1.45), ((0, 0, 1), .55), ((0, 0, -1), .55)], "wood", None, 0., (.5, .9, .35, .7)[i]))
    S += [Limb((-19, 5.4, 4), (0, 5.4, 38), .8, .8, of="wood", own=.2), Limb((19, 5.4, 4), (0, 5.4, 38), .8, .8, of="wood", own=.9)] + [Round((x, 5, z), 1.7, 1.7, 1.3, of="rope") for x in (-19, 0, 19) for z in (20, 40)]
    S += [Limb((8.0, 9.6, 0), (8.6, 6.4, 24.6), .8, .8, of="wood", own=.8), Limb((14.0, 9.6, 0), (14.0, 6.4, 24.6), .8, .8, of="wood", own=.5)] + [Limb((8.1, 9.4 - .13 * z, z), (14.0, 9.4 - .13 * z, z), .65, .65, of="wood", own=.9) for z in (4, 8, 12, 16, 20)]
    S += [drum((-10, 0, 42), 2.6, 4.2, of="wood", n=10), Limb((-15, 1, 42.6), (-12.4, 2, 42.8), .8, .8, of="iron")]
    return see(S, STUFF, (-26, 27, -62, 10))


def tools(k=0):
    """A mallet, three chisels and a pair of dividers, on a cloth."""
    S = [Hull((0, 0, .3), [((1, .1, 0), 8.2), ((-1, .06, 0), 8.0), ((.1, 1, 0), 6.6), ((.05, -1, 0), 6.8), ((0, 0, 1), .5), ((0, 0, -1), .5)], "cloth"), Limb((-5.0, 2.6, 1.6), (.6, -1.6, 1.6), .8, .8, of="wood"), Limb((-.8, -3.6, 2.4), (2.4, .4, 2.4), 2.3, 2.3, of="wood", own=.9)]
    for x, y, w in ((3.4, 2.2, .2), (5.0, .6, .5), (1.4, 4.2, .1)): S += [Limb((x - 1.8, y + 1.0, 1.2), (x + .4, y - .2, 1.2), .75, .7, of="iron"), Limb((x + .4, y - .2, 1.2), (x + 2.2, y - 1.2, 1.2), 1.0, .9, of="wood", own=w)]
    return see(S, STUFF, (-11, 12, -8, 8))


def chips(k):
    """What the chisel has struck off."""
    rng = random.Random(50 + k); S = []
    for i in range((6, 9, 5)[k]): S += broken(((rng.uniform(-6.2, 6.2), rng.uniform(-5.6, 6), rng.uniform(.6, 1.2), rng.uniform(1.2, 3.0), rng.uniform(1.0, 2.2), rng.uniform(.9, 2.0)),), 60 + 11 * k + i, "rough" if i % 3 else "marble")
    return see(S, STUFF, (-11, 12, -8, 8))


def things(f, n): return lambda: [sheet(f(k), STUFF) for k in range(n)]


WRITTEN = [("MarbleFaces", things(face, 1), "A face half out of its block, four tiles broad and two deep."), ("MarbleHands", things(hand, 1), "A hand, over two tiles."), ("MarbleBusts", things(bust, 1), "Somebody as far as the shoulders."), ("Scaffolds", things(scaffold, 1), "A scaffold, three tiles broad."), ("CarversTools", things(tools, 1), "A mallet and chisels on a cloth."), ("MarbleChips", things(chips, 3), "What the chisel has struck off.")]

if __name__ == "__main__":
    exec(compile(open(os.path.join(HERE, "farm.py")).read().split('if __name__ == "__main__":')[1].replace("\n    ", "\n"), "farm.py", "exec"), {"WRITTEN": WRITTEN, "sys": sys})
