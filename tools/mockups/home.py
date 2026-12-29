#!/usr/bin/env python3
"""
What makes a cave a home (plan step 6, "keeping things"; decision 0207): beds to wake in, and what one leaves where one falls, each whole tiles and seen from high up, built of cubes as the tavern's rooms are (block.py, taproom.py). Drawn to choose from: nothing of it is in the game. The chests are chests.py.

    python3 -W ignore tools/mockups/home.py beds|bundle out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from block import DEEP, F, Vox, field, h, ramp, specks, wood  # noqa: E402,F401
from taproom import OAK, bed as inn_bed  # noqa: E402,F401
from tearoom import BRASS, CREAM, HONEY, INDIGO, IRON, LEAF, MADDER, MUSTARD, ROSE, STRAW, TEAL, WALNUT  # noqa: E402

BARK = ramp("#2c1f22", "#43302c", "#5e4536", "#7b5d44", "#987656", "#b6946e", "#d6b890")
CUT = ramp("#6a4630", "#8d6440", "#b08452", "#cda268", "#e4bf84", "#f4d9a6", "#fff0cc")
MOSS = ramp("#1f3a2a", "#2c5232", "#40703a", "#5c9044", "#82b150", "#b2d268", "#dcf09a")
PALM = ramp("#54351f", "#7a5029", "#a37235", "#c69446", "#e0b45f", "#f2d286", "#fdeebb")
CHERRY = ramp("#3f1c26", "#642a34", "#8b3f42", "#ae5a50", "#cb7a64", "#e39e7e", "#f7cbaa")
PINE = ramp("#2e2a26", "#48402f", "#645a3c", "#82764c", "#a19464", "#c1b584", "#e2dab0")
DRIFT = ramp("#3d3a42", "#565258", "#736e70", "#928b88", "#b1a8a0", "#cfc6ba", "#ece5d8")
COPPER = ramp("#3a1420", "#6a2424", "#a04428", "#d4703a", "#f49c5c", "#ffd09a", "#fff2d8")
BRONZE = ramp("#33201a", "#5c3a1c", "#8a6024", "#bc8c34", "#e4bc58", "#f8e292", "#fffbe0")
STEEL = ramp("#1c2438", "#344460", "#54708e", "#7e9cb8", "#aec8dc", "#dcecf4", "#ffffff")
LINEN = ramp("#7a6a78", "#9c8e96", "#beb1b2", "#dbd0cb", "#f0e8e0", "#fcf8f2", "#ffffff")
NIGHT = ramp("#1c2244", "#28325e", "#38487e", "#4d64a0", "#6d88c0", "#9ab4dc", "#ccdcf4")
BLUE = ramp("#0e1c50", "#142c78", "#1e429e", "#2f60c4", "#4e88e0", "#86b6f4", "#c8e0fc")                              # a deep one, that is still blue by a torch
FROND = ramp("#0e3230", "#18483e", "#286649", "#418a55", "#6cb065", "#a6d383", "#e0f2b4")

A, BACK = 13.0, 34.0                                                                                              # half as broad as a bed is, and how deep: on two tiles by two


def _frame(v, tones, head=15.0, foot=5.4, seed=3, arch=2.0, knobs=True):
    """Four boards round, a head that goes up in a gentle bow, a low foot; knobs on its posts."""
    v.add(v.box(-A, A, -BACK, 0, 0, 6), tones, tone=0.0, tex=wood("x", 5, seed))
    v.add((np.abs(v.X) < A + 0.6) & (v.Y > -BACK - 3) & (v.Y < -BACK) & (v.Z < head + arch * np.cos(v.X / A * 1.4)), tones, tone=0.4, tex=lambda x, y, z, top: np.where(top, 0, np.where(np.abs(z - head + 3) < 0.6, -0.9, 0)))
    v.add(v.box(-A, A, -2.4, 0.6, 0, foot + 1.6), tones, tone=0.25)
    if knobs:
        for x in (-A, A): v.add(v.ball(x, -BACK - 1.4, head + 1.4, 2.1), tones, soft=0.8, tone=0.8); v.add(v.ball(x, -0.8, foot + 2.6, 1.8), tones, soft=0.8, tone=0.7)


def _made_up(v, pillow=CREAM, sheet=CREAM, z=5.0):
    v.add(v.box(-A + 1, A - 1, -BACK, -2, z, z + 4.4, 2.0), sheet, soft=1.0, tone=-0.2); v.add(v.box(-A + 2.4, A - 2.4, -BACK + 1, -BACK + 11.4, z + 3.2, z + 8.0, 2.6), pillow, soft=1.6, tone=0.6)


def _quilt(v, z=5.0, y0=-19.0):
    """Where the quilt lies: over the bed's sides, thick, round at its edges."""
    return v.box(-A - 0.6, A + 0.6, y0, -1.6, z - 0.4, z + 6.4, 2.6)


