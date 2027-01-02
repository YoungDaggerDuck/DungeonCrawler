# Whom one meets in the small places (milestone 31; the owner: "Gnome and reed hut traders are fine", "Sometimes NPCs hang around"): first looks, in the tavern people's own kit and light. The gnome of the farm, the woman of the reed water, the carver in the marble; and the scarecrow, when it has got down.
#
#   python3 -W ignore tools/mockups/open/placefolk.py out.png [names]
import math
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [p for p in (os.path.dirname(HERE),) if p not in sys.path]
import numpy as np  # noqa: E402
import little_folk as L  # noqa: E402
from little_folk import One, Pose, boots, cuff, folds, grain, ramp, ribbed, rings, skull  # noqa: E402
from sculpt import CUT, KEEP  # noqa: E402

STRAWH, REEDH = ramp("5a3a1c 886030 b88c42 dcb45e f2d684 fcecb4 fffae0"), ramp("3e3a24 645c34 8e8248 b6a862 d8cc88 f0e6b4 fffce4"); SACK = ramp("4a342c 74543e a07c56 c6a276 e2c69a f4e2c0 fff8e6"); DUST = ramp("5a566a 868296 b0acb8 d4d0d4 ecebea fbfaf7 ffffff"); MARBLE = ramp("6a7092 949ab6 bcc2d4 dde1ea f2f4f8 ffffff ffffff")
PUMP = ramp("5a2414 8e3c18 c45c20 ea8030 faa650 ffcc86 fff0cc"); FELT = ramp("3a1420 642030 96303a c04a46 de7460 f2a688 ffdcc2"); RAG = ramp("1c2444 2c3a66 42568c 5e78ae 86a0ca b6c8e2 e6eef8"); TEALS = ramp("143a40 1e5658 2e7672 4c9a8c 7cbea6 b4dcc2 e8f8e2")


