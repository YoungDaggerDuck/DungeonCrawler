# The game's first trees anew, out of their own leaves (1 January 2027; the owner, of the first try (crowns.py): "I think our old leaf art was better For example the before regulat ree ahs some really cool leaves! ... leverage mroe from existing leav structures").
#
# Every leaf here is one of the old trees' own, as it was drawn: a small slanted shape of one flat tone among others. What has changed is what holds them together. The dark line round the whole is gone, its pixels given to the leaves beside them. The leaves are taken in bunches, whole leaves only, and laid over each other from the far to the near; each bunch is round: a leaf is as light as the
# side of the bunch it lies on is turned to the light, from the upper left, give or take what it was lighter or darker than its neighbours in the old picture; between two bunches it is deep, and deepest under the whole crown.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/oldleaf_trees.py out.png [oak|birch|cherry|all]

import os
import sys

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from scipy import ndimage  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402
from oldtrees import tables  # noqa: E402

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


def read(table, k=0, name="ObjectArt.Trees.g.cs"): _, rgb, on, leaf = tables(name)[table][k]; return Mosaic(rgb, on, leaf)


class Crown:
    """Bunches of old leaves laid from the far to the near. Places are pixels from the middle of the tree's foot, across and up."""
    def __init__(s, wide=84, high=96, foot=12):
        s.W, s.H, s.ox, s.oy = wide, high, wide // 2, high - foot; s.on = np.zeros((high, wide), bool); s.t = np.zeros((high, wide), F); s.yy, s.xx = np.mgrid[0:high, 0:wide]; s.X, s.Y = s.xx - s.ox + .5, s.oy - s.yy - .5; s.part = np.full((high, wide), -1)

    def bunch(s, mosaic, x, y, rx, ry, at=None, seed=0, light=0., soft=2.3, own=.85, deep=1.7, n=0, flip=None, base=3.6, hearts=None):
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
            P = m.px[k] - np.asarray(at); a = np.round(P[:, 0] + cy).astype(int); b = np.round((-P[:, 1] if flip else P[:, 1]) + cx).astype(int); ok = (a >= 0) & (a < s.H) & (b >= 0) & (b < s.W); nx, ny = d[k, 1] / rx, -d[k, 0] / ry; nz = np.sqrt(max(0., 1 - min(1., nx * nx + ny * ny))); lit = -.52 * nx + .66 * ny + .54 * nz
            M[a[ok], b[ok]] = True; T[a[ok], b[ok]] = base + light + soft * (lit - .34) + own * np.clip(m.own[k], -1.7, 1.7)
        M |= ndimage.binary_closing(M, iterations=1) & ~M & False
        hole = ndimage.binary_fill_holes(M) & ~M; M |= hole; T[hole] = base + light - 1.6
        # what lies behind it is in its shade close to its edge, more so under it and to its right
        far = ndimage.distance_transform_edt(~M); g = ndimage.distance_transform_edt(~np.roll(M, (2, 1), (0, 1))); w = s.on & ~M; s.t[w] -= (deep * np.clip(1 - (far[w] - 1) / 2.6, 0, 1) + .8 * np.clip(1 - g[w] / 2.2, 0, 1)); s.t[M] = T[M]; s.on |= M; s.part[M] = n

    def whole(s, mosaic, clumps, foot, soft=2.3, own=.85, deep=1.7, base=3.6):
        """
        An old crown just as it was, leaf for leaf, parted into the bunches one sees in it: (row, column, half as broad, half as high, lighter) from the far to the near. `foot`: where in the old picture the middle of the trunk's foot lies.
        """
        m = mosaic; C = np.array([c[:2] for c in clumps], F); R = np.array([c[2:4] for c in clumps], F); L = np.array([c[4] for c in clumps], F); d = m.mid[:, None] - C[None]; q = np.hypot(d[..., 1] / R[None, :, 0], d[..., 0] / R[None, :, 1]); order = np.arange(len(clumps)); near = np.where(q < 1, order[None] + 100, -q * 10); g = near.argmax(1); n = len(clumps)
        oy, ox = s.oy - foot[0], s.ox - foot[1]; part = np.full_like(s.part, -1); T = np.zeros_like(s.t)
        for k in range(m.n):
            P = m.px[k]; a, b = P[:, 0] + oy, P[:, 1] + ox; ok = (a >= 0) & (a < s.H) & (b >= 0) & (b < s.W); w = g[k]; nx, ny = d[k, w, 1] / R[w, 0], -d[k, w, 0] / R[w, 1]; r = np.hypot(nx, ny); nx, ny = (nx / max(1, r), ny / max(1, r)); nz = np.sqrt(max(0., 1 - min(1., nx * nx + ny * ny))); lit = -.52 * nx + .66 * ny + .54 * nz; T[a[ok], b[ok]] = base + L[w] + soft * (lit - .34) + own * np.clip(m.own[k], -1.7, 1.7); part[a[ok], b[ok]] = w
        for w in range(n):
            M = part >= w if w else part >= 0
            M = part == w
            if not M.any(): continue
            far = ndimage.distance_transform_edt(~M); under = ndimage.distance_transform_edt(~np.roll(M, (2, 1), (0, 1))); q_ = (part >= 0) & (part < w); T[q_] -= (deep * np.clip(1 - (far[q_] - 1) / 2.6, 0, 1) + .8 * np.clip(1 - under[q_] / 2.2, 0, 1))
        M = part >= 0; s.t[M] = T[M]; s.on |= M; s.part[M] = part[M]

    def under(s, low, high, much=1.6, cap=.35, side=.5, wide=24):
        """The whole of it: lighter toward its top and the light, deep along its underside."""
        f = np.clip((s.Y - low) / (high - low), 0, 1); s.t -= s.on * (much * (1 - np.clip(f / .42, 0, 1)) ** 1.4 - cap * np.clip((f - .6) / .4, 0, 1) + side * np.clip(s.X / wide, -.4, 1))

    def edge(s, much=1.0):
        """Its edge: no line, a leaf's tip a step lighter where it looks to the light, and a step deeper where it looks away."""
        up = s.on & ~np.roll(s.on, 1, 0); left = s.on & ~np.roll(s.on, 1, 1); down = s.on & ~np.roll(s.on, -1, 0); right = s.on & ~np.roll(s.on, -1, 1); s.t[up | left] += .55 * much; s.t[down | right] -= .7 * much

    def tidy(s):
        for _ in range(2):
            n = sum(np.roll(s.on, d, (0, 1)).astype(int) for d in ((1, 0), (-1, 0), (0, 1), (0, -1))); s.on &= ~(s.on & (n < 1)); hole = ~s.on & (n > 2); s.on |= hole; s.t[hole] = 1.5


