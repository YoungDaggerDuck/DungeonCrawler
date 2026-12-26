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
import folk_more  # noqa: E402,F401
import taproom as P  # noqa: E402
import tavern_yard as Y  # noqa: E402
import garden as G  # noqa: E402
import greenery as N  # noqa: E402
import teahouse as T  # noqa: E402
import tearoom as R  # noqa: E402
from taproom import AMBER, FIELD, OAK, stones  # noqa: E402
import tavern_rooms as M  # noqa: E402
import tavern_looks as L  # noqa: E402
import stable as DS  # noqa: E402
from tearoom import CEDAR, CLAY, CREAM, HONEY, INDIGO, IRON, LACQUER, MUSTARD, PAPERLIT, ROSE, STONE, TEAL, WALNUT  # noqa: E402

LIME = ramp("#8d7a72", "#ab968a", "#c8b3a0", "#dfcbb2", "#efdfc6", "#faefd9", "#fffaec")                    # limewash, a little yellow with smoke
OCHRE = ramp("#7a4c36", "#9c6843", "#bd8752", "#d6a467", "#e8bf83", "#f4d6a4", "#fdeccb")                   # the walls within
DARKOAK = ramp("#2f1f22", "#442c29", "#5d3d32", "#79523f", "#97694e", "#b48463", "#d3a684")
pick = T.pick
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

# `#` wall, `W` a wall with a window; `h` the hall's boards, `p` the games room's, `f` flagstones, `k` the kitchen's tiles, `s` the snug, `b` the brewhouse, `t` the bathhouse, `g` a room to sleep in, `c` the passage; `D` a doorway; `.` out of doors.
ROOMS = dict(kitchen=(1, 1, 10, 7, "k"), snug=(1, 9, 10, 14, "s"), brew=(1, 16, 13, 22, "b"), hall=(12, 1, 31, 14, "h"), games=(33, 1, 41, 7, "p"), bath=(33, 9, 41, 14, "t"), family=(33, 16, 41, 21, "g"), nook=(33, 23, 41, 28, "g"), passage=(43, 1, 45, 28, "c"), good=(47, 1, 55, 6, "g"), twin=(47, 8, 55, 13, "g"), pair=(47, 15, 55, 20, "g"), long=(47, 22, 55, 28, "g"))
CORNER = dict(hall=(15, 1))                                                                                       # where a room is told from, if not its corner: the hall was made three tiles wider to the west (the owner, 24 December)
DOORS = [(11, 2), (11, 5), (11, 9), (14, 19), (14, 20), (32, 5), (32, 6), (42, 4), (42, 11), (42, 18), (42, 25), (46, 3), (46, 10), (46, 17), (46, 25), (22, 15), (23, 15), (24, 15), (44, 29)]
WINDOWS = [(5, 0), (6, 0), (28, 0), (36, 0), (37, 0), (44, 0), (50, 0), (51, 0), (3, 23), (4, 23), (8, 23), (9, 23), (16, 15), (17, 15), (19, 15), (20, 15), (26, 15), (27, 15), (29, 15), (30, 15), (35, 29), (36, 29), (39, 29), (40, 29), (49, 29), (50, 29), (53, 29), (54, 29)]


def planned():
    g = [["."] * 57 for _ in range(30)]
    for x0, y0, x1, y1, c in ROOMS.values():
        for y in range(y0 - 1, y1 + 2):
            for x in range(x0 - 1, x1 + 2):
                if g[y][x] == ".": g[y][x] = "#"
    for x0, y0, x1, y1, c in ROOMS.values():
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1): g[y][x] = c
    for x, y in DOORS: g[y][x] = "D"
    for x, y in WINDOWS: assert g[y][x] == "#", (x, y); g[y][x] = "W"
    for x, y in [(22, 14), (23, 14), (24, 14)]: g[y][x] = "f"
    return ["".join(r) for r in g]


PLAN = planned()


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


def wet_tiles(X, Y):
    """The bathhouse's: small tiles of slate, a pale line of them here and there, wet in places."""
    i, j = np.floor(X / 8).astype(int), np.floor(Y / 8).astype(int); a, b = np.mod(X, 8), np.mod(Y, 8); t = 3.0 + 0.9 * (specks(i, j, 25) - 0.5) + 0.9 * (field(X, Y * 1.3, 11, 14) > 0.62) * ((a + b) % 7 < 2); pale = (j % 4 == 1) & (i % 2 == 0); t = np.where((a >= 7) | (b >= 7), 1.6, np.where((a < 1) | (b < 1), t + 0.6, t)); c = pick(M.SOAPY, t); q = pale & ~((a >= 7) | (b >= 7)); c[q] = pick(M.SOAPY, t + 1.4)[q]; return c


def game_boards(X, Y): return boards(X, Y, OAK, 5, 40, 2.5, 31)


FLOORS = dict(h=boards, p=game_boards, f=flags, k=clay_tiles, s=snug_boards, b=flags, t=wet_tiles, g=long_boards, c=long_boards, D=flags)
FLAT = "hpfksbtgcD"


# ------------------------------------------------------------------------------------------------------------ the house

def beam_top(gx, gy, n, e, s, w, i, j): return T.top_tone(gx, gy, n, e, s, w, i, j) - 0.5


class Tavern(T.House):
    def __init__(self, x=0, y=0, plan=None):
        self.x, self.y, self.plan = x, y, [r for r in (plan or PLAN)]; self.w, self.d = len(self.plan[0]), len(self.plan); assert all(len(r) == self.w for r in self.plan), [len(r) for r in self.plan]
        g = lambda s: {(i, j) for j, r in enumerate(self.plan) for i, c in enumerate(r) if c in s}; self.walls, self.windows, self.floors, self.doors = g("#W"), g("W"), g(FLAT), g("D"); self.outer = {(i, j) for (i, j) in self.doors if any(self.at(i + a, j + b) == "." for a, b in ((0, 1), (1, 0), (-1, 0)))}

    def at(self, i, j): return self.plan[j][i] if 0 <= i < self.w and 0 <= j < self.d else "."

    def lay(self, img, room=None):
        for (i, j) in sorted(self.floors):
            a, b = (self.x + i) * 16, (self.y + j) * 16; yy, xx = np.mgrid[b:b + 16, a:a + 16]; c = self.plan[j][i]
            if c == "D": c = "f" if (i, j) in self.outer else "h"
            q = FLOORS[c](xx, yy); img[b:b + 16, a:a + 16] = q
            for (di, dj, sl, fl) in ((1, 0, (slice(None), slice(13, 16)), 0), (0, 1, (slice(13, 16), slice(None)), 1)):                    # a strip of oak where one floor meets another
                o = self.plan[j + dj][i + di] if j + dj < self.d and i + di < self.w else "."
                if o in FLAT[:-1] and c in FLAT[:-1] and o != c: u = (yy if fl == 0 else xx)[sl]; k = (xx if fl == 0 else yy)[sl] % 16 - 13; img[b:b + 16, a:a + 16][sl] = pick(OAK, np.array([4.0, 3.2, 1.2])[k] - 1.2 * (u % 32 == 0))
            if room is not None: room[b:b + 16, a:a + 16] = True
        return img

    def build(self, lit=1.0):
        """The walls, all at once, so that one shades another; then taken apart by rows. Out of doors: a foot of field stones, limewash between posts of oak, a brace here and there, windows of small panes. Within: boards to the height of a chair, ochre over them."""
        W, D = self.w * 16 + 8, self.d * 16; v = Vox(W, D, 24, front=2); X0 = -W / 2 + 4; has = lambda i, j: (i, j) in self.walls; indoor = lambda i, j: (i, j) in self.floors and (i, j) not in self.outer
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
            m = s.on & (s.place > -D + j * 16 + (1.5 if j else -9)) & (s.place <= -D + (j + 1) * 16 + 1.5)                                   # a wall's foot of stones stands out before it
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


def room(name): x, y, *_ = CORNER.get(name, ROOMS[name]); return x * 16, y * 16


