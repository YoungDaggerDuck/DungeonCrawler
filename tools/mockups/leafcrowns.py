# The crowns of the trees that bear leaves (decision 0276; 1 January 2027, the owner: "They look like some shapes plasted on top of each other but not as coherent lush leafy crowns!", and then, of a tree in a picture licensed to him: "This one in particular is landing that 3D dome very well! Try to make some with heavy inspiration from that!").
#
# A crown is a dome or two with a few small ones at its foot. A dome has a heart high up in it, a little toward the day, and every leaf grows out from there: each a golden turn on from the last, as leaves stand on a shoot, so that it lies in the gap between those before it. A leaf is one small lens of one tone, a step lighter than the ground it lies on, with a fine line of that ground round it; and the ground sinks evenly from the heart to the edge, which is what makes it round. On the far side the leaves lie close and short, toward us they are long and hang. There is no line round a crown: its edge is the tips of its last leaves, a step deeper than they would be. It sits low over its trunk, since one looks down on it.
#
# The trunks are stems.py's, the palms and spruces trees.py's. To look at them: PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/leafcrowns.py out.png [oak|birch|gold|cherry|amber|young]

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

F, TURN, ROUND = np.float64, 2.39996, 6.2832
GREEN = ramp("#1e4039", "#27543f", "#336845", "#44804a", "#5c9a4e", "#7cb855", "#a6d565")
SILVER = ramp("#184f41", "#21644c", "#2f8059", "#45a266", "#6dc07a", "#9cda98", "#cdf0ba")   # (a birch's)
GOLD = ramp("#5e3520", "#7f4c1f", "#a86c24", "#cf982d", "#ecbd3e", "#f9dc64", "#fff0ac")
ROSE = ramp("#85345f", "#a64571", "#c6618b", "#e184a8", "#f3aac2", "#fcd0dc", "#fff3f4")
AMBER = ramp("#54262f", "#7a312c", "#a3452a", "#cb602b", "#ea8636", "#fbb04a", "#ffd776")
MAPLE = [   # a maple's leaf as it lies, each way
    ["....#....", "....#....", "#..###..#", "#########", "..#####..", "..#####..", ".##...##.", ".#.....#."],
    [".#.....#.", ".##...##.", "..##.##..", "..#####..", "#########", "#..###..#", "....#....", "....#...."],
    ["...#.....", "...##..#.", "#..#####.", "#######..", "..#######", ".#####..#", ".#..##...", ".....#..."],
    [".....#...", ".#..##...", ".#####..#", "..#######", "#######..", "#..#####.", "...##..#.", "...#....."],
]


