# The small folk's own bones (little_folk.py) with other skin over them: faces, trunks, hands and what they hold. Goblins and the dead are built on it.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math, os, sys
import numpy as np
import little_folk as L
from little_folk import One, Pose, boots, cuff, folds, plumes, ramp
from sculpt import CUT, Frame, turn

SKIN = ramp("28321f 3c4e2b 587039 7c984a a4bc62 c8d88c ecf2c4"); SKINB = ramp("2a2c22 40452e 5e6640 828a54 a8ae72 cccf9c eeeec8")
RUST = ramp("3a161c 5e2222 8a322a b04c34 d07048 ea9c6c ffd0a4"); BROWN = ramp("261a1c 3e2a26 5c4032 7e5a40 a47c56 c8a47c ecd4ac"); LEATH = ramp("2a1c1e 442c28 664436 8a6248 b0866a d2ae90 f0d8bc"); HIDE = ramp("4a3a32 6c5644 90765a b49a76 d4bc98 ecdcbc fcf4de")
SOOT = ramp("1a1822 282630 3a3742 504c58 6c6874 908c98 c4c0ca"); FURW = ramp("6a7290 929cb4 b8c2d0 d8dfe6 eef2f4 fbfcfc ffffff"); PARKA = ramp("1e3048 2c4868 3e648a 5884aa 7ca6c6 a8cade dcedf4"); MITT = ramp("5a1420 861e2a b2323a d6524e f08070 ffb49c ffe2d0")
PAD = ramp("16382e 22543a 327446 4c9650 74b85c a6d678 dcf0b0"); REEDS = ramp("4a3a22 6e5830 947a42 b89e58 d8c27a ecdea4 fcf4d4"); PINK = ramp("6a1c44 a02e5e d4507c f4809a ffb0b4 ffd8cc fff4e8"); STRAW = ramp("5a3a1c 885c28 b48638 d8ae50 f0d078 fce8a8 fff8d8")
CLOTHB = ramp("1e2a4c 2c4070 3e5c94 5a7eb4 80a4cc accae0 e0eef4"); WHITEC = ramp("7a7480 a29c9e c4beb8 dedacc f2eee0 fcfaf0 ffffff"); STEEL = ramp("2c3044 454c60 667084 8e9aaa b8c4cc dee8ea ffffff"); IRON = ramp("26262f 383a44 50545e 6e747c 929a9c bcc2be e8ebe2"); BRASS = ramp("4a2c18 74481e a46c26 d09636 eebe54 fce08c fff6cc"); COPPER = ramp("3e1c1e 662e28 964a34 c46c46 e49668 f6c09a fee6cc")
WOOD = ramp("2c1c1e 482e28 6c4834 926844 b88c5c dcb482 f4dcb4"); BONE = ramp("5a504e 86786c b0a08c d4c4aa ecdfc6 f9f2e0 ffffff"); DARK = ramp("1c1626 201a2a 262030 2c2636 322c3c 383242 40384a"); GLOW = ramp("1b6a72 2c97a0 52c4c4 8ae6da c2faea f0fff8 ffffff"); EMB = ramp("7a1e18 b83418 e8601c ff9430 ffc050 ffe48c fffbe0"); CORAL = ramp("5e1c34 943044 cc4c4c f07858 fca676 ffd0a0 fff0d4"); SAND = ramp("5a4038 846450 ac8a68 ceae84 e8cea2 f8e6c4 fffae6"); STONE = ramp("30303c 484a54 646870 848a8e a8aeac ccd0c6 f0f0e4"); SHEET = ramp("6c7294 949cb8 bcc4d8 dce2ea f0f3f4 fdfdfb ffffff"); BRONZE = ramp("2e2a24 4c4432 706440 988a52 c0b06c e0d49a f8f2cc"); LEAFG = ramp("16302e 24503a 387444 5c9a48 8cc054 bcdc74 ecf4b0")
AMB = ("#fff6c0", "#ffd257", "#ffc03c", "#e8842a")


def face(o, h_, x=2.7, y=6.2, z=.7, brow=True, mouth=True, dark=False, nose=True):
    """Two lights for eyes, a nose one could hang a coat on, a mouth with two teeth that stick up."""
    way = o.way; s = o.s; o.near = (x, y, z); seen = dict(front=(-1, 1), side=(-1, 1), west=(-1, 1), back=())[way]
    for k in seen:
        far = way != 'front' and (k > 0) == (way == 'side')
        if o.pose.eyes == 'shut': [o.at(h_, (k * x + a, y, z - .2), '#26301e') for a in (-.5, .5)]; continue
        if far: o.at(h_, (k * x - .5 * k, y, z + .6), AMB[1]); o.at(h_, (k * x - .5 * k, y, z - .5), AMB[3])
        else: [o.at(h_, (k * x + a, y, z + q), c) for a, q, c in ((-.55, .6, AMB[0]), (.55, .6, AMB[1]), (-.55, -.5, AMB[2]), (.55, -.5, AMB[3]))]
        if brow and not dark: [o.at(h_, (k * (x + a), y + .1, z + 1.75 + .5 * (a > 0)), '#2c3a20') for a in (-1.1, 0, 1.1)]
    if mouth and seen: [o.at(h_, (a, y - .1, z - 4.7), '#2a1a20') for a in (-2.4, -1.3, 0, 1.3, 2.4)]; [o.at(h_, (a, y + .1, z - 4.0), '#fff4d8') for a in (-2.5, 2.5)]


