# The Starwell (milestone 20; second round, after the owner chose it: "improve art even more ... super nice and unique mechanics"). A sheet of water a hand deep in a round cavern, so still
# that the lights of the roof lie in it. Every step in it rings, and the rings shine: a real wave runs over the water, a cell to three pixels.
#
# Whoever stands still wakes the one who sleeps in it, a great swimmer made of stars. She follows ripples, so whoever walks leads her. Five large stars lie dark on the bottom: each that
# she is led over wakes and comes up out of the water. When all five are up they draw together, and it is her calf that they are. The two of them go round each other, and leap. Then the
# roof has its stars again, and one of them comes down to whoever brought them together: a light that never goes out.
#
#   python3 -I tools/mockups/wonder_starwell.py out-folder [film]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403

LONG, FPS = 42.0, 24
MID = (374.0, 246.0)
SLEEP = [(470, 316), (548, 236), (476, 164), (334, 154), (238, 226)]                   # the five that lie dark
PATH = [(0, (374, 440)), (2.4, (374, 372)), (3.0, (374, 352)), (5.0, (374, 296)), (9.8, (374, 296)), (11.2, (470, 312)), (12.7, (545, 240)), (14.1, (480, 172)), (16.1, (338, 162)), (17.8, (244, 226)), (19.4, (328, 280)), (20.4, (374, 252)), (60, (374, 252))]
LAG = 1.7                                                                       # how far behind him she comes, in seconds
WOKE = [11.2 + LAG, 12.7 + LAG, 14.1 + LAG, 16.1 + LAG, 17.8 + LAG]
MEET, KNIT = 22.2, 23.8                                                           # the five draw together, and are one
LEAP, DOWN = 31.4, 33.8
UP = 34.45                                                                      # they go up to the roof
GIFT = (36.4, 38.4)
DROPS = [(0.8, 250, 200), (1.9, 470, 260), (3.4, 300, 300), (7.4, 500, 190)]
C = 3
DEEP = ramp("#03040f", "#070c22", "#0b1638", "#112a5c", "#1c4a88", "#3a8cc0", "#8fe0ee", "#f0ffff")
MIST = ramp("#0a0a26", "#141038", "#241a52", "#1c3a6a", "#256a86")
HIDE = ramp("#0b1a44", "#12306a", "#1c4c92", "#2f78b8", "#5cb0d8", "#a8e4f0", "#f2ffff")


# ------------------------------------------------------------------------------------------------------------ the way they swim

def smoothed(keys, t):
    """A place along keys (when, (x, y)), going round every one of them in a curve."""
    ts = np.array([k[0] for k in keys]); P = np.array([k[1] for k in keys], float)
    i = int(np.clip(np.searchsorted(ts, t) - 1, 0, len(ts) - 2))
    u = np.clip((t - ts[i]) / (ts[i + 1] - ts[i]), 0, 1)
    d = lambda j: (P[min(j + 1, len(P) - 1)] - P[max(j - 1, 0)]) / (ts[min(j + 1, len(ts) - 1)] - ts[max(j - 1, 0)])
    h_ = ts[i + 1] - ts[i]
    a, b, m0, m1 = P[i], P[i + 1], d(i) * h_, d(i + 1) * h_
    return (2 * u ** 3 - 3 * u ** 2 + 1) * a + (u ** 3 - 2 * u ** 2 + u) * m0 + (-2 * u ** 3 + 3 * u ** 2) * b + (u ** 3 - u ** 2) * m1


def round_(a): return MID[0] + 128 * np.cos(a), MID[1] + 6 + 66 * np.sin(a)


# round whoever stands there, the way she came, and out of the round straight into the leap; the calf half a round behind, and quicker at the end
HER = [(4.0, (120, 300)), (6.4, (190, 336)), (8.4, (280, 340)), (10.0, (372, 330))] + [(w + LAG, q) for w, q in PATH[5:10]] + [(21.2, (262, 306)), (22.8, (344, 326))] + \
      [(t, round_(np.interp(t, [24.2, 30.4], [1.25, -3.75]))) for t in np.arange(24.2, 30.5, 0.62)] + [(LEAP, (268, 292)), (DOWN, (536, 232)), (34.6, (572, 266)), (35.6, (560, 306)), (36.6, (520, 330))]
CALF = [(20.0, (520, 214)), (23.0, (470, 212)), (23.7, (430, 192))] + [(t, round_(np.interp(t, [24.4, 29.0, 31.3], [1.25 - np.pi, 1.25 - np.pi - 3.7, 1.25 - np.pi - 6.9]))) for t in np.arange(24.4, 31.4, 0.53)] + \
       [(LEAP + 0.62, (270, 322)), (DOWN + 0.25, (512, 276)), (35.0, (536, 300)), (36.6, (480, 316))]


