#!/usr/bin/env python3
"""
Ore that has come up through the floor of a cave, as rocks (the owner, 29 December 2026: "Ore nubbins on the ground are good but can be better! See other rocks on the ground and boulders at the beach! Catch a nice 3d look and exciting to find them!"). Before these they were rounds of
metal among splinters (orelumps.py, lumps.py), and read as eggs in a nest.

Every piece is a boulder as the beach has them and as the owner drew his own (garden.stone, look_rock.py): a broad top that lies in the light, a pale ridge where it turns over, a dark front, cut by planes, no two alike. So is the metal: copper in boulders of its own, tin in blocks grown
through each other. Rock and metal are carved as one thing (solid.py): where metal comes out of rock there is a dark seam; what is set in the front of a rock is rounded below too, so that rock is seen under it. Round its foot pieces of the floor itself have been broken loose and pushed up.

In every land the rock is the land's: moss on its tops, a stand of columns in basalt.

    python3 -W ignore tools/mockups/orerocks.py out.png [land,metal]
"""

import os
import sys

_A = sys.argv[1:]; sys.argv = [sys.argv[0], "none"]; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from PIL import Image  # noqa: E402
from ores import F, field  # noqa: E402
from solid import seen  # noqa: E402


def R(*h): return np.array([[int(q[i:i + 2], 16) for i in (1, 3, 5)] for q in h], F)

# a rock of each land as a boulder of it: dark sides, a front, a top that lies in the light; and the light on its ridge
ROCK = dict(
    stone=(R("#2f2a3c", "#3b354b", "#4a425e", "#5e5574", "#7a7191", "#968eae", "#b4acc9", "#d4cde3"), R("#8a7f9f", "#a79dbb", "#c4bbd4", "#ded7ea", "#f4f0fa")),
    earth=(R("#37262c", "#4b3437", "#634540", "#7f594e", "#9d7462", "#bb957c", "#d6b79b", "#eed9bf"), R("#a87c66", "#c69a7e", "#deb898", "#f1d5b6", "#fdefda")),
    moss=(R("#282e24", "#333a2d", "#414a38", "#566148", "#6f7b5b", "#8d9874", "#b0b995", "#d3d9b8"), R("#87926c", "#a4ae86", "#c0c9a1", "#dbe1bf", "#f1f4dc")),
    basalt=(R("#262833", "#2f313d", "#393c4a", "#4b4f5e", "#646977", "#838894", "#a7acb6", "#cdd1d8"), R("#7c818e", "#9a9fab", "#b9bec7", "#d6dade", "#f0f2f4")),
    rimstone=(R("#143130", "#1e4340", "#2b5953", "#3c7269", "#558f82", "#78ae9d", "#a4cfba", "#d2eedb"), R("#6fa796", "#90c2ae", "#b2dac5", "#d3eedc", "#f0fbf1")))
METAL = dict(
    copper=(R("#552014", "#702a19", "#983b20", "#c4582b", "#e47c3e", "#f6a35d", "#fcc98b", "#ffeac4"), R("#ee9450", "#f9b473", "#fdd29b", "#ffe9c6", "#ffffff")),
    tin=(R("#1f264a", "#2c3a6a", "#425a94", "#5f80b6", "#84a9d9", "#acceef", "#daeefc", "#ffffff"), R("#9fc6ec", "#c2e1f8", "#dff2fe", "#f7fdff", "#ffffff")))
GREEN = R("#134239", "#165447", "#22755f", "#3a9a78", "#66be94", "#a2dfb8")
MOSS = R("#22381a", "#2f4d20", "#416628", "#588231", "#76a03e", "#9bbf55", "#c3dc7e")