def gnome(way="front", pose=None):
    """The gnome of the farm: no higher than a pumpkin and a half, a beard down to his knees, a felt hat that fell over years ago. He sells seeds, and takes whatever grows."""
    o = One(way, (0, 1.6, 15.4), pose=pose, size=.84, big=.86, nod=-14); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 3.2, 1.8, "boot", (3.2, 4.4, 2.6), "legs", 5.0, 2.9, 1.1); s.group(b, 2.4); s.turned((0, 0, 0), [(3.0, 7.0), (5.4, 7.2), (9.0, 6.0), (12.0, 3.6)], "pump", tone=.1)
    for x in (-1, 1): o.sleeve(x, (x * 4.6, -.3, 10.6, 2.6), (x * 8.4, .6, 8.2, 2.7), (x * 7.6, 4.2, 6.0, 2.2), "moss", True, tone=.2); s.group(b, .5); s.at(o.wrist(x)).egg((x * 7.3, 5.6, 5.4), (2.0, 1.9, 1.9), "face", tone=.3)
    s.group(b, .4); s.ring((0, 0, 5.0), 7.1, .9, "boot", tone=.9); s.box((0, 7.0, 5.0), (1.4, .6, 1.3), "brass", soft=.3, tone=1.0)
    skull(s, h_, (6.7, 6.2, 5.8), (1.9, 1.8, 1.5), -1.4, 1.5, 2.4); s.group(n_, .9); s.egg((0, 4.0, -4.6), (6.2, 3.6, 3.6), "hair")
    for x, l, w in ((-5.0, -6.6, 1.8), (-3.2, -9.6, 2.0), (-1.1, -12.0, 2.1), (1.1, -12.4, 2.1), (3.2, -10.0, 2.0), (5.0, -6.8, 1.8)): s.bent((x * 1.1, 4.4, -2.6, w), (x * 1.06, 7.2, -6.0, w + .3), (x * .34, 7.6, l, .6), "hair", tone=.35 - .05 * abs(x))
    s.group(h_, .6); [s.bent((x * .6, 7.8, -2.9, 1.5), (x * 3.6, 7.6, -2.9, 1.8), (x * 7.2, 4.6, -4.4, .5), "hair", tone=.8) for x in (-1, 1)]; [s.bent((x * 1.5, 6.6, 2.0, .9), (x * 3.4, 6.5, 3.2, 1.2), (x * 5.8, 4.4, 2.0, .5), "hair", tone=.5) for x in (-1, 1)]
    # the hat: a brim rolled up, its crown gone over to one side and down, a leaf and a pumpkin flower stuck in it
    v = o.wave(.1, .8); s.group(h_, 1.2); s.egg((0, -.8, 4.0), (7.2, 6.6, 4.4), "felt", tex=grain(.8)); s.bent((0, -1.0, 6.4, 5.0), (3.4, -2.0, 12.0, 3.4), (10.6 + v, -2.2, 8.6, 2.2), "felt", tone=.1); s.bent((10.6 + v, -2.2, 8.6, 2.2), (13.2 + v, -2.0, 5.6, 1.5), (12.6 + v, -1.6, 2.0, 1.1), "felt", tone=.0); s.group(h_, .5); s.ring((0, -.3, 2.6), 7.0, 1.5, "felt", tone=.5)
    s.group(h_, .2); s.bent((-4.6, 4.8, 3.8, .6), (-6.6, 4.6, 6.6, 1.3), (-8.6, 3.6, 8.8, .3), "leaf", tone=.5); s.egg((-4.4, 5.6, 4.6), (1.5, 1.0, 1.5), "pump", tone=1.2)
    # a basket of seed bags on his arm
    f = o.grip(-1); s.group(f, .5); s.turned((-8.6, 6.0, 0), [(.6, 2.6), (2.2, 3.4), (3.6, 3.5)], "wood", tone=.5, tex=rings(5, .8, .4)); s.group(f, .3); s.bent((-11.6, 6.0, 3.6, .6), (-8.6, 6.2, 8.6, .6), (-5.6, 6.0, 3.6, .6), "wood", tone=.6); [s.egg((x, y, 4.6), (1.3, 1.2, 1.4), c, tone=.6) for x, y, c in ((-10.0, 6.4, "white"), (-8.2, 7.6, "pump"), (-7.2, 5.6, "white"))]
    o.eyes("shine", 2.9, .1, painted=0); return o, dict(face=L.ROSY, hair=L.WHITE, pump=PUMP, moss=L.MOSS, felt=FELT, boot=L.BOOT, legs=L.LEATHER, brass=L.BRASS, leaf=ramp("1c4426 2c6430 46863a 6caa48 98cc60 c8e88c f0fcc4"), wood=L.WOOD, white=L.WHITE)


