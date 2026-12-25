# What is played at the tavern (25 December 2026): the die with the mole on it, the box it is thrown in, and the board for darts. Everything seen as steeply from above as all else, but for the board, which hangs.
#
#   python3 -W ignore tools/mockups/games.py out.png [how large]

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import F, Vox, field, ramp, wood  # noqa: E402,F401
from kit import Sheet, hexc  # noqa: E402
import solid as SO  # noqa: E402

BONE = ramp("#7d6a6c", "#a08a80", "#c4ad98", "#e0ccb0", "#f3e5ca", "#fdf5e2", "#ffffff")
INK = ramp("#2c2036", "#35283f", "#43344d", "#54435e", "#6a5875", "#85738f", "#a596ac")
PINK = ramp("#7c4250", "#a05868", "#c87484", "#ee8f9c", "#f6aab0", "#ffc6c6", "#ffe4e0")
OAK = ramp("#3a2224", "#56342e", "#74493a", "#936248", "#b07d58", "#cb9c70", "#e8c496")
FELT = ramp("#16322e", "#1c4238", "#235342", "#2c654d", "#3a7a5a", "#50916a", "#74ad80")
BRASS = ramp("#5a3a1e", "#825628", "#aa7832", "#d09c40", "#ecbf58", "#fbde8a", "#fff6cc")

SIDE, TALL = 8.4, 0.74          # half of a die's edge; and how much of its height is seen, so that it does not look like a pillar
PIPS = {1: ((0, 0),), 2: ((-1, -1), (1, 1)), 3: ((-1, -1), (0, 0), (1, 1)), 4: ((-1, -1), (1, -1), (-1, 1), (1, 1)), 5: ((-1, -1), (1, -1), (0, 0), (-1, 1), (1, 1)), 6: ((-1, -1), (1, -1), (-1, 0), (1, 0), (-1, 1), (1, 1))}
# the mole, where another die has its one: d its fur, l lighter, p its nose and paws, k its shut eyes, w what shines
MOLE = ["...ddddd...",
        "..dllddddd.",
        ".dlldddddd.",
        ".ddkdddkdd.",
        "ddddpwpdddd",
        "dddpppppddd",
        ".pp.dpd.pp.",
        ".p..ddd..p."]
MOLETONES = dict(d=hexc("#54455f"), l=hexc("#7a6886"), p=hexc("#ee8f9c"), k=hexc("#1f1626"), w=hexc("#ffd8d8"))


def turned(ax, ay, az):
    """A turn about x, then y, then z."""
    c, s = np.cos, np.sin; X = np.array([[1, 0, 0], [0, c(ax), -s(ax)], [0, s(ax), c(ax)]]); Y = np.array([[c(ay), 0, s(ay)], [0, 1, 0], [-s(ay), 0, c(ay)]]); Z = np.array([[c(az), -s(az), 0], [s(az), c(az), 0], [0, 0, 1]]); return Z @ Y @ X


def die(face=5, turn=None, up=0.0, side=SIDE):
    """A die: at rest with `face` on top (1 is the mole; there is another where six would be), its spots set by hand; or somewhere on its way, `turn` its turn and `up` how high it is."""
    R = np.eye(3) if turn is None else turn; lift = (np.abs(R[2]).sum() * side if turn is not None else side) * TALL + up; at = np.array([0.0, -side * 0.8, lift])
    def local(x, y, z): p = np.stack([x - at[0], (y - at[1]) / 0.80, (z - at[2]) / TALL]); return R.T @ p.reshape(3, -1)
    def f(x, y, z):
        p = local(np.asarray(x, F), np.asarray(y, F), np.asarray(z, F)); q = np.abs(p) - (side - 2.4); return ((np.linalg.norm(np.maximum(q, 0), axis=0) + np.minimum(q.max(0), 0)) - 2.4).reshape(np.shape(x)) * TALL
    def dress(x, y, z, n):
        if turn is None: return np.zeros(len(x), F)
        p = local(x, y, z); k = np.abs(p).argmax(0); s = np.sign(p[k, np.arange(len(k))]); u = p[(k + 1) % 3, np.arange(len(k))] / side; v = p[(k + 2) % 3, np.arange(len(k))] / side; what = np.where(s > 0, k + 1, 6 - k); which = np.zeros(len(x), int)
        for face_ in (2, 3, 4, 5):
            for a, b in PIPS[face_]: which[(what == face_) & (np.hypot(u - a * 0.52, v - b * 0.52) < 0.24)] = 1
        for face_ in (1, 6): m = what == face_; which[m & (np.hypot(u, (v + 0.12) * 1.25) < 0.60)] = 1; which[m & (np.hypot(u, (v - 0.34) * 1.5) < 0.34)] = 2
        return np.zeros(len(x), F), which
    w = 34; s = SO.seen(f, w, 26, 8, int(2 * side + 14 + up), (BONE, INK, PINK), dress, cast=False)
    if turn is None: spots(s, face, side)
    s.cast = None; s.glow = None; return s