class Piece:
    """A boulder as garden.stone is: a broad top, sides, and where they turn over. `at` its foot's middle (across, down to its south edge, up), `lean` tips it over to a side (across, down)."""
    def __init__(p, what, at, seed, r, high, lean=(0.0, 0.0), k=16.0, flat=1.0, ry=None, under=False):
        rng = np.random.default_rng(900 + seed); p.what, p.seed, p.r, p.high, p.under = what, seed, r, high, under; p.ry = ry or r * (0.70 + 0.12 * rng.random()); P = []; tilt = 0.16 * (rng.random() - 0.5)
        P.append((np.array([tilt - 0.12, 0.16 + 0.12 * rng.random(), 1.0]), (0.70 + 0.08 * rng.random()) * flat)); n = 6 + int(rng.random() * 2); a0 = rng.random() * 6.28
        for j in range(n):
            a = a0 + 6.2832 * (j + 0.34 * (rng.random() - 0.5)) / n; P.append((np.array([np.cos(a), np.sin(a), 0.10 + 0.16 * rng.random()]), 0.90 + 0.10 * rng.random()))
            b = a + 0.5 * (rng.random() - 0.5); P.append((np.array([0.86 * np.cos(b), 0.86 * np.sin(b), 0.50 + 0.22 * rng.random()]), 0.90 + 0.08 * rng.random()))
        if under:                                                                                             # what is set in a rock is rounded below too
            for j in range(5): a = a0 + 0.6 + 1.2566 * j; P.append((np.array([0.80 * np.cos(a), 0.80 * np.sin(a), -0.62]), 0.52 + 0.08 * rng.random()))
            P.append((np.array([0.0, 0.0, -1.0]), 0.10))
        p.N = np.array([q / np.linalg.norm(q) for q, _ in P]).astype(F); p.D = np.array([d for _, d in P]).astype(F); p.at = np.array(at, F); p.k = k
        lx, ly = lean; M = np.array([[1, 0, -lx], [0, 1, -ly], [lx, ly, 1]], float); q, _ = np.linalg.qr(M.T); q *= np.sign(np.diag(q)); p.M = q.T.astype(F)
    def local(p, x, y, z): q = np.stack([x - p.at[0], y - p.at[1] + p.ry, z - p.at[2]]); return p.M @ q
    def planes(p, x, y, z): q = p.local(x, y, z); return p.N @ np.stack([q[0] / p.r, q[1] / p.ry, q[2] / p.high]) - p.D[:, None]
    def f(p, x, y, z): d = p.planes(x, y, z); return np.log(np.exp(np.clip(p.k * d, -40, 40)).sum(0)) / p.k * min(p.r, p.ry, p.high) * 0.80
    def tone(p, x, y, z, low=0.9):
        """How much lighter or darker, and whether it is on the ridge."""
        d = p.planes(x, y, z); o = np.sort(d, 0)[::-1]; first = d.argmax(0); second = np.argsort(d, 0)[-2]; m = min(p.r, p.high); edge = (o[0] - o[1]) < 0.55 / m; seed = p.seed
        t = 0.55 * (field(x + 60 + 7 * seed, (y - z) + 60, 3.4, 50 + seed % 20) - 0.5) - low * np.clip(1 - z / 2.2, 0, 1); other = np.where(first == 0, second, first); n_ = p.N @ p.M
        rid = ((o[0] - o[1]) < 0.80 / m) & ((first == 0) | (second == 0)) & (n_[other][:, 1] > 0.05 - 0.35 * (n_[other][:, 0] < 0)); t = np.where(rid, 0.1 if p.r < 4 else 0.42, t); t = np.where((first == 0) & ~rid, t + 0.35, t); t = np.where(edge & ~rid & (p.r > 7), t + 0.30, t)
        return t, rid


