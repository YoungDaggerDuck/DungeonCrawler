# The cactus, in three shapes: the tall one with its arms, the barrel, the one of paddles (the owner chose it on 31 December 2026, and as it was drawn once more: change it only at his word). living.py is its kit; poses_more.py says what it does.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math
import numpy as np
from living import *

CACT = ramp("123036 184a48 22694f 3c9254 6cb962 a9de80 eaf8bc"); CACT2 = ramp("17323c 1f4c50 2c6e62 4c9670 7cbc84 b4deA0 f0f8d0"); PETAL = ramp("6a1646 a02a5c d44a78 f47c98 ffb0b4 ffd8cc fff4e8"); HEART = ramp("7a3a1c b8641e e89428 fcc040 ffe070 fff4b0 fffce4"); FRUIT = ramp("4a1036 7c1c48 b43058 dc5470 f48894 ffc0b8 ffe8dc"); DEEP_ = ramp("10202a 142832 18303a 1c3a42 22464a 2a5252 36625c"); WOODR = ramp("2a1a22 48302a 6e4c36 94704a bc9864 dcc08c f4e4bc")
def sp(f, q, back=True): return mark(f, q, ["s"], ["s"], at=(0, 0), sat=(0, 0), tones=dict(s='#fbf4cc'), back=["s"])


def column(s, f, z0, z1, r0, r1, r2, n, thick, of='cact', turnby=0.0, tone=0.0, k=.32, flat=.94):
    """A ribbed column: so many ribs from its foot, over its belly, to the middle of its top. It gives back where the crest of each rib is, so far up."""
    ribs = []
    for i in range(n):
        a = 2 * math.pi * (i + turnby) / n; d = np.array((math.sin(a), math.cos(a) * flat, 0)); ribs.append(a); s.group(f, k=k) if i == 0 else None
        s.bent((*(d * r0 + (0, 0, z0)), thick * .92), (*(d * r1 + (0, 0, z0 + (z1 - z0) * .48)), thick), (*(d * r2 + (0, 0, z1)), thick * .72), of, tone=tone)
    s.limb((0, 0, z0 + 1, r1 * .82), (0, 0, z1 - 2.2, r1 * .70), of, tone=tone - .6)
    return ribs


def bloom(s, f, c, r=2.0, n=6, big=1.0, tilt=0.0):
    """A flower that lies open: petals round a heart."""
    b = Frame(c, turn(pitch=tilt), within=f, big=big)
    for i in range(n): a = 2 * math.pi * (i + .25) / n; s.group(b, .12); s.egg((r * math.sin(a), r * .95 * math.cos(a), .25 + .1 * (i % 2)), (1.25, 1.75, .62), 'petal', yaw=math.degrees(a), pitch=-16, tone=.35 * math.cos(a + .6) + .1)
    s.group(b, .1); s.egg((0, 0, .2), (r * .8, r * .75, .5), 'petal', tone=-.5); s.group(b, .1); s.egg((0, 0, 1.0), (1.05, 1.0, .75), 'heart', tone=.3)


def face_(s, fy, fz, fw, of='deep', h=2.6): s.egg((0, fy + .4, fz - .5), (fw * .5, 2.4, h), of, op=CUT, k=.2)                      # (cut out of what was told last)
def dark_(s, f, fy, fz, fw, h=2.6): s.group(f, .1); s.egg((0, fy - 2.9, fz - .5), (fw * .54, 1.9, h + .7), 'deep', tone=-1.0)


