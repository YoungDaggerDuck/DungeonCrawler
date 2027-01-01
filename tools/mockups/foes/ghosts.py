# Five ghosts (the owner, 1 January 2027, of these: "Ghosts all, but fix gravedigger shovel ... Maybe he holds side of him? Remove patch from 1"): a sheet with nobody under it, a sleepwalker who still looks for the door, a grey lady, a gravedigger for whom nobody was left to dig, and a little one with a wreath of daisies.
# Made as the little folk are, with wraiths.py's folds and rags. They have two holes for eyes, set by hand, with a small light in each. That one sees through them, and that they fade where they have no legs, is the game's (Scene.Foes.Haunts.cs).
#
#   python3 -W ignore tools/mockups/foes/ghosts.py out.png [which]
import math
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path[:0] = [p for p in (HERE, os.path.dirname(HERE)) if p not in sys.path]
import numpy as np
import aslant
from little_folk import One, Pose, BRASS, cuff, ramp
from sculpt import CUT, place
from wraiths import both, hx, pi2, pleat, rags, seams, strips, torn

LINEN = ramp("5a5068 7c7286 a59ca2 cdc5bc e8e0cc f6f0dc fffdf0"); SOCKET = ramp("15122a 17142e 1a1732 1e1b38 231f40 282448 2e2a50")
GREEN, BLUE, VIOLET = ramp("2f5366 457686 629ca4 8cc2c0 b8dfd4 dcf4e6 fafff6"), ramp("34487c 4c68a0 6e8fc2 98b6dc c2d8ee e2f0f8 ffffff"), ramp("463c70 625692 8478b4 aaa0d0 cec6e6 eae4f4 ffffff")
WAX, FIRE = ramp("a08a78 c8b490 e6d6b0 f6ecca fdf8e0 fffcf0 ffffff"), ramp("1a3a9a 2660cc 3a92e8 5cc2f8 98e6fd d2f8ff ffffff")
COLD, WARM, PALE = ("#ffffff", "#b8f6ec"), ("#fff6c8", "#ffcc66"), ("#ffffff", "#cfc4ff")


def holes(o, x, y, z, wide=2, high=3, light=COLD): """Two holes for eyes, each so many pixels broad and high, with a light low in each (finish sets them)."""; o.eyes_ = (x, y, z, wide, high, light)


def trail(o, R=(7.0, 7.4, 7.0, 6.2, 4.4), z=5.0, tone=-.1, tail=(3.0, -1.0), n=6, deep=.8):
    """What it has instead of legs: it narrows and runs out to one side, as smoke does."""
    s, b = o.s, o.body; v = o.wave(0, 1.0); s.group(b, 2.2); s.turned((0, 0, 0), [(z, R[0]), (z + 2.6, R[1]), (z + 6.0, R[2]), (z + 9.6, R[3]), (z + 12.4, R[4])], "mist", tone=tone, tex=rags(n, deep, 16))
    s.bent((0, 0, z + 1.4, R[0] * .78), (tail[0] * .5 + v * .4, tail[1] * .4, z - 2.0, R[0] * .50), (tail[0] * -1.2 + v, tail[1], z - 4.6, 1.6), "mist", tone=tone - .2); s.bent((tail[0] * -1.0 + v, tail[1], z - 4.4, 1.7), (tail[0] * -2.2 + v, tail[1], z - 5.0, 1.1), (tail[0] * -3.2 + v, tail[1], z - 3.4, .3), "mist", tone=tone - .2)


