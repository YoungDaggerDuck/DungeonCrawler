# What grows low, drawn again from nothing (23 December 2026; the owner: "for foliage, bushes, shrubs, etc. in general, redraw entirely and get more 2.5d/3d look. MUCH BETTER").
# Made as the whale's bones are (fossil.py), which the owner loves: every leaf is a real leaf in three directions, that leaves its root, rises, arches over and hangs, folded along its middle so that one half takes the
# light and the other does not; all of them are put together point by point and drawn in seven tones. So a fern is a crown one looks down into, its near fronds coming at one and its far ones going away.
#
#   python3 -I tools/mockups/plants.py out.png     a sheet of all of them, beside a tree and the explorer
#
# A place is (x, y) on the ground and z up from it, seen at (x, y - 0.8 z); the light comes from the upper left and above.

import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import field, shifted  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402

L = np.array([-0.52, -0.42, 0.74]); L = L / np.linalg.norm(L)
EYE = np.array([0, 0.62, 0.78])
RISE = 0.8

GREENS = {
    "wood": ramp("#142c2a", "#1e4634", "#2e663a", "#46883c", "#6cab40", "#9ecb4c", "#d2e76c"),
    "deep": ramp("#10262e", "#173e3c", "#235c48", "#357c50", "#54a058", "#84c266", "#b8de80"),
    "fresh": ramp("#1f3a24", "#2f5c2c", "#4a8232", "#6fa838", "#98c842", "#c2e054", "#eaf47e"),
    "dry": ramp("#33361f", "#50542a", "#727636", "#969a42", "#b8b850", "#d6d068", "#f0e890"),
    "blue": ramp("#15303a", "#1f4c52", "#2f6d6a", "#4a9182", "#74b498", "#a4d2ae", "#d4ecca"),
    "gold": ramp("#3e2220", "#643620", "#935324", "#c07a2c", "#dfa23a", "#f2c854", "#fcea8c"),
}


