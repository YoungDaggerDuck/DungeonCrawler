# Gems in deeprock (milestone 27, decision 0203), as the owner approved them on 29 December 2026: "Crystals in deeprock can look much better, more varied, more lodged in and 3d almost"; of the first, "maybe ... a bit over the top? Can we tune down a
# little? ... nudged in, semi 3d ... a tad smaller?"; of these, "This is really good!"
#
# Each kind grows as it does: ruby in thick columns with flat ends, topaz in chisels, emerald in long beams that cross, aquamarine in thin pipes, sapphire in spindles, amethyst in points side by side, moonstone in eight faces. A crystal is what lies between its sides, looked at
# exactly from the height the game looks from, one flat tone a side, a line of light where two meet; it grows out of a piece that broke out of the rock, whose brim hides its foot. Of each kind there are four pictures of a few small ones, some of them on the block's top, and two of
# one cluster. export_gems.py writes them out.
#
#   python3 -W ignore tools/mockups/gemrock.py out.png

import sys

import numpy as np

F = np.float64
def R(*h): return np.array([[int(q[i:i + 2], 16) for i in (1, 3, 5)] for q in " ".join(h).split()], F)
def unit(v): v = np.array(v, F); return v / np.linalg.norm(v)
SUN = unit((-0.50, 0.30, 0.82)); SKY = unit((0.20, 0.75, 0.55))
ROCK = [R("#1b0e1c #291528 #3a1c34 #4c2641 #623250 #7e4562 #a06077 #c78a98")]
HOLE = R("#0b050e #130917 #1c0e1f #281328 #371a33 #4a2440 #623250 #7e4562")
GEM = dict(
    ruby=R("#420a26 #6c0c30 #9a1138 #c81f42 #e83c50 #fb7070 #ffab9c #ffe8de"),
    topaz=R("#5c2a0c #8c4a10 #bd7216 #e59c22 #fac846 #ffe382 #fff5c2 #ffffff"),
    emerald=R("#08332a #0c5239 #12784d #23a463 #48cb7c #86eaa0 #c6fac8 #f4fff0"),
    aquamarine=R("#0e3650 #145a76 #1c849b #35b2be #68d7d6 #a6f1e6 #dcfff6 #ffffff"),
    sapphire=R("#111a5c #1b2c8c #2a49ba #4270e4 #6c9afa #a2c4ff #d6e8ff #ffffff"),
    amethyst=R("#2a0f58 #431a84 #6229b4 #8546dc #aa70f6 #cfa2ff #ecd4ff #ffffff"),
    moonstone=R("#24377e #3a5cb8 #6190e6 #8fc0fc #bce2ff #e2f6ff #ffffff #ffffff"),
    calcite=R("#6d5b68 #927e88 #b8a4a9 #d8c7c6 #efe3dc #fffaf2 #ffffff #ffffff"))


class Solid:
    """A convex thing: its sides (which way each looks, how far out it lies), a tone's shift of each."""
    def __init__(c, stuff, at, N, D, own=None): c.stuff, c.at, c.N, c.D = stuff, np.array(at, F), np.array(N, F), np.array(D, F); c.own = np.zeros(len(D)) if own is None else np.array(own, F)
    def enter(c, X, Y):
        """Along each look, (x, row + z, z) from on high: where it goes in (z), through which side, and where it comes out and through which."""
        e = c.N @ np.array([0, 1.0, 1.0]); o = c.N[:, 0][:, None] * (X - c.at[0]) + c.N[:, 1][:, None] * (Y - c.at[1]) - c.N[:, 2][:, None] * c.at[2] - c.D[:, None]          # n.p - D at z = 0
        hi, lo = np.full(X.shape, 1e9), np.full(X.shape, -1e9); a, b = np.zeros(X.shape, int), np.zeros(X.shape, int); ok = np.ones(X.shape, bool)
        for k in range(len(c.D)):
            if abs(e[k]) < 1e-9: ok &= o[k] <= 0; continue
            z = -o[k] / e[k]
            if e[k] > 0: m = z < hi; hi = np.where(m, z, hi); a = np.where(m, k, a)
            else: m = z > lo; lo = np.where(m, z, lo); b = np.where(m, k, b)
        return ok & (hi > lo + 1e-6), hi, a, lo, b


