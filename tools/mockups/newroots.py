# Roots drawn from the ground up again (27 December 2026; the owner, of the two arches that stood round the earth of the start room: "let's rebuild these roots from the ground up new design!"). Arches of one thickness, all of a height and all facing one way, read as hoops.
#
# What a root is, seen from above: a strand that winds, thick where it comes from and thin where it goes into the ground, that parts, and lies over and under its like. So each is laid as strands with a height of their own at every place: round, lit from the upper left, in shade where another
# lies over it, throwing a shade on the ground as far off as it is high. (Skins over limbs, as trunks are made, were tried first: at a tile's size they were lumps.) Each is a tile wide, no two alike. Three to choose from:
#
#   A  knot      a knot of them, wound over one another in a low dome that fills the tile, their ends let into the ground all round
#   B  surfaced  one that comes up out of the ground, lies over the tile, and parts
#   C  grown     roots that come out of the rock they stand by, whichever side it is on: over its edge, down its face and out over the floor from the north, in from the side; away from any rock, as B
#
#   python3 -W ignore tools/mockups/newroots.py sheet.png rooms.png          all of them, large, on earth; and each in the start room, round a block of earth (stages/roots.layers)

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403

F = np.float32
WOOD = ramp("#352120", "#4a2e2a", "#643f36", "#825440", "#a27150", "#c0946a", "#dcbc8e")
LEAF = ramp("#24402c", "#2f5a34", "#40773b", "#5c9845", "#83ba52", "#b0d868")
L = np.array([-0.52, -0.60, 0.61], F)


