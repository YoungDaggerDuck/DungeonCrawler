# Two dragons of stone that sit at a gate or on a roof until somebody comes near (the owner, 1 January 2027: "More like gargoyle - more dragon like!", and of five: "Gargoyle 1 and 3 but fix back details (mostly wings"). Made as the little folk and the beasts are, each part in a stone of its own, so that one reads it at once: body, breast, wings, horns.
# A wing is an arm, long fingers, and between every two of them a skin that hangs in a bow and is hollow; its bones stand out on both sides of it, so that it is a wing from behind too. They go on four legs or crouch, and so have four sides.
#
#   python3 -W ignore tools/mockups/foes/stonedragons.py out.png
import math
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path[:0] = [p for p in (HERE, os.path.dirname(HERE)) if p not in sys.path]
import numpy as np
from little_folk import One, Pose, ramp
from sculpt import place
from wraiths import MOSSY, hx

STONE, PLATE, SKIN = ramp("262839 363b50 50566b 707a8a 97a2aa bdc7ca e3e8e4"), ramp("43404c 625c62 888078 aea48e d0c6a8 eae2c6 fbf7e6"), ramp("19162b 241f36 332c4a 433a5c 544a6c 6a5f80 8a80a0")
HORN, DARK = ramp("4c3c48 74605e a08a78 c8b496 e4d4b2 f6ebcc fffae6"), ramp("17141f 1b1826 201d2e 262336 2e2a40 38344c 443f58"); GLOW = ("#fff6c0", "#ffd257", "#ffa03a", "#d8641e")
COAT = dict(stone=STONE, plate=PLATE, wing=SKIN, horn=HORN, moss=MOSSY, dark=DARK)


def grain(p, n, a): return np.where(np.sin(p[:, 0] * 1.9 + 1.3) * np.sin(p[:, 1] * 1.71 + .4) * np.sin(p[:, 2] * 2.09) > .42, -.45, 0.0)
def plates(p, n, a): return np.where(np.mod(p[:, 2], 2.3) < .62, -1.0, .15)
def rings(p, n, a): return np.where(np.mod(a * 5, 1) < .28, -.8, 0)


def finish(o, dress, _=None):
    """The picture; then an amber light under each brow, or only the dark if it sleeps. Gives {(row, column): colour} and which of its pixels shine."""
    im = o.draw(dress); put, shine = {}, set()
    if o.way != "back" and getattr(o, "looks", None):
        x, y, z, asleep = o.looks; far = dict(side=1, west=-1).get(o.way, 0)
        for k in (-1, 1):
            r, c = place(o.head((k * x, y, z)))
            for i, d in enumerate([0] if k == far else [0, -far] if far else [0, -k]):
                put[r - 1, c + d] = hx("#1b1826")
                if asleep: put[r, c + d] = hx("#2e2a40"); continue
                put[r, c + d] = hx(GLOW[1 if i or k == far else 0]); shine.add((r, c + d))
                if not i: put[r + 1, c + d] = hx(GLOW[2]); shine.add((r + 1, c + d))
    for q, v in put.items():
        if q in im: im[q] = v
    return im, {q for q in shine if q in im and q in put}


