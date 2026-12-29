#!/usr/bin/env python3
"""
Ore that has come up through the floor of a cave, as rocks (the owner, 29 December 2026: "Ore nubbins on the ground are good but can be better! See other rocks on the ground and boulders at the beach! Catch a nice 3d look and exciting to find them!"; and of the first of these: "maybe both nubbins and
crystals are a bit over the top? Can we tune down a little? Still really focus on look, nudged in, semi 3d.. but we can do so much better! And a tad smaller?", "Colors are maybe fine.. mostly how they look, size").

Low clusters of three to five stones that lean on each other, some of them metal. Every stone is a boulder as the beach has them: a broad top in the light, a pale ridge where it turns over, dark sides. But it is cut by a few planes and looked at exactly, a pixel at a time, so that every side is one flat
tone and every edge a line: at this size a stone carved round and then drawn small is a blur. Copper grows in stones of its own, tin in blocks; in basalt the rock is columns, in the moss land moss lies on the tops. Plates of the floor itself are pushed up here and there at the foot.

    python3 -W ignore tools/mockups/orerocks.py out.png [land,metal]
"""

import sys

import numpy as np
from PIL import Image

F = np.float64
def R(*h): return np.array([[int(q[i:i + 2], 16) for i in (1, 3, 5)] for q in " ".join(h).split()], F)
def unit(v): v = np.array(v, F); return v / np.linalg.norm(v)
SUN = unit((-0.50, 0.30, 0.82)); SKY = unit((0.10, 0.80, 0.50))
RAMP = dict(
    stone=R("#2b2637 #3d364f #514967 #6a6182 #8b82a2 #a89fbd #c9c1d9 #e6e0ef"),
    earth=R("#37262c #51393a #6d4c45 #8a6354 #ac806b #c9a489 #e2c6a9 #f6e6cf"),
    moss=R("#262c22 #364030 #48533e #606c4f #808c67 #9fab81 #c2cba4 #e2e8c8"),
    basalt=R("#262833 #333644 #444857 #5a5f6f #7a808e #979da8 #b8bdc6 #dadde2"),
    rimstone=R("#163331 #234a46 #326059 #467a6f #649e8f #88bba8 #b2d6c3 #dbf1e3"),
    copper=R("#5a2216 #82301b #ab4522 #cf632f #ea8443 #f8a963 #fdcf95 #fff0d2"),
    tin=R("#28325a #3a4c7e #5270a6 #7398c8 #9bbce2 #bfd9f0 #e0f0fb #ffffff"),
    slate=R("#141b38 #1b2a50 #284070 #385892 #4d74b2 #6c94cc #98b9e4 #d4e4f8"),
    iron=R("#3a2028 #56292a #7a3b30 #9c5139 #a9adbd #c4c8d4 #dfe2ea #f7f8fb"),
    lode=R("#151722 #1d202c #282d41 #3f4764 #6877a4 #9db0dc #dbe6fb #ffffff"),
    coal=R("#1c1f2b #252937 #303547 #41475f #5c6482 #8d97b6 #c8d1e6 #f4f7fc"),
    slab=None)


STEEL = R("#50576f #69728d #828ca8 #a0aac3 #ccd4e6 #f2f5fb"); RUST = R("#2c1c27 #41272c #5b3431 #78453a #96604c #b58468"); OCT = (1.36, 2.7, 0.45); LODE = -0.95
MOSS = R("#26401b #355521 #486f29 #608b33 #7fa93f #a3c65a #c9e083")


