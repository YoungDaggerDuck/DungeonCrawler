# The game's first trees anew (1 January 2027; the owner: "our original old trees need a rework! They need to match our new no outline more 3d look"). What they were drawn from had a dark line round every leaf mass; these have none.
#
# A crown is a handful of clumps, each a round of leaves that hang over one another from its top outward, as shingles do: every leaf a whole small shape of three tones, pointing the way it grows, as light as the side of the clump it lies on is turned to the light (from the upper left, as all else). Between the clumps it is deep and cool, and under the whole of it deepest;
# its edge is the tips of leaves. A trunk is one skin (solid.py) that parts into boughs and roots.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/crowns.py out.png

import os
import sys

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402
from solid import join, limb, limbs, seen  # noqa: E402

F = np.float64
# A leaf each way it may point (east first, then round by the south), 'b' where the light is on it, 'l' its body, 'm' where it turns under.
LEAF = {
    0: [".bbl.", "blllm", ".mmm."], 1: ["bb...", "blll.", ".lllm", "..mm."], 2: [".bl.", "bllm", "bllm", ".mm."], 3: ["..bb.", ".blll", "blllm", ".mm.."],
    4: [".bbl.", "bbllm", ".mmm."], 5: [".bb..", "bblm.", ".llm.", "..m.."], 6: [".b..", "bbl.", "bllm", ".mm."], 7: ["..bb.", ".bbll", "blllm", ".mm.."],
}
SMALL = {0: [".bl", "blm", ".m."], 1: ["bb.", "bll", ".lm"], 2: ["bl.", "blm", ".m."], 3: [".bb", "bll", "lm."], 4: ["bl.", "blm", ".m."], 5: ["bb.", "blm", ".m."], 6: [".b.", "bll", ".m."], 7: [".bb", "blm", ".m."]}


BIG = {
    0: ["..bbl..", ".bblll.", "bllllmm", ".lmmmm.", "..mm..."], 1: ["bbb....", "bblll..", "bllllm.", ".lllmmm", "..lmmm.", "....mm."], 2: ["..bb..", ".bbll.", "bblllm", "bblllm", ".bllm.", ".llmm.", "..mm.."], 3: ["....bbb", "..bbbll", ".bbllll", "bllllm.", ".llmm..", ".mm...."],
    4: ["..lbb..", ".bbbll.", "bbllllm", ".lllmm.", "..mmm.."], 5: [".bbb...", "bblll..", "bllllm.", ".llllm.", "..lmm..", "...mm.."], 6: ["..bb..", ".bbbl.", ".bblll", "bblllm", "bllllm", ".lmmm.", "..mm.."], 7: ["...bbb.", "..bblll", ".bbllll", ".bllllm", ".lllmm.", "..mm..."],
}


class Crown:
    """Leaves laid from the far to the near. Places are pixels from the middle of the tree's foot, across and up."""
    def __init__(s, wide=84, high=92, foot=12):
        s.W, s.H, s.ox, s.oy = wide, high, wide // 2, high - foot; s.on = np.zeros((high, wide), bool); s.t = np.zeros((high, wide), F); s.yy, s.xx = np.mgrid[0:high, 0:wide]; s.X, s.Y = s.xx - s.ox + .5, s.oy - s.yy - .5; s.part = np.full((high, wide), -1)

    def clump(s, x, y, rx, ry, seed=0, light=0., apart=4.3, leaf=LEAF, deep=.35, soft=1.0, flat=1.0, open_=0.0, n=0):
        """One clump: what lies behind it is dark along its edge; then its leaves, those at its edge first and the one on its top last."""
        d = np.hypot((s.X - x - .6) / (rx + 3.0), (s.Y - y - .6) / (ry + 3.2)); m = (d < 1) & s.on; s.t[m] = np.minimum(s.t[m], deep + 2.4 * np.clip((d[m] - .78) / .22, 0, 1))
        body = np.hypot((s.X - x) / (rx - .6), (s.Y - y) / (ry - .6)) < 1; s.on |= body; s.t[body] = deep; s.part[body] = n
        hx, hy = x - .14 * rx, y + .30 * ry; steps = max(2, int(round((rx + ry) / 2 / 3.0)))
        for k in range(steps, -1, -1):
            f = k / steps; cx, cy = hx * (1 - f) + x * f, hy * (1 - f) + y * f; many = max(1, int(round(6.2832 * f * (rx + ry) / 2 / apart))); turn = h(k, seed, 31)
            for q in range(many):
                a = 6.2832 * (q + turn + .5 * (h(q, k, seed + 7) - .5)) / many; ux, uy = np.cos(a), np.sin(a)
                if open_ and f > .6 and h(q, k, seed + 9) < open_: continue
                px, py = cx + ux * rx * f * .92, cy + uy * ry * f * .92 + (h(q, k, seed + 8) - .5) * .8
                nx, ny = (px - x) / rx, (py - y) / ry; nz = np.sqrt(max(0, 1 - min(1, nx * nx + ny * ny))); lit = -.50 * nx + .78 * ny + .50 * nz; way = np.arctan2(-(uy - .45 * f - .25), ux) if f > 0 else 1.2
                s.put(leaf[int(np.round(way / (np.pi / 4))) % 8], px, py, light + soft * (1.95 * lit - .90) + .45 * (h(q, k, seed + 3) - .5), n)

    def put(s, rows, x, y, light, n=0):
        a0, b0 = int(round(s.oy - y - len(rows) / 2)), int(round(s.ox + x - len(rows[0]) / 2)); M = np.zeros_like(s.on)
        for j, row in enumerate(rows):
            for i, c in enumerate(row):
                if c != "." and 0 <= a0 + j < s.H and 0 <= b0 + i < s.W: M[a0 + j, b0 + i] = True; s.t[a0 + j, b0 + i] = dict(b=4.9, l=3.9, m=2.9)[c] + light
        under = np.zeros_like(M); under[1:] |= M[:-1]; under[:, 1:] |= M[:, :-1]; under &= s.on & ~M; s.t[under] = np.minimum(s.t[under], np.maximum(.8, s.t[under] - 1.1)); s.on |= M; s.part[M] = n

    def under(s, low, high, much=1.6, cap=.35, side=.5, wide=24):
        """The whole of it: lighter toward its top and the light, deep along its underside."""
        f = np.clip((s.Y - low) / (high - low), 0, 1); s.t -= s.on * (much * (1 - np.clip(f / .42, 0, 1)) ** 1.5 - cap * np.clip((f - .6) / .4, 0, 1) + side * np.clip(s.X / wide, -.4, 1))

    def tidy(s):
        """No pixel by itself."""
        for _ in range(2):
            n = sum(np.roll(s.on, d, (0, 1)).astype(int) for d in ((1, 0), (-1, 0), (0, 1), (0, -1))); s.on &= ~(s.on & (n < 2)); hole = ~s.on & (n > 2); s.on |= hole; s.t[hole] = 1.2


