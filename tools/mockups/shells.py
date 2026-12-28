# The layers of a mass of rock (28 December 2026, milestone 25; the plan's step 3: "In is the new down"): whoever digs into a mass of rock comes from the land's own rock into rimstone, then slate, then deeprock at its heart. All of it has the game's own shape of wall; what is new is what the stone is made of, what one walks on, what stands there, and the light.
#
#   rimstone   what dripping water built: pans of clear water behind thin pale rims, dripstone, cups of cave pearls
#   slate      what a sea left between leaves of stone: shells turned to bronze and opal, prints of what lived in it, a fern rolled up like the shells
#   deeprock   what never saw light: rock polished by its own weight, crystals, round stones with a hollow full of them, flowers of stone
#
#   python3 -I tools/mockups/stage_maps.py shells && SANDBOX_STAGES=shells tools/check.sh --plain StageShots.StagesInLayers && python3 -W ignore tools/mockups/shells.py out-folder [bare] [rimstone] [slate] [deeprock] [whole]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
import caveforms as C  # noqa: E402
import garden as G  # noqa: E402
import grounds as N  # noqa: E402
import picks as P_  # noqa: E402
from borderland2 import Land, tinted  # noqa: E402
from stage_maps import SHELLS  # noqa: E402

F = np.float32
A = lambda *c: np.asarray(ramp(*c), F)

# each rock, darkest to lightest, as a wall has it, and as a ground has it
WALLS = dict(slate=A("#10161f", "#18202e", "#222d3e", "#2e3b50", "#3c4d65", "#4f637d", "#6c829b"), deeprock=A("#14080f", "#200e18", "#2e1624", "#3f2032", "#532c42", "#6b3e55", "#8c5a70"))
FLOORS = dict(slate=(A("#38455b", "#414f66", "#4a5971", "#56677f", "#677a92"), A("#303c50", "#38465a", "#415065", "#4c5c73", "#5b6d84")), deeprock=(A("#38222f", "#432938", "#4f3142", "#5e3c4f", "#735064"), A("#301c28", "#39222f", "#432a38", "#503344", "#614256")))


def cells2(X, Y, size, seed, jitter=0.82, near=3.2):
    """Pieces that lie side by side: for each place a number for the piece it is in and one for the piece across its nearest edge, how far that edge is (with the corners rounded off by about `near`), which way it lies, and the middle of its piece."""
    i, j = np.floor(X / size).astype(int), np.floor(Y / size).astype(int); a = np.full(X.shape, 1e9, F); px, py, own = np.zeros(X.shape, F), np.zeros(X.shape, F), np.zeros(X.shape, F); S = []
    for q in range(-2, 3):
        for p in range(-2, 3): I, J = i + p, j + q; u, v = (I + 0.5 + jitter * (N.hash_(I, J, seed) - 0.5)) * size, (J + 0.5 + jitter * (N.hash_(I, J, seed + 1) - 0.5)) * size; S.append((u.astype(F), v.astype(F), N.hash_(I, J, seed + 2)))
    for (u, v, o) in S: d = (X - u) ** 2 + (Y - v) ** 2; m = d < a; a = np.where(m, d, a); px, py, own = np.where(m, u, px), np.where(m, v, py), np.where(m, o, own)
    e, soft, other, dx, dy = np.full(X.shape, 1e9, F), np.zeros(X.shape, F), np.zeros(X.shape, F), np.zeros(X.shape, F), np.zeros(X.shape, F)
    for (u, v, o) in S:
        g = np.hypot(u - px, v - py); ok = g > 0.01; t = np.where(ok, ((X - u) ** 2 + (Y - v) ** 2 - a) / (2 * np.maximum(g, 0.01)), 1e9); soft += np.exp(-np.minimum(t, 60) / near) * ok; m = t < e; e = np.where(m, t, e); other = np.where(m, o, other); dx, dy = np.where(m, (u - px) / np.maximum(g, 0.01), dx), np.where(m, (v - py) / np.maximum(g, 0.01), dy)
    return own, other, np.maximum(0, -near * np.log(np.maximum(soft, 1e-9))), e, dx, dy, px, py


def scales(X, Y, size, seed, order=None, jitter=0.62, broad=(0.70, 0.90)):
    """Round pieces that lie over one another like the scales of a fish: for each place the one that lies uppermost there, a number for it, how far its edge or that of one lying over it is, and its middle. `order(u, v)`: which lies over which, the greatest uppermost; by chance if it is not said."""
    i, j = np.floor(X / size).astype(int), np.floor(Y / size).astype(int); S = []
    for q in range(-2, 3):
        for p in range(-2, 3): I, J = i + p, j + q; u, v = ((I + 0.5 + jitter * (N.hash_(I, J, seed) - 0.5)) * size).astype(F), ((J + 0.5 + jitter * (N.hash_(I, J, seed + 1) - 0.5)) * size).astype(F); o = N.hash_(I, J, seed + 2); R = size * (broad[0] + (broad[1] - broad[0]) * N.hash_(I, J, seed + 3)); z = (order(u, v) if order else 0) + 0.35 * o; w = np.arctan2(Y - v, X - u); n = np.round(R * 0.55); c = R - np.hypot(X - u, Y - v) - 0.9 * (1 - np.abs(np.sin(w * n * 0.5 + 6 * o))); S.append((u, v, o, z, c))
    best = np.full(X.shape, -1e9, F); own, px, py, inn = np.zeros(X.shape, F), np.zeros(X.shape, F), np.zeros(X.shape, F), np.full(X.shape, -1e9, F)
    for (u, v, o, z, c) in S: s = np.where(c > 0, 1000 + z, c); m = s > best; best = np.where(m, s, best); own, px, py, inn = np.where(m, o, own), np.where(m, u, px), np.where(m, v, py), np.where(m, c, inn)
    near = inn.copy(); top = best - 1000
    for (u, v, o, z, c) in S: over = (z > top + 1e-6) & (c <= 0); near = np.where(over, np.minimum(near, -c), near)
    return own, near, px, py


# ------------------------------------------------------------------------------------------------------------ what one walks on

