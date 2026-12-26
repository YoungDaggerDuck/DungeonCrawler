# What stands in the tea house of the Blushgrove, third round (the owner, 23 December 2026: "think more top-down and 3D look for everything! Also, think cozy, lively, warm interiors! Think nice tiles and blocks! ... And drop the frog. More like old man NPC vibe"). Each thing is a solid
# built with block.py, so that one looks down on it: its top, then its front, lit from the upper left, one part shading another. The house, its walls, its tiles and who lives in it are in teahouse.py.
#
#   python3 -W ignore tools/mockups/tearoom.py out.png

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import DEEP, F, Vox, bands, field, h, lumps, mix, ramp, specks, together, weave, wood  # noqa: E402,F401
from kit import Sheet  # noqa: E402

# Colours, seven tones each: their darks go to plum, their lights to gold, and none is near black.
CEDAR = ramp("#3e2229", "#5c3331", "#7a4739", "#985e46", "#b57854", "#d1976b", "#edc194")
HONEY = ramp("#452a24", "#68412c", "#8a5c35", "#aa7a43", "#c89855", "#e2b871", "#f8db9b")
WALNUT = ramp("#35262e", "#48302f", "#5e3e38", "#775043", "#926852", "#ad8567", "#cca987")
PALE = ramp("#5f4337", "#815e47", "#a37c5b", "#c19c73", "#dbbb8e", "#f0d8ac", "#fef2cf")
LACQUER = ramp("#4a1a2c", "#6e2131", "#9a2f37", "#c34540", "#df6651", "#f39070", "#ffc49e")
ROSE = ramp("#70304c", "#964460", "#bb5d76", "#da7e90", "#efa1ab", "#fbc7c9", "#ffe7e3")
CREAM = ramp("#80686c", "#a48a86", "#c5ac9c", "#dec9b2", "#f0e0c7", "#fbf1dc", "#fffbf2")
INDIGO = ramp("#282c54", "#363f6e", "#48578a", "#6076a8", "#8199c4", "#aabfdc", "#d8e4f2")
TEAL = ramp("#1b3f45", "#275a60", "#397b7b", "#549d95", "#7bbeae", "#aadbc8", "#daf5e4")
MUSTARD = ramp("#5f3722", "#8a5325", "#b6752b", "#d99c3b", "#f1c057", "#fcdd87", "#fff3c1")
STONE = ramp("#3b374d", "#554f66", "#716a80", "#908899", "#aea6b3", "#cdc6cc", "#ebe6e4")
CLAY = ramp("#4a3331", "#6b493f", "#8d634f", "#ae8163", "#cb9f7c", "#e3c09c", "#f7e1c4")
IRON = ramp("#2b293a", "#3b384c", "#4f4c62", "#67647b", "#858298", "#aaa8b9", "#d6d5de")
BRASS = ramp("#52301f", "#7f4d22", "#ae722a", "#d79c38", "#f1c152", "#fbe187", "#fff7c8")
PAPERLIT = ramp("#8c3f2f", "#ba633c", "#e08d4c", "#f7b466", "#fdd287", "#ffe7ab", "#fff7d8")
FIRE = ramp("#5a1c24", "#8f2c22", "#cf4a1e", "#f27a22", "#ffae3e", "#ffd86c", "#fff6c0")
LEAF = ramp("#1f4636", "#2b5e40", "#3f7c48", "#5d9c50", "#86bb5c", "#b4d876", "#e0f0a4")
STRAW = ramp("#5c4230", "#7f5f3c", "#a38049", "#c39f5a", "#dbbd74", "#eed898", "#fdf1c6")
ORANGE = ramp("#7c3420", "#a84c1e", "#d26a22", "#ef8a30", "#ffab4c", "#ffca7c", "#ffe8b8")
MADDER = ramp("#4c2030", "#6c2d38", "#8c3f42", "#a9544c", "#c3705c", "#dc977a", "#f3c8a6")
BLOOM = ramp("#a04468", "#c25c80", "#e07a98", "#f49cb0", "#ffc0ca", "#ffdcde", "#fff4f0")


# ------------------------------------------------------------------------------------------------------------ small things, set down in whatever is being built

def cup(v, x, y, z, tones=CREAM, tea=LEAF, r=2.5): v.add(v.turned(x, y, [(z, r * 0.6), (z + 1.2, r * 0.95), (z + 3.2, r)]), tones, soft=0.8, flat=True, tone=0.3); v.add(v.cyl(x, y, r - 0.9, z + 2.2, z + 3.3), tea, tone=-0.6)


def bowl(v, x, y, z, r=5.0, tones=INDIGO, fill=None, high=3.4): v.add(v.turned(x, y, [(z, r * 0.55), (z + high * 0.5, r * 0.9), (z + high, r)]), tones, soft=0.9, flat=True); v.add(v.cyl(x, y, r - 1.2, z + high - 1, z + high + 0.1), fill or tones, tone=-0.9)


def teapot(v, x, y, z, tones=TEAL, k=1.0, side=1):
    """A round pot with its lid and knob, a spout to one side, a handle of cane over it."""
    v.add(v.tube([(x + side * 4 * k, y + 1, z + 2.6 * k), (x + side * 7 * k, y + 1.4, z + 4.4 * k), (x + side * 8.6 * k, y + 1.4, z + 6.8 * k)], 1.25 * k), tones, soft=0.8, tone=0.2); v.add(v.ball(x, y, z + 3.6 * k, 5.4 * k, 4.4 * k, 3.9 * k, 2.3), tones, soft=1.5); v.add(v.cyl(x, y, 3.2 * k, z + 6.6 * k, z + 7.8 * k), tones, soft=0.6, flat=True, tone=0.5); v.add(v.ball(x, y, z + 8.6 * k, 1.2 * k), BRASS, soft=0.6)
    a = np.linspace(0.25, np.pi - 0.25, 9); v.add(v.tube([(x + 5.2 * k * np.cos(q), y - 0.4, z + 5.6 * k + 6.6 * k * np.sin(q)) for q in a], 0.72), STRAW, tone=0.4)


def jar(v, x, y, z, r=3.4, high=7.0, tones=TEAL, label=True, lid=PALE):
    lab = (lambda X, Y, Z, top: np.where((np.abs(X - x) < r * 0.55) & (np.abs(Z - z - high * 0.45) < 1.3) & ~top, 9.0, 0)) if label else None; v.add(v.turned(x, y, [(z, r * 0.8), (z + high * 0.35, r), (z + high * 0.75, r * 0.96), (z + high, r * 0.7)]), tones, soft=1.1, flat=True); 
    if label: v.add(v.turned(x, y, [(z, r * 0.8), (z + high * 0.35, r + 0.3), (z + high * 0.75, r * 0.96 + 0.3), (z + high, r * 0.7)]) & (np.abs(v.X - x) < r * 0.6) & (np.abs(v.Z - z - high * 0.42) < 1.4) & (v.Y > y), CREAM, tone=0.8)
    if lid is not None: v.add(v.cyl(x, y, r * 0.82, z + high, z + high + 1.6), lid, soft=0.5, flat=True, tone=0.3)


def oranges(v, x, y, z, r=5.4, tones=INDIGO):
    bowl(v, x, y, z, r, tones, WALNUT); q = 2.5
    for dx, dy, dz in ((-2.6, -1.4, 3.6), (2.6, -1.6, 3.6), (0, 1.0, 3.8), (0, -0.6, 6.8)): v.add(v.ball(x + dx, y + dy, z + dz, q, q * 0.9, q), ORANGE, soft=1.0, tone=-0.1)
    v.add(v.ball(x + 0.6, y - 1.0, z + 9.4, 1.4, 1.1, 0.8), LEAF, tone=0.6)


