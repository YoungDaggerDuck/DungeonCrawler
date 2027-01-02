# The dead on the little folk's own bones: five skeletons, the Shroud, the Drowned (the owner: "Really good!", 31 December 2026: change none but at his word).
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math, os, sys
import aslant
import gob as G
from gob import *
BONES = ramp("4e4452 7a6a6c a8968a d0bfa4 ebddc0 f9f1dc ffffff"); OLDB = ramp("4a4656 716c78 9a9596 c2bcb0 e0dac8 f2eee0 ffffff"); PIT = ramp("1a1424 1e1828 241c30 2a2236 30283c 362e42 3e364a"); RED = ramp("4a1018 7a1a22 a82e2e d04c40 ee7a5c ffb08c ffe2cc")
BLUEC = ramp("1c2848 2c3e68 40588c 5c78ae 84a0cc b0c6e4 e0ebf6"); ROYAL = ramp("26184a 3e286e 5a3e96 7a5cba a084d8 c8b2ee ece2fc"); LINEN = ramp("5e5048 8a7864 b4a07e d6c49c ecdfbc f8f0da ffffff"); WAX = ramp("5a1420 8a2028 b83834 dc5c44 f48a64 ffbc94 ffe8d0"); RUSTS = ramp("3a2420 5e3a2c 865640 aa7856 c89c78 e2c2a2 f6e6d2")
SEA = ramp("16343c 20505a 32747a 52989a 80bcb4 b4dccc e6f6e6"); WEED = ramp("1e2c1e 324624 4e682a 749038 9eb84c c8d874 eef2b4"); COAT = ramp("1c2440 2a365a 3c4e7c 566c9c 7e94bc b0c0d8 e2eaf2"); TEALG = ramp("0e4a50 14787c 26a8a2 58d4c4 a0f0de d4fcf0 ffffff")


def skull(o, of='bone', jaw=True, r=(6.7, 6.4, 6.0)):
    """A head without a face: one smooth round, a jaw, two pits with a light in each."""
    s, h_ = o.s, o.head; s.group(h_, 1.6); s.egg((0, -.2, .8), r, of, tone=.1); s.egg((0, 2.4, -3.4), (4.6, 4.2, 3.0), of, tone=.1); s.group(h_, .15); [s.egg((k * 2.7, 5.5, .4), (2.05, 1.5, 1.95), 'pit', tone=-1) for k in (-1, 1)]; s.group(h_, .1); s.egg((0, 6.5, -2.0), (.85, .7, .9), 'pit', tone=-1); face(o, h_, x=2.7, y=7.0, z=.2, brow=False, mouth=False)
    if jaw and o.way != 'back': [o.at(h_, (a, 6.5 - .1 * abs(a), -4.6), '#6a5450') for a in (-2.3, 0, 2.3)]


def frame(o, of='bone', t=0.0, ribs=3, legs=True, arms=True, hips=True):
    """What holds it up. The chest is one dark round with three hoops of bone round it, so that it reads as one thing."""
    s, b = o.s, o.body
    if legs: boots(o, 2.3, 1.2, of, (1.6, 2.9, 1.2), of, 5.6, 1.05, tone=.2)
    s.group(b, .5); s.egg((0, -.2, 9.6 + t), (3.5, 2.8, 3.7), 'pit', tone=0); s.group(b, .35)
    for i in range(ribs): z = 12.0 + t - 2.35 * i; s.ring((0, .1, z), (4.0, 4.2, 3.7)[i], .82, of, tone=.35 - .25 * i, narrow=1.18)
    s.group(b, .35); s.limb((-4.7, -.2, 13.2 + t, 1.15), (4.7, -.2, 13.2 + t, 1.15), of, tone=.4); s.group(b, .3); s.limb((0, 2.6, 12.4 + t, .8), (0, 3.2, 8.0 + t, .7), of, tone=.3)
    if hips: s.group(b, .4); s.egg((0, 0, 5.6), (3.9, 2.9, 1.6), of, tone=.0)
    o.ribs = [] and [(x, (4.3 if o.way != 'back' else -4.3) * math.cos(x * .24), z + t) for z in ((10.6, 8.2) if o.way != 'back' else (11.4, 9.0, 6.8)) for x in (-3.3, -2.3, -1.3, 1.3, 2.3, 3.3)]; s.group(b, .3); s.limb((0, -.4, 12.4 + t, 1.5), (0, -.2, 16.0 + t, 1.4), of, tone=-.2); s.egg((0, -1.8, 14.2 + t), (3.4, 2.4, 1.9), of, tone=-.3)
    if arms:
        for k in (-1, 1): s.group(b, .3); o.sleeve(k, (k * 4.8, 0, 12.8 + t, 1.15), (k * 7.0, 1.4, 9.6 + .7 * t, .95), (k * 6.4, 5.6, 7.8 + .6 * t, .9), of, tone=.25)
        s.group(b, .3); [s.at(o.wrist(k)).egg((k * 6.3, 6.6, 7.6 + .6 * t), (1.45, 1.4, 1.45), of, tone=.5) for k in (-1, 1)]
    return (6.3, 7.4, 7.6 + .6 * t)


