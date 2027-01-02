# The spiders: the plain one of every cave, the white weaver, the one that runs over water with its air, and the one that is a flower (the owner chose it on 31 December 2026 and 1 January 2027: change it only at his word). living.py is the kit; poses_more.py says what it does.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math
import numpy as np
from living import *
from snapper import leaf_

CAVEB = ramp("22161e 3e2828 644234 8e6246 b88a60 dcb888 f6e2b8"); CAVEM = ramp("54362e 80563c b0825a d8b080 f2d8a8 fcf0cc ffffff"); IVO = ramp("3c3a60 66648e 9694b8 c2c0da e0e0ee f4f4fb ffffff"); COBA = ramp("16245c 21388c 2f58c0 5484e0 88b4f4 bcdafc ecf6ff"); SKAT = ramp("16302c 2a4c3c 4a7050 74966a a2bc8a ccdcb0 f0f6dc"); BUBB = ramp("1c5668 2e8498 54b4c0 8cdcdc c0f2ec ecfefa ffffff"); PETP = ramp("5c1440 962456 cc4478 f0789c fcaab8 ffd4d4 fff4f0"); LEGP = ramp("4a1c3c 7a3054 aa5070 d47e90 f0acb0 fcd4cc fff2ea"); FANGW = ('#e8cfa2', '#fffbea')


class Legs:
    """Long thin legs, drawn by hand: from the hip up to a high knee and down to the ground, two pixels thick above, one below; those on the far side lie behind the body."""
    def __init__(l, f, legs, tones, thick=2, joint=None): l.p = [[f(q) for q in leg] for leg in legs]; l.t = [hx(t) if isinstance(t, str) else tuple(int(v) for v in t) for t in tones]; l.thick, l.joint = thick, joint
    def lay(l, im, shine, T, way):
        body = set(im); todo = sorted(([np.asarray(T(q), float) for q in leg] for leg in l.p), key=lambda q: q[2][1])
        for hip, knee, foot in todo:
            see = lambda p: (S.DEEP * p[1] - p[2], p[0]); near = foot[1] > hip[1] - .5; dark = 0 if knee[0] < hip[0] + 1 else 1
            mid = knee * .45 + foot * .55 + np.array((np.sign(foot[0] - hip[0]) * 1.1, 0, .8)); parts = [(hip, knee, 4 - dark, l.thick), (knee, mid, 3 - dark, l.thick if l.thick > 1 else 1), (mid, foot, 2 - dark, 1)]
            for a, b, t, w in parts:
                for k in line(see(a), see(b)):
                    for d in range(w):
                        q = (k[0] + d, k[1])
                        if q in body and not near: continue
                        if q in body and near and a is hip and k[0] < see(hip)[0] - 1 and False: continue
                        im[q] = l.t[max(0, t - (1 if d else 0))]; shine.pop(q, None)
            if l.joint:
                k = tuple(int(math.floor(v)) for v in see(knee))
                if near or k not in body: im[k] = hx(l.joint); shine.pop(k, None)


def fan_(base=(3.0, 3.4), reach=11.0, knee=9.0, high=4.4, spread=(42, 74, 112, 148), step=0.0, about=2.4, front=0.0, kn=.50, short=.74, air=None, curl=0.0):
    """Where eight legs stand: four to a side, the foremost turned forward, the hindmost back. air: how high those are that are off the ground in a walk; curl: how far they are drawn in, as of one that is dead, or hangs on its thread."""
    out = []
    for side in (-1, 1):
        for i, a in enumerate(spread):
            r = math.radians(a); c, n = math.cos(r), math.sin(r); reach_ = reach * (short if i == 0 else 1.0); sign_ = 1 if (i + (side > 0)) % 2 else -1; go = step * sign_; lifted = max(0, go * .5) if air is None else max(0, air * sign_); up = front if i == 0 else 0
            hip, mid, foot = (side * base[0] * n, about + base[1] * c, high), (side * (base[0] + reach_ * kn) * n, about + (base[1] + reach_ * kn) * c + go * .4, knee + 3.0 * up + .6 * lifted), (side * (base[0] + reach_) * n, about + (base[1] + reach_) * c + go, .3 + lifted + 7.0 * up)
            if curl: q = np.array((side * (base[0] + reach_ * .42) * n, about + (base[1] + reach_ * .36) * c, -1.5)); e = np.array((side * 1.6 * n, about + 2.0 * c, -4.5)); mid = tuple(np.array(mid) * (1 - curl) + q * curl); foot = tuple(np.array(foot) * (1 - curl) + e * curl)
            out.append((hip, mid, foot))
    return out