def spline(P, n=70):
    """A smooth way through places."""
    P = np.asarray(P, float); Q = np.vstack([2 * P[0] - P[1], P, 2 * P[-1] - P[-2]]); out = []; m = len(P) - 1
    for i in range(m):
        a, b, c, d = Q[i:i + 4]
        for t in np.linspace(0, 1, n // m, endpoint=False): out.append(0.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t ** 2 + (3 * b - a - 3 * c + d) * t ** 3))
    return np.array(out + [P[-1]])


def laid(strands, seed=0, w=40, high=52, foot=40, light=4.0, under=0.9):
    """
    Strands into a picture whose foot is the middle of its tile's south edge. Each: places (x east, y south of the foot, so north is under 0; how high its middle lies; how thick), and maybe how many knots it has.
    """
    s = Sheet(w, high, w // 2, foot); yy, xx = np.mgrid[0:high, 0:w]; X, Y = xx - w // 2 + 0.5, yy - foot + 0.5; top = np.full((high, w), -9.0, F); tone = np.zeros((high, w), F); thick = np.zeros((high, w), F)
    for j, P in enumerate(strands):
        W = spline(P); x, y, z, r = W.T; run = np.r_[0, np.cumsum(np.hypot(np.diff(x), np.diff(y)))]
        r = r * (1 + 0.10 * np.sin(run * 0.8 + 2.1 * j + seed) * (r > 1.4)); d2 = (X[..., None] - x) ** 2 + (Y[..., None] - (y - z)) ** 2; k = np.argmin(d2 / np.maximum(r, 0.35) ** 2, -1); R = r[k]; dx, dy = (X - x[k]) / R, (Y - (y - z)[k]) / R; q = dx * dx + dy * dy; on = (q < 1) & (z[k] > -0.7 * R)
        nz = np.sqrt(np.maximum(0, 1 - q)); up = z[k] + R * nz; t = under + light * np.maximum(0, dx * L[0] + dy * L[1] + nz * L[2]) + 0.05 * z[k]
        g = field(run[k] * 0.55 + 31 * j + 7 * seed, np.sign(dx * 0.6 + dy) * 3 + 50, 1.6, 9); t = t + np.where(R > 1.9, 0.7 * (g > 0.74) - 0.8 * (g < 0.26), 0.0) - 0.6 * np.clip(1 - (z[k] + 0.4) / 1.2, 0, 1)
        m = on & (up > top); top[m] = up[m]; tone[m] = t[m]; thick[m] = R[m]
    on = top > -8; shade = np.zeros_like(on); cast = np.zeros_like(on)
    for k in range(1, 7):                                                                                                                 # what lies higher to the upper left stands in its light
        h_ = np.full_like(top, -9.0); a, b = int(round(0.62 * k)), int(round(0.78 * k)); h_[a:, b:] = top[:high - a, :w - b]; shade |= on & (h_ > top + 1.05 * k + 0.5); cast |= ~on & (h_ > 0.95 * k - 0.6) & (h_ < 0.95 * k + 7)
    tone[shade] -= 1.1; s.on[:] = on; s.tone = tone; s.top = top; s.cast = cast; s.glow = None
    low = on & ~shifted(on, 0, -1) & (thick > 1.15); tone[low] = np.minimum(tone[low], 1.4); fine_ = on & (thick <= 1.15); tone[fine_] = np.clip(tone[fine_], 1.5, 3.4); T = np.clip(np.round(tone), 0, 6).astype(int)
    for _ in range(1):                                                                                                                    # no lone pixels
        P = np.pad(T, 1, constant_values=-9); N = np.stack([P[:-2, 1:-1], P[2:, 1:-1], P[1:-1, :-2], P[1:-1, 2:]]); lone = on & ((N == T).sum(0) == 0) & ((N >= 0).sum(0) > 1); M_ = np.median(np.where(N < 0, T, N), 0); T = np.where(lone, np.round(M_).astype(int), T)
    s.rgb[on] = np.asarray(WOOD, F)[T[on]]; return s


def sprig(s, x, y, side):
    """A shoot with a few leaves on a root, its foot at a place of the picture."""
    for (dx, dy, t) in ((0, 0, 1), (0, -1, 2), (side, -2, 3), (side * 2, -3, 4), (side * 3, -3, 5), (side * 2, -2, 2), (-side, -2, 3), (-side * 2, -3, 4), (-side, -3, 5), (0, -3, 3), (0, -4, 4), (side, -5, 5), (0, -5, 4)): s.on[s.oy + y + dy, s.ox + x + dx] = True; s.rgb[s.oy + y + dy, s.ox + x + dx] = np.asarray(LEAF[t], F)


# A root as it grows: a way out from (x, y), so thick, `turns` how it bends from piece to piece; at each of `forks` (how far along, to which side, how long, how thick) it lets another go, which bends the other way.
def grow(x, y, way, long, thick, seed, forks=(), high=0.7, dive=True, wander=0.34, thin=0.62):
    n = max(3, int(round(long / 2.6))); P = [(x, y, high, thick)]; ways = [way]
    for k in range(1, n + 1):
        u = k / n; way = way + wander * (h(k, seed, 3) - 0.5) * 2 + 0.16 * np.sin(1.9 * k + seed); x, y = x + np.cos(way) * long / n, y + np.sin(way) * 0.80 * long / n; P.append((x, y, high * (1 - 0.5 * u) + 0.45 * np.sin(3.1 * u * 2 + seed), max(0.62, thick * (1 - thin * u)))); ways.append(way)
    if dive: a, b, c, r = P[-1]; P.append((a + np.cos(way) * 1.3, b + np.sin(way) * 1.0, -1.1, r * 0.8))
    out = [P]
    for (u, side, lo, th, *more) in forks: k = min(n - 1, max(1, int(round(u * n)))); a, b, c, r = P[k]; out += grow(a, b, ways[k] + side, lo, min(th, r), seed * 7 + int(100 * u) + 3, more[0] if more else (), 0.5, True, wander, thin)
    return out


# ---- A: a knot of them, wound over one another in a low dome that fills the tile, their ends let into the ground all round

def toes(cy, places):
    """Ends that reach out over the ground: each from (x, y) how thick, by way of a bend, to where it goes under."""
    return [[(x0, cy + y0, 1.5, r), ((x0 + x1) / 2 + bx, cy + (y0 + y1) / 2 + by, 1.0, r * 0.80), (x1, cy + y1, 0.3, r * 0.50), (x1 + 0.22 * (x1 - x0), cy + y1 + 0.22 * (y1 - y0), -0.9, 0.55)] for (x0, y0, bx, by, x1, y1, r) in places]


KNOTS = (
    (-7.4, [((-6.6, -1.6, 0.6), (-3.8, -2.6, 4.2), (0.2, -0.6, 6.2), (4.0, 1.6, 3.8), (6.4, 2.4, 0.4)), ((5.8, -3.2, 0.6), (3.0, -2.2, 5.0), (-0.6, 0.6, 7.2), (-3.6, 2.8, 3.8), (-5.0, 4.0, 0.4))], ((-5.0, -0.4, 0.4, 0.8, -8.4, 1.6, 1.7), (-2.0, 3.0, -0.8, 0.4, -2.0, 6.4, 1.7), (3.6, 2.6, 0.8, 0.2, 5.0, 6.0, 1.6), (5.0, -0.8, 0.2, -0.8, 8.6, -1.6, 1.5))),
    (-7.4, [((6.4, -1.0, 0.6), (3.6, -2.2, 4.4), (-0.4, -1.0, 6.2), (-3.8, 1.8, 3.8), (-6.4, 2.0, 0.4)), ((-4.8, -4.0, 0.6), (-2.4, -2.4, 5.0), (0.8, 0.8, 7.2), (3.4, 3.0, 3.6), (4.6, 4.2, 0.4))], ((5.0, 0.0, -0.4, 0.8, 8.4, 2.2, 1.7), (1.4, 3.2, 0.8, 0.4, 0.8, 6.8, 1.7), (-3.4, 2.8, -0.8, 0.2, -5.6, 5.6, 1.6), (-5.0, -1.4, -0.2, -0.8, -8.6, -2.0, 1.5))),
    (-7.4, [((-5.4, 1.6, 0.6), (-3.4, 0.6, 4.2), (0.0, -1.4, 6.4), (3.6, -1.6, 4.2), (6.2, -0.4, 0.4)), ((-2.6, -4.4, 0.6), (-1.6, -2.2, 5.2), (1.0, 0.8, 7.2), (2.6, 3.2, 3.6), (2.6, 4.6, 0.4))], ((-4.4, 1.8, -0.6, 0.6, -7.0, 4.8, 1.7), (-0.6, 3.4, -0.6, 0.4, -1.4, 6.8, 1.6), (4.6, 1.4, 0.4, 0.8, 7.8, 3.6, 1.7), (-4.4, -1.6, -0.2, -0.8, -8.4, -2.4, 1.4))))


def knot(k):
    cy, bands, ends = KNOTS[k % 3]; return laid(toes(cy, ends) + [[(x, cy + y, z, r) for (x, y, z), r in zip(b, (1.7, 2.6, 3.0, 2.5, 1.6))] for b in bands], k, w=44)


# ---- B: one that comes up out of the ground, lies over the tile, and parts

def surfaced(k):
    P = ([[(3.0, -8.6, 1.5, 1.9), (4.6, -11.0, 1.0, 1.6), (7.4, -11.4, 0.6, 1.1), (9.2, -13.0, -0.9, 0.6)], [(-1.6, -7.8, 1.8, 2.2), (-2.4, -4.8, 1.1, 1.8), (-5.2, -3.4, 0.7, 1.3), (-6.0, -1.0, -0.9, 0.7)], [(4.0, -7.6, 1.3, 1.7), (4.0, -4.8, 0.9, 1.4), (6.6, -3.0, 0.6, 1.0), (6.8, -1.0, -0.9, 0.6)],
          [(-8.8, -11.4, -2.6, 2.2), (-6.2, -11.0, 1.4, 2.7), (-3.0, -8.6, 2.9, 3.1), (0.6, -8.8, 2.4, 2.8), (3.8, -7.4, 1.4, 2.1), (6.4, -7.8, 0.7, 1.4), (9.0, -6.4, -0.9, 0.7)]],
         [[(-3.4, -7.4, 1.5, 1.9), (-5.4, -9.6, 1.0, 1.6), (-8.0, -9.6, 0.6, 1.1), (-9.4, -11.2, -0.9, 0.6)], [(1.4, -8.2, 1.8, 2.2), (3.2, -5.4, 1.1, 1.8), (6.0, -4.6, 0.7, 1.3), (7.4, -2.2, -0.9, 0.7)], [(-3.8, -6.4, 1.3, 1.7), (-3.2, -3.8, 0.9, 1.4), (-5.4, -2.0, 0.6, 1.0), (-5.0, -0.4, -0.9, 0.6)],
          [(7.8, -13.4, -2.6, 2.2), (5.8, -11.6, 1.4, 2.7), (2.6, -9.6, 2.9, 3.1), (-0.8, -8.4, 2.4, 2.8), (-4.0, -7.0, 1.4, 2.1), (-6.6, -6.0, 0.7, 1.4), (-9.0, -6.4, -0.9, 0.7)]],
         [[(-1.0, -8.0, 1.7, 2.2), (-4.0, -7.0, 1.1, 1.8), (-5.8, -4.4, 0.7, 1.3), (-8.6, -3.6, -0.9, 0.7)], [(1.0, -8.4, 1.7, 2.1), (4.2, -8.8, 1.1, 1.7), (6.2, -6.6, 0.7, 1.2), (9.0, -6.8, -0.9, 0.7)],
          [(-3.4, -15.0, -2.6, 2.1), (-2.6, -13.2, 1.4, 2.6), (0.4, -11.4, 2.8, 3.0), (0.2, -8.2, 2.2, 2.7), (1.8, -5.0, 1.2, 2.0), (0.8, -2.6, 0.7, 1.4), (2.6, -0.6, -0.9, 0.7)]])[k % 3]
    return laid(P, k + 5, w=44)


# ---- B again (the owner, of the three: "I like small, tile-based surfaced roots. B IS CLOSEST but can be improved a tad"). What made the first look like a lizard: a body in the middle of the tile, and all its legs to the south. So now a root runs through its tile: it comes up out of the ground at
# one edge, winds over it, low, and goes under again at another, where the earth is pushed up round it; what it lets go parts to whichever side, up as often as down; and it is worn pale along its back, with a line of grain down its side.

RUNS = (
    # winding from the west to the east, one let go up and one down
    ([[(0.8, -8.0, 1.6, 2.0), (3.0, -11.0, 1.0, 1.7), (6.4, -12.8, -0.9, 1.1)], [(-1.8, -9.0, 1.7, 2.0), (-2.6, -5.8, 1.0, 1.7), (-5.8, -3.2, -0.9, 1.1)], [(-7.4, -9.0, -1.8, 1.5), (-5.0, -10.8, 1.2, 2.3), (-1.4, -9.4, 2.4, 2.9), (1.8, -6.4, 2.3, 2.8), (4.8, -5.2, 1.2, 2.1), (7.4, -7.0, -1.5, 1.3)]], ((-6.8, -9.2), (6.8, -6.8))),
    # from the north-east to the south-west
    ([[(1.2, -9.4, 1.7, 2.1), (3.6, -6.8, 1.0, 1.8), (4.4, -3.6, 0.3, 1.4), (5.6, -2.0, -1.0, 1.0)], [(-1.6, -7.6, 1.6, 1.9), (-4.4, -9.6, 0.9, 1.6), (-6.8, -11.4, -0.9, 1.1)], [(7.0, -14.0, -1.8, 1.5), (5.0, -12.2, 1.2, 2.3), (1.8, -9.8, 2.4, 2.9), (-1.6, -7.2, 2.3, 2.8), (-4.0, -4.6, 1.2, 2.1), (-6.8, -3.4, -1.5, 1.3)]], ((6.4, -13.4), (-6.4, -3.6))),
    # from the north to the south
    ([[(0.4, -8.8, 1.7, 2.0), (3.6, -10.4, 1.0, 1.7), (6.8, -9.8, -0.9, 1.1)], [(0.2, -6.4, 1.6, 2.0), (-3.0, -4.8, 1.0, 1.7), (-6.2, -5.2, -0.9, 1.1)], [(-3.8, -15.0, -1.8, 1.5), (-3.2, -12.8, 1.2, 2.3), (-0.6, -10.2, 2.4, 2.9), (0.6, -6.8, 2.3, 2.8), (2.8, -4.0, 1.2, 2.1), (4.6, -1.8, -1.5, 1.3)]], ((-3.6, -14.2), (4.2, -2.2))),
    # one that goes under and comes up again
    ([[(-1.2, -3.4, -1.7, 1.4), (0.8, -5.2, 0.9, 2.0), (3.6, -5.6, 1.7, 2.3), (6.0, -4.2, 0.6, 1.8), (7.4, -2.4, -1.5, 1.2)], [(-2.0, -11.6, 1.8, 1.8), (0.4, -13.6, 1.0, 1.6), (3.8, -14.0, -0.9, 1.0)], [(-7.2, -8.0, -1.8, 1.5), (-5.6, -10.4, 1.2, 2.3), (-2.4, -11.4, 2.5, 2.8), (0.8, -9.8, 1.6, 2.6), (2.0, -7.8, -0.4, 2.0), (2.4, -6.8, -2.0, 1.5)]], ((-6.8, -8.4), (-0.8, -3.6), (6.8, -2.8))),
    # two that cross
    ([[(-7.0, -3.4, -1.7, 1.4), (-4.8, -5.0, 1.0, 2.0), (-1.0, -7.8, 1.6, 2.4), (2.8, -11.0, 1.2, 2.1), (4.8, -13.4, 0.2, 1.5), (5.6, -14.8, -1.4, 1.0)], [(-6.6, -13.4, -1.7, 1.4), (-4.4, -11.6, 1.2, 2.1), (-0.8, -8.8, 3.9, 2.5), (3.0, -5.8, 3.0, 2.4), (5.2, -3.8, 0.8, 1.8), (7.0, -3.2, -1.4, 1.1)]], ((-6.6, -3.6), (5.2, -14.2), (-6.2, -13.0), (6.6, -3.2))))


# "Better - but they can't overlap the rocks/walls. Maybe a tad smaller within their tiles?" So each is laid as much smaller as it takes to lie wholly on its own tile, a pixel off its edges, its shade and all.
WIDE, HIGH_ = 14, 14


def fitted(strands, ends, seed):
    """The strands as large as fit the tile, about its middle: the picture, and where its ends are."""
    for k in np.arange(1.0, 0.5, -0.01):
        q = lambda x, y, z, r: (x * k + ox, (y + 8) * k - 8 + oy, z * k, max(0.9, r * (0.45 + 0.55 * k))); ox = oy = 0.0
        for _ in range(3):
            s = laid([[q(*p) for p in P] for P in strands], seed, w=40, light=4.7, under=0.7); ys, xs = np.nonzero(s.on); x0, x1, y0, y1 = xs.min() - s.ox, xs.max() - s.ox, ys.min() - s.oy, ys.max() - s.oy; ox -= (x0 + x1 + 1) / 2; oy -= (y0 + y1 + 1) / 2 + 8
        if x1 - x0 + 1 <= WIDE and y1 - y0 + 1 <= HIGH_: break
    s.ends = [(a * k + ox, (b + 8) * k - 8 + oy) for a, b in ends]; yy, xx = np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]]; on_tile = (xx - s.ox >= -8) & (xx - s.ox < 8) & (yy - s.oy >= -16) & (yy - s.oy < 0); s.on &= on_tile; s.cast &= on_tile; s.way = [[q(*p) for p in P] for P in strands]; return s