def bark(x, y, z, n): return .9 * np.sin(x * 1.9 + .5 * np.sin(z * .35)) * (np.abs(n[:, 2]) < .7) * .6 - .5 * (np.mod(z + 2 * np.sin(x), 7) < .9)


def trunk(shape, tones, high=36, dress=bark, **q): return seen(shape, 46, 10, 12, high, tones, dress, fine=3, base=1.0, sun=3.2, fill=1.0, close=1.3, shade=.5, cast=False, **q)


def whole(c, tones, t, name=None):
    """The crown over its trunk, as one sheet; `leafy` which of it is leaves."""
    s = Sheet(c.W, c.H, c.ox, c.oy); a, b = np.nonzero(t.on); i, j = a - t.oy + c.oy, b - t.ox + c.ox; ok = (i >= 0) & (i < c.H) & (j >= 0) & (j < c.W); s.on[i[ok], j[ok]] = True; s.rgb[i[ok], j[ok]] = t.rgb[a[ok], b[ok]]
    # (Under the crown the trunk is in its shade.)
    shade = np.zeros_like(c.on)
    for d in range(1, 6): shade |= np.roll(c.on, d, 0)
    m = s.on & shade & ~c.on; s.rgb[m] = (np.asarray(s.rgb, F)[m] * np.array([.66, .66, .74])); T = np.asarray(tones, F); s.rgb[c.on] = T[np.clip(np.round(c.t[c.on]).astype(int), 0, len(T) - 1)]; s.on |= c.on; s.leafy = c.on.copy(); return s


# ------------------------------------------------------------------------------------------------------------ the kinds
OAK = ramp("#17383c", "#1f4d42", "#2c6644", "#418448", "#63a34a", "#8cc24e", "#b9dc60", "#e4f38c")
WOOD = ramp("#33222a", "#4c3134", "#6a463c", "#8a6048", "#ad7f58", "#cea172", "#ebcb9a")