def sword(o, p, of='rust', long=9.6): X, Y, Z = p; f = o.grip(1); s = o.s; s.group(f, .2); s.limb((X, Y, Z - 1.2, .7), (X, Y + .3, Z + 1.4, .7), 'leather', tone=.3); s.limb((X - 2.0, Y + .3, Z + 1.7, .6), (X + 2.0, Y + .3, Z + 1.7, .6), of, tone=.0); s.group(f, .2); s.limb((X, Y + .5, Z + 1.8, 1.0), (X + 2.0, Y + 3.0, Z + long, .5), of, tone=.7)
def axe(o, p): f, (X, Y, Z) = staff(o, p, up=7.6, down=3.0); s = o.s; s.group(f, .2); s.egg((X + 1.9, Y, Z - 1.4), (2.5, .8, 2.7), 'steel', tone=.4); s.egg((X + 4.9, Y, Z - 1.4), (2.0, 2.0, 3.6), 'steel', op=CUT, k=.1) if False else None
def pickaxe(o, p): f, (X, Y, Z) = staff(o, (p[0] + .6, p[1], p[2]), up=8.6, down=3.0); s = o.s; s.group(f, .2); s.bent((X - 4.8, Y, Z - 1.6, .4), (X, Y, Z + 1.2, 1.3), (X + 4.8, Y, Z - 1.6, .4), 'steel', tone=.5)


def rattler(o, D):
    """The plain one."""
    s, b, h_ = o.s, o.body, o.head; D.update(scarf=RED, cloth=RUSTS); p = frame(o); s.group(b, .5); s.turned((0, 0, 0), [(3.4, 4.8), (4.8, 4.6), (6.6, 4.2)], 'cloth', tone=-.2, tex=folds(5, .8, 7)); skull(o); v = o.wave(0, 1.2); s.group(b, .5); s.ring((0, .6, 14.0), 4.0, 1.5, 'scarf', tone=.3); s.group(b, .3); s.bent((-2.6, 3.4, 13.2, 1.2), (-3.6, 4.8, 10.6, 1.3), (-3.2 + v, 5.0, 8.0, .6), 'scarf', tone=.4); sword(o, p)


