#!/usr/bin/env python3
"""
Lumps of ore that stand off the floor (the owner, 28 December 2026: "Think nubbins also blend too much into ground?"; the lumps themselves he loved: orelumps.py). Three ways, all of them broken up through the floor as before:

    clear     the lumps as they are, the stones among them as dark as the land's own walls and light on top, and dark under them where they come out of the floor
    boulder   one rock of the land's, as dark as its walls, with the metal bulging out of its front and its top
    heap      more metal: a heap of rounds, great ones below and one on top, a few dark stones at the foot of it

    python3 -W ignore tools/mockups/lumps.py out.png <way> [rock metal]
"""

import os
import sys

_A = sys.argv[1:]; sys.argv = [sys.argv[0], "none"]; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from PIL import Image  # noqa: E402
import orelumps as U  # noqa: E402
from ores import A, F  # noqa: E402

# The land's rock as its walls have it: darker than the floor before one, lighter where it lies in the light.
WALL = dict(stone=A("#221f31", "#2e2a40", "#3a3550", "#443f5b", "#504b6a", "#5e597a", "#9690b2", "#bdb7d3"), earth=A("#221f2b", "#2f2a38", "#3c3545", "#4a4250", "#574d5c", "#675b69", "#a08f97", "#c9b9ba"),                                         # (on earth the stones that come up are grey ones, from below: brown on brown is lost)
            moss=A("#1a2018", "#262e23", "#30392d", "#3a4436", "#46523f", "#54624a", "#8c9d72", "#b3c394"), basalt=A("#1a1b23", "#25272f", "#2f313b", "#393c47", "#454955", "#525765", "#8d93a1", "#b7bcc6"),
            rimstone=A("#132827", "#1d3837", "#264947", "#2f5855", "#3a6864", "#457772", "#7fb8a7", "#b5dcc7"), slate=A("#101722", "#1b2534", "#263346", "#314154", "#3f5268", "#50667e", "#7d97ac", "#acc1d0"))


def crisp(b):
    """A stone cut by planes, as garden.stone is, its edges sharper: at this size a soft one is an egg."""
    N_, D_, r, ry, high = b
    def f(x, y, z, off=0.0): q = np.stack([x / r, (y + ry) / ry, z / high]); d = np.tensordot(N_, q, 1) - D_[:, None]; m = np.log(np.exp(np.clip(34 * d, -60, 60)).sum(0)) / 34; return m * min(r, ry, high) * 0.80 + off, d
    return f


def skin(stones, x, row, sink, s):
    """The middle of a round of `s` lodged in a rock where the picture shows its skin at (x, row), from the foot of the thing."""
    z = 40.0; B = [(cx, cy, crisp(U.body(sd, r, h))) for (cx, cy, sd, r, h) in stones]
    while z > 0.2:
        y = row + z; d = min(float(f(np.array([x - cx], F), np.array([y - cy], F), np.array([z], F))[0][0]) for (cx, cy, f) in B)
        if d < 0: break
        z -= 0.1
    k = sink * s / np.sqrt(2); return (float(x), float(row + z - k), float(max(z - k, 0.4)), s)


# One rock of the land's with metal in it: its stones (across, down, which, half as wide, how high), the metal in each (degrees round from its front, degrees up, how large), and the ring where the floor is broken.
# (The metal runs across a rock as a vein does, great rounds and small ones after each other: two side by side and one between them are a face.)
ROUND_SMALL = [([(0.2, -0.2, 40, 6.4, 7.4)], [(-2.2, -4.0, 2.6), (1.4, -6.8, 1.9), (3.8, -8.6, 1.2)], (6.2, 4.4, -3.6)), ([(-0.4, -0.2, 14, 6.6, 7.8)], [(2.2, -4.0, 2.6), (-1.4, -6.8, 1.9), (-3.8, -8.8, 1.2)], (6.2, 4.4, -3.6)), ([(0.4, -0.2, 31, 6.4, 7.6)], [(-0.4, -5.6, 2.8), (3.0, -3.4, 1.6), (-3.4, -8.4, 1.3)], (6.2, 4.4, -3.6))]
ROUND_TILE = [([(-0.4, -0.6, 31, 9.0, 11.6), (7.6, 0.6, 40, 3.2, 4.2)], [(-5.4, -4.4, 2.4), (-2.0, -6.8, 3.2), (2.4, -10.2, 2.4), (5.6, -12.6, 1.5)], (9.2, 6.2, -5.4)), ([(0.6, -0.6, 7, 9.2, 12.0), (-7.6, 0.6, 13, 3.1, 4.0)], [(5.6, -4.6, 2.4), (2.0, -7.0, 3.2), (-2.4, -10.6, 2.4), (-5.6, -12.8, 1.5)], (9.2, 6.2, -5.4)),
              ([(-0.6, -0.6, 19, 9.2, 11.8), (7.6, 0.8, 28, 3.0, 4.0)], [(-6.4, -8.8, 1.9), (-3.2, -6.6, 2.8), (1.2, -5.0, 3.0), (5.0, -3.8, 1.7)], (9.2, 6.2, -5.4)), ([(0.0, -0.6, 16, 9.0, 11.8), (-7.4, 0.8, 5, 3.2, 4.4)], [(6.4, -8.8, 1.8), (3.4, -6.6, 2.7), (-0.8, -5.2, 3.1), (0.0, -11.2, 1.7)], (9.2, 6.2, -5.4))]