class Way:
    """Where a nose has been, so that a body can be laid along it."""
    def __init__(self, keys, first):
        self.ts = np.arange(first, 37.5, 1 / 60)
        self.P = np.array([smoothed(keys, t) for t in self.ts])
        self.L = np.r_[0, np.cumsum(np.hypot(*np.diff(self.P, axis=0).T))]

    def at(self, t, behind):
        """The places `behind` pixels back along the way from where the nose is at `t`, and the way there."""
        now = np.interp(t, self.ts, self.L)
        s = now - np.asarray(behind, float)
        x, y = np.interp(s, self.L, self.P[:, 0]), np.interp(s, self.L, self.P[:, 1])
        s2 = s + 3
        dx, dy = np.interp(s2, self.L, self.P[:, 0]) - x, np.interp(s2, self.L, self.P[:, 1]) - y
        start = s < 0; x = np.where(start, self.P[0, 0] + s * 1.0, x); y = np.where(start, self.P[0, 1], y); dx = np.where(np.hypot(dx, dy) < 1e-3, 1, dx)
        n = np.hypot(dx, dy)
        return x, y, dx / n, dy / n, np.interp(s, self.L, self.ts)


ROUNDED = lambda s: 21.0 * np.sqrt(np.clip(1 - ((0.13 - s) / 0.18) ** 2, 0, 1))
WIDE = lambda s: np.where(np.asarray(s) < 0.13, ROUNDED(np.minimum(s, 0.13)), WIDER(s))
WIDER = lambda s: np.interp(s, [0.13, 0.20, 0.34, 0.50, 0.66, 0.80, 0.92, 1.0], [21.0, 23.5, 24, 19, 11.5, 5.8, 2.8, 2.2])


def limbs(t, side):
    """The outline of a fin and of half its tail, in the body's own measure."""
    flap = 1 + 0.16 * np.sin(t * 1.8 + 0.4)
    fin = [(0.27, 20), (0.30, 33), (0.40, 47), (0.50, 52), (0.545, 50), (0.52, 40), (0.46, 28), (0.42, 21)]
    tail = [(0.97, 2), (1.00, 9), (1.03, 19), (1.085, 28), (1.11, 27), (1.085, 18), (1.09, 9), (1.055, 2)]
    return [(s, side * w * flap) for s, w in fin], [(s, side * w) for s, w in tail]


def dots():
    """The stars she is made of: along her outline, in lines over her back, and strewn; how far from her nose, how far to a side, how bright."""
    pts = []
    for side in (-1, 1):
        for s in np.r_[-0.05, -0.048, -0.040, -0.026, -0.006, 0.02, np.linspace(0.05, 0.96, 34)]: pts.append((s, side * WIDE(s), 1.0))
        for poly in limbs(0, side):
            q = np.array(poly + poly[:1]); L = np.r_[0, np.cumsum(np.hypot(np.diff(q[:, 0]) * 150, np.diff(q[:, 1])))]
            for u in np.arange(0, L[-1], 6.0): pts.append((np.interp(u, L, q[:, 0]), np.interp(u, L, q[:, 1]), 0.9))
        for s in np.linspace(0.16, 0.62, 13): pts.append((s, side * WIDE(s) * 0.52, 0.55))
    for s in np.linspace(0.06, 0.90, 24): pts.append((s, 0.0, 0.8))
    for k in range(120):
        s = 0.10 + 0.78 * h(k, 1, 4); pts.append((s, (h(k, 2, 4) * 2 - 1) * WIDE(s) * 0.86, 0.22 + 0.5 * h(k, 3, 4) ** 2))
    return np.array(pts)