def candle(o, D):
    """A dead miner's bones, the candle still lit."""
    s, b, h_ = o.s, o.body, o.head; D.update(wax=WAX, fire=EMB, cloth=BLUEC); p = frame(o); s.group(b, .5); s.turned((0, 0, 0), [(2.6, 5.4), (4.6, 5.0), (7.2, 4.4)], 'cloth', tone=-.1, tex=folds(5, .8, 7)); s.group(b, .3); [s.bent((k * 2.6, 3.0, 7.0, .8), (k * 3.0, 3.6, 10.0, .8), (k * 3.4, .6, 13.6, .8), 'cloth', tone=.4) for k in (-1, 1)]; skull(o)
    s.group(h_, .8); s.egg((0, -.4, 4.4), (6.4, 6.0, 3.4), 'wax', tone=.0); [s.bent((x, y, 4.6, 1.5), (x * 1.06, y + .5, 2.6, 1.3), (x * 1.08, y + .5, z, .9), 'wax', tone=t) for x, y, z, t in ((-4.6, 3.6, .6, .3), (4.8, 3.2, -.6, -.2), (.4, 5.4, 2.4, .2), (-6.0, -1.0, -.4, .1), (6.0, -1.2, .8, -.3))]; s.group(h_, .3); s.turned((0, -.2, 6.6), [(0, 2.8), (1.2, 2.2), (4.4, 2.0)], 'wax', tone=.3); s.group(h_, .1); s.egg((0, -.1, 13.2), (1.4, 1.2, 2.4), 'fire', tone=.9); pickaxe(o, p); o.shines = ('fire',)


def guard(o, D):
    """It was told to stand here, and nobody told it to stop."""
    s, b, h_ = o.s, o.body, o.head; D.update(plate=G.IRON, plume=RED, cloth=RED, bronze=IRON, wood=WOOD); p = frame(o, of='bone'); s.group(b, .5); s.turned((0, 0, 0), [(3.0, 5.0), (5.0, 4.7), (7.0, 4.2)], 'cloth', tone=-.5, tex=folds(5, .9, 7)); skull(o); s.group(h_, .5); s.egg((0, -.6, 2.8), (7.3, 7.0, 5.4), 'plate', tone=.0); s.egg((0, 7.8, -1.6), (6.6, 6.0, 5.0), 'plate', op=CUT, k=.2); s.group(h_, .2); s.ring((0, -.4, 3.2), 7.2, .7, 'plate', tone=.9); s.group(h_, .2); s.limb((0, 6.9, 4.0, .8), (0, 7.4, .2, .6), 'plate', tone=.8)
    X, Y, Z = p; f = o.grip(-1); s.group(f, .3); s.disc((-X + .2, Y + 2.2, Z + 1.6), 5.6, .8, 'wood', pitch=78, yaw=-10, hang=.8, tone=.0); s.group(f, .15); s.ring((-X + .2, Y + 3.0, Z + 1.7), 5.2, .7, 'plate', pitch=78, yaw=-10, tone=.3); s.group(f, .2); s.egg((-X + .2, Y + 3.8, Z + 1.7), (1.6, 1.2, 1.6), 'plate', tone=.7); axe(o, p)


def archer(o, D):
    """It keeps away, and shoots what it can spare: ribs."""
    s, b, h_ = o.s, o.body, o.head; D.update(hood=BLUEC, bow=RUSTS); p = frame(o); skull(o); v = o.wave(0, 1.0); s.group(h_, .9); s.egg((0, -1.0, 1.4), (7.5, 7.0, 6.6), 'hood', tone=.0, tex=folds(6, .7, 9)); s.egg((0, 7.2, -1.4), (6.0, 6.0, 5.6), 'hood', op=CUT, k=.4); s.group(h_, .4); s.bent((0, -3.4, 5.6, 2.8), (0, -6.4, 7.0, 1.8), (.8 + v, -9.4, 6.0, .5), 'hood', tone=.2); s.group(b, .9); s.turned((0, -.5, 0), [(10.0, 6.6), (12.4, 5.8), (14.4, 3.6)], 'hood', tone=-.2, tex=folds(6, .8, 9)); s.egg((0, 8.2, 10.6), (4.0, 5.2, 5.0), 'hood', op=CUT, k=.4)
    X, Y, Z = p; f = o.grip(1); s.group(f, .2); s.bent((X - 1.0, Y + 1.0, Z - 6.0, .5), (X + 2.6, Y + 1.6, Z + 1.0, 1.0), (X - 1.0, Y + 1.0, Z + 8.0, .5), 'bow', tone=.5); s.group(f, .1); s.limb((X - 1.0, Y + 1.0, Z - 6.0, .3), (X - 1.0, Y + 1.0, Z + 8.0, .3), 'bone', tone=.8); s.group(b, .3); s.limb((-3.4, -4.4, 7.6, 1.5), (-5.0, -4.8, 13.4, 1.6), 'leather', tone=.2); [s.limb((-5.0 + q, -4.8, 13.4, .35), (-5.4 + 1.3 * q, -5.0, 16.4, .5), 'bone', tone=.5) for q in (-.8, .5)]


