# The crowns of the trees that bear leaves (decision 0276, its second round; 1 January 2027, the owner: "They look like some shapes plasted on top of each other but not as coherent lush leafy crowns!", and, sending pictures of trees that are as he means it: "very interesting given you remove outlines and adjust just a bit to our style!").
#
# A crown is one mass: a great round or two, and small ones that grow out of it below. Leaves run out from the heart of each, every one a whole small shape of one tone over a deeper green; they are light at the heart, which lies high and toward the day, and sink into shade toward the edge. What lies behind a round is in its shade. There is no line round a crown: its edge is the tips of its last leaves, half a step deeper than what they hang from. It sits low over its trunk, since one looks down on it.
#
# The trunks are stems.py's, the palms and spruces trees.py's. To look at them: PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/leafcrowns.py out.png [oak|birch|gold|cherry|amber|young|spike]

import os
import sys

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__))
if HERE not in sys.path: sys.path.insert(0, HERE)
import numpy as np  # noqa: E402
from scipy import ndimage  # noqa: E402
from crowns import flowered  # noqa: E402
from kit import h, ramp  # noqa: E402
from trees import over, stems  # noqa: E402

F = np.float64
GREEN, SILVERBIRCH, GOLD, ROSE = ramp("#1e4039", "#27513f", "#306243", "#3b7449", "#4c8849", "#60a14f", "#7fbb56", "#a6d565"), ramp("#134739", "#1b5743", "#26694f", "#388d5e", "#46ad67", "#68c27b", "#94d996", "#c2eeb4"), ramp("#56301e", "#75451e", "#996022", "#c08728", "#dfaa35", "#f3c94a", "#fbe074", "#fff0ac"), ramp("#84305a", "#9f3d69", "#c65a85", "#e282a4", "#f4a9c0", "#fccfda", "#fff2f3", "#ffffff")
AMBER = ramp("#4e2530", "#702f2c", "#963f2a", "#bd552a", "#dc7230", "#f0943c", "#fbb750", "#ffd878", "#fff0b4")


