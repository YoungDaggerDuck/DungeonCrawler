# Living pots (the owner chose them on 31 December 2026: "love the living pots", and of the crock, the vase and the crab jar drawn anew "65 and 54 good now!"): one small shy creature, the same in every land, that moves into whatever pot there is; a crab that did the same. Change none but at his word.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math
import numpy as np
from living import *
from kit4 import feet, look, ROOM
CLAY = ramp("4a2030 7e382e b45c34 dc8646 f4ae6a fcd098 fff0cc"); GLAZE = ramp("0f3a46 1a5c62 2a8680 48b09c 80d4b8 bcf0d4 f2fff4"); MITT = ramp("4a2e5a 6e4a7c 946e9e b894bc d6b8d4 f0dcea ffffff"); SHADOW = ramp("1a0e24 22122c 2b1836 361f42 42284e 54365e 6a4a74")
PORC = ramp("4a5684 6e7eac 97a8ce bfcde5 dfe8f5 f5f9fe ffffff"); COB = ramp("16245c 21388c 2f58c0 5484e0 88b4f4 bcdafc ecf6ff"); GOLDP = ramp("5a2f2a 8a5228 bd7d2c e6ad3c fcd35c fff098 fffce0")
CRABC = ramp("4a1024 8a1e30 c43c3c ea6248 ff9468 ffc49a fff0d8"); JARC = ramp("4a2430 74383c a4553f cc7c4c e8a868 f8d49a fff4d8"); JARIN = ramp("140c18 1c1220 28182a 362034 482c40 5c3a4c 74505c"); JARG = ramp("0e3a50 185a6c 24808c 3c9a9a 62bcb0 98dccc d8f8ec"); CLAWTIP = ramp("8a7480 b8a4a8 dccccc f0e6e0 fcf8f2 ffffff ffffff")
K = '#1c1020'
PALEST = ramp("4a4a5c 747484 9c9ca4 c0c0c0 dcdcd4 f0f0e4 fffff8"); TEAL = ramp("12343e 1e545c 2e7a7c 48a298 7cc8b4 b4e4cc e8faec"); SLATEU = ramp("1e2236 2c3450 42506e 5e6e8c 8092aa a8b8c8 d6e2e4"); IRONK = ramp("22222e 30303e 44454f 5c5e66 7c8084 a4a8a6 d4d6cc")
SOUP = ramp("20401c 38702a 5c9c34 8cc644 b8e464 dcf69c f8ffdc"); CORALC = ramp("5e1c34 943044 cc4c4c f07858 fca676 ffd0a0 fff0d4"); WORN = ramp("4a3438 6e5046 96705a bc9470 dab890 f0d8b4 fff2d8"); TERRA = ramp("4e2226 7a3830 a8523c cc7450 e89a70 f8c49c ffe8cc"); SOIL = ramp("1e1620 30222a 463236 5e4642 7a5e52 9a7c68 c0a48a")
SHADE = ramp("2b1530 2b1530 34193a 3e2046 4c2a54 5c3664 744a7a"); GHOSTA = ramp("50586e 6c768c 8a96a8 a8b4c2 c4d0d8 e0e8ea fafcfa"); BARN = ramp("6a6470 8e8890 b2aca8 d0cabe e8e2d2 f8f4e6 ffffff"); WEED = ramp("16302e 22503a 34743e 549a44 84bc50 b8dc74 ecf6b4")
EYES2 = lambda f, y, z: mark(f, (0, y, z), ["yy...yy", "yk...ky", "kk...kk"], [".yy", ".yk", ".kk"], at=(0, 3), sat=(0, 2), tones=dict(k='#2b1530', y='#ffe05a'), shines='y')
MITT4 = ramp("3a2440 583a60 7c5484 a478a8 c8a0c8 e6cae2 f8ecf6"); CLAY4 = ramp("5a2a2c 8a4234 b8603e dc8650 f0ac6c fbd094 fff0c8"); GLAZE4 = ramp("1c3a4a 285a66 3a8284 5caa9c 8ccdb4 c0e8d0 ecfaec")


class PotEyes:
    """The two yellow eyes that look out of every pot, as he liked them: two pixels and one under them, on the outside."""
    def __init__(g, f, y, z): g.f, g.y, g.z = f, y, z
    def lay(g, im, shine, T, way):
        if way == 'north' or T(g.f((0, 1, 0)))[1] < T(g.f((0, 0, 0)))[1]: return
        Y = hx('#ffe05a'); K = hx('#1a0e24'); P = [np.asarray(T(g.f((k * 2.0, g.y, g.z))), float) for k in (-1, 1)]; r, _ = S.place((P[0] + P[1]) / 2); front = abs(P[0][1] - P[1][1]) < 1.2
        if front:
            c = S.place((P[0] + P[1]) / 2)[1]
            for k in (-3, -2, 2, 3): im[(r, c + k)] = shine[(r, c + k)] = Y
            for k in (-3, 3): im[(r + 1, c + k)] = shine[(r + 1, c + k)] = Y
        else:
            right = P[1][1] < P[0][1]; near, far = (P[0], P[1]) if right else (P[1], P[0]); c, d = S.place(near)[1], S.place(far)[1]; s_ = 1 if right else -1
            for x in (c, c + s_): im[(r, x)] = shine[(r, x)] = Y
            im[(r + 1, c)] = shine[(r + 1, c)] = Y; d = next((q for q in (d + s_, d, d - s_, d - 2 * s_) if (r, q) in im and (r + 1, q) in im), d)                 # (never off the edge of whatever it looks out of)
            im[(r, d)] = shine[(r, d)] = Y; im[(r + 1, d)] = shine[(r + 1, d)] = Y