def head(o, skin='skin', ears=1.0, r=(6.9, 6.2, 5.6), nose=1.0, droop=0.0, bald=True):
    s, h_ = o.s, o.head; s.group(h_, 1.2); s.egg((0, 0, 0), r, skin, tone=.0); s.egg((0, 1.4, -2.6), (r[0] * .92, r[1] * .86, 3.4), skin, tone=.1)
    if nose: s.group(h_, .5); s.egg((0, r[1] + .9, -1.7), (1.9 * nose, 2.5 * nose, 1.7 * nose), skin, tone=.7)
    if ears:
        v = o.wave(0, .8)
        for k in (-1, 1): s.group(h_, .6); s.bent((k * 5.6, -.2, .6, 2.1), (k * 10.0 * ears, -1.0, 2.2 - droop, 1.9), (k * 14.6 * ears, -2.4, 1.6 - 2.2 * droop + v * k, .4), skin, tone=.3); s.group(h_, .1); s.bent((k * 6.6, 1.3, .6, .8), (k * 9.6 * ears, .6, 1.8 - droop, .9), (k * 12.4 * ears, -.8, 1.4 - 1.8 * droop + v * k, .3), 'ear', tone=.2)


def trunk(o, of='cloth', wide=1.0, tall=0.0, belt=True, hem=2.6, sleeves=True, skin='skin', tex=None, legs='cloth2'):
    """A short coat, two short legs, two long arms."""
    s, b = o.s, o.body; w = wide; t = tall; boots(o, 2.9 * w, 1.6, 'foot', (2.5 * w, 3.7, 1.9), legs, 5.0, 2.3 * w)
    s.group(b, 2.0); s.turned((0, 0, 0), [(hem, 6.4 * w), (hem + 1.2, 6.2 * w), (7.0 + .5 * t, 5.4 * w), (10.4 + t, 4.9 * w), (12.6 + t, 3.0 * w)], of, tex=folds(6, .9, 9) if tex is None else tex, tone=.0)
    if belt: s.group(b, .5); s.ring((0, .1, 6.8 + .4 * t), 5.4 * w, 1.0, 'leather', tone=.2)
    for k in (-1, 1): o.sleeve(k, (k * 4.2 * w, 0, 11.0 + t, 2.2 * w), (k * 7.2 * w, 1.4, 8.4 + .6 * t, 2.1 * w), (k * 6.6 * w, 5.4, 6.8 + .6 * t, 1.7 * w), of if sleeves else skin, tone=.1)
    s.group(b, .6); [s.at(o.wrist(k)).egg((k * 6.4 * w, 6.6, 6.6 + .6 * t), (1.9 * w, 1.8 * w, 1.8 * w), 'hand', tone=.5) for k in (-1, 1)]; return (6.4 * w, 7.4, 6.6 + .6 * t)


