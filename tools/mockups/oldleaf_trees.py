# The game's trees with leaves, out of the leaves of its first ones (decision 0276; 1 January 2027, the owner: "our original old trees need a rework! They need to match our new no outline more 3d look", then of a first try with new leaves "I think our old leaf art was better", and of a second "their leaves can get closer to original ... just beed better shading and 3d feel"). tables() (oldtrees.py) reads the old ones.
#
# A broadleaf's and a cherry's crown is the old one itself, leaf for leaf and in its own few tones, two or three of them and some of their bunches laid over each other, the far ones first, as the great old cherry of the Blushgrove is made. The dark line round the whole is gone, its pixels given to the leaves beside them. What is new is the light: a leaf is as light as the place of the
# whole crown it lies on is turned to the light, from the upper left; where one bunch goes under the next it is deep, and deepest along the lower right. A birch's crown is higher and airier: bunches of the old birch's own large leaves, each by itself and round. A palm is a star of thick round leaves seen from above, what it bears hanging under them. Every one is seen from high up, so that its
# crown is a round cushion that hides the top of its trunk (stems.py), whose roots run out toward us.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/oldleaf_trees.py out.png [oak|amber|birch|gold|cherry|bare|young|palm|pine|youngpine]

import os
import sys

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from scipy import ndimage  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402
from oldtrees import tables  # noqa: E402
import stems as S  # noqa: E402
from crowns import Boughs, board, flowered, spruce  # noqa: E402

F = np.float64


class Mosaic:
    """An old crown's leaves told apart: which leaf each pixel is of, and how much lighter or darker each was than what lay round it."""
    def __init__(s, rgb, on, leaf):
        lum = rgb @ np.array([.3, .59, .11]); tones = sorted({tuple(c) for c in rgb[leaf].astype(int)}, key=lambda c: np.dot(c, (.3, .59, .11))); s.H, s.W = on.shape; t = np.full(on.shape, -1)
        for k, c in enumerate(tones): t[(rgb.astype(int) == c).all(-1) & leaf] = k
        s.many = len(tones); out = ~leaf; near = ndimage.binary_dilation(out, iterations=2); rim = leaf & (t <= 0) & near
        # the line round it goes to the leaves it went round: each of its pixels to the leaf nearest it, one that is no line
        good = leaf & ~rim; ij = ndimage.distance_transform_edt(~good, return_distances=False, return_indices=True); t2 = np.where(rim, t[ij[0], ij[1]], t); t2[~leaf] = -1; s.t = t2.astype(F); s.leaf = leaf
        # (Lone pixels of light outside it are sky seen through, and no leaves.)
        lab = np.zeros(on.shape, int); n = 0
        for k in range(s.many):
            l, m = ndimage.label(t2 == k)
            for q in range(1, m + 1):
                P = np.argwhere(l == q); parts = max(1, int(round(len(P) / 11.0)))
                if parts == 1: n += 1; lab[P[:, 0], P[:, 1]] = n; continue
                # a patch of one tone is several leaves side by side: parted along the slant they lie at
                C = P[np.linspace(0, len(P) - 1, parts).astype(int)].astype(F); S = np.array([[1.0, .35], [.35, 1.0]])
                for _ in range(8):
                    d = P[:, None].astype(F) - C[None]; g = np.einsum('abi,ij,abj->ab', d, S, d).argmin(1)
                    for w in range(parts):
                        if (g == w).any(): C[w] = P[g == w].mean(0)
                for w in range(parts):
                    if (g == w).any(): n += 1; q_ = P[g == w]; lab[q_[:, 0], q_[:, 1]] = n
        s.lab, s.n = lab, n; w = ndimage.gaussian_filter(leaf.astype(F), 2.6); base = ndimage.gaussian_filter(np.where(leaf, s.t, 0), 2.6) / np.maximum(w, 1e-3); ids = np.arange(1, n + 1); s.mid = np.array(ndimage.center_of_mass(leaf, lab, ids)); s.size = np.bincount(lab.ravel(), minlength=n + 1)[1:]; s.own = ndimage.mean(s.t - base, lab, ids) * np.where(s.size < 3, .55, 1.0); s.px = [np.argwhere(lab == k) for k in ids]