class Grown:
    """Leaves put together: of all that lie on a pixel the one nearest the eye shows, and a leaf throws a line of shade on the one behind it."""
    def __init__(self, wide=64, high=64, foot=14):
        self.W, self.H, self.ox, self.oy = wide, high, wide // 2, high - foot
        self.near = np.full((high, wide), -1e9); self.tone = np.zeros((high, wide)); self.who = np.zeros((high, wide), int); self.pal = np.zeros((high, wide), int); self.shade = np.zeros((high, wide), bool); self.n = 0

    def add(self, P, tone, pal=0, bias=0.0):
        P = P.reshape(-1, 3); tone = np.broadcast_to(np.ravel(tone), (len(P),)); self.n += 1
        u, v = np.round(P[:, 0] + self.ox).astype(int), np.round(P[:, 1] - P[:, 2] * RISE + self.oy).astype(int); k = P @ EYE + bias; ok = (u >= 0) & (u < self.W) & (v >= 0) & (v < self.H) & (P[:, 2] > -0.6)
        u_, v_, k, t = u[ok], v[ok], k[ok], tone[ok]; o = np.argsort(k, kind="stable"); u_, v_, k, t = u_[o], v_[o], k[o], t[o]; w = k > self.near[v_, u_]; u_, v_, k, t = u_[w], v_[w], k[w], t[w]
        self.near[v_, u_], self.tone[v_, u_], self.who[v_, u_], self.pal[v_, u_] = k, t, self.n, pal
        a, b = np.round(P[:, 0] + P[:, 2] * 0.45 + self.ox + 1).astype(int), np.round(P[:, 1] + P[:, 2] * 0.22 + self.oy).astype(int); ok = (a >= 0) & (a < self.W) & (b >= 0) & (b < self.H); self.shade[b[ok], a[ok]] = True

    def leaf(self, way, long, wide, rise=1.1, fall=-0.6, root=(0, 0, 0), shape="oval", fold=0.45, pal=0, light=0.0, teeth=0, rib=0.0, inner=4.0):
        """A leaf that goes out `way` (radians, 0 east, a quarter round south) from its root: how steeply it rises there and how it hangs at its tip (radians)."""
        n = int(long * 3) + 6; u = np.linspace(0, 1, n); a = rise + (fall - rise) * u ** 0.9; d = long / n; r, z = np.cumsum(np.cos(a)) * d, np.cumsum(np.sin(a)) * d
        c, s = np.cos(way), np.sin(way); mid = np.stack([root[0] + r * c, root[1] + r * s, root[2] + z], 1); T = np.stack([np.cos(a) * c, np.cos(a) * s, np.sin(a)], 1); S = np.array([-s, c, 0.0]); N = np.cross(T, np.broadcast_to(S, T.shape)); N *= np.sign(N[:, 2:3] + 1e-9)
        w = {"oval": np.sin(np.pi * np.clip(u * 0.94 + 0.05, 0, 1)) ** 0.75, "blade": (1 - u) ** 0.7 * np.clip(u * 9 + 0.5, 0, 1), "heart": np.clip(u * 5, 0, 1) ** 0.6 * (1 - u ** 1.8) ** 0.8, "spear": np.clip(0.55 + u * 1.6, 0, 1) * (1 - u ** 2.4) ** 0.9, "frond": np.clip(u * 6, 0, 1) * (1 - u ** 1.6) ** 0.75}[shape] * wide / 2
        if teeth: w = w * (0.42 + 0.58 * (np.sin(u * long * 2 * np.pi / teeth) > -0.25))
        q = np.linspace(-1, 1, max(5, int(wide * 3))); P = mid[:, None] + S[None, None] * (w[:, None] * q[None])[..., None] + N[:, None] * (fold * np.abs(q)[None] * w[:, None])[..., None]
        side = np.where(q < 0, 1, -1); m = N[:, None] + S[None, None] * (fold * side)[None, :, None] ; m = np.broadcast_to(m, P.shape) / (np.linalg.norm(m, axis=-1, keepdims=True) + 1e-9)
        lit = m @ L; t = 1.3 + 3.9 * np.clip(lit, -0.2, 1) + light; back = (m @ EYE) < 0; t = np.where(back, t - 1.3, t)
        t = t - 1.7 * np.clip(1 - np.hypot(P[..., 0], P[..., 1]) / (inner * 2.2), 0, 1) * np.clip(1 - P[..., 2] / (inner * 1.8), 0, 1)               # down in its heart it is dark
        if rib: t = np.where(np.abs(q)[None] * w[:, None] < 0.5, t + rib, t)
        self.add(P, t, pal)

    def ball(self, x, y, z, r, pal, light=0.0):
        """Something round: a berry, the heart of a flower."""
        a, b = np.meshgrid(np.linspace(0, 2 * np.pi, 24), np.linspace(-1.5, 1.5, 12)); n = np.stack([np.cos(a) * np.cos(b), np.sin(a) * np.cos(b), np.sin(b)], -1); self.add(np.array([x, y, z]) + n * r, 2.6 + 2.6 * (n @ L) + light, pal, 0.8)

    def sheet(self, *pals):
        on = self.near > -1e8; t = self.tone.copy(); w = self.who; k = np.where(on, self.near, -99)
        for dx, dy, by in ((1, 1, 0.9), (0, 1, 0.7), (1, 0, 0.35)):                                                     # shade from the leaf above it
            o = shifted(w, dx, dy, 0); f = shifted(k, dx, dy, -99); t = np.where(on & (o != w) & (o > 0) & (f > k + 1.1), t - by, t)
        up = shifted(on, 0, 1); t = np.where(on & ~up, t + 0.45, t)
        few = on & (sum((shifted(on, i, j)).astype(int) for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))) == 0); on = on & ~few
        P = np.stack([np.asarray(p, np.float32) for p in pals]); s = Sheet(self.W, self.H, self.ox, self.oy); s.on[:] = on; s.rgb[:] = P[self.pal, np.clip(np.round(t), 0, 6).astype(int)]; s.cast = self.shade; return s


# ------------------------------------------------------------------------------------------------------------ the kinds

def fern(seed=0, size=1.0, pal="wood"):
    """A crown of fronds that rise, arch over and hang, toothed along both sides; the young ones in its heart stand up."""
    g = Grown(72, 66, 16); n = 8 + seed % 2
    for k in range(n):
        a = 2 * np.pi * (k + 0.3 * h(k, 1, seed)) / n + seed + 0.2; g.leaf(a, (20 + 5 * h(k, 2, seed)) * size, 8.6 * size, 1.12 + 0.2 * h(k, 3, seed), -0.85, shape="frond", teeth=3.4, fold=0.42, rib=-1.2, light=0.35 + 0.8 * (h(k, 4, seed) - 0.5), inner=4.5)
    for k in range(3): g.leaf(k * 2.1 + seed + 0.5, 12 * size, 5.6 * size, 1.45, 0.2, shape="frond", teeth=3.4, fold=0.3, light=1.0, rib=-0.9)
    return g.sheet(GREENS[pal])


