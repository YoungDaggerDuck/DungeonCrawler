# What makes a place lively and not bare (the owner, 23 December 2026, with two pictures of the reference game: "Make my forest, oasis, etc. AS LIVELY, INTERESTING, and less bare! Not overcrowded, but
# interesting and engaging!"). What the pictures do, and what is here for it:
#
#   - the ground has a pattern of its own in long curves, light in one place and dark in another, and small things lie on it in handfuls (`sand`, `soil`, `litter`, `strew`);
#   - a tree throws a big ragged shade, a flat patch of one tone (`shade`);
#   - the light lies in pools, warm, with cool dark between (`pools`);
#   - water is dark or clear, and its surface a net of thin broken lines that never stops (`Sea`, `water`): real waves, long ones faster than short;
#   - what grows stands in groups of three to six of two kinds, with empty ground between the groups (`group`);
#   - and on every screen there is one thing to walk over to.

import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import field, shifted, specks  # noqa: E402
from kit import Sheet, h, hexc, ramp  # noqa: E402

SAND = ramp("#8a6448", "#a47a55", "#bc9163", "#cda270", "#dab17d", "#e6c28e", "#f1d5a4", "#fbe9c4")
ROSE = np.array([224, 156, 122], np.float32)
SOIL = ramp("#3a2520", "#51342a", "#694434", "#80543c", "#966747", "#ac7c55", "#c09468")
F = np.float32
OURS = ("fern", "tuft", "eared", "dry", "broad", "bush", "berry", "rose", "may", "goldbush", "agave", "stalk", "fan", "reeds")


def pick(ramp_, t): return np.asarray(ramp_, F)[np.clip(np.round(t), 0, len(ramp_) - 1).astype(int)]


def smooth(a, b, x): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)


def sand(X, Y, seed=0, tile=None):
    """Sand the wind has been over: long curves that run together and apart, strong here and gone there, over broad light and dark; `tile` the game's own sand there, whose grain is kept."""
    X, Y = X.astype(F), Y.astype(F)
    broad = 0.62 * field(X, Y * 1.25, 66, 3 + seed) + 0.38 * field(X, Y * 1.2, 25, 4 + seed) - 0.5
    way = Y + 0.42 * X + 26 * field(X, Y, 58, 5 + seed) + 7 * field(X, Y, 19, 6 + seed); wave = np.sin(way * 2 * np.pi / 7.0); there = smooth(0.42, 0.62, field(X, Y * 1.3, 40, 7 + seed))
    t = 4.0 + 2.6 * broad + there * (0.95 * (wave > 0.72) - 0.85 * (wave < -0.80))
    if tile is not None: g = tile.mean(2); t = t + np.clip((g - cv2.GaussianBlur(g, (0, 0), 6)) / 22, -0.6, 0.6) * (1 - 0.7 * there)
    out = pick(SAND, t); rosy = there * (wave < -0.2) * smooth(0.45, 0.70, field(X, Y, 48, 9 + seed)); out = out * (1 - 0.34 * rosy[..., None]) + ROSE * 0.34 * rosy[..., None]
    fleck = specks(X.astype(int), Y.astype(int), 21 + seed); out[fleck > 0.9955] = np.asarray(SAND[7]); out[fleck < 0.0035] = np.asarray(SAND[1]); return out


def soil(X, Y, worn, seed=0):
    """Trodden earth: light and even where feet go (`worn` 1), darker and rougher to its sides, with stones pressed into it and a few bright grains."""
    X, Y = X.astype(F), Y.astype(F)
    t = 2.6 + 1.5 * worn + 2.2 * (field(X, Y * 1.3, 24, 3 + seed) - 0.5) + 1.2 * (field(X, Y * 1.4, 8, 4 + seed) - 0.5); a, b = X.astype(int), Y.astype(int)
    lump = field(X, Y * 1.35, 4.4, 8 + seed); top = field(X, (Y + 1) * 1.35, 4.4, 8 + seed)
    t = t + 0.9 * ((lump > 0.70) & (top <= 0.70)) - 0.9 * ((lump <= 0.70) & (top > 0.70)); out = pick(SOIL, t)
    f = specks(a, b, 31 + seed); out[f > 0.993] = np.array([236, 190, 96], F); out[f < 0.006] = np.asarray(SOIL[1]); return out


