# A stage for scenes and films (22 December 2026): a cave the game painted, things standing in it, lights that can be turned up and down, and moss that
# grows over the floor tile by tile. A still is one frame of it and a film is many. What stands is lit whole by the floor at its foot, as the game lights it;
# floor and walls are lit where they are.

import json
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from stonework import *  # noqa: E402,F403

Q = 4                                      # the light is worked out for squares of so many pixels


def arrays(sheet):
    """A sheet as a small picture, its mask and where its corner lies from its origin."""
    on = sheet.on
    if not on.any(): return None
    ys, xs = np.nonzero(on.any(1))[0], np.nonzero(on.any(0))[0]
    y0, y1, x0, x1 = ys[0], ys[-1] + 1, xs[0], xs[-1] + 1
    return sheet.rgb[y0:y1, x0:x1].astype(np.float32), on[y0:y1, x0:x1], x0 - sheet.ox, y0 - sheet.oy


def sprite(name):
    """A thing of the game's own, as StageShots painted it: its sheet and what of it glows."""
    folder = os.path.join(REPO, "build", "shots", "sprites")
    def load(which):
        for f in os.listdir(folder):
            if f.startswith(which + "."):
                ox, oy = (int(v) for v in f[len(which) + 1:-4].split("."))
                a = np.asarray(Image.open(os.path.join(folder, f)).convert("RGBA"))
                s = Sheet(a.shape[1], a.shape[0], ox, oy)
                s.rgb[:], s.on[:] = a[..., :3], a[..., 3] > 128
                return s
        return None
    return load(name), load(name + "-glow")


def flipped(s):
    o = Sheet(s.on.shape[1], s.on.shape[0], s.on.shape[1] - s.ox, s.oy)
    o.rgb[:], o.on[:] = s.rgb[:, ::-1], s.on[:, ::-1]
    return o


