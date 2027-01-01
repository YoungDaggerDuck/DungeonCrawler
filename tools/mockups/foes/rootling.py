# The rootling: a turnip, a carrot, a beet (the owner chose it on 31 December 2026, and as it was drawn once more: change it only at his word). living.py is its kit; poses_more.py says what it does.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math
import numpy as np
from living import *

TOPS = ramp("14382e 1f5632 317c38 4ea242 7cc84c b2e468 ecfab4"); WHITER = ramp("6a5070 9a7e94 c8b0b4 e8d8d0 faf2e6 ffffff ffffff"); VIOL = ramp("40164e 6e2872 a04492 cc68a8 ec98c0 fcc8d4 fff0f0"); CARR = ramp("6a2016 a03c18 d45e1e f48a30 fcb454 ffd890 fff2cc"); BEETR = ramp("300a2a 581640 862450 b03c62 d0607a ec94a0 fcd0d0"); MOUTH = ramp("2a0e1c 3a1424 501c2c 702a38 943e48 b85a5c d88078")


def frond(s, f, a, long, wide, up, bow=2.6, of='leaf', tone=0.0, stalk='stalk'):
    """A leaf that stands up out of the crown and bows out at its tip, folded along its rib."""
    d = np.array((math.sin(a), math.cos(a) * .9, 0)); s.group(f, .3); s.limb((0, 0, 0, .8), (*(d * long * .28 + (0, 0, up * .40)), .65), stalk, tone=.8)
    steep = math.degrees(math.atan2(up * .66, long * .72)); m = Frame(d * long * .60 + (0, 0, up * .70), turn(yaw=math.degrees(a)) @ turn(pitch=-steep), within=f); L_ = math.hypot(long * .72, up * .66)
    for k in (-1, 1): h = Frame((k * wide * .46, 0, 0), turn(roll=-26 * k), within=m); s.group(h, .5); s.egg((0, 0, 0), (wide * .60, L_ * .50, .62), of, tone=tone); s.egg((-k * wide * .2, L_ * .36, -.3), (wide * .36, L_ * .30, .52), of, tone=tone, k=.8)
    s.group(m, .1); s.limb((0, -L_ * .5, .15, .42), (0, L_ * .5, -.5, .26), of, tone=tone + 1.3)