def head(o, big=1.0, snout=1.0, horns="back", jaw=0.0):
    """A dragon's head: a brow, a long snout with its nostrils, a jaw; horns, and spikes behind its cheeks. From behind the horns stand up over it, instead of coming at one end on."""
    s, h = o.s, o.head; B = lambda *q: tuple(v * big for v in q); L_ = snout; behind = o.way == "back"
    s.group(h, 1.1); s.egg((0, 0, 0), B(4.9, 4.9, 4.3), "stone", tone=.1, tex=grain); s.bent((*B(0, 2.6, -.2), 3.5 * big), (*B(0, 6.4 * L_, -.9), 2.7 * big), (*B(0, 9.2 * L_, -1.5), 2.1 * big), "stone", tone=.25)
    if not behind:
        s.group(h, .5); [s.egg(B(k * 1.25, 10.4 * L_, .1), B(.95, .9, .8), "stone", tone=.7) for k in (-1, 1)]; [s.bent((*B(k * 1.0, 5.6, 2.2), .8 * big), (*B(k * 3.4, 4.6, 3.0), 1.15 * big), (*B(k * 5.4, 1.6, 2.6), .6 * big), "stone", tone=.7) for k in (-1, 1)]
        s.group(h, .5); s.bent((*B(0, 1.8, -3.2 - jaw * .2), 2.9 * big), (*B(0, 5.6 * L_, -3.9 - jaw), 2.2 * big), (*B(0, 8.0 * L_, -3.9 - jaw * 1.5), 1.4 * big), "stone", tone=-.3)
        if jaw > 1: s.group(h, .2); s.bent((*B(0, 3.0, -2.4 - jaw * .3), 2.0 * big), (*B(0, 6.0 * L_, -2.5 - jaw * .5), 1.7 * big), (*B(0, 8.4 * L_, -2.7 - jaw * .6), .9 * big), "dark")
        s.group(h, .15); [s.limb((*B(k * 1.7, 8.8 * L_, -2.4), .62 * big), (*B(k * 1.75, 9.1 * L_, -4.3), .2), "horn", tone=1.0) for k in (-1, 1)]
    else: s.group(h, .3); s.egg(B(0, -4.2, 2.2), B(1.1, 1.3, 1.1), "stone", tone=.4); s.group(h, .2); s.limb((*B(0, -4.6, 2.6), .9 * big), (*B(0, -6.6, 4.6), .2), "horn", tone=.5)
    (a, b, c) = dict(back=((2.9, -1.2, 3.0), (5.0, -3.6, 6.8), (4.6, -7.6, 9.4)), up=((2.8, -.8, 3.2), (5.6, -1.8, 6.4), (4.4, -2.2, 11.0)))[horns] if not behind else dict(back=((2.9, -1.6, 2.8), (5.6, -3.0, 7.2), (4.4, -3.8, 12.6)), up=((2.8, -1.4, 3.0), (5.6, -2.4, 6.4), (4.4, -2.6, 11.0)))[horns]; r, m = dict(back=(1.5, 1.25), up=(1.4, 1.1))[horns]
    for k in (-1, 1): s.group(h, .5); s.bent((*B(k * a[0], *a[1:]), r * big), (*B(k * b[0], *b[1:]), m * big), (*B(k * c[0], *c[1:]), .32), "horn", tone=.45 if behind else .3, tex=rings if horns == "back" or behind else None); s.group(h, .4); s.limb((*B(k * 4.3, -1.0, -.9), 1.1 * big), (*B(k * 7.5, -2.7, .8), .25), "horn", tone=.1)


def wing(o, k, root, wrist, tips, back, arm=1.3, sag=.20, hollow=1.0):
    """A wing, from its root over its wrist to the tips of its fingers, and back to its body."""
    s, b = o.s, o.body; A, W_ = np.array((k * root[0], *root[1:]), float), np.array((k * wrist[0], *wrist[1:]), float); T = [np.array((k * t[0], *t[1:]), float) for t in tips] + [np.array((k * back[0], *back[1:]), float)]; face = np.cross(T[0] - W_, T[-1] - W_); face = face / max(1e-6, np.linalg.norm(face)); face = face if face[1] < 0 else -face
    for i in range(len(T) - 1):
        for v in np.linspace(.04, .96, 9): u = math.sin(math.pi * v); e = T[i] * (1 - v) + T[i + 1] * v; m = W_ if i < len(T) - 2 else W_ * (1 - v) + A * v; d = e - m; q = e - d * sag * u; s.group(b, .35); s.bent((*(m + d * .02), .7), (*((m + q) / 2 - face * hollow * u), .7), (*q, .55), "wing", tone=.55 * (.5 - v) * k - .15)
    s.group(b, .12); [s.bent((*W_, arm * .72), (*((W_ + t) / 2 + face * .5), arm * .62), (*t, .28), "stone", tone=.35) for t in T[:-1]]; s.group(b, .3); s.bent((*A, arm * 1.35), (*((A + W_) / 2 + np.array((k * .7, .6, .5))), arm * 1.05), (*W_, arm), "stone", tone=.4); s.group(b, .2); s.limb((*W_, .85), (*(W_ + np.array((k * .6, .4, 2.8))), .2), "horn", tone=.6)


