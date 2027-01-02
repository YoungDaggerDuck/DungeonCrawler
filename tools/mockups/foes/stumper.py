# The stump that is none: of oak, of birch, burnt (the owner chose it on 31 December 2026, and as it was drawn once more: change it only at his word). living.py is its kit; poses_more.py says what it does.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math
import numpy as np
from living import *

BARKO = ramp("28141e 42222a 64382e 8a563a b27e4c d4a86c f2d8a8"); BARKB = ramp("3c3444 6a6270 a09a9c ccc8bc e8e4d4 f8f6e8 ffffff"); BARKX = ramp("16121c 262030 38303e 504652 6c6070 948894 c8bec4"); CUTO = ramp("6a3a28 a0643a d09a56 f0c884 fcdfa6 fff0cc fffae8"); CUTX = ramp("1c161e 30262e 463840 5e4c50 7a6464 a08884 ccb8ae")
SHELF = ramp("5e2a1e 9a4a24 d07a34 f0a850 fccc7c ffe8b0 fff8dc"); LEAFY = ramp("163828 22552e 347a38 54a044 86c654 bce470 ecfab0"); HOLE = ramp("1a0e18 20121c 281822 32202a 402a34 543a44 6e505a"); GLOWX = ramp("8a2016 c43a16 ee6a1c ff9a30 ffc858 ffe898 fffbe0")


def rings_(at, r=6.4, split=.5):
    """The face of a felled tree: pale wood at the rim, two rings, its heart, and the split that ran in from its edge as it dried."""
    def f(p, n, tone, w):
        d = np.hypot((p[:, 0] - at[0]) / r, (p[:, 1] - at[1]) / r); a = np.arctan2(p[:, 0] - at[0], p[:, 1] - at[1]); crack = (np.abs(np.angle(np.exp(1j * (a - split)))) * d * r < .6) & (d > .3); return [((d > .50) & (d < .66), None, -1.3), (d < .20, None, -1.5), ((d >= .66), None, .45), (crack, None, -2.4)]
    return f


def cracks_(where):
    """Where it still glows: down between the plates."""
    def f(p, n, tone, w):
        a = np.arctan2(p[:, 0], p[:, 1]); m = np.zeros(len(p), bool); core = m.copy()
        for aa, z0, z1 in where: near = np.abs(np.angle(np.exp(1j * (a - aa)))) * np.hypot(p[:, 0], p[:, 1]); q = (near < .62) & (p[:, 2] > z0) & (p[:, 2] < z1) & (np.abs(p[:, 0]) < 8.4); m |= q; core |= q & (p[:, 2] < (z0 + z1) / 2 + .6)
        return [(m, 'hot', '2'), (core, None, '3.6')]
    return f


