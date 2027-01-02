# What grows on the palm isle, and the corals about it, gone over on 1 January 2027 (the owner: "take a round realle reviewing and stress testing all designs etc."): bananas with leaves like paddles, shield leaf with its great hearts on stalks, a pineapple one sees for one, hibiscus, and corals that are each something of its own. The great fig, the hammock and the rock were good.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/far/tropics.py <out.png> [banana|shield|pineapple|hibiscus|gold|coral]

import os
import sys

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__)); MOCK = os.path.dirname(HERE); sys.path[:0] = [HERE, MOCK]
import numpy as np  # noqa: E402
import stems as S  # noqa: E402
from brush import field  # noqa: E402
from greenery import Plant  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402
from trees import Crown, over, pad  # noqa: E402
from solid import join, limbs, seen  # noqa: E402

F = np.float64
PADDLE = ramp("#1f4d3c", "#296343", "#397c47", "#54984a", "#7bb552", "#a8d05c", "#d3e673", "#f0f6a6")
SHEATH = ramp("#3c3a2c", "#55522f", "#737036", "#949045", "#b3ad5c", "#d0c97e", "#e8e2a8")
LEAVES = [   # of each banana plant, the far ones first: (by way of, to, half as broad, lighter or darker), from its head
    [((-5, 12), (-12, 17), 4.4, -.1), ((6, 13), (13, 15), 4.4, -.6), ((1, 13), (3, 22), 4.6, .1), ((-10, 9), (-21, 4), 4.6, .3), ((11, 9), (21, 1), 4.6, -.3), ((-7, 5), (-14, -6), 4.4, .5), ((8, 5), (15, -8), 4.4, 0)],
    [((7, 12), (14, 19), 4.4, -.5), ((-3, 13), (-6, 22), 4.6, .1), ((-9, 11), (-18, 12), 4.5, .1), ((12, 8), (22, 5), 4.6, -.3), ((-10, 5), (-20, -4), 4.6, .5), ((5, 4), (10, -9), 4.4, .1)],
    [((-6, 13), (-11, 20), 4.5, 0), ((4, 14), (8, 22), 4.5, -.3), ((11, 10), (20, 10), 4.5, -.5), ((-11, 8), (-21, 7), 4.6, .3), ((9, 5), (18, -5), 4.6, -.1), ((-5, 3), (-9, -10), 4.4, .5)],
]


def banana(k, bears=True):
    """A banana plant: a stem of old sheaths rolled round each other, and from its head leaves like paddles, as long as a man, that rise and hang over, torn here and there by the wind; two of the three bear, a bunch of yellow fingers and the red heart under it, below the leaves."""
    tall = (19, 17, 20)[k]; lean = (1.6, -1.8, .6)[k]; y0 = -3.0
    def f(x, y, z): return limbs((x, y, z), [(0, y0, -2, 4.6), (lean * .2, y0, 4, 4.0), (lean * .7, y0, 12, 3.3), (lean, y0, tall + 2, 2.7)], 1.2)
    def dress(x, y, z, n): u = x - lean * z / tall; th = np.arctan2(y - y0, u); return -1.1 * (np.abs(np.mod(th * 1.6 + z * .11, 1.0) - .5) < .10) - .9 * (np.abs(np.mod(z + 1.2 * np.sin(th * 2), 7.0) - 3.5) < .42) * (z > 3) - 1.0 * np.clip(1 - z / 2.5, 0, 1)
    t = seen(f, 20, 14, 6, tall + 8, SHEATH, dress, fine=4, base=.8, sun=3.7, fill=1.3, close=1.2, shade=.45, cast=False, stride=.8, steps=80); c = Crown(64, 76, 12); hx, hy = lean, tall + 4.0
    for n, (m, e, w, l) in enumerate(LEAVES[k]): pad(c, [(hx, hy), (hx + m[0], hy + m[1] * .9), (hx + e[0], hy + e[1] * .9)], w, l, k * 9 + 5, n, soft=4.9, torn=True)
    c.edge(.5); c.tidy(); s = over(c, PADDLE, t)
    if k != 1 and bears:                                                                                              # the bunch: rows of fingers that point up, and the heart on its stalk; under every leaf
        B = np.asarray(ramp("#7c5a1e", "#b88a24", "#e2b832", "#f7da58", "#fff2a0"), F); R = np.asarray(ramp("#4c1f34", "#76294a", "#a23c5c", "#cc6076"), F); side = 1 if k == 0 else -1; x0 = int(round(s.ox + hx + side * 3)); y1 = int(s.oy - hy + 5)
        for j, row in enumerate([".yY.", "yYyY", "YyYy", "yYyo", "YyYo", ".yo."]):
            for i, ch in enumerate(row):
                a, b = y1 + j, x0 - 2 + i
                if ch != "." and not (s.leafy[a, b]): s.on[a, b] = True; s.rgb[a, b] = B[dict(y=2, Y=3, o=1)[ch]] * (1 if i < 3 else .9)
        for j, (row, t_) in enumerate((("s", 0), ("s", 0), ("rR", 0), ("rR", 0), (".r", 0))):
            for i, ch in enumerate(row):
                a, b = y1 + 6 + j, x0 - 1 + i
                if ch != "." and not s.leafy[a, b]: s.on[a, b] = True; s.rgb[a, b] = dict(s=np.array([124, 128, 58]), r=R[1], R=R[2])[ch]
    return s


