# The whale of the Starwell, modelled as a round thing (23 December 2026; the owner: "better art for the whales ... better whale 2.5 (almost 3d) look! Especially when jumping"). Her body is a
# surface in three directions, laid along a spine: a broad flat head, a full throat in pleats, long fins, a tail in two flukes. Every point of it knows which way it faces, so when she turns
# over in the air her pale belly comes into the light by itself. What is drawn is still pixel art: flat tones out of two ramps, whole pixels, no soft edge.
#
# The view is the game's own: from the south and high up. A place on the ground is drawn where it lies; what is `z` off the ground is drawn UP * z higher.
#
#   python3 -I tools/mockups/whale.py out.png       (a sheet of her: from above, turned, in the leap)

import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import field, shifted  # noqa: E402
from kit import h, ramp  # noqa: E402

FLAT, UP = 0.80, 0.62                                                            # how much of a step north and of a step up is seen
VIEW = np.array([0.0, UP, FLAT]); VIEW /= np.linalg.norm(VIEW)
SUN = np.array([-0.55, -0.28, 0.80]); SUN /= np.linalg.norm(SUN)
BACK = ramp("#0b1236", "#122056", "#1b357e", "#2652a6", "#3a78c8", "#62a4e2", "#a4d8f6", "#ecfbff")
BELLY = ramp("#2a3a74", "#43599a", "#6680bc", "#8eaad8", "#b6cfec", "#d8ebf8", "#f2fbff", "#ffffff")
DARK, PALE, MARK = 0, 1, 2


def _curve(xs, ys):
    """A curve through places given, with no corner in it: its ends are kept, and all between is drawn smooth."""
    q = np.linspace(0, 1, 801); v = np.interp(q, xs, ys)
    for w in (31, 31, 21): k = np.pad(v, w, mode="reflect", reflect_type="odd"); v = np.convolve(k, np.ones(2 * w + 1) / (2 * w + 1), "valid")
    root = np.sqrt(np.clip(1 - (1 - np.clip(q / 0.045, 0, 1)) ** 2, 0, 1)); v = v * root                  # the snout is round
    return lambda s: np.interp(s, q, v)


# along her, from the tip of her snout (0) to the root of the flukes (1): how wide to each side, how far up, how far down; her length is 1
S_ = [0.000, 0.012, 0.035, 0.08, 0.14, 0.20, 0.27, 0.35, 0.44, 0.54, 0.64, 0.74, 0.84, 0.92, 1.0]
WIDE = _curve(S_, [0.050, 0.053, 0.060, 0.073, 0.087, 0.098, 0.106, 0.110, 0.105, 0.090, 0.070, 0.048, 0.029, 0.018, 0.014])
HIGH = _curve(S_, [0.020, 0.022, 0.026, 0.035, 0.047, 0.062, 0.078, 0.088, 0.088, 0.080, 0.067, 0.052, 0.038, 0.027, 0.020])
DEEP = _curve(S_, [0.034, 0.038, 0.048, 0.068, 0.092, 0.110, 0.118, 0.114, 0.102, 0.084, 0.064, 0.046, 0.032, 0.022, 0.016])
FIN = [(0.00, -0.036, 0.034), (0.12, -0.040, 0.040), (0.30, -0.028, 0.044), (0.50, -0.012, 0.050), (0.70, 0.012, 0.054), (0.86, 0.034, 0.058), (0.96, 0.050, 0.062), (1.0, 0.058, 0.062)]                 # a fin: how far out, its leading edge, its trailing edge
FLUKE = [(0.00, -0.050, 0.030), (0.12, -0.050, 0.052), (0.30, -0.030, 0.076), (0.50, 0.002, 0.082), (0.70, 0.040, 0.088), (0.88, 0.080, 0.104), (1.0, 0.112, 0.114)]