def nocked(o):
    """A rib on the string, and the string drawn back to the other hand."""
    s = o.s; f = o.grip(1); X, Y, Z = HELD[1]; s.group(f, .1); s.limb((X - 5.4, Y + 1.0, Z + 1.0, .5), (X + 6.4, Y + 1.0, Z + 1.0, .45), 'bone', tone=.9); s.group(f, .1); s.egg((X + 7.0, Y + 1.0, Z + 1.0), (1.3, .7, 1.0), 'bone', tone=.7)


def hexer(o, D):
    """It calls the others up again, so it is the one to get first."""
    s, b, h_ = o.s, o.body, o.head; D.update(robe=ROYAL, gem=TEALG, gold=BRASS); s.group(b, 2.0); v = o.wave(0, .8); s.turned((0, 0, 0), [(.6, 7.0), (2.4, 6.6), (8.0, 5.0), (12.0, 4.6), (14.2, 3.0)], 'robe', tone=-.1, tex=folds(7, 1.1, 11))
    for k in (-1, 1): s.group(b, .8); o.sleeve(k, (k * 4.2, 0, 12.6, 2.0), (k * 7.2, 1.4, 9.8, 2.2), (k * 6.6, 5.4, 8.4, 2.3), 'robe', tone=.1)
    s.group(b, .3); [s.at(o.wrist(k)).egg((k * 6.4, 7.0, 8.2), (1.5, 1.5, 1.5), 'bone', tone=.5) for k in (-1, 1)]; s.group(b, .3); s.egg((0, 4.6, 10.8), (1.5, .9, 1.7), 'gem', tone=.8); s.group(b, .2); s.ring((0, .1, 13.0), 4.0, .8, 'gold', tone=.4); skull(o); s.group(h_, .3); s.turned((0, -.4, 4.2), [(0, 6.2), (1.5, 6.3)], 'gold', tone=.1); [(s.group(h_, .2), s.limb((6.0 * math.sin(a), -.4 + 5.8 * math.cos(a), 5.4, 1.1), (6.4 * math.sin(a), -.4 + 6.1 * math.cos(a), 8.4, .4), 'gold', tone=.4 + .4 * math.cos(a))) for a in np.linspace(0, 2 * math.pi, 8)[:-1]]
    f, (X, Y, Z) = staff(o, (6.4, 7.4, 8.2), up=11.0, down=7.6); s.group(f, .2); [s.bent((X, Y, Z - .6, .6), (X + k * 2.4, Y, Z + 1.2, .6), (X + k * 1.4, Y, Z + 4.0, .35), 'gold', tone=.6) for k in (-1, 1)]; s.group(f, .1); s.egg((X, Y + .5, Z + 2.0), (1.4, 1.3, 1.7), 'gem', tone=.9); o.shines = ('gem',)


