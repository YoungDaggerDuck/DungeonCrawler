#!/usr/bin/env python3
"""
The wall of deeprock. The owner, of the one before: "nice but nowhere near as good as slate! Try to really iterate,
perfect. Right level of detail and 3d look".

What was wrong with that one: its planes were only painted. Slate is right because it is built, and what is seen follows
from how it is built. So deeprock is built too: great blocks pressed against each other until their corners broke off,
some standing farther out than others, small pieces caught between them, and behind the gaps more of the same, in the
dark. It is made here as a relief, four times as fine as the picture, and then it is seen from above as everything in
the game is, so that the top of a block that stands out is seen and its underside is not; lit from the upper left, with
the shade one block throws on the next; and only then is it put into the game's few tones. The larger faces are cut
through the bands that the polished floor has too.

Slate is thin and lies; this is thick and stands.

It is a strip that repeats after sixteen blocks, eight different ones, and a square for the top, so the game can keep it
as numbers and look them up by the place in the world, as it does with the slabs of the temple.
"""

import cv2
import numpy as np

import grounds as N

F = np.float32
H = N.hash_
S, WIDE, STRIPS = 4, 256, 8                                       # how much finer the relief is than the picture; how long a strip is; how many there are

ROW = lambda s: np.array([[int(c[i:i + 2], 16) for i in (1, 3, 5)] for c in s.split()], F)
WINE = ROW("#0c0511 #190919 #290e25 #3b1431 #501d3e #69294c #873d5e #ab5c75 #d9959f")
TONES = np.stack([WINE] + [WINE * 0.78 + ROW(s) * 0.22 for s in (
    "#0a0814 #15101f #211930 #302341 #413154 #55426a #6e5a83 #8f7ca1 #bcadc8",
    "#0f0708 #1f0c0c #341414 #4b1f1c #652d27 #813f35 #9e5847 #bd7c63 #e2b293",
    "#0b0a0f #16141b #221f29 #312c39 #433d4b #57505f #706877 #918997 #bfb8c4")])                      # wine red, and blocks that run to violet, to rust, to grey

_l = np.array([-0.50, 0.66, 0.58]); LIGHT = _l / np.linalg.norm(_l)                                    # from the left, from above, from before the wall


def nearest(x, z, C):
    """Of all the pieces round a place the one it is of: which, its middle, how large it is."""
    best = np.full(x.shape, 1e9); cu, cv, cr, who = np.zeros(x.shape), np.zeros(x.shape), np.zeros(x.shape), np.zeros(x.shape, int)
    for (u, v, r, w) in C: d = (x - u) ** 2 + (z - v) ** 2 - r * r; m = d < best; best = np.where(m, d, best); cu, cv, cr, who = np.where(m, u, cu), np.where(m, v, cv), np.where(m, r, cr), np.where(m, w, who)
    return who, cu, cv, cr, best


def packed(x, z, wide, tall, seed, size, share, large, small):
    """Pieces packed against each other, large ones and what lies between them. It repeats after `wide`, and after `tall` if that is said."""
    nx = int(round(wide / size)); gx = wide / nx; nz = int(round(tall / size)) if tall else 0; gz = tall / nz if tall else size; i, j = np.floor(x / gx).astype(int), np.floor(z / gz).astype(int); C = []
    for q in range(-3, 4):
        for p in range(-3, 4):
            I, J = np.mod(i + p, nx), np.mod(j + q, nz) if tall else j + q; u, v = (i + p + 0.5 + 0.8 * (H(I, J, seed) - 0.5)) * gx, (j + q + 0.5 + 0.8 * (H(I, J, seed + 1) - 0.5)) * gz; k = H(I, J, seed + 3); C.append((u, v, np.where(H(I, J, seed + 2) < share, large[0] + (large[1] - large[0]) * k, small[0] + (small[1] - small[0]) * k), I * 1000 + J + 500))
    return C