class Cube(Piece):
    """A block as tin grows: a flat top, four sides, its upper edges broken a little."""
    def __init__(p, what, at, seed, r, high, lean=(0.0, 0.0), k=22.0, yaw=None, under=False):
        rng = np.random.default_rng(700 + seed); p.what, p.seed, p.r, p.high, p.ry, p.k, p.at = what, seed, r, high, r, k, np.array(at, F); a = rng.random() * 1.57 if yaw is None else yaw; P = [((0.0, 0.0, 1.0), 1.0)]
        for j in range(4):
            c, s_ = np.cos(a + j * np.pi / 2), np.sin(a + j * np.pi / 2); P.append(((c, s_, 0.0), 0.84 + 0.10 * rng.random())); P.append(((0.72 * c, 0.72 * s_, 0.70), 1.18 + 0.08 * rng.random()))
        if under: P.append(((0.0, 0.0, -1.0), 0.12)); P += [((0.7 * np.cos(a + j * np.pi / 2), 0.7 * np.sin(a + j * np.pi / 2), -0.7), 0.62) for j in range(4)]
        p.N = np.array([np.array(q) / np.linalg.norm(q) for q, _ in P]).astype(F); p.D = np.array([d / np.linalg.norm(q) for q, d in P]).astype(F)
        lx, ly = lean; M = np.array([[1, 0, -lx], [0, 1, -ly], [lx, ly, 1]], float); q, _ = np.linalg.qr(M.T); q *= np.sign(np.diag(q)); p.M = q.T.astype(F)
    def tone(p, x, y, z, low=0.9):
        """As metal has it: a streak of light across its top, and its sides lighter toward the foot, where the floor shines back."""
        t, rid = super().tone(x, y, z, low); q = p.local(x, y, z); top = p.planes(x, y, z).argmax(0) == 0; a = (q[0] + 0.7 * q[1]) / p.r
        return np.where(rid, t, np.where(top, t - 0.35 + 1.15 * (np.abs(a - 0.10) < 0.17) + 0.6 * (np.abs(a + 0.42) < 0.07), t + (0.7 - 1.5 * np.clip(q[2] / p.high, 0, 1)) * (p.r > 2.4))), rid


class Column(Piece):
    """A column of basalt broken off: six sides and a flat top."""
    def __init__(p, what, at, seed, r, high, lean=(0.0, 0.0), k=22.0):
        rng = np.random.default_rng(600 + seed); p.what, p.seed, p.r, p.high, p.ry, p.k, p.at = what, seed, r, high, r * 0.86, k, np.array(at, F); a = 0.52 + 0.3 * (rng.random() - 0.5); P = [((0.10 * (rng.random() - 0.5), 0.10, 1.0), 1.0)]
        for j in range(6):
            c, s_ = np.cos(a + j * np.pi / 3), np.sin(a + j * np.pi / 3); P.append(((c, s_, 0.0), 0.88 + 0.08 * rng.random())); P.append(((0.80 * c, 0.80 * s_, 0.60), 1.24 + 0.05 * rng.random()))
        p.N = np.array([np.array(q) / np.linalg.norm(q) for q, _ in P]).astype(F); p.D = np.array([d / np.linalg.norm(q) for q, d in P]).astype(F)
        lx, ly = lean; M = np.array([[1, 0, -lx], [0, 1, -ly], [lx, ly, 1]], float); q, _ = np.linalg.qr(M.T); q *= np.sign(np.diag(q)); p.M = q.T.astype(F)


def slab_ramp(c):
    b = np.array(c, F); k = np.array([0.34, 0.48, 0.64, 0.80, 0.95, 1.10, 1.26, 1.42], F)[:, None]; cool = np.array([0.94, 0.95, 1.06], F); return np.clip(b * k * np.where(k < 0.9, cool, 1.0), 0, 255).astype(F)


SLAB = {k: slab_ramp(c) for k, c in dict(stone=(108, 105, 134), earth=(166, 106, 88), moss=(92, 96, 66), basalt=(121, 124, 133), rimstone=(77, 107, 110)).items()}


def _edge(r): return np.concatenate([r[:1], r[:1], r], 0)


