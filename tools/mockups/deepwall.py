#!/usr/bin/env python3
"""
The wall of deeprock, begun afresh, five ways to choose from. The owner, of the ones before: "Top and sides don't really
match, looks unnatural", "edges between top and sides are too straight and flat", "the actual 3d should only be very
subtle, maybe even less than slate".

So there is one thing here that all five share, and one in which they differ.

What they share is how a wall is lit (`dressed`). The rock is one: what runs over its top runs on over the edge and down
the front, for it is told from the place on the picture and from nothing else. Top and front differ by the light alone,
and hardly by more than a tone and a half. The edge between them, the outline at the sides and the foot are uneven by the
rock's own pieces: each a pixel or two farther out or in than its neighbour, never by the pixel.

What they differ in is the rock (`ROCKS`): cracked, banded, in fitted blocks, full of crystals, or dark as glass.
"""

import cv2
import numpy as np

import grounds as N
from brush import field

F = np.float32
H = N.hash_

ROW = lambda s: np.array([[int(c[i:i + 2], 16) for i in (1, 3, 5)] for c in s.split()], F)
WINE = ROW("#0f0812 #1b0e1c #291528 #3a1c34 #4c2641 #623250 #7e4562 #a06077 #c78a98")
PLUM = ROW("#0d0913 #17111f #231b30 #322741 #433554 #57466a #715d82 #907c9d #b4a4be")
RUST = ROW("#110809 #1f0f12 #31181c #462328 #5c3035 #754044 #935757 #b4756f #d49e92")
GREY = ROW("#0e0b10 #19151c #25202a #332d39 #443d4a #58505e #706775 #8d8490 #b0a8b1")
GLASS = ROW("#0a070e #120b17 #1b1020 #26152a #341c36 #482a49 #665070 #9184a6 #c9c2dc")
EMBER = ROW("#0c070c #180a11 #260e18 #371421 #4c1c2c #66293a #875160 #ab8596 #d8c0cf")


GARNET = ROW("#120810 #210c18 #351324 #4a1a2e #61263b #7a354a #94495d #b06675 #cf9598")


def pieces(X, Y, size, seed, jitter=0.86, warp=0.0):
    """Pieces side by side: for each place a number for its piece and one for the piece across its nearest edge, how far that edge is, which way it lies, and the middle of the piece."""
    x, y = (X + warp * 2 * (field(X, Y, 9, seed + 5) - 0.5) + 0.45 * warp * 2 * (field(X, Y, 4, seed + 6) - 0.5), Y + warp * 2 * (field(X, Y, 9, seed + 7) - 0.5) + 0.45 * warp * 2 * (field(X, Y, 4, seed + 8) - 0.5)) if warp else (X, Y); i, j = np.floor(x / size).astype(int), np.floor(y / size).astype(int); C = []
    for q in range(-2, 3):
        for p in range(-2, 3): I, J = i + p, j + q; C.append((((I + 0.5 + jitter * (H(I, J, seed) - 0.5)) * size).astype(F), ((J + 0.5 + jitter * (H(I, J, seed + 1) - 0.5)) * size).astype(F), H(I, J, seed + 2)))
    a = np.full(X.shape, 1e9, F); px, py, own = (np.zeros(X.shape, F) for _ in range(3))
    for (u, v, o) in C: d = (x - u) ** 2 + (y - v) ** 2; m = d < a; a = np.where(m, d, a); px, py, own = np.where(m, u, px), np.where(m, v, py), np.where(m, o, own)
    e, other, dx, dy = np.full(X.shape, 1e9, F), np.zeros(X.shape, F), np.zeros(X.shape, F), np.zeros(X.shape, F)
    for (u, v, o) in C: g = np.hypot(u - px, v - py); t = np.where(g > 0.01, ((x - u) ** 2 + (y - v) ** 2 - a) / (2 * np.maximum(g, 0.01)), 1e9); m = t < e; e = np.where(m, t, e); other = np.where(m, o, other); dx, dy = np.where(m, (u - px) / np.maximum(g, 0.01), dx), np.where(m, (v - py) / np.maximum(g, 0.01), dy)
    return own, other, e, dx, dy, x - px, y - py


