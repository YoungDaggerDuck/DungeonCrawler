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
import lively as V  # noqa: E402
import picks as P_  # noqa: E402
import slatewall as S_  # noqa: E402
import deepwall as W_  # noqa: E402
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


def scales(X, Y, size, seed, order=None, jitter=0.62, broad=(0.70, 0.90), crimp=0.9):
    """Round pieces that lie over one another like the scales of a fish: for each place the one that lies uppermost there, a number for it, how far its edge or that of one lying over it is, and its middle. `order(u, v)`: which lies over which, the greatest uppermost; by chance if it is not said."""
    i, j = np.floor(X / size).astype(int), np.floor(Y / size).astype(int); S = []
    for q in range(-2, 3):
        for p in range(-2, 3): I, J = i + p, j + q; u, v = ((I + 0.5 + jitter * (N.hash_(I, J, seed) - 0.5)) * size).astype(F), ((J + 0.5 + jitter * (N.hash_(I, J, seed + 1) - 0.5)) * size).astype(F); o = N.hash_(I, J, seed + 2); R = size * (broad[0] + (broad[1] - broad[0]) * N.hash_(I, J, seed + 3)); z = (order(u, v) if order else 0) + 0.35 * o; w = np.arctan2(Y - v, X - u); n = np.round(R * 0.55); c = R - np.hypot(X - u, Y - v) - crimp * (1 - np.abs(np.sin(w * n * 0.5 + 6 * o))); S.append((u, v, o, z, c))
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

    STAGE, ALL = "shells", None

    def __init__(self):
        Place.__init__(self, self.STAGE); self.name_ = self.STAGE; self.X, self.Y = self.xx.astype(F), self.yy.astype(F); X, Y = self.X, self.Y; g = np.array([list(r) for r in self.map]); self.g = g; self.floor_t = np.isin(g, list("j;")); rock = self.area(self.at_("k%")); self.rock = rock; self.wall = rock | shifted(rock, 0, -8); self.floor = ~self.wall; self.stone[:] = True; self.rays[:] = 0; self.day[:] = 0
        self.puffs, self.bath, self.stands, self.hot = [], [], [], np.zeros((self.H, self.W), F); self.ty, self.tx = np.mgrid[0:self.th, 0:self.tw]; f = lambda size, q: field(self.tx + 60.0, self.ty + 60.0, size, q).astype(F) - 0.5; self.deep_t = self.ty + 3.0 * f(5.5, 502) * 2 + 1.6 * f(2.4, 503); self.shell_t = np.where(g == "k", 0, np.where(g == "j", 0, 1)) + (self.deep_t > SHELLS[1]) + (self.deep_t > SHELLS[2]) if self.ALL is None else np.full(g.shape, self.ALL); self.shell_t = np.where(self.ty >= 40, np.maximum(self.shell_t, 2), self.shell_t) if self.ALL is None else self.shell_t; self.shell_t = np.where(self.ty >= 73, np.maximum(self.shell_t, 3), self.shell_t) if self.ALL is None else self.shell_t; self.own_, self.items = self.items, []; self.game = self.img.copy()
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
        X, Y = self.X, self.Y; lum = self.lum; a = np.percentile(lum[self.wall & (lum > 12)], 2); b = np.percentile(lum[self.wall], 99.4); t = np.clip((lum - a) / (b - a), 0, 1); dark = np.clip(lum / max(a, 1), 0, 1)
        m = self.wall & (self.shell == 2)
        if m.any(): self.img[m] = (self.slate_(m) * dark[..., None])[m]
        m = self.wall & (self.shell == 3)
        if m.any(): self.deep_(m, dark)

    def deep_(self, m, dark):
        """
        The wall of deeprock (`deepwall.py`). The owner: "Edges between top and sides are too straight and flat - think this is what ruins the immersion. Should still be clear what is top or side." So no edge of it is a line of the tiles. The outline goes by the plates of the top, each a pixel or three farther out or in; the edge between top and front is made by the blocks of the front, which end higher or lower; their feet stand on the floor or in it. The top is light and level, the front dark and broken.
        """
        X, Y, img = self.X, self.Y, self.img; top = m & ~self.face; far = lambda a: cv2.distanceTransform((~a).astype(np.uint8), cv2.DIST_L2, 5); to_top, to_face, to_floor = far(self.wall & ~self.face), far(self.face), far(self.floor); near = self.floor & (self.shell == 3) & (to_top <= 3.6) & (to_top < to_face); T, K = W_.above(X, Y); jag = W_.outline(X, Y); s = np.where(self.floor, 0.5 - to_top, to_floor - 0.5)
        on = (top & ((s + jag > 0) | (to_floor > 3.6))) | (near & (s + jag > 0)); bare = top & ~on; ground = deep(X, Y); img[bare] = ground[bare] * 0.62; T = np.maximum(T + 1.15, 1.6); edge = lambda dy, dx: on & ~shifted(on | self.face, dx, dy) & (shifted(self.floor | bare, dx, dy)); T = np.where(edge(1, 0) | edge(0, 1), np.maximum(T, 4.0) + 1.3, T); T = np.where(edge(0, -1), T - 1.3, T)
        under = on | (m & self.face & (np.mod(Y, 16) < 9)); img[under] = (W_.level(T, K) * np.where(self.floor, 1.0, dark)[..., None])[under]; shade = self.floor & ~on & (shifted(on, 1, 0) | shifted(on, 1, 1)) & (to_top < 5) & (self.shell == 3); img[shade] *= 0.72
        F_ = set(self.faces(3))
        for (tx, ty) in F_:                                                                                       # the fronts, one block of the wall after another, each a little over its own tile
            open_ = lambda dx: not self.rock[min(self.H - 1, ty * 16 + 8), np.clip((tx + dx) * 16 + 8, 0, self.W - 1)]; l, r = open_(-1), open_(1)
            for row in range(-W_.ABOVE, 16 + W_.BELOW):
                y = ty * 16 + row
                if not 0 <= y < self.H: continue
                jl, jr = (int(W_.side(tx * 2, ty, row)) if l else 0), (int(W_.side(tx * 2 + 1, ty, row)) if r else 0); x = np.arange(max(0, tx * 16 - jl), min(self.W, tx * 16 + 16 + jr)); t, k, there = W_.front(x, np.full(x.shape, ty), np.full(x.shape, row)); last = there & ~W_.front(x, np.full(x.shape, ty), np.full(x.shape, min(row + 1, 15 + W_.BELOW)))[2] if row < 15 + W_.BELOW else there; t = t - 0.30 - 0.03 * max(row, 0); t = np.where(last & (row > 11), np.minimum(t, 0.9), t)
                if l: t = np.where(x == tx * 16 - jl, t + 0.8, t)
                if r: t = np.where(x >= tx * 16 + 15 + jr, t - 1.2, np.where(x >= tx * 16 + 14 + jr, t - 0.5, t))
                if not l and row >= 0 and self.wall[min(self.H - 1, y + 16), max(0, tx * 16 - 2)]: t = np.where(x < tx * 16 + 3, t - 0.9, t)
                ok = there & (self.floor[y, x] | self.wall[y, x]) & ((row < 16) | self.floor[y, x]) & (((x >= tx * 16) & (x < tx * 16 + 16)) | (row < 15) | ~last); d_ = np.where(self.floor[y, x], 1.0, dark[y, x]) if row < 0 else np.ones(len(x)); c = W_.paint(t, k) * np.maximum(d_, 0)[:, None]; img[y, x[ok]] = c[ok]
                if row >= 9: hole = ~there & self.face[y, x]; img[y, x[hole]] = W_.WINE[1] if row < 12 else ground[y, x[hole]] * 0.50
                if row >= 16: low = ~there & self.floor[y, x]; img[y, x[low]] *= 0.86
                if jl < 0: gap = np.arange(tx * 16, tx * 16 - jl); img[y, gap] = ground[y, gap] * 0.55 if row >= 0 else img[y, gap]
                if jr < 0: gap = np.arange(tx * 16 + 16 + jr, tx * 16 + 16); img[y, gap] = ground[y, gap] * 0.45 if row >= 0 else img[y, gap]
        gold = (on | (m & self.face)) & (N.hash_(X, Y, 771) > 0.9968) & (img.sum(2) > 120) & (dark > 0.9); img[gold] = np.array([196, 142, 84], F)

    def slate_(self, m):
        """The wall of slate: a stack of plates (`slatewall.py`), its front and its top; its edge, which takes the light where it looks up or to the left or lies over the front; and dark where two walls meet."""
        X, Y = self.X, self.Y; s = S_.Slate(); T, K = np.zeros(X.shape, F), np.zeros(X.shape, int); f = m & self.face; T[f], K[f] = s.front(X[f], Y[f]); top = self.wall & ~self.face; d = cv2.distanceTransform(np.pad(top, 1, mode="edge").astype(np.uint8), cv2.DIST_L2, 5)[1:-1, 1:-1]; q = m & top & (d < 24)
        T[q], K[q] = s.above(d[q], X[q], Y[q], lambda u, v: d[np.clip(np.round(v), 0, self.H - 1).astype(int), np.clip(np.round(u), 0, self.W - 1).astype(int)]); edge = lambda dy, dx: q & ~shifted(top, dx, dy); T = np.where(edge(-1, 0), T + 1.6, T); T = np.where(edge(1, 0) | edge(0, 1), T + 1.5, T); T = np.where(edge(0, -1), T - 0.6, T)
        self.foot(s, m & self.face)
        left, right = shifted(top, 1, 0) | shifted(top, 2, 0) | shifted(top, 3, 0), shifted(top, -1, 0) | shifted(top, -2, 0) | shifted(top, -3, 0); T = np.where(f & left, T - 0.9, np.where(f & right, T - 0.5, T)); return S_.paint(T, K)

    def foot(self, s, face):
        """What came off the wall and lies at its foot, one or two plates to a block and at some blocks none: broken aslant, a light upper edge, a dark side under it, and a little shade on the floor."""
        for (tx, ty) in self.faces(2):
            for i in range(2):
                q = lambda k: float(N.hash_(tx * 2 + i, ty, 760 + k))
                if q(1) > 0.56: continue
                large = q(3) > 0.60; w, deep = (6 if large else 3) + int(4 * q(2)), 3 if large else 1; x, y = tx * 16 + int(14 * q(4)), ty * 16 + 15 + int(2.6 * q(5)); k = int(S_.stone_of(np.float32(q(6)))); tone = 4.3 + 1.1 * q(7); lean = 1 if q(8) < 0.5 else -1
                for j in range(deep + 2):
                    for u in range(-1, w + 2):
                        a, b = x + u, y + j
                        if not (0 <= a < self.W and 0 <= b < self.H) or not (self.floor[b, a] or (face[b, a] and j < 1)): continue
                        e0, e1 = (deep - 1 - min(j, deep - 1)) * (lean > 0), w - 1 - (deep - 1 - min(j, deep - 1)) * (lean < 0); on = e0 <= u <= e1
                        if j < deep and on: self.img[b, a] = S_.TONES[k][int(np.clip(round(tone + (1.5 if j == 0 or u == e0 else 0.0) - (0.6 if u == e1 else 0)), 0, 8))]
                        elif j == deep and on: self.img[b, a] = S_.TONES[k][int(np.clip(round(tone - 2.4), 0, 8))]
                        elif self.floor[b, a] and j >= 1 and (on or u == e1 + 1): self.img[b, a] *= 0.72

    # ---- where a thing may stand
    def settled(self, s, x, y, ok=None, reach=2, loose=2.0):
        """
        Where a thing stands, as in the game: on a tile of its own (or as many as its foot is broad), a pixel or two out of the middle, no two alike. (The owner, of things set down by the pixel: "looks a tad too dense up against wall", "few things extending over the wall".) Nothing of it reaches over a wall at its side or before it, only up in front of one behind it;
        nothing stands where a wall before it would hide its foot; and what is high keeps the tile behind it free. The tile asked for, else the nearest that will do within `reach`; none, and it is left out.
        """
        if not hasattr(self, "taken"): self.taken, self.left_out = {}, []
        if not hasattr(self, "feet"): self.feet = []
        ys, xs = np.nonzero(s.on); left, right, low, up = int(xs.min()) - s.ox, int(xs.max()) - s.ox, int(ys.max()) - s.oy, s.oy - int(ys.min()); foot = ys >= ys.max() - 7; fl, fr = int(xs[foot].min()) - s.ox, int(xs[foot].max()) - s.ox; wide = max(1, int(np.ceil((fr - fl - 1.0) / 16.0))); tx0, ty0 = int((x - 8 * (wide - 1)) // 16), int((y - 1) // 16)
        near = sorted(((a, b) for a in range(-reach, reach + 1) for b in range(-reach, reach + 1)), key=lambda q: (q[0] ** 2 + 1.3 * q[1] ** 2, q))
        for (a, b) in near:
            tx, ty = tx0 + a, ty0 + b; own = [(tx + i, ty) for i in range(wide)]
            if any(not (0 < u < self.tw - 1 and 0 < v < self.th - 1) or not self.floor_t[v, u] or not self.floor_t[v + 1, u] or (u, v) in self.taken for u, v in own): continue
            if up > 20 and (tx, ty - 1) in self.taken and self.taken[(tx, ty - 1)] < 99: continue
            if self.taken.get((tx, ty + 1), 0) > 20: continue
            cx = tx * 16 + 8 * wide - (fl + fr + 1) / 2 + loose * (h(tx, ty, 1011) - 0.5) * 2; cy = ty * 16 + 14 - max(0, low - 1) - (max(0, loose) * 1.5 * h(tx, ty, 1012) if up < 18 else (h(tx, ty, 1012) - 0.5) * 2); lo, hi = tx * 16, (tx + wide) * 16                                # how far it may reach to either side: as far as there is floor beside it
            while lo > 0 and self.floor_t[ty, lo // 16 - 1] and lo > tx * 16 - 48: lo -= 16
            while hi < self.W and self.floor_t[ty, hi // 16] and hi < (tx + wide) * 16 + 48: hi += 16
            if right - left + 3 > hi - lo: continue
            cx = min(max(cx, lo + 1 - left), hi - 2 - right)
            if ok and not ok(cx, cy): continue
            X0, Y0 = int(round(cx)), int(round(cy)); px, py = np.clip(xs - s.ox + X0, 0, self.W - 1), np.clip(ys - s.oy + Y0, 0, self.H - 1)                                               # and by the pixel: over no wall but one behind it, and no foot on another's
            if (self.wall[py, px] & (~self.floor_t[ty, px // 16] | (py >= (ty + 1) * 16 - 8) & ~self.floor_t[ty + 1, px // 16])).any(): continue
            base = (X0 + fl, X0 + fr, Y0 + low - 5, Y0 + low)
            if any(base[0] <= q[1] and q[0] <= base[1] and base[2] <= q[3] and q[2] <= base[3] for q in self.feet): continue
            self.feet.append(base)
            for q in own: self.taken[q] = up
            return cx, cy
        self.left_out.append((round(x), round(y))); return None

    def stand(self, s, x, y, wide=10, deep=8, glow=None, light=None, shade=True, ok=None, reach=2, free=False, loose=2.0):
        """Sets a thing down on a tile of its own near a place; says where it came to stand."""
        at = (x, y) if free else self.settled(s, x, y, ok, reach, loose)
        if at: Land.stand(self, s, *at, wide, deep, glow, light, shade)
        return at

    def keep_free(self, x, y, w, d):
        """The tiles something in the floor lies on, so that nothing stands on it."""
        self.keep(*[(a, b) for a in range(int(x - w) // 16, int(x + w) // 16 + 1) for b in range(int(y - d) // 16, int(y + d) // 16 + 1)], up=5)

    def keep(self, *tiles, up=99):
        """Tiles that are to stay empty: where somebody stands, and the way through."""
        if not hasattr(self, "taken"): self.taken, self.left_out = {}, []
        for q in tiles: self.taken.setdefault(q, up)

    # ---- rimstone
    def pools(self, tiles, seed=871, size=22.0):
        """
        Still water in the floor, level with it (the owner, of the first pans: "Floor looks to raised and not scattered enough around the room"; "a bit too round compared to tiles"): small pools here and there, each close to its tiles, its corners rounded. One looks down into it: at its far side the cut edge of the floor shows, a hand deep; a pale skin of
        stone has grown on the floor along its edge, here and not there. In a larger one the water has laid down thin rims, just under its surface, that part it into pans; they lie on one lattice over the whole world, as basalt's columns do.
        """
        X, Y = self.X, self.Y; D = N.inside(tiles, X, Y, seed, 4.8, (4.8, 2.4)); D = np.where(cv2.morphologyEx((D > 0).astype(np.uint8), cv2.MORPH_OPEN, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (5, 5))) > 0, D, np.minimum(D, -0.5)); hole = (D > 0) & self.floor; base = self.img.copy()
        b1 = hole & ~shifted(hole, 0, 1); b2 = hole & ~b1 & ~shifted(hole, 0, 2); b3 = hole & ~b1 & ~b2 & ~shifted(hole, 0, 3); b4 = hole & ~b1 & ~b2 & ~b3 & ~shifted(hole, 0, 4); side = hole & ~shifted(hole, 1, 0) & ~b1 & ~b2 & ~b3 & shifted(hole, 0, -4); side &= shifted(side, 0, 1) | shifted(side, 0, -1); water = hole & ~b1 & ~b2 & ~b3 & ~side
        own, e, px, py = scales(X + 2.4 * (field(X, Y, 14, seed + 3) - 0.5) * 2, (Y + 2.4 * (field(X, Y, 14, seed + 4) - 0.5) * 2) * 1.12, size, seed + 5, crimp=0.0); depth = cv2.distanceTransform(water.astype(np.uint8), cv2.DIST_L2, 5) - 0.5; rim = water & (e < 0.75) & (depth > 1.6)
        rim = (cv2.morphologyEx(rim.astype(np.uint8), cv2.MORPH_CLOSE, np.ones((3, 3), np.uint8)) > 0) & water; lone = cv2.connectedComponentsWithStats(rim.astype(np.uint8), connectivity=8); rim &= np.isin(lone[1], [i for i in range(1, lone[0]) if lone[2][i, cv2.CC_STAT_AREA] > 14]); near = np.minimum(depth, cv2.distanceTransform((~rim).astype(np.uint8), cv2.DIST_L2, 5) - 0.2)
        a = 4.2 - (3.0 + 1.3 * (own - 0.5)) * np.clip(near / 4.8, 0, 1) ** 0.8; T_ = np.round(a); T_ = np.where(water, T_, 0); T_ = np.where(water & (cv2.blur(water.astype(F), (3, 3)) > 0.99), cv2.medianBlur(np.clip(T_, 0, 6).astype(np.uint8), 3), T_); self.img[water] = N.tones(C.POOL, T_)[water]; self.img[rim] = N.tones(C.POOL, np.full(X.shape, 4.0))[rim] * 0.72 + np.array([176, 200, 172], F) * 0.20; under = shifted(rim, 0, 1) & water & ~rim; self.img[under] *= 0.84
        r_ = A("#1c3034", "#294448", "#3a5a5c", "#567a78"); self.img[b1] = r_[3]; self.img[b2] = r_[1]; self.img[b3] = r_[0]; self.img[side] = r_[1]; self.img[b4 & water] = N.tones(C.POOL, np.full(X.shape, 1.0))[b4 & water] * 0.9
        skin = (D <= 0.2) & (D > -3.4 * N.smooth(0.42, 0.66, field(X, Y, 9, seed + 7)) - 0.9) & self.floor & ~hole & (field(X, Y, 11, seed + 8) > 0.36); self.img[skin] = N.tones(C.DRIP, 2.7 + 1.3 * (D[...] > -1.2) + 0.9 * (field(X, Y, 3, seed + 9) - 0.5))[skin]; lit = ~hole & self.floor & ~skin & (shifted(hole, 0, 1) | shifted(hole, 1, 0)); self.img[lit] = self.img[lit] * 1.22
        stain = (D <= -1) & (D > -13) & self.floor & ~skin & (N.hash_(X, Y, seed + 11) < 0.34 * np.clip(1 + D / 13, 0, 1) ** 1.5); self.img[stain] = self.img[stain] * 0.70 + np.array([150, 178, 160], F) * 0.30
        self.water, self.pan_near, self.pan_D = water, near, D; return water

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

    def veined(self, seed=901, most=0.50):
        """
        Joints filled with the pale stone that dripping water leaves (the owner, of folds of stone hung down the walls: "not it right now"): it is the game's own wall, stone for stone, but in stretches of it the dark joints between the stones have grown shut and are pale, as the rims between the pans are; where they have, a little of it has run out over the floor.
        """
        X, Y = self.X, self.Y; g = self.game; joint = self.wall & (self.shell == 1) & (np.abs(g - np.array([19, 34, 37], F)).sum(2) < 4); k = field(X, Y * 1.3, 40, seed) * 0.72 + field(X, Y, 15, seed + 1) * 0.28; m = joint & self.face & (k > most); e = np.clip((k - most) / 0.05, 0, 1); t = 1.5 + 1.7 * e + 0.9 * (field(X, Y, 3.4, seed + 2) - 0.5) * 2 + 0.7 * (joint & ~shifted(joint, 1, 1)); self.img[m] = N.tones(C.DRIP, np.clip(t, 1, 5))[m]; low = shifted(m, 0, 1) & ~joint & self.face; self.img[low] *= 0.82
        foot = shifted(self.face, 0, 1) & self.floor; run = np.zeros_like(foot)
        for d in range(4): run |= shifted(foot, 0, d) & self.floor & (field(X, Y * 0 + 50, 5.5, seed + 4) * (k > most - 0.01) > 0.50 + 0.07 * d)
        self.img[run] = N.tones(C.DRIP, 2.5 + 0.9 * (field(X, Y, 3, seed + 5) - 0.5) * 2)[run]; self.vein = k > most

    def fossil(self, x, y, r, kind="bronze", seed=0, cover=0.25, opal=0.0, wall=False, turns=2.4, grow=2.3, ribs=15):
        """
        A shell in the stone (the owner, of shells that stood up out of the floor: "I want them to be 'in the ground' more - as in - in the stone!"): a low relief, its highest place level with the rock round it, so that one walks over it. The rock's edge shades it where that edge looks away from the light and is lit where it looks to it; some of it is covered by rock still (`cover`),
        by a broken edge. In the front of a wall (`wall`) it is cut off where the block ends.
        """
        m_, x0, y0 = int(r + 7), int(x), int(y); q = (slice(max(0, y0 - m_), min(self.H, y0 + m_ + 1)), slice(max(0, x0 - m_), min(self.W, x0 + m_ + 1))); X, Y = self.X[q], self.Y[q]; hh, ww = X.shape; n = 4; yy, xx = np.mgrid[0:hh * n, 0:ww * n].astype(F); U, V_ = (xx + 0.5) / n + X[0, 0] - x, (yy + 0.5) / n + Y[0, 0] - y
        if r < 7.6: turns, ribs = min(turns, 1.9), 11
        if not wall: self.keep_free(x, y, r - 2, r - 2)
        hand = 1 if h(seed, 1, 981) < 0.5 else -1; ph = 6.2832 * h(seed, 2, 981); b = np.log(grow) / 6.2832; end = 6.2832 * turns; fat = (1 - 1 / grow) / (1 + 1 / grow) * 1.02; a0 = r / (np.exp(b * end) * (1 + fat)); rr = np.hypot(U, V_); a = np.mod(np.arctan2(V_, U) * hand + ph, 6.2832); H = np.zeros(U.shape, F); TH, Q, best = np.zeros(U.shape, F), np.zeros(U.shape, F), np.full(U.shape, 9.0, F)
        for k in range(int(turns) + 1):
            th = a + 6.2832 * k; ok = th <= end; R = a0 * np.exp(b * th); T = fat * R; o = (rr - R) / T; m = ok & (np.abs(o) < np.abs(best)); best = np.where(m, o, best); TH = np.where(m, th, TH); Q = np.where(m, T, Q)
        inside_ = np.abs(best) < 1; rib = np.cos(TH * ribs / 6.2832 + 1.1 * (best + 0.3) ** 2); H = np.where(inside_, np.sqrt(np.clip(1 - best ** 2, 0, 1)) * Q * 0.62 * (1 + 0.10 * rib * np.clip(Q / 2.2, 0, 1)), 0); gx, gy = np.gradient(H, axis=1) * n, np.gradient(H, axis=0) * n; L = np.sqrt(gx ** 2 + gy ** 2 + 1); sun = np.array([-0.52, -0.40, 0.76]); lit = (-gx * sun[0] - gy * sun[1] + sun[2]) / L
        tone = 0.9 + 3.9 * np.clip(lit, 0, 1) + np.where(rib > 0.25, 0.35, np.where(rib < -0.45, -0.55, 0)) * np.clip(Q / 1.7, 0, 1) - (2.4 if r < 12 else 1.8) * np.clip((np.abs(best) - 0.66) / 0.34, 0, 1); down = lambda f: f.reshape(hh, n, ww, n).mean((1, 3)); M = down(inside_.astype(F)) > 0.5; t = down(np.where(inside_, tone, 0).astype(F)) / np.maximum(down(inside_.astype(F)), 0.2); th_ = down(TH)
        # what is covered still, by a broken edge
        w = 6.2832 * h(seed, 3, 981); u, v = X + 0.5 - x, Y + 0.5 - y; cov = u * np.cos(w) + v * np.sin(w) - r * (1 - 2 * cover) + 0.22 * r * 2 * (field(X + 17 * seed, Y, max(4.0, r * 0.5), 982) - 0.5) + 1.2 * (N.hash_(np.floor((X + Y) / 3), np.floor((X - Y) / 3), 983) - 0.5) > 0; cov |= (field(X + 31 * seed, Y + 9, max(4.0, r * 0.45), 984) > 0.80)
        where = (self.face if wall else self.floor)[q]; if_, M = M & where, M & where & ~cov
        if M.sum() < 6: return
        img = self.img[q]; r_ = FOSSIL[kind]; c = N.tones(r_, np.clip(t, 0.6, 6)); sh = np.zeros(M.shape, F)
        if opal > 0:
            cell = np.floor(th_ * ribs / 6.2832 + 0.5); own = C.h_(cell, 985 + seed); g = field(X * 0.8 + 50 + 7 * seed, Y * 0.8 + 50, max(3.4, r * 0.42), 986 + seed); o = M & (g > 1.02 - opal * 0.75); k = np.where(own < 0.45, 0, np.where(own < 0.80, 1, 2)); s = np.stack([N.tones(np.asarray(z), np.clip(t - 0.95 + 0.8 * (own - 0.5), 0, 6)) for z in C.OPAL]); pick_ = np.take_along_axis(s, k[None, ..., None], 0)[0]; c = np.where(o[..., None], pick_, c); sh = np.where(o, 0.30, 0.0)
        ring = cv2.dilate(M.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0; ring &= ~M & where; nw = ring & (shifted(M, -1, -1) | shifted(M, 0, -1) | shifted(M, -1, 0)); se = ring & ~nw; img[se] = np.minimum(255, img[se] * 1.24); img[nw] = img[nw] * 0.62; img[M] = c[M]; over = M & (shifted(~M & where, 1, 1) | shifted(~M & where, 0, 1)); img[over] = img[over] * 0.66
        if not hasattr(self, "shine"): self.shine = np.zeros((self.H, self.W), F)
        self.shine[q] = np.maximum(self.shine[q], np.where(M, sh, 0))
        if not wall:                                                               # hairs in the rock, that run out from it
            for i in range(3):
                a_, px, py = 6.2832 * h(seed, 10 + i, 987), x, y; dx, dy = np.cos(a_), np.sin(a_); px, py = x + dx * (r + 1), y + dy * (r + 1)
                for j in range(int(4 + r * 0.7 * h(seed, 20 + i, 987))):
                    px, py = px + dx + 0.7 * (h(seed * 31 + i, j, 988) - 0.5), py + dy + 0.7 * (h(seed * 31 + i, j, 989) - 0.5); A_, B = int(py), int(px)
                    if 0 <= A_ < self.H and 0 <= B < self.W and self.floor[A_, B]: self.img[A_, B] *= 0.70

    def print_(self, name, x, y, flip=False, tone=1.0):
        """What is pressed into a leaf of slate: its line lighter than the stone, and under it a line of shade."""
        self.keep_free(x, y, 6, 6); rows = PRINTS[name]; rows = [r[::-1] for r in rows] if flip else rows; h_, w = len(rows), max(len(r) for r in rows); on, hi = np.zeros((self.H, self.W), bool), np.zeros((self.H, self.W), bool)
        for j, r in enumerate(rows):
            for i, c in enumerate(r):
                a, b = int(y) - h_ // 2 + j, int(x) - w // 2 + i
                if c in "ac" and 0 <= a < self.H and 0 <= b < self.W and self.floor[a, b]: on[a, b] = True; hi[a, b] = c == "c"
        under = shifted(on, 1, 1) & ~on & self.floor; self.img[under] *= 0.80; self.img[on] = self.img[on] * (1 - 0.62 * tone) + np.array([150, 168, 178], F) * 0.62 * tone; self.img[hi] = self.img[hi] * 0.5 + np.array([206, 214, 208], F) * 0.5


# ------------------------------------------------------------------------------------------------------------ the three

class Rimstone(Shells):
    """Ordinary hollows in rimstone: small pools here and there, level with the floor, dripstone and cups of pearls by handfuls near the walls, ferns where it drips, the joints of the wall grown shut in stretches. Nothing in the middle."""
    SEEN = (8, 30); AMBIENT = (0.62, 0.67, 0.70); T = 2.0; RARE = False
    POOLS = ((4.6, 15.6, 2.2, 1.5), (6.4, 16.4, 1.5, 1.3), (12.6, 16.8, 1.7, 1.2), (13.4, 15.6, 1.2, 1.1), (21.6, 14.4, 1.7, 1.1), (20.6, 15.6, 1.2, 1.1), (16.2, 25.4, 2.3, 1.5), (17.9, 26.4, 1.7, 1.3), (23.6, 26.2, 1.4, 1.1), (24.6, 25.2, 1.1, 1.1), (5.4, 29.0, 2.0, 1.5), (4.4, 30.4, 1.6, 1.2), (12.4, 21.9, 1.6, 1.2), (11.6, 21.0, 1.1, 1.0))

    def __init__(self):
        super().__init__(); ty, tx = self.ty, self.tx; T_ = np.zeros((self.th, self.tw), bool)
        for (cx, cy, rx, ry) in self.POOLS: T_ |= ((tx + 0.5 - cx) / rx) ** 2 + ((ty + 0.5 - cy) / ry) ** 2 < 1
        if self.RARE: T_ &= ~((tx > 12) & (tx < 24) & (ty > 21) & (ty < 28))
        T_ = V.whole(T_ & self.floor_t & (self.shell_t == 1), 1) & self.floor_t; self.pools(T_); self.veined(901, 0.44); D = self.pan_D; drip = lambda q: C.drip(*q)
        put = lambda s, x, y, w=9, d=7, light=None: self.stand(s, x, y, w, d, getattr(s, "glow", None), light) if self.floor[int(y), int(x)] and self.floor[int(y) - 6, int(x)] and D[int(y) - 2, int(x)] < -1 else None
        dry = lambda x, y: (D[int(y) - 5:int(y) + 1, max(0, int(x) - 6):int(x) + 7] < -1.5).all(); self.keep((20, 24), (20, 25), *[(x, y) for x in (9, 10) for y in range(8, 14)], *[(x, y) for x in (18, 19) for y in range(29, 40)]); at = lambda s, tx, ty, light=None: self.stand(s, tx * 16 + 8, ty * 16 + 14, 7, 6, getattr(s, "glow", None), light, ok=dry, reach=0) or print("no room at", tx, ty)
        # dripstone by twos and threes, a tall one and its small ones
        for (q, x, y) in (((0, 5.0, 20), 1, 14), ((7, 3.4, 8), 2, 13), ((1, 4.4, 13), 12, 13), ((2, 3.6, 9), 13, 13), ((8, 5.0, 18), 24, 22), ((9, 3.6, 9), 23, 22), ((5, 4.2, 12), 9, 26), ((7, 3.4, 8), 10, 27), ((3, 5.0, 21), 12, 29), ((2, 3.4, 9), 11, 29), ((4, 5.4, 12, 6, 1.0, None, 0.5), 15, 21), ((6, 4.4, 13), 5, 33), ((9, 3.4, 8), 20, 20)): at(C.drip(*q), x, y)
        # cups of pearls
        for (k, x, y) in ((1, 7, 13), (2, 8, 12), (0, 24, 14), (0, 11, 25), (2, 12, 26), (3, 23, 27), (0, 8, 28)): s = C.nest(k, (6.0, 6.4, 5.0, 5.6)[k], (4, 5, 3, 1)[k]); at(s, x, y, (2.0, (0.62, 0.74, 0.70), 0.46))
        # what grows: round leaves with a drop on each, by ones and twos, near the water and never before it; low rosettes of the same mint; and few flowers, which bring the colour
        for (k, x, y) in ((0, 4, 12), (1, 10, 16), (2, 23, 17), (3, 14, 20), (4, 10, 21), (5, 13, 24), (6, 22, 25), (7, 7, 27), (8, 2, 27)): at(C.dropleaf(k, 0.82, 4 if k % 3 else 3), x, y)
        for (k, x, y) in ((0, 2, 17), (1, 14, 18), (2, 19, 17), (3, 16, 23), (4, 21, 27), (5, 9, 31), (6, 1, 15), (7, 12, 19)): at(C.cupleaf(k * 3, 0.76, 6, C.CUPLEAF), x, y)
        for (k, x, y) in ((0, 8, 15), (1, 20, 18), (2, 19, 22), (3, 14, 28), (4, 7, 32), (5, 15, 29)): at(C.cupleaf(k * 3 + 1, 0.80, 6, C.CORAL), x, y, (1.5, (0.90, 0.74, 0.66), 0.28))
        # and where those leaves came down on the water they float
        for (k, x, y) in ((0, 66, 244), (1, 206, 258), (2, 350, 236), (3, 192, 346), (4, 250, 408), (5, 68, 468), (6, 402, 418)):
            if D[y, x] > 6: Land.stand(self, C.floatleaf(k, 2 + int(2.2 * h(k, 1, 914)), k in (1, 2, 5)), x, y, 3, 3, C.floatleaf(k, 2 + int(2.2 * h(k, 1, 914)), k in (1, 2, 5)).glow, None, False)
        self.fall = [(74, 256), (208, 268), (344, 232), (262, 408), (390, 416), (84, 468), (166, 512), (196, 344), (288, 422)]
        for i, (cx, cy, rx, ry) in enumerate(self.POOLS):
            if T_[min(self.th - 1, int(cy)), int(cx)]: self.light(cx * 16, cy * 16, 2.6 + 0.9 * rx, (0.36, 0.80, 0.80), 0.42)

    def things(self, t): return [self.digging(326, 398, "North", 4, "copper")]
    def carried(self): return [(326, 390, 7.0, (0.78, 0.68, 0.56), 0.62)]
    def air(self, v):
        self.drops(v, self.fall)
        g = (N.hash_(np.floor((self.xx[v.q] + 6 * np.sin(v.t * 0.5)) / 9), self.yy[v.q], 921) > 0.93) & self.water[v.q] & (np.mod(self.xx[v.q] + (N.hash_(0 * self.yy[v.q], self.yy[v.q], 922) * 40).astype(int), 19) < 3) & (self.pan_near[v.q] > 1.5); v.out[g] = v.out[g] * 0.45 + np.array([214, 250, 244], F) * 0.55


# a fossil's tones: the first are the slate it lies in
FOSSIL = dict(bronze=A("#1c2433", "#3c3338", "#5e463c", "#856542", "#ae8a50", "#d3b474", "#f0dda8"), chalk=A("#1c2433", "#3a4557", "#5b687a", "#808e9b", "#a6b1b6", "#cad0cc", "#ebece0"))


class Slate(Shells):
    """Ordinary hollows in slate: shells half in the ground by handfuls as a tide left them, prints of what lived there, leaves of slate that lean, a fern rolled up like the shells, a snail that carries a light. Nothing in the middle; one larger shell at the foot of a wall."""
    SEEN = (40, 30); AMBIENT = (0.64, 0.67, 0.74); T = 2.0; BIG = (366, 746)

    def __init__(self):
        super().__init__(); X, Y = self.X, self.Y; put = lambda s, x, y, w=9, d=7, light=None: self.stand(s, x, y, w, d, getattr(s, "glow", None), light) if self.floor[int(y), int(x)] and self.floor[int(y) - 6, int(x)] else None
        self.keep((15, 43), (15, 42), *[(x, y) for x in (18, 19) for y in range(38, 45)], *[(x, y) for x in (8, 9) for y in range(63, 78)])
        for (name, x, y, f) in (("fern", 208, 716, 0), ("fish", 296, 806, 0), ("three", 92, 706, 0), ("coil", 372, 800, 0), ("leaf", 246, 768, 0), ("fern2", 150, 860, 1), ("fish", 90, 1000, 1), ("leaf", 192, 940, 1), ("coil", 52, 938, 0), ("fern", 330, 966, 1), ("three", 236, 858, 0), ("fern2", 398, 1000, 0), ("leaf", 322, 712, 0), ("fish", 146, 978, 0)): self.print_(name, x, y, f)
        bx, by = self.BIG; self.fossil(bx, by, 25, "bronze", 5, 0.30, 0.72, False, 2.9, 2.1, 30)
        for (k, x, y) in ((0, 226, 802), (4, 246, 810), (1, 206, 814), (2, 296, 734), (4, 316, 746), (0, 56, 716), (4, 76, 728), (1, 100, 742), (3, 172, 900), (0, 194, 908), (4, 156, 916), (0, 72, 964), (1, 52, 978), (4, 92, 982), (2, 372, 1006), (4, 394, 1012), (0, 312, 942), (4, 294, 952), (1, 186, 736), (4, 376, 826), (0, 140, 846), (3, 334, 1026)):
            self.fossil(x, y, (9.4, 8.6, 9.8, 9.0, 7.2)[k] * (0.94 + 0.2 * h(x, y, 971)), ("bronze", "chalk", "bronze", "chalk", "bronze")[k], x * 3 + y, 0.12 + 0.30 * h(x, y, 972), (0, 0, 0.8, 1.3, 0)[k])
        for (q, x, y) in (((0, 9, 3.6, 15, 0.30, 0.45), 268, 716), ((2, 11, 3.6, 11, 0.30, 0.30), 284, 724), ((3, 8, 4.0, 17, 0.25, 0.60), 140, 936), ((5, 7, 3.4, 9, 0.35, 0.50), 154, 944), ((0, 8, 3.4, 12, 0.30, 0.50), 394, 938), ((7, 10, 3.6, 13, 0.30, 0.40), 42, 912), ((5, 7, 3.4, 9, 0.35, 0.45), 56, 920), ((8, 9, 3.6, 14, 0.30, 0.50), 196, 838), ((2, 10, 3.6, 10, 0.30, 0.35), 404, 780), ((0, 8, 3.6, 14, 0.30, 0.50), 392, 772)): put(C.slab(*q), x, y, 10, 7)
        self.strew(lambda i: C.curlfern(i, 0.85 + 0.3 * h(i, 1, 933), 3 + (h(i, 2, 933) > 0.6)), [(206, 772), (220, 778), (196, 782), (340, 806), (354, 812), (112, 872), (126, 878), (212, 966), (224, 972), (200, 978), (60, 1012), (348, 1002), (336, 1008), (402, 722), (48, 700), (118, 954), (292, 780), (170, 1002)], 933, near=1)
        for (x, y, k) in ((258, 836, 0), (110, 916, 1), (348, 700, 0), (380, 962, 1), (84, 768, 0)):
            s = C.lampsnail(k); g = s.glow
            if x > 280: s, g = flipped(s), flipped(g)
            s.glow = g; put(s, x, y, 9, 6, (5.0, (0.98, 0.68, 0.34), 0.72))
        for (x, y) in self.faces(2):
            if 40 < y < 65 and h(x, y, 935) < 0.24: self.fossil(x * 16 + 4 + 9 * h(x, y, 936), y * 16 + 6 + 5 * h(x, y, 934), 5.4 + 3.4 * h(x, y, 938), "bronze" if h(x, y, 937) < 0.6 else "chalk", x * 7 + y, 0.05, 0.9 if h(x, y, 939) < 0.2 else 0.0, True)
        self.light(bx - 6, by - 10, 5.0, (0.60, 0.70, 0.92), 0.42)
        for (x, y) in ((230, 730), (330, 780), (120, 890), (70, 710), (330, 980)): self.light(x, y, 6.0, (0.56, 0.60, 0.70), 0.26)

    def bed(self, x, y, wide, deep, seed, chips=4):
        """How a thing sits in the slate: a line of dark where it goes into the floor, and the floor broken a little round it, a few thin pieces lifted."""
        X, Y = self.X, self.Y; q = (slice(max(0, int(y - 3 * deep - 8)), int(y + deep + 10)), slice(max(0, int(x - wide - 14)), int(x + wide + 15))); u, v = (X[q] - x) / wide, (Y[q] - y + deep * 0.6) / deep; d = np.hypot(u, v); m = self.floor[q] & (d < 1.12 + 0.5 * (field(X[q] + seed, Y[q], 4, 972) - 0.5)); self.img[q][m] *= 0.70
        for i in range(chips): a = 6.2832 * (i + 0.6 * h(i, seed, 973)) / chips + 0.3; dd = 1.05 + 0.35 * h(i, seed, 974); self.leafed(x + np.cos(a) * wide * dd, y - deep * 0.6 + np.sin(a) * deep * dd * 1.15, a, (3.0 if wide < 12 else 5.0) + (2.0 if wide < 12 else 4.5) * h(i, seed, 975), seed * 7 + i)

    def leafed(self, x, y, way, r, seed):
        """A leaf of slate lifted out of the floor: broken off by four or five cuts, its broad side a tone lighter than the floor, a line of light where an edge looks up to it, two thin layers to be seen at its lower edge, and its own shade under it."""
        X, Y = self.X, self.Y; q = (slice(max(0, int(y - 20)), int(y + 21)), slice(max(0, int(x - 20)), int(x + 21))); u, v = X[q] - x, Y[q] - y; m = self.floor[q].copy(); n = 4 + int(2 * h(seed, 9, 941))
        for k in range(n): a = way + 6.2832 * (k + 0.45 * (h(seed, k, 942) - 0.5)) / n; m &= u * np.cos(a) + v * np.sin(a) < r * (0.62 + 0.50 * h(seed, k, 943))
        if m.sum() < 8: return
        r_ = FLOORS["slate"][0]; img = self.img[q]; under = shifted(m, 0, 1) & ~m & self.floor[q]; under2 = shifted(m, 0, 2) & ~m & ~under & self.floor[q]; sh = (shifted(m, 1, 3) | shifted(m, 2, 3) | shifted(m, 1, 2)) & ~m & ~under & ~under2 & self.floor[q]; img[sh] *= 0.60
        t = 3.2 + 1.1 * (h(seed, 4, 941) - 0.35) + 0.9 * (m & ~shifted(m, 1, 1)) - 0.5 * (m & ~shifted(m, -1, 0)) - 0.9 * (np.abs(field(X[q] + 13 * seed, Y[q], 6, 945) - 0.5) < 0.03); img[m] = N.tones(N.fine(r_), 2 * np.clip(t, 0, 4))[m]; img[under] = r_[1]; img[under2] = r_[0] * 0.72

    def inwall(self, s, x, y):
        """Something that sits in the face of a wall, half out of it."""
        o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:], o.rgb[:] = s.on, s.rgb * 0.82; self.items.append([(int(y) // 16 + 1) * 16 - 0.4, len(self.items), o, int(x), int(y), False, False, (int(x), (int(y) // 16 + 1) * 16 + 4)])

    def paint(self, v): v.glow = np.maximum(v.glow, self.shine[v.q])
    def things(self, t): return [self.digging(252, 700, "North", 4, "bronze")]
    def carried(self): return [(252, 692, 7.0, (0.78, 0.68, 0.56), 0.62)]
    def air(self, v): motes(v, 26, 943, (40, 680, 420, 1030), (90, 96, 120), 5.0, 6.0, 0.8)


class Stonewood(Slate):
    """A rare hollow in slate: trees that turned to stone before there was anybody to see it. Some stand to their boughs, and have leaves of opal; some broke off, ring in ring in all the colours stone can take; some lie as they fell, in lengths, for stone breaks clean across."""
    STAGE, ALL, SEEN, T = "stonewood", 2, (1, 22), 2.0; AMBIENT = (0.62, 0.66, 0.74)

    def __init__(self):
        Shells.__init__(self); self.own_ = []; X, Y = self.X, self.Y; put = lambda s, x, y, w=9, d=7, light=None: self.stand(s, x, y, w, d, getattr(s, "glow", None), light) if self.floor[int(y), int(x)] and self.floor[int(y) - 6, int(x)] else None
        # the leaves that did come down lie in the slate, some as prints, some still bright
        for i, (x, y) in enumerate(self.some(15, 991, (2, 5, 26, 20), lambda x, y: True, 34)): self.print_("leaf" if i % 3 else "fern2", x, y, i % 2, 0.9)
        self.shine = np.zeros((self.H, self.W), F)
        for (cx, cy) in ((118, 150), (300, 208), (206, 292), (70, 262)):
            for i in range(26):
                a, d = 6.2832 * h(i, cx, 992), 34 * h(i, cy, 993) ** 0.7; x, y = int(cx + np.cos(a) * d), int(cy + np.sin(a) * d * 0.7); rows = C.LEAVES[int(5 * h(i, cx, 994))]; r_ = np.asarray(C.OPAL[int(2.6 * h(i, cy, 995))])
                for j, row in enumerate(rows):
                    for k, ch in enumerate(row):
                        if ch != "." and 0 <= y + j < self.H and 0 <= x + k < self.W and self.floor[y + j, x + k]: self.img[y + j, x + k] = r_[{"a": 3, "b": 2, "c": 1}[ch]]; self.shine[y + j, x + k] = 0.35
        for (k, x, y) in ((0, 340, 262), (4, 356, 270), (1, 52, 116), (2, 250, 110)): self.fossil(x, y, (9.4, 8.6, 9.8, 9.0, 7.2)[k], ("bronze", "chalk", "bronze", "chalk", "bronze")[k], x * 3 + y, 0.2, (0, 0, 0.8, 1.3, 0)[k])
        self.keep((15, 13), (15, 14)); at = lambda s, tx, ty, light=None, w=9, d=7, reach=1: self.stand(s, tx * 16 + 8, ty * 16 + 14, w, d, getattr(s, "glow", None), light, reach=reach)
        for (q, x, y, r) in (((0, 7.4, 46, 1.0, 74), 6, 9, 5.6), ((1, 6.8, 40, 0.9, 60), 20, 13, 5.4), ((3, 7.0, 42, 0.90, 62), 10, 18, 5.6), ((5, 6.2, 36, 0.8, 44), 3, 16, 4.6)): s = C.stonetree(*q); at(s, x, y, (r, (0.50, 0.82, 0.86), 0.56), 15, 12); self.light(x * 16 + 8, y * 16 - 26, r, (0.66, 0.60, 0.92), 0.26)
        for (q, x, y) in (((0, 8.0, 34), 12, 7), ((1, 8.6, 50, (0.06, 0), 6, 3), 23, 11), ((2, 8.0, 9, (0, 0), 6, 0), 9, 12), ((3, 6.4, 22, (-0.1, 0), 5, 1), 16, 10), ((4, 8.4, 28, (-0.05, 0), 5, 2), 6, 18), ((5, 7.4, 8, (0, 0), 6, 0), 17, 17), ((6, 7.0, 16, (0.08, 0), 5, 1), 3, 10), ((7, 6.6, 26, (0.04, 0), 5, 2), 24, 15)): at(C.stonetrunk(*q), x, y, None, 13, 10)
        for (q, x, y) in (((0, 6.2, 12, 0.35), 10, 13), ((1, 6.0, 12, 0.42), 11, 13), ((3, 5.9, 11, 0.38), 12, 13), ((4, 5.7, 12, 0.35), 13, 13), ((2, 6.6, 12, 2.4), 5, 13), ((7, 5.6, 10, 1.1), 20, 18), ((8, 6.4, 13, 0.8), 9, 6)): at(C.stonedrum(*q), x, y, None, 9, 8, 0 if y == 13 and x > 9 else 1)      # (one that fell from its stump to the east, and broke in four)
        for i, (x, y) in enumerate(((14, 9), (13, 10), (4, 8), (17, 5), (22, 16), (18, 15), (17, 14), (5, 19), (14, 17), (25, 13))): at(C.curlfern(i, 0.85 + 0.3 * h(i, 1, 933), 3 + (h(i, 2, 933) > 0.6)), x, y)
        for (x, y, k) in ((8, 10, 0), (22, 18, 1)):
            s = C.lampsnail(k); g = s.glow
            if x > 17: s, g = flipped(s), flipped(g)
            s.glow = g; at(s, x, y, (4.6, (0.98, 0.68, 0.34), 0.66))

    def things(self, t): return [self.digging(246, 224, "West", 5, "bronze")]
    def carried(self): return [(246, 216, 6.0, (0.78, 0.68, 0.56), 0.56)]
    def air(self, v): motes(v, 60, 943, (30, 60, 420, 330), (110, 150, 168), 4.0, 8.0, 0.9)


HUE = dict(rose=(C.ROSE, (1.0, 0.44, 0.60)), violet=(C.VIOLET, (0.66, 0.46, 1.0)), aqua=(C.AQUA, (0.30, 0.86, 0.92)), gold=(C.GOLD, (1.0, 0.70, 0.32)))


class Deeprock(Shells):
    """Ordinary hollows in deeprock: rock polished by its own weight, so that it mirrors what stands on it; crystals out of the floor and the walls by handfuls, one colour to a neighbourhood; round stones, some broken open; a flower of stone here and there. Nothing in the middle."""
    SEEN = (71, 30); AMBIENT = (0.62, 0.58, 0.66); T = 2.0
    GEMS = ((0, 5, 3.4, 18, 6.4, "rose", 66, 1262), (11, 4, 2.8, 11, 5.0, "rose", 84, 1272), (12, 5, 3.2, 15, 6.0, "rose", 262, 1244), (13, 3, 2.8, 10, 4.6, "rose", 246, 1252), (20, 5, 3.0, 14, 6.0, "rose", 330, 1352), (21, 3, 2.6, 9, 4.6, "rose", 314, 1358), (14, 6, 3.4, 17, 6.8, "rose", 116, 1336), (1, 6, 3.6, 16, 6.8, "violet", 396, 1250), (16, 4, 3.0, 12, 5.4, "violet", 380, 1258), (17, 5, 3.4, 15, 6.4, "violet", 390, 1420), (15, 3, 2.6, 9, 4.4, "violet", 376, 1428), (18, 5, 3.3, 16, 6.4, "violet", 214, 1400), (19, 4, 2.8, 11, 5.2, "violet", 230, 1408), (23, 5, 3.0, 13, 5.6, "violet", 344, 1502), (22, 5, 3.2, 15, 6.2, "aqua", 34, 1508), (24, 3, 2.6, 9, 4.6, "aqua", 50, 1516), (25, 5, 3.4, 17, 6.4, "aqua", 150, 1540), (26, 4, 2.8, 10, 5.0, "aqua", 134, 1550), (27, 4, 2.8, 11, 5.0, "aqua", 116, 1462))
    GEODES = ((0, 7.0, "violet", 0.62, 176, 1262), (2, 5.4, "rose", 0.0, 162, 1272), (4, 7.2, "rose", 0.62, 68, 1322), (5, 5.0, "rose", 0.0, 84, 1330), (1, 6.4, "gold", 0.62, 298, 1300), (6, 5.6, "gold", 0.0, 282, 1308), (3, 8.4, "violet", 0.66, 262, 1484), (7, 5.2, "violet", 0.0, 280, 1492), (8, 5.0, "aqua", 0.0, 88, 1560), (9, 6.6, "aqua", 0.62, 72, 1552), (10, 5.4, "violet", 0.0, 352, 1246))
    FLOWERS = ((0, 232, 1330), (1, 246, 1338), (2, 372, 1360), (1, 386, 1368), (0, 296, 1424), (1, 60, 1470), (0, 74, 1478), (2, 178, 1500), (1, 230, 1290))
    BUGS = ((146, 1300, 0, "rose"), (330, 1452, 1, "violet"), (110, 1512, 0, "aqua"))
    near_hue = staticmethod(lambda x, y: "aqua" if y > 88 and x < 13 else "violet" if y > 84 or x > 20 else "rose")

    def __init__(self):
        super().__init__(); X, Y = self.X, self.Y; put = lambda s, x, y, w=9, d=7, light=None: self.stand(s, x, y, w, d, getattr(s, "glow", None), light) if self.floor[int(y), int(x)] and self.floor[int(y) - 6, int(x)] else None
        if self.STAGE == "shells": self.keep((12, 82), (12, 81), *[(x, y) for x in (8, 9) for y in range(68, 78)])
        else: self.keep((12, 12), (12, 13), *[(x, y) for x in (12, 13) for y in range(0, 7)])
        # flecks of gold in the floor, along the bands
        there = field(X, Y * 1.2, 34, 824) > 0.52; fleck = self.floor & (self.shell == 3) & there & (N.hash_(X, Y, 951) > 0.9966); self.img[fleck] = np.array([214, 160, 84], F); e = shifted(fleck, 1, 0) & ~fleck & (N.hash_(X, Y, 952) > 0.5) & self.floor; self.img[e] = np.array([156, 106, 66], F)
        for (sd, n, r, tall, wide, of, x, y) in self.GEMS: put(C.gems(sd, n, r, tall, wide, HUE[of][0]), x, y, wide + 3, 8, (3.2 if tall > 12 else 2.2, HUE[of][1], 0.46))
        for (sd, r, of, op, x, y) in self.GEODES: put(C.geode(sd, r, HUE[of][0], op), x, y, r + 2, 8, (1.8, HUE[of][1], 0.32) if op else None)
        for (k, x, y) in self.FLOWERS: put(C.stoneflower(k + int(x), (0.68, 0.56, 0.72)[k], (6, 5, 6)[k], HUE[self.near_hue(x / 16, y / 16)][0]), x, y, 8, 7)
        for (x, y, f, of) in self.BUGS: self.bug(x, y, f, of)
        self.others(put)
        for (x, y) in self.faces(3):
            if self.SEEN[0] < y < self.SEEN[0] + self.SEEN[1] and h(x, y, 955) < 0.24:
                of = self.near_hue(x, y); s = C.wallgems(int(40 * h(x, y, 956)), HUE[of][0], 4 + int(2 * h(x, y, 957)), 11 + 4 * h(x, y, 958)); Y0 = (y + 1) * 16; self.items.append([Y0 - 0.4, len(self.items), s, x * 16 + 8, Y0 - 3, False, False, (x * 16 + 8, Y0 + 4)]); self.items.append([Y0 - 0.3, len(self.items), s.glow, x * 16 + 8, Y0 - 3, True, False, None]); self.light(x * 16 + 8, Y0 + 2, 2.8, HUE[of][1], 0.44)

    def others(self, put):
        for (x, y, r, of, a) in ((90, 1280, 6.0, "rose", 0.20), (290, 1270, 6.0, "rose", 0.20), (380, 1400, 6.0, "violet", 0.22), (240, 1440, 7.0, "violet", 0.22), (90, 1520, 6.0, "aqua", 0.24)): self.light(x, y, r, HUE[of][1], a)

    def bug(self, x, y, f, of):
        s = C.gembug(HUE[of][0], f); g = s.glow; s, g = (flipped(s), flipped(g)) if f else (s, g); s.glow = g
        if self.floor[int(y), int(x)]: self.stand(s, x, y, 6, 4, g, (1.3, HUE[of][1], 0.26))

    def mirrored(self, v, things=(), strong=0.36, fades=30.0):
        """
        The floor is polished: what stands on it is seen in it (the owner: "softer and more blurred reflections"): clear only where it touches the floor, and the farther from that the fainter and the more it runs, most of all downward, as in stone that is smooth and no mirror. For the game: a picture of each thing made once, turned over and blurred, laid on the ground.
        """
        floor = (self.floor & (self.shell == 3))[v.q]; C_, A_ = np.zeros((v.H, v.W, 3), F), np.zeros((v.H, v.W), F); far = np.zeros((v.H, v.W), F)
        for (s, X, Y) in sorted([(i[2], i[3], i[4]) for i in self.items] + [(th[1], th[2], th[3]) for th in things], key=lambda q: q[2]):
            if X - s.ox > v.x0 + v.W or X - s.ox + s.on.shape[1] < v.x0 or Y < v.y0 - 2 or Y - s.oy > v.y0 + v.H or not s.on.any(): continue
            a, b = np.nonzero(s.on); low = a.max(); up = low - a; base = int(Y) + low - s.oy; R, B = np.round(base + 1 + up * 0.86).astype(int) - v.y0, b - s.ox + int(X) - v.x0; ok = (R >= 0) & (R < v.H) & (B >= 0) & (B < v.W); R, B, a, b, up = R[ok], B[ok], a[ok], b[ok], up[ok]; C_[R, B] = s.rgb[a, b]; A_[R, B] = np.clip(1 - up / fades, 0, 1) ** 1.3; far[R, B] = up
        out, total = np.zeros_like(C_), np.zeros_like(A_)
        for (lo, hi, sx, sy) in ((-1, 5, 0.7, 1.0), (4, 13, 1.3, 2.3), (12, 60, 2.1, 4.2)):                                        # near its foot, halfway, and far: each blurred more than the last, and they run into one another
            w = A_ * np.clip(np.minimum(far - lo, hi - far) / 2.0, 0, 1) * (far >= 0); w2 = cv2.GaussianBlur(w, (0, 0), sigmaX=sx, sigmaY=sy); out += cv2.GaussianBlur(C_ * w[..., None], (0, 0), sigmaX=sx, sigmaY=sy); total += w2
        z = np.clip(total, 0, 1) * strong * floor; c = out / np.maximum(total, 1e-4)[..., None]; v.img[:] = v.img * (1 - z[..., None]) + c * z[..., None]

    def paint(self, v): self.mirrored(v, self.things(v.t))
    def things(self, t): return [self.digging(196, 1320, "North", 4, "iron")]
    def carried(self): return [(196, 1312, 7.0, (0.78, 0.68, 0.58), 0.60)]
    def air(self, v): motes(v, 50, 963, (40, 1210, 410, 1570), (128, 92, 124), 6.0, 6.0, 0.8)


class Stonegarden(Deeprock):
    """A rare hollow in deeprock: flowers of stone in beds, a colour to each, and beetles that go from one to the next as others do in a meadow; between them seeds of crystal that have just come up."""
    STAGE, ALL, SEEN, T = "stonegarden", 3, (1, 22), 2.0
    GEMS = ((12, 5, 3.2, 16, 6.0, "rose", 352, 78), (13, 3, 2.8, 10, 4.6, "rose", 368, 88), (18, 5, 3.3, 16, 6.4, "aqua", 44, 176), (19, 4, 2.8, 11, 5.2, "aqua", 58, 186), (17, 5, 3.4, 15, 6.4, "violet", 384, 268), (16, 4, 3.0, 12, 5.4, "violet", 370, 278))
    GEODES = ((3, 8.0, "gold", 0.66, 236, 72), (6, 5.4, "gold", 0.0, 252, 82), (0, 7.0, "violet", 0.62, 300, 316), (7, 5.2, "violet", 0.0, 316, 322))
    FLOWERS, BUGS = (), ((120, 246, 0, "aqua"), (152, 210, 1, "aqua"), (302, 118, 0, "rose"), (338, 176, 1, "rose"), (258, 262, 0, "violet"), (222, 150, 1, "gold"), (92, 284, 0, "aqua"))
    near_hue = staticmethod(lambda x, y: "aqua" if x < 10 else "violet" if y > 14 else "gold" if x < 15 else "rose")
    BEDS = (("rose", ((262, 104), (278, 98), (296, 96), (314, 100), (330, 108), (342, 120), (272, 116), (290, 112), (308, 114), (324, 124))), ("rose", ((350, 146), (358, 158), (362, 172), (344, 160), (348, 176))), ("aqua", ((64, 222), (76, 212), (92, 206), (108, 204), (124, 208), (138, 216), (80, 228), (96, 220), (112, 220), (128, 226))), ("aqua", ((62, 262), (70, 274), (82, 266), (100, 262), (114, 268), (106, 280))),
            ("violet", ((214, 236), (230, 230), (246, 228), (264, 232), (280, 240), (224, 248), (240, 244), (258, 246), (274, 254))), ("gold", ((184, 128), (196, 118), (210, 124), (200, 134), (216, 136))), ("violet", ((300, 262), (314, 268), (328, 276), (306, 276))))

    def others(self, put):
        for (of, bed) in self.BEDS:
            for i, (x, y) in enumerate(bed): s = C.stoneflower(i * 7 + int(x), 0.52 + 0.17 * h(i, x, 996), 5 + (h(i, y, 996) > 0.5), HUE[of][0]); self.stand(s, x, y, 7, 6, s.glow, None, reach=1, loose=4.0) if h(i, x, 999) > 0.12 else None
            cx, cy = np.mean(bed, 0); self.light(cx, cy - 4, 4.6, HUE[of][1], 0.44)
            for i in range(5):
                a = 6.2832 * h(i, cx, 997); x, y = cx + np.cos(a) * 38 * h(i, cy, 998), cy + 4 + np.sin(a) * 22; 0 <= int(y) < self.H and 0 <= int(x) < self.W and not self.near(x, y, 1) and put(C.gems(60 + i, 3, 1.8, 5.5, 2.8, HUE[of][0]), x, y, 5, 4)

    def things(self, t): return [(209, (sprite("sprites/explorer-North-0.*.png")), 200, 208, None, False)]
    def carried(self): return [(200, 200, 6.4, (0.78, 0.68, 0.58), 0.56)]
    def air(self, v): motes(v, 50, 963, (30, 60, 420, 330), (128, 92, 124), 6.0, 6.0, 0.9)


class Blocks(Shells):
    """A few blocks of one rock, and the explorer in the middle of a stroke at them."""
    STAGE = "blocks"; CHIPS = {1: ("#4d6b6e", "#30494c", "#7b9f9a", "#c4d8b6"), 2: ("#4f637d", "#2e3b50", "#7b92a8", "#a9bac5"), 3: ("#6b3e55", "#3f2032", "#9c687c", "#f492a6")}

    def __init__(self, k, metal):
        self.ALL, self.metal = k, metal; super().__init__(); self.own_ = []; self.items = []
        if k == 1: self.veined(902, 0.30)
        if k == 2: self.shine = np.zeros((self.H, self.W), F); self.fossil(8.3 * 16, 4 * 16 + 8, 7.6, "bronze", 12, 0.05, 0.0, True)
        if k == 3:
            for (x, sd) in ((9.5, 3), (8.0, 7)): s = C.wallgems(sd, C.ROSE, 4, 12); self.items += [[79.6, len(self.items), s, int(x * 16), 77, False, False, (int(x * 16), 84)], [79.7, len(self.items) + 1, s.glow, int(x * 16), 77, True, False, None]]; self.light(x * 16, 80, 2.4, (1.0, 0.44, 0.60), 0.4)
        self.still()

    def shot(self):
        x, y = 5.6 * 16, 4.9 * 16; hit = (x + 23, y - 14); c = A(*self.CHIPS[self.ALL])
        def air(v):
            for i in range(15):                                                       # what flies: chips of this rock, larger near the blow
                a, d = -2.9 + 1.7 * h(i, 1, 1001), 5 + 17 * h(i, 2, 1001); u, w = int(hit[0] + np.cos(a) * d) - v.x0, int(hit[1] + np.sin(a) * d * 0.8 + 0.03 * d * d) - v.y0; q = 2 if i % 3 else 1; v.out[w:w + q, u:u + q] = c[i % 4] * 1.15
            for (dx, dy, k) in ((0, 0, 1), (1, 0, 0.8), (-1, 0, 0.8), (0, 1, 0.8), (0, -1, 0.8), (3, 0, 0.6), (-3, 0, 0.6), (0, 3, 0.6), (0, -3, 0.6), (2, 0, .7), (-2, 0, .7), (0, 2, .7), (0, -2, .7)): u, w = int(hit[0]) + dx - v.x0, int(hit[1]) + dy - v.y0; v.out[w, u] = v.out[w, u] * (1 - k) + np.array([255, 246, 214], F) * k
        return self.picture(46, 22, 144, 88, 2.0, [self.digging(x, y, "East", 6, self.metal)], [(x + 4, y - 8, 8.0, (0.66, 0.60, 0.54), 0.6)], (1.02, 1.02, 1.04), day=0.0, paint=getattr(self, "paint", None), air=air, bloom=0.35)


PLACES = dict(rimstone=Rimstone, slate=Slate, deeprock=Deeprock, stonewood=Stonewood, stonegarden=Stonegarden)




if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); which = sys.argv[2:] or ["bare"]
    for name in which:
        if name in PLACES:
            p = PLACES[name](); print(name, "left out:", getattr(p, "left_out", [])); p.still(); y0, n = p.SEEN; save(p.picture(0, y0 * 16, None, n * 16, p.T, p.things(p.T), p.carried(), p.AMBIENT, day=0.0, paint=getattr(p, "paint", None), air=p.air, bloom=0.35), os.path.join(out, name + ".png"), 3)
    if "bare" in which:
        p = Shells(); p.print_("fern", 230, 960); p.print_("fish", 150, 1000); p.print_("three", 280, 1010); p.print_("coil", 200, 1040); p.print_("leaf", 330, 930, True); p.print_("fern2", 120, 930); p.still(); im = np.clip(p.img, 0, 255).astype(np.uint8); Image.fromarray(im).save(os.path.join(out, "bare.png"))