class Rock:
    """A boulder as the beach has them, of flat sides: a broad top, a narrow slope round it, and its sides."""
    def __init__(c, stuff, at, r, high, seed=0, n=6, lean=(0, 0), slope=0.0, ry=None, top=0.74, under=False, turn=None, sharp=0.0, form=None):
        rng = np.random.default_rng(700 + seed); c.stuff = stuff; c.at = np.array(at, F); ry = ry or r * 0.80; S = np.array([r, ry, high]); N_, D_ = [], []
        plain = form is not None; N_.append(np.array([-0.10 + 0.20 * (rng.random() - 0.5), 0.14 + 0.14 * rng.random(), 1.0]) if not plain else np.array([0.10 * (rng.random() - 0.5), 0.06, 1.0])); D_.append(top); a0 = rng.random() * 6.28 if turn is None else turn; c.tops = 1
        if r > 3.3 and not plain:                                                                             # its top broken in two, the lower part away from the light
            v = 1 if rng.random() < 0.75 else -1; a = (0.15 + 0.9 * rng.random()) * v if v > 0 else np.pi - 0.6 * rng.random(); t = 0.40 + 0.16 * rng.random(); N_.append(np.array([t * np.cos(a), t * np.sin(a) * 0.7, 1.0])); D_.append(top + t * (0.04 + 0.16 * rng.random())); c.tops = 2
        for k in range(n):
            a = a0 + 2 * np.pi * (k + (0.62 if not plain else 0.0) * (rng.random() - 0.5)) / n; N_.append(np.array([np.cos(a), np.sin(a), 0.12 + 0.20 * rng.random() + sharp if not plain else 0.0])); D_.append(0.80 + 0.26 * rng.random() if not plain else 0.88)
        if slope:
            m = n if r > 4 else 4
            for k in range(m): a = a0 + 0.5 + 2 * np.pi * (k + 0.4 * (rng.random() - 0.5)) / m; N_.append(np.array([0.80 * np.cos(a), 0.80 * np.sin(a), 0.62])); D_.append((0.88 + 0.08 * rng.random()) + (1 - slope) * 0.3)
        if under:
            for k in range(4): a = a0 + 0.8 + 1.571 * k; N_.append(np.array([0.8 * np.cos(a), 0.8 * np.sin(a), -0.6])); D_.append(0.55)
        N_ = np.array(N_) / S; L = np.linalg.norm(N_, axis=1); c.N, c.D = N_ / L[:, None], np.array(D_) / L
        lx, ly = lean
        if lx or ly: M = np.array([[1, 0, -lx], [0, 1, -ly], [lx, ly, 1]], F); q, _ = np.linalg.qr(M.T); q *= np.sign(np.diag(q)); c.N = c.N @ q.T
        c.mid = np.array([0.0, -ry, 0.0]); c.r = r; c.of = None; c.seed = seed
    def enter(c, X, Y):
        b = c.at + c.mid; e = c.N @ np.array([0, 1.0, 1.0]); o = c.N[:, 0][:, None] * (X - b[0]) + c.N[:, 1][:, None] * (Y - b[1]) - c.N[:, 2][:, None] * b[2] - c.D[:, None]; hi, lo = np.full(X.shape, 1e9), np.full(X.shape, -1e9); a = np.zeros(X.shape, int); ok = np.ones(X.shape, bool)
        for k in range(len(c.D)):
            if abs(e[k]) < 1e-9: ok &= o[k] <= 0; continue
            z = -o[k] / e[k]
            if e[k] > 0: m = z < hi; hi = np.where(m, z, hi); a = np.where(m, k, a)
            else: lo = np.maximum(lo, z)
        return ok & (hi > lo + 1e-6), hi, a


class Octa(Rock):
    """Lodestone grows in eight faces: a point up, four sides toward the sky and four under them."""
    def __init__(c, stuff, at, r, high, seed=0, turn=0.6, lean=(0, 0)):
        c.stuff = stuff; c.at = np.array(at, F); N_, D_ = [], []; S = np.array([r, r * 0.86, high * 0.62])
        for k in range(4):
            a = turn + np.pi / 2 * k
            for s_ in (1, -1): N_.append(np.array([np.cos(a), np.sin(a), 0.80 * s_])); D_.append(0.80)
        N_ = np.array(N_) / S; L = np.linalg.norm(N_, axis=1); c.N, c.D = N_ / L[:, None], np.array(D_) / L
        lx, ly = lean
        if lx or ly: M = np.array([[1, 0, -lx], [0, 1, -ly], [lx, ly, 1]], F); q, _ = np.linalg.qr(M.T); q *= np.sign(np.diag(q)); c.N = c.N @ q.T
        c.mid = np.array([0.0, -r * 0.86, high * 0.40]); c.r = r; c.of = None; c.seed = seed; c.tops = 0