ROUND_GREAT = [([(-4.0, -1.2, 31, 12.8, 15.2), (9.8, -0.2, 16, 7.8, 9.2), (-14.4, 1.0, 13, 3.4, 5.0)], [(-11.4, -6.0, 2.8), (-6.8, -8.2, 4.2), (-0.8, -11.8, 3.7), (4.2, -15.8, 2.6), (7.0, -18.6, 1.5), (8.2, -4.8, 3.0), (12.2, -7.8, 2.0)], (16.2, 9.2, -7.8)),
               ([(4.2, -1.2, 19, 12.6, 15.8), (-9.6, -0.2, 52, 8.0, 9.2), (14.2, 1.0, 7, 3.4, 4.6)], [(11.6, -6.0, 2.8), (7.0, -8.2, 4.2), (1.0, -11.8, 3.7), (-3.8, -15.8, 2.6), (-6.4, -18.8, 1.5), (-8.0, -4.8, 3.0), (-12.0, -7.8, 2.0)], (16.2, 9.2, -7.8)),
               ([(-3.4, -1.2, 25, 13.0, 15.6), (10.2, 0.0, 46, 7.6, 9.0), (3.6, 1.8, 40, 3.4, 4.4)], [(-12.4, -12.4, 2.2), (-8.6, -9.6, 3.6), (-2.8, -7.4, 4.1), (2.8, -5.2, 2.4), (-1.6, -16.6, 2.2), (8.6, -7.6, 2.7), (12.4, -4.8, 2.0)], (16.2, 9.2, -7.8))]

# More metal: rounds in a heap (across, down, up, how large), stones at its foot.
HEAP_SMALL = [([(-1.6, -2.6, 1.8, 2.9), (2.2, -3.0, 1.6, 2.6), (0.4, -3.6, 4.4, 2.3)], [(4.4, -0.2, 40, 2.2, 3.0)], (5.0, 3.6, -2.8)), ([(1.4, -2.4, 1.9, 3.0), (-2.4, -3.2, 1.6, 2.6), (-0.4, -4.0, 4.4, 2.3)], [(-4.4, 0.0, 22, 2.2, 2.8)], (5.0, 3.6, -2.8)),
              ([(-2.4, -2.4, 1.6, 2.6), (1.4, -3.4, 2.4, 3.1), (3.8, -1.4, 0.9, 2.0)], [(-0.2, 0.5, 10, 2.2, 2.6)], (5.0, 3.6, -2.8))]
