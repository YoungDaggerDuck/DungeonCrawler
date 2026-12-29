# What stands in the shells of a mass of rock (28 December 2026, for shells.py): dripstone, cave pearls and drip ferns in rimstone; ammonites, leaning slates and curled ferns in slate; crystals, geodes and flowers of stone in deeprock.
# Each is one skin or a few planes (solid.py), seen the game's way, on tiles of its own.
#
#   python3 -W ignore tools/mockups/caveforms.py out.png [which ...]          all of them, large, beside the explorer

import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import field  # noqa: E402
from greenbook import Bloom  # noqa: E402
from greenery import Plant  # noqa: E402
from kit import Sheet, h, ramp as hexes  # noqa: E402
from solid import F, egg, join, limb, limbs, seen  # noqa: E402

ramp = lambda *c: np.asarray(hexes(*c), F)

DRIP = ramp("#2c4e58", "#41706f", "#669488", "#97b99f", "#c4d8b6", "#e6eecf", "#fbfdec")                          # dripstone: its shade is the teal of the rock it grew on, its light is cream
PEARL = ramp("#4f7480", "#86a9ac", "#c0d9d2", "#ecf7ec", "#ffffff")
CUP = ramp("#2b4a52", "#3f6a6b", "#628e85", "#93b59d", "#c9dcbb", "#eef4d9")


def shining(s, which=(1,), least=0):
    """Of a picture the part that shines by itself: the ramps `which`, from tone `least` up."""
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:] = s.on & np.isin(s.kind, which) & (s.tone >= least); o.rgb[:] = s.rgb; return o


# ------------------------------------------------------------------------------------------------------------ rimstone: what dripping water left

def drip(seed=0, r=6.0, high=18, lobes=5, wet=1.0, twin=None, blunt=0.0):
    """A cone that dripping water built, smooth as wax: its foot runs out over the floor, it goes up in soft swellings, its tip is round and wet. `twin`: a smaller one that has grown together with it, (how far east, how far south, its r, its height)."""
    rng = np.random.default_rng(300 + seed); new = lambda: (rng.random(6) * 6.28, 0.12 * (rng.random(2) - 0.5), 5.0 + 1.6 * rng.random()); P = [(0.0, 0.0, r, high, *new())]
    if twin: P.append((twin[0], twin[1], twin[2], twin[3], *new()))
    y0 = -r * 0.86 - 1.2 - (max(0, twin[1]) if twin else 0)
    def one(x, y, z, q):
        cx, cy, R, H, ph, lean, ring = q; u, v = x - cx - lean[0] * z, (y - y0 - cy - lean[1] * z) / 0.86; a = np.arctan2(v, u); t = np.clip(z / H, 0, 1); s = np.sin(z * 6.2832 / ring + ph[1] + 0.5 * np.cos(a + ph[2]))
        b = R * ((1 - t) ** 0.62 * (0.56 + 0.44 * (1 - t) ** 1.2) + blunt * t * (1 - t)) + 1.7 * np.exp(-z / 1.3); b = b * (1 + 0.09 * np.cos(lobes * a + ph[0]) * (1 - t)) + 0.30 * s * (1 - t) ** 0.4
        return np.maximum((np.hypot(u, v) - b) * 0.66, z - H), t, s, a
    def f(x, y, z):
        d = one(x, y, z, P[0])[0]
        for q in P[1:]: d = join(d, one(x, y, z, q)[0], 1.8)
        return d
    def dress(x, y, z, n):
        d, t, s, a = one(x, y, z, P[0])
        for q in P[1:]: e, t2, s2, a2 = one(x, y, z, q); m = e < d; t, s, a = np.where(m, t2, t), np.where(m, s2, s), np.where(m, a2, a)
        run = np.cos(a * 9 + 2.2 * np.sin(z * 0.22 + seed)) > 0.80                                                                 # streaked where water runs down
        return np.where(s < -0.86, -0.55, 0.0) - 0.45 * run * (t < 0.72) + 0.7 * wet * (t > 0.80) - 0.7 * np.clip(1 - z / 1.8, 0, 1)
    w = int(2 * (r + 4) + (2 * abs(twin[0]) + twin[2] if twin else 0)); return seen(f, w + w % 2, int(-y0 + r + 3), 3, high + 3, DRIP, dress, fine=4, base=1.25, sun=3.9, fill=1.6, close=0.8, shade=0.45, stride=0.8, steps=90)


def elder(seed=0, tiers=((22.5, 4.0), (15.6, 11.5), (9.6, 20.0), (4.8, 28.0)), high=43, off=((0, 0), (1.0, -0.6), (-0.8, -0.2), (0.3, 0))):
    """The oldest dripstone of all, on three tiles by three: bowls that ran over one after another for longer than anybody can say, each with a scalloped lip, drops of stone hung under it, and water standing in it; and a spire on top that is still wet."""
    rng = np.random.default_rng(360 + seed); r = tiers[0][0]; y0 = -r * 0.86 - 2.0; ph = [rng.random() * 6.28 for _ in tiers]
    def polar(x, y, k): u, v = x - off[k][0], (y - y0) / 0.86 - off[k][1]; return np.hypot(u, v), np.arctan2(v, u)
    def rim(k, a): R = tiers[k][0]; n = max(4, int(R * 0.62)); return R * (1 + 0.03 * np.cos(3 * a + ph[k])) - (0.9 if R > 6 else 0.4) * (1 - np.abs(np.sin(n * a * 0.5 + ph[k]))) ** 0.8 * 1.5                      # lobes that meet in notches
    def bowl(x, y, z, k):
        R, zt = tiers[k]; q, a = polar(x, y, k); b = rim(k, a); hang = 0 if k == 0 else (zt - tiers[k - 1][1]) * (0.52 + 0.40 * np.cos(11 * a + 3 * ph[k]) * np.cos(7 * a + ph[k])); low = zt - 2.6 - hang; u = np.clip((z - low) / np.maximum(zt - low, 1), 0, 1); foot = 2.2 * np.exp(-z / 1.4) if k == 0 else 0
        wall = np.maximum(np.maximum((q - b * (0.80 + 0.20 * u ** 0.5) - foot) * 0.8, z - zt), (low - z) * 0.7); return np.maximum(wall, -np.maximum(q - b + 1.7, zt - 1.2 - z)), q, a, b, zt
    def core(x, y, z): q, a = polar(x, y, len(tiers) - 1); g = np.interp(z, [0, 4, 12, 20, 28, high - 5, high], [r * 0.7, r * 0.55, 9.0, 5.4, 2.9, 1.7, 0.6]); return np.maximum((q - g - 0.3 * np.sin(z * 1.1)) * 0.72, z - high)
    def f(x, y, z):
        D = core(x, y, z)
        for k in range(len(tiers)): D = np.minimum(D, bowl(x, y, z, k)[0])
        return D
    def dress(x, y, z, n):
        D = core(x, y, z); t = np.where(z > high - 7, 0.9, 0.0); kd = np.zeros(x.shape, int); a_ = polar(x, y, 0)[1]
        for k in range(len(tiers)):
            d, q, a, b, zt = bowl(x, y, z, k); m = d < D + 0.02; D = np.minimum(D, d); wet = m & (np.abs(z - zt + 1.2) < 0.45) & (q < b - 1.5) & (n[:, 2] > 0.7); lip = m & ~wet & (z > zt - 1.1); shore = np.minimum(b - q - 1.7, 99); v = np.where(wet, np.where(shore < 1.2, 1.1, np.where(shore < 2.6, 0.2, -0.7)), np.where(lip, 0.8, -0.65 * (np.cos(a * 13 + 1.5 * np.sin(z * 0.3 + k)) > 0.62))); t = np.where(m, v, t); kd = np.where(m, wet.astype(int), kd)
        return t - 0.6 * np.clip(1 - z / 1.8, 0, 1), kd
    s = seen(f, int(2 * r) + 14, int(2 * r) + 8, 5, high + 4, [DRIP, POOL], dress, fine=3, base=1.30, sun=3.5, fill=1.7, close=0.75, shade=0.55, stride=0.6, steps=170); s.glow = shining(s, (1,)); return s


POOL = ramp("#175a6a", "#1f8088", "#34a9a4", "#6cd0bc", "#b2eed6", "#eafff0", "#ffffff")


def organ(seed=0, members=((-24, -7, 5.4, 25), (-13, -9, 6.2, 37), (-1, -10, 7.0, 49), (12, -9, 6.0, 41), (23, -7, 5.2, 29), (-19, 1, 4.6, 14), (-7, 0, 5.0, 22), (6, 1, 5.2, 27), (18, 1, 4.6, 17), (29, 0, 3.8, 11), (-29, 1, 3.6, 9)), lit=None):
    """Dripstone that stood so close for so long that it grew together at the foot: columns of all heights, in no order but the water's; each rings with a note of its own. `lit`: which of them is ringing."""
    rng = np.random.default_rng(380 + seed); P = [(x + 1.4 * (rng.random() - 0.5), y + 1.6 * (rng.random() - 0.5), r * (0.94 + 0.12 * rng.random()), high * (0.94 + 0.12 * rng.random()), rng.random(6) * 6.28, 0.05 * (rng.random(2) - 0.5), 5.4 + 2.2 * rng.random()) for (x, y, r, high) in members]; south = max(y + 0.86 * r for (_, y, r, _) in members); y0 = -south - 1.6; tall = max(q[3] for q in P)
    def one(x, y, z, q):
        cx, cy, R, H, ph, lean, ring = q; u, v = x - cx - lean[0] * z, (y - y0 - cy - lean[1] * z) / 0.86; a = np.arctan2(v, u); t = np.clip(z / H, 0, 1); s = np.sin(z * 6.2832 / ring + ph[1] + 0.5 * np.cos(a + ph[2])); b = R * (0.52 + 0.30 * (1 - t) ** 1.6 + 0.18 * np.exp(-z / 5.0)) * np.sqrt(np.clip((1 - t) * H / (R * 0.8), 0, 1)) + 1.5 * np.exp(-z / 1.5); b = b * (1 + 0.07 * np.cos(4 * a + ph[0])) + 0.24 * s * (t < 0.93); return np.maximum((np.hypot(u, v) - b) * 0.72, z - H), t, s, a
    def all_(x, y, z):
        D = K = T = S_ = A_ = None
        for k, q in enumerate(P):
            d, t, s, a = one(x, y, z, q)
            if D is None: D, K, T, S_, A_ = d, np.zeros(x.shape, int), t, s, a
            else: m = d < D; K, T, S_, A_ = np.where(m, k, K), np.where(m, t, T), np.where(m, s, S_), np.where(m, a, A_); D = join(D, d, 1.3)
        return D, K, T, S_, A_
    f = lambda x, y, z: all_(x, y, z)[0]
    def dress(x, y, z, n):
        _, K, t, s, a = all_(x, y, z); run = np.cos(a * 7 + 1.8 * np.sin(z * 0.2 + K)) > 0.82; on = np.zeros(x.shape, bool) if lit is None else (K == lit) & (z > 4); return np.where(s < -0.90, -0.5, 0.0) - 0.4 * run * (t < 0.8) + 0.5 * (t > 0.90) - 0.7 * np.clip(1 - z / 2, 0, 1) + 0.9 * on, on.astype(int)
    w = int(2 * max(abs(q[0]) + q[2] + 4 for q in P)); back = int(-min(q[1] - q[2] for q in P) - y0 + 4); s = seen(f, w + w % 2, back, 4, int(tall) + 4, [DRIP, RINGING], dress, fine=3, base=1.15, sun=3.9, fill=1.6, close=0.95, shade=0.45, stride=0.8, steps=110); s.glow = shining(s, (1,)); return s


