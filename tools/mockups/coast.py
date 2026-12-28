# The island's coast (the plan's first step, 26 December 2026; the owner: "Proceed with stage 1 step 1! Art we ALWAYS discuss. But before that you iterate, perfect and always make sure its looking detailed,
# quality and that almost 3d feel! look at approved game art more so than other references", and: "Make sure there some places are natural pathways, open areas, etc. as well!").
#
# A stretch of the island's edge on the game's own ground (stages/coast.layers): a green valley with a way worn down it, a bay of sand across its mouth, rock to both sides. The sea is the hidden beach's own
# (cove.py, decision 0130), and what is new is how far out it goes, in three waters a tile can be told as:
#
#   the shallows   clear over pale sand, some nine tiles out: feet go in to the shins, and what lies on the bed is plain;
#   the shelf      the sand's edge goes down and the water is deep and green: nobody walks here (planks, or a boat);
#   the deep       dark, with a long swell: where the world ends.
#
# Rock that stands in the sea is the game's own wall with the water at its foot: wet along its lowest pixels, foam where the waves meet it, its shade and its picture upside down on the water, stones under it.
#
#   python3 -I tools/mockups/stage_maps.py coast && tools/check.sh --plain StageShots && python3 -I tools/mockups/coast.py out-folder [look ...]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
from calm import leaning  # noqa: E402
import lively as V  # noqa: E402
from cove import CRAB, FOAM, bare, smooth_  # noqa: E402
import garden as G  # noqa: E402
import plants  # noqa: E402

F = np.float32
GRASS_BED = ramp("#06262e", "#0f3d3a", "#1c5f4a", "#3f9264", "#7cc47a")
FISH = [V.drawn(r, dict(a="#173f52", b="#2a6070", c="#a9e0d6")) for r in (["a..abb.", "baabbbc", "a..abb."], ["a.abb.", "babbbc"], ["a..ab.", "baabbc", "a..ab."])]
GULL = dict(a="#ffffff", b="#f2c23a", c="#b9c2cc", d="#2c2f3a", e="#e8873a", f="#dfe6ea")
GULLS = [V.drawn(r, GULL) for r in (["..aa.....", ".aaaab...", ".aaa.....", ".faaa....", "cccccaa..", "fccccccdd", ".faaac...", "..e.e...."], [".aa......", "aaaab....", ".aaa.....", ".caaa....", "ccccca...", "fcccccdd.", ".faaa....", "..e.e...."])]
DRIFT = ramp("#5e524c", "#7d6f64", "#9c8d7d", "#b9aa96", "#d3c6ae", "#e9dfc9", "#f7f0de")


def driftwood(seed=0):
    """A trunk the sea brought: one skin (solid.py), bleached, lying on its side with what is left of its roots at one end and the stub of a bough."""
    import solid as So
    trunk = [(-23, -5.0, 3.6, 3.4), (-6, -4.6, 3.2, 3.0), (12, -5.2, 2.9, 2.6), (24, -4.6, 2.6, 1.9)]
    roots = [[(-23, -5, 3.6, 2.6), (-27, -8.5, 6.5, 1.4), (-30, -10, 8.5, 0.7)], [(-23, -5, 3.6, 2.4), (-28, -3.5, 2.4, 1.3), (-32, -2.2, 1.0, 0.7)], [(-23, -5, 3.8, 2.4), (-26.5, -5.5, 8.5, 1.3), (-27.5, -6, 12, 0.6)], [(-23, -5, 3.0, 2.2), (-27, -1.8, 4.2, 1.1), (-29, 0.2, 5.6, 0.6)]]
    bough = [(4, -5, 4.0, 1.9), (8, -7.5, 8.5, 1.3), (10, -8.5, 12.5, 0.8)]
    def skin(x, y, z):
        q = (x, y, z); d = So.limbs(q, trunk, 1.5)
        for r in roots: d = So.join(d, So.limbs(q, r, 1.0), 1.6)
        return So.join(d, So.limbs(q, bough, 1.0), 1.4)
    def grain(x, y, z, n): g = field(x * 0.22 + 40 + seed, (y - z) * 1.7 + 60, 1.6, 7 + seed); return 0.2 + np.where(g > 0.68, 0.7, 0) - np.where(g < 0.30, 0.9, 0) - 1.2 * (np.abs(field(x * 0.5 + 9, (y - z) * 0.5 + 9, 5.0, 3) - 0.5) < 0.03)
    return So.seen(skin, 70, 14, 5, 17, DRIFT, grain, base=1.15, sun=2.9, fill=1.5, close=1.1)

# Three waters to choose between: the tones from the shore out (the first nine are the hidden beach's), how far out the shallows and the shelf go in tiles, how tall the surf is and from how far its lines of foam come in.
LOOKS = {
    1: dict(name="Clear lagoon", says="calm and very clear: pale sand far out, a small surf", sea=ramp("#c2ecdc", "#9be2d2", "#73d5ca", "#52c4c3", "#38aab5", "#2a91a7", "#217997", "#1b6486", "#185375", "#144364", "#103453", "#0d2844"),
            wide=9.0, shelf=17.5, surf=(15.0, 8.0), roll=62, trains=((0.0, 0), (0.52, 7)), breaks=0.60, swell=0.55, caps=0.0, clear=0.66, cloud=0.64, weed=0.655, bed=(0.96, 0.99, 1.0), crest=1.0, wake=12),
    2: dict(name="Rolling surf", says="a livelier, bluer sea: lines of breakers come in, whitecaps farther out", sea=ramp("#bfe9e2", "#93dadb", "#67c6d4", "#45afc9", "#3096bd", "#267eae", "#1f689d", "#1a568b", "#174779", "#133966", "#102c54", "#0d2143"),
            wide=7.0, shelf=15.5, surf=(23.0, 14.0), roll=150, trains=((0.0, 0), (0.34, 7), (0.68, 13)), breaks=0.47, swell=1.0, caps=1.0, clear=0.58, cloud=0.60, weed=0.70, bed=(0.94, 0.98, 1.0), crest=1.9, wake=24),
    3: dict(name="Green northern sea", says="cooler and deeper in tone: kelp, less of the bed seen, a grey day", sea=ramp("#cfe8d6", "#a8d8c0", "#7dc5a8", "#56ae94", "#3d9784", "#2e8074", "#246a65", "#1d5756", "#174648", "#12383b", "#0e2c30", "#0b2226"),
            wide=7.5, shelf=16.0, surf=(18.0, 11.0), roll=96, trains=((0.0, 0), (0.52, 7)), breaks=0.54, swell=0.8, caps=0.4, clear=0.56, cloud=0.58, weed=0.60, bed=(0.90, 0.97, 0.98), crest=1.2, wake=14),
}
# The owner, 27 December 2026, of the three: "mix between clear lagoon and rolling surf". So the home water is as clear as the first and as wide, a shade bluer in the deep, and lines of breakers come in over it, fewer and lower than the second's.
LOOKS[4] = dict(LOOKS[1], name="The home water", says="the lagoon's clear shallows, and lines of surf coming in over them", sea=[(np.asarray(a, F) + np.asarray(b, F)) / 2 for a, b in zip(LOOKS[1]["sea"], LOOKS[2]["sea"])],
                wide=8.5, shelf=16.5, surf=(19.0, 11.0), roll=118, trains=((0.0, 0), (0.50, 7)), breaks=0.52, swell=0.8, caps=0.5, clear=0.64, cloud=0.62, weed=0.67, crest=1.5, wake=18)