def spots(seed, x, y, size):
    """A number for every place, the same over a few pixels: what is lighter here and darker there."""
    def h(i, j): v = (i * 374761393 + j * 668265263 + seed * 2147483647) & 0xffffffff; v = ((v ^ (v >> 13)) * 1274126177) & 0xffffffff; return ((v ^ (v >> 16)) & 0xffff) / 65535.0
    u, v = x / size + 0.37 * y / size + 40, y / (size * 0.8) + 40; i, j = np.floor(u).astype(np.int64), np.floor(v).astype(np.int64); a, b = u - i, v - j; a, b = a * a * (3 - 2 * a), b * b * (3 - 2 * b)
    return (h(i, j) * (1 - a) + h(i + 1, j) * a) * (1 - b) + (h(i, j + 1) * (1 - a) + h(i + 1, j + 1) * a) * b


def details(things, who, side, ridge, tops, H, w, half, back):
    """Worn places on a stone's top, a crack that runs in from its edge; pits in copper and a glint on it; a streak across a block of tin."""
    y, x = np.mgrid[0:H, 0:w]; T = np.zeros(who.shape); top = (who >= 0) & (side < tops)
    for q, c in enumerate(things):
        m = who == q
        if c.stuff == "slab" or not m.any(): continue
        n = spots(300 + c.seed + q, x - half, y - back, 3.3 if c.stuff != "copper" else 2.6); t = m & top & ~ridge
        if c.stuff == "lode": continue                                                                         # (each side of it one flat tone)
        if c.stuff == "tin":
            ys, xs = np.nonzero(t)
            if len(ys): a = (x - xs.mean()) + 1.1 * (y - ys.mean()); T = np.where(t & (np.abs(a - 0.6) < 0.8), T + 1.0, np.where(t & (a > 2.6), T - 0.6, T))
            continue
        T = np.where(t & (n > 0.74), T + 0.60, np.where(t & (n < 0.24), T - 0.80, T)); T = np.where(m & ~top & (n < 0.20), T - 0.7, T)
        if c.r > 4.2 and c.stuff != "copper":                                                                  # a crack, from the lit edge of the top inward
            rng = np.random.default_rng(1100 + c.seed + q); ys, xs = np.nonzero(m & ridge)
            if len(ys) > 3:
                k = int(rng.integers(1, len(ys) - 1)); a, b = xs[k] + 0.5, ys[k] + 0.5; dx, dy = 0.75 * (1 if a < xs.mean() else -1) * rng.random(), -0.85; L = int(2 + 0.7 * c.r)
                for j in range(L):
                    u, v = int(a), int(b)
                    if 0 <= v < H and 0 <= u < w and m[v, u] and side[v, u] < tops[v, u]: T[v, u] -= 1.3
                    if 0 <= v < H and 0 < u + 1 < w and m[v, u + 1] and T[v, u + 1] > -0.5 and side[v, u + 1] < tops[v, u + 1]: T[v, u + 1] += 0.5
                    a += dx; b += dy; dx += 0.9 * (rng.random() - 0.5)
    return T


class Sheet:
    pass