from crowns import WOOD, WHITE, CHERRYWOOD, birchbark, trunk, whole as stand, board, OAK  # noqa: E402
from solid import join, limb, limbs  # noqa: E402

GREEN = ramp("#1f433e", "#285141", "#316145", "#3b7449", "#4a874a", "#5d9f50", "#7ab854", "#9ecd5e", "#c6e376")
"""The old tree's own greens (#2b553c to #5c9e50 lie in its middle), carried on into the light and into the shade."""
OLD = [(6, 13, 8.5, 8, .05), (4, 33, 8, 6.5, .1), (8, 26, 9, 8.5, .2), (14.5, 35, 9, 7.5, 0), (17, 16, 10, 8.5, .15), (22, 7.5, 9.5, 8, 0), (22.5, 41, 8, 8, -.15), (27, 27, 10.5, 9, .1)]
"""The bunches one sees in the old tree, the far ones first."""
HEARTS = [(27, 27), (27, 27), (22, 8.5), (17, 16), (9, 26), (15, 35), (22, 40)]
BIRCHHEARTS = [(11, 29), (20, 16), (24, 29), (20, 16), (11, 29), (17, 39), (28, 15)]


def oakwood(seed, tones=WOOD):
    b = 1 if h(1, 9, seed) < .5 else -1; l = 1.4 + 1.6 * h(2, 9, seed); w = 2.0 * (h(3, 9, seed) - .5)
    def f(x, y, z):
        p = (x, y, z); up = limbs(p, [(-b * .8, 0, -1, 4.8), (-b * .2, 0, 5, 3.7), (b * l, 0, 12, 3.1), (b * (l + .6), 0, 18, 3.2)], 2.2); arms = join(limbs(p, [(b * l, 0, 13, 2.6), (b * l - b * 6.5, 1.5, 19 + w, 2.1), (b * l - b * 12, 2, 28, 1.5)], 1.5), limbs(p, [(b * (l + .5), 0, 16, 2.7), (b * (l + 6), 1, 22 - w, 2.0), (b * (l + 11), 1, 30, 1.5)], 1.5), .8)
        feet = np.minimum(np.minimum(limb(p, (-2, .6, 3, 2.5), (-9, 2.6, -1, 1.2)), limb(p, (2, .6, 3, 2.5), (9, 2.0, -1, 1.2))), np.minimum(limb(p, (-.8, 1.6, 2.4, 2.3), (-4.2, 6.4, -1, 1.2)), limb(p, (1, 1.6, 2.4, 2.3), (4.4, 5.6, -1, 1.2))))
        return join(join(up, arms, 2.0), feet, 2.4)
    return trunk(f, tones)


