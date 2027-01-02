# What lies and grows in Whitefell, gone over on 1 January 2027 (the owner: "take a round realle reviewing and stress testing all designs etc. to see if they should be improved or can be better!"): the owner's own logs, stumps and kind of rock with winter on them, trees that have dropped their leaves (crowns.py), a sprig of holly.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/far/winter.py <out.png> [log|stump|boulder|holly|tree]

import importlib.util
import os
import sys

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__)); MOCK = os.path.dirname(HERE); sys.path[:0] = [HERE, MOCK]
import numpy as np  # noqa: E402
import garden  # noqa: E402
from crowns import bare, ramp  # noqa: E402
from kit import Sheet, h  # noqa: E402

F = np.float64
SNOW = [np.array([int(c[i:i + 2], 16) for i in (1, 3, 5)], F) for c in ("#a9bde6", "#cfdcf3", "#ecf2fb", "#ffffff")]
WINTER = ramp("#2f2c3a", "#433e4c", "#5d5562", "#7b707a", "#9a8f94", "#bab0b2")


def module(name):
    spec = importlib.util.spec_from_file_location("m_" + name, os.path.join(MOCK, name + ".py")); m = importlib.util.module_from_spec(spec); spec.loader.exec_module(m); return m


def cut(t): on = t.obj.on; ys, xs = np.nonzero(on); q = (slice(ys.min(), ys.max() + 1), slice(xs.min(), xs.max() + 1)); return np.asarray(t.obj.rgb, F)[q].copy(), on[q].copy()


def padded(rgb, on, up=6, side=5, down=4):
    H, W = on.shape; a, b = np.zeros((H + up + down, W + 2 * side, 3)), np.zeros((H + up + down, W + 2 * side), bool); a[up:up + H, side:side + W] = rgb; b[up:up + H, side:side + W] = on; return a, b


def cooled(rgb): g = rgb @ np.array([.3, .59, .11]); return rgb * .72 + g[..., None] * .28 * np.array([.96, .96, 1.14])