def stump(way=0, wood='oak', mood='stands', step=0.0, lean=0.0):
    s = new(); f = Frame((0, 0, 0), turn(yaw=half(way), pitch=lean)); s.part = 'body'; still = mood == 'still'; slam = mood == 'slams'; down = mood == 'struck'; up = 0 if still else 2.4; s.marks = []; H = 13.4; s.hot = ('hot',) if wood == 'burnt' else ()
    rng = np.random.default_rng(dict(oak=3, birch=8, burnt=5)[wood]); n = 13
    # what it stands on: roots that go out over the ground, or, awake, the same roots for legs
    for i, (a, l) in enumerate(((.45, 10.6), (1.45, 10.0), (2.5, 8.6), (3.7, 8.4), (4.75, 10.2), (5.8, 10.8))):
        d = np.array((math.sin(a), math.cos(a) * .92, 0)); go = 1.5 * step * (1 if i % 2 else -1); s.group(f, 1.0); s.bent((*(d * 4.4 + (0, 0, up + 3.6)), 2.7), (*(d * 7.2 + (0, go * .5, up * .9 + 2.4)), 1.9), (*(d * (l - 1.2) + (0, go, .8 + max(0, go))), 1.05), 'wood', tone=.05 + .15 * math.cos(a))
        if still: s.limb((*(d * (l - 1.2) + (0, 0, .8)), 1.0), (*(d * (l + 1.6) + (.8 * (-1) ** i, 0, .2)), .4), 'wood', tone=.1)
    # its bark, plate beside plate, each broken off at its own height
    s.group(f, .8); s.turned((0, 0, up), [(0, 6.6), (3.0, 6.0), (8.0, 5.8), (H - 1.0, 6.6)], 'wood', tone=-.5); s.group(f, .28)
    for i in range(n):
        a = 2 * math.pi * (i + .3 * rng.uniform(-1, 1)) / n; d = np.array((math.sin(a), math.cos(a) * .95, 0)); top = H + rng.uniform(-.9, .5) + (-.2 if math.cos(a) < -.3 else -.4); r = rng.uniform(1.35, 1.8); s.bent((*(d * 7.0 + (0, 0, up + .8)), r * 1.05), (*(d * 5.5 + (0, 0, up + 6.0)), r), (*(d * (7.0 + .3 * math.cos(3 * a)) + (0, 0, up + top)), r * .66), 'wood', tone=rng.uniform(-.25, .35))
    s.group(f, .1); s.egg((0, 0, up + H - .2), (6.6, 6.2, .9), 'cut', tone=-.3)
    # the hollow somebody looks out of, under a brow of thick bark
    if not still:
        s.group(f, .15); s.egg((0, 5.4, up + 7.0), (5.0, 2.5, 2.5), 'hole', tone=-.8); s.group(f, .5)
        for k in (-1, 1): s.limb((k * .6, 7.5, up + 9.0, 1.15), (k * 5.0, 6.2, up + 10.3, 1.35), 'arm', tone=.75)
        for x, z, l in ((-2.8, 4.3, 1.6), (-.4, 3.9, 1.0), (2.4, 4.2, 1.7)): s.group(f, .2); s.limb((x, 7.1, up + z, .9), (x + .2, 7.4, up + z + l, .45), 'wood', tone=.5)
    # what grows on it
    if wood != 'burnt':
        M.cushion(s, f, (-4.2, -1.4, up + H - 1.6), (3.6, 4.4, 3.2), 10, 1.75, 7, low=.0, edge=lambda x: .55 + .2 * np.sin(4 * x), of='moss')
        for x, y, z, r in ((6.7, 2.4, up + 7.6, 2.3), (6.5, 3.6, up + 5.0, 1.8), (6.9, .6, up + 10.0, 1.7)) if wood == 'oak' else ((6.6, 2.4, up + 7.0, 2.0),): s.group(f, .12); s.turned((x, y, z), [(-.5, r * .5), (-.2, r), (.3, r * .95), (.7, r * .55), (.8, .3)], 'shelf', tone=.2)
    # its arms: two roots each, turned round one another, down to a fist on the ground
    if not still:
        for k in (-1, 1):
            z = 1.0 if slam else 0.0; sh = np.array((k * 5.4, .2, up + 9.6)); el = np.array((k * (11.4 - 1.2 * z), 1.4 - 2.4 * z, up + 9.0 + 7.4 * z)); fi = np.array((k * (12.4 - 4.6 * z), 5.2 - 3.4 * z, 2.2 + 21.0 * z)) + ((0, 1.6 * step * k, max(0, 1.4 * step * k)) if not slam else (0, 0, 0)); s.group(f, .55); s.bent((*sh, 2.6), (*el, 2.3), (*fi, 1.9), 'arm', tone=-.45)
            tw = lambda q, o: (sh * (1 - q) ** 2 + 2 * (2 * el - (sh + fi) / 2) * q * (1 - q) + fi * q * q) + o
            s.group(f, .2); s.bent((*(sh + (k * .4, 1.6, 1.0)), 1.15), (*(tw(.42, np.array((k * 1.9, 1.3, .6)))), 1.2), (*(tw(.80, np.array((-k * 1.0, 1.9, .2)))), .8), 'arm', tone=.55)
            s.group(f, .2); s.bent((*(tw(.40, np.array((-k * 1.8, 1.0, -.4)))), .8), (*(tw(.62, np.array((-k * .4, 2.2, 0)))), .85), (*(tw(.92, np.array((k * 1.7, 1.4, .4)))), .7), 'arm', tone=.1)
            s.group(f, .5); s.egg(tuple(fi + (0, 0, .4)), (3.1, 2.6, 2.3), 'arm', tone=.1)
            for j, (dx, dy) in enumerate(((-2.3, 1.7), (0, 2.5), (2.3, 1.6))): s.group(f, .15); s.limb((*(fi + (k * dx * .8, dy * .5, .4)), 1.15), (*(fi + (k * dx, dy, -1.7 if not slam else 1.4)), .85), 'arm', tone=.4 - .15 * j * k)
            if not slam and way != 180: s.marks += [mark(f, tuple(fi + (k * dx, 2.6, -.6)), ["d", "d"], ["d", "d"], at=(0, 0), sat=(0, 0), tones=dict(d='#%02x%02x%02x' % tuple(int(v) for v in dict(oak=BARKO, birch=BARKB, burnt=BARKX)[wood][1]))) for dx in (-1.15, 1.15)]
    # a twig that has not given up
    if not still or wood == 'oak':
        s.group(f, .1); s.bent((3.4, 1.6, up + H, .75), (4.4, 1.4, up + H + 2.6, .7), (6.4, 1.2, up + H + 4.0, .5), 'wood', tone=.5)
        for q, r, rl in (((7.8, 1.2, up + H + 4.6), (1.9, 1.0, 1.05), -16), ((5.2, 1.4, up + H + 5.0), (1.05, .9, 1.7), 14)) if wood != 'burnt' else (((6.8, 1.2, up + H + 4.4), (.9, .9, 1.0), 0),): s.group(f, .1); s.egg(q, r, 'leaf' if wood != 'burnt' else 'hot', roll=rl, tone=.4)
    if not still and way != 180: s.marks.append(Lights3(f, [(k * 2.5, 7.4, up + 6.9) for k in (-1, 1)]))
    bark = dict(oak=BARKO, birch=BARKB, burnt=BARKX)[wood]; looks = dict(cut=dict(paint=rings_((.5, -.2)), soft=9, contrast=.6), wood=dict(contrast=1.1), arm=dict(contrast=1.15), shelf=dict(gloss=.8), leaf=dict(gloss=.6))
    if wood == 'birch':
        bark_ = [(-1.3, 9.6, .30), (-.55, 11.6, .22), (.62, 10.6, .26), (1.25, 12.0, .2), (-1.0, 4.0, .3), (.35, 3.0, .24), (1.2, 5.2, .3), (2.2, 9.0, .3), (3.0, 11.0, .3), (2.7, 5.0, .34), (-2.4, 8.0, .3), (-2.9, 3.4, .3)]
        def flecks(p, n, tone, w):
            a = np.arctan2(p[:, 0], p[:, 1]); z = p[:, 2] - up; m = np.zeros(len(p), bool)
            for aa, zz, ww in bark_: m |= (np.abs(np.angle(np.exp(1j * (a - aa)))) < ww) & (np.abs(z - zz) < .52) & (np.abs(p[:, 0]) < 9)
            return [(m, 'fleck', -.6)]
        looks['wood'] = dict(contrast=1.0, paint=flecks, also=('fleck',))
    if wood == 'birch':
        def dashes(p, n, tone, w): z = p[:, 2]; j = np.floor(z / 3.1); return [((np.mod(z, 3.1) < 1.0) & (np.sin(p[:, 0] * 1.3 + j * 2.3) > .15) & (np.abs(p[:, 0]) > 8.0) & (z > 3.4), 'fleck', -.4)]
        looks['arm'] = dict(contrast=1.05, paint=dashes, also=('fleck',))
    if wood == 'burnt': looks['wood'] = dict(contrast=1.1, paint=cracks_([(-1.02, up + 2.0, up + 6.0), (1.12, up + 1.6, up + 5.6), (.30, up + .6, up + 3.4), (-.30, up + 10.8, up + 12.6), (.62, up + 10.4, up + 12.6), (2.6, up + 3, up + 8), (-2.4, up + 6, up + 11), (3.1, up + 8, up + 11)]), also=('hot',))
    return s, dict(wood=bark, arm=bark, fleck=BARKX, cut=CUTO if wood != 'burnt' else CUTX, moss=M.MOSS, shelf=SHELF, leaf=LEAFY, hole=HOLE, hot=GLOWX), looks