def oak(seed=0, tones=OAK, wood=WOOD, deep=.9, soft=.95, much=1.15, side=.34, leaf=LEAF, apart=4.3, shape=None):
    """The broadleaf: a crown as broad as it is high, its clumps over each other, on a short strong trunk."""
    c = Crown(); j = lambda k, m, b=1.6: b * (h(k, m, seed) - .5)
    L = SHAPES[seed % len(SHAPES) if shape is None else shape]
    for k, (x, y, rx, ry, l) in enumerate(L): c.clump(x + j(k, 1), y + j(k, 2), rx + j(k, 3), ry + j(k, 4, 1.0), seed * 50 + k, l, apart=apart, leaf=leaf, deep=deep, soft=soft, n=k)
    c.under(21, 61, much, .35, side); c.tidy()
    b = 1 if h(1, 9, seed) < .5 else -1; l = 1.4 + 1.6 * h(2, 9, seed); w = 2.0 * (h(3, 9, seed) - .5)
    def f(x, y, z):
        p = (x, y, z); up = limbs(p, [(-b * .8, 0, -1, 4.8), (-b * .2, 0, 5, 3.7), (b * l, 0, 12, 3.1), (b * (l + .6), 0, 18, 3.2)], 2.2); arms = join(limbs(p, [(b * l, 0, 13, 2.6), (b * l - b * 6.5, 1.5, 19 + w, 2.1), (b * l - b * 12, 2, 28, 1.5)], 1.5), limbs(p, [(b * (l + .5), 0, 16, 2.7), (b * (l + 6), 1, 22 - w, 2.0), (b * (l + 11), 1, 30, 1.5)], 1.5), .8)
        feet = np.minimum(np.minimum(limb(p, (-2, .6, 3, 2.5), (-9, 2.6, -1, 1.2)), limb(p, (2, .6, 3, 2.5), (9, 2.0, -1, 1.2))), np.minimum(limb(p, (-.8, 1.6, 2.4, 2.3), (-4.2, 6.4, -1, 1.2)), limb(p, (1, 1.6, 2.4, 2.3), (4.4, 5.6, -1, 1.2))))
        return join(join(up, arms, 2.0), feet, 2.4)
    return whole(c, tones, trunk(f, wood))


SHAPES = [   # where the clumps of a broadleaf lie, the far ones first: (across, up, half as broad, half as high, lighter or darker)
    [(-9, 49, 10.5, 8.2, .1), (9.5, 48.5, 10.5, 8.2, -.1), (.5, 54, 10.5, 7.6, .25), (-18, 39.5, 10, 8.4, .1), (18.5, 39, 10, 8.4, -.15), (-2, 44, 11.5, 9.2, .25), (10, 38, 10, 8.6, 0), (-11, 32, 10.5, 8, 0), (17, 30, 8.6, 6.8, -.25), (4, 29.5, 10.5, 7.6, -.1), (-20, 29.5, 7.4, 6, -.15)],
    [(-6, 56, 9.5, 7.8, .15), (8, 55, 9.6, 7.8, 0), (1, 60.5, 9, 6.8, .25), (-14, 47, 9.6, 8.2, .1), (14.5, 46, 9.6, 8.2, -.1), (1, 49.5, 10.8, 8.8, .25), (-17, 37, 9, 7.6, 0), (17, 36, 9, 7.6, -.2), (-6, 39, 10.6, 8.6, .1), (7.5, 38, 10.2, 8.4, 0), (-9, 30, 9.4, 7, -.1), (8, 29.5, 9.6, 7, -.15)],
    [(-13, 45, 10.6, 8, .1), (1, 49, 11, 7.8, .25), (14, 44.5, 10.6, 8, -.1), (-22, 36.5, 9.6, 7.6, .1), (22.5, 36, 9.4, 7.4, -.2), (-7, 39.5, 11.6, 8.8, .2), (8.5, 38.5, 11.4, 8.6, 0), (-16, 29.5, 10, 7.2, 0), (-1, 30, 10.6, 7.6, 0), (14.5, 29.5, 10.2, 7.2, -.2), (-25, 28.5, 6, 5, -.1)],
    [(-12, 51, 10, 8, .15), (3, 56, 10.6, 8, .25), (14, 50, 9, 7.4, -.05), (-19, 41, 9.6, 8.2, .1), (-4, 45, 11.4, 9, .25), (12, 41, 10.6, 8.6, -.05), (21, 35, 8.4, 7, -.2), (-15, 31.5, 10, 7.8, 0), (1, 33, 10.8, 8.2, .05), (14, 30, 9, 6.8, -.2), (-1, 27, 7.6, 5.4, -.15)],
]
BIRCH = ramp("#1f4c4a", "#296450", "#388054", "#52a056", "#7bbf5a", "#a5d666", "#cbe982", "#e6f5a2")
GOLDS = ramp("#5c2c22", "#843f22", "#ae5c24", "#d58228", "#efa832", "#fac94e", "#ffe684", "#fff6c0")
PINKS = ramp("#6e2a4e", "#96406a", "#bd5c86", "#de7fa2", "#f2a2bb", "#facad6", "#fee7ec", "#ffffff")
WHITE = ramp("#41404e", "#86858e", "#b4b3b2", "#d6d5c8", "#ecebdc", "#faf9f0", "#ffffff")
CHERRYWOOD = ramp("#3a1f28", "#552c31", "#74403b", "#97594a", "#ba7a5e", "#d9a07c", "#f0c8a2")


def birchbark(x, y, z, n): return np.where((np.mod(z + .7 * np.sin(z * 1.9), 4.6) < 1.15) & (np.sin(x * 1.5 + np.floor(z / 4.6) * 2.3) > .05) & (z < 19), -4.2, .9) - 1.1 * np.clip(1 - z / 3.4, 0, 1)


