#!/usr/bin/env python3
"""
The slime that ate a chest (milestone 29; the owner chose it of picture 120, 29 December 2026), taken apart for the game: its body as it breathes, swells and lands, with nothing in it; what hangs in it, a picture each, already seen through its jelly; the light on its skin, which lies over all that; and its face. The game lays them together
(Scene.Gulps.cs), so that what it has spat out is gone from it, and what is left sways as it is struck.

    python3 -W ignore tools/mockups/gulp.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402

from beds import GOLD, Thing, pad, rod  # noqa: E402
from chests import BRASS  # noqa: E402
from kit import Sheet  # noqa: E402
from newplaces import BARK, BLADE, BONE, JELLY  # noqa: E402
from smallplaces import TIMBER  # noqa: E402

Y0, WIDE, HIGH = -22.0, 38.0, 37.0
SIZE = dict(w=92, back=46, front=8, high=50)
# How broad and how high it is: six of a breath; low, as it lands or has just spat; lower still; and swollen, twice.
SHAPES = [(1.0 + 0.030 * np.sin(2 * np.pi * k / 6), 1.0 - 0.045 * np.sin(2 * np.pi * k / 6)) for k in range(6)] + [(1.10, 0.80), (1.17, 0.66), (0.95, 1.12), (0.91, 1.24)]

def body(k, m=1.0):
    """Its body in one of its shapes: jelly dark within and lighter toward its skin, its edge in its own colour, and the light that comes through it low on the right."""
    wide, tall = SHAPES[k]; w_, h_, y0 = WIDE * wide * m, HIGH * tall * m, Y0 * m; j = Thing(); skirt = lambda x, y, z: pad(x, y, z, (0, y0, 0), (w_ + 3.4 + 0.9 * np.sin(np.arctan2(y - y0, x) * 7), 22 * m, 5.0), 2.3)
    j.add(lambda x, y, z: np.minimum(pad(x, y, z, (0, y0, 0), (w_, 20.5 * m, h_), 2.25), skirt(x, y, z)), JELLY, lambda x, y, z, n: -0.7); s = j.picture(**SIZE)
    on, tone = s.on, s.value; H, W = on.shape; P1 = np.pad(on, 1); edge = on & ~(P1[:-2, 1:-1] & P1[2:, 1:-1] & P1[1:-1, :-2] & P1[1:-1, 2:]); P2 = np.pad(on & ~edge, 1); second = on & ~edge & ~(P2[:-2, 1:-1] & P2[2:, 1:-1] & P2[1:-1, :-2] & P2[1:-1, 2:])
    rows, cols = np.mgrid[0:H, 0:W]; X, Y = cols - s.ox + 0.5, rows - s.oy + 0.5; rgb = s.rgb
    # (No dark ring: its rim is its own jelly, light where it faces the light and where that comes out of it again.)
    rgb[edge] = JELLY[2]; rgb[edge & (Y < -20) & (X < 10)] = JELLY[4]; rgb[second & (X > 6) & (Y > -34)] = JELLY[4]; rgb[second & (X < -6) & (Y > -16)] = JELLY[2]; s.lit = np.zeros(on.shape, bool)
    shine = Sheet(W, H, s.ox, s.oy); shine.lit = np.zeros(on.shape, bool); arc = np.hypot(X / (w_ - 7), (Y + 24) / (h_ - 4)); ang = np.degrees(np.arctan2(-(Y + 24), X))
    for a0, a1, t in ((112, 138, 0.055), (144, 150, 0.05), (98, 105, 0.04)): at = on & (np.abs(arc - 1.0) < t) & (ang > a0) & (ang < a1); shine.on |= at; shine.rgb[at] = JELLY[6]
    # Bubbles in it, that go up a little as it breathes.
    lift = 2.0 * np.sin(2 * np.pi * k / 6) if k < 6 else 0
    for a, r_, c in ((-30 * m, -8, 1.6), (31 * m, -10, 1.9), (27 * m, -33 * m, 1.3), (-33 * m, -20 * m, 1.2), (3, -44 * m, 1.3)): at = on & (np.abs(np.hypot(X - a * wide, Y - r_ * tall - lift) - c) < 0.55); shine.on |= at; shine.rgb[at] = JELLY[5]
    return s, shine

THINGS = ("chest", "sword", "skull", "boot", "fish", "coin")

def thing(name, through=True):
    """Something it has swallowed, about the middle of itself: as one sees it through the jelly, or as it is once it is out."""
    v = Thing(); C = (0.0, -8.0, 14.0)
    if name == "chest":
        chest = lambda x, y, z: (x * 0.96 + (z - 14) * 0.28, y - C[1], -x * 0.28 + (z - 14) * 0.96)
        def box_(x, y, z): X, Y, Z = chest(x, y, z); return np.maximum(np.maximum(np.abs(X) - 10.5, np.abs(Y) - 6.5), np.maximum(-Z - 6.4, Z - 2.0))
        def lid(x, y, z): X, Y, Z = chest(x, y, z); return np.maximum(np.maximum(np.abs(X) - 11.0, np.abs(Y) - 7.0), np.maximum(1.8 - Z, Z - 7.4 + 0.06 * Y ** 2))
        v.add(box_, TIMBER, lambda x, y, z, n: np.where(np.mod(chest(x, y, z)[2] + 40, 3.6) < 0.7, -1.2, 0.2)); v.add(lid, TIMBER, lambda x, y, z, n: 0.9)
        for e in (-1, 1): v.add(lambda x, y, z, e=e: np.maximum(np.minimum(box_(x, y, z), lid(x, y, z)) - 0.6, np.abs(chest(x, y, z)[0] - e * 7.4) - 1.4), BRASS, lambda x, y, z, n: 0.4)
        v.add(lambda x, y, z: np.maximum(np.hypot(chest(x, y, z)[0], chest(x, y, z)[2] - 1.6) - 2.3, np.abs(chest(x, y, z)[1] - 7.0) - 1.2), BRASS, lambda x, y, z, n: 1.2)
    if name == "sword":
        v.add(lambda x, y, z: np.maximum(rod(x, y, z, (-3.6, C[1], 6.0), (5.6, C[1], 25.0), 1.4), np.abs(y - C[1]) - 0.7), BLADE, lambda x, y, z, n: 0.9); v.add(lambda x, y, z: rod(x, y, z, (-7.2, C[1], 8.2), (0.0, C[1], 4.6), 1.1), BRASS, lambda x, y, z, n: 0.7); v.add(lambda x, y, z: rod(x, y, z, (-4.0, C[1], 5.0), (-5.8, C[1], 1.4), 1.0), TIMBER, lambda x, y, z, n: 0.8)
    if name == "skull":
        k = (0.0, C[1], 14.0); v.add(lambda x, y, z: np.minimum(pad(x, y, z, k, (4.6, 3.8, 4.2), 2.1), pad(x, y, z, (k[0], k[1] + 0.8, k[2] - 4.0), (2.9, 2.5, 1.9), 2.4)), BONE, lambda x, y, z, n: 0.6)
    if name == "boot":
        q = (-1.6, C[1], 15.0); v.add(lambda x, y, z: np.minimum(pad(x, y, z, q, (2.8, 2.8, 4.6), 2.4), pad(x, y, z, (q[0] + 2.2, q[1], q[2] - 3.8), (4.8, 2.8, 2.1), 2.4)), BARK, lambda x, y, z, n: np.where(z > q[2] + 2.8, 1.5, 0.5))
    if name == "fish":
        f = (0.0, C[1], 14.0); v.add(lambda x, y, z: np.minimum(rod(x, y, z, (f[0] - 6, f[1], f[2] - 1), (f[0] + 5, f[1], f[2] + 1), 0.8), np.minimum(np.maximum(np.abs(np.mod(x - f[0] + 40, 2.6) - 1.3) - 0.55, np.maximum(np.abs(z - f[2] - 0.17 * (x - f[0])) - 2.8 + 0.24 * np.abs(x - f[0]), np.maximum(np.abs(x - f[0]) - 4.4, np.abs(y - f[1]) - 0.7))), np.minimum(pad(x, y, z, (f[0] + 6.4, f[1], f[2] + 1.2), (2.4, 1.6, 2.2), 2.2), np.maximum(np.maximum(np.abs(z - f[2] + 1) - 0.9 * (f[0] - 4.4 - x), f[0] - 8.6 - x), np.maximum(x - f[0] + 5.0, np.abs(y - f[1]) - 0.7))))), BONE, lambda x, y, z, n: 0.9)
    if name == "coin": v.add(lambda x, y, z: np.maximum(np.hypot(x, z - 14) - 2.2, np.abs(y - C[1]) - 0.8), GOLD, lambda x, y, z, n: 1.4)
    s = v.picture(w=34, back=14, front=2, high=34); m = 0.80
    if name == "skull":                                                                                              # its eyes and its nose, by hand
        for (a, b, w, h) in ((-4, -20, 3, 3), (1, -20, 3, 3), (-1, -16, 1, 2)): s.rgb[s.oy + b:s.oy + b + h, s.ox + a:s.ox + a + w] = BONE[0]
    if through: s.rgb = np.clip((s.rgb * m + np.asarray(JELLY[2], float) * (1 - m)) * (0.97, 1.05, 1.02) + (2, 6, 7), 0, 255)
    s.lit = np.zeros(s.on.shape, bool); s.oy -= 22; return s                     # its middle is where it hangs

def gob():
    """A gob of itself."""
    v = Thing(); v.add(lambda x, y, z: np.minimum(pad(x, y, z, (0, -8, 14), (6.0, 5.0, 5.4), 2.2), pad(x, y, z, (-5.6, -7, 17), (2.4, 2.2, 2.2), 2.2)), JELLY, lambda x, y, z, n: 0.4); s = v.picture(w=34, back=14, front=2, high=34); s.lit = np.zeros(s.on.shape, bool); s.oy -= 22; return s


def puddle(k, small):
    """What is left of it on the floor, flat, seen from above: a few rounds run together, one of two sizes and the last of it."""
    rounds = [[(0, 0, 10.5), (-12, 3, 7), (11, -4, 7), (4, 8, 7)], [(-1, 0, 8.4), (9, 4, 6.4), (-10, -3, 5)], [(2, 0, 9), (-9, 5, 6.6), (12, 3, 4.6)]][k]
    m = (1.0, 0.72, 0.42)[small]; W, H = 48, 28; s = Sheet(W, H, 24, 4); rows, cols = np.mgrid[0:H, 0:W]; X, Y = cols - 24 + 0.5, (rows - 13 + 0.5) / 0.56
    f = np.full((H, W), -9.0)
    for x, y, r in rounds: f = np.logaddexp(f, (r * m - np.hypot(X - x * m, Y - y * m)) * 0.45)
    f = f / 0.45; on = f > 0; s.on = on; s.rgb[on] = JELLY[1]; s.rgb[f > 1.5] = JELLY[2]; up = np.zeros_like(on); up[1:] = on[:-1]; low = np.zeros_like(on); low[:-1] = on[1:]
    s.rgb[on & ~up] = JELLY[4]; s.rgb[on & ~low] = JELLY[1]; s.rgb[(f > 2.6 * m) & (np.hypot((X + 2.5 * m) * 0.8, Y + 3.5 * m) < 6.4 * m)] = JELLY[3]
    for x, y in ((-5, -3), (-4, -3), (-6, 0), (8, -4)): s.rgb[13 + int(round(y * m * 0.56)), 24 + int(round(x * m))] = JELLY[6]
    # A few drops of it round about.
    for n in range(4 if small < 2 else 2):
        x, y = int(24 + 20 * m * np.cos(1.7 * n + k)), int(13 + 10 * m * np.sin(1.7 * n + k)); s.on[y, x] = True; s.rgb[y, x] = JELLY[3]
        if n % 2 == 0: s.on[y, min(W - 1, x + 1)] = True; s.rgb[y, min(W - 1, x + 1)] = JELLY[2]
    s.lit = np.zeros(on.shape, bool); return s


def face(k):
    """Asleep; awake; about to spit, its eyes shut tight; and struck."""
    rows = {0: ["#.....#........#.....#", "##...##........##...##", ".#####..........#####."],
            1: [".####..........####.", "#ww###........#ww###", "#ww###........#ww###", "######........######", "######........######", ".####..........####."],
            2: ["##..............##", "..##..........##..", "....##......##....", "..##..........##..", "##..............##"],
            3: ["#...#........#...#", ".#.#..........#.#.", "..#............#..", ".#.#..........#.#.", "#...#........#...#"]}[k]
    s = Sheet(len(rows[0]), len(rows), len(rows[0]) // 2, len(rows)); s.lit = np.zeros(s.on.shape, bool)
    for y, r in enumerate(rows):
        for x, ch in enumerate(r):
            if ch != ".": s.on[y, x] = True; s.rgb[y, x] = (255, 255, 255) if ch == "w" else (14, 44, 60)
    return s

WRITTEN = [("GulpBodies", lambda: [body(k)[0] for k in range(len(SHAPES))], "The slime that ate a chest, with nothing in it: six of a breath, low, lower, swollen, more so."), ("GulpShines", lambda: [body(k)[1] for k in range(len(SHAPES))], "The light on its skin and the bubbles in it, for each of those."),
           ("GulpBodiesLess", lambda: [body(k, 0.86)[0] for k in range(len(SHAPES))], "The same with a part of itself gone, as it is once it has torn loose."), ("GulpShinesLess", lambda: [body(k, 0.86)[1] for k in range(len(SHAPES))], "The light on its skin, and the bubbles in it, likewise."),
           ("GulpThings", lambda: [thing(n) for n in THINGS], "What it has swallowed, seen through it: a chest, a sword, a skull, a boot, the bones of a fish, a coin."),
           ("GulpSpat", lambda: [thing(n, False) for n in THINGS[1:]] + [gob()], "The same but for the chest, out of it: a sword, a skull, a boot, the bones of a fish, a coin; and a gob of itself."),
           ("GulpPuddles", lambda: [puddle(k, small) for small in range(3) for k in range(3)], "What is left of it on the floor: three of them, whole, drying, and all but dry."),
           ("GulpFaces", lambda: [face(k) for k in range(4)], "Its face: asleep, awake, about to spit, struck.")]
# Where each hangs in it, from the middle of its foot: across, and up.
HANGS = dict(chest=(-9, 38), sword=(15, 36), skull=(23, 31), boot=(-25, 28), fish=(-12, 51), coin=[(-2, 24), (4, 22), (-15, 23), (18, 23), (-20, 42), (1, 48), (12, 50)])

def together(k, look=0, without=()):
    b, shine = body(k); o = Sheet(b.on.shape[1], b.on.shape[0], b.ox, b.oy); o.rgb[:], o.on[:] = b.rgb, b.on; wide, tall = SHAPES[k]
    def lay(s, x, up):
        for y, xx in zip(*np.nonzero(s.on)):
            r, c = o.oy - int(round(up)) - s.oy + y, o.ox + int(round(x)) - s.ox + xx
            if 0 <= r < o.on.shape[0] and 0 <= c < o.on.shape[1] and o.on[r, c]: o.rgb[r, c] = s.rgb[y, xx]
    for n in ("coin", "fish", "boot", "chest", "sword", "skull"):
        if n in without: continue
        for (x, up) in (HANGS[n] if n == "coin" else [HANGS[n]]): lay(thing(n), x * wide, 6 + (up - 6) * tall)
    lay(shine, 0, 0); f = face(look); lay(f, 0, 10 * tall + 5); return o

if __name__ == "__main__":
    from PIL import Image
    k = 5; row = [together(0), together(9, 2), together(7, 1, ("sword",)), together(2, 3, ("sword", "boot", "skull", "fish"))]; w = 96; h = 74; o = np.zeros((h * 2, w * 2, 3)); o[:] = (52, 66, 52)
    for i, s in enumerate(row):
        for y, x in zip(*np.nonzero(s.on)): o[(i // 2 + 1) * h - 6 - s.oy + y, (i % 2) * w + w // 2 - s.ox + x] = s.rgb[y, x]
    im = Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)); im.resize((im.width * k, im.height * k), 0).save(sys.argv[1]); print(im.size)
