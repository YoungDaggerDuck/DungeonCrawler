# The overgrown temple of Mossdeep, third round (22 December 2026). The owner: "I like it a lot.. But a lot of the foliage and addons deviate too much from our
# standard tile-structure and trees". So this one is set aside, and the simple temple (glade.py) goes on from it with the two lamp keepers; it is kept because they liked it.
#
# Its story, told by what stands in it: people once lived under something old and gentle that slept here as a mossy hill. They grew afraid, carved her a face
# of stone and a cuff for each wrist, and bound her with them. The first face, the one hers was copied from, is still at the back of the hall between two who
# keep the lamps; the ring in the floor is the lock. Then nobody came for a thousand years. A tree sat down on a stone head in the corner and has been walking
# over the floor since; a face in the rock weeps into one pool, and out of the other a hand of stone reaches up with the temple's sign in its palm.
#
# What grows is written as a map, PLANTS, a letter to a tile, as the game would lay it.
#
#   tools/check.sh --plain StageShots && python3 -I tools/mockups/temple_overgrown.py [out folder]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import flora as F  # noqa: E402
import idols as I  # noqa: E402
from bosses import AMBER, ASLEEP, BOUND, GLOW, Pose, ease, mix  # noqa: E402,F401
from stagecraft import *  # noqa: E402,F403
from stagecraft import Set  # noqa: E402

CX, CY, R = 18.0, 20.0, 74              # the ring: its middle in tiles, and how far out its signs lie, in pixels
SIGNS = 28

ROWS = ["HFFFFFFFFFFFFFFFFFH...",
        "F.....................",
        "F.....................",
        "H.....................",
        "F....................L",
        "H....................H",
        "F....................F",
        "F....................H",
        "F....................L",
        "F.....................",
        "F....................L",
        "H....................H",
        "L....................F",
        ".....................F",
        "L....................H",
        "H....................L",
        "FHL................LHF",
        ".FFFFHL........LHFFF.."]
X0, Y0 = 7, 9

# f fern, F a great one, d one of the shade; e plants of great leaves, E of the shade; b broad leaves; B W V G bushes in pink, white, violet and not in flower; m a family of
# glowcaps, M a great one with its young, n three small; a amber caps, r rose ones; l lamp bells, t the same in teal; c C clover, u U cushions of moss;
# i young ferns in coils; w reeds, p lily pads; s sprouts between the flags
PLANTS = """
....................................
....................................
....................................
....................................
................d..G.f..............
..............f.....................
.....d...............f........n.....
.......n......l.......b.............
....McB.....eG.........B......V.F...
...............................M....
........e.Md....................c...
.........b.i..................u.....
...e.n..m.cB...................e.U..
....c...............................
....................................
..f..u.........................nf...
....m..........s...........u.u......
....................s...............
...V..c......s........s......i...b..
.....b...p.....................mG...
..E.a.....p.............p..w........
........w.....................U.f...
..........uc..s..........a.b........
...F.....l............s........e....
....Bn...bm.....s....s...c.F.c......
......i.E................iV...r.....
...............................B....
.............................F......
............f..........Bf...d.M.....
.............m........l...ca.u......
........................e...........
.............c..U.....u.............
..............B......n.d............
....................................""".strip("\n").split("\n")

TEAL_, WARM_, ROSE_, DAY_ = (0.42, 1.02, 0.92), (1.18, 0.82, 0.50), (1.05, 0.62, 0.95), (1.0, 1.0, 0.80)


def sign(k, u, v):
    """The cut signs of the ring, four of them, over and over: a leaf, a sun, a hand's mark, a root forking. No letter of any script."""
    d = np.hypot(u, v)
    leaf = (abs(u) / 3.1) ** 1.3 + (abs(v) / 5.0) ** 1.6
    return [0.62 < leaf < 1.15 or abs(u) < 0.6 and abs(v) < 4,
            2.9 < d < 4.4 or d < 1.4,
            abs(u) < 0.8 and -1.5 < v < 4.6 or (abs(abs(u) - 2.6) < 0.8 and 0 < v < 3.8) or (d < 3.2 and -2.8 < v < -1.0),
            abs(u) < 0.8 and v < 0.5 or (abs(abs(u) - v * 0.8) < 0.9 and 0 <= v < 4.6)][k % 4]


