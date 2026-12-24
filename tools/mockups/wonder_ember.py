# The Ember Garden (milestone 20): a lake of fire in the cinderways, and on an island in it glass flowers round a chest. The way over is slabs of black glass that float: each sinks, slowly,
# under whoever stands on it, and comes up again when they are off. So nobody can wait. The flowers open to whoever comes near, and drink the light.
#
#   python3 -I tools/mockups/wonder_ember.py out-folder [film]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
from brush import Canvas  # noqa: E402
import masonry as M  # noqa: E402

LONG = 21.0
LAVA = ramp("#1c0a14", "#3a1018", "#6a1a1a", "#a02c1a", "#d2521c", "#f58a2a", "#ffc458", "#fff0b0")
CRUST = ramp("#120a14", "#1e1420", "#30212c", "#48333a", "#67494a", "#8f6a60", "#c39a80")
GLASS = ramp("#201a2c", "#3b324c", "#5c5169", "#83788e", "#aaa1b2", "#d6d0d8", "#f8f4f4")
PETAL = [ramp("#4a1030", "#8a1c3c", "#d23f48", "#ff7a58", "#ffb684", "#ffe6c0", "#ffffff"), ramp("#321052", "#5c2390", "#9548d0", "#c884f4", "#eabcff", "#fbe8ff", "#ffffff"), ramp("#0e3050", "#175a88", "#2e94c4", "#64cdea", "#b0f0fa", "#e8fdff", "#ffffff")]
SLABS = [(11.4, 15.6), (13.5, 16.5), (15.6, 15.4), (17.7, 14.4), (19.8, 15.2), (21.9, 14.2), (23.9, 13.0), (25.6, 11.8)]            # in tiles: the middle of each, two by one and a half
ISLE = (30.4, 11.6)
at = lambda k: (SLABS[k][0] * 16, SLABS[k][1] * 16)
WALK = [(0, (92, 400)), (2.6, (112, 292)), (3.4, (124, 268))]
for k in range(len(SLABS)):
    a = 4.0 + k * 0.62; WALK += [(a, at(k)), (a + (0.12 if k != 4 else 1.05), at(k))]
    if k == 4: SLABS_LATE = 0.93
PATH = []
late = 0.0
for w, p_ in WALK:
    PATH.append((w + late, p_))
    if len(PATH) == 3 + 2 * 5: late = 0.93
PATH += [(PATH[-1][0] + 0.6, (430, 190)), (PATH[-1][0] + 2.0, (470, 204)), (40, (470, 204))]
ON = [(PATH[3 + 2 * k][0] - 0.1, PATH[4 + 2 * k][0] + 0.12) for k in range(len(SLABS))]                       # when he is on each
CHEST = (31.4 * 16, 10.6 * 16)
FLOWERS = [(27.7, 10.9, 0, 1), (28.7, 10.2, 1, 2), (30.2, 9.95, 2, 3), (32.7, 10.4, 3, 4), (33.4, 11.6, 4, 5), (32.4, 13.4, 5, 6), (30.6, 13.7, 1, 7), (28.7, 13.3, 2, 8), (27.7, 12.3, 5, 9), (29.5, 11.5, 0, 10), (33.3, 12.8, 2, 11)]