class OnFace:
    """A small thing painted on a round side, drawn where that side can be seen: whole from before, its middle part from half a side."""
    def __init__(o, f, p, rows, tones): o.f, o.p, o.rows, o.t = f, p, rows, {k: hx(v) for k, v in tones.items()}
    def lay(o, im, shine, T, way):
        q = np.asarray(T(o.f(o.p)), float); m = np.asarray(T(o.f((0, 0, o.p[2]))), float); face = (q[1] - m[1]) / math.hypot(*(q - m)[:2])
        if face < .55: return
        r, c = S.place(q); W_ = len(o.rows[0]); cut = 0 if face > .9 else 1; right = q[0] > m[0]
        for j, row in enumerate(o.rows):
            for i, ch in enumerate(row):
                if ch == '.' or cut and (i == (W_ - 1 if right else 0)): continue
                k = (r + j - len(o.rows) // 2, c + i - W_ // 2 + (cut if False else 0))
                if k in im: im[k] = o.t[ch]; shine.pop(k, None)


def feet_(s, f, x=2.9, y=2.0, step=0.0, r=(2.3, 2.9, 1.7)):
    for k in (-1, 1): s.group(f, .4); s.egg((k * x, y + k * step, r[2] - .3 + max(0, -.6 * k * step)), r, 'mitt', tone=.0); s.group(f, .3); s.egg((k * x, y + k * step + 1.4, r[2] - .5 + max(0, -.6 * k * step)), (r[0] * .8, r[1] * .55, r[2] * .7), 'mitt', tone=.6)


def hands_(s, f, x, y, z, r=1.55):
    for k in (-1, 1): s.group(f, .3); s.egg((k * x, y, z), (r, r, r * .95), 'mitt', tone=.5); s.group(f, .15); [s.egg((k * x + q, y + .9, z - .7), (.72, .8, .9), 'mitt', tone=.9) for q in (-.85, .75)]


def crock(way=0, mood='peeks', step=0.0, lean=0.0):
    """A pot among pots, with somebody in it."""
    s = new(); hid = mood == 'hides'; up = -.2 if hid else 2.0; pk = 0 if hid else 1.0; f = Frame((0, 0, 0), turn(yaw=half(way), roll=lean)); s.part = 'body'; s.marks = []
    if not hid: feet_(s, f, step=step)
    prof = [(0, 4.0), (.7, 4.3), (1.5, 4.0), (4.6, 6.5), (8.2, 7.3), (11.4, 6.1), (13.0, 4.7), (13.9, 5.2), (14.8, 5.5)]; top = 14.8
    s.group(f, .3); s.turned((0, 0, up), prof, 'clay', tone=.05); s.group(f, .1); s.egg((5.0, 2.6, up + 15.2), (1.3, 1.2, 1.0), 'clay', op=CUT, k=.1) if False else None
    s.group(f, .1); s.ring((0, 0, up + 14.6), 5.2, .75, 'glaze', tone=.5)
    if not hid:
        s.group(f, .2); s.egg((0, -.2, up + top + 1.9), (4.5, 4.2, 3.6), 'deep'); hands_(s, f, 5.0, 3.0, up + top + .4)
        s.marks.append(PotEyes(f, 4.2, up + top + 3.6))
    lid = Frame((0, -.6, up + top + 4.9 * pk + .1), turn(roll=-9 * pk, pitch=4 * pk), within=f); s.group(lid, .25); s.turned((0, 0, 0), [(0, 5.5), (.9, 5.8), (1.5, 5.4), (2.8, 3.6), (3.4, 1.6)], 'glaze', tone=.0); s.group(lid, .05); s.ring((0, 0, .45), 5.35, .72, 'knob', tone=.2); s.group(lid, .1); s.egg((0, 0, 5.0), (1.9, 1.8, 1.75), 'knob', tone=.3)
    drips = [(-1.25, 3.4, .24), (-.62, 1.4, .24), (-.10, 4.8, .22), (.44, 2.2, .22), (.95, 3.9, .22), (1.6, 1.8, .24), (2.2, 3.6, .22), (2.8, 2.2, .22), (-2.9, 4.2, .22), (-2.3, 1.8, .22), (-1.8, 2.6, .22)]
    def glazed(p, n, tone, w):
        a = np.arctan2(p[:, 0], p[:, 1]); z = p[:, 2] - up; low = np.full(len(p), 10.9)
        for aa, l, q in drips: low = np.minimum(low, 10.9 - l * np.clip(1 - (np.angle(np.exp(1j * (a - aa))) / q) ** 2, 0, 1) ** .5)
        g = z > low; return [(g, 'glaze', .35), (~g & (z > low - 1.05), None, -.75), (~g & (np.mod(z + .2, 2.7) < .7) & (z < low - 1.0), None, -.45)]
    def lidded(p, n, tone, w):
        q = lid.back(p); a = np.arctan2(q[:, 0], q[:, 1]); r = np.hypot(q[:, 0], q[:, 1]); low = 3.5 + .8 * np.sin(a * 5 + .8); return [(r < low, 'glaze', .2)]
    return s, dict(clay=CLAY, lid=CLAY, knob=CLAY, glaze=GLAZE, deep=SHADOW, mitt=MITT), dict(clay=dict(gloss=1.0, sharp=(.965, .02), back=.35, paint=glazed, also=('glaze',), soft=6), glaze=dict(gloss=2.2, sharp=(.972, .012), back=.4), knob=dict(gloss=1.2), lid=dict(gloss=1.0, sharp=(.965, .02), back=.3, paint=lidded, also=('glaze',)), mitt=dict(gloss=.5))


def vase(way=0, mood='peeks', step=0.0, lean=0.0):
    """The good one. It knows what it is worth, and runs."""
    s = new(); hid = mood == 'hides'; up = -.2 if hid else 2.0; pk = 0 if hid else 1.0; f = Frame((0, 0, 0), turn(yaw=half(way), roll=lean)); s.part = 'body'; s.marks = []
    if not hid: feet_(s, f, 2.5, 1.6, step, (1.9, 2.6, 1.5))
    prof = [(0, 3.5), (.9, 3.7), (1.8, 3.0), (3.4, 3.5), (7.0, 5.3), (11.4, 6.5), (14.6, 5.7), (16.6, 3.8), (18.0, 3.3), (19.4, 4.2), (20.0, 4.6)]; top = 20.0
    s.group(f, .3); s.turned((0, 0, up), prof, 'porc', tone=.0); s.group(f, .1); s.ring((0, 0, up + top - .2), 4.4, .62, 'gold', tone=.4)
    if not hid:
        s.group(f, .2); s.egg((0, -.2, up + top + 1.7), (3.7, 3.5, 3.4), 'deep'); hands_(s, f, 4.4, 2.4, up + top + .3, 1.4); s.marks.append(PotEyes(f, 3.5, up + top + 3.2))
    lid = Frame((0, -.5, up + top + 4.6 * pk), turn(roll=-10 * pk, pitch=4 * pk), within=f); s.group(lid, .25); s.turned((0, 0, 0), [(0, 4.5), (.8, 4.7), (1.6, 4.1), (3.0, 2.5), (3.7, 1.0)], 'porcl', tone=-.2); s.group(lid, .1); s.egg((0, 0, 4.7), (1.5, 1.45, 1.6), 'gold', tone=.4)
    def petals(p, n, tone, w):
        """Long petals up from its foot, each pale in its middle; and a line round its shoulder."""
        a = np.arctan2(p[:, 0], p[:, 1]); r = np.hypot(p[:, 0], p[:, 1]); z = p[:, 2] - up; k = 2 * math.pi / 9; u = np.mod(a / k + .5, 1.0) - .5; d = np.abs(u) * k * r; top = 7.9 - 1.5 * (d / 1.35) ** 2; inside = (z > 1.7) & (z < top); return [((z > .2) & (z < 1.2), 'blue', '2'), (inside & (d < 1.6), 'blue', '2.2'), (inside & (d < .72) & (z < top - 1.1) & (z > 2.4), 'blue', '4.2'), ((z > 15.4) & (z < 16.4), 'blue', '2.2')]
    paint = petals; BLOOM = ("BB.BB", "BL.LB", "..G..", "BL.LB", "BB.BB")
    for a in (0.0, 1.5708, 3.1416, 4.7124): q = np.array((6.3 * math.sin(a), 6.3 * math.cos(a), up + 12.9)); s.marks.append(OnFace(f, q, BLOOM, dict(B='#2f58c0', L='#88b4f4', G='#fcd35c')))
    return s, dict(porc=PORC, porcl=PORC, blue=COB, gold=GOLDP, deep=SHADOW, mitt=MITT), dict(porc=dict(gloss=1.8, sharp=(.975, .012), back=1.0, paint=paint, also=('blue', 'gold'), soft=6), porcl=dict(gloss=1.8, sharp=(.975, .012), back=.6, paint=bands((.2, 1.3, 'blue', '2.4'), axis=lid), also=('blue',)), gold=dict(gloss=1.4), mitt=dict(gloss=.5))


def old_jar(s, f, at, lean):
    """An old old_jar with its mouth forward: a round bottom, a full belly, a short neck and a fat lip."""
    j = Frame(at, turn(pitch=lean), within=f); s.group(j, .35); s.turned((0, 0, 0), [(0, 1.9), (.9, 3.7), (2.6, 5.4), (4.8, 6.2), (7.0, 5.8), (8.8, 4.5), (9.8, 3.9), (10.8, 3.9)], 'clay')
    s.group(j, .1); s.ring((0, 0, 11.2), 4.2, 1.0, 'clay', tone=.6); s.group(j, .1); s.egg((0, 0, 11.3), (3.6, 3.6, .6), 'inside', tone=-1.0); return j


class HisEyes(PotEyes):
    """And of somebody who only sits in one: they are not yellow, and do not shine much."""
    def lay(g, im, shine, T, way):
        was = dict(shine); PotEyes.lay(g, im, shine, T, way)
        for k in [k for k in shine if k not in was]: im[k] = hx('#f4ecd8'); del shine[k]


BOOT = ramp("2a1a1c 3e2624 583830 78503e 9a6c50 bc9068 e0bc94")


def bigjar(way=0, mood='peeks', step=0.0, lean=0.0):
    """A jar large enough to sit in (decision 0284): shut; with its lid up a little and two eyes under it; and on its way, on a pair of boots."""
    s = new(); hid, walks = mood == 'hides', mood == 'walks'; up = 2.5 if walks else -.2; pk = 0 if hid else 1.0; f = Frame((0, 0, 0), turn(yaw=half(way), roll=lean)); s.part = 'body'; s.marks = []
    if walks:
        for k in (-1, 1): s.group(f, .4); s.egg((k * 3.4, 1.6 + k * step, 1.6 + max(0, -.6 * k * step)), (2.5, 3.6, 2.0), 'boot', tone=.1)
    top = 17.0
    # one round belly, flat below, and a short neck out of it: nothing of it turned in pieces, or the light would lie on it in stripes
    s.group(f, 1.6); s.egg((0, 0, up + 8.6), (9.3, 9.3, 9.0), 'clay', tone=.0); s.disc((0, 0, up + .5), 5.6, .7, 'clay'); s.egg((0, 0, up + 14.6), (6.6, 6.6, 3.0), 'clay')
    s.group(f, .2); s.ring((0, 0, up + top - .5), 6.0, .95, 'clay', tone=.5)
    if not hid: s.group(f, .2); s.egg((0, -.2, up + top + 1.3), (5.5, 5.2, 3.0), 'deep'); s.marks.append(HisEyes(f, 5.0, up + top + 1.5))
    lid = Frame((0, -.6, up + top + 4.4 * pk + .1), turn(roll=-6 * pk, pitch=3 * pk), within=f); s.group(lid, .3); s.egg((0, 0, .4), (7.1, 7.1, 3.4), 'lid', tone=-.1); s.egg((0, 0, -3.4), (8.4, 8.4, 3.4), 'lid', op=CUT, k=.2); s.group(lid, .2); s.egg((0, 0, 4.6), (2.1, 2.0, 1.7), 'lid', tone=.5)
    def banded(p, n, tone, w):
        a = np.arctan2(p[:, 0], p[:, 1]) * 8.8; z = p[:, 2] - up; bead = np.mod(a / 3.1 + 40.25, 1.0) < .46
        return [((z > 7.8) & (z < 11.4), 'glaze', -.3), ((np.abs(z - 9.6) < .75) & bead, 'clay', 1.0)]
    return s, dict(clay=JARC, lid=JARC, glaze=JARG, deep=SHADOW, boot=BOOT), dict(clay=dict(gloss=.35, sharp=(.965, .03), back=.35, paint=banded, also=('glaze',), soft=5, edge=.3), lid=dict(gloss=.5, sharp=(.965, .03), back=.3, soft=5, edge=.5), boot=dict(gloss=.3))


def crabjar(way=0, mood='walks', step=0.0, v=1):
    """An old old_jar on the beach. In it lives a crab, and the old_jar goes where the crab goes: low over the sand, two eyes on stalks out of its mouth, short legs to both sides, and one claw much too large."""
    s = new(); hides = mood == 'hides'; snap = mood == 'snaps'; back = way == 180; side = way in (90, -90); f = Frame((0, 0, TIP[2]), turn(pitch=TIP[1], roll=TIP[0])); s.part = 'body'; s.marks = []; nk = {90: -1, -90: 1}.get(way, 0)
    j = old_jar(s, f, (0, -7.4, 5.6) if hides else (0, -8.0, 7.6 + (.9 if snap else 0)), 84 if hides else 99)
    claws = []
    def paint(p, n, tone, w):
        c = j.back(p); z = c[:, 2]; a = np.arctan2(c[:, 0], -c[:, 1]) * 6.2; bead = np.mod(a / 2.9 + 40.25, 1.0) < .36
        return [((z > 3.6) & (z < 6.6), 'glaze', -.5), ((np.abs(z - 5.1) < .6) & bead, 'clay', .9), ((z > 8.0) & (z < 8.9), 'glaze', -.5)]
    def notch(p, n, tone, w):
        x, y, z = p[:, 0], p[:, 1], p[:, 2]; out = []
        for c, m, k, how in claws: out.append((((np.abs(x - c[0] - k * .25 * m) < .5 * m) & (y > c[1] + 2.5 * m) if how == 'f' else (np.abs(z - c[2] - .35 * m) < .42 * m) & (y > c[1] + 2.3 * m) if how == 's' else (np.abs(x - c[0]) < .6 * m) & (z > c[2] + 1.7 * m)) & (np.hypot(x - c[0], y - c[1]) < 7 * m), None, -2.3))
        return out
    looks = dict(clay=dict(gloss=.6, soft=5, paint=paint, also=('glaze',)), crab=dict(gloss=.7, soft=5, paint=notch)); dress = dict(clay=JARC, inside=JARIN, white=CLAWTIP, crab=CRABC, glaze=JARG)
    if hides:
        if not back: s.marks.append(Drawn(f, (0, 5.4, 4.8), ["Y..Y", "O..O"], ["Y", "O"], ["Y", "O"], None, at=(0, 1), tones=dict(Y='#ffe07a', O='#f0942c'), shines='YO', out=''))
        return s, dress, looks
    # one crab, grown together: a small round body out of the old_jar's mouth, legs to both sides
    s.group(f, 1.1); s.egg((0, 4.6, 3.6), (4.2, 3.0, 2.4), 'crab')
    for k in (-1, 1):
        for i, (y0, x1, y1, hi, x2, y2) in enumerate(((3.4, 6.2, 3.6, 4.0, 7.8, 5.2), (1.6, 7.0, .6, 4.4, 8.8, 1.4), (-.6, 6.8, -3.0, 4.2, 8.4, -3.2))):
            if side: x1, x2 = x1 * .88, x2 * .84
            go = step * (1.4 if (i + (k > 0)) % 2 else -1.4); s.group(f, .5); s.bent((k * 3.0, y0, 3.2, 1.5), (k * x1, y1 + .5 * go, hi, 1.35), (k * x2, y2 + go, .6, .75), 'crab', tone=-.05 - .15 * i)
    # the claws: each a fist with two fingers and a notch between them, seen open from every side
    for k in (-1, 1):
        big = k == (-1 if not side else nk)
        if side and not big: continue                                                                     # (behind everything from here)
        m = 1.3 if big else .95; how = 's' if side else 'f' if snap and big else 'u'; c = np.array((k * (6.2 if how != 'u' else 8.2 if big else 7.4), 7.4 if how != 'u' else 3.0, 3.2 + (1.4 if how == 'f' else 0) + (2.6 if snap and side else 0) if how != 'u' else 5.6 if big else 4.6)); A = lambda dx, dy, dz: tuple(c + np.array((k * dx, dy, dz)) * m); claws.append((c, m, k, how))
        s.group(f, .8); s.bent((k * 2.8, 4.8, 3.8, 1.3), (k * (5.6 if how != 'u' else 6.4), 5.0 if how != 'u' else 4.6, 4.0 if how != 'u' else 3.2, 1.3), (*(A(0, -1.2, .1) if how != 'u' else A(0, 0, -.8)), 1.45 * m), 'crab', tone=.05); s.egg(A(0, .3, .2), (2.3 * m, 2.1 * m, 2.0 * m), 'crab', tone=.3)
        P = dict(s=([(0, 1.4, 1.1), (0, 3.6, 1.7), (0, 5.2, .6)], [(0, 1.5, -.7), (0, 3.4, -1.0), (0, 4.8, .0)]), f=([(1.1, 1.4, .3), (1.8, 3.4, .2), (.7, 5.2, -.1)], [(-1.0, 1.5, .0), (-1.4, 3.2, -.1), (-.5, 4.8, -.2)]), u=([(1.2, .2, 1.3), (2.0, .3, 3.4), (1.2, .4, 5.4)], [(-1.1, .2, 1.2), (-1.8, .3, 2.9), (-1.2, .4, 4.4)]))[how]
        for n_, (q_, r_) in enumerate(zip(P, ((1.15, 1.0, .45), (1.0, .85, .4)))): s.group(f, .25); s.bent(*[(*A(*a), b * m) for a, b in zip(q_, r_)], 'crab', tone=.5 - .25 * n_)
    # eyes on stalks, out of the dark of the old_jar
    for k in (-1, 1):
        s.group(f, .3); s.limb((k * 1.5, 5.4, 5.0, .85), (k * 2.3, 6.0, 7.6, .8), 'crab', tone=.6)
        if side and k != nk: continue
        s.marks.append(Drawn(f, (k * 2.3, 6.2, 9.0), ["kk", "Yy", "oO"] if k < 0 else ["kk", "yY", "Oo"], ["kkk", "kYy", "koO"], ["kkk", "yYk", "Ook"], None, at=(1, 1 if k < 0 else 0), rat=(1, 1), lat=(1, 1), tones=dict(k=K, Y='#fff0a0', y='#ffc848', o='#ffb040', O='#e8842a'), shines='YyoO', out='kYyoO'))
    return s, dress, looks


TIP = [0.0, 0.0, 0.0]                                                          # how far the whole of one of the three that follow leans just now, to a side and back, and how high it is


def peek(s, f, up, top, r): s.group(f, .2); s.egg((0, -.2, up + top + 1.6), (r, r * .93, 2.9), 'dark')


def flowerpot(way=0, mood='peeks', step=0.0):
    """It wears the plant for a hat."""
    s = new(); f = Frame((0, 0, TIP[2]), turn(yaw=half(way)) @ turn(pitch=TIP[1], roll=TIP[0])); s.part = 'body'; hid = mood == 'hides'; up = -.2 if hid else 1.6; pk = 0 if hid else 1.0; sw = 7 * pk
    if not hid: feet(s, f, 2.3, 1.5, (1.8, 2.4, 1.3), 'mitt', step=step)
    s.group(f, .3); s.turned((0, 0, up), [(0, 3.4), (5.6, 4.9), (5.8, 5.6), (8.2, 5.8)], 'terra', tone=.1)
    if not hid: peek(s, f, up, 8.0, 4.4); [(s.group(f, .3), s.egg((k * 5.2, 2.4, up + 8.6), (1.3, 1.3, 1.2), 'mitt', tone=.7)) for k in (-1, 1)]
    h = Frame((0, -.4, up + 8.0 + 4.2 * pk), turn(roll=-sw), within=f); s.group(h, .2); s.egg((0, 0, 0), (4.9, 4.6, 1.3), 'soil', tone=.2); s.marks = [] if hid else [PotEyes(f, 4.0, up + 11.4)]; leaf = 'leaf'
    s.group(h, .3); s.bent((0, 0, .6, .8), (.8, 0, 5.0, .7), (0, .4, 8.6, .7), leaf, tone=.0)
    for k, z, l in ((-1, 2.0, 6.4), (1, 3.2, 6.8), (-1, 5.0, 4.6)): s.group(h, .3); s.bent((k * .6, 0, z, .8), (k * l * .55, .6, z + 2.8, 1.7), (k * l, 1.0, z + 1.2, .4), leaf, tone=.3)
    for i in range(6): a = 2 * math.pi * i / 6; s.group(h, .1); s.egg((2.0 * math.sin(a), .8 + .8 * math.cos(a), 10.0 + 1.6 * math.cos(a)), (1.6, 1.0, 1.4), 'bloom', tone=.4 * math.cos(a) + .2)
    s.group(h, .1); s.egg((0, 1.8, 10.0), (1.2, .8, 1.2), 'gold', tone=.6)
    if mood == 'swings': s.group(h, .3); s.bent((1.0, .4, 4.6, .8), (8.0, 2.4, 8.4, 1.0), (13.0, 4.0, 5.0, .5), leaf, tone=.4)
    return s, dict(terra=TERRA, soil=SOIL, leaf=LEAFG, bloom=ramp("5a2a7a 7e46a4 a46cc8 c898e4 e4c4f6 f6e6fe ffffff"), gold=GOLD, dark=DARK, mitt=MITT4)


def pile(way=0, mood='totters', lean=1.0, step=0.0, stands=3):
    """Three of them have only one pair of feet. stands: how many of them are still there, from the lowest; the lid is on whichever is the topmost."""
    s = new(); f = Frame((0, 0, TIP[2]), turn(yaw=half(way)) @ turn(pitch=TIP[1], roll=TIP[0])); s.part = 'body'; hid = mood == 'hides'; up = -.2 if hid else 1.6; g = 0 if hid else 2.4; z = up; s.marks = []; x = 0.0
    if not hid: feet(s, f, 2.6, 1.6, (1.9, 2.5, 1.3), 'mitt', step=step)
    for i, (of, band, r) in enumerate((('clay', 'glaze', 5.6), ('slate', 'silver', 4.9), ('terra', 'gold', 4.2))[:stands]):
        x = 0 if hid else lean * (0, 1.3, -.6)[i]; h = Frame((x, 0, z), turn(roll=0 if hid else lean * (0, -5, 6)[i]), within=f); s.group(h, .3); s.turned((0, 0, 0), [(0, r * .72), (1.2, r * .94), (3.0, r), (4.8, r * .88), (5.4, r * .92)], of, tone=.1); s.group(h, .05); s.turned((0, 0, 2.2), [(0, r * 1.01), (1.0, r * 1.01)], band, tone=.2)
        if g: s.group(h, .2); s.egg((0, -.2, 6.6), (r * .78, r * .72, 1.7), 'dark'); s.marks.append(PotEyes(h, r * .72, 7.2)) if i < stands - 1 else None
        z += 5.4 + g
    h = Frame((x, -.2, z - (0 if hid else .4 if stands == 3 else -.7)), turn(roll=0 if hid else lean * 8), within=f); k = r / 4.2; s.group(h, .2); s.turned((0, 0, 0), [(0, 4.0 * k), (.8, 3.8 * k), (1.6, 1.9 * k), (2.0, .8)], of, tone=.6); s.group(h, .2); s.egg((0, 0, 2.7), (1.1, 1.1, .9), of, tone=.9)
    if g: s.marks.append(PotEyes(Frame((x, 0, 0), within=f), 3.0 if stands == 3 else r * .72, z - 1.2))
    return s, dict(clay=CLAY4, glaze=GLAZE4, slate=SLATEU, silver=PALEST, terra=TERRA, gold=GOLD, dark=DARK, mitt=MITT4)


# Who lives in them (decision 0273; the owner, 1 January 2027: "Redesign the spirit in the pots when it's released"; up to then it was a small dark thing with pale hands): a little mist with a light in it, and each of them has kept something of the pot it lived in.
MIST = ramp("1d3350 2c5478 447f9e 6eb0c0 a2d8d6 d4f4e8 ffffff"); MURK = ramp("120e1e 1a142a 241a38 302446 403054 54406a 6c5682")


def small_eyes(f, x, y, z): return Lights3(f, [(k * x, y, z) for k in (-1, 1)], '#fff0a8 #ffc24a #ffb43c #e8842c')


def lidded(way=0, t=0.0, holds=True, of=MIST, lid=('clay', 'glaze'), runs=True):
    """It saved its lid: a little mist with the lid of its pot pulled down to its eyes, both hands on the brim as it goes."""
    s = new(); w = 2 * math.pi * t; f = Frame((0, 0, 2.0 + .5 * math.sin(w)), turn(yaw=half(way), pitch=7 if runs else 0)); s.part = 'body'; s.marks = []; far = 1.0 if runs else .35
    # the body: a round belly, and from under it three ends of mist, the middle one the longest, that stream out behind and wave one after another
    s.group(f, 1.2); s.turned((0, 0, 0), [(1.0, 1.9), (2.6, 3.4), (5.2, 4.3), (8.2, 4.2), (10.6, 3.6)], 'mist', tone=.15)
    for x, long, k, r in ((-.6, 6.4, 0, 2.0), (-2.6, 3.6, 1.1, 1.3), (2.2, 4.4, 2.2, 1.35)):
        a = math.sin(w + k); s.group(f, .9); s.bent((x, -.2, 2.2, r), (x * 1.2 + .8 * a, -.5 * long * far - .4, .3 + .3 * a, r * .8), (x * 1.3 - 1.3 * a, -long * far, .6 + .7 * a, .3), 'mist', tone=-.1)
    # under the brim it is dark, and looks out
    s.group(f, .25); s.egg((0, .8, 10.4), (4.0, 3.45, 1.7), 'deep', tone=-.3)
    if way != 180: s.marks.append(small_eyes(f, 1.7, 3.9, 10.0))
    h = Frame((0, 0, 11.9), turn(pitch=-10, roll=5 * math.sin(w)), within=f)
    s.group(h, .15); s.turned((0, 0, 0), [(0, 5.1), (.5, 5.3), (.9, 4.9)], lid[1], tone=.5)
    s.group(h, .15); s.turned((0, 0, 1.0), [(0, 4.7), (.8, 4.1), (1.5, 2.5), (1.8, 1.3)], lid[0], tone=.35); s.group(h, .15); s.turned((0, 0, 3.0), [(-.3, .9), (.2, 1.4), (1.0, 1.4), (1.5, .8)], lid[0], tone=1.0)
    for k in (-1, 1):
        up = (k * 5.4, 1.6, 11.2) if holds else (k * 6.2, 1.2, 6.4 + 1.0 * math.sin(w + k))
        s.group(f, .5); s.bent((k * 3.2, .4, 6.6, 1.05), (k * 5.6, .9, 7.6, .9), (*up, 1.0), 'mist', tone=.3); s.group(f, .3); s.egg(up, (1.35, 1.3, 1.25), 'mist', tone=1.1)
    return s, dict(mist=of, deep=MURK, clay=CLAY, glaze=GLAZE, terra=TERRA, porc=PORC, blue=COB), dict(mist=dict(soft=7, back=.8, contrast=.95, edge=.5), clay=dict(gloss=1.2), glaze=dict(gloss=1.0, edge=.5))


def halfpot(way=0, t=0.0, of=MIST, clay=None, glaze=None, runs=True):
    """Its pot is broken, and the lower half of it is still on: it runs in that, as in a pair of trousers, its hands in the air."""
    s = new(); w = 2 * math.pi * t; f = Frame((0, 0, .8 + .9 * abs(math.sin(w))), turn(yaw=half(way), roll=5 * math.sin(w), pitch=4)); s.part = 'body'; s.marks = []
    for k in (-1, 1): s.group(f, .3); s.egg((k * 2.2, .8 + 2.2 * math.sin(w) * k, .6 + .9 * max(0, math.sin(w) * k)), (1.6, 2.2, 1.2), 'mist', tone=.4)
    s.group(f, .2); s.turned((0, 0, 1.6), [(0, 3.9), (1.0, 5.0), (2.6, 5.6), (3.6, 5.5)], 'clay', tone=.15); s.group(f, .05); s.turned((0, 0, 2.7), [(0, 5.5), (1.0, 5.75)], 'glaze', tone=.3)
    for a, h in ((-.35, 1.7), (.55, .7), (1.35, 1.9), (2.3, .9), (3.2, 1.8), (4.1, .7), (5.0, 1.9)): q = Frame((5.1 * math.sin(a), 4.8 * math.cos(a), 5.1), turn(yaw=-math.degrees(a)), within=f); s.group(q, .05); s.limb((-.6, 0, 0, .7), (.3, 0, h, .25), 'clay', tone=.6)
    s.group(f, .15); s.egg((0, 0, 5.2), (4.7, 4.5, .7), 'deep', tone=-.6)
    s.group(f, 1.1); s.turned((0, 0, 0), [(5.4, 2.6), (7.2, 3.3)], 'mist', tone=-.3); s.egg((0, .2, 11.0), (4.3, 3.9, 3.9), 'mist', tone=.2); s.bent((0, -.4, 13.8, 1.9), (-1.1, -1.5, 15.9, 1.2), (1.2, -2.6, 16.8, .3), 'mist', tone=.35)
    for k in (-1, 1): s.group(f, .5); q = (k * 6.5, .9, 12.9 + .9 * math.sin(w * 2 + k)); s.bent((k * 3.0, .3, 8.2, 1.0), (k * 5.8, .6, 9.6, .9), (*q, .95), 'mist', tone=.3); s.group(f, .3); s.egg(q, (1.35, 1.3, 1.35), 'mist', tone=1.0)
    s.group(f, .2); s.egg((0, 3.0, 11.0), (3.3, 1.6, 1.5), 'deep', tone=-.3)
    if way != 180: s.marks.append(small_eyes(f, 1.65, 4.3, 10.9))
    return s, dict(mist=of, deep=MURK, clay=CLAY if clay is None else clay, glaze=GLAZE if glaze is None else glaze), dict(mist=dict(soft=7, back=.8, edge=.55), clay=dict(gloss=1.0))


def seen(make, way, tip=(0.0, 0.0), up=0.0, **how):
    """One of the three that follow peek, as the game sees it."""
    TIP[:] = [tip[0], tip[1], up]
    try: return look(make(way, **how), 0 if way in (45, -45) else way, ROOM)                                        # (one turned half to a side is so turned by its own frame)
    finally: TIP[:] = [0.0, 0.0, 0.0]


def shards(q, of, seed=3, high=13.0, wide=5.6):
    """A pot that has just been broken: q from 0, the pieces where they were on it, to 1, all of them on the ground. of: (stuffs by name, which of them the pieces are of)."""
    dress, parts = of; s = new(); f = Frame((0, 0, 0)); s.part = 'body'; g = np.random.default_rng(seed); n = 15
    for i in range(n):
        a = 2 * math.pi * (i * .618); z = 2.0 + high * ((i * .37) % 1); r = wide * (.8 + .2 * math.sin(z)); A = np.array((.86 * r * math.sin(a), .86 * r * math.cos(a), z)); far = 1.25 + .75 * g.random(); B = np.array((far * 6.4 * math.sin(a), far * 4.6 * math.cos(a), .8)) if i > 2 else np.array((2.4 * (i - 1), 1.4 * (i % 2), .9 + .5 * i))
        p = A + (B - A) * q + np.array((0, 0, 7.0 * (4 * q * (1 - q)) * (.5 + .5 * g.random()))); k = Frame(tuple(p), turn(yaw=math.degrees(a) + 90 * q, pitch=(1 - q) * 80 + q * (14 * g.random() - 7) + 200 * q * (1 - q), roll=(1 - q) * 10 + q * (30 * g.random() - 15)), within=f); big = 1.0 + .5 * g.random()
        s.group(k, .05); s.box((0, 0, 0), (2.5 * big * (1 - .22 * q), 1.9 * big * (1 - .22 * q), .6), parts[i % len(parts)], soft=.5, tone=.1 + .5 * (i % 3 == 0) - .5 * (i % 4 == 1))
    return look((s, dress), 0, ROOM) if hasattr(s, 'marks') else None
