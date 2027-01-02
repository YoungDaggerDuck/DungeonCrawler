# The crowns of the trees that bear leaves (decision 0276). The owner, 1 January 2027, over five rounds: "They look like some shapes plasted on top of each other but not as coherent lush leafy crowns!"; "ours are very dense and dont look FLUFFY and bushy"; "Because now they seem a bit too NOISY and FRIZZY"; of the willow of Reedmere: "You also made these so good!"; "Maybe darken the colors of the leaves a bit? Looks a little too playdough".
#
# A crown is built in space, as all else that grew there is (far/space.py), and looked at with the game's own camera: a few rounds, one higher than the next, the small ones in front; and on each of them leaves, one over the next like shingles, all running the same way, from its top outward and down. A leaf takes its light from the round it lies on, so that the crown is a few large soft
# things and no heap of small ones, and is told from the next by a line of shade under its tip, and not everywhere. At the lower edge of a round the leaves are longer and hang out: that, and no noise, is what makes it bushy. Muted tones, no shine, and its edge a step deeper than what it goes round.
#
# The trunks are stems.py's, the palms, spruces and bare trees trees.py's. To look at them:
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/leafcrowns.py out.png [oak,birch,gold,cherry,autumn,young,fruit,moss,snow] [zoom]

import math
import os
import random
import sys

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(HERE, "far")]
import numpy as np  # noqa: E402
from scipy import ndimage  # noqa: E402
import stems as S  # noqa: E402
from crowns import Boughs, flowered  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402
from space import K, Round, Stuff, see  # noqa: E402
from trees import stems  # noqa: E402

F, TURN = np.float64, 2.39996
GREEN = "#12322f #184738 #215d3e #307643 #4b9049 #73ab51 #a6c75f"
SILVER = "#163a3c #1f514b #2e6a59 #448467 #629d74 #8cba88 #bdd9aa"
GOLD = "#45292a #6a4428 #946428 #bd8930 #d9ac42 #eaca60 #f6e398"
ROSE = "#57244e #7a3562 #a14c7a #c66e94 #e094af #f1b8c8 #fbdae0"
RUST = "#3f1a28 #64262c #8f372b #b8502c #d67231 #e99842 #f7c36a"
CRIMSON = "#36162c #581e35 #812b38 #a83e39 #c85c40 #df874f #f1b576"
HONEY = "#42262a #664026 #8f5f26 #b78230 #d5a53c #e8c356 #f5de8a"
ORCHARD = "#173530 #214a38 #2e623f #428046 #619c4d #88b458 #b6cc66"
JUNGLE = "#1b3329 #27472c #385f31 #517a38 #759642 #9fb04c #cbc96a"
WINTER = "#153a40 #1e4f4c #2c6656 #3f7d60 #a9bfe6 #dbe6f8 #ffffff"                                 # four of leaves in the cold, three of snow
APPLE, PEAR, PLUM = ramp("#6a1f32", "#9a2c38", "#c9463e", "#e8744c", "#fbb37a"), ramp("#6b5a1e", "#98842a", "#c4b038", "#e2d254", "#f6ee94"), ramp("#35204e", "#51306e", "#744690", "#9a68b0", "#c89cd4")
BARK = dict(oak=S.OAKBARK, cherry=S.CHERRYBARK, birch=S.WHITEBARK, young=S.OAKBARK)


class Leaf(Round):
    """A leaf: it lies where it lies, and is lit mostly as the round it lies on is there; `own`: how much as it lies itself."""
    def on(s, middle, size, own): s.middle, s.dome, s.much = np.asarray(middle, F), np.asarray(size, F), own; return s

    def normal(s, P):
        n = (P - s.middle) / s.dome ** 2; n = n / np.maximum(np.linalg.norm(n, axis=-1, keepdims=True), 1e-9); n = n * (1 - s.much) + Round.normal(s, P) * s.much
        return n / np.maximum(np.linalg.norm(n, axis=-1, keepdims=True), 1e-9)


