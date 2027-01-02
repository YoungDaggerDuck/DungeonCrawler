# Who is still to come in the far lands (milestone 31; the owner, 2 January 2027: "we need MANY more enemies in the future too!"): first looks, made with the kit that the beasts, the hare and the spiders were made with (living.py), each of the land it lives in.
#
#   python3 -W ignore tools/mockups/foes/beyond.py out.png [names]
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math
import numpy as np
from living import *
from living import shot as L_shot

SNOWY = ramp("2c2f4c 4a5072 727c9c 9eaac2 c8d2e0 e9eff5 ffffff"); SNOWD = ramp("23253e 383d5c 565f80 7c87a4 a6b2c8 ced8e4 f2f6fa"); INK = ramp("16121e 221c2a 30283a 42384c 564a60 706478 a096a6"); ROSE = ramp("4a2038 7a3450 a8506a d0788a ecA4ac f8ccc8 fff0ea".lower())
HORN_ = ramp("3a2c38 5c4848 84695c ac9078 d0b898 eedcbc fff8e4"); HORND = ramp("2a2230 443843 64544f 877462 aa967c ccbc9c ece0c4"); ICE_ = ramp("1e3a66 2e5c94 4a8cc0 7abce0 aee0f2 dcf6fc ffffff"); TUSK = ramp("6a5a62 948488 bcb0a8 ded4c4 f6efdc fffdf2 ffffff")
ALIVE = dict(soft=4, gloss=.35)


def gone(p, n, a): return np.zeros(len(p))
def tufts(size=1.0, deep=.55):
    """Short fur: small locks that lie back and down."""
    return lambda p, n, a: np.where(np.sin(p[:, 0] * 2.1 / size + np.sin(p[:, 2] * 1.3 / size) * 1.6) * np.sin(p[:, 1] * 1.15 / size + p[:, 2] * 1.9 / size) > .36, deep, np.where(np.sin(p[:, 0] * 2.1 / size + 1.1 + np.sin(p[:, 2] * 1.3 / size) * 1.6) * np.sin(p[:, 1] * 1.15 / size + p[:, 2] * 1.9 / size + 1.3) > .52, -deep, 0.0))
def curls(size=1.0, deep=.8):
    """Wool: round curls beside each other."""
    def f(p, n, a):
        q = np.stack([p[:, 0], p[:, 1] * .8 + p[:, 2] * .6, p[:, 2] * .8 - p[:, 1] * .6], -1) / size; c = np.round(q / 2.3) * 2.3; c[:, 0] += .0; d = np.linalg.norm(q - c, axis=1); return np.where(d < .75, deep * .55, np.where(d > 1.45, -deep, 0))
    return f


