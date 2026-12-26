"""
The stones of the court before the tavern, laid anew (the owner, 25 December 2026: "Try better/different cobble stone tiles at entrance!"). Three ways to lay them, to choose from: stones of the river, as they came; small setts in fans; great worn flags with small stones between. Each stone is a stone of its own: a flat worn top, the light on its upper left edge, its lower right in the shade, and earth and moss in the joints. Round the old maple they lie in rings, and towards the grass they thin out, stone by stone.
"""
import numpy as np
from kit import h
from tavern import HX, HY, TREE, field, specks

F = np.float32; TAU = 2 * np.pi
R = lambda *c: np.array([[int(k[i:i + 2], 16) for i in (0, 2, 4)] for k in c], F)
# the four rocks they are of, from the joint's shade to the light on an edge
SLATE, WARM, SAND, PLUM = R("3a3b49", "4d5162", "676d7f", "838a9a", "a2a8b3", "c3c7cc", "e4e6e4"), R("40383c", "5a4e51", "776b69", "958983", "b2a79a", "cfc3b0", "ebe0ca"), R("473936", "654f48", "866d5d", "a68d75", "c4ab8e", "dec9a8", "f4e5c8"), R("3d3544", "574b5b", "726676", "8f8292", "ac9fac", "c9bec7", "e7dee2")
ROCKS = [SLATE, WARM, SAND, PLUM]; JOINT = R("393139", "463c42", "564a4a"); MOSS = R("45502f", "5b6a35", "76853f", "96a04a")
Y0, Y1, X0, X1 = (HY + 16) * 16, (HY + 28) * 16, (HX + 15) * 16, (HX + 33) * 16
yy, xx = np.mgrid[Y0:Y1, X0:X1]; PX, PY = xx + 0.5, yy + 0.5; MX, MY = TREE[0] * 16, TREE[1] * 16 - 6


def smin(a, b, k): e = np.clip(0.5 + 0.5 * (b - a) / k, 0, 1); return b * (1 - e) + a * e - k * e * (1 - e)


class Laid:
    """Stones by number: whose each pixel is, how far it is from that stone's edge, and what each stone is like."""
    def __init__(self): self.own = np.full(xx.shape, -1, int); self.deep = np.full(xx.shape, -9.0, F); self.at, self.rock, self.tone = [], [], []
    def put(self, m, own, deep, at, rock, tone):
        """Lays a set of stones where `m` says; numbers go on from those there are."""
        k = len(self.at); self.own[m] = own[m] + k; self.deep[m] = deep[m]; self.at += list(at); self.rock += list(rock); self.tone += list(tone)


def packed(sizes, seed, joint=0.62, round_=1.16, square=2.0, rounds=6, taken=None):
    """Stones of many sizes packed close: the great ones first, smaller ones where there is room, then all of them pushed about until they lie well."""
    r = np.random.default_rng(seed); pts = []; rad = []
    for size, tries in sizes:
        for _ in range(tries):
            x, y, q = r.uniform(X0 - 6, X1 + 6), r.uniform(Y0 - 6, Y1 + 6), size * r.uniform(0.90, 1.12)
            if taken is not None and taken(x, y, q): continue
            if pts:
                p = np.array(pts); d = np.hypot(p[:, 0] - x, p[:, 1] - y)
                if (d < (np.array(rad) + q) * 0.93).any(): continue
            pts.append((x, y)); rad.append(q)
    p, rad = np.array(pts, F), np.array(rad, F); n = len(p); turn = r.uniform(0, np.pi, n); long = r.uniform(1.0, 1.22, n)
    for k in range(rounds):
        own, _ = cells(p, rad); ids = own.ravel(); w = np.bincount(ids, minlength=n).astype(F); sx, sy = np.bincount(ids, PX.ravel(), n), np.bincount(ids, PY.ravel(), n); ok = w > 0
        inner = ok & (p[:, 0] > X0 + 4) & (p[:, 0] < X1 - 4) & (p[:, 1] > Y0 + 4) & (p[:, 1] < Y1 - 4); p[inner, 0] += 0.7 * (sx[inner] / w[inner] - p[inner, 0]); p[inner, 1] += 0.7 * (sy[inner] / w[inner] - p[inner, 1])
    own, edge = cells(p, rad); c, s = np.cos(turn[own]), np.sin(turn[own]); u, v = PX - p[own, 0], PY - p[own, 1]; a, b = (u * c + v * s) / long[own], (-u * s + v * c) * long[own]; e = 2.0 + square; far = (np.abs(a) ** e + np.abs(b) ** e) ** (1 / e)
    deep = smin(edge, rad[own] * round_ - far, 1.6) - joint; return own, deep, p, rad


