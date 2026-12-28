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


SANDSTONE = (("bands", bands, "BANDS", "the wall seen from above"), ("slabs", slabs, "SLABS", "plates, sand in the joints"), ("drifted", drifted, "BOTH", "stone that shows through the sand"), ("ripples", ripples, "OLD SEABED", "ripples turned to stone"))
MARBLE = (("shards", shards, "SHARDS", "the wall, worn smooth"), ("veins", veins, "VEINS", "calm, long veins"), ("seamed", seamed, "GOLD SEAMS", "broken once, healed with gold"), ("two", two, "TWO KINDS", "dark patches in the white"))
