# The Singing Geode (milestone 20; second round, after the owner chose it: "improve art even more ... super nice and unique mechanics"). A hollow stone as large as a hall, lined with
# crystal, its floor in bands as a cut agate is. One shaft of daylight comes down into it, on a clear crystal grey with dust.
#
# Struck, the dust falls, and the daylight is taken apart: a red ray, a green and a blue, each to a great crystal in a socket. Those turn when they are struck, and send their ray where
# they face. The rays are light and behave as light does: they go straight until something stops them (a wall, a crystal, whoever stands in the way), and where two cross, their colours add
# up, on the floor too: red and green are gold. The stone egg in the middle has three dark windows, one for each. When all three have their light, it is white again, and the egg opens.
#
#   python3 -I tools/mockups/wonder_geode.py out-folder [film]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
from crystals import GLOWS, HUES, ROCKY, cluster, shards, turner  # noqa: E402
from brush import Canvas, tidy  # noqa: E402
import masonry as M  # noqa: E402

LONG = 32.0
PRISM = (160.0, 140.0)
EGG = (352.0, 262.0)
GREAT = {"red": (420.0, 96.0), "green": (540.0, 210.0), "deep": (290.0, 370.0)}
LIGHT = {"red": (255, 66, 52), "green": (70, 235, 78), "deep": (48, 84, 236)}
SEVEN = ["violet", "rose", "blue", "aqua", "gold", "jade"]
to = lambda a, b: float(np.arctan2(b[1] - a[1], b[0] - a[0]))
LET = 5.6                                                                       # when the light goes through the clear one
HOME = {c: to(GREAT[c], EGG) for c in GREAT}
D = np.pi / 180
TURNS = {"red": [(0, 14 * D), (11.0, 14 * D), (11.7, HOME["red"])], "green": [(0, -72 * D), (16.9, -72 * D), (17.7, HOME["green"] - 2 * np.pi if HOME["green"] > 0 else HOME["green"])], "deep": [(0, -158 * D), (20.3, -158 * D), (20.9, -108 * D), (21.5, -108 * D), (22.1, HOME["deep"])]}
PATH = [(0, (336, 440)), (1.8, (336, 366)), (4.9, (181, 158)), (7.9, (181, 158)), (8.9, (262, 136)), (10.4, (401, 113)), (12.4, (401, 113)), (13.5, (452, 194)), (15.0, (452, 194)), (16.3, (520, 226)), (18.1, (520, 226)), (19.8, (400, 346)), (20.0, (311, 382)), (22.6, (311, 382)), (24.4, (352, 318)), (60, (352, 318))]
PATH[11:13] = [(19.2, (430, 330)), (20.0, (311, 382))]
SWINGS = [(5.3, -1), (10.8, 1), (16.7, 1), (20.1, -1), (21.3, -1)]
OPENS = 23.0
STONE = ramp("#12141f", "#1f2433", "#323a4c", "#4b5666", "#6b7783", "#93a0a4", "#c3cdc8")
PANES = {"red": (10, -47, 5.4), "green": (18, -25, 5.6), "deep": (-14, -29, 6.4)}


