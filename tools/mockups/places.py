# What the ruins and the temple are built of (22 December 2026): the broken walls, and the small things: ivy, banners, a camp, the torn map. What
# stands (pillars, arches, wells, statues, floors) is in stonework.py, and the caves they stand in are set by stagecraft.py. Every pixel is ours.
#
# A broken wall is a field of heights: each block of it is there or has fallen, so an edge breaks along its joints and never through a stone. It is
# drawn as the game draws a wall (decision 0021): sixteen of face, its top eight up the screen, and what is lower in proportion.

import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
sys.path.insert(0, HERE)
from kit import Sheet, Scene, TILE, h, hexc, ramp, image, words, torch  # noqa: E402,F401

OLD = ramp("#242032", "#3a394c", "#555866", "#737a84", "#949a9b", "#b6b9ae", "#dadac6")        # castle stone, long weathered
JADE = ramp("#16262e", "#26433f", "#3c6156", "#56806a", "#7aa283", "#a5c39b", "#d6e3ba")       # the temple's, green with age
MOSS = ramp("#27431f", "#3e6a28", "#5d9130", "#86b93e", "#b6da5e")
OAK = ramp("#2a1620", "#4b2a28", "#734429", "#9a6330", "#c0853f", "#dcaa5c", "#f4d592")
BRONZE = ramp("#2e1d22", "#5b3a2a", "#8f6231", "#c5923f", "#ecc562", "#fdeea8")
IRON = ramp("#1b1a2a", "#2f3347", "#4b5470", "#77839c", "#b3bfcc")
CLAY = ramp("#4a221f", "#7c3b2c", "#a9573a", "#cd7a4e", "#e6a273", "#f7cfa2")
CLOTH = ramp("#4c1a2c", "#7c2537", "#ab3742", "#d1564c", "#eb8764")
PAPER = ramp("#7d5a38", "#b48a56", "#d9b97f", "#efdaa6", "#fbf0cf")
GOLD = ramp("#7a4a1e", "#b97a26", "#e8b23c", "#ffdf72", "#fffbd6")
FIRE = dict(zip("roOyYW", ramp("#a3261c", "#e0481c", "#f47a22", "#ffb02e", "#ffd95a", "#fff6c8")))
TEAL = dict(zip("roOyYW", ramp("#14566a", "#1b8290", "#2db3a8", "#5fdcbc", "#a9f6d4", "#f0fff6")))


def noise(x, y, size, seed=0):
    """A smooth field from 0 to 1, lumps about `size` across."""
    X, Y = x / size, y / size
    i, j = int(np.floor(X)), int(np.floor(Y))
    a, b = X - i, Y - j
    a, b = a * a * (3 - 2 * a), b * b * (3 - 2 * b)
    n = [h(i + p, j + q, seed, 77) for q in (0, 1) for p in (0, 1)]
    return (n[0] * (1 - a) + n[1] * a) * (1 - b) + (n[2] * (1 - a) + n[3] * a) * b


# ------------------------------------------------------------------------------------------------------------ walls

COURSES = [(0, 5, [11, 9, 12, 10], 3), (5, 11, [10, 12, 9, 11], 9), (11, 16, [12, 10, 11, 9], 5)]     # from the foot up: rows, widths, start


def block_at(u, course):
    """The block of a course at u along the wall: its number, how far along it, its width."""
    _, _, widths, start = COURSES[course]
    span = sum(widths)
    v = u + start
    k, r = v // span, v % span
    for i, w in enumerate(widths):
        if r < w: return k * len(widths) + i, r, w
        r -= w