class Whole(Mosaic):
    """An old crown as it is: each leaf's tone (0 the deepest), which bunch it is in, and where the whole has its middle. Single flowers on it are taken off it: they are set on the new crown afresh."""
    def __init__(s, rgb, on, leaf, at, tones):
        T = np.asarray(tones, F); lum = T @ np.array([.3, .59, .11]); L = rgb @ np.array([.3, .59, .11]); flower = leaf & ((rgb[..., 0] > 235) & (rgb[..., 2] < 140)); near = ndimage.binary_dilation(flower, structure=ndimage.generate_binary_structure(2, 1)) & leaf; rgb = rgb.copy()
        if near.any(): ij = ndimage.distance_transform_edt(near | ~leaf, return_distances=False, return_indices=True); rgb[near] = rgb[ij[0], ij[1]][near]
        super().__init__(rgb, on, leaf); ids = np.arange(1, s.n + 1); level = np.abs((rgb @ np.array([.3, .59, .11]))[..., None] - lum).argmin(-1).astype(F); rim = s.t != np.where(leaf, s.t, 0); s.tone = ndimage.median(level, s.lab, ids); s.at = at; d = s.mid[:, None] - np.array([a[:2] for a in at], F)[None]; R = np.array([a[2:4] for a in at], F); q = np.hypot(d[..., 1] / R[None, :, 0], d[..., 0] / R[None, :, 1]); s.of = np.where(q < 1, np.arange(len(at))[None] + 100, -q * 10).argmax(1); ys, xs = np.nonzero(leaf); s.cy, s.cx = (ys.min() + ys.max()) / 2, (xs.min() + xs.max()) / 2


def read(table, k=0, name="trees.txt"): _, rgb, on, leaf = tables(name)[table][k]; return Mosaic(rgb, on, leaf)