def crown(domes, seed, tones, long=4.2, wide=2.7, thick=.9, close=.52, lift=.45, low=1.80, body=.90, leafy=.38, turn=.35, skirt=1.15, hang=1.35, out=1.5, lump=.10, rest=.2, snow=0., base=.55, gain=5.3, dark=2.0, shut=3.2, vary=1.4, soft=(1.9, .42), far=3.4):
    """
    {(row, column): (stuff, tone, leaf)} of rounds, from the far to the near: (across from the trunk's foot, up from it, half as broad, half as high, how far toward us).
    Leaves so `long` and `wide`, so `close`; `lift`: how far their tips stand off; `low`: how far round they go; from `skirt` down they are up to `hang` times as long and stand off `out` more; `lump`: how far from round a round is; `rest`: how many of them throw no line of shade.
    `snow`: how far a leaf has to look up for snow to lie on it; 0 for none.
    """
    rng = random.Random(seed); shapes, whose, stuffs = [], {}, dict(leaf=Stuff(tones, base=base, gain=gain, dark=dark, shut=shut, vary=vary, soft=soft))
    if snow: stuffs["snow"] = Stuff("#a9bfe6 #dbe6f8 #ffffff", base=-.9, gain=3.5, dark=1.0, shut=1.4, vary=.9)
    for n, (x, up, rx, ry, y) in enumerate(domes):
        z = up + K * y; a, b, c = rx, ry * .86, ry * .80; whose[len(shapes)] = n; shapes.append(Leaf((x, y, z), a * body, b * body, c * body, of="leaf", own=.35).on((x, y, z), (a, b, c), 0))
        many = int(6.2832 * (a * b + a * c + b * c) / 3 * (1 - math.cos(low)) / (math.pi * long * wide * close)); first = rng.random() * 6.28
        for k in range(many):
            # A golden turn on from the last, and a little farther down.
            ct = 1 - (k + .3) / many * (1 - math.cos(low)); th = math.acos(ct); st = math.sin(th); phi = k * TURN + first + rng.uniform(-.15, .15); uneven = 1 + lump * (math.sin(3 * phi + seed + n * 2.1) * .6 + math.sin(5 * phi + seed * 1.7 + n) * .4) * st; below = max(0, th - skirt)
            at = np.array([x + a * st * math.cos(phi) * uneven, y + b * st * math.sin(phi) * uneven, z + c * ct]); yaw = math.atan2(b * math.sin(phi), a * math.cos(phi)) + rng.uniform(-turn, turn) * (1.6 if th < .5 else 1); pitch = math.atan2(c * st, math.hypot(a, b) / 1.414 * max(ct, -.2) + 1e-6) if ct > 0 else 1.5
            size = .86 + .32 * rng.random(); length = size * (1 + (hang - 1) * min(1, below / .3) * (.5 + rng.random())); white = False
            if snow: way = np.array([st * math.cos(phi) / a, st * math.sin(phi) / b, ct / c]); white = way[2] / np.linalg.norm(way) > snow + .16 * (rng.random() - .5)
            whose[len(shapes)] = n
            shapes.append(Leaf(at + (np.array([0, 0, .5]) if white else 0), long * length * (1.1 if white else 1), wide * size * (1.35 if white else 1), thick, yaw=yaw, pitch=pitch - lift * (.7 + .6 * rng.random()) * (1 + out * below), of="snow" if white else "leaf", own=rng.random()).on((x, y, z), (a, b, c), leafy))
    X = int(max(abs(d[0]) + d[2] for d in domes) + 8); top = int(max(d[1] + d[3] for d in domes) + 10); P = see(shapes, stuffs, (-X, X + 1, -top, -4), sub=2, far=far); last = len(tones.split()) - 1; o = {}
    for (r, c), (k, t, i) in P.items():
        over = P.get((r - 1, c))
        if k == "leaf" and over is not None and over[0] == "snow": t -= 2                          # (dark under what snow lies there)
        elif k == "leaf" and over is not None and over[2] != i and whose[over[2]] == whose[i] and h(over[2], seed, 5) > rest: t -= 1      # under a leaf's tip
        o[r, c] = (k, max(0, min(last, t)), i)
    for (r, c), (k, t, i) in list(o.items()):                                                       # its edge: a step deeper, and snow's is blue, or it is lost on snow
        down, side, up, left = (q not in P for q in ((r + 1, c), (r, c + 1), (r - 1, c), (r, c - 1)))
        if k == "snow": t = 0 if down or side or up or left else t
        elif down or side: t = max(0, t - 1)
        elif up or left: t = max(0, t - (1 if t > 3 else 0))
        o[r, c] = (k, t, i)
    return o