def beds():
    """Who sleeps where: (which room, its picture with nobody in it, foot), in pixels from the house's corner; `sleeping(k, who)` with somebody."""
    q = lambda name, make, x, y: (name, make, room(name)[0] + x, room(name)[1] + y); one = lambda c, sd: (lambda who=0: P.bed(c, who, 26, sd))
    return [q("good", lambda who=0: M.four_poster(INDIGO, who), 104, 55), q("twin", one(TEAL, 5), 84, 46), q("twin", one(MUSTARD, 7), 126, 46), q("pair", lambda who=0: P.bed(ROSE, who, 42, 3), 108, 46), q("nook", one(TEAL, 11), 20, 46), q("nook", one(LACQUER, 12), 98, 46), q("long", one(INDIGO, 9), 24, 45), q("long", one(MUSTARD, 13), 60, 45), q("long", one(ROSE, 14), 96, 45), q("long", one(TEAL, 15), 130, 45),
            q("family", one(P.MOSSY, 16), 20, 46), q("family", one(ROSE, 17), 58, 46), q("family", one(MUSTARD, 18), 96, 46)]


# What only stands in the house: what it is called, its picture, its foot, its line if not its foot, and which ground it stops feet on, in pixels from its foot (from, to across; from, to down). None: one walks over it or behind it.
def inside():
    out = []; at = [0, 0]
    def q(name, s, x, y, rect=None, line=None): out.append((name, s, at[0] + x, at[1] + y, at[1] + (y if line is None else line), rect))
    def pair(L): out.extend((n, s, at[0] + x, at[1] + y, at[1] + l, r) for n, s, x, y, l, r in L)
    stool = lambda x, y: q("Stool", P.stool(), x, y, (-6, 6, -9, 0)); stand = lambda x, y: q("Stand", P.night_stand(), x, y, (-7, 7, -10, 0)); seat = lambda x, y, way="back": q("Chair", M.chair(OAK, way), x, y, (-7, 7, -10, 0))
    # the hall
    at[:] = room("hall"); q("BackBar", P.back_bar(), 32, 11, (-56, 56, -14, 0)); q("Bar", P.bar(), 32, 47, (-56, 56, -15, 0)); q("Notices", P.notice_board(), 127, 6, (-16, 16, -6, 0)); q("Slate", P.slate(), 111, 36, (-8, 8, -4, 0)); stand(262, 10); [stool(x, 62) for x in (-12, 14, 40, 66)]
    q("Bench", P.bench(), 44, 89, (-32, 32, -9, 0)); q("LongTable", P.long_table(64, 0, False), 44, 110, (-32, 32, -14, 0)); q("Bench", P.bench(), 44, 125, (-32, 32, -9, 0)); q("BarrelTable", Y.barrel_table(), -24, 104, (-8, 8, -10, 0))
    # in the corner, as far from everybody as the hall goes: a table with nobody at it but him, the chair nobody takes, and an empty cage
    q("LonelyTable", P.lonely_table(), -31, 199, (-11, 11, -16, 0)); seat(-31, 216); q("Cage", P.bird_cage(), -9, 178, (-5, 5, -6, 0))
    pair(side_chair("east", LACQUER, 1, 140, 91)); q("DiceTable", P.round_table("dice"), 166, 92, (-11, 11, -18, 0)); pair(side_chair("west", INDIGO, 2, 192, 91)); q("RoundTable", P.round_table("supper"), 156, 148, (-11, 11, -18, 0)); stool(134, 144); stool(178, 144); stool(156, 127); q("CardTable", P.round_table("cards"), 236, 134, (-11, 11, -18, 0)); stool(214, 130); stool(258, 130); stool(236, 113)
    q("Piano", M.piano(), 246, 188, (-21, 21, -20, 0)); q("PianoStool", P.stool(LACQUER), 246, 205, (-6, 6, -9, 0)); q("BardStool", P.stool(LACQUER), 200, 208, (-6, 6, -9, 0)); q("Barrel", R.barrel(), 262, 220, (-8, 8, -10, 0)); q("Coats", P.coat_stand(), 106, 219, (-6, 6, -9, 0)); q("GreatTable", P.great_table(), 52, 184, (-28, 28, -20, 0)); [stool(52 + dx, 184 + dy) for dx, dy in ((-15, -27), (15, -27), (-40, -5), (40, -5), (-15, 15), (15, 15))]; q("Candles", P.candle_stand(), 162, 220, (-5, 5, -5, 0))
    # the kitchen
    at[:] = room("kitchen"); q("KitchenTable", R.kitchen(42), 55, 15, (-21, 21, -14, 0)); q("Pantry", M.pantry(), 138, 11, (-22, 22, -10, 0)); q("CookTable", P.cauldron_table(), 48, 67, (-28, 28, -16, 0)); q("Dresser", R.kitchen(42), 116, 70, (-21, 21, -14, 0)); q("Barrel", R.barrel(), 10, 108, (-8, 8, -10, 0)); q("Sack", R.sack(0), 30, 108, (-8, 8, -8, 0)); q("Sack", R.sack(1), 47, 109, (-8, 8, -8, 0)); q("Oranges", R.basket("orange"), 70, 107, (-8, 8, -8, 0)); q("Firewood", R.firewood(2), 106, 108, (-16, 16, -10, 0)); q("Barrel", R.barrel(), 150, 108, (-8, 8, -10, 0))
    # the snug
    at[:] = room("snug"); [q("Bookcase", R.bookcase(32, k), x, 11, (-16, 16, -9, 0)) for k, x in ((1, 20), (5, 54))]; q("Painting", M.painting(1), 150, 5, None, 1); pair(side_chair("east", P.MOSSY, 1, 34, 71)); q("BoardTable", P.round_table("board"), 60, 72, (-11, 11, -18, 0)); pair(side_chair("west", LACQUER, 0, 86, 71)); q("Desk", R.desk(), 91, 15, (-16, 16, -13, 0)); seat(91, 32); q("Plant", R.pot_plant(0), 148, 92, (-6, 6, -9, 0)); q("FlowerTable", M.flower_table(0), 10, 92, (-8, 8, -11, 0)); q("ReadingChair", P.armchair("front", TEAL, 2), 137, 62, (-10, 10, -16, 0))
    # the brewhouse
    at[:] = room("brew"); q("Vat", L.vat_stone(), 92, 40, (-18, 18, -28, 0)); q("Hops", M.hops(56), 92, 5, None, 0); q("Casks", M.casks(3, 2), 162, 42, (-32, 32, -24, 0)); q("Malt", M.malt(), 28, 106, (-19, 19, -15, 0)); q("Barrel", R.barrel(), 62, 108, (-8, 8, -10, 0)); q("Barrel", R.barrel(), 82, 106, (-8, 8, -10, 0)); q("CasksLow", M.casks(3), 162, 108, (-32, 32, -24, 0))
    # the games room
    at[:] = room("games"); q("Darts", P.dart_board(), 24, 14, None, 1); q("Cues", M.cue_rack(), 56, 15, None, 1); q("Trophies", M.trophies(), 104, 13, None, 1); q("Bagatelle", M.bagatelle(), 84, 72, (-32, 32, -28, 0)); q("ArmTable", Y.barrel_table(), 30, 102, (-8, 8, -10, 0)); stool(12, 100); stool(48, 100); q("Bench", P.bench(44), 104, 108, (-22, 22, -9, 0)); q("Plant", R.pot_plant(1), 138, 104, (-6, 6, -9, 0))
    # the bathhouse
    at[:] = room("bath"); q("Towels", M.towels(), 66, 8, (-15, 15, -6, 0)); q("Buckets", M.buckets(), 106, 12, (-14, 16, -9, 0)); q("Screen", R.screen(), 8, 0, None) if False else None; q("BathBench", P.bench(40), 122, 92, (-20, 20, -9, 0))
    # the rooms to sleep in
    at[:] = room("good"); q("Wardrobe", M.wardrobe(OAK, 0), 18, 14, (-14, 14, -13, 0)); stand(70, 12); stand(138, 12); q("Painting", M.painting(0), 48, 5, None, 1); q("WritingTable", M.writing_table(), 26, 86, (-19, 19, -14, 0)); seat(26, 70, "front"); q("ArmChair", P.armchair("front", BURG, 2), 124, 90, (-10, 10, -16, 0)); q("FlowerTable", M.flower_table(1), 96, 92, (-8, 8, -11, 0))
    at[:] = room("twin"); q("Wardrobe", M.wardrobe(CEDAR, 1, low=True), 20, 14, (-14, 14, -13, 0)); q("Washstand", M.washstand(), 52, 12, (-12, 12, -10, 0)); stand(105, 12); q("WritingTable", M.writing_table(38, 1), 26, 90, (-19, 19, -14, 0)); seat(26, 74, "front"); q("Trunk", M.trunk(OAK, 1), 126, 92, (-12, 12, -10, 0)); q("Plant", R.pot_plant(0), 66, 92, (-6, 6, -9, 0))
    at[:] = room("pair"); q("Wardrobe", M.wardrobe(OAK, 2, low=True), 20, 14, (-14, 14, -13, 0)); q("Painting", M.painting(2), 48, 5, None, 1); stand(74, 12); stand(140, 12); q("FlowerTable", M.flower_table(1), 10, 92, (-8, 8, -11, 0)); q("Settle", P.bench(44), 60, 92, (-22, 22, -9, 0)); q("ArmChair", P.armchair("front", P.MOSSY, 0), 126, 92, (-10, 10, -16, 0))
    at[:] = room("nook"); q("Washstand", M.washstand(), 58, 12, (-12, 12, -10, 0)); q("Wardrobe", M.wardrobe(CEDAR, 2, low=True), 128, 14, (-14, 14, -13, 0)); q("WritingTable", M.writing_table(38, 2), 28, 90, (-19, 19, -14, 0)); seat(28, 74, "front"); q("Trunk", M.trunk(OAK, 3), 124, 92, (-12, 12, -10, 0)); q("Plant", R.pot_plant(1), 84, 92, (-6, 6, -9, 0))
    at[:] = room("long"); [q("Trunk", M.trunk(OAK if k % 2 else CEDAR, k), x, 110, (-12, 12, -10, 0)) for k, x in enumerate((16, 46))]; q("RoundTable", P.round_table("supper"), 84, 104, (-11, 11, -18, 0)); stool(62, 100); stool(106, 100); q("Painting", M.painting(3), 42, 5, None, 1)
    at[:] = room("family"); q("Wardrobe", M.wardrobe(OAK, 1, low=True), 128, 14, (-14, 14, -13, 0)); q("Painting", M.painting(4), 39, 5, None, 1); q("RoundTable", P.round_table("supper"), 46, 82, (-11, 11, -18, 0)); stool(26, 78); stool(66, 78); q("Books", R.bookcase(32, 9), 110, 92, (-16, 16, -9, 0))
    # the passage
    at[:] = room("passage"); q("Trunk", R.chest(), 12, 12, (-11, 11, -10, 0)); q("Plant", R.pot_plant(1), 40, 208, (-6, 6, -9, 0)); q("FlowerTable", M.flower_table(2), 40, 92, (-8, 8, -11, 0)); q("Candles", P.candle_stand(), 8, 316, (-5, 5, -5, 0)); q("Plant", R.pot_plant(0), 40, 440, (-6, 6, -9, 0)); q("Candles", P.candle_stand(), 8, 206, (-5, 5, -5, 0)); q("Candles", P.candle_stand(), 40, 320, (-5, 5, -5, 0)) if False else None
    return out


