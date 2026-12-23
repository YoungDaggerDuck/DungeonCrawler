# Water that moves (23 December 2026; the owner: "better water physics/ripple effect. See core keeper"). What was learnt from the reference (docs/art/references/cohesive/03): the water itself
# is dark; one sees through it, the bank going on down under it; lights lie in it upside down; and what moves on it is seen only as thin broken lines, where a slope turns to a light. So:
#
#   - the surface is a real one, a height for every two pixels, a wave that runs, is thrown back by the shore and dies away (`Pond.run`);
#   - its shape is drawn by its slope: a pixel is lighter where it leans to a light, darker where it leans away, and only the steepest gets a line of light;
#   - whatever lies under it or in it upside down is seen through that slope, moved by whole pixels (`Pond.bent`);
#   - drops fall by their weight, and each rings where it lands (`Splash`).
#
# In the game: the height is a field on the CPU over the water in view, as the light is; the lines are written into the ripples' picture each frame; the bending is done on what is drawn there.

import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import shifted  # noqa: E402
from kit import h, ramp  # noqa: E402

CELL = 2


class Pond:
    """The surface of a sheet of water. `inside` which pixels are water."""
    def __init__(self, inside, speed=0.30, dies=0.990):
        self.H, self.W = inside.shape
        self.inside = inside
        self.m = cv2.resize(inside.astype(np.uint8), (self.W // CELL, self.H // CELL), interpolation=cv2.INTER_AREA).astype(np.float32)
        self.m = (self.m > 0.5).astype(np.float32)
        self.a = np.zeros_like(self.m); self.b = np.zeros_like(self.m)
        self.speed, self.dies = speed, dies
        k = lambda dx, dy: cv2.warpAffine(self.m, np.float32([[1, 0, dx], [0, 1, dy]]), (self.m.shape[1], self.m.shape[0]))
        self.n = [k(1, 0), k(-1, 0), k(0, 1), k(0, -1)]                                    # which neighbours are water: from one that is not, the wave is thrown back
        d = cv2.distanceTransform(self.m.astype(np.uint8), cv2.DIST_L2, 5); self.shore = np.where(self.m > 0, 0.90 + 0.10 * np.clip(d / 4, 0, 1), 0)     # a little of it is lost there
        self.waits = []

    def touch(self, x, y, how, r=1.5):
        """Presses the water down at a place, softly, `how` deep, over `r` cells."""
        i, j, q = x / CELL, y / CELL, int(3 * r + 2)
        a, b = int(i), int(j)
        if not (q <= a < self.m.shape[1] - q and q <= b < self.m.shape[0] - q): return
        yy, xx = np.mgrid[b - q:b + q + 1, a - q:a + q + 1]
        self.a[yy, xx] += how * np.exp(-((xx - i) ** 2 + (yy - j) ** 2 * 1.5) / (r * r)) * self.m[yy, xx]

    def ring(self, t, x, y, how, r=1.5, beats=3, every=0.13):
        """Something that goes in: the water there goes down and comes up again a few times, less each time, so that rings go out one inside the other."""
        for k in range(beats * 2): self.waits.append((t + k * every / 2, x, y, how * (-1) ** (k + 1) * 0.62 ** k, r))

    def step(self, t0, t1, times=3):
        """From one moment to the next."""
        for q in [w for w in self.waits if t0 <= w[0] < t1]: self.touch(*q[1:])
        self.waits = [w for w in self.waits if w[0] >= t1]
        sh = lambda f, dx, dy: cv2.warpAffine(f, np.float32([[1, 0, dx], [0, 1, dy]]), (f.shape[1], f.shape[0]))
        for _ in range(times):
            a, n = self.a, self.n
            lap = n[0] * (sh(a, 1, 0) - a) + n[1] * (sh(a, -1, 0) - a) + (n[2] * (sh(a, 0, 1) - a) + n[3] * (sh(a, 0, -1) - a)) * 0.8        # a ring is seen from above and the south: a little flat
            c = ((2 * a - self.b) + self.speed * lap - 0.0016 * a) * self.dies * self.shore
            self.b, self.a = a, c.astype(np.float32)
        self.a = cv2.GaussianBlur(self.a, (3, 3), 0.42) * (self.m > 0)

    def keep(self): return self.a.astype(np.float16)


def slope(kept, H, W, t=0.0, q=None, breath=0.030):
    """How the water leans at every pixel, east and south, from a height that was kept; and a slow breath of its own that never stops."""
    a = cv2.resize(kept.astype(np.float32), (W, H), interpolation=cv2.INTER_CUBIC)
    a = a[q] if q else a
    gx, gy = cv2.Sobel(a, cv2.CV_32F, 1, 0, ksize=3) / 8, cv2.Sobel(a, cv2.CV_32F, 0, 1, ksize=3) / 8
    if breath:
        y0, x0 = (q[0].start, q[1].start) if q else (0, 0)
        yy, xx = np.mgrid[0:a.shape[0], 0:a.shape[1]].astype(np.float32); xx += x0; yy += y0
        w1 = np.cos(xx * 0.050 + yy * 0.105 + t * 0.9) * np.cos(xx * 0.021 - yy * 0.06 - t * 0.35); w2 = np.cos(yy * 0.29 + 1.7 * np.sin(xx * 0.035 + t * 0.5) - t * 1.3) * np.cos(xx * 0.043 - t * 0.45 + 1.3 * np.sin(yy * 0.05))
        here = np.clip(np.sin(xx * 0.017 + t * 0.21 + 2.0 * np.sin(yy * 0.013)) * np.sin(yy * 0.031 - t * 0.16 + xx * 0.007) * 2.2 - 0.35, 0, 1)      # a breath of air here and there: elsewhere it lies still
        gx += breath * 0.30 * w1 * here; gy += breath * (0.30 * w1 + 1.0 * w2) * here
    return a, gx, gy


def bent(img, gx, gy, m, much=26.0):
    """What is under the water, seen through its slopes: moved by whole pixels, never from outside it."""
    h_, w = m.shape
    yy, xx = np.mgrid[0:h_, 0:w]
    u, v = np.clip(xx + np.round(np.clip(gx * much, -5, 5)).astype(int), 0, w - 1), np.clip(yy + np.round(np.clip(gy * much, -4, 4)).astype(int), 0, h_ - 1)
    ok = m & m[v, u]
    out = img.copy(); out[ok] = img[v[ok], u[ok]]
    return out


def shine(img, glow, gx, gy, m, tones, lights, base=1.0):
    """
    Draws the surface itself on `img`: darker where it leans away, and thin lines where it leans to a light. `lights`: a picture of how much light falls on the water there, colour and
    all; `tones` the line's own colours from faint to white.
    """
    lean = -gx * 0.72 - gy * 1.0                                                      # it leans to the north-west, where the light is
    steep = np.hypot(gx, gy)
    dn = m & (lean < -0.020); img[dn] *= 0.86; dn = m & (lean < -0.055); img[dn] *= 0.84; dn = m & (lean < -0.12); img[dn] *= 0.84
    for least in (0.024, 0.060, 0.12): up = m & (lean > least); img[up] += np.asarray(tones[0]) * base * 0.80
    # a line: where the slope is at its steepest across, and nowhere beside it
    over = lambda dx, dy: cv2.warpAffine(lean, np.float32([[1, 0, dx], [0, 1, dy]]), (lean.shape[1], lean.shape[0]), borderMode=cv2.BORDER_REPLICATE)
    top = (lean >= over(0, 1)) & (lean > over(0, -1)) | (lean >= over(1, 0)) & (lean > over(-1, 0)) & (np.abs(gx) > np.abs(gy) * 1.3)
    for least, c in ((0.030, 1), (0.066, 2), (0.13, 3)):
        q = m & top & (lean > least); img[q] = np.maximum(img[q], np.asarray(tones[c]) * np.clip(lights[q], 0.0, 1.35)); glow[q] = np.maximum(glow[q], 0.30 + 0.17 * c)
    q = m & top & (lean > 0.15); q = m & (q | shifted(q, 0, 1)) & (lean > 0.10); img[q] = np.asarray(tones[3]) * np.clip(lights[q], 0.4, 1.1); glow[q] = 0.8
    return steep


class Splash:
    """Water thrown up at one moment: every drop its own way up and out, falling by its weight. What it does at any time after is worked out from the start, so a film may ask for any frame."""
    G = 190.0

    def __init__(self, t, x, y, n, up, out, seed=0, along=(0, 0), wide=(6, 4)):
        rng = np.random.default_rng(seed)
        a = rng.random(n) * 2 * np.pi; k = rng.random(n) ** 0.6
        self.t, self.n = t, n
        self.x, self.y = x + np.cos(a) * wide[0] * k, y + np.sin(a) * wide[1] * k
        self.vz = up * (0.35 + 0.65 * rng.random(n) ** 1.3); s = out * (0.25 + 0.75 * rng.random(n))
        self.vx, self.vy = np.cos(a) * s + along[0], np.sin(a) * s * 0.62 + along[1]
        self.big = rng.random(n) ** 2.2; self.last = 2 * self.vz / self.G
        self.late = rng.random(n) * 0.10

    def lands(self):
        """When and where each drop comes down again, and how large it is."""
        u = self.last; return self.t + self.late + u, self.x + self.vx * u, self.y + self.vy * u, self.big

    def draw(self, v, t, tones, tall=0.62):
        u = t - self.t - self.late; on = (u > 0) & (u < self.last)
        for i in np.nonzero(on)[0]:
            q = u[i]; z = self.vz[i] * q - self.G * q * q / 2; vz = self.vz[i] - self.G * q
            X, Y = int(round(self.x[i] + self.vx[i] * q)) - v.x0, int(round(self.y[i] + self.vy[i] * q - z * tall)) - v.y0
            c = np.asarray(tones[3 if self.big[i] > 0.45 else 2]); s = 1 + (self.big[i] > 0.42) + (self.big[i] > 0.80)
            tail = int(np.clip(abs(vz) / 55, 0, 2))
            for a in range(s):
                for b in range(s + tail):
                    y_ = Y + (b if vz > 0 else -b) ; x_ = X + a
                    if 0 <= x_ < v.W and 0 <= y_ < v.H: v.out[y_, x_] = c if b < s else np.maximum(v.out[y_, x_], np.asarray(tones[1]))


class Jets(Splash):
    """Water that is thrown up in strands: every strand has a way of its own, and the drops in it follow each other, large near its foot and small at its tip, so that it is a jet and then breaks."""
    def __init__(self, t, x, y, strands, each, up, out, seed=0, along=(0, 0), wide=(16, 9)):
        n = strands * each; super().__init__(t, x, y, n, up, out, seed, along, wide)
        rng = np.random.default_rng(seed + 900)
        k = np.repeat(np.arange(strands), each); f = np.tile(np.arange(each) / (each - 1), strands)                # f 0 at its foot, 1 at its tip
        a = (k + rng.random(strands)[k] * 1.6) / strands * 2 * np.pi; tall = (0.45 + 0.55 * rng.random(strands) ** 1.2)[k]
        self.x, self.y = x + np.cos(a) * wide[0] * (0.7 + 0.3 * rng.random(strands)[k]) + rng.normal(0, 1.1, n), y + np.sin(a) * wide[1] * (0.7 + 0.3 * rng.random(strands)[k]) + rng.normal(0, 0.8, n)
        self.vz = up * tall * (0.42 + 0.58 * f) * (1 + 0.12 * (rng.random(n) - 0.5)); s = out * (0.40 + 0.60 * f) * (0.8 + 0.4 * rng.random(strands)[k])
        self.vx, self.vy = np.cos(a) * s + along[0], np.sin(a) * s * 0.62 + along[1]
        self.big = np.clip(1.0 - 0.75 * f + 0.25 * (rng.random(n) - 0.5), 0, 1); self.last = 2 * self.vz / self.G; self.late = 0.03 * rng.random(strands)[k]


def froth(v, m, t, t0, x, y, R, tones, seed=0, long=1.8):
    """White water where something fell in: a patch that opens, comes apart in holes and is gone."""
    from brush import field
    u = (t - t0) / long
    if not 0 < u < 1: return
    r = np.hypot(v.xx - x, (v.yy - y) * 1.55) / (R * (0.45 + 0.75 * u ** 0.5))
    n = field(v.xx + seed * 31, v.yy * 1.5 + seed * 17, 7.0, seed) * 0.62 + field(v.xx + 5, v.yy * 1.5, 3.4, seed + 1) * 0.38
    ring = np.exp(-((r - 0.80) / 0.26) ** 2); k = (0.42 * (r < 1) * (1 - u) ** 1.2 + 0.44 * ring * (1 - u)) * (r < 1.15) + (n - 0.5) * 0.9
    for least, c in ((0.38, 1), (0.60, 2), (0.86, 3)):
        q = m & (k > least) & (r < 1.15); v.img[q] = np.asarray(tones[c]) * (1.0 if c > 1 else 0.8); v.glow[q] = 0.35 + 0.17 * c