def stacked(x, z, wide, seed, size=11.5):
    """The same for the front of a wall, whose blocks are whole: they stand in two rows, one on the other, no joint over another, and here and there one that is as high as the wall."""
    n = int(round(wide / size)); g = wide / n; i = np.floor(x / g).astype(int); C = []
    for p in range(-4, 5):
        for row in (0, 1): I = np.mod(i + p, n); q = lambda k: H(I * 2 + row, 7, seed + k); tall_ = H(I * 2, 9, seed) < 0.24; r = np.where(tall_, 10.0 if row else 0.0, 4.5 + 3.2 * q(3)); C.append(((i + p + 0.25 + 0.5 * row + 0.62 * (q(1) - 0.5)) * g, np.where(tall_ & (row == 1), 8.6, 4.0 + 8.4 * row + 3.4 * (q(2) - 0.5)), r, I * 2 + row))
    return C


def cut(x, z, wide, tall, seed, size=11.0, share=0.5, large=(9.0, 14.0), small=(5.5, 9.0), deep=0.0, out=(1.8, 4.7), joint=(-0.6, 2.2), corners=2, steep=(0.35, 1.0), keep=(0.40, 0.95), lean=0.38, fast=0.42):
    """
    The blocks: how far out each place of them stands. A block has a face that leans a little, corners cut off by planes, and sides that go down into the joint. Most joints are deep; but two blocks in five hold fast to each other still, with a crease between them and no more: so it is one rock that broke, and no heap of stones.
    """
    front = not (tall or deep); C = stacked(x, z, wide, seed, size) if front else packed(x, z, wide, tall, seed, size, share, large, small); who, cu, cv, cr, best = nearest(x, z, C); h = lambda k: H(who, k, seed + 9); far_ = lambda w: out[0] + (out[1] - out[0]) * H(w, 0, seed + 9); far = far_(who); u, v = x - cu, z - cv
    D = far + lean * (h(1) - 0.5) * u + (0.03 - 0.16 * h(2)) * v; flat = D.copy(); half = np.clip(cr, 5, 11) * 0.8
    for k in range(corners): a = 6.2832 * h(3 + 3 * k); D = np.minimum(D, far + 0.1 - (steep[0] + (steep[1] - steep[0]) * h(5 + 3 * k)) * (u * np.cos(a) + v * np.sin(a) - (keep[0] + (keep[1] - keep[0]) * h(4 + 3 * k)) * half))
    for (a, b, r, w) in C: g = np.hypot(a - cu, b - cv); e = np.where(g > 0.01, ((x - a) ** 2 + (z - b) ** 2 - r * r - best) / (2 * np.maximum(g, 0.01)), 1e9); holds = H(np.minimum(who, w), np.maximum(who, w), seed + 8) < fast; D = np.minimum(D, np.where(holds, 0.60 * np.minimum(far, far_(w)) + 1.5 * e, joint[0] + joint[1] * e))
    if front:                                                                                         # where each block ends above, by a height and a slant of its own, over the line of the wall's top or under it; and how far it goes down before the floor hides it
        up, foot = 16.2 + np.where(h(21) < 0.5, -4.6 * h(22), 4.2 * h(22)) + 0.62 * (h(23) - 0.5) * u, -2.2 + 3.2 * h(24) + 0.3 * (h(26) - 0.5) * u; D = np.minimum(D, joint[0] + joint[1] * (up - z)); D = np.where((z > up + 0.1) | (z < foot), -99.0, D)
    return D - deep, who, u, v, D > flat - 0.02, h


def blur(D, s, tall): return cv2.GaussianBlur(np.pad(D, ((60, 60), (60, 60)), mode="wrap") if tall else np.pad(np.pad(D, ((0, 0), (60, 60)), mode="wrap"), ((60, 60), (0, 0)), mode="edge"), (0, 0), s * S)[60:-60, 60:-60]