def laden(rgb, on, seed, deep=3.4, rise=1.6, steep=1.7, tones=SNOW):
    """Snow along whatever of a picture looks up: thicker where that is level, thin or none where it is steep, its under edge in drops; white, a cooler tone where it turns under, and blue along that."""
    H, W = on.shape; top = np.array([np.nonzero(on[:, x])[0].min() if on[:, x].any() else H for x in range(W)]); soft = np.array([np.median(top[max(0, x - 2):x + 3]) for x in range(W)]); stub = np.abs(top - soft) > 1.2; o, n = rgb.copy(), on.copy(); wave = lambda x, k, l: (h(int(x // l), seed, k) * (1 - (x % l) / l) + h(int(x // l) + 1, seed, k) * ((x % l) / l)); lay = {}
    for x in range(W):
        if top[x] >= H or (stub[x] and top[x] < soft[x]): continue
        a, b = soft[max(0, x - 1)], soft[min(W - 1, x + 1)]; slope = max(abs(top[x] - a) if a < H else 2.4, abs(b - top[x]) if b < H else 2.4); flat = np.clip(1 - (slope - .4) / steep, 0, 1); d = int(round(flat * deep * (.66 + .7 * wave(x, 51, 4.0)) + (flat > .3) * (h(x, seed, 52) < .22))); u = int(round(flat * rise * (.5 + .9 * wave(x, 53, 5.0)))); lay[x] = (top[x] - u, top[x] + d)
    xs = sorted(lay); left, right = xs[0], xs[-1]
    for x in xs:
        y0, y1 = lay[x]
        for y in range(y0, y1):
            if not (0 <= y < H): continue
            up, k = y - y0, y1 - 1 - y; s = (x - left) / max(1, right - left); t = 3 if k > 1 or (k == 1 and y1 - y0 > 2) else 2 if k == 1 else 1; t -= 1 if s > .80 and k < 3 else 0; t = 0 if k == 0 and (s > .35 or h(x, seed, 54) < .4) else max(0, t); o[y, x] = tones[t]; n[y, x] = True
    return o, n


def drifted(rgb, on, seed, over=2.0, out=3):
    """Snow blown up against its foot: over its lowest rows, uneven, and a little past it to both sides."""
    H, W = on.shape; low = np.nonzero(on.any(1))[0].max(); xs = np.nonzero(on[max(0, low - 2):low + 1].any(0))[0]; l, r = xs.min(), xs.max(); mid, half = (l + r) / 2, (r - l) / 2 + out; o, n = rgb.copy(), on.copy()
    for x in range(W):
        e = (x - mid) / half
        if abs(e) >= 1: continue
        up = (over * (.35 + .65 * h(x // 3, seed, 61)) + .9 * (h(x // 7, seed, 62) - .5)) * (1 - .5 * e * e) + (abs(e) > .72) * -.6; down = (1.2 + .9 * h(x // 4, seed, 63)) * np.sqrt(1 - e * e)
        for y in range(int(round(low - up)), int(round(low + down)) + 1):
            if 0 <= y < H: o[y, x] = SNOW[2 if y >= int(round(low + down)) or e > .6 else 3]; n[y, x] = True
    return o, n


def sheet(rgb, on, tiles=1):
    """As the exporter takes it, its foot in the middle of its tile's south edge."""
    H, W = on.shape; low = np.nonzero(on.any(1))[0].max(); xs = np.nonzero(on.any(0))[0]; s = Sheet(W, H, int(round((xs.min() + xs.max() + 1) / 2)), low + 1); s.rgb[:] = np.clip(np.round(rgb), 0, 255); s.on[:] = on; return s


LF = None


def old():
    global LF
    if LF is None: LF = module("look_foliage")
    return LF


def log(k):
    lf = old(); seed, kw = ((308, dict(stubs=2)), (312, dict(stubs=0)), (309, dict(stubs=1)))[k]; t = lf.Thing("log", tiles=2); lf.log(t.obj, lf.TILE_X - 15, lf.FOOT - 6, 27, 5, seed, **kw); rgb, on = padded(*cut(t)); rgb, on = laden(cooled(rgb), on, seed, 3.8, 1.8); return sheet(*drifted(rgb, on, seed, 1.8, 3))


def stump(k):
    lf = old(); seed, kw = ((301, dict(r=5, tall=8)), (304, dict(r=5, tall=9, broken=True)), (307, dict(r=6, tall=8)))[k]; t = lf.Thing("stump"); lf.stump(t.obj, lf.TILE_X + 8, lf.FOOT, seed=seed, **kw); rgb, on = padded(*cut(t)); rgb, on = laden(cooled(rgb), on, seed, 3.6, 2.4); return sheet(*drifted(rgb, on, seed, 2.0, 3))


BLUE = (ramp("#2f3448", "#3c4258", "#4a5069", "#5f6783", "#7f8aaa", "#9aa7c6", "#bcc8e0", "#dbe4f2"), ramp("#8a95b4", "#a5b0cc", "#bfc9e0", "#d8e0f0", "#eff4fb"))
BOULDERS = [[(0, -5, 16, 9, 9)], [(-3, -6, 7, 7, 7), (5, -2, 1, 5, 4)], [(0, -5, 31, 8, 12)], [(-4, -4, 34, 6, 5), (4, -7, 22, 6, 8)], [(1, -5, 19, 8, 7)]]


def boulder(k):
    """The owner's kind of rock, blue with cold, snow on its back."""
    s = Sheet(64, 64, 32, 48)
    for (dx, dy, seed, r, high) in sorted(BOULDERS[k], key=lambda q: q[1]):
        st = garden.stone(seed, r, high); rgb = np.asarray(st.rgb, F); new = rgb.copy()
        for a, b in ((garden.LAVENDER, BLUE[0]), (garden.RIDGE, BLUE[1]), (garden.WARMER, BLUE[0]), (garden.RIDGE_WARM, BLUE[1])):
            for p, q in zip(np.asarray(a, F), np.asarray(b, F)): new[(np.abs(rgb - p) < 1.5).all(-1)] = q
        on = st.on.copy(); new, on = padded(new, on, 4, 3, 2); new, on = laden(new, on, seed, 3.2 + .22 * high, 1.4, 2.4); hh, w = on.shape; a, b = s.ox + dx - st.ox - 3, s.oy + dy - st.oy - 4; q = (slice(b, b + hh), slice(a, a + w)); s.rgb[q][on] = new[on]; s.on[q] |= on
    ys, xs = np.nonzero(s.on); q = (slice(max(0, ys.min() - 1), ys.max() + 5), slice(xs.min() - 5, xs.max() + 6)); return sheet(*drifted(np.asarray(s.rgb, F)[q].copy(), s.on[q].copy(), k + 3, 1.6, 3))


HOLLY = ramp("#173a38", "#1e5142", "#2a6b48", "#3f8a50", "#68ad5e", "#a4d27e")
BERRY = ramp("#7a1c2e", "#b32c3a", "#e04a48", "#ff8a76", "#ffd6c8")
SPRAY = {"u": ["..b..", ".bbl.", "bblmm", ".blm.", "bblmm", ".llm.", "..m.."], "ul": [".bb...", "bbll..", ".bllm.", "bblllm", "..llmm", "...lm."], "ur": ["...bb.", "..bbll", ".bbllm", "bbllm.", ".lllmm", "..mm.."], "l": [".b.bb..", "bbbllm.", "bbllllm", ".lmmlm."], "r": ["..bb.l.", ".bbllmm", "bbllllm", ".lm.mm."]}


def holly(k, berries=True):
    """Holly (without its berries where somebody has picked them): stiff leaves with teeth, lit along their edges, red berries where they meet, a cap of snow on the one that lies level."""
    s = Sheet(30, 30, 15, 24); t = np.full((30, 30), -1.); c = {"b": 4.3, "l": 3.1, "m": 1.9}
    sets = [[("l", -5, 4, 0), ("r", 5, 4, -.5), ("ul", -4, 9, .2), ("ur", 4, 9, -.3), ("u", 0, 11, .2)], [("r", 4.5, 3.6, -.5), ("l", -4.5, 4, 0), ("ur", 3.5, 9, -.3), ("ul", -4, 8, .2)], [("l", -5.5, 4.5, 0), ("r", 5.5, 4, -.4), ("u", -3, 11, .2), ("u", 3.5, 9.6, -.3), ("ul", -5.5, 8.5, .2), ("ur", 6, 8, -.5)], [("l", -5, 3.8, 0), ("r", 5, 4.2, -.5), ("u", 0, 9.5, .1)]][k]
    for name, x, y, light in sets:
        rows = SPRAY[name]; a, b = int(round(24 - y - len(rows) / 2)), int(round(15 + x - len(rows[0]) / 2)); M = np.zeros_like(s.on)
        for j, r in enumerate(rows):
            for i, ch in enumerate(r):
                if ch != ".": M[a + j, b + i] = True; t[a + j, b + i] = c[ch] + light
        e = (np.roll(M, 1, 0) | np.roll(M, 1, 1)) & s.on & ~M; t[e] = np.minimum(t[e], .8); s.on |= M
    s.rgb[s.on] = np.asarray(HOLLY, F)[np.clip(np.round(t[s.on]).astype(int), 0, 5)]
    for n, (x, y) in enumerate([[(-1, 6), (2, 5), (0, 3)], [(0, 6), (2, 4)], [(-2, 6.5), (1, 7), (0, 4), (3, 5)], [(-1, 5), (1, 4)]][k] if berries else []):
        for (dx, dy, tone) in ((0, 0, 2), (1, 0, 1), (0, 1, 3), (1, 1, 2), (0, -1, 0), (1, -1, 0)): a, b = 24 - int(y) - dy, 15 + int(x) + dx; s.on[a, b] = True; s.rgb[a, b] = np.asarray(BERRY, F)[tone]
        s.rgb[24 - int(y) - 1, 15 + int(x)] = np.asarray(BERRY, F)[4]
    rgb, on = np.asarray(s.rgb, F).copy(), s.on.copy()
    for x, y, w in [((-7, 7, 4), (1, 15, 3)), ((-6, 7, 4), (4, 13, 3)), ((-8, 7, 4), (3, 14, 3)), ((-7, 7, 4), (4, 7, 3))][k]:
        for i in range(w):
            a = [q for q in range(30) if on[q, 15 + x + i]]
            if a: top = min(a); rgb[top, 15 + x + i] = SNOW[2 if i < w - 1 else 1]; rgb[top - 1, 15 + x + i] = SNOW[3]; on[top - 1, 15 + x + i] = True
    o = Sheet(30, 30, 15, 24); q = drifted(rgb, on, k, .5, 1); o.rgb[:], o.on[:] = q[0], q[1]; low = np.nonzero(o.on.any(1))[0].max(); o.oy = low + 1; return o


ICE = ramp("#3d7cb8", "#5a9fd4", "#82c0e8", "#aedcf5", "#d6f0fc", "#f6fdff")


def ice(k):
    """Ice that grew up out of the ground in blades: each has a side to the light, a side away from it and an edge between them as white as snow, its foot paler where snow lies against it."""
    s = Sheet(40, 48, 20, 42); yy, xx = np.mgrid[0:48, 0:40]; X, Y = xx - 20 + .5, 42 - yy - .5; T = np.full((48, 40), -1.)
    sets = [[(-1, 25, 4.0, .05, 0), (-7, 14, 3.0, -.38, 1), (6, 17, 3.2, .34, 1), (-4, 9, 2.6, -.16, 2), (3.5, 8.5, 2.6, .20, 2)], [(3, 21, 3.8, .12, 0), (-4, 17, 3.4, -.20, 1), (8, 11, 2.6, .46, 1), (-8, 8, 2.2, -.5, 2), (0, 8, 2.8, .02, 2)], [(0, 15, 3.2, -.08, 0), (5.5, 11, 2.6, .30, 1), (-5.5, 10, 2.6, -.34, 1), (2, 6, 2.2, .1, 2)], [(-3, 28, 4.4, -.08, 0), (4.5, 20, 3.6, .18, 1), (-9, 12, 2.8, -.42, 1), (9, 10, 2.4, .5, 2), (1, 10, 3.0, .04, 2), (-5, 8, 2.4, -.2, 2)]][k]
    for n, (x0, long, w, lean, near) in enumerate(sorted(sets, key=lambda q: q[4])):
        c, d = np.cos(lean), np.sin(lean); u, v = (X - x0) * c - Y * d, (X - x0) * d + Y * c; half = w * np.clip((long - v) / (long * .46), 0, 1) ** .9 * np.clip(.82 + .18 * v / 5, 0, 1); m = (np.abs(u) < half) & (v > -1.5) & (v < long); ridge = .12 * w
        t = np.where(u < ridge - .5, np.where(u < -half * .55, 3.0, 4.0), np.where(u > half * .58, .6, 1.6)) + .8 * np.clip((v / long - .55) / .45, 0, 1); t = np.where(np.abs(u - ridge) < .56, 5, t); cut_ = np.abs(np.mod(v + .7 * u + 3 * n, 8.2) - 4.1) < .42; t = np.where(cut_ & (u < ridge - 1), t + 1, t)
        e = (np.roll(m, 1, 0) | np.roll(m, 1, 1) | np.roll(m, (1, 1), (0, 1))) & s.on & ~m; T[e] = np.minimum(T[e], .4); s.on |= m; T[m] = np.clip(t, 0, 5)[m]
    s.rgb[s.on] = np.asarray(ICE, F)[np.clip(np.round(T[s.on]).astype(int), 0, 5)]; return sheet(*drifted(np.asarray(s.rgb, F).copy(), s.on.copy(), k + 20, 2.2, 3))


def tree(k): return bare(k, WINTER, snow=(tuple(SNOW[0]), tuple(SNOW[1]), tuple(SNOW[3])))


if __name__ == "__main__":
    from crowns import board
    what = sys.argv[2] if len(sys.argv) > 2 else "log"; n = dict(log=3, stump=3, boulder=5, holly=4, tree=6, ice=4)[what]; r = .1; print(board([(globals()[what](k), r) for k in range(n)], sys.argv[1], ground="/tmp/edit/trees/snow.png", apart=64 if what == "tree" else 48, zoom=6 if what != "tree" else 4, high=112 if what == "tree" else 44))