def slab(sink=0.0, seed=0, hot=0.0):
    """
    One of the keepers' slabs, two tiles by one and a half, afloat: their stone gone dark with smoke, a pale edge, a sign cut in it; its front is a hand high, less of it as it sinks. The
    sign burns while somebody stands on it.
    """
    c = Canvas(44, 40, 22, 28)
    high = int(round(5 * (1 - sink)))
    w, d = 14, 20
    X, Y = c.x, c.y
    corner = (np.abs(X + 0.5) > w - 1.5) & ((Y < -d - high + 1.5) | (Y > -high - 2.5))
    top = (np.abs(X + 0.5) < w) & (Y >= -d - high) & (Y < -high) & ~((np.abs(X + 0.5) > w - 1) & ((Y < -d - high + 1) | (Y >= -high - 1)))
    face = (np.abs(X + 0.5) < w - 0.5) & (Y >= -high) & (Y < 0)
    c.lay(face, 1.0, GLASS, 0); c.tone[face & (X.astype(int) % 9 == 4)] = 0.2
    red = face & (Y >= -1); c.ramp[red] = c.of(LAVA); c.tone[red] = 4.4; c.shine[red] = True
    red = face & (Y >= -3) & (Y < -1); c.ramp[red] = c.of(LAVA); c.tone[red] = 2.4
    n = specks(X + 40 + seed * 31, Y + 40, seed)
    c.lay(top, 2.9 - (n > 0.965) * 0.9, GLASS, 0)
    c.tone[top & ~shifted(top, 0, 1)] = 4.6; c.tone[top & ~shifted(top, 1, 0)] = 4.0; c.tone[top & ~shifted(top, -1, 0)] = 2.0; c.tone[top & ~shifted(top, 0, -1)] = 1.8
    if seed % 3 == 1:                                                           # one in three is cracked, one in three has lost a corner
        c.line([(-13, -high - 7), (-6, -high - 9), (-3, -high - 5), (5, -high - 6)], tone=1.2, only=top)
    if seed % 3 == 2:
        lost = top & (X - (Y + high) * 0.9 > w + 1.0); c.tone[lost] = 1.6
    from glade import sign
    for v in range(-6, 7):
        for u in range(-6, 7):
            if sign(seed, u, v):
                if hot > 0.02: c.dot(u - 1, -high - d / 2 + v, 3.4 + 2.4 * min(1, hot * 2), LAVA, True)
                else: c.dot(u - 1, -high - d / 2 + v, 1.2)
            elif hot <= 0.02 and sign(seed, u - 1, v - 1): c.dot(u - 1, -high - d / 2 + v, 3.8)
    return c.done()


KINDS = ("lotus", "nightshade", "sunburst", "veilorchid", "dewbud", "bloodthorn")
EMBER = ramp("#33141c", "#6e2420", "#b04420", "#e87a24", "#ffb648", "#ffe08a", "#fff6cc")


def flower(kind=0, open_=1.0, seed=0, t=0.0):
    """One of the owner's own flowers, grown out of ash: shut and dark, all of it in embers' colours, until somebody comes near; then its head is alight."""
    s = sprite("sprites/%s-%d.*.png" % (KINDS[kind % len(KINDS)], seed % 3))
    out, g = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy), Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy)
    rgb = s.rgb.astype(np.float32)
    lum = rgb @ np.array([0.3, 0.55, 0.15])
    leaf = s.on & (rgb[..., 1] > rgb[..., 0] * 1.12) & (rgb[..., 1] >= rgb[..., 2] * 0.98)
    head = s.on & ~leaf
    lo, hi = lum[head].min(), lum[head].max()
    tt = 0.9 + 5.1 * (lum - lo) / (hi - lo + 1)
    out.on[:] = s.on
    out.rgb[leaf] = tones(CRUST, 1.4 + 3.2 * np.clip(lum / 150, 0, 1))[leaf]                       # its leaves are ash
    k = float(np.clip(open_, 0, 1))
    c = tones(EMBER, np.clip(tt * (0.36 + 0.64 * k), 0, 6))
    out.rgb[head] = c[head]
    g.rgb[head], g.on[:] = c[head], head & (k > 0.15)
    return out, g


PLATE = ramp("#1b1118", "#281920", "#352127", "#452c2f", "#5d3d3a", "#7c5548")