def lit(D, tall):
    """The light on a relief: how much a place looks to it, whether something stands in its way, how deep it lies among its neighbours, and where a ridge is."""
    wrap = (lambda a, k: np.roll(a, k, 0)) if tall else (lambda a, k: np.vstack([a[-k:], np.repeat(a[-1:], -k, 0)]) if k < 0 else np.vstack([np.repeat(a[:1], k, 0), a[:-k]])); Dx, Dz = (np.roll(D, -1, 1) - np.roll(D, 1, 1)) * S / 2, (wrap(D, -1) - wrap(D, 1)) * S / 2; n = np.sqrt(Dx ** 2 + Dz ** 2 + 1); d = np.clip((-Dx * LIGHT[0] - Dz * LIGHT[1] + LIGHT[2]) / n, 0, 1); shade = np.zeros_like(D)
    for t in np.arange(0.5, 9, 0.5): a, b = int(round(t * LIGHT[0] * S)), int(round(t * LIGHT[1] * S)); shade = np.maximum(shade, np.clip(1.2 * (np.roll(wrap(D, -b), -a, 1) - D - t * LIGHT[2]), 0, 1))
    return d, 1 - shade, np.clip(blur(D, 1.2, tall) - D, 0, 3) + np.clip(blur(D, 3.0, tall) - D, 0, 3), np.clip(D - blur(D, 0.6, tall), 0, 1), np.clip(-Dz / n, 0, 1)


def built(x, z, wide, tall, seed, **how):
    """The relief, how light it is, which of the four stones each place is of, and which block."""
    D, who, u, v, face, h = cut(x, z, wide, tall, seed, **how); B, who2, _, _, _, h2 = cut(x, z, wide, tall, seed + 31, 7.0, 0.25, (4.5, 7.0), (0.5, 3.0), 3.0); B = B if tall else np.where((z > 16.2 + 1.6 * (H(who2, 25, seed) - 0.5)) | (z < 0.6), -99.0, B); under = B > D; D = np.maximum(D, B); none = D < -50; d, open_, low, ridge, up = lit(np.maximum(D, -2.4), tall); D = np.where(none, -99.0, D)
    T = 0.2 + 4.9 * d * (0.42 + 0.58 * open_) + 0.8 * up - 0.55 * np.clip(low, 0, 4) + 1.7 * ridge * (d > 0.35) * open_ + 0.9 * (np.where(under, h2(12), h(12)) - 0.5) - 0.7 * under
    r = np.hypot(u - 26 * np.cos(6.2832 * h(14)), v - 26 * np.sin(6.2832 * h(14))) + 40; w = np.mod(r + 3 * h(15), 3.6 + 1.6 * h(16)); band = face & ~under & (h(17) < 0.42); T = np.where(band & (w < 0.95), T + 0.95, np.where(band & (w > 1.9) & (w < 2.7), T - 0.6, T)); q = np.where(under, h2(13), h(13)); return D, T, np.where(q < 0.46, 0, np.where(q < 0.70, 1, np.where(q < 0.90, 2, 3))), np.where(under, -1 - who2, who)