def sedge(way="front", pose=None):
    """The woman of the reed water: a hat woven of reeds as broad as a lily pad, a shawl, boots to her hips. Eels on a pole; she knows when the reed hart comes, and will not tell."""
    o = One(way, (0, 1.2, 19.8), pose=pose, size=.84, big=1.0, nod=-15); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 3.0, 1.6, "boot", (3.0, 4.0, 2.4), "boot", 6.4, 3.0, .6); s.group(b, 2.2); s.turned((0, 0, 0), [(3.4, 7.6), (6.0, 7.0), (10.0, 5.4), (14.0, 4.6), (16.0, 3.0)], "teal", tex=folds(7, .9, 9), tone=.1)
    o.sleeve(-1, (-4.0, -.3, 13.6, 2.7), (-7.8, .6, 10.6, 2.8), (-6.6, 4.6, 8.0, 2.1), "teal", True, tone=.2); o.sleeve(1, (4.0, -.3, 13.6, 2.7), (8.2, .8, 11.4, 2.7), (8.0, 4.6, 11.0, 2.1), "teal", True, tone=.2); s.group(b, .5); s.at(o.wrist(-1)).egg((-6.2, 6.0, 7.6), (1.9, 1.8, 1.8), "face", tone=.3); s.at(o.wrist(1)).egg((8.0, 6.0, 11.2), (1.9, 1.8, 1.9), "face", tone=.3)
    s.group(b, .7); s.turned((0, .3, 0), [(4.0, 7.6), (7.0, 6.9), (10.0, 5.6)], "white", tone=.2).box((0, 7, 7.0), (4.0, 7.0, 4.4), "white", soft=1.4, op=KEEP, k=.4)
    # the shawl, crossed before her and tied behind
    s.group(b, .9); s.ring((0, .2, 14.2), 4.9, 2.4, "shawl", tex=ribbed(1.4, .9), narrow=.95); [s.bent((x * 4.4, 2.6, 13.8, 2.1), (x * 2.4, 5.8, 11.2, 1.9), (-x * 2.4, 5.6, 8.8, 1.1), "shawl", tone=.3 - .3 * (x > 0), tex=rings(6, .8, .4)) for x in (1, -1)]
    skull(s, h_, (6.5, 6.1, 5.8), (1.3, 1.2, 1.0), -1.6, 0, 2.3); s.group(h_, .8); s.egg((0, -1.0, .6), (7.1, 6.6, 6.2), "hair", tex=grain(1.1, .6)).egg((0, 6.6, -2.2), (6.0, 5.6, 5.4), "hair", op=CUT, k=.6)
    s.group(n_, .5)
    for k, q in enumerate(((5.6, .6, -3.6), (6.4, 3.0, -6.0), (5.8, 5.0, -8.6), (4.8, 5.8, -11.2), (4.2, 6.0, -13.4))): s.egg(q, (2.1 - .15 * k, 2.0 - .15 * k, 1.8), "hair", tone=.5 - .5 * (k % 2))
    # the hat: woven in rings, its brim hanging at the edge, two heads of bulrush in the band
    weave = lambda p, n, a: np.where(np.mod(np.hypot(p[:, 0], p[:, 1]), 2.0) < .55, -.9, np.where(np.sin(np.arctan2(p[:, 0], p[:, 1] + .01) * 14 + np.floor(np.hypot(p[:, 0], p[:, 1]) / 2.0) * 1.6) > .55, .5, 0))
    s.group(h_, .6); s.disc((0, -.6, 3.4), 11.6, 1.0, "reed", hang=2.6, tone=.3, tex=weave, narrow=1.04, pitch=-4); s.group(h_, .8); s.egg((0, -.6, 5.0), (5.6, 5.2, 4.4), "reed", tone=.4, tex=weave); s.group(h_, .3); s.ring((0, -.6, 4.4), 5.9, .8, "shawl", tone=.5); [s.limb((-4.8, 2.6, 4.8, .4), (-6.6 - 1.4 * i, 2.0, 11.4 - 1.6 * i, .35), "leaf", tone=.3) for i in range(2)]; [s.limb((-6.1 - 1.2 * i, 2.1, 9.4 - 1.4 * i, .95), (-6.6 - 1.4 * i, 2.0, 12.0 - 1.6 * i, .9), "cat", tone=.4) for i in range(2)]
    # the pole with what she has caught
    f = o.grip(1); s.group(f, .3); s.limb((8.0, 6.4, .6, .75), (8.8, 5.6, 28.0, .65), "wood", tone=.5); s.group(f, .2); [s.bent((8.7, 6.4, 24.6 - 1.6 * i, .9), (10.8 + 1.1 * i, 7.0, 21.0 - 2.2 * i, 1.15), (10.0 + .6 * i, 7.0, 15.4 - 1.8 * i, .4), "eel", tone=.4 - .4 * i) for i in range(2)]; s.group(f, .2); s.bent((8.6, 6.4, 26.0, .5), (6.6, 7.2, 23.6, 1.6), (6.4, 7.2, 20.6, .9), "fish", tone=.5); s.egg((6.4, 7.2, 19.6), (1.5, .6, 1.1), "fish", tone=.2)
    o.eyes("big", 2.8, -.9, iris="#4a7a6a", fit=dict(side=(0, 1, 0), west=(0, 0, -1)), colour="green"); [o.spot("blush", x * 4.5, -3.0, "#ec9480") for x in (-1, 1)]; o.spot("mouth", .3, -3.9, "#a85848")
    return o, dict(face=L.SKIN, hair=ramp("4a4450 76707a a29c9e cac4be e8e2d6 f8f4ea ffffff"), teal=TEALS, shawl=ramp("4a1c2c 7a3040 aa4c50 d07466 eca488 fad0b0 fff0dc"), white=L.CREAM, boot=L.BOOT, reed=REEDH, leaf=L.MOSS, cat=L.WOOD, wood=L.WOOD, eel=ramp("1a2430 2c3c48 445a62 64808 92a8a0 c4d4c4 f0f8ec".replace("64808", "648080")), fish=ramp("3c5068 5c7890 86a4b4 b0cad0 d6e8e6 f4fcf8 ffffff"))