HEAP_TILE = [([(-3.4, -3.4, 2.8, 4.1), (3.2, -4.4, 3.0, 4.0), (0.2, -5.4, 7.2, 3.6), (1.4, -1.0, 1.4, 2.5), (6.6, -2.0, 1.0, 2.2)], [(-6.6, -0.4, 31, 2.8, 4.0), (4.6, 0.7, 40, 2.4, 3.0)], (7.6, 5.2, -4.4)),
             ([(3.2, -3.4, 2.8, 4.1), (-3.2, -4.6, 3.2, 4.1), (-0.6, -5.4, 7.4, 3.5), (-1.8, -1.0, 1.3, 2.4), (-6.8, -2.0, 1.0, 2.1)], [(6.6, -0.6, 7, 2.8, 4.2), (-4.6, 0.8, 22, 2.4, 3.0)], (7.6, 5.2, -4.4)),
             ([(-0.2, -3.6, 3.4, 4.7), (-5.0, -3.4, 1.8, 3.0), (4.8, -4.0, 2.2, 3.3), (1.2, -5.8, 7.8, 3.2)], [(3.4, 0.7, 28, 2.8, 3.8), (-3.4, 0.8, 5, 2.3, 2.8)], (7.6, 5.2, -4.4)),
             ([(-3.6, -4.4, 3.4, 4.2), (2.6, -3.0, 2.6, 3.9), (1.8, -6.0, 6.8, 3.5), (6.4, -3.4, 1.4, 2.6), (-1.4, -0.8, 1.0, 2.1)], [(-6.8, -0.2, 16, 2.7, 3.8), (5.2, 0.8, 10, 2.5, 3.2)], (7.6, 5.2, -4.4))]
HEAP_GREAT = [([(-6.8, -5.4, 4.2, 5.8), (2.4, -7.4, 5.0, 6.2), (9.4, -4.6, 3.0, 4.4), (-2.2, -8.0, 11.0, 5.0), (5.8, -7.8, 10.2, 4.0), (-1.6, -2.0, 2.0, 3.6), (4.8, -1.8, 1.8, 3.2), (-12.4, -3.0, 1.6, 3.0)], [(-10.4, 0.6, 31, 3.6, 5.2), (9.6, 1.0, 40, 3.4, 4.6), (1.4, 1.6, 16, 3.0, 3.6)], (14.2, 8.0, -6.6)),
              ([(6.8, -5.4, 4.2, 5.8), (-2.4, -7.4, 5.0, 6.2), (-9.4, -4.6, 3.0, 4.4), (2.4, -8.2, 11.2, 5.0), (-5.6, -7.6, 9.6, 3.9), (1.6, -2.0, 2.0, 3.6), (-4.8, -1.8, 1.8, 3.2), (12.4, -3.0, 1.6, 3.0)], [(10.4, 0.6, 7, 3.6, 5.4), (-9.6, 1.0, 22, 3.4, 4.6), (-1.4, 1.6, 52, 3.0, 3.6)], (14.2, 8.0, -6.6)),
              ([(-4.4, -5.8, 4.8, 6.4), (5.4, -6.2, 4.4, 5.6), (0.6, -8.4, 11.4, 5.0), (11.4, -4.2, 2.6, 3.9), (-11.2, -4.6, 2.6, 3.9), (1.2, -1.8, 1.8, 3.4), (-6.6, -1.6, 1.4, 2.8)], [(6.4, 1.2, 46, 3.6, 5.0), (-10.6, 1.0, 13, 3.4, 4.4)], (14.2, 8.0, -6.6))]


