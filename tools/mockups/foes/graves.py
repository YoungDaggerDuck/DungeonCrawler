# The rest of the restless dead (the owner, 31 December 2026: "Love dead miner! Very rare enemy though. / Like lantern keeper", "58-62 good!"): an old miner whose lamp still burns, the keeper of the lantern, the eye that flies; what a mummy leaves, and a trident that stands in the sand. Change none but at his word.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math
import numpy as np
import aslant, little_folk as L, sculpt as S, mossback as M
from little_folk import One, Pose, boots, folds, ramp
from sculpt import CUT, Frame, turn


def hx(c): c = c.lstrip('#'); return tuple(int(c[i:i + 2], 16) for i in (0, 2, 4))
ROOM = (120, 120, 86, 60)
SHIRT = ramp("2e1c34 4c2c44 6e4050 94595a bd7c68 dca882 f4d6ae"); DARKS = ramp("1a0f22 22142c 2c1a38 372244 432b50 50355c 5e4068"); SICK = ramp("3a3a30 5c6040 84904c b0b85c d6d880 f0eeb0 fffce0"); DENIM = ramp("1a2848 263e68 385c8c 5480ae 7ea8cc b0d0e4 e0f0f4"); BEARD = ramp("3a3e4c 5a6068 828a8a acb2a8 d0d4c4 ecece0 ffffff"); YELLOW = ramp("3e2624 6c4228 9c6a2e c8943a e6bc58 f8de90 fff6d4")
BONE = ramp("54344a 86606a b68e7e dcb996 f2d9b0 fff0cf ffffff"); IRON = ramp("2c2c44 474c66 6c7690 96a2b6 bec8d2 e2e8ea ffffff"); RUST = ramp("3a1c24 62302a 8f4a30 bc6c3c dc9450 f2c078 ffe8b8"); WOODY = ramp("3a2028 603828 8c5830 b88040 dcaa5c f4d08a fff0c4"); LEATH = ramp("2c1a24 4c2e2c 744a34 9e6e44 c4965e e2bf88 f8e4bc")
CLOAK = ramp("14182c 1e2440 2c3458 404a74 5c6a92 8490b4 b8c0d8")
LAMP = ramp("d86a1e f08a28 ffab34 ffc85a ffe08a fff2b8 fffce6")
COLD = ramp("22242e 31343f 454955 5e6470 7c838c 9fa6aa c9cecd")                                                          # a lantern that is out
E_ = dict(k='#22142c', K='#38224a', g='#8af4d6', G='#f0fff8', o='#ffae44', O='#fff2b4', y='#f2f08a', Y='#fffde0', w='#fff8e4', t='#c8c4a0', m='#5a1c34', M='#8a3040', d='#3a5648', b='#1a2c44', r='#ff7a34')


class Face:
    """What is painted on them: rows of letters from before and from a side (from the other side the same, turned over), where on the head or the body it is laid, which letter's place lies there; and which letters shine."""
    def __init__(f, frame, p, front, side, tones, at, sat, shines='', back=None, over=True): f.frame, f.p, f.front, f.side, f.back, f.tones, f.at, f.sat, f.shines, f.over = frame, p, front, side, back, tones, at, sat, shines, over
    def lay(f, im, shine, way):
        rows = dict(front=f.front, back=f.back).get(way, f.side)
        if not rows: return
        r, c = S.place(f.frame(f.p)); ar, ac = f.at if way in ('front', 'back') else f.sat
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                if ch in '. ': continue
                k = (r + j - ar, c + ((i - ac) if way != 'west' else -(i - ac)))
                if ch == '-': im.pop(k, None); shine.pop(k, None); continue
                if f.over and k not in im: continue
                im[k] = hx(f.tones[ch])
                if ch in f.shines: shine[k] = im[k]


def drawn(made, room=ROOM):
    """(picture, what of it shines) of somebody made: the figure, what it is dressed in, what is painted on it, which stuffs shine."""
    o, dress, faces, *hot = made; hot = hot[0] if hot else (); im = o.draw(dress, canvas=room); shine = {}; warm = {tuple(int(v) for v in q) for g in hot for q in dress[g]}
    for k, q in im.items():
        if tuple(int(v) for v in q[:3]) in warm: shine[k] = q
    for f in faces: f.lay(im, shine, o.way)
    both = aslant.lit(o, im); [shine.__setitem__(k, both[k]) for k in both if both[k] != im.get(k)]; return M.rimmed(both), shine