def finish(o, dress, _=None):
    """The picture, as the folk's are made; then its eyes. Gives {(row, column): colour} and which of its pixels shine."""
    im = o.draw(dress); shine = set(); told = lambda q: tuple(int(v) for v in q); fire = {told(q) for q in dress.get("fire", ())}; K, D = hx("#15122a"), hx("#231f40"); behind = o.way == "back"
    if getattr(o, "mouth_", 0) and not behind:
        r, c = place(o.head((0, o.eyes_[1] + .6, -2.6))); a = dict(side=1, west=-1).get(o.way, 0)
        for j in range(o.mouth_):
            for d in ((0,) if a else (-1, 0)):
                if (r + j, c + d + a) in im: im[r + j, c + d + a] = K if j < o.mouth_ - 1 else D
    if getattr(o, "eyes_", None) and o.pose.eyes != "none":
        x, y, z, wide, high, light = o.eyes_; shut = o.pose.eyes == "shut"; put = {}
        if not behind:
            at = {k: place(o.head((k * x, y, z))) for k in (-1, 1)}; far = dict(side=1, west=-1).get(o.way, 0)
            if far: n, f = at[-far], at[far]; at[far] = (f[0], max(f[1], n[1] + 3) if far > 0 else min(f[1], n[1] - 3))
            for k, (r, c) in at.items():
                w = 1 if k == far else wide; cols = [c + (i if k > 0 else -i) for i in range(w)] if not far else [c - i * far for i in range(w)]
                if shut: put.update({(r + high - 2, q): K for q in cols}); continue
                for q in cols:
                    for j in range(high):
                        if j == 0 and not far and w > 1 and q == (max(cols) if k < 0 else min(cols)): continue
                        put[r + j, q] = K if j < high - 1 else D
                low = min(cols) if k != far else cols[0]
                for j, tone in ((high - 2, light[0]), (high - 1, light[1])): put[r + j, low] = hx(tone); shine.add((r + j, low))
        elif aslant.drawing:
            # from a side and up the screen: the near one, the last there is of its face
            p = max((o.head((k * x, y, z)) for k in (-1, 1)), key=lambda q: q[1]); r, c = place(p); s = 1 if aslant.drawing == "U" else -1
            for j in range(high - 1):
                e = next((c + s * d for d in range(4, -6, -1) if (r + j, c + s * d) in im), None)
                if e is not None: put[r + j, e] = K if j < high - 2 or shut else hx(light[1]); (None if j < high - 2 or shut else shine.add((r + j, e)))
        for q, v in put.items():
            if q in im: im[q] = v
        shine &= set(im)
    return im, shine | {k for k, q in im.items() if told(q) in fire}


# ---- the five -----------------------------------------------------------------------------------------------------------------------------

# Of a sheet with two arms under it: where its elbows are and where its hands would be.
ARMS = dict(out=((8.0, 4.2, 11.4), (8.8, 7.2, 11.0)), ready0=((9.4, 2.8, 14.0), (11.4, 5.0, 16.6)), ready=((9.8, 1.2, 16.4), (11.4, 2.6, 22.4)), strike0=((8.8, 6.0, 13.2), (8.4, 11.2, 14.0)), strike1=((7.0, 8.4, 10.8), (5.0, 13.8, 9.2)), strike2=((6.0, 8.6, 9.4), (3.2, 12.8, 7.2)), hurt=((9.0, -1.4, 13.6), (12.6, -2.6, 16.0)), shy=((6.6, 5.4, 11.4), (2.6, 8.2, 13.6)))


def sheet(way="front", pose=None, arms="out"):
    """1. The sheet: an old one, and nobody under it."""
    o = One(way, (0, 1.6, 16.6), pose=pose or Pose(lift=3.0), size=.90, nod=-10); s, b = o.s, o.body; v = o.wave(0, .5); e, h_ = ARMS[arms]; hangs = dict(ready=5.0, ready0=4.4, hurt=3.6).get(arms, 5.4)
    s.group(b, 2.6); s.turned((0, 0, 0), [(1.6, 9.0), (4.0, 8.6), (8.0, 7.6), (12.0, 6.8), (16.0, 5.0)], "linen", tone=-.1, tex=pleat(8, 1.1, 15, 2, .5)); torn(s, 9.2, 1.6, "linen", 9, 10, 2.0, (2.0, 1.5)); s.egg((0, -.2, 17.2), (7.2, 6.8, 7.0), "linen", tone=.1, k=2.6)
    for k in (-1, 1): x, y, z = k * h_[0], h_[1], h_[2] + v * k; s.group(b, 1.6); s.bent((k * 4.6, 1.0, 12.4, 2.6), (k * e[0], e[1], e[2] + v * k, 2.6), (x, y, z, 2.1), "linen", tone=.1); s.bent((x, y - .2, z - .6, 1.9), (x + k * .2, y - .2, z - 3.4, 1.5), (x, y - .6, z - .6 - hangs, .5), "linen", tone=-.3)
    strips(o, 7.6, 2.0, "linen", 6, 28, (2.4, 1.0), 1.5, -.3); holes(o, 2.2, 6.4, 2.2, 3, 4); return o, dict(linen=LINEN, dark=SOCKET)