def carved(pieces, land, metal, gap=0.55, moss=0.0, base=1.35, sun=3.6, fill=1.55, close=0.8, shade=0.45, green=0.0, seed=0, extra=None, ground=None):
    """The picture of some pieces as one thing: rock of the land, metal in it. Where metal comes out of rock there is a dark seam."""
    rocks = [p for p in pieces if p.what == "rock"]; metals = [p for p in pieces if p.what == "metal"]; slabs = [p for p in pieces if p.what == "slab"]
    def least(L, x, y, z):
        D, K = np.full(x.shape, 99.0, F), np.zeros(x.shape, int)
        for k, p in enumerate(L): d = p.f(x, y, z); m = d < D; D[m] = d[m]; K[m] = k
        return D, K
    def rock(x, y, z, m=None): d = least(rocks + slabs, x, y, z)[0]; return np.maximum(d, gap - (least(metals, x, y, z)[0] if m is None else m))
    def f(x, y, z): m = least(metals, x, y, z)[0]; return np.maximum(np.minimum(m, rock(x, y, z, m)), -z)
    B = [ROCK[land][0], _edge(ROCK[land][1])[1:], METAL[metal][0], _edge(METAL[metal][1])[1:], GREEN, MOSS, SLAB[land]]
    def dress(x, y, z, nn):
        m, km = least(metals, x, y, z); r_, kr = least(rocks + slabs, x, y, z); on = m <= np.maximum(r_, gap - m) + 1e-3; t = np.zeros(x.shape, F); kd = np.zeros(x.shape, int)
        for k, p in enumerate(rocks + slabs):
            w = ~on & (kr == k)
            if w.any(): a, b = p.tone(x[w], y[w], z[w]); t[w] = a if p.what == "rock" else np.where(b, 0.9, 0.35 * (p.seed % 3 - 1) + 0.1) + 0.5 * (nn[w][:, 2] > 0.6); kd[w] = np.where(b, 1, 0) if p.what == "rock" else 6
        for k, p in enumerate(metals):
            w = on & (km == k)
            if w.any(): a, b = p.tone(x[w], y[w], z[w] + 3.0); t[w] = a + 0.15; kd[w] = np.where(b, 3, 2)
        seam = ~on & (m < gap + 0.45); t = np.where(seam, -2.0, t); kd = np.where(seam, 0, kd)
        if green: q = on & (r_ < 0.9) & (nn[:, 2] < 0.55) & (field(x + 50, (y - z) + 40, 2.6, 95 + seed) > 1 - green); t = np.where(q, -0.4, t); kd = np.where(q, 4, kd)
        if moss: q = nn[:, 2] + 1.0 * (field(x + 30 + 5 * seed, (y - z) + 70, 3.4, 90 + seed % 20) - 0.5); w = ~on & (q > 1.25 - moss); kd = np.where(w, 5, kd); t = np.where(w, -0.4 + 1.5 * (field(x + 10 + 3 * seed, (y - z) * 1.2 + 30, 1.9, 20 + seed % 20) - 0.5), t)
        return t, kd
    w = int(max(abs(p.at[0]) + p.r * 1.25 for p in pieces) * 2) + 8; back = int(max(2 * p.ry - p.at[1] for p in pieces)) + 6; front = int(max(p.at[1] for p in pieces)) + 4; high = int(max(p.at[2] + p.high * 1.25 for p in pieces)) + 3
    return seen(f, w + w % 2, back, max(front, 3), high, B, dress, fine=4, base=base, sun=sun, fill=fill, close=close, shade=shade, stride=0.6, steps=120)


FLOOR = dict(stone=(108, 107, 139), earth=(184, 116, 95), moss=(92, 96, 66), basalt=(121, 124, 133), rimstone=(77, 107, 110))


def lay(rows, out, S=7, gap=10, extra=None):
    """Things on their floors in rows, with the shade they throw."""
    P = [[(s, land, *np.nonzero(s.on)) for (s, land) in row] for row in rows]; Hs = [max(int(ys.max() - ys.min()) for _, _, ys, _ in r) + gap + 6 for r in P]; Wd = max(sum(int(xs.max() - xs.min()) + 1 + gap for _, _, _, xs in r) for r in P) + gap; o = np.zeros((sum(Hs), Wd, 3), F); y0 = 0
    for r, h_ in zip(P, Hs):
        x = gap; o[y0:y0 + h_] = FLOOR[r[0][1]]; base = y0 + h_ - 7
        for (s, land, ys, xs) in r:
            fx, fy = x - int(xs.min()), base - int(ys.max())
            c = s.cast; m = np.zeros(o.shape[:2], bool)
            if c is not None:
                cy, cx = np.nonzero(c); cy, cx = cy + fy + (s.oy - getattr(s, 'castoy', s.oy)), cx + fx
            foot = s.on & (np.arange(s.on.shape[0])[:, None] > ys.max() - 9)
            for q in range(1, 6): a, b = np.nonzero(foot); a, b = a + fy + (q + 1) // 2, b + fx + q; ok = (a < o.shape[0]) & (b < o.shape[1]) & (a >= 0); m[a[ok], b[ok]] = True
            o[m] *= 0.62
            a, b = ys + fy, xs + fx; o[a, b] = s.rgb[ys, xs]; x += int(xs.max() - xs.min()) + 1 + gap
        y0 += h_
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((o.shape[1] * S, o.shape[0] * S), 0).save(out); return o.shape