def rootling(way=0, kind='turnip', mood='stands', step=0.0, lean=0.0):
    s = new(); f = Frame((0, 0, 0), turn(yaw=half(way), pitch=lean)); s.part = 'body'; s.marks = []; still = mood == 'still'; bawl = mood == 'bawls'; long_ = kind == 'carrot'; w, h_ = dict(turnip=(5.5, 5.2), carrot=(4.4, 6.8), beet=(5.2, 5.0))[kind]
    mid = -1.6 if still else 3.4 + h_; root, top = dict(turnip=(WHITER, VIOL), carrot=(CARR, CARR), beet=(BEETR, BEETR))[kind]; stalk = dict(turnip=TOPS, carrot=TOPS, beet=ramp("4a0e2c 7a1a3c a83050 d4506a f08088 fcb4ac ffe4dc"))[kind]
    if not still:
        for k in (-1, 1): go = 2.0 * step * k; s.group(f, .6); s.bent((k * 2.0, 0, mid - h_ + 1.6, 1.9), (k * 2.8, .5 + .6 * go, 2.2, 1.5), (k * 3.1, 1.4 + go, .8 + max(0, go * .8), 1.15), 'root', tone=-.1); s.group(f, .2); s.egg((k * 3.2, 2.3 + go, .8 + max(0, go * .8)), (1.5, 1.8, .95), 'root', tone=.2)
    if long_: s.group(f, .8); s.turned((0, 0, mid - h_), [(0, 1.6), (1.6, 2.8), (6.0, 4.1), (10.4, 4.7), (12.6, 3.9), (13.8, 1.6)], 'root', tone=.05)
    else: s.group(f, .8); s.egg((0, 0, mid), (w, w * .94, h_), 'root', tone=.05); s.egg((0, 0, mid - h_ * .72), (w * .55, w * .52, h_ * .55), 'root', k=1.6)
    if not still:
        for k in (-1, 1):
            up = 5.6 if bawl else -2.4; sw = 1.4 * step * -k if not bawl else 0; s.group(f, .4); s.bent((k * (w - .9), .4, mid + .6, 1.35), (k * (w + 1.6), 1.0 + sw * .5, mid + .8 + .30 * up, 1.1), (k * (w + 2.8), 1.6 + sw, mid + .8 + up, .8), 'root', tone=.15)
            for q in (-1, 1): s.group(f, .1); s.limb((k * (w + 2.8), 1.6 + sw, mid + .8 + up, .6), (k * (w + 2.8) + q * 1.5, 1.8 + sw, mid + .8 + up + (1.5 if bawl else -1.4), .35), 'root', tone=.3)
    # its leaves
    c = Frame((0, 0, mid + (h_ if not long_ else 6.4) - .9), None, within=f); s.group(c, .3); s.egg((0, 0, .2), (2.2, 2.0, 1.0), 'stalk', tone=-.2)
    if long_: spec = ((3.4, 3.2, 1.5, 9.6), (4.4, 6.2, 1.5, 7.6), (1.9, 6.2, 1.5, 7.6), (5.2, 6.6, 1.5, 5.0), (1.05, 6.6, 1.5, 5.0), (0.05, 3.6, 1.5, 6.2))
    else: spec = ((3.14, 2.6, 2.3, 9.4), (4.3, 6.0, 2.3, 7.8), (2.0, 6.0, 2.3, 7.8), (5.15, 7.4, 2.3, 4.6), (1.1, 7.4, 2.3, 4.6), (.02, 3.4, 2.2, 5.0))
    for a, l, wd, u in spec: frond(s, c, a, l, wd, u + (1.4 if bawl else 0), tone=.0)
    looks = dict(root=dict(gloss=1.0, sharp=(.965, .02), soft=7, back=.25), leaf=dict(gloss=.5))
    def skin(p, n, tone, w):
        a = np.arctan2(p[:, 0], p[:, 1]); z = p[:, 2] - mid; out = []
        if kind == 'turnip': out.append((z > .9 + .7 * np.sin(a * 3 + .6) + .4 * np.sin(a * 7), 'top', -.1))
        for zz, a0, a1 in ((-1.6, -.9, .1), (-3.0, .1, .9), (2.6, .35, 1.3), (1.1, -1.5, -.75)) if not long_ else ((4.4, .1, 1.1), (2.4, -1.4, -.55), (-.6, .3, 1.3), (-2.4, -1.0, -.1), (-4.4, .0, .9)): out.append(((np.abs(z - zz) < .5) & (a > a0) & (a < a1) & (p[:, 1] > 0), None, -1.0))
        return out
    looks['root'].update(paint=skin, also=('top',))
    if not still and way != 180:
        ez = mid + (.7 if not long_ else 1.6)
        for k in (-1, 1): s.group(f, .1); s.egg((k * 2.0, w * .94 - (1.35 if not long_ else .95), ez + (.35 if not long_ else -.1)), (1.75 if not long_ else 1.95, 1.3, 1.55 if not long_ else 2.15), 'mouth', tone=-.2)
        s.group(f, .12); s.egg((0, w * .94 - 1.9, ez - 2.6), (1.5 if not bawl else 2.1, 1.5, .8 if not bawl else 2.0), 'mouth', tone=-.4); s.marks.append(Lights3(f, [(k * 1.95, w * .94 - .2, ez) for k in (-1, 1)], tones=None if not long_ else '#fffbe0 #fff0a0 #ffe070 #ffcc50'))
    return s, dict(root=root, top=top, leaf=TOPS, stalk=stalk, mouth=MOUTH), looks