# Of the sleepwalker: his right elbow and hand, which has the candle, and his left.
CANDLE = dict(out=((8.4, 2.6, 10.4), (7.4, 7.4, 11.4), (-8.0, 2.0, 9.6), (-7.6, 5.4, 7.4)), ready0=((10.0, .8, 12.2), (11.6, 3.0, 15.6), (-7.8, 3.4, 10.6), (-7.0, 7.4, 11.0)), ready=((10.4, -1.0, 15.0), (11.8, .2, 20.4), (-7.6, 4.0, 11.6), (-6.4, 8.6, 13.0)), strike0=((9.4, 5.0, 13.0), (8.0, 11.0, 14.6), (-9.0, 1.0, 10.6), (-10.0, 2.0, 11.6)),
    strike1=((7.0, 7.6, 10.8), (4.4, 13.4, 9.4), (-9.4, -.6, 11.0), (-11.0, -1.4, 12.6)), strike2=((6.0, 7.6, 10.0), (2.2, 11.8, 8.6), (-9.2, .4, 10.4), (-10.2, 1.0, 10.6)), hurt=((10.0, -1.0, 12.6), (12.6, .4, 15.4), (-9.6, -1.4, 12.4), (-12.4, -1.6, 15.0)))


def sleeper(way="front", pose=None, arms="out"):
    """2. The sleepwalker: in his nightshirt and his cap, with a candle; he is still looking for the door."""
    o = One(way, (0, 2.2, 17.6), pose=pose or Pose(lift=5.0), size=.90, nod=-12); s, b, h = o.s, o.body, o.head; trail(o, R=(6.6, 7.0, 6.8, 6.2, 4.2), z=5.0); v = o.wave(.1, .5); re, r, le, l = CANDLE[arms]
    s.group(b, .5); s.ring((0, .2, 13.8), 4.9, 1.1, "mist", tone=.9); s.group(b, 1.6); o.sleeve(1, (4.6, .2, 12.8, 2.7), (*re, 2.8), (*r, 2.5), "mist", tone=.1, tex=cuff(.88, 1.0)); o.sleeve(-1, (-4.6, .2, 12.8, 2.7), (*le, 2.8), (*l, 2.4), "mist", tone=.1, tex=cuff(.88, 1.0)); q, p = np.array(r) + (-.2, 2.2, .4), np.array(l) + (.1, 1.4, -1.6)
    s.group(b, .5); s.at(o.wrist(1)).egg(tuple(q), (1.8, 1.7, 1.7), "mist", tone=1.0); s.at(o.wrist(-1)).egg(tuple(p), (1.7, 1.6, 1.7), "mist", tone=.6); f = o.grip(1); x, y, z = q + (0, .8, 1.4); big = 1.5 if arms in ("ready", "strike0") else 1.0
    s.group(f, .2); s.disc((x, y, z), 2.5, .7, "brass", tone=.5); s.limb((x, y, z + .6, 1.05), (x, y, z + 3.8, 1.0), "wax", tone=.3); s.group(f, .5); s.egg((x, y, z + 5.8), (1.4 * big, 1.3 * big, 1.7 * big), "fire", tone=.6); s.bent((x, y, z + 6.4, 1.2 * big), (x + v * .6, y, z + 6.4 + 1.8 * big, .9 * big), (x + .4 + v, y - .2, z + 6.4 + 3.8 * big, .25), "fire")
    s.group(h, 1.4); s.egg((0, 0, 0), (6.6, 6.2, 6.0), "mist", tone=.3); s.egg((0, 6.2, -1.4), (1.5, 1.3, 1.2), "mist", tone=.9, k=.6)
    s.group(h, 1.4); s.egg((0, -.6, 3.0), (7.0, 6.6, 4.8), "cap", tone=.1); s.bent((0, -1.4, 5.6, 4.0), (-4.2, -2.2, 8.8, 2.7), (-8.4, -.6, 5.2 + v, 1.3), "cap", tone=.1); s.group(h, .4); s.ring((0, -.2, 2.2), 6.9, 1.35, "band", tone=.4, pitch=-8); s.group(h, .3); s.egg((-9.0, 0.0, 3.2 + v), (1.9, 1.8, 1.9), "band", tone=.6)
    holes(o, 2.2, 6.0, .2, 2, 3); return o, dict(mist=GREEN, cap=BLUE, band=ramp("5c7086 8098a8 a8bcc4 cadadc e6f0ec f6fcf6 ffffff"), brass=BRASS, wax=WAX, fire=FIRE, dark=SOCKET)