class Crown:
    """Bunches of old leaves laid from the far to the near. Places are pixels from the middle of the tree's foot, across and up."""
    def __init__(s, wide=84, high=96, foot=12):
        s.W, s.H, s.ox, s.oy = wide, high, wide // 2, high - foot; s.on = np.zeros((high, wide), bool); s.t = np.zeros((high, wide), F); s.yy, s.xx = np.mgrid[0:high, 0:wide]; s.X, s.Y = s.xx - s.ox + .5, s.oy - s.yy - .5; s.part = np.full((high, wide), -1)

    def bunch(s, mosaic, x, y, rx, ry, at=None, seed=0, light=0., soft=2.3, own=.85, deep=1.7, n=0, flip=None, base=3.6, hearts=None, whole=np.array([-.52, .66, .54])):
        """
        The leaves that lie within so much of a place in the old crown, laid about a place in this one. `at`: that place in the old crown (row, column), or the heart of one of its own bunches (`hearts`), from which its leaves run out to every side, or anywhere with leaves all round it; `flip`: turned over from left to right (a leaf of one tone has no side to the light).
        """
        m = mosaic; flip = h(seed, n, 71) < .5 if flip is None else flip
        if at is None and hearts: at = hearts[int(h(seed, n, 72) * len(hearts)) % len(hearts)][:2]; at = (at[0] + 1.6 * (h(seed, n, 73) - .5), at[1] + 1.6 * (h(seed, n, 74) - .5))
        if at is None:
            full = ndimage.distance_transform_edt(m.leaf); ok = np.argwhere(full > min(rx, ry) * .80); at = ok[int(h(seed, n, 72) * len(ok)) % len(ok)]
        d = (m.mid - np.asarray(at, F)) * np.array([1, -1 if flip else 1]); q = np.hypot(d[:, 1] / rx, d[:, 0] / ry); take = np.nonzero(q < 1)[0]; M = np.zeros_like(s.on); T = np.zeros_like(s.t)
        cy, cx = s.oy - .5 - y, s.ox - .5 + x
        for k in take:
            P = m.px[k] - np.asarray(at); a = np.round(P[:, 0] + cy).astype(int); b = np.round((-P[:, 1] if flip else P[:, 1]) + cx).astype(int); ok = (a >= 0) & (a < s.H) & (b >= 0) & (b < s.W); nx, ny = d[k, 1] / rx, -d[k, 0] / ry; nz = np.sqrt(max(0., 1 - min(1., nx * nx + ny * ny))); lit = whole[0] * nx + whole[1] * ny + whole[2] * nz
            M[a[ok], b[ok]] = True; T[a[ok], b[ok]] = base + light + soft * (lit - .34) + own * np.clip(m.own[k], -1.7, 1.7)
        M |= ndimage.binary_closing(M, iterations=1) & ~M & False
        hole = ndimage.binary_fill_holes(M) & ~M; M |= hole; T[hole] = base + light - 1.6
        # what lies behind it is in its shade close to its edge, more so under it and to its right
        far = ndimage.distance_transform_edt(~M); g = ndimage.distance_transform_edt(~np.roll(M, (2, 1), (0, 1))); w = s.on & ~M; s.t[w] -= (deep * np.clip(1 - (far[w] - 1) / 2.6, 0, 1) + .8 * np.clip(1 - g[w] / 2.2, 0, 1)); s.t[M] = T[M]; s.on |= M; s.part[M] = n


    def lay(s, old, x, y, shift=0., flip=False, n=0, round_=.7, deep=1.35, seam=3.0, rough=.3, only=None, crease=.9):
        """
        An old crown, or some of its bunches (`only`), just as it is: leaf for leaf and tone for tone (`old`: Whole), its middle at a place. `shift`: how many tones all of it is lighter or darker; `round_`: how much a leaf gains or loses by which way its side of the bunch it is in looks. What lies behind it is deep along its edge: so the great old cherry's crown is laid in the Blushgrove.
        """
        M = np.zeros_like(s.on); T = np.zeros_like(s.t); G = np.full(s.on.shape, -1); oy, ox = s.oy - .5 - y, s.ox - .5 + x; sign = -1 if flip else 1; my, mx = (old.cy, old.cx) if only is None or len(only) > 1 else old.at[only[0]][:2]
        for k in range(old.n):
            w = old.of[k]
            if only is not None and w not in only: continue
            cy, cx, rx, ry = old.at[w]; P = old.px[k]; a, b = np.floor(P[:, 0] - my + oy + .501).astype(int), np.floor(sign * (P[:, 1] - mx) + ox + .501).astype(int); ok = (a >= 0) & (a < s.H) & (b >= 0) & (b < s.W); u, v = np.clip(sign * (old.mid[k, 1] - cx) / rx, -1.1, 1.1), np.clip((old.mid[k, 0] - cy) / ry, -1.1, 1.1); M[a[ok], b[ok]] = True; G[a[ok], b[ok]] = w; T[a[ok], b[ok]] = old.tone[k] + shift + round_ * (-.66 * u - .50 * v) + rough * (h(k, n, 751) - .5)
        # (Where one of its bunches goes in under a nearer one it is deep.)
        for w in range(1, len(old.at)):
            if (G == w).any(): d = ndimage.distance_transform_edt(G != w); q = (G >= 0) & (G < w) & (d < 2.6); T[q] -= crease * np.clip(1.3 - d[q] / 2.3, 0, 1)
        hole = ndimage.binary_fill_holes(M) & ~M; M |= hole; T[hole] = .6
        far = ndimage.distance_transform_edt(~M); below = ndimage.distance_transform_edt(~np.roll(M, (2, 1), (0, 1))); w = s.on & ~M; s.t[w] -= deep * np.clip(1 - (far[w] - 1) / seam, 0, 1) + .6 * deep * np.clip(1 - below[w] / 2.6, 0, 1); s.t[M] = T[M]; s.on |= M; s.part[M] = n

    def light(s, wide=1.9, tilt=.30, high=.55):
        """The day on the whole crown, as on a cushion one looks down on: most on its upper left, least where it goes under at its lower right; a leaf at a time, so that no leaf is cut in two."""
        ys, xs = s.Y[s.on], s.X[s.on]; cx, cy = (xs.min() + xs.max()) / 2, (ys.min() + ys.max()) / 2; A, B = (xs.max() - xs.min()) / 2 + 1, (ys.max() - ys.min()) / 2 + 1; lab, m = ndimage.label(np.ones_like(s.on)); flat = np.round(s.t * 8).astype(int) * 64 + s.part; flat[~s.on] = -999
        # (what hangs together in one tone is a leaf)
        seen = np.zeros(s.on.shape, int); n = 0
        for v in np.unique(flat[s.on]): l, m = ndimage.label(flat == v); seen[l > 0] = l[l > 0] + n; n += m
        ids = np.arange(1, n + 1); my = np.array(ndimage.mean(s.Y, seen, ids)); mx = np.array(ndimage.mean(s.X, seen, ids)); u, v = np.clip((mx - cx) / A, -1, 1), np.clip((my - cy) / B, -1, 1); w = np.sqrt(np.clip(1 - u * u - v * v, 0, 1)); lit = -.46 * u + .60 * v + .58 * w; step = wide * (lit - high); s.t[s.on] += np.concatenate([[0], step])[seen[s.on]]


    def edge(s, much=1.0):
        """Its edge: no line, a leaf's tip a step lighter where it looks to the light, and a step deeper where it looks away."""
        up = s.on & ~np.roll(s.on, 1, 0); left = s.on & ~np.roll(s.on, 1, 1); down = s.on & ~np.roll(s.on, -1, 0); right = s.on & ~np.roll(s.on, -1, 1); s.t[up | left] += .55 * much; s.t[down | right] -= .7 * much

    def trim(s):
        """No pixel that stands out by itself from the edge."""
        for _ in range(2): n = sum(np.roll(s.on, d, (0, 1)).astype(int) for d in ((1, 0), (-1, 0), (0, 1), (0, -1))); s.on &= ~(s.on & (n < 2))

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