def club(o, p, of='wood', knob='wood', big=1.0): X, Y, Z = p; f = o.grip(1); s = o.s; s.group(f, .4); s.limb((X, Y + .6, Z - 2.4, .8), (X + 2.0, Y + 1.6, Z + 4.4, 1.1), of, tone=-.6); s.group(f, .4); s.egg((X + 3.2, Y + 2.0, Z + 8.0), (2.7 * big, 2.6 * big, 3.7 * big), knob, tone=.0); s.group(f, .1); [s.egg((X + 3.2 + a * big, Y + 2.0 + 2.2 * big, Z + 8.0 + q), (.7, .7, .7), 'bone', tone=.8) for a, q in ((-1.6, 1.8), (1.5, .2), (-.4, -1.6))]
def staff(o, p, of='wood', up=11.0, down=6.0): X, Y, Z = p; f = o.grip(1); s = o.s; s.group(f, .3); s.limb((X + .4, Y + .8, Z - down, .7), (X + 1.0, Y + .8, Z + up, .75), of, tone=.2); return f, (X + 1.0, Y + .8, Z + up)
def pick(o, p): f, (X, Y, Z) = staff(o, (p[0] + 1.0, p[1], p[2]), up=9.6, down=3.4); s = o.s; s.group(f, .3); s.bent((X - 4.8, Y, Z - 1.6, .4), (X, Y, Z + 1.2, 1.35), (X + 4.8, Y, Z - 1.6, .4), 'copper', tone=.6)
def spear(o, p, tip='bone'): f, (X, Y, Z) = staff(o, p, up=12.0, down=6.2); s = o.s; s.group(f, .2); s.limb((X, Y, Z - .4, 1.15), (X + .2, Y, Z + 4.2, .3), tip, tone=.6); s.group(f, .2); s.ring((X, Y, Z - .8), .9, .5, 'leather', tone=.6)
def fork(o, p): f, (X, Y, Z) = staff(o, p, up=9.4, down=6.2); s = o.s; s.group(f, .2); [s.bent((X, Y, Z, .6), (X + q * 1.4, Y, Z + .8, .6), (X + q * 1.5, Y, Z + 4.6, .4), 'iron', tone=.9) for q in (-1.6, 0, 1.6)]
def ball(o, p, of, r=2.3, tone=.4): X, Y, Z = p; f = o.grip(1); s = o.s; s.group(f, .3); s.egg((X, Y + 1.4, Z + 2.4), (r, r, r), of, tone=tone)
def shield(o, p, of='bronze', boss='brass', r=5.0): X, Y, Z = p; f = o.grip(-1); s = o.s; s.group(f, .3); s.disc((-X - .6, Y + 1.8, Z + 1.0), r, .8, of, pitch=78, yaw=-14, hang=.8, tone=.1); s.group(f, .2); s.egg((-X - .6, Y + 3.2, Z + 1.0), (1.5, 1.2, 1.5), boss, tone=.6)
def bones(o, xs, z, y=5.2, of='bone'): s, b = o.s, o.body; s.group(b, .2); [s.egg((x, y - .10 * x * x, z - .05 * x * x), (.8, .7, 1.2), of, tone=.6) for x in xs]


def goblin(way='front', pose=None, land='moss', job='club'):
    """One of them. land: where it lives and so what it has on; job: what it has in its hands."""
    brute = job == 'brute'; runt = job == 'runt'; size = .96 if brute else .60 if runt else .86 if job == 'chief' else .78; hi = 15.4 if not brute else 16.8
    o = One(way, (0, 2.6, hi), pose=pose, size=size, big=1.0 if not brute else .92, nod=-8); s, b, h_ = o.s, o.body, o.head; o.glows = 0.0; w = 1.0 if not brute else 1.42; t = 0 if not brute else 1.6
    D = dict(skin=SKIN, hand=SKIN, foot=LEATH, ear=ramp("4a2c2c 6e4438 96644c b88864 d4ac84 e8ccaa f8ead0"), leather=LEATH, cloth=BROWN, cloth2=BROWN, wood=WOOD, dark=DARK, bone=BONE, steel=STEEL, iron=IRON, stone=STONE, brass=BRASS, copper=COPPER)
    made = LANDS[land](o, D, w, t, job)
    return o, D