def drawn(things, land, half=20, back=26, front=6, base=0.95, sun=3.35, sky=1.25):
    """Rocks that stand and lie on the ground, as one picture: a sheet with its foot at (ox, oy)."""
    w, H = 2 * half, back + front; r, xs = np.mgrid[0:H, 0:w].astype(F); X, Y = (xs + 0.5 - half).ravel(), (r + 0.5 - back).ravel(); n = len(X); Z = np.zeros(n); who = np.full(n, -1); side = np.full(n, -1); T = np.zeros(n)
    for q, c in enumerate(things):
        ok, hi, a = c.enter(X, Y); m = ok & (hi > Z + 1e-6); Z = np.where(m, hi, Z); who = np.where(m, q, who); side = np.where(m, a, side)
        t = base + sun * np.maximum(c.N @ SUN, 0) + sky * np.maximum(c.N @ SKY, 0) + (0.55 if c.stuff == 'slab' else 0 if c.stuff in ('copper', 'tin', 'iron') else LODE if c.stuff == 'lode' else -0.95 if c.stuff == 'coal' else -0.60); T = np.where(m, t[a], T)
    G = lambda v: v.reshape(H, w); Z, who, side, T = G(Z), G(who), G(side), G(T); P = lambda v, f: np.pad(v, 1, constant_values=f); W, Q, TT, ZZ = P(who, -1), P(side, -1), P(T, 0), P(Z, 0.0); on = who >= 0; tops = np.array([c.tops for c in things] + [0])[who]; ridge = np.zeros(on.shape, bool); shade = np.zeros(on.shape)
    for dy, dx in ((1, 0), (0, 1), (0, -1)):                                                                  # a line of light where the top turns over to a side that is darker
        a, b, t = W[1 + dy:H + 1 + dy, 1 + dx:w + 1 + dx], Q[1 + dy:H + 1 + dy, 1 + dx:w + 1 + dx], TT[1 + dy:H + 1 + dy, 1 + dx:w + 1 + dx]; ridge |= on & np.isin(side, (0, 1)) & (side < tops) & (a == who) & (b >= tops) & (t < T - 0.30)
    for dy, dx, k in ((0, -1, 0.9), (-1, 0, 0.7), (0, 1, 0.9), (1, 0, 1.0)):                                  # a seam where one stands before another
        a, z = W[1 + dy:H + 1 + dy, 1 + dx:w + 1 + dx], ZZ[1 + dy:H + 1 + dy, 1 + dx:w + 1 + dx]; shade = np.where(on & (a >= 0) & (a != who) & (z > Z + 0.7), np.maximum(shade, k), shade)
    # no pixel that sticks out alone
    for _ in range(2):
        W2 = np.pad(on, 1); n4 = W2[:-2, 1:-1].astype(int) + W2[2:, 1:-1] + W2[1:-1, :-2] + W2[1:-1, 2:]; gone = on & (n4 <= 1); on = on & ~gone; who = np.where(gone, -1, who)
    low = np.clip(1 - Z / 1.6, 0, 1)                                                                          # and at the foot
    plate = np.array([c.stuff == "slab" for c in things] + [False])[who]; T = T + details(things, who, side, ridge, tops, H, w, half, back) + 1.15 * ridge - np.where(plate, 0.9, 1.7) * shade - np.where(plate, 0.0, 0.7) * low; K = np.round(T).astype(int)
    for _ in range(2):                                                                                        # no lone pixels
        PK, PW = np.pad(K, 1, constant_values=-99), np.pad(who, 1, constant_values=-1); N4 = [(PK[1 + b:H + 1 + b, 1 + a:w + 1 + a], PW[1 + b:H + 1 + b, 1 + a:w + 1 + a] == who) for b, a in ((0, 1), (1, 0), (0, -1), (-1, 0))]
        same = sum((k == K) & o for k, o in N4); near = np.stack([np.where(o, k, -99) for k, o in N4]); best = near.max(0); lone = on & (same == 0) & (best > -99) & ~ridge; K = np.where(lone, best, K)
    rgb = np.zeros((H, w, 3))
    for q, c in enumerate(things):
        m = who == q
        if m.any(): ramp = RAMP[c.stuff] if RAMP.get(c.stuff) is not None else slab_of(land); rgb[m] = ramp[np.clip(K[m], 0, len(ramp) - 1)]
    if land == "moss":
        green = np.array([c.stuff == "moss" and c.r > 1.9 for c in things] + [False])[who] & on; n = spots(77 + len(things), xs - half, r - back, 3.0) + 0.5 * (spots(78, xs - half, r - back, 1.7) - 0.5); cap = green & (side < tops) & (n > 0.40); hang = green & np.pad(cap, ((1, 0), (0, 0)))[:-1] & ~cap; cap |= hang & (spots(79, xs - half, r - back, 1.4) > 0.35)
        t = np.clip(np.round(2.6 + 3.4 * (n - 0.45) + 1.2 * ridge - 1.4 * (cap & ~(side < tops)) - 0.8 * (cap & ~np.pad(cap, ((0, 1), (0, 0)))[1:])), 0, 6).astype(int); rgb[cap] = MOSS[t[cap]]
    lode = np.array([c.stuff == "lode" for c in things] + [False])[who] & on
    if lode.any():
        LO = RAMP["lode"]
        for q, c in enumerate(things):                                                                        # (the edge that comes toward us, between the two sides of it that show most)
            if c.stuff != "lode": continue
            m = (who == q) & on; sides_, n_ = np.unique(side[m], return_counts=True)
            if len(sides_) < 2: continue
            a, b = sides_[np.argsort(-n_)[:2]]; a, b = (a, b) if T[m & (side == a)].mean() > T[m & (side == b)].mean() else (b, a)
            other = np.pad(m & (side == b), 1); near = other[1:-1, 2:] | other[2:, 1:-1]; line = m & (side == a) & near; rgb[line] = LO[np.clip(K[line] + 1, 5, 6)]
    iron = np.array([c.stuff == "iron" for c in things] + [False])[who] & on
    if iron.any(): t = iron & (side < tops) | iron & ridge; rgb[t] = STEEL[np.clip(K[t] - 2, 0, 5)]; t = iron & ~t; rgb[t] = RUST[np.clip(K[t], 0, 5)]          # bare metal on top, rust down its sides
    s = Sheet(); s.on, s.rgb, s.ox, s.oy, s.cast = on, rgb, half, back, None; s.kind = np.array([2 if c.stuff in ("copper", "tin", "iron", "lode", "coal") else 0 for c in things] + [0])[who]; s.value = T; return s