def number(o, k): return np.mod(o * (37.13 + 11.7 * k) + 0.37 * k, 1.0)                              # more numbers out of a piece's one
def pair(a, b, k=0): return np.mod((a + b) * (53.7 + 9.1 * k), 1.0)                                  # one that both sides of an edge agree on
def bit(X, Y, size, seed): return 2 * (field(X, Y, size, seed) - 0.5)


def seam(T, e, lit, open_, deep_=2.6, lip=1.15, wide=0.72):
    """A joint or a crack, drawn as one is: a pixel of dark, and on the side that looks to the light a pixel of light beside it."""
    T = np.where((e >= wide) & (e < wide + 1.05) & (lit > 0.08) & open_, np.maximum(T, 0) + lip + 0.25, T); return np.where((e < wide) & open_, np.minimum(T, 0.3) - deep_, T)


def cracked(X, Y):
    """One mass, smooth and heavy, and a few long cracks through it. Along some of them it has gone to splinters, and there lies all the detail; between them there is none."""
    own, other, e, dx, dy, u, v = pieces(X, Y * 1.08, 27.0, 1101, 0.95, 3.0); q = pair(own, other); lit = -(0.6 * dx + 0.8 * dy); open_ = q < 0.86; near = 1 - np.clip(e / (3.0 + 7.0 * field(X, Y, 19, 1117)), 0, 1); own2, other2, e2, dx2, dy2, u2, v2 = pieces(X, Y, 9.0, 1121, 0.9, 1.0); splint = (near > 0.02) & (field(X, Y, 21, 1118) > 0.46) & open_
    T = 0.55 * (own - 0.5) + 0.35 * bit(X, Y, 18, 1112); T = np.where(splint, T + 1.5 * (own2 - 0.5), T); T = seam(T, np.where(splint, e2, 9.0), -(0.6 * dx2 + 0.8 * dy2), pair(own2, other2) < 0.80, 1.7, 0.85, 0.6); T = seam(T, e, lit, open_, 1.85); k = number(own, 1); return T, np.where(k < 0.55, 0, np.where(k < 0.82, 1, 2)), np.where(splint, own2, own), (e < 0.72) & open_, np.where(splint, u2, u)


def banded(X, Y, crack=2.2, lip=0.9):
    """Rock that was soft once and flowed: broad bands and thin lines, that close round an eye and are put out of line where the rock has slipped."""
    own, other, e, dx, dy, u, v = pieces(X, Y, 30.0, 1201, 0.92, 2.2); w = Y * 0.36 + X * 0.08 + 7.4 * bit(X, Y * 1.2, 34, 1211) + 1.1 * bit(X, Y, 12, 1212) + 2.6 * (own - 0.5) * 2; g = np.hypot(np.gradient(w, axis=1), np.gradient(w, axis=0)) + 0.06; big = np.floor(w / 5.0).astype(int); a = np.mod(w, 5.0); T = 1.7 * (H(big, 3, 1213) - 0.5)
    for (at, tone, k, share) in ((0.0, 1.5, 1, 0.9), (1.05, -0.9, 2, 0.6), (2.0, 0.95, 3, 0.7), (3.0, -0.9, 4, 0.5), (3.9, 0.9, 5, 0.55)): T = np.where((np.abs(a - at - 0.55 * g) < 0.52 * g) & (H(big, k, 1214) < share), T + tone, T)
    T = seam(T, e, -(0.6 * dx + 0.8 * dy), pair(own, other) < 0.62, crack, lip, 0.66); k = H(big, 7, 1215); return T, np.where(k < 0.40, 0, np.where(k < 0.74, 1, 2)), own, (e < 0.66) & (pair(own, other) < 0.62), u


