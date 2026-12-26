# More rooms to the tavern (24 December 2026; the owner: "Bedrooms larger and better! More rooms to the tavern!"): what stands in the bedrooms, the bathhouse, the brewhouse, the games room and the pantry. Solids as taproom.py's are, in its colours. tavern.py stands them up.
#
#   python3 -W ignore tools/mockups/tavern_rooms.py out.png

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import DEEP, F, Vox, field, h, ramp, specks, wood  # noqa: E402,F401
from kit import Sheet, hexc  # noqa: E402
import taproom as P  # noqa: E402
from taproom import AMBER, BURGUNDY, CRUST, FIELD, GLASS, MOSSY, NIGHT, OAK, PEWTER, RUSSETY, SLATE, SNOUT, SPRUCE, UNDYED, WINE, bottle, flames, jug, mug, stones  # noqa: E402,F401
from tearoom import BLOOM, BRASS, CEDAR, CLAY, CREAM, FIRE, HONEY, INDIGO, IRON, LACQUER, LEAF, MUSTARD, ORANGE, ROSE, STONE, STRAW, TEAL, WALNUT, books, cabbage, candle, clock, jar  # noqa: E402,F401

COPPER = ramp("#4e2722", "#7a3a28", "#a65532", "#cd7a42", "#e89f5e", "#f8c78a", "#ffeecb")
SOAP = ramp("#6f8f9a", "#8fb0b6", "#b0cdcd", "#cfe4df", "#e7f4ee", "#f7fdf8", "#ffffff")
SOAPY = ramp("#33404c", "#445461", "#586a77", "#70828c", "#8c9ca2", "#adb9bb", "#d3dad8")                       # slate under steam
BATH = ramp("#2c5a66", "#3c7580", "#559497", "#78b3ae", "#a2d0c5", "#cdeadb", "#f0fcf2")
BAIZE = ramp("#1f3a34", "#2a4f42", "#376650", "#4a7f5f", "#669a74", "#8db892", "#c0dcbc")
BRICK = ramp("#4a2a2a", "#6a3b34", "#8c5142", "#aa6a52", "#c48768", "#dba985", "#f0d0ac")


def bricks(x, y, z, top):
    q = np.where(top, y, -z) + 90; c = np.floor(q / 3.4); u = x + 90 + (c % 2) * 3.4; i = np.floor(u / 6.8); a, b = np.mod(u, 6.8), np.mod(q, 3.4); return np.where((a < 0.9) | (b < 0.8), -1.7, 1.3 * (specks(i.astype(int), c.astype(int), 11) - 0.5))


# ------------------------------------------------------------------------------------------------------------ to sleep in

def four_poster(tones=ROSE, who=0, seed=3, wide=44):
    """The good bed: four turned posts, curtains gathered at each, and no roof to it, for one sees into everything here."""
    a = wide / 2; v = Vox(wide + 18, 56, 46); v.add(v.box(-a, a, -46, 0, 0, 7), WALNUT, tone=0.4, tex=wood("x", 5, 3)); v.add((np.abs(v.X) < a) & (v.Y > -49) & (v.Y < -46) & (v.Z < 20 + 4.0 * np.cos(v.X / a * 1.5)), WALNUT, tone=0.8, tex=lambda x, y, z, top: np.where(~top & (np.abs(np.hypot(x, (z - 15) * 1.3) - 5) < 0.8), -1.6, 0)); v.add(v.box(-a, a, -1.8, 0.8, 0, 11), WALNUT, tone=0.7)
    v.add(v.box(-a + 1.4, a - 1.4, -46, -2, 6, 11, 2.2), CREAM, soft=1.0, tone=-0.1); at = (-a / 2 + 0.6, a / 2 - 0.6)
    for x in at: v.add(v.box(x - a / 2 + 2, x + a / 2 - 2, -45, -34, 10, 15.4, 2.8), CREAM, soft=1.7, tone=0.7)
    q = v.box(-a - 0.4, a + 0.4, -29, -0.8, 5, 13.4, 3.0)
    for i, x in enumerate(at):
        if who >> i & 1: q = q | (v.ball(x, -17, 11.0, a / 2 - 1.6, 15, 7.4, 2.5) & (v.Y > -29) & (v.Y < -0.8))
    v.add(q, tones, soft=1.4, tone=0.1, tex=lambda X, Y, Z, top: np.where((np.mod(X + 60, 9) < 1) | (top & (np.mod(Y + 60, 9) < 1)), -0.8, 0) + 0.9 * (np.hypot(np.mod(X + 60, 9) - 5, np.mod(np.where(top, Y, Y - Z) + 60, 9) - 5) < 1.3)); v.add((q & (v.Y < -25.6)) | v.box(-a - 0.6, a + 0.6, -30, -25.8, 7, 14.4, 2.0), CREAM, soft=1.0, tone=0.5)
    for x in (-a, a):
        for y, z in ((-46, 34), (-1, 26)):
            v.add(v.turned(x, y, [(0, 2.6), (3, 2.2), (6, 1.5), (z * 0.5, 1.9), (z * 0.5 + 2, 1.4), (z, 1.4)]), WALNUT, soft=0.8, flat=True, tone=0.9); v.add(v.ball(x, y, z + 1.4, 2.2), BRASS, soft=0.8, tone=0.6)
        s = np.sign(x); v.add(v.turned(x + s * 2.6, -43.6, [(3, 3.0), (10, 2.2), (15, 1.7), (24, 2.8), (32, 3.2)]), tones, soft=0.9, flat=True, tone=0.5, tex=lambda X, Y, Z, top, x=x: -0.9 * (np.mod(X + 60, 2.4) < 0.8) + 1.6 * (np.abs(Z - 15) < 0.8))
    s = v.sheet(); s.heads = [(int(round(x)), -43) for x in at]; return s