def hands_out(o, k, z=12.4, y=9.6, x=5.0, r=2.3, of='skin', sleeve='shirt', bare=.55, wide=2.9, claws=True, shoulder=(5.4, -.4, 15.0), elbow=(7.8, 3.4, 13.0)):
    """An arm held out before it: a sleeve torn off at the elbow, and a broad hand with its fingers spread."""
    s = o.s; a = (k * shoulder[0], shoulder[1], shoulder[2], wide); e = (k * elbow[0], elbow[1], elbow[2], wide - .3); w = (k * x, y, z, r); s.group(o.body, 1.4); a_, e_, w_ = o._reach(k, a, e, w, False); o._turned(k, e, w, e_, w_); o.palms[k] = w_ + L.unit(w_ - e_) * 1.5
    s.bent((*a_, wide), (*((a_ + e_) / 2 + (k * .6, 0, 0)), wide), (*e_, wide - .5), sleeve, tone=.2); s.group(o.body, .8); s.limb((*(e_ * .7 + a_ * .3), r - .2), (*e_, r), of, tone=.1); s.limb((*e_, r), (*w_, r - .3), of, tone=.25); d = L.unit(w_ - e_); h = w_ + d * 1.3; s.egg(tuple(h), (r + .3, r + .2, r), of, tone=.5)
    if claws:
        side = np.cross(d, (0, 0, 1.0)); side = L.unit(side)
        for q in (-1, 0, 1): b_ = h + d * 1.3 + side * q * 1.5; s.group(o.body, .35); s.limb((*b_, .95), (*(b_ + d * 2.2 + np.array((0, 0, -.8))), .7), of, tone=.8)
    return h


def mattock(o):
    """The pick, out of his back and in his hand at last."""
    s = o.s; X, Y, Z = 10.6, 8.8, 7.0; g = o.grip(1); s.group(g, .2); s.limb((X + .2, Y + 1.0, Z - 4.0, .85), (X + .6, Y + 1.0, Z + 9.0, .85), 'wood', tone=.4); s.group(g, .2); s.bent((X - 4.6, Y + 1.0, Z + 7.0, .5), (X + .6, Y + 1.0, Z + 10.2, 1.4), (X + 5.8, Y + 1.0, Z + 7.0, .5), 'iron', tone=.5)


def miner(way='front', pose=None, digs=False):
    """B. An old miner with his beard and his lamp still on. The pick that did it is still in him."""
    o = One(way, (0, 2.6, 18.8), pose=pose or Pose(lean=6), size=.86, big=1.06, nod=-14, gait=(2.4, 1.5, .6, 6.0, 12.0)); s, b, h, n = o.s, o.body, o.head, o.neck; boots(o, 3.6, 1.8, 'boot', (3.0, 4.2, 2.3), 'denim', 6.0, 3.3)
    s.group(b, 2.6); s.egg((0, 0, 9.2), (7.6, 6.6, 6.0), 'denim', tone=.1); s.egg((0, -.8, 14.2), (6.9, 5.8, 4.6), 'shirt', tone=.2); s.group(b, .4); s.box((0, 6.2, 11.4), (4.0, 1.4, 3.2), 'denim', soft=.8, tone=.5); [s.limb((k * 3.6, 5.6, 14.0, .9), (k * 4.6, 1.4, 18.0, .9), 'denim', tone=.6) for k in (-1, 1)]; [s.egg((k * 3.4, 7.0, 13.6), (.8, .6, .8), 'brass', tone=1.4) for k in (-1, 1)]
    hands_out(o, -1, 12.6, 9.8, 6.4, 2.4, elbow=(8.8, 3.4, 12.6), shoulder=(5.8, -.6, 14.8), wide=3.2); hands_out(o, 1, 10.6, 8.8, 7.0, 2.4, elbow=(9.0, 2.8, 12.2), shoulder=(5.8, -.6, 14.8), wide=3.2)
    s.group(h, 1.2); s.egg((0, 0, 0), (7.0, 6.6, 6.0), 'skin', tone=.1); s.group(h, .5); [s.egg((k * 6.9, -.4, -1.2), (1.4, 1.8, 2.2), 'skin', tone=.1) for k in (-1, 1)]; s.egg((0, 7.2, -1.8), (1.9, 1.6, 1.5), 'skin', tone=.8)
    s.group(n, .9); s.egg((0, 4.4, -4.8), (5.8, 3.4, 3.4), 'beard')
    for x, l, w in ((-4.8, -8.4, 1.7), (-2.8, -11.4, 1.9), (-.4, -12.8, 2.0), (2.0, -11.0, 1.9), (4.4, -8.6, 1.7)): s.bent((x * 1.12, 4.4, -2.6, w), (x * 1.08, 7.2, -6.4, w + .2), (x * .5 + o.wave(x, .4), 7.6, l, .6), 'beard', tone=.35 - .05 * abs(x))
    s.group(h, .6); s.egg((0, -.6, 3.6), (7.7, 7.3, 5.0), 'hat', tone=-.5); s.disc((0, .6, 2.2), 8.8, .75, 'hat', tone=.5, narrow=1.02); s.group(h, .3); s.egg((0, 6.6, 5.0), (2.4, 1.5, 2.2), 'iron', tone=.3); s.group(h, .1); s.egg((0, 7.7, 5.1), (1.6, .8, 1.5), 'lamp', tone=1.2)
    if not digs:
        s.group(b, .3); s.limb((3.0, -5.6, 15.6, .95), (9.0, -9.6, 25.4, .95), 'wood', tone=.4); s.bent((-1.6, -4.0, 20.0, .5), (3.0, -5.4, 16.4, 1.5), (5.8, -5.0, 10.6, .6), 'iron', tone=.4)
    else: mattock(o)
    front = [".kkk...kkk.", "kYyk...kYyk", ".kk.....kk."]; side = [".kkk..kk", "kYyk..kY", ".kk...k."]
    o.near = (4.0, 5.4, -.4); return o, dict(skin=SICK, shirt=SHIRT, denim=DENIM, boot=LEATH, brass=RUST, beard=BEARD, hat=YELLOW, iron=IRON, wood=WOODY, lamp=ramp("8a4a1c c8781c f4ac34 ffd860 fff0a0 fffbdc ffffff")), [Face(h, (0, 5.8, -.4), front, side, E_, (1, 5), (1, 4), shines='yY')], ('lamp',)


