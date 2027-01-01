# The cold shore, where Whitefell comes down to the sea (1 January 2027; the owner: "Maybe also some rules so snow biome never meets sand biome straight againts each other?"): ice that the sea has thrown up on black sand, clear as glass, and ice that swims in the shallows.
# Built in space as all that stands in the far lands is (space.py), each piece cut by planes, hairline cracks going right through it; then every edge that looks to the light is a tone lighter, as an edge of ice is.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/far/rime.py <out.png>

import math
import os
import random
import sys

sys.dont_write_bytecode = True
sys.path[:0] = [os.path.dirname(os.path.abspath(__file__))]
import numpy as np  # noqa: E402
from space import Hull, Stuff, see, sheet  # noqa: E402

CLEAR = "#1f4a7c #2f6aa0 #4b90c4 #74b6de #a5d8f0 #d3f0fb #ffffff"
STUFF = dict(
    ice=Stuff(CLEAR, base=.35, gain=5.0, dark=.9, shut=1.3, vary=1.1),
    crack=Stuff("#4b90c4 #74b6de #a5d8f0 #d3f0fb #f4fcff #ffffff #ffffff", base=1.2, gain=4.0, dark=.6, shut=.6, vary=0.),
    deep=Stuff("#2a6290 #3c7fb0 #5b9fcb #86c0e2 #b4def2 #d6f1fb #ffffff", base=.5, gain=4.6, dark=.8, shut=.9, vary=.5),
    snow=Stuff("#8fb0dc #b4cbea #d3e2f5 #eef4fc #ffffff", base=.4, gain=4.3, dark=1.0, shut=1.1, vary=.5),
)


def block(c, a, b, h, seed, of="ice", sides=7, turn=0., lean=(0, 0), rough=.2, cracks=0, own=None, over=None, share=0., cut=.75):
    """A block of ice, so long, broad and high: upright sides in no order, its rim broken off in places, its top leaning; and so many cracks through it."""
    rng = random.Random(seed); S = [((lean[0], lean[1], 1), h), ((0, 0, -1), 2)]
    for k in range(sides):
        w = turn + 6.2832 * (k + rng.uniform(-.28, .28)) / sides; n = (math.cos(w), math.sin(w)); d = math.hypot(a * n[0], b * n[1]) * (1 - rough * rng.random()); S.append(((n[0], n[1], rng.uniform(-.05, .22)), d))
        if rng.random() < cut: S.append(((n[0], n[1], rng.uniform(.75, 1.25)), (d + h) * rng.uniform(.60, .72)))
    marks = []
    for _ in range(cracks):
        w = rng.uniform(0, 3.14); n = np.array([math.cos(w), math.sin(w) * .6, rng.uniform(-.7, .7)]); n /= np.linalg.norm(n); far, low, high, f, g = rng.uniform(-.35, .45) * a, rng.uniform(-.2, .35) * h, rng.uniform(.75, 1.2) * h, rng.uniform(.5, 1.1), rng.uniform(0, 6)
        marks.append(("crack", lambda q, N, n=n, far=far, low=low, high=high, f=f, g=g: (abs(q @ n - far + .55 * np.sin(q[:, 2] * f + g)) < .36) & (q[:, 2] > low) & (q[:, 2] < high)))
    return Hull((c[0], c[1], c[2] if len(c) > 2 else 0), S, of, over, share, rng.random() if own is None else own, marks or None)


def seen(shapes, box):
    """The picture of it: and along its edges toward the light, and along the rim of what looks up, a tone more; along those away from it a tone less."""
    P = see(shapes, STUFF, box, sub=3, far=.8); o = dict(P)
    for (r, c), (s, t, i) in P.items():
        top = len(STUFF[s].tones) - 1; up, left, down, right = (P.get(q) for q in ((r - 1, c), (r, c - 1), (r + 1, c), (r, c + 1)))
        if s == "snow": continue
        if (up is None or left is None) and down is not None and right is not None or down is not None and down[1] <= t - 2 and t >= 3: o[r, c] = (s, min(top, t + 1), i)
        elif right is None or down is None: o[r, c] = (s, max(0, t - 1), i)
    return o