TARO = ramp("#14393f", "#1b4f50", "#25685d", "#37856a", "#549f76", "#82bb88", "#b9d8a6")
EAR = {   # a leaf of it each way it hangs: b where the light is on it, l its body, m the half that looks away, d its edge there, v its ribs
    "down": ["..bbb.bbm..", ".bbllbbllm.", "bblllvlllmm", "bllllvllmmm", "blvllvllvmd", "bllvlvlvmmd", ".lllvvvmmd.", ".mlllvmmmd.", "..mllvmmd..", "...mlvmd...", "....mvd....", ".....d....."],
    "side": [".......bbb..", "....bbbllbb.", "..bbllvlllbb", ".blllvllvllb", "bvvvvvvvvvv.", "lmmmlvmmvmmm", ".dmmmmvmmmmd", "...ddmmmmmd.", "......dddd.."],
    "slant": ["......bbbb.", "....bblllbb", "..bbllvlllb", ".bllllvllvl", ".bllvllvlv.", "blllvlvvmmm", "blvllvvmmmd", "llvvvmmvmd.", "mlvmmvmmmd.", "mvmmmmmdd..", "vmdddd.....", "d.........."],
    "up": [".....b.....", "....bbm....", "...bblmm...", "..bbllvmm..", ".bbllvlmmm.", ".blvllvmvmd", "bblllvlmmmd", "bllvlvlvmmd", "bbllvvvmmmd", ".bbllvlmmd.", "..bbl.mmd.."],
}
HEARTS = [   # each: which way, across, up, lighter or darker, turned over; the far ones first
    [("up", -4, 14, -.3, 0), ("side", 7, 12, -.4, 1), ("side", -8, 6, .2, 0), ("slant", 7, 2, -.2, 1), ("down", -1, 1, .3, 0)],
    [("up", 3, 14, -.4, 0), ("side", -7, 12, 0, 0), ("slant", -6, 1, .3, 0), ("side", 8, 5, -.3, 1), ("down", 1, 0, .2, 0)],
    [("up", 0, 15, -.3, 0), ("slant", -7, 7, .1, 0), ("slant", 7, 6, -.3, 1), ("down", 0, 0, .3, 0)],
]


def shield(k):
    """Shield leaf: hearts as broad as a shield on stalks of their own, each hanging with its tip down and out, a pale rib down it and others from that to its edge, one half of it in the light."""
    p = Plant(50, 50, 10); tone = dict(b=4.7, l=3.7, m=2.5, d=1.6, v=5.2)
    p.lay((np.abs(p.X) < 2.0) & (p.Y > 0) & (p.Y < 12), np.full(p.t.shape, 1.0, np.float32))
    for name, x, y, l, turned in HEARTS[k]:
        rows = [r[::-1] for r in EAR[name]] if turned else EAR[name]; M, T = np.zeros_like(p.on), np.zeros_like(p.t)
        for b, r in enumerate(rows):
            for a, c in enumerate(r):
                if c != ".": i_, j_ = p.oy - y - len(rows) + b, p.ox + x - len(r) // 2 + a; M[i_, j_] = True; T[i_, j_] = tone[c] + l - (.8 if turned and c in "blv" else 0)
        p.lay(M, T, 0, .2, True)
    return p.bare().sheet(TARO)