def slate(X, Y, r=None, seed=1):
    """Leaves of stone, thin and broad, one lying over another: the upper one's edge is lit where it looks to the light, and shades the leaf under it on its other side. Here and there a leaf has split again."""
    r = FLOORS["slate"][0] if r is None else r; x, y = X + 2.6 * (field(X, Y, 11, 811) - 0.5) * 2 + 0.35 * Y, Y + 2.2 * (field(X, Y, 9, 812) - 0.5) * 2; t = np.full(X.shape, 4.0, F)
    for (size, s, strong, there) in ((21.0, 801, 1.0, None), (10.5, 805, 0.55, (0.56, 0.62))):
        own, other, _, e, dx, dy, _, _ = cells2(x, y * 1.12, size, s); over = own > other; up = dx * 0.6 + dy < -0.1; k = strong * (1.0 if there is None else N.smooth(*there, field(X, Y, 21, 806)))
        t = t + k * (0.9 * (own - 0.5)); t = np.where(over & up & (e < 1.0), t + 1.5 * k, t); t = np.where(~over & up & (e < 1.25), t - 2.3 * k, t); t = np.where(over & ~up & (e < 0.7), t - 0.8 * k, t)
    return N.tones(N.fine(r), t)


def deep(X, Y, r=None, seed=1):
    """Rock that its own weight has polished: smooth, a bloom of light on it, bands in it as in agate, close together in one place and gone in another; now and then a fleck of gold."""
    r = FLOORS["deeprock"][0] if r is None else r; v = 5.4 * field(X, Y * 1.15, 58, 821) + 1.5 * field(X, Y, 21, 822) + 0.25 * field(X, Y, 8, 823); there = N.smooth(0.44, 0.58, field(X, Y * 1.2, 34, 824)); q = np.mod(v * 2.6, 1.0); g = np.hypot(np.gradient(v, axis=1), np.gradient(v, axis=0)) * 2.6 + 1e-4; w = 0.62 * g
    t = 4.0 + 1.5 * (field(X * 1.0, Y * 1.3, 40, 825) - 0.5) * 2; band = np.where(q < w * 1.6, 1.3, np.where((q > 0.24) & (q < 0.24 + 1.4 * w), 0.8, np.where((q > 0.40) & (q < 0.40 + 1.4 * w), -1.0, 0.0))); t = t + band * there; return N.tones(N.fine(r), t)


# prints in the slate: what lived in that sea, pressed flat. `b` where it lies deeper, `a` its line, `c` where the light takes hold of an edge
PRINTS = dict(
    fish=("......aaaa......a", "...aaa.c..aaa..aa", ".aa.a.a.a.a.aaaa.", "a.b.aaaaaaaaaaab.", ".aa.a.a.a.a.aaaa.", "...aaa.c..aaa..aa", "......aaaa......a"),
    three=("...aaaaa...", "..acccaba..", ".aa.aaa.aa.", ".a..aca..a.", "aaaaacaaaaa", "a.a.aca.a.a", "aaaaacaaaaa", "a.a.aca.a.a", ".aaaacaaaa.", ".a.aacaa.a.", "..aaacaaa..", "...a.a.a...", "....aaa...."),
    leaf=(".....a.....", "....aca....", "...a.a.a...", "..aa.a.aa..", ".a.a.a.a.a.", ".aa.aaa.aa.", "a..a.a.a..a", "aa..aaa..aa", ".aa..a..aa.", "...a.a.a...", ".....a.....", "......a....", "......a...."),
    coil=("..aaaaa..", ".acc..aa.", "aca.aa..a", "ac.a..a.a", "aa.a.aa.a", ".a..a..aa", ".aa...aa.", "..aaaaa.."),
)


def fernprint(n=17, bend=0.10, wide=6.0):
    """A frond pressed in the stone: a stalk, and leaflets down both sides that grow shorter toward its tip."""
    w, tall = int(2 * wide + 5), n + 3; m = np.full((tall, w), ".", "<U1"); c = w // 2 - int(bend * n * 0.5)
    for k in range(n):
        y = tall - 2 - k; x = c + bend * k * k / n * 1.6; m[y, int(round(x))] = "a"; L = wide * min(1.0, 0.45 + k / 5.0) * (1 - (k / n) ** 1.5)
        if k % 2 == 0 and k > 1:
            for s in (-1, 1):
                for q in range(1, int(round(L)) + 1): a, b = int(round(y - 0.42 * q)), int(round(x + s * q)); 0 <= a < tall and 0 <= b < w and m.__setitem__((a, b), "c" if q < L * 0.6 and s < 0 else "a")
    return tuple("".join(r) for r in m)


PRINTS["fern"] = fernprint(); PRINTS["fern2"] = fernprint(14, -0.16, 5.0)


# ------------------------------------------------------------------------------------------------------------ the place

