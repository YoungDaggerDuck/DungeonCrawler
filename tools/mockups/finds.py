# What the sea brings and what lies hidden at it (milestone 23, step 1; the owner, 27 December 2026, of the coast: "love the rocks and pickets of sand etc. Maybe some chests and other cool finds too!"): a chest half in the
# sand, shut and open, a cask, a letter in a bottle, the cross where something is buried, a clam and its pearl, a great shell, a net with its glass floats, an old boat, an anchor, a trunk the sea has bleached, a crab and
# the gulls. Mock-ups, for the owner to choose from: what stands is built of cubes (block.py), what grew or lives is one skin (solid.py), all of it seen as the game sees (docs/art/view.md), in the light of the coast.
#
#   python3 tools/mockups/finds.py <out folder>       writes finds-on-the-beach.png (on the game's own beach, stages/beach.png: a frame of the game with no interface, seed 1 at -105, 1000) and finds-close-by.png

import math
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import numpy as np  # noqa: E402
from block import EAST, F, SOUTH, Vox, mix, wood  # noqa: E402
from brush import field, specks  # noqa: E402
from folk import BRASS, IRON, LEATHER, OAKEN, WALNUT  # noqa: E402
from kit import Sheet, ramp  # noqa: E402
import solid as So  # noqa: E402

SAND = ramp("#9a6f46", "#b58757", "#cb9c69", "#dcae7c", "#e6bd8d", "#f0cda0", "#f8dfb8")
WEED = ramp("#173a33", "#22523f", "#32704b", "#4b8f55", "#74b063", "#a6cf80", "#d8eeb0")
RUST = ramp("#3a1f22", "#5a2d28", "#7e3f2d", "#a35735", "#c47844", "#de9d62", "#f2c690")
BLEACH = ramp("#5e524c", "#7d6f64", "#9c8d7d", "#b9aa96", "#d3c6ae", "#e9dfc9", "#f7f0de")
PAINT = ramp("#20404c", "#2f5c66", "#417b80", "#5c9c9a", "#84bdb2", "#b3dacb", "#e2f4e6")
GLASS = ramp("#0f4a4a", "#1a6c68", "#2a938a", "#48b8a8", "#7fdac6", "#bdf3e2", "#f4fff8")
AMBER = ramp("#6a3412", "#944e18", "#bf7222", "#e09a36", "#f4c25c", "#ffe298", "#fffbe0")
ROPE = ramp("#54402f", "#735a40", "#937653", "#b1946b", "#cbb188", "#e0cca6", "#f3e6c8")
PEARL = ramp("#8f7f96", "#b3a4b8", "#d0c4d2", "#e6dde6", "#f4eef2", "#fdfaf8", "#ffffff")
SHELL = ramp("#7a4038", "#a35c48", "#c97f5e", "#e3a47d", "#f2c6a0", "#fbe2c4", "#fff6e6")
PINK = ramp("#a04a5c", "#c66876", "#e38b92", "#f2adae", "#fbcdc8", "#ffe6e0", "#fff6f2")
GEM = ramp("#6a1236", "#98204a", "#c93a5e", "#ec6a7c", "#ff9ca0", "#ffd0cc", "#fff0ee")


def drift(v, x, y, rx, ry, h, seed=0):
    """Sand that has blown up against a thing, told for whoever sets it down (set_down): where, how broad and deep, and how high."""
    if not hasattr(v, "heaps"): v.heaps = []
    v.heaps.append((x, y, rx, ry, h, seed))


def made(v, **k):
    s = v.sheet(**k); s.heaps = getattr(v, "heaps", []); return s


def ball(v, x, y, z, r): return v.ball(x, y, z, r, r * 0.72, r * 0.74)             # round to the eye: its top and its front are seen at once, so it is less deep and less high than it is wide


def strands(v, paths, seed=0):
    for k, p in enumerate(paths): v.add(v.tube(p, 0.75), WEED, tone=0.2 + 0.5 * (k % 2), soft=0.6)


def barnacles(v, places):
    for (x, y, z) in places: v.add(v.ball(x, y, z, 1.05, 1.0, 1.0) & ~v.full | v.ball(x, y, z, 1.05, 1.0, 1.0), PEARL, tone=-0.9, soft=0.8)


MAHOGANY = ramp("#2a1420", "#46202c", "#6a2f36", "#8d4440", "#b06050", "#cf8768", "#e8b48c")


def chest(open_=False, bare=False, swing=None, captain=False, clean=False):
    """1. A sea chest that has lain long: half in the sand, weed over its lid, a brass lock. Open, one sees into it. `swing`: on its way there, its lid turned up by so many degrees. The captain's own, from under a cross, is of red wood, all its bands of brass, and dry. `clean`: as it stands on a floor at home, with no sand about it and no weed."""
    WALNUT, IRON = (MAHOGANY, BRASS) if captain else (globals()["WALNUT"], globals()["IRON"])
    v = Vox(34, 26, 24, front=6)
    v.add(v.box(-10, 10, -11, 0, 0, 5.2), WALNUT, tone=0.2, tex=wood("x", 3, 3))
    if swing is not None:
        v.cut(v.box(-8.6, 8.6, -9.6, -1.4, 1.4, 6.0)); v.add(v.box(-8.6, 8.6, -9.6, -1.4, 0, 1.4), WALNUT, tone=-2.4)
        heap = 2.4 + 2.6 * np.clip(1 - (v.X / 8.4) ** 2, 0, 1) * np.clip(1 - ((v.Y + 5.5) / 4.6) ** 2, 0, 1) + 1.4 * (field(v.X + 30, v.Y + 30 + 0 * v.Z, 2.2, 8) - 0.5)
        if not bare: v.add((np.abs(v.X) < 8.6) & (v.Y > -9.6) & (v.Y < -1.4) & (v.Z > 1.0) & (v.Z < heap), BRASS, tone=0.4, tex=lambda x, y, z, top: np.where(specks((x + 50).astype(int), (y * 1.3 + 50).astype(int), 4) > 0.62, 1.2, np.where(specks((x + 50).astype(int), (y * 1.3 + 50).astype(int), 9) < 0.28, -1.5, 0)))
        a = math.radians(swing); Y, Z = v.Y + 11.2, v.Z - 5.4; y, z = Y * math.cos(a) + Z * math.sin(a) - 11.2, -Y * math.sin(a) + Z * math.cos(a) + 5.4                                        # where a cube of the lid is while it is shut
        lid = 6.0 + 4.4 * np.sqrt(np.clip(1 - ((y + 5.5) / 6.3) ** 2, 0, 1)); hollow = (np.abs(v.X) < 9.2) & (y > -10.2) & (y < -0.9) & (z < lid - 1.5); on = (y > -11.6) & (y < 0.6) & (z > 5.2) & (z < lid) & ~hollow
        v.add((np.abs(v.X) < 10.6) & on, WALNUT, soft=1.0, tone=0.5, tex=wood("x", 4, 5)); v.add((np.abs(v.X) < 9.6) & (y > -10.6) & (y < -0.5) & (z > 5.2) & (z < lid - 0.9) & ~hollow, WALNUT, soft=1.0, tone=-1.4)
        for x in (-8, 6):
            v.add((v.X > x) & (v.X < x + 2) & (y > -12.2) & (y < 1.0) & (z < lid + 0.7) & (z > 5.2) & ~hollow & (z > lid - 1.4), IRON, tone=0.8)
            v.add((v.X > x) & (v.X < x + 2) & (v.Y > -11.8) & (v.Y < 1.0) & (v.Z < 5.6) & ~((v.Y > -9.6) & (v.Y < -1.4) & (v.Z > 1.4)), IRON, tone=0.8)
        v.add((np.abs(v.X) < 1.7) & (y > 0) & (y < 1.6) & (z > 5.2) & (z < 7.4), BRASS, tone=0.9); v.add(v.box(-1.7, 1.7, 0, 1.6, 2.2, 5.2), BRASS, tone=0.7)
        if swing > 50: v.add(v.box(-10.4, 10.4, -13.0, -10.4, 4.2, 7.4), WALNUT, tone=-0.6)                              # its hinge, along the back of the box
    elif not open_:
        lid = 6.0 + 4.4 * np.sqrt(np.clip(1 - ((v.Y + 5.5) / 6.3) ** 2, 0, 1))
        v.add((np.abs(v.X) < 10.6) & (v.Y > -11.6) & (v.Y < 0.6) & (v.Z > 5.2) & (v.Z < lid), WALNUT, soft=1.0, tone=0.6, tex=wood("x", 4, 5))
        for x in (-8, 6): v.add((v.X > x) & (v.X < x + 2) & (v.Y > -12.2) & (v.Y < 1.0) & (v.Z < lid + 0.7), IRON, tone=0.8)
        v.add(v.box(-1.7, 1.7, 0, 1.6, 3.4, 7.2), BRASS, tone=0.9)
        if captain: v.add(v.ball(0, 1.6, 6.2, 1.2, 1.0, 1.1), GEM, soft=0.9, tone=0.6)
        elif not clean: strands(v, [[(-11, 1, 0.8), (-9.5, 0.5, 5.8), (-6, -4, 10.6), (-4, -9, 9.0)], [(-10.5, -2, 5.5), (-7.5, -5.5, 10.6), (-6.5, -9.5, 8.6)], [(-7.2, 1.2, 1.0), (-7.0, 0.8, 5.0), (-5.0, -1.5, 9.4)]])
        if not captain and not clean: barnacles(v, [(9.4, 0.8, 4.2), (7.6, 1.2, 2.6), (10.6, -2.0, 6.6)])
    else:
        v.cut(v.box(-8.6, 8.6, -9.6, -1.4, 1.4, 6.0)); v.add(v.box(-8.6, 8.6, -9.6, -1.4, 0, 1.4), WALNUT, tone=-2.4)
        back = (np.abs(v.X) < 10.5) & (v.Y < -10.4) & (v.Y > -12.8 - 2.4 * np.sqrt(np.clip(1 - ((v.Z - 11.2) / 6.2) ** 2, 0, 1))) & (v.Z > 5.2) & (v.Z < 17.4)
        v.add(back, WALNUT, soft=1.0, tone=-0.3, tex=wood("x", 4, 5))
        for x in (-8, 6):
            v.add((v.X > x) & (v.X < x + 2) & (v.Y > -11.8) & (v.Y < 1.0) & (v.Z < 5.8) & ~((v.Y > -9.6) & (v.Y < -1.4) & (v.Z > 1.4)), IRON, tone=0.8)
            v.add((v.X > x) & (v.X < x + 2) & back, IRON, tone=0.6)
        v.add(v.box(-1.7, 1.7, 0, 1.6, 2.2, 5.4), BRASS, tone=0.9)
        if not bare:
            heap = 2.4 + 2.6 * np.clip(1 - (v.X / 8.4) ** 2, 0, 1) * np.clip(1 - ((v.Y + 5.5) / 4.6) ** 2, 0, 1) + 1.4 * (field(v.X + 30, v.Y + 30 + 0 * v.Z, 2.2, 8) - 0.5)
            v.add((np.abs(v.X) < 8.6) & (v.Y > -9.6) & (v.Y < -1.4) & (v.Z > 1.0) & (v.Z < heap), BRASS, tone=0.9, tex=lambda x, y, z, top: np.where(specks((x + 50).astype(int), (y * 1.3 + 50).astype(int), 4) > 0.62, 1.2, np.where(specks((x + 50).astype(int), (y * 1.3 + 50).astype(int), 9) < 0.28, -1.5, 0)))
            v.add(v.ball(-4.2, -4.6, 5.2, 1.7, 1.5, 1.4), GEM, soft=0.9, tone=0.6); v.add(v.ball(3.6, -6.8, 5.2, 1.4, 1.3, 1.3), PEARL, soft=0.9, tone=0.5); v.add(v.ball(5.2, -3.2, 4.4, 1.3, 1.2, 1.2), PEARL, soft=0.9, tone=0.4)
    if not clean: drift(v, -9, 1.4, 6.2, 3.0, 3.2, 1); drift(v, 8.6, 1.6, 7.0, 2.8, 2.4, 2); drift(v, 11, -6, 2.8, 5.0, 2.2, 3)
    return made(v)