# Of the grey lady: her elbows and her hands.
FOLDED = dict(out=((7.2, 2.8, 12.4), (3.0, 7.6, 12.6)), ready0=((8.4, 2.6, 13.0), (7.0, 7.0, 14.8)), ready=((9.2, 1.0, 15.6), (10.2, 3.2, 20.6)), strike0=((9.6, 1.6, 15.0), (12.0, 4.0, 17.4)), strike1=((9.8, 2.0, 13.0), (13.4, 4.4, 12.4)), strike2=((9.0, 2.4, 12.4), (10.0, 6.0, 11.0)), hurt=((8.8, -1.0, 14.6), (12.2, -1.6, 17.4)))


def lady(way="front", pose=None, arms="out", wail=0):
    """3. The grey lady: a veil, and something she holds to her that is not there any more. wail: how far open her mouth is, in pixels."""
    o = One(way, (0, 1.8, 19.4), pose=pose or Pose(lift=3.6), size=.90, nod=-10); s, b, h = o.s, o.body, o.head; v = o.wave(0, .6); e, a_ = FOLDED[arms]; far = 1.0 if wail else 0.0; o.mouth_ = wail
    s.group(b, 2.4); s.turned((0, 0, 0), [(1.0, 9.0), (4.0, 7.8), (9.0, 5.8), (12.0, 5.0), (15.6, 4.8), (17.6, 3.0)], "gown", tone=-.1, tex=rags(9, 1.1, 15)); torn(s, 9.0, 1.0, "gown", 10, 8, 1.8, (2.0, 1.6)); strips(o, 7.6, 1.6, "gown", 7, 24, (2.0, 1.0))
    s.group(b, .4); s.ring((0, 0, 11.4), 5.1, .9, "veil", tone=.7)
    for k in (-1, 1): s.group(b, 1.4); o.sleeve(k, (k * 4.2, .2, 15.2, 2.1), (k * e[0], e[1], e[2], 2.2), (k * a_[0], a_[1], a_[2], 1.8), "gown", tone=.3, tex=cuff(.9, .9)); s.group(b, .4); u = np.array((k * a_[0], a_[1], a_[2])) - np.array((k * e[0], e[1], e[2])); u /= np.linalg.norm(u); s.at(o.wrist(k)).egg(tuple(np.array((k * a_[0], a_[1], a_[2])) + u * 1.7), (1.6, 1.5, 1.5), "pale", tone=.6)
    s.group(h, 1.2); s.egg((0, 0, 0), (6.0, 5.8, 5.8), "pale", tone=.0); s.group(h, 1.4); s.egg((0, -.8, .8), (7.2, 6.8, 6.8), "veil", tone=.0, tex=seams(7.0, .8)); s.egg((0, 7.0, -1.8), (4.9, 6.0, 5.4), "veil", op=CUT, k=.6)
    s.at(o.neck); [s.bent((k * 5.6, -1.0, -1.0, 2.2), (k * (7.2 + 2.0 * far), -1.2 - far, -7.0 + 1.5 * far, 2.4), (k * (7.6 + 4.6 * far) + v, -1.6 - 2 * far, -13.0 + 4.0 * far, .6), "veil", tone=.0) for k in (-1, 1)]; s.bent((0, -5.0, 0, 3.4), (0, -7.6 - far, -7.0, 4.4), (v, -8.4 - 3 * far, -15.0 + 3 * far, 1.2), "veil", tone=-.1)
    s.group(h, .3); [s.egg((6.6 * math.sin(a), 1.0 + 5.6 * math.cos(a), 3.8 + .5 * math.cos(a)), (1.25, 1.2, 1.2), "rose", tone=.3 if n % 2 else -.2) for n, a in enumerate(np.linspace(-1.9, 1.9, 8))]
    holes(o, 1.9, 5.6, .2, 2, 3, PALE); return o, dict(gown=VIOLET, veil=ramp("50507c 7070a0 989cc4 bec4de dce2ee f0f4f8 ffffff"), pale=ramp("605c8c 827eaa aaa8ca cecce2 e8e6f0 f6f6fa ffffff"), rose=ramp("3a3468 564c8c 7a6cb2 a492d2 ccbcea e8dcf8 ffffff"), dark=SOCKET)


