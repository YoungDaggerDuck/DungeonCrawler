# The heart tree (milestone 31; the owner, 31 December 2026: "life trees VERY RARE scattered across that have a fruit that gives extra life"): three looks to choose from. Its crown and its boughs are made as the approved trees' are (leafcrowns.py); what is its own is the fruit.
#
#   python3 -W ignore tools/mockups/open/hearttree.py out.png
import math
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [p for p in (os.path.join(os.path.dirname(HERE), "foes"), os.path.dirname(HERE)) if p not in sys.path]
import numpy as np  # noqa: E402
import leafcrowns as T  # noqa: E402

WHITE = "#4c4a78 #706c9c #9a96bc #c2bed4 #e2dee6 #f6f2f2 #ffffff"; GLASS = "#123a48 #1c5864 #2a7c7c #46a490 #74c8a4 #aee6bc #e6fcdc"; MOSSY = "#16302c #1e4636 #2c6040 #42804a #66a354 #98c466 #d0e490"
def heart(beat=False, leaves=True, big=1.0):
    """The fruit: two lobes and a tip, grown and not drawn with a compass, its veins gold, three leaves over its stalk. It beats: larger, and lighter inside, for a moment."""
    import living as V
    s = V.new(); s.marks = []; f = V.Frame((0, 0, 14.0), V.turn(roll=-6, pitch=-22), big=big * (1.12 if beat else 1.0)); s.group(f, 1.5); s.egg((-2.7, 0, 2.2), (3.9, 3.3, 3.8), "flesh"); s.egg((2.6, 0, 1.8), (3.7, 3.2, 4.0), "flesh", tone=-.1); s.limb((0, .2, -.6, 3.9), (.6, .2, -6.0, .9), "flesh")
    veins = lambda p, n, tone, w: (lambda p: [((np.abs(p[:, 0] + .25 * p[:, 2] + 1.4 - .05 * p[:, 2] ** 2) < .34) & (p[:, 2] < 3.4) & (p[:, 1] > 0), "vein", .2), ((np.abs(p[:, 0] - 2.6 - .30 * p[:, 2] + .06 * p[:, 2] ** 2) < .34) & (p[:, 2] < 3.0) & (p[:, 1] > 0), "vein", .0), (np.hypot(p[:, 0] + 2.2, p[:, 2] - 1.0) < 1.5, None, .9 if beat else .4)])(f.back(p))
    if leaves: s.group(f, .2); [s.bent((0, .6, 4.4, .7), (x * .6, 1.6, 5.6, 1.15), (x, 1.8, z, .3), "leaf", tone=t) for x, z, t in ((-4.4, 4.2, .6), (4.2, 4.6, .1), (.6, 2.4, .4))]
    im, _ = V.shot((s, dict(flesh=V.ramp("3e0a22 6a1230 9c1e3a c8323e e65a50 fa967a ffdcc0"), vein=V.ramp("7a2424 a8402c d8703c f8a858 ffd488 fff0c0 ffffff"), leaf=V.ramp("1c4426 2c6430 46863a 6caa48 98cc60 c8e88c f0fcc4")), dict(flesh=dict(soft=6, gloss=.5, paint=veins, also=("vein",)), leaf=dict(gloss=.1))), 0, (28, 36, 30, 14)); return {(r + 14, c): q for (r, c), q in im.items()}


