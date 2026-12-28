#!/usr/bin/env python3
"""
The wall of slate. The owner, of the ones before it: "just a perfected, iterated well done perfect detail level slate wall".

Slate is a stack of plates. So the wall is built as one and not painted with lines: beds of rock from three to six pixels
thick, all of them leaning the same way through the whole land, each broken off along an edge of its own, some standing
out from the wall as a ledge and some set back under the one above. What is seen of a bed follows from that alone: the
top of a ledge, which takes the light; its lip, which takes the most; its front; the dark where it goes in under the
next; and the shade a plate that stands out throws on what is right of it and under it.

The top of the wall is the same stack seen from above: plates that go up in two steps from the edge.

All of it is told from a place in the world, so a block looks the same whatever is dug away beside it, and the game can
paint it as it paints its other walls.
"""

import numpy as np

import grounds as N

F = np.float32
H = N.hash_

# slate as a wall, darkest to lightest; and the same rock where it runs to violet, to green, and where iron has come out of it
TONES = [np.array([[int(c[i:i + 2], 16) for i in (1, 3, 5)] for c in row.split()], F) for row in (
    "#0c111a #121a26 #1a2433 #243142 #304054 #3f526a #526883 #6b839c #8ba2b5",
    "#0e0f1a #161827 #202234 #2b2e45 #393d58 #4a4f6f #5f6587 #7a809f #9a9fb8",
    "#0b1319 #111d24 #182930 #21373f #2d4850 #3b5c65 #4d747c #66908f #89adaa",
    "#12121a #1c1b24 #292630 #38333c #4a434a #61575a #7c6f6c #998a80 #b8a996")]


TONES = [t if k == 0 else TONES[0] + (t - TONES[0]) * 0.42 for k, t in enumerate(TONES)]                # (a breath of it: beside each other they are to be told apart, and no more)


def pick(q, t): return np.asarray(t, F)[np.clip((q * len(t)).astype(int), 0, len(t) - 1)]


def runs(s, row, seed, c, levels, lean=(0, 0, 1, -1)):
    """An edge as stone breaks: straight for a while, then a step. For each place along it: how far out it lies, which piece it is of, and how far from that piece's two ends."""
    at = lambda i: (i + 0.10 + 0.80 * H(i, row, seed)) * c; i = np.floor(s / c).astype(int); i = np.where(s < at(i), i - 1, i); a, b = at(i), at(i + 1)
    return pick(H(i, row, seed + 1), levels) + pick(H(i, row, seed + 2), lean) * (s - a) / np.maximum(b - a, 1), i, s - a, b - s


def shards(x, y, size, seed, jitter=0.86):
    """Broken plates side by side, seen from above: for each place the middle of its plate and of the one across its nearest edge, how far that edge is, and which way it lies."""
    i, j = np.floor(x / size).astype(int), np.floor(y / size).astype(int); S = []
    for q in range(-2, 3):
        for p in range(-2, 3): I, J = i + p, j + q; S.append((((I + 0.5 + jitter * (H(I, J, seed) - 0.5)) * size).astype(F), ((J + 0.5 + jitter * (H(I, J, seed + 1) - 0.5)) * size).astype(F)))
    a = np.full(x.shape, 1e9, F); px, py = np.zeros(x.shape, F), np.zeros(x.shape, F)
    for (u, v) in S: d = (x - u) ** 2 + (y - v) ** 2; m = d < a; a = np.where(m, d, a); px, py = np.where(m, u, px), np.where(m, v, py)
    e, ox, oy = np.full(x.shape, 1e9, F), px.copy(), py.copy()
    for (u, v) in S: g = np.hypot(u - px, v - py); t = np.where(g > 0.01, ((x - u) ** 2 + (y - v) ** 2 - a) / (2 * np.maximum(g, 0.01)), 1e9); m = t < e; e = np.where(m, t, e); ox, oy = np.where(m, u, ox), np.where(m, v, oy)
    g = np.maximum(np.hypot(ox - px, oy - py), 0.01); return px, py, ox, oy, e, (ox - px) / g, (oy - py) / g


def stone_of(q): return np.where(q < 0.60, 0, np.where(q < 0.80, 1, np.where(q < 0.955, 2, 3)))