SHAPES = [   # the far ones first: (across, up, half as broad, half as high, lighter or darker)
    None,
    [(-9, 49, 10.5, 8.6, .1), (9.5, 48.5, 10.5, 8.6, -.1), (.5, 54, 10.5, 8.0, .25), (-18, 39.5, 10, 8.8, .1), (18.5, 39, 10, 8.8, -.15), (-2, 44, 11.5, 9.6, .25), (10, 38, 10, 9.0, 0), (-11, 32, 10.5, 8.4, 0), (17, 30, 8.6, 7.2, -.25), (4, 29.5, 10.5, 8.0, -.1)],
    [(-6, 55, 9.5, 8.2, .15), (8, 54, 9.6, 8.2, 0), (1, 59.5, 9, 7.2, .25), (-14, 46, 9.6, 8.6, .1), (14.5, 45, 9.6, 8.6, -.1), (1, 48.5, 10.8, 9.2, .25), (-16, 36, 9, 8.0, 0), (16, 35, 9, 8.0, -.2), (-5, 38, 10.6, 9.0, .1), (7.5, 37, 10.2, 8.8, 0), (-1, 29.5, 10.4, 7.6, -.1)],
    [(-13, 45, 10.6, 8.4, .1), (1, 49, 11, 8.2, .25), (14, 44.5, 10.6, 8.4, -.1), (-22, 36.5, 9.6, 8.0, .1), (22.5, 36, 9.4, 7.8, -.2), (-7, 39.5, 11.6, 9.2, .2), (8.5, 38.5, 11.4, 9.0, 0), (-14, 30, 10.4, 7.8, 0), (0, 30, 10.6, 8.0, 0), (14.5, 29.5, 10.2, 7.6, -.2)],
]


def oak(k=0, tones=GREEN, wood=WOOD, soft=1.95, own=1.28, deep=1.9, base=3.98, much=1.15):
    """The broadleaf. The first is the old tree itself, leaf for leaf; the others its leaves in other bunches."""
    m = read("BroadleafDesignsTable"); c = Crown()
    if SHAPES[k] is None: c.whole(m, OLD, (54, 25), soft, own, deep, base)
    else:
        for n, (x, y, rx, ry, l) in enumerate(SHAPES[k]): c.bunch(m, x + 1.2 * (h(n, 1, k) - .5), y + 1.2 * (h(n, 2, k) - .5), rx + .6, ry + .6, seed=k * 50 + 7, light=l, soft=soft, own=own, deep=deep, n=n, base=base, hearts=HEARTS)
    ys = c.Y[c.on]; c.under(ys.min(), ys.max(), much, .35, .34); c.edge(); c.tidy(); return stand(c, tones, oakwood(k))