class Mass:
    def __init__(s, across=96, high=100, foot=12):
        s.W, s.H, s.ox, s.oy = across, high, across // 2, high - foot; s.on = np.zeros((high, across), bool); s.t = np.zeros((high, across), F); yy, xx = np.mgrid[0:high, 0:across]; s.X, s.Y = xx - s.ox + .5, s.oy - yy - .5; s.part = np.full((high, across), -1); s.kept = np.zeros((high, across), bool)
    def leaf(s, x, y, dx, dy, long, wide, tone, part, fat, blunt, root):
        """One leaf: where it is, which way it points, how long and broad; where along it is broadest, how blunt its end; its root is a step deeper, in the shade of the leaf over it."""
        d = np.hypot(dx, dy); dx, dy = dx / d, dy / d; u, v = (s.X - x) * dx + (s.Y - y) * dy, (s.X - x) * dy - (s.Y - y) * dx; q = (u + .42 * long) / long; w = wide / 2 * np.where(q < fat, np.clip(q / fat, 0, 1) ** .6, np.clip(1 - np.clip((q - fat) / (1 - fat), 0, 1) ** blunt, 0, 1)); m = (q > 0) & (q < 1) & (np.abs(v) < np.maximum(w, .5)); s.on |= m; s.t[m] = tone; s.part[m] = part
        s.t[m & (q < .30)] -= root
    def behind(s, x, y, rx, ry, throw):
        """What lies behind a round is in its shade: along its edge, more below it and to the right."""
        if not s.on.any(): return
        far = np.hypot((s.X - x - .7) / (rx + 3.0), (s.Y - y + .8) / (ry + 3.2)); m = s.on & (far < 1.03); s.t[m] -= throw * np.clip((1.03 - far[m]) / .14, 0, 1)
    def light(s, x, y, rx, ry, px, py, lo, hi, up, side, tilt, power):
        """How light a place of a round is: most at its heart, least at its edge, and less on the side away from the day."""
        hx, hy = x - side * rx, y + up * ry; u, v = (px - x) / rx, (py - y) / ry; r = np.hypot(u, v); d = np.hypot((px - hx) / rx, (py - hy) / ry); ux, uy = (px - hx) / rx / np.maximum(d, 1e-3), (py - hy) / ry / np.maximum(d, 1e-3); cx, cy = (x - hx) / rx, (y - hy) / ry; b = ux * cx + uy * cy; reach = b + np.sqrt(np.maximum(b * b - (cx * cx + cy * cy) + 1, 1e-3)); f = np.clip(d / reach, 0, 1.15); return lo + (hi - lo) * np.clip(1 - f, 0, 1) ** power + tilt * f * (-.60 * ux + .80 * uy), f
    def round(s, x, y, rx, ry, l, part, seed, lo=2.5, hi=6.7, long=5.6, wide=3.0, step=.56, gap=1.35, droop=.30, up=.26, side=.16, vary=.9, under=1.0, tilt=1.1, power=1.15, throw=1.5, fat=.38, blunt=1.25, root=0., star=6, heart=1.1, near=0.):
        """One round of leaves: the deeper green under them, then ring after ring from its edge in to its heart, each over the roots of the one before. Of a ring the upper leaves go first, since those toward us hang over them."""
        s.behind(x, y, rx, ry, throw); day = dict(lo=lo + l, hi=hi + l, up=up, side=side, tilt=tilt, power=power); u, v = (s.X - x) / (rx - .8), (s.Y - y) / (ry - .8); m = np.hypot(u, v) < 1 + .05 * np.sin(5 * np.arctan2(v, u) + seed); L, _ = s.light(x, y, rx, ry, s.X, s.Y, **day); s.on |= m; s.t[m] = L[m] - under; s.part[m] = part
        hx, hy = x - side * rx, y + up * ry; rings = max(2, int(round(min(rx, ry) / (long * step))))
        for q in range(rings, -1, -1):
            f = (q + .18) / (rings + .18); cx, cy, a, b = hx * (1 - f) + x * f, hy * (1 - f) + y * f, rx * f, ry * f; around = 3.1416 * (3 * (a + b) - np.sqrt(max(0, (3 * a + b) * (a + 3 * b)))); last = q == rings; many = star if q == 0 else int(max(5, round(around / (wide * gap))) * (1.25 if last else 1)); off = h(q, seed, 31)
            for w in sorted(range(many), key=lambda w: -np.sin(6.2832 * (w + off) / many)):
                an = 6.2832 * (w + off + .55 * (h(w, q, seed + 7) - .5)) / many; ux, uy = np.cos(an), np.sin(an); r = 1 + .14 * (h(w, q, seed + 8) - .5) * (1.4 if last else 1); px, py = cx + ux * a * r, cy + uy * b * r; T, _ = s.light(x, y, rx, ry, px, py, **day); own = h(w, q, seed + 3) - .5
                T = float(T) + (vary * 2 * own * (.5 + .5 * min(1, 1.6 * f)) if q else heart * ((w % 2) - .5 + .4 * own)); s.leaf(px, py, ux * rx / ry, uy - droop * (.3 + .7 * f) * (1 - .6 * max(0, uy)), long * (.84 + .32 * h(w, q, seed + 5)) * (1 if q else .8) * (1 + near * (.5 - f)), wide * (.9 + .25 * h(w, q, seed + 6)) * (1 if q else .85) * (1 + near * (.5 - f)), T, part, fat, blunt, root)
    def finish(s, rim=.6):
        """Its gaps filled, what hangs on it by nothing let go, its edge half a step deeper, more where it looks down; and no pixel a tone of its own among others."""
        hole = ndimage.binary_fill_holes(s.on) & ~s.on; big, n = ndimage.label(hole)
        for k in range(1, n + 1):
            m = big == k
            if m.sum() < 60: near = ndimage.binary_dilation(m) & s.on; s.on |= m; s.t[m] = np.median(s.t[near]) - .6
        big, n = ndimage.label(s.on); size = np.bincount(big.ravel()); size[0] = 0; s.on &= big == size.argmax()
        for _ in range(2): n = sum(np.roll(s.on, d, (0, 1)).astype(int) for d in ((1, 0), (-1, 0), (0, 1), (0, -1))); s.on &= ~(s.on & (n < 2))
        down = s.on & (~np.roll(s.on, -1, 0) | ~np.roll(s.on, -1, 1)); up = s.on & (~np.roll(s.on, 1, 0) | ~np.roll(s.on, 1, 1)); s.t[down] -= rim; s.t[up & ~down] -= rim * .4
        for _ in range(2):
            K = np.floor(s.t + .5); P = np.pad(K, 1, constant_values=-9); N = np.stack([P[:-2, 1:-1], P[2:, 1:-1], P[1:-1, :-2], P[1:-1, 2:]]); lone = s.on & (N != K).all(0) & ndimage.binary_erosion(s.on) & ~s.kept; s.t[lone] = np.median(N, 0)[lone]
        return s


