# The Blushgrove, the cosiest place there is, third round (the owner, 23 December 2026: "think more top-down and 3D look for everything! Also, think cozy, lively, warm interiors! Think nice tiles and blocks! ... Stress test everything! And drop the frog. More like old man NPC vibe"; before
# that: "More dispersed leaves on the ground also further away from trees. Being able to go into the house ... no roof ... the area to be like double the size and more content!! Also more mechanics!!"). A great clearing in the mossrock, all under cherries, eighty tiles by fifty-six. In its middle the
# oldest cherry of all and a warm table under it. In a bay to the west the old man's tea house (teahouse.py), open from above: kitchen, hearth, a room to sleep in, a garden of vegetables beside it and his rows of tea before it. To the north red gates to a fox's shrine; a brook from the rock down to a
# pond of koi with a red bridge; a hot spring that is taken already, by capybaras; bells that ring; a bench under a great parasol. By day the light is gold; then it is dusk, and whoever carries a flame lights the lanterns one by one, and when the last is lit the old tree wakes. Everything that stands is a
# solid looked down on (block.py), everything lies on flat ground, on whole tiles (V.tiled), and nothing here hurts anybody.
#
#   python3 -I tools/mockups/stage_maps.py blush && tools/check.sh --plain StageShots && python3 -W ignore tools/mockups/blushgrove.py out-folder [whole | parts names ... | film | shots when ...]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
from calm import creature, leaning  # noqa: E402
import blossoms as B  # noqa: E402
import cozy as C  # noqa: E402
import fox as FX  # noqa: E402
import garden as G  # noqa: E402
import greenery as N  # noqa: E402
import leafy  # noqa: E402
import lively as V  # noqa: E402
import look_fences2 as LF  # noqa: E402
import tearoom as R  # noqa: E402
import teahouse as T  # noqa: E402

F = np.float32
POOL = ramp("#b4e2c6", "#8ed0b8", "#6bbcac", "#52a5a0", "#418e94", "#377a87", "#30697a")
DUSKY = ramp("#f0b0c4", "#d592bc", "#a87cb8", "#7a6cb0", "#5c60a4", "#4a5696", "#404c86")
MILK = ramp("#c9ece2", "#aadfd6", "#8dcfca", "#79c1c0", "#6cb4b8")
SLAB = ramp("#5c5568", "#7d7486", "#9e94a1", "#bdb2b8", "#d8cfce", "#efe8e2")
BANK = ramp("#3a3f4e", "#4c5160", "#635f6c", "#7c7480", "#988d93", "#b3a8a8")
PETAL = np.asarray([hexc(c) for c in ("#e684a6", "#f3a0b9", "#fab6c8", "#ffcbd6", "#ffe0e4")], F)
SHAPES = (((0, 0, 1.0), (1, 0, 0.93)), ((0, 0, 1.0), (1, 0, 0.95), (1, 1, 0.87)), ((0, 0, 1.0), (1, 0, 0.95), (0, 1, 0.87)), ((0, 0, 1.0), (0, 1, 0.89)), ((0, 0, 1.0),))                                    # how a petal lies: which pixels, how light each
LAMP_LIGHT, PINK_LIGHT = (1.16, 0.62, 0.34), (1.10, 0.50, 0.72)
GRASS_SHADE, WATER_SHADE, FLOOR_SHADE = np.array([0.58, 0.62, 0.68]), np.array([0.66, 0.70, 0.78]), np.array([0.66, 0.58, 0.68])
TREE, TABLE, SPRING, SHRINE, BELLS, STALL = (640, 424), (640, 496), (1034, 250), (478, 156), (936, 716), (770, 744)
ALTAR = (SHRINE[0], SHRINE[1] + 20)
HOME = (6, 15)                                                                      # the tile of the tea house's upper left corner
HX, HY = HOME[0] * 16, HOME[1] * 16
DOOR = (HX + 176, HY + 192)
GATES = [(490, 418), (474, 361), (482, 304)]
BRIDGE = (937, 983, 436, 606)
TEA = [(206, y, 6) for y in (532, 566, 600, 634)] + [(338, y, 5) for y in (566, 600, 634)]                                                        # rows of tea: their middle, their foot, how long in tiles
RING = [(BELLS[0] + 58 * np.cos(a), BELLS[1] + 2 + 33 * np.sin(a)) for a in np.arange(5) * 1.2566 - 1.5708]
POSTS = [(694, 692), (590, 640), (694, 562), (562, 487), (718, 487), (468, 566), (318, 476), (228, 476), (868, 628), (1002, 432), (916, 432), (928, 318), (1112, 322), (870, 742), (1004, 742), (1076, 518), (420, 200), (538, 200), (530, 330)]
LOW = {9, 10, 11, 12, 15}                                                              # the ones that stand at water: broader, on legs
POLES = [(424, 474), (506, 508), (576, 814), (704, 814)]                                # tall poles with a cord between them, at the way in and on the way to the door
SPAN = 98.0                                                                             # how long the film is, at the most
POURS = tuple(np.arange(1.6, 98, 5.2))                                                  # when the bamboo tips
CALLS = ()                                                                              # when the koi come for somebody's crumbs, and where
SPOUT = (872, 446)
BOAT = (866, 580)
SOAK = (1008, 270)                                                                       # where somebody sits in the spring
PLOPS = ()                                                                              # crumbs that fall on the pond: (when, x, y)
KEEP = [(96, 226, 208, 346), (192, 226, 352, 440), (336, 256, 436, 392), (70, 350, 192, 446), (150, 500, 420, 640), (440, 92, 520, 170), (446, 200, 520, 416), (556, 430, 724, 526), (590, 370, 690, 440), (522, 390, 570, 446), (402, 690, 494, 730), (724, 640, 830, 756), (866, 664, 1006, 760), (920, 192, 1144, 304), (800, 440, 1120, 588), (790, 120, 838, 440), (572, 756, 712, 856)]      # what no crown may hide


def curve(points, step=2.0):
    """A line that goes softly through its points, a place every `step` pixels."""
    P = np.array([points[0]] + list(points) + [points[-1]], float); out = []
    for a, b, c, d in zip(P, P[1:], P[2:], P[3:]):
        n = max(2, int(np.hypot(*(c - b)) / step))
        for u in np.arange(n) / n: out.append(0.5 * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u ** 3))
    return np.array(out + [P[-1]])


WAYS = [curve(p) for p in ([(640, 890), (628, 806), (660, 730), (630, 654), (640, 580), (640, 530)], [(620, 604), (540, 566), (456, 520), (364, 484), (300, 462), (272, 446)], [(272, 446), (274, 510), (272, 580), (272, 650)], [(560, 560), (520, 484), (494, 450), (490, 400), (470, 340), (488, 276), (478, 180)],
                                 [(652, 596), (740, 610), (840, 640), (930, 644), (960, 622)], [(960, 426), (972, 376), (1004, 330), (1024, 306)], [(716, 420), (768, 372), (826, 340), (894, 336), (968, 366)], [(916, 648), (930, 690)], [(660, 742), (700, 752), (732, 760)])]
KEPT = {}


def kept(key_, make):
    """A picture made once and used again: what moves is made for a handful of moments."""
    if key_ not in KEPT: KEPT[key_] = make()
    return KEPT[key_]


def pole(high=46):
    """A tall pole of cedar with an arm, for a cord of lanterns."""
    v = R.Vox(18, 12, high + 6); v.add(v.cyl(0, -5, 3.4, 0, 2.4), G.GRANITE, soft=0.6, flat=True); v.add(v.cyl(0, -5, 1.7, 2, high), R.CEDAR, soft=0.7, flat=True, tone=0.2); v.add(v.ball(0, -5, high + 1.4, 2.4, 2.0, 1.8), R.BRASS, soft=0.7, tone=0.2); return v.sheet()


def fence(tiles, gaps=()):
    """The owner's braided fence, piece by piece as the game joins it: (sheet, X, Y, line)."""
    out = []
    class Into:
        @staticmethod
        def add(s, X, Y, line): out.append((s, X, Y, line))
    LF.lay(Into, LF.wattle, tiles); return out


def space_cast(s):
    """The shadow of a sheet that says what boxes it fills (kit.Sheet.fill)."""
    H, W = s.on.shape; m = np.zeros((H + 12, W + 16), bool)
    for (x0, x1, y0, y1, z0, z1) in s.space:
        for z in range(int(z0), int(z1) + 1): a, b = s.oy + y0 + int(round(0.32 * z)), s.ox + x0 + int(round(0.6 * z)); m[max(0, a):a + (y1 - y0), max(0, b):b + (x1 - x0)] = True
    return m