def packed(X, Y, size, seed, share, large, small):
    """Pieces large and small, pressed together: as `pieces`, and how large each is."""
    i, j = np.floor(X / size).astype(int), np.floor(Y / size).astype(int); C = []
    for q in range(-3, 4):
        for p in range(-3, 4): I, J = i + p, j + q; k = H(I, J, seed + 3); C.append((((I + 0.5 + 0.8 * (H(I, J, seed) - 0.5)) * size).astype(F), ((J + 0.5 + 0.8 * (H(I, J, seed + 1) - 0.5)) * size).astype(F), np.where(H(I, J, seed + 2) < share, large[0] + (large[1] - large[0]) * k, small[0] + (small[1] - small[0]) * k), H(I, J, seed + 4)))
    a = np.full(X.shape, 1e9, F); px, py, own, big = (np.zeros(X.shape, F) for _ in range(4))
    for (u, v, r, o) in C: d = (X - u) ** 2 + (Y - v) ** 2 - r * r; m = d < a; a = np.where(m, d, a); px, py, own, big = np.where(m, u, px), np.where(m, v, py), np.where(m, o, own), np.where(m, r, big)
    e, other, dx, dy = np.full(X.shape, 1e9, F), np.zeros(X.shape, F), np.zeros(X.shape, F), np.zeros(X.shape, F)
    for (u, v, r, o) in C: g = np.hypot(u - px, v - py); t = np.where(g > 0.01, ((X - u) ** 2 + (Y - v) ** 2 - r * r - a) / (2 * np.maximum(g, 0.01)), 1e9); m = t < e; e = np.where(m, t, e); other = np.where(m, o, other); dx, dy = np.where(m, (u - px) / np.maximum(g, 0.01), dx), np.where(m, (v - py) / np.maximum(g, 0.01), dy)
    return own, other, e, dx, dy, X - px, Y - py, big


def fitted(X, Y):
    """Pieces, large ones and what lies between, that were pressed against each other until nothing fits in the joint. Some have the bands that the floor has."""
    x, y = X + 1.5 * bit(X, Y, 9, 1305), Y + 1.5 * bit(X, Y, 9, 1306); own, other, e, dx, dy, u, v, big = packed(x, y * 1.06, 10.5, 1301, 0.45, (8.5, 12.5), (2.0, 6.0)); q = pair(own, other); lit = -(0.6 * dx + 0.8 * dy); T = 1.15 * (own - 0.5) + 0.2 * bit(X, Y, 7, 1311); T = np.where((e < 1.6) & (lit < -0.25), T - 0.5, T); T = seam(T, e, lit, q < 0.80, 2.5, 1.2, 0.68); T = seam(T, e, lit, q >= 0.80, 0.9, 0.5, 0.6)
    s = np.hypot(u - 24 * np.cos(6.28 * number(own, 3)), v - 24 * np.sin(6.28 * number(own, 3))); a = np.mod(s, 3.6 + 1.4 * number(own, 5)); line = (number(own, 4) < 0.34) & (e > 1.9) & (big > 7); T = np.where(line & (a < 0.95), T + 0.8, np.where(line & (a > 1.9) & (a < 2.7), T - 0.45, T)); k = number(own, 1); return T, np.where(k < 0.52, 0, np.where(k < 0.76, 1, np.where(k < 0.92, 2, 3))), own, e < 0.68, u