# ---- what each land has on ----
def moss(o, D, w, t, job):
    """The one everybody meets first: a red cap with a point, a brown coat."""
    s, b, h_ = o.s, o.body, o.head; D.update(cloth=BROWN, cap=RUST); p = trunk(o, wide=w, tall=t); v = o.wave(0, 1.0)
    if job == 'witch':
        D.update(cloth=ramp("241c34 3a2c50 54406e 725a8e 947cae baa4cc e4d8ec"), leaf=LEAFG, glow=GLOW, horn=BONE); s.group(b, 1.2); s.turned((0, -.4, 0), [(5.0, 7.6), (8.6, 7.2), (11.6, 5.6), (13.4, 3.6)], 'leaf', tone=-.2, tex=plumes(3.4, 3.2, 7.4, 1.6)); s.egg((0, 9.2, 7.6), (4.4, 6.0, 7.0), 'leaf', op=CUT, k=.6); head(o); face(o, h_)
        s.group(h_, .8); s.egg((0, -1.0, 1.8), (7.3, 6.8, 5.4), 'cloth', tone=-.3, tex=folds(6, .6, 8)); s.egg((0, 7.4, -1.4), (7.0, 5.6, 4.6), 'cloth', op=CUT, k=.4); [(s.group(h_, .4), s.bent((k * 3.6, -.6, 5.6, 1.3), (k * 5.0, -1.6, 9.4, 1.0), (k * 3.4, -1.4, 12.6, .4), 'horn', tone=.4)) for k in (-1, 1)]
        f, (X, Y, Z) = staff(o, p, up=10.6, down=6.0); s.group(f, .2); s.bent((X, Y, Z - .4, .7), (X + 2.6, Y, Z + 2.4, .7), (X + .6, Y, Z + 4.4, .5), 'wood', tone=.3); s.group(f, .1); s.egg((X + .2, Y + .6, Z + 2.0), (1.7, 1.6, 1.7), 'glow', tone=1.2); o.shines = ('glow',); return
    if job == 'chief':
        D.update(cloth=RUST, fur=HIDE, horn=BONE, gold=BRASS); s.group(b, .9); s.turned((0, -.6, 0), [(10.0, 7.8), (12.0, 7.4), (14.0, 4.6)], 'fur', tone=.1, tex=plumes(3.6, 3.0, 7.6, 1.6)); bones(o, (-3.2, -1.1, 1.1, 3.2), 10.6, 7.0); head(o); face(o, h_)
        s.group(h_, .8); s.egg((0, -.8, 2.8), (7.1, 6.7, 4.4), 'horn', tone=.0); s.egg((0, 7.8, -1.0), (7.4, 5.6, 4.0), 'horn', op=CUT, k=.4); [(s.group(h_, .4), s.bent((k * 5.4, -.4, 5.0, 1.9), (k * 9.0, -.6, 8.0, 1.5), (k * 8.2, 1.6, 13.4, .4), 'horn', tone=.4)) for k in (-1, 1)]; s.group(h_, .2); s.ring((0, -.4, 3.0), 6.9, .7, 'gold', tone=.6); club(o, p, 'wood', 'bone', 1.15); return
    head(o); face(o, h_)
    if job == 'runt':
        D.update(cap=RUST, horn=BONE); s.group(h_, .7); s.egg((0, -.7, 2.6), (7.1, 6.7, 4.4), 'cap', tone=.0); s.egg((0, 7.6, -1.0), (7.4, 5.4, 4.0), 'cap', op=CUT, k=.4); s.group(h_, .3); s.bent((0, -.6, 6.4, 1.4), (0, -1.4, 8.6, 1.0), (.6 + v, -2.0, 10.0, .6), 'cap', tone=.4); X, Y, Z = p; f = o.grip(1); s.group(f, .4); s.bent((X, Y + .6, Z, .7), (X + 1.2, Y + 3.0, Z + 3.0, 1.3), (X + 3.8, Y + 4.4, Z + 6.0, 2.5), 'horn', tone=.3); s.group(f, .1); s.egg((X + 4.4, Y + 4.9, Z + 6.9), (1.7, 1.5, 1.5), 'dark', tone=-1); return
    s.group(h_, .9); s.egg((0, -.7, 2.4), (7.2, 6.8, 5.0), 'cap', tone=-.4, tex=folds(7, .6, 9)); s.egg((0, 7.6, -1.2), (7.4, 5.4, 4.2), 'cap', op=CUT, k=.4); s.group(h_, .5); s.bent((0, -1.4, 6.0, 3.4), (.6, -3.6, 9.6, 2.2), (3.4 + v, -5.6, 10.8, .8), 'cap', tone=-.1); s.group(h_, .3); s.egg((3.9 + v, -5.8, 10.8), (1.3, 1.3, 1.3), 'bone', tone=.4)
    if job == 'sling': ball(o, p, 'stone', 2.4); s.group(b, .5); s.egg((-4.6, -4.6, 8.4), (3.2, 2.6, 3.4), 'leather', tone=.0)
    elif job == 'brute': club(o, (p[0] + .6, p[1], p[2]), 'wood', 'stone', 1.35)
    else: club(o, p)


def cinder(o, D, w, t, job):
    """Black with soot, glasses against the sparks, an apron, and a hot coal in tongs."""
    s, b, h_ = o.s, o.body, o.head; D.update(skin=SKINB, hand=SOOT, cloth=SOOT, cloth2=SOOT, cap=SOOT, apron=LEATH, glass=ramp("241a26 38242e 5a2e30 8a4434 b86a48 e8a070 ffe0b8"), coal=EMB); p = trunk(o, wide=w, tall=t); s.group(b, .4); s.turned((0, .9, 0), [(3.0, 5.9), (6.6, 5.2), (10.6, 4.4)], 'apron', tone=.4); s.egg((0, -7.2, 7.0), (9, 7.6, 9), 'apron', op=CUT, k=.2); head(o); face(o, h_)
    s.group(h_, .8); s.egg((0, -.7, 2.4), (7.2, 6.8, 4.9), 'cap', tone=.1); s.egg((0, 7.6, -1.4), (7.4, 5.4, 4.2), 'cap', op=CUT, k=.4); s.group(h_, .2); s.ring((0, -.2, 3.6), 6.9, .7, 'leather', tone=.9); [(s.group(h_, .2), s.egg((k * 2.7, 5.9, 4.4), (2.1, 1.3, 1.9), 'brass', tone=-.6), s.group(h_, .1), s.egg((k * 2.7, 6.9, 4.5), (1.2, .7, 1.1), 'glass', tone=-1.4)) for k in (-1, 1)]
    X, Y, Z = p; f = o.grip(1); s.group(f, .2); [s.limb((X + a, Y + .4, Z - 2.0, .5), (X + 1.6 - a, Y + 3.4, Z + 5.0, .5), 'iron', tone=.8) for a in (-.7, .7)]; s.group(f, .2); s.egg((X + 1.8, Y + 4.2, Z + 6.8), (2.2, 2.0, 2.1), 'coal', tone=.5); o.shines = ('coal',)