RINGING = ramp("#2a6a70", "#3f938f", "#66c0ac", "#9ce4c6", "#ccf8dc", "#effff2", "#ffffff")


def ball(s, x, y, r, ramp_, shift=0.0):
    """A small round thing drawn by the pixel, lit from its upper left: a light on it, its own colour, a shade that takes some light back at its lower edge."""
    for j in range(int(y - r - 1), int(y + r + 2)):
        for i in range(int(x - r - 1), int(x + r + 2)):
            u, v = (i + 0.5 - x) / r, (j + 0.5 - y) / r; d = u * u + v * v
            if d > 1.04: continue
            w = np.sqrt(max(0, 1 - d)); l = -0.50 * u - 0.55 * v + 0.67 * w; t = 0.6 + 2.9 * max(0, l) + (1.2 if l > 0.93 else 0) + 0.5 * (d > 0.72) * (u + v > 0.7) + shift; s.rgb[j, i] = ramp_[int(np.clip(round(t), 0, len(ramp_) - 1))]; s.on[j, i] = True


def nest(seed=0, r=6.0, n=4):
    """A cup that dripping water wore and rimmed, and pearls in it that rolled round and round until they were round."""
    rng = np.random.default_rng(330 + seed); w, tall = 20, 18; s = Sheet(w, tall, w // 2, tall - 3); cx, cy = w / 2, tall - 3 - r * 0.80; yy, xx = np.mgrid[0:tall, 0:w]; a = np.arctan2(yy + 0.5 - cy, xx + 0.5 - cx); ph = rng.random(2) * 6.28; R = r * (1 + 0.05 * np.cos(3 * a + ph[0]) + 0.05 * np.cos(5 * a + ph[1])); d = np.hypot(xx + 0.5 - cx, (yy + 0.5 - cy) / 0.80) - R
    out = d < 1.1; face = shift_down(out, 2) & ~out                                                                                       # its rim stands two pixels high
    lit = -(np.cos(a) + np.sin(a)) * 0.7
    for (m, t) in ((face, 0.8 + 0.9 * (xx < cx)), (out, 3.6 + 1.1 * lit), (d < -1.0, 1.2 + 0.8 * (-lit)), (d < -2.2, 1.3 + 1.0 * (yy > cy + 1.0))): k = np.clip(np.round(t * np.ones(m.shape)), 0, len(CUP) - 1).astype(int); s.rgb[m] = CUP[k][m]; s.on |= m
    B = [(-0.6, 0.4, 2.6)]; tries = 0
    while len(B) < n and tries < 900:
        tries += 1; q = (2.1, 1.6, 2.1, 1.5)[len(B) % 4]; b, e = rng.random() * 6.28, (r - 1.6) * rng.random() ** 0.5; x, y = np.cos(b) * e, np.sin(b) * e * 0.8
        if all(np.hypot(x - u, y - v) > (q + o) * 0.86 for (u, v, o) in B): B.append((x, y, q))
    g = Sheet(w, tall, s.ox, s.oy)
    for (x, y, q) in sorted(B, key=lambda b: b[1] + b[2]):
        for u in (s, g): ball(u, cx + x, cy + y - 1.0, q, PEARL)
    s.glow = g; return s


def shift_down(m, n): o = np.zeros_like(m); o[n:] = m[:-n]; return o | m


LEAFLET = ramp("#0f4a48", "#17665a", "#279070", "#4db98a", "#8cdeac", "#d2f7d2")


# ------------------------------------------------------------------------------------------------------------ deeprock: crystals

ROSE = ramp("#5a1a44", "#86265c", "#b43c74", "#dc628c", "#f492a6", "#ffc4c4", "#fff0e6")
VIOLET = ramp("#331c5c", "#4c2b85", "#6d44b0", "#9468d4", "#b993ee", "#dcc2ff", "#f8efff")
AQUA = ramp("#0f3a5a", "#145a7e", "#1f86a4", "#3fb4c2", "#7cdcd8", "#b8f6ea", "#f2fffa")
GOLD = ramp("#6a2a12", "#96461a", "#c46c22", "#ea9a36", "#fcc65c", "#ffe69a", "#fffbe0")
GREEN = ramp("#0e3f3a", "#13614c", "#1f8c5e", "#46b874", "#86de94", "#c4f8bc", "#f2ffec")
BLUE = ramp("#17205e", "#22348c", "#3452be", "#527ee2", "#84aefa", "#bcd8ff", "#f0f8ff")
RED = ramp("#4f0f1e", "#7e1826", "#b22a30", "#de4a3c", "#f87e58", "#ffb890", "#fff0dc")


def flow(n=1, seed=0, down=16, full=0.5):
    """Stone that ran down a wall and set: folds as thick as a finger or an arm, over the edge of the block's top and down its face, each round, some as far as the floor where it runs out in a foot, some not, a drop at the end of those. `n` blocks long, whole at both ends. Its origin is the wall's foot, at its left."""
    w, top = n * 16, 7; tall = top + down + 6; s = Sheet(w + 2, tall, 1, tall - 5); yy, xx = np.mgrid[0:tall, 0:w + 2].astype(F); x, y = xx - 1 + 0.5, yy - top; T, D = np.full(x.shape, -9.0, F), np.full(x.shape, -9.0, F); A_, k, i = [], 1.0, 0
    while k < w - 1.5: r = 1.5 + 1.9 * h(i, seed, 891) ** 1.5; r = min(r, (w - k) / 2); A_.append((k + r, r, h(i, seed, 892))); k += 2 * r * 0.88; i += 1
    A_.sort(key=lambda q: q[1])                                                                                          # the thin ones behind, the thick ones over them
    for (c, r, q) in A_:
        edge = min(c, w - c) / (w / 2); floor_ = q < full * (0.4 + 0.6 * min(1, edge * 2.2)) and r > 1.8; L = down + 1.0 if floor_ else down * (0.30 + 0.62 * h(int(c * 7), seed, 893)) * (0.55 + 0.45 * min(1, edge * 2)); head = -top * (0.35 + 0.65 * min(1, edge * 1.8)) * (0.7 + 0.3 * h(int(c * 5), seed, 894)); a = 0.5 * np.sin(y * 0.33 + 6 * q)
        u = np.clip((y - head) / max(1, L - head), 0, 1); R = r * (1 + 0.16 * np.sin(y * 0.62 + 9 * q)) * np.where(floor_, 1 + 0.55 * np.clip((y - down + 3) / 3, 0, 1), np.clip(1.25 * (1 - u ** 3), 0.25, 1)) * np.sqrt(np.clip((y - head) / 2.5, 0, 1)); v = (x - c - a) / np.maximum(R, 0.3); on = (np.abs(v) < 1) & (y >= head) & (y <= L)
        t = 3.75 - 1.35 * v - 1.0 * v * v + 0.9 * np.clip(1 - (y - head) / 5, 0, 1) - 0.055 * np.clip(y, 0, 40) + 0.35 * np.sin(y * 0.62 + 9 * q + 0.8); t = np.where(~floor_ & (y > L - 1.5), 5.4, t); gap = on | shifted_(on, 1) ; T = np.where(on, t, np.where(gap & (T > -5), np.minimum(T, 1.2), T))
    m = T > -5; s.on[:] = m; s.rgb[:] = np.asarray(DRIP)[np.clip(np.round(T), 0, len(DRIP) - 1).astype(int)]; return s


def shifted_(m, dx): o = np.zeros_like(m); o[:, dx:] = m[:, :-dx]; return o


DEW = ramp("#14504a", "#1b6a5a", "#288a6c", "#43b086", "#74d6a0", "#b2f0ba", "#e4fdd4")


STALK = ramp("#1c2a30", "#26383a", "#345048", "#4a6c58", "#6a8e6e", "#94b48a", "#c4d8ac")


def drops_on(s, drops):
    """Drops that hang at the tips of leaves and shine."""
    g = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy)
    for (x, y) in drops:
        for (dy, c) in ((0, (170, 236, 228)), (1, (255, 255, 255))):
            if 0 <= y + dy < s.on.shape[0] and 0 <= x < s.on.shape[1]:
                for q in (s, g): q.rgb[y + dy, x] = c; q.on[y + dy, x] = True
    s.glow = g; return s


