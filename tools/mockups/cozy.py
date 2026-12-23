# What lives in the Blushgrove, and the great old cherry in its middle (the owner, 23 December 2026: "Be creative for blushgrove! Make it so fucking insanely cozy!"): the cat, the koi, a folded towel, and the tree, its crown laid of the cherries the owner chose (blossoms.py). These are drawn by hand; whatever
# else stands there is built of cubes (block.py): teahouse.py, tearoom.py and garden.py. blushgrove.py puts them in the place.

import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import blossoms as B  # noqa: E402
from brush import Canvas, field, shifted, specks  # noqa: E402
from kit import Sheet, h, hexc, ramp  # noqa: E402

F = np.float32
MOSS = ramp("#2c4a2c", "#3f6a34", "#5a8c3c", "#7fac44", "#aacb58")
WOOD = ramp("#3f2528", "#5a3630", "#784a3a", "#986246", "#b67f56", "#d29f6e", "#ebc592")
ROSY = ramp("#8a3454", "#b54e70", "#d9718d", "#f09cae", "#fcc6cd", "#ffe8e6")
CREAM = ramp("#a88a7c", "#cdae98", "#e6cdb2", "#f5e4cb", "#fff5e2", "#ffffff")
STRAW = ramp("#6b4a34", "#8c6640", "#ad8450", "#c9a264", "#e0bf80", "#f2dba2", "#fdf0c8")


