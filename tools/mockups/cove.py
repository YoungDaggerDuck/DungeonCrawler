# The hidden beach, its second round (23 December 2026; the owner: "improve forest path and beach with fossil! We can make both better!", and then: "AS LIVELY, INTERESTING, and less bare! Not overcrowded").
# A bay of warm sand under an opening in the roof. An old whale lies on its back in it, and one can walk in between its ribs. The sea is real waves (lively.Sea) over clear shallows; it runs up the sand, slowly, leaves
# a line of foam and wet sand, and takes the footprints. While somebody walks there, three small turtles come out of the sand and make for the water.
#
#   python3 -I tools/mockups/stage_maps.py cove && tools/check.sh --plain StageShots && python3 -I tools/mockups/cove.py out-folder [film]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
from calm import creature, tracks  # noqa: E402
from fossil import whale  # noqa: E402
import lively as V  # noqa: E402

SEA = ramp("#b9dcc0", "#8fd0bf", "#66bfb8", "#47a9ad", "#338fa0", "#277691", "#1f5f7f", "#1a4c6d", "#173d5b")
FOAM = [np.array([214, 240, 232], np.float32), np.array([255, 255, 250], np.float32)]
EACH = 13.0

TURTLE = [V.drawn(r, dict(a="#7fae5c", b="#3f6a44", c="#5f9a4e", d="#a6cf6a", e="#8fbf66", f="#24402e")) for r in (["a..bb..a", "aabccbaa", ".bcddcb.", ".bcdccb.", ".abccba.", "a..bb..a", "...ee...", "...ff..."], ["...bb...", ".abccba.", "abcddcba", ".bcdccb.", "aabccbaa", "a..bb..a", "...ee...", "...ff..."])]
CRAB = [V.drawn(["a.......a", "bb.e.e.bb", ".b.b.b.b.", "..bcccb..", ".bccccca.", "d.bbbbb.d", ".d.d.d.d."], dict(a="#ffb27a", b="#d9543a", c="#f07a4c", d="#9c3430", e="#2a1420")), V.drawn(["aa.....aa", ".b.e.e.b.", ".bbb.bbb.", "..bcccb..", ".bccccca.", ".dbbbbbd.", "d..d.d..d"], dict(a="#ffb27a", b="#d9543a", c="#f07a4c", d="#9c3430", e="#2a1420"))]


def turned(s, k):
    """A small picture turned by quarters."""
    o = Sheet(*(s.on.shape[::-1] if k % 2 == 0 else s.on.shape)); o.on, o.rgb = np.rot90(s.on, k).copy(), np.rot90(s.rgb, k).copy(); o.ox, o.oy = o.on.shape[1] // 2, o.on.shape[0]; return o


def bare(s):
    """One of the owner's rocks without the grass at its foot: it stands in sand."""
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); green = (s.rgb[..., 1] > s.rgb[..., 0] * 1.06) & (s.rgb[..., 1] > s.rgb[..., 2] * 1.05); o.on[:] = s.on & ~green; o.rgb[:] = s.rgb; return o