# Of the gravedigger: his right elbow and hand, his left elbow and hand, and of his spade the handle and where its blade begins, and ends.
SPADE = dict(hold=((9.6, 1.0, 10.6), (10.0, 3.6, 12.2), (-9.0, 1.6, 9.4), (-8.6, 4.8, 6.6), (10.8, 6.8, 22.0), (10.8, 6.8, 3.2), (10.8, 6.8, -3.4)), ready0=((10.2, .4, 12.4), (11.0, 3.4, 16.0), (-7.4, 5.0, 11.4), (-.6, 9.4, 12.4), (-3.4, 11.4, 9.0), (14.6, 2.4, 20.4), (19.8, -.2, 23.6)), ready=((10.2, -1.4, 15.4), (9.6, .2, 20.6), (-6.8, 5.6, 13.0), (1.0, 7.8, 16.6), (-5.0, 11.0, 13.6), (11.6, -3.4, 24.6), (16.4, -7.4, 27.6)), strike0=((9.4, 4.0, 14.4), (7.4, 8.8, 17.4), (-7.6, 5.4, 12.0), (-1.2, 9.6, 12.6), (-5.6, 7.8, 9.6), (8.4, 15.6, 20.0), (12.6, 18.6, 23.4)),
    strike1=((8.2, 7.4, 10.4), (4.6, 12.6, 9.0), (-8.4, 5.2, 10.4), (-3.4, 9.6, 11.0), (-6.4, 6.6, 13.4), (6.0, 19.6, 3.4), (8.4, 24.0, -.6)), strike2=((8.0, 7.0, 9.8), (4.0, 11.6, 8.2), (-8.4, 4.8, 10.0), (-4.0, 9.0, 10.4), (-6.8, 6.4, 12.8), (5.0, 18.0, 2.4), (7.4, 22.2, -2.0)), hurt=((10.4, -1.2, 12.6), (12.6, .6, 15.6), (-9.8, -1.4, 12.4), (-12.4, -1.4, 15.0), (14.0, 3.2, 26.0), (13.4, 3.6, 7.0), (13.2, 3.8, .6)),
    dig=((8.6, 6.4, 11.6), (3.4, 11.8, 11.2), (-8.2, 6.0, 12.6), (-1.6, 11.2, 15.6), (.0, 12.6, 20.6), (1.6, 15.4, 2.0), (2.0, 16.4, -4.8)), toss=((9.6, 3.0, 13.6), (8.6, 7.4, 18.0), (-7.6, 5.4, 11.8), (.4, 9.6, 12.2), (-4.0, 10.6, 8.6), (13.0, 6.4, 23.4), (17.4, 4.2, 27.0)))