class Peepers:
    """Eyes that stand out from somebody, each its own few letters laid on the middle of it: told for the one on our right from before, turned over for the other; from a side both look the way they go."""
    def __init__(m, f, places, rows, tones, shines='', down=0): m.f, m.p, m.rows, m.t, m.sh, m.d = f, places, rows, {k: hx(v) for k, v in tones.items()}, shines, down
    def lay(m, im, shine, T, way):
        if way == 'north': return
        for i, p in enumerate(m.p):
            r, c = S.place(np.asarray(T(m.f(p)), float)); R = m.rows if (way == 'east' or (way == 'south' and i == 1)) else [q[::-1] for q in m.rows]; h_, w_ = len(R), len(R[0])
            for a, row in enumerate(R):
                for b_, ch in enumerate(row):
                    k = (r - h_ // 2 + a + m.d, c - w_ // 2 + b_)
                    if ch in m.t and k in im: im[k] = m.t[ch]; (shine.__setitem__(k, m.t[ch]) if ch in m.sh else shine.pop(k, None))


# --- Whitefell ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

def wolf(way=0, step=0.0, howl=0.0, low=0.0):
    """A wolf of the snow: a great ruff and a broad head before a body that grows narrow, short strong legs, a tail like a brush. howl: its head thrown back; low: as it creeps."""
    s = new(); s.marks = []; f = Frame((0, 0, -1.4 * low)); h = Frame((0, 7.6, 14.0 - 3.4 * low), turn(pitch=-54 * howl + 5 * low), within=f); w = 2.4 * math.sin(step * 2 * math.pi)
    s.group(f, 2.4); s.egg((0, -6.4, 9.0), (4.7, 4.2, 4.5), 'fur', tex=tufts(1.3, .6)); s.egg((0, -1.6, 10.0), (4.6, 5.0, 4.6), 'fur', tex=tufts(1.3, .6)); s.egg((0, 2.8, 10.6), (5.4, 4.0, 5.6), 'fur', tone=.1)
    # the ruff: long locks all round its neck, lighter toward the front
    s.group(f, 1.1); s.egg((0, 3.8, 12.6 - 3 * low), (6.6, 3.9, 6.0), 'ruff', tex=tufts(1.5, .8))
    for i, (x, z, r) in enumerate(((-6.0, 11.6, -24), (6.0, 11.6, 24), (-4.9, 7.8, -12), (4.9, 7.8, 12), (-1.9, 6.4, -4), (1.9, 6.4, 4))): s.group(f, .6); s.egg((x, 4.9 - .1 * abs(x), z - 3 * low), (1.9, 1.7, 3.2), 'ruff', roll=r, tone=.25 + .2 * (i % 2))
    for k in (-1, 1):
        a, b = w * k, -w * k; z = 1.4 * low
        s.group(f, 1.5); s.limb((k * 3.2, 4.0, 7.6, 2.5), (k * 3.4, 4.4 + .6 * a, 3.6 + z, 1.9), 'fur', tone=.0); s.group(f, .8); s.limb((k * 3.4, 4.5 + a, 3.4 + z, 1.8), (k * 3.4, 4.9 + a, 1.4 + z, 1.8), 'pale', tone=.2); s.egg((k * 3.4, 5.8 + a, 1.1 + z), (2.0, 2.2, 1.2), 'pale', tone=.35)
        s.group(f, 1.6); s.egg((k * 3.6, -6.4 + .3 * b, 6.8), (2.4, 3.6, 4.0), 'fur', tone=.1); s.group(f, .8); s.limb((k * 3.7, -7.8 + .6 * b, 4.0 + z, 1.7), (k * 3.7, -7.0 + b, 1.4 + z, 1.6), 'pale', tone=.0); s.egg((k * 3.7, -6.0 + b, 1.1 + z), (1.9, 2.1, 1.2), 'pale', tone=.25)
    for i, (x, y, z) in enumerate(((-3.6, 1.0, 5.6), (3.6, 1.0, 5.6), (-3.4, -2.4, 5.4), (3.4, -2.4, 5.4), (-4.4, -9.0, 5.6), (4.4, -9.0, 5.6))): s.group(f, .6); s.limb((x, y, z + 1.4, 1.6), (x * 1.04, y - 1.4, z - 1.5, .4), 'fur', tone=-.2 + .3 * (i % 3 == 0))
    t = .9 * math.sin(step * 2 * math.pi + 1); s.group(f, 1.4); s.bent((0, -9.6, 10.4, 2.1), (t, -13.6, 8.6, 3.5), (1.8 * t, -16.4, 2.6, 1.3), 'fur', tex=tufts(1.3, .7), tone=.1); s.group(f, .7); s.egg((1.7 * t, -15.8, 4.2), (2.1, 2.1, 2.8), 'ruff', tone=.3, tex=tufts(1.2, .6))
    # the head: broad between the ears, pale cheeks and brows, a long face
    s.group(h, 1.7); s.egg((0, 1.2, 2.4), (5.9, 4.4, 4.5), 'fur'); s.group(h, 1.0); s.limb((0, 4.0, .6, 3.3), (0, 8.9, -1.3, 2.5), 'pale', tone=.05); s.group(h, .5); s.limb((0, 5.0, 3.4, 1.7), (0, 9.4, .9, 1.35), 'fur', tone=.25)
    for k in (-1, 1):
        s.group(h, .9); s.egg((k * 4.6, 2.2, -.2), (2.3, 2.2, 3.2), 'pale', roll=k * 26, tone=.15); s.group(h, .5); s.limb((k * 5.4, 1.2, .2, 1.3), (k * 7.0, .0, -2.6, .4), 'pale', tone=.3); s.group(h, .9); s.limb((k * 3.9, .4, 4.4, 2.7), (k * 5.0, -.8, 7.6, 1.05), 'fur', tone=-.1)
        if way % 360 == 0: s.group(h, .2); s.bent((k * 4.0, 2.9, 4.8, 1.1), (k * 4.4, 2.3, 6.0, .95), (k * 4.8, 1.3, 7.2, .3), 'ear', tone=-.1)
    s.group(h, .6); s.egg((0, 4.6, 4.6), (1.5, 1.6, 2.6), 'fur', tone=-.3, pitch=-30); s.group(h, .2); s.egg((0, 11.0, -.2), (1.5, 1.0, 1.1), 'ink', tone=.8); s.group(h, .15); [s.limb((k * 1.35, 9.9, -2.6, .55), (k * 1.35, 10.0, -4.0, .3), 'tusk', tone=.6) for k in (-1, 1)]
    if howl > .5: s.group(h, .3); s.egg((0, 9.0, -3.8), (1.5, 2.1, .9), 'ear', tone=-.9)
    s.marks.append(Drawn(h, (0, 5.4, 3.3), ["kk.....kk", ".kk...kk.", ".yYk.kYy.", ".oO...Oo."], ["kk..", ".kk.", "kYy.", ".oO."], ["..kk", ".kk.", ".yYk", ".Oo."], None, at=(1, 4), rat=(2, 2), lat=(2, 1), tones=dict(k='#20233c', Y='#fff6b8', y='#ffd050', o='#ffb040', O='#c86a28'), shines='YyoO'))
    def coat(p, n, tone, w_): c = f.back(p); return [((c[:, 2] > 12.0) & (c[:, 1] < 2.0) & (np.abs(c[:, 0]) < 3.0), None, -1.0), ((c[:, 2] < 7.2) & (np.abs(c[:, 1]) < 5.4), 'pale', -.3)]
    return s, dict(fur=ramp("1e2138 30365a 4a5278 6c769c 99a4c0 ccd6e6 f4f8fc"), ruff=ramp("3a3f62 5c648c 8690b2 b0bcd2 d6e0ec f2f6fb ffffff"), pale=ramp("4a5076 707aa0 9ca8c4 c6d2e2 e6eef6 fafcff ffffff"), ear=ROSE, ink=INK, tusk=TUSK), dict(fur=dict(ALIVE, paint=coat, also=('pale',)), ruff=dict(ALIVE), pale=dict(ALIVE), ink=dict(gloss=1.2))


def walrus(way=0, slide=0.0, rear=0.0):
    """Old Whiskers: as broad as a boat and one mass from his nose to his tail, thick rolls at his neck, two tusks one of which has broken short, ice in his moustache, and a harpoon that somebody has left in him long ago. rear: as he throws himself up."""
    s = new(); s.marks = []; f = Frame((0, 0, 0)); g = Frame((0, 0, 0), turn(pitch=-20 * rear), within=f); h = Frame((0, 13.2, 20.6), turn(pitch=2), within=g); rng = np.random.default_rng(7)
    # creases run round him, deep and close together at his neck, shallow along his back: light on the upper lip of each, dark under it
    def rolls(p, n, a):
        u = p[:, 1] * .80 + p[:, 2] * .62 + .9 * np.sin(p[:, 0] * .42) + .5 * np.sin(p[:, 0] * .9 + 1.0); near = np.clip((u - 9.0) / 7.0, 0, 1); q = np.mod(u, 4.4) / 4.4
        fold = np.where(q < .17, -1.5, np.where(q < .34, -.55, np.where(q > .84, .45, 0.0))) * near; fine = np.where(np.sin(p[:, 0] * 1.7 + 2.1 * np.sin(p[:, 1] * .6)) * np.sin(p[:, 1] * 1.5 + p[:, 2] * .7) > .62, -.55, 0.0) * (1 - near); return fold + fine
    s.group(g, 3.4); s.bent((0, -20.0, 4.6, 5.4), (0, -5.0, 10.6, 12.8), (0, 8.0, 17.6, 11.4), 'hide', tex=rolls); s.egg((0, 2.0, 11.0), (14.2, 10.6, 10.8), 'hide', tex=rolls); s.egg((0, 7.0, 7.6), (11.6, 7.4, 7.4), 'hide', tex=rolls)
    # hind flippers folded behind him like a fan, the front ones flat on the ground, their fingers told by lines
    fan = lambda p, n, a: np.where(np.sin(np.arctan2(p[:, 0], p[:, 1] + .01) * 9) > .45, -.8, .1)
    for k in (-1, 1): s.group(f, .7); s.egg((k * 4.4, -26.4, 1.7), (3.4, 6.2, 1.5), 'flip', yaw=-k * 24, tone=.0, tex=lambda p, n, a: np.where(np.mod(p[:, 0] * .9 + 40, 2.0) < .7, -.8, .1))
    for k in (-1, 1):
        s.group(g, 1.6); s.bent((k * 10.4, 6.0, 9.6, 5.6), (k * 15.6, 7.6, 6.0, 4.9), (k * 17.4, 11.4, 2.6, 3.2), 'hide', tone=.0); s.group(g, .9); s.egg((k * 19.0, 15.0, 1.5), (4.4, 6.4, 1.5), 'flip', yaw=-k * 22, tone=.2, tex=lambda p, n, a: np.where(np.mod(p[:, 0] * .95 + 40, 2.1) < .7, -.9, .1))
    # a small head on all that; his moustache is the largest thing on it
    s.group(h, 2.4); s.egg((0, .6, 2.2), (7.6, 6.6, 6.0), 'hide', tone=.15); s.egg((0, -3.6, .4), (8.8, 6.0, 6.4), 'hide', tex=rolls)
    dots = lambda p, n, a: np.where((np.mod(p[:, 0] * .9 + .45, 1.9) < .75) & (np.mod(p[:, 2] * 1.0 + .2, 1.9) < .75), -1.2, .1)
    for k in (-1, 1): s.group(h, .8); s.egg((k * 3.7, 7.0, -1.2), (4.8, 3.4, 3.9), 'snout', tone=.1, tex=dots)
    s.group(h, .4); s.egg((0, 9.2, 2.2), (2.5, 1.5, 1.5), 'ink', tone=.7); s.group(h, .5); s.egg((0, 6.4, -5.0), (3.2, 2.6, 2.0), 'hide', tone=-.9)
    s.group(h, .3); s.bent((-3.4, 8.2, -3.4, 1.8), (-4.6, 10.2, -9.0, 1.65), (-3.8, 9.8, -16.0, .6), 'tusk', tone=.2); s.bent((3.4, 8.2, -3.4, 1.8), (4.4, 10.0, -6.6, 1.7), (4.6, 10.2, -9.4, 1.5), 'tusk', tone=.1)
    for k in (-1, 1):
        for i, (x, z, l, d) in enumerate(((6.6, .6, 4.6, .6), (7.4, -1.4, 5.0, -.6), (6.8, -3.4, 4.2, -2.0))): s.group(h, .12); s.bent((k * x, 7.6, z, .6), (k * (x + l * .6), 8.0, z + .3, .5), (k * (x + l), 7.4, z + d - 1.2, .35), 'hair', tone=.4)
        s.group(h, .2); s.egg((k * 11.2, 7.6, -2.9), (.8, .8, 1.5), 'ice', tone=.3)
    for k in (-1, 1): s.group(h, .5); s.egg((k * 4.4, 5.0, 4.9), (2.4, 1.5, 1.0), 'hide', tone=.6, roll=k * 24)                   # (his brow, over each eye)
    # the snow he has slept under: it lies where he is flat, thick, with an edge
    lie = lambda p, n, a: np.where(np.sin(p[:, 0] * 1.1 + 1) * np.sin(p[:, 1] * .9) > .55, -.35, .1)
    for x, y, z, a_, b_, c_ in ((.4, -5.4, 23.0, 9.4, 7.4, 2.5), (5.4, -11.0, 19.0, 5.6, 5.0, 2.0), (-6.4, -8.4, 20.6, 5.4, 5.0, 2.1), (-3.0, -15.4, 15.4, 4.2, 3.4, 1.5)): s.group(g, 1.4); s.egg((x, y, z), (a_, b_, c_), 'snow', tone=.2, tex=lie)
    s.group(h, .8); s.egg((-.4, -2.0, 8.3), (5.6, 4.4, 1.6), 'snow', tone=.3, tex=lie)
    # the harpoon, its line trailing
    s.group(g, .25); s.limb((6.4, -3.4, 18.0, .8), (10.6, -9.4, 33.0, .7), 'wood', tone=.2); s.group(g, .2); s.ring((7.0, -4.4, 20.4), 1.3, .55, 'rope', tone=.4); s.bent((7.2, -4.2, 20.0, .5), (11.6, -4.4, 15.0, .5), (14.0, -7.0, 9.0, .45), 'rope', tone=.3)
    s.marks.append(Drawn(h, (0, 6.0, 4.0), ["nn.......nn", ".kk.....kk.", ".wb.....bw.", "..n.....n.."], ["nn.", ".kk", ".bw", "..n"], [".nn", "kk.", "wb.", "n.."], None, at=(1, 5), rat=(1, 1), lat=(1, 1), tones=dict(k='#1e1420', w='#fff0c8', b='#120e18', n='#4a3040')))
    def scars(p, n, tone, w_):
        c = f.back(p); x, y, z = c[:, 0], c[:, 1], c[:, 2]; got = [((np.abs(x - 6.0 - .4 * (z - 10)) < .6) & (z > 5) & (z < 16) & (y > 2), None, 1.3), ((np.abs(x - 9.0 - .4 * (z - 10)) < .5) & (z > 6) & (z < 14) & (y > 2), None, 1.1), ((z > 4) & (y < -2) & (np.sin(x * .9 + 3) * np.sin(y * .7) > .5), None, .6)]
        return got
    return s, dict(hide=ramp("1e1424 38242e 563a3e 785450 9c7462 bf9a7c e0c4a0"), snout=ramp("3a2430 644650 92705f bc9a7a dcc09a f2deba fff6e0"), flip=ramp("1a121e 2e1e2a 482f38 674648 8a6858 b08e74 d4b898"), ink=INK, tusk=TUSK, hair=ramp("7a6c74 a89ca0 d0c6b8 ece4d2 fffaea ffffff ffffff"), snow=ramp("54608a 7686b0 9cacce c2d0e6 e0eaf6 f6faff ffffff"), ice=ICE_, wood=BARK, rope=ramp("4c3a34 74583e a0804c c8a866 e4cc90 f8ecc4 fffbe8")), dict(hide=dict(soft=7, gloss=0, paint=scars), snow=dict(soft=5, gloss=0), snout=dict(soft=4, gloss=0), flip=dict(soft=5, gloss=0), tusk=dict(gloss=.5), ink=dict(gloss=1.0))


def ram(way=0, step=0.0, low=0.0):
    """The old ram: a hill of wool with thistles in it, horns that go round twice, a bell nobody has ever taken from him. low: his head down, as he makes ready."""
    s = new(); s.marks = []; f = Frame((0, 0, 0)); h = Frame((0, 12.6, 19.0 - 7.0 * low), turn(pitch=8 + 30 * low), within=f); w = 2.4 * math.sin(step * 2 * math.pi); C_ = curls(1.5, 1.3)
    for k in (-1, 1):
        for y, m in ((6.4, 1), (-7.6, -1)): d = w * k * m; s.group(f, 1.2); s.limb((k * 4.8, y, 8.0, 2.5), (k * 5.0, y + d * .6, 3.6, 2.0), 'skin'); s.group(f, .6); s.limb((k * 5.0, y + d, 3.0, 2.0), (k * 5.0, y + d + .5, 1.1, 2.1), 'hoof')
    s.group(f, 2.6); s.egg((0, -6.2, 15.6), (10.6, 9.6, 9.8), 'wool', tex=C_); s.egg((0, 3.4, 16.8), (11.0, 8.4, 10.6), 'wool', tex=C_, tone=.1); s.egg((0, 8.0, 20.4 - 2.4 * low), (8.0, 5.0, 7.4), 'wool', tex=C_, tone=.2); s.group(f, 1.0); s.egg((0, -16.0, 14.0), (2.6, 2.4, 3.6), 'wool', tex=C_)
    for i, (x, y, z, r) in enumerate(((-8.6, -2.0, 9.4, 2.6), (8.6, -2.0, 9.4, 2.6), (-8.0, 5.0, 8.8, 2.4), (8.0, 5.0, 8.8, 2.4), (-7.0, -10.4, 9.0, 2.5), (7.0, -10.4, 9.0, 2.5), (-3.0, 9.4, 9.4, 2.4), (3.0, 9.4, 9.4, 2.4))): s.group(f, .8); s.egg((x, y, z), (r, r * .9, r * 1.15), 'wool', tex=C_, tone=-.2)
    # thistles and grass that have taken root in him
    for x, y, z, k in ((-4.0, -6.0, 25.0, 1), (4.6, -9.4, 23.4, -1), (2.0, -1.4, 27.2, 1)):
        s.group(f, .2); s.limb((x, y, z - 1, .5), (x + .8 * k, y - .4, z + 4.4, .45), 'leaf', tone=.3); s.limb((x, y, z - .6, .7), (x - 2.0 * k, y, z + 1.8, .3), 'leaf', tone=.1); s.group(f, .2); s.egg((x + .9 * k, y - .4, z + 5.4), (1.4, 1.3, 1.3), 'leaf', tone=.1); s.egg((x + .9 * k, y - .4, z + 6.7), (1.5, 1.4, .9), 'bloom', tone=.4)
    # the head: long and dark, a fringe of wool over it
    s.group(h, 1.4); s.egg((0, 1.4, 2.6), (4.4, 4.0, 4.0), 'skin', tone=.2); s.limb((0, 3.6, 1.0, 3.3), (0, 8.2, -2.6, 2.3), 'skin', tone=.35); s.group(h, .8); s.egg((0, 1.4, 6.2), (4.0, 3.2, 2.2), 'wool', tex=C_, tone=.3); s.egg((0, 4.0, 4.9), (2.4, 1.6, 1.6), 'wool', tex=C_, tone=.3)
    s.group(h, .2); s.egg((0, 9.9, -2.3), (1.7, .8, 1.0), 'snout', tone=.3)
    rib = lambda p, n, a: np.where(np.mod(a * 6.0, 1) < .30, -1.5, .15)
    for k in (-1, 1):
        s.group(h, .8); s.limb((k * 4.2, .8, 2.6, 1.3), (k * 8.0, .6, .2, .8), 'skin', tone=.1)
        P = [(2.8, .6, 6.4, 2.7), (7.0, -2.6, 9.6, 3.0), (11.0, -3.6, 5.6, 2.9), (11.0, -.6, .4, 2.5), (8.8, 3.8, -.6, 2.1), (8.8, 6.0, 3.0, 1.7), (11.6, 7.4, 5.4, .6)]
        s.group(h, .35)
        for i in (0, 2, 4): a_, b_, c_ = P[i], P[i + 1], P[i + 2]; s.bent((k * a_[0], *a_[1:]), (k * b_[0], *b_[1:]), (k * c_[0], *c_[1:]), 'horn', tex=rib, tone=.2)
    s.group(f, .3); s.ring((0, 10.4, 12.8 - 3.0 * low), 2.0, .5, 'strap'); s.group(f, .3); s.turned((0, 13.0, 8.0 - 4.4 * low), [(0, 2.5), (1.0, 2.3), (3.0, 1.9), (4.2, .8)], 'gold', tone=.3); s.egg((0, 13.2, 7.4 - 4.4 * low), (.8, .8, .8), 'hoof')
    s.marks.append(Drawn(h, (0, 4.4, 3.0), ["kk.....kk", "yYk...kYy", ".oo...oo."], ["kk.", "kYy", ".oo"], [".kk", "yYk", "oo."], None, at=(1, 4), rat=(1, 1), lat=(1, 1), tones=dict(k='#1c1420', Y='#fff4b0', y='#ffce54', o='#d88830'), shines='Yy'))
    return s, dict(wool=ramp("4c4258 746a7c a29a9e cac2b8 e6deca f6f0de fffcf0"), skin=ramp("1c1522 30232f 4a3640 684c50 8c6a62 b49280 dcc4a8"), hoof=INK, horn=ramp("3a2a34 5e4640 8a6a4c b49060 d6b87c ecd8a4 fbf2d0"), snout=ROSE, leaf=LEAFG, bloom=ramp("3e1a52 6a2c7c 9a48a4 c470c4 e2a0dc f4ccf0 ffeefc"), gold=ramp("4a2a1c 7c4a20 b47a28 dca83c f4d064 fcec9c fffbd8"), strap=BARK), dict(wool=dict(soft=12, gloss=0), skin=dict(gloss=.3), horn=dict(gloss=.3, soft=14), gold=dict(gloss=1.1))


def hart(way=0, step=0.0, bow=0.0, rear=0.0):
    """The White Hart: a great stag as white as new snow, slender in the leg and deep in the chest, a winter ruff down his neck, antlers of clear ice that carry lights. bow: his antlers toward you."""
    s = new(); s.marks = []; f = Frame((0, 0, 0), big=1.2); w = 3.4 * math.sin(step * 2 * math.pi)
    n_ = Frame((0, 7.0, 26.0), turn(pitch=-14 + 34 * bow), within=f); h = Frame((0, 1.6, 15.6), turn(pitch=10 + 26 * bow), within=n_)
    flank = way in (90, -90, 270); T_ = tufts(1.5, .45)
    for k in (-1, 1):
        # the fore leg: straight, a knee, a thin shank, a hoof in two
        d = w * k + k * 1.5 * (1 - min(1, abs(w))); s.group(f, 1.4); s.egg((k * 4.0, 5.8, 21.6), (2.9, 3.9, 5.6), 'coat', tone=-.05); s.limb((k * 4.1, 6.0, 18.6, 2.6), (k * 4.3, 6.6 + .5 * d, 11.0, 1.65), 'coat', tone=-.1)
        s.group(f, .6); s.egg((k * 4.3, 6.7 + .5 * d, 10.8), (1.75, 1.8, 1.9), 'coat', tone=.15); s.limb((k * 4.3, 6.6 + .5 * d, 10.2, 1.45), (k * 4.3, 6.3 + d, 4.0, 1.25), 'shank'); s.group(f, .4); s.egg((k * 4.3, 6.1 + d, 3.8), (1.6, 1.8, 1.5), 'shank', tone=.4)
        s.group(f, .3); s.limb((k * 4.3, 6.5 + d, 2.9, 1.45), (k * 4.3, 7.4 + d, .9, 1.95), 'hoof')
        # the hind leg: a broad thigh, a hock that points back, a shank
        d = -w * k - k * 2.0 * (1 - min(1, abs(w))); s.group(f, 1.8); s.egg((k * 3.9, -11.4, 20.4), (3.5, 5.4, 6.8), 'coat', tone=-.05, pitch=12); s.limb((k * 4.2, -11.2, 15.8, 2.9), (k * 4.4, -14.2 + .5 * d, 11.2, 1.7), 'coat', tone=-.1)
        s.group(f, .6); s.limb((k * 4.4, -14.2 + .5 * d, 11.0, 1.6), (k * 4.4, -12.4 + d, 4.0, 1.25), 'shank'); s.group(f, .4); s.egg((k * 4.4, -12.5 + d, 3.8), (1.6, 1.8, 1.5), 'shank', tone=.4); s.group(f, .3); s.limb((k * 4.4, -12.1 + d, 2.9, 1.45), (k * 4.4, -11.2 + d, .9, 1.95), 'hoof')
    # the trunk: one line from a deep chest over a straight back to the rump
    s.group(f, 3.0); s.egg((0, -10.6, 23.0), (5.6, 6.4, 5.9), 'coat', tex=T_); s.egg((0, -2.4, 22.9), (5.2, 10.0, 5.1), 'coat', tex=T_); s.egg((0, 6.0, 22.8), (5.3, 5.8, 6.8), 'coat', tex=T_)
    s.group(f, .7); s.egg((0, -17.2, 24.4), (2.0, 1.9, 3.1), 'mane', tone=.5, pitch=-20)
    # the neck, and the ruff on it: long locks laid over each other like shingles, the lowest to between his knees
    s.group(n_, 1.6); s.limb((0, 0, -1.4, 5.2), (0, 1.4, 14.0, 3.0), 'coat')
    locks = [(0, 5.0, -8.0, 2.0, 5.6, 0, -.55)] + [(k * 2.2, 4.6, -5.8, 2.1, 5.8, k * 6, -.35) for k in (-1, 1)] + [(k * 4.0, 2.8, -2.8, 2.1, 5.8, k * 4, -.2) for k in (-1, 1)] + [(0, 5.4, -1.8, 2.3, 5.2, 0, .1)] + [(k * 2.5, 4.4, .6, 2.2, 5.2, -k * 2, .2) for k in (-1, 1)] + [(k * 4.3, 2.0, 2.6, 2.0, 5.0, -k * 7, .15) for k in (-1, 1)] + [(0, 4.8, 4.4, 2.1, 4.6, 0, .55)] + [(k * 2.4, 3.4, 6.4, 2.0, 4.4, -k * 8, .5) for k in (-1, 1)]
    for x, y, z, r, l, roll, t in locks: s.group(n_, .55); s.egg((x, y, z), (r, 1.9, l), 'mane', roll=roll, tone=t, pitch=-8)
    for i, (y, z) in enumerate(((-5.0, -2.4), (-4.2, 2.2), (-3.4, 6.8), (-2.4, 11.2))): s.group(n_, .6); s.egg((0, y, z), (2.6, 2.0, 3.9), 'mane', tone=.1 + .12 * i, pitch=24)
    # the head: small, held high, a narrow muzzle
    s.group(h, 1.0); s.egg((0, .4, .8), (3.5, 3.5, 3.3), 'coat', tone=.15); s.limb((0, 2.6, .2, 2.5), (0, 8.6, -3.0, 1.7), 'coat', tone=.25); s.group(h, .2); s.egg((0, 9.9, -3.0), (1.5, .9, 1.1), 'hoof', tone=.2)
    for k in (-1, 1): s.group(h, .5); s.bent((k * 2.8, -.8, 1.8, 1.1), (k * 6.2, -1.4, 2.2, 1.7), (k * 8.8, -1.6, .8, .45), 'coat'); s.group(h, .15); s.egg((k * 6.0, -.2, 1.8), (1.8, .6, .8), 'ear', tone=1.0, roll=k * 14)
    s.group(h, .5); s.egg((0, 1.6, 3.8), (1.9, 1.7, 1.5), 'mane', tone=.6)
    # the antlers of ice: from before they open to both sides like a cup, from a side they go back and up and lean forward over him
    if flank:
        beam = ((1.5, -.6, 3.4, 1.35), (3.4, -9.4, 11.0, 1.35), (4.2, -3.4, 24.0, .7))
        tines = (((1.8, -.4, 4.4), (2.6, 6.2, 9.4), 1.0), ((2.8, -5.0, 8.6), (3.2, 1.4, 15.4), 1.0), ((3.4, -7.0, 13.8), (3.8, -14.0, 18.4), 1.0), ((3.8, -6.0, 17.4), (4.2, .8, 22.0), .95), ((4.0, -5.0, 20.0), (4.4, -11.4, 26.4), .9), ((4.2, -3.8, 23.4), (4.6, 1.6, 29.0), .8))
        lamps = ((2.6, 6.2, 9.4), (3.8, -14.0, 18.4), (4.2, .8, 22.0))
    else:
        beam = ((1.6, -.6, 3.4, 1.35), (11.4, -3.4, 6.4, 1.45), (15.0, -1.4, 21.4, .7))
        tines = (((2.6, -.8, 4.4), (4.0, 2.4, 10.6), 1.0), ((7.0, -2.2, 6.2), (7.4, -.8, 15.6), 1.05), ((10.8, -2.8, 8.4), (18.2, -2.8, 12.0), 1.05), ((12.2, -2.4, 11.6), (10.8, -1.2, 20.4), 1.0), ((13.6, -2.0, 15.0), (19.6, -2.0, 19.6), .95), ((14.6, -1.6, 19.4), (12.6, -1.0, 26.4), .8))
        lamps = ((7.4, -.8, 15.6), (18.2, -2.8, 12.0), (19.6, -2.0, 19.6))
    near = 1 if way == 90 else -1
    for k in (-1, 1):
        off = (0 if k == near else -3.2) if flank else 0
        s.group(h, .35); s.bent(*[(k * p[0], p[1] + off * (i > 0), *p[2:]) for i, p in enumerate(beam)], 'ice', tone=.2 if off == 0 else -.5)
        for i, (a_, b_, r0) in enumerate(tines):
            if off and i in (1, 3): continue
            s.group(h, .3); s.limb((k * a_[0], a_[1] + off * .8 * (i > 0), a_[2], r0), (k * b_[0], b_[1] + off, b_[2], .36), 'ice', tone=.4 if off == 0 else -.4)
        for i, p in enumerate(lamps):
            if off and i == 2: continue
            s.group(h, .2); s.egg((k * p[0], p[1] + off, p[2]), (1.15, 1.15, 1.25), 'light')
    s.marks.append(Drawn(h, (0, 3.2, 1.4), ["k...k", "Y...Y", "o...o"], ["kk", "Yy", ".o"], ["kk", "yY", "o."], None, at=(1, 2), rat=(1, 0), lat=(1, 1), tones=dict(k='#3c4874', Y='#ffffff', y='#a8f0ff', o='#3f98d8'), shines='Yyo'))
    def stars(p, n, tone, w_):
        c = f.back(p); x, y, z = c[:, 0], c[:, 1], c[:, 2]; out = [((z < 19.5) & (z > 15.5) & (np.abs(y) < 9), None, -.7)]
        for yy, zz in ((-11.2, 24.6), (-8.0, 21.6), (-4.0, 25.4), (-.4, 22.4), (-5.2, 20.0)): out.append(((np.abs(y - yy) < .6) & (np.abs(z - zz) < .6) & (np.abs(x) > 2.4), 'star', '4'))
        return out
    s.hot = ['light', 'star']
    return s, dict(coat=ramp("3c4470 66729f 9aa8c8 c4d0e4 e2eaf4 f6fafe ffffff"), shank=ramp("2c3560 4c5a8a 7080ac 98a8ca c0cee2 e0e9f4 f6fafe"), mane=ramp("34406e 55659a 7e90bc a8bada cedcee ecf4fc ffffff"), hoof=ramp("141c38 20305a 345080 5078a4 78a4c4 a8cce0 dcf0fa"), ice=ramp("2c5a94 3f84bc 62b0dc 92d6f0 c0eefa e6fbff ffffff"), ear=ROSE, light=ramp("8ae4ff a4ecff c0f4ff d8faff ecfdff ffffff ffffff"), star=ramp("7ad4f8 7ad4f8 7ad4f8 7ad4f8 8ce0fc a8ecff c8f6ff")), dict(coat=dict(soft=5, gloss=.1, paint=stars, also=('star',)), shank=dict(soft=6, gloss=0), mane=dict(soft=8, gloss=.05, contrast=1.15), ice=dict(gloss=1.4, cast=.3, contrast=1.1), light=dict(gloss=0, cast=0))


def mirejaw(way=0, gape=0.0, step=0.0, sunk=0.0, big=1.0, isle=False):
    """A crocodile of the marsh: low and long, two rows of plates down its back with duckweed on them, and a jaw a third as long as itself. gape: how far it is open."""
    s = new(); s.marks = []; f = Frame((0, 0, 0), big=big); w = 1.0 * math.sin(step * 2 * math.pi); sc = lambda p, n, a: np.where((np.mod(p[:, 1] + .4 * np.abs(p[:, 0]), 2.6) < .7) & (n[:, 2] > -.2), -.9, np.where(np.mod(p[:, 0] + 1.3, 2.6) < .55, -.5, .1))
    s.group(f, 2.2); s.egg((0, -9.0, 5.2), (5.6, 7.6, 4.0), 'hide', tex=sc); s.egg((0, -2.0, 5.6), (6.4, 7.4, 4.5), 'hide', tex=sc); s.egg((0, 4.6, 5.8), (5.2, 5.0, 4.0), 'hide', tex=sc)
    t = 3.0 * w; s.group(f, 1.6); s.bent((0, -14.0, 4.6, 3.9), (2.6 + t, -21.4, 3.6, 2.7), (-3.0 - t, -29.4, 2.6, .8), 'hide', tex=sc)
    for k in (-1, 1):
        for y, m in ((2.6, 1), (-9.6, -1)): d = 2.0 * w * k * m; s.group(f, 1.1); s.bent((k * 4.8, y, 4.6, 2.1), (k * 8.8, y + d * .4, 4.8, 1.7), (k * 9.0, y + 1.8 + d, 1.4, 1.3), 'hide', tone=.1); s.group(f, .5); s.egg((k * 9.4, y + 2.8 + d, .9), (2.0, 2.2, .9), 'hide', tone=.3); [s.limb((k * (9.4 + q), y + 4.0 + d, .8, .5), (k * (9.4 + 1.3 * q), y + 5.3 + d, .5, .3), 'claw', tone=.3) for q in (-1.0, 0, 1.0)]
    # plates down its back and along its tail
    for i in range(7):
        y = 5.4 - 3.1 * i
        for k in (-1, 1): s.group(f, .35); s.egg((k * 1.9, y, 9.9 - .05 * (y + 2) ** 2 * .4), (1.1, 1.5, 1.6), 'plate', tone=.3, roll=k * 14, pitch=-24)
    for i in range(5): q = i / 4; s.group(f, .35); s.egg(((1.4 + t * .6) * math.sin(q * math.pi) * 1.0, -17.0 - 2.8 * i, 7.6 - 1.1 * i), (.9, 1.5, 1.7 - .2 * i), 'plate', tone=.3, pitch=-24)
    if isle: landed(s, f)
    # weed of the pool that has stayed on it
    for x, y, z in ((3.6, -4.0, 9.0), (-3.8, -8.6, 8.2), (-4.0, 1.4, 9.0), (3.4, -11.0, 7.6)): s.group(f, .4); s.egg((x, y, z), (1.9, 2.1, .9), 'weed', tone=.4)
    # the head: the lower jaw lies still and the upper one lifts
    u = Frame((0, 7.6, 6.4), turn(pitch=-34 * gape), within=f); s.group(f, 1.1); s.egg((0, 8.0, 4.0), (4.6, 4.0, 2.4), 'belly'); s.limb((0, 9.6, 3.4, 2.5), (0, 20.4, 2.6, 1.6), 'belly', tone=.1)
    s.group(u, 1.4); s.egg((0, .6, .8), (5.0, 4.4, 2.8), 'hide', tone=.15); s.limb((0, 3.0, .4, 3.0), (0, 8.4, -.2, 2.5), 'hide', tone=.25, tex=sc); s.limb((0, 8.4, -.2, 2.5), (0, 13.6, -.6, 2.3), 'hide', tone=.3, tex=sc); s.group(u, .5); s.egg((0, 13.8, 1.0), (2.0, 1.5, 1.1), 'hide', tone=.5); [s.egg((k * .9, 14.6, 1.7), (.55, .5, .5), 'ink') for k in (-1, 1)]
    for k in (-1, 1): s.group(u, .6); s.egg((k * 3.0, 1.6, 3.2), (1.9, 2.1, 1.8), 'hide', tone=.3)
    if gape > .2:
        s.group(u, .5); s.limb((0, 2.0, -1.4, 2.6), (0, 12.6, -1.9, 1.6), 'mouth', tone=.2); s.group(f, .5); s.limb((0, 9.0, 5.0, 2.3), (0, 18.6, 3.6, 1.3), 'mouth', tone=.5)
    for i in range(5):
        for k in (-1, 1): y = 4.0 + 2.1 * i; r = 2.9 - .16 * i; s.group(u, .12); s.limb((k * r, y, -1.2, .62), (k * (r + .1), y, -3.2 - .5 * gape, .3), 'tusk', tone=.5)
    if gape > .2:
        for i in range(4):
            for k in (-1, 1): y = 11.2 + 2.3 * i; r = 2.3 - .18 * i; s.group(f, .12); s.limb((k * r, y, 4.0 - .1 * i, .6), (k * r, y, 6.2 - .1 * i, .3), 'tusk', tone=.5)
    if isle: s.marks.append(Peepers(u, [(k * 3.3, 2.9, 3.9) for k in (-1, 1)], ["kkkk.", "kYYyk", ".oKKo"], dict(k='#16221a', Y='#fff2a0', y='#f8d048', o='#e09a30', K='#1a1014'), 'Yyo'))
    else: s.marks.append(Drawn(u, (0, 3.4, 3.8), ["kk.....kk", "yY.....Yy", "oK.....Ko"], ["kk.", "yYk", "oK."], [".kk", "kYy", ".Ko"], None, at=(1, 4), rat=(1, 1), lat=(1, 1), tones=dict(k='#1c2a1e', Y='#fff2a0', y='#f8d048', o='#e09a30', K='#2a1a1c'), shines='Yyo'))
    return s, dict(hide=ramp("18281e 28402c 42603a 647f48 8fa45a c0c67e ecebb8"), plate=ramp("12201c 1f3628 335036 507044 78935a a8b87c d8dcae"), belly=ramp("4c4a3c 75705a a09a78 c6c098 e2dcb4 f6f0d0 fffbe6"), weed=ramp("2f5a24 47782c 689a38 90bc4c b8d868 dcf094 f6ffcc"), mouth=ramp("4a1c2c 7c3040 ac4c54 d47070 eea090 fac8b4 ffe6d8"), claw=INK, tusk=TUSK, ink=INK, turf=ramp('1e3e24 2e5a2c 468038 68a246 92c256 bcdc74 e6f4ae'), bark=BARK, crown=ramp('1a3a30 265440 3a7650 5a9a5a 88bc68 b8d888 e6f4bc'), wood=ramp('2a1a1c 482c26 6e4630 9a683e c49254 e4bc78 f8e4b0'), iron=ramp('1a1a28 2c2c40 44465c 64687c 8c909e b8bcc0 e4e6e0'), gold=ramp('5a3018 96581c cc8a28 f0b838 fcdc64 fff2a4 fffce0'), stone=ramp('2c3038 444a50 626a6c 848c88 a8aea4 ccd0c0 eceee0'), bloom=ramp('7a3a5c a85478 d47c98 f0a8b4 fcd0d0 fff0ec ffffff'), reed=LEAFG), dict(turf=dict(soft=8, gloss=0), crown=dict(soft=8, gloss=0), wood=dict(soft=10), hide=dict(soft=10, gloss=.35), plate=dict(gloss=.3), belly=dict(soft=4))


def landed(s, f):
    """What has grown on him in all the years he has lain still: turf that hangs down his sides. What stands on it is the marsh's own (mossjaw)."""
    g = Frame((0, -3.0, 9.4), within=f); tx = lambda p, n, a: np.where(np.sin(p[:, 0] * 3.1) * np.sin(p[:, 1] * 2.7 + p[:, 2]) > .45, .7, np.where(np.sin(p[:, 0] * 2.3 + 2) * np.sin(p[:, 1] * 2.9) > .6, -.6, 0))
    s.group(g, .8); s.egg((0, 0, 0), (5.6, 8.8, 1.7), 'turf', tex=tx, tone=.2); s.egg((.6, -6.0, -.6), (4.8, 5.4, 1.6), 'turf', tex=tx, tone=.1)
    for x, y in ((-5.0, 3.0), (5.0, 1.0), (-5.2, -3.4), (4.8, -5.0), (-3.4, 6.6), (3.6, 6.4), (0, -10.8), (5.3, 4.0), (-5.0, -7.0), (-5.3, .0), (5.2, -2.0)): s.group(g, .3); s.limb((x, y, -.2, 1.1), (x * 1.16, y * 1.04, -2.4, .4), 'turf', tone=.0)
    s.group(g, .2); s.egg((3.6, 3.6, 1.2), (1.4, 1.2, 1.3), 'stone', tone=.1, roll=12); s.egg((-3.8, -3.4, 1.0), (1.2, 1.0, 1.0), 'stone', tone=.3)


def isle():
    """The marsh's own small things, that stand on him: a willow, cattails, irises, and a chest somebody left on what they took for an isle."""
    here = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'far')
    if here not in sys.path: sys.path.insert(0, here)
    import reedmere as R_, mere as M_, landchests as C_
    flat = lambda q, n=99: {(y - q.oy, x - q.ox): tuple(int(v) for v in q.rgb[y, x]) for y in range(q.on.shape[0]) for x in range(q.on.shape[1]) if q.on[y, x]}
    return dict(willow=R_.colours(R_.willow(8, 27, 15, strands=34, low=4), R_.STUFF), cattails=flat(R_.cattails(1)), rush=flat(R_.cattails(3)), iris=flat(M_.iris(1)), grass=flat(R_.grass(1)), chest=flat(C_.chest('reed', 0.0, True)))


