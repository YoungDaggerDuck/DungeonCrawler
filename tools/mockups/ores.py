#!/usr/bin/env python3
"""
Ore, two ways to choose from (the owner, 28 December 2026: "where they are in wall blocks to show visually! Should be able to see from all sides, ie also top"; "nubbins in caverns"; "TBD if ores are 'in' other blocks (walls) or their own blocks you can find in
clusters etc. (more terraria style)"). The same cave for both, the game's own ground, walls and shade (stages/ores.layers), so that nothing differs but the ore.

    in      ore in the rock's own blocks: nuggets that sit in the rock and stand out of it, on its front, on its top and over the edge between; a vein joins them from block to block
    own     blocks of ore, in clusters: a rock of its own, more metal than stone
    nubs    lumps of it that stand on the floor of a cave, to break

    python3 -I tools/mockups/ores.py map          writes the stage;   then   SANDBOX_STAGES=ores tools/check.sh --plain StagesInLayers
    python3 -W ignore tools/mockups/ores.py out-folder [names ...]
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

# One cave, four times over, in each rock the land has. R rock, F floor; the ore is told below, by the tile.
ROOM = """
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRFFFFFRRRRRR
RRRRFFFFFFFFFFFFRRRRR
RRRFFFFFFFFFFFFFFRRRR
RRRFFFFFFFFFFFFFFFRRR
RRFFFFFFRRRFFFFFFFRRR
RRFFFFFFRRRFFFFFFFFRR
RRFFFFFFFFFFFFFFFFFRR
RRRFFFFFFFFFFFRFFFFRR
RRRFFFFFFFFFFFFFFFRRR
RRRRFFFFFFFFFFFFFFRRR
RRRRRRFFFFFFFFFFRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
""".split()
ROCKS = [("stone", "#", ","), ("moss", "k", "j"), ("rimstone", "%", ";"), ("basalt", "b", "h")]
WIDE, HIGH = len(ROOM[0]), len(ROOM)


def stage():
    rows = []
    for row in (ROCKS[:2], ROCKS[2:]):
        for r in ROOM: rows.append("".join(r.replace("R", wall).replace("F", floor) for (_, wall, floor) in row))
    things = [list("." * len(rows[0])) for _ in rows]; things[HIGH - 2][WIDE - 2] = "o"      # (a stage has one thing at the least)
    path = os.path.join(os.path.dirname(os.path.abspath(__file__)), "stages", "ores.layers")
    open(path, "w").write("\n".join(rows) + "\n\n" + "\n".join("".join(r) for r in things) + "\nunder ,\n"); print(path, len(rows[0]), len(rows))


# And a wall that somebody digs into, a block at a time: a thread of copper in it, and what it leads to. (`dig` in it: the blocks, in the order they go.)
WALL = """
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRFFFFRRRRR
RRRFFFFFFFFFFFFFFFRRR
RRFFFFFFFFFFFFFFFFFRR
RRFFFFFFFFFFFFFFFFFRR
RRRFFFFFFFFFFFFFFFRRR
RRRRRFFFFFFFFFFFRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
""".split()
DIG = [(8, 9), (8, 8), (8, 7), (8, 6), (9, 6), (8, 5), (7, 6)]
NEST = {(7, 6), (8, 6), (9, 6), (10, 6), (7, 5), (8, 5), (9, 5), (10, 5), (11, 5), (8, 4), (9, 4), (10, 4), (9, 3), (6, 5)}
VEIN = {(7, 9), (8, 9), (8, 8), (9, 8), (8, 7), (7, 7), (9, 7), (6, 6), (11, 6), (11, 4), (7, 4)}


def stages():
    here = os.path.join(os.path.dirname(os.path.abspath(__file__)), "stages")
    for k in range(len(DIG) + 1):
        g = [list(r.replace("R", "#").replace("F", ",")) for r in WALL]
        for (x, y) in DIG[:k]: g[y][x] = ","
        things = [["."] * len(g[0]) for _ in g]; things[-2][-2] = "o"; open(os.path.join(here, "oredig-%d.layers" % k), "w").write("\n".join("".join(r) for r in g) + "\n\n" + "\n".join("".join(r) for r in things) + "\nunder ,\n")


if __name__ == "__main__" and sys.argv[1:] == ["map"]: stage(); stages(); sys.exit()

from wonderkit import *  # noqa: E402,F403
import grounds as N  # noqa: E402
import picks as P_  # noqa: E402
import deepwall as W_  # noqa: E402
import torches as torches_  # noqa: E402
from brush import field  # noqa: E402
from deepwall import F, H, ROW, bit, number, pair, pieces  # noqa: E402
from solid import egg, join, seen  # noqa: E402

A = lambda *c: np.asarray(ramp(*c), F)

# Each ore from its shade to the light on it. `green` is what time puts on copper.
METAL = dict(
    copper=A("#4a1c18", "#7a3020", "#ad4e2a", "#d8753a", "#f29c56", "#ffcb8c", "#fff2d2"),
    tin=A("#2f2b47", "#54527a", "#8688b0", "#b9bfdc", "#e2e7f5", "#fbfcff", "#ffffff"),
    tin2=A("#3b3029", "#6a5a48", "#9c8c6e", "#cbbd98", "#ece2c2", "#fff9e2", "#ffffff"),
    iron=A("#2c1518", "#532823", "#84432f", "#b06a48", "#d59a72", "#f2caa4", "#fff1dc"),
)
# And as a rock of its own: the stone it is in, in two shades.
OWN = dict(
    copper=(ROW("#100a0d #1c1216 #2c1c1f #40292a #573a37 #6f4e48 #8c6a61 #ad8f85 #d6c4bc"), ROW("#0c0a10 #17131b #252029 #362e39 #4a404c #605562 #7c707d #a0959f #cfc7cd")),
    tin=(ROW("#0b0d14 #151924 #222836 #323a4b #465063 #5e6a7e #7d899b #a3aebc #d4dbe2"), ROW("#0c0d12 #17191f #24272f #343842 #474c58 #5e6471 #7b818e #a0a6b0 #d0d4da")),
    iron=(ROW("#0d0b10 #181419 #272025 #392f34 #4d4145 #645659 #817274 #a59698 #d3c8c9"), ROW("#12090b #201215 #321d20 #482b2d #5f3d3d #785352 #96716e #b89894 #ddcbc7")),
)
OWN["tin2"] = OWN["tin"]
GREEN = A("#1d4a44", "#2f7365", "#4fa388", "#86cfae")


def lump(metal, seed, r=4.0, n=3, tones=None):
    """A nugget as it is broken out of rock, sculpted (solid.py): copper in grapes run together, tin in cubes grown through each other, iron in lumps with edges."""
    rng = np.random.default_rng(7000 + seed); P = []; flat = 0.74                                           # (a height goes straight up the screen, so a ball is drawn taller than broad: it is made that much flatter)
    where = lambda k: (rng.random() * 6.28, 0.0 if k == 0 else r * (0.62 + 0.30 * rng.random()))
    if metal == "copper":
        for k in range(n): a, d = where(k); q = r * ((0.66 + 0.10 * rng.random()) if k == 0 else (0.36 + 0.22 * rng.random())); P.append((d * np.cos(a), d * np.sin(a) * 0.9, q))
        def f(x, y, z):
            D = None
            for (u, w, q) in P: e = egg((x, y, z), (u, -w * 0.5, 6 + w * 0.5), (q, q * flat, q * flat)); D = e if D is None else join(D, e, 0.45)
            return D
    else:
        i = np.arange(14) + 0.5; b, a_ = np.arccos(1 - 2 * i / 14), 2.39996 * i; ball = np.stack([np.cos(a_) * np.sin(b), np.sin(a_) * np.sin(b), np.cos(b)], 1)
        for k in range(n):
            a, d = where(k); q = r * ((0.62 + 0.10 * rng.random()) if k == 0 else (0.36 + 0.22 * rng.random())); M, _ = np.linalg.qr(rng.normal(size=(3, 3)))
            planes = np.concatenate([M, -M]) if metal[:3] == "tin" else ball @ M; P.append((d * np.cos(a), d * np.sin(a) * 0.9, q, planes.astype(F), np.ones(6, F) if metal[:3] == "tin" else (0.80 + 0.42 * rng.random(14)).astype(F)))
        def f(x, y, z):
            D = np.full(x.shape, 99.0, F)
            for (u, w, q, planes, far) in P: p_ = np.stack([x - u, (y + w * 0.5) / flat, (z - 6 - w * 0.5) / flat]); D = np.minimum(D, (planes @ p_ - (far * q)[:, None]).max(0) * flat)
            return D
    size = int(2 * r) // 2 * 2 + 8
    def dress(x, y, z, n_): return 1.6 * (n_ @ np.array([-0.46, 0.34, 0.82], F) > 0.965)
    return seen(f, size, int(r) + 8, int(r) + 4, int(r) + 12, METAL[metal] if tones is None else tones, dress, fine=4, base=1.05, sun=3.5, fill=1.7, close=0.5, shade=0.55, cast=False, stride=0.6, steps=90)


# The land's rocks as a thing that stands is made of them, from shade to light.
STONE = dict(stone=A("#1f1b2c", "#322c44", "#463f5c", "#5c5475", "#776e90", "#988fae", "#beb6cc"), moss=A("#171d10", "#263018", "#374424", "#4b5a31", "#647442", "#83935a", "#a9b67c"), rimstone=A("#10211f", "#1b3432", "#284a48", "#39625f", "#50807b", "#72a49a", "#a4cfbd"),
             basalt=A("#15151d", "#23232e", "#343542", "#484a58", "#616472", "#828592", "#abaeb6"), slate=A("#131a26", "#1f2939", "#2e3c50", "#405268", "#566c84", "#7690a6", "#a2b8c6"), sand=A("#2c1912", "#4d2f1d", "#734a2a", "#9a693e", "#bd8c58", "#dbb27c", "#f3dbac"))


def nub(rock, metal, seed=0, size=1):
    """A lump of ore that stands on the floor of a cave: the rock of the land, and metal that comes out of it. `size`: 0 a small one, 1 as large as a tile, 2 over two tiles."""
    rng = np.random.default_rng(9100 + seed * 7 + size); (a, b, c), more, gems = (((5.2, 4.0, 4.6), 1, (1.6, 2.6, 5)), ((7.0, 5.2, 7.2), 2, (1.8, 3.2, 8)), ((12.5, 7.6, 11.0), 4, (2.2, 4.2, 18)))[size]; y0 = -b - 1.0; B, G_ = [((0.0, y0, c * 0.42), (a, b, c * 0.78))], []
    for k in range(more): w = (k + 0.5) / more * 2 - 1 + 0.3 * (rng.random() - 0.5); q = 0.46 + 0.26 * rng.random(); B.append(((w * a * 0.72, y0 + b * (0.35 if k % 2 else -0.10) + rng.random(), c * (0.16 + 0.22 * rng.random())), (a * q, b * q * 1.1, c * q)))
    i_ = np.arange(14) + 0.5; ball = np.stack([np.cos(2.39996 * i_) * np.sin(np.arccos(1 - 2 * i_ / 14)), np.sin(2.39996 * i_) * np.sin(np.arccos(1 - 2 * i_ / 14)), 1 - 2 * i_ / 14], 1); cuts = [(ball @ np.linalg.qr(rng.normal(size=(3, 3)))[0], 0.74 + 0.24 * rng.random(14)) for _ in B]; band = rng.normal(size=3) * np.array([0.5, 0.35, 0.35]) + np.array([1.0, 0.2, 0.0]); band /= np.linalg.norm(band)
    def body(x, y, z):
        D = None
        for ((cx, cy, cz), (ra, rb, rc), (pl, far)) in [(b_[0], b_[1], q_) for b_, q_ in zip(B, cuts)]:
            u = np.stack([(x - cx) / ra, (y - cy) / rb, (z - cz) / rc]); d = (np.maximum((pl.astype(F) @ u - far.astype(F)[:, None]).max(0), np.sqrt((u ** 2).sum(0)) - 1.10)) * min(ra, rb, rc); D = d if D is None else np.minimum(D, d)
        return D
    lo, hi, many = gems; tries = 0                                                                              # the metal: on the side one sees, each where the rock's skin is
    while len(G_) < many and tries < 900:
        tries += 1; az, el = np.pi * (0.02 + 0.96 * rng.random()), 0.12 + 1.30 * rng.random(); d = np.array([np.cos(az) * np.cos(el), np.sin(az) * np.cos(el), np.sin(el)]); r = lo + (hi - lo) * rng.random() ** 1.6 if G_ else hi; s_ = np.linspace(0, 26, 105); o = np.array([0.0, y0, c * 0.40]); q = o[:, None] + d[:, None] * s_; inn = body(*[v.astype(F) for v in q]); k = np.nonzero(inn > 0)[0]
        if not len(k): continue
        at = q[:, k[0]] - d * r * 0.42
        if G_ and abs(float((at - o) @ band)) > ((0.40, 0.40, 0.62)[size] if len(G_) < many * 0.8 else 0.9) * a: continue
        if all(np.linalg.norm(at - g[0]) > 0.86 * (r + g[1]) for g in G_): G_.append((at, r, np.linalg.qr(rng.normal(size=(3, 3)))[0].astype(F), (0.82 + 0.36 * rng.random(14)).astype(F)))
    def metal_(x, y, z):
        D = np.full(x.shape, 99.0, F)
        for (at, r, M, far) in G_:
            u = np.stack([x - at[0], y - at[1], z - at[2]]); q = r * 0.86
            d = np.sqrt(u[0] ** 2 + (u[1] / 0.80) ** 2 + (u[2] / 0.80) ** 2) - q if metal == "copper" else (np.abs(M @ u).max(0) - q * 0.80 if metal[:3] == "tin" else ((ball.astype(F) @ M @ u) - (far * q)[:, None]).max(0)); D = join(D, d, 0.5) if metal == "copper" else np.minimum(D, d)
        return D
    f = lambda x, y, z: np.maximum(np.minimum(body(x, y, z), metal_(x, y, z)), -z)
    def dress(x, y, z, n): on = metal_(x, y, z) < body(x, y, z); return np.where(on, 0.25 + 1.6 * (n @ np.array([-0.46, 0.34, 0.82], F) > 0.965), 0.55 * (field(x + 40, y + z * 0.7 + 40, 4.0, 77 + seed) - 0.5) * 2 - 0.10), np.where(on, 1, 0)
    return seen(f, int(2 * a) // 2 * 2 + 8, int(2 * b) + 5, 4, int(c * 1.3) + 5, [STONE[rock], METAL[metal]], dress, fine=4, base=1.10, sun=3.5, fill=1.7, close=0.8, shade=0.55, stride=0.55, steps=130)


if __name__ == "__main__" and sys.argv[1] == "nubs":
    S, o = 7, np.full((3 * 34, 3 * 118 // 2 + 30, 3), (104, 98, 122), F)
    for j, (rock, m) in enumerate((("stone", "copper"), ("rimstone", "tin"), ("slate", "iron"))):
        x = 6
        for (k, size) in ((0, 0), (1, 0), (2, 1), (3, 1), (4, 1), (5, 2), (6, 2)): s = nub(rock, m, k, size); ys, xs = np.nonzero(s.on); w = xs.max() - xs.min() + 1; o[j * 34 + 30 + ys - ys.max(), x + xs - xs.min()] = s.rgb[ys, xs]; x += w + 6
    Image.fromarray(o.astype(np.uint8)).resize((o.shape[1] * S, o.shape[0] * S), 0).save(sys.argv[2])


if __name__ == "__main__" and sys.argv[1] == "lumps":
    S, C_ = 10, []
    for m in METAL: C_.append([lump(m, k, r, n) for k, (r, n) in enumerate(((5.0, 4), (4.4, 3), (4.0, 3), (3.4, 2), (3.0, 2), (2.4, 2), (1.8, 1)))])
    o = np.full((len(C_) * 26 + 8, 7 * 24 + 8, 3), (74, 70, 92), F)
    for j, row in enumerate(C_):
        for i, s in enumerate(row): ys, xs = np.nonzero(s.on); o[j * 26 + 4 + ys - ys.min(), i * 24 + 4 + xs - xs.min()] = s.rgb[ys, xs]
    Image.fromarray(o.astype(np.uint8)).resize((o.shape[1] * S, o.shape[0] * S), 0).save(sys.argv[2])


# ------------------------------------------------------------------------------------------------------------ the cave

# Which blocks have ore, in tiles of the room: in the wall one looks at, in the walls at the sides, in the one before one, in the rock that stands free, and in a block alone.
ORE = {(5, 3), (6, 3), (7, 3), (6, 2), (7, 2), (8, 2), (7, 1), (17, 5), (18, 5), (18, 6), (18, 7), (19, 6), (19, 7), (8, 14), (9, 14), (10, 14), (9, 15), (9, 7), (10, 7), (10, 8), (14, 10), (1, 8), (1, 9)}
LUMPS = {}


def nugget(metal, seed, r, n):
    k = (metal, seed % 12, round(r * 2) / 2, n)
    if k not in LUMPS:
        s = lump(k[0], 31 * k[1] + int(10 * k[2]), k[2], n); ys, xs = np.nonzero(s.on)
        if len(ys) < 3: m = METAL[metal]; LUMPS[k] = (np.array([[m[5], m[3]], [m[3], m[2]]]), np.array([[True, True], [True, k[1] % 2 == 0]]))
        else: LUMPS[k] = (s.rgb[ys.min():ys.max() + 1, xs.min():xs.max() + 1].copy(), s.on[ys.min():ys.max() + 1, xs.min():xs.max() + 1].copy())
    return LUMPS[k]


class Cave(Place):
    """One of the four caves of the stage, with ore in it, or as blocks of its own."""

    def __init__(self, rock="stone", metal="copper", how="in", ore=ORE, stage="ores", vein=None):
        Place.__init__(self, stage); k = [r[0] for r in ROCKS].index(rock) if stage == "ores" else 0; self.at0 = (k % 2 * WIDE, k // 2 * HIGH); self.vein = vein; self.metal, self.of, self.more = metal, rock, []; self.X, self.Y = self.xx.astype(F), self.yy.astype(F); self.items = []
        self.rock = self.area(self.at_("#k%b")); self.wall = self.rock | shifted(self.rock, 0, -8); self.floor = ~self.wall; self.face = self.rock & ~shifted(self.rock, 0, -16); self.stone[:] = True; self.rays[:] = 0; self.day[:] = 0
        self.ore = {(x + self.at0[0], y + self.at0[1]) for (x, y) in ore if self.isrock(x + self.at0[0], y + self.at0[1])}; top = self.wall & ~self.face; d = cv2.distanceTransform(np.pad(top, 1, mode="edge").astype(np.uint8), cv2.DIST_L2, 5)[1:-1, 1:-1]
        self.fade = np.where(top, np.clip((25 - d) / 13.0, 0, 1), 1.0)                                          # metal is seen a little farther into the dark than the rock it is in
        lum = cv2.GaussianBlur(self.img @ np.array([0.30, 0.59, 0.11], F), (0, 0), 1.6); own_ = lum[top & (d < 5) & self.area({(x, y) for y in range(self.at0[1], self.at0[1] + HIGH) for x in range(self.at0[0], self.at0[0] + WIDE)})]; self.sees = np.where(top, np.clip(lum / np.percentile(own_, 45), 0, 1), 1.0)
        self.before = self.img.copy(); getattr(self, how)()

    def isrock(self, x, y): return self.at(x, y) in "#k%b"

    # ---- ore in the rock's own blocks
    def set_(self, metal, cx, cy, r, n, seed):
        rgb, on = nugget(metal, seed, r, n); h_, w_ = on.shape; x0, y0 = int(round(cx - w_ / 2)), int(round(cy - h_ / 2)); ys, xs = np.nonzero(on)
        for (dx, dy, k) in ((1, 1, 0.55), (0, 1, 0.50), (1, 0, 0.66), (-1, 0, 0.84), (0, -1, 0.88)):
            a, b = ys + y0 + dy, xs + x0 + dx; ok = self.wall[a, b] & ~self.taken[a, b]; a, b = a[ok], b[ok]; self.dim[a, b] = np.minimum(self.dim[a, b], k)
        a, b = ys + y0, xs + x0; ok = self.wall[a, b]; self.put_[a[ok], b[ok]] = rgb[ys[ok], xs[ok]]; self.taken[a[ok], b[ok]] = True

    def thread(self, metal, a, b, seed):
        """A vein between two nuggets: it goes as a crack goes, two pixels broad and one in places."""
        n = max(3, int(np.hypot(b[0] - a[0], b[1] - a[1]))); m = METAL[metal]; wob = lambda t, k: 2.2 * np.sin(np.pi * t) * (H(np.float32(round(t * 4)), seed, 60 + k) - 0.5) * 2
        for i in range(n + 1):
            t = i / n; x, y = a[0] + (b[0] - a[0]) * t + float(wob(t, 1)), a[1] + (b[1] - a[1]) * t + float(wob(t, 2)); X, Y = int(round(x)), int(round(y)); q = float(H(X, Y, 71))
            if q > 0.86: continue
            for (dx, dy, tone) in ((0, 0, 4 if q < 0.30 else 3), (1 if abs(b[1] - a[1]) > abs(b[0] - a[0]) else 0, 0 if abs(b[1] - a[1]) > abs(b[0] - a[0]) else 1, 2)):
                if dx + dy and q < 0.16: continue
                u, v = X + dx, Y + dy
                if self.wall[v, u]: self.put_[v, u] = m[tone]; self.taken[v, u] = True
                for (e, f) in ((1, 0), (0, 1)):
                    if self.wall[v + f, u + e]: self.dim[v + f, u + e] = min(self.dim[v + f, u + e], 0.70)

    def none(self): pass

    def seams(self, metal, tiles, share=0.55):
        """The joints between the stones of a block, here and there, filled with metal: so a vein goes as the rock itself is cracked, and from block to block."""
        lum = self.before @ np.array([0.30, 0.59, 0.11], F); m = METAL[metal]; own = self.area(tiles) & self.face & (np.mod(self.yy, 16) < 13) & (np.mod(self.yy, 16) > 0); med = cv2.medianBlur(np.clip(lum, 0, 255).astype(np.uint8), 7).astype(F); joint = own & ((lum < 0.80 * med) | (lum > 1.45 * med)); q = H(self.X, self.Y, 71)
        on = joint & (field(self.X, self.Y, 7, 72) + 0.2 * (q - 0.5) > 1 - share); up = on & ~shifted(on, 0, 1); T = np.where(up, np.where(q > 0.72, 4, 3), 2); self.put_[on] = m[T[on]]; self.taken |= on

    def begin(self): self.put_, self.taken, self.dim = np.zeros_like(self.img), np.zeros((self.H, self.W), bool), np.ones((self.H, self.W), F)

    def end(self):
        """Down on the picture with them. The rock's own light tells top from front on them as well: the last row of a top takes it, the front begins in shade and has less of it toward its foot; and into the dark they go as metal does, warm."""
        self.img[:] = self.img * np.where(self.taken, 1, self.dim)[..., None]; f = self.fade; v = np.mod(self.yy, 16); up = self.wall & ~self.face; k = np.where(self.face, np.where(v == 0, 0.76, np.where(v == 1, 0.88, 0.98 - 0.010 * v)), np.where(up & shifted(self.face, 0, -1), 1.16, 1.05)) * f; tint = np.stack([k, k * (0.90 + 0.10 * f), k * (0.84 + 0.16 * f)], 2)
        self.img[self.taken] = np.minimum(255, self.put_ * tint)[self.taken]

    def lay(self, box, sizes, x, y, salt, apart=1.5, sees=0.62, within=None, keep=None):
        """So many nuggets in a rectangle, the largest first, each with rock round it. `keep`: the rows none of it leaves, so that the edge between a top and a front stays clear."""
        q = lambda a, b, k: float(H(np.float32(a), np.float32(b), 300 + k)); (x0, y0, w, h_), have = box, []
        for k, (r, n) in enumerate(sizes):
            for go in range(50):
                u, v = x0 + 0.42 * r + (w - 0.84 * r) * q(x + 0.13 * go, y, salt + 3 * k), y0 + h_ * q(x, y + 0.17 * go, salt + 3 * k + 1); a, b = min(self.H - 1, max(0, int(v))), min(self.W - 1, max(0, int(u)))
                if keep and not (keep[0] <= v - 0.80 * r and v + 0.80 * r <= keep[1]): continue
                if self.sees[a, b] < sees or (within is not None and not within[a, b]) or any(np.hypot(u - c, v - d) < 0.84 * (r + e) + apart for (c, d, e) in have): continue      # (asked of its own block alone: what lies in it is the same whatever goes beside it)
                have.append((u, v, r)); self.more.append((u, v, r + 0.5 * (q(x, y, salt + 3 * k + 2) - 0.5), n, 5 * x + 3 * y + k + salt)); break
        self.near_ += have

    def reveal(self, tiles):
        """A block with ore in it is seen whole on top: the dark of a wall's inside begins only behind it. (Its top in the rock's own stones and tones, as they are at the rim.)"""
        T_ = np.zeros((self.th, self.tw), bool)
        for (a, b) in tiles: T_[b, a] = True
        m = self.over(T_) & self.wall & ~self.face; lum = self.img @ np.array([0.30, 0.59, 0.11], F); rim = self.sees > 0.9; rim &= self.wall & ~self.face & self.area({(x + self.at0[0], y + self.at0[1]) for x in range(WIDE) for y in range(HIGH)}); c = self.img[rim]; c = c[np.argsort(c.sum(1))]; tones = np.stack([c[int(len(c) * q)] for q in (0.08, 0.30, 0.52, 0.72, 0.90)])
        own_, other, e, dx, dy, u, v = pieces(self.X, self.Y * 1.15, 5.6, 2301, 0.8, 0.4); lit_ = -(0.6 * dx + 0.8 * dy); t = 1.9 + 1.1 * (own_ - 0.5); t = np.where((e < 0.8) & (lit_ > 0.1), t + 0.8, np.where(e < 0.75, t - 1.1, t)); hid = cv2.GaussianBlur((self.sees < 0.6).astype(F), (0, 0), 1.0) > 0.5; q = np.where(m & hid, cv2.distanceTransform((m | ~hid).astype(np.uint8), cv2.DIST_L2, 5) / 6.0, 1.0); f = np.minimum(self.fade, np.clip(q, 0, 1)); new = tones[np.clip(np.round(t), 0, 4).astype(int)] * f[..., None]
        k = m & (new @ np.array([0.30, 0.59, 0.11], F) > lum) & (self.sees < 0.97); self.img[k] = new[k]; self.sees = np.where(m, np.maximum(self.sees, f), self.sees)

    def inside(self, tiles=None, few=False):
        tiles = tiles or self.ore; m = self.metal
        if not few: self.reveal(tiles); self.begin(); self.near_, self.more = [], []
        self.seams(m, tiles, 0.62 if few else 0.55)
        for (x, y) in sorted(tiles):
            faced = not self.isrock(x, y + 1); X, Y = x * 16, y * 16; k = 2 if few else 0
            if few and H(np.float32(x), np.float32(y), 97) < 0.30: continue
            if faced: self.lay((X + 2.5, Y - 6.0, 11.0, 4.5), [(3.2, 3), (2.5, 3), (1.7, 2), (1.3, 1)][k:], x, y, 40, keep=(Y - 9, Y - 0.6)); self.lay((X + 3.5, Y + 4.2, 9.0, 7.6), [(4.4, 4), (3.1, 3), (2.4, 2), (1.7, 1), (1.3, 1)][k:4 if few else 5], x, y, 80, keep=(Y + 1.4, Y + 14.5))
            else: self.lay((X + 2.5, Y - 5.5, 11.0, 11.0), [(4.0, 4), (3.1, 3), (2.4, 2), (1.7, 1), (1.4, 1), (1.3, 1)][k:4 if few else 6], x, y, 60)
        if not few: self.drawn()

    def drawn(self):
        for (u, v, r, n, seed) in sorted(self.more, key=lambda p: p[2]): self.set_(self.metal, u, v, r, n, seed)
        self.end()

    def both(self):
        """The two together: blocks of its own, and a vein of it that runs out into the rock round them."""
        ring = ({(x + a, y + b) for (x, y) in self.ore for (a, b) in ((1, 0), (-1, 0), (0, 1), (0, -1)) if self.isrock(x + a, y + b)} if self.vein is None else {q for q in self.vein if self.isrock(*q)}) - self.ore; ox, oy = self.at0
        self.clusters(ring={q for q in ring if ox <= q[0] < ox + WIDE and oy <= q[1] < oy + HIGH})

    # ---- blocks of its own
    def clusters(self, size=9.0, ring=()):
        """A rock of its own, dark, and full of metal. Its outline is that of whole stones, so where it lies in other rock the two hold on to each other."""
        X, Y = self.X, self.Y; rows = OWN[self.metal]
        def rock(X, Y):
            own_, other, e, dx, dy, u, v = pieces(X, Y * 1.06, size, 2101, 0.80, 0.6); w = -(u * 0.56 + v * 0.83) / (0.5 * size); lit_ = -(0.6 * dx + 0.8 * dy); T = 0.75 * np.clip(w, -1, 1) + 0.8 * (own_ - 0.5); T = np.where((e >= 0.70) & (e < 1.7) & (lit_ > 0.15), T + 0.5, T); return np.where(e < 0.70, -2.4, T), np.where(number(own_, 1) < 0.5, 0, 1), own_, e < 0.70, u
        W_.ROCKS["ore"] = (rock, rows, 0.15); W_.STAND["ore"] = (4.2, 3.3); _, _, _, _, _, u, v = pieces(X, Y * 1.06, size, 2101, 0.80, 0.6); mx, my = X - u, Y - v / 1.06; up = self.wall & ~self.face
        tx, ty = np.floor(mx / 16).astype(int), np.floor((my + np.where(up, 8, 0)) / 16).astype(int); tiles = np.zeros((self.th, self.tw), bool)
        for (a, b) in self.ore: tiles[b, a] = True
        there = self.over(tiles); on = tiles[np.clip(ty, 0, self.th - 1), np.clip(tx, 0, self.tw - 1)] & self.wall; near = cv2.dilate(there.astype(np.uint8), np.ones((17, 17), np.uint8)) > 0; core = cv2.erode(there.astype(np.uint8), np.ones((9, 9), np.uint8)) > 0; on = (on & near) | (core & self.wall)
        W_.dressed(self.img, X, Y, self.wall, self.face, self.floor, on, self.fade, self.before, "ore"); self.on = on; self.begin(); self.near_, self.more = [], []; m = self.metal; inn = cv2.erode(on.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0
        for (x, y) in sorted(self.ore):
            faced = not self.isrock(x, y + 1); X_, Y_ = x * 16, y * 16; big = [(4.9, 5), (4.0, 4), (3.3, 3), (2.7, 3), (2.1, 2), (1.6, 1), (1.3, 1)]
            if faced: self.lay((X_ + 0.5, Y_ - 7.0, 15.0, 6.0), [(3.6, 4), (2.9, 3), (2.2, 2), (1.6, 1), (1.3, 1)], x, y, 40, 0.7, 0.0, inn, (Y_ - 10, Y_ - 0.4)); self.lay((X_ + 1.0, Y_ + 2.5, 14.0, 12.0), big, x, y, 80, 0.7, 0.0, inn, (Y_ + 1.6, Y_ + 16.0))
            else: self.lay((X_ + 0.5, Y_ - 7.0, 15.0, 15.0), big, x, y, 60, 0.7, 0.0, inn)
        edge = on & self.wall & ~self.face & shifted(self.face, 0, -1); self.img[edge] = np.minimum(255, self.img[edge] * 1.25 + 14)
        if ring: self.wall_, self.wall = self.wall, self.wall & ~on; self.inside(ring, True); self.wall = self.wall_
        self.drawn()

    def over(self, tiles):
        """Where on the picture the blocks of some tiles are: their fronts, and their tops, half a tile up."""
        big = np.repeat(np.repeat(tiles, 16, 0), 16, 1)[:self.H, :self.W]; return (big & self.face) | (np.vstack([big[8:], big[-8:]]) & self.wall & ~self.face)


    def stands(self, *what):
        """Lumps on the floor: (x, y in tiles, how large, which)."""
        for (x, y, size, seed) in what: s = nub(self.of, self.metal, seed, size); self.put(s, x + self.at0[0], y + self.at0[1])

    def glint(self, v, every=3):
        """What catches the light on the metal: a star of five pixels, on one block in so many."""
        for k, (u, w, r, n, seed) in enumerate(sorted(self.more, key=lambda p: -p[2])[:len(self.more) // 4]):
            if H(np.float32(k), np.float32(seed), 91) > 1.0 / every: continue
            X, Y = int(u - 0.35 * r) - v.x0, int(w - 0.35 * r) - v.y0; on = 1.0 if not v.t else max(0.0, np.sin(6.283 * (0.22 * v.t + float(H(np.float32(u), np.float32(w), 93))))) ** 8
            if on < 0.15: continue
            if not (2 < X < v.W - 3 and 2 < Y < v.H - 3) or self.fade[Y + v.y0, X + v.x0] < 0.8: continue
            for (dx, dy, a) in ((0, 0, 1.0), (1, 0, 0.62), (-1, 0, 0.62), (0, 1, 0.62), (0, -1, 0.62), (2, 0, 0.22), (-2, 0, 0.22), (0, 2, 0.22), (0, -2, 0.22)): v.out[Y + dy, X + dx] = v.out[Y + dy, X + dx] * (1 - a * on) + np.array([255, 248, 226], F) * a * on

    def lit(self, view=(12, 14, 312, 236), torch=((4.6, 6.0), (13.5, 5.2)), ambient=(0.40, 0.40, 0.48), dig=None, lamps=(), air=None):
        ox, oy = self.at0[0] * 16, self.at0[1] * 16; things, lamps = [], list(lamps)
        for (k, (x, y)) in enumerate(torch): s, g = torches_.standing("high", 3 * k); self.put(s, x + self.at0[0], y + self.at0[1], glow=g); self.light(x * 16 + ox, y * 16 - 13 + oy, 8.0, (1.0, 0.82, 0.60), 1.05)
        if dig: x, y, way, part, pick = dig; x, y = int(x * 16) + ox, int(y * 16) + oy; things = [(y + 1, P_.using(way, part, P_.pick(pick, P_.PICKS[pick]), False), x, y, None, False)]; lamps += [(x, y - 8, 7.0, (0.78, 0.68, 0.56), 0.62)]
        self.still(); return self.picture(view[0] + ox, view[1] + oy, view[2], view[3], 0.0, things, lamps, ambient, day=0.0, bloom=0.22, air=air or ((lambda v: self.glint(v)) if self.more else None))


def save_(img, path, scale=4): Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((img.shape[1] * scale, img.shape[0] * scale), 0).save(path)


SET = dict(stands=((5.3, 9.6, 1, 2), (6.2, 10.7, 0, 0), (12.6, 7.2, 1, 3), (11.4, 12.2, 2, 6), (15.9, 9.2, 0, 1), (4.6, 12.1, 0, 5)), dig=(12.2, 9.0, "West", 5, "stone"))


FONT = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"


def titled(pictures, across=1, gap=14, tall=52, size=34, back=(20, 18, 26)):
    """Pictures with a line over each, one under another or side by side."""
    from PIL import ImageDraw, ImageFont
    f = ImageFont.truetype(FONT, size); w = max(p_.width for _, p_ in pictures); rows = [pictures[k:k + across] for k in range(0, len(pictures), across)]; high = sum(max(p_.height for _, p_ in row) + tall + gap for row in rows); o = Image.new("RGB", (across * w + (across - 1) * gap, high), back); d = ImageDraw.Draw(o); y = 0
    for row in rows:
        for k, (name, p_) in enumerate(row): d.text((k * (w + gap) + 10, y + 6), name, fill=(238, 232, 220), font=f); o.paste(p_, (k * (w + gap), y + tall))
        y += max(p_.height for _, p_ in row) + tall + gap
    return o


def big(img, scale): return Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((img.shape[1] * scale, img.shape[0] * scale), 0)


def scene(how, rock="stone", metal="copper", view=(12, 14, 312, 236), **k): c = Cave(rock, metal, how); c.stands(*SET["stands"]); return c.lit(view=view, dig=SET["dig"], **k)


if __name__ == "__main__" and sys.argv[1] == "try":
    c = Cave(sys.argv[3], sys.argv[4], sys.argv[5]); c.stands(*SET["stands"]); save_(c.lit(dig=SET["dig"]), sys.argv[2])
WAYS = [("A   ore in the rock's own blocks", "inside"), ("B   blocks of its own, in clusters", "clusters"), ("C   both together", "both")]
if __name__ == "__main__" and sys.argv[1] == "close": titled([(n, big(scene(h_)[int(a[1]):int(a[1] + a[3]), int(a[0]):int(a[0] + a[2])], 8)) for (n, h_) in WAYS for a in ((48, 6, 150, 116),)]).save(sys.argv[2])
if __name__ == "__main__" and sys.argv[1] == "whole": titled([(n, big(scene(h_), 4)) for (n, h_) in WAYS]).save(sys.argv[2])
if __name__ == "__main__" and sys.argv[1] == "every":
    part = (40, 0, 150, 108)
    titled([(name + "  " + what, big(scene(how, rock, metal)[part[1]:part[1] + part[3], part[0]:part[0] + part[2]], 4)) for (rock, metal, what) in (("moss", "copper", "copper in mossrock"), ("basalt", "copper", "copper in basalt"), ("rimstone", "tin", "tin in rimstone")) for (name, how) in (("A", "inside"), ("C", "both"))], 2, 14, 46, 26).save(sys.argv[2])
if __name__ == "__main__" and sys.argv[1] == "tin":
    part = (40, 0, 150, 108); titled([(m, big(scene("both", "rimstone", m)[part[1]:part[1] + part[3], part[0]:part[0] + part[2]], 4)) for m in ("tin", "tin2")], 2, 14, 46, 26).save(sys.argv[2])


# ------------------------------------------------------------------------------------------------------------ somebody digs along it

CRACKS = (("......d.........", "......dd........", ".......d........", ".......dd.......", "........d......."), ("....d...........", ".....d..........", ".....dd.....d...", "......d....d....", "......ddd.dd....", "........ddd.....", "........d.......", ".......dd.......", ".......d........", "......d........."),
          ("..d.........d...", "...d.......d....", "...dd.....dd....", "....d....dd.....", "....ddd..d......", "......dddd..dd..", ".....dd..dddd...", "....dd....d.....", "...dd.....dd....", "...d.......d....", "..dd.......dd...", "..d.........d..."))
STAND = [(8.5, 11.0, "North"), (8.5, 10.0, "North"), (8.5, 9.0, "North"), (8.5, 8.0, "North"), (8.5, 7.0, "East"), (8.5, 7.0, "North"), (8.5, 7.0, "West")]


def film(folder, how="both", fps=15, view=(60, 26, 176, 176), scale=5, only=None):
    """A thread of copper in a wall, dug along a block at a time to what it leads to. Every block that goes shows what is behind it, and what is left is whole as it stands."""
    os.makedirs(folder, exist_ok=True); caves = []
    for k in range(len(DIG) + 1):
        c = Cave("stone", "copper", how, NEST, "oredig-%d" % k, VEIN)
        for (x, y, q) in ((5.4, 12.2, 0), (13.0, 11.4, 3)): c.light(x * 16, y * 16 - 13, 7.0, (1.0, 0.82, 0.60), 0.95)
        c.still(); caves.append(c)
    burn = [torches_.standing("high", f) for f in range(8)]; rng = np.random.default_rng(4); flying, coins, n = [], [], 0; stroke = [0, 1, 2, 3, 4, 5, 5, 6, 7, 8]; px, py = STAND[0][0] * 16, (STAND[0][1] + 1.4) * 16; rock = STONE["stone"][2:6]
    frames = []                                                                                              # (which cave, where they stand, way, part of a stroke or a step, cracks (tile, stage), what happens)
    def walk(k, x1, y1, way):
        nonlocal px, py
        d = np.hypot(x1 - px, y1 - py); m = max(1, int(round(d / 62.0 * fps)))
        for i in range(1, m + 1): frames.append((k, px + (x1 - px) * i / m, py + (y1 - py) * i / m, way, ("walk", i), None, None))
        px, py = x1, y1
    for _ in range(int(0.8 * fps)): frames.append((0, px, py, "North", ("still", 0), None, None))
    for k, (x, y, way) in enumerate(STAND):
        walk(k, x * 16, y * 16 - 1, "North" if y * 16 - 1 < py else way); hits = 2 if k < 3 else 3
        for s in range(hits):
            for i, part in enumerate(stroke): last = s == hits - 1 and i >= 6; frames.append((k + 1 if last else k, px, py, way, ("dig", part), None if last or (s == 0 and i < 6) else (DIG[k], min(2, s + (i >= 6)) if hits == 3 else min(2, 2 * s + (i >= 6))), ("hit", k) if i == 5 and s < hits - 1 else ("gone", k) if i == 6 and s == hits - 1 else None))
        for _ in range(int(0.12 * fps)): frames.append((k + 1, px, py, way, ("still", 0), None, None))
    for _ in range(int(0.5 * fps)): frames.append((len(DIG), px, py, "East", ("still", 0), None, None))
    lit_from = len(frames)                                                                                   # a torch in what was dug out: and there it all is
    for i in range(int(2.6 * fps)): frames.append((len(DIG), px, py, "East" if i < 0.7 * fps else "North", ("still", 0), None, None))
    for f, (k, x, y, way, (what, part), crack, event) in enumerate(frames):
        if event:
            (tx, ty), whole = DIG[event[1]], event[0] == "gone"; ore = DIG[event[1]] in NEST; cx, cy = tx * 16 + 8, ty * 16 + (9 if way == "North" else 2)
            for _ in range(26 if whole else 9): a, v0 = rng.random() * 6.283, (46 if whole else 34) * (0.4 + rng.random()); flying.append([cx + 10 * (rng.random() - 0.5), cy + 6 * (rng.random() - 0.5), np.cos(a) * v0, np.sin(a) * v0 * 0.7 - 20, 0.0, 0.30 + 0.25 * rng.random(), METAL["copper"][2 + int(3 * rng.random())] if rng.random() < (0.45 if ore else 0.15) else rock[int(4 * rng.random())], 2 if rng.random() < 0.3 else 1])
            if whole:
                for q in range(3 if ore else 1): coins.append([cx + 8 * (rng.random() - 0.5), cy + 4 * (rng.random() - 0.5), 40 * (rng.random() - 0.5), -30 - 20 * rng.random(), 0.0, 40 * q + k])
        c = caves[k]; dt = 1.0 / fps; t = f * dt
        if only is not None and f not in only: 
            for p_ in flying: p_[4] += dt
            for p_ in coins: p_[4] += dt
            continue
        s = P_.using(way, part, P_.pick("stone", P_.PICKS["stone"]), False) if what == "dig" else sprite("sprites/explorer-%s-%d.*.png" % (way, 1 + (part * 8 // max(1, int(0.5 * fps))) % 8 if what == "walk" else 0)); things = [(int(y) + 1, s, int(round(x)), int(round(y)), None, True)]
        for (u, w, q) in ((5.4, 12.2, 0), (13.0, 11.4, 3)): a, g = burn[(int(t * 9) + q) % 8]; things.append((w * 16, a, int(u * 16), int(w * 16), g, True))
        lamps = [(x, y - 8, 7.4, (0.80, 0.71, 0.60), 0.80)]
        if f >= lit_from: a, g = burn[int(t * 9) % 8]; things.append((6.9 * 16, a, int(9.6 * 16), int(6.9 * 16), g, True)); lamps.append((9.6 * 16, 6.9 * 16 - 12, 7.0, (1.0, 0.82, 0.60), 1.05))
        def bits(v, on, light):
            """What flies when rock is struck: behind whoever strikes a wall behind them."""
            for p_ in flying:
                if p_[4] > p_[5]: continue
                a, b = int(p_[1] + p_[3] * p_[4] + 190 * p_[4] ** 2) - v.y0, int(p_[0] + p_[2] * p_[4]) - v.x0
                if 0 <= a < v.H - 1 and 0 <= b < v.W - 1: on[a:a + p_[7], b:b + p_[7]] = p_[6] * (np.minimum(1.0, light(a, b) + 0.15) if light else 1.0)
        def paint(v):
            if way == "North": bits(v, v.img, None)
            if not crack: return
            (tx, ty), stage = crack; faced = not c.isrock(tx, ty + 1); top_ = {0: 3, 1: 2, 2: 1}[stage]
            for j, row in enumerate(CRACKS[stage]):
                for i, ch in enumerate(row):
                    a, b = ty * 16 - (0 if faced else 8) + top_ + j - v.y0, tx * 16 + i - v.x0
                    if ch != "d" or not (0 < a < v.H - 1 and 0 <= b < v.W): continue
                    v.img[a, b] = v.img[a, b] * 0.22 + np.array([43, 33, 43], F) * 0.5
                    if j + 1 >= len(CRACKS[stage]) or CRACKS[stage][j + 1][i] != "d": v.img[a + 1, b] = np.minimum(255, v.img[a + 1, b] * 1.25 + 12)
        def air(v):
            c.glint(v, 1.6); lit = lambda a, b: v.light[min(v.H - 1, max(0, a)), min(v.W - 1, max(0, b))]
            if way != "North": bits(v, v.out, lit)
            for p_ in coins:
                u = p_[4] / 0.55
                if u > 1: continue
                hx, hy = p_[0] + p_[2] * min(p_[4], 0.25), p_[1] + p_[3] * min(p_[4], 0.25) + 150 * min(p_[4], 0.25) ** 2; g = max(0.0, (u - 0.45) / 0.55) ** 1.5; a, b = int(hy + (y - 14 - hy) * g) - v.y0, int(hx + (x - hx) * g) - v.x0; rgb, on = nugget("copper", int(p_[5]), 2.4, 2); h_, w_ = on.shape
                if 1 <= a < v.H - h_ and 1 <= b < v.W - w_: v.out[a:a + h_, b:b + w_][on] = (rgb * np.minimum(1.05, lit(a, b) + 0.25))[on]
        save_(c.picture(view[0], view[1], view[2], view[3], t + 0.01, things, lamps, (0.30, 0.30, 0.38), day=0.0, bloom=0.22, paint=paint, air=air), os.path.join(folder, "%04d.png" % n), scale); n += 1
        for p_ in flying: p_[4] += dt
        for p_ in coins: p_[4] += dt
    return n, len(frames)


if __name__ == "__main__" and sys.argv[1] == "film": print(film(sys.argv[2], sys.argv[3], only=[int(a) for a in sys.argv[4].split(",")] if len(sys.argv) > 4 else None))