def wardrobe(tones=OAK, seed=0, w=28, low=False):
    """Two doors, a cornice, a hat box and a folded blanket on top."""
    H = 22 if low else 36; v = Vox(w + 8, 20, H + 14); a = w / 2; v.add(v.box(-a, a, -13, 0, 2, H), tones, tone=0.0, tex=wood("z", 5, 4 + seed)); [v.add(v.box(x - 1.4, x + 1.4, y, y + 2, 0, 2), WALNUT) for x in (-a + 2, a - 2) for y in (-12, -2)]; v.add(v.box(-a - 1.4, a + 1.4, -14.4, 1.4, H, H + 2.6), tones, tone=0.8)
    for s in (-1, 1): v.add(v.box(min(s * 0.8, s * (a - 1.6)), max(s * 0.8, s * (a - 1.6)), -0.8, 0.9, 4, H - 2), tones, tone=0.7); v.add(v.box(min(s * 3.0, s * (a - 3.8)), max(s * 3.0, s * (a - 3.8)), 0.2, 1.4, H * 0.55, H - 4.6), tones, tone=0.1); v.add(v.box(min(s * 3.0, s * (a - 3.8)), max(s * 3.0, s * (a - 3.8)), 0.2, 1.4, 6.4, H * 0.55 - 2.6), tones, tone=0.1); v.add(v.ball(s * 1.9, 1.6, H * 0.52, 0.9), BRASS, tone=1.0)
    v.add(v.cyl(-a * 0.42, -7, 5.0, H + 2.6, H + (5 if low else 8)), (ROSE, TEAL, MUSTARD)[seed % 3], soft=0.7, flat=True, tone=0.3, tex=lambda x, y, z, top: np.where(~top & (z > H + 3.4), 1.2, 0)); v.add(v.box(a * 0.1, a - 1.4, -12, -2, H + 2.6, H + 5, 1.0), (INDIGO, MUSTARD, LACQUER)[seed % 3], soft=0.8, tone=0.2)
    if not low: v.add(v.box(a * 0.1 + 0.8, a - 2, -11.4, -2.6, H + 5, H + 7.2, 1.0), CREAM, soft=0.8, tone=0.2)
    return v.sheet()


def washstand():
    """A bowl and a jug on a small table, a glass over it, a towel on its rail."""
    v = Vox(34, 18, 44); [v.add(v.box(x - 1.1, x + 1.1, y - 1, y + 1, 0, 12), OAK) for x in (-10, 10) for y in (-10, -1.4)]; v.add(v.box(-11.6, 11.6, -12, 0, 11, 13), OAK, tone=0.7); v.add(v.box(-11, 11, -11.4, -0.8, 4, 5), OAK, tone=0.2); v.add(v.box(-9, 9, -12.6, -11.2, 17, 35), OAK, tone=0.6); v.add(v.box(-7.4, 7.4, -11.6, -10.6, 18.6, 33.4), PEWTER, tone=1.0, tex=lambda x, y, z, top: np.where(np.abs(x - (z - 26) * 0.7 + 1) < 1.6, 1.7, np.where(np.abs(x - (z - 26) * 0.7 - 2.4) < 0.7, 1.2, 0)))
    v.add(v.turned(-2.6, -5.4, [(13, 2.4), (14.6, 4.4), (17, 5.6)]), CREAM, soft=0.8, flat=True, tone=0.4); v.add(v.cyl(-2.6, -5.4, 4.6, 16.0, 16.6), BATH, flat=True, tone=0.4); jug(v, 6.6, -5.0, 13, CREAM, 0.85); v.add(v.box(11.4, 13.4, -9, -2, 3.4, 11, 0.8), ROSE, soft=0.7, tone=0.4, tex=lambda x, y, z, top: np.where(np.abs(z - 5.4) < 0.6, 1.6, 0)); return v.sheet()


def writing_table(w=38, seed=0):
    """By a window: a letter begun, ink, a candle, a small vase; a chair is the player's own affair."""
    v = Vox(w + 8, 22, 32); a = w / 2; [v.add(v.box(x - 1.2, x + 1.2, y - 1.2, y + 1.2, 0, 11), WALNUT, tone=0.4) for x in (-a + 2, a - 2) for y in (-13, -1.8)]; v.add(v.box(-a, a, -15, 0, 10.6, 13), WALNUT, tone=0.9, tex=wood("x", 5, 7 + seed)); v.add(v.box(-a + 3, a - 3, -1.4, 0.4, 7, 10.6), WALNUT, tone=0.5); v.add(v.ball(0, 0.9, 8.8, 1.0), BRASS, tone=0.8)
    v.add(v.box(-7, 3, -9.6, -3, 13, 13.7), CREAM, tone=0.9, tex=lambda x, y, z, top: np.where(top & (np.mod(y + 60, 2) < 0.9) & (np.abs(x + 2) < 3.6), -2.4, 0)); v.add(v.cyl(6.4, -6, 1.6, 13, 15.4), INDIGO, flat=True, tone=-0.4); v.add(v.tube([(6.6, -6, 15), (9.6, -7, 21)], 0.6), CREAM, tone=0.8); candle(v, -a + 5, -10.6, 13); v.add(v.turned(a - 5, -10, [(13, 1.8), (15, 2.4), (18, 1.2)]), TEAL, soft=0.7, flat=True)
    for k in range(5): q = k * 1.26 + seed; v.add(v.tube([(a - 5, -10, 18), (a - 5 + 2.6 * np.cos(q), -10 + 2 * np.sin(q), 21.4)], 0.5), LEAF, tone=0.4); v.add(v.ball(a - 5 + 2.8 * np.cos(q), -10 + 2.2 * np.sin(q), 22.2, 1.3), (MUSTARD, ORANGE, ROSE)[k % 3], soft=0.5, tone=0.7)
    return v.sheet()


def chair(tones=OAK, way="back"):
    """A plain chair at a table; `way` where whoever sits on it looks."""
    v = Vox(22, 20, 26); s = 1 if way == "front" else -1; [v.add(v.box(x - 1, x + 1, y - 1, y + 1, 0, 7), tones, tone=0.0) for x in (-5, 5) for y in (-11, -2)]; v.add(v.box(-6.4, 6.4, -12.4, -0.6, 6.6, 8.6), tones, tone=0.6); yb = -11.6 if way == "front" else -1.4
    for x in (-5.4, 0, 5.4): v.add(v.box(x - 0.9, x + 0.9, yb - 0.9, yb + 0.9, 8, 19), tones, tone=0.4)
    v.add(v.box(-6.6, 6.6, yb - 1.1, yb + 1.1, 16.6, 20), tones, tone=0.8); return v.sheet()


