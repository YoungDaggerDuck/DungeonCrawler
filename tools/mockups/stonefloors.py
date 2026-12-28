#!/usr/bin/env python3
"""
The grounds that go with sandstone and marble (`deepwall.py` has their walls). The owner: "iterate and really work on
suited flooring .. maybe a sandstone ground works, but we also already have good sand tiles! .. Remember tile based and
detail level and uniqueness when creating ground as well! Give me options to choose from!"

Each is told from its place in the world and calmer than its wall: the wall has the detail, the ground lets one see what
stands on it. Where one ground lies in another it lies by the tiles, its corners round, and pieces lie whole.
"""

import numpy as np

import deepwall as W
import grounds as N
import lively as V
from brush import field, shifted

F, H, ROW, bit, pieces, pair, number = W.F, W.H, W.ROW, W.bit, W.pieces, W.pair, W.number

SAND_ = [ROW("#a97c54 #ba8c60 #c99b6d #d5aa7b #dfb98b #e9c99e #f3dbb7"), ROW("#b08c62 #c09c70 #cfac80 #dbbb91 #e5c9a2 #eed8b6 #f6e6cb"), ROW("#a9745a #ba8467 #c99375 #d5a283 #dfb193 #e9c2a6 #f2d5bc")]
PALE = ROW("#a5a2a9 #b5b2b7 #c5c2c5 #d3d1d2 #dfdddb #ebe9e5 #f8f6f2")
NIGHT = ROW("#23232f #2d2d3b #383848 #454557 #555569 #6e6e84 #a5a5b8")


def toned(rows, K, t): return np.stack(rows)[np.clip(K, 0, len(rows) - 1), np.clip(np.round(t), 0, 6).astype(int)]


# ------------------------------------------------------------------------------------------------- plates laid by the tiles

LAYS = [r.split("/") for r in (
    "AABB/AABB/CDDE/CFFE", "AABC/AABC/DDEE/FFEE", "ABBC/ABBC/DDEE/FGEE", "AABB/CCBB/CCDE/FFDE", "ABBB/ABBB/CCDD/CCED", "AAAB/AAAB/CDDB/CDDE", "ABBC/ADDC/EDDF/EGGF", "AABB/AACC/DDCC/DDEF", "AABB/CABB/CDDE/FDDE", "ABCC/ABCC/DDEE/DDFF")]
_lay = np.array([[[ord(c) - 65 for c in row] for row in lay] for lay in LAYS])


def laid_plates(X, Y, seed, warp=1.2, grid=16.0, jitter=0.50):
    """
    Plates that lie by the tiles, as stone breaks: every corner of a tile, moved a few pixels, is a corner here, and a plate is one such field, or two, four or six that held together. So its edges are straight and aslant and never quite where the tiles' are, and still a plate begins and ends with the tiles. For each place: a number for its plate, how far its edge is, how much that edge looks to the light, where the plate's middle is, and how large it is in tiles.
    """
    X_, Y_ = X + warp * bit(X, Y, 11, seed), Y + warp * bit(X, Y, 11, seed + 2); P = lambda a, b: ((a + jitter * (H(a, b, seed + 11) - 0.5)) * grid, (b + jitter * (H(a, b, seed + 12) - 0.5)) * grid)
    def who(tx, ty): by = ty // 4; ox = tx + (4 * H(by, 5, seed + 4)).astype(int); bx = ox // 4; k = (H(bx, by, seed + 5) * len(LAYS)).astype(int); fx, fy = H(bx, by, seed + 6) < 0.5, H(bx, by, seed + 7) < 0.5; a, b = np.mod(ox, 4), np.mod(ty, 4); return (bx * 4099 + by * 131) * 16 + _lay[k, np.where(fy, 3 - b, b), np.where(fx, 3 - a, a)]
    i, j = np.floor(X_ / grid).astype(int), np.floor(Y_ / grid).astype(int); tx, ty, best = i.copy(), j.copy(), np.full(X.shape, -1e9)
    for q in (-1, 0, 1):
        for p in (-1, 0, 1):
            a, b = i + p, j + q; c = [P(a, b), P(a + 1, b), P(a + 1, b + 1), P(a, b + 1)]; d = np.full(X.shape, 1e9)
            for k in range(4): (ax, ay), (bx, by) = c[k], c[(k + 1) % 4]; d = np.minimum(d, ((bx - ax) * (Y_ - ay) - (by - ay) * (X_ - ax)) / (np.hypot(bx - ax, by - ay) + 1e-6))
            m = d > best; best = np.where(m, d, best); tx, ty = np.where(m, a, tx), np.where(m, b, ty)
    me = who(tx, ty); e, lit, near = np.full(X.shape, 99.0, F), np.zeros(X.shape, F), np.zeros(X.shape, F)
    for q in (-1, 0, 1, 2):
        for p in (-1, 0, 1, 2):
            a, b = i + p, j + q
            for (o, (ax, ay), (bx, by)) in ((who(a - 1, b) != who(a, b), P(a, b), P(a, b + 1)), (who(a, b - 1) != who(a, b), P(a, b), P(a + 1, b))): l = (bx - ax) ** 2 + (by - ay) ** 2 + 1e-6; s = np.clip(((X_ - ax) * (bx - ax) + (Y_ - ay) * (by - ay)) / l, 0, 1); dx, dy = X_ - ax - s * (bx - ax), Y_ - ay - s * (by - ay); d = np.where(o, np.hypot(dx, dy), 99.0); m = d < e; e = np.where(m, d, e); lit = np.where(m, (0.6 * dx + 0.8 * dy) / np.maximum(d, 0.01), lit); near += np.where(o, np.exp(-d / 1.5), 0)
    e = np.minimum(e, np.maximum(0, -1.5 * np.log(np.maximum(near, 1e-6)) + 0.55)); size, cx, cy = np.zeros(X.shape, F), np.zeros(X.shape, F), np.zeros(X.shape, F)
    for q in range(-3, 4):
        for p in range(-3, 4): m = who(tx + p, ty + q) == me; size += m; cx += np.where(m, tx + p + 0.5, 0); cy += np.where(m, ty + q + 0.5, 0)
    return H(me, 3, seed + 8), e, lit, X_ - cx / size * grid, Y_ - cy / size * grid, size