def little_chest(captain=False):
    """The same as it lies in a slot of the bag, sixteen pixels each way: {(row, column): colour}."""
    wood_, bands = (MAHOGANY, BRASS) if captain else (WALNUT, IRON); v = Vox(20, 18, 18, front=4)
    v.add(v.box(-6.5, 6.5, -7.6, 0, 0, 3.9), wood_, tone=0.2, tex=wood("x", 3, 3)); lid = 4.6 + 3.0 * np.sqrt(np.clip(1 - ((v.Y + 3.8) / 4.4) ** 2, 0, 1))
    v.add((np.abs(v.X) < 7.0) & (v.Y > -8.0) & (v.Y < 0.6) & (v.Z > 3.9) & (v.Z < lid), wood_, soft=1.0, tone=0.7, tex=wood("x", 4, 5))
    for x in (-5.2, 3.3): v.add((v.X > x) & (v.X < x + 1.9) & (v.Y > -8.4) & (v.Y < 1.0) & (v.Z < lid + 0.6), bands, tone=0.9)
    v.add(v.box(-1.4, 1.4, 0, 1.4, 2.4, 5.4), BRASS, tone=0.9)
    if captain: v.add(v.ball(0, 1.4, 4.4, 0.9, 0.8, 0.9), GEM, soft=0.9, tone=0.8)
    s = v.sheet(); ys, xs = np.nonzero(s.on); y0, x0 = ys.min(), xs.min(); high, wide = ys.max() + 1 - y0, xs.max() + 1 - x0
    def lifted(c): dark = 46 - float(np.dot(c, (0.30, 0.59, 0.11))); return c + dark if dark > 0 else c                              # nothing has an outline of ink
    return {(int(y - y0 + (16 - high + 1) // 2), int(x - x0 + (16 - wide) // 2)): lifted(s.rgb[y, x]) for y, x in zip(ys, xs)}


def cask():
    """2. A cask washed up, on its side, its head toward us: staves, two hoops, weed and barnacles, the sand blown up against it."""
    v = Vox(32, 26, 18, front=6); r = np.hypot(v.X, v.Z - 5.2); belly = 6.2 + 0.9 * np.sin((v.Y + 16) / 14.0 * np.pi)
    v.add((r < belly) & (v.Y > -16) & (v.Y < -2) & (v.Z > 0), OAKEN, soft=1.0, tone=0.4, tex=lambda x, y, z, top: np.where(np.mod(np.arctan2(z - 5.2, x) * 4.4 + 20, 1) < 0.24, -1.1, 0.25 * np.sin(y * 1.7)))
    for y in (-14.4, -5.6): v.add((r < belly + 0.7) & (v.Y > y) & (v.Y < y + 1.8) & (v.Z > 0), IRON, tone=0.8)
    v.add((r < 5.3) & (v.Y >= -2) & (v.Y < -1.0) & (v.Z > 0), WALNUT, tone=1.0, tex=lambda x, y, z, top: np.where(np.mod(x + 40, 2.6) < 0.7, -1.0, 0)); v.add((np.hypot(v.X - 0.5, v.Z - 7.6) < 1.1) & (v.Y >= -1.2) & (v.Y < -0.4), BLEACH, tone=0.6)
    strands(v, [[(5.2, -1.5, 0.8), (6.0, -4.5, 6.5), (2.5, -8.5, 11.4), (-2.0, -9.5, 11.0)], [(6.6, -2.0, 1.0), (6.8, -7, 6.0), (4.0, -11, 10.2)]]); barnacles(v, [(-5.6, -8.5, 7.6), (-4.4, -10.4, 9.2), (-6.4, -10.4, 5.4)])
    drift(v, -6.5, -1.0, 5.0, 4.0, 3.0, 4); drift(v, 5.5, 0.2, 5.6, 2.6, 2.0, 5); return made(v)


# The bottle, pixel by pixel: the first one, which the owner liked ("Bottle perfect!"), its end made round.
BOTTLE_TONES = {'a': '#0f4a4a', 'b': '#58372f', 'c': '#1a6c68', 'd': '#9a6545', 'e': '#2a938a', 'f': '#6f9a80', 'g': '#ba8356', 'h': '#48b8a8', 'i': '#9db894', 'j': '#d6a673', 'k': '#7fdac6', 'l': '#c6d0a8', 'm': '#eecb9d', 'n': '#e2dfbc', 'o': '#bdf3e2', 'p': '#f4edd0', 'q': '#fff9e4', 'r': '#f4fff8'}
BOTTLE = ["..........kkkek.....okjg",
   "......kokkrooekhc.heohmg",
   "....kkrrkrrokekhckkeohmd",
   "..korrrokkklkekhcccaohbb",
   ".kokkkkkkphhhcccaccaeeb.",
   ".okhnllffiiihcccaa..e...",
   "kkhcqqffffeheccca.......",
   "khecefffffffeaca........",
   "hhecpfeefficcaa.........",
   ".heccfficccaaa..........",
   "..eccccaaaa.............",
   "....aaaa................",]


BOTTLE_SHADE = [(2, 15, 18), (3, 6, 19), (3, 23, 27), (4, 3, 28), (5, 2, 28), (6, 2, 28), (7, 2, 26), (8, 2, 20), (9, 3, 19), (10, 4, 17), (11, 5, 9)]            # rows of its shadow: which, from where, to where


def bottle():
    """3. A letter in a bottle, lying in the sand, its round end sunk in it: green glass, one sees through it to the roll of paper in it, a shoulder, a neck, a cork."""
    s = Sheet(28, 16, 11, 11); s.on[:] = False
    for j, r in enumerate(BOTTLE):
        for i, c in enumerate(r):
            if c != ".": v = BOTTLE_TONES[c]; s.on[j, i] = True; s.rgb[j, i] = [int(v[1 + 2 * k:3 + 2 * k], 16) for k in range(3)]
    s.cast = np.zeros((26, 42), bool)
    for y, x0, x1 in BOTTLE_SHADE: s.cast[y, x0:x1] = True
    s.heaps = [(-7.5, -0.4, 7.5, 3.6, 3.6, 6), (1.0, 0.6, 8.0, 2.6, 2.0, 7)]; return s


def pit(k):
    """The hole at the cross, one to three times dug: its far side dark and cut by the spade, its floor, the sand thrown out before it and to its right; the last time the lid of a chest is seen in it."""
    s = Sheet(64, 40, 32, 27); s.on[:] = False; rx, ry, dy = (7.6, 3.6, -5.6) if k == 1 else (11.6, 5.8, -6.2) if k == 2 else (13.4, 7.2, -6.6); deep = 1.6 + 1.5 * k
    dark = np.array([[int(c[i:i + 2], 16) for i in (1, 3, 5)] for c in ("#5f4238", "#7a5644", "#926a4e")], F)
    if k == 3:
        lid = chest(); h, w = lid.on.shape; top = lid.on.copy(); top[lid.oy - 9:] = False
    for j in range(40):
        for i in range(64):
            x, y = i - s.ox + 0.5, j - s.oy + 0.5; r = math.hypot(x / rx, (y - dy) / ry) + 0.16 * (float(field(np.float32(x * 0.9 + 40), np.float32(y * 1.2 + 40), 2.4, 20 + k)) - 0.5)
            if r > 1: continue
            wall = math.hypot(x / rx, (y - dy - deep) / ry) + 0.0 > 0.98 and y < dy + 1                              # what is seen of its side is the far one, as deep as it is dug
            t = 0 if wall and (y - dy) < -ry * 0.62 + deep * 0.4 else 1 if wall else 2
            if not wall and x > rx * 0.30 and float(field(np.float32(x + 60), np.float32(y * 1.6 + 60), 1.8, 31)) > 0.52: t = 3
            s.on[j, i] = True; s.rgb[j, i] = dark[t] if t < 3 else SANDS[0]
            if wall and int(x * 1.0 + 60) % 4 == 0: s.rgb[j, i] = dark[min(t + 1, 2)]                                # the spade's cuts
    if k == 3:
        a, b = -lid.ox + s.ox, -lid.oy + s.oy + 1
        for j, i in zip(*np.nonzero(top)):
            y, x = j + b, i + a
            if 0 <= y < 40 and 0 <= x < 64 and s.on[y, x]: s.rgb[y, x] = lid.rgb[j, i] * (0.92 if y > s.oy - 14 else 1.0)
    s.cast = None; s.heaps = [(-rx * 0.55, 0.4, 6.0 + k, 2.4 + 0.3 * k, 1.8 + 0.9 * k, 50 + k), (rx * 0.62, 0.6, 6.6 + k, 2.8 + 0.4 * k, 2.2 + 1.0 * k, 60 + k), (0.4, 1.4, 5 + k, 1.8 + 0.2 * k, 1.0 + 0.5 * k, 70 + k)]; return s


def cross():
    """4. Where something is buried: two sticks laid crosswise in the sand. They lie flat, and one walks over them (the owner, 27 December 2026: "player should always walk 'on top' of the x"); its flag stands beside them (flag)."""
    v = Vox(44, 26, 26, front=8)
    for a, b in (((-9, -8.5, 1.0), (9.5, 2.2, 1.2)), ((-9.0, 2.8, 1.0), (9.0, -9.2, 2.6))): v.add(v.tube([(*a, 1.8), (*b, 1.4)]), BLEACH, soft=0.7, tone=0.5, tex=lambda x, y, z, top: np.where(field(x * 0.4 + 40, y * 1.6 + 40, 1.8, 5) < 0.36, -1.0, 0))
    v.add(v.tube([(-1.2, -4.4, 3.4), (1.6, -2.6, 3.6)], 1.3), ROPE, soft=0.6, tone=0.2); v.add(v.tube([(1.4, -4.6, 3.4), (-0.9, -2.4, 3.4)], 1.2), ROPE, soft=0.6, tone=-0.6)
    return made(v)


def flag():
    """And the one that stands: a pole with a red rag on it, at the front of its tile, so that whoever stands on the cross stands behind it."""
    v = Vox(44, 26, 26, front=8); v.add(v.tube([(-13, -1.8, 0), (-12.2, -2.4, 10), (-12.8, -2.6, 20)], 1.15), BLEACH, soft=0.6, tone=0.0); w = 0.9 * np.sin(v.X * 0.9)
    v.add((v.X > -12.6) & (v.X < -4.4) & (np.abs(v.Y + 2.2 + 0.5 * w) < 0.8) & (v.Z > 12.2 + 0.36 * (v.X + 12) + 0.5 * w) & (v.Z < 18.4 - 0.12 * (v.X + 12) + 0.5 * w), ramp("#6e1f2c", "#97303a", "#c0484a", "#dc6c60", "#f0957e", "#fbc0a4", "#ffe4d0"), tone=0.3, tex=lambda x, y, z, top: 0.5 * np.sin(x * 0.9 + 0.6))
    drift(v, -12.8, -1.2, 3.4, 2.0, 1.6, 8); return made(v)


P0 = ramp("#8580c4", "#a89fe0", "#ccbcf2", "#eed4f2", "#ffeaf0", "#fffaf4", "#ffffff"); P1 = ramp("#6aa6c8", "#8accd6", "#b0eadf", "#d2fbe8", "#ecfff2", "#fbfff8", "#ffffff"); P2 = ramp("#bf78b2", "#e098c4", "#f8b6d2", "#ffd0dc", "#ffe6e8", "#fff8f4", "#ffffff")
# The colours of the two the owner chose (27 December 2026: "Clam a and c good"): coral, and violet with a sea-blue lip.
LOOKS = dict(
  coral = dict(outer=ramp("#5e2342","#8c3550","#bb4f58","#e07560","#f49c78","#ffc6a0","#fff0dc"), band=ramp("#7a3a4e","#a85a5e","#d68672","#f2b092","#fdd3b4","#ffeed8","#ffffff"), a=ramp("#8a4a78","#b8688c","#e092a4","#f8bcbc","#ffdcd2","#fff4e8","#ffffff"), b=ramp("#9a6a94","#c890ae","#ecb8c4","#fddad6","#fff0e6","#fffbf4","#ffffff"), c=ramp("#7a78a8","#a49cc8","#cec4e0","#ece2ee","#fcf4f4","#ffffff","#ffffff"), lip=ramp("#4a1a48","#742a62","#a4407c","#d05e92","#f08cac","#ffc4cc","#fff0ea"), bed=ramp("#3e1840","#5e2658","#86386e","#b05484","#d87c9c","#f6b0b8","#ffe0d8"), glow=(255,214,226)),
  royal = dict(outer=ramp("#2a2356","#40357c","#5f4ea4","#8570c6","#b098e0","#d8c6f2","#f8f0ff"), band=ramp("#46307e","#6644a0","#8e62c0","#b88ad8","#dcb4ea","#f4dcf6","#ffffff"), a=ramp("#6a3f8e","#9a5cac","#c886c4","#eab2d6","#fbd6e4","#fff0f0","#ffffff"), b=ramp("#7a62ac","#a288cc","#cab2e4","#e8d6f2","#f8eef8","#ffffff","#ffffff"), c=ramp("#5a7cb4","#80a8d2","#a8d0e6","#d0eef2","#eefcf8","#ffffff","#ffffff"), lip=ramp("#13407a","#1c66a6","#2a94c4","#4cc2d8","#86e6e2","#c6fcee","#ffffff"), bed=ramp("#2c1c5a","#442c7c","#66429c","#9062b8","#bc8cd2","#e4bee8","#fcecfa"), glow=(214,198,255)),
)
def clam(look='coral', open_=1.0, pearl=True, A=12.4, B=6.6, ribs=7, hz=6.2, deep=5.0, lip=True, at=0.94, thick=0.70, both=True, lift=0.15, from_=0.9, upfrom=5.2):
    """5. A clam in the shallows. Its two shells are ribbed fans, their rims scalloped and banded; within, mother-of-pearl; a soft lip along each rim, a dark soft bed, and the pearl on it. `open_` from 0, shut, to 1."""
    K = LOOKS[look]; hy = -2.0 * B - 0.4; al = math.radians(2 + 96 * open_); ca, sa = math.cos(al), math.sin(al); step = math.pi * 0.96 / ribs
    def fan(x, y, k=1.0):
        th = np.arctan2(x / A, (y + 0.9) / (2 * B)); wave = np.cos(2 * math.pi * th / step); r = np.hypot(x / A, (y - B) / B) / (1 + 0.062 * wave * np.clip((y + 1) / B, 0, 1)); return r, wave, k * deep * np.sqrt(np.clip(1 - r * r, 0, 1)) + 0.42 * wave * np.clip(r * 1.6 - 0.3, 0, 1), th
    def shell(x, y, z, k=1.0, t=0.62): r, w, d, th = fan(x, y, k); return np.maximum((np.abs(z + d) - t) * 0.5, (r - 1) * B * 0.9)
    def turned(x, y, z): b, c = y - hy, z - hz; return x, b * ca + c * sa, -(-b * sa + c * ca)
    r0 = 3.9; cy, cz = hy + B * 1.06, hz + 0.9
    lower = lambda x, y, z: shell(x, y - hy, z - hz); upper = lambda x, y, z: shell(*turned(x, y, z), 0.72)
    def lipped(x, y, z): r, w, d, th = fan(x, y); q = lift + 0.28 * w; return np.maximum(np.hypot((r - at) * B * 1.15, z - q) - thick * np.clip(0.55 + 0.12 * y, 0.55, 1.0), -(y - from_))         # along a shell's rim, just inside its edge, rising and falling with the ribs
    def lip_(x, y, z): return lipped(x, y - hy, z - hz)
    def lip2(x, y, z): X, Y, Z = turned(x, y, z); return np.maximum(lipped(X, Y, Z - 0.1) + 0.12, -(Y - upfrom))
    def bed(x, y, z): r, w, d, th = fan(x, y - hy); return np.maximum((z - (hz - 1.5 + 0.5 * np.sin(x * 0.9 + 1) * np.sin(y * 1.1))) * 0.8, (r - 0.90) * B)
    ball_ = lambda x, y, z: So.egg((x, y, z), (0, cy, cz), (r0, r0 * 0.72, r0 * 0.74))
    parts = [lower, upper] + ([bed] if open_ > 0.12 else []) + ([lip_] if lip and open_ > 0.12 else []) + ([lip2] if lip and both and open_ > 0.30 else []) + ([ball_] if pearl and open_ > 0.12 else []); nb = 2 if open_ > 0.12 else 9; nl = 3 if lip and open_ > 0.12 else 9; np_ = len(parts) - 1 if pearl and open_ > 0.12 else 99; nu = 4 if lip and both and open_ > 0.30 else 98
    def skin(x, y, z):
        d = parts[0](x, y, z)
        for f in parts[1:]: d = np.minimum(d, f(x, y, z))
        return d
    def dress(x, y, z, n):
        k = np.argmin(np.stack([f(x, y, z) for f in parts]), 0); tone = np.zeros(x.shape); which = np.zeros(x.shape, int); near = np.exp(-(((x) / 7.5) ** 2 + ((y - cy) / 6.0) ** 2 + ((z - cz) / 7.5) ** 2)) if np_ < 99 else 0 * x
        for q, (X, Y, Z) in enumerate(((x, y - hy, z - hz), turned(x, y, z))):
            r, w, d, th = fan(X, Y, 0.72 if q else 1.0); inn = Z + d > 0.0; m = k == q; edge = r > 0.92
            v = Y / (2 * B) + 0.16 * (X / A) ** 2 + 0.04 * w                                              # from the hinge out: rose, then paler, then a cool sheen before the rim
            which = np.where(m & inn, np.where(v < 0.36, 2, np.where(v < 0.74, 3, 4)), which); tone = np.where(m & inn, (0.30 if q else -0.6) + np.where(w > -0.1, 0.55, -0.75) * np.clip(Y / 5.0, 0, 1) - 0.7 * (Y < 2.2) + 1.0 * near, tone)
            ring = np.mod(r * 5.2 + 0.35, 1.0) < 0.36; which = np.where(m & ~inn, np.where(ring, 1, 0), which); tone = np.where(m & ~inn, 0.95 * w + (-0.25 if q else 0.75), tone); which = np.where(m & edge, 1, which); tone = np.where(m & edge, 0.95 + 0.6 * w, tone)
        m = k == nb; which = np.where(m, 6, which); tone = np.where(m, -0.55 + 1.6 * near, tone)
        m = (k == nl) | (k == nu); a = np.arctan2(x / A, (y - hy - B) / B); which = np.where(m, 5, which); tone = np.where(m, np.where((k == nl) & (np.mod(a * 3.4 + 40.4, 1.0) < 0.24), 2.0, 0.25), tone)
        if np_ < 99:
            m = k == np_; u, q = x / r0, ((y - cy) - (z - cz)) / (r0 * 1.03); d = np.hypot(u, q)
            which = np.where(m, np.where((u > 0.10) & (q > 0.02) & (d > 0.52), 8, np.where((u < 0.05) & (q > 0.22) & (d > 0.46), 9, 7)), which)
            tone = np.where(m, 0.70 + 0.8 * (np.hypot(u + 0.22, q + 0.26) < 0.52) + 2.6 * (np.hypot(u + 0.32, q + 0.36) < 0.25) - 1.25 * np.clip((d - 0.66) / 0.34, 0, 1), tone)
        return tone, which
    s = So.seen(skin, 34, 22, 8, 28, [K['outer'], K['band'], K['a'], K['b'], K['c'], K['lip'], K['bed'], P0, P1, P2], dress, fine=6, base=1.3, sun=2.6, fill=1.5, close=0.75)
    s.heaps = []; s.pearl = (0.0, cy - cz) if np_ < 99 else None; s.r0 = r0; s.glow_tone = K['glow']; return s


SPARKS=(((255,255,255),(255,150,214)),((255,255,255),(255,214,96)),((255,255,255),(150,240,255)),((255,255,255),(206,160,255)))
WATER = np.array([112, 196, 186], F)                                                # what the shallows make of a thing that lies deep in them


def waded(s, d=8.6):
    """A thing in the shallows in two: what of it is above the water, d high, and what is under it, as one sees that from above: the deeper the more it is the water's own colour. (Which is which goes by how high each pixel lies.)"""
    import copy
    z = s.near - (np.arange(s.on.shape[0])[:, None] - s.oy + 0.5); under = s.on & (z < d); a, b = copy.copy(s), copy.copy(s); a.on, b.on = s.on & ~under, under; a.rgb = s.rgb.copy(); deep = np.clip((d - z) / d, 0, 1)[..., None]; k = 0.10 + 0.40 * deep
    b.rgb = (s.rgb * np.array([0.74, 0.78, 0.92], F) + np.array([16, 26, 38], F)) * (1 - k) + WATER * k; b.rgb = np.clip(b.rgb, 0, 255)
    for i in range(s.on.shape[1]):                                                                                # where it comes out of the water: a pale line on the water before it
        js = np.nonzero(a.on[:, i])[0]
        if len(js) and js[-1] + 1 < s.on.shape[0] and (under[js[-1] + 1, i] or not s.on[js[-1] + 1, i]): b.on[js[-1] + 1, i] = True; b.rgb[js[-1] + 1, i] = (222, 246, 238)
    a.cast = b.cast = None; return a, b


def star(img,x,y,n,core,arm,much):
    x,y=int(round(x)),int(round(y))
    for d in range(-n,n+1):
        if d==0: continue
        k=much*(1-(abs(d)-1)/max(n,1)*0.75)
        for i,j in ((x+d,y),(x,y+d)): img[j,i]=img[j,i]*(1-k)+np.array(arm,F)*k
    img[y,x]=img[y,x]*(1-much)+np.array(core,F)*much
def lit(img, s, x, y, t, much):
    if s.pearl is None or much<=0: return
    px,py=x+s.pearl[0]-0.5,y+s.pearl[1]; h,w=img.shape[:2]; gy,gx=np.mgrid[0:h,0:w].astype(F); d=np.hypot(gx-px,(gy-py)*1.1); tone=np.array(s.glow_tone,F); beat=0.5+0.5*math.sin(t*2.4)
    body=np.zeros((h,w),bool); jj,ii=np.nonzero(s.on); body[jj+y-s.oy,ii+x-s.ox]=True
    # its light in the shell: what is near it is lighter as it breathes; and on the water, a soft pool of its own colour with a brighter ring that goes out from it
    k=np.clip(1-d/13,0,1)**1.3*(0.16+0.20*beat)*much*body*(d>4.4); img+=(255-img)*np.round(k*10)[...,None]/10*0.8
    k=np.clip(1-d/25,0,1)**1.2*(0.40+0.14*beat)*much*(~body); img+=(np.minimum(tone*1.0,255)-img)*(np.round(k*9)/9)[...,None]
    u=(t*0.42)%1.0; r=8+20*u; ring=(np.abs(d-r)<0.75)*(1-u)**1.2*0.55*much*(~body); img+=(255-img)*ring[...,None]
    star(img,px-1.4,py-1.6,2+(beat>0.72)+(beat>0.94),(255,255,255),(255,255,255),(0.45+0.5*beat)*much)
    for n in range(8):
        u=(t*0.26+n*0.125)%1.0; a=n*2.4+0.7; i,j=px+math.sin(a+u*2.4)*(7+11*u),py-3-24*u; m=min(1,2.2*math.sin(math.pi*u))*much; core,arm=SPARKS[n%4]
        if m>0.15: star(img,i,j,(2 if n%3==0 else 1) if 0.18<u<0.75 else 0,core,arm,m)


def conch():
    """6. A great shell: its whorls run up to a point, its lip turned to us, rose within."""
    spire = [(2.5, -4.6, 5.4, 3.6), (6.2, -5.6, 7.2, 2.3), (9.0, -6.3, 8.6, 1.3), (11.2, -6.9, 9.7, 0.45)]
    def skin(x, y, z):
        q = (x, y, z); d = So.join(So.egg(q, (-1.6, -4.4, 4.6), (6.4, 4.8, 4.5)), So.limbs(q, spire, 1.0), 1.6); d = So.join(d, So.limb(q, (-6.5, -3.6, 3.4, 2.2), (-9.6, -2.8, 2.4, 0.7)), 1.4)
        a = np.arctan2(z - 5.4, y + 4.8); u = x - 0.30 * a; return d + 0.42 * np.cos(u * 2.1) * np.clip((x + 1) / 5, 0, 1) - 0.7 * np.clip(1 - np.hypot(x + 0.5 - 2.2 * np.round((x + 0.5) / 2.2), z - 8.4) / 1.0, 0, 1) * (x > -5) * (x < 3)
    def dress(x, y, z, n):
        a = np.arctan2(z - 5.4, y + 4.8); band = np.where(np.mod(x * 0.9 - 0.4 * a + 40, 3.0) < 1.0, -0.8, 0.2); lip = ((x + 3.4) / 4.6) ** 2 + ((y - z * 0.0 + 0.6) / 3.0) ** 2 + ((z - 3.2) / 2.7) ** 2 < 1.0
        return np.where(lip, 0.3 - 1.7 * (((x + 3.0) / 2.9) ** 2 + ((z - 3.2) / 1.5) ** 2 < 1.0), band), np.where(lip, 1, 0)
    s = So.seen(skin, 34, 14, 6, 16, [SHELL, PINK], dress, base=1.4, sun=2.7, fill=1.6, close=1.1); s.heaps = [(-3, 1.0, 7, 2.4, 1.2, 3)]; return s


def floats():
    """7. A heap of old net, and the glass floats that carried it: round, green, amber and blue, the light going through them and lying in their far side; a cord about each."""
    v = Vox(48, 28, 22, front=8); heap = 3.0 * np.clip(1 - ((v.X - 1) / 16) ** 2 - ((v.Y + 5) / 9.0) ** 2, 0, 1) ** 0.5 + 0.9 * (field(v.X + 40, v.Y + 40 + 0 * v.Z, 3.0, 3) - 0.5)
    v.add((v.Z < heap) & (v.Z > 0), ROPE, soft=0.8, tone=-0.4, tex=lambda x, y, z, top: np.where((np.mod(x + y * 1.2 + 80, 3.0) < 1.0) | (np.mod(x - y * 1.2 + 80, 3.0) < 1.0), 1.1, -1.5))
    blue = ramp("#17365e", "#224f84", "#2f70a6", "#4a98c6", "#7cc2e0", "#b6e4f4", "#f6ffff")
    for (x, y, z, r, tones) in ((-6.4, -8.4, 6.2, 6.4, GLASS), (6.6, -9.6, 5.6, 5.6, AMBER), (1.2, -1.8, 5.0, 5.0, blue), (12.4, -2.6, 3.6, 3.6, GLASS)):
        # Glass: dark where it turns away at its rim, the light that has gone through it lying low on the side away from the sun, and a spark where the sun is.
        def lit(X, Y, Z, top, x=x, y=y, z=z, r=r):
            a, b = (X - x) / r, ((Y - y) - (Z - z)) / (1.03 * r); d = np.hypot(a, b); return -1.7 + 0.2 * (d < 0.5) - 0.9 * np.clip((d - 0.72) / 0.28, 0, 1) + 3.0 * np.clip(1 - np.hypot(a - 0.34, b - 0.40) / 0.42, 0, 1) + np.where(np.hypot(a + 0.36, b + 0.40) < 0.20, 4.0, 0)
        m = ball(v, x, y, z, r); v.add(m, tones, soft=1.0, tone=0.0, tex=lit, edge=0.0); a, b = (v.X - x) / r, ((v.Y - y) - (v.Z - z)) / (1.03 * r)
        v.add(m & (np.abs(a + 0.10 - 0.42 * b * b) < 0.62 / r) , ROPE, soft=1.0, tone=0.2, edge=0.0); v.add(m & (np.abs(b - 0.02 - 0.34 * (1 - a * a)) < 0.62 / r), ROPE, soft=1.0, tone=0.0, edge=0.0)
    v.add(v.tube([(14, 2, 0.8), (18, 3.0, 0.8), (20.0, -1.5, 0.8), (16.5, -4.0, 0.8)], 0.95), ROPE, soft=0.6, tone=0.3); drift(v, -13, 0.5, 6, 3, 1.8, 9); return made(v)


def boat():
    """8. An old boat, over on its side and half in the sand: blue-green paint coming off, planks gone, its ribs, the sand that has run in, a crab's kind of house."""
    v = Vox(84, 46, 34, front=12); yaw, roll = math.radians(9), math.radians(17); X, Y, Z = v.X, v.Y + 11.0, v.Z + 1.6
    u = X * math.cos(yaw) + Y * math.sin(yaw); w0 = -X * math.sin(yaw) + Y * math.cos(yaw); w = w0 * math.cos(roll) + (Z - 3) * math.sin(roll); h = -w0 * math.sin(roll) + (Z - 3) * math.cos(roll) + 3; u = u + 0 * Z
    long_ = np.where(u > 0, 33.0, 30.0); plan = np.where(u > 0, np.clip(1 - np.abs(u / long_) ** 1.9, 0, 1) ** 0.92, np.clip(1 - np.abs(u / 41.0) ** 2.6, 0, 1) ** 0.8); beam = 11.2 * plan * (0.66 + 0.34 * np.clip(h / 9.0, 0, 1) ** 0.7); top = 10.0 + 4.6 * np.clip(u / 33, 0, 1) ** 2 + 1.6 * np.clip(-u / 30, 0, 1) ** 2
    out = (np.abs(w) < beam) & (h > 0) & (h < top) & (np.abs(u) < long_); within = (np.abs(w) < beam - 1.5) & (h > 1.6) & (u > -28.2) & (u < 30.5)
    planks = lambda x, y, z, top_: 0 * x
    hu = np.broadcast_to(h, v.id.shape); uu = np.broadcast_to(u, v.id.shape); ww = np.broadcast_to(w, v.id.shape); gone = field(uu * 0.9 + 60, hu * 1.6 + 60, 4.0, 12)
    def told(f):
        """A tone by where a cube is in the boat itself, for a texture that only knows its place in the picture's space."""
        def tex(x, y, z, top_): i, j, k = (np.round(z + v.under - 0.5).astype(int), np.round(y + v.back - 0.5).astype(int), np.round(x + v.W / 2 - 0.5).astype(int)); return f(uu[i, j, k], ww[i, j, k], hu[i, j, k])
        return tex
    side = told(lambda a, b, c: np.where(np.mod(c + 0.2, 2.5) < 0.75, -1.3, 0) + np.where((specks((a * 0.5 + 60).astype(int), (c / 2.5 + 40).astype(int), 5) < 0.12), -0.6, 0))
    hull = out & ~within; bare = hull & (gone > 0.60); v.add(hull, PAINT, tone=0.3, tex=side); v.add(bare, BLEACH, tone=-0.2, tex=side); v.add(hull & (h > top - 1.5), BLEACH, tone=0.7)
    inside = (np.abs(w) < beam - 1.5) & (h > 1.0) & (h < top) & (u > -28.2) & (u < 30.5)
    for a in range(-24, 28, 6): v.add(inside & (np.abs(u - a) < 0.9) & ((np.abs(w) > beam - 3.0) | (h < 2.6)), BLEACH, tone=-0.5)
    for a in (-13, 9): v.add((np.abs(w) < beam - 0.6) & (np.abs(u - a) < 2.2) & (h > 6.4) & (h < 7.8), BLEACH, tone=0.4, tex=told(lambda q, b, c: np.where(np.mod(q + 40, 2.2) < 0.7, -0.8, 0)))
    # planks gone from the side that is turned to us, toward the stern; the sand that has run in
    hole = (w > 0) & (u > -22 + 2.2 * np.sin(hu * 1.9)) & (u < -5 + 2.6 * np.sin(hu * 1.3 + 1)) & (h > 4.6 + 1.2 * np.sin(uu * 0.8)) & ~(np.abs(np.mod(u + 24, 6) - 0) < 1.0); v.cut(hole & hull)
    v.add((np.abs(w) < 1.3) & (np.abs(u - 31.8) < 1.5) & (h > 0) & (h < 18.5), BLEACH, tone=0.5)
    v.add(inside & (Z - 1.6 < 3.4 - 0.11 * (Y - 0) + 1.6 * (field(X + 60, Y + 60 + 0 * Z, 7.0, 6) - 0.5)) & ~v.full, SAND, soft=1.0, tone=-0.2, edge=0.0)
    strands(v, [[(-20, 1.5, 1), (-19, -0.5, 6), (-17, -5, 9)], [(24, -1.5, 1), (25, -5, 9), (24, -8, 13)]]); barnacles(v, [(12, 0.4, 3.0), (14, 0.2, 4.6), (16.5, -0.6, 2.8), (-6, 1.0, 2.6)])
    for (x, y, rx, ry, hh, s) in ((-24, -1.5, 9, 5.5, 4.2, 1), (4, 1.0, 14, 3.4, 2.4, 2), (26, -6, 7, 5.5, 3.6, 3), (-30, -12, 4, 6, 2.6, 4)): drift(v, x, y, rx, ry, hh, s)
    return made(v)


# The anchor, pixel by pixel: ring, stock, shank and rope as first drawn, both its arms and their barbed palms new (the owner, 27 December 2026: "New anchor B firm!").
ANCHOR_TONES = {'a': '#3a1f22', 'b': '#5a2d28', 'c': '#22523f', 'd': '#54402f', 'e': '#7e3f2d', 'f': '#32704b', 'g': '#5e524c', 'h': '#735a40', 'i': '#a35735', 'j': '#4b8f55', 'k': '#7d6f64', 'l': '#937653', 'm': '#c47844', 'n': '#9c8d7d', 'o': '#b1946b', 'p': '#de9d62', 'q': '#a6cf80', 'r': '#b9aa96', 's': '#cbb188', 't': '#d3c6ae', 'u': '#f2c690', 'v': '#e9dfc9', 'w': '#f3e6c8'}
ANCHOR = [
    "..................p................",
    "...............uiipii..............",
    "...............eeeeeie.............",
    "..............uea..eee.............",
    "..............ee....ee.............",
    "..............ee.....i.............",
    "..............eiim..ue.............",
    "...............iiiiiaa.............",
    "...............ieooea.....vn.......",
    "...............uiso...tttttnt......",
    "...............mieoorttttttnn......",
    "...............meellrttvvtnnn......",
    "............ttveeenhhttrrrggg......",
    "........vrvttttrirkookkkkkg........",
    ".....ttvvrvtvvvrerkkoog............",
    ".....vvtvrrrrrrrnkggll.............",
    ".....vvtrrrnnnnni....oo............",
    ".....rrrgkkkgemmb....ol............",
    ".....nkkg....mmib....sl............",
    ".............miia....sl............",
    "m...........pmie.....sh............",
    "mii.........pmib.....od............",
    "mmii........pmeb.....o.............",
    "mmiii......pmiea....so.............",
    "mmmiiii....pmiea....sl.............",
    "mmebbbbee..pmeb.....ol.............",
    "mmaaaa.....meeb.....sl.............",
    "miaa......mmeea.....slmmmpi........",
    ".iaee.....mieea...imllmmmea........",
    ".eiie.....mifb.....eelhmba.........",
    ".iiieee...miqb......elhaaa.........",
    "..eeiiei.mmijb.......llaa..........",
    "...eeiiiieiijc.....mmmlha..........",
    "....eeiiimmmccbmmmmmmihh...........",
    ".....eeemmmmiebmmmmibihhh..........",
    "......eeimiiebaieebaaa.sh....wwsl..",
    "........iieebaabbaaa...sl....ddssoh",
    ".........ebbaaaaa......loo.....hhsh",
    "...........aa...........hhh......sh",
    ".........................oho.....dd",
    "..........................dhh.ooodd",
    "...........................ohsssdd.",
    "............................ddddd..",
]


def anchor():
    """9. An anchor that stands in the sand on its crown, both its arms up: rusted iron, a stock of wood the sea has bleached, a bit of rope still on its ring."""
    s = Sheet(len(ANCHOR[0]), len(ANCHOR), 13, 37); s.on[:] = False
    for j, r in enumerate(ANCHOR):
        for i, c in enumerate(r):
            if c != ".": v = ANCHOR_TONES[c]; s.on[j, i] = True; s.rgb[j, i] = [int(v[1 + 2 * k:3 + 2 * k], 16) for k in range(3)]
    s.cast = upright(s, s.oy - 2); s.lies = s.on & (np.arange(len(ANCHOR))[:, None] >= 34) & (np.arange(len(ANCHOR[0]))[None] >= 22); s.heaps = [(-1.4, -0.2, 10.5, 4.2, 4.2, 5), (7.0, 0.0, 6.0, 3.0, 2.6, 6)]; return s


# The other shapes a trunk comes in: its own line, what is left of its roots, its boughs, and the sand against it.
TRUNKS = [
    dict(trunk=[(16, -5.2, 5.0, 4.2), (6, -6.8, 5.6, 3.6), (-6, -7.2, 4.8, 3.0), (-17, -5.4, 3.2, 2.3), (-26, -3.0, 2.4, 1.4)],
         roots=[[(16, -5.2, 5.4, 3.2), (20, -6.6, 10.4, 1.8), (20.6, -7.0, 15.2, 0.9), (19.0, -7.2, 18.0, 0.45)], [(16.5, -5.0, 4.8, 3.0), (23.6, -5.4, 7.4, 1.6), (28.0, -5.8, 10.8, 0.7), (28.8, -6.0, 12.8, 0.4)], [(16.5, -4.6, 3.8, 2.7), (23.0, -2.4, 2.4, 1.4), (28.6, -0.6, 1.2, 0.6)], [(15, -4.6, 4.0, 2.6), (15.6, -0.4, 2.8, 1.3), (17.6, 2.6, 0.9, 0.6)]],
         boughs=[[(-4, -7.0, 5.2, 1.9), (-7.4, -8.8, 9.6, 1.1), (-11.0, -9.6, 11.8, 0.5)]], heaps=[(4, 1.0, 12, 2.8, 1.6, 3), (-16, 0.8, 9, 2.4, 1.0, 4)]),
    dict(trunk=[(-21, -3.6, 3.0, 2.6), (-11, -5.6, 3.8, 3.2), (0, -6.4, 4.4, 3.3), (9, -7.4, 4.0, 2.5), (18, -9.4, 3.4, 1.7), (24, -10.6, 3.2, 0.8)],
         roots=[[(2, -6.2, 4.2, 2.6), (10, -3.2, 3.2, 1.9), (18, -0.8, 2.0, 1.1), (23, 0.6, 1.2, 0.5)]],
         boughs=[[(-9, -5.8, 4.8, 2.0), (-12.0, -7.8, 9.2, 1.2), (-15.6, -8.6, 11.8, 0.5)], [(9, -7.4, 4.8, 1.6), (12.6, -8.6, 9.0, 0.9), (13.0, -9.2, 12.2, 0.4)]], heaps=[(-12, 1.0, 11, 2.8, 1.8, 5), (10, 1.4, 8, 2.2, 1.0, 6)]),
]


def driftwood(seed=0, shape=0):
    """10. A tree the sea has brought and bleached: its trunk bent, lying on its side, and what is left of its roots standing up at one end like a hand. `shape`: the one the owner saw, or one of two more."""
    if shape > 0: return bleached(seed, **TRUNKS[shape - 1])
    trunk = [(-15, -5.4, 4.6, 3.9), (-4, -7.0, 4.2, 3.5), (9, -6.4, 3.4, 2.9), (19, -4.4, 2.8, 2.2), (27, -3.2, 2.4, 1.3)]
    roots = [[(-15, -5.4, 5.0, 3.0), (-18, -6.4, 9.6, 1.7), (-17.4, -6.8, 14.6, 0.9), (-15.4, -7.0, 17.4, 0.45)], [(-15.5, -5.2, 5.0, 3.0), (-21.5, -6.4, 8.4, 1.6), (-25.2, -7.0, 12.4, 0.8), (-26.0, -7.2, 14.6, 0.4)], [(-15.5, -5.0, 4.4, 2.8), (-23, -4.4, 4.4, 1.5), (-28.6, -3.4, 5.6, 0.7), (-30.8, -3.0, 7.4, 0.4)],
             [(-15.5, -4.6, 3.6, 2.6), (-21.4, -1.8, 1.8, 1.5), (-26.6, 0.4, 0.9, 0.7)], [(-14.5, -5.0, 4.0, 2.6), (-16.2, -0.6, 3.0, 1.4), (-18.6, 2.6, 1.0, 0.7)], [(-14, -6.4, 5.4, 2.6), (-12.6, -8.6, 10.4, 1.3), (-10.2, -9.4, 13.4, 0.5)]]
    boughs = [[(6, -6.6, 4.6, 2.2), (9.4, -9.0, 9.0, 1.4), (12.6, -10.2, 11.6, 0.6)], [(17, -4.6, 3.6, 1.6), (20.4, -2.0, 5.6, 0.9), (22.6, -1.0, 7.0, 0.45)]]
    return bleached(seed, trunk, roots, boughs, [(-6, 1.0, 12, 2.6, 1.4, 1), (14, 0.8, 9, 2.4, 1.0, 2)])


def bleached(seed, trunk, roots, boughs, heaps):
    def skin(x, y, z):
        q = (x, y, z); d = So.limbs(q, trunk, 1.8)
        for r in roots: d = So.join(d, So.limbs(q, r, 1.0), 1.7)
        for r in boughs: d = So.join(d, So.limbs(q, r, 1.0), 1.4)
        return d
    def grain(x, y, z, n):
        a = (y - z) * 1.5 + 1.2 * np.sin(x * 0.16); g = field(x * 0.16 + 40 + seed, a + 60, 1.5, 7 + seed); knot = np.hypot((x + 2) * 0.8, (y - z) + 11.0); return 0.2 + np.where(g > 0.66, 0.8, 0) - np.where(g < 0.32, 1.1, 0) - np.where((knot < 2.0) & (knot > 1.0), 1.4, 0)
    s = So.seen(skin, 76, 16, 7, 22, BLEACH, grain, base=1.0, sun=3.0, fill=1.5, close=1.2); s.heaps = heaps; return s


CRAB_TONES = dict(a="#ffd0a4", b="#fb9f70", c="#ea7350", d="#c04a40", e="#7f2734", w="#fffaf0", k="#241a28")
CRABS = [
    ["..bb...........bb..", ".bccb..w...w..bccb.", ".c.dc..k...k..cd.c.", ".c..d..c...c..d..c.", "..ccd.cbbbbbc.dcc..", "...ddcbaaabbbcdd...", "..e.dcbaabbbbcd.e..", ".e.edcbbbbbbccde.e.", ".e.e.ddcccccdd.e.e.", "e..e..eedddee..e..e", "e...e.........e...e"],
    # its claws up as high as they go: it means it
    ["..b.b.........b.b..", ".bc.cb.......bc.cb.", ".bcccb.w...w.bcccb.", "..cdc..k...k..cdc..", "...cd..c...c..dc...", "...dd.cbbbbbc.dd...", "....dcbaaabbbcd....", "..e.dcbaabbbbcd.e..", ".e.edcbbbbbbccde.e.", ".e.e.ddcccccdd.e.e.", "e..e..eedddee..e..e", "e...e.........e...e"],
    ["...................", "..bb...w...w...bb..", ".bccb..k...k..bccb.", ".c.dc..c...c..cd.c.", ".cccd.cbbbbbc.dccc.", "...ddcbaaabbbcdd...", "..e.dcbaabbbbcd.e..", "..e.dcbbbbbbccd.e..", ".e.e.ddcccccdd.e.e.", ".e.e..eedddee..e.e.", "..e.e.........e.e.."],
]


def crab(step=0):
    """11. A shore crab, larger than the hidden beach's: a broad shell, six legs, its claws held before it, its eyes on stalks. Two steps of its run."""
    from glade import cast
    import lively; s = lively.drawn(CRABS[(0, 2, 1)[step]], CRAB_TONES); s.heaps = []; s.cast = cast(s) > 0.2; return s


# ------------------------------------------------------------------------------------------------------------ the gulls

WHITE = ramp("#8f9ab0", "#b4bdcc", "#d4dae2", "#eaeef1", "#f8faf9", "#ffffff", "#ffffff")
MANTLE = ramp("#4d5a72", "#66748c", "#8390a4", "#9facbc", "#bac5d0", "#d4dce2", "#eef2f4")


def gull(look="stands", west=False):
    """A gull on its feet: white, a grey back, black at the ends of its wings, a yellow bill. `look`: it stands, looks behind it, throws up its head and calls, bows it to what it has found, or walks (two steps)."""
    dip = look == "pecks"; m = -1 if west else 1; hx, hz = {"pecks": (8.6, 4.0), "looks": (4.0, 12.6), "calls": (5.4, 13.0), "step a": (5.4, 12.2), "step b": (5.2, 12.5)}.get(look, (4.9, 12.4)); legs = {"step a": (-2.2, 3.2), "step b": (0.6, 1.6)}.get(look, (-0.2, 1.8))
    def skin(x, y, z):
        q = (x * m, y, z); body = So.join(So.egg(q, (-0.6, -4, 6.9), (5.0, 3.0, 2.9)), So.limb(q, (-4.0, -4, 7.0, 2.0), (-9.6, -4.2, 6.6, 0.7)), 1.6); neck = So.limb(q, (2.6, -4, 8.2, 2.3), (hx, -4, hz, 2.0)); return So.join(body, neck, 1.6)
    def dress(x, y, z, n):
        a = x * m; wing = (z > 6.4 + 0.22 * a + 0.0 * y) & (a < 2.4) & (a > -7.2); tip = (a < -5.6) & (z > 5.8) & (y > -9); return np.where(tip, -3.2, np.where(wing, 0.2, 0.5)), np.where(wing | tip, 1, 0)
    s = So.seen(skin, 34, 12, 6, 20, [WHITE, MANTLE], dress, base=1.6, sun=2.5, fill=1.5, close=0.9)
    def dot(x, z, c, y=-2.0): i, j = int(math.floor(y - z)) + s.oy, int(math.floor(x * m)) + s.ox; s.on[i, j] = True; s.rgb[i, j] = np.array([int(c[k:k + 2], 16) for k in (1, 3, 5)], F)
    if look == "looks":
        for k in range(3): dot(hx - 2.9 - k, hz - 0.2, "#f2b52e" if k < 2 else "#e0762a", -4)
        dot(hx - 1.4, hz + 0.6, "#2c2f3a", -3.0)
    elif look == "calls":
        for k in range(3): dot(hx + 1.6 + k, hz + 0.9 + 0.6 * k, "#f2b52e", -4)
        for k in range(2): dot(hx + 2.0 + k, hz - 0.6 + 0.2 * k, "#e0762a", -4)
        dot(hx + 0.5, hz + 1.0, "#2c2f3a", -3.0)
    else:
        for k in range(3): dot(hx + (1.2 + 0.5 * k if dip else 1.9 + k), hz - (2.0 + k if dip else 0.2), "#f2b52e" if k < 2 else "#e0762a", -4)
        dot(hx + 0.7, hz + 0.6, "#2c2f3a", -3.0)
    for k in range(4): dot(legs[0] + (0.25 * (3 - k) if look == "step a" else 0), k + 0.2, "#e58a5a", -2.6); dot(legs[1] - (0.3 * (3 - k) if look == "step a" else 0), k + 0.2, "#c96f48", -4.6)
    dot(legs[0] + 1.0, 0.2, "#e58a5a", -2.6); dot(legs[1] + 1.0, 0.2, "#c96f48", -4.6); s.heaps = []; return s


def gull_flying(heading=0, beat=0.15, glide=False):
    """And on the wing, by the model the game's birds were made with (look_birds_3d.py): the picture, its foot under its middle, and where its shadow falls for a height."""
    import look_birds_3d as B
    B.SHAPES["gull"] = dict(body=(5.0, 2.1, 1.9), head=1.8, beak=1.7, wing=12.0, chord=3.2, tail=3.6, tailw=2.0)
    m = B.Model("gull", dict(H="#f4f6f6", T="#fbfcfb", U="#eef1f2", B="#a9b5c2", W="#a4b0be", A="#f2f4f4", K="#f2b52e", X="#c4ced8")); m.tones["flight"] = [np.array(c, float) for c in ((44, 48, 60), (70, 76, 90), (112, 120, 134))]
    rgb, on, (ax, ay) = m.draw(heading, beat, glide=glide); s = Sheet(on.shape[1], on.shape[0], ax, ay); s.on[:] = on; s.rgb[:] = rgb; s.cast = None; s.heaps = []; s.shadow = m.shadow; return s


# ------------------------------------------------------------------------------------------------------------ setting them down

# ------------------------------------------------------------------------------------------------------------ the sand against a thing, and a thing set down

SANDS = np.array([[int(c[i:i + 2], 16) for i in (1, 3, 5)] for c in ("#a98058", "#bc9163", "#cda270", "#dab17d", "#e6c28e", "#f1d5a4")], F)               # the strand's own sand (Palette.Sand), from its troughs to its crests
IN_SHADE = np.array([0.66, 0.63, 0.72], F)


def upright(s, foot):
    """The shadow of a flat thing that stands up: its own outline laid over on the ground, holes and all. `foot` the row it stands on."""
    h, w = s.on.shape; H, W = h + int(SOUTH * foot) + 4, w + int(EAST * foot) + 4; c = np.zeros((H, W), bool)
    for j, i in zip(*np.nonzero(s.on)):
        z = foot - j
        if z < 0: c[min(j, H - 1), i] = True; continue
        for q in (0, 0.34, 0.67): c[min(max(int(round(foot + SOUTH * (z + q) - 0.5)), 0), H - 1), min(max(int(round(i + EAST * (z + q))), 0), W - 1)] = True
    P = np.pad(c, 1); n = P[:-2, 1:-1].astype(int) + P[2:, 1:-1] + P[1:-1, :-2] + P[1:-1, 2:]; return c | (n >= 3)


def heights(heaps, gx, gy):
    high = np.zeros(gx.shape, F)
    for (a, b, rx, ry, h, seed) in heaps: high = np.maximum(high, h * np.clip(1 - ((gx - a) / rx) ** 2 - ((gy - b) / ry) ** 2 - 0.55 * (field(gx + 60, gy * 1.4 + 60, 3.6, 40 + seed) - 0.5), 0, 1) ** 0.75)
    return high


def mound(heaps, w, h, ox, oy, front):
    """The sand of some heaps in the sand's own tones, before a thing (`front`) or behind it, light where it rises toward the sun: a sheet with its origin at (ox, oy)."""
    s = Sheet(w, h, ox, oy); s.on[:] = False; ys, xs = np.arange(-14, 12).astype(F), (np.arange(w) - ox).astype(F); gx, gy = np.meshgrid(xs, ys); H = heights(heaps, gx, gy)
    lit = (heights(heaps, gx + 1, gy) - H) * 0.75 + (heights(heaps, gx, gy + 1) - H) * 0.42; T = 3.0 + np.select([lit > 0.70, lit > 0.16, lit < -0.95, lit < -0.42], [1.6, 1.0, -1.6, -1.0], 0.0); T = np.where((np.sin(gy * 2.1 + 0.35 * np.sin(gx * 0.45)) > 0.86) & (np.abs(lit) < 0.3), T - 1, T)
    for i in range(w):
        last = None
        for q, y in enumerate(ys):
            if (y > 0) != front: continue
            z = H[q, i]
            if z < 0.42 or (z < 0.9 and field(xs[i] + 90, y * 2.0 + 90, 1.6, 77) > 0.62): last = None; continue             # (its hem runs out into the sand round it)
            r, k = int(round(y - z)) + oy, int(np.clip(round(T[q, i]), 0, 5))
            for rr in range(r if last is None else min(last + 1, r), r + 1):
                if 0 <= rr < h: s.on[rr, i] = True; s.rgb[rr, i] = SANDS[k]
            last = r
        r = np.nonzero(s.on[:, i])[0]                                                                                        # its crest, where it meets the thing, catches the light
        if front and len(r) and field(np.float32(i * 0.7 + 30), np.float32(9.0), 1.4, 5) > 0.30 and int(np.argmin(np.abs(SANDS - s.rgb[r[0], i]).sum(1))) >= 2: s.rgb[r[0], i] = SANDS[4]
    return s


def dressed(s):
    """A thing with the sand that lies against it (`heaps`): what of that is behind it (`back`), then itself and what is before it as one picture, and its shadow, which lies on the sand before it too."""
    pad = 6; w, h = s.on.shape[1] + 2 * pad, s.on.shape[0] + pad; o = Sheet(w, h, s.ox + pad, s.oy); o.on[:] = False; o.on[:s.on.shape[0], pad:pad + s.on.shape[1]] = s.on; o.rgb[:s.on.shape[0], pad:pad + s.on.shape[1]] = s.rgb; o.heaps = []; o.cast = None; o.back = None; c = s.cast
    if c is not None: o.cast = np.zeros((c.shape[0], c.shape[1] + 2 * pad), bool); o.cast[:, pad:pad + c.shape[1]] = c
    if not s.heaps: return o
    f = mound(s.heaps, w, h, o.ox, o.oy, True); o.back = mound(s.heaps, w, h, o.ox, o.oy, False); own = o.on.copy(); lies = np.zeros_like(own)
    if getattr(s, "lies", None) is not None: lies[:s.on.shape[0], pad:pad + s.on.shape[1]] = s.lies                                                  # (what of it lies on top of that sand: a rope's end)
    for i in range(w):                                                                                                                              # under the sand nothing is seen
        r = np.nonzero(f.on[:, i])[0]
        if len(r): o.on[r[0]:, i] &= lies[r[0]:, i]
    if o.cast is not None: ch, cw = min(o.cast.shape[0], h), min(o.cast.shape[1], w); sh = np.zeros((h, w), bool); sh[:ch, :cw] = o.cast[:ch, :cw]; q = f.on & sh; f.rgb[q] = np.round(f.rgb[q] * IN_SHADE)
    q = f.on & ~(lies & own); o.on |= f.on; o.rgb[q] = f.rgb[q]; return o


def set_down(img, s, x, y, light=(1.0, 1.0, 1.0), up=0, water=False):
    """A thing set on the game's own ground with its foot at (x, y), as the game does it: the sand behind it, its shadow, itself and the sand before it; or sunk, seen through the water."""
    o = dressed(s) if not water else s; a, b = x - o.ox, y - o.oy - up; H, W = img.shape[:2]
    def inside(j, i): q = (j + b >= 0) & (j + b < H) & (i + a >= 0) & (i + a < W); return j[q], i[q]
    if not water and o.back is not None: j, i = inside(*np.nonzero(o.back.on)); img[j + b, i + a] = o.back.rgb[j, i]
    if not water and o.cast is not None: j, i = inside(*np.nonzero(o.cast)); img[j + b, i + a] *= IN_SHADE
    j, i = inside(*np.nonzero(o.on)); c = o.rgb[j, i] * np.array(light, F); img[j + b, i + a] = img[j + b, i + a] * 0.42 + (c * np.array([0.62, 0.86, 0.88], F) + np.array([10, 30, 30], F)) * 0.58 if water else c


# ------------------------------------------------------------------------------------------------------------ the two pictures

def sheets(out):
    from PIL import Image, ImageDraw, ImageFont
    B = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"; R = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
    base = np.asarray(Image.open(os.path.join(HERE, "stages", "beach.png")).convert("RGB")).astype(F)
    img = base.copy()
    def flying(img, hd, bt, x, y, up):
        g = gull_flying(hd, bt)
        for (a, b) in g.shadow(up):
            j, i = y + b, x + a
            if 0 <= j < img.shape[0] and 0 <= i < img.shape[1]: img[j, i] *= np.array([0.72, 0.74, 0.80], F)
        set_down(img, g, x, y - up)
    on_sand = [(4, cross(), 232, 54), (10, driftwood(), 198, 98), (7, floats(), 306, 62), (8, boat(), 440, 112), (1, chest(), 262, 104), (9, anchor(), 322, 122), (6, conch(), 210, 146), (2, cask(), 148, 176), (3, bottle(), 88, 196), (11, crab(), 292, 140)]
    for n, s, x, y in sorted(on_sand, key=lambda q: q[3]): set_down(img, s, x, y)
    c = clam("royal"); set_down(img, c, 190, 274); lit(img, c, 190, 274, 0.8, 1.0); set_down(img, clam("coral", 0.0), 98, 246); set_down(img, chest(), 402, 282, water=True)
    set_down(img, gull(), 291, 211); set_down(img, gull(west=True), 392, 160 - 6); set_down(img, gull("pecks"), 176, 198 - 4)
    flying(img, 200, 0.24, 372, 262, 34); flying(img, 160, 0.27, 452, 236, 40)
    K = 3
    im = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((512 * K, 320 * K), 0); d = ImageDraw.Draw(im); f = ImageFont.truetype(B, 26)
    labels = [(1, 262, 112), (2, 148, 184), (3, 88, 204), (4, 226, 64), (5, 190, 282), (6, 210, 155), (7, 306, 71), (8, 440, 121), (9, 318, 131), (10, 206, 107), (11, 292, 149), (12, 318, 205), (1, 402, 292)]
    for n, x, y in labels:
        X, Y = x * K, y * K + 8; d.ellipse([X - 20, Y - 20, X + 20, Y + 20], fill=(28, 24, 34), outline=(248, 226, 170), width=3); t = str(n); w = d.textlength(t, font=f); d.text((X - w / 2, Y - 16), t, font=f, fill=(255, 244, 214))
    im.save(os.path.join(out, "finds-on-the-beach.png"))

    # each of them close by
    sand = base[60:112, 262:330]
    def ground(w, h):
        t = np.concatenate([sand[16:50, 8:60], sand[16:50, 8:60][:, ::-1]], 1); t = np.concatenate([t, t[::-1]], 0); return np.tile(t, (h // t.shape[0] + 1, w // t.shape[1] + 1, 1))[:h, :w].copy()
    plain = base[96:120, 196:226]
    def smooth_ground(w, h):
        t = np.concatenate([plain, plain[:, ::-1]], 1); t = np.concatenate([t, t[::-1]], 0); return np.tile(t, (h // t.shape[0] + 1, w // t.shape[1] + 1, 1))[:h, :w].copy()
    sea = base[250:282, 210:262]
    def water(w, h):
        t = np.concatenate([sea, sea[:, ::-1]], 1); t = np.concatenate([t, t[::-1]], 0); return np.tile(t, (h // t.shape[0] + 1, w // t.shape[1] + 1, 1))[:h, :w].copy()
    cards = [
        (1, "Sea chest", "Rare. On the sand, or sunk.", lambda g: (set_down(g, chest(), 28, 44), set_down(g, chest(True), 68, 44)), 0),
        (2, "Cask", "Food, ale, torches, arrows.", lambda g: set_down(g, cask(), 48, 44), 0),
        (3, "Letter in a bottle", "Puts a cross on your map.", lambda g: set_down(g, bottle(), 46, 40), 0),
        (4, "The cross", "Dig here: the best chest of all.", lambda g: set_down(g, cross(), 52, 46), 0),
        (5, "Clam", "Opens now and then. A pearl.", lambda g: (set_down(g, clam("coral"), 26, 46), lit(g, clam("coral"), 26, 46, 0.8, 1.0), set_down(g, clam("royal"), 70, 46), lit(g, clam("royal"), 70, 46, 1.6, 1.0)), 1),
        (6, "Great shell", "A horn you can blow.", lambda g: set_down(g, conch(), 46, 42), 0),
        (7, "Net and glass floats", "Lamps for your house, 3 colours.", lambda g: set_down(g, floats(), 46, 44), 0),
        (8, "Old boat", "Parts for a boat of your own.", lambda g: set_down(g, boat(), 49, 47), 0),
        (9, "Anchor", "Good iron. For your boat too.", lambda g: set_down(g, anchor(), 48, 48), 0),
        (10, "Driftwood", "A pale wood to build with.", lambda g: set_down(g, driftwood(), 52, 40), 0),
        (11, "Crab", "Runs away sideways. Just life.", lambda g: (set_down(g, crab(), 30, 40), set_down(g, crab(1), 66, 42)), 0),
        (12, "Gulls", "Sit on the rocks, fly up near you.", lambda g: (set_down(g, gull(), 24, 46), set_down(g, gull("pecks"), 50, 47), flying(g, 180, 0.24, 78, 42, 14)), 0),
    ]
    CW, CH, k = 98, 56, 5; pad = 18; tw, th = CW * k, CH * k + 96; cols = 2; rows = (len(cards) + 1) // 2
    W, H = cols * tw + (cols + 1) * pad, rows * (th + pad) + pad
    sheet = Image.new("RGB", (W, H), (22, 19, 28)); d = ImageDraw.Draw(sheet); f1, f2, f3 = ImageFont.truetype(B, 28), ImageFont.truetype(R, 24), ImageFont.truetype(B, 26)
    for q, (n, name, says, put, wet) in enumerate(cards):
        g = water(CW, CH) if wet else smooth_ground(CW, CH); put(g); x, y = pad + (q % 2) * (tw + pad), pad + (q // 2) * (th + pad)
        sheet.paste(Image.fromarray(np.clip(g, 0, 255).astype(np.uint8)).resize((tw, CH * k), 0), (x, y))
        d.rectangle([x, y + CH * k, x + tw - 1, y + th - 1], fill=(38, 33, 46)); d.ellipse([x + 10, y + 10, x + 54, y + 54], fill=(28, 24, 34), outline=(248, 226, 170), width=3); t = str(n); w = d.textlength(t, font=f3); d.text((x + 32 - w / 2, y + 16), t, font=f3, fill=(255, 244, 214))
        d.text((x + 14, y + CH * k + 10), name, font=f1, fill=(255, 236, 190)); d.text((x + 14, y + CH * k + 50), says, font=f2, fill=(222, 214, 226))
    sheet.save(os.path.join(out, "finds-close-by.png")); print("written: finds-on-the-beach.png and finds-close-by.png")


if __name__ == "__main__": sheets(sys.argv[1])