def fire(X, Y, t, d):
    """
    The lake, painted as the game paints its pond: a flat body with a lighter one beside the bank, and short glints a pixel high that lie across. On it drifts its own skin in plates, flat and
    dark, each a few tones with a lit upper edge, close together where the lake is cold and none where it is hot. Everything moves by whole pixels, slowly, to the east.
    """
    off = int(t * 3)
    U = X - off
    hot = field(X * 0.75, Y * 1.25, 44, 8) * 0.8 + 0.2 * field(X, Y * 1.3, 17, 9)                    # where it runs open: a place, that does not drift
    # plates: each the ground nearest to its own middle, parted by seams that widen toward the open runs
    cw, ch = 27, 18
    J = np.floor(Y / ch).astype(int); I = np.floor(U / cw).astype(int)
    d1, d2, who = np.full(X.shape, 99.0, np.float32), np.full(X.shape, 99.0, np.float32), np.zeros(X.shape, np.int32)
    who2 = who.copy()
    for dj in (-1, 0, 1):
        for di in (-1, 0, 1):
            i, j = I + di, J + dj
            cx = (i + 0.5 + (specks(i + 500, j + 500, 11) - 0.5) * 0.86) * cw; cy = (j + 0.5 + (specks(i + 500, j + 500, 12) - 0.5) * 0.80) * ch
            r = np.hypot((U - cx) * 0.80, (Y - cy) * 1.18)
            first = r < d1
            me = i * 131 + j * 977; who2 = np.where(first, who, np.where(r < d2, me, who2))
            d2 = np.where(first, d1, np.minimum(d2, r)); d1 = np.where(first, r, d1); who = np.where(first, i * 131 + j * 977, who)
    gap = 1.9 + 30 * np.clip(hot - 0.52, 0, 1) + 5 * np.clip(1 - (d - 2) / 6, 0, 1)
    one = specks(np.minimum(who, who2) + 4000, np.maximum(who, who2) + 4000, 19) < 0.36                # a third of them have frozen to the next, so that sheets of every size drift
    join = one & (d2 - d1 <= gap) & (hot < 0.50) & (d > 7)
    gap = gap * (0.7 + 0.9 * field(X * 0.6, Y, 30, 17))
    skin = ((d2 - d1 > gap) | join) & (d1 < 17) & (hot < 0.66)
    skin = cv2.morphologyEx(skin.astype(np.uint8), cv2.MORPH_OPEN, np.ones((3, 5), np.uint8)) > 0
    open_ = cv2.distanceTransform((~skin).astype(np.uint8), cv2.DIST_L2, 5)
    T = np.where(open_ > 5.5, 4.0, 3.0)                                                         # the seams are red, the middle of an open run is orange
    T = np.where(cv2.morphologyEx((T > 3.5).astype(np.uint8), cv2.MORPH_OPEN, np.ones((3, 7), np.uint8)) > 0, 4.0, 3.0)
    T = np.where((T > 3.5) & (open_ > 15), 4.6, T)
    glow = np.where(T >= 4, 0.90, 0.80)
    row = np.floor(Y / 5).astype(int); s = X + row * 13 - int(t * 6) * (1 + row % 2)
    cell = np.floor(s / 19).astype(int); u = s % 19; n = specks(cell + 300, row + 50, 81)
    m = (Y.astype(int) % 5 == (specks(row, row * 0 + 3, 9) * 4.9).astype(int)) & (n > 0.50) & (u < 4 + (n - 0.50) * 12) & (np.sin(t * 1.1 + n * 80) > -0.3) & (open_ > 2.5)
    n = specks(who, who * 0 + 7, 3)
    P = np.where(n > 0.72, 3.0, np.where(n > 0.30, 2.0, 1.0)) + 0.0
    P = np.where(join & (d2 - d1 < 0.9), P - 1, P)                                                 # the old seam is a dark line
    P = np.where((specks(U + 900, Y + 900, 6) > 0.985), P - 1, P)
    return skin, T, glow, m & ~skin, P