def tuft(seed=0, size=1.0, pal="fresh", n=26, ears=False):
    """Long grass: thin blades from one root, the outer ones bent right over."""
    g = Grown()
    for k in range(n):
        out = h(k, 1, seed); a = k * 2.399 + seed; g.leaf(a, (11 + 10 * h(k, 2, seed)) * size, 2.6, 1.50 - 0.45 * out, 0.9 - 2.0 * out, root=(np.cos(a) * 2.2, np.sin(a) * 1.6, 0), shape="blade", fold=0.25, light=0.9 * (h(k, 3, seed) - 0.4), inner=5)
    if ears:
        for k in range(5):
            a = k * 1.3 + seed; x, y, z = 3.5 * np.cos(a) + 3, 2.4 * np.sin(a), 21 + 4 * h(k, 5, seed)
            for q in np.linspace(0, 1, 6): g.ball(x * (0.6 + 0.5 * q), y, z + q * 5.5, 1.3 - 0.4 * q, 1, 0.6)
    return g.sheet(GREENS[pal], GREENS["dry"])


def broad(seed=0, size=1.0, pal="deep"):
    """Broad leaves, heart-shaped, each on its stalk, a pale line down its middle: the low ones lie out over the ground, the high ones stand."""
    g = Grown(); n = 9 + seed % 3
    for k in range(n):
        low = k < n * 0.6; a = k * 2.399 + seed; rise, fall = (0.75, -0.55) if low else (1.25, -0.15); g.leaf(a, (15.5 if low else 14) * size, (10.5 - 1.5 * h(k, 2, seed)) * size, rise, fall, root=(0, 0, 1 + 3 * (not low)), shape="heart", fold=0.30, rib=1.1, light=0.2 + 0.7 * (h(k, 3, seed) - 0.5) + 0.3 * (not low), inner=5)
    return g.sheet(GREENS[pal])


def bush(seed=0, size=1.0, pal="wood", fruit=None, bloom=None):
    """A bush: a low round mass of small leaves laid over each other like scales, that all look outward and hang a little, in three or four lumps with a dark way in between them."""
    g = Grown(72, 64, 14); q0 = seed % 3; lumps = [[(-8.0, 0.5, 5.2, 8.0), (7.6, 1.0, 5.6, 8.4), (-0.6, -3.0, 9.0, 8.8), (1.6, 5.2, 3.8, 7.4)], [(-7.4, 1.6, 6.4, 8.6), (7.4, -1.0, 7.6, 8.4), (3.4, 5.0, 3.8, 7.6), (-2.0, -4.0, 7.0, 8.0)], [(-9.4, 0.8, 4.4, 7.2), (0.4, 0.4, 7.4, 9.4), (9.4, 1.4, 4.4, 7.4), (-3.4, 5.4, 3.4, 6.8)]][q0]
    for j, (cx, cy, cz, r) in enumerate(lumps):
        cx, cy, cz, r = cx * size, cy * size, cz * size, r * size * (0.92 + 0.16 * h(j, 8, seed)); n = int(46 * (r / 8.5) ** 2)
        a, b = np.meshgrid(np.linspace(0, 2 * np.pi, 60), np.linspace(-0.9, 1.5, 34)); N = np.stack([np.cos(a) * np.cos(b), np.sin(a) * np.cos(b), np.sin(b)], -1); g.add(np.array([cx, cy, cz]) + N * r * 0.84, 0.6 + 0.8 * (N @ L), 0)      # the dark between the leaves
        for k in range(n):
            q = 1 - (k + 0.5) / n * 1.62; f = k * 2.39996 + seed; c = np.sqrt(max(0, 1 - q * q)); m = np.array([np.cos(f) * c, np.sin(f) * c, q])
            if m[2] < -0.62 or m @ EYE < -0.35: continue
            p = np.array([cx, cy, cz]) + m * r * 0.86; lit = m @ L; way = np.arctan2(m[1], m[0]); g.leaf(way + 0.5 * (h(k, 6, seed) - 0.5), 4.6 * size ** 0.5, 4.4 * size ** 0.5, 0.55 + 0.75 * m[2], -0.25 + 0.55 * m[2], root=tuple(p), shape="heart", fold=0.35, light=-1.3 + 2.5 * lit + 0.7 * (h(k, j, seed) - 0.5), inner=0.01)
            if fruit and (k * 5 + j * 3 + seed) % 8 == 0 and m @ EYE > 0.2: o = p + m * 2.6; g.ball(*o, 1.5, 1)
            if bloom and (k * 5 + j * 4 + seed) % 9 == 0 and m @ EYE > 0.1:
                o = p + m * 3.2
                for w in range(5): g.leaf(w * 1.257 + k, 2.7, 2.4, 0.35, 0.1, root=tuple(o), shape="oval", fold=0.1, pal=1, light=1.1, inner=0.01)
                g.ball(*(o + m * 0.9), 0.9, 2, 1)
    second = {"berry": ramp("#4a1420", "#741c2c", "#a42836", "#d23c3c", "#ee6448", "#ff9a6c", "#ffe0c0"), "blue": ramp("#1c1c4a", "#2a2e74", "#3c48a4", "#566ccc", "#7e98e6", "#b0c6f8", "#eef6ff")}.get(fruit) or bloom or GREENS[pal]
    return g.sheet(GREENS[pal], second, GREENS["gold"])