AMBER = ramp("#4e2530", "#702f2c", "#963f2a", "#bd552a", "#dc7230", "#f0943c", "#fbb750", "#ffd878", "#fff0b4")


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


OLDAT = [(6, 12.5, 8.5, 8), (4.5, 33, 8, 6.5), (9, 26, 9, 8.5), (14.5, 35.5, 9, 7.5), (17, 16, 10, 8.5), (23, 7.5, 9.5, 8), (23.5, 41, 8, 8), (28, 27, 10.5, 9)]
CHERRYAT = [(6.5, 13, 8.5, 8), (4.5, 37, 8, 6.5), (9, 28, 9, 8.5), (17, 40, 9, 7.5), (18, 17, 10, 8.5), (25, 8, 9.5, 8), (26, 43, 8, 8), (29, 28, 10.5, 9)]
CHERRYAT2 = [(10, 16, 8.5, 8), (3, 37, 8, 6.5), (9, 32, 9, 8.5), (16, 42, 9, 7.5), (20, 19, 10, 8.5), (29, 6, 8.5, 7.5), (26, 44, 8, 8), (31, 28, 10.5, 9)]
BIRCHAT = [(5, 14, 8, 7), (5, 35, 8, 6.5), (12, 6, 7, 6), (11, 29, 10.5, 9), (17, 41, 8, 8), (19, 4, 7, 7), (19.5, 16, 10, 9), (24, 29, 9.5, 8), (29, 12, 9, 7), (30, 35, 8.5, 7), (35, 24, 10.5, 7)]
"""Where the bunches of the old trees have their middles: (row, column, half as broad, half as high), the near ones last."""


def old(which):
    if which == "oak": _, rgb, on, leaf = tables()["BroadleafDesignsTable"][0]; return Whole(rgb, on, leaf, OLDAT, ramp("#244634", "#2b553c", "#316343", "#3b7449", "#4c8849", "#5c9e50"))
    if which == "birch": _, rgb, on, leaf = tables()["BirchDesignsTable"][0]; return Whole(rgb, on, leaf, BIRCHAT, ramp("#0a402c", "#0f4a34", "#23674e", "#388d5e", "#44af66", "#6cc47e"))
    _, rgb, on, leaf = tables("blossom.txt")["BlossomDesignsTable"][0 if which == "cherry" else 1]; return Whole(rgb, on, leaf, CHERRYAT if which == "cherry" else CHERRYAT2, ramp("#9c3b66", "#c65a85", "#e282a4", "#f4a9c0", "#fccfda", "#fff2f3"))