def garnets(X, Y):
    """Dark rock with garnets in it, as there is deep down: dull, of the rock's own red, one here and three there and then none for a while; and the grain of the rock goes round each, for it was pressed round them while they grew."""
    size = 11.5; i, j = np.floor(X / size).astype(int), np.floor(Y / size).astype(int); push, best = np.zeros(X.shape, F), np.full(X.shape, 9.0, F); gu, gv, gr, go, ga = (np.zeros(X.shape, F) for _ in range(5))
    for q in range(-2, 3):
        for p in range(-2, 3):
            I, J = i + p, j + q; h = lambda k: H(I, J, 1601 + k); cx, cy = (I + 0.5 + 0.62 * (h(0) - 0.5)) * size, (J + 0.5 + 0.62 * (h(1) - 0.5)) * size; there = field(cx.astype(F), cy.astype(F), 30, 1611) + 0.30 * (h(2) - 0.5) > 0.545; R = np.where(there, 2.0 + 2.7 * h(3) ** 1.3, 0.0); x, y = X - cx, Y - cy; a = 1.05 * (h(4) - 0.5); f = np.max([np.abs(x * np.cos(a + k * np.pi / 3) + y * np.sin(a + k * np.pi / 3)) for k in range(3)], 0); d = np.where(there, f / np.maximum(R, 0.1), 9.0); m = d < best; best = np.where(m, d, best); gu, gv, gr, go, ga = np.where(m, x, gu), np.where(m, y, gv), np.where(m, R, gr), np.where(m, h(5), go), np.where(m, a, ga); push += np.where(there, 2.4 * R * np.sign(y) * np.exp(-((x / (2.6 * R + 0.1)) ** 2 + (y / (1.9 * R + 0.1)) ** 2)), 0)
    w = (Y + 0.14 * X - 0.60 * push) * 0.42 + 3.0 * bit(X, Y, 30, 1612); a, n = np.mod(w, 2.7), np.floor(w / 2.7).astype(int); T = 0.9 * (H(n, 1, 1616) - 0.5) + np.where(a < 0.46, 0.85, np.where((a > 1.35) & (a < 1.80), -0.70, 0.0)) * (H(n, 2, 1616) < 0.8); K = np.where(H(n, 3, 1616) < 0.38, 1, 0); own, other, e, dx, dy, u, v = pieces(X, Y, 26.0, 1651, 0.92, 2.4); on = best < 1.0; open_ = (pair(own, other) < 0.62) & (best * gr > gr + 1.2); T = seam(T, e, -(0.6 * dx + 0.8 * dy), open_, 2.2, 0.9, 0.68)
    edge = best * gr - gr; T = np.where((edge >= 0) & (edge < 0.95) & (gr > 0), np.where(gu * 0.6 + gv * 0.8 > 0, -2.0, -0.9), T); side = np.mod(np.round((np.arctan2(gv, gu) - ga) / (np.pi / 3)), 6); c = np.cos(side * np.pi / 3 + ga - np.arctan2(-0.8, -0.6)); T = np.where(on, np.where(best < 0.52, 0.55, 0.30 + 1.25 * c) + 0.4 * (go - 0.5), T); K = np.where(on, 2, K); return T, K, own, (e < 0.68) & open_, u


def glass(X, Y, size=11.0):
    """Rock that cooled too fast to grow anything: black as glass, and it breaks as glass does, in long shards that lie across each other. In a shard one sees a little way: a sheen goes over it aslant, and far in some of them there is red."""
    c, s = np.cos(0.62), np.sin(0.62); x, y = (X * c + Y * s) * 0.62, (-X * s + Y * c) * 1.05; own, other, e, dx, dy, u, v = pieces(x, y, size, 1501, 0.92, 0.0); gx, gy = dx * 0.62 * c - dy * 1.05 * s, dx * 0.62 * s + dy * 1.05 * c; n = np.hypot(gx, gy) + 1e-6; lit = -(0.6 * gx + 0.8 * gy) / n; e = e / n
    a = 6.28 * number(own, 3); w = (u * np.cos(a) + v * np.sin(a)) / (0.545 * size); T = -0.50 + 1.05 * np.clip(w, -1, 1) + 0.8 * (own - 0.5); b = w - 0.9 * (number(own, 5) - 0.5); T = np.where((np.abs(b) < 0.20) & (number(own, 4) < 0.50), T + 0.9, np.where((np.abs(b - 0.42) < 0.07) & (number(own, 4) < 0.50), T + 0.6, T)); q = pair(own, other); there = field(X, Y, 9, 1524) > 0.46; T = np.where((e < 0.95) & (lit > 0.12), np.where((q < 0.42) & there, 2.3, np.where(q < 0.75, 0.9, 0.2)), T); T = np.where((e < 0.95) & (lit < -0.12), T - 1.0, T)
    red = field(X, Y * 1.2, 19, 1522) * 0.75 + 0.25 * number(own, 6); return T, np.where(red > 0.575, 2, np.where(red > 0.50, 1, 0)), own, np.zeros(X.shape, bool), u


def marble(X, Y):
    """`glass` in fewer and larger shards: the owner, of the marble walls: "fewer larger slabs"."""
    return glass(X, Y, 17.5)