def dango(v, x, y, z, n=2):
    """Dumplings on their sticks, rose, white and green, on a plate."""
    v.add(v.cyl(x, y, 7.4, z, z + 1.2, ry=2.4 + 1.9 * n), CREAM, soft=0.5, flat=True, tone=-0.3)
    for j in range(n):
        yy = y + (j - (n - 1) / 2) * 4.2; v.add(v.tube([(x - 6, yy, z + 2.4), (x + 7.4, yy, z + 2.4)], 0.6), HONEY, tone=0.8)
        for k, r in enumerate((ROSE, CREAM, LEAF)): v.add(v.ball(x - 3.6 + 4.0 * k, yy, z + 2.8, 2.2, 2.0, 2.1), r, soft=0.9, tone=(0.4, 0.5, 0.9)[k])


def books(v, x, y, z, n=3, seed=0):
    for k in range(n): t = (INDIGO, LACQUER, TEAL, MUSTARD, ROSE)[int(5 * h(k, 1, seed))]; dx = 1.6 * (h(k, 2, seed) - 0.5); v.add(v.box(x - 4 + dx, x + 4 + dx, y - 5.4, y, z + 2 * k, z + 2 * k + 2), t); v.add(v.box(x - 3.4 + dx, x + 4.2 + dx, y - 5, y - 0.8, z + 2 * k + 0.4, z + 2 * k + 1.4) & (v.X > x + 3 + dx), CREAM)


def candle(v, x, y, z): v.add(v.cyl(x, y, 2.6, z, z + 1), BRASS, flat=True, soft=0.5); v.add(v.cyl(x, y, 1.1, z + 1, z + 5), CREAM, tone=0.6); v.add(v.ball(x, y, z + 6.6, 1.0, 0.9, 1.8), FIRE, shine=1, tone=1.6)


def bonsai(v, x, y, z, seed=0, pink=False):
    """A little old tree in a dish."""
    v.add(v.box(x - 6, x + 6, y - 4, y + 3, z, z + 3), INDIGO, tone=0.1); v.add(v.box(x - 5, x + 5, y - 3, y + 2, z + 2, z + 3.2), LEAF, tone=-0.9); v.add(v.tube([(x + 0.6, y, z + 3, 1.6), (x + 2, y, z + 6, 1.3), (x - 1.4, y - 0.4, z + 9, 1.1), (x + 1, y - 0.6, z + 12, 0.8)]), WALNUT, soft=0.6, tone=0.6); t = lambda X, Y, Z, top: 1.7 * (specks(np.round(X).astype(int), np.round(Y - Z).astype(int), 4 + seed) - 0.5)
    for dx, dy, dz, rx, rz in ((-5, 0, 9.6, 4.4, 2.6), (5, 0.6, 9, 4.0, 2.4), (0.6, -0.6, 13.6, 5.2, 3.0)): v.add(v.ball(x + dx, y + dy, z + dz, rx, rx * 0.8, rz), BLOOM if pink else LEAF, soft=1.2, tex=t)


def clock(v, x, y, z):
    v.add(v.box(x - 4.5, x + 4.5, y - 4, y, z, z + 10), CEDAR, tone=0.2); v.add((np.abs(v.X - x) < 5.5 - np.maximum(v.Z - z - 10, 0) * 1.3) & (v.Y > y - 5) & (v.Y < y + 0.6) & (v.Z > z + 10) & (v.Z < z + 14), CEDAR, tone=0.7); m = (np.hypot(v.X - x, v.Z - z - 6) < 3.2) & (v.Y > y - 1) & (v.Y < y + 0.2)
    v.add(m, CREAM, tone=2.2, tex=lambda X, Y, Z, top: np.where((np.abs(X - x) < 0.6) & (Z > z + 5.6) | (np.abs(Z - z - 6) < 0.6) & (X > x - 0.4), -4.6, 0))


def cabbage(v, x, y, z):
    """A head of cabbage among its outer leaves."""
    for k in range(6): a = k * 1.047 + 0.3; v.add(v.ball(x + 3.0 * np.cos(a), y + 2.3 * np.sin(a), z + 1.2 + 0.5 * (np.sin(a) < 0), 2.5, 2.1, 1.1), LEAF, soft=0.7, tone=0.1 + 0.5 * (k % 2))
    v.add(v.ball(x, y - 0.4, z + 2.4, 2.9, 2.5, 2.4), LEAF, soft=1.0, tone=1.3, tex=lambda X, Y, Z, top: -1.3 * (np.abs(X - x - 0.4 * (Y - y)) < 0.55) + 0.2)


def carrot(v, x, y, z, a=0.3): c, s = np.cos(a), np.sin(a); v.add(v.tube([(x - 3.4 * c, y - 3.4 * s, z + 1.2, 0.7), (x + 1.6 * c, y + 1.6 * s, z + 1.4, 1.5)]), ORANGE, soft=0.6); v.add(v.tube([(x + 2.4 * c, y + 2.4 * s, z + 1.6, 1.2), (x + 5.2 * c, y + 5.2 * s, z + 1.8, 0.9)]), LEAF, tone=0.9)


# ------------------------------------------------------------------------------------------------------------ what stands along the walls

def tiled(size=5, a=0.0, b=-1.0, seed=0):
    """Small glazed tiles: a dark joint, a bright corner to each."""
    def tex(x, y, z, top): u, v = x + 200, np.where(top, y, -z) + 200; i, j = np.floor(u / size), np.floor(v / size); p, q = np.mod(u, size), np.mod(v, size); t = np.where((i + j) % 2 == 0, a, b) + 0.5 * (specks(i.astype(int), j.astype(int), seed) - 0.5); t = np.where((p < 1.2) & (q < 1.2) | (p < 2.2) & (q < 1.2), t + 1.2, t); return np.where((p >= size - 1) | (q >= size - 1), -1.9, t)
    return tex