def run(k): P, ends = RUNS[k % 5]; return fitted(P, ends, k + 21)


def cut(k):
    """What is left of one that was cut: its two ends in the ground, sawn, their pale wood to be seen."""
    whole = run((0, 1, 3)[k % 3]); W = spline(whole.way[-1], 60); n = len(W); one, two = W[:int(0.36 * n):4], W[int(0.74 * n)::4]
    s = laid([[tuple(p) for p in q] for q in (one, two) if len(q) > 1], k + 31, w=40, light=4.7, under=0.7); s.ends = whole.ends[:2]
    for (x, y, z, r) in (one[-1], two[0]):
        for dy in range(-3, 4):
            for dx in range(-3, 4):
                u, v = s.ox + int(np.floor(x)) + dx, s.oy + int(np.floor(y - z)) + dy; d = np.hypot(dx / (0.92 * r), dy / (0.78 * r))
                if d <= 1.0 and 0 <= v < s.on.shape[0]: s.on[v, u] = True; s.cast[v, u] = False; s.rgb[v, u] = np.asarray(("#f0dcb4", "#dcbb88", "#a97c52")[0 if 0.30 < d < 0.75 else 1 if d <= 0.30 else 2 if dx + dy > 0 else 1] and [int(("#f0dcb4", "#dcbb88", "#a97c52")[0 if 0.30 < d < 0.75 else 1 if d <= 0.30 else 2 if dx + dy > 0 else 1][q:q + 2], 16) for q in (1, 3, 5)], F)
    ys, xs = np.nonzero(s.on); off = (xs.min() - s.ox + xs.max() - s.ox + 1) // 2; s.ox += off; s.ends = [(a - off, b) for a, b in s.ends]; xx = np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]][1]; s.on &= (xx - s.ox >= -7) & (xx - s.ox < 7)          # in the middle of its tile, a pixel clear on either side
    return s


