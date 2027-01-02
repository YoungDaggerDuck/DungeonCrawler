# The people of the risen reef (the owner, 29 December 2026: "Some islands can be home to - naga-like people (think wc3) - their environment type"): from the hips up somebody, from there down a long tail that lies in a ring on the ground. Made as the little folk are, in their size, their colours and their light. And the pufferling, which grows when it is angry ("Some enemies become enraged. A timer starts, if you don't kill in that time, they get full HP and more enraged (stronger)").
#
#   python3 -W ignore tools/mockups/foes/tide.py out.png [which]
import math
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path[:0] = [p for p in (HERE, os.path.dirname(HERE)) if p not in sys.path]
import numpy as np
import little_folk as L
from little_folk import One, Pose, BRASS, WOOD, ramp
from sculpt import CUT, place

hx = L.hx; pi2 = 2 * math.pi
TEAL, SEA = ramp("152a44 1c4258 285f6e 3a8084 58a298 86c4ae c4e4cc"), ramp("1a2450 25396c 355688 4a78a2 6a9cba 9cc2d0 d4e6e6"); PLUMS = ramp("241a48 372a64 50407e 6e5c98 9280b2 b8a8cc e0d6e6")
CREAM, CORAL = ramp("5c4a5c 866a6e b08e84 d0b09c e6ccb2 f4e2cc fff6e6"), ramp("541c3c 842e4a b84a52 dc6e58 f09a72 fac49c ffe8cc"); SHELL = ramp("5a4660 8a6c80 b6949c d6b8b4 ecd4c8 f8e8dc fffaf2")
WEED, NET, PEARL = ramp("1c3a34 28543e 3a7448 5a9650 86b85e b8d67e e8f2b8"), ramp("4a3c40 6e5a54 94806c b8a486 d4c4a2 e8dcbe f8f2de"), ramp("7c8cc0 a4b4dc c8d6f0 e4ecfa f4f8ff ffffff ffffff")
BLADE, ROSE = ramp("2c4a5c 3e6a78 5c9098 86b4b4 b4d4cc dcece0 ffffff"), ramp("4a2050 6e3068 9a4a80 c26c94 de96aa f0c2c4 fce8e0")
AMBER, COLD, PINK = ("#fff6b0", "#ffc848", "#e88a2c"), ("#f0fffc", "#86f0e6", "#36b0c0"), ("#fff0f4", "#ff9cc0", "#e0508c")


def bands(p, n, a): return np.where(np.sin(p[:, 2] * 2.5) > .55, -.9, .1)
def scales(p, n, a): return np.where(np.sin(p[:, 0] * 1.9 + np.sin(p[:, 1] * 1.3)) * np.sin(p[:, 1] * 1.9 + p[:, 2]) > .62, .7, 0)
def rays(k=3.1, deep=.8): return lambda p, n, a: np.where(np.sin(np.arctan2(p[:, 0] + .2 * p[:, 1], p[:, 2] + 5) * k * 4) > .35, -deep, .25)
def ribs(p, n, a): return np.where(np.sin(np.arctan2(p[:, 0], p[:, 2] + 7.4) * 15) > .1, -1.1, .45)
def mesh(p, n, a): return np.where((np.sin(p[:, 0] * 2.2 + p[:, 2] * 2.2) > .5) | (np.sin(p[:, 0] * 2.2 - p[:, 2] * 2.2) > .5), .7, -1.6)


def start(way, pose, head=(0, 2.6, 22.0), size=.90, nod=-16): o = One(way, head, pose=pose or Pose(), size=size, nod=nod); return o, o.s, o.body, o.head