def shards(seed):
    """What is left of a piece: a few small ones together."""
    r = random.Random(seed); S = []
    for k, (x, y) in enumerate([(-3.4, -1.2), (3.2, -.2), (-.4, 2.4), (5.6, 2.6), (-6.0, 2.0)][:r.choice([3, 4, 5])]):
        a = [3.3, 2.7, 2.3, 1.5, 1.5][k] * r.uniform(.85, 1.15); S.append(block((x + r.uniform(-.6, .6), y + r.uniform(-.4, .4)), a, a * .72, a * r.uniform(.7, 1.25), seed * 7 + k, sides=5, turn=r.uniform(0, 2), lean=(r.uniform(-.6, .4), r.uniform(.1, .8)), rough=.34))
    return seen(S, (-13, 14, -16, 8))


def piece(seed):
    """A piece as high as one's knee, a splinter or two beside it."""
    r = random.Random(seed); a = r.uniform(5.4, 6.6); high = r.uniform(4.6, 7.6)
    S = [block((-.6, -.4), a, r.uniform(3.8, 4.8), high, seed, sides=r.choice([5, 6, 6, 7]), turn=r.uniform(0, 2), lean=(r.uniform(-.45, .1), r.uniform(.15, .6)), rough=.26, cracks=1), block((a * .95, 2.4), r.uniform(1.9, 2.8), 2.0, r.uniform(1.8, 3.2), seed + 5, sides=5, lean=(.3, .6), rough=.35, turn=r.uniform(0, 2))]
    if r.random() < .6: S.append(block((-a * .9, 2.6), r.uniform(1.5, 2.2), 1.5, r.uniform(1.3, 2.2), seed + 9, sides=5, lean=(-.3, .7), rough=.35, turn=r.uniform(0, 2)))
    return seen(S, (-14, 15, -22, 8))


def great(seed, snow=0.):
    """A great one over two tiles, a lesser against it, splinters at either end; `snow`: what lies on top of it."""
    r = random.Random(seed); k = dict(over="snow", share=snow) if snow else {}
    return seen([block((-4.5, -1.5), r.uniform(9.4, 11), 6.2, r.uniform(10.5, 14), seed, sides=r.choice([6, 7, 8]), turn=r.uniform(0, 2), lean=(r.uniform(-.5, -.05), r.uniform(.15, .5)), cracks=3, **k), block((7.4, .6), r.uniform(5.6, 7), 5.0, r.uniform(5.6, 8.6), seed + 3, sides=6, turn=r.uniform(0, 2), lean=(r.uniform(-.1, .5), r.uniform(.2, .6)), rough=.24, cracks=1, **k),
                 block((-12.0, 3.0), r.uniform(2.4, 3.6), 2.4, r.uniform(2.4, 4), seed + 5, sides=5, lean=(-.4, .6), rough=.34, turn=r.uniform(0, 2)), block((13.4, 3.6), r.uniform(1.7, 2.5), 1.7, r.uniform(1.6, 2.6), seed + 8, sides=5, lean=(.4, .6), rough=.34, turn=r.uniform(0, 2))], (-24, 24, -32, 10))


FLOE = ["#245a8c", "#3a7db0", "#64a8d4", "#a4cfea", "#c6def2", "#dfebf8", "#f1f6fd", "#ffffff"]


def lies_in(P, x, y):
    """True for a place inside a shape with so many corners."""
    a = False
    for (x0, y0), (x1, y1) in zip(P, P[1:] + P[:1]):
        if (y0 > y) != (y1 > y) and x < (x1 - x0) * (y - y0) / (y1 - y0) + x0: a = not a
    return a