def fangs_(s, f, y, z, wide=1): s.marks.append(mark(f, (0, y, z), ["a" + "." * wide + "a", "b" + "." * wide + "b"], ["a", "b"], at=(0, (wide + 1) // 2), sat=(0, 0), tones=dict(a=FANGW[0], b=FANGW[1]), on=False))


def small_(s, f, y, z, x=1.0): s.marks.append(mark(f, (0, y, z), ["o..o"] if x > 1.4 else ["o.o"], ["o"], at=(0, 2 if x > 1.4 else 1), sat=(0, 0), tones=dict(o='#e8842a'), shines='o'))


def cave(way=0, step=0.0, rear=0.0, air=None, curl=0.0):
    """Of every cave: broad, brown and hairy."""
    s = new(); f = Frame((0, 0, .6 * rear), turn(yaw=half(way), pitch=-13 * rear)); s.part = 'body'; s.marks = []; M_, Q = np.array((0, -6.2, 8.2)), np.array((7.2, 7.4, 6.8))
    s.group(f, .5); s.egg(tuple(M_), tuple(Q), 'coat', tone=-.1); s.group(f, .5); s.egg((0, .0, 5.0), (3.4, 3.2, 2.8), 'coat', tone=-.5)
    tuft_(s, f, 'coat', [(tuple(M_ + Q * np.array((math.sin(a) * .92, -.1, math.cos(a) * .92))), tuple(M_ + Q * np.array((math.sin(a) * 1.22, -.3, math.cos(a) * 1.20))), 1.0) for a in (-1.7, -1.2, -.72, -.25, .25, .72, 1.2, 1.7)], tone=.1)
    s.group(f, .8); s.egg((0, 3.4, 5.4), (4.9, 4.5, 3.7), 'coat', tone=.15); s.egg((0, 6.4, 4.6), (3.6, 2.2, 2.6), 'coat', tone=.0)
    for hip, kn, ft in fan_(reach=9.6, knee=9.6, step=step, front=rear, base=(3.4, 3.6), air=air, curl=curl): m = np.array(kn) * .4 + np.array(ft) * .6 + (np.sign(ft[0]) * .9, 0, .9); s.group(f, .5); s.limb((*hip, 1.35), (*kn, 1.25), 'leg', tone=.2); s.limb((*kn, 1.3), (*m, 1.05), 'leg', tone=.1); s.limb((*m, 1.0), (*ft, .5), 'leg', tone=-.2)
    def sign(p, n, tone, w):
        q = (f.back(p) - M_) / Q; x, y = np.abs(q[:, 0]), q[:, 1]; top = q[:, 2] > -.1; v = np.mod((y + .62 * x) * 2.3 + .15, 1.0); return [(top & (v < .34) & (x < .62), 'mark', -.2), (top & (x < .10) & (y > -.9), 'mark', -.3)]
    s.group(f, .1); s.egg((0, 7.6, 5.5), (3.0, 1.0, 1.3), 'deep', tone=-.2); s.marks.append(Lights3(f, [(k * 1.9, 8.3, 5.3) for k in (-1, 1)])); small_(s, f, 7.2, 8.3, 1.5); fangs_(s, f, 8.6, 2.9)
    return s, dict(coat=CAVEB, leg=CAVEB, mark=CAVEM, deep=ramp("180e16 20141c 2a1c24 36262e 44323a 5a464c 786464")), dict(coat=dict(paint=sign, also=('mark',), soft=6))


# One that is a flower has the colour of those it sits among: the meadow's sunburst and starbloom, the grove's rose, the nightshade of the woods. (petals, legs, heart)
COATS = dict(rose=(PETP, LEGP, ramp("7a3a1c b8641e e89428 fcc040 ffe070 fff4b0 fffce4")), gold=(ramp("6a3416 9c5a1c cc8a26 eebc38 fcdc64 fff0a0 fffce0"), ramp("4a2a1c 744420 a06c30 c89848 e4c070 f6e0a4 fff6dc"), ramp("2e1816 4c2a1c 6e4026 925c34 b47e48 d0a268 ecc894")),
             white=(ramp("6a6c90 9496b6 bcc0d8 dce0f0 eef2fa fafcff ffffff"), ramp("50506e 74769a 9a9cbc bec0d8 dcdef0 f0f2fa ffffff"), ramp("7a3a1c b8641e e89428 fcc040 ffe070 fff4b0 fffce4")), violet=(ramp("2c1a4e 4a3082 7050b4 9a7cd8 c0a8f0 e0d0fc faf4ff"), ramp("281a42 42306a 645092 8a76b8 b0a0d8 d4c8ee f2ecfc"), ramp("7a3a1c b8641e e89428 fcc040 ffe070 fff4b0 fffce4")))


def petal(way=0, shut=False, step=0.0, rear=0.0, air=None, curl=0.0, coat='rose'):
    """A flower among flowers, until something lands on it."""
    petals_, legs_, heart_ = COATS[coat]
    s = new(); f = Frame((0, 0, 0 if not shut else -.6), turn(yaw=half(way), pitch=-10 * rear)); s.part = 'body'; s.marks = []; c = Frame((0, -3.4, 5.4) if not shut else (0, 0, 1.4), turn(pitch=6), within=f)
    if not shut:
        legs = fan_(base=(2.8, 3.0), reach=8.2, knee=6.4, high=3.6, step=step, front=rear, spread=(36, 66, 112, 150), about=2.0, kn=.56, short=.9, air=air, curl=curl); s.marks.append(Legs(f, legs, [legs_[q] for q in (1, 2, 3, 4, 5)], thick=2))
    n = 6
    for ring, (r, l, wd, tilt, h, tn) in enumerate(((5.8, 5.0, 3.1, 4, .0, -.05), (3.3, 3.9, 2.6, 24, 1.5, .45))):
        for i in range(n):
            a = 2 * math.pi * (i + .5 * ring) / n + .2; d = np.array((math.sin(a), math.cos(a), 0)); m = Frame(d * r + (0, 0, h + r * math.tan(math.radians(tilt)) * .42), turn(yaw=math.degrees(a)) @ turn(pitch=-tilt), within=c); s.group(m, .14); vein = lambda p, nn, al: np.where(np.abs(p[:, 0]) < .42, -.8, 0) + np.where(p[:, 1] > l * .55, .55, 0); s.egg((0, 0, 0), (wd, l, .85), 'petal', tone=tn + .15 * math.cos(a + .7), tex=vein)
    if shut:
        for a, l in ((.75, 10.5), (2.3, 10.0), (4.1, 10.0), (5.5, 10.5)): leaf_(s, f, a, l, 2.4, rise=.4, z=.2)
    s.group(c, .2); s.egg((0, 0, 2.6), (2.3, 2.2, 2.0), 'heart', tone=.1); [(s.group(c, .06), s.egg((1.3 * math.sin(a), 1.2 * math.cos(a), 4.2), (.62, .6, .7), 'heart', tone=1.3)) for a in np.linspace(0, 5.2, 6)]
    if not shut:
        s.group(f, .8); s.egg((0, 4.2, 4.0), (3.9, 3.4, 2.7), 'petal', tone=.1); s.egg((0, 6.4, 3.4), (2.9, 1.8, 2.0), 'petal', tone=.0); s.group(f, .1); s.egg((0, 7.3, 4.0), (2.6, .9, 1.15), 'deep', tone=-.2); s.marks.append(Lights3(f, [(k * 1.65, 7.8, 3.8) for k in (-1, 1)])); fangs_(s, f, 8.0, 1.9)
    return s, dict(petal=petals_, leaf=ramp('143430 1f5038 2f7440 509a48 80c054 b8e070 ecf8b0'), heart=heart_, deep=ramp("2a0c22 36122c 441a38 562648 6c385c 885074 a87494")), dict(petal=dict(contrast=1.05))


ABD = ramp("16302c 28503a 3e7048 62965a 92ba70 c6dc98 f0f6d0"); SPOT = '#f4e8a0'


class Glass:
    """A bubble of air: one sees through it. A thin skin that is bright where the sky lies in it and coloured like oil elsewhere, a crescent of light at its upper left, a softer one across from it, and whatever is in it and behind it. Its pixels are (colour, share): what is not wholly there is mixed with what lies behind."""
    def __init__(b, f, at, r, wob=0.0): b.f, b.at, b.r, b.wob = f, at, r, wob
    def lay(b, im, shine, T, way):
        q = np.asarray(T(b.f(b.at)), float); cy, cx = math.floor(S.DEEP * q[1] - q[2]) + .5, math.floor(q[0] + .5) + (0.0 if way in ('south', 'north') and abs(q[0]) < .4 else .5); R = b.r
        for r in range(int(cy - R - 2), int(cy + R + 3)):
            for c in range(int(cx - R - 2), int(cx + R + 3)):
                dy, dx = (r + .5 - cy) * (1 + .04 * b.wob), (c + .5 - cx) * (1 - .04 * b.wob); d = math.hypot(dx, dy) / R
                if d > 1.0: continue
                a = math.degrees(math.atan2(-dy, dx)) % 360                                       # 0 to the right, 90 up
                near = lambda m, w: max(0.0, 1 - abs((a - m + 180) % 360 - 180) / w)
                film, share = np.array((150, 226, 236.)), .10 + .20 * d * d
                if d > 1 - 1.25 / R:                                                                # the skin
                    film = np.array((120, 196, 220.)); share = .74
                    for m, w, t in ((135, 62, (255, 255, 255)), (315, 48, (255, 226, 246)), (20, 42, (190, 246, 255)), (235, 40, (196, 178, 246))): k = near(m, w); film = film * (1 - k) + np.array(t, float) * k; share = max(share, .74 + .24 * k)
                else:
                    for m, w, t, s_ in ((250, 60, (236, 150, 226), .42), (345, 46, (252, 236, 150), .40), (60, 50, (130, 236, 206), .34)):     # its oil
                        k = near(m, w) * max(0, 1 - abs(d - .80) / .16)
                        if k > .25: film = film * (1 - k) + np.array(t, float) * k; share = max(share, s_ * k + .16)
                    if .62 < d < .82 and near(136, 36) > .12: film, share = np.array((255, 255, 255.)), .96       # the crescent
                    elif .60 < d < .84 and near(318, 26) > .1: film, share = np.array((226, 250, 255.)), .62      # and what comes back of it
                k = (r, c); under = im.get(k)
                if under is None: im[k] = (*[int(v) for v in film], share)
                else: im[k] = tuple(int(film[i] * share + under[i] * (1 - share)) for i in range(3)) + ((under[3] + (1 - under[3]) * share,) if len(under) > 3 else ())
                shine.pop(k, None)


def skater(way=0, step=0.0, rear=0.0, wob=0.0, air=None, curl=0.0, sweep=0, glass=True):
    """It runs over water, and has its breath with it in a bubble."""
    s = new(); f = Frame((0, 0, .5 * rear), turn(yaw=half(way), pitch=-11 * rear)); s.part = 'body'; s.marks = []; B_ = np.array((0, -6.0, 8.8))
    # its hind part, inside the bubble: a green seed with pale spots
    s.group(f, .5); s.egg(tuple(B_ + (0, .4, -.6)), (3.5, 4.2, 3.4), 'abd', tone=.1); s.group(f, .5); s.egg((0, -1.4, 5.0), (2.0, 3.2, 1.8), 'coat', tone=-.2)
    s.group(f, .8); s.egg((0, 3.4, 5.2), (3.7, 4.2, 2.9), 'coat', tone=.1); s.egg((0, 6.2, 4.5), (2.7, 1.9, 2.1), 'coat', tone=.0)
    legs = fan_(base=(2.4, 3.0), reach=15.4, knee=9.4, high=4.8, step=step, front=.5 * rear, spread=tuple(a + sweep * b for a, b in zip((40, 72, 114, 150), (-.5, .9, 1.0, .5))), kn=.44, air=air, curl=curl); L_ = Legs(f, legs, [SKAT[q] for q in (1, 2, 3, 4, 5)], thick=2, joint='#e6f0cc')
    ell = lambda p, n, tone, w: [(np.abs(f.back(p)[:, 0]) < .55, None, 1.0), ((np.abs(np.abs(f.back(p)[:, 0]) - 2.2) < .5) & (f.back(p)[:, 1] < 5.0), None, -1.0)]
    dots = lambda p, n, tone, w: [((np.abs(np.abs(q[:, 0]) - 1.5) < .55) & (np.mod(q[:, 1] * .42 + .3, 1.0) < .42) & (q[:, 2] > .2), None, 1.6) for q in (f.back(p) - B_,)]
    s.group(f, .1); s.egg((0, 7.2, 5.3), (2.5, .9, 1.15), 'deep', tone=-.2)
    if not glass: s.marks += [L_]
    else: s.marks += [Glass(f, tuple(B_), 6.8 if way in (45, -45) else 7.0, wob), L_, Lights3(f, [(k * 1.6, 7.7, 5.1) for k in (-1, 1)])] if way != 180 else [L_, Glass(f, tuple(B_), 6.8 if way in (45, -45) else 7.0, wob)]; fangs_(s, f, 7.9, 3.0)
    return s, dict(coat=SKAT, abd=ABD, deep=ramp("0e1c1a 142420 1c302a 283e34 384e42 50685a 70887a")), dict(coat=dict(paint=ell), abd=dict(paint=dots, gloss=.6))


IVORY = ramp("4a4664 6c6888 9490b0 b8b6d0 d6d4e6 ecebf4 ffffff"); INKY = ramp("1e2644 2c3a68 3f5796 5a7cc4 86a8e4 b4ccf6 e0ecff"); PALE = ramp("3c3a58 565478 78769a 9c9abc bcbad6 dad8ea f4f3fb")


def leg(s, f, side, k, up=0.0, long=1.08, thick=0.98, of="leg", band="band", base=(3.0, 3.6), high=4.2, knee=8.8, arch=1.0, step=0.0, lift=0.0, about=2.6):
    """One of its eight: from its chest up to a high knee and down to the ground far out. k: 0 the foremost to 3 the hindmost."""
    ang = math.radians((34, 70, 112, 150)[k]); c, n = math.cos(ang), math.sin(ang); raise_ = up if k == 0 else 0.35 * up if k == 1 else 0.0
    big = f.big; G = Frame((0, 0, 0), np.eye(3), big=big); hip = f((side * base[0] * n * 1.05 + 0, about + base[1] * c, high)) / big; kn = np.array((side * (3.0 + 5.6 * long * n), about + 6.2 * long * c, knee * arch + 3.5 * raise_)); ft = np.array((side * (3.0 + 10.6 * long * n), about + 12.2 * long * c + step, 0.7 + lift + 9.0 * raise_)); mid = kn * 0.52 + ft * 0.48 + np.array((side * 0.9, 0, 1.3)); mid[2] += 2.2 * raise_
    s.part = "legs"; s.group(G, k=0.5); s.far[s.g] = side; s.limb((*hip, thick * 1.15), (*kn, thick), of); s.limb((*kn, thick * 1.06), (*mid, thick * 0.86), of, tone=0.35); s.group(G, k=0.2); s.far[s.g] = side; s.limb((*(mid * 0.86 + kn * 0.14), thick * 0.92), (*(mid * 0.9 + ft * 0.1), thick * 0.88), band); s.group(G, k=0.4); s.far[s.g] = side
    s.limb((*mid, thick * 0.84), (*ft, thick * 0.55), of, tone=-0.1)


def eyes(s, f, y, z, wide=1.7, more=((0.0, 0.0),)): s.eyes = [f((side * wide, y, z)) for side in (-1, 1)]; s.small = [f((x, y + dy, z + dz)) for x, dy, dz in more]


def crown(mid, size, x, y, out=1.0):
    """The place on the upper side of a round that lies over (x, y) from its middle."""
    q = max(0.0, 1 - (x / size[0]) ** 2 - (y / size[1]) ** 2); return (mid[0] + x * out, mid[1] + y * out, mid[2] + size[2] * math.sqrt(q) * out)


def drawn(s, f, mid, size, pts, of, thick, tone=0.0):
    """A line laid on a round: points (x, y) from its middle, as thick as said at each."""
    s.group(f, k=0.05)
    for (a, b), (ta, tb) in zip(zip(pts, pts[1:]), zip(thick, thick[1:])): s.limb((*crown(mid, size, *a), ta), (*crown(mid, size, *b), tb), of, tone=tone)


def widow(up=0.0, big=1.0, step=0.0, air=0.0):
    """The white weaver: pale as its silk, long in the leg, blue signs on it."""
    way_ = lambda side, k: 1 if (k + (side > 0)) % 2 else -1
    s = Sculpt(); s.far = {}; s.motion = {}; f = Frame((0, 0, 0.8 * up), turn(pitch=-14 * up), big=big)
    for side in (-1, 1): [leg(s, f, side, k, up, long=1.24, thick=0.82, knee=10.6, step=step * way_(side, k), lift=max(0, air * way_(side, k))) for k in range(4)]
    s.part = "body"; s.group(f, k=0.8)
    M, Q = (0, -7.0, 7.8), (5.4, 7.8, 5.6); s.egg(M, Q, "coat", tone=-0.3); [drawn(s, f, M, Q, [(0, y + (1.2 if y > 0 else -1.2)), (1.7 * z, y), (2.7 * z, y - (1.0 if y > 0 else -1.0))], "band", [0.75, 0.7, 0.4], -0.9) for z in (-1, 1) for y in (5.4, 2.4, -2.6, -5.6)]; drawn(s, f, M, Q, [(0, 1.0), (0, -1.0)], "band", [0.8, 0.8], -0.9); s.part = "body"; s.group(f, k=0.8); s.egg((0, -14.0, 7.0), (1.7, 2.0, 1.6), "coat", tone=-0.5); s.egg((0, -0.8, 5.0), (1.8, 2.0, 1.7), "coat", tone=-0.6)
    s.part = "head"; s.group(f, k=0.8); s.egg((0, 3.0, 5.0), (3.9, 4.3, 3.1), "coat", tone=0.1); s.egg((0, 6.0, 4.3), (2.6, 1.8, 2.0), "coat", tone=-0.3)
    s.jaws = ("fangs" if big > 0.8 else ""), up, 0.0, f((0, 7.7, 2.6)); eyes(s, f, 6.8, 5.6, 1.4, ((-2.7, -0.9, 0.9), (2.7, -0.9, 0.9), (-0.9, -0.4, 2.0), (0.9, -0.4, 2.0))); return s, dict(coat=IVORY, leg=PALE, band=INKY, fang=ramp("26305a 3a4c86 5a78bc 84a8e6 b0ccf8 d8e8ff ffffff"))


class FangsOld:
    """Two fangs, pale blue at the root and white at the tip, right under the face."""
    def __init__(g, p, dy=0): g.p, g.dy = p, dy
    def lay(g, im, shine, T, way):
        o = np.asarray(T((0, 5.0, 0)), float); a, b = (np.asarray(T(np.asarray(g.p, float) + (k * (2.5 if abs(o[0]) < 1 else 1.3), 0, 0)), float) for k in (-1, 1))
        if o[1] < -1: return
        half_ = abs(o[0]) > 1
        for p, k in ((a, -1), (b, 1)):
            r, c = S.place(p); r += g.dy
            if not half_: rows = [(0, 0, '#84a8e6'), (1, 0, '#b0ccf8'), (1, -k, '#ffffff'), (2, -k, '#ffffff')]
            else: rows = [(0, 0, '#84a8e6'), (1, 0, '#b0ccf8'), (2, 0, '#ffffff')]
            for dr, dc, t in rows: im[(r + dr, c + dc)] = hx(t); shine.pop((r + dr, c + dc), None)


def weaver(way=0, up=0.0, step=0.0, air=0.0):
    """The white weaver as he liked her first: blue signs on a long pale back, blue garters on her legs. From half a side she is turned toward us, as everybody is."""
    s, dress = widow(up=up, step=step, air=air); I = Frame((0, 0, 0)); s.hot = (); s.marks = [Lights3(I, [tuple(p) for p in s.eyes])]
    for p in s.small[2:]: s.marks.append(Drawn(I, tuple(p), ["o"], ["o"], ["o"], None, at=(0, 0), tones=dict(o='#ffb040'), shines='o'))
    s.marks.append(FangsOld(s.jaws[3], -1))
    return s, dress