def drawn(rows, pal, ox=None, oy=None):
    s = Sheet(max(map(len, rows)), len(rows), len(rows[0]) // 2 if ox is None else ox, len(rows) if oy is None else oy)
    for y, r in enumerate(rows):
        for x, c in enumerate(r):
            if c not in ". ": s.on[y, x] = True; s.rgb[y, x] = pal[c] if not isinstance(pal[c], str) else hexc(pal[c])
    return s


def toned(rows, tone, extra=None, ox=None, oy=None):
    """Rows of tone numbers of one ramp, with letters for whatever else is in them."""
    pal = {str(k): c for k, c in enumerate(tone)}; pal.update(extra or {}); return drawn(rows, pal, ox, oy)


def flip(s):
    o = Sheet(s.on.shape[1], s.on.shape[0], s.on.shape[1] - 1 - s.ox, s.oy); o.rgb[:], o.on[:] = s.rgb[:, ::-1], s.on[:, ::-1]; return o


def onto(*parts):
    """Sheets laid over one another, (sheet, x, y) from the foot of the first: one sheet."""
    x0 = min(x - s.ox for s, x, y in parts); y0 = min(y - s.oy for s, x, y in parts); x1 = max(x - s.ox + s.on.shape[1] for s, x, y in parts); y1 = max(y - s.oy + s.on.shape[0] for s, x, y in parts); o = Sheet(int(x1 - x0), int(y1 - y0), int(-x0), int(-y0))
    for s, x, y in parts: a, b = int(y - s.oy - y0), int(x - s.ox - x0); q = (slice(a, a + s.on.shape[0]), slice(b, b + s.on.shape[1])); o.rgb[q][s.on] = s.rgb[s.on]; o.on[q] |= s.on
    return o


# ------------------------------------------------------------------------------------------------------------ the great old cherry

def crown_of(seed, kind):
    """The crown of one of the game's cherries, alone: which pixel is a leaf, its tone, its colour."""
    s = B.cherry(seed, kind); m = s.on & (s.pal != 1); ys, xs = np.nonzero(m); q = (slice(ys.min(), ys.max() + 1), slice(xs.min(), xs.max() + 1)); return m[q], s.rgb[q].astype(F)


BIG = (  # where each crown lies in the great one: across and up from the foot of the trunk, which cherry, its seed; the far ones first
    (-6, 128, "A", 1), (34, 124, "C", 3), (-40, 118, "C", 13), (62, 104, "A", 15), (-68, 98, "A", 9), (14, 108, "A", 5), (-22, 102, "A", 17), (-86, 74, "C", 21), (84, 80, "C", 7), (44, 88, "A", 11), (-50, 80, "A", 19), (4, 82, "C", 23), (66, 66, "A", 25), (-68, 60, "C", 27), (-24, 66, "A", 29), (32, 64, "C", 31), (2, 70, "A", 33))


def old_cherry():
    """
    The oldest cherry there is: nine tiles across, its crown made of the same leaves as every other cherry's, clump over clump, a lighter cap and a deep warm underside; a trunk two tiles thick that has twisted as it grew, boughs one can see in under, roots that
    take hold of the ground, a rope of straw round it. Gives what stands, and the part of the crown that hangs over somebody under it.
    """
    W, H, ox, oy = 236, 196, 118, 178; s = Sheet(W, H, ox, oy); tr = B.Tree(4, W, H, H - oy)
    tr.bough([(-1, 16, 22), (2, 24, 21), (-1, 36, 21), (1, 48, 24)]); tr.bough([(-5, 34, 15), (-20, 47, 12), (-40, 57, 9), (-62, 68, 7)]); tr.bough([(6, 33, 15), (22, 45, 12), (44, 53, 9), (66, 64, 7)]); tr.bough([(-2, 40, 13), (-10, 60, 10), (-24, 78, 7)]); tr.bough([(3, 40, 13), (14, 60, 10), (24, 80, 7)]); tr.bough([(-26, 50, 7), (-30, 62, 5), (-46, 72, 4)]); tr.bough([(28, 48, 7), (36, 62, 5), (50, 74, 4)])
    # its foot: it spreads as it comes down and parts in toes, each round, lit on its left, with a dark cleft beside it
    X, Y = tr.X, tr.Y; f = np.clip((26 - Y) / 30, 0, 1); hw = 11 + 3 * f + 21 * np.clip((13 - Y) / 17, 0, 1) ** 2.2; u = (X + 0.5) / hw; toes = ((-0.98, -0.62, -1), (-0.62, -0.16, -5), (-0.16, 0.30, -7), (0.30, 0.68, -5), (0.68, 0.99, -1)); 
    for (a_, b_, low) in toes:
        k = (u - a_) / (b_ - a_); m = (k >= 0) & (k < 1) & (Y > low - 1 + 5.0 * np.abs(2 * k - 1) ** 2.4) & (Y < 27); tr.on |= m; tr.t[m] = (3.9 - 2.5 * k ** 1.6 - 0.9 * np.clip(u, -0.6, 1) - 1.0 * (k > 0.86) * f - 0.9 * (Y < low + 2) + 0.5 * (k < 0.3) * (k > 0.08))[m]
    # the bark: furrows that run up it and turn with it, bands across, a hollow, moss on the side away from the light
    X, Y = tr.X, tr.Y; b = tr.on; twist = field(X + 60 + 4 * np.sin(Y / 9), Y * 0.30 + 40, 3.6, 7); tr.t[b & (twist > 0.66)] += 0.7; tr.t[b & (twist < 0.33)] -= 0.9; tr.t = np.clip(tr.t, 0.4, 5.3); band = b & ((np.round(Y + 2 * np.sin(X / 5)) % 11) < 1.5) & (np.abs(X) < 9) & (Y > 8) & (field(X, Y, 6, 3) > 0.45); tr.t[band] -= 0.9
    hole = ((X - 1.5) / 3.4) ** 2 + ((Y - 25) / 5.6) ** 2 < 1; ring = ((X - 1.5) / 5.0) ** 2 + ((Y - 25.4) / 7.4) ** 2 < 1; tr.t[ring & ~hole] = np.clip(3.6 - 0.35 * (X - 1.5) + 0.2 * (Y - 25), 1.2, 5)[ring & ~hole]; tr.t[hole] = 0.1
    s.on[:] = b; s.rgb[:] = np.asarray(B.CHERRY, F)[np.clip(np.round(tr.t), 0, 6).astype(int)]; mo = b & ~hole & ~ring & (field(X, Y * 1.2, 5, 21) + 0.010 * X - 0.006 * Y > 0.80) & (Y < 20) & (X < 6); s.rgb[mo] = np.asarray(MOSS, F)[np.clip(np.round(tr.t * 0.62 + 0.1), 0, 3).astype(int)][mo]
    # the rope
    rope = b & (np.abs(Y - 16.5 + 0.018 * X * X) < 2.4) & (np.abs(X) < 15); u = np.round(X + Y).astype(int) % 5; s.rgb[rope] = np.asarray(STRAW, F)[np.clip(np.round(4.3 - 0.13 * X - 1.5 * (u < 1) - 0.9 * (Y < 14.4)), 0, 6).astype(int)][rope]
    for k, x in enumerate((-7, -1, 5)):                                                                      # tufts of straw and a folded paper between them
        for j in range(5 if k != 1 else 6):
            for i in (0, 1) if k != 1 else (0, 1, 2): a, c = int(oy - 13.4 + j - (abs(x) < 3)), int(ox + x + i + (j % 2 if k == 1 else 0)); s.rgb[a, c] = np.asarray(STRAW if k != 1 else CREAM, F)[(4 if i == 0 else 3) - (j > 3)]; s.on[a, c] = True
    # the crown, from the far clumps to the near
    tone = np.zeros((H, W), F); leaf = np.zeros((H, W), bool); col = np.zeros((H, W, 3), F); order = np.zeros((H, W), int)
    for k, (cx, cy, kind, seed) in enumerate(BIG):
        m, rgb = crown_of(seed, kind); hh, ww = m.shape; a, c = int(oy - cy - hh / 2), int(ox + cx - ww / 2); q = (slice(a, a + hh), slice(c, c + ww)); near = np.zeros((H, W), bool); near[q] = m; dark = np.zeros_like(near)
        for d in range(1, 5): dark |= shifted(near, 0, d) | shifted(near, 1, d) | shifted(near, -1, d)
        dark |= shifted(near, 2, 1) | shifted(near, 3, 2); e = dark & leaf & ~near; col[e] *= np.array([0.90, 0.60, 0.72]); col[q][m] = rgb[m]; leaf |= near; order[near] = k + 1
    high = np.clip((Y - 44) / 96, 0, 1); f = 0.80 + 0.27 * B.smooth(0.0, 0.75, high) - 0.10 * np.clip((X - 30) / 70, 0, 1); f = np.floor(f * 22 + 0.5) / 22; tint = np.stack([0.5 + 0.5 * f + 0.02, f * (0.93 + 0.07 * high), f * (0.985 + 0.015 * high)], -1); col *= tint
    under = leaf & ~shifted(leaf, 0, -7) & (Y < 66); col[under] *= np.array([0.80, 0.68, 0.76])
    s.on |= leaf; s.rgb[leaf] = np.clip(col, 0, 255)[leaf]; s.leafy = leaf; s.trunk = b & ~leaf; return s


def by_night(s, k):
    """The old cherry when it is dusk by `k`: its crown goes to violet from the top down, and stays warm below, where the lanterns are."""
    if k <= 0: return s
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); yy = np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]][0]; high = np.clip((s.oy - yy - 46) / 70, 0, 1)[..., None] * k; high = np.floor(high * 8 + 0.5) / 8; o.on[:] = s.on; o.rgb[:] = s.rgb * (1 - high + high * np.array([0.94, 0.80, 0.98])); return o


