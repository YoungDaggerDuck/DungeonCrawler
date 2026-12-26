# Calm places (milestone 20; the owner, 23 December: "then, next up some more chill/simpler ideas! Maybe a nice jungle path, a hidden beach with fossil, snow biomes, etc!"). Nothing to solve
# in them and nobody to fight: a place to walk through, each with one small thing that happens.
#
#   The jungle path   plants lean aside for whoever walks by; a fawn stands in the way, looks, and is off
#   The hidden beach  the water runs up the sand and takes the footprints away; a very old whale lies half out of the sand
#   The snow hollow   snow keeps the way one has come; on the pond's ice one slides; a white rabbit leaves a track of its own
#   The warm spring   rings of colour round a basin too deep to see into; sit in it, and hearts come back
#
# The ground, water, rock, grass, plants, palms and animals are the game's own (StageShots); the jungle tree and the pine are the owner's (docs/art/licensed/07, 01).
#
#   python3 -I tools/mockups/calm.py out-folder [film]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
import water as W  # noqa: E402
from brush import Canvas, spline  # noqa: E402

EACH, FPS = 12.0, 24
LICENSED = os.path.join(REPO, "docs", "art", "licensed")


def creature(name, facing, frame):
    return sprite("creatures/%s-%s-%d.*.png" % (name, facing, frame))


def leaning(s, k):
    """A plant that leans `k` pixels at its top, whole pixels a row: its foot stays."""
    if abs(k) < 0.5: return s
    o = Sheet(s.on.shape[1] + 12, s.on.shape[0], s.ox + 6, s.oy)
    for y in range(s.on.shape[0]):
        d = 6 + int(round(k * np.clip((s.oy - y) / max(6, s.oy), 0, 1) ** 1.3)); o.rgb[y, d:d + s.on.shape[1]] = s.rgb[y]; o.on[y, d:d + s.on.shape[1]] = s.on[y]
    return o


def picture_of(rgb, on, ox, oy):
    s = Sheet(rgb.shape[1], rgb.shape[0], ox, oy); s.rgb[:], s.on[:] = rgb, on; return s