class Slate:
    """`x`, `y`: places in the world."""
    BEDS = np.cumsum([0, 5, 3, 6, 4, 3, 5, 4, 7, 3, 4, 6, 3, 5, 4, 3, 6]).astype(F)                       # how thick one bed after another is, over and over
    DIP, OUT, LONG = 1 / 19.0, 3.2, 18.0

    def __init__(self, seed=0): self.seed = seed

    def plane(self, j, x, ty): n = len(self.BEDS) - 1; return self.BEDS[-1] * np.floor(j / n) + self.BEDS[np.mod(j, n)] - x * self.DIP - 397.0 * H(ty, 5, 702 + self.seed)

    def out(self, j, x, v):
        """How far bed `j` stands out of the wall there, in whole pixels: the lower the farther, for a cliff stands on its foot, and by pieces."""
        one = lambda x: runs(x, j, 711 + self.seed, self.LONG, (-2.0, -1.0, 0.0, 1.0, 2.2, 3.2), (0, 0, 0.9, -0.9))[0] + runs(x + 40, j, 721 + self.seed, 12.0, (0, 0, 0, -1.0), (0,))[0]
        return np.clip(np.round(self.OUT * np.clip(v / 16.0, 0, 1) + (one(x - 1) + one(x) + one(x + 1)) / 3), 0, 6)

    def front(self, x, y):
        """How light each place of the front is, and which of the four stones it is of."""
        ty, v = np.floor(y / 16).astype(int), np.mod(y, 16).astype(int); q = v + x * self.DIP + 397.0 * H(ty, 5, 702 + self.seed); n_ = len(self.BEDS) - 1; base = n_ * np.floor(q / self.BEDS[-1]).astype(int) + np.searchsorted(self.BEDS, np.mod(q, self.BEDS[-1]), side="right") - 1; T, K = np.full(x.shape, 1.0, F), np.zeros(x.shape, int)
        for n in range(3, -5, -1):                                                                     # from the lowest bed to the highest: what stands out above hides what is under it
            j = base + n; top, low = np.round(self.plane(j, x, ty)), np.round(self.plane(j + 1, x, ty)); first = top <= 0; top = np.where(first, 0, top); d = self.out(j, x, top); up = np.where(first, 0, self.out(j - 1, x, np.round(self.plane(j - 1, x, ty)))); L, R = self.out(j, x - 1, top), self.out(j, x + 1, top)
            on = (low > 0) & (top < 16); ledge = on & (v >= top) & (v < top + d); face = on & (v >= top + d) & (v < low + d); high = low - top
            _, piece, a, b = runs(x, j, 711 + self.seed, self.LONG, (0,)); own, K_ = H(piece, j, 731 + self.seed), stone_of(H(np.floor(piece / 2), j, 733 + self.seed))
            lip, back = (top + d - 1) - v, v - (top + up); LL = self.out(j - 1, x - 1, np.round(self.plane(j - 1, x, ty))) - (d - up); t = 5.1 + 0.9 * (own - 0.5); t = np.where(back < 1, t - 1.4, t); t = np.where(lip < 1, 6.6 + 0.9 * (own - 0.5), t); T = np.where(ledge, t, T); K = np.where(ledge, K_, K)
            c, e = v - (top + d), (low + d) - 1 - v; t = 4.15 + 1.5 * (own - 0.5) - 0.08 * v; t = np.where((c < 1) & (d == up), t + 0.55, t); t = np.where(e < 1, t - 1.3, t); under = up - d; t = np.where((under > 0) & (c < under), 0.8, np.where((under > 0) & (c < under + 1), t - 1.1, t))
            at = 3 + 9 * H(piece, j, 741 + self.seed); side = np.where(H(piece, j, 742 + self.seed) < 0.5, a - at - 1.4 * c, a - at + 1.2 * (c - high)); flaked = (high >= 5) & (H(piece, j, 740 + self.seed) < 0.55) & (c > 0) & (e > 0); t = np.where(flaked & (side > 0), t - 0.75, t); t = np.where(flaked & (side > -1.3) & (side <= 0), t + 0.8, t); split = ~flaked & (high >= 5) & (c == 2 + (H(piece, j, 737 + self.seed) > 0.5)) & (a > 2 + 6 * H(piece, j, 738 + self.seed)) & (b > 2 + 6 * H(piece, j, 739 + self.seed)) & (H(piece, j, 736 + self.seed) < 0.6); t = np.where(split, t - 1.2, t)
            LL = self.out(j, x - 2, top); t = np.where(d > L, t + 1.1, np.where(L > d, t - 1.7, np.where(LL > d + 1, t - 1.0, t))); joint = (H(piece, j, 735 + self.seed) < 0.36) & (L == d); t = np.where((a < 1.0) & joint, 1.1, np.where((a < 2.0) & (a >= 1.0) & joint, t + 0.7, t)); T = np.where(face, t, T); K = np.where(face, K_, K)
        T = np.where(v == 15, np.minimum(T, 1.0), T); return T, K

    def above(self, d, x, y, ends):
        """
        The top of the wall, plates seen from above, broken off by angles as slate breaks. `d`: how far each place lies from where the rock ends (the open ground, or the upper line of the front); `ends(x, y)`: the same for any place. A plate lies as high as its middle is far from the edge: so they go up from it like steps that nobody cut.
        """
        px, py, ox, oy, e, dx, dy = shards(x * 0.86, y * 1.16, 11.0, 741 + self.seed); px, ox, py_, oy_ = px / 0.86, ox / 0.86, py / 1.16, oy / 1.16; rank = lambda u, v: np.floor(np.clip(ends(u, v) + 2.6 * (H(np.round(u * 4), np.round(v * 4), 743 + self.seed) - 0.5), 0, 99) / 3.6); r, o = rank(px, py_), rank(ox, oy_)
        own = H(np.round(px * 4), np.round(py * 4), 744 + self.seed); K = stone_of(H(np.round(px * 4), np.round(py * 4), 745 + self.seed)); lit = -(0.62 * dx + 0.78 * dy); T = 4.2 + 1.0 * (own - 0.5) + 0.25 * np.minimum(r, 3)
        T = np.where((r > o) & (e < 1.0), T + np.where(lit > 0.1, 1.9, np.where(dy > 0.5, 1.5, 0.3)), T); T = np.where((r < o) & (e < np.where(lit > 0.1, 1.8, 0.8)), T - np.where(lit > 0.1, 1.9, 1.2), T); T = np.where((r == o) & (e < 0.7), T - 0.8, T); return T, K


def paint(T, K): t = np.clip(np.round(T), 0, 8).astype(int); return np.stack(TONES)[np.clip(K, 0, 3), t]