# ------------------------------------------------------------------------------------------------------------ who lives here

CAT = dict(o="#e8924a", O="#c06c34", l="#f7b46c", w="#fff6ea", W="#e3cdbf", k="#5b4450", K="#43303c", p="#f29aa8", e="#3a2630", g="#7cae54")
CAT_SLEEP = [
    ["......kkoo......", "....wkkkooool...", "..wwwkkooooolo..", ".wwwwwooollooOok", "wwwWwwwoooooookk", "wwWwwwwwowwookoo", "WwwwwwwweewwweeO", ".WwwwwwwwwppwwO.", "..WWoooOwwwwwO..", "....OOooooooO..."],
    ["................", "......kkoo......", "...wwkkkooool...", ".wwwwwkooooolook", "wwwWwwwoooooookk", "wwWwwwwwowwookoo", "WwwwwwwweewwweeO", ".WwwwwwwwwppwwO.", "..WWoooOwwwwwO..", "....OOooooooO..."],
]
CAT_SIT = [".o....k.....", ".oo..kk.....", ".ooookk.....", ".oeowek.....", ".wwppww.....", "..wwww......", "..wwwwo.....", ".wwwwwoo....", ".wwwwooko...", ".wwwwokkko..", ".wwwwookkoOo", ".wWwWoooo.OO", ".WW.WWOO...."]
CAT_WALK = [
    [".............O..", ".k..o........Oo.", ".kkoo.........oo", ".kekoe........oo", ".wwppwoookkoooO.", "..wwwwoookkkooO.", "...wwwwwoooooo..", "...wwwwwwwwwoo..", "...ww..w..oo.o..", "..ww...w.oo...o.", "..W....W.O....O."],
    ["..............O.", ".k..o.........Oo", ".kkoo.........oo", ".kekoe.......oo.", ".wwppwoookkoooO.", "..wwwwoookkkooO.", "...wwwwwoooooo..", "...wwwwwwwwwoo..", "...www....ooo...", "....w.....oo....", "....WW....OO...."],
]


