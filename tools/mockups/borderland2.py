# Two more places where moss meets ash, made from the beginning again (27 December 2026; the owner, of the warm springs and the burnt wood in borderland.py: "Think the other two i not quite it. Suggest 2 alternatives for those built from scratch"; "Not all new biomes/borderlands have to have a new "shape" could easily just be a texture btw").
# So the rock is the game's own, in its own shape, and what is new is what one walks on, what there is to see, and the light:
#
#   lagoon     warm water, milky and blue-green, on black sand; black boulders with moss over their backs; steam; a fall of warm water out of the rock; beasts of either land lie in it side by side
#   silver     a meadow that grew where ash fell on moss long ago: the game's own grass, silver, with its darker patches; the owner's lanternflower, which had no place of its own yet, is what one sees by; white birches; and one old tree whose leaves are embers
#
#   python3 -I tools/mockups/stage_maps.py lagoon silver && tools/check.sh --plain StageShots.StagesInLayers StageShots.ThingsMockUpsStandAmong && python3 -W ignore tools/mockups/borderland2.py out-folder [lagoon] [silver]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
import garden as G  # noqa: E402
import grounds as N  # noqa: E402
import lively as V  # noqa: E402
import silverbloom as SB  # noqa: E402
import springrock as SR  # noqa: E402
from borderland import GOLD_LEAF, MOSS_, SCORCH, recoloured  # noqa: E402

F = np.float32
LAVA = ramp("#2b2a33", "#363540", "#44434f", "#565562", "#6c6b79", "#878695", "#a4a3b1")
BLACK_SAND = ramp("#33323c", "#3d3c47", "#474652", "#51505d", "#5c5b69", "#696877", "#7a7989", "#9493a4")


def tinted(s, to, light=0.0):
    """A picture of the game's own in other tones, by how light each of its tones is."""
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:] = s.on; l = s.rgb.astype(F) @ np.array([0.30, 0.59, 0.11], F); a, b = np.percentile(l[s.on], 4), np.percentile(l[s.on], 97); o.rgb[:] = tones(to, light + np.clip((l - a) / max(1, b - a), 0, 1) * (len(to) - 1)); return o


def mossed(s, seed, low=0.50, to=MOSS_):
    """A boulder with moss over the whole of its back: down to a ragged line, lit as the stone under it is."""
    yy, xx = np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]].astype(F); ys = np.nonzero(s.on.any(1))[0]; top, bottom = ys.min(), ys.max(); line = top + (bottom - top) * low + 3.2 * (field(xx * 1.0 + 40 * seed, yy * 0 + 9.0, 3.0, 601) - 0.5) * 2; l = s.rgb.astype(F) @ np.array([0.30, 0.59, 0.11], F); a, b = np.percentile(l[s.on], 4), np.percentile(l[s.on], 97)
    m = s.on & (yy < line); o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:] = s.on; o.rgb[:] = s.rgb; t = 0.3 + 3.6 * np.clip((l - a) / max(1, b - a), 0, 1) + 1.2 * (field(xx + 40 * seed, yy, 2.8, 602) - 0.5); t = np.where(s.on & (yy >= line - 1.2), t - 1.0, t); o.rgb[m] = tones(to, t)[m]; e = s.on & ~m & shifted(m, 0, 1); o.rgb[e] = (o.rgb[e] * 0.70); return o