def _turned_back(v, q, y0=-19.0, tones=CREAM, z=5.0): v.add((q & (v.Y < y0 + 3.2)) | v.box(-A - 0.8, A + 0.8, y0 - 0.8, y0 + 3.0, z + 1, z + 7.4, 1.8), tones, soft=1.0, tone=0.5)


def oak(tones=OAK, seed=0, colours=(TEAL, CREAM, TEAL, ROSE, MUSTARD, TEAL, INDIGO)):
    """3. The tavern's bed, for one's own house: a fat pillow, a quilt of squares, each stitched round."""
    v = Vox(38, 42, 24); _frame(v, tones); _made_up(v); q = _quilt(v); s = 5.5
    for i in range(5):
        for j in range(4):
            x0, y0 = -A - 0.6 + s * i, -16.4 + s * j; m = q & (v.X > x0) & ((v.X <= x0 + s) | (i == 4)) & (v.Y > y0) & ((v.Y <= y0 + s) | (j == 3))
            v.add(m, colours[int(7 * h(i, j, 31 + seed))], soft=1.0, tone=0.1, tex=lambda X, Y, Z, top, x0=x0, y0=y0: np.where((np.mod(X - x0, s) < 1) | (np.mod(np.where(top, Y, Y - Z + 11) - y0, s) < 1), -0.9, 0.0))
    _turned_back(v, q); return v.sheet()