def agave(seed=0, size=1.0, pal="blue", stalk=False):
    """A rosette of thick spears, for dry places: each a trough with a pale edge, the near ones coming at whoever looks."""
    g = Grown(72, 76, 16); n = 13
    for k in range(n):
        up = k / n; a = k * 2.399 + seed; g.leaf(a, (17 - 4 * up) * size, (5.8 - 0.8 * up) * size, 0.42 + 0.95 * up, 0.28 + 0.8 * up, root=(1.5 * np.cos(a), 1.5 * np.sin(a), 0.5 + up * 2), shape="spear", fold=0.55, light=0.25 + 0.5 * (h(k, 3, seed) - 0.5), inner=5)
    if stalk:
        for z in np.arange(8, 40, 0.8): g.ball(1.5 * np.sin(z / 16), 0, z, 0.9, 0, -0.4)
        for k in range(10): z = 26 + k * 1.6; a = k * 2.4; r = 5.5 * (1 - k / 12); g.leaf(a, r, 1.6, 0.7, 0.3, root=(1.5 * np.sin(z / 16), 0, z), shape="blade", fold=0.2, light=0.4); g.ball(1.5 * np.sin(z / 16) + np.cos(a) * r * 0.9, np.sin(a) * r * 0.9, z + r * 0.55, 1.4, 1, 0.8)
    return g.sheet(GREENS[pal], GREENS["gold"])


def fan(seed=0, size=1.0, pal="fresh"):
    """A dwarf palm: stiff fans of narrow leaves, each on a stalk of its own."""
    g = Grown(84, 76, 18)
    for k in range(6):
        a = 2 * np.pi * (k + 0.3 * h(k, 1, seed)) / 6 + seed + 0.3; up = 0.95 + 0.35 * h(k, 2, seed); d = 11 * size; root = np.array([np.cos(a) * np.cos(up) * d, np.sin(a) * np.cos(up) * d, np.sin(up) * d]); g.leaf(a, d, 1.8, up, up, shape="spear", fold=0.1, light=-1.2)
        for j in range(-3, 4): g.leaf(a + j * 0.44, (12.5 - 0.8 * abs(j)) * size, 2.3 * size, up - 0.25 - 0.10 * abs(j), -0.60, root=tuple(root), shape="spear", fold=0.55, light=0.5 - 0.35 * (abs(j) % 2) + 0.9 * (h(k, 3, seed) - 0.5), inner=3)
    return g.sheet(GREENS[pal])


def reeds(seed=0, size=1.0, pal="deep"):
    """Reeds at the water: tall blades close together, and brown heads over them."""
    g = Grown(56, 76, 12)
    for k in range(17):
        a = k * 2.399 + seed; out = h(k, 1, seed); g.leaf(a, (22 + 9 * h(k, 2, seed)) * size, 2.8, 1.54 - 0.16 * out, 1.25 - 1.5 * out, root=(np.cos(a) * 5, np.sin(a) * 2.4, 0), shape="blade", fold=0.3, light=0.8 * (h(k, 3, seed) - 0.4), inner=6)
    for k in range(4):
        x, y, z = -6 + 4.2 * k, 1.5 * np.sin(k * 2.0 + seed), 21 + 7 * h(k, 6, seed)
        for q in np.arange(0, z, 0.7): g.ball(x, y, q, 0.6, 0, -0.4)
        for q in np.arange(0, 6, 0.6): g.ball(x, y, z + q, 1.7, 1, -0.5)
    return g.sheet(GREENS[pal], ramp("#2a1816", "#43251c", "#623722", "#84502c", "#a86e3c", "#c89256", "#e6bc80"))


ROSE = ramp("#6a2450", "#98346c", "#c44e88", "#e274a2", "#f4a0bc", "#fdc8d6", "#fff0f2")
WHITE = ramp("#6a7494", "#8e9ab4", "#b2bdd0", "#d2dae4", "#e8ecf0", "#f8f8f6", "#ffffff")
SUN = ramp("#7a3c1a", "#a85c1e", "#d28626", "#ecae34", "#f8ce4c", "#fee67c", "#fff8c8")