class Shells(Land):
    """The way in. The first map is Mossdeep's rock and rimstone; what of the rimstone is slate and what deeprock is told by how far in it lies, by the same wandering line."""

    def __init__(self, cut=None):
        Place.__init__(self, "shells"); self.name_ = "shells"; self.X, self.Y = self.xx.astype(F), self.yy.astype(F); X, Y = self.X, self.Y; g = np.array([list(r) for r in self.map]); self.g = g; self.floor_t = np.isin(g, list("j;")); rock = self.area(self.at_("k%")); self.rock = rock; self.wall = rock | shifted(rock, 0, -8); self.floor = ~self.wall; self.stone[:] = True; self.rays[:] = 0; self.day[:] = 0
        self.puffs, self.bath, self.stands, self.hot = [], [], [], np.zeros((self.H, self.W), F); self.ty, self.tx = np.mgrid[0:self.th, 0:self.tw]; f = lambda size, q: field(self.tx + 60.0, self.ty + 60.0, size, q).astype(F) - 0.5; self.deep_t = self.ty + 3.0 * f(5.5, 502) * 2 + 1.6 * f(2.4, 503); self.shell_t = np.where(g == "k", 0, np.where(g == "j", 0, 1)) + (self.deep_t > SHELLS[1]) + (self.deep_t > SHELLS[2]); self.own_, self.items = self.items, []; self.game = self.img.copy()
        big = lambda m: np.repeat(np.repeat(m, 16, 0), 16, 1)[:self.H, :self.W]
        # which rock a pixel is of: by its tile; a wall's top is drawn half a tile up, so it asks the tile it belongs to
        S = big(self.shell_t); up = np.vstack([S[8:], S[-8:]]); face = rock & ~shifted(rock, 0, -16); self.face = face; self.shell = np.where(self.floor | face, S, np.where(rock, up, up)); lum = self.game @ np.array([0.30, 0.59, 0.11], F); self.lum = lum
        # the shade the walls throw on the ground is the game's own
        l = cv2.GaussianBlur(self.game.mean(2), (0, 0), 1.2); s = np.ones_like(l); m = (self.shell >= 1) & self.floor; s[m] = np.clip(l[m] / np.percentile(l[m], 60), 0.45, 1.0); near = cv2.distanceTransform(self.floor.astype(np.uint8), cv2.DIST_L2, 5); self.shade = np.where((s > 0.90) | (near > 9), 1.0, s); self.off = near
        self.floors(); self.walls(); self.big = big

    def floors(self):
        X, Y = self.X, self.Y; free = self.floor_t & (self.shell_t == 2)
        for (k, make, name, seed) in ((2, slate, "slate", 831), (3, deep, "deeprock", 841)):
            m = (self.shell == k) & self.floor
            if not m.any(): continue
            r = FLOORS[name]; img = make(X, Y); T = N.blobs(self.tw, self.th, seed, 7, 0.75, 1.3, 2.3, self.floor_t & (self.shell_t == k)); img = N.laid(img, T, lambda x, y: make(x, y, r[1]), X, Y, seed); q = m & self.edge(k, seed + 5); self.img[q] = img[q]
        g = self.shade[..., None]; m = (self.shell >= 2) & self.floor; self.img[m] *= np.broadcast_to(g, self.img.shape)[m]

    def edge(self, k, seed):
        """Where one layer ends and the next begins, on the ground: by the tiles, its corners round."""
        D = N.inside(self.shell_t >= k, self.X, self.Y, seed, 5.0, (6.0, 3.0)); return D + 2.0 * (N.hash_(self.X, np.floor(self.Y / 2), seed + 9) - 0.5) > 0

    def walls(self):
        """The game's own wall in another stone: its shape and its light and shade are kept; on its face lies what the stone is like."""
        X, Y = self.X, self.Y; lum = self.lum; a = np.percentile(lum[(self.shell == 1) & self.wall & (lum > 12)], 2); b = np.percentile(lum[(self.shell == 1) & self.wall], 99.4); t = np.clip((lum - a) / (b - a), 0, 1); dark = np.clip(lum / max(a, 1), 0, 1)
        # slate: leaves on edge, like books in a shelf that has sunk
        m = self.wall & (self.shell == 2); lines = np.array([0, 3, 5, 9, 11, 14, 18, 20, 23, 27, 29, 32, 36, 38, 41, 45, 48]); y = Y + 2.4 * (field(X, Y * 0.5, 20, 851) - 0.5) * 2 + 1.0 * (field(X, Y, 7, 852) - 0.5) * 2; q = np.mod(y, 48); L = np.clip(np.searchsorted(lines, q, side="right") - 1, 0, 15); at = q - lines[L]; left = lines[L + 1] - q; row = L + 16 * np.floor(y / 48).astype(int); long = 9 + 14 * N.hash_(row, 3, 853); part = np.floor((X + 40 * N.hash_(row, 5, 854)) / long); own = N.hash_(row, part, 855); joint = np.mod(X + 40 * N.hash_(row, 5, 854), long) < 1.0
        smooth_t = cv2.GaussianBlur(np.where(self.wall, t, 0).astype(F), (0, 0), 2.0) / np.maximum(cv2.GaussianBlur(self.wall.astype(F), (0, 0), 2.0), 0.2); w = 1.4 + 2.6 * smooth_t + 1.5 * (own - 0.5) + 1.25 * (at < 1.0) * (own > 0.35) - 1.35 * (left <= 1.0) * (own > 0.25) - 1.0 * joint; top = 6.0 * t; T = np.where(self.face, w, 0.35 * top + 0.65 * (0.6 + 5.0 * smooth_t) + 0.55 * (own - 0.5) + 0.45 * (at < 1.0)); self.img[m] = (N.tones(N.fine(WALLS["slate"]), 2 * np.clip(T, 0, 6)) * dark[..., None])[m]
        # deeprock: the same stones as everywhere, but each is cut, and here and there a point in it catches the light
        m = self.wall & (self.shell == 3); own, other, soft, e, dx, dy, px, py = cells2(X, Y * 1.1, 9.0, 861); cut = np.where((X - px) * 0.8 + (Y * 1.1 - py) < -0.6, 0.75, np.where((X - px) - (Y * 1.1 - py) > 2.2, -0.55, 0.0)); T = 5.6 * t + np.where(self.face, 0.9 * cut + 0.8 * (own - 0.5), 0.35 * cut); self.img[m] = (N.tones(N.fine(WALLS["deeprock"]), 2 * np.clip(T, 0, 6)) * dark[..., None])[m]
        glint = m & (N.hash_(X, Y, 862) > 0.991) & (dark > 0.9) & (t > 0.22); self.img[glint] = np.array([236, 176, 186], F); g2 = m & shifted(glint, 1, 0) & ~glint; self.img[g2] = self.img[g2] * 0.5 + np.array([150, 90, 112], F) * 0.5

    # ---- rimstone
    def pans(self, tiles, seed=871, size=25.0, deepest=3.6, order=None):
        """
        Pans of still water, one beside another on level ground, each shut in by a thin pale rim that the water itself laid down. The rims lie on one lattice over the whole world (as basalt's columns do), so a pool of any shape has whole pans, and a tile taken out of it leaves the others as they were.
        """
        X, Y = self.X, self.Y; D = self.rounded(tiles, seed, 5.0, (5.0, 3.0)); own, e, px, py = scales(X + 2.4 * (field(X, Y, 14, seed + 3) - 0.5) * 2, (Y + 2.4 * (field(X, Y, 14, seed + 4) - 0.5) * 2) * 1.12, size, seed + 5, order)
        D = D + 3.2 * np.clip(e / 7.0, 0, 1) - 1.6; near = np.minimum(e, D); inside_ = (D > 0) & self.floor; lip = inside_ & (near < 1.05) | (D > -1.4) & (D <= 0) & self.floor; lip = lip | (inside_ & ~lip & (cv2.morphologyEx((inside_ & ~lip).astype(np.uint8), cv2.MORPH_OPEN, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (5, 5))) == 0)); water = inside_ & ~lip; face1 = shifted(lip, 0, 1) & water; face = face1 | shifted(lip, 0, 2) & water; out = shifted(lip, 0, 1) & ~lip & ~inside_ & self.floor; out2 = shifted(lip, 0, 2) & ~lip & ~inside_ & self.floor
        deep_ = cv2.distanceTransform(water.astype(np.uint8), cv2.DIST_L2, 5) - 0.5; depth = np.clip(deep_ / 8.0, 0, 1); a = 4.7 - (deepest + 1.5 * (own - 0.5)) * depth ** 0.8; a = np.where((a < 4.2) & (deep_ < 1.2), 4.4, a); self.img[water] = N.tones(C.POOL, a)[water]; self.water, self.pan_own, self.pan_near, self.pan_D = water, own, deep_, D; self.pan_c = (px, py)
        lit = 4.5 + 0.9 * (field(X, Y, 5, seed + 9) - 0.5) + 0.7 * (shifted(~lip, 1, 1) & lip) - 1.3 * (shifted(~lip, -1, -1) & lip); self.img[lip] = N.tones(C.DRIP, lit)[lip]; self.img[face] = N.tones(C.DRIP, 1.7 + 1.0 * face1)[face]; self.img[out2 & ~out] = N.tones(C.DRIP, np.full(X.shape, 0.6))[out2 & ~out]; self.img[out] = N.tones(C.DRIP, np.full(X.shape, 1.6))[out]; self.lip = lip
        shade = water & ~face & (shifted(lip, 0, 3) | shifted(lip, 1, 3)); self.img[shade] *= 0.80; under = (shifted(out2 | out, 0, 2) | shifted(out2 | out, 1, 2)) & ~out & ~out2 & ~lip & ~inside_ & self.floor; self.img[under] *= 0.74; return water

    def crust(self, tiles, seed=881):
        """Where water ran over the floor and dried: a skin of pale stone in soft steps, each a hair thicker than the one before."""
        X, Y = self.X, self.Y; D = self.rounded(tiles, seed, 6.0, (7.0, 3.5)) + 0.9 * (N.hash_(X, np.floor(Y / 2), seed + 8) - 0.5); q = D + 1.5 * (field(X, Y, 9, seed + 2) - 0.5) * 2; step = np.floor(q / 5.0); at = np.mod(q, 5.0); R_ = A("#41595b", "#4f6b69", "#5f7e78", "#73938a", "#8aa89b", "#a6bfad"); t = np.clip(0.9 + 0.55 * step, 0, 3.2) + 0.55 * (at < 1.1) * (field(X, Y, 7, seed + 4) > 0.36) - 0.5 * (at > 4.2); m = (D > 0) & self.floor & (self.shell == 1); self.img[m] = N.tones(N.fine(R_), 2 * t)[m] * self.shade[m][..., None]; e = shifted(m, 0, 1) & ~m & self.floor; self.img[e] *= 0.80; return m

    def faces(self, k=None):
        """The blocks whose front shows, from the north to the south."""
        rock = np.isin(self.g, list("k%")); return [(int(x), int(y)) for y, x in np.argwhere(rock[:-1] & ~rock[1:]) if k is None or self.shell_t[y, x] == k]

    def strew(self, make, spots, seed, glow=True, wide=7, deep=6, light=None, near=2):
        """Things at places, each a design of its own, where there is floor and nothing stands yet."""
        for i, (x, y) in enumerate(spots):
            if not (0 <= int(y) < self.H and 0 <= int(x) < self.W) or not self.floor[int(y), int(x)] or not self.floor[max(0, int(y) - 7), int(x)] or self.near(x, y, near): continue
            s = make(i); self.stand(s, x, y, wide, deep, getattr(s, "glow", None) if glow else None, light)

    def some(self, n, seed, box, ok, apart=15):
        """Places by handfuls in a box of the map, in tiles, where `ok(x, y)` says so."""
        x0, y0, x1, y1 = box; out = []
        for i in range(n * 40):
            x, y = (x0 + h(i, 1, seed) * (x1 - x0)) * 16, (y0 + h(i, 2, seed) * (y1 - y0)) * 16
            if len(out) >= n: break
            if 0 <= int(y) < self.H and 0 <= int(x) < self.W and self.floor[int(y), int(x)] and ok(x, y) and all(np.hypot(x - a, (y - b) * 1.2) > apart for a, b in out): out.append((x, y))
        return out

    def digging(self, x, y, heading, part, metal, flip=False):
        """The explorer in the middle of a stroke, with the pick that this rock wants."""
        s = P_.using(heading, part, P_.pick(metal, P_.PICKS[metal]), flip); return (y + 1, s, x, y, None, False)

    def drops(self, v, spots, colour=(196, 244, 236)):
        """Water that falls from the roof, a drop at a time, each place in its own time: a streak, then rings where it met the water, and what jumped up."""
        for i, (x, y) in enumerate(spots):
            a = (v.t * 0.55 + h(i, 1, 905)) % 1.0; X, Y = int(x) - v.x0, int(y) - v.y0
            if not (3 < X < v.W - 3 and 0 <= Y < v.H): continue
            if a < 0.42:
                z = 120 * (1 - (a / 0.42) ** 2); q = int(Y - z); n = 3 + int(9 * a)
                for k in range(n):
                    if 0 <= q - k < v.H: v.out[q - k, X] = v.out[q - k, X] * (0.35 + 0.5 * k / n) + np.array(colour, F) * (0.65 - 0.5 * k / n)
            else:
                u = (a - 0.42) / 0.58
                for (r, k) in ((11 * u, 1 - u), (11 * u - 4, 0.8 * (1 - u))):
                    if r < 1: continue
                    yy, xx = np.mgrid[max(0, Y - 9):min(v.H, Y + 10), max(0, X - 14):min(v.W, X + 15)]; d = np.hypot(xx - X, (yy - Y) / 0.62); m = np.abs(d - r) < 0.62; w = self.water[yy + v.y0, xx + v.x0] if hasattr(self, "water") else np.zeros(xx.shape, bool); m &= w; v.out[yy[m], xx[m]] = v.out[yy[m], xx[m]] * (1 - 0.75 * k) + np.array([222, 252, 246], F) * 0.75 * k
                if u < 0.25:
                    for (dx, up) in ((-2, 3), (2, 4), (0, 6)): b = int(Y - up * np.sin(np.pi * u / 0.25)); 0 <= b < v.H and v.out.__setitem__((b, X + dx), np.array([236, 255, 250], F))

    def curtain(self, tx, ty, n=1, seed=0, full=0.5):
        """Folds of stone down the front of a wall, over so many blocks."""
        s = C.flow(n, seed, 16, full); y = (ty + 1) * 16; self.items.append([y - 0.5, len(self.items), s, tx * 16, y, False, False, (tx * 16 + n * 8, y + 4)])

    def print_(self, name, x, y, flip=False, tone=1.0):
        """What is pressed into a leaf of slate: its line lighter than the stone, and under it a line of shade."""
        rows = PRINTS[name]; rows = [r[::-1] for r in rows] if flip else rows; h_, w = len(rows), max(len(r) for r in rows); on, hi = np.zeros((self.H, self.W), bool), np.zeros((self.H, self.W), bool)
        for j, r in enumerate(rows):
            for i, c in enumerate(r):
                a, b = int(y) - h_ // 2 + j, int(x) - w // 2 + i
                if c in "ac" and 0 <= a < self.H and 0 <= b < self.W and self.floor[a, b]: on[a, b] = True; hi[a, b] = c == "c"
        under = shifted(on, 1, 1) & ~on & self.floor; self.img[under] *= 0.80; self.img[on] = self.img[on] * (1 - 0.62 * tone) + np.array([150, 168, 178], F) * 0.62 * tone; self.img[hi] = self.img[hi] * 0.5 + np.array([206, 214, 208], F) * 0.5