def digger(way="front", pose=None, arms="hold"):
    """4. The gravedigger: nobody was left to dig for him, so he goes on. His spade is at his side."""
    o = One(way, (0, 2.6, 17.4), pose=pose or Pose(lift=5.0), size=.90, nod=-12); s, b, h = o.s, o.body, o.head; trail(o, R=(7.2, 7.8, 7.6, 6.8, 4.6), z=5.0, tone=-.2); s.group(b, .3); [s.egg((0, 7.0 * .98, z), (.8, .6, .8), "brass", tone=.9) for z in (8.6, 11.2)]; re, r, le, l, top, neck, tip = (np.array(q, float) for q in SPADE[arms])
    s.group(b, 1.6); o.sleeve(1, (5.0, .2, 13.0, 2.9), (*re, 3.0), (*r, 2.5), "mist", tone=.1, tex=cuff(.88, 1.0)); o.sleeve(-1, (-5.0, .2, 13.0, 2.9), (*le, 3.0), (*l, 2.5), "mist", tone=.1, tex=cuff(.88, 1.0)); s.group(b, .5)
    for k, e, a_ in ((1, re, r), (-1, le, l)): u = (a_ - e) / np.linalg.norm(a_ - e); s.at(o.wrist(k)).egg(tuple(a_ + u * 1.9), (2.0, 1.8, 1.9), "mist", tone=.9)
    f = o.grip(1); d = (tip - top) / np.linalg.norm(tip - top); side = np.cross(d, (0, 1.0, 0)); side = side / max(1e-6, np.linalg.norm(side)); mid = (neck + tip) / 2; s.group(f, .3); s.limb((*top, .8), (*neck, .8), "wood", tone=.5); s.group(f, .3); s.limb((*(top - side * 1.9), .85), (*(top + side * 1.9), .85), "wood", tone=.7)
    s.group(f, .4); [s.limb((*(neck + side * v + d * .6), .8), (*(tip + side * v * .7), .7), "iron", tone=.25) for v in (-2.2, -1.1, 0, 1.1, 2.2)]; s.limb((*(neck - d * .8 + (0, .5, 0)), .9), (*(mid + (0, .6, 0)), .5), "iron", tone=.8)
    s.group(h, 1.4); s.egg((0, 0, 0), (6.8, 6.4, 6.0), "mist", tone=.2); s.egg((0, 6.8, -1.4), (1.9, 1.7, 1.5), "mist", tone=.9, k=.6); s.group(o.neck, .9); [s.bent((x, 5.2, -2.8, 1.7), (x * 1.1, 7.0, -5.6, 1.8), (x * .8, 6.8, z, .5), "beard", tone=.3 - .05 * abs(x)) for x, z in ((-4.2, -7.4), (-1.8, -9.6), (.8, -10.0), (3.4, -8.2))]
    s.group(h, .8); s.disc((0, -.4, 3.0), 9.6, .85, "hat", hang=-.8, pitch=-8, tone=.1); s.turned((0, -.8, 3.2), [(0, 6.2), (3.0, 5.9), (5.6, 5.2), (6.4, 3.8)], "hat", tone=.1); s.group(h, .3); s.ring((0, -.8, 4.4), 6.1, .7, "brass", tone=.0)
    holes(o, 2.3, 6.2, .4, 2, 3, WARM); return o, dict(mist=GREEN, beard=ramp("5a7c8a 7ea0aa a6c4c6 cce0da e8f4ea f8fff6 ffffff"), hat=ramp("1f3346 2e4a5e 42667a 5f8894 84aab0 b0ccc8 dceade"), brass=BRASS, wood=ramp("2c3e4c 446070 64868e 8aaaa8 b0cabe d4e4d4 f4f8ea"), iron=ramp("243c58 345676 4e7c98 76a4b6 a8ccd0 d6ece4 ffffff"), dark=SOCKET)