def risen(rock, metal, stones, rounds, seed, ring, plates=6, plate=(2.0, 3.8), lift=(1.0, 2.2), old=0.34, over=0.7):
    """A rock of the land's come up through the floor, metal bulging out of it: every round sits in a socket of its own, so that rock is seen between any two. `old`: how much of the copper has gone green. `over`: how wide a socket is."""
    rng = np.random.default_rng(8100 + seed); B = [(cx, cy, U.body(sd, r, h_)) for (cx, cy, sd, r, h_) in stones]; L = rounds; R_ = [np.linalg.qr(rng.normal(size=(3, 3)))[0].astype(F) for _ in L]; Rx, Ry, y0 = ring; P = []; span = np.pi + 1.1
    for k in range(plates):
        th = -0.55 + span * (k + 0.5 + 0.30 * (rng.random() - 0.5)) / plates; w = span / plates * (0.30 + 0.17 * rng.random()); A0 = Rx * (0.70 + 0.10 * rng.random()); A1 = A0 + plate[0] + (plate[1] - plate[0]) * rng.random(); P.append((np.cos(th), np.sin(th), w, A0, A1, lift[0] + (lift[1] - lift[0]) * rng.random(), 0.5 * (rng.random() - 0.5), 0.5 * (rng.random() - 0.5)))
    def each(x, y, z):
        out = []
        for (a, b, c, s), M in zip(L, R_): q = np.stack([x - a, y - b, z - c]); out.append(np.sqrt((q * q).sum(0) + 1e-6) - s if metal != "tin" else np.max(np.abs(M @ q), 0) - s * 0.80)
        return np.stack(out)
    def st(x, y, z, E=None):
        D = np.full(x.shape, 99.0, F)
        for (cx, cy, b) in B: D = np.minimum(D, U.shaped(b)(x - cx, y - cy, z)[0])
        return np.maximum(D, over - (each(x, y, z) if E is None else E).min(0))
    def one(k, x, y, z):
        c, s, w, A0, A1, up_h, s0, s1 = P[k]; Y_ = (y - y0) * Rx / Ry; a = x * c + Y_ * s; b = -x * s + Y_ * c; q = np.clip((A1 - a) / (A1 - A0), -0.2, 1.1); top = 0.55 + up_h * q + 0.16 * b * s1 * 2; e = np.maximum(np.maximum(a - A1 - s0 * b, A0 - a), np.abs(b) - a * np.tan(w) + 0.35) * 0.80; return np.maximum(e, z - top)
    def pl(x, y, z): return np.min(np.stack([one(k, x, y, z) for k in range(len(P))]), 0)
    def f(x, y, z): E = each(x, y, z); return np.maximum(np.minimum(np.minimum(E.min(0), st(x, y, z, E)), pl(x, y, z)), -z)
    green = rng.random(len(L)) < old
    def dress(x, y, z, nn):
        E = each(x, y, z); a, b, c = E.min(0), st(x, y, z, E), pl(x, y, z); on = (a <= b) & (a < c); flat_ = (c < b) & (c < a); who = E.argmin(0); t = np.zeros(x.shape, F)
        for k, (cx, cy, bb) in enumerate(B):
            s_, d = U.shaped(bb)(x - cx, y - cy, z); w_ = s_ <= b + 0.6; t = np.where(w_, U.tones_of(bb, x - cx, y - cy, z, d, k), t)
        t = np.where(~on & ~flat_ & (a < over + 0.25), -2.2, t)                                              # the socket
        spec = nn @ U.SUNNY > 0.955; q = (-0.6 if metal != "tin" else -1.6) + 1.3 * spec; aged = on & (metal == "copper") & green[who] & (nn[:, 2] < 0.75) & (U.field(x + 50, (y - z) + 40, 2.6, 95 + seed) > 0.46)
        up_ = nn[:, 2] > 0.45; slab = np.where(up_, 0.1 + 0.6 * (np.mod(np.stack([one(k, x, y, z) for k in range(len(P))]).argmin(0) * 0.618 + 0.2, 1.0) - 0.5), -1.6)
        return np.where(aged, -0.6, np.where(on, q, np.where(flat_, slab, t))), np.where(aged, 2, np.where(on, 1, np.where(flat_, 3, 0)))
    w = int(max([abs(l[0]) + l[3] for l in L] + [abs(s[0]) + s[3] for s in stones] + [Rx * 0.8 + plate[1] + 1]) * 2) + 6; back = int(max([l[3] - l[1] for l in L] + [2 * s[3] * 0.82 - s[1] for s in stones] + [Ry * 0.8 - y0 + plate[1]])) + 4; front = int(max([0] + [l[1] + l[3] for l in L] + [s[1] for s in stones] + [y0 + Ry * 0.8 + plate[1]])) + 3; high = int(max([l[2] + l[3] for l in L] + [s[4] * 1.1 for s in stones])) + 3
    return U.seen(f, w + w % 2, back, front, high, [WALL[rock], U.MET[metal], U.PATINA, U.FLOOR[rock]], dress, fine=4, base=1.45, sun=3.9, fill=1.3, close=0.9, shade=0.40, stride=0.55, steps=130)


def standing_clear(g, s, deep=0.60, near=0.80):
    """And round the foot of it the floor is darker, for a pixel and for two more: what stands on it takes its light."""
    foot = set()
    for j in range(max(0, s.oy - 9), s.on.shape[0]):
        for i in np.nonzero(s.on[j])[0]: foot.add((int(i) - s.ox, j - s.oy))
    g = dict(g); low = {}
    for (x, y) in foot:
        for dx, dy, k in ((0, 1, deep), (1, 0, deep), (-1, 0, 0.70), (1, 1, deep), (-1, 1, 0.70), (0, 2, 0.70), (2, 0, 0.70), (2, 1, 0.70), (1, 2, 0.70), (2, 2, near), (0, 3, near), (3, 1, near), (3, 0, near), (1, 3, near), (3, 2, near), (-1, 2, near), (-2, 1, near), (-2, 0, near)):
            q = (x + dx, y + dy)
            if q not in foot: low[q] = min(low.get(q, 1.0), k)
    for q, k in low.items(): g[q] = min(g.get(q, 1.0), 1.0) * k if k == deep else min(g.get(q, 1.0), 1.06) * k
    return g