def iron_stove(t=0.0, pipe=30):
    """A round-bellied stove, a kettle on it, its pipe going up."""
    v = Vox(26, 22, 60); [v.add(v.box(x - 1.2, x + 1.2, y - 1.2, y + 1.2, 0, 4), IRON) for x in (-5, 5) for y in (-12, -4)]; v.add(v.turned(0, -8, [(3, 6.0), (6, 8.2), (13, 8.4), (19, 6.4), (21, 7.6), (22.6, 7.6)]), IRON, soft=1.2, flat=True, tone=0.3); m = (np.abs(v.X) < 4) & (v.Y > -4) & (v.Z > 7) & (v.Z < 13.4); v.add(m & (v.Y < 0.6) & v.turned(0, -8, [(3, 6.4), (6, 8.6), (13, 8.8), (19, 6.8)]), FIRE, shine=1, tone=0.3, tex=lambda x, y, z, top: 1.6 * np.sin(x * 1.3 + 7 * t) * 0.5 + 1.4 - 0.4 * (z - 7) - 3.4 * (np.mod(x + 60, 2.6) < 0.8))
    v.add(v.tube([(0, -12, 22, 2.2), (0, -12, pipe, 2.2), (0, -14.6, pipe + 2.4, 2.2), (0, -18, pipe + 2.6, 2.2)], 2.2), IRON, soft=0.8, tone=0.8, tex=lambda x, y, z, top: np.where(np.mod(z, 9) < 1.2, 0.9, 0)); v.add(v.turned(0.6, -5.4, [(22.6, 3.4), (25, 4.0), (28, 2.4)]), COPPER, soft=0.9, flat=True, tone=0.4); v.add(v.ball(0.6, -5.4, 28.8, 0.9), BRASS, tone=0.6); return v.sheet()


PICTURES = (("..tttttttttt..", ".ttttbbtttttt.", "tttbbBbbtttttt", "ttbbBBBbttttgg", "ttbbbbbbtgggGG", "ggggwwgggGGGgg", "GggGwwGgggggGg"), ("oooooooooooooo", "ooooosssooooyo", "oooosssssooyYy", "ooossssssspooy", "oosssssssPpooo", "OOOsOssOsOOOOO", "OOOOOOOOOOOOOO"),
            ("iiiiiiiicciiii", "iiicwiiiiiccii", "iiicwwiiiiiiii", "iiicwwwiiiiiii", "IIIdddddIIIIII", "IwIIdddIIwIIII", "IIIIIIIIIIIwII"), ("iiiiiiiiiiiyyi", "iiiiiwiiiiiyyi", "iiiiwWWiiiiiii", "iiiwWmMMiwiiii", "iimmMMMMmmMiii", "gmmmMMMMMmMMgg", "gggggGgggGgggg"), ("hhhhhhhhhhhhhh", "hhhhhhyyhhhhhh", "hhhhyyYYyyhhhh", "hhhyyYYYYyyhhh", "rrrryYYYYyrrRR", "rrRRrrrrrrRRRR", "RRRRRRRRRRRRRR"))
PAINT = dict(t="#6fb3ae", b="#e58ba4", B="#f8bcc8", g="#6f9c52", G="#4f7a42", w="#fbf1dc", o="#7c8f58", O="#5a6d42", s="#4b4757", p="#f0a0a4", P="#c96f80", y="#f1c057", Y="#fff0b8", i="#6f8fbd", c="#d8e4f2", I="#3f5a8c", d="#6b4632", m="#7a7488", M="#5b566c", W="#d6d2da", r="#8a4038", R="#6a2f2c", k="#d7d0ca", h="#f2c49a", e="#3a2630", v="#4f3d5e")


def painting(k=0):
    """A small picture in a frame, on the wall's own face: a cherry in flower, the mole by the fire, a ship, a mountain, somebody's grandmother."""
    v = Vox(26, 6, 20); v.add(v.box(-9, 9, -1.4, 0.4, 3.2, 13.6), BRASS if k % 2 else OAK, tone=0.8); v.add(v.box(-7, 7, 0, 1.0, 5, 12), CREAM); s = v.sheet(); x0, y0 = -7, None; ys, xs = np.nonzero(s.on); top = ys.min() - s.oy
    for j, r in enumerate(PICTURES[k % 5]):
        for i, c in enumerate(r):
            if c != ".": s.put(x0 + i, top + 3 + j, hexc(PAINT[c]))
    s.glow = None; return s


def flower_table(seed=0):
    """A small round table by the wall, with what was in flower that morning."""
    v = Vox(24, 18, 36); v.add(v.turned(0, -7, [(0, 4.4), (1.4, 3.6), (2.4, 1.2), (10, 1.2)]), WALNUT, soft=0.8, flat=True, tone=0.4); v.add(v.cyl(0, -7, 8.0, 10, 12), WALNUT, soft=0.4, flat=True, tone=0.8); v.add(v.turned(0, -7, [(12, 2.4), (15, 3.6), (18, 2.0), (19, 2.4)]), (TEAL, CREAM, INDIGO)[seed % 3], soft=0.8, flat=True, tone=0.3)
    for k in range(11): q = k * 2.4 + seed; r = 2 + 4.4 * h(k, seed, 1); z = 23 + 6 * h(k, seed, 2); v.add(v.tube([(0, -7, 18), (r * np.cos(q), -7 + r * 0.7 * np.sin(q), z)], 0.5), LEAF, tone=0.0); v.add(v.ball(r * np.cos(q), -7 + r * 0.7 * np.sin(q), z + 0.6, 1.9, 1.6, 1.6), ((ORANGE, MUSTARD, LACQUER), (ROSE, CREAM, BLOOM), (MUSTARD, INDIGO, CREAM))[seed % 3][k % 3], soft=0.7, tone=0.6)
    return v.sheet()