def spots(s, face, side):
    """The spots of a die at rest, by hand: three pixels by two on its top; its south side shows one that does not lie opposite."""
    top = -int(round(2 * side * TALL + side * 0.8)); front = {1: 4, 2: 3, 3: 5, 4: 2, 5: 4}[face]
    if face == 1:
        for j, r in enumerate(MOLE):
            for i, ch in enumerate(r):
                if ch != ".": s.put(i - 5, top - 3 + j, MOLETONES[ch])
    else:
        for a, b in PIPS[face]:
            x, y = a * 5 - 1, top + 1 + b * 4
            for i in range(3): s.put(x + i, y - 1, INK[0]); s.put(x + i, y, INK[2])
    for a, b in PIPS[front]:
        x, y = a * 5 - 1, -int(round(side * TALL)) + b * 3
        for i in range(3): s.put(x + i, y, INK[1])


def rolls(n=12):
    """A die on its way, `n` pictures: over and over, from west to east."""
    return [die(turn=turned(0.5 + 0.35 * np.sin(k * 1.3), k * 2 * np.pi / n * 1.5 + 0.35, 0.3 * k), up=0) for k in range(n)]


# ---- small dice: what was thrown this turn, laid in a row ----

SMALL = ["..bbbbb..", ".bwwwwwb.", "bwwwwwwwb", "bwwwwwwwb", "bwwwwwwwb", "bwwwwwwwb", "cbbbbbbbc", "csssssssc", "csssssssc", "dcssssscd", ".ddddddd."]
SMALLPIPS = {2: ((2, 2), (6, 5)), 3: ((2, 2), (4, 3), (6, 5)), 4: ((2, 2), (6, 2), (2, 5), (6, 5)), 5: ((2, 2), (6, 2), (4, 3), (2, 5), (6, 5))}


def small(face):
    s = Sheet(9, 11, 4, 10); tones = dict(b=BONE[4], w=BONE[5], c=BONE[3], s=BONE[2], d=BONE[1])
    for j, r in enumerate(SMALL):
        for i, ch in enumerate(r):
            if ch != ".": s.put(i - 4, j - 10, tones[ch])
    for x, y in SMALLPIPS[face]: s.put(x - 4, y - 10, INK[0])
    s.cast = s.glow = None; return s


# ---- the box ----

