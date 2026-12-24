# The tavern of the Sleepy Mole, put together (24 December 2026; the owner: "Next up I want a Tavern mini-biome. Tavern, Tavernkeeper, guests and regulars. Actual lively NPCs that come and go ... Super engaging, nice, amazing and cozy place! Social and alive with NPCs also talking to each other and doing stuff! Also a smaller
# outside area!"). A house of oak and field stone, open from above and laid by the tile as the tea house is (teahouse.py): a hall with a bar and a great hearth in the middle, the kitchen and a snug to the west of it, rooms for the night to the east. What stands in it is taproom.py's, what stands before it tavern_yard.py's, and who is there folk.py's.
#
#   python3 -W ignore tools/mockups/tavern.py out.png [day|dusk|night]

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import EAST, F, SOUTH, Vox, field, h, ramp, specks  # noqa: E402,F401
from kit import Sheet, hexc  # noqa: E402
import folk as K  # noqa: E402
import taproom as P  # noqa: E402
import tavern_yard as Y  # noqa: E402
import garden as G  # noqa: E402
import greenery as N  # noqa: E402
import teahouse as T  # noqa: E402
import tearoom as R  # noqa: E402
from taproom import AMBER, FIELD, OAK, stones  # noqa: E402
from tearoom import CLAY, CREAM, HONEY, INDIGO, IRON, LACQUER, MUSTARD, PAPERLIT, ROSE, STONE, TEAL, WALNUT  # noqa: E402

LIME = ramp("#8d7a72", "#ab968a", "#c8b3a0", "#dfcbb2", "#efdfc6", "#faefd9", "#fffaec")                    # limewash, a little yellow with smoke
OCHRE = ramp("#7a4c36", "#9c6843", "#bd8752", "#d6a467", "#e8bf83", "#f4d6a4", "#fdeccb")                   # the walls within
DARKOAK = ramp("#2f1f22", "#442c29", "#5d3d32", "#79523f", "#97694e", "#b48463", "#d3a684")
pick = T.pick
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

# `#` wall, `W` a wall with a window; `h` the hall's boards, `f` flagstones, `k` the kitchen's tiles, `s` the snug, `g` a room to sleep in, `c` the passage; `D` a doorway
PLAN = [
    "#####WW##################WW###WW#WW##",
    "#kkkkkkkk#hhhhhhhhhhhhhhhhh#cc#ggggg#",
    "#kkkkkkkkDhhhhhhhhhffffhhhh#ccDggggg#",
    "#kkkkkkkk#hhhhhhhhhhhhhhhhhDcc#ggggg#",
    "#kkkkkkkk#hhhhhhhhhhhhhhhhh#cc#######",
    "#kkkkkkkkDhhhhhhhhhhhhhhhhh#cc#ggggg#",
    "#kkkkkkkk#hhhhhhhhhhhhhhhhh#ccDggggg#",
    "##########hhhhhhhhhhhhhhhhh#cc#ggggg#",
    "#ssssssss#hhhhhhhhhhhhhhhhh#cc#######",
    "#ssssssss#hhhhhhhhhhhhhhhhh#cc#ggggg#",
    "#ssssssssDhhhhhhhhhhhhhhhhhDccDggggg#",
    "#ssssssss#hhhhhhhhhhhhhhhhh#cc#ggggg#",
    "#ssssssss#hhhhhhhhhhhhhhhhh#cc#ggggg#",
    "#ssssssss#hhhhhhhhhhhhhhhhh#cc#ggggg#",
    "#ssssssss#hhhhhhhhfffhhhhhh#cc#ggggg#",
    "##WW##WW###WW##WW#DDD#WW##WW#WW##WW##",
]


# ------------------------------------------------------------------------------------------------------------ floors

def boards(X, Y, tones=DARKOAK, broad=6, long=60, base=3.3, seed=0):
    """Broad old boards that run across, worn: calm, darker than what stands on them."""
    row = np.floor(Y / broad).astype(int); off = (row * 23) % long; k = np.floor((X + off) / long).astype(int); v, u = np.mod(Y, broad), np.mod(X + off, long); t = base + 0.7 * (specks(k, row, 4 + seed) - 0.5) + 0.45 * (specks(np.floor((X + 5 * row) / 13).astype(int), np.floor(Y / 2).astype(int), 6 + seed) - 0.5); t = np.where(v >= broad - 1, base - 1.3, np.where(v < 1, t + 0.45, t)); t = np.where((u < 1) & (v < broad - 1), base - 1.1, t); return pick(tones, t)


def long_boards(X, Y): return boards(Y, X, OAK, 6, 52, 2.7, 9)
def snug_boards(X, Y): return boards(X, Y, DARKOAK, 5, 44, 2.9, 17)