SPIKY = ramp("#17403f", "#1f5650", "#2a6f5e", "#3f8c69", "#65ac74", "#98cc86", "#d0e9ae")
RIND = ramp("#6e3a1c", "#a25c20", "#cf8a28", "#eeb53a", "#fbd968", "#fff0a8", "#fffbe0")
PINE = ["..r.L.r..", "..LrlrL..", ".r.LlL.r.", "..rlLlr..", "...lLl...", "..yYYyo..", ".yYoYoYo.", ".YoYeoYo.", "yoYoYoYod", "YoYeoYoyd", "yoYoYoyod", "YoYoeoyod", ".yoYoyod.", ".oyoyodd.", "..ooodd.."]


def pineapple(k):
    """A pineapple on its own plant: stiff leaves with pale edges out to every side, and in the middle of them the fruit, scaled, as large as a head, with its tuft."""
    p = Plant(); flip = -1 if k == 1 else 1; j = lambda n: h(n, k, 811) - .5
    for x, y, b in ((-8.2, 10.5, -.3), (8.6, 9.6, -.7), (-4.4, 13.0, -.5), (5.0, 12.4, -.8)): p.leaf([(x * .16, 1), (x * .5, y * .78), (x * flip + j(x), y + 1.4 * j(y))], 3, b, 1.0, dark=.30, thin=.50)
    x0, y1 = (0, 1, -1)[k], (22, 20, 23)[k]; tones = dict(d=1, o=2, y=3, Y=4, e=5)
    M, T, L = np.zeros_like(p.on), np.zeros_like(p.t), np.zeros_like(p.pal)
    for a, row in enumerate(PINE):
        for b, c in enumerate(row[::flip]):
            if c == ".": continue
            i, q = p.oy - y1 + a, p.ox + x0 - 4 + b; M[i, q] = True; L[i, q] = 0 if c in "rlL" else 1; T[i, q] = dict(r=2.2, l=3.4, L=4.8)[c] if c in "rlL" else tones[c]
    p.on |= M; p.t[M] = T[M]; p.pal[M] = L[M]
    for x, y, b in ((-9.4, 4.4, .4), (9.6, 3.8, 0), (-5.6, 1.4, .6), (6.0, 1.2, .2), (-2.4, 4.6, .5), (2.8, 4.2, .2)): p.leaf([(x * .10, 2.6), (x * .5, 5.4 if abs(x) > 4 else 6), (x * flip + j(x + 3), y + j(y + 5))], 3, b - .1, 1.0, dark=.22, thin=.50)
    return p.bare().sheet(SPIKY, RIND)


SHRUB = ramp("#1c4a38", "#255f40", "#337847", "#4c944e", "#72b15a", "#a3cd6c", "#d2e690")
RED = ramp("#5c1430", "#8e1f3c", "#c02f48", "#e24c58", "#f47c78", "#fbb0a2", "#ffe0d2")
GOLD = ramp("#7a3a14", "#b05a18", "#dc8422", "#f6ae34", "#fecf58", "#ffe792", "#fff8d0")
FLOWER = [["..lL.lb..", ".lLLbLbb.", ".bLbdbLb.", "lLLdedbLl", "LLbdcYbLb", "lbbLbbYbl", ".bLLbLbb.", "..lb.bl.."], ["..bL.L...", ".LLbLLb..", "lLLbdbLb.", "bLbdedLLb", "lbLbcbYLb", ".LLbLbbY.", ".bLb.LLb.", "..b...b.."]]
SIDEWAYS = ["..lL...", ".LLbl..", "lLbbLb.", "bLLbbLY", ".bbLbbY", "..bbb.."]


TOOTHED = {"l": ["..bb..", ".bbllb", "bllllm", "iiiimm", ".mmmd.", "..d..."], "d": [".lmm.", "bllmm", "bllmd", ".blm.", ".blm.", "..m.."], "u": ["..b..", ".bll.", "bbllm", "bblmm", ".lmd.", "..d.."], "a": ["...bb.", ".bbllb", "bbllmm", "bllmm.", "lmmd..", ".d...."]}


