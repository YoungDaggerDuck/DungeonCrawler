# The tea house of the Blushgrove as it is built, third round (23 December 2026; the owner: "cozy, lively, warm interiors! Think nice tiles and blocks!"). It is laid by the tile from a map of letters, as a player would lay it: walls that are blocks (decisions 0111 and 0119: eight of top where they run across,
# sixteen where they run down, a front a tile high), and floors that are tiles. A wall's front knows what it looks on: out of doors it has a foot of round stones, plaster between posts, windows of paper; on a floor it is papered, over a wainscot of boards. Four floors: cherry boards in a
# herringbone, glazed tiles with a flower where four meet, mats of rushes, and cobbles at the door; where two meet lies a strip of dark oak.
#
#   python3 -W ignore tools/mockups/teahouse.py out.png          the house by day and by lamplight; its blocks and tiles in other houses: blushgrove_stress.py

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import DEEP, EAST, F, SOUTH, Vox, field, h, ramp, specks, together  # noqa: E402,F401
from kit import Sheet, hexc  # noqa: E402
from tearoom import BLOOM, BRASS, CEDAR, CLAY, CREAM, HONEY, INDIGO, IRON, LACQUER, LEAF, MADDER, MUSTARD, ORANGE, PALE, PAPERLIT, ROSE, STONE, STRAW, TEAL, WALNUT  # noqa: E402,F401

CHERRY = ramp("#50302e", "#724638", "#8f5c44", "#a8714f", "#bf885f", "#d3a175", "#e8c297")
PLASTER = ramp("#94807e", "#b39c90", "#cfb8a2", "#e4cfb4", "#f2e2c8", "#fbf0da", "#fffaec")
WALLPAPER = ramp("#9a6460", "#b98074", "#d29d88", "#e6b9a0", "#f2d0b6", "#f9e0cb", "#fff0e0")
RUSH = ramp("#6c7446", "#868f54", "#a0a964", "#b8bf7a", "#cdd093", "#e0e0ae", "#f0efcc")
pick = lambda r, t: np.asarray(r, F)[np.clip(np.round(t), 0, len(r) - 1).astype(int)]


# ------------------------------------------------------------------------------------------------------------ floors: each a function of the place alone, so they lie as tiles do

def herringbone(X, Y):
    """Cherry boards in a herringbone: each a tile long, four pixels broad; calm, so that what stands on it is seen."""
    L, w = 16, 4; u, v = np.floor(X / w).astype(int), np.floor(Y / w).astype(int); n = L // w; k = (u - v) % (2 * n); flat = k < n; along = np.where(flat, X - (u - k) * w, Y - (v - (2 * n - 1 - k)) * w); across = np.where(flat, Y % w, X % w); idx = np.where(flat, (u - k) * 131 + v * 17, (v - (2 * n - 1 - k)) * 71 + u * 29).astype(int); t = 3.35 + 0.9 * (specks(idx, 0 * idx, 5) - 0.5) + np.where(flat, 0.30, -0.25) + 0.35 * (specks(np.floor(along / 5).astype(int) + idx, across.astype(int), 9) - 0.5); t = np.where(across >= w - 1, 2.0, np.where(across < 1, t + 0.4, t)); t = np.where((along % L) >= L - 1, 2.0, t); return pick(CHERRY, t)


def glazed(X, Y):
    """Glazed tiles, one to a tile: cream, with a quarter of a round in each corner, so that where four meet there is a whole one, and a small star in the middle. A joint round each, a glint in its corner."""
    u, v = np.mod(X, 16), np.mod(Y, 16); a, b = np.minimum(u, 15 - u), np.minimum(v, 15 - v); d = np.hypot(a, b); i, j = np.floor(X / 16).astype(int), np.floor(Y / 16).astype(int); m = 0.45 * (specks(i, j, 4) - 0.5); c = pick(CREAM, 4.1 + m); c = np.where((d < 6.6)[..., None], pick(TEAL, 3.9 + m), c); c = np.where((d < 5.2)[..., None], pick(CREAM, 4.7 + m), c); c = np.where((d < 3.9)[..., None], pick(LACQUER, 4.1 + m), c); c = np.where((d < 1.6)[..., None], pick(MUSTARD, 4.6 + m), c)
    p, q = u - 7.5, v - 7.5; r = np.hypot(p, q); an = np.arctan2(q, p); c = np.where((r < 3.0 + 1.5 * np.cos(4 * an))[..., None], pick(LACQUER, 3.9 + m), c); c = np.where((r < 1.2)[..., None], pick(CREAM, 5), c); c = np.where(((u >= 15) | (v >= 15))[..., None], pick(CLAY, 3.0), c); c = np.where((((u < 1) | (v < 1)) & (u < 15) & (v < 15))[..., None], np.minimum(c * 1.07 + 6, 255), c); return c * 0.97


def mats(X, Y, x0=0, y0=0):
    """Mats of rushes, two tiles by one, laid across and along by turns, with hems of rose cloth."""
    U, V = X - x0, Y - y0; i, j = np.floor(U / 32).astype(int), np.floor(V / 32).astype(int); turn = (i + j) % 2 == 0; u, v = np.mod(U, 32), np.mod(V, 32); along, across = np.where(turn, u, v), np.where(turn, np.mod(v, 16), np.mod(u, 16)); n = np.where(turn, np.floor(v / 16), np.floor(u / 16)).astype(int) + 7 * i + 13 * j; t = 3.5 + 0.35 * (specks(n, n, 3) - 0.5) * 2 + np.where(turn, 0.25, -0.35) + 0.55 * (np.mod(across, 2) < 1) - 0.3 + 0.5 * (specks(np.floor(along / 6).astype(int) + 11 * n, across.astype(int), 6) - 0.5); c = pick(RUSH, t); hem = (across < 2) | (across >= 14); hp = np.where(np.mod(along, 4) < 2, 2.7, 2.1) - 0.7 * (across >= 15) + 0.4 * (across < 1); c = np.where(hem[..., None], pick(ROSE, hp), c); c = np.where(((along < 1) & ~hem)[..., None], pick(RUSH, 1.8), c); return c


