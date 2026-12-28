#!/usr/bin/env python3
"""
Ore that has come up through the floor of a cave, in lumps to break (the owner, 28 December 2026: "nubbins in caverns"; "Iterate a ton on those"; "they are lodged into the ground and rise naturally with a "breakup" from the ground!"; and of a sheet of tries: "i like this version best, but maybe some more
stone in there"). Copper grows in round lumps run together, green in the hollows between them; tin in pale blocks grown through each other. Stones of the land are pushed up among it, and round its foot the floor's own slabs are lifted and split, with crumbs of them lying about.

Three sizes: half a tile, a tile, over two tiles; no two alike. Each is carved as one thing (solid.py), and beside it goes what is flat on the floor round it (`broken`): where the floor is lighter or darker, by the pixel, so that it lies on any floor.

    python3 -W ignore tools/mockups/orelumps.py out.png [sheet|metals|close|cave]
"""

import os
import sys

_A = sys.argv[1:]; sys.argv = [sys.argv[0], "none"]; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from PIL import Image  # noqa: E402
import ores as O  # noqa: E402
from ores import A, F, H, field, pieces, number  # noqa: E402
from oreblocks import CU, PATINA, SN, Ore  # noqa: E402
from solid import join, seen  # noqa: E402

FE = A("#1c0f12", "#43201f", "#703a2f", "#9d5f49", "#c98f70", "#efc7a4", "#fff1dc")
MET = dict(copper=CU, tin=SN, iron=FE)
BODY = dict(earth=A("#1f1820", "#312732", "#463943", "#5f4f56", "#7a686c", "#98857f", "#b8a596", "#d6c6b2"), stone=A("#1c1828", "#2c263c", "#3f3853", "#554c6c", "#6e6487", "#8a80a4", "#aaa2c0", "#cbc5d8"), moss=A("#141a0f", "#202a16", "#303d20", "#43532b", "#5a6c3a", "#778a4f", "#9aac6e", "#c2cf9a"), rimstone=A("#0e1d1d", "#173030", "#234544", "#335d5a", "#497a74", "#679a90", "#90bdb0", "#c2ded0"),
            basalt=A("#121219", "#1e1e28", "#2d2d3a", "#40414f", "#575866", "#737582", "#969aa4", "#c0c3ca"), slate=A("#101722", "#1b2534", "#29374a", "#3a4b61", "#50647b", "#6d8398", "#94a8b8", "#c4d1da"))
SUNNY = np.array([-0.46, 0.34, 0.82], F)


def ramp_of(base, warm=0.0):
    b = np.array(base, F); k = np.array([0.30, 0.45, 0.61, 0.78, 0.93, 1.05, 1.20, 1.40], F)[:, None]; cool = np.array([0.94, 0.95, 1.06], F); return np.clip(b * k * np.where(k < 0.9, cool, 1.0), 0, 255).astype(F)


FLOOR = dict(stone=ramp_of((108, 107, 139)), moss=ramp_of((92, 96, 66)), rimstone=ramp_of((77, 107, 110)), basalt=ramp_of((121, 124, 133)), slate=ramp_of((84, 98, 118)), earth=ramp_of((184, 116, 95)))


def body(seed, r, high, ry=0.76):
    """Planes of a stone as garden.stone has them: a broad top, sides, and where they turn over."""
    rng = np.random.default_rng(900 + seed); ry = r * (ry - 0.04 + 0.08 * rng.random()); P = []; lean = 0.16 * (rng.random() - 0.5); P.append((np.array([lean - 0.12, 0.16 + 0.12 * rng.random(), 1.0]), 0.70 + 0.08 * rng.random())); n = 6 + int(rng.random() * 2); a0 = rng.random() * 6.28
    for k in range(n):
        a = a0 + 6.2832 * (k + 0.34 * (rng.random() - 0.5)) / n; P.append((np.array([np.cos(a), np.sin(a), 0.10 + 0.16 * rng.random()]), 0.90 + 0.10 * rng.random())); b = a + 0.5 * (rng.random() - 0.5); P.append((np.array([0.86 * np.cos(b), 0.86 * np.sin(b), 0.50 + 0.22 * rng.random()]), 0.90 + 0.08 * rng.random()))
    return np.array([p / np.linalg.norm(p) for p, _ in P]).astype(F), np.array([d for _, d in P]).astype(F), r, ry, high


