# More for iron and steel, at home (milestone 31; the owner, 2 January 2027: "This also enables us to see what stages miss more and what stages miss less. Both items as well as ways to find those such as enemies etc. we need MANY more enemies in the future too!"): first looks. Four with the
# beasts' kit (living.py), and a king with the skeletons' (undead.py).
#
#   python3 -W ignore tools/mockups/foes/more.py out.png [names]
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math
import numpy as np
from living import *
from beyond import Peepers, cracked, tufts
import beyond as B

COAL = ramp("1c1622 282030 3a303c 50434a 6c5b5c 8e7c76 b4a294"); FIRE = ramp("7a1c14 b83a1c e8682a fc9c3c ffca60 ffecA0 fffbe0".lower()); STONE = ramp("35323f 504c58 73707a 97949a bab7b6 dad7d0 f4f1e8"); MOSS = ramp("1e3a26 2e5630 44763a 609848 84b858 b0d67c e4f4b4")
WARM = ("#fff2b8", "#ffc24a", "#e8782a")


def torchling(way=0, n=1, step=0.0, sleep=0.0):
    """A Torchling: a live coal with its own flame for hair. It sits in a torch of yours and looks like its light; it eats the flame, and is a size larger for each. n: how many it has had (0 to 2)."""
    s = new(); s.marks = []; R = (4.3, 6.2, 8.8)[n]; w = math.sin(step * 2 * math.pi); lift = .5 * abs(w); f = Frame((0, 0, R + 2.0 + lift)); q = R / 6.2
    s.group(f, 1.4); s.egg((0, 0, 0), (R, R * .94, R * .92), 'coal', tex=lambda p, nn, a: np.where(np.sin(p[:, 0] * 1.5 / q + 1.3) * np.sin(p[:, 1] * 1.4 / q + p[:, 2] * 1.7 / q) > .5, .7, 0))
    if n: s.group(f, .15); s.egg((0, R * .82, R * .10), (R * .62, R * .22, R * .27), 'soot', tone=-.6)
    for k in (-1, 1):                                                                                # two stumps to walk on, and when it is large two fists
        d = w * k * 1.6 * q; s.group(f, .5); s.egg((k * R * .44, .5 + d, -R * .96 - lift), (R * .30, R * .36, R * .28), 'coal', tone=.3)
        if n: s.group(f, .6); s.egg((k * R * 1.04, R * .30 - d, -R * .18), (R * .24, R * .24, R * .26), 'coal', tone=.5)
    # its hair: tongues of fire that stand up and lean with the wind, the middle one highest
    v = math.sin(step * 2 * math.pi + .9); hot = lambda p, nn, a: np.clip(1.5 - (p[:, 2] - R * .55) * .17 / q - .22 * np.hypot(p[:, 0], p[:, 1]) / q, -1.3, 1.9)
    c_, s_ = math.cos(math.radians(way)), math.sin(math.radians(way))                                 # (fire has no front: its tongues stand as they do whichever way it goes)
    for x, y, r, h, lean in ((0, -.1, .62, 2.35, .30), (-.42, .02, .46, 1.65, -.34), (.44, -.04, .44, 1.50, .52), (-.16, -.44, .44, 1.75, -.1), (.20, .36, .36, 1.30, .2), (-.66, -.16, .30, 1.10, -.5), (.68, -.18, .28, 1.02, .6)):
        g = lambda a, b, z: ((a * c_ - b * s_) * R, (a * s_ + b * c_) * R, R * z)
        s.group(f, .35); s.bent((*g(x, y, .56), r * R), (*g(x + lean * .30 + .10 * v, y, .56 + h * .48), r * R * .66), (*g(x + lean * .8 - .12 * v, y * .9, .56 + h), .3), 'fire', tex=hot, tone=-.1)
    # two lights in the hollow; asleep in its torch they are shut
    if sleep < .5: s.marks.append(Peepers(f, ((-R * .36, R * .84, R * .14), (R * .36, R * .84, R * .14)), {0: ["l", "L"], 1: ["l", "L"], 2: ["ll", "lL", "LD"]}[n], dict(l=WARM[0], L=WARM[1], D=WARM[2]), 'lLD'))
    s.hot = ['fire', 'glow']
    return s, dict(coal=COAL, soot=ramp('140f1a 1c1624 241c2c 2c2234 342a3c 3e3346 4a3e52'), fire=FIRE, glow=FIRE), dict(soot=dict(cast=0, gloss=0), coal=dict(soft=6, gloss=.1, paint=cracked('glow', 3.6 * q, .30, 5, where=lambda p, nn: p[:, 2] < R * .5, hot=('3', '4')), also=('glow',)), fire=dict(soft=5, gloss=0, cast=0, contrast=.5, edge=.3))