def ring(img):
    """The lock, cut into the floor: a band of pale stone, signs between two lines. Gives where each sign is, and its lines."""
    where, lines = [[] for _ in range(SIGNS)], []
    for y in range(-R - 12, R + 13):
        for x in range(-R - 12, R + 13):
            d = np.hypot(x + 0.5, y + 0.5)
            if not R - 11 < d < R + 11: continue
            X, Y = int(CX * TILE) + x, int(CY * TILE) + y
            a = (np.arctan2(y + 0.5, x + 0.5) / (2 * np.pi) + 1) % 1
            k = int(a * SIGNS) % SIGNS
            u, v = (a * SIGNS - k - 0.5) * 2 * np.pi * R / SIGNS, d - R
            worn = noise(X, Y, 12, 60) > 0.74
            seam = abs(u) > np.pi * R / SIGNS - 0.6
            t = 3.4 + (0.6 if h(k, 5, 61) > 0.6 else 0) - (0.5 if x + y > 0 else 0)
            if d < R - 9.6 or d > R + 9.6: t = 1
            elif seam: t = 2
            elif d < R - 8.4 or d > R + 8.4: t = 4.4 if x + y < 0 else 3
            c = JADE[int(round(t))] * np.array([0.92, 0.92, 0.94])
            line = abs(abs(v) - 6.6) < 0.7
            if line and not worn: c = JADE[1] * 0.8; lines.append((Y, X))
            if sign(k, u, v): c = JADE[0] * 1.1; where[k].append((Y, X))
            elif sign(k, u - 1, v - 1): c = JADE[5] * 0.92
            if worn and not sign(k, u, v):                                      # moss has taken it: light in its middle, its rim dark
                n = noise(X, Y, 12, 60)
                if n > 0.785: c = F.LEAFY[int(np.clip(round(1.0 + (n - 0.785) * 26 + (noise(X, Y, 3, 62) - 0.5) * 2.4), 1, 5))] * 0.94
            img[Y, X] = c
    return [tuple(np.array(w).T) for w in where], tuple(np.array(lines).T)


def grown(fn, *a, size=(76, 72), at=(38, 58), **k):
    """One plant as a sheet of its own, and what of it shines."""
    c = F.Canvas(*size, *at)
    fn(c, 0, 0, *a, **k)
    return c.done()


def family(c, x, y, kind, seed, big):
    """A great cap and the young ones round its foot."""
    for (dx, dy, r, tall) in ((-1.15, -0.35, 0.44, 0.5), (1.12, -0.28, 0.52, 0.62), (0, 0, 1.0, 1.35), (-0.78, 0.34, 0.34, 0.34), (0.72, 0.38, 0.28, 0.28)): F.mushroom(c, x + dx * big, y + dy * big, r * big, tall * big, kind, 0.06 * np.sign(dx), seed)


