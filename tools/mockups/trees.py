# The game's palms, spruces and bare trees, and how any crown is set over its trunk (decision 0276; 1 January 2027, the owner: "our original old trees need a rework! They need to match our new no outline more 3d look"). The crowns of the trees that bear leaves are leafcrowns.py, the trunks stems.py.
#
# A palm is a star of thick round leaves seen from above, what it bears hanging under them. Every tree is seen from high up, so that its crown is a round cushion that hides the top of its trunk, whose roots run out toward us.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/trees.py out.png [bare|palm|pine|youngpine]

import os
import sys

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from scipy import ndimage  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402
import stems as S  # noqa: E402
from crowns import Boughs, board, spruce  # noqa: E402

F = np.float64


class Crown:
    """What a palm's leaves are laid on, from the far to the near. Places are pixels from the middle of the tree's foot, across and up."""
    def __init__(s, wide=84, high=96, foot=12):
        s.W, s.H, s.ox, s.oy = wide, high, wide // 2, high - foot; s.on = np.zeros((high, wide), bool); s.t = np.zeros((high, wide), F); s.yy, s.xx = np.mgrid[0:high, 0:wide]; s.X, s.Y = s.xx - s.ox + .5, s.oy - s.yy - .5; s.part = np.full((high, wide), -1)


    def edge(s, much=1.0):
        """Its edge: no line, a leaf's tip a step lighter where it looks to the light, and a step deeper where it looks away."""
        up = s.on & ~np.roll(s.on, 1, 0); left = s.on & ~np.roll(s.on, 1, 1); down = s.on & ~np.roll(s.on, -1, 0); right = s.on & ~np.roll(s.on, -1, 1); s.t[up | left] += .55 * much; s.t[down | right] -= .7 * much

    def tidy(s):
        for _ in range(2):
            n = sum(np.roll(s.on, d, (0, 1)).astype(int) for d in ((1, 0), (-1, 0), (0, 1), (0, -1))); s.on &= ~(s.on & (n < 1)); hole = ~s.on & (n > 2); s.on |= hole; s.t[hole] = 1.5


PALM = ramp("#1c443a", "#22543d", "#2e683f", "#438043", "#639c46", "#8cb844", "#b4d04e", "#d8e872")


