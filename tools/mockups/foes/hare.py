# The hare of the old tales, with antlers and small wings (the owner chose it on 31 December 2026 and 1 January 2027: change it only at his word). living.py is the kit; poses_more.py says what it does.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math
import numpy as np
from living import *


RUSS = ramp("381a26 64302c 944c34 c07046 e09c62 f6c890 fff0d2"); PALE = ramp("86606a b08a84 dcb8a0 f4dcc0 fff0dc fffaf0 ffffff"); EARH = ramp("6a2844 9c4058 cc6470 f0928c ffbca6 ffe0cc fff6ec"); ANTLER = ramp("54404c 80666a b4988a dcc6ac f4e6cc fffaea ffffff"); WINGT = ramp("123040 1c4e5c 2a7880 48a8a2 7cd0ba b8ecd2 f0fcf2")
K = '#24101c'


def hare(way=0, leap=0.0, step=0.0, v=1):
    """The hare of the old tales as hares sit: head high, back sloping down to round haunches. One skin from its nose to its toes; ears up, antlers beside them, and small wings."""
    s = new(); L_ = leap; f = Frame((0, 0, 7.0 * L_), turn(pitch=-4 * L_), big=.94); s.part = 'body'; s.marks = []; back = way == 180; side = way in (90, -90); nk = {90: -1, -90: 1}.get(way, 0); Z = .7
    # one skin: haunches, back, chest, neck and head
    s.group(f, 1.8); s.egg((0, -4.2, 4.5), (3.9, 4.3, 4.2), 'fur'); s.egg((0, -.2, 6.4), (3.5, 3.7, 3.8), 'fur'); s.egg((0, 2.6, 7.2), (2.8, 2.5, 4.0), 'fur'); s.egg((0, 3.9, 13.0 - Z), (4.4, 4.2, 3.8), 'fur', tone=.2); s.egg((0, 6.9, 11.7 - Z), (2.9, 2.5, 2.2), 'fur', tone=.25)
    # the legs grow out of it: a thigh that goes over into a long foot, and straight forelegs
    for k in (-1, 1):
        s.group(f, 1.5); s.egg((k * 2.9, -3.2 - 1.4 * L_, 3.8), (2.2, 3.3, 3.4), 'fur', tone=.1); s.limb((k * 3.2, -3.8 - 3.0 * L_, 1.5, 1.4), (k * 3.4, .9 - 8.0 * L_, 1.05 - .4 * L_, 1.15), 'fur', tone=.3)
        s.group(f, 1.2); s.limb((k * 1.7, 2.6, 6.0, 1.6), (k * 1.8, 3.6 + 2.4 * L_ + .8 * step * k, 2.0 + 1.6 * L_, 1.15), 'fur', tone=.05); s.limb((k * 1.8, 3.6 + 2.4 * L_ + .8 * step * k, 1.4 + 1.8 * L_, 1.15), (k * 1.8, 4.9 + 4.0 * L_ + .8 * step * k, 1.0 + 1.6 * L_, 1.05), 'fur', tone=.3)
    s.group(f, .5); s.egg((0, -8.8, 5.4), (2.3, 2.1, 2.2), 'pale', tone=.3)
    # ears: long, and from the side laid back; antlers outside them, from the side before them
    for k in (-1, 1):
        far = side and k != nk; d = -.5 if far else 0; o = 1.6 if far else 0; e = -1.0 if far else 0
        A, B, C = ((k * 1.4, 2.8 + e, 15.2), (k * 1.6, .2 + e, 19.0), (k * 1.7, -3.0 + e, 22.6)) if side else ((k * 1.9, 2.8, 15.4), (k * 2.7, 1.4, 19.8), (k * 3.0, -.6, 24.0))
        H = [(k * 1.9, 5.2 + o, 15.4), (k * 2.1, 6.0 + o, 18.4), (k * 2.0, 4.6 + o, 22.6), (k * 2.1, 6.0 + o, 18.0), (k * 2.1, 9.0 + o, 20.4)] if side else [(k * 3.9, 4.2, 15.6), (k * 6.4, 4.0, 17.4), (k * 6.4, 3.6, 21.6), (k * 6.0, 4.2, 17.2), (k * 9.2, 4.2, 19.6)]
        A, B, C = (tuple(np.array(P) - (0, 0, Z)) for P in (A, B, C)); H = [tuple(np.array(P) - (0, 0, Z)) for P in H]
        s.group(f, 1.0); s.bent((*A, 1.6), (*B, 1.95), (*C, .5), 'fur', tone=.15 + d)
        if not far: s.group(f, .15); i = (k * 1.3, .2, .2) if side else (0, 1.5, .4); s.bent(*[(*(np.array(P) + i), r) for P, r in ((np.array(A) * .7 + np.array(B) * .3, .75), (B, 1.15), (np.array(C) * .75 + np.array(B) * .25, .3))], 'ear', tone=.2 + d)
        s.group(f, .2); s.bent((*H[0], 1.1), (*H[1], 1.0), (*H[2], .55), 'horn', tone=.7 + d); s.group(f, .15); s.limb((*H[3], .9), (*H[4], .5), 'horn', tone=.7 + d)
    # wings: half open from the front and from behind, folded along its flank from the side
    for k in (-1, 1):
        far = side and k != nk
        if far and not L_: continue
        for i in range(3):
            if side: a, c, t = (k * 2.0, 1.0 - .5 * i, 9.6 - .5 * i), (k * 2.8, -2.4 - .1 * i, 12.2 - 1.5 * i + 1.5 * L_), (k * 2.6, (-7.0, -7.6, -6.6)[i] + 1.0 * L_, (15.8, 12.9, 10.3)[i] + 3.5 * L_)
            else: a, c, t = (k * 2.6, .4, 8.2 - .5 * i), (k * 6.2, -.8, 9.6 - 1.3 * i + 2.4 * L_), (k * (10.8 - 1.6 * i + 1.4 * L_), -2.6, 9.6 - 2.4 * i + 4.6 * L_)
            s.group(f, .1); s.bent((*a, 1.2), (*c, 1.75 - .1 * i), (*t, .4), 'wing', tone=.35 - .6 * i - (.7 if far else 0))
    def coat(p, n, tone, w):
        c = f.back(p); x, y, z = c[:, 0], c[:, 1], c[:, 2]; return [((y > 5.9) & (z < 12.0 - Z) & (z > 8.8 - Z), 'pale', .2), ((z < 9.0) & (z > 2.4) & (np.abs(x) < 1.6) & (y > 2.2) & (y < 5.4), 'pale', -.1), ((z > (20.9 if side else 22.0) - Z), None, -1.6)]
    E_ = ["k.....k", "kkk.kkk", "Yyk.kYy", "oO...Oo", "...n...", "..wkw.."]
    if v == 2: E_ = ["kk...kk", "Yyk.kYy", "oO...Oo", "...n...", "..wkw.."]
    R_ = ["k....", ".kk..", ".Yyk.", ".oOk.", ".....", "....n", "....w"]; Lf = ["....k", "..kk.", ".kYy.", ".kOo.", ".....", "n....", "w...."]
    s.marks.append(Drawn(f, (0, 7.6, 13.4 - Z), E_, R_, Lf, None, at=((3, 3) if v == 1 else (2, 3)), rat=(2, 4), lat=(2, 0), tones=dict(k='#34161e', Y='#fff0a0', y='#ffc848', o='#ffb040', O='#e8842a', n='#e07a80', w='#ffffff'), shines='YyoO', out='w'))
    return s, dict(fur=RUSS, pale=PALE, ear=EARH, horn=ANTLER, wing=WINGT), dict(fur=dict(soft=4, gloss=.4, paint=coat, also=('pale',)), wing=dict(gloss=.25), horn=dict(gloss=.8))