def tail(o, skin="skin", belly="belly", fin="fin", thick=1.0, flip=1):
    """What they have from the hips down: it comes down before them, goes round behind them, and its end stands up at their other side with a fin on it."""
    s, b = o.s, o.body; f = flip; t = thick; w = o.wave(0, 1.2); s.group(b, 1.6)
    s.bent((0, -.4, 12.0, 4.5 * t), (-.6 * f, .2, 6.4, 5.5 * t), (1.6 * f, 3.4, 3.4, 5.0 * t), skin, tex=scales).bent((1.6 * f, 3.4, 3.4, 5.0 * t), (9.2 * f, 4.4, 3.0, 4.7 * t), (10.4 * f, -2.6, 2.9, 4.1 * t), skin, tex=scales)
    s.bent((10.4 * f, -2.6, 2.9, 4.1 * t), (8.0 * f, -9.4, 2.7, 3.4 * t), (-1.0 * f, -9.2, 2.5, 2.7 * t), skin, tex=scales).bent((-1.0 * f, -9.2, 2.5, 2.7 * t), (-9.4 * f, -8.8, 2.4, 2.1 * t), ((-12.0 + w) * f, -3.4, 5.0, 1.2), skin)
    s.group(b, .5); s.egg(((-13.0 + w) * f, -2.4, 8.0), (1.0, 2.0, 3.4), fin, tex=rays(), roll=18 * f, tone=.3).egg(((-14.4 + w) * f, -2.0, 5.6), (2.6, 1.9, 1.3), fin, tex=rays(), roll=-20 * f, tone=.1)
    # the pale of its underside, where it comes down before them
    s.group(b, .8); s.egg((.0, 3.6, 10.4), (3.3, 2.3, 4.0), belly, tex=bands); s.egg((1.2 * f, 6.6, 4.4), (3.8, 2.4, 2.6), belly, tex=bands, roll=20 * f)
    # a low fin along its back
    for (x, y, z, r) in ((11.6, -1.0, 6.6, 1.9), (9.6, -6.6, 6.0, 1.8), (3.4, -9.6, 5.2, 1.5)): s.egg((x * f, y, z), (1.9, 1.9, r), fin, tone=.1)


def trunk(o, skin="skin", belly="belly", wide=1.0):
    s, b = o.s, o.body; s.group(b, 1.6); s.turned((0, -.2, 0), [(9.0, 4.3 * wide), (12.4, 4.4 * wide), (16.0, 5.9 * wide), (18.4, 5.3 * wide), (20.2, 3.2)], skin); s.group(b, .9); s.egg((0, 3.6, 15.4), (3.9 * wide, 2.2, 3.6), belly, tex=bands, tone=.1)


def arm(o, k, elbow, hand, skin="skin", fin="fin", shoulder=(5.2, .2, 17.2), r=(2.3, 2.0, 1.7), finned=True):
    s, b = o.s, o.body; s.group(b, 1.6); o.sleeve(k, (k * shoulder[0], shoulder[1], shoulder[2], r[0]), (k * elbow[0], elbow[1], elbow[2], r[1]), (k * hand[0], hand[1], hand[2], r[2]), skin); s.group(o.wrist(k), .5); s.egg((k * hand[0], hand[1] + .4, hand[2]), (1.9, 1.9, 1.8), skin, tone=.3)
    if finned: s.group(b, .4); m = [(a + c) / 2 for a, c in zip(elbow, hand)]; s.egg((k * (m[0] + 2.0), m[1] - 1.0, m[2] + .6), (2.0, 1.2, 2.4), fin, tex=rays(), roll=k * 24, tone=.1)


def face(o, skin="skin", fin="fin", ears=True, crest=1.0, snout=True):
    """A broad head, flat on top, a blunt nose; fans at its sides where ears would be, and one that stands along its middle."""
    s, h = o.s, o.head; s.group(h, 1.8); s.egg((0, -.4, .4), (6.3, 6.2, 5.3), skin)
    if snout: s.egg((0, 5.0, -2.0), (3.5, 2.6, 2.3), skin, tone=.3)
    s.group(h, .9); [s.egg((k * 3.1, 4.6, 1.7), (2.3, 1.5, 1.0), skin, tone=.5, roll=-k * 14) for k in (-1, 1)]
    if crest: s.group(h, .6); [s.egg((0, y, z), (.95, 2.1, r), fin, tone=t, pitch=p) for y, z, r, t, p in ((3.2, 6.0, 2.1 * crest, .5, 20), (.2, 7.0, 3.2 * crest, .2, 5), (-3.2, 6.2, 3.3 * crest, .0, -14), (-6.0, 3.6, 2.9 * crest, -.2, -34))]
    if ears:
        for k in (-1, 1): s.group(h, .5); s.egg((k * 8.0, -1.6, 1.8), (3.5, 1.0, 1.5), fin, tex=rays(), roll=-k * 34, tone=.4).egg((k * 8.5, -1.6, -.6), (3.6, 1.0, 1.4), fin, tone=.1).egg((k * 7.6, -1.6, -2.8), (2.8, 1.0, 1.2), fin, roll=k * 32, tone=-.2)