class Set:
    def __init__(self, stage):
        base = np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", stage + ".png")).convert("RGB")).astype(float)[8:]
        self.map = open(os.path.join(HERE, "stages", stage + ".txt")).read().split()
        self.sc = Scene(len(self.map[0]), len(self.map))
        self.sc.img[:] = base[:self.sc.h, :self.sc.w]
        self.solid = {(x, y) for y, row in enumerate(self.map) for x, c in enumerate(row) if c in "ekb#"}
        self.H, self.W = self.sc.h, self.sc.w
        self.kept, self.lamps, self.shine = [], {}, []
        self.wallish = set()

    # ---- setting it ----
    def on_ground(self, tiles):
        """Those of some tiles that are ground, and not rock."""
        return {t: k for t, k in tiles.items() if t not in self.solid and 0 <= t[1] < len(self.map) and 0 <= t[0] < len(self.map[0])}

    def put(self, sheet, x, y, line=None, order=1, shadow=True, glow=None, lamp=None, on=None):
        """A thing with its foot at (x, y) in tiles; `glow` is what of it shines, with the light of `lamp`."""
        X, Y = int(round(x * TILE)), int(round(y * TILE))
        line = Y + 1 if line is None else line
        if shadow: self.sc.add(sheet, X, Y, line)
        self.kept.append((line, order, len(self.kept), arrays(sheet), X, Y, (int(on[0] * TILE), int(on[1] * TILE)) if on else (X, int(line) + 3)))
        if glow is not None and glow.on.any(): self.kept.append((line, order + 0.5, len(self.kept), arrays(glow), X, Y, lamp or True))

    def ruin(self, r):
        own = Scene(self.sc.tw, self.sc.th)
        r.add(own)
        self.sc.vox |= own.vox
        for (line, order, _, sheet, x, y) in own.things: self.kept.append((line, order, len(self.kept), arrays(sheet), x, y, None))
        self.solid |= {t for t, z in r.t.items() if z >= 14}

    def lamp(self, name, x, y, reach, colour, strength=1.0, halo_=0, see=True):
        """A light of a name, so that all of that name can be turned up and down together. `see`: it stops at walls, as a flame does and the day does not."""
        self.lamps.setdefault(name, []).append([x * TILE, y * TILE, reach, np.array(colour, np.float32) * strength, halo_, see])

    def decal(self, sheet, x=0, y=0, cast=(1, 2, 3), dark=0.82):
        """Something that lies on the floor: painted into it, with a little shade down and to the right of it."""
        ys, xs = np.nonzero(sheet.on)
        X, Y = xs - sheet.ox + x, ys - sheet.oy + y
        ok = (X >= 0) & (X < self.W) & (Y >= 0) & (Y < self.H)
        on = np.zeros((self.H, self.W), bool)
        on[Y[ok], X[ok]] = True
        for d in cast:
            sh = np.zeros_like(on)
            sh[d:, d:] = on[:-d, :-d]
            self.sc.img[sh & ~on] *= dark
        self.sc.img[Y[ok], X[ok]] = sheet.rgb[ys[ok], xs[ok]]
        self.lying = getattr(self, "lying", np.zeros((self.H, self.W), bool)) | on

    def ready(self):
        """Everything that will not change is worked out once."""
        self.floor = self.sc.img.astype(np.float32)
        self.floor[self.sc.shadow()] *= 0.66
        self.kept.sort(key=lambda t: t[:3])
        self.h_, self.w_ = self.H // Q, self.W // Q
        cy, cx = np.mgrid[0:self.h_, 0:self.w_]
        self.px, self.py = cx * Q + Q / 2, cy * Q + Q / 2
        self.block = np.zeros((self.H // TILE + 1, self.W // TILE + 1), bool)
        for (x, y) in self.solid:
            if 0 <= y < self.block.shape[0] and 0 <= x < self.block.shape[1]: self.block[y, x] = True
        self.wall = self.block[(self.py // TILE).astype(int), (self.px // TILE).astype(int)]
        self.fields = {n: sum(self.reach(x, y, r, see)[..., None] * c for (x, y, r, c, _, see) in ls) for n, ls in self.lamps.items()}
        yy, xx = np.mgrid[0:self.H, 0:self.W]
        self.xx, self.yy = xx, yy
        # the moss: how it looks everywhere, and where it comes first
        n = field(xx, yy, 7, 51) * 0.6 + field(xx, yy, 3, 52) * 0.4
        self.first = (field(xx, yy, 9, 53) * 0.55 + field(xx, yy, 3.4, 54) * 0.45).astype(np.float32)
        t = np.clip(1.6 + n * 2.6 + np.where(hashes(xx // 2 + yy % 2, yy // 2, 55) > 0.80, 0.9, 0) - np.where(field(xx + 1, yy + 2, 7, 51) * 0.6 + field(xx + 1, yy + 2, 3, 52) * 0.4 > n + 0.05, 0.9, 0), 0, 4.4)
        self.moss = np.array(MOSS)[np.round(t).astype(int).clip(0, 4)].astype(np.float32) * np.array([0.66, 0.78, 0.80], np.float32)
        self.bare = np.ones((self.H, self.W), bool)
        for (x, y) in self.solid: self.bare[y * TILE:(y + 1) * TILE, x * TILE:(x + 1) * TILE] = False
        return self

    def reach(self, lx, ly, reach, see=True):
        """How much of a light comes to each square of the floor, round what is solid; a wall takes what the floor beside it has."""
        d = np.hypot(self.px - lx, self.py - ly) / (reach * TILE)
        f = np.clip(1 - d, 0, 1) ** 1.25
        if see:
            near = d < 1
            gx, gy = (self.px // TILE).astype(int), (self.py // TILE).astype(int)
            for k in range(1, 22):
                t = k / 22
                sx = np.clip((lx + (self.px - lx) * t) // TILE, 0, self.block.shape[1] - 1).astype(int)
                sy = np.clip((ly + (self.py - ly) * t) // TILE, 0, self.block.shape[0] - 1).astype(int)
                f[near & self.block[sy, sx] & ~((sx == gx) & (sy == gy))] = 0
        f = f.astype(np.float32)
        spread = np.where(self.wall, 0, f)
        kernel = np.array([[0, 1, 0], [1, 1, 1], [0, 1, 0]], np.uint8)
        for _ in range(5): spread = np.maximum(spread, 0.9 * cv2.dilate(spread, kernel))
        return cv2.blur(np.where(self.wall, spread, f), (3, 3))

    # ---- a frame ----
    def frame(self, things=(), levels=None, lights=(), ambient=(0.13, 0.13, 0.21), moss=None, bloom=0.0, paint=None, over=None, gain=1.0):
        """
        One picture. `things`: (line, sheet, x, y, foot or None, glow) in pixels. `levels`: how bright each lamp is. `lights`: more of them, (x, y, reach, colour, strength).
        `moss`: how grown each tile is. `paint` may draw on the floor before the light, giving (picture, what shines); `over` on the finished picture.
        """
        levels = levels or {}
        img = self.floor.copy()
        glow = np.zeros((self.H, self.W), bool)
        if moss is not None:
            g = cv2.resize(moss.astype(np.float32), (self.W, self.H), interpolation=cv2.INTER_LINEAR)
            grown = g * 1.25 - 0.12 - self.first * 0.9
            on = (grown > 0) & self.bare
            img[on] = self.moss[on]
            rim = on & (grown < 0.07)
            img[rim] = img[rim] * 0.62
            top = on & ~np.roll(on, 1, axis=0)
            img[top] = np.array(MOSS[3], np.float32) * 0.96
            if bloom > 0: self.flowers(img, on, bloom)
        if paint: paint(img, glow)
        total = np.empty((self.h_, self.w_, 3), np.float32)
        total[:] = np.array(ambient, np.float32)
        for name, f in self.fields.items():
            a = levels.get(name, 1.0)
            if a > 0: total += f * a
        for (x, y, r, c, a) in lights:
            if a > 0: total += self.reach(x, y, r, see=False)[..., None] * (np.array(c, np.float32) * a)
        light = cv2.resize(cv2.blur(total, (3, 3)), (self.W, self.H), interpolation=cv2.INTER_LINEAR)
        most = light.max(axis=2, keepdims=True)
        light *= np.where(most > 0.9, (0.9 + 0.34 * (1 - np.exp(-(most - 0.9) / 0.5))) / np.maximum(most, 1e-6), 1) * gain
        tone = light.copy()
        tone[glow] = 1
        items = list(self.kept)
        for k, (line, sheet, x, y, foot, g) in enumerate(things):
            items.append((line, 2, 10000 + k, arrays(sheet), int(x), int(y), foot))
            if g is not None and g.on.any(): items.append((line, 2.5, 10000 + k, arrays(g), int(x), int(y), True))
        items.sort(key=lambda t: t[:3])
        for (_, _, _, a, x, y, foot) in items:
            if a is None: continue
            rgb, on, dx, dy = a
            x0, y0 = x + dx, y + dy
            u0, v0, u1, v1 = max(0, x0), max(0, y0), min(self.W, x0 + on.shape[1]), min(self.H, y0 + on.shape[0])
            if u0 >= u1 or v0 >= v1: continue
            s, q = (slice(v0, v1), slice(u0, u1)), (slice(v0 - y0, v1 - y0), slice(u0 - x0, u1 - x0))
            m = on[q]
            lit_ = foot is True or isinstance(foot, str)
            if isinstance(foot, str) and levels.get(foot, 1.0) < 0.15: lit_, foot = False, (x, y + 3)
            img[s][m] = rgb[q][m]
            if lit_: tone[s][m] = 1
            elif foot is not None: tone[s][m] = light[max(0, min(self.H - 1, foot[1])), max(0, min(self.W - 1, foot[0]))]
            else: tone[s][m] = light[s][m]
        img *= tone
        for name, ls in self.lamps.items():
            a = levels.get(name, 1.0)
            for (x, y, _, c, up_, _) in ls:
                if up_ and a > 0.05: self.halo(img, x, y - up_, 24, c, 0.17 * a)
        if over: over(img)
        return img

    def halo(self, img, x, y, r, colour, strength):
        x0, x1, y0, y1 = max(0, int(x - r)), min(self.W, int(x + r) + 1), max(0, int(y - r)), min(self.H, int(y + r) + 1)
        if x0 >= x1 or y0 >= y1: return
        d = np.clip(1 - np.hypot(self.xx[y0:y1, x0:x1] - x, self.yy[y0:y1, x0:x1] - y) / r, 0, 1) ** 2
        img[y0:y1, x0:x1] += (d * strength * 255)[..., None] * np.array(colour, np.float32)

    def flowers(self, img, on, bloom):
        """Flowers in drifts, of one colour or two to a drift: most small, some large."""
        if not hasattr(self, "beds"):
            self.beds = []
            for i in range(2600):
                x, y = int(h(i, 1, 57) * (self.W - 8)) + 4, int(h(i, 2, 57) * (self.H - 8)) + 4
                if noise(x, y, 26, 58) > 0.40 + 0.3 * h(i, 5, 57): self.beds.append((x, y, h(i, 3, 57), i, int(noise(x + 300, y, 40, 59) * 6 + h(i, 6, 57) * 1.4) % 4))
            self.beds.sort(key=lambda b: b[1])
        for (x, y, first, i, kind) in self.beds:
            if first > bloom or not on[y, x]: continue
            tone = [ramp("#c05a8c", "#ff9cc0", "#fff0f4"), ramp("#a8a0e0", "#f0ecff", "#ffffff"), ramp("#d89a2c", "#ffd95a", "#fff8c8"), ramp("#7a5ac8", "#b48cf0", "#efe2ff")][kind]
            big = first < bloom * 0.6 and i % 3 != 0
            img[y + (3 if big else 2), x] = MOSS[0]; img[y + (3 if big else 2), x + 1] = MOSS[0]
            for (dx, dy, t) in ((0, -1, 2), (-1, 0, 2), (1, 0, 1), (0, 1, 0)) + (((-1, -1, 1), (1, -1, 1), (0, -2, 2), (-2, 0, 1), (2, 0, 0), (0, 2, 0), (-1, 1, 0), (1, 1, 0)) if big else ()): img[y + dy, x + dx] = tone[t]
            img[y, x] = GOLD[3]


def crack_open(seed=0, wide=11):
    """The floor before something breaks up through it."""
    s = Sheet(48, 36, 24, 20)
    for n, (dx, dy) in enumerate([(1, 0.1), (-1, 0.25), (0.6, -0.7), (-0.7, -0.6), (0.5, 0.8), (-0.55, 0.75)]):
        for t in range(wide):
            x, y = int(dx * t + np.sin(t * 0.9 + n + seed) * 1.3), int(dy * t * 0.8)
            s.put(x, y, hexc("#101c22")); s.put(x, y + 1, JADE[4])
    return s


def thorn(high=26, seed=0, stone=JADE):
    """A root that has broken up through a flag of the floor: its hole, the flag in pieces, and the root standing up out of it. One tile."""
    from mother import BARK, strands
    m = Model(56, 64, 28, 50, depth=0.9)
    hole = m.material([hexc("#0c1418")] * 7, plain)
    m.solid(drum(0, -8, 0, 0.6, 7), hole, 0.6)
    for k in range(6):
        a = k / 6 * 2 * np.pi + seed
        x, y = np.cos(a) * 8.4, -8 + np.sin(a) * 7.4
        q = m.material(stone, plain, lift=(h(k, seed, 4) - 0.5))
        m.solid(turn(box(x, y, 0, 3 + h(k, seed, 1) * 2, 5.5, 4), x, y, a + 1.2), q, 5.5)
    if high > 2:
        bark = m.material(BARK, strands(seed), moss=0.25, seed=seed, contrast=3.1)
        side = 1 if seed % 2 else -1
        m.tube([(0, -8, -2, 5.0), (side * 1.5, -8, high * 0.35, 4.2), (-side * 1.6, -7, high * 0.7, 2.8), (side * 3.4, -6, high, 0.8)], bark)
        if high > 14:
            m.tube([(side * 1.0, -8, high * 0.4, 2.2), (side * 6, -6, high * 0.58, 1.4), (side * 8.5, -5, high * 0.8, 0.6)], bark)
            m.tube([(-side * 1.2, -8, high * 0.55, 1.8), (-side * 5, -7, high * 0.72, 1.1), (-side * 6.5, -6, high * 0.92, 0.5)], bark)
    m.fill(-5, 6, -11, -3, 0, int(high))
    return m.paint(MOSS)[0]


def bough(pts, thick, seed=0, size=(260, 200), claw=True, moss=0.34):
    """A great root as it lies over floor and wall, a tile thick and forking to its ends: through places of the screen, (x, y, thickness)."""
    from mother import BARK, strands
    m = Model(size[0], size[1], 0, 0, depth=1.0)
    bark = m.material(BARK, strands(seed), moss=moss, seed=seed, contrast=3.2)
    path = m.tube([(x, y, 3, r * thick / 2) for (x, y, r) in pts], bark)
    a, b = path[-6], path[-1]
    d = np.array([b[0] - a[0], b[1] - a[1]]); d = d / max(1e-6, np.linalg.norm(d))
    p = np.array([-d[1], d[0]])
    if claw:
        for k, w in enumerate((-1, 0.1, 1.1)):
            e = np.array([b[0], b[1]])
            q1, q2 = e + d * 7 + p * w * 6, e + d * (15 - abs(w) * 3) + p * w * 10
            m.tube([(e[0], e[1], 3, b[3] * 0.95), (q1[0], q1[1], 2.6, b[3] * 0.62), (q2[0], q2[1], 1.6, 0.7)], bark)
    for k in range(2):
        q = path[int(len(path) * (0.35 + 0.3 * k))]
        s = 1 if (k + seed) % 2 else -1
        m.tube([(q[0], q[1], 3, q[3] * 0.6), (q[0] + s * 8 + d[0] * 6, q[1] + 9, 2, q[3] * 0.4), (q[0] + s * 13 + d[0] * 13, q[1] + 15, 1, 0.7)], bark)
    return m.paint(MOSS)[0]


def risen_root(high=26, seed=0, stone=JADE):
    """The same in the third round's manner (flora.py): the hole, the flag in pieces round it, and an orange root standing up out of it with its ends hooked."""
    from flora import BARKY, Canvas, bark, moved, sprout
    c = Canvas(56, 64, 28, 50)
    c.lay(c.disc(0, -7, 9, 6), 0, ramp("#0c1418", "#16262a"), 0, edge=None)
    side = 1 if seed % 2 else -1
    def flag(k):
        a = k / 7 * 2 * np.pi + seed
        x, y, r = np.cos(a) * 9.6, -7 + np.sin(a) * 6.6, 3.2 + h(k, seed, 1) * 1.8
        m = c.shape([(x - r, y - r * 0.5, "c"), (x + r * 0.3, y - r * 0.9, "c"), (x + r, y - r * 0.1, "c"), (x + r * 0.4, y + r * 0.7, "c"), (x - r * 0.7, y + r * 0.6, "c")])
        c.lay(m, 4.4 + (h(k, seed, 2) - 0.5) * 1.4 - 0.5 * side, stone, 2, 1.4, edge=(1.0, 5.6))
    for k in range(7):
        if np.sin(k / 7 * 2 * np.pi + seed) < 0.2: flag(k)
    if high > 2:
        q = high / 28.0
        if high > 12:
            bark(c, [(side * 1.0, -9, 5.0), (side * 7 * q, -17 * q - 6, 4.0), (side * 12 * q, -21 * q - 8, 2.6), (side * 11 * q, -28 * q - 6, 1.2)], BARKY, seed + 3, 3.2, 2.4, 2, 1.2, (0.5, 2.4), grain=0.6)
            bark(c, [(-side * 1.4, -8, 4.4), (-side * 7 * q, -12 * q - 5, 3.2), (-side * 11 * q, -19 * q - 5, 2.0), (-side * 9.4 * q, -23 * q - 5, 1.0)], BARKY, seed + 4, 3.2, 2.4, 2, 1.2, (0.5, 2.4), grain=0.6)
        bark(c, [(0, -5, 9.5), (side * 1.6, -5 - high * 0.34, 7.6), (-side * 2.2, -5 - high * 0.70, 5.0), (side * 1.4, -5 - high * 1.0, 2.6), (side * 5.0, -5 - high * 1.10, 1.0)], BARKY, seed, 3.5, 2.5, 3, 1.4, (0.5, 2.4))
        if high > 20: sprout(c, -side * 3, -6 - high * 0.66)
    for k in range(7):
        if np.sin(k / 7 * 2 * np.pi + seed) >= 0.2: flag(k)
    s, _ = c.done()
    s.space = [(-5, 6, -11, -3, 0, int(high))]
    return s