def plant(letter, k):
    """What a letter of the map is: (sheet, glow), and its light if it has one: (its name, how far it reaches, colour, strength)."""
    G = grown
    v = h(k, 3, 91)
    kind = {"f": lambda: G(F.fern, 0.92 + 0.16 * v, F.FROND, k, 7), "F": lambda: G(F.fern, 1.22 + 0.12 * v, F.FROND, k, 7), "d": lambda: G(F.fern, 1.05, F.DEEP, k, 7),
            "e": lambda: G(F.elephant, 0.92 + 0.12 * v, F.LEAFY, k, 7 if v > 0.4 else 6), "E": lambda: G(F.elephant, 0.90, F.DEEP, k, 7), "b": lambda: G(F.broadleaf, 1.10, F.LEAFY if v > 0.4 else F.DEEP, k),
            "B": lambda: G(F.bush, 24, 17, F.LEAFY, k, F.PINK, 7), "W": lambda: G(F.bush, 24, 17, F.DEEP, k, F.WHITE, 7), "V": lambda: G(F.bush, 26, 19, F.LEAFY, k, F.VIOLET, 8), "G": lambda: G(F.bush, 25, 18, F.LEAFY if v > 0.5 else F.DEEP, k),
            "m": lambda: G(F.shrooms, "teal", k, 4, 6.4), "M": lambda: G(family, "teal", k, 9.5), "n": lambda: G(F.shrooms, "teal", k, 3, 4.2), "a": lambda: G(F.shrooms, "amber", k, 4, 6.0), "r": lambda: G(F.shrooms, "rose", k, 4, 6.0),
            "l": lambda: G(F.bells, 1.0, "amber", k), "t": lambda: G(F.bells, 1.0, "teal", k), "c": lambda: G(F.clover, 22, 11, F.LEAFY, k, 16, F.WHITE), "C": lambda: G(F.clover, 20, 10, F.DEEP, k, 14, F.VIOLET),
            "u": lambda: G(F.cushion, 17, 8, F.LEAFY, k, F.WHITE), "U": lambda: G(F.cushion, 18, 8, F.LEAFY, k, F.PINK), "i": lambda: G(F.fiddle, 0.95, F.FROND, k, 4), "w": lambda: G(F.reeds, 1.0, F.LEAFY, k, 7), "p": lambda: G(F.pads, k, 3 + int(v * 2), F.LEAFY, F.PINK if v > 0.45 else F.WHITE),
            "s": lambda: G(F.sprout)}[letter]
    light = {"m": ("caps", 4.4, TEAL_, 0.50), "M": ("caps", 5.4, TEAL_, 0.68), "n": ("caps", 3.4, TEAL_, 0.36), "a": ("bells", 4.0, WARM_, 0.42), "r": ("caps", 4.0, ROSE_, 0.42), "l": ("bells", 4.8, WARM_, 0.55), "t": ("caps", 4.4, TEAL_, 0.45)}.get(letter)
    return kind(), light


def hall_roots(p):
    """The roots of the tree on the head, over the floor of the hall: one source, and every one of them on its way somewhere. Then those that lie over a wall."""
    c = F.Canvas(p.W, p.H, 0, 0)
    for k, (pts, kids) in enumerate((
            ([(410, 212, 14), (388, 234, 12.5), (362, 240, 10.5), (346, 258, 8), (338, 280, 5), (326, 296, 2.4), (322, 306, 1.2)], 4),            # to the ring, and into it
            ([(438, 212, 13), (449, 238, 10), (443, 262, 7), (448, 284, 4), (442, 300, 1.4)], 2),                                          # down beside the wall
            ([(396, 208, 8), (368, 216, 6.4), (346, 212, 4.6), (324, 220, 2.8), (306, 218, 1.2)], 3))):                                     # before the lamp keeper, to the altar's step
        F.root(c, pts, seed=k * 3 + 2, kids=kids, dress=0.45)
    p.decal(c.done()[0])
    c = F.Canvas(p.W, p.H, 0, 0)
    F.root(c, [(448, 206, 12), (474, 220, 10.5), (498, 216, 9), (520, 232, 7), (546, 230, 4.6), (560, 244, 1.6)], seed=5, kids=4, dress=0.5)
    p.decal(c.done()[0])
    c = F.Canvas(p.W, p.H, 0, 0)                                          # out of the rock at the left, over the wall and down to the basin's edge
    F.root(c, [(14, 342, 10), (46, 352, 11), (80, 364, 10), (108, 356, 9), (134, 366, 6.6), (158, 360, 4), (178, 366, 1.6)], seed=9, kids=4, dress=0.5)
    s = c.done()[0]
    p.put(s, 0, 0, line=23.2 * TILE, shadow=False)
    p.kept[-1] = p.kept[-1][:6] + (None,)
    for d in (1, 2, 3): p.sc.img[I.shifted(s.on, d, d) & ~s.on] *= 0.84