BIRCHGREEN = ramp("#164440", "#1d5547", "#27694f", "#338058", "#42995f", "#58b26a", "#7bc97a", "#a6de8f", "#d2f0ac")
GOLDEN = ramp("#5a3220", "#7c4620", "#a06222", "#c28428", "#dea432", "#f0c044", "#fad660", "#fee994", "#fff8ca")
BLOSSOM = ramp("#7c2c50", "#9c3b66", "#bd527d", "#d86f97", "#e98fae", "#f4adc3", "#fbcbd8", "#fee5eb", "#ffffff")
OLDBIRCH = [(5, 14, 8, 7, .05), (5, 35, 8, 6.5, -.1), (12, 6, 7, 6, .05), (11, 29, 10.5, 9, .2), (17, 41, 8, 8, -.15), (19, 4, 7, 7, 0), (19, 16, 10, 9, .15), (24, 29, 9.5, 8, .05), (29, 12, 9, 7, 0), (30, 35, 8.5, 7, -.2), (35, 24, 10.5, 7, 0)]
BIRCHES = [
    None,
    [(1, 64, 7.8, 6.8, .25), (-6.5, 58, 8.4, 7.2, .15), (7.5, 57, 8.4, 7.2, 0), (0, 53, 9.2, 7.8, .2), (-12.5, 48, 8.6, 7.6, .1), (13, 47, 8.6, 7.6, -.1), (-3, 44, 9.6, 8.2, .1), (8, 40, 9.0, 7.8, -.05), (-14, 37.5, 8.4, 7.0, 0), (-3, 33.5, 9.4, 7.2, 0), (12, 32, 7.8, 6.4, -.2)],
    [(-3, 60, 8.6, 7.4, .2), (6, 57, 8.2, 7.2, .05), (-10, 52, 8.8, 7.6, .1), (11, 50, 8.6, 7.6, -.05), (0, 50, 9.8, 8.2, .2), (-16, 43, 8.0, 7.0, .05), (16, 41, 8.0, 7.0, -.15), (-6, 41, 9.8, 8.2, .1), (6, 39, 9.6, 8.0, 0), (-12, 33, 8.4, 6.8, -.05), (1, 31.5, 9.0, 6.8, -.05)],
    [(0, 66, 7.2, 6.6, .25), (-5, 60, 7.8, 6.8, .15), (6, 59, 7.6, 6.8, 0), (0, 55, 8.8, 7.4, .2), (-9, 50, 8.2, 7.2, .1), (9.5, 49, 8.2, 7.2, -.1), (-1, 46, 9.2, 7.8, .1), (-11, 40.5, 8.4, 7.2, .05), (10.5, 39.5, 8.4, 7.2, -.15), (0, 37, 9.6, 7.6, 0), (-4, 31, 8.0, 6.0, -.05)],
]


def birchwood(seed, tones=WHITE):
    b = 1 if seed % 2 else -1
    def f(x, y, z):
        p = (x, y, z); up = limbs(p, [(-b * 1.2, 0, -1, 3.0), (-b * .6, 0, 6, 2.5), (b * .8, 0, 16, 2.2), (b * .2, 0, 30, 1.9)], 1.6); arms = np.minimum(limbs(p, [(b * .7, 0, 15, 1.6), (-b * 5, 1, 24, 1.3), (-b * 9, 1, 32, 1.1)], 1.2), limb(p, (b * .5, 0, 20, 1.5), (b * 7, 1, 31, 1.1)))
        feet = np.minimum(np.minimum(limb(p, (-1.4, .6, 2, 1.6), (-6, 2.4, -1, .9)), limb(p, (1.2, .6, 2, 1.6), (6, 2, -1, .9))), limb(p, (0, 1.4, 1.6, 1.6), (b * 1.6, 5, -1, .9)))
        return join(join(up, arms, 1.2), feet, 2.0)
    return trunk(f, tones, dress=birchbark)


def birch(k=0, tones=BIRCHGREEN, soft=2.0, own=1.18, deep=1.9, base=3.98, much=1.1):
    """The birch, the same way: the first is the old one leaf for leaf."""
    m = read("BirchDesignsTable"); c = Crown(84, 100, 12)
    if BIRCHES[k] is None: c.whole(m, OLDBIRCH, (56, 24), soft, own, deep, base)
    else:
        for n, (x, y, rx, ry, l) in enumerate(BIRCHES[k]): c.bunch(m, x + 1.2 * (h(n, 1, k + 30) - .5), y + 1.2 * (h(n, 2, k + 30) - .5), rx + .6, ry + .6, seed=k * 50 + 307, light=l, soft=soft, own=own, deep=deep, n=n, base=base, hearts=BIRCHHEARTS)
    ys = c.Y[c.on]; c.under(ys.min(), ys.max(), much, .35, .34); c.edge(); c.tidy(); return stand(c, tones, birchwood(k))


