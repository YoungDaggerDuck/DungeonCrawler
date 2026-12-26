# The Starwell (milestone 20; third round: "Should give better items - maybe a spell ... better art for the whales, and better water physics/ripple effect. See core keeper. And better whale
# 2.5 (almost 3d) look! Especially when jumping"). A sheet of water in a round cavern, so still that the lights of the roof lie in it. The water is a real one (water.py) and she is a round
# body (whale.py).
#
# Whoever stands still wakes the one who sleeps far down in it. She follows ripples, so whoever walks leads her. Five large stars lie dark on the bottom: each that she is led over wakes and
# comes up out of the water. When all five are up they draw together, and it is her calf that they are. The two go round each other, and leap over whoever brought them together. Then a star
# comes down from the roof: it is a spell, and it calls her (spells.py).
#
#   python3 -I tools/mockups/wonder_starwell.py out-folder [film]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
import water as W  # noqa: E402
import whale as Wh  # noqa: E402

LONG, FPS = 40.0, 24
MID = (374.0, 246.0)
SLEEP = [(470, 316), (548, 236), (476, 164), (334, 154), (238, 226)]                   # the five that lie dark
PATH = [(0, (374, 440)), (2.4, (374, 372)), (3.0, (374, 352)), (5.0, (374, 296)), (9.8, (374, 296)), (11.2, (470, 312)), (12.7, (545, 240)), (14.1, (480, 172)), (16.1, (338, 162)), (17.8, (244, 226)), (19.4, (328, 280)), (20.4, (374, 262)), (60, (374, 262))]
LAG = 1.7                                                                       # how far behind him she comes, in seconds
WOKE = [11.2 + LAG, 12.7 + LAG, 14.1 + LAG, 16.1 + LAG, 17.8 + LAG]
MEET, KNIT = 22.2, 23.8                                                           # the five draw together, and are one
LEAP, DOWN = 31.4, 33.9
LEAP2, DOWN2 = 32.0, 34.0
UP = 35.6                                                                       # they go up to the roof
GIFT = (36.0, 37.8)
DROPS = [(0.8, 250, 200), (1.9, 470, 260), (3.4, 300, 300), (6.0, 500, 190), (7.6, 270, 180)]
DEEP = ramp("#03050f", "#060b20", "#0a1431", "#10264f", "#1a427a", "#3580b4", "#86d4ea", "#f0ffff")
MIST = ramp("#0a0a26", "#120f34", "#1f1848", "#18325e", "#1f5874")
LINES = ramp("#0a1a2c", "#3a7fae", "#8fd6ee", "#f4ffff")


# ------------------------------------------------------------------------------------------------------------ the way they swim

def smoothed(keys, t):
    """A place along keys (when, (...)), going round every one of them in a curve."""
    ts = np.array([k[0] for k in keys]); P = np.array([k[1] for k in keys], float)
    i = int(np.clip(np.searchsorted(ts, t) - 1, 0, len(ts) - 2))
    u = np.clip((t - ts[i]) / (ts[i + 1] - ts[i]), 0, 1)
    d = lambda j: (P[min(j + 1, len(P) - 1)] - P[max(j - 1, 0)]) / (ts[min(j + 1, len(ts) - 1)] - ts[max(j - 1, 0)])
    h_ = ts[i + 1] - ts[i]
    a, b, m0, m1 = P[i], P[i + 1], d(i) * h_, d(i + 1) * h_
    return (2 * u ** 3 - 3 * u ** 2 + 1) * a + (u ** 3 - 2 * u ** 2 + u) * m0 + (-2 * u ** 3 + 3 * u ** 2) * b + (u ** 3 - u ** 2) * m1


def round_(a): return MID[0] + 132 * np.cos(a), MID[1] + 10 + 68 * np.sin(a)


HER = [(3.0, (150, 330)), (5.0, (190, 344)), (7.2, (262, 342)), (9.0, (340, 334)), (10.2, (392, 330))] + [(w + LAG, q) for w, q in PATH[5:10]] + [(21.2, (262, 306)), (22.8, (344, 330))] + \
      [(t, round_(np.interp(t, [24.2, 30.4], [1.25, -3.75]))) for t in np.arange(24.2, 30.5, 0.62)] + [(LEAP, (262, 300)), (DOWN, (528, 246)), (34.8, (566, 262)), (36.0, (560, 306)), (37.2, (500, 330))]