def dripfern(seed=0, tall=1.0, lean=0.0):
    """
    What grows where it drips, drawn again (the owner: "review the foliage plant here just a little bit"): stalks thin as wire arch out from one foot, with air between them, and from each hangs a row of leaves shaped like the drops they live on, small near the foot, larger and lighter outward; at the end of some a real one shines. `lean`: how far it leans to one side, over the water.
    """
    p = Plant(52, 56, 10); j = lambda k, n: h(k, n, 740 + seed) - 0.5; side = -1 if seed % 2 else 1; drops = []
    arcs = (((-0.6, 0), (-1.8, 15), (3.0, 23.5), (8.4, 17.0), 0.0), ((0.4, 0), (0.6, 13), (-4.6, 20.0), (-9.0, 13.0), 0.1), ((0.8, 0), (2.6, 9.4), (6.6, 12.6), (9.4, 6.6), 0.35), ((-0.8, 0), (-2.8, 8.0), (-6.6, 10.6), (-9.2, 5.2), 0.4), ((0.1, 0), (0.8, 8.0), (3.6, 12.4), (6.0, 9.8), 0.55), ((-0.1, 0), (-0.6, 6.6), (-2.8, 9.4), (-5.0, 7.4), 0.6))
    for k, (*P, back) in enumerate(arcs):
        P = np.array([(side * x + (1.0 * j(k, m) if m else 0) + lean * (m / 3.0) ** 1.4 * 7, y * tall + (1.8 * j(k, m + 5) if m else 0)) for m, (x, y) in enumerate(P)], float); u = np.linspace(0, 1, 200)[:, None]; C_ = (1 - u) ** 3 * P[0] + 3 * u * (1 - u) ** 2 * P[1] + 3 * u * u * (1 - u) * P[2] + u ** 3 * P[3]; long = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(C_, axis=0), axis=1))]); M = np.zeros_like(p.on)
        for x, y in C_: M[int(np.floor(p.oy - y)), int(np.floor(p.ox + x))] = True
        last, L_ = -9, []
        for i in range(200):
            if i / 199 < 0.34 or long[i] - last < 3.35: continue
            last = long[i]; L_.append(i)
        for n, i in enumerate(L_):                                                                                    # the leaves first, then the stalk over the top of them
            v = i / 199; x, y = C_[i]; a, b = int(np.floor(p.oy - y)) + 1, int(np.floor(p.ox + x)); t = 3.0 + back + 1.7 * v; shape = ((0, 0, -0.3), (1, 0, 0.5), (1, 1, -0.6), (2, 0, 1.1), (2, 1, 0.2), (3, 0, 0.9), (3, 1, -0.4), (4, 0, -0.2)) if v > 0.60 else ((0, 0, -0.4), (1, 0, 0.4), (1, 1, -0.7), (2, 0, 0.7), (2, 1, -0.2), (3, 0, 0.0)) if v > 0.42 else ((0, 0, -0.6), (1, 0, 0.2), (2, 0, -0.2))
            for (dy, dx, w) in shape: A, B = a + dy, b + dx * side; p.on[A, B] = True; p.t[A, B] = t + w; p.pal[A, B] = 0
        p.on |= M; p.t[M] = np.where(p.Y > 9, 2.5, np.where(p.Y > 4, 1.8, 1.0))[M]; p.pal[M] = 0; x, y = C_[-1]
        if h(k, 3, 741 + seed) < 0.5 and k < 4: drops.append((int(np.floor(p.ox + x)), int(np.floor(p.oy - y)) + 6))
    for q in range(5): x = -3 + 1.5 * q + 0.6 * j(q, 81); up = 3 + int(3 * h(q, 82, 740 + seed)); a = p.oy - 1; p.on[a - up:a + 1, int(p.ox + x)] = True; p.t[a - up:a + 1, int(p.ox + x)] = np.linspace(4.2, 1.4, up + 1); p.pal[a - up:a + 1, int(p.ox + x)] = 0       # young ones about its foot
    return drops_on(p.sheet(DEW, STALK), drops)


# The fourth and fifth try at what grows in rimstone (28 December 2026; the owner, of the weeping fern: "Don't think the new foliage reads very well in game! Ultrathink, iterate, and try again!"). What the plants he took have in common, set side by side in a cave's light: one body with few and broad leaves, dark at the heart and light at the tips;
# a colour that is not the ground's; and one thing on it that catches the eye. Everything in rimstone catches drops, so this plant does too.
CUPLEAF = ramp("#12443f", "#195a50", "#247a64", "#3da182", "#6fd0a2", "#b0efc0", "#e6fdda")
CORAL = ramp("#7c2342", "#a93950", "#d75a5c", "#f38474", "#ffb396", "#ffdcc0", "#fff5e8")
LILAC = ramp("#3f2f7a", "#5f49a8", "#866cd0", "#ad94ec", "#cfbcfa", "#e9defd", "#fbf7ff")
SUNNY = ramp("#8a4a1e", "#bb6e22", "#e89c30", "#fcc44e", "#ffe07e", "#fff2b6", "#fffbe4")
HELD = ramp("#2f8f98", "#58bcb8", "#96e4d2", "#d2fbe8", "#ffffff", "#ffffff", "#ffffff")


def cupleaf(seed=0, big=0.92, n=6, inner=CORAL):
    """A low rosette of broad leaves that stand round a cup, the inmost of them coral; in the cup the water it has caught, with a light on it."""
    g = Bloom(48, 46, 14); b = big; a0 = 6.28 * h(seed, 1, 771); j = lambda k, m: h(k, m, 772 + seed) - 0.5
    for k in range(n): a = a0 + 6.2832 * (k + 0.24 * j(k, 1)) / n; g.petal(a, (11.0 + 1.4 * j(k, 2)) * b, 6.0 * b, 0.80, -0.62, (0, 0, 0.6), "spear", 0.42, 0, -1.9 + 0.5 * (k % 2), along=1.5, rib=-0.9, inner=7.0 * b, turn=1.1)
    for k in range(5): a = a0 + 0.5 + 6.2832 * (k + 0.16 * j(k, 4)) / 5; g.petal(a, 8.4 * b, 5.6 * b, 1.12, 0.10, (0, 0, 1.2), "spear", 0.38, 1, -1.5 + 0.5 * (k % 2), along=1.9, rib=-0.8, inner=4.0 * b, turn=1.1)
    g.ball(0, 0.3, 4.6 * b, 1.9 * b, 2, 0.2); s = g.sheet(CUPLEAF, inner, HELD); s.cast = None; q = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); q.on[:] = s.on & (g.pal == 2); q.rgb[:] = s.rgb; s.glow = q; return s


DISH = ramp("#12443f", "#195a50", "#23765f", "#39997a", "#68c79a", "#a9ebba", "#e2fcd8")


def dropleaf(seed=0, big=1.0, n=4):
    """Round leaves on stout stalks, one over the other, each turned a little toward us, light round its edge and dark where its stalk is; on each lies a drop, and does not run off."""
    p = Plant(48, 52, 10); b = big; side = -1 if seed % 2 else 1; j = lambda k, m: h(k, m, 781 + seed) - 0.5; at = ((3.4, 15.5, 4.7), (-4.0, 11.6, 4.5), (4.6, 7.0, 4.1), (-3.0, 4.6, 3.7), (0.6, 10.0, 3.6))[:n]; beads = []
    L_ = [(side * x * b + 0.8 * j(k, 1), (y + 1.2 * j(k, 2)) * b, r * b * (1 + 0.12 * j(k, 3))) for k, (x, y, r) in enumerate(at)]
    for (x, y, r) in L_: p.leaf([(0.1 * x, 0), (0.15 * x, y * 0.6), (x, y)], 2, -0.9, 0.2, dark=0.3, thin=0.99, gap=0.8)
    for k, (x, y, r) in enumerate(sorted(L_, key=lambda q: -q[1])):
        u, v = (p.X - x) / r, (p.Y - y) / (r * 0.80); d = np.hypot(u, v); a = np.arctan2(v, u); m = d < 1 + 0.06 * np.cos(5 * a + seed); t = 3.1 + 0.25 * k + 1.25 * (-u * 0.45 + v * 0.60) + 1.0 * (d > 0.74) * (v > -0.35) - 1.2 * (d < 0.26) - 0.55 * (np.abs(np.sin(2.5 * a + seed)) < 0.20) * (d > 0.26); p.lay(m, t.astype(np.float32), 0, 0.8); beads.append((int(round(p.ox + x - 0.4 * side)), int(round(p.oy - y - 0.6)), k))
    s = p.rim().sheet(DISH); g = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy)
    for (x, y, k) in beads:
        for (dx, dy, c) in ((0, 0, (255, 255, 255)), (1, 0, (190, 246, 234)), (0, 1, (150, 224, 216)), (1, 1, (96, 184, 186))):
            for q in (s, g): q.rgb[y + dy, x + dx] = c; q.on[y + dy, x + dx] = True
    s.glow = g; return s