def made(rock, metal, size, k, way="boulder"):
    U.BODY.update(WALL) if way != "today" else U.BODY.update(TODAY); U.shaped = crisp if way != "today" else SOFT
    if way == "today": return U.made(rock, metal, size, k)
    if way == "clear": (l, s, ring) = (U.SMALLS, U.TILES, U.GREATS)[size][k]; l = [(a, b, c + 0.12 * q, q * 1.10) for (a, b, c, q) in l]; s = [(a, b, c, q * 1.22, h * 0.86) for (a, b, c, q, h) in s]
    if way == "boulder": 
        s, m, ring = (ROUND_SMALL, ROUND_TILE, ROUND_GREAT)[size][k]; g = risen(rock, metal, s, [skin(s, x, row, 0.35, q) for (x, row, q) in m], 10 * size + k, ring, (5, 6, 8)[size], ((1.6, 2.8), (2.0, 3.6), (3.0, 5.6))[size], ((0.7, 1.3), (1.0, 2.0), (1.8, 3.2))[size]); return g, standing_clear(floor_round(ring, size, k), g)
    if way == "heap": l, s, ring = (HEAP_SMALL, HEAP_TILE, HEAP_GREAT)[size][k]
    g = U.grown(rock, metal, l, s, 10 * size + k, ring, (5, 6, 8)[size], ((1.8, 3.6), (2.4, 4.6), (3.4, 6.4))[size], ((0.8, 1.6), (1.4, 2.6), (2.2, 3.8))[size]); f = U.broken(ring, 10 * size + k, rays=[], **RAYS[size]) if False else floor_round(ring, size, k); return g, standing_clear(f, g)


TODAY, SOFT = dict(U.BODY), U.shaped
RAYS = None


def floor_round(ring, size, k):
    """The floor round it: a few splits that run out from it, each with its light side, and a few crumbs. No more: what is flat round it is not to be louder than it."""
    rng = np.random.default_rng(9100 + 10 * size + k); Rx, Ry, y0 = ring; M = {}
    for i in range((3, 4, 6)[size]):
        a = np.pi * (-0.12 + 1.24 * (i + 0.5 + 0.5 * (rng.random() - 0.5)) / (3, 4, 6)[size]); x, y = Rx * 1.12 * np.cos(a), y0 + Ry * 1.12 * np.sin(a); L = int((3, 4, 6)[size] * (0.8 + 0.7 * rng.random())); b = a + 0.5 * (rng.random() - 0.5)
        for j in range(L):
            p_ = (int(np.floor(x)), int(np.floor(y))); M[p_] = 0.62 if j < L - 1 else 0.76; q_ = (p_[0], p_[1] + 1) if abs(np.cos(b)) > 0.75 else (p_[0] + 1, p_[1])
            if q_ not in M: M[q_] = 1.12
            x += np.cos(b); y += 0.9 * np.sin(b); b += 0.5 * (rng.random() - 0.5)
    for i in range((2, 3, 5)[size]):
        a = np.pi * (-0.1 + 1.2 * rng.random()); d = 1.45 + 0.35 * rng.random(); x, y = int(Rx * d * np.cos(a)), int(y0 + Ry * d * np.sin(a)); wide = 2 if rng.random() < 0.6 else 1
        for j in range(wide): M[(x + j, y)] = 1.34 if j == 0 else 1.18; M[(x + j, y + 1)] = 0.66
    return M


FLOORS = dict(stone=(108, 107, 139), earth=(184, 116, 95), moss=(92, 96, 66), basalt=(121, 124, 133), rimstone=(77, 107, 110), slate=(84, 98, 118))

if __name__ == "__main__":
    way = _A[1]; rock, metal = (_A[2], _A[3]) if len(_A) > 3 else ("stone", "copper")
    U.on_floor([[made(rock, metal, 0, k, way) for k in range(3)] + [made(rock, metal, 1, k, way) for k in range(3)], [made(rock, metal, 1, 3, way)] + [made(rock, metal, 2, k, way) for k in range(2)]], _A[0], 7, FLOORS[rock])