class Crown:
    """What the domes are laid on, from the far to the near. Places are pixels from the middle of the tree's foot, across and up; a tone is a step of the ramp, 0 the deepest."""
    def __init__(s, across=96, high=104, foot=12):
        s.W, s.H, s.ox, s.oy = across, high, across // 2, high - foot; s.on, s.t = np.zeros((high, across), bool), np.zeros((high, across), F); yy, xx = np.mgrid[0:high, 0:across]; s.X, s.Y = xx - s.ox + .5, s.oy - yy - .5

    def lens(s, x, y, dx, dy, long, wide, tone, fat=.45, root=.9, tip=1.0, grip=.5):
        """A leaf: where it is held (`grip`, how far along it), which way it points, how long and broad; where along it is broadest, and how its two ends run out (less is blunter)."""
        d = np.hypot(dx, dy); dx, dy = dx / d, dy / d; u, v = (s.X - x) * dx + (s.Y - y) * dy, (s.X - x) * dy - (s.Y - y) * dx; q = u / long + grip
        w = wide / 2 * np.where(q < fat, np.clip(q / fat, 0, 1) ** root, np.clip((1 - q) / (1 - fat), 0, 1) ** tip); m = (q > 0) & (q < 1) & (np.abs(v) < np.maximum(w, .5)); s.on |= m; s.t[m] = tone

    def maple(s, x, y, which, ground, more):
        """A maple's leaf where a leaf goes, what it lies on deeper round it, most below it and to its right."""
        A = np.array([list(r) for r in MAPLE[which]]) == "#"; a0, b0 = int(round(s.oy - .5 - y)) - A.shape[0] // 2, int(round(x + s.ox - .5)) - A.shape[1] // 2; M = np.zeros_like(s.on)
        for a, b in np.argwhere(A):
            if 0 <= a0 + a < s.H and 0 <= b0 + b < s.W: M[a0 + a, b0 + b] = True
        near = ndimage.binary_dilation(M) & ~M & s.on; s.t[near] = np.minimum(s.t[near], ground); low = (np.roll(np.roll(M, 1, 0), 1, 1) | np.roll(M, 1, 0)) & ~M & s.on; s.t[low] = max(ground - 1.0, .2); s.on |= M; s.t[M] = ground + more

    def dome(s, x, y, rx, ry, seed, top=6.0, ground=4.9, fall=3.0, tilt=.9, aside=.42, up=.34, side=.12, wide=3.5, gap=1.45, long=1.35, droop=.5, own=.2, rays=8, star=7.5, more=.12, behind=1.6, even=1.2, spread=.54, fat=.45, root=.9, tip=1.0, tips=7.0, teeth=4.6, hang=1.4, inset=2.0, maple=False):
        """
        A dome of leaves. `top`, `ground`, `fall`: the tone of its heart, of what the leaves round that lie on, and how much that sinks to the edge; `tilt`, `aside`: how much less below than above, and on the side away from the day; `up`, `side`: how far its heart is from its middle; `wide`, `long`, `gap`: a leaf, and the room it has;
        `droop`: how much the leaves hang; `own`: how much each goes its own way; `rays`, `star`: the leaves of the heart; `more`: how many leaves are two steps lighter than their ground; `behind`: how deep the shade is on what lies behind it; `tips`, `teeth`, `hang`: the leaves of its edge, how long, how far apart, and how much they hang.
        """
        if s.on.any(): far = (np.hypot((s.X - x) / rx, (s.Y - y) / ry) - 1) * min(rx, ry); broad = 3.2 * ((s.Y < y) * .5 + .7); m = s.on & (far < broad); s.t[m] -= behind * np.clip(1 - np.clip(far[m], 0, 9) / broad[m], 0, 1)
        hx, hy = x - side * rx, y + up * ry; cx, cy = (x - hx) / rx, (y - hy) / ry

        def reach(a):
            """How far it is from the heart to the edge, that way."""
            ux, uy = np.cos(a) / rx, np.sin(a) / ry; A = ux * ux + uy * uy; B = ux * cx + uy * cy; return (B + np.sqrt(np.maximum(B * B - A * (cx * cx + cy * cy - 1), 1e-6))) / A

        def light(px, py):
            """The tone of what the leaves lie on at a place."""
            dx, dy = px - hx, py - hy; d = np.hypot(dx, dy); f = np.clip(d / reach(np.arctan2(dy, dx)), 0, 1.2); return ground - fall * f ** even + f * (tilt * dy - aside * dx) / np.maximum(d, 1e-3)
        m = np.hypot((s.X - x) / (rx - inset), (s.Y - y) / (ry - inset)) < 1; s.on |= m; s.t[m] = light(s.X[m], s.Y[m]) - .2
        # its edge: the tips of the last leaves, out past the round, evenly along it
        A = np.linspace(0, ROUND, 721); R = reach(A); run = np.concatenate([[0], np.cumsum(np.hypot(np.diff(R * np.cos(A)), np.diff(R * np.sin(A))))]); many = int(3.1416 * (rx + ry) / teeth); off = h(seed * 3 + 1, 5, 9)
        at = [(float(np.interp((q + off + own * 2.4 * (h(q, seed * 3 + 1, 7) - .5)) / many % 1.0 * run[-1], run, A)), q) for q in range(many)]
        for a, q in sorted(at, key=lambda g: -np.sin(g[0])):
            r = float(np.interp(a, A, R)) - 1.2; px, py = hx + np.cos(a) * r, hy + np.sin(a) * r; nx, ny = (px - x) / rx, (py - y) / ry; d = np.hypot(nx, ny); nx, ny = nx / d, ny / d
            s.lens(px, py, nx, ny - droop * hang * (1 - .7 * max(0, ny)), tips * (.62 + .85 * h(q, seed, 27)), 2.5 + 1.3 * h(q, seed, 28), float(light(px, py)) + .2 + .25 * (h(q, seed, 29) - .5), .40, .6, .9, .40)
        # its leaves, the outer ones first
        many = int(3.1416 * rx * ry / (wide * gap * wide * long)); first = 0 if maple else max(2, int(many * (star * .55 / min(rx, ry)) ** 2))
        for i in range(many - 1, first - 1, -1):
            f = ((i + .5) / many) ** spread * .97; a = (i * TURN + h(seed, 5, 9) * 6.28 + own * (h(i, seed, 7) - .5)) % ROUND; r = float(np.interp(a, A, R)); ux, uy = np.cos(a), np.sin(a); d = r * f * (1 + own * .25 * (h(i, seed, 13) - .5)); px, py = hx + d * ux, hy + d * uy
            L = float(light(px, py)); g = np.floor(L + .5); lighter = 1 + (h(i, seed, 21) < more + .5 * (L - g))
            if maple: s.maple(px, py, int(h(i, seed, 41) * len(MAPLE)), g, lighter); continue
            near = 1.14 - .34 * f; flat = .62 + .38 * r / max(rx, ry) if uy > 0 else 1.0; w, l = wide * near * (.88 + .26 * h(i, seed, 17)), wide * long * 1.55 * near * flat * (.88 + .26 * h(i, seed, 15)); dy = uy - droop * f * (1 - .5 * max(0, uy))
            s.lens(px, py, ux, dy, l + 2.0, w + 2.0, g, fat, root, tip); s.lens(px, py, ux, dy, l, w, g + lighter, fat, root, tip)
        # its heart: leaves that run together
        for q in range(0 if maple else rays):
            a = ROUND * (q + .35 * (h(q, 3, seed + 23) - .5) + h(seed, 6, 9)) / rays; l = star * (.75 + .6 * h(q, 4, seed + 25)) * (.55 + .45 * float(np.interp(a % ROUND, A, R)) / max(rx, ry)); s.lens(hx + np.cos(a) * l * .45, hy + np.sin(a) * l * .45, np.cos(a), np.sin(a), l, wide * .95, top, .40, .5, 1.0)

    def finish(s, rim=.65):
        """Its gaps filled, what hangs on it by nothing let go, its edge a step deeper where it looks down and less so where it looks up; and no pixel a tone of its own among others."""
        gap = ndimage.binary_fill_holes(s.on) & ~s.on; s.on |= gap; s.t[gap] = .4
        for _ in range(2): n = sum(np.roll(s.on, d, (0, 1)).astype(int) for d in ((1, 0), (-1, 0), (0, 1), (0, -1))); s.on &= ~(s.on & (n < 2))
        down = s.on & (~np.roll(s.on, -1, 0) | ~np.roll(s.on, -1, 1)); up = s.on & (~np.roll(s.on, 1, 0) | ~np.roll(s.on, 1, 1)); s.t[down] -= rim; s.t[up & ~down] -= rim * .6
        for _ in range(2): K = np.floor(s.t + .5); P = np.pad(K, 1, constant_values=-9); N = np.stack([P[:-2, 1:-1], P[2:, 1:-1], P[1:-1, :-2], P[1:-1, 2:]]); lone = s.on & (N != K).all(0) & ndimage.binary_erosion(s.on); s.t[lone] = np.median(N, 0)[lone]
        s.t = np.maximum(s.t, 0); return s