def cobbles(X, Y):
    """Round stones set close at the door, each lit on its upper left."""
    sz = 8.0; j = np.floor(Y / sz); s = (j % 2) * sz / 2; i = np.floor((X + s) / sz); a, b = i.astype(int), j.astype(int); cx, cy = i * sz - s + sz / 2 + 1.4 * (specks(a, b, 3) - 0.5), j * sz + sz / 2 + 1.0 * (specks(a, b, 4) - 0.5); p, q = X + 0.5 - cx, Y + 0.5 - cy; r = np.abs(p / 4.1) ** 2.6 + np.abs(q / 3.8) ** 2.6; t = 4.0 + 1.0 * (specks(a, b, 5) - 0.5) - 0.32 * p - 0.40 * q; warm = specks(a, b, 6) > 0.55; c = np.where(warm[..., None], pick(CLAY, t + 0.6), pick(STONE, t + 0.2)); c = np.where((r > 1)[..., None], pick(STONE, 1.0 + 0.5 * (specks(X.astype(int), Y.astype(int), 8) > 0.7)), c); return c


def planks(X, Y, wood=HONEY, broad=8, long=72):
    """Broad boards out of doors, that run across, a nail at each end."""
    row = np.floor(Y / broad).astype(int); off = (row * 29) % long; k = np.floor((X + off) / long).astype(int); v, u = np.mod(Y, broad), np.mod(X + off, long); t = 3.5 + 0.8 * (specks(k, row, 4) - 0.5) + 0.6 * (specks(np.floor((X + 5 * row) / 11).astype(int), np.floor(Y / 2).astype(int), 6) - 0.5); t = np.where(v >= broad - 1, 1.6, np.where(v < 1, t + 0.8, t)); t = np.where((u < 1) & (v < broad - 1), 1.8, t); t = np.where((np.abs(u - 3) < 0.6) & (np.abs(v - broad / 2 + 0.5) < 0.6), 1.2, t); return pick(wood, t)


FLOORS = {"p": herringbone, "t": glazed, "m": mats, "s": cobbles, "D": cobbles}


# ------------------------------------------------------------------------------------------------------------ walls: blocks, each as its neighbours make it