BURG = P.BURGUNDY


def side_chair(way, tones, seed, x, y): return [("ChairBack", P.armchair(way, tones, seed, "back"), x, y, y - 6, (-9, 9, -15, 0)), ("ChairArm", P.armchair(way, tones, seed, "arm"), x, y, y, None)]


def standing(): return [(s, x, y, line) for _, s, x, y, line, _ in inside()] + [(make(), x, y) for _, make, x, y in beds()] + [(P.lute_stand(), room("hall")[0] + 216, room("hall")[1] + 180)]


def living(t=0.0):
    """What burns, boils and breathes."""
    q = lambda name, s, x, y: (s, room(name)[0] + x, room(name)[1] + y)
    return [q("hall", L.hearth(t / 3 % 1), 184, 26), q("hall", L.mole(t / 12 % 1), 242, 50), q("kitchen", R.stove(t), 17, 22), q("kitchen", M.oven(t), 97, 28), q("brew", L.kettle(t / 3 % 1), 34, 56), q("brew", L.vat(t / 3 % 1), 92, 40), q("bath", M.bath_stove(t), 26, 30), q("bath", L.tub(t / 6 % 1), 32, 84), q("bath", L.tub((t / 6 + 0.4) % 1), 82, 84), q("snug", M.iron_stove(t), 129, 15), q("long", M.iron_stove(t + 1, 24), 134, 102)]


WHO = {w["name"]: w for w in K.FOLK}


def people(t=0.0):
    """An evening: who is where, and doing what."""
    out = []
    def f(place, name, x, y, line=None, **k): a, b = room(place); out.append((K.figure(WHO[name], t=t, **k), a + x, b + y, b + (line if line is not None else y)))
    cards = lambda a: dict(hands=((0.6, 1.0, -6.4), (-1.4, 5.6, -2.0)), hold=(None, "cards"))
    f("hall", "Holger", 46, 29, pose="talk", mouth="talk"); f("hall", "Knud", 12, 61, 62.5, way="back", seat=6.0, pose="mug", looks="east"); f("hall", "Yrsa", 64, 61, 62.5, way="back", seat=6.0, pose="mug"); f("hall", "Liv", 108, 84, pose="lift", step=0)
    f("hall", "Bo", 26, 87, 89.5, seat=6.0, pose="mug", looks="east", mouth="laugh"); f("hall", "Jonas", 46, 87, 89.5, seat=6.0, pose="cheer", mouth="laugh", eyes="glad"); f("hall", "Dagny", 68, 87, 89.5, seat=6.0, pose="drink"); f("hall", "Ulf", 34, 124, 125.5, way="back", seat=6.0, pose="mug"); f("hall", "Signe", 62, 124, 125.5, way="back", seat=6.0, looks="west")
    f("hall", "Ida", 32, 151, 153.5, seat=6.0, looks="east"); f("hall", "Emil", 52, 151, 153.5, seat=6.0, looks="west", pose="talk", mouth="talk"); f("hall", "Freja", 64, 188, 189.5, way="back", seat=6.0)
    f("hall", "Gudrun", 143, 87, 87.5, way="east", seat=6.4, pose="point", mouth="laugh", eyes="glad"); f("hall", "Frode", 189, 87, 87.5, way="west", seat=6.4, pose="hips"); f("hall", "Stranger", 156, 125, 127.5, seat=6.0)
    f("hall", "Odd", 214, 129, 130.5, way="east", seat=6.0, pose=cards(0)); f("hall", "Torben", 258, 129, 130.5, way="west", seat=6.0, pose=cards(0)); f("hall", "Asta", 236, 111, 113.5, seat=6.0, pose=dict(hands=((-2.4, 5.0, -2.4), (-2.4, 5.0, -2.4)), hold=("cards", None)))
    f("hall", "Ebbe", 200, 207, 208.5, seat=6.0, pose="strum", mouth="talk"); f("hall", "Rosa", 144, 186, pose="arms", mouth="laugh", eyes="glad")
    f("kitchen", "Berit", 44, 45, mouth="smile"); f("snug", "Agnete", 37, 67, 67.5, way="east", seat=6.4, pose="talk", mouth="talk"); f("snug", "Villads", 83, 67, 67.5, way="west", seat=6.4, pose="hips"); f("snug", "Edda", 184, 74, 77.5, seat=6.4, pose="point", eyes="open")
    f("games", "Hjalmar", 13, 99, 100.5, way="east", seat=6.0, pose="point", mouth="laugh"); f("games", "Magnus", 47, 99, 100.5, way="west", seat=6.0, pose="hips"); f("games", "Viggo", 92, 88, way="back", looks="east"); f("games", "Theo", 128, 66, way="west", pose="folded"); f("brew", "Mo", 122, 60, pose="mug", looks="west")
    bx, by = room("bath"); out.append((K.bather(WHO["Osvald"], eyes="shut", mouth="smile"), bx + 82, by + 68, by + 85)); f("passage", "Balder", 24, 180, way="back", step=0); f("pair", "Nanna", 44, 60, pose="stand", mouth="smile"); return out