def cairn(way=0, step=0.0, apart=0.0, seed=3):
    """A Cairn: flat stones one on another, as somebody lays them to mark a way. Nobody laid these. apart: 0 it stands, 1 it lies about as loose stones."""
    s = new(); s.marks = []; rng = np.random.RandomState(seed); w = math.sin(step * 2 * math.pi); t_ = 1 - apart
    face_ = lambda sd: (lambda p, n, a: np.where(np.sin(p[:, 0] * 1.1 + sd) * np.sin(p[:, 1] * 1.3 + sd * 2) > .62, -.5, np.where(np.sin(p[:, 0] * .8 + sd * 3) * np.sin(p[:, 1] * .9 - sd) > .6, .4, 0)))
    sizes = ((11.0, 8.8, 3.5), (8.4, 7.4, 3.0), (9.4, 7.2, 2.7), (6.4, 5.8, 2.7), (6.6, 6.0, 4.0)); lies = ((-11, 4.0), (11.5, 1.5), (-1, -9.5), (3.6, 9.0), (-5.6, -2.0)); z = 0.0; top = None
    for i, (a, b, c) in enumerate(sizes):
        sway = .9 * w * (1 if i % 2 else -1) * (.5 + .22 * i); x0, y0 = (rng.uniform(-.9, .9) + sway, rng.uniform(-.6, .6)); zc = z + c * .92; z += c * 1.78
        x, y, h = x0 * t_ + lies[i][0] * apart, y0 * t_ + lies[i][1] * apart, zc * t_ + c * .8 * apart
        g = Frame((x, y, h), turn(yaw=rng.uniform(-24, 24), roll=rng.uniform(-5, 5) * t_ + 2 * sway)); s.group(g, .18)
        # a stone: a flat round with its rim cut by a few planes, as the beach's boulders are
        s.egg((0, 0, 0), (a, b, c), 'stone', tex=face_(i * 1.7 + 1), tone=(.0, .15, -.1, .2, .3)[i])
        s.box((0, 0, 0), (a * .86, b * .86, c * .62), 'stone', soft=1.6, yaw=rng.uniform(-20, 20), tone=(.0, .15, -.1, .2, .3)[i])
        for k in range(3): u = k * 120 + rng.uniform(-30, 30); cu, su = math.cos(math.radians(u)), math.sin(math.radians(u)); s.box((cu * (a + 5.6), su * (b + 5.6), rng.uniform(-.5, .5)), (6, 9, 9), 'stone', yaw=u, op=CUT, k=.5)
        if i in (0, 2, 4): s.group(g, .3); s.egg((-a * .34, -b * .2, c * .74), (a * .46, b * .42, c * .34), 'moss', tone=.2, tex=tufts(1.2, .7))
        top = g if i == 4 else top; under = g if i == 3 else None
    # two lights in the dark of the crack under the topmost stone
    e = Frame((0, 0, -3.3 * t_ - .6), within=top); s.group(e, .1); s.egg((0, 3.4, .2), (4.6, 2.6, 1.5), 'dark', tone=-1)
    if apart < .5: s.marks.append(Peepers(e, ((-2.3, 5.4, .6), (2.3, 5.4, .6)), ["l", "L"], dict(l=WARM[0], L=WARM[1]), 'lL'))
    # its hands: two pebbles that go along beside it
    for k in (-1, 1): s.group(Frame((0, 0, 0)), .4); s.egg((k * (13.2 - 2 * apart), 3.0 - 1.6 * w * k, (8.6 + .8 * w * k) * t_ + 1.8 * apart), (2.9, 2.6, 2.3), 'stone', tone=.25, roll=k * 20)
    s.hot = []
    return s, dict(stone=STONE, moss=MOSS, dark=ramp("16121e 1c1624 221a2a 281f31 2e2438 342a3e 3a2f44")), dict(stone=dict(soft=6, gloss=0, contrast=1.15), moss=dict(gloss=0), dark=dict(cast=0, gloss=0))