def pad(c, P, wide, light, seed, n, deep=1.9, soft=4.6, torn=False):
    """
    A palm's leaf, thick and round as the old palms have them: it goes out from the stem along a line and hangs over, narrow where it leaves and broadest far out, its end a half round. It is as thick as a cushion, a groove down its middle; ribs run from that to its edge two pixels broad, and how far the light comes down each is its own, as in the old picture. `torn`: longer and pointed, its edge parted between the ribs.
    """
    u = np.linspace(0, 1, 160)[:, None]; C = (1 - u) ** 2 * np.array(P[0], F) + 2 * u * (1 - u) * np.array(P[1], F) + u * u * np.array(P[2], F); D = np.gradient(C, axis=0); D /= np.maximum(np.linalg.norm(D, axis=1), 1e-6)[:, None]; long = np.linalg.norm(np.diff(C, axis=0), axis=1).sum()
    q = (c.X[..., None] - C[:, 0]) ** 2 + (c.Y[..., None] - C[:, 1]) ** 2; k = q.argmin(-1); t = k / 159.; dx, dy = c.X - C[k, 0], c.Y - C[k, 1]; N = np.stack([-D[:, 1], D[:, 0]], 1); side = dx * N[k, 0] + dy * N[k, 1]; off = np.sqrt(q.min(-1)); z = np.clip(t / .58, 0, 1)
    w = wide * np.where(t < .58, .30 + .70 * z * z * (3 - 2 * z), np.clip(1 - ((t - .58) / .42) ** 2.6, 0, 1) ** .5); w = np.where(torn, wide * np.where(t < .40, .30 + .70 * np.clip(t / .40, 0, 1) ** .8, np.clip(1 - ((t - .40) / .60) ** 1.7, 0, 1) ** .8) * (1 - .34 * np.clip(np.mod(t * long + .9 * off + h(n, 5, seed) * 4, 4.6) / 4.6 - .42, 0, 1) * np.clip(t * 3 - .4, 0, 1) / .58), w); m = (off < w) & ~((t >= .999) & (off > .7)) | ((t >= .999) & (off < .7)); v = np.clip(side / np.maximum(w, .6), -1, 1)
    # which way it faces: a cushion across, rising out of the stem and falling to its end along
    fold = -np.sign(v) * .42 * np.exp(-np.abs(v) * 4.5); across = v + fold; down = 1.25 * (t - .42); nx, ny = across * N[k, 0] + down * D[k, 0], across * N[k, 1] + down * D[k, 1]; nz = np.sqrt(np.clip(1 - v * v, 0, 1)) * .9 + .25; l = np.sqrt(nx * nx + ny * ny + nz * nz); lit = (-.46 * nx + .66 * ny + .60 * nz) / l
    rib = t * long + .62 * off; r = np.floor(rib / 2.0).astype(int); own = np.vectorize(lambda a, b: h(int(a), int(b), seed * 31 + n * 7 + 11))(r, (v > 0).astype(int)) - .5; groove = (np.mod(rib, 4.0) < 1.0) & (np.abs(v) > .26) & (t > .16)
    tone = 3.7 + light + soft * (lit - .52) + 1.5 * own * np.clip(np.abs(v) * 1.6, 0, 1) - .4 * groove * (lit > .44) - 1.9 * np.clip(1 - t / .30, 0, 1) - .9 * np.clip((np.abs(v) - .78) / .22, 0, 1) * (lit < .62); tone = np.where((off < .62) & (t < .86) & (t > .10), tone - .8, tone)
    m &= ~(groove & (np.abs(v) > .93) & (w > 2.5))
    far = ndimage.distance_transform_edt(~m); below = ndimage.distance_transform_edt(~np.roll(m, (2, 1), (0, 1))); o = c.on & ~m; c.t[o] -= (deep * np.clip(1 - (far[o] - 1) / 2.8, 0, 1) + .9 * np.clip(1 - below[o] / 2.4, 0, 1)); c.on |= m; c.t[m] = tone[m]; c.part[m] = n


OLIVE = ramp("#28422a", "#35562a", "#466e2c", "#5c8530", "#7a9c34", "#a0b43c", "#c4c850", "#e4e27a")