def cells(p, rad):
    """Whose each place is, by the circles' power; and how far to the line between it and the next."""
    H, W = xx.shape; own = np.zeros((H, W), int); edge = np.zeros((H, W), F)
    for j in range(0, H, 16):
        for i in range(0, W, 16):
            q = (slice(j, j + 16), slice(i, i + 16)); cx, cy = PX[q].mean(), PY[q].mean(); near = np.argsort((p[:, 0] - cx) ** 2 + (p[:, 1] - cy) ** 2 - rad ** 2)[:26]; a, r2 = p[near], rad[near] ** 2
            d = (PX[q][..., None] - a[:, 0]) ** 2 + (PY[q][..., None] - a[:, 1]) ** 2 - r2; k = d.argmin(-1); own[q] = near[k]; di = np.take_along_axis(d, k[..., None], -1); gap = np.hypot(a[k][..., None, 0] - a[:, 0], a[k][..., None, 1] - a[:, 1]); b = (d - di) / (2 * np.maximum(gap, 1e-3)); b[gap < 1e-3] = 99; edge[q] = b.min(-1)
    return own, edge


def many(n, seed, mix=(0.30, 0.34, 0.14, 0.22), spread=0.9):
    """Which rock each is of, and how light."""
    r = np.random.default_rng(seed); return r.choice(4, n, p=mix), r.uniform(-spread, spread, n) * 0.55


def rings(L, seed, rows, long=7.4, joint=0.62):
    """Round the old maple the stones lie in rings, each a little keystone."""
    dx, dy = PX - MX, (PY - MY) / 0.76; rho, an = np.hypot(dx, dy), np.arctan2(dy, dx); a = rows[0][0]
    for k, (r0, r1) in enumerate(rows):
        n = max(6, int(round(TAU * (r0 + r1) / 2 / long))); f = an / TAU * n + 0.5 * (k % 2) + 0.10 * np.sin(3 * an + seed); i = np.floor(f).astype(int); u = f - i; i = i % n; side = np.minimum(u, 1 - u) * TAU * rho / n; deep = smin(side, np.minimum(rho - r0, r1 - rho) * 0.90, 1.4) - joint; m = (rho >= r0) & (rho < r1); mid = (np.arange(n) + 0.5 - 0.5 * (k % 2)) / n * TAU; at = np.stack([MX + (r0 + r1) / 2 * np.cos(mid), MY + 0.76 * (r0 + r1) / 2 * np.sin(mid)], 1); rock, tone = many(n, seed + k, (0.22, 0.44, 0.16, 0.18), 0.8); L.put(m, i, deep, at, rock, tone)


def river(seed=11):
    """Stones as the river gave them, great and small."""
    L = Laid(); own, deep, p, rad = packed([(7.0, 200), (5.6, 2400), (4.3, 9000), (3.2, 9000)], seed, joint=0.55, round_=1.30, rounds=10); L.put(np.ones(xx.shape, bool), own, deep, p, *many(len(p), seed)); rings(L, 5, [(26, 34.5)], 8.4); L.moss = 0.44; return L


def fans(seed=21, wide=70.0, r=46.0, s=8.0):
    """Small setts in fans, as in an old town: every row an arch, each arch leaning on the next."""
    L = Laid(); k = np.floor((PX - MX + wide / 2) / wide); u = PX - MX - k * wide; rise = r - np.sqrt(np.maximum(r * r - u * u, 1.0)); f = (PY - MY - rise + (k % 2) * s / 2) / s; row = np.floor(f); v = (f - row) * s; arc = r * np.arcsin(np.clip(u / r, -1, 1)); half = r * np.arcsin(wide / 2 / r); n = np.where(row % 2 == 0, 10, 9); w = 2 * half / n; g = (arc + half) / w; i = np.clip(np.floor(g), 0, n - 1); a = (g - i) * w; edge = np.minimum(np.minimum(a, w - a), np.minimum(v, s - v) * 0.95); deep = smin(edge, 5.3 - np.hypot(a - w / 2, v - s / 2) * 0.93, 1.0) - 0.56
    key = ((k + 40) * 1000 + (row + 200)) * 20 + i; _, own = np.unique(key, return_inverse=True); own = own.reshape(xx.shape); n_ = own.max() + 1; c = np.bincount(own.ravel(), minlength=n_); at = np.stack([np.bincount(own.ravel(), PX.ravel(), n_) / c, np.bincount(own.ravel(), PY.ravel(), n_) / c], 1); L.put(np.ones(xx.shape, bool), own, deep, at, *many(n_, seed, (0.26, 0.42, 0.14, 0.18))); rings(L, 7, [(26, 34.0), (34.0, 42.0)], 8.0); L.moss = 0.30; return L


