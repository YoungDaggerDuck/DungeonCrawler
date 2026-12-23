# The oasis, livelier (23 December 2026; the owner, with two pictures: "Make my forest, oasis, etc. AS LIVELY, INTERESTING, and less bare! Not overcrowded, but interesting and engaging!").
# The same sand, palms and clear water the owner likes, and now somebody has camped there: a tent, a fire, a landing of planks with two torches, whose light lies in the water. Fish go to and fro over the
# bottom, and one leaps; its waves are the game's own deep water. The palms stand in pairs, each in the shade of its fronds; what grows stands in groups at the water; the rest is open sand with the wind's curves in it.
#
#   python3 -I tools/mockups/stage_maps.py oasis cove && tools/check.sh --plain StageShots && python3 -I tools/mockups/oasis.py out-folder [film]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
from calm import creature, leaning, picture_of, tracks  # noqa: E402
from cove import bare  # noqa: E402
from glade import FLAME  # noqa: E402
import lively as V  # noqa: E402
import masonry as M  # noqa: E402
import stonework as S_  # noqa: E402

POOL = ramp("#bfe0bd", "#93d2bb", "#66bcae", "#45a49f", "#328c91", "#287682", "#205f70")
PLANK = ramp("#3c2622", "#5a3a2c", "#7c5236", "#9a6a42", "#b58250", "#cd9c64", "#e2b880")
CLOTH, STRIPE = ramp("#6a4a48", "#98705e", "#c29a78", "#e2c69c", "#f6e6c2", "#fffbe8"), ramp("#4a2430", "#762f38", "#a8443e", "#cf6448", "#e88a5c", "#f8b080")
EACH = 12.0