def birch(seed=0, tones=BIRCH, deep=1.2, soft=.80, leaf=LEAF, apart=4.1):
    """A birch: slender and white, its crown high and light, of small leaves, a little air between its clumps where one sees the stem go up."""
    c = Crown(); j = lambda k, m, b=1.4: b * (h(k, m, seed + 70) - .5); b = 1 if seed % 2 else -1
    L = [(b * 1, 64, 7.4, 6.2, .25), (-6.5, 58, 8, 6.6, .15), (7.5, 57, 8, 6.6, 0), (0, 53.5, 8.6, 7, .2), (-13, 48.5, 8, 6.8, .1), (13.5, 47.5, 8, 6.8, -.1), (-4, 45, 8.8, 7.2, .1), (7, 43, 8.4, 7, 0), (-15.5, 37.5, 7.6, 6.2, 0), (16, 36.5, 7.4, 6, -.2), (-7, 34.5, 8, 6.4, 0), (4.5, 33, 8.2, 6.2, -.05), (12, 29.5, 6.4, 5, -.2), (-13, 29, 6, 4.8, -.1)]
    for k, (x, y, rx, ry, l) in enumerate(L): c.clump(x + j(k, 1), y + j(k, 2), rx + .6 + j(k, 3, .8), ry + .5 + j(k, 4, .8), seed * 50 + k + 900, l, apart=apart, leaf=leaf, deep=deep, soft=soft, n=k)
    c.under(23, 68, 1.0, .35, .3, 20); c.tidy()
    def f(x, y, z):
        p = (x, y, z); up = limbs(p, [(-b * 1.2, 0, -1, 3.0), (-b * .6, 0, 6, 2.5), (b * .8, 0, 16, 2.2), (b * .2, 0, 30, 1.9)], 1.6); arms = np.minimum(limbs(p, [(b * .7, 0, 15, 1.6), (-b * 5, 1, 24, 1.3), (-b * 9, 1, 32, 1.1)], 1.2), limb(p, (b * .5, 0, 20, 1.5), (b * 7, 1, 31, 1.1)))
        feet = np.minimum(np.minimum(limb(p, (-1.4, .6, 2, 1.6), (-6, 2.4, -1, .9)), limb(p, (1.2, .6, 2, 1.6), (6, 2, -1, .9))), limb(p, (0, 1.4, 1.6, 1.6), (b * 1.6, 5, -1, .9)))
        return join(join(up, arms, 1.2), feet, 2.0)
    return whole(c, tones, trunk(f, WHITE, dress=birchbark))


def flowered(s, n=9, seed=0, heart=(252, 206, 92)):
    """Single flowers on the lit part of a crown, each four petals about a heart, none near another."""
    lit = np.asarray(s.rgb, F).sum(2) > 620; at = [(a, b) for a, b in np.argwhere(s.leafy & lit)]; got = []
    for k in np.argsort([h(int(a), int(b), seed + 50) for a, b in at]):
        a, b = at[k]
        if all(abs(a - u) + abs(b - v) > 7 for u, v in got) and s.leafy[a - 1:a + 2, b - 1:b + 2].all():
            got.append((a, b)); s.rgb[a, b] = heart
            for d, e, t in ((-1, 0, 1.0), (0, -1, 1.0), (0, 1, .95), (1, 0, .93)): s.rgb[a + d, b + e] = np.array([255, 250, 250]) * t
        if len(got) >= n: break
    return s


PINE = ramp("#15333a", "#1b443f", "#265a45", "#37754b", "#549454", "#7cb45e", "#acd27a", "#dcee a4".replace(" ", ""))
# A spray of needles, hanging, each way it may hang.
NEEDLES = {"l": ["...bb", "..blm", ".bllm", "bllm.", "lmm..", "m...."], "ld": ["..bb.", ".bllm", ".bllm", "bllm.", "blm..", ".m..."], "d": [".bb.", "bllm", "bllm", "bllm", ".lm.", ".m.."], "rd": [".bb..", "bllm.", "bllm.", ".bllm", "..llm", "...m."], "r": ["bb...", "blm..", "bllm.", ".bllm", "..lmm", "....m"]}