MUD = ramp("241c22 372b2e 4e3e3a 69564a 88725e ab967a cebd9c")
def lanternjaw(way=0, gape=0.0, step=0.0, sunk=0.0):
    """The Lanternjaw: it lies in the loam with its mouth shut and lets a light hang out before it. Whoever comes to see what shines there has come near enough. gape: how far open; sunk: how far in the ground."""
    s = new(); s.marks = []; f = Frame((0, 0, -7.0 * sunk)); w = math.sin(step * 2 * math.pi); wart = lambda p, n, a: np.where(np.sin(p[:, 0] * 1.3) * np.sin(p[:, 1] * 1.5 + 1) * np.sin(p[:, 2] * 1.1) > .34, .9, np.where(np.sin(p[:, 0] * .9 + 2) * np.sin(p[:, 1] * 1.1) > .72, -.8, 0))
    s.group(f, 2.2); s.egg((0, -4.0, 6.0), (11.4, 10.6, 5.6), 'hide', tex=wart); s.egg((0, -12.0, 4.4), (6.6, 6.4, 3.8), 'hide', tex=wart, tone=-.1); s.group(f, .8); s.egg((0, -18.6, 5.0), (1.4, 3.6, 3.6), 'fin', tone=.2)
    for k in (-1, 1): d = 1.4 * w * k; s.group(f, 1.0); s.bent((k * 9.0, -2.0, 3.4, 2.4), (k * 13.4, .6 + d, 3.4, 2.1), (k * 14.8, 4.2 + d, 1.6, 2.4), 'hide', tone=.1); [(s.group(f, .2), s.limb((k * 14.8 + 1.5 * i, 5.2 + d, 1.6, .9), (k * 15.0 + 2.2 * i, 8.2 + d, .8, .4), 'claw', tone=.4)) for i in (-1, 0, 1)]
    # the lower jaw: broad as a spade, its teeth stand up over the lip
    s.group(f, 1.2); s.egg((0, 4.6, 3.4), (11.0, 7.6, 3.2), 'hide', tex=wart, tone=.15); s.group(f, .3); s.egg((0, 5.4, 5.0), (8.6, 6.0, 1.9), 'mouth', tone=-.2)
    u = Frame((0, -4.6, 7.4), turn(pitch=-46 * gape), within=f); s.group(u, 1.4); s.egg((0, 6.4, .9), (10.6, 9.4, 3.9), 'hide', tex=wart, tone=.1)
    if gape > .2: s.group(u, .3); s.egg((0, 7.4, -1.6), (8.4, 7.2, 1.8), 'mouth', tone=.3); s.group(f, .3); s.egg((0, 1.6, 6.4), (8.8, 6.4, 5.4), 'mouth', tone=-.7)
    for t, l in ((-1.2, 2.6), (-.78, 4.2), (-.34, 2.2), (.12, 3.0), (.55, 4.4), (1.0, 2.4)): x, y = math.sin(t) * 9.8, 4.4 + math.cos(t) * 6.9; s.group(f, .12); s.limb((x, y, 5.0, .9), (x * .99, y + .2, 5.0 + l, .3), 'tooth', tone=.3)
    for t, l in ((-.72, 2.0), (-.30, 2.8), (.34, 2.2), (.80, 2.8)): x, y = math.sin(t) * 9.2, 6.6 + math.cos(t) * 8.4; s.group(u, .12); s.limb((x, y, -1.0, .8), (x, y + .1, -1.0 - l, .3), 'tooth', tone=.3)
    for k in (-1, 1): s.group(u, .6); s.egg((k * 5.0, 4.0, 4.2), (2.4, 2.3, 2.1), 'hide', tone=.3)
    # the light it hangs out: a stalk from its brow, up and over, and at its end a lamp that could be a glowcap
    s.group(u, .3); s.bent((0, 5.0, 4.0, 1.0), (.6, 7.0, 15.5, .7), (0 + .8 * w, 16.6, 14.6, .5), 'hide', tone=.5); l = Frame((.8 * w, 17.2, 12.4), within=u); s.group(l, .2); s.egg((0, 0, 0), (2.5, 2.4, 2.7), 'lamp', tone=1.0); s.group(l, .15); s.egg((0, 0, 2.2), (1.5, 1.4, .9), 'hide', tone=.2)
    for x, y, z, r in ((-6.0, -6.0, 10.4, 3.8), (4.4, -9.4, 9.2, 3.4), (7.4, -1.4, 9.6, 2.6), (-1.0, -12.6, 7.6, 2.8), (-8.6, .4, 8.6, 2.2)): s.group(f, .3); s.egg((x, y, z), (r, r * .9, r * .30), 'moss', tone=-.1, tex=tufts(1.1, .8))
    s.marks.append(Peepers(u, ((-5.0, 6.0, 4.9), (5.0, 6.0, 4.9)), ["ll", "kL"], dict(l=WARM[1], L=WARM[0], k='#2a1c20'), 'lL')); s.hot = ['lamp']
    return s, dict(hide=MUD, fin=ramp("3a2630 5a3a3e 86564c b07e5e d0a67c eacca0 faecce"), claw=ramp("6a5a62 948488 bcb0a8 ded4c4 f6efdc fffdf2 ffffff"), mouth=ramp("2a0e1c 4a1a2a 742c3a a0464c c86c62 e69c84 f8d0b4"), tooth=ramp("5a4c4c 84746a aa9a86 ccbea2 e6dcc0 f6f0da fffdf0"), lamp=ramp("1c8c80 34b4a0 64dcc0 a0f4dc d0fff0 f0fffa ffffff"), moss=MOSS), dict(hide=dict(soft=6, gloss=.1), moss=dict(gloss=0), lamp=dict(cast=0, contrast=.4, gloss=0), tooth=dict(cast=.3))