def shaped(b):
    N_, D_, r, ry, high = b
    def f(x, y, z, off=0.0): q = np.stack([x / r, (y + ry) / ry, z / high]); d = np.tensordot(N_, q, 1) - D_[:, None]; m = np.log(np.exp(np.clip(14 * d, -40, 40)).sum(0)) / 14; return m * min(r, ry, high) * 0.80 + off, d
    return f


def tones_of(b, x, y, z, d, seed):
    N_, D_, r, ry, high = b; o = np.sort(d, 0)[::-1]; first, second = np.argsort(d, 0)[-1], np.argsort(d, 0)[-2]; other = np.where(first == 0, second, first); rid = ((o[0] - o[1]) < 0.85 / min(r, high)) & ((first == 0) | (second == 0)) & (N_[other][:, 1] > 0.05 - 0.35 * (N_[other][:, 0] < 0))
    return np.where(rid, 1.25, np.where(first == 0, 0.45, 0.0)) + 0.5 * (field(x + 60 + 7 * seed, (y - z) + 60, 3.6, 50 + seed % 20) - 0.5) - 0.8 * np.clip(1 - z / 2.0, 0, 1)


def grown(rock, metal, lumps, stones, seed=0, ring=(6.0, 4.4, -3.6), plates=7, plate=(2.0, 3.4), lift=(1.2, 2.6), green=0.22, shine=0.95, turn=0.0):
    """Metal in round lumps run together, stones of the land pushed up among it, and the floor's own slabs broken and lifted round it. `ring`: how wide and how deep the place is where the floor is broken, and how far north its middle."""
    rng = np.random.default_rng(8100 + seed)
    if metal == "tin":                                                                                       # (in cubes grown through one another: where copper has one round lump, two or three of them)
        more = []
        for (a, b, c, s) in lumps:
            v = 1 if rng.random() < 0.5 else -1
            if s < 3.6: more.append((a, b, c, s * 1.02)); continue
            more.append((a - v * 0.18 * s, b - 0.12 * s, c + 0.06 * s, s * 0.86)); more.append((a + v * 0.66 * s, b + 0.42 * s, c - 0.16 * s, s * 0.58))
        lumps = more
    R_ = [np.linalg.qr(rng.normal(size=(3, 3)))[0].astype(F) for _ in lumps]; B = [(cx, cy, body(sd, r, h_)) for (cx, cy, sd, r, h_) in stones]; P = []; Rx, Ry, y0 = ring
    span = np.pi + 1.1
    for k in range(plates):
        th = turn - 0.55 + span * (k + 0.5 + 0.30 * (rng.random() - 0.5)) / plates; w = span / plates * (0.30 + 0.17 * rng.random()); A0 = Rx * (0.70 + 0.10 * rng.random()); A1 = A0 + plate[0] + (plate[1] - plate[0]) * rng.random(); up_h = lift[0] + (lift[1] - lift[0]) * rng.random(); P.append((np.cos(th), np.sin(th), w, A0, A1, up_h, 0.5 * (rng.random() - 0.5), 0.5 * (rng.random() - 0.5), rng.random()))
    def m_(x, y, z):
        D = None
        for (a, b, c, s), M in zip(lumps, R_):
            q = np.stack([x - a, y - b, (z - c) / 0.92]); d = np.sqrt((q * q).sum(0) + 1e-6) - s if metal != "tin" else np.max(np.abs(M @ q), 0) - s * 0.80; D = d if D is None else (join(D, d, 0.9) if metal == "copper" else np.minimum(D, d))
        return D + (0.30 * (field(x * 1.0 + 30, (y - z) * 1.0 + 60, 2.2, 90 + seed) - 0.5) * 2 if metal != "tin" else 0)
    def st(x, y, z):
        D = np.full(x.shape, 99.0, F)
        for (cx, cy, b) in B: D = np.minimum(D, shaped(b)(x - cx, y - cy, z)[0])
        return D
    def one(k, x, y, z):
        c, s, w, A0, A1, up_h, s0, s1, _ = P[k]; Y_ = (y - y0) * Rx / Ry; a = x * c + Y_ * s; b = -x * s + Y_ * c; q = np.clip((A1 - a) / (A1 - A0), -0.2, 1.1); top = 0.55 + up_h * q + 0.16 * b * s1 * 2; e = np.maximum(np.maximum(a - A1 - s0 * b, A0 - a), np.abs(b) - a * np.tan(w) + 0.35) * 0.80; return np.maximum(e, z - top), top
    def pl(x, y, z): return np.min(np.stack([one(k, x, y, z)[0] for k in range(len(P))]), 0) if P else np.full(x.shape, 99.0, F)
    f = lambda x, y, z: np.maximum(np.minimum(np.minimum(m_(x, y, z), st(x, y, z)), pl(x, y, z)), -z)
    def dress(x, y, z, nn):
        a, b, c = m_(x, y, z), st(x, y, z), pl(x, y, z); on = (a < b) & (a < c); flat_ = (c < b) & (c <= a); L_ = np.stack([np.sqrt((x - l[0]) ** 2 + (y - l[1]) ** 2 + (z - l[2]) ** 2) - l[3] for l in lumps]); o = np.sort(L_, 0); gap = (o[1] - o[0] if len(lumps) > 1 else np.full(x.shape, 9.0)) < 0.8; spec = nn @ SUNNY > shine; q = (-0.75 if metal != "tin" else -1.75) + (1.2 if metal != "tin" else 0.9) * spec - 1.1 * (gap & (metal != "tin")); old = on & (metal == "copper") & (field(x + 50, (y - z) + 40, 3.0, 95 + seed) + 0.5 * gap - 0.18 * nn[:, 2] + 0.35 * (np.minimum(b, c) < 0.9) > 1 - green); t = np.zeros(x.shape, F)
        for k, (cx, cy, bb) in enumerate(B): s_, d = shaped(bb)(x - cx, y - cy, z); w_ = s_ <= b + 0.05; t = np.where(w_, tones_of(bb, x - cx, y - cy, z, d, k), t)
        t = np.where(~on & ~flat_ & (a < 0.7), np.minimum(t, -0.7), t); W_ = np.stack([one(k, x, y, z)[0] for k in range(len(P))]) if P else np.zeros((1,) + x.shape, F); who = W_.argmin(0); up_ = nn[:, 2] > 0.45; rim = np.zeros(x.shape, F)
        if P:
            for k in range(len(P)):
                w_ = who == k
                if not w_.any(): continue
                c_, s_, wd, A0, A1, up_h, s0, s1, _ = P[k]; Y_ = (y[w_] - y0) * Rx / Ry; aa, bb = x[w_] * c_ + Y_ * s_, -x[w_] * s_ + Y_ * c_; side = np.abs(bb) - aa * np.tan(wd) + 0.35; rim[w_] = np.where((side > -0.75) & (bb * (0.5 * c_ + 0.8 * s_) < 0), 0.9, 0.0)      # the edge of it that faces the light
        top = np.where(up_, 0.05 + 0.6 * (np.mod(who * 0.618 + 0.2, 1.0) - 0.5) + rim, -1.5); return np.where(old, np.minimum(q, 0.2) - 0.55, np.where(on, q, np.where(flat_, top, t))), np.where(old, 2, np.where(on, 1, np.where(flat_, 3, 0)))
    w = int(max([abs(l[0]) + l[3] for l in lumps] + [abs(s[0]) + s[3] for s in stones] + [Rx * 0.8 + plate[1] + 1]) * 2) + 6; back = int(max([l[3] - l[1] for l in lumps] + [2 * s[3] * 0.82 - s[1] for s in stones] + [Ry * 0.8 - y0 + plate[1]])) + 4; front = int(max([0] + [l[1] + l[3] for l in lumps] + [s[1] for s in stones] + [y0 + Ry * 0.8 + plate[1]])) + 3; high = int(max([l[2] + l[3] for l in lumps] + [s[4] * 1.1 for s in stones])) + 3
    s_ = seen(f, w + w % 2, back, front, high, [BODY[rock], MET[metal], PATINA, FLOOR[rock]], dress, fine=4, base=1.55, sun=3.5, fill=1.6, close=0.8, shade=0.45, stride=0.55, steps=130); A_ = sorted((np.arctan2(p[1], p[0]), p[4]) for p in P); s_.rays = [((A_[k][0] + A_[k + 1][0]) / 2, (A_[k][1] + A_[k + 1][1]) / 2) for k in range(len(A_) - 1)]; return s_