def hang(c, s, hx, hy, what, k, front=0):
    """What hangs by the stem: under every leaf, so that one sees of it what shows between the near ones, in their shade where it comes out (the owner: "the bananas and coconuts are above the leaves when they should be below!")."""
    free = ~c.on; N = ramp("#3e2426", "#66392c", "#8e583a", "#b88250", "#e0b078") if what == "nut" else ramp("#8c4a26", "#bd772a", "#dfa538", "#f3ca56", "#fce898"); N = np.asarray(N, F); mine = np.zeros_like(c.on); tone = np.zeros_like(c.t)
    if what == "nut":
        for x, y in ((-3.9, -8.6), (3.7, -9.2), (-.2, -11.8)):
            X, Y = c.X - hx - x, c.Y - hy - y; m = np.hypot(X, Y) < 3.3; near = (np.hypot(X - .5, Y + .7) < 4.1) & mine & ~m; tone[near] -= 1.1; tone[m] = (2.3 - 1.3 * X / 3 + 1.5 * Y / 3)[m]; mine |= m
    else:
        Y0 = s.oy - (hy - 3.5); cx = s.ox + hx                                                                # a broom of yellow strands, each with its dates along it
        for y in range(0, 16):
            half = 2.2 + 4.0 * np.sin(min(1, y / 11.0) * 1.57)
            for x in range(int(np.floor(cx - half)), int(np.ceil(cx + half))):
                d = x + .5 - cx; long = 14.2 - 1.2 * (np.abs(d) > 3.6) + 1.9 * (h(int(x), 3, k) - .5)
                if y > long: continue
                a, b_ = int(Y0) + y, x; strand = (x + (y // 5) * (1 if d > 0 else -1)) % 2; mine[a, b_] = True; tone[a, b_] = 3.0 + .8 * strand - .95 * np.clip(d / 5, -1, 1) - .9 * (y / 16) ** 2 + .7 * (h(x, y // 2, k + 5) - .5)
    for q, less in ((1, 1.6), (2, 1.2), (3, .7)): tone[np.roll(c.on, q, 0) & free] -= less if q == 1 else less * ~(np.roll(c.on, q - 1, 0) & free)[np.roll(c.on, q, 0) & free]
    m = mine & free; s.on |= m; s.rgb[m] = N[np.clip(np.round(tone[m]), 0, 4).astype(int)]


PINK = ramp("#7a2c52", "#983a64", "#b94f7c", "#d46c96", "#e78bab", "#f3aac1", "#fac9d6", "#fee4ea", "#ffffff")


def bare(k=0):
    """The cherry whose blossoms were gathered: the same trunk, its boughs to every side, and buds at the ends of them."""
    q = S.CHERRIES[k]; made = S.stem(**q); t = S.look(made, S.CHERRYBARK); c = Boughs(100, 96, 12); T = np.asarray(S.CHERRYBARK, F); ax = q["lean"] * .8
    for n, (x, y, a, w) in enumerate(made[2]): end = n % 2; c.grow(x, y, a * (1.05 if end else 1.5) + .24 * (h(k, n, 92) - .5), (17 if end else 15) + 3 * (h(k, n, 93) - .5), w * (1.25 if end else 1.0), 1 if end else 2, k * 23 + n * 5 + 11)
    for n, (a, long) in enumerate(((-1.72, 16), (1.72, 16))): c.grow(ax + np.sign(a) * 4, 19, a * .94, long, 2.8, 2, k * 23 + n * 7 + 61)
    s = Sheet(c.W, c.H, c.ox, c.oy); s.on[:] = c.on; s.rgb[c.on] = T[np.clip(np.round(c.t[c.on]).astype(int), 0, len(T) - 1)]; s.leafy = np.zeros_like(c.on); a, d = np.nonzero(t.on); i, j = a - t.oy + c.oy, d - t.ox + c.ox; s.on[i, j] = True; s.rgb[i, j] = t.rgb[a, d]; on = s.on; ends = []
    for a, b in np.argwhere(on):
        if s.oy - a > 18 and on[max(0, a - 1):a + 2, max(0, b - 1):b + 2].sum() <= 2: ends.append((a, b))
    at = []
    for q in np.argsort([h(int(a), int(b), k + 70) for a, b in ends]):
        a, b = ends[q]
        if all(abs(a - c_) + abs(b - d_) > 5 for c_, d_ in at): at.append((a, b))
    P = np.asarray(PINK, F)
    for n, (a, b) in enumerate(at[:12]): s.on[a - 1:a + 1, b] = True; s.rgb[a - 1, b] = P[6 + n % 2]; s.rgb[a, b] = P[3]
    return s


def pines():
    """The spruces just as the owner chose them ("The pines are the best of the bunch"; crowns.py), on roots like the others': four, and three young ones."""
    def rooted(s, n, r, reach):
        t = S.look(S.stem(seed=30 + n, r=r, tall=9, lean=0, turn=.5, strands=4, roots=6, reach=reach, boughs=1), S.OAKBARK, wide=30, high=14); wood = s.on & ~s.leafy; s.on[wood] = False; s.oy += 4 if r > 2.5 else 3; a, d = np.nonzero(t.on); i, j = a - t.oy + s.oy, d - t.ox + s.ox; free = ~s.leafy[i, j] & ((s.oy - i) < 9); i, j, a, d = i[free], j[free], a[free], d[free]; rgb = np.asarray(t.rgb, F)[a, d]
        near = np.zeros_like(s.on)
        for q in range(1, 4): near |= np.roll(s.leafy, q, 0)
        rgb[near[i, j]] *= (.62, .62, .68); s.on[i, j] = True; s.rgb[i, j] = np.clip(np.round(rgb), 0, 255); return s
    return [rooted(spruce(0), 0, 3.3, 9), rooted(spruce(1, tall=60, wide=16), 1, 3.2, 8.6), rooted(spruce(2, tall=50, wide=19, tiers=5), 2, 3.5, 9.4), rooted(spruce(3, tall=58, wide=14.5, tiers=7), 3, 3.0, 8.4)], [rooted(spruce(4, tall=30, wide=11.5, tiers=4, low=5), 4, 2.3, 6), rooted(spruce(5, tall=34, wide=10.5, tiers=4, low=5), 5, 2.2, 6), rooted(spruce(6, tall=25, wide=11.5, tiers=3, low=5), 6, 2.3, 6)]


def over(c, tones, t):
    """A crown over its trunk, which lies in its shade where it comes out from under it: three steps of two pixels, and then the day. In the crown's own shade its leaves stay leaves: the darkest tones are drawn closer together, and none of it is one flat dark."""
    s = Sheet(c.W, c.H, c.ox, c.oy); T = np.asarray(tones, F); a, b = np.nonzero(t.on); i, j = a - t.oy + c.oy, b - t.ox + c.ox; ok = (i >= 0) & (i < c.H) & (j >= 0) & (j < c.W); s.on[i[ok], j[ok]] = True; rgb = np.zeros(s.rgb.shape); rgb[i[ok], j[ok]] = np.asarray(t.rgb, F)[a[ok], b[ok]]
    far = np.full(c.on.shape, 99)
    for d in range(6, 0, -1): far[np.roll(c.on, d, 0) & ~c.on] = d
    keep = np.array([1, .55, .55, .70, .70, .86, .86] + [1] * 93); m = s.on & ~c.on; rgb[m] *= np.where(far[m][:, None] < 99, keep[far[m]][:, None] * np.array([1, 1, 1.07]), 1); s.rgb[:] = np.clip(np.round(rgb), 0, 255)
    v = c.t[c.on]; v = np.where(v < 2.6, 2.6 - (2.6 - v) * .60, v); s.rgb[c.on] = T[np.clip(np.round(v).astype(int), 0, len(T) - 1)]; s.on |= c.on; s.leafy = c.on.copy(); return s


def stems(kind, k):
    q = dict(oak=S.OAKS, birch=S.BIRCHES, cherry=S.CHERRIES, young=S.YOUNG)[kind][k]; made = S.stem(**q)
    return S.birchen(made, q["seed"]) if kind == "birch" else S.look(made, S.OAKBARK, wide=30, high=26, base=1.5, sun=3.9, close=1.2) if kind == "young" else S.look(made, S.CHERRYBARK if kind == "cherry" else S.OAKBARK)


"""Where the bunches of the old trees have their middles: (row, column, half as broad, half as high), the near ones last."""


FANS = [   # a palm's crown from above; its heart is (0, 0): (by way of, to, half as broad, lighter or darker), the far ones first
    [((-1, 10), (0, 20.5), 8.0, .0), ((-10, 11), (-20, 13), 7.4, -.35), ((10, 11), (20, 12), 7.4, -.9), ((-14, 6), (-27, -4), 8.8, .35), ((14, 6), (27, -4), 8.8, -.15), ((-10, -3), (-17, -20), 8.4, .05), ((10, -3), (17, -20), 8.4, -.5)],
    [((-6, 11), (-13, 18), 7.8, -.1), ((6, 11), (13, 17.5), 7.8, -.65), ((-14, 8), (-27, 4), 8.2, .3), ((14, 8), (27, 3), 8.2, -.35), ((-13, 0), (-23, -14), 8.4, .2), ((13, 0), (23, -14), 8.4, -.4), ((-2, -3), (-4, -20), 8.0, .2)],
    [((-9, 11), (-17, 16), 7.6, -.3), ((3, 11), (7, 20), 8.0, .0), ((13, 9), (25, 8), 7.8, -.75), ((-15, 6), (-28, -2), 8.8, .4), ((14, 3), (25, -11), 8.6, -.25), ((-10, -3), (-18, -19), 8.4, .05), ((6, -3), (9, -21), 8.0, -.25)],
    [((-4, 11), (-8, 19.5), 8.0, .05), ((8, 11), (17, 15), 7.6, -.75), ((-14, 9), (-27, 7), 7.8, .15), ((15, 6), (28, -3), 8.6, -.2), ((-14, 1), (-24, -12), 8.6, .3), ((-6, -3), (-9, -21), 8.2, .15), ((9, -2), (16, -19), 8.4, -.5)],
]


BEARING = [((-1, 10), (0, 20.5), 8.0, .0), ((-10, 11), (-20, 13), 7.4, -.35), ((10, 11), (20, 12), 7.4, -.9), ((-14, 7), (-27, -1), 8.6, .35), ((14, 7), (27, -1), 8.6, -.15), ((-14, 0), (-23, -16), 8.0, .05), ((14, 0), (23, -16), 8.0, -.5)]


def heart(c, x, y, tones_light=0.0):
    """Where the leaves come from: the new ones, still folded, in the middle of them."""
    for dx, dy, t in ((0, 0, 1.6), (-1, 0, 2.6), (1, 0, .9), (0, 1, 3.6), (-1, 1, 4.6), (1, 1, 2.0), (0, 2, 4.8), (-1, 2, 5.4), (1, 2, 2.8), (0, 3, 5.2), (-1, 3, 4.0), (0, -1, .8), (-1, -1, 1.2), (1, -1, .4)):
        a, b = int(round(c.oy - .5 - y - dy)), int(round(c.ox - .5 + x + dx)); c.on[a, b] = True; c.t[a, b] = t + tones_light; c.part[a, b] = 99


def fan(k=0, tones=None, fruit=None, shape=None):
    """A palm from above: a star of thick round leaves about its heart, the near ones hanging toward us, on a stem of cups."""
    f, lines, (hx, hz) = S.palmstem(**S.PALMS[k]); t = S.look((f, lines), S.PALMBARK, wide=34, high=36, base=1.1, sun=3.9); c = Crown(92, 96, 12); hy = hz + 6.0; L = FANS[k if shape is None else shape] if not fruit else BEARING; front = len(L) - 2
    for n, (m, e, w, l) in enumerate(L): pad(c, [(hx, hy), (hx + m[0], hy + m[1]), (hx + e[0], hy + e[1])], w, l, k * 9 + 3, n)
    heart(c, hx, hy + .5); c.edge(.5); c.tidy(); s = over(c, tones if tones is not None else PALM, t)
    if fruit: hang(c, s, hx, hy, fruit, k, front)
    return s


if __name__ == "__main__":
    what = sys.argv[2] if len(sys.argv) > 2 else "palm"; tall, small = pines() if "pine" in what else ((), ())
    sets = dict(bare=lambda: [(bare(k), 13) for k in range(4)], palm=lambda: [(fan(0), 12), (fan(0, fruit="date"), 12), (fan(3, fruit="nut"), 12), (fan(2, OLIVE), 12)], pine=lambda: [(t, 10) for t in tall], youngpine=lambda: [(t, 6) for t in small])
    print(board(sets[what](), sys.argv[1], zoom=8, apart=64, high=96))