def _skin(size):
    """Her whole surface as points, close enough that no pixel is missed: where along her, how far to a side and up from the spine, which way it faces, and what it is."""
    out = []
    n, m = int(330 * size) + 60, int(230 * size) + 50
    s, a = np.meshgrid(np.linspace(0.0, 1.0, n) ** 1.0, np.linspace(-np.pi, np.pi, m, endpoint=False), indexing="ij")
    ca, sa = np.cos(a), np.sin(a)                                                 # a = 0 is her right side, pi/2 her back
    w, u, d = WIDE(s), HIGH(s), DEEP(s)
    sq = lambda v, p: np.sign(v) * np.abs(v) ** p
    y = w * sq(ca, 0.92); z = np.where(sa > 0, u, d) * sq(sa, 0.94)
    pleat = np.where((sa < -0.18) & (s > 0.02) & (s < 0.50), np.sin(a * 23.0) * 0.5, 0.0)
    e = 1e-3; slope = lambda f: (f(np.clip(s + e, 0, 1)) - f(np.clip(s - e, 0, 1))) / (2 * e)
    ny, nz = ca / np.maximum(w, 1e-3), np.where(sa > 0, sa / np.maximum(u, 1e-3), sa / np.maximum(d, 1e-3)); l = np.hypot(ny, nz); ny, nz = ny / l, nz / l
    nx = np.clip(np.abs(ca) * slope(WIDE) + np.abs(sa) * np.where(sa > 0, slope(HIGH), slope(DEEP)), -0.9, 0.9)       # along her: it faces forward where she widens
    N = np.stack([-nx, ny, nz], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True)
    line = -0.16 + 0.10 * np.sin(s * 9.5 - 0.6) - 0.95 * np.clip((s - 0.50) / 0.34, 0, 1) ** 1.4                               # above this she is dark, under it pale; it climbs behind the fins
    rough = 0.10 * (field(s * 60 + 9, a * 9 + 40, 3.0, 5) - 0.5)
    kind = np.where(sa > line + rough, DARK, PALE)
    mouth = (np.abs(sa - (-0.10 - 0.55 * np.clip(s - 0.13, 0, 1))) < 0.055) & (s < 0.185); kind = np.where(mouth, MARK, kind)
    lift = pleat * 0.9 - 1.4 * mouth
    lumps = (np.abs(np.sin(s * 95)) > 0.86) & (np.abs(sa - 0.55) < 0.07) & (s < 0.12) & (s > 0.015); lift = lift + 1.0 * lumps      # the knobs on her head
    lift = lift + 0.9 * ((np.abs(np.abs(a - np.pi / 2) - 0.10) < 0.05) & (s < 0.15) & (s > 0.02)) - 2.0 * ((np.abs(np.abs(a - np.pi / 2) - 0.10) < 0.07) & (np.abs(s - 0.165) < 0.014))     # a ridge up her snout, and her two blowholes
    out.append((s, y, z, N, kind, lift, np.zeros_like(s)))
    for side in (-1, 1):                                                          # eyes
        t = np.linspace(-1, 1, 7); q, v = np.meshgrid(t, t); on = q * q + v * v < 1.1
        es, ea = 0.172 + q[on] * 0.008, -0.02 + v[on] * 0.10
        yy = WIDE(es) * 1.02 * side; zz = 0.0 + v[on] * 0.008
        out.append((es, yy, zz, np.stack([np.zeros_like(yy), np.full_like(yy, side), np.zeros_like(yy)], -1), np.full(yy.shape, 3), np.where((q[on] < -0.2) & (v[on] > 0.1), 5.0, 0.0), np.zeros_like(yy)))
    ds = np.linspace(0, 1, int(26 * size) + 8); dv = np.linspace(0, 1, int(18 * size) + 6); q, v = np.meshgrid(ds, dv, indexing="ij")           # the little fin on her back
    fs = 0.625 + q * 0.085 + v * 0.045 * (1 - q); fz = HIGH(fs) + v * 0.040 * np.sin(np.clip(q * 1.25, 0, 1) * np.pi) ** 0.8
    for side in (-1, 1): out.append((fs, np.full(fs.shape, 0.004 * side), fz, np.broadcast_to(np.array([-0.3, 0.85 * side, 0.4]), fs.shape + (3,)), np.full(fs.shape, DARK), np.zeros_like(fs), np.zeros_like(fs)))
    return [tuple(np.reshape(q, (-1, 3)) if q.ndim == (3 if q.shape[-1] == 3 and k == 3 else 99) else np.reshape(q, -1) for k, q in enumerate(part)) for part in out]