# ------------------------------------------------------------------------------------------------------------ small things that lie about

def drawn(rows, pal, ox=None, oy=None):
    s = Sheet(max(map(len, rows)), len(rows), len(rows[0]) // 2 if ox is None else ox, len(rows) if oy is None else oy)
    for y, r in enumerate(rows):
        for x, c in enumerate(r):
            if c != ".": s.on[y, x] = True; s.rgb[y, x] = hexc(pal[c])
    return s


SHELLS = [
    drawn([".abb.", "abcbd", "bacad", ".cdd."], dict(a="#fff6ea", b="#f3cdb8", c="#d99a86", d="#a8685e")),
    drawn(["..aab.", ".abbcd", "abcbcd", ".cddd."], dict(a="#fffdf4", b="#e9dccb", c="#bda795", d="#8a7468")),
    drawn(["aab.", "bcbd", ".dd."], dict(a="#fdf0f6", b="#dfb7cf", c="#b487a8", d="#7f5a78")),
    drawn(["..a..", "..b..", "aabba", ".bcb.", ".b.b.", "a...a"], dict(a="#ffc27a", b="#f2904e", c="#c9633a")),
    drawn(["...a...", "...b...", "aabbbba", ".bcbcb.", "..bbb..", ".bb.bb.", ".a...a."], dict(a="#ff9a86", b="#e2625c", c="#a83c48")),
]
WOOD = dict(a="#d8c3a4", b="#ab8f74", c="#7d6553", d="#513e38")
DRIFT = [
    drawn(["..........ab.", ".......aabb..", "a...aabbbc...", "baabbbcccd...", ".bbcccdd.....", "..ddd........"], WOOD),
    drawn([".a......ab", ".ba...abb.", "..babbbcd.", "aabbbccd..", "bccddd....", ".d........"], WOOD),
    drawn(["aaaabbab", "bbcbbccd", ".dddddd."], WOOD),
    drawn(["...aab", "aabbcd", "bccdd."], WOOD),
]
STONE = [
    drawn([".ab.", "abbc", "bccd"], dict(a="#e4d9d2", b="#b7a8a6", c="#8b7a80", d="#5f505c")),
    drawn([".aab.", "abbbc", "bbccd", ".cdd."], dict(a="#efe3d2", b="#c6b39c", c="#95806f", d="#66544d")),
    drawn(["ab", "cd"], dict(a="#e8dcd0", b="#bba99e", c="#97857e", d="#66565a")),
]
LEAF = [dict(a="#7cc25a", b="#3f8a48", c="#235a3a"), dict(a="#5aa85a", b="#2f7448", c="#1c4a38"), dict(a="#f0c04a", b="#c8842e", c="#8a4e26"), dict(a="#e08a3a", b="#a8502c", c="#6c3226")]
LEAVES = [[drawn(r, p) for r in ([".aa..", "abbc.", ".bc.."], ["aab", ".bc"], [".a.", "abc", "bc."], ["aa..", "bba.", ".cb."])] for p in LEAF]
WEED = [drawn(r, dict(a="#7c8a3c", b="#55662e", c="#363f28")) for r in (["..a...ab.", "aab.abb..", ".bbabc.b.", "..cbb.bca", ".cc..cc.."], [".ab..", "abcab", ".cbc."])]


def lay(img, s, x, y, dark=0.62, flip=False):
    """Something small put down flat: its picture on the ground, and a line of shade along its lower right."""
    on, rgb = (s.on[:, ::-1], s.rgb[:, ::-1]) if flip else (s.on, s.rgb); H, W = on.shape; X, Y = int(x) - W // 2, int(y) - H
    if X < 1 or Y < 1 or X + W + 2 > img.shape[1] or Y + H + 2 > img.shape[0]: return
    q = img[Y:Y + H + 1, X:X + W + 1]; m = np.zeros((H + 1, W + 1), bool); m[1:, 1:] = on; m[1:, :-1] |= on; full = np.zeros_like(m); full[:H, :W] = on; m &= ~full; q[m] *= dark; q[full] = rgb[on]


def strew(img, where, things, n, seed, apart=9, near=None):
    """Small things put down here and there, by handfuls: a few middles, and round each a few things. `where` is true where one may lie."""
    H, W = where.shape; put = []; k = 0
    for i in range(n * 40):
        cx, cy = h(i, 1, seed) * W, h(i, 2, seed) * H
        if near is not None and not near[int(cy), int(cx)]: continue
        for j in range(1 + int(h(i, 3, seed) * 4)):
            a = h(i, j, seed + 5) * 6.28; r = 3 + 22 * h(i, j, seed + 6) * (j > 0); x, y = cx + np.cos(a) * r, cy + np.sin(a) * r * 0.7
            if not (6 < x < W - 6 and 8 < y < H - 4) or not where[int(y), int(x)] or not where[int(y) - 4, int(x)] or any(abs(x - p) < apart and abs(y - q) < apart * 0.7 for p, q in put): continue
            put.append((x, y)); s = things[int(h(i, j, seed + 7) * len(things))]; lay(img, s, x, y, flip=h(i, j, seed + 8) > 0.5); k += 1
            if k >= n: return


def shade(img, x, y, r, seed=0, tone=(0.56, 0.52, 0.60), flat=0.55, lobes=0):
    """The shade of a crown on the ground: one flat tone, its edge ragged as leaves are; `lobes` the fronds of a palm."""
    H, W = img.shape[:2]; x0, x1, y0, y1 = max(0, int(x - r * 1.6)), min(W, int(x + r * 1.6)), max(0, int(y - r)), min(H, int(y + r))
    if x1 <= x0 or y1 <= y0: return
    yy, xx = np.mgrid[y0:y1, x0:x1]
    u, v = (xx - x) / r, (yy - y) / (r * flat); d = np.hypot(u, v); a = np.arctan2(v, u)
    edge = 0.98 - 0.42 * (0.5 + 0.5 * np.cos(a * lobes + seed)) ** 1.6 if lobes else 0.72 + 0.44 * field(xx * 1.0 + 50 * seed, yy * 1.3, 12, 5)
    edge = edge + 0.20 * (specks(xx // 2, yy // 2, seed + 3) - 0.5) + 0.12 * (field(xx * 1.0, yy * 1.0, 4, seed) - 0.5); m = d < edge; img[y0:y1, x0:x1][m] *= np.asarray(tone, F); return m


def under(img, s, x, y, tone=(0.62, 0.60, 0.66)):
    """The shade a plant of ours throws, by the light its leaves are drawn in."""
    m = getattr(s, "cast", None)
    if m is None: shade(img, x + 4, y + 1, 8, int(x), tone=tone); return
    X, Y = int(round(x)) - s.ox, int(round(y)) - s.oy; a, b, c, d = max(0, -X), max(0, -Y), min(m.shape[1], img.shape[1] - X), min(m.shape[0], img.shape[0] - Y); q = img[Y + b:Y + d, X + a:X + c]; m = m[b:d, a:c]; q[m] = q[m] * np.asarray(tone, F)


def pools(X, Y, seed, size=84, low=0.34, high=1.06):
    """How light it is: pools of day with soft sides, and dark between."""
    return low + (high - low) * smooth(0.36, 0.66, 0.72 * field(X.astype(F), Y * 1.25, size, seed) + 0.28 * field(X.astype(F), Y * 1.25, size * 0.4, seed + 1))


def tiled(tiles, X, Y, seed=0, wob=1.0):
    """
    Whose tile a pixel is, and how far in it lies (above 0) or off (below 0), in pixels. The line follows the tiles, always within about three pixels of them, so that the game can say of every tile what it is; only its corners are
    round, as those of the game's blocks are, and it wanders a little by its place. The owner: "follow tiles a little closer ... WATER TILE, SAND TILE ... Still somewhat fluid and random edges".
    """
    big = np.repeat(np.repeat(tiles, 16, 0), 16, 1).astype(F); g = cv2.GaussianBlur(big, (0, 0), 4.6, borderType=cv2.BORDER_REPLICATE) + wob * (0.34 * (field(X, Y, 14, 70 + seed) - 0.5) + 0.16 * (field(X, Y, 5, 71 + seed) - 0.5)); on = (g > 0.5).astype(np.uint8)
    S = cv2.distanceTransform(on, cv2.DIST_L2, 5) - cv2.distanceTransform(1 - on, cv2.DIST_L2, 5); return np.where(on > 0, S - 0.4, S + 0.4)


def whole(tiles, times=2):
    """A patch of tiles made to read as one: a tile that sticks out alone goes, a bay a tile wide is filled."""
    t = tiles.copy()
    for _ in range(times): n = cv2.blur(np.pad(t, 1, mode="edge").astype(F), (3, 3))[1:-1, 1:-1] * 9 - t; t = np.where(n >= 5, True, np.where(n <= 2, False, t))
    return t


class Mirror:
    """What stands by the water or over it, upside down in it: each thing is seen as far below its foot as it stands above it. `still` for what never moves, `with_` a frame's own things too."""
    def __init__(self, shape): self.a = np.zeros((*shape, 4), F)

    def lay(self, a, s, x, foot, x0=0, y0=0, lift=0, k=1.0):
        ys, xs = np.nonzero(s.on); u = xs - s.ox + int(round(x)) - x0; v = int(round(foot)) + (s.oy - ys) + lift - y0; ok = (u >= 0) & (u < a.shape[1]) & (v >= 0) & (v < a.shape[0]); a[v[ok], u[ok], :3] = s.rgb[ys[ok], xs[ok]]; a[v[ok], u[ok], 3] = k

    def still(self, items):
        for s, x, foot in sorted(items, key=lambda i: -i[2]): self.lay(self.a, s, x, foot)
        return self

    def with_(self, q, x0, y0, things=()):
        a = self.a[q].copy()
        for s, x, foot, lift in things: self.lay(a, s, x, foot, x0, y0, lift)
        return a


def group(place, x, y, names, n, seed, spread=17, line=None):
    """Plants that stand together, of two or three kinds, the tallest in the middle: put down in the place by their feet, in pixels."""
    import plants
    from wonderkit import sprite
    out = []
    for k in range(n * 5):
        if len(out) >= n: break
        a, r = 6.28 * h(k, 1, seed), spread * (0.15 + 0.85 * h(k, 2, seed) ** 0.7) * (len(out) > 0); X, Y = x + np.cos(a) * r, y + np.sin(a) * r * 0.62
        if any(abs(X - p) < 10 and abs(Y - q) < 5 for p, q, *_ in out): continue
        name, most = names[0 if len(out) < max(1, n // 3) else int(h(k, 3, seed) * len(names))]; s = plants.of(name, int(h(k, 4, seed) * most)) if name in OURS else sprite("sprites/%s-%d.*.png" % (name, int(h(k, 4, seed) * most))); out.append((X, Y, s, name))
    return out


# ------------------------------------------------------------------------------------------------------------ water

class Sea:
    """
    A sheet of waves that fits itself on every side, 512 pixels across, each length at the speed deep water gives it (its speed goes as the root of its length). `middle` how long most of them are, in pixels; `way` where
    most of them go (None for every way alike); `slow` how strongly it is pulled level: low, and all of it is slow.
    """
    N, CELL = 256, 2

    def __init__(self, middle=30, way=None, seed=1, slow=22.0, spread=0.55):
        n = self.N; rng = np.random.default_rng(seed); f = np.fft.fftfreq(n, d=self.CELL) * 2 * np.pi; kx, ky = np.meshgrid(f, f); k = np.hypot(kx, ky); k[0, 0] = 1
        L = 2 * np.pi / k; e = np.exp(-(np.log(L / middle) / spread) ** 2) * k ** 0.4; e[0, 0] = 0
        if way is not None: c = (kx * way[0] + ky * way[1]) / k; e *= 0.12 + np.clip(c, 0, 1) ** 2
        self.h0 = e * np.exp(1j * rng.uniform(0, 2 * np.pi, (n, n))); self.w = np.sqrt(slow * k); self.kx, self.ky = kx, ky
        gx, gy = self.raw(0); self.by = 1 / np.sqrt((gx ** 2 + gy ** 2).mean() / 2)

    def raw(self, t): H = self.h0 * np.exp(-1j * self.w * t); g = np.fft.ifft2(1j * self.kx * H - self.ky * H); return g.real, g.imag

    def slopes(self, t, x0, y0, w, high, drift=(0, 0)):
        """How it leans at every pixel of a window, east and south: 1 is as steep as it is on the whole."""
        gx, gy = self.raw(t); out = []
        for g in (gx, gy):
            g = cv2.resize((g * self.by).astype(F), None, fx=self.CELL, fy=self.CELL, interpolation=cv2.INTER_LINEAR); a, b = np.arange(high) + int(y0 - drift[1]), np.arange(w) + int(x0 - drift[0])
            out.append(g[np.ix_(a % g.shape[0], b % g.shape[1])])
        return out


class Deep:
    """
    The water of the game (src/Game.Client/Art/DeepWater.cs, decision 0125) over a box of a place: a height to every two pixels, pulled level as deep water is, so a touch falls apart into a train of waves and what moves over it
    leaves a wake. `run` plays it from the start with what touches it, (when, x, y, how, wide), and keeps every step; `slopes` is how it leans at a moment.
    """
    RATE, CELL, R = 30, 2, 6

    def __init__(self, inside, box):
        self.box = box; x0, y0, w, high = box; self.m = inside[y0:y0 + high:2, x0:x0 + w:2].astype(F); R = self.R; g = np.arange(0.002, 10, 0.002)
        from scipy.special import j0
        yy, xx = np.mgrid[-R:R + 1, -R:R + 1]; r = np.hypot(xx, yy); e = g * g * np.exp(-0.2 * g * g); self.k = np.array([[(e * j0(g * q)).sum() * 0.002 / (2 * np.pi) for q in row] for row in r], F); self.k[R, R] -= self.k.sum(); self.steps = []

    def run(self, seconds, touches):
        a, b = np.zeros_like(self.m), np.zeros_like(self.m); yy, xx = np.mgrid[0:self.m.shape[0], 0:self.m.shape[1]]; dt = 1 / self.RATE; touches = sorted(touches); i = 0
        for n in range(int(seconds * self.RATE) + 2):
            while i < len(touches) and touches[i][0] <= n * dt:
                _, x, y, how, wide = touches[i]; i += 1; r = max(1.1, wide / 2); d = ((xx + 0.5 - (x - self.box[0]) / 2) ** 2 + ((yy + 0.5 - (y - self.box[1]) / 2) * 1.2) ** 2) / (r * r); a = a - how * (1 - d) * np.exp(-d) * self.m
            p = cv2.filter2D(a, -1, self.k, borderType=cv2.BORDER_CONSTANT); v = a - b; v = v + (cv2.blur(v, (3, 3)) - v) * 0.2; a, b = (a + v * 0.62 ** dt - 330 * dt * dt * p) * self.m, a; self.steps.append(a.astype(np.float16))
        return self

    def slopes(self, t, x0, y0, w, high, gain=4.0):
        a = self.steps[min(int(t * self.RATE), len(self.steps) - 1)].astype(F); big = cv2.resize(a, None, fx=2, fy=2, interpolation=cv2.INTER_LINEAR); gx, gy = np.zeros((high, w), F), np.zeros((high, w), F)
        sx, sy = np.gradient(big, axis=1) * gain, np.gradient(big, axis=0) * gain; bx, by = self.box[0] - x0, self.box[1] - y0
        u0, v0, u1, v1 = max(0, bx), max(0, by), min(w, bx + big.shape[1]), min(high, by + big.shape[0])
        if u1 > u0 and v1 > v0: q = (slice(v0, v1), slice(u0, u1)); f = (slice(v0 - by, v1 - by), slice(u0 - bx, u1 - bx)); gx[q], gy[q] = sx[f], sy[f]
        return gx, gy


class Together:
    """Waves of several makings on one water: (made by, how much of it)."""
    def __init__(self, *of): self.of = of

    def slopes(self, t, x0, y0, w, high, drift=(0, 0)):
        gx, gy = 0, 0
        for s, k in self.of: a, b = s.slopes(t, x0, y0, w, high); gx, gy = gx + a * k, gy + b * k
        return gx, gy


def glints(gx, gy, least=1.15):
    """Where a wave's side turns to the light: thin lines a pixel wide, broken where it does not lean enough. 1 for a faint one, 2 for a bright one."""
    lean = -(0.45 * gx + 0.9 * gy); up, dn = np.roll(lean, 1, 0), np.roll(lean, -1, 0); le, ri = np.roll(lean, 1, 1), np.roll(lean, -1, 1)
    top = (lean > up) & (lean >= dn) | (lean > le) & (lean >= ri) & (np.abs(gx) > 1.6 * np.abs(gy))
    return (top & (lean > least)).astype(np.uint8) + (top & (lean > least * 1.55)), lean


def water(v, m, bed, depth, sea, t, tints, line, x0, y0, least=1.15, bend=1.5, drift=(0, 0), show=0.30, calm=1.0, mirror=None, clear=0.62, sky=None):
    """
    Water over a window: `m` where it is, `bed` what lies under it, `depth` 0 at its shore to 1 where it is deepest, `tints` its tones from the shore out, `line` the two tones of what glints. What lies under it is bent by
    whole pixels, and is seen less the deeper it is.
    """
    H, W = m.shape; gx, gy = sea.slopes(t, x0, y0, W, H, drift); gx, gy = gx * calm, gy * calm; yy, xx = np.mgrid[0:H, 0:W]
    a, b = np.clip(yy + np.round(gy * bend).astype(int), 0, H - 1), np.clip(xx + np.round(gx * bend).astype(int), 0, W - 1); ok = m[a, b]; under = np.where(ok[..., None], bed[a, b], bed)
    n = len(tints) - 1; z = np.clip(depth + 0.018 * gy, 0, 1) * n; tone = pick(tints, z); see = np.clip(1.02 - depth * (1 - show) * 1.35, show * 0.5, 0.9) ; see = np.floor(see * 12) / 12
    body = under * see[..., None] * (0.35 + 0.65 * tone / 255 * 1.35) + tone * (1 - see[..., None])
    g, lean = glints(gx, gy, least); body *= np.where(lean < -1.1, 0.90, np.where(lean > 0.75, 1.06, 1.0))[..., None]
    if sky is not None:                                                                          # the opening overhead lies in it, pale, broken by the waves
        f = field((xx + x0) + 5.0 * gx, (yy + y0) * 2.1 + 7.0 * gy, 46, 61); g_ = 0.17 * smooth(0.50, 0.68, f) * np.clip(depth * 3, 0, 1); body = body * (1 - g_[..., None]) + np.asarray(sky, F) * g_[..., None]
    if mirror is not None:                                                                       # what stands by it, upside down: pulled about by the waves, gone where one leans hard, paler the farther it hangs
        a, b = np.clip(yy + np.round(gy * 2.0).astype(int), 0, H - 1), np.clip(xx + np.round(gx * 1.8 + 0.8 * np.sin((yy + y0) * 0.55 + t * 1.7) * np.clip(depth * 2, 0, 1)).astype(int), 0, W - 1); q = mirror[a, b]; k = q[..., 3] * clear * np.where(np.abs(lean) > 1.7, 0.35, 1.0)
        c = q[..., :3] * np.array([0.66, 0.84, 0.88]) + np.array([4, 16, 20]); body = body * (1 - k[..., None]) + c * k[..., None]
    v.img[m] = body[m]
    for k in (1, 2): q = m & (g >= k); v.img[q] = v.img[q] * 0.30 + np.asarray(line[k - 1], F) * 0.70 if k == 1 else np.asarray(line[1], F); v.glow[q] = np.maximum(v.glow[q], 0.12 * k)
    return gx, gy