ISLE = None
def mossjaw(way=0, gape=0.0, step=0.0):
    global ISLE
    if ISLE is None: ISLE = isle()
    made = mirejaw(way, gape, step, big=2.15, isle=True); made[1]['turf'] = ramp("22401f 335a2a 4a7636 639044 80aa52 9fc264 c0da82"); pic, lit = L_shot(made, way, ROOM['mossjaw']); pic = dict(pic)
    near = {0: 1, 90: -1, 270: 1, 180: 1}[way]                                                    # which side of him is toward us
    things = [('willow', .4, -8.6), ('grass', near * 2.4, -10.6), ('cattails', -near * 2.6, -1.4), ('iris', near * 1.0, -3.6), ('chest', near * 2.2, 2.4)]
    def at(x, y):
        x, y = x * 2.15, y * 2.15; return {0: (x, y), 90: (y, -x), 270: (-y, x), 180: (-x, -y)}[way]
    for name, x, y in sorted(things, key=lambda q: at(q[1], q[2])[1]):
        X, Y = at(x, y); z = 23.2 - .16 * (y + 3) ** 2 * .5; r0, c0 = round(.64 * Y - z), round(X)
        for (r, c), q in ISLE[name].items(): pic[r0 + r, c0 + c] = tuple(q)
    return Ready((pic, lit))


def toad(way=0, tongue=0.0, hop=0.0, big=1.0, grand=False):
    """A toad of the marsh: low and broad, a yellow line down its back, warts and gold in its eyes, and a tongue that reaches you (tongue: how far it is out). grand: Grandfather Toad, who has sat so long that a whole pool lives on him: pads, a lily, reeds, moss down his sides, a beard of weed."""
    import random
    s = new(); s.marks = []; f = Frame((0, 0, 3.0 * hop), turn(pitch=-10 * hop), big=big); m_ = 1.0 if not grand else 1.5; rng = random.Random(4); q_ = 1.0 if way % 180 == 0 else .74                          # (from a side its feet are drawn in, or they hang far under it)
    warts = lambda p, n, a: np.where(np.sin(p[:, 0] * 2.1 * m_ + 1) * np.sin(p[:, 1] * 2.0 * m_) * np.sin(p[:, 2] * 2.1 * m_ + .5) > .40, .7, np.where(np.sin(p[:, 0] * 2.1 * m_ + 2) * np.sin(p[:, 1] * 2.0 * m_ + 1) * np.sin(p[:, 2] * 2.1 * m_ + 1.5) > .5, -.7, 0))
    s.group(f, 2.2); s.egg((0, -4.4, 5.6), (8.8, 8.6, 5.7), 'skin', tex=warts); s.egg((0, 4.0, 6.4), (8.0, 5.8, 4.8), 'skin', tex=warts, tone=.05)
    if grand: s.egg((0, -4.8, 12.6), (5.6, 4.8, 2.9), 'skin', op=S.CUT, k=.7)
    # a mouth from one side of him to the other: the upper lip lies over the lower
    s.group(f, .9); s.egg((0, 6.0, 3.8), (7.0, 4.6, 3.1), 'belly', tone=.1); s.group(f, .7); s.egg((0, 6.2, 7.0), (7.9, 5.0, 2.4), 'skin', tone=.15, tex=warts)
    for k in (-1, 1):
        s.group(f, 1.2); s.egg((k * 8.2 * (q_ + 1) / 2, -6.0, 4.4), (3.4, 5.6, 4.2), 'skin', tone=.1, tex=warts, yaw=k * 12); s.group(f, .8); s.limb((k * 10.0 * q_, -9.0, 1.7, 1.9), (k * 11.4 * q_, -.4 - 8 * hop, 1.0, 1.45), 'skin', tone=.1); s.group(f, .5); [s.limb((k * 11.3 * q_, -.6 - 8 * hop, .9, 1.0), (k * (11.3 * q_ + q), 3.0 - 8 * hop, .55, .75), 'skin', tone=.25) for q in (-1.5, .7, 2.7)]
        s.group(f, 1.0); s.limb((k * 6.8 * q_, 4.4, 4.2, 2.1), (k * 9.0 * q_, 7.0 + 2 * hop, 1.4, 1.5), 'skin', tone=.1); s.group(f, .5); [s.limb((k * 9.0 * q_, 7.0 + 2 * hop, 1.0, 1.0), (k * (9.0 * q_ + q), 10.0 + 2 * hop - .3 * abs(q), .55, .75), 'skin', tone=.3) for q in (-1.9, .2, 2.2)]
        s.group(f, .9); s.egg((k * 4.9, 4.4, 10.2), (2.7, 2.6, 2.5), 'skin', tone=.15)
        s.group(f, .7); s.egg((k * 5.6, -.8, 9.6 if not grand else 9.0), (1.7, 3.4, 1.5), 'skin', tone=.45, yaw=-k * 16, tex=warts)            # (what lies behind a toad's eye)
    if tongue > 0:
        L_ = 22 * tongue; s.group(f, .5); s.egg((0, 8.6, 5.6), (5.6, 2.6, 1.7), 'mouth', tone=-1.2); s.group(f, .4); s.bent((0, 8.0, 5.8, 1.5), (0, 9.0 + L_ * .5, 6.6 + 1.0 * tongue, 1.05), (0, 10.0 + L_, 4.6, 1.1), 'mouth', tone=.3); s.egg((0, 10.4 + L_, 4.4), (1.9, 2.0, 1.7), 'mouth', tone=.6)
    if grand:
        # the pool on his back: a hollow with still water in it and moss all round, pads on that, a lily, reeds; weed hangs from his chin
        s.group(f, .5); s.ring((0, -4.8, 10.7), 5.3, 1.25, 'moss', tone=.15, narrow=1.16, tex=tufts(1.4, .8)); s.group(f, .3); s.egg((0, -4.8, 9.9), (5.0, 4.2, .8), 'water', tone=.2); [(s.group(f, .15), s.disc((x, y, 10.9), r, .3, 'pad', tone=.3)) for x, y, r in ((-2.0, -3.6, 1.5), (2.2, -5.8, 1.25), (-.2, -7.2, .9))]
        s.group(f, .15); s.egg((-2.0, -3.6, 11.8), (1.5, 1.4, .9), 'lily', tone=.3); s.egg((-2.0, -3.6, 12.3), (.6, .6, .7), 'gold', tone=.9)
        for x, y, z, l, t in ((5.2, -7.6, 10.6, 6.8, .3), (6.2, -5.4, 10.2, 5.2, .1), (3.8, -9.0, 10.6, 5.0, .2), (-5.6, -7.8, 10.4, 5.8, .2)): s.group(f, .15); s.limb((x, y, z - 1, .4), (x + .4, y - .6, z + l, .32), 'reed', tone=t); s.group(f, .15); s.limb((x + .3, y - .5, z + l * .72, .6), (x + .4, y - .6, z + l, .6), 'cat', tone=.2)
        for x, y, z, dx in ((6.0, -8.0, 10.4, 2.4), (-6.0, -7.4, 10.4, -2.2)): [(s.group(f, .15), s.bent((x, y, z, .45), (x + dx * .5 * q, y - .6, z + 2.6, .45), (x + dx * q, y - .2, z + 1.2, .25), 'reed', tone=.3)) for q in (.6, 1.1)]
        for i, x in enumerate((-5.4, -3.3, -1.1, 1.1, 3.3, 5.4)): s.group(f, .35); s.bent((x, 9.6 - .13 * abs(x), 5.0, 1.1), (x * 1.02, 10.8 - .14 * abs(x), 3.0, 1.0), (x * 1.06, 10.6 - .1 * abs(x), .5 + .4 * (i % 2), .35), 'weed', tone=.05 + .3 * (i % 2))
    for i in range(18 if not grand else 26):                                                                            # (warts one can count, over his haunches and behind the eyes)
        k = rng.choice((-1, 1)); x, y = k * rng.uniform(3.0, 8.2), rng.uniform(-11.0, 1.6); z = 5.6 + 5.6 * math.sqrt(max(.02, 1 - (x / 9.0) ** 2 - ((y + 4.4) / 8.8) ** 2)); r = rng.uniform(.55, 1.0) * (1 if not grand else .8)
        if grand and math.hypot(x, (y + 4.8) * 1.15) < 6.8: continue
        s.group(f, .35); s.egg((x, y, z), (r, r, r * .8), 'skin', tone=.6)
    o = ['#fff2b0', '#f6c444', '#c8742a', '#1c1418']
    s.marks.append(Drawn(f, (0, 6.6, 10.9), ["kkk.....kkk", "YYy.....yYY", "oKK.....KKo"] if not grand else ["kkkkk.....kkkkk", "bYYYk.....kYYYb", ".oKKo.....oKKo."], None, None, None, at=(2, 5) if not grand else (1, 7), tones=dict(Y=o[0], y=o[1], o=o[2], K=o[3], k='#2c2a1c', b='#3a4630'), shines='Yyo'))
    for k in (-1, 1): R_ = ["kkk.", "kYYy", ".oKo"] if not grand else ["kkkk.", "kYYYk", ".oKKo", "..oo."]; rows = R_ if k < 0 else [q[::-1] for q in R_]; s.marks.append(Drawn(f, (k * 7.2, 5.2, 10.3), None, rows if k < 0 else None, rows if k > 0 else None, None, at=(1, 1), rat=(1, 1), lat=(1, 2), tones=dict(Y=o[0], y=o[1], o=o[2], K=o[3], k='#2c2a1c'), shines='Yyo'))
    def stripe(p, n, tone, w_):
        c = f.back(p); x, y, z = c[:, 0], c[:, 1], c[:, 2]; cloud = np.sin(x * .74 + 1.3 * np.sin(y * .6)) * np.sin(y * .66 + .8 + 1.1 * np.sin(x * .5)); lip = (np.abs(z - 5.3 - .05 * np.abs(x)) < (.42 if not grand else .3)) & (y > 3.6)
        got = [((cloud > .26) & (z > 4.4) & (y < 7.5), 'dark', -.05), ((cloud > .20) & (cloud <= .26) & (z > 4.4) & (y < 7.5), None, -.7), (lip, None, -2.2), ((z < 4.0) & (n[:, 2] < .2), None, -.3)]
        if not grand: got += [((np.abs(x + .25 * np.sin(y * .8)) < .75) & (y < 3.0) & (z > 7.0), 'belly', .2)]
        else: got += [((n[:, 2] > .25) & (np.sin(x * .95 + 2) * np.sin(y * .8 + 1.2 * np.sin(x * .7)) + .5 * np.sin(x * 2.3) * np.sin(y * 2.1) > .34) & (z > 3.4) & (y < 5.0), 'moss', .1)]
        return got
    return s, dict(skin=ramp("2a241e 463c26 675a2e 8a783c ae9a52 cebc78 ece2b0") if not grand else ramp("182020 2a3634 42523e 5e6e4e 808c66 a6ac82 d6d6b2"), dark=ramp("1e241a 2c381e 425426 5a6e34 78904a 9eac6c d0dca0") if not grand else ramp("121c1a 1e2e28 304634 46603e 62805a 8ca478 c4d0a8"), belly=ramp("54463c 7c6850 a28e68 c4b080 dccc9c f0e6c0 fdf8e0"), mouth=ramp("541c34 8a2e48 c04c60 e07880 f4a49c fccec0 fff0e6"), moss=ramp("1a3424 28502e 3c7036 58903e 7cb052 a8cc74 dcecac"), water=ramp("12333e 1b4c58 276972 3a8a90 64b2ae a2d8cc e0f8ee"), pad=ramp("1c4426 2c6430 46863a 6caa48 98cc60 c8e88c f0fcc4"), lily=ramp("a06a8c c894ac e6bccc f8dce4 fff0f4 ffffff ffffff"), gold=ramp("a06a1c c88c28 e8b43c f8d45c fff08c fffac4 ffffff"), reed=LEAFG, cat=BARK, weed=ramp("1c3022 2c4a2a 426a34 628c40 8cb054 bcd480 ecf4bc")), dict(skin=dict(soft=5, gloss=0, paint=stripe, also=('dark', 'belly', 'moss')), dark=dict(soft=5, gloss=0), belly=dict(soft=5, gloss=0), moss=dict(soft=3, gloss=0), mouth=dict(gloss=.5), water=dict(gloss=.6), weed=dict(gloss=0))


def grandfather(way=0, tongue=0.0, hop=0.0): return toad(way, tongue, hop, big=1.9, grand=True)


# --- crabs -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

def cracked(stuff='glow', size=3.4, wide=.34, seed=3, where=None, hot=('5', '4')):
    """Cracks over something: where two of many scattered places are as near as each other, something else shows."""
    rng = np.random.default_rng(seed); at = rng.uniform(-30, 30, (int(60 ** 3 / (size ** 3 * 9)), 3))
    def f(p, n, tone, w):
        d = np.sqrt(((p[:, None, :] - at[None]) ** 2).sum(-1)); d.sort(1); gap = d[:, 1] - d[:, 0]; ok = np.ones(len(p), bool) if where is None else where(p, n); return [((gap < wide * 2.0) & ok, stuff, hot[0]), ((gap >= wide * 2.0) & (gap < wide * 3.4) & ok, None, -.5)]
    return f


def crabbed(s, f, way=0, step=0.0, snap=0.0, up=0.0, body=(8.4, 6.2, 3.9), z=6.0, large=1, limb='limb', tip='tip', claws=1.0, legs=3, stalk=5.6, eye=2.7):
    """A crab to stand under any shell: its legs, its two claws held up (the one on the side `large` the greater), its eyes on stalks before the shell. A claw opens to whoever looks: from before in its breadth, from a side in its height."""
    w = math.sin(step * 2 * math.pi); flank = way in (90, -90, 270)
    for k in (-1, 1):
        for i in range(legs):
            y = (3.4, -1.4, -6.0)[i]; o = (-2.6, .6, -.4)[i]; g = 1.6 * w * (1 if (i + (k > 0)) % 2 else -1); s.group(f, .9); s.bent((k * (body[0] - 2.6), y * .7, z - 1.0, 1.9), (k * (body[0] + 4.0 + o), y * 1.3, z + 3.0 - .3 * i, 1.5), (k * (body[0] + 6.2 + o), y * 1.65 + g, 2.0, 1.0), limb, tone=.1 - .15 * i); s.group(f, .5); s.limb((k * (body[0] + 6.1 + o), y * 1.63 + g, 2.6, 1.05), (k * (body[0] + 6.8 + o), y * 1.7 + g, .5, .5), tip, tone=.2)
    for k in (-1, 1):
        great = k == large; q = claws * (1.35 if great else 1.0); r = up if great else up * .35
        a_, b_ = (k * (body[0] + 2.6), 4.8, z + .6 + 2 * r), (k * (body[0] + 1.6) + k * (1.0 if flank else 2.2), 8.4 + 2.0 * r, z + 4.4 + 7 * r)
        if way == 0: a_, b_ = (k * (body[0] + 4.4), 3.4, z + .8 + 2 * r), (k * (body[0] + 4.6), 3.0, z + 5.4 + 6 * r)       # (from before they are held out to both sides)
        s.group(f, .9); s.bent((k * (body[0] - 2.4), 3.2, z - .2, 2.1), (*a_, 2.0), (*b_, 1.8), limb, tone=.15)
        c = Frame(b_, turn(pitch=-100) @ turn(yaw=-k * 12) if way == 0 else turn(pitch=-52 - 20 * r, roll=0) @ turn(yaw=-k * 20) if not flank else turn(pitch=-24 - 34 * r) @ turn(roll=-90), within=f, big=q); j = .9 + 1.5 * snap; u = -k if not flank else 1
        s.group(c, .8); s.egg((0, 2.6, 0), (3.1, 3.3, 2.5), limb, tone=.35); s.group(c, .45); s.bent((u * 1.3, 4.4, 0, 1.8), (u * (1.8 + j), 7.2, 0, 1.35), (u * (.3 + .6 * j), 10.0, 0, .5), limb, tone=.5); s.group(c, .45); s.bent((-u * 1.5, 4.2, 0, 1.6), (-u * (1.9 + j), 6.8, 0, 1.2), (-u * (.5 + .6 * j), 9.2, 0, .45), limb, tone=.3)
        s.group(c, .2); s.egg((u * (.3 + .6 * j), 9.8, 0), (.75, .9, .75), tip, tone=.5); s.egg((-u * (.5 + .6 * j), 9.0, 0), (.7, .9, .7), tip, tone=.5)
    for k in (-1, 1): s.group(f, .5); s.limb((k * eye * .8, body[1] - .6, z + .6, 1.1), (k * eye, body[1] + 1.0, z + stalk - .8, 1.0), limb, tone=.3); s.group(f, .2); s.egg((k * eye, body[1] + 1.2, z + stalk + .2), (1.5, 1.4, 1.5), 'eye', tone=.6)
    s.marks.append(Peepers(f, [(k * eye, body[1] + 2.4, z + stalk + .7) for k in (-1, 1)], ['KK', 'Yy'] if f.big < 1.5 else ['KKKK', 'KYyK', '.KK.'], dict(Y='#fff2a8', y='#ffb83c', K='#2a1418'), 'Yy'))