def carver(way="front", pose=None):
    """The carver: nobody knows how long he has been at it, and he has never finished one. White with dust from his boots to his eyebrows. Stand still for a while, and he begins on you."""
    o = One(way, (0, 1.8, 23.0), pose=pose, size=.84, big=1.06, nod=-15); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 4.0, 1.8, "boot", (3.3, 4.2, 2.5), "legs", 6.4, 3.4, .8); s.group(b, 3.0); s.egg((0, .2, 10.4), (8.2, 6.8, 7.0), "shirt").egg((0, -.8, 16.4), (8.2, 6.0, 4.8), "shirt", tone=.1)
    o.sleeve(-1, (-6.0, -.6, 17.8, 3.3), (-11.0, .6, 13.4, 3.1), (-8.4, 6.0, 12.4, 2.5), "shirt", tone=.2); o.sleeve(1, (6.0, -.6, 17.8, 3.3), (11.2, .4, 15.0, 3.1), (11.0, 4.6, 17.4, 2.5), "shirt", tone=.2); s.group(b, .5); s.at(o.wrist(-1)).egg((-7.8, 7.6, 12.2), (2.3, 2.1, 2.1), "skin", tone=.4); s.at(o.wrist(1)).egg((11.0, 5.8, 18.4), (2.3, 2.1, 2.2), "skin", tone=.4)
    s.group(b, .8); s.egg((0, .6, 9.4), (8.8, 7.4, 8.0), "leather", tone=.8).box((0, 6, 8.2), (6.0, 8.0, 7.6), "leather", soft=1.6, op=KEEP, k=.5); s.group(b, .3); s.box((3.6, 7.4, 7.4), (2.2, .8, 1.9), "leather", soft=.5, tone=1.4); [s.limb((2.8 + 1.0 * i, 8.0, 7.6, .45), (2.6 + 1.1 * i, 8.2, 11.0, .45), "steel", tone=.8) for i in range(3)]
    skull(s, h_, (6.8, 6.5, 6.2), (1.9, 1.7, 1.5), -1.4, 1.1); s.group(h_, .9); s.egg((0, -1.0, .2), (7.3, 6.8, 6.3), "hair", tex=grain(1.0)).egg((0, 2.6, 5.6), (5.6, 7.4, 5.4), "hair", op=CUT, k=.8).egg((0, 7.0, -4.0), (7.4, 6.6, 7.6), "hair", op=CUT, k=.8)
    s.group(n_, .9); s.egg((0, 4.6, -4.8), (5.8, 3.4, 3.4), "hair"); [s.bent((x * 1.1, 4.6, -2.8, w), (x * 1.0, 7.2, -6.6, w + .2), (x * .5, 7.6, l, .6), "hair", tone=.3) for x, l, w in ((-4.6, -7.8, 1.7), (-2.6, -9.0, 1.9), (2.6, -9.0, 1.9), (4.6, -7.8, 1.7))]; [s.egg((.1, 7.9, -7.4 - 2.6 * i), (1.9 - .2 * i, 1.7 - .2 * i, 1.7), "hair", tone=.7 - .5 * (i % 2)) for i in range(3)]; s.group(n_, .2); s.ring((.1, 7.9, -14.0), 1.2, .6, "red", tone=.6)
    s.group(h_, .7); [s.bent((x * .5, 8.0, -3.0, 1.4), (x * 3.4, 7.9, -3.2, 1.7), (x * 7.0, 4.8, -4.4, .5), "hair", tone=.7) for x in (-1, 1)]; [s.bent((x * 1.5, 6.7, 2.4, 1.0), (x * 3.3, 6.7, 3.4, 1.3), (x * 5.8, 4.6, 2.2, .5), "hair", tone=.5) for x in (-1, 1)]
    # a folded paper for a hat; a pencil behind his ear
    s.group(h_, .3); s.box((0, -.6, 6.8), (6.0, 4.4, 2.2), "paper", soft=.5, tone=.2, pitch=-6); s.egg((0, -.6, 10.0), (5.0, 1.6, 2.6), "paper", tone=.5); s.group(h_, .2); s.limb((6.6, 2.8, 1.6, .5), (7.4, -2.6, 2.8, .5), "honey", tone=.6)
    # a chisel in one hand, the mallet raised in the other
    f = o.grip(-1); s.group(f, .2); s.limb((-7.6, 8.6, 10.6, .9), (-7.2, 9.4, 14.0, .8), "wood", tone=.6); s.limb((-7.7, 8.4, 10.0, .7), (-8.2, 7.6, 5.4, .6), "steel", tone=.9); f = o.grip(1); s.group(f, .2); s.limb((11.0, 6.2, 16.4, .9), (11.2, 4.6, 24.0, .9), "wood", tone=.5); s.group(f, .3); s.turned((11.2, 4.4, 24.6), [(-1.6, 2.6), (1.4, 3.3), (4.2, 3.3), (5.2, 2.6)], "wood", tone=.7, tex=rings(4, .7, .3))
    # the dust: on shoulders, arms, hat
    for x, y, z, r in ((-6.6, 1.2, 20.0, 2.4), (6.6, 1.0, 20.0, 2.4), (-9.4, 3.4, 15.6, 1.6)): s.group(b, .6); s.egg((x, y, z), (r, r * .9, .9), "white", tone=.5)
    o.eyes("shine", 2.9, .2, painted=0); return o, dict(face=ramp("5e4a50 8c6e6a b89688 dcbea8 f0dac4 fbeede fffaf2"), skin=ramp("5e4a50 8c6e6a b89688 dcbea8 f0dac4 fbeede fffaf2"), hair=DUST, shirt=ramp("3e4460 5e6886 8690aa b0b8ca d6dae2 f0f2f4 ffffff"), leather=ramp("3c2a2e 5e4440 84645a aa8a78 ccb09a e8d4be fbf0e0"), legs=L.LEATHER, boot=ramp("3a2c34 564450 786470 9c8a92 c0b0b4 e0d4d2 f8f2ee"), steel=ramp("2c3044 454c60 667084 8e9aaa b8c4cc dee8ea ffffff"), wood=L.WOOD, paper=L.CREAM, honey=L.MUSTARD, red=L.RED, white=MARBLE)


