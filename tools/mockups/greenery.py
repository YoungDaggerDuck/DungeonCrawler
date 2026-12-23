# What grows low, a third time (23 December 2026; the owner on the second, plants.py: "these new foliage things can be improved drastically. Angle, shading, etc. looks off and they blend too much with the grass behind them").
#
# What was wrong: every leaf was worked out in three directions, so a plant came out as a star seen from straight above, brightest at its lower right, in the grass's own yellow, with no edge.
# These are painted as the owner's palm and tree are (docs/art/licensed/07-trees.png, 08-palms.png), which stand well in the same grass:
#   1. it stands on one small dark foot and fans up and out from it: tall at the back, arching at its sides, short in front, so it is seen as the trees are;
#   2. a few large leaves, each one plain shape with a patch of light along the upper middle of it, dark where it comes out and at its edge; every leaf throws a line of dark on the one behind;
#   3. a rim of its own deepest green all round (never near black), as the tree has;
#   4. five or six tones, cooler and deeper than the grass, and none of them the grass's.
#
#   python3 -I tools/mockups/greenery.py out.png

import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import field  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402

# rim, deep, shade, body, light, bright, and a last one for a pixel or two
G = {
    "tree": ramp("#1f3d33", "#2a5540", "#35694a", "#478250", "#5f9f57", "#83bd62", "#a9d67a"),       # the owner's tree's
    "fern": ramp("#1a4636", "#216044", "#2c7d4c", "#439c50", "#6cba58", "#9ad46c", "#c8ea92"),       # emerald
    "blade": ramp("#1d4a34", "#286239", "#3a7f3f", "#559c45", "#7dbb50", "#aad664", "#d3ec8c"),
    "hosta": ramp("#173c44", "#1f5658", "#2b726a", "#3f9178", "#66ae88", "#98cda0", "#c8e6bf"),      # blue green
    "palm": ramp("#214420", "#2f5f28", "#457a2c", "#648f30", "#8caa36", "#b5c144", "#d8d868"),
    "agave": ramp("#1c3c50", "#275668", "#36737e", "#4f9394", "#79b3aa", "#aed3c2", "#def0dc"),
    "straw": ramp("#5a3a22", "#7c5528", "#a0742f", "#c2963e", "#dcb657", "#efd47e", "#fbeab0"),
    "gold": ramp("#592c22", "#7d4024", "#a75b26", "#cd7d2c", "#e7a13a", "#f6c656", "#fde48c"),
    "reed": ramp("#173c34", "#1f5540", "#2c6f48", "#418c4e", "#65a858", "#94c56c", "#c2dd90"),
}
BERRY = ramp("#5c1626", "#8f2030", "#c4313a", "#e8544a", "#ff9a80", "#ffd8c4", "#ffffff")
CAT = ramp("#3e2219", "#5c3220", "#7c4628", "#9c5f34", "#bd8048", "#dba768", "#f0cc92")
ROSE = ramp("#8a3058", "#b84a78", "#dc6f98", "#f29ab6", "#fcc4d2", "#ffe6ea", "#ffffff")
WHITE = ramp("#7484a0", "#9aa9c0", "#c0cbda", "#dfe6ec", "#f4f6f4", "#ffffff", "#ffffff")
SUN = ramp("#a05a1c", "#cc8426", "#eeae36", "#fbd052", "#ffe884", "#fff6bc", "#ffffff")


def smooth(a, b, x): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)


def grow(m):
    """A mask and the pixels beside it."""
    o = m.copy(); o[1:] |= m[:-1]; o[:-1] |= m[1:]; o[:, 1:] |= m[:, :-1]; o[:, :-1] |= m[:, 1:]; return o


WIDTHS = {
    "blade": lambda u: np.clip(0.45 + u * 2.2, 0, 1) * (1 - u ** 2.2) ** 0.8,
    "frond": lambda u: np.clip(u * 4.5, 0, 1) ** 0.8 * (1 - u ** 1.9) ** 0.85,
    "heart": lambda u: np.clip((u - 0.10) * 4.2, 0, 1) ** 0.55 * (1 - np.clip(u, 0, 1) ** 2.6) ** 0.62,
    "spear": lambda u: (0.62 + 0.38 * np.sin(np.pi * np.clip(u * 1.3, 0, 1))) * (1 - u ** 3.0) ** 0.9,
    "point": lambda u: np.clip(0.66 + u * 1.0, 0, 1) * (1 - u ** 1.7) ** 0.95,
    "lobe": lambda u: np.clip(u * 3.0, 0, 1) ** 0.6 * (1 - u ** 4.0) ** 0.6,
}


