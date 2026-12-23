# Crystals (23 December 2026, milestone 20): six-sided, pointed, each seen from as high up as everything is, with three of its sides in view and the light from the upper left. A side is one
# tone from edge to edge, so that it reads as flat and hard; its edges are pale; deep in it the light gathers. `lit` is how much of its own light is awake.

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import Canvas, shifted, specks  # noqa: E402
from kit import h, ramp  # noqa: E402

HUES = {
    "violet": ramp("#160b2e", "#2a1656", "#4a2590", "#7440c8", "#a56df0", "#d6a8ff", "#f8e8ff", "#ffffff"),
    "rose": ramp("#2a0b28", "#551540", "#8c2560", "#c84484", "#f0729e", "#ffabc0", "#ffe4ea", "#ffffff"),
    "blue": ramp("#081433", "#0f2a63", "#18509c", "#2a80cf", "#52b2ee", "#9adcff", "#e6f9ff", "#ffffff"),
    "aqua": ramp("#06222c", "#0c414c", "#13696f", "#239c94", "#4fcfb4", "#9bf2d2", "#e6fff2", "#ffffff"),
    "gold": ramp("#2c1410", "#5c2d16", "#96541a", "#d0862a", "#f6bc48", "#ffe28a", "#fff7d6", "#ffffff"),
    "jade": ramp("#0a2418", "#134a28", "#24783a", "#48ac4c", "#86d860", "#c6f594", "#f2ffd8", "#ffffff"),
}
GLOWS = {"violet": (0.78, 0.46, 1.25), "rose": (1.25, 0.50, 0.78), "blue": (0.34, 0.74, 1.30), "aqua": (0.34, 1.15, 0.98), "gold": (1.28, 0.88, 0.36), "jade": (0.60, 1.20, 0.50)}