def cat(what="sleep", k=0): return drawn({"sleep": CAT_SLEEP, "sit": [CAT_SIT], "walk": CAT_WALK}[what][k % len({"sleep": CAT_SLEEP, "sit": [CAT_SIT], "walk": CAT_WALK}[what])], CAT)


KOI = {"red": dict(a="#e8542c", b="#ff7e44", c="#fff4e6", d="#c23a24", e="#f0d8c8", t="#ffb890"), "white": dict(a="#f4e8e0", b="#ffffff", c="#ee5a34", d="#cbb8b8", e="#f9d9cc", t="#ffffff"), "gold": dict(a="#e8a02c", b="#ffd05a", c="#fff0b8", d="#b8741e", e="#ffe08a", t="#ffe9a0"), "ink": dict(a="#3a3850", b="#5c5a78", c="#f8ece4", d="#26243a", e="#e8603c", t="#a8a4bc")}


def koi(which="red", swing=0.0, turn=0.0, long=17):
    """A koi from above: a round head, a body that bends as it swims, fins at its sides, a tail like cloth. `turn` which way it goes, `swing` where its tail is."""
    p = KOI[which]; R = long // 2 + 6; s = Sheet(R * 2 + 1, R * 2 + 1, R, R); c, n = np.cos(turn), np.sin(turn); T = {}
    def put(u, v, col):
        bend = 0.028 * (0.5 * long - u) ** 2 * np.sin(swing) * 0.16; v = v + bend; x, y = u * c - v * n, (u * n + v * c); a, b = int(np.round(R + y)), int(np.round(R + x))
        if 0 <= a < 2 * R + 1 and 0 <= b < 2 * R + 1: s.on[a, b] = True; s.rgb[a, b] = hexc(p[col])
    for u in np.arange(-long * 0.62, long * 0.5, 0.45):
        f = (u + long * 0.5) / long; w = 2.6 * np.sin(np.clip(f, 0, 1) * np.pi * 0.86 + 0.28) ** 0.8 if f > 0.05 else 0.7
        for v in np.arange(-w, w + 0.01, 0.45): patch = np.sin(u * 0.9 + 1.2 * (which == "white")) + 0.5 * np.sin(v * 1.4 + u * 0.4) > 0.35; put(u, v, "d" if v > w - 0.6 else "c" if patch and abs(v) < w - 0.4 else "b" if v < 0 else "a")
    for u in np.arange(-long * 0.86, -long * 0.44, 0.5):                                                       # the tail: two soft lobes with a notch between, like cloth in the water
        f = (-long * 0.44 - u) / (long * 0.42); w = 0.6 + 2.5 * f ** 0.8; notch = max(0, f - 0.55) * 4.0
        for v in np.arange(-w, w + 0.01, 0.5):
            if abs(v) >= notch: put(u, v, "t" if abs(v) > w * 0.45 else "e")
    for sgn in (-1, 1):
        for k in range(3): put(long * 0.17 - k * 0.9, sgn * (2.4 + k * 0.6), "t" if k else "e")
        put(-long * 0.12, sgn * 2.6, "e")
    return s


def towel(): return toned([".5555554.", "555555543", "444444432", "rrrrrrrrs", "555555543", ".3333332."], CREAM, dict(r=ROSY[2], s=ROSY[1]), 4, 6)