def of(name, k=0):
    """A plant by its kind, kept once it is made: `k` which of that kind."""
    if (name, k) not in _made:
        _made[name, k] = {"fern": lambda: fern(k, (1.0, 0.82, 0.92)[k % 3], ("wood", "wood", "deep")[k % 3]), "tuft": lambda: tuft(k, (0.95, 0.75, 0.85)[k % 3], "fresh"), "eared": lambda: tuft(k + 2, 0.95, "dry", ears=True), "dry": lambda: tuft(k + 4, (0.8, 0.95, 0.7)[k % 3], "dry"),
            "broad": lambda: broad(k, (0.95, 0.80, 0.90)[k % 3], ("deep", "deep", "wood")[k % 3]), "bush": lambda: bush(k, (0.95, 0.78, 0.86)[k % 3], ("wood", "deep", "wood")[k % 3]), "berry": lambda: bush(k + 2, 0.88, "wood", fruit="berry"), "rose": lambda: bush(k + 3, 0.88, "wood", bloom=ROSE), "may": lambda: bush(k + 4, 0.88, "deep", bloom=WHITE),
            "goldbush": lambda: bush(k + 5, 0.85, "gold"), "agave": lambda: agave(k, (0.95, 0.75, 0.85)[k % 3]), "stalk": lambda: agave(k + 2, 0.95, stalk=True), "fan": lambda: fan(k, (0.95, 0.78, 0.86)[k % 3], ("wood", "fresh", "wood")[k % 3]), "reeds": lambda: reeds(k, (0.95, 0.78, 0.86)[k % 3])}[name]()
    return _made[name, k]


_made = {}


def all_():
    return [("fern", [fern(0), fern(1, 0.85), fern(2, 1.1, "deep")]), ("tuft", [tuft(0), tuft(1, 0.8), tuft(2, 1.05, "dry", ears=True)]), ("broad", [broad(0), broad(1, 0.85), broad(2, 1.0, "wood")]),
            ("bush", [bush(0), bush(1, 0.85, "deep"), bush(2, 1.0, "wood", fruit="berry"), bush(3, 1.0, "wood", bloom=ROSE), bush(4, 0.95, "deep", bloom=WHITE), bush(5, 1.0, "gold"), bush(6, 1.05, "fresh", bloom=SUN)]),
            ("dry", [agave(0), agave(1, 0.8), agave(2, 1.0, stalk=True), fan(0), fan(1, 0.85), tuft(4, 0.9, "dry")]), ("reeds", [reeds(0), reeds(1, 0.85)])]


def put(im, s, x, y, tone=(0.60, 0.68, 0.70)):
    """A plant down on the ground with its foot at a place, and the shade it throws."""
    X, Y = int(round(x)) - s.ox, int(round(y)) - s.oy; H, W = s.on.shape; a, b, c, d = max(0, -X), max(0, -Y), min(W, im.shape[1] - X), min(H, im.shape[0] - Y)
    q = im[Y + b:Y + d, X + a:X + c]; m = s.cast[b:d, a:c]; q[m] = q[m] * np.asarray(tone); m = s.on[b:d, a:c]; q[m] = s.rgb[b:d, a:c][m]


if __name__ == "__main__":
    from wonderkit import LOOKS, REPO, Image, figure, sprite
    g = np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", "forest", "ground.png")).convert("RGB")).astype(np.float32); im = np.tile(g[100:260, 100:330], (2, 3, 1))[:264, :480].copy()
    import calm
    rgb, on, patch, ox, oy = calm.jungle_trees()[1]; t = calm.picture_of(rgb, on, ox, oy); t.cast = np.zeros_like(on); f = figure(LOOKS[1], "front", None, None); f.cast = np.zeros_like(f.on)
    rows = all_(); y = 48; put(im, t, 440, 92); put(im, f, 404, 88)
    for name, items in rows[:3]:
        for k, s in enumerate(items): put(im, s, 30 + {"fern": 0, "tuft": 130, "broad": 250}[name] + 42 * k, y)
    for k, s in enumerate(rows[3][1]): put(im, s, 34 + 52 * k, 118)
    for k, s in enumerate(rows[4][1] + rows[5][1]): put(im, s, 34 + 54 * k, 196)
    old = [sprite("sprites/%s-0.*.png" % n) for n in ("fern", "tallgrass", "fanleaf", "bush")]
    for k, s in enumerate(old): s.cast = np.zeros_like(s.on); put(im, s, 34 + 40 * k, 250)
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((1920, 1056), 0).save(sys.argv[1])