def fair(o, skin="skin", fin="fin"):
    """A narrow face with a chin and the beginning of a nose, nothing over the eyes; her fans stand out wide to both sides."""
    s, h = o.s, o.head; s.group(h, 1.6); s.egg((0, -.2, .8), (5.9, 5.9, 5.7), skin, tone=.2); s.egg((0, 2.6, -3.4), (3.4, 3.4, 3.0), skin, tone=.3); s.group(h, .5); s.egg((0, 5.9, -1.5), (.8, .8, 1.1), skin, tone=.9)
    for k in (-1, 1): s.group(h, .5); s.egg((k * 9.6, -1.0, 3.6), (4.6, 1.0, 1.5), fin, tex=rays(), roll=-k * 32, tone=.5).egg((k * 10.4, -1.0, .6), (4.8, 1.0, 1.5), fin, tone=.2).egg((k * 9.2, -1.0, -2.4), (3.8, 1.0, 1.3), fin, roll=k * 30, tone=-.1)


def eyes(o, x=3.0, y=6.3, z=.0, tones=AMBER): o.looks = (x, y, z, tones)


def trident(o, k, at=(0, 2.0, 0), high=15.0, low=-13.0):
    s = o.s; f = o.grip(k); x, y, z = at; s.group(f, .2); s.limb((x, y, z + low, .85), (x, y, z + high - 4, .75), "shaft"); s.limb((x - 2.7, y, z + high - 3.6, .8), (x + 2.7, y, z + high - 3.6, .8), "gold", tone=.3)
    for d, t in ((-2.9, .1), (0, .9), (2.9, .4)): s.limb((x + d, y, z + high - 3.6, .8), (x + d * 1.1, y, z + high + (2.6 if d == 0 else .9), .42), "gold", tone=t)


def finish(o, dress):
    """The picture, as the folk's are made; then the eyes, pixel for pixel: a light under a dark brow."""
    im = o.draw(dress, **({"canvas": o.canvas} if hasattr(o, "canvas") else {})); shine = set(); got = getattr(o, "looks", None); told = lambda q: tuple(int(v) for v in q)
    if "net" in dress:                                                       # its meshes: cords across each other, and the dark between them
        cords = {told(q): i for i, q in enumerate(dress["net"])}
        for (r, c), q in list(im.items()):
            i = cords.get(told(q))
            if i is not None and getattr(o, "meshed", lambda r, c: True)(r, c): im[r, c] = dress["net"][min(6, i + 1)] if (r + c) % 4 == 0 or (r - c) % 4 == 0 else dress["net"][0] if (r + c) % 2 == 0 else dress["net"][1]
    if getattr(o, "fair", False) and o.way != "back":
        # a lash over each eye, the white and the colour under it; lips
        x, y, z, tones = got; far = dict(side=1, west=-1).get(o.way); lash, white, c1, c2, lip = (hx(v) for v in ("#2a1440", "#ffffff", "#ff8ab8", "#b8346e", "#c8507c"))
        for k in (-1, 1):
            r, c = place(o.head((k * x, y, z))); c -= (1 if k < 0 and o.way == "front" else 0)
            px = [(-1, 0, lash), (-1, k, lash), (0, 0, c1), (1, 0, c2)] if k == far else [(-1, -k, lash), (-1, 0, lash), (-1, k, lash), (-2, 2 * k, lash), (0, -k, c1), (0, 0, white), (0, k, lash), (1, -k, c2), (1, 0, c1)]
            for dr, dc, q in px:
                if (r + dr, c + dc) in im: im[r + dr, c + dc] = q; (shine.add((r + dr, c + dc)) if q in (c1, white) else None)
        r, c = place(o.head((0, 5.6, -4.3)))
        for dc in ((-1, 0) if far is None else (0,)):
            if (r, c + dc) in im: im[r, c + dc] = lip
        return im, shine
    if got and o.way != "back" and o.pose.eyes != "shut":
        x, y, z, tones = got; far = dict(side=1, west=-1).get(o.way); dark = hx("#1c1430")
        for k in (-1, 1):
            r, c = place(o.head((k * x, y, z)))
            px = [(0, 0, 0), (1, 0, 2)] if k == far else [(0, 0, 0), (0, k, 1), (1, 0, 2)]
            for dr, dc, q in px:
                if (r + dr, c + dc) in im: im[r + dr, c + dc] = hx(tones[q]); shine.add((r + dr, c + dc))
            for dc in ((0, k) if k != far else (0,)):
                if (r - 1, c + dc) in im: im[r - 1, c + dc] = dark
    return im, shine


# ---- the people ---------------------------------------------------------------------------------------------------------------------------