P = Piece
def M(x, y, z, sd, r, h, lean=(0, 0), k=16.0, under=False): return P("metal", (x, y, z), sd, r, h, lean, k, under=under)
def I(x, y, z, sd, r, h, lean=(0, 0)): return P("metal", (x, y, z), sd, r, h, lean, 16.0, under=True)
def S(x, y, z, sd, r, h, lean=(0, 0), k=16.0): return P("rock", (x, y, z), sd, r, h, lean, k)
small = [
    [M(0.2, -0.8, 0, 22, 4.4, 6.4), S(-3.2, -2.6, 0, 40, 3.6, 5.4, (-0.2, 0)), S(3.4, 0.4, 0, 7, 2.3, 2.6)],
    [S(0, -0.8, 0, 40, 5.6, 6.6), I(1.6, 0.6, 1.0, 31, 2.9, 4.0), I(-2.4, 0.4, 0.4, 13, 1.9, 2.6), I(-0.8, -3.0, 5.0, 22, 1.8, 2.4)],
    [M(-1.4, -0.2, 0, 31, 3.6, 5.2), M(2.6, 0.2, 0, 40, 2.6, 3.4), S(1.4, -3.6, 0, 16, 4.2, 7.0)],
    [M(0.4, -1.4, 0, 16, 3.4, 7.6, (0.12, 0)), S(-3.4, 0.0, 0, 7, 2.9, 3.6, (-0.25, 0)), S(3.6, -0.4, 0, 40, 2.8, 4.2, (0.25, 0)), M(-0.6, 1.0, 0, 13, 1.6, 2.0)],
]
tile = [
    [M(0, -1.6, 0, 22, 6.6, 10.0), S(-5.8, -0.2, 0, 40, 4.0, 4.6, (-0.2, 0.1)), S(5.6, 0.6, 0, 14, 3.6, 4.0, (0.2, 0.1)), S(3.6, -7.0, 0, 16, 5.0, 10.0, (0.18, -0.1))],
    [S(0, -0.8, 0, 22, 8.8, 11.2), I(-4.4, 0.9, 1.0, 40, 3.2, 4.6), I(0.4, 0.8, 3.6, 31, 3.7, 5.2), I(4.8, -1.6, 6.8, 22, 2.9, 4.2), I(4.4, 0.9, 0.6, 13, 1.9, 2.6), S(-7.4, 0.8, 0, 7, 2.6, 2.8)],
    [M(0, -2.2, 0, 31, 5.4, 12.0), S(-5.6, -0.6, 0, 25, 5.2, 7.6, (-0.34, 0.0)), S(5.6, -1.0, 0, 7, 5.0, 8.4, (0.34, 0.0)), M(0.8, 0.8, 0, 13, 2.6, 3.4)],
    [M(-2.8, -1.4, 0, 40, 5.2, 8.0), M(3.2, -3.2, 0, 31, 4.6, 11.0), M(4.6, 0.6, 0, 22, 3.0, 4.4), S(-6.0, -4.6, 0, 16, 4.0, 7.0, (-0.2, 0)), S(0.6, 1.0, 0, 7, 2.6, 3.0)],
    [S(0, -0.6, 0, 40, 8.4, 7.4), M(-0.6, -2.6, 2.6, 22, 5.6, 8.0), I(4.6, 0.6, 1.0, 31, 2.4, 3.4), I(-5.0, 0.6, 1.4, 13, 2.0, 2.8)],
    [S(-4.2, -1.4, 0, 16, 5.0, 8.6, (-0.12, 0)), M(1.8, -0.6, 0, 40, 5.4, 7.0), I(-3.6, 0.8, 1.8, 22, 2.6, 3.8), S(6.6, 0.4, 0, 14, 2.8, 3.2, (0.2, 0)), M(5.0, -4.0, 0, 31, 3.4, 8.4, (0.15, 0))],
]
great = [
    [S(-2.6, -1.6, 0, 22, 12.8, 18.0), I(-9.6, 0.9, 1.6, 40, 4.4, 6.2), I(-3.4, 1.0, 5.6, 31, 5.6, 7.6), I(3.4, -0.6, 10.8, 22, 4.8, 6.6), I(5.4, 0.9, 1.8, 13, 3.2, 4.6), S(11.6, 0.2, 0, 7, 5.8, 7.4), I(10.2, 1.4, 1.4, 16, 2.4, 3.4), S(-14.0, 0.6, 0, 14, 3.4, 3.8, (-0.2, 0))],
    [M(0.4, -3.4, 0, 31, 8.4, 20.0), S(-9.4, -1.6, 0, 25, 8.2, 13.0, (-0.32, 0.0)), S(9.6, -2.0, 0, 7, 7.8, 14.6, (0.30, 0.0)), M(-2.6, 0.8, 0, 40, 4.2, 6.2), M(4.4, 1.0, 0, 22, 3.6, 4.6)],
    [M(-3.6, -2.2, 0, 22, 10.2, 16.0), M(8.0, -1.4, 0, 40, 6.6, 9.6), S(-12.6, 0.0, 0, 31, 5.4, 6.0, (-0.2, 0.1)), S(3.0, 1.6, 0, 7, 4.4, 5.0), S(6.4, -10.4, 0, 16, 7.6, 15.0, (0.16, -0.1))],
    [S(1.6, -1.4, 0, 40, 13.0, 12.6), M(1.0, -5.0, 5.4, 22, 8.4, 13.0), I(-7.8, 0.8, 1.4, 31, 4.6, 6.4), I(9.4, 0.6, 2.4, 13, 4.0, 5.6), S(-13.0, -0.6, 0, 16, 4.6, 8.0, (-0.25, 0)), I(2.0, 1.4, 1.0, 40, 2.8, 3.8)],
]