def down(a): m, n = a.shape; return a.reshape(m // S, S, n // S, S).mean((1, 3))


def most(k): m, n = k.shape; return np.argmax(np.stack([down((k == i).astype(F)) for i in range(4)]), 0)


def over(D, T, K, who, rows, drop, high=1.0, first=0.0):
    """
    What is seen of a relief from above, in the picture's own pixels: a place that stands out is seen lower down, and hides what is under it. The light is the mean of what a pixel holds, made a little crisper, as somebody would who draws it by hand: an edge is a line and not a blur. `first`: how far over the picture's first row the relief begins. Also given: where there is anything of it at all.
    """
    m, n = D.shape; at = high * (m - np.arange(m) - 0.5)[:, None] - first * S + drop * np.maximum(D, -0.6) * S; seen = np.full((rows * S, n), -1); cols = np.arange(n)
    for i in range(m - 1):
        there = (D[i] > -50) & (D[i + 1] > -50)
        for q in range(8): r = np.floor(at[i] + (at[i + 1] - at[i]) * q / 8).astype(int); ok = there & (r >= 0) & (r < rows * S); seen[r[ok], cols[ok]] = i
    on = seen >= 0; get = lambda A: np.where(on, A[np.maximum(seen, 0), cols[None]], 0); share = down(on.astype(F)); t = down(get(T)) / np.maximum(share, 0.05); k = most(np.where(on, get(K), -1)); w = share + 1e-3; soft = cv2.GaussianBlur(np.pad(t * w, 4, mode="edge").astype(F), (0, 0), 1.0)[4:-4, 4:-4] / cv2.GaussianBlur(np.pad(w, 4, mode="edge").astype(F), (0, 0), 1.0)[4:-4, 4:-4]; return t + 0.75 * (t - soft), k, share > 0.5


_kept = {}
FLAT = dict(size=16.0, share=0.5, large=(11.0, 17.0), small=(8.0, 12.0), lean=0.10, corners=1, steep=(0.25, 0.5), keep=(0.75, 1.15), out=(2.6, 4.0), fast=0.62)          # the rock as the top of the wall has it: broad and level, for that is where it was pressed


ABOVE, BELOW = 6, 4                                              # how many rows over the line of the top, and under the foot, a front may reach


def fronts():
    if "f" not in _kept:
        x, z = np.meshgrid((np.arange(WIDE * S) + 0.5) / S, -5 + (np.arange(27 * S) + 0.5) / S); a = [over(*built(x, z, WIDE, 0, 100 + 57 * s), ABOVE + 16 + BELOW, 0.66, 0.86, 22 * 0.86 - 16 * 0.86 - ABOVE) for s in range(STRIPS)]; _kept["f"] = [np.stack([r[i] for r in a]) for i in range(3)]
    return _kept["f"]


def tops():
    if "t" not in _kept: x, z = np.meshgrid((np.arange(WIDE * S) + 0.5) / S, (np.arange((WIDE + 16) * S) + 0.5) / S); _kept["t"] = [a[8:-8] for a in over(*built(x, z, WIDE, WIDE, 911, **FLAT), WIDE + 16, 0.45)]
    return _kept["t"]


def front(x, ty, row):
    """`row`: from `-ABOVE` over the upper line of the front to `BELOW` under its foot. How light, of which stone, and whether there is anything of the front there."""
    s, a = (H(ty, 3, 761) * STRIPS).astype(int), np.mod(x + (WIDE * H(ty, 5, 762)).astype(int), WIDE); return [k[s, row + ABOVE, a] for k in fronts()]


def above(x, y): T, K, _ = tops(); x, y = x.astype(int), y.astype(int); return T[y % WIDE, x % WIDE], K[y % WIDE, x % WIDE]


def outline(x, y):
    """How far the edge of the top is moved there, by whole plates: out, over the floor, or in."""
    who, _, _, _, _ = nearest(x, y, packed(x, y, WIDE * 8, WIDE * 8, 977, 8.5, 0.4, (5.0, 7.5), (1.0, 4.0))); return np.array([-2.2, -1.2, 0.0, 0.8, 1.6, 2.6, 3.2])[(H(who, 3, 978) * 7).astype(int)]


def side(a, ty, row): k = int(np.floor((row + 5 * float(H(a, ty, 981))) / 5.0)); return (-2, -1, 0, 1, 1, 2, 3)[int(7 * float(H(a * 31 + k, ty, 982)))]


def level(T, K):
    """The top: the same rock in the light that falls from above, a little colder and greyer than the front."""
    c = paint(T, K); g = c.mean(-1, keepdims=True); return c * 0.80 + g * np.array([0.19, 0.18, 0.235], F)


def paint(T, K): return TONES[np.clip(K, 0, 3), np.clip(np.round(T), 0, 8).astype(int)]
