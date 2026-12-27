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
import waterfall as WF  # noqa: E402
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
        things = [(y + 1, sprite("sprites/explorer-%s-%d.*.png" % (f, s)), x, y, None, False) for (x, y, f, s) in who]; self.moving(t, things)
        return self.picture(x0, y0, w, high, t, things, [(x, y - 6, 6.0, (0.62, 0.60, 0.60), 0.55) for (x, y, _, _) in who], ambient, day=0.0, paint=self.paint, air=self.air, bloom=0.35)

    def moving(self, t, things): pass

    def walk(self, t, pace=58.0):
        """The explorer going along this place's way, and back: where, which way they look, and which step."""
        P = np.array(self.WAY, float); d = np.r_[0, np.cumsum(np.hypot(*(P[1:] - P[:-1]).T))]; far = (t * pace) % (2 * d[-1]); back = far > d[-1]; q = 2 * d[-1] - far if back else far; k = min(len(P) - 2, int(np.searchsorted(d, q, side="right")) - 1); u = (q - d[k]) / (d[k + 1] - d[k]); x, y = P[k] + (P[k + 1] - P[k]) * u; dx, dy = (P[k + 1] - P[k]) * (-1 if back else 1); return x, y, ("East" if dx > 0 else "West") if abs(dx) >= abs(dy) else ("South" if dy > 0 else "North"), 1 + int(t * pace / 5.2) % 8


# ------------------------------------------------------------------------------------------------------------ 1: the lagoon

MILK = ramp("#d6ece2", "#aedfd6", "#84cbca", "#5fb0ba", "#4498ab", "#33809a", "#286b88")