BU, SP, NI, TO = P.BURGUNDY, P.SPRUCE, P.NIGHT, P.TOBACCO
RUGS = [("hall", lambda: P.wool_rug(108, 62, BU), 166, 107), ("hall", lambda: P.hide(84, 56), 200, 222), ("hall", lambda: P.wool_rug(104, 62, SP, seed=5), 52, 204), ("snug", lambda: P.wool_rug(110, 58, TO, BU, seed=3), 60, 88), ("games", lambda: P.wool_rug(50, 28, NI, seed=2), 30, 111) if False else ("games", lambda: P.wool_rug(96, 48, SP, seed=4), 84, 84), ("bath", lambda: P.wool_rug(44, 24, NI, seed=5), 78, 44),
        ("good", lambda: P.wool_rug(70, 44, BU, NI, seed=6), 100, 72), ("twin", lambda: P.wool_rug(60, 26, SP, seed=7), 104, 74), ("pair", lambda: P.wool_rug(66, 40, BU, seed=8), 106, 70), ("nook", lambda: P.wool_rug(52, 34, NI, seed=9), 72, 74), ("long", lambda: P.wool_rug(110, 28, TO, SP, seed=10), 74, 78), ("family", lambda: P.wool_rug(56, 34, TO, BU, seed=11), 46, 86),
        ("passage", lambda: P.wool_rug(24, 120, BU, along="y"), 24, 136), ("passage", lambda: P.wool_rug(24, 120, BU, along="y", seed=2), 24, 270), ("passage", lambda: P.wool_rug(24, 120, BU, along="y", seed=4), 24, 404)]
WARM, SOFT, COLD = (1.20, 0.72, 0.40), (1.12, 0.80, 0.50), (0.42, 0.66, 1.16)
LIGHTS = [("hall", 184, 24, 11.0, WARM, 1.05), ("hall", 32, 34, 5.6, SOFT, 0.55), ("hall", 44, 106, 5.4, SOFT, 0.52), ("hall", -26, 190, 3.6, COLD, 0.66), ("hall", 166, 84, 4.0, SOFT, 0.35), ("hall", 236, 134, 4.6, SOFT, 0.45), ("hall", 156, 142, 4.4, SOFT, 0.42), ("hall", 246, 170, 5.0, SOFT, 0.55), ("hall", 52, 168, 5.6, SOFT, 0.74), ("hall", -24, 96, 4.4, SOFT, 0.46), ("hall", 162, 212, 6.0, SOFT, 0.75), ("kitchen", 17, 28, 5.4, WARM, 0.8), ("kitchen", 97, 30, 5.6, WARM, 0.75), ("kitchen", 52, 56, 4.4, SOFT, 0.35), ("snug", 129, 12, 6.0, WARM, 0.78), ("snug", 60, 60, 4.0, SOFT, 0.45), ("snug", 84, 8, 3.8, SOFT, 0.4),
          ("brew", 34, 60, 7.0, WARM, 0.95), ("brew", 124, 64, 6.6, SOFT, 0.70), ("brew", 72, 96, 5.0, SOFT, 0.45), ("games", 84, 44, 7.0, SOFT, 0.80), ("games", 30, 92, 5.4, SOFT, 0.60), ("bath", 26, 36, 5.6, WARM, 0.75), ("bath", 100, 50, 5.4, SOFT, 0.5), ("good", 70, 14, 5.4, SOFT, 0.66), ("good", 138, 14, 5.2, SOFT, 0.60), ("good", 18, 72, 5.4, SOFT, 0.64), ("twin", 105, 14, 6.0, SOFT, 0.74), ("twin", 18, 76, 5.4, SOFT, 0.60), ("pair", 74, 14, 5.4, SOFT, 0.66), ("pair", 140, 14, 5.2, SOFT, 0.60), ("nook", 20, 76, 6.0, SOFT, 0.76), ("nook", 58, 30, 5.2, SOFT, 0.44), ("long", 134, 96, 6.2, WARM, 0.76), ("long", 84, 92, 5.4, SOFT, 0.60), ("family", 46, 70, 6.0, SOFT, 0.74),
          ("passage", 24, 44, 5.0, SOFT, 0.5), ("passage", 24, 150, 5.0, SOFT, 0.5), ("passage", 24, 260, 5.0, SOFT, 0.5), ("passage", 24, 370, 5.0, SOFT, 0.5), ("hall", 120, 246, 5.0, WARM, 0.6)]
LAMPS = [(room(n)[0] + x, room(n)[1] + y, r, c, a) for n, x, y, r, c, a in LIGHTS]


# ------------------------------------------------------------------------------------------------------------ the hollow it stands in, in tiles

WIDE, HIGH, HX, HY = 75, 52, 9, 5                                                                              # the hollow, and where in it the house stands
TREE = (32.6, 29.2)                                                                                              # the old one in the court, with a bench round it
ROAD = [(33.4, 29.5), (34.6, 33), (34.2, 37), (32.8, 41), (33.4, 46), (34.4, 51)]                                # from the court to the way in


TRODDEN = ((38, 24, 27), (39, 23, 28), (40, 22, 29), (41, 22, 29), (42, 24, 28), (38, 47, 52), (39, 47, 52), (40, 47, 52), (41, 48, 51))      # about the fire and in the donkey's stall the grass is trodden away: row by row, from where to where


def hollow():
    """The letters of the ground: rock all round, grass, the trodden earth of the road and of the court before the door."""
    g = [["k"] * WIDE for _ in range(HIGH)]; way = np.concatenate([np.linspace(a, b, 24) for a, b in zip(ROAD, ROAD[1:])])
    for y in range(HIGH):
        for x in range(WIDE):
            u, v = (x + 0.5 - 37.4) / 36.0, (y + 0.5 - 25.4) / 23.6; a = np.arctan2(v, u); r = (abs(u) ** 3.6 + abs(v) ** 3.6) ** (1 / 3.6) - 0.022 * np.sin(3 * a + 0.8) - 0.022 * np.sin(5 * a + 2.0) - 0.022 * (h(x // 2, y // 2, 4) - 0.5)
            if r < 1.0: g[y][x] = "^"
            if np.min(np.hypot(way[:, 0] - x - 0.5, way[:, 1] - y - 0.5)) < 1.55: g[y][x] = "Z"
            if HX + 15 <= x <= HX + 31 and HY + 16 <= y <= HY + 25 and not ((x - HX - 23) / 9.4) ** 2 + ((y - HY - 15) / 10.6) ** 2 > 1: g[y][x] = "Z"
            if HX - 2 <= x <= HX + 58 and HY - 2 <= y <= HY + 24 and g[y][x] == "k": g[y][x] = "^"
            if any(y == r and a <= x <= b for r, a, b in TRODDEN): g[y][x] = "Z"
    return ["".join(r) for r in g]


def write_stage():
    """The hollow, for the game to paint (tests/Game/StageShots.cs, StagesInLayers)."""
    m = hollow(); t = [["."] * WIDE for _ in range(HIGH)]; t[40][6] = "3"; open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "stages", "tavern.layers"), "w").write("\n".join(m) + "\n\n" + "\n".join("".join(r) for r in t) + "\n"); print("\n".join(m))


def _rim():
    """Trees along the rock, each kind and shape by its place; none where the house or the road is."""
    out = []; k = 0
    for q in np.linspace(0, 1, 47)[:-1]:
        a = 2 * np.pi * q + 0.06; c, s_ = np.cos(a), np.sin(a); e = 3.6; f = (abs(c) ** e + abs(s_) ** e) ** (-1 / e); k += 1; r = 0.905 - 0.05 * h(k, 7); x, y = 37.4 + 36.0 * f * c * r, 26.4 + 23.4 * f * s_ * r
        if abs(x - 34) < 3.4 and y > 44: continue
        if HX - 1.4 < x < HX + 58.4 and HY - 0.4 < y < HY + 31: continue
        out.append((round(x + 1.0 * (h(k, 1) - 0.5), 1), round(y + 1.0 * (h(k, 2) - 0.5), 1), (0, 1, 2, 0, 1, 2, 3)[int(7 * h(k, 3))], 1 + int(4 * h(k, 4))))
    return out