def sea_chest():
    """A chest the sea brought, or somebody hid: old wood bound in iron, a brass lock, its lid round (after the tea room's, tearoom.chest)."""
    from block import Vox, wood
    from folk import BRASS, IRON, WALNUT
    v = Vox(30, 20, 18); v.add(v.box(-10, 10, -11, 0, 0, 6.4), WALNUT, tone=0.1, tex=wood("x", 4, 3)); lid = 7.2 + 4.2 * np.sqrt(np.clip(1 - ((v.Y + 5.5) / 6.2) ** 2, 0, 1))
    v.add((np.abs(v.X) < 10.5) & (v.Y > -11.5) & (v.Y < 0.5) & (v.Z > 6.4) & (v.Z < lid), WALNUT, soft=1.0, tone=0.5, tex=wood("x", 4, 5))
    for x in (-8, 6): v.add((v.X > x) & (v.X < x + 2) & (v.Y > -12) & (v.Y < 0.8) & (v.Z < lid + 0.6), IRON, tone=0.9)
    v.add(v.box(-1.6, 1.6, 0, 1.4, 4.6, 8.2), BRASS, tone=0.8); return v.sheet()


def cask():
    """A cask washed up, on its side in the sand with its head toward us: staves, two hoops, the round of its head."""
    from block import Vox
    from folk import HONEY, IRON, WALNUT
    v = Vox(26, 24, 16); r = np.hypot(v.X, v.Z - 5.6); body = (r < 5.9 + 0.7 * np.sin((v.Y + 15) / 12.5 * np.pi)) & (v.Y > -15) & (v.Y < -2.5) & (v.Z > 0)
    v.add(body, HONEY, soft=1.0, tone=-0.1, tex=lambda x, y, z, top: np.where(np.mod(np.arctan2(z - 5.6, x) * 4.4 + 20, 1) < 0.22, -1.0, 0))
    for y in (-13.2, -6.4): v.add((r < 6.5) & (v.Y > y) & (v.Y < y + 1.7) & (v.Z > 0), IRON, tone=0.9)
    v.add((r < 4.9) & (v.Y >= -2.5) & (v.Y < -1.7) & (v.Z > 0), WALNUT, tone=1.2, tex=lambda x, y, z, top: np.where(np.mod(x + 40, 2.4) < 0.6, -0.9, 0)); return v.sheet()


BOTTLE = [V.drawn(r, dict(a="#d8fff0", b="#7fd6b8", c="#3f9a84", d="#f3e6c2", e="#8a5a3a", f="#235a50")) for r in (["..e.....", ".bbbbbc.", "abdddbcf", ".cccccf."],)]


def stood_in(s, sunk):
    """Somebody in water to the shins: two pictures, what is over the water and what is under it."""
    over, under = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy), Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); cut = s.oy - sunk
    over.on[:cut], over.rgb[:cut] = s.on[:cut], s.rgb[:cut]; under.on[cut:], under.rgb[cut:] = s.on[cut:], s.rgb[cut:] * np.array([0.55, 0.80, 0.84]) + np.array([10, 34, 38]); return over, under


# Rocks of the owner's own kind (garden.stone), in groups: a great one, smaller ones against it. (x, y, seed, half as wide, how high); the first lot stand in the sea.
IN_SEA = [(246, 612, 4, 13, 10), (266, 620, 2, 6, 5), (232, 624, 13, 5, 4),
          (966, 704, 7, 17, 26), (984, 714, 10, 15, 16), (954, 720, 40, 10, 11), (1004, 724, 1, 8, 7), (1030, 702, 16, 8, 9), (912, 746, 19, 13, 19), (924, 754, 52, 10, 9), (942, 764, 5, 6, 5),
          (144, 766, 22, 15, 20), (160, 776, 55, 11, 9), (176, 784, 8, 6, 5),
          (1098, 664, 25, 11, 9), (1116, 672, 3, 5, 4), (1206, 668, 28, 9, 8), (1296, 690, 31, 12, 12), (1312, 700, 6, 5, 4),
          (1158, 598, 11, 5, 4), (604, 664, 34, 8, 6), (618, 670, 9, 4, 3), (786, 596, 37, 6, 5)]
ON_SAND = [(172, 544, 40, 10, 8), (190, 552, 14, 5, 4), (994, 514, 43, 9, 8), (978, 524, 17, 4, 3), (474, 500, 46, 6, 5), (1128, 468, 49, 7, 6), (1224, 500, 20, 5, 4)]


