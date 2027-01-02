# The drizzle: a small cloud in a bad temper (the owner chose it on 31 December 2026 and 1 January 2027: change it only at his word). living.py is the kit; poses_more.py says what it does.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math
import numpy as np
from living import *


CLOUDW = ramp("34406e 5264948 7c92bc a8bcd8 d0dfec f0f7fb ffffff".replace("5264948", "526494")); CLOUDS = ramp("1e2042 2e3260 46507e 64749c 8a9cba b4c4d6 e4eef4"); BOLT = ['#fffbe0', '#ffe680', '#ffb834']


def drizzle(way=0, mood='rains', t=0.0, falls=True, bolt=True, big=1.0):
    """A small sulky cloud. It rains on you, and it puts out fires."""
    s = new(); storm = mood == 'storms'; f = Frame((0, 0, 0), turn(yaw=half(way)), big=big); s.part = 'body'; s.marks = []; z = 13.4
    # billows: a flat dark foot, great ones round it, small ones on their shoulders
    P = [((0, 0, z), (7.6, 6.0, 4.6), -.1), ((-7.2, -.4, z - .9), (4.6, 4.3, 3.7), .0), ((7.4, -.2, z - .7), (4.8, 4.5, 3.9), -.1), ((-3.8, -1.2, z + 3.9), (4.6, 4.3, 4.1), .15), ((3.4, -1.4, z + 4.9), (5.0, 4.6, 4.5), .05), ((-.4, 2.4, z + 1.2), (4.9, 3.9, 3.8), .05), ((-8.8, 1.4, z + 1.2), (2.7, 2.6, 2.5), .2), ((8.6, 1.6, z + 1.6), (2.8, 2.7, 2.5), .1), ((-.8, -1.6, z + 7.2), (3.0, 2.9, 2.7), .2), ((5.8, 3.0, z - 1.4), (3.4, 3.0, 2.8), -.1), ((-5.6, 3.2, z - 1.4), (3.4, 3.0, 2.8), .0)]
    for c, r, tn in P: s.group(f, .28); s.egg(c, r, 'cloud', tone=tn - .15)
    under = lambda p, n, tone, w: [((w['P'][:, 2] < z - 1.8) & (n[:, 2] < .1), None, -.9)]
    if way != 180:
        s.group(f, .15); [s.egg((k * 2.7, 5.0, z + 3.0), (2.0, 1.4, 1.4), 'deep', tone=-.2) for k in (-1, 1)]; s.group(f, .5); [s.limb((k * 1.0, 6.3, z + 3.8, 1.0), (k * 4.8, 5.2, z + 5.6, 1.15), 'cloud', tone=.5) for k in (-1, 1)]
        s.marks.append(Lights3(f, [(k * 2.6, 6.0, z + 2.7) for k in (-1, 1)])); s.marks.append(mark(f, (0, 6.4, z + .2), [".kk.", "k..k"], [".k", "k."], at=(0, 2), sat=(0, 0), tones=dict(k='#34406e' if not storm else '#1e2042')))
    rain = [(-8.6, 1.0), (-5.8, 2.6), (-3.0, .2), (-.4, 3.0), (2.4, .4), (5.0, 2.8), (8.2, .8)]
    if not storm and falls:
        for i, (x, y) in enumerate(rain):
            q = (t + i * .37) % 1.0; top = 8.6 - 7.0 * q
            for a in (top, top - 4.6 if top > 4.4 else top + 4.4): s.marks.append(Threads(Frame((0, 0, 0)), [((x, y, a), (x, y, a - 2.2))], "#8cc8f4 #c8ecff", over=False))
        s.marks += [mark(Frame((0, 0, 0)), (x, y, .3), ["b.b", ".b."], ["b.b", ".b."], at=(1, 1), sat=(1, 1), tones=dict(b='#a8dcf8'), on=False, back=["b.b", ".b."]) for x, y in ((-5.8, 2.6), (2.4, .4))]
    elif storm and bolt: s.marks.append(Mark((.6, 2.0, 5.2), ["...ab", "..ab.", ".ab..", "abbbc", "..bc.", ".bc..", ".c...", "c...."], ["...ab", "..ab.", ".ab..", "abbbc", "..bc.", ".bc..", ".c...", "c...."], dict(a=BOLT[0], b=BOLT[1], c=BOLT[2]), at=(3, 2), shines='abc', back=["...ab", "..ab.", ".ab..", "abbbc", "..bc.", ".bc..", ".c...", "c...."]))
    return s, dict(cloud=CLOUDW if not storm else CLOUDS, deep=ramp("1a2044 222a50 2c365e 3a466e 4c5a80 66769a 8c9cb8")), dict(cloud=dict(soft=5, contrast=1.05, paint=under))