def slagcrab(way=0, step=0.0, snap=0.0, up=0.0):
    """A crab of the isle of fire with a hill of its own on its back: plates of lava that have gone cold, alight between them, and a mouth at the top that throws embers."""
    s = new(); s.marks = []; f = Frame((0, 0, 0)); crabbed(s, f, way, step, snap, up, legs=3)
    s.group(f, 1.2); s.egg((0, 0, 5.6), (8.2, 6.0, 3.2), 'limb', tone=-.3); s.group(f, .6); s.turned((0, -1.4, 0), [(5.0, 7.4), (9.0, 6.6), (12.4, 4.6), (15.4, 3.0)], 'glow', tone=-.6)
    s.group(f, .2); s.egg((0, -1.4, 15.6), (2.5, 2.2, 1.2), 'glow', tone=1.4)
    rng = np.random.default_rng(6)
    for ring_, (n, r0, z0, big_, off) in enumerate(((7, 7.0, 7.6, 3.5, .2), (6, 5.4, 11.4, 2.9, .7), (5, 3.5, 14.6, 2.1, .1))):
        for i in range(n):
            a = off + i * 2 * math.pi / n; x, y = math.sin(a) * r0, -1.4 + math.cos(a) * r0 * .9; s.group(f, .25); s.egg((x, y, z0 + rng.uniform(-.4, .4)), (big_ * rng.uniform(.92, 1.06), big_ * .62, big_ * rng.uniform(.82, .98)), 'crust', yaw=math.degrees(a), pitch=-34, tone=.1 + .25 * rng.uniform(-1, 1))
    s.hot = ['glow']
    return s, dict(limb=ramp("2c1420 52202a 823232 b04a38 d86e44 f4a064 ffd8a0"), eye=ramp("52202a 823232 b04a38 d86e44 f4a064 ffd8a0 ffecc8"), tip=ramp("1c1018 30202a 4a3440 6c525a 8e7478 b8a29e e0d2c8"), crust=ramp("19131e 27202c 393142 4f4654 6c6270 938894 c4bac0"), glow=ramp("a82c18 cc4018 ec6420 fa8c2c ffb040 ffd468 fff4b0")), dict(crust=dict(soft=8, gloss=.25), limb=dict(gloss=.35), glow=dict(cast=.2, contrast=.5))


def cococrab(way=0, step=0.0, snap=0.0, up=0.0):
    """A crab of the palms: a coconut is its house, whose own three eyes look out over its two, and it has sprouted."""
    s = new(); s.marks = []; f = Frame((0, 0, 0)); crabbed(s, f, way, step, snap, up, claws=1.0, stalk=3.6, eye=4.9); g = Frame((0, -2.6, 9.4), turn(pitch=-12), within=f)
    threads = lambda p, n, a: (lambda q: np.where(q > .55, .9, np.where(q < -.62, -1.1, 0)))(np.sin(np.arctan2(p[:, 0], p[:, 1] + .01) * 9 + 1.1 * np.sin(p[:, 2] * .7 + p[:, 0] * .3)))
    s.group(f, 1.2); s.egg((0, .2, 5.6), (8.0, 6.0, 3.0), 'limb', tone=-.2)
    s.group(g, .6); s.egg((0, 0, 2.0), (8.6, 7.4, 7.6), 'nut', tex=threads); s.egg((0, 3.4, -6.2), (12, 12, 4.0), 'nut', op=CUT, k=.3); s.group(g, .3); s.ring((0, .8, -1.6), 7.5, 1.0, 'meat', tone=.5, narrow=.86, pitch=10)
    for x, z in ((-2.3, 6.2), (2.3, 6.2), (0, 3.2)): s.group(g, .12); s.egg((x, 7.4 * math.sqrt(1 - ((z - 2.0) / 7.6) ** 2 - (x / 8.6) ** 2), z), (1.3, .9, 1.2), 'pit', tone=-.6)
    for a, l in ((-1.0, 7.4), (.1, 9.4), (1.1, 7.0)): s.group(g, .35); s.bent((0, -1.4, 9.0, .9), (2.4 * a, -2.0, 9.0 + l * .85, 1.6), (5.6 * a, -2.4 + .6 * a, 8.8 + l * .62, .35), 'leaf', tone=.2 + .2 * a)
    return s, dict(limb=ramp("2a1c44 48306c 6e4690 9a5ea0 c87c9c f0a68c ffdcae"), eye=ramp("48306c 6e4690 9a5ea0 c87c9c f0a68c ffdcae fff0d8"), tip=ramp("2a1a2c 4c2c40 7c4650 b06c54 dc9c60 f6cc88 fff0c4"), nut=ramp("2a1a1e 462c28 6a4634 8e6444 b28a5e d2b082 eed8ae"), meat=ramp("a89c98 ccc2b4 e8e0cc f8f2e0 fffcf2 ffffff ffffff"), pit=ramp("1c1014 2c1a1a 3e2622 54362c 70503c 8e6c50 b09070"), leaf=LEAFG), dict(nut=dict(soft=14, gloss=0), limb=dict(gloss=.35), leaf=dict(gloss=.2))


def furnacecrab(way=0, step=0.0, snap=0.0, up=0.0, blaze=0.0):
    """The Furnace Crab: somebody built a furnace on the isle once, and she has moved in. The fire in it has never gone out; the chimney smokes when she is angry."""
    s = new(); s.marks = []; f = Frame((0, 0, 0)); B = 1.9; g = Frame((0, 0, 0), big=B, within=f); crabbed(s, g, way, step, snap, up, body=(8.6, 6.2, 3.9), claws=1.05, stalk=4.6, eye=3.4); h = Frame((0, -3.4, 13.0), turn(pitch=-4), within=f)
    s.group(g, 1.2); s.egg((0, 0, 5.4), (8.6, 6.2, 3.2), 'limb', tone=-.2)
    # the furnace: courses of stones that grow narrower, an arch with the fire behind it, a hood and a chimney
    rng = np.random.default_rng(9); rows = ((0.0, 13.4, 10.6, 14), (4.6, 12.8, 10.2, 13), (9.2, 11.6, 9.2, 12), (13.6, 9.6, 7.6, 10), (17.6, 7.0, 5.8, 8))
    s.group(h, .6); s.turned((0, 0, 0), [(-2.0, 12.4), (8.0, 11.4), (14.0, 9.0), (20.0, 5.4)], 'soot', deep=.8)
    for j, (z, a, b_, n) in enumerate(rows):
        for i in range(n):
            t = (i + .5 * (j % 2)) * 2 * math.pi / n; x, y = math.sin(t) * a, math.cos(t) * b_
            if y > 4 and abs(x) < 5.2 and z < 11: continue
            s.group(h, .2); s.box((x, y, z + 1.0), (a * math.pi / n * .92, 1.9, 2.05), 'stone', soft=1.1, yaw=math.degrees(t) + rng.uniform(-4, 4), pitch=-(6 + 5 * j), tone=rng.uniform(-.45, .45))
    s.group(h, .3); s.turned((0, 0, 20.0), [(0, 5.4), (1.6, 5.6), (3.0, 4.4), (11.0, 3.7), (11.4, 4.6), (13.6, 4.6)], 'stone', deep=.9, tex=lambda p, n, a: np.where(np.mod(p[:, 2], 3.2) < .7, -1.0, np.where(np.mod(np.arctan2(p[:, 0], p[:, 1] + .01) * 2.2 + np.floor(p[:, 2] / 3.2) * .5, 1) < .16, -.8, 0))); s.group(h, .2); s.egg((0, 0, 33.8), (3.2, 2.9, .8), 'soot', tone=-1.2)
    s.group(h, .3); [s.box((math.sin(t) * 6.0, 9.8 - .2 * abs(math.sin(t)), 3.2 + math.cos(t) * 7.0), (1.5, 1.8, 1.7), 'stone', soft=.6, roll=math.degrees(t), tone=.5) for t in (-1.35, -.9, -.45, 0, .45, .9, 1.35)]
    s.group(h, .3); s.egg((0, 9.4, 3.6), (4.9, 1.5, 5.6), 'glow', tone=-.4 + .6 * blaze, tex=lambda p, n, a: np.clip(1.6 - .34 * np.hypot(p[:, 0], (p[:, 2] - 1.2) * .8), -2.0, 1.8)); s.group(h, .15); [s.box((x, 10.9, 3.0), (.55, .45, 5.0), 'iron', soft=.2, tone=.2) for x in (-2.8, 0, 2.8)]; s.box((0, 10.8, -2.2), (5.8, .9, .9), 'iron', soft=.3, tone=.4)
    for x, y, z in ((-9.0, 5.0, 15.0), (8.6, -4.6, 12.6)): s.group(h, .3); s.egg((x, y, z), (1.5, 1.4, 1.2), 'glow', tone=-.2)
    s.hot = ['glow']
    return s, dict(limb=ramp("2c1420 52202a 823232 b04a38 d86e44 f4a064 ffd8a0"), eye=ramp("52202a 823232 b04a38 d86e44 f4a064 ffd8a0 ffecc8"), tip=ramp("1c1018 30202a 4a3440 6c525a 8e7478 b8a29e e0d2c8"), stone=ramp("231d2a 3a3340 58505a 7c7274 a29890 c8bfae e8e0cc"), soot=ramp("120e16 1c1722 2a242e 3a333c 4e464c 685e60 8a7e7c"), glow=ramp("a02818 cc4018 ec6420 fa8c2c ffb040 ffd468 fff4b0"), iron=ramp("16141e 242230 363444 504e5e 72707e 9c9aa2 cccac8")), dict(stone=dict(soft=8, gloss=.1), limb=dict(gloss=.35), glow=dict(cast=0, contrast=.3, edge=0), iron=dict(gloss=.4))


def kingcrab(way=0, step=0.0, snap=0.0, up=0.0):
    """The King of the Crabs: he lives in a captain's chest whose lid no longer shuts, wears the captain's crown, and counts what rolls out."""
    s = new(); s.marks = []; f = Frame((0, 0, 0)); B = 1.85; g = Frame((0, 0, 0), big=B, within=f); crabbed(s, g, way, step, snap, up, body=(8.8, 6.0, 3.9), claws=1.1, stalk=5.0, eye=3.4); h = Frame((0, -4.4, 12.6), turn(pitch=-6), within=f)
    s.group(g, 1.2); s.egg((0, 0, 5.4), (8.8, 6.0, 3.2), 'limb', tone=-.2)
    boards = lambda p, n, a: np.where(np.mod(p[:, 2] + 40, 3.4) < .6, -1.2, np.where(np.sin(p[:, 0] * .9 + np.floor((p[:, 2] + 40) / 3.4) * 2.1 + p[:, 2] * .4) > .86, -.5, .1))
    s.group(h, .3); s.box((0, 0, 4.0), (13.4, 8.6, 7.0), 'wood', soft=.8, tex=boards)
    # the gold in it, and some that has run over the edge
    s.group(h, .5); s.egg((0, .2, 11.2), (11.6, 7.0, 3.4), 'gold', tex=lambda p, n, a: np.where(np.sin(p[:, 0] * 2.3 + 1.2 * np.sin(p[:, 1] * 1.7)) * np.sin(p[:, 1] * 2.1 + p[:, 2]) > .2, .9, -.6)); rng = np.random.default_rng(4)
    for i in range(18): x, y = rng.uniform(-10.4, 10.4), rng.uniform(-5.4, 7.6); s.group(h, .15); s.disc((x, y, 12.2 + 2.4 * math.sqrt(max(0, 1 - (x / 12) ** 2 - (y / 8.4) ** 2))), 1.4, .5, 'gold', tone=.6 * rng.uniform(-1, 1), pitch=rng.uniform(-40, 40), roll=rng.uniform(-40, 40))
    for x, z in ((-7.4, 9.4), (-6.2, 6.6), (6.8, 9.0), (8.0, 6.2), (7.2, 3.6)): s.group(h, .15); s.disc((x, 9.0, z), 1.4, .5, 'gold', tone=.4, pitch=78)
    # the lid, thrown back
    l = Frame((0, -8.4, 11.2), turn(pitch=-64), within=h); s.group(l, .3); s.egg((0, 8.4, 0), (13.6, 8.8, 5.4), 'wood', tex=lambda p, n, a: np.where(np.mod(p[:, 1] + 40, 3.4) < .6, -1.2, .1)); s.box((0, 8.4, -6.0), (20, 20, 6.0), 'wood', op=CUT, k=.2); s.group(l, .2); [s.egg((x, 8.4, .1), (1.5, 9.1, 5.7), 'iron', tone=.3) for x in (-9.4, 0, 9.4)]; s.group(l, .2); s.box((0, 8.4, -6.0), (20, 20, 6.0), 'iron', op=CUT, k=.1); s.group(l, .2); s.egg((0, 8.4, -.2), (12.2, 7.6, .8), 'lining', tone=.2)
    for x in (-9.4, 9.4): s.group(h, .2); s.box((x, .1, 4.0), (1.5, 9.1, 7.3), 'iron', soft=.3, tone=.1)
    s.group(h, .2); s.box((0, 8.9, 10.2), (14.0, .8, 1.0), 'iron', soft=.3, tone=.5); s.box((0, 9.4, 8.4), (2.4, .9, 2.6), 'gold', soft=.5, tone=.3); s.group(h, .1); s.egg((0, 10.3, 8.2), (.8, .5, 1.1), 'iron', tone=-1.4)
    # his crown: on the heap, a little to one side
    c = Frame((-2.6, 2.0, 15.4), turn(roll=-10), within=h); s.group(c, .2); s.ring((0, 0, .6), 4.0, 1.0, 'crown', tone=.3); s.egg((0, 0, 1.0), (3.6, 3.4, 1.8), 'velvet', tone=.2)
    for i in range(7): t = i * 2 * math.pi / 7; s.group(c, .2); s.limb((math.sin(t) * 4.0, math.cos(t) * 4.0, .8, 1.1), (math.sin(t) * 4.5, math.cos(t) * 4.5, 4.6, .5), 'crown', tone=.5); s.group(c, .15); s.egg((math.sin(t) * 4.6, math.cos(t) * 4.6, 5.2), (.9, .9, .9), 'ruby' if i % 2 == 0 else 'pearl', tone=.5)
    s.group(g, .3); s.ring((-8.9 - 3.6, 3.0, 11.6), 2.0, .55, 'gold', tone=.4)
    return s, dict(limb=ramp("3a1228 6c1c34 a42e3c d44c44 f07a58 fcb284 ffe4c4"), eye=ramp("6c1c34 a42e3c d44c44 f07a58 fcb284 ffe4c4 fff4e4"), tip=ramp("3a1c2c 683448 9a5a5c c88c74 ecbc98 fce4c4 fff8e8"), wood=ramp("24161c 402626 643c2e 8a5838 b07a4a d2a068 eecc98"), iron=ramp("1a1a28 2c2c40 44465c 64687c 8c909e b8bcc0 e4e6e0"), gold=ramp("5a3018 96581c cc8a28 f0b838 fcdc64 fff2a4 fffce0"), crown=ramp("6a3a18 a86a1e dca02c f8cc48 ffe880 fff8c0 ffffff"), ruby=ramp("5c0e28 94183a cc2c4c f05468 fc90920 ffc8c8 ffffff".replace("fc90920", "fc9092")), pearl=ramp("7c88b0 a8b4d0 d0dae8 ecf2f8 ffffff ffffff ffffff"), velvet=ramp("2c1038 481a54 6a2a72 8e4290 b268ac d49acc f0ccea"), lining=ramp("3c1020 641a2c 90283a b8424c d86a68 f09c90 fccec0")), dict(wood=dict(soft=12, gloss=0), limb=dict(gloss=.4), gold=dict(soft=14, gloss=1.2), crown=dict(gloss=1.2), ruby=dict(gloss=1.6), iron=dict(gloss=.5))


# --- snakes ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