def snow(o, D, w, t, job):
    """In fur to the ears, red mittens, a snowball."""
    s, b, h_ = o.s, o.body, o.head; D.update(cloth=PARKA, cloth2=PARKA, hand=MITT, fur=FURW, snow=FURW); p = trunk(o, wide=1.12 * w, tall=t, belt=False); s.group(b, .5); s.ring((0, 0, 3.0), 6.7 * w, 1.5, 'fur', tone=.2); s.group(b, .4); s.limb((0, 6.6, 3.6, .7), (0, 4.8, 11.0, .7), 'fur', tone=.3); [(s.group(b, .4), s.at(o.wrist(k)).egg((k * 7.0 * w, 5.0, 7.0 + .6 * t), (2.3, 1.3, 2.2), 'fur', tone=.3), s.at(b)) for k in (-1, 1)]; head(o); face(o, h_)
    s.group(h_, .9); s.egg((0, -1.4, 1.4), (7.9, 6.9, 7.0), 'cloth', tone=.1); s.egg((0, 7.4, -1.6), (6.2, 6.4, 5.6), 'cloth', op=CUT, k=.5); s.group(h_, .5)
    for a in np.linspace(-150, 150, 13): q = math.radians(a); s.egg((6.6 * math.sin(q), 3.6 - .9 * math.cos(q) * 0, .4 + 6.0 * math.cos(q)), (1.7, 1.6, 1.7), 'fur', tone=.2 + .3 * math.cos(q))
    if job == 'club': X, Y, Z = p; f = o.grip(1); D.update(ice=ramp("2a4c7c 3e70a4 5e98c4 8cc0dc bce0ee e2f6fa ffffff")); s.group(f, .4); s.limb((X, Y + .6, Z - 2.4, .7), (X + 1.8, Y + 1.4, Z + 3.4, .8), 'wood', tone=.2); s.group(f, .2); s.limb((X + 1.8, Y + 1.4, Z + 3.4, 1.5), (X + 3.6, Y + 2.2, Z + 9.6, 2.4), 'ice', tone=.4)
    else: ball(o, p, 'snow', 2.7, .5)


def marsh(o, D, w, t, job):
    """A lily pad against the rain, a coat of reeds, a fishing spear."""
    s, b, h_ = o.s, o.body, o.head; D.update(cloth=BROWN, reed=REEDS, pad=PAD, flower=PINK, gold=BRASS); p = trunk(o, wide=w, tall=t, belt=False); s.group(b, .9); s.turned((0, -.2, 0), [(3.4, 7.9), (6.6, 7.0), (10.6, 5.8), (13.0, 3.4)], 'reed', tone=.1, tex=lambda q, n, a: np.where(np.mod(np.arctan2(q[:, 0], q[:, 1] + 1e-6) * 2.6 + .5 * np.floor(q[:, 2] * .34) + 40, 1.0) < .36, -1.1, .2)); s.egg((0, 9.4, 6.0), (2.6, 5.0, 8.0), 'reed', op=CUT, k=.4); head(o, droop=1.2); face(o, h_)
    s.group(h_, .4); s.disc((0, -.4, 5.0), 10.4, .8, 'pad', hang=1.6, tone=.2, pitch=-6, tex=lambda q, n, a: np.where(np.mod(np.arctan2(q[:, 0], q[:, 1] + 1e-6) * 8 / (2 * np.pi) + .5, 1.0) < .16, 1.2, 0)); s.egg((0, -11.0, 5.0), (2.0, 6.4, 3.0), 'pad', op=CUT, k=.2); [(s.group(h_, .1), s.egg((-2.6 + 1.7 * math.sin(a), .6 + 1.6 * math.cos(a), 6.9), (1.5, 1.4, 1.0), 'flower', tone=.4 + .3 * math.cos(a))) for a in np.linspace(0, 6.28, 6)[:-1]]; s.group(h_, .1); s.egg((-2.6, .8, 7.6), (1.0, 1.0, .8), 'gold', tone=.6); spear(o, p)