def crystal(stuff, at, to, r, long, sides=6, end="point", turn=0.0, tip=1.5, wide=1.0, seed=0, vary=0.0, low=False):
    rng = np.random.default_rng(seed); d = unit(to); u = unit(np.cross(d, (0.13, 1.0, 0.21))); v = np.cross(d, u); N_, D_ = [], []; S = []
    for k in range(sides): a = turn + 2 * np.pi * k / sides; s = unit(np.cos(a) * u + np.sin(a) * v); S.append(s); N_.append(s); D_.append(r * (1 + vary * (rng.random() - 0.5)) * (wide if abs(np.cos(a)) > 0.8 else 1))
    if end == "flat":
        N_.append(d); D_.append(long)
        if low: N_ += [unit(s + 1.0 * d) for s in S]; D_ += [unit(s + 1.0 * d) @ (s * r * 0.78 + d * long) for s in S]
    elif end == "chisel":
        for s in (u, -u): n = unit(s + d / tip); N_.append(n); D_.append(n @ (d * long))
        for s in (v, -v): n = unit(s + 0.42 * d); N_.append(n); D_.append(n @ (d * (long - 0.6) + 0.62 * r * s))
    else:
        for s in S: n = unit(s + d / tip); N_.append(n); D_.append(n @ (d * (long + vary * r * (rng.random() - 0.5) * 2)))
    if end == "double":
        for s in S: n = unit(s - d / tip); N_.append(n); D_.append(0.0)
    else: N_.append(-d); D_.append(0.5)
    return Solid(stuff, at, N_, D_)


def octa(stuff, at, r, turn=0.6, to=(0, 0, 1.0), long=1.0):
    d = unit(to); u = unit(np.cross(d, (0.13, 1.0, 0.21))); v = np.cross(d, u); N_ = []
    for k in range(4):
        q = np.cos(turn + np.pi / 2 * k) * u + np.sin(turn + np.pi / 2 * k) * v; N_ += [unit(q + 0.72 / long * d), unit(q - 0.72 / long * d)]
    return Solid(stuff, at, N_, np.full(8, r * 0.80))


def cut(at, half, seed=0, sides=14, rough=0.22):
    """A piece broken out of the rock."""
    rng = np.random.default_rng(900 + seed); N_, D_ = [], []
    for k in range(sides):
        th = 2.39996 * k + 0.6 * rng.random(); ph = np.arccos(1 - 2 * (k + 0.5) / sides); n = np.array([np.sin(ph) * np.cos(th), np.sin(ph) * np.sin(th), np.cos(ph)]) / np.array(half, F); L = np.linalg.norm(n); N_.append(n / L); D_.append((0.80 + rough * rng.random()) / L)
    return Solid("rock", at, N_, D_)


def chip(at, r, seed):
    rng = np.random.default_rng(seed); N_ = []
    for k in range(10): th, ph = 2.39996 * k + 0.9 * rng.random(), np.arccos(1 - 2 * (k + 0.5) / 10); N_.append(np.array([np.sin(ph) * np.cos(th), np.sin(ph) * np.sin(th), np.cos(ph)]))
    return Solid("rock", at, N_, r * (0.8 + 0.4 * rng.random(10)))


def tone_of(n, base=0.75, sun=3.2, sky=1.35): return base + sun * np.maximum(n @ SUN, 0) + sky * np.maximum(n @ SKY, 0)