def guard(way="front", pose=None):
    """The guard: a trident, a shell before him, a shell on his shoulder."""
    o, s, b, h = start(way, pose); tail(o); trunk(o); arm(o, 1, (8.4, 1.4, 13.6), (8.2, 5.0, 13.0)); trident(o, 1, (8.2, 5.4, 13.0), 17.0, -11.0)
    arm(o, -1, (8.6, 1.6, 13.4), (6.6, 6.2, 12.0), finned=False); s.group(o.grip(-1), .5); s.egg((-7.0, 8.2, 11.6), (5.7, 1.7, 5.8), "shell", tex=ribs).egg((-7.0, 8.6, 6.6), (2.2, 1.5, 1.4), "shell", tone=-.3)
    for k in (-1, 1): s.group(b, .5); s.egg((k * 6.3, -.2, 18.6), (3.5, 3.6, 2.5), "shell", tex=lambda p, n, a: np.where(np.sin(np.arctan2(p[:, 1], p[:, 0]) * 7) > .2, -.7, .3), roll=k * 18)
    face(o); s.group(h, .3); s.ring((0, -.4, 3.2), 5.7, .8, "gold", tone=.4); eyes(o); return o, dict(skin=TEAL, belly=CREAM, fin=CORAL, shell=SHELL, gold=BRASS, shaft=WOOD)


def netter(way="front", pose=None):
    """The fisher of men: a net over his arm with stones along its edge, and a hook."""
    o, s, b, h = start(way, pose, (0, 3.0, 20.8)); tail(o, flip=-1, thick=.92); trunk(o, wide=.92); arm(o, -1, (8.6, 1.0, 13.6), (8.6, 5.4, 12.2)); arm(o, 1, (8.6, 1.6, 15.0), (9.0, 5.0, 17.0))
    s.group(b, .5); s.bent((-9.4, 6.0, 13.4, 2.0), (-9.8, 6.6, 9.0, 3.4), (-9.0, 6.4, 4.4, 4.0), "net", tex=mesh); [s.egg((-9.0 + d, 7.4, 2.0 + abs(d) * .2), (1.2, 1.1, 1.1), "stone", tone=.3) for d in (-3.2, 0, 3.0)]
    s.group(b, .4); s.bent((-5.4, 3.4, 18.6, 1.0), (1.6, 5.8, 15.2, 1.1), (5.6, 2.4, 11.2, 1.0), "net", tone=.2)
    s.group(o.grip(1), .2); s.limb((9.0, 5.6, 12.0, .8), (9.0, 5.6, 22.0, .75), "shaft"); s.bent((9.0, 5.6, 22.0, .8), (9.2, 5.6, 27.0, .8), (12.6, 5.6, 24.4, .45), "gold", tone=.6)
    face(o, crest=.8); s.group(h, .5); s.egg((0, -1.2, 3.4), (6.3, 6.0, 3.2), "weed", tone=.1); [s.bent((k * 4.6, 1.6, 3.4, 1.3), (k * 7.0, 1.0, .0, 1.2), (k * 6.6, .6, -4.6, .7), "weed") for k in (-1, 1)]; eyes(o, tones=AMBER)
    return o, dict(skin=SEA, belly=CREAM, fin=ROSE, net=NET, stone=SHELL, gold=BRASS, shaft=WOOD, weed=WEED)


def singer(way="front", pose=None):
    """The one who sings the water up: hair of weed, a crown of coral, a pearl that shines."""
    o, s, b, h = start(way, pose, (0, 2.4, 21.6), nod=-14); tail(o, thick=.9); trunk(o, wide=.86); arm(o, -1, (7.6, 2.0, 13.4), (4.6, 6.6, 14.6), r=(1.9, 1.7, 1.4)); arm(o, 1, (7.8, 1.6, 14.0), (8.4, 5.6, 15.4), r=(1.9, 1.7, 1.4))
    s.group(o.grip(1), .2); s.limb((8.4, 6.2, 2.0, .85), (8.4, 6.2, 22.4, .75), "coral"); s.bent((8.4, 6.2, 21.6, .8), (5.4, 6.2, 24.4, .9), (6.0, 6.2, 27.6, .6), "coral").bent((8.4, 6.2, 21.6, .8), (11.6, 6.2, 24.0, .9), (11.0, 6.2, 27.8, .6), "coral"); s.egg((8.5, 6.4, 25.6), (2.1, 2.1, 2.1), "pearl", tone=.5)
    s.group(b, .5); s.egg((0, 3.2, 17.6), (5.0, 2.6, 1.5), "shell", tex=ribs, tone=.1); [s.egg((x, 5.0 - abs(x) * .22, 15.6 + abs(x) * .32), (.8, .8, .8), "pearl") for x in (-3.0, -1.0, 1.0, 3.0)]
    face(o, crest=0, snout=False); s.group(h, 1.0); s.egg((0, -1.8, 2.4), (6.8, 6.2, 4.9), "weed")
    s.egg((0, 6.4, -2.0), (5.6, 5.4, 5.0), "weed", op=CUT, k=.6)
    for k in (-1, 1): w = o.wave(.2 * k, 1.0); s.bent((k * 5.6, -.8, 2.4, 2.1), (k * 8.8, -.4, -4.0, 2.3), (k * 8.4 + w, .2, -11.6, 1.1), "weed", tone=.1 * k).bent((k * 3.0, -4.6, 1.4, 2.6), (k * 4.4, -6.4, -6.0, 2.8), (k * 4.0 + w, -5.4, -13.6, 1.3), "weed", tone=-.2)
    for x, r, z in ((-4.2, -22, 7.4), (-1.6, -8, 8.8), (1.6, 8, 8.8), (4.2, 22, 7.4)): s.group(h, .3); s.limb((x * .8, 2.6, 5.2, .9), (x * 1.25, 2.2, z, .5), "coral", tone=.4)
    eyes(o, 2.8, 5.9, -1.0, PINK); return o, dict(skin=ramp("3a2450 5a3c6e 80588c a87ea6 cca4bc e6c8cc f8e8e0"), belly=CREAM, fin=ROSE, weed=ramp("1c3244 264a58 34686a 4c8a7c 74ac90 a8ccac dcecd0"), coral=CORAL, pearl=PEARL, shell=SHELL)