def egg(open_=0.0, lit=()):
    """
    The egg: a great stone that stands on the floor, half as high again as somebody, its crown lit and its foot in the dark, in bands that go round it level as an agate's do. It is cracked
    down the middle and has three round windows of crystal, each in a ring of pale stone. Its halves slide apart. Gives the two.
    """
    out = []
    for side in (-1, 1):
        c = Canvas(128, 104, 64, 86)
        gap = round(26 * open_)
        X, Y = c.x - side * gap, c.y
        seam = 2.0 * np.sin(Y * 0.55) + 1.6 * np.sin(Y * 0.23 + 1)
        v = (Y + 31) / np.where(Y + 31 < 0, 37.0, 33.0); w = 31.0 + 1.5 * (Y + 31) / 33
        dome = (np.abs(X) / w) ** 2.1 + np.abs(v) ** 2.2 < 1
        half = dome & ((X * side) > seam * side)
        nx, ny = X / w, v; nz = np.sqrt(np.clip(1 - nx * nx - ny * ny, 0, 1))
        L = 2.5 + 2.9 * (-0.52 * nx - 0.70 * ny + 0.30 * nz)                              # a round thing, lit from up and to the left
        u = Y - 11.0 * np.sqrt(np.clip(1 - nx * nx, 0, 1)) + 1.6 * np.sin(X * 0.21) + 1.2 * np.sin(X * 0.47 + 2)       # level bands seen from above: each sags in the middle
        band = np.floor(u / 8.0).astype(int)
        L = L + np.choose(np.mod(band, 4), [0.0, -0.7, 0.15, -0.35]) + 0.55 * (np.mod(u, 8.0) < 1.0)
        c.lay(half, tidy(np.clip(L, 0.2, 6), half, 6), STONE, 0)
        c.tone[half & (Y > -6)] -= 0.8; c.tone[half & ~shifted(half, 0, -1) & (Y > -8)] = 0.0
        for name, (px, py, r) in PANES.items():
            if (px > 0) != (side > 0): continue
            d = np.hypot(X - px, (Y - py) * 1.06)
            m = half & (d < r + 2.4); c.lay(m, 5.4 - 1.5 * ((X - px) + (Y - py) > 1), STONE, 0); c.lay(half & (d < r + 0.6), 0.4, STONE, 0)
            m = half & (d < r); on = name in lit
            t = 1.4 + 1.2 * ((X - px) + (Y - py) < -1.5) - 0.5 * ((X - px) + (Y - py) > 4) if not on else 5.0 - 0.34 * d
            c.lay(m, t, HUES[name], 0); c.shine[m] = on
            for q in ((-2, -2), (-3, -1), (-1, -3)): c.dot(px + side * gap + q[0], py + q[1], 4.4 if not on else 6.4)
        edge = half & ((X * side) < seam * side + 3.2)
        c.ramp[edge] = c.of(HUES["violet"]); white = open_ > 0.02 or len(lit) == 3
        c.tone[edge] = np.where((X * side) < seam * side + 1.4, 5.6, 4.0)[edge] if white else np.where((X * side) < seam * side + 1.4, 0.4, 1.8)[edge]; c.shine[edge] = white
        for k in (0, 1, 4, 6):                                                          # lumps of the rock it grew on, round its foot
            a = (k + 0.5) / 7 * np.pi; bx, by = np.cos(a) * 31, np.sin(a) * 6 - 4
            if (bx > 0) != (side > 0) or open_ > 0: continue
            m = np.hypot((c.x - bx) / (6 + 2 * h(k, 5)), (c.y - by) / 4.4) < 1; c.lay(m, 3.2 - 0.32 * (c.y - by) - 0.12 * (c.x - bx), STONE, 0)
        out.append(c.done())
    return out


def bowls():
    """The two halves rolled over, hollow side up: a grey rind, a pale line, bands of blue and violet, and in the hollow points of crystal, each a facet with a tone of its own."""
    out = []
    for side in (-1, 1):
        c = Canvas(84, 68, 42, 48)
        X, Y = c.x, c.y + 18
        r = np.hypot(X / 29.0, Y / 21.0) + 0.05 * np.sin(np.arctan2(Y, X) * 5 + side) + 0.03 * np.sin(np.arctan2(Y, X) * 9 + 2 * side)
        side_ = (np.hypot(X / 29.0, (Y - 9) / 21.0) + 0.04 * np.sin(np.arctan2(Y, X) * 7) < 1) | (r < 1)
        c.lay(side_, 1.6 - 0.06 * Y - 0.03 * X, STONE, 0); c.tone[side_ & ~shifted(side_, 0, -1)] = 0.2
        c.lay(r < 1, 5.2 - 0.8 * (X + Y > 8), STONE, 0); c.lay(r < 0.90, 2.0, HUES["violet"], 0)
        cells = [(h(k, 1, 7 + side) * 64 - 32, h(k, 2, 7 + side) * 48 - 24) for k in range(90)]
        d = np.stack([np.hypot(X - a, (Y - b) * 1.25) for a, b in cells]); q = np.argmin(d, 0); o = np.sort(d, 0)
        face = np.array([h(k, 3, 7) for k in range(90)])[q]; sun = np.array([(-a * 0.02 - b * 0.03) for a, b in cells])[q]
        for lo, hi, hue, tt in ((0.0, 0.46, "violet", 1.7), (0.46, 0.68, "violet", 2.9), (0.68, 0.80, "blue", 3.6), (0.80, 0.90, "aqua", 4.4)):
            m = (r >= lo) & (r < hi)
            c.ramp[m] = c.of(HUES[hue]); c.tone[m] = (tt + (face - 0.5) * 2.6 - sun * (1 - r) * 2.2 - 0.5 + 0.9 * ((o[1] - o[0]) < 0.9) * (face > 0.5))[m]
        c.tone[(r < 0.72) & (d.min(0) < 0.9) & (face > 0.45)] = 6.4; c.shine[r < 0.90] = True
        out.append(c.done())
    return out


