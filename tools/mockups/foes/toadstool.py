# The stoolie: old, young, a bun, and one that glows (the owner chose it on 31 December 2026, and as it was drawn once more: change it only at his word). living.py is its kit; poses_more.py says what it does.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math
import numpy as np
from living import *

CAPR = ramp("341024 641a30 98262e cc3a34 ec6040 fc9460 ffcc94"); WART = ramp("a07060 caa07c e6cca0 f6e8c4 fffaea ffffff ffffff"); STEM = ramp("4a3a4c 76606a a48a82 ccb498 ead8b4 faf0d6 ffffff"); GILL = ramp("341c2a 55303a 7c4c4a a4725e c89c7c e6c8a4 f8ecd0")
CAPB = ramp("36202c 5c3430 8a5236 b87a44 dca45c f4cc88 fff0c4"); CAPG = ramp("0e3c50 146478 228ea0 40bcc0 7ce4d8 bcfaec f2fffb"); WARTG = ramp("7ad0cc a0e8dc c8f8ec e8fff8 ffffff ffffff ffffff"); DEEPS = ramp("1c1424 22182a 2a1e32 34263a 402e42 4e3a4c 5e485a")


def toadstool(way=0, age='old', mood='stands', step=0.0, lean=0.0):
    """One of the family: 'old' is a broad cap, 'young' a round one that has not opened, 'bun' a brown one, 'glow' the one that shines."""
    s = new(); big = dict(old=1.0, young=.78, bun=.74, glow=.66)[age]; f = Frame((0, 0, 0), turn(yaw=half(way), pitch=lean), big=big); s.part = 'body'; s.marks = []; still = mood == 'still'; up = 0 if still else 1.4; puff = 1.0 if mood == 'puffs' else 0.0; swell = 1.0 if mood == 'swells' else 0.0
    if not still:
        for k in (-1, 1): s.group(f, .5); s.egg((k * 3.2, 1.8 + 2.0 * step * k, 1.1 + max(0, -1.2 * step * k)), (2.5, 3.0, 1.7), 'foot', tone=.3)
    # the foot of it, fat below, and narrower under the cap
    s.group(f, 1.2); s.turned((0, 0, up), [(0, 4.6), (2.2, 5.6), (4.6, 5.0), (8.0, 3.7), (14.0, 3.4)], 'stem', tone=.0)
    s.group(f, .15); s.egg((0, 3.6, up + 9.2), (4.1, 1.8, 3.0), 'deep', tone=-.6)
    # a torn collar round it
    rag = lambda p, n, a: np.where(np.mod(np.arctan2(p[:, 0], p[:, 1] + 1e-6) * 2.6 + 40, 1.0) < .22, -1.3, .15)
    s.group(f, .15); s.turned((0, .1, up + 4.1), [(0, 6.7), (.9, 6.2), (2.0, 4.4), (2.6, 3.6)], 'collar', tone=.9, tex=rag); s.egg((0, .1, up + 3.1), (6.2, 6.2, 1.6), 'collar', op=CUT, k=.1)
    z = up + 11.4 + .8 * puff; r = dict(old=10.8, young=7.6, bun=8.8, glow=9.0)[age] + .9 * swell; h = dict(old=8.2, young=10.6, bun=6.8, glow=9.4)[age] + 1.0 * swell - .8 * puff; tilt = Frame((0, 0, z + .6), turn(pitch=-8), within=f)
    prof = [(-.9, r * .93), (0, r), (h * .22, r * .97), (h * .48, r * .82), (h * .74, r * .54), (h * .93, r * .26), (h, .6)] if age != 'glow' else [(-.9, r * .94), (0, r), (h * .26, r * .86), (h * .52, r * .60), (h * .78, r * .36), (h, .7)]
    s.group(tilt, .5); s.turned((0, 0, 0), prof, 'cap'); s.egg((0, 0, -3.4), (r * .93, r * .93, 3.2), 'gill', op=CUT, k=.2)
    s.group(tilt, .1); s.disc((0, 0, -.3), r * .86, .4, 'gill', tone=-.8)
    # the warts: large ones round the crown, small ones toward the brim, each a scale of its own
    rng = np.random.default_rng(dict(old=5, young=9, bun=2, glow=4)[age])
    if age in ('old', 'young', 'glow'):
        ring = dict(old=[(.40, -.55, 1.7), (.46, .85, 1.5), (.52, 2.3, 1.6), (.44, 3.9, 1.6), (.80, .10, 1.45), (.78, 1.25, 1.2), (.80, 2.0, 1.1), (.80, 3.05, 1.4), (.80, 4.2, 1.1), (.79, 5.05, 1.35), (.95, .72, .75), (.95, 5.75, .8)], young=[(.62, -.2, 1.3), (.62, 1.4, 1.1), (.60, 2.9, 1.2), (.62, 4.5, 1.2), (.93, .62, 1.0), (.93, 2.1, .9), (.93, 3.6, 1.0), (.93, 5.4, 1.0)])[age] if age != 'glow' else [(.30, .4, .9), (.55, 1.7, .8), (.55, 5.2, .9), (.75, .5, .8), (.75, 2.9, .8), (.78, 4.2, .8)]
        P = np.array(prof[1:]); 
        for u, a, q in ring:
            rr = r * u; zz = np.interp(-rr, -P[:, 1], P[:, 0]); slope = np.interp(-rr - .4, -P[:, 1], P[:, 0]) - np.interp(-rr + .4, -P[:, 1], P[:, 0]); tip = math.degrees(math.atan2(slope, .8)); s.group(tilt, .06); w = Frame((rr * math.sin(a), rr * math.cos(a), zz + .1), turn(yaw=math.degrees(a)) @ turn(pitch=abs(tip)), within=tilt); s.at(w); s.group(w, .06)
            s.box((0, 0, 0), (q * 1.05, q * .95, .55), 'wart', soft=.45, yaw=rng.uniform(-40, 40), tone=-1.0)
    if age == 'bun': pass
    if not still and way != 180: s.marks.append(Lights3(f, [(k * 1.95 / big ** .5, 5.2, up + 8.5) for k in (-1, 1)]))
    cap = dict(old=CAPR, young=CAPR, bun=CAPB, glow=CAPG)[age]; s.hot = ('cap', 'wart') if age == 'glow' else ()
    return s, dict(cap=cap, wart=WART if age != 'glow' else WARTG, stem=STEM, collar=STEM, gill=GILL if age != 'glow' else CAPG, foot=GILL, deep=DEEPS), dict(cap=dict(gloss=1.3 if age != 'glow' else .6, sharp=(.972, .02), soft=7, contrast=1.1), stem=dict(contrast=1.05))