def tent():
    """A tent of striped cloth seen from high up in front: its two slopes run back from the front, and its door stands open on the dark inside."""
    W_, H_ = 76, 72; cx, foot = 36, 62; s = Sheet(W_, H_, cx, foot); yy, xx = np.mgrid[0:H_, 0:W_]; X, Y = xx - cx, yy - foot; t = np.full((H_, W_), -1.0); red = np.zeros((H_, W_), bool)
    def poly(P): m = np.zeros((H_, W_), np.uint8); cv2.fillPoly(m, [np.round(np.array(P, float) + [cx, foot]).astype(np.int32)], 1); return m > 0
    left, right = poly([(-1, -33), (1, -57), (-27, -26), (-30, -1)]), poly([(-1, -33), (1, -57), (28, -26), (30, -1)])
    for m, base, k in ((left, 4.3, -1), (right, 2.6, 1)):
        run = np.abs(X) / (1 + np.clip((-Y) / 57, 0, 1) * 0) ; back = np.clip((-Y - np.maximum(0, 33 - np.abs(X) * 1.07)) / 24, 0, 1); t[m] = (base - 0.7 * back + 0.5 * np.sin(np.abs(X) * 0.35 + 1) * (np.abs(X) > 8))[m]; red |= m & (((back * 24 + 0.10 * np.abs(X)) // 6).astype(int) % 2 == 1)
    front = poly([(-1, -34), (-30, 0), (29, 0)]); t[front] = (3.5 - 0.5 * (X > 0) + 0.35 * np.sin(X * 0.8))[front]; red &= ~front
    door = poly([(-1, -25), (-13, 0), (10, 0)]); t[door] = -2
    flap = poly([(-1, -25), (-13, 0), (-19, 0), (-7, -20)]); t[flap] = 4.6; flap = poly([(-1, -25), (10, 0), (16, 0), (5, -19)]); t[flap] = 2.4
    ridge = (np.abs(X + 1 - (-(Y + 33)) * 0.08) < 1.0) & (Y > -58) & (Y < -32); t[ridge] = 5; on = t != -1; s.on[:] = on; s.rgb[:] = np.where(red[..., None], tones(STRIPE, np.maximum(t, 0)), tones(CLOTH, np.maximum(t, 0)))
    s.rgb[t == -2] = tones(ramp("#1c1018", "#2c1a22", "#46291f"), np.clip(1.4 + Y / 14.0, 0, 2))[t == -2]
    for x in (-1,):                                                                                            # its pole, and the rug that looks out
        m = (np.abs(X - x) < 0.8) & (Y > -36) & (Y < -25); s.rgb[m] = np.asarray(PLANK[4])
    rug = poly([(-9, 0), (6, 0), (8, 5), (-11, 5)]); s.on |= rug; s.rgb[rug] = np.asarray(STRIPE[2]); s.rgb[rug & (Y == 2)] = np.asarray(CLOTH[4]); s.rgb[rug & (Y == 5)] = np.asarray(STRIPE[1])
    return s


def landing(cols=2, rows=4, wing=1):
    """A landing of planks over the water, seen from above: boards across it, a beam down each side, and a cross of it at its end; its near edge shows how thick it is, and its posts go down into the water."""
    w, high = (cols + 2 * wing) * 16, rows * 16 + 8; s = Sheet(w, high, w // 2, 0); yy, xx = np.mgrid[0:high, 0:w]; a, b = wing * 16, (wing + cols) * 16
    stem = (xx >= a) & (xx < b) & (yy < rows * 16); cross = (yy >= (rows - 2) * 16) & (yy < (rows - 1) * 16) ; top = stem | cross; t = np.full((high, w), -1.0)
    row = yy // 5; n = np.array([h(int(r), 3, 6) for r in range(60)]); t[top] = (3.6 + 1.5 * (n[row] - 0.5) - 1.9 * (yy % 5 == 4) + 0.7 * (yy % 5 == 0))[top]
    grain = specks(xx // 6 + row * 7, row, 5); t[top & (grain > 0.80) & (yy % 5 == 2)] -= 0.8; seam = top & ((xx + (row % 3) * 11) % 29 == 0) & (yy % 5 < 4); t[seam] -= 1.4
    edge = top & (~shifted(top, 1, 0) | ~shifted(top, -1, 0)); t[edge] = 2.2; e2 = top & ~edge & (shifted(edge, 1, 0)); t[e2] = np.maximum(t[e2], 4.6)
    for y in range(3, rows * 16, 15): 
        for x in (a + 3, b - 4): t[y, x] = 1
    face = np.zeros_like(top)
    for k in range(1, 6): face |= shifted(top, 0, k) & ~top
    t[face] = 1.4; t[face & shifted(top, 0, 1)] = 2.4; t[face & ((xx % 16) < 3) ] = 0.8; s.on[:] = t >= 0; s.rgb[:] = tones(PLANK, np.maximum(t, 0)); return s, top, face


def flame(t, seed=0, w=13, high=20):
    """A fire: tongues that go up and are gone, three tones and a white heart."""
    s = Sheet(w, high, w // 2, high); yy, xx = np.mgrid[0:high, 0:w]; u = (xx - w // 2) / (w / 2); z = (high - yy) / high
    n = field(xx * 1.0 + 40 * seed, yy * 0.8 + t * 26, 4.2, 5); d = z * 1.12 + np.abs(u + 0.25 * np.sin(t * 5 + z * 5 + seed) * z) ** 1.7 * (0.75 + z) - 0.55 * (n - 0.35)
    s.on[:] = d < 0.80; s.rgb[:] = tones(FLAME, 5.3 - 5.6 * np.clip(d, 0, 0.9)); return s


FISH = [V.drawn(r, dict(a="#f08a3a", b="#ff9e44", c="#ffe2a0", d="#c4502c", e="#5a2a2a")) for r in (["a..bbb...", "aabbbbbc.", "aabccccbe", "a..dddd.."], ["...bbb...", "aabbbbbc.", "aabccccbe", "aa.dddd.."], [".a.bbb...", "aabbbbbc.", ".abccccbe", ".a.dddd.."])]


class Oasis(Place):
    def __init__(self):
        super().__init__("oasis")
        X, Y = self.xx.astype(np.float32), self.yy.astype(np.float32); img = self.img; floor = self.area(self.at_("-^")); rock = ~floor; green = img[..., 1] > img[..., 0] * 1.02
        sandy = floor & ~green & (img.mean(2) > 40) & (img[..., 0] > img[..., 2] * 1.25); self.stone[:] = ~green
        r = np.hypot((X - 418) / 128, (Y - 322) / 56); a = np.arctan2((Y - 322) / 56, (X - 418) / 128); r = r + 0.10 * np.sin(2 * a + 0.8) + 0.075 * np.sin(3 * a + 2.0) + 0.045 * np.sin(5 * a + 1) + 0.05 * (field(X, Y, 15, 8) - 0.5)
        self.tiles = tiles = V.whole(np.array([[r[y * 16 + 8, x * 16 + 8] < 1.02 for x in range(self.tw)] for y in range(self.th)])); S = V.tiled(tiles, X, Y, 3); self.S = S; self.pool = S > 0                                                                 # how far in the water, about in pixels
        fresh = V.sand(X, Y, 30, img); img[sandy] = fresh[sandy]; damp = sandy & (S > -7 - 2 * np.sin(X / 9)); img[damp] *= np.array([0.80, 0.78, 0.80])
        dry = sandy & (S < -14); fire = (322, 246); camp = np.hypot((X - 300) / 74, (Y - 238) / 40) < 1
        trod = sandy & (np.hypot((X - 318) / 46, (Y - 250) / 22) + 1.3 * (field(X, Y, 9, 5) - 0.5) < 1); img[trod] *= np.array([0.93, 0.89, 0.88])
        V.strew(img, dry, V.STONE, 34, 3, near=cv2.dilate(rock.astype(np.uint8), np.ones((60, 60), np.uint8)) > 0); V.strew(img, dry & ~camp, V.STONE[1:] + V.SHELLS[:2], 20, 15); V.strew(img, dry & ~camp, V.DRIFT, 6, 12, 60)
        V.strew(img, sandy & (S < -4), V.STONE, 26, 17, 8, near=np.abs(S + 9) < 4)
        bed = V.sand(X, Y * 1.1, 34) * np.array([0.95, 0.99, 1.0]); weed = field(X, Y * 1.4, 15, 14); blade = (weed > 0.71) & (S > 9) & (specks(self.xx // 2 + np.round(2 * np.sin(self.yy / 3.0)).astype(int), self.yy // 5, 8) > 0.35)
        bed[blade] = V.pick(ramp("#1f4a40", "#2c6350", "#3f7f5a", "#5b9a62"), 1.6 + 3 * (specks(self.xx // 2, self.yy // 5, 9) - 0.5) + 1.2 * (self.yy % 5 < 2))[blade]
        V.strew(bed, (S > 6) & ~blade, V.STONE + V.SHELLS, 26, 23, 11); self.bed = bed; img[self.pool] = bed[self.pool]
        # palms, in twos, with the shade of their fronds
        kinds = sorted(glob.glob(os.path.join(REPO, "build", "shots", "stages", "cove", "thing-*.png"))); palm = [q for q in (sprite(os.path.relpath(f, os.path.join(REPO, "build", "shots"))) for f in kinds) if q.on.shape[0] > 60]
        self.items = []
        for k, (x, y) in enumerate(((236, 206), (262, 222), (566, 268), (592, 290), (556, 306), (424, 222), (262, 352), (505, 420), (156, 292), (664, 340), (390, 432))): 
            if not floor[y, x]: continue
            V.shade(img, x + 9, y + 5, 27, x, lobes=7); s = palm[(k * 2 + k // 3) % len(palm)]; self.put(flipped(s) if k % 3 == 1 else s, x / 16, y / 16, shade=False)
        self.plants = []
        for (x, y, names, n, k) in ((520, 262, (("reeds", 3), ("fan", 3), ("tuft", 3)), 4, 1), (284, 330, (("fan", 3), ("tuft", 3)), 3, 2), (474, 252, (("tuft", 3), ("reeds", 3)), 3, 3), (556, 372, (("agave", 3), ("dry", 3)), 3, 4), (196, 262, (("bush", 3), ("fan", 3), ("dry", 3)), 3, 5), (420, 396, (("reeds", 3), ("tuft", 3)), 3, 6), (630, 246, (("stalk", 2), ("agave", 3)), 3, 7), (318, 392, (("agave", 3), ("dry", 3)), 3, 8), (222, 392, (("stalk", 1), ("dry", 3)), 3, 9)):
            for (a_, b_, s, n_) in V.group(self, x, y, names, n, k, 24):
                if S[int(b_), int(a_)] < -1 and floor[int(b_), int(a_)]: self.plants.append((a_, b_, s)); V.under(img, s, a_, b_)
        for (x, y, k) in ((498, 254, 0), (512, 262, 3), (306, 378, 2), (640, 300, 1), (210, 330, 3)): self.put(bare(sprite("sprites/boulder-%d.*.png" % k)), x / 16, y / 16)
        # the camp
        self.put(tent(), 285 / 16, 238 / 16); self.put(S_.coffer(), 246 / 16, 247 / 16); 
        for (s, x, y) in ((M.pot(), 344, 228), (M.jar(), 357, 233), (S_.jar(), 333, 222)): s = s[0] if isinstance(s, tuple) else s; self.put(s, x / 16, y / 16)
        fx, fy = fire; q = np.hypot((X - fx) / 12, (Y - fy + 1) / 7) < 1; img[q] = np.array([72, 50, 48]); q = np.hypot((X - fx) / 7, (Y - fy + 1) / 4) < 1; img[q] = np.array([38, 26, 32])
        for k in range(10): a = k * 0.628; V.lay(img, V.STONE[1 if k % 3 else 0], fx + 12 * np.cos(a) + 1, fy + 2 + 7.5 * np.sin(a))
        V.lay(img, V.DRIFT[2], fx - 24, fy + 9); V.lay(img, V.DRIFT[2], fx + 26, fy + 10, flip=True)
        s, top, face = landing(); self.jx, self.jy = 400, 262; self.top, self.face = np.zeros_like(floor), np.zeros_like(floor); a, b = self.jx - s.ox, self.jy; q = (slice(b, b + s.on.shape[0]), slice(a, a + s.on.shape[1])); self.wood = np.zeros_like(img); self.wood[q] = s.rgb; self.top[q], self.face[q] = top, face; self.deck = self.top | self.face
        self.under = (shifted(self.deck, 5, 6) | shifted(self.deck, 3, 3)) & ~self.deck
        for (x, y) in ((373, 303), (427, 303)): self.put(sprite("sprites/torch-0.*.png"), x / 16, y / 16, shade=False)
        self.fires = [(fx, fy, 0)]
        k = V.pools(X, Y, 41, 90, 0.20, 0.92); self.day = cv2.GaussianBlur(self.day, (0, 0), 5); self.day = np.repeat(np.clip(self.day.mean(2, keepdims=True) * 1.2, 0.2, 1), 3, 2) * (k[..., None] * np.array([1.06, 0.99, 0.90]) + (1 - k[..., None]) * np.array([0.10, 0.09, 0.15])); self.rays[:] = 0
        self.light(fx, fy - 6, 9.0, (1.25, 0.74, 0.36), 0.95, 0.16, see=False)
        for (x, y) in ((373, 290), (427, 290)): self.light(x, y, 6.5, (1.2, 0.78, 0.42), 0.75, 0.14, see=False)
        # the water: a breath of small waves, and what touches it: a fish that leaps, drops from the planks, a leaf
        self.leap = (6.4, 462, 318, 494, 322); T, a, b, c, d = self.leap; touch = [(T, a, b, 1.3, 5), (T + 0.1, a, b, -0.8, 4), (T + 0.85, c, d, 2.4, 6), (T + 0.98, c, d, -1.8, 5), (T + 1.15, c, d, 0.9, 5), (9.6, 330, 336, 0.8, 3), (2.2, 470, 350, 0.8, 3), (4.0, 350, 318, 0.7, 3)]
        for k in range(60): touch.append((0.2 * k, 384 + 32 * (k % 2), 316 - 26 * (k % 3), 0.05, 3))
        self.deep = V.Deep(self.pool & ~self.top, (270, 240, 300, 170)).run(EACH + 1, touch); self.air = V.Sea(20, None, 9, 18, 0.45); self.long = V.Sea(46, (1, 0.25), 10, 18, 0.4); self.waves = V.Together((self.air, 0.62), (self.long, 0.42), (self.deep, 1.0))
        self.path = [(0, (176, 318)), (2.2, (282, 282)), (3.0, (330, 266)), (4.0, (398, 262)), (5.1, (400, 321)), (60, (400, 321))]; self.tracks = tracks(self, self.path, 0, 3.6)
        near = lambda x, y: self.pool[min(self.H - 1, int(y)):min(self.H, int(y) + 60), max(0, int(x) - 30):int(x) + 30].any()
        still = [(i[2], i[3], i[4]) for i in self.items if near(i[3], i[4]) and i[4] < 340 and not (370 < i[3] < 430 and i[4] == 303)] + [(s, a, b) for (a, b, s) in self.plants if near(a, b)]; self.mirror = V.Mirror((self.H, self.W)).still(still); a = self.mirror.a
        for x in range(self.W):                                                                            # the landing itself, and its posts
            ys = np.nonzero(self.deck[:, x])[0]
            if len(ys): e = ys.max() + 1; k = 15 if x % 32 in (4, 5, 6, 26, 27, 28) else 7; a[e:e + k, x, :3] = np.asarray(PLANK[1 if k == 7 else 2]); a[e:e + k, x, 3] = 1
        self.still()

    def swim(self, t, k):
        """Where a fish is over the bottom: long loops, never the same."""
        a = t * (0.34 + 0.06 * k) + k * 2.1; return 432 + 70 * np.cos(a) + 16 * np.sin(a * 2.3 + k), 332 + 24 * np.sin(a * 1.3 + k) + 5 * np.sin(a * 3)

    def paint(self, v):
        t = v.t; X, Y = v.xx, v.yy; S = self.S[v.q]; pool = self.pool[v.q]
        for (T, a, b, foot, an) in self.tracks:
            if T > t: continue
            m = (((X - a) * np.cos(an) + (Y - b) * np.sin(an)) / 3.0) ** 2 + ((-(X - a) * np.sin(an) + (Y - b) * np.cos(an)) / 1.7) ** 2 < 1; m &= S < 0; v.img[m] *= 0.74
        bed = v.img.copy()
        for k in range(5):
            x, y = self.swim(t, k); x1, y1 = self.swim(t + 0.1, k); s = FISH[int(t * 6 + k) % 3]; s = flipped(s) if x1 < x else s
            m = (np.abs(X - x) < 4) & (np.abs(Y - y - 7) < 1.8); bed[m] *= 0.66
            for (j, i) in np.argwhere(s.on):
                a, b = int(y) + j - v.y0, int(x) + i - 3 - v.x0
                if 0 <= a < v.H and 0 <= b < v.W and pool[a, b]: bed[a, b] = s.rgb[j, i] * 1.05
        wander = 5 * (field(X * 1.0, Y * 1.0, 22, 31) - 0.5); depth = np.clip((S - 1 + wander) / 50, 0, 1) ** 0.8
        gx, gy = V.water(v, pool, bed, depth, self.waves, t, POOL, ((168, 222, 208), (244, 255, 246)), v.x0, v.y0, 1.12, 1.5, show=0.34, mirror=self.mirror.with_(v.q, v.x0, v.y0, self.shown), clear=0.66, sky=(196, 226, 222))
        n = field(X * 1.0 + 3 * t, Y * 1.0, 9, 3); e = pool & (S < 2.2 + 1.4 * np.sin(t * 0.9 + X / 26.0)); v.img[e] = v.img[e] * 0.5 + np.array([222, 240, 214]) * 0.5; e = pool & (S < 0.9) & (n > 0.35); v.img[e] = np.array([246, 252, 234])
        u = self.under[v.q] & pool; v.img[u] *= np.array([0.52, 0.56, 0.66]); d = self.deck[v.q]; v.img[d] = self.wood[v.q][d]; v.glow[d] = 0
        line = shifted(self.face[v.q], 0, 1) & pool & ~d & (field(X * 1.0 + 5 * t, Y * 1.0, 5, 6) > 0.4); v.img[line] = np.array([196, 232, 218])
        for (a, y0, tall, wide, c) in ((373, 312, 30, 3.2, (255, 190, 96)), (427, 312, 30, 3.2, (255, 190, 96)), (322, 268, 26, 5.0, (255, 156, 70))):          # what burns lies in the water, broken by it
            z = (Y - y0) / tall; r = wide * (1.1 - 0.6 * np.clip(z, 0, 1)); m = pool & ~d & (z > 0) & (z < 1) & (np.abs(X - a - np.round(2.2 * gx + 1.5 * np.sin(Y * 0.7 + t * 3))) < r) & ((np.sin(Y * 1.25 - t * 2.0 + gy * 2) + 1.1 * (1 - z)) > 0.15); f = 0.72 * (1 - 0.6 * np.clip(z, 0, 1)); v.img[m] = v.img[m] * (1 - f[m][:, None]) + np.array(c) * f[m][:, None]; v.glow[m] = 0.55
        for (a, b, r) in self.feet: m = ((X - a) / r) ** 2 + ((Y - b) / (r * 0.42)) ** 2 < 1; v.img[m] *= np.array([0.60, 0.54, 0.60])

    def frame(self, t, w=480, high=270):
        x, y, f = walker(t, self.path); x0, y0 = int(key(t, (0, 164.0), (9.0, 190.0))), int(key(t, (0, 158.0), (9.0, 164.0))); self.feet = [(x, y - 1, 6.5)]
        if t > 5.6: f = figure(LOOKS[1], "front", None, None)
        self.shown = [(f, x, y, 9 if self.deck[int(y) - 3, int(x)] else 0)]
        for a_ in (373, 427): self.shown.append((sprite("sprites/torch-0.*.png"), a_, 303, 10))
        things = [(y + 1, f, x, y, None, False)]
        for k, (a, b, s) in enumerate(self.plants): things.append((b, leaning(s, 1.1 * np.sin(t * 1.1 + a * 0.05) + 0.5 * np.sin(t * 2.3 + b)), a, b, None, False))
        for (a, b, k) in self.fires: s = flame(t, k); things.append((b + 2, s, a, b + 1, s, False))
        T, a, b, c, d = self.leap; u = (t - T) / 0.85
        if 0 < u < 1: s = FISH[int(t * 10) % 3]; self.shown.append((s, a + (c - a) * u, b + (d - b) * u, int(60 * u * (1 - u)))); things.append((900, s, a + (c - a) * u, b + (d - b) * u - 60 * u * (1 - u), s, False, 1.0, 0.8))
        for k in range(3): q = t * (0.5 + 0.2 * k) + k * 2; things.append((600, creature("butterfly", "Side", int(t * 9 + k) % 2), (530, 300, 470)[k] + 26 * np.cos(q), (262, 318, 252)[k] + 12 * np.sin(q * 1.7), None, False))
        bt = t - 1.4                                                                                                # two birds that had come to drink
        for k, (a, b) in enumerate(((352, 288), (340, 296))):
            if bt < 0.15 * k: things.append((b, creature("bluebird", "Side", int(t * 1.6 + k * 0.6) % 2), a, b, None, False))
            elif bt < 3: q = bt - 0.15 * k; things.append((900, creature("bluebird", "Side", 2 + int(t * 13 + k) % 2), a + q * 105, b - q * 66 - 8 * np.sin(q * 6), None, False))
        def air(v):
            for k, (a, b, wd) in enumerate(((236, 236, 24), (468, 300, 40), (590, 330, 26))): shaft(v, a, b, wd, 210, (60, 54, 40), 0.55, 0.34, k)
            motes(v, 40, 6, (x0, y0, x0 + w, y0 + high), (222, 255, 170), 4, 8, 0.7, big=0.2)
            for k in range(7):                                                                                     # sparks off the fire, and smoke
                u = (t * 0.7 + h(k, 1, 3)) % 1; add(v, 322 + 6 * np.sin(u * 7 + k) + 5 * u, 236 - 34 * u, (255, 190, 90), 1 - u)
        return self.picture(x0, y0, w, high, t, things, [(x, y - 6, 4.6, WARM, 0.18)], (0.17, 0.20, 0.30), day=1.0, paint=self.paint, air=air, bloom=0.34)


def film_frame(p, t): return p.frame(t)


if __name__ == "__main__":
    out = sys.argv[1]; p = Oasis()
    if len(sys.argv) > 2 and sys.argv[2] == "film": film(p.frame, EACH, os.path.join(out, "oasis.mp4"), said=((0.4, 6.0, "The oasis", "Somebody camped here: a tent, a fire, a landing"),))
    else:
        for t in (1.0, 6.8, 7.9): save(p.frame(t), os.path.join(out, "oasis-%d.png" % (t * 10)), 4)
