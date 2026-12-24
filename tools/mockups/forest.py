# The forest path, its second round (23 December 2026; the owner: "Love it - but looks more like a forest path! Keep that for now though", "We can make both better!", and with two pictures: "Make my forest ... AS
# LIVELY, INTERESTING, and less bare! Not overcrowded"). What was wrong with the first: a flat brown band with corners, the same green everywhere, the trees all alike and evenly set, blue tiles for a brook.
# Now the way is trodden light in its middle and dark at its sides, with leaves and stones on it, and winds as feet make it wind; the trees stand in kinds, dark ones, light ones and a few that have turned gold; each throws
# a ragged shade, and the day lies between in pools; a dark brook runs across, clear at its sides, and one steps over it on flat stones, between two old stones of the keepers that light as somebody goes by.
#
#   python3 -I tools/mockups/stage_maps.py forest && tools/check.sh --plain StageShots && python3 -I tools/mockups/forest.py out-folder [film]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
from calm import creature, jungle_trees, leaning, picture_of  # noqa: E402
import lively as V  # noqa: E402
import masonry as M  # noqa: E402

GOLD = ramp("#4a2a1e", "#7a4420", "#ac6a24", "#d6952e", "#efbe46", "#fade74")
BROOK = ramp("#4f7f6c", "#35706c", "#245c66", "#1a4659", "#13354a", "#0f283d")
BANK = ramp("#241a1c", "#3a2a26", "#543c30", "#74553e", "#94704e")
FLAT = ramp("#4a4658", "#6c667a", "#8f889a", "#b2abb6", "#d3ccd0", "#eee8e4")
EACH = 13.0
OTHER = None        # what stands for the trees, if not the owner's: a function of (k, x, y, kind) that gives a sheet (blossoms.py plants its own)
FALL = None         # and the colours of what falls from them