class Blushgrove(Place):
    def __init__(self):
        super().__init__("blush")
        X, Y = self.xx.astype(F), self.yy.astype(F); img = self.img; floor = self.area(self.at_("^*")); rock = ~floor; g = floor & (img[..., 1] > img[..., 2] * 1.25) & (img.mean(2) > 44); g = cv2.morphologyEx(g.astype(np.uint8), cv2.MORPH_CLOSE, np.ones((5, 5), np.uint8)) > 0; floor = g & floor; self.floor = floor; self.sh = np.zeros((self.H, self.W), bool)
        cx, cy = np.meshgrid(np.arange(self.tw) * 16 + 8.0, np.arange(self.th) * 16 + 8.0); wob = lambda k, s=5.0: np.array([[h(x, y, k) for x in range(self.tw)] for y in range(self.th)]) * 2 * s / 100 - s / 100
        # the tiles that are water: a brook out of the rock, a pond with a waist where the bridge goes over and an isle, and the spring
        a = np.arctan2((cy - 520) / 84, (cx - 964) / 178); r = np.hypot((cx - 964) / 178, (cy - 520) / 84); pond = r < 1.0 + 0.10 * np.sin(2 * a + 0.4) + 0.09 * np.cos(3 * a + 1.0) + wob(4); self.run = lambda y: 806 + 22 * np.sin(y / 62.0 + 0.4) + 34 * np.clip((y - 330) / 130, 0, 1)
        brook = (np.abs(cx - self.run(cy)) < 21 + 7 * (wob(6, 50))) & (cy < 480) & np.isin(np.array([list(r) for r in self.map]), list("^*")); isle = np.hypot((cx - 1074) / 30, (cy - 512) / 19) < 1; self.brook_ = V.whole(brook); self.pond_ = V.whole(pond | brook) & ~isle; s = (np.hypot((cx - SPRING[0]) / 100, (cy - SPRING[1]) / 45) < 1) | (np.hypot((cx - SPRING[0] - 62) / 44, (cy - SPRING[1] + 34) / 24) < 1); self.warm_ = V.whole(s)
        self.top_of = float(np.nonzero(self.brook_.any(1))[0].min() * 16); self.S, self.Q = V.tiled(self.pond_, X, Y, 3), V.tiled(self.warm_, X, Y, 5); self.pool, self.bath = self.S > 0, self.Q > 0; wet = self.pool | self.bath; self.fast = np.clip((452 - Y) / 60, 0, 1) * (X < 880)
        soft = field(X, Y * 1.2, 90, 8) * 0.7 + field(X, Y * 1.2, 34, 9) * 0.3; img[floor] = (img * (np.array([0.95, 0.93, 0.98]) * (0.90 + 0.14 * np.floor(V.smooth(0.3, 0.7, soft) * 4 + 0.5)[..., None] / 4)))[floor]
        # the house: its tiles, laid by the map of letters
        home = self.home = T.House(*HOME, T.PLAN); self.room = np.zeros((self.H, self.W), bool); built = np.zeros((self.H, self.W), bool)
        for (i, j) in home.walls | home.floors: x0, y0 = HX + i * 16, HY + j * 16; built[y0:y0 + 16, x0:x0 + 16] = True
        for (i, j) in home.walls: self.blocks[HOME[1] + j, HOME[0] + i] = True
        self.built = built; near_home = cv2.dilate(built.astype(np.uint8), np.ones((25, 25), np.uint8)) > 0
        self.trees = self.planted(floor); made = [B.cherry(*c) for c in B.CHOSEN]; trees = self.trees
        near = np.full((self.H, self.W), 99.0, F)
        for w in WAYS:
            line = np.ones((self.H, self.W), np.uint8); cv2.polylines(line, [np.round(w).astype(np.int32)], False, 0, 1); near = np.minimum(near, cv2.distanceTransform(line, cv2.DIST_L2, 5))
        self.near = near; trod = floor & ~wet & (near < 15 + 7 * (field(X, Y, 12, 4) - 0.5)); img[trod] = img[trod] * np.array([0.90, 0.92, 0.90]); free = floor & ~wet & ~built
        # the tea garden's earth, and the round of flat stones in the ring of bells
        for (x, y, n) in TEA: m = (np.abs(X - x) < n * 8 + 3) & (np.abs(Y - y + 7) < 13) & floor; e = m & (np.abs(X - x) + 4 * (field(X, Y, 7, 3) - 0.5) < n * 8 + 2) & (np.abs(Y - y + 7) + 4 * (field(X, Y, 6, 4) - 0.5) < 11); img[e] = V.soil(X, Y, 0.55 * np.ones_like(X), 9)[e]
        # shade under every tree, then the way's stones; the petals come last, below
        for k, (x, y, _) in enumerate(trees): V.shade(img, x + 9, y + 3, 40, k, tone=(0.66, 0.66, 0.74), flat=0.58)
        V.shade(img, TREE[0] + 26, TREE[1] + 16, 128, 5, tone=(0.70, 0.68, 0.76), flat=0.46); self.stone_ = np.zeros((self.H, self.W), bool); self.slabs(img, free); self.ring(img, X, Y)
        self.shores(img, floor, X, Y)
        xs = np.nonzero(self.brook_[int(self.top_of) // 16])[0] * 16; m = (X >= xs.min() - 4) & (X < xs.max() + 20) & (Y > self.top_of - 20) & (Y < self.top_of + 3); q = np.abs((X - (xs.min() + xs.max() + 16) / 2) / ((xs.max() - xs.min() + 24) / 2)) ** 2.6 + np.abs((Y - self.top_of - 2) / 21) ** 2.6; t = 3.4 - 2.4 * (q < 0.74) + 0.8 * (field(X, Y, 5, 7) - 0.5) - 0.5 * (np.mod(np.arctan2(Y - self.top_of - 2, X - xs.mean() - 8) * 4, 1) < 0.12); hole = m & (q < 1); img[hole] = V.pick(SLAB, t)[hole] * np.array([0.86, 0.90, 0.90]); inn = m & (q < 0.70); img[inn] = np.array([24, 30, 40]); self.mouth_ = inn
        # within: floors, rugs; what stands there; the walls, that shade it
        home.lay(img, self.room); T.laid(img, home); home.build(); self.sh |= home.shade((self.H, self.W)); self.indoors = built; bits = specks(self.xx // 2, self.yy, 81); m = self.area({(HOME[0] + i, HOME[1] + j) for (i, j) in home.floors if home.plan[j][i] in "Ds"}) & (bits < 0.05); img[m] = PETAL[1 + (bits[m] * 60).astype(int) % 3]
        busy = lambda x, y: near_home[min(self.H - 1, y), x] or near[min(self.H - 1, y - 3), x] < 16 or np.hypot((x - TREE[0]) / 78, (y - TREE[1] - 40) / 62) < 1 or any(np.hypot(x - c, y - e) < 26 for c, e in POSTS) or any(abs(x - a_) < b_ * 8 + 12 and -18 < y - c_ < 34 for a_, c_, b_ in TEA) or np.hypot((x - BELLS[0]) / 74, (y - BELLS[1]) / 48) < 1 or np.hypot((x - STALL[0]) / 60, (y - STALL[1] + 14) / 44) < 1 or abs(x - 478) < 40 and y < 390 or 60 < x < 200 and 340 < y < 460 or np.hypot((x - 270) / 60, (y - 480) / 34) < 1
        self.items = [i for i in self.items if floor[min(self.H - 1, i[4] - 3), i[3]] and self.S[min(self.H - 1, i[4] - 2), i[3]] < -12 and self.Q[min(self.H - 1, i[4] - 2), i[3]] < -20 and not busy(i[3], i[4])]
        for q in T.standing():
            if q[1:3] == (279, 126): self.bedlamp = q[0].glow; q[0].glow = None
            self.stand(q[0], HX + q[1], HY + q[2], HY + q[3] if len(q) > 3 else None, cushioned=q[1:3] in ((139, 140), (176, 155)))
        for k, (x, y, c) in enumerate(trees): self.put(made[c], x / 16, y / 16, shade=False)
        self.old = C.old_cherry(); self.olds = [C.by_night(self.old, k / 6.0) for k in range(7)]; q = self.old; self.bloom_ = only_(q, q.leafy & (q.rgb.sum(2) > 560))
        self.outdoors(img, floor, X, Y)
        self.low = []; self.grown(img, floor, near, X, Y); self.strings = [self.string((576, 767), (704, 767), 13, 838, 2), self.string((742, 350), (858, 226), 18, 330, 1), self.string((884, 206), (950, 190), 8, 256, 0), self.string((350, 408), (424, 428), 9, 478, 1), self.string((424, 428), (506, 462), 10, 512, 0)]
        self.hung = [(a, self.under_crown(a) + 1, b - self.under_crown(a) - 1, c) for a, b, c in ((554, 393, 1), (584, 396, 0), (692, 395, 2), (724, 391, 1), (610, 388, 2), (668, 389, 0))]
        self.eaves = [(DOOR[0] - 23, DOOR[1] - 18, 1), (DOOR[0] + 23, DOOR[1] - 18, 0)]
        self.boats = [(860, 508, 0), (900, 560, 1), (1010, 566, 1), (1050, 558, 0), (1020, 480, 1), (836, 538, 1), (1110, 500, 1), (SPRING[0] + 58, SPRING[1] + 14, 1), (SPRING[0] - 58, SPRING[1] - 14, 0)]
        # all that stands throws one shadow, and it is laid down once: on the grass, on the floors, and over the water as each frame is made
        wall = self.area({(HOME[0] + i, HOME[1] + j) for (i, j) in home.walls}); m = self.sh & ~wall; img[m & self.room] *= FLOOR_SHADE; img[m & ~self.room & ~wet] *= GRASS_SHADE; self.lies_ = free & (cv2.erode(floor.astype(np.uint8), np.ones((7, 7), np.uint8)) > 0) & ~self.rimmed & ~self.deck & (self.S < -4) & (self.Q < -14); self.petals(img, self.lies_, X, Y)
        self.built_ = self.room | home_shape(home, (self.H, self.W)); self.falls = self.shed(); self.fell = []
        for (_, _, s_, x, y, *_) in self.ours: self.over(s_, x, y)
        for s_, x, y in [(self.lantern(j, 0), *q) for j, q in enumerate(POSTS)] + [(G.bell(0), x - 4, y) for (x, y) in RING] + [(self.swing(0.0), TREE[0] - 96, TREE[1] + 14), (G.hammock(84), 448, 738), (G.spout(0), *SPOUT)]: self.over(s_, x, y)
        self.lit(X, Y, rock)
        shown = [(i[2], i[3], i[4]) for i in self.items] + [(s_, a, b) for (a, b, s_) in self.low]; near_ = lambda x, y, n: self.pool[max(0, min(self.H - 1, int(y))):min(self.H, int(y) + n), max(0, int(x) - 60):int(x) + 60].any(); self.mirror = V.Mirror((self.H, self.W)).still([i for i in shown if near_(i[1], i[2], i[0].on.shape[0])])
        a = self.mirror.a; pinkish = (a[..., 0] > a[..., 1] * 1.25) & (a[..., 2] > a[..., 1]); a[pinkish, :3] = np.clip(a[pinkish, :3] * np.array([1.50, 1.12, 1.10]), 0, 330)
        for x in range(BRIDGE[0], BRIDGE[1]): e = BRIDGE[3] + 5; a[e:e + 6, x, :3] = np.asarray(R.LACQUER[2]); a[e:e + 6, x, 3] = 1
        self.air, self.long, self.tiny, self.flow = V.Sea(20, None, 9, 18, 0.45), V.Sea(46, (1, 0.25), 10, 18, 0.4), V.Sea(12, None, 14, 12, 0.4), V.Sea(18, (0.0, 1.0), 9, 26, 0.5); self.open_ = cv2.dilate(self.floor.astype(np.uint8) | self.pool | self.bath, np.ones((9, 9), np.uint8)) > 0; self.open_ &= ~self.room; self.still(); rng = np.random.default_rng(5)
        touch = [(q, 790 + rng.random() * 350, 444 + rng.random() * 160, 0.45, 3) for q in np.arange(0, SPAN, 0.32)] + [(q + 0.6 + 0.09 * j, SPOUT[0] + 16 + (j % 3), SPOUT[1] + 8, 0.5, 3) for q in POURS for j in range(6)]
        touch += [(q, x_, y_, 1.0, 2) for q, x_, y_ in PLOPS]
        for (T0, T1, gx, gy) in CALLS: touch += [(q, gx + 14 * np.cos(q * 5), gy + 9 * np.sin(q * 3.3), 0.9, 4) for q in np.arange(T0 + 2.0, T1, 0.31)]
        self.deep = V.Deep(self.pool, (784, 432, 368, 180)).run(SPAN, touch); self.walk = [(0, (640, 560))]; self.feet = []; self.shown = []; self.force = {}; self.wakes = 0.0; self.picked = {}; self.ringing = {}; self.found = self.lid = 0.0; self.who_ = {}; self.fox_at = None; self.pour = None; self.points = None

    ours, uses, sparks, prints, from_east = (), (), (), (), ()

    def under_crown(self, x):
        """How far down the old one's crown comes, over a place."""
        q = self.old; col = np.nonzero(q.leafy[:, int(x) - TREE[0] + q.ox])[0]; return TREE[1] - q.oy + int(col.max())

    def swing(self, u):
        """The swing, its ropes going up into the crown behind its lowest leaves."""
        def make():
            s = G.swing(u, 78); a, b = np.nonzero(s.on); i, j = a - s.oy + TREE[1] + 14 - TREE[1] + self.old.oy, b - s.ox - 96 + self.old.ox; ok = (i >= 0) & (i < self.old.on.shape[0]) & (j >= 0) & (j < self.old.on.shape[1]); low = np.array([np.nonzero(c)[0].max() if c.any() else -1 for c in self.old.leafy.T]); hid = np.zeros(len(a), bool); hid[ok] = i[ok] <= low[j[ok]]; hid |= i < 0; s.on[a[hid], b[hid]] = False; return s
        return kept(("swing", u), make)

    def planted(self, floor):
        """Where the cherries stand: some by hand, the rest by rule along the rock; none so that its crown hides what one comes for, or a way."""
        rng = np.random.default_rng(12); way = np.concatenate(WAYS); trees = []; edge = cv2.distanceTransform(self.area(self.at_("^*")).astype(np.uint8), cv2.DIST_L2, 5)
        def hides(x, y, by=0): return any(x + 32 - by > a and x - 32 + by < c and y > b and y - 66 + by < d for a, b, c, d in KEEP) or bool(((np.abs(way[:, 0] - x) < 24) & (way[:, 1] < y - 2) & (way[:, 1] > y - 60)).any())
        fixed = [(404, 730, 0), (492, 730, 1), (566, 742, 2), (556, 834, 1), (722, 835, 3), (556, 252, 1), (372, 200, 0), (576, 192, 3), (596, 158, 2), (690, 236, 0), (744, 300, 1), (742, 180, 2), (880, 256, 3), (884, 184, 1), (1176, 262, 0), (1166, 420, 2), (1146, 612, 1), (1056, 662, 3), (1074, 740, 1), (112, 546, 3), (104, 622, 1), (150, 712, 2), (444, 652, 3), (476, 618, 0), (944, 184, 2), (76, 330, 1), (330, 212, 3), (236, 206, 2), (150, 208, 0)]
        for x, y, k in fixed: trees += [(x, y, k)] if floor[y - 2, x - 6:x + 7].all() else []
        for k in range(12000):
            x, y = 30 + rng.random() * (self.W - 60), 60 + rng.random() * (self.H - 80)
            if not (8 < edge[int(y), int(x)] < 66) or any(abs(x - p) < 50 and abs(y - q) < 33 for p, q, _ in trees) or np.hypot(way[:, 0] - x, way[:, 1] - y).min() < 30 or hides(x, y) or self.built[int(y) - 10:int(y) + 20, int(x) - 20:int(x) + 20].any() or self.S[int(y), int(x)] > -24 or self.Q[int(y), int(x)] > -30: continue
            if not floor[int(y) - 2, int(x) - 6:int(x) + 7].all() or np.hypot((x - TREE[0]) / 130, (y - TREE[1] - 30) / 100) < 1: continue
            trees.append((x, y, int(rng.random() * 4)))
        return trees

    # ---- setting things down ----
    def throw(self, s, x, y):
        """Its shadow onto the one mask of them all."""
        c = getattr(s, "cast", None)
        if c is None and getattr(s, "space", None): c = space_cast(s)
        if c is None: return
        a, b = int(round(y)) - s.oy, int(round(x)) - s.ox; a0, b0, a1, b1 = max(0, -a), max(0, -b), min(c.shape[0], self.H - a), min(c.shape[1], self.W - b)
        if a1 > a0 and b1 > b0: self.sh[a + a0:a + a1, b + b0:b + b1] |= c[a0:a1, b0:b1]

    def over(self, s, x, y):
        """Where that thing covers the picture: no petal is drawn there."""
        a, b = np.nonzero(s.on); a, b = a - s.oy + int(round(y)), b - s.ox + int(round(x)); ok = (a >= 0) & (a < self.H) & (b >= 0) & (b < self.W); self.built_[a[ok], b[ok]] = True

    def stand(self, s, x, y, line=None, shadow=True, cushioned=False):
        """A thing of ours that never moves, its foot at (x, y); its shadow, and what shines in it."""
        if shadow: self.throw(s, x, y)
        n = len(self.items); self.put(s, x / 16, y / 16, line=(y - 7 if cushioned else line), glow=getattr(s, "glow", None), shade=False); self.ours = list(self.ours) + self.items[n:]

    def lay(self, img, s, x, y, free=None, dark=(0.60, 0.64, 0.68)):
        """Something low laid on the ground's own picture, its shade beside it: a flat stone, a stone of a rim."""
        a, b = int(round(y)) - s.oy, int(round(x)) - s.ox
        if a < 0 or b < 0 or a + max(s.on.shape[0], s.cast.shape[0]) > self.H or b + max(s.on.shape[1], s.cast.shape[1]) > self.W: return None
        q = (slice(a, a + s.cast.shape[0]), slice(b, b + s.cast.shape[1])); m = s.cast & ~self.stone_[q]
        if free is not None: m = m & free[q]
        img[q] = np.where(m[..., None], img[q] * np.asarray(dark, F), img[q]); q = (slice(a, a + s.on.shape[0]), slice(b, b + s.on.shape[1])); m = s.on if free is None else s.on & free[q]; img[q][m] = s.rgb[m]; return q, m

    def outdoors(self, img, floor, X, Y):
        """All that stands out of doors and never moves."""
        tx, ty = TABLE; x0, y0 = tx - 64, ty - 50; q = (slice(y0, y0 + 64), slice(x0, x0 + 128)); m = T.mats(X[q], Y[q], x0, y0); u, v = X[q] - x0, Y[q] - y0; e = np.minimum(np.minimum(u, 127 - u), np.minimum(v, 63 - v)); m = np.where((e < 3)[..., None], T.pick(R.INDIGO, 3.0 + 0.8 * (np.mod(u + v, 4) < 2) - 1.0 * (v > 61)), m); sd = (slice(y0 + 2, y0 + 66), slice(x0 + 2, x0 + 131)); img[sd] *= np.array([0.60, 0.62, 0.68]); img[q] = m * 0.97
        self.stand(G.table(), tx, ty); self.boulder(img, floor)
        for (x, y, k) in ((tx - 46, ty - 11, 0), (tx + 47, ty - 9, 2), (tx + 2, ty + 14, 1)): self.stand(R.cushion(k), x, y, cushioned=True)
        for k, (x, y) in enumerate(GATES): self.stand(G.gate(k), x, y)
        self.stand(G.shrine(0.0), *SHRINE); self.stand(G.altar(), *ALTAR)
        for s in (-1, 1): self.stand(FX.statue(-s), SHRINE[0] + 42 * s, SHRINE[1] + 8)
        for (x, y, n) in TEA: self.throw(G.tea_row(n), x, y)
        for (x, y, s) in ((406, 566, G.tray()), (406, 600, G.tray()), (404, 628, R.basket("tea")), (908, 214, G.bath_screen()), (1140, 296, G.tubs()), (606, 850, G.sign()), (116, 353, R.firewood(3)), (128, 398, G.bed_of("cabbage")), (128, 434, G.bed_of("carrot")), (171, 402, G.block_and_axe()), (370, 401, R.barrel()), (421, 399, R.pot_plant(2)), (752, 512, G.bench()), (*BOAT, G.boat()), (*STALL, G.parasol()), (STALL[0] - 29, STALL[1] + 13, G.seat(1)), (STALL[0] + 31, STALL[1] + 12, G.seat(0))): self.stand(s, x, y)
        for (x, y) in POLES: self.stand(pole(), x, y)
        for (s, x, y, line) in fence([(5, k) for k in range(23, 29)] + [(k, 28) for k in (6, 7, 9, 10, 11)] + [(11, 27), (11, 26)]): self.stand(s, x, y, line=line)
        for j, (x, y) in enumerate(POSTS): self.throw(self.lantern(j, 0), x, y)
        for (x, y) in RING: self.throw(G.bell(0), x - 4, y)
        self.throw(self.swing(0.0), TREE[0] - 96, TREE[1] + 14); self.throw(G.hammock(84), 448, 738); self.throw(G.spout(0), *SPOUT); s = self.span = G.bridge(BRIDGE[1] - BRIDGE[0], BRIDGE[3] - BRIDGE[2]); self.stage_bridge(X, Y); self.steps()

    def lantern(self, j, lv, eve=0): return kept(("lantern", j % 5, j in LOW, lv, eve if lv == 0 else 0), lambda: G.lantern(j % 5, lv / 4.0, j in LOW, eve / 3.0))

    def lit(self, X, Y, rock):
        """The day in pools, warm, with cool shade between; and every lamp, with what turns it on."""
        k = V.pools(X, Y, 41, 96, 0.0, 1.0)[..., None]; k = np.maximum(k, np.clip(1.5 - np.hypot((X - TREE[0]) / 130, (Y - TREE[1] - 10) / 90), 0, 1)[..., None] * 0.92); k = np.maximum(k, np.clip(1.6 - np.hypot((X - DOOR[0]) / 200, (Y - DOOR[1] + 80) / 130), 0, 1)[..., None] * 0.86); self.day = (k * np.array([1.06, 0.98, 0.84]) + (1 - k) * np.array([0.74, 0.70, 0.76])).astype(F); self.day[rock] *= 0.62; self.day = cv2.GaussianBlur(self.day, (0, 0), 3); self.day[self.room] = np.array([0.76, 0.69, 0.63]); self.day += T.sunbeams(self.home, (self.H, self.W))[..., None] * np.array([0.62, 0.50, 0.26], F); self.rays[:] = 0; self.wake = []
        def lamp(x, y, reach, a, when, c=LAMP_LIGHT): self.light(x, y, reach, c, a, 0.05, see=when[0] in ("fire", "glass", "lamp")); self.wake.append(when)
        for j, (x, y) in enumerate(POSTS): lamp(x, y - 4, 4.6, 0.56, ("post", j))
        for j, st in enumerate(self.strings):
            for n in (1, len(st[1]) - 2): x, y, _ = st[1][n]; lamp(x, y + 42, 4.8, 0.44, ("string", j))
        for (x, y, n, _) in self.hung[::2] + self.hung[3:4]: lamp(x, y + 48, 4.8, 0.34, ("hung", 0))
        for (x, y, _) in self.boats: lamp(x, y, 3.0, 0.34, ("boats", 0))
        lamp(TABLE[0], TABLE[1] - 14, 7.0, 0.62, ("hung", 0), (1.2, 0.76, 0.50)); lamp(SPRING[0] + 8, SPRING[1] - 2, 8.0, 0.62, ("boats", 0)); lamp(ALTAR[0], ALTAR[1] - 2, 5.6, 0.72, ("altar", 0), (1.2, 0.72, 0.36)); lamp(*TREE, 20.0, 0.40, ("wake", 0), PINK_LIGHT)
        self.dim = len(self.lights); self.lights.append((0.0, 0.0, 1.0, np.array([-0.12, -0.14, -0.33], F), 1.0, 0.0, False)); self.seen[self.dim] = cv2.GaussianBlur(self.room.astype(F), (0, 0), 2.0); self.wake.append(("within", 0))
        lamp(HX + 176, HY + 124, 9.6, 1.0, ("fire", 0), (1.18, 0.72, 0.42)); lamp(HX + 35, HY + 46, 5.2, 0.72, ("fire", 0), (1.18, 0.66, 0.36)); lamp(HX + 279, HY + 116, 5.8, 0.86, ("lamp", 0), (1.16, 0.80, 0.50)); lamp(HX + 200, HY + 66, 5.0, 0.42, ("lamp", 0), (1.14, 0.80, 0.52))
        for (x, y, r, a) in ((DOOR[0], DOOR[1] + 12, 5.0, 0.72), (HX + 128, DOOR[1] + 10, 3.0, 0.42), (HX + 224, DOOR[1] + 10, 3.0, 0.42), (HX + 56, HY + 108, 3.4, 0.46), (HX + 288, HY + 156, 3.2, 0.42)): lamp(x, y, r, a, ("glass", 0), (1.18, 0.74, 0.40))

    def steps(self):
        """Flat stones over the brook, one to a tile of water."""
        self.step = np.zeros((self.H, self.W), bool); row = 340 // 16; cols = [x for x in range(self.tw) if self.pond_[row, x] and x * 16 < 880]
        for k, x in enumerate(cols):
            r = self.lay(self.img, G.paver(200 + k, 7.6, 4.0), x * 16 + 8, row * 16 + 15 + (-1, 1, 0)[k % 3])
            if r: self.step[r[0]] |= r[1]

    # ---- the ground ----
    def slabs(self, img, free):
        """Stones to step on, each on its own place along a way, two steps wide where it winds: solids of a hand's height, so that each shows its top and its near side, and throws a little shade."""
        made = [G.paver(k, 7.4 + 2.0 * h(k, 9), 2.6) for k in range(44)]; n = 0; put = []
        for w in WAYS:
            gone = 0.0; side = 1
            for i in range(1, len(w)):
                gone += float(np.hypot(*(w[i] - w[i - 1])))
                if gone < 12.5: continue
                gone = 0; d = w[i] - w[max(0, i - 4)]; d = d / max(1e-6, np.hypot(*d)); side = -side; n += 1; x, y = w[i][0] - d[1] * 5.4 * side + 2 * (h(n, 1) - 0.5), w[i][1] + d[0] * 5.4 * side + 1.5 * (h(n, 2) - 0.5)
                if any(np.hypot((x - a) / 15.5, (y - b) / 11.0) < 1 for a, b, _ in put[-60:]) or any(abs(x - a) < 15 and -15 < y + 3 - b < 9 for a, b in POSTS + POLES): continue
                put.append((x, y, int(h(n, 3) * 44)))
        laid = []
        for (x, y, k) in sorted(put, key=lambda q: q[1]):
            if not free[int(np.clip(y, 0, self.H - 1)), int(np.clip(x, 0, self.W - 1))]: continue
            r = self.lay(img, made[k], x, y + 6, free)
            if r: self.stone_[r[0]] |= r[1]; laid.append(r)
        for (q, m) in laid: self.lap(img, q, m, ~self.stone_)

    def ring(self, img, X, Y):
        """The round among the bells, laid of tiles: a band of slate, ten to the round; within it a blossom of rose glaze on cream, gold in its middle; a joint between each two, moss in the outer ones."""
        dx, dy = X - BELLS[0], (Y - BELLS[1]) / 0.80; r = np.hypot(dx, dy); an = np.arctan2(dy, dx) + 1.5708; disc = r < 31; five = np.mod(an + 0.6283, 1.2566) - 0.6283; ten = np.mod(an + 0.31416, 0.62832) - 0.31416; w10 = np.floor((an + 0.31416) / 0.62832).astype(int) % 10; lit = -0.016 * dx - 0.020 * dy + 0.5 * (field(X, Y, 5, 5) - 0.5); c = V.pick(SLAB, 3.2 + 0.9 * (specks(w10, 0 * w10, 4) - 0.5) + lit)
        inn = r < 21.5; c = np.where(inn[..., None], T.pick(R.CREAM, 3.6 + lit), c); pet = 11.5 + 8.0 * np.sqrt(np.clip(np.cos(five * 2.5), 0, 1)) - 1.6 * np.exp(-(five / 0.10) ** 2); q = inn & (r < pet); c = np.where(q[..., None], T.pick(R.ROSE, 3.5 + 0.9 * (r > 12) - 0.7 * (np.abs(five) < 0.06 + 0.4 / np.maximum(r, 1)) + lit), c); c = np.where((inn & (np.abs(r - pet) < 0.75))[..., None], T.pick(R.CREAM, 1.6 + lit), c); c = np.where((r < 6.2)[..., None], T.pick(R.MUSTARD, 3.8 + lit), c); c = np.where((np.abs(r - 6.2) < 0.7)[..., None], T.pick(R.CREAM, 1.6 + lit), c); c = np.where((r < 2.4)[..., None], T.pick(R.LACQUER, 3.6), c)
        j = (r > 21.5) & (np.abs(ten) * r < 0.75) | (np.abs(r - 21.5) < 0.8); c = np.where(j[..., None], V.pick(SLAB, 0.6 + 0 * X), c); hi = disc & ~shifted(disc, 1, 1) | (r > 22.3) & (r < 23.4) & (dy > 0); c = np.where(hi[..., None], np.minimum(c * 1.12, 255), c); mo = disc & j & (field(X, Y, 7, 31) > 0.50); c = np.where(mo[..., None], V.pick(C.MOSS, 1.7 + lit + 1.0 * (field(X, Y, 2.4, 9) - 0.5)), c); img[disc] = c[disc]; low = (shifted(disc, 0, 1) | shifted(disc, 0, 2)) & ~disc; img[low] = np.asarray(SLAB[0], F); sh = shifted(disc | low, 2, 2) & ~disc & ~low; img[sh] *= np.array([0.62, 0.66, 0.70]); self.disc = disc | low; self.stone_ |= self.disc

    def petals(self, img, where, X, Y):
        """
        What has come down: every petal by itself, wherever the wind took it, over the whole of the grove (the owner: "scatter more and not as big lumps where they are now"). Most lie singly, some in handfuls of three to six drawn out along the wind; more of them under a tree, most under the old one, and always grass
        between. Each is kept (`self.lie`: where, which shape, which tone), so that only what truly lies somewhere is ever stirred there; `self.bare` is the ground without them.
        """
        self.bare = img.copy(); d = np.zeros((self.H, self.W), F); rng = np.random.default_rng(41)
        for (x, y, _) in self.trees: d = np.maximum(d, np.clip(1.15 - np.hypot((X - x - 6) / 58, (Y - y - 5) / 36), 0, 1))
        d = np.maximum(d, 1.25 * np.clip(1.2 - np.hypot((X - TREE[0] - 10) / 170, (Y - TREE[1] - 26) / 96), 0, 1)); wide = 0.6 * field(X + 0.6 * Y, Y * 1.7, 64, 67) + 0.4 * field(X + 0.5 * Y, Y * 1.6, 24, 68); much = (0.0019 + 0.0050 * V.smooth(0.36, 0.72, wide) + 0.0150 * np.clip(d, 0, 1.25) ** 1.25 * (0.50 + 0.9 * wide)) * where * (1 - 0.5 * self.stone_) * (1 - 0.6 * self.disc)
        c = 3; cy, cx = np.mgrid[1:self.H - 3:c, 1:self.W - 4:c]; k = much[cy, cx] * c * c; one = rng.random(k.shape) < k * 0.72; some = rng.random(k.shape) < k * 0.085; x = [cx[one] + rng.integers(0, 3, one.sum())]; y = [cy[one] + rng.integers(0, 3, one.sum())]
        for a, b in zip(cx[some], cy[some]): n = int(rng.integers(3, 7)); u, w = rng.normal(0, 4.6, n), rng.normal(0, 2.0, n); x.append(np.round(a + u + 0.5 * w).astype(int)); y.append(np.round(b + w - 0.12 * u).astype(int))
        x, y = np.concatenate(x), np.concatenate(y); ok = (x > 1) & (x < self.W - 4) & (y > 1) & (y < self.H - 4); x, y = x[ok], y[ok]; ok = where[y, x] & where[y, x + 1] & where[y + 1, x]; x, y = x[ok], y[ok]; apart = {}
        for i, (a, b) in enumerate(zip(x, y)):
            if not any((a + p_, b + q_) in apart for p_ in (-2, -1, 0, 1, 2) for q_ in (-1, 0, 1)): apart[(a, b)] = i
        i = np.array(sorted(apart.values())); x, y = x[i], y[i]; n = len(x); self.lie = dict(x=x, y=y, shape=rng.choice(5, n, p=(0.32, 0.21, 0.21, 0.11, 0.15)), tone=rng.choice(5, n, p=(0.12, 0.27, 0.30, 0.21, 0.10)))
        for a, b, f, t in zip(x, y, self.lie["shape"], self.lie["tone"]): self.petal(img, a, b, f, t)

    def petal(self, img, x, y, shape, tone, x0=0, y0=0):
        """One petal on the ground of `img`, whose corner is (x0, y0): as light as what it lies on, a line of shade on its near side."""
        q = SHAPES[shape]; i, j = x - x0, y - y0
        if not (0 <= i < img.shape[1] - 3 and 0 <= j < img.shape[0] - 3): return
        l = 0.42 + 0.58 * min(1.06, max(0.50, float(self.bare[y, x].mean()) / 126.0)); mine = [(a, b) for a, b, _ in q]
        for a, b, _ in q:
            if (a, b + 1) not in mine: img[j + b + 1, i + a] = self.bare[y + b + 1, x + a] * np.array([0.80, 0.80, 0.86], F)
        for a, b, f in q: img[j + b, i + a] = PETAL[tone] * (l * f)

    def unlaid(self, img, x, y, shape, x0, y0):
        """The ground again where that petal lay."""
        for a, b, _ in SHAPES[shape]:
            for c in (0, 1):
                i, j = x + a - x0, y + b + c - y0
                if 0 <= i < img.shape[1] and 0 <= j < img.shape[0]: img[j, i] = self.bare[y + b + c, x + a]

    def shores(self, img, floor, X, Y):
        """
        The water lies a little lower than the grass: on its far side one sees the bank go down, of stones set close, in the shade of its own edge. Round the pond a lip of moss and a ring of rounded stones, here and there open, so that one gets to the water; round the spring stones all the way, bigger ones.
        """
        S, Q = self.S, self.Q; lip = floor & (S <= 0) & (S > -5 - 2 * (field(X, Y, 8, 5) - 0.5)); img[lip] = V.pick(C.MOSS, 1.6 + 0.35 * (S + 5) * -0.4 + 1.6 * (field(X, Y, 5, 9) - 0.5))[lip]; img[lip & (S > -1.6)] *= 0.66
        lip = floor & (Q <= 0) & (Q > -9); img[lip] = V.pick(SLAB, 1.5 + 1.2 * (field(X, Y, 5, 19) - 0.5))[lip]; put = []
        bed = V.sand(X, Y, 34) * np.array([0.80, 0.94, 0.92]); V.strew(bed, S > 5, V.STONE, 130, 23, 10); self.bed = bed; img[self.pool] = bed[self.pool]; self.bank = np.zeros((self.H, self.W), bool); self.foam = np.zeros((self.H, self.W), bool)
        for wet, high in ((self.pool, 7), (self.bath, 5)):
            deep = np.zeros((self.H, self.W), int); run = wet.copy()
            for k in range(1, high + 1): run = run & shifted(wet, 0, k); deep += run
            face = wet & (deep < high); face = face & cv2.morphologyEx(face.astype(np.uint8), cv2.MORPH_OPEN, np.ones((1, 4), np.uint8)).astype(bool); row = np.where(deep < high * 0.55, 0, 1); cw = 9.0; u = np.mod(X + 4.5 * row + 1.6 * (field(X, Y * 0 + row * 9, 10, 4) - 0.5) * 4, cw); idx = np.floor((X + 4.5 * row) / cw).astype(int); t = 3.0 + 1.1 * (specks(idx, row, 7) - 0.5) - 1.6 * (deep < 1) - 0.8 * (deep == 1) - 0.09 * (u - 4.5) * 2 + 0.7 * ((deep == 2) | (deep == int(high * 0.55) + 1)); t = np.where((u < 1.1) | (deep == int(high * 0.55)), 1.0, t); img[face] = V.pick(BANK, t)[face]; mo = face & (field(X, Y, 6, 12) > 0.64); img[mo] = V.pick(C.MOSS, t - 1.6)[mo]; self.bank |= face; self.foam |= wet & (deep == high) & shifted(face, 0, 1)
        self.pool = self.pool & ~self.bank; self.bath = self.bath & ~self.bank; self.rimmed = np.zeros((self.H, self.W), bool); self.boulders = []; self.strew(img, floor)

    def strew(self, img, floor):
        """
        The stones at the water, as a river leaves them: now and then a great boulder, smaller ones against it, pebbles about their feet, on the grass and a step out into the water; then a stretch with none, where one gets to it. Round the spring they stand shoulder to shoulder. The great ones stand like everything
        that stands; the rest lie in the ground's own picture.
        """
        rng = np.random.default_rng(77); put = []; laid = []
        def fits(x, y, r, close): return all(np.hypot(x - a, (y - b) * 1.25) > (r + q) * close for a, b, q, *_ in put)
        def shut(x, y, r): return BRIDGE[0] - 6 - r < x < BRIDGE[1] + 6 + r and BRIDGE[2] - 14 < y < BRIDGE[3] + 14 or self.near[int(y), int(x)] < 9 + r or np.hypot(x - SPOUT[0] - 4, (y - SPOUT[1]) * 1.6) < 26 + r or np.hypot((x - BOAT[0]) / (40 + r), (y - BOAT[1] + 14) / 22) < 1 or any(np.hypot(x - a, (y - b) * 1.4) < 13 + r for a, b in POSTS)
        def places(D, lo, hi): ys, xs = np.nonzero((D > lo) & (D < hi) & (floor | self.pool | self.bath | self.bank)); k = rng.permutation(len(xs)); return zip(xs[k].astype(float), ys[k].astype(float))
        group = lambda x, y: float(field(np.float32(x), np.float32(y), 46, 91))
        for D, lo, hi, small, large, close, gate, where in ((self.S, -6, -2, 8.4, 11.0, 2.1, 0.46, "river"), (self.S, -7, 1, 4.6, 6.8, 0.90, 0.42, "river"), (self.Q, -8, -3, 8.6, 11.6, 1.20, 0.0, "spring"), (self.Q, -9, -2, 5.0, 7.4, 0.86, 0.0, "spring")):
            for x, y in places(D, lo, hi):
                if where == "river" and group(x, y) < gate: continue
                r = small + (large - small) * rng.random()
                if not (24 < x < self.W - 24 and 30 < y < self.H - 8) or shut(x, y, r) or not fits(x, y, r, close): continue
                put.append((x, y, r, r * (0.78 + 0.26 * rng.random()), int(rng.integers(0, 400)), D[int(y), int(x)]))
        for (a, b, q, *_, D_) in list(put):                                                                       # pebbles about the feet of each, two or three close to it, now and then one that rolled further
            wet = self.S if abs(self.S[int(b), int(a)] - D_) < 1e-3 else self.Q
            for _ in range(int(rng.integers(1, 5 if q > 7.8 else 4))):
                for _ in range(8):
                    r = 1.9 + 1.9 * rng.random() ** 1.4; turn = 6.2832 * rng.random(); far = (q + r) * 1.04 + 7.0 * rng.random() ** 2.4; x, y = a + far * np.cos(turn), b + far * np.sin(turn) * 0.84; i, j = int(x), int(y)
                    if not (24 < x < self.W - 24 and 30 < y < self.H - 8) or not (floor | self.pool | self.bath | self.bank)[j, i] or not -13 < wet[j, i] < 8 or shut(x, y, r) or not fits(x, y, r, 0.98): continue
                    put.append((x, y, r, r * (0.78 + 0.26 * rng.random()), int(rng.integers(0, 400)), wet[j, i])); break
        for (x, y, r, high, k, deep) in sorted(put, key=lambda q: q[1]):
            q = (round(r * 2) / 2.0, round(high), k % 23, r > 4.6 and k % 9 == 0, deep > 0); s = kept(("stone", *q), lambda: G.stone(q[2], q[0], q[1], q[3], 1.4 if q[4] else 0.0))
            if r > 7.8: self.boulders.append((x, y + r * 0.5, s)); continue
            z = self.lay(img, s, x, y + r * 0.5, dark=(0.62, 0.66, 0.72))
            if z: self.rimmed[z[0]] |= z[1]; laid.append(z)
        for (q, m) in laid: self.lap(img, q, m, floor & ~self.rimmed & ~self.bank & ~self.bath & ~self.pool)
        self.pool &= ~self.rimmed; self.bath &= ~self.rimmed; self.foam &= ~self.rimmed

    def boulder(self, img, floor):
        """The great ones, each set into the grass it stands on."""
        dry = floor & ~self.bath & ~self.pool & ~self.bank
        for (x, y, s) in self.boulders:
            o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:], o.rgb[:] = s.on, s.rgb; o.cast, o.glow = s.cast, None; a, b = int(round(y)) - s.oy, int(round(x)) - s.ox
            for i in np.nonzero(o.on.any(0))[0]:
                j = int(np.nonzero(o.on[:, i])[0].max()); v, w = a + j, b + int(i)
                if v + 4 < self.H and dry[v + 1:v + 4, w].all():
                    for z in range((0, 1, 1, 2, 2, 3)[int(6 * h(w, v, 88))]): o.rgb[j - z, i] = img[v + 2 + int(h(w, v, 89) > 0.5), w]
            self.stand(o, x, y)

    def lap(self, img, q, m, grass):
        """Blades of the grass itself lap over the near side of what is laid on it, so that it lies in the turf."""
        for i in np.nonzero(m.any(0))[0]:
            j = int(np.nonzero(m[:, i])[0].max()); a, b = q[0].start + j, q[1].start + int(i); tall = (0, 0, 1, 2, 2, 3)[int(6 * h(b, a, 88))]
            if a + 4 < self.H and grass[a + 1:a + 4, b].all():
                for z in range(tall): img[a - z, b] = img[a + 2 + int(h(b, a, 89) > 0.5), b] * (1.0 if z < tall - 1 else 1.10)

    def stage_bridge(self, X, Y):
        """The bridge (garden.bridge) goes into the ground's own picture, since one walks on it: its boards and rails, the petals on it, its shade on the water."""
        s = self.span; x, y = (BRIDGE[0] + BRIDGE[1]) // 2, BRIDGE[3]; a, b = y - s.oy, x - s.ox; q = (slice(a, a + s.on.shape[0]), slice(b, b + s.on.shape[1])); self.deck = np.zeros((self.H, self.W), bool); self.deck[q] = s.on; self.wood = np.zeros((self.H, self.W, 3), F); self.wood[q] = s.rgb; self.throw(s, x, y); self.top = (X >= BRIDGE[0] + 6) & (X < BRIDGE[1] - 6) & (Y >= BRIDGE[2]) & (Y < BRIDGE[3] + 2); bits = specks(self.xx // 2, self.yy, 81); m = self.top & self.deck & (bits < 0.06) & (self.wood.sum(2) > 200); self.wood[m] = PETAL[1 + (bits[m] * 60).astype(int) % 3]

    def grown(self, img, floor, near, X, Y):
        """What grows, in groups of three to five: bushes in rose and may, ferns, tall grass; reeds at the water. Empty ground between."""
        names = ((("Bush", 6), ("Fern", 0), ("Bush", 8)), (("Bush", 9), ("TallGrass", 1), ("Fern", 2)), (("Bush", 8), ("Bush", 6), ("TallGrass", 0)), (("Fern", 1), ("Bush", 7), ("TallGrass", 2)), (("Bush", 9), ("Fern", 4), ("Bush", 6)), (("Fern", 0), ("Broadleaf", 0), ("Bush", 8))); wet = (("Reeds", 0), ("TallGrass", 0), ("Reeds", 2)), (("Reeds", 1), ("Reeds", 0), ("Fern", 0))
        G_ = [(540, 630), (716, 640), (560, 700), (470, 676), (330, 690), (240, 672), (96, 580), (446, 560), (590, 590), (700, 330), (586, 300), (566, 330), (420, 130), (560, 130), (640, 200), (760, 240), (910, 390), (1080, 370), (1150, 340), (860, 300), (768, 440), (740, 540), (836, 598), (1010, 660), (850, 690), (1060, 770), (880, 790), (680, 816), (580, 790), (60, 390), (64, 280), (170, 216), (300, 214), (1130, 480), (1000, 186), (690, 180), (206, 456), (346, 452), (392, 456), (376, 232), (450, 506), (1160, 520)]
        L = [(824, 480), (1130, 556), (1096, 600), (1010, 616), (812, 592), (780, 300), (838, 220), (786, 160), (1120, 470), (884, 440)]; home = cv2.dilate(self.built.astype(np.uint8), np.ones((13, 13), np.uint8)) > 0; ours = [(i[3], i[4]) for i in self.ours]
        for k, (x, y) in enumerate(G_ + L):
            out = []; kinds = wet[k % 2] if k >= len(G_) else names[k % len(names)]
            for j in range(40):
                if len(out) >= 3 + k % 3: break
                a, r = 6.28 * h(j, 1, k + 7), 26 * (0.2 + 0.8 * h(j, 2, k + 7) ** 0.7) * (len(out) > 0 or j > 9); p, q = x + np.cos(a) * r, y + np.sin(a) * r * 0.62; i, l = int(p), int(q)
                if not (8 < i < self.W - 8 and 20 < l < self.H - 4) or not floor[l - 3, i] or self.S[l, i] > -7 or self.Q[l, i] > -24 or near[l, i] < 17 or home[l, i] or home[max(0, l - 8), i] or any(abs(p - c) < 14 and abs(q - e) < 7 for c, e in out) or any(np.hypot(p - c, q - e) < 13 for c, e, _ in self.trees) or any(np.hypot(p - c, (q - e) * 1.4) < 17 for c, e in POSTS + POLES) or any(abs(p - a_) < b_ * 8 + 10 and -24 < q - c_ < 14 for a_, c_, b_ in TEA) or np.hypot((p - STALL[0]) / 56, (q - STALL[1] + 8) / 32) < 1 or np.hypot((p - BELLS[0]) / 74, (q - BELLS[1]) / 46) < 1 or any(abs(p - c) < 20 and -10 < q - e < 14 for c, e in ours) or 60 < p < 192 and 340 < q < 466: continue
                out.append((p, q)); kind, v = kinds[len(out) % len(kinds)]; s = kept(("bush", v), lambda: leafy.bush(v)) if kind == "Bush" else N.of(kind, v); self.low.append((p, q, s)); self.throw(s, p, q)

    # ---- what hangs ----
    def string(self, a, b, sag, line, seed):
        """A cord from `a` to `b` that sags, and where its lanterns hang: (x, y, which)."""
        n = int(np.hypot(b[0] - a[0], b[1] - a[1])); u = np.arange(n + 1) / n; x = a[0] + (b[0] - a[0]) * u; y = a[1] + (b[1] - a[1]) * u + sag * 4 * u * (1 - u); x0, y0 = int(min(x)) - 1, int(min(y)) - 1; s = Sheet(int(max(x)) - x0 + 2, int(max(y)) - y0 + 2, -x0, -y0)
        for i, (p, q) in enumerate(zip(x, y)): s.on[int(round(q)) - y0, int(round(p)) - x0] = True; s.rgb[int(round(q)) - y0, int(round(p)) - x0] = np.array(R.WALNUT[2 + (i % 3 == 0)])
        many = max(3, int(n / 21)); free = lambda a_, b_: not any(abs(a_ - p) < 30 and q - 72 < b_ < q - 16 and q > line - 90 for p, q, _ in self.trees); hang = [(int(round(np.interp(k, u, x))), int(round(np.interp(k, u, y))) + 1, (j + seed) % 3) for j, k in enumerate((np.arange(many) + 0.6) / (many + 0.2)) if free(float(np.interp(k, u, x)), float(np.interp(k, u, y)))]; return s, hang, line

    def paper(self, k, q): lv = int(round(4 * q)); return kept(("paper", k, lv), lambda: G.paper(k, lv / 4.0))

    # ---- a frame ----
    def level(self, what):
        """How far a light is on, 0 to 1: what a scene says of it, else by how dark it is."""
        if what[0] == "fire": return (0.34 + 0.66 * self.dusk) if what[1] == 0 else 0.45 + 0.55 * self.dusk
        if what[0] == "wake": return self.wakes
        if what[0] == "within": return self.dusk
        if what in self.force: return self.force[what]
        if what[0] == "altar": return float(self.wakes > 0)
        start = {"post": 0.10 + 0.034 * what[1], "string": 0.45 + 0.08 * what[1], "hung": 0.72, "boats": 0.60, "glass": 0.38, "lamp": 0.36}[what[0]]; return float(np.clip((self.dusk - start * 0.86) / 0.10, 0, 1))

    def along_(self, n, k, many):
        """How far the k-th lantern of a cord is lit: the flame goes along it from the end where it was lit."""
        q = self.level(("string", n)); return float(np.clip(q * (many + 0.5) - (many - 1 - k if n in self.from_east else k), 0, 1))

    def swim(self, t, k):
        """Where a koi is: slow loops on one side of the bridge or under it, never the same; one that is near somebody at the water comes to them."""
        a = t * (0.17 + 0.03 * (k % 3)) + k * 1.9; x, y = 962 + (128 - 9 * (k % 5)) * np.sin(a + 0.5 * np.sin(a * 0.7)), 524 + 38 * np.sin(a * 1.9 + k)
        for (T0, T1, gx, gy) in CALLS:
            if k > 9: break
            f = float(ease((t - T0 - 0.25 * (k % 4)) / 2.2) * (1 - ease((t - T1) / 2.0))); an = k * 0.70 + 0.35 * np.sin(t * 0.8 + k); rr = 16 + 5 * (k % 3); x, y = x + (gx + rr * np.cos(an) - x) * f, y + (gy + rr * 0.62 * np.sin(an) - y) * f
        return x, y

    def paint(self, v):
        t = v.t; X, Y = v.xx, v.yy; S = self.S[v.q]; pool = self.pool[v.q] & ~self.step[v.q]; dusk = self.dusk
        if pool.any():
            bed = v.img.copy(); bed[pool] = self.bed[v.q][pool]; fish = []
            for k in range(14):
                x, y = self.swim(t, k)
                if not (v.x0 - 20 < x < v.x0 + v.W + 20 and v.y0 - 20 < y < v.y0 + v.H + 20): continue
                x1, y1 = self.swim(t + 0.12, k); x2, y2 = self.swim(t - 0.12, k); an = float(np.arctan2(y1 - y2, x1 - x2)); go = np.hypot(x1 - x2, y1 - y2) / 0.24; s = C.koi(("red", "white", "gold", "red", "ink", "white", "gold", "red", "white")[k % 9], t * (3.0 + 0.12 * go) + k, an, (16, 18, 14, 12, 16, 13, 17, 18, 11)[k % 9]); fish.append((s, x, y)); a, b = np.nonzero(s.on); a, b = a - s.oy + int(round(y)) + 6 - v.y0, b - s.ox + int(round(x)) + 2 - v.x0; ok = (a >= 0) & (a < v.H) & (b >= 0) & (b < v.W); a, b = a[ok], b[ok]; ok = pool[a, b]; bed[a[ok], b[ok]] *= 0.62
            fast = self.fast[v.q]; me = self
            class Run:
                @staticmethod
                def slopes(t_, x0, y0, w, high, drift=(0, 0)): a, b = me.air.slopes(t_, x0, y0, w, high); c, d = me.long.slopes(t_, x0, y0, w, high); e, f = me.deep.slopes(t_, x0, y0, w, high); g, i = me.flow.slopes(t_, x0, y0, w, high, (0, t_ * 16)); return (0.46 * a + 0.38 * c + 0.9 * e) * (1 - fast) + (0.9 * g + 0.3 * a) * fast, (0.46 * b + 0.38 * d + 0.9 * f) * (1 - fast) + (0.7 * i + 0.3 * b) * fast
            wander = 9 * (field(X * 1.0, Y * 1.0, 26, 31) - 0.5) + 5 * (field(X * 1.0, Y * 1.0, 9, 32) - 0.5); depth = np.clip((S - 1 + wander) / 34, 0, 1) ** 0.8; sky = np.array([214, 206, 214]) * (1 - dusk) + np.array([226, 160, 190]) * dusk; tints = [tuple(np.clip(np.asarray(c) * (1 - dusk) + np.asarray(b) * dusk, 0, 255)) for c, b in zip(POOL, DUSKY)]
            gx, gy = V.water(v, pool, bed, depth, Run, t, tints, ((196, 218, 212), (255, 246, 244)), v.x0, v.y0, 1.22, 1.5, show=0.56, mirror=self.mirror.with_(v.q, v.x0, v.y0, self.shown), clear=0.50, sky=tuple(sky)); v.img[pool] = np.clip(v.img[pool] * (1 + np.array([0.06, 0.13, 0.15]) * (1 - dusk)), 0, 255); g = v.img.copy(); wash = np.asarray(POOL[2], F) * (1 - 0.35 * dusk) + np.array([20, 0, 30]) * dusk
            for (s, x, y) in fish:
                a, b = np.nonzero(s.on); c = s.rgb[s.on]; a, b = a - s.oy + int(round(y)) - v.y0, b - s.ox + int(round(x)) - v.x0; ok = (a >= 0) & (a < v.H) & (b >= 0) & (b < v.W); a, b, c = a[ok], b[ok], c[ok]; b = np.clip(b + np.round(0.8 * gx[a, b]).astype(int), 0, v.W - 1); ok = pool[a, b]; v.img[a[ok], b[ok]] = c[ok] * 0.86 + wash * 0.14
            top_ = pool & (np.abs(g - np.array([255, 246, 244])).sum(2) < 4); v.img[top_] = g[top_]; e = pool & (S < 1.6 + 1.0 * np.sin(t * 0.9 + X / 26.0)); v.img[e] = v.img[e] * 0.55 + np.array([222, 236, 224]) * 0.45; f = self.foam[v.q] & pool; q = f | shifted(f, 0, 1) & pool & (np.sin(t * 1.1 + X * 0.35 + 2 * np.sin(X * 0.11)) > 0.1); v.img[q] = v.img[q] * 0.45 + np.array([226, 240, 230]) * 0.55 * (1 - 0.25 * dusk)
            sh = (shifted(self.step[v.q], 2, 3) | shifted(self.bank[v.q], 3, 4) | shifted(self.rimmed[v.q], 2, 2) | self.sh[v.q]) & pool; v.img[sh] *= WATER_SHADE; st = self.rimmed[v.q]; q = (shifted(st, 0, 1) | shifted(st, 1, 0) | shifted(st, -1, 0)) & pool & (np.sin(t * 1.3 + X * 0.5 + Y * 0.4) > -0.25); v.img[q] = v.img[q] * 0.52 + np.array([224, 238, 230]) * 0.48 * (1 - 0.25 * dusk)
            for k in range(64):                                                                                  # petals that lie on it and go with it: down the brook, slowly over the pond
                a, b = h(k, 1, 77), h(k, 2, 77)
                if k < 18: y = 96 + (b * 360 + t * (13 + 6 * a)) % 360; x = float(self.run(y)) + (a - 0.5) * 26 + 2 * np.sin(t + k)
                else: x = 790 + ((a * 350 + t * (1.2 + 1.2 * h(k, 3, 77))) % 350); y = 440 + b * 164 + 2.0 * np.sin(t * 0.4 + k)
                i, j = int(round(x)) - v.x0, int(round(y)) - v.y0
                if 1 < i < v.W - 3 and 1 < j < v.H - 2 and pool[j, i] and pool[j, i + 1]: c = PETAL[1 + k % 4]; v.img[j, i] = c; v.img[j, i + 1] = c * (0.94 if k % 2 else 1); v.img[j + 1, i + (k % 2)] = c * 0.90
            for k, (x, y, r) in enumerate(((826, 508, 7), (838, 518, 5.6), (818, 520, 5), (1118, 530, 7), (1106, 540, 5), (1128, 518, 5.4), (900, 470, 5.6), (1060, 584, 6), (1072, 576, 4.6), (1040, 474, 5.6), (912, 590, 5))):
                x, y = x + 0.8 * np.sin(t * 0.5 + k), y + 0.5 * np.sin(t * 0.7 + k); u, w = (X - x) / r, (Y - y) / (r * 0.76); d = np.hypot(u, w); an = np.arctan2(w, u); m = pool & (d < 1) & ~((np.abs(np.angle(np.exp(1j * (an - 0.7 - k)))) < 0.32) & (d > 0.15)); sh = (shifted(m, 1, 2) | shifted(m, 2, 2)) & pool & ~m; v.img[sh] *= 0.66; v.img[m] = V.pick(ramp("#2f6b46", "#46884e", "#66a656", "#8cc264", "#b2da7c"), 2.6 - 0.9 * (0.5 * u + w) - 1.0 * (d > 0.86) + 0.8 * (d > 0.72) * (w < -0.2) + 0.5 * (np.abs(np.sin(an * 4)) < 0.16))[m]
                if k in (0, 3, 6, 8): self.lily(v, X - x - 1, Y - y + 3)
            m = self.mouth_[v.q] & (Y > self.top_of - 9); n = field(X * 1.5, Y * 0.35 - 22 * t, 4, 6); v.img[m] = (np.where(n[..., None] > 0.55, np.array([222, 240, 238]), np.where(n[..., None] > 0.36, np.array([132, 190, 188]), np.array([74, 132, 140]))) * (1 - 0.35 * dusk))[m]
            fall = pool & (S < 14) & (Y < self.top_of + 20); n = field(X * 1.6, Y * 0.5 - 34 * t, 4, 6); v.img[fall & (n > 0.5)] = np.array([226, 244, 240])
        else: gx = gy = np.zeros(X.shape, F)
        d = self.deck[v.q]; v.img[d] = self.wood[v.q][d]; v.glow[d] = 0; self.spring(v); lit = self.level(("boats", 0))
        for (x, y, k) in self.boats:
            if lit <= 0: break
            x, y = self.boat(t, x, y, k); m = (pool | self.bath[v.q]) & ~d & (Y > y) & (Y < y + 17) & (np.abs(X - x - np.round(1.8 * gx)) < 3.2 * (1 - (Y - y) / 26)) & (np.sin(Y * 1.3 - t * 1.8 + gy * 2) + 1.0 * (1 - (Y - y) / 17) > 0.2); f = 0.66 * lit * (1 - (Y - y) / 24); v.img[m] = v.img[m] * (1 - f[m][:, None]) + np.array([255, 190, 110]) * f[m][:, None]; v.glow[m] = 0.8 * lit
        for (a, b, r) in self.feet: m = ((X - a) / r) ** 2 + ((Y - b) / (r * 0.42)) ** 2 < 1; v.img[m] *= np.array([0.62, 0.58, 0.66])
        if self.found > 0: m = np.hypot((X - BELLS[0]) / 31, (Y - BELLS[1]) / 25) < self.found; v.img[m] = v.img[m] * 0.75 + np.array([255, 214, 150]) * 0.25; v.glow[m] = 0.5
        for (a, b) in self.fell: self.shade_of(v, a, b)
        for (a, b, T0) in self.prints:                                                                            # where the fox set its feet: four small lights each, going out
            f = float(np.clip((v.t - T0) / 0.15, 0, 1) * np.clip(1 - (v.t - T0 - 0.8) / 2.6, 0, 1)); i, j = int(round(a)) - v.x0, int(round(b)) - v.y0
            if f > 0 and 1 < i < v.W - 3 and 2 < j < v.H - 2:
                for di, dj in ((0, 0), (1, 0), (-1, -1), (0, -2), (2, -1)): v.img[j + dj, i + di] = v.img[j + dj, i + di] * (1 - f) + np.array([176, 220, 255]) * f; v.glow[j + dj, i + di] = f
        self.loose(v)

    @staticmethod
    def lily(v, x, y):
        """A water lily, seen into: two rings of petals, the near ones in shade, gold in its middle."""
        r = np.hypot(x, y * 1.2); an = np.arctan2(y * 1.2, x); a = r < 3.9 + 0.9 * np.cos(an * 7); b = r < 2.6 + 0.6 * np.cos(an * 5 + 0.6); v.img[a] = np.array([240, 166, 190]); v.img[a & (y < -0.5)] = np.array([252, 200, 214]); v.img[a & (y > 2.0)] = np.array([214, 124, 160]); v.img[b] = np.array([255, 226, 230]); v.img[b & (y > 1.0)] = np.array([248, 190, 206]); v.img[r < 1.2] = np.array([255, 214, 110])

    def spring(self, v):
        """The spring: milky water that moves slowly, light in its middle where it comes up, rings round whoever is in it."""
        t = v.t; X, Y = v.xx, v.yy; Q = self.Q[v.q]; m = self.bath[v.q]
        if not m.any(): return
        depth = np.clip((Q - 1 + 6 * (field(X * 1.0, Y * 1.0, 18, 33) - 0.5)) / 22, 0, 1); V.water(v, m, np.broadcast_to(np.asarray(SLAB[3], F), v.img.shape).copy(), depth, V.Together((self.tiny, 0.45), (self.air, 0.35)), t, MILK, ((226, 246, 240), (255, 255, 252)), v.x0, v.y0, 1.30, 1.2, show=0.12, sky=(238, 238, 236)); e = m & ((Q < 1.4) | self.foam[v.q]); v.img[e] = np.array([236, 248, 240]); e = m & (Q < 5) & (Q > 1.4); v.img[e] *= np.array([0.94, 0.97, 0.98]); sh = (shifted(self.bank[v.q], 2, 4) | self.sh[v.q]) & m; v.img[sh] *= np.array([0.80, 0.86, 0.90])
        for (x, y, r, p) in self.rings:
            for k in range(2): q = ((t * 0.33 + p + k * 0.5) % 1); d = np.hypot((X - x) / (r + 9 * q), (Y - y) / ((r + 9 * q) * 0.6)); n = m & (np.abs(d - 1) < 0.055) & (field(X * 1.0, Y * 1.0, 5, 8) > 0.35 + 0.3 * q); v.img[n] = v.img[n] * (0.3 + 0.7 * q) + np.array([252, 255, 250]) * 0.7 * (1 - q)
            n = m & (np.hypot((X - x - 2) / r, (Y - y - 1) / (r * 0.50)) < 1); v.img[n] *= np.array([0.74, 0.86, 0.88])
    rings = ()

    def boat(self, t, x, y, k):
        if y < 300 and x > 940: return x + 2 * np.sin(t * 0.2 + k), y + 1.2 * np.sin(t * 0.3 + k)
        return x + 7 * np.sin(t * 0.16 + k * 2 + x), y + 3 * np.sin(t * 0.21 + k + y)

    def stirred(self):
        """
        Which petals somebody on `self.walk` stirs: only such as truly lie under their feet, and of those one in three, never more than six in the air at once. Each lifts to their knee at the most, drifts a step to the side, and comes down to lie there: (which, when, where to, how long, how high, its turn).
        """
        if getattr(self, "bits", (None,))[0] is self.walk: return self.bits[1]
        out = []; L = self.lie; used = np.zeros(len(L["x"]), bool); up = []; rng = np.random.default_rng(3); end = self.walk[-2][0] if len(self.walk) > 1 else 0.0; t = self.walk[0][0]
        while t < min(end, 400):
            (x, y), (x1, y1) = along(t, *self.walk), along(t + 0.06, *self.walk); d = np.array([x1 - x, y1 - y]); go = float(np.hypot(*d))
            if go > 0.4:
                d /= go; up = [q for q in up if q > t]
                for i in np.nonzero(~used & (np.abs(L["x"] - x) < 7) & (np.abs(L["y"] - y) < 4))[0]:
                    used[i] = True
                    if len(up) >= 6 or rng.random() > 0.34: continue
                    a, b = int(L["x"][i]), int(L["y"][i]); sd = 1 if (a - x) * -d[1] + (b - y) * d[0] >= 0 else -1; far = 6 + 8 * rng.random(); p, q = a + (-d[1] * sd * far + d[0] * 7 * rng.random()), b + (d[0] * sd * far + d[1] * 7 * rng.random()) * 0.7; p, q = int(round(p)), int(round(q))
                    if not self.lies_[min(self.H - 1, max(0, q)), min(self.W - 1, max(0, p))]: continue
                    long = 0.9 + 0.6 * rng.random(); out.append((int(i), t + 0.03, p, q, long, 4 + 6 * rng.random(), 6.28 * rng.random())); up.append(t + long)
            t += 0.06
        self.bits = (self.walk, out); return out

    def loose(self, v):
        """Those petals, now: gone from where they lay, and lying where they came down, or their shade under them on the way there."""
        L = self.lie
        for (a, b, z0, p, q, long, wait, start, c) in self.falls:                                                # what came down off a crown lies there a while
            if (v.t + start) % (long + wait) >= long: self.petal(v.img, int(round(p)), int(round(q)), int(start * 7) % 3, c, v.x0, v.y0)
        for (i, T0, p, q, long, up, turn) in self.stirred():
            if v.t < T0: continue
            x, y, f, c = int(L["x"][i]), int(L["y"][i]), int(L["shape"][i]), int(L["tone"][i]); self.unlaid(v.img, x, y, f, v.x0, v.y0); u = (v.t - T0) / long
            if u >= 1: self.petal(v.img, p, q, (f + 1) % 3, c, v.x0, v.y0); continue
            a, b = x + (p - x) * (1 - (1 - u) ** 1.7) + 1.6 * np.sin(turn + 7 * u) * np.sin(np.pi * u), y + (q - y) * u; self.shade_of(v, a, b)

    def shade_of(self, v, a, b):
        i, j = int(round(a)) - v.x0, int(round(b)) - v.y0
        if 0 <= i < v.W - 1 and 0 <= j < v.H and self.lies_[j + v.y0, i + v.x0]: v.img[j, i:i + 2] *= np.array([0.82, 0.82, 0.86])

    def aloft(self, t, things, dusk):
        """
        The petals in the air, each a thing of its own with its place on the ground, so that whatever stands before it hides it. Those that somebody stirred; and those that come down off a crown, one at a time from a tree, some more from the old one, a little sideways with the wind. None is ever seen over what was built, nor within the house.
        """
        def put(a, b, z, c, k):
            i, j = int(round(a)), int(round(b - z))
            if not (0 <= i < self.W and 0 <= j < self.H) or self.built_[j, i]: return
            s = kept(("petal", c, k), lambda: flake(c, k)); things.append((b + 0.5, s, i, j, None, False))
        L = self.lie
        for (i, T0, p, q, long, up, turn) in self.stirred():
            u = (t - T0) / long
            if 0 <= u < 1: x, y = int(L["x"][i]), int(L["y"][i]); put(x + (p - x) * (1 - (1 - u) ** 1.7) + 1.6 * np.sin(turn + 7 * u) * np.sin(np.pi * u), y + (q - y) * u, up * np.sin(np.pi * u) ** 0.9, int(L["tone"][i]), int(turn + 9 * u) % 4)
        self.fell = []
        for (a, b, z0, p, q, long, wait, start, c) in self.falls:
            u = (t + start) % (long + wait)
            if u < long:
                u /= long; x, y = a + (p - a) * u + 4.0 * np.sin(u * 11 + start) * np.sin(np.pi * u) ** 0.5, b + (q - b) * u; put(x, y, z0 * (1 - u), c, int(u * 26 + start) % 4)
                if u > 0.5: self.fell.append((x, y))

    def shed(self):
        """Where petals come down, and off which crown: (from x, y, how high; to x, y; how long it takes, how long till the next, when it begins, which tone)."""
        rng = np.random.default_rng(9); out = []
        for (x, y, _) in self.trees: out += [(x + rng.normal() * 11, y + 4, 26 + 16 * rng.random()) for _ in range(1)]
        out += [(TREE[0] + 100 * (rng.random() * 2 - 1), TREE[1] + 10 + 22 * rng.random(), 56 + 34 * rng.random()) for _ in range(15)]; done = []
        for (a, b, z) in out:
            for _ in range(20):
                p, q = a + 10 + 22 * rng.random(), b + 3 + 9 * rng.random()
                if 0 < p < self.W - 1 and 0 < q < self.H - 1 and self.lies_[int(q), int(p)]: done.append((a, b, z, p, q, z / (9 + 4 * rng.random()), 3 + 5 * rng.random(), 40 * rng.random(), int(rng.integers(1, 5)))); break
        return done

    def inside(self, t, things, dusk):
        """The house: its walls row by row, and who and what moves in it. Its windows shine out by night and in by day."""
        kg = self.level(("glass", 0)); w = self.who_
        for (s, mid, foot, g, gi) in self.home.rows:
            things.append((foot, s, mid, 0, g, False, 1.0, 0.55 + 0.45 * kg))
            if gi is not None and dusk < 0.7: things.append((foot + 0.1, gi, mid, 0, gi, False, 1.0, 1.0 - dusk))
        put = lambda s, x, y, line=None: things.append((HY + (y if line is None else line), s, HX + x, HY + y, getattr(s, "glow", None), False, 1.0, 1.0)); k = int(t * 8)
        put(kept(("stove", k % 16), lambda: R.stove((k % 16) / 8.0)), 35, 37); put(kept(("hearth", k % 24), lambda: R.hearth((k % 24) / 8.0)), 176, 138); q = kept(("float", 0), lambda: G.float_light(0)); lm = self.level(("lamp", 0)); things.append((HY + 71.5, q, HX + 190, HY + 49, q.glow, False, lm, 1.0)) if lm > 0 else None; c = int(round(6 * w.get("cloth", 0.0))); put(kept(("cloth", c), lambda: T.door_cloth(c / 6.0)), 176, 190, 191); j = int(t * 6) % 60; look = w.get("keeper", "sit" if dusk > 0.55 else "stand")
        if look == "sit": put(kept((look, j), lambda: T.old_man("sit", j / 6.0)), 130, 103, 105)
        elif look: put(kept((look, j), lambda: T.old_man(look, j / 6.0)), 160, 45)
        i = int(t * 6) % 20
        if w.get("guest", True): put(kept(("hazel", i), lambda: T.hazel(i / 6.0)), 219, 130)
        things.append((HY + 126.1, self.bedlamp, HX + 279, HY + 126, self.bedlamp, False, 1.0, 0.62 + 0.38 * self.level(("lamp", 0)))); cat = w.get("cat", "hearth")
        if cat == "hearth": put(C.cat("sleep", int(t * 0.8) % 2), 139, 136, 142)

    def frame(self, t, view, who, dusk, w=480, high=270, sits=None, soaks=None, extra=None):
        """`view` the corner of the window, `who` (x, y, picture) of who walks, `dusk` 0 for the gold of the afternoon to 1 for the blue of the evening."""
        self.dusk = dusk; x0, y0 = view; things = []; x, y, f = who; self.feet, self.shown = [], []; lv = lambda *what: int(round(4 * self.level(what))); wk = self.wakes; sees = lambda a, b, c, d: a < x0 + w and c > x0 and b < y0 + high and d > y0
        if f is not None: self.feet = [(x, y - 1, 6.5)]; self.shown = [(f, x, y, 0)]; things.append((y + 1, f, x, y, None, False))
        if sits: things.append((TABLE[1] - 37, sits, TABLE[0], TABLE[1] - 38, None, False))
        nt = int(round(6 * np.clip(dusk - 0.55 * wk, 0, 1))); things.append((TREE[1], self.olds[nt], *TREE, self.bloom_ if wk > 0 else None, False, 1.0, (0.66 + 0.06 * np.sin(t * 1.3)) * wk))
        if sees(HX - 20, HY - 60, HX + 356, HY + 210): self.inside(t, things, dusk)
        for j, (a, b) in enumerate(POSTS):
            if sees(a - 24, b - 50, a + 24, b + 4): s = self.lantern(j, lv("post", j), int(round(3 * self.who_.get("torch", 0) * float(np.clip(1.5 - np.hypot(x - a, y - b) / 46, 0, 1)))) if f is not None else 0); things.append((b, s, a, b, s.glow, False, 1.0, 1.0))
        for n, (s, hang, line) in enumerate(self.strings):
            mx = hang[len(hang) // 2][0]; s2 = Sheet(1, 1, 0, 0); s2.on, s2.rgb, s2.ox, s2.oy = s.on, s.rgb, s.ox + mx, s.oy; things.append((line, s2, mx, 0, None, False)); q = self.level(("string", n))
            for k, (a, b, c) in enumerate(hang): u = self.along_(n, k, len(hang)); s = self.paper(c, u); things.append((line + 0.2, s, a + 0.9 * np.sin(t * 1.1 + k * 0.7 + n), b, s.glow, False, 1.0, 0.55 + 0.45 * u))
        q = self.level(("glass", 0))
        for k, (a, b, c) in enumerate(self.eaves): s = self.paper(c, q); things.append((DOOR[1] + 2, s, a + 0.6 * np.sin(t + k), b, s.glow, False, 1.0, 0.55 + 0.45 * q))
        q = self.level(("hung", 0))
        for k, (a, b, long, c) in enumerate(self.hung): r = Sheet(1, long, 0, 0); r.on[:] = True; r.rgb[:] = np.array(R.WALNUT[2]); things.append((TREE[1] + 1, r, a, b, None, False)); s = self.paper(c, q); things.append((TREE[1] + 1.1, s, a + np.sin(t * 0.9 + k * 1.3), b + long, s.glow, False, 1.0, 0.55 + 0.45 * q))
        s = kept(("float", 0), lambda: G.float_light(0)); q = self.level(("hung", 0)); things.append((TABLE[1] + 0.6, s, TABLE[0] + 17, TABLE[1] - 21, s.glow, False, q, 1.0)) if q > 0 else None; lit = self.level(("boats", 0))
        for k, (a, b, c) in enumerate(self.boats):
            if lit > 0: a, b = self.boat(t, a, b, c); s = kept(("float", c), lambda c=c: G.float_light(c)); things.append((b + 1, s, a, b, s.glow, False, lit, 1.0))
        for k, (a, b, n) in enumerate(TEA):
            if sees(a - n * 8 - 4, b - 34, a + n * 8 + 4, b + 4): q = self.picked.get(k, 0); things.append((b, kept(("row", n, k % 2, q), lambda: G.tea_row(n, k % 2, q)), a, b, None, False))
        for k, (a, b) in enumerate(RING):
            if sees(a - 30, b - 60, a + 30, b + 10): r = self.ringing.get(k, 0.0); u = round(4 * (0.5 * np.sin(t * 1.2 + k) + r * np.sin(t * 16) * 2.4)) / 4.0; q = round(6 * max(min(1.0, 1.4 * abs(r)), 0.55 * (self.found > 0 or k in self.ringing))) / 6.0; s = kept(("bell", k, u, q), lambda: G.bell(k, u, q)); things.append((b, s, a - 4, b, s.glow, False, 1.0, 1.0))
        if self.found > 0: o = round(6 * self.lid) / 6.0; s = kept(("chest", o), lambda: G.chest(o)); u = float(ease(self.found)); z = int(24 * (1 - u)); s2 = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); s2.rgb[:], s2.on[:] = s.rgb, s.on; s2.on[max(0, s.oy - z):] = False; things.append((BELLS[1] + 6, s2, BELLS[0], BELLS[1] + 7 + z, s.glow if u >= 1 and s.glow is not None and s.glow.on.any() else None, False))
        for k, (a, b, s) in enumerate(self.low):
            if sees(a - 20, b - 40, a + 20, b + 4): push = 4.0 * np.clip(1.3 - np.hypot(a - x, (b - y) * 1.2) / 20, 0, 1) * (1 if a > x else -1) if f is not None else 0; things.append((b, leaning(s, push + 0.8 * np.sin(t * 1.0 + a * 0.04)), a, b, None, False))
        if sees(396, 690, 500, 744): u = round(3 * np.sin(t * 1.2)) / 3.0 * 1.4; things.append((734, kept(("hammock", u), lambda: G.hammock(84, u)), 448, 738, None, False))
        if sees(510, 360, 580, 444): u = round(2.6 * np.sin(t * 1.5) * 2) / 2.0; things.append((TREE[1] + 2, self.swing(u), TREE[0] - 96, TREE[1] + 14, None, False))
        ago = min((t - q for q in POURS if t >= q), default=9.0); tip = float(ease(ago / 0.35)) if ago < 0.95 else float(1 - ease((ago - 0.95) / 0.16)); tip += 0.10 * np.exp(-6 * max(0, ago - 1.11)) * np.sin((ago - 1.11) * 38) if ago > 1.11 else 0; self.pour = None
        if sees(SPOUT[0] - 40, SPOUT[1] - 50, SPOUT[0] + 40, SPOUT[1] + 6): u = round(12 * float(np.clip(tip, 0, 1))) / 12.0; b_ = kept(("spout", u), lambda: G.spout(u)); things.append((SPOUT[1], b_, *SPOUT, None, False)); self.pour = (SPOUT[0] + b_.mouth[0], SPOUT[1] + b_.mouth[1], ago)
        q = self.level(("altar", 0))
        if q > 0:
            s = kept("shrine lit", lambda: G.shrine(1.0)); things.append((SHRINE[1] + 0.1, s, *SHRINE, s.glow, False, q, 1.0)); k = int(t * 12) % 16
            for (dx, dy, tall) in ((-2, 0, 9), (2, 1, 8), (0, 1, 12)): s = kept(("flame", (k + 5 * dx) % 16, tall), lambda dx=dx, tall=tall: G.flame(((k + 5 * dx) % 16) / 16.0, tall)); things.append((ALTAR[1] + 0.2 + 0.01 * dy, s, ALTAR[0] + dx, ALTAR[1] - 19 + dy, s.glow, False, q, 1.0))
        self.bathers(t, things, soaks); self.beasts(t, things, dusk); self.aloft(t, things, dusk)
        if self.who_.get("party"): j = int(t * 6) % 60; i = int(t * 6) % 20; a, b = TABLE; things.append((b - 6, kept(("mat", j), lambda: T.old_man("mat", j / 6.0)), a - 46, b - 13, None, False)); things.append((b - 5, kept(("hazel", i), lambda: T.hazel(i / 6.0)), a + 47, b - 11, None, False))
        for (what, a, b) in self.who_.get("says", ()): s = kept(("bubble", what), lambda: G.bubble(what)); things.append((950, s, a, b + int(round(np.sin(t * 2.4))), s, False, 1.0, 0.94))
        if extra: extra(things)
        for q in self.uses:
            if q["a"] <= 0.02: continue
            r = kept(("rim", q["name"]), lambda q=q: rim(q["s"], q.get("only"), q.get("whole", False))); things.append((q["line"] + 0.15, r, q["x"], q["y"], r, False, q["a"] * (1.0 if q["down"] else 0.66 + 0.22 * np.sin(t * 5)), 1.0)); kx, ky = q["at"]
            if q["how"] == "E": s = kept(("key", q["down"]), lambda q=q: G.key_cap(q["down"])); things.append((960, s, kx, ky + (0 if q["down"] else int(round(np.sin(t * 3.4)))), s, False, min(1.0, 1.6 * q["a"]), 1.0))
        if self.points: x_, y_, d_ = self.points; s = kept(("pointer", d_), lambda: G.pointer(d_)); things.append((970, s, x_ + d_, y_ + d_, s, False, 1.0, 1.0))
        def air(v): self.air_(v, things)
        amb = np.array([0.30, 0.27, 0.28]) * (1 - dusk) + np.array([0.33, 0.33, 0.58]) * dusk; day = float(key(dusk, (0, 0.80), (1, 0.10))); levels = {k: self.level(w_) for k, w_ in enumerate(self.wake)}; lamps = [(x, y - 6, 4.6, WARM, 0.16 + 0.16 * dusk + 0.5 * self.who_.get("torch", 0))] if f is not None else []
        return self.picture(x0, y0, w, high, t, things, lamps, tuple(amb), day=day, levels=levels, paint=self.paint, air=air, bloom=0.30 + 0.14 * dusk)

    def beasts(self, t, things, dusk):
        """Those that live here and are not afraid: a cat, rabbits in the grass and by the carrots, a fawn under the trees, birds on the bridge, butterflies while it is light."""
        if self.who_.get("cat", "hearth") == "table": things.append((TABLE[1] + 8.5, C.cat("sleep", int(t * 0.9) % 2), TABLE[0] + 3, TABLE[1] + 9, None, False))
        for k, (a, b, fl) in enumerate(((520, 612, 0), (506, 622, 1), (560, 668, 0), (430, 690, 1), (1080, 700, 0), (1120, 420, 1), (98, 416, 0), (162, 444, 1))): s = creature("rabbit", "Side", 0); hop = abs(np.sin(t * 5 + k)) * 3 if (t * 0.30 + k * 0.37) % 2 < 0.21 else 0; things.append((b, C.flip(s) if fl else s, a, b - hop, None, True))
        things.append((646, creature("fawn", "Side", 0), 524, 646, None, True)); things.append((404, C.flip(creature("fawn", "Side", 1)), 878, 404, None, True))
        for k, (a, b) in enumerate(((BRIDGE[0] + 3, 512), (BRIDGE[0] + 3, 528))): things.append((b + 1, creature("bluebird", "Side", int(t * 1.3 + k * 0.6) % 2), a, b - 14, None, False))
        for k in range(9):
            if dusk > 0.45: break
            a = t * (0.45 + 0.15 * h(k, 1)) + k * 2.2; x, y = ((500, 480), (730, 520), (860, 650), (300, 480), (990, 360), (640, 690), (936, 700), (130, 400), (720, 360))[k]; x, y = x + np.cos(a) * 34, y + np.sin(a * 1.7) * 20; things.append((y + 14, creature("butterfly", "Side", int(t * 9 + k) % 2), x, y, None, False))

    def bathers(self, t, things, soaks):
        """Capybaras, up to their chins; and whoever joins them, (picture, x, y)."""
        bob = lambda k: int(round(0.8 * np.sin(t * 1.1 + k * 1.7))); R_ = []
        for k, (dx, dy, fruit, small) in enumerate(((-48, 6, True, False), (34, 0, False, False), (2, 27, True, True), (62, -26, True, False), (24, 26, False, True))): s = kept(("capy", fruit, small), lambda: G.capybara(fruit, small)); a, b = SPRING[0] + dx, SPRING[1] + dy; things.append((b, s, a, b + bob(k), None, False)); R_.append((a + (2 if not small else 1), b - 3, 19 if not small else 11, k * 0.3))
        if soaks: s, a, b = soaks if isinstance(soaks, tuple) else (soaks, *SOAK); things.append((b, s, a, b + bob(5), None, False)); R_.append((a, b, 9, 0.7))
        self.rings = R_

    def air_(self, v, things):
        t, dusk = v.t, self.dusk; X, Y = v.xx, v.yy
        before = v.out.copy()
        for k, (a, b, wd) in enumerate(((560, 520, 40), (690, 590, 44), (440, 470, 34), (840, 420, 36), (1010, 380, 42), (620, 730, 40), (240, 560, 34), (940, 690, 36), (490, 250, 30), (1040, 270, 38), (130, 420, 30))): shaft(v, a, b, wd, 250, (74, 58, 34), 0.62 * (1 - dusk), 0.40, k) if v.x0 - 180 < a < v.x0 + v.W + 60 and v.y0 - 40 < b < v.y0 + v.H + 260 and dusk < 0.98 else None
        shut = ~self.open_[v.q] & ~self.room[v.q] & (before.sum(2) < 150); v.out[shut] = before[shut]             # no beam is seen over the black of the rock
        # paper lanterns light the leaves they hang among
        def warm(a, b, rx, ry, q, tone, p, n): d = np.clip(1 - np.hypot((X - a) / rx, (Y - b) / ry), 0, 1) ** p * q; v.out += v.out * (np.array(tone)) * np.clip(1.25 - v.out.max(2, keepdims=True) / 210, 0, 1) * np.floor(d * n + 0.5)[..., None] / n
        q = self.level(("hung", 0))
        if q > 0:
            for (a, b, long, c) in self.hung: warm(a, b + long - 10, 52, 46, q, (0.57, 0.37, 0.19), 1.5, 9)
        for n, (s, hang, line) in enumerate(self.strings):
            for k, (a, b, c) in enumerate(hang):
                q = self.along_(n, k, len(hang))
                if q > 0 and v.x0 - 30 < a < v.x0 + v.W + 30 and v.y0 - 30 < b < v.y0 + v.H + 30: warm(a, b + 5, 26, 22, q, (0.66, 0.36, 0.15), 1.6, 8)
        # steam off the spring and the pots, smoke out of the stove's pipe
        def puff(x, y, up, seed, n, wide, rise, a0, tone=(236, 232, 240)):
            if not (v.x0 - wide - 20 < x < v.x0 + v.W + wide + 20 and v.y0 - 20 < y < v.y0 + v.H + up + 20): return
            for k in range(n):
                u = (t * rise + h(k, 1, seed)) % 1; a, b = x + (h(k, 2, seed) - 0.5) * wide + 5 * np.sin(u * 5 + k) * u, y - up * u; r = 2.5 + (4 + wide * 0.09) * u; d = np.hypot((X - a) / r, (Y - b) / (r * 0.8)) + 0.5 * (field(X + 40.0 * k, Y + 14 * t, 5, 3) - 0.5); m = d < 1; q = a0 * np.sin(np.pi * u) ** 0.8; v.out[m] = v.out[m] * (1 - q) + np.array(tone) * (0.94 - 0.24 * dusk) * q
        puff(SPRING[0] + 10, SPRING[1] + 8, 46, 5, 30, 170, 0.13, 0.15); puff(TABLE[0] + 18, TABLE[1] - 44, 16, 6, 4, 3, 0.26, 0.26); puff(HX + 187, HY + 102, 20, 7, 6, 3, 0.22, 0.30); puff(HX + 47, HY - 22, 44, 8, 9, 3, 0.12, 0.34); puff(HX + 40, HY + 6, 16, 9, 4, 5, 0.24, 0.24); puff(HX + 178, HY + 46, 12, 10, 3, 2, 0.3, 0.24); puff(STALL[0] - 2, STALL[1] - 20, 12, 11, 3, 2, 0.28, 0.22)
        for k in range(22):                                                                                       # dust in the sun that falls through the window onto the boards; embers over the hearth
            a, b = HX + 186 + 44 * h(k, 1, 61) + 5 * np.sin(t * 0.4 + k), HY + 18 + (52 * h(k, 2, 61) + 2.2 * t * (0.4 + h(k, 3, 61))) % 52; i, j = int(a) - v.x0, int(b) - v.y0
            if dusk < 0.5 and 0 <= i < v.W and 0 <= j < v.H: v.out[j, i] += np.array([90, 74, 40]) * max(0, np.sin(t * 0.9 + k * 2.1)) * (1 - 2 * dusk)
        for k in range(12):
            u = (t * 0.5 * (0.6 + 0.8 * h(k, 1, 62)) + h(k, 2, 62)) % 1; a, b = HX + 176 + 16 * (h(k, 3, 62) - 0.5) + 4 * np.sin(u * 7 + k), HY + 118 - 34 * u; i, j = int(a) - v.x0, int(b) - v.y0
            if 0 <= i < v.W and 0 <= j < v.H and u < 0.85: v.out[j, i] = v.out[j, i] * u + np.array([255, 170 - 70 * u, 70]) * (1 - u)
        if self.pour:                                                                                             # the thread of water that fills the bamboo, and what it pours
            a, b, ago = self.pour; ox, oy = SPOUT
            for (x, y0_, y1_, on_) in ((ox + 10, oy - 40, oy - (26 if ago > 1.1 or ago < 0.1 else 10), True), (int(a) + 1, int(b), oy - 10, 0.22 < ago < 1.0), (int(a), int(b), oy - 10, 0.28 < ago < 0.95), (int(a) + 2, int(b) + 1, oy - 11, 0.30 < ago < 0.85)):
                for y in range(y0_, y1_):
                    i, j = x - v.x0, y - v.y0
                    if on_ and 0 <= i < v.W and 0 <= j < v.H and (y * 3 + int(t * 60)) % 5: v.out[j, i] = v.out[j, i] * 0.35 + np.array([206, 236, 240]) * 0.65 * np.clip(v.light[j, i], 0.6, 1)
        for (a, b, T0, c) in self.sparks:                                                                         # a few sparks where something was just lit
            u = (t - T0) / 0.7
            if not 0 <= u < 1: continue
            for k in range(9):
                an, r = 6.28 * (k + h(k, 1, 5)) / 9, (6 + 12 * h(k, 2, 5)) * (1 - (1 - u) ** 2); i, j = int(round(a + np.cos(an) * r)) - v.x0, int(round(b + np.sin(an) * r * 0.8 - 9 * u)) - v.y0
                if 0 <= i < v.W and 0 <= j < v.H: v.out[j, i] = v.out[j, i] * u + np.asarray(c, F) * (1 - u)
        if self.fox_at: a, b, q = self.fox_at; d = np.clip(1 - np.hypot((X - a) / 62, (Y - b + 8) / 44), 0, 1) ** 1.6 * q; v.out += np.floor(d * 9 + 0.5)[..., None] / 9 * np.array([22, 40, 78])
        if self.wakes > 0:                                                                                        # the old tree is awake: light goes up out of the ground and its petals with it, and its crown breathes
            q = self.wakes; d = np.clip(1.15 - np.hypot((X - TREE[0]) / 165, (Y - TREE[1] + 88) / 104), 0, 1) ** 1.6; v.out += np.floor(d * 12 + 0.5)[..., None] / 12 * np.array([34, 11, 20]) * q * (0.85 + 0.15 * np.sin(t * 1.3)); motes(v, int(90 * q), 13, (TREE[0] - 220, TREE[1] - 190, TREE[0] + 220, TREE[1] + 100), (255, 226, 170), 30, 7, 1.0 * q, big=0.6)
            for k in range(150):                                                                                   # petals of light: they lift off the ground in long turns round the tree and go up through its boughs
                w = 0.6 + 0.7 * h(k, 1, 31); u = (t * 0.085 * w + h(k, 2, 31)) % 1; an = 6.28 * h(k, 3, 31) + u * 4.2; rr = (150 - 70 * u) * (0.35 + 0.65 * h(k, 4, 31)); a, b = TREE[0] + rr * np.cos(an), TREE[1] + 34 + 0.42 * rr * np.sin(an) - 250 * u ** 1.25; f = q * np.sin(np.pi * u) ** 0.6; i, j = int(round(a)) - v.x0, int(round(b)) - v.y0
                if not (2 < i < v.W - 4 and 2 < j < v.H - 4) or f < 0.1: continue
                c = np.array(((255, 190, 214), (255, 214, 224), (255, 232, 206))[k % 3], F); o = int(u * 50 + k) % 4; v.out[j, i] = v.out[j, i] * (1 - f) + c * f; e = (j + (o == 1), i + (o != 1)); v.out[e] = v.out[e] * (1 - f) + c * f * 0.96
                for dj, di in ((-1, 0), (1, 0), (0, -1), (0, 2)): v.out[j + dj, i + di] += c * 0.22 * f
        if dusk > 0.35:                                                                                           # fireflies, a few, once it is dark
            before = v.out.copy(); motes(v, 26, 6, (v.x0, v.y0, v.x0 + v.W, v.y0 + v.H), (250, 214, 110), 3, 10, 1.0 * ease((dusk - 0.35) / 0.5), big=0.35); shut = ~self.open_[v.q] & ~self.room[v.q] | self.built_[v.q]; v.out[shut] = before[shut]


def flake(c, k):
    """A petal in the air: flat, on its edge, aslant, or curled; its place is where it is."""
    q = (((0, 0, 1.0), (1, 0, 0.94)), ((0, 0, 0.97), (0, 1, 0.90)), ((0, 0, 1.0), (1, 1, 0.92)), ((0, 0, 1.0), (1, 0, 0.95), (0, 1, 0.88)))[k]; s = Sheet(2, 2, 0, 0)
    for a, b, f in q: s.on[b, a] = True; s.rgb[b, a] = PETAL[c] * f
    return s


def rim(s, only=None, whole=False):
    """A thin line of light round a thing (or round that part of it `only` says): this is what one is about to use."""
    H, W = s.on.shape; m = np.zeros((H + 2, W + 2), bool); m[1:-1, 1:-1] = s.on if only is None else s.on & only; all_ = np.zeros_like(m); all_[1:-1, 1:-1] = s.on; e = np.zeros_like(m)
    for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)): e |= shifted(m, dx, dy)
    o = Sheet(W + 2, H + 2, s.ox + 1, s.oy + 1); o.on[:] = e & ~m & (~all_ if whole else True); o.rgb[:] = hexc("#fff4d6"); return o