class Plant:
    """A picture put together leaf by leaf from the back to the front. Places are pixels from its foot, across and up."""
    def __init__(self, wide=64, high=64, foot=12):
        self.W, self.H, self.ox, self.oy = wide, high, wide // 2, high - foot; self.on = np.zeros((high, wide), bool); self.t = np.zeros((high, wide), np.float32); self.pal = np.zeros((high, wide), int); self.lit = np.zeros((high, wide), bool)
        self.yy, self.xx = np.mgrid[0:high, 0:wide]; self.X, self.Y = self.xx - self.ox + 0.0, self.oy - self.yy + 0.0; self.k = 0

    def lay(self, M, tone, pal=0, part=1.0, shade=1.0):
        """A shape put over what is there: a line of dark round it on what lies behind, and its shade a pixel or two below it."""
        under = np.zeros_like(M); under[1:, 1:] |= M[:-1, :-1]; under[2:, :] |= M[:-2, :]; under[1:, :] |= M[:-1, :]; q = under & self.on & ~M; self.t[q] -= shade; q = grow(M) & ~M & self.on; self.t[q] = np.minimum(self.t[q], part)
        self.on |= M; self.t[M] = tone[M]; self.pal[M] = pal

    def leaf(self, P, wide, shape="frond", back=0.0, at=0.55, bright=2.5, teeth=0, rib=-0.8, pal=0, root=1.7, side=0.38, body=2.3):
        """A leaf along a bent line: P its root, the place it bends to, and its tip."""
        self.k += 1; P = np.asarray(P, float); u = np.linspace(0, 1, 90)[:, None]; C = (1 - u) ** 2 * P[0] + 2 * u * (1 - u) * P[1] + u * u * P[2]; D = np.gradient(C, axis=0); D /= np.linalg.norm(D, axis=1)[:, None] + 1e-9; long = np.linalg.norm(np.diff(C, axis=0), axis=1).sum()
        d = np.hypot(self.X[..., None] - C[:, 0], self.Y[..., None] - C[:, 1]); i = d.argmin(-1); u = i / 89.0; T = D[i]; q = (self.X - C[i, 0]) * -T[..., 1] + (self.Y - C[i, 1]) * T[..., 0]; along = (self.X - C[i, 0]) * T[..., 0] + (self.Y - C[i, 1]) * T[..., 1]
        w = WIDTHS[shape](u) * wide / 2
        if teeth: s = u * long + 0.8 * np.abs(q); w = w * np.where((s / teeth) % 1 < 0.62, 1.0, 0.52)
        M = (np.abs(q) < np.maximum(w, 0.55 * (u < 0.97))) & (np.abs(along) < 0.8)
        up = np.sign(-T[..., 1] * -0.45 + T[..., 0] * 0.9 + 1e-6)                                         # which side of its middle looks to the light
        r = q * up / np.maximum(w, 0.6); grain = 0.5 * (field(self.xx * 1.0 + 37 * self.k, self.yy * 1.0, 2.6, 5) - 0.5)
        t = body + back + bright * np.exp(-((u - at) / 0.27) ** 2) * np.exp(-((r - side) / 0.62) ** 2) - root * (1 - smooth(0.04, 0.42, u)) - 0.9 * smooth(0.1, -0.9, r) + grain
        if rib: t = np.where((np.abs(q) < 0.55) & (u > 0.10) & (u < 0.86) & (w > 1.6), t + rib, t)
        self.lay(M, t, pal); return self

    def rim(self, tone=0.0):
        """The dark line all round it; a tone lighter where it looks up to the light."""
        o = grow(self.on) & ~self.on; self.t[o] = tone; below = np.zeros_like(o); below[:-1] = self.on[1:]; self.t[o & below] = tone + 0.35; self.pal[o] = 0
        for dx, dy in ((0, 1), (1, 0), (-1, 0), (0, -1)):                                                 # in the colour of what it goes round: bark brown, a flower's own
            q = np.zeros_like(self.pal); w = np.zeros_like(o); ys, xs = slice(max(0, dy), self.H + min(0, dy)), slice(max(0, dx), self.W + min(0, dx)); yo, xo = slice(max(0, -dy), self.H + min(0, -dy)), slice(max(0, -dx), self.W + min(0, -dx)); q[ys, xs] = self.pal[yo, xo]; w[ys, xs] = self.on[yo, xo]; m = o & w & (q > 0); self.pal[m] = q[m]
        self.on |= o; return self

    def sheet(self, *pals, cast=None):
        P = np.stack([np.asarray(p, np.float32) for p in pals]); s = Sheet(self.W, self.H, self.ox, self.oy); s.on[:] = self.on; s.rgb[:] = P[self.pal, np.clip(np.round(self.t), 0, 6).astype(int)]
        # its shade: a leafy patch under it, longest to the lower right, darkest at its foot
        xs = np.nonzero(self.on)[1]; wide = (xs.max() - xs.min() + 1) / 2 if cast is None else cast; u, v = (self.X - 2.5 - 0.10 * wide) / (wide * 1.0), (self.Y + 0.5) / (wide * 0.42); a = np.arctan2(v, u); e = 0.86 + 0.20 * field(np.cos(a) * 9 + 40, np.sin(a) * 9 + 40, 3.0, 9) + 0.10 * np.sin(a * 9)
        r = np.hypot(u, v); s.cast = r < e; s.deep = np.hypot((self.X - 1) / (wide * 0.52), (self.Y - 0.5) / (wide * 0.24)) < 1; return s