def crown(rounds, seed=0, across=96, high=100, rim=.6, **q):
    """The rounds (across, up, half as broad, half as high, lighter), the far ones first."""
    c = Mass(across, high)
    for n, (x, y, rx, ry, l) in enumerate(rounds): c.round(x, y, rx, ry, l, n, seed * 13 + n * 5, **q)
    return c.finish(rim)


ROUND = dict(long=6.4, wide=3.6, step=.62, gap=1.6, vary=1.0, lo=1.9, hi=7.35, power=.68, tilt=1.5, under=1.7, fat=.45, blunt=1.5, root=.9, star=7, heart=.9)          # broad leaves
SMALL = dict(long=4.9, wide=3.5, step=.66, gap=1.5, vary=1.1, lo=1.7, hi=7.35, power=.72, tilt=1.5, under=1.6, fat=.5, blunt=2.1, root=.7, star=6, heart=.9, droop=.45)      # a birch's, small and round
SPIKE = dict(long=9.5, wide=2.9, step=.40, gap=1.15, vary=1.1, lo=1.6, hi=7.4, power=.80, tilt=.9, under=1.2, fat=.34, blunt=1.15, root=.3, star=8, droop=.55, up=.42, side=.10)
PETAL = dict(long=3.9, wide=3.2, step=.66, gap=1.45, vary=1.3, lo=2.2, hi=6.5, power=.74, tilt=1.5, under=1.2, fat=.5, blunt=2.2, root=.5, star=5, droop=.35)

OAK = [
    [(0, 52, 25, 20, 0), (20, 35, 13, 11, -1.0), (-20, 36, 12.5, 11, -.4), (-3, 30, 12, 8.5, -.9)],
    [(4, 55, 22, 19.5, 0), (18, 36, 13, 11, -1.0), (-14, 45, 17, 14.5, 0), (-10, 31, 12, 9, -.7), (5, 29, 11, 8, -1.0)],
    [(13, 48, 19, 16, -.6), (-9, 50, 22, 18, .1), (24, 33, 11, 9.5, -1.2), (-23, 34, 12, 10, -.4), (4, 33, 15, 11, -.7)],
    [(6, 56, 19, 16, -.1), (19, 43, 14, 13, -1.0), (-11, 48, 19, 16.5, 0), (20, 29, 10, 7.5, -1.4), (-18, 31, 12.5, 9.5, -.7), (4, 34, 17, 12.5, -.7)],
]
BIRCH = [
    [(1, 62, 17, 17, 0), (11, 44, 12, 11, -1.0), (-10, 47, 13, 12, -.2), (-6, 36, 11, 8.5, -.8), (6, 35, 11, 8.5, -1.1)],
    [(3, 63, 15, 15, -.1), (-9, 55, 14, 13, .1), (12, 47, 12, 12, -1.0), (-2, 42, 15, 12, -.3), (-11, 36, 9, 7.5, -.8), (9, 35, 9.5, 7.5, -1.2)],
    [(-1, 66, 13, 14, 0), (8, 53, 12, 12, -.8), (-9, 52, 12, 12, 0), (10, 38, 10, 9, -1.2), (-9, 37, 11, 9.5, -.6), (1, 43, 12, 11, -.4)],
    [(-5, 62, 16, 15, 0), (11, 55, 12, 12.5, -.7), (-13, 46, 12, 11, -.3), (4, 43, 16, 13, -.4), (16, 38, 9, 8, -1.3), (-7, 35, 11, 8, -.8)],
]
CHERRY = [
    [(6, 53, 22, 17, 0), (-14, 46, 18, 15, .1), (22, 38, 13, 11.5, -.9), (3, 36, 17, 12, -.4), (-20, 32, 11, 8.5, -.8)],
    [(-1, 57, 22, 18, 0), (16, 42, 15, 13, -.8), (-17, 42, 15, 13, -.1), (1, 36, 16, 11.5, -.4), (14, 30, 9.5, 7.5, -1.2)],
    [(12, 51, 20, 15.5, -.3), (-10, 52, 20, 15.5, .1), (26, 40, 12, 10.5, -1.0), (-24, 39, 13, 11, -.2), (1, 37, 18, 12, -.5), (16, 33, 11, 8.5, -1.1)],
    [(-7, 55, 21, 16.5, .1), (12, 48, 18, 15, -.5), (-20, 39, 13, 11.5, -.3), (4, 36, 17, 12, -.5), (20, 34, 11, 9, -1.1), (-13, 30, 10, 7.5, -.9)],
]
AMBERS = [
    [(0, 52, 26, 20.5, 0), (-18, 36, 14, 11.5, -.3), (18, 35, 13, 11, -.9), (0, 31, 13, 9, -.8)],
    [(4, 54, 22, 20, 0), (18, 37, 14, 12, -.9), (-13, 43, 17, 14.5, 0), (-3, 31, 14, 9.5, -.7)],
    [(12, 48, 20, 16, -.5), (-9, 50, 22, 17.5, .1), (23, 35, 12, 10, -1.1), (-21, 35, 13, 10.5, -.3), (2, 33, 16, 11, -.6)],
    [(5, 55, 20, 17, 0), (19, 43, 14, 13, -.9), (-12, 47, 18, 15.5, 0), (-12, 32, 13, 9.5, -.6), (7, 33, 16, 11.5, -.7)],
]
YOUNG = [[(0, 26, 13, 12, 0), (7, 18, 7.5, 6, -1.0)], [(1, 25, 13.5, 11, 0), (-8, 18, 8, 6.5, -.5)], [(0, 28, 12, 13, 0), (-6, 18, 8, 6, -.6), (6, 18, 7.5, 6, -1.1)], [(-3, 26, 12, 11, 0), (8, 22, 9, 8.5, -.8)]]
DEEP = ramp("#123a3a", "#184a42", "#1f5d49", "#29744e", "#389050", "#51ad4c", "#78c84c", "#a6e05a")
SPIKES = [[(0, 47, 27, 25, 0)], [(1, 50, 24, 27, 0)], [(-1, 45, 29, 22, 0)], [(0, 48, 25, 25, 0), (15, 34, 12, 11, -.9)]]
DROP = dict(oak=4, birch=3, cherry=4, young=1, spike=7)                                                                          # how much lower it sits over its trunk: one looks down on it
LEAN = dict(oak=(1, -1, 0, -2), birch=(1, -2, 1, 2), cherry=(3, -1, -2, -3), young=(.5, -1, 0, 1.5))