LAID = [   # a crown of two old ones and some of their bunches, the far ones first: (which, across, up, turned over, lighter or darker, which of its bunches if not all)
    [(0, -11, 50, False, 0, [7]), (0, 12, 49, True, -.15, [7]), (0, 1, 53, False, .1, [7]), (0, -19, 42, True, 0, [7]), (0, 20, 40, False, -.3, [7]), (0, -19, 32, False, -.1, [7]), (0, 18, 30, True, -.4, [7]), (0, 4, 40, True, -.2), (0, 0, 32, False, .1)],
    [(0, -8, 57, True, 0, [7]), (0, 7, 58, False, .1, [7]), (0, 16, 50, True, -.25, [7]), (0, -16, 49, False, 0, [7]), (0, -19, 38, True, -.1, [7]), (0, 19, 38, False, -.35, [7]), (0, 16, 28, True, -.4, [7]), (1, -3, 44, True, -.2), (0, 1, 33, True, .1)],
    [(0, -14, 46, True, 0, [7]), (0, -3, 49, False, .1, [7]), (0, 9, 49, True, -.05, [7]), (0, 18, 43, False, -.25, [7]), (0, -21, 36, True, -.05, [7]), (0, 22, 34, True, -.4, [7]), (0, -16, 27, False, -.1, [7]), (0, 16, 27, True, -.4, [7]), (0, -5, 36, True, -.1), (1, 6, 35, True, -.2), (0, 0, 31.5, False, .1)],
    [(0, -12, 50, False, 0, [7]), (0, 3, 54, True, .1, [7]), (0, 15, 47, False, -.2, [7]), (0, -20, 40, True, 0, [7]), (0, 19, 37, False, -.3, [7]), (0, 14, 27, True, -.4, [7]), (1, 1, 41, False, -.2), (1, -2, 32, True, .1)],
]
OLDBIRCH = ramp("#134739", "#1b5743", "#26694f", "#388d5e", "#46ad67", "#68c27b", "#94d996", "#c2eeb4")
OLDGOLD = ramp("#56301e", "#75451e", "#996022", "#c08728", "#dfaa35", "#f3c94a", "#fbe074", "#fff0ac")
OLDGREEN = ramp("#1e4039", "#27513f", "#306243", "#3b7449", "#4c8849", "#60a14f", "#7fbb56", "#a6d565")
OLDPINK = ramp("#84305a", "#9f3d69", "#c65a85", "#e282a4", "#f4a9c0", "#fccfda", "#fff2f3", "#ffffff")


LEANS = dict(oak=(1, -1, 0, -3), cherry=(3, -1, -2, -3), birch=(1, -2, 1, 2))   # how far to a side each crown lies over its trunk, which leans


SPRIGS = [   # a young tree's crown, of a few of the old one's bunches
    [(-7, 27, False, 0), (7, 27, True, -.2), (0, 31, False, .1), (-6, 20, True, 0), (7, 20, False, -.3), (0, 22, False, .1)],
    [(-9, 25, True, 0), (9, 25, False, -.2), (-1, 28, True, .1), (-4, 20, False, .1), (6, 19, True, -.2)],
    [(0, 35, False, .1), (-6, 29, True, 0), (6, 28, False, -.2), (-5, 21, False, 0), (5, 21, True, -.3), (0, 24, True, .1)],
    [(-10, 24, False, 0), (10, 25, True, -.2), (2, 29, False, .1), (-5, 20, True, 0), (8, 19, False, -.3), (1, 21, False, .1)],
]


def sprig(k, tones, base=1.0, wide=1.7):
    c = Crown(64, 70, 12); m = old("oak")
    for n, (x, y, flip, shift) in enumerate(SPRIGS[k]): c.lay(m, x + (.5, -1, 0, 1.5)[k], y, base + shift, flip, n, 1.1, 1.7, only=[7])
    c.light(wide); c.edge(.4); c.tidy(); return over(c, tones, stems("young", k))


AIRY = [   # a birch's bunches, each by itself on its bough, a little air between them: (across, up, half as broad, half as high, lighter), the far ones first
    [(-7, 60, 9.0, 7.6, .1), (7, 62, 8.4, 7.2, 0), (-16, 50, 9.0, 7.8, .05), (16, 51, 9.0, 7.6, -.15), (0, 53, 10.0, 8.6, .2), (-19, 38, 8.6, 7.2, 0), (19, 39, 8.6, 7.2, -.3), (-8, 42, 10.2, 8.8, .15), (9, 41, 10.0, 8.6, -.05), (-13, 29, 8.4, 6.8, -.15), (12, 29, 8.4, 6.8, -.35), (0, 31, 9.6, 7.8, 0)],
    [(-4, 60, 9.4, 7.8, .1), (10, 57, 8.8, 7.4, 0), (-15, 53, 8.8, 7.6, .1), (19, 47, 8.4, 7.2, -.2), (2, 50, 10.4, 8.8, .2), (-20, 42, 8.8, 7.4, 0), (-9, 42, 9.6, 8.2, .1), (14, 38, 9.8, 8.2, -.15), (-14, 31, 8.8, 7.0, -.15), (16, 28, 7.6, 6.2, -.4), (2, 32, 10.2, 8.0, 0)],
    [(0, 67, 8.6, 7.4, .15), (-9, 60, 8.8, 7.6, .1), (10, 58, 8.6, 7.4, -.1), (-15, 49, 8.4, 7.2, 0), (15, 47, 8.4, 7.2, -.25), (0, 53, 10.0, 8.6, .2), (-7, 42, 9.6, 8.2, .1), (8, 41, 9.6, 8.2, -.1), (-14, 33, 8.0, 6.8, -.1), (14, 32, 8.0, 6.6, -.35), (0, 31, 9.4, 7.6, 0)],
    [(-9, 58, 9.2, 7.8, .1), (5, 61, 8.8, 7.4, .05), (16, 53, 8.8, 7.4, -.15), (-18, 47, 8.8, 7.6, .05), (-1, 50, 10.4, 8.8, .2), (20, 41, 8.4, 7.2, -.3), (9, 42, 9.8, 8.4, -.05), (-11, 38, 9.8, 8.4, .1), (17, 30, 7.8, 6.4, -.4), (-15, 28, 8.0, 6.4, -.2), (2, 31, 10.0, 7.8, 0)],
]