def floatleaf(seed=0, n=3, bud=True):
    """The same round leaves where they have come down on the water: they lie flat on it, side by side, each with its notch, light round the edge, a drop on it; between them, now and then, a coral bud."""
    w, tall = 34, 30; s, g = Sheet(w, tall, w // 2, tall - 11), Sheet(w, tall, w // 2, tall - 11); P = []
    for i in range(400):
        if len(P) >= n: break
        a, d, r = 6.2832 * h(i, 1, 791 + seed), 9.0 * h(i, 2, 791 + seed) ** 0.7, (4.6, 3.8, 3.3, 3.0)[len(P)] + 0.4 * h(i, 3, 791 + seed); x, y = (np.cos(a) * d, np.sin(a) * d * 0.70) if P else (-1.5, 0.5)
        if all(np.hypot(x - u, (y - v) * 1.15) > (r + q) * 0.96 for (u, v, q) in P): P.append((x, y, r))
    yy, xx = np.mgrid[0:tall, 0:w]; X, Y = xx + 0.5 - s.ox, yy + 0.5 - s.oy; D_ = np.asarray(DISH)
    for k, (x, y, r) in enumerate(sorted(P, key=lambda q: q[1])):
        u, v = (X - x) / r, (Y - y) / (r * 0.84); d = np.hypot(u, v); a = np.arctan2(v, u); cut = 6.2832 * h(k, 4, 791 + seed) - 3.14; m = (d < 1.0) & ~((np.abs(np.angle(np.exp(1j * (a - cut)))) < 0.24) & (d > 0.58)); low = (shift_down(m, 1) | shift_down(m, 2)) & ~m & ~s.on; s.rgb[low] = (18, 88, 98); s.on |= low; t = 3.0 + 1.0 * (-u * 0.45 - v * 0.55) + 1.1 * (d > 0.72) * (u * 0.4 + v < 0.45) - 1.1 * (d < 0.26); s.rgb[m] = D_[np.clip(np.round(t), 1, 6).astype(int)][m]; s.on |= m
        X0, Y0 = int(round(x)) + s.ox, int(round(y)) + s.oy
        for (dx, dy, c) in ((0, -1, (255, 255, 255)), (1, -1, (190, 246, 234)), (0, 0, (150, 224, 216)), (1, 0, (96, 184, 186))):
            for q in (s, g): q.rgb[Y0 + dy, X0 + dx] = c; q.on[Y0 + dy, X0 + dx] = True
    if bud and len(P) > 1:
        x, y, r = P[1]; X0, Y0 = int(round((x + P[0][0]) / 2)) + s.ox, int(round((y + P[0][1]) / 2)) + s.oy - 2; C_ = np.asarray(CORAL)
        for j, row in enumerate(("..5..", ".464.", "34643", "23432", ".121.")):
            for i, ch in enumerate(row):
                if ch != ".": s.rgb[Y0 - 3 + j, X0 - 2 + i] = C_[int(ch)]; s.on[Y0 - 3 + j, X0 - 2 + i] = True
    s.glow = g; return s


def wetleaf(seed=0, big=1.0):
    """A low one for the very edge: flat lobes that lie over one another on wet stone, glossy, and out of them small umbrellas on stalks, no higher than a boot."""
    g = Bloom(48, 46, 14); b = big; a0 = 6.28 * h(seed, 1, 751); n = 6
    for k in range(n): a = a0 + 6.2832 * (k + 0.4 * (h(k, 2, 751 + seed) - 0.5)) / n; g.petal(a, (8.6 + 1.6 * h(k, 3, 751 + seed)) * b, 5.4 * b, 0.30, -0.18, (0, 0, 0.4), "spoon", 0.18, 0, -1.2 + 0.7 * (k % 2), along=0.9, rib=-0.8)
    for k in range(3 + (h(seed, 4, 751) > 0.5)):
        a = a0 + 2.1 * k + 0.7; d = (1.0 + 2.6 * h(k, 5, 751 + seed)) * b; x, y = np.cos(a) * d, np.sin(a) * d * 0.8; z = (5.5 + 4.5 * h(k, 6, 751 + seed)) * b; g.stalk([(x, y, 0.5), (x + 0.4, y, z)], 0.55 * b, 1, 0.2)
        for i in range(7): w = 6.2832 * i / 7 + a; g.petal(w, 3.1 * b, 1.7 * b, 0.25, -0.75, (x + 0.4, y, z), "oval", 0.2, 0, 1.0, along=0.5)
    s = g.sheet(DEW, STALK); s.cast = None; s.glow = None; return s


BUD = ramp("#3f7f8c", "#66aeb0", "#9adccb", "#cdf6e2", "#f2fff4", "#ffffff", "#ffffff")


def cress(seed=0, n=7, bloom=True):
    """What floats on the pans: small round leaves, each with its notch, lying on the water side by side, and over them on a hair of a stalk a bud or two that hold a light. It lies flat but for those."""
    w, tall = 26, 30; s = Sheet(w, tall, w // 2, tall - 9); s.kind = None; g = Sheet(w, tall, s.ox, s.oy); P = []
    for i in range(200):
        if len(P) >= n: break
        a, d, r = 6.2832 * h(i, 1, 761 + seed), 9.0 * h(i, 2, 761 + seed) ** 0.6, 2.0 + 1.0 * h(i, 3, 761 + seed); x, y = np.cos(a) * d, np.sin(a) * d * 0.72
        if all(np.hypot(x - u, (y - v) * 1.1) > (r + q) * 0.92 for (u, v, q) in P): P.append((x, y, r))
    yy, xx = np.mgrid[0:tall, 0:w]; X, Y = xx + 0.5 - s.ox, yy + 0.5 - s.oy
    for k, (x, y, r) in enumerate(sorted(P, key=lambda q: q[1])):
        u, v = X - x, (Y - y) / 0.86; d = np.hypot(u, v); a = np.arctan2(v, u); cut = 6.2832 * h(k, 4, 761 + seed) - 3.14; m = (d < r) & ~((np.abs(np.angle(np.exp(1j * (a - cut)))) < 0.42) & (d > 0.6)); under = shift_down(m, 1) & ~m & ~s.on; s.rgb[under] = (22, 92, 100); s.on |= under; t = 3.0 + 1.2 * (h(k, 5, 761 + seed) - 0.4) - 0.9 * (u * 0.5 + v * 0.6) / r + 0.8 * (d > r - 1.1) * (u + v < 0); s.rgb[m] = np.asarray(DEW)[np.clip(np.round(t), 1, 6).astype(int)][m]; s.on |= m
    if bloom:
        for k, (x, y, r) in enumerate(P[: 1 + (h(seed, 6, 761) > 0.55)]):
            X0, Y0, up = int(round(x)) + s.ox, int(round(y)) + s.oy, 6 + int(4 * h(k, 7, 761 + seed))
            for q in range(1, up): s.rgb[Y0 - q, X0] = STALK[4]; s.on[Y0 - q, X0] = True
            for j, row in enumerate((".b.", "bca", "cda", "dde", ".e.")):
                for i, ch in enumerate(row):
                    if ch != ".":
                        c = BUD[{"a": 1, "b": 2, "c": 4, "d": 3, "e": 2}[ch]]
                        for o in (s, g): o.rgb[Y0 - up - 3 + j, X0 - 1 + i] = c; o.on[Y0 - up - 3 + j, X0 - 1 + i] = True
    s.glow = g; return s


# ------------------------------------------------------------------------------------------------------------ slate: what the sea left between its leaves

SHELL = ramp("#3a2a2c", "#5b3f38", "#80593f", "#a87a48", "#cda05a", "#ecc981", "#fdeebb")                          # bronze: what most of them turned to
PALE = ramp("#39414f", "#566173", "#7a8796", "#a2adb4", "#c9cfcd", "#e9eadf", "#ffffff")                          # chalk
# opal: its hue goes over from one to the next as it turns from the light, so it is shaded and coloured by the same steps; three ways of doing so, a chamber each
OPAL = [ramp("#1d2a5e", "#28508f", "#3585b0", "#5fbcc0", "#a4e4cc", "#eaf8dc", "#fff6e8"), ramp("#2b2360", "#4c3f9c", "#7a68c8", "#b092de", "#e4b8e0", "#ffdcd6", "#fff4e2"), ramp("#16405a", "#1f7484", "#3fae9c", "#86dba6", "#cdf4ae", "#fbf6c4", "#fffbea")]


def h_(i, seed): x = (np.asarray(i).astype(np.int64) * 374761393 + seed * 668265263) & 0xffffffff; x = ((x ^ (x >> 13)) * 1274126177) & 0xffffffff; return ((x ^ (x >> 16)) & 0xffff).astype(F) / 65536.0


def coil(seed=0, r=8.0, tones=SHELL, turns=2.3, tilt=0.5, ribs=13, opal=0.0, sunk=0.3, grow=2.35, gap=0.5, sutures=0.0, mouth=None):
    """
    An ammonite half out of the ground, its broad side up and turned a little toward us: a tube that winds outward and grows as it goes, ribbed across, a dark furrow between one turn and the next. `opal`: how much of its shell is gone, so that the chambers under it show, each a colour of its own; `sunk`: how much of its lower edge lies in the ground: one, and half of it does. `mouth`: where its open end lies, as an angle, a quarter being toward us, where the ground hides it.
    """
    b = np.log(grow) / 6.2832; end = 6.2832 * turns; fat = (1 - 1 / grow) / (1 + 1 / grow) * 1.02; a0 = r / (np.exp(b * end) * (1 + fat)); ph = 0.9 + 1.4 * h(seed, 1, 441) if mouth is None else end - mouth; ct, st = np.cos(tilt), np.sin(tilt); cz = r * st * (1 - sunk) * 0.9; cy = -r * ct * 0.96 - 1.0
    def local(x, y, z): v, w = y - cy, z - cz; return x, v * ct - w * st, v * st + w * ct                      # x and down along its broad side, and up out of it
    def tube(x, y, z):
        u, v, w = local(x, y, z); q = np.hypot(u, v); a = np.mod(np.arctan2(v, u) + ph, 6.2832); D, E, W, Q = np.full(x.shape, 99.0, F), np.full(x.shape, 99.0, F), np.zeros(x.shape, F), np.zeros(x.shape, F)
        for k in range(int(turns) + 2):
            th = np.clip(a + 6.2832 * k, 0, end); R = a0 * np.exp(b * th); T = fat * R * (1 + (0.05 if r < 14 else 0.035) * np.cos(th * ribs / 6.2832)); over = np.where(a + 6.2832 * k > end, (a + 6.2832 * k - end) * R, 0); d = np.sqrt((q - R) ** 2 + (w * 1.05) ** 2 + over ** 2) - T; m = d < D; E = np.where(m, D, np.minimum(E, d)); D[m] = d[m]; W[m] = th[m]; Q[m] = ((q - R) / T)[m]
        return D, E, W, Q
    f = lambda x, y, z: np.maximum(tube(x, y, z)[0] * 0.85, -z)
    def dress(x, y, z, n):
        D, E, th, Q = tube(x, y, z); lean_ = 0.55 * (Q + 0.35) ** 2 if r > 14 else 0; rib = np.cos((th + lean_ / np.maximum(1, ribs / 9)) * ribs / 6.2832 * (2 if r > 14 else 1)); u, v, w = local(x, y, z); t = np.where(rib > 0.30, 0.45, np.where(rib < -0.50, -0.65, 0)) * np.clip(th / end * 1.6 - 0.3, 0, 1) - 0.5 * np.clip(1 - z / 1.6, 0, 1); kd = np.zeros(x.shape, int); t = np.where(E - D < gap, -2.2, t)
        if opal > 0:
            cell = np.floor(th * ribs / 6.2832 + 0.5 + (sutures * (0.34 * np.sin(Q * 5.2) + 0.12 * np.sin(Q * 13.0)))); part = np.mod(th * ribs / 6.2832 + 0.5 + (sutures * (0.34 * np.sin(Q * 5.2) + 0.12 * np.sin(Q * 13.0))), 1.0); g = field(x * 0.8 + 50 + 7 * seed, y * 0.8 + z + 50, max(3.4, r * 0.42), 451 + seed); m = (g > 1.02 - opal * 0.75) & (E - D >= gap); lip = (g > 0.985 - opal * 0.75) & ~m & (E - D >= gap); own = h_(cell, 453 + seed); c = np.where(own < 0.45, 0, np.where(own < 0.80, 1, 2)); kd = np.where(m, 1 + c, 0)
            t = np.where(m, -0.10 + 0.8 * (own - 0.5) + 0.7 * n[:, 0] * -1 + np.where(part < (0.10 if r > 14 else 0.2), -1.6, 0.0), np.where(lip & (r > 14), t - 1.3, t))
        return t, kd
    s = seen(f, int(2 * r + 8) // 2 * 2, int(2 * r + 6), 3, int(r * (0.9 + st)) + 6, [tones, *OPAL], dress, fine=4, base=1.25, sun=3.3, fill=1.5, close=0.9, shade=0.45, stride=0.75, steps=110); s.glow = shining(s, (1, 2, 3), 2); return s


LEAF_STONE = ramp("#111a33", "#1a2a4e", "#263d6a", "#365691", "#4a72b4", "#6f97d2", "#9dc0ea", "#d6eaf8")          # slate itself, as its walls have been since the evening of 28 December


def slab(seed=0, wide=9.0, thick=3.6, high=15, lean=0.30, yaw=0.45, tones=LEAF_STONE):
    """A leaf of slate that stands on its edge, leaning back: its broad face to the light, broken along its top, split into thinner leaves at its side."""
    rng = np.random.default_rng(480 + seed); cy_, sy = np.cos(yaw), np.sin(yaw); cl, sl = np.cos(lean), np.sin(lean); y0 = -(wide / 2 * abs(sy) + thick / 2 * cy_) - 1.5; q = (rng.random() * 2, 1 if rng.random() < 0.5 else -1, rng.random())
    def local(x, y, z): u, v = x * cy_ + (y - y0) * sy, -x * sy + (y - y0) * cy_; return u, v * cl + z * sl, z * cl - v * sl
    top = lambda u: high - 1.4 * np.floor(2.4 * np.abs(np.mod(u * 0.22 + q[0], 2) - 1)) - np.maximum(0, u * q[1] - 0.5) * 0.9
    def f(x, y, z):
        u, v, w = local(x, y, z); step = np.floor((v / thick + 0.5) * 3).clip(0, 2); return np.maximum(np.maximum(np.abs(u) - wide / 2 * (1 - 0.08 * w / high), np.abs(v) - thick / 2), (w - top(u) + 1.5 * (2 - step)) * 0.8) * 0.9
    def dress(x, y, z, n):
        u, v, w = local(x, y, z); front = v > thick / 2 - 0.3; side = ~front & (np.abs(u) > wide / 2 * (1 - 0.08 * w / high) - 0.3); lay = np.mod((v / thick + 0.5) * 3, 1.0) < 0.5; g = field(u * 0.8 + 40 + 9 * seed, w * 0.55 + 40, 3.6, 482); return np.where(front, 0.55 + 1.3 * (g - 0.5) - 0.9 * (np.abs(g - 0.5) < 0.03), np.where(side, np.where(lay, -0.7, 0.9), 0.8)) - 0.7 * np.clip(1 - z / 2, 0, 1)
    w_ = int(wide * cy_ + thick + 2 * abs(sl) * high * abs(sy)) + 8; return seen(f, w_ + w_ % 2, int(wide * abs(sy) + thick + high * abs(sl)) + 8, 3, high + 4, tones, dress, fine=4, base=1.35, sun=3.6, fill=2.1, close=0.9, shade=0.5, stride=0.8)


SLATES = ramp("#0e1530", "#18264a", "#243a66", "#34548e", "#4a72b4", "#6690cc", "#8fb6e6", "#cfe6f8")


def slates(seed=0, plates=3, rx=7.0, ry=3.6, lean=0.0):
    """Leaves of slate as they have come to lie on one another, each smaller than the one under it: its light on top and along the edge to the upper left, a dark side before it, and the dark between. As a wall of slate is (slatewall.py), so that they are of the same rock."""
    rng = np.random.default_rng(seed); W, T = 20, 24; s = Sheet(W, T, W // 2, 0); up = 0
    def within(P, x, y):
        c = False
        for i in range(len(P)):
            (x0, y0), (x1, y1) = P[i], P[i - 1]
            if (y0 > y) != (y1 > y) and x < (x1 - x0) * (y - y0) / (y1 - y0) + x0: c = not c
        return c
    for k in range(plates):
        t = k / max(1, plates - 1); q = 1 - 0.42 * t + 0.10 * (rng.random() - 0.5); n = int(rng.integers(5, 8)); a = np.sort((np.arange(n) + rng.random(n) * 0.7) / n * 2 * np.pi + rng.random() * 6.28); r = 0.82 + 0.30 * rng.random(n)
        P = np.stack([np.cos(a) * rx * q * r, np.sin(a) * ry * q * r], 1); thick = int(rng.choice([2, 3, 3])) if k else 3; ox = W / 2 + (rng.random() - 0.5) * 2.2 * (k > 0) + lean * k; oy = T - 4 - ry * 0.8 - up - thick; tone = 4 + int(rng.integers(0, 2))
        on = np.array([[within(P, x + 0.5 - ox, y + 0.5 - oy) for x in range(W)] for y in range(T)])
        for x in range(W):
            ys = np.nonzero(on[:, x])[0]
            if not len(ys): continue
            for y in range(ys[-1] + 1, min(T, ys[-1] + 1 + thick)): s.rgb[y, x] = SLATES[0 if y == ys[-1] + thick else 2 if x + 0.5 < ox + rx * q * 0.15 else 1]; s.on[y, x] = True
            s.rgb[ys, x] = SLATES[tone]; s.on[ys, x] = True; s.rgb[ys[0], x] = SLATES[tone + 1 if x < ox + 1 else tone]
        for y in range(T):
            xs = np.nonzero(on[y])[0]
            if len(xs) and xs[0] < ox - 1: s.rgb[y, xs[0]] = SLATES[min(7, tone + 2)]
        if q * rx > 5 and rng.random() < 0.7:                                      # a line worn into it
            y = int(oy + rng.integers(-1, 2))
            for x in range(int(ox - 1), int(ox + rx * q * 0.6)):
                if 0 <= y < T and 0 <= x < W and on[y, x]: s.rgb[y, x] = SLATES[tone - 1]
        up += thick
    s.oy = int(np.nonzero(s.on)[0].max()) + 3; return s


INK = ramp("#1a2c48", "#1f3d5a", "#28566f", "#3b7a8c", "#62a3a8", "#9fcec5", "#e0f3e2")                          # the leaves of a fern that everybody took for a print in the stone
WINE = ramp("#34121e", "#57202c", "#83323a", "#b5523f", "#de8350", "#f7b878", "#ffe6b8")
CURL = ((".445.", "41115", "41415", "41333", "41111"), (".4455.", "411115", "414515", "413415", "411134", "41111."))


def curlfern(seed=0, tall=1.0, heads=3):
    """A fern as old as the slate: its young fronds stand rolled up like the shells round it, those that have opened hang low and pale."""
    p = Plant(40, 52, 8); j = lambda k, n: h(k, n, 700 + seed) - 0.5; s0 = -1 if seed % 2 else 1
    for k, (P, back) in enumerate(((((-0.8, 1), (-3.0, 9.0), (-6.2, 9.4), (-8.0, 3.8)), 0.1), (((0.8, 1), (3.2, 8.6), (6.4, 9.0), (8.0, 3.4)), 0.0), (((-0.5, 1), (-2.8, 5.4), (-5.0, 5.6), (-6.8, 1.4)), 0.5), (((0.5, 1), (2.6, 5.0), (5.0, 5.4), (6.6, 1.2)), 0.4))): p.leaf([(x + (0.9 * j(k, m) if m else 0), y * (0.9 + 0.1 * tall) + (1.2 * j(k, m + 5) if m else 0)) for m, (x, y) in enumerate(P)], 1, back + 0.7, 0.9, dark=0.18, comb=2.05, under=3, gap=0.8)
    at = [(0.6 * s0, 18.5 * tall, 0), (-4.6 * s0, 12.0 * tall, 1), (4.8 * s0, 9.0 * tall, 1), (-1.6 * s0, 7.4 * tall, 1)][:heads]
    for k, (x, y, small) in enumerate(at):
        rows = CURL[0 if small else 1]; side = s0 * (1 if k in (0, 2) else -1); w = len(rows[0]); x0 = x - side * (w - 1) / 2; p.leaf([(0.25 * x, 1), (0.45 * x0 + 0.2 * x, y * 0.5), (x0, y - 1)], 1 if small else 2, 0.0, 0.8, dark=0.3, pal=1, thin=0.9, gap=0.8); g = [r[::-1] for r in rows] if side < 0 else rows
        for a, row in enumerate(g):
            for b, c in enumerate(row):
                if c != ".": A, B = p.oy - int(round(y)) - len(rows) + 1 + a, p.ox + int(round(x - (w - 1) / 2)) + b; p.on[A, B] = True; p.t[A, B] = float(c); p.pal[A, B] = 1
    return p.rim().sheet(INK, WINE)


ROOT = ramp("#2a1620", "#3d2230", "#553042", "#6f4356", "#8b5c6c", "#aa7e88")


def gems(seed=0, n=5, r=3.2, tall=16, wide=6.0, tones=ROSE, lean=0.42, root=1.0, crowd=None, rock=ROOT):
    """Crystals that grew out of one root of rock: six sides to each, its point cut by six planes of unlike size, the tallest in the middle. Each plane has one tone, a pale line where two meet, and light that comes up through it from within."""
    rng = np.random.default_rng(400 + seed); C = []; deep = 0.80
    for k in range(n):
        a = 6.2832 * (k + 0.5 * (rng.random() - 0.5)) / max(1, n - 1) + rng.random() * 0.4; d = 0.0 if k == 0 else wide * (0.52 + 0.40 * rng.random()); q = 1.0 if k == 0 else 0.34 + 0.36 * rng.random(); x, y = np.cos(a) * d, np.sin(a) * d * deep
        to = np.array([lean * np.cos(a) * (k > 0) + 0.16 * (rng.random() - 0.5), 0.55 * lean * np.sin(a) * (k > 0) + 0.10 * (rng.random() - 0.5), 1.0]); C.append([x, y, to / np.linalg.norm(to), r * (1.0 if k == 0 else 0.52 + 0.26 * rng.random()), tall * q, rng.random() * 1.05, rng.random(6), rng.random(6)])
    if crowd: C = crowd(rng)
    south = max(c[1] + c[3] for c in C) + 0.8 * root; N_ = []
    for c in C:
        d = c[2]; u = np.cross(d, [0, 1, 0]); u /= np.linalg.norm(u); v = np.cross(d, u); R = c[3]; tip = 1.35 * R; S = [np.cos(c[5] + k * 1.0472) * u + np.sin(c[5] + k * 1.0472) * v for k in range(6)]; b = np.hypot(tip, R); T = [s * (tip / b) + d * (R / b) for s in S]; N_.append((np.array(S), np.array(T), 0.34 * R * c[6]))
    y0 = -south - 1.0; L_ = [(c[0] + 1.4 * (rng.random() - 0.5), c[1] + 1.2 * rng.random(), c[3] * (0.95 + 0.4 * rng.random()) + 1.0) for c in C] if root else []
    def planes(x, y, z, k):
        cx, cy, d, R, L, _, _, _ = C[k]; S, T, cut = N_[k]; q = np.stack([x - cx, y - y0 - cy, z]); w = q - L * d[:, None]; return np.concatenate([S @ q - R * 0.92, T @ w + cut[:, None]], 0)
    def each(x, y, z):
        D, K = np.full(x.shape, 99.0, F), np.zeros(x.shape, int)
        for k in range(len(C)): e = planes(x, y, z, k).max(0); m = e < D; D[m] = e[m]; K[m] = k
        return D, K
    def lumps(x, y, z):
        D = np.full(x.shape, 99.0, F)
        for (u, v, q) in L_: D = np.minimum(D, egg((x, y, z), (u, y0 + v, 0.4), (q, q * 0.84, 2.6 * root)))
        return D + 0.8 * (field(x + 40, y + z + 40, 2.4, 70 + seed) - 0.5)
    f = lambda x, y, z: np.minimum(each(x, y, z)[0] * 0.95, lumps(x, y, z) * 0.9) if root else each(x, y, z)[0] * 0.95
    def dress(x, y, z, n_):
        D, K = each(x, y, z); t = np.zeros(x.shape, F); rk = (lumps(x, y, z) < D) if root else np.zeros(x.shape, bool)
        for k in range(len(C)):
            m = K == k
            if not m.any(): continue
            p = planes(x[m], y[m], z[m], k); o = np.sort(p, 0)[::-1]; first = p.argmax(0); cx, cy, d, R, L, _, _, own = C[k]; up = np.clip(((np.stack([x[m] - cx, y[m] - y0 - cy, z[m]])).T @ d) / L, 0, 1)
            edge = (o[0] - o[1]) < 0.42; tip = first >= 6; t[m] = 0.8 * (own[first % 6] - 0.5) + np.where(tip, 1.0, 0.0) + np.where(edge, 0.9, 0.0) - np.where(tip, 0, 0.9 * (up < 0.30)) + np.where(~tip & (up > 0.55), 0.35, 0)
        return np.where(rk, 0.3 * (n_[:, 2] > 0.6), t), rk.astype(int)
    w = int(2 * max(abs(c[0]) + abs(c[2][0]) * c[4] + c[3] + 3 for c in C)); high = int(max(c[4] * c[2][2] for c in C)) + 4; back = int(max(-(c[1] - south) + c[3] + 3 - min(0, c[2][1]) * c[4] for c in C)) + 3
    s = seen(f, w + w % 2, back, 4, high, [tones, rock], dress, fine=4, base=1.15, sun=3.3, fill=1.7, close=0.9, shade=0.5, stride=0.8, steps=90); s.glow = shining(s, (0,), 3); return s


HONEY = ramp("#7a3a1c", "#b0611f", "#e2932c", "#fbc04a", "#ffe27e", "#fff6c0", "#ffffff")
SNAIL = ramp("#26324a", "#3c4f6c", "#5a7290", "#83a0b4", "#b4ccd2", "#e2f0ea")


def lampsnail(step=0):
    """What crawls in the slate still: a snail with a shell like those in the stone, and light in it."""
    rows = ("...ooeeo........", "..oeffffeo......", ".oefgooffeo.a.a.", ".ofgofffofo.b.b.", ".ofgofoofoo.cbc.", ".oeffofgffobccc.", "..oeffffeobccdc.", ".bbooeeoobccddcb", "abccccddddddddcb", ".aabbbbccccbbbba")
    if step % 2: rows = rows[:-2] + (".abcccdddddddccb", "..aabbbccccbbba.")
    w, tall = 20, 16; s, g = Sheet(w, tall, 9, 13), Sheet(w, tall, 9, 13); c = {**dict(zip("abcd", SNAIL[1:5])), "o": HONEY[1], "e": HONEY[2], "f": HONEY[3], "g": HONEY[5]}
    for j, r in enumerate(rows):
        for i, ch in enumerate(r):
            if ch == ".": continue
            for q in ((s, g) if ch in "oefg" else (s,)): q.rgb[13 - len(rows) + 1 + j, i + 1] = c[ch]; q.on[13 - len(rows) + 1 + j, i + 1] = True
    s.glow = g; return s


# ------------------------------------------------------------------------------------------------------------ the stone forest: trees that turned to stone before there was anybody to see it

BARKSTONE = ramp("#1f2434", "#2f3548", "#454a60", "#61647c", "#83849a", "#a9a8b8", "#d3cfd6", "#f3eee8")                  # what was bark
WOODSTONE = [ramp("#4a2430", "#7a3638", "#ab4f3e", "#d97c4c", "#f3ae6c", "#fcdca4", "#fff6e0"), ramp("#54382a", "#85603c", "#b68c52", "#dcb878", "#f2dba8", "#fdf2d4", "#ffffff"), ramp("#3a3050", "#5a4a76", "#8470a2", "#b09cc8", "#d6c8e2", "#f0e8f2", "#ffffff")]     # what was wood: red, straw, violet, ring in ring


def ringed(q, a, r, seed, big=True):
    """The end of a trunk that turned to stone: which of its colours lies at a place so far from its heart, and how light it is."""
    w = q / r + 0.10 * np.sin(3 * a + seed) + 0.06 * np.sin(7 * a + 2 * seed); k = np.floor(w * (5.2 if big else 3.6) + 0.35 * h(seed, 1, 561)); m = h_(k + 3, 562 + seed); return np.where(m < 0.45, 0, np.where(m < 0.78, 1, 2)), np.where(np.mod(w * (10.4 if big else 7.2), 1.0) < 0.28, -0.9, 0.25), w


def stonetrunk(seed=0, r=8.0, high=30, lean=(0.05, 0.0), roots=5, stubs=2, cut=0.22):
    """What is left standing of a tree of stone: its roots over the floor, its bark in deep furrows, and where it broke off, ring in ring in all the colours stone can take."""
    rng = np.random.default_rng(580 + seed); y0 = -r * 0.86 - 4.5; ax = lambda z: (lean[0] * z + 1.1 * np.sin(z * 0.09 + seed), y0 + lean[1] * z); N_ = np.array([cut * (rng.random() - 0.7), cut * (0.5 + rng.random()), 1.0]); N_ /= np.linalg.norm(N_); top = np.array([ax(high)[0], ax(high)[1], high]); L = []
    for k in range(roots): a = 6.2832 * (k + 0.5 * rng.random()) / roots + 0.4; d = r * (1.35 + 0.45 * rng.random()); L.append([(np.cos(a) * r * 0.5, y0 + np.sin(a) * r * 0.42, 6.0, r * 0.42), (np.cos(a) * r * 0.95, y0 + np.sin(a) * r * 0.8, 2.6, r * 0.30), (np.cos(a + 0.2) * d, y0 + np.sin(a + 0.2) * d * 0.82, 0.2, r * 0.14)])
    for k in range(stubs): a = rng.random() * 6.28; z = high * (0.50 + 0.30 * rng.random()); x, y = ax(z); L.append([(x, y, z, r * 0.34), (x + np.cos(a) * r * 1.0, y + np.sin(a) * r * 0.7, z + r * 0.45, r * 0.26), (x + np.cos(a) * r * 1.45, y + np.sin(a) * r * 1.0, z + r * 0.95, r * 0.20)])
    def parts(x, y, z): c, e = ax(z); u, v = x - c, (y - e) / 0.86; a = np.arctan2(v, u) + 0.012 * z; q = np.hypot(u, v); R = r * (0.80 + 0.12 * np.exp(-z / 7.0) + 0.05 * np.sin(z * 0.17 + seed)) * (1 + 0.05 * np.cos(9 * a + 1.3 * np.sin(z * 0.13)) + 0.04 * np.cos(5 * a + 2)); return q, a, (q - R) * 0.86, R
    face = lambda x, y, z: N_[0] * (x - top[0]) + N_[1] * (y - top[1]) + N_[2] * (z - top[2])
    def f(x, y, z):
        q, a, d, R = parts(x, y, z); d = np.maximum(d, face(x, y, z) + 0.9 * (field(x * 1.2 + 40, y * 1.2 + 40, 2.6, 563 + seed) - 0.5) * (q > R * 0.62))
        for P in L: d = join(d, limbs((x, y, z), P, 1.5), 2.2)
        return d
    def dress(x, y, z, n):
        q, a, d, R = parts(x, y, z); end = (face(x, y, z) > -1.3) & (n[:, 2] > 0.55) & (q < R * 1.02); w, t, u = ringed(q, a, R, seed, r > 7); bark = np.cos(9 * a + 1.3 * np.sin(z * 0.13)); g = np.where(bark < -0.45, -1.0, np.where(bark > 0.6, 0.45, 0)) - 0.6 * (np.mod(z + 3 * np.floor(a * 3) + 7 * seed, 11) < 1.0); rim = end & (u > 0.90); return np.where(end, np.where(rim, 0.3, 1.3 * t - 1.9), g - 0.5 * np.clip(1 - z / 2, 0, 1)), np.where(end & ~rim, 1 + w, 0)
    s = seen(f, int(4.4 * r + 2 * abs(lean[0]) * high) // 2 * 2 + 4, int(3.0 * r) + 6, int(0.9 * r) + 4, high + int(r) + 3, [BARKSTONE, *WOODSTONE], dress, fine=3, base=1.25, sun=3.3, fill=1.6, close=1.1, shade=0.45, stride=0.7, steps=110); s.glow = None; return s


LEAVES = ((".ab.", "abbc", ".bc."), ("ab..", ".bbc", "..c."), ("..ba", "cbb.", ".c.."), (".a.", "abc", ".bc", "..c"), ("abb.", ".bcc"))


def stonetree(seed=0, r=7.4, high=46, wide=1.0, leaves=70, bare=0.0):
    """One that still has its boughs, and leaves of opal on them: they never fell, for they had turned to stone too."""
    rng = np.random.default_rng(640 + seed); y0 = -r * 0.86 - 4.5; sway = lambda z: 2.2 * np.sin(z * 0.06 + seed); L, ends = [], []
    for k in range(6): a = 6.2832 * (k + 0.5 * rng.random()) / 6 + 0.3; d = r * (1.5 + 0.5 * rng.random()); L.append(([(np.cos(a) * r * 0.5, y0 + np.sin(a) * r * 0.42, 7.0, r * 0.42), (np.cos(a) * r * 1.0, y0 + np.sin(a) * r * 0.84, 2.8, r * 0.30), (np.cos(a + 0.2) * d, y0 + np.sin(a + 0.2) * d * 0.82, 0.2, r * 0.13)], 2.4))
    L.append(([(0, y0, 0, r * 0.95), (sway(14), y0, 14, r * 0.74), (sway(28), y0, 28, r * 0.66), (sway(high * 0.8), y0 - 1, high * 0.8, r * 0.56)], 2.0)); n = 6
    for k in range(n):
        a = -1.57 + 6.2832 * (k + 0.35 * (rng.random() - 0.5)) / n + 0.3; z = high * (0.52 + 0.30 * k / n); out = (17 + 9 * rng.random()) * wide; b = [(sway(z), y0, z, r * 0.46), (sway(z) + np.cos(a) * out * 0.45, y0 + np.sin(a) * out * 0.30, z + 8, r * 0.34), (sway(z) + np.cos(a + 0.2) * out, y0 + np.sin(a + 0.2) * out * 0.62, z + 17 + 5 * rng.random(), r * 0.20)]; L.append((b, 1.6))
        for j in range(4):
            u = 0.45 + 0.55 * (j + rng.random()) / 4; P0, P1 = (b[1], b[2]) if u > 0.6 else (b[0], b[1]); v = np.clip((u - 0.6) / 0.4 if u > 0.6 else u / 0.6, 0, 1); q = [P0[i] + (P1[i] - P0[i]) * v for i in range(3)]; c = a + (rng.random() - 0.5) * 2.6; e = (6 + 6 * rng.random()) * wide; tip = (q[0] + np.cos(c) * e, q[1] + np.sin(c) * e * 0.7, q[2] + 3 + 6 * rng.random()); L.append(([(*q, r * 0.17), (*tip, r * 0.09)], 0.8)); ends += [tip] + [tuple(q[i] + (tip[i] - q[i]) * w for i in range(3)) for w in (0.35, 0.7)]
        ends += [b[2][:3]] * 2
    def f(x, y, z):
        d = None
        for P, k in L: g = limbs((x, y, z), P, 1.4) if len(P) > 2 else limb((x, y, z), P[0], P[1]); d = g if d is None else join(d, g, k)
        return np.maximum(d, -z)
    def dress(x, y, z, n): a = np.arctan2(y - y0, x - sway(z)); bark = np.cos(9 * a + 1.3 * np.sin(z * 0.13)); near = np.hypot(x - sway(z), y - y0) < r * 1.6; return np.where(near & (bark < -0.45), -0.9, np.where(near & (bark > 0.6), 0.4, 0)) - 0.5 * np.clip(1 - z / 2, 0, 1)
    W = int(2 * 40 * wide) + 8; s = seen(f, W, int(40 * wide), int(0.9 * r) + 6, high + 34, [BARKSTONE], dress, fine=3, base=1.2, sun=3.2, fill=1.6, close=0.9, shade=0.5, stride=0.8, steps=130, least=0.34); g = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); pick = np.random.default_rng(650 + seed); order = []
    for k in range(leaves): e = ends[int(pick.random() * len(ends))]; order.append((e[0] + 7 * (pick.random() - 0.5), e[1] + 5 * (pick.random() - 0.5), e[2] - 3 * pick.random() + 1, pick.random(), pick.random(), pick.random()))
    for (x, y, z, p, q, w) in sorted(order, key=lambda o: o[1]):
        rows = LEAVES[int(p * len(LEAVES))]; ramp_ = OPAL[0 if q < 0.5 else 1 if q < 0.8 else 2]; X, Y = int(round(x)) + s.ox, int(round(y - z)) + s.oy; lift = 1 if w > 0.6 else 0
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                if ch != "." and 0 <= Y + j < s.on.shape[0] and 0 <= X + i - 2 < s.on.shape[1]:
                    c = ramp_[{"a": 4, "b": 3, "c": 1}[ch] + lift]
                    for o in (s, g): o.rgb[Y + j, X + i - 2] = c; o.on[Y + j, X + i - 2] = True
    s.glow = g; return s


def stonedrum(seed=0, r=6.0, long=13, way=0.9):
    """A length of such a trunk, fallen and broken clean across as stone breaks, one end toward us."""
    c, s_ = np.cos(way), np.sin(way); y0 = -r * 0.5 - long * 0.5 * abs(s_) * 0.86 - 1.5; zc = r * 0.80
    def parts(x, y, z): u, v = x, (y - y0) / 0.86; along = u * c + v * s_; out = -u * s_ + v * c; w = z - zc; q = np.hypot(out, w); a = np.arctan2(w, out); R = r * (0.93 + 0.05 * np.cos(9 * a) + 0.04 * np.cos(4 * a + seed)); return along, q, a, R
    def f(x, y, z): along, q, a, R = parts(x, y, z); return np.maximum(np.maximum((q - R) * 0.9, np.abs(along) - long / 2), -z)
    def dress(x, y, z, n): along, q, a, R = parts(x, y, z); end = np.abs(along) > long / 2 - 0.35; w, t, u = ringed(q, a, R, seed + 5, r > 7); bark = np.cos(9 * a + 0.4 * np.sin(along * 0.5)); rim = end & (u > 0.90); return np.where(end, np.where(rim, 0.3, t + 0.3), np.where(bark < -0.45, -0.9, np.where(bark > 0.6, 0.4, 0)) - 0.7 * (np.abs(np.mod(along + 3.1, 6.2) - 3.1) < 0.4)) - 0.5 * np.clip(1 - z / 1.6, 0, 1), np.where(end & ~rim, 1 + w, 0)
    w = int(2 * (long / 2 * abs(c) + r * abs(s_) + r * 0.4)) + 6; s = seen(f, w + w % 2, int(-y0 + long * 0.45 * abs(s_) + r) + 4, 3, int(2 * r) + 3, [BARKSTONE, *WOODSTONE], dress, fine=4, base=1.25, sun=3.2, fill=1.8, close=0.9, shade=0.5, stride=0.75); s.glow = None; return s


AGATE = ramp("#5d3a4e", "#8a5a6a", "#b98a90", "#e2bdb6", "#f8e6da", "#fffaf0")


RIND = ramp("#3a2c36", "#574450", "#77606a", "#988088", "#baa4a8", "#dac8c8")


def geode(seed=0, r=7.0, tones=VIOLET, open_=0.62, rock=RIND, lump=1.1, face=(-0.16, 0.66, 0.74)):
    """A round stone with a hole broken in it: a dull rind all round, a pale line of agate where it broke, and in its hollow points of crystal, crowded, that catch the light. `open_`: how broad the hole is, as an angle from its middle in quarters of a turn; none, and it is one more round stone."""
    rng = np.random.default_rng(520 + seed); y0 = -r * 0.78 - 1.0; zc = r * 0.62; N_ = np.array(face, F); N_ /= np.linalg.norm(N_); U_ = np.cross(N_, [0, 0, 1.0]); U_ /= np.linalg.norm(U_); V_ = np.cross(N_, U_); P = []
    for k in range(40):                                                                                              # points of crystal all over the hollow, each toward its middle
        a, b = k * 2.39996 + 0.5 * rng.random(), np.arccos(-1 + 1.25 * (k + 0.5) / 40); d = np.sin(b) * np.cos(a) * U_ + np.sin(b) * np.sin(a) * V_ + np.cos(b) * N_; P.append((d, r * (0.20 + 0.26 * rng.random()), rng.random(6), rng.random() * 1.05))
    def place(x, y, z): return np.stack([x, (y - y0) / 0.78, (z - zc) / 0.80])
    def shell(x, y, z): q = place(x, y, z); d = np.sqrt((q ** 2).sum(0)) + 1e-6; n = field(x * 0.9 + 50 + 9 * seed, y + z + 50, 4.2, 521) - 0.5; edge = field(np.arctan2(V_ @ q, U_ @ q) * 2.4 + 30, np.full(x.shape, 30.0 + seed * 7), 1.0, 524) - 0.5; return d, d - r + lump * n, ((N_ @ q) / d - np.cos((open_ + 0.26 * edge) * 1.5708)) * r
    def points(x, y, z):
        q = place(x, y, z); D, K = np.full(x.shape, 99.0, F), np.zeros(x.shape, F)
        for k, (d, long, own, tw) in enumerate(P):
            u = np.cross(d, [0.3, 0.5, 0.81]); u /= np.linalg.norm(u); v = np.cross(d, u); tip = d * (r * 0.82 - long); g = q - tip[:, None]; e = np.stack([((np.cos(tw + j * 2.0944) * u + np.sin(tw + j * 2.0944) * v) @ g) * 0.86 - (d @ g) * 0.50 for j in range(3)]); o = e.max(0); m = o < D; D[m] = o[m]; K[m] = (own[e.argmax(0)] + 0.7 * own[5])[m]
        return D, K
    def f(x, y, z):
        d, o, c = shell(x, y, z); rind = np.maximum(np.maximum(o, c), r * 0.80 - d) if open_ else o
        return np.maximum((np.minimum(rind, np.maximum(points(x, y, z)[0], o + 0.9)) if open_ else rind) * 0.80, -z)
    def dress(x, y, z, n):
        d, o, c = shell(x, y, z); g = 0.5 * (field(x * 0.9 + 20, y + z + 20, 3.0, 522 + seed) - 0.5)
        if not open_: return g, 2
        D, own = points(x, y, z); inn = np.maximum(D, o + 0.9) < np.maximum(np.maximum(o, c), r * 0.80 - d); lip = ~inn & (c > -0.45) & (d < r * 0.93); k = np.where(inn, 0, np.where(lip, 1, 2)); return np.where(inn, 3.4 * (own - 0.74) - 1.7 * np.clip(0.78 - d / r, 0, 1) + 1.6 * (own > 1.22), np.where(lip, 0.3, g)), k
    s = seen(f, int(2 * r) // 2 * 2 + 8, int(2 * r * 0.9 + 4), 3, int(2 * r) + 3, [tones, AGATE, rock], dress, fine=4, base=1.45, sun=3.0, fill=1.6, close=0.4, shade=0.65, stride=0.55, steps=140); s.glow = shining(s, (0,), 3); return s


def h2(a, b, seed): x = (np.asarray(a).astype(np.int64) * 374761393 + np.asarray(b).astype(np.int64) * 668265263 + seed * 2147483647 + 12345) & 0xffffffff; x = ((x ^ (x >> 13)) * 1274126177) & 0xffffffff; x = x ^ (x >> 16); return (x & 0xffff).astype(F) / 65536.0


SATIN = ramp("#6d5570", "#92758e", "#b799aa", "#d8bfc4", "#eeddd8", "#fbf3e8", "#ffffff")


def stoneflower(seed=0, big=0.85, n=6, heart=ROSE):
    """A flower of stone: satin petals that came out of the rock a hair's breadth in a hundred years, and curled over as they came; in its heart a point of crystal."""
    g = Bloom(48, 46, 14); b = big; a0 = 6.28 * h(seed, 1, 541)
    for (m, long, wide, rise, fall, light, turn) in ((n, 12.6, 6.4, 0.62, -0.42, -1.7, 1.1), (n - 1, 10.4, 5.6, 1.02, -0.20, -0.7, 1.1), (max(3, n - 3), 7.0, 4.4, 1.30, 0.35, 0.3, 1.0)):
        for k in range(m): a = a0 + 6.2832 * (k + 0.24 * (h(k, m, 542 + seed) - 0.5)) / m + 0.55 * (m == n - 1); g.petal(a, long * b * (0.92 + 0.16 * h(k, m, 543 + seed)), wide * b, rise, fall, (0, 0, 0.8), "oval", 0.40, 0, light + 0.5 * (h(k, m, 544 + seed) - 0.5), along=1.5, rib=-0.8, inner=6.0 * b, turn=turn)
    g.ball(0, 0, 5.0 * b, 2.0 * b, 1, 0.6); s = g.sheet(SATIN, heart); s.cast = None; q = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); q.on[:] = s.on & (g.pal == 1); q.rgb[:] = s.rgb; s.glow = q; return s


def wallgems(seed=0, tones=ROSE, n=5, tall=13, r=2.6, rock=ROOT):
    """Crystals that grew out of the front of a block, toward whoever stands before it and up over its edge. Its origin is the wall's foot, in the middle of the block."""
    def crowd(rng):
        C = [[0.4, 0.0, np.array([0.08, 0.34, 1.0]) / np.linalg.norm([0.08, 0.34, 1.0]), r, tall, 0.3, rng.random(6), rng.random(6)]]
        for k in range(n - 1): a = -1.15 + 2.3 * (k + 0.3 + 0.4 * rng.random()) / max(1, n - 1); q = np.array([a * 0.95, 0.30 + 0.35 * rng.random(), 0.9]); C.append([a * 3.4, 0.6 + 0.5 * rng.random(), q / np.linalg.norm(q), r * (0.55 + 0.25 * rng.random()), tall * (0.42 + 0.30 * rng.random()), rng.random() * 1.05, rng.random(6), rng.random(6)])
        return C
    return gems(700 + seed, tones=tones, crowd=crowd, root=0.9, rock=rock)


def gembug(tones=ROSE, step=0):
    """A beetle no longer than a thumb that has cut itself a coat out of what it lives among."""
    rows = ("....ghh...m.", "..efgghg..m.", ".defffghf.lm", ".ddeeffeemll", "lcddeeddclm.", ".l.ll.ll.l.."); rows = rows if step % 2 == 0 else rows[:-1] + ("..ll.ll.ll..",); w, tall = 16, 10; s, g = Sheet(w, tall, 7, 8), Sheet(w, tall, 7, 8); c = {"l": ROOT[3], "m": ROOT[5], "c": ROOT[2], "d": tones[1], "e": tones[2], "f": tones[3], "g": tones[4], "h": tones[6]}
    for j, r in enumerate(rows):
        for i, ch in enumerate(r):
            if ch == ".": continue
            for q in ((s, g) if ch in "fgh" else (s,)): q.rgb[8 - len(rows) + 1 + j, i + 1] = c[ch]; q.on[8 - len(rows) + 1 + j, i + 1] = True
    s.glow = g; return s


# ------------------------------------------------------------------------------------------------------------ looking at them

SETS = {}


def sheet(rows, back=(77, 107, 110), scale=5, wide=330):
    """Things in rows on a plain ground, each with its shadow, large."""
    H = sum(r[0] for r in rows) + 6; im = np.zeros((H, wide, 3), F); im[:] = back; y = 0
    for (tall, things, bg) in rows:
        y += tall; im[y - tall:y + 6] = bg; x = 6
        for s in things:
            w = s.on.shape[1]; x += s.ox
            hh, ww = s.on.shape; g = np.zeros((H, wide), bool)
            for r_, c_ in zip(*np.nonzero(s.on)):
                z = s.oy - r_
                if z >= 0: v, u = y - 3 + int(0.32 * z) - 0, x - s.ox + c_ + int(0.6 * z)
                else: v, u = y - 3 - z, x - s.ox + c_
                if 0 <= v < H and 0 <= u < wide: g[v, u] = True
            im[g] *= 0.72; a, b = np.nonzero(s.on); v, u = a - s.oy + y - 3, b - s.ox + x; ok = (v >= 0) & (v < H) & (u >= 0) & (u < wide); im[v[ok], u[ok]] = s.rgb[a[ok], b[ok]]; x += w - s.ox + 3
    return cv2.resize(np.clip(im, 0, 255).astype(np.uint8), None, fx=scale, fy=scale, interpolation=cv2.INTER_NEAREST)


if __name__ == "__main__":
    from PIL import Image
    from wonderkit import sprite
    me = sprite("sprites/explorer-South-0.*.png")
    A = [me, dripfern(0), dripfern(1, 0.9), dripfern(2, 1.1), drip(0, 5.4, 20), drip(1, 4.6, 14), drip(2, 3.6, 9, 4), drip(3, 5.0, 22, 4, 1.0, (5.0, 1.6, 3.4, 11)), drip(4, 6.4, 12, 6, 1.0, None, 0.5), nest(0, 6.2, 4), nest(1, 6.8, 6), nest(2, 5.0, 3), nest(3, 5.6, 1)]
    S = [me, coil(0), coil(1, 7.0, PALE, 2.1), coil(2, 8.6, SHELL, opal=0.8), coil(3, 6.6, SHELL, 1.9, 0.9), coil(4, 8.0, PALE, opal=1.3), slab(0), slab(4, 8, 3.8, 11, 0.4, -0.5), curlfern(0), curlfern(1, 0.85, 4), curlfern(2, 1.1, 3)]
    B = [me, gems(0, 5, 3.4, 18, 6.4, ROSE), gems(1, 6, 3.6, 16, 6.8, VIOLET), gems(2, 4, 3.0, 13, 5.4, AQUA), gems(3, 5, 3.4, 17, 6.6, GOLD), geode(0), geode(1, 6.0, AQUA), geode(2, 5.4, ROSE, 1.5), stoneflower(0), stoneflower(1, 0.7, 6), stoneflower(2, 0.9, 8)]
    Image.fromarray(sheet([(34, A, (77, 107, 110)), (34, S, (70, 84, 106)), (34, B, (74, 42, 62))])).save(sys.argv[1])
