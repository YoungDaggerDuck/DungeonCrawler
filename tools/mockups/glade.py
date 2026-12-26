# A temple laid tile by tile among the game's own things (22 December 2026, fourth round; the owner: "a lot of the foliage and addons deviate too much from our
# standard tile-structure and trees ... let's start with a simpler layout ... And really work on getting that 2.5D feel with shading etc.").
#
# Nothing round the temple is drawn here: the grass and how it laps over stone, the trees, flowers and rocks, their shadows and the daylight are the game's own,
# handed over in layers by StageShots.StagesInLayers from stages/glade.layers. What is ours stands on whole tiles in one stone:
#
#   - walls are the game's built walls to the pixel (look_house.paint_wall, decisions 0111 and 0119): eight of top across, sixteen down, a face a tile high;
#   - the floor is a slab to a tile, and lies a block higher than the grass: its front is a face with a stair of three tiles before it;
#   - the lock is a square of twenty-four carved slabs, a sign to a tile, so that what will break through there is a tile and not a line across several;
#   - what stands shows its top, then its front; the light is from the upper left; it casts its shadow down and to the right by the game's own rule
#     (ObjectArt.Cast, decision 0091), and where two parts meet the one below is in the shade of the one above.
#
#   tools/check.sh --plain StageShots && python3 -I tools/mockups/look_glade.py

import glob
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import look_house as lh  # noqa: E402
from brush import *  # noqa: E402,F403
from kit import TILE, Sheet, h, hexc, ramp  # noqa: E402,F401

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))

LAV = ramp("#241c32", "#423652", "#655877", "#8b7f9a", "#b0a6b9", "#d0c8d2", "#eae5e6", "#fffdf6")        # the keepers' stone, which the owner likes
FLOOR = ramp("#2a2340", "#433b5c", "#5a5273", "#71698a", "#88809f", "#a29ab4", "#c2bbcd", "#dfdae3")      # the same, darker, to walk on
GLOW = ramp("#0d3742", "#125e68", "#1e938f", "#46cdb4", "#9df4d6", "#ecfff4")
AMBER = ramp("#4a1420", "#a3341c", "#ee7a1c", "#ffbe3c", "#ffe98a", "#fffbe0")
COPPER = ramp("#2a1c22", "#54362c", "#8a5c34", "#c08a42", "#ecc062", "#fdeaa6")
FLAME = ramp("#7a1f2b", "#c8381f", "#f26a1c", "#fca62a", "#ffd95a", "#fff6c8")
GRASS = ramp("#123a1c", "#2c6a24", "#5a8c26", "#86ac30", "#a9c83c", "#c9e24c", "#e2f56a")                    # the tones of the owner's grass tile
SHADE_GREEN, SHADE_PLUM = hexc("#123a1c"), hexc("#1c1430")

WALL = lh.Wall("Temple stone", LAV[:7], lh.ASHLAR)


# ------------------------------------------------------------------------------------------------------------ the stage