def airy(k, tones, soft=2.3, own=1.0, deep=2.5, base=3.9, wide=1.5, **q):
    """A birch: its crown high and light, each bunch by itself and lit as something round, of the old birch's large slanted leaves."""
    c = Crown(92, 100, 12); m = read("BirchDesignsTable")
    L = sorted(AIRY[k], key=lambda b: -np.hypot(b[0], (b[1] - 43) * 1.05))                              # (from above the one in the middle is nearest, and lies over those about it)
    for n, (x, y, rx, ry, l) in enumerate(L): c.bunch(m, x + LEANS["birch"][k], y - 2.5, rx, ry, seed=k * 50 + 411, light=l, soft=soft, own=own, deep=deep, n=n, base=base, hearts=[(11, 29), (20, 16), (11, 29), (23, 29)], whole=np.array([-.50, .64, .56]))
    gap = ndimage.binary_fill_holes(c.on) & ~c.on; c.on |= gap; c.t[gap] = .8; c.part[gap] = 98
    c.light(wide, high=.5); c.edge(.6); c.tidy(); return over(c, tones, stems("birch", k))


def laid(k, kind, tones, base=1.0, wide=2.2, round_=1.15, crease=1.5, deep=1.8, **q):
    """A tree whose crown is the old one's, leaf for leaf, laid over itself as the great old cherry's is, with the day on it as on something round."""
    c = Crown(92, 100, 12); parts = [old(kind)] * 2 if kind != "cherry" else [old("cherry"), old("leaning")]
    for n, (w, x, y, flip, shift, *only) in enumerate(LAID[k]): c.lay(parts[w], x + LEANS[kind][k], y, base + shift, flip, n, only=only[0] if only else None, round_=round_, crease=crease, deep=deep, **q)
    gap = ndimage.binary_closing(np.pad(c.on, 4), iterations=3)[4:-4, 4:-4] & ~c.on; c.on |= gap; c.t[gap] = .9; c.part[gap] = 98                          # (no gap one could see the grass through: it is deep in the leaves)
    c.light(wide); c.edge(.4); c.tidy(); c.trim(); return over(c, tones, stems(kind, k))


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


def broadleaf(k=0, tones=None): return laid(k, "oak", OLDGREEN if tones is None else tones)
def slender(k=0, tones=None): return airy(k, OLDBIRCH if tones is None else tones)
def sapling(k=0, tones=None): return sprig(k, OLDGREEN if tones is None else tones)


def blooming(k=0, tones=None):
    return flowered(laid(k, "cherry", OLDPINK if tones is None else tones, base=1.3, wide=2.1), 11, k + 3)


if __name__ == "__main__":
    what = sys.argv[2] if len(sys.argv) > 2 else "oak"; tall, small = pines() if "pine" in what else ((), ())
    sets = dict(oak=lambda: [(broadleaf(k), 13) for k in range(4)], amber=lambda: [(broadleaf(k, AMBER), 13) for k in range(4)], birch=lambda: [(slender(k), 10) for k in range(4)], gold=lambda: [(slender(k, OLDGOLD), 10) for k in range(4)], cherry=lambda: [(blooming(k), 13) for k in range(4)], bare=lambda: [(bare(k), 13) for k in range(4)], young=lambda: [(sapling(k), 7) for k in range(4)],
                palm=lambda: [(fan(0), 12), (fan(0, fruit="date"), 12), (fan(3, fruit="nut"), 12), (fan(2, OLIVE), 12)], pine=lambda: [(t, 10) for t in tall], youngpine=lambda: [(t, 6) for t in small])
    print(board(sets[what](), sys.argv[1]))