def scarecrow(way="front", pose=None):
    """The scarecrow, down from its pole: a sack for a head, straw where hands should be, a coat somebody gave away. Two lights behind the stitches. It goes the rows at night, and whoever takes a pumpkin then has to do with it."""
    o = One(way, (0, 1.4, 21.4), pose=pose, size=.84, big=1.0, nod=-12, roll=6); s, b, h_, n_ = o.s, o.body, o.head, o.neck; rng = np.random.default_rng(3)
    for k in (-1, 1): f = o.foot(k); s.group(b, .9); s.limb((k * 2.4, 0, 7.0, 2.0), (k * 3.0, .6, 2.6, 1.9), "rag", tone=-.2); s.group(f, .3); [s.limb((k * 3.0 + q, .8, 2.4, .8), (k * 3.2 + 1.9 * q, 2.0 + .6 * abs(q), .2, .35), "straw", tone=.3 * i) for i, q in enumerate((-1.2, 0, 1.2))]
    s.group(b, 1.8); s.turned((0, 0, 0), [(4.4, 7.2), (7.0, 6.2), (11.0, 5.0), (15.0, 4.8), (17.0, 2.8)], "rag", tex=folds(6, 1.0, 10), tone=.1)
    for x in (-1, 1):
        e, w_ = (x * 9.0, .4, 13.4), (x * (11.4 if x > 0 else 12.6), 3.6, 11.6 if x > 0 else 15.6); o.sleeve(x, (x * 4.4, -.2, 14.6, 2.7), (*e, 2.5), (*w_, 2.5), "rag", True, tone=.2)
        for i in range(6): t = i * math.pi / 3; s.group(o.wrist(x), .2); s.limb((w_[0], w_[1], w_[2], 1.0), (w_[0] + x * 3.4 + 1.6 * math.cos(t), w_[1] + 2.2 + 1.2 * math.sin(t), w_[2] + 2.0 * math.sin(t) - .6, .35), "straw", tone=.2 + .5 * (i % 2))
    for x, z, t in ((-3.6, 4.6, 0), (-1.2, 3.8, .5), (1.4, 3.8, .2), (3.8, 4.6, .6)): s.group(b, .3); s.limb((x, 4.6, z + 1.6, 1.0), (x * 1.2, 5.8, z - 2.4, .4), "straw", tone=t)
    s.group(b, .4); s.ring((0, .2, 8.0), 5.9, .8, "rope", tone=.4, tex=rings(20, .9, .4)); s.group(b, .25); s.box((-2.6, 5.4, 12.4), (1.8, .6, 1.7), "patch", soft=.3, tone=.4, roll=12); [s.egg((1.4, 5.6, 14.4 - 2.6 * i), (.8, .5, .8), "brass", tone=.6) for i in range(2)]
    s.group(b, .5); [s.limb((math.sin(t) * 2.6, .4 + math.cos(t) * 2.4, 17.4, .9), (math.sin(t) * 4.8, .6 + math.cos(t) * 4.6, 16.6 + .7 * (i % 2), .35), "straw", tone=.5 * (i % 2)) for i, t in enumerate(np.arange(10) * math.pi / 5)]
    # the sack: tied under the chin, sewn across for a mouth, two holes
    s.group(h_, 1.8); s.egg((0, 0, .6), (6.9, 6.5, 6.3), "sack", tex=lambda p, n, a: np.where((np.mod(p[:, 0] * 1.0 + .4 * p[:, 2], 2.4) < .5) | (np.mod(p[:, 2] * 1.0 - .3 * p[:, 0], 2.6) < .5), -.35, .05)); s.egg((0, .6, -4.2), (4.6, 4.2, 2.8), "sack", tone=-.1); s.group(h_, .12); [s.egg((k * 2.9, 5.7, .4), (1.9, 1.3, 1.9), "pit", tone=-1, roll=k * 12) for k in (-1, 1)]
    s.group(h_, .5); s.egg((-2.0, -.8, 5.0), (7.2, 6.8, 3.2), "hat", tone=.0) if False else None; s.disc((0, -.6, 4.0), 10.2, .9, "hat", hang=1.6, tone=.1, pitch=-6, roll=-5, narrow=1.05, tex=lambda p, n, a: np.where(np.mod(np.hypot(p[:, 0], p[:, 1]), 2.2) < .6, -.8, 0)); s.group(h_, .8); s.egg((0, -.8, 6.6), (5.0, 4.7, 4.4), "hat", tone=.2); s.bent((0, -1.0, 8.6, 3.8), (-1.6, -2.0, 10.6, 3.0), (-4.6, -2.8, 9.6, 1.9), "hat", tone=.1); s.group(h_, .3); s.ring((0, -.7, 5.0), 5.3, .8, "patch", tone=.3)
    # a crow that is not afraid of it
    c = (6.0, -1.0, 20.4); s.group(b, .6); s.egg(c, (2.4, 3.0, 2.3), "crow", tone=.2); s.egg((c[0], c[1] + 2.4, c[2] + 2.4), (1.6, 1.7, 1.6), "crow", tone=.4); s.group(b, .2); s.limb((c[0], c[1] + 3.8, c[2] + 2.3, .7), (c[0], c[1] + 5.6, c[2] + 1.8, .25), "brass", tone=.6); s.limb((c[0], c[1] - 2.4, c[2] - .2, 1.2), (c[0], c[1] - 6.0, c[2] - 1.6, .8), "crow", tone=.0)
    for k in dict(front=(-1, 1), side=(-1, 1), west=(-1, 1), back=())[o.way]:
        for dx, dz, q in ((-.5, .5, "#fff6c0"), (.5, .5, "#ffd257"), (-.5, -.5, "#ffb03c"), (.5, -.5, "#e8782a")): o.at(h_, (k * 2.9 + dx, 7.3, .4 + dz), q)
    if o.way != "back": [o.at(h_, (x, 6.5 - .14 * abs(x), -3.0 - .35 * abs(x) * .4), "#4a2c2c") for x in np.arange(-3.6, 3.7, .8)]; [o.at(h_, (x, 6.5 - .14 * abs(x), -3.9), "#4a2c2c") for x in (-2.8, -.9, 1.0, 2.9)]; [o.at(h_, (x, 6.5 - .14 * abs(x), -2.1), "#4a2c2c") for x in (-2.8, -.9, 1.0, 2.9)]
    return o, dict(rag=RAG, straw=STRAWH, sack=SACK, pit=ramp("1a1424 1e1828 241c30 2a2236 30283c 362e42 3e364a"), hat=ramp("3a2a20 5e4430 866442 ae8858 d0ae78 ecd2a2 fcf0d0"), patch=ramp("4a1c24 7a2e34 a84844 cc6c5c e89c80 f8c8a8 fff0dc"), rope=STRAWH, brass=L.BRASS, crow=ramp("0e0e1a 181a2a 262a40 383e5a 505a7c 7480a4 a8b2cc"))