def royal(way="front", pose=None):
    """The queen's own: four arms, two blades, more gold."""
    o, s, b, h = start(way, pose, (0, 2.8, 23.4), size=1.06); tail(o, thick=1.12); trunk(o, wide=1.12)
    for k in (-1, 1): arm(o, k, (9.0, .6, 10.6), (7.0, 5.6, 9.2), shoulder=(5.4, .2, 13.8), r=(2.1, 1.9, 1.7), finned=False); s.group(o.wrist(k), .3); s.ring((k * 7.4, 4.4, 9.6), 1.9, .7, "gold", tone=.4, pitch=70)
    for k in (-1, 1):
        arm(o, k, (10.0, 1.6, 15.6), (11.0, 5.0, 18.6), shoulder=(6.0, .0, 18.2), r=(2.6, 2.2, 1.9)); f = o.grip(k); s.group(f, .2); s.limb((k * 11.0, 5.4, 16.0, .9), (k * 11.0, 5.4, 20.0, .9), "shaft"); s.limb((k * 11.0 - 2.0, 5.4, 20.4, .8), (k * 11.0 + 2.0, 5.4, 20.4, .8), "gold", tone=.6)
        s.group(f, .2); s.bent((k * 11.0, 5.4, 20.8, 1.5), (k * 15.6, 5.4, 25.6, 1.9), (k * 12.4, 5.4, 32.0, .5), "blade", tone=.5)
        s.group(b, .5); s.egg((k * 7.2, -.2, 19.8), (4.1, 4.0, 2.7), "gold", tex=lambda p, n, a: np.where(np.sin(np.arctan2(p[:, 1], p[:, 0]) * 7) > .3, -.9, .2), roll=k * 18)
    s.group(b, .5); s.egg((0, 3.8, 15.0), (4.6, 2.4, 4.4), "gold", tex=bands, tone=-.1); s.egg((0, 6.0, 15.6), (1.5, 1.0, 1.7), "pearl", tone=.3)
    face(o, crest=1.25); s.group(h, .6); s.egg((0, -.8, 2.6), (6.7, 6.4, 3.6), "gold", tone=.1); s.egg((0, 5.6, 2.4), (1.5, 1.0, 1.7), "pearl", tone=.3); eyes(o, tones=COLD)
    return o, dict(skin=PLUMS, belly=CREAM, fin=CORAL, gold=BRASS, shaft=WOOD, blade=BLADE, pearl=PEARL)