def beach(o, D, w, t, job):
    """Bare to the belt, a cloth round its head, a crab's claw for a club."""
    s, b, h_ = o.s, o.body, o.head; D.update(cloth=SKIN, cloth2=CLOTHB, band=ramp("5a1420 861e2a b2323a d6524e f08070 ffb49c ffe2d0"), white=WHITEC, coral=CORAL); p = trunk(o, wide=w, tall=t, sleeves=True, belt=False); s.group(b, .4); s.turned((0, 0, 0), [(2.6, 6.6 * w), (5.4, 6.0 * w), (7.4, 5.5 * w)], 'cloth2', tone=.0, tex=folds(5, .8, 7)); s.group(b, .3); s.ring((0, .1, 7.4), 5.4 * w, .9, 'leather', tone=.4); head(o); face(o, h_); stripe = lambda q, n, a: np.where(np.mod(q[:, 2] * .30 + .06 * q[:, 0], 1.0) < .5, 0, 99)
    s.group(h_, .8); s.egg((0, -.7, 2.7), (7.2, 6.8, 4.6), 'band', tone=.0); s.egg((0, 7.6, -1.2), (7.6, 5.4, 4.2), 'band', op=CUT, k=.4); s.group(h_, .1); s.turned((0, -.7, 4.2), [(0, 7.15), (1.3, 6.8)], 'white', tone=-.2); s.group(h_, .4); v = o.wave(0, 1.0); [s.bent((-5.8, -2.4, 3.0, 1.3), (-8.4, -4.0, 1.6 + q, 1.3), (-10.4 + v, -4.4, -.8 + q, .5), 'band', tone=.3) for q in (0, 2.4)]
    X, Y, Z = p; f = o.grip(1); s.group(f, .3); s.limb((X, Y + .4, Z - 2.0, .8), (X + 1.4, Y + 1.0, Z + 3.6, .9), 'wood', tone=.0); s.group(f, .4); s.egg((X + 2.2, Y + 1.4, Z + 6.4), (2.8, 2.0, 2.8), 'coral', tone=.2); s.bent((X + .6, Y + 1.4, Z + 8.0, 1.5), (X + .2, Y + 1.6, Z + 11.0, 1.2), (X + 2.4, Y + 1.6, Z + 12.8, .4), 'coral', tone=.4); s.group(f, .3); s.bent((X + 4.2, Y + 1.4, Z + 7.6, 1.1), (X + 5.2, Y + 1.6, Z + 9.8, .9), (X + 3.8, Y + 1.6, Z + 11.8, .3), 'coral', tone=.0)


def mine(o, D, w, t, job):
    """A dented iron hat with a candle on it, a pick it did not pay for."""
    s, b, h_ = o.s, o.body, o.head; D.update(cloth=ramp("1e2c3a 2e4454 46626e 64848a 8caaa6 b8cec0 e4eede"), cap=IRON, wax=BONE, fire=EMB); p = trunk(o, wide=w, tall=t); s.group(b, .4); [s.bent((k * 2.6, 4.4, 11.4, .9), (k * 3.2, 5.4, 9.0, .9), (k * 3.0, 5.6, 7.0, .9), 'leather', tone=.6) for k in (-1, 1)]; head(o); face(o, h_)
    s.group(h_, .4); s.disc((0, .2, 3.8), 8.6, .7, 'cap', hang=.6, tone=.2, pitch=-10); s.egg((0, -.6, 4.0), (6.9, 6.5, 5.0), 'cap', tone=.2); s.group(h_, .1); s.turned((0, 3.0, 7.6), [(0, 1.3), (2.2, 1.2)], 'wax', tone=.6); s.group(h_, .1); s.egg((0, 3.0, 11.2), (1.0, .9, 1.7), 'fire', tone=1.0); pick(o, p); o.shines = ('fire',)


def caps(o, D, w, t, job):
    """The mushroom land: a glowcap pulled down over its ears, and two lights under it."""
    s, b, h_ = o.s, o.body, o.head; D.update(skin=ramp("23303a 34464c 4e6664 728a7e 9cb09a c4d0b6 ecf0da"), hand=ramp("23303a 34464c 4e6664 728a7e 9cb09a c4d0b6 ecf0da"), cloth=ramp("2e2440 463660 624e82 8470a4 a896c2 ccbedc f0e8f4"), cap=ramp("12384c 1c5c6c 2c8a90 4cb8b0 84e0cc bcf6e0 f0fff8"), pale=ramp("9ad8cc c0f0e0 e0fff4 f4fffa ffffff ffffff ffffff")); p = trunk(o, wide=w, tall=t); head(o, droop=1.0); face(o, h_, brow=False)
    s.group(h_, .6); s.disc((0, -1.0, 4.6), 9.6, .9, 'cap', hang=1.4, tone=-.8, pitch=-10).egg((0, -1.2, 6.0), (8.2, 7.6, 5.4), 'cap', tone=-.5); s.group(h_, .15); [s.egg((x, y, z), (r, r, r * .6), 'pale', tone=.3) for x, y, z, r in ((-4.0, 3.2, 9.4, 1.6), (2.6, 4.4, 9.2, 1.2), (5.8, -.2, 8.4, 1.4), (-.6, -.8, 11.6, 1.3), (3.0, -5.2, 9.4, 1.5), (-3.6, -5.4, 9.4, 1.3))]; club(o, p, 'wood', 'cap', .9); o.shines = ('pale',)