WIDE, DEEP_, PLATE, FLOOR = 150, 82, 36, 1      # how broad and deep it is; how deep the plate with the pegs in it; how high the felt lies
PEGX = [31 + 5 * i + 3 * (i // 5) for i in range(20)]
PEGY = (14, 30)                                 # the holes, counted from the box's upper left corner, the plate's top being TOPS over its foot
TOPS, RIM = 5, 7


def box():
    """The box: a rim of oak with brass at its corners, a plate with twenty holes to each of the two, and felt to throw on."""
    v = Vox(WIDE, DEEP_, 14, front=1); W, D = WIDE / 2, DEEP_
    v.add(v.box(-W, W, -D, 0, 0, FLOOR), OAK, tone=-1.0); v.add(v.box(-W + 6, W - 6, -D + PLATE + 6, -6, 0, FLOOR + 0.6), FELT, tone=-0.1, tex=lambda x, y, z, top: 1.15 * np.exp(-((x + 10) / 52) ** 2 - ((y + 24) / 19) ** 2) - 0.25)
    v.add(v.box(-W + 6, W - 6, -D + 6, -D + PLATE + 6, 0, TOPS), OAK, tone=0.0, tex=lambda x, y, z, top: 0.55 * wood("x", 9, 6, long=60)(x, y, z, top))
    for y in PEGY: v.add(v.box(-W + 8, -W + 27, y - D - 8 + TOPS, y - D + 6 + TOPS, TOPS - 1, TOPS + 1), OAK, tone=0.9); v.cut(v.box(-W + 9, -W + 26, y - D - 7 + TOPS, y - D + 5 + TOPS, 2, 99)); v.add(v.box(-W + 9, -W + 26, y - D - 7 + TOPS, y - D + 5 + TOPS, 1, 2), OAK, tone=-2.2)          # a frame for each of the two heads
    for i, x in enumerate(PEGX):
        for y in PEGY: X, Y = x - W + 0.5, y - D + TOPS + 0.5; v.add((np.hypot(v.X - X, v.Y - Y) < 2.3) & (v.Z > TOPS - 1) & (v.Z < TOPS), BRASS if i == 19 else OAK, tone=0.4 if i == 19 else -1.0); v.cut((np.hypot(v.X - X, v.Y - Y) < 1.5) & (v.Z > 1) & (v.Z < TOPS + 1)); v.add((np.hypot(v.X - X, v.Y - Y) < 1.5) & (v.Z > 1) & (v.Z < 2.4), OAK, tone=-2.6)
    rim = v.box(-W, W, -D, 0, 0, RIM) & ~v.box(-W + 6, W - 6, -D + 6, -6, 0, 99); v.add(rim, OAK, tone=0.5, tex=lambda x, y, z, top: 0.45 * wood("x", 90, 6, long=48)(x, y, z, top) * (np.abs(y + D / 2) > D / 2 - 6) + 0.45 * wood("y", 90, 6, long=48)(x, y, z, top) * (np.abs(y + D / 2) <= D / 2 - 6))
    v.add(v.box(-W + 6, W - 6, -D + PLATE + 5, -D + PLATE + 8, 0, TOPS + 1), OAK, tone=0.7)
    for sx in (-1, 1):
        for y0, y1 in ((-D, -D + 9), (-9, 0)): v.add(v.box(min(sx * W, sx * (W - 9)), max(sx * W, sx * (W - 9)), y0, y1, RIM - 1, RIM + 0.6) & rim_like(v, W, D), BRASS, tone=0.4)
    s = v.sheet(cast=False); s.cast = s.glow = None; return s


def rim_like(v, W, D): return v.box(-W, W, -D, 0, 0, 99) & ~v.box(-W + 6, W - 6, -D + 6, -6, 0, 99)


PEG = ["..ll..", ".lmmd.", ".lmmd.", "..md..", "..md..", "..dd.."]
PEGS = dict(yours=("#8ff0dc", "#2fae9e", "#176a68"), theirs=("#ffd08a", "#ee8a34", "#a04a1c"), risked=("#fffdf0", "#e8dcc0", "#a8987c"))


def peg(kind):
    s = Sheet(6, 6, 3, 5); l, m, d = (hexc(c) for c in PEGS[kind])
    for j, r in enumerate(PEG):
        for i, ch in enumerate(r):
            if ch != ".": s.put(i - 3, j - 5, dict(l=l, m=m, d=d)[ch])
    s.cast = s.glow = None; return s


def lay(im, s, x, y):
    for j, i in np.argwhere(s.on):
        Y, X = int(y) + j - s.oy, int(x) + i - s.ox
        if 0 <= Y < im.shape[0] and 0 <= X < im.shape[1]: im[Y, X] = np.clip(s.rgb[j, i] * (255 if s.rgb.max() <= 1.5 else 1), 0, 255)


def show(path, Z=6):
    from PIL import Image
    im = np.full((250, 250, 3), (58, 40, 44), np.uint8); b = box(); x0, y0 = 50, 14; lay(im, b, x0 + WIDE // 2, y0 + DEEP_ + RIM)
    top = y0 + RIM
    for row, (n, risk) in enumerate(((11, 6), (14, 0))):
        for i in range(n + risk): lay(im, peg("risked" if i >= n else ("yours", "theirs")[row]), x0 + PEGX[i] + 1, top + PEGY[row] + 1)
    for k, f in enumerate((2, 4)): lay(im, small(f), x0 + 16 + 11 * k, top + 68)
    lay(im, die(5), x0 + 84, top + 70)
    things = [die(k) for k in (1, 2, 3, 4, 5)] + rolls(12)
    for n, s in enumerate(things): lay(im, s, 22 + n % 9 * 26, 160 + n // 9 * 40)
    Image.fromarray(im).resize((im.shape[1] * Z, im.shape[0] * Z), 0).save(path)


if __name__ == "__main__": show(sys.argv[1], int(sys.argv[2]) if len(sys.argv) > 2 else 6)