def earthed(im, s, x, y):
    """The ground round where a root comes up and goes under: a hollow at its side away from the light, the earth pushed up a little on the other, some crumbs."""
    H, W = im.shape[:2]; yy, xx = np.mgrid[0:H, 0:W]
    for n, (a, b) in enumerate(getattr(s, "ends", ())):
        u, v = xx + 0.5 - x - a, yy + 0.5 - y - b; d = np.hypot(u / 2.9, v / 2.1) + 0.30 * (specks(xx, yy, 77) - 0.5); im[(d < 1) & (u + v > -0.6)] *= 0.78; im[(d < 1) & (u + v <= -0.6)] *= 1.06
        for k in range(2): p, q = int(x + a + 3.4 * np.cos(2.9 * k + n * 1.3)), int(y + b + 2.4 * np.sin(2.9 * k + n * 1.3)); im[q, p] *= 1.09; im[q + 1, p] *= 0.84


def for_the_game(s):
    """One as the low plants are written out (export_plants.py): its foot where a plant's is, the hollows round its ends among its shade."""
    yy, xx = np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]]
    for (a, b) in s.ends: u, v = xx - s.ox + 0.5 - a, yy - s.oy + 0.5 - b; s.cast |= (np.hypot(u / 2.6, v / 1.8) < 1) & (u + v > -0.4) & ~s.on
    s.cast &= (xx - s.ox >= -8) & (xx - s.ox < 8) & (yy - s.oy >= -16) & (yy - s.oy < 0); s.deep = np.zeros_like(s.on); s.oy -= 5; return s


