# The trunks of the game's trees (1 January 2027; the owner, of the first new ones: "better trunks I think? Better than before, but can be even better! Ultra iterate and ultrathink again"). Each is one skin, as the old cherry of the Blushgrove is (trunk.py, which he approved): strands that go up it side by side and turn a little round one another, deep between them; at the foot
# each runs out over the ground as a root, the near ones toward us; above it parts into boughs, up under its leaves. Seen from high up it is short and broad, and most of it is its roots.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/stems.py out.png

import os
import sys

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from brush import field  # noqa: E402
from kit import h, ramp  # noqa: E402
from solid import F, join, limb, limbs, seen  # noqa: E402

OAKBARK = ramp("#2e1f27", "#462d30", "#634238", "#825841", "#a2734e", "#c39461", "#dfb781", "#f3d9a9")
CHERRYBARK = ramp("#32202a", "#4c2a33", "#6a3a3c", "#8b5047", "#ab6b57", "#cb8e70", "#e6b594", "#f6d8bc")
WHITEBARK = ramp("#3a3544", "#6b6678", "#9f9aa8", "#c6c2c8", "#dedbd8", "#f0eee4", "#fbf9f0", "#ffffff")
FOOTBARK = ramp("#2b2530", "#413841", "#5b5055", "#786b6b", "#978981", "#b5a898", "#d0c4b0")


def smooth(a, b, x): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)


def stem(seed=0, r=5.2, tall=20, strands=4, turn=1.1, lean=0.0, flare=1.0, roots=6, reach=12.5, boughs=3, deep=.34, thick=.46, y0=-4.0, cut=None):
    """
    The skin and the lines of its bark. `r` how thick it is, `tall` where it parts, `turn` how far round its strands go on the way up, `lean` how far its top lies to the east; `roots` how many, `reach` how far they go out.
    """
    q = lambda k, m=0: h(seed * 7 + 1, k, 711 + m); ax = lambda z: lean * smooth(0, tall, z) * (.4 + .6 * np.clip(z / tall, 0, 1.4)) + .5 * np.sin(z * .28 + seed * 2.0) * smooth(0, 8, z); off = 6.2832 * q(1)
    def about(x, y, z): u, v = x - ax(z), (y - y0) / .84; up = np.clip(z, 0, 60); th = np.arctan2(v, u) - turn * up / tall - off; return np.hypot(u, v) + 1e-6, th + .2 * np.sin(2 * th + seed), up
    def column(x, y, z):
        R, th, up = about(x, y, z); ridge = np.abs(np.cos(strands / 2 * th)); wide = r * (.82 + .46 * flare * np.exp(-(up / 4.6) ** 1.15) + .22 * smooth(tall * .62, tall, up)) * (1 + .08 * np.sin(th + 1.3 * seed)); cleft = deep * (.62 + .6 * np.exp(-up / 5.0)); return np.maximum((R - wide * (1 - cleft * (1 - ridge ** .75))) * .62, z - tall - 2)
    W = []
    for k in range(roots):
        a = off + 6.2832 * (k + .5) / strands if roots == strands else off + 6.2832 * (k + .36 * (q(k, 1) - .5)) / roots; long = reach * (.80 + .36 * q(k, 2)) * (1.0 if np.sin(a) > -.3 else .78); w = r * thick * (.84 + .34 * q(k, 3)); bend = (.34 if turn >= 0 else -.34) + .5 * (q(k, 4) - .5); c = lambda d, b, z, t: (d * np.cos(b), y0 + .80 * d * np.sin(b), z, t)
        W.append([c(r * .42, a + bend * .9, r * 1.35, w), c(r * 1.02, a + bend * .5, r * .62, w * .96), c(r * 1.02 + .42 * (long - r), a + .05 * bend, 1.0, w * .74), c(long * .98, a - bend * .45, -.5, w * .44), c(long * 1.16, a - bend * .8, -2.4, w * .30)])
    B, ends = [], []
    for k in range(boughs):
        a = (-1.0 + 2.0 * k / max(1, boughs - 1)) if boughs > 1 else 0; z = tall * (.72 + .10 * q(k, 5)); x = ax(z); s = a * (1 + .2 * (q(k, 6) - .5)); B.append([(x + .8 * s, y0, z, r * .56), (x + s * r * 1.25, y0 + .6, z + r * .95, r * .46), (x + s * r * 2.3, y0 + .8, z + r * 2.3, r * .34), (x + s * r * 3.2, y0 + .8, z + r * 4.0, r * .24)]); ends += [(x + s * r * 2.0, z + r * 2.0 - y0 - .8, s * .75, r * .62), (x + s * r * 3.2, z + r * 4.0 - y0 - .8, s * .62, r * .48)]
    def f(x, y, z):
        p = (x, y, z); d = column(x, y, z)
        for w in W: d = join(d, limbs(p, w, 1.0), 1.5)
        for b in B: d = join(d, limbs(p, b, 1.2), 1.8)
        return d
    def lines(x, y, z, n):
        R, th, up = about(x, y, z); ridge = np.abs(np.cos(strands / 2 * th)); low = smooth(4.5, 1.2, z); g = field(th * 5.2 + 60, up * .22 + 40 + seed, 1.5, 5 + seed); t = (.75 * (g > .66) - .9 * (g < .32) - 1.5 * np.clip(1 - ridge / .24, 0, 1)) * (1 - low); u, v = x, (y - y0) / .8; g2 = field(np.arctan2(v, u) * 5.5 + 60, np.hypot(u, v) * .2 + 40, 1.6, 7 + seed); return t + low * (.6 * (g2 > .68) - .8 * (g2 < .30)) - .7 * np.clip(1 - z / 1.0, 0, 1)
    def cleft(x, y, z): R, th, up = about(x, y, z); return np.abs(np.cos(strands / 2 * th)), R, th                        # (how deep between two strands a place lies, 0 the deepest; how far from the middle, and on which side)
    return f, lines, ends, cleft, ax