def spire(c, x, y, wide, high, tones, lean=0.0, lit=0.0, seed=0, tip=None):
    """One crystal with its foot at (x, y): `wide` across, `high` to its shoulders and `tip` more to its point, leaning `lean` pixels for each up."""
    tip = wide * 0.95 if tip is None else tip
    L = lambda u, v: (x + u + lean * v, y - v)                                    # a place on it: across, up
    w = wide / 2
    a, b = -w * 0.38, w * 0.46                                                    # where its two near edges are
    foot = wide * 0.20
    left = c.solid([L(-w, foot * 0.4), L(a, 0), L(a, high - foot * 0.2), L(-w, high + foot * 0.7)])
    mid = c.solid([L(a, 0), L(b, 0), L(b, high - foot * 0.2), L(a, high - foot * 0.2)])
    right = c.solid([L(b, 0), L(w, foot * 0.4), L(w, high + foot * 0.7), L(b, high - foot * 0.2)])
    top = (w * 0.06, high + tip)
    tl = c.solid([L(-w, high + foot * 0.7), L(a, high - foot * 0.2), L(*top)])
    tm = c.solid([L(a, high - foot * 0.2), L(b, high - foot * 0.2), L(*top)])
    tr = c.solid([L(b, high - foot * 0.2), L(w, high + foot * 0.7), L(*top)])
    whole = left | mid | right | tl | tm | tr
    if not whole.any(): return whole
    up = np.clip((y - c.y) / (high + tip), 0, 1)
    k = 0.95 * lit
    deep = 0.9 * lit * np.exp(-((up - 0.38) / 0.26) ** 2)                         # its light gathers in its heart
    c.lay(whole, 2.4 + k, tones, 1, 1.2, shine=False)
    for m, t in ((left, 3.6), (mid, 2.7), (right, 1.5), (tl, 5.0), (tm, 4.2), (tr, 2.6)):
        c.tone[m] = (t - 0.9 * (1 - up) * (1 - lit) + k + deep)[m] if isinstance(up, np.ndarray) else t
    for p, q, t in ((L(a, 0), L(a, high - foot * 0.2), 5.2), (L(a, high - foot * 0.2), L(*top), 6.2), (L(-w, high + foot * 0.7), L(a, high - foot * 0.2), 6.0), (L(a, high - foot * 0.2), L(b, high - foot * 0.2), 5.4), (L(b, high - foot * 0.2), L(w, high + foot * 0.7), 3.6), (L(b, 0), L(b, high - foot * 0.2), 3.4), (L(-w, high + foot * 0.7), L(*top), 6.4)):
        c.line([p, q], t + k * 0.5, only=whole)
    if wide > 6:                                                                 # a flaw or two inside it, and a glint
        for q in range(int(wide // 4)):
            u, v = (h(seed, q, 1) - 0.62) * w, high * (0.2 + 0.6 * h(seed, q, 2))
            X, Y = L(u, v)
            for d in range(2 + int(h(seed, q, 3) * 3)): c.dot(X + d, Y - d, 4.6 + k)
        X, Y = L(-w * 0.66, high * 0.72)
        for d in range(max(2, int(high * 0.16))): c.dot(X + lean * d, Y - d, 6.8)
    if lit > 0.05: c.shine[whole] = True
    return whole


ROCKY = ramp("#14202a", "#22343f", "#344c56", "#4b6870", "#6a888c", "#93b0ae", "#c4dad2")


def cluster(kind="violet", seed=0, size=1.0, lit=0.0, n=5, second=None, bed=ROCKY):
    """Some of them out of one foot: a tall one, lesser ones leaning away from it on every side, the near ones shortest."""
    W = int(46 * size) + 14
    c = Canvas(W, int(64 * size) + 14, W // 2, int(54 * size) + 8)
    if bed is not None:                                                          # the lump of rock they come out of
        a = np.arctan2(c.y + 2.5 * size, c.x)
        r = np.hypot(c.x / (15.5 * size), (c.y + 2.6 * size) / (7.4 * size)) + 0.16 * np.sin(a * 5 + seed) + 0.10 * np.sin(a * 9 + seed * 2)
        m = r < 1; c.lay(m, 3.4 - 1.6 * np.clip(c.x / (16 * size), -1, 1) - 1.4 * np.clip((c.y + 2) / (6 * size), -1, 1) + (specks(c.x // 3 + 40, c.y // 3 + 40, seed) - 0.5) * 1.4, bed, 0)
        c.tone[m & ~shifted(m, 0, 1)] += 1.0; c.tone[m & ~shifted(m, 0, -1)] = 0.4
    order = []
    for k in range(n):
        if k == 0: order.append((0.0, -3.0 * size, 12.5 * size, 30 * size, 0.04 * (h(seed, 1) - 0.5), 0)); continue
        a = (k - 1 + h(seed, k, 5) * 0.5) / (n - 1) * 2 * np.pi + h(seed, 7) * 6.28
        r = (8.0 + 3.0 * h(seed, k, 6)) * size
        X, Y = np.cos(a) * r * 1.10, np.sin(a) * r * 0.50 - 3.0 * size
        order.append((X, Y, (6 + 3.4 * h(seed, k, 8)) * size, (8 + 11 * h(seed, k, 9) - 5 * np.sin(a)) * size, np.cos(a) * 0.38, k))
    for (X, Y, w, hi, lean, k) in sorted(order, key=lambda q: q[1]):
        spire(c, X, Y, w, max(3, hi), HUES[second] if second and k % 3 == 2 else HUES[kind], lean, lit, seed * 7 + k)
    return c.done()


def shards(kind="violet", seed=0, lit=0.0):
    """Small ones, a hand high, in a crack of the floor."""
    c = Canvas(30, 26, 15, 20)
    for k in range(3 + seed % 3): spire(c, (h(seed, k, 1) - 0.5) * 14, -(1 - k / 5) * 5, 3 + 2.4 * h(seed, k, 2), 2 + 5 * h(seed, k, 3), HUES[kind], (h(seed, k, 4) - 0.5) * 0.7, lit, seed + k)
    return c.done()


if __name__ == "__main__":
    from PIL import Image
    im = np.zeros((190, 380, 3), np.float32) + np.array([44, 58, 66])
    def put(sg, x, y):
        s = sg[0]; ys, xs = np.nonzero(s.on); im[ys - s.oy + y, xs - s.ox + x] = s.rgb[ys, xs]
    for k, name in enumerate(HUES):
        put(cluster(name, k + 1, 1.0, 0.0), 34 + k * 62, 66); put(cluster(name, k + 1, 1.0, 1.0), 34 + k * 62, 140); put(shards(name, k, 0), 24 + k * 62, 176); put(shards(name, k + 3, 1), 48 + k * 62, 176)
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((1900, 950), 0).save(sys.argv[1])