def stove(t=0.0):
    """The stove: of brick under small glazed tiles, rounded at its corners; an iron pot under a wooden lid and a pan of soup on it, a mouth where the fire is, a pipe that goes up behind."""
    v = Vox(46, 26, 44, front=3); v.add(v.cyl(12, -17.5, 2.6, 12, 40), IRON, soft=0.9, flat=True, tex=bands((20, 30, 38), 0.9, 1.1)); v.add(v.box(-17, 17, -20, 0, 0, 12.5, 3.2), CREAM, soft=1.0, tex=lambda x, y, z, top: np.where(z < 2.4, -1.6, tiled(5, 0.2, -0.7, 3)(x, y, z, top))); v.add(v.box(-17.6, 17.6, -20.6, 0.8, 11, 13.4, 2.4), TEAL, soft=0.7, tone=-0.2)
    m = (np.abs(v.X + 1) < 6) & (v.Z > 1) & (v.Z < 7.4 + 1.8 * np.sqrt(np.clip(1 - ((v.X + 1) / 6) ** 2, 0, 1))) & (v.Y > -4); v.cut(m); v.add((np.abs(v.X + 1) < 7.4) & (v.Z < 8.6 + 1.9 * np.sqrt(np.clip(1 - ((v.X + 1) / 7.4) ** 2, 0, 1))) & (v.Y > -0.9) & (v.Y < 1) & ~m, TEAL, tone=0.2); n = lambda x, y, z, top: 1.6 * (field(x + 50, z * 1.2 - t * 9 + 90, 2.6, 5) - 0.3) + 1.4 - 0.28 * z; v.add((np.abs(v.X + 1) < 6.4) & (v.Z > 0.5) & (v.Z < 9.6) & (v.Y > -5.4) & (v.Y < -3.6), FIRE, shine=1, tex=n)
    for x in (-3.6, 1.6): v.add(v.tube([(x, -3, 1.6), (x + 0.4, 0.6, 1.6)], 1.4), WALNUT, tone=0.6, soft=0.5)
    v.add(v.turned(-8.6, -10, [(13.4, 5.2), (16, 6.6), (19.5, 6.2)]), IRON, soft=1.0, flat=True); v.add(v.cyl(-8.6, -10, 6.4, 19.5, 21.2), PALE, soft=0.5, flat=True, tex=lambda x, y, z, top: np.where(top & (np.mod(x + 60, 4) < 1), -1.1, 0)); v.add(v.box(-11.6, -5.6, -11, -9, 21, 23), WALNUT, tone=0.8)
    v.add(v.turned(5.2, -9.4, [(13.4, 5.0), (15.4, 6.2), (18.2, 6.6)]), LACQUER, soft=0.9, flat=True, tone=-0.1); v.add(v.cyl(5.2, -9.4, 5.2, 16.8, 18.3), MUSTARD, tone=-0.2, tex=lambda x, y, z, top: 1.2 * (specks(np.round(x).astype(int) // 2, np.round(y).astype(int), int(t * 4) + 6) > 0.86)); v.add(v.tube([(10.4, -7.6, 18), (16, -4.6, 19.4)], 1.0), WALNUT, tone=1.0); return v.sheet()


def kitchen(w=32):
    """A counter to cook at: cupboards under a pale board; a cutting board with roots on it, a cabbage, bowls one in another."""
    v = Vox(w + 8, 22, 26); a = w / 2; v.add(v.box(-a, a, -14, 0, 0, 10), HONEY, tone=-0.3); v.add(v.box(-a - 0.6, a + 0.6, -14.6, 0.8, 10, 12.4), PALE, tex=wood("x", 5, 4, long=26)); k = max(2, int(w / 11))
    for i in range(k): x0, x1 = -a + 1 + (w - 2) * i / k, -a + 1 + (w - 2) * (i + 1) / k; v.add(v.box(x0 + 0.8, x1 - 0.8, -1, 0.7, 1.6, 9), HONEY, tone=0.3); v.add(v.box((x0 + x1) / 2 - 1, (x0 + x1) / 2 + 1, 0, 1.6, 6.4, 7.6), BRASS, tone=0.8)
    v.add(v.box(-a + 3, -a + 15, -11, -3, 12.4, 13.8), CEDAR, tone=0.6, tex=wood("x", 9, 2, 0.5)); carrot(v, -a + 7.0, -9.4, 13.6, 0.1); carrot(v, -a + 7.6, -7, 13.6, 0.0); carrot(v, -a + 7.0, -4.6, 13.6, -0.1); lf = v.ball(-a + 21, -7.4, 14, 5.0, 3.4, 3.2, 2.4); v.add(lf, HONEY, soft=1.1, tone=0.3, tex=lambda X, Y, Z, top: np.where(np.abs(np.mod(X + 0.6 * Y + 60, 3.4) - 1.7) < 0.55, 1.3, 0) * top); cabbage(v, a - 11, -9.4, 12.4); bowl(v, a - 4.8, -5.6, 12.4, 4.2, INDIGO); bowl(v, a - 4.8, -5.6, 14.4, 3.6, CREAM); return v.sheet()


def shelf(w=48, seed=0):
    """Shelves of tea against the wall: jars in two rows, each of its own glaze, some baskets between."""
    v = Vox(w + 6, 12, 40, front=2); a = w / 2; v.add(v.box(-a, a, -8, -6.6, 0, 17), WALNUT, tex=wood("y", 6, 3)); T = (TEAL, ROSE, CLAY, INDIGO, LEAF, MUSTARD, CREAM, LACQUER)
    for x in (-a, a - 2): v.add(v.box(x, x + 2, -8, 0, 0, 18), CEDAR)
    for z in (0, 8.6, 17): v.add(v.box(-a, a, -8, 0.4, z, z + 1.6), CEDAR, tone=0.5)
    for j, z in enumerate((1.6, 10.2)):
        x = -a + 6
        while x < a - 4:
            k = h(int(x), j, seed + 5); r = 2.7 + 1.1 * k
            if k > 0.80: v.add(v.box(x - 3, x + 4, -6, -1, z, z + 4.6, 1), STRAW, soft=0.7, tex=weave(1, 1, 1.4)); x += 9.4; continue
            jar(v, x, -3.2, z, r, 4.2 + 1.2 * k, T[int(8 * h(int(x), j, seed + 9))], label=k > 0.3); x += 2 * r + 1.6
    jar(v, -a + 9, -3.6, 18.6, 3.6, 5, TEAL); bonsai(v, a - 11, -3.6, 18.6, 2, pink=True); books(v, 2, -0.8, 18.6, 2, 3); return v.sheet()


def bookcase(w=32, seed=1):
    """Books, floor to top, each a little taller or shorter than the next, some lying; a plant that hangs down, a globe."""
    v = Vox(w + 8, 14, 32, front=2); a = w / 2; v.add(v.box(-a, a, -9, -7.6, 0, 19), WALNUT); T = (INDIGO, LACQUER, TEAL, MUSTARD, ROSE, LEAF, CREAM, CEDAR)
    for x in (-a, a - 2): v.add(v.box(x, x + 2, -9, 0, 0, 20), HONEY)
    for z in (0, 9.4, 19): v.add(v.box(-a, a, -9, 0.4, z, z + 1.6), HONEY, tone=0.4)
    for j, z in enumerate((1.6, 11)):
        x = -a + 2.4
        while x < a - 4.6:
            k = h(int(x * 3), j, seed); bw = 2 + (k > 0.45) + (k > 0.9); hh = 5.0 + 2.0 * h(int(x * 3), j, seed + 1)
            if h(int(x * 3), j, seed + 2) > 0.90 and x < a - 11:
                for q in range(3): v.add(v.box(x, x + 7, -6.4, -1, z + 1.8 * q, z + 1.8 * q + 1.8), T[int(8 * h(q, int(x), seed + 4))])
                x += 7.8; continue
            v.add(v.box(x, x + bw, -6.6, -0.8, z, z + hh), T[int(8 * h(int(x * 3), j, seed + 3))], tone=0.4, tex=lambda X, Y, Z, top, x=x, bw=bw, z=z, hh=hh: np.where(top, 0.4, np.where(X > x + bw - 1, -1.5, np.where(np.abs(Z - z - hh + 1.6) < 0.6, 1.3, 0)))); x += bw + (0.0 if k > 0.12 else 1.2)
    v.add(v.ball(a - 7, -4.4, 25.6, 4.0, 3.6, 4.0), TEAL, soft=1.4, tex=lambda X, Y, Z, top: 1.8 * (field(X + 30, Y - Z + 30, 4, 3) > 0.56)); v.add(v.cyl(a - 7, -4.4, 2.4, 20.6, 22), BRASS, flat=True, soft=0.5)
    v.add(v.turned(-a + 8, -4.4, [(20.6, 2.8), (25.4, 4)]), CLAY, soft=0.9, flat=True)
    for k in range(9): an = k * 0.7; v.add(v.tube([(-a + 8, -4.4, 26, 1.2), (-a + 8 + 5 * np.cos(an), -4.4 + 3.6 * np.sin(an), 28.4, 1.4), (-a + 8 + 7.6 * np.cos(an), -3.6 + 4.6 * np.sin(an), 25.0 - 2 * (k % 3), 1.0)]), LEAF, soft=0.7, tone=0.5 + 0.7 * (k % 2))
    return v.sheet()


def drawers():
    """A chest of small drawers bound with iron; on it a clock, a vase with a branch in flower."""
    v = Vox(42, 20, 42); v.add(v.box(-16, 16, -12, 0, 1.6, 17), CEDAR, tone=-0.2); v.add(v.box(-17, 17, -12.6, 0.8, 16.4, 18.6), CEDAR, tone=0.5, tex=wood("x", 6, 3)); v.add(v.box(-15, 15, -11, -1, 0, 1.6), WALNUT)
    for j, z in enumerate((2.6, 7.4, 12.2)):
        for k in range((2, 2, 3)[j]): n = (2, 2, 3)[j]; x0, x1 = -15 + 30 * k / n, -15 + 30 * (k + 1) / n; v.add(v.box(x0 + 0.6, x1 - 0.6, -1, 0.9, z, z + 4), CEDAR, tone=0.5); v.add(v.box((x0 + x1) / 2 - 1.6, (x0 + x1) / 2 + 1.6, 0, 1.8, z + 1.4, z + 2.4), IRON, tone=1.4)
    clock(v, -8.6, -4, 18.6); v.add(v.turned(7, -6, [(18.6, 2.2), (21, 3.2), (24, 2.6), (26.4, 1.5), (28, 2.0)]), TEAL, soft=0.9)
    P = [((7, -6, 27), (6, -6.4, 32), (2, -7, 36)), ((7, -6, 27), (9.6, -6, 33), (14, -6, 35.6)), ((6.4, -6, 31), (9, -7, 37))]
    for q in P: v.add(v.tube(q, 0.7), WALNUT, tone=0.8)
    for k, (x, y, z) in enumerate(((2, -7, 36.4), (4.6, -6, 34), (6.2, -7, 32), (9, -7, 37.6), (14, -6, 36), (11.4, -6, 34.6), (9.4, -5, 32.6), (0.6, -6, 34))): v.add(v.ball(x, y, z, 1.9, 1.7, 1.7), BLOOM, soft=0.8, tone=0.4 + 0.5 * (k % 2))
    return v.sheet()


# ------------------------------------------------------------------------------------------------------------ in the room

def counter(w=62):
    """The counter where tea is made: broad boards one can lean on, a cloth of indigo across them; the pot, cups that wait, sweets on a stand, jars, a bell."""
    v = Vox(w + 10, 26, 34); a = w / 2; v.add(v.box(-a, a, -14, 0, 0, 11), CEDAR, tone=-0.3); v.add(v.box(-a - 1, a + 1, -16, 1.4, 11, 14), HONEY, tone=0.1, tex=wood("x", 6, 7, long=44)); v.add(v.box(-a, a, -14, 0.8, 0, 1.6), WALNUT)
    n = int(w / 10)
    for i in range(n): x0, x1 = -a + 1 + (w - 2) * i / n, -a + 1 + (w - 2) * (i + 1) / n; v.add(v.box(x0 + 1, x1 - 1, -1, 0.8, 3, 9.8), CEDAR, tone=0.4, tex=lambda X, Y, Z, top: np.where(~top & (np.mod(X + 90, 3) < 1), -0.8, 0))
    v.add(v.box(-9, 9, -16.6, 2.2, 13.4, 14.8) | v.box(-9, 9, 1, 2.4, 6.4, 14.8) & (v.Z > 7.4 + 0.22 * np.abs(v.X)), INDIGO, tone=0.2, tex=lambda X, Y, Z, top: np.where(np.abs(np.abs(X) - 7.4) < 0.7, 1.5, np.where((np.mod(X + 80, 4) < 1) & (np.mod(np.where(top, Y, -Z) + 80, 4) < 1), 1.7, 0)))
    teapot(v, 11.6, -7.6, 14, TEAL, 0.94); cup(v, -5.4, -3.6, 14.8); cup(v, 1.4, -3.2, 14.8, INDIGO); cup(v, -1.8, -8.8, 14.8, CREAM)
    x = -a + 9.4; cy = -7.4; v.add(v.cyl(x, cy, 8.2, 14, 15.6), CREAM, flat=True, soft=0.5, tone=0.4); v.add(v.cyl(x, cy, 6.0, 15.6, 22), HONEY, soft=0.6, flat=True, tone=0.9, tex=lambda X, Y, Z, top: np.where(~top & (np.abs(Z - 18.6) < 0.7), 1.8, 0)); an = np.arctan2((v.Y - cy) / DEEP, v.X - x); v.add(v.cyl(x, cy, 6.3, 20.4, 22.8) | v.cyl(x, cy, 6.4, 18.8, 22) & (np.mod(an * 1.75 + 9.2, 1) < 0.46), ROSE, soft=0.6, flat=True, tone=0.8)        # a cake under rose icing, a piece gone from it
    for k in range(6): q = k * 1.0472 + 0.2; v.add(v.ball(x + 4.1 * np.cos(q), cy + 3.3 * np.sin(q), 23.6, 1.5, 1.3, 1.5), LACQUER, soft=0.7, tone=0.2)
    v.cut((np.abs(an - 1.0) < 0.44) & (v.Z > 15.6) & (np.hypot(v.X - x, v.Y - cy) < 8))
    return v.sheet()


def hearth(t=0.0):
    """
    The hearth, let into the floor: a frame of dark oak one can set a cup on, sand raked in rings, a bed of embers; over it an iron kettle on a stand of three legs, and round it dumplings on sticks that turn brown.
    """
    v = Vox(52, 46, 34, front=4, under=8); fr = v.box(-20, 20, -40, 0, -8, 2.4) & ~v.box(-15, 15, -35, -5, -9, 4); v.add(fr, WALNUT, tone=0.5, tex=lambda x, y, z, top: np.where(top & (np.abs(np.abs(x) - 15.5) < 0.6) & (np.abs(np.abs(y + 20) - 17.5) < 2.6), -1.4, 0) + np.where(top, 0.5 * (specks(np.floor(x / 5).astype(int), np.floor(y).astype(int), 3) - 0.5), 0))
    r = lambda x, y: np.hypot(x, (y + 20) / 0.86); v.add(v.box(-15, 15, -35, -5, -8, -3.6), STONE, tone=1.0, tex=lambda x, y, z, top: np.where(top, 0.9 * ((np.mod(r(x, y), 3.4) < 1.2) & (r(x, y) > 8)) - 0.5 * ((np.mod(r(x, y), 3.4) > 2.2) & (r(x, y) > 8)), -2.0)); v.add(v.ball(0, -20, -4.2, 9.4, 8, 3.4), STONE, tone=-1.6, soft=1.2)
    n = lambda x, y, z, top: 3.0 * (field(x + 50, y + 50 + t * 1.6, 2.6, 5) - 0.42) + 0.5 * np.sin(t * 5 + x); v.add(v.ball(0, -20, -3.2, 7.8, 6.6, 3.2), FIRE, shine=1, tex=n)
    for a, b in (((-9, -14, -2.6), (3, -21, -1)), ((9.6, -14.4, -2.6), (-2, -22, -1)), ((0.4, -29.4, -2.8), (0, -18, -0.6))): v.add(v.tube([a, b], 1.7), WALNUT, soft=0.7, tone=0.3); v.add(v.ball(*a, 1.5, 1.3, 1.4), HONEY, tone=0.7)
    v.add(v.turned(0, -20, [(3.6, 4.6), (6, 7.2), (10, 7.0), (13, 4.6), (13.6, 4.4)]), IRON, soft=1.3, tone=0.3); v.add(v.cyl(0, -20, 4.0, 13.4, 14.6), IRON, tone=1.0, soft=0.6, flat=True); v.add(v.ball(0, -20, 15.6, 1.4), BRASS); v.add(v.tube([(6, -19, 8), (10, -18.4, 10), (12, -18.4, 13)], 1.3), IRON, tone=0.6, soft=0.7)
    a = np.linspace(0.2, np.pi - 0.2, 9); v.add(v.tube([(6.4 * np.cos(q), -20.4, 12 + 8.6 * np.sin(q)) for q in a], 0.8), IRON, tone=1.0)
    for x, y in ((-10.5, -26), (10.5, -26), (0, -11)): v.add(v.tube([(x, y, -3), (x * 0.62, -20 + (y + 20) * 0.62, 3.8)], 0.9), IRON, tone=0.6)
    for k, (x, y) in enumerate(((-13, -26), (-13.4, -17.4), (13.2, -24.6))):
        px, py = x * 0.70, -20 + (y + 20) * 0.70; v.add(v.tube([(x, y, -3), (px, py, 8.4)], 0.6), PALE, tone=0.4)
        for j, q in enumerate((ROSE, CREAM, LEAF)): u = 0.44 + 0.21 * j; v.add(v.ball(x + (px - x) * u, y + (py - y) * u, -3 + 11.4 * u, 1.9, 1.7, 1.8), q, soft=0.8, tone=0.4)
    return v.sheet(ground=False, sunk=True)


def cushion(k=0, r=7.6):
    """A cushion one has sat on: round, with a dimple and a button, piped along its edge."""
    c = (ROSE, TEAL, MUSTARD, INDIGO, CREAM)[k % 5]; v = Vox(22, 18, 9); v.add(v.ball(0, -7, 2.4, r, r * 0.84, 2.9, 2.6), c, soft=1.2, tex=lambda x, y, z, top: -1.0 * (np.hypot(x, (y + 7) / 0.84) < 2.4) - 0.8 * ((np.abs(np.mod(np.arctan2((y + 7) / 0.84, x) + 0.3, 1.0472) - 0.5236) < 0.09) & (np.hypot(x, (y + 7) / 0.84) > 2.4) & (np.hypot(x, (y + 7) / 0.84) < r - 1.6))); v.add(v.ball(0, -7, 4.4, 1.2, 1.0, 0.9), CREAM, tone=0.4); return v.sheet()


def bed():
    """The bed: a frame of honey oak with a high carved head, a thick mattress, two pillows, a quilt of patches turned back at the top, that hangs over the sides."""
    v = Vox(44, 62, 24); v.add(v.box(-17, 17, -52, 0, 0, 6), HONEY, tone=-0.1, tex=wood("x", 6, 2)); v.add((np.abs(v.X) < 18) & (v.Y > -56) & (v.Y < -52.4) & (v.Z < 15 + 3.4 * np.cos(v.X / 11.6)), HONEY, tone=0.2, tex=lambda x, y, z, top: np.where(~top & (np.abs(np.hypot(x, z - 12) - 3) < 0.7), -1.4, 0))
    for x in (-18, 18): v.add(v.cyl(x, -54, 2.2, 0, 18), HONEY, soft=0.8, flat=True); v.add(v.ball(x, -54, 19, 2.2), HONEY, soft=0.8, tone=0.4); v.add(v.cyl(x, -1.6, 2.0, 0, 9), HONEY, soft=0.8, flat=True)
    v.add(v.box(-16, 16, -52, -1, 5, 10, 2.4), CREAM, soft=1.0, tone=-0.2)
    for x, c in ((-7.8, CREAM), (7.8, ROSE)): v.add(v.box(x - 7, x + 7, -50.6, -40.6, 9, 14.6, 2.8), c, soft=1.7, tone=0.4)
    T = (ROSE, CREAM, TEAL, MUSTARD, INDIGO, ROSE, CREAM); q = v.box(-17.6, 17.6, -36, 1.2, 4, 12.4, 3.2)
    for i in range(5):
        for j in range(6):
            x0, y0 = -17.6 + 7.04 * i, -36 + 6.4 * j; c = T[int(7 * h(i, j, 12))]; k = int(4 * h(i, j, 5)); m = q & (v.X > x0) & (v.X <= x0 + 7.04) & (v.Y > y0) & ((v.Y <= y0 + 6.4) | (j == 5)); f = [lambda X, Y, Z, top: 0, lambda X, Y, Z, top, x0=x0, y0=y0: 1.3 * (np.hypot(X - x0 - 3.5, np.where(top, Y, Y - Z + 12) - y0 - 3.2) < 1.5), lambda X, Y, Z, top: 1.1 * (np.mod(X + 90, 3) < 1), lambda X, Y, Z, top: 1.1 * ((np.mod(X + 90, 3) < 1) & (np.mod(Y + 90, 3) < 1))][k]; v.add(m, c, tone=-0.2 + 0.4 * (c is CREAM), tex=lambda X, Y, Z, top, f=f, x0=x0, y0=y0: f(X, Y, Z, top) - 1.2 * ((X - x0 < 1) | (Y - y0 < 1)) + 0.5 * np.sin(Y * 0.32 + 0.9))
    v.add(v.box(-17.8, 17.8, -39.4, -33, 7, 13.8, 2.4), CREAM, soft=1.1, tone=0.3, tex=lambda X, Y, Z, top: -0.9 * (np.mod(X + 90, 5) < 1)); return v.sheet()


def lamp(lit=1.0):
    """A lamp of paper on a frame of cedar that stands on the floor, open at its top, where its light is."""
    v = Vox(20, 16, 26); p = v.box(-5.4, 5.4, -11, -1.6, 2.4, 18); v.add(p, PAPERLIT, shine=1, tex=lambda x, y, z, top: np.where(top, 2.4 - 0.5 * np.hypot(x, y + 6), 2.0 - 0.26 * np.hypot(x * 1.2, z - 9)))
    for x in (-6, 5):
        for y in (-12, -2): v.add(v.box(x, x + 1.4, y, y + 1.4, 0, 19.4), CEDAR, tone=0.3)
    for z in (2, 10.4, 18): v.add((v.box(-6, 6.4, -12, -0.6, z, z + 1.2)) & ~v.box(-4.8, 5.2, -10.8, -1.6, z - 1, z + 3), CEDAR, tone=0.3)
    v.add(v.box(-6.6, 7, -12.6, 0, 0, 1.4), CEDAR); return v.sheet()


def screen(w=50):
    """A folding screen in three leaves, that stands by its own zigzag: gold paper, a branch of blossom across all of it."""
    v = Vox(w + 8, 14, 26); P = [(-w / 2, -7), (-w / 6, -1), (w / 6, -7), (w / 2, -1)]
    for k, ((x0, y0), (x1, y1)) in enumerate(zip(P, P[1:])):
        u = np.clip((v.X - x0) / (x1 - x0), 0, 1); y = y0 + (y1 - y0) * u; m = (v.X > x0) & (v.X < x1) & (np.abs(v.Y - y) < 1.2) & (v.Z < 19)
        def tex(X, Y, Z, top, x0=x0, x1=x1): b = 10 + 5 * np.sin(X * 0.11 + 0.6); e = (X - x0 < 1.4) | (x1 - X < 1.4) | (Z > 17.4) | (Z < 2); br = np.abs(Z - b) < 0.8; d = specks(np.floor((X + 90) / 2).astype(int), np.floor(Z / 2).astype(int), 7) > 0.72; return np.where(e, -3.0, np.where(br, -2.6, 0))
        v.add(m, MUSTARD, tone=0.4 + 0.5 * (k % 2 == 0), tex=tex); b_ = 10 + 5 * np.sin(v.X * 0.11 + 0.6); v.add(m & (v.Y > y + 0.2) & (v.Z > 3) & (v.Z < 16.4) & (np.abs(v.Z - b_ - 1) < 4.4) & (np.abs(v.X - x0) > 2) & (np.abs(v.X - x1) > 2) & (specks(np.broadcast_to(np.floor((v.X + 90) / 2), v.id.shape).astype(int), np.broadcast_to(np.floor(v.Z / 2), v.id.shape).astype(int), 7) > 0.74), BLOOM, tone=1.4)
    s = v.sheet(); return s


def rocker(rock=0.0):
    """A rocking chair with a knitted blanket over its back, standing three quarters to us; who sits in it is drawn over it."""
    v = Vox(34, 26, 34); 
    for x in (-9.4, 9.4): v.add(v.tube([(x, -19, 2.4 + rock), (x, -11, 1.0), (x, -4, 1.0), (x, 2, 2.6 - rock)], 1.1), WALNUT, tone=0.7, soft=0.5); v.add(v.tube([(x, -14, 1.4), (x, -15.4, 21)], 1.25), HONEY, soft=0.6); v.add(v.tube([(x, -2, 1.4), (x, -2, 13)], 1.2), HONEY, soft=0.6); v.add(v.tube([(x, -14.6, 14), (x, -1, 13.6)], 1.4), HONEY, soft=0.7, tone=0.5)
    v.add(v.box(-9, 9, -14, -1, 7, 9), HONEY, tone=0.1, tex=wood("x", 4, 3)); v.add(v.box(-10.6, 10.6, -17.4, -15, 18, 23.6, 1.4), HONEY, soft=0.7, tone=0.3)
    for x in (-6, -2, 2, 6): v.add(v.tube([(x, -14.6, 9), (x, -15.8, 18)], 0.8), HONEY, tone=0.2)
    v.add(v.box(-7, 7, -18.4, -14, 21, 25.2, 1.6) | v.box(-7, 7, -14.6, -13, 13, 23.6), LACQUER, soft=0.8, tone=0.2, tex=lambda x, y, z, top: np.where(np.mod(np.where(top, y, z) + 60, 5) < 1.4, 1.8, 0) - 0.6 * (np.mod(x + 60, 2) < 1)); v.add(v.box(-8, 8, -13, -1, 8.6, 11, 1.6), ROSE, soft=1.0, tone=0.2); return v.sheet()


def stool(): v = Vox(20, 16, 12); [v.add(v.tube([(x, y, 0), (x * 0.8, -7 + (y + 7) * 0.8, 7)], 1.1), HONEY) for x in (-4.6, 4.6) for y in (-10, -3.4)]; v.add(v.cyl(0, -7, 6.4, 7, 9.4), HONEY, soft=0.6, flat=True, tex=lambda x, y, z, top: np.where(top & (np.abs(np.mod(np.hypot(x, (y + 7) / 0.8), 2.4) - 1.2) < 0.5), -0.7, 0)); return v.sheet()


def desk():
    """A small desk to write at: paper, a brush in ink, a candle, two books; its stool stands before it."""
    v = Vox(44, 22, 26)
    for x in (-15, 12.6):
        for y in (-13, -3): v.add(v.box(x, x + 2.4, y, y + 2.4, 0, 11), CEDAR)
    v.add(v.box(-16, 16, -14, -0.4, 7, 11), CEDAR, tone=0.2); v.add(v.box(-17, 17, -15, 0.6, 11, 13), CEDAR, tone=0.5, tex=wood("x", 5, 3)); v.add(v.box(-7, 5, -11, -2.4, 13, 13.8), CREAM, tone=0.9, tex=lambda x, y, z, top: np.where((np.mod(y + 60, 2) < 1) & (x > -5.4) & (x < 3 - 2 * (np.mod(y + 60, 4) < 2)) & (y > -10), -2.4, 0)); candle(v, -12, -8.6, 13); books(v, 11, -5, 13, 3, 2); v.add(v.cyl(7.4, -3, 1.4, 13, 15), IRON, soft=0.4, flat=True); v.add(v.tube([(7.4, -3, 15), (9.4, -4.4, 20)], 0.6), PALE); return v.sheet()


def barrel():
    v = Vox(22, 20, 24); v.add(v.turned(0, -8, [(0, 6), (4, 7.5), (8.5, 8), (13, 7.6), (16, 6.6)]), HONEY, soft=1.0, flat=True, tex=mix(lambda x, y, z, top: np.where(~top & (np.mod(np.arcsin(np.clip(x / 8.4, -1, 1)) * 5 + 20, 1) < 0.2), -1.0, 0), bands((3.4, 12.6), 1.0, -2.0))); v.cut(v.cyl(0, -8, 5.4, 13, 17)); v.add(v.cyl(0, -8, 5.4, 12, 13.4), TEAL, tone=0.2, tex=lambda x, y, z, top: 1.6 * (np.abs(np.hypot(x + 1, (y + 8) / 0.8) - 3) < 0.6)); v.add(v.tube([(-1, -8.4, 14), (6, -12, 20)], 0.9), PALE, tone=0.5); v.add(v.ball(-1.4, -8, 14, 2.2, 1.8, 1.4), PALE, soft=0.7); return v.sheet()


def basket(what="orange"):
    """A round basket, woven, one sees into it."""
    v = Vox(24, 20, 18); b = v.turned(0, -8, [(0, 6), (3, 7.6), (7.6, 8.4)]); v.add(b, STRAW, soft=0.9, flat=True, tex=weave(2, 2, 1.5)); v.add(v.cyl(0, -8, 8.7, 7, 8.8) & ~v.cyl(0, -8, 7.0, 6, 9), STRAW, tone=0.7, tex=lambda x, y, z, top: 0.9 * (np.mod(np.arctan2(y + 8, x) * 7, 1) < 0.5) - 0.4); v.cut(v.cyl(0, -8, 7.0, 5, 10)); v.add(v.cyl(0, -8, 7.0, 4, 5.4), WALNUT)
    if what == "orange": [v.add(v.ball(x, y, z, 2.9, 2.6, 2.9), ORANGE, soft=1.1) for x, y, z in ((-3.8, -9.4, 7.2), (2.6, -10.6, 7.4), (4.2, -6.4, 7), (-1.6, -5.2, 7.2), (0.4, -8.4, 10.6))]
    elif what == "tea": v.add(v.ball(0, -8, 5, 7.0, 5.6, 5.4), LEAF, soft=1.2, tone=0.7, tex=lambda x, y, z, top: 2.4 * (specks(np.round(x).astype(int) // 2, np.round(y - z).astype(int), 5) - 0.5))
    elif what == "cloth": [v.add(v.box(-5.4, 5.2, -12, -4, 5 + 2 * k, 7 + 2 * k, 0.8), (CREAM, ROSE, CREAM)[k], soft=0.6, tone=0.3) for k in range(3)]
    elif what == "wool": [v.add(v.ball(x, y, z, 3.4, 3.0, 3.3), c, soft=1.2, tex=lambda X, Y, Z, top: 1.0 * (np.mod(X * 0.7 + Y - Z, 2.4) < 1) - 0.4) for x, y, z, c in ((-3.2, -9, 7.4, ROSE), (3.4, -9.6, 7.4, MUSTARD), (0.4, -5.4, 7.6, TEAL))]
    return v.sheet()


def sack(k=0):
    """A sack that stands open, its mouth rolled down: rice, or roasted leaves; a scoop in it."""
    v = Vox(24, 20, 18); v.add(v.turned(0, -8, [(0, 6.4), (2.4, 7.8), (6, 7.6), (9, 6.6)]), CREAM, soft=1.3, flat=True, tone=-0.9, tex=lambda x, y, z, top: 0.9 * (np.abs(np.mod(x + 0.3 * z + 60, 5) - 2.5) < 0.5) - 0.4); a = np.linspace(0, 2 * np.pi, 40); v.add(v.tube([(6.2 * np.cos(q), -8 + 5.0 * np.sin(q), 9.4) for q in a], 1.5), CREAM, soft=0.8, tone=-0.1); v.cut(v.cyl(0, -8, 5.0, 8, 12)); v.add(v.ball(0, -8, 7.4, 5.2, 4.2, 2.6), (CREAM, WALNUT, LEAF)[k % 3], soft=1.0, tone=(0.9, 0.2, 0.6)[k % 3], tex=lambda x, y, z, top: 1.3 * (specks(np.round(x).astype(int), np.round(y - z).astype(int), 3) - 0.5)); v.add(v.tube([(0, -8, 9.6), (5.6, -11, 13.6)], 0.9), HONEY, tone=0.7); v.add(v.ball(0, -7.8, 9.6, 2.0, 1.8, 1.2), HONEY, soft=0.6, tone=0.4)
    v.add((np.hypot(v.X + 0.5, v.Z - 4.6) < 2.3) & (v.Y > -2.4) & v.turned(0, -8, [(0, 6.6), (2.4, 8.1), (6, 7.9), (9, 6.9)]), (LACQUER, TEAL, ROSE)[k % 3], tone=0.6); return v.sheet()


def firewood(n=3):
    """Logs, split and stacked, their cut ends to us; one sees the bark along their tops."""
    v = Vox(40, 18, 24)
    for j in range(n):
        for i in range(4 - j % 2): x, z = -12 + 8 * i + 4 * (j % 2), 3.6 + 6.2 * j; v.add((np.hypot(v.X - x, v.Z - z) < 3.9) & (v.Y > -14) & (v.Y < -0.6 + 0.8 * h(i, j)), WALNUT, soft=1.0, tone=0.6, tex=lambda X, Y, Z, top: np.where(top, 0.7 * (specks(np.floor(X).astype(int), np.floor(Y / 3).astype(int), 4) - 0.5), 0)); v.add((np.hypot(v.X - x, v.Z - z) < 3.1) & (v.Y > -1.6) & (v.Y < 0.2 + 0.8 * h(i, j)), PALE, tone=1.1, tex=lambda X, Y, Z, top, x=x, z=z: np.where(np.abs(np.hypot(X - x, Z - z) - 1.6) < 0.5, -1.4, 0))
    return v.sheet()


def pot_plant(k=0):
    """A plant in a glazed pot: the pot is ours, the plant the game's own."""
    import greenery as N
    c = (TEAL, CLAY, INDIGO, ROSE)[k % 4]; v = Vox(22, 18, 16); v.add(v.turned(0, -7, [(0, 4), (3, 5.4), (8, 6.6), (9.6, 6.8)]), c, soft=1.0, flat=True, tex=bands((6.4,), 0.8, 1.2)); v.cut(v.cyl(0, -7, 5.4, 8.4, 11)); v.add(v.cyl(0, -7, 5.4, 7, 8.6), WALNUT, tone=-0.4); s = v.sheet(); p = N.of(*(("Broadleaf", 0), ("Fern", 0), ("Bush", 6), ("Fern", 4))[k % 4]); q = Sheet(p.on.shape[1], p.on.shape[0], p.ox, p.oy); q.on[:], q.rgb[:] = p.on, p.rgb; q.cast = None; q.glow = None; return together((s, 0, 0), (q, 0, -12))


def chest():
    v = Vox(38, 22, 20); v.add(v.box(-14, 14, -13, 0, 0, 8), HONEY, tone=-0.1, tex=wood("x", 4, 3)); v.add((np.abs(v.X) < 14.6) & (v.Y > -13.6) & (v.Y < 0.6) & (v.Z > 8) & (v.Z < 9 + 5 * np.sqrt(np.clip(1 - ((v.Y + 6.5) / 7.2) ** 2, 0, 1))), HONEY, soft=1.0, tone=0.2, tex=wood("x", 4, 5))
    for x in (-11, 9): v.add((v.X > x) & (v.X < x + 2) & (v.Y > -14) & (v.Y < 0.9) & (v.Z < 9.6 + 5 * np.sqrt(np.clip(1 - ((v.Y + 6.5) / 7.4) ** 2, 0, 1))), IRON, tone=0.8)
    v.add(v.box(-2, 2, 0, 1.6, 6, 10), BRASS, tone=0.5); return v.sheet()


def shoes(k=0):
    """A pair put off at the door, side by side, their toes to the wall: one sees into them."""
    v = Vox(18, 14, 8); c = (LACQUER, STRAW, INDIGO)[k % 3]
    for x in (-3.4, 3.4): v.add(v.ball(x, -5.6, 1.2, 2.9, 5.2, 3.2, 2.5), c, soft=0.9, tone=0.5); v.add((np.hypot((v.X - x) / 1.6, (v.Y + 7.6) / 2.0) < 1) & (v.Z > 1.6) & v.full, WALNUT, tone=-0.6)
    return v.sheet()


def tall_vase():
    """A tall vase on the floor by the door, with boughs of the old cherry in it."""
    v = Vox(38, 20, 48); v.add(v.turned(0, -6, [(0, 3.4), (4, 5.0), (9, 5.2), (13, 3.6), (15, 2.8), (16.6, 3.6)]), INDIGO, soft=1.1, flat=True, tone=0.1, tex=lambda X, Y, Z, top: np.where(~top & (np.abs(Z - 7.4 - 1.2 * np.sin(X * 0.9)) < 0.7), 1.7, 0) + np.where(~top & (np.abs(Z - 13.2) < 0.6), 1.2, 0)); v.cut(v.cyl(0, -6, 2.4, 15, 17)); v.add(v.cyl(0, -6, 2.4, 14, 15.4), WALNUT, tone=-0.8)
    P = [((0, -6, 15), (-2.4, -6.6, 23), (-8.4, -7, 29.6)), ((0, -6, 15), (1.2, -7, 25), (-1.0, -7.6, 35)), ((0.4, -6, 16), (4.6, -6.4, 24), (10.6, -7, 29)), ((-3.2, -6.6, 24), (-4.2, -7.4, 31)), ((3.4, -6.4, 22), (6.4, -7, 32))]
    for q in P: v.add(v.tube(q, 0.75), WALNUT, tone=0.7)
    for k, (x, y, z) in enumerate(((-8.6, -6.4, 30), (-6.0, -6, 27.4), (-10.2, -6, 27.8), (-4.4, -6.6, 31.6), (-1.0, -6.8, 35.4), (1.4, -6.4, 32.6), (-2.6, -6.4, 33), (0.8, -6, 28.6), (10.8, -6, 29.6), (8.4, -6, 27.2), (12.4, -6, 27), (6.4, -6.4, 32.4), (4.4, -5.6, 26), (-3.6, -5.4, 25))): v.add(v.ball(x, y, z, 2.1, 1.8, 1.8), BLOOM, soft=0.9, tone=0.2 + 0.6 * (k % 2)); v.add(v.ball(x + 0.4, y + 1.6, z + 0.3, 0.7), MUSTARD, tone=0.8) if k % 3 == 0 else None
    return v.sheet()


def carpet(w, d):
    """The great carpet, flat on the boards: a border of indigo with a flower to every ten threads, a field of madder sown with small crosses, a quarter of a round in each corner, and in its middle an eight-lobed medallion that the hearth stands in; a fringe at both ends."""
    s = Sheet(w + 6, d + 2, w // 2 + 3, d); yy, xx = np.mgrid[0:d + 2, 0:w + 6]; x, y = xx - 3 + 0.5, yy + 0.5; m = (x > 0) & (x < w) & (y > 0) & (y < d); a, b = np.minimum(x, w - x), np.minimum(y, d - y); e = np.minimum(a, b); W_ = 0.30 * (specks(xx, yy, 3) - 0.5) + 0.40 * ((yy % 2) - 0.5); P = lambda t, q: np.asarray(t, F)[np.clip(np.round(q + W_), 0, 6).astype(int)]; put = lambda c, k, v_: np.where(k[..., None], v_, c)
    c = P(MADDER, 3.0 + 0 * e); i, j = np.floor(x / 5).astype(int), np.floor(y / 5).astype(int); c = put(c, ((np.abs(np.mod(x, 10) - 5) + np.abs(np.mod(y, 10) - 5) < 1.6) | (np.abs(np.mod(x + 5, 10) - 5) + np.abs(np.mod(y + 5, 10) - 5) < 1.6)), P(MADDER, 4.4 + 0 * e))
    q = np.hypot((a - 11) / 20, (b - 11) / 17); c = put(c, q < 1.0, P(CREAM, 3.6 + 0 * e)); c = put(c, q < 0.93, P(TEAL, 2.7 + 0 * e)); c = put(c, (np.abs(q - 0.62) < 0.05), P(MUSTARD, 3.6 + 0 * e)); c = put(c, q < 0.34, P(ROSE, 3.4 + 0 * e))
    cx, cy = x - w / 2, y - d / 2; an = np.arctan2(cy / 0.80, cx); r = np.hypot(cx, cy / 0.80) / (0.40 * w); lobe = 1 + 0.075 * np.cos(8 * an); c = put(c, r < lobe * 1.05, P(MADDER, 1.6 + 0 * e)); c = put(c, r < lobe, P(MUSTARD, 3.8 + 0 * e)); c = put(c, r < lobe * 0.945, P(MADDER, 2.2 + 0 * e)); pet = np.abs(np.mod(an * 8 / np.pi, 1) - 0.5) * 2; c = put(c, (r < lobe * 0.86) & (r > 0.60) & (pet < 0.62 * np.sin(np.clip((r - 0.58) / 0.28, 0, 1) * np.pi) ** 0.6), P(MADDER, 3.7 - 0.9 * (pet < 0.16))); c = put(c, r < 0.60, P(CREAM, 3.4 + 0 * e)); c = put(c, r < 0.555, P(INDIGO, 2.2 + 0 * e))
    band = e < 10.4; along = np.where(b < a, x - w / 2, y - d / 2); FL = np.array([[int(q) for q in r] for r in ("01010", "11111", "01210", "11111", "01010")]); out = np.round(e - 6.5).astype(int); u = np.round(np.mod(along + 5.5, 10) - 5).astype(int); c = put(c, band, P(INDIGO, 2.1 + 0 * e)); ok = band & (np.abs(u) < 3) & (np.abs(out) < 3); q = np.where(ok, FL[np.clip(out + 2, 0, 4), np.clip(u + 2, 0, 4)], 0); c = put(c, q == 1, P(CREAM, 4.0 + 0 * e)); c = put(c, q == 2, P(LACQUER, 3.6 + 0 * e)); u2 = np.round(np.mod(along + 0.5, 10) - 5).astype(int); c = put(c, band & (np.abs(u2) + np.abs(out) < 2), P(MUSTARD, 3.4 + 0 * e))
    crn = (a < 12) & (b < 12) & band; c = put(c, crn, P(INDIGO, 2.1 + 0 * e)); f = np.hypot(a - 6.2, b - 6.2); c = put(c, crn & (f < 3.4), P(CREAM, 4.0 + 0 * e)); c = put(c, crn & (f < 1.5), P(LACQUER, 3.8 + 0 * e)); c = put(c, (np.abs(e - 10.4) < 0.6), P(MUSTARD, 3.8 + 0 * e)); c = put(c, (np.abs(e - 11.4) < 0.6), P(MADDER, 1.4 + 0 * e)); c = put(c, (np.abs(e - 2.0) < 0.6), P(MUSTARD, 3.6 + 0 * e)); c = put(c, e < 1.4, P(MADDER, 1.5 + 0 * e))
    fr = (y > 0.8) & (y < d - 0.8) & ((x <= 0) | (x >= w)) & (yy % 2 == 0); s.on[:] = m | fr; s.rgb[:] = c; s.rgb[fr] = P(CREAM, 3.4 + 0 * e)[fr]; s.rgb[m & (y > d - 1)] *= 0.78; s.rgb[m & (y < 1)] *= 1.08; s.cast = None; s.glow = None; return s


def braided(w, d):
    """An oval rug braided out of old cloth, round and round, a colour to every turn."""
    s = Sheet(w, d + 1, w // 2, d); yy, xx = np.mgrid[0:d + 1, 0:w]; x, y = xx - w / 2 + 0.5, yy - d / 2 + 0.5; r = (np.abs(x / (w / 2)) ** 2.3 + np.abs(y / (d / 2)) ** 2.3) ** (1 / 2.3) * d / 2; m = r < d / 2 - 0.3; k = np.floor((d / 2 - r) / 3.2).astype(int); f = np.mod(d / 2 - r, 3.2); an = np.arctan2(y / d, x / w); T = (ROSE, CREAM, TEAL, CREAM, MUSTARD, INDIGO, CREAM, ROSE); c = np.zeros((*m.shape, 3), F); tw = np.mod(an * (w + d) / 3.4 * np.clip(1 - 3.2 * k / (d / 2), 0.12, 1) + 0.6 * f, 1) < 0.5; t = 3.5 + 0.8 * tw - 1.6 * (f > 2.4) - 0.3
    for q in range(8): c[k == q] = np.asarray(T[q], F)[np.clip(np.round(t[k == q]), 0, 6).astype(int)]
    s.on[:] = m; s.rgb[:] = c; low = m & ~np.vstack([m[1:], np.zeros((1, w), bool)]); s.rgb[low] *= 0.8; s.cast = None; s.glow = None; return s


def sheet(path, times=4):
    from PIL import Image
    from teahouse import herringbone
    from wonderkit import LOOKS, figure
    W, H = 480, 330; yy, xx = np.mgrid[0:H, 0:W]; g = herringbone(xx, yy).astype(F)
    def put(s, x, y):
        c = getattr(s, "cast", None)
        if c is not None: q = np.argwhere(c) + [y - s.oy, x - s.ox]; q = q[(q[:, 0] >= 0) & (q[:, 0] < H) & (q[:, 1] >= 0) & (q[:, 1] < W)]; g[q[:, 0], q[:, 1]] *= np.array([0.66, 0.60, 0.70])
        for a, b in np.argwhere(s.on):
            i, j = y - s.oy + a, x - s.ox + b
            if 0 <= i < H and 0 <= j < W: g[i, j] = s.rgb[a, b]
    put(carpet(112, 84), 250, 146); put(braided(48, 34), 432, 126); f = figure(LOOKS[1], "front", None, None); f.cast = None
    for s, x, y in ((stove(), 30, 52), (kitchen(), 78, 52), (shelf(), 128, 52), (bookcase(), 180, 52), (drawers(), 226, 52), (counter(), 290, 52), (desk(), 356, 52), (screen(), 414, 52), (barrel(), 18, 88), (basket(), 44, 88), (basket("tea"), 70, 88), (basket("cloth"), 96, 88), (basket("wool"), 122, 88), (sack(), 146, 88), (sack(1), 168, 88), (lamp(), 190, 92),
                    (hearth(), 250, 122), (f, 212, 126), (cushion(0), 212, 96), (cushion(1), 290, 104), (cushion(2), 250, 140), (cushion(3), 212, 150), (bed(), 336, 146), (rocker(), 382, 100), (stool(), 380, 126), (pot_plant(0), 408, 104), (pot_plant(1), 432, 104), (pot_plant(2), 456, 104), (firewood(), 30, 130), (chest(), 74, 124), (shoes(0), 104, 124), (shoes(1), 122, 124), (tall_vase(), 146, 128)): put(s, x, y)
    Image.fromarray(np.clip(g[:160], 0, 255).astype(np.uint8)).resize((W * times, 160 * times), 0).save(path)


if __name__ == "__main__": sheet(sys.argv[1])