PALM = ramp("#1c443a", "#22543d", "#2e683f", "#438043", "#639c46", "#8cb844", "#b4d04e", "#d8e872")
PALMBARK = ramp("#42262a", "#5f3836", "#7d4c3e", "#a06844", "#c48c48", "#deb064", "#f2d898")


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


PADS = [   # the heart of the crown is (0, 0): (by way of, to, half as broad, lighter or darker), the far ones first
    [((-10, 10), (-20, 9), 6.4, -1.0), ((10, 10), (19, 9.5), 6.4, -1.3), ((0, 9), (0, 19), 8.2, .25), ((-14, 9), (-25, -6), 9.0, .45), ((14, 9), (25, -5), 9.0, .05), ((-9, -3), (-15, -23), 7.8, -.45), ((9, -3), (15.5, -22), 7.8, -.85)],
    [((-4, 11), (-11, 18), 7.2, -.35), ((6, 11), (12, 17), 7.2, -.8), ((-14, 10), (-26, 2), 8.0, .35), ((14, 10), (26, 2), 8.0, -.25), ((-12, 1), (-21, -17), 8.2, .15), ((12, 1), (21, -17), 8.2, -.45), ((-2, -2), (-3, -20), 7.6, .2)],
    [((-9, 12), (-18, 13), 7.0, -.7), ((3, 11), (7, 19), 8.0, .15), ((13, 10), (24, 8), 7.2, -.8), ((-15, 8), (-26, -5), 8.8, .45), ((14, 5), (24, -10), 8.6, -.15), ((-10, -2), (-17, -22), 8.0, -.1), ((6, -2), (9, -22), 7.8, -.35)],
    [((-5, 12), (-12, 17), 7.0, -.7), ((8, 12), (17, 15), 7.0, -.9), ((-14, 11), (-27, 4), 7.6, .2), ((14, 10), (27, 1), 7.6, -.3), ((1, 10), (4, 18), 7.6, .2), ((-13, 3), (-22, -15), 8.0, .2), ((13, 3), (23, -16), 8.0, -.35)],
    [((-11, 11), (-22, 11), 7.0, -.6), ((-1, 11), (-5, 19.5), 8.0, .2), ((11, 11), (19, 13), 7.0, -1.0), ((-14, 5), (-25, -11), 8.8, .4), ((15, 7), (26, -4), 8.8, -.05), ((-5, -2), (-8, -23), 7.8, -.05), ((10, -2), (16, -21), 8.0, -.6)],
]


TORN = [   # the same for the palm whose leaves are longer, pointed and torn
    [((-3, 12), (-8, 17), 6.0, -1.3), ((9, 14), (20, 14), 5.6, -1.0), ((-13, 12), (-28, 2), 5.6, -1.2), ((14, 9), (28, -3), 5.6, -1.5), ((4, 14), (13, 18), 5.6, .2), ((-10, 14), (-23, 9), 6.4, .1), ((-13, 7), (-24, -13), 6.0, -.5), ((13, 6), (25, -14), 6.2, .05), ((-9, -3), (-15, -25), 6.2, -.6), ((7, 2), (13, -25), 6.8, .1)],
    [((5, 12), (9, 17), 6.0, -1.1), ((-8, 14), (-19, 15), 5.6, -.7), ((13, 12), (28, 3), 5.6, -1.4), ((-14, 9), (-28, -2), 6.2, -.2), ((-4, 14), (-9, 19), 5.8, .2), ((11, 14), (22, 10), 6.2, -.3), ((-12, 5), (-22, -16), 6.6, .2), ((13, 5), (24, -15), 6.2, -.5), ((9, -3), (15, -25), 6.2, -.7), ((-4, 1), (-7, -25), 6.6, .1)],
]
OLIVE = ramp("#28422a", "#35562a", "#466e2c", "#5c8530", "#7a9c34", "#a0b43c", "#c4c850", "#e4e27a")


