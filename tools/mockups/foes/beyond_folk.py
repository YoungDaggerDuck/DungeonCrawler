# Those of the far lands who go on two legs (milestone 31): first looks, on the little folk's own bones as the dead and the goblins are.
#
#   python3 -W ignore tools/mockups/foes/beyond_folk.py out.png [names]
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math
import numpy as np
import gob as G
from gob import *
from sculpt import CUT, Frame, turn, place

ICE = ramp("1e3a66 2e5c94 4a8cc0 7abce0 aee0f2 dcf6fc ffffff"); FROZE = ramp("1e2c4c 2e4a70 466c92 6a94b2 98bccc cadee4 f4fbfc"); NAVY = ramp("151a34 212a4c 33406a 4c5e8a 7086aa a2b4cc dbe4ec"); FURC = ramp("4a5270 727c9a a0aac0 ccd4de e8edf0 f8fafa ffffff")
MARB = ramp("4a4652 716b74 9c9492 c4bbb0 e2dacb f5f0e2 ffffff"); BROKE = ramp("7a7078 a69c98 d0c6ba ece4d6 fbf7ec ffffff ffffff"); MOSSC = ramp("1e3a26 2e5630 44763a 609848 84b858 b0d67c e4f4b4"); PATINA = ramp("12282e 1e4244 306460 4c8a7c 78b09a b0d4b8 e6f4dc"); BRONZE = ramp("2e1a1c 522e24 80502e b07a3c d8a854 f2d488 fff4cc")
OIL = ramp("3a2818 5e4320 8c682a b8903a d8b452 f0d684 fff4c4"); SEAG = ramp("182c34 264850 3c6a6e 5c908c 8ab4a8 c0d8c6 eef6e6"); WEEDS = ramp("1a2c1e 2a4626 426832 648c3e 90b04c c0d278 eef2b8"); LAMPL = ramp("c87820 e8a030 fcc850 ffe48c fff4c4 fffcec ffffff"); PLUMEC = ramp("3c1020 6a1a2c 9c2c34 cc4a40 ec7a58 fcb488 ffe6cc")
COLD, WARM = ("#f0ffff", "#a4f4ff", "#5cd0f4", "#2c88c8"), ("#fff6c0", "#ffd257", "#ffc03c", "#e8842a")


def lights(o, h_, x=2.7, y=7.0, z=.2, tones=WARM, big=False):
    """Two small lights in the dark of a face, the farther one a pixel broad from a side."""
    for k in dict(front=(-1, 1), side=(-1, 1), west=(-1, 1), back=())[o.way]:
        far = o.way != 'front' and (k > 0) == (o.way == 'side'); u = .55 / o.size_ if hasattr(o, 'size_') else .55
        if far: o.at(h_, (k * x - u * k, y, z + u), tones[1]); o.at(h_, (k * x - u * k, y, z - u), tones[3]); continue
        for a, q, c in ((-u, u, tones[0]), (u, u, tones[1]), (-u, -u, tones[2]), (u, -u, tones[3])): o.at(h_, (k * x + a, y, z + q), c)



def crystal(s, a, b, r, of='ice', tone=.2): s.limb((*a, r), (*b, r * .22), of, tone=tone)