def corners(seed, x, y, a, b, n, rough=.30):
    """So many corners round a place, in no order: what ice breaks into."""
    r = random.Random(seed); w = r.uniform(0, 6.28); return [(x + a * (1 - rough * r.random()) * math.cos(w + 6.2832 * (k + r.uniform(-.24, .24)) / n), y + b * (1 - rough * r.random()) * math.sin(w + 6.2832 * (k + r.uniform(-.24, .24)) / n)) for k in range(n)]


def plates(seed, shapes, thick):
    """Plates of sea ice seen from above, each a shape with corners: flat and white, a shade bluer in broad places where the snow is gone, its edge toward the light white, its near edge clear; under that its own thickness, a light line along the top of it."""
    from kit import Sheet
    s = Sheet(52, 34, 26, 20); s.lit = np.zeros(s.on.shape, bool); tone = np.full(s.on.shape, -1); F = np.float64
    wave = lambda x, y, l, k: 2 * np.float64(smooth(x / l, y / l, seed * 13 + k)) - 1
    for n, (P, high) in enumerate(zip(shapes, thick)):
        on = np.zeros(s.on.shape, bool)
        for r in range(34):
            for c in range(52): on[r, c] = lies_in(P, c - 26 + .5, r - 20 + .5)
        for r in range(34):
            for c in range(52):
                if on[r, c]: continue
                up = next((d for d in range(1, high + 1) if r - d >= 0 and on[r - d, c]), 0)
                if up: tone[r, c] = 2 if up == 1 else 0 if up == high else 1
        at = lambda r, c: 0 <= r < 34 and 0 <= c < 52 and on[r, c]
        for r in range(34):
            for c in range(52):
                if not on[r, c]: continue
                t = 6 + .9 * wave(c, r * 1.5, 7, n); t = 5 if t < 5.55 else 4 if t < 5.25 else 6
                if not at(r + 1, c) or not at(r, c + 1) and not at(r + 2, c): t = 3
                elif not at(r - 1, c) or not at(r, c - 1): t = 7
                elif at(r - 1, c) and not at(r - 2, c) and t < 6: t = 6
                tone[r, c] = t
    s.on = tone >= 0
    for k, c in enumerate(FLOE): s.rgb[tone == k] = tuple(int(c[i:i + 2], 16) for i in (1, 3, 5))
    return s


def smooth(x, y, k):
    from kit import h
    i, j = math.floor(x), math.floor(y); u, v = x - i, y - j; u, v = u * u * (3 - 2 * u), v * v * (3 - 2 * v); return (h(i, j, k) * (1 - u) + h(i + 1, j, k) * u) * (1 - v) + (h(i, j + 1, k) * (1 - u) + h(i + 1, j + 1, k) * u) * v


def parted(P, seed, gap=1.1, lean=.35):
    """A shape broken in two along a line that is not straight: the two halves, drawn apart."""
    r = random.Random(seed); xs = [x for x, _ in P]; m = (min(xs) + max(xs)) / 2 + r.uniform(-.18, .22) * (max(xs) - min(xs)); k = r.uniform(-lean, lean); A, B = [], []
    side = lambda q: q[0] - m - k * (q[1] + 2)
    for p, q in zip(P, P[1:] + P[:1]):
        (A if side(p) < 0 else B).append(p)
        if (side(p) < 0) != (side(q) < 0): t = side(p) / (side(p) - side(q)); c = (p[0] + t * (q[0] - p[0]), p[1] + t * (q[1] - p[1])); A.append(c); B.append(c)
    return [(x - gap, y) for x, y in A], [(x + gap, y + .6) for x, y in B]


def floe(seed):
    """A plate of ice on one tile, and a bit that has come off it."""
    r = random.Random(seed); w = r.uniform(.5, 2.6); return plates(seed, [corners(seed, 0, -6.5, 8.6, 6.6, r.choice([5, 6, 6, 7])), corners(seed + 5, 8.0 * math.cos(w), -5 + 7.6 * math.sin(w), 2.2, 1.6, 4)], [3, 2])