def drawn(things, cuts, w=32, top=10, front=18, up=12, low=4, face=2.0, lid=5.0, rock=None, hole=None, ramps=None, tint=1.0, line=1.0, after=None):
    """The picture of a block's front and top with pieces broken out of it and what grew there: (rgb, which: 0 nothing, 1 the block as it was, 2 what is broken, 3 rock chips, 4 up a crystal). The rock's
    tones, the hollow's, and those of what grew, if they are others than deeprock's and the gems' (orewall.py); how much of its own colour that throws on the rock round it; how much lighter the edge between two sides is; and what is to be done to its picture last."""
    rock, hole, ramps = ROCK[0] if rock is None else rock, HOLE if hole is None else hole, ramps or GEM
    H = up + top + front + low; r, xs = np.mgrid[0:H, 0:w].astype(F); X = (xs + 0.5 - w / 2).ravel(); Y = (r + 0.5 - (up + top + front)).ravel(); n = len(X); Z = np.full(n, -1e9); who = np.zeros(n, int); T = np.zeros(n); rgb = np.zeros((n, 3)); face_ = np.full(n, -1); near2 = np.full(n, -1e9)
    # the block: its front at y = 0, its top at z = front
    fr = (Y <= 0) & (-Y <= front); z = np.where(fr, -Y, front); tp = (Y < -front) & (Y + front > -top); on = fr | tp; Z = np.where(on, z, Z); who = np.where(on, 1, 0); T = np.where(fr, face, lid); normal = None
    pts = np.stack([X, np.where(fr, 0.0, Y + front), z])
    for _ in range(3):
        for c in cuts:
            P = np.stack([X, Y + Z, Z]); inn = on & ((c.N @ (P - c.at[:, None]) - c.D[:, None]).max(0) < -1e-6)
            if not inn.any(): continue
            ok, hi, a, lo, b = c.enter(X, Y); m = inn & ok; Z = np.where(m, lo, Z); k = -c.N[b]; t = tone_of(k, 0.2, 2.4, 1.2); deep = np.clip(-(Y + Z) / 6.0, 0, 1); T = np.where(m, t - 1.5 * deep, T); who = np.where(m, 2, who); face_ = np.where(m, 100 + b, face_)
    rockZ = Z.copy()
    for q, c in enumerate(things):
        ok, hi, a, lo, b = c.enter(X, Y); m = ok & (hi > Z) & (hi > 0); near2 = np.where(m, Z, np.where(ok, np.maximum(near2, hi), near2)); Z = np.where(m, hi, Z); T = np.where(m, tone_of(c.N[a]) + c.own[a], T); who = np.where(m, 3 if c.stuff == "rock" else 4 + q, who); face_ = np.where(m, a, face_)
    G = lambda v: v.reshape(H, w)
    who, T, face_, Z = G(who), G(T), G(face_), G(Z)
    # where two sides of one crystal meet there is a line of light, on the side that is the darker; and where one crystal stands before another it throws a shade on it
    W = np.pad(who, 1); Q = np.pad(face_, 1, constant_values=-9); TT = np.pad(T, 1); E = np.zeros(who.shape); L = np.zeros(who.shape)
    for dy, dx, g in ((0, 1, 1.0), (1, 0, 1.0), (0, -1, 0.0), (-1, 0, 0.0)):
        same = (W[1 + dy:H + 1 + dy, 1 + dx:w + 1 + dx] == who) & (who >= 4); other = Q[1 + dy:H + 1 + dy, 1 + dx:w + 1 + dx] != face_; E = np.where(same & other & (g > 0) & (T >= TT[1 + dy:H + 1 + dy, 1 + dx:w + 1 + dx]), 1.0, E)
    for dy, dx, k in ((0, -1, 1.0), (-1, 0, 0.6), (0, 1, 0.5)):
        o = W[1 + dy:H + 1 + dy, 1 + dx:w + 1 + dx]; zz = np.pad(Z, 1, constant_values=-1e9)[1 + dy:H + 1 + dy, 1 + dx:w + 1 + dx]; L = np.where((who >= 2) & (o >= 3) & (o != who) & (zz > Z + 0.8), np.maximum(L, k), L)
    T = T + line * E - 1.3 * L
    # the brim of what is broken: a pale line along its foot and its left, where the light falls in
    br = who == 2; B = np.pad(br, 1); below = B[0:H, 1:w + 1] & (who == 1); left = B[1:H + 1, 0:w] & (who == 1); right = B[1:H + 1, 2:w + 2] & (who == 1); above = B[2:H + 2, 1:w + 1] & (who == 1)
    T = np.where(below, 5.6, np.where(left, 4.4, np.where(right & ~below, 3.0, np.where(above, 1.2, T)))); rim = below | left | right | above
    K = np.round(T).astype(int); out = np.zeros((H, w, 3)); on = who > 0
    for y_, x_ in np.argwhere(on):
        g = who[y_, x_]; ramp = rock if g in (1, 3) else hole if g == 2 else ramps[things[g - 4].of[face_[y_, x_]] if getattr(things[g - 4], "of", None) else things[g - 4].stuff]; out[y_, x_] = ramp[int(np.clip(K[y_, x_], 0, len(ramp) - 1))]
    # what stands in there lights it a little, in its own colour
    own = np.where(who >= 4, who, 0); far = np.where(who >= 4, 0, 99); best = own.copy()
    for step in range(1, 5):
        for dy, dx in ((0, 1), (1, 0), (0, -1), (-1, 0)):
            a = np.roll(np.roll(far, dy, 0), dx, 1); b = np.roll(np.roll(best, dy, 0), dx, 1); m = (a == step - 1) & (far > step); far = np.where(m, step, far); best = np.where(m, b, best)
    for y_, x_ in np.argwhere((far >= 1) & (far <= 4) & (who > 0) & ((who == 2) | rim | (who == 3))):
        g = ramps[things[best[y_, x_] - 4].stuff]; k = tint * (0.42, 0.30, 0.20, 0.10)[far[y_, x_] - 1]; out[y_, x_] = out[y_, x_] * (1 - k) + g[2 if not rim[y_, x_] else 4] * k
    if after: after(out, who, face_, K)
    return out, np.where(rim, 2, who), up + top + front


