# The snapper: its leaves and its neck, and its head, which goes out on a vine (the owner chose it on 31 December 2026, and as it was drawn once more: change it only at his word). living.py is its kit; poses_more.py says what it does.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math
import numpy as np
from living import *

LEAFS = ramp("143430 1f5038 2f7440 509a48 80c054 b8e070 ecf8b0"); SHELLG = ramp("1c3a2c 2c5a34 4a8440 78ae48 aed458 dcf080 fafcc4"); THROAT = ramp("3a0c22 6e1430 a4243c d44450 f47c74 ffb09c ffe0d0"); TOOTH = ramp("8a7458 bca47c e0cca0 f6eac8 fffaea ffffff ffffff"); VINES = ramp("1a3a34 28583c 40803e 68a84a 9ccc5c ccec84 f4fcc0"); GULLET = ramp("20060f 2a0a16 36101e 461626 581e30 702a3e 8c3a4e"); LIPG = ramp("24482c 3c6c36 5c9440 88b84c b8d864 e0f090 f8fcc8"); DEEPG = ramp("240c1c 300f22 3c1428 4a1a30 5c2238 6e2e44 844054")


def leaf_(s, f, a, long, wide, z=.4, rise=2.0, of='leaf', tone=0.0, droop=0.0):
    """A broad leaf that lies out from the middle, folded along its rib as a boat is: each half of it has its own light."""
    d = np.array((math.sin(a), math.cos(a) * .95, 0)); m = Frame(d * long * .50 + (0, 0, z + rise), turn(yaw=math.degrees(a)) @ turn(pitch=9 + droop), within=f)
    for k in (-1, 1):
        s.group(m, .12); h = Frame((k * wide * .46, 0, 0), turn(roll=-24 * k), within=m); s.at(h); s.group(h, .5); s.egg((0, 0, 0), (wide * .60, long * .47, .62), of, tone=tone); s.egg((-k * wide * .22, long * .33, -.35), (wide * .36, long * .30, .52), of, tone=tone, k=.9)
    s.group(m, .5); s.limb((0, long * .22, -.2, wide * .44), (0, long * .66, -1.3, .22), of, tone=tone - .1); s.group(m, .1); s.limb((0, -long * .42, .15, .40), (0, long * .52, -.75, .26), of, tone=tone + 1.2)


class Fangs:
    """Teeth along a lip, each a pixel broad and two or three long, set apart so that one sees what is behind them. places: where each has its root; way: 1 for those that hang, -1 for those that stand."""
    def __init__(g, f, places, way, tones, long=3): g.p = [(f(q), l) for q, l in places]; g.way, g.t, g.long = way, [hx(t) for t in tones.split()], long
    def lay(g, im, shine, T, way):
        taken = set(); ys = [T(p)[1] for p, _ in g.p]; mid = sum(ys) / len(ys)
        for p, l in g.p:
            q = np.asarray(T(p), float)
            if q[1] < mid - 3.2: continue
            r, c = S.place(q)
            if c in taken or c - 1 in taken or c + 1 in taken: continue
            taken.add(c)
            for i in range(l): k = (r + i * g.way, c); im[k] = g.t[min(len(g.t) - 1, i + (3 - l) * (i > 0))]; shine.pop(k, None)


def rosette(s, f, spec, of='leaf'):
    for a, l, w, r, t in spec: leaf_(s, f, a, l, w, rise=r, tone=t, of=of)


def trap(s, h, gape, big=1.0, front=False):
    """The head: two shells on a hinge, each green without and red within, a pale lip, teeth along it. gape: how far each is open, in degrees."""
    a, b = Frame((0, -4.2, .3), turn(pitch=-gape), within=h, big=big), Frame((0, -4.2, -.3), turn(pitch=gape * .82), within=h, big=big)
    veins = lambda p, n, al: np.where(np.mod(np.arctan2(p[:, 0], p[:, 1] + .6) * 3.0 + .5, 1.0) < .17, -.75, .1) + np.where(np.abs(p[:, 0]) < .5, .5, 0)
    for q, up in ((a, 1), (b, -1)):
        s.group(q, .3); s.egg((0, 5.6, .6 * up), (6.9, 6.4, 3.9 if up > 0 else 3.2), 'shell', tone=.1 if up > 0 else -.1, tex=veins); s.egg((0, 6.2, -3.2 * up), (8.4, 8.4, 3.4), 'shell', op=CUT, k=.25)
        s.group(q, .1); s.egg((0, 5.3, .10 * up), (6.45, 6.1, 3.2 if up > 0 else 2.6), 'throat', tone=.1 if up > 0 else .4); s.egg((0, 6.0, -2.9 * up), (8, 8, 3.1), 'throat', op=CUT, k=.2)
        s.group(q, .12); s.ring((0, 5.6, .1 * up), 6.55, .5, 'lip', tone=.2, narrow=.93)
    s.group(h, .3); s.egg((0, -1.3 * big, 0), (5.7 * big, 3.3 * big, 3.3 * big if gape > 10 else 1.6 * big), 'gullet', tone=.0)
    if gape > 10: on = lambda t, rx, ry: np.array((rx * math.sin(t), 5.6 + ry * math.cos(t), 0)); s.marks += [Fangs(b, [(on(t, 6.5, 6.0) + (0, 0, .3), 2) for t in (-1.36, -.80, -.27, .27, .80, 1.36)], -1, "#e0cca0 #fffaea"), Fangs(a, [(on(t, 6.7, 6.2) + (0, 0, -.2), 3 if abs(t) < 1.2 else 2) for t in (-1.5, -1.02, -.52, 0, .52, 1.02, 1.5)], 1, "#d8c498 #fffaea #ffffff")]
    else: on = lambda t, rx, ry: np.array((rx * math.sin(t), 5.6 + ry * math.cos(t), 0)); s.marks += [Fangs(a, [(on(t, 6.7, 6.2) + (0, 0, .3), 2) for t in (-1.5, -1.02, -.52, 0, .52, 1.02, 1.5)], 1, "#e0cca0 #ffffff"), Fangs(b, [(on(t, 6.7, 6.2) + (0, 0, .4), 1) for t in (-1.26, -.77, -.26, .26, .77, 1.26)], -1, "#fffaea")]
    return a, b