FLOOR = dict(slate=(86, 101, 146), stone=(108, 107, 139), earth=(184, 116, 95), moss=(92, 96, 66), basalt=(121, 124, 133), rimstone=(77, 107, 110))
def slab_of(land):
    b = np.array(dict(slate=(86, 101, 146), stone=(108, 105, 134), earth=(166, 106, 88), moss=(92, 96, 66), basalt=(121, 124, 133), rimstone=(77, 107, 110))[land], F); k = np.array([0.42, 0.56, 0.70, 0.84, 0.96, 1.10, 1.24, 1.38])[:, None]; cool = np.array([0.94, 0.95, 1.06]); return np.clip(b * k * np.where(k < 0.9, cool, 1.0), 0, 255)


def lay(rows, out, S=8, gap=9):
    P_ = [[(s, land, *np.nonzero(s.on)) for (s, land) in row] for row in rows]; Hs = [max(int(ys.max() - ys.min()) for _, _, ys, _ in r) + gap + 5 for r in P_]; Wd = max(sum(int(xs.max() - xs.min()) + 1 + gap for _, _, _, xs in r) for r in P_) + gap; o = np.zeros((sum(Hs), Wd, 3), F); y0 = 0
    for r, h_ in zip(P_, Hs):
        x = gap; o[y0:y0 + h_] = FLOOR[r[0][1]]; b0 = y0 + h_ - 6
        for (s, land, ys, xs) in r:
            fx, fy = x - int(xs.min()), b0 - int(ys.max()); foot = s.on & (np.arange(s.on.shape[0])[:, None] > ys.max() - 7); m = np.zeros(o.shape[:2], bool)
            for q in range(1, 5): a, b = np.nonzero(foot); a, b = a + fy + (q + 1) // 2, b + fx + q; ok = (a < o.shape[0]) & (b < o.shape[1]) & (a >= 0); m[a[ok], b[ok]] = True
            o[m] *= 0.68; o[ys + fy, xs + fx] = s.rgb[ys, xs]; x += int(xs.max() - xs.min()) + 1 + gap
        y0 += h_
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((o.shape[1] * S, o.shape[0] * S), 0).save(out); return o.shape


def slabs(Rx, Ry, y0, n, seed, r=(2.0, 3.0), lean=0.34):
    """Plates of the floor itself, broken loose and pushed up on their inner side, here and there round its foot; never a ring of them."""
    rng = np.random.default_rng(500 + seed); o = []; w = np.pi * 1.12 / n
    for k in range(n):
        a = np.pi * -0.06 + w * (k + 0.25 + 0.5 * rng.random()); q = r[0] + (r[1] - r[0]) * rng.random(); o.append(Rock("slab", (Rx * np.cos(a), y0 + Ry * np.sin(a) + 0.5 * q, -0.7), q, 1.7 + 0.5 * rng.random(), int(rng.integers(3, 90)), 5, (lean * np.cos(a), 0.7 * lean * np.sin(a)), ry=q * 0.72, top=0.92, form="plate"))
    return o