def _foil(shape, size, long):
    """A fin or a fluke, flat and thin: how far out, how far back, and how thick there, for both its faces."""
    n, m = int(long * 200 * size) + 24, int(34 * size) + 12
    o, c = np.meshgrid(np.linspace(0, 1, n), np.linspace(0, 1, m), indexing="ij")
    P = np.array(shape); a, b = np.interp(o, P[:, 0], P[:, 1]), np.interp(o, P[:, 0], P[:, 2])
    back = a + (b - a) * c
    if shape is FIN: back = back + 0.0035 * np.sin(o * 40) * (c < 0.12) * (o > 0.1)                              # the knobs along a fin's edge
    thick = 0.012 * np.sqrt(np.clip(c, 0, 1)) * (1 - c) * 2.2 * (1 - 0.72 * o)
    return o.ravel(), back.ravel(), c.ravel(), thick.ravel()


class Whale:
    """`long` is her length in pixels."""
    def __init__(self, long=158.0, seed=1):
        self.long, k = long, long / 158.0
        self.k = k
        parts = _skin(k)
        self.s, self.y, self.z = (np.concatenate([p[i] for p in parts]) for i in range(3))
        self.N = np.concatenate([np.reshape(p[3], (-1, 3)) for p in parts]); self.kind = np.concatenate([p[4] for p in parts]); self.lift = np.concatenate([p[5] for p in parts])
        self.fin, self.fluke = _foil(FIN, k, 0.34), _foil(FLUKE, k, 0.17)
        rng = np.random.default_rng(seed)                                               # the stars in her skin: on her back, thicker toward the tail
        n = int(230 * k) + 20
        self.star = np.stack([0.03 + 0.95 * rng.random(n) ** 0.85, rng.random(n) * 2.7 + 0.22, rng.random(n)], 1)

    def frame(self, spine, roll):
        """What carries every place along her: `spine(s)` gives places, `roll(s)` how far she is turned over there."""
        S = np.linspace(-0.02, 1.12, 90); P = spine(S)
        T = np.gradient(P, axis=0); T /= np.maximum(np.linalg.norm(T, axis=1, keepdims=True), 1e-6)            # points back, to the tail
        F = -T
        up = np.array([0.0, 0.0, 1.0]); side = np.cross(F, up); n = np.linalg.norm(side, axis=1, keepdims=True)
        side = np.where(n > 0.12, side / np.maximum(n, 1e-6), np.array([0.0, 1.0, 0.0]))
        for i in range(1, len(S)):                                                      # never let it flip from one place to the next
            if (side[i] * side[i - 1]).sum() < 0: side[i] = -side[i]
        U = np.cross(side, F)
        r = np.asarray(roll(S), float)[:, None]; A, B = side * np.cos(r) + U * np.sin(r), -side * np.sin(r) + U * np.cos(r)
        return S, P, F, A, B

    def points(self, spine, roll, t=0.0, spread=1.0, beat=0.0, hang=0.0):
        """All of her at a moment: places, the ways they face, what they are, a touch more or less light. `spread` how wide her fins are held, `beat` how far the flukes are bent."""
        S, P, F, A, B = self.frame(spine, roll)
        at = lambda s: [np.stack([np.interp(s, S, Q[:, i]) for i in range(3)], -1) for Q in (P, F, A, B)]
        L = self.long
        p, f, a, b = at(self.s)
        X = [p + a * (self.y * L)[:, None] + b * (self.z * L)[:, None]]
        N = [f * -self.N[:, :1] * -1 + a * self.N[:, 1:2] + b * self.N[:, 2:3]]
        K, G = [self.kind], [self.lift]
        for side in (-1, 1):                                                            # the long fins: from low on her side, out, back and down, and they row slowly
            o, back, c, thick = self.fin
            row = 0.22 * np.sin(t * 1.7 + (0.4 if side > 0 else 0.0))
            down = (0.42 - 0.62 * (spread - 1)) + row + hang; swept = 0.62 - 0.42 * (spread - 1)
            p, f, a, b = (np.broadcast_to(q, (len(o), 3)) for q in (r[0] for r in at(np.array([0.255]))))
            out = a * side * np.cos(down) - b * np.sin(down); out = out * np.cos(swept) - f * np.sin(swept)
            fwd = f * np.cos(swept) + (a * side * np.cos(down) - b * np.sin(down)) * np.sin(swept); nor = np.cross(fwd, out) * side; nor /= np.linalg.norm(nor, axis=1, keepdims=True); nor = nor * np.where((nor * b).sum(1, keepdims=True) < 0, -1, 1)
            root = p + a * side * (0.080 * L) - b * (0.040 * L)
            R = 0.325 * L; curl = -0.10 * o ** 2 * R * (1 + 2.0 * row)
            for face in (1, -1):
                X.append(root + out * (o * R)[:, None] - fwd * (back * L)[:, None] + nor * (thick * L * face)[:, None] + b * (curl)[:, None])
                N.append(nor * face + fwd * (0.5 * (1 - 2 * c))[:, None]); K.append(np.where(face > 0, DARK, PALE) * np.ones(len(o), int)); G.append(np.where(c < 0.10, 0.9, 0.0) + np.where((np.abs(c - 0.45) < 0.05) & (o < 0.8), -0.5, 0.0))
        o, back, c, thick = self.fluke
        p, f, a, b = (np.broadcast_to(q, (len(o), 3)) for q in (r[0] for r in at(np.array([0.985]))))
        f2, b2 = f * np.cos(beat) + b * np.sin(beat), -f * np.sin(beat) + b * np.cos(beat)
        for side in (-1, 1):
            nor = b2
            for face in (1, -1):
                X.append(p + a * (side * o * 0.172 * L)[:, None] - f2 * (back * L)[:, None] + nor * (thick * L * face * 0.9 - 0.028 * L * o ** 2)[:, None])
                N.append(nor * face + f2 * (0.4 * (1 - 2 * c))[:, None] + a * (side * 0.25 * o)[:, None]); K.append(np.where(face > 0, DARK, PALE) * np.ones(len(o), int)); G.append(np.where(c < 0.10, 0.8, 0.0) + np.where(np.abs(c - 0.5) < 0.04, -0.5, 0.0))
        X, N = np.concatenate(X), np.concatenate(N); N /= np.maximum(np.linalg.norm(N, axis=1, keepdims=True), 1e-6)
        return X, N, np.concatenate(K), np.concatenate(G)

    def stars(self, spine, roll):
        """Where the stars in her skin are, and which are on the side that is seen."""
        S, P, F, A, B = self.frame(spine, roll); s, a, b_ = self.star.T
        at = lambda Q: np.stack([np.interp(s, S, Q[:, i]) for i in range(3)], -1)
        y, z = WIDE(s) * np.cos(a), HIGH(s) * np.sin(a); L = self.long
        X = at(P) + at(A) * (y * L)[:, None] + at(B) * (z * L)[:, None]
        n = at(A) * np.cos(a)[:, None] + at(B) * np.sin(a)[:, None]
        return X, (n @ VIEW) > 0.18, b_

    def draw(self, spine, roll, t=0.0, spread=1.0, beat=0.0, glow=0.0, dim=0.0, hang=0.0):
        """
        Her picture: colours, which pixels are hers, how high each of them is off the water, and where the picture's corner lies on the ground's own pixels. `glow` a light from under her,
        off the water; `dim` how much darker all of her is.
        """
        X, N, K, G = self.points(spine, roll, t, spread, beat, hang)
        u, v = X[:, 0], X[:, 1] * FLAT - X[:, 2] * UP
        x0, y0 = int(np.floor(u.min())) - 2, int(np.floor(v.min())) - 2; W, H = int(u.max()) - x0 + 4, int(v.max()) - y0 + 4
        i, j = np.round(u).astype(int) - x0, np.round(v).astype(int) - y0
        near = X @ VIEW; near = near - 3.0 * ((N @ VIEW) < 0)                               # what faces away never wins over what faces us
        order = np.argsort(near, kind="stable"); cell = (j * W + i)[order]
        top = np.full(W * H, -1, int); top[cell] = order; top = top.reshape(H, W)
        on = top >= 0; hole = ~on & shifted(on, 0, 1) & shifted(on, 0, -1); top[hole] = shifted(top, 0, 1)[hole]; hole = ~(top >= 0) & shifted(on, 1, 0) & shifted(on, -1, 0); top[hole] = shifted(top, 1, 0)[hole]
        on = top >= 0; q = top[on]
        n = N[q]; light = np.clip(n @ SUN, -0.25, 1.0); sky = 0.5 + 0.5 * n[:, 2]; low = np.clip(-n[:, 2] * 0.75 + n[:, 1] * 0.45, 0, 1)
        tone = np.zeros((H, W)); kind = np.full((H, W), -1); z = np.zeros((H, W))
        lit = 0.75 + 3.3 * np.maximum(light, 0) + 0.8 * sky + 2.0 * glow * low
        wet = np.clip((n @ ((SUN + VIEW) / np.linalg.norm(SUN + VIEW))), 0, 1) ** 34 * 1.5                    # a wet back shines along one line
        tone[on] = lit + G[q] * np.where(K[q] == PALE, 1.0, 0.8) - dim; kind[on] = K[q]; z[on] = X[q, 2]
        d = kind == DARK; tone[on] += np.where(K[q] == DARK, wet, 0); tone[d] -= 0.35; p = kind == PALE; tone[p] += 0.15
        tone[kind == MARK] = 0.6
        # flat tones: what one pixel alone would say is not said
        tq = np.round(tone); tq = np.where(on, tq, 0).astype(np.float32); soft = cv2.medianBlur(tq.astype(np.uint8), 3).astype(np.float32); lone = on & (np.abs(tq - soft) >= 1) & cv2.erode(on.astype(np.uint8), np.ones((3, 3), np.uint8)).astype(bool) & (kind != MARK) & (kind != 3)
        same = np.zeros((H, W), int)
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)): same += shifted(tq, dx, dy) == tq
        tq = np.where(lone & (same < 2), soft, tq).astype(int)
        img = np.zeros((H, W, 3), np.float32)
        img[d | (kind == MARK)] = np.asarray(BACK, np.float32)[np.clip(tq[d | (kind == MARK)], 0, 7)]; img[p] = np.asarray(BELLY, np.float32)[np.clip(tq[p] - 1, 0, 7)]
        e = kind == 3; img[e] = np.where(tone[e][:, None] > 4.6 + 1, 255.0, np.array([10.0, 12.0, 34.0]))
        rim_ = on & ~shifted(on, 0, 1) | on & ~shifted(on, 1, 0); r2 = rim_ & (d | p) & (tq >= 3); img[r2] = np.minimum(255, img[r2] * 1.16 + 10)                    # a line of light along what faces it
        return img, on, z, (x0, y0)