def paw(o, k, at, r=(2.3, 2.8, 1.5), n=3): s, b = o.s, o.body; s.group(b, .5); s.egg((k * at[0], at[1], at[2]), r, "stone", tone=.3); s.group(b, .15); [s.egg((k * at[0] + u * r[0] * .62, at[1] + r[1] * .95, at[2] - .5), (.62, 1.0, .62), "horn", tone=.7) for u in np.linspace(-1, 1, n)]
def moss(o, spots): s = o.s; s.group(o.body, .5); [s.egg(p, r, "moss", tone=t, tex=lambda p, n, a: np.where(np.sin(p[:, 0] * 2.6) * np.sin(p[:, 1] * 2.6 + 1) > .3, .8, -.2)) for p, r, t in spots]


def spine(o, at):
    s, b = o.s, o.body
    for y, z in at: s.group(b, .2); s.egg((0, y, z), (1.15, 1.5, 1.15), "stone", tone=.35); s.group(b, .15); s.limb((0, y - .8, z + .4, .95), (0, y - 2.5, z + 1.9, .2), "horn", tone=.45)


# Of a wing: its root, its wrist, the tips of its fingers, and where it ends at the back.
GATE = dict(shut=((4.0, -3.4, 15.0), (9.4, -4.8, 22.6), ((13.2, -5.6, 11.6), (11.0, -7.4, 4.6), (6.6, -8.6, 3.4)), (2.6, -6.4, 7.4)), half=((4.0, -3.4, 15.0), (12.4, -4.4, 25.0), ((19.0, -5.2, 19.0), (16.0, -7.4, 11.0), (9.0, -8.6, 7.0)), (2.6, -6.6, 8.0)), up=((4.0, -3.0, 15.4), (12.6, -3.6, 28.0), ((22.6, -3.6, 33.6), (22.4, -5.6, 24.6), (14.6, -7.4, 15.6)), (2.8, -6.6, 9.0)), level=((4.0, -3.0, 15.2), (14.4, -3.4, 22.4), ((27.0, -4.2, 21.4), (23.6, -6.4, 12.8), (14.0, -7.8, 8.4)), (2.8, -6.6, 8.0)),
    down=((4.0, -3.0, 15.0), (13.6, -2.4, 17.6), ((23.6, -1.2, 9.4), (18.4, -4.0, 4.0), (10.4, -6.8, 4.2)), (2.8, -6.6, 7.4)), wrap=((5.0, -1.6, 15.4), (9.6, 5.4, 19.8), ((3.2, 12.6, 8.4), (7.0, 11.4, 2.6), (10.6, 4.6, 2.4)), (6.4, -5.0, 4.6)))
ROOF = dict(shut=((4.4, -3.2, 14.0), (11.4, -3.0, 20.6), ((14.4, -2.2, 9.0), (12.2, -5.0, 2.6), (6.6, -7.8, 2.4)), (2.6, -6.8, 6.4)), half=((4.4, -3.2, 14.0), (13.4, -3.4, 23.4), ((20.0, -4.0, 17.0), (17.0, -6.2, 9.0), (9.0, -8.0, 5.6)), (2.6, -6.8, 7.0)), up=((4.4, -3.0, 14.4), (13.2, -3.2, 26.6), ((23.4, -3.0, 32.0), (23.0, -5.0, 23.0), (15.0, -7.0, 14.0)), (2.8, -6.6, 8.0)), level=((4.4, -3.0, 14.2), (15.2, -3.0, 21.0), ((27.8, -3.8, 20.0), (24.2, -6.0, 11.4), (14.4, -7.4, 7.0)), (2.8, -6.6, 7.0)),
    down=((4.4, -3.0, 14.0), (14.2, -2.0, 16.4), ((24.2, -.8, 8.4), (19.0, -3.6, 3.2), (10.8, -6.4, 3.4)), (2.8, -6.6, 6.4)), wrap=((5.4, -1.4, 14.2), (10.4, 5.6, 18.0), ((3.4, 12.8, 7.6), (7.4, 11.6, 2.4), (11.0, 4.8, 2.2)), (6.6, -4.8, 4.4)))