def broken(ring, seed=0, size=5.0, reach=1.62, crumbs=8, rays=(), long=(4, 8)):
    """The floor round it, flat, where it is broken but not lifted: pieces of it, each a little lighter or darker, a crack between them, and crumbs. (across, down) from the foot of the thing: how much lighter or darker the floor is there."""
    rng = np.random.default_rng(8300 + seed); Rx, Ry, y0 = ring; M = {}; R = int(Rx * reach) + 6; Y, X = np.mgrid[int(y0 - Ry * reach) - 5:int(y0 + Ry * reach) + 6, -R:R + 1].astype(F); own, other, e, dx, dy, u, v = pieces(X + 400 + 37 * seed, (Y + 300) * 1.18, size, 8400, 0.95, 0.5); mx, my = X - u, Y - v / 1.18; far = lambda a, b: np.sqrt((a / Rx) ** 2 + ((b - y0) / Ry) ** 2); n = field(mx + 90, my + 60, 5.0, 8410 + seed) - 0.5; inn = far(mx, my) + 0.55 * n < reach * 0.80; here = far(X, Y) + 0.35 * (field(X + 90, Y + 60, 4.0, 8411 + seed) - 0.5) < reach; near = np.clip((reach - far(X, Y)) / (reach - 0.9), 0, 1)
    lit_ = -(0.6 * dx + 0.8 * dy); crack = here & (e < 0.62) & (H(X, Y, 8412) < 0.35 + 0.75 * near); k = np.where(crack, 0.74 - 0.24 * near, np.where(inn & (e < 1.7) & (lit_ > 0.45), 1.12, np.where(inn, 0.92 + 0.13 * number(own, 3), 1.0)))
    for a, b in np.argwhere(np.abs(k - 1) > 0.02): M[(int(X[a, b]), int(Y[a, b]))] = float(k[a, b])
    for (a, A1) in rays:                                                                                    # and the splits that go on out from between the slabs, each with a bend in it
        L = long[0] + (long[1] - long[0]) * rng.random(); r_ = A1 - 1.5; b = a + 0.35 * (rng.random() - 0.5); x, y = r_ * np.cos(a), r_ * np.sin(a) * Ry / Rx + y0; bend = int(L * (0.35 + 0.3 * rng.random()))
        for i in range(int(L + 1.5)):
            p_ = (int(np.floor(x)), int(np.floor(y))); M[p_] = 0.52 if i < L * 0.5 else 0.68; q_ = (p_[0], p_[1] + 1) if abs(np.cos(b)) > 0.75 else (p_[0] + 1, p_[1])
            if q_ not in M or M[q_] > 0.8: M[q_] = 1.13
            if i == bend: b += 0.9 if rng.random() < 0.5 else -0.9
            x += np.cos(b); y += np.sin(b) * 0.9
    for q in range(crumbs):
        a = np.pi * (-0.15 + 1.3 * rng.random()); d = 1.22 + 0.55 * rng.random(); x, y = int(Rx * d * np.cos(a)), int(y0 + Ry * d * np.sin(a)); two = rng.random() < 0.55
        for i in range(2 if two else 1): M[(x + i, y)] = 1.40 if i == 0 else 1.22; M[(x + i, y + 1)] = 0.84 if two else 0.55
        M[(x + (2 if two else 1), y + 1)] = 0.58
    return M