def comp(land, metal, size, k):
    """What a lump is put together from: low clusters of a few stones that lean on each other, some of them metal."""
    B, g, m = Rock, land, metal
    def q(at, r_, high, seed, n=6, slope=0.0, **b):
        if metal == "lode":                                                                                    # (eight faces, set as it grew: one of them toward us and the light, its foot in the rock)
            if r_ < (2.0 if size == 0 else 2.6 if size == 1 else 3.0): return []
            rng = np.random.default_rng(420 + seed + 5 * k); r_ = r_ * (1.0 if size == 2 else 1.12); z = OCT[2] * r_; return Octa(m, (at[0], at[1] + 0.10 * r_, at[2] - z), r_ * OCT[0], r_ * OCT[1], seed + k, 0.82 + 0.34 * (rng.random() - 0.5), (0.40 * (rng.random() - 0.5), 0.02 + 0.12 * rng.random()))
        if metal == "copper": return B(m, at, r_, high, seed, n, slope=slope, **b)
        rng = np.random.default_rng(60 + seed + 7 * k); return B(m, at, r_ * 0.98, high * 0.92, seed + k, 4, (0.34 * (rng.random() - 0.5), 0.26 * (rng.random() - 0.35)), ry=r_ * 0.94, top=0.94, turn=0.3 + 0.95 * rng.random(), form="block")
    def r(at, r_, high, seed, n=6, slope=0.0, **b):
        if land != "basalt": return B(g, at, r_, high, seed, n, slope=slope, **b)
        if r_ < 4.4: return B(g, at, r_ * 0.92, high * 1.04, seed, 6, (0.10 * (seed % 3 - 1), 0.0), top=0.96, turn=0.52, form="column")
        c = 3.3 if r_ < 7 else 3.8; rng = np.random.default_rng(80 + seed); o = []                             # (a great one is a stand of them, as its walls are)
        for j, row in enumerate((-1.0, 0.0, 1.0)):
            for u in (-1.5, -0.5, 0.5, 1.5) if j % 2 == 0 else (-1.0, 0.0, 1.0):
                x, y = u * c * 1.78, row * c * 1.36; far = np.hypot(x / r_, (y + 0.4) / (r_ * 0.8))
                if far < 0.86: o.append(B(g, (at[0] + x, at[1] - r_ * 0.8 + y + c * 0.86, at[2]), c, high * (1.08 - 0.40 * far - 0.10 * j + 0.14 * (rng.random() - 0.5)), seed + 3 * len(o), 6, top=0.96, turn=0.52, form="column"))
        return o
    small = [
        [r((-2.2, -1.8, 0), 3.0, 4.4, 40), q((1.2, -0.2, 0), 2.9, 3.8, 1, 5), r((4.2, 0.8, 0), 1.5, 1.5, 7, 5)],
        [r((-0.4, -0.8, 0), 4.2, 4.8, 2, slope=0.6), q((1.6, 0.8, 0), 2.3, 3.0, 3, 5)],
        [r((0.8, -2.6, 0), 3.4, 5.0, 16), q((-1.6, 0.2, 0), 2.5, 3.2, 5, 5), q((2.2, 0.6, 0), 1.9, 2.3, 4, 5)],
        [q((1.8, -0.8, 0), 2.8, 4.0, 0, 5), r((-2.2, 0.2, 0), 2.6, 3.2, 3), r((0.6, 1.2, 0), 1.3, 1.2, 5, 5)]]
    tile = [
        [r((-3.0, -2.0, 0), 4.6, 6.6, 19, slope=0.6), q((2.6, -0.4, 0), 4.2, 5.4, 4), q((-1.8, 1.0, 0), 2.0, 2.4, 1, 5), r((6.6, 1.2, 0), 1.7, 1.7, 7, 5)],
        [r((3.6, -4.0, 0), 4.0, 6.2, 13, slope=0.6), q((0.0, -1.4, 0), 4.4, 5.8, 5), r((-4.4, 0.4, 0), 3.0, 3.6, 3), r((4.6, 1.0, 0), 2.2, 2.4, 5, 5)],
        [r((0.0, -1.6, 0), 6.0, 7.2, 0, slope=0.7), q((-2.6, 0.8, 0), 2.5, 3.4, 0, 5), q((2.6, 0.4, 0), 2.9, 4.4, 3, 5)],
        [r((-4.6, -0.8, 0), 3.4, 4.8, 5), q((0.2, -1.0, 0), 3.8, 5.0, 2), r((4.8, -0.6, 0), 3.1, 4.0, 0), q((2.6, 1.2, 0), 1.8, 2.1, 4, 5)],
        [r((0.8, -4.2, 0), 5.0, 7.2, 20, slope=0.7), q((-2.6, -0.6, 0), 3.5, 4.6, 3), q((3.0, -0.2, 0), 2.8, 3.6, 5, 5), r((0.2, 1.2, 0), 1.6, 1.6, 1, 5)],
        [q((-3.2, -1.2, 0), 3.6, 5.2, 1), r((2.4, -1.6, 0), 4.8, 6.4, 9, slope=0.6), q((3.4, 1.0, 0), 2.2, 2.6, 2, 5), r((-1.2, 1.2, 0), 1.8, 1.8, 6, 5)]]
    great = [
        [r((-3.0, -2.6, 0), 8.0, 10.4, 16, 6, slope=0.7), q((-6.4, 0.8, 0), 3.2, 4.4, 1), q((0.6, 0.6, 0), 4.2, 6.0, 5), q((7.6, -0.4, 0), 3.9, 5.2, 2), r((11.4, 1.0, 0), 2.4, 2.4, 3, 5)],
        [r((-6.8, -2.0, 0), 5.8, 9.0, 8, slope=0.7), q((1.0, -2.0, 0), 6.0, 8.4, 4), r((8.4, -1.4, 0), 4.8, 6.8, 23, slope=0.6), q((-2.6, 1.2, 0), 2.7, 3.2, 3, 5), r((5.2, 1.6, 0), 2.4, 2.4, 0, 5)],
        [r((4.8, -5.6, 0), 6.2, 9.8, 4, slope=0.7), q((-2.8, -1.6, 0), 6.2, 8.4, 5), q((6.4, -0.2, 0), 3.9, 5.2, 1), r((-9.2, 0.0, 0), 3.8, 4.6, 4), r((1.6, 1.6, 0), 2.6, 2.7, 2, 5)],
        [r((1.0, -3.0, 0), 9.0, 9.4, 18, 6, slope=0.7), q((-5.4, 0.4, 0), 3.8, 5.0, 4), q((1.2, 1.0, 0), 3.1, 4.0, 0), q((6.8, -0.2, 0), 3.4, 4.6, 2), r((-9.6, -1.4, 0), 3.2, 4.8, 1)]]
    return [c for part in (small, tile, great)[size][k] for c in (part if isinstance(part, list) else [part])]