def gate(way="front", pose=None, asleep=False, wings="shut", legs="sit", jaw=0.0):
    """1. The one at the gate: it sits as a cat does, its tail round its feet. legs: sit, or leap, with its claws before it."""
    leap = legs == "leap"; o = One(way, (0, 6.4, 20.0) if leap else (0, 4.4, 20.6), pose=pose, size=.88, nod=-2 if leap else -6); s, b = o.s, o.body; [wing(o, k, *GATE[wings]) for k in (-1, 1)] if wings != "wrap" else None
    s.group(b, 2.0); s.egg((0, -3.4 if leap else -2.4, 7.4 if leap else 6.0), (6.4, 6.4, 5.4) if leap else (6.8, 6.2, 5.8), "stone", tone=-.1, tex=grain); s.egg((0, 1.4 if leap else .8, 12.0 if leap else 11.6), (5.6, 5.0, 5.6), "stone", tone=.0, tex=grain); s.limb((0, 1.6, 14.6, 4.0), (0, 4.6 if leap else 3.2, 18.2, 3.7), "stone", tone=.0)
    s.group(b, .5); s.bent((0, 5.4 if leap else 4.6, 16.2, 2.5), (0, 5.8, 11.4, 3.5), (0, 2.8 if leap else 3.6, 5.4, 3.3), "plate", tone=.1, tex=plates)
    for k in (-1, 1):
        if leap:
            s.group(b, 1.2); s.egg((k * 5.8, -4.0, 6.4), (3.2, 4.6, 4.2), "stone", tone=.2, tex=grain); s.bent((k * 6.2, -5.4, 4.6, 2.4), (k * 7.2, -8.4, 3.2, 1.9), (k * 6.4, -10.0, .6, 1.7), "stone", tone=.2); paw(o, k, (6.4, -9.4, -.4), (2.0, 2.6, 1.4)); s.group(b, .8); s.bent((k * 4.6, 3.4, 12.6, 2.6), (k * 6.8, 7.8, 11.2, 2.0), (k * 5.6, 11.6, 7.4, 1.8), "stone", tone=.45); paw(o, k, (5.4, 13.0, 6.2), (2.3, 2.6, 1.6))
        else: s.group(b, 1.2); s.egg((k * 6.2, -.6, 5.0), (3.3, 4.8, 4.6), "stone", tone=.2, tex=grain); paw(o, k, (6.9, 4.6, 1.5), (2.2, 2.9, 1.5)); s.group(b, .8); s.bent((k * 4.6, 2.8, 12.4, 2.6), (k * 5.0, 5.6, 7.2, 1.9), (k * 3.9, 7.4, 2.6, 1.9), "stone", tone=.35); paw(o, k, (3.8, 8.6, 1.5), (2.3, 2.7, 1.5))
    s.group(b, .8); tail = ((0, -8.0, 6.0, 2.6), (3.4, -14.0, 7.4, 1.9), (8.0, -17.0, 11.6, 1.1)) if leap else ((1.0, -7.0, 2.6, 2.6), (10.4, -5.4, 1.9, 2.0), (11.0, 3.6, 1.5, 1.3)); s.bent(*tail, "stone", tone=.2); s.group(b, .3); s.limb((8.0, -17.0, 11.6, 1.5) if leap else (11.0, 4.0, 1.6, 1.5), (10.4, -16.6, 15.0, .25) if leap else (9.6, 7.8, 1.6, .25), "horn", tone=.4)
    spine(o, ((-.6, 18.2), (-3.4, 15.2), (-6.0, 12.4), (-8.6, 9.6)) if leap else ((-1.0, 18.4), (-3.6, 15.0), (-5.6, 11.4), (-7.4, 7.8))); head(o, jaw=jaw); moss(o, (((-5.0, .8, 15.2), (2.4, 2.4, 1.1), .1), ((6.8, -1.4, 9.2), (2.2, 2.6, .9), .1)) if not leap else (((-5.0, 1.4, 15.6), (2.4, 2.4, 1.1), .1),))
    if wings == "wrap": [wing(o, k, *GATE[wings]) for k in (-1, 1)]
    o.looks = (2.5, 5.0, 1.0, asleep); return o, COAT