# what grows where: small ones, half a tile; ones a tile large; great ones, over two. Each: the metal (across, down, up, how large), the stones among it (across, down, which, half as wide, how high), and how wide and deep the floor is broken
SMALLS = [([(0.2, -3.4, 1.8, 3.4), (2.8, -1.6, 0.6, 2.1)], [(-3.0, 0.2, 40, 2.8, 4.0), (3.4, -3.4, 7, 2.8, 4.6)], (4.8, 3.4, -2.6)),
          ([(-0.8, -3.4, 2.2, 3.2), (2.4, -1.4, 0.9, 2.2)], [(2.8, -3.4, 14, 3.2, 6.0), (-3.2, 0.4, 22, 2.6, 3.2)], (4.8, 3.4, -2.6)),
          ([(1.0, -3.0, 1.8, 3.2), (-1.4, -1.0, 0.8, 2.0)], [(-2.8, -3.0, 31, 3.1, 5.8), (3.6, 0.4, 10, 2.6, 3.2)], (4.8, 3.4, -2.6))]
TILES = [([(-0.4, -5.2, 4.0, 4.3), (4.2, -3.2, 1.8, 3.0), (-3.8, -1.8, 1.0, 2.4)], [(-5.0, -4.6, 31, 3.6, 7.2), (0.4, 0.9, 40, 3.2, 5.4), (5.2, -5.8, 10, 3.4, 7.4)], (7.0, 4.8, -4.2)),
         ([(1.2, -5.2, 4.6, 4.1), (-2.8, -3.2, 2.0, 3.2), (4.8, -1.8, 1.0, 2.4)], [(-4.4, -5.8, 7, 3.8, 8.4), (1.4, 0.9, 16, 3.4, 5.0), (5.8, -4.6, 22, 3.2, 6.4), (-5.6, 0.4, 13, 2.6, 3.4)], (7.0, 4.8, -4.2)),
         ([(-2.4, -4.8, 3.6, 3.8), (2.4, -3.0, 2.0, 3.2), (-5.0, -1.4, 0.6, 2.2)], [(4.2, -5.8, 19, 4.4, 10.0), (-0.8, 0.9, 52, 3.4, 5.0), (5.6, 0.4, 28, 2.8, 3.8), (-5.4, -5.4, 5, 3.0, 5.6)], (7.2, 4.8, -4.2)),
         ([(0.2, -4.8, 3.2, 4.1), (-3.8, -2.0, 1.2, 2.7), (4.4, -2.4, 1.2, 2.7)], [(-3.8, -6.0, 16, 4.0, 9.4), (4.6, -5.8, 7, 3.4, 7.2), (0.6, 0.9, 10, 3.4, 5.0)], (7.2, 4.8, -4.2))]