def _log(v, x, y0, y1, z, r, tone=0.2, ends=True):
    """A log that lies toward us, its cut end to the south, pale, with a ring in it."""
    bark = lambda X, Y, Z, top: np.where(top & (np.abs(X - x + 0.35 * r) < 0.6), 0.7, 0) - 0.7 * (specks((X + 50).astype(int), (Y - Z + 80).astype(int) // 4, 6) > 0.80)
    v.add(v.tube([(x, y0, z), (x, y1 - 1, z)], r), BARK, soft=0.9, tone=tone, tex=bark)
    if ends: v.add((np.hypot(v.X - x, v.Z - z) < r - 0.05) & (v.Y > y1 - 1.6) & (v.Y < y1), CUT, tone=0.1, tex=lambda X, Y, Z, top: np.where(np.abs(np.hypot(X - x, Z - z) - r * 0.52) < 0.45, -1.1, np.where(np.hypot(X - x, Z - z) > r - 1.1, -0.9, 0)))


def _cross(v, y, z, r, a=A + 3.0, tone=0.3):
    bark = lambda X, Y, Z, top: np.where(top & (np.abs(Y - y + 0.2 * r) < 0.6), 0.6, 0) - 0.7 * (specks((X + 50).astype(int) // 4, (Y - Z + 80).astype(int), 7) > 0.80)
    v.add(v.tube([(-a, y, z), (a, y, z)], r), BARK, soft=0.9, tone=tone, tex=bark)
    for e in (-1, 1): v.add((np.abs(v.X - e * (a + r * 0.3)) < 1.0) & (np.hypot(v.Y - y, v.Z - z) < r - 0.1), CUT, soft=0.4, tone=0.2)


def moss():
    """1. The first bed there is: four logs in a square with moss heaped in, and three great leaves to lie under."""
    v = Vox(42, 42, 22); a = A - 0.4
    cushion = lambda x, y, z, top: 1.5 * (field(x + 40, y + 60 - z, 3.4, 5) - 0.5) + 0.7 * (field(x + 10, y + 20 - z, 1.6, 8) - 0.5)
    v.add(v.box(-a + 0.4, a - 0.4, -BACK + 1, -2, 0, 6.4, 2.4), MOSS, soft=1.3, tone=-0.5, tex=cushion)
    for (x, y, r) in ((-7.4, -29, 4.6), (7.4, -29, 4.6)): v.add(v.ball(x, y, 6.2, r, r * 0.8, 3.0), MOSS, soft=1.5, tone=0.0, tex=cushion)
    v.add(v.ball(0, -28.0, 7.0, 9.8, 4.6, 4.2, 2.6), MOSS, soft=1.8, tone=0.35, tex=cushion)
    # one great leaf over it: broad at the shoulders, its tip hanging down over the foot, a pale rib and pale veins, its west half in the light
    y0, y1 = -20.8, 2.4; t = np.clip((v.Y - y0) / (y1 - y0), 0, 1); w = 13.6 * np.clip(1 - t ** 2.5, 0, 1) ** 0.72 * (0.94 + 0.06 * np.cos(6 * t)); high = 8.8 + 1.6 * np.cos(np.clip(v.X / 13.0, -1, 1) * 1.45) - 0.9 * np.clip(np.abs(v.X) - 9.5, 0, 9) - 26 * np.clip(t - 0.86, 0, 1)
    m = (np.abs(v.X) < w) & (v.Y > y0) & (v.Y < y1) & (v.Z < high) & (v.Z > high - 2.4); vein = lambda x, y: np.mod(y - 0.62 * np.abs(x) + 61.4, 5.2)
    v.add(m, FROND, soft=0.8, tone=0.15, tex=lambda x, y, z, top: np.where(np.abs(x) < 0.9, 1.9, np.where(vein(x, y) < 1, 1.15, np.where(vein(x, y) < 2, -0.5, 0)) + np.where(x < 0, 0.25, -0.35)))
    v.add(v.tube([(0, y0 - 2.6, 9.6), (0, y0 + 1.0, 10.2)], 0.9), FROND, tone=1.6)
    for x in (-A, A): _log(v, x, -BACK, 0.6, 3.2, 3.2)
    _cross(v, -BACK - 1.0, 5.4, 3.0, tone=0.45); return v.sheet()


def straw():
    """2. A low box of boards full of straw, and a woollen blanket in stripes with a fringe."""
    v = Vox(40, 42, 20); v.add(v.box(-A, A, -BACK, 0, 0, 5.0), OAK, tone=-0.2, tex=wood("x", 5, 9, nails=True)); v.add(v.box(-A - 1, A + 1, -BACK - 2.4, -BACK, 0, 9.4), OAK, tone=0.3, tex=wood("x", 5, 4))
    stalks = lambda x, y, z, top: np.where(specks(np.round((x + 60) / 5.0 + 0.37 * np.round(y - z)).astype(int), np.round(y - z + 60).astype(int), 5) > 0.55, 0.55, -0.25)
    v.add(v.box(-A - 0.2, A + 0.2, -BACK + 0.4, -1.4, 4, 8.6, 2.2), STRAW, soft=1.1, tone=0.0, tex=stalks)
    for k, (e, y, out) in enumerate(((-1, -31, 2.4), (-1, -26.5, 1.6), (-1, -23, 2.6), (1, -30, 1.8), (1, -27, 2.8), (1, -22.6, 1.8), (-1, -3.4, 2.0), (1, -4.4, 2.4))): v.add(v.tube([(e * (A - 2), y, 7.2), (e * (A + out), y + 0.8, 5.0)], 0.6), STRAW, tone=0.9)
    v.add(v.box(-A + 2.6, A - 2.6, -BACK + 1.4, -BACK + 11.4, 7.4, 12.0, 2.5), CREAM, soft=1.6, tone=0.5)
    m = v.box(-A - 0.9, A + 0.9, -20.0, -1.6, 4.0, 10.4, 2.6); across = np.where(v.Z > 9.0, v.Y, v.Y - (v.Z - 10.4)); v.add(m, MADDER, soft=1.1, tone=0.2)
    for (y0, y1, c, t) in ((-17.6, -15.8, CREAM, 0.2), (-14.4, -12.0, NIGHT, 0.5), (-10.6, -8.8, CREAM, 0.2), (-5.4, -3.6, CREAM, 0.2)): v.add(m & (across > y0) & (across < y1), c, soft=1.1, tone=t)
    v.add(m & (across > -1.9), CREAM, soft=1.1, tone=-0.2)
    return v.sheet()


def logs():
    """4. Of whole logs, their cut ends toward us, under a thick blue blanket."""
    v = Vox(44, 44, 28); r = 3.3
    _cross(v, -BACK - 1.6, 3.4, 3.0, A + 1.6, 0.0); _cross(v, -BACK - 1.6, 8.6, 3.0, A + 1.6, 0.2); _cross(v, -BACK - 1.6, 13.8, 3.1, A + 1.6, 0.5)
    v.add(v.box(-A + 1.0, A - 1.0, -BACK + 0.6, -2.0, 4, 9.4, 2.0), CREAM, soft=1.0, tone=-0.2); v.add(v.box(-A + 2.8, A - 2.8, -BACK + 1.4, -BACK + 11.6, 8.2, 13.2, 2.6), LINEN, soft=1.7, tone=0.4)
    m = v.box(-A - 0.4, A + 0.4, -20.2, -2.6, 6.0, 13.0, 3.2); across = np.where(v.Z > 11.6, v.Y, v.Y - (v.Z - 13.0))
    v.add(m, BLUE, soft=1.5, tone=0.7)
    for (y0, y1, c, t) in ((-7.6, -6.2, CREAM, 0.0), (-4.8, -3.4, CREAM, 0.0)): v.add(m & (across > y0) & (across < y1), c, soft=1.5, tone=t)
    v.add((m & (v.Y < -16.8)) | v.box(-A - 0.6, A + 0.6, -21.0, -17.0, 7, 14.0, 1.9), CREAM, soft=1.2, tone=0.4)
    for x in (-A - 0.6, A + 0.6): _log(v, x, -BACK, 0.4, 3.6, r, 0.25)
    _cross(v, -1.4, 7.2, 2.5, A + 1.6, 0.4)
    return v.sheet()


def iron():
    """5. A bedstead of iron rods with brass knobs, white linen, and a red quilt sewn in diamonds."""
    v = Vox(38, 42, 28)
    v.add(v.box(-A, A, -BACK, -1, 3.0, 5.0), IRON, tone=-0.6); v.add(v.box(-A + 1, A - 1, -BACK, -2, 4.4, 9.4, 2.0), LINEN, soft=1.0, tone=-0.2); v.add(v.box(-A + 2.4, A - 2.4, -BACK + 1.6, -BACK + 11.8, 8.2, 13.2, 2.6), LINEN, soft=1.6, tone=0.5)
    m = v.box(-A - 0.8, A + 0.8, -19.0, -2.0, 4.4, 11.6, 2.6)
    dia = lambda x, y, z, top: np.where((np.mod(x + np.where(top, y, y - z + 11) + 60, 6) < 1) | (np.mod(x - np.where(top, y, y - z + 11) + 60, 6) < 1), -1.0, 0.25)
    v.add(m, ramp("#3e1422", "#611e2e", "#8c2f3a", "#b34748", "#d0695c", "#e8957c", "#fbcdae"), soft=1.0, tone=0.3, tex=dia); v.add(m & (v.Y < -15.6) | v.box(-A - 1, A + 1, -19.8, -16.0, 5.6, 12.6, 1.8), LINEN, soft=1.0, tone=0.5)
    for (y, high, gap) in ((-BACK - 1.2, 18.0, 5.2), (-0.6, 10.0, 5.2)):
        for x in np.arange(-A, A + 0.1, gap): v.add(v.tube([(x, y, 0 if abs(x) > A - 1 else 4), (x, y, high - (1.4 if abs(x) < A - 1 else 0))], 0.72), IRON, tone=1.3)
        v.add(v.tube([(-A, y, high - 1.6), (-A * 0.5, y, high + 0.8), (0, y, high + 1.8), (A * 0.5, y, high + 0.8), (A, y, high - 1.6)], 0.85), IRON, tone=1.8); v.add(v.tube([(-A, y, 5), (A, y, 5)], 0.7), IRON, tone=1.0)
        for x in (-A, A): v.add(v.tube([(x, y, 0), (x, y, high)], 1.0), IRON, tone=1.2); v.add(v.ball(x, y, high + 1.4, 1.9, 1.6, 1.9), BRASS, soft=0.8, tone=0.9)
    return v.sheet()


def roll():
    """6. To take along: a mat with a rolled head, straps and buckles; it lies flat, a tile by two."""
    v = Vox(26, 40, 12); a = 7.6; v.add(v.box(-a, a, -31, 0.6, 0, 2.6, 1.2), ramp("#33402c", "#4a5c36", "#647a44", "#829a56", "#a6ba72", "#cbd89a", "#edf2cc"), soft=0.8, tone=0.1, tex=lambda x, y, z, top: np.where((np.abs(np.abs(x) - a + 1.6) < 0.5), 1.0, 0) + np.where(np.mod(y + 60, 5.2) < 1, -0.8, 0))
    v.add(v.tube([(-a - 0.2, -29.6, 3.0), (a + 0.2, -29.6, 3.0)], 3.2), CREAM, soft=1.0, tone=0.4); v.add(v.box(-a - 0.6, a + 0.6, -21.4, 0.2, 1.4, 4.6, 1.6), ramp("#5a2c1c", "#813f22", "#a9592c", "#cc7a3e", "#e49c5a", "#f6c286", "#ffe6bc"), soft=1.0, tone=0.2, tex=lambda x, y, z, top: np.where(np.mod(x + 60 + 0.0 * y, 5) < 1, -0.6, 0) + np.where(np.mod(y + 61, 5) < 1, -0.6, 0))
    v.add(v.box(-a - 0.8, a + 0.8, -22.6, -19.4, 2.0, 5.4, 1.4), CREAM, soft=0.9, tone=0.5)
    for y in (-5.0,): v.add(v.box(-a - 0.9, a + 0.9, y - 0.8, y + 0.8, 3.6, 5.2), WALNUT, tone=0.6); v.add(v.box(-1.4, 1.4, y - 1.4, y + 1.4, 4.0, 5.8), BRASS, tone=0.7)
    return v.sheet()


BEDS = [moss, straw, oak, logs, iron, roll]


LIGHT = ramp("#a4501c", "#d07a26", "#f0a83c", "#ffd060", "#ffe996", "#fffbd6", "#ffffff"); RED = ramp("#4a0e22", "#74182c", "#a42636", "#d03c42", "#ee6458", "#ff9c80", "#ffd4bc")


HIDE = ramp("#3a1f1c", "#5a3026", "#7e4630", "#a3603c", "#c47e4e", "#dfa46e", "#f2cc9c")


def pack():
    """What one leaves where one fell: one's own rucksack with all that was in it, a red blanket rolled on top, and a little lantern on a stick beside it, so that it is found in the dark."""
    v = Vox(36, 24, 34); x0 = -3.6
    v.add(v.box(x0 - 6.6, x0 + 6.6, -8.6, -1.2, 0, 11.0, 2.8), HIDE, soft=1.0, tone=-0.1)
    for e in (-1, 1): v.add(v.box(x0 + e * 6.4 - 1.8, x0 + e * 6.4 + 1.8, -6.8, -2.2, 0.6, 6.4, 1.5), HIDE, soft=0.8, tone=-0.3)
    v.add(v.box(x0 - 4.2, x0 + 4.2, -2.4, 0.5, 0.6, 5.0, 1.2), HIDE, soft=0.7, tone=0.4)
    v.add(v.box(x0 - 6.9, x0 + 6.9, -9.0, -0.3, 6.6, 12.0, 2.6), HIDE, soft=1.0, tone=0.5)                                # its flap
    for e in (-3.4, 3.4): v.add((np.abs(v.X - x0 - e) < 0.9) & v.box(x0 - 8, x0 + 8, -9.4, 0.9, 3.2, 12.6, 2.4), WALNUT, tone=0.2); v.add(v.box(x0 + e - 1.3, x0 + e + 1.3, 0.2, 1.3, 4.0, 6.2), BRASS, tone=0.8)
    v.add(v.tube([(x0 - 8.2, -5.2, 14.0), (x0 + 8.2, -5.2, 14.0)], 2.7), RED, soft=0.9, tone=0.5, tex=lambda x, y, z, top: np.where(np.abs(np.abs(x - x0) - 6.2) < 0.8, 0, 0))
    for e in (-1, 1): v.add((np.abs(v.X - x0 - e * 8.3) < 0.8) & (np.hypot(v.Y + 5.2, v.Z - 14.0) < 2.5), RED, tone=-0.6, tex=lambda x, y, z, top: np.where(np.hypot(y + 5.2, z - 14.0) < 1.2, 1.4, 0))
    for e in (-3.4, 3.4): v.add((np.abs(v.X - x0 - e) < 0.8) & (np.hypot(v.Y + 5.2, v.Z - 14.0) < 3.3), WALNUT, soft=0.6, tone=0.6)
    v.add(v.tube([(8.2, -7.0, 0), (7.8, -7.4, 21.0)], 0.95), OAK, tone=0.5); v.add(v.tube([(6.8, -7.4, 20.4), (11.8, -5.8, 20.4)], 0.85), OAK, tone=0.8)
    v.add(v.box(9.4, 14.2, -8.0, -3.6, 9.4, 10.6), IRON, tone=0.9); v.add(v.box(10.0, 13.6, -7.4, -4.0, 10.6, 15.0), LIGHT, shine=1.0, tone=0.3, tex=lambda x, y, z, top: np.where(np.abs(z - 12.4) * 0.8 + np.abs(x - 11.8) < 1.5, 1.8, 0)); v.add(v.box(9.4, 14.2, -8.0, -3.6, 15.0, 16.2), IRON, tone=1.2); v.add(v.box(10.8, 12.8, -6.8, -4.8, 16.2, 17.4), IRON, tone=1.0); v.add(v.tube([(11.8, -5.8, 17.4), (11.8, -5.8, 20.0)], 0.6), IRON, tone=1.0)
    return v.sheet()


def laid(things, W, H, S=6, floor=(150, 104, 74), foot=12):
    o = np.full((H, W * len(things), 3), floor, float)
    for i, s in enumerate(things):
        x0, y0 = i * W + W // 2, H - foot
        if s.cast is not None:
            ys, xs = np.nonzero(s.cast); a, b = ys - s.oy + y0, xs - s.ox + x0; ok = (a >= 0) & (a < H) & (b >= 0) & (b < W * len(things)); o[a[ok], b[ok]] *= 0.62
        ys, xs = np.nonzero(s.on); a, b = ys - s.oy + y0, xs - s.ox + x0; ok = (a >= 0) & (a < H) & (b >= 0) & (b < W * len(things)); o[a[ok], b[ok]] = s.rgb[ys[ok], xs[ok]]
    return np.repeat(np.repeat(np.clip(o, 0, 255).astype(np.uint8), S, 0), S, 1)


if __name__ == "__main__":
    from PIL import Image
    if sys.argv[1] == "beds":
        rows = [laid([f() for f in BEDS[:3]], 50, 72), laid([f() for f in BEDS[3:]], 50, 72)]; Image.fromarray(np.concatenate(rows, 0)).save(sys.argv[2])
    if sys.argv[1] == "bundle": Image.fromarray(laid([pack()], 40, 42, 10)).save(sys.argv[2])
    if sys.argv[1] == "export":                                                                                   # each as a picture of its own, name.originX.originY.png, to be tried in the game
        os.makedirs(sys.argv[2], exist_ok=True); [os.remove(os.path.join(sys.argv[2], f)) for f in os.listdir(sys.argv[2]) if f.endswith(".png")]
        for name, s in [(f.__name__, f()) for f in BEDS] + [("pack", pack())]:
            ys, xs = np.nonzero(s.on); x0, x1, y0, y1 = xs.min(), xs.max() + 1, ys.min(), ys.max() + 1; o = np.zeros((y1 - y0, x1 - x0, 4), np.uint8); o[..., :3] = np.clip(s.rgb[y0:y1, x0:x1], 0, 255); o[..., 3] = 255 * s.on[y0:y1, x0:x1]; Image.fromarray(o).save(os.path.join(sys.argv[2], "%s.%d.%d.png" % (name, s.ox - x0, s.oy - y0)))
