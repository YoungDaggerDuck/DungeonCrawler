# The goblins' huts (the owner, 31 December 2026: "Much better! ... rest is amazing"): turned a little so that one sees round them, each plank, stone and row of hides a thing of its own, overhangs that throw shade, and a foot that is in the ground.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import kin
from kin import *
from gob import RUST, HIDE, LEATH, WOOD, BONE, EMB, IRON, BRASS, FURW, REEDS, SAND, STONE
from gob import *
from goblins import HIDED, MAILC, GREENF
HUTROOM = (150, 150, 104, 75); LAMP = ramp("7a3410 b05a14 dc8a1c f8b430 ffd45c ffec98 fffbdc"); NIGHT = ramp("1a1420 1e1824 241c2a 2a2230 302836 38303e 403848")
HULL = ramp("231a1e 3e2c2a 5e443a 82624e a88468 ccaa88 ecd6b4"); PAINTB = ramp("12303e 1c4c5e 2e7082 4c98a2 7cbeb8 b4decc e6f6e6"); INSIDE = ramp("1c1419 281d20 392a28 503c34 6c5344 8c6e58 b0927a"); PEAT = ramp("241c1c 38292a 50403a 6c584a 8c755e ae967a d2bea0"); SNOWB = ramp("5a6c94 7e92b6 a4b8d2 c6d6e6 e0eaf2 f4f8fa ffffff"); BASALTB = ramp("16131c 221e2a 332e3c 494352 655e6c 8a8290 bab2ba")


def H(made): return kin.look(made, 0, HUTROOM)
def bevel(u, gap=.16, lit=.18, dark=-1.8, light=.9): return np.where(u < gap, dark, np.where(u < gap + lit, light, 0))


# What lies on the shelf in one: a pot and a bundle; or floats and a net; or fish hung up to dry, and a pot.
INSAND = ramp("261a1a 3a2822 543c2e 765640 9a7450 b8905f cda56e"); NET = ramp("2a2a26 4a4838 6c6850 8e8a6c b0ac8c ceccae e8e8d2"); FLOATS = ramp("6a1e14 9a3420 c8502c e47844 f4a26c fac89c fdead2")
PAINTR = ramp("3a1420 5e2028 8a3230 b24c3a d0704c e8a07a f8d6bc"); PAINTY = ramp("4a3420 74562c a07c38 c8a24a e2c46e f2e0a2 fcf6da"); HULLG = ramp("22242a 3a3e44 565c60 767e80 9aa2a0 bcc4be dfe4dc"); DOORB = ramp("16283e 223e5a 34587c 4c769c 7298b8 a2c0d2 d6e6ec"); DOORG = ramp("1c2a1c 2e4428 466238 62824a 86a468 b2c896 e0ecce")


def goods(s, f, m, inside):
    if inside == 0:
        s.group(f, .2); s.turned((3.6 * m, 3.6, 13.8), [(0, 1.5), (1.6, 2.0), (3.0, 1.1), (3.8, 1.4)], 'pot', tone=.2); s.group(f, .2); s.egg((-4.6 * m, 3.4, 15.0), (2.2, 1.7, 1.5), 'cloth', tone=.0)
    elif inside == 1:
        for x, r in ((3.0, 1.7), (6.0, 1.5)): s.group(f, .2); s.egg((x * m, 3.8, 15.2), (r, r, r), 'float', tone=.3)
        s.group(f, .2); s.bent((-6.4 * m, 4.2, 14.4, .9), (-5.4 * m, 4.6, 11.4, 1.5), (-3.8 * m, 4.2, 14.4, .9), 'net', tone=.3, tex=folds(5, .8, 4))
    else:
        for x, t in ((2.4, .5), (6.4, .1)): s.group(f, .15); s.egg((x * m, 4.4, 10.0), (1.4, .8, 2.6), 'cloth', tone=t)
        s.group(f, .2); s.turned((-4.8 * m, 3.6, 13.8), [(0, 1.4), (1.4, 1.9), (2.8, 1.0), (3.4, 1.3)], 'pot', tone=.2)