class Land(Place):
    """A cave of the game's own, its ground laid anew: loam at the head, ash at the foot."""

    def __init__(self, name):
        super().__init__(name); self.X, self.Y = self.xx.astype(F), self.yy.astype(F); g = np.array([list(r) for r in self.map]); self.g = g; self.floor_t = np.isin(g, list("jh")); rock = self.area(self.at_("kb")); self.wall = rock | shifted(rock, 0, -8); self.floor = ~self.wall; self.stone[:] = True; self.rays[:] = 0; self.day[:] = 0; self.puffs, self.bath, self.stands, self.hot = [], [], [], np.zeros((self.H, self.W), F); self.ty, self.tx = np.mgrid[0:self.th, 0:self.tw]
        # the shade the walls throw on the ground is the game's own: how much darker it is there than its like
        l = cv2.GaussianBlur(self.img.mean(2), (0, 0), 1.2); s = np.ones_like(l)
        for c in "jh":
            m = self.area(self.at_(c)) & self.floor
            if m.any(): s[m] = np.clip(l[m] / np.percentile(l[m], 60), 0.45, 1.0)
        self.shade = np.where(s > 0.93, 1.0, s)

    def rounded(self, tiles, seed, sigma=4.6, sway=(5.0, 3.0)): return N.inside(tiles, self.X, self.Y, seed, sigma, sway)
    def lap(self, m, img, dark=0.70, side=0.86):
        """One ground over another: the upper one's edge throws a line of shade on the lower, under it and to its right."""
        m = m & self.floor; self.img[m] = img[m]; e = ~m & shifted(m, 0, 1) & self.floor; self.img[e] *= dark; e = ~m & shifted(m, 1, 0) & ~e & self.floor; self.img[e] *= side; return m

    def hung(self, letters, near, to, seed=401, most=0.42):
        """What hangs over the edge of a rock's top and a little way down its face: `near` tiles it comes from, `to` its tones."""
        X, Y = self.X, self.Y; b = self.area(self.at_(letters)); d = cv2.distanceTransform((~near).astype(np.uint8), cv2.DIST_L2, 5); k = cv2.resize(np.clip(1.15 - d / 6.0, 0, 1).astype(F), (self.W, self.H), interpolation=cv2.INTER_LINEAR); lum = self.img.mean(2); seen = self.wall & (lum > 26) & (shifted(b, 0, -8) | b); n = field(X, Y * 1.2, 7, seed) * 0.6 + field(X, Y, 3.2, seed + 1) * 0.4
        m = seen & (n > 0.80 - most * k) & (k > 0.05); t = 1.6 + 3.2 * (field(X, Y, 3.0, seed + 2) - 0.5) + 1.2 * (~shifted(m, 1, 1) & m) - 1.3 * (m & ~shifted(m, -1, -1)); self.img[m] = tones(to, np.clip(t, 0, len(to) - 1))[m]; e = ~m & shifted(m, 0, 1) & seen; self.img[e] *= 0.62

    def near(self, x, y, more=0): return any(abs(x - a) < w + more and abs(y - b) < d + more for (a, b, w, d) in self.stands)
    def stand(self, s, x, y, wide=10, deep=8, glow=None, light=None, shade=True):
        self.put(s, x / 16, y / 16, glow=glow, shade=shade); self.stands.append((x, y - deep / 2, wide, deep))
        if light: self.light(x, y - 6, *light)

    def clear(self):
        """The stage's own things give way to what stands here."""
        own = getattr(self, "own_", []); self.items = [i for i in own if not self.near(i[3], i[4], 4) and self.free(i[3], i[4])] + self.items

    def free(self, x, y): return True

    def animal(self, which, burnt, yaw, x, y, deep=0):
        """One of the backs, on its feet, or lying in the water up to its belly (`deep` rows of it)."""
        import mossback as M
        rgb, on, lit = M.looked(which, yaw, "stand", burnt); w, high, foot, mid = M.CANVAS; s = Sheet(w, high, mid, foot); s.rgb[:], s.on[:] = rgb, on
        if deep: s.on[foot - deep:] = False
        g_ = Sheet(w, high, mid, foot); g_.rgb[:], g_.on[:] = rgb, s.on & lit; self.put(s, x / 16, y / 16, glow=g_, shade=not deep); xs = np.nonzero(s.on.any(0))[0]
        if deep: self.bath.append((x + (xs.min() + xs.max()) / 2 - mid, y - deep - 1, (xs.max() - xs.min()) / 2 + 2.5))
        else: self.stands.append((x, y - 5, 18, 12))

    def grown(self, sheets, groups, seed, ok=lambda x, y: True, most=0.62):
        for (cx, cy, much) in groups:
            for i in range(much):
                a, r = 6.28 * h(i, cx, seed), 21 * (i > 0) * (0.45 + 0.55 * h(i, cy, seed + 1)); x, y = cx + np.cos(a) * r, cy + np.sin(a) * r * most
                if 0 <= int(y) < self.H and 0 <= int(x) < self.W and self.floor[int(y), int(x)] and self.floor[max(0, int(y) - 6), int(x)] and ok(x, y) and not self.near(x, y): self.put(sheets[int(h(i, cx + cy, seed + 2) * len(sheets))], x / 16, y / 16)

    def steam(self, v, colours=((204, 218, 216), (240, 246, 240)), a0=0.78):
        """Steam: thin veils that go up, lean, open and are gone, in two flat tones."""
        t = v.t
        for (x, y, k, big) in self.puffs:
            high = 50 * big; x0, x1, y0, y1 = max(0, int(x - 16 - v.x0)), min(v.W, int(x + 26 - v.x0)), max(0, int(y - high - v.y0)), min(v.H, int(y + 2 - v.y0))
            if x1 <= x0 or y1 <= y0: continue
            q = (slice(y0, y1), slice(x0, x1)); X, Y = v.xx[q].astype(F), v.yy[q].astype(F); u = np.clip((y - Y) / high, 0, 1); c = x + 9 * u + 4.5 * np.sin(Y / 8.5 + t * 1.3 + k * 9) * (0.3 + u); w = (1.6 + 6.5 * u) * big; d = np.abs(X - c) / w; n = field(X * 1.2 + 60 * k, Y * 0.8 + t * 15, 6.0, 395); body = (d < 1) & (n > 0.36 + 0.34 * u + 0.12 * d); core = (d < 0.55) & (n > 0.50 + 0.26 * u); l = np.clip(v.light[q], 0.45, 1.0); a = a0 * np.clip(u * 7, 0, 1) * (1 - u) ** 0.8; o = v.out[q]
            for m, c_ in ((body, colours[0]), (core, colours[1])): z = (a * 0.62)[..., None]; o[m] = (o * (1 - z) + np.array(c_, F) * l * z)[m]

    def caps(self):
        for f in glob.glob(os.path.join(REPO, "build", "shots", "stages", self.name_, "glow-*.png")): _, x, y, _, _ = os.path.basename(f)[:-4].split("."); self.light(int(x) * 16 + 8, int(y) * 16 + 10, 4.6, (0.30, 0.86, 0.74), 0.95)

    def frame(self, t=2.0, who=(), ambient=(0.40, 0.41, 0.47), x0=0, y0=0, w=None, high=None):
        self.who_ = who[0] if who else None
        things = [(y + 1, self.figure(f, s, t), x, y, None, False) for (x, y, f, s) in who]; self.moving(t, things)
        return self.picture(x0, y0, w, high, t, things, [(x, y - 6, 6.0, (0.62, 0.60, 0.60), 0.55) for (x, y, _, _) in who], ambient, day=0.0, paint=self.paint, air=self.air_, bloom=0.35)

    def figure(self, f, s, t): return sprite("sprites/explorer-%s-%d.*.png" % (f, s))

    def air_(self, v):
        """What is in the air; none of it goes over the explorer's face and hair."""
        before = v.out.copy(); self.air(v)
        if self.who_ is None: return
        x, y, f, s = self.who_; q = self.figure(f, s, v.t); a, b = np.nonzero(q.on); up = a < 0.62 * q.on.shape[0]; a, b = a[up] - q.oy + int(round(y)) - v.y0, b[up] - q.ox + int(round(x)) - v.x0; ok = (a >= 0) & (a < v.H) & (b >= 0) & (b < v.W); v.out[a[ok], b[ok]] = before[a[ok], b[ok]]

    def puff(self, v, x, y, r, a, k, colour, broad=1.35):
        """One soft puff, in three steps, its edge uneven."""
        o = v.out; q = (slice(max(0, int(y - r - v.y0)), max(0, min(v.H, int(y + r + 2 - v.y0)))), slice(max(0, int(x - broad * r - 1 - v.x0)), max(0, min(v.W, int(x + broad * r + 2 - v.x0)))))
        if o[q].size == 0: return
        X, Y = v.xx[q].astype(F), v.yy[q].astype(F); d = np.hypot((X - x) / (broad * r), (Y - y) / r) + 0.34 * (field(X + 50 * k, Y + 6 * v.t, 5.0, 395) - 0.5) * 2; z = a * np.where(d < 0.55, 1.0, np.where(d < 0.8, 0.66, np.where(d < 1.0, 0.33, 0.0))); o[q] = o[q] * (1 - z[..., None]) + np.array(colour, F) * np.clip(v.light[q], 0.5, 1.0) * z[..., None]

    def moving(self, t, things): pass

    def walk(self, t, pace=58.0):
        """The explorer going along this place's way, and back: where, which way they look, and which step."""
        P = np.array(self.WAY, float); d = np.r_[0, np.cumsum(np.hypot(*(P[1:] - P[:-1]).T))]; far = (t * pace) % (2 * d[-1]); back = far > d[-1]; q = 2 * d[-1] - far if back else far; k = min(len(P) - 2, int(np.searchsorted(d, q, side="right")) - 1); u = (q - d[k]) / (d[k + 1] - d[k]); x, y = P[k] + (P[k + 1] - P[k]) * u; dx, dy = (P[k + 1] - P[k]) * (-1 if back else 1); return x, y, ("East" if dx > 0 else "West") if abs(dx) >= abs(dy) else ("South" if dy > 0 else "North"), 1 + int(t * pace / 5.2) % 8


# ------------------------------------------------------------------------------------------------------------ 1: the lagoon

MILK = ramp("#b4e6da", "#8fd6d0", "#6cc2c6", "#50abb9", "#3b93ab", "#2c7d9b", "#22698a")