TREES = _rim() + [(6.6, 33.4, 1, 2), (12.4, 45.0, 2, 3), (22.4, 45.6, 0, 4)]
BUSHES = [("Bush", 10, 4.4, 9.6), ("Fern", 3, 5.4, 18.0), ("DryGrass", 0, 4.6, 24.6), ("Bush", 11, 3.6, 29.2), ("Fern", 1, 5.2, 37.0), ("Bush", 5, 4.8, 43.0), ("DryGrass", 2, 17.4, 46.6), ("Bush", 10, 27.0, 47.4), ("Bush", 4, 30.6, 45.2), ("DryGrass", 1, 37.8, 46.0), ("Fern", 3, 46.6, 48.2), ("Bush", 11, 57.0, 48.4), ("Bush", 5, 64.4, 47.0), ("Bush", 10, 69.6, 44.0), ("DryGrass", 3, 70.4, 36.6), ("Fern", 1, 69.8, 30.0), ("Bush", 11, 69.4, 22.6), ("Bush", 4, 70.0, 14.2), ("DryGrass", 0, 68.8, 8.6), ("DryGrass", 0, 37.8, 35.4), ("Bush", 10, 26.4, 45.0), ("Fern", 1, 37.4, 40.4), ("DryGrass", 2, 45.6, 37.2)]
POSTS = [(26.6, 23.2), (38.4, 23.2), (31.4, 34.6), (30.4, 41.8), (36.8, 46.8), (24.6, 36.6), (43.4, 38.4), (57.0, 42.2), (36.4, 32.2)]          # lamps on posts
POLES = [(8.4, 31.4), (21.6, 31.2), (8.2, 41.4), (21.8, 41.2)]                                                    # and what the strings of lights hang from
STRINGS = [((8.4, 31.4), (21.6, 31.2), 13, 0), ((8.2, 41.4), (21.8, 41.2), 14, 1), ((8.4, 31.4), (8.2, 41.4), 6, 1), ((21.6, 31.2), (21.8, 41.2), 6, 2), ((21.6, 31.2), (26.6, 23.2), 8, 0)]


def pole(high=44):
    v = Vox(16, 10, high + 6); v.add(v.box(-3, 3, -5.4, 0.6, 0, 3), FIELD, tex=stones); v.add(v.box(-1.5, 1.5, -4, -1, 0, high), OAK, tone=0.2); v.add(v.box(-2.4, 2.4, -4.8, -0.2, high, high + 1.6), OAK, tone=0.8); return v.sheet()


def string(a, b, sag, seed):
    """A cord from a to b, in pixels, and where its jars hang."""
    n = int(np.hypot(b[0] - a[0], b[1] - a[1])); u = np.arange(n + 1) / n; x = a[0] + (b[0] - a[0]) * u; y = a[1] + (b[1] - a[1]) * u + sag * 4 * u * (1 - u); x0, y0 = int(min(x)) - 1, int(min(y)) - 1; s = Sheet(int(max(x)) - x0 + 2, int(max(y)) - y0 + 2, -x0, -y0)
    for i, (p, q) in enumerate(zip(x, y)): s.put(int(round(p)), int(round(q)), np.array(WALNUT[2 + (i % 3 == 0)]))
    many = max(2, int(n / 23)); return s, [(int(round(np.interp(k, u, x))), int(round(np.interp(k, u, y))) + 1, (j + seed) % 3) for j, k in enumerate((np.arange(many) + 0.6) / (many + 0.2))]


PATCH = ((59.4, 41.4), (60.6, 43.0), (63.2, 41.6), (64.8, 43.2), (58.2, 43.4), (62.2, 44.6), (66.0, 41.0), (59.8, 45.4), (64.0, 45.6), (66.4, 44.8))                     # pumpkins
HENS = (("peck", 0, 1, 48.4, 43.2), ("stand", 1, -1, 51.6, 43.8), ("stand", 2, 1, 46.8, 44.4), ("peck", 1, -1, 54.0, 43.6))
STALLS, CAMP, SIGN, SHED = [(28.4, 35.4), (38.2, 35.4)], (26.0, 41.0), (37.0, 22.4), (50.0, 40.625); DONKEY = tuple(SHED[k] + DS.BEAST[k] / 16 for k in (0, 1))
TABLES = [(15.0, 34.6), (15.0, 39.6)]


def outside():
    """What only stands in the yard, as `inside` tells it, in pixels from the hollow's upper left corner."""
    q = lambda name, s, x, y, rect=None, line=None: (name, s, int(round(x * 16)), int(round(y * 16)), int(round((y if line is None else line) * 16)), rect); b, w, e = HY + 16, HY + 24, HY + 30; far, near = M.tree_bench()
    out = [*(("Planter", Y.planter(26, i), int((HX + bx) * 16), by * 16 + 5, by * 16 + 5, (-13, 13, -5, 0)) for i, (bx, by) in enumerate(((4, w), (9, w), (17, b), (20, b), (27, b), (30, b), (36, e), (40, e), (50, e), (54, e)))), *(q("Pole", pole(), x, y, (-3, 3, -6, 0)) for x, y in POLES)]
    out += [q("TreeBench", far, TREE[0], TREE[1] + 0.6, (-26, 26, -34, 0), TREE[1] - 1.0), q("TreeBench", near, TREE[0], TREE[1] + 0.6), q("DoorBench", P.bench(44), 28.0, b + 0.9, (-22, 22, -9, 0)), q("Pumpkin", Y.pumpkin(0), 30.4, b + 0.8, (-7, 7, -8, 0)), q("Pumpkin", Y.pumpkin(2), 34.7, b + 0.7, (-8, 8, -7, 0)), q("BarrelTable", Y.barrel_table(), 39.4, 26.4, (-8, 8, -10, 0)), q("BarrelTable", Y.barrel_table(), 26.0, 27.4, (-8, 8, -10, 0)), q("PorchChair", M.porch_chair(), 39.0, b + 1.0, (-8, 8, -10, 0)), q("Barrel", R.barrel(), 25.0, 23.0, (-8, 8, -10, 0)), q("Barrel", R.barrel(), 25.1, 22.0, (-8, 8, -10, 0)), q("Malt", M.malt(1), 25.4, 26.0, (-19, 19, -13, 0)) if False else q("Cask", R.barrel(), 24.9, 26.4, (-8, 8, -10, 0))]
    for x, y in TABLES: out += [q("YardBench", P.bench(76), x, y - 1.2, (-38, 38, -9, 0)), q("Trestle", Y.trestle(80), x, y, (-40, 40, -15, 0)), q("YardBench", P.bench(76), x, y + 1.1, (-38, 38, -9, 0))]
    cx, cy = CAMP; out += [q("Log", L.log_seat(0), cx, cy - 2.2, (-15, 15, -9, 0)), q("Log", L.log_seat(1), cx, cy + 1.9, (-15, 15, -9, 0)), q("Stump", L.stump(0), cx - 2.9, cy - 0.1, (-6, 6, -9, 0)), q("Stump", L.stump(1), cx + 2.9, cy - 0.1, (-6, 6, -9, 0))]
    out += [q("Well", Y.well(), 38.6, 30.4, (-14, 14, -20, 0)), q("ShedBack", DS.back(), *SHED, (-48, 48, -44, -36), 38.4), q("ShedSide", DS.side(-1), *SHED), q("ShedSide", DS.side(1), *SHED, (44, 49, -30, -14)), q("ShedBed", DS.bed(), *SHED, (-46, -30, -23, -4), SHED[1] - 0.25), q("ShedHay", DS.heap(), *SHED, None, SHED[1] - 0.1), q("ShedPail", DS.pail(), *SHED, (32, 42, -12, -2), SHED[1] - 0.4), q("Trough", DS.trough(), 45.8, 41.4, (-13, 13, -9, 0)), q("Hay", DS.bale(), 55.0, 41.0, (-12, 12, -13, 0)), q("Scarecrow", Y.scarecrow(), 61.6, 40.6, (-5, 5, -8, 0)), q("Target", Y.target(), 42.0, 41.6, (-8, 8, -9, 0)), q("Dummy", Y.dummy(), 45.6, 46.0, (-7, 7, -9, 0)), q("Barrow", Y.wheelbarrow(), 57.4, 45.4, (-13, 13, -12, 0)), q("Barrel", R.barrel(), 48.0, e + 0.9, (-8, 8, -10, 0)), q("Pumpkin", Y.pumpkin(1), 65.0, e + 0.8, (-6, 6, -7, 0)), q("DoorBench", P.bench(44), 60.6, e + 0.95, (-22, 22, -9, 0)),
            q("Firewood", R.firewood(3), 6.0, 13.4, (-16, 16, -10, 0)), q("Firewood", R.firewood(3), 6.0, 15.2, (-16, 16, -10, 0)), q("Block", G.block_and_axe(), 5.0, 17.4, (-9, 9, -11, 0)), q("Cabbages", G.bed_of("cabbage"), 5.6, 21.6, (-24, 24, -28, 0)), q("Carrots", G.bed_of("carrot"), 5.4, 25.2, (-24, 24, -28, 0)), q("Barrel", R.barrel(), 7.4, 28.6, (-8, 8, -10, 0)), q("Leaves", Y.leaf_heap(0), 11.0, 46.4), q("Rake", Y.rake(), 13.4, 46.2), q("Leaves", Y.leaf_heap(1), 38.4, 45.6), q("Leaves", Y.leaf_heap(2), 66.0, 37.6),
            *(q("Pumpkin", Y.pumpkin(k), x, y, (-7, 7, -8, 0) if k % 3 else (-8, 8, -9, 0)) for k, (x, y) in enumerate(PATCH))]
    return out