# ------------------------------------------------------------------------------------------------------------ sandstone

def bands(X, Y, land=None):
    """The rock itself, planed by the wind: the bands of the wall seen from above, where they run as the lines on a map do."""
    w = 0.095 * Y + 0.045 * X + 4.4 * bit(X, Y * 1.15, 60, 2001) + 0.9 * bit(X, Y, 23, 2002); g = np.hypot(np.gradient(w, axis=1), np.gradient(w, axis=0)) + 0.012; n = np.floor(w / 0.85).astype(int); a = np.mod(w, 0.85); t = 3.1 + 1.25 * (H(n, 3, 2003) - 0.5) + 0.35 * bit(X, Y, 40, 2004)
    for (at, tone, k, share) in ((0.0, 0.95, 1, 0.75), (0.17, -0.75, 2, 0.55), (0.45, 0.55, 3, 0.45), (0.62, -0.45, 4, 0.35)): t = np.where((np.abs(a - at - 0.5 * g) < 0.5 * g) & (H(n, k, 2005) < share), t + tone, t)
    k = H(n, 7, 2006); return toned(SAND_, np.where(k < 0.46, 0, np.where(k < 0.74, 1, 2)), t)


def plates(X, Y, size=22.0, seed=2101):
    """Plates of it: for each place how light, of which colour, how far the joint is, and where the plate's middle lies."""
    own, other, e, dx, dy, u, v = pieces(X, Y * 1.10, size, seed, 0.72, 1.6); lit = -(0.6 * dx + 0.8 * dy); q = pair(own, other); t = 3.2 + 0.80 * (own - 0.5) + 0.25 * bit(X, Y, 9, seed + 11); a = 0.5 * (number(own, 3) - 0.5) + np.where(number(own, 6) < 0.25, 1.2, 0.0); s = -u * np.sin(a) + v * np.cos(a) + 1.6 * bit(X, Y, 14, seed + 12); b = np.mod(s + 9 * number(own, 5), 5.4 + 2.6 * number(own, 4)); line = e > 1.7
    t = np.where(line & (b < 0.95), t + 0.62, np.where(line & (b > 2.4) & (b < 3.3), t - 0.5, t)); t = np.where((e >= 0.75) & (e < 1.8) & (lit > 0.1), t + 0.95, np.where((e < 1.7) & (lit < -0.3), t - 0.4, t)); k = number(own, 1); return t, np.where(k < 0.52, 0, np.where(k < 0.80, 1, 2)), e, u, v / 1.10, q


def slabs(X, Y, land=None):
    """Broad plates that split where the ground dried, sand in the joints, and here and there a corner gone and sand in its place."""
    t, K, e, u, v, q = plates(X, Y); c = toned(SAND_, K, t); sand = V.sand(X, Y, 7); gone = (e < 3.4) & (field(X, Y, 6.5, 2121) > 0.70); joint = (e < 0.75) & (q < 0.85); c = np.where(gone[..., None], sand * 0.97, c); edge = ~gone & (shifted(gone, 0, -1) | shifted(gone, -1, 0)); c[edge] *= 0.86; lip = gone & ~shifted(gone, 0, 1); c[lip] *= 0.80; return np.where((joint & ~gone)[..., None], sand * 0.66, c)


def under(X, Y, sand, T, seed=2221, shade=0.55):
    """Plates of sandstone that show through sand on a set of tiles: each whole, by where its middle is; the sand has blown over the edges of some, lies in the joints, and has a thin shade where a plate stands out of it."""
    D = N.inside(T, X, Y, seed, 4.6, (5.0, 2.0)); t, K, e, u, v, q = plates(X, Y, 16.5, seed + 10); a, b = np.clip(np.round(X - X.min() - u).astype(int), 0, X.shape[1] - 1), np.clip(np.round(Y - Y.min() - v).astype(int), 0, X.shape[0] - 1); m = (D[b, a] > 0) & (e > 0.7); over = field(X, Y * 1.4, 9, seed + 20) + 0.42 * np.exp(-np.maximum(D, 0) / 4.5); m &= over < 0.93
    c = np.where(m[..., None], toned(SAND_, K, t - shade), sand); s = ~m & (shifted(m, 0, 1) | shifted(m, 1, 1)); c[s] *= 0.80; s2 = ~m & ~s & (shifted(m, 0, 2) | shifted(m, 1, 0)); c[s2] *= 0.91; return c, m