def trunk(tones=OAK, seed=0):
    """A traveller's trunk with bands of iron."""
    v = Vox(34, 18, 20); v.add(v.box(-12, 12, -12, 0, 0, 8), tones, tone=0.0, tex=wood("x", 4, 5 + seed)); v.add((np.abs(v.X) < 12.4) & (np.hypot((v.Y + 6) / 6.6, (v.Z - 8) / 4.8) < 1) & (v.Z > 8), tones, soft=0.9, tone=0.5, tex=wood("x", 4, 9 + seed)); [v.add((np.abs(v.X - x) < 1.2) & ((np.hypot((v.Y + 6) / 7.2, (v.Z - 8) / 5.4) < 1) & (v.Z > 8) | v.box(-13, 13, -12.6, 0.6, 0, 8)), IRON, tone=0.9) for x in (-8, 8)]; v.add(v.box(-1.8, 1.8, -0.4, 1.2, 5.4, 9.4), BRASS, tone=0.8); return v.sheet()


# ------------------------------------------------------------------------------------------------------------ to bathe in

def tub(t=0.0, who=False, r=21.0):
    """A tub as broad as a cart, of staves and copper hoops, full of hot water and foam; steps of a stool to get in."""
    v = Vox(int(2 * r) + 12, int(2 * r * 0.82) + 6, 22); y0 = -r * 0.82 - 0.4; an = np.arctan2(v.Y - y0, v.X); stave = lambda x, y, z, top: np.where(np.mod(np.arctan2(y - y0, x) * r / 4.4 + 60, 1.0) < 0.2, -1.2, 0.5 * (specks(np.floor(np.arctan2(y - y0, x) * r / 4.4 + 60).astype(int), 0 * np.floor(z).astype(int), 5) - 0.5))
    v.add(v.cyl(0, y0, r, 0, 12, ry=r * 0.82, r1=r + 0.6), CEDAR, soft=0.8, flat=True, tone=0.6, tex=stave); [v.add(v.cyl(0, y0, r + 0.7, z, z + 1.6, ry=(r + 0.7) * 0.82), COPPER, soft=0.6, flat=True, tone=0.6) for z in (2.4, 8.4)]; v.cut(v.cyl(0, y0, r - 2.6, 5, 20, ry=(r - 2.6) * 0.82))
    v.add(v.cyl(0, y0, r - 2.6, 7.6, 9.2, ry=(r - 2.6) * 0.82), BATH, flat=True, soft=0.2, tone=0.3, tex=lambda x, y, z, top: 1.3 * (field(x + 60 + 4 * np.sin(t), y * 1.6 + 60 + 3 * np.cos(t * 0.8), 6, 4) - 0.5) + 1.3 * ((np.abs(field(x + 40, y * 1.7 + 40 + 2 * np.sin(t), 7, 9) - 0.5) < 0.035)))
    for k in range(13):
        q = 0.4 + k * 0.483; rr = (r - 6.2) * (0.80 + 0.25 * h(k, 3)); x, y = rr * np.cos(q), y0 + rr * 0.82 * np.sin(q)
        if who and abs(x) < 9 and y > y0 - 9 and y < y0 + 9: continue
        v.add(v.ball(x, y, 9.4, 2.8 + 1.6 * h(k, 5), None, 1.9), SOAP, soft=1.0, tone=0.7 + 0.5 * (h(k, 6) - 0.5))
    return v.sheet()


def towels(w=30):
    """Towels on a rack, and a pair of slippers under it."""
    v = Vox(w + 6, 14, 30); a = w / 2; [v.add(v.box(x - 1, x + 1, -6, -4, 0, 22), OAK, tone=0.3) for x in (-a, a)]; [v.add(v.tube([(-a, -5, z), (a, -5, z)], 0.9), OAK, tone=0.8) for z in (21, 12)]
    for k, (x, c) in enumerate(((-a + 6, CREAM), (a - 7, ROSE))): v.add(v.box(x - 4.4, x + 4.4, -7.4, -2.6, 9.4 + 2 * k, 23.0, 1.2), c, soft=0.8, tone=0.4, tex=lambda X, Y, Z, top, k=k: np.where(np.abs(Z - 12.4 - 2 * k) < 0.7, -1.2, np.where(np.mod(X + 60, 3) < 0.7, -0.4, 0)))
    v.add(v.box(-2, 4, -7.2, -3, 6, 13.4, 1.0), TEAL, soft=0.8, tone=0.4); [v.add(v.ball(x, -2.2, 1.0, 1.6, 2.6, 1.2), LACQUER, soft=0.8, tone=0.4) for x in (-3.4, 0.6)]; return v.sheet()


def bath_stove(t=0.0):
    """A boiler of copper on a hearth of brick, which feeds the tubs."""
    v = Vox(44, 26, 58); v.add(v.box(-17, 17, -18, 0, 0, 13), BRICK, tone=0.0, tex=bricks); v.cut(v.box(-6, 6, -9, 1, 2, 9.4)); v.add(v.box(-6, 6, -9, -1.0, 2, 5.4), FIRE, shine=1, tone=0.4, tex=lambda x, y, z, top: 0.9 + 2.4 * (field(x + 50, y * 1.2 + 50 - t * 2, 2.6, 5) - 0.5) - 0.9 * (np.abs(x) > 4.6)); v.add(v.box(-18, 18, -19, 1, 13, 15), FIELD, tone=0.6)
    v.add(v.turned(0, -9.6, [(15, 11.4), (17, 12.4), (29, 12.4), (33, 9.0), (36, 4.0)]), COPPER, soft=1.3, flat=True, tone=0.4, tex=lambda x, y, z, top: np.where(np.abs(z - 17.4) < 0.8, 1.2, np.where(np.abs(z - 28.4) < 0.8, 1.2, 0))); v.add(v.tube([(0, -9.6, 35, 2.0), (0, -9.6, 40, 2.0), (0, -13, 43, 2.0), (0, -20, 43, 2.0)], 2.0), COPPER, soft=0.8, tone=0.2); v.add(v.tube([(12, -7, 21), (17.6, -5, 21), (18.4, -3, 14)], 1.3), COPPER, tone=0.8); v.add(v.ball(15, -5.2, 22.4, 1.6), LACQUER, soft=0.6, tone=0.6); return v.sheet()