class Canvas:
    """A crown as it stands over its trunk: where it is, in which tone; and what is hung on it by hand."""
    def __init__(s, domes, seed, across=100, high=108, foot=12):
        s.W, s.H, s.ox, s.oy, s.domes, s.seed = across, high, across // 2, high - foot, domes, seed; s.on, s.t = np.zeros((high, across), bool), np.zeros((high, across), F); yy, xx = np.mgrid[0:high, 0:across]; s.X, s.Y = xx - s.ox + .5, s.oy - yy - .5

    def lay(s, picture):
        for (r, c), (k, t, i) in picture.items():
            a, b = s.oy + r, s.ox + c
            if 0 <= a < s.H and 0 <= b < s.W: s.on[a, b] = True; s.t[a, b] = 4 + t if k == "snow" else t
        return s

    def lens(s, x, y, dx, dy, long, wide, fat=.45, root=.7, tip=.9, grip=.15):
        """A leaf: from (x, y) along (dx, dy); `grip` how much of it lies behind that place, `fat` where it is broadest, `root` and `tip` how it runs together there."""
        d = np.hypot(dx, dy) or 1; dx, dy = dx / d, dy / d; u, v = (s.X - x) * dx + (s.Y - y) * dy, (s.X - x) * dy - (s.Y - y) * dx; q = u / long + grip; w = wide / 2 * np.where(q < fat, np.clip(q / fat, 0, 1) ** root, np.clip((1 - q) / (1 - fat), 0, 1) ** tip); return (q > 0) & (q < 1) & (np.abs(v) < np.maximum(w, .5))

    def twig(s, x, y, long, seed, t=2.6, w=2.4, l=3.8, step=2.0, blossom=False, taper=.35):
        """What hangs out of it: leaves by turns to the left, in the light, and to the right, ever smaller; or blossoms, one or two side by side."""
        L, q, side, i = [], 0., 1 if h(seed, 3, 5) > .5 else -1, 0
        while q < long: L.append((x + (.9 if blossom else .4) * np.sin(q * .45 + seed * 1.7), y - q, q / long, side, i)); q += step * (.8 + .4 * h(i, seed, 51)); side = -side; i += 1
        for cx, cy, f, sd, i in reversed(L):
            k = 1 - taper * f
            if not blossom: M = s.lens(cx + sd * l * .30 * k, cy - l * .25 * k, sd * (.95 - .5 * f), -1, l * k, w * k, .45, .6, .9, .5); s.on |= M; s.t[M] = t + (.5 if sd < 0 else -.9); continue
            for m in range(2 if h(i, seed, 52) < .62 - .4 * f else 1):
                r = w * (.52 + .26 * h(i, seed, 53 + m)) * k; px, py = cx + sd * (1.5 if m == 0 else -1.4) * (.5 + .7 * h(i, seed, 55 + m)) * k, cy + .8 * (h(i, seed, 57 + m) - .5); off = lambda a, b: np.hypot(s.X - px + a, s.Y - py + b); D = off(0, 0) < r + .25; g = t + .8 * (h(i, seed, 59 + m) - .5) - (.5 if px > cx else 0)
                under = (off(-.9, .9) < r + .5) & ~D & s.on; s.t[under] = np.minimum(s.t[under], g - 1.6); s.on |= D; s.t[D] = g - .9; s.t[D & (off(.8, -.8) < r)] = g
                if h(i, seed, 61 + m) > .45: s.t[D & (off(1.0, -1.0) < r * .62)] = g + 1

    def beard(s, x, y, wide, long, seed, t=3.1):
        """Moss that hangs from it: strands side by side that run together to a tip, lit on their left, dark where they come out from under the leaves."""
        for c in range(wide):
            d = abs(c - (wide - 1) * (.42 + .16 * h(seed, 5, 71))) / (wide / 2 + .3); n = int(long * max(0, 1 - d) ** .62 * (.82 + .3 * h(c, seed, 72)) + 1.5); own = (.55 if (c + seed) % 2 == 0 else -.45) + (.5 if c < wide * .4 else -.4 if c > wide * .68 else 0)
            for r in range(n): i, j = int(s.oy - y + r), int(np.floor(x - wide / 2 + c + s.ox + .6 * np.sin(r * .35 + seed))); s.on[i, j] = True; s.t[i, j] = t + own - 1.9 * np.clip(1 - r / 3.5, 0, 1) - (1.0 if r == n - 1 else 0) + .5 * r / max(4, n)

    def bones(s, w, top):
        """What bears it: a bough to the middle of every larger round, and twigs from it."""
        b = Boughs(s.W, s.H, s.H - s.oy)
        for n, (x, y, rx, ry, *_) in enumerate([d for d in s.domes if (d[2] + d[3]) / 2 > 8.5]):
            a = np.array([np.sign(x) * 1.5, top]); e = np.array([x * .82, y - .15 * ry]); mid = a * .45 + e * .55 + np.array([x * .16, -abs(x) * .10 - 1.0]); L = b.limb([a, a * .6 + mid * .4 + np.array([0, .5]), mid, e], w * (1.0 if abs(x) < 10 else .9), w * .45)
            for j, (f, turn) in enumerate(((.55, 1), (.75, -1), (1.0, 1), (1.0, -1))):
                i = min(len(L) - 2, int(f * (len(L) - 1))); d = L[min(i + 3, len(L) - 1)] - L[max(i - 3, 0)]; d = d / (np.hypot(*d) or 1); q = turn * (.7 + .4 * h(s.seed, n * 7 + j, 81)); v = np.array([d[0] * np.cos(q) - d[1] * np.sin(q), d[0] * np.sin(q) + d[1] * np.cos(q)]); l = min(rx, ry) * (.55 + .35 * h(s.seed, n * 7 + j, 82))
                b.limb([L[i], L[i] + v * l * .5 + np.array([0, .4]), L[i] + v * l], w * .42, w * .25)
        return b

    def coloured(s, tones, rgb):
        """Its tones laid over a picture, the dark ones a little nearer to each other."""
        T = np.asarray(tones, F); v = s.t[s.on]; v = np.where(v < 2.0, 2.0 - (2.0 - v) * .70, v); rgb[s.on] = T[np.clip(np.round(v).astype(int), 0, len(T) - 1)]

    def stand(s, tones, kind, trunk, w, top):
        """The crown over its boughs over its trunk; what comes out from under the crown lies in its shade, three steps of two pixels, and then the day."""
        t = stems(kind, trunk); o = Sheet(s.W, s.H, s.ox, s.oy); B = np.asarray(BARK[kind], F); rgb = np.zeros(o.rgb.shape); b = s.bones(w, top); o.on |= b.on; rgb[b.on] = B[np.clip(np.round(b.t[b.on] - .6).astype(int), 0, len(B) - 1)]
        i0, j0 = np.nonzero(t.on); i, j = i0 - t.oy + s.oy, j0 - t.ox + s.ox; o.on[i, j] = True; rgb[i, j] = np.asarray(t.rgb, F)[i0, j0]; far = np.full(s.on.shape, 99)
        for d in range(6, 0, -1): far[np.roll(s.on, d, 0) & ~s.on] = d
        keep = np.array([1, .55, .55, .70, .70, .86, .86] + [1] * 93); m = o.on & ~s.on; rgb[m] *= np.where(far[m][:, None] < 99, keep[far[m]][:, None] * np.array([1, 1, 1.07]), 1); o.rgb[:] = np.clip(np.round(rgb), 0, 255); s.coloured(tones, o.rgb); o.on |= s.on; o.leafy = s.on.copy(); return o