class Swimmer:
    def __init__(self, way, size):
        self.way, self.size, self.long = way, size, 156.0 * size
        self.pts = dots()

    def spine(self, t, lift=None):
        """Her back as it is seen, from the nose to the root of the tail: places on the screen, the way each points, how high each is off the water."""
        S = np.linspace(-0.05, 0.97, 150)
        x, y, dx, dy, when = self.way.at(t, S * self.long)
        z = np.zeros_like(x) if lift is None else lift(when)
        bend = 4.2 * self.size * np.sin(t * 2.4 - S * 4.2) * np.maximum(S, 0) ** 1.4
        x, y = x - dy * bend, y + dx * bend * 0.94 - z
        k = np.ones(13) / 13; pad = lambda a: np.convolve(np.r_[[a[0]] * 6, a, [a[-1]] * 6], k, "valid")
        x, y = pad(x), pad(y)
        gx, gy = -np.gradient(x), -np.gradient(y); n = np.maximum(np.hypot(gx, gy), 1e-4)
        return S, x, y, gx / n, gy / n, z

    def place(self, P, t, lift=None):
        """Where points (how far along, how far to a side) of the body are on the screen, and how high off the water. Fins and tail are stiff: they are carried by the place they grow from."""
        P = np.asarray(P, float)
        S, x, y, dx, dy, z = self.spine(t, lift)
        limb = (np.abs(P[:, 1]) > WIDE(np.clip(P[:, 0], -0.05, 1)) + 1) & (P[:, 0] < 0.7)
        root = np.where(P[:, 0] > 0.97, 0.97, np.where(limb, 0.34, P[:, 0]))
        q = lambda a: np.interp(root, S, a)
        on, w = (root - P[:, 0]) * self.long, P[:, 1] * self.size
        X, Y, U, V = q(x), q(y), q(dx), q(dy)
        return X + U * on - V * w, Y + V * on + U * w * 0.94, q(z)

    def picture(self, v, t, up=None, wet=None):
        """Lays the body down in flat tones: a lit ridge, sides that fall away, a pale throat, an eye. `up` how high each moment of its way is off the water: then only what is out of
        the water is drawn, or with `wet`, given the same, only what is still in it."""
        S, cx, cy, dx, dy, z = self.spine(t, up)
        z = z if wet is None else self.spine(t, wet)[5]
        shown = np.ones(len(S), bool) if up is None and wet is None else (z > 3) if wet is None else (z <= 3)
        if not shown.any(): return None
        x0, x1 = int(cx.min() - 60 * self.size) - v.x0, int(cx.max() + 60 * self.size) - v.x0
        y0, y1 = int(cy.min() - 60 * self.size) - v.y0, int(cy.max() + 60 * self.size) - v.y0
        x0, y0, x1, y1 = max(0, x0), max(0, y0), min(v.W, x1), min(v.H, y1)
        if x1 <= x0 or y1 <= y0: return None
        yy, xx = np.mgrid[y0:y1, x0:x1]
        X, Y = xx + v.x0, yy + v.y0
        d = (X[..., None] - cx) ** 2 + (Y[..., None] - cy) ** 2
        i = np.argmin(d, -1); s = S[i]
        side = (-(X - cx[i]) * dy[i] + (Y - cy[i]) * dx[i]) / self.size
        w = WIDE(s); u = side / np.maximum(w, 0.1)
        body = (np.abs(u) < 1) & (np.sqrt(d.min(-1)) < w * self.size * 1.15 + 1) & shown[i]
        # light from the upper left on a round back: which way is up across it
        nx, ny = -dy[i] * u, dx[i] * u
        L = 0.62 * np.sqrt(np.clip(1 - u * u, 0, 1)) - 0.5 * nx - 0.6 * ny
        T = np.select([L > 0.92, L > 0.66, L > 0.34, L > 0.02], [4.0, 3.0, 2.0, 1.0], 0.0)
        T = np.where((np.abs(side) < 1.2) & (s > 0.05) & (s < 0.94), T + 1, T)                               # the ridge of her back
        fold = (np.abs(((np.abs(u) * 5.0) % 1) - 0.5) < 0.16) & (s < 0.36) & (np.abs(u) > 0.42); T = np.where(fold, T - 1, T)       # the folds of her throat, seen at her sides
        img = tones(HIDE, np.clip(T, 0, 5)); m = body.copy()
        for sd in (-1, 1):
            for n, poly in enumerate(limbs(t, sd)):
                if not shown[int(np.argmin(np.abs(S - (0.34 if n == 0 else 0.97))))]: continue
                a, b, _ = self.place(poly, t, up)
                q = np.zeros((y1 - y0, x1 - x0), np.uint8); cv2.fillPoly(q, [np.stack([np.round(a - v.x0 - x0), np.round(b - v.y0 - y0)], 1).astype(np.int32)], 255)
                q = (q > 0) & ~body; img[q] = np.asarray(HIDE[1 if n == 0 else 2]); e = q & ~shifted(q, 0, 1); img[e] = np.asarray(HIDE[3]); m |= q
        ex, ey, _ = self.place([(0.105, -16.2), (0.105, 16.2)], t, up)
        for a, b in zip(ex, ey) if shown[int(np.argmin(np.abs(S - 0.105)))] else ():
            for q in ((0, 0), (1, 0), (0, 1), (1, 1)) if self.size > 0.8 else ((0, 0),):
                j, i_ = int(b) + q[1] - v.y0 - y0, int(a) + q[0] - v.x0 - x0
                if 0 <= j < m.shape[0] and 0 <= i_ < m.shape[1]: img[j, i_] = HIDE[6]; m[j, i_] = True
        return (slice(y0, y1), slice(x0, x1)), m, img