def sand(o, D, w, t, job):
    """A clay pot for a helmet, a cloth over its mouth against the sand, a cactus on a stick."""
    s, b, h_ = o.s, o.body, o.head; D.update(cloth=SAND, cloth2=BROWN, wrap=ramp("26204a 3a3472 545298 7678bc 9ea4da c6ccf0 e8ecfc"), clay=ramp("5a2a2c 8a4234 b8603e dc8650 f0ac6c fbd094 fff0c8"), glaze=ramp("1c3a4a 285a66 3a8284 5caa9c 8ccdb4 c0e8d0 ecfaec"), cact=ramp("14303a 1c4c48 2a6e54 46945a 74ba66 aedc84 e8f6bc"), petal=PINK); p = trunk(o, wide=w, tall=t); head(o); face(o, h_, mouth=False); s.group(h_, .6); s.egg((0, .8, -3.8), (6.7, 6.6, 3.2), 'wrap', tone=.1, tex=folds(5, .7, 5))
    s.group(h_, .4); s.turned((0, -.4, 2.2), [(0, 7.6), (1.4, 7.7), (4.4, 7.0), (7.0, 4.8), (8.0, 3.2), (9.2, 3.6)], 'clay', tone=.0); s.group(h_, .1); s.turned((0, -.4, 4.4), [(0, 7.35), (1.6, 7.0)], 'glaze', tone=.1); v = o.wave(0, 1.0); s.group(b, .4); s.bent((-3.6, -3.4, 12.0, 1.6), (-6.4, -6.0, 9.0, 1.6), (-7.6 + v, -7.4, 5.0, .7), 'wrap', tone=.2)
    X, Y, Z = p; f = o.grip(1); s.group(f, .3); s.limb((X, Y + .4, Z - 2.0, .8), (X + 1.6, Y + 1.2, Z + 4.0, .9), 'wood', tone=-.2); s.group(f, .4); s.egg((X + 2.8, Y + 1.8, Z + 8.6), (2.7, 2.6, 4.4), 'cact', tone=.1); s.group(f, .1); [s.egg((X + 2.8 + a, Y + 4.0, Z + 8.6 + q), (.55, .55, .55), 'bone', tone=1) for a, q in ((-1.6, 2.4), (1.2, 1.2), (-.6, -.4), (1.6, -2.0))]; s.group(f, .1); s.egg((X + 2.8, Y + 2.0, Z + 13.2), (1.4, 1.3, .9), 'petal', tone=.5)


def farm(o, D, w, t, job):
    """A straw hat, a fork, and somebody else's field."""
    s, b, h_ = o.s, o.body, o.head; D.update(cloth=CLOTHB, straw=STRAW, band=RUST, patch=ramp("4a3a2a 6e583a 947a50 b89c68 d8bc88 eed8ac fcf2d6")); p = trunk(o, wide=w, tall=t, belt=False); s.group(b, .2); s.box((2.8, 5.6, 5.2), (1.4, .8, 1.4), 'patch', tone=.3, soft=.3); head(o, droop=.6); face(o, h_); s.group(h_, .4); s.disc((0, -.2, 3.8), 10.0, .8, 'straw', hang=1.2, tone=.0, pitch=-6, tex=lambda q, n, a: np.where(np.mod(np.hypot(q[:, 0], q[:, 1]) * .42, 1.0) < .32, -.9, .2)); s.egg((0, -.6, 5.0), (6.2, 5.8, 4.8), 'straw', tone=.2, tex=lambda q, n, a: np.where(np.mod(q[:, 2] * .42, 1.0) < .32, -.9, .2)); s.group(h_, .1); s.ring((0, -.6, 5.2), 6.1, .8, 'band', tone=.4); fork(o, p)


def graves(o, D, w, t, job):
    """A bed sheet with two holes in it. It says boo."""
    s, b, h_ = o.s, o.body, o.head; D.update(sheet=SHEET, foot=LEATH); boots(o, 2.6, 1.6, 'foot', (2.4, 3.7, 1.9), 'dark', 4.0, 2.0); v = o.wave(0, .8); s.group(b, 2.6); s.turned((0, 0, 0), [(2.2, 8.0), (4.0, 7.4), (9.0, 6.0), (12.6, 5.4)], 'sheet', tex=folds(7, 1.3, 12), tone=.0); s.at(h_).egg((0, -.2, .2), (7.4, 6.8, 6.4), 'sheet', tone=.1)
    for k in (-1, 1): s.group(h_, 1.0); s.bent((k * 5.8, -.4, 1.4, 2.6), (k * 9.4, -1.2, 2.0, 2.4), (k * 12.6, -2.0, 1.0 + v * k, 1.2), 'sheet', tone=.1)
    for k in (-1, 1): up = 5.0 if job != 'club' else 1.0; s.group(b, 1.0); s.bent((k * 4.6, .6, 10.4, 2.6), (k * 8.0, 3.0, 9.0 + .5 * up, 2.6), (k * 9.0, 6.4, 7.4 + up, 1.9), 'sheet', tone=.1)
    [(s.group(h_, .1), s.egg((k * 2.9, 6.0, .4), (1.9, 1.2, 2.1), 'dark', tone=-1)) for k in (-1, 1)]; face(o, h_, x=2.9, y=7.4, z=.2, brow=False, mouth=False)