def C(*a, **k):
    t = crystal(*a, **k); t.way = unit(a[2]); t.how, t.kw = a, k; return t


def few(gem, seed, places):
    """Small ones, each lodged in a crack of its own whose brim hides a part of it: (across, how high up the front, or 18 and how far back on the top; how large)."""
    rng = np.random.default_rng(50 + seed); T_, H_ = [], []
    for k, (x, z, q, *back) in enumerate(places):
        top = bool(back); y = -back[0] if top else 0.0; lean = 1.1 * (rng.random() - 0.5); to = (lean, 0.14, 0.95) if top else (lean, 0.50 + 0.3 * rng.random(), 0.80); t = rng.random()
        H_.append(cut((x, y + (0.0 if top else 0.3), z), (1.95 * q, 2.2 * q, 2.2 * q), 70 + seed + 3 * k, 9, 0.34)); sink = 1.5 * q; at = (x - 1.9 * q * to[0], y - (0.0 if top else sink), z - (2.6 if top else 2.2) * q)
        if gem == "ruby": T_.append(C(gem, at, to, 1.75 * q, 4.2 * q, 6, "flat", t, low=q > 1.2))
        elif gem == "topaz": T_.append(C(gem, at, to, 1.5 * q, 5.6 * q, 4, "chisel", 0.6, 1.2))
        elif gem == "emerald": T_ += [C(gem, at, (to[0] * 1.5, to[1], to[2]), 1.2 * q, 5.6 * q, 6, "flat", t)] + ([C(gem, (x + 1.5 * q, at[1], z - 1.4 * q), (-0.8 * np.sign(lean + 1e-3) - 0.2, 0.7, 0.8), 0.95 * q, 4.2 * q, 6, "flat", t + 1)] if q > 1.0 else [])
        elif gem == "aquamarine": T_ += [C(gem, (at[0] - 1.1 * q, at[1], at[2]), (to[0] - 0.10, to[1], to[2]), 0.95 * q, 4.4 * q, 6, "point", t, 1.1), C(gem, (at[0] + 0.7 * q, at[1] + 0.3, at[2]), (to[0] + 0.12, to[1], to[2]), 1.1 * q, 5.8 * q, 6, "point", t, 1.1)]
        elif gem == "sapphire": T_.append(C(gem, at, (to[0] * 1.5, to[1], to[2]), 1.6 * q, 6.6 * q, 6, "double", t, 2.2))
        elif gem == "amethyst": T_ += [C(gem, (x + 1.3 * q * (j - 1), at[1], at[2] + 0.4), (0.5 * (j - 1), to[1], to[2]), 1.15 * q, (3.6, 4.8, 3.4)[j] * q, 6, "point", t + j, 1.2) for j in range(3)]
        else: T_.append(octa(gem, (x, y - (0.0 if top else 0.5 * q), z), 2.0 * q, 0.2 + t, (to[0] * 0.5, 0.25, 1)))
    return T_, H_


KINDS = ("ruby", "topaz", "emerald", "aquamarine", "sapphire", "amethyst", "moonstone")