def scales(b): 
    """A palm's bark as the old ones have it: the stubs of its old leaves in rows, each row's between the last one's, light on the upper edge of each and dark under it."""
    def dress(x, y, z, n):
        mid = np.interp(z, [-1, 5, 14, 25, 40], [-b * 2.6, -b * 2.3, -b * 1.0, b * 1.2, b * 3]); row = np.floor(z / 3.0); u = (x - mid) / 3.0 + .5 * np.mod(row, 2); f, g = u - np.floor(u), z / 3.0 - row; return np.where((g > .60) & (np.abs(f - .5) < .36), 1.5, np.where(g < .36, -.8 - .5 * (np.abs(f - .5) > .3), np.where(np.abs(f - .5) > .40, -.7, .1)))
    return dress


def palmstem(b, tall):
    """A stem that bends a little as it goes up, thick at its foot."""
    f = lambda x, y, z: join(limbs((x, y, z), [(-b * 2.6, 0, -1, 5.4), (-b * 2.4, 0, 4, 5.0), (-b * 1.8, 0, 9, 3.9), (-b * .6, 0, 17, 3.3), (b * 1.2, 0, 26, 2.9), (b * 2.6, 0, tall + 2, 2.9)], 2.0), np.minimum(np.minimum(limb((x, y, z), (-b * 2.6 - 2.2, .6, 1, 2.0), (-b * 2.6 - 6.6, 2.2, -1, 1.0)), limb((x, y, z), (-b * 2.6 + 2.2, .6, 1, 2.0), (-b * 2.6 + 6.6, 2, -1, 1.0))), limb((x, y, z), (-b * 2.6, 1.4, 1, 2.2), (-b * 2.2, 6.0, -1, 1.0))), 1.8)
    return trunk(f, PALMBARK, high=tall + 8, dress=scales(b))


def palm(k=0, tones=None, tall=32, fruit=None, torn=False):
    """The palm with its thick leaves: round, or torn. `fruit`: 'nut' or 'date'."""
    c = Crown(92, 96, 12); b = 1 if k % 2 else -1; hx, hy = b * 2.6, tall + 5.0; L = (TORN if torn else PADS)[k % (2 if torn else 5)]; front = len(L) - 2
    for n, (m, e, w, l) in enumerate(L): pad(c, [(hx, hy), (hx + m[0], hy + m[1]), (hx + e[0], hy + e[1])], w, l, k * 9 + 3, n, torn=torn)
    c.edge(.5); c.tidy(); s = stand(c, tones if tones is not None else OLIVE if torn else PALM, palmstem(b, tall))
    if fruit: hang(c, s, hx, hy, fruit, k, front)
    return s