def sugared(X, Y, size=22.0, calm=0.92, bend=0.0, seed=1601):
    """The marble of the floor, standing: great slabs, few of them, calm in themselves; a broad sheen aslant over some, a thin light on an edge here and there, and a glint where a grain lies right."""
    c, s = np.cos(0.62), np.sin(0.62); X1, Y1 = X + bend * bit(X, Y, 15, seed + 21), Y + bend * bit(X, Y, 15, seed + 22); x, y = (X1 * c + Y1 * s) * 0.66, (-X1 * s + Y1 * c) * 1.0; own, other, e, dx, dy, u, v = pieces(x, y, size, seed, 0.9, 0.0); gx, gy = dx * 0.66 * c - dy * s, dx * 0.66 * s + dy * c; n = np.hypot(gx, gy) + 1e-6; lit = -(0.6 * gx + 0.8 * gy) / n; e = e / n
    a = 6.28 * number(own, 3); w = (u * np.cos(a) + v * np.sin(a)) / (0.5 * size); T = calm * (-0.30 + 0.95 * np.clip(w, -1, 1) + 1.0 * (own - 0.5)); d = (u * 0.80 + v * 0.60) / size - 0.5 * (number(own, 5) - 0.5); on = number(own, 4) < 0.55; T = np.where(on & (np.abs(d) < 0.10), T + 0.75, np.where(on & (np.abs(d - 0.18) < 0.034), T + 0.65, T))
    q = pair(own, other); there = field(X, Y, 11, seed + 24) > 0.42; T = np.where((e < 0.95) & (lit > 0.12), np.where((q < 0.58) & there, 2.2, T + 0.6), np.where((e < 0.95) & (lit < -0.12), T - 0.75, T)); i, j = np.floor(X / 7).astype(int), np.floor(Y / 7).astype(int); g = (H(i, j, seed + 33) < 0.20) & (X - 7 * i == np.floor(H(i, j, seed + 34) * 7)) & (Y - 7 * j == np.floor(H(i, j, seed + 35) * 7)); T = np.where(g, 3.4, T)
    warm = field(X, Y * 1.2, 24, seed + 22) * 0.8 + 0.2 * number(own, 6); return T, np.where(warm > 0.60, 2, np.where(warm > 0.53, 1, 0)), own, np.zeros(X.shape, bool), u


def massive(X, Y):
    """And so great that one sees only a slab or two to a wall: nearly one mass."""
    return sugared(X, Y, 40.0, 0.50, 2.4, 1701)


def sandstone(X, Y):
    """`banded` in the colours of sand that turned to stone, its cracks a touch softer, as its floor is."""
    return banded(X, Y, 1.55, 0.75)


OCHRE = ROW("#2c1912 #472a1a #65401f #86592f #a4733f #c08f55 #d8ac70 #ecca93 #f9e6bd")
ROSE_ = ROW("#2e1613 #4a241b #6a3524 #8b4a30 #a96140 #c47c56 #da9b73 #ecbd98 #f9debf")
CREAM_ = ROW("#30241a #4d3a28 #6c5438 #8d724c #aa8f63 #c5ac7d #dcc799 #eedebb #fbf2da")
WHITE = ROW("#3f3e4c #59586a #757486 #9291a2 #aeadbb #c8c7d1 #dedde4 #f1f0f4 #ffffff")
HONEY = ROW("#494149 #665d64 #857b80 #a4999b #c1b6b4 #dad0ca #ede5dc #f9f5ec #ffffff")
BLACK_ = ROW("#0c0c12 #14141c #1d1d28 #282836 #353545 #48485a #6c6a78 #b9ac90 #f3e6c4")
BRONZE_ = ROW("#120e0e #1e1614 #2c201b #3d2c23 #513a2b #6d5038 #937050 #cfae78 #f8e6b8")
GREEN_ = ROW("#0c1a18 #132724 #1b3731 #254940 #315e51 #427766 #649a86 #a9cdb9 #e9f6ec")
JADE_ = ROW("#10231a #193324 #244730 #325e3e #44784f #5e9566 #86b68a #bddcb8 #f0faea")
BLUSH_ = ROW("#3a2430 #543544 #704859 #8e5f70 #aa7a88 #c497a1 #dab6ba #edd6d5 #fff7f4")
PEACH_ = ROW("#40282a #5e3b3a #7d504b #9c6a5f #b98777 #d1a591 #e4c2ae #f3dfd0 #fffaf2")
GOLD_ = ROW("#33231c #513722 #745030 #986e3c #b98c4a #d3aa60 #e6c680 #f4dfa8 #fdf3d4")