def boat(yaw=-26, m=1, paint=None, hull=None, door=None, inside=0):
    """Half a boat set on its end in the sand: one looks past its edge at the planks outside, and into it at its ribs. `m` is -1 for one that leans the other way, with what hangs in it on its other side; `inside` says what that is."""
    s = new(); f = Frame((0, 0, 0), turn(yaw=yaw, pitch=-3)); s.part = 'body'; prof = [(-2.0, 12.0), (3.0, 13.2), (9.0, 13.2), (15.0, 11.6), (21.0, 8.4), (26.0, 4.6), (30.0, 1.2)]
    ang = lambda p: np.arctan2(p[:, 0] @ np.ones(1) if False else p[:, 0], -p[:, 1] + 2.0)
    strake = lambda p, n, a: bevel(np.mod(ang(p) * 3.0 + 40, 1.0)) + np.where(np.mod(p[:, 2] * .105 + .37 * np.floor(ang(p) * 3.0 + 40), 1.0) < .07, -1.4, 0)
    s.group(f, .5); s.turned((0, -1.0, 0), prof, 'hull', deep=.92, tone=1.1, tex=strake); s.box((0, 14.6, 14.0), (22.0, 11.0, 24.0), 'hull', op=CUT, k=.1); s.turned((0, .6, .0), [(z, max(.2, r - 1.5)) for z, r in prof], 'hull', deep=.86, op=CUT, k=.1)
    s.group(f, .2); s.turned((0, -.6, 0), [(z, max(.3, r - 1.2)) for z, r in prof], 'in', deep=.88, tone=.3, tex=lambda p, n, a: bevel(np.mod(np.arctan2(p[:, 0], -p[:, 1] + 6.0) * 4.0 + 40, 1.0), .2, .15, -1.2, .5)); s.box((0, 14.0, 14.0), (22.0, 11.4, 24.0), 'in', op=CUT, k=.1); s.turned((0, 1.0, -1.0), [(z, max(.2, r - 2.2)) for z, r in prof], 'in', deep=.86, op=CUT, k=.2)
    # Its floor is the beach in the shade: dark at the back, and it ends where the posts stand. What is before the door is the beach itself, and what is pushed up round it is sunk.py's.
    s.group(Frame((0, 0, 0), turn(yaw=yaw)), .1); s.turned((0, -.2, -.5), [(0, 11.8), (.6, 11.8)], 'floor', deep=.92, tone=-1.0, tex=lambda p, n, a: np.clip(-1.6 + .20 * (p[:, 1] + 9.0) - .03 * p[:, 0], -2.6, 1.7)); s.box((0, 15.6, 0), (22.0, 11.0, 24.0), 'floor', op=CUT, k=.1)
    for z, r in ((6.0, 12.0), (13.0, 11.2), (19.4, 8.4)): s.group(f, .2); [s.bent((-r, 2.8, z, .8), (-r * .72, -4.4 * r / 12, z + .4, .8), (0, -6.4 * r / 12, z + .6, .8), 'wood', tone=-.4), s.bent((r, 2.8, z, .8), (r * .72, -4.4 * r / 12, z + .4, .8), (0, -6.4 * r / 12, z + .6, .8), 'wood', tone=-.9)]
    edge = [(12.4, -1.0), (13.4, 4.0), (13.3, 9.4), (11.6, 15.4), (8.4, 21.2), (4.4, 26.6), (0, 31.4)]
    for k in (-1, 1): s.group(f, .35); [s.limb((k * a[0], 3.6, a[1], 1.7), (k * b[0], 3.6, b[1], 1.6), 'paint', tone=.35) for a, b in zip(edge, edge[1:])]
    for z, w in ((13.0, 10.4), (20.4, 6.6)): s.group(f, .15); s.box((0, 2.2, z), (w, 2.6, .75), 'wood', tone=.5, soft=.2)
    s.group(f, .2); goods(s, f, m, inside); s.group(f, .1); s.egg((-1.2 * m, 4.2, 16.6), (1.5, 1.4, 2.0), 'lamp', tone=.8)
    s.group(f, .3); s.bent((-9.4 * m, 5.0, 12.6, 1.6), (-9.0 * m, 5.8, 7.4, 2.4), (-10.2 * m, 5.8, .8, 2.2), 'red', tone=.0, tex=folds(3, .9, 3)); s.group(f, .2); s.limb((-11.4 * m, 4.6, 13.2, .5), (-6.6 * m, 4.8, 13.4, .5), 'rope', tone=.4)
    s.hot = ('lamp',); s.marks = []; return s, dict(hull=HULL if hull is None else hull, paint=PAINTB if paint is None else paint, wood=WOOD, red=RUST if door is None else door, net=NET, float=FLOATS, floor=INSAND, lamp=LAMP, pot=CLAYP, iron=IRON, cloth=CLOTHB, rope=ramp("4a3a2a 6c563c 927854 b69c74 d6be98 ecdcbc fcf4e0"), **{'in': INSIDE})