def hang(c, s, hx, hy, what, k, front):
    """What hangs by the stem, under the far leaves and behind the near ones."""
    free = c.part < (front if what == "nut" else 99); N = ramp("#3e2426", "#66392c", "#8e583a", "#b88250", "#e0b078") if what == "nut" else ramp("#8c4a26", "#bd772a", "#dfa538", "#f3ca56", "#fce898")
    if what == "nut":
        for x, y in ((-4.4, -5.6), (4.2, -6.2), (0, -8.2)):
            X, Y = c.X - hx - x, c.Y - hy - y; m = (np.hypot(X, Y) < 3.1) & free; near = (np.hypot(X - .6, Y + .8) < 4.0) & s.on & ~m & free; s.rgb[near] = np.asarray(s.rgb, F)[near] * .74; l = 2.1 - 1.3 * X / 3 + 1.5 * Y / 3; s.rgb[m] = np.asarray(N, F)[np.clip(np.round(l), 0, 4).astype(int)][m]; s.on |= m
        return
    Y0 = s.oy - (hy - 2); cx = s.ox + hx                                                                    # a broom of yellow strands, each with its dates along it
    for y in range(0, 17):
        half = 1.4 + 4.6 * np.sin(min(1, y / 12.0) * 1.57)
        for x in range(int(np.floor(cx - half)), int(np.ceil(cx + half))):
            d = x + .5 - cx; long = 14.6 - 1.2 * (np.abs(d) > 3.4) + 1.9 * (h(int(x), 3, k) - .5)
            if y > long: continue
            a, b_ = int(Y0) + y, x; strand = (x + (y // 5) * (1 if d > 0 else -1)) % 2; t = 3.0 + .8 * strand - .95 * np.clip(d / 5, -1, 1) - 1.7 * max(0, 1 - y / 4.5) - .9 * (y / 16) ** 2 + .7 * (h(x, y // 2, k + 5) - .5)
            if free[a, b_]: s.on[a, b_] = True; s.rgb[a, b_] = np.asarray(N, F)[int(np.clip(round(t), 0, 4))]


PINK = ramp("#7a2c52", "#983a64", "#b94f7c", "#d46c96", "#e78bab", "#f3aac1", "#fac9d6", "#fee4ea", "#ffffff")
CHERRYBARK = ramp("#3a2029", "#552d33", "#74413c", "#96584a", "#b9785c", "#d89e7c", "#f0c6a2")
CHERRIES = [
    None,
    [(9, 53, 10.5, 8.6, .15), (-4, 49, 10.5, 8.8, .1), (19, 45, 9.4, 8.2, -.1), (-15, 42, 10.4, 8.8, .15), (4, 43, 11.0, 9.2, .2), (-25, 33.5, 9.0, 7.6, .1), (20, 36, 9.4, 8.2, -.2), (-9, 33, 10.8, 8.8, .05), (6, 31.5, 11.0, 8.6, .05)],
    [(-10, 47, 10.5, 8.0, .1), (3, 51, 11, 8.2, .25), (15, 46, 10.5, 8.2, -.1), (-22, 39, 9.8, 7.8, .15), (25, 37, 9.2, 7.4, -.2), (-7, 40.5, 11.4, 9.0, .2), (10, 39, 11.2, 8.8, 0), (-27, 29.5, 7.4, 6.4, 0), (-14, 31, 10.4, 8.0, 0), (1, 30.5, 10.6, 8.0, 0), (17, 30, 10.0, 7.6, -.2)],
    [(-2, 58, 9.6, 8.0, .25), (-11, 51, 9.8, 8.4, .15), (9, 51.5, 9.8, 8.4, 0), (-1, 47, 11, 9.2, .2), (-18, 41, 9.4, 8.2, .05), (17, 41.5, 9.4, 8.2, -.15), (-8, 37, 10.8, 9.0, .1), (7.5, 37, 10.8, 9.0, -.05), (-17, 31, 8.4, 6.8, -.05), (15, 31, 8.6, 6.8, -.2), (-1, 29, 9.6, 7.2, -.05)],
]


def cherrywood(k):
    """A cherry's trunk: short and crooked, parted low into boughs that go off to both sides, its bark banded across."""
    b = 1 if k % 2 else -1; w = 2.4 * (h(k, 3, 91) - .5)
    def f(x, y, z):
        p = (x, y, z); up = limbs(p, [(b * .6, 0, -1, 4.6), (b * 1.6, 0, 5, 3.6), (-b * .8, 0, 11, 3.2), (-b * .4, 0, 15, 3.1)], 2.2); arms = join(limbs(p, [(-b * .6, 0, 12, 2.7), (-b * 5.5, 1.2, 18, 2.3), (-b * 8.0, 1.5, 22, 2.0), (-b * (13 + w), 2, 29, 1.5)], 1.6), limbs(p, [(-b * .4, 0, 14, 2.9), (b * 3.6, .8, 20, 2.4), (b * 5.0, 1, 25, 2.1), (b * (10 - w), 1, 32, 1.5)], 1.6), .8)
        feet = np.minimum(np.minimum(limb(p, (-1.8, .6, 3, 2.3), (-8.6, 2.6, -1, 1.1)), limb(p, (2, .6, 3, 2.3), (8.8, 2.0, -1, 1.1))), np.minimum(limb(p, (-.8, 1.6, 2.4, 2.1), (-3.8, 6.2, -1, 1.1)), limb(p, (1, 1.6, 2.4, 2.1), (4.4, 5.4, -1, 1.1))))
        return join(join(up, arms, 2.0), feet, 2.2)
    return trunk(f, CHERRYBARK, dress=lambda x, y, z, n: np.where((np.mod(z + .9 * np.sin(x * .9), 3.4) < .9) & (np.sin(x * 1.3 + np.floor(z / 3.4) * 2.1) > -.1), -1.0, .15) + .35 * np.sin(z * .9 + x))


def cherry(k=0, tones=PINK, soft=1.95, own=1.25, deep=1.8, base=4.2, much=1.35):
    """The cherry in bloom, on the same leaves as before: the first is the one there was, petal for petal."""
    from crowns import flowered
    m = read("BroadleafDesignsTable"); c = Crown(92, 96, 12)
    if CHERRIES[k] is None: c.whole(m, OLD, (54, 25), soft, own, deep, base)
    else:
        for n, (x, y, rx, ry, l) in enumerate(CHERRIES[k]): c.bunch(m, x + 1.2 * (h(n, 1, k + 60) - .5), y + 1.2 * (h(n, 2, k + 60) - .5), rx + .6, ry + .6, seed=k * 50 + 607, light=l, soft=soft, own=own, deep=deep, n=n, base=base, hearts=HEARTS)
    ys = c.Y[c.on]; c.under(ys.min(), ys.max(), much, .35, .34); c.edge(); c.tidy(); return flowered(stand(c, tones, cherrywood(k)), 10, k + 3)


def relit(k=2, tones=OLIVE, foot=(63, 28), flip=False, fruit=None, soft=1.9, high=4.5, table="PalmDesignsTable", name="ObjectArt.Trees.g.cs"):
    """An old palm leaf for leaf: its line gone, given to the leaves it went round, and each leaf lit from the upper left by the way the old tones rise and fall on it."""
    _, rgb, on, leaf = tables(name)[table][k]; leaf = on & (rgb[..., 1] >= rgb[..., 0] - 10) & (rgb[..., 1] > rgb[..., 2] + 12) & ndimage.binary_dilation(leaf, iterations=6); m = Mosaic(rgb, on, leaf) if not flip else Mosaic(rgb[:, ::-1], on[:, ::-1], leaf[:, ::-1]); leaf = m.leaf; c = Crown(92, 96, 12); H, W = on.shape; foot = foot if not flip else (foot[0], W - 1 - foot[1]); t = m.t.copy(); lo = ndimage.gaussian_filter(np.where(leaf, t, 0), 1.3) / np.maximum(ndimage.gaussian_filter(leaf.astype(F), 1.3), 1e-3)
    gy, gx = np.gradient(lo); slope = np.clip((.62 * gx + .78 * gy) * 1.6, -1, 1)                                              # (light falls on what rises away from it: to the upper left of a leaf's middle the old tones rise to the lower right)
    a, b = np.nonzero(leaf); T = .7 + t / max(1, m.many - 1) * high + soft * slope; i, j = a + c.oy - foot[0], b + c.ox - foot[1]; c.on[i, j] = True; c.t[i, j] = T[a, b]; ys = c.Y[c.on]; c.under(ys.min(), ys.max(), .9, .4, .5); c.edge(.8); c.tidy(); b = 1 if flip else -1; s = stand(c, tones, palmstem(b, 32))
    if fruit: hang(c, s, b * 1.6, 36, fruit, k, 99)
    return s


if __name__ == "__main__":
    what = sys.argv[2] if len(sys.argv) > 2 else "oak"; sets = dict(oak=lambda: [(oak(k), 12) for k in range(4)], birch=lambda: [(birch(k), 9) for k in range(4)], gold=lambda: [(birch(k, GOLDEN), 9) for k in range(4)], cherry=lambda: [(cherry(k), 12) for k in range(4)], palm=lambda: [(palm(0), 12), (palm(0, fruit="date"), 12), (palm(1), 12), (palm(3, fruit="nut"), 12), (palm(3, OLIVE), 12), (palm(2, OLIVE, fruit="nut"), 12), (palm(4, OLIVE), 12)]); print(board(sets[what](), sys.argv[1], apart=72, zoom=6, high=96))