ALL = dict(gnome=gnome, sedge=sedge, carver=carver, scarecrow=scarecrow)


def look(name, way="front", dress=None, **k):
    o, D = ALL[name](way, **k); im = o.draw(dict(D) if dress is None else {q: dress for q in D}, canvas=(84, 84, 66, 42)); im = im[0] if isinstance(im, tuple) else im; return {q: tuple(int(v) for v in c[:3]) for q, c in im.items()}


def statue(way="front"):
    """You, as he has carved you: the explorer in marble, eyes and all, on a plinth."""
    o, D = L.explorer(way); im = o.draw({q: MARBLE if q not in ("hair", "scarf", "pack", "boot") else ramp("545a7c 7e84a4 a8aec4 ccd2de e8ecf2 fafbfd ffffff") for q in D}, canvas=(84, 84, 66, 42)); im = im[0] if isinstance(im, tuple) else im; out = {}
    for q, c in im.items():
        c = [int(v) for v in c[:3]]; grey = .30 * c[0] + .59 * c[1] + .11 * c[2]
        out[q] = tuple(c) if c[2] >= c[0] - 4 else tuple(int(v) for v in MARBLE[3 if grey > 150 else 1 if grey > 60 else 0])
    return out


if __name__ == "__main__":
    from PIL import Image
    who = sys.argv[2:] or list(ALL) + ["statue"]; Z = 6; W, H, F, M = 54, 56, 44, 27; out = Image.new("RGB", (4 * W, len(who) * H), (122, 158, 74)); px = out.load()
    for j, n in enumerate(who):
        for i, w in enumerate(("front", "side", "west", "back")):
            for (r, c), q in (statue(w) if n == "statue" else look(n, w)).items():
                if 0 <= r + F < H and 0 <= c + M < W: px[i * W + c + M, j * H + r + F] = q
    out.resize((out.width * Z, out.height * Z), 0).save(sys.argv[1]); print(out.size)