# Each kind's three (or four): its rounds from the far to the near. The first two are large, one behind the other, and small ones stand in front of them: of all the builds the owner saw, this is the one he kept.
TWO = [(8, 53, 24, 19, -16), (-15, 41, 18, 15, -1), (20, 33, 13, 10.5, 12), (0, 28, 15, 10.5, 18)]
SEVEN = [(8, 59, 18, 13.5, -18), (-12, 52, 17, 13.5, -9), (21, 44, 14.5, 12, -3), (2, 41, 15.5, 12, 7), (-21, 35, 12.5, 10, 9), (16, 30, 13.5, 10, 16), (-5, 28, 13.5, 9.5, 19)]
TEN = [(8, 61, 16, 12, -20), (-9, 57, 15, 12.5, -13), (21, 48, 14, 12, -6), (-20, 44, 13.5, 12, -2), (3, 45, 16, 12.5, 5), (-9, 32, 13.5, 10, 15), (13, 32, 14, 10.5, 14), (-25, 32, 8.5, 7, 13), (27, 33, 8, 7, 11), (3, 25, 9, 6.5, 20)]
BIRCHES = [[(3, 69, 11, 10, -14), (-7, 58, 12, 10.5, -7), (9, 53, 12, 10.5, -1), (-7, 44, 11.5, 9.5, 7), (7, 38, 12, 9.5, 13), (-5, 32, 10, 7.5, 18)], [(-2, 71, 10.5, 9.5, -14), (7, 61, 11, 10, -8), (-8, 55, 11.5, 10, -2), (6, 47, 12, 10, 5), (-7, 40, 11, 9, 11), (5, 34, 11, 8.5, 17)],
           [(0, 66, 13, 11, -14), (-11, 55, 12, 10.5, -5), (12, 53, 12, 10.5, -3), (0, 46, 14, 11, 5), (-9, 36, 11, 8.5, 13), (9, 35, 11.5, 8.5, 14)]]