# ------------------------------------------------------------------------------------------------------------ the three

class Rimstone(Shells):
    """Where dripping water built: the oldest dripstone of all in the middle of its pans, dripstone and cups of pearls about them, folds of stone down the walls."""
    SEEN = (8, 30); AMBIENT = (0.60, 0.66, 0.72); T = 2.0

    def __init__(self):
        super().__init__(); ty, tx = self.ty, self.tx; n = lambda size, q: field(tx + 20.0, ty + 20.0, size, q) - 0.5; blob = lambda x, y, a, b: ((tx + 0.5 - x) / a) ** 2 + ((ty + 0.5 - y) / b) ** 2 < 1
        pool = (blob(14.6, 25.0, 6.4, 4.3) | blob(19.4, 27.2, 3.6, 2.5) | blob(9.6, 23.2, 3.2, 2.2) | blob(12.2, 20.6, 2.0, 1.9)) & self.floor_t; near = cv2.distanceTransform((~pool).astype(np.uint8), cv2.DIST_L2, 5)
        self.crust((near < 2.2 + 3.0 * n(3.0, 899)) & self.floor_t | blob(5.0, 13.0, 2.4, 1.6) & self.floor_t); self.pans(pool, order=lambda u, v: -np.hypot(u - 236, (v / 1.12 - 396) * 1.15) / 40.0); D = self.pan_D
        # the oldest of all, and what stands about it
        self.stand(C.elder(0), 236, 424, 24, 36)
        for (r, h_, sd, x, y, tw) in ((5.0, 22, 3, 84, 334, (5.0, 1.6, 3.4, 11)), (4.6, 14, 6, 66, 344, None), (3.4, 8, 7, 100, 346, None), (5.4, 20, 0, 378, 356, None), (4.4, 13, 1, 394, 366, None), (3.6, 9, 2, 364, 366, None), (5.2, 18, 8, 126, 486, None), (3.6, 9, 9, 142, 494, None), (6.0, 12, 4, 330, 486, None), (3.4, 8, 2, 316, 494, None), (4.4, 13, 5, 74, 208, None), (3.4, 8, 7, 60, 214, None), (4.2, 12, 1, 318, 562, None), (4.4, 12, 9, 300, 436, None), (3.4, 9, 2, 176, 386, None)):
            s = C.drip(sd, r, h_, 5, 1.0, tw); self.stand(self.wade(s, x, y) if D[y - 3, x] > 2 else s, x, y, r + 3, 7)
        for (k, x, y) in ((0, 330, 330), (1, 92, 414), (2, 78, 404), (0, 282, 504), (3, 90, 222), (2, 402, 442), (3, 344, 338)):
            s = C.nest(k, (6.2, 6.8, 5.0, 5.6)[k], (4, 6, 3, 1)[k]); self.stand(s, x, y, 9, 8, s.glow, (2.0, (0.62, 0.74, 0.70), 0.50))
        # folds of stone down the walls: over the pans most of all
        F_ = self.faces(1); used = set()
        for (x, y) in F_:
            if (x, y) in used or not 10 < y < 34: continue
            run = 1
            while (x + run, y) in F_ and (x + run, y) not in used and run < 3: run += 1
            if h(x, y, 915) < 0.62: m = 1 + int(h(x, y, 912) * run); self.curtain(x, y, m, x * 7 + y); used |= {(x + i, y) for i in range(m + 1)}
        ok = lambda x, y: D[int(y), int(x)] < -7
        self.strew(lambda i: C.dripfern(i, 0.9 + 0.2 * h(i, 1, 913)), [(150, 300), (164, 292), (274, 302), (290, 308), (408, 384), (398, 394), (112, 372), (100, 364), (254, 504), (240, 510), (176, 498), (98, 204), (330, 560), (384, 430), (66, 364), (350, 470)], 913, near=1)
        self.fall = [(196, 388), (282, 384), (318, 428), (160, 372), (238, 470), (214, 340), (344, 440), (258, 350)]
        for (x, y, r, a) in ((236, 392, 8.5, 0.42), (310, 436, 5.4, 0.32), (160, 376, 5.4, 0.34), (204, 336, 4.0, 0.24)): self.light(x, y, r, (0.36, 0.82, 0.82), a)

    def wade(self, s, x, y):
        """Dripstone that stands in a pan: the lowest of it under water, wet above that, and a line of light where they meet."""
        o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:], o.rgb[:] = s.on, s.rgb; ys, xs = np.nonzero(s.on); yy = np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]][0]; foot = np.where(o.on, yy, -99).max(0); d = foot[None] - yy; o.on &= d >= 1; q = o.on & (d < 3); o.rgb[q] = o.rgb[q] * 0.40 + np.array([120, 214, 206], F) * 0.60; q = o.on & (d >= 3) & (d < 5); o.rgb[q] *= 0.72; return o

    def things(self, t): return [self.digging(318, 320, "North", 4, "copper")]
    def carried(self): return [(318, 312, 7.0, (0.78, 0.68, 0.56), 0.62)]
    def air(self, v):
        self.drops(v, self.fall)
        g = (N.hash_(np.floor((self.xx[v.q] + 6 * np.sin(v.t * 0.5)) / 9), self.yy[v.q], 921) > 0.93) & self.water[v.q] & (np.mod(self.xx[v.q] + (N.hash_(0 * self.yy[v.q], self.yy[v.q], 922) * 40).astype(int), 19) < 3) & (self.pan_near[v.q] > 1.5); v.out[g] = v.out[g] * 0.45 + np.array([214, 250, 244], F) * 0.55


