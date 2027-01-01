# The game's spruces, the boughs of its bare trees, the single blossoms on a crown, and a board to look at trees on (decision 0276; 1 January 2027, the owner: "our original old trees need a rework! They need to match our new no outline more 3d look", and of these, "The pines are the best of the bunch"). The trees with leaves are in oldleaf_trees.py, the trunks in stems.py.
#
# A spruce is tiers of whole sprays, each a small shape of three tones that points the way it grows, as light as the side of the tree it lies on is turned to the light (from the upper left, as all else). Between the tiers it is deep and cool, and under the whole of it deepest. Nothing has a line round it: its edge is the tips of its sprays.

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
WOOD = ramp("#33222a", "#4c3134", "#6a463c", "#8a6048", "#ad7f58", "#cea172", "#ebcb9a")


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