COUNT = (4, 6, 4)
RING = ((4.4, 2.2, -0.8, 2, (2.0, 2.6)), (6.6, 3.2, -1.6, 3, (2.6, 3.4)), (11.6, 4.8, -2.6, 4, (3.4, 4.6)))
TAD = 0.92
def one(land, metal, size, k):
    Rx, Ry, y0, n, r = RING[size]; L = comp(land, metal, size, k) + slabs(Rx, Ry, y0, n, 10 * size + k, r)
    for c in L: c.at, c.mid, c.D = c.at * TAD, c.mid * TAD, c.D * TAD
    return drawn(L, land)


LANDS = (("stone", "copper"), ("earth", "copper"), ("moss", "copper"), ("basalt", "copper"), ("rimstone", "tin"))


def points(s, most=3):
    """Where a star may stand on it, from its foot: the lightest places of its metal, a few pixels apart."""
    ys, xs = np.nonzero(s.on & (s.kind == 2)); v = s.value[ys, xs]; o = []
    for i in np.argsort(-v, kind="stable"):
        x, y = int(xs[i]) - s.ox, int(ys[i]) - s.oy
        if all(abs(x - a) + abs(y - b) > 6 for a, b in o): o.append((x, y))
        if len(o) == most: break
    return o


def floor_round(size, k):
    """What the floor does round it: a little darker right at its foot; a split or two that run out from it, each with its light side; a crumb. How much lighter or darker, by the pixel from its foot."""
    Rx, Ry, y0, _, r = RING[size]; rng = np.random.default_rng(9100 + 10 * size + k); M = {}; a, b = (Rx + r[1] * 0.5) * TAD, (Ry + r[1] * 0.6) * TAD
    for y in range(int(y0 - b) - 3, int(y0 + b) + 4):
        for x in range(-int(a) - 3, int(a) + 4):
            d = np.hypot((x + 0.5) / a, (y + 0.5 - y0) / b)
            if d < 1.0: M[(x, y)] = 0.80
            elif d < 1.0 + 1.5 / a: M[(x, y)] = 0.90
    n = (1, 2, 3)[size]
    for i in range(n):
        th = np.pi * (-0.05 + 1.10 * (i + 0.5 + 0.6 * (rng.random() - 0.5)) / n); x, y = a * 1.02 * np.cos(th), y0 + b * 1.02 * np.sin(th); L = int((3, 4, 5)[size] * (0.8 + 0.6 * rng.random())); w = th + 0.5 * (rng.random() - 0.5)
        for j in range(L):
            p_ = (int(np.floor(x)), int(np.floor(y))); M[p_] = 0.70 if j < L - 1 else 0.82; q_ = (p_[0], p_[1] + 1) if abs(np.cos(w)) > 0.75 else (p_[0] + 1, p_[1]); M.setdefault(q_, 1.10); x += np.cos(w); y += 0.9 * np.sin(w); w += 0.5 * (rng.random() - 0.5)
    for i in range((1, 2, 3)[size]):
        th = np.pi * (-0.1 + 1.2 * rng.random()); d = 1.22 + 0.30 * rng.random(); x, y = int(a * d * np.cos(th)), int(y0 + b * d * np.sin(th)); wide = 2 if rng.random() < 0.5 else 1
        for j in range(wide): M[(x + j, y)] = 1.26 if j == 0 else 1.14; M[(x + j, y + 1)] = 0.70
    return M