def frostbound(o, D):
    """Frostbound: somebody the winter took standing. One arm has gone into a block of ice, and he carries it as a shield; his beard would break if he spoke."""
    s, b, h_ = o.s, o.body, o.head; D.update(cloth=NAVY, cloth2=BROWN, foot=FROZE, fur=FURC, ice=ICE, rime=ramp('5a6e98 86a0c4 b4cce2 dcebf4 f4fbfe ffffff ffffff'), clear=ramp('183464 24508c 347ab8 5aa6dc 92d2f2 c8eefc ffffff'), skin=FROZE, hand=FROZE, iron=IRON, wood=WOOD, steel=STEEL); p = trunk(o, 'cloth', wide=1.06); X, Y, Z = p
    s.group(b, .8); s.turned((0, 0, 0), [(2.2, 7.0), (3.8, 6.9)], 'fur', tone=.1, tex=folds(9, .9, 8)); s.group(b, .8); s.ring((0, -.2, 12.6), 4.4, 2.0, 'fur', tone=.2)
    s.group(h_, 1.0); s.egg((0, 0, 0), (6.7, 6.2, 5.9), 'skin'); s.group(h_, .1); s.egg((0, 4.9, .6), (5.4, 2.0, 2.0), 'dark', tone=-.6); lights(o, h_, 2.6, 7.0, .5, COLD)
    s.group(h_, .6); s.egg((0, -.5, 2.8), (7.2, 6.9, 5.4), 'iron', tone=.0); s.egg((0, 7.6, -1.9), (7.4, 5.0, 4.6), 'iron', op=CUT, k=.2); s.group(h_, .3); s.ring((0, -.2, 2.3), 7.0, 1.35, 'fur', tone=.3, tex=lambda p_, n, a: np.where(np.sin(np.arctan2(p_[:, 0], p_[:, 1] + .01) * 12) > .3, -.9, .2)); s.group(h_, .3); s.bent((0, 6.2, 4.0, 1.0), (0, 1.0, 9.4, 1.1), (0, -6.4, 4.4, .9), 'iron', tone=.5)
    for k in (-1, 1): s.group(h_, .25); s.bent((k * 6.4, -.6, 5.0, 1.5), (k * 9.6, -.8, 6.8, 1.2), (k * 9.8, -.4, 10.6, .35), 'ice', tone=.3)
    # beard and brows of ice
    for x, l, t in ((-4.4, 5.0, .0), (-2.6, 7.2, .3), (-.8, 8.4, .1), (1.0, 7.8, .5), (2.8, 6.4, .2), (4.5, 4.6, -.2)): s.group(h_, .2); s.limb((x, 5.9 - .12 * abs(x), -1.9, 1.5), (x * .80, 6.9 - .1 * abs(x), -1.9 - .8 * l, .35), 'rime', tone=t)
    # the arm in the ice, ice on his shoulders and feet
    f = o.wrist(-1); c = Frame((-X - 3.6, Y - 1.4, Z + 1.4), turn(yaw=-24, roll=-6), within=f)
    for x, y, z, a_, b_, c_, r, t in ((0, 0, 0, 3.0, 2.4, 5.4, 0, .1), (-2.6, -.4, 1.2, 2.0, 1.8, 4.6, -16, .5), (2.5, .2, -.6, 1.9, 1.8, 4.2, 14, -.3), (.6, .8, 4.6, 1.5, 1.4, 3.6, 8, .5), (-1.4, .4, -4.0, 1.9, 1.7, 2.4, 20, -.2)): s.group(c, .12); s.box((x, y, z), (a_, b_, c_), 'clear', soft=.5, roll=r, yaw=12 * r / 16, tone=t)
    s.group(c, .1); s.egg((.2, 2.2, -.6), (1.5, .8, 1.6), 'hand', tone=-.6)
    for x, y, z, dx, dz, r in ((-5.4, -.6, 12.4, -2.0, 4.4, 1.8), (-3.6, -2.6, 13.0, -.8, 5.6, 1.6), (5.2, -1.0, 12.4, 1.6, 3.4, 1.6), (3.4, -3.0, 12.6, 1.0, 4.4, 1.4)): s.group(b, .2); crystal(s, (x, y, z), (x + dx, y - .8, z + dz), r)
    f, _ = staff(o, p, up=7.8, down=3.4); s.group(f, .2); s.egg((X + 2.2, Y, Z + 5.6), (3.0, .8, 3.1), 'steel', tone=.4); s.egg((X + 5.6, Y, Z + 5.6), (2.2, 2.2, 3.2), 'steel', op=CUT, k=.1); s.group(f, .2); s.limb((X + 1.6, Y + .4, Z + 3.0, .9), (X + 1.4, Y + .4, Z - .6, .25), 'ice', tone=.5)
    o.hot = ('#f0ffff', '#a4f4ff', '#5cd0f4')