def hibiscus(k, pal=None):
    """Hibiscus: flowers as broad as two hands, five petals that lie a little over each other, dark at the heart, and the long yellow tongue that stands out of it; over toothed leaves, each whole."""
    p = Plant(); tone = dict(b=4.4, l=3.5, m=2.6, d=1.8, i=1.5)
    def leaf(name, x, y, back, flip=False):
        rows = [r[::-1] for r in TOOTHED[name]] if flip else TOOTHED[name]; M, T = np.zeros_like(p.on), np.zeros_like(p.t)
        for b, r in enumerate(rows):
            for a, c in enumerate(r):
                if c != ".": i_, j_ = p.oy - int(y) - len(rows) + b, p.ox + int(x) - len(r) // 2 + a; M[i_, j_] = True; T[i_, j_] = tone[c] + back - (.8 if flip and c in "bl" else 0)
        p.lay(M, T, 0, .1, True)
    p.lay((np.abs(p.X) < 2.4) & (p.Y > 0) & (p.Y < 8), np.full(p.t.shape, .8, np.float32))
    for what in ([("u", -2, 7, -.3), ("a", 4, 7, -.3, True), ("l", -6, 4, .1), ("l", 6, 3, 0, True), ("l", -4, 0, .3), ("d", 3, -1, .1)], [("a", -4, 7, -.2), ("u", 2, 7, -.3), ("l", 6, 4, -.1, True), ("l", -6, 3, .2), ("d", -2, -1, .3), ("l", 4, 0, .1, True)], [("u", 1, 8, -.3), ("l", -6, 5, 0), ("l", 6, 4, -.1, True), ("a", -4, 1, .3), ("d", 2, -1, .2), ("a", 5, 0, 0, True)])[k]: leaf(*what)
    at = [[(-3.0, 14.4, 0), (5.0, 9.6, 2)], [(2.6, 14.6, 1), (-5.4, 9.0, 2), (6.4, 7.0, 3)], [(-4.6, 11.4, 1), (4.0, 15.2, 0)]][k]; tones = dict(d=1, b=2.6, l=3.6, L=4.6, e=.2, c=5, Y=6)
    for x, y, what in at:
        rows = FLOWER[what] if what < 2 else ([r[::-1] for r in SIDEWAYS] if x < 0 else SIDEWAYS) if what == 2 else [".l", "bL", "bb"]; p.stamp([r for r in rows], x, y, tones, 1)
    s = p.bare().sheet(SHRUB, pal if pal is not None else RED); Y = (np.array([255, 214, 88]), np.array([255, 240, 170]))
    for x, y, what in at:
        rows = FLOWER[what] if what < 2 else ([r[::-1] for r in SIDEWAYS] if x < 0 else SIDEWAYS) if what == 2 else []
        for a, row in enumerate(rows):
            for b, c in enumerate(row):
                if c in "cY": s.rgb[p.oy - int(round(y)) - len(rows) // 2 + a, p.ox + int(round(x)) - len(row) // 2 + b] = Y[c == "Y"] if pal is None else (np.array([196, 60, 52]), np.array([236, 110, 72]))[c == "Y"]
    return s


def gold(k): return hibiscus(k, GOLD)


FAN = ramp("#6e1f3c", "#9c3048", "#c84a58", "#e8706c", "#f79c8a", "#ffc9b2", "#ffeadc")
BRAIN = ramp("#5e4a26", "#84692e", "#ab8c3a", "#cdb04e", "#e6d074", "#f6e8a6", "#fffad8")
TUBE = ramp("#3a2c66", "#52408a", "#6f5aac", "#9079c8", "#b49ee0", "#d8c8f4", "#f4ecff")


def coral(k):
    """Corals: a fan of red twigs, parted over and over; one like a brain, its furrows running round each other; and a bundle of tubes, violet, into which one looks. Two of each."""
    kind, n = k // 2, k % 2
    if kind == 0:
        from crowns import Boughs
        c = Boughs(40, 40, 8); rng = lambda q: h(q, n, 831) - .5
        def twig(x, y, a, long, w, level, seed):
            x2, y2 = x + np.sin(a) * long, y + np.cos(a) * long * .92; c.limb([(x, y), ((x + x2) / 2 + .8 * rng(seed), (y + y2) / 2), (x2, y2)], w, w * .8)
            if level == 0: c.limb([(x2, y2), (x2, y2 + .3)], 2.1, 2.1, False); return
            for d, t in ((-1, .58), (1, .50)): twig(x2, y2, a * .86 + d * (t + .20 * rng(seed * 3 + d)), long * (.88 + .2 * rng(seed + 7 + d)), w * .78, level - 1, seed * 3 + d + 2)
        for a in ((-.72, .06, .80) if n == 0 else (-.44, .48)): twig(0, 0, a, 5.4 if n == 0 else 6.2, 2.8, 1 if n == 0 else 2, int(a * 10) + 20)
        s = Sheet(c.W, c.H, c.ox, c.oy); s.on[:] = c.on; s.rgb[c.on] = np.asarray(FAN, F)[np.clip(np.round(c.t[c.on] + .6 + .05 * (c.Y[c.on] - 6)).astype(int), 0, 6)]; low = np.nonzero(s.on.any(1))[0].max(); s.oy = low + 1; return s
    if kind == 1:
        P = [[(0, -6, 7.6, 5.6)], [(-3.4, -6.4, 5.6, 4.4), (4.8, -4, 4.4, 3.4)]][n]
        def f(x, y, z): return np.minimum.reduce([(np.sqrt((x - a) ** 2 + ((y - b) / .84) ** 2 + ((z - 0) * r / t) ** 2) - r) * .8 for a, b, r, t in P])
        def dress(x, y, z, m): a, b = field(x * 1.0 + 30, (y - z) * 1.0 + 30, 3.4, 840 + n), field(x * 1.0 + 70, (y - z) * 1.0 + 70, 3.4, 850 + n); return -1.5 * (np.abs(a - b) < .085) + .35 * (np.abs(a - b) > .20)
        s = seen(f, 24, 16, 6, 12, BRAIN, dress, fine=4, base=1.1, sun=3.6, fill=1.3, close=1.4, shade=.45, cast=False, stride=.8, steps=80); return s
    T = [[(-4.6, -6, 9, 2.5, -.14), (0, -7.4, 13, 2.8, 0), (4.6, -6.2, 10.5, 2.5, .14), (-2.4, -3, 6, 2.3, -.08), (3.0, -2.8, 6.8, 2.3, .10)], [(-3.0, -7, 12, 2.7, -.08), (2.8, -6.6, 9.4, 2.6, .10), (-6.0, -4, 6, 2.2, -.2), (.4, -3, 5.6, 2.3, 0), (6.2, -4, 5.0, 2.1, .2)]][n]
    def f(x, y, z):
        d = np.full(np.shape(x), 99.)
        for a, b, high, r, lean in T: R = np.hypot(x - a - lean * z, (y - b) / .9); w = r * (.80 + .26 * np.clip(z / high, 0, 1) ** 2); tube = np.maximum(R - w, z - high); d = np.minimum(d, np.maximum(tube, -np.maximum(R - w + .95, high - 4 - z)))
        return d
    def dress(x, y, z, m):
        t = np.zeros(np.shape(x))
        for a, b, high, r, lean in T: R = np.hypot(x - a - lean * z, (y - b) / .9); w = r * (.80 + .26 * np.clip(z / high, 0, 1) ** 2); inside = (R < w - .7) & (z < high - .5) & (z > high - 5); t = np.where(inside, -2.6, t); lip = (np.abs(z - high) < .5) & (R > w - 1.1) & (R < w + .3); t = np.where(lip, .9, t); t -= .7 * ((np.abs(R - w) < .5) & (np.abs(np.mod(z, 3.0) - 1.5) < .3) & (z < high - 1))
        return t
    return seen(f, 26, 14, 6, 18, TUBE, dress, fine=4, base=.9, sun=3.8, fill=1.3, close=1.4, shade=.45, cast=False, stride=.72, steps=100)


if __name__ == "__main__":
    from crowns import board
    what = sys.argv[2] if len(sys.argv) > 2 else "banana"; n = dict(banana=3, shield=3, pineapple=3, hibiscus=3, gold=3, coral=6)[what]; big = what == "banana"; print(board([(globals()[what](k), .1) for k in range(n)], sys.argv[1], ground="/tmp/edit/trees/jungle.png" if what != "coral" else "/tmp/edit/trees/sand.png", apart=54 if big else 30, zoom=7 if big else 9, high=66 if big else 42))