class Lagoon(Land):
    """
    Warm water on black sand, in the game's own rock. The second round (27 December 2026): "I like both suggested biomes but they need a little visual work - especially waterfall one". Its water comes out of the rock by the block now (springrock.py), nothing of it runs over the top; the water has one clear edge and goes over from
    pale to deep in even steps; the steam is the Blushgrove's soft puffs; lotuses stand where it is still.
    """
    SEEN = 176; WHO = (84, 352, "East", 0); AMBIENT = (0.42, 0.43, 0.50); WAY = ((92, 296), (80, 326), (90, 362), (118, 406), (172, 424), (226, 420), (270, 430), (322, 418), (352, 392), (366, 360)); SPRINGS = ((10, 14, 3, 0), (14, 14, 1, 2), (4, 16, 1, 4))

    def __init__(self):
        self.name_ = "lagoon"; super().__init__("lagoon"); X, Y, th, tw, ty, tx = self.X, self.Y, self.th, self.tw, self.ty, self.tx; self.own_, self.items = self.items, []
        n = lambda size, seed: field(tx * 1.0 + 20, ty * 1.0 + 20, size, seed) - 0.5; blob = lambda x, y, a, b: ((tx + 0.5 - x) / a) ** 2 + ((ty + 0.5 - y) / b) ** 2 < 1
        W_ = (blob(12.6, 17.8, 5.0, 4.6) | blob(17.0, 20.2, 4.8, 3.4) | blob(9.6, 20.8, 3.9, 3.0) | blob(14.0, 22.8, 3.6, 2.2) | (ty == 16) & (tx >= 3) & (tx <= 4)) & self.floor_t; isle = blob(14.5, 20.6, 2.25, 1.30); self.water_t = W_ & ~isle; self.fronts = [(x + i, y - 1) for (x, y, n_, _) in self.SPRINGS for i in range(n_)]
        # the grounds: black sand about the water, loam lapping over it from above, ash blown over it from below
        near = cv2.distanceTransform((~self.water_t).astype(np.uint8), cv2.DIST_L2, 5); black = self.floor_t & ((near < 4.6 + 3.4 * n(5.0, 611)) | (self.g == "h") & (ty < 27)); loam = self.floor_t & (self.g == "j") & ~(near < 2.6); ash = self.floor_t & ~loam & ~((near < 5.0 + 4.0 * n(4.0, 612)) | (ty < 25.0 + 6 * n(4.0, 613)))
        img = self.sand(X, Y); self.img[self.floor] = img[self.floor]; D = self.rounded(ash, 614); toothed = D + 5.0 * (N.hash_(np.floor(X / 2), Y, 615) - 0.5) > 0; self.img[toothed & self.floor] = N.ash(X, Y)[toothed & self.floor]
        dark = V.whole(self.floor_t & ~loam & (near > 1.5) & (n(3.2, 641) > 0.17), 1); Dd = self.rounded(dark, 642) + 4.0 * (N.hash_(np.floor(X / 2), Y, 643) - 0.5) > 0; self.img[Dd & self.floor] *= np.array([0.80, 0.80, 0.84], F)                       # the sand lies darker here and there, as the beach's does
        self.lap(self.rounded(loam | (~self.floor_t & (cv2.dilate(loam.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0)), 616) + 2.4 * (N.hash_(X, np.floor(Y / 2), 617) - 0.5) > 0, N.loam(X, Y))
        # moss: over the loam by the glowcaps, and down on to the black sand in patches where it is damp
        by = cv2.distanceTransform(self.floor_t.astype(np.uint8), cv2.DIST_L2, 5); M = self.floor_t & (near > 1.6) & ((n(3.6, 618) + 0.20 * (by < 2.0) + 0.12 * np.clip((20 - ty) / 10.0, -1, 1)) > 0.24) & (ty < 27); self.img = N.laid(self.img, V.whole(M, 1), N.moss, X, Y, 619, self.floor)
        # the water and its shore: the sand wet before it, one clear line where they meet, and a little of the chalk it carries dried on the sand
        pool = self.water_t | (~self.floor_t & (shifted_t(self.water_t, 0, -1))); D = self.rounded(pool, 620, 5.6, (6.0, 3.0)); whole = cv2.morphologyEx(((D > 0) & self.floor).astype(np.uint8), cv2.MORPH_OPEN, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (9, 9))) > 0; D = np.where((D > 0) & ~whole, -1.0, D); self.D = D; self.water = whole; wet = (D <= 0) & (D > -6.0 - 3 * (field(X, Y, 15, 621) - 0.5) * 2) & self.floor; self.img[wet] *= np.array([0.70, 0.72, 0.78], F)
        chalk = (D <= -1.2) & (D > -5.5) & (field(X, Y, 4.5, 623) > 0.66) & (N.hash_(X, Y, 624) < 0.75) & self.floor; self.img[chalk] = self.img[chalk] * 0.62 + np.array([170, 192, 188], F) * 0.38
        self.depth = np.clip((D + 5 * (field(X, Y, 30, 626) - 0.5)) / 46.0, 0, 1); self.bed = V.pick(MILK, self.depth * 6.0); self.waves = V.Sea(28, None, 5, 9.0)
        self.img[self.floor] *= self.shade[self.floor][..., None]; self.hung("kb", M | loam, MOSS_, 401, 0.34)
        for (x, y, n_, seed) in self.SPRINGS: SR.damp(self.img, x * 16, (y - 1) * 16, n_, self.wall, seed); self.light(x * 16 + 8 * n_, y * 16 + 2, 2.2 + 0.5 * n_, (0.72, 0.94, 0.98), 0.58)
        # boulders, by twos and threes and one great one on the island; some stand in the water, two at the fall's foot
        rocks = [sprite("sprites/strand-boulder-%d.*.png" % k) for k in range(7)] + [sprite("sprites/sea-rock-%d.*.png" % k) for k in (3, 7)]; self.foot = np.zeros((self.H, self.W), bool)
        for (k, x, y, m) in ((8, 152, 240, 1), (3, 162, 247, 0), (7, 214, 239, 1), (0, 88, 282, 1), (1, 340, 292, 1), (5, 356, 302, 0), (2, 322, 246, 1), (6, 52, 330, 1), (4, 286, 420, 0), (7, 302, 426, 1), (5, 148, 404, 1), (0, 164, 412, 0), (3, 62, 398, 0), (8, 96, 300, 0)):
            q = tinted(rocks[k], LAVA); q = mossed(q, k + int(x)) if m else q; self.stand(self.sunk(q, x, y) if D[int(y) - 3, int(x)] > 0 else q, x, y, 11, 9)
        big = tinted(G.stone(9, 14.0, 20, False), LAVA); self.stand(mossed(big, 4, 0.52), 238, 332, 18, 10); q = tinted(G.stone(4, 9.0, 11, False), LAVA); self.stand(mossed(q, 6), 257, 340, 10, 8); self.put(tinted(sprite("sprites/strand-boulder-2.*.png"), LAVA), 214 / 16, 336 / 16); self.put(sprite("sprites/fern-1.*.png"), 224 / 16, 343 / 16); self.put(sprite("sprites/bush-0.*.png"), 248 / 16, 350 / 16)
        self.foot_d = cv2.distanceTransform((~self.foot).astype(np.uint8), cv2.DIST_L2, 5); self.under = shifted(self.foot, 0, 3) | shifted(self.foot, 1, 5) | shifted(self.foot, -1, 4)
        # who lies in it, and light: the water shines a little by itself, as warm water full of chalk does
        self.animal(0, False, 90, 150, 322, 2); self.animal(0, True, 270, 296, 348, 2); self.animal(2, False, 0, 208, 386, 2)
        for (x, y, r, a) in ((200, 270, 6.6, 0.85), (276, 324, 6.0, 0.78), (156, 338, 5.4, 0.74), (222, 372, 5.0, 0.68)): self.light(x, y, r, (0.38, 0.72, 0.76), 0.86 * a)
        self.stands += [(84, 348, 14, 12)]; self.vents = [(150, 300), (262, 292), (300, 326), (216, 366), (120, 340), (196, 262)]
        ferns = [sprite("sprites/fern-%d.*.png" % k) for k in range(3)]; gold = [recoloured(s, GOLD_LEAF) for s in ferns]; reeds = [sprite("sprites/reeds-%d.*.png" % k) for k in range(3)]; ok = lambda x, y: D[int(y), int(x)] < -5
        self.grown(ferns, ((60, 246, 3), (330, 226, 4), (44, 300, 3), (58, 366, 3)), 631, ok); self.grown(gold, ((372, 350, 4), (306, 454, 4), (200, 440, 3), (120, 420, 3)), 632, ok); self.grown(reeds, ((332, 364, 5), (112, 392, 3), (252, 400, 3)), 633, lambda x, y: -12 < D[int(y), int(x)] < -2)
        lotus = [sprite("sprites/lotus-%d.%s.png" % (k, w_)) for (k, w_) in ((0, "9.21"), (1, "8.21"), (2, "8.21"))]; pads = [sprite("sprites/lily-pads-%d.*.png" % k) for k in range(4)]
        for (s_, x, y) in ((lotus[0], 140, 378), (lotus[2], 164, 384), (pads[1], 152, 372), (pads[0], 124, 366), (pads[2], 178, 374), (lotus[1], 306, 300), (pads[3], 292, 306), (pads[0], 318, 312)):
            if D[y - 3, x] > 5: self.put(s_, x / 16, y / 16, shade=False)
        amber = [(sprite("sprites/amber-%d.[0-9]*.png" % k), sprite("sprites/amber-%d-glow.*.png" % k)) for k in range(4)]
        for (k, x, y) in ((1, 382, 332), (2, 254, 458), (3, 196, 522), (0, 330, 530)):
            if self.floor[y, x]: self.stand(amber[k][0], x, y, 7, 6, amber[k][1], (3.4, (0.98, 0.60, 0.22), 0.85))
        self.caps(); self.clear()

    def sunk(self, s, x, y):
        """A stone that stands in the water: its foot rounded off, the lowest of it under water and the row over that wet. The pool is told its shape, and the water lies round that and no other."""
        o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:], o.rgb[:] = s.on, s.rgb; ys, xs = np.nonzero(s.on); low, mid, half = ys.max(), (xs.min() + xs.max()) / 2, (xs.max() - xs.min() + 1) / 2; yy, xx = np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]]; o.on &= low - yy + 0.5 >= 6.0 * np.abs((xx - mid) / half) ** 2.6
        foot = np.where(o.on, yy, -99).max(0); d = foot[xx] - yy; q = o.on & (d < 2); o.rgb[q] = o.rgb[q] * 0.42 + np.array([64, 140, 156], F) * 0.58; q = o.on & (d >= 2) & (d < 4); o.rgb[q] = o.rgb[q] * 0.66; a, b = np.nonzero(o.on & (d < 8)); a, b = a - s.oy + int(y), b - s.ox + int(x); ok = (a >= 0) & (a < self.H) & (b >= 0) & (b < self.W); self.foot[a[ok], b[ok]] = True; return o

    def free(self, x, y): return self.D[min(self.H - 1, y - 3), min(self.W - 1, x)] < -9

    def sand(self, X, Y):
        """Black sand, the wind's long curves in it as on the game's beach."""
        broad = 0.62 * field(X, Y * 1.25, 66, 3) + 0.38 * field(X, Y * 1.2, 25, 4) - 0.5; way = Y + 0.42 * X + 26 * field(X, Y, 58, 5) + 7 * field(X, Y, 19, 6); wave = np.sin(way * 2 * np.pi / 7.0); there = V.smooth(0.36, 0.56, field(X, Y * 1.3, 40, 7)); t = 3.4 + 1.5 * broad + there * (0.95 * (wave > 0.72) - 0.85 * (wave < -0.80)); f = specks(X.astype(int), Y.astype(int), 21); return tones(BLACK_SAND, np.where(f > 0.994, 6.4, np.where(f < 0.004, 1.0, t)))

    def paint(self, v):
        t = v.t; m = self.water[v.q]; D = self.D[v.q]; V.water(v, m, self.bed[v.q], self.depth[v.q], self.waves, t, MILK, ((186, 232, 226), (238, 252, 248)), v.x0, v.y0, 1.50, 1.2, show=0.05, calm=0.86); X, Y = v.xx, v.yy
        lap = D + 0.8 * np.sin(X / 5.0 + t * 1.3) + 0.7 * np.sin(Y / 4.3 - t * 1.1); e = m & (lap < 1.5); v.img[e] = np.array([214, 243, 234], F); e = m & (lap >= 1.5) & (lap < 3.2); v.img[e] = v.img[e] * 0.72 + np.array([170, 226, 216], F) * 0.28                                                                                # one line of light where it meets the sand
        for n, (bx, by, r) in enumerate(self.bath):
            for k in range(2): u = (t * 0.30 + 0.5 * k + 0.3 * n) % 1.0; d = np.hypot((X - bx) / (r + 7 * u), (Y - by) / ((r + 7 * u) * 0.42)); q = m & (np.abs(d - 1) < 0.9 / (r + 7 * u)) & (specks(v.xx // 3, v.yy, 393 + k) > 0.25 + 0.5 * u); v.img[q] = v.img[q] * (0.4 + 0.4 * u) + np.array([222, 246, 240], F) * (0.6 - 0.4 * u)
            q = m & (((X - bx) / (r + 1)) ** 2 + ((Y - by - 1) / (r * 0.40)) ** 2 < 1); v.img[q] *= 0.74
        f = self.foot_d[v.q]; q = m & self.under[v.q] & (f > 0); v.img[q] *= 0.80; q = m & (f > 0) & (f < 1.7 + 0.5 * np.sin(t * 1.7 + X * 0.35)) & (specks(v.xx // 2, v.yy + int(t * 3), 397) > 0.16); v.img[q] = v.img[q] * 0.25 + np.array([206, 240, 232], F) * 0.75                                   # round a stone the water lies as the stone does
        for k in range(2): u = (t * 0.28 + 0.5 * k) % 1.0; q = m & (np.abs(f - 2.5 - 8 * u) < 0.7) & (specks(v.xx // 3, v.yy, 393 + k) > 0.35 + 0.5 * u); v.img[q] = v.img[q] * (0.5 + 0.5 * u) + np.array([206, 240, 232], F) * (0.5 - 0.5 * u)
        for n, (bx, by) in enumerate(self.vents):                                                                                  # and where it wells up, warm, small bubbles come and break
            for k in range(7): u = (t * 0.7 + h(k, n, 81)) % 1.0; x, y = bx + 10 * (h(k, n, 82) - 0.5) * 2, by + 6 * (h(k, n, 83) - 0.5) * 2 - 2 * u; q = m & (np.hypot(X - x, (Y - y) * 1.2) < 0.5 + 0.8 * u * (h(k, n, 84) > 0.4)); v.img[q] = v.img[q] * (0.2 + 0.6 * u ** 3) + np.array([222, 248, 242], F) * (0.8 - 0.6 * u ** 3)
        g_ = np.clip(0.48 - D * 0.010, 0.32, 0.48); v.glow[m] = np.maximum(v.glow[m], g_[m])

    def moving(self, t, things):
        for (x, y, n_, seed) in self.SPRINGS: SR.lay(things, n_, int(t * 12) % SR.N, x * 16 + n_ * 8, y * 16, seed)

    def air(self, v):
        """Steam, as the Blushgrove's spring has it: soft puffs that rise off the water one after another, grow, and are gone; and a little mist where a spring breaks."""
        t = v.t; o = v.out; X, Y = v.xx.astype(F), v.yy.astype(F); puffs = []
        for k in range(26):
            u = (t * 0.10 + h(k, 1, 91)) % 1.0; x, y = 222 + (h(k, 2, 91) - 0.5) * 230, 312 + (h(k, 3, 91) - 0.5) * 124; puffs.append((x + 6 * np.sin(u * 5 + k) * u, y - 46 * u, 4.0 + 13 * u, 0.17 * np.sin(np.pi * u) ** 0.8, k)) if self.D[int(np.clip(y, 0, self.H - 1)), int(np.clip(x, 0, self.W - 1))] > 2 else None
        for (x, y, n_, seed) in self.SPRINGS:
            for k in range(3 + 2 * n_): u = (t * 0.30 + h(k, seed, 92)) % 1.0; puffs.append((x * 16 + 16 * n_ * h(k, seed, 93), y * 16 + 6 - 9 * u, 2.5 + 3.5 * u, 0.13 * np.sin(np.pi * u) ** 0.8, k + 40))
        for (x, y, r, a, k) in puffs: self.puff(v, x, y, r, a, k, (226, 240, 236))


# ------------------------------------------------------------------------------------------------------------ 2: the silver meadow

SILVER = np.array([[66, 92, 104], [86, 117, 126], [106, 140, 146], [125, 160, 162], [146, 181, 177], [174, 205, 196], [208, 230, 218]], F)
MINT = ramp("#4d7482", "#6b98a4", "#93bfc3", "#bcdcd9", "#e0f4ed", "#fbfffa")
EMBER = ramp("#4a1c26", "#7a2628", "#ab3828", "#d4522a", "#ee7830", "#fda548", "#ffd884")


def by_light(c, ramp_, low, high):
    """Colours to others as light as they are: `low` and `high` what is darkest and lightest among them."""
    l = c.astype(F) @ np.array([0.30, 0.59, 0.11], F); t = np.clip((l - low) / (high - low), 0, 1) * (len(ramp_) - 1); a = np.floor(t).astype(int).clip(0, len(ramp_) - 2); r = np.asarray(ramp_, F); return r[a] + (r[a + 1] - r[a]) * (t - a)[..., None]


def green(c): c = c.astype(F); return (c[..., 1] > c[..., 0] + 5) & (c[..., 1] > c[..., 2] + 5) | (c[..., 1] > c[..., 0] + 14)


def leaves(s, to, all_=False):
    """A picture of the game's own whose leaves are of another colour; its wood stays."""
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:], o.rgb[:] = s.on, s.rgb; m = s.on & (green(s.rgb) | all_); l = s.rgb.astype(F) @ np.array([0.30, 0.59, 0.11], F); a, b = np.percentile(l[m], 3), np.percentile(l[m], 98); o.rgb[m] = tones(to, np.clip((l - a) / (b - a), 0, 1) * (len(to) - 1))[m]; o.leaf = m; return o


def ember_tree(seed=0):
    """
    One old tree that kept its fire: six tiles across; another for each seed, its boughs the other way about and its clumps moved a little. Its trunk is a few strands that turn round one another once, a bough to each; its crown the leaves of the game's own trees, clump over clump, dark red in their shade and like coals where the light would lie. Gives what stands, and what of it shines.
    """
    from cozy import crown_of
    from solid import join, limbs, seen
    R, HH, MID, n_ = 7.6, 44, -11.0, 4; way_ = -1.0 if seed % 2 else 1.0; lean = lambda z: way_ * 2.6 * np.sin(np.clip(z, 0, HH) / 15.0); moved = lambda k, j: 0.0 if seed == 0 else 5.0 * (h(k, j, 881 + seed) - 0.5)
    def about(x, y, z): u, v = x - lean(z), (y - MID) / 0.86; return np.hypot(u, v) + 1e-6, np.arctan2(v, u) - way_ * 2.3 * (np.clip(z, 0, HH) / HH) ** 0.95
    ways = [np.pi / 2 + 2 * np.pi * k / n_ + 0.5 for k in range(n_)]; boughs = [[(0, MID, 26, 5.2), (-12, MID + 2, 37, 4.2), (-27, MID + 2, 47, 3.0)], [(1, MID, 27, 5.2), (13, MID + 2, 37, 4.2), (29, MID + 1, 46, 3.0)], [(-1, MID - 1, 32, 5.0), (-5, MID - 2, 50, 3.6), (-9, MID - 2, 62, 2.6)], [(2, MID, 32, 5.0), (8, MID - 1, 50, 3.6), (13, MID - 2, 60, 2.6)]]; boughs = [[(way_ * a, b, c, r) for (a, b, c, r) in q] for q in boughs]
    def f(x, y, z):
        r, th = about(x, y, z); ridge = np.abs(np.cos(n_ / 2 * th)); wide = R * (1 + 0.75 * np.exp(-np.maximum(z, 0) / 6.0) - 0.16 * np.clip(z / HH, 0, 1)); d = np.maximum((r - wide * (0.78 + 0.26 * ridge ** 0.8)) * 0.80, z - HH)
        for (k, a) in enumerate(ways): q = lambda w, zz, t: (w * np.cos(a - 0.02 * w), MID + 0.84 * w * np.sin(a - 0.02 * w), zz, t); d = join(d, limbs((x, y, z), [q(5, 8, 3.8), q(11, 2.8, 3.2), q(18 + 3 * (k % 2), -1.4, 1.5)], 1.6), 2.8)
        for b in boughs: d = join(d, limbs((x, y, z), b, 2.4), 3.6)
        return d
    def bark(x, y, z, n): r, th = about(x, y, z); ridge = np.abs(np.cos(n_ / 2 * th)); g = field(th * 6 + 60, z * 0.14 + 40, 2.0, 5); return 0.2 - 1.5 * np.clip(1 - ridge / 0.30, 0, 1) + 0.7 * (g > 0.66) - 0.7 * (g < 0.34)
    t = seen(f, 96, 34, 14, 66, ramp("#2c252c", "#3b3138", "#4e4145", "#665455", "#846c68", "#a58b80"), bark, base=1.0, close=1.3); W, H, ox, oy = 152, 128, 76, 112; s = Sheet(W, H, ox, oy); a, c = np.nonzero(t.on); v, w = a - t.oy + oy, c - t.ox + ox; ok = (v >= 0) & (v < H) & (w >= 0) & (w < W); s.on[v[ok], w[ok]] = True; s.rgb[v[ok], w[ok]] = t.rgb[a[ok], c[ok]]; leaf = np.zeros((H, W), bool); tone = np.zeros((H, W), F)
    for (cx, cy, kind, own) in ((-4, 86, "A", 1), (24, 80, "C", 3), (-30, 78, "C", 13), (8, 70, "A", 5), (-16, 66, "A", 17), (36, 60, "C", 7), (-40, 58, "C", 21), (20, 54, "A", 11), (-24, 50, "A", 19), (0, 56, "C", 23)):
        cx, cy = way_ * cx + moved(cx + 50, 1), cy + 0.7 * moved(cx + 50, 2); m, rgb = crown_of(own + 24 * seed, kind); l = rgb @ np.array([0.30, 0.59, 0.11], F); lo, hi = np.percentile(l[m], 3), np.percentile(l[m], 98); hh, ww = m.shape; y0, x0 = int(oy - cy - hh / 2), int(ox + cx - ww / 2); a, c = np.nonzero(m); v, w = a + y0, c + x0; ok = (v >= 0) & (v < H) & (w >= 0) & (w < W); near = np.zeros((H, W), bool); near[v[ok], w[ok]] = True
        dark = np.zeros_like(near)
        for d in range(1, 4): dark |= shifted(near, 0, d) | shifted(near, 1, d) | shifted(near, -1, d)
        e = (dark | shifted(near, 3, 2)) & leaf & ~near; tone[e] -= 1.6; round_ = 0.9 * ((x0 + ww / 2 - w[ok]) / ww + (y0 + hh / 2 - v[ok]) / hh); tone[v[ok], w[ok]] = (np.clip((l - lo) / (hi - lo), 0, 1) * 3.9)[a[ok], c[ok]] + 0.45 + 1.5 * round_ + 0.022 * (cy - 66) - 0.010 * cx; leaf |= near
    n, part = cv2.connectedComponents((~leaf).astype(np.uint8), connectivity=4)
    for k in range(1, n):
        m = part == k
        if m.sum() < 40: leaf |= m; tone[m] = 0.4
    s.on |= leaf; s.rgb[leaf] = tones(EMBER, np.clip(tone, 0, 6))[leaf]; g = Sheet(W, H, ox, oy); g.on[:] = leaf & (tone > 3.0); g.rgb[:] = s.rgb; return s, g


class Silver(Land):
    """
    What grew where ash fell on moss long ago: a meadow of silver, with one tree in it that kept its fire. The second round (27 December 2026): "they need a little visual work"; "flower in silver we can make much more suited for the area and much more interesting and enchanting looking!". Its lamps are flowers of its own now (silverbloom.py):
    clocks of seeds, every seed a point of light, some of which lift off as one goes by; and under the tree, where its leaves fall, cups of silver that have shut an ember in. The meadow lies in patches as the green one does, darker here and paler there, and ash and silver lie strewn in each other where they meet.
    """
    SEEN = 172; TREE = (262, 372); WHO = (176, 398, "East", 0); AMBIENT = (0.44, 0.48, 0.60); WAY = ((88, 300), (130, 316), (138, 372), (190, 398), (244, 404), (300, 404), (332, 398), (338, 350), (322, 300))

    def __init__(self):
        self.name_ = "silver"; super().__init__("silver"); X, Y, th, tw, ty, tx = self.X, self.Y, self.th, self.tw, self.ty, self.tx; self.own_, self.items = self.items, []; grass_t = np.isin(self.g, list('"*')); self.floor_t |= grass_t; c_, lab_ = cv2.connectedComponents((self.floor_t & ~grass_t).astype(np.uint8), connectivity=4); grass_t |= np.isin(lab_, [i for i in range(1, c_) if (lab_ == i).sum() < 6]); self.grass_t = grass_t; n = lambda size, seed: field(tx * 1.0 + 20, ty * 1.0 + 20, size, seed) - 0.5; far_ = lambda q: cv2.distanceTransform((~q).astype(np.uint8), cv2.DIST_L2, 5)
        # the game's own grass, its blades and all, silver; greener toward the moss. Its edge is round and still close to its tiles, as every patch's is to be; a little of the grass's own tile fills in where the edge bows out
        area = self.area({(x, y) for y, x in zip(*np.nonzero(grass_t))}).astype(np.uint8); own = green(self.img) & (cv2.erode(area, np.ones((3, 3), np.uint8)) > 0); a, b = Y.astype(int) % 16, X.astype(int) % 16; tile = np.array([[74, 120, 48], [92, 142, 54], [110, 162, 60], [130, 182, 70], [156, 204, 92]], F)[N.GRASS[a, b]]; img = np.where(own[..., None], self.img, tile); mean = img[own].mean(0); img = mean + (img - mean) * 0.78
        D = self.rounded(grass_t | (~self.floor_t & (cv2.dilate(grass_t.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0)), 750, 5.2, (6.0, 2.6)); m = (D + 3.4 * (N.hash_(X, np.floor(Y / 3), 751) - 0.5) + 1.6 * (N.hash_(np.floor(X / 2), Y, 752) - 0.5) > 0) & self.floor
        silver = by_light(img, SILVER, 58, 226); moss_ = by_light(img, ramp("#22382c", "#35543a", "#4f7446", "#729552", "#9ab865", "#c6d98a"), 58, 226); k = np.clip((13.6 - Y / 16) / 3.0 + 1.2 * (field(X, Y, 40, 701) - 0.5), 0, 1)[..., None]; k = np.floor(k * 6 + 0.5) / 6; grass = silver * (1 - k) + moss_ * k; self.grass = m
        rest = green(self.img) & (cv2.dilate(area, np.ones((9, 9), np.uint8)) > 0) & ~self.floor & (Y > 12 * 16); self.img[rest] = by_light(self.img, SILVER, 58, 226)[rest] * 0.8; self.shade = np.where(cv2.distanceTransform((~self.wall).astype(np.uint8), cv2.DIST_L2, 3) > 6, 1.0, self.shade)   # (what of its green hung at the rock, and the shade its old edge threw)
        # it lies in patches, as the green meadows do: darker here, and there paler, as if there had been frost; a few tiles each, their edge soft, the blades of the one in the other
        far = lambda q: cv2.distanceTransform((~q).astype(np.uint8), cv2.DIST_L2, 5); inner = far(~grass_t) > 1.2; dark = np.zeros_like(grass_t)
        for (cx, cy, rx, ry) in ((5.0, 17.6, 2.7, 2.0), (7.6, 19.2, 2.1, 1.8), (4.6, 20.4, 1.7, 1.6), (17.0, 25.0, 2.8, 1.6), (19.9, 23.4, 2.2, 1.7), (21.6, 21.6, 1.6, 1.8), (20.2, 15.6, 2.4, 1.6), (22.4, 17.0, 1.7, 1.5), (12.0, 16.4, 1.8, 1.3)): dark |= np.hypot((tx + 0.5 - cx) / rx, (ty + 0.5 - cy) / ry) < 1
        dark = V.whole(dark & inner, 1); pale = V.whole(inner & (n(4.4, 731) > 0.15) & (far(dark) > 1.5) & (ty > 14), 1)
        for (T, seed, tint, share) in ((dark, 735, (74, 102, 116), 0.36), (pale, 732, (214, 232, 228), 0.18)):
            q = self.rounded(T, seed) + 3.4 * (N.hash_(X, np.floor(Y / 3), seed + 1) - 0.5) + 2.0 * (N.hash_(np.floor(X / 2), Y, seed + 2) - 0.5) > 0; grass[q] = grass[q] * (1 - share) + np.array(tint, F) * share
        # the grounds beside it, and where they meet each lies in the other: ash in the grass, a tuft of silver on the ash
        L, A = N.loam(X, Y), N.ash(X, Y); other = self.floor & ~m; loam_side = np.repeat(np.repeat(ty < 16, 16, 0), 16, 1); self.img[other] = np.where(loam_side[..., None], L, A)[other]; self.img[m] = grass[m]; e = other & shifted(m, 0, 1); self.img[e] *= 0.62; e = other & shifted(m, 0, 2) & ~e; self.img[e] *= 0.84
        bare = V.whole(inner & (ty > 17) & (n(3.0, 741) > 0.20) & (far_(self.g == "h") < 8) & ~((abs(tx - 13) < 4) & (abs(ty - 19) < 4)) & ~((tx < 14) & (ty > 22)) & (np.hypot(tx - 16.4, ty - 22.6) > 4.2), 1); c_, lab_ = cv2.connectedComponents(bare.astype(np.uint8), connectivity=4); bare &= np.isin(lab_, [i for i in range(1, c_) if (lab_ == i).sum() > 4]); Db = self.rounded(bare, 742) + 5.0 * (N.hash_(X, np.floor(Y / 2), 743) - 0.5) > 0; q = Db & m; self.img[q] = A[q]; e = q & shifted(m & ~q, 0, 1); self.img[e] *= 0.70; self.grass = m = m & ~q; self.bare = q
        by = cv2.distanceTransform(self.floor_t.astype(np.uint8), cv2.DIST_L2, 5); M = (self.g == "j") & (n(3.6, 618) + 0.22 * (by < 2.0) > 0.16); self.img = N.laid(self.img, V.whole(M, 1), N.moss, X, Y, 619, self.floor); self.shade[m] = 1.0; self.img[self.floor] *= self.shade[self.floor][..., None]; self.hung("kb", M | (self.g == "j"), MOSS_, 401, 0.34); self.hung("kb", grass_t & (ty > 13), ramp("#38504f", "#47645f", "#5a7a70", "#749684", "#98b69c"), 451, 0.10)
        # the tree, and what has fallen from it
        hx, hy = self.TREE; s, g_ = ember_tree(); self.stand(s, hx, hy, 24, 16, g_); self.light(hx, hy - 20, 9.5, (1.0, 0.54, 0.26), 0.95); self.light(hx, hy + 6, 5.0, (1.0, 0.58, 0.28), 0.55)
        far = np.hypot((X - hx) / 1.15, (Y - hy + 4) * 1.35); drop = (m | self.bare) & (N.hash_(np.floor(X / 2), Y, 703) < 0.16 * np.clip(1.05 - far / 64.0, 0, 1) ** 1.3); self.img[drop] = tones(EMBER, 2.6 + 3.2 * N.hash_(np.floor(X / 2), Y, 704))[drop]; self.hot[drop & (N.hash_(np.floor(X / 2), Y, 704) > 0.4)] = 0.7
        trees = [leaves(sprite("sprites/birch-0.*.png"), MINT), leaves(sprite("sprites/birch-1.*.png"), MINT), leaves(sprite("sprites/broadleaf-0.*.png"), MINT), leaves(sprite("sprites/broadleaf-2.*.png"), MINT)]
        for (k, x, y) in ((2, 66, 300), (0, 110, 268), (1, 40, 336), (1, 372, 296), (3, 336, 252), (0, 58, 396), (2, 344, 400)): self.stand(trees[k], x, y, 15 if k > 1 else 12, 10)
        # its lamps: one low flower, in drifts. By the tree each has shut an ember in; farther off there is cold light in it, as of the moon
        looks = ((1.0, 0.3, 0.74, 0), (1.0, 0.6, 0.64, 1), (0.55, 0.2, 0.70, 2), (0.0, 0.4, 0.68, 3), (0.80, 0.4, 0.58, 4)); warm = [SB.emberheart(*q) for q in looks]; cold = [SB.emberheart(*q, heart=SB.MOON, petal=SB.PALE) for q in looks]
        for (k, x, y) in ((0, 226, 392), (1, 239, 403), (2, 298, 398), (0, 310, 388), (3, 212, 382), (1, 284, 412), (3, 236, 372), (0, 256, 414), (4, 326, 398)):
            if (m | self.bare)[y - 2, x] and not self.near(x, y, -3): q = warm[k]; self.put(q, x / 16, y / 16, glow=q.shine); self.stands.append((x, y - 3, 6, 4)); self.light(x, y - 5, 2.0, (1.0, 0.62, 0.32), 0.50 if k < 3 else 0.25, 0.06)
        for (k, x, y) in ((0, 150, 334), (1, 166, 342), (4, 138, 350), (0, 156, 356), (2, 120, 352), (3, 181, 332), (1, 100, 330), (3, 108, 344), (2, 172, 326), (4, 176, 354), (0, 210, 446), (1, 226, 440), (4, 243, 450), (2, 196, 436), (3, 258, 442), (0, 300, 292), (1, 316, 300), (4, 331, 312), (2, 286, 300), (0, 374, 366), (1, 388, 354), (4, 361, 378), (3, 347, 366), (0, 204, 270), (4, 190, 280), (1, 219, 280), (3, 228, 268), (1, 98, 434), (0, 112, 426), (4, 127, 438), (3, 84, 438), (2, 60, 330), (4, 74, 322), (1, 362, 268), (3, 376, 262)):
            if m[y - 2, x] and not self.near(x, y, -3): q = cold[k]; self.put(q, x / 16, y / 16, glow=q.shine); self.stands.append((x, y - 3, 6, 4)); self.light(x, y - 6, 2.9 if k < 2 else 2.4, (0.56, 0.72, 1.0), (0.44, 0.40, 0.32, 0.14, 0.34)[k], 0.05)
        # trios of the smallest of them, no higher than the grass: painted into it, one tile in ten, as the green meadow has its own
        for (y, x) in zip(*np.nonzero(inner & (ty > 13))):
            if h(x, y, 761) > 0.13 or self.near(x * 16 + 8, y * 16 + 10, 1): continue
            for i in range(3):
                a, b = x * 16 + 3 + int(9 * h(x, i, 762 + y)), y * 16 + 3 + int(9 * h(y, i, 763 + x))
                if not m[b - 1:b + 3, a - 1:a + 2].all(): continue
                self.img[b + 1, a:a + 2] *= 0.72; self.img[b + 2, a] *= 0.80
                for (dx, dy, c) in ((0, -1, (240, 248, 246)), (-1, 0, (222, 236, 238)), (1, 0, (196, 214, 222)), (0, 1, (180, 200, 212)), (0, 0, (255, 206, 120) if i == 0 else (206, 216, 255))): self.img[b + dy, a + dx] = c
                self.hot[b - 1:b + 2, a] = np.maximum(self.hot[b - 1:b + 2, a], 0.42); self.hot[b, a - 1:a + 2] = np.maximum(self.hot[b, a - 1:a + 2], 0.42); self.hot[b, a] = 0.85
        ferns = [leaves(sprite("sprites/fern-%d.*.png" % k), MINT) for k in range(3)]; low = [leaves(sprite("sprites/bush-%d.*.png" % k), MINT) for k in range(3)]; ok = lambda x, y: m[int(y) - 1, int(x)]
        self.grown(ferns, ((140, 296, 3), (320, 424, 3), (238, 300, 3), (78, 356, 3), (352, 332, 3)), 712, ok); self.grown(low, ((84, 378, 3), (264, 272, 2), (170, 452, 2), (356, 300, 2)), 713, ok)
        for (f_, x, y) in (("Side-0", 200, 368), ("Front-0", 318, 356), ("Side-1", 118, 380)): self.put(sprite("creatures/white-rabbit-%s.*.png" % f_), x / 16, y / 16); self.stands.append((x, y - 3, 8, 5))
        amber = [(sprite("sprites/amber-%d.[0-9]*.png" % k), sprite("sprites/amber-%d-glow.*.png" % k)) for k in range(4)]
        for (k, x, y) in ((1, 110, 520), (3, 250, 590)):
            if self.floor[y, x]: self.stand(amber[k][0], x, y, 7, 6, amber[k][1], (3.4, (0.98, 0.60, 0.22), 0.85))
        self.stands.append((176, 394, 14, 12)); self.caps(); self.clear()
        # under the ash the grass is green still
        self.under = by_light(self.img, ramp("#2f5246", "#41694e", "#578458", "#739f66", "#96bb7c", "#c4dba2"), 80, 224)

    WHEN, STRIDE, PACE = 2.62, 20.8, 58.0

    def steps(self, t):
        """Where the explorer's feet came down till now, newest first: how long ago, where, which way they went, and the how-manieth it was."""
        gap = self.STRIDE / self.PACE; out = []
        for n in range(int(t / gap), -1, -1):
            a = t - n * gap
            if a > 9: break
            x, y, f, _ = self.walk(n * gap); dx, dy = dict(East=(1, 0), West=(-1, 0), North=(0, -1), South=(0, 1))[f]; side = 2.6 if n % 2 else -2.6; out.append((a, x - dy * side, y - 1 + dx * side * 0.6, dx, dy, n))
        return out

    def figure(self, f, s, t):
        """The explorer; and what of the ash has settled in their hair: a thin broken cap of it along the top, the more the longer they have been in the meadow, and never more than that."""
        q = super().figure(f, s, t); level = min(3, int(t / 0.8)); key = (f, s, level)
        if not level: return q
        self.dusted = getattr(self, "dusted", {})
        if key not in self.dusted:
            o = Sheet(q.on.shape[1], q.on.shape[0], q.ox, q.oy); o.on[:], o.rgb[:] = q.on, q.rgb; c = q.rgb.astype(F); hair = q.on & (c[..., 0] > c[..., 2] + 40) & (np.arange(q.on.shape[0])[:, None] < 9) & (c[..., 1] < 200)
            for x in range(q.on.shape[1]):
                r = np.nonzero(hair[:, x])[0]
                if len(r) == 0 or r[0] != np.nonzero(q.on[:, x])[0][0]: continue
                a = x - q.ox; deep = (h(a // 2, 1, 771) < 0.30 + 0.20 * level) * (1 + (h(a, 2, 771) < 0.22 * level) + (h(a, 3, 771) < 0.12 * level))
                for i in range(min(int(deep), len(r) - 1)): l = c[r[i], x] @ np.array([0.30, 0.59, 0.11], F); o.rgb[r[i], x] = np.array((234, 240, 242) if l > 150 and i == 0 else (208, 219, 225) if l > 110 else (150, 160, 174), F)
            self.dusted[key] = o
        return self.dusted[key]

    def paint(self, v):
        """The ash his steps have knocked off: where he went the grass is green for a while, and then silver again."""
        K = np.zeros((v.H, v.W), F); X, Y = v.xx, v.yy; rag = N.hash_(np.floor(X / 2), np.floor(Y / 2), 772)
        for (a, x, y, dx, dy, n) in self.steps(v.t): d = np.hypot((X - x) / 11.0, (Y - y) / 7.5) + 0.55 * (rag - 0.5); K = np.maximum(K, np.clip(1.35 - d, 0, 1) * min(1.0, 0.35 + 5 * a) * max(0.0, 1 - (a / 9.0) ** 2))
        K = np.floor(np.clip(1.5 * K, 0, 1) * 4 + 0.5) / 4 * self.grass[v.q]; v.img[:] = v.img * (1 - 0.72 * K[..., None]) + self.under[v.q] * 0.72 * K[..., None]; v.glow[:] = np.maximum(v.glow, self.hot[v.q])

    def air(self, v):
        """Ash: at each step a little of it is blown up out of the grass, and drifts off east; a few flakes are always in the air. And embers that sink from the tree."""
        if not hasattr(self, "airy"): self.airy = cv2.dilate(self.floor.astype(np.uint8), np.ones((25, 25), np.uint8)) > 0
        hx, hy = self.TREE; before = v.out.copy(); motes(v, 26, 721, (hx - 60, hy - 90, hx + 64, hy + 30), (255, 150, 60), rise=-9.0, sway=9.0, a=0.95, twinkle=1.6, big=0.35); motes(v, 30, 722, (30, 210, 410, 460), (206, 216, 240), rise=-4.0, sway=13.0, a=0.62, twinkle=1.0, big=0.0); out = ~self.airy[v.q]; v.out[out] = before[out]
        for (a, x, y, dx, dy, n) in self.steps(v.t):
            if a > 3 or not self.grass[int(np.clip(y, 0, self.H - 1)), int(np.clip(x, 0, self.W - 1))]: continue
            for i in range(7):                                                                                                              # a puff, low, behind his heels
                u = a / (0.70 + 0.7 * h(i, n, 773)); turn = 6.28 * h(i, n, 774)
                if u < 1: self.puff(v, x - dx * (2 + 6 * u) + (3 + 6 * u) * np.cos(turn) + 6 * u, y - 1 - dy * 3 * u + 2.2 * np.sin(turn) - (3 + 6 * h(i, n, 775)) * u ** 0.7, 1.8 + 4.2 * u, 0.80 * (1 - u) ** 0.9, i + 7 * n, (222, 232, 238))
            for i in range(20):                                                                                                             # and flakes, that go higher and farther
                u = (a - 0.10 * h(i, n, 776)) / (0.9 + 1.7 * h(i, n, 777))
                if not 0 < u < 1: continue
                px, py = x - dx * 3 + 9 * (h(i, n, 778) - 0.5) + (8 + 26 * h(i, n, 779)) * u + 2.5 * np.sin(u * 8 + i), y - 2 - (10 + 24 * h(i, n, 780)) * np.sin(np.pi * min(1.0, 0.62 * u + 0.02)) + 2 * np.sin(u * 5 + 2 * i); a_, b_ = int(round(px)) - v.x0, int(round(py)) - v.y0; k = 0.95 * min(1.0, 9 * u) * (1 - u) ** 0.6; c = np.array((240, 246, 250) if h(i, n, 781) < 0.5 else (188, 202, 220), F)
                if 0 <= a_ < v.W - 1 and 0 <= b_ < v.H: v.out[b_, a_] = v.out[b_, a_] * (1 - k) + c * k; v.out[b_, a_ + 1] = v.out[b_, a_ + 1] * (1 - 0.4 * k * (h(i, n, 782) < 0.55)) + c * 0.4 * k * (h(i, n, 782) < 0.55)


def shifted_t(m, dx, dy):
    o = np.zeros_like(m); h_, w = m.shape; o[max(0, dy):h_ + min(0, dy), max(0, dx):w + min(0, dx)] = m[max(0, -dy):h_ + min(0, -dy), max(0, -dx):w + min(0, -dx)]; return o


PLACES = dict(lagoon=Lagoon, silver=Silver); _made = {}


def shot(job):
    """One frame of a film: (which place, which frame, how many a second, where to)."""
    name, k, rate, out = job
    if name not in _made: _made[name] = PLACES[name]().still()
    p = _made[name]; t = k / rate; save(p.frame(t, who=[p.walk(t)], ambient=p.AMBIENT, y0=p.SEEN, high=360), os.path.join(out, "%04d.png" % k), 2)


if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); film = "--film" in sys.argv; which = [a for a in sys.argv[2:] if a in PLACES] or list(PLACES)
    for name in which:
        if film:
            f = os.path.join(out, name); os.makedirs(f, exist_ok=True); rate, seconds = 20, 9; jobs = [(name, k, rate, f) for k in range(rate * seconds)]
            with mp.Pool(2) as pool: pool.map(shot, jobs, chunksize=len(jobs) // 4 + 1)
        else: p = PLACES[name](); p.still(); t = getattr(p, "WHEN", 2.0); save(p.frame(t, who=[p.walk(t) if hasattr(p, "WHEN") else p.WHO], ambient=p.AMBIENT), os.path.join(out, name + ".png"), 3)
        print(name, flush=True)