def roof(way="front", pose=None, asleep=False, wings="shut", legs="sit", jaw=0.0):
    """3. The one on the roof: it crouches with its hands on its knees and looks down, with its wings for a cloak. legs: sit, or leap, hands and feet before it."""
    leap = legs == "leap"; o = One(way, (0, 6.0, 17.2) if leap else (0, 4.6, 16.8), pose=pose, size=.90, nod=0 if leap else -4); s, b = o.s, o.body; [wing(o, k, *ROOF[wings]) for k in (-1, 1)] if wings != "wrap" else None
    s.group(b, 2.2); s.egg((0, -2.0 if leap else -1.6, 7.0), (6.4, 5.8, 6.0), "stone", tone=-.1, tex=grain); s.egg((0, .8, 11.6), (6.8, 5.4, 4.6), "stone", tone=.05, tex=grain); s.group(b, .5); s.bent((0, 5.6, 13.0, 2.6), (0, 5.6, 9.0, 3.4), (0, 3.8, 4.6, 2.8), "plate", tone=.1, tex=plates)
    for k in (-1, 1):
        if leap:
            s.group(b, 1.2); s.bent((k * 4.0, -1.0, 4.6, 3.1), (k * 7.0, 2.4, 2.4, 2.6), (k * 6.4, .6, -2.4, 1.9), "stone", tone=.25); paw(o, k, (6.4, 2.0, -3.8), (2.4, 2.9, 1.5)); s.group(b, .9); s.bent((k * 6.2, .8, 13.2, 2.7), (k * 10.6, 5.0, 13.0, 2.1), (k * 8.6, 10.4, 11.0, 1.9), "stone", tone=.5); s.group(b, .4); s.egg((k * 8.2, 11.8, 10.4), (2.1, 1.8, 1.8), "stone", tone=.7); s.group(b, .12); [s.limb((k * 8.2 + u, 13.0, 10.0, .6), (k * 8.0 + u * 1.3, 15.0, 8.4, .25), "horn", tone=.8) for u in (-1.3, 0, 1.3)]
        else: s.group(b, 1.2); s.bent((k * 4.0, -.4, 5.0, 3.2), (k * 7.6, 4.0, 7.6, 2.9), (k * 6.8, 5.0, 2.4, 2.1), "stone", tone=.25); paw(o, k, (6.8, 6.6, 1.5), (2.5, 3.0, 1.5)); s.group(b, .9); s.bent((k * 6.2, .6, 13.0, 2.7), (k * 9.8, 2.6, 10.4, 2.1), (k * 7.6, 6.8, 9.6, 1.9), "stone", tone=.45); s.group(b, .4); s.egg((k * 7.2, 7.8, 9.2), (2.1, 1.7, 1.7), "stone", tone=.7); s.group(b, .12); [s.egg((k * 7.2 + u, 9.2, 8.4), (.55, .7, .9), "horn", tone=.8) for u in (-1.3, 0, 1.3)]
    s.group(b, .8); tail = ((0, -6.6, 5.0, 2.2), (-3.6, -12.0, 6.6, 1.7), (-8.0, -14.6, 11.0, 1.0)) if leap else ((-1.0, -6.0, 2.4, 2.2), (-9.0, -4.8, 1.8, 1.7), (-11.6, 2.6, 1.4, 1.0)); s.bent(*tail, "stone", tone=.2); s.group(b, .3); s.limb((-8.0, -14.6, 11.0, 1.4) if leap else (-11.6, 2.8, 1.5, 1.4), (-10.2, -14.0, 14.4, .25) if leap else (-10.6, 6.4, 1.5, .25), "horn", tone=.4)
    spine(o, ((-2.6, 14.6), (-5.4, 11.4), (-6.8, 7.8))); head(o, big=1.06, snout=.78, horns="up", jaw=jaw); moss(o, (((5.6, .4, 15.6), (2.4, 2.4, 1.0), .1),))
    if wings == "wrap": [wing(o, k, *ROOF[wings]) for k in (-1, 1)]
    o.looks = (2.6, 5.2, 1.0, asleep); return o, COAT