# ---- C: out of the rock they stand by: over its edge and down its face from the north, out from under it at its sides

def grown(side, k=0):
    if side == "north":
        m = 1 if k % 2 == 0 else -1; P = [
            [(9.0 * m, -19.4, 15.8, 0.55), (7.4 * m, -18.0, 16.2, 0.9), (5.8 * m, -16.6, 14.6, 1.3), (5.0 * m, -16.0, 12.0, 1.5), (4.0 * m, -15.6, 8.6, 1.6), (2.4 * m, -14.8, 5.0, 1.8), (1.0 * m, -13.6, 2.0, 1.9)],
            [(-0.6 * m, -13.4, 1.8, 2.5), (-3.6 * m, -11.4, 1.2, 2.2), (-5.2 * m, -8.2, 0.8, 1.7), (-8.4 * m, -6.6, -0.9, 0.8)], [(0.8 * m, -13.0, 1.8, 2.4), (4.2 * m, -11.2, 1.2, 2.0), (5.6 * m, -7.4, 0.8, 1.6), (8.4 * m, -5.0, -0.9, 0.8)],
            [(-8.0 * m, -19.8, 15.6, 0.6), (-6.2 * m, -18.4, 16.2, 1.2), (-3.4 * m, -17.2, 16.2, 1.9), (-1.6 * m, -16.2, 13.4, 2.4), (-1.8 * m, -15.6, 10.2, 2.5), (-0.4 * m, -15.0, 6.6, 2.8), (0.8 * m, -14.0, 3.0, 3.0), (0.2 * m, -10.6, 1.4, 2.6), (-1.2 * m, -7.0, 1.0, 2.0), (0.4 * m, -3.6, 0.6, 1.5), (-0.6 * m, -0.8, -0.9, 0.8)]]
    elif side in ("west", "east"):
        m = -1 if side == "west" else 1; P = [
            [(4.8 * m, -9.2, 1.8, 2.3), (3.2 * m, -12.0, 1.1, 1.9), (0.2 * m, -12.2, 0.7, 1.4), (-2.0 * m, -14.4, -0.9, 0.7)], [(5.4 * m, -7.8, 1.8, 2.3), (4.4 * m, -4.6, 1.1, 1.9), (1.4 * m, -4.0, 0.7, 1.4), (0.2 * m, -1.0, -0.9, 0.7)], [(-1.6 * m, -8.4, 1.0, 1.4), (-3.4 * m, -11.0, 0.6, 1.0), (-6.4 * m, -11.6, -0.9, 0.6)], [(10.8 * m, -10.4, 5.2, 2.2), (8.2 * m, -9.6, 3.6, 2.9), (5.0 * m, -8.4, 1.8, 2.9), (1.6 * m, -9.2, 1.2, 2.3), (-2.0 * m, -7.6, 0.9, 1.8), (-5.0 * m, -8.2, 0.5, 1.2), (-8.4 * m, -6.6, -0.9, 0.7)]]
    else:
        P = [[(-0.4, -5.4, 1.6, 2.4), (-3.6, -7.0, 1.0, 1.9), (-4.8, -10.2, 0.6, 1.3), (-8.0, -11.2, -0.9, 0.7)], [(0.6, -5.4, 1.6, 2.4), (4.0, -7.4, 1.0, 1.8), (5.0, -10.6, 0.6, 1.3), (8.2, -11.0, -0.9, 0.7)], [(0.4, -4.0, 1.8, 2.8), (-0.6, -7.2, 1.4, 2.4), (0.8, -10.6, 0.9, 1.7), (-0.6, -14.4, -0.9, 0.7)]]
    return laid(P, k + 11, w=44, high=64, foot=50)