# --- a king, with the skeletons' own bones (undead.py) ---
def king(way='front', pose=None, size=1.5):
    """The Barrow King: he sits in the dark of his mound, and gets up when somebody lifts the lid of his chest. A crown that has sunk over his brow, a cloak that was purple, a sword as long as himself."""
    import undead as U
    o = U.One(way, (0, 2.0, 21.4), pose=pose, size=size, nod=-8); D = dict(bone=U.BONES, pit=U.PIT, leather=U.LEATH if hasattr(U, 'LEATH') else U.RUSTS, steel=U.OLDB, gold=ramp("4a2a18 7a4c1c ae7a26 dcac38 f6d660 ffee9c fffbd8"), cloak=ramp("1e1638 302152 48316f 64488e 8467ac a890c8 d2c4e4"), fur=ramp("4a4450 6c6672 928c94 b6b0b2 d4cecb ece8e2 fbf8f2"), rust=U.RUSTS, gem=ramp("0e4a50 14787c 26a8a2 58d4c4 a0f0de d4fcf0 ffffff"), blade=ramp("22303e 384c5c 546e7c 789499 a2b8b6 ccdcd4 f2f8f0"))
    s, b, h_ = o.s, o.body, o.head; p = U.frame(o); v = o.wave(0, 1.2); fold = U.folds(6, .9, 11)
    # the cloak: hangs from his shoulders to the floor behind him, torn along its hem, a collar of fur gone grey
    s.group(b, 1.2); s.turned((0, -2.4, 0), [(1.0, 7.6), (5.0, 7.2), (10.0, 6.4), (13.6, 5.6), (15.2, 3.6)], 'cloak', tone=-.1, tex=fold); s.egg((0, 7.6, 6.6), (5.4, 7.2, 9.4), 'cloak', op=U.CUT, k=.5)
    for i, (x, l) in enumerate(((-6.4, 2.2), (-3.4, 3.6), (0, 2.4), (3.4, 3.8), (6.4, 2.0))): s.group(b, .3); s.bent((x, -5.6 + .12 * x * x, 2.8, 2.1), (x * 1.06, -6.6 + .12 * x * x, .9, 1.7), (x * 1.1 + v * .4, -7.2 + .12 * x * x, 1.6 - l * .5, .4), 'cloak', tone=-.2 + .3 * (i % 2))
    for i in range(9): t = -2.3 + i * .575; s.group(b, .3); s.egg((math.sin(t) * 5.5, -.4 + math.cos(t) * 3.9, 14.2 + .3 * (i % 2)), (1.9, 1.8, 1.5), 'fur', tone=.1 + .4 * (i % 2))
    s.group(b, .2); s.egg((0, 4.0, 13.4), (1.3, .9, 1.3), 'gem', tone=.5); s.group(b, .4); s.turned((0, 0, 0), [(3.0, 5.0), (5.0, 4.7), (7.2, 4.2)], 'rust', tone=-.4, tex=U.folds(5, .9, 7)); s.group(b, .2); s.ring((0, 0, 7.4), 4.4, .8, 'gold', tone=.0)
    # the head, and the crown on it: a broad band, five points, one broken off
    U.skull(o); s.group(h_, .35); s.turned((0, -.2, 2.6), [(0, 7.0), (2.4, 7.2)], 'gold', tone=.1); s.group(h_, .3); s.turned((0, -.2, 3.4), [(0, 5.6), (2.2, 5.6)], 'bone', tone=.0)
    for i in range(7): t = i * 2 * math.pi / 7; x, y = math.sin(t) * 6.7, -.2 + math.cos(t) * 6.3; h__ = 1.0 if i == 6 else 3.6; s.group(h_, .15); s.limb((x, y, 4.8, 1.3), (x * 1.04, y * 1.04, 4.8 + h__, .35), 'gold', tone=.5); s.group(h_, .1); (s.egg((x * 1.08, y * 1.08, 4.2), (.9, .8, .9), 'gem', tone=.6) if i % 2 == 0 else None)
    # the sword: in one hand, its point on the ground beside him
    X, Y, Z = p; f = o.grip(1); s.group(f, .2); s.limb((X, Y, Z - .8, .8), (X, Y + .2, Z + 3.6, .8), 'rust', tone=.2); s.egg((X, Y + .2, Z + 4.6), (1.3, 1.3, 1.3), 'gold', tone=.3); s.group(f, .2); s.limb((X - 3.2, Y, Z - 1.4, .9), (X + 3.2, Y, Z - 1.4, .9), 'gold', tone=.2); s.group(f, .15); s.box((X + .2, Y + .6, Z - 7.0), (1.7, .7, 5.6), 'blade', soft=.4, tone=.3, tex=lambda p_, n, a: np.where(np.abs(p_[:, 0]) < .4, -1.0, .1))
    o.size_ = size; return o, D