def slabs(R_, ry, y0, n, seed, r=(2.2, 3.4), lean=0.34):
    """Pieces of the floor broken loose and pushed up round its foot."""
    rng = np.random.default_rng(500 + seed); o = []
    for k in range(n):
        a = np.pi * (-0.08 + 1.16 * (k + 0.5 + 0.35 * (rng.random() - 0.5)) / n); o.append(P("slab", (R_ * np.cos(a), y0 + ry * np.sin(a), -0.5), int(rng.integers(3, 90)), r[0] + (r[1] - r[0]) * rng.random(), 2.3 + 0.8 * rng.random(), (lean * np.cos(a), lean * np.sin(a) * 0.8), 18.0))
    return o


ROUND = ((5.6, 3.4, -1.2, 4, (2.0, 2.8)), (8.8, 5.2, -2.4, 5, (2.8, 4.0)), (15.4, 7.6, -3.6, 7, (3.8, 5.6)))


def of_land(q, land, metal, seed):
    """The same things in another land's own shapes: columns in basalt, tin in blocks grown through each other."""
    o = []
    for i, p in enumerate(q):
        lean = (float(p.M[2][0] / p.M[2][2]), float(p.M[2][1] / p.M[2][2])); at = p.at
        if p.what == "metal" and metal == "tin":
            rng = np.random.default_rng(40 + p.seed + 7 * seed + i); v = 1 if rng.random() < 0.5 else -1; tip = (lean[0] + 0.30 * (rng.random() - 0.5), lean[1] + 0.26 * (rng.random() - 0.3)); o.append(Cube("metal", (at[0], at[1] - 0.10 * p.r, at[2]), p.seed + seed, p.r * 0.84, p.high * 0.86, tip, yaw=0.35 + 0.9 * rng.random(), under=p.under))
            if p.r > 4.4: o.append(Cube("metal", (at[0] + v * 0.78 * p.r, at[1] + 0.10 * p.r, at[2]), p.seed + seed + 5, p.r * 0.46, p.high * 0.46, (tip[0] + 0.3 * v, tip[1]), yaw=0.2 + 1.0 * rng.random(), under=p.under))
        elif p.what == "rock" and land == "basalt" and p.r > 6:                                                  # (a stand of columns, as its walls are)
            rng = np.random.default_rng(90 + p.seed); c = 4.4; n = 0
            for j in range(-3, 4):
                for u in range(-3, 4):
                    x, y = (u + 0.5 * (j % 2)) * c * 1.76, -p.ry + j * c * 1.40; far = np.hypot(x / p.r, (y + p.ry) / p.ry)
                    if far < 0.86: o.append(Column("rock", (at[0] + x, at[1] + y + c * 0.86, at[2]), int(rng.integers(3, 90)), c, p.high * (1.06 - 0.42 * far + 0.16 * (rng.random() - 0.5)), (lean[0] * 0.5, lean[1] * 0.5)))
        elif p.what == "rock" and land == "basalt": o.append(Column("rock", tuple(at), p.seed, p.r * 0.92, p.high * 1.02, (lean[0] * 0.6, lean[1] * 0.6)))
        else: o.append(p)
    return o