MIX = lambda a, b, k: a * (1 - k) + b * k
ROCKS = dict(cracked=(cracked, (WINE, MIX(WINE, PLUM, 0.45), MIX(WINE, RUST, 0.45)), 0.1), banded=(banded, (WINE, MIX(WINE, PLUM, 0.65), MIX(WINE, RUST, 0.55)), 0.0), fitted=(fitted, (WINE, MIX(WINE, PLUM, 0.5), MIX(WINE, RUST, 0.5), MIX(WINE, GREY, 0.5)), 0.05), garnets=(garnets, (MIX(PLUM, WINE, 0.35), MIX(PLUM, WINE, 0.65), GARNET), -0.15), glass=(glass, (GLASS, MIX(GLASS, EMBER, 0.55), EMBER), 0.25), sandstone=(sandstone, (OCHRE, CREAM_, ROSE_), -0.15), marble=(marble, (WHITE, MIX(WHITE, HONEY, 0.55), HONEY), 0.30), marble_r=(marble, (WHITE, MIX(WHITE, HONEY, 0.55), HONEY), 0.30), marble_rose_r=(marble, (BLUSH_, MIX(BLUSH_, PEACH_, 0.55), PEACH_), 0.30), marble_b=(sugared, (WHITE, MIX(WHITE, HONEY, 0.45), MIX(WHITE, HONEY, 0.85)), 0.62), marble_c=(massive, (WHITE, MIX(WHITE, HONEY, 0.45), MIX(WHITE, HONEY, 0.85)), 0.62), marble_rose_b=(sugared, (BLUSH_, MIX(BLUSH_, PEACH_, 0.45), MIX(BLUSH_, PEACH_, 0.85)), 0.55), marble_rose_c=(massive, (BLUSH_, MIX(BLUSH_, PEACH_, 0.45), MIX(BLUSH_, PEACH_, 0.85)), 0.55), marble_rose=(marble, (BLUSH_, MIX(BLUSH_, PEACH_, 0.55), PEACH_), 0.30), marble_green=(marble, (GREEN_, MIX(GREEN_, JADE_, 0.55), JADE_), 0.30), marble_black=(marble, (BLACK_, MIX(BLACK_, BRONZE_, 0.55), BRONZE_), 0.25))


def runs(s, row, seed, c, levels):
    at = lambda i: (i + 0.10 + 0.80 * H(i, row, seed)) * c; i = np.floor(s / c).astype(int); i = np.where(s < at(i), i - 1, i); q = H(i, row, seed + 1); return np.asarray(levels)[np.clip((q * len(levels)).astype(int), 0, len(levels) - 1)]


ROUGH = dict(marble_r=1.0, marble_rose_r=1.0)                                                        # whose edges are uneven in themselves too, and not by their pieces alone: where the pieces are large
STAND = {}                                                                                          # how light the top of a rock is and its front, where that is its own (else 4.60 and 3.30)
LAST = {}                                                                                           # where the rock that was painted last really is