def along(P, n=40):
    """A soft line through places, each with its thickness: n places on it."""
    P = np.array(P, float); q = np.concatenate([[2 * P[0] - P[1]], P, [2 * P[-1] - P[-2]]]); out = []
    for i in range(len(P) - 1):
        a, b_, c, d = q[i:i + 4]
        for t in np.linspace(0, 1, max(2, n // (len(P) - 1)), endpoint=False): out.append(.5 * ((2 * b_) + (-a + c) * t + (2 * a - 5 * b_ + 4 * c - d) * t * t + (-a + 3 * b_ - 3 * c + d) * t ** 3))
    return out + [P[-1]]


def snaky(s, f, P, of, n=40, tone=lambda i, t: 0.0, k=1.0, tex=None, g=None):
    """A body through those places: short limbs, one to the next, all one skin."""
    Q = along(P, n); s.group(f, k) if g is None else None
    for i in range(len(Q) - 1): s.limb(tuple(Q[i]), tuple(Q[i + 1]), of(i, i / (len(Q) - 1)) if callable(of) else of, tone=tone(i, i / (len(Q) - 1)), tex=tex)
    return Q


def viper(way=0, strike=0.0, sway=0.0):
    """A viper of the palms, green as jade with a stripe of gold: coiled twice, its neck drawn back in an S; strike: as it goes for you."""
    s = new(); s.marks = []; f = Frame((0, 0, 0)); w = 1.2 * math.sin(sway * 2 * math.pi); t_ = strike
    snaky(s, f, [(9.0, -5.4, 1.4, .5), (6.4, -8.6, 1.7, 1.2), (0, -9.4, 2.2, 1.9), (-7.4, -5.6, 2.5, 2.3), (-7.2, 2.0, 2.6, 2.5), (0, 5.0, 2.6, 2.6), (7.0, 1.0, 2.8, 2.6), (5.4, -4.6, 4.0, 2.6), (-1.0, -5.6, 5.6, 2.5), (-4.2, -1.4, 6.6, 2.4)], 'skin', 46, tone=lambda i, t: .1, tex=lambda p, n, a: np.where(n[:, 2] < -.05, -.6, 0))
    N_ = [(-4.2, -1.4, 6.6, 2.4), (-.8 + w, .8, 9.0 - 1.4 * t_, 2.3), (1.0 + w, -2.4 + 4 * t_, 12.4 - 3.0 * t_, 2.1), (w, -2.0 + 9 * t_, 16.4 - 5.0 * t_, 2.0), (w, 2.4 + 12 * t_, 17.6 - 6.4 * t_, 2.1)]
    Q = snaky(s, f, N_, 'skin', 28, k=1.0, tone=lambda i, t: .15); h = Frame((w, 3.6 + 12.4 * t_, 17.4 - 6.4 * t_), turn(pitch=16), within=f)
    s.group(h, 1.0); s.egg((0, -.2, .6), (3.7, 3.3, 2.3), 'scalp', tone=.1); s.egg((0, 2.9, .1), (2.5, 2.6, 1.7), 'scalp', tone=.2); s.group(h, .4); s.egg((0, 1.8, -1.2 - 1.6 * t_), (2.6, 3.0, 1.1), 'belly', tone=.2)
    if t_ > .3: s.group(h, .3); s.egg((0, 2.6, -.9), (2.0, 2.4, .9), 'mouth'); [(s.group(h, .1), s.limb((k * 1.1, 4.4, -.6, .5), (k * 1.1, 4.8, -2.6, .25), 'tusk', tone=.6)) for k in (-1, 1)]
    else: s.group(h, .1); s.limb((0, 4.8, -.6, .35), (0, 7.4, -.9, .3), 'mouth', tone=.6); [s.limb((0, 7.2, -.9, .3), (k * .9, 8.4, -1.0, .22), 'mouth', tone=.6) for k in (-1, 1)]
    s.marks.append(Drawn(h, (0, 1.9, 1.6), ["k...k", "Y...Y"], ["k.", "yY"], [".k", "Yy"], None, at=(0, 2), rat=(0, 0), lat=(0, 1), tones=dict(k='#123a2c', Y='#fff08a', y='#ffb83a'), shines='Yy'))
    allq = along([(9.0, -5.4, 1.4, .5), (6.4, -8.6, 1.7, 1.2), (0, -9.4, 2.2, 1.9), (-7.4, -5.6, 2.5, 2.3), (-7.2, 2.0, 2.6, 2.5), (0, 5.0, 2.6, 2.6), (7.0, 1.0, 2.8, 2.6), (5.4, -4.6, 4.0, 2.6), (-1.0, -5.6, 5.6, 2.5), (-4.2, -1.4, 6.6, 2.4)], 46) + Q; L_ = np.array([q[:3] for q in allq]); R = np.array([q[3] for q in allq])
    def bands_(p, n, tone, w_):
        c = f.back(p); d = np.sqrt(((c[:, None] - L_[None]) ** 2).sum(-1)); i = d.argmin(1); top = (c[:, 2] - L_[i, 2]) / R[i]; return [((np.mod(i, 7) < 3) & (top > .25), 'dark', .1), ((np.mod(i, 7) == 4) & (top > .1), 'gold', .2), ((top < -.35), 'belly', -.2)]
    return s, dict(skin=ramp("0c2e2a 145044 1c7a5c 34a474 6cce8c b0ecb0 ecffdc"), dark=ramp("0a2428 10403c 165c4c 247c5c 46a072 88c894 d0f0c4"), gold=ramp("7a5418 a87a1c d8a82c f4cc4c fce488 fff6c0 ffffe8"), belly=ramp("50684c 7c9668 acbf84 d4dca4 f0f0c8 fcfce4 ffffff"), mouth=ramp("541c34 8a2e48 c04c60 e07880 f4a49c fccec0 fff0e6"), tusk=TUSK, scalp=ramp("0c2e2a 145044 1c7a5c 34a474 6cce8c b0ecb0 ecffdc")), dict(scalp=dict(gloss=.4), skin=dict(soft=6, gloss=.5, paint=bands_, also=('dark', 'gold', 'belly')))


def mosaic(way=0, up=1.0, sway=0.0):
    """A snake of the ruins laid in small stones: it lies in the floor as a picture until somebody treads on it; then the stones get up. up: how far out of the floor it has come."""
    s = new(); s.marks = []; f = Frame((0, 0, 0)); w = 1.5 * math.sin(sway * 2 * math.pi)
    A = [(15.0, -4.0, 1.0, .9), (11.0, -9.0, 1.6, 1.9), (2.0, -10.0, 2.2, 2.7), (-7.0, -7.0, 2.6, 3.1), (-9.6, 0, 2.9, 3.3), (-4.0, 5.6, 3.0, 3.4), (4.6, 4.6, 3.2, 3.4), (8.0, -1.6, 4.0, 3.3), (3.0, -5.8, 6.2, 3.2), (-2.4, -3.6, 9.6, 3.1), (-1.0 + w * .5, .0, 14.4, 3.0), (.6 + w, -1.8, 19.4, 2.9), (w, -.4, 23.4, 2.8), (w, 2.6, 24.6, 2.8)]
    if up < 1: A = [(x, y, z * up + .8 * (1 - up), r) for x, y, z, r in A]
    Q = snaky(s, f, A, 'skin', 80, k=.8); h = Frame((w, 4.4, 24.6 * up + .8 * (1 - up)), turn(pitch=14), within=f); L_ = np.array([q[:3] for q in Q]); R = np.array([q[3] for q in Q])
    s.group(h, .8); s.egg((0, .4, .6), (4.4, 4.0, 2.7), 'skin', tone=.1); s.egg((0, 4.2, -.1), (3.0, 3.2, 2.1), 'skin', tone=.1); s.group(h, .3); s.egg((0, 2.8, -1.9), (3.4, 3.8, 1.2), 'skin', tone=-.4)
    for k in (-1, 1): s.group(h, .4); s.egg((k * 4.6, -1.8, .6), (2.4, .9, 3.0), 'skin', roll=k * 30, tone=.2)
    def stones(p, n, tone, w_):
        """Every little stone: which place along it, which place round it; the seams between them; and the picture they make."""
        c = f.back(p); inhead = (np.linalg.norm((h.back(p) - np.array((0, 2.0, 0))) / np.array((5.6, 6.6, 4.2)), axis=1) < 1); d = np.sqrt(((c[:, None] - L_[None]) ** 2).sum(-1)); i = d.argmin(1); j = np.minimum(i + 1, len(L_) - 1); t = L_[j] - L_[np.maximum(j - 1, 0)]; t /= np.linalg.norm(t, axis=1, keepdims=True) + 1e-9; rel = c - L_[i]; u = i + (rel * t).sum(1); side = np.cross(t, np.array((0, 0, 1.0))); side /= np.linalg.norm(side, axis=1, keepdims=True) + 1e-9; over = np.arctan2((rel * side).sum(1), rel[:, 2]) * R[i]
        hb = h.back(p); u = np.where(inhead, hb[:, 1] * 1.0 + 92, u); over = np.where(inhead, hb[:, 0], over); a_, b_ = np.floor(u / 2.3), np.floor(over / 2.3 + .5); fa = u / 2.3 - a_
        # rings of one colour each, as a floor is laid: sea green for most of it, then white, red, gold, red, white; two tones by turns from stone to stone
        ring_ = np.mod(a_, 13); kind = np.where(ring_ == 8, 1, np.where(ring_ == 9, 2, np.where(ring_ == 10, 3, np.where(ring_ == 11, 2, np.where(ring_ == 12, 1, 0))))); turn_ = np.mod(a_ + b_, 2) == 0; seam = fa < .2; low = (np.abs(over) > R[i] * 1.9) & ~inhead
        return [((kind == k_) & (turn_ == t_), st_, .45 if t_ else -.25) for k_, st_ in ((1, 'white'), (2, 'red'), (3, 'gold'), (0, None)) for t_ in (False, True)] + [(low, 'white', -.6), (seam & ~low, None, -.9)]
    s.marks.append(Drawn(h, (0, 2.8, 2.4), ["kk...kk", "Yy...yY"], ["kk.", ".Yy"], [".kk", "yY."], None, at=(1, 3), rat=(1, 1), lat=(1, 1), tones=dict(k='#1c2430', Y='#fff6b8', y='#ffc040'), shines='Yy')); s.group(h, .1); s.limb((0, 7.0, -.9, .45), (0, 10.0, -1.4, .35), 'red', tone=.8)
    return s, dict(skin=ramp("123a48 185868 1f7c88 36a2a6 6ccac0 acecd8 ecfff4"), gold=ramp("6a4418 98681c cc962c ecbc44 fcdc78 fff2b4 fffce4"), red=ramp("54182a 842834 b8443c dc6c4c f09c70 fccca4 fff0dc"), white=ramp("6a6470 948c90 c0b6b0 e0d8c8 f6f0de fffcf0 ffffff"), seam=ramp("2c2c38 3c3c48 50505a 66666c 807e80 a09c98 c4c0b4")), dict(skin=dict(soft=14, gloss=.5, paint=stones, also=('gold', 'red', 'white', 'seam')))


# --- the isle of fire, the Underglow ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

def salamander(way=0, step=0.0, lit=0.0):
    """A salamander: black and wet, blotches on it like coals under ash, and the end of its tail burns. lit: as it breathes in, the fire runs up its back."""
    s = new(); s.marks = []; f = Frame((0, 0, 0)); w = math.sin(step * 2 * math.pi); B_ = [(5.0 + 2.0 * w, -22.0, 4.6, .8), (6.4 + w, -16.4, 2.8, 2.1), (2.4 - w, -11.0, 3.8, 3.3), (-1.0 - w, -5.2, 5.2, 4.7), (0, .8, 5.6, 5.0), (0, 5.0, 6.2, 4.2)]
    Q = snaky(s, f, B_, 'skin', 36, k=1.8); L_ = np.array([q[:3] for q in Q]); R = np.array([q[3] for q in Q]); h = Frame((0, 7.4, 7.6), turn(pitch=2), within=f)
    s.group(h, 1.5); s.egg((0, 0, 1.0), (6.4, 4.8, 4.0), 'skin', tone=.1); s.egg((0, 4.0, -.2), (5.5, 3.6, 2.7), 'skin', tone=.2); s.group(h, .5); s.egg((0, 2.8, -2.2), (5.2, 4.2, 1.4), 'belly')
    for k in (-1, 1):
        for y, m in ((3.2, 1), (-8.0, -1)): d = 2.4 * w * k * m; s.group(f, 1.0); s.bent((k * 3.6, y, 4.8, 2.3), (k * 8.2, y + .6 + d * .5, 5.2, 1.9), (k * 9.0, y + 1.6 + d, 1.6, 1.6), 'skin', tone=.1); s.group(f, .5); [s.limb((k * 9.0, y + 1.8 + d, 1.2, 1.2), (k * (9.2 + q), y + 4.4 + d - .4 * abs(q), .6, .75), 'skin', tone=.35) for q in (-1.7, .3, 2.3)]
        s.group(h, .6); s.egg((k * 4.0, .8, 4.0), (2.1, 2.1, 1.9), 'skin', tone=.3)
    # coals: two rows of blotches, one on each side of its back, one over each eye and shoulder
    spots = [(j, k * .62 * R[j], .78 * R[j], 2.0 if j > 14 else 1.5) for j, k in ((8, -1), (12, 1), (15, -1), (19, 1), (20, -1), (24, 1), (26, -1), (29, 1))]; places = [L_[j] + np.array((dx, 0, dz)) for j, dx, dz, _ in spots]; sizes = [r for *_, r in spots]
    fire = [(0, 4.6, 0)] + ([(7, 2.6, 1), (12, 3.6, 1), (17, 4.4, 1), (22, 4.8, 1), (27, 4.0, 1)] if lit > .3 else [])
    for i, (j, l, back) in enumerate(fire):
        x, y, z, r = Q[j]; l *= (.5 + .7 * lit) if back else 1 + .3 * lit; z += r - 1.0 if back else 0; s.group(f, .5); s.bent((x, y, z, 1.9 - .5 * back), (x + .6, y - .8, z + l * .6, 2.2 - .6 * back), (x - .3, y - 1.4, z + l * 1.5, .4), 'glow', tone=-.3); s.group(f, .1); s.bent((x, y + 1.7 - .6 * back, z + .2, 1.2 - .4 * back), (x + .3, y + 1.3 - .6 * back, z + l * .45, 1.3 - .5 * back), (x, y + .4, z + l, .3), 'glow', tone=1.9)
    s.marks.append(Peepers(h, [(k * 4.2, 2.8, 4.4) for k in (-1, 1)], ["kkk", "Yyk"], dict(k='#0c0a12', Y='#fff6b0', y='#ffb830'), 'Yy')); s.hot = ['glow', 'coal']
    def coals(p, n, tone, w_):
        c = f.back(p); out = []
        for q, r in zip(places, sizes): d = np.linalg.norm((c - q) / np.array((r * .95, r * 1.25, r * .95)), axis=1); out += [(d < 1.15, 'coal', '2'), (d < .8, 'coal', '3'), (d < .42, 'coal', '5')]
        hb = h.back(p)
        for k in (-1, 1): d = np.hypot((hb[:, 0] - k * 2.1) / 1.3, (hb[:, 1] - 3.6) / 1.7); out += [((d < 1.0) & (hb[:, 2] > .8), 'coal', '3')]
        return out
    return s, dict(skin=ramp("110e1a 1d1828 2e273a 474056 6c6478 9e98a8 dcd6de"), belly=ramp("3a1c24 64302c 98503a c87c4e eaac70 fad8a4 fff2d8"), glow=ramp("a82c18 cc4018 ec6420 fa8c2c ffb040 ffd468 fff4b0"), coal=ramp("7c2014 a83418 dc5420 fa842a ffae40 ffd060 fff0a8")), dict(skin=dict(soft=6, gloss=1.2, paint=coals, also=('coal',)), glow=dict(cast=0, contrast=.3, edge=0), belly=dict(gloss=.2))


def starpuff(way=0, puff=0.0, step=0.0, shut=0.0):
    """A starpuff of the Underglow: an earthstar that gets up. A bag of dust sits in a star of thick petals, and it walks on the points of them. puff: how far it has drawn breath."""
    s = new(); s.marks = []; f = Frame((0, 0, 0)); q = 1 + .22 * puff; lift = 1.0 + 1.6 * abs(math.sin(step * 2 * math.pi)) * .6; c = Frame((0, 0, 6.4 + lift), within=f)
    for i in range(6):
        t = math.radians(30 + 60 * i); w = math.sin(step * 2 * math.pi + i * math.pi); x, y = math.sin(t), math.cos(t); o = 11.6 + .9 * w
        s.group(f, .35); s.bent((x * 2.4, y * 2.2, 5.0 + lift, 3.3), (x * 7.6, y * 7.0, 6.2 + lift + .8 * w, 3.0), (x * o, y * o * .94, .9 + .9 * max(0, w), .9), 'petal', tone=-.1 + .2 * (i % 2)); s.group(f, .15); s.bent((x * 4.4, y * 4.0, 7.6 + lift, 1.9), (x * 7.8, y * 7.2, 8.0 + lift + .8 * w, 1.7), (x * (o - 1.4), y * (o - 1.4) * .94, 2.6 + .9 * max(0, w), .5), 'inner', tone=.1)
    plates = lambda p, n, a: np.where(np.abs(np.sin(p[:, 0] * .95 + .6 * np.sin(p[:, 2])) * np.sin(p[:, 2] * .95 + p[:, 1] * .5)) < .14, -.8, .12)
    s.group(c, 1.6); s.egg((0, 0, 4.4 * q), (6.9 * q, 6.5 * q, 5.9 * q), 'bag', tex=plates); s.turned((0, 0, 8.4 * q), [(0, 4.0 * q), (1.8, 2.3), (3.6, 1.5), (4.4, 1.9)], 'bag', tone=.2)
    s.group(c, .2); s.egg((0, 0, 8.4 * q + 4.3), (1.5, 1.4, .8), 'hole', tone=-.8 + 1.8 * puff)
    for i in range(7): t = i * 2 * math.pi / 7; s.group(c, .15); s.limb((math.sin(t) * 1.6, math.cos(t) * 1.6, 8.4 * q + 3.8, .7), (math.sin(t) * 2.5, math.cos(t) * 2.4, 8.4 * q + 5.4, .35), 'bag', tone=.6)
    s.marks.append(Drawn(c, (0, 6.3 * q, 4.6 * q), ["kk...kk", "Yo...oY", ".......", "..kkk.."] if puff < .5 else ["kk...kk", "Yo...oY", ".......", "...k..."], ["kk", "oY", "..", ".k"], ["kk", "Yo", "..", "k."], None, at=(1, 3), rat=(1, 1), lat=(1, 0), tones=dict(k='#3a2030', Y='#b8ffe4', o='#4cd8b4'), shines='Yo')); s.hot = ['hole']
    return s, dict(petal=ramp("2e1c3c 4c3058 704878 986c98 c098b4 e0c4cc f8e8e4"), inner=ramp("54304c 7c4c60 a87478 d0a090 ecc8a8 faE8c8 fffae8".lower()), bag=ramp("3c2836 60424a 8a6660 b49080 d8b8a0 f0dcc0 fff6e0"), hole=ramp("143c44 1c5c60 2a8880 48bca4 84e4c4 c4fce0 ffffff")), dict(petal=dict(soft=5, gloss=.2), inner=dict(soft=4, gloss=.1), bag=dict(soft=9, gloss=.15), hole=dict(edge=0, cast=0))


def thief(way=0, step=0.0, glad=0.0):
    """A monkey of the palms who takes what shines: long arms, a tail that has hands of its own, a stranger's goggles on its brow and a coin where its tail ends."""
    s = new(); s.marks = []; f = Frame((0, 0, 0)); w = math.sin(step * 2 * math.pi); T_ = tufts(1.0, .5); h = Frame((0, 4.0, 14.6), turn(pitch=4), within=f)
    s.group(f, 2.0); s.egg((0, -3.0, 6.2), (4.7, 4.6, 4.8), 'fur', tex=T_); s.egg((0, .6, 9.2), (4.3, 3.8, 4.4), 'fur', tex=T_, tone=.1); s.group(f, .9); s.egg((0, 3.2, 7.4), (3.0, 1.8, 3.8), 'face', tone=-.1)
    for k in (-1, 1):
        s.group(f, 1.4); s.egg((k * 4.0, -1.6 - .6 * w * k, 4.2), (2.4, 3.6, 3.4), 'fur', tone=.1, tex=T_); s.group(f, .8); s.limb((k * 4.4, .4 - w * k, 1.5, 1.5), (k * 4.8, 4.2 - 1.6 * w * k, .9, 1.3), 'face', tone=-.1)
        s.group(f, 1.3); s.bent((k * 3.8, 1.2, 11.4, 1.9), (k * 8.2, 3.6 + .8 * w * k, 7.4, 1.6), (k * 6.6, 6.2 + 1.8 * w * k, 2.0, 1.35), 'fur', tone=.15, tex=T_); s.group(f, .5); s.egg((k * 6.5, 6.9 + 1.8 * w * k, 1.3), (1.7, 1.8, 1.2), 'face', tone=.1)
    t = .9 * math.sin(step * 2 * math.pi + 1.2); Q = [(0, -6.6, 5.0, 1.5), (t, -11.4, 5.4, 1.35), (1.4 * t, -13.6, 10.4, 1.25), (1.0 * t, -11.0, 15.6, 1.15), (1.2 + t, -7.6, 17.4, 1.05), (3.4 + t, -7.2, 15.2, 1.0), (1.8 + t, -7.6, 13.4, .9)]
    snaky(s, f, Q, 'fur', 30, k=.5, tone=lambda i, q: .1); s.group(f, .2); s.disc((1.6 + t, -6.6, 15.6), 1.9, .6, 'gold', tone=.7, pitch=72)
    # the head: round, a heart of bare skin, big ears, a tuft that will not lie down
    s.group(h, 1.5); s.egg((0, 0, 1.6), (5.6, 5.0, 4.9), 'fur', tex=T_, tone=.1); s.group(h, .7); [s.egg((k * 1.8, 3.6, 2.2), (2.3, 1.7, 2.1), 'face', tone=.2) for k in (-1, 1)]; s.egg((0, 4.6, -1.0), (3.1, 2.1, 2.1), 'face', tone=.3); s.group(h, .15); s.egg((0, 6.7, -.1), (.8, .5, .5), 'pit', tone=.5)
    for k in (-1, 1): s.group(h, .6); s.egg((k * 6.0, -.4, 2.0), (2.2, 1.1, 2.4), 'fur', roll=k * 8, tone=.3); s.group(h, .2); s.egg((k * 6.1, .5, 2.0), (1.3, .6, 1.5), 'face', tone=-.2)
    s.group(h, .6); s.bent((-.6, .4, 6.0, 1.3), (-1.4, .2, 8.8, 1.0), (.8, .6, 10.4, .35), 'fur', tone=.5); s.bent((.8, 0, 6.0, 1.2), (1.6, -.4, 8.2, .9), (3.4, -.2, 9.0, .35), 'fur', tone=.3)
    # the explorer's goggles, pushed up
    s.group(h, .2); s.ring((0, -.1, 4.5), 4.7, .6, 'strap', tone=-.1, pitch=8); [(s.group(h, .15), s.disc((k * 1.9, 4.1, 5.2), 1.7, .7, 'glass', pitch=66, tone=.5), s.ring((k * 1.9, 4.3, 5.2), 1.7, .5, 'gold', pitch=66, tone=.3)) for k in (-1, 1)]
    s.marks.append(Drawn(h, (0, 5.4, 2.0), ["kk...kk", "wK...Kw"], ["kk", "Kw"], ["kk", "wK"], None, at=(0, 3), rat=(0, 0), lat=(0, 1), tones=dict(k='#3a2018', w='#fff6d8', K='#2a1410'))); s.marks.append(Drawn(h, (0, 6.6, -2.4), ["m....m", ".mwwm."] if not glad else ["mwwwwm", ".mmmm."], [".m", "m."], ["m.", ".m"], None, at=(0, 3), rat=(0, 1), lat=(0, 0), tones=dict(m='#6a2a2a', w='#fff6e0')))
    return s, dict(fur=ramp("2e1a1a 543022 84502c b27a40 d8a85e f0d08c fff0c4"), face=ramp("6a3c3c 965e50 c08a6c e2b48e f6d6b0 feeed2 ffffff"), pit=INK, gold=ramp("7a4c1c b47a24 e4b038 fcd85c fff09c fffcd0 ffffff"), strap=BARK, glass=ramp("124a50 1c7478 34a8a0 70d4c4 b4f2e0 e8fff6 ffffff")), dict(fur=dict(ALIVE, gloss=.1), face=dict(soft=4, gloss=.1), gold=dict(gloss=1.2), glass=dict(gloss=1.6))


def tangle(way=0, step=0.0, reach=0.0):
    """A tangle of the Underglow: nobody knows what is under the threads. They hang to the ground and carry it along, small lamps at their ends; two lights look out from between them. reach: threads thrown forward."""
    s = new(); s.marks = []; f = Frame((0, 0, 0)); rng = np.random.default_rng(5); w = step * 2 * math.pi
    s.group(f, 1.5); s.egg((0, 0, 9.0), (4.8, 4.4, 5.6), 'dark', tone=-.4); s.group(f, .8); s.egg((0, -.3, 14.6), (5.6, 5.2, 3.6), 'thread', tone=.2)
    for ring_, (n, r, z0, low, thick, q) in enumerate(((11, 5.2, 13.8, 1.0, 1.25, -.2), (9, 4.4, 15.4, 4.4, 1.35, .2), (6, 2.6, 17.0, 8.6, 1.3, .5))):
        for i in range(n):
            t = (i + .5 * ring_) * 2 * math.pi / n + rng.uniform(-.1, .1); x, y = math.sin(t), math.cos(t)
            if ring_ > 0 and y > .55 and abs(x) < .62: continue                                                                         # (the parting before its face)
            if ring_ == 0 and y > .8 and abs(x) < .35: continue
            o = r + 2.2 + .5 * math.sin(w + i); e = low + rng.uniform(-.4, .8) + .6 * max(0, math.sin(w + i * 2.1)); s.group(f, .3); s.bent((x * r * .7, y * r * .66, z0, thick), (x * (o + .9), y * (o + .9) * .94, (z0 + e) / 2 + 1.4, thick * .95), (x * (o + .2 + .3 * ring_), y * (o + .2) * .94, e, thick * .5), 'thread', tone=q + .35 * rng.uniform(-1, 1))
            if i % 2 == 0: s.group(f, .15); s.egg((x * (o + .3 + .3 * ring_), y * (o + .3) * .94, e - .3), (.95, .9, .95), 'lamp', tone=.6)
    if reach > 0:
        for k, u in ((-1, .0), (1, .3)): s.group(f, .3); s.bent((k * 4.4, 3.6, 9.0, 1.2), (k * (6.4 + 2 * u), 9.0, 11.0 + 3 * reach, 1.0), (k * (3.0 + 3 * u), 10.0 + 9 * reach, 3.6, .6), 'thread', tone=.5); s.group(f, .15); s.egg((k * (3.0 + 3 * u), 10.4 + 9 * reach, 3.4), (1.2, 1.2, 1.2), 'lamp', tone=.9)
    s.marks.append(Drawn(f, (0, 5.4, 10.4), ["Yy...yY", "oO...Oo"], ["Yy", "oO"], ["yY", "Oo"], None, at=(0, 3), rat=(0, 0), lat=(0, 1), tones=dict(Y='#ffffff', y='#c8fff0', o='#7cf0d4', O='#38b8a0'), shines='YyoO', on=False)); s.hot = ['lamp']
    return s, dict(thread=ramp("2a2e5c 424c86 6474b0 90a2d0 bccae6 e0eaf6 fbfdff"), dark=ramp("14142c 1a1a36 222242 2c2c50 383860 484874 5c5c8a"), lamp=ramp("1c8c80 34b4a0 64dcc0 a0f4dc d0fff0 f0fffa ffffff")), dict(thread=dict(soft=7, gloss=.1), lamp=dict(cast=0, contrast=.5, edge=0), dark=dict(gloss=0))


def fenlight(way=0, step=0.0, big=1.0, of='green'):
    """A fen light: a small flame with nobody under it that goes ahead of you and waits."""
    s = new(); s.marks = []; f = Frame((0, 0, 9.0 + 1.0 * math.sin(step * 2 * math.pi)), big=big); w = math.sin(step * 2 * math.pi + .8); flame = lambda p, n, a: np.clip(1.7 - .5 * np.abs(p[:, 2] + .8), -1.4, 1.6)
    s.group(f, 1.6); s.egg((0, 0, 0), (4.0, 3.7, 3.9), 'flame', tex=flame); s.bent((0, -.2, 2.2, 3.0), (.9 * w, -.6, 6.0, 2.1), (-1.6 * w, -1.0, 10.4, .35), 'flame', tone=-.5); s.bent((-2.0, -.4, 1.4, 1.9), (-4.0 + .6 * w, -.6, 4.0, 1.2), (-3.4 - .8 * w, -.8, 7.0, .3), 'flame', tone=-.9); s.bent((2.0, -.4, 1.2, 1.8), (3.8 + .6 * w, -.6, 3.4, 1.1), (3.6 - .8 * w, -.8, 6.0, .3), 'flame', tone=-.9); s.bent((0, -.4, -2.6, 2.2), (.6 * w, -.8, -5.6, 1.0), (-.8 * w, -1.0, -7.6, .3), 'flame', tone=-1.0)
    s.marks.append(Drawn(f, (0, 3.9, .4), ["k..k", "k..k", "....", ".kk."], ["k.", "k.", "..", ".k"], [".k", ".k", "..", "k."], None, at=(1, 2), rat=(1, 2), lat=(1, -1), tones=dict(k='#123a34'))); s.hot = ['flame']
    return s, dict(flame=ramp("1a6a5c 269680 44c49c 84e8b8 bcfcd4 e6ffe8 ffffff") if of == 'green' else ramp("2a4a9c 3a6cc8 5c98ea 94c8fa c4e8ff eafaff ffffff")), dict(flame=dict(soft=5, gloss=0, cast=0, contrast=.35, edge=.3))


def walkingcap(way=0, step=0.0, puff=0.0, sleep=0.0):
    """The Walking Cap: the largest of the ring gets up. A broad cap with a fold in its brim, others grown on it, light under it where the gills are, a stout stem with a face that was asleep until just now, and roots for feet."""
    s = new(); s.marks = []; f = Frame((0, 0, 0)); w = math.sin(step * 2 * math.pi); c = Frame((0, -.6, 31.0), turn(pitch=5 + 4 * w * .3, roll=3 * w), within=f); skin_ = lambda p, n, a: np.where(np.sin(np.arctan2(p[:, 0], p[:, 1] + .01) * 9 + .18 * p[:, 2]) > .62, -.8, .05)
    for i in range(7):
        t = i * 2 * math.pi / 7 + .25; x, y = math.sin(t), math.cos(t); u = w * (1 if i % 2 else -1); s.group(f, .9); s.bent((x * 5.0, y * 4.6, 6.0, 3.4), (x * 10.0, y * 9.0 + 1.2 * u, 5.0 + .8 * max(0, u), 2.6), (x * 13.6, y * 12.4 + 2.0 * u, 1.1 + 1.2 * max(0, u), 1.1), 'stem', tone=-.2, tex=skin_)
    s.group(f, 1.8); s.turned((0, 0, 0), [(3.0, 8.4), (8.0, 9.2), (15.0, 8.8), (22.0, 7.0), (29.0, 5.8)], 'stem', tex=skin_); s.group(f, .5); s.turned((0, 0, 0), [(21.0, 7.4), (22.4, 9.6), (23.6, 7.6)], 'stem', tone=.5, tex=lambda p, n, a: np.where(np.sin(np.arctan2(p[:, 0], p[:, 1] + .01) * 15) > .2, -.9, .2))
    for k in (-1, 1): s.group(f, 1.1); s.bent((k * 7.4, 1.6, 17.4, 2.9), (k * 13.4, 4.6 + w * k, 13.0, 2.4), (k * 12.4, 9.0 + 2 * w * k, 7.0, 2.2), 'stem', tone=.1, tex=skin_); s.group(f, .5); [s.limb((k * 12.4, 9.4 + 2 * w * k, 6.4, 1.5), (k * (12.4 + q), 11.6 + 2 * w * k, 3.6, .7), 'stem', tone=.35) for q in (-2.2, .2, 2.4)]
    # the face: heavy lids, a nose like a knob, a mouth that is only a fold
    s.group(f, .7); [s.egg((k * 3.6, 7.6, 16.6), (2.9, 1.9, 1.5), 'stem', tone=.5, roll=-k * 10) for k in (-1, 1)]; s.egg((0, 9.4, 13.0), (1.9, 2.2, 1.9), 'stem', tone=.7)
    # the cap: under it the gills with their light, over them the great skin, its brim hanging uneven
    s.group(c, .4); s.disc((0, 0, .2), 20.4, 1.4, 'gill', hang=.8, tone=.2, tex=lambda p, n, a: np.where(np.sin(np.arctan2(p[:, 0], p[:, 1] + .01) * 30) > .1, -1.3, .5)); fl = lambda p, n, a: np.where(np.hypot(p[:, 0], p[:, 1]) > 16.6, .5, 0) + np.where(np.sin(p[:, 0] * .5 + 1) * np.sin(p[:, 1] * .6) * np.sin(p[:, 2] * .5) > .4, .5, 0)
    s.group(c, 2.4); s.egg((0, 0, 2.4), (22.0, 19.4, 6.2), 'cap', tex=fl); s.egg((-1.4, -1.0, 5.0), (13.6, 12.4, 5.4), 'cap', tone=.05); s.egg((0, 0, -8.6), (32, 32, 8.4), 'cap', op=CUT, k=1.0)
    for i in range(9): t = i * 2 * math.pi / 9 + .5; s.group(c, 1.6); s.egg((math.sin(t) * 19.0, math.cos(t) * 17.0, .8 - .6 * (i % 3)), (4.3, 4.1, 2.5), 'cap', tone=-.05)
    rng = np.random.default_rng(12)
    for x, y, r in ((-7.0, 7.0, 3.0), (4.6, 10.4, 2.2), (9.4, 1.4, 2.8), (-12.6, 1.0, 2.1), (1.2, 2.2, 2.5), (-3.4, -6.4, 2.8), (8.6, -8.4, 2.2), (-11.4, -7.6, 1.8), (12.6, 7.4, 1.6), (-12.4, 9.0, 1.5), (2.6, -12.4, 2.0)):
        z = 2.4 + 6.2 * math.sqrt(max(0, 1 - (x / 22.0) ** 2 - (y / 19.4) ** 2)); z2 = 5.0 + 5.4 * math.sqrt(max(0, 1 - ((x + 1.4) / 13.0) ** 2 - ((y + 1) / 12.0) ** 2)) if ((x + 1.4) / 13.0) ** 2 + ((y + 1) / 12.0) ** 2 < 1 else 0; z = max(z, z2); s.group(c, .25); s.egg((x, y, z), (r, r * .94, 1.0), 'spot', tone=.3)
    # others that grow on him
    for x, y, z, h_, r in ((-15.4, -2.0, 5.4, 6.6, 3.6), (-17.6, 3.2, 3.4, 4.4, 2.6), (14.6, -5.6, 5.8, 5.4, 3.0)): s.group(c, .3); s.bent((x, y, z - 1.6, 1.2), (x * 1.05, y, z + h_ * .5, 1.0), (x * 1.06, y, z + h_, .9), 'stem', tone=.3); s.group(c, .3); s.egg((x * 1.06, y, z + h_), (r, r * .95, r * .66), 'cap', tone=.4); s.egg((x * 1.06, y, z + h_ - r), (r * 1.6, r * 1.6, r * .82), 'cap', op=CUT, k=.2); s.group(c, .15); s.egg((x * 1.06, y + .4, z + h_ - .4), (r * .8, r * .7, .5), 'gill', tone=1.2)
    s.marks.append(Peepers(f, [(k * 3.6, 9.2, 15.0) for k in (-1, 1)], ["kkkk", "YYyk", ".oo."], dict(k='#2c1a34', Y='#f0fff4', y='#9cf4d8', o='#3cc0a4'), 'Yyo')); s.marks.append(Drawn(f, (0, 9.0, 9.6), ["m.......m", ".mmmmmmm."], ["....m", "mmmm."], ["m....", ".mmmm"], None, at=(0, 4), rat=(0, 3), lat=(0, 1), tones=dict(m='#4a3048'))); s.hot = ['gill']
    return s, dict(stem=ramp("3c304c 5e4c68 8a7486 b6a0a4 dccabe f4e8d6 fffaf0"), cap=ramp("1e1038 381a54 582a70 7c3e86 a05a98 c488b2 e6bcd0"), spot=ramp("6a5480 9a82a8 c8b4cc eadce6 faf2f4 ffffff ffffff"), gill=ramp("0e4a50 1a7a78 30aca0 5cd8c0 98f2d8 d0fff0 ffffff")), dict(stem=dict(soft=7, gloss=.1), cap=dict(soft=7, gloss=.05), gill=dict(cast=.3, contrast=.7, edge=0), spot=dict(gloss=.2))


def palequeen(way=0, beat=0.0, rage=0.0):
    """The Pale Queen: a moth as broad as a house, white as paper, with eyes painted on her wings that open when she is angry. beat: where her wings are, from -1 to 1."""
    s = new(); s.marks = []; z0 = 13.0 + 2.0 * beat; f = Frame((0, 0, z0)); flank = way in (90, -90, 270); T_ = tufts(1.5, .6)
    # her body: fur in rings, a ruff like a queen's collar, a small head, two combs for feelers
    s.group(f, 1.6); s.egg((0, -5.6, 8.0), (4.3, 6.4, 4.1), 'fur', tex=lambda p, n, a: np.where(np.mod(p[:, 1], 2.6) < .8, -1.0, .1)); s.egg((0, -11.4, 6.4), (2.9, 4.0, 2.8), 'fur', tone=-.1, tex=lambda p, n, a: np.where(np.mod(p[:, 1], 2.4) < .8, -1.0, .1)); s.egg((0, .8, 9.6), (5.4, 4.8, 5.0), 'fur', tex=T_)
    for i in range(9): t = -2.0 + i * .5; s.group(f, .5); s.egg((math.sin(t) * 5.0, 2.0 + math.cos(t) * 2.6, 11.0 + .6 * math.cos(t)), (1.8, 1.7, 2.6), 'ruff', tone=.1 + .4 * (i % 2), roll=math.degrees(t) * .3)
    h = Frame((0, 6.0 if flank else 5.0, 14.0), turn(pitch=8), within=f); s.group(h, 1.0); s.egg((0, 0, 1.0), (3.9, 3.7, 3.6), 'fur', tone=.2)
    for k in (-1, 1):
        if flank: s.group(h, .15); s.bent((k * 1.6, 1.8, 3.8, .6), (k * 4.4, 5.4, 6.6, .6), (k * 9.0, 9.6, 5.6, .35), 'comb', tone=.3); [(s.group(h, .1), s.limb((k * (2.2 + 6.0 * q), 2.8 + 6.0 * q, 4.6 + 2.6 * math.sin(q * 2.4), .4), (k * (3.6 + 6.0 * q), 1.4 + 6.0 * q, 3.4 + 2.6 * math.sin(q * 2.4), .25), 'comb', tone=.5)) for q in (.15, .32, .49, .66, .83)]
        else: s.group(h, .15); s.bent((k * 1.4, .6, 4.0, .6), (k * 4.0, 1.0, 9.6, .6), (k * 10.0, 1.4, 11.4, .35), 'comb', tone=.3)
        for i in range(0 if flank else 6): q = .25 + .13 * i; x, z = k * (1.4 + 8.6 * q ** 1.1), 4.0 + 9.4 * math.sin(q * 1.35); s.group(h, .1); s.limb((x, 1.0, z, .42), (x + k * 1.2, 1.2, z - 3.2 + 1.6 * q, .25), 'comb', tone=.5)
        for y, r in ((2.6, 1), (.2, .8)): s.group(f, .5); s.bent((k * 3.0, y, 6.4, .9), (k * 6.0, y + 2.0, 4.4, .75), (k * 5.0, y + 3.6, .8, .5), 'leg', tone=.2)
        s.group(h, .2); s.egg((k * 2.4, 2.5, 1.2), (1.7, 1.5, 1.9), 'eye', tone=.0)
    # a crown of small horns of light
    for i, x in enumerate((-2.2, 0, 2.2)): s.group(h, .2); s.limb((x, .8, 4.2, .9), (x * 1.3, .6, 7.2 + (1.6 if i == 1 else 0), .35), 'gold', tone=.6)
    # wings, thin as paper: from before and behind spread to both sides, from a side raised over her back. One dark line along the front edge, as if drawn with a pen; the lower ones end in long tails that turn in the air
    W_ = []; v = math.sin(beat * 2.2 + .6)
    for k in (-1, 1):
        a = 15 * beat; t_ = -1.0 if flank else 0
        if flank:                                                                                 # from a side one looks down on them as they lie out to both sides, the far one up the picture and the near one toward us
            lift = 9 + 16 * beat; u, l = Frame((k * 2.4, -5.0, 11.6), turn(roll=-k * lift), within=f), Frame((k * 2.4, -7.0, 10.2), turn(roll=-k * lift * .8), within=f)
            parts = ((u, (k * 15.6, -1.6, 0), (16.6, 9.8, .8), turn(yaw=k * 12), 'wing'), (u, (k * 28.6, 2.0, .1), (7.4, 5.2, .7), turn(yaw=k * 26), 'tipw'), (l, (k * 10.6, -9.4, -.9), (11.4, 8.6, .75), turn(yaw=-k * 34), 'wing2'))
            edge = ((u, (k * .6, 2.8, .7, 1.0), (k * 15.0, 9.4, .7, .95), (k * 34.4, 5.6, .5, .4)),); tail = (l, (k * 14.6, -16.0, -.9, 2.5), (k * 17.6, -23.0 + k * v, -1.2, 1.9), (k * 12.6, -29.6 + 2 * v, -1.6, 1.7))
        else:
            u, l = Frame((k * 3.0, -1.0, 12.0), turn(roll=-k * a), within=f), Frame((k * 3.0, -2.4, 9.6), turn(roll=-k * a * .7), within=f)
            parts = ((u, (k * 15.4, 0, 6.0), (16.4, .8, 10.0), turn(roll=-k * 26), 'wing'), (u, (k * 28.0, 0, 14.6), (7.6, .7, 5.0), turn(roll=-k * 42), 'tipw'), (l, (k * 10.4, -.4, -4.4), (11.6, .75, 8.4), turn(roll=k * 38), 'wing2')); edge = ((u, (k * .6, .5, 2.4, 1.0), (k * 16.0, .5, 16.9, .95), (k * 34.0, .5, 19.0, .4)),); tail = (l, (k * 14.0, -.6, -10.0, 2.7), (k * 19.0 + k * v, -.6, -17.0, 2.0), (k * 13.0 + 3 * v, -.6, -25.0, 1.9))
        for (fr, at, r, A_, n) in parts: g = Frame(at, A_, within=fr); s.group(fr, .5) if n == 'tipw' else s.group(g, .2); s.at(g).egg((0, 0, 0), r, n, tone=t_); W_.append((g, r, n, k))
        for fr, p0, p1, p2 in edge: s.group(fr, .3); s.bent(p0, p1, p2, 'rim', tone=.2 + t_)
        fr, p0, p1, p2 = tail; s.group(fr, .8); s.bent(p0, p1, p2, 'wing2', tone=.2 + t_); s.group(fr, .3); s.egg(p2[:3], (2.5, 1.0, 2.9) if not flank else (2.5, 2.9, 1.0), 'wing2', tone=.5 + t_)
    def painted(p, n, tone, w_, name):
        out = []
        for g, r, nm, k in W_:
            if nm != name or nm == 'tipw': continue
            q = g.back(p); u, v_ = q[:, 0] * k / r[0], (q[:, 1] / r[1] if flank else q[:, 2] / r[2]); here = np.abs(q[:, 2] / r[2] if flank else q[:, 1] / r[1]) < 1.6; e = np.hypot(u, v_); here &= e < 1.06; across = r[0]; up_ = r[1] if flank else r[2]
            sx, sz, sr = (.24, .02, .27) if nm == 'wing' else (.14, -.16, .30); d = np.hypot((u - sx) * across, (v_ - sz) * up_) / (min(across, up_) * 1.1); vein = np.abs(np.sin(np.arctan2(v_ + .1, u + 1.15) * 10)) < .13
            out += [(here & (e < .5) & (u < -.3), 'blush', .0), (here & vein & (e < .84) & (d > sr * 1.5), None, -.9), (here & (e > .80) & (e < .88) & (d > sr * 1.4), 'pale2', -.7), (here & (d < sr * 1.35), 'rim', .2 - 1.2 * flank), (here & (d < sr * 1.08), 'gold', .1 - .8 * flank), (here & (d < sr * .76), 'deep', .2 - 1.4 * flank), (here & (d < sr * .40), 'lamp', .2 + .8 * rage)]
        return out
    s.marks.append(Drawn(h, (0, 3.9, 1.6), ["Yo...oY", "oo...oo"], ["Yo", "oo"], ["oY", "oo"], None, at=(0, 3), rat=(0, 0), lat=(0, 1), tones=dict(Y='#ffffff', o='#ff8ab0'), shines='Yo')); s.hot = ['lamp']
    P_ = ramp("3e5a78 628a9c 8eb8b8 b8dacc dcf0e0 f4fcf0 ffffff"); looks = {n: dict(soft=8, gloss=0, edge=.5, paint=(lambda nm: lambda p, n_, t_, w_: painted(p, n_, t_, w_, nm))(n), also=('rim', 'pale2', 'gold', 'deep', 'lamp', 'blush')) for n in ('wing', 'wing2')}; looks['tipw'] = dict(soft=6, gloss=0, edge=.5)
    return s, dict(fur=ramp("5a5470 857e98 b0a8ba d6ced6 efe9ea fcfaf8 ffffff"), ruff=ramp("847c98 b0a6ba dad0d6 f4eeec fffcf8 ffffff ffffff"), wing=P_, tipw=P_, wing2=ramp("38527a 587e9a 82acb4 aed2c8 d4ecdc f0faec ffffff"), blush=ramp("5a4a78 8470a0 b098bc d4c0d2 ecdde4 faf2f4 ffffff"), rim=ramp("2a1a4a 42286a 62408c 8660aa ac8cc6 d2bce0 f0e6f6"), pale2=P_, gold=ramp("7c5420 b07c28 dca83c f6cc58 fee48c fff6c4 ffffff"), deep=ramp("1a1438 281e52 3c2e74 58469a 7c6cbc a89cd8 dcd6f2"), lamp=ramp("1c8c80 34b4a0 64dcc0 a0f4dc d0fff0 f0fffa ffffff"), comb=ramp("4a3060 6c4a84 9470a8 bc9cc8 dec8e2 f6ecf6 ffffff"), leg=ramp("4a4468 6c6690 9690b4 c0bcd4 e2e0ec f8f8fc ffffff"), eye=ramp("2a0e24 4a1a3c 7a2c58 b04a78 e07a9c fab4c4 ffe6ea")), dict(fur=dict(soft=6, gloss=0), ruff=dict(soft=6, gloss=0), eye=dict(gloss=1.6), gold=dict(gloss=.8), **looks)


# --- the great ones of fire, of the ruins, of the palms -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

def rocks(s, f, places, of='crust', seed=3, tone=.1, soft=.34):
    """Slabs of cold lava laid over something that glows, each with its flat sides and its corners worn: (place, half its sizes, turned how)."""
    rng = np.random.default_rng(seed)
    for (x, y, z), (a, b_, c_), (yw, pt, rl) in places: s.group(f, .12); s.box((x, y, z), (a, b_, c_), of, soft=soft * min(a, b_, c_) * 1.4, yaw=yw + rng.uniform(-9, 9), pitch=pt + rng.uniform(-7, 7), roll=rl + rng.uniform(-9, 9), tone=tone + .45 * rng.uniform(-1, 1))


def giant(way=0, reach=0.0, rage=0.0):
    """The Giant of the isle: he stands in the lava to his hips, and the sword in the ground is his. Slabs of cold stone over fire, horns like the skulls that lie about, a beard that drips. reach: one hand raised to strike."""
    s = new(); s.marks = []; f = Frame((0, 0, -3.0)); hornx = lambda p, n, a: np.where(np.mod(a * 5, 1) < .24, -1.1, .1); G = -.9 + .8 * rage; flow = lambda p, n, a: .9 * np.sin(p[:, 0] * .55 + 1.3 * np.sin(p[:, 2] * .35)) * np.sin(p[:, 2] * .6 + p[:, 1] * .4) + np.clip((8 - p[:, 2]) * .10, -.6, 1.2)
    s.group(f, 3.0); s.egg((0, -1.0, 8.0), (14.0, 9.4, 9.0), 'glow', tone=G, tex=flow); s.egg((0, -1.6, 22.0), (17.6, 10.0, 12.0), 'glow', tone=G, tex=flow); s.egg((0, -.6, 34.0), (9.0, 7.0, 7.0), 'glow', tone=G, tex=flow)
    P_ = []
    for k in (-1, 1): P_ += [((k * 7.9, 7.4, 25.6), (7.2, 2.9, 5.6), (k * 14, -12, k * 7)), ((k * 17.0, 3.0, 24.0), (3.6, 5.2, 5.4), (k * 30, 0, k * 6)), ((k * 5.6, 8.4, 17.0), (5.2, 2.2, 2.7), (k * 10, 4, -k * 4)), ((k * 5.2, 8.6, 11.0), (4.8, 2.2, 2.7), (k * 10, 8, k * 3)), ((k * 12.6, 5.6, 15.0), (3.1, 3.2, 5.0), (k * 42, 0, k * 10)), ((k * 11.4, 5.0, 6.0), (3.8, 3.0, 4.2), (k * 30, 0, 0)), ((k * 4.4, 8.0, 5.0), (4.2, 2.4, 2.6), (k * 6, 6, 0)),
                         ((k * 8.6, -9.0, 26.0), (8.0, 2.8, 6.4), (-k * 14, 10, k * 6)), ((k * 7.8, -9.4, 14.0), (7.2, 2.6, 5.0), (-k * 12, 0, 0)), ((k * 15.0, -5.6, 18.6), (3.2, 4.4, 7.0), (-k * 30, 0, 0)), ((k * 7.0, -8.0, 4.6), (6.6, 2.6, 4.0), (-k * 8, 0, 0))]
    rocks(s, f, P_, seed=4)
    for i in range(5): s.group(f, .12); s.box((0, -11.2 + .3 * i, 32.0 - 6.4 * i), (2.6, 1.8, 2.7), 'crust', soft=.8, pitch=20, roll=(-8, 10, -6, 9, 0)[i], tone=.5)
    for k in (-1, 1):
        r = reach if k > 0 else 0; sh, el, ha = np.array((k * 21.4, 0, 30.0)), np.array((k * (29.0 + 2 * r), 3.0, 18.0 + 22 * r)), np.array((k * (24.0 + 2 * r), 12.0 - 2 * r, 6.6 + 44 * r)); s.group(f, 2.0); s.bent((*sh, 5.6), (*el, 4.4), (*ha, 4.6), 'glow', tone=G, tex=flow); m = lambda a_, b_, q: a_ * (1 - q) + b_ * q; up_ = -1 if r > .5 else 1
        rocks(s, f, [(tuple(sh + (0, -.4, 2.6)), (7.6, 6.8, 5.4), (0, 0, k * 18)), (tuple(sh + (k * 3.6, -1.0, 8.6)), (3.4, 3.6, 3.8), (k * 20, 0, k * 26)), (tuple(sh + (k * 5.4, 2.6, -3.4)), (3.6, 5.0, 4.0), (k * 24, 0, k * 8)), (tuple(m(sh, el, .66) + (k * .8, 2.4, 0)), (3.8, 3.8, 3.9), (k * 12, 0, 0)), (tuple(el + (k * 1.6, 0, 0)), (4.3, 4.8, 4.2), (k * 8, 0, k * 8)), (tuple(m(el, ha, .40) + (k * .8, 2.0, 1.2)), (5.0, 4.8, 3.8), (k * 8, 0, 0)), (tuple(m(el, ha, .80) + (0, 1.8, 1.0)), (5.4, 4.8, 3.8), (0, 0, -k * 6))], seed=7 + k)
        for i, q in enumerate((-4.2, 0, 4.2)): s.group(f, .15); s.box((ha[0] + q, ha[1] + 3.0, ha[2] - 2.4 * up_), (1.8, 2.3, 2.7), 'crust', soft=.7, tone=.2 + .2 * (i % 2)); s.group(f, .15); s.box((ha[0] + q * 1.04, ha[1] + 4.2, ha[2] - 6.4 * up_), (1.55, 1.9, 1.9), 'crust', soft=.7, pitch=18 * up_, tone=.4 - .2 * (i % 2))
        s.group(f, .15); s.box((ha[0] - k * 6.6, ha[1] + 1.6, ha[2] - 1.0 * up_), (1.9, 1.9, 2.9), 'crust', soft=.7, roll=k * 20, tone=.2)
    # the head, low between his shoulders: a block for the skull, another for the brows, eyes that burn under them
    h = Frame((0, 7.0, 39.4), turn(pitch=8), within=f, big=1.16); s.group(h, .8); s.egg((0, -.6, 1.6), (7.4, 6.6, 7.0), 'glow', tone=G + .3); rocks(s, h, [((0, -.6, 4.6), (7.4, 6.4, 4.6), (0, 0, 0)), ((-3.9, 5.2, 4.4), (3.7, 1.9, 1.9), (-8, 0, 16)), ((3.9, 5.2, 4.4), (3.7, 1.9, 1.9), (8, 0, -16)), ((-6.0, 2.6, -2.0), (2.2, 3.6, 3.8), (-24, 0, 0)), ((6.0, 2.6, -2.0), (2.2, 3.6, 3.8), (24, 0, 0)), ((0, 6.6, .2), (1.5, 1.5, 2.7), (0, -10, 0)), ((0, -2.0, 9.0), (4.6, 4.2, 1.9), (0, 0, 0)), ((0, 3.0, -5.4), (5.4, 3.4, 2.0), (0, 0, 0))], seed=21, tone=.3)
    s.group(h, .15); [s.egg((k * 3.3, 6.4, 1.6), (2.1, 1.2, 1.2), 'glow', tone=2.4 + rage) for k in (-1, 1)]
    for x, l, t in ((-5.0, 5.0, .0), (-3.0, 8.0, .6), (-1.0, 10.4, .1), (1.2, 9.2, .8), (3.2, 7.4, .2), (5.1, 4.8, .5)): s.group(h, .4); s.bent((x, 6.2 - .2 * abs(x), -4.0, 1.7), (x * 1.05, 7.8 - .2 * abs(x), -4.6 - l * .5, 1.55), (x * .9, 7.6 - .2 * abs(x), -4.6 - l, .45), 'glow', tone=t + .5)
    for k in (-1, 1): s.group(h, .5); s.bent((k * 6.8, -.6, 6.0, 2.7), (k * 15.0, .2, 7.0, 2.4), (k * 18.8, 2.0, 14.0, 1.4), 'horn', tex=hornx, tone=.2); s.bent((k * 18.8, 2.0, 14.0, 1.4), (k * 19.4, 2.8, 17.6, .95), (k * 17.4, 4.0, 21.6, .35), 'horn', tone=.3)
    s.hot = ['glow']
    return s, dict(crust=ramp("1a141f 2a222e 3e3444 564a58 74667a 9a8a9a c6bcc2"), glow=ramp("9c2418 c43a18 e45a1e f8822a ffaa3c ffd060 fff2ac"), horn=ramp("4a3434 74584a a28466 ccb088 e8d2aa f8ecd0 fffdf0")), dict(crust=dict(soft=14, gloss=0, contrast=1.1), glow=dict(cast=.25, contrast=.6, edge=0), horn=dict(soft=9, gloss=.2))


def emperor(way=0, rage=0.0):
    """The head of the Stone Emperor: what was left of a statue as high as a tower. A wreath of gold, a beard in rows, cracks with light in them, eyes that were blank until you came too near."""
    s = new(); s.marks = []; f = Frame((0, 0, 1.0)); cr = cracked('glow', 13.0, .24, 23, where=lambda p, n: (p[:, 2] > 3) & (p[:, 2] < 37), hot=('3', '4'))
    s.group(f, 2.6); s.egg((0, -1.0, 26.0), (17.0, 15.0, 17.0), 'stone'); s.egg((0, 4.0, 14.0), (13.4, 11.0, 10.0), 'stone', tone=.1); s.group(f, 1.4); s.egg((0, 11.0, 30.0), (12.6, 3.6, 4.0), 'stone', tone=.1)
    # brows, nose, cheeks, lids, lips
    for k in (-1, 1): s.group(f, .9); s.bent((k * 2.0, 15.0, 27.0, 1.7), (k * 7.0, 14.4, 29.2, 2.0), (k * 13.0, 9.6, 27.0, 1.2), 'stone', tone=.5); s.group(f, .7); s.egg((k * 7.8, 11.6, 18.4), (4.4, 3.2, 4.2), 'stone', tone=.4); s.group(f, .25); s.egg((k * 6.4, 12.8, 23.6), (3.7, 2.0, 2.3), 'dark', tone=-.4); s.group(f, .2); s.egg((k * 6.4, 13.6, 23.4), (2.7, 1.6, 1.7), 'eye', tone=.2 + 1.0 * rage)
    s.group(f, .7); s.limb((0, 15.0, 27.0, 1.9), (0, 17.4, 19.6, 2.6), 'stone', tone=.7); s.egg((0, 17.2, 18.6), (3.3, 2.0, 1.7), 'stone', tone=.6); s.group(f, .4); s.egg((0, 15.2, 14.2), (4.0, 1.7, 1.1), 'stone', tone=.5); s.egg((0, 14.9, 12.4), (3.3, 1.7, 1.2), 'stone', tone=.4)
    # the beard: rows of curls, each like the last
    for j, (z, r, n) in enumerate(((11.0, 12.6, 9), (7.6, 12.4, 9), (4.2, 11.4, 8), (1.2, 9.6, 7))):
        for i in range(n): t = -1.30 + 2.6 * (i + .5 * (j % 2)) / (n - .5); x, y = math.sin(t) * r, 3.4 + math.cos(t) * (r - .6); s.group(f, .35); s.egg((x, y, z), (2.0, 1.8, 2.3), 'stone', tone=-.1 + .5 * ((i + j) % 2))
    for k in (-1, 1): s.group(f, .5); s.bent((k * 1.0, 15.8, 16.4, 1.3), (k * 6.0, 14.4, 15.0, 1.7), (k * 10.4, 10.6, 11.6, 1.0), 'stone', tone=.5)
    # hair: a fringe of locks over the brow and before the ears; the wreath through it
    s.group(f, 1.0); s.egg((0, -3.0, 29.0), (17.6, 14.8, 16.6), 'stone', tone=-.4); s.egg((0, 17.0, 20.0), (15.0, 9.0, 13.4), 'stone', op=CUT, k=.6)
    # and over his head, and down behind it, curl beside curl as his beard has them, each row between those of the last
    for j, (phi, n) in enumerate(((58, 19), (43, 16), (28, 11), (13, 5), (0, 1), (72, 21), (86, 22), (101, 21), (116, 18), (130, 14))):
        q = math.radians(phi)
        for i in range(n):
            t = 2 * math.pi * (i + .5 * (j % 2)) / n
            if phi > 70 and math.cos(t) > (-.3 if phi < 80 else .34 if phi < 90 else .12): continue                                                     # (before his ears it is the face's)
            x, y, z = math.sin(q) * math.sin(t) * 17.4, -3.0 + math.sin(q) * math.cos(t) * 14.6, 29.0 + math.cos(q) * 16.6
            s.group(f, .32); s.egg((x, y, z), (2.9, 2.7, 2.3), 'hair', tone=(.1 if (i + j) % 2 else -.35))
    for i in range(11): t = -1.25 + .25 * i; x, y = math.sin(t) * 16.0, -1.0 + math.cos(t) * 15.2; s.group(f, .4); s.bent((x * .9, y * .92, 35.4, 1.6), (x * 1.02, y * 1.02, 33.0, 2.0), (x * 1.0 + .9 * (1 if i % 2 else -1), y * 1.03, 30.0 - .5 * (i % 2), .9), 'stone', tone=.1 + .35 * (i % 2))
    for k in (-1, 1): [(s.group(f, .5), s.egg((k * 15.6, 4.0 - .6 * j, 26.0 - 4.4 * j), (2.6, 3.0, 2.5), 'stone', tone=.1 + .3 * (j % 2))) for j in range(3)]
    for k in (-1, 1):
        for i in range(8):
            if k > 0 and i in (3, 4): continue                                                                                # (leaves that have fallen)
            t = k * (.14 + .30 * i); x, y = math.sin(t) * 17.8, -1.0 + math.cos(t) * 16.2; s.group(f, .2); s.egg((x, y, 34.4 - .2 * i), (3.1, 1.2, 1.7), 'gold', yaw=math.degrees(t), roll=-k * 24, tone=.2 + .4 * (i % 2)); s.egg((x * .99, y * .99, 36.6 - .2 * i), (2.5, 1.1, 1.3), 'gold', yaw=math.degrees(t), roll=-k * 40, tone=.1)
    # where something has broken off: a corner of the crown of his head, an ear
    s.group(f, .2); s.egg((13.0, 2.0, 40.0), (7.0, 7.0, 6.0), 'stone', op=CUT, k=.2); s.group(f, .2); s.egg((9.6, 1.0, 37.4), (4.2, 4.6, 3.0), 'broke', tone=-.2, roll=40)
    for x, y, z, r in ((-13.0, -6.0, 38.0, 3.4), (-6.0, -4.0, 43.0, 2.8), (-15.6, 5.0, 22.0, 2.4)): s.group(f, .5); s.egg((x, y, z + 1), (r, r * .9, r * .5), 'moss', tone=.3)
    s.hot = ['glow', 'eye']
    return s, dict(hair=ramp("3a3644 5c5664 847c84 aca29e cec2b2 e8dec8 fbf6e6"), stone=ramp("3a3644 5c5664 847c84 aca29e cec2b2 e8dec8 fbf6e6"), broke=ramp("6a6068 948a8c beb4ac e0d6c6 f6efde fffcf2 ffffff"), gold=ramp("5a3018 96581c cc8a28 f0b838 fcdc64 fff2a4 fffce0"), dark=INK, eye=ramp("7c3c14 b8641c e8942c ffc04c ffe08c fff6cc ffffff"), glow=ramp("7c3c14 b8641c e8942c ffc04c ffe08c fff6cc ffffff"), moss=ramp("1e3a26 2e5630 44763a 609848 84b858 b0d67c e4f4b4")), dict(hair=dict(soft=4, gloss=0, contrast=1.1), stone=dict(soft=16, gloss=0, paint=cr, also=('glow',)), gold=dict(gloss=.9), eye=dict(cast=0, contrast=.4, edge=0), moss=dict(gloss=0))


def hand(way=0, fist=0.0):
    """One of his hands: open and flat, or a fist."""
    s = new(); s.marks = []; f = Frame((0, 0, 0)); cr = cracked('glow', 9.0, .24, 5, hot=('3', '4'))
    s.group(f, 1.8); s.egg((0, -2.0, 7.0), (8.0, 8.0, 5.0), 'stone'); s.group(f, 1.2); s.turned((0, -10.0, 7.0), [(-4.6, 5.0), (0, 5.6), (4.6, 5.0)], 'stone', pitch=90, tone=-.1); s.group(f, .2); s.egg((0, -14.6, 7.0), (4.8, 1.4, 4.6), 'broke', tone=.4)
    for i, x in enumerate((-6.0, -2.1, 1.9, 5.8)):
        L_ = (9.6, 11.4, 10.8, 8.4)[i]; s.group(f, .7)
        if fist > .5: s.bent((x, 4.0, 9.6, 2.5), (x, 8.4, 8.0, 2.4), (x, 6.4, 3.0, 2.1), 'stone', tone=.2 + .2 * (i % 2))
        else: s.bent((x, 3.4, 8.0, 2.4), (x * 1.16, 3.4 + L_ * .55, 9.0, 2.2), (x * 1.2, 3.4 + L_, 5.0, 1.5), 'stone', tone=.2 + .2 * (i % 2))
    s.group(f, .8); s.bent((7.4, -3.0, 7.0, 2.7), (11.6, .6, 6.6, 2.3), (10.6 if fist < .5 else 7.0, 5.0 if fist < .5 else 7.6, 4.6, 1.7), 'stone', tone=.3); s.group(f, .3); s.ring((0, -7.4, 7.0), 5.9, 1.1, 'gold', pitch=90, tone=.3); s.hot = ['glow']
    return s, dict(stone=ramp("3a3644 5c5664 847c84 aca29e cec2b2 e8dec8 fbf6e6"), broke=ramp("6a6068 948a8c beb4ac e0d6c6 f6efde fffcf2 ffffff"), gold=ramp("5a3018 96581c cc8a28 f0b838 fcdc64 fff2a4 fffce0"), glow=ramp("7c3c14 b8641c e8942c ffc04c ffe08c fff6cc ffffff")), dict(stone=dict(soft=8, gloss=0, paint=cr, also=('glow',)), gold=dict(gloss=.9))


def sunplume(way=0, sway=0.0, rage=0.0):
    """Sunplume: a snake of the palms with the feathers of every bird there. It hangs in the air in three turns, a fan of plumes round its head like a sun, two long ones at the end of its tail."""
    s = new(); s.marks = []; f = Frame((0, 0, 2.0)); w = math.sin(sway * 2 * math.pi)
    A = [(-16.0, -12.0, 9.0 + w, .8), (-9.0, -15.0, 7.0, 2.2), (3.0, -14.6, 6.4 - w, 3.4), (13.6, -8.0, 7.4, 4.2), (13.0, 2.6, 8.6 + w, 4.6), (2.0, 8.0, 9.4, 4.7), (-9.0, 5.0, 11.0 - w, 4.6), (-12.4, -4.0, 14.4, 4.4), (-5.0, -9.6, 18.6, 4.2), (5.4, -7.4, 23.0 + w, 4.0), (7.0, 1.0, 28.0, 3.8), (1.6 + w, 3.4, 34.4, 3.6), (0 + w, 2.0, 40.0, 3.6), (w, 5.0, 43.4, 3.6)]
    Q = snaky(s, f, A, 'skin', 96, k=1.0); L_ = np.array([q[:3] for q in Q]); R = np.array([q[3] for q in Q]); h = Frame((w, 8.4, 43.6), turn(pitch=8), within=f)
    # small feathers down its back, in three colours
    for i in range(8, len(Q) - 6, 4):
        x, y, z, r = Q[i]; tn = L_[min(i + 2, len(Q) - 1)] - L_[i - 2]; tn /= np.linalg.norm(tn) + 1e-9; of = ('teal', 'gold', 'red')[(i // 4) % 3]; s.group(f, .2); up = np.array((0, 0, 1.0)); a_ = np.array((x, y, z)) + up * r * .8; b_ = a_ - tn * 3.4 + up * (2.0 + .5 * r); s.limb((*a_, 1.5), (*b_, .6), of, tone=.3)
    for d, of in ((-1, 'red'), (0, 'gold'), (1, 'teal')): s.group(f, .2); s.bent((-15.4, -12.0, 9.0 + w, 1.1), (-21.0, -11.0 + 1.5 * d, 10.4 + 1.4 * d, 1.9), (-27.0, -8.0 + 3.0 * d, 9.0 + 4.6 * d + w, .5), of, tone=.3)
    # the head: long, a beak of horn to its nose, plumes that fan out behind it
    s.group(h, 1.2); s.egg((0, 0, .8), (5.6, 5.2, 4.2), 'skin', tone=.1); s.egg((0, 5.2, -.4), (4.0, 4.4, 2.9), 'skin', tone=.2); s.group(h, .4); s.bent((0, 7.4, 1.6, 2.2), (0, 10.4, .8, 1.8), (0, 11.2, -1.8, .6), 'beak', tone=.4); s.group(h, .4); s.egg((0, 4.4, -2.8), (3.6, 4.4, 1.4), 'belly', tone=.1)
    flank = way in (90, -90, 270)
    for j, (n, r0, r1, wide, of, back, tn) in enumerate(((9, 4.2, 19.0, 2.5, 'red', -4.6, -.1), (8, 3.8, 15.0, 2.4, 'gold', -3.2, .2), (7, 3.2, 10.6, 2.1, 'teal', -1.8, .4))):
        for i in range(n):
            t = math.radians(-112 + 224 * (i + .5) / n); x, z = math.sin(t), math.cos(t); y1 = back - (2.4 if not flank else 9.0 - 2 * j) * (1 - .3 * abs(x)); s.group(h, .16); s.bent((x * r0, back, 1.0 + z * r0, 1.0), (x * (r0 + r1) * .56, back - .6 - .5 * (back - y1), 1.0 + z * (r0 + r1) * .56, wide), (x * r1 * (1 if not flank else .62), y1, 1.0 + z * r1 * (1 if not flank else .9), .9), of, tone=tn + .25 * (i % 2)); s.group(h, .1); s.egg((x * r1 * (.90 if not flank else .56), y1 + .9 + (0 if not flank else 1.0), 1.0 + z * r1 * (.90 if not flank else .82)), (1.15, .6, 1.15), ('gold', 'teal', 'red')[j], tone=.9)
    s.marks.append(Peepers(h, [(k * 3.6, 3.6, 3.0) for k in (-1, 1)], ["kkkk", "YYyk", ".oo."], dict(k='#14201c', Y='#fff8c8', y='#ffd04c', o='#f09030'), 'Yyo')); s.hot = []
    def scales_(p, n, tone, w_):
        c = f.back(p); d = np.sqrt(((c[:, None] - L_[None]) ** 2).sum(-1)); i = d.argmin(1); rel = c - L_[i]; low = rel[:, 2] < -.30 * R[i]; band = np.mod(i, 12); dots = (np.mod(i * 1.0, 3) < 1) & (np.abs(np.mod(np.arctan2(rel[:, 2], np.hypot(rel[:, 0], rel[:, 1]) + .01) * R[i] + 30, 3.0) - 1.5) < .7)
        return [(~low & (band < 2), 'gold', .0), (~low & (band == 2), 'red', -.2), (~low & (band > 3) & dots, None, .55), (low, 'belly', -.2)]
    return s, dict(skin=ramp("0a2e34 12504a 1e7a60 3aa676 74cc8c b6eab0 f0ffdc"), belly=ramp("6a5434 96784a c4a468 e4cc90 f6e6b8 fff8dc ffffff"), red=ramp("4a1020 7c1c2c b43034 e0524a f88a68 ffc09a ffeedc"), gold=ramp("6a3c14 a4661c dc9c2c fccc48 ffe686 fff6c0 ffffff"), teal=ramp("0c3a50 14607a 2090a0 48bcbc 8ae0d0 c8f8e4 ffffff"), beak=ramp("3a2c38 5c4848 84695c ac9078 d0b898 eedcbc fff8e4")), dict(skin=dict(soft=7, gloss=.3, paint=scales_, also=('gold', 'red', 'belly')), red=dict(soft=4), gold=dict(soft=4, gloss=.3), teal=dict(soft=4))


def flurry(way=0, t=0.0):
    """Drizzle's winter coat: the small cloud in a bad temper with snow on it, and what falls from it is snow."""
    import drizzle as Dz
    s, dress, looks = Dz.drizzle(way, 'rains', t, falls=False); f = Frame((0, 0, 0)); z = 13.4
    for x, y, zz, r, h_ in ((3.4, -1.8, z + 8.6, 3.9, 1.5), (-3.8, -1.6, z + 7.2, 3.5, 1.4), (-7.6, -.6, z + 2.4, 3.0, 1.1), (7.8, -.4, z + 2.8, 3.1, 1.1)): s.group(f, .5); s.egg((x, y, zz), (r, r * .9, h_), 'snow', tone=.5)
    for i, x in enumerate((-6.4, -2.2, 2.0, 6.2)): s.group(f, .2); s.limb((x, 2.6 - .1 * abs(x), z - 3.6, .9), (x, 2.8 - .1 * abs(x), z - 6.6 - 1.0 * (i % 2), .25), 'ice', tone=.4)
    for i, (x, y) in enumerate(((-8.6, 1.0), (-5.0, 3.0), (-1.4, .4), (2.2, 3.0), (5.6, .8), (8.6, 2.4))): q = (t + i * .37) % 1.0; s.marks.append(mark(Frame((0, 0, 0)), (x + .8 * math.sin(q * 6), y, 7.6 - 7.0 * q), [".w.", "www", ".w."] if i % 2 else ["w"], [".w.", "www", ".w."] if i % 2 else ["w"], at=(1, 1) if i % 2 else (0, 0), sat=(1, 1) if i % 2 else (0, 0), tones=dict(w='#f4fbff'), on=False, back=[".w.", "www", ".w."] if i % 2 else ["w"]))
    dress = dict(dress, cloud=ramp("4a5480 6a7aa8 94a6ca bccbe2 dde7f3 f4f9fc ffffff"), snow=ramp("7e88ac a6b2cc cad6e6 e6eef6 f8fbff ffffff ffffff"), ice=ICE_); return s, dress, dict(looks, snow=dict(gloss=0, soft=5), ice=dict(gloss=1.0))


# --- the harder rock of the home island: for iron and for steel ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

def stonefin(way=0, out=1.0, turn_=0.0):
    """A stonefin of the slate: a fish that was pressed into the rock long ago and still swims in it. out: how far it has come up; at 0 only its fin is seen, and the floor breaks up before it."""
    s = new(); s.marks = []; f = Frame((0, 0, -9.0 + 17.0 * out), turn(pitch=-16 * out + 8)); lay_ = lambda p, n, a: np.where(np.mod(p[:, 2] * .9 + .25 * np.sin(p[:, 1] * .7), 2.3) < .5, -1.0, .1); w = 3.0 * turn_
    s.group(f, 2.0); s.egg((0, -1.0, 0), (4.6, 9.0, 4.6), 'slate', tex=lay_); s.limb((0, 4.0, .2, 4.2), (0, 11.6, .4, 2.3), 'slate', tex=lay_, tone=.1); s.bent((0, -6.0, 0, 3.6), (w * .5, -12.0, .4, 2.1), (w, -17.0, .8, 1.2), 'slate', tex=lay_)
    s.group(f, .5); s.bent((w, -16.6, 1.0, 1.3), (w, -19.4, 4.4, 1.4), (w, -21.4, 9.0, .4), 'slate', tone=.2); s.bent((w, -16.6, .4, 1.2), (w, -18.8, -2.0, 1.1), (w, -20.4, -5.0, .4), 'slate', tone=-.1)
    s.group(f, .6); s.bent((0, 1.6, 3.6, 2.2), (0, -2.4, 8.8, 1.7), (0, -6.4, 12.4, .5), 'slate', tone=.3, tex=lay_)
    for k in (-1, 1): s.group(f, .5); s.bent((k * 3.6, 2.6, -1.8, 1.6), (k * 8.4, -.4, -3.2, 1.4), (k * 11.6, -4.4, -4.0, .4), 'slate', tone=.1)
    # what is left of its bones: ribs along its side, teeth, a shell for an eye
    for i, y in enumerate((-7.2, -5.0, -2.8, -.6)):
        for k in (-1, 1): s.group(f, .1); s.bent((k * 2.6, y, 4.0 - .1 * i, .55), (k * 4.7, y - .5, .6, .6), (k * 3.0, y - 1.0, -3.4, .4), 'bone', tone=.3)
    s.group(f, .3); s.egg((0, 9.0, -1.9), (2.6, 3.4, 1.1), 'pit', tone=-.4)
    for i in range(4):
        for k in (-1, 1): y = 7.0 + 1.5 * i; r = 2.9 - .35 * i; s.group(f, .08); s.limb((k * r, y, -1.0, .5), (k * r * .96, y + .2, -2.8, .22), 'bone', tone=.7)
    for k in (-1, 1): s.group(f, .15); s.disc((k * 3.5, 6.4, 1.7), 1.7, .6, 'shell', roll=k * 84, tone=.3)
    s.marks.append(Peepers(f, [(k * 4.1, 6.5, 1.7) for k in (-1, 1)], [".Y.", "YKo", ".o."], dict(Y='#ffe9a4', o='#d89a3c', K='#4a2c1c'), 'Yo'))
    return s, dict(slate=SLATE, bone=ramp("5a504e 86786c b0a08c d4c4aa ecdfc6 f9f2e0 ffffff"), pit=INK, shell=ramp("4a2c1c 7c4c24 b47a34 dca84c f4d078 fcecb0 fffbe4")), dict(slate=dict(soft=9, gloss=.1), bone=dict(soft=8, gloss=0), shell=dict(gloss=.6))


class Ready(tuple):
    """One that is a picture already: its pixels, and which of them shine."""


def shot(made, *a, **k): return made if isinstance(made, Ready) else L_shot(made, *a, **k)


GROWS = dict(copper='stone', iron='slate', tin='rimstone', coal='rimstone', lode='slate')                             # which rock each ore is at home in
def nugget(way=0, step=0.0, up=1.0, of='copper', k=4):
    """A nugget: one of the lumps on the floor gets up. It is the very lump of the game (orerocks.py), its stones and its metal, on four stumps of its own rock, two lights in the crack between them. It comes in every ore there is, and leaves that ore. up: 0, it lies there like any other."""
    import orerocks as O
    rock = GROWS[of]; c_, s_ = math.cos(math.radians(way)), math.sin(math.radians(way)); w = math.sin(step * 2 * math.pi); things = O.comp(rock, of, 1, int(k)); lift = 3.9 * up + .35 * abs(w)
    def put(c, x, y, z): c.at = np.array((x, y, z), float) - c.mid
    for c in things: c.N, c.D = np.vstack([c.N, [[0, 0, -1.0]]]), np.append(c.D, 0.0)                                       # (a stone that is lifted has an underside)
    for c in things: m = c.at + c.mid; x, y = m[0], m[1] + 4.4; put(c, x * c_ + y * s_, -x * s_ + y * c_ - 4.4, lift + m[2])
    legs = []
    if up > .1:
        for i, (x, y, m) in enumerate(((-3.7, 2.7, 1), (3.7, 2.7, -1), (-3.5, -2.5, -1), (3.5, -2.5, 1))):
            y += 1.3 * w * m; q = O.Rock(rock, (0, 0, 0), 1.95, 4.6, 31 + i, 4, top=.96, turn=.5 + .3 * i, form='block'); put(q, x * c_ + y * s_, -x * s_ + y * c_ - 4.4, max(0, .8 * w * m)); legs.append(q)
    for c in legs + things: c.at, c.mid, c.D = c.at * O.TAD, c.mid * O.TAD, c.D * O.TAD
    sh = O.drawn(legs + things, rock); im = {(int(r - sh.oy), int(c - sh.ox)): tuple(int(v) for v in sh.rgb[r, c]) for r, c in np.argwhere(sh.on)}; lit = set()
    if up > .4 and way % 360 != 180:
        rows = {0: ["kkkkkkk", "kYykYyk", "koOkoOk", ".kkkkk."], 90: ["kkkk", "kYyk", "koOk", ".kk."], 270: ["kkkk", "kYyk", "koOk", ".kk."]}[way % 360]; T = dict(k=(24, 20, 34), Y=(255, 246, 192), y=(255, 214, 92), o=(255, 186, 64), O=(232, 128, 42)); r0, c0 = -7 - int(round(.35 * abs(w))), {0: -3, 90: 2, 270: -5}[way % 360]
        for i, row in enumerate(rows):
            for j, ch in enumerate(row):
                if ch != '.' and (r0 + i, c0 + j) in im: im[(r0 + i, c0 + j)] = T[ch]; lit |= {(r0 + i, c0 + j)} if ch != 'k' else set()
    return Ready((im, lit))


def geodeling(way=0, step=0.0, shut=0.0):
    """A geodeling of the deeprock: one of the round stones there has somebody in it. The shell is broken open above, and its crystals are what it has for spines. shut: rolled up, a round stone again."""
    s = new(); s.marks = []; w = math.sin(step * 2 * math.pi); f = Frame((0, 0, 1.0 * (1 - shut)))
    if shut < .5:
        for k in (-1, 1):
            for y, m in ((4.0, 1), (-3.0, -1)): s.group(f, .5); s.egg((k * 4.0, y + 1.3 * w * k * m, 1.2), (1.7, 2.2, 1.4), 'skin', tone=.2)
        s.group(f, 1.2); s.egg((0, 5.4, 4.6), (4.6, 4.2, 3.8), 'skin', tone=.1); s.limb((0, 8.0, 3.8, 2.1), (0, 10.6, 3.0, 1.1), 'skin', tone=.3); s.group(f, .2); s.egg((0, 11.6, 3.2), (.9, .7, .8), 'pit', tone=.6)
    s.group(f, 1.6); s.egg((0, -1.0, 6.2), (8.0, 7.6, 6.6), 'rock', tex=lambda p, n, a: np.where(np.sin(p[:, 0] * 1.3 + 2) * np.sin(p[:, 1] * 1.2) * np.sin(p[:, 2] * 1.3) > .4, -.6, 0))
    if shut < .5:
        s.group(f, .25); s.egg((0, -1.0, 12.4), (6.2, 5.8, 4.4), 'rock', op=CUT, k=.2); s.group(f, .2); s.ring((0, -1.0, 9.4), 6.5, .9, 'agate', tone=.5, narrow=.94); s.egg((0, -1.0, 8.2), (6.0, 5.6, 1.8), 'agate', tone=-.4); rng = np.random.default_rng(14)
        for i in range(17):
            r, t = (0, 0) if i == 0 else ((2.7, i * 2 * math.pi / 6) if i < 7 else (5.0, i * 2 * math.pi / 10 + .3)); x, y = r * math.sin(t), -1.0 + r * math.cos(t) * .94; l = (7.6, 6.2, 4.4)[0 if i == 0 else 1 if i < 7 else 2] * rng.uniform(.85, 1.12); o = r * .30
            s.group(f, .1); s.limb((x, y, 8.0, 1.35), (x + o * math.sin(t), y + o * math.cos(t), 8.0 + l * .74, 1.15), 'crystal', tone=.5 * rng.uniform(-1, 1)); s.limb((x + o * math.sin(t), y + o * math.cos(t), 8.0 + l * .74, 1.1), (x + 1.35 * o * math.sin(t), y + 1.35 * o * math.cos(t), 8.0 + l, .25), 'crystal', tone=.9)
        s.marks.append(Drawn(f, (0, 8.6, 6.0), ["Yy..yY", "oO..Oo"], ["Yy", "oO"], ["yY", "Oo"], None, at=(0, 3), rat=(0, 1), lat=(0, 0), tones=dict(Y='#fff6c0', y='#ffd257', o='#ffc03c', O='#e8842a'), shines='YyoO'))
    s.hot = []
    return s, dict(rock=ramp("1e1c2c 2e2c3e 444254 5e5c6e 7e7c8c a4a2ac cccad0"), skin=ramp("2c2434 463a4a 665664 8c7880 b49ea0 d8c6c0 f4ece2"), agate=ramp("3c2a5c 5c4484 866cb0 b098d0 d6c4ea f0e6fa ffffff"), crystal=ramp("341c64 54309c 7c50c8 a67ee4 ccaef6 ecdcff ffffff"), pit=INK), dict(rock=dict(soft=9, gloss=.15), crystal=dict(gloss=1.6, soft=10), agate=dict(gloss=.4))


ROOM = dict(wolf=(66, 54, 42, 33), walrus=(78, 78, 56, 39), ram=(66, 62, 48, 33), hart=(112, 124, 104, 56), mirejaw=(76, 50, 32, 38), mossjaw=(140, 110, 74, 70), toad=(70, 46, 26, 35), grandfather=(76, 78, 56, 38), slagcrab=(66, 50, 34, 33), cococrab=(66, 56, 40, 33), furnacecrab=(96, 86, 62, 48), kingcrab=(96, 86, 62, 48), viper=(54, 46, 32, 27), mosaic=(62, 60, 46, 31), salamander=(62, 48, 32, 31), starpuff=(46, 44, 32, 23), thief=(50, 46, 34, 25), tangle=(44, 44, 32, 22), fenlight=(28, 40, 26, 14), walkingcap=(60, 76, 58, 30), palequeen=(96, 86, 66, 48), giant=(92, 92, 72, 46), emperor=(54, 74, 58, 27), hand=(36, 40, 26, 18), sunplume=(76, 92, 74, 38), flurry=(36, 44, 34, 18), stonefin=(56, 50, 36, 28), nugget=(36, 34, 24, 18), geodeling=(42, 40, 28, 21))
ALL = dict(wolf=wolf, walrus=walrus, ram=ram, hart=hart, mirejaw=mirejaw, mossjaw=mossjaw, toad=toad, grandfather=grandfather, slagcrab=slagcrab, cococrab=cococrab, furnacecrab=furnacecrab, kingcrab=kingcrab, viper=viper, mosaic=mosaic, salamander=salamander, starpuff=starpuff, thief=thief, tangle=tangle, fenlight=fenlight, walkingcap=walkingcap, palequeen=palequeen, giant=giant, emperor=emperor, hand=hand, sunplume=sunplume, flurry=flurry, stonefin=stonefin, nugget=nugget, geodeling=geodeling)


def sides_(make, room, **k): return [shot(make(y, **k), y, room) for y in (0, 90, 270, 180)]


if __name__ == "__main__":
    from PIL import Image
    who = sys.argv[2:] or list(ALL); Z = 6; rows = []; grounds = dict(wolf=(222, 230, 242), walrus=(222, 230, 242), hart=(206, 216, 232), mirejaw=(112, 122, 84), mossjaw=(60, 78, 66), toad=(112, 122, 84), grandfather=(112, 122, 84), slagcrab=(86, 78, 84), cococrab=(226, 206, 150), furnacecrab=(86, 78, 84), kingcrab=(226, 206, 150), viper=(226, 206, 150), mosaic=(186, 172, 148), salamander=(86, 78, 84), starpuff=(58, 62, 92), thief=(226, 206, 150), tangle=(58, 62, 92), fenlight=(70, 82, 66), walkingcap=(58, 62, 92), palequeen=(58, 62, 92), giant=(86, 78, 84), emperor=(186, 172, 148), hand=(186, 172, 148), sunplume=(226, 206, 150), flurry=(206, 216, 232), stonefin=(72, 84, 108), nugget=(96, 92, 96), geodeling=(84, 80, 98))
    for n in who:
        n, *more = n.split(":"); k = {a.split("=")[0]: (lambda v: float(v) if v.lstrip("-").replace(".", "").isdigit() else v)(a.split("=")[1]) for a in more}; room = ROOM.get(n, (60, 60, 46, 30)); W, H, F_, M_ = room; im = Image.new("RGB", (4 * W, H), grounds.get(n, (122, 158, 74))); px = im.load()
        for i, (pic, lit) in enumerate(sides_(ALL[n], room, **k)):
            for (r, c), q in pic.items():
                if 0 <= r + F_ < H and 0 <= c + M_ < W: px[i * W + c + M_, r + F_] = tuple(int(v) for v in q[:3])
        rows.append(im)
    out = Image.new("RGB", (max(r.width for r in rows), sum(r.height for r in rows)), (40, 44, 52)); y = 0
    for r in rows: out.paste(r, (0, y)); y += r.height
    out.resize((out.width * Z, out.height * Z), 0).save(sys.argv[1]); print(out.size)