ALL = dict(gate=gate, roof=roof)


def rubble(seed=3, n=11, wide=10.0, high=5.0):
    """What is left of one: a heap of itself, a horn on top."""
    import random
    o = One("front", (0, 0, 8.0), size=1.0); s, b = o.s, o.body; rng = random.Random(seed)
    for i in range(n): a, r = i * 2.4, wide * math.sqrt((i + .3) / n); q = high * (1 - r / wide) + 1.4; s.group(b, .3); s.box((r * math.sin(a), r * .7 * math.cos(a), q), (2.0 + 1.4 * rng.random(), 1.8 + rng.random(), 1.4 + rng.random()), "plate" if i % 4 == 3 else "stone", soft=.8, yaw=rng.randrange(0, 90), pitch=rng.randrange(-24, 24), roll=rng.randrange(-20, 20), tone=.1 * rng.randrange(-2, 3))
    s.group(b, .3); s.bent((-2.0, 3.0, high + 1.0, 1.5), (2.0, 4.4, high + 2.6, 1.2), (5.4, 4.6, high + 5.0, .3), "horn", tone=.4, tex=rings); return finish(o, COAT)


def poses(name):
    """All that one of them is seen doing, from four sides."""
    make = ALL[name]; P = lambda **k: Pose(**k); out = {}
    for w, way in dict(S="front", E="side", W="west", N="back").items():
        draw = lambda pose, **k: finish(*make(way, pose, **k))
        out[w, "Hides"] = draw(P(), asleep=True); out[w, "Stand"] = draw(P()); out[w, "Other0"] = draw(P(), wings="half")
        out[w, "Ready0"] = draw(P(lean=6, nod=-2), wings="half"); out[w, "Ready"] = draw(P(lean=14, nod=-8), wings="up", jaw=1.6)
        for n, at in (("Fly0", "up"), ("Fly1", "level"), ("Fly2", "down")): out[w, n] = draw(P(lean=18 if name == "gate" else 8), wings=at, legs="leap")
        out[w, "Strike0"] = draw(P(lean=26 if name == "gate" else 14), wings="up", legs="leap", jaw=2.4); out[w, "Strike1"] = draw(P(lean=16, nod=6), wings="level", jaw=2.0); out[w, "Strike2"] = draw(P(lean=8, nod=2), wings="down", jaw=1.0)
        out[w, "Hurt"] = draw(P(lean=-12), wings="half", jaw=1.8); out[w, "Out"] = draw(P(nod=14), wings="wrap", asleep=True)
    for i, (n, wide, high) in enumerate(((9, 8.0, 9.0), (11, 9.6, 6.4), (12, 11.0, 4.4), (12, 11.4, 3.6))): out["S", "Down%d" % i] = rubble(3 if name == "gate" else 5, n, wide, high)
    return out


if __name__ == "__main__":
    from PIL import Image
    z = 6; W, H = 64, 60; rows = []
    for n in ALL: got = poses(n); names = [q for q in dict.fromkeys(q for _, q in got) if not q.startswith("Down")]; rows += [[got[w, q][0] for q in names] for w in "SEWN"] + [[got["S", "Down%d" % i][0] for i in range(4)]]
    im = Image.new("RGB", (W * max(map(len, rows)), len(rows) * H), (96, 94, 122))
    for j, row in enumerate(rows):
        for i, pic in enumerate(row): [im.putpixel((i * W + W // 2 + c, j * H + H - 12 + r), tuple(int(v) for v in q)) for (r, c), q in pic.items() if 0 <= W // 2 + c < W and 0 <= H - 12 + r < H]
    im = im.resize((im.width * z // 2, im.height * z // 2), Image.NEAREST); im.save(sys.argv[1]); print(sys.argv[1], im.size)