def crown(rounds, seed=0, rim=.65, **q):
    """The domes (across, up, half as broad, half as high, what it has of its own), the far ones first."""
    c = Crown()
    for n, (x, y, rx, ry, own) in enumerate(rounds): c.dome(x, y, rx, ry, seed * 17 + n * 5, **{**q, **own})
    return c.finish(rim)


def low(l=0., **q): return dict(dict(top=5.0 + l, ground=4.1 + l, fall=2.4, star=4.6, rays=6, up=.24, tips=5.5, inset=1.6), **q)   # a small one at the foot of a crown, so much lighter
def next_(l=0., **q): return dict(dict(top=5.5 + l, ground=4.6 + l, fall=2.6, star=5.5, rays=7, up=.28), **q)                     # a second dome beside the great one


FINE = dict(wide=3.0, long=1.3, teeth=4.0, tips=6.0)
BROAD = [
    ([(8, 48, 24, 23, {}), (-15, 38, 17, 16, next_()), (21, 28, 11, 9.5, low(-.6)), (1, 24, 13, 9, low(-.5))], 2, 7),
    ([(0, 46, 27, 24.5, {}), (-19, 30, 13, 11.5, low(.2)), (19, 29, 13, 11, low(-.5)), (0, 23, 14, 9, low(-.6))], 0, 3),
    ([(-7, 48, 24, 22, {}), (15, 41, 18, 16, next_(-.3)), (-21, 30, 12, 10.5, low()), (2, 25, 15, 9.5, low(-.5))], 1, 11),
]
BIRCHES = [
    ([(3, 59, 15.5, 16.5, {}), (-9, 46, 14, 13.5, next_()), (12, 42, 12.5, 12, low(-.3)), (1, 32, 13.5, 9.5, low(-.3))], 0, 67),
    ([(-2, 62, 13.5, 14.5, {}), (9, 50, 13, 13, next_(-.3)), (-9, 44, 13.5, 13, next_(.1)), (8, 34, 11, 9, low(-.6)), (-6, 32, 11.5, 9, low(-.2))], 2, 29),
    ([(0, 55, 17.5, 17.5, {}), (-12, 39, 11.5, 11, low(.3)), (12, 39, 12, 11, low(-.4)), (0, 31, 12.5, 8.5, low(-.3))], 1, 41),
]
CHERRIES = [
    ([(8, 50, 23, 20, {}), (-15, 41, 18, 16, next_()), (22, 31, 12, 10.5, low(-.4)), (1, 28, 15, 10, low(-.3))], 0, 17),
    ([(-8, 48, 21.5, 18, {}), (14, 45, 19, 16.5, next_(-.1)), (-25, 33, 12, 10.5, low(.2)), (25, 31, 11.5, 10, low(-.5)), (1, 28, 15, 10, low(-.3))], 2, 17),
    ([(0, 54, 20.5, 19, {}), (-16, 38, 15, 14, next_(-.1)), (16, 37, 15, 13.5, next_(-.5)), (0, 28, 14.5, 10, low(-.3))], 1, 29),
]
MAPLES = [([(7, 48, 23, 21, {}), (-14, 39, 17, 15.5, next_()), (21, 30, 11.5, 10, low(-.4)), (1, 26, 14.5, 9.5, low(-.4))], 2, 5)]
SAPLINGS = [([(0, 26, 13, 12, {}), (8, 17, 7.5, 6, low(-.4))], 0, 3), ([(1, 24, 13.5, 11, {}), (-9, 17, 7.5, 6, low())], 1, 4), ([(0, 27, 12, 13, {}), (-6, 17, 8, 6, low()), (7, 17, 7, 6, low(-.5))], 2, 5), ([(-3, 25, 12, 11, {}), (8, 21, 9, 8.5, low(-.1))], 3, 6)]
LEAN = dict(oak=(1, -1, 0, -2), birch=(1, -2, 1, 2), cherry=(3, -1, -2, -3), young=(.5, -1, 0, 1.5))   # how far to a side a crown lies over its trunk, which leans
KINDS = dict(
    oak=(BROAD, "oak", GREEN, FINE),
    birch=(BIRCHES, "birch", SILVER, dict(rim=.3, fall=2.8, wide=2.9, long=1.2, root=.5, tip=.65, gap=1.42, star=5.5, rays=6, teeth=3.8, tips=5.5)),
    cherry=(CHERRIES, "cherry", ROSE, dict(wide=2.9, long=1.1, root=.45, tip=.55, gap=1.42, star=5.5, rays=7, teeth=3.6, tips=5.0)),
    amber=(MAPLES, "oak", AMBER, dict(maple=True, wide=5.7, long=1.12, gap=1.48, behind=2.2, teeth=5.5, tips=5.5)),
    young=(SAPLINGS, "young", GREEN, dict(FINE, star=4.5, rays=7, tips=5.0)))