def spruce(seed=0, tall=56, wide=18., tiers=6, low=8, tones=PINE):
    """A spruce: skirts of needles one over another, each standing out over the next and throwing it into shade; its stem is seen only at its foot."""
    c = Crown(64, tall + 26, 12); j = lambda k, m, b=1.: b * (h(k, m, seed + 300) - .5); lean = j(1, 1, 2.0); gap = (tall - low) / tiers
    for n in range(tiers):
        f = n / tiers; y = low + (tall - low) * f ** .96; R = wide * (1 - f) ** .80 + .8 + j(n, 2, 1.6) * (1 - f); ry = .26 * R + 1.2; cx = lean * f + j(n, 3, 1.2) * (1 - f); u = np.clip((c.X - cx) / R, -1, 1); hem = y - ry * np.sqrt(1 - u * u) - 1.8
        m = c.on & (np.abs(c.X - cx) < R + .5) & (c.Y < hem + 3) & (c.Y > hem - 5.5); c.t[m] = np.minimum(c.t, .7 + 2.2 * np.clip((hem - 1 - c.Y) / 4.5, 0, 1))[m]
        up = np.clip((c.Y - y) / (gap * 1.45), 0, 1); body = (np.abs(c.X - cx) < (R - .6) * (1 - .74 * up)) & (c.Y > hem + 1.2) & (c.Y < y + gap * 1.45); c.on |= body; c.t[body] = 1.0
        for k, ring in enumerate((1.0, .74, .48, .22)):
            many = max(2, int(round(3.1416 * (R * ring * .8 + 1) / 3.5))); turn = h(n, k, seed)
            for q in range(many + 1):
                a = 3.1416 * (q + .5 * (k % 2) + .35 * (h(q, n * 5 + k, seed + 5) - .5)) / (many + .5 * (k % 2)); ux = np.cos(a); x = cx + ux * (R - 1.0) * ring; yy = y + gap * 1.25 * (1 - ring) - ry * np.sin(a) * ring + j(q, n * 7 + k, 1.2); way = "r" if ux > .70 else "rd" if ux > .26 else "d" if ux > -.26 else "ld" if ux > -.70 else "l"
                c.put(NEEDLES[way], x, yy, -.30 - 1.25 * np.clip(ux, -.65, 1) * (.5 + .5 * ring) + .55 * (1 - ring) + .25 * f + .6 * (h(q, n * 3 + k, seed + 3) - .5), n)
    c.put([".b.", ".b.", "bbl", "blm", "blm"], lean, tall + 4.0, .3); c.tidy()
    t = trunk(lambda x, y, z: join(limb((x, y, z), (0, 0, -1, 3.0), (0, 0, 12, 2.2)), np.minimum(limb((x, y, z), (-1, 1, 1, 1.5), (-5, 3, -1, .9)), limb((x, y, z), (1, 1, 1, 1.5), (5, 3, -1, .9))), 1.6), WOOD, high=16); return whole(c, tones, t)


PALMS = ramp("#1a4038", "#235640", "#327345", "#4c964a", "#76b64c", "#a8d255", "#d8ea7c", "#f4f8b4")
PALMWOOD = ramp("#452c2a", "#654236", "#886042", "#ab8354", "#cba76e", "#e8cd98", "#f8e8c4")


def frond(c, P, wide, light, seed, n, combed=True):
    """One leaf of a palm: along a line that goes out and hangs over, a light rib, its leaflets to both sides in a comb, their points towards its tip; the side that looks up is the lighter."""
    u = np.linspace(0, 1, 160)[:, None]; C = (1 - u) ** 2 * np.array(P[0], F) + 2 * u * (1 - u) * np.array(P[1], F) + u * u * np.array(P[2], F); D = np.gradient(C, axis=0); D /= np.maximum(np.linalg.norm(D, axis=1), 1e-6)[:, None]; long = np.linalg.norm(np.diff(C, axis=0), axis=1).sum()
    q = (c.X[..., None] - C[:, 0]) ** 2 + (c.Y[..., None] - C[:, 1]) ** 2; k = q.argmin(-1); t = k / 159.; dx, dy = c.X - C[k, 0], c.Y - C[k, 1]; side = D[k, 0] * dy - D[k, 1] * dx; off = np.sqrt(q.min(-1)); along = t * long
    w = wide * np.clip(np.sin(np.pi * np.clip(.10 + .88 * t, 0, 1)), 0, 1) ** .62; comb = np.mod(along - .85 * off + 40 + h(n, 3, seed), 3.1); comb = comb if combed else np.full_like(comb, 1.6); cut = np.where(comb < .95, .62, 1.0); m = (off < w * cut) & (off < wide) & ~((t >= .999) & (off > .8)); up = np.where(D[k, 0] >= 0, side > 0, side < 0)
    e = np.zeros_like(m)
    for a, b in ((1, 0), (2, 0), (1, 1), (0, 1), (2, 1), (3, 1)): e |= np.roll(np.roll(m, a, 0), b, 1)
    e &= c.on & ~m; c.t[e] = np.minimum(c.t[e], 1.0)
    if not combed:                                                                                        # a broad leaf: folds run from its rib to its edge, it turns under at the far side, and its edge is torn here and there
        fold = np.mod(along - .7 * off + 40 + h(n, 3, seed) * 4, 4.4); m &= ~((fold < 1.0) & (off > w * .74)); comb = np.where(fold < 1.0, .5, np.where(fold > 3.2, 2.6, 1.6)); light = light + .55 - .9 * np.clip(off / np.maximum(w, .5), 0, 1) * ~up
    tone = light + np.where(up, 4.5, 3.0) - 1.1 * (comb < .95) + .5 * (comb > 2.2) + .7 * np.clip((t - .55) / .4, 0, 1) * up - 1.5 * np.clip(1 - t / .22, 0, 1) - .6 * np.clip(off / np.maximum(w, .5) - .6, 0, 1); tone = np.where((off < .62) & (t > .05) & (t < .93), light + 5.5 - 1.2 * np.clip(1 - t / .2, 0, 1), tone); c.on |= m; c.t[m] = tone[m]; c.part[m] = n