def flags(X, Y):
    """Flagstones, two to a tile, their joints full of sand."""
    row = np.floor(Y / 8).astype(int); X2 = X + (row % 2) * 7; col = np.floor(X2 / 14).astype(int); a, b = np.mod(X2, 14), np.mod(Y, 8); t = 3.3 + 1.1 * (specks(col, row, 5) - 0.5) + 0.5 * (specks((X // 3).astype(int), (Y // 2).astype(int), 7) - 0.5); t = np.where((a < 1) | (b < 1), 1.4, np.where((a < 2) | (b < 2), t + 0.6, t)); return pick(FIELD, t)


def clay_tiles(X, Y):
    """The kitchen's: square tiles of fired clay, a pale one here and there."""
    i, j = np.floor(X / 8).astype(int), np.floor(Y / 8).astype(int); a, b = np.mod(X, 8), np.mod(Y, 8); pale = (i + j) % 2 == 0; t = 3.6 + 0.8 * (specks(i, j, 5) - 0.5); t = np.where((a >= 7) | (b >= 7), 1.7, np.where((a < 1) | (b < 1), t + 0.7, t)); return np.where((pale & ~((a >= 7) | (b >= 7)))[..., None], pick(LIME, t - 0.9), pick(CLAY, t - 0.5))


FLOORS = dict(h=boards, f=flags, k=clay_tiles, s=snug_boards, g=long_boards, c=long_boards, D=flags)
SAME = ({"g", "c", "D"}, {"h", "D"}, {"s", "D"}, {"k", "D"}, {"f", "D"})


# ------------------------------------------------------------------------------------------------------------ the house

def beam_top(gx, gy, n, e, s, w, i, j): return T.top_tone(gx, gy, n, e, s, w, i, j) - 0.5


class Tavern(T.House):
    def __init__(self, x=0, y=0, plan=None):
        self.x, self.y, self.plan = x, y, [r for r in (plan or PLAN)]; self.w, self.d = len(self.plan[0]), len(self.plan); assert all(len(r) == self.w for r in self.plan), [len(r) for r in self.plan]
        g = lambda s: {(i, j) for j, r in enumerate(self.plan) for i, c in enumerate(r) if c in s}; self.walls, self.windows, self.floors, self.doors = g("#W"), g("W"), g("hfksgcD"), g("D")

    def lay(self, img, room=None):
        for (i, j) in sorted(self.floors):
            a, b = (self.x + i) * 16, (self.y + j) * 16; yy, xx = np.mgrid[b:b + 16, a:a + 16]; c = self.plan[j][i]
            if c == "D": near = {self.plan[j + q][i + p] for p, q in ((1, 0), (-1, 0), (0, 1), (0, -1)) if 0 <= j + q < self.d and 0 <= i + p < self.w}; c = "f" if j == self.d - 1 else "h"
            q = FLOORS[c](xx, yy); img[b:b + 16, a:a + 16] = q
            for (di, dj, sl, fl) in ((1, 0, (slice(None), slice(13, 16)), 0), (0, 1, (slice(13, 16), slice(None)), 1)):                    # a strip of oak where one floor meets another
                o = self.plan[j + dj][i + di] if j + dj < self.d and i + di < self.w else "."
                if o in "hfksgc" and c in "hfksgc" and o != c: u = (yy if fl == 0 else xx)[sl]; k = (xx if fl == 0 else yy)[sl] % 16 - 13; img[b:b + 16, a:a + 16][sl] = pick(OAK, np.array([4.0, 3.2, 1.2])[k] - 1.2 * (u % 32 == 0))
            if room is not None: room[b:b + 16, a:a + 16] = True
        return img

    def build(self, lit=1.0):
        """The walls, all at once, so that one shades another; then taken apart by rows. Out of doors: a foot of field stones, limewash between posts of oak, a brace here and there, windows of small panes. Within: boards to the height of a chair, ochre over them."""
        W, D = self.w * 16 + 8, self.d * 16; v = Vox(W, D, 24, front=2); X0 = -W / 2 + 4; has = lambda i, j: (i, j) in self.walls; indoor = lambda i, j: (i, j) in self.floors and not (self.plan[j][i] == "D" and j == self.d - 1)
        for (i, j) in sorted(self.walls):
            x0, y1 = X0 + i * 16, -D + (j + 1) * 16; n, e, s, w = has(i, j - 1), has(i + 1, j), has(i, j + 1), has(i - 1, j); y0 = y1 - (16 if n else 8); q = v.window(x0 - 1, x0 + 17, y1 - 17, y1 + 2); inside = indoor(i, j + 1); win = (i, j) in self.windows; body = q.box(x0, x0 + 16, y0, y1, 0, 16)
            tt = lambda X, Y_, Z, top, x0=x0, y1=y1, n=n, e=e, s=s, w=w, i=i, j=j: np.where(top, beam_top(i * 16 + np.floor(X - x0), j * 16 + np.floor(Y_ - y1 + 8), n, e, s, w, np.floor(X - x0).astype(int), np.floor(Y_ - y1 + 16 - 8 + (0 if n else 0)).astype(int) % 16 if not s else np.floor(Y_ - y1 + 16).astype(int)), 0); q.add(body, OAK, tone=-0.5)
            if not s:
                if inside:
                    q.add(q.box(x0, x0 + 16, y1 - 1, y1, 7.4, 13.2), OCHRE, tone=0.55, tex=lambda X, Y_, Z, top, i=i, j=j: 1.3 * (field(X + 200, Z * 1.5 + 40, 5.0, 6) - 0.5) - 0.5 * (Z > 11.6)); q.add(q.box(x0, x0 + 16, y1 - 1, y1, 1.6, 7.2), OAK, tone=0.0, tex=lambda X, Y_, Z, top, x0=x0: np.where(np.mod(X - x0, 4) < 1, -1.2, np.where(np.mod(X - x0, 4) < 2, 0.4, 0))); q.add(q.box(x0, x0 + 16, y1 - 1, y1 + 0.4, 7.0, 8.4), OAK, tone=1.2); q.add(q.box(x0, x0 + 16, y1 - 1, y1, 0, 1.7), DARKOAK, tone=0.2)
                else:
                    q.cut(q.box(x0 + (0 if w else 3), x0 + (16 if e else 13), y1 - 1.1, y1, 5.4, 13)); q.add(q.box(x0, x0 + 16, y1 - 2.1, y1 - 1.1, 5.0, 13), LIME, tone=1.2, tex=lambda X, Y_, Z, top: 1.7 * (field(X + 200, Z * 1.5 + 40, 4.4, 6) - 0.5) - 0.7 * (Z < 7.0)); q.add(q.box(x0, x0 + 16, y1 - 3, y1 + 0.6, 0, 5.0), FIELD, soft=0.6, tone=0.3, tex=stones); q.add(q.box(x0, x0 + 16, y1 - 1.2, y1 + 0.2, 4.8, 6.2), OAK, tone=0.5)
                    if not win and (i * 7 + j) % 3 == 1: k = 1 if (i // 3) % 2 else -1; q.add((np.abs((q.X - x0 - 8) * k - (q.Z - 9.6) * 1.5) < 1.5) & (q.Y > y1 - 2.4) & (q.Y < y1) & (q.Z > 6) & (q.Z < 13.2), OAK, tone=0.2)
                post = (not w) | (not e)
                for a, on in ((0, not w), (13, not e), (0, w and not win and not has(i - 1, j + 1) and (i - 1, j) in self.windows), (13, e and not win and (i + 1, j) in self.windows)):
                    if on: q.add(q.box(x0 + a, x0 + a + 3, y1 - 2, y1, 0 if inside else 5.0, 14), OAK, tone=0.3, tex=lambda X, Y_, Z, top, a=a, x0=x0: np.array([0.7, 0, -0.9])[np.clip(np.floor(X - x0 - a), 0, 2).astype(int)])
                if win:
                    p0, p1 = i, i
                    while (p0 - 1, j) in self.windows: p0 -= 1
                    while (p1 + 1, j) in self.windows: p1 += 1
                    l_, r_ = x0 + (0 if p0 < i else 1), x0 + (16 if p1 > i else 15); xl, xr = X0 + p0 * 16 + 2, X0 + p1 * 16 + 14; q.cut(q.box(l_, r_, y1 - 3, y1 + 0.2, 5.4, 13.6)); c = (xl + xr) / 2
                    q.add(q.box(l_, r_, y1 - 3.2, y1 - 2, 5.4, 13.6), AMBER, shine=1, tone=0.5, tex=lambda X, Y_, Z, top, c=c, xl=xl, xr=xr: np.where((np.mod(np.floor(X - xl) + np.floor(Z), 5) < 1) | (np.mod(np.floor(X - xl) - np.floor(Z) + 60, 5) < 1), -2.6, 0.9 - 1.5 * np.abs((X - c) / (xr - xl)) ** 1.5 - 0.12 * np.abs(Z - 9)))
                    q.add((q.box(l_, r_, y1 - 2, y1, 5.0, 13.8) & ~q.box(l_ + (0 if p0 < i else 1.2), r_ - (0 if p1 > i else 1.2), y1 - 3, y1 + 1, 6.0, 12.8)), OAK, tone=0.9); q.add(q.box(c - 0.7, c + 0.7, y1 - 2, y1 - 0.6, 5.6, 13), OAK, tone=0.9)
            top = q.box(x0, x0 + 16, y0, y1, 13.2, 16); q.add(top, OAK, tone=0.2, tex=tt)
        self.finish(v); return self

    def finish(self, v):
        """The walls row by row, each with what shines in it, out of doors and within."""
        W = self.w * 16 + 8; s = v.sheet(places=True); ox, oy, D = s.ox, s.oy, self.d * 16; self.rows = []; self.cast = s.cast; base = (self.x * 16 - 4 + W // 2 - ox, (self.y + self.d) * 16 - oy); self.base = base; mid = (self.x + self.w // 2) * 16
        for j in range(self.d):
            m = s.on & (s.place > -D + j * 16) & (s.place <= -D + (j + 1) * 16 + (1.5 if j == self.d - 1 else 0))
            if not m.any(): continue
            ys, xs = np.nonzero(m); y0, y1, x0, x1 = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1; o = Sheet(x1 - x0, y1 - y0, mid - base[0] - x0, -base[1] - y0); o.on[:], o.rgb[:] = m[y0:y1, x0:x1], s.rgb[y0:y1, x0:x1]; g = gi = None
            if s.glow is not None and (s.glow.on & m).any():
                g = Sheet(x1 - x0, y1 - y0, o.ox, o.oy); g.on[:] = (s.glow.on & m)[y0:y1, x0:x1]; g.rgb[:] = o.rgb; l = (o.rgb @ np.array([0.3, 0.6, 0.1]))[..., None] / 235.0; o.rgb[g.on] = (np.array([150, 176, 178.0]) * (0.45 + 0.60 * l))[g.on]; inner = np.zeros(m.shape, bool)
                for (i, jj) in self.windows:
                    if jj == j and (i, j + 1) in self.floors: inner[:, i * 16 + 4 - W // 2 + ox:i * 16 + 20 - W // 2 + ox] = True
                inner = (inner & s.glow.on & m)[y0:y1, x0:x1]; gi = Sheet(x1 - x0, y1 - y0, o.ox, o.oy); gi.on[:], gi.rgb[:] = inner, g.rgb; g.on[:] &= ~inner; gi, g = (gi if inner.any() else None), (g if g.on.any() else None)
            self.rows.append((o, mid, (self.y + j + 1) * 16, g, gi))


# ------------------------------------------------------------------------------------------------------------ what stands in it, by the foot of each, in pixels from the house's upper left corner: (sheet, x, y[, line])

def chair(way, tones, seed, x, y): return [(P.armchair(way, tones, seed, "back"), x, y, y - 6), (P.armchair(way, tones, seed, "arm"), x, y)]


def standing():
    return [(P.back_bar(), 216, 27), (P.bar(), 216, 63), (P.stool(), 172, 78), (P.stool(), 198, 78), (P.stool(), 224, 78), (P.stool(), 250, 78), (P.notice_board(), 296, 22), (P.slate(), 280, 52), (P.night_stand(), 422, 26),
            (P.bench(), 208, 105), (P.long_table(64, 0), 208, 126), (P.bench(), 208, 141), (P.bench(), 208, 177), (P.long_table(64, 1), 208, 198), (P.bench(), 208, 213),
            *chair("east", LACQUER, 1, 300, 107), (P.round_table("dice"), 326, 108), *chair("west", INDIGO, 2, 352, 107), (P.round_table("supper"), 316, 164), (P.stool(), 294, 160), (P.stool(), 338, 160), (P.stool(), 316, 143), (P.round_table("cards"), 396, 158), (P.stool(), 374, 154), (P.stool(), 418, 154), (P.stool(), 396, 137),
            (P.lute_stand(), 414, 206), (P.stool(LACQUER), 392, 212), (R.barrel(), 420, 232), (P.coat_stand(), 278, 232),
            (R.stove(), 34, 38), (P.hanging(40), 116, 22, 17), (R.kitchen(42), 82, 31), (P.cauldron_table(), 76, 82), (R.barrel(), 26, 108), (R.sack(0), 46, 108), (R.sack(1), 62, 109), (R.basket("orange"), 124, 106), (R.firewood(2), 126, 62),
            (R.bookcase(32), 36, 138), (R.bookcase(32, 5), 72, 138), (P.dart_board(), 104, 134, 129), *chair("east", P.MOSSY, 1, 44, 187), (P.round_table("board"), 70, 188), *chair("west", LACQUER, 0, 96, 187), (R.desk(), 34, 228), (R.pot_plant(0), 130, 230), (P.candle_stand(), 133, 150),
            (P.side_bed(INDIGO), 526, 42), (P.night_stand(), 566, 36), (P.side_bed(ROSE), 526, 106), (P.night_stand(), 566, 100), (P.side_bed(TEAL), 526, 170), (P.side_bed(MUSTARD), 526, 204), (P.side_bed(INDIGO), 526, 238), (R.chest(), 474, 26), (R.pot_plant(1), 456, 234)]


def living(t=0.0): return [(P.fireplace(t), 344, 42), (P.mole(t * 0.25), 402, 66)]


WHO = {w["name"]: w for w in K.FOLK}


def people(t=0.0):
    """An evening: who is where, and doing what. (name, x, y, what they do, line)"""
    f = lambda name, x, y, line=None, **k: (K.figure(WHO[name], t=t, **k), x, y, line if line is not None else y)
    return [f("Holger", 206, 45, pose="talk", mouth="talk"), f("Knud", 172, 77, 78.5, way="back", seat=6.0, pose="mug", looks="east"), f("Signe", 224, 77, 78.5, way="back", seat=6.0, pose="mug"),
            f("Liv", 268, 100, way="front", pose="lift", step=0), f("Berit", 60, 60, pose="folded"),
            f("Pernille", 186, 103, 105.5, seat=6.0, pose="mug", looks="east", mouth="laugh", eyes="glad"), f("Mikkel", 206, 103, 105.5, seat=6.0, pose="cheer", mouth="laugh"), f("Dagny", 228, 103, 105.5, seat=6.0, pose="drink"), f("Ulf", 194, 140, 141.5, way="back", seat=6.0, pose="mug"), f("Bo", 222, 140, 141.5, way="back", seat=6.0, looks="west"),
            f("Ida", 192, 175, 177.5, seat=6.0, looks="east"), f("Emil", 212, 175, 177.5, seat=6.0, looks="west", pose="talk", mouth="talk"), f("Freja", 224, 212, 213.5, way="back", seat=6.0),
            f("Gudrun", 303, 103, 103.5, way="east", seat=6.4, pose="point", mouth="laugh", eyes="glad"), f("Frode", 349, 103, 103.5, way="west", seat=6.4, pose="hips"),
            f("Odd", 374, 153, 154.5, way="east", seat=6.0, pose=dict(hands=((0.6, 1.0, -6.4), (-1.4, 5.6, -2.0)), hold=(None, "cards"))), f("Torben", 418, 153, 154.5, way="west", seat=6.0, pose=dict(hands=((0.6, 1.0, -6.4), (-1.4, 5.6, -2.0)), hold=(None, "cards"))), f("Yrsa", 396, 135, 137.5, seat=6.0, pose=dict(hands=((-2.4, 5.0, -2.4), (-2.4, 5.0, -2.4)), hold=("cards", None))),
            f("Ebbe", 392, 211, 212.5, seat=6.0, pose="strum", mouth="talk"), f("Lone", 352, 196, pose="clap", mouth="laugh", eyes="glad"), f("Jonas", 336, 216, pose="clap2", looks="east"),
            f("Agnete", 47, 183, 183.5, way="east", seat=6.4, pose="talk", mouth="talk"), f("Villads", 93, 183, 183.5, way="west", seat=6.4, pose="hips"), f("Stranger", 316, 141, 143.5, seat=6.0)]


RUGS = (("runner", 22, 150, 460, 200), ("carpet", 96, 66, 326, 122), ("braided", 74, 50, 392, 222), ("braided", 104, 58, 70, 206))
LAMPS = [(344, 40, 11.0, (1.20, 0.72, 0.40), 1.05), (216, 50, 5.6, (1.12, 0.80, 0.50), 0.55), (208, 122, 5.4, (1.12, 0.80, 0.50), 0.52), (208, 194, 5.4, (1.12, 0.80, 0.50), 0.52), (326, 100, 4.0, (1.12, 0.80, 0.50), 0.35), (396, 150, 4.6, (1.12, 0.80, 0.50), 0.45), (316, 158, 4.4, (1.12, 0.80, 0.50), 0.42), (404, 204, 5.4, (1.12, 0.78, 0.48), 0.5), (34, 44, 5.4, (1.18, 0.72, 0.42), 0.8), (84, 70, 5.0, (1.1, 0.8, 0.52), 0.5), (133, 142, 6.4, (1.14, 0.80, 0.50), 0.8), (40, 220, 4.4, (1.12, 0.80, 0.50), 0.45), (462, 60, 4.4, (1.12, 0.80, 0.50), 0.42), (462, 170, 4.4, (1.12, 0.80, 0.50), 0.42), (562, 32, 4.6, (1.12, 0.80, 0.50), 0.55), (562, 96, 4.6, (1.12, 0.80, 0.50), 0.55), (300, 262, 4.6, (1.18, 0.74, 0.42), 0.6)]


# ------------------------------------------------------------------------------------------------------------ the hollow it stands in, in tiles

WIDE, HIGH, HX, HY = 62, 42, 12, 4                                                                              # the hollow, and where in it the house stands
ROAD = [(31, 19.5), (31, 23), (30, 27), (31.4, 31), (33.4, 35), (32.6, 41)]                                      # from the door to the way in


def hollow():
    """The letters of the ground: rock all round, grass, darker grass here and there, the trodden earth of the road and of the square before the door."""
    g = [["k"] * WIDE for _ in range(HIGH)]; way = np.concatenate([np.linspace(a, b, 24) for a, b in zip(ROAD, ROAD[1:])])
    for y in range(HIGH):
        for x in range(WIDE):
            u, v = (x + 0.5 - 30.6) / 29.4, (y + 0.5 - 20.4) / 18.6; a = np.arctan2(v, u); r = (abs(u) ** 2.9 + abs(v) ** 2.9) ** (1 / 2.9) - 0.035 * np.sin(3 * a + 0.8) - 0.03 * np.sin(5 * a + 2.0) - 0.03 * (h(x // 2, y // 2, 4) - 0.5)
            if r < 1.0: g[y][x] = "*" if field(np.array([[x * 1.0]]), np.array([[y * 1.0]]), 2.6, 5)[0, 0] > 0.80 else "^"
            if np.min(np.hypot(way[:, 0] - x - 0.5, way[:, 1] - y - 0.5)) < 1.55 and y > HY + 15: g[y][x] = "Z"
            if HX + 11 <= x <= HX + 27 and HY + 16 <= y <= HY + 18 and not (y == HY + 18 and (x < HX + 14 or x > HX + 24)): g[y][x] = "Z"
            if HX - 1 <= x <= HX + 37 and HY - 1 <= y <= HY + 16 and g[y][x] == "k": g[y][x] = "^"
    return ["".join(r) for r in g]


def write_stage():
    """The hollow, for the game to paint (tests/Game/StageShots.cs, StagesInLayers)."""
    m = hollow(); t = [["."] * WIDE for _ in range(HIGH)]; t[30][8] = "3"; open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "stages", "tavern.layers"), "w").write("\n".join(m) + "\n\n" + "\n".join("".join(r) for r in t) + "\n"); print("\n".join(m))


TREES = [(15.4, 3.7, 0, 1), (22.0, 3.4, 2, 2), (29.4, 3.6, 1, 3), (37.0, 3.4, 0, 4), (45.0, 3.8, 2, 1), (8.6, 7.4, 1, 1), (6.0, 11.6, 0, 2), (8.8, 16.2, 2, 3), (4.4, 18.6, 1, 4), (7.0, 22.6, 0, 1), (3.4, 26.4, 2, 2), (5.6, 31.0, 1, 3), (9.6, 34.6, 0, 4), (12.0, 37.4, 2, 1), (21.0, 38.0, 1, 2), (26.6, 38.4, 0, 3),
         (52.6, 6.6, 1, 2), (55.6, 11.0, 0, 1), (52.4, 14.8, 2, 4), (57.8, 16.8, 1, 3), (59.0, 22.0, 0, 2), (58.4, 29.0, 2, 3), (54.6, 35.0, 1, 1), (48.6, 37.0, 0, 4), (42.8, 38.2, 2, 2), (38.0, 38.6, 1, 4), (24.6, 32.0, 0, 1)]
BUSHES = [("Bush", 10, 10.6, 9.6), ("Bush", 4, 10.4, 12.2), ("Fern", 3, 7.6, 13.4), ("DryGrass", 0, 5.6, 14.6), ("Bush", 11, 3.6, 21.6), ("Fern", 1, 5.2, 24.0), ("Bush", 5, 6.6, 28.4), ("DryGrass", 2, 4.6, 29.0), ("Bush", 10, 15.0, 37.8), ("Bush", 4, 17.6, 38.4), ("DryGrass", 1, 19.0, 37.0), ("Bush", 11, 24.0, 37.8), ("Fern", 3, 29.4, 37.6), ("Bush", 5, 35.6, 38.0), ("Bush", 10, 40.6, 36.6), ("DryGrass", 0, 45.6, 37.6), ("Bush", 4, 51.4, 36.4),
          ("Bush", 11, 56.6, 33.0), ("Fern", 1, 59.4, 26.0), ("Bush", 10, 57.0, 19.8), ("DryGrass", 3, 54.0, 17.4), ("Bush", 5, 50.4, 9.6), ("Bush", 11, 53.8, 8.4), ("Fern", 3, 50.6, 12.6), ("DryGrass", 0, 27.4, 25.0), ("Bush", 10, 26.6, 30.6), ("Fern", 1, 35.4, 28.6), ("DryGrass", 2, 43.0, 29.6), ("Bush", 4, 44.4, 21.4)]
POSTS = [(28.0, 23.2), (27.4, 30.0), (36.0, 34.8), (22.0, 22.2), (43.6, 26.2)]                                    # lamps on posts
POLES = [(10.6, 23.8), (20.8, 23.6), (21.0, 29.2), (10.2, 29.4)]                                                  # and what the strings of lights hang from
STRINGS = [((10.6, 23.8), (20.8, 23.6), 12, 0), ((10.2, 29.4), (21.0, 29.2), 13, 1), ((20.8, 23.6), (25.0, 20.6), 6, 2), ((10.6, 23.8), (10.2, 29.4), 7, 1)]


def pole(high=44):
    v = Vox(16, 10, high + 6); v.add(v.box(-3, 3, -5.4, 0.6, 0, 3), FIELD, tex=stones); v.add(v.box(-1.5, 1.5, -4, -1, 0, high), OAK, tone=0.2); v.add(v.box(-2.4, 2.4, -4.8, -0.2, high, high + 1.6), OAK, tone=0.8); return v.sheet()


def string(a, b, sag, seed):
    """A cord from a to b, in pixels, and where its jars hang."""
    n = int(np.hypot(b[0] - a[0], b[1] - a[1])); u = np.arange(n + 1) / n; x = a[0] + (b[0] - a[0]) * u; y = a[1] + (b[1] - a[1]) * u + sag * 4 * u * (1 - u); x0, y0 = int(min(x)) - 1, int(min(y)) - 1; s = Sheet(int(max(x)) - x0 + 2, int(max(y)) - y0 + 2, -x0, -y0)
    for i, (p, q) in enumerate(zip(x, y)): s.put(int(round(p)), int(round(q)), np.array(WALNUT[2 + (i % 3 == 0)]))
    many = max(2, int(n / 23)); return s, [(int(round(np.interp(k, u, x))), int(round(np.interp(k, u, y))) + 1, (j + seed) % 3) for j, k in enumerate((np.arange(many) + 0.6) / (many + 0.2))]


def yard(t=0.0):
    """What stands before the house, by the foot of each, in pixels from the hollow's upper left corner."""
    q = lambda s, x, y, *k: (s, int(round(x * 16)), int(round(y * 16)), *k); out = [q(Y.autumn(k, sd), x, y) for x, y, k, sd in TREES] + [q(N.of(k, i), x, y) for k, i, x, y in BUSHES] + [q(Y.lamp_post(), x, y) for x, y in POSTS] + [q(pole(), x, y) for x, y in POLES]
    bottom = HY + 16
    for i, bx in enumerate((3, 7, 12, 16, 23, 27, 30, 34)): out.append((Y.planter(26, i), (HX + bx) * 16, bottom * 16 + 5))
    out += [q(Y.sign(np.sin(t) * 0.4), 36.4, 22.0), q(P.bench(44), 26.0, bottom + 0.9), q(P.bench(44), 41.0, bottom + 0.9), q(Y.pumpkin(0), 28.9, bottom + 0.8), q(Y.pumpkin(2), 33.5, bottom + 0.7), q(Y.pumpkin(1), 45.4, bottom + 0.8), q(Y.barrel_table(), 23.6, 25.2), q(Y.barrel_table(), 24.6, 28.2),
            q(P.bench(76), 15.6, 25.6), q(Y.trestle(80), 15.6, 26.7), q(P.bench(76), 15.6, 27.7), q(Y.campfire(t), 16.4, 33.8), q(Y.log_seat(30, 1), 16.4, 31.5), q(Y.log_seat(30, 2), 16.4, 35.4), q(Y.stump(0), 13.6, 33.4), q(Y.stump(1), 19.2, 33.6), q(Y.stall("lamps"), 40.4, 25.5), q(Y.well(), 37.4, 31.4),
            q(Y.stable(96), 50.0, 24.0), q(Y.donkey(t), 49.6, 23.5, 23.4 * 16), q(Y.trough(), 45.6, 24.4), q(Y.hay(), 54.8, 24.6), q(Y.hen("peck", 0), 48.4, 26.2), q(Y.hen("stand", 1, -1), 50.6, 26.8), q(Y.hen("stand", 2), 46.8, 27.8), q(Y.hen("peck", 1, -1), 53.0, 27.0), q(Y.scarecrow(), 51.6, 30.6),
            q(R.firewood(3), 10.4, 18.8), q(G.block_and_axe(), 9.4, 20.8), q(Y.target(), 43.8, 34.6), q(Y.dummy(), 40.8, 35.4), q(R.barrel(), 44.4, bottom + 1.2), q(R.basket("orange"), 46.6, bottom + 1.0), q(Y.leaf_heap(0), 23.4, 33.4), q(Y.rake(), 25.0, 33.2), q(Y.leaf_heap(1), 6.8, 25.8), q(Y.wheelbarrow(), 47.4, 33.6)]
    for k, (x, y) in enumerate(((49.0, 31.2), (50.0, 32.6), (53.2, 31.4), (54.6, 32.4), (48.4, 32.0), (52.0, 33.4), (55.6, 30.6), (53.8, 33.8), (50.6, 34.2))): out.append(q(Y.pumpkin(k), x, y))
    for a, b, sag, sd in STRINGS:
        top = 41; A, B_ = (a[0] * 16, a[1] * 16 - top), (b[0] * 16, b[1] * 16 - top + (0 if b[1] > 21 else 20)); s, hang = string(A, B_, sag, sd); line = max(a[1], b[1]) * 16 + 1; s.cast = s.glow = None; out.append((s, 0, 0, line)); out += [(Y.glass_light(k), x, y, line + 1) for x, y, k in hang]
    return out


def outdoors(t=0.0):
    """And who is out there of an evening, in tiles."""
    f = lambda name, x, y, line=None, **k: (K.figure(WHO[name], t=t, **k), int(round(x * 16)), int(round(y * 16)), int(round((line if line is not None else y) * 16)))
    return [f("Nils", 47.6, 24.6, pose="hips", looks="east"), f("Rune", 16.4, 31.4, 31.55, seat=6.0, pose="mug"), f("Mikkel", 40.4, 23.9, pose="wave", mouth="smile"), f("Ida", 38.6, 28.2, way="back"), f("Emil", 40.0, 28.4, way="back", looks="west", mouth="talk")]


LEAVES = [ramp("#8a3a1e", "#c25a26", "#e8842e", "#f6ae52"), ramp("#8f6420", "#c8902c", "#eeb740", "#fbdc7c"), ramp("#6b2524", "#9c3a2a", "#c4532e", "#e07a48"), ramp("#6e4a22", "#9a6c2e", "#c4923e", "#e0b860")]
SHAPES = (((0, 0, 2), (1, 0, 3), (0, 1, 1), (1, 1, 1)), ((0, 0, 3), (1, 0, 2), (2, 0, 1)), ((1, 0, 3), (0, 1, 2), (1, 1, 2), (2, 1, 1)), ((0, 0, 3), (1, 1, 1)), ((0, 0, 2), (1, 0, 3), (2, 0, 1), (1, 1, 1), (2, 1, 0)), ((0, 0, 2), (1, 0, 3), (2, 0, 2), (0, 1, 1), (1, 1, 2), (2, 1, 1), (1, 2, 0)))
WAYS = [[(27.0, 22.6), (24.4, 23.6), (21.6, 25.4), (19.6, 28.6), (18.0, 30.8)], [(34.6, 22.6), (37.0, 24.0), (39.6, 26.8), (43.0, 27.4), (46.6, 26.4), (49.6, 25.4)], [(39.6, 27.4), (38.6, 29.4)], [(43.4, 27.8), (45.0, 29.6), (47.2, 30.6)]]


def ground_():
    """The game's own ground, its grass turned a little gold; field stones before the door, stones to step on from it, and leaves that have come down."""
    from PIL import Image
    load = lambda f: np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", "tavern", f + ".png")).convert("RGB")).astype(F)[8:]; g = load("ground"); grass = (g[..., 1] > g[..., 2] * 1.6) & (g[..., 1] > g[..., 0] * 0.92) & (g.mean(2) > 40); g[grass] = np.clip(g[grass] * np.array([1.16, 0.965, 0.84]), 0, 255); rock = np.array([[c == "k" for c in r] for r in hollow()]).repeat(16, 0).repeat(16, 1); square(g); paved(g); fallen(g, rock); return g, load("light"), rock


def paved(g):
    n = 0
    for w in WAYS:
        p = np.concatenate([np.linspace(a, b, 60) for a, b in zip(w, w[1:])]) * 16; gone = 99.0; side = 1
        for i in range(1, len(p)):
            gone += float(np.hypot(*(p[i] - p[i - 1])))
            if gone < 14.5: continue
            gone = 0.0; side = -side; n += 1; d = p[min(i + 3, len(p) - 1)] - p[i - 1]; d = d / max(1e-6, np.hypot(*d)); x, y = p[i][0] - d[1] * 3.6 * side + 2 * (h(n, 1) - 0.5), p[i][1] + d[0] * 3.6 * side; k = G.paver(n, 7.0 + 1.6 * h(n, 9), 2.4); X, Y_ = int(round(x)) - k.ox, int(round(y)) + 6 - k.oy; H_, W_ = k.on.shape; q = g[Y_:Y_ + H_, X:X + W_]
            if k.cast is not None: q[k.cast[:q.shape[0], :q.shape[1]]] *= np.array([0.60, 0.66, 0.66])
            c = k.rgb[k.on]; q[k.on] = c * np.array([1.04, 0.97, 0.90])


def fallen(g, rock):
    """The leaves: thick under the trees, a few everywhere, each a leaf of three or four pixels with a light and a dark side; swept off the stones."""
    H_, W_ = g.shape[:2]; yy, xx = np.mgrid[0:H_, 0:W_]; near = np.zeros((H_, W_), F)
    for x, y, k, sd in TREES + [(23.4, 33.2, 1, 0)]: r = np.hypot((xx - x * 16) / 40.0, (yy - y * 16 - 2) / 25.0); near = np.maximum(near, np.clip(1.25 - r, 0, 1))
    drift = np.clip((field(xx, yy, 34, 7) - 0.46) * 3.2, 0, 1); road = np.zeros((H_, W_), bool); m = hollow(); Z = np.array([[c == "Z" for c in r] for r in m]).repeat(16, 0).repeat(16, 1); p = 0.03 + 0.72 * near ** 1.4 + 0.16 * drift; p[Z] *= 0.35; order = []
    for j in range(H_ // 3):
        for i in range(W_ // 3):
            x, y = 3 * i + int(3 * h(i, j, 51)), 3 * j + int(3 * h(i, j, 52))
            if y >= H_ - 3 or x >= W_ - 4 or rock[y, x] or rock[min(H_ - 1, y + 2), x]: continue
            if HX * 16 - 2 < x < (HX + 37) * 16 + 2 and HY * 16 - 12 < y < (HY + 16) * 16 + 2: continue
            if h(i, j, 53) < p[y, x]: order.append((y, x, i, j))
    for y, x, i, j in order:
        t = field(np.array([[x * 1.0]]), np.array([[y * 1.0]]), 22, 9)[0, 0] + 0.5 * (h(i, j, 54) - 0.5); c = LEAVES[0 if t < 0.44 else 1 if t < 0.62 else 2 if t < 0.72 else 3]; flip = h(i, j, 56) > 0.5
        for a, b, k in SHAPES[int(len(SHAPES) * h(i, j, 55))]:
            u, v = x + (2 - a if flip else a), y + b
            if v + 1 < H_ and not (k == 0): g[v + 1, u] *= 0.80
        for a, b, k in SHAPES[int(len(SHAPES) * h(i, j, 55))]: g[y + b, x + (2 - a if flip else a)] = np.asarray(c[k]) * 0.93


def square(g):
    """Before the door the earth is laid with field stones, worn, thinning out where the road begins."""
    y0, y1, x0, x1 = (HY + 16) * 16, (HY + 20) * 16, (HX + 9) * 16, (HX + 29) * 16; yy, xx = np.mgrid[y0:y1, x0:x1]; col = T.cobbles(xx, yy).astype(F); l = (col @ np.array([0.3, 0.59, 0.11]))[..., None]; col = col * 0.45 + l * np.array([1.02, 0.93, 0.84]) * 0.55; sz = 8.0; a, b = np.floor((xx + (np.floor(yy / sz) % 2) * sz / 2) / sz).astype(int), np.floor(yy / sz).astype(int); d = np.hypot((xx - 31.6 * 16) / 128.0, (yy - y0 + 4) / 50.0) + 0.34 * (specks(a, b, 71) - 0.5); m = (d < 1.0) & (l[..., 0] > 74); q = g[y0:y1, x0:x1]; low = np.roll(m, 1, 0) & ~m; q[low] *= 0.72; q[m] = (col * np.array([0.95, 0.93, 0.93]))[m]; g[y0:y1, x0:x1] = q


def whole(dusk=0.0, t=0.4, who=None):
    """All of it in one picture."""
    g, light, rock = ground_(); H = Tavern(HX, HY); off = (HX * 16, HY * 16); things = [q for q in standing() + living(t) + (people(t) if who is None else who)] + [(q[0], q[1] - off[0], q[2] - off[1], *[(k - off[1]) for k in q[3:]]) for q in yard(t) + outdoors(t)]
    lamps = LAMPS + [(x * 16 - off[0], y * 16 - off[1] + 2, 6.4, (1.16, 0.80, 0.46), 0.86) for x, y in POSTS] + [(16.4 * 16 - off[0], 33.4 * 16 - off[1], 8.0, (1.22, 0.72, 0.38), 1.0), (15.6 * 16 - off[0], 26.6 * 16 - off[1], 6.6, (1.16, 0.80, 0.48), 0.72), (40.4 * 16 - off[0], 25.6 * 16 - off[1], 5.0, (1.16, 0.82, 0.50), 0.8), (50 * 16 - off[0], 23.4 * 16 - off[1], 5.4, (1.12, 0.80, 0.50), 0.5), (31.5 * 16 - off[0], 21.0 * 16 - off[1], 7.4, (1.2, 0.76, 0.42), 0.95)] + [((HX + bx) * 16 - off[0], 20.8 * 16 - off[1], 3.6, (1.18, 0.78, 0.42), 0.55) for bx in (3, 7, 12, 16, 23, 27, 30, 34)]
    return scene(H, things, g, lamps, dusk, rim=np.clip(light / 255 * 1.02, 0, 1.0))


# ------------------------------------------------------------------------------------------------------------ seeing it

def scene(H, things, img, lamps=(), dusk=0.0, room=(0.30, 0.25, 0.36), out_=(0.33, 0.34, 0.62), day=(1.0, 0.97, 0.92), dayroom=(0.84, 0.77, 0.70), rim=None):
    """The house on a piece of ground, lit."""
    h_, w_ = img.shape[:2]; within = np.zeros((h_, w_), bool); H.lay(img, within); rugs(img, H); H.build(); x0, y0 = H.x * 16, H.y * 16; sh = H.shade((h_, w_)); yy, xx = np.mgrid[0:h_, 0:w_]; items = [(line + 0.1 * n, q, mx, 0, None if n == 0 else q) for s, mx, line, g, gi in H.rows for n, q in ((0, s), (1, g if dusk > 0.3 else None), (2, gi if dusk < 0.6 else None)) if q is not None]
    for q in things:
        s, x, y = q[:3]; X, Y_ = x0 + x, y0 + y; items.append(((y0 + q[3]) if len(q) > 3 else Y_, s, X, Y_, getattr(s, "glow", None))); c = getattr(s, "cast", None)
        if c is not None: p = np.argwhere(c) + [Y_ - s.oy, X - s.ox]; p = p[(p[:, 0] >= 0) & (p[:, 0] < h_) & (p[:, 1] >= 0) & (p[:, 1] < w_)]; sh[p[:, 0], p[:, 1]] = True
    img[sh & within] *= np.array([0.62, 0.55, 0.66]); img[sh & ~within] *= np.array([0.56, 0.60, 0.67]); light = np.ones((h_, w_, 3), F) * (np.array(day) * (1 - dusk) + np.array(out_) * dusk) * (1 if rim is None else rim); light[within] = np.array(dayroom) * (1 - dusk) + np.array(room) * dusk; wall = np.zeros((H.d + 2, H.w + 2), bool)
    for (i, j) in H.walls: wall[j, i] = True
    k0 = 0.35 + 0.65 * dusk
    for (x, y, r, c, a) in lamps:
        X, Y_ = x0 + x, y0 + y; a0, a1, b0, b1 = max(0, int(Y_ - r * 16)), min(h_, int(Y_ + r * 16)), max(0, int(X - r * 16)), min(w_, int(X + r * 16)); q2 = (slice(a0, a1), slice(b0, b1)); px, py = xx[q2], yy[q2]; d = np.hypot(px - X, py - Y_); f = np.clip(1 - d / (r * 16), 0, 1) ** 1.4; stop = np.zeros(px.shape, F)
        for k in np.linspace(0.04, 0.96, 26): i, j = np.floor((px + (X - px) * k) / 16 - H.x).astype(int), np.floor((py + (Y_ - py) * k) / 16 - H.y).astype(int); ok = (i >= 0) & (j >= 0) & (i < H.w) & (j < H.d); m = np.zeros(px.shape, bool); m[ok] = wall[j[ok], i[ok]]; stop += m
        light[q2] += (f * np.clip(1 - stop * 0.4, 0, 1))[..., None] * np.asarray(c, F) * a * k0
    light += (T.sunbeams(H, (h_, w_)) * (1 - dusk))[..., None] * np.array([0.60, 0.48, 0.26]); light = np.minimum(light, 1.0 + 0.16 * (1 - np.exp(-np.maximum(0, light - 1) / 0.4))); out = img * light
    import cv2
    solid = np.zeros((h_, w_), bool)
    for (i, j) in H.walls: solid[(H.y + j) * 16:(H.y + j + 1) * 16, (H.x + i) * 16:(H.x + i + 1) * 16] = True
    f3 = light.astype(np.float32).copy(); f3[solid] = 0; by = np.maximum.reduce([np.roll(np.roll(f3, a, 0), b, 1) for a, b in ((0, 18), (0, -18), (18, 0), (-18, 0), (0, 26), (0, -26))]); by = cv2.blur(by, (13, 13)); wl = light.copy(); wl[solid] = np.maximum(by[solid] * 0.94, np.array(dayroom) * (1 - dusk) + np.array(room) * dusk * 1.25)                                           # a wall is lit by the rooms it borders
    for (line, s, X, Y_, g) in sorted(items, key=lambda q: q[0]):
        for u, k in ((s, 0), (g, 1)):
            if u is None: continue
            a, b = np.nonzero(u.on); v_, w2 = a - u.oy + int(Y_), b - u.ox + int(X); ok = (v_ >= 0) & (v_ < h_) & (w2 >= 0) & (w2 < w_); a, b, v_, w2 = a[ok], b[ok], v_[ok], w2[ok]; fy = int(np.clip(line - 4, 0, h_ - 1))
            if Y_ == 0: l = np.where(solid[np.clip(v_ + 8, 0, h_ - 1), w2][:, None], wl[np.clip(v_ + 8, 0, h_ - 1), w2], light[np.clip(np.full(len(w2), int(line) + 6), 0, h_ - 1), w2])
            elif u.on.shape[1] > 40: l = light[np.full(len(w2), fy), w2]
            else: l = light[fy, int(np.clip(X, 0, w_ - 1))]
            out[v_, w2] = u.rgb[a, b] * (np.maximum(l, 0.75 + 0.3 * dusk) if k else l)
    return np.clip(out, 0, 255)


def runner(w, d):
    """A long narrow rug for the passage: red, a pale line down each side, lozenges down its middle."""
    s = Sheet(w, d, w // 2, d); y, x = np.mgrid[0:d, 0:w]; u = np.abs(x - w / 2 + 0.5); v = np.mod(y + 5, 14) - 7; t = 3.0 + 0.4 * (specks(x // 2, y, 5) - 0.5); c = pick(LACQUER, t); q = u * 1.0 + np.abs(v + 0.5) * 0.9; c = np.where((q < 6.2)[..., None], pick(MUSTARD, t + 0.6), c); c = np.where((q < 4.2)[..., None], pick(TEAL, t), c); c = np.where((q < 1.8)[..., None], pick(CREAM, t + 1), c); c = np.where(((u > w / 2 - 2.6) & (u < w / 2 - 1.2))[..., None], pick(CREAM, t + 0.6), c); c = np.where((u > w / 2 - 1.2)[..., None], pick(LACQUER, t - 1.2), c); fr = (y < 2) | (y > d - 3); c = np.where(fr[..., None], pick(CREAM, t + 0.4), c); s.on[:] = ~(fr & (x % 2 == 1)); s.rgb[:] = c; return s


def rugs(img, H):
    for k, w, d, x, y in RUGS:
        s = (runner if k == "runner" else getattr(R, k))(w, d); a, b = np.nonzero(s.on); v_, u_ = a - s.oy + H.y * 16 + y, b - s.ox + H.x * 16 + x; sh = (slice(H.y * 16 + y - d + 2, H.y * 16 + y + 2), slice(H.x * 16 + x - w // 2 + 1, H.x * 16 + x + w // 2 + 2)); img[sh] *= 0.84; img[v_, u_] = s.rgb[a, b]


if __name__ == "__main__":
    from PIL import Image
    from blushgrove_stress import ground
    if sys.argv[1] == "stage": write_stage(); sys.exit()
    if len(sys.argv) > 3: Image.fromarray(whole(dict(day=0.0, dusk=0.8, night=1.0)[sys.argv[2]]).astype(np.uint8)).resize((WIDE * 32, HIGH * 32), 0).save(sys.argv[1]); sys.exit()
    out, when = sys.argv[1], sys.argv[2] if len(sys.argv) > 2 else "dusk"; H = Tavern(1, 1); W_, H_ = (H.w + 2) * 16, (H.d + 4) * 16; g = np.asarray(ground(W_, H_)).astype(F).copy(); im = scene(H, standing() + living(0.4) + people(0.4), g, LAMPS, dict(day=0.0, dusk=0.85, night=1.0)[when]); Image.fromarray(im.astype(np.uint8)).resize((W_ * 3, H_ * 3), 0).save(out)