def neck(s, f, pts, r0=2.0, r1=1.5):
    """The vine it reaches out on."""
    P = np.array(pts, float); s.group(f, .6)
    s.bent((*P[0], r0), (*P[1], (r0 + r1) / 2), (*P[2], r1), 'vine', tone=.15, tex=lambda p, n, al: np.where(np.mod(al * 5.0, 1.0) < .22, -1.0, .1))


def snapper(way=0, mood='waits', reach=0.0):
    s = new(); f = Frame((0, 0, 0), turn(yaw=half(way, 52))); s.part = 'body'; s.marks = []; front = way == 0
    rosette(s, f, ((.10, 9.4, 2.6, 1.2, .1), (.86, 10.2, 2.7, 1.2, -.1), (1.62, 10.4, 2.6, 1.5, -.1), (2.5, 8.8, 2.6, 1.7, .0), (3.7, 8.8, 2.6, 1.8, .0), (4.66, 10.4, 2.6, 1.5, .1), (5.42, 10.2, 2.7, 1.2, .1)))
    # one that has not opened yet
    for a, l, r in ((4.85, 8.4, 1.9),): d = np.array((math.sin(a), math.cos(a), 0)); s.group(f, .3); s.limb((*(d * 3.0 + (0, 0, 2.6)), .7), (*(d * l + (0, 0, 5.8)), .6), 'vine'); s.group(f, .2); s.egg(tuple(d * (l + .6) + (0, 0, 7.0)), (r * 1.1, r, r * 1.35), 'shell', tone=.2)
    top = (0, .6, 15.6) if mood != 'draws' else (0, -2.6, 16.6); neck(s, f, [(0, -.4, 1.6), (0, -5.0, 8.4), (0, top[1] - 3.4, top[2] - 1.2)])
    gape = dict(waits=20, draws=38, shut=5)[mood]; h = Frame(top, turn(pitch=(-36 if front or way == 180 else -16) + (-8 if mood == 'draws' else 0)), within=f); a, b = trap(s, h, gape)
    if way != 180: s.marks.append(Lights3(a, [(k * 2.6, 5.4, 4.6) for k in (-1, 1)]))
    return s, dict(leaf=LEAFS, shell=SHELLG, throat=THROAT, gullet=GULLET, lip=LIPG, vine=VINES), dict(shell=dict(gloss=1.0, sharp=(.965, .025), soft=6), throat=dict(gloss=.8, contrast=1.1), leaf=dict(soft=8))


def snap_head(way=0, gape=30):
    """The head alone, as it goes out."""
    s = new(); f = Frame((0, 0, 0), turn(yaw=half(way, 62))); s.part = 'body'; s.marks = []; front = way == 0; h = Frame((0, 0, 4.0), turn(pitch=-34 if front else -4), within=f); a, b = trap(s, h, gape); 
    if way != 180: s.marks.append(Lights3(a, [(k * 2.6, 5.4, 4.6) for k in (-1, 1)]))
    return s, dict(shell=SHELLG, throat=THROAT, gullet=GULLET, lip=LIPG), dict(shell=dict(gloss=1.0, sharp=(.965, .025), soft=6), throat=dict(gloss=.8, contrast=1.1))


def snap_root(way=0):
    """What stays where it grows while its head is out: the leaves, the one that has not opened, and the foot of its neck."""
    s = new(); f = Frame((0, 0, 0), turn(yaw=half(way, 52))); s.part = 'body'; s.marks = []
    rosette(s, f, ((.10, 9.4, 2.6, 1.2, .1), (.86, 10.2, 2.7, 1.2, -.1), (1.62, 10.4, 2.6, 1.5, -.1), (2.5, 8.8, 2.6, 1.7, .0), (3.7, 8.8, 2.6, 1.8, .0), (4.66, 10.4, 2.6, 1.5, .1), (5.42, 10.2, 2.7, 1.2, .1)))
    for a, l, r in ((4.85, 8.4, 1.9),): d = np.array((math.sin(a), math.cos(a), 0)); s.group(f, .3); s.limb((*(d * 3.0 + (0, 0, 2.6)), .7), (*(d * l + (0, 0, 5.8)), .6), 'vine'); s.group(f, .2); s.egg(tuple(d * (l + .6) + (0, 0, 7.0)), (r * 1.1, r, r * 1.35), 'shell', tone=.2)
    neck(s, f, [(0, -.4, 1.6), (0, -1.6, 5.4), (0, -1.0, 9.2)])
    return s, dict(leaf=LEAFS, shell=SHELLG, throat=THROAT, gullet=GULLET, lip=LIPG, vine=VINES), dict(shell=dict(gloss=1.0, sharp=(.965, .025), soft=6), leaf=dict(soft=8))