def buckets():
    """Two buckets, one with a brush in it, and a cake of soap on a stool."""
    v = Vox(36, 16, 20)
    for x, c in ((-9, OAK), (1, CEDAR)): v.add(v.turned(x, -6, [(0, 3.4), (8, 4.6)]), c, soft=0.7, flat=True, tone=0.4, tex=lambda X, Y, Z, top: np.where(np.abs(Z - 5.6) < 0.7, -1.8, 0)); v.add(v.cyl(x, -6, 3.7, 7.0, 8.2), BATH, flat=True, tone=0.2)
    v.add(v.tube([(-9, -6, 8), (-5.6, -8, 15)], 0.7), HONEY, tone=0.9); v.add(v.box(9, 16, -9, -2.6, 5, 6.6), OAK, tone=0.8); [v.add(v.box(x, x + 1.2, y, y + 1.2, 0, 5), OAK) for x in (9.6, 14.4) for y in (-8, -4)]; v.add(v.box(10.6, 14.6, -7.4, -4.4, 6.6, 8.4, 0.8), ROSE, soft=0.7, tone=0.9); return v.sheet()


# ------------------------------------------------------------------------------------------------------------ to brew in

def kettle(t=0.0):
    """The brewing kettle: a great onion of copper on bricks, a fire under it, its neck bent over into the wall."""
    v = Vox(66, 36, 74); v.add(v.box(-22, 22, -27, 0, 0, 14), BRICK, tone=0.0, tex=bricks); m = (np.abs(v.X) < 8) & (v.Z < 6 + 4.4 * np.sqrt(np.clip(1 - (v.X / 8) ** 2, 0, 1))); v.cut(m & (v.Y > -12) & (v.Z > 1)); v.add(m & (v.Y > -12) & (v.Y < -1.0) & (v.Z > 1) & (v.Z < 5.4), FIRE, shine=1, tone=0.4, tex=lambda x, y, z, top: 0.9 + 2.4 * (field(x + 50, y * 1.2 + 50 - t * 2, 3.0, 5) - 0.5) - 0.9 * (np.abs(x) > 6.2)); v.add(v.box(-23, 23, -28, 1, 14, 16.4), FIELD, tone=0.6)
    v.add(v.turned(0, -14, [(16, 15.4), (19, 18.4), (28, 19.4), (36, 16.4), (43, 9.4), (49, 5.0), (52, 4.0)]), COPPER, soft=1.6, flat=True, tone=0.4, tex=lambda x, y, z, top: np.where(np.abs(z - 22) < 0.8, 1.3, 0) - 0.8 * (np.abs(z - 23.4) < 0.6) + np.where((np.abs(z - 22) < 0.8) & (np.mod(np.arctan2(y + 14, x) * 9 + 60, 3) < 1), 1.0, 0)); v.add(v.tube([(0, -14, 50, 4.2), (0, -14.6, 56, 3.6), (6, -16, 59, 3.2), (17, -20, 57, 2.8), (24, -26, 50, 2.5), (26, -30, 44, 2.4)], 3), COPPER, soft=0.9, tone=0.5)
    v.add((np.hypot(v.X - 1, v.Z - 31) < 4.4) & (v.Y > -6) & v.turned(0, -14, [(16, 16.2), (19, 19.2), (28, 20.2), (36, 17.2), (43, 10.2)]), BRASS, tone=0.9, soft=0.4); v.add(v.tube([(-15, -3, 20), (-17, 1.4, 18), (-17, 1.6, 14)], 1.2), BRASS, tone=0.9); v.add(v.ball(-15.6, -0.6, 22, 1.5), LACQUER, soft=0.6, tone=0.6); return v.sheet()


def casks(n=3, high=1):
    """Great casks on their sides in a cradle, a tap in each, a chalk mark on their heads."""
    w = 21 * n; v = Vox(w + 8, 30, 46); a = w / 2; [v.add(v.box(-a, a, y, y + 2.6, 0, 3.4), OAK, tone=-0.2) for y in (-22, -5)]
    for row in range(high):
        for k in range(n - row):
            x, z = -a + 10.5 * (row + 1) + 21 * k, 12.6 + 17 * row; q = np.hypot(v.X - x, v.Z - z); bulge = 9.8 - 0.012 * (v.Y + 13) ** 2; body_ = (q < bulge) & (v.Y > -25) & (v.Y < -1); v.add(body_, CEDAR, soft=1.4, tone=0.3, tex=lambda X, Y, Z, top, x=x, z=z: np.where(np.mod(np.arctan2(Z - z, X - x) * 3.2 + 60, 1) < 0.2, -0.8, 0)); [v.add((q < bulge + 0.5) & (np.abs(v.Y - y) < 1.1) & (q > bulge - 2), IRON, soft=0.8, tone=0.9) for y in (-21, -5)]
            v.cut((q < 7.6) & (v.Y > -2.6)); v.add((q < 7.8) & (v.Y > -4) & (v.Y < -2.4), OAK, tone=0.7, tex=lambda X, Y, Z, top, x=x: np.where(np.mod(X - x + 60.5, 3.4) < 0.8, -1.0, 0)); v.add(v.tube([(x, -2.4, z - 4.4), (x, 1.6, z - 4.4), (x, 2.0, z - 6.4)], 0.9), BRASS, tone=0.9); m = (np.abs(v.X - x + 0.4) < 2.2 - 0.9 * k % 2) & (np.abs(v.Z - z - 1.8) < 0.7) & (v.Y > -2.7) & (v.Y < -1.8); v.add(m, CREAM, tone=0.8)
    return v.sheet()