def made(land, metal, size, k): return one(land, metal, size, k), floor_round(size, k)


def held(metal):
    """A few pieces of an ore as they lie in the bag: the shapes of its lumps, with no rock among them."""
    B = lambda at, r, h, seed, lean, turn: Rock(metal, at, r, h, seed, 4, lean, ry=r * 0.94, top=0.94, turn=turn, form="block")
    if metal == "lode": all_ = [Octa(metal, (-1.8, 0.0, 4.6), 5.4, 10.0, 3, 0.80, (0.06, 0.05)), Octa(metal, (3.9, 1.6, 2.6), 2.9, 5.2, 4, 0.95, (-0.12, 0.06))]
    elif metal == "coal": all_ = [B((-2.6, -1.2, 0), 3.8, 4.6, 3, (0.10, 0.04), 0.55), B((3.4, -0.4, 0), 3.2, 3.4, 5, (-0.12, 0.06), 1.05), B((-0.4, 2.0, 0), 2.3, 2.0, 7, (0.05, 0.08), 0.8)]
    else: all_ = [B((-2.0, -0.6, 0), 4.3, 4.9, 2, (0.12, 0.05), 0.45), B((4.0, 1.0, 0), 2.9, 2.9, 6, (-0.10, 0.05), 0.95)]
    return drawn(all_, "slate")


if __name__ == "__main__":
    land, metal = (sys.argv[2] if len(sys.argv) > 2 else "stone,copper").split(","); a = [(one(land, metal, size, k), land) for size in (0, 1) for k in range(COUNT[size])]; b = [(one(land, metal, 2, k), land) for k in range(COUNT[2])]
    print(lay([a[:5], a[5:], b], sys.argv[1], S=8))