# Of the little one: elbows and hands.
SMALL = dict(out=((6.2, 3.0, 7.6), (7.0, 5.0, 8.6)), ready0=((6.6, 1.6, 8.0), (8.0, 2.2, 10.4)), ready=((6.8, .6, 10.0), (8.2, 1.0, 14.0)), strike0=((6.4, 4.6, 8.8), (6.2, 8.2, 9.8)), strike1=((5.4, 6.0, 8.0), (4.0, 10.6, 8.0)), strike2=((5.4, 5.4, 7.6), (4.4, 9.0, 7.2)), hurt=((6.8, -1.0, 9.0), (9.2, -1.4, 11.6)), shy=((5.4, 4.0, 8.0), (2.2, 6.6, 9.4)))


def little(way="front", pose=None, arms="out"):
    """5. The little one: a pillowcase, a wreath of daisies, and nobody to play with."""
    o = One(way, (0, 1.4, 11.6), pose=pose or Pose(lift=3.4), size=.86, nod=-12); s, b, h = o.s, o.body, o.head; v = o.wave(0, .5); e, a_ = SMALL[arms]
    s.group(b, 2.4); s.turned((0, 0, 0), [(1.0, 6.8), (3.4, 6.4), (7.0, 5.4), (10.6, 4.0)], "linen", tone=-.1, tex=pleat(7, 1.0, 11, 1, .9)); torn(s, 6.9, 1.0, "linen", 8, 12, 1.7, (1.4, 1.0)); s.egg((0, 0, 11.8), (7.0, 6.6, 6.4), "linen", tone=.1, k=2.2)
    for k in (-1, 1): s.group(b, 1.2); s.bent((k * 3.8, .6, 8.0, 2.0), (k * e[0], e[1], e[2] + v * k, 1.9), (k * a_[0], a_[1], a_[2] + v * k, 1.3), "linen", tone=.2)
    for n, a in enumerate(np.linspace(0, pi2, 11)[:-1]):
        q = (6.7 * math.sin(a), -.2 + 6.0 * math.cos(a), 3.6 + .6 * math.cos(a)); s.group(h, .15); s.egg(q, (1.6, 1.5, 1.3), "petal" if n % 2 else "leaf", tone=.5 if n % 2 else .0)
        if n % 2: s.group(h, .05); s.egg((q[0] * 1.08, q[1] * 1.1 + .2, q[2] + .5), (.75, .75, .75), "heart", tone=.9)
    holes(o, 2.1, 6.2, .6, 2, 3); return o, dict(linen=LINEN, petal=ramp("7a708a a49aac ccc4cc e8e4e2 f8f6f0 ffffff ffffff"), leaf=ramp("1f3a30 2d5434 437538 639644 8cb656 bcd480 e6eeb8"), heart=ramp("8a5228 bd7d2c e6ad3c fcc84a ffdc6c fff098 fffcd8"), dark=SOCKET)


ALL = dict(sheet=sheet, sleeper=sleeper, lady=lady, digger=digger, little=little)
LIFTS = dict(sheet=3.0, sleeper=5.0, lady=3.6, digger=5.0, little=3.4)


def poses(name, seen):
    """All that one of them is seen doing, from six sides. seen: how a side up the screen is looked at (poses_more.py)."""
    make, lift = ALL[name], LIFTS[name]; P = lambda **k: Pose(**{**dict(lift=lift), **k}); out = {}; rest = "hold" if name == "digger" else "out"
    for w in "SEWNUV":
        draw = lambda pose, arms=rest, **k: seen(w, lambda way: finish(*make(way, pose, arms=arms, **k)))
        # (Whoever sleeps has his eyes shut for as long as nobody has woken him: he hovers so, and goes after somebody with them open.)
        for k in range(3): out[w, "Fly%d" % k] = draw(P(beat=k / 3, eyes="shut" if name == "sleeper" else None))
        for k in range(4): out[w, "Walk%d" % k] = draw(P(lean=12, beat=k / 4, nod=-3), *(("strike0",) if name == "sheet" else ()))
        out[w, "Stand"] = draw(P())
        for n, lean in (("Ready0", -4), ("Ready", -9), ("Strike0", 4), ("Strike1", 15), ("Strike2", 13), ("Hurt", -13)):
            how = {}
            if name == "lady": how = dict(wail=dict(Ready=2, Strike0=3, Strike1=4, Strike2=3).get(n, 0)); lean = dict(Ready=-12, Strike0=-4, Strike1=10, Strike2=8).get(n, lean)
            out[w, n] = draw(P(lean=lean), n.lower(), **how)
        if name == "digger": out[w, "Other0"], out[w, "Other1"] = draw(P(lean=12, lift=3.4), "dig"), draw(P(lean=-6), "toss")
        if name in ("little", "sheet"): out[w, "Laugh0"], out[w, "Laugh1"] = draw(P(lean=6, nod=6), "shy"), draw(P(lean=-2, lift=lift + 1.6, nod=-4), "shy")
    return out