def cords():
    """The strings of lights: (the cord, its line, [(x, y, which jar)])."""
    out = []
    for a, b, sag, sd in STRINGS:
        top = 41; A, B_ = (a[0] * 16, a[1] * 16 - top), (b[0] * 16, b[1] * 16 - top + (0 if b[1] > 21 else 20)); s, hang = string(A, B_, sag, sd); s.cast = s.glow = None; out.append((A, B_, sag, sd, s, int(max(a[1], b[1]) * 16 + 1), hang))
    return out


def yard(t=0.0):
    """All that is seen before the house, by the foot of each, in pixels from the hollow's upper left corner."""
    q = lambda s, x, y, *k: (s, int(round(x * 16)), int(round(y * 16)), *k); out = [(s, x, y, line) for _, s, x, y, line, _ in outside()] + [q(Y.autumn(k, sd), x, y) for x, y, k, sd in TREES] + [q(N.of(k, i), x, y) for k, i, x, y in BUSHES] + [q(Y.lamp_post(), x, y) for x, y in POSTS]
    out += [q(Y.sign(np.sin(t) * 0.4), *SIGN), q(L.campfire(t / 3 % 1), *CAMP), q(L.stall(0), *STALLS[0]), q(L.stall(1), *STALLS[1]), q(DS.donkey(t / 3 % 1), *DONKEY, int((DONKEY[1] - 0.1) * 16)), q(Y.court_tree(), *TREE), *((Y.glass_light(k), int(TREE[0] * 16) + a, int(TREE[1] * 16) - up, int(TREE[1] * 16) + 2) for a, up, k in Y.HUNG), *(q(Y.hen(look, k, way), x, y) for look, k, way, x, y in HENS)]
    for _, _, _, _, s, line, hang in cords(): out.append((s, 0, 0, line)); out += [(Y.glass_light(k), x, y, line + 1) for x, y, k in hang]
    return out


def outdoors(t=0.0):
    """And who is out there of an evening, in tiles."""
    f = lambda name, x, y, line=None, **k: (K.figure(WHO[name], t=t, **k), int(round(x * 16)), int(round(y * 16)), int(round((line if line is not None else y) * 16)))
    (ax, ay), (bx, by) = TABLES; return [f("Nils", 47.4, 41.0, pose="hips", looks="east"), f("Rune", CAMP[0] - 0.4, CAMP[1] - 2.25, CAMP[1] - 2.1, seat=6.0, pose="mug"), f("Eske", CAMP[0] + 0.7, CAMP[1] - 2.25, CAMP[1] - 2.1, seat=6.0, looks="west", mouth="talk"), f("Mikkel", STALLS[0][0], STALLS[0][1] - 1.6, pose="wave", mouth="smile"),
        f("Birger", ax - 1.4, ay - 1.35, ay - 1.18, seat=6.0, pose="cheer", mouth="laugh"), f("Pernille", ax + 0.2, ay - 1.35, ay - 1.18, seat=6.0, eyes="glad", mouth="laugh"), f("Kaj", ax - 0.6, ay + 1.05, ay + 1.15, way="back", seat=6.0, looks="east"), f("Tilde", 21.0, 38.4, way="east", step=0, pose="arms", mouth="laugh"), f("Alma", 29.6, 31.6, way="east", pose="point"), f("Lone", 53.4, 45.0, way="west", pose="point")]


LEAVES = [ramp("#8a3a1e", "#c25a26", "#e8842e", "#f6ae52"), ramp("#8f6420", "#c8902c", "#eeb740", "#fbdc7c"), ramp("#6b2524", "#9c3a2a", "#c4532e", "#e07a48"), ramp("#6e4a22", "#9a6c2e", "#c4923e", "#e0b860")]
SHAPES = (((0, 0, 2), (1, 0, 3), (0, 1, 1), (1, 1, 1)), ((0, 0, 3), (1, 0, 2), (2, 0, 1)), ((1, 0, 3), (0, 1, 2), (1, 1, 2), (2, 1, 1)), ((0, 0, 3), (1, 1, 1)), ((0, 0, 2), (1, 0, 3), (2, 0, 1), (1, 1, 1), (2, 1, 0)), ((0, 0, 2), (1, 0, 3), (2, 0, 2), (0, 1, 1), (1, 1, 2), (2, 1, 1), (1, 2, 0)))
WAYS = [[(26.0, 28.6), (23.6, 30.4), (21.4, 32.6), (20.6, 36.4)], [(24.4, 30.4), (25.0, 33.6), (25.4, 37.0)], [(36.6, 33.8), (38.4, 37.0), (41.0, 38.0), (44.6, 38.6)], [(53.4, 36.2), (53.6, 38.4), (56.6, 39.6), (58.8, 40.4)], [(44.8, 38.8), (45.2, 40.0)]]


def ground_():
    """The game's own ground, its grass turned a little gold; field stones before the door, stones to step on from it, and leaves that have come down."""
    from PIL import Image
    load = lambda f: np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", "tavern", f + ".png")).convert("RGB")).astype(F)[8:]; g = load("ground"); grass = (g[..., 1] > g[..., 2] * 1.6) & (g[..., 1] > g[..., 0] * 0.92) & (g.mean(2) > 40); g[grass] = np.clip(g[grass] * np.array([1.12, 0.90, 0.82]), 0, 255); rock = np.array([[c == "k" for c in r] for r in hollow()]).repeat(16, 0).repeat(16, 1); square(g); paved(g); strewn(g); fallen(g, rock); return g, load("light"), rock