def palm(seed=0, tall=34, nuts=True, tones=PALMS, broad=False):
    """A palm: a stem that bends as it goes up, a ring where each old leaf was; a crown of long leaves that go out to every side and hang over."""
    c = Crown(92, 92, 12); b = 1 if seed % 2 else -1; j = lambda k, m, v=1.: v * (h(k, m, seed + 500) - .5); tx, ty = b * 4.5, tall + 4.
    f = lambda x, y, z: join(limbs((x, y, z), [(-b * 2.6, 0, -1, 4.0), (-b * 2.2, 0, 6, 2.9), (-b * .4, 0, 16, 2.4), (b * 2.4, 0, 27, 2.2), (b * 4.5, 0, tall + 1, 2.3)], 1.5), np.minimum(np.minimum(limb((x, y, z), (-b * 2.6 - 1.6, .6, 1, 1.9), (-b * 2.6 - 5.6, 2.2, -1, 1.0)), limb((x, y, z), (-b * 2.6 + 1.6, .6, 1, 1.9), (-b * 2.6 + 5.6, 2, -1, 1.0))), limb((x, y, z), (-b * 2.6, 1.4, 1, 1.9), (-b * 2.2, 5, -1, 1.0))), 1.8)
    t = trunk(f, PALMWOOD, high=tall + 8, dress=lambda x, y, z, n: np.where(np.mod(z + .25 * np.abs(x + b * 2) ** 1.5 * .5, 3.4) < 1.0, -1.7, np.where(np.mod(z, 3.4) > 2.5, .7, 0)))
    L = [((3, 13), (5, 19), 4.4, -.5), ((-9, 15), (-19, 12), 4.8, -.25), ((10, 14), (20, 11), 4.8, -.7), ((0, 12), (-6, 20), 4.4, -.1), ((-15, 9), (-25, -3), 5.2, .1), ((15, 8.5), (25, -4), 5.2, -.5), ((-12, 2), (-18, -14), 5.2, .05), ((12, 1.5), (19, -14), 5.2, -.45), ((-3, 3), (-6, -13), 4.6, .2), ((5, 3), (7, -12), 4.6, -.1)]
    if broad: L = [((2, 12), (3, 20), 6.4, -.4), ((-9, 15), (-19, 12), 6.6, -.15), ((10, 14), (20, 11), 6.6, -.7), ((-14, 9), (-25, -2), 7.2, .1), ((14, 8.5), (25, -3), 7.2, -.5), ((-11, 2), (-16, -14), 6.8, .1), ((11, 1.5), (17, -14), 6.8, -.45)]
    for n, (m, e, w, l) in enumerate(L): frond(c, [(tx, ty), (tx + m[0] + j(n, 1, 2), ty + m[1] + j(n, 2, 2)), (tx + e[0] + j(n, 3, 3), ty + e[1] + j(n, 4, 3))], w + j(n, 5, .6), l, seed, n, not broad)
    c.tidy(); s = whole(c, tones, t)
    if nuts:
        N = ramp("#3e2426", "#66392c", "#8e583a", "#b88250", "#e0b078")
        for x, y in ((tx - 3.4, ty - 4.6), (tx + 2.4, ty - 5.2), (tx - .6, ty - 6.6)):
            d = np.hypot(c.X - x, c.Y - y) / 2.5; m = d < 1; s.rgb[m] = np.asarray(N, F)[np.clip(np.round(2.2 - 1.4 * (c.X - x) / 2.5 * .6 + 1.5 * (c.Y - y) / 2.5), 0, 4).astype(int)][m]; s.on |= m
    return s