def dressed(img, X, Y, wall, face, floor, m, dark, ground, name):
    """
    The wall, painted into `img`. `m`: where it is of this rock. The tiles say where there is wall; the rock says where exactly it ends. Its corners are worn round; its outline, its foot and the edge over the front go out and in with the pieces of the rock, a piece at a time. Then the light, which is all that tells top from front.
    """
    rock, rows, tone = ROCKS[name]; T, K, own, crack, along = rock(X, Y); rows = np.stack(rows); top0, (h_, w_) = wall & ~face, X.shape; roll = lambda a, dy, dx: np.pad(a, 5)[5 - dy:5 - dy + h_, 5 - dx:5 - dx + w_]; soft = lambda a, s: cv2.GaussianBlur(np.pad(a.astype(F), 8, mode="edge"), (0, 0), s)[8:-8, 8:-8]; n1 = lambda k, lo, hi: lo + (hi - lo) * np.mod(own * k, 1.0); yy = Y.astype(int); v = np.mod(yy, 16)
    # where the rock ends: by the tiles, its corners round, and by the piece that is there; no farther than three pixels from the tiles
    body = 6.2 * (soft(wall, 2.5) - 0.5); lean = 0.10 * (_u(own, X, Y)); rough = ROUGH.get(name, 0.0); uneven = rough * (1.5 * bit(X, Y, 9, 1951) + 0.8 * bit(X, Y, 4, 1952)) if rough else np.zeros(X.shape, F); solid = body + n1(23.9, -1.5, 2.3) + lean + uneven > 0; deep_in = cv2.distanceTransform(wall.astype(np.uint8), cv2.DIST_L2, 5) > 3.2; out_ = cv2.distanceTransform((~wall).astype(np.uint8), cv2.DIST_L2, 5) > 3.2; solid = (solid | deep_in) & ~out_ & (wall | floor); reach = cv2.dilate(m.astype(np.uint8), np.ones((7, 7), np.uint8)) > 0; solid &= reach
    # the edge over the front, asked of the piece that lies at the line: higher or lower, aslant, lower where a crack comes down over it and where the wall ends
    line = face & ~roll(face, 1, 0) & m; edge = np.full(X.shape, 99.0, F); ys, xs = np.nonzero(line)
    for (y, x) in zip(ys, xs):
        o = float(own[y, x]); k = -2.4 + 5.6 * ((o * 91.7) % 1.0) + 0.55 * (((o * 47.3) % 1.0) - 0.5) * float(np.clip(along[y, x], -9, 9)) + (1.3 if crack[y, x] or crack[max(0, y - 1), x] else 0); ends = [d for d in range(4) if (x - d - 1 < 0 or not wall[y + 8, x - d - 1]) or (x + d + 1 >= w_ or not wall[y + 8, x + d + 1])]; k += (2.6 - ends[0]) * 0.9 if ends and ends[0] < 3 else 0; k += 0.9 * float(uneven[y, x]); edge[max(0, y - 4):y + 20, x] = np.clip(np.round(k), -3, 6)
    for s in (1, 2, 3): edge = np.where((edge > 90) & floor, np.minimum(roll(edge - 99, 0, s) + 99, roll(edge - 99, 0, -s) + 99), edge)
    base = np.where(face | roll(face, 1, 0) | roll(face, 2, 0) | roll(face, 3, 0), 0, 0); r_ = np.where(v >= 12, v - 16, v); below = (roll(face, 1, 0) | roll(face, 2, 0) | roll(face, 3, 0)) & floor; r_ = np.where(face, v, np.where(below, 16 + v, r_)); front = solid & (edge < 90) & (r_ >= edge) & (r_ < 20); top = solid & ~front & ~below; front |= solid & below; side = top & (edge > 90); ds = cv2.distanceTransform((~side).astype(np.uint8), cv2.DIST_L2, 5); R = n1(17.3, 3.5, 6.0); dr = r_ - edge + 0.5; lap = front & ~below & ((ds <= n1(61.7, 0.0, 2.6)) | ((ds < R) & (dr < R) & ((R - ds) ** 2 + (R - dr) ** 2 > R * R))); front &= ~lap; top |= lap; edge = np.where(lap, 99.0, edge); all_ = top | front; gone = m & ~all_; LAST["all"] = all_; lee_ = roll(all_, 1, 0) | roll(all_, 0, 1) | roll(all_, 1, 1); lee2 = lee_ | roll(lee_, 1, 0) | roll(lee_, 0, 1); img[gone] = (ground * np.where(lee_, 0.62, np.where(lee2, 0.76, 1.0))[..., None])[gone]
    # the light
    t = tone + T + np.where(top, STAND.get(name, (4.60, 3.30))[0], STAND.get(name, (4.60, 3.30))[1] - 0.03 * np.clip(r_, 0, 18)); lip = top & roll(front, -1, 0); t = np.where(lip, np.maximum(t, 4.2) + 0.95, t); t = np.where(front & roll(top, 1, 0), t + 0.60, t); t = np.where(front & roll(top, 2, 0), t + 0.20, t); open_ = lambda dy, dx: all_ & ~roll(all_, dy, dx) & roll(floor | gone, dy, dx); t = np.where(top & (open_(1, 0) | open_(0, 1)), np.maximum(t, 4.3) + 1.15, t); t = np.where(front & open_(0, 1), t + 0.55, t); t = np.where(open_(0, -1), t - 0.8, np.where(all_ & roll(floor | gone, 0, -2), t - 0.35, t)); t = np.where(front & open_(-1, 0), t - 1.2, t)
    for (d, k) in ((1, 0.8), (2, 0.6), (3, 0.3)): t = np.where(front & roll(top & (edge > 90), 0, d), t - k, np.where(front & roll(top & (edge > 90), 0, -d), t - 0.6 * k, t))
    c = rows[np.clip(K, 0, len(rows) - 1), np.clip(np.round(t), 0, 8).astype(int)]; d_ = np.where(top0, dark, 1.0)[..., None]; img[all_] = (c * d_)[all_]; a = floor & ~all_ & roll(front, 1, 0); img[a] *= 0.66; b = floor & ~all_ & ~a & (roll(front, 2, 0) | roll(front, 1, 1) | roll(all_, 0, 1)); img[b] *= 0.82
    if name.startswith("marble"):                                                                    # its shade on the floor goes by where the rock is, not by the tiles: with none of it there is a pale strip between the two
        sh = np.clip(1.2 * soft(roll(all_, 2, 1), 1.8), 0, 1); near = cv2.dilate(all_.astype(np.uint8), np.ones((19, 19), np.uint8)) > 0; k_ = np.round((1 - 0.50 * sh) * 12) / 12; m_ = (floor | gone) & ~all_ & near; img[m_] = (ground * k_[..., None])[m_]