def cast(sheet):
    """The shadow the light casts from a picture, by ObjectArt.Cast's rule: alphas from the picture's own corner, reaching right and down past it."""
    on = sheet.on
    H, W = on.shape
    cols = np.nonzero(on.any(0))[0]
    feet = H - 1 - np.argmax(on[::-1], axis=0)
    tops = np.argmax(on, axis=0)
    tall = int((feet - tops)[cols].max()) if len(cols) else 0
    cw, ch = W + int(np.ceil(tall * 0.6)) + 3, H + int(np.ceil(tall * 0.32)) + 3
    deep, sh = np.zeros((ch, cw), bool), np.zeros((ch, cw), bool)
    for x in cols:
        z = np.arange(0, feet[x] - tops[x] + 1)
        z = z[on[feet[x] - z, x] | (z == 0)]
        sx, sy = np.round(x + 0.6 * z + 0.5).astype(int), np.round(feet[x] + 1 + 0.32 * z).astype(int)
        ok = (sx < cw) & (sy < ch)
        sh[sy[ok], sx[ok]] = True
        deep[sy[ok & (z <= 2)], sx[ok & (z <= 2)]] = True
    for y in range(ch):
        xs = np.nonzero(sh[y])[0]
        if len(xs): sh[y, xs[0]:xs[-1] + 1] = True
    sh[1:-1] |= sh[:-2] & sh[2:]
    big = np.zeros((ch, cw), bool)
    big[:H, :W] = on
    for _ in range(2):
        a, b = ~(shifted(sh, 1, 0) & shifted(sh, -1, 0)), ~(shifted(sh, 0, 1) & shifted(sh, 0, -1))
        sh &= ~(a & b) | big | deep
    edge = rim(sh)
    yy, xx = np.mgrid[0:ch, 0:cw]
    near = cv2.dilate(deep.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0
    al = np.where(sh, np.where(edge, 66, np.where(near, 150, 104)), 0).astype(np.float32) / 255
    al[edge & ((xx + yy) % 2 == 1) & ~deep] = 0
    return al


class Glade:
    """A stage of the game's own layers, with pieces of ours set down on it."""

    def __init__(self, name="glade"):
        d = os.path.join(REPO, "build", "shots", "stages", name)
        load = lambda f: np.asarray(Image.open(os.path.join(d, f + ".png")).convert("RGB")).astype(np.float32)[8:]
        lines = open(os.path.join(HERE, "stages", name + ".layers")).read().split("\n")
        self.map = lines[:lines.index("")]
        self.img, self.plain, self.rays = load("ground"), load("plain"), load("rays")
        self.day = np.clip((load("light") - self.rays) * 2 / 255, 0, 1.0)
        self.H, self.W = self.img.shape[:2]
        self.yy, self.xx = np.mgrid[0:self.H, 0:self.W]
        self.items = []
        for f in glob.glob(os.path.join(d, "thing-*.png")):
            _, x, y, ox, oy = os.path.basename(f)[:-4].split(".")
            self.put(self.sprite(f, int(ox), int(oy)), int(x) + 0.5, int(y) + 1, shade=False, game=True)
        for f in glob.glob(os.path.join(d, "glow-*.png")):
            _, x, y, ox, oy = os.path.basename(f)[:-4].split(".")
            self.put(self.sprite(f, int(ox), int(oy)), int(x) + 0.5, int(y) + 1, shade=False, shines=True)
        self.stone = np.zeros((self.H, self.W), bool)                      # where a shadow is plum, and not the grass's green
        self.lamps = []

    @staticmethod
    def sprite(f, ox, oy):
        a = np.asarray(Image.open(f).convert("RGBA"))
        s = Sheet(a.shape[1], a.shape[0], ox, oy)
        s.rgb[:], s.on[:] = a[..., :3], a[..., 3] > 128
        return s

    def at(self, x, y): return self.map[y][x] if 0 <= y < len(self.map) and 0 <= x < len(self.map[0]) else "k"

    def put(self, sheet, x, y, line=None, glow=None, shade=True, shines=False, game=False, foot=None):
        """A thing with its foot at (x, y) in tiles. Its shadow goes down on the ground when the stage is `ready`."""
        X, Y = int(round(x * TILE)), int(round(y * TILE))
        line = Y if line is None else line
        self.items.append([line, len(self.items), sheet, X, Y, shines, shade, foot or (X, Y - 5)])
        if glow is not None and glow.on.any(): self.items.append([line + 0.1, len(self.items), glow, X, Y, True, False, None])

    def group(self, *pieces):
        """Things that stand side by side, (sheet, x, y, glow): they throw one shadow together, with no slits of light between."""
        put = [(s, int(round(x * TILE)), int(round(y * TILE)), g) for s, x, y, g in pieces]
        x0, y0 = min(X - s.ox for s, X, _, _ in put), min(Y - s.oy for s, _, Y, _ in put)
        x1, y1 = max(X - s.ox + s.on.shape[1] for s, X, _, _ in put), max(Y - s.oy + s.on.shape[0] for s, _, Y, _ in put)
        whole = Sheet(x1 - x0, y1 - y0, 0, 0)
        for s, X, Y, g in put:
            whole.on[Y - s.oy - y0:Y - s.oy - y0 + s.on.shape[0], X - s.ox - x0:X - s.ox - x0 + s.on.shape[1]] |= s.on
            self.put(s, X / TILE, Y / TILE, glow=g, shade=False)
        self.groups = getattr(self, "groups", []) + [(whole, x0, y0)]

    def shadow(self, img, sheet, X, Y, strength=1.0):
        al = cast(sheet) * strength
        y0, x0 = Y - sheet.oy, X - sheet.ox
        v0, u0 = max(0, -y0), max(0, -x0)
        v1, u1 = min(al.shape[0], self.H - y0), min(al.shape[1], self.W - x0)
        if v1 <= v0 or u1 <= u0: return
        a = al[v0:v1, u0:u1][..., None]
        q = (slice(y0 + v0, y0 + v1), slice(x0 + u0, x0 + u1))
        tone = np.where(self.stone[q][..., None], SHADE_PLUM, SHADE_GREEN)
        img[q] = img[q] * (1 - a) + tone * a

    def lamp(self, x, y, reach, colour, strength): self.lamps.append((x * TILE, y * TILE, reach * TILE, np.array(colour, np.float32) * strength))

    def ready(self):
        for (s, X, Y) in getattr(self, "groups", []): self.shadow(self.img, s, X, Y)
        for (line, _, s, X, Y, shines, shade, _) in self.items:
            if shade: self.shadow(self.img, s, X, Y)
        return self

    def frame(self, things=(), day=1.0, ambient=(0.10, 0.11, 0.17), lamps=1.0, paint=None, over=None):
        """`things`: (line, sheet, X, Y, glow) in pixels, whose shadows are cast now."""
        img = self.img.copy()
        glow = np.zeros((self.H, self.W), bool)
        items = list(self.items)
        for k, (line, s, X, Y, g) in enumerate(things):
            self.shadow(img, s, X, Y)
            items.append([line, 10000 + k, s, X, Y, False, False, (X, Y - 5)])
            if g is not None and g.on.any(): items.append([line + 0.1, 10000 + k, g, X, Y, True, False, None])
        if paint: paint(img, glow)
        total = self.day * day + np.array(ambient, np.float32)
        for (x, y, r, c) in self.lamps:
            if lamps <= 0: break
            f = np.clip(1 - np.hypot(self.xx - x, self.yy - y) / r, 0, 1) ** 1.5
            total = total + f[..., None] * (c * lamps)
        light = np.minimum(total, 1.0 + 0.16 * (1 - np.exp(-np.maximum(0, total - 1) / 0.4)))
        out = img * np.where(glow[..., None], 1, light)
        for (_, _, s, X, Y, shines, _, foot) in sorted(items, key=lambda i: (i[0], i[1])):
            ys, xs = np.nonzero(s.on)
            V, U = ys - s.oy + Y, xs - s.ox + X
            ok = (V >= 0) & (V < self.H) & (U >= 0) & (U < self.W)
            rgb = s.rgb[ys[ok], xs[ok]]
            if not shines: rgb = rgb * light[max(0, min(self.H - 1, foot[1])), max(0, min(self.W - 1, foot[0]))]
            out[V[ok], U[ok]] = rgb
        out += self.rays * day
        if over: over(out)
        return np.clip(out, 0, 255)


# ------------------------------------------------------------------------------------------------------------ the floor

def sign(k, u, v):
    """The four signs of the lock: a leaf, a sun, a hand's mark, a root that forks. No letter of any script."""
    d = np.hypot(u, v)
    leaf = (abs(u) / 3.1) ** 1.3 + (abs(v) / 5.0) ** 1.6
    return [0.62 < leaf < 1.15 or abs(u) < 0.6 and abs(v) < 4,
            2.9 < d < 4.4 or d < 1.4,
            abs(u) < 0.8 and -1.5 < v < 4.6 or (abs(abs(u) - 2.6) < 0.8 and 0 < v < 3.8) or (d < 3.2 and -2.8 < v < -1.0),
            abs(u) < 0.8 and v < 0.5 or (abs(abs(u) - v * 0.8) < 0.9 and 0 <= v < 4.6)][k % 4]


def slab_tone(x, y, tx, ty, plain=False):
    """A slab to a tile: lit along its top and left, dark along its other two sides, a few pits; one in nine is cracked from side to side, one in twelve is of four small ones."""
    n, kind = h(tx, ty, 11), 0.5 if plain else h(tx, ty, 12)
    t = 3.6 + (0.6 if n > 0.80 else -0.6 if n < 0.20 else 0)
    if kind < 0.085:                                                       # four small ones
        x, y = x % 8, y % 8
        if x == 7 or y == 7: return 1.6
        return t + (1.1 if y == 0 else 0.7 if x == 0 else -0.6 if x == 6 or y == 6 else 0)
    if x == 15 or y == 15: return 1.5
    if y == 0: return t + 1.3 - (x == 14)
    if x == 0: return t + 0.8
    if x == 14 or y == 14: return t - 0.8
    if kind > 0.89:                                                        # a crack: straight stretches, a turn at each
        at = [2 + int(h(tx, ty, 20 + q) * 11) for q in range(4)]
        q, f = min(2, x // 5), (x % 5) / 5
        c = at[q] + (at[q + 1] - at[q]) * f
        if abs(y - c) < 0.75: return 1.5
        if abs(y - 1 - c) < 0.75: return t + 0.9
    return t - 1.0 if h(tx * 16 + x, ty * 16 + y, 13) > 0.978 else t


def lay_floor(p, ring=()):
    """The floor of a stage's `x` tiles, where grass does not lap over it; `ring` the tiles that bear a sign, in order. Gives where each sign is."""
    signs = []
    own = (np.abs(p.img - p.plain).sum(2) < 3)
    rings = {t: k for k, t in enumerate(ring)}
    for ty, row in enumerate(p.map):
        for tx, ch in enumerate(row):
            if ch != "x": continue
            wall_n, wall_w = p.at(tx, ty - 1) == "w", p.at(tx - 1, ty) == "w"
            where = []
            for y in range(16):
                for x in range(16):
                    X, Y = tx * 16 + x, ty * 16 + y
                    if not own[Y, X] and not (wall_n and y < 6) and not (wall_w and x < 6): continue
                    t = slab_tone(x, y, tx, ty)
                    if (tx, ty) in rings:
                        k = rings[tx, ty]
                        d = min(x, y, 14 - x, 14 - y)
                        t = {0: 5.0 if y == 0 or x == 0 else 2.6, 1: 4.2, 2: 1.4 if (y == 2 or x == 2) else 4.6}.get(d, 2.8) if x < 15 and y < 15 else 1.3
                        if d >= 3:
                            if sign(k, x - 7, y - 7): t = 0.6; where.append((Y, X))
                            elif sign(k, x - 8, y - 8): t = 4.4
                    if wall_n: t -= 0.7 if y < 2 else 0                       # where wall and floor meet it is darkest
                    if wall_w: t -= 0.7 if x < 2 else 0
                    p.img[Y, X] = FLOOR[int(np.clip(round(t), 0, 7))]
                    p.stone[Y, X] = True
            if (tx, ty) in rings: signs.append(tuple(np.array(where).T))
    # the walls' own shadow over it: a block sixteen high throws ten pixels to the right and five down
    solid = np.zeros((p.H, p.W), bool)
    for ty, row in enumerate(p.map):
        for tx, ch in enumerate(row):
            if ch == "w" and "x" in row: solid[ty * 16:ty * 16 + 16, tx * 16:tx * 16 + 16] = True
            elif ch == "w" and ty + 1 < len(p.map) and "x" in p.map[ty + 1]: solid[ty * 16:ty * 16 + 16, tx * 16:tx * 16 + 16] = True
    sh = np.zeros_like(solid)
    for z in range(1, 17): sh |= shifted(solid, int(round(z * 0.6)), int(round(z * 0.32)))
    inside = np.zeros_like(solid)
    for ty, row in enumerate(p.map):
        for tx, ch in enumerate(row):
            if ch == "x" or ch == "^" and "x" in row[:tx] and "x" in row[tx:] or ch == "^" and "w" in row[:tx] and "w" in row[tx:]: inside[ty * 16:ty * 16 + 16, tx * 16:tx * 16 + 16] = True
    m = sh & inside & ~solid
    for tone, q in ((SHADE_PLUM, m & p.stone), (SHADE_GREEN, m & ~p.stone)): p.img[q] = p.img[q] * 0.58 + tone * 0.42
    return signs


def front(p, y, x0, x1, stair):
    """The front of the floor, a tile high, on row y from tile x0 to x1, and the stair before it: three tiles, as deep as the front is high."""
    tiles = {(x, y) for x in range(x0, x1 + 1)}
    for (x, _) in tiles:
        s = lh.paint_wall(WALL, tiles, x, y)
        for v in range(16):
            for u in range(16):
                c = s.get(u, v)
                if c is not None: p.img[y * 16 + v, x * 16 + u] = c
                p.stone[y * 16 + v, x * 16 + u] = True
        for u in range(16):                                                 # the lip of the floor over it: a coping, and the shade under it
            X = x * 16 + u
            joint = (X + 5) % 12 == 0
            for v, t in ((-5, 2.0), (-4, 6.2), (-3, 5.2), (-2, 5.0), (-1, 5.8), (0, 1.0), (1, 1.6)): p.img[y * 16 + v, X] = LAV[int(np.clip(round(t - (2.4 if joint and -5 < v < 0 else 0)), 0, 7))]
            p.stone[y * 16 - 8:y * 16, X] = True
            for v in (-8, -7, -6): p.img[y * 16 + v, X] = FLOOR[int(np.clip(round(slab_tone(X % 16, 16 + v, X // 16, y - 1)), 0, 7))]
    a, b = stair
    for X in range(a * 16 - 4, b * 16 + 20):
        cheek = X < a * 16 or X >= b * 16 + 16
        for v in range(-4, 33):
            Y = y * 16 + v
            if cheek:                                                        # the low walls at its sides, falling with it
                u = X - (a * 16 - 4) if X < a * 16 else X - (b * 16 + 16)
                t = [5.6, 5.0, 4.6, 2.2][u] if v < 28 else [3.4, 3.0, 2.6, 1.6][u]
                if v == 28: t = 6.4
                if v % 9 == 8 and v < 28: t -= 2
                p.img[Y, X] = LAV[int(np.clip(round(t), 0, 7))]
            else:
                if v < 0: continue
                k, q = v // 8, v % 8                                          # four steps: a tread that takes the light, and its front
                t = [6.0, 5.2, 4.9, 4.9, 2.6, 3.2, 3.2, 1.6][q] - k * 0.35 - (0.9 if X - a * 16 < 3 + q * 0.4 and q < 4 else 0)
                if (X + k * 7) % 17 == 0 and q in (1, 2, 3): t -= 1.4
                p.img[Y, X] = FLOOR[int(np.clip(round(t), 0, 7))]
            p.stone[Y, X] = True
    for X in range(a * 16 - 3, b * 16 + 26):                                    # its own shade on the grass
        for d, q in ((0, 0.55), (1, 0.55), (2, 0.35), (3, 0.35)):
            Y = y * 16 + 33 + d
            if X > a * 16 - 3 + d: p.img[Y, X] = p.img[Y, X] * (1 - q) + SHADE_GREEN * q
    for v in range(0, 33):
        for d in range(6):
            X = b * 16 + 20 + d
            if p.stone[y * 16 + v, X]: p.img[y * 16 + v, X] *= 0.62
            else: p.img[y * 16 + v, X] = p.img[y * 16 + v, X] * 0.55 + SHADE_GREEN * 0.45


def walls(p, y_front):
    """Every built wall but the front's, each tile the game's own block in our stone. Their tops bear grass here and there, as the bank of a pond does."""
    tiles = {(x, y) for y, row in enumerate(p.map) for x, ch in enumerate(row) if ch == "w"}
    for (x, y) in sorted(tiles, key=lambda t: t[1]):
        if y == y_front: continue
        p.put(lh.paint_wall(WALL, {t for t in tiles if t[1] != y_front}, x, y), x, y, line=y * 16 + 16, shade=False, foot=(x * 16 + 8, y * 16 + 22))
    return tiles


# ------------------------------------------------------------------------------------------------------------ what stands: a top, a front, a side in the shade

def block(c, x0, x1, y, deep, high, tones=LAV, mid=4.2, lip=True, joint=0, seed=0):
    """
    A squared stone. Its top, `deep` up the screen, is the lightest of it and has a pale line all round; its front, `high`, is two tones down and darkens toward
    its foot; its right edge is turned from the light. `mid` is the tone of its top.
    """
    top = (c.x >= x0) & (c.x < x1) & (c.y >= y - high - deep) & (c.y < y - high)
    face = (c.x >= x0) & (c.x < x1) & (c.y >= y - high) & (c.y < y)
    c.lay(top, mid + 0.6 - 0.9 * np.clip((c.x - x0) / max(1, x1 - x0) - 0.55, 0, 1), tones, 0)
    c.lay(face, mid - 1.5 - 0.9 * np.clip((c.y - y + high) / max(1, high), 0, 1), tones, 0)
    if lip:
        c.tone[top & ((c.y < y - high - deep + 1) | (c.x < x0 + 1))] = min(len(tones) - 1, mid + 2.2)
        c.tone[top & (c.y >= y - high - 1)] = min(len(tones) - 1, mid + 1.8)
        c.tone[top & (c.x >= x1 - 1)] = mid + 0.6
    c.tone[face & (c.y < y - high + 1)] = mid - 2.8
    c.tone[face & (c.x < x0 + 1)] = mid - 0.4
    c.tone[face & (c.x >= x1 - 2)] = mid - 2.7
    c.tone[face & (c.y >= y - 1)] = 0.6
    for k in range(joint):
        x = np.round(x0 + (x1 - x0) * (k + 1) / (joint + 1))
        c.tone[(np.abs(c.x - x) < 0.5) & (top | face)] = mid - 2.6
        c.tone[(np.abs(c.x - x - 1) < 0.5) & (top | face)] += 0.7
    return top, face


def turf(c, top, seed=0, share=1.0, hang=4, slope=0.0):
    """
    The owner's grass come up over the top of a stone, as it does over the bank of a pond: its own tones in its own small strokes, darker where the top falls away
    (`slope`), and a lip of blades hanging over the front with their shade under them.
    """
    ys, xs = np.nonzero(top)
    if len(ys) == 0: return
    n = field(c.u + 160, c.v + 160, 7.0, seed + 3)
    m = top & (n > 1 - share if share < 1 else True)
    v = specks(c.u + 1100, c.v + 1100, seed + 4)
    t = np.where(v > 0.80, 5, np.where(v < 0.28, 3, 4))
    if slope:
        L = c.lit(m, 1.0)
        t = t - np.where(L < 0.62 - slope * 0.1, 1, 0) - np.where(L < 0.34 - slope * 0.1, 1, 0)
    c.lay(m, np.clip(t, 1, 6), GRASS, 0)
    for x in range(c.W):
        col = np.nonzero(m[:, x])[0]
        if len(col) == 0: continue
        low = col[-1]
        k = int(h(x, seed, 5) * hang) + (1 if x % 3 else 2)
        for d in range(k + 1):
            y = low + d
            if y < c.H and c.ramp[y, x] >= 0: c.tone[y, x], c.ramp[y, x], c.shine[y, x] = (3.4 if d == 0 else 2.6 if d < k else 1.4), c.of(GRASS), False
        for d in (1, 2):
            y = low + k + d
            if y < c.H and c.ramp[y, x] >= 0 and c.ramp[y, x] != c.of(GRASS): c.tone[y, x] -= 1.7 if d == 1 else 0.9
        c.tone[col[0], x] = 5.4 if x % 2 else 4.4


def column(high=30, grass=False, seed=0, broken=False, k=0):
    """A column on one tile: a square base, a shaft with one of the lock's signs, and a cap whose top is framed."""
    c = Canvas(40, 84, 20, 72)
    block(c, -8, 8, 0, 13, 4)
    y = -6
    shaft = (np.abs(c.x + 0.5) < 6) & (c.y >= y - high) & (c.y < y)
    u = c.x + 0.5
    c.lay(shaft, np.select([u < -4.5, u < -3, u < 2, u < 4], [5.4, 4.6, 3.8, 3.0], 2.0) - 0.8 * np.clip((c.y - y + 6) / 6, 0, 1), LAV, 0)
    c.tone[c.on & (c.y >= y) & (c.y < y + 2) & (np.abs(c.x + 1.5) < 7)] -= 1.6
    for v in range(-7, 8):
        for q in range(-5, 6):
            if sign(k, q, v * 0.9) and shaft[c.oy + y - high // 2 + v, c.ox + q]: c.dot(q, y - high / 2 + v, 1.0); c.tone[c.oy + y - high // 2 + v + 1, c.ox + q + 1] += 0.0
    if broken:
        top = (np.abs(c.x + 0.5) < 6) & (c.y >= y - high - 9) & (c.y < y - high + (specks(c.x + 50, c.x * 0 + 2, seed, 2) - 0.5) * 5)
        c.lay(top, 5.0 - (specks(c.x + 50, c.y + 90, seed + 2, 2) > 0.6) * 1.6, LAV, 0); c.edge(top, 2.0, 6.4)
        if grass: turf(c, top, seed)
        return c.done()[0]
    top, _ = block(c, -9, 9, y - high + 2, 14, 5, mid=4.6)
    c.tone[shaft & (c.y < y - high + 5) & (c.y >= y - high + 2)] = 1.0                           # the cap's shade on the shaft
    inner = top & (np.abs(c.x + 0.5) < 6) & (c.y > y - high - 14) & (c.y < y - high - 5)
    c.tone[inner] = 4.0
    c.tone[inner & ((c.y < y - high - 12) | (c.x < -5))] = 2.6
    if grass: turf(c, top, seed)
    return c.done()[0]


def keeper(near=1.0):
    """
    A lamp keeper, the owner's choice: two tiles by two. A hooded figure on a block, a lamp in both its hands that burns; in the dark of its hood two small lights
    come on as somebody comes near (`near`). Its hood is widest and lightest above, its shoulders take the light, and its side away from it is three tones down.
    """
    c = Canvas(72, 96, 36, 84)
    top, _ = block(c, -16, 16, 0, 23, 8, mid=4.0)
    for k in range(-5, 6):                                                 # signs along the block
        for d in range(3 if k % 2 == 0 else 1): c.dot(k * 2.6, -5 + d + (k % 2 != 0), 1.0)
    c.tone[c.disc(3, -13.4, 15, 5.4) & top] -= 1.7                              # its shade on the block
    robe = c.shape([(-11, -13), (-13.6, -21), (-13.4, -31), (-9, -40), (9, -40), (13.4, -31), (13.6, -21), (11, -13), (3, -10.6), (-3, -10.6)])
    u = c.x
    c.lay(robe, np.select([u < -10, u < -6.5, u < -3, u < 3, u < 6.5, u < 10], [5.0, 3.8, 4.6, 3.4, 3.0, 2.2], 1.6) - 0.9 * (c.y > -13.4), LAV, 0, edge=(0.8, 4.6))
    for s in (-1, 1):                                                      # sleeves, from the shoulder in to the lamp
        sl = c.shape(moved([(6, -39), (13, -37), (16, -30), (13, -22), (6, -18.6), (2.6, -22.6), (6.6, -27), (6.4, -33)], flip=s < 0))
        t = (4.9 if s < 0 else 3.5) + 1.7 * np.clip((-30 - c.y) / 8, -0.8, 1) - 0.8 * np.clip((c.x * s - 10) / 5, 0, 1) * (s > 0)
        c.lay(sl, tidy(np.clip(t, 0, 7), sl, 4), LAV, 3, 1.6, edge=(1.0, 6.4))
        c.lay(c.shape(moved([(2.4, -23.4), (6.2, -24.2), (6.4, -18.8), (3.4, -18.4)], flip=s < 0)), 1.0, LAV, 0)
    hood = c.shape([(-3, -72), (3, -73), (8, -69), (13, -60), (15, -49), (13, -40), (7, -35), (0, -33.5), (-7, -35), (-13, -40), (-15, -49), (-12.5, -61), (-8, -68)])
    s_ = c.lit(hood, 1.0)
    t = 4.2 + 2.6 * (s_ - 0.62) + 0.8 * np.clip((-56 - c.y) / 14, -1, 1) - 1.3 * np.clip((c.x - 2) / 9, 0, 1)
    c.lay(hood, tidy(np.clip(t, 0, 7), hood, 7), LAV, 5, 2.0, edge=(0.8, 6.6))
    for pts in ([(-2, -70), (-7, -61), (-10.6, -50)], [(4, -69), (8.6, -60), (11.4, -50)]): c.line(pts, by=-1.2, only=hood & ~rim(hood))
    hole = c.shape([(0, -58), (6, -55), (9, -48), (7.6, -40), (3.6, -36), (-3.6, -36), (-7.6, -40), (-9, -48), (-6, -55)])
    lip = (cv2.dilate(hole.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0) & hood & ~hole
    c.tone[lip] = np.where((c.x < 3) & (c.y < -42), 7, 4.4)[lip]
    c.lay(hole, 0.0, LAV, 0)
    face = c.shape([(-4.6, -45), (0, -47), (4.6, -45), (4.4, -40), (0, -36.6), (-4.4, -40)]) & hole
    c.lay(face, 1.2 + (c.y > -41) * 0.9, LAV, 0)
    c.dot(0, -42, 3.2); c.dot(0, -41, 3.4); c.dot(-1, -38.6, 0.4); c.dot(0, -38.6, 0.4); c.dot(1, -38.6, 0.4)
    for s in (-1, 1):
        if near > 0.05:
            for (dx, dy, q) in ((0, 0, 4), (1, 0, 5), (0, -1, 3), (1, -1, 4)): c.dot(s * 3 + (dx if s > 0 else -dx), -44 + dy, q * near, GLOW, True)
        else: c.dot(s * 3, -44, 0.0); c.dot(s * 4, -44, 0.0)
    ring_ = c.disc(0, -27, 2.6, 2.0) & ~c.disc(0, -27, 1.3, 0.9); c.lay(ring_, np.where(c.x < 0, 4, 2), COPPER, 1)
    cage = c.shape([(-4, -25), (4, -25), (5.2, -20), (4.2, -14.5), (-4.2, -14.5), (-5.2, -20)]); c.lay(cage, 1.4, COPPER, 4, 1.8, edge=(0.4, 3))
    inner = c.shape([(-2.8, -23.6), (2.8, -23.6), (3.8, -20), (3, -16), (-3, -16), (-3.8, -20)])
    c.lay(inner, 5.2 - 2.4 * np.hypot(c.x / 3.6, (c.y + 19) / 4.4), GLOW, 0, shine=True)
    for x in (-2, 2): c.lay((np.abs(c.x - x) < 0.5) & cage & (c.y > -24), 1.8, COPPER, 0)
    c.lay((np.abs(c.y + 25) < 0.6) & (np.abs(c.x) < 4.5), 4.2, COPPER, 0); c.lay((np.abs(c.y + 14.4) < 0.6) & (np.abs(c.x) < 4.5), 3, COPPER, 0)
    return c.done()


def altar(lit=1.0):
    """Five tiles by two: one step, and on it one great stone with a dish cut into its top, where something is to be laid. Three signs of the lock are cut in its front."""
    c = Canvas(110, 90, 55, 70)
    top, _ = block(c, -40, 40, 0, 30, 6, mid=3.4, joint=4)
    shade = (c.x >= -21) & (c.x < 35) & (c.y >= -26) & (c.y < -6) & top; c.tone[shade] -= 1.5                    # the stone's shadow on the step, down and to the right
    top, face = block(c, -24, 24, -10, 19, 17, mid=4.6)
    for k, x in enumerate((-16, 0, 16)):
        m = (np.abs(c.x - x + 0.5) < 7.4) & (c.y >= -25.5) & (c.y < -11.5) & face
        c.tone[m] = 2.6
        c.tone[m & (c.y < -24.5)] = 1.0; c.tone[m & (c.x < x - 7)] = 1.2; c.tone[m & (c.y >= -12.5)] = 4.6
        for v in range(-5, 6):
            for u in range(-5, 6):
                if sign((1, 0, 2)[k], u, v): c.dot(x + u - 1, -19 + v, 0.6)
                elif sign((1, 0, 2)[k], u - 1, v - 1): c.dot(x + u - 1, -19 + v, 4.4)
    c.lay(c.disc(0, -36.5, 10.6, 7.2), 6.7 - 0.8 * (c.x + c.y + 36 > 4), LAV, 0); c.lay(c.disc(0.2, -36, 8.8, 5.8), 0.8, LAV, 0)
    w = c.disc(0.2, -35, 7.8, 4.4)
    if lit > 0.2: c.lay(w, 1.4 + 2.4 * lit * (1 - np.hypot(c.x / 9, (c.y + 34) / 5)) + (c.y < -36) * 0.7, GLOW, 0, shine=True)
    else: c.lay(w, 1.4, LAV, 0)
    return c.done()


def signs_lit(p, levels):
    """Light in the signs of the lock: `levels` how bright each is. For Glade.frame's `paint`."""
    def paint(img, glow):
        for where, a in zip(p.signs, levels):
            if a < 0.05: continue
            img[where] = np.array(GLOW[1]) * (1 - a) + np.array(GLOW[4]) * a
            glow[where] = True
    return paint


# ------------------------------------------------------------------------------------------------------------ the temple itself

RING = [(x, 10) for x in range(13, 20)] + [(19, y) for y in range(11, 17)] + [(x, 16) for x in range(18, 12, -1)] + [(13, y) for y in range(15, 10, -1)]
HOME = (int(16.5 * TILE), int(14.6 * TILE))                                  # where the boss sleeps: its foot, in pixels


def temple(near=1.0, lit=1.0):
    """Thirteen tiles by thirteen, laid by hand: a wall on three sides, a stair on the fourth, an altar between two keepers, two columns, the lock, and nothing else."""
    p = Glade()
    p.signs = lay_floor(p, RING)
    front(p, 19, 9, 23, (15, 17))
    walls(p, 19)
    (a, ag), (k, kg) = altar(lit), keeper(near)
    p.group((a, 16.5, 8.0, ag), (k, 13.0, 8.0, kg), (k, 20.0, 8.0, kg))
    p.put(column(k=0), 11.5, 18)
    p.put(column(k=1, grass=True, seed=1), 21.5, 18)
    for x in (13.0, 20.0): p.lamp(x, 8.4, 5.4, (0.42, 1.02, 0.92), 0.75)
    p.lamp(16.5, 7.4, 3.6, (0.42, 1.02, 0.92), 0.5)
    return p.ready()