class Coast(Place):
    T = 6.6

    def __init__(self, look=1):
        super().__init__("coast"); L = self.L = LOOKS[look]; X, Y = self.xx.astype(F), self.yy.astype(F); img = self.img; tw, th = self.tw, self.th
        rock = self.area(self.at_("e")); wall = rock | shifted(rock, 0, -8)                                                        # a wall's picture is its own tile and half the tile north of it
        self.rock, self.wall = rock, wall
        green = img[..., 1] > img[..., 0] * 1.02; sandy = self.area(self.at_("-")) & ~wall & ~green; self.sandy = sandy; self.stone[:] = ~green
        # the sea, by the tile: whose tile a pixel is, and how far in or out it lies
        ty, tx = np.mgrid[0:th, 0:tw]; open_t = V.whole(self.line((tx * 16 + 8).astype(F), (ty * 16 + 8).astype(F)) > 0); S = V.tiled(open_t, X, Y, 5).astype(F); self.S = S
        off = cv2.resize(S, (tw, th), interpolation=cv2.INTER_AREA) / 16                                                              # how many tiles out a tile lies
        shelf_t = V.whole(off > L["wide"] + 2.6 * (field(tx * 1.0, ty * 1.0, 5.0, 41) - 0.5) + 1.5 * np.sin(tx / 6.0), 2); deep_t = V.whole(off > L["shelf"] + 2.4 * (field(tx * 1.0, ty * 1.0, 7.0, 42) - 0.5), 2)
        D1, D2 = V.tiled(shelf_t, X, Y, 7).astype(F), V.tiled(deep_t, X, Y, 9, 2.0).astype(F); self.D1, self.D2 = D1, D2; self.shelf_t, self.deep_t, self.open_t = shelf_t, deep_t, open_t
        self.sea = ~wall & (self.area(self.at_("-")) | (S > 0)) & ~(green & (S < 4)) & (S > -34)
        # how deep it is, for its tone and for how much of its bed is seen: the shallows hardly at all, then the sand's edge goes down in two steps
        bar = smooth_(0.56, 0.74, field(X * 0.45, Y * 1.5, 34, 51)) * np.clip(S / 60, 0, 1); self.bar = bar; e = D1 + 3.0 * (field(X, Y, 9, 33) - 0.5); self.edge = e
        shal = 0.02 + 0.24 * np.clip(S / (L["wide"] * 16), 0, 1) ** 0.9 - 0.07 * bar
        e2 = D2 + 4.0 * (field(X, Y, 11, 34) - 0.5); deep = np.where(e2 < 0, 0.60, np.where(e2 < 6, 0.68, np.where(e2 < 14, 0.76, 0.84)))         # each water one tone, its edge going down in two steps as the sand's does
        self.depth = np.where(e < 0, shal, np.where(e < 5, 0.36, np.where(e < 12, 0.46, deep))).astype(F)
        # where the world ends the deep goes dark, three tiles of water kinds one after another: each a tile's own, its edge following the tiles as every shore here does
        rows_out = th - 1 - ty + 1.3 * np.sin(tx / 5.0) + 2.2 * (field(tx * 1.0, ty * 1.0, 6.0, 43) - 0.5); self.dark_t = [V.whole(rows_out < k, 2) for k in (9.5, 6.3, 3.0)]
        self.end = (sum((V.tiled(t_, X, Y, 60 + i, 1.6) + 3.0 * (field(X, Y, 9, 64 + i) - 0.5) > 0).astype(F) for i, t_ in enumerate(self.dark_t)) / 3.0).astype(F)
        # the way's end: its earth runs out into the sand
        for (x, y) in [q for q in self.at_("Z") if self.at(q[0], q[1] + 1) == "-"]:
            a = (slice((y + 1) * 16, (y + 2) * 16 + 6), slice(x * 16 - 3, x * 16 + 19)); d = (Y[a] - (y + 1) * 16) / 22 + np.abs(X[a] - x * 16 - 8) / 40; keep = (field(X[a], Y[a], 5, 88) * 0.6 + specks(self.xx[a], self.yy[a], 89) * 0.4 > 0.22 + 0.62 * d) & sandy[a]; img[a][keep] = self.earth[a][keep]
        # the beach: shade under the rock, and what lies about
        up = (shifted(rock, 0, 7) | shifted(rock, 3, 3)) & sandy; img[up] *= np.array([0.80, 0.76, 0.80], F)
        dry = sandy & (S < -18); tide = np.abs(S + 21 + 7 * np.sin(X / 23) + 4 * np.sin(X / 9.0)) < 2.5; near_rock = cv2.dilate(rock.astype(np.uint8), np.ones((70, 70), np.uint8)) > 0
        V.strew(img, dry, V.STONE, 70, 3, near=near_rock); V.strew(img, dry, V.STONE[1:] + V.SHELLS[:3], 40, 5); V.strew(img, dry, V.DRIFT, 16, 11, 40); V.strew(img, sandy, V.WEED + V.WEED + V.SHELLS, 90, 7, 10, near=tide)
        # the bed: sand that goes on under the water, weed in a few dark beds that lean, shells, stones and stars; stones at the foot of what stands in it; and on the shelf darker ground with rock on it
        bed = V.sand(X, Y * 1.1, 4) * np.array(L["bed"], F); weed = field(X * 0.8, Y * 1.5, 44, 14) * 0.8 + field(X, Y * 1.3, 12, 15) * 0.2
        meadow = (weed > L["weed"]) & (S > 46) & (e < -10); blade = meadow & ((specks(self.xx // 2 + np.round(2 * np.sin(self.yy / 3.0)).astype(int), self.yy // 5, 8) > 0.16) | (weed > 0.70))
        bed[blade] = V.pick(GRASS_BED, 1.2 + 3.2 * (specks(self.xx // 2 + np.round(2 * np.sin(self.yy / 3.0)).astype(int), self.yy // 5, 9) - 0.5) + 1.5 * (self.yy % 5 < 2) - 1.2 * (shifted(meadow, 0, -3) & ~shifted(meadow, 0, 3)))[blade]; self.meadow = blade
        V.strew(bed, (S > 10) & (e < -4) & ~blade & ~wall, V.SHELLS + V.STONE + V.SHELLS[3:], 150, 21, 13)
        solid = wall.copy(); self.shade_a = np.zeros((self.H, self.W), F); wet_rocks = []
        for k, (x, y, seed, r, high) in enumerate(IN_SEA + ON_SAND):
            dry_ = k >= len(IN_SEA); st = G.stone(seed, r, high, wet=0.0 if dry_ else 0.9)
            if dry_: self.put(st, x / 16, y / 16); continue
            self.put(st, x / 16, y / 16, shade=False); wet_rocks.append((st, x, y)); solid |= ((X - x) / (r - 0.5)) ** 2 + ((Y - y + r * 0.34) / (r * 0.44)) ** 2 < 1
            al = cast(st); a, b = x - st.ox, y - st.oy; a0, b0, a1, b1 = max(0, a), max(0, b), min(self.W, a + al.shape[1]), min(self.H, b + al.shape[0]); self.shade_a[b0:b1, a0:a1] = np.maximum(self.shade_a[b0:b1, a0:a1], al[b0 - b:b1 - b, a0 - a:a1 - a])
        for k, (seed, r, high, up_) in enumerate(((61, 6.5, 5, 0), (64, 5, 4, 5), (67, 3.6, 3.2, 9), (70, 2.4, 2.4, 12))): self.put(G.stone(seed, r, high), 1150 / 16, (506 - up_) / 16, line=506 + k, shade=(k == 0))   # a cairn: somebody was here
        self.put(sea_chest(), 1186 / 16, 512 / 16); self.put(cask(), 228 / 16, 538 / 16); V.lay(img, BOTTLE[0], 414, 546)                                    # what there is to find: a chest where only the sea leads, a cask and a bottle it brought
        near = cv2.distanceTransform((~solid).astype(np.uint8), cv2.DIST_L2, 3).astype(F); self.near_wall = near; self.solid = solid; self.wet_rocks = wet_rocks
        self.near_rock = cv2.distanceTransform((~(solid & ~wall)).astype(np.uint8), cv2.DIST_L2, 3).astype(F)
        reef = field(X, Y * 1.2, 26, 61) * 0.6 + field(X, Y * 1.2, 8, 62) * 0.4; stones = ((reef > 0.47 + 0.02 * near) & (near < 20)) | ((reef > 0.64) & (e > 14) & (e < 70))
        bed[e > 0] = (bed[e > 0] * np.array([0.60, 0.72, 0.80], F))
        lit = stones & shifted(stones, 2, 2); bed[stones] = np.array([96, 116, 112], F); bed[lit] = np.array([58, 74, 82], F); low = stones & ~shifted(stones, -2, -2); bed[low] = np.array([38, 50, 62], F)
        lip = (e > -5) & (e <= 0); bed[lip] = np.minimum(255, bed[lip] * 1.08); self.bed = bed
        img[self.sea & (S > 0)] = bed[self.sea & (S > 0)]
        # rock in the water: wet along its foot, and its picture upside down below it
        foot = rock & ~shifted(rock, 0, -1) & shifted(S > 0, 0, -1); mirror = V.Mirror((self.H, self.W))
        for k in range(1, 4): q = shifted(foot, 0, -(k - 1)); img[q] *= np.array([0.62, 0.66, 0.74], F) if k < 3 else np.array([0.80, 0.83, 0.88], F)
        base = img.copy()
        for k in range(1, 22): q = shifted(foot, 0, k) & ~wall; src = np.roll(base, 2 * k - 1, axis=0); mirror.a[q, :3] = src[q]; mirror.a[q, 3] = 0.85 * (1 - k / 22) ** 0.8
        own = V.Mirror((self.H, self.W)).still([(st, x, y - 2) for st, x, y in wet_rocks]).a; far_ = np.clip(1 - cv2.distanceTransform((~(solid & ~wall)).astype(np.uint8), cv2.DIST_L2, 3) / 11.0, 0, 1); own[..., 3] *= 0.75 * far_; q = own[..., 3] > mirror.a[..., 3]; mirror.a[q] = own[q]   # a rock's own picture in the water: near its foot only
        self.mirror = mirror; self.cast = (shifted(wall, 5, 6) | shifted(wall, 9, 3)) & ~wall
        # what grows on the sand stands in groups, with empty sand between them; and the trunk the sea brought is the game's own log, bleached
        self.plants = []
        for (x, y, names, n, k) in ((300, 452, (("agave", 3), ("dry", 3)), 3, 1), (566, 404, (("tuft", 3), ("fan", 3)), 3, 2), (742, 452, (("dry", 3), ("stalk", 2), ("agave", 3)), 4, 3), (930, 478, (("tuft", 3), ("dry", 3)), 3, 4), (196, 488, (("fan", 3), ("tuft", 3)), 3, 5), (1176, 452, (("agave", 3), ("dry", 3)), 3, 6)):
            for (a, b, st, _) in V.group(self, x, y, names, n, k, 20):
                if sandy[int(b), int(a)] or green[int(b), int(a)]: self.plants.append((a, b, st)); V.under(img, st, a, b)
        self.items = [i for i in self.items if not (i[4] == 31 * 16 and i[3] in (42 * 16 + 8, 43 * 16 + 8))]; self.put(driftwood(), 700 / 16, 506 / 16)
        # the light of an open coast: the day almost everywhere, and the shade of a cloud here and there; in the cave, what grows there
        k = V.pools(X, Y, 12, 190, L["cloud"] - 0.12, 1.09); tint = k[..., None] * np.array([1.05, 1.0, 0.93], F) + (1 - k[..., None]) * np.array([0.0, 0.04, 0.12], F)
        self.day = np.repeat(np.clip(cv2.GaussianBlur(self.day, (0, 0), 5).mean(2, keepdims=True) * 1.25, 0.25, 1), 3, 2) * tint; self.day = np.maximum(self.day, cv2.GaussianBlur((S > 0).astype(F), (0, 0), 6)[..., None] * tint); self.rays[:] = 0
        cave = self.area(self.at_("j")) & ~wall; spill = cv2.GaussianBlur(self.day.mean(2), (0, 0), 15) * 0.85; self.day[cave] = np.maximum(self.day[cave], (spill[..., None] * np.array([1.0, 0.98, 0.9], F))[cave])
        for (x, y) in ((7, 21), (10, 24), (14, 26), (6, 24)): self.light(x * 16 + 8, y * 16 + 10, 5.0, (0.34, 0.86, 0.72), 1.25)
        self.swell, self.chop, self.long = V.Sea(44, (0.10, -1.0), 3, 20, 0.42), V.Sea(17, None, 5, 20, 0.5), V.Sea(84, (0.25, -1.0), 9, 16, 0.40)
        cells = np.random.default_rng(5).random((26 * 26, 2)) * 256; g = np.mgrid[0:256, 0:256].transpose(1, 2, 0).reshape(-1, 1, 2).astype(F); d = np.abs(g - cells[None, :340].astype(F)); d = np.minimum(d, 256 - d); d = np.sort(np.hypot(d[..., 0] * 1.5, d[..., 1]), 1); self.lace = (d[:, 1] - d[:, 0]).reshape(256, 256).astype(F)
        self.still()

    @staticmethod
    def line(X, Y):
        """Above 0 in the sea: the bay's water comes farthest in at its middle."""
        x = X / 16; return Y - 16 * (35.4 - 3.0 * np.exp(-((x - 38) / 17.0) ** 2) + 1.0 * np.sin(x / 7.0 + 1) + 0.5 * np.sin(x / 2.9))

    def reach(self, t, X):
        """How far up the sand the water stands along the shore, and how long since it was at its highest: a wave comes up in two seconds, and runs back in four (cove.py)."""
        out, age = None, None
        for (off, tall, seed) in ((0.0, self.L["surf"][0], 0), (0.52, self.L["surf"][1], 7)):
            p = t / self.T + off + 0.10 * np.sin(X / 120 + seed) + 0.05 * np.sin(X / 47 + 2 + seed); n = np.floor(p); u = p - n
            a = tall * (0.72 + 0.34 * np.sin(X / 58 + n * 2.1 + seed) * np.sin(X / 143 + n)); r = np.where(u < 0.32, np.sin(u / 0.32 * np.pi / 2), 0.5 + 0.5 * np.cos((u - 0.32) / 0.68 * np.pi)) * a - 3
            if out is None: out, age = r, u
            else: q = r > out; out, age = np.where(q, r, out), np.where(q, u, age)
        return out, age

    def water(self, v, m, bed, t, mirror):
        """
        The sea over a window (after lively.water): what lies under it bent by whole pixels and seen less the deeper it is, a net of light on the bed of the shallows, its tone by its depth in steps, its slopes light and dark,
        thin lines where a wave's side turns to the light, and what stands in it upside down.
        """
        L = self.L; S, D1, D2, depth = self.S[v.q], self.edge[v.q], self.D2[v.q], self.depth[v.q]; H, W = m.shape; yy, xx = np.mgrid[0:H, 0:W]; X, Y = v.xx, v.yy
        out_, far_ = smooth_(-10, 40, D1), smooth_(-10, 50, D2); lee = np.clip(self.near_wall[v.q] / 26, 0.45, 1); near = np.clip((S + 10) / 60, 0.25, 1) * lee
        a, b = self.chop.slopes(t, v.x0, v.y0, W, H); gs = self.swell.slopes(t, v.x0, v.y0, W, H); gl = [cv2.resize(g_, (W + 2, H), interpolation=cv2.INTER_LINEAR)[:, v.x0 % 2:v.x0 % 2 + W] for g_ in self.long.slopes(t * 0.8, v.x0 // 2, v.y0, W // 2 + 2, H)]; k = L["swell"] * (out_ * 0.5 + far_ * 0.9)
        gx, gy = ((0.45 * a + 0.55 * gs[0]) * (1 - 0.35 * far_) + k * gl[0]) * near, ((0.45 * b + 0.75 * gs[1]) * (1 - 0.35 * far_) + k * 1.3 * gl[1]) * near
        i, j = np.clip(yy + np.round(gy * 1.6).astype(int), 0, H - 1), np.clip(xx + np.round(gx * 1.6).astype(int), 0, W - 1); ok = m[i, j]; under = np.where(ok[..., None], bed[i, j], bed)
        net = self.lace[np.round(Y * 1.15 + 2.4 * np.sin(t * 0.9 + X / 19.0) + 2.5 * gy).astype(int) % 256, np.round(X * 0.9 + 3.0 * np.sin(t * 0.7 + Y / 23.0) + 2.5 * gx).astype(int) % 256]
        q = (net < 0.8) & (D1 < -3) & (S > 5) & ~self.meadow[v.q]; under = np.where(q[..., None], np.minimum(255, under * 1.06 + np.array([26, 30, 18], F) * np.clip(S / 30, 0, 1)[..., None]), under)
        tints = L["sea"]; n = len(tints) - 1; tone = V.pick(tints, np.clip(depth + 0.016 * gy * (1 - far_) + 0.022 * gl[1] * far_, 0, 1) * n)
        see = np.clip(L["clear"] - 0.80 * depth, 0.06, 0.66) + 0.26 * np.clip(1 - S / 14, 0, 1); see = np.floor(see * 12) / 12
        wash = 1 - np.clip(depth * 2.2, 0, 1)[..., None] * np.array([0.34, 0.06, 0.0], F)
        body = under * see[..., None] * wash * (0.42 + 0.58 * tone / 255 * 1.3) + tone * (1 - see[..., None])
        g, lean = V.glints(gx, gy, 1.15)
        body *= (1 + (1 - 0.7 * far_) * np.where(lean < -1.1, -0.10, np.where(lean > 0.75, 0.06, 0.0)))[..., None]; long_ = -(0.35 * gl[0] + 0.9 * gl[1])
        body *= (1 + (0.35 * out_ + 0.65 * far_) * (np.where(long_ < -0.75, -0.13, 0.0) + np.where(long_ > 0.80, 0.08, 0.0)))[..., None]   # out on the deep the swell is seen in its own long shade
        if mirror is not None:
            i, j = np.clip(yy + np.round(gy * 2.0).astype(int), 0, H - 1), np.clip(xx + np.round(gx * 1.8 + 0.8 * np.sin((yy + v.y0) * 0.55 + t * 1.7) * np.clip(depth * 2, 0, 1)).astype(int), 0, W - 1); c = mirror[i, j]
            k = c[..., 3] * 0.62 * np.where(np.abs(lean) > 1.7, 0.35, 1.0); body = body * (1 - k[..., None]) + (c[..., :3] * np.array([0.66, 0.84, 0.88]) + np.array([4, 16, 20])) * k[..., None]
        end = self.end[v.q]; body *= (1 - (0.30 if getattr(self, "misty", False) else 0.84) * end ** 0.8)[..., None]; v.img[m] = body[m]
        for k in (1, 2): q = m & (g >= k) & (end < 0.30 + 0.5 * specks(xx, yy, 5)); v.img[q] = v.img[q] * 0.30 + np.array([176, 226, 214], F) * 0.70 if k == 1 else np.array([246, 255, 246], F); v.glow[q] = np.maximum(v.glow[q], 0.12 * k)
        if L["caps"]:                                                                                            # whitecaps where the long swell is steepest: a short white line, and a lace of foam behind it
            cap = (long_ > 1.75 - 0.25 * L["caps"]) & (far_ + out_ > 0.6) & (field(X * 1.0 + 11 * t, Y * 2.0, 26, 91) > 0.50) & (end < 0.5); top = cap & ~np.roll(cap, -1, 0)
            lace_ = cap & ~np.roll(cap, -5, 0) & (self.lace[np.round(Y + 3 * gy).astype(int) % 256, np.round(X + 3 * gx).astype(int) % 256] < 1.9); v.img[m & lace_] = v.img[m & lace_] * 0.35 + FOAM[0] * 0.65; v.img[m & top] = FOAM[1]; v.glow[m & top] = 0.12
        return gx, gy

    def paint(self, v):
        t = v.t; X, Y, S = v.xx, v.yy, self.S[v.q]; floor = self.sea[v.q]; line = X[0].astype(F); R, age = self.reach(t, line); up = -S; L = self.L
        most = np.max([self.reach(t - a, line)[0] - 0.8 * a for a in np.arange(0, 6.6, 0.33)], axis=0); most = cv2.GaussianBlur(most.astype(F)[None], (0, 0), 5)[0]                       # wet as far as it has lately been, and drying from the top
        sand_ = floor & (up > 0); wet = sand_ & (up < most + 2 + 1.5 * np.sin(X / 5.0)); v.img[wet] *= np.array([0.70, 0.70, 0.76]); sheen = wet & (up < R + 12) & (up > R)
        g = cv2.GaussianBlur((np.clip((age - 0.30) * 5, 0, 1) * np.clip((1.0 - age) * 6, 0, 1)).astype(F)[None], (0, 0), 14)[0][None, :, None] * np.ones((v.H, 1, 1)); v.img[sheen] = (v.img * (1 - 0.14 * g) + np.array([26, 36, 40]) * g)[sheen]
        for (a, b, r) in getattr(self, "feet", ()): m = ((X - a) / r) ** 2 + ((Y - b) / (r * 0.42)) ** 2 < 1; v.img[m] *= np.array([0.60, 0.54, 0.60])
        over = floor & (up < R); bed = np.where((S > 0)[..., None], self.bed[v.q], v.img)
        self.water(v, over, bed, t, self.mirror.with_(v.q, v.x0, v.y0, getattr(self, "shown", ())))
        shade = over & self.cast[v.q]; v.img[shade] *= np.array([0.74, 0.78, 0.84])                                # what stands in it shades it
        a_ = self.shade_a[v.q][..., None] * over[..., None] * 0.62; v.img[:] = v.img * (1 - a_) + np.array([18, 52, 78], F) * a_
        for (a, b, k) in getattr(self, "wades", ()):                                                              # rings round the shins of whoever wades, going out
            d = np.hypot(X - a, (Y - b) * 1.9)
            for j in range(3): r = 5.5 + ((t * 5.0 + j * 4.3 + k) % 13.0); m = over & (np.abs(d - r) < 0.6) & (field(X * 1.0 + j * 9, Y * 1.0, 5, 80 + j) > 0.22 + 0.022 * r); v.img[m] = v.img[m] * 0.35 + np.array([240, 255, 248], F) * 0.65
        # foam: a bright lip where it runs up, a lace behind it that opens and is gone, and lines of it that come in from farther out (cove.py)
        roll = Y + (R * 0.7)[None, :]; a, b = field(X * 1.0, roll, 9, 21) - 0.5, field(X * 1.0, roll, 9, 22) - 0.5; lace = self.lace[np.round(roll + 13 * a).astype(int) % 256, np.round(X + 15 * b).astype(int) % 256] + 9 * smooth_(0.50, 0.36, field(X * 1.0, roll * 1.8, 21, 23)); back = R - up; rising = (age < 0.36)
        v.img[over & (back < 9) & (back >= 0)] = (v.img * 0.72 + np.array([188, 226, 212]) * 0.28)[over & (back < 9) & (back >= 0)]
        thin = 2.0 * np.clip(1 - back / 20, 0, 1) * np.clip(1.25 - age * 1.15, 0, 1); m = over & (back > 1) & (lace < thin); v.img[m] = v.img[m] * 0.15 + FOAM[0] * 0.85
        n = field(X * 1.0, Y * 0.4 + t * 2, 9, 3); m = over & (back < np.where(rising, 1.0 + 2.0 * n, 0.9)) & (rising | (n > 0.34)); v.img[m] = FOAM[1]; v.glow[m] = 0.15
        m = floor & (up > R) & (up < R + 1.5) & rising; v.img[m] *= 0.80
        for (off, k_) in L["trains"]:
            p = t / self.T + off + 0.10 * np.sin(line / 120 + k_) + 0.05 * np.sin(line / 47 + 2 + k_); u = p - np.floor(p); go = np.clip((u - 0.42) / 0.58, 0, 1) if L["roll"] < 100 else np.clip(u / 0.96, 0, 1); far = L["roll"] * (1 - go) ** 1.15 + 2; along_ = 0.65 * field(X * 1.0 + 300 * np.floor(p), Y * 0.0 + 9, 60, 11 + k_) + 0.35 * field(X * 1.0 + 300 * np.floor(p), Y * 0.0 + 9, 21, 12 + k_); tall = np.clip((along_ - L["breaks"] + 0.36 * smooth_(0.05, 0.75, go)) / 0.16, 0, 1) * (0.35 + 0.65 * smooth_(0.10, 0.70, go))
            z = S - far - 6 * np.sin(X / 44 + k_) - 7 * (field(X * 1.0, Y * 0.0 + 40 * k_ + 3, 26, 17) - 0.5) - 2.2 * (field(X * 1.0 + 6 * t, Y * 0.0 + 3, 6, 18) - 0.5); q = floor & (go > 0.02) & (go < 0.995) & (tall > 0.05); a = q & (z > -4) & (z < -0.6); v.img[a] *= 0.86
            a = q & (z >= 0) & (z < 7 * tall + 1.5); v.img[a] = v.img[a] * 0.80 + np.array([150, 214, 200]) * 0.20; a = q & (np.abs(z) < 0.35 + 1.25 * L["crest"] * tall * (0.55 + 0.9 * field(X * 1.0 + 9 * t, Y * 0.0, 11, 19))) & (tall > 0.18 + 0.25 * field(X * 1.0 + 7 * t, Y * 0.0, 8, 20)); v.img[a] = FOAM[1]; v.glow[a] = 0.12
            a = q & (z > 1) & (z < L["wake"]) & (lace < 1.5 * tall * (1 - z / L["wake"])); v.img[a] = FOAM[0]
        # where the sea meets rock: it lifts and falls along it, white where it breaks, and a lace of foam that drifts off
        d = self.near_wall[v.q]; hit = smooth_(0.52, 0.70, field(X * 1.0 + 4 * np.sin(t * 0.6), Y * 1.0 + 3 * np.cos(t * 0.5), 15, 71)) * (0.55 + 0.45 * np.sin(t * 1.4 + X / 37.0 + Y / 29.0)); n = field(X * 1.0 + t * 5, Y * 1.0 - t * 3, 5, 72)
        m = over & (S > 4) & (d < 3.4 * hit * (0.5 + n)) & (d > 0); v.img[m] = FOAM[1]; v.glow[m] = 0.12
        m = over & (S > 4) & (d >= 1.0) & (d < 11) & (hit > 0.15) & (self.lace[np.round(Y + 5 * a).astype(int) % 256, np.round(X + 7 * b + t * 3).astype(int) % 256] < 2.2 * hit * (1 - d / 11)); v.img[m] = v.img[m] * 0.2 + FOAM[0] * 0.8
        dr = self.near_rock[v.q]; lift = 0.5 + 0.5 * np.sin(t * 1.3 + X / 23.0 + Y / 17.0); n2 = field(X * 1.0 - t * 2, Y * 1.0 + t * 2, 4, 73)
        m = over & (dr > 0) & (dr < 1.2 + 1.3 * lift) & (n2 > 0.36); v.img[m] = FOAM[1]; v.glow[m] = 0.10
        m = over & (dr >= 2.4 + 1.3 * lift) & (dr < 4.0 + 2.0 * lift) & (n2 > 0.60); v.img[m] = v.img[m] * 0.35 + FOAM[0] * 0.65

    def fish(self, t):
        """A shoal in the shallows: small dark fish that keep together, each with a pale side, and turn as one."""
        out = []; cx, cy = 706 + 30 * np.sin(t * 0.31), 642 + 12 * np.sin(t * 0.47 + 1); way = np.cos(t * 0.31) > 0
        for k in range(17):
            a, r = 6.28 * h(k, 1, 77), 4 + 22 * h(k, 2, 77) ** 0.8; x, y = cx + np.cos(a + 0.2 * np.sin(t + k)) * r * 1.5, cy + np.sin(a) * r * 0.7 + 1.5 * np.sin(t * 2 + k); f = FISH[k % 3]; out.append((x, y, f if way else flipped(f)))
        return out

    def frame(self, t=3.0, x0=0, y0=0, w=None, high=None, who=None):
        things = []; self.shown = []; self.feet = []; self.wades = []
        for k, (a, b, st) in enumerate(self.plants): things.append((b, leaning(st, 1.1 * np.sin(t * 1.1 + a * 0.05) + 0.5 * np.sin(t * 2.3 + b)), a, b, None, False))
        for k, (x, y, facing, step) in enumerate(who or ()):
            s = sprite("sprites/explorer-%s-%d.*.png" % (facing, step)); wet = self.sea[int(y), int(x)] and float(self.S[int(y), int(x)]) > 2 - float(self.reach(t, np.float32(x))[0])
            if wet: over, under = stood_in(s, 4); things += [(y + 1, over, x, y + 2, None, False), (y - 40, under, x, y + 2, None, False, 0.45)]; self.wades.append((x, y - 2, 3.1 * k))
            else: things.append((y + 1, s, x, y, None, False)); self.feet.append((x, y - 1, 6.5))
        for (x, y, f) in self.fish(t): things.append((y - 60, f, x, y, None, False, 0.70))
        for k, (x, y) in enumerate(((962, 680), (986, 700), (868, 536), (142, 748))): things.append((y + 30, GULLS[k % 2] if k != 1 else flipped(GULLS[0]), x, y, None, k == 2))
        c = 640 + 26 * np.sin(t * 0.55) + 6 * np.sin(t * 1.7); things.append((552, CRAB[int(t * 9) % 2 if abs(np.cos(t * 0.55)) > 0.3 else 0], c, 552, None, False)); self.feet.append((c, 551, 5))
        def air(v):                                                                                              # a bank of mist over the deep, in the other way the world may end: it lies in long drifts, and nothing is seen beyond it
            if not getattr(self, "misty", False): return
            e = self.end[v.q] + 0.30 * (field(v.xx * 0.6 + 9 * t, v.yy * 1.6, 60, 96) - 0.5) + 0.16 * (field(v.xx * 1.0 - 5 * t, v.yy * 2.2, 22, 97) - 0.5); a = np.floor(np.clip((e - 0.18) / 0.62, 0, 1) * 6) / 6 * 0.96
            v.out[:] = v.out * (1 - a[..., None]) + np.array([198, 214, 222], F) * a[..., None] * (0.90 + 0.10 * (field(v.xx * 1.0, v.yy * 3.0, 40, 98) > 0.5))[..., None]
        return self.picture(x0, y0, w, high, t, things, [], (0.17, 0.19, 0.25), day=1.0, paint=self.paint, air=air, bloom=0.14)


WINDOWS = dict(valley=(424, 250), wading=(380, 470), cove=(864, 372), crags=(800, 596), cave=(24, 258), deep=(300, 626), end=(430, 786), brought=(96, 396))
WHO = [(662, 384, "South", 3), (584, 606, "South", 0)]
INK, DIM, GOLD = "#f2e8d0", "#a9a08c", "#e8c66a"


def bar(w, title, says, n=None):
    """A strip of words to go over a picture: its number, what it is called, and a line about it."""
    im = Image.new("RGB", (w, 66), "#14131a"); x = 18
    if n is not None: words(im, x, 12, str(n), 38, GOLD); x += 44
    words(im, x, 9, title, 26, INK); words(im, x, 40, says, 17, DIM, bold=False); return im


def stack(parts, gap=10, back="#0a0a0e"):
    w = max(p.width for p in parts); out = Image.new("RGB", (w, sum(p.height for p in parts) + gap * (len(parts) - 1)), back); y = 0
    for p in parts: out.paste(p, (0, y)); y += p.height + gap
    return out


def big(a, k): return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).resize((a.shape[1] * k, a.shape[0] * k), 0)


def sheets(out, t=3.0):
    """What goes to the owner: the three waters side by side and each alone, the whole stretch with its parts named, a walk along it, and the two ways the world may end."""
    places, rows = {}, []
    for look in (1, 2, 3):
        p = places[look] = Coast(look); x, y = WINDOWS["wading"]; f = p.frame(t, x, y, 480, 270, WHO); big(f, 4).save(os.path.join(out, "water-%d-%s.png" % (look, p.L["name"].lower().replace(" ", "-"))))
        rows += [bar(1440, p.L["name"], p.L["says"], look), big(f, 3)]
    stack(rows).save(os.path.join(out, "three-waters.png"))
    p = places[1]; whole = big(p.frame(t, who=WHO), 2); W, H = whole.size; wide = Image.new("RGB", (W + 600, H + 76), "#0a0a0e"); wide.paste(bar(W + 600, "The island's edge", "one stretch of coast, from the green country to where the world ends (water 1)"), (0, 0)); wide.paste(whole, (0, 76))
    for (y, title, says) in ((330, "The valley", "open ground under the sky;\na way worn down it to the sea"), (990, "The beach", "sand all round the island"), (1200, "The shallows", "clear over pale sand:\nyou wade here"), (1480, "The shelf", "the sand's edge goes down:\nplanks, or a boat"), (1760, "The deep", "a long swell, no bed to see"), (2010, "The world's end", "the sea goes dark")):
        ImageDraw.Draw(wide).line([(W + 8, y + 76 + 16), (W + 34, y + 76 + 16)], fill=GOLD, width=3); words(wide, W + 46, y + 76, title, 30, INK)
        for k, line in enumerate(says.split("\n")): words(wide, W + 46, y + 76 + 40 + 26 * k, line, 20, DIM, bold=False)
    for (x, y, title, says) in ((40, 470, "A cave's mouth", "a long cave comes\nout by the beach"), (2116, 620, "A pocket of sand", "only the sea leads to it:\nwade round, and in by the cleft"), (40, 120, "Rock", "the Hollows' own, as high as\nthe game's walls are")):
        words(wide, x, y + 76, title, 26, INK)
        for k, line in enumerate(says.split("\n")): words(wide, x, y + 76 + 34 + 24 * k, line, 18, DIM, bold=False)
    wide.save(os.path.join(out, "coast-wide.png"))
    tour = []
    for name, title, says in (("valley", "Down the valley to the beach", "the game's own grass, trees, palms and sand; the way is bare earth, two tiles wide"), ("cove", "Round the rock by the shallows", "where rock stands in the sea there is no beach: one wades round it, and finds the cleft"), ("crags", "Rock in the sea", "the owner's own boulders, in crags: foam at their feet, gulls, their shade on the water"), ("cave", "A cave comes out by the beach", "one of the natural ways: lit by what grows in it")):
        x, y = WINDOWS[name]; tour += [bar(1440, title, says), big(p.frame(t, x, y, 480, 270, WHO), 3)]
    stack(tour).save(os.path.join(out, "coast-walk.png"))
    x, y = WINDOWS["end"]; ends = [bar(1440, "The dark deep", "the water goes darker and darker, and nothing glints: the boat is turned back", "A"), big(p.frame(t, x, y, 480, 270), 3)]; p.misty = True
    ends += [bar(1440, "A wall of mist", "a bank of sea mist lies over the deep, and nothing is seen beyond it", "B"), big(p.frame(t, x, y, 480, 270), 3)]; p.misty = False
    stack(ends).save(os.path.join(out, "worlds-end.png"))


KINDS = (("rock", "#4a3528"), ("grass", "#86b93a"), ("a way of earth", "#8a6a4a"), ("cave floor", "#3f5a4c"), ("sand", "#e6c58c"), ("shallows: feet go in", "#73d5ca"), ("the shelf: an edge", "#217997"),
         ("the deep", "#144364"), ("the dark, 1", "#0f3048"), ("the dark, 2", "#0a1f30"), ("the dark, 3: the world ends", "#050d16"))


def by_tile(p):
    """The same stretch as the game would count it: a square a tile, each of one kind."""
    k = np.zeros((p.th, p.tw), int)
    for y, row in enumerate(p.map):
        for x, c in enumerate(row): k[y, x] = 0 if c == "e" else 1 if c in "^*" else 2 if c == "Z" else 3 if c == "j" else 4
    sea = p.open_t & (k == 4); k[sea] = 5; k[sea & p.shelf_t] = 6; k[sea & p.deep_t] = 7
    for i, t_ in enumerate(p.dark_t): k[sea & p.deep_t & t_] = 8 + i
    tones = np.array([hexc(c) for _, c in KINDS], F); a = np.repeat(np.repeat(tones[k], 16, 0), 16, 1); a[::16] *= 0.90; a[:, ::16] *= 0.90; return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))


def chosen(out, t=3.0):
    """The second round, after the owner's picks (27 December 2026): the home water, the world's end by the tile, what there is to find; and the stretch as the game would count it."""
    p = Coast(4); rows = []
    for name, title, says in (("wading", "The home water: the lagoon and the surf, mixed", "as clear and as wide as the lagoon; lines of breakers come in over it, lower and fewer than the surf's"),
                              ("cove", "A chest where only the sea leads", "old wood bound in iron, by the cairn in the pocket of sand"),
                              ("brought", "What the sea brought", "a cask washed up under the rock, and a bottle on the wet sand: things to walk over to"),
                              ("end", "The dark deep, by the tile", "three kinds of water one after another, each darker: their edges follow the tiles, as every shore here does")):
        x, y = WINDOWS[name]; rows += [bar(1440, title, says), big(p.frame(t, x, y, 480, 270, WHO), 3)]
    stack(rows).save(os.path.join(out, "round2.png")); x, y = WINDOWS["wading"]; big(p.frame(t, x, y, 480, 270, WHO), 4).save(os.path.join(out, "home-water.png"))
    whole = big(p.frame(t, who=WHO), 1); tiles = by_tile(p); key = Image.new("RGB", (1344, 64), "#14131a"); d = ImageDraw.Draw(key); x0, y0 = 16, 8
    for name, c in KINDS:
        if x0 + 40 + len(name) * 9 > 1330: x0, y0 = 16, y0 + 28
        d.rectangle([x0, y0, x0 + 17, y0 + 17], fill=c, outline="#f2e8d0"); words(key, x0 + 25, y0 - 1, name, 16, INK, bold=False); x0 += 46 + int(len(name) * 9)
    stack([bar(1344, "The coast, and the same stretch as the game counts it", "above, the picture; below, a square a tile: every tile is of one kind, and its edge is drawn soft"), whole, key, tiles]).save(os.path.join(out, "by-the-tile.png"))


if __name__ == "__main__":
    from PIL import ImageDraw
    from kit import words
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    if sys.argv[2:] == ["sheets"]: sheets(out); sys.exit()
    if sys.argv[2:] == ["chosen"]: chosen(out); sys.exit()
    for look in [int(a) for a in sys.argv[2:]] or [1]:
        p = Coast(look); save(p.frame(3.0, who=WHO), os.path.join(out, "coast-%d-whole.png" % look), 1)
        for name, (x, y) in WINDOWS.items(): save(p.frame(3.0, x, y, 480, 270, WHO), os.path.join(out, "coast-%d-%s.png" % (look, name)), 3)