class Ruin:
    """
    Broken walls. `heights` is how high each tile still stands, up to 16. Between two tiles of different heights, and where a wall ends, it is
    broken off in steps; `whole` names tiles whose ends were built so (a doorway's jambs).
    """

    def __init__(self, heights, stone=OLD, moss=0.35, seed=1, whole=()):
        self.t, self.stone, self.moss, self.seed, self.whole = dict(heights), stone, moss, seed, set(whole)
        self.z = {}
        for (tx, ty) in self.t:
            for y in range(TILE):
                for x in range(TILE): self.z[tx * TILE + x, ty * TILE + y] = self._height(tx, ty, x, y)
        # No sliver: what stands higher than both its sides for three pixels or fewer comes down to them.
        for _ in range(3):
            for (gx, gy), z in list(self.z.items()):
                for dx, dy in ((1, 0), (0, 1)):
                    low = [next((k for k in range(1, 5) if self.z.get((gx + q * k * dx, gy + q * k * dy), 0) < z), 9) for q in (-1, 1)]
                    if low[0] + low[1] <= 5:
                        self.z[gx, gy] = max(self.z.get((gx + q * low[(q + 1) // 2] * dx, gy + q * low[(q + 1) // 2] * dy), 0) for q in (-1, 1))

    def across(self, tx, ty):
        return (tx - 1, ty) in self.t or (tx + 1, ty) in self.t or not ((tx, ty - 1) in self.t or (tx, ty + 1) in self.t)

    def _allowed(self, tx, ty, x, y):
        """How high the wall may stand here, before its blocks are asked."""
        z = self.t[tx, ty]
        out = z
        for (dx, dy, d) in ((-1, 0, x), (1, 0, 15 - x), (0, -1, y), (0, 1, 15 - y)):
            runs = self.across(tx, ty) if dx else ((tx, ty - 1) in self.t or (tx, ty + 1) in self.t)
            if not runs: continue
            n = self.t.get((tx + dx, ty + dy))
            if n is None:
                if (tx, ty) in self.whole or (dx and not self.across(tx, ty)) or (dy and self.across(tx, ty)): continue
                if dx and ((tx, ty - 1) in self.t or (tx, ty + 1) in self.t): continue       # a corner is no end
                n = -6
            if n < z: out = min(out, (z + n) / 2 + (z - n) / 2 * min(1, d / 9))
        return out

    def _height(self, tx, ty, x, y):
        along = self.across(tx, ty)
        u, v = (tx * TILE + x, y) if along else (ty * TILE + y, x)
        z = 0
        for c, (lo, hi, _, _) in enumerate(COURSES):
            k, i, w = block_at(u, c)
            m = u - i + w // 2                                  # the middle of the block, in whichever tile that is
            at = (m // TILE, ty) if along else (tx, m // TILE)
            if at not in self.t or self.across(*at) != along: at, m = (tx, ty), max(tx * TILE, min(tx * TILE + 15, m)) if along else max(ty * TILE, min(ty * TILE + 15, m))
            a = self._allowed(*at, m % TILE if along else 4 if v < 8 else 12, (4 if v < 8 else 12) if along else m % TILE)
            j = (h(k * 2 + (v >= 8), c, self.seed, ty if along else tx + 50) - 0.5) * 7
            if a >= 16 or a + j >= hi - 0.5: z = hi
            else: break
        return z

    def _face(self, u, up, foot_moss):
        """A tone of a face at u along it, `up` rows from the ground."""
        c = 0 if up < 5 else 1 if up < 11 else 2
        lo, hi, _, _ = COURSES[c]
        k, i, w = block_at(u, c)
        r = hi - 1 - up                                       # rows from the block's own top
        n = h(k, c, self.seed, 4)
        t = 3 + (1 if n > 0.80 else -1 if n < 0.24 else 0)
        if i == w - 1 or r == hi - lo - 1: return 1
        if r == 0: t += 1
        elif i == w - 2 or r == hi - lo - 2: t -= 1
        elif i == 0: t += 1
        m = h(k, c, self.seed, 9)
        if m < 0.22:                                          # a crack down through it
            at = 3 + int(h(k, c, self.seed, 10) * (w - 6)) + (1 if r > 2 else 0)
            if i == at and r > 0: return 1
            if i == at + 1 and r > 0: t += 1
        return max(1, min(5, t))

    def _mossy(self, gx, gy): return noise(gx, gy, 7, self.seed + 5) * 0.75 + noise(gx, gy, 3, self.seed + 6) * 0.25 > 1 - self.moss * 0.95

    def _top(self, gx, gy, z):
        """A tone of the top of what still stands: dressed stone where it is whole, the broken heart of the wall where it is not."""
        Z = lambda x, y: self.z.get((x, y), 0)
        n, s, w, e = Z(gx, gy - 1) < z, Z(gx, gy + 1) < z, Z(gx - 1, gy) < z, Z(gx + 1, gy) < z
        if self._mossy(gx, gy):
            m = 3 if h(gx, gy, 3) > 0.72 else 2
            if n or w: m = 4
            elif e or s: m = 1
            elif not self._mossy(gx, gy + 1) or not self._mossy(gx + 1, gy): m = 1
            return MOSS[m]
        t = self.stone
        if s: return t[6]
        if n or w: return t[6 if z == 16 else 5]
        if e: return t[3]
        tx, ty = gx // TILE, gy // TILE
        along = self.across(tx, ty)
        u = gx if along else gy
        if z == 16:                                               # the castle wall's own coping: a stone every ten pixels along each edge, round a sunk fill
            far = lambda dx, dy: next((k for k in range(0, 5) if Z(gx + dx * (k + 1), gy + dy * (k + 1)) < 16), 9)
            dn, dw, de = far(0, -1), far(-1, 0), far(1, 0)
            faced = self.t.get((tx, ty + 1), 0) < 16
            ds = 7 - gy % TILE if faced and gy % TILE < 8 else far(0, 1)
            if faced and gy % TILE >= 8: ds = 9
            d = min(dn, ds, dw, de)
            if d == 0 and ds == 0: return t[6]
            if d < 4:
                run = (gx if d in (dn, ds) else gy) + (0 if d == dn else 5 if d == ds else 3 if d == dw else 8)
                if run % 10 == 0: return t[2]
                return t[4 if d == 3 else 5 - (1 if h(run // 10, d in (dn, ds), 8, self.seed) < 0.35 else 0)]
            if min(dn, dw) == 4: return t[2]
            col, down = gx // 8, gy + (gx // 8 % 2) * 4
            return t[(3 if h(col, down // 8, 7) > 0.3 else 2) - (1 if gx % 8 == 0 or down % 8 == 0 else 0)]
        row = gy // 4
        i, q = (gx + row % 2 * 3) % 6, gy % 4
        a = h((gx + row % 2 * 3) // 6, row, self.seed, 12)
        if i == 5 or q == 3: return t[2]
        return t[4 if a > 0.55 else 3]

    def add(self, sc):
        for (tx, ty) in self.t:
            s = Sheet(48, 64, 16, 24)
            X, Y = tx * TILE, ty * TILE
            for x in range(TILE):
                for y in range(TILE):
                    gx, gy = X + x, Y + y
                    z = self.z[gx, gy]
                    if z == 0: continue
                    s.put(x, y - z // 2, self._top(gx, gy, z))
                    low = self.z.get((gx, gy + 1), 0)
                    if low >= z: continue
                    foot = y + 1 - (low + 1) // 2
                    for row in range(y + 1 - z, foot):
                        up = y - row
                        c = self.stone[self._face(gx, up, 0)]
                        # moss: up from the foot, and over the broken edge
                        r = noise(gx, 40, 6, self.seed + 8)
                        if up < (r * 9 - 3.5) * self.moss * 2.2 and low == 0: c = MOSS[1 if up < 1 else 2 if h(gx, up, 5) < 0.7 else 3]
                        if row - (y + 1 - z) < (noise(gx, 9, 5, self.seed + 3) * 8 - 4.4) * self.moss * 2: c = MOSS[2 if h(gx, row, 6) < 0.6 else 1]
                        if row == y and low == 0: c = c * 0.72
                        s.put(x, row, c)
            zs = [self.z[X + x, Y + y] for x in (2, 8, 13) for y in (4, 12)]
            if max(zs): s.fill(0, 16, 0, 16, 0, int(np.mean(zs)) + 6)
            sc.add(s, X, Y, Y + TILE)


# ------------------------------------------------------------------------------------------------------------ what stands

def climb(s, moss, seed):
    """Moss on what faces up and on the shaded side of a thing."""
    if not moss: return
    for Y, X in zip(*np.nonzero(s.on.copy())):
        up = Y == 0 or not s.on[Y - 1, X]
        n = noise(X, Y, 5, seed + 30) * 0.7 + noise(X, Y, 2.5, seed + 31) * 0.3
        if n > 1 - moss * (1.35 if up else 0.85): s.rgb[Y, X] = MOSS[4 if up and h(X, Y) > 0.4 else 3 if h(X, Y, 2) > 0.7 else 2 if n > 1.05 - moss else 1]


FLAMES = [["....y....", "...yY....", "..yYYy.y.", ".oyYWYyo.", ".oYWWYyo.", "royYWYyor", ".royyyor."],
          ["...y.....", "...Yy.y..", ".y.YYyy..", ".oyYWYyo.", ".oyWWYyo.", "royYWYyor", ".royyyor."]]


def banner(seed=0, colours=CLOTH, mark=GOLD):
    """A torn cloth hung on the face of a wall; its origin the top of the pole's middle."""
    s = Sheet(24, 28, 12, 6)
    for x in range(-6, 7): s.put(x, -1, OAK[4 if x < 3 else 3]); s.put(x, 0, OAK[1])
    s.put(-7, -1, BRONZE[4]); s.put(7, -1, BRONZE[3])
    for x in range(-5, 5):
        ends = 14 - int(h(x // 2, seed, 71) * 6) - (2 if abs(x) < 2 else 0)
        for y in range(1, ends):
            fold = [3, 3, 2, 2, 3, 3, 2, 1, 2, 2][x + 5]
            t = fold if y > 1 else 1
            if y == ends - 1: t = max(0, t - 1)
            s.put(x, y, colours[t])
    for (x, y) in [(-1, 4), (0, 4), (-2, 5), (1, 5), (-2, 6), (1, 6), (-1, 7), (0, 7), (-1, 3), (0, 8), (-3, 5), (2, 6)]: s.put(x, y, mark[2 if x > 0 else 3])
    s.put(-1, 5, colours[0]); s.put(0, 6, colours[0])
    return s


def ivy(long=12, wide=9, seed=0, moss=MOSS):
    """Ivy hanging down a face: strands of small leaves."""
    s = Sheet(32, 40, 16, 8)
    for i in range(wide):
        x = i - wide // 2
        n = int(long * (0.35 + 0.65 * h(i // 2, seed, 81)) - abs(x) * 0.6)
        for y in range(n):
            k = h(x, y, seed, 82)
            if k < 0.22 and 1 < y: continue
            t = 3 if (x + y) % 3 == 0 and k > 0.5 else 2 if k > 0.4 else 1
            if y == n - 1: t = 1
            if y < 2: t = min(4, t + 1)
            s.put(x, y - 1, moss[t])
    return s


def tuft(seed=0, tones=MOSS):
    s = Sheet(16, 16, 8, 12)
    rows = [["..3..", "3.4.3", "24342", ".121."], [".4...", ".3.4.", "2343.", ".2221"], ["...3.", "4.3..", "33342", "12221"]][seed % 3]
    for j, row in enumerate(rows):
        for i, ch in enumerate(row):
            if ch != ".": s.put(i - 2, j - 3, tones[int(ch)])
    return s


def camp():
    """Where someone slept: a roll of blankets, a pack, a cold fire. Three sheets."""
    bed, pack, ash = Sheet(40, 24, 20, 14), Sheet(24, 24, 12, 18), Sheet(24, 20, 12, 12)
    BLUE = ramp("#232a52", "#33488a", "#4b74b4", "#79a9d4", "#b4d8e8")
    for y in range(-8, 2):
        for x in range(-12, 12):
            if (x in (-12, 11)) and y in (-8, 1): continue
            if x < -6: c = PAPER[4 if y < -5 else 3 if y < -1 else 2]
            else:
                c = BLUE[3 if y == -8 else 2 if y < -1 else 1]
                if (x + 6) % 6 in (0, 1): c = CLOTH[3 if y < -1 else 2]
            if x == -6: c = BLUE[4]
            if y == 1: c = c * 0.62
            bed.put(x, y, c)
    bed.fill(-12, 12, -7, 2, 0, 3)
    rows = ["..RRRRRRR..", ".RSRRRRRSr.", ".rrrrrrrrr.", "..34444443.", ".3445554432", ".3444444432", ".233b33b322", ".3445554432", ".344b44b432", ".3444444332", ".2333333222", "..1111111.."]
    own = dict(R=CLOTH[4], r=CLOTH[2], S=OAK[2], b=BRONZE[4])
    for j, row in enumerate(rows):
        for i, ch in enumerate(row):
            if ch != ".": pack.put(i - 5, j - 11, own[ch] if ch in own else OAK[int(ch)])
    pack.fill(-4, 5, -4, 1, 0, 10)
    for a in (6, 7, 5, 0, 4, 3, 1, 2):
        x, y = int(round(np.cos(a / 8 * 6.283) * 8)), int(round(np.sin(a / 8 * 6.283) * 4)) - 3
        for (i, j, t) in [(-1, 0, 5), (0, 0, 5), (1, 0, 4), (-1, 1, 4), (0, 1, 3), (1, 1, 2), (0, 2, 1), (1, 2, 1), (-1, 2, 2)]: ash.put(x + i, y + j, OLD[t])
    for x in range(-5, 6):
        for y in range(-4, 0):
            if (x / 5.5) ** 2 + ((y + 2) / 2.4) ** 2 < 1: ash.put(x, y, OLD[1 if h(x, y, 5) < 0.7 else 2])
    for i in range(7): ash.put(i - 3, -4 + i // 3, OAK[1 if i % 3 else 0]); ash.put(3 - i, -3 + i // 4, OAK[0 if i % 3 else 1])
    return bed, pack, ash


def torn_map():
    """The torn map as a thing of the game, fifteen across: a route in ink, a red cross at the torn edge."""
    s = Sheet(24, 24, 12, 16)
    rows = ["344444443..", "34333344433", "3433x344443", "343x3334443", "34x33443433", "3433x33r3r3", "34333xx3r33", "3444333r3r2", "2333333332.", ".22222222.."]
    ink = dict(x=PAPER[0], r=CLOTH[2])
    for j, row in enumerate(rows):
        for i, ch in enumerate(row):
            if ch == ".": continue
            s.put(i - 5, j - 9, ink.get(ch, PAPER[int(ch)] if ch.isdigit() else PAPER[3]))
    return s