class Boughs(Crown):
    """A tree with nothing on it: limbs laid one by one, each light along the side that looks to the light and dark along the other, from the trunk out to the last twig."""
    def limb(s, P, w0, w1, first=True):
        """One limb along places, so broad where it begins and so where it ends."""
        P = [np.asarray(q, F) for q in P]; C = []
        for k in range(len(P) - 1):
            n = max(2, int(3 * np.hypot(*(P[k + 1] - P[k])))); C += [P[k] + (P[k + 1] - P[k]) * i / n for i in range(n)]
        C = np.array(C + [P[-1]]); u = np.linspace(0, 1, len(C)); q = (s.X[..., None] - C[:, 0]) ** 2 + (s.Y[..., None] - C[:, 1]) ** 2; k = q.argmin(-1); off = np.sqrt(q.min(-1)); w = (w0 + (w1 - w0) * u[k]) / 2; m = off < np.maximum(w, .55); r = np.maximum(w, .7); turned = (.74 * (s.X - C[k, 0]) - .67 * (s.Y - C[k, 1])) / r; t = np.where(w < .8, 2.8 - .8 * np.sign(turned) * (np.abs(turned) > .25), 3.0 - 1.9 * np.clip(turned * 1.1, -1, 1))
        if first: e = (np.roll(m, 1, 0) | np.roll(m, (1, 1), (0, 1)) | np.roll(m, 1, 1)) & s.on & ~m; s.t[e] = np.minimum(s.t[e], np.maximum(.6, s.t[e] - 1))
        s.on |= m; s.t[m] = t[m]; return C

    def grow(s, x, y, a, long, w, level, seed):
        """A limb and what grows from it: it bends as it goes, and turns up toward its end; others leave it to both sides."""
        q = lambda k: h(seed, k, 41) - .5; P = [(x, y)]; n = 4 if level < 2 else 3; at = a
        for k in range(n): at = at * (.90 if level else .97) + .42 * q(k); P.append((P[-1][0] + np.sin(at) * long / n, P[-1][1] + np.cos(at) * long / n))
        s.limb(P, w, w * (.58 if level else .74))
        if w * .6 < .5 or level > 3: return
        side = 1 if q(7) > 0 else -1
        for k, f in enumerate((1.0, .74, .50, .34)[:3 if level < 2 else 2]):
            j = f * n; i = min(n - 1, int(j)); px, py = P[i][0] + (P[i + 1][0] - P[i][0]) * (j - i), P[i][1] + (P[i + 1][1] - P[i][1]) * (j - i); turn = side * (.20 if k == 0 else .74 + .34 * q(10 + k)); side = -side; s.grow(px, py, at + turn, long * (.62 - .07 * k + .14 * q(20 + k)), w * (.60 - .07 * k), level + 1, seed * 3 + k + 1)