CHERRIES = [[(9, 62, 16, 11.5, -18), (-11, 59, 16, 12, -12), (23, 50, 12.5, 11, -5), (-24, 47, 12.5, 10.5, -3), (2, 49, 18, 12.5, 2), (-13, 37, 14, 10, 12), (13, 37, 15, 10, 13), (27, 38, 9, 8, 9), (0, 32, 11, 7, 19)],
            [(-8, 63, 17, 12, -18), (13, 60, 16, 12, -12), (-24, 50, 12, 10.5, -5), (25, 46, 12, 10.5, -3), (-2, 48, 17, 12, 3), (-15, 37, 13.5, 9.5, 12), (10, 36, 16, 10.5, 14), (-27, 39, 8.5, 7.5, 9)], [(2, 67, 16, 11, -16), (-14, 58, 15, 11.5, -9), (16, 56, 15, 11.5, -7), (0, 51, 17, 12, 2), (-24, 47, 10, 9, 4), (25, 45, 10, 9, 5)]]
SAPLINGS = [[(4, 33, 8, 7, -6), (-2, 27, 13, 11, 0), (7, 21, 8.5, 6.5, 7), (-6, 20, 8, 6, 8)], [(-3, 33, 9.5, 8, -6), (6, 28, 10.5, 9.5, -1), (-7, 23, 10, 8.5, 5), (3, 20, 9, 6.5, 9)], [(1, 37, 9, 8, -7), (-1, 28, 12, 10.5, 0), (6, 21, 8.5, 6.5, 7), (-5, 20, 7.5, 6, 8)], [(-5, 33, 9.5, 8, -6), (4, 28, 11.5, 10, -1), (-8, 22, 9, 7.5, 6), (4, 20, 9.5, 6.5, 9)]]
# What hangs out of them: (across, up, how long, and more of it); and the moss: (across, up, how wide, how long).
SPRIGS = [[(-17, 33, 7, {}), (-12, 29, 6, dict(t=2.2)), (17, 34, 8, dict(t=1.8)), (13, 30, 5, dict(t=1.6))], [(-16, 37, 7, {}), (-12, 32, 5, dict(t=2.2)), (17, 41, 8, dict(t=1.8)), (14, 33, 7, dict(t=1.6))], [(-19, 36, 8, {}), (-14, 31, 6, dict(t=2.2)), (20, 36, 8, dict(t=1.8)), (15, 31, 6, dict(t=1.6))]]
CHAINS = [(x, y, l, dict(blossom=True, w=w, t=t, step=2.5, taper=.3)) for x, y, l, w, t in ((-31, 42, 20, 3.6, 4.8), (-21, 36, 14, 3.4, 4.2), (-26, 37, 25, 4.0, 5.2), (-9, 34, 12, 3.4, 4.2), (-15, 37, 21, 4.0, 5.1), (8, 33, 11, 3.4, 3.9), (20, 35, 14, 3.4, 3.8), (14, 36, 20, 4.0, 4.8), (31, 38, 18, 3.4, 3.8), (25, 35, 23, 3.9, 4.6))]
BEARDS = [[(-31, 35, 4, 11), (-26, 31, 6, 17), (-20, 27, 4, 10), (-12, 23, 5, 11), (5, 23, 4, 8), (13, 24, 5, 13), (20, 27, 4, 10), (26, 33, 6, 17), (31, 36, 4, 10)], [(-27, 23, 6, 13), (-20, 22, 4, 8), (-13, 23, 4, 9), (8, 21, 5, 10), (15, 25, 4, 9), (21, 27, 6, 16), (27, 32, 5, 15), (32, 36, 3, 9)],
          [(-31, 33, 4, 11), (-26, 29, 6, 15), (-18, 23, 5, 11), (-11, 21, 4, 8), (10, 21, 4, 9), (17, 21, 5, 12), (25, 20, 6, 13), (30, 27, 4, 10)]]