def only_(s, m): o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.rgb[:] = s.rgb; o.on[:] = s.on & m; return o


def home_shape(home, size):
    """What the house's walls cover on the picture."""
    m = np.zeros(size, bool)
    for (s, mid, foot, g, gi) in home.rows: a, b = np.nonzero(s.on); a, b = a - s.oy, b - s.ox + int(round(mid)); ok = (a >= 0) & (a < size[0]) & (b >= 0) & (b < size[1]); m[a[ok], b[ok]] = True
    return m


FRONT = figure(LOOKS[1], "front", None, None)


def at_rest(bath=False, who=1):
    """The explorer with eyes shut; in the bath with bare shoulders and a folded towel for a hat."""
    s = figure(LOOKS[who], "front", None, None); o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:], o.rgb[:] = s.on, s.rgb; skin, dark = np.array(hexc("#f6c391")), np.array(hexc("#2e1a2c")); q = o.on & (np.abs(o.rgb - dark).sum(2) < 3); q[:30] = False; q[31:] = False; o.rgb[q] = skin
    if bath:
        o.on[37:] = False; m = o.on.copy(); m[:33] = False; o.rgb[m] = skin; e = m & ~shifted(m, -1, 0); o.rgb[e] = hexc("#d99468"); o.on[34, [26, 37]] = False; o.rgb[36][o.on[36]] = hexc("#e4aa7c"); hair = [hexc("#c47a3a"), hexc("#874625")]
        for y in (26, 27, 28):
            for x in range(26, 38): o.rgb[y, x] = skin if y == 28 and 28 < x < 36 else hair[(x + y) % 3 > 0]
        t = C.towel(); a, b = 18, 27; w = t.on[:, :9]; o.rgb[a:a + 6, b:b + 9][w] = t.rgb[:, :9][w]; o.on[a:a + 6, b:b + 9] |= w; o.oy = 37
    return o