# ---- a sheet of them all, large, on earth

def sheet(out, k=6):
    from PIL import Image
    import grounds as N
    rows = [[run(0), run(1), run(2), run(3), run(4)], [surfaced(0), cut(0), cut(1), cut(2)], [grown("north", 0), grown("north", 1), grown("west"), grown("east"), grown("south")]]; W, H = 5 * 44, 3 * 50; yy, xx = np.mgrid[0:H, 0:W].astype(F); im = N.earth(xx, yy)
    for r, line in enumerate(rows):
        for c, s in enumerate(line):
            x, y = 22 + 44 * c, 40 + 50 * r; earthed(im, s, x, y)
            for m, what in ((s.cast, None), (s.on, s.rgb)):
                a, b = np.nonzero(m); v, u = a - s.oy + y, b - s.ox + x; ok = (v >= 0) & (v < H) & (u >= 0) & (u < W); im[v[ok], u[ok]] = im[v[ok], u[ok]] * 0.62 if what is None else what[a[ok], b[ok]]
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * k, H * k), 0).save(out)


# ---- each in the start room, round a block of earth

class Room(Place):
    """The start room's block with roots at its sides and its foot, as the game lays them, and a few along the north wall; torches; the explorer for size."""
    AROUND = ((7, 5, "east"), (10, 5, "west"), (8, 6, "north"), (9, 6, "north")); WALL = ((6, 2, "north"), (11, 2, "north"))

    def __init__(self, look):
        super().__init__("roots"); self.day[:] = 0; self.rays[:] = 0; self.stone[:] = True
        for n, (tx, ty, side) in enumerate(self.AROUND + self.WALL): s = look(side, n); self.put(s, tx + 0.5, ty + 1.0, shade=False); earthed(self.img, s, tx * 16 + 8, ty * 16 + 16); self.under(s, tx * 16 + 8, ty * 16 + 16)
        for (tx, ty) in ((4, 3), (14, 3), (4, 7), (14, 7)): self.light(tx * 16 + 8, ty * 16 + 6, 7.0, (1.0, 0.72, 0.44), 0.86, 0.05)

    def under(self, s, x, y):
        a, b = np.nonzero(s.cast); v, u = a - s.oy + y, b - s.ox + x; ok = (v >= 0) & (v < self.H) & (u >= 0) & (u < self.W); self.img[v[ok], u[ok]] *= 0.66

    def shown(self): return self.picture(24, 2, 240, 146, 2.0, [(118.5, sprite("sprites/explorer-South-0.*.png"), 186, 118, None, False)], [(186, 112, 5.0, (0.62, 0.60, 0.60), 0.4)], (0.46, 0.44, 0.48), day=0.0, bloom=0.3)