def basin(p, x0, y0, x1, y1, seed=0):
    """
    A pool of the hall, in tiles: a coping of the temple's stone round it, broken here and there and mossed; the far bank going down under the water, as the game's own
    ponds do; and water with a little light of its own, clearest at its edge.
    """
    img = p.sc.img
    X0, Y0_, X1, Y1 = x0 * TILE, y0 * TILE, x1 * TILE, y1 * TILE
    for y in range(Y0_ - 6, Y1 + 8):
        for x in range(X0 - 7, X1 + 7):
            inx, iny = X0 <= x < X1, Y0_ <= y < Y1
            if inx and iny:
                d = min(x - X0, X1 - 1 - x, Y1 - 1 - y, y - Y0_ - 6)
                if y < Y0_ + 6:                                            # the far bank, in its own shade
                    t = 2.2 - (y - Y0_) * 0.30 - (((x + seed * 5) % 13) == 0) * 0.8 - (y == Y0_) * 1.2
                    c = JADE[int(np.clip(round(t), 0, 6))] * 0.9
                else:
                    n = float(field(np.array([x]), np.array([y * 1.6]), 7, seed + 71)[0])
                    t = 1.5 + n * 1.3 + (1.4 if d < 2 else 0.6 if d < 5 else 0) - (0.9 if y < Y0_ + 10 else 0)
                    c = I.WATER[int(np.clip(round(t), 0, 4))]
                    p.water[y, x] = True
            else:
                side = "n" if y < Y0_ else "s" if y >= Y1 else "w" if x < X0 else "e"
                along = x - X0 + 40 if side in "ns" else y - Y0_ + 40
                n = (along + seed * 7) // 13
                u = (along + seed * 7) % 13
                gone = h(int(n), seed, "nswe".index(side) + 73) > 0.86
                if gone: continue
                t = 4.3 + (h(int(n), seed, "nswe".index(side) + 76) - 0.5) * 1.3
                if u == 0: t = 1.6
                elif u == 1: t += 0.7
                edge_out = y == Y0_ - 6 or x == X0 - 7
                edge_in = (side == "n" and y == Y0_ - 1) or (side == "w" and x == X0 - 1) or (side == "e" and x == X1) or (side == "s" and y == Y1)
                if edge_out: t = 5.6
                if side == "s" and y >= Y1 + 5: t = 2.2 - (y == Y1 + 7) * 1.0
                if side == "e" and x == X1 + 6: t = 2.0
                if edge_in: t = 5.4 if side in "se" else 2.6
                c = JADE[int(np.clip(round(t), 0, 6))]
                if noise(x, y, 9, seed + 77) > 0.74: c = MOSS[1 + int(h(x // 2, y // 2, 78) * 2.4)] * 0.86
            img[y, x] = c


def tufts(p, n=150):
    """Small grass here and there on the bare earth outside: two or three blades, flat in the ground, in drifts."""
    img = p.sc.img
    for k in range(n * 4):
        x, y = int(h(k, 1, 93) * p.W), int(h(k, 2, 93) * p.H)
        tx, ty = x // TILE, y // TILE
        if not (3 < y < p.H - 3 and 4 < x < p.W - 5) or (tx, ty) in p.solid or X0 <= tx <= X0 + 21 and Y0 <= ty <= Y0 + 17: continue
        if noise(x, y, 40, 94) < 0.46: continue
        for (dx, high, lean) in ((-2, 2, -1), (0, 4, 0), (2, 3, 1))[: 2 + k % 2]:
            for q in range(high):
                img[y - q, x + dx + (lean if q == high - 1 else 0)] = F.LEAFY[2 + min(2, q)] * 0.96


def flies(im, t=0.0, n=16, strength=1.0):
    """Fireflies: sparks that wander, each brightening and fading at a pace of its own."""
    for k in range(n):
        x = (h(k, 1, 95) * 0.9 + 0.05) * im.shape[1] + np.sin(t * (0.3 + 0.3 * h(k, 3, 95)) + k) * 16
        y = (h(k, 2, 95) * 0.8 + 0.1) * im.shape[0] + np.sin(t * (0.4 + 0.3 * h(k, 4, 95)) + k * 2) * 12
        a = max(0.0, np.sin(t * (0.9 + 0.5 * h(k, 5, 95)) + k * 1.7)) * strength
        X, Y = int(x), int(y)
        if a < 0.12 or not (4 < X < im.shape[1] - 5 and 4 < Y < im.shape[0] - 5) or im[Y - 3:Y + 4, X - 3:X + 4].mean() < 9: continue
        for dy in range(-3, 4):
            for dx in range(-3, 4): im[Y + dy, X + dx] += np.array((210, 190, 70), np.float32) * a * max(0, 1 - np.hypot(dx, dy) / 3.6) * 0.34
        im[Y, X] = np.array((255, 250, 180)) * a + im[Y, X] * (1 - a)


def rippled(p, t=0.0):
    """What moves on the water: rings going out from where the spring falls, and glints that drift. For Set.frame's `paint`."""
    def paint(img, glow):
        W = p.water
        d = np.hypot((p.xx - 168) / 1.0, (p.yy - 300) / 0.62)
        for k in range(3):
            r = ((t * 13 + k * 11) % 33)
            m = W & (np.abs(d - r - 4) < 0.7) & (p.xx < 240)
            img[m] = img[m] * (0.35 + r / 60) + np.array(I.WATER[4], np.float32) * (0.65 - r / 60)
        n = field(p.xx + 40 + t * 5, p.yy * 2.2 + 90, 6, 81)
        g = W & (np.abs(n - 0.52) < 0.022)
        img[g] = img[g] * 0.45 + np.array(I.WATER[4], np.float32) * 0.55
        n = field(p.xx + 340 - t * 4, p.yy * 2.4 + 190, 4.4, 82)
        g = W & (n > 0.90)
        img[g] = img[g] * 0.4 + np.array(I.WATER[5], np.float32) * 0.6
    return paint


def temple(plants=True, roots=True):
    p = Set("temple-overgrown")
    img = p.sc.img
    floor = {}
    for x in range(X0 + 1, X0 + 21):
        for y in range(Y0 + 1, Y0 + 17):
            if p.map[y][x] == "~": continue
            d = max(abs(x + 0.5 - CX) / 10.5, abs(y + 0.5 - 18) / 9)
            floor[x, y] = 1.0 if d < 0.72 else 0.93 if d < 0.9 else 0.80
    for x in range(X0 + 7, X0 + 15):
        for y in range(Y0 + 17, Y0 + 22): floor[x, y] = 0.86 - (y - Y0 - 17) * 0.17
    for t in [(6, 14), (5, 14), (6, 15), (28, 16), (29, 16), (28, 17), (30, 17), (28, 10), (28, 11), (29, 11)]: floor[t] = 0.6
    fine = {(13, 14), (22, 14), (13, 25), (22, 25), (17, 26), (18, 26), (17, 27), (18, 27)}
    flags(img, floor, JADE, seed=5, worn=0.24, moss=0.20, fine=fine, dark=0.80)
    p.water = np.zeros((p.H, p.W), bool)
    basin(p, 9, 18, 12, 21, 1); basin(p, 24, 18, 27, 21, 2)
    p.signs, p.lines = ring(img)
    medallion(img, CX, CY, 30, JADE, seed=8)
    tufts(p)
    p.ruin(Ruin({(X0 + x, Y0 + y): {"F": 16, "H": 11, "L": 5}[c] for y, row in enumerate(ROWS) for x, c in enumerate(row) if c in "FHL"}, stone=JADE, seed=31, moss=0.36))
    if roots: hall_roots(p)
    # those who are here
    p.put(I.altar()[0], CX, 13.0, on=(CX, 15.4))
    p.put(I.dish()[0], CX, 14.9, glow=I.dish()[1], lamp="bowls"); p.lamp("bowls", CX, 14.6, 3.6, TEAL_, 0.40)
    for k, x in enumerate((13.0, 23.0)):
        s, g = I.keeper(1.0, 0.0, k)
        p.put(flipped(s) if k else s, x, 13.0, glow=flipped(g) if k else g, lamp="bowls", on=(x, 14.6))
        p.lamp("bowls", x, 13.3, 6.4, TEAL_, 0.66, 15)
    s, g = I.rooted()
    p.put(s, 26.5, 13.5, glow=g, lamp="caps", on=(25.4, 14.4))
    s, g = I.hand()
    p.put(s, 25.5, 20.3, glow=g, lamp="bowls", on=(23.4, 20.6)); p.lamp("bowls", 25.5, 19.6, 5.0, TEAL_, 0.55, 34)
    p.falls = len(p.kept)
    s, g = I.weeping()
    p.put(s, 10.5, 18.0, glow=g, lamp="caps", on=(12.6, 19.6)); p.lamp("caps", 10.4, 17.0, 3.6, TEAL_, 0.36)
    s, g = I.lone_tree(0, 1)
    p.put(s, 9.9, 8.3, glow=g, lamp="caps")
    s, g = I.sleeper()
    p.put(s, 9.7, 30.6, glow=g, lamp="caps", on=(10, 31.0)); p.lamp("caps", 9.7, 30.4, 4.4, TEAL_, 0.36)
    for k, (x, y) in enumerate([(14.5, 26.98), (21.5, 26.98)]):
        s, g = I.torchtoad(0.0, k)
        p.put(s, x, y, glow=g, lamp="fires")
        p.lamp("fires", x, y - 0.3, 6.6, WARM_, 0.95, 40)
    for k, (x, y) in enumerate([(15.5, 30.0), (20.5, 30.0)]):
        s, g = I.toadling(1.0, 0, k)
        p.put(s, x, y, glow=g, lamp="bowls")
    for k, (x, y, state) in enumerate([(12.5, 25, 0), (23.5, 25, 1)]):
        s = pillar(JADE, 40 if not state else 22 if state == 1 else 12, bool(state), 0.24, k + 5, carved_=state < 2)
        p.put(s, x, y)
        p.solid.add((int(x), int(y) - 1))
    p.put(jar(0, 1, 0.2), 11.6, 23.9); p.put(jar(1, 2, 0.2), 10.8, 24.3)
    # ivy over the walls, and hanging down their faces
    for k, (x0, x1, y, long, bloom) in enumerate(((8.1, 12.0, 9.05, 13, F.PINK), (13.4, 14.6, 9.05, 11, None), (21.6, 24.2, 9.05, 13, F.WHITE), (7.9, 11.4, 26.05, 11, None), (24.2, 27.2, 26.05, 12, F.PINK))):
        c = F.Canvas(p.W, 60, 0, 30)
        F.curtain(c, x0 * TILE, x1 * TILE, 0, long, F.LEAFY, k + 3, bloom, every=4.4)
        p.put(c.done()[0], 0, y, line=int((y + 1) * TILE) + 1, shadow=False, on=((x0 + x1) / 2, y + 1.4))
    for k, (x, y, long) in enumerate(((12.5, 22.05, 18), (23.5, 23.15, 13))):
        c = F.Canvas(40, 60, 20, 20)
        F.curtain(c, -6, 6, 0, long, F.LEAFY, k + 13, F.PINK if k == 1 else None, every=4.0, cover=5)
        p.put(c.done()[0], x, y - 0.35, line=25 * TILE + 2, shadow=False, on=(x, 25))
    if plants:
        for y, row in enumerate(PLANTS):
            for x, ch in enumerate(row):
                if ch == ".": continue
                k = y * 36 + x
                (s, g), light = plant(ch, k)
                px, py = x + 0.5 + (h(k, 1, 92) - 0.5) * 0.24, y + (0.86 if ch != "p" else 0.36) + (h(k, 2, 92) - 0.5) * 0.12
                p.put(s, px, py, glow=g, lamp=light[0] if light else "caps", shadow=ch not in "pscC")
                if light: p.lamp(light[0], px, py, *light[1:], 5 if ch in "Mml" else 0)
    p.lamp("day", CX, CY - 0.6, 13.5, DAY_, 0.74, see=False)
    p.lamp("day", 26.0, 8.5, 9.0, DAY_, 0.52, see=False)
    p.lamp("day", 9.0, 9.0, 8.0, DAY_, 0.34, see=False)
    p.lamp("day", 17.5, 29.0, 8.0, DAY_, 0.26, see=False)
    return p


def shine(p, levels, base=0.0):
    """Lights the ring: `levels` is how bright each of its signs is, `base` its two lines. For Set.frame's `paint`."""
    def paint(img, glow):
        for k, where in enumerate(p.signs):
            a = float(levels[k])
            if a <= 0.02: continue
            lo, hi = (GLOW[0], GLOW[2]) if a < 0.5 else (GLOW[2], GLOW[4])
            q = a * 2 if a < 0.5 else a * 2 - 1
            img[where] = lo * (1 - q) + hi * q
            glow[where] = True
        if base > 0.02:
            img[p.lines] = GLOW[0] * (1 - base) + GLOW[3] * base
            glow[p.lines] = True
    return paint


def daylight(p, img, x, y, wide=60, strength=0.2, t=0.0):
    """Daylight through a hole far above, with motes in it, falling to (x, y) in tiles."""
    X, Y = int(x * TILE), int(y * TILE)
    for yy in range(0, min(p.H, Y + 18)):
        lean = (Y - yy) * 0.34
        cx, half = X + lean, wide / 2 * (0.72 + 0.28 * yy / Y)
        xs = np.arange(max(0, int(cx - half - 6)), min(p.W, int(cx + half + 6)))
        if not len(xs): continue
        e = np.clip((half - np.abs(xs - cx)) / 9, 0, 1)
        stripe = 0.74 + 0.26 * np.sin((xs - cx) * 0.36 + np.sin(t * 0.5) * 0.6)
        fade = min(1, (Y + 18 - yy) / 30) * (0.55 + 0.45 * yy / Y)
        img[yy, xs] += ((e * stripe * fade * strength)[:, None] * np.array([214, 255, 168])).astype(np.float32)
    for k in range(int(wide * 0.6)):
        yy = int((h(k, 1, 97) * Y + t * (3 + 5 * h(k, 3, 97))) % Y)
        xx = int(X + (Y - yy) * 0.34 + (h(k, 2, 97) - 0.5) * wide * 0.8 + np.sin(t + k) * 2)
        if 0 <= xx < p.W: img[yy, xx] = img[yy, xx] * 0.3 + np.array([236, 255, 190]) * min(1, strength * 4) * 0.7


if __name__ == "__main__":
    from bosses import toad
    from look_player import LOOKS, figure
    os.chdir(REPO)
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "places")
    os.makedirs(out, exist_ok=True)
    stage = temple().ready()
    s, g = toad(Pose(**ASLEEP))
    X, Y = int(CX * TILE), int((CY + 0.9) * TILE)
    who = (432, figure(LOOKS[1], "back", None, None), 288, 416, (288, 419), None)

    def air(im): daylight(stage, im, CX, CY + 0.6, 84, 0.26); flies(im, 2.0)

    im = stage.frame([(Y, s, X, Y, (X, Y + 3), g), who], lights=[(288, 412, 4.6, WARM_, 0.3)], ambient=(0.24, 0.25, 0.33), paint=rippled(stage), over=air)
    image(np.clip(im, 0, 255), 3).save(os.path.join(out, "temple-overgrown.png"))