GREATS = [([(-3.4, -8.4, 7.6, 6.0), (4.4, -7.0, 4.4, 5.0), (-7.2, -3.4, 2.8, 3.5), (8.4, -3.6, 2.6, 3.3), (1.8, -1.6, 2.4, 2.9)], [(-9.8, -6.8, 31, 5.4, 12.4), (-2.6, 1.0, 16, 4.6, 8.0), (5.0, 1.0, 40, 3.8, 6.0), (9.8, -7.8, 10, 5.4, 11.4), (1.6, -12.0, 7, 6.2, 15.0)], (12.6, 7.0, -5.8)),
          ([(3.0, -9.0, 8.4, 5.7), (-2.8, -6.6, 5.2, 5.0), (7.8, -4.2, 3.4, 3.8), (-7.4, -3.2, 2.4, 3.2), (3.8, -1.8, 2.2, 2.8)], [(-8.4, -8.0, 19, 6.0, 14.4), (-0.6, 1.0, 52, 4.4, 7.6), (10.6, -7.0, 22, 4.8, 10.0), (-5.6, 1.2, 7, 3.2, 4.4), (7.4, 1.2, 28, 3.4, 4.8)], (12.6, 7.0, -5.8)),
          ([(-5.4, -7.8, 6.2, 5.4), (1.0, -8.0, 5.8, 5.0), (7.0, -4.2, 3.4, 3.9), (-9.4, -3.4, 2.2, 3.2), (-1.4, -2.0, 2.4, 2.9)], [(6.8, -9.8, 25, 6.4, 15.6), (2.4, 1.0, 46, 4.6, 7.8), (-5.4, 1.0, 13, 4.0, 6.0), (11.0, -2.0, 40, 4.0, 6.4), (-9.8, -8.0, 5, 4.4, 9.0)], (12.8, 7.0, -5.8))]


def made(rock, metal, size, k):
    l, s, ring = (SMALLS, TILES, GREATS)[size][k]; g = grown(rock, metal, l, s, 10 * size + k, ring, (5, 6, 8)[size], ((1.8, 3.8), (2.4, 6.0), (3.6, 8.8))[size], ((1.0, 2.0), (1.6, 3.2), (2.6, 5.0))[size]); return g, broken(ring, 10 * size + k, (3.8, 4.6, 6.0)[size], (1.60, 1.60, 1.56)[size], (4, 7, 13)[size], g.rays, ((2, 4), (3, 6), (5, 9))[size])


def on_floor(rows, out, S=8, back=(108, 101, 126), gap=14):
    P = [[(s, g, *np.nonzero(s.on)) for (s, g) in row] for row in rows]; H_ = [max(ys.max() - ys.min() + 1 for _, _, ys, _ in r) + 6 for r in P]; W_ = max(sum(xs.max() - xs.min() + 1 + gap for _, _, _, xs in r) for r in P) + gap; o = np.full((sum(H_) + gap * len(P), W_, 3), back, F); y = 0
    for r, h_ in zip(P, H_):
        x = gap; y += h_ + gap - 8
        for (s, g, ys, xs) in r:
            fx, fy = x - (xs.min() - s.ox), y - 2
            for (a, b), k in g.items():
                if 0 <= fy + b < o.shape[0] and 0 <= fx + a < o.shape[1]: o[fy + b, fx + a] = np.minimum(255, np.array(back, F) * k)
            low = s.on & (np.arange(s.on.shape[0])[:, None] > s.oy - 9)                                       # its shadow, down and to the right
            for q in range(1, 5): a, b = np.nonzero(low); a, b = a - s.oy + fy + (q + 1) // 2, b - s.ox + fx + q; ok = (a < o.shape[0]) & (b < o.shape[1]); m = np.zeros(o.shape[:2], bool); m[a[ok], b[ok]] = True; o[m] = np.minimum(o[m], np.array(back, F) * 0.66)
            a, b = ys - s.oy + fy, xs - s.ox + fx; ok = (a >= 0) & (a < o.shape[0]) & (b < o.shape[1]); o[a[ok], b[ok]] = s.rgb[ys[ok], xs[ok]]; x += xs.max() - xs.min() + 1 + gap
        y += 8
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((o.shape[1] * S, o.shape[0] * S), 0).save(out)