def queen(way="front", pose=None):
    """She who rules the reef: twice as large as any of them, a crown of living coral, hair that floats as if in water, four arms: a trident, a pearl as large as a head, a fan of shell, and one that points at you."""
    o, s, b, h = start(way, pose, (0, 2.6, 31.4), size=1.66, nod=-10); o.fair = True; o.canvas = (112, 118, 96, 56); f = 1
    # Her tail goes round her once and a half, thick, and stands up behind her with a fin like a sail.
    w = o.wave(0, 1.2); s.group(b, 1.6); s.bent((0, -.4, 16.0, 4.6), (-1.0, .2, 9.4, 5.8), (1.4, 3.8, 4.4, 5.6), "skin", tex=scales).bent((1.4, 3.8, 4.4, 5.6), (10.6, 5.4, 3.8, 5.3), (12.6, -3.0, 3.6, 4.8), "skin", tex=scales)
    s.bent((12.6, -3.0, 3.6, 4.8), (9.6, -11.4, 3.4, 4.2), (-2.0, -11.0, 3.2, 3.6), "skin", tex=scales).bent((-2.0, -11.0, 3.2, 3.6), (-13.6, -10.4, 3.0, 3.0), (-15.0, -2.6, 4.0, 2.3), "skin", tex=scales).bent((-15.0, -2.6, 4.0, 2.3), (-16.0, 2.0, 7.0, 1.9), (-13.6 + w, 2.6, 12.0, 1.2), "skin")
    s.group(b, .5); [s.egg((-14.0 + w + dx, 2.8, 14.6 + dz), (1.3, .9, 3.9), "fin", tex=rays(), roll=r, tone=t) for dx, dz, r, t in ((-2.6, .2, -34, .1), (-.4, 1.6, -6, .5), (1.8, .8, 24, .2))]
    s.group(b, .8); s.egg((0, 4.2, 13.4), (3.5, 2.4, 4.4), "belly", tex=bands); s.egg((1.0, 7.6, 5.8), (4.3, 2.8, 3.2), "belly", tex=bands, roll=18)
    for x, y, z, r in ((13.6, -1.4, 8.4, 2.3), (11.0, -7.8, 7.6, 2.2), (4.6, -11.6, 6.8, 2.0), (-4.0, -11.8, 6.2, 1.8)): s.egg((x, y, z), (2.1, 2.1, r), "fin", tone=.1)
    # Her body, a girdle of gold at her hips with pearls hanging from it, a collar of shell.
    s.group(b, 1.6); s.turned((0, -.2, 0), [(12.0, 4.6), (17.0, 3.6), (21.0, 4.6), (24.4, 5.2), (26.4, 2.6), (28.4, 2.2)], "skin"); s.group(b, .8); s.egg((0, 3.2, 20.6), (3.2, 1.8, 3.8), "belly", tex=bands, tone=.1)
    s.group(b, .4); s.turned((0, -.1, 0), [(12.6, 5.0), (14.6, 4.7)], "gold", tone=.2); [s.egg((x, 5.0 - .14 * abs(x), 12.0 - (x % 2) * .4), (.95, .9, 1.0), "pearl") for x in (-3.4, -1.1, 1.2, 3.5)]; s.group(b, .5); s.egg((0, 1.6, 25.0), (6.0, 4.4, 1.7), "shell", tex=ribs, tone=.2); s.egg((0, 5.8, 24.2), (1.3, 1.0, 1.4), "pearl", tone=.4)
    for k in (-1, 1): s.group(b, .5); s.egg((k * 6.2, -.2, 25.4), (3.3, 3.2, 2.1), "shell", tex=lambda p, n, a: np.where(np.sin(np.arctan2(p[:, 1], p[:, 0]) * 7) > .2, -.8, .3), roll=k * 20, tone=.1)
    # Her arms: the upper ones with trident and pearl, the lower ones with a fan and an open hand.
    arm(o, -1, (8.6, 1.4, 16.6), (9.8, 5.4, 14.6), shoulder=(4.4, .2, 20.6), r=(1.7, 1.5, 1.3), finned=False); s.group(o.wrist(-1), .3); [s.egg((-11.4 + math.sin(t) * 3.4, 6.4, 15.4 + math.cos(t) * 3.4), (1.2, .7, 3.4), "shell", roll=math.degrees(t), tone=.1 + .5 * (i % 2)) for i, t in enumerate((-1.5, -1.0, -.5, 0, .5))]
    arm(o, 1, (8.4, 2.0, 17.0), (6.2, 7.2, 16.6), shoulder=(4.4, .2, 20.6), r=(1.7, 1.5, 1.3), finned=False)
    arm(o, 1, (10.0, .8, 22.6), (12.8, 4.6, 23.4), shoulder=(5.4, .0, 24.6), r=(2.0, 1.8, 1.5)); trident(o, 1, (12.8, 5.0, 23.4), 19.6, -21.6)
    arm(o, -1, (10.4, .8, 23.6), (13.0, 4.0, 28.4), shoulder=(5.4, .0, 24.6), r=(2.0, 1.8, 1.5)); s.group(o.wrist(-1), .3); s.egg((-13.2, 4.6, 32.6), (3.2, 3.2, 3.2), "pearl", tone=.3)
    # Her head: a fine face, hair that floats to both sides, and the crown.
    fair(o); s.group(h, 1.0); s.egg((0, -2.0, 2.8), (6.7, 6.0, 5.2), "weed"); s.egg((0, 6.6, -1.6), (5.2, 5.6, 5.6), "weed", op=CUT, k=.6)
    for k in (-1, 1):
        v = o.wave(.25 * k, 1.1)
        for (x0, y0, z0, r0), (x1, y1, z1, r1), (x2, y2, z2, r2), t in (((5.4, -.8, 3.0, 2.2), (9.6, -1.0, 1.0, 2.5), (11.4, -.4, -5.4, 1.1), .2), ((4.8, -2.6, 1.6, 2.4), (8.4, -4.0, -5.0, 2.7), (8.2, -3.0, -13.0, 1.1), -.1), ((2.6, -5.0, 1.0, 2.6), (4.6, -7.0, -7.0, 2.9), (4.4, -6.0, -16.0, 1.2), -.3)): s.bent((k * x0, y0, z0, r0), (k * x1, y1, z1, r1), (k * x2 + v, y2, z2, r2), "weed", tone=t)
    for x, z, t in ((-5.2, 8.6, .1), (-2.8, 11.0, .3), (0, 12.6, .6), (2.8, 11.0, .4), (5.2, 8.6, .2)): s.group(h, .3); s.limb((x * .78, 2.4, 5.0, 1.0), (x * 1.2, 2.0, z, .55), "coral", tone=t); s.limb((x * 1.0, 2.2, 5.0 + (z - 5) * .55, .7), (x * 1.0 + (1.7 if x >= 0 else -1.7), 2.0, 5.4 + (z - 5) * .80, .45), "coral", tone=t)
    s.group(h, .3); s.ring((0, -.4, 4.6), 5.5, .8, "gold", tone=.5); s.egg((0, 5.4, 4.8), (1.2, .9, 1.4), "pearl", tone=.5)
    o.size_ = 1.72; eyes(o, 2.5, 5.7, -.4, PINK); return o, dict(skin=ramp("3a2a62 584486 7c66aa a08cc6 c2b2dc e0d4ec f8f2fa"), belly=ramp("6c5c88 9888ae bcaecb d8ccdf ece2ec f8f3f7 ffffff"), fin=ramp("4a1450 7a2468 b03c78 de6280 f6967e fcc89c ffeccc"), weed=ramp("16384c 1f5468 2f7a84 4ca49a 7accae b4e6c4 e6f8dc"), coral=CORAL, pearl=ramp("6a86bc 92aed6 b6cfea d4e6f6 ecf6fe ffffff ffffff"), shell=SHELL, gold=BRASS, shaft=BRASS)