def way(a, long, bend, x=0.0, y=0.0):
    """A leaf's line: it leaves its root at an angle (degrees, 90 straight up), so long, and bends over by so many degrees on its way."""
    a, b = np.radians(a), np.radians(a - bend if a <= 90 else a + bend); m = long * 0.5; p = np.array([x, y]); c = p + m * np.array([np.cos(a), np.sin(a)]); return [p, c, c + m * np.array([np.cos(b), np.sin(b)])]


# ------------------------------------------------------------------------------------------------------------ the kinds

def front(x, y, up=5.0, out=0.6):
    """A leaf that comes towards whoever looks: out of the heart, over, and down to a place in front of it."""
    return [[x * 0.12, up], [x * out, up + 2.5], [x, y]]


def frond(p, P, wide, back, light=0.0):
    """A fern's frond: a bent rib, and down both sides of it leaflets that lean towards its tip, longest a third of the way along and smaller and smaller to the end, a gap of dark between each two."""
    P = np.asarray(P, float); u = np.linspace(0, 1, 120)[:, None]; C = (1 - u) ** 2 * P[0] + 2 * u * (1 - u) * P[1] + u * u * P[2]; D = np.gradient(C, axis=0); D /= np.linalg.norm(D, axis=1)[:, None] + 1e-9; long = np.linalg.norm(np.diff(C, axis=0), axis=1).sum()
    d = np.hypot(p.X[..., None] - C[:, 0], p.Y[..., None] - C[:, 1]); i = d.argmin(-1); T = D[i]; v = i / 119.0; q = (p.X - C[i, 0]) * -T[..., 1] + (p.Y - C[i, 1]) * T[..., 0]; along = (p.X - C[i, 0]) * T[..., 0] + (p.Y - C[i, 1]) * T[..., 1]
    w = wide / 2 * np.clip(v * 5 - 0.35, 0, 1) ** 0.7 * (1 - v ** 1.7) ** 0.9; s_ = (v * long - np.abs(q) * 0.95) / 2.9; gap = (s_ % 1) > 0.66; M = (np.abs(along) < 0.8) & ((np.abs(q) < 0.6) & (v < 0.99) | (np.abs(q) < w) & ~(gap & (np.abs(q) > w * 0.52)))
    up = np.sign(T[..., 1] * 0.45 + T[..., 0] * 0.9 + 1e-6); r = q * up / np.maximum(w, 0.6)
    t = 3.0 + back + light + 1.5 * np.exp(-((v - 0.60) / 0.30) ** 2) + 0.75 * (r > 0) - 0.55 * (r < -0.1) - 1.5 * (1 - smooth(0.02, 0.35, v)); t = np.where(gap & (np.abs(q) > 0.6), t - 1.5, t); t = np.where((np.abs(q) < 0.55) & (v > 0.05), t - 0.35, t); p.lay(M, t, 0, 1.0, 0.8)