FRUITS = [["..22..", ".2332.", "234321", "233321", "122210", ".1110."], [".232.", "24321", "23321", "12210", ".110."], [".2332.", "234331", "244321", "233321", "122210", ".1100."]]
SMALL = dict(long=3.4, wide=2.1, close=.50, hang=1.5, out=1.2, base=.45, gain=5.5, dark=2.2, shut=3.6, vary=1.6)           # a birch's leaves
PETAL = dict(long=2.7, wide=2.5, thick=1.1, close=.50, hang=1.1, out=1.0, gain=5.5, dark=2.2, shut=3.6, rest=.25, vary=1.7)   # a cherry's blossom


def tree(domes, seed, trunk, kind, tones, w=3.0, top=15, shift=0, twigs=(), beards=(), **q):
    """A tree: its crown, `shift` pixels over from its trunk, whose top is so high; its boughs so thick."""
    domes = [(d[0] + shift, *d[1:]) for d in domes]; c = Canvas([d[:4] for d in domes], seed).lay(crown(domes, seed, " ".join(tones.split()[:4]) if q.get("snow") else tones, **q))
    for n, (x, y, long, a) in enumerate(twigs): c.twig(x + shift, y, long, seed + n, **a)
    for n, (x, y, wide, long) in enumerate(beards): c.beard(x + shift, y, wide, long, seed + n * 3)
    return c.stand(ramp(*tones.split()), kind, trunk, w, top)


