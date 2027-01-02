# The pitcher, which fills and spits (the owner chose it on 31 December 2026, and as it was drawn once more: change it only at his word; what is in it is violet at his word of 1 January 2027: "Purple acid blobs"). living.py is its kit; poses_more.py says what it does.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math
import numpy as np
from living import *

from snapper import leaf_, LEAFS
JUG = ramp("1e3428 345434 567c3c 82a84a b4d060 dcec90 f8fccc"); WINE = ramp("2c0e2c 501a3c 7c2a4c a8425c d06a70 f0a08c ffd4bc"); LIPR = ramp("4a1034 7e1e48 b43458 dc5868 f48c84 ffc0a8 ffeedc"); BREW = ramp("4c1f86 7430b8 a24ee2 cd8cfa e4b8ff f8e4ff ffffff"); INSIDE = ramp("24102a 321634 42203e 562c4a 6e3c58 8a5068 a86a7c")


def blotches(seed=4, low=5.0, many=26):
    """Blotches of wine red, close together at the neck and fewer down the belly."""
    rng = np.random.default_rng(seed); spots = []
    for _ in range(many): z = low + 10.5 * rng.uniform(0, 1) ** .55; spots.append((rng.uniform(-3.14, 3.14), z, rng.uniform(.7, 1.5) * (.55 + .045 * z)))
    def f(p, n, tone, w):
        a = np.arctan2(p[:, 0], p[:, 1]); r = np.hypot(p[:, 0], p[:, 1]); m = np.zeros(len(p), bool)
        for aa, z, q in spots: m |= (np.angle(np.exp(1j * (a - aa))) * r) ** 2 + ((p[:, 2] - z) * .8) ** 2 < q * q
        return [(m, 'wine', .25)]
    return f


def pitcher(way=0, mood='waits', lean=0.0):
    s = new(); f = Frame((0, 0, 0), turn(yaw=half(way), pitch=lean)); s.part = 'body'; s.marks = []; full = mood == 'full'; spits = mood == 'spits'; fat = 1.5 if full else -.5 if spits else 0.0; s.hot = ('brew',); tall = -.6 if full else .8 if spits else 0
    for a, l, w_, r in ((.12, 10.2, 2.2, 1.0), (.95, 11.0, 2.2, 1.1), (1.75, 10.8, 2.2, 1.3), (2.6, 8.6, 2.2, 1.5), (3.6, 8.6, 2.2, 1.5), (4.5, 10.8, 2.2, 1.3), (5.35, 11.0, 2.2, 1.1)): leaf_(s, f, a, l, w_, rise=r)
    H = 15.0 + tall; s.group(f, .6); s.turned((0, 0, 1.0), [(0, 2.4), (1.4, 4.6 + fat), (4.2, 6.5 + fat * 1.15), (7.2, 6.4 + fat), (10.4, 4.9 + fat * .5), (12.6, 4.3), (H - .6, 5.0)], 'jug', tone=.1)
    # its lip: a ribbed roll; the dark inside; the brew
    s.group(f, .15); s.ring((0, 0, H + .9), 5.5, 1.45, 'lip', tone=.1, pitch=6); s.group(f, .1); s.egg((0, -.2, H - 1.6), (4.6, 4.4, 1.6), 'inside', tone=-.4); level = H + (.7 if full else .0 if not spits else -1.2); s.group(f, .1); s.egg((0, .1, level), (4.4, 4.2, .5), 'brew', tone=-.2)
    # the lid: one broad leaf on a hinge at the back, red below, as a hood
    tip = dict(waits=-62, full=-26, spits=-96)[mood]; lid = Frame((0, -4.6, H + 1.0), turn(pitch=tip), within=f)
    for k in (-1, 1): h = Frame((k * 2.0, 5.0, .4), turn(roll=-16 * k), within=lid); s.group(h, .5); s.egg((0, 0, 0), (2.9, 5.4, .8), 'lid', tone=.1); s.egg((-k * .8, 3.6, 0), (1.9, 3.2, .7), 'lid', k=.8)
    s.group(lid, .1); s.limb((0, .2, 1.0, .6), (0, 9.2, .7, .35), 'jug', tone=.9)
    s.group(f, .3); s.limb((0, -4.4, H - 2.0, 1.1), (0, -4.8, H + 1.2, .9), 'jug')
    if way != 180:
        ey = 6.0 + fat; s.group(f, .15); s.egg((0, ey - 1.9, 7.9), (4.3, 1.9, 1.75), 'deep', tone=-.8); s.marks.append(Lights3(f, [(k * 2.05, ey - .4, 8.1) for k in (-1, 1)]))
    if full and way != 180: s.marks += [mark(f, (x, y, level + 1.0), ["b"], ["b"], at=(0, 0), sat=(0, 0), tones=dict(b='#ffffff'), shines='b') for x, y in ((-1.6, .6), (1.9, -.4))]
    elif way != 180: s.marks += [mark(f, (-1.8, .4, level + .7), ["b"], ["b"], at=(0, 0), sat=(0, 0), tones=dict(b='#ffffff'), shines='b')]
    return s, dict(leaf=LEAFS, jug=JUG, wine=WINE, lip=LIPR, inside=INSIDE, brew=BREW, lid=WINE, deep=ramp("141c1e 18262a 1e3032 263c3c 304a48 40605a 58786e")), dict(jug=dict(gloss=1.6, sharp=(.965, .02), soft=6, contrast=1.1, back=.5, paint=blotches(), also=('wine',)), lip=dict(gloss=1.0, sharp=(.95, .03), paint=ribs_(15, least=0, deep=1.25, crest=.2, side=2, flat=1.0)), lid=dict(gloss=.7))