# ------------------------------------------------------------------------------------------------------------ the place

class Well(Place):
    def __init__(self):
        super().__init__("starwell")
        lake = self.area(self.at_("~")); self.lake = lake
        d = cv2.distanceTransform(lake.astype(np.uint8), cv2.DIST_L2, 5); self.depth = d
        self.open = lake & (d > 2.5)
        X, Y = self.xx.astype(np.float32), self.yy.astype(np.float32)
        self.band = np.exp(-(((X - MID[0]) * 0.42 + (Y - MID[1]) * 0.9 + 30 * np.sin(X / 60)) / 40) ** 2)            # the sky's own band lies across it
        # its colour: flat steps, dark in the middle, blue by the bank, and a drift of violet and teal along the band
        k = np.clip((d - 2) / 30, 0, 1)
        t = 3.3 - 2.7 * k + (field(X, Y * 1.5, 34, 4) - 0.5) * 0.9
        self.img[lake] = tones(DEEP, np.clip(t, 0.6, 4))[lake]
        cloud = (self.band * 0.86 + 0.40 * field(X, Y * 1.3, 90, 6)) * (field(X, Y * 1.2, 30, 7) * 0.7 + field(X, Y * 1.2, 12, 8) * 0.5)
        hue = field(X, Y, 70, 9)
        for lo, a, b in ((0.34, 1, 1), (0.48, 2, 3), (0.62, 2, 4)):
            m = self.open & (cloud > lo) & (d > 8); self.img[m] = np.where((hue > 0.5)[..., None], np.asarray(MIST[a]), np.asarray(MIST[b]))[m] * (0.9 if lo < 0.4 else 1.0)
        rim_ = lake & (d < 2.5); self.img[rim_] = np.asarray(DEEP[4]) * 0.8
        north = lake & shifted(~lake, 0, 1); self.img[north] = np.asarray(DEEP[6]); m = shifted(north, 0, 1) & lake; self.img[m] = np.asarray(DEEP[5])
        rng = np.random.default_rng(11)
        ys, xs = np.nonzero(self.open); pr = 0.22 + self.band[ys, xs] * 1.7; pr /= pr.sum(); N = 1700
        pick = rng.choice(len(xs), N, replace=False, p=pr)
        self.sx, self.sy = xs[pick].astype(np.float32), ys[pick].astype(np.float32)
        self.sb = rng.random(N) ** 3.4 * 0.95 + 0.10
        self.sc = np.array([(150, 220, 255), (232, 244, 255), (184, 164, 255), (140, 255, 232), (255, 226, 178)], np.float32)[rng.choice(5, N, p=[0.38, 0.30, 0.13, 0.13, 0.06])]
        # the shore: the game's own rocks and caps
        caps = [(sprite("sprites/glowcap-%d.*.png" % q), sprite("sprites/glowcap-%d-glow.*.png" % q)) for q in range(4)]
        rocks = [sprite("sprites/boulder-%d.*.png" % q) for q in range(4)]
        ferns = [sprite("sprites/fern-%d.*.png" % q) for q in range(3)]
        shore = [(x, y) for y in range(3, self.th - 3) for x in range(3, self.tw - 3) if self.map[y][x] == "," and any(self.map[y + j][x + i] == "~" for i in (-1, 0, 1) for j in (-1, 0, 1))]
        self.mirrored = []
        for n, (x, y) in enumerate(shore):
            if abs(x - 23) < 3 and y > 18: continue
            r = h(x, y, 91)
            X_, Y_ = x + 0.5, y + 0.85
            if r < 0.20:
                c, g = caps[n % 4]; self.put(c, X_, Y_, glow=g); self.light(X_ * 16, Y_ * 16 - 4, 4.4, (0.30, 0.86, 0.80), 0.50)
                if self.map[min(self.th - 1, y + 1)][x] == "~": self.mirrored.append((c, int(X_ * 16), int(Y_ * 16)))
            elif r < 0.32: self.put(rocks[n % 4], X_, Y_)
            elif r < 0.36: self.put(ferns[n % 3], X_, Y_)
        for (x, y, r, a) in ((250, 240, 11, 0.62), (374, 190, 10, 0.62), (500, 240, 11, 0.62), (374, 330, 9, 0.62)): self.light(x, y, r, (0.26, 0.48, 0.85), a, see=False)
        self.her, self.calf = Swimmer(Way(HER, 4.0), 1.0), Swimmer(Way(CALF, 20.0), 0.44)
        rng = np.random.default_rng(3)
        near = np.argsort((self.sx - 290) ** 2 + ((self.sy - 320) * 1.5) ** 2)[:900]
        self.of = rng.choice(near, len(self.her.pts), replace=False)
        self.waves(); self.still()

    def waves(self):
        """The wave over the water for the whole film: rings from every step, from drops off the roof, from who swims under it, and from two leaps."""
        hgt, w = self.H // C, self.W // C
        inn = cv2.resize(self.lake.astype(np.uint8), (w, hgt), interpolation=cv2.INTER_NEAREST) > 0
        a, b = np.zeros((hgt, w), np.float32), np.zeros((hgt, w), np.float32)
        self.film_w = np.zeros((int(LONG * FPS) + 2, hgt, w), np.float16)
        gone, last = 0.0, along(0, *PATH)
        def push(x, y, how, r=1.6):
            i, j, q = int(x / C), int(y / C), int(4 + r)
            if not (q < i < w - q and q < j < hgt - q): return
            yy, xx = np.mgrid[j - q:j + q + 1, i - q:i + q + 1]
            a[yy, xx] += how * np.exp(-((xx - x / C) ** 2 + (yy - y / C) ** 2) / r)
        soft = np.clip(cv2.distanceTransform(inn.astype(np.uint8), cv2.DIST_L2, 5) / 7, 0, 1) ** 0.25 * inn                  # its shore gives nothing back
        K = np.array([[1, 4, 1], [4, -20, 4], [1, 4, 1]], np.float32) / 6                                           # even all ways round, so that a ring is a ring
        for n in range(self.film_w.shape[0]):
            t = n / FPS
            for (when, x, y) in DROPS:
                if abs(t - when) < 0.5 / FPS: push(x, y, -1.0)
            at = along(t, *PATH); gone += np.hypot(at[0] - last[0], at[1] - last[1]); last = at
            if gone > 9: push(at[0] + (3 if int(t * 5) % 2 else -3), at[1], -0.85); gone = 0
            for who, t0, much in ((self.her, 8.4, 1.0), (self.calf, KNIT, 0.45)):
                if t0 < t < LEAP - 0.2 and n % 6 == 0:
                    x, y, _ = who.place([(0.0, 0), (1.05, 16), (1.05, -16)], t)
                    push(x[0], y[0], -0.26 * much, 3.0); push(x[1], y[1], -0.16 * much); push(x[2], y[2], -0.16 * much)
            for when, (x, y), how, r in [(WOKE[q], SLEEP[q], -0.9, 2.2) for q in range(5)] + [(LEAP, (276, 290), -0.9, 2.6), (LEAP + 0.62, (276, 320), -0.6, 2.0), (DOWN - 0.1, (544, 236), -1.2, 3.0), (DOWN + 0.3, (512, 276), -0.6, 2.0)]:
                if abs(t - when) < 0.5 / FPS: push(x, y, how, r)
            for _ in range(3): a, b = ((2 * a - b) + 0.20 * cv2.filter2D(a, cv2.CV_32F, K)) * 0.985, a; a *= soft
            self.film_w[n] = a


