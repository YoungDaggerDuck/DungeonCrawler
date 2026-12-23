# The Blushgrove, the cosiest place there is (the owner, 23 December 2026: "Be creative for blushgrove! Make it so fucking insanely cozy! Go above and beyond for this! Mission critical task!"). A clearing in the mossrock, all under cherries. In its middle
# the oldest cherry of all, with paper lanterns in its boughs and a warm table under it, where one sits down; a tiny tea house; a pond of koi with a red bridge; a hot spring that is taken already, by capybaras; a hammock, a swing, a cat. By day the light is
# gold; then it is dusk, and the lanterns come on one after another. Everything lies on flat ground, on whole tiles (V.tiled); nothing here hurts anybody.
#
#   python3 -I tools/mockups/stage_maps.py blush && tools/check.sh --plain StageShots && python3 -W ignore tools/mockups/blushgrove.py out-folder [whole | film | shot when ...]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
from calm import creature, leaning  # noqa: E402
import blossoms as B  # noqa: E402
import cozy as C  # noqa: E402
import greenery as N  # noqa: E402
import lively as V  # noqa: E402

F = np.float32
POOL = ramp("#b4e2c6", "#8ed0b8", "#6bbcac", "#52a5a0", "#418e94", "#377a87", "#30697a")
DUSKY = ramp("#f0b0c4", "#d592bc", "#a87cb8", "#7a6cb0", "#5c60a4", "#4a5696", "#404c86")
MILK = ramp("#c9ece2", "#aadfd6", "#8dcfca", "#79c1c0", "#6cb4b8")
SLAB = ramp("#5c5568", "#7d7486", "#9e94a1", "#bdb2b8", "#d8cfce", "#efe8e2")
PETAL = np.stack([np.asarray(c, F) for c in (B.PINK[3], B.PINK[4], B.PINK[5], B.PALE[5], B.PALE[6])])
RED = ramp("#5c2030", "#862c38", "#b13e42", "#d25c50", "#ea8064", "#f8ab84")
LAMP_LIGHT = (1.16, 0.62, 0.34)
TREE = (448, 300)
HOUSE = (212, 250)
SPRING = (694, 214)
TABLE = (448, 366)
SPAN = 44.0                                                                      # how long the film is, at the most
POURS = tuple(np.arange(1.6, 44, 5.2))                                              # when the bamboo tips
CALLS = ((9.6, 14.4, 620, 376),)                                                    # when the koi come to somebody at the water, and where
POSTS = [(418, 566), (490, 500), (404, 452), (344, 366), (246, 288), (178, 276), (560, 492), (628, 462), (640, 296), (384, 344), (514, 344), (634, 254), (752, 268), (190, 404)]
PETAL_BITS = [V.drawn(r, p) for p in (dict(a="#ffc4d2", b="#f7a0b6"), dict(a="#ffdfe2", b="#fbbcc6"), dict(a="#f9a8bc", b="#e87f9e")) for r in (["a.", ".b"], ["ab"], ["a"], ["b.", "a."], ["aa", ".b"])]


def curve(points, step=2.0):
    """A line that goes softly through its points, a place every `step` pixels."""
    P = np.array([points[0]] + list(points) + [points[-1]], float); out = []
    for a, b, c, d in zip(P, P[1:], P[2:], P[3:]):
        n = max(2, int(np.hypot(*(c - b)) / step))
        for u in np.arange(n) / n: out.append(0.5 * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u ** 3))
    return np.array(out + [P[-1]])


WAYS = [curve(p) for p in ([(448, 640), (440, 572), (464, 512), (436, 452), (448, 396)], [(432, 440), (372, 420), (318, 372), (262, 330), (216, 266)], [(456, 446), (520, 466), (588, 470), (644, 446), (660, 428)], [(660, 308), (668, 282), (682, 256)])]


