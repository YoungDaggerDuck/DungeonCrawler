# What the ruins and the temple are built of (22 December 2026): broken walls, worn floors, columns, and what is found in them. Every
# pixel is ours. look_ruins.py and look_temple.py lay them out in caves the game itself painted (tests/Game/StageShots.cs).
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
        if z == 16:
            k, i, wide = block_at(u, 2)
            if i == wide - 1: return t[2]
            return t[4 - (1 if h(k, 5, self.seed) < 0.3 else 0)]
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


# ------------------------------------------------------------------------------------------------------------ floors

def slabs(img, tiles, stone, seed=1, keep=0.8, worn=0.25, tone=2, moss=0.0):
    """Worn flags over the ground: one lies where the tile under its middle is in `tiles` and its lot is under `keep`."""
    H, W = img.shape[:2]
    HIGH, WIDE = [10, 12, 10], [[14, 18, 12, 20], [18, 13, 17, 16], [12, 20, 15, 17]]
    xs = [x for x, _ in tiles]; ys = [y for _, y in tiles]
    x0, x1, y0, y1 = (min(xs) - 1) * TILE, (max(xs) + 2) * TILE, (min(ys) - 1) * TILE, (max(ys) + 2) * TILE

    def at(x, y):
        r = y % 32
        j = 0 if r < 10 else 1 if r < 22 else 2
        top = y - r + (0, 10, 22)[j]
        u = x + j * 11 + (y // 32) * 23
        k, v = u // 64, u % 64
        for i, w in enumerate(WIDE[j]):
            if v < w: break
            v -= w
        cx, cy = x - v + w // 2, top + HIGH[j] // 2
        n = (k * 4 + i, y // 32 * 3 + j)
        share = tiles.get((cx // TILE, cy // TILE), 0) if isinstance(tiles, dict) else 1.0 if (cx // TILE, cy // TILE) in tiles else 0
        return n, v, y - top, w, HIGH[j], h(*n, seed, 1) < keep * share

    for y in range(max(0, y0), min(H, y1)):
        for x in range(max(0, x0), min(W, x1)):
            n, i, r, w, hi, there = at(x, y)
            if not there:
                if y > 0 and at(x, y - 1)[5]: img[y, x] = img[y, x] * 0.62
                elif x > 0 and at(x - 1, y)[5] or y > 1 and at(x, y - 2)[5]: img[y, x] = img[y, x] * 0.80
                continue
            lot = h(*n, seed, 2)
            t = tone + (1 if lot > 0.66 else 0)
            if i == w - 1 or r == hi - 1: t = 1
            elif i == 0 or r == 0: t += 1
            elif i == w - 2 or r == hi - 2: t -= 0
            chip = h(*n, seed, 5)
            if chip < 0.3 and ((i < 3 and r < 2 - i // 2) if chip < 0.15 else (i > w - 5 and r > hi - 4 + (w - 2 - i))):
                img[y, x] = img[y, x] * 0.7
                continue
            if h(*n, seed, 3) < worn:
                a = 3 + h(*n, seed, 4) * (w - 7) + r * (0.7 if lot > 0.4 else -0.5) + (1 if r > hi // 2 else 0)
                if abs(i - a) < 0.55 and r < hi - 1: t = 1
                elif abs(i - a - 1) < 0.55 and r < hi - 1: t += 1
            c = stone[max(0, min(5, t))] * np.array([0.86, 0.86, 0.90])
            if moss:
                m = noise(x, y, 9, seed + 20) * 0.7 + noise(x, y, 4, seed + 21) * 0.3
                if m > 1 - moss: c = MOSS[2 if h(x, y, 8) < 0.75 else 3] if m > 1.04 - moss else MOSS[1]
            img[y, x] = c


# ------------------------------------------------------------------------------------------------------------ what stands

def column(stone=OLD, high=30, broken=False, moss=0.0, seed=0):
    """A round column on a square foot, eleven across; its origin the middle of its foot. A broken one ends in a ragged round."""
    s = Sheet(40, 64, 20, 50)
    for y in range(-6, 1):                                        # its foot: the top of a square block, and its front
        for x in range(-7, 8):
            if y < -3: c = stone[5 if y == -6 or x == -7 else 3 if x == 7 else 4]
            else: c = stone[{-3: 5, -2: 3, -1: 3, 0: 1}[y] - (1 if x > 5 and y < 0 else 0)]
            s.put(x, y, c)
    side = [2, 4, 5, 5, 4, 4, 3, 3, 2, 2, 1]
    top = -high
    for i, t in enumerate(side):
        x = i - 5
        rag = int(h(i // 2, seed, 21) * 6) if broken else 0
        for y in range(top + rag, -5):
            v = -y
            q = t
            if (v + 3) % 9 == 0: q = max(1, t - 2)                # the joint between two drums
            elif (v + 3) % 9 == 8: q = min(6, t + 1)
            if i in (3, 6) and (v + 3) % 9 not in (0, 8): q = max(1, q - 1)       # its flutes
            s.put(x, y, stone[q])
        if broken:
            for k in range(3 if i in (0, 10) else 4): s.put(x, top + rag - k, stone[[4, 5, 5, 6][k] if i < 9 else 3])
    if not broken:
        for y in range(top - 5, top + 1):
            wide = 7 if y < top - 1 else 6
            for x in range(-wide, wide + 1):
                c = [6, 5, 5, 4, 3, 1][y - top + 5]
                if x == wide and y > top - 5: c = max(1, c - 1)
                s.put(x, y, stone[c])
    climb(s, moss, seed)
    s.fill(-6, 7, -6, 1, 0, high)
    return s


def climb(s, moss, seed):
    """Moss on what faces up and on the shaded side of a thing."""
    if not moss: return
    for Y, X in zip(*np.nonzero(s.on.copy())):
        up = Y == 0 or not s.on[Y - 1, X]
        n = noise(X, Y, 5, seed + 30) * 0.7 + noise(X, Y, 2.5, seed + 31) * 0.3
        if n > 1 - moss * (1.35 if up else 0.85): s.rgb[Y, X] = MOSS[4 if up and h(X, Y) > 0.4 else 3 if h(X, Y, 2) > 0.7 else 2 if n > 1.05 - moss else 1]


def fallen(stone=OLD, long=30, moss=0.0, seed=0):
    """A drum or three of a column on its side; its origin the middle of where it lies."""
    s = Sheet(64, 32, 32, 20)
    side = [4, 5, 6, 5, 5, 4, 4, 3, 3, 2, 1]
    a = -long // 2
    for x in range(a, a + long):
        i = x - a
        rag = int(h(seed, 3) * 3) + (0 if i < long - 4 else i - long + 4)
        for r, t in enumerate(side):
            if i >= long - 3 and h(r // 2, seed, 22) < 0.5: continue
            q = t
            if (i + 4) % 10 == 0: q = max(1, t - 2)
            elif (i + 4) % 10 == 1: q = min(6, t + 1)
            s.put(x, r - 9, stone[q])
    for j, row in enumerate([".344.", "34554", "45565", "45565", "45554", "45544", "44544", "34443", ".333.", "..2.."]):
        for i, ch in enumerate(row):
            if ch != ".": s.put(a - 2 + i, j - 9, stone[int(ch)])
    s.put(a, -5, stone[2]); s.put(a + 1, -4, stone[2])
    climb(s, moss, seed)
    s.fill(a, a + long, -5, 2, 0, 8)
    return s


def rubble(stone=OLD, n=5, seed=0, moss=0.0):
    """A few fallen blocks."""
    s = Sheet(40, 32, 20, 22)
    spots = sorted([(int((h(k, seed, 1) - 0.5) * 18), int((h(k, seed, 2) - 0.6) * 9), 4 + int(h(k, seed, 3) * 4), 3 + int(h(k, seed, 4) * 2.4)) for k in range(n)], key=lambda q: q[1])
    for k, (x, y, w, hi) in enumerate(spots):
        for r in range(hi + 2):
            for i in range(w):
                t = 5 if r < 2 else 3
                if r == 0: t = 6 if i < w - 1 else 5
                if r == 2: t = 4
                if i == w - 1 and r > 1: t = 2
                if r == hi + 1: t = 1
                s.put(x + i, y - hi - 1 + r, stone[t])
        s.fill(x, x + w, y - 2, y + 1, 0, hi)
    climb(s, moss, seed)
    return s


HOOD = ["......5......", ".....566.....", "....55665....", "...5566654...", "...5544454...", "..554111454..", "..541111145..", "..541111143..", "..544111443..", "...5441443..."]


def warden(stone=OLD, moss=0.2, seed=2, headless=False):
    """A hooded watcher with both hands on a sword, cut from one stone, on its block. Its origin is the middle of its foot."""
    s = Sheet(48, 72, 24, 58)
    for y in range(-12, 1):
        for x in range(-10, 11):
            if y < -8: t = 6 if y == -12 or x == -10 else 3 if x == 10 else 4
            else:
                t = {-8: 5, -7: 3, -1: 2, 0: 1}.get(y, 3)
                if x == -10 and t == 3: t = 4
                if x == 10: t = max(1, t - 1)
                if -6 <= y <= -2 and -7 <= x <= 7 and (y in (-6, -2) or x in (-7, 7)): t = 1 if y == -6 or x == -7 else 4
            s.put(x, y, stone[t])
    foot = -9
    wide = [4, 6, 7, 8, 8, 8, 7, 7, 7, 7, 7, 7, 7, 7, 8, 8, 8, 9, 9]                 # the cloak, from the shoulders down
    fold = {-9: 3, -8: 4, -7: 5, -6: 5, -5: 4, -4: 3, -3: 4, -2: 4, -1: 3, 0: 3, 1: 3, 2: 4, 3: 3, 4: 2, 5: 3, 6: 3, 7: 2, 8: 2, 9: 1}
    n = len(wide)
    for k, w in enumerate(wide):
        y = foot - n + 1 + k
        for x in range(-w, w + 1):
            t = fold[x] if k > 5 else (6 if k < 2 and x < 2 else 5 if x < 3 else 4 if x < 6 else 3)
            if x == -w: t = 5
            if x == w: t = 2
            if k == n - 1: t = max(1, t - 1)
            s.put(x, y, stone[t])
    top = foot - n + 1
    for side in (-1, 1):                                                              # his sleeves, down to the hilt
        for k in range(7):
            x = side * (7 - k)
            y = top + 5 + k * 5 // 6
            for q in range(4): s.put(x, y + q, stone[[5 if side < 0 else 4, 4 if side < 0 else 3, 3, 1][q]])
    for y in range(top + 13, foot + 1):                                               # the blade
        s.put(-2, y, stone[1]); s.put(-1, y, stone[6]); s.put(0, y, stone[5]); s.put(1, y, stone[3]); s.put(2, y, stone[1])
    for x in range(-5, 6): s.put(x, top + 12, stone[6 if x < 3 else 5]); s.put(x, top + 13, stone[2] if abs(x) > 1 else stone[5])
    for (x, y, t) in [(-2, 9, 5), (-1, 9, 6), (0, 9, 6), (1, 9, 5), (-2, 10, 5), (-1, 10, 5), (0, 10, 5), (1, 10, 4), (-2, 11, 3), (-1, 11, 4), (0, 11, 4), (1, 11, 3), (-1, 7, 6), (0, 7, 5), (-1, 8, 4), (0, 8, 3)]: s.put(x, top + y, stone[t])
    if headless:
        for x in range(-3, 4): s.put(x, top - 1 - (1 if h(x, seed, 7) > 0.5 else 0), stone[5]); s.put(x, top - 1, stone[4]); s.put(x, top, stone[5 if x < 2 else 4])
    else:
        for j, row in enumerate(HOOD):
            for i, ch in enumerate(row):
                if ch != ".": s.put(i - 6, top - 8 + j, stone[int(ch)])
    climb(s, moss, seed)
    s.fill(-9, 10, -9, 1, 0, 26)
    return s


def arch(stone=OLD, moss=0.3, seed=6, broken=True):
    """A gateway three tiles across with room for two abreast under it; its origin the middle of the way, on the ground."""
    s = Sheet(80, 72, 40, 62)
    W, H, hole, spring = 24, 40, 14, 18
    for y in range(-H - 6, 1):
        for x in range(-W, W + 1):
            up = -y
            rx, ry = abs(x + 0.0) / hole, (up - spring) / 14
            if up < spring and abs(x) <= hole or up >= spring and rx * rx + ry * ry <= 1: continue
            if broken and up > H - 1 - max(0, (x - 9)) * 0.8 - (h(x // 6, 3, seed) * 4 if x > 5 else 0) + (7 if x < 5 else 0): continue
            if up > H:                                                                # its top, seen from above
                s.put(x, y, stone[6 if up == H + 6 or x == -W else 3 if x == W else 4 if (x + 60) % 11 else 2]); continue
            r = np.sqrt(rx * rx + ry * ry) if up >= spring else 9
            if r < 1.34:                                                              # the stones of the ring
                a = np.arctan2(ry, x / hole)
                k = int(a / np.pi * 9)
                q = a / np.pi * 9 - k
                t = 6 if k % 2 else 5
                if q < 0.13: t = 2
                elif r > 1.27: t = 1
                elif r < 1.08: t = 1
                s.put(x, y, stone[t]); continue
            c, v = up // 6, up % 6
            u = x + 60 + (c % 2) * 6
            t = 4 + (1 if h(u // 12, c, seed) > 0.7 else 0)
            if u % 12 == 11 or v == 0: t = 1
            elif v == 5: t += 1
            if x == -W or x == hole + 1: t = 6 if v else 3
            if x == W or x == -hole - 1: t = 1
            if up < 2: t = 1
            s.put(x, y, stone[t])
    climb(s, moss, seed)
    for x0 in (-W, hole + 1): s.fill(x0, x0 + W - hole, -8, 1, 0, 30)
    s.fill(-hole, hole, -6, 1, 22, 30)
    return s


def well(stone=OLD, moss=0.25, seed=3):
    """A round well, its water low and dark."""
    s = Sheet(48, 40, 24, 32)
    for y in range(-24, 1):
        for x in range(-13, 14):
            a = (x / 13.4) ** 2
            top, inner = a + ((y + 16) / 7.4) ** 2, (x / 9.6) ** 2 + ((y + 16) / 4.9) ** 2
            foot = -7 + 7.4 * np.sqrt(max(0, 1 - a))
            if inner <= 1:
                t = hexc("#0f1a2c") if y > -15 - (x / 9.6) ** 2 * 2 else stone[1 if y < -18 else 0]
                if y == -13 and -4 < x < 2: t = hexc("#4b9ac0")
                if y == -14 and 1 < x < 5: t = hexc("#2a5f86")
                s.put(x, y, t)
            elif top <= 1:
                k = int((np.arctan2((y + 16) / 7.4, x / 13.4) + np.pi) / np.pi * 7)
                q = (np.arctan2((y + 16) / 7.4, x / 13.4) + np.pi) / np.pi * 7 - k
                s.put(x, y, stone[2 if q < 0.14 else 6 if y < -19 and x < 6 else 5 if (k % 3) else 4])
            elif y > -16 and y <= foot and x * x < 13.4 ** 2:
                v = int(foot - y)
                u = int(np.arcsin(max(-1, min(1, x / 13.4))) * 9 + 40) + (v // 4 % 2) * 3
                t = 4 if x < -5 else 3 if x < 6 else 2
                if v % 4 == 3 or u % 6 == 0: t = 1
                elif v % 4 == 2: t += 1
                s.put(x, y, stone[t])
    climb(s, moss, seed)
    s.fill(-11, 12, -10, -1, 0, 9)
    return s


def chest(open_=False, wood=OAK, metal=BRONZE):
    """An old chest bound in bronze, sixteen across."""
    s = Sheet(32, 40, 16, 30)
    band = (-6, -5, 4, 5)
    def plank(x, r, base): return base - (1 if (x + (r // 2) * 5) % 9 == 0 else 0)
    if open_:
        for r in range(7):                                       # the lid, thrown back
            for x in range(-7, 8):
                if r == 0 and abs(x) > 6: continue
                s.put(x, -19 + r, metal[3 if r else 4] if x in band else wood[1 if 1 < r < 6 and abs(x) < 6 else 3 if r > 1 else 4])
        for r in range(4):                                       # what lies in it
            for x in range(-6, 7):
                n = h(x, r, 61)
                s.put(x, -12 + r, GOLD[4 if n > 0.86 else 3 if n > 0.5 else 2 if n > 0.2 else 1] if r > 0 or 0.3 < h(x // 2, 5, 61) else wood[0])
    else:
        for r in range(6):
            for x in range(-7, 8):
                if r == 0 and abs(x) > 6: continue
                t = [5, 4, 4, 3, 3, 1][r]
                c = metal[[4, 4, 3, 3, 2, 1][r]] if x in band else wood[max(0, plank(x, r, t))]
                if x == 7: c = c * 0.8
                s.put(x, -14 + r, c)
    for r in range(9):
        for x in range(-7, 8):
            t = [4, 3, 3, 2, 3, 3, 3, 2, 1][r]
            c = metal[[3, 3, 2, 2, 2, 2, 2, 1, 1][r]] if x in band or r == 0 else wood[max(0, plank(x, r, t))]
            if x == 7: c = c * 0.78
            if x == -7 and x not in band and 0 < r < 8: c = wood[4]
            s.put(x, -8 + r, c)
    for (x, y, t) in [(-1, -9, 4), (0, -9, 4), (1, -9, 3), (-1, -8, 4), (0, -8, 1), (1, -8, 3), (-1, -7, 3), (0, -7, 1), (1, -7, 2), (-1, -6, 2), (0, -6, 2), (1, -6, 1)]:
        if not open_ or y > -9: s.put(x, y, metal[t + (1 if t == 4 else 0)])
    s.fill(-7, 8, -6, 1, 0, 11)
    return s


def pot(kind=0, seed=0):
    """A clay pot of three shapes; it breaks at a blow."""
    shapes = [([3, 2, 3, 4, 5, 5, 5, 4, 3], 2), ([2, 2, 2, 3, 4, 4, 4, 4, 3, 2], 5), ([3, 3, 4, 5, 5, 4, 4, 3], 3)]
    half, band = shapes[kind % 3]
    s = Sheet(24, 24, 12, 18)
    n = len(half)
    for r, w in enumerate(half):
        for x in range(-w, w + 1):
            a = x / max(1, w)
            t = 4 if -0.75 < a < -0.15 else 3 if a < 0.35 else 2
            if r == 0: t = 5 if abs(x) < w else 3
            if r == 1: t -= 1
            if r == n - 1 or a > 0.8: t = 1
            if a <= -0.9 and r > 1: t = 3
            c = CLAY[t]
            if r == band: c = PAPER[3 if a < 0.3 else 1] if (x + r) % 3 else CLAY[1]
            s.put(x, r - n + 1, c)
    for x in range(-half[0] + 1, half[0]): s.put(x, -n + 1, CLAY[0])
    for x in range(-half[0], half[0] + 1): s.put(x, -n, CLAY[5 if x < 1 else 4])
    s.fill(-4, 5, -4, 1, 0, 8)
    return s


FLAMES = [["....y....", "...yY....", "..yYYy.y.", ".oyYWYyo.", ".oYWWYyo.", "royYWYyor", ".royyyor."],
          ["...y.....", "...Yy.y..", ".y.YYyy..", ".oyYWYyo.", ".oyWWYyo.", "royYWYyor", ".royyyor."]]


def brazier(fire=FIRE, frame=0, stone=OLD, low=False):
    """A bowl of iron on a foot of stone; its flame is apart, since it is drawn after the light. Gives both."""
    s, g = Sheet(32, 40, 16, 30), Sheet(32, 40, 16, 30)
    m = IRON
    for j, row in enumerate(["3444444443321", "2333333332211", ".12333322211.", "..112222111.."]):
        for i, ch in enumerate(row):
            if ch != ".": s.put(i - 6, j - 12, m[int(ch)])
    for x in range(-5, 6): s.put(x, -13, m[0] if abs(x) < 5 else m[2])
    for y in range(-8, 1):
        w = 2 if y < -3 else 4 if y < -1 else 5
        for x in range(-w, w + 1):
            t = 5 if x == -w else 2 if x >= w - 1 else 4 if x < 0 else 3
            if y in (-3, -1): t = min(6, t + 1)
            if y == 0: t = 1
            s.put(x, y, stone[t])
    if low:
        for (x, ch) in zip(range(-4, 5), "rooOyOoor"): g.put(x, -14 + (abs(x) > 2), fire[ch])
        for x in range(-4, 5): g.put(x, -13, fire["r" if (x + frame) % 3 else "o"])
    else: g.rows(-4, -20, FLAMES[frame % 2], fire)
    s.fill(-4, 5, -4, 1, 0, 12)
    return s, g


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


def plinth(stone=OLD, moss=0.1, seed=4):
    """A low block to lay a thing on."""
    s = Sheet(32, 32, 16, 24)
    for y in range(-14, 1):
        for x in range(-7, 8):
            if y < -7: t = 6 if y == -14 or x == -7 else 3 if x == 7 else 5 if y == -8 else 4
            else: t = {-7: 2, 0: 1, -1: 2}.get(y, 4 if x == -7 else 2 if x == 7 else 3)
            s.put(x, y, stone[t])
    climb(s, moss, seed)
    s.fill(-7, 8, -7, 1, 0, 8)
    return s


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


# ------------------------------------------------------------------------------------------------------------ the light

def light_field(H, W, lights, solid, ambient):
    """The light on the floor of a cave: each light (x, y, reach in tiles, colour, strength) falls round what is solid (tiles), and walls take the light beside them."""
    q = 4
    h_, w_ = H // q, W // q
    cy, cx = np.mgrid[0:h_, 0:w_]
    px, py = cx * q + q / 2, cy * q + q / 2
    block = np.zeros((H // TILE + 1, W // TILE + 1), dtype=bool)
    for (x, y) in solid:
        if 0 <= y < block.shape[0] and 0 <= x < block.shape[1]: block[y, x] = True
    wall = block[(py // TILE).astype(int), (px // TILE).astype(int)]
    total = np.zeros((h_, w_, 3))
    for (lx, ly, reach, colour, strength) in lights:
        d = np.hypot(px - lx, py - ly) / (reach * TILE)
        see = np.ones((h_, w_))
        near = d < 1
        for k in range(1, 24):
            t = k / 24
            sx, sy = ((lx + (px - lx) * t) // TILE).astype(int), ((ly + (py - ly) * t) // TILE).astype(int)
            sx, sy = np.clip(sx, 0, block.shape[1] - 1), np.clip(sy, 0, block.shape[0] - 1)
            own = (sx == (px // TILE).astype(int)) & (sy == (py // TILE).astype(int))
            see[near & block[sy, sx] & ~own] = 0
        f = np.clip(1 - d, 0, 1)
        total += (f ** 1.25 * see * strength)[..., None] * np.array(colour)
    # soften, and let walls take what the floor beside them has
    def blur(a, n=2):
        for _ in range(n):
            p = np.pad(a, ((1, 1), (1, 1), (0, 0)), mode="edge")
            a = (p[1:-1, 1:-1] * 2 + p[:-2, 1:-1] + p[2:, 1:-1] + p[1:-1, :-2] + p[1:-1, 2:]) / 6
        return a
    floor = np.where(wall[..., None], 0, total)
    spread = floor.copy()
    for _ in range(5):
        p = np.pad(spread, ((1, 1), (1, 1), (0, 0)), mode="edge")
        spread = np.maximum(spread, 0.90 * np.maximum.reduce([p[:-2, 1:-1], p[2:, 1:-1], p[1:-1, :-2], p[1:-1, 2:]]))
    total = blur(np.where(wall[..., None], spread, total), 3)
    big = np.asarray(Image.fromarray((np.clip(total / 2, 0, 1) * 255).astype(np.uint8)).resize((w_ * q, h_ * q), Image.BILINEAR)).astype(float) / 255 * 2
    full = np.zeros((H, W, 3))
    full[:h_ * q, :w_ * q] = big
    most = full.max(axis=2, keepdims=True)
    full = full * np.where(most > 0.9, (0.9 + 0.32 * (1 - np.exp(-(most - 0.9) / 0.5))) / np.maximum(most, 1e-6), 1)
    return np.array(ambient) + full


def halo(img, x, y, r, colour, strength=0.5):
    """A glow in the air round a flame."""
    H, W = img.shape[:2]
    yy, xx = np.mgrid[0:H, 0:W]
    d = np.clip(1 - np.hypot(xx - x, yy - y) / r, 0, 1) ** 2
    img += d[..., None] * np.array(colour) * 255 * strength


WARM, COLD = (1.18, 0.82, 0.50), (0.42, 1.02, 0.92)


class Place:
    """A cave the game painted, with things standing in it, and its lights."""

    def __init__(self, stage):
        base = np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", stage + ".png")).convert("RGB")).astype(float)[8:]
        self.map = open(os.path.join(HERE, "stages", stage + ".txt")).read().split()
        self.sc = Scene(len(self.map[0]), len(self.map))
        self.sc.img[:] = base[:self.sc.h, :self.sc.w]
        self.solid = {(x, y) for y, row in enumerate(self.map) for x, c in enumerate(row) if c in "ekb#"}
        self.lights, self.glows, self.halos = [], [], []
        self.foot, self.kept, self.floor_glow = {}, [], None        # where each thing is lit from; what shines in the floor itself

    def ruin(self, r):
        r.add(self.sc)
        self.solid |= {t for t, z in r.t.items() if z >= 14}

    def put(self, sheet, x, y, line=None, order=1, shadow=True, on=None):
        """A thing with its foot at (x, y) in tiles. It is lit whole by the floor at its foot, as the game lights what stands (or at `on`)."""
        X, Y = int(round(x * TILE)), int(round(y * TILE))
        self.foot[id(sheet)] = (int(on[0] * TILE), int(on[1] * TILE)) if on else (X, (Y if line is None else int(line)) + 3)
        self.kept.append(sheet)
        self.sc.add(sheet, X, Y, Y + 1 if line is None else line, order=order, shadow=shadow)
        return X, Y

    def light(self, x, y, reach, colour, strength=1.0, halo_=None):
        self.lights.append((x * TILE, y * TILE, reach, colour, strength))
        if halo_: self.halos.append((x * TILE, y * TILE - halo_, 26, colour))

    def fire(self, x, y, fire=FIRE, colour=WARM, frame=0, stone=OLD, low=False, reach=7.0, strength=1.0):
        s, g = brazier(fire, frame, stone, low)
        X, Y = self.put(s, x, y)
        self.glows.append((g, X, Y, Y + 1))
        self.light(x, y, reach, colour, strength, 15)

    def torch(self, x, y, reach=7.5):
        X, Y = self.put(torch(), x, y, shadow=True)
        self.light(x, y, reach, WARM, 1.0, 12)
        self.glows.append((torch(), X, Y, Y + 1, -10))

    def draw(self, ambient=(0.13, 0.13, 0.21), dim=1.0):
        sc = self.sc
        field = light_field(sc.h, sc.w, self.lights, self.solid, ambient)
        shade = sc.shadow()
        img, tone = sc.img.copy(), field.copy()
        img[shade] *= 0.70
        if self.floor_glow:
            g, X, Y = self.floor_glow
            for yy, xx in zip(*np.nonzero(g.on)): img[yy - g.oy + Y, xx - g.ox + X], tone[yy - g.oy + Y, xx - g.ox + X] = g.rgb[yy, xx], 1
        for (_, _, _, sheet, x, y) in sorted(sc.things, key=lambda t: t[:3]):
            at = self.foot.get(id(sheet))
            own = field[max(0, min(sc.h - 1, at[1])), max(0, min(sc.w - 1, at[0]))] if at else None
            for Y, X in zip(*np.nonzero(sheet.on)):
                sx, sy = X - sheet.ox + x, Y - sheet.oy + y
                if 0 <= sx < sc.w and 0 <= sy < sc.h:
                    img[sy, sx] = sheet.rgb[Y, X]
                    tone[sy, sx] = own if own is not None else field[sy, sx]
        img = img * tone * dim
        for glow in self.glows:
            g, X, Y = glow[:3]
            low = glow[4] if len(glow) > 4 else 99
            for yy, xx in zip(*np.nonzero(g.on)):
                sx, sy = xx - g.ox + X, yy - g.oy + Y
                if yy - g.oy < low and 0 <= sx < img.shape[1] and 0 <= sy < img.shape[0]: img[sy, sx] = g.rgb[yy, xx]
        for (x, y, r, c) in self.halos: halo(img, x, y, r, c, 0.16)
        return img