def puffer(n=0, way="front", pose=None, air=None):
    """A pufferling. Whoever strikes it makes it angry, and the angrier it is the larger: four sizes, from one that fits in two hands to one that fills a room. air: how far it has breathed in since (0 to 1)."""
    R = (5.4, 9.0, 13.6, 20.5)[n]; R += (air or 0) * (0, 9.0 - 5.4, 13.6 - 9.0, 20.5 - 13.6)[min(3, n + 1)] * .45; up = R + 3.4 + o_lift(pose); o = One(way, (0, 0, 20), pose=pose or Pose(), size=1.0, nod=-8); s, b = o.s, o.body; o.canvas = (96, 92, 78, 48)
    c = (0, 0, up); s.group(b, 1.0); s.egg(c, (R, R * .98, R * .92), "back", tex=lambda p, nn, a: np.where((np.sin(p[:, 0] * (9. / R) + 1) * np.sin(p[:, 1] * (9. / R)) * np.sin(p[:, 2] * (9. / R) + .6) > .30), -1.0, .1)); s.group(b, .6 + .05 * R); s.egg((0, R * .16, up - R * .24), (R * .93, R * .90, R * .76), "belly", tone=.1)
    # its spines: short knobs on a small one, and long on a large one, all over it in rings
    many = (0, 9, 11, 13)[n]
    for j, lat in enumerate(((), (-25, 15, 52), (-38, -8, 22, 55), (-45, -20, 5, 30, 58))[n]):
        m = max(4, int(many * math.cos(math.radians(lat)) + .5))
        for i in range(m):
            a = pi2 * (i + .5 * (j % 2)) / m; d = np.array([math.sin(a) * math.cos(math.radians(lat)), math.cos(a) * math.cos(math.radians(lat)), math.sin(math.radians(lat))]); q = np.array(c) + d * R * .93; long = (0, 2.6, 4.0, 5.6)[n] * (1 + .25 * (air or 0))
            s.group(b, .25); s.limb((*q, .95 + .05 * R), (*(q + d * long), .35), "spine", tone=.5)
    w = o.wave(0, 1.0)
    for k in (-1, 1): s.group(b, .4); s.egg((k * (R + 1.0), R * .05, up + .2 + w * k * .5), (1.6 + R * .10, .8, 1.5 + R * .12), "fin", tex=rays(), roll=k * 24, tone=.3)
    s.group(b, .5); s.egg((0, -R - 1.6, up + .8), (1.0, 1.8 + R * .12, 2.2 + R * .14), "fin", tex=rays(), tone=.1); s.group(b, .5); s.egg((0, -.5, up + R * .96), (.9, 1.6 + R * .15, 1.0 + R * .09), "fin", tone=.2)
    # a small mouth, pursed, and brows that come down as it grows
    s.group(b, .5); s.egg((0, R * .97, up - R * .20), (1.5 + R * .05, 1.1, 1.1 + R * .04), "lip", tone=.3)
    for k in (-1, 1): s.group(b, .6); s.egg((k * R * .46, R * .80, up + R * .26), (1.4 + R * .09, 1.2, 1.3 + R * .08), "back", tone=.4, roll=-k * (0, 12, 22, 30)[n])
    o.puff = (n, R, up); back = (ramp("3c4a3a 5c7048 86965a b4b86c dcd488 f2e8ac fff8d8"), ramp("5a3c30 84583a b47e44 dca654 f2ca74 fbe4a4 fff6da"), ramp("541c30 842e38 b84a40 de6e4c f49a62 fcc890 ffeccc"), ramp("3c1030 621a38 942a40 c2443e e66e48 f9a464 ffdca8"))[n]
    return o, dict(back=back, belly=ramp("6a5a5c 94807a beaa98 dccab0 f0e2c8 faf2de ffffff"), spine=ramp("5a4450 826a6c ae968a d4c0a6 eedec0 fbf2dc ffffff"), fin=CORAL if n else ramp("2c4a4c 40706a 5c988a 86bca2 b4d8b8 dcecd0 f6faea"), lip=ROSE)