def shroud(o, D):
    """Wrapped to the eyes. The loose end is its arm."""
    s, b, h_ = o.s, o.body, o.head; D.update(linen=LINEN, gold=BRASS); wrap = lambda m=.36, q=.12: (lambda p, n, a: np.where(np.mod(p[:, 2] * m + q * p[:, 0] + .05 * p[:, 1], 1.0) < .34, -2.0, .25)); boots(o, 2.8, 1.5, 'linen', (2.2, 3.3, 1.7), 'linen', 5.4, 2.0, tone=.0); s.group(b, 1.6); s.turned((0, 0, 0), [(3.0, 5.2), (6.0, 5.4), (10.0, 5.2), (13.0, 3.6)], 'linen', tone=-.1, tex=wrap())
    for k in (-1, 1): s.group(b, .8); o.sleeve(k, (k * 4.4, 0, 11.8, 1.9), (k * 7.2, 2.0, 9.6, 1.8), (k * 6.4, 6.6, 9.2, 1.6), 'linen', tone=.1, tex=wrap(.5, .2)); s.group(b, .5); s.at(o.wrist(k)).egg((k * 6.3, 7.8, 9.2), (1.7, 1.6, 1.6), 'linen', tone=.4)
    s.group(h_, 1.0); s.egg((0, 0, .6), (6.8, 6.5, 6.4), 'linen', tone=.1, tex=wrap(.40, -.12)); s.group(h_, .1); s.egg((0, 4.6, .4), (5.0, 2.7, 1.9), 'pit', tone=-1); face(o, h_, x=2.5, y=7.0, z=.2, brow=False, mouth=False); v = o.wave(0, 1.6)
    f = o.grip(1); s.group(f, .4); s.bent((6.4, 7.6, 8.4, 1.3), (9.6, 8.6, 5.6, 1.4), (12.4 + v, 6.4, 1.6, .9), 'linen', tone=.3, tex=wrap(.5, .3)); s.group(h_, .4); s.bent((-4.6, -4.6, 4.4, 1.3), (-8.6, -6.4, 3.6, 1.4), (-11.0 + v, -6.8, .4, .6), 'linen', tone=.2); s.group(b, .2); s.ring((0, .2, 13.4), 3.9, .9, 'gold', tone=.3); s.egg((0, 4.2, 12.6), (1.4, .9, 1.4), 'gem', tone=.6); D.update(gem=TEALG)


def trident(o, p, how='up'):
    """Three prongs on a pole. up: held upright; aim: over the shoulder, its point at whoever is before it; thrust: low, at the end of the arm; none: thrown."""
    if how == 'none': return
    X, Y, Z = p; f = o.grip(1); s = o.s; a, b, side = dict(up=((X + .4, Y + .8, Z - 5.8), (X + 1.0, Y + .8, Z + 7.6), (1, 0, 0)), aim=((X, Y - 9.0, Z + 1.6), (X - .8, Y + 6.4, Z + 1.0), (1, 0, 0)), thrust=((X, Y - 8.0, Z + 1.2), (X - .6, Y + 6.8, Z - .4), (1, 0, 0)))[how]
    a, b, side = (np.array(q, float) for q in (a, b, side)); u = (b - a) / np.linalg.norm(b - a); s.group(f, .3); s.limb((*a, .7), (*b, .75), 'wood', tone=.1); s.group(f, .2); [s.bent((*b, .7), (*(b + side * q * 2.3 + u * 1.0), .7), (*(b + side * q * 2.4 + u * 5.2), .35), 'iron', tone=.8) for q in (-1, 1)]; s.limb((*b, .7), (*(b + u * 6.4), .35), 'iron', tone=1.0)


def drowned(o, D):
    """A sailor who came back up. Under the weed there are two lights."""
    s, b, h_ = o.s, o.body, o.head; D.update(skin=SEA, hand=SEA, cloth=COAT, cloth2=BROWN, weed=WEED, barn=BONE, gold=BRASS, coral=CORAL); p = trunk(o, 'cloth', wide=1.04, belt=True); s.group(b, .3); [s.egg((0, 5.4 + .1 * i, 11.4 - 2.4 * i), (.7, .5, .7), 'gold', tone=.6) for i in range(2)]; [(s.group(b, .2), s.egg(q, (1.0, .9, .9), 'barn', tone=.3)) for q in ((-4.8, 3.6, 5.0), (4.6, 2.6, 10.6), (-3.6, 3.8, 10.8))]
    s.group(h_, 1.0); s.egg((0, 0, 0), (6.7, 6.2, 5.8), 'skin', tone=.0); s.egg((0, 1.8, -3.0), (5.6, 5.0, 3.2), 'skin', tone=.1); s.group(h_, .1); s.egg((0, 4.8, .6), (5.6, 2.2, 2.4), 'pit', tone=-1); face(o, h_, x=2.7, y=7.2, z=.4, brow=False, mouth=False); v = o.wave(0, 1.0)
    s.group(h_, .7); s.egg((0, -.8, 2.6), (7.3, 7.0, 5.0), 'weed', tone=-.1, tex=folds(9, .9, 12))
    for a, l, w in ((-2.7, 10.4, 1.7), (-2.0, 9.6, 1.8), (-1.25, 9.0, 1.7), (-.62, 5.2, 1.4), (.0, 3.2, 1.3), (.60, 6.0, 1.5), (1.25, 9.6, 1.7), (2.0, 9.0, 1.8), (2.7, 10.6, 1.7), (3.14, 10.0, 1.8)): x, y = 6.9 * math.sin(a), -.6 + 6.9 * math.cos(a); s.group(h_, .4); s.bent((x * .8, y * .8, 4.6, w), (x * 1.04, y * 1.04, 4.0 - l * .45, w), (x * 1.04 + v * .5, y * 1.02, 4.4 - l, .5), 'weed', tone=.3 * math.cos(a * 3))
    s.group(h_, .2); s.egg((-4.4, 2.6, 6.2), (1.7, 1.6, 1.2), 'coral', tone=.4); trident(o, p, getattr(o, 'tool', 'up'))