def vat(t=0.0):
    """An open vat, malt and hot water in it, a paddle left standing."""
    v = Vox(46, 36, 40); y0 = -15.4; v.add(v.cyl(0, y0, 17.4, 0, 16, ry=14.2, r1=16.6), OAK, soft=1.0, flat=True, tone=0.3, tex=lambda x, y, z, top: np.where(np.mod(np.arctan2(y - y0, x) * 4.0 + 60, 1) < 0.2, -1.2, 0)); [v.add(v.cyl(0, y0, 17.9, z, z + 1.6, ry=14.7), IRON, soft=0.6, flat=True, tone=0.9) for z in (3, 11.4)]; v.cut(v.cyl(0, y0, 14.6, 8, 20, ry=11.8)); v.add(v.cyl(0, y0, 14.6, 11, 12.6, ry=11.8), AMBER, flat=True, soft=0.3, tone=-0.2, tex=lambda x, y, z, top: 1.6 * (field(x + 60 + 3 * np.sin(t), y * 1.5 + 60, 4.4, 6) - 0.45) + 1.6 * (field(x + 20, y * 1.5 + 20 + 2 * np.cos(t), 5, 12) > 0.66))
    v.add(v.tube([(3, y0 + 2, 11), (8, y0 - 4, 34)], 1.0), HONEY, tone=0.8); v.add(v.box(6.6, 9.8, y0 - 5.2, y0 - 3.2, 32, 34), HONEY, tone=1.0); return v.sheet()


def malt(seed=0):
    """Three sacks leaning on one another, one open."""
    v = Vox(44, 22, 26)
    for k, (x, y, r, z) in enumerate(((-10, -10, 7.4, 15), (8, -11, 7.0, 16), (-1, -5.6, 7.2, 12))): v.add(v.turned(x, y, [(0, r - 0.8), (3, r), (z - 5, r - 0.6), (z - 2, r - 3.4), (z, r - 2.4)]), STRAW, soft=1.2, flat=True, tone=-0.2 - 0.3 * (k == 1), tex=lambda X, Y, Z, top: 0.6 * (np.mod(X + Z + 60, 3) < 1) - 0.3)
    v.add(v.cyl(-1, -5.6, 4.4, 11, 12.6), CRUST, flat=True, tone=0.4, tex=lambda x, y, z, top: 2.0 * (specks(np.floor(x).astype(int), np.floor(y).astype(int), 5) - 0.5)); v.add(v.tube([(1, -5, 12), (4.4, -4.4, 17)], 0.7), OAK, tone=0.8); return v.sheet()


def hops(w=60):
    """Hops hung to dry along a wall, green cones on their bines, under the beam."""
    v = Vox(w + 6, 8, 20); a = w / 2; z0 = lambda x: 13.4 - 2.6 * abs(np.sin((x + a) * np.pi / (w / 3))); v.add(v.tube([(x, -1, z0(x)) for x in np.linspace(-a, a, 40)], 0.8), LEAF, tone=-0.6)
    for k in range(int(w / 2.6)): x = -a + 1.6 + 2.6 * k; z = z0(x) - 1.8 - 3.0 * h(k, 1); v.add(v.ball(x, -0.4 + 0.8 * h(k, 3), z, 1.5, 1.3, 1.8), LEAF if k % 3 else MOSSY, soft=0.7, tone=0.7 + 0.8 * (h(k, 2) - 0.5))
    return v.sheet()


# ------------------------------------------------------------------------------------------------------------ to play in

def bagatelle():
    """A table laid with green cloth, balls of bone on it, pockets of leather, two cues."""
    v = Vox(74, 38, 22); a, b = 32, 28; [v.add(v.turned(x, y, [(0, 2.8), (2, 2.0), (6, 2.8), (9, 2.2)]), OAK, soft=0.8, flat=True, tone=0.2) for x in (-a + 4, a - 4) for y in (-b + 3, -4)]; v.add(v.box(-a, a, -b, 0, 8, 13), OAK, tone=0.2, tex=wood("x", 5, 4)); v.add(v.box(-a, a, -b, 0, 13, 14.6), OAK, tone=0.9); v.cut(v.box(-a + 3, a - 3, -b + 3, -3, 12.4, 18)); v.add(v.box(-a + 3, a - 3, -b + 3, -3, 11.4, 12.6), BAIZE, tone=0.3, soft=0.2, tex=lambda x, y, z, top: 0.6 * (field(x + 60, y + 60, 6, 5) - 0.5) - 0.7 * (y < -b + 5) - 0.5 * (x < -a + 5))
    [v.add(v.cyl(x, y, 2.2, 12.6, 14.9), SLATE, flat=True, tone=-1.0) for x in (-a + 3.4, 0, a - 3.4) for y in (-b + 3.2, -3.2)]
    for x, y, c in ((-12, -13, CREAM), (8, -17, LACQUER), (11.4, -13.6, MUSTARD), (12, -18.4, TEAL), (17, -9, INDIGO), (-20, -18, WINE)): v.add(v.ball(x, y, 14.2, 1.7), c, soft=0.8, tone=0.6)
    v.add(v.tube([(-29, -6.6, 15), (-15, -12, 15)], 0.7), HONEY, tone=1.0); return v.sheet()


def cue_rack():
    v = Vox(26, 8, 44); v.add(v.box(-10, 10, -3, 0, 13, 15), OAK, tone=0.4); v.add(v.box(-10, 10, -3, 0, 32, 34), OAK, tone=0.6); [v.add(v.tube([(x, -0.8, 12), (x + 0.4, -0.8, 38)], 0.7), HONEY if k % 2 else CEDAR, tone=0.9) for k, x in enumerate((-7, -2.4, 2.4, 7))]; return v.sheet()


def trophies(w=40):
    """A shelf of what somebody once brought home: a jar with something in it, a horn, a shell, a cup."""
    v = Vox(w + 6, 12, 46); a = w / 2; v.add(v.box(-a, a, -7, 0, 19, 21), OAK, tone=0.6); [v.add(v.box(x - 1, x + 1, -5, -1, 14, 19), OAK, tone=0.1) for x in (-a + 4, a - 4)]
    v.add(v.turned(-a + 6, -3.6, [(21, 4.0), (30, 4.0), (32, 2.6)]), GLASS, soft=0.9, flat=True, tone=0.8); v.add(v.ball(-a + 6, -1.6, 24.6, 2.6, 1.6, 2.2), MOSSY, soft=0.7, tone=1.0); v.add(v.cyl(-a + 6, -3.6, 3.0, 32, 34), CRUST, flat=True); v.add(v.tube([(-3, -3.4, 22, 2.4), (-1.4, -3.4, 27, 1.8), (2.4, -3.4, 30, 1.0), (4.4, -3.4, 30.4, 0.5)], 2), CREAM, tone=0.2); v.add(v.box(-6, 0, -5.4, -1.4, 21, 22.6), WALNUT)
    v.add(v.turned(a - 5, -3.4, [(21, 2.8), (22.4, 1.0), (25, 1.0), (26, 3.0), (31, 3.8)]), BRASS, soft=0.8, flat=True, tone=0.7); v.add(v.tube([(a - 5 - 3.6, -3.4, 30), (a - 11, -3.4, 28.6), (a - 8.6, -3.4, 26.4)], 0.7), BRASS, tone=0.8); return v.sheet()