def ruin(o, D, w, t, job):
    """A bronze helmet two sizes too large, and a shield it can hide behind."""
    s, b, h_ = o.s, o.body, o.head; D.update(cloth=ramp("3a1c2c 5c2c3c 844450 ac6468 d08c86 ecb8aa fce4d8"), bronze=BRONZE, crest=MITT); p = trunk(o, wide=w, tall=t); head(o); face(o, h_, brow=False); s.group(h_, .5); s.egg((0, -.6, 2.6), (7.5, 7.0, 5.6), 'bronze', tone=.1); s.egg((0, 7.6, -1.6), (5.4, 6.0, 5.0), 'bronze', op=CUT, k=.2); s.group(h_, .2); s.limb((0, 7.0, 3.4, .8), (0, 7.4, -.4, .7), 'bronze', tone=.9); s.group(h_, .4); s.bent((0, 3.4, 8.4, 1.5), (0, -2.0, 11.6, 2.0), (0, -7.4, 6.0, 1.3), 'crest', tone=.2); spear(o, p, 'bronze'); shield(o, p)


def isle(o, D, w, t, job):
    """Half a coconut on its head, a cape of palm, and the other half to throw."""
    s, b, h_ = o.s, o.body, o.head; D.update(cloth=ramp("6a2a1c 9c4422 cc6a2c ee9640 fcc06c ffe0a4 fff4d8"), cloth2=CLOTHB, palm=ramp("14363a 1c5444 2e7a4a 4ca252 82c85e bce486 eaf8c4"), nut=ramp("2a1a1a 44291f 63402b 845a3a a87c54 cba47c ecd0ac"), milk=BONE); p = trunk(o, wide=w, tall=t, belt=False); s.group(b, .4); s.turned((0, 0, 0), [(2.6, 6.6 * w), (5.4, 6.0 * w), (7.0, 5.5 * w)], 'cloth2', tone=.0, tex=folds(5, .8, 7)); s.group(b, 1.0); s.turned((0, -.6, 0), [(7.6, 7.4), (10.4, 6.6), (12.8, 4.0)], 'palm', tone=.0, tex=plumes(3.0, 4.0, 7.2, 1.7)); s.egg((0, 9.0, 9.0), (4.6, 6.0, 6.0), 'palm', op=CUT, k=.5); head(o); face(o, h_)
    s.group(h_, .8); s.egg((0, -.6, 2.8), (7.4, 7.0, 5.6), 'nut', tone=.0, tex=lambda q, n, a: np.where(np.mod(np.arctan2(q[:, 0], q[:, 1] + 1e-6) * 3.4 + .3 * np.sin(q[:, 2]) + 40, 1.0) < .3, -.9, .2)); s.egg((0, 0, -4.6), (12, 12, 6.4), 'nut', op=CUT, k=.2); s.group(h_, .15); s.turned((0, -.6, 1.7), [(0, 7.3), (.7, 7.3)], 'milk', tone=.2); [(s.group(h_, .1), s.egg((x, 4.4, 6.6 + z), (.8, .7, .7), 'dark', tone=-1)) for x, z in ((-1.7, .6), (1.7, .6), (0, -1.0))]
    X, Y, Z = p; f = o.grip(1); s.group(f, .3); s.egg((X, Y + 1.6, Z + 2.4), (2.8, 2.6, 2.7), 'nut', tone=.2); s.group(f, .1); s.egg((X - .4, Y + 3.8, Z + 3.0), (1.0, .7, .9), 'milk', tone=.6)


LANDS = dict(moss=moss, cinder=cinder, snow=snow, marsh=marsh, beach=beach, mine=mine, caps=caps, sand=sand, farm=farm, graves=graves, ruin=ruin, isle=isle)
ROOM = (92, 120, 84, 60)
def look(way='front', **k):
    o, D = goblin(way, **k); im = o.draw(dict(D)); hot = {tuple(int(v) for v in q) for n in getattr(o, 'shines', ()) for q in D[n][3:]} | {L.hx(c) for c in AMB}; return im, {q: im[q] for q in im if tuple(int(v) for v in im[q][:3]) in hot}