def keeper(way='front', pose=None, lit=True):
    """I. The lantern-keeper: tall, hooded, never in a hurry. Where its light falls the others get up again; put the lantern out and they lie still."""
    o = One(way, (0, 2.0, 23.6), pose=pose or Pose(lean=5), size=.88, big=.92, nod=-16, gait=(2.0, 1.2, .5, 3.0, 6.0)); s, b, h = o.s, o.body, o.head
    s.group(b, 2.0); s.turned((0, -.4, 0), [(0, 7.6), (4.0, 6.9), (10.0, 6.0), (16.0, 5.6), (20.6, 4.6), (22.4, 2.6)], 'cloak', tex=folds(8, 1.2, 20), tone=.1); s.group(b, .5); [s.limb((x, 6.0 * math.cos(x / 5.2), 1.6, 1.0), (x * 1.15, 6.6 * math.cos(x / 5.2), -.2, .4), 'cloak', tone=-.4) for x in (-6.0, -3.6, -1.2, 1.4, 3.8, 6.2)]
    s.group(h, 1.3); s.egg((0, -1.0, .8), (7.2, 6.9, 6.9), 'cloak', tone=.2); s.bent((0, -3.0, 6.0, 3.0), (0, -6.6, 6.6, 2.2), (0, -9.2, 2.6, .8), 'cloak', tone=.3); s.egg((0, 7.0, -1.6), (5.4, 6.4, 5.4), 'cloak', op=S.CUT, k=.5); s.group(h, .3); s.egg((0, 2.0, -1.6), (4.6, 3.6, 4.6), 'dark')
    w = hands_out(o, 1, 16.6, 8.6, 9.0, r=1.5, of='bone', sleeve='cloak', wide=2.8, claws=False, shoulder=(5.6, -.4, 19.6), elbow=(8.6, 3.6, 16.0)); hands_out(o, -1, 9.6, 5.0, 7.0, r=1.5, of='bone', sleeve='cloak', wide=2.8, claws=False, shoulder=(5.6, -.4, 19.6), elbow=(7.8, 1.6, 13.4))
    g = o.grip(1); s.group(g, .3); s.limb((9.2, 8.8, 2.0, .8), (9.4, 9.0, 27.0, .8), 'wood', tone=.2); s.bent((9.4, 9.0, 27.0, .8), (12.4, 9.0, 30.2, .7), (15.2, 9.0, 27.2, .55), 'wood', tone=.4); s.group(g, .2); s.limb((15.2, 9.0, 27.0, .3), (15.2, 9.0, 24.6, .3), 'iron', tone=.8); s.group(g, .3); s.box((15.2, 9.0, 21.8), (2.3, 2.1, 2.7), 'lamp', soft=.8, tone=.6); s.group(g, .2); s.box((15.2, 9.0, 24.6), (2.7, 2.5, .6), 'iron', soft=.3, tone=.4); s.box((15.2, 9.0, 18.9), (2.7, 2.5, .6), 'iron', soft=.3, tone=.1)
    front = ["kk...kk", "Ook.kOo".replace('Ook', 'oOk'), "kk...kk"]; side = ["kk..k", "oOk.o", "kk..k"]
    o.near = (2.6, 4.6, -1.2); return o, dict(cloak=CLOAK, dark=DARKS, bone=BONE, wood=WOODY, iron=IRON, lamp=LAMP if lit else COLD), [Face(h, (0, 5.2, -1.2), front, side, {**E_, 'o': '#ffcc66', 'O': '#fff6c8'}, (1, 3), (1, 2), shines='oO')], ('lamp',) if lit else ()