def fern(seed=0, size=1.0, pal="fern"):
    """A crown of fronds that go up, arch over and hang by their tips, and three that come forward over its foot."""
    p = Plant(80, 70, 14); j = lambda k, n: h(k, n, seed) - 0.5; z = size
    def arch(x, y, up): return [[0.10 * x, 3], [0.46 * x, up], [x, y]]
    for k, (x, y, up, w, back) in enumerate(((-9, 23, 21, 9.5, -1.0), (10, 22.5, 21, 9.5, -1.1), (-17.5, 13.5, 27, 10, -0.35), (18, 12.5, 26, 10, -0.5), (0.5, 27, 16, 10, -0.1), (-18, 3.5, 20, 10, 0.15), (18.5, 3, 19.5, 10, 0.05), (-9, -4, 15, 9.5, 0.45), (10, -4, 14.5, 9.5, 0.4), (0.5, -5.5, 11, 9, 0.55))):
        frond(p, np.array(arch(x + 3 * j(k, 1), y + 2.5 * j(k, 2), up + 3 * j(k, 3))) * z, w * max(z, 0.86), back)
    return p.rim().sheet(G[pal])


def tuft(seed=0, size=1.0, pal="blade", ears=False):
    """Long grass: blades from one tight foot, straight in the middle and bent over at the sides; dry, with ears that nod over it."""
    p = Plant(72, 72, 12); n = 14; B = []
    if ears:
        for k, (a, long, bend) in enumerate(((104, 31, 60), (78, 32, 58), (121, 27, 74), (60, 26, 76))):
            P = way(a + 6 * (h(k, 4, seed) - 0.5), long * size, bend, 0, 2); p.leaf(P, 1.5, "spear", 0.4, bright=0.8, rib=0); P = np.asarray(P); m = np.zeros_like(p.on); t = np.zeros_like(p.t)
            for i, u in enumerate(np.linspace(0.62, 1.0, 9)):                                                 # grains, one to a side in turn, smaller to the tip
                c = (1 - u) ** 2 * P[0] + 2 * u * (1 - u) * P[1] + u * u * P[2]; d = P[2] - P[1]; d = d / np.linalg.norm(d); c = c + np.array([-d[1], d[0]]) * (1.0 if i % 2 else -1.0) * (0.85 - 0.6 * (u - 0.62) / 0.38); q = np.hypot(p.X - c[0], p.Y - c[1]) < 0.8; m |= q; t[q] = 5.2 if i % 2 else 3.9
            p.lay(m, t, 1, 1.4, 0.8)
    for k in range(n):
        f = (k * 0.618 + 0.13 * seed) % 1; a = 90 + (f - 0.5) * 84; B.append((a, (28 - 13 * abs(f - 0.5)) * (0.72 + 0.40 * h(k, 2, seed)), 4 + 84 * abs(f - 0.5) + 12 * h(k, 3, seed), (f - 0.5) * 7.0, k))
    for (a, long, bend, x, k) in sorted(B, key=lambda q: (q[4] % 3 != 0, -q[1])): p.leaf(way(a, long * size, bend, x, 0.0), 3.9 * max(size, 0.85), "blade", -0.6 if k % 3 == 0 else 0.95 - 0.35 * (k % 2), at=0.74, bright=2.5, rib=0, root=1.9, side=0.1)
    return p.rim().sheet(G[pal], G["straw"])


def broad(seed=0, size=1.0, pal="hosta"):
    """Broad leaves shaped like hearts, each whole and on a stalk of its own, a pale line down the middle and veins that leave it."""
    p = Plant(); j = lambda k, n: h(k, n, seed) - 0.5; z = size
    for k, (x, y, a, long, back, w) in enumerate(((-3, 13, 112, 12, -0.8, 11), (4, 12, 64, 12, -0.9, 11), (-7, 8, 158, 13, -0.1, 11), (7.5, 7.5, 20, 13, -0.2, 11), (0.5, 9, 92, 13, 0.35, 11.5), (-4.5, 6, 226, 11, 0.4, 10.5), (5.0, 5.5, 312, 11, 0.3, 10.5))):
        x, y, a = x * z, y * z, np.radians(a + 14 * j(k, 1)); d = np.array([np.cos(a), np.sin(a) * 0.92]); p.leaf([[0, 1], [x * 0.5, y * 0.8], [x, y]], 1.8, "spear", -0.8, rib=0, bright=0.6); r = np.array([x, y]) - d * 1.5; L_ = long * z * (1 + 0.12 * j(k, 2))
        self_leaf(p, r, d, L_, w * z, back)
    return p.rim().sheet(G[pal])