REST, BATH = at_rest(), at_rest(True)


# ------------------------------------------------------------------------------------------------------------ looking at it

PARTS = (("tree", (400, 300)), ("house", (32, 196)), ("inside", (96, 196)), ("yard", (20, 300)), ("tea", (80, 460)), ("pond", (724, 392)), ("spring", (780, 130)), ("gates", (250, 96)), ("way", (400, 620)), ("bells", (700, 600)))

if __name__ == "__main__":
    out = sys.argv[1]; p = Blushgrove(); what = sys.argv[2] if len(sys.argv) > 2 else "whole"
    if what == "whole":
        for n, d in (("day", 0.0), ("dusk", 1.0)): save(p.frame(4.0, (0, 0), (640, 570, None), d, p.W, p.H, sits=FRONT), os.path.join(out, "blush-whole-%s.png" % n), 2)
    if what == "parts":                                                                                          # the window of the game on each part of it, by day and by dusk
        for n, v in PARTS:
            if len(sys.argv) > 3 and n not in sys.argv[3:]: continue
            for m, d in (("day", 0.0), ("dusk", 1.0)): save(p.frame(4.0, v, (640, 700, FRONT), d, sits=REST, soaks=BATH), os.path.join(out, "blush-%s-%s.png" % (n, m)), 4)