def fruited(s, tones, seed, many=9, apart=10.5):
    """Fruit on a crown, one or two to a twig: each hangs from a leaf that lies over its top, and throws its shade on those under it. None where the crown turns away at its top."""
    T = np.asarray(tones, F); deep = ndimage.distance_transform_edt(s.leafy); rows = np.nonzero(s.leafy.any(1))[0]; at = [(a, b) for a, b in np.argwhere(s.leafy & (deep > 4.2)) if a > rows[0] + .17 * (rows[-1] - rows[0])]; got = []; hung = []
    for k in np.argsort([h(int(a), int(b), seed + 20) for a, b in at]):
        if all((at[k][0] - u) ** 2 + (at[k][1] - v) ** 2 > apart * apart for u, v in got): got.append(at[k])
        if len(got) >= many: break
    for k, (a, b) in enumerate(got):
        hung.append((a, b, k)); u, v = a + (2 if h(k, seed, 32) < .5 else 3), b + (5 if h(k, seed, 33) < .5 else -5)
        if h(k, seed, 31) < .45 and deep[u, v] > 3: hung.append((u, v, k + 50))
    for a, b, k in sorted(hung):
        P = FRUITS[int(h(k, seed, 21) * 3)]; H, W = len(P), len(P[0]); a0, b0 = a - H // 2, b - W // 2; M = np.zeros_like(s.on); R = np.array([list(r) for r in P]); M[a0:a0 + H, b0:b0 + W] = R != "."; under = (np.roll(np.roll(M, 1, 0), 1, 1) | np.roll(M, 1, 0)) & ~M & s.leafy; s.rgb[under] = np.round(np.asarray(s.rgb[under], F) * (.70, .72, .80))
        for i, r in enumerate(P):
            for j, c in enumerate(r):
                if c != ".": s.rgb[a0 + i, b0 + j] = T[int(c)]
        near = np.asarray(s.rgb[max(0, a0 - 3):a0, b0 - 1:b0 + W + 1], F)[s.leafy[max(0, a0 - 3):a0, b0 - 1:b0 + W + 1]].reshape(-1, 3); g = near[np.argsort(near.sum(1))[int(len(near) * .7)]]; d = near[near.sum(1).argmin()]
        for i, j, q in ((-1, W // 2 - 1, g), (-1, W // 2, g), (0, W // 2 - 1, g), (0, W // 2, d), (1, W // 2 - 1, d) if k % 3 == 0 else (0, W // 2 + 1, g)): s.rgb[a0 + i, b0 + j] = q
    return s


def oak(k): return tree((TWO, SEVEN, TEN)[k], (19, 19, 7)[k], (2, 1, 3)[k], "oak", GREEN)
def birch(k, tones=SILVER): return tree(BIRCHES[k], (7, 11, 19)[k], (0, 2, 1)[k], "birch", tones, w=2.2, top=21, shift=(1, 1, -2)[k], twigs=SPRIGS[k], **SMALL)
def cherry(k): return flowered(tree(CHERRIES[k], (7, 11, 19)[k], TRUNKS[k], "cherry", ROSE, w=2.9, top=(15, 15, 18)[k], shift=(2, -2, -1)[k], twigs=CHAINS if k == 2 else (), **PETAL), 10, (7, 11, 19)[k])
def autumn(k): return tree((SEVEN, TEN, TWO)[k], (11, 23, 3)[k], (0, 2, 1)[k], "oak", (RUST, CRIMSON, HONEY)[k])
def young(k): return tree(SAPLINGS[k], (7, 11, 19, 23)[k], k, "young", GREEN, w=1.9, top=10, long=3.5, wide=2.3)
def fruit(k, of=None): return fruited(tree((TWO, SEVEN, TEN)[k], (3, 11, 23)[k], (2, 1, 3)[k], "oak", ORCHARD), (APPLE, PEAR, PLUM)[k if of is None else of], (k if of is None else of) + 3)
def bare_of_fruit(k): return tree((TWO, SEVEN, TEN)[k], (3, 11, 23)[k], (2, 1, 3)[k], "oak", ORCHARD)                   # (the crowns of those with fruit, leaf for leaf)
def moss(k): return tree((TEN, SEVEN, TWO)[k], (7, 23, 11)[k], (1, 3, 2)[k], "oak", JUNGLE, beards=BEARDS[k])
def snow(k): return tree((TWO, SEVEN, TEN)[k], (19, 19, 7)[k], (2, 1, 3)[k], "oak", WINTER, snow=.80, gain=3.4, base=.3, dark=1.2, shut=1.8, vary=1.2, soft=(1.2, .5))


TRUNKS = (0, 2, 1)                                                                                  # which of the cherry's trunks each of them stands on, and so what it is when bare
KINDS = dict(oak=(oak, 3), birch=(birch, 3), gold=(lambda k: birch(k, GOLD), 3), cherry=(cherry, 3), autumn=(autumn, 3), young=(young, 4), fruit=(fruit, 3), moss=(moss, 3), snow=(snow, 3))
if __name__ == "__main__":
    from PIL import Image
    from crowns import board
    L = []
    for w in (sys.argv[2] if len(sys.argv) > 2 else "oak,birch,cherry,autumn").split(","):
        make, many = KINDS[w]; board([(make(k), 13) for k in range(many)], sys.argv[1], zoom=int(sys.argv[3]) if len(sys.argv) > 3 else 6, apart=80, high=94); L.append(Image.open(sys.argv[1]).convert("RGB").copy())
    o = Image.new("RGB", (max(i.width for i in L), sum(i.height + 4 for i in L)), (20, 18, 24)); y = 0
    for i in L: o.paste(i, (0, y)); y += i.height + 4
    o.save(sys.argv[1]); print(o.size)