def self_leaf(p, r, d, long, wide, back):
    """One heart: broad near its stalk and pointed, its upper half in the light, its middle pale."""
    n = np.array([-d[1], d[0]]); X, Y = p.X - r[0], p.Y - r[1]; u, q = (X * d[0] + Y * d[1]) / long, X * n[0] + Y * n[1]; v = np.clip(u, 0, 1); w = wide / 2 * np.clip(v * 7, 0, 1) ** 0.5 * (1 - v ** 1.9) ** 0.72; M = (u > 0.0) & (u < 1.0) & (np.abs(q) < w)
    up = 1 if n[0] * -0.45 + n[1] * 0.9 > 0 else -1; k = q * up / np.maximum(w, 1); t = 2.75 + back + 0.95 * (k > 0.05) + 0.9 * np.exp(-((v - 0.42) / 0.26) ** 2) * np.exp(-((k - 0.45) / 0.4) ** 2) - 0.8 * (np.abs(k) > 0.78) - 0.8 * (v < 0.12)
    vein = (np.abs(((u * long - np.abs(q) * 0.75) / 3.4) % 1) < 0.24) & (np.abs(q) > 1) & (np.abs(k) < 0.8) & (v > 0.12); t = np.where(vein, t - 0.75, t); t = np.where((np.abs(q) < 0.6) & (v < 0.88), 4.7 + back, t); p.lay(M, t)


def agave(seed=0, size=1.0, pal="agave", stalk=False):
    """A crown of thick leaves that end in a point, pale along their upper edge: straight up in the middle, lower to the sides, and three short ones that come forward."""
    p = Plant(72, 84, 12); j = lambda k, n: h(k, n, seed) - 0.5; z = size
    def spear(k, P, back, w=7.6, at=0.52, bright=2.3): p.leaf(np.array(P) * z, w * z, "point", back, at=at, side=0.62, rib=-0.8, body=2.6, bright=bright, root=1.2)
    for k, (a, long, back) in enumerate(((110, 23, -0.9), (71, 23, -0.9), (131, 23, -0.4), (50, 23, -0.5))): spear(k, way(a + 7 * j(k, 1), long * (1 + 0.12 * j(k, 2)), -8, 0, 3), back)
    if stalk:
        p.leaf(way(90, 35 * z, 3, 0, 4), 2.6, "spear", 0.2, rib=0, bright=0.8, at=0.4)
        for (x, y) in ((-5, 25), (5.5, 28), (-4, 32), (4, 35), (0, 39)):
            x, y = x * z, y * z; p.leaf([[0, y - 4], [x * 0.6, y - 3], [x, y]], 1.4, "spear", 0, rib=0)
            for (a, b) in ((-2.0, 0.4), (2.0, 0.2), (0, 1.9)): disc(p, x + a, y + b, 1.9, 1, 0.2 if b < 1 else 0.9)
    spear(8, way(91 + 6 * j(8, 1), 25, 2, 0, 3), 0.1, 8.2)
    for k, (a, long, back) in enumerate(((152, 21, 0.15), (28, 21, 0.05), (171, 18, 0.35), (9, 18, 0.25))): spear(k, way(a + 7 * j(k + 9, 1), long * (1 + 0.12 * j(k + 9, 2)), -10, 0, 4), back)
    for k, (x, y, w) in enumerate(((-10, -1.5, 8.6), (10.5, -1.5, 8.6), (0.4, -4, 9))): spear(k, [[0.12 * x, 8.5], [0.62 * x, 5.5], [x + 1.6 * j(k, 8), y]], 0.45, w, 0.40, 1.9)
    return p.rim().sheet(G[pal], SUN)


def disc(p, x, y, r, pal, light=0.0):
    """Something round: lit from the upper left."""
    d = np.hypot(p.X - x, p.Y - y); M = d < r; t = 3.0 + light - 1.9 * ((p.X - x) * 0.5 - (p.Y - y) * 0.8) / r; p.lay(M, t, pal, 1.0)