def flags(seed=31):
    """Great flags worn smooth, and small stones set where they do not meet."""
    L = Laid(); own, deep, p, rad = packed([(11.5, 500), (8.8, 1600), (6.4, 5000), (4.2, 9000)], seed, joint=0.62, round_=1.62, square=1.4, rounds=7); L.put(np.ones(xx.shape, bool), own, deep, p, *many(len(p), seed, (0.24, 0.40, 0.16, 0.20), 0.8)); rings(L, 9, [(26, 36.0)], 11.5); L.moss = 0.42; return L


def lay(g, L, seed=3):
    """Lays them on the ground."""
    moss = L.moss
    at = np.array(L.at, F); rock, tone = np.array(L.rock), np.array(L.tone); n = len(at); r = np.random.default_rng(seed); q = g[Y0:Y1, X0:X1]
    d = np.hypot((at[:, 0] - (HX + 23.5) * 16) / 146.0, (at[:, 1] - Y0 - 20) / 150.0) + 0.26 * (r.uniform(0, 1, n) - 0.5) + 0.20 * (field(at[:, 0], at[:, 1], 26, 5) - 0.5); stay = d < 1.0; bed = np.hypot(PX - MX, (PY - MY) / 0.76) < 25.5
    big = np.sqrt(np.bincount(L.own.ravel(), minlength=n) / np.pi)
    on = (L.deep > 0) & stay[L.own] & ~bed; e = np.where(on, L.deep, 0); full = np.pad(np.where(L.deep > -0.4, L.deep, -0.4), 1, mode="edge"); gx, gy = (full[1:-1, 2:] - full[1:-1, :-2]) / 2, (full[2:, 1:-1] - full[:-2, 1:-1]) / 2; k = np.maximum(np.hypot(gx, gy), 0.35); gx, gy = gx / k, gy / k
    slope = np.clip(1 - e / 2.6, 0, 1); sun = gx * 0.62 + gy * 0.78; worn = field(PX + 31.0 * (L.own % 97), PY + 17.0 * (L.own % 89), 5.0, 8) - 0.5; away = ((PX - at[L.own, 0]) * 0.62 + (PY - at[L.own, 1]) * 0.78) / np.maximum(big[L.own], 2.0); t = 3.45 + 0.8 * tone[L.own] + 1.9 * slope * sun - 0.55 * away + 0.75 * worn; lv = np.clip(np.round(t), 1, 6).astype(int); col = np.stack(ROCKS)[rock[L.own], lv]
    pad = np.pad(on, 1); near = sum(np.roll(np.roll(pad, a, 0), b, 1)[1:-1, 1:-1].astype(int) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (-1, -1), (1, -1), (-1, 1))); joint = ~on & ~bed & ((near >= 3) | (stay[L.own] & (d[L.own] < 0.80))); under = pad[:-2, 1:-1]; low = np.where(under, 0, np.where(specks(xx, yy, 8) > 0.72, 2, 1)); wet = field(xx, yy, 21, 12) + 0.35 * np.clip(d[L.own] - 0.55, 0, 0.5) + 0.22 * (specks(xx, yy, 14) - 0.5); green = joint & (wet > 1.02 - moss)
    q[(~on) & ~joint & under & ~bed] *= 0.70; q[joint] = JOINT[low[joint]]; m = np.clip(np.round(1.3 - 1.0 * under + 1.6 * (field(xx, yy, 5, 15) - 0.5) + 0.8 * (specks(xx, yy, 16) - 0.5)), 0, 3).astype(int); q[green] = MOSS[m[green]]
    grown = on & (e < 1.2) & (wet > 1.16 - moss) & (gy > -0.2); q[on] = np.minimum(col * np.array([1.05, 0.99, 0.94]), 255)[on]; q[grown] = MOSS[np.clip(m[grown] + 1, 0, 3)]; g[Y0:Y1, X0:X1] = q


KINDS = {"river": river, "fans": fans, "flags": flags}