def look(made, tones, wide=46, high=40, front=12, back=12, base=.95, sun=3.9, fill=1.5, close=1.5, shade=.42, more=None):
    f, lines = made[:2]
    def both(x, y, z, n): m = more(x, y, z, n); l = lines(x, y, z, n); return (l + m[0], m[1]) if isinstance(m, tuple) else l + m
    d = lines if more is None else both; return seen(f, wide, back, front, high, tones, d, fine=4, base=base, sun=sun, fill=fill, close=close, shade=shade, cast=False, stride=.8, steps=90)


OAKS = [dict(seed=0, lean=1.6, turn=1.2), dict(seed=1, lean=-1.4, turn=-1.3, roots=5), dict(seed=2, r=5.8, lean=.6, turn=1.6, strands=5, roots=7), dict(seed=3, r=5.0, lean=-2.4, turn=-.9)]


def birchen(made, seed, y0=4):
    """
    A birch's trunk: of the same make as the others, white; then, pixel for pixel, the thin black marks across it, each from one edge or the other toward the middle and none beside another, a grey one between them now and then; and where it parts into its roots the clefts are black.
    """
    s = look(made, WHITEBARK, base=2.5, sun=4.0, fill=1.5, close=2.5, shade=.52); T = np.asarray(WHITEBARK, F); K = np.clip(s.tone, 0, 7).astype(int); H, W = s.on.shape; y = 7; k = int(h(seed, 1, 727) * 2)
    B = np.asarray(FOOTBARK, F)                                                                             # its foot is another bark, grey and rough, that goes up into the white in points; the clefts between its roots are black
    for a, b in np.argwhere(s.on):
        up, x = s.oy - a - 1, b - s.ox
        if up < 2.4 + 3.6 * abs(np.sin(x * .95 + seed * 1.7)) ** 1.6: s.rgb[a, b] = B[int(np.clip(K[a, b] - (2 if K[a, b] <= 2 else 1), 0, 6))]
    while y < 26:
        a = s.oy - y - 1; row = np.nonzero(s.on[a] & (np.abs(np.arange(W) - s.ox - .05 * y) < 7))[0]
        if len(row) > 3:
            long = 2 + int(h(seed, y, 728) * 2.4); left = k % 2 == 0; at = [row[0] + q for q in range(long)] if left else [row[-1] - q for q in range(long)]
            for q, b in enumerate(at): s.rgb[a, b] = T[0 if q < long - 1 or long < 3 else 1]
            if h(seed, y, 729) < .6 and y > 9:
                b = (row[0] + row[-1]) // 2 + (1 if left else -1); s.rgb[a + 2, b:b + 2] = T[2]
        y += 3 + int(h(seed, y, 730) * 2); k += 1
    return s


def h_(k, seed): return np.vectorize(lambda a: h(int(a), seed, 719))(np.asarray(k))


BIRCHES = [dict(seed=21, r=3.8, tall=25, lean=1.6, turn=.9, strands=4, roots=6, reach=9.0, deep=.36, thick=.42, flare=.85), dict(seed=22, r=3.9, tall=24, lean=-1.8, turn=-.9, strands=4, roots=6, reach=9.0, deep=.36, thick=.42, flare=.85),
           dict(seed=25, r=3.7, tall=26, lean=.8, turn=.9, strands=4, roots=7, reach=9.2, deep=.36, thick=.36, flare=.85), dict(seed=26, r=3.9, tall=24, lean=2.4, turn=-.8, strands=4, roots=6, reach=9.2, deep=.36, thick=.42, flare=.85)]