class Geode(Place):
    def __init__(self):
        super().__init__("geode")
        keep = list(GREAT.values()) + [PRISM]
        self.items = [i for i in self.items if min(np.hypot(i[3] - a, i[4] - b) for a, b in keep) > 34 and np.hypot(i[3] - EGG[0], i[4] - EGG[1]) > 66]
        self.bands()
        n = 0; self.lining = []
        for y in range(2, self.th - 3):
            for x in range(2, self.tw - 2):
                if self.map[y][x] != ";": continue
                wall = lambda i, j: self.map[y + j][x + i] == "%"
                near = sum(wall(i, j) for i in (-1, 0, 1) for j in (-1, 0, 1))
                X, Y = x * 16 + 3 + 10 * h(x, y, 8), y * 16 + 14
                if near < 1 or min(np.hypot(X - a, (Y - b) * 1.2) for a, b in keep) < 40 or abs(x - 21) < 3 and y > 20: continue
                back = wall(0, -1)                                                 # those along the far wall stand tall, those at the near side low, so that they hide nothing
                if h(x, y, 77) > (0.90 if back else 0.78 if near >= 2 else 0.30): continue
                a = np.arctan2(y - 14, x - 21); hue = SEVEN[(int((a + np.pi) / (2 * np.pi) * 6 + 0.5 + (h(x, y, 5) - 0.5) * 1.1)) % 6]
                size = 0.62 + 0.46 * h(x, y, 6) ** 1.6 if back else 0.46 + 0.30 * h(x, y, 6)
                small = h(x, y, 7) > (0.86 if back else 0.55) or near < 2
                make = (lambda q: shards(hue, n, q)) if small else (lambda q: cluster(hue, n + 9, size, q, 5 if back else 4))
                s, _ = make(0.12); self.put(s, X / 16, Y / 16); self.lining.append((X, Y, *make(0.62)))
                if n % 2 == 0: self.light(X, Y - 6, 3.0, GLOWS[hue], 0.34)
                n += 1
        for q in range(60):
            X, Y = 130 + 420 * h(q, 1, 21), 110 + 260 * h(q, 2, 21)
            if n > 400 or self.map[int(Y // 16)][int(X // 16)] != ";" or min(np.hypot(X - a, (Y - b) * 1.2) for a, b in keep) < 46 or np.hypot(X - EGG[0], (Y - EGG[1]) * 1.3) < 62 or np.hypot(X - 336, (Y - 400) / 3) < 34 or any(np.hypot(X - a, Y - b) < 44 for a, b, *_ in self.lining): continue
            hue = SEVEN[int(h(q, 3, 21) * 6)]; s, _ = shards(hue, q, 0.12); self.put(s, X / 16, Y / 16); self.lining.append((X, Y, *shards(hue, q, 0.62)))
        for (x, y, r, a) in ((352, 268, 9, 0.66), (230, 220, 9, 0.50), (450, 290, 8, 0.50), (250, 320, 8, 0.45), (460, 170, 8, 0.45), (330, 130, 8, 0.40)): self.light(x, y, r, (0.62, 0.60, 0.98), a, see=False)
        self.lamps = len(self.lights)
        self.stone[:] = True
        self.eggs = {q: egg(q / 12, ("red", "green", "deep")) for q in range(13)}
        self.shut = [egg(0, w) for w in ((), ("red",), ("red", "green"), ("red", "green", "deep"), ("green",), ("red", "deep"))]
        self.bowls, self.box, self.turned = bowls(), M.coffer(False), {}
        self.dusty = cluster("clear", 4, 1.10, 0.0, 6); self.clean = [cluster("clear", 4, 1.10, q, 6) for q in (0.3, 0.55)]
        for s in [self.dusty[0]]: s.rgb[s.on] = s.rgb[s.on] * 0.30 + np.array([92, 86, 84]) * (0.35 + 0.5 * (s.rgb[s.on].mean(1, keepdims=True) / 255))
        self.still()

    def bands(self):
        """The floor: bands that follow the wall round, as in a stone cut through, in quiet colours, over the ground's own pebbles."""
        floor = self.area(self.at_(";"))
        d = cv2.distanceTransform(floor.astype(np.uint8), cv2.DIST_L2, 5)
        X, Y = self.xx.astype(np.float32), self.yy.astype(np.float32)
        u = d + 26 * (field(X, Y, 60, 3) - 0.5) + 9 * (field(X, Y, 22, 4) - 0.5)
        cuts = [0, 16, 19, 34, 46, 49, 68, 82, 85, 102, 122, 125, 150, 400]
        cols = hexed("#4a5268", "#626a88", "#404662", "#524a70", "#6e6490", "#443e64", "#3e5268", "#58718a", "#404864", "#544a72", "#726696", "#484066", "#4e5876")
        lum = self.img.mean(2, keepdims=True); own = np.clip(lum / max(1.0, float(lum[floor].mean())), 0.55, 1.5)
        self.img[floor] = (cols[np.clip(np.searchsorted(cuts, u, "right") - 1, 0, 12)] * own ** 0.8)[floor]

    def great(self, name, angle, lit):
        k = (name, int(round(angle / D / 6)) % 60, int(round(np.clip(lit, 0, 1) * 4)))
        if k not in self.turned: self.turned[k] = turner(name, k[1] * 6 * D, k[2] / 4 * 0.8)
        return self.turned[k]

    def goes(self, a, angle, far, who, skip):
        """How far a ray gets from `a`: to a wall, a great crystal, the egg, or somebody. Gives where it ends, and at what."""
        dx, dy = np.cos(angle), np.sin(angle)
        for s in np.arange(12.0, far, 2.0):
            x, y = a[0] + dx * s, a[1] + dy * s
            if self.blocks[int(np.clip(y // 16, 0, self.th - 1)), int(np.clip(x // 16, 0, self.tw - 1))]: return (x, y), "wall"
            if np.hypot((x - EGG[0]) / 30, (y - EGG[1] + 6) / 17) < 1: return (x, y), "egg"
            if np.hypot(x - who[0], (y - who[1] + 2) * 1.4) < 7: return (x, y), "who"
            for n, q in GREAT.items():
                if n != skip and np.hypot(x - q[0], (y - q[1]) * 1.5) < 9: return (q[0], q[1]), n
        return (a[0] + dx * far, a[1] + dy * far), None


def hexed(*c): return np.array([hexc(q) for q in c], np.float32)


def rays(p, t):
    """Every ray there is at `t`: (its colour, from, to, what stops it)."""
    if t < LET: return []
    out, who = [], along(t, *PATH)
    for c, q in GREAT.items():
        gone = (t - LET) * 700
        a, what = p.goes(PRISM, to(PRISM, q), gone, who, None)
        out.append((c, PRISM, a, what))
        if what == c:
            b, w2 = p.goes(q, key(t, *TURNS[c]), max(13, gone - np.hypot(q[0] - PRISM[0], q[1] - PRISM[1])), who, c)
            out.append((c, q, b, w2))
    return out


def film_frame(p, t, w=480, high=270):
    x, y, f = walker(t, PATH, SWINGS)
    now = rays(p, t)
    fed = {c: np.mean([any(r[0] == c and r[3] == c for r in rays(p, t - q)) for q in (0, 0.05, 0.1)]) for c in GREAT} if t > LET else dict.fromkeys(GREAT, 0.0)
    seen = {c: any(r[0] == c and r[3] == "egg" for r in now) or t > OPENS for c in GREAT}
    op = key(t, (OPENS, 0.0), (OPENS + 1.6, 1.0))
    let = key(t, (LET - 0.1, 0.0), (LET + 0.4, 1.0))
    cx = key(t, (0, 320.0), (3.0, 262.0), (7.4, 270.0), (10.0, 360.0), (15.0, 390.0), (18.0, 380.0), (20.0, 330.0), (22.4, 340.0), (24.0, 352.0))
    cy = key(t, (0, 300.0), (4.0, 170.0), (7.4, 176.0), (10.0, 170.0), (15.0, 190.0), (18.0, 220.0), (20.0, 268.0), (22.4, 256.0), (24.0, 232.0))
    shake = sum(2.2 * max(0, 1 - (t - a - 0.2) / 0.2) for a, _ in SWINGS if t >= a + 0.2) + (1.5 * (1 - op) if 0 < op < 1 else 0)
    x0, y0 = int(cx - w / 2 + shake * np.sin(t * 90)), int(cy - high / 2 + shake * np.cos(t * 71))
    x0, y0 = int(np.clip(x0, 0, p.W - w)), int(np.clip(y0, 0, p.H - high))
    things, lamps = [], [(x, y - 6, 4.8, WARM, 0.55), (PRISM[0], PRISM[1] + 6, 6.5, (0.92, 1.0, 1.10), 0.62 + 0.10 * let)]
    s, g = p.dusty if let < 0.4 else p.clean[1 if let > 0.8 else 0]
    things.append((PRISM[1], s, *PRISM, g if let >= 0.4 else None, True))
    for c, q in GREAT.items():
        s, g = p.great(c, key(t, *TURNS[c]), fed[c] * (0.86 + 0.14 * np.sin(t * 3 + q[0])) + 0.1)
        things.append((q[1], s, *q, g if fed[c] > 0.2 else None, True))
        if fed[c] > 0: lamps.append((q[0], q[1] + 2, 6.0, tuple(np.array(LIGHT[c]) / 200), 0.62 * fed[c]))
    X, Y = EGG
    if op <= 0:
        who = tuple(c for c in GREAT if seen[c]); n = {(): 0, ("red",): 1, ("red", "green"): 2, ("red", "green", "deep"): 3, ("green",): 4, ("red", "deep"): 5}.get(who, 0)
        (a, ag), (b, bg) = p.shut[n]
    else: (a, ag), (b, bg) = p.eggs[int(round(op * 12))]
    if op > 0.2: things.append((Y - 4, p.box[0], X, Y - 6, p.box[1], False, 1.0, 0.72))
    if op < 0.62: things += [(Y, a, X, Y, ag, True), (Y + 0.1, b, X, Y, bg, op > 0)]
    else:
        for q, side in ((0, -1), (1, 1)): things.append((Y + 0.1 * q, p.bowls[q][0], X + side * (31 + 9 * (op - 0.62) / 0.38), Y + 2, p.bowls[q][1], True, 1.0, 0.80))
    things.append((y + 1, f, x, y, None, True))
    if op > 0: lamps.append((X, Y + 4, 9.0, (1.0, 0.95, 1.12), 0.62 * op))
    wave = lambda a, b: float(np.clip((t - OPENS - 0.5) * 230 - np.hypot(a - X, (b - Y) * 1.2), 0, 60) / 60)                # and then every crystal in the hall, outward from the egg
    for (a, b, s, g) in p.lining:
        k = wave(a, b)
        if k > 0.05: things.append((b + 0.05, s, a, b, g if k > 0.6 else None, False, min(1.0, k), 0.86))
    levels = {k: 1.0 + 0.55 * wave(p.lights[k][0], p.lights[k][1]) for k in range(p.lamps)}

    def air(v):
        shaft(v, PRISM[0], PRISM[1] + 3, 21, 190, (86, 94, 96), 0.95, 0.30, 3)
        ground = 0.30 + 0.70 * v.img.mean(2, keepdims=True) / 84.0 * (0.6 + 0.4 * v.img / np.maximum(v.img.mean(2, keepdims=True), 1))
        sum_ = np.zeros_like(v.out); thread = np.zeros_like(v.out)
        fade = 1 - 0.55 * op
        clear = np.clip(np.hypot(v.xx - PRISM[0], v.yy - PRISM[1]) / 46, 0.12, 1)[..., None]
        body = (np.hypot((v.xx - X) / 32, (v.yy - Y + 31) / 36) < 1) & (op < 0.6); clear = np.where(body[..., None], 0.18, clear)
        for (c, a, b, what) in now:
            L = np.hypot(b[0] - a[0], b[1] - a[1])
            if L < 2: continue
            ux, uy = (b[0] - a[0]) / L, (b[1] - a[1]) / L
            col = np.array(LIGHT[c], np.float32)
            s = (v.xx - a[0]) * ux + (v.yy - a[1]) * uy; d = np.abs((v.xx - a[0]) * uy - (v.yy - a[1]) * ux)
            along_ = np.clip(1 - np.maximum(np.maximum(-s, s - L), 0) / 12, 0, 1)
            sum_ += ((np.floor(np.clip(1.15 - d / 10, 0, 1) * 4) / 4 * 0.27 + np.clip(1 - d / 46, 0, 1) ** 2 * 0.16) * along_)[..., None] * col            # on the floor under it
            yy = v.yy + 21                                                            # and the ray itself, at the height of a hand
            s = (v.xx - a[0]) * ux + (yy - a[1]) * uy; d = np.abs((v.xx - a[0]) * uy - (yy - a[1]) * ux); on = (s >= 4) & (s <= L)
            pul = 0.90 + 0.10 * np.sin(s * 0.30 - t * 14)
            thread += (np.select([on & (d < 1.1), on & (d < 2.4), on & (d < 5.0)], [1.0, 0.46, 0.15], 0.0) * pul)[..., None] * col * 1.05
            for q in range(int(L // 16)):
                z = (h(q, 1, 3) + t * (0.5 + 0.6 * h(q, 2, 3))) % 1 * L; o = (h(q, 3, 3) - 0.5) * 9
                add(v, a[0] + ux * z - uy * o, a[1] - 21 + uy * z + ux * o, col, 0.55)
            if what in ("wall", "who"):                                                  # where it is stopped, it lies on what stops it
                e = np.hypot(v.xx - b[0], (v.yy - b[1] + 21) * 1.0); thread += (np.clip(1 - e / 7, 0, 1) ** 1.5 * (0.9 + 0.1 * np.sin(t * 20)))[..., None] * col * 0.9
        r_, g_ = sum_[..., 0], sum_[..., 1]; both = np.clip(np.minimum(r_, g_) / 46, 0, 1)[..., None]                    # to the eye, two lights that add up are more than each
        sum_ = sum_ * (1 + 1.1 * both)
        v.out += np.minimum(sum_, 255) * ground * fade * clear + np.minimum(thread, 255) * fade
        for a, side in SWINGS:                                                        # a strike rings: a circle goes out, and chips fly
            q = t - a - 0.2
            if 0 <= q < 0.7:
                c = "clear" if a < 6 else "red" if a < 12 else "green" if a < 18 else "deep"
                X_, Y_ = PRISM if c == "clear" else GREAT[c]
                r = np.hypot(v.xx - X_, (v.yy - Y_ + 14) * 1.2); v.out += (np.clip(1 - np.abs(r - 8 - q * 90) / 2.0, 0, 1) * (1 - q / 0.7))[..., None] * np.asarray(HUES[c][4]) * 0.55
                for k in range(22):
                    an, sp = h(k, 1, int(a * 9)) * 6.28, 26 + 52 * h(k, 2, 3)
                    add(v, X_ + np.cos(an) * sp * q, Y_ - 18 + np.sin(an) * sp * q * 0.6 - 44 * q + 170 * q * q, (150, 146, 140) if c == "clear" else HUES[c][5], 0.9)
        if op > 0:
            X_, Y_ = X, Y - 24
            r = np.hypot(v.xx - X_, (v.yy - Y_) * 1.12)
            v.out += (np.floor(np.clip(1 - r / 60, 0, 1) ** 1.6 * 6) / 6 * op)[..., None] * np.array([40, 38, 48])
            u = np.clip((r - (56 + 12 * op)) / 18, 0, 1); bow = ((u > 0) & (u < 1)) * op * (0.85 + 0.15 * np.sin(t * 1.3))
            col = np.array([(255, 70, 70), (255, 160, 60), (236, 226, 80), (90, 226, 110), (70, 150, 255), (180, 100, 255)], np.float32)[np.clip(5 - np.floor(u * 6), 0, 5).astype(int)]
            v.out += bow[..., None] * col * 0.34
            motes(v, 44, 12, (X - 70, Y - 80, X + 70, Y + 30), (255, 244, 255), 16, 4, 0.9 * op)
        motes(v, 26, 8, (PRISM[0] - 40, PRISM[1] - 90, PRISM[0] + 26, PRISM[1]), (235, 240, 240), -3, 5, 0.7)
        motes(v, 40, 3, (100, 60, 580, 380), (190, 180, 255), 4, 6, 0.35 + 0.3 * op)
    im = p.picture(x0, y0, w, high, t, things, lamps, (0.16, 0.16, 0.23), levels=levels, air=air, bloom=0.24)
    return im * fades(t, LONG)


SAID = [(0.5, 4.2, "The Singing Geode", "One shaft of daylight, on a crystal grey with dust."), (6.0, 9.4, "White light is three lights", "Each goes to a crystal of its own."), (10.9, 13.0, "Struck, they turn", "And send the light where they face."), (13.4, 16.2, "It is real light", "Stand in it, and it stops."), (17.8, 19.9, "Colours add up", "Red and green make gold."), (24.4, 30.4, "All three, and it is white again", "Inside: a lantern you can set to any colour.")]

if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    p = Geode()
    save(film_frame(p, 22.7), os.path.join(out, "geode.png"), 4)
    if len(sys.argv) > 2: film(lambda t: film_frame(p, t), LONG, os.path.join(out, "geode.mp4"), said=SAID)