def halfface(o, D):
    """Halfface: a soldier of marble who has got down from his plinth. Half his face has gone, and there is a light in the hollow of it; one arm ends at the elbow. He throws his own head when he is angry, and it finds its way back."""
    s, b, h_ = o.s, o.body, o.head; D.update(marble=MARB, pale=ramp("5c5660 86808a b0a8a6 d6cec2 f0eada fcfaf0 ffffff"), deep=ramp("2c2a38 454252 625e6c 84808a a8a4a6 ccc8c2 eeeade"), broke=BROKE, moss=MOSSC, hand=MARB, foot=MARB, gold=BRASS); D['leather'] = MARB; X, Y, Z = 7.0, 7.0, 7.6
    pleats = lambda p_, n, a: np.where(np.sin(np.arctan2(p_[:, 0], p_[:, 1] + .01) * 9) > .4, -1.2, .1)
    boots(o, 2.9, 1.4, 'foot', (2.5, 3.5, 1.9), 'marble', 5.4, 2.3); s.group(b, .7); s.turned((0, 0, 0), [(2.8, 6.6), (5.0, 6.0), (7.4, 5.0)], 'deep', tex=pleats, tone=.2); s.group(b, 1.0); s.turned((0, 0, 0), [(7.0, 4.9), (10.0, 5.4), (12.4, 5.2), (13.8, 3.6)], 'marble', tone=.3)
    s.group(b, .35); s.ring((0, .1, 7.4), 5.1, .9, 'deep', tone=.4); s.group(b, .5); [s.egg((k * 2.3, 4.3, 11.0), (2.2, 1.3, 1.6), 'marble', tone=.6) for k in (-1, 1)]
    # a cloak of stone off one shoulder and down his back
    s.group(b, .5); s.egg((0, -3.6, 8.4), (5.6, 2.3, 6.6), 'deep', tone=.1, tex=lambda p_, n, a: np.where(np.sin(p_[:, 0] * 1.7) > .3, -1.1, .1)); s.group(b, .4); s.bent((-5.2, .6, 13.0, 2.2), (-2.0, 4.8, 12.6, 1.5), (3.8, 2.8, 13.6, 1.3), 'deep', tone=.5); s.group(b, .2); s.egg((-4.4, 3.0, 13.2), (1.4, 1.2, 1.4), 'gold', tone=.5)
    o.sleeve(1, (4.8, 0, 12.0, 2.3), (7.8, 1.4, 9.4, 1.9), (7.0, 5.8, 7.8, 1.7), 'marble', tone=.2); s.group(o.wrist(1), .6); s.egg((7.0, 6.9, 7.6), (1.9, 1.8, 1.8), 'hand', tone=.5); o.sleeve(-1, (-4.8, 0, 12.0, 2.4), (-7.0, .8, 10.2, 2.1), (-8.0, 2.4, 8.4, 2.0), 'marble', tone=.1); s.group(o.wrist(-1), .12); s.egg((-8.4, 3.2, 7.4), (1.7, 1.6, 1.0), 'broke', tone=.6, roll=-30)
    s.group(b, .4); s.egg((5.0, -.8, 13.9), (2.3, 2.0, .9), 'moss', tone=.3); s.egg((5.9, 1.4, 12.6), (1.4, 1.2, 1.4), 'moss', tone=.1); s.egg((-3.4, -4.8, 12.6), (2.0, 1.6, 1.4), 'moss', tone=.2)
    # the head: curls in two rows, a wreath, a straight nose, and the half that has gone
    s.group(h_, 1.2); s.egg((0, 0, .2), (6.5, 6.1, 6.1), 'pale'); s.egg((0, 3.0, -3.4), (4.0, 3.2, 2.7), 'pale', tone=.1); s.group(h_, .35); s.limb((-.3, 6.0, 1.6, .9), (-.3, 7.0, -1.6, 1.2), 'pale', tone=.9); s.group(h_, .12); s.egg((-2.7, 5.1, .4), (1.9, 1.5, 1.2), 'deep', tone=-.6); s.group(h_, .12); s.egg((3.6, 4.6, -.6), (3.3, 3.0, 3.9), 'broke', tone=-.2, roll=-10); s.group(h_, .1); s.egg((3.5, 6.0, -.4), (2.5, 2.3, 3.1), 'dark', tone=-1, roll=-10)
    for j, (z, r, n, q) in enumerate(((3.4, 6.0, 11, 1.9), (5.8, 4.2, 8, 1.8))):
        for i in range(n): t = (i + .5 * j) * 2 * math.pi / n; s.group(h_, .25); s.egg((math.sin(t) * r, math.cos(t) * r * .92 - .3, z), (q, q, q * .9), 'pale', tone=-.3 + .6 * ((i + j) % 2))
    s.group(h_, .3); s.egg((0, -.3, 6.9), (2.6, 2.4, 1.3), 'pale', tone=.2)
    for k in (-1, 1): s.group(h_, .15); s.bent((k * 1.4, 6.6, 3.6, .9), (k * 5.8, 4.4, 5.0, 1.1), (k * 7.0, -1.4, 4.8, .7), 'gold', tone=.3)
    way = o.way
    for k in dict(front=(-1, 1), side=(-1, 1), west=(-1, 1), back=())[way]:
        if k < 0: [o.at(h_, (-2.7 + a_, 6.6, .4 + q), t) for a_, q, t in ((-.5, .5, WARM[1]), (.5, .5, WARM[0]), (-.5, -.5, WARM[3]), (.5, -.5, WARM[2]))]
        else: [o.at(h_, (3.4 + a_, 7.9, -.2 + q), t) for a_, q, t in ((-.5, .5, WARM[0]), (.5, .5, WARM[1]), (-.5, -.5, WARM[2]), (.5, -.5, WARM[3]))]
    f = o.grip(1); s.group(f, .2); s.limb((X, Y, Z - 1.8, .9), (X, Y + .3, Z + 1.6, .9), 'deep', tone=.2); s.limb((X - 2.4, Y + .3, Z + 2.0, .85), (X + 2.4, Y + .3, Z + 2.0, .85), 'marble', tone=.5); s.group(f, .2); s.box((X + .8, Y + 1.0, Z + 6.2), (1.6, .8, 4.2), 'pale', soft=.5, roll=8, pitch=-10, tone=.3); s.group(f, .1); s.egg((X + 1.5, Y + 1.8, Z + 10.2), (1.6, .8, .9), 'broke', roll=36, tone=.6)
    o.hot = WARM[:3]