def root_up(k):
    """A root that it drives up out of the ground: 0 the ground lifts, 1 its tip, 2 half of it, 3 all of it."""
    s = new(); f = Frame((0, 0, 0)); s.part = 'body'; h = (0, .35, .75, 1.0)[k]; s.group(f, .5); [s.egg((x, y, .3), (r, r * .8, q), 'soil', tone=t) for x, y, r, q, t in ((-2.6, .4, 2.6, 1.5, .2), (2.4, 1.0, 2.3, 1.3, -.1), (.2, 2.2, 2.4, 1.2, .3), (.4, -1.6, 2.4, 1.4, 0))]
    if k: s.group(f, .4); s.bent((0, 0, 0, 2.5), (-1.2, .2, 7.6 * h, 1.9), (2.6 * h, .4, 15.0 * h, .4), 'root', tone=.2, tex=lambda p, n, a: np.where(np.mod(p[:, 2] * .42 + p[:, 0] * .2, 1.0) < .24, -1.0, .1)); s.group(f, .3); s.limb((-.9, .4, 5.2 * h, 1.1), (-4.2 * h, .8, 8.6 * h, .3), 'root', tone=.4)
    if k == 3: s.group(f, .2); [s.egg(q, (.9, .8, .8), 'soil', tone=.4) for q in ((-6.4, 1.0, 4.0), (6.0, .6, 5.6), (4.8, 1.6, 1.6))]
    s.marks = []; return s, dict(root=ramp("2a161c 482a20 6c4426 926434 b88848 d8ae6c f0d8a4"), soil=ramp("2a1c1e 422c26 5e4030 7c5840 9c7656 c09a76 e0c4a0"))