def fan(seed=0, size=1.0, pal="palm"):
    """A dwarf palm: the crown of the owner's palm, set on a short shaggy trunk: broad leaves that arch out from one heart, split along their lower edge, tall at the back, hanging in front."""
    p = Plant(84, 80, 12); j = lambda k, n: h(k, n, seed) - 0.5; z = size; bark = np.abs(p.X) < 3.2 + 0.9 * (p.Y < 3) - 0.6 * (p.Y > 8); M = bark & (p.Y >= -1.5) & (p.Y < 13 * z); p.lay(M, 2.2 - 0.35 * p.X + 1.2 * (((p.yy + (p.xx // 2) % 2 * 2) % 4) == 0) - 0.09 * p.Y, 1)
    hx, hy = 0.0, 14.0 * z
    for k, (x, y, up, w, back) in enumerate(((-6.5, 14, 13, 10, -1.0), (7.5, 13.5, 13, 10, -1.1), (0.5, 16.5, 11, 10.5, -0.55), (-16, 9, 13, 9.6, -0.35), (16.5, 8, 13, 9.6, -0.5), (-18.5, -2.5, 12, 9.6, 0.1), (19, -3.5, 12, 9.6, 0.0), (-11, -11.5, 6.5, 9.6, 0.4), (11.5, -12, 6, 9.6, 0.3))):
        x, y = (x + 3 * j(k, 1)) * z, (y + 2 * j(k, 2)) * z; p.leaf([[hx, hy], [hx + 0.55 * x, hy + up * z], [hx + x, hy + y]], w * z, "point", back, at=0.55, teeth=4.6 if k > 2 else 0, rib=-0.5, bright=2.3, side=0.30, body=2.7, root=1.9)
    return p.rim().sheet(G[pal], CAT)


def reeds(seed=0, size=1.0, pal="reed"):
    """Reeds: broad upright blades close together, and brown heads on straight stalks over them."""
    p = Plant(64, 80, 12); j = lambda k, n: h(k, n, seed) - 0.5
    for k, (x, a, long, bend) in enumerate(((-4, 100, 26, 8), (4, 80, 27, 8), (0, 91, 29, 4))): p.leaf(way(a + 5 * j(k, 1), long * size, bend, x, 1), 4.2, "blade", -0.8, at=0.7, rib=0, root=1.4)
    for k, (x, top) in enumerate(((-6, 25), (5.6, 23), (0.2, 30))):
        top = round((top + 4 * j(k, 7)) * size); x = round(x + j(k, 8)); p.leaf([[x * 0.6, 1], [x * 0.9, top * 0.5], [x, top]], 1.7, "spear", 0.4, rib=0, bright=0.4); c = np.abs(p.X - x); M = (c < 2) & (p.Y >= top) & (p.Y <= top + 8) & ~((c > 1) & ((p.Y == top) | (p.Y == top + 8))); p.lay(M, np.where(p.X < x, 3.6, np.where(p.X > x, 1.6, 2.6)) + 0.9 * ((p.X <= x) & (p.Y > top + 5)) - 0.6 * (p.Y < top + 2), 1); M = (c < 1) & (p.Y > top + 8) & (p.Y <= top + 11); p.lay(M, np.full(M.shape, 4.0, np.float32), 1)
    for k, (x, a, long, bend) in enumerate(((-6, 116, 23, 30), (6, 64, 22, 34), (-2.5, 103, 20, 14), (3.0, 78, 19, 16), (-5, 138, 16, 60), (5, 42, 16, 60), (0, 92, 14, 12))): p.leaf(way(a + 8 * j(k + 5, 1), long * size * (1 + 0.14 * j(k + 5, 2)), bend, x * 0.7, 1), 4.2, "blade", 0.45, at=0.66, rib=0, root=1.8)
    return p.rim().sheet(G[pal], CAT)


LUMPS = [[(-7.5, 15.5, 8.2, -0.6), (6.5, 17, 8.4, -0.7), (-1, 20, 7.6, -0.1), (-11, 8.5, 7.6, 0.0), (10.8, 9, 7.6, -0.3), (0, 10.5, 9.4, 0.3), (-6, 5.5, 6.8, 0.0), (6, 5.2, 6.8, -0.1)],
         [(-5, 17, 8.4, -0.3), (6, 14.5, 8.0, -0.6), (-10, 9.5, 7.8, 0.1), (9.5, 8, 7.4, -0.3), (1.5, 9.5, 8.8, 0.3), (-4.5, 5, 6.4, 0.0), (5.5, 5, 6.2, -0.1)],
         [(-8, 14, 8.0, -0.3), (0, 18.5, 8.2, -0.2), (8.5, 13.5, 8.0, -0.6), (-13.5, 7, 6.8, 0.0), (13.5, 7, 6.8, -0.3), (-4, 8.5, 8.4, 0.3), (6.5, 7.5, 7.8, 0.1)]]


def bush(seed=0, size=1.0, pal="tree", fruit=False, bloom=None):
    """
    A bush as the tree's crown is: leaves, hundreds of small ones, that all hang a little and look outward, laid row over row from the back and the bottom up; in lumps that are told only by their light, never by a line. Its edge is leaves.
    """
    p = Plant(76, 66, 12); lumps = [((cx + 1.6 * (h(k, 1, seed) - 0.5)) * size, cy * size, r * size * (0.94 + 0.14 * h(k, 2, seed)), b) for k, (cx, cy, r, b) in enumerate(LUMPS[seed % 3])]
    for x, a in ((-4, 112), (4, 66), (0, 92)): p.leaf(way(a, 7 * size, 4, x * 0.6, -1), 2.6, "spear", -1.4, rib=0, bright=0.4)
    leaves = []
    for k, (cx, cy, r, b) in enumerate(lumps):
        for m in range(int(r * r * 0.40)):
            q = np.sqrt((m + 0.5) / (r * r * 0.40)); a = m * 2.39996 + seed + k; x, y = cx + r * 0.94 * q * np.cos(a), cy + r * 0.88 * q * np.sin(a)
            u, v = (x - cx) / r, (y - cy) / r; lit = 4.75 + b - 3.5 * np.hypot(u + 0.28, v - 0.34) ** 1.1 + 0.85 * (h(m, k, seed) - 0.5); leaves.append((k, q, x, y, a, lit, u, v))
    for k in range(len(lumps)):
        for (_, q, x, y, a, lit, u, v) in sorted((l for l in leaves if l[0] == k), key=lambda l: -l[1]):
            d = np.array([u * 1.2 + 0.05, v * 0.9 - 0.50]); d = d / (np.linalg.norm(d) + 1e-6); X, Y = p.X - round(x), p.Y - round(y); s_, c = X * d[0] + Y * d[1], -X * d[1] + Y * d[0]; M = (s_ > -1.7) & (s_ < 2.9) & (np.abs(c) < 1.75 - 0.50 * np.maximum(s_, 0)); up = c * (1 if d[0] > 0 else -1)
            t = lit + 0.55 * (up > -0.2) - 0.75 * (up < -0.9) - 0.5 * (s_ > 1.6) - 0.5 * (s_ < -0.9); e = np.zeros_like(M); e[1:, :] |= M[:-1, :]; e[1:, 1:] |= M[:-1, :-1]; e &= p.on & ~M; p.t[e] -= 0.55; p.on |= M; p.t[M] = t[M]
    low = p.on & (p.Y < 5 * size); p.t[low] -= (1.5 * (1 - np.clip(p.Y / (5 * size), 0, 1)))[low]
    if fruit or bloom is not None:
        spots, tries = [], [(cx + r * (0.62 * h(m, k, 31 + seed) * np.cos(m * 2.4)), cy + r * (0.12 + 0.55 * h(m, k, 32 + seed) * np.sin(m * 2.4))) for m in range(9) for k, (cx, cy, r, b) in enumerate(lumps)]
        for (x, y) in tries:
            if y > 5 * size and p.on[int(p.oy - y) - 2, int(p.ox + x)] and all(np.hypot(x - a, (y - b) * 1.2) > (8.2 if fruit else 7.4) for a, b in spots): spots.append((x, y))
        for k, (x, y) in enumerate(spots[: 8 if fruit else 9]):
            if fruit:
                for (a, b) in ((-1.5, 0), (1.5, -0.6), (0.2, -2.6))[: 3 if k % 3 else 2]: disc(p, round(x + a), round(y + b), 1.65, 1, 0.0)
            else: flower(p, round(x), round(y), k)
    return p.rim().sheet(G[pal], BERRY if fruit else bloom if bloom is not None else G[pal], SUN)


BLOOM = ["..aa...", ".abba..", "aabcbb.", "abceebb", ".bceecd", "..bccd.", "...dd.."]
SMALL = [".aa.", "abbc", "bebc", ".cd."]


def flower(p, x, y, k):
    """A flower that lies open to the light: whole petals, the upper ones lightest, a warm heart; every third one small."""
    rows = SMALL if k % 3 == 2 else BLOOM; M, T, H_ = np.zeros_like(p.on), np.zeros_like(p.t), np.zeros_like(p.on)
    for j, r in enumerate(rows):
        for i, c in enumerate(r):
            if c == ".": continue
            a, b = p.oy - y - len(rows) // 2 + j, p.ox + x - len(r) // 2 + i; M[a, b] = True; T[a, b] = dict(a=5, b=4, c=3, d=2, e=3)[c]; H_[a, b] = c == "e"
    p.lay(M, T, 1, 1.0, 1.0); p.pal[H_] = 2


# Every design that goes into the game (export_plants.py), kind by kind.
KINDS = {
    "Fern": [("whole", lambda: fern(0)), ("small", lambda: fern(1, 0.80)), ("turned", lambda: fern(2, 0.92)), ("blue green", lambda: fern(3, 0.95, "hosta")), ("young", lambda: fern(4, 0.70))],
    "TallGrass": [("whole", lambda: tuft(0, 0.94)), ("small", lambda: tuft(1, 0.78)), ("turned", lambda: tuft(3, 0.88)), ("deep", lambda: tuft(5, 0.90, "fern"))],
    "DryGrass": [("in ear", lambda: tuft(2, 0.92, "straw", True)), ("whole", lambda: tuft(4, 0.90, "straw")), ("small", lambda: tuft(6, 0.74, "straw")), ("in ear, turned", lambda: tuft(7, 0.84, "straw", True))],
    "Broadleaf": [("whole", lambda: broad(0)), ("small", lambda: broad(1, 0.82)), ("green", lambda: broad(2, 0.94, "tree")), ("turned", lambda: broad(4, 0.90))],
    "Bush": [("green", lambda: bush(0, 0.90)), ("small", lambda: bush(1, 0.76)), ("broad", lambda: bush(2, 0.86)), ("turned", lambda: bush(4, 0.83)), ("in berry", lambda: bush(5, 0.86, fruit=True)), ("in berry, small", lambda: bush(1, 0.81, fruit=True)),
             ("in rose", lambda: bush(3, 0.86, bloom=ROSE)), ("in rose, broad", lambda: bush(2, 0.85, bloom=ROSE)), ("in may", lambda: bush(4, 0.88, bloom=WHITE)), ("in may, small", lambda: bush(0, 0.79, bloom=WHITE)), ("gold", lambda: bush(5, 0.83, "gold")), ("gold, small", lambda: bush(7, 0.76, "gold"))],
    "Reeds": [("whole", lambda: reeds(0, 0.86)), ("small", lambda: reeds(1, 0.74)), ("turned", lambda: reeds(3, 0.80))],
    "Agave": [("whole", lambda: agave(0)), ("small", lambda: agave(1, 0.80)), ("turned", lambda: agave(3, 0.90)), ("in flower", lambda: agave(2, 0.96, stalk=True))],
    "DwarfPalm": [("whole", lambda: fan(0)), ("small", lambda: fan(1, 0.82)), ("turned", lambda: fan(2, 0.92))],
}
_made = {}


def of(kind, k): return _made.setdefault((kind, k), None) or _made.__setitem__((kind, k), KINDS[kind][k][1]()) or _made[kind, k]


def sheets(): return [[(n, of(n, k)) for n, ks in row for k in range(len(KINDS[n]))] for row in ([("Fern", 0), ("TallGrass", 0)], [("Bush", 0)], [("Broadleaf", 0), ("DryGrass", 0)], [("Reeds", 0), ("Agave", 0), ("DwarfPalm", 0)])]


def put(im, s, x, y, tone=(0.60, 0.70, 0.66)):
    """A plant down on the ground with its foot at a place, and the shade under it."""
    X, Y = int(round(x)) - s.ox, int(round(y)) - s.oy; H, W = s.on.shape; a, b, c, d = max(0, -X), max(0, -Y), min(W, im.shape[1] - X), min(H, im.shape[0] - Y); q = im[Y + b:Y + d, X + a:X + c]
    m = s.cast[b:d, a:c]; q[m] = q[m] * np.asarray(tone); m = getattr(s, "deep", np.zeros_like(s.on))[b:d, a:c]; q[m] = q[m] * 0.78; m = s.on[b:d, a:c]; q[m] = s.rgb[b:d, a:c][m]


def board(path):
    from wonderkit import LOOKS, REPO, Image, figure
    import calm
    g = np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", "forest", "ground.png")).convert("RGB")).astype(np.float32); W, H = 560, 300; im = np.tile(g[100:260, 100:330], (3, 4, 1))[:H, :W].copy()
    im[232:] = np.tile(np.array([222, 182, 128], np.float32), (H - 232, W, 1)) * (1 + 0.05 * (field(*np.meshgrid(np.arange(W) * 1.0, np.arange(H - 232) * 2.0), 6, 3)[..., None] - 0.5))
    rgb, on, patch, ox, oy = calm.jungle_trees()[1]; t = calm.picture_of(rgb, on, ox, oy); t.cast = np.zeros_like(on); f = figure(LOOKS[1], "front", None, None); f.cast = np.zeros_like(f.on); put(im, t, 520, 66); put(im, f, 478, 64)
    for y, row, x0, step in zip((54, 124, 206, 286), sheets(), (26, 26, 26, 24), (48, 45, 52, 48)):
        for k, (n, s) in enumerate(row): put(im, s, x0 + step * k, y)
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * 3, H * 3), 0).save(path)


if __name__ == "__main__": board(sys.argv[1])