def centurion(o, D):
    """The Centurion: bronze gone green, hollow, and full of sand and light. His shield is a door that somebody once locked behind him."""
    s, b, h_ = o.s, o.body, o.head; D.update(green=PATINA, bronze=BRONZE, plume=PLUMEC, sand=ramp("6a4438 98704c c49c68 e4c48c f6e2b4 fff4d8 ffffff"), hand=PATINA, foot=BRONZE, cloth2=PATINA, leather=BRONZE); plate = lambda p_, n, a: np.where(np.mod(p_[:, 2] + .4 * np.cos(p_[:, 0] * .5), 2.9) < .55, -1.1, .15); p = trunk(o, 'green', wide=1.12, tall=1.2, tex=plate, legs='green', belt=False); X, Y, Z = p
    # a skirt of straps with bronze ends, a girdle, the breast plate's edge, shoulders in three plates
    for i in range(11): t = i * 2 * math.pi / 11; x, y = math.sin(t), math.cos(t); s.group(b, .2); s.box((x * 6.7, y * 6.3, 4.4), (1.55, .8, 2.9), 'green', soft=.5, yaw=math.degrees(t), pitch=-10, tone=.1 - .3 * (i % 2)); s.group(b, .15); s.egg((x * 7.1, y * 6.7, 1.9), (1.3, .9, .8), 'bronze', tone=.4)
    s.group(b, .4); s.ring((0, .1, 7.4), 5.9, 1.2, 'bronze', tone=.3); s.group(b, .3); s.egg((0, 6.0, 7.5), (1.8, 1.0, 1.6), 'bronze', tone=.8)
    for k in (-1, 1): [(s.group(b, .25), s.egg((k * (5.2 + .9 * i), -.2, 13.2 - 1.9 * i), (3.3 - .2 * i, 3.4, 1.7), 'green' if i % 2 else 'bronze', roll=k * (18 + 14 * i), tone=.3)) for i in range(3)]
    # helmet: closed, cheeks, a dark slit with the light in it, a crest from side to side
    s.group(h_, 1.0); s.egg((0, 0, .6), (6.7, 6.4, 6.4), 'green', tone=.1); s.egg((0, 2.2, -3.4), (5.0, 4.4, 3.0), 'green', tone=.1); s.group(h_, .1); s.egg((0, 5.2, .5), (5.0, 2.0, 1.5), 'dark', tone=-1); s.egg((0, 6.0, -2.6), (.95, 1.5, 3.0), 'dark', tone=-1); lights(o, h_, 2.5, 7.0, .5, WARM)
    s.group(h_, .3); s.ring((0, -.1, 2.9), 6.7, 1.0, 'bronze', tone=.5); [(s.group(h_, .3), s.egg((k * 3.9, 4.9, -3.6), (2.1, 1.5, 2.9), 'bronze', roll=k * 12, tone=.3)) for k in (-1, 1)]; s.group(h_, .3); s.box((0, -.6, 7.4), (6.0, 1.3, 1.1), 'bronze', soft=.5, tone=.3)
    s.group(h_, .4); s.egg((0, -.8, 8.6), (8.6, 1.7, 5.0), 'plume', tone=.1, tex=lambda p_, n, a: np.where(np.sin(np.arctan2(p_[:, 0], p_[:, 2] + 4.0) * 17) > .2, -1.0, .3)); s.egg((0, -.8, 4.4), (10, 4, 4.0), 'plume', op=CUT, k=.2)
    # sand that runs out of him where a plate has gone
    s.group(b, .2); s.egg((3.4, 4.4, 10.2), (1.3, .9, 1.0), 'dark', tone=-.6); s.group(b, .15); s.bent((3.4, 5.2, 9.8, .7), (3.9, 6.6, 7.2, .55), (4.0, 7.2, 2.4, .5), 'sand', tone=.6); s.group(b, .2); s.egg((4.4, 8.0, .6), (2.0, 1.4, .8), 'sand', tone=.5)
    # the shield: tall, curved, a door with a ring for a handle; the spear
    f = o.grip(-1); s.group(f, .3); s.box((-X - .8, Y + 2.0, Z + 1.6), (4.9, 1.1, 7.6), 'green', soft=.9, pitch=-6, yaw=-14, tone=.0, tex=lambda p_, n, a: np.where((np.abs(np.mod(p_[:, 2] + 30, 5.0)) < .6), -1.0, .1)); s.group(f, .15); s.ring((-X - .6, Y + 3.4, Z + 1.6), 2.0, .6, 'bronze', pitch=84, yaw=-14, tone=.7)
    for dx, dz, w_, h__ in ((0, 7.4, 5.0, .9), (0, -7.4, 5.0, .9), (-4.8, 0, .9, 7.6), (4.8, 0, .9, 7.6)): s.group(f, .15); s.box((-X - .8 + dx * .97, Y + 2.5 + .24 * dx * 1.0, Z + 1.6 + dz), (w_, .9, h__), 'bronze', soft=.4, pitch=-6, yaw=-14, tone=.4)
    f, _ = staff(o, p, of='bronze', up=13.4, down=7.0); s.group(f, .15); s.limb((X + 1.0, Y + .8, Z + 12.6, 1.6), (X + 1.1, Y + .8, Z + 19.0, .25), 'bronze', tone=.9); s.group(f, .15); s.egg((X + 1.0, Y + .8, Z + 12.2), (2.0, 1.0, .8), 'green', tone=.3)
    o.hot = WARM[:3]