class Lagoon(Land):
    FALL = (12.5 * 16, 14 * 16 + 3); WHO = (96, 356, "East", 0); AMBIENT = (0.40, 0.41, 0.47); WAY = ((92, 306), (88, 334), (96, 366), (122, 420), (176, 440), (226, 432), (264, 440), (322, 432), (350, 402), (362, 376))

    def __init__(self):
        self.name_ = "lagoon"; super().__init__("lagoon"); X, Y, th, tw, ty, tx = self.X, self.Y, self.th, self.tw, self.ty, self.tx; self.own_, self.items = self.items, []
        n = lambda size, seed: field(tx * 1.0 + 20, ty * 1.0 + 20, size, seed) - 0.5; blob = lambda x, y, a, b: ((tx + 0.5 - x) / a) ** 2 + ((ty + 0.5 - y) / b) ** 2 < 1
        W_ = (blob(12.6, 17.6, 4.6, 4.2) | blob(16.4, 20.4, 4.4, 3.3) | blob(10.0, 21.2, 3.4, 2.7) | blob(14.0, 23.0, 3.2, 1.9)) & self.floor_t; isle = blob(13.6, 20.4, 1.5, 1.0); self.water_t = W_ & ~isle
        # the grounds: black sand about the water, loam lapping over it from above, ash blown over it from below
        near = cv2.distanceTransform((~self.water_t).astype(np.uint8), cv2.DIST_L2, 5); black = self.floor_t & ((near < 4.6 + 3.4 * n(5.0, 611)) | (self.g == "h") & (ty < 27)); loam = self.floor_t & (self.g == "j") & ~(near < 2.6); ash = self.floor_t & ~loam & ~((near < 5.0 + 4.0 * n(4.0, 612)) | (ty < 25.5 + 5 * n(5.0, 613)))
        img = self.sand(X, Y); self.img[self.floor] = img[self.floor]; D = self.rounded(ash, 614); toothed = D + 5.0 * (N.hash_(np.floor(X / 2), Y, 615) - 0.5) > 0; self.img[toothed & self.floor] = N.ash_b(X, Y)[toothed & self.floor]
        self.lap(self.rounded(loam | (~self.floor_t & (cv2.dilate(loam.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0)), 616) + 2.4 * (N.hash_(X, np.floor(Y / 2), 617) - 0.5) > 0, N.loam(X, Y))
        # moss: over the loam by the glowcaps, and down on to the black sand in patches where it is damp
        by = cv2.distanceTransform(self.floor_t.astype(np.uint8), cv2.DIST_L2, 5); M = self.floor_t & (near > 1.6) & ((n(3.6, 618) + 0.26 * (by < 2.0) + 0.16 * np.clip((20 - ty) / 10.0, -1, 1)) > 0.20) & (ty < 28); self.img = N.laid(self.img, V.whole(M, 1), N.moss, X, Y, 619, self.floor)
        # the water, and its shore: the sand wet before it, and what the water leaves on it, a thin pale crust
        pool = self.water_t | (~self.floor_t & (shifted_t(self.water_t, 0, -1))); D = self.rounded(pool, 620, 5.2, (6.0, 3.6)); self.D = D; self.water = (D > 0) & self.floor; wet = (D <= 0) & (D > -7.5 - 4 * (field(X, Y, 15, 621) - 0.5) * 2) & self.floor; self.img[wet] *= 0.76; e = (D <= 0) & (D > -2.2 + 1.6 * (field(X, Y, 7, 622) - 0.5) * 2) & self.floor; self.img[e] = tones(MILK, 0.4 + 0 * D)[e] * 0.92; e = (D <= -2.2) & (D > -4.4) & (field(X, Y, 5, 623) > 0.60) & self.floor; self.img[e] = self.img[e] * 0.45 + np.array([170, 188, 184], F) * 0.55
        self.depth = np.clip(D / 46.0, 0, 1); bed = tones(LAVA, 1.6 + 1.3 * (field(X, Y, 9, 624) - 0.5) + 1.2 * (N.cells(X, Y, 6.0, 625)[2] > 0.86)); chalk = np.clip(1.05 - D / 16.0, 0, 1)[..., None]; self.bed = bed * (1 - 0.72 * chalk) + np.array([196, 206, 198], F) * 0.72 * chalk; self.waves = V.Sea(26, None, 5, 9.0)
        self.img[self.floor] *= self.shade[self.floor][..., None]; self.hung("kb", M | loam, MOSS_)
        # the fall, and the stones about it, black
        for (s, a, b, line) in WF.stones(G.stone): q = tinted(s, LAVA); self.put(mossed(q, int(a) % 9, 0.46) if s.on.shape[0] > 24 else q, (self.FALL[0] + a) / 16, (self.FALL[1] + b) / 16, line=self.FALL[1] + line, shade=s.cast is not None)
        # boulders, by twos and threes and one great one on the island; some stand in the water
        rocks = [sprite("sprites/strand-boulder-%d.*.png" % k) for k in range(7)] + [sprite("sprites/sea-rock-%d.*.png" % k) for k in (3, 7)]; self.wade = []
        for (k, x, y, m) in ((0, 100, 268, 1), (3, 84, 278, 0), (1, 330, 306, 1), (5, 352, 316, 0), (8, 318, 322, 0), (2, 300, 226, 1), (6, 62, 330, 1), (4, 280, 420, 0), (7, 296, 428, 1), (5, 154, 408, 1), (0, 176, 416, 0), (3, 66, 404, 0)):
            q = tinted(rocks[k], LAVA); self.stand(mossed(q, k + int(x)) if m else q, x, y, 11, 9); D[int(y) - 3, int(x)] > 0 and self.wade.append((x, y))
        big = tinted(G.stone(9, 15.0, 20, False), LAVA); self.stand(mossed(big, 4, 0.52), 222, 336, 20, 14); q = tinted(G.stone(4, 9.0, 11, False), LAVA); self.stand(mossed(q, 6), 246, 340, 12, 10); self.put(sprite("sprites/fern-1.*.png"), 204 / 16, 342 / 16)
        # who lies in it, and light: the water shines a little by itself, as warm water full of chalk does
        self.animal(0, False, 90, 160, 338, 2); self.animal(0, True, 270, 284, 356, 2); self.animal(2, False, 270, 270, 300, 2)
        for (x, y, r, a) in ((200, 270, 6.6, 0.95), (270, 330, 6.0, 0.85), (160, 350, 5.4, 0.80), (222, 380, 5.0, 0.70)): self.light(x, y, r, (0.42, 0.80, 0.80), a)
        self.stands += [(96, 352, 14, 12), (self.FALL[0], self.FALL[1], 44, 20)]; self.puffs = [(172, 300, 0.1, 0.9), (244, 282, 0.35, 1.0), (300, 340, 0.62, 0.8), (150, 356, 0.8, 0.8), (216, 372, 0.5, 0.9), (258, 372, 0.22, 0.8), (190, 262, 0.9, 1.1), (156, 278, 0.45, 1.1), (228, 260, 0.7, 1.2), (286, 306, 0.15, 1.0), (180, 392, 0.3, 0.9), (136, 330, 0.95, 0.9)]
        ferns = [sprite("sprites/fern-%d.*.png" % k) for k in range(3)]; gold = [recoloured(s, GOLD_LEAF) for s in ferns]; reeds = [sprite("sprites/reeds-%d.*.png" % k) for k in range(3)]; ok = lambda x, y: D[int(y), int(x)] < -5
        self.grown(ferns, ((96, 226, 4), (330, 250, 4), (52, 300, 3), (66, 366, 3)), 631, ok); self.grown(gold, ((360, 360, 4), (300, 452, 4), (206, 442, 3)), 632, ok); self.grown(reeds, ((74, 360, 4), (326, 372, 3), (262, 400, 3)), 633, lambda x, y: -12 < D[int(y), int(x)] < -3)
        amber = [(sprite("sprites/amber-%d.[0-9]*.png" % k), sprite("sprites/amber-%d-glow.*.png" % k)) for k in range(4)]
        for (k, x, y) in ((1, 376, 340), (2, 250, 456), (3, 330, 540), (0, 120, 560)):
            if self.floor[y, x]: self.stand(amber[k][0], x, y, 7, 6, amber[k][1], (3.4, (0.98, 0.60, 0.22), 0.85))
        self.caps(); self.clear()

    def free(self, x, y): return self.D[min(self.H - 1, y - 3), min(self.W - 1, x)] < -9

    def sand(self, X, Y):
        """Black sand, the wind's long curves in it as on the game's beach."""
        broad = 0.62 * field(X, Y * 1.25, 66, 3) + 0.38 * field(X, Y * 1.2, 25, 4) - 0.5; way = Y + 0.42 * X + 26 * field(X, Y, 58, 5) + 7 * field(X, Y, 19, 6); wave = np.sin(way * 2 * np.pi / 7.0); there = V.smooth(0.36, 0.56, field(X, Y * 1.3, 40, 7)); t = 3.4 + 1.5 * broad + there * (0.95 * (wave > 0.72) - 0.85 * (wave < -0.80)); f = specks(X.astype(int), Y.astype(int), 21); return tones(BLACK_SAND, np.where(f > 0.994, 6.4, np.where(f < 0.004, 1.0, t)))

    def paint(self, v):
        t = v.t; m = self.water[v.q]; V.water(v, m, self.bed[v.q], self.depth[v.q], self.waves, t, MILK, ((190, 230, 222), (240, 252, 246)), v.x0, v.y0, 1.35, 1.5, show=0.20); X, Y = v.xx, v.yy
        for n, (bx, by, r) in enumerate(self.bath + [(x, y - 3, 9.0) for (x, y) in self.wade]):
            for k in range(2): u = (t * 0.30 + 0.5 * k + 0.3 * n) % 1.0; d = np.hypot((X - bx) / (r + 7 * u), (Y - by) / ((r + 7 * u) * 0.42)); q = m & (np.abs(d - 1) < 0.9 / (r + 7 * u)) & (specks(v.xx // 3, v.yy, 393 + k) > 0.25 + 0.5 * u); v.img[q] = v.img[q] * (0.4 + 0.4 * u) + np.array([222, 246, 240], F) * (0.6 - 0.4 * u)
            q = m & (((X - bx) / (r + 1)) ** 2 + ((Y - by - 1) / (r * 0.40)) ** 2 < 1); v.img[q] *= 0.74
        g_ = np.clip(0.52 - self.D[v.q] * 0.016, 0.30, 0.52); v.glow[m] = np.maximum(v.glow[m], g_[m])

    def moving(self, t, things): WF.lay(things, int(t * 12) % WF.N, *self.FALL)
    def air(self, v): self.steam(v)


# ------------------------------------------------------------------------------------------------------------ 2: the silver meadow

SILVER = np.array([[66, 92, 104], [86, 117, 126], [106, 140, 146], [125, 160, 162], [146, 181, 177], [174, 205, 196], [208, 230, 218]], F)
MINT = ramp("#44686f", "#5c868a", "#7ba8a4", "#a0c8bb", "#c8e4d0", "#eefae6")
EMBER = ramp("#4a1c26", "#7a2628", "#ab3828", "#d4522a", "#ee7830", "#fda548", "#ffd884")


def by_light(c, ramp_, low, high):
    """Colours to others as light as they are: `low` and `high` what is darkest and lightest among them."""
    l = c.astype(F) @ np.array([0.30, 0.59, 0.11], F); t = np.clip((l - low) / (high - low), 0, 1) * (len(ramp_) - 1); a = np.floor(t).astype(int).clip(0, len(ramp_) - 2); r = np.asarray(ramp_, F); return r[a] + (r[a + 1] - r[a]) * (t - a)[..., None]


def green(c): c = c.astype(F); return (c[..., 1] > c[..., 0] + 5) & (c[..., 1] > c[..., 2] + 5) | (c[..., 1] > c[..., 0] + 14)


def leaves(s, to, all_=False):
    """A picture of the game's own whose leaves are of another colour; its wood stays."""
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:], o.rgb[:] = s.on, s.rgb; m = s.on & (green(s.rgb) | all_); l = s.rgb.astype(F) @ np.array([0.30, 0.59, 0.11], F); a, b = np.percentile(l[m], 3), np.percentile(l[m], 98); o.rgb[m] = tones(to, np.clip((l - a) / (b - a), 0, 1) * (len(to) - 1))[m]; o.leaf = m; return o


def ember_tree():
    """
    One old tree that kept its fire: six tiles across. Its trunk is a few strands that turn round one another once, a bough to each; its crown the leaves of the game's own trees, clump over clump, dark red in their shade and like coals where the light would lie. Gives what stands, and what of it shines.
    """
    from cozy import crown_of
    from solid import join, limbs, seen
    R, HH, MID, n_ = 7.6, 44, -11.0, 4; lean = lambda z: 2.6 * np.sin(np.clip(z, 0, HH) / 15.0)
    def about(x, y, z): u, v = x - lean(z), (y - MID) / 0.86; return np.hypot(u, v) + 1e-6, np.arctan2(v, u) - 2.3 * (np.clip(z, 0, HH) / HH) ** 0.95
    ways = [np.pi / 2 + 2 * np.pi * k / n_ + 0.5 for k in range(n_)]; boughs = [[(0, MID, 26, 5.2), (-12, MID + 2, 37, 4.2), (-27, MID + 2, 47, 3.0)], [(1, MID, 27, 5.2), (13, MID + 2, 37, 4.2), (29, MID + 1, 46, 3.0)], [(-1, MID - 1, 32, 5.0), (-5, MID - 2, 50, 3.6), (-9, MID - 2, 62, 2.6)], [(2, MID, 32, 5.0), (8, MID - 1, 50, 3.6), (13, MID - 2, 60, 2.6)]]
    def f(x, y, z):
        r, th = about(x, y, z); ridge = np.abs(np.cos(n_ / 2 * th)); wide = R * (1 + 0.75 * np.exp(-np.maximum(z, 0) / 6.0) - 0.16 * np.clip(z / HH, 0, 1)); d = np.maximum((r - wide * (0.78 + 0.26 * ridge ** 0.8)) * 0.80, z - HH)
        for (k, a) in enumerate(ways): q = lambda w, zz, t: (w * np.cos(a - 0.02 * w), MID + 0.84 * w * np.sin(a - 0.02 * w), zz, t); d = join(d, limbs((x, y, z), [q(5, 8, 3.8), q(11, 2.8, 3.2), q(18 + 3 * (k % 2), -1.4, 1.5)], 1.6), 2.8)
        for b in boughs: d = join(d, limbs((x, y, z), b, 2.4), 3.6)
        return d
    def bark(x, y, z, n): r, th = about(x, y, z); ridge = np.abs(np.cos(n_ / 2 * th)); g = field(th * 6 + 60, z * 0.14 + 40, 2.0, 5); return 0.2 - 1.5 * np.clip(1 - ridge / 0.30, 0, 1) + 0.7 * (g > 0.66) - 0.7 * (g < 0.34)
    t = seen(f, 96, 34, 14, 66, ramp("#2c252c", "#3b3138", "#4e4145", "#665455", "#846c68", "#a58b80"), bark, base=1.0, close=1.3); W, H, ox, oy = 128, 128, 64, 112; s = Sheet(W, H, ox, oy); a, c = np.nonzero(t.on); v, w = a - t.oy + oy, c - t.ox + ox; ok = (v >= 0) & (v < H) & (w >= 0) & (w < W); s.on[v[ok], w[ok]] = True; s.rgb[v[ok], w[ok]] = t.rgb[a[ok], c[ok]]; leaf = np.zeros((H, W), bool); tone = np.zeros((H, W), F)
    for (cx, cy, kind, seed) in ((-4, 86, "A", 1), (24, 80, "C", 3), (-30, 78, "C", 13), (8, 70, "A", 5), (-16, 66, "A", 17), (36, 60, "C", 7), (-40, 58, "C", 21), (20, 54, "A", 11), (-24, 50, "A", 19), (0, 56, "C", 23)):
        m, rgb = crown_of(seed, kind); l = rgb @ np.array([0.30, 0.59, 0.11], F); lo, hi = np.percentile(l[m], 3), np.percentile(l[m], 98); hh, ww = m.shape; y0, x0 = int(oy - cy - hh / 2), int(ox + cx - ww / 2); a, c = np.nonzero(m); v, w = a + y0, c + x0; ok = (v >= 0) & (v < H) & (w >= 0) & (w < W); near = np.zeros((H, W), bool); near[v[ok], w[ok]] = True
        dark = np.zeros_like(near)
        for d in range(1, 4): dark |= shifted(near, 0, d) | shifted(near, 1, d) | shifted(near, -1, d)
        e = (dark | shifted(near, 3, 2)) & leaf & ~near; tone[e] -= 1.6; round_ = 0.9 * ((x0 + ww / 2 - w[ok]) / ww + (y0 + hh / 2 - v[ok]) / hh); tone[v[ok], w[ok]] = (np.clip((l - lo) / (hi - lo), 0, 1) * 3.9)[a[ok], c[ok]] + 0.45 + 1.5 * round_ + 0.022 * (cy - 66) - 0.010 * cx; leaf |= near
    n, part = cv2.connectedComponents((~leaf).astype(np.uint8), connectivity=4)
    for k in range(1, n):
        m = part == k
        if m.sum() < 40: leaf |= m; tone[m] = 0.4
    s.on |= leaf; s.rgb[leaf] = tones(EMBER, np.clip(tone, 0, 6))[leaf]; g = Sheet(W, H, ox, oy); g.on[:] = leaf & (tone > 3.0); g.rgb[:] = s.rgb; return s, g


class Silver(Land):
    TREE = (262, 372); WHO = (196, 400, "East", 0); AMBIENT = (0.45, 0.47, 0.54); WAY = ((88, 300), (130, 316), (138, 372), (190, 398), (244, 404), (300, 404), (332, 398), (338, 350), (322, 300))

    def __init__(self):
        self.name_ = "silver"; super().__init__("silver"); X, Y, th, tw, ty, tx = self.X, self.Y, self.th, self.tw, self.ty, self.tx; self.own_, self.items = self.items, []; grass_t = np.isin(self.g, list('"*')); self.floor_t |= grass_t; self.grass_t = grass_t
        # the game's own grass, its blades, its darker patches and its edge, all of it silver; greener toward the moss
        m = green(self.img) & (cv2.dilate(self.area({(x, y) for y, x in zip(*np.nonzero(grass_t))}).astype(np.uint8), np.ones((9, 9), np.uint8)) > 0) & ~(self.wall & ~cv2.dilate(self.area({(x, y) for y, x in zip(*np.nonzero(grass_t))}).astype(np.uint8), np.ones((3, 3), np.uint8)).astype(bool)); silver = by_light(self.img, SILVER, 58, 226); moss_ = by_light(self.img, ramp("#22382c", "#35543a", "#4f7446", "#729552", "#9ab865", "#c6d98a"), 58, 226); k = np.clip((13.6 - Y / 16) / 3.0 + 1.2 * (field(X, Y, 40, 701) - 0.5), 0, 1)[..., None]; k = np.floor(k * 6 + 0.5) / 6; grass = silver * (1 - k) + moss_ * k; self.grass = m
        # the grounds beside it
        L, A = N.loam(X, Y), N.ash(X, Y); other = self.floor & ~m; ash = self.area(self.at_("h")); near = cv2.distanceTransform((self.g != "h").astype(np.uint8), cv2.DIST_L2, 5); loam_side = np.repeat(np.repeat(ty < 16, 16, 0), 16, 1); self.img[other] = np.where(loam_side[..., None], L, A)[other]; self.img[m] = grass[m]; e = other & shifted(m, 0, 1); self.img[e] *= 0.66
        by = cv2.distanceTransform(self.floor_t.astype(np.uint8), cv2.DIST_L2, 5); n = lambda size, seed: field(tx * 1.0 + 20, ty * 1.0 + 20, size, seed) - 0.5; M = (self.g == "j") & (n(3.6, 618) + 0.26 * (by < 2.0) > 0.12); self.img = N.laid(self.img, V.whole(M, 1), N.moss, X, Y, 619, self.floor); self.shade[m] = 1.0; self.img[self.floor] *= self.shade[self.floor][..., None]; self.hung("kb", M | (self.g == "j"), MOSS_); self.hung("kb", grass_t & (ty > 13), ramp("#38504f", "#47645f", "#5a7a70", "#749684", "#98b69c"), 451, 0.16)
        # small things in the grass: daisies stay as they are, paler; and under the tree what has fallen from it
        hx, hy = self.TREE; s, g_ = ember_tree(); self.stand(s, hx, hy, 24, 16, g_); self.light(hx, hy - 20, 10.5, (1.0, 0.56, 0.26), 1.05); self.light(hx, hy + 6, 5.0, (1.0, 0.60, 0.28), 0.55)
        far = np.hypot((X - hx) / 1.15, (Y - hy + 4) * 1.35); f = N.hash_(np.floor(X / 2) + np.floor(Y / 2) * 0, np.floor(Y / 1), 702); drop = m & (N.hash_(np.floor(X / 2), Y, 703) < 0.16 * np.clip(1.05 - far / 64.0, 0, 1) ** 1.3); self.img[drop] = tones(EMBER, 2.6 + 3.2 * N.hash_(np.floor(X / 2), Y, 704))[drop]; self.hot[drop & (N.hash_(np.floor(X / 2), Y, 704) > 0.4)] = 0.7
        birch = leaves(sprite("sprites/birch-0.*.png"), MINT); birch2 = leaves(sprite("sprites/birch-1.*.png"), MINT)
        for (k, x, y) in ((0, 72, 296), (1, 118, 262), (0, 372, 300), (1, 60, 392), (0, 330, 246), (1, 352, 416)): self.stand((birch, birch2)[k], x, y, 13, 10)
        lamp = [sprite("sprites/lanternflower-%d.*.png" % k) for k in range(4)]
        def lit(s): g = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); c = s.rgb.astype(F); g.on[:] = s.on & (c[..., 0] > c[..., 1] + 4) & (c[..., 0] > 150) | s.on & (c.min(-1) > 170); g.rgb[:] = s.rgb; return g
        for i, (x, y) in enumerate(((160, 330), (176, 340), (150, 346), (222, 436), (238, 444), (254, 438), (330, 366), (344, 376), (96, 340), (84, 350), (136, 424), (120, 432), (298, 296), (312, 304), (206, 280), (192, 290), (296, 446), (170, 238))):
            q = leaves(lamp[i % 4], MINT)
            if m[y - 2, x] and not self.near(x, y, -4): self.put(q, x / 16, y / 16, glow=lit(lamp[i % 4])); self.stands.append((x, y - 3, 6, 5)); self.light(x, y - 8, 2.7, (1.0, 0.62, 0.32), 0.72, 0.06)
        plumes = [leaves(sprite("sprites/pampas-%d.*.png" % k), MINT) for k in range(3)]; ferns = [leaves(sprite("sprites/fern-%d.*.png" % k), MINT) for k in range(3)]; ok = lambda x, y: m[int(y) - 1, int(x)]
        self.grown(plumes, ((100, 384, 4), (366, 352, 4), (270, 270, 3), (182, 444, 3), (52, 340, 3), (386, 384, 3)), 711, ok); self.grown(ferns, ((132, 300, 3), (308, 420, 4), (234, 300, 3), (84, 424, 3)), 712, ok)
        for (f_, x, y) in (("Side-0", 212, 364), ("Front-0", 306, 408), ("Side-1", 98, 366), ("Side-0", 360, 330)): self.put(sprite("creatures/white-rabbit-%s.*.png" % f_), x / 16, y / 16); self.stands.append((x, y - 3, 8, 5))
        amber = [(sprite("sprites/amber-%d.[0-9]*.png" % k), sprite("sprites/amber-%d-glow.*.png" % k)) for k in range(4)]
        for (k, x, y) in ((1, 110, 520), (3, 250, 590)):
            if self.floor[y, x]: self.stand(amber[k][0], x, y, 7, 6, amber[k][1], (3.4, (0.98, 0.60, 0.22), 0.85))
        self.stands.append((196, 396, 14, 12)); self.caps(); self.clear()

    def paint(self, v): v.glow[:] = np.maximum(v.glow, self.hot[v.q])

    def air(self, v):
        if not hasattr(self, "airy"): self.airy = cv2.dilate(self.floor.astype(np.uint8), np.ones((25, 25), np.uint8)) > 0
        hx, hy = self.TREE; before = v.out.copy(); motes(v, 26, 721, (hx - 60, hy - 90, hx + 64, hy + 30), (255, 150, 60), rise=-9.0, sway=9.0, a=0.95, twinkle=1.6, big=0.35); motes(v, 40, 722, (30, 210, 410, 460), (255, 206, 130), rise=3.0, sway=12.0, a=0.55, twinkle=1.1, big=0.12); out = ~self.airy[v.q]; v.out[out] = before[out]


def shifted_t(m, dx, dy):
    o = np.zeros_like(m); h_, w = m.shape; o[max(0, dy):h_ + min(0, dy), max(0, dx):w + min(0, dx)] = m[max(0, -dy):h_ + min(0, -dy), max(0, -dx):w + min(0, -dx)]; return o


PLACES = dict(lagoon=Lagoon, silver=Silver); _made = {}


def shot(job):
    """One frame of a film: (which place, which frame, how many a second, where to)."""
    name, k, rate, out = job
    if name not in _made: _made[name] = PLACES[name]().still()
    p = _made[name]; t = k / rate; save(p.frame(t, who=[p.walk(t)], ambient=p.AMBIENT), os.path.join(out, "%04d.png" % k), 2)


if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); film = "--film" in sys.argv; which = [a for a in sys.argv[2:] if a in PLACES] or list(PLACES)
    for name in which:
        if film:
            f = os.path.join(out, name); os.makedirs(f, exist_ok=True); rate, seconds = 20, 9; jobs = [(name, k, rate, f) for k in range(rate * seconds)]
            with mp.Pool(2) as pool: pool.map(shot, jobs, chunksize=len(jobs) // 4 + 1)
        else: p = PLACES[name](); p.still(); save(p.frame(who=[p.WHO], ambient=p.AMBIENT), os.path.join(out, name + ".png"), 3)
        print(name, flush=True)