KINDS = dict(rattler=rattler, candle=candle, guard=guard, archer=archer, hexer=hexer, shroud=shroud, drowned=drowned)
def one(way='front', kind='rattler', pose=None, size=None, tool='up'):
    size = size or dict(shroud=.90, drowned=.90).get(kind, .95); o = One(way, (0, 2.0, 17.6 if kind not in ('shroud', 'drowned') else 15.8), pose=pose, size=size, big=.94 if kind not in ('shroud', 'drowned') else 1.0, nod=-8); o.glows = .16; o.lit = []; o.tool = tool
    D = dict(bone=BONES, pit=PIT, dark=PIT, leather=LEATH, steel=STEEL, rust=RUSTS, wood=WOOD, iron=G.IRON, brass=BRASS, foot=LEATH); turned(o, pose); KINDS[kind](o, D); (nocked(o) if kind == 'archer' and getattr(pose, 'nocked', False) else None); return o, D
def turned(o, pose):
    """What a hand holds goes round it, as a blow does (Pose has it upright): pose.turns says how far for each hand, as (pitch, yaw, roll) in degrees."""
    turns = getattr(pose, 'turns', None); plain = o.grip
    if not turns: return
    def grip(m):
        if m not in turns: return plain(m)
        at = np.asarray(HELD[m], float); R = turn(pitch=turns[m][0], yaw=turns[m][1], roll=turns[m][2]); return Frame(at=np.asarray(o.moved[m], float) + at - R @ at, axes=R, within=o.body)
    o.grip = grip
HELD = {1: (6.3, 7.4, 7.6), -1: (-6.3, 6.6, 7.6)}
import sculpt as S_
def look(way='front', **k):
    o, D = one(way, **k); im = aslant.lit(o, o.draw(dict(D)))
    if k.get('kind', 'rattler') in ('rattler', 'candle', 'guard', 'archer'):                                           # the gaps between its ribs, a row each: laid where the chest is seen, and only on bone
        white = {tuple(int(v) for v in q) for q in D['bone'][1:]}; sgn = -1 if way == 'back' else 1; flat = way in ('front', 'back')
        for z in ((12.2, 10.0, 7.8) if way == 'back' else (9.0, 6.8)):
            row = None
            for x in np.linspace(-3.7, 3.7, 25):
                if abs(x) < .75: continue
                r, c = S_.place(np.asarray(o.body((x, sgn * 3.9 * math.sqrt(1 - (x / 4.6) ** 2), z)), float)); row = r if row is None or not flat else row; q = im.get((row, c))
                if q is not None and tuple(int(v) for v in q[:3]) in white: im[(row, c)] = (94, 74, 84)
    hot = {tuple(int(v) for v in q) for n in getattr(o, 'shines', ()) for q in D[n][3:]} | {L.hx(c) for c in AMB}; return im, {q: im[q] for q in im if tuple(int(v) for v in im[q][:3]) in hot}