def tree(kind, k, tones=None, seed=None, **more):
    """A tree of a kind, one of its designs: its crown over its trunk. (The cherry with single flowers on it.)"""
    sets, stem, own, leaf = KINDS[kind]; rounds, trunk, grown = sets[k]; rounds = [(x + (LEAN[stem][trunk] if kind != "oak" else 0), *q) for x, *q in rounds]
    t = over(crown(rounds, seed=grown if seed is None else seed, **{**leaf, **more}), own if tones is None else tones, stems(stem, trunk)); return flowered(t, 11, k + 3) if kind == "cherry" else t


def autumn(k):
    """Three in autumn: a maple, one with plain leaves in rust red, and a golden one."""
    return tree("amber", 0) if k == 0 else tree("oak", 2, AMBER) if k == 1 else tree("oak", 1, GOLD)


if __name__ == "__main__":
    from crowns import board
    from PIL import Image
    R = []
    for what in (sys.argv[2] if len(sys.argv) > 2 else "oak").split(","):
        small = what == "young"; board([(tree("birch", k, GOLD) if what == "gold" else autumn(k) if what == "amber" else tree(what, k), 13) for k in range(4 if small else 3)], sys.argv[1], zoom=7, apart=44 if small else 72, high=54 if small else 92); R.append(Image.open(sys.argv[1]).convert("RGB").copy())
    o = Image.new("RGB", (max(i.width for i in R), sum(i.height + 6 for i in R)), (20, 18, 24)); y = 0
    for i in R: o.paste(i, (0, y)); y += i.height + 6
    o.save(sys.argv[1]); print(o.size)