def keeper(o, D):
    """The Drowned Keeper: he kept the light and the sea kept him. Oilskins, a beard of weed, and the lamp of his tower in his hand, still burning."""
    s, b, h_ = o.s, o.body, o.head; D.update(oil=OIL, skin=SEAG, hand=SEAG, foot=BROWN, cloth2=NAVY, weed=WEEDS, barn=BONE, brass=BRASS, lamp=LAMPL, iron=IRON, rope=STRAW); D['leather'] = BROWN; p = trunk(o, 'oil', wide=1.14, tall=.6, hem=1.6); X, Y, Z = p; v = o.wave(0, 1.0)
    s.group(b, .25); s.bent((0, 6.2, 3.0, .7), (0, 6.0, 7.6, .7), (0, 4.4, 12.0, .7), 'oil', tone=-1.2); [(s.group(b, .15), s.egg((1.6, 6.0 - .35 * i, 3.6 + 2.7 * i), (.9, .6, .9), 'brass', tone=.7)) for i in range(3)]; s.group(b, .5); s.ring((0, -.1, 12.6), 4.6, 1.5, 'oil', tone=.4)
    for x, y, z, r in ((-5.6, 2.6, 4.4, 1.3), (-4.6, 3.8, 6.4, .9), (5.4, 2.4, 9.6, 1.1), (4.6, -4.2, 5.0, 1.2), (-4.4, -4.0, 9.0, 1.1), (-6.4, .6, 11.6, 1.0)): s.group(b, .2); s.egg((x, y, z), (r, r, r * .9), 'barn', tone=.3); s.egg((x * 1.05, y * 1.05, z + r * .7), (r * .45, r * .45, r * .4), 'dark', tone=0)
    s.group(h_, 1.0); s.egg((0, 0, 0), (6.6, 6.2, 5.9), 'skin'); s.group(h_, .6); s.egg((0, 6.6, -1.2), (1.7, 2.0, 1.5), 'skin', tone=.6); s.group(h_, .1); s.egg((0, 4.7, 1.0), (5.3, 2.0, 1.7), 'dark', tone=-.8); lights(o, h_, 2.6, 6.9, .9, COLD)
    # the hat: a deep crown, a brim that is long at the back
    s.group(h_, .6); s.egg((0, -.4, 4.0), (6.4, 6.2, 4.6), 'oil', tone=.2); s.group(h_, .4); s.disc((0, -1.6, 2.9), 9.2, .9, 'oil', hang=1.9, tone=.1, pitch=-9, narrow=1.05); s.group(h_, .3); s.bent((-3.0, 2.0, 7.4, 1.2), (1.0, 1.0, 9.0, 1.3), (5.0, -2.4, 6.6, .9), 'weed', tone=.3)
    for x, l, t in ((-5.2, 5.6, .0), (-3.5, 8.6, .3), (-1.8, 10.6, -.1), (0, 11.6, .4), (1.8, 10.2, .0), (3.5, 8.8, .3), (5.2, 6.0, -.2)): s.group(h_, .35); s.bent((x, 5.4 - .16 * abs(x), -2.2, 1.6), (x * 1.04, 7.0 - .2 * abs(x), -2.6 - l * .5, 1.6), (x * .96 + v * .5, 6.6 - .2 * abs(x), -2.4 - l, .45), 'weed', tone=t)
    # the lamp of the tower on its hook: ribs of brass, panes that burn, a roof
    f, _ = staff(o, p, of='iron', up=14.0, down=7.6); s.group(f, .2); s.bent((X + 1.0, Y + .8, Z + 13.6, .7), (X + 3.0, Y + 2.0, Z + 17.4, .7), (X + 5.6, Y + 2.6, Z + 14.6, .6), 'iron', tone=.4); c = Frame((X + 5.6, Y + 2.8, Z + 8.4), within=f)
    s.group(c, .2); s.turned((0, 0, 0), [(-3.6, 2.8), (-1.0, 3.5), (1.8, 3.5), (3.8, 2.6)], 'lamp', tone=1.2); s.group(c, .15); [s.bent((math.sin(t) * 2.9, math.cos(t) * 2.7, -3.8, .5), (math.sin(t) * 3.9, math.cos(t) * 3.6, .4, .5), (math.sin(t) * 2.6, math.cos(t) * 2.4, 4.0, .5), 'brass', tone=.3) for t in np.arange(6) * math.pi / 3 + .5]; s.group(c, .2); s.disc((0, 0, -4.2), 3.5, .9, 'brass', tone=.3); s.group(c, .2); s.turned((0, 0, 3.6), [(0, 3.6), (.9, 3.4), (3.0, 1.2), (4.0, .8)], 'brass', tone=.4)
    s.group(b, .25); s.ring((-6.6, .6, 6.2), 2.9, .8, 'rope', pitch=10, roll=70, tone=.3); s.ring((-6.9, .8, 5.0), 2.9, .8, 'rope', pitch=14, roll=74, tone=.0)
    o.hot = COLD[:3]; o.burns = ('lamp',)