# One cluster to a block at the most: a large crystal and one or two less, drawn for the size they have.
def seam(x, z, a=5.0, b=4.0, s=1): return cut((x, 0.2, z), (a, 3.6, b), s, 10, 0.34)
def grown(gem, x, zb, k):
    """A few crystals that come out of a crack in the front of a block, up and toward whoever stands before it: their feet are in the rock, their shapes are their own."""
    v = 1 if k % 2 == 0 else -1; q = lambda *a, **b: C(gem, *a, **b); at = lambda dx, dz=0.0, dy=-1.7: (x + dx * v, dy - 1.1, zb + dz - 1.3)
    if gem == "ruby": T_ = [q(at(-0.8, -0.6), (-0.22 * v, 0.62, 0.86), 2.5, 9.0, 6, "flat", 0.52, low=True), q(at(2.2, -0.4), (0.55 * v, 0.62, 0.70), 1.8, 7.2, 6, "flat", 0.2, low=True)]
    elif gem == "topaz": T_ = [q(at(0.2, -1.2), (0.16 * v, 0.42, 1.0), 2.3, 12.6, 4, "chisel", 0.60, 1.2), q(at(-1.8, -0.6), (-0.56 * v, 0.50, 0.85), 1.5, 8.4, 4, "chisel", 0.60, 1.2)]
    elif gem == "emerald": T_ = [q(at(-1.2, -0.6), (0.42 * v, 0.42, 1.0), 1.7, 12.4, 6, "flat", 0.2), q(at(1.6, -0.4, -1.4), (0.50 * v, 0.46, 0.94), 1.4, 7.8, 6, "flat", 0.4), q(at(0.6, 0.0, -2.0), (-0.52 * v, 0.50, 1.0), 1.3, 8.6, 6, "flat", 0.0)]
    elif gem == "aquamarine": T_ = [q(at(-2.0 + 1.5 * j, -1.0, -1.8 + 0.4 * (j % 2)), ((-0.42 + 0.27 * j) * v, 0.36, 1.0), (1.1, 1.4, 1.25, 1.0)[j], (8.6, 12.2, 10.0, 7.2)[j], 6, "point", 0.3 * j, 1.1, vary=0.3, seed=j) for j in range(4)]
    elif gem == "sapphire": T_ = [q(at(-0.4, -1.4), (0.24 * v, 0.36, 1.0), 2.2, 13.6, 6, "double", 0.2, 2.6), q(at(-0.6, -0.8), (-0.62 * v, 0.44, 0.80), 1.5, 9.0, 6, "double", 0.2, 2.2)]
    elif gem == "amethyst": T_ = [q(at((-2.4, -1.0, 0.8, 2.4, 0.0)[j], (-0.2, -0.8, -0.8, -0.2, 0.2)[j], (-1.6, -1.8, -1.6, -1.4, -0.6)[j]), ((-0.80, -0.26, 0.24, 0.80, 0.0)[j] * v, 0.55, (0.70, 1.0, 1.0, 0.7, 0.8)[j]), (1.4, 1.7, 1.6, 1.3, 1.5)[j], (6.4, 9.0, 8.2, 6.0, 5.8)[j], 6, "point", 0.4 * j, 1.2) for j in range(5)]
    else: T_ = [octa(gem, (x - 0.6 * v, -0.4, zb + 2.6), 3.2, 0.62, (0.16 * v, 0.24, 1)), octa(gem, (x + 2.8 * v, -0.3, zb + 1.2), 1.8, 0.30, (-0.25 * v, 0.3, 1))]
    return T_ + [chip((x + 1.4 * v, -0.5, zb - 0.2), 1.3, 4 + k), chip((x - 2.4 * v, -0.5, zb + 0.2), 1.1, 9 + k)], [seam(x + 0.3, zb + 2.3, s=30 + k)]
MID = {g: [grown(g, (-1.2, 1.4, -0.6, 0.8, -1.0, 1.0, 0.4)[n], (3.4, 4.2, 3.6, 4.0, 3.2, 3.8, 4.0)[n], n), grown(g, (2.0, -1.8, 1.6, -1.4, 1.8, -1.2, -1.6)[n], (7.2, 6.6, 7.4, 6.8, 7.0, 7.6, 7.0)[n], n + 1)] for n, g in enumerate(KINDS)}


# Calmer (the owner, 29 December 2026: "maybe ... a bit over the top? Can we tune down a little? Still really focus on look, nudged in, semi 3d ... And a tad smaller?"): one middling cluster to a block at the most, set low in its hollow; a few small ones, each in its crack; one that just looks over the edge.
PLACES = [[(-3.8, 9.6, 0.95), (3.4, 5.0, 0.62)], [(2.6, 11.0, 0.72), (-2.4, 18.0, 0.70, 3.0)], [(-4.4, 4.8, 0.66), (3.6, 9.2, 0.98), (5.2, 18.0, 0.60, 2.6)], [(0.6, 6.4, 0.80)]]
ALL = {}
for n, g in enumerate(KINDS):
    L = [few(g, 200 + 10 * n + k, PLACES[(k + n) % 4]) for k in range(4)]
    L += MID[g]
    ALL[g] = L


if __name__ == "__main__":
    from PIL import Image
    all_ = [drawn(*ALL[g][k]) for k in range(6) for g in KINDS]; H, w = all_[0][0].shape[:2]; o = np.zeros((6 * (H + 2) + 2, 7 * (w + 2) + 2, 3)); o[:] = (52, 30, 42)
    for i, (rgb, who, _) in enumerate(all_): a, b = 2 + (i // 7) * (H + 2), 2 + (i % 7) * (w + 2); m = who > 0; o[a:a + H, b:b + w][m] = rgb[m]
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((o.shape[1] * 5, o.shape[0] * 5), 0).save(sys.argv[1])