def risen(i, t):
    """Where one of the five is once it is awake: over its place, and then on its way to the others. Its place on the water, how high over it, how bright."""
    x, y = SLEEP[i]; u = t - WOKE[i]
    if u < 0: return x, y, 0.0, 0.0
    high = 15 * float(ease(u / 1.2)) + 1.6 * np.sin(t * 2 + i)
    k = float(ease((t - 21.0 - i * 0.10) / 1.5))
    a = i / 5 * 2 * np.pi + (t - 21) * 2.4; r = 24 * (1 - float(ease((t - MEET) / 1.4)))
    tx, ty = 470 + np.cos(a) * r, 214 + np.sin(a) * r * 0.6
    return x + (tx - x) * k, y + (ty - y) * k, high + 16 * np.sin(k * np.pi), float(ease(u / 0.4)) * (1 - float(ease((t - KNIT + 0.5) / 0.7)))


def leap(t0, t1, high):
    """How high a moment of a way is off the water in a leap from `t0` to `t1`."""
    return lambda w: high * 4 * np.clip((w - t0) / (t1 - t0), 0, 1) * (1 - np.clip((w - t0) / (t1 - t0), 0, 1))


SPARK = [(0, 0, 1.0)] + [(d * a, d * b, 0.62 / d) for d in (1, 2, 3) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))]