def o_lift(pose): return pose.lift if pose else 0


def puffed(n=0, way="front", pose=None, air=None):
    """Its picture, its eyes set by hand: round and surprised while it is small, a slant of fire when it is not."""
    o, dress = puffer(n, way, pose, air); im, shine = finish(o, dress); _, R, up = o.puff; dark, white, fire, deep = hx("#1c1430"), hx("#fbf6ea"), hx("#ffb038"), hx("#e04a28")
    if way == "back": return im, shine
    far = dict(side=1, west=-1).get(way)
    for k in (-1, 1):
        r, c = place(o.body((k * R * .50, R * .88, up + R * .10)))
        small = [(-1, 0, dark), (-1, k, white), (0, 0, dark), (0, k, dark)] if k != far else [(-1, 0, dark), (0, 0, dark)]; e = (1, 1, 2, 3)[n]
        if n == 0: px = small
        else:
            px = [(dr, k * dc, white if dr == 0 and dc == e else fire if dr < e and dc > 0 else deep) for dr in range(e + 1) for dc in range(e + 1)] + [(-1, k * dc, dark) for dc in range(-1, e + 1)] + [(-1 - 1, k * dc, dark) for dc in range(1, e + 1)][: (0 if n < 2 else 9)]
            if k == far: px = [q for q in px if abs(q[1]) < 2]
        for dr, dc, q in px:
            if (r + dr, c + dc) in im: im[r + dr, c + dc] = q; (shine.add((r + dr, c + dc)) if n and q is not dark else None)
    return im, shine


ALL = dict(guard=guard, netter=netter, singer=singer, royal=royal, queen=queen)

if __name__ == "__main__":
    from PIL import Image
    who = sys.argv[2:] or list(ALL); z = 6; cells = [[puffed(k, w)[0] for w in ("front", "side", "west", "back")] for k in range(4)] if who == ["puffer"] else [[finish(*ALL[n](w))[0] for w in ("front", "side", "west", "back")] for n in who]; W, H = (62, 66) if who == ["puffer"] else (80, 92) if who == ["queen"] else (44, 54); im = Image.new("RGB", (4 * W, len(cells) * H), (196, 182, 156))
    for j, row in enumerate(cells):
        for i, pic in enumerate(row): [im.putpixel((i * W + W // 2 + c, j * H + H - 10 + r), tuple(int(v) for v in q)) for (r, c), q in pic.items() if 0 <= W // 2 + c < W and 0 <= H - 10 + r < H]
    im.resize((im.width * z, im.height * z), Image.NEAREST).save(sys.argv[1]); print(sys.argv[1], im.size)