LOOKS = (("B  BEFORE", lambda side, n: surfaced(n)), ("B  NEW", lambda side, n: run((4, 0, 3, 1, 2, 0)[n])))


def rooms(out, k=5):
    from PIL import Image, ImageDraw, ImageFont
    font = ImageFont.truetype(os.path.join(REPO, "assets", "fonts", "Tiny5.ttf"), 56); rows = []
    for (name, look) in LOOKS:
        im = Image.fromarray(np.clip(Room(look).shown(), 0, 255).astype(np.uint8)).resize((240 * k, 146 * k), 0); d = ImageDraw.Draw(im); [d.text((22 + p, 660 + q), name, font=font, fill=(24, 18, 26)) for p in (-4, 0, 4) for q in (-4, 0, 4)]; d.text((22, 660), name, font=font, fill=(255, 226, 150)); rows += [np.asarray(im), np.zeros((14, 240 * k, 3), np.uint8)]
    Image.fromarray(np.concatenate(rows[:-1], 0)).save(out)


def shapes(out, k=5):
    """The five of them on earth and on loam."""
    from PIL import Image, ImageDraw, ImageFont
    import grounds as N
    W, H = 240, 2 * 34; yy, xx = np.mgrid[0:H, 0:W].astype(F); im = np.where((yy < 34)[..., None], N.earth(xx, yy), N.loam(xx, yy))
    for r in range(2):
        for c in range(5):
            s = run(c); x, y = 26 + 47 * c, 26 + 34 * r; earthed(im, s, x, y)
            for m, what in ((s.cast, None), (s.on, s.rgb)): a, b = np.nonzero(m); v, u = a - s.oy + y, b - s.ox + x; ok = (v >= 0) & (v < H) & (u >= 0) & (u < W); im[v[ok], u[ok]] = im[v[ok], u[ok]] * 0.66 if what is None else what[a[ok], b[ok]]
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * k, H * k), 0).save(out)


if __name__ == "__main__": sheet(sys.argv[1]); len(sys.argv) > 2 and rooms(sys.argv[2]); len(sys.argv) > 3 and shapes(sys.argv[3])