class Garden(Place):
    def __init__(self):
        super().__init__("ember")
        lake = self.area(self.at_("x")) & self.own
        self.lake = cv2.morphologyEx(lake.astype(np.uint8), cv2.MORPH_OPEN, np.ones((3, 3), np.uint8)) > 0
        self.stone[:] = True
        # its far banks are a face of the cave's own rock, a hand high, with the fire's light on their foot, as the pond's are
        far = np.zeros_like(self.lake)
        for k in range(1, 8): far |= shifted(~self.lake, 0, k)
        self.bank = far & self.lake
        up = np.zeros(self.lake.shape, np.int32)
        for k in range(7, 0, -1): up[shifted(~self.lake, 0, k) & self.lake] = k                        # how far under the lip
        x_ = self.xx + (self.yy // 60) * 5
        joint = ((x_ + (up > 3) * 4) % 9 == 0) | (up == 4)
        T = np.where(up == 1, 0, np.where(joint, 0, np.where(up < 4, 2, 3)))
        self.img[self.bank] = tones(CRUST, T)[self.bank]
        hot = self.bank & (up >= 6); self.img[hot] = np.asarray(LAVA[2])
        self.open = self.lake & ~self.bank
        self.depth = cv2.distanceTransform(self.open.astype(np.uint8), cv2.DIST_L2, 5)
        self.line = self.open & shifted(self.bank, 0, 1)
        lip = ~self.lake & (shifted(self.lake, 0, -1) | shifted(self.lake, 1, 0) | shifted(self.lake, -1, 0) | shifted(self.lake, 0, 1))
        self.img[lip] = self.img[lip] * 0.55
        for y in range(4, 28, 3):
            for x in range(6, 42, 3):
                if self.lake[min(self.H - 1, y * 16 + 8), x * 16 + 8]: self.light(x * 16 + 8, y * 16 + 8, 6.0, (1.20, 0.46, 0.18), 0.22, 0.08, see=False)
        self.box = M.coffer(False)
        c, g = self.box; self.put(c, CHEST[0] / 16, CHEST[1] / 16, glow=g)
        self.light(*CHEST, 3.0, (0.42, 1.02, 0.92), 0.35)
        self.items = [i for i in self.items if np.hypot(i[3] - ISLE[0] * 16, i[4] - ISLE[1] * 16) > 70 or i[2] in (c, g)]
        self.still()


def film_frame(p, t, w=480, high=270):
    x, y, f = walker(t, PATH)
    sinks = []
    for k, (a, b) in enumerate(ON):
        s = 0.0 if t < a else min(1.0, (t - a) * 0.95) if t < b else max(0.0, min(1.0, (b - a) * 0.95) - (t - b) * 0.6)
        sinks.append(s)
    down = max([s * 5.0 for k, s in enumerate(sinks) if ON[k][0] <= t < ON[k][1]] or [0]) if any(ON[k][0] <= t < ON[k][1] for k in range(len(ON))) else 5.0
    cx = key(t, (0, 200.0), (3.6, 214.0), (8.0, 330.0), (11.0, 430.0), (40, 440.0)); cy = key(t, (0, 330.0), (3.6, 236.0), (11.0, 196.0), (40, 196.0))
    x0, y0 = int(cx - w / 2), int(cy - high / 2)
    lift = 5 - down if any(ON[k][0] <= t < ON[k][1] for k in range(len(ON))) else 0
    things, lamps = [], [(x, y - 6, 4.6, WARM, 0.35)]
    for k, s in enumerate(sinks):
        bob = 0.5 + 0.5 * np.sin(t * 1.3 + k * 1.9)
        a, g = slab(min(1, round((s + 0.10 * bob) * 5) / 5), k, s if t < ON[k][1] else max(0, s * 0.6))
        X, Y = at(k); things.append((Y - 8.2, a, X, Y + 10, a, False, 1.0, 0.72)); things.append((Y - 8, g, X, Y + 10, g, False))
    opened = 0
    for k, (fx, fy, kind, seed) in enumerate(FLOWERS):
        near_ = 1 - np.clip((np.hypot(x - fx * 16, y - fy * 16) - 40) / 46, 0, 1) if t > 9 else 0
        o = float(ease(near_)) if t > 9 else 0.0
        o = max(o, key(t, (12.4 + 0.12 * k, 0), (13.4 + 0.12 * k, 1)))
        a, g = flower(kind, round(o * 8) / 8, seed, t); things.append((fy * 16, a, fx * 16, fy * 16, g, True))
        lamps.append((fx * 16, fy * 16 - 2, 3.4, (1.2, 0.72, 0.30), 0.40 * o)); opened += o
    things.append((y + 1, f, x, y - round(lift) - 0, None, lift == 0 and t < 3.5 or t > 11.2))

    def paint(v):
        m = p.open[v.q]
        if not m.any(): return
        d = p.depth[v.q]
        skin, T, glow, glint, P = fire(v.xx, v.yy, t, d)
        out = tones(LAVA, T); g = glow.astype(np.float32)
        out[glint] = np.asarray(LAVA[5]); g[glint] = 1.0
        lit = skin & ~shifted(skin, 0, 1); under = ~skin & shifted(skin, 0, 1)
        out[skin] = tones(PLATE, P)[skin]; g[skin] = 0.30
        out[lit] = tones(PLATE, P + 1)[lit]
        rim_ = skin & (~shifted(skin, 0, -1)); out[rim_] = tones(PLATE, P - 1)[rim_]
        out[under & ~glint] = np.asarray(LAVA[2])
        ln = p.line[v.q]; out[ln] = np.asarray(LAVA[6]); g[ln] = 1.0
        ln = shifted(ln, 0, 1) & m; out[ln] = np.asarray(LAVA[5]); g[ln] = 1.0
        v.img[m] = out[m]; v.glow[m] = g[m]
        for k in range(5):                                                        # now and then a bubble: up, and gone
            r_ = 0.30 + 0.15 * h(k, 1, 2); u = (t * r_ + h(k, 2, 2)) % 1; n = int(t * r_ + h(k, 2, 2))
            X, Y = 150 + 440 * h(k, 3, n), 120 + 200 * h(k, 4, n); r = np.hypot(v.xx - X, (v.yy - Y) * 1.3)
            if u < 0.55: q = m & (r < 1 + 4 * u); v.img[q] = np.asarray(LAVA[4]); q &= (v.yy < Y - 0.5); v.img[q] = np.asarray(LAVA[6]); v.glow[q] = 1
            elif u < 0.8: q = m & (np.abs(r - 3 - (u - 0.55) * 14) < 0.7) & (specks(v.xx, v.yy, 3) > (u - 0.55) * 3); v.img[q] = np.asarray(LAVA[5]); v.glow[q] = 0.9

    def air(v):
        # the heat in the air over it: rows of the picture swim a pixel
        q = p.lake[v.q]
        heat = cv2.GaussianBlur(q.astype(np.float32), (0, 0), 6) > 0.25
        dx = np.round(0.75 * np.sin(v.yy * 0.42 + t * 5.5) * np.sin(v.yy * 0.13 - t * 1.9 + v.xx * 0.01)).astype(int)
        yy, xx = np.mgrid[0:v.H, 0:v.W]
        moved = v.out[yy, np.clip(xx + dx, 0, v.W - 1)]
        v.out = np.where(heat[..., None], moved, v.out)
        motes(v, 60, 3, (90, 60, 640, 400), (255, 160, 60), 20, 9, 0.8, 2.0, 0.08)
        if opened > 0.5:
            for k, (fx, fy, kind, seed) in enumerate(FLOWERS): motes(v, 7, 50 + k, (fx * 16 - 12, fy * 16 - 60, fx * 16 + 12, fy * 16 - 10), EMBER[5], 12, 4, 0.8 * min(1, opened / 6))
        for k, (a, b) in enumerate(ON):                                             # sparks where he steps
            u = t - a
            if 0 <= u < 0.5:
                X, Y = at(k)
                for q_ in range(12): an, sp = h(q_, 1, k) * 6.28, 20 + 40 * h(q_, 2, k); add(v, X + np.cos(an) * (14 + sp * u), Y + np.sin(an) * (8 + sp * u * 0.6) - 40 * u + 110 * u * u, (255, 190, 80), 1 - u / 0.5)
    im = p.picture(x0, y0, w, high, t, things, lamps, (0.13, 0.10, 0.14), paint=paint, air=air, bloom=0.20)
    return im * fades(t, LONG)


SAID = [(0.4, 3.4, "The Ember Garden", "Glass flowers on an island in a lake of fire."), (5.4, 9.0, "Do not stand still", "Every slab sinks under whoever is on it."), (12.4, 17.0, "They open", "To whoever comes near.")]

if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    p = Garden()
    save(film_frame(p, 15.5), os.path.join(out, "ember.png"), 4)
    if len(sys.argv) > 2: film(lambda t: film_frame(p, t), LONG, os.path.join(out, "ember.mp4"), said=SAID)