def drifted(X, Y, land):
    """Both: sand, as it is, and the stone under it that shows through along the walls and in a patch or two in the open."""
    on = land.floor_t; wide = lambda T: N.cv2.dilate(T.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0; T = N.blobs(land.tw, land.th, 2304, 9, 0.62, 1.1, 1.8, on) | N.blobs(land.tw, land.th, 2360, 5, 0.85, 1.1, 1.9, on & wide(wide(~on))); return under(X, Y, V.sand(X, Y, 0), T)[0]


def ripples(X, Y, land=None):
    """The bed of a sea that is long gone: the ripples the water left, turned to stone and cracked across."""
    own, other, e, dx, dy, u, v = pieces(X, Y, 37.0, 2301, 0.86, 2.0); q = pair(own, other); way = Y + 0.34 * X + 20 * bit(X, Y, 62, 2311) + 3.4 * bit(X, Y, 19, 2312) + 2.6 * (own - 0.5); wave = np.mod(way / 6.2, 1.0); there = N.smooth(0.30, 0.46, field(X, Y, 33, 2313)); t = 3.1 + 0.7 * (own - 0.5) + 0.35 * bit(X, Y, 30, 2314) + there * np.where(wave < 0.20, 0.95, np.where(wave > 0.80, -1.0, np.where(wave > 0.62, -0.35, 0.0))); lit = -(0.6 * dx + 0.8 * dy); t = np.where((e >= 0.7) & (e < 1.7) & (lit > 0.1) & (q < 0.7), t + 0.7, t); t = np.where((e < 0.7) & (q < 0.7), t - 1.7, t); return toned(SAND_, np.where(number(own, 1) < 0.70, 0, 1), t)


def soft_slabs(X, Y, land=None, seed=2601, warp=1.4, grid=16.0, rippled=0.55):
    """
    The one the owner asked for: "a mix of c and d slabs .. just this softer look .. working on tiles in mind". Plates laid by the tiles, near to each other in tone, with a joint that is a soft line and no crack. In some the ripples of the old seabed can still be seen, faint; in some a band or two of the rock; and some are plain.
    """
    own, e, lit, u, v, size = laid_plates(X, Y, seed, warp, grid); n = lambda k: number(own, k); t = 3.15 + 0.85 * (own - 0.5) + 0.45 * bit(X, Y, 26, seed + 21) + 0.18 * bit(X, Y, 7, seed + 22); a = 0.9 * (n(3) - 0.5); way = (v * np.cos(a) + u * np.sin(a)) + 2.6 * bit(X, Y, 19, seed + 23) + 1.0 * bit(X, Y, 8, seed + 24); wave = np.mod(way / 5.6 + n(5), 1.0); there = N.smooth(0.34, 0.54, field(X, Y, 15, seed + 25)) * N.smooth(1.5, 4.5, e); kind = n(4)
    t = t + np.where(kind < rippled, there * np.where(wave < 0.20, 0.72, np.where(wave > 0.76, -0.72, 0.0)), 0.0); b = np.mod(way + 7 * n(6), 9.0 + 5 * n(7)); t = t + np.where((kind >= rippled) & (kind < rippled + 0.25) & (e > 2), np.where(b < 1.0, 0.65, np.where((b > 2.6) & (b < 3.6), -0.5, 0.0)), 0.0)
    t = np.where((e >= 0.8) & (e < 1.9) & (lit > 0.1), t + 0.60, np.where((e >= 0.8) & (e < 2.0) & (lit < -0.3), t - 0.35, t)); open_ = N.smooth(0.30, 0.42, field(X, Y, 11, seed + 26)); t = np.where(e < 0.8, t - 1.05 - 0.45 * open_, t); k = n(1); return toned(SAND_, np.where(k < 0.74, 0, np.where(k < 0.92, 1, 2)), t)


# --------------------------------------------------------------------------------------------------------------- marble

def shards(X, Y, land=None):
    """The wall gone on underfoot: its long shards, larger and trodden smooth, each with its sheen, and a thin light on an edge here and there."""
    T, K, own, _, _ = W.glass(X * 0.66 + 300, Y * 0.66 + 200); t = 3.3 + 0.62 * np.clip(T, -1.6, 1.4) + np.where(T > 1.7, 1.2, 0.0); return toned([PALE, PALE * np.array([1.0, 0.985, 0.955]), PALE * np.array([1.0, 0.965, 0.945])], K, t)


def veins(X, Y, land=None): return W.marbled(X, Y)


def seamed(X, Y, land=None):
    """Broad pieces that broke once and healed with gold in the joints."""
    own, other, e, dx, dy, u, v = pieces(X, Y * 1.08, 25.0, 2401, 0.80, 2.4); q = pair(own, other); lit = -(0.6 * dx + 0.8 * dy); a = 6.28 * number(own, 3); w = (u * np.cos(a) + v * np.sin(a)) / 13.0; t = 3.5 + 0.8 * (own - 0.5) + 0.75 * np.clip(w, -1, 1); b = w - 0.8 * (number(own, 5) - 0.5); t = np.where((np.abs(b) < 0.12) & (number(own, 4) < 0.6), t + 0.7, t); n = field(X * 0.8 + 0.5 * Y, Y - 0.3 * X, 30, 2411) - 0.5; d = np.abs(n) / (np.hypot(np.gradient(n, axis=1), np.gradient(n, axis=0)) + 1e-4); t = np.where((d < 0.7) & (field(X, Y, 25, 2412) > 0.46), t - 0.8, t)
    t = np.where((e >= 0.7) & (e < 1.8) & (lit > 0.1), t + 0.8, t); c = toned([PALE], np.zeros(X.shape, int), t); gold = (e < 0.7) & (q < 0.40); c = np.where(((e < 0.7) & ~gold)[..., None], c * 0.80, c); g = W.GOLD_[np.clip(np.round(4.6 + 1.6 * lit + 0.9 * bit(X, Y, 7, 2413)), 3, 7).astype(int)]; return np.where(gold[..., None], g, c)


def two(X, Y, land):
    """White marble, and patches of the dark kind in it, by the tiles, their corners round, with a line of light where the one goes over into the other."""
    c = veins(X, Y); T = N.blobs(land.tw, land.th, 2512, 7, 0.75, 1.0, 1.6, land.floor_t); D = N.inside(T, X, Y, 2521, 5.2, (13.0, 2.4)); T_, K, own, _, _ = W.glass(X * 0.72 + 90, Y * 0.72 + 40); t = 2.0 + 0.75 * np.clip(T_, -1.4, 1.5); x, y = X + 8 * bit(X, Y, 20, 2531), Y + 8 * bit(X, Y, 20, 2532); n = field(x * 0.8 - 0.5 * y, y + 0.3 * x, 26, 2533) - 0.5; d = np.abs(n) / (np.hypot(np.gradient(n, axis=1), np.gradient(n, axis=0)) + 1e-4); there = field(X, Y, 22, 2534); t = np.where((d < 0.7) & (there > 0.42), np.where(there > 0.55, 6.0, 5.0), t); dark = NIGHT[np.clip(np.round(t), 0, 6).astype(int)]
    m = D > 0; rim = m & (D < 1.1); c = np.where(m[..., None], dark, c); c[rim] = NIGHT[5]; e = ~m & (D > -1.1); c[e] *= 0.90; return c


ROSY = ROW("#b19aa3 #c1a9b0 #d0b9be #ddc9cb #e8d7d6 #f2e7e3 #fcf7f3")


def veined(X, Y, turn, size, seed):
    """Veins, as they run in marble: one that goes a long way, jagged in small and calm in large, and thinner ones that leave it and end. How strongly each place is of one: 2 in the vein itself, 1 beside it or in a thin one."""
    x, y = X * np.cos(turn) - Y * np.sin(turn), X * np.sin(turn) + Y * np.cos(turn); x, y = x * 0.52 + 5 * bit(X, Y, 19, seed), y + 5 * bit(X, Y, 19, seed + 1) + 1.3 * bit(X, Y, 5, seed + 9); out = np.zeros(X.shape, int)
    for (s, k, a, b) in ((size, 2, 0.36, 0.44), (size * 0.62, 6, 0.50, 0.56)):
        n = field(x, y, s, seed + k) - 0.5; g = np.maximum(np.hypot(np.gradient(n, axis=1), np.gradient(n, axis=0)), 0.011); d = np.abs(n) / g; there = field(X, Y, 18, seed + k + 1); core = (d < 0.56) & (there > a); out = np.maximum(out, np.where(core & (there > b) & (k == 2), 2, np.where(core | ((d < 1.35) & (there > b + 0.08) & (k == 2)), 1, 0)))
    return out


def polished(X, Y, land=None, rows=None, seed=2701, across=False, two_=False):
    """
    Marble in plates laid by the tiles. Every plate is a cut of its own: its veins run its own way and end at the joint (or, with `across`, run on through them all, as in one block that was cut where it lies); light lies over it from one corner to the other, and over some goes a sheen, as in the wall. The joint is a hair of shade with a hair of light beside it. `two_`: one plate in three is of a darker kind.
    """
    rows = rows or KINDS["white"]; own, e, lit, u, v, size = laid_plates(X, Y, seed, 0.6); n = lambda k: number(own, k); a = 0.62 + 0.5 * (n(3) - 0.5) + 3.1416 * (n(9) < 0.5); long = 10.0 + 4.0 * (size > 1) + 4.0 * (size > 3); w = np.clip((u * np.cos(a) + v * np.sin(a)) / long, -1, 1); t = 3.75 + 0.80 * (own - 0.5) + 0.55 * w; b = (u * np.cos(a) + v * np.sin(a)) - 9 * (n(5) - 0.5); sheen = n(4) < 0.42; t = np.where(sheen & (np.abs(b) < 2.0), t + 0.75, np.where(sheen & (b > 3.2) & (b < 4.2), t + 0.6, t))
    if across: z = veined(X, Y, 0.55, 46, seed + 31)
    else:
        z = np.zeros(X.shape, int); q = np.floor(3.999 * n(6)).astype(int)
        for i in range(4): z = np.where(q == i, veined(X + 170 * i, Y + 90 * i, (0.45, -0.6, 1.15, -1.3)[i], 27, seed + 31 + 11 * i), z)
    z = z * (e > 1.0); t = t - 1.55 * z; glint = field(X, Y, 10, seed + 77) > 0.42; t = np.where((e >= 0.7) & (e < 1.7) & (lit > 0.1) & glint, t + 0.95, t); t = np.where(e < 0.7, t - 1.25, t); dark = two_ & (n(8) < 0.30); c = np.where(dark[..., None], toned([rows[1]], np.zeros(X.shape, int), t), toned([rows[0]], np.zeros(X.shape, int), t)); vein = rows[2]; gold = (field(X, Y, 37, seed + 91) > 0.60) & (z == 2); c = np.where((z == 1)[..., None], c * 0.45 + vein[1] * 0.55, c); c = np.where((z == 2)[..., None], np.where(dark[..., None], c * 0.25 + vein[0] * 0.75, vein[0]), c); return np.where(gold[..., None], vein[2], c)


def facets(X, Y, land=None, rows=None, seed=2801):
    """
    The glass of the wall, laid by the tiles: every corner of a tile, moved a few pixels, is a corner of a shard, and every shard goes from corner to corner. Long ones where two hold together. Flat as a floor is: they differ by half a tone, each with the light over it going its own way, and few edges have a line.
    """
    rows = rows or KINDS["white"]; G = 24.0; i, j = np.floor(X / G).astype(int), np.floor(Y / G).astype(int); P = lambda a, b: ((a + 0.40 * (H(a, b, seed) - 0.5)) * G, (b + 0.40 * (H(a, b, seed + 1) - 0.5)) * G); who, e, dx, dy, u, v = np.zeros(X.shape), np.full(X.shape, -1.0), np.zeros(X.shape), np.zeros(X.shape), np.zeros(X.shape), np.zeros(X.shape); other = np.zeros(X.shape)
    for q in (-1, 0, 1):
        for p in (-1, 0, 1):
            a, b = i + p, j + q; c = [P(a, b), P(a + 1, b), P(a + 1, b + 1), P(a, b + 1)]; way = H(a, b, seed + 2) < 0.5
            for k in (0, 1):
                T = [[np.where(way, c[s][r], c[z][r]) for r in (0, 1)] for (s, z) in (((0, 0), (1, 1), (2, 3)) if k == 0 else ((0, 1), (2, 2), (3, 3)))]; ds = []
                for (m, n_) in ((0, 1), (1, 2), (2, 0)): ax, ay, bx, by = T[m][0], T[m][1], T[n_][0], T[n_][1]; l = np.hypot(bx - ax, by - ay) + 1e-6; ds.append((((bx - ax) * (Y - ay) - (by - ay) * (X - ax)) / l, (by - ay) / l, -(bx - ax) / l))
                near = np.minimum(np.minimum(ds[0][0], ds[1][0]), ds[2][0]); on = near > e; on &= near >= -0.01; e = np.where(on, near, e); who = np.where(on, a * 3.0 + b * 7001.0 + k * 0.5, who); ox, oy = (T[0][0] + T[1][0] + T[2][0]) / 3, (T[0][1] + T[1][1] + T[2][1]) / 3; u, v = np.where(on, X - ox, u), np.where(on, Y - oy, v)
                for (d, nx, ny) in ds: h_ = on & (d <= near + 1e-6); dx, dy = np.where(h_, nx, dx), np.where(h_, ny, dy)
    own = H(np.round(who * 2).astype(int), 3, seed + 3); n = lambda k: number(own, k); lit = -(0.6 * dx + 0.8 * dy); a = 6.28 * n(3); w = np.clip((u * np.cos(a) + v * np.sin(a)) / 9.0, -1, 1); t = 3.75 + 0.85 * (own - 0.5) + 0.42 * w; b = (u * np.cos(a) + v * np.sin(a)) - 5 * (n(5) - 0.5); s = n(4) < 0.36; t = np.where(s & (np.abs(b) < 1.5), t + 0.7, np.where(s & (b > 2.6) & (b < 3.5), t + 0.5, t)); line = field(X, Y, 13, seed + 12) > 0.46; t = np.where((e < 0.95) & (lit > 0.15) & line & (n(7) < 0.62), t + 1.25, t); t = np.where((e < 0.9) & (lit < -0.15) & line, t - 0.55, t); return toned([rows[0], rows[1]], np.where(n(8) < 0.22, 1, 0), t)


GREY_ = ROW("#8f8d99 #9e9ca7 #adabb5 #bbb9c2 #c9c8cf #d8d7dc #e9e8ea"); MAUVE = ROW("#9c808d #ac8f9b #bc9fa9 #c9afb7 #d6c0c5 #e3d2d4 #f0e5e4")
KINDS = dict(white=(PALE, GREY_, ROW("#8c8da6 #a9aabd #c9a868")), rose=(ROSY, MAUVE, ROW("#b27a8b #cb9da7 #d6a35e")))
# ------------------------------------------------------------------------------------- grounds that come and go, as the best do
#
# The owner, of plates by the tiles: "not entirely square like this maybe? Can span multiple tiles and look nice like our
# existing sand does .. our dirt, ash, basalt are amazing! So maybe learn what is allowed, have it somewhat tiled, but
# still natural and fluid". What those have in common: one colour, and no more than a tone up and a tone down from it;
# what there is to see comes and goes, and between it the ground is calm; pieces of every shape, the light on their
# upper left and none all round; and the tiles are to be felt only in the patches a shade darker or lighter that lie in it.

S5 = lambda s: [N.ramp(*r.split()) for r in s]
STONES = dict(sandstone=S5(("#b88a60 #c79a6d #d5aa7c #e1bb8e #edcea5", "#a67a53 #b58a60 #c49a6e #d1ab7f #dfbe94", "#c79c72 #d5ab80 #e1bb90 #ebcaa2 #f4dbb8", "#b27b5e #c18b6c #cf9b7b #dbac8b #e7be9f")),
              white=S5(("#aba7b2 #bfbbc3 #d2cfd4 #e4e1e4 #f8f6f5", "#9a96a4 #aeaab5 #c1bdc6 #d3d0d6 #e6e3e6", "#bebac2 #d1ced3 #e3e0e2 #f0eeee #fdfcfb", "#b0a6a4 #c4bab6 #d6ccc7 #e6ddd7 #f6efe9")),
              rose=S5(("#bd9fab #cbafb8 #d8bfc5 #e4cfd2 #f1e2e1", "#ab8d9b #ba9da8 #c8adb5 #d5bdc3 #e3cfd2", "#cbb0b9 #d8bfc6 #e4cfd2 #eedddd #f8edea", "#c1a29f #cfb2ad #dcc2bb #e8d2ca #f4e4dc")))
VEIN = dict(white=ROW("#85839a #aaa7b8 #c6a565"), rose=ROW("#a96f82 #c295a1 #cf9f5c"))
N.BITS["sandstone"] = (dict(a="#8f6a49", b="#f0d6b0", c="#c08f68"), (("ab", ".."), ("b.a", "..."), ("aab", "..."), (".cc.", "c..c", ".cc.")))
N.BITS["white"] = (dict(a="#ffffff", b="#a19eb0"), (("a.", ".b"), ("ab", ".."), ("a", ".")))
N.BITS["rose"] = (dict(a="#fff8f4", b="#b88a9a"), (("a.", ".b"), ("ab", ".."), ("a", ".")))
MIDDLE = {}                                                                                          # where the middle of each piece lies in the picture last painted, and how much of its joints is to be seen


def tone(ramp_, t): return N.tones(N.fine(ramp_), t)


def stone_plates(X, Y, r, seed=3001, size=13.5, share=0.45, large=(9.0, 15.0), small=(1.0, 6.5), there=(0.33, 0.45), ripples=0.85):
    """Plates of every shape and size, broken where they broke; here one can see every joint, there they have worn away, and where they have, the ripples of the sea it once lay under are still in the stone."""
    x, y = X + 2.0 * bit(X, Y, 10, seed + 7) + 0.8 * bit(X, Y, 4, seed + 8), Y + 2.0 * bit(X, Y, 10, seed + 9) + 0.8 * bit(X, Y, 4, seed + 10); own, other, e, dx, dy, u, v, big = W.packed(x, y * 1.06, size, seed, share, large, small); lit = -(0.6 * dx + 0.8 * dy); much = N.smooth(*there, field(X, Y, 19, seed + 11)); MIDDLE["at"] = (X - u, Y - v / 1.06, much); t = 4.0 + 1.1 * (own - 0.5) * much; wave, on = N.curves(X, Y, seed + 20, 6.0, 0.40, ripples, 22.0, 1.1, (0.40, 0.56)); t = t + np.where(e > 1.8, wave, 0) * (1 - 0.72 * much)
    joint = e < 0.7; t = np.where(joint, t - 1.9 * much, t); t = np.where(~joint & (e < 1.7) & (lit > 0.1), t + 1.35 * much, t); t = np.where(~joint & (e < 1.6) & (lit < -0.35), t - 0.65 * much, t); return tone(r, t)


def shelves(X, Y, r, seed=3101):
    """Sheets of rock, each worn back a little farther than the one under it: a long curved edge with the light on it, runs, meets another, and is gone; across them now and then a crack."""
    way = Y + 0.36 * X + 34 * bit(X, Y, 58, seed) * 0.5 + 9 * bit(X, Y, 22, seed + 1) * 0.5 + 1.6 * bit(X, Y, 7, seed + 2) * 0.5; z = way / 12.5 + 0.9 * bit(X, Y, 37, seed + 3) * 0.5; n = np.floor(z).astype(int); g = np.hypot(np.gradient(z, axis=1), np.gradient(z, axis=0)) + 1e-3; d = np.mod(z, 1.0) / g; on = N.smooth(0.34, 0.50, field(X, Y * 1.3, 25, seed + 4)); t = 4.0 + 0.8 * (H(n, 3, seed + 5) - 0.5) + 0.75 * bit(X, Y * 1.2, 44, seed + 6); far = (1 - np.mod(z, 1.0)) / g
    t = np.where(d < 1.0, t + 1.7 * on, np.where(d < 2.0, t + 0.5 * on, t)); t = np.where(far < 1.0, t - 1.7 * on, np.where(far < 2.2, t - 0.75 * on, t)); fine_ = (np.abs(d - 4.6) < 0.5) & (H(n, 7, seed + 5) < 0.6); t = np.where(fine_, t - 0.8 * on, t); own, other, e, dx, dy, u, v = pieces(X, Y, 29.0, seed + 30, 0.9, 2.2); c = (pair(own, other) < 0.42) * N.smooth(0.42, 0.52, field(X, Y, 14, seed + 31)); t = np.where(e < 0.65, t - 1.7 * c, np.where((e < 1.6) & (dx * 0.6 + dy * 0.8 < 0), t + 0.9 * c, t)); return tone(r, t)


def seabed(X, Y, r, seed=3201):
    """The ripples of an old sea, long since stone: they run together and apart, strong here and trodden out there, and a few cracks go across that no ripple crosses quite in line."""
    own, other, e, dx, dy, u, v = pieces(X, Y, 34.0, seed, 0.92, 2.6); wave, on = N.curves(X + 6 * (own - 0.5), Y + 7 * (own - 0.5), seed + 20, 6.6, 0.38, 1.25, 26.0, 1.35, (0.30, 0.48)); q = pair(own, other); c = np.where(q < 0.72, N.smooth(0.36, 0.46, field(X, Y, 15, seed + 31)), 0); lit = -(0.6 * dx + 0.8 * dy); t = 4.0 + 0.8 * (own - 0.5) + np.where(e > 1.6, wave, 0.3 * wave); t = np.where(e < 0.7, t - 2.0 * c, np.where((e < 1.7) & (lit > 0.1), t + 1.3 * c, t)); return tone(r, t)


def flowing(X, Y, r, seed=3301):
    """The bands of the wall, seen from above and trodden: thin pairs of lines that keep each other company for a while, close round an eye, and fade."""
    w = 0.10 * Y + 0.04 * X + 3.9 * bit(X, Y * 1.15, 56, seed) + 0.8 * bit(X, Y, 21, seed + 1); g = np.hypot(np.gradient(w, axis=1), np.gradient(w, axis=0)) + 0.012; n = np.floor(w / 0.80).astype(int); a = np.mod(w, 0.80); on = N.smooth(0.32, 0.50, field(X, Y, 27, seed + 2)); t = 4.0 + 1.5 * (H(n, 3, seed + 3) - 0.5)
    for (at, tone_, k, share, room) in ((0.0, 1.5, 1, 0.85, 0.20), (0.16, -1.2, 2, 0.6, 0.075), (0.44, 1.0, 3, 0.5, 0.11), (0.58, -0.9, 4, 0.45, 0.065)): t = np.where((np.abs(a - at - 0.5 * g) < 0.5 * g) & (H(n, k, seed + 4) < share) & (g < room), t + tone_ * on, t)
    return tone(r, t)


def with_veins(c, X, Y, kind, seed, size=44, turn=0.6, strong=1.0):
    z = veined(X, Y, turn, size, seed); v = VEIN[kind]; gold = (field(X, Y, 41, seed + 91) > 0.63) & (z == 2); c = np.where((z == 1)[..., None], c * (1 - 0.5 * strong) + v[1] * 0.5 * strong, c); c = np.where((z == 2)[..., None], c * (1 - 0.88 * strong) + v[0] * 0.88 * strong, c); return np.where(gold[..., None], v[2], c)


def sheen(X, Y, own, u, v, share=0.45):
    """The light that lies over a polished piece aslant: a broad stripe and a thin one."""
    s = u * 0.80 + v * 0.60 - 7 * (number(own, 5) - 0.5); on = number(own, 4) < share; return np.where(on & (np.abs(s) < 1.6), 0.95, np.where(on & (s > 2.8) & (s < 3.8), 0.75, 0.0))


def floes(X, Y, r, kind="white", seed=3401):
    """Broad pieces that drifted apart by a hair and froze, of every shape; most of their joints have healed. Over some lies the sheen of the wall, and long veins go through them all."""
    own, other, e, dx, dy, u, v, big = W.packed(X + 1.6 * bit(X, Y, 12, seed + 7), Y + 1.6 * bit(X, Y, 12, seed + 9), 16.0, seed, 0.5, (10.0, 19.0), (1.0, 8.0)); lit = -(0.6 * dx + 0.8 * dy); much = N.smooth(0.30, 0.42, field(X, Y, 22, seed + 11)); MIDDLE["at"] = (X - u, Y - v, much); t = 4.0 + 1.5 * (own - 0.5) * (0.35 + 0.65 * much) + 0.9 * bit(X, Y, 50, seed + 12) * 0.6 + sheen(X, Y, own, u, v) * (e > 1.2); c = tone(r, np.where(e < 0.65, t - 1.7 * much, np.where((e < 1.6) & (lit > 0.1), t + 1.5 * much, np.where((e < 1.6) & (lit < -0.4), t - 0.5 * much, t)))); return with_veins(c, X, Y, kind, seed + 60)


def sixes(X, Y, size, seed, jitter=0.2, large=0.30):
    """Ends of crystals that grew side by side: five edges, six, some larger than others. As `packed`, on a lattice of sixes."""
    h_ = size * 0.88; j = np.floor(Y / h_).astype(int); C = []
    for q in range(-2, 3):
        J = j + q; i = np.floor(X / size - 0.5 * (J & 1)).astype(int)
        for p in range(-2, 3): I = i + p; C.append((((I + 0.5 + 0.5 * (J & 1) + jitter * 2 * (H(I, J, seed) - 0.5)) * size).astype(F), ((J + 0.5 + jitter * 2 * (H(I, J, seed + 1) - 0.5)) * h_).astype(F), size * large * 2 * H(I, J, seed + 3), H(I, J, seed + 4)))
    a = np.full(X.shape, 1e9, F); px, py, own, big = (np.zeros(X.shape, F) for _ in range(4))
    for (u, v, r, o) in C: d = (X - u) ** 2 + (Y - v) ** 2 - r * r; m = d < a; a = np.where(m, d, a); px, py, own, big = np.where(m, u, px), np.where(m, v, py), np.where(m, o, own), np.where(m, r, big)
    e, other, dx, dy, qx, qy = np.full(X.shape, 1e9, F), *(np.zeros(X.shape, F) for _ in range(5))
    for (u, v, r, o) in C: g = np.hypot(u - px, v - py); t = np.where(g > 0.01, ((X - u) ** 2 + (Y - v) ** 2 - r * r - a) / (2 * np.maximum(g, 0.01)), 1e9); m = t < e; e = np.where(m, t, e); other = np.where(m, o, other); dx, dy = np.where(m, (u - px) / np.maximum(g, 0.01), dx), np.where(m, (v - py) / np.maximum(g, 0.01), dy); qx, qy = np.where(m, u, qx), np.where(m, v, qy)
    return own, other, e, dx, dy, px, py, qx, qy


def crystals(X, Y, r, kind="white", seed=3501):
    """What basalt is to fire this is to patience: the ends of crystals that grew side by side, five edges, six, large ones and small ones between. Some are cut flat, and some run to a low point, three faces with a light of their own. A crystal is there whole or not at all; they come up in fields, and between the fields the marble is smooth and has its veins."""
    own, other, e, dx, dy, px, py, qx, qy = sixes(X, Y * 1.1, 14.0, seed, 0.24, 0.42); g = lambda x, y: field(x, y / 1.1, 34, seed + 11) + 0.16 * (field(x, y / 1.1, 11, seed + 12) - 0.5); here, there = g(px, py) > 0.47, g(qx, qy) > 0.47; lit = -(0.6 * dx + 0.8 * dy); u, v = X - px, Y * 1.1 - py; a = 6.28 * number(own, 3); w = u * np.cos(a) + v * np.sin(a); calm = 4.0 + 0.5 * bit(X, Y, 44, seed + 12); MIDDLE["at"] = (px, py / 1.1, here.astype(F)); t = calm + np.where(here, np.floor(4.99 * own) * 0.5 - 1.1, 0)
    U, V_ = u + 3.0 * (number(own, 8) - 0.5) + 0.6, v + 3.0 * (number(own, 9) - 0.5) + 0.6; turn = 0.5 * (number(own, 2) - 0.5); way = np.mod((np.arctan2(V_, U) + 3.1416 + turn) / 6.2832 * 3, 3); face_ = np.floor(way).astype(int); cut = here & (number(own, 5) < 0.55); t = np.where(cut, t + np.array([1.25, 0.15, -0.85], F)[face_.clip(0, 2)], np.where(here & (w > 1.0) & (number(own, 6) < 0.5), t + 0.8, t))
    edge = (e < 0.60) & (here | there); t = np.where(edge, calm - 2.2, np.where(here & (e < 1.7) & (lit > 0.25), t + 1.3, np.where(here & ~cut & (e < 1.6) & (lit < -0.45), t - 0.8, t))); star = cut & (np.hypot(U, V_) < 0.75) & (number(own, 7) < 0.4); c = tone(r, np.where(star, 8, t)); return np.where((here | edge)[..., None], c, with_veins(c, X, Y, kind, seed + 60, 36))


def clouded(X, Y, r, kind="white", seed=3601):
    """Grey clouds drawn out in white, all one way as if a wind had gone through it before it set; and along their borders, where these go with the wind, a vein: sharp on the one side and soft on the other."""
    c, s = np.cos(-0.52), np.sin(-0.52); p, q = X * c + Y * s, -X * s + Y * c; q = q + 15 * bit(X, Y, 62, seed) * 0.5 + 5 * bit(X, Y, 23, seed + 1) * 0.5; n = 0.70 * field(p / 3.6, q, 14.0, seed + 3) + 0.30 * field(p / 3.2, q, 7.0, seed + 4); gx, gy = np.gradient(n, axis=1), np.gradient(n, axis=0); g = np.maximum(np.hypot(gx, gy), 0.012); along = np.abs(gx * c + gy * s) / g < 0.42; t = 4.4 + np.clip((n - 0.50) * 11.0, -2.0, 1.6) + 0.45 * (field(p / 5.0, q, 2.6, seed + 5) - 0.5)
    img = tone(r, t); v = VEIN[kind]; jag = 0.9 * bit(X, Y, 5, seed + 6); on, more = field(X, Y, 29, seed + 8), field(X, Y, 19, seed + 9); d = (n - 0.43) / g + jag; soft_ = along & (d < 1.7) & (d > -0.55) & (on > 0.44); core = along & (np.abs(d) < 0.55) & (on > 0.48); thin = along & (np.abs((n - 0.57) / g + jag) < 0.5) & (more > 0.54); gold = core & (field(X, Y, 45, seed + 91) > 0.62); img = np.where((soft_ | thin)[..., None], img * 0.5 + v[1] * 0.5, img); img = np.where(core[..., None], img * 0.12 + v[0] * 0.88, img); return np.where(gold[..., None], v[2], img)


def splinters(X, Y, r, kind="white", seed=3701):
    """The wall's own long shards, lying flat: here they lie thick and cross each other, each of them whole, and there the floor is one smooth piece with its veins; a thin light on an edge, and the sheen."""
    c, s = np.cos(0.60), np.sin(0.60); x, y = (X * c + Y * s) * 0.50, (-X * s + Y * c) * 1.0; own, other, e, dx, dy, u, v = pieces(x, y, 12.5, seed, 0.95, 0.0); far = 2 * (e + u * dx + v * dy); back = lambda a, b: (a * c / 0.50 - b * s, a * s / 0.50 + b * c); there = lambda a, b: N.smooth(0.435, 0.455, field(a * 0.8 + b * 0.6, -a * 0.6 + b * 0.8, 27, seed + 11)); mine, next_ = there(*back(x - u, y - v)), there(*back(x - u + dx * far, y - v + dy * far))
    gx, gy = dx * 0.50 * c - dy * s, dx * 0.50 * s + dy * c; n = np.hypot(gx, gy) + 1e-6; lit, e = -(0.6 * gx + 0.8 * gy) / n, e / n; a = 6.28 * number(own, 3); w = np.clip((u * np.cos(a) + v * np.sin(a)) / 6.0, -1, 1); U, V_ = back(u, v); MIDDLE["at"] = (X - U, Y - V_, mine)
    t = 4.0 + 0.5 * bit(X, Y, 46, seed + 12) + mine * (2.3 * (own - 0.5) + 1.1 * w) + sheen(X, Y, own, U, V_, 0.45) * 1.3 * mine; line = pair(own, other) < 0.58; t = np.where((e < 0.9) & (lit > 0.12), t + np.where(line, 3.0, 1.0) * mine, np.where((e < 0.9) & (lit < -0.12), t - 1.4 * np.maximum(mine, 0.7 * next_), t)); out = tone(r, t); return np.where((mine < 0.3)[..., None], with_veins(out, X, Y, kind, seed + 60, 38), out)


def laid(img, T, what, X, Y, seed):
    """A patch of the same ground in another shade, on a set of tiles, its corners round and its edge restless. Where one sees the pieces they are of it whole or not at all; where they have worn away the edge is soft, and grains of the one lie in the other."""
    MIDDLE.clear(); c = what(X, Y); D = N.inside(T, X, Y, seed); soft_ = D + 3.4 * (H(np.floor(X / 2), Y, seed + 7) - 0.5) + 1.6 * (H(X, np.floor(Y / 2), seed + 8) - 0.5)
    if MIDDLE: x, y, much = MIDDLE["at"]; a, b = np.clip(np.round(x - X.min()).astype(int), 0, X.shape[1] - 1), np.clip(np.round(y - Y.min()).astype(int), 0, X.shape[0] - 1); soft_ = np.where(much > 0.45, D[b, a] + 1.0, soft_)
    return np.where((soft_ > 0)[..., None], c, img)


def ground(what, kind, land, seed):
    """A ground with its patches in it, by the tiles: a shade darker, less often a shade lighter, and one of its other colour; and something small in one tile of twenty."""
    def paint(X, Y, land_):
        r = STONES[kind]; more = {} if kind == "sandstone" else dict(kind=kind); at = lambda i: (lambda x, y: what(x, y, r[i], **more)); img = at(0)(X, Y); on = land_.floor_t; free = np.ones_like(on)
        for k, (i, share, small, large) in enumerate(((1, 0.70, 1.3, 2.3), (2, 0.60, 1.2, 2.0), (3, 0.50, 1.2, 2.0))): T = N.blobs(land_.tw, land_.th, seed + 40 * k, 8, share, small, large, free); free &= ~(N.cv2.dilate(T.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0); img = laid(img, T, at(i), X, Y, seed + 40 * k)
        return N.bits(img, kind, X, Y, seed + 91, 20)
    return paint


NATURAL_S = (("plates", stone_plates, "PLATES", "every shape, worn away in places"), ("shelves", shelves, "SHELVES", "sheets with long curved edges"), ("seabed", seabed, "OLD SEABED", "ripples in stone, few cracks"), ("flowing", flowing, "BANDS", "the wall's lines, coming and going"))
NATURAL_M = (("floes", floes, "FLOES", "broad pieces, sheen, long veins"), ("crystals", crystals, "CRYSTALS", "basalt's cousin, in fields"), ("clouded", clouded, "CLOUDS", "drawn out one way, veins along them"), ("splinters", splinters, "SPLINTERS", "the wall's shards, lying flat"))


SANDSTONE = (("soft", soft_slabs, "BY THE TILE", "soft slabs, one to six tiles"), ("softer", lambda X, Y, land=None: soft_slabs(X, Y, land, 2651, 1.8, 24.0, 0.72), "BROADER", "larger, more of the old ripples"), ("softest", lambda X, Y, land=None: soft_slabs(X, Y, land, 2671, 1.4, 16.0, 0.30), "PLAINER", "calm, few ripples"))
MARBLE = (("plates", polished, "PLATES", "each its own cut"), ("block", lambda X, Y, land=None, rows=None: polished(X, Y, land, rows, 2731, True), "ONE BLOCK", "veins run on through"), ("facets", facets, "FACETS", "the wall's glass, by the tile"), ("two", lambda X, Y, land=None, rows=None: polished(X, Y, land, rows, 2761, False, True), "TWO TONES", "darker plates in it"))