def piano():
    """An upright one, out of tune since before Holger's time, a candle at each end, a song on its stand."""
    v = Vox(50, 26, 44); a = 21; v.add(v.box(-a, a, -20, -9, 0, 28), WALNUT, tone=0.3, tex=wood("z", 6, 5)); v.add(v.box(-a - 1, a + 1, -21, -8, 28, 30), WALNUT, tone=0.9); v.add(v.box(-a + 1.4, a - 1.4, -9.4, -8.2, 17.4, 26.4), MOSSY, tone=-0.6, tex=lambda x, y, z, top: np.where(np.mod(x + z + 60, 4) < 1, 0.8, 0)); [v.add(v.box(x - 1.6, x + 1.6, -9, 0, 0, 13), WALNUT, tone=0.5) for x in (-a + 1.6, a - 1.6)]; v.add(v.box(-a, a, -9, 0.6, 12, 14.4), WALNUT, tone=0.7)
    v.add(v.box(-a + 3, a - 3, -8, -1, 14.4, 15.8), CREAM, tone=0.9, tex=lambda x, y, z, top: np.where(top & (np.mod(x + 60, 2.6) < 0.8), -1.8, 0)); m = v.box(-a + 3, a - 3, -8, -4.2, 15.6, 17.0) & (np.isin(np.mod(np.floor((v.X + 60) / 2.6), 7), (0, 1, 3, 4, 5))) & (np.mod(v.X + 61.3, 2.6) < 1.4); v.add(m, SLATE, tone=-0.6); v.add(v.box(-6, 6, -8.4, -7, 18, 26), CREAM, tone=0.8, tex=lambda x, y, z, top: np.where(np.mod(z + 60, 2) < 0.8, -1.8, np.where(np.abs(x) < 0.6, -1.2, 0)))
    candle(v, -a + 4, -14, 30); candle(v, a - 4, -14, 30); mug(v, 5, -14, 30); return v.sheet()


# ------------------------------------------------------------------------------------------------------------ to keep and to bake

def oven(t=0.0):
    """The bread oven: a dome of brick and clay, its mouth bright, loaves on the ledge."""
    v = Vox(56, 34, 46); v.add(v.box(-20, 20, -26, 0, 0, 12), FIELD, soft=0.6, tone=0.2, tex=stones); v.add(v.box(-21, 21, -27, 1.4, 12, 14.4), FIELD, tone=0.8); v.add(v.ball(0, -14, 14, 19, 13, 19) & (v.Z > 14), BRICK, soft=1.5, tone=0.5, tex=bricks); m = (np.abs(v.X) < 7.4) & (v.Z > 14.4) & (v.Z < 18 + 5.4 * np.sqrt(np.clip(1 - (v.X / 7.4) ** 2, 0, 1))); v.cut(m & (v.Y > -10)); v.add(m & (v.Y > -10) & (v.Y < -1.6) & (v.Z < 18.4), FIRE, shine=1, tone=0.3, tex=lambda x, y, z, top: 0.9 + 2.4 * (field(x + 50, y * 1.2 + 50 - t * 2, 3.0, 5) - 0.5) - 0.9 * (np.abs(x) > 5.8)); r = (np.abs(v.X) < 9.6) & (v.Z > 14.4) & (v.Z < 18 + 7.6 * np.sqrt(np.clip(1 - (v.X / 9.6) ** 2, 0, 1))) & ~m & (v.Y > -7) & (v.Y < -1.4); v.add(r, FIELD, soft=0.6, tone=0.6, tex=lambda x, y, z, top: np.where(np.mod(np.arctan2(z - 18, x) * 5 + 60, 1.6) < 0.4, -1.6, 0))
    v.add(v.cyl(0, -20, 4, 30, 42), BRICK, soft=0.8, flat=True, tone=0.2); [v.add(v.ball(x, -1.6, 15.6, 3.6, 2.4, 2.2), CRUST, soft=0.9, tone=0.7, tex=lambda X, Y, Z, top, x=x: np.where(np.mod(X - x + 60, 2.6) < 0.7, 1.3, 0)) for x in (-14, 14)]; return v.sheet()


def pantry(w=44, seed=0):
    """Shelves: wheels of cheese, jars, loaves, a ham."""
    v = Vox(w + 6, 16, 54); a = w / 2; [v.add(v.box(x - 1.2, x + 1.2, -9, 0, 0, 42), OAK, tone=0.2) for x in (-a + 1, a - 1)]; v.add(v.box(-a, a, -9.4, -8.4, 0, 42), OAK, tone=-0.7)
    for k, z in enumerate((3, 15, 27, 40)): v.add(v.box(-a, a, -9, 0, z, z + 1.8), OAK, tone=0.7)
    for x in (-a + 9, -a + 22, a - 9): v.add(v.cyl(x, -4.4, 6.0, 4.8, 9.2, ry=4.0), MUSTARD, soft=0.6, flat=True, tone=0.5 + 0.4 * (h(int(x), seed) - 0.5))
    v.add((np.abs(np.arctan2(v.Y + 4.4, v.X - a + 9) - 0.9) < 0.36) & v.cyl(a - 9, -4.4, 6.2, 4.6, 9.6, ry=4.2), CREAM, tone=0.6)
    for k in range(int((w - 8) / 6.4)): x = -a + 6 + 6.4 * k; jar(v, x, -4.4, 16.8, 2.6, 5.2, (CLAY, TEAL, CREAM, LEAF, ROSE, ORANGE)[int(6 * h(k, seed, 4))], label=k % 2 == 0)
    for k, x in enumerate((-a + 8, -a + 19, a - 14)): v.add(v.ball(x, -4.4, 31.4, 5.0, 3.0, 2.9), CRUST, soft=0.9, tone=0.5, tex=lambda X, Y, Z, top, x=x: np.where(np.mod(X - x + 60, 3) < 0.8, 1.2, 0))
    v.add(v.turned(-a + 7, -4.4, [(41.8, 2.8), (46, 3.6), (49, 1.4), (51, 1.6)]), CLAY, soft=0.8, flat=True, tone=0.3); v.add(v.box(a - 20, a - 6, -8, -1.4, 41.8, 46, 0.6), STRAW, soft=0.7, tone=0.1, tex=lambda x, y, z, top: 0.8 * (np.mod(x + np.floor(z) * 1.5 + 60, 3) < 1.4) - 0.4); cabbage(v, 0, -4.4, 41.8); return v.sheet()