PLACES = ((5.3, 9.4, 1, 0), (6.7, 10.9, 0, 0), (13.1, 7.0, 1, 1), (11.2, 12.4, 2, 0), (15.8, 9.0, 0, 1), (4.4, 12.2, 0, 2), (8.0, 12.3, 1, 2))


def standing(c, places=PLACES):
    for (x, y, size, k) in places:
        s, g = made(c.of, c.metal, size, k); X, Y = int(round((x + c.at0[0]) * 16)), int(round((y + c.at0[1]) * 16))
        for (a, b), q in g.items():
            if 0 <= Y + b < c.H and 0 <= X + a < c.W and c.floor[Y + b, X + a]: c.img[Y + b, X + a] = np.minimum(255, c.img[Y + b, X + a] * q)
        c.put(s, x + c.at0[0], y + c.at0[1])


ROW, ROW2 = ((5.0, 11.3, 0, 1), (7.0, 11.5, 1, 1), (9.3, 11.4, 1, 3), (12.3, 12.0, 2, 0)), ((5.0, 11.3, 0, 0), (7.0, 11.5, 1, 0), (9.3, 11.4, 1, 2), (12.3, 12.0, 2, 1))


def close(rock, metal, row, s=9):
    c = Ore(rock, metal, "none"); standing(c, row); (ox, oy), warm = c.at0, (1.0, 0.92, 0.80); im = c.lit(view=(0, 0, 336, 272), torch=((3.6, 9.4), (17.0, 9.6)), ambient=(0.60, 0.60, 0.66), lamps=(((8.0 + ox) * 16, (10.6 + oy) * 16, 9.0, warm, 0.62), ((12.0 + ox) * 16, (11.2 + oy) * 16, 8.0, warm, 0.40))); return O.big(im[int(8.75 * 16):int(12.8 * 16), int(4.0 * 16):int(14.6 * 16)], s)


def whole(rock, metal, how, view=(12, 36, 300, 180), s=5):
    c = Ore(rock, metal, how); standing(c, ((5.3, 9.2, 1, 0), (6.9, 10.9, 0, 0), (13.1, 7.0, 1, 1), (11.0, 12.4, 2, 0), (15.9, 8.8, 0, 1), (4.5, 12.0, 0, 2), (15.2, 12.2, 1, 3))); return O.big(c.lit(view=view, torch=((4.6, 6.0), (13.5, 5.2), (8.2, 11.2)), dig=(12.55, 9.6, "West", 0, "stone"), ambient=(0.44, 0.44, 0.52)), s)


if __name__ == "__main__":
    what = _A[1] if len(_A) > 1 else "close"
    if what == "sheet": on_floor([[made("stone", "copper", 0, k) for k in range(3)] + [made("stone", "copper", 1, k) for k in range(2)], [made("stone", "copper", 1, k) for k in (2, 3)] + [made("stone", "copper", 2, 0)], [made("stone", "copper", 2, k) for k in (1, 2)]], _A[0], 10)
    if what == "metals": on_floor([[made(r, m, s, k) for (s, k) in ((0, 1), (1, 1), (1, 3), (2, 0))] for (r, m) in (("stone", "copper"), ("rimstone", "tin"), ("slate", "iron"))], _A[0], 7)
    if what == "close": O.titled([("copper, as it comes up through the floor", close("stone", "copper", ROW)), ("no two alike", close("stone", "copper", ROW2)), ("tin, in rimstone", close("rimstone", "tin", ROW)), ("in a cave, with number 2 in the walls", whole("stone", "copper", "two"))], 1, 16, 58, 38).save(_A[0])
    if what == "cave": whole("stone", "copper", _A[2] if len(_A) > 2 else "two").save(_A[0])