def hides(yaw=20, big=1.0):
    """Skins over bent poles: the poles stand out, the skins sag between them, and a light shows through the smoke hole."""
    s = new(); f = Frame((0, 0, 0), turn(yaw=yaw), big=big); s.part = 'body'; n = 7; A = [2 * math.pi * (i + .5) / n for i in range(n)]
    s.group(f, 1.4); s.egg((0, 0, -1.0), (15.0, 13.4, 19.0), 'hide', tone=-.1, tex=lambda p, nn, a: .9 * np.cos(np.arctan2(p[:, 0], p[:, 1] + 1e-6) * n) + np.where(np.mod(p[:, 2] * .13 + .31 * np.floor(np.arctan2(p[:, 0], p[:, 1] + 1e-6) * n / (2 * np.pi) + 40), 1.0) < .07, -1.6, 0)); s.egg((0, 0, -11.0), (40, 40, 11.0), 'hide', op=CUT, k=.2)
    for i in (1, 4): a = A[i] + math.pi / n; s.group(f, .4); s.egg((13.0 * math.sin(a), 11.6 * math.cos(a), 7.6), (4.0, 3.0, 4.6), 'patch', tone=.1, yaw=math.degrees(-a))
    for i, a in enumerate(A):
        P = [(15.6 * math.sin(a) * math.cos(t), 14.0 * math.cos(a) * math.cos(t), -1.0 + 19.6 * math.sin(t)) for t in np.linspace(.05, 1.42, 7)]; s.group(f, .3); [s.limb((*u, 1.0), (*v, .95), 'pole', tone=.4) for u, v in zip(P, P[1:])]; s.group(f, .2); s.limb((*P[-1], .8), (P[-1][0] * -1.6, P[-1][1] * -1.6, 22.4 + (i % 3), .45), 'pole', tone=.5)
    s.group(f, .15); s.egg((0, .4, 18.0), (2.6, 2.4, .8), 'lamp', tone=-1.2)
    s.group(f, .3); s.turned((0, 9.6, 0), [(0, 5.4), (7.0, 5.0), (10.4, 3.2), (12.0, 1.0)], 'dark', tone=-1, deep=.8); s.group(f, .1); s.egg((1.0, 12.4, 2.6), (3.6, 1.4, 3.0), 'glow', tone=-1.4); s.group(f, .35); s.bent((3.4, 14.2, 10.4, 1.4), (4.4, 15.4, 6.0, 2.5), (6.4, 14.6, 1.0, 2.4), 'patch', tone=.3, tex=folds(3, 1.0, 3)); s.group(f, .3); [s.limb((k * 5.4, 13.6, 0, 1.1), (k * 3.0, 13.4, 10.6, 1.0), 'pole', tone=.5) for k in (-1, 1)]; s.limb((-4.2, 13.8, 10.8, 1.0), (4.2, 13.8, 10.8, 1.0), 'pole', tone=.7)
    s.group(f, .4); s.egg((0, 14.8, 13.0), (2.4, 2.0, 2.2), 'bone', tone=.3); s.group(f, .1); [s.egg((k * 1.0, 16.4, 13.0), (.7, .6, .8), 'dark', tone=-1) for k in (-1, 1)]; [(s.group(f, .3), s.bent((k * 2.0, 14.6, 14.0, .8), (k * 4.6, 14.6, 15.4, .7), (k * 4.8, 14.8, 18.4, .3), 'bone', tone=.4)) for k in (-1, 1)]
    g = Frame((0, 0, 0)); [(s.group(g, .4), s.egg((x * big, y * big, .8), (2.2, 1.8, 1.5), 'stone', tone=t)) for x, y, t in ((-13.4, 7.4, .3), (-15.4, 3.0, .1), (12.8, 8.2, 0), (15.4, 3.2, -.3), (8.6, 12.2, .2), (-9.0, 11.8, .4))]
    s.hot = ('lamp', 'glow'); s.marks = []; return s, dict(hide=ramp("2e2220 4a3730 6c5344 90745c b49878 d4bc9a f0e0c4"), patch=RUST if False else ramp("3a1e1c 5a2e28 7e4636 a4644a c68a68 e0b294 f6dcc6"), pole=WOOD, dark=NIGHT, lamp=LAMP, glow=EMB, bone=BONE, stone=STONE)