def grid(f, step, box):
    """A piece of one of the owner's pictures, at the size it was drawn at: `box` in its own pixels."""
    a = np.asarray(Image.open(os.path.join(LICENSED, f)).convert("RGBA")).astype(np.float32); a = a[step // 2::step, step // 2::step]
    x0, y0, x1, y1 = box; return a[y0:y1, x0:x1]


def jungle_trees():
    """The owner's jungle tree and regular tree: what stands, and the patch of grass at its foot, which is ground. A few of them in other greens."""
    a = np.asarray(Image.open(os.path.join(LICENSED, "07-trees.png")).convert("RGBA")).astype(np.float32)
    out = []
    for f in ("jungle", "regular"):
        i = np.asarray(Image.open(os.path.join("/home/claude/progress/tree-pixels", f + ".png")).convert("RGBA")).astype(np.float32)
        on = i[..., 3] > 128; rgb = i[..., :3]; yy = np.mgrid[0:i.shape[0], 0:i.shape[1]][0]
        low = yy > i.shape[0] * 0.70; green = rgb[..., 1] > rgb[..., 0] * 1.05
        cols = np.nonzero(on & ~green & low)[1]; foot = np.nonzero((on & ~green & low).any(1))[0].max(); ox = int(np.median(cols))
        out.append((rgb, on & ~(low & green), on & low & green, ox, foot + 1))
    return out


def pine():
    """The owner's pine, and the same with snow on its boughs: wherever a bough faces up."""
    a = grid("01-trees.png", 7, (112, 34, 162, 130))
    rgb = a[..., :3]; chk = (np.ptp(rgb, axis=2) < 9) & (rgb.mean(2) > 100); on = ~chk
    n, lab = cv2.connectedComponents(on.astype(np.uint8)); big = np.argmax(np.bincount(lab.ravel())[1:]) + 1; on = lab == big
    ys, xs = np.nonzero(on); rgb, on = rgb[ys.min():ys.max() + 1, xs.min():xs.max() + 1], on[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    H, w = on.shape; trunk = np.zeros_like(on); trunk[int(H * 0.60):] = (rgb[int(H * 0.60):, :, 0] > rgb[int(H * 0.60):, :, 1] * 1.02); out = []
    tone = rgb[..., 1]; SN = ramp("#5c7ca6", "#86a6c8", "#b4cde2", "#dcebf5", "#ffffff")
    for seed in range(3):
        q = rgb.copy(); q[~trunk] = q[~trunk] * np.array([1.0, 1.16, 1.15]) + np.array([14, 26, 40]); q[trunk] = q[trunk] * 1.15 + 14
        soft = cv2.GaussianBlur(tone, (0, 0), 1.2); up = on & ~trunk & ((soft > np.roll(soft, -3, 0) + 2.2 - 2.2 * specks(np.mgrid[0:H, 0:w][1] // 4, np.mgrid[0:H, 0:w][0] // 3, seed)) | (tone > 70) | ~shifted(on, 0, 1))
        up = cv2.morphologyEx(up.astype(np.uint8), cv2.MORPH_CLOSE, np.ones((2, 3), np.uint8)) > 0; up &= on & ~trunk
        yy, xx = np.mgrid[0:H, 0:w]; t = 3.1 - 2.0 * np.clip((xx - w / 2) / (w / 2), -0.4, 1) - 1.2 * (~shifted(up, 0, -1)) + 1.0 * (~shifted(up, 0, 1))
        q[up] = tones(SN, t)[up]; foot = np.nonzero(trunk.any(1))[0].max()
        cols = np.nonzero(trunk[-10:])[1]; out.append(picture_of(q, on, int(np.median(cols)) if len(cols) else w // 2, H - 1))
    return out


def tracks(p, path, t0, t1, every=8.0):
    """Where feet have been put down along a path: (when, x, y, which foot, the way)."""
    out, gone, last, foot = [], 0.0, along(t0, *path), 1
    for t in np.arange(t0, t1, 1 / 60):
        at = along(t, *path); d = np.hypot(at[0] - last[0], at[1] - last[1]); gone += d
        if gone > every: a = np.arctan2(at[1] - last[1], at[0] - last[0]); out.append((t, at[0] - np.sin(a) * 2.6 * foot, at[1] + np.cos(a) * 1.8 * foot, foot, a)); foot = -foot; gone = 0
        last = at
    return out


# ------------------------------------------------------------------------------------------------------------ the jungle path

class Jungle(Place):
    way = staticmethod(lambda x: 17.5 - 4.6 * np.sin((x - 5) / 36 * np.pi * 1.6) + 0.5)

    def __init__(self):
        super().__init__("jungle")
        self.brook = self.area(self.at_("&")); X, Y = self.xx, self.yy
        kinds = jungle_trees(); rng = np.random.default_rng(8); put = []
        for k in range(4000):
            x, y = rng.random() * self.tw, rng.random() * self.th
            i, j = int(x), int(y)
            if self.map[j][i] not in "^*": continue
            d = y - self.way(x)
            if -2.35 < d < 7.4: continue                       # clear of the way and of the brook; the near ones stand low in the view, below the way
            if any(abs(x - a) < 2.05 and abs(y - b) < 1.45 for a, b, _ in put): continue
            put.append((x, y, k)); 
            if len(put) > 70: break
        self.items = [i for i in self.items if min([np.hypot(i[3] / 16 - a, (i[4] / 16 - b) * 1.6) for a, b, _ in put] + [9]) > 1.5]
        for (x, y, k) in put:
            rgb, on, patch, ox, oy = kinds[0 if h(k, 1) < 0.72 else 1]; g = 0.86 + 0.24 * h(k, 2); q = rgb * np.array([g * (0.90 + 0.16 * h(k, 3)), g, g * 0.94])
            X0, Y0 = int(x * 16) - ox, int(y * 16) - oy
            r = np.hypot((X - x * 16 - 9) / 34, (Y - y * 16 - 3) / 17); m = r < 1; self.img[m] *= np.where(r < 0.72, 0.60, 0.76)[m][:, None] * np.array([0.92, 1.0, 1.0])
            ys, xs = np.nonzero(patch); ok = (ys + Y0 >= 0) & (ys + Y0 < self.H) & (xs + X0 >= 0) & (xs + X0 < self.W); self.img[ys[ok] + Y0, xs[ok] + X0] = rgb[ys[ok], xs[ok]] * 0.78
            self.put(picture_of(q, on, ox, oy), x, y, shade=False)
        self.plants = []
        names = ["fern", "fanleaf", "tallgrass", "fern", "fanleaf", "bush", "fern", "tallgrass", "fanleaf", "fern", "nightshade", "fanleaf", "bush", "veilorchid"]
        for k in range(300):
            x = 4 + 38 * h(k, 1, 5); side = -1 if h(k, 2, 5) < 0.55 else 1; y = self.way(x) + side * (1.35 + 1.5 * h(k, 3, 5) ** 1.5)
            if self.map[int(y)][int(x)] not in "^*" or any(np.hypot(x - a, (y - b) * 1.3) < 0.82 for a, b, *_ in self.plants): continue
            n = names[int(h(k, 4, 5) * len(names))]; self.plants.append((x, y, sprite("sprites/%s-%d.*.png" % (n, k % (2 if n == "fanleaf" else 3))), n))
        inner = cv2.erode(self.brook.astype(np.uint8), np.ones((7, 5), np.uint8)) > 0; self.flow = inner
        self.path = [(0, (7.5 * 16, self.way(7.5) * 16))] + [(0.2 + (x - 7.5) * 0.43, (x * 16, self.way(x) * 16)) for x in np.arange(8.5, 40, 1.0)]
        self.still()

    def frame(self, t, w=480, high=270):
        x, y, f = walker(t, self.path); x0, y0 = int(np.clip(x - w / 2 + 20, 0, self.W - w)), int(np.clip(y - high / 2, 0, self.H - high))
        things = [(y + 1, f, x, y, None, True)]; lamps = [(x, y - 6, 4.6, WARM, 0.35)]
        for k, (a, b, s, n) in enumerate(self.plants):
            X, Y = a * 16, b * 16; near = np.clip(1.3 - np.hypot(X - x, (Y - y) * 1.2) / 22, 0, 1); last = np.clip(1 - abs((X - x) + 34) / 30, 0, 1) * (abs(Y - y) < 26)
            k_ = 5.0 * near * (1 if X > x else -1) + 1.6 * last * np.sin(t * 9 + k) + 0.7 * np.sin(t * 0.9 + X * 0.03)                          # it leans aside, and then comes back and nods
            things.append((Y, leaning(s, k_), X, Y, None, False))
        fx, fy = 29.0 * 16, self.way(29.0) * 16 + 2; off = t - 7.0                               # the fawn
        if off < 0: s = creature("fawn", "Side", 0); things.append((fy, flipped(s), fx, fy, None, True))
        elif off < 2.4: k = off * 88; hop = abs(np.sin(off * 7.5)) * 9; s = creature("fawn", "Side", 1 + int(off * 8) % 2); things.append((fy + 1, s, fx + k, fy - k * 0.34 - hop, None, False))
        for k in range(5):                                                                     # butterflies
            a = t * (0.5 + 0.2 * h(k, 1)) + k * 2.2; X, Y = (12 + 6 * k) * 16 + np.cos(a) * 42, self.way(12 + 6 * k) * 16 - 12 + np.sin(a * 1.7) * 26; things.append((Y + 14, creature("butterfly", "Side", int(t * 9 + k) % 2), X, Y, None, False))
        for k in range(4):                                                                     # birds that go up as he comes
            u = t - 2.6 - 0.12 * k
            if 0 < u < 3: things.append((900, creature("bluebird", "Side", 2 + int(t * 12 + k) % 2), 17 * 16 + u * (120 + 20 * k), 10.5 * 16 - 20 * k - u * (52 + 9 * k) - 40, None, False))
        def paint(v):
            m = self.flow[v.q]; X, Y = v.xx, v.yy
            gy = 0.060 * np.sin(Y * 0.80 + 0.9 * np.sin(X * 0.050 - t * 1.6) + 0.5 * np.sin(X * 0.13 - t * 2.6)) * np.clip(np.sin(X * 0.085 - t * 2.2 + np.floor(Y / 6) * 2.1) * 2.0 - 1.0, 0, 1); gx = np.zeros_like(gy)
            v.img[:] = W.bent(v.img, gx, gy, m, 20.0); W.shine(v.img, v.glow, gx, gy, m, ramp("#0c1c2c", "#4d8fc0", "#a5dcee", "#f4ffff"), np.full((v.H, v.W, 3), 0.95, np.float32), 0.5)
        def air(v):
            for k, (a, b, wd) in enumerate(((10, 14, 15), (18, 12.4, 20), (26, 17.2, 14), (32, 22, 18), (23, 9.5, 12))): shaft(v, a * 16, b * 16, wd, 190, (92, 104, 44), 0.62 + 0.12 * np.sin(t * 0.5 + k), 0.36, k)
            motes(v, 80, 4, (x0, y0, x0 + w, y0 + high), (222, 255, 140), 5, 8, 0.75, big=0.15)
            for k in range(9):                                                                 # a leaf now and then
                u = (t * 0.13 + h(k, 1, 9)) % 1; X, Y = x0 + 30 + h(k, 2, 9) * (w - 60) + 16 * np.sin(u * 14 + k), y0 + u * (high + 30) - 15; c = ((150, 176, 60), (204, 190, 76))[k % 2]
                for dx, dy in (((0, 0), (1, 0), (2, -1)), ((0, 0), (1, 0)), ((0, 0), (0, 1), (1, 1)))[int(u * 24 + k) % 3]:
                    i, j = int(X) + dx - v.x0, int(Y) + dy - v.y0
                    if 0 <= i < v.W and 0 <= j < v.H: v.out[j, i] = np.asarray(c, np.float32)
        return self.picture(x0, y0, w, high, t, things, lamps, (0.13, 0.19, 0.17), day=0.56, paint=paint, air=air, bloom=0.22)


# ------------------------------------------------------------------------------------------------------------ the hidden beach

BONE = ramp("#5c4636", "#8a6c50", "#b8976e", "#d9bd90", "#efdcb4", "#fbf0d4", "#fffdf2")


def bones():
    """
    A whale that has lain there since the sea was higher: the long skull, the back in a bow, and ribs that stand up out of the sand and go down into it again. What stands of it, and its
    shade. Every bone is lit along its upper left and dark beneath.
    """
    W_, H_ = 232, 130; tone, z = np.full((H_, W_), -1.0), np.zeros((H_, W_)); shade = np.zeros((H_, W_), bool)
    yy, xx = np.mgrid[0:H_, 0:W_].astype(float)
    back = lambda s: (62 + 156 * s, 74 - 22 * np.sin(s * 2.5) + 20 * s * s)                       # its spine, from the neck to the tail
    def rod(P, w, base=3.4, high=None):
        P = np.array(P, float); hs = np.zeros(len(P)) if high is None else np.array(high, float)
        for (a, b, ha, hb, wa, wb) in zip(P[:-1], P[1:], hs[:-1], hs[1:], w[:-1], w[1:]):
            d = b - a; L = np.hypot(*d) + 1e-6
            for u in np.linspace(0, 1, int(L * 2) + 2):
                q = a + d * u; hh = ha + (hb - ha) * u; r = wa + (wb - wa) * u; cx, cy = q[0], q[1] - hh
                m = (xx - cx) ** 2 + (yy - cy) ** 2 < r * r; k = base - 1.25 * ((xx - cx) * 0.55 + (yy - cy) * 0.85) / max(r, 0.8); new = m & (z <= hh + q[1] * 0.02 + 50); tone[new] = k[new]; z[new] = hh + q[1] * 0.02 + 50
                sx, sy = q[0] + hh * 0.55 + 2, q[1] + hh * 0.28 + 2; shade[(xx - sx) ** 2 + (yy - sy) ** 2 < r * r] = True
    order = []
    for k in range(9):                                                                       # ribs, far side first
        s = 0.05 + k * 0.066; x, y = back(s); L = 34 * np.sin(np.clip(0.30 + k * 0.082, 0, 1) * np.pi) ** 0.7
        if k not in (6,): 
            A = [(x + 1 - 7 * q, y - L * (0.05 + 0.95 * q)) for q in np.linspace(0, 1, 9)]; order.append((A, [1.7] * 4 + [1.4] * 5, [16 * np.sin(q * np.pi * 0.86 + 0.2) for q in np.linspace(0, 1, 9)]))
    for a in order: rod(a[0], a[1], 2.7, a[2])
    n = 23
    for k in range(n):                                                                       # the back, a bone at a time
        s = k / (n - 1); x, y = back(s); r = 4.4 * (1 - 0.72 * s); rod([(x - r * 0.4, y), (x + r * 0.4, y + 0.1)], [r, r * 0.9], 3.9)
        if k < 19: rod([(x, y - r * 0.4), (x + 1.4, y - r - 2.6 * (1 - s))], [1.2, 0.8], 4.2, [2, 4])
    for k in range(9):
        s = 0.05 + k * 0.066; x, y = back(s); L = 33 * np.sin(np.clip(0.30 + k * 0.082, 0, 1) * np.pi) ** 0.7
        if k in (3, 7): L *= 0.45                                                                # two are broken off
        A = [(x + 1 - 6 * q, y + L * 0.92 * q) for q in np.linspace(0, 1, 9)]; rod(A, [2.2] * 4 + [1.8] * 5, 3.9, [18 * np.sin(q * np.pi * (0.86 if L > 18 else 0.4) + 0.2) for q in np.linspace(0, 1, 9)])
    # the skull: long and flat, a jaw to each side with a gap of sand between, and the hollow of an eye
    P = spline([(62, 74), (58, 62), (46, 57), (30, 60), (12, 69), (2, 77), (14, 78), (34, 77), (48, 84), (59, 84)], True, 8); m = np.zeros((H_, W_), np.uint8); cv2.fillPoly(m, [np.round(P).astype(np.int32)], 255); m = m > 0
    d = cv2.distanceTransform(m.astype(np.uint8), cv2.DIST_L2, 5); gx, gy = cv2.Sobel(d, cv2.CV_32F, 1, 0) / 8, cv2.Sobel(d, cv2.CV_32F, 0, 1) / 8
    t = 3.7 + 1.5 * (gx * 0.55 + gy * 0.85) * np.exp(-d / 6) + 0.25 * np.minimum(d, 6) * 0.5; tone[m] = t[m]; shade |= np.roll(np.roll(m, 5, 1), 4, 0)
    e = np.hypot((xx - 47) / 5.4, (yy - 71) / 3.9) < 1; tone[e] = 0.6; tone[e & ~shifted(e, 0, -1)] = 3.6; e = np.hypot((xx - 52) / 2.6, (yy - 63.4) / 1.8) < 1; tone[e] = 1.0
    for k in range(3): q = m & (np.abs(yy - (74.5 - 3.2 * k - 0.02 * (xx - 30) - 0.10 * np.maximum(xx - 20, 0) * k * 0.3)) < 0.6) & (xx < 40) & (xx > 10 + 4 * k); tone[q] = 2.4
    rod([(60, 88), (40, 91), (20, 87), (4, 80)], [2.3, 2.6, 2.2, 1.3], 3.6, [1, 3, 2, 0]); rod([(56, 55), (40, 49), (22, 56), (8, 66)], [1.8, 2.0, 1.8, 1.0], 3.0, [2, 4, 3, 0])
    # one long fin, laid out flat
    for a, b in (((70, 96), (80, 108)), ((81, 109), (87, 118)), ((84, 107), (92, 115)), ((88, 119), (91, 124)), ((94, 116), (98, 120)), ((76, 107), (80, 118))): rod([a, b], [1.9, 1.5], 3.7)
    on = tone >= 0; rgb = tones(BONE, np.clip(tone, 0, 6))
    crack = on & (specks(xx.astype(int), yy.astype(int), 77) > 0.975); rgb[crack] *= 0.84
    return picture_of(rgb, on, 116, 96), shade & ~on


class Beach(Place):
    def __init__(self):
        super().__init__("beach")
        self.sea = self.area(self.at_("=")); X, Y = self.xx, self.yy; self.sand = self.area(self.at_("-"))
        S = cv2.distanceTransform(self.sea.astype(np.uint8), cv2.DIST_L2, 5) - cv2.distanceTransform((~self.sea).astype(np.uint8), cv2.DIST_L2, 5); land = self.sea | self.sand
        S = cv2.GaussianBlur(S, (0, 0), 9) + 5.0 * (field(X.astype(np.float32), Y * 1.0, 30, 3) - 0.5); self.far, self.deep = np.maximum(-S, 0), np.maximum(S, 0)          # the shore, round: how far into the water, and how far up the sand
        self.long = cv2.GaussianBlur(S, (0, 0), 16)
        a = self.img[250:252, 300:420].reshape(-1, 3).mean(0); far = self.sea & (S > 46); teal = self.img[far].mean(0) if far.any() else np.array([66, 150, 146])
        flat = self.img.copy(); shore = land & (S > -26) & (S < 34)                                                    # its edge is laid anew: sand that goes under, and is seen less and less
        rows = np.roll(self.img, 80, 0); flat[shore] = rows[shore] if False else flat[shore]
        base = self.img[176:240, 192:320]; bh, bw = base.shape[:2]; under_ = base[(Y % bh).astype(int), (X % bw).astype(int)]
        k = np.clip((S + 2) / 34, 0, 1); k = (np.floor(k * 7) / 7)[..., None]; new = under_ * (1 - 0.35 * np.clip(S / 10 + 0.4, 0, 1)[..., None]) * (1 - k) + teal * k * np.array([1.0, 1.06, 1.05]); new = np.where((S > 0)[..., None], new * 0.72 + np.array([96, 196, 188]) * 0.28, under_)
        self.img[shore] = new[shore]; self.sea, self.sand = land & (S > 0), land & (S <= 0)
        x, y = 27.2 * 16, 12.6 * 16; b, sh = bones(); X0, Y0 = int(x) - 116, int(y) - 96
        self.img[Y0:Y0 + sh.shape[0], X0:X0 + sh.shape[1]][sh] *= np.array([0.66, 0.60, 0.62])
        near = cv2.dilate(b.on.astype(np.uint8), np.ones((5, 9), np.uint8)) > 0; lip = near & ~b.on & ~sh & (field(np.mgrid[0:130, 0:232][1] * 1.0, np.mgrid[0:130, 0:232][0] * 1.0, 7, 2) > 0.52); q = self.img[Y0:Y0 + 130, X0:X0 + 232]; q[lip] = np.minimum(255, q[lip] * 1.10)
        # sand has blown over parts of it
        gone = np.zeros_like(b.on); yy, xx = np.mgrid[0:130, 0:232]; gone |= (field(xx * 1.0, yy * 1.6, 15, 6) > 0.70); keep = np.hypot((xx - 40) / 46, (yy - 70) / 24) < 1; b.on &= ~(gone & ~keep)
        self.items = [i for i in self.items if not (X0 - 6 < i[3] < X0 + 236 and Y0 + 20 < i[4] < Y0 + 128)]
        self.put(b, x / 16, y / 16, shade=False, line=int(y) - 34)
        for (a, c, k) in ((9.5, 15.5, 0), (41.5, 12.5, 2), (18, 5.4, 1)): self.put(sprite("sprites/boulder-%d.*.png" % k), a, c)
        self.path = [(0, (100, 250)), (1.6, (170, 292)), (3.4, (250, 309)), (5.2, (330, 287)), (7.0, (410, 270)), (8.4, (440, 238)), (60, (440, 238))]
        self.tracks = tracks(self, self.path, 0, 8.4)
        pond = W.Pond(self.sea); self.w = np.zeros((int(EACH * FPS) + 2, *pond.m.shape), np.float16)
        for k in range(10): pond.ring(0.4 + k * 1.15, 200 + 400 * h(k, 1, 4), 350 + 60 * h(k, 2, 4), 0.8, 1.6, 2)                                  # a fish here and there
        for f in range(len(self.w)): pond.step(f / FPS, (f + 1) / FPS); self.w[f] = pond.keep()
        self.still()

    def reach(self, t, X):
        """How far up the sand the water stands at a moment, along the shore: it comes quickly and goes slowly."""
        def one(k): u = ((t + k) / 4.2) % 1; return (np.sin(min(1, u / 0.36) * np.pi / 2) if u < 0.36 else 0.5 + 0.5 * np.cos((u - 0.36) / 0.64 * np.pi)), u
        a, u = one(1.0); b, _ = one(3.4)
        return 3.0 + 25.0 * a * (0.72 + 0.28 * np.sin(X * 0.020 + 1.0)) + 5 * b, u

    def frame(self, t, w=480, high=270):
        x, y, f = walker(t, self.path); x0, y0 = int(key(t, (0, 60.0), (8.0, 232.0))), int(key(t, (0, 128.0), (8.0, 116.0)))
        things = [(y + 1, f, x, y, None, True)]
        cr = t * 13 % 60; cx, cy = 560 - abs(cr - 30) * 1.6, 258
        for k in range(3):
            u = t * 0.5 + k * 2.1; things.append((900, creature("bluebird", "Side", 2 + int(t * 10 + k) % 2), 180 + k * 60 + t * 42, 110 + 26 * np.sin(u) - 16 * k, None, False))
        def paint(v):
            X, Y = v.xx, v.yy; far, sand, sea = self.far[v.q], self.sand[v.q], self.sea[v.q]; R, u = self.reach(t, X)
            wash = np.max([self.reach(t - q, X)[0] for q in np.arange(0, 4.2, 0.35)], axis=0)
            wet = sand & (far < wash + 1.5); v.img[wet] *= np.array([0.76, 0.76, 0.84]); gl = wet & (far > R) & (far < R + 10) & (np.mod(Y + X * 0.12, 5) < 1) & (specks(X // 9, Y // 3, 5) > 0.45); v.img[gl] = v.img[gl] * 0.6 + np.array([150, 190, 200]) * 0.45
            for (T, a, b, foot, an) in self.tracks:                                             # his footprints: the water takes them
                if T > t: continue
                gone = any(self.far[int(b), int(a)] < self.reach(q, a)[0] for q in np.arange(T, t, 0.25))
                if gone: continue
                m = (((X - a) * np.cos(an) + (Y - b) * np.sin(an)) / 3.0) ** 2 + ((-(X - a) * np.sin(an) + (Y - b) * np.cos(an)) / 1.7) ** 2 < 1; v.img[m] *= 0.70; e = shifted(m, 0, 1) & ~m; v.img[e] = np.minimum(255, v.img[e] * 1.12)
            m = sand & (far < R); k = np.clip(1 - far / np.maximum(R, 1), 0, 1); tint = np.array([110, 206, 200], np.float32); a_ = (0.26 + 0.44 * np.floor(k * 4) / 4)[..., None]; v.img[m] = (v.img * (1 - a_) + tint * a_)[m]
            hgt, gx, gy = W.slope(self.w[min(int(t * FPS), len(self.w) - 1)], self.H, self.W, t, v.q, 0.040)
            both = sea | m
            L_ = self.long[v.q]; swell = 0.075 * np.sin(L_ * 0.23 + t * 1.7 + 0.8 * np.sin(X * 0.030)) * np.clip(np.sin(X * 0.034 + 1.7 * np.sin(Y * 0.03) + t * 0.3) * 1.6 - 0.35, 0, 1) * np.clip(1 - L_ / 62, 0, 1); gy = gy - swell
            v.img[:] = W.bent(v.img, gx, gy, both, 22.0); W.shine(v.img, v.glow, gx, gy, both, ramp("#0a2226", "#7fd2cc", "#c6f4ea", "#ffffff"), np.full((v.H, v.W, 3), 1.0, np.float32), 0.7)
            lace = field(X * 1.0 + 40, Y * 1.0 + t * 1.5, 6.0, 9)
            edge = sand & (np.abs(far - R) < 1.5 + 1.3 * lace); v.img[edge] = np.array([252, 255, 250]); v.glow[edge] = 0.15
            foam = m & (far > R - 7) & (lace > 0.60 + 0.03 * (R - far)); v.img[foam] = np.array([232, 250, 246])
            for k_ in (0.0, 0.5):                                                               # the next ones, coming in
                z = 1 - ((t / 4.2 + k_) % 1); back = both & (np.abs(self.deep[v.q] - (4 + 46 * z)) < 0.7 + 0.9 * (1 - z)) & (lace > 0.44 + 0.16 * z); v.img[back] = v.img[back] * (0.75 * z) + np.array([214, 246, 240]) * (1 - 0.75 * z)
        def air(v):
            for k, (a, b, wd) in enumerate(((250, 190, 34), (430, 190, 46), (610, 170, 26))): shaft(v, a, b, wd, 210, (74, 62, 34), 0.75, 0.34, k)
            motes(v, 34, 6, (x0, y0, x0 + w, y0 + high), (255, 240, 200), 3, 8, 0.5)
            i, j = int(cx) - v.x0, int(cy) - v.y0; s = 1 if int(t * 10) % 2 else 0                           # a crab, sideways
            for dx, dy, c in ((-2, 0, 1), (-1, 0, 1), (0, 0, 1), (1, 0, 1), (-1, -1, 2), (0, -1, 2), (-4, -1, 2), (3, -1, 2), (-3, 0, 0), (2, 0, 0), (-3, 1 - s, 0), (-1, 1, 0), (1, 1 - s, 0), (2, 1, 0), (-1, -2, 0), (0, -2, 0)):
                if 0 <= i + dx < v.W and 0 <= j + dy < v.H: v.out[j + dy, i + dx] = [(130, 40, 34), (206, 74, 46), (244, 130, 84)][c]
        return self.picture(x0, y0, w, high, t, things, [], (0.20, 0.20, 0.22), day=0.80, paint=paint, air=air, bloom=0.16)


# ------------------------------------------------------------------------------------------------------------ the snow hollow

SNOW = ramp("#6d86b4", "#8fa8ce", "#b0c6e2", "#ccddef", "#e2edf8", "#f6fbff")
ICE = ramp("#1c4a6c", "#2c6a8c", "#4690ac", "#6cb4c6", "#a0d6de", "#d6f2f4", "#ffffff")


class Snow(Place):
    def __init__(self):
        super().__init__("snow")
        X, Y = self.xx.astype(np.float32), self.yy.astype(np.float32); floor = self.area(self.at_(","))
        self.rock = ~floor; faces = np.zeros_like(floor); tops = np.zeros_like(floor)
        for y in range(1, self.th - 1):
            for x in range(1, self.tw - 1):
                if self.map[y][x] == "#":
                    if self.map[y + 1][x] == ",": faces[y * 16:y * 16 + 16, x * 16:x * 16 + 16] = True
        lum = self.img.mean(2); black = lum < 16; tops = self.rock & ~faces & ~black
        # the ground: drifts in broad flat steps, and hardly anything on them
        n = field(X, Y * 1.7, 58, 3) * 0.75 + field(X, Y * 1.7, 22, 4) * 0.25; t = 3.7 + np.clip((n - 0.5) * 4.6, -1.2, 0.8)
        self.img[floor] = tones(SNOW, t)[floor]; e = floor & (shifted(np.round(t), 0, 1) < np.round(t)) & (field(X, Y, 13, 6) > 0.55); self.img[e] = np.asarray(SNOW[5])
        g = specks(self.xx, self.yy, 12); self.spark = floor & (g > 0.9965)
        s = floor & shifted(faces, 0, 1); self.img[s] = np.asarray(SNOW[4]); near = floor & (cv2.dilate(faces.astype(np.uint8), np.ones((11, 1), np.uint8)) > 0) & (Y % 16 < 5 + 3 * np.sin(X * 0.3)); self.img[near] = np.asarray(SNOW[4])       # it is heaped against the rock
        self.img[faces] = self.img[faces] * np.array([0.86, 0.98, 1.22]) + np.array([2, 10, 26])
        sill = faces & (Y % 16 < 3.2 + 1.6 * np.sin(X * 0.21) + 1.4 * np.sin(X * 0.53 + 1)); self.img[sill] = np.asarray(SNOW[4]); q = shifted(sill, 0, 1) & faces & ~sill; self.img[q] = np.asarray(SNOW[0]) * 0.8
        k = np.clip((lum - 16) / 60, 0, 1)[..., None]; self.img[tops] = (self.img * (1 - k) + tones(SNOW, 3.2 + (n - 0.5) * 3) * k * 0.98)[tops]
        # the pond, frozen: clear dark ice, white cracks that run and fork, bubbles in it, a rim of snow blown over its edge
        r = np.hypot((X - 420) / 92, (Y - 268) / 48) + 0.24 * (field(X, Y, 34, 9) - 0.5) + 0.06 * (field(X, Y, 9, 10) - 0.5); ice = r < 1; self.ice = ice; d = cv2.distanceTransform(ice.astype(np.uint8), cv2.DIST_L2, 5)
        self.img[ice] = tones(ICE, np.clip(3.3 - d / 15 + (field(X * 0.8 + Y * 0.6, Y - X * 0.3, 20, 11) - 0.5) * 1.6, 0.6, 4))[ice]
        lane = ice & (np.mod(X * 0.55 + Y + 5 * np.sin(X / 40), 38) < 5) & (d > 5); self.img[lane] = self.img[lane] * 0.75 + np.asarray(ICE[5]) * 0.25                          # a sheen across it
        crack = np.zeros((self.H, self.W), np.uint8)
        def run(x, y, a, L, k):
            P = [(x, y)]
            for q in range(L):
                a += (h(k, q, 3) - 0.5) * 0.9; x += np.cos(a) * 7; y += np.sin(a) * 4.4; P.append((x, y))
                if h(k, q, 4) > 0.80 and L > 4: run(x, y, a + (0.9 if h(k, q, 5) > 0.5 else -0.9), L // 2, k * 7 + q)
            cv2.polylines(crack, [np.round(P).astype(np.int32)], False, 255, 1)
        run(356, 262, 0.15, 9, 1); run(478, 252, 2.7, 5, 2); run(404, 304, -0.35, 5, 3)
        c = (crack > 0) & ice; self.img[c] = np.asarray(ICE[5]); c2 = shifted(c, 0, 1) & ice & ~c; self.img[c2] = self.img[c2] * 0.72
        for k in range(26):
            x, y = 350 + 140 * h(k, 1, 8), 234 + 70 * h(k, 2, 8); R = 0.8 + 1.8 * h(k, 3, 8); q = np.hypot(X - x, (Y - y) * 1.3); m = ice & (np.abs(q - R) < 0.7) & (d > 8); self.img[m] = np.asarray(ICE[4])
        e = ice & (d < 2.0); self.img[e] = np.asarray(ICE[4]); e = ice & ~shifted(ice, 0, 1); self.img[e] = np.asarray(SNOW[1]); e = shifted(ice, 0, -1) & ~ice; self.img[e] = np.asarray(SNOW[5])
        self.items = [i for i in self.items if np.hypot((i[3] - 420) / 110, (i[4] - 268) / 64) > 1]
        P = pine(); spots = [(6.5, 8.5), (9.2, 6.6), (12.4, 5.4), (15.8, 6.2), (33, 5.6), (36.4, 7.0), (39.4, 9.4), (41, 13), (5.2, 13), (7.4, 21.5), (10.4, 25), (38.6, 21.8), (35, 25.6), (29.6, 4.6), (19.4, 4.4), (40.4, 17.6), (14.0, 9.4), (15.2, 27.0)]
        for k, (x, y) in enumerate(spots):
            if self.map[int(y)][int(x)] != ",": continue
            q = np.hypot((X - x * 16 - 8) / 27, (Y - y * 16 - 2) / 10) < 1; self.img[q & ~ice] *= np.array([0.68, 0.76, 0.88]); q = np.hypot((X - x * 16) / 10, (Y - y * 16) / 4.4) < 1; self.img[q] = np.asarray(SNOW[4]); self.put(P[k % 3], x, y, shade=False)
        for (x, y, k) in ((13.2, 21.4, 0), (33.6, 11.0, 3), (18.4, 24.4, 2), (24.6, 6.2, 1)):
            b = sprite("sprites/boulder-%d.*.png" % k); s = picture_of(b.rgb.copy(), b.on, b.ox, b.oy); yy, xx = np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]]; top = np.where(s.on.any(0), np.argmax(s.on, 0), 99); cap = s.on & (yy < top + 4 + 1.6 * np.sin(xx * 0.8)); green = s.on & (s.rgb[..., 1] > s.rgb[..., 0] * 1.12); s.rgb[green] = np.asarray(SNOW[3]); s.rgb[cap] = np.asarray(SNOW[5]); e = shifted(cap, 0, 1) & s.on & ~cap; s.rgb[e] *= 0.7
            self.put(s, x, y)
        self.path = [(0, (158, 330)), (3.0, (236, 250)), (4.4, (312, 244)), (4.9, (338, 246))]
        glide = [(4.9 + 2.6 * u, (338 + 152 * (1 - (1 - u) ** 2), 246 + 34 * np.sin(u * 1.4))) for u in np.linspace(0.05, 1, 14)]                       # onto the ice, and there he goes
        self.path += glide + [(8.2, glide[-1][1]), (9.6, (548, 250)), (60, (548, 250))]; self.slide = (4.9, 7.6)
        self.feet = [q for q in tracks(self, self.path, 0, 9.6) if not self.ice[int(q[2]), int(q[1])]]
        self.hare = [(1.6, (520, 176)), (7.0, (262, 186)), (60, (262, 186))]
        self.pads = tracks(self, self.hare, 1.6, 9.0, 15.0)
        for (x, y, r, a) in ((190, 170, 13, 0.30), (420, 230, 14, 0.26), (580, 200, 13, 0.28), (330, 380, 13, 0.28), (150, 330, 12, 0.26), (560, 380, 12, 0.24)): self.light(x, y, r, (0.86, 0.93, 1.02), a, see=False)
        self.still()

    def frame(self, t, w=480, high=270):
        x, y, f = walker(t, self.path); a, b = self.slide
        if a < t < b: f = figure(LOOKS[1], "side", 1 if t < b - 0.7 else None, None)
        x0, y0 = int(key(t, (0, 40.0), (6.5, 176.0))), int(key(t, (0, 150.0), (5.0, 122.0)))
        things = [(y + 1, f, x, y, None, True)]; lamps = [(x, y - 6, 6.6, (1.25, 0.86, 0.52), 0.40)]
        if t > 0:
            hx, hy = along(t, *self.hare); g = (hypot := np.hypot(hx - 520, hy - 176)) % 15 / 15; up = 7 * np.sin(g * np.pi); s = creature("white-rabbit", "Side", 1 if 0.15 < g < 0.9 else 0); things.append((hy, flipped(s), hx, hy - up, None, False)); lamps.append((hx, hy, 2.0, (0.5, 0.6, 0.8), 0.3))
        def paint(v):
            X, Y = v.xx, v.yy
            for (T, px, py, foot, an) in self.feet:                                             # what he has trodden stays: a pit, its far wall in the shade and its near lip lit
                if T > t: continue
                m = (((X - px) * np.cos(an) + (Y - py) * np.sin(an)) / 3.3) ** 2 + ((-(X - px) * np.sin(an) + (Y - py) * np.cos(an)) / 2.0) ** 2 < 1; v.img[m] = np.asarray(SNOW[1]); v.img[m & ~shifted(m, 0, 1)] = np.asarray(SNOW[0]); v.img[shifted(m, 0, 1) & ~m] = np.asarray(SNOW[5])
            for (T, px, py, foot, an) in self.pads:
                if T > t: continue
                for dx, dy in ((0, 0), (4, 1), (9, -1), (9, 2)): i, j = int(px) + dx - v.x0, int(py) + dy - v.y0; v.img[max(0, j):max(0, j + 1), max(0, i):max(0, i + 2)] = np.asarray(SNOW[1])
            if t > a:                                                                          # the line he leaves on the ice
                P = [along(q, *self.path) for q in np.arange(a, min(t, b), 0.05)]
                for d in (-2, 2):
                    M = np.zeros((v.H, v.W), np.uint8)
                    if len(P) > 1: cv2.polylines(M, [np.round(np.array(P) + [0, d] - [v.x0, v.y0]).astype(np.int32)], False, 255, 1); q = (M > 0) & self.ice[v.q]; v.img[q] = np.asarray(ICE[5])
            s = self.spark[v.q] & (np.sin(t * 2.0 + specks(X, Y, 14) * 40) > 0.55); v.img[s] = 255; v.glow[s] = 0.8
            # light from far up, through a crack over the hollow: slow bands of green and violet that go over the snow
            u = X * 0.85 + Y * 0.55; k1 = np.clip(np.sin(u * 0.021 + 1.3 * np.sin(Y * 0.012 + t * 0.22) - t * 0.35), 0, 1) ** 2; k2 = np.clip(np.sin(u * 0.017 + 2.1 + 1.1 * np.sin(X * 0.010 - t * 0.17) + t * 0.28), 0, 1) ** 2
            v.aur = np.floor(k1 * 5 + 0.3) / 5, np.floor(k2 * 5 + 0.3) / 5
        def air(v):
            g = v.img / 255.0; k1, k2 = v.aur; v.out += g * (k1[..., None] * np.array([6, 66, 48]) + k2[..., None] * np.array([48, 18, 62])) * 0.62 * np.clip((236 - v.out) / 110, 0, 1)
            if a < t < b:
                for n in range(16): u = (t * 2.2 + h(n, 1, 3)) % 1; add(v, x - 6 - 20 * u - 6 * h(n, 2, 3), y - 1 - 9 * u * h(n, 3, 3) + 6 * u * u, (226, 244, 255), (1 - u) * float(np.clip((b - t) / 0.8, 0, 1)))
            u = (t * 0.45) % 1                                                                  # his breath
            if u < 0.6:
                for n in range(7): add(v, x + 6 + 9 * u + 3 * np.sin(n * 2), y - 17 - 7 * u + 2 * np.cos(n * 3), (150, 170, 200), 0.6 * (1 - u / 0.6))
            for lay, (n, sp, big, br) in enumerate(((110, 17, 1, 0.55), (70, 27, 1, 0.85), (26, 40, 2, 1.0))):                            # snow, near and far
                for k in range(n):
                    X = (h(k, 1, 60 + lay) * (w + 40) + t * (5 + 4 * lay) + 9 * np.sin(t * (0.5 + 0.5 * h(k, 3, 60 + lay)) + k) - v.x0 * (0.06 * lay)) % (w + 40) - 20; Y = (h(k, 2, 60 + lay) * (high + 20) + t * sp * (0.8 + 0.4 * h(k, 4, 60 + lay))) % (high + 20) - 10
                    i, j = int(X), int(Y); c = np.array([236, 244, 255], np.float32)
                    if 0 <= i < v.W - 1 and 0 <= j < v.H - 1: q = v.out[j:j + big, i:i + big]; q[:] = q * (1 - br) + c * br
        im = self.picture(x0, y0, w, high, t, things, lamps, (0.25, 0.30, 0.41), paint=paint, air=air, bloom=0.06)
        return im


# ------------------------------------------------------------------------------------------------------------ the warm spring

RINGS = [(0.00, "#0d3a72"), (0.16, "#14599a"), (0.34, "#1f86b4"), (0.52, "#35b0b2"), (0.66, "#6fcc9e"), (0.76, "#bcd672"), (0.84, "#ecc850"), (0.91, "#e8953a"), (0.97, "#c0602e"), (1.03, "#8c4430"), (1.09, "#6c4a3c")]


class Spring(Place):
    def __init__(self):
        super().__init__("spring")
        X, Y = self.xx.astype(np.float32), self.yy.astype(np.float32); cx, cy = 352.0, 228.0; self.mid = (cx, cy)
        a = np.arctan2((Y - cy) * 1.5, X - cx); r = np.hypot((X - cx) / 124, (Y - cy) / 78) * (1 + 0.05 * np.sin(a * 3 + 1) + 0.04 * np.sin(a * 5 + 2) + 0.022 * np.sin(a * 11)); r += 0.05 * (field(X, Y, 20, 4) - 0.5); self.r = r
        arms = np.zeros_like(r)                                                               # colour runs out of it over the ground in long fingers
        for k in range(16): b = k / 16 * 2 * np.pi + 0.2 * h(k, 1); arms = np.maximum(arms, np.exp(-((((a - b + np.pi) % (2 * np.pi)) - np.pi) / (0.05 + 0.07 * h(k, 4))) ** 2) * (0.02 + 0.15 * h(k, 2) ** 1.5))
        u = np.where(r > 0.86, np.maximum(r - arms * np.clip((r - 0.86) / 0.2, 0, 1), 0.86), r) + 0.030 * (field(X, Y, 7, 12) - 0.5) * (r > 0.7); floor = self.area(self.at_('j"'))
        cols = np.array([hexc(c) for _, c in RINGS], np.float32); at = np.array([q for q, _ in RINGS]); i = np.clip(np.searchsorted(at, u, "right") - 1, 0, len(RINGS) - 1); m = floor & (u < 1.14); self.img[m] = cols[i][m]
        lum = specks(self.xx // 2, self.yy // 2, 5); crust = floor & (u > 0.80) & (u < 1.14) & (lum > 0.86); self.img[crust] *= 0.88; e = m & (shifted(i, 0, 1) != i) & (u > 0.6); self.img[e] = np.minimum(255, self.img[e] * 1.12)
        self.pool = floor & (r < 0.80); e = self.pool & ~shifted(self.pool, 0, 1); self.img[e] = np.array([236, 250, 226]); e = shifted(self.pool, 0, -1) & ~self.pool; self.img[e] = np.array([250, 226, 150])
        self.items = [q for q in self.items if np.hypot((q[3] - cx) / 150, (q[4] - cy) / 100) > 1]
        for (x, y, k) in ((14.2, 9.0, 0), (30.8, 10.2, 1), (13.0, 19.0, 2), (31.2, 19.4, 3), (21.0, 7.6, 3)): self.put(sprite("sprites/boulder-%d.*.png" % k), x, y)
        for k, (x, y) in enumerate(((12.4, 10.6), (32.4, 12.6), (12.0, 17.0), (32.6, 17.6), (17.6, 7.4), (27.0, 7.8), (15.6, 21.6), (29.0, 21.8))): self.put(sprite("sprites/%s-%d.*.png" % (("fern", "fanleaf")[k % 2], k % 2)), x, y); 
        for k, (x, y) in enumerate(((11.4, 12.2), (33.6, 15.0), (19.2, 6.8), (25.4, 22.6))): self.put(sprite("sprites/glowcap-%d.*.png" % k), x, y, glow=sprite("sprites/glowcap-%d-glow.*.png" % k)); self.light(x * 16, y * 16 - 4, 4.6, (0.30, 0.86, 0.80), 0.42)
        self.light(cx, cy, 13, (0.62, 0.98, 1.02), 0.78, see=False); self.light(cx, cy - 60, 9, (1.0, 0.86, 0.60), 0.32, see=False)
        self.path = [(0, (352, 392)), (2.2, (352, 322)), (3.6, (338, 286)), (4.8, (326, 262)), (60, (326, 262))]
        pond = W.Pond(self.pool); self.w = np.zeros((int(EACH * FPS) + 2, *pond.m.shape), np.float16); self.bub = [(0.3 + k * 0.42 + 0.3 * h(k, 3, 7), cx + 88 * (h(k, 1, 7) - 0.5) * 2 * 0.8, cy + 50 * (h(k, 2, 7) - 0.5) * 2 * 0.75) for k in range(26)]
        for (T, x, y) in self.bub: pond.ring(T, x, y, 0.75, 1.3, 2)
        for (T, x, y, foot, an) in tracks(self, self.path, 0, 4.8, 12):
            if self.pool[int(y), int(x)]: pond.ring(T, x, y, 1.1, 1.5, 2, 0.15)
        for k in range(6): pond.ring(5.2 + k * 1.1, 326, 262, 0.45, 2.0, 1, 0.3)
        for f in range(len(self.w)): pond.step(f / FPS, (f + 1) / FPS); self.w[f] = pond.keep()
        self.still()

    def frame(self, t, w=480, high=270):
        x, y, f = walker(t, self.path); x0, y0 = int(352 - w / 2), int(key(t, (0, 156.0), (4.5, 98.0)))
        inn = self.pool[int(y), int(x)]; sit = float(ease((t - 4.9) / 0.6)); cut = int(3 * inn + 5 * sit)
        if t > 5.0: f = figure(LOOKS[1], "front", None, None)
        if cut: s = Sheet(f.on.shape[1], f.on.shape[0], f.ox, f.oy); s.rgb[:], s.on[:] = f.rgb, f.on; s.on[f.oy - cut:] = False; s.oy = f.oy - cut; f = s
        things = [(y + 1, f, x, y, None, not inn)]
        def paint(v):
            m = self.pool[v.q]; hgt, gx, gy = W.slope(self.w[min(int(t * FPS), len(self.w) - 1)], self.H, self.W, t, v.q, 0.045)
            for (T, a, b) in self.bub:                                                        # bubbles come up out of the blue, swaying
                u = t - T + 1.1
                if 0 < u < 1.1: X, Y = a + 2 * np.sin(u * 9), b + 16 * (1.1 - u); q = np.hypot(v.xx - X, v.yy - Y) < 1.0 + 1.2 * u; v.img[q & m] = np.array([150, 226, 232]); q = np.hypot(v.xx - X + 0.7, v.yy - Y + 0.7) < 0.8; v.img[q & m] = 255
            v.img[:] = W.bent(v.img, gx, gy, m, 24.0); v.glow[m] = 0.35; W.shine(v.img, v.glow, gx, gy, m, ramp("#0a2028", "#74d0d6", "#c4f6ee", "#ffffff"), np.full((v.H, v.W, 3), 1.0, np.float32), 0.8)
        def air(v):
            X, Y = v.xx.astype(np.float32), v.yy.astype(np.float32); cx, cy = self.mid                             # steam: large soft shapes in three flat steps, that lean and come apart as they rise
            n = field(X + 9 * np.sin(Y * 0.03 + t * 0.5), Y * 1.25 + t * 17, 30, 21) * 0.62 + field(X, Y * 1.2 + t * 25, 13, 22) * 0.38
            up = np.clip(1 - np.hypot((X - cx) / 150, (Y - cy + 34) / 104), 0, 1) ** 0.7; k = np.clip((n - 0.47) * 3.6, 0, 1) * up; k = np.floor(k * 4 + 0.2) / 4; v.out = v.out * (1 - 0.46 * k[..., None]) + np.array([206, 230, 232]) * 0.46 * k[..., None]
            motes(v, 30, 3, (cx - 150, cy - 90, cx + 150, cy + 70), (190, 255, 240), 8, 6, 0.55)
            if sit > 0.9:
                for n_ in range(4):                                                           # hearts come back
                    u = (t * 0.42 + n_ / 4) % 1; X_, Y_ = int(x + 6 * np.sin(n_ * 2.1 + t)) - v.x0, int(y - 22 - 24 * u) - v.y0
                    if u < 0.85:
                        for j, row in enumerate((".1.1.", "12111", "11111", ".111.", "..1..")):
                            for i, c in enumerate(row):
                                if c != "." and 0 <= X_ + i - 2 < v.W and 0 <= Y_ + j < v.H: v.out[Y_ + j, X_ + i - 2] = (232, 70, 84) if c == "1" else (255, 210, 210)
        return self.picture(x0, y0, w, high, t, things, [(x, y - 6, 4.6, WARM, 0.35)], (0.20, 0.23, 0.27), paint=paint, air=air, bloom=0.18)


PLACES = [(Jungle, "The jungle path", "Leaves lean aside as you pass."), (Beach, "The hidden beach", "The water takes your footprints. Something old lies in the sand."), (Snow, "The snow hollow", "Your way stays behind you. On the ice you slide."), (Spring, "The warm spring", "Sit down a while. Hearts come back.")]
LONG = EACH * len(PLACES)
SAID = [(k * EACH + 0.5, k * EACH + 5.5, a, b) for k, (_, a, b) in enumerate(PLACES)]


class All:
    def __init__(self): self.of = [c() for c, _, _ in PLACES]


def film_frame(p, t):
    k = min(len(PLACES) - 1, int(t // EACH)); u = t - k * EACH
    return p.of[k].frame(u) * min(1.0, u / 0.5, max(0.0, (EACH - u) / 0.5))


if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    p = All()
    for q, name, t in zip(p.of, ("jungle", "beach", "snow", "spring"), (5.4, 8.6, 6.6, 8.0)): save(q.frame(t), os.path.join(out, "calm-%s.png" % name), 4)
    if len(sys.argv) > 2: film(lambda t: film_frame(p, t), LONG, os.path.join(out, "calm.mp4"), said=SAID)