def guest(o, D):
    """The Guest of the marble halls: nobody has ever seen him. He is in the floor: where the polished stone mirrors the hall, he stands in the picture and not in the room. Long white sleeves, a mask without a mouth."""
    s, b, h_ = o.s, o.body, o.head; D.update(white=ramp("3c4470 6470a0 98a6c8 c6d2e6 e6edf6 f8fbff ffffff"), shade=ramp("1c2048 2e3668 4a5890 7484b4 a4b2d4 d2dcee f6faff"), mask=ramp("7c88b0 a8b4d0 d0dae8 ecf2f8 ffffff ffffff ffffff"), gold=BRASS); v = o.wave(0, 1.2); fold = lambda p_, n, a: np.where(np.sin(np.arctan2(p_[:, 0], p_[:, 1] + .01) * 7 + .25 * p_[:, 2]) > .5, -1.1, .1)
    s.group(b, 1.4); s.turned((0, 0, 0), [(.6, 7.8), (4.0, 6.8), (8.6, 5.0), (12.4, 4.8), (14.4, 3.0)], 'white', tex=fold); s.group(b, .4); s.egg((0, 3.4, 9.6), (1.5, 1.8, 6.4), 'shade', tone=.0)
    for k in (-1, 1): s.group(b, 1.0); s.bent((k * 4.4, 0, 12.6, 2.2), (k * 8.4, 2.4, 8.8, 2.4), (k * 8.0 + v * k * .4, 4.6, 2.6, 3.0), 'white', tone=.1, tex=fold); s.group(b, .3); s.egg((k * 8.0 + v * k * .4, 5.0, .8), (2.3, 2.1, .9), 'shade', tone=-.4)
    for i in range(7): t = -1.5 + .5 * i; s.group(b, .4); s.egg((math.sin(t) * 4.4, .6 + math.cos(t) * 3.2, 14.0), (1.5, 1.4, 2.6), 'shade', roll=math.degrees(t) * .6, tone=.6 + .4 * (i % 2))
    s.group(h_, 1.2); s.egg((0, -1.0, .6), (5.8, 5.4, 6.0), 'shade', tone=.3); s.group(h_, .4); s.egg((0, 2.4, -.2), (4.5, 3.9, 5.9), 'mask', tone=.0); s.group(h_, .2); [s.egg((k * 1.9, 5.8, .8), (.75, .8, 1.5), 'dark', tone=-1) for k in (-1, 1)]; s.group(h_, .2); s.egg((0, 5.9, 4.0), (.7, .5, .9), 'gold', tone=.8)
    o.hot = ()