def columns(yaw=-20, kind='basalt'):
    """A ring of what stands there anyway: columns of basalt, or blocks of ice, and a hide pulled over the top."""
    s = new(); f = Frame((0, 0, 0), turn(yaw=yaw)); s.part = 'body'; ice = kind != 'basalt'; g = np.random.default_rng(5); n = 11
    for i in sorted(range(n), key=lambda i: math.cos(2 * math.pi * (i + .5) / n + math.pi)):
        a = 2 * math.pi * (i + .5) / n; a = (a + math.pi) % (2 * math.pi) - math.pi
        if abs(a) < .42: continue
        h_ = (9.0, 12.4, 10.6, 14.6, 12.0, 16.4, 13.4, 15.0, 11.0, 13.0, 9.6)[i]; x, y = 13.0 * math.sin(a), 11.6 * math.cos(a); F_ = Frame((x, y, 0), turn(yaw=-math.degrees(a) + (i * 13 % 9 - 4)) @ turn(roll=(i * 7 % 5) - 2, pitch=-3), within=f); s.group(F_, .2); s.box((0, 0, h_ * .5 - 1), (3.5, 3.0, h_ * .5 + 1), 'stuff', tone=(.2, -.2, .4, 0)[i % 4], soft=.5)
    s.group(f, .5); s.egg((0, -.6, 12.2), (11.4, 10.0, 6.0), 'hide', tone=.1, tex=folds(8, 1.0, 11)); s.egg((0, 0, 4.0), (30, 30, 6.4), 'hide', op=CUT, k=.6); s.group(f, .3); s.limb((0, -.6, 15.4, 1.0), (1.4, -.4, 23.0, .7), 'wood', tone=.5); s.group(f, .2); s.bent((1.4, -.2, 22.4, .7), (4.4, .4, 22.0, 1.6), (7.4 , .2, 19.4, .5), 'red', tone=.3)
    if ice: M.cushion(s, f, (-2.4, -1.4, 15.0), (9.0, 7.6, 4.0), 12, 2.6, 3, low=.0, edge=lambda x: .3 + .2 * np.sin(3 * x), of='snow')
    s.group(f, .3); s.turned((0, 8.6, 0), [(0, 5.0), (6.6, 4.8), (9.0, 3.6), (10.4, 1.4)], 'dark', tone=-1, deep=.9); s.group(f, .1); s.egg((1.0, 12.0, 1.8), (3.6, 1.6, 2.2), 'glow', tone=-1.0); s.group(f, .3); [s.box((k * 6.0, 12.2, 5.0), (1.7, 1.9, 5.6), 'stuff', tone=.6 if k < 0 else .1, soft=.5, roll=k * -4) for k in (-1, 1)]; s.group(f, .3); s.box((0, 12.6, 11.2), (8.4, 2.2, 1.7), 'stuff', tone=.7, soft=.5, roll=3)
    s.group(f, .3); s.bent((-3.6, 13.6, 9.6, 1.2), (-4.0, 14.2, 5.4, 1.8), (-4.4, 14.2, .8, 1.9), 'patch', tone=.0, tex=folds(3, .9, 3)); s.hot = ('glow',); s.marks = []
    return s, dict(stuff=BASALTB if not ice else ramp("2c5080 4074a8 649cca 92c2e2 c0e0f0 e6f6fa ffffff"), dark=NIGHT if not ice else ramp("26304a 2e3a56 384664 445474 526486 627698 748aac"), glow=EMB, hide=HIDE if not ice else HIDED, patch=ramp("3a1e1c 5a2e28 7e4636 a4644a c68a68 e0b294 f6dcc6"), wood=WOOD, red=RUST, snow=SNOWB)