CHERRIES = [dict(seed=8, r=4.9, tall=19, lean=3.6, turn=1.9, roots=6, deep=.38), dict(seed=9, r=5.2, tall=18, lean=-1.6, turn=-2.0, roots=6, deep=.38), dict(seed=10, r=4.8, tall=20, lean=-3.0, turn=1.8, roots=5, deep=.38), dict(seed=11, r=5.0, tall=19, lean=-4.0, turn=-1.8, roots=6, deep=.38)]
YOUNG = [dict(seed=12, r=2.5, tall=13, lean=.8, turn=.6, strands=3, roots=4, reach=6.6, deep=.2), dict(seed=13, r=2.5, tall=12, lean=-1.2, turn=-.6, strands=3, roots=4, reach=6.6, deep=.2), dict(seed=14, r=2.3, tall=14, lean=.4, turn=.6, strands=3, roots=4, reach=6.2, deep=.2), dict(seed=15, r=2.6, tall=12, lean=1.6, turn=.6, strands=3, roots=4, reach=6.8, deep=.2)]


PALMBARK = ramp("#3c2329", "#573434", "#764a3b", "#996444", "#be874e", "#dbad66", "#f0d492", "#fbeec4")


def palmstem(seed=0, tall=27, r=3.7, lean=4.0, foot=1.62, step=4.0, y0=-3.0):
    """
    A palm's stem: it leaves the ground in a thick foot with a fringe of roots, bends, and goes up as a pile of cups, each the stub of a ring of old leaves: broader at its top than at its foot, its rim lit and ragged, the next one's foot in its shade.
    """
    q = lambda k: h(seed * 5 + 2, k, 723); ax = lambda z: lean * (smooth(-4, tall * 1.1, z) - .5) + .6 * np.sin(z * .2 + seed); L = []
    for k in range(9): a = 6.2832 * (k + .4 * q(k)) / 9 + seed; R = r * (foot + .30 + .34 * q(k + 9)); L.append([(ax(0) + np.cos(a) * r * 1.1, y0 + .8 * np.sin(a) * r * 1.1, 1.6, 1.3), (ax(0) + np.cos(a) * R, y0 + .8 * np.sin(a) * R, -.2, .95), (ax(0) + np.cos(a) * R * 1.20, y0 + .8 * np.sin(a) * R * 1.20, -1.8, .7)])
    def turn(x, y, z): u, v = x - ax(z), (y - y0) / .84; return np.hypot(u, v) + 1e-6, np.arctan2(v, u)
    def f(x, y, z):
        R, a = turn(x, y, z); up = np.clip(z, 0, 90); row = np.floor((up + .22 * np.sin(3 * a + seed)) / step); g = (up + .22 * np.sin(3 * a + seed)) / step - row; w = r * (1 + (foot - 1) * np.exp(-(up / 5.0) ** 1.3) - .10 * smooth(4, tall, up)) * (.90 + .17 * g ** 1.4); d = np.maximum((R - w) * .7, z - tall - 1)
        for l in L: d = join(d, limbs((x, y, z), l, .8), 1.2)
        return d
    def lines(x, y, z, n):
        R, a = turn(x, y, z); up = z + .22 * np.sin(3 * a + seed); row = np.floor(up / step); g = up / step - row; c = np.mod(a * 1.75 + .5 * np.mod(row, 2) + .13 * seed, 1.0); notch = (np.abs(c - .5) > .38) & (g > .25); stub = smooth(2.0, 4.5, z); return stub * (np.where(notch, -1.1, 0) + np.where((g > .70) & ~notch, 1.5, 0) - 1.5 * (g < .27)) + (1 - stub) * (.8 * np.sin(a * 9 + seed) - .3)
    return f, lines, (ax(tall), tall)


PALMS = [dict(seed=0, lean=3.4), dict(seed=1, lean=-4.4, tall=28), dict(seed=2, lean=4.8, tall=26), dict(seed=3, lean=-3.0, tall=27)]


if __name__ == "__main__":
    from crowns import board
    what = sys.argv[2] if len(sys.argv) > 2 else "oak"; L = dict(palm=lambda: [look(palmstem(**q)[:2], PALMBARK, wide=34, high=36, base=1.1, sun=3.9) for q in PALMS], oak=lambda: [look(stem(**q), OAKBARK) for q in OAKS], birch=lambda: [birchen(stem(**q), q["seed"]) for q in BIRCHES], cherry=lambda: [look(stem(**q), CHERRYBARK) for q in CHERRIES], young=lambda: [look(stem(**q), OAKBARK, wide=30, high=26, base=1.5, sun=3.9, close=1.2) for q in YOUNG])[what]()
    print(board([(s, .1) for s in L], sys.argv[1], apart=46, zoom=10, high=56))