def bare(seed=0, tones=WOOD, snow=None, spread=1.0):
    """A tree that has dropped its leaves. `snow`: three tones, dark to light, of what lies along whatever of it is not too steep, and about its foot."""
    c = Boughs(96, 92, 12); b = 1 if h(seed, 1, 45) < .5 else -1; q = lambda k: h(seed, k, 47) - .5
    for x, y in ((-8.4, .2), (8.2, -.4), (-3.8, -2.8), (4.2, -2.4)): c.limb([(x * .22 - b * .6, 6.0), (x * .55 - b * .3, 2.2), (x, y)], 4.4, 1.5)
    c.limb([(-b * .9, -.5), (-b * .7, 5), (b * .7, 11), (b * .9, 16)], 7.4, 5.0)
    L = [(-1.02, 17, 3.4), (-.36, 20, 3.8), (.30, 20, 3.8), (.98, 17, 3.4)] if seed % 3 else [(-.86, 20, 4.0), (.06, 20, 3.4), (.82, 20, 4.0)]
    for k in np.argsort([h(seed, n, 48) for n in range(len(L))]): a, long, w = L[k]; c.grow(b * .9 + (1.3 if a > 0 else -1.3), 13.5 + 2.0 * q(k), a * spread + .20 * q(10 + k), long + 3 * q(20 + k), w, 1, seed * 17 + int(k) * 5 + 3)
    for _ in range(2): n = sum(np.roll(c.on, (a, d), (0, 1)).astype(int) for a in (-1, 0, 1) for d in (-1, 0, 1)) - c.on; c.on &= ~(c.on & (n < 2))
    s = Sheet(c.W, c.H, c.ox, c.oy); T = np.asarray(tones, F); s.on[:] = c.on; s.rgb[c.on] = T[np.clip(np.round(c.t[c.on]).astype(int), 0, len(T) - 1)]; s.leafy = np.zeros_like(c.on)
    if snow is None: return s
    on = c.on.copy(); low, mid, top = (np.array(k, F) for k in snow); edge = on & ~np.roll(on, 1, 0); edge[0] = False; beside = lambda y, x, d: any(edge[y + k, x + d] for k in (0, -1, 1)); thick = np.zeros_like(on)
    for y in range(3, c.H - 3): thick[y] = on[y] & on[y + 1] & on[y + 2]
    for y, x in np.argwhere(edge[3:-3, 1:-1]) + np.array([3, 1]):                                          # along whatever of it is not steep: on a bough two deep, on a twig a line
        if c.Y[y, 0] < 7: continue
        l, r = beside(y, x, -1), beside(y, x, 1)
        if not (l or r): continue
        level = edge[y, x - 1] or edge[y, x + 1]; s.rgb[y, x] = mid if r else low
        if (l and r) or level: s.on[y - 1, x] = True; s.rgb[y - 1, x] = top if r or not l else mid
        if thick[y, x] and l and r and level: s.on[y - 2, x] = True; s.rgb[y - 2, x] = top; s.rgb[y, x] = low if not r else mid
    # snow blown up against its foot, over the roots
    for x in range(c.W):
        e = (x - c.ox + .5 + b * .5) / 11.0
        if abs(e) >= 1: continue
        up = 1.4 + 1.6 * h(x // 3, seed, 49) - 1.6 * e * e; down = 3.4 * np.sqrt(1 - e * e)
        for y in range(int(round(c.oy - 1 - up + 1.5 * abs(e))), int(round(c.oy - 1 + down)) + 1): s.on[y, x] = True; s.rgb[y, x] = mid if y >= int(round(c.oy - 1 + down)) or e > .62 else top
        s.on[int(round(c.oy - 1 + down)) + 1:, x] = False
    return s


def board(things, path, ground="/tmp/edit/trees/grass.png", apart=72, zoom=4, high=112):
    """Things on the game's own grass, side by side: (sheet, half as broad as its shade)."""
    from PIL import Image
    G = np.asarray(Image.open(ground).convert("RGB")).astype(F); W = apart * len(things) + 8; g = np.concatenate([G] * (1 + W // G.shape[1]), 1)[:high, :W].copy()
    for n, (s, r) in enumerate(things):
        X, Y = apart // 2 + 4 + apart * n, high - 14; yy, xx = np.mgrid[0:high, 0:W]; q = np.hypot((xx - X) / r, (yy - Y + 1) / (r * .42)) < 1; g[q] *= (.72, .80, .74)
        for a, b in np.argwhere(s.on):
            i, k = Y - s.oy + a, X - s.ox + b
            if 0 <= i < high and 0 <= k < W: g[i, k] = s.rgb[a, b]
    im = Image.fromarray(np.clip(g, 0, 255).astype(np.uint8)); im.resize((im.width * zoom, im.height * zoom), 0).save(path); return im.size


def young(seed=0, tones=OAK, wood=WOOD, leaf=LEAF, apart=4.1):
    """A young broadleaf, half as high: a round head on a thin stem."""
    c = Crown(48, 60, 10); j = lambda k, m, b=1.4: b * (h(k, m, seed + 800) - .5); b = 1 if seed % 2 else -1
    for k, (x, y, rx, ry, l) in enumerate([(0, 33, 8, 6.4, .25), (-7, 27, 7.4, 6.2, .1), (7.5, 26.5, 7.2, 6, -.1), (0, 24.5, 8.4, 6.6, .15), (-5.5, 19.5, 6.8, 5.2, 0), (5.5, 19, 6.8, 5.2, -.15)]): c.clump(x + j(k, 1), y + j(k, 2), rx + j(k, 3, .8), ry + j(k, 4, .8), seed * 50 + k + 700, l, apart=apart, leaf=leaf, deep=1.0, soft=.9, n=k)
    c.under(13, 38, 1.0, .3, .3, 14); c.tidy()
    f = lambda x, y, z: join(join(limbs((x, y, z), [(-b * .6, 0, -1, 2.6), (b * .2, 0, 7, 1.8), (b * .8, 0, 18, 1.5)], 1.2), limb((x, y, z), (b * .4, 0, 10, 1.4), (-b * 4.5, 1, 17, 1.0)), 1.0), np.minimum(limb((x, y, z), (-1, .6, 1, 1.4), (-4.4, 2, -1, .8)), limb((x, y, z), (1, .6, 1, 1.4), (4.2, 1.8, -1, .8))), 1.5)
    return whole(c, tones, trunk(f, wood, high=22))


if __name__ == "__main__":
    what = sys.argv[2] if len(sys.argv) > 2 else "oak"
    SNOW = ((176, 196, 232), (224, 234, 248), (252, 254, 255)); WINTER = ramp("#2f2c3a", "#433e4c", "#5d5562", "#7b707a", "#9a8f94", "#bab0b2")
    sets = dict(bare=lambda: [(bare(k, WINTER, snow=SNOW), 12) for k in range(4)], bare2=lambda: [(bare(k, CHERRYWOOD), 12) for k in range(4)], big=lambda: [(oak(k, leaf=BIG, apart=5.6, deep=1.0, soft=.9), 23) for k in range(2)] + [(flowered(oak(k, PINKS, CHERRYWOOD, leaf=BIG, apart=5.6, deep=1.5, soft=.8, much=1.0), 9, k), 23) for k in (2, 3)], oak=lambda: [(oak(k), 23) for k in range(4)], birch=lambda: [(birch(0), 17), (birch(1), 17), (birch(2), 17), (birch(3, GOLDS), 17)], spruce=lambda: [(spruce(k), 17) for k in range(4)], palm=lambda: [(palm(k), 15) for k in range(4)], cherry=lambda: [(flowered(oak(k, PINKS, CHERRYWOOD, deep=1.5, soft=.85, much=1.0), 9, k), 23) for k in range(4)])
    print(board(sets[what](), sys.argv[1], zoom=5))