def ham():
    """Two hams and a string of sausages over the table."""
    v = Vox(40, 8, 40); v.add(v.tube([(-17, -2, 36), (17, -2, 36)], 0.8), IRON, tone=0.8)
    for x in (-11, 1): v.add(v.tube([(x, -2, 36), (x, -2, 31)], 0.5), STRAW); v.add(v.turned(x, -2, [(17, 1.4), (20, 3.8), (25, 4.4), (29, 2.2), (31, 1.0)]), WINE, soft=0.9, flat=True, tone=0.9, tex=lambda X, Y, Z, top: np.where(Z < 20, 1.6, 0))
    [v.add(v.ball(11 + 1.4 * (k % 2), -1.6, 33 - 3.4 * k, 1.7, 1.5, 2.0), RUSSETY, soft=0.7, tone=0.4) for k in range(5)]; return v.sheet()


# ------------------------------------------------------------------------------------------------------------ and out of doors

def tree_bench(r=26.0):
    """A bench that goes all the way round a tree, as if the tree had asked for it: the far half (one sees it first), and the near half, which goes over the trunk's foot."""
    out = []
    for near in (False, True):
        v = Vox(int(2 * r) + 12, 48, 14, front=6); y0 = -18.0; an = np.arctan2((v.Y - y0) / 0.74, v.X); q = np.hypot(v.X, (v.Y - y0) / 0.74); half = v.Y > y0 if near else v.Y <= y0
        for k in range(10):
            a = 0.31 + k * 0.6283; x, y = (r - 3) * np.cos(a), y0 + (r - 3) * 0.74 * np.sin(a)
            if (y > y0) == near: v.add(v.box(x - 1.3, x + 1.3, y - 1.2, y + 1.2, 0, 6), OAK, tone=-0.2)
        m = (q < r) & (q > r - 9.4) & (v.Z > 5.6) & (v.Z < 7.8) & half; v.add(m, HONEY, tone=0.15, tex=lambda x, y, z, top: np.where(np.mod(np.arctan2((y - y0) / 0.74, x) * 4.4 + 60, 1.0) < 0.10, -1.8, 0) + np.where(top & (np.abs(np.hypot(x, (y - y0) / 0.74) - r + 4.7) < 0.5), -1.3, 0)); s = v.sheet(); s.oy += 0; out.append(s)
    return out


def porch_chair(rock=0.0, tones=OAK):
    """A rocking chair, a blanket over its arm."""
    v = Vox(28, 22, 30); [v.add(v.tube([(x, -16, 2.4), (x, -8, 0.8), (x, 0, 2.0)], 0.9), tones, tone=0.2) for x in (-6.4, 6.4)]; [v.add(v.box(x - 0.9, x + 0.9, y - 0.9, y + 0.9, 1.4, 12 if y > -6 else 8), tones, tone=0.4) for x in (-6.4, 6.4) for y in (-12.4, -2.4)]; v.add(v.box(-7.4, 7.4, -13.6, -1.6, 7, 9), tones, tone=0.7); v.add(v.box(-5.6, 5.6, -12.4, -2.6, 9, 11, 1.0), BURGUNDY, soft=0.9, tone=0.8)
    for x in (-5, 0, 5): v.add(v.box(x - 1.3, x + 1.3, -14.6, -13.0, 9, 24), tones, tone=0.5)
    v.add(v.box(-7.6, 7.6, -15.2, -12.8, 21.4, 25), tones, tone=0.9); [v.add(v.box(x - 1.1, x + 1.1, -13, -1.6, 12, 13.6), tones, tone=0.9) for x in (-7, 7)]; v.add(v.box(5.4, 9, -10, -4.6, 6, 14.6, 0.8), SPRUCE, soft=0.8, tone=1.2, tex=lambda x, y, z, top: np.where(np.mod(z + 60, 3) < 1, 1.4, 0)); return v.sheet()


if __name__ == "__main__":
    from PIL import Image
    import tavern as V
    S = [four_poster(), wardrobe(), wardrobe(CEDAR, 1), washstand(), writing_table(), chair(), iron_stove(), *(painting(k) for k in range(5)), flower_table(0), flower_table(1), trunk(), tub(), towels(), bath_stove(), buckets(), kettle(), casks(3), casks(3, 2), vat(), malt(), hops(), bagatelle(), cue_rack(), trophies(), piano(), oven(), pantry(), ham(), *tree_bench(), porch_chair(), P.bed(INDIGO, 1), P.bed(ROSE, 0)]
    W, H = 470, 330; yy, xx = np.mgrid[0:H, 0:W]; im = V.boards(xx, yy).astype(float); x, y = 6, 80; tall = 0
    for s in S:
        a, b = np.nonzero(s.on); w = b.max() - b.min() + 1
        if x + w > W - 6: x, y = 6, y + 82
        q = b - b.min() + x; im[np.clip(a - s.oy + y, 0, H - 1), q] = s.rgb[a, b]; x += w + 8
    Image.fromarray(im.clip(0, 255).astype(np.uint8)).resize((W * 4, H * 4), 0).save(sys.argv[1])