def fruit(im, r, c, beat=False, stalk=6, leaves=True, big=1.0):
    """It hangs there: its stalk, itself, its middle at a place; and which of its pixels shine."""
    lit = set()
    for i in range(stalk): im[(r - 6 - stalk + i, c + (1 if i < stalk // 2 else 0))] = (86, 62, 48) if i % 3 else (128, 96, 66)
    for (a, b), q in heart(beat, leaves, big).items(): im[(r + a, c + b)] = q; lit.add((r + a, c + b))
    return lit


def pixels(s, crown_only=False):
    """A tree of leafcrowns as rows from its foot and columns from its middle."""
    on = s.leafy if crown_only else s.on; return {(int(i - s.oy), int(j - s.ox)): tuple(int(v) for v in s.rgb[i, j][:3]) for i, j in np.argwhere(on)}


def white(beat=False):
    """A: white from its foot to its top, as if it had just snowed on it alone; one fruit, low, where you can reach it."""
    im = pixels(T.tree(T.CHERRIES[1], 11, T.TRUNKS[1], "birch", WHITE, w=2.9, top=15, shift=-2, **T.PETAL)); return im, fruit(im, -19, 10, beat, 7)


def hanging(beat=False):
    """B: its leaves hang to the ground like a curtain of glass, and the fruit hangs in the gap of them."""
    chains = [(x, y, l, dict(blossom=True, w=w, t=t, step=2.5, taper=.3)) for x, y, l, w, t in ((-31, 42, 30, 3.8, 4.8), (-21, 36, 24, 3.6, 4.2), (-26, 37, 34, 4.2, 5.2), (-15, 37, 26, 4.0, 5.1), (-10, 35, 14, 3.4, 4.2), (9, 34, 14, 3.4, 3.9), (20, 35, 24, 3.6, 3.8), (15, 36, 27, 4.0, 4.8), (31, 38, 30, 3.8, 3.8), (25, 35, 33, 4.1, 4.6))]
    im = pixels(T.tree(T.CHERRIES[2], 19, T.TRUNKS[2], "cherry", GLASS, w=2.9, top=18, shift=-1, twigs=chains, **T.PETAL)); return im, fruit(im, -18, 1, beat, 12)


def hollow(beat=False):
    """C: so old that its trunk has opened, and the heart is in there. You see its light on the roots before you see the tree."""
    import living as V
    s = V.new(); s.marks = []; f = V.Frame((0, 0, 0)); bark = lambda p, n, a: np.where(np.sin(np.arctan2(p[:, 0], p[:, 1] + .01) * 11 + 1.5 * np.sin(p[:, 2] * .22)) > .5, -1.0, np.where(np.sin(np.arctan2(p[:, 0], p[:, 1] + .01) * 11 + 1.5 * np.sin(p[:, 2] * .22)) < -.72, .6, 0))
    for i in range(9): t = i * 2 * math.pi / 9 + .3; l = (17, 14, 19, 15, 13, 18, 14, 16, 15)[i]; x, y = math.sin(t), math.cos(t); s.group(f, 1.6); s.bent((x * 6, y * 5.4, 7.0, 4.2), (x * l * .7, y * l * .62, 3.4, 2.7), (x * l, y * l * .86, .5, .8), "bark", tex=bark, tone=-.1)
    s.group(f, 2.4); s.turned((0, 0, 0), [(2.0, 12.6), (8.0, 11.0), (18.0, 10.2), (28.0, 9.4), (40.0, 8.0)], "bark", tex=bark); s.limb((-4.0, 0, 30.0, 4.6), (-14.0, 0, 44.0, 3.2), "bark", tex=bark); s.limb((4.0, 0, 30.0, 4.6), (15.0, 0, 42.0, 3.2), "bark", tex=bark)
    s.egg((.4, 10.6, 17.0), (6.0, 7.2, 8.6), "bark", op=V.S.CUT, k=.7); s.group(f, .5); s.ring((.4, 8.2, 17.4), 9.4, 1.9, "bark", pitch=88, tone=.6, narrow=.72); s.group(f, .2); s.egg((.4, 2.6, 18.0), (6.0, 1.8, 10.0), "deep", tone=.0, tex=lambda p, n, a: np.clip(1.8 - .32 * np.hypot(p[:, 0], (p[:, 2]) * .8), -1.2, 1.8))
    for x, y, z, r in ((-8.6, 3.0, 9.0, 2.6), (8.0, 4.4, 24.0, 2.2), (-7.0, 4.0, 27.0, 2.0), (10.4, 1.0, 6.0, 2.4)): s.group(f, .5); s.egg((x, y, z), (r, r * .8, r * .7), "moss", tone=.3)
    im, _ = V.shot((s, dict(bark=V.ramp("2a1e2a 44323a 66504e 8c7264 b2967e d6bc9c f2e2c4"), deep=V.ramp("3a1424 6a1c2c a02c34 d4503c f4844c ffbc78 ffe6b8"), moss=V.ramp("1e3a26 2e5630 44763a 609848 84b858 b0d67c e4f4b4")), dict(bark=dict(soft=8, gloss=0), deep=dict(cast=.1, contrast=.4, edge=0), moss=dict(gloss=0))), 0, (96, 92, 70, 48))
    crown_ = pixels(T.tree(T.TEN, 7, 2, "oak", MOSSY, twigs=()), True); im.update({(r - 12, c): q for (r, c), q in crown_.items()}); lit = fruit(im, -12, 0, beat, 0, False, .84); return im, lit


ALL = dict(white=white, hanging=hanging, hollow=hollow)
if __name__ == "__main__":
    from PIL import Image
    Z = 6; W, H, F = 100, 112, 96; out = Image.new("RGB", (3 * W, H), (122, 158, 74)); px = out.load()
    for i, make in enumerate(ALL.values()):
        for (r, c), q in make(i == 1)[0].items():
            if 0 <= r + F < H and 0 <= c + W // 2 < W: px[i * W + c + W // 2, r + F] = q
    out.resize((out.width * Z, out.height * Z), 0).save(sys.argv[1]); print(out.size)