HER_Z = [(3.0, -130), (5.6, -86), (7.6, -46), (9.4, -27), (28.0, -27), (29.8, -36), (LEAP - 0.55, -58), (LEAP, 0), (DOWN, 0), (DOWN + 0.45, -60), (36.0, -70), (38.0, -90)]
CALF = [(20.0, (520, 214)), (23.0, (470, 212)), (23.7, (430, 192))] + [(t, round_(np.interp(t, [24.4, 29.0, 31.3], [1.25 - np.pi, 1.25 - np.pi - 3.7, 1.25 - np.pi - 6.9]))) for t in np.arange(24.4, 31.4, 0.53)] + \
       [(LEAP2, (292, 336)), (DOWN2, (474, 306)), (34.9, (520, 312)), (36.2, (540, 320)), (37.4, (480, 326))]
CALF_Z = [(20.0, -14), (30.4, -14), (LEAP2 - 0.4, -26), (LEAP2, 0), (DOWN2, 0), (DOWN2 + 0.35, -30), (36.0, -50), (38.0, -60)]


class Swimmer:
    """One of the two: the way its nose goes, in three directions, and how it is turned over there."""
    def __init__(self, keys, zs, first, whale, leap, high, turn, wrung=1.0):
        self.whale, self.leap, self.wrung = whale, leap, wrung
        self.ts = np.arange(first, 38.0, 1 / 60)
        P = np.array([smoothed(keys, t) for t in self.ts]); z = np.array([smoothed([(a, (b,)) for a, b in zs], t)[0] for t in self.ts])
        u = (self.ts - leap[0]) / (leap[1] - leap[0]); air = (u > 0) & (u < 1); z = np.where(air, high * 4 * u * (1 - u), np.minimum(z, 0))
        g = np.exp(-(np.arange(-9, 10) / 4.0) ** 2); g /= g.sum(); z = np.convolve(np.pad(z, 9, "edge"), g, "valid")
        self.P = np.stack([P[:, 0], P[:, 1] / Wh.FLAT, z], 1)
        d = np.diff(self.P, axis=0); self.L = np.r_[0, np.cumsum(np.linalg.norm(d, axis=1))]
        a = np.unwrap(np.arctan2(np.gradient(self.P[:, 1]), np.gradient(self.P[:, 0]))); bend = np.gradient(a) * 60                      # she leans into a turn
        bend = np.convolve(np.pad(np.clip(bend, -1.6, 1.6), 20, "edge"), np.ones(41) / 41, "valid")
        self.roll = -0.42 * bend * (~((self.ts > leap[0] - 0.5) & (self.ts < leap[1] + 0.5))) + np.array([key(t, *turn) for t in self.ts])
        self.roll = np.convolve(np.pad(self.roll, 9, "edge"), g, "valid")

    def spine(self, t):
        now = np.interp(t, self.ts, self.L)
        def f(S):
            s = now - np.asarray(S) * self.whale.long
            q = np.stack([np.interp(s, self.L, self.P[:, i]) for i in range(3)], 1); back = np.minimum(s, 0)[:, None]; q = q + back * np.array([1.0, 0, 0])
            k = np.ones(15) / 15; q = np.stack([np.convolve(np.pad(q[:, i], 7, mode="reflect", reflect_type="odd"), k, "valid") for i in range(3)], 1)      # her back is stiff
            q[:, 2] += 2.2 * self.whale.k * np.sin(t * 2.6 - np.asarray(S) * 4.0) * np.clip(np.asarray(S), 0, None) ** 1.3 * (q[:, 2] < 0)                          # a whale beats up and down
            return q
        return f

    def turned(self, t):
        now = np.interp(t, self.ts, self.L)
        out = float(ease((t - self.leap[0]) / 0.6) * (1 - ease((t - self.leap[1] - 0.2) / 0.5)))                # in the air her tail turns less than her head: she is wrung a little
        return lambda S: np.interp(now - np.asarray(S) * self.whale.long * 0.7, self.L, self.roll) * (1 - 0.88 * out * np.clip(np.asarray(S), 0, 1) ** 1.2 * self.wrung)

    def picture(self, t):
        a, b = self.leap; out = float(ease((t - a) / 0.6) * (1 - ease((t - b + 0.2) / 0.5)))
        return self.whale.draw(self.spine(t), self.turned(t), t, 1.0 + 0.75 * out, -0.30 * np.sin(t * 2.6 - 3.6), 0.55 * out, 0.0, 1.25 * out * self.wrung)

    def nose(self, t): return np.array([np.interp(t, self.ts, self.P[:, i]) for i in range(3)])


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
        self.bank()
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
        self.her = Swimmer(HER, HER_Z, 3.0, Wh.Whale(172.0), (LEAP, DOWN), 118.0, [(0, 0.0), (LEAP - 0.3, 0.0), (LEAP + 0.7, -1.25), (LEAP + 1.7, -1.6), (DOWN + 0.4, -0.9), (DOWN + 1.2, 0.0)])
        self.calf = Swimmer(CALF, CALF_Z, 20.0, Wh.Whale(80.0, 2), (LEAP2, DOWN2), 62.0, [(0, 0.0), (LEAP2, 0.0), (LEAP2 + 0.8, 1.0), (DOWN2 - 0.2, 4.6), (DOWN2 + 0.4, 6.28), (40, 6.28)], 0.0)
        self.near = np.argsort((self.sx - 290) ** 2 + ((self.sy - 320) * 1.5) ** 2)
        n = lambda t, q: (q.nose(t)[0], q.nose(t)[1] * Wh.FLAT)
        self.thrown = []
        for k in range(6): self.thrown.append(W.Splash(LEAP - 0.04 + k * 0.10, *n(LEAP, self.her), 26 - 2 * k, 118 - 9 * k, 40, 30 + k, (22, -4), (14, 8)))
        for k in range(4): self.thrown.append(W.Splash(LEAP2 - 0.03 + k * 0.09, *n(LEAP2, self.calf), 11, 84, 26, 50 + k, (14, -2), (7, 4)))
        self.thrown += [W.Jets(DOWN - 0.02, *n(DOWN, self.her), 26, 13, 188, 92, 60, (12, 0), (20, 11)), W.Jets(DOWN + 0.14, *n(DOWN + 0.1, self.her), 17, 11, 142, 60, 61, (8, 0), (17, 9)), W.Splash(DOWN, *n(DOWN, self.her), 90, 170, 100, 63, (10, 0), (20, 11)), W.Jets(DOWN2, *n(DOWN2, self.calf), 15, 9, 112, 50, 62, (8, 0), (9, 5)),
                        W.Jets(LEAP - 0.03, *n(LEAP, self.her), 15, 9, 104, 44, 64, (16, -3), (15, 8)), W.Jets(LEAP2 - 0.02, *n(LEAP2, self.calf), 10, 7, 72, 28, 65, (10, -2), (7, 4))]
        self.waves(); self.still()

    def bank(self):
        """The rock going on down under the water: a course of stones below the far shore and a narrow one at each side, blue and darker the deeper, as the game's sunken pond has it."""
        lake = self.lake
        run = np.zeros((self.H, self.W)); r = np.zeros(self.W)
        for y in range(self.H): r = np.where(lake[y], r + 1, 0); run[y] = r
        X, Y = self.xx.astype(np.float32), self.yy.astype(np.float32)
        face = lake & (run <= 30)
        cx, cy = np.floor(run / 9.0), None; off = (cx % 2) * 6.5; col = np.floor((X + off + 2.2 * np.sin(run * 0.5 + X * 0.1)) / 13.0)
        seam = (np.mod(run + 0.8 * np.sin(X * 0.4), 9.0) < 1.4) | (np.mod(X + off + 2.2 * np.sin(run * 0.5 + X * 0.1), 13.0) < 1.4)
        v = h_field(col, cx)
        tone = 4.3 - run / 8.0 + (v - 0.5) * 1.1 + 0.9 * ((np.mod(run, 9.0) >= 1.4) & (np.mod(run, 9.0) < 3.0)) - 1.3 * seam
        m = face & (tone > 1.2); self.img[m] = tones(DEEP, np.clip(tone, 1.0, 5.2))[m]
        for dx in (1, -1):
            e = lake.copy()
            for k in range(6):
                nxt = e & shifted(lake, dx * (k + 1), 0); q = e & ~nxt & (run > 6); self.img[q] = np.asarray(DEEP[4 if k < 2 else 3]) * (1.0 - 0.07 * k) ; e = nxt
        e = lake & ~shifted(lake, 0, 1); self.img[e] = np.asarray(DEEP[6]); e = lake & (~shifted(lake, 1, 0) | ~shifted(lake, -1, 0) | ~shifted(lake, 0, -1)); self.img[e] = np.asarray(DEEP[5]) * 0.75

    def waves(self):
        """The surface for the whole film, from every step, every drop, and from who swims under it."""
        ys, xs = np.nonzero(self.lake); y0, y1, x0, x1 = (ys.min() // 16) * 16 - 16, (ys.max() // 16) * 16 + 32, (xs.min() // 16) * 16 - 16, (xs.max() // 16) * 16 + 32
        self.box = (int(y0), int(x0)); inn = self.lake[y0:y1, x0:x1]
        pond = W.Pond(inn); touch = lambda x, y, how, r=1.5: pond.touch(x - x0, y - y0, how, r); ring = lambda t, x, y, how, r=1.5, beats=3, every=0.13: pond.ring(t, x - x0, y - y0, how, r, beats, every)
        self.film_w = np.zeros((int(LONG * FPS) + 2, pond.m.shape[0], pond.m.shape[1]), np.float16)
        for (when, x, y) in DROPS: ring(when, x, y, 1.5, 1.4, 3)
        gone, last, foot = 0.0, along(0, *PATH), 1
        for t in np.arange(0, 21, 1 / 60):
            at = along(t, *PATH); gone += np.hypot(at[0] - last[0], at[1] - last[1]); last = at
            if gone > 13: ring(t, at[0] + 3 * foot, at[1], 1.05, 1.5, 2, 0.15); gone, foot = 0, -foot
        for q in range(5): ring(WOKE[q], *SLEEP[q], 1.7, 2.0, 3, 0.18)
        for sp in self.thrown:
            for (t, x, y, b) in zip(*sp.lands()):
                if b > 0.45: ring(t, x, y, 0.25 + 0.55 * b, 1.2, 1, 0.12)
        n = lambda t, q: (q.nose(t)[0], q.nose(t)[1] * Wh.FLAT)
        for q, t, much, r in ((self.her, LEAP, 1.7, 3.2), (self.calf, LEAP2, 1.2, 2.2), (self.her, DOWN, 2.6, 4.2), (self.calf, DOWN2, 1.3, 2.4)): ring(t, *n(t, q), much, r, 3, 0.30)
        for f in range(self.film_w.shape[0]):
            t = f / FPS
            for who, t0, much in ((self.her, 8.4, 1.0), (self.calf, KNIT, 0.5)):                       # a bow wave over her shoulders: it opens out behind her as she goes
                if t0 < t < LEAP - 0.3:
                    x, y, z = who.nose(t); x2, y2, _ = who.nose(t - 0.12); d = np.hypot(x - x2, y - y2) + 1e-6; ux, uy = (x - x2) / d, (y - y2) / d; g = 15 * who.whale.k
                    for sd in (-1, 1): touch(x - ux * 20 * who.whale.k - uy * g * sd, (y - uy * 20 * who.whale.k + ux * g * sd) * Wh.FLAT, -0.085 * much, 1.7)
            pond.step(t, t + 1 / FPS)
            self.film_w[f] = pond.keep()

    def surface(self, t, q):
        """The water's slopes over a window of the place."""
        k = self.film_w[int(np.clip(t * FPS, 0, len(self.film_w) - 1))]; big = np.zeros((self.H // 2, self.W // 2), np.float32); a, b = self.box[0] // 2, self.box[1] // 2
        big[a:a + k.shape[0], b:b + k.shape[1]] = k
        return W.slope(big, self.H, self.W, t, q)


def h_field(a, b):
    """A chance number to each pair of whole numbers."""
    q = np.sin(a * 127.1 + b * 311.7) * 43758.5453
    return q - np.floor(q)


def risen(i, t):
    """Where one of the five is once it is awake: over its place, and then on its way to the others. Its place on the water, how high over it, how bright."""
    x, y = SLEEP[i]; u = t - WOKE[i]
    if u < 0: return x, y, 0.0, 0.0
    high = 15 * float(ease(u / 1.2)) + 1.6 * np.sin(t * 2 + i)
    k = float(ease((t - 21.0 - i * 0.10) / 1.5))
    a = i / 5 * 2 * np.pi + (t - 21) * 2.4; r = 24 * (1 - float(ease((t - MEET) / 1.4)))
    tx, ty = 470 + np.cos(a) * r, 214 + np.sin(a) * r * 0.6
    return x + (tx - x) * k, y + (ty - y) * k, high + 16 * np.sin(k * np.pi), float(ease(u / 0.4)) * (1 - float(ease((t - KNIT + 0.5) / 0.7)))


SPARK = [(0, 0, 1.0)] + [(d * a, d * b, 0.62 / d) for d in (1, 2, 3) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))]


def under(v, img, pic, m, k=1.0, deep=38.0):
    """Lays one of the two under the water on `img`: the deeper a part of it, the less is seen of it."""
    P, on, z, (x0, y0) = pic
    a, b = y0 - v.y0, x0 - v.x0; ya, yb, xa, xb = max(0, a), min(v.H, a + on.shape[0]), max(0, b), min(v.W, b + on.shape[1])
    if ya >= yb or xa >= xb: return
    s, d = (slice(ya - a, yb - a), slice(xa - b, xb - b)), (slice(ya, yb), slice(xa, xb))
    q = on[s] & (z[s] <= 0.5) & m[d]
    e = (np.exp(z[s] / deep) * k)[..., None]
    I = img[d]; I[q] = (I * (1 - e * 0.96) + P[s] * (0.35 + 0.62 * e) * np.array([0.86, 0.98, 1.06]) * e)[q]; img[d] = I
    G = v.glow[d]; G[q] = np.maximum(G, 0.22 + 0.55 * e[..., 0])[q]; v.glow[d] = G


def film_frame(p, t, w=480, high=270):
    x, y, f = walker(t, PATH)
    x0, y0 = int(MID[0] - w / 2), int(key(t, (0, 232.0), (5.0, MID[1] - 2)) - high / 2)
    shake = 3.0 * max(0, 1 - (t - DOWN) / 0.5) if t >= DOWN else 0
    x0, y0 = x0 + int(round(shake * np.sin(t * 95))), y0 + int(round(shake * np.cos(t * 81)))
    wet = p.lake[int(y), int(x)]
    whole = f
    if wet:
        s = Sheet(f.on.shape[1], f.on.shape[0], f.ox, f.oy); s.rgb[:], s.on[:] = f.rgb, f.on
        s.on[f.oy - 3:] = False; s.oy = f.oy - 3; f = s
    come = float(ease((t - 4.6) / 3.0)); left = float(ease((t - UP) / 1.0))
    calf = float(ease((t - KNIT + 0.4) / 0.9))
    her = p.her.picture(t) if come > 0.02 and left < 1 else None; small = p.calf.picture(t) if calf > 0.02 and left < 1 else None
    fly = [(q, who) for q, who in ((her, p.her), (small, p.calf)) if q is not None and (q[2][q[1]] > 0.5).any()]
    stars = lambda who: who.whale.stars(who.spine(t), who.turned(t))
    B = p.sb * (0.74 + 0.26 * np.sin(t * 1.6 + np.arange(len(p.sx)) * 1.7)) * (1 - 0.25 * come * (1 - left))
    nose = p.her.nose(t) if her is not None else None

    def paint(v):
        op, lk = p.open[v.q], p.lake[v.q]
        v.glow[op] = 0.26
        for (s, X, Y) in p.mirrored:                                                # caps on the far bank, upside down
            ys, xs = np.nonzero(s.on); up_ = s.oy - ys
            U, V = xs - s.ox + X - v.x0, Y + 6 + up_ - v.y0
            ok = (up_ > 0) & (U >= 0) & (U < v.W) & (V >= 0) & (V < v.H); ok[ok] = op[V[ok], U[ok]]
            v.img[V[ok], U[ok]] = v.img[V[ok], U[ok]] * 0.45 + s.rgb[ys[ok], xs[ok]] * 0.42; v.glow[V[ok], U[ok]] = 0.5
        for i, (X, Y) in enumerate(SLEEP):                                             # those that sleep: a dark star on the bottom, shut like a flower
            if t > WOKE[i] + 0.1: continue
            dx, dy = v.xx - X, (v.yy - Y) * 1.15
            r, a = np.hypot(dx, dy), np.arctan2(dy, dx); near = float(np.clip(1.6 - np.hypot(x - X, y - Y) / 60, 0, 1))
            R_ = 4.6 + 6.0 * np.abs(np.cos(a * 2.5 + i)) ** 1.6
            m = op & (r < R_); v.img[m] = np.where((np.cos(a - 3.9) > 0)[..., None], np.asarray(DEEP[4 + (near > 0.6)]), np.asarray(DEEP[3]))[m]; v.glow[m] = 0.35 + 0.5 * near
            e = m & ~shifted(m, 0, 1); v.img[e] = np.asarray(DEEP[5]); q = op & (r < 2.2); v.img[q] = np.asarray(DEEP[6 if np.sin(t * 2.4 + i) > 0 else 5]); v.glow[q] = 0.9
        jx, jy = p.sx.astype(int) - v.x0, p.sy.astype(int) - v.y0
        for i in np.nonzero((jx >= 2) & (jx < v.W - 2) & (jy >= 2) & (jy < v.H - 2) & (B > 0.06))[0]:                # the lights of the roof
            a, b, br = jy[i], jx[i], B[i]
            v.img[a, b] = np.maximum(v.img[a, b], p.sc[i] * min(1.0, 0.35 + br)); v.glow[a, b] = max(v.glow[a, b], min(1, 0.4 + br))
            if br > 0.72:
                for da, db in ((0, 1), (0, -1), (1, 0), (-1, 0)): v.img[a + da, b + db] = np.maximum(v.img[a + da, b + db], p.sc[i] * 0.42 * br); v.glow[a + da, b + db] = max(v.glow[a + da, b + db], 0.5)
        for who, pic, k in ((p.her, her, come * (1 - left)), (p.calf, small, calf * (1 - left))):
            if pic is None: continue
            P, on, z, c = pic; soft = np.zeros((v.H, v.W), np.float32); a, b = c[1] - v.y0, c[0] - v.x0
            ya, yb, xa, xb = max(0, a), min(v.H, a + on.shape[0]), max(0, b), min(v.W, b + on.shape[1])
            if ya < yb and xa < xb: soft[ya:yb, xa:xb] = ((on & (z < 0)) * np.exp(np.minimum(z, 0) / 40))[ya - a:yb - a, xa - b:xb - b]
            soft = cv2.GaussianBlur(cv2.resize(soft, (v.W // 4, v.H // 4), interpolation=cv2.INTER_AREA), (0, 0), 2.6); soft = np.floor(cv2.resize(soft, (v.W, v.H)) * 5 + 0.3) / 5       # her light in the water round her
            v.img[op] += (soft[..., None] * np.array([5, 30, 50]) * k)[op]
            under(v, v.img, pic, op, k)
            S, seen, br = stars(who)
            for (a, b, c_), s_, q in zip(S, seen, br):
                U, V = int(round(a)) - v.x0, int(round(b * Wh.FLAT - c_ * Wh.UP)) - v.y0
                if s_ and c_ <= 0 and 0 <= U < v.W and 0 <= V < v.H and op[V, U]: e = k * np.exp(c_ / 60) * (0.55 + 0.45 * np.sin(t * 2 + q * 30)); v.img[V, U] = np.maximum(v.img[V, U], np.array([190, 236, 255]) * e * (0.5 + 0.5 * q)); v.glow[V, U] = max(v.glow[V, U], e)
        for i in range(5):                                                         # those that are up are seen in the water under them
            X, Y, z, k = risen(i, t)
            if k > 0.05:
                r = np.hypot(v.xx - X, (v.yy - Y - z) * 1.1)
                for q, c in ((5, 4), (3.2, 5), (1.6, 7)): m = op & (r < q); v.img[m] = np.asarray(DEEP[c]); v.glow[m] = 0.8 * k
        if wet:
            ys, xs = np.nonzero(whole.on); r = whole.oy - 3 - ys
            U2, V2 = xs - whole.ox + int(x) - v.x0, int(y) + 1 + r - v.y0
            ok = (r > 0) & (U2 >= 0) & (U2 < v.W) & (V2 >= 0) & (V2 < v.H)
            v.img[V2[ok], U2[ok]] = v.img[V2[ok], U2[ok]] * 0.40 + whole.rgb[ys[ok], xs[ok]] * np.array([0.34, 0.42, 0.60]); v.glow[V2[ok], U2[ok]] = 0.4
        for (pic, who) in fly:                                                       # what is over the water throws its shade on it, and lies in it
            X, N, K, G = who.whale.points(who.spine(t), who.turned(t), t, 1.6, 0.0, 1.25 * who.wrung); o = X[:, 2] > 2; U, V = np.round(X[o, 0]).astype(int) - v.x0 + 5, np.round(X[o, 1] * Wh.FLAT).astype(int) - v.y0 + 3
            ok = (U >= 0) & (U < v.W) & (V >= 0) & (V < v.H); m = np.zeros((v.H, v.W), np.uint8); m[V[ok], U[ok]] = 1; m = cv2.morphologyEx(m, cv2.MORPH_CLOSE, np.ones((3, 3), np.uint8)) > 0
            v.img[m & lk] *= np.array([0.30, 0.36, 0.50])
        hgt, gx, gy = p.surface(t, v.q)
        v.img[:] = W.bent(v.img, gx, gy, op); v.glow[:] = W.bent(v.glow[..., None], gx, gy, op)[..., 0]
        L = np.zeros((v.H, v.W, 3), np.float32) + np.array([0.46, 0.60, 0.74])                                   # what light there is for the water to give back
        d = np.hypot(v.xx - x, v.yy - y); L += (np.clip(1 - d / 92, 0, 1) ** 1.2)[..., None] * np.array([1.30, 0.86, 0.50]) * 0.9
        if nose is not None: d = np.hypot(v.xx - nose[0], v.yy - nose[1] * Wh.FLAT); L += (np.clip(1 - d / 150, 0, 1))[..., None] * np.array([0.12, 0.46, 0.62]) * come * (1 - left)
        W.shine(v.img, v.glow, gx, gy, op, LINES, L)
        nz = lambda q, T: (q.nose(T)[0], q.nose(T)[1] * Wh.FLAT)
        for q, T, R, k in ((p.her, LEAP - 0.05, 34, 1), (p.calf, LEAP2 - 0.05, 18, 2), (p.her, DOWN - 0.05, 58, 3), (p.calf, DOWN2 - 0.05, 26, 4)): W.froth(v, op, t, T, *nz(q, T + 0.05), R, LINES, k)
        foam = lk & (cv2.dilate((~lk).astype(np.uint8), np.ones((3, 3), np.uint8)) > 0) & (hgt > 0.16); v.img[foam] = np.asarray(LINES[2]); v.glow[foam] = 0.6

    def air(v):
        motes(v, 46, 9, (130, 90, 620, 390), (120, 200, 255), 5, 7, 0.45)
        for i in range(5):
            X, Y, z, k = risen(i, t)
            if k <= 0.03: continue
            q = 1.0 + 0.25 * np.sin(t * 5 + i)
            for dx, dy, a in SPARK: add(v, X + dx, Y - z + dy, (190, 240, 255), a * k * q)
            r = np.hypot(v.xx - X, v.yy - Y + z); v.out += (np.floor(np.clip(1 - r / 17, 0, 1) ** 2 * 5 + 0.4) / 5 * k)[..., None] * np.array([30, 62, 90])
            u = t - WOKE[i]
            if u < 0.9:
                for n in range(20): a = h(n, i, 1) * 6.28; add(v, X + np.cos(a) * u * 42, Y - 8 + np.sin(a) * u * 24 - 26 * u + 40 * u * u, (170, 235, 255), 1 - u / 0.9)
        for (pic, who) in sorted(fly, key=lambda q: q[1].nose(t)[1]):
            P, on, z, (cx, cy) = pic; a, b = cy - v.y0, cx - v.x0; ya, yb, xa, xb = max(0, a), min(v.H, a + on.shape[0]), max(0, b), min(v.W, b + on.shape[1])
            if ya >= yb or xa >= xb: continue
            s, d = (slice(ya - a, yb - a), slice(xa - b, xb - b)), (slice(ya, yb), slice(xa, xb))
            up_ = on & (z > 0.5); foam = up_ & (z < 5.0 + 2.5 * np.sin(np.arange(on.shape[1]) * 0.9 + t * 20)); I = v.out[d]; I[up_[s]] = P[s][up_[s]]; I[foam[s]] = np.asarray(LINES[3]); v.out[d] = I
            S, seen, br = stars(who)
            for (e, g, c_), s_, q in zip(S, seen, br):
                if s_ and c_ > 0: add(v, e, g * Wh.FLAT - c_ * Wh.UP, (210, 244, 255), (0.35 + 0.65 * q) * (0.7 + 0.3 * np.sin(t * 3 + q * 40)))
            X, N, K, G = who.whale.points(who.spine(t), who.turned(t), t, 1.6, 0.0, 1.25 * who.wrung)                          # water runs off her
            for n in range(int(130 * who.whale.k)):
                i = int(h(n, 3, 5) * len(X)); u = (t * 1.2 + h(n, 4, 5)) % 1
                if X[i, 2] > 8: yy_ = X[i, 1] * Wh.FLAT - X[i, 2] * Wh.UP + u * u * 58; add(v, X[i, 0] - 10 * u, yy_, LINES[2], 1 - u); add(v, X[i, 0] - 10 * u, yy_ + 1, LINES[1], 1 - u)
        for sp in p.thrown: sp.draw(v, t, LINES)
        if UP - 0.2 < t < UP + 3.4:                                                  # both go up to the roof, star by star
            u = t - UP + 0.2
            for who in (p.her, p.calf):
                S, seen, br = stars(who)
                for i in range(len(S)): z = u * (24 + 60 * h(i, 1, 6)); add(v, S[i, 0] + np.sin(u * 2 + i) * 3, S[i, 1] * Wh.FLAT - z, (200, 238, 255), max(0, 1 - u / (1.6 + 1.6 * h(i, 2, 6))) * (0.4 + 0.6 * br[i]))
        if t > GIFT[0]:                                                             # and one comes down: a spell, drawn in light
            u = min(1, (t - GIFT[0]) / (GIFT[1] - GIFT[0])); e = float(ease(u))
            X, Y = 374 + 60 * (1 - e) * np.cos(e * 5), 262 - 34 - 190 * (1 - e) + (1.2 * np.sin(t * 2.4) if u >= 1 else 0)
            for n in range(24): q = n / 24; e2 = float(ease(max(0, u - q * 0.16))); add(v, 374 + 60 * (1 - e2) * np.cos(e2 * 5), 262 - 34 - 190 * (1 - e2), (190, 230, 255), (1 - q) * 0.6 * (u < 1))
            rune(v, X, Y, t, "whale", float(ease((t - GIFT[1] + 0.2) / 0.5)))
    lamps = [(x, y - 6, 4.8, WARM, 0.55 if not wet else 0.46)]
    if her is not None: lamps.append((float(nose[0]), float(nose[1] * Wh.FLAT), 7.0, (0.30, 0.66, 1.0), 0.50 * come * (1 - left)))
    for i in range(5):
        X, Y, z, k = risen(i, t); lamps.append((X, Y, 4.4, (0.40, 0.80, 1.05), 0.55 * k))
    if t > GIFT[0]: lamps.append((374, 258, 7.0, (0.70, 0.92, 1.20), 0.70 * float(ease((t - GIFT[0] - 0.6) / 1.4))))
    im = p.picture(x0, y0, w, high, t, [(y + 1, f, x, y, None, not wet)], lamps, (0.10, 0.11, 0.19), paint=paint, air=air, bloom=0.26)
    return im * fades(t, LONG)


SIGNS = {"whale": ["......................", ".............###......", "...........#######....", ".#.#......#########...", ".###.....###########..", "..###...#########.##..", "...################...", "....####.#########....", ".........##..####.....", "..........##..........", "......................"],
         "bloom": ["......................", ".........####.........", "........######........", "....###.######.###....", "...#####.####.#####...", "...######.##.######...", "....####.#..#.####....", ".....###.#..#.###.....", "....####..##..####....", "....###..#..#..###....", "........######........", ".........####........."]}


def rune(v, x, y, t, sign, k, cold=True):
    """A spell before it is taken: its sign in light, in a ring that turns."""
    A, B = ((226, 248, 255), (90, 190, 240)) if cold else ((255, 246, 200), (240, 180, 70))
    r = np.hypot(v.xx - x, v.yy - y); v.out *= (1 - 0.62 * k * np.clip((25 - r) / 4, 0, 1))[..., None]; v.out += (np.floor(np.clip(1 - r / 34, 0, 1) ** 1.6 * 6) / 6)[..., None] * np.asarray(B) * 0.30 * (0.5 + 0.5 * k)
    if k <= 0:
        for dx, dy, a in SPARK: add(v, x + dx, y + dy, A, a * 1.3)
        return
    a = np.arctan2(v.yy - y, v.xx - x) + t * 0.8; m = (np.abs(r - 17.5 * k) < 0.8) & (np.mod(a, np.pi / 4) > 0.16) | (np.abs(r - 20.5 * k) < 0.7) & (np.mod(-a + 1.6 * t, np.pi / 8) < 0.12)
    v.out[m] = np.asarray(A) * 0.92
    S = SIGNS[sign]
    for j, row in enumerate(S):
        for i, c in enumerate(row):
            if c == "#" and h(i, j, 3) < k * 1.02:
                X, Y = int(round(x)) - len(row) // 2 + i - v.x0, int(round(y)) - len(S) // 2 + j - v.y0
                if 0 <= X < v.W and 0 <= Y < v.H: v.out[Y, X] = np.asarray(A) if j < len(S) * 0.55 else np.asarray(A) * 0.55 + np.asarray(B) * 0.45


SAID = [(0.5, 4.2, "The Starwell", "So still that the lights of the roof lie in it."), (5.6, 9.2, "Stand still", "Someone comes up from far down."), (10.6, 15.0, "She follows your ripples", "Lead her over the five that sleep."), (22.0, 27.0, "It was her calf", ""), (37.0, 39.6, "A spell: Breach", "It calls her, wherever you are.")]

if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    p = Well()
    save(film_frame(p, 32.7), os.path.join(out, "starwell.png"), 4)
    if len(sys.argv) > 2: film(lambda t: film_frame(p, t), LONG, os.path.join(out, "starwell.mp4"), said=SAID)