class Slate(Shells):
    """What a sea left between leaves of stone: its shells, turned to bronze and chalk and opal, one of them as broad as five blocks; what lived in it, pressed flat; and a fern rolled up like the shells, that was thought to be only a print."""
    SEEN = (42, 30); AMBIENT = (0.62, 0.66, 0.74); T = 2.0; GREAT = (226, 950)

    def __init__(self):
        super().__init__(); ty, tx = self.ty, self.tx; X, Y = self.X, self.Y; gx, gy = self.GREAT
        # the floor is broken where the great one came up through it: cracks that run out from it, and leaves of slate pushed up, no two alike, nearer to it and farther
        d = np.hypot(X - gx, (Y - gy + 34) * 1.02); a = np.arctan2(Y - gy + 34, X - gx); m = self.floor & (d < 52); self.img[m] *= (1 - 0.42 * np.clip((52 - d) / 14, 0, 1))[m][:, None]; way = a + 0.10 * np.sin(d * 0.20 + 3) + 0.05 * np.sin(d * 0.47); spoke = np.floor((way + np.pi) / 6.2832 * 17); off = np.abs(np.mod((way + np.pi) / 6.2832 * 17, 1) - 0.5) * d * 6.2832 / 17; long = 54 + 34 * N.hash_(spoke, 5, 944); m = self.floor & (off < 0.75) & (d > 36) & (d < long) & (N.hash_(spoke, 7, 944) < 0.8); self.img[m] *= 0.56; e = shifted(m, 1, 1) & ~m & self.floor; self.img[e] *= 1.16
        for i in range(34):
            a = 6.2832 * (i * 0.382 % 1.0) + 0.3 * (h(i, 1, 931) - 0.5); q = h(i, 2, 931); dd = 40 + 26 * q ** 1.6; x, y = gx + np.cos(a) * dd, gy - 34 + np.sin(a) * dd * 0.98; self.leafed(x, y, a + 0.9 * (h(i, 4, 931) - 0.5), (11.5 - 6.5 * q) * (0.75 + 0.5 * h(i, 3, 931)), i)
        for (name, x, y, f) in (("fern", 112, 884, 0), ("fish", 330, 872, 0), ("three", 352, 948, 0), ("coil", 128, 966, 0), ("leaf", 300, 796, 0), ("fern2", 372, 910, 1), ("fish", 150, 1006, 1), ("leaf", 86, 938, 1), ("coil", 268, 1016, 0), ("fern", 214, 826, 1), ("three", 100, 806, 0), ("fern2", 306, 992, 0), ("coil", 396, 870, 0)): self.print_(name, x, y, f)
        great = C.coil(5, 36.0, C.SHELL, 3.2, 0.22, 26, 0.84, 0.55, 2.1, 0.8, 0.8); self.stand(great, gx, gy, 42, 66)
        put = lambda s, x, y, w=9, d=7, light=None: self.stand(s, x, y, w, d, getattr(s, "glow", None), light) if self.floor[int(y), int(x)] and self.floor[int(y) - 6, int(x)] else None
        # shells about it, by handfuls, the small ones as they were left by a tide
        for (k, x, y) in ((0, 134, 916), (3, 148, 926), (1, 122, 930), (2, 318, 904), (0, 334, 914), (3, 306, 918), (4, 176, 1020), (3, 192, 1026), (1, 338, 1000), (0, 324, 1012), (3, 84, 862), (2, 96, 872), (1, 236, 806), (3, 250, 812), (4, 384, 938), (3, 370, 772), (0, 384, 782)):
            s = (C.coil(0), C.coil(1, 7.0, C.PALE, 2.1), C.coil(2, 8.6, C.SHELL, opal=0.8), C.coil(3, 5.6, C.SHELL, 1.9, 0.9), C.coil(4, 8.0, C.PALE, opal=1.3))[k]; put(s, x, y, 8, 7, (1.6, (0.62, 0.66, 0.78), 0.35) if k in (2, 4) else None)
        # leaves of slate that stand on edge, all leaning one way
        for (q, x, y) in (((0, 9, 3.6, 15, 0.30, 0.45), 74, 906), ((2, 11, 3.6, 11, 0.30, 0.30), 88, 916), ((3, 8, 4.0, 17, 0.25, 0.60), 352, 836), ((5, 7, 3.4, 9, 0.35, 0.50), 368, 844), ((0, 8, 3.4, 12, 0.30, 0.50), 270, 780), ((7, 10, 3.6, 13, 0.30, 0.40), 124, 1034), ((5, 7, 3.4, 9, 0.35, 0.45), 140, 1040), ((8, 9, 3.6, 14, 0.30, 0.50), 396, 1000), ((2, 10, 3.6, 10, 0.30, 0.35), 384, 1008)): put(C.slab(*q), x, y, 10, 7)
        # the fern
        self.strew(lambda i: C.curlfern(i, 0.85 + 0.3 * h(i, 1, 933), 3 + (h(i, 2, 933) > 0.6)), [(148, 852), (162, 858), (138, 862), (62, 962), (74, 970), (308, 1034), (292, 1040), (300, 850), (384, 884), (398, 894), (212, 780), (226, 786), (106, 1000), (66, 838)], 933, near=1)
        for (x, y, k) in ((176, 878, 0), (300, 944, 1), (92, 774, 0), (356, 1032, 1), (400, 822, 0)):
            s = C.lampsnail(k); s = flipped(s) if x > 280 else s
            if not hasattr(s, "glow") or s.glow is None: s.glow = flipped(C.lampsnail(k).glow)
            put(s, x, y, 9, 6, (5.0, (0.98, 0.68, 0.34), 0.72))
        # what is in the wall itself
        for (x, y) in self.faces(2):
            if 46 < y < 66 and h(x, y, 935) < 0.20: self.inwall(C.coil(int(20 * h(x, y, 936)), 5.6, C.SHELL if h(x, y, 937) < 0.6 else C.PALE, 1.9, 0.95, 11), x * 16 + 8, y * 16 + 13)
        for (x, y, r, c, a) in ((gx - 16, gy - 44, 7.5, (0.50, 0.66, 0.90), 0.42), (gx + 34, gy - 16, 5.0, (0.86, 0.56, 0.84), 0.34), (gx - 36, gy - 4, 5.0, (0.44, 0.84, 0.78), 0.32), (200, 768, 5.0, (0.60, 0.62, 0.72), 0.40)): self.light(x, y, r, c, a)

    def leafed(self, x, y, way, r, seed):
        """A leaf of slate lifted out of the floor: broken off by four or five cuts, its broad side a tone lighter than the floor, a line of light where an edge looks up to it, two thin layers to be seen at its lower edge, and its own shade under it."""
        X, Y = self.X, self.Y; q = (slice(max(0, int(y - 20)), int(y + 21)), slice(max(0, int(x - 20)), int(x + 21))); u, v = X[q] - x, Y[q] - y; m = self.floor[q].copy(); n = 4 + int(2 * h(seed, 9, 941))
        for k in range(n): a = way + 6.2832 * (k + 0.45 * (h(seed, k, 942) - 0.5)) / n; m &= u * np.cos(a) + v * np.sin(a) < r * (0.62 + 0.50 * h(seed, k, 943))
        if m.sum() < 14: return
        r_ = FLOORS["slate"][0]; img = self.img[q]; under = shifted(m, 0, 1) & ~m & self.floor[q]; under2 = shifted(m, 0, 2) & ~m & ~under & self.floor[q]; sh = (shifted(m, 1, 3) | shifted(m, 2, 3) | shifted(m, 1, 2)) & ~m & ~under & ~under2 & self.floor[q]; img[sh] *= 0.60
        t = 3.2 + 1.1 * (h(seed, 4, 941) - 0.35) + 0.9 * (m & ~shifted(m, 1, 1)) - 0.5 * (m & ~shifted(m, -1, 0)) - 0.9 * (np.abs(field(X[q] + 13 * seed, Y[q], 6, 945) - 0.5) < 0.03); img[m] = N.tones(N.fine(r_), 2 * np.clip(t, 0, 4))[m]; img[under] = r_[1]; img[under2] = r_[0] * 0.72

    def inwall(self, s, x, y):
        """Something that sits in the face of a wall, half out of it."""
        o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:], o.rgb[:] = s.on, s.rgb * 0.82; self.items.append([(int(y) // 16 + 1) * 16 - 0.4, len(self.items), o, int(x), int(y), False, False, (int(x), (int(y) // 16 + 1) * 16 + 4)])

    def things(self, t): return [self.digging(336, 846, "North", 4, "bronze")]
    def carried(self): return [(336, 838, 7.0, (0.78, 0.68, 0.56), 0.62)]
    def air(self, v): motes(v, 26, 943, (40, 760, 420, 1050), (90, 96, 120), 5.0, 6.0, 0.8)


class Deeprock(Shells):
    """What never saw light: rock polished by its own weight, so that it mirrors what stands on it; crystals out of the floor and the walls, one colour to a neighbourhood; round stones with a hollow full of them; flowers of stone; and the great crystals."""
    SEEN = (75, 30); AMBIENT = (0.62, 0.58, 0.66); T = 2.0; GREAT = (218, 1470)

    def __init__(self):
        super().__init__(); gx, gy = self.GREAT; X, Y = self.X, self.Y; put = lambda s, x, y, w=9, d=7, light=None: self.stand(s, x, y, w, d, getattr(s, "glow", None), light) if self.floor[int(y), int(x)] and self.floor[int(y) - 6, int(x)] else None
        # flecks of gold in the floor, and chips of crystal where many stand
        fleck = self.floor & (self.shell == 3) & (N.hash_(X, Y, 951) > 0.9972); self.img[fleck] = np.array([222, 168, 84], F); e = shifted(fleck, 1, 0) & ~fleck & (N.hash_(X, Y, 952) > 0.5); self.img[e] = np.array([164, 112, 66], F)
        P, V_ = (1.0, 0.44, 0.60), (0.66, 0.46, 1.0)
        great = C.crowned(0, C.ROSE); self.stand(great, gx, gy, 38, 26, great.glow)
        for (sd, n, r, tall, wide, of, x, y) in ((0, 5, 3.4, 18, 6.4, 0, 120, 1392), (11, 4, 2.8, 11, 5.0, 0, 138, 1400), (12, 5, 3.2, 15, 6.0, 0, 318, 1420), (13, 3, 2.8, 10, 4.6, 0, 304, 1428), (14, 6, 3.4, 17, 6.8, 0, 306, 1536), (15, 3, 2.6, 9, 4.4, 0, 150, 1546), (1, 6, 3.6, 16, 6.8, 1, 366, 1444), (16, 4, 3.0, 12, 5.4, 1, 384, 1452), (17, 5, 3.4, 15, 6.4, 1, 372, 1518), (18, 5, 3.3, 16, 6.4, 0, 76, 1486), (19, 4, 2.8, 11, 5.2, 0, 92, 1494), (20, 5, 3.0, 14, 6.0, 0, 232, 1318), (21, 3, 2.6, 9, 4.6, 0, 248, 1324), (22, 5, 3.2, 14, 6.2, 1, 74, 1280), (23, 3, 2.6, 9, 4.6, 1, 90, 1286)):
            s = C.gems(sd, n, r, tall, wide, (C.ROSE, C.VIOLET)[of]); put(s, x, y, wide + 3, 8, (3.0 if tall > 12 else 2.2, (P, V_)[of], 0.46))
        for (sd, r, of, op, x, y) in ((0, 7.0, 1, 0.62, 176, 1366), (2, 5.4, 0, 0.0, 162, 1374), (4, 7.2, 0, 0.62, 108, 1564), (5, 5.0, 0, 0.0, 124, 1572), (1, 6.4, 2, 0.62, 346, 1376), (6, 5.6, 0, 0.0, 362, 1382), (3, 9.0, 1, 0.66, 262, 1580), (7, 5.2, 0, 0.0, 282, 1586), (8, 5.0, 0, 0.0, 60, 1420), (9, 6.6, 0, 0.62, 48, 1430)): put(C.geode(sd, r, (C.ROSE, C.VIOLET, C.GOLD)[of], op), x, y, r + 2, 8, (1.8, (P, V_, (1.0, 0.72, 0.36))[of], 0.34) if op else None)
        for (k, x, y) in ((0, 186, 1572), (1, 200, 1580), (2, 172, 1582), (0, 330, 1470), (1, 346, 1480), (2, 128, 1448), (1, 112, 1454), (0, 268, 1352), (2, 284, 1360), (1, 196, 1304), (0, 62, 1524), (2, 398, 1490), (1, 106, 1316)): put(C.stoneflower(k, (0.80, 0.68, 0.88)[k], (6, 5, 7)[k], C.ROSE if x < 340 else C.VIOLET), x, y, 8, 7)
        for (x, y, f, of) in ((158, 1424, 0, 0), (286, 1400, 1, 0), (236, 1548, 0, 0), (342, 1552, 1, 1), (96, 1406, 0, 0)): s = C.gembug((C.ROSE, C.VIOLET)[of], f); g = s.glow; s = flipped(s) if f else s; s.glow = flipped(g) if f else g; put(s, x, y, 6, 4, (1.3, (P, V_)[of], 0.30))
        for (x, y) in self.faces(3):
            if 76 < y < 101 and h(x, y, 955) < 0.30:
                of = 1 if x > 21 or (x < 9 and y < 82) else 0; s = C.wallgems(int(40 * h(x, y, 956)), (C.ROSE, C.VIOLET)[of], 4 + int(2 * h(x, y, 957)), 11 + 4 * h(x, y, 958)); Y0 = (y + 1) * 16; self.items.append([Y0 - 0.4, len(self.items), s, x * 16 + 8, Y0 - 3, False, False, (x * 16 + 8, Y0 + 4)]); self.items.append([Y0 - 0.3, len(self.items), s.glow, x * 16 + 8, Y0 - 3, True, False, None]); self.light(x * 16 + 8, Y0 + 2, 2.8, (P, V_)[of], 0.44)
        for (x, y, r, c, a) in ((gx, gy - 26, 9.0, (1.0, 0.50, 0.62), 0.58), (gx + 4, gy + 8, 5.0, (1.0, 0.58, 0.66), 0.40), (374, 1480, 5.0, V_, 0.30), (86, 1290, 5.0, V_, 0.30)): self.light(x, y, r, c, a)

    def mirrored(self, v, things=()):
        """The floor is polished: what stands on it is seen in it, faint, and fainter the higher it stands."""
        floor = (self.floor & (self.shell == 3))[v.q]
        for (s, X, Y) in [(i[2], i[3], i[4]) for i in self.items] + [(th[1], th[2], th[3]) for th in things]:
            if X - s.ox > v.x0 + v.W or X - s.ox + s.on.shape[1] < v.x0 or Y < v.y0 - 2 or Y - s.oy > v.y0 + v.H: continue
            a, b = np.nonzero(s.on); up = s.oy - a; A_, B = (Y + 1 + up * 0.86).astype(int) - v.y0, b - s.ox + int(X) - v.x0; k = up >= 1; ok = k & (A_ >= 0) & (A_ < v.H) & (B >= 0) & (B < v.W); A_, B, a, b, up = A_[ok], B[ok], a[ok], b[ok], up[ok]; ok = floor[A_, B]; A_, B, a, b, up = A_[ok], B[ok], a[ok], b[ok], up[ok]; z = (0.34 * np.clip(1 - up / 46.0, 0, 1))[:, None]; v.img[A_, B] = v.img[A_, B] * (1 - z) + s.rgb[a, b] * z

    def paint(self, v): self.mirrored(v, self.things(v.t))
    def things(self, t): return [self.digging(300, 1322, "East", 5, "iron")]
    def carried(self): return [(300, 1314, 7.0, (0.78, 0.68, 0.58), 0.62)]
    def air(self, v): motes(v, 60, 963, (40, 1260, 410, 1600), (150, 92, 118), 7.0, 6.0, 0.9)


PLACES = dict(rimstone=Rimstone, slate=Slate, deeprock=Deeprock)




if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); which = sys.argv[2:] or ["bare"]
    for name in which:
        if name in PLACES:
            p = PLACES[name](); p.still(); y0, n = p.SEEN; save(p.picture(0, y0 * 16, None, n * 16, p.T, p.things(p.T), p.carried(), p.AMBIENT, day=0.0, paint=getattr(p, "paint", None), air=p.air, bloom=0.35), os.path.join(out, name + ".png"), 3)
    if "bare" in which:
        p = Shells(); p.print_("fern", 230, 960); p.print_("fish", 150, 1000); p.print_("three", 280, 1010); p.print_("coil", 200, 1040); p.print_("leaf", 330, 930, True); p.print_("fern2", 120, 930); p.still(); im = np.clip(p.img, 0, 255).astype(np.uint8); Image.fromarray(im).save(os.path.join(out, "bare.png"))