# A maple's leaf as it lies, each way: l in the day, m the half turned from it.
STARS = [
    ["....l....", "....l....", "l..lll..m", "llllllmmm", "..lllmm..", "..lllmm..", ".ll...mm.", ".l.....m."],
    [".l.....l.", ".ll...ll.", "..ll.lm..", "..lllmm..", "llllllmmm", "l..llm..m", "....l....", "....m...."],
    ["...l.....", "...ll..l.", "l..lllll.", "lllllmm..", "..lllmmmm", ".lllmm..m", ".l..mm...", ".....m..."],
    [".....l...", ".l..ll...", ".lllll..m", "..lllmmmm", "lllllmm..", "l..lmmmm.", "...ll..m.", "...l....."],
    ["..l...", "l.ll.m", ".lllm.", "..lmm.", ".ll.mm", ".l...."],
    [".l..l.", ".lllm.", "llllmm", "..lmm.", ".ll.m.", "....m."],
    [".l...", ".ll.l", "llllm", "..lmm", ".ll.m", ".l..."],
    ["..l..", "l.l.m", "lllmm", ".lmm.", "ll.mm"],
    [".....l.....", ".....l.....", "....lll....", "l...lll...m", "lllllllmmmm", ".llllllmmm.", "...lllmm...", "..llllmmm..", ".lll...mmm.", ".l.......m."],
    ["..l.....l..", "..ll...ll..", "..lll.llm..", "...lllmm...", ".llllllmmm.", "llllllmmmmm", "l..lllmm..m", "....lmm....", "....lm.....", ".....m....."],
    ["....l......", "....ll...l.", "l...lll.ll.", "lll.lllll..", ".lllllmm...", "...lllmmmmm", "..lllmmmm.m", ".lll..mm...", ".l....mm...", ".......m..."],
]


def star(c, x, y, which, tone, part, throw=2.0, half=0.):
    """One of them laid where it is, its shade on what lies under it."""
    A = np.array([list(r) for r in STARS[which]]); g = A != "."; H, W = g.shape; a0, b0 = int(round(c.oy - .5 - y)) - H // 2, int(round(x + c.ox - .5)) - W // 2; M, L = np.zeros_like(c.on), np.zeros_like(c.on)
    for a, b in np.argwhere(g):
        i, j = a0 + a, b0 + b
        if 0 <= i < c.H and 0 <= j < c.W: M[i, j] = True; L[i, j] = A[a, b] == "m"
    shade = (np.roll(np.roll(M, 1, 0), 1, 1) | np.roll(M, 1, 0) | np.roll(M, 1, 1)) & ~M & c.on; c.t[shade] = np.maximum(np.minimum(c.t[shade], tone - min(throw, .30 * tone + .6)), .2); c.on |= M; c.t[M] = tone; c.t[L] = tone - half; c.part[M] = part; c.kept |= M