def lay(im, pic, ox, oy):
    img, on, _, (x0, y0) = pic
    ys, xs = np.nonzero(on); im[ys + y0 + oy, xs + x0 + ox] = img[ys, xs]


if __name__ == "__main__":
    from PIL import Image
    im = np.zeros((420, 640, 3), np.float32) + np.array([8, 12, 36])
    w, c = Whale(), Whale(74.0, 2)
    def line(x, y, z, ang, pitch=0.0, bend=0.0, arch=0.0, L=158.0):
        def f(s):
            q = np.asarray(s, float)[:, None]; a = ang + bend * q; k = pitch + arch * q
            d = -np.concatenate([np.cos(a) * np.cos(k), np.sin(a) * np.cos(k), np.sin(k)], 1)
            return np.array([x, y, z]) + np.cumsum(d * np.gradient(q[:, 0])[:, None], 0) * L
        return f
    for k, (x, y, ang, pit, bend, arch, roll, spread) in enumerate(((200, 90, 0.0, 0, 0, 0, 0.0, 1), (420, 100, 0.0, 0, 0.7, 0, 0.35, 1), (610, 60, 0.35, 0, 0, 0, 0.9, 1.4), (200, 210, 0.0, 0.8, 0, -1.6, 0.3, 1.8), (400, 200, 0.0, 0.8, 0, -1.4, 1.5, 1.8), (600, 210, 0.0, 0.6, 0, -1.4, 2.6, 1.8), (190, 360, 0.0, 0.0, 0, 0, -1.2, 1.6), (400, 380, 0.4, -0.5, 0, 1.0, 0.4, 1.6))):
        lay(im, w.draw(line(x, y / FLAT, 0, ang, pit, bend, arch), lambda s, r=roll: np.full(np.shape(s), r), 1.0, spread, -0.3, 0.3), 0, 0)
    lay(im, c.draw(line(560, 380 / FLAT, 0, 0.0, 0.5, 0, -1.2, 74.0), lambda s: np.full(np.shape(s), 0.4), 1.0, 1.5), 0, 0)
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((1920, 1260), 0).save(sys.argv[1])