class Blushgrove(Place):
    def __init__(self):
        super().__init__("blush")
        X, Y = self.xx.astype(F), self.yy.astype(F); img = self.img; floor = self.area(self.at_("^*")); rock = ~floor; g = floor & (img[..., 1] > img[..., 2] * 1.25) & (img.mean(2) > 44); g = cv2.morphologyEx(g.astype(np.uint8), cv2.MORPH_CLOSE, np.ones((5, 5), np.uint8)) > 0; floor = g & floor; self.floor = floor
        cx, cy = np.meshgrid(np.arange(self.tw) * 16 + 8.0, np.arange(self.th) * 16 + 8.0); wob = lambda k, s=5.0: np.array([[h(x, y, k) for x in range(self.tw)] for y in range(self.th)]) * 2 * s / 100 - s / 100
        # the tiles that are water: a pond with a waist where the bridge goes over, and the spring
        a = np.arctan2((cy - 370) / 56, (cx - 664) / 128); r = np.hypot((cx - 664) / 128, (cy - 370) / 56); pond = r < 1.0 + 0.10 * np.sin(2 * a + 0.4) + 0.10 * np.cos(3 * a + 1.0) + wob(4); self.pond_ = V.whole(pond); s = np.hypot((cx - SPRING[0]) / 66, (cy - SPRING[1]) / 34) < 1; self.warm_ = V.whole(s)
        self.S, self.Q = V.tiled(self.pond_, X, Y, 3), V.tiled(self.warm_, X, Y, 5); self.pool, self.bath = self.S > 0, self.Q > 0; wet = self.pool | self.bath
        # the grass: the game's, a little warmer, light and dark in long soft patches
        soft = field(X, Y * 1.2, 90, 8) * 0.7 + field(X, Y * 1.2, 34, 9) * 0.3; img[floor] = (img * (np.array([0.95, 0.93, 0.98]) * (0.90 + 0.14 * np.floor(V.smooth(0.3, 0.7, soft) * 4 + 0.5)[..., None] / 4)))[floor]
        # where the trees stand
        rng = np.random.default_rng(12); way = np.concatenate(WAYS); trees = []; edge = cv2.distanceTransform(floor.astype(np.uint8), cv2.DIST_L2, 5)
        fixed = [(276, 474, 0), (356, 484, 1), (386, 548, 2), (524, 548, 3), (560, 178, 1), (330, 150, 2), (102, 300, 0), (180, 440, 1), (802, 300, 2), (792, 420, 1), (610, 520, 0), (148, 376, 1), (228, 376, 0), (770, 214, 3), (610, 146, 0), (690, 128, 1), (766, 150, 2), (130, 214, 2), (166, 146, 1), (250, 118, 3), (420, 116, 0), (504, 124, 2)]
        for x, y, k in fixed:
            if floor[min(self.H - 1, y), x] or edge[max(0, y - 1), x] > 0: trees.append((x, y, k))
        for k in range(4000):
            x, y = 40 + rng.random() * (self.W - 80), 70 + rng.random() * (self.H - 100)
            if not (8 < edge[int(y), int(x)] < 52) or any(abs(x - p) < 50 and abs(y - q) < 32 for p, q, _ in trees) or np.hypot(way[:, 0] - x, way[:, 1] - y).min() < 30 or np.hypot((x - HOUSE[0]) / 96, (y - HOUSE[1] + 26) / 84) < 1 or np.hypot((x - SPRING[0]) / 100, (y - SPRING[1] - 14) / 56) < 1 or self.S[int(y), int(x)] > -26 or np.hypot((x - 660) / 74, (y - 470) / 44) < 1 or np.hypot((x - 188) / 84, (y - 376) / 50) < 1: continue
            trees.append((x, y, int(rng.random() * 4)))
        self.trees = trees; made = [B.cherry(*c) for c in B.CHOSEN]
        # the ways: flat slabs, one after another as one steps, in short grass
        near = np.full((self.H, self.W), 99.0, F)
        for w in WAYS:
            line = np.ones((self.H, self.W), np.uint8); cv2.polylines(line, [np.round(w).astype(np.int32)], False, 0, 1); near = np.minimum(near, cv2.distanceTransform(line, cv2.DIST_L2, 5))
        trod = floor & ~wet & (near < 15 + 7 * (field(X, Y, 12, 4) - 0.5)); img[trod] = img[trod] * np.array([0.90, 0.92, 0.90]); self.slabs(img, floor & ~wet)
        # the shade under every tree, then the petals that have come down: thick under the trees, thin between, drifted against what stands
        for k, (x, y, _) in enumerate(trees): V.shade(img, x + 9, y + 3, 40, k, tone=(0.66, 0.66, 0.74), flat=0.58)
        V.shade(img, TREE[0] + 26, TREE[1] + 16, 128, 5, tone=(0.70, 0.68, 0.76), flat=0.46); d = np.zeros((self.H, self.W), F)
        for (x, y, _) in trees: d = np.maximum(d, np.clip(1.25 - np.hypot((X - x - 5) / 50, (Y - y - 4) / 30), 0, 1))
        d = np.maximum(d, np.clip(1.32 - np.hypot((X - TREE[0] - 10) / 142, (Y - TREE[1] - 24) / 78), 0, 1)); self.petals(img, d, floor & ~wet, X, Y)
        # the house's shade, and what it stands on
        hx, hy = HOUSE; m = (X > hx - 50) & (Y < hy + 9 - 0.30 * np.clip(X - hx - 40, 0, 99)) & (Y > hy - 24) & (X < hx + 82 - 0.35 * np.abs(Y - hy + 6)) & floor; img[m] *= np.array([0.58, 0.58, 0.70]); m = (np.abs(X - hx) < 52) & (np.abs(Y - hy - 10) < 6 - 2 * (np.abs(X - hx) > 49)) & floor; img[m] *= np.array([0.70, 0.70, 0.78])
        # the shores
        self.shores(img, floor, X, Y)
        self.items = [i for i in self.items if floor[min(self.H - 1, i[4] - 3), i[3]] and self.S[min(self.H - 1, i[4] - 2), i[3]] < -12 and self.Q[min(self.H - 1, i[4] - 2), i[3]] < -16 and near[min(self.H - 1, i[4] - 3), i[3]] > 15 and np.hypot((i[3] - 448) / 70, (i[4] - 350) / 52) > 1 and np.hypot((i[3] - hx) / 66, (i[4] - hy) / 30) > 1 and all(np.hypot(i[3] - c, i[4] - e) > 26 for c, e in POSTS)]
        for k, (x, y, c) in enumerate(trees): self.put(made[c], x / 16, y / 16, shade=False)
        self.cover = np.zeros((self.H, self.W), F)                                                                # how far south stands the tree whose crown is seen at a place: what is behind it is hidden
        for (x, y, c) in sorted(trees, key=lambda q: q[1]): q = made[c]; a, b = np.nonzero(q.on); a, b = a - q.oy + int(round(y)), b - q.ox + int(round(x)); ok = (a >= 0) & (a < self.H) & (b >= 0) & (b < self.W); self.cover[a[ok], b[ok]] = y
        self.old = C.old_cherry(); self.olds = [C.by_night(self.old, k / 6.0) for k in range(7)]
        self.houses = [[C.tea_house(k / 4.0, j / 6.0) for j in range(7)] for k in range(5)]; self.stones = [[C.stone_lantern(j, k / 4.0) for k in range(5)] for j in range(3)]; self.papers = [[C.paper_lantern(j, k / 4.0) for k in range(5)] for j in range(3)]
        # the mat, the cushions
        mt = C.mat(7, 4); a, b = TABLE[1] - 45, TABLE[0] - 56; q = (slice(a, a + 64), slice(b, b + 112)); sh = np.zeros_like(floor); sh[a + 2:a + 66, b + 1:b + 114] = True; img[sh] *= 0.66; img[q][mt.on] = mt.rgb[mt.on]; self.mat = sh; bits = np.zeros_like(floor); bits[q] = True; V.strew(img, bits, PETAL_BITS, 26, 5, 6)
        sd = np.abs((X - TABLE[0] - 5) / 31) ** 4 + np.abs((Y - TABLE[1] + 11) / 18) ** 4 < 1; img[sd] *= np.array([0.66, 0.64, 0.70])
        self.put(C.table(), TABLE[0] / 16, TABLE[1] / 16, shade=False)
        for (x, y, k) in ((TABLE[0] - 42, TABLE[1] - 12, 0), (TABLE[0] + 44, TABLE[1] - 10, 2), (TABLE[0] + 2, TABLE[1] + 15, 1)): m = np.hypot((X - x - 1) / 7.5, (Y - y + 1) / 4) < 1; img[m] *= 0.70; self.put(C.cushion(k), x / 16, y / 16, line=y - 6, shade=False)
        # lanterns of stone at the bends, and what grows beside them and by the water
        self.posts = POSTS; self.low = []
        self.grown(img, floor, near, X, Y)
        for (x, y) in self.posts: V.shade(img, x + 6, y - 1, 11, x, tone=(0.62, 0.62, 0.72))
        # strings of paper lanterns, from the house to the old tree, over to its neighbour, and over the way in
        self.strings = [self.string((268, 176), (352, 214), 16, 262, 0), self.string((546, 204), (612, 118), 15, 262, 1), self.string((390, 494), (516, 494), 13, 551, 2)]
        self.hung = [(362, 262, 7, 1), (392, 264, 4, 0), (500, 262, 5, 2), (532, 256, 8, 1), (418, 254, 3, 2), (476, 256, 4, 0)]
        self.boats = [(590, 356, 0), (612, 398, 1), (714, 392, 2), (742, 356, 0), (700, 340, 1), (590, 384, 2), (SPRING[0] + 40, SPRING[1] + 12, 1), (SPRING[0] - 24, SPRING[1] - 17, 0)]
        # light: day in soft pools of gold; the lanterns' own
        k = V.pools(X, Y, 41, 96, 0.0, 1.0)[..., None]; self.day = (k * np.array([1.06, 0.98, 0.84]) + (1 - k) * np.array([0.74, 0.70, 0.76])).astype(F); self.day[rock] *= 0.62; self.day = cv2.GaussianBlur(self.day, (0, 0), 3); self.rays[:] = 0; self.wake = []
        def lamp(x, y, reach, a, when, c=LAMP_LIGHT): self.light(x, y, reach, c, a, 0.05, see=False); self.wake.append(when)
        for j, (x, y) in enumerate(self.posts): lamp(x, y - 4, 4.6, 0.56, 0.10 + 0.045 * j)
        for j, st in enumerate(self.strings):
            for n in (1, len(st[1]) - 2): x, y, _ = st[1][n]; lamp(x, y + 42, 4.8, 0.44, 0.5 + 0.1 * j)
        for (x, y, n, _) in self.hung[::2] + self.hung[3:4]: lamp(x, y + 48, 4.8, 0.34, 0.72)
        lamp(TABLE[0], TABLE[1] - 14, 7.0, 0.36, 0.78, (1.2, 0.76, 0.50)); lamp(hx - 27, hy + 14, 4.6, 0.36, 0.3); lamp(hx + 28, hy + 14, 4.6, 0.36, 0.3); lamp(hx, hy + 14, 5.0, 0.36, 0.3)
        lamp(SPRING[0], SPRING[1] - 6, 6.0, 0.42, 0.40)
        for (x, y, _) in self.boats: lamp(x, y, 3.0, 0.34, 0.6)
        self.bridge(X, Y)
        shown = [(i[2], i[3], i[4]) for i in self.items] + [(self.old, *TREE)] + [(s_, a, b) for (a, b, s_) in self.low]; near_ = lambda x, y, n: self.pool[max(0, min(self.H - 1, int(y))):min(self.H, int(y) + n), max(0, int(x) - 60):int(x) + 60].any()
        self.mirror = V.Mirror((self.H, self.W)).still([i for i in shown if near_(i[1], i[2], i[0].on.shape[0])])
        a = self.mirror.a; pinkish = (a[..., 0] > a[..., 1] * 1.25) & (a[..., 2] > a[..., 1]); a[pinkish, :3] = np.clip(a[pinkish, :3] * np.array([1.50, 1.12, 1.10]), 0, 330)
        for x in range(self.W):
            ys = np.nonzero(self.deck[:, x])[0]
            if len(ys): e = ys.max() + 1; self.mirror.a[e:e + 6, x, :3] = np.asarray(RED[1]); self.mirror.a[e:e + 6, x, 3] = 1
        self.air, self.long, self.tiny = V.Sea(20, None, 9, 18, 0.45), V.Sea(46, (1, 0.25), 10, 18, 0.4), V.Sea(12, None, 14, 12, 0.4); self.still(); rng = np.random.default_rng(5)
        touch = [(q, 536 + rng.random() * 250, 316 + rng.random() * 108, 0.45, 3) for q in np.arange(0, SPAN, 0.42)] + [(q + 0.5 + 0.09 * j, 602 + (j % 3), 329, 0.9 if j else 1.5, 4) for q in POURS for j in range(8)]
        for (T0, T1, gx, gy) in CALLS: touch += [(q, gx + 14 * np.cos(q * 5), gy + 9 * np.sin(q * 3.3), 0.9, 4) for q in np.arange(T0 + 2.0, T1, 0.31)]
        self.deep = V.Deep(self.pool, (530, 306, 262, 130)).run(SPAN, touch); self.calls = CALLS; self.waves = V.Together((self.air, 0.46), (self.long, 0.38), (self.deep, 0.9)); self.open_ = cv2.dilate(self.floor.astype(np.uint8) | self.pool | self.bath, np.ones((9, 9), np.uint8)) > 0; self.k0 = 0; self.walk = [(0, (448, 420))]; self.feet = []; self.shown = []

    # ---- the ground ----
    def slabs(self, img, free):
        """Slabs, each on its own place along a way, two steps wide where it winds; a pale top, a side that is seen on its near edge, moss and petals on some."""
        X, Y = self.xx.astype(F), self.yy.astype(F); n = 0; self.stone_ = np.zeros((self.H, self.W), bool)
        for w in WAYS:
            gone = 0.0; last = w[0]; side = 1
            for i in range(1, len(w)):
                gone += float(np.hypot(*(w[i] - w[i - 1])))
                if gone < 12.5: continue
                gone = 0; d = w[i] - w[max(0, i - 4)]; d = d / max(1e-6, np.hypot(*d)); side = -side; n += 1; x, y = w[i][0] - d[1] * 5.2 * side + 2 * (h(n, 1) - 0.5), w[i][1] + d[0] * 5.2 * side + 1.5 * (h(n, 2) - 0.5); rx, ry = 7.6 + 2.0 * h(n, 3), 5.4 + 1.2 * h(n, 4)
                x0, y0 = int(x) - 14, int(y) - 12
                if x0 < 0 or y0 < 0 or x0 + 29 > self.W or y0 + 26 > self.H: continue
                q = (slice(y0, y0 + 26), slice(x0, x0 + 29)); u, v = (X[q] - x) / rx, (Y[q] - y) / ry; an = np.arctan2(v, u); rr = np.abs(u) ** 2.8 + np.abs(v) ** 2.8 + 0.12 * np.sin(3 * an + n) + 0.14 * (field(X[q], Y[q], 5, n % 40) - 0.5); m = (rr < 1) & free[q]
                if m.sum() < 60: continue
                g = img[q]; sh = (shifted(m, 1, 2) | shifted(m, 0, 2) | shifted(m, 2, 2)) & ~m & free[q]; g[sh] *= np.array([0.62, 0.66, 0.68]); f = (shifted(m, 0, 1) | shifted(m, 0, 2)) & ~m & free[q]
                tone = 3.5 - 0.35 * (u + v) + 0.9 * (field(X[q], Y[q], 6, 50 + n % 30) - 0.5) + 0.8 * (m & ~shifted(m, 0, 1)) + 0.4 * (m & ~shifted(m, 1, 0)) - 0.7 * (m & ~shifted(m, -1, 0)) + 0.5 * (h(n, 6) - 0.5); g[f] = np.asarray(SLAB[1], F); g[m] = V.pick(SLAB, tone)[m]
                if h(n, 5) > 0.55: mo = m & (field(X[q], Y[q], 5, 90 + n % 30) - 0.18 * u + 0.12 * v > 0.66); g[mo] = V.pick(C.MOSS, tone - 1.3)[mo]
                self.stone_[q] |= m | f

    def petals(self, img, d, where, X, Y):
        """
        What has come down: `d` how thick it lies. Where it is thick it is a carpet, two calm tones with the grass showing through in places; toward its edge it falls apart in patches, and then in single petals. On a slab or in the shade it is as light as what it lies on.
        """
        n = 0.42 * field(X, Y * 1.3, 17, 61) + 0.34 * field(X, Y * 1.3, 6.5, 62) + 0.24 * specks(self.xx // 2, self.yy // 2, 60); k = d * 1.15 + (n - 0.5) * 1.15 - 0.30 * self.stone_; light = np.clip(img.mean(2) / 128.0, 0.70, 1.05)[..., None] * 0.50 + 0.50
        carpet = where & (k > 0.72); tone = 0.9 + 2.0 * (field(X, Y * 1.5, 8, 63) - 0.5) + 1.3 * (specks((self.xx + self.yy % 2) // 2, self.yy, 64) - 0.5) + 0.9 * np.clip(k - 0.72, 0, 1); img[carpet] = (PETAL[np.clip(np.round(tone), 0, 3).astype(int)] * light * np.array([1.0, 0.92, 0.95]))[carpet]
        e = carpet & ~shifted(carpet, 0, -1) & where; img[e] = (PETAL[0] * light * 0.90)[e]; e = where & ~carpet & shifted(carpet, 0, 1); img[e] *= np.array([0.80, 0.80, 0.84])
        thin = where & ~carpet; s = specks(self.xx // 2 + (self.yy % 2) * 37, self.yy, 65); one = thin & (s < 0.004 + 0.36 * np.clip(k - 0.34, 0, 1)); img[one] = (PETAL[1 + (specks(self.xx // 2, self.yy, 66) * 3).astype(int)] * light)[one]; self.thick = np.where(where, np.clip(k, 0, 1), 0)

    def shores(self, img, floor, X, Y):
        """Round the pond a lip of moss and a ring of rounded stones, here and there open, so that one gets to the water; round the spring stones all the way, bigger ones. Each stone has a top, a side, a shade."""
        S, Q = self.S, self.Q; lip = floor & (S <= 0) & (S > -5 - 2 * (field(X, Y, 8, 5) - 0.5)); img[lip] = V.pick(C.MOSS, 1.6 + 0.35 * (S + 5) * -0.4 + 1.6 * (field(X, Y, 5, 9) - 0.5))[lip]; img[lip & (S > -1.6)] *= 0.66
        lip = floor & (Q <= 0) & (Q > -9); img[lip] = V.pick(SLAB, 1.5 + 1.2 * (field(X, Y, 5, 19) - 0.5))[lip]; put = []
        bed = V.sand(X, Y, 34) * np.array([0.80, 0.94, 0.92]); V.strew(bed, S > 5, V.STONE, 60, 23, 10); self.bed = bed; img[self.pool] = bed[self.pool]; self.rim = []
        for Sx, step, ring, size, seed, gap in ((S, 11.0, -3.5, 5.6, 3, 0.30), (Q, 12.5, -6.0, 7.6, 5, 0.0), (Q, 14.0, -14.5, 5.0, 9, 0.5)):
            ys, xs = np.nonzero(floor & (np.abs(Sx - ring) < 0.7)); order = np.argsort([h(int(x), int(y), seed) for x, y in zip(xs, ys)])
            for i in order:
                x, y = float(xs[i]), float(ys[i])
                if any(np.hypot(x - a, (y - b) * 1.25) < step for a, b, _ in put) or float(field(np.float32(x), np.float32(y), 40, 70 + seed)) < gap or 636 < x < 684 and seed == 3: continue
                put.append((x, y, size * (0.82 + 0.36 * h(int(x), int(y), seed + 1))))
        for (x, y, r) in sorted(put, key=lambda p: p[1]): self.rim.append((x, y, r))
        for n, (x, y, r) in enumerate(self.rim): self.pebble(img, x, y, r, n)

    def pebble(self, img, x, y, r, n):
        x0, y0 = int(x) - 13, int(y) - 13; q = (slice(max(0, y0), y0 + 28), slice(max(0, x0), x0 + 30)); X, Y = self.xx[q].astype(F), self.yy[q].astype(F); u, v = (X - x) / r, (Y - y) / (r * 0.74); rr = np.abs(u) ** 2.3 + np.abs(v) ** 2.3 + 0.10 * np.sin(2 * np.arctan2(v, u) + n); m = rr < 1; f = np.zeros_like(m); g = img[q]
        for k in range(1, 4): f |= shifted(m, 0, k)
        f &= ~m; sh = (shifted(m | f, 2, 1) | shifted(m | f, 3, 1)) & ~m & ~f; g[sh] *= np.array([0.66, 0.68, 0.72]); t = 3.7 - 0.9 * (0.6 * u + v) + 0.7 * (field(X, Y, 5, n % 50) - 0.5) + 0.6 * (m & ~shifted(m, 0, 1)); g[m] = V.pick(SLAB, t)[m]; g[f] = V.pick(SLAB, 1.4 - 0.7 * u)[f]
        if h(n, 7) > 0.5: mo = m & (field(X, Y, 5, 60 + n % 40) + 0.12 * u > 0.60); g[mo] = V.pick(C.MOSS, t - 1.4)[mo]
        if h(n, 8) > 0.6: a, b = int(y - y0 - 2 - max(0, -y0)), int(x - x0 - 1); g[a, b:b + 2] = PETAL[2]; g[a + 1, b + 1] = PETAL[1]

    def bridge(self, X, Y):
        """A flat bridge of boards with red beams down both sides, over the pond's waist: three tiles wide. Its near end shows how thick it is; four posts with a cap stand at its ends."""
        x0, x1, y0, y1 = 637, 683, 312, 428; top = (X >= x0) & (X < x1) & (Y >= y0) & (Y < y1); row = ((Y - y0) // 6).astype(int); t = 3.5 + 1.3 * (np.array([h(k, 5, 6) for k in range(200)])[np.clip(row, 0, 199)] - 0.5) - 1.8 * ((Y - y0) % 6 > 4.5) + 0.7 * ((Y - y0) % 6 < 1) + 0.8 * (specks(self.xx // 6 + row * 7, row, 5) - 0.5); w = V.pick(C.WOOD, t)
        for (a, s) in ((x0, 1), (x1 - 5, -1)): m = top & (X >= a) & (X < a + 5); w[m] = V.pick(RED, 3.4 - 0.7 * (X - a - 2) + 0.6 * (field(X, Y, 9, 4) - 0.5) - 1.0 * ((Y - y0) % 29 < 1))[m]
        in_ = top & ((X == x0 + 5) | (X == x0 + 6)); w[in_] *= 0.72; face = (X >= x0) & (X < x1) & (Y >= y1) & (Y < y1 + 5); w[face] = V.pick(C.WOOD, 1.7 - 0.8 * (Y > y1 + 2))[face]; self.top, self.deck, self.wood = top, top | face, w; fl = np.zeros_like(top); fl[y0:y1, x0 + 6:x1 - 6] = True; d = w.copy(); s_ = specks(self.xx // 2, self.yy, 81); m = fl & (s_ < 0.045); d[m] = PETAL[1 + (s_[m] * 60).astype(int) % 3]; self.wood = d
        self.under = (shifted(self.deck, 5, 5) | shifted(self.deck, 3, 3)) & ~self.deck; post = C.toned([".3552.", "355552", "244431", "144421", "033310", "a4332a".replace("a", "1"), ".4332.", ".4332.", ".4331.", ".4331.", ".4331.", ".3221.", ".2110."], RED, None, 3, 13)
        for i, c in enumerate(("#6a4430", "#c8963c", "#f0c860")): pass
        for (x, y) in ((x0 + 2, y0 + 3), (x1 - 3, y0 + 3), (x0 + 2, y1 + 4), (x1 - 3, y1 + 4)): self.put(post, x / 16, y / 16, line=y + 1, shade=False)

    def grown(self, img, floor, near, X, Y):
        """What grows, in groups of three to five: bushes in rose and may, ferns, tall grass; reeds at the water. Empty ground between."""
        G = [(330, 452, (("Bush", 6), ("Fern", 0), ("Bush", 8)), 4), (512, 420, (("Bush", 9), ("TallGrass", 1), ("Fern", 2)), 3), (290, 300, (("Bush", 8), ("Bush", 6), ("TallGrass", 0)), 4), (134, 262, (("Bush", 6), ("Fern", 1), ("Broadleaf", 0)), 4), (560, 520, (("Bush", 7), ("Fern", 0), ("TallGrass", 2)), 4), (600, 252, (("Bush", 9), ("Fern", 4), ("Bush", 6)), 4), (788, 256, (("Fern", 1), ("Bush", 8), ("TallGrass", 0)), 4), (546, 316, (("Reeds", 0), ("TallGrass", 0), ("Reeds", 2)), 4),
             (796, 370, (("Reeds", 1), ("Reeds", 0), ("Fern", 0)), 4), (742, 438, (("Reeds", 0), ("TallGrass", 2), ("Bush", 6)), 4), (412, 600, (("Fern", 0), ("Bush", 8), ("TallGrass", 1)), 3), (496, 598, (("Bush", 6), ("Fern", 2)), 3), (156, 330, (("Bush", 9), ("Fern", 0), ("Bush", 7)), 4), (372, 180, (("Fern", 0), ("Bush", 6)), 3), (230, 408, (("TallGrass", 0), ("Fern", 1), ("Bush", 8)), 4), (470, 180, (("Bush", 9), ("Fern", 2)), 3), (586, 444, (("Reeds", 2), ("TallGrass", 1)), 3)]
        for k, (x, y, names, n) in enumerate(G):
            out = []
            for j in range(40):
                if len(out) >= n: break
                a, r = 6.28 * h(j, 1, k + 7), 24 * (0.2 + 0.8 * h(j, 2, k + 7) ** 0.7) * (len(out) > 0); p, q = x + np.cos(a) * r, y + np.sin(a) * r * 0.62; i, l = int(p), int(q)
                if not (8 < i < self.W - 8 and 20 < l < self.H - 4) or not floor[l - 3, i] or self.S[l, i] > -7 or self.Q[l, i] > -20 or near[l, i] < 17 or any(abs(p - c) < 14 and abs(q - e) < 7 for c, e in out) or any(np.hypot(p - c, q - e) < 13 for c, e, _ in self.trees) or any(np.hypot(p - c, (q - e) * 1.4) < 15 for c, e in self.posts): continue
                out.append((p, q)); kind, v = names[len(out) % len(names)]; s = N.of(kind, v); self.low.append((p, q, s)); V.under(img, s, p, q, (0.64, 0.70, 0.72))

    # ---- what hangs ----
    def string(self, a, b, sag, line, seed):
        """A cord from `a` to `b` that sags, and where its lanterns hang: (x, y, which)."""
        n = int(np.hypot(b[0] - a[0], b[1] - a[1])); u = np.arange(n + 1) / n; x = a[0] + (b[0] - a[0]) * u; y = a[1] + (b[1] - a[1]) * u + sag * 4 * u * (1 - u); x0, y0 = int(min(x)) - 1, int(min(y)) - 1; s = Sheet(int(max(x)) - x0 + 2, int(max(y)) - y0 + 2, -x0, -y0)
        for i, (p, q) in enumerate(zip(x, y)): s.on[int(round(q)) - y0, int(round(p)) - x0] = True; s.rgb[int(round(q)) - y0, int(round(p)) - x0] = np.array(C.WOOD[1 + (i % 3 == 0)])
        many = max(3, int(n / 21)); hang = [(int(round(np.interp(k, u, x))), int(round(np.interp(k, u, y))) + 1, (j + seed) % 3) for j, k in enumerate((np.arange(many) + 0.6) / (many + 0.2))]; return s, hang, line

    # ---- a frame ----
    def dark_(self, dusk, when): return float(np.clip((dusk - when * 0.86) / 0.10, 0, 1))

    def swim(self, t, k):
        """Where a koi is: slow loops on one side of the bridge or under it, never the same; one that is near somebody at the water comes to them."""
        a = t * (0.20 + 0.03 * (k % 3)) + k * 1.9; x, y = 660 + (86 - 9 * (k % 4)) * np.sin(a + 0.5 * np.sin(a * 0.7)), 372 + 27 * np.sin(a * 1.9 + k)
        for (T0, T1, gx, gy) in self.calls:
            f = float(ease((t - T0 - 0.25 * (k % 4)) / 2.2) * (1 - ease((t - T1) / 2.0))); an = k * 0.82 + 0.35 * np.sin(t * 0.8 + k); rr = 15 + 5 * (k % 3); x, y = x + (gx + rr * np.cos(an) - x) * f, y + (gy + rr * 0.62 * np.sin(an) - y) * f
        return x, y

    def paint(self, v):
        t = v.t; X, Y = v.xx, v.yy; S = self.S[v.q]; pool = self.pool[v.q]; dusk = self.dusk; bed = v.img.copy(); fish = []
        # koi over the bottom
        for k in range(9):
            x, y = self.swim(t, k); x1, y1 = self.swim(t + 0.12, k); x2, y2 = self.swim(t - 0.12, k); an = float(np.arctan2(y1 - y2, x1 - x2)); go = np.hypot(x1 - x2, y1 - y2) / 0.24; s = C.koi(("red", "white", "gold", "red", "ink", "white", "gold", "red", "white")[k], t * (3.0 + 0.12 * go) + k, an, (16, 18, 14, 12, 16, 13, 17, 18, 11)[k])
            fish.append((s, x, y))
            for d, sh in ((6, True),):
                a, b = np.nonzero(s.on); a, b = a - s.oy + int(round(y)) + d - v.y0, b - s.ox + int(round(x)) + (2 if sh else 0) - v.x0; ok = (a >= 0) & (a < v.H) & (b >= 0) & (b < v.W); a, b, c = a[ok], b[ok], s.rgb[s.on][ok]; ok = pool[a, b]; bed[a[ok], b[ok]] = bed[a[ok], b[ok]] * 0.62 if sh else c[ok] * 1.10
        wander = 5 * (field(X * 1.0, Y * 1.0, 22, 31) - 0.5); depth = np.clip((S - 1 + wander) / 34, 0, 1) ** 0.8; sky = np.array([214, 206, 214]) * (1 - dusk) + np.array([226, 160, 190]) * dusk; tints = [tuple(np.clip(np.asarray(c) * (1 - dusk) + np.asarray(b) * dusk, 0, 255)) for c, b in zip(POOL, DUSKY)]
        gx, gy = V.water(v, pool, bed, depth, self.waves, t, tints, ((196, 218, 212), (255, 246, 244)), v.x0, v.y0, 1.22, 1.5, show=0.56, mirror=self.mirror.with_(v.q, v.x0, v.y0, self.shown), clear=0.50, sky=tuple(sky))
        v.img[pool] = np.clip(v.img[pool] * (1 + np.array([0.06, 0.13, 0.15]) * (1 - dusk)), 0, 255); g = v.img.copy(); wash = np.asarray(POOL[2], F) * (1 - 0.35 * dusk) + np.array([20, 0, 30]) * dusk
        for (s, x, y) in fish:
            a, b = np.nonzero(s.on); c = s.rgb[s.on]; a, b = a - s.oy + int(round(y)) - v.y0, b - s.ox + int(round(x)) - v.x0; ok = (a >= 0) & (a < v.H) & (b >= 0) & (b < v.W); a, b, c = a[ok], b[ok], c[ok]; b = np.clip(b + np.round(0.8 * gx[a, b]).astype(int), 0, v.W - 1); ok = pool[a, b]; v.img[a[ok], b[ok]] = c[ok] * 0.86 + wash * 0.14
        top_ = pool & (np.abs(g - np.array([255, 246, 244])).sum(2) < 4); v.img[top_] = g[top_]
        e = pool & (S < 1.6 + 1.0 * np.sin(t * 0.9 + X / 26.0)); v.img[e] = v.img[e] * 0.55 + np.array([222, 236, 224]) * 0.45
        # petals and lily pads that lie on it and go with it
        for k in range(110):
            a, b = h(k, 1, 77), h(k, 2, 77); x = 536 + ((a * 256 + t * (1.2 + 1.2 * h(k, 3, 77))) % 256); y = 312 + b * 118 + 2.0 * np.sin(t * 0.4 + k); i, j = int(round(x)) - v.x0, int(round(y)) - v.y0
            if 1 < i < v.W - 3 and 1 < j < v.H - 2 and pool[j, i] and pool[j, i + 1]: c = PETAL[1 + k % 4]; v.img[j, i] = c; v.img[j, i + 1] = c * (0.94 if k % 2 else 1); v.img[j + 1, i + (k % 2)] = c * 0.90
        for k, (x, y, r) in enumerate(((562, 350, 6), (572, 357, 5), (556, 360, 4.4), (758, 384, 6), (748, 391, 4.6), (770, 374, 5), (604, 330, 5), (722, 412, 5.4))):
            x, y = x + 0.8 * np.sin(t * 0.5 + k), y + 0.5 * np.sin(t * 0.7 + k); u, w = (X - x) / r, (Y - y) / (r * 0.72); d = np.hypot(u, w); an = np.arctan2(w, u); m = pool & (d < 1) & ~((np.abs(np.angle(np.exp(1j * (an - 0.7 - k)))) < 0.32) & (d > 0.15)); sh = shifted(m, 1, 2) & pool & ~m; v.img[sh] *= 0.66; v.img[m] = V.pick(ramp("#2f6b46", "#46884e", "#66a656", "#8cc264", "#b2da7c"), 2.6 - 0.9 * (0.5 * u + w) - 1.0 * (d > 0.86) + 0.5 * (np.abs(np.sin(an * 4)) < 0.16))[m]
            if k in (0, 3, 6): fl = np.hypot(X - x - 1, (Y - y + 2) * 1.2); v.img[fl < 3.2] = np.array([252, 206, 218]); v.img[(fl < 3.2) & (Y > y - 1)] = np.array([236, 150, 178]); v.img[fl < 1.2] = np.array([255, 236, 170])
        # the bridge, its shade
        u = self.under[v.q] & pool; v.img[u] *= np.array([0.58, 0.60, 0.70]); d = self.deck[v.q]; v.img[d] = self.wood[v.q][d]; v.glow[d] = 0
        self.spring(v)
        # lights in the water: those of the bridge's lanterns and boats, broken by it
        for (x, y, k) in self.boats:
            lit = self.dark_(dusk, 0.6)
            if lit <= 0: continue
            x, y = self.boat(t, x, y, k); m = (pool | self.bath[v.q]) & ~d & (Y > y) & (Y < y + 17) & (np.abs(X - x - np.round(1.8 * gx)) < 3.2 * (1 - (Y - y) / 26)) & (np.sin(Y * 1.3 - t * 1.8 + gy * 2) + 1.0 * (1 - (Y - y) / 17) > 0.2); f = 0.66 * lit * (1 - (Y - y) / 24); v.img[m] = v.img[m] * (1 - f[m][:, None]) + np.array([255, 190, 110]) * f[m][:, None]; v.glow[m] = 0.8 * lit
        for (a, b, r) in self.feet: m = ((X - a) / r) ** 2 + ((Y - b) / (r * 0.42)) ** 2 < 1; v.img[m] *= np.array([0.62, 0.58, 0.66])
        self.loose(v)

    def spring(self, v):
        """The spring: milky water that moves slowly, light in its middle where it comes up, rings round whoever is in it."""
        t = v.t; X, Y = v.xx, v.yy; Q = self.Q[v.q]; m = self.bath[v.q]
        if not m.any(): return
        depth = np.clip((Q - 1) / 22, 0, 1); V.water(v, m, np.broadcast_to(np.asarray(SLAB[3], F), v.img.shape).copy(), depth, V.Together((self.tiny, 0.45), (self.air, 0.35)), t, MILK, ((226, 246, 240), (255, 255, 252)), v.x0, v.y0, 1.30, 1.2, show=0.12, sky=(238, 238, 236)); e = m & (Q < 1.4); v.img[e] = np.array([236, 248, 240]); e = m & (Q < 5) & (Q > 1.4); v.img[e] *= np.array([0.94, 0.97, 0.98])
        for (x, y, r, p) in self.rings:
            for k in range(2): q = ((t * 0.33 + p + k * 0.5) % 1); d = np.hypot((X - x) / (r + 9 * q), (Y - y) / ((r + 9 * q) * 0.5)); n = m & (np.abs(d - 1) < 0.055) & (field(X * 1.0, Y * 1.0, 5, 8) > 0.35 + 0.3 * q); v.img[n] = v.img[n] * (0.3 + 0.7 * q) + np.array([252, 255, 250]) * 0.7 * (1 - q)
            n = m & (np.hypot((X - x - 1) / r, (Y - y - 1) / (r * 0.42)) < 1); v.img[n] *= np.array([0.74, 0.86, 0.88])
    rings = ()

    def boat(self, t, x, y, k):
        if y < 300: return x + 2 * np.sin(t * 0.2 + k), y + 1.2 * np.sin(t * 0.3 + k)
        return x + 7 * np.sin(t * 0.16 + k * 2 + x), y + 3 * np.sin(t * 0.21 + k + y)

    def loose(self, v):
        """The petals that lie loose: as somebody goes through them they lift, turn, drift off to the side and come down again. Where each is follows from when it was passed."""
        t = v.t
        if not hasattr(self, "bits") or self.bits[0] is not self.walk:
            P = []; rng = np.random.default_rng(3); T = np.arange(0, self.walk[-1][0] + 0.01, 0.05); W = np.array([along(q, *self.walk) for q in T]); moving = np.r_[np.hypot(*(W[1:] - W[:-1]).T) > 0.15, False]
            for k in range(9000):
                j = int(rng.random() * len(T))
                if not moving[j]: continue
                x, y = W[j][0] + rng.normal() * 13, W[j][1] + rng.normal() * 9
                if not (4 < x < self.W - 5 and 4 < y < self.H - 5) or self.S[int(y), int(x)] > 0 and not self.top[int(y), int(x)] or not self.floor[int(y), int(x)] and True or rng.random() > 0.30 + self.thick[int(y), int(x)]: continue
                d = np.hypot(W[:, 0] - x, (W[:, 1] - y) * 1.3) + 90 * ~moving; i = int(d.argmin())
                if d[i] > 15: continue
                w = W[min(len(W) - 1, i + 3)] - W[i]; w = w / max(1e-6, np.hypot(*w)); s = np.sign((x - W[i][0]) * -w[1] + (y - W[i][1]) * w[0]) or 1; P.append((x, y, T[i] + 0.02 + 0.1 * rng.random(), -w[1] * s * (7 + 9 * rng.random()) + w[0] * (5 + 9 * rng.random()), (w[0] * s * (4 + 6 * rng.random()) + w[1] * (4 + 7 * rng.random())), 7 + 15 * rng.random() ** 1.5, 0.9 + 0.9 * rng.random(), rng.random() * 6.28))
                if len(P) > 620: break
            self.bits = (self.walk, P)
        self.flying = []
        for n, (x, y, T, dx, dy, up, long, p) in enumerate(self.bits[1]):
            u = np.clip((t - T) / long, 0, 1); e = 1 - (1 - u) ** 2; a, b = x + dx * e + 3 * np.sin(p + u * 9) * u * (1 - u) * 4, y + dy * e; z = up * 4 * u * (1 - u) * (1.3 - 0.6 * u); i, j = int(round(a)) - v.x0, int(round(b)) - v.y0
            if not (1 < i < v.W - 3 and 1 < j < v.H - 3): continue
            c = PETAL[1 + n % 3]
            if self.cover[j + v.y0, i + v.x0] > b + 2 or self.cover[max(0, j + v.y0 - int(z)), i + v.x0] > b + 2: continue
            if z < 0.8: v.img[j, i] = c * 0.98; v.img[j, i + 1] = c * 0.93
            else: v.img[j, i:i + 2] *= 0.80; self.flying.append((a, b - z, c, int(p + t * 11) % 4))

    def frame(self, t, view, who, dusk, w=480, high=270, sits=None, soaks=None, extra=None):
        """`view` the corner of the window, `who` (x, y, picture) of who walks, `dusk` 0 for the gold of the afternoon to 1 for the blue of the evening."""
        self.dusk = dusk; x0, y0 = view; things = []; x, y, f = who; self.feet, self.shown = [], []; lv = lambda when: int(round(4 * self.dark_(dusk, when)))
        if f is not None: self.feet = [(x, y - 1, 6.5)]; self.shown = [(f, x, y, 10 if self.top[int(y) - 2, int(x)] else 0)]; things.append((y + 1, f, x, y, None, False))
        if sits: things.append((TABLE[1] - 25, sits, TABLE[0], TABLE[1] - 26, None, False))
        nt = int(round(6 * np.clip(dusk, 0, 1))); things.append((TREE[1], self.olds[nt], *TREE, None, False)); s, g = self.houses[max(1, lv(0.3))][nt]; things.append((HOUSE[1], s, *HOUSE, g, False, 1.0, 0.80 + 0.20 * self.dark_(dusk, 0.3)))
        for j, (a, b) in enumerate(self.posts): s, g = self.stones[j % 3][lv(0.10 + 0.045 * j)]; things.append((b, s, a, b, g, False, 1.0, 1.0))
        for n, (s, hang, line) in enumerate(self.strings):
            things.append((line, s, 0, 0, None, False))
            for k, (a, b, c) in enumerate(hang): s, g = self.papers[c][max(1, lv(0.46 + 0.10 * n + 0.02 * k))]; things.append((line + 0.2, s, a + 0.9 * np.sin(t * 1.1 + k * 0.7 + n), b, g, False, 1.0, 0.55 + 0.45 * self.dark_(dusk, 0.46 + 0.10 * n + 0.02 * k)))
        for k, (a, b, long, c) in enumerate(self.hung):
            q = Sheet(1, long, 0, 0); q.on[:] = True; q.rgb[:] = np.array(C.WOOD[1]); dx = 1.0 * np.sin(t * 0.9 + k * 1.3); things.append((TREE[1] + 1, q, a, b, None, False)); s, g = self.papers[c][max(1, lv(0.70 + 0.02 * k))]; things.append((TREE[1] + 1.1, s, a + dx, b + long, g, False, 1.0, 0.55 + 0.45 * self.dark_(dusk, 0.70 + 0.02 * k)))
        for k, (a, b, c) in enumerate(self.boats):
            lit = self.dark_(dusk, 0.6)
            if lit > 0: a, b = self.boat(t, a, b, k); s, g = FLOAT; things.append((b + 1, s, a, b, g, False, lit, 1.1))
        for k, (a, b, s) in enumerate(self.low):
            push = 4.0 * np.clip(1.3 - np.hypot(a - x, (b - y) * 1.2) / 20, 0, 1) * (1 if a > x else -1) if f is not None else 0; things.append((b, leaning(s, push + 0.8 * np.sin(t * 1.0 + a * 0.04)), a, b, None, False))
        things.append((378, C.hammock(66, 1.3 * np.sin(t * 1.2)), 188, 378, None, False)); sw = 2.2 * np.sin(t * 1.5); things.append((TREE[1] + 2, C.swing(sw), 352, 306, None, False))
        ago = min((t - q for q in POURS if t >= q), default=9.0); tip = float(ease(ago / 0.35)) if ago < 0.95 else float(1 - ease((ago - 0.95) / 0.16)); tip += 0.10 * np.exp(-6 * max(0, ago - 1.11)) * np.sin((ago - 1.11) * 38) if ago > 1.11 else 0; b_ = C.spout(np.clip(tip, 0, 1)); things.append((321, b_, 588, 320, None, True)); self.pour = (588 + b_.mouth[0], 320 - b_.mouth[1], ago)
        self.bathers(t, things, soaks); self.beasts(t, things, dusk)
        if extra: extra(things)
        def air(v): self.air_(v, things)
        amb = np.array([0.30, 0.27, 0.28]) * (1 - dusk) + np.array([0.33, 0.33, 0.58]) * dusk; day = float(key(dusk, (0, 0.80), (1, 0.10))); levels = {k: self.dark_(dusk, w_) for k, w_ in enumerate(self.wake)}
        lamps = [(x, y - 6, 4.6, WARM, 0.16 + 0.16 * dusk)] if f is not None else []
        return self.picture(x0, y0, w, high, t, things, lamps, tuple(amb), day=day, levels=levels, paint=self.paint, air=air, bloom=0.30 + 0.14 * dusk)

    still_cat = True

    def beasts(self, t, things, dusk):
        """Those that live here and are not afraid: a cat on its cushion, rabbits in the grass, a fawn under the trees, birds on the bridge, butterflies while it is light."""
        if self.still_cat == 2: things.append((HOUSE[1] + 6, C.cat("sleep", int(t * 0.8) % 2), HOUSE[0] + 32, HOUSE[1] + 6, None, False))
        elif self.still_cat: things.append((TABLE[1] - 9, C.cat("sleep", int(t * 0.8) % 2), TABLE[0] - 42, TABLE[1] - 14, None, False))
        for k, (a, b, fl) in enumerate(((548, 276, 0), (534, 286, 0), (322, 420, 0), (268, 444, 1), (TABLE[0] + 44, TABLE[1] - 12, 1))): s = creature("rabbit", "Side", 0); hop = abs(np.sin(t * 5 + k)) * 3 if (t * 0.30 + k * 0.37) % 2 < 0.21 and k < 4 else 0; things.append((b + (5 if k == 4 else 0), C.flip(s) if fl else s, a, b - hop, None, k < 4))
        things.append((334, creature("fawn", "Side", 0), 298, 334, None, True))
        for k, (a, b) in enumerate(((640, 372), (640, 384))): things.append((b + 1, creature("bluebird", "Side", int(t * 1.3 + k * 0.6) % 2), a, b, None, False))
        for k in range(5):
            if dusk > 0.45: break
            a = t * (0.45 + 0.15 * h(k, 1)) + k * 2.2; x, y = ((330, 300), (540, 270), (600, 440), (240, 330), (700, 300))[k]; x, y = x + np.cos(a) * 30, y + np.sin(a * 1.7) * 18; things.append((y + 14, creature("butterfly", "Side", int(t * 9 + k) % 2), x, y, None, False))

    def bathers(self, t, things, soaks):
        bob = lambda k: int(round(0.8 * np.sin(t * 1.1 + k * 1.7))); R = []
        for k, (dx, dy, fruit, small, fl) in enumerate(((-30, 0, True, False, False), (22, -7, False, False, True), (4, 16, True, True, False))): s = C.capybara(fruit, small); s = C.flip(s) if fl else s; a, b = SPRING[0] + dx, SPRING[1] + dy; things.append((b, s, a, b + bob(k), None, False)); R.append((a + 1, b, 11 if not small else 7, k * 0.3))
        if soaks: a, b = SPRING[0] - 4, SPRING[1] - 12; things.append((b, soaks, a, b + bob(5), None, False)); R.append((a, b, 9, 0.7))
        self.rings = R; things.append((SPRING[1] + 46, C.bucket(), SPRING[0] + 48, SPRING[1] + 46, None, True)); things.append((SPRING[1] + 50, C.towel(), SPRING[0] + 60, SPRING[1] + 50, None, True))

    def air_(self, v, things):
        t, dusk = v.t, self.dusk; X, Y = v.xx, v.yy
        for k, (a, b, wd) in enumerate(((300, 330, 34), (424, 350, 44), (580, 300, 36), (712, 360, 42), (470, 540, 34), (214, 300, 30), (700, 236, 30))): shaft(v, a, b, wd, 250, (74, 58, 34), 0.62 * (1 - dusk), 0.40, k)
        # paper lanterns light the leaves they hang among
        for things_ in (self.hung,):
            for k, (a, b, long, c) in enumerate(things_):
                q = self.dark_(dusk, 0.70 + 0.02 * k)
                if q > 0: d = np.clip(1 - np.hypot((X - a) / 52, (Y - b - long + 10) / 46), 0, 1) ** 1.5 * q; v.out += v.out * (np.array([0.92, 0.60, 0.30]) * 0.62) * np.clip(1.25 - v.out.max(2, keepdims=True) / 210, 0, 1) * np.floor(d * 9 + 0.5)[..., None] / 9
        for n, (s, hang, line) in enumerate(self.strings):
            for k, (a, b, c) in enumerate(hang):
                q = self.dark_(dusk, 0.46 + 0.10 * n + 0.02 * k)
                if q > 0: d = np.clip(1 - np.hypot((X - a) / 26, (Y - b - 5) / 22), 0, 1) ** 1.6 * q; v.out += v.out * (np.array([0.95, 0.52, 0.22]) * 0.70) * np.clip(1.25 - v.out.max(2, keepdims=True) / 210, 0, 1) * np.floor(d * 8 + 0.5)[..., None] / 8
        # steam off the spring and the teapot, smoke from the house
        def puff(x, y, up, seed, n, wide, rise, a0, tone=(236, 232, 240)):
            for k in range(n):
                u = (t * rise + h(k, 1, seed)) % 1; a, b = x + (h(k, 2, seed) - 0.5) * wide + 5 * np.sin(u * 5 + k) * u, y - up * u; r = 2.5 + (4 + wide * 0.09) * u; d = np.hypot((X - a) / r, (Y - b) / (r * 0.8)) + 0.5 * (field(X + 40.0 * k, Y + 14 * t, 5, 3) - 0.5); m = d < 1; q = a0 * np.sin(np.pi * u) ** 0.8; v.out[m] = v.out[m] * (1 - q) + np.array(tone) * (0.94 - 0.24 * dusk) * q
        puff(SPRING[0], SPRING[1] + 8, 44, 5, 22, 104, 0.13, 0.15); puff(TABLE[0] + 20, TABLE[1] - 30, 16, 6, 4, 3, 0.26, 0.26); puff(HOUSE[0] + 24, HOUSE[1] - 84, 46, 7, 9, 5, 0.10, 0.26)
        for (a, b, c, k) in self.flying:
            i, j = int(round(a)) - v.x0, int(round(b)) - v.y0
            if 1 < i < v.W - 2 and 1 < j < v.H - 2: l = np.minimum(v.light[j, i], 1.0); v.out[j, i] = c * l; v.out[j + (k == 1), i + (k != 1)] = c * l * (0.86 if k == 2 else 0.95)
        a, b, ago = self.pour                                                                                     # the thread of water that fills it, and what it pours
        for (x, y0_, y1_, on_) in ((597, 295, 309 if ago > 1.1 or ago < 0.1 else 326, True), (int(a) + 1, int(b), 330, 0.22 < ago < 1.0), (int(a), int(b), 329, 0.28 < ago < 0.95), (int(a) + 2, int(b) + 1, 329, 0.30 < ago < 0.85)):
            for y in range(y0_, y1_):
                i, j = x - v.x0, y - v.y0
                if on_ and 0 <= i < v.W and 0 <= j < v.H and (y * 3 + int(t * 60)) % 5: v.out[j, i] = v.out[j, i] * 0.35 + np.array([206, 236, 240]) * 0.65 * np.clip(v.light[j, i], 0.6, 1)
        # petals coming down, slowly, turning; more under the trees
        for k in range(150):
            s = 0.7 + 0.6 * h(k, 4, 9); u = (t * 0.055 * s + h(k, 1, 9)) % 1; a = v.x0 - 40 + ((h(k, 2, 9) * 620 + 34 * u + 9 * t * 0.6) % (v.W + 80)) + 9 * np.sin(u * 21 * s + k); b = v.y0 - 20 + (h(k, 3, 9) * (v.H + 40) + 150 * u) % (v.H + 40); q = np.sin(np.pi * u); i, j = int(round(a)) - v.x0, int(round(b)) - v.y0
            if q < 0.25 or not (1 < i < v.W - 3 and 1 < j < v.H - 3) or not self.open_[j + v.y0, i + v.x0]: continue
            c = PETAL[1 + k % 4] * np.clip(v.light[j, i] * 1.05, 0.55, 1.1); w = int(u * 40 + k) % 4; v.out[j, i] = c; v.out[j + (w == 1), i + (w != 1)] = c * 0.93
            if w == 0: v.out[j + 1, i] = c * 0.86
        if dusk > 0.35: motes(v, 70, 6, (v.x0, v.y0, v.x0 + v.W, v.y0 + v.H), (250, 214, 110), 4, 10, 1.0 * ease((dusk - 0.35) / 0.5), big=0.35)
        else: motes(v, 40, 6, (v.x0, v.y0, v.x0 + v.W, v.y0 + v.H), (120, 96, 50), 4, 8, 1 - dusk * 2, big=0.0)


def floating():
    s = C.toned([".45554.", "4555543", "4555543", "4555543", "3444432", "wwwwwww", ".vvvvv."], C.PAPER, dict(w=C.WOOD[4], v=C.WOOD[2]), 3, 6); m = np.zeros_like(s.on); m[:5] = True; return s, C.only(s, m)


FLOAT = floating()
FRONT = figure(LOOKS[1], "front", None, None)


def at_rest(bath=False):
    """The explorer with eyes shut; in the bath with bare shoulders and a folded towel for a hat."""
    s = figure(LOOKS[1], "front", None, None); o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:], o.rgb[:] = s.on, s.rgb; skin, dark = np.array(hexc("#f6c391")), np.array(hexc("#2e1a2c")); q = o.on & (np.abs(o.rgb - dark).sum(2) < 3); q[:30] = False; q[31:] = False; o.rgb[q] = skin
    if bath:
        o.on[37:] = False; m = o.on.copy(); m[:33] = False; o.rgb[m] = skin; e = m & ~shifted(m, -1, 0); o.rgb[e] = hexc("#d99468"); o.on[34, [26, 37]] = False; o.rgb[36][o.on[36]] = hexc("#e4aa7c"); hair = [hexc("#c47a3a"), hexc("#874625")]
        for y in (26, 27, 28):
            for x in range(26, 38): o.rgb[y, x] = skin if y == 28 and 28 < x < 36 else hair[(x + y) % 3 > 0]
        t = C.towel(); a, b = 18, 27; w = t.on[:, :9]; o.rgb[a:a + 6, b:b + 9][w] = t.rgb[:, :9][w]; o.on[a:a + 6, b:b + 9] |= w; o.oy = 37
    return o


REST, BATH = at_rest(), at_rest(True)


# ------------------------------------------------------------------------------------------------------------ the film

UP = [(0, (448, 640))] + [(0.2 + k * 8 / 46.0, (float(x), float(y))) for k, (x, y) in enumerate(WAYS[0][::4]) if 424 < y < 640]
OVER = [(7.4, (650, 462)), (8.0, (660, 440)), (9.5, (660, 378)), (60, (660, 378))]
HOME = [(20.4 + k * 8 / 42.0, (float(x), float(y))) for k, (x, y) in enumerate(WAYS[1][::-1][::4])]; HOME += [(HOME[-1][0] + 1.0, (438, 404)), (60, (438, 404))]
SHOTS = ((0.0, 7.4), (7.4, 14.6), (14.6, 19.8), (19.8, 29.4), (29.4, 38.0), (38.0, 43.4))
SAID = ((0.6, 5.6, "Blushgrove", "Petals lift as you walk through them"), (8.0, 13.2, "The koi pond", "Stop at the water, and they come to you"), (15.0, 19.4, "The hot spring", "It was taken. They moved over"), (20.4, 26.4, "Dusk", "The lanterns come on, one after another"), (30.0, 35.4, "Tea under the old cherry", "Sit down and get warm. Somebody joins you"))


def shot(p, t):
    """The film: the way in, the koi, the spring, dusk, the table, and all of it once more."""
    n = next(k for k, (a, b) in enumerate(SHOTS) if t < b or k == len(SHOTS) - 1); a, b = SHOTS[n]; u = t - a; p.still_cat = (2, 2, 2, 2, 0, 1)[n]; big = False
    if n == 0: p.walk = UP; x, y, f = walker(t, UP); view = (int(np.clip(x - 240, 200, 216)), int(key(t, (0.4, 370.0), (6.6, 176.0)))); im = p.frame(t, view, (x, y, f), 0.0)
    if n == 1: p.walk = OVER; x, y, f = walker(t, OVER); f = flipped(figure(LOOKS[1], "side", None, None)) if t > 9.5 else f; big = t > 10.9; im = p.frame(t, (518, 306), (x, y, f), 0.05, 240, 135) if big else p.frame(t, (int(key(t, (7.4, 420.0), (12, 410.0))), int(key(t, (7.4, 262.0), (10.5, 240.0)))), (x, y, f), 0.05)
    if n == 2: big = True; im = p.frame(t, (SPRING[0] - 120, int(key(t, (a, 146.0), (b, 140.0)))), (448, 600, None), float(key(t, (a, 0.06), (b, 0.40))), 240, 135, soaks=BATH)
    if n == 3: p.walk = HOME; x, y, f = walker(t, HOME); f = figure(LOOKS[1], "back", None, None) if t > HOME[-1 - 1][0] else f; im = p.frame(t, (int(key(t, (20.4, 40.0), (27.6, 208.0))), int(key(t, (20.4, 136.0), (27.6, 182.0)))), (x, y, f), float(key(t, (a, 0.12), (28.6, 1.0))))
    if n == 4:
        big = True; way = [(29.9, (372, 392)), (32.2, (TABLE[0] - 42, TABLE[1] - 10)), (60, (TABLE[0] - 42, TABLE[1] - 10))]; c = along(t, *way); s = C.flip(C.cat("walk", int(t * 6))) if t < 32.2 else C.flip(C.cat("sit")) if t < 34.0 else C.cat("sleep", int(t * 0.9) % 2)
        def extra(things): things.append((c[1] + 2, s, c[0], c[1] - (4 if t > 32.2 else 0), None, t < 32.2))
        im = p.frame(t, (TABLE[0] - 126, int(key(t, (a, 270.0), (32.0, 290.0)))), (448, 600, None), 1.0, 240, 135, sits=REST if t > 33 or (t * 0.7) % 1 < 0.08 else FRONT, extra=extra)
    if n == 5: im = p.frame(t, (208, int(key(t, (a, 172.0), (b, 160.0)))), (448, 600, None), 1.0, sits=REST)
    k = min(1.0, u / 0.35, (b - t) / 0.30); im = im * max(0.0, float(k)); return np.repeat(np.repeat(im, 2, 0), 2, 1) if big else im


if __name__ == "__main__":
    out = sys.argv[1]; p = Blushgrove(); what = sys.argv[2] if len(sys.argv) > 2 else "whole"
    if what == "whole":
        for n, d in (("day", 0.0), ("dusk", 1.0)): save(p.frame(4.0, (0, 0), (448, 440, None), d, p.W, p.H, sits=FRONT), os.path.join(out, "blush-whole-%s.png" % n), 2)
    if what == "look":                                                                                           # any window: when x y dusk
        t, x, y, d = map(float, sys.argv[3:7]); save(p.frame(t, (int(x), int(y)), (456, 540, FRONT), d, sits=REST, soaks=BATH), out, 4)
    if what == "film": film(lambda t: shot(p, t), SHOTS[-1][1], os.path.join(out, "blushgrove.mp4"), said=SAID)
    if what == "shots":
        for t in map(float, sys.argv[3:]): save(shot(p, t), os.path.join(out, "blush-at-%03d.png" % (t * 10)), 2)
    if what == "parts":                                                                                          # the window of the game on each part of it, by day and by dusk
        for n, v in (("tree", (208, 176)), ("house", (40, 130)), ("pond", (416, 250)), ("spring", (416, 90)), ("way", (210, 370))):
            for m, d in (("day", 0.0), ("dusk", 1.0)): save(p.frame(4.0, v, (456, 540, FRONT), d, sits=FRONT), os.path.join(out, "blush-%s-%s.png" % (n, m)), 4)