def strewn(g):
    """In the donkey's stall: straw, and the shade of what stands there."""
    DS.strewn(g, int(round(SHED[0] * 16)), int(round(SHED[1] * 16)))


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
    for x, y, k, sd in TREES + [(TREE[0] - 1.6, TREE[1] - 0.6, 0, 0), (TREE[0] + 2.0, TREE[1] + 0.4, 0, 0), (11.0, 46.2, 1, 0), (38.4, 45.4, 1, 0), (66.0, 37.4, 0, 0)]: r = np.hypot((xx - x * 16) / 40.0, (yy - y * 16 - 2) / 25.0); near = np.maximum(near, np.clip(1.25 - r, 0, 1))
    within = {(i, j) for j, r in enumerate(PLAN) for i, c in enumerate(r) if c != "."}; drift = np.clip((field(xx, yy, 34, 7) - 0.46) * 3.2, 0, 1); road = np.zeros((H_, W_), bool); m = hollow(); Z = np.array([[c == "Z" for c in r] for r in m]).repeat(16, 0).repeat(16, 1); p = 0.03 + 0.72 * near ** 1.4 + 0.16 * drift; p[Z] *= 0.35; order = []
    for j in range(H_ // 3):
        for i in range(W_ // 3):
            x, y = 3 * i + int(3 * h(i, j, 51)), 3 * j + int(3 * h(i, j, 52))
            if y >= H_ - 3 or x >= W_ - 4 or rock[y, x] or rock[min(H_ - 1, y + 2), x]: continue
            if (x // 16 - HX, y // 16 - HY) in within or (x // 16 - HX, (y + 12) // 16 - HY) in within: continue
            if h(i, j, 53) < p[y, x]: order.append((y, x, i, j))
    for y, x, i, j in order:
        t = field(np.array([[x * 1.0]]), np.array([[y * 1.0]]), 22, 9)[0, 0] + 0.5 * (h(i, j, 54) - 0.5); c = LEAVES[0 if t < 0.44 else 1 if t < 0.62 else 2 if t < 0.72 else 3]; flip = h(i, j, 56) > 0.5
        for a, b, k in SHAPES[int(len(SHAPES) * h(i, j, 55))]:
            u, v = x + (2 - a if flip else a), y + b
            if v + 1 < H_ and not (k == 0): g[v + 1, u] *= 0.80
        for a, b, k in SHAPES[int(len(SHAPES) * h(i, j, 55))]: g[y + b, x + (2 - a if flip else a)] = np.asarray(c[k]) * 0.93


def square(g, how=os.environ.get("COURT", "river")):
    """Before the door the earth is laid with stones, thinning out where the road begins and towards the wings (cobbles.py)."""
    import cobbles
    cobbles.lay(g, cobbles.KINDS[how]())


def whole(dusk=0.0, t=0.4, who=None):
    """All of it in one picture."""
    g, light, rock = ground_(); H = Tavern(HX, HY); off = (HX * 16, HY * 16); things = [q for q in standing() + living(t) + (people(t) if who is None else who)] + [(q[0], q[1] - off[0], q[2] - off[1], *[(k - off[1]) for k in q[3:]]) for q in yard(t) + outdoors(t)]
    at = lambda x, y, r, c, a: (x * 16 - off[0], y * 16 - off[1], r, c, a); GLOW = (1.14, 0.76, 0.48)
    lamps = LAMPS + [at(x, y + 0.1, 6.4, GLOW, 0.86) for x, y in POSTS] + [at(CAMP[0], CAMP[1] - 0.4, 7.4, (1.20, 0.70, 0.42), 0.85)] + [at(x, y - 0.2, 6.6, GLOW, 0.72) for x, y in TABLES] + [at(x, y + 0.1, 5.0, GLOW, 0.8) for x, y in STALLS] + [at(50, 40, 5.4, SOFT, 0.5), at(33.0, 21.8, 7.4, (1.2, 0.76, 0.42), 0.95), at(39.4, 26, 3.6, GLOW, 0.4), at(26.0, 27, 3.6, GLOW, 0.4), at(TREE[0], TREE[1] + 0.4, 6.0, GLOW, 0.8)] + [at(HX + bx, by + 0.7, 3.6, GLOW, 0.55) for bx, by in ((4, HY + 24), (9, HY + 24), (17, HY + 16), (20, HY + 16), (27, HY + 16), (30, HY + 16), (36, HY + 30), (40, HY + 30), (50, HY + 30), (54, HY + 30))]
    return scene(H, things, g, lamps, dusk, rim=np.clip(light / 255 * 1.02, 0, 1.0))


# ------------------------------------------------------------------------------------------------------------ where somebody can be, and what for

def spots():
    """
    Every place for somebody to sit, stand, work or sleep: (what for, x, y, which way they look, how high the seat is, their line, which table or company it belongs to, where a mug of theirs stands or None), in pixels from the hollow's upper left corner. Those of one company talk with one another. `front` is south.
    """
    out = []; ox, oy = HX * 16, HY * 16; at = [0, 0]
    def p(kind, x, y, way="front", seat=0.0, line=None, group="", mug=None): out.append((kind, at[0] + x, at[1] + y, way, seat, at[1] + (y if line is None else line), group, None if mug is None else (at[0] + mug[0], at[1] + mug[1], at[1] + mug[2])))
    def inn(name): at[:] = [room(name)[0] + ox, room(name)[1] + oy]
    inn("hall"); [p("Tap", x, 29) for x in (22, -4, 48, 74)]; p("Fetch", 99, 50, "west")
    for x in (-12, 14, 40, 66): p("Bar", x, 61, "back", 6.0, 62.5, "bar", (x + 5, 40 - 12, 47.4))
    for x in (24, 44, 64): p("Bench", x, 87, "front", 6.0, 89.5, "long-a", (x + 5, 100 - 12, 110.4)); p("Bench", x, 124, "back", 6.0, 125.5, "long-a", (x + 5, 107 - 12, 110.4))
    p("Barrel", -39, 102, "east", group="barrel-hall", mug=(-28, 99 - 14, 104.4)); p("Barrel", -9, 102, "west", group="barrel-hall", mug=(-19, 98 - 14, 104.4))
    p("Alone", -31, 180, "front", 6.0, 182.5, "alone"); p("Dare", -31, 215, "back", 6.0, 216.5, "alone")
    p("Dice", 143, 87, "east", 6.4, 87.5, "dice", (159, 81 - 11, 92.4)); p("Dice", 189, 87, "west", 6.4, 87.5, "dice", (174, 81 - 11, 92.4)); p("Table", 134, 143, "east", 6.0, 144.5, "round", (149, 138 - 11, 148.4)); p("Table", 178, 143, "west", 6.0, 144.5, "round", (164, 138 - 11, 148.4)); p("Table", 156, 124, "front", 6.0, 127.5, "round", (161, 133 - 11, 148.4))
    p("Cards", 214, 129, "east", 6.0, 130.5, "cards", (229, 124 - 11, 134.4)); p("Cards", 258, 129, "west", 6.0, 130.5, "cards", (244, 124 - 11, 134.4)); p("Cards", 236, 110, "front", 6.0, 113.5, "cards", (241, 118 - 11, 134.4)); p("Piano", 246, 204, "back", 6.0, 205.5, "music"); p("Bard", 200, 207, "front", 6.0, 208.5, "music")
    for x, y, w in ((150, 206, "east"), (146, 190, "east"), (176, 186, "front"), (196, 180, "front"), (134, 208, "east")): p("Listen", x, y, w, group="music")
    for dx, dy, w, m in ((-15, -28, "front", (-13, -13)), (15, -28, "front", (17, -13)), (-40, -6, "east", (-25, -9)), (40, -6, "west", (25, -9)), (-15, 14, "back", (-13, -4)), (15, 14, "back", (17, -4))): p("Table", 52 + dx, 184 + dy, w, 6.0, 184 + dy + 1.5, "great", (52 + m[0], 184 + m[1] - 11, 184.4))
    for x, y, w in ((121, 172, "east"), (138, 172, "west"), (124, 196, "east"), (141, 196, "west")): p("Dance", x, y, w, group="dance")
    p("Hearth", 170, 46, "back", group="hearth"); p("Hearth", 198, 46, "back", group="hearth"); p("Mole", 242, 66, "back", group="hearth"); p("Notices", 128, 25, "back"); p("Slate", 111, 54, "back")
    inn("kitchen"); p("Cook", 34, 45, "front"); p("Cook", 64, 45, "front"); p("Stove", 17, 41, "back"); p("Oven", 97, 47, "back"); p("Dresser", 116, 51, "front"); p("Pantry", 138, 30, "back"); p("Carve", 55, 33, "back")
    inn("snug"); p("Board", 37, 67, "east", 6.4, 67.5, "board", (53, 61 - 11, 72.4)); p("Board", 83, 67, "west", 6.4, 67.5, "board", (68, 61 - 11, 72.4)); p("Reading", 137, 59, "front", 6.4, 62.5, "snug"); p("Desk", 91, 31, "back", 6.0, 32.5, "snug"); p("Shelf", 20, 29, "back", group="snug"); p("Shelf", 54, 29, "back", group="snug")
    inn("brew"); p("Kettle", 34, 73, "back"); p("Vat", 92, 57, "back"); p("Casks", 150, 47, "back"); p("Casks", 170, 47, "back"); p("Malt", 48, 98, "west")
    inn("games"); [p("Cue", x, y, w, group="cue") for x, y, w in ((66, 90, "back"), (100, 90, "back"), (126, 62, "west"), (42, 62, "east"))]; p("Darts", 24, 62, "back", group="darts"); p("Darts", 44, 46, "west", group="darts"); p("Arm", 12, 99, "east", 6.0, 100.5, "arm"); p("Arm", 48, 99, "west", 6.0, 100.5, "arm"); p("Seat", 94, 106, "back", 6.0, 108.5, "cue"); p("Seat", 114, 106, "back", 6.0, 108.5, "cue")
    inn("bath"); p("Tub", 32, 68, "front", 0.0, 85.0, "bath"); p("Tub", 82, 68, "front", 0.0, 85.0, "bath"); p("Boiler", 26, 47, "back", group="bath"); p("Seat", 112, 90, "back", 6.0, 92.5, "bath"); p("Seat", 132, 90, "back", 6.0, 92.5, "bath")
    for k, (name, make, x, y) in enumerate(beds()):
        b = make(); chin = -45 if name == "good" else -37; at[:] = [ox, oy]
        for hx, _ in b.heads: p("Bed", x + hx, y + chin, "front", 0.0, y + 0.4, "bed-%d" % k)
    inn("good"); p("Write", 26, 67, "front", 6.4, 70.5); p("Rest", 124, 86, "front", 6.4, 90.5); inn("twin"); p("Write", 26, 71, "front", 6.4, 74.5); p("Wash", 52, 29, "back"); inn("pair"); p("Rest", 126, 88, "front", 6.4, 92.5); p("Seat", 50, 90, "back", 6.0, 92.5, "pair"); p("Seat", 70, 90, "back", 6.0, 92.5, "pair"); inn("nook"); p("Write", 28, 71, "front", 6.4, 74.5); p("Wash", 58, 29, "back")
    inn("long"); p("Table", 62, 99, "east", 6.0, 100.5, "long-room", (77, 94 - 11, 104.4)); p("Table", 106, 99, "west", 6.0, 100.5, "long-room", (92, 94 - 11, 104.4)); inn("family"); p("Home", 26, 77, "east", 6.0, 78.5, "family", (39, 72 - 11, 82.4)); p("Home", 66, 77, "west", 6.0, 78.5, "family", (54, 72 - 11, 82.4))
    # out of doors, in tiles
    at[:] = [0, 0]; T_ = lambda kind, x, y, way="front", seat=0.0, line=None, group="", mug=None: p(kind, x * 16, y * 16, way, seat, None if line is None else line * 16, group, mug); b, e = HY + 16, HY + 30
    cx, cy = TREE[0] * 16, (TREE[1] + 0.6) * 16 - 18; near = (TREE[1] + 0.6) * 16 + 0.5; [p("TreeBench", cx + dx, cy + dy, w, 6.0, l, "tree") for dx, dy, w, l in ((-11, 18, "front", near), (11, 18, "front", near), (-22, 4, "west", near), (22, 4, "east", near))]
    for x, y in ((28.0, b + 0.9), (60.6, e + 0.95)): [T_("DoorBench", x + dx, y - 0.14, "front", 6.0, y + 0.03, "door") for dx in (-0.75, 0.75)]
    T_("Rocker", 39.0, b + 0.82, "front", 6.4, b + 1.03, "door"); [(T_("Barrel", x - 0.95, y - 0.1, "east", group="barrel-%d" % k, mug=(x * 16 - 4, y * 16 - 5 - 14, y * 16 + 0.4)), T_("Barrel", x + 0.95, y - 0.1, "west", group="barrel-%d" % k, mug=(x * 16 + 5, y * 16 - 6 - 14, y * 16 + 0.4))) for k, (x, y) in enumerate(((39.4, 26.4), (26.0, 27.4)))]
    for k, (x, y) in enumerate(TABLES): [(T_("Bench", x + dx, y - 1.34, "front", 6.0, y - 1.17, "yard-%d" % k, ((x + dx) * 16 + 4, y * 16 - 10 - 12, y * 16 + 0.4)), T_("Bench", x + dx, y + 1.03, "back", 6.0, y + 1.13, "yard-%d" % k, ((x + dx) * 16 + 4, y * 16 - 3 - 12, y * 16 + 0.4))) for dx in (-1.7, -0.56, 0.56, 1.7)]
    x, y = CAMP; [T_("Fire", x + dx, y + dy, w, 6.0, l, "fire") for dx, dy, w, l in ((-0.46, -2.28, "front", y - 2.17), (0.46, -2.28, "front", y - 2.17), (-0.46, 1.8, "back", y + 1.93), (0.46, 1.8, "back", y + 1.93), (-2.9, -0.2, "east", y - 0.07), (2.9, -0.2, "west", y - 0.07))]
    for k, (x, y) in enumerate(STALLS): T_("Stall", x, y - 1.6, "front", group="stall-%d" % k); [T_("Browse", x + dx, y + 0.9, "back", group="stall-%d" % k) for dx in (-0.8, 0.8)]
    T_("Well", 38.6, 31.5, "back"); T_("Donkey", 51.2, 40.8, "west", group="stable"); T_("Trough", 45.8, 42.5, "back", group="stable"); T_("Grain", 50.0, 44.9, "back", group="stable"); T_("Pumpkins", 61.6, 42.4, "back"); T_("Pumpkins", 63.6, 44.4, "back"); T_("Archery", 42.0, 46.2, "back"); T_("Dummy", 44.5, 46.05, "east"); T_("Easel", 53.4, 45.0, "west"); T_("Rake", 14.2, 46.3, "west"); T_("Rake", 40.0, 45.5, "west"); T_("Chop", 6.2, 17.5, "west"); T_("Garden", 7.7, 20.8, "west"); T_("Garden", 7.6, 24.4, "west"); T_("Straw", SHED[0] - 34.6 / 16, SHED[1] - 21 / 16, "front", 0.0, SHED[1] - 0.2, group="stable")
    for x, y in POSTS: T_("Lamp", x + max(0.9, 1.04 - x % 1), y + 0.5, "west")                                                       # beside its post, never on the tile the post stands on
    T_("Road", 34.4, 50.4, "back"); return out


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
            else: l = np.maximum(light[fy, int(np.clip(X, 0, w_ - 1))], 0.94 * light[min(h_ - 1, fy + 14), int(np.clip(X, 0, w_ - 1))])
            out[v_, w2] = u.rgb[a, b] * (np.maximum(l, 0.75 + 0.3 * dusk) if k else l)
    return np.clip(out, 0, 255)


def rugs(img, H):
    """What lies on the floors: each a little thick, so that its near edge throws a line of shade."""
    for place, make, x, y in RUGS:
        s = make(); a, b = np.nonzero(s.on); X, Y_ = H.x * 16 + room(place)[0] + x, H.y * 16 + room(place)[1] + y; v_, u_ = a - s.oy + Y_, b - s.ox + X; img[v_ + 1, u_] *= 0.80; img[v_ + 1, u_ + 1] *= 0.92; img[v_, u_] = s.rgb[a, b]


if __name__ == "__main__":
    from PIL import Image
    from blushgrove_stress import ground
    if sys.argv[1] == "stage": write_stage(); sys.exit()
    if len(sys.argv) > 3: Image.fromarray(whole(dict(day=0.0, dusk=0.8, night=1.0)[sys.argv[2]]).astype(np.uint8)).resize((WIDE * 16 * (2 if len(sys.argv) < 5 else int(sys.argv[4])), HIGH * 16 * (2 if len(sys.argv) < 5 else int(sys.argv[4]))), 0).save(sys.argv[1]); sys.exit()
    out, when = sys.argv[1], sys.argv[2] if len(sys.argv) > 2 else "dusk"; H = Tavern(1, 1); W_, H_ = (H.w + 2) * 16, (H.d + 4) * 16; g = np.asarray(ground(W_, H_)).astype(F).copy(); im = scene(H, standing() + living(0.4) + people(0.4), g, LAMPS, dict(day=0.0, dusk=0.85, night=1.0)[when]); Image.fromarray(im.astype(np.uint8)).resize((W_ * 3, H_ * 3), 0).save(out)