def king_look(way='front', pose=None):
    o, D = king(way, pose); im = o.draw(dict(D), canvas=(104, 110, 84, 52)); im = im[0] if isinstance(im, tuple) else im; out = {}
    for (r, c), q in im.items():
        light = .299 * q[0] + .587 * q[1] + .114 * q[2]
        if light < 42 and any((r + a, c + b) not in im for a, b in ((-1, 0), (1, 0), (0, -1), (0, 1))): by = 42 / max(light, 8.0); q = tuple(int(min(255, round(v * by))) for v in q[:3])
        out[(r, c)] = tuple(int(v) for v in q[:3])
    return out, {}


ROOM = dict(torchling=(44, 52, 42, 22), cairn=(50, 54, 44, 25), lanternjaw=(56, 56, 38, 28))
ALL = dict(torchling=torchling, cairn=cairn, lanternjaw=lanternjaw)

if __name__ == "__main__":
    from PIL import Image
    who = sys.argv[2:] or list(ALL); Z = 6; rows = []
    for n in who:
        if n == 'king':
            W, H, F_ = 76, 76, 62; im = Image.new('RGB', (W * 4, H), (70, 78, 74)); px = im.load()
            for i, y in enumerate(('front', 'side', 'west', 'back')):
                for (r, c), q in king_look(y)[0].items():
                    if 0 <= r + F_ < H and 0 <= c + W // 2 < W: px[i * W + c + W // 2, r + F_] = q
            rows.append(im); continue
        n, *more = n.split(":"); k = {a.split("=")[0]: float(a.split("=")[1]) for a in more}; k = {a: int(v) if a in ('n', 'seed') else v for a, v in k.items()}; W, H, F_, M_ = ROOM[n]; im = Image.new("RGB", (W * 4, H), (86, 92, 84)); px = im.load()
        for i, y in enumerate((0, 90, 270, 180)):
            pic, lit = B.L_shot(ALL[n](y, **k), y, ROOM[n])
            for (r, c), q in pic.items():
                if 0 <= r + F_ < H and 0 <= c + M_ < W: px[i * W + c + M_, r + F_] = tuple(int(v) for v in q[:3])
        rows.append(im)
    out = Image.new("RGB", (max(r.width for r in rows), sum(r.height for r in rows)), (40, 44, 52)); y = 0
    for r in rows: out.paste(r, (0, y)); y += r.height
    out.resize((out.width * Z, out.height * Z), 0).save(sys.argv[1]); print(out.size)