def maple(rounds, seed=0, near=(0, 4), deep=(0, 6), across=96, high=100, lo=1.5, hi=7.2, vary=1.7, rim=.5, far=(6.0, 6.8, 8.6), half=.5, inside=2.2, power=.85, tilt=1.4):
    """Leaves one can tell, over the dark inside of the crown: round by round from the far to the near, in each the deep ones first and then those in the day."""
    c = Mass(across, high); n = 0
    for part, (x, y, rx, ry, l) in enumerate(rounds):
        c.behind(x, y, rx, ry, 1.6); q = dict(lo=lo + l, hi=hi + l, up=.26, side=.16, tilt=tilt, power=power); L, _ = c.light(x, y, rx, ry, c.X, c.Y, **q); m = np.hypot((c.X - x) / (rx - 2.4), (c.Y - y) / (ry - 2.2)) < 1; c.on |= m; c.t[m] = np.maximum(L[m] - inside, .2)
        for layer, apart in enumerate(far):
            got = []
            for k in range(900):
                a, b = (2 * h(k, seed + part * 7, 61 + layer) - 1) * rx, (2 * h(k, seed + part * 7, 71 + layer) - 1) * ry; r = np.hypot(a / rx, b / ry)
                if r > (1.0, .88, .70)[layer] or any((a - u) ** 2 + (b - v) ** 2 < apart * apart for u, v, _ in got): continue
                got.append((a, b, k))
            for a, b, k in sorted(got, key=lambda g: -g[1]): T, _ = c.light(x, y, rx, ry, x + a, y + b, **q); star(c, x + a, y + b, (near if layer else deep)[0] + int(h(k, seed, 82) * ((near if layer else deep)[1] - (near if layer else deep)[0])), float(T) + (-.9, 0., .5)[layer] + vary * (h(k, seed + part, 83 + layer) - .5), n, half=half); n += 1
    return c.finish(rim)


KINDS = dict(oak=(OAK, ROUND, "oak"), birch=(BIRCH, SMALL, "birch"), cherry=(CHERRY, PETAL, "cherry"), young=(YOUNG, dict(ROUND, long=5.3, wide=3.1, step=.6, star=6), "young"), spike=(SPIKES, SPIKE, "oak"))


SEEDS = dict(oak=(29, 41, 53, 17), birch=(3, 3, 53, 29), cherry=(53, 53, 67, 53), young=(41, 41, 53, 53), spike=(3, 4, 5, 6), amber=(26, 19, 26, 12))   # the finest of several throws of each, picked by eye


def placed(rounds, kind, stem, k): return [(x + LEAN[stem][k], y - DROP[kind], a, b, l) for x, y, a, b, l in rounds[k]]


def tree(kind, k, tones):
    rounds, leaf, stem = KINDS[kind]; small = kind == "young"; return over(crown(placed(rounds, kind, stem, k), seed=SEEDS[kind][k], across=56 if small else 96, high=64 if small else 100, **leaf), tones, stems(stem, k))


def broadleaf(k, tones=GREEN): return tree("oak", k, tones)
def slender(k, tones=SILVERBIRCH): return tree("birch", k, tones)
def sapling(k, tones=GREEN): return tree("young", k, tones)
def spiky(k, tones=DEEP): return tree("spike", k, tones)
def blooming(k, tones=ROSE): return flowered(tree("cherry", k, tones), 11, k + 3)
def autumn(k, tones=AMBER): return over(maple(placed(AMBERS, "oak", "oak", k), seed=SEEDS["amber"][k]), tones, stems("oak", k))


if __name__ == "__main__":
    from crowns import board
    what = sys.argv[2] if len(sys.argv) > 2 else "oak"; make = dict(oak=broadleaf, birch=slender, gold=lambda k: slender(k, GOLD), cherry=blooming, amber=autumn, young=sapling, spike=spiky)[what]; print(board([(make(k), 13) for k in range(4)], sys.argv[1], zoom=7, apart=44 if what == "young" else 68, high=56 if what == "young" else 96))