def _u(own, X, Y): return 6.0 * np.sin((X * np.cos(own * 77) + Y * np.sin(own * 77)) * 0.5 + own * 50)


FLOOR = ROW("#a5a2a9 #b5b2b7 #c5c2c5 #d3d1d2 #dfdddb #ebe9e5 #f6f4ef")


def marbled(X, Y):
    """The floor in marble: the same stone, trodden smooth: a tone or two lighter than its walls and calm. A soft light and dark lies in it, and long veins that run, part and fade; a hair of gold beside one in a while."""
    x, y = X + 9 * bit(X, Y, 23, 1851), Y + 9 * bit(X, Y, 23, 1852); t = 3.3 + 0.95 * bit(X, Y * 1.2, 46, 1841) + 0.30 * bit(X, Y, 12, 1842); n = field(x * 0.8 + 0.5 * y, y - 0.3 * x, 38, 1853) - 0.5; g = np.hypot(np.gradient(n, axis=1), np.gradient(n, axis=0)) + 1e-4; d = n / g; there = N.smooth(0.36, 0.56, field(X, Y, 27, 1854)); m = field(x * 0.6 - 0.7 * y, y + 0.4 * x, 21, 1855) - 0.5; q = m / (np.hypot(np.gradient(m, axis=1), np.gradient(m, axis=0)) + 1e-4); thin = N.smooth(0.50, 0.60, field(X, Y, 23, 1856))
    t = t - np.where(np.abs(d) < 0.75, 1.55, np.where(np.abs(d) < 1.9, 0.65, 0.0)) * there - np.where(np.abs(q) < 0.55, 0.85, 0.0) * thin; gold = (np.abs(d - 2.6) < 0.5) & (there > 0.75) & (field(X, Y, 17, 1857) > 0.56); c = FLOOR[np.clip(np.round(t), 0, 6).astype(int)]; return np.where(gold[..., None], c * 0.62 + np.array([206, 168, 104], F) * 0.38, c)