KINDS = dict(guest=(guest, .98, 18.6), frostbound=(frostbound, .92, 16.4), halfface=(halfface, 1.02, 16.8), centurion=(centurion, 1.62, 19.4), keeper=(keeper, 1.55, 17.2))


def one(way='front', kind='frostbound', pose=None):
    make, size, high = KINDS[kind]; big = size > 1.2; o = One(way, (0, 2.0, high), pose=pose, size=size, nod=-8); o.size_ = size; o.hot, o.burns = (), ()
    D = dict(dark=DARK, leather=LEATH, wood=WOOD, steel=STEEL); make(o, D); return o, D


def look(way='front', kind='frostbound', pose=None):
    o, D = one(way, kind, pose); W_, H_, F_ = (64, 70, 54) if o.size_ < 1.2 else (116, 120, 96); im = o.draw(dict(D), canvas=(W_, H_, F_, W_ // 2)); im = im[0] if isinstance(im, tuple) else im
    hot = {L.hx(c) for c in o.hot} | {tuple(int(v) for v in q) for n in o.burns for q in D[n]}; out = {}
    for (r, c), q in im.items():
        light = 0.299 * q[0] + 0.587 * q[1] + 0.114 * q[2]
        if light < 42 and any((r + a, c + b) not in im for a, b in ((-1, 0), (1, 0), (0, -1), (0, 1))): by = 42 / max(light, 8.0); q = tuple(int(min(255, round(v * by))) for v in q[:3])
        out[(r, c)] = tuple(int(v) for v in q[:3])
    return out, {k: q for k, q in out.items() if q in hot}


if __name__ == '__main__':
    from PIL import Image
    Z = 6; rows = []
    for n in sys.argv[2:] or list(KINDS):
        big = KINDS[n][1] > 1.2; W_, H_, F_ = (54, 54, 44) if not big else (84, 84, 70); im = Image.new('RGB', (4 * W_, H_), dict(guest=(44, 48, 92), frostbound=(214, 224, 238), halfface=(186, 172, 148), centurion=(186, 172, 148), keeper=(122, 158, 74))[n]); px = im.load()
        for i, w in enumerate(('front', 'side', 'west', 'back')):
            for (r, c), q in look(w, n)[0].items():
                if 0 <= r + F_ < H_ and 0 <= c + W_ // 2 < W_: px[i * W_ + c + W_ // 2, r + F_] = q
        rows.append(im)
    out = Image.new('RGB', (max(r.width for r in rows), sum(r.height for r in rows)), (40, 44, 52)); y = 0
    for r in rows: out.paste(r, (0, y)); y += r.height
    out.resize((out.width * Z, out.height * Z), 0).save(sys.argv[1]); print(out.size)