# What a gravedigger has dug: a hand of bone that comes up through the ground.
BONE, EARTH = ramp("54405a 7c6470 a88e88 ceb8a2 e8d8bc f6ecd4 fffaea"), ramp("261f2c 3a303c 50424e 685658 826c68 a08a7e c0aa98")


def hand(k):
    """One of four pictures of it: the ground lifts; the tips of its fingers; all of it, open; and shut on what it was after."""
    o = One("front", (0, 0, 8.0), size=1.0); s, b = o.s, o.body; up = (-5.6, -1.0, 3.4, 2.6)[k]; s.group(b, .8)
    for i in range(9): a = i * 2.399; r = (2.2, 3.4, 4.4, 4.6)[k] * math.sqrt((i + .5) / 9) * 1.25; s.egg((r * math.sin(a), r * .75 * math.cos(a), .3), (1.5 + .5 * (i % 3), 1.4, .9 + .5 * ((i * 2) % 3)), "earth", tone=.15 * (i % 3 - 1))
    if k:
        s.group(b, .5); s.limb((-.9, 0, up - 6.0, 1.2), (-.8, 0, up + 2.4, 1.0), "bone", tone=.0); s.limb((1.1, .2, up - 6.0, 1.1), (.8, 0, up + 2.4, .9), "bone", tone=.2); s.group(b, .5); s.egg((0, .1, up + 4.4), (2.9, 1.5, 2.2), "bone", tone=-.1)
        for x, out, tall in ((-2.5, -2.0, 4.6), (-.85, -.6, 6.0), (.95, .7, 6.0), (2.6, 2.1, 4.8)):
            q = (x, .2, up + 6.0); m, e = ((x + out * .45, .4, up + 6.0 + tall * .55), (x + out, .6, up + 6.0 + tall)) if k < 3 else ((x + out * .3, 2.0, up + 6.0 + tall * .45), (x * .8, 4.0, up + 5.2 + tall * .25)); s.group(b, .12); s.limb((*q, .78), (*m, .68), "bone", tone=.5); s.limb((*m, .72), (*e, .4), "bone", tone=.8)
        q, m, e = (-2.5, .4, up + 4.0), (-4.7, .9, up + 4.8), (-5.9, 1.2, up + 6.6) if k < 3 else (-2.8, 3.6, up + 5.4); s.group(b, .12); s.limb((*q, .8), (*m, .7), "bone", tone=.4); s.limb((*m, .7), (*e, .4), "bone", tone=.6)
    return o.draw(dict(bone=BONE, earth=EARTH)), set()


def hands(): return {("S", "Down%d" % k): hand(k) for k in range(4)}


if __name__ == "__main__":
    from PIL import Image
    who = sys.argv[2:] or list(ALL); z = 6; cells = [[finish(*ALL[n](w))[0] for w in ("front", "side", "west", "back")] for n in who]; W, H = 40, 50; im = Image.new("RGB", (4 * W, len(cells) * H), (96, 94, 122))
    for j, row in enumerate(cells):
        for i, pic in enumerate(row): [im.putpixel((i * W + W // 2 + c, j * H + H - 9 + r), tuple(int(v) for v in q)) for (r, c), q in pic.items() if 0 <= W // 2 + c < W and 0 <= H - 9 + r < H]
    im.resize((im.width * z, im.height * z), Image.NEAREST).save(sys.argv[1]); print(sys.argv[1], im.size)