def top_tone(gx, gy, n, e, s, w, i, j):
    """The top of a wall: whole beams of cedar with a round back, one where it runs across, two side by side where it runs down, pegged at their joints (the owner's choice, decision 0119)."""
    down = (s | n) & ~((e | w) & (((j < 8) & ~n) | ((j >= 8) & ~s))); down = down & ~((e | w) & (j < 8)); back = np.array([0.9, 0.35, 0.0, -0.1, -0.2, -0.5, -1.1, -2.2]); k = np.where(down, i % 8, j % 8).astype(int); t = back[k]; run = np.where(down, gy + 37 * (i // 8), gx + 23 * (gy // 16 % 3)).astype(int); c = run % 64; t = np.where(c == 0, -2.6, np.where(c == 1, t + 0.7, t)); t = np.where(((c == 4) | (c == 60)) & (k == 3), 1.6, np.where(((c == 4) | (c == 60)) & (k == 4), -2.0, t)); g = specks((run // 7).astype(int), np.where(down, gx, gy).astype(int) // 2, 5); return np.where((g > 0.84) & (k > 1) & (k < 6) & (c > 6) & (c < 58), t - 0.8, t)


class House:
    """
    A house from a map of letters: `#` wall, `W` a wall with a window, `p t m s` its floors, `D` a doorway, `.` out of doors. `x, y` the tile of its upper left corner. After `build` it has `floor` and `cast` pictures to lay on the ground, and `rows`, the walls row by row.
    """
    def __init__(self, x, y, plan):
        self.x, self.y, self.plan = x, y, [r.ljust(max(map(len, plan)), ".") for r in plan]; self.w, self.d = len(self.plan[0]), len(self.plan); g = lambda s: {(i, j) for j, r in enumerate(self.plan) for i, c in enumerate(r) if c in s}; self.walls, self.windows, self.floors, self.doors = g("#W"), g("W"), g("ptmsD"), g("D")
        self.lit_ = None

    def lay(self, img, room=None):
        """The floor, tile by tile, onto the ground's picture; strips of oak where one floor meets another. Marks `room` where it lies."""
        for (i, j) in sorted(self.floors):
            a, b = (self.x + i) * 16, (self.y + j) * 16; yy, xx = np.mgrid[b:b + 16, a:a + 16]; c = self.plan[j][i]; f = FLOORS[c]; q = f(xx, yy) if c != "m" else mats(xx, yy, *self.matted()); at = lambda p, r: self.plan[r][p] if 0 <= r < self.d and 0 <= p < self.w else "."
            for (di, dj, sl, fl) in ((1, 0, (slice(None), slice(13, 16)), 0), (0, 1, (slice(13, 16), slice(None)), 1)):
                o = at(i + di, j + dj)
                if o in "ptmsD" and o != c and {o, c} != {"s", "D"}: u = (yy if fl == 0 else xx)[sl]; k = (xx if fl == 0 else yy)[sl] % 16 - 13; q[sl] = pick(WALNUT, np.array([4.2, 3.4, 1.6])[k] - 1.2 * (u % 32 == 0) + 0.4 * (specks(u // 5, k, 3) - 0.5))
            img[b:b + 16, a:a + 16] = q
            if room is not None: room[b:b + 16, a:a + 16] = True
        return img

    def matted(self):
        t = [(i, j) for (i, j) in self.floors if self.plan[j][i] == "m"]; return ((self.x + min(i for i, _ in t)) * 16, (self.y + min(j for _, j in t)) * 16) if t else (0, 0)

    def build(self, lit=1.0):
        """The walls as solids, all at once, so that one shades another; then taken apart by rows, so that whoever walks there goes before one and behind the next."""
        W, D = self.w * 16 + 8, self.d * 16; v = Vox(W, D, 24, front=2); X0 = -W / 2 + 4; has = lambda i, j: (i, j) in self.walls; indoor = lambda i, j: (i, j) in self.floors and self.plan[j][i] != "D"
        for (i, j) in sorted(self.walls):
            x0, y1 = X0 + i * 16, -D + (j + 1) * 16; n, e, s, w = has(i, j - 1), has(i + 1, j), has(i, j + 1), has(i - 1, j); y0 = y1 - (16 if n else 8); q = v.window(x0 - 1, x0 + 17, y1 - 17, y1 + 2); inside = indoor(i, j + 1); win = (i, j) in self.windows; body = q.box(x0, x0 + 16, y0, y1, 0, 16)
            tt = lambda X, Y, Z, top, x0=x0, y1=y1, n=n, e=e, s=s, w=w, i=i, j=j: np.where(top, top_tone(i * 16 + np.floor(X - x0), j * 16 + np.floor(Y - y1 + 8), n, e, s, w, np.floor(X - x0).astype(int), np.floor(Y - y1 + 16 - 8 + (0 if n else 0)).astype(int) % 16 if not s else np.floor(Y - y1 + 16).astype(int)), 0)
            q.add(body, CEDAR, tone=-0.25)
            if not s:                                                             # its front
                if inside:
                    q.add(q.box(x0, x0 + 16, y1 - 1, y1, 7.4, 13), WALLPAPER, tone=1.5, tex=lambda X, Y, Z, top, x0=x0: np.where((np.abs(np.mod(X - x0, 8) - 3.5) + np.abs(Z - 10.4)) < 1.6, -1.2, 0) + np.where((np.abs(np.mod(X - x0 + 4, 8) - 3.5) < 0.6) & (np.abs(Z - 12.4) < 0.6), -0.9, 0)); q.cut(q.box(x0 + (0 if w else 2), x0 + (16 if e else 14), y1 - 0.9, y1, 8.6, 12.9)); q.add(q.box(x0, x0 + 16, y1 - 2, y1 - 0.9, 8.6, 12.9), WALLPAPER, tone=1.55, tex=lambda X, Y, Z, top, x0=x0: np.where((np.abs(np.mod(X - x0, 8) - 3.5) + np.abs(Z - 10.4)) < 1.6, -1.3, np.where((np.abs(np.mod(X - x0, 8) - 3.5) + np.abs(Z - 10.4)) < 0.6, 0.6, 0)))
                    q.add(q.box(x0, x0 + 16, y1 - 1, y1, 1.6, 7.2), HONEY, tone=0.15, tex=lambda X, Y, Z, top, x0=x0: np.where(np.mod(X - x0, 4) < 1, -1.3, np.where(np.mod(X - x0, 4) < 2, 0.5, 0))); q.add(q.box(x0, x0 + 16, y1 - 1, y1, 7.0, 8.6), HONEY, tone=1.5); q.add(q.box(x0, x0 + 16, y1 - 1, y1, 0, 1.7), WALNUT, tone=0.2)
                else:
                    q.cut(q.box(x0 + (0 if w else 3), x0 + (16 if e else 13), y1 - 1.1, y1, 4.8, 13)); q.add(q.box(x0, x0 + 16, y1 - 2.1, y1 - 1.1, 4.4, 13), PLASTER, tone=1.35, tex=lambda X, Y, Z, top, i=i, j=j: 1.7 * (field(X + 200, Z * 1.5 + 40, 4.4, 6) - 0.5) - 0.7 * (Z < 6.6))
                    for k in range(3): r = 2.4 + 0.5 * h(i * 3 + k, j, 4); q.add(q.box(x0 + 5.33 * k + 0.2, x0 + 5.33 * (k + 1) - 0.1, y1 - 3, y1 + 0.2, 0, 3.6 + 1.0 * h(i * 3 + k, j, 5), 1.4), CLAY if h(i * 3 + k, j, 7) > 0.62 else STONE, soft=0.7, tone=0.5 + 0.7 * (h(i * 3 + k, j, 6) - 0.5))
                    q.add(q.box(x0, x0 + 16, y1 - 1.2, y1, 4.4, 5.6), CEDAR, tone=0.5)
                post = (not w) | (not e) | ((i + j) % 3 == 0) & ~win
                for a, on in ((0, not w), (13, not e), (0, w and not win and i % 2 == 0)):
                    if on: q.add(q.box(x0 + a, x0 + a + 3, y1 - 2, y1, 0 if inside else 3.8, 14), CEDAR, tone=0.35, tex=lambda X, Y, Z, top, a=a, x0=x0: np.array([0.7, 0, -0.9])[np.clip(np.floor(X - x0 - a), 0, 2).astype(int)])
                if win:
                    p0, p1 = i, i
                    while (p0 - 1, j) in self.windows: p0 -= 1
                    while (p1 + 1, j) in self.windows: p1 += 1
                    l_, r_ = x0 + (0 if p0 < i else 1), x0 + (16 if p1 > i else 15); xl, xr = X0 + p0 * 16 + 2, X0 + p1 * 16 + 14; n_ = max(1, int(round((xr - xl + 1) / 5.0))); st = (xr - xl + 1) / n_; q.cut(q.box(l_, r_, y1 - 3, y1 + 0.2, 4.6, 13.6))
                    q.add(q.box(l_, r_, y1 - 3.2, y1 - 2, 4.6, 13.6), PAPERLIT, shine=1, tex=lambda X, Y, Z, top, xl=xl, xr=xr, st=st: np.where((np.mod(np.floor(X - xl), st) >= st - 1) | (np.abs(Z - 9.5) < 0.6), -3.2, 1.7 - 1.5 * np.abs((X - (xl + xr) / 2) / (xr - xl)) ** 1.5 - 0.10 * np.abs(Z - 8.5)))
                    q.add((q.box(l_, r_, y1 - 2, y1, 4.2, 13.8) & ~q.box(l_ + (0 if p0 < i else 1.2), r_ - (0 if p1 > i else 1.2), y1 - 3, y1 + 1, 5.4, 12.8)), CEDAR, tone=0.7)
            top = q.box(x0, x0 + 16, y0, y1, 13.2, 16); q.add(top, CEDAR, tone=0.25, tex=tt)
        s = v.sheet(places=True); ox, oy = s.ox, s.oy; self.rows = []; self.cast = s.cast; base = (self.x * 16 - 4 + W // 2 - ox, (self.y + self.d) * 16 - oy); self.base = base
        for j in range(self.d):
            m = s.on & (s.place > -D + j * 16) & (s.place <= -D + (j + 1) * 16 + 1.5) if j == self.d - 1 else s.on & (s.place > -D + j * 16) & (s.place <= -D + (j + 1) * 16)
            if not m.any(): continue
            ys, xs = np.nonzero(m); y0, y1, x0, x1 = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1; mid = (self.x + self.w // 2) * 16; o = Sheet(x1 - x0, y1 - y0, mid - base[0] - x0, -base[1] - y0); o.on[:], o.rgb[:] = m[y0:y1, x0:x1], s.rgb[y0:y1, x0:x1]; g = None
            gi = None
            if s.glow is not None and (s.glow.on & m).any():
                g = Sheet(x1 - x0, y1 - y0, o.ox, o.oy); g.on[:] = (s.glow.on & m)[y0:y1, x0:x1]; g.rgb[:] = o.rgb; dull = pick(PLASTER, 2.6 + 0 * o.rgb[..., 0]) * np.array([0.92, 0.86, 0.88]); l = (o.rgb @ np.array([0.3, 0.6, 0.1]))[..., None] / 235.0; o.rgb[g.on] = (dull * (0.62 + 0.42 * l))[g.on]
                inner = np.zeros(m.shape, bool)
                for (i, jj) in self.windows:
                    if jj == j and (i, j + 1) in self.floors: inner[:, i * 16 + 4 - W // 2 + ox:i * 16 + 20 - W // 2 + ox] = True
                inner = (inner & s.glow.on & m)[y0:y1, x0:x1]; gi = Sheet(x1 - x0, y1 - y0, o.ox, o.oy); gi.on[:], gi.rgb[:] = inner, g.rgb; g.on[:] &= ~inner; gi, g = (gi if inner.any() else None), (g if g.on.any() else None)
            o.wall = True
            for q_ in (g, gi):
                if q_ is not None: q_.wall = True
            self.rows.append((o, mid, (self.y + j + 1) * 16, g, gi))
        return self

    def shade(self, shape):
        """Where the walls' shadow falls, on a picture of `shape`."""
        m = np.zeros(shape, bool); c = self.cast; x, y = self.base; a0, b0 = max(0, -y), max(0, -x); a1, b1 = min(c.shape[0], shape[0] - y), min(c.shape[1], shape[1] - x); m[y + a0:y + a1, x + b0:x + b1] = c[a0:a1, b0:b1]; return m


# ------------------------------------------------------------------------------------------------------------ who lives there

def rows_on(s, rows, pal, x, y):
    """Rows of letters laid over a sheet, their upper left at (x, y) from its foot."""
    for j, r in enumerate(rows):
        for i, c in enumerate(r):
            if c == ".": continue
            a, b = s.oy + y + j, s.ox + x + i
            if 0 <= a < s.on.shape[0] and 0 <= b < s.on.shape[1]: s.on[a, b] = True; s.rgb[a, b] = pal[c] if not isinstance(pal[c], str) else hexc(pal[c])
    return s


OLD = dict(h="#ffe2bc", s="#f5c496", S="#dea075", d="#a35a48", b="#f0a083", w="#fffdf6", W="#e8ded6", v="#cdc0bd", V="#a39597", e="#3a2630", n="#e9a67c", m="#b8705c")
HEAD = [  # the old man's head, seen a little from above: a bald crown with a shine on it, white tufts over his ears, great brows, eyes shut in a smile, a broad nose, and a beard to his chest
    "......ssss......",
    "....sshhsssS....",
    "...shhhhhsssS...",
    "..sshhhhsssssS..",
    "..shhhhssssssS..",
    ".wsshhssssssSSv.",
    "wwsssssssssssSvV",
    "wWswwwwsswwwwSvV",
    "vWsWddsnnsddWSVV",
    ".vbbssnnnnssbbV.",
    ".vwwwwwnnwwwwwV.",
    "..wwwwwwwwwwwV..",
    "..wwWwwmmwwWwV..",
    "...wwwwwwwwwV...",
    "....wwWwwWwV....",
    ".....wwwwwV.....",
    "......wwwV......",
]
MOSSY = ramp("#2a4434", "#395c3e", "#4d7449", "#688f57", "#8cab69", "#b7ca8a", "#e3ebbb")                    # his robe
SKIN = ramp("#a35a48", "#c67e5e", "#dea075", "#f0b98a", "#f9cfa2", "#ffe2bc", "#fff0d8")


def old_man(look="stand", t=0.0):
    """
    The old man who keeps the tea: bald and bearded, a little bent, in a robe of moss green with broad sleeves and a sash the colour of mustard, sandals of straw. `stand`, his hands folded; `cane`, leaning on his stick; `pour`, a pot in one hand and a cup in the other; `sit`, a
    blanket over his knees and a cup in his hands. He breathes, and now and then he opens his eyes.
    """
    from tearoom import cup, teapot
    b = 0.5 + 0.5 * np.sin(t * 1.7); v = Vox(44, 24, 36, front=8); G = MOSSY; seat = look == "sit"; mat = look == "mat"; y, z = (-11.0, 8.6) if seat else (-6.0, -2.4) if mat else (-4.6, 0.0)
    if mat: v.add(v.ball(0, -5.0, 0.8, 11.0, 8.2, 5.4, 2.5) & (v.Z > 0), G, soft=1.4, tone=-0.1, tex=lambda X, Y, Z, top: 0.6 * np.sin(X * 0.9))
    if not seat and not mat:
        for x in (-3.0, 3.0): v.add(v.ball(x, -0.6, 1.0, 2.5, 2.4, 1.5), STRAW, soft=0.6)
    v.add(v.turned(0, y, [(z + 0.6, 6.6), (z + 2.6, 7.3), (z + 6.4, 6.9), (z + 9.2 + 0.4 * b, 5.8), (z + 10.6 + 0.4 * b, 3.4)]), G, soft=1.3, tex=lambda X, Y, Z, top: np.where((np.abs(X - 1.2 - (Z - z) * 0.12) < 0.6) & (Z < z + 5), -1.3, 0) + np.where(Z < z + 1.6, -0.9, 0)); v.add(v.turned(0, y, [(z + 4.6, 7.4), (z + 6.6, 7.3)]), MUSTARD, soft=0.8, tone=0.1)
    if seat: v.add(v.box(-8.4, 8.4, -12, -1.0, 7.4, 13.4, 3.0), LACQUER, soft=1.4, tone=0.1, tex=lambda X, Y, Z, top: np.where(np.mod(X + 61, 6) < 1.4, 1.5, 0) + np.where(np.mod(np.where(top, Y, Y - Z) + 60, 6) < 1.4, 1.1, 0)); v.add(v.box(-8.0, 8.0, -2.4, 0.2, 1.4, 9, 1.8), LACQUER, soft=1.0, tone=-0.5, tex=lambda X, Y, Z, top: np.where(np.mod(X + 61, 6) < 1.4, 1.3, 0)); [v.add(v.ball(x, 0.6, 1.4, 2.4, 2.2, 1.6), STRAW, soft=0.6) for x in (-3, 3)]
    Zs = z + 8.6 + 0.4 * b
    def arm(sd, hx, hy, hz): v.add(v.tube([(sd * 5.0, y, Zs, 2.2), (sd * 6.9, y + 2.4, Zs - 2.6, 2.6), (hx, hy, hz, 2.5)]), G, soft=1.0, tone=0.45); v.add(v.ball(hx - sd * 1.9, hy + 0.9, hz - 0.2, 1.45), SKIN, soft=0.8, tone=0.3)
    if look == "stand": arm(-1, -3.7, y + 5.6, Zs - 4.6); arm(1, 3.7, y + 5.6, Zs - 4.6)
    elif look == "cane": arm(-1, -3.7, y + 5.6, Zs - 4.6); arm(1, 7.4, y + 5.0, Zs - 3.4); v.add(v.tube([(6.6, y + 7.4, 0.4), (6.4, y + 6.4, 9.6), (5.4, y + 6.0, 10.8), (4.4, y + 6.2, 10)], 0.95), WALNUT, tone=1.0, soft=0.5)
    elif look == "pour": arm(-1, -4.4, y + 6.0, Zs - 4.8); arm(1, 9.4, y + 4.6, Zs - 0.4); cup(v, -1.6, y + 8.6, Zs - 5.4, CREAM); teapot(v, 9.0, y + 7.6, Zs - 0.8, LACQUER, 0.74, side=-1)
    else: arm(-1, -3.6, y + (7.0 if seat else 6.0), Zs - 2.4); arm(1, 3.6, y + (7.0 if seat else 6.0), Zs - 2.4); cup(v, 0, y + (9.6 if seat else 8.4), Zs - 3.0, TEAL)
    s = v.sheet(); hy = int(round(y - z - 17.6 - 0.4 * b)); up = max(0, -(hy + s.oy)) + 2; o = Sheet(s.on.shape[1], s.on.shape[0] + up, s.ox, s.oy + up); o.on[up:], o.rgb[up:] = s.on, s.rgb; o.cast = np.concatenate([np.zeros((up, s.cast.shape[1]), bool), s.cast]); o.glow = None; rows = list(HEAD)
    if 0.42 < (t * 0.11) % 1 < 0.72: rows[8] = "vWsWsesnnsesWSVV"; rows[9] = ".vbbsennnnesbbV."
    if look == "pour": keep, kr = o.on.copy(), o.rgb.copy()
    rows_on(o, rows, OLD, -8, hy)
    if look == "pour": q = np.zeros_like(o.on); q[:, o.ox + 6:] = True; q &= keep & (np.arange(o.on.shape[0])[:, None] > o.oy + hy + 7); o.rgb[q] = kr[q]                              # the pot is before his beard
    return o


HAZEL = ["........hh", "..kk...hhr", ".kppGkkhhr", ".kpkGkkkww", "..kGGkkkww", ".gGwwkkkww", ".GGwwsssww", ".GwwsleswW", ".GGwwsssww", "..GppwwwwW", "..GGwwwWnn", "...GGwwwnn", "....GWwwwk", ".....WWWkw", "......WWWW"]
BADGER = dict(k="#463d50", K="#352e3c", G="#a89ea9", g="#847b8b", w="#fdf3e4", W="#e6d6c8", p="#eb9da8", s="#e2b352", l="#cfe0ee", e="#2e2434", n="#3a2e3e", r="#da7e90", h="#c9c1c6")


def hazel(t=0.0):
    """Hazel, the badger, the old man's oldest friend: on her cushion by the fire with a cup, a shawl of rose about her, a skirt spread round her."""
    from tearoom import cup
    b = 0.5 + 0.5 * np.sin(t * 2.0 + 1); v = Vox(36, 20, 22, front=5); v.add(v.ball(0, -5, 1.6, 10.6, 8, 5.4, 2.4) & (v.Z > 0), INDIGO, soft=1.5, tex=lambda x, y, z, top: 1.3 * ((np.mod(x + 60, 5) < 1) & (np.mod(np.where(top, y, y - z) + 60, 5) < 1)) + 0.6 * np.sin(x * 0.9)); v.add(v.turned(0, -6, [(3, 8.0), (7, 7.6), (11 + 0.4 * b, 6.2), (12.6 + 0.4 * b, 3.6)]), ROSE, soft=1.4, tone=0.1, tex=lambda x, y, z, top: 0.9 * (np.mod(x + z + 60, 4) < 1) - 0.4 * (np.mod(x - z + 60, 4) < 1)); f = ramp("#352e3c", "#4a4254", "#685f70", "#857c8c", "#a49ba6", "#c4bcc2", "#e4dedc")
    for s in (-1, 1): v.add(v.tube([(s * 5.2, -5, 9.4, 2.4), (s * 6.8, -2, 6.6, 2.6), (s * 2.6, 1.6, 6.6, 2.2)]), ROSE, soft=1.1, tone=0.4); v.add(v.ball(s * 1.8, 2.6, 6.8, 1.6), f, soft=0.8, tone=0.3)
    cup(v, 0, 3.4, 6.8, TEAL); s = v.sheet(); o = Sheet(s.on.shape[1], s.on.shape[0] + 14, s.ox, s.oy + 14); o.on[14:], o.rgb[14:] = s.on, s.rgb; o.cast = np.concatenate([np.zeros((14, s.cast.shape[1]), bool), s.cast]); o.glow = None; blink = (t * 0.31) % 1 < 0.035; rows = [r + r[::-1] for r in ([q.replace("e", "l") for q in HAZEL] if blink else HAZEL)]; rows_on(o, rows, BADGER, -10, -int(round(23 + 0.4 * b))); return o


# ------------------------------------------------------------------------------------------------------------ the tea house of the Blushgrove

PLAN = [
    "###########WW###.....",
    "#ttttt#pppppppp#.....",
    "#ttttt#pppppppp##WW##",
    "#tttttppppppppp#mmmm#",
    "#tttttppppppppp#mmmm#",
    "##WWW##ppppppppppmmm#",
    "......#ppppppppppmmm#",
    "......#pppppppp#mmmm#",
    "......#pppppppp##WW##",
    "......#pppppppp#.....",
    "......#pppssppp#.....",
    "......#WW#DD#WW#.....",
]


def scene(H, things, img, t=0.0, day=1.0, lamps=(), dusk=0.0, times=4, box=None):
    """A house on a piece of ground, lit: for looking at, away from the grove. `things`: (sheet, x, y[, line]) from the house's upper left corner, in pixels."""
    h_, w_ = img.shape[:2]; room = np.zeros((h_, w_), bool); H.lay(img, room); laid(img, H) if H.plan == [r.ljust(21, ".") for r in PLAN] else None; H.build(); x0, y0 = H.x * 16, H.y * 16; sh = H.shade((h_, w_)); yy, xx = np.mgrid[0:h_, 0:w_]; items = [(line + 0.1 * n, q, mx, 0, None if n == 0 else q) for s, mx, line, g, gi in H.rows for n, q in ((0, s), (1, g if dusk > 0.4 or gi is None else g), (2, gi if dusk < 0.6 else None)) if q is not None]
    for q in things:
        s, x, y = q[:3]; X, Y = x0 + x, y0 + y; items.append(((y0 + q[3]) if len(q) > 3 else Y, s, X, Y, getattr(s, "glow", None))); c = getattr(s, "cast", None)
        if c is not None: p = np.argwhere(c) + [Y - s.oy, X - s.ox]; p = p[(p[:, 0] >= 0) & (p[:, 0] < h_) & (p[:, 1] >= 0) & (p[:, 1] < w_)]; sh[p[:, 0], p[:, 1]] = True
    img[sh & room] *= np.array([0.66, 0.58, 0.68]); img[sh & ~room] *= np.array([0.58, 0.62, 0.68]); light = np.ones((h_, w_, 3), F) * (np.array([1.0, 0.97, 0.92]) * (1 - dusk) + np.array([0.36, 0.34, 0.56]) * dusk); light[room] = np.array([0.82, 0.76, 0.72]) * (1 - dusk) + np.array([0.30, 0.25, 0.36]) * dusk
    wall = np.zeros((H.d + 2, H.w + 2), bool)
    for (i, j) in H.walls: wall[j, i] = True
    for (x, y, r, c, a) in lamps:
        X, Y = x0 + x, y0 + y; d = np.hypot(xx - X, (yy - Y)); f = np.clip(1 - d / (r * 16), 0, 1) ** 1.4; block_ = np.zeros((h_, w_), F)
        for k in np.linspace(0.04, 0.96, 26): i, j = np.floor((xx + (X - xx) * k) / 16 - H.x).astype(int), np.floor((yy + (Y - yy) * k) / 16 - H.y).astype(int); ok = (i >= 0) & (j >= 0) & (i < H.w) & (j < H.d); q = np.zeros((h_, w_), bool); q[ok] = wall[j[ok], i[ok]]; block_ += q
        light += (f * np.clip(1 - block_ * 0.4, 0, 1))[..., None] * np.asarray(c, F) * a
    light += (sunbeams(H, (h_, w_)) * (1 - dusk))[..., None] * np.array([0.66, 0.52, 0.28]); light = np.minimum(light, 1.0 + 0.16 * (1 - np.exp(-np.maximum(0, light - 1) / 0.4))); out = img * light
    for (line, s, X, Y, g) in sorted(items, key=lambda q: q[0]):
        for u, k in ((s, 0), (g, 1)):
            if u is None: continue
            a, b = np.nonzero(u.on); v_, w2 = a - u.oy + int(Y), b - u.ox + int(X); ok = (v_ >= 0) & (v_ < h_) & (w2 >= 0) & (w2 < w_); a, b, v_, w2 = a[ok], b[ok], v_[ok], w2[ok]; fy, fx = int(np.clip(line - 4, 0, h_ - 1)), int(np.clip(X, 0, w_ - 1))
            if Y == 0: fyy = np.full(len(w2), int(np.clip(line + 6, 0, h_ - 1))); l = light[fyy, w2]; l = np.maximum(l, light[np.clip(v_ + 10, 0, h_ - 1), w2]) if True else l
            else: l = light[fy, fx]
            out[v_, w2] = u.rgb[a, b] * (np.maximum(l, 0.75 + 0.3 * dusk) if k else l)
    return np.clip(out, 0, 255)


CREST = ["..#..#...", "...#..#..", "..#..#...", ".........", "######...", "#######o#", "######..#", "#######o#", ".####...."]                                          # a cup that steams: what a tea house hangs in its door


def door_cloth(part=0.0):
    """The cloth in the door, on its rod: three strips of rose, the house's blossom on the middle one, two threads of white along the hem; `part` how far they are pushed aside."""
    v = Vox(38, 8, 20, front=3); v.add(v.tube([(-16.4, -2, 15), (16.4, -2, 15)], 1.1), HONEY, tone=0.6, soft=0.5); C_ = np.array([[{".": 0, "#": 1, "o": 2}[c] for c in r] for r in CREST])
    for k, x in enumerate((-10.6, 0, 10.6)):
        sh = part * (-3.6, 0, 3.6)[k]; up = part * 5.0 * (k == 1); c = x + sh * np.clip((15 - v.Z) / 11, 0, 1); w = 5.2 - 1.2 * part * (k == 1); m = (np.abs(v.X - c) < w) & (np.abs(v.Y + 1.6 - 0.5 * np.sin(v.X * 0.9)) < 0.9) & (v.Z < 15) & (v.Z > 2.4 + up + 0.4 * np.sin(v.X * 0.8))
        def f(X, Y, Z, top, x=x, up=up, k=k):
            t = 0.5 * np.sin(X * 0.95 + 0.4) + np.where(np.abs(Z - 4.5 - up) < 0.5, 2.0, 0)
            if k == 1: i, j = np.floor(X - x + 4.5).astype(int), np.floor(14.0 - Z).astype(int); ok = (i >= 0) & (i < 9) & (j >= 0) & (j < 9); q = np.zeros(X.shape, int); q[ok] = C_[j[ok], i[ok]]; t = np.where(q >= 1, 2.9, t)
            return t
        v.add(m, ROSE, tone=0.3, tex=f)
    return v.sheet()


def flower_box(w=28, seed=0):
    """A box of flowers under a window: earth, leaves, and small round blooms that hang over its edge."""
    v = Vox(w + 8, 8, 16, front=3); a = w / 2; v.add(v.box(-a, a, -4, 0, 0, 5), HONEY, tone=-0.1, tex=lambda X, Y, Z, top: np.where(~top & (np.abs(Z - 2.4) < 0.5), -1.2, 0)); v.add(v.box(-a + 1, a - 1, -3.4, -0.6, 4, 5.4), WALNUT, tone=-0.6)
    for k in range(int(w / 2.2)):
        x = -a + 2 + (w - 4) * h(k, 1, seed); y = -3 + 2.6 * h(k, 2, seed); z = 5 + 3.4 * h(k, 3, seed); v.add(v.ball(x, y, z, 2.0, 1.7, 1.7), LEAF, soft=0.8, tone=0.5 * h(k, 4, seed))
    for k in range(int(w / 2.6)):
        x = -a + 2 + (w - 4) * h(k, 5, seed); y = -2.4 + 2.8 * h(k, 6, seed); z = 6.0 + 3.6 * h(k, 7, seed) - 1.6 * (y > -0.6); v.add(v.ball(x, y, z, 1.5, 1.3, 1.3), (BLOOM, CREAM, BLOOM, MUSTARD)[k % 4], soft=0.6, tone=0.7)
    return v.sheet()


def standing():
    """What stands still in it, from the upper left corner of the map, by the foot of each, in pixels: (sheet, x, y[, line])."""
    import tearoom as T
    return [(T.kitchen(42), 74, 31), (T.barrel(), 24, 72), (T.sack(0), 45, 81), (T.basket("orange"), 84, 80),                                                              # the kitchen
            (T.shelf(56), 142, 25), (T.pot_plant(0), 122, 41), (T.drawers(), 221, 29), (T.counter(66), 164, 71),                                                             # where the tea is made
            (T.cushion(1), 139, 140), (T.cushion(2), 176, 155), (T.rocker(), 130, 104), (T.basket("wool"), 121, 124),                                                        # round the fire
            (T.tall_vase(), 124, 172), (T.shoes(0), 150, 167), (T.shoes(1), 202, 167), (T.firewood(2), 224, 171),                                                            # at the door
            (T.bookcase(30), 273, 57), (T.bed(), 301, 109), (T.lamp(), 279, 126), (T.chest(), 303, 126),                                                                     # where he sleeps
            (flower_box(26, 1), 128, 197), (flower_box(26, 2), 224, 197), (flower_box(40, 3), 56, 100), (flower_box(28, 4), 288, 148)]                                       # under the windows, outside


def living(t=0.0, keeper="stand", part=0.0, guest=True):
    """What moves in it: two fires, the cloth in the door, the old man at his counter or, of an evening, in his chair; Hazel by the hearth."""
    import tearoom as T
    out = [(T.stove(t), 35, 37), (T.hearth(t), 176, 138), (door_cloth(part), 176, 190, 191)]
    if keeper == "sit": out.append((old_man("sit", t), 130, 103, 105))
    elif keeper: out.append((old_man(keeper, t), 160, 45))
    if guest: out.append((hazel(t), 219, 130))
    return out


def furnished(t=0.0, keeper="stand", part=0.0): return [q for q in standing()] + living(t, keeper, part)


RUGS = (("carpet", 112, 84, 176, 160), ("braided", 44, 32, 280, 108))                                            # (which, how wide, how deep, its middle, its near edge): they lie on the floor


def laid(img, H):
    """The rugs, on the floor's picture; and in the windows' way the day, that falls through them onto the boards."""
    import tearoom as T
    for k, w, d, x, y in RUGS:
        s = getattr(T, k)(w, d); a, b = np.nonzero(s.on); v_, u_ = a - s.oy + H.y * 16 + y, b - s.ox + H.x * 16 + x; sh = (slice(H.y * 16 + y - d + 2, H.y * 16 + y + 2), slice(H.x * 16 + x - w // 2 + 1, H.x * 16 + x + w // 2 + 2)); img[sh] *= 0.80; img[v_, u_] = s.rgb[a, b]
    return img


def sunbeams(H, shape):
    """Where the sun falls through the windows of the walls to the north: a patch of light on the floor for each, slanting with the light, the bars of the window in it."""
    m = np.zeros(shape, F)
    for (i, j) in H.windows:
        if (i, j + 1) not in H.floors: continue
        X0, Y0 = (H.x + i) * 16, (H.y + j + 1) * 16; yy, xx = np.mgrid[Y0 + 8:Y0 + 40, X0 - 8:X0 + 56]; v_ = (yy - Y0 - 12) / 24.0; u = xx - X0 - 8 - (yy - Y0 - 8) * 0.55; ok = (v_ > 0) & (v_ < 1) & (u > 0.5) & (u < 15.5); bar = (np.abs(np.mod(u, 5.33) - 0.4) < 0.7) | (np.abs(v_ - 0.5) < 0.035); m[yy[ok & ~bar], xx[ok & ~bar]] = 1.0
    on = np.zeros(shape, bool)
    for (i, j) in H.floors: on[(H.y + j) * 16:(H.y + j + 1) * 16, (H.x + i) * 16:(H.x + i + 1) * 16] = True
    return m * on


def sheet(path, times=5):
    from PIL import Image
    from wonderkit import LOOKS, REPO, figure
    g = np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", "forest", "ground.png")).convert("RGB")).astype(F)[60:290, 60:424].copy(); H = House(1, 1, PLAN); f = figure(LOOKS[1], "front", None, None); th = furnished(1.0) + [(f, 176, 176)]; warm = (1.16, 0.70, 0.40); L = [(176, 122, 8.5, warm, 1.0), (35, 44, 4.6, warm, 0.8), (276, 80, 5.4, (1.15, 0.78, 0.48), 0.85), (196, 62, 4.0, (1.1, 0.75, 0.46), 0.5), (176, 200, 4.0, warm, 0.5)]
    a = scene(H, th, g.copy(), day=1.0, lamps=[(x, y, r, c, k * 0.35) for x, y, r, c, k in L]); b = scene(House(1, 1, PLAN), th, g.copy(), dusk=1.0, lamps=L); im = np.vstack([a, b]); Image.fromarray(im.astype(np.uint8)).resize((im.shape[1] * times, im.shape[0] * times), 0).save(path)


if __name__ == "__main__": sheet(sys.argv[1])