def one(land, metal, size, k):
    q = (small, tile, great)[size][k]; R_, ry, y0, n, r = ROUND[size]; return carved(of_land(q, land, metal, k) + slabs(R_, ry, y0, n, 10 * size + k, r), land, metal, seed=10 * size + k, moss=0.55 if land == "moss" else 0, green=0.30 if metal == "copper" else 0)


LANDS = (("stone", "copper"), ("earth", "copper"), ("moss", "copper"), ("basalt", "copper"), ("rimstone", "tin"))


def points(s, most=3):
    """Where a star may stand on it, from its foot: the lightest places of its metal, a few pixels apart."""
    ys, xs = np.nonzero(s.on & np.isin(s.kind, (2, 3))); v = s.value[ys, xs] + 0.9 * (s.kind[ys, xs] == 3); o = []
    for i in np.argsort(-v, kind="stable"):
        x, y = int(xs[i]) - s.ox, int(ys[i]) - s.oy
        if all(abs(x - a) + abs(y - b) > 6 for a, b in o): o.append((x, y))
        if len(o) == most: break
    return o


def floor_round(size, k):
    """What the floor does round it: darker right at its foot, where it takes the light; a few splits that run out from it, each with its light side; crumbs. How much lighter or darker, by the pixel from its foot."""
    R_, ry, y0, _, r = ROUND[size]; rng = np.random.default_rng(9100 + 10 * size + k); M = {}; a, b = R_ + r[1] * 0.8, ry + r[1] * 0.66
    for y in range(int(y0 - b) - 3, int(y0 + b) + 4):
        for x in range(-int(a) - 3, int(a) + 4):
            d = np.hypot((x + 0.5) / a, (y + 0.5 - y0) / b)
            if d < 1.0: M[(x, y)] = 0.70
            elif d < 1.0 + 1.6 / a: M[(x, y)] = 0.86
    n = (3, 4, 6)[size]
    for i in range(n):
        th = np.pi * (-0.10 + 1.20 * (i + 0.5 + 0.5 * (rng.random() - 0.5)) / n); x, y = a * 1.02 * np.cos(th), y0 + b * 1.02 * np.sin(th); L = int((3, 5, 7)[size] * (0.8 + 0.7 * rng.random())); w = th + 0.5 * (rng.random() - 0.5)
        for j in range(L):
            p_ = (int(np.floor(x)), int(np.floor(y))); M[p_] = 0.60 if j < L - 1 else 0.76; q_ = (p_[0], p_[1] + 1) if abs(np.cos(w)) > 0.75 else (p_[0] + 1, p_[1]); M.setdefault(q_, 1.12); x += np.cos(w); y += 0.9 * np.sin(w); w += 0.5 * (rng.random() - 0.5)
    for i in range((2, 4, 6)[size]):
        th = np.pi * (-0.1 + 1.2 * rng.random()); d = 1.22 + 0.34 * rng.random(); x, y = int(a * d * np.cos(th)), int(y0 + b * d * np.sin(th)); wide = 2 if rng.random() < 0.6 else 1
        for j in range(wide): M[(x + j, y)] = 1.30 if j == 0 else 1.16; M[(x + j, y + 1)] = 0.64
    return M


def made(land, metal, size, k): return one(land, metal, size, k), floor_round(size, k)


SIZES = (small, tile, great)


if __name__ == "__main__":
    if len(_A) > 1:
        land, metal = _A[1].split(","); a = [(one(land, metal, size, k), land) for size in (0, 1) for k in range(len(SIZES[size]))]; b = [(one(land, metal, 2, k), land) for k in range(len(great))]; lay([a[:5], a[5:], b], _A[0], S=6, gap=8)
    else: lay([[(one(land, metal, size, k), land) for size in range(3) for k in range(len(SIZES[size]))] for (land, metal) in LANDS], _A[0], S=3, gap=7)