class Forest(Place):
    way = staticmethod(lambda x: 292 + 40 * np.sin((x - 70) / 128) + 15 * np.sin(x / 57 + 1))
    run = staticmethod(lambda y: 566 + 34 * np.sin(y / 78 + 0.6) + 11 * np.sin(y / 31))

    def __init__(self):
        super().__init__("forest")
        X, Y = self.xx.astype(np.float32), self.yy.astype(np.float32); img = self.img; d2 = os.path.join(REPO, "build", "shots", "stages", "forest-dark", "ground.png"); dark = np.asarray(Image.open(d2).convert("RGB")).astype(np.float32)[8:]
        own = self.img.copy()                                                                                    # the logs' and stumps' own feet are in it
        W_, x_ = self.W, np.arange(self.W); jag = lambda k, n: (specks(self.xx // 2, 0 * self.yy + 3, k) * n).astype(int)
        way, run = self.way(X), self.run(Y); off = Y - way; wide = 20 + 9 * (field(X, Y * 0.5, 44, 4) - 0.5) * 2 + 5 * (field(X, Y, 13, 5) - 0.5) * 2
        cx, cy = np.meshgrid(np.arange(self.tw) * 16 + 8.0, np.arange(self.th) * 16 + 8.0); jit = np.array([[h(x, y, 77) for x in range(self.tw)] for y in range(self.th)]) - 0.5; self.trod = V.whole(np.abs(cy - self.way(cx)) < 23 + 9 * jit); self.wet = V.whole(np.abs(cx - self.run(cy)) < 18 + 7 * jit)          # the game's tiles: which are path, and which are water
        path = V.tiled(self.trod, X, Y, 1, 1.25) > 0; path = np.where(off < 0, path[np.clip(self.yy - jag(1, 3), 0, self.H - 1), self.xx], path[np.clip(self.yy + jag(2, 3), 0, self.H - 1), self.xx])
        across = X - run; self.S = V.tiled(self.wet, X, Y, 2, 1.15); self.water_ = self.S > 0; half = np.abs(across) + self.S
        # the grass: darker where the wood is thick, lighter by the way, each lapping over the other as blades do
        thick = field(X, Y * 1.2, 74, 11) * 0.7 + field(X, Y * 1.2, 26, 12) * 0.3 + 0.10 * np.clip((np.abs(off) - 40) / 60, 0, 1); dk = V.whole(thick[8::16, 8::16] > 0.50); self.dark_ = dk; m = V.tiled(dk, X, Y, 6, 1.3) > 0; m = m[np.clip(self.yy - jag(3, 4), 0, self.H - 1), self.xx]
        plain = np.abs(own - own).sum(2) < 1; img[m] = (dark * np.array([0.92, 0.98, 1.0]))[m]; e = shifted(m, 0, -1) & ~m; img[e] = np.minimum(255, img[e] * 1.10); e = shifted(~m, 0, 1) & m; img[e] *= 0.84
        for y0, y1, x0, x1 in ((19, 23, 16, 20), (13, 17, 42, 46), (12, 16, 23, 26), (20, 24, 46, 49)): q = (slice(y0 * 16, y1 * 16), slice(x0 * 16, x1 * 16)); far = np.abs(own[q] - dark[q]).sum(2) < 3; img[q] = np.where((np.abs(own[q].mean(2) - 135) > 200)[..., None], own[q], img[q])
        worn = np.clip(1.15 - np.abs(off + 5 * np.sin(X / 24)) / (wide * 0.95), 0, 1); ground = V.soil(X, Y, worn); img[path] = ground[path]
        for k, f in ((1, 0.52), (2, 0.62), (3, 0.76)): e = path & shifted(~path, 0, k) & ~shifted(~path, 0, k - 1) if k > 1 else path & shifted(~path, 0, 1); img[e] = ground[e] * f                              # the grass on its far side throws a line of shade on it
        e = ~path & shifted(path, 0, -1); img[e] = np.minimum(255, img[e] * np.array([1.12, 1.14, 1.0])); e = ~path & shifted(path, 0, 1); img[e] = np.minimum(255, img[e] * np.array([1.22, 1.20, 1.05])); self.path_ = path
        # the brook: a bank of earth all round it, high on its far sides, stones along it and in it
        bank = ~self.water_ & (np.abs(across) < half + 5 + 2 * (field(X, Y, 7, 9) - 0.5)) ; bt = 2.4 + 1.6 * (field(X, Y, 5, 3) - 0.5) * 2 + 0.8 * (across > 0) - 1.0 * (np.abs(across) < half + 1.6); img[bank & ~path] = V.pick(BANK, bt)[bank & ~path]; img[bank & path] *= 0.80
        lip = ~bank & ~self.water_ & (np.abs(across) < half + 7.5) & ~path; img[lip] = np.minimum(255, img[lip] * np.array([1.14, 1.16, 1.02]))
        bed = V.soil(X, Y, 0.5 * np.ones_like(X), 7) * np.array([0.80, 0.98, 0.94]); lump = field(X, Y * 1.4, 7, 21); top = field(X, (Y + 1) * 1.4, 7, 21); st = lump > 0.60; bed[st] = V.pick(FLAT, 1.6 + 1.6 * (lump - 0.6) / 0.3 + 1.4 * ((lump > 0.60) & (top <= 0.62)))[st] * np.array([0.82, 0.92, 0.90])
        self.bed = bed; img[self.water_] = bed[self.water_]
        near = np.abs(across) < half + 13; V.strew(img, ~self.water_ & near, V.STONE + V.STONE[:2], 56, 5, 8, near=near)
        # leaves and stones on the way, in handfuls, gold ones where the gold trees are; moss lies at its sides
        gold = np.hypot((X - 430) / 150, (Y - 250) / 110) < 1; V.strew(img, path & ~near & ~gold, V.LEAVES[0] + V.LEAVES[1], 74, 8, 6); V.strew(img, path & ~near & gold, V.LEAVES[2] + V.LEAVES[3] + V.LEAVES[0], 46, 9, 6); V.strew(img, path & ~near & (np.abs(off) > 9), V.STONE, 20, 10, 9)
        V.strew(img, ~path & ~near & gold, V.LEAVES[2] + V.LEAVES[3], 44, 12, 8)
        # the stepping stones
        self.stones = []; x0 = int(self.run(np.float32(self.way(566.0)))); row = int(float(self.way(np.float32(x0))) // 16); cols = [x for x in range(x0 // 16 - 3, x0 // 16 + 4) if self.wet[row, x]]                     # one to a tile of water
        for k, x in enumerate(cols): self.stones.append((x * 16 + 8, row * 16 + 8 + (-1, 1, 0)[k % 3], 6.0 - 0.4 * (k % 2)))
        cross = (cols[0] * 16 - 10, cols[-1] * 16 + 26, row * 16 + 7)
        self.step = np.zeros((self.H, self.W), bool)
        for k, (a, b, r) in enumerate(self.stones):
            u, w = (X - a) / r, (Y - b) / (r * 0.70); rr = np.abs(u) ** 2.5 + np.abs(w) ** 2.5 + 0.35 * (field(X, Y, 5, 40 + k) - 0.5); t_ = rr < 1; f = np.zeros_like(t_)
            for j in range(1, 5): f |= shifted(t_, 0, j) & ~t_
            tone = 3.6 - 0.5 * (u + w) + 0.8 * (field(X, Y, 4, 50 + k) - 0.5) + 1.0 * (t_ & ~shifted(t_, 0, 1)) - 0.9 * (t_ & ~shifted(t_, -1, 0)); s = V.pick(FLAT, tone); mo = t_ & (field(X, Y, 5, 60 + k) + 0.25 * (-u - w) > 0.72); s[mo] = V.pick(ramp("#2f5a2c", "#4a7c34", "#74a23e", "#a2c650"), tone - 1.4)[mo]; s[f] = V.pick(FLAT, 0.8 - 0.8 * shifted(f, 0, -1))[f] * 0.9
            img[t_ | f] = s[t_ | f]; self.step |= t_ | f
        # the trees, kind by kind
        kinds = jungle_trees(); rng = np.random.default_rng(23); put = [(420, 232, 2), (478, 246, 2), (372, 206, 2)]
        for k in range(6000):
            x, y = rng.random() * self.W, 24 + rng.random() * (self.H + 60); o = y - self.way(x)
            if -40 < o < 104 or abs(x - self.run(y)) < 44 or abs(x - 600) < 90 and 0 < o < 150: continue
            if any(abs(x - a) < 46 and abs(y - b) < 27 for a, b, _ in put) or field(np.float32(x), np.float32(y), 95, 31) > 0.66: continue
            z = float(field(np.float32(x), np.float32(y), 80, 33)); put.append((x, y, 0 if z < 0.46 else 1 if z < 0.80 else 2))
        logs = [i for i in self.items]; self.items = [i for i in logs if not self.water_[min(i[4], self.H - 1), i[3]]]
        for k, (x, y, kind) in enumerate(put): V.shade(img, x + 10, y + 5, 40, k, tone=(0.50, 0.60, 0.62), flat=0.58)
        for k, (x, y, kind) in enumerate(put):
            if OTHER is not None: self.put(OTHER(k, x, y, kind), x / 16, y / 16, shade=False); continue
            rgb, on, patch, ox, oy = kinds[0 if kind == 0 else 1]; q = rgb.copy(); leaf = on & (rgb[..., 1] > rgb[..., 0] * 0.92)
            if kind == 2: l = rgb @ np.array([0.3, 0.6, 0.1]); lo, hi = np.percentile(l[leaf], (4, 97)); q[leaf] = V.pick(GOLD, 0.5 + 4.6 * np.clip((l - lo) / (hi - lo), 0, 1))[leaf]
            else: g = 0.88 + 0.22 * h(k, 2); q[leaf] = (rgb * np.array([g * (0.86 + 0.2 * h(k, 3)), g, g * 1.02]))[leaf]
            self.put(picture_of(np.clip(q, 0, 255), on, ox, oy), x / 16, y / 16, shade=False)
        # what grows, in groups: ferns and broad leaves in the shade, flowers in the light, mushrooms by the logs, glowcaps where it is darkest
        self.plants = []; free = lambda a, b: 4 < a < self.W - 4 and 4 < b < self.H - 2 and not path[int(b), int(a)] and self.S[int(b), int(a)] < -4
        way_ = self.way; G = [(200, -40, (("fern", 3), ("broad", 3)), 4), (268, 44, (("tuft", 3), ("fern", 3), ("sunburst", 3)), 4), (322, -38, (("bush", 3), ("fern", 3), ("nightshade", 3)), 4), (392, 48, (("berry", 2), ("fern", 3), ("tuft", 3)), 4), (452, -36, (("goldbush", 2), ("eared", 2), ("starbloom", 3)), 4),
              (524, 66, (("broad", 3), ("tuft", 3)), 3), (644, -42, (("fern", 3), ("broad", 3), ("veilorchid", 3)), 4), (694, 48, (("may", 2), ("tuft", 3), ("sunburst", 3)), 4), (770, -36, (("rose", 2), ("fern", 3), ("tuft", 3)), 4), (140, 48, (("bush", 3), ("fern", 3)), 3), (592, 92, (("fern", 3), ("tuft", 3)), 3), (744, 84, (("bush", 3), ("berry", 2), ("starbloom", 3)), 4), (650, 122, (("broad", 3), ("dewbud", 3), ("tuft", 3)), 3), (330, 90, (("fern", 3), ("broad", 3)), 3),
              (598, -78, (("reeds", 3), ("tuft", 3)), 3), (524, -72, (("reeds", 3), ("fern", 3)), 3)]
        for k, (x, o, names, n) in enumerate(G):
            for (a, b, s, n_) in V.group(self, x, way_(np.float32(x)) + o, names, n, k + 40, 23):
                if free(a, b): self.plants.append((a, b, s, None)); V.under(img, s, a, b, (0.60, 0.70, 0.70))
        for (x, y, n, name) in ((292, 330, 3, "mushrooms"), (704, 226, 3, "amber"), (238, 214, 3, "glowcap"), (608, 206, 3, "glowcap"), (372, 392, 3, "glowcap"), (742, 372, 2, "glowcap")):
            for (a, b, s, n_) in V.group(self, x, y, ((name, 4 if name != "mushrooms" else 3),), n, int(x), 13):
                if not free(a, b): continue
                f = [q for q in glob.glob(os.path.join(REPO, "build", "shots", "sprites", "%s-%d-glow.*.png" % (name, int(h(int(a), 3) * 4))))]; g = None
                if name in ("glowcap", "amber"):
                    j = int(h(int(a), 3) * 4); s = sprite("sprites/%s-%d.*.png" % (name, j)); g = sprite("sprites/%s-%d-glow.*.png" % (name, j)); self.light(a, b - 5, 4.2 if name == "glowcap" else 3.4, (0.34, 0.72, 0.80) if name == "glowcap" else (1.1, 0.72, 0.3), 0.36, 0.05, see=False)
                self.plants.append((a, b, s, g))
        for (x, y, k) in ((250, 334, 0), (532, 330, 2), (660, 208, 1), (508, 232, 3), (812, 330, 2)): self.put(sprite("sprites/boulder-%d.*.png" % k), x / 16, y / 16)
        # the keepers' stones, one to each side of the way
        self.marks = []
        for (x, o, k) in ((508, -30, 0), (618, 40, 1)):
            p = M.pillar(k=k, seed=k, moss=0.45); s, g = p if isinstance(p, tuple) else (p, None); y = float(way_(np.float32(x))) + o; self.marks.append((x, y, s, g)); V.shade(img, x + 9, y, 14, k, tone=(0.55, 0.60, 0.66)); self.put(s, x / 16, y / 16, shade=False)
        # the light: pools of day on the way, and green dark under the trees
        k = V.pools(X, Y, 53, 82, 0.0, 1.0); k = np.clip(k * (0.75 + 0.5 * np.clip(1 - np.abs(off) / 90, 0, 1)), 0, 1); k = np.maximum(k, 0.42 * np.clip(1.6 - np.abs(off) / 26, 0, 1))[..., None]; self.day = k * np.array([1.04, 1.02, 0.80]) + (1 - k) * np.array([0.23, 0.36, 0.37]); self.day = self.day.astype(np.float32); self.rays[:] = 0
        self.flow, self.small = V.Sea(20, (0.0, 1.0), 9, 26, 0.5), V.Sea(13, None, 12, 26, 0.4); self.deep = V.Deep(self.water_ & ~self.step, (480, 150, 180, 330)).run(EACH + 1, [(6.05 + 0.31 * k, a + 6, b + 6, 0.7, 3.4) for k, (a, b, r) in enumerate(self.stones)] + [(0.9 * k, 560, 214, 0.35, 3) for k in range(5)])
        self.path = [(0, (190, float(way_(np.float32(190)))))] + [(0.2 + (x - 190) / 62.0, (x, cross[2] if cross[0] < x < cross[1] else float(way_(np.float32(x))) * float(np.clip(min(abs(x - cross[0]), abs(x - cross[1])) / 40, 0, 1)) + cross[2] * (1 - float(np.clip(min(abs(x - cross[0]), abs(x - cross[1])) / 40, 0, 1))))) for x in range(202, 760, 12)]
        near = lambda x, y: self.water_[max(0, min(self.H - 1, int(y))):min(self.H, int(y) + 80), max(0, int(x) - 36):int(x) + 36].any()
        self.mirror = V.Mirror((self.H, self.W)).still([(i[2], i[3], i[4]) for i in self.items if near(i[3], i[4])] + [(s, a, b) for (a, b, s, g) in self.plants if near(a, b)])
        self.still()

    def paint(self, v):
        t = v.t; X, Y = v.xx, v.yy; S = self.S[v.q]; m = self.water_[v.q] & ~self.step[v.q]; flow, small, deep = self.flow, self.small, self.deep
        class Run:
            @staticmethod
            def slopes(t_, x0, y0, w, high, drift): a, b = flow.slopes(t_, x0, y0, w, high, (0, t_ * 15)); c, d = small.slopes(t_, x0, y0, w, high, (0, t_ * 11)); e, f = deep.slopes(t_, x0, y0, w, high); return 0.75 * a + 0.55 * c + e, 0.6 * b + 0.55 * d + f
        depth = np.clip((S - 1) / 17, 0, 1) ** 0.75; gx, gy = V.water(v, m, self.bed[v.q], depth, Run, t, BROOK, ((120, 176, 188), (226, 246, 246)), v.x0, v.y0, 1.10, 1.6, show=0.30, mirror=self.mirror.with_(v.q, v.x0, v.y0, self.shown), clear=0.70, sky=(150, 196, 190))
        e = m & (S < 1.5) & (field(X * 1.0, Y * 1.0 - 9 * t, 6, 3) > 0.60); v.img[e] = np.array([150, 194, 190])
        sh = shifted(self.step[v.q], 3, 4) & m; v.img[sh] *= 0.62
        for (a, b, r) in self.stones:                                                                            # the water parts round every stone and runs together after it
            d = np.hypot((X - a) / (r + 2.6), (Y - b - 2) / (r * 0.70 + 3.4)); q = m & (np.abs(d - 1) < 0.10) & (field(X * 1.0, Y * 1.0 - 12 * t, 4, 8) > 0.40); v.img[q] = np.array([214, 238, 232])
            for s in (-1, 1): q = m & (Y > b + 4) & (Y < b + 26) & (np.abs(X - a - s * (r + 1 + (Y - b) * 0.10 + 1.5 * np.sin(Y * 0.4 - t * 5))) < 0.7) & (field(X * 1.0, Y * 1.0 - 20 * t, 5, 9) > 0.50); v.img[q] = np.array([150, 200, 204])
        for (a, b, r) in self.feet: q = ((X - a) / r) ** 2 + ((Y - b) / (r * 0.42)) ** 2 < 1; v.img[q] *= np.array([0.55, 0.60, 0.62])

    def frame(self, t, w=480, high=270):
        x, y, f = walker(t, self.path); x0, y0 = int(np.clip(x - w / 2 + 34, 0, self.W - w)), int(np.clip(self.way(np.float32(x + 30)) * 0.6 + 292 * 0.4 - high / 2 - 6, 0, self.H - high)); self.feet = [(x, y - 1, 6.5)]; self.shown = [(f, x, y, 2)]
        things = [(y + 1, f, x, y, None, False)]; lamps = [(x, y - 6, 4.8, WARM, 0.32)]
        for k, (a, b, s, g) in enumerate(self.plants):
            near = np.clip(1.3 - np.hypot(a - x, (b - y) * 1.2) / 22, 0, 1); last = np.clip(1 - abs((a - x) + 34) / 30, 0, 1) * (abs(b - y) < 26); q = 5.0 * near * (1 if a > x else -1) + 1.6 * last * np.sin(t * 9 + k) + 0.8 * np.sin(t * 1.0 + a * 0.04)
            if g is not None: things.append((b, s, a, b, g, False, 1.0, 0.75 + 0.25 * np.sin(t * 1.6 + a)))
            else: things.append((b, leaning(s, q), a, b, None, False))
        for (a, b, s, g) in self.marks:                                                                         # the old stones wake as he comes, and go out behind him
            k = float(np.clip(1.25 - abs(x - a) / 80, 0, 1))
            if g is not None and k > 0.05: things.append((b + 0.2, s, a, b, g, False, 1.0, k))
            lamps.append((a, b - 18, 5.0, (0.42, 1.0, 0.95), 0.42 * k))
        fx, fy = 545, 212; off = t - 4.4                                                                        # a fawn that drinks at the brook, lifts its head, and goes
        if off < 0: s = creature("fawn", "Side", 0); dip = 1 if t < 3.6 else 0; things.append((fy, s, fx, fy, None, True))
        elif off < 2.6: q = off * 84; hop = abs(np.sin(off * 7.5)) * 9; s = flipped(creature("fawn", "Side", 1 + int(off * 8) % 2)); things.append((fy + 1, s, fx - q, fy - q * 0.30 - hop, None, False))
        for k in range(4): a = t * (0.5 + 0.2 * h(k, 1)) + k * 2.2; X, Y = 260 + 140 * k + np.cos(a) * 34, float(self.way(260.0 + 140 * k)) - 20 + np.sin(a * 1.7) * 22; things.append((Y + 14, creature("butterfly", "Side", int(t * 9 + k) % 2), X, Y, None, False))
        for k in range(4):
            u = t - 1.7 - 0.12 * k; a, b = 330 + 12 * k, float(self.way(330.0)) + 6 - 7 * (k % 2)
            if u < 0: things.append((b, creature("bluebird", "Side", int(t * 2 + k * 0.7) % 2), a, b, None, False))
            elif u < 3: things.append((900, creature("bluebird", "Side", 2 + int(t * 12 + k) % 2), a + u * (112 + 14 * k), b - u * (58 + 9 * k), None, False))
        for k, (a, b) in enumerate(((664, 338), (684, 350), (648, 356))):                                       # rabbits in the open grass, that nibble, look up, and are off when he is over the brook
            u = t - 6.6 - 0.25 * k; b += float(self.way(np.float32(a))) - 262
            if u < 0: things.append((b, creature("rabbit", "Side", 0), a, b - (abs(np.sin(t * 5 + k)) * 3 if (t * 0.7 + k * 0.4) % 2 < 0.35 else 0), None, True))
            elif u < 3: things.append((b + u * 20, creature("rabbit", "Side", int(u * 7) % 2), a + u * 95, b + u * 26 - abs(np.sin(u * 9)) * 8, None, False))
        def air(v):
            for k, (a, b, wd) in enumerate(((262, 292, 22), (408, 322, 34), (596, 262, 26), (706, 300, 24), (150, 300, 20))): shaft(v, a, b, wd, 230, (78, 74, 40), 0.42 + 0.10 * np.sin(t * 0.5 + k), 0.36, k)
            motes(v, 80, 4, (x0, y0, x0 + w, y0 + high), (222, 255, 140), 5, 8, 0.8, big=0.18)
            for k in range(12):                                                                                # leaves that fall, gold ones under the gold trees
                u = (t * 0.10 + h(k, 1, 9)) % 1; X, Y = 260 + h(k, 2, 9) * 420 + 16 * np.sin(u * 14 + k), 130 + 200 * u; c = FALL[k % len(FALL)] if FALL else (((236, 176, 62), (206, 128, 46)) if 340 < X < 520 else ((150, 176, 60), (112, 160, 62)))[k % 2]
                for dx, dy in (((0, 0), (1, 0), (2, -1)), ((0, 0), (1, 0)), ((0, 0), (0, 1), (1, 1)))[int(u * 30 + k) % 3]:
                    i, j = int(X) + dx - v.x0, int(Y) + dy - v.y0
                    if 0 <= i < v.W and 0 <= j < v.H: v.out[j, i] = np.asarray(c, np.float32)
        return self.picture(x0, y0, w, high, t, things, lamps, (0.12, 0.15, 0.17), day=1.0, paint=self.paint, air=air, bloom=0.30)


def film_frame(p, t): return p.frame(t)


if __name__ == "__main__":
    out = sys.argv[1]; p = Forest()
    if len(sys.argv) > 2 and sys.argv[2] == "film": film(p.frame, EACH, os.path.join(out, "forest.mp4"), said=((0.4, 5.4, "The forest path", "Pools of light, a brook, stones to step over"),))
    else:
        for t in (1.0, 5.0, 8.6): save(p.frame(t), os.path.join(out, "forest-%d.png" % (t * 10)), 4)