def film_frame(p, t, w=480, high=270):
    x, y, f = walker(t, PATH)
    x0, y0 = int(MID[0] - w / 2), int(key(t, (0, 232.0), (5.0, MID[1] - 2)) - high / 2)
    wet = p.lake[int(y), int(x)]
    H = cv2.resize(p.film_w[min(int(t * FPS), len(p.film_w) - 1)].astype(np.float32), (p.W, p.H), interpolation=cv2.INTER_CUBIC)
    gx, gy = cv2.Sobel(H, cv2.CV_32F, 1, 0, ksize=3) / 8, cv2.Sobel(H, cv2.CV_32F, 0, 1, ksize=3) / 8
    whole = f
    if wet:
        s = Sheet(f.on.shape[1], f.on.shape[0], f.ox, f.oy); s.rgb[:], s.on[:] = f.rgb, f.on
        s.on[f.oy - 3:] = False; s.oy = f.oy - 3; f = s
    come = float(ease((t - 6.6) / 2.6)); left = float(ease((t - UP) / 0.8))
    calf = float(ease((t - KNIT + 0.4) / 0.9))
    air_ = LEAP - 0.05 < t < DOWN + 1.0
    lift, lift2 = leap(LEAP, DOWN, 96.0), leap(LEAP + 0.62, DOWN + 0.25, 54.0)
    SX, SY, B = p.sx.copy(), p.sy.copy(), p.sb * (0.74 + 0.26 * np.sin(t * 1.6 + np.arange(len(p.sx)) * 1.7)) * (1 - 0.30 * come * (1 - left))
    if come > 0:                                                                    # the stars that are hers leave their places
        X, Y, W_ = p.her.place(p.her.pts, t)
        late = np.clip(come * 1.5 - (np.arange(len(X)) % 17) / 34, 0, 1); late = late * late * (3 - 2 * late)
        SX[p.of], SY[p.of] = SX[p.of] * (1 - late) + X * late, SY[p.of] * (1 - late) + Y * late
        B[p.of] = np.maximum(p.sb[p.of], 0.25) * (1 - late) + p.her.pts[:, 2] * late * (0 if air_ else 1)
        if t > UP: SX[p.of], SY[p.of], B[p.of] = p.sx[p.of], p.sy[p.of], p.sb[p.of] * float(ease((t - UP - 1.4) / 2.0))

    def paint(v):
        hers = np.zeros((v.H, v.W), bool)
        op, Hq = p.open[v.q], H[v.q]
        v.glow[op] = 0.30
        for (s, X, Y) in p.mirrored:                                                # caps on the far bank, upside down
            ys, xs = np.nonzero(s.on); up_ = s.oy - ys
            U, V = xs - s.ox + X - v.x0 + np.round(np.sin(up_ * 0.9 + t * 2) * 0.7).astype(int), Y + 6 + up_ - v.y0
            ok = (up_ > 0) & (U >= 0) & (U < v.W) & (V >= 0) & (V < v.H); ok[ok] = op[V[ok], U[ok]]; ok &= (V % 3 != 0)
            v.img[V[ok], U[ok]] = v.img[V[ok], U[ok]] * 0.5 + s.rgb[ys[ok], xs[ok]] * 0.42; v.glow[V[ok], U[ok]] = 0.5
        for i, (X, Y) in enumerate(SLEEP):                                             # those that sleep: a dark star on the bottom, like a flower that is shut
            if t > WOKE[i] + 0.1: continue
            dx, dy = v.xx - X, (v.yy - Y) * 1.15
            r, a = np.hypot(dx, dy), np.arctan2(dy, dx)
            m = op & (r < 5 + 5.5 * np.abs(np.cos(a * 2.5 + i))); near = float(np.clip(1.6 - np.hypot(x - X, y - Y) / 60, 0, 1))
            v.img[m] = np.asarray(DEEP[3 + (near > 0.6)]); e = m & ~shifted(m, 0, 1); v.img[e] = np.asarray(DEEP[5]); v.glow[m] = 0.35 + 0.5 * near
            q = op & (r < 2.4); v.img[q] = np.asarray(DEEP[5 + (np.sin(t * 2.4 + i) > 0)]); v.glow[q] = 0.8
        if come > 0.02 and left < 1:
            for who, k, l in ((p.her, come * (1 - left), lift), (p.calf, calf * (1 - left), lift2)):
                if k < 0.03: continue
                got = who.picture(v, t, wet=l if air_ else None)
                if got is None: continue
                q, m, img = got; m = m & op[q]
                if k < 1: m = m & (specks(v.xx[q], v.yy[q], 77) < k * 1.1)
                g = v.img[q]; soft = cv2.GaussianBlur(m.astype(np.float32), (0, 0), 6)[..., None] * k
                g += soft * np.array([8, 34, 56]) * op[q][..., None]; g[m] = img[m] * 0.92; v.img[q] = g
                gl = v.glow[q]; gl[m] = 0.66; v.glow[q] = gl; hers[q] |= m
        up_ = np.clip(Hq * 5.0 - 0.10, 0, 1) * op; lv = np.floor(up_ * 5 + 0.25); lv = np.where(hers, 0, lv); m = lv > 0
        v.img[m] = tones(DEEP, 2 + lv)[m]; v.glow[m] = np.maximum(v.glow[m], 0.3 + 0.7 * (lv / 5)[m])
        dn = op & (Hq < -0.05) & ~hers; v.img[dn] *= 0.72
        jx, jy = SX.astype(int).clip(0, p.W - 1), SY.astype(int).clip(0, p.H - 1)
        U, V = np.round(SX + gx[jy, jx] * 46).astype(int) - v.x0, np.round(SY + gy[jy, jx] * 46).astype(int) - v.y0
        for i in np.nonzero((U >= 2) & (U < v.W - 2) & (V >= 2) & (V < v.H - 2) & (B > 0.06))[0]:
            a, b, br = V[i], U[i], B[i]
            if not op[a, b]: continue
            v.img[a, b] = np.maximum(v.img[a, b], p.sc[i] * min(1.0, 0.35 + br)); v.glow[a, b] = max(v.glow[a, b], min(1, 0.4 + br))
            if br > 0.72:
                for da, db in ((0, 1), (0, -1), (1, 0), (-1, 0)):
                    if op[a + da, b + db]: v.img[a + da, b + db] = np.maximum(v.img[a + da, b + db], p.sc[i] * 0.42 * br); v.glow[a + da, b + db] = max(v.glow[a + da, b + db], 0.5)
        for i in range(5):                                                         # those that are up are seen in the water under them
            X, Y, z, k = risen(i, t)
            if k > 0.05:
                r = np.hypot(v.xx - X, (v.yy - Y - z) * 1.3); m = op & (r < 5); v.img[m] = np.asarray(DEEP[5]); v.glow[m] = 0.8 * k; m = op & (r < 2.4); v.img[m] = np.asarray(DEEP[7])
        if wet:
            ys, xs = np.nonzero(whole.on); r = whole.oy - 3 - ys
            U2 = xs - whole.ox + int(x) - v.x0 + np.round(np.sin(r * 0.8 + t * 3) * 0.7).astype(int); V2 = int(y) + 1 + r - v.y0
            ok = (r > 0) & (U2 >= 0) & (U2 < v.W) & (V2 >= 0) & (V2 < v.H)
            v.img[V2[ok], U2[ok]] = v.img[V2[ok], U2[ok]] * 0.45 + whole.rgb[ys[ok], xs[ok]] * np.array([0.26, 0.36, 0.55])
        if air_:                                                                    # and in a leap, their shade
            for who, l in ((p.her, lift), (p.calf, lift2)):
                got = who.picture(v, t)
                if got: q, m, _ = got; g = v.img[q]; g[m] *= np.array([0.22, 0.32, 0.55]); v.img[q] = g

    def air(v):
        motes(v, 46, 9, (130, 90, 620, 390), (120, 200, 255), 5, 7, 0.50)
        for i in range(5):
            X, Y, z, k = risen(i, t)
            if k <= 0.03: continue
            q = 1.0 + 0.25 * np.sin(t * 5 + i)
            for dx, dy, a in SPARK: add(v, X + dx, Y - z + dy, (190, 240, 255), a * k * q)
            r = np.hypot(v.xx - X, v.yy - Y + z); v.out += (np.clip(1 - r / 17, 0, 1) ** 2 * k)[..., None] * np.array([34, 66, 92])
            u = t - WOKE[i]
            if u < 0.9:
                for n in range(20): a = h(n, i, 1) * 6.28; add(v, X + np.cos(a) * u * 42, Y - 8 + np.sin(a) * u * 24 - 26 * u + 40 * u * u, (170, 235, 255), 1 - u / 0.9)
        if air_:                                                                   # the leap: they are over the water, and light runs off them
            for who, l, tt in sorted(((p.her, lift, 0), (p.calf, lift2, 1)), key=lambda q: q[2]):
                got = who.picture(v, t, l)
                if got is None: continue
                q, m, img = got
                X, Y, Z = who.place(who.pts, t, l); Y = Y + Z
                g = v.out[q]; g[m] = g[m] * 0.10 + img[m] * 1.02; v.out[q] = g
                for i in range(0, len(X), 1 if who.size > 0.8 else 4):
                    if Z[i] > 1: add(v, X[i], Y[i] - Z[i], (225, 246, 255), who.pts[i, 2] * 0.9)
                for n in range(int(90 * who.size)):                                        # drops that fall from it
                    i = int(h(n, 3, 5) * len(X)); u = (t * 1.3 + h(n, 4, 5)) % 1
                    if Z[i] > 6: yy_ = Y[i] - Z[i] + u * u * 46; add(v, X[i] - 6 * u, yy_, (120, 210, 255), 0.9 * (1 - u)); add(v, X[i] - 6 * u, yy_ + 1, (120, 210, 255), 0.5 * (1 - u))
        for when, (X, Y), much in ((LEAP + 0.05, (274, 292), 60), (DOWN - 0.05, (546, 236), 150), (DOWN + 0.3, (512, 276), 50)):
            u = t - when
            if 0 <= u < 1.2:
                for n in range(much):
                    a, sp = h(n, 5, 2) * 6.28, 30 + 95 * h(n, 6, 2); vz = 60 + 70 * h(n, 7, 2)
                    z = vz * u - 110 * u * u
                    if z > 0: add(v, X + np.cos(a) * sp * u, Y + np.sin(a) * sp * u * 0.6 - z, (170, 230, 255), 1 - u / 1.2); add(v, X + np.cos(a) * sp * u, Y + np.sin(a) * sp * u * 0.6 - z + 1, (120, 200, 255), 0.6 - u / 2)
        if UP < t < UP + 3.4:                                                         # both go up to the roof, star by star
            u = t - UP
            for who in (p.her, p.calf):
                X, Y, _ = who.place(who.pts, min(t, 36.6))
                for i in range(len(X)):
                    z = u * (24 + 60 * h(i, 1, 6)); b = max(0, 1 - u / (1.6 + 1.6 * h(i, 2, 6)))
                    add(v, X[i] + np.sin(u * 2 + i) * 3, Y[i] - z, (200, 238, 255), b * who.pts[i, 2])
        if t > GIFT[0]:                                                             # and one comes down
            u = min(1, (t - GIFT[0]) / (GIFT[1] - GIFT[0])); e = float(ease(u))
            X, Y = 374 + 60 * (1 - e) * np.cos(e * 5), 252 - 13 - 190 * (1 - e) + (1.2 * np.sin(t * 2.4) if u >= 1 else 0)
            for dx, dy, a in SPARK: add(v, X + dx * 1.0, Y + dy, (255, 244, 205), a * 1.3)
            for n in range(24): q = n / 24; e2 = float(ease(max(0, u - q * 0.16))); add(v, 374 + 60 * (1 - e2) * np.cos(e2 * 5), 252 - 13 - 190 * (1 - e2), (255, 226, 160), (1 - q) * 0.5 * (u < 1))
            r = np.hypot(v.xx - X, v.yy - Y); v.out += (np.clip(1 - r / 40, 0, 1) ** 2)[..., None] * np.array([84, 70, 38]) * (0.6 + 0.4 * u)
    lamps = [(x, y - 6, 4.8, WARM, 0.55 if not wet else 0.42)]
    if come > 0.1 and left < 1: q = p.her.place([(0.4, 0)], t); lamps.append((float(q[0][0]), float(q[1][0]), 7.0, (0.30, 0.66, 1.0), 0.55 * come * (1 - left)))
    for i in range(5):
        X, Y, z, k = risen(i, t); lamps.append((X, Y, 4.4, (0.40, 0.80, 1.05), 0.55 * k))
    if t > GIFT[0]: lamps.append((374, 250, 7.5, (1.15, 0.95, 0.62), 0.75 * float(ease((t - GIFT[0] - 0.6) / 1.4))))
    im = p.picture(x0, y0, w, high, t, [(y + 1, f, x, y, None, not wet)], lamps, (0.10, 0.11, 0.19), paint=paint, air=air, bloom=0.30)
    return im * fades(t, LONG)


SAID = [(0.5, 4.2, "The Starwell", "Water a hand deep. The lights of the roof lie in it."), (6.4, 9.6, "Stand still", "And someone wakes."), (10.6, 15.0, "She follows your ripples", "Lead her over the five that sleep."), (22.0, 27.0, "It was her calf", ""), (36.8, 41.0, "A star that stays with you", "A light that never goes out.")]

if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    p = Well()
    save(film_frame(p, 32.55), os.path.join(out, "starwell.png"), 4)
    if len(sys.argv) > 2: film(lambda t: film_frame(p, t), LONG, os.path.join(out, "starwell.mp4"), said=SAID)