def cactus(way=0, form='tall', mood='stands', gust=0.0):
    s = new(); f = Frame((0, 0, 0), turn(yaw=half(way, 44 if form != 'pads' else 24))); s.part = 'body'; still = mood == 'still'; swell = 1.0 if mood == 'swells' else 0.0; s.marks = []; spines = []; tufts = []; paint = None
    if form == 'tall':
        up = 0 if still else .6; H = 18.0; n = 9; fz, fy, fw = up + 9.8, 6.0, 8.8; ribs = column(s, f, up + .6, up + H, 3.0, 4.2 + .5 * swell, 1.1, n, 2.25 + .2 * swell, turnby=0)
        if not still: face_(s, fy, fz, fw); dark_(s, f, fy, fz, fw)
        for z in (3.0, 8.4, 13.8):
            for i, a in enumerate(ribs):
                zz = z + (2.7 if i % 2 else 0); u = zz / H
                if zz > H - 2: continue
                R = np.interp(u, (0, .48, .8, 1), (3.0, 4.2, 3.4, 1.1)) + 2.2 * np.interp(u, (0, .8, 1.0), (1, .95, .6)); spines.append((R * math.sin(a), R * .94 * math.cos(a), up + zz, a))
        for k, z0, out, z1, th in ((-1, 6.8, 9.8, 15.6 + 1.0 * swell, 2.35), (1, 9.4, 9.4, 16.8 + 1.0 * swell, 2.05)):
            s.group(f, .5); s.bent((k * 4.6, 0, up + z0, th * .9), (k * (out - .3), .3, up + z0 - .3, th), (k * out, .3, up + z0 + 3.4, th), 'arm', tone=.1); s.limb((k * out, .3, up + z0 + 3.0, th), (k * (out - .3), .3, up + z1 - 2.0, th * .86), 'arm', tone=.1)
            for z in np.arange(z0 + .8, z1 - 1.4, 3.4): tufts.append((k * (out + th), .3, up + z, k))
            for j, z in enumerate(np.arange(z0 + 1.6, z1 - 1.6, 3.4)): spines.append((k * out - .6, .3 + th, up + z, 0))
        s.group(f, .2); s.egg((-9.6, .4, up + 16.4 + swell), (1.35, 1.3, 1.7), 'fruit', tone=.2); bloom(s, f, (.4, -.4, up + H + 1.9), 2.3, 6, tilt=10); paint = ribs_(n)
    elif form == 'barrel':
        up = 0 if still else .5; H = 13.2; n = 13; fz, fy, fw = up + 7.2, 8.0, 9.0; ribs = column(s, f, up + .6, up + H, 4.0, 6.2 + .6 * swell, 1.8, n, 2.3, turnby=0)
        if not still: face_(s, fy, fz, fw); dark_(s, f, fy, fz, fw)
        for z in (2.4, 7.2):
            for i, a in enumerate(ribs):
                zz = z + (2.4 if i % 2 else 0); u = zz / H; R = np.interp(u, (0, .48, .8, 1), (4.0, 6.2, 5.0, 1.8)) + 2.2 * np.interp(u, (0, .8, 1.0), (1, .95, .7)); spines.append((R * math.sin(a), R * .94 * math.cos(a), up + zz, a))
        paint = ribs_(n)
        for x, y, z in ((-3.0, 2.2, 1.6), (2.8, 2.6, 1.5), (.2, -1.6, 2.2)): s.marks.append(mark(f, (x, y, up + H + z), [".PP.", "PyYp", ".pq."], None, at=(1, 1), tones=dict(P='#ffd8cc', p='#f47c98', q='#d44a78', y='#ffe070', Y='#e89428'), on=False, back=[".PP.", "PyYp", ".pq."]))
        if way in (45, -45): s.marks[-3:] = [mark(f, (x, y, up + H + z), None, None, at=(1, 1), tones={}) for x, y, z in ()] or s.marks[-3:]
    else:
        up = 0 if still else .4; fz, fy, fw = up + 9.6, 3.3, 8.6; pads = [((0, 0, up + 8.8), (6.8, 3.0, 9.4), 0, 0), ((-5.6, -.6, up + 18.2), (4.7, 2.4, 5.8), 0, -26), ((5.8, -.2, up + 16.6), (3.9, 2.2, 4.9), 0, 34), ((1.4, -1.6, up + 20.2), (3.3, 2.0, 4.3), 0, 6)]
        for j, (c, r, yw, rl) in enumerate(pads):
            s.group(f, .3)
            if j: s.egg(c, r, 'pad', roll=rl, tone=.15 - .1 * j)
            else: s.egg((0, 0, up + 11.2), (6.9, 3.1, 7.2), 'pad', tone=.15); s.egg((0, 0, up + 5.4), (4.6, 2.8, 6.0), 'pad', tone=.15, k=2.4)
            A = turn(roll=rl); g = ((-.42, .42), (.42, .42), (0, -.05), (-.55, -.42), (.52, -.42)) if j else ((-.44, .66), (.44, .66), (0, .80), (-.80, .2), (.80, .2), (-.42, -.36), (.42, -.36), (0, -.58))
            if j == 0:
                s.egg((0, 0, up - 2.0), (9, 9, 2.6), 'pad', op=CUT, k=.3)
                if not still: face_(s, fy, fz, fw); dark_(s, f, fy, fz, fw)
            for a, b in g: d = math.sqrt(max(0, 1 - a * a - b * b)); spines.append((*(np.asarray(c) + A @ (np.array((a, d, b)) * r)), 0)); spines.append((*(np.asarray(c) + A @ (np.array((a, -d, b)) * r)), 0))
        for x, y, z, rl in ((-8.6, -.4, up + 23.2, -34), (-5.6, -.4, up + 24.2, -14), (9.0, 0, up + 20.6, 40), (6.4, 0, up + 21.6, 20)): s.group(f, .15); s.egg((x, y, z), (1.25, 1.15, 1.8), 'fruit', roll=rl, tone=.2)
        bloom(s, f, (1.8, -1.4, up + 24.4), 1.5, 6, big=.86, tilt=20)
    # its foot: a few roots that hold on
    for a, l in ((.5, 6.6), (1.9, 6.2), (3.4, 5.4), (4.9, 6.4), (5.9, 6.8)): d = np.array((math.sin(a), math.cos(a) * .9, 0)); wide = 1.3 if form == 'barrel' else 1.0; s.group(f, .4); s.bent((*(d * 3.0 * wide + (0, 0, 1.4)), 1.25), (*(d * (l - 1.6) * wide + (0, 0, 1.3)), .95), (*(d * l * wide + (0, 0, .2)), .5), 'root', tone=.2 * math.cos(a))
    A = turn(yaw=half(way, 44 if form != 'pads' else 24) if way != 180 else 180)
    for x, y, z, _ in spines:
        w = A @ np.array((x, y, z))
        if w[1] > .8 and not (not still and way != 180 and abs(x) < fw * .5 + .8 and y > 0 and abs(z - fz) < 2.8): s.marks.append(sp(f, (x, y, z)))
    for x, y, z, k in tufts: s.marks.append(Threads(f, [((x + .1 * k, y, z), (x + 1.2 * k, y, z + .5))], "#fbf4cc", over=True))
    if not still and way != 180: s.marks.append(Lights3(f, [(k * 1.95, fy - .9, fz - .5) for k in (-1, 1)]))
    looks = dict(cact=dict(gloss=.7 if form != 'barrel' else .25, sharp=(.965, .025), soft=7), pad=dict(gloss=.9, sharp=(.97, .02)), arm=dict(gloss=.7, sharp=(.965, .025)), fruit=dict(gloss=1.6), petal=dict(contrast=.9))
    if paint: looks['cact']['paint'] = paint
    return s, dict(cact=CACT, arm=CACT, pad=CACT, petal=PETAL, heart=HEART, fruit=FRUIT, deep=DEEP_, root=WOODR), looks


class Lights3(Lights):
    """The two lights of somebody who may be turned half away: the farther one is a pixel broad."""
    def lay(e, im, shine, T, way):
        if way == 'north': return
        P = [np.asarray(T(p), float) for p in e.places]; far = abs(P[0][1] - P[1][1]) > 1.2
        for i, q in enumerate(P):
            r, c = S.place(q); thin = far and q[1] < max(p[1] for p in P) - .5; right = q[0] > P[1 - i][0]; cols = [(0, 0), (1, 1)] if not thin else [(0, 1)]
            for dc, t in cols:
                for dr in (0, 1): k = (r + dr, c + dc - (1 if not thin and not right else 0)); im[k] = shine[k] = e.t[(0, 1)[t] if dr == 0 else (2, 3)[t]]