class Cove(Place):
    def __init__(self):
        super().__init__("cove")
        X, Y = self.xx.astype(np.float32), self.yy.astype(np.float32); img = self.img; tiles = V.whole(np.array([[float(self.line(np.float32(x * 16 + 8), np.float32(y * 16 + 8))) > 0 for x in range(self.tw)] for y in range(self.th)])); self.tiles = tiles; S = V.tiled(tiles, X, Y, 5); far = np.clip((np.abs(S) - 6) / 34, 0, 1); S = (S * (1 - far) + self.line(X, Y) * far).astype(np.float32); self.S = S; floor = self.area(self.at_("-^"))
        rock = ~floor; green = img[..., 1] > img[..., 0] * 1.02; sandy = floor & ~green & (img.mean(2) > 40) & (img[..., 0] > img[..., 2] * 1.25) & ~cv2.erode(rock.astype(np.uint8), np.ones((3, 3))).astype(bool); self.sandy = sandy; self.stone[:] = ~green
        faces = np.zeros_like(floor)
        fresh = V.sand(X, Y, 0, img); up = shifted(rock, 0, 7) | shifted(rock, 3, 3); fresh[up] *= np.array([0.80, 0.76, 0.80]); img[sandy] = fresh[sandy]
        # what lies about: under the rock driftwood and stones, on the sand shells, along the last tide weed and more shells
        dry = sandy & (S < -18); tide = np.abs(S + 21 + 7 * np.sin(X / 23) + 4 * np.sin(X / 9.0)) < 2.5; body = np.hypot((X - 500) / 150, (Y - 160) / 46) < 1
        V.strew(img, dry & ~body, V.STONE, 40, 3, near=cv2.dilate(rock.astype(np.uint8), np.ones((70, 70), np.uint8)) > 0); V.strew(img, dry, V.STONE[1:] + V.SHELLS[:3], 24, 5); V.strew(img, dry & ~body, V.DRIFT, 9, 11, 40)
        V.strew(img, sandy, V.WEED + V.WEED + V.SHELLS, 46, 7, 10, near=tide)
        # under the water: weed in dark patches that lean, stones, shells, stars
        bed = V.sand(X, Y * 1.1, 4) * np.array([0.96, 0.99, 1.0]); weed = field(X, Y * 1.3, 26, 14) * 0.7 + field(X, Y * 1.3, 9, 15) * 0.3
        blade = (weed > 0.60) & (S > 34) & (specks(self.xx // 2 + np.round(2 * np.sin(self.yy / 3.0)).astype(int), self.yy // 5, 8) > 0.30); bed[blade] = V.pick(ramp("#1f4a40", "#2c6350", "#3f7f5a", "#5b9a62"), 1.4 + 3 * (specks(self.xx // 2, self.yy // 5, 9) - 0.5) + 1.2 * (self.yy % 5 < 2))[blade]
        V.strew(bed, (S > 10) & ~blade, V.SHELLS + V.STONE + V.SHELLS[3:], 110, 21, 11); self.bed = bed; self.S = S; self.sea = floor & (S > -34); img[floor & (S > 0)] = bed[floor & (S > 0)]
        palms = [i for i in self.items if i[2].on.shape[0] > 60]
        # the whale
        cx, cy = 500, 160; self.items = [i for i in self.items if not (i[3] > 340 and i[3] < 700 and 100 < i[4] < 215)]; parts = whale(); mask = np.zeros_like(floor)
        for s, x, y, sh, w in parts:
            a, b = int(round(cx + x)) - s.ox, int(round(cy + y)) - s.oy; mask[b:b + sh.shape[0], a:a + sh.shape[1]] |= sh
        q = mask & sandy; img[q] *= np.array([0.66, 0.58, 0.62]); lip = shifted(q, 0, 1) & ~q & sandy & (field(X, Y, 6, 3) > 0.5); img[lip] = np.minimum(255, img[lip] * 1.08)
        for s, x, y, sh, w in parts:
            if w == "back":
                a, b = int(round(cx + x)) - s.ox, int(round(cy + y)) - s.oy; r = img[b:b + s.on.shape[0], a:a + s.on.shape[1]]; r[s.on] = s.rgb[s.on]
            else: self.put(s, (cx + x) / 16, (cy + y) / 16, shade=False, line=int(round(cy + y)) + (0 if w == "rib" else 10), foot=(int(cx + x), int(cy + y) + 6))
        # palms, each with the shade of its fronds; what grows stands in groups, and there is empty sand between them
        for i in palms: V.shade(img, i[3] + 9, i[4] + 5, 27, i[3], lobes=7)
        self.plants = []
        for (x, y, names, n, k) in ((205, 176, (("fan", 3), ("tuft", 3)), 3, 1), (318, 116, (("fern", 3), ("rose", 2), ("tuft", 3)), 4, 2), (672, 132, (("stalk", 2), ("agave", 3), ("dry", 3)), 4, 3), (790, 196, (("tuft", 3), ("fan", 3)), 3, 4), (596, 108, (("bush", 3), ("fern", 3)), 3, 5), (150, 230, (("dry", 3), ("agave", 3)), 3, 6), (420, 100, (("tuft", 3), ("bush", 3)), 3, 7)):
            for (a, b, s, n_) in V.group(self, x, y, names, n, k, 22):
                if sandy[int(b), int(a)] or green[int(b), int(a)]: self.plants.append((a, b, s)); V.under(img, s, a, b)
        for (x, y, k) in ((236, 196, 0), (252, 203, 3), (686, 204, 2), (760, 250, 1), (176, 262, 1), (612, 246, 3), (330, 290, 2), (694, 312, 0)):
            s = bare(sprite("sprites/boulder-%d.*.png" % k)); self.put(s, x / 16, y / 16); 
        self.rocks = [(330, 290), (694, 312)]; self.mirror = V.Mirror((self.H, self.W)).still([(i[2], i[3], i[4] - 2) for i in self.items if (i[3], i[4]) in self.rocks])
        # the light: warm pools of day, and shade between them
        self.day = cv2.GaussianBlur(self.day, (0, 0), 5); k = V.pools(X, Y, 12, 96, 0.40, 1.10); near = np.clip(1.25 - np.hypot((X - 500) / 190, (Y - 175) / 95), 0, 0.75); k = np.maximum(k, near + 0.32); self.day = np.repeat(np.clip(self.day.mean(2, keepdims=True) * 1.25, 0.25, 1), 3, 2) * (k[..., None] * np.array([1.05, 1.0, 0.93]) + (1 - k[..., None]) * np.array([0.0, 0.04, 0.12]))
        self.rays[:] = 0
        self.swell, self.chop = V.Sea(44, (0.10, -1.0), 3, 20, 0.42), V.Sea(17, None, 5, 20, 0.5)
        cells = np.random.default_rng(5).random((26 * 26, 2)) * 256; g = np.mgrid[0:256, 0:256].transpose(1, 2, 0).reshape(-1, 1, 2).astype(np.float32); d = np.abs(g - cells[None, :340].astype(np.float32)); d = np.minimum(d, 256 - d); d = np.sort(np.hypot(d[..., 0] * 1.5, d[..., 1]), 1); self.lace = (d[:, 1] - d[:, 0]).reshape(256, 256).astype(np.float32)
        self.path = [(0, (268, 232)), (2.6, (424, 226)), (3.6, (486, 214)), (4.3, (520, 193)), (4.9, (520, 163)), (6.6, (520, 163)), (7.2, (524, 194)), (8.6, (596, 222)), (60, (596, 222))]
        self.tracks = tracks(self, self.path, 0, 8.6)
        self.hatch = [(6.2, 640, 214), (6.9, 655, 218), (7.7, 627, 217)]
        self.still()

    def shore(self, a, b): return float(self.S[int(np.clip(b, 0, self.H - 1)), int(np.clip(a, 0, self.W - 1))])

    @staticmethod
    def line(X, Y): return Y - (270 + 15 * np.sin(X / 92 + 0.4) + 5 * np.sin(X / 31 + 2) + 26 * np.clip((X - 660) / 160, 0, 1) ** 1.5 - 0.05 * np.maximum(260 - X, 0))

    T = 6.6

    def reach(self, t, X):
        """How far up the sand the water stands along the shore, and how long since it was at its highest: a wave comes up in two seconds, and runs back in four."""
        out, age = None, None
        for (off, tall, seed) in ((0.0, 15.0, 0), (0.52, 8.0, 7)):
            p = t / self.T + off + 0.10 * np.sin(X / 120 + seed) + 0.05 * np.sin(X / 47 + 2 + seed); n = np.floor(p); u = p - n
            a = tall * (0.72 + 0.34 * np.sin(X / 58 + n * 2.1 + seed) * np.sin(X / 143 + n)); r = np.where(u < 0.32, np.sin(u / 0.32 * np.pi / 2), 0.5 + 0.5 * np.cos((u - 0.32) / 0.68 * np.pi)) * a - 3
            if out is None: out, age = r, u
            else: q = r > out; out, age = np.where(q, r, out), np.where(q, u, age)
        return out, age

    def paint(self, v):
        t = v.t; X, Y, S = v.xx, v.yy, self.S[v.q]; floor = self.sea[v.q]; line = X[0].astype(np.float32); R, age = self.reach(t, line); up = -S; q = np.arange(0, 6.6, 0.33)
        most = np.max([self.reach(t - a, line)[0] - 0.8 * a for a in q], axis=0); most = cv2.GaussianBlur(most.astype(np.float32)[None], (0, 0), 5)[0]                                  # wet as far as it has lately been, and drying from the top
        sand_ = floor & (up > 0); wet = sand_ & (up < most + 2 + 1.5 * np.sin(X / 5.0)); v.img[wet] *= np.array([0.70, 0.70, 0.76]); sheen = wet & (up < R + 12) & (up > R); g = cv2.GaussianBlur((np.clip((age - 0.30) * 5, 0, 1) * np.clip((1.0 - age) * 6, 0, 1)).astype(np.float32)[None], (0, 0), 14)[0][None, :, None] * np.ones((v.H, 1, 1)); v.img[sheen] = (v.img * (1 - 0.14 * g) + np.array([26, 36, 40]) * g)[sheen]
        for (T, a, b, foot, an) in self.tracks:
            if T > t or v.xx[0, 0] - 5 > a or a > v.xx[0, -1] + 5: continue
            u = -self.shore(a, b)
            if any(self.reach(z, np.float32(a))[0] > u for z in np.arange(T, t, 0.3)): continue
            m = (((X - a) * np.cos(an) + (Y - b) * np.sin(an)) / 3.0) ** 2 + ((-(X - a) * np.sin(an) + (Y - b) * np.cos(an)) / 1.7) ** 2 < 1; m &= S < 0; v.img[m] *= 0.72; e = shifted(m, 0, 1) & ~m & (S < 0); v.img[e] = np.minimum(255, v.img[e] * 1.10)
        for (a, b, r) in self.feet: m = ((X - a) / r) ** 2 + ((Y - b) / (r * 0.42)) ** 2 < 1; v.img[m] *= np.array([0.60, 0.54, 0.60])
        for (T, a, b) in self.hatch:                                                                             # what the turtles leave behind them
            u = np.clip((t - T) / 1.0, 0, 9); y1 = b + min(u * 9.0, 60); m = (np.abs(np.abs(X - a - 1.2 * np.sin(Y / 4.0)) - 2.5) < 0.6) & (Y > b) & (Y < y1) & (Y % 3 < 2) & ~wet & (S < 0); v.img[m] *= 0.74
        over = floor & (up < R); depth = np.clip((S + 6 + 7 * (field(X * 1.0, Y * 1.0, 30, 31) - 0.5)) / 118, 0, 1) ** 0.85; bed = np.where((S > 0)[..., None], self.bed[v.q], v.img)
        gs = self.swell.slopes(t, v.x0, v.y0, v.W, v.H); chop = self.chop
        class Both:                                                                                              # long waves that come in, and small ones every way between them
            @staticmethod
            def slopes(t_, x0, y0, w, high, drift): a, b = chop.slopes(t_, x0, y0, w, high, drift); near = np.clip((S + 10) / 60, 0.25, 1); return (0.45 * a + 0.55 * gs[0]) * near, (0.45 * b + 0.75 * gs[1]) * near
        V.water(v, over, bed, depth, Both, t, SEA, ((176, 226, 214), (246, 255, 246)), v.x0, v.y0, 1.05, 1.6, show=0.16, mirror=self.mirror.with_(v.q, v.x0, v.y0, self.shown), sky=(200, 232, 226))
        # foam: a bright lip where it runs up, a lace behind it that opens and is gone, and lines of it that come in from farther out
        roll = Y + (R * 0.7)[None, :]; a, b = field(X * 1.0, roll, 9, 21) - 0.5, field(X * 1.0, roll, 9, 22) - 0.5; lace = self.lace[np.round(roll + 13 * a).astype(int) % 256, np.round(X + 15 * b).astype(int) % 256] + 9 * smooth_(0.50, 0.36, field(X * 1.0, roll * 1.8, 21, 23)); back = R - up; rising = (age < 0.36)
        v.img[over & (back < 9) & (back >= 0)] = (v.img * 0.72 + np.array([188, 226, 212]) * 0.28)[over & (back < 9) & (back >= 0)]
        thin = 2.0 * np.clip(1 - back / 20, 0, 1) * np.clip(1.25 - age * 1.15, 0, 1); m = over & (back > 1) & (lace < thin); v.img[m] = v.img[m] * 0.15 + FOAM[0] * 0.85
        n = field(X * 1.0, Y * 0.4 + t * 2, 9, 3); m = over & (back < np.where(rising, 1.0 + 2.0 * n, 0.9)) & (rising | (n > 0.34)); v.img[m] = FOAM[1] if True else 0; v.glow[m] = 0.15
        m = floor & (up > R) & (up < R + 1.5) & rising; v.img[m] *= 0.80
        for (off, k_) in ((0.0, 0), (0.52, 7)):
            p = t / self.T + off + 0.10 * np.sin(line / 120 + k_) + 0.05 * np.sin(line / 47 + 2 + k_); u = p - np.floor(p); go = np.clip((u - 0.42) / 0.58, 0, 1); far = 62 * (1 - go) ** 1.15 + 2; along_ = 0.65 * field(X * 1.0 + 300 * np.floor(p), Y * 0.0 + 9, 60, 11 + k_) + 0.35 * field(X * 1.0 + 300 * np.floor(p), Y * 0.0 + 9, 21, 12 + k_); tall = np.clip((along_ - 0.60 + 0.36 * smooth_(0.05, 0.75, go)) / 0.16, 0, 1) * (0.35 + 0.65 * smooth_(0.10, 0.70, go))
            z = S - far - 6 * np.sin(X / 44 + k_) - 7 * (field(X * 1.0, Y * 0.0 + 40 * k_ + 3, 26, 17) - 0.5) - 2.2 * (field(X * 1.0 + 6 * t, Y * 0.0 + 3, 6, 18) - 0.5); q = floor & (go > 0.02) & (go < 0.995) & (tall > 0.05); a = q & (z > -4) & (z < -0.6); v.img[a] *= 0.86
            a = q & (z >= 0) & (z < 7 * tall + 1.5); v.img[a] = v.img[a] * 0.80 + np.array([150, 214, 200]) * 0.20; a = q & (np.abs(z) < 0.35 + 1.25 * tall * (0.55 + 0.9 * field(X * 1.0 + 9 * t, Y * 0.0, 11, 19))) & (tall > 0.18 + 0.25 * field(X * 1.0 + 7 * t, Y * 0.0, 8, 20)); v.img[a] = FOAM[1]; v.glow[a] = 0.12
            a = q & (z > 1) & (z < 12) & (lace < 1.5 * tall * (1 - z / 12)); v.img[a] = FOAM[0]
        for (a, b) in self.rocks: d = np.hypot(X - a, (Y - b + 3) * 1.7); r = 13 + 1.6 * np.sin(t * 1.4 + a) + 2.5 * field(X * 1.0, Y + t * 3, 7, 5); m = over & (np.abs(d - r) < 1.0) & (field(X * 1.0 + t * 4, Y * 1.0, 6, 8) > 0.42); v.img[m] = FOAM[0]

    def frame(self, t, w=480, high=270):
        x, y, f = walker(t, self.path); x0, y0 = int(key(t, (0, 216.0), (9.0, 268.0))), int(key(t, (0, 74.0), (9.0, 70.0)))
        things = [(y + 1, f, x, y, None, False)]; self.shown = [(f, x, y, 0)]; self.feet = [(x, y - 1, 6.5)] + [(c_, 249, 5) for c_ in (410 + 26 * np.sin(t * 0.55) + 6 * np.sin(t * 1.7),)]
        for k, (a, b, s) in enumerate(self.plants): things.append((b, leaning(s, 1.1 * np.sin(t * 1.1 + a * 0.05) + 0.5 * np.sin(t * 2.3 + b)), a, b, None, False))
        for k, (T, a, b) in enumerate(self.hatch):
            u = t - T
            if u < 0: continue
            yy = b + u * 9.0; S = self.shore(a, yy); r = float(self.reach(t, np.float32(a))[0]); swim = -S < r - 3
            if S > 26: continue
            things.append((yy + 1, TURTLE[int(t * (5 if not swim else 3) + k) % 2], a + 1.2 * np.sin(yy / 4), yy + 4, None, False, 0.55 if swim else 1.0))
        c = 410 + 26 * np.sin(t * 0.55) + 6 * np.sin(t * 1.7); go = abs(np.cos(t * 0.55)) > 0.3; things.append((250, CRAB[int(t * 9) % 2 if go else 0], c, 250, None, False))
        b = t - 4.0                                                                                               # a bird on the skull, until he comes near
        if b < 0: things.append((400, creature("bluebird", "Side", int(t * 1.2) % 2), 428, 118, None, False))
        elif b < 3: things.append((900, creature("bluebird", "Side", 2 + int(t * 13) % 2), 428 + b * 90, 118 - b * 62 - 10 * np.sin(b * 6), None, False))
        for k in range(3): a = t * (0.5 + 0.2 * k) + k * 2; things.append((600, creature("butterfly", "Side", int(t * 9 + k) % 2), 330 + 170 * k + 26 * np.cos(a), 122 + 14 * np.sin(a * 1.7), None, False))
        def air(v):
            for k, (a, b, wd) in enumerate(((352, 196, 26), (506, 190, 40), (672, 178, 24))): shaft(v, a, b, wd, 200, (70, 58, 32), 0.62, 0.34, k)
            motes(v, 40, 6, (x0, y0, x0 + w, y0 + 170), (255, 240, 200), 3, 8, 0.5)
        return self.picture(x0, y0, w, high, t, things, [(x, y - 6, 4.6, WARM, 0.18)], (0.17, 0.19, 0.25), day=1.0, paint=self.paint, air=air, bloom=0.14)


def smooth_(a, b, x): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)


from calm import leaning  # noqa: E402


def film_frame(p, t): return p.frame(t)


if __name__ == "__main__":
    out = sys.argv[1]; p = Cove()
    if len(sys.argv) > 2 and sys.argv[2] == "film": film(p.frame, EACH, os.path.join(out, "cove.mp4"), said=((0.4, 6.2, "The hidden beach", "An old whale, with ribs you can walk between"), (7.0, 12.4, "", "Small turtles make for the water")))
    else:
        for t in (3.0, 5.6, 9.0): save(p.frame(t), os.path.join(out, "cove-%d.png" % (t * 10)), 4)