def great_floe(seed):
    """A great one over two tiles that has parted in two, the sea between them."""
    r = random.Random(seed); A, B = parted(corners(seed, 0, -7.5, 16.2, 9.0, r.choice([7, 8, 9]), .24), seed + 2); return plates(seed, [A, B, corners(seed + 5, r.uniform(-9, 9), 3.4, 2.4, 1.6, 4)], [3, 3, 2])


def berg(seed):
    """A hill of ice that the sea has brought, over two tiles: as high as a man and a half, snow on whatever of it is level."""
    r = random.Random(seed); k = dict(over="snow", share=.34)
    return seen([block((-3.5, -2), r.uniform(10, 11.5), 7.2, r.uniform(17, 21), seed, sides=7, turn=r.uniform(0, 2), lean=(r.uniform(-.7, -.2), r.uniform(.3, .6)), rough=.24, cracks=3, cut=.9, **k), block((7.6, .2), r.uniform(6.4, 7.6), 6, r.uniform(8, 12), seed + 3, sides=6, turn=r.uniform(0, 2), lean=(r.uniform(.1, .6), r.uniform(.3, .7)), rough=.26, cracks=1, **k),
                 block((-11.4, 2.6), r.uniform(3.4, 4.4), 3.2, r.uniform(4, 6), seed + 5, sides=6, lean=(-.4, .6), rough=.3, turn=r.uniform(0, 2), **k)], (-24, 24, -44, 10))


SHARDS, PIECES, GREAT, FLOES, GREAT_FLOES, BERGS = (19, 20, 24, 26, 11), (104, 108, 113, 116, 121, 125, 129), (202, 207, 210, 212, 217, 226, 227), (302, 304, 306, 310), (323, 325, 327, 332), (344, 353, 351, 355)

WRITTEN = [
    ("ShoreIce", lambda: [sheet(shards(k), STUFF) for k in SHARDS], "Splinters of ice on the cold shore's sand."),
    ("IcePieces", lambda: [sheet(piece(k), STUFF) for k in PIECES], "Pieces of it, clear as glass."),
    ("GreatIces", lambda: [sheet(great(k), STUFF) for k in GREAT], "And great ones, over two tiles."),
    ("Floes", lambda: [floe(k) for k in FLOES], "Plates of ice that swim in the shallows."),
    ("GreatFloes", lambda: [great_floe(k) for k in GREAT_FLOES], "Great ones, over two tiles."),
    ("Icebergs", lambda: [sheet(berg(k), STUFF) for k in BERGS], "Hills of ice, over two tiles."),
]


def looked_at(path, many=12):
    """Seeds side by side, to choose from."""
    from PIL import Image
    Z = 5; im = np.zeros((300, 376, 3), np.uint8); im[:] = (68, 73, 89); im[92:] = (58, 140, 158)

    def put(P, x, y):
        if not isinstance(P, dict):
            for r, c in np.argwhere(P.on): im[y + r - P.oy, x + c - P.ox] = P.rgb[r, c]
            return
        for (r, c), (s, t, i) in P.items():
            if 0 <= y + r < im.shape[0] and 0 <= x + c < im.shape[1]: im[y + r, x + c] = STUFF[s].tones[t]
    for n, k in enumerate(SHARDS): put(shards(k), 16 + 24 * n, 18)
    for n, k in enumerate(PIECES): put(piece(k), 150 + 26 * n, 26)
    for n, k in enumerate(GREAT): put(great(k), 26 + 50 * n, 74)
    for j in range(2):
        for n in range(12): put(floe(301 + n + 12 * j), 18 + 30 * n, 112 + 28 * j)
    for j in range(2):
        for n in range(8): put(great_floe(321 + n + 8 * j), 26 + 46 * n, 174 + 30 * j)
    for j in range(2):
        for n in range(8): put(berg(341 + n + 8 * j), 26 + 46 * n, 242 + 46 * j)
    Image.fromarray(im).resize((im.shape[1] * Z, im.shape[0] * Z), 0).save(path)


if __name__ == "__main__": looked_at(sys.argv[1])
