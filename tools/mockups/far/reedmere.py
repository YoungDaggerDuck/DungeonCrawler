# What grows and stands in Reedmere, the marsh (milestone 30), built in space (space.py): willows whose boughs hang to the water, trees that died standing in it, with beards of moss, stumps and logs; and the low plants, drawn leaf by leaf as all plants of the game are (greenery.py).
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/far/reedmere.py        all of it on one board, /tmp/probe/lands/r1.png and r2.png; tools/mockups/export_far.py writes it out

import math
import os
import random
import sys

sys.dont_write_bytecode = True
sys.path[:0] = [os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))]
import numpy as np  # noqa: E402
from space import Hull, Limb, Round, Stuff, board, colours, drum, ragged, see, shade, sheet, stone  # noqa: E402,F401

STUFF = dict(
    willow=Stuff("#2f4a34 #40603a #567a42 #73964e #98b260 #c0cc80", base=.75, gain=4.6, dark=1.1, shut=1.5, vary=1.1),
    gold=Stuff("#5a5f30 #76793a #979648 #b7b05a #d4c877 #ebdf9c", base=.75, gain=4.6, dark=1.1, shut=1.5, vary=1.1),
    beard=Stuff("#3c5046 #50685a #688270 #87a088 #a9bd9f", base=.8, gain=3.4, dark=.8, shut=.9, vary=.8),
    bark=Stuff("#37302e #4a403b #60534a #7a6a5c #998672", base=.5, gain=3.8, dark=1.0, shut=1.2, vary=.5),
    grey=Stuff("#45464a #5b5c5e #757473 #93908a #b3ada2", base=.6, gain=3.8, dark=1.0, shut=1.0, vary=.4),
    wood=Stuff("#6a4e36 #8e6c48 #b38d60 #d3b285", base=1.0, gain=2.4),
    plank=Stuff("#4a3a34 #64503f #846a4c #a88a5e #c8ab78", base=.7, gain=3.8), hold=Stuff("#4d3b31 #5d483a #6e5744", base=1.1, gain=.6, dark=.6, shut=0), dark=Stuff("#352a27 #40332d", base=.6, gain=.4, shut=0), inner=Stuff("#5c4636 #76593f #8c6d4c", base=1.2, gain=.6, dark=.6, shut=0), lamp=Stuff("#f2a83c #ffd872 #fff4c2", base=.4, gain=2.2, shines=True),
    moss=Stuff("#33492c #47643a #62834a #84a25c #aabf76", base=.8, gain=3.6, dark=.9, shut=.9, vary=.6),
)


def willow(seed, high=34, wide=21, of='willow', strands=46, low=7):
    """
    An old willow: a thick trunk that parts low into a few great boughs, each with a crown of its own, one higher than the next, and from each the thin ones go up, over and down again in curtains. Seen from above they fall away from every crown to all sides, the nearer over the farther.
    """
    rng = random.Random(seed); S = [Limb((0, 0, -1), (1.0 + rng.uniform(-1, 1), 0, high * .34), 4.8, 3.7, of='bark'), Limb((-3.5, 2.4, -1), (-7, 4.6, -1.2), 2.2, .9, of='bark'), Limb((3.4, 2.4, -1), (7.2, 4.0, -1.2), 2.2, .9, of='bark'), Limb((0, 3, -1), (1, 6.5, -1.2), 2.0, .9, of='bark')]
    side = -1 if seed % 2 else 1; crowns = [(side * -.06 * wide, -.30 * wide, 1.00, .66), (side * .44 * wide, .02 * wide, .80, .56), (side * -.46 * wide, .10 * wide, .72, .55), (side * .06 * wide, .42 * wide, .58, .50)]
    for n, (x, y, up, broad) in enumerate(crowns):
        x += rng.uniform(-1.5, 1.5); top = high * up; r = wide * broad; S.append(Limb((1, 0, high * .30), (x * .7, y * .7, top - 4), 2.5, 1.5, of='bark')); S.append(Round((x, y, top - r * .30), r * .66, r * .56, r * .42, of=of, own=.30 + .1 * n)); many = int(strands * (.40 if n else .48))
        for k in range(many):
            a = 6.2832 * (k + rng.uniform(-.3, .3)) / many; far = r * (1.0 + rng.uniform(-.14, .08)); c, s_ = math.cos(a), math.sin(a); foot = low + rng.uniform(0, 8) + 9 * (up - .58) + (6 if s_ < -.3 else 0); own = rng.random(); hang = max(foot, top - high * (.60 + .16 * rng.random())); R = (2.1, 2.3, 1.9, 1.5, .7)
            P = [(x + c * far * .20, y + s_ * far * .17, top + .6), (x + c * far * .62, y + s_ * far * .54, top - 1.6), (x + c * far * .92, y + s_ * far * .80, top - (top - hang) * .30), (x + c * far * 1.02, y + s_ * far * .88, top - (top - hang) * .64), (x + c * far * 1.03, y + s_ * far * .89, hang)]
            for p, q, r0, r1 in zip(P, P[1:], R, R[1:]): S.append(Limb(p, q, r0, r1, of=of, own=own))
    return leafy(see(S, STUFF, (-wide - 8, wide + 9, -high - 22, 12)), (of,), {i for i, p in enumerate(S) if isinstance(p, Limb) and p.p[2] - p.q[2] > 1.1 * math.hypot(p.q[0] - p.p[0], p.q[1] - p.p[1])})


def leafy(P, of, hangs, every=3):
    """Leaves on what hangs: along each bough one under another, each a tone lighter at its root and a tone darker under its tip, and here and there one that stands out past the edge."""
    o = dict(P)
    for (r, c), (k, t, i) in P.items():
        if k not in of: continue
        if i not in hangs:                                                        # over a crown one looks down on them: a leaf here and there, in a cell of its own
            o[r, c] = (k, t - 1 if ((r // 2) * 7 + ((c + r // 2) // 3) * 13 + i * 3) % 5 == 0 else t, i); continue
        f = (r + i * 2 + (c % 2)) % every; o[r, c] = (k, t - 1 if f == 0 else t + (1 if f == 1 and (c + i) % 2 else 0), i)
    for (r, c), (k, t, i) in P.items():
        if k not in of or (r + i) % every: continue
        for d in (-1, 1):
            if (r, c + d) not in P and (r + 1, c + d) not in P and (r - 1, c + d) not in P and (r + 1, c) in P: o[r + (d > 0), c + d] = (k, t - (1 if d > 0 else 0), i)
    n = len(STUFF[of[0]].tones); return {q: (k, max(0, min(n - 1 if k in of else len(STUFF[k].tones) - 1, t)), i) for q, (k, t, i) in o.items()}


def drowned(seed, high=30, beards=True):
    """A tree that died standing: grey, its top broken off, a few crooked limbs, and moss hanging from them."""
    rng = random.Random(seed); lean = rng.uniform(-3, 3); S = [Limb((0, 0, -1), (lean * .5, 0, high * .5), 3.7, 2.9, of='grey'), Limb((lean * .5, 0, high * .5), (lean, 0, high), 2.9, 1.5, of='grey'), Limb((-2.8, 2, -1), (-6.4, 4.0, -1.2), 1.9, .7, of='grey'), Limb((2.8, 2, -1), (6.6, 3.6, -1.2), 1.9, .7, of='grey')]
    for dx, dy, up in ((-.9, .3, 5.5), (.6, -.2, 3.6), (1.2, .5, 2.2)): S.append(Limb((lean + dx * .6, dy, high - 1), (lean + dx * 1.3, dy, high + up), 1.0, .45, of='grey'))
    arms = [(-1, .48, 11, 8), (1, .62, 12, 6), (-1, .80, 8, 7), (1, .90, 6, 8)]
    for n, (side, at, out, up) in enumerate(arms[:3 + seed % 2]):
        side *= -1 if seed % 2 else 1; z = high * at; x0 = lean * at; mid = (x0 + side * out * .55, rng.uniform(0, 3), z + up * .25); tip = (x0 + side * out, rng.uniform(0, 4), z + up); S += [Limb((x0, 0, z), mid, 1.7, 1.25, of='grey'), Limb(mid, tip, 1.25, .6, of='grey'), Limb(mid, (mid[0] + side * 4.5, mid[1] + 1, mid[2] - .5), .9, .5, of='grey')]
        if beards:
            for t in (.35, .6, .85, 1.1):
                p = np.array(mid) * (1 - max(0, t - .5) * 2) + np.array(tip) * max(0, t - .5) * 2 if t > .5 else np.array((x0, 0, z)) * (1 - 2 * t) + np.array(mid) * 2 * t; long = rng.uniform(5, 11); S.append(Limb(tuple(p + (0, .6, -.4)), (p[0] + rng.uniform(-.5, .5), p[1] + 1, max(1, p[2] - long)), 1.35, .5, of='beard', own=rng.random()))
    return see(S, STUFF, (-20, 21, -high - 14, 10))


def log(k):
    """A trunk half sunk in the mud, moss along its back."""
    S = [Limb((-14, 0, 2.2), (12, 1.2, 2.6), 4.0, 3.5, of='bark', over='moss', share=.42), Hull((14.8, 1.4, 2.6), [((1, .1, 0), .6), ((-1, -.1, 0), 3)] + [((0, math.cos(6.283 * q / 12), math.sin(6.283 * q / 12)), 3.3) for q in range(12)], of='wood'), Limb((-3, 1, 5), (-6, 4, 10), 1.5, .8, of='bark', over='moss', share=.3)]
    return see(S, STUFF, (-22, 24, -18, 10))


def punt(k):
    """A flat boat for shallow water, with a bench, a pole laid along it and a lamp at its bow: one looks down into it, past its near side, at its far one."""
    L_, B_, H_ = 15.5, 6.4, 5.0
    half = lambda x: B_ * np.sqrt(np.maximum(0, 1 - (np.abs(x) / L_) ** 3.2))                 # how broad it is, so far along it
    sides = [((0, 0, 1), H_), ((0, 0, -1), 0)]
    for a in np.linspace(0, 2 * math.pi, 36, endpoint=False):
        x = L_ * math.copysign(abs(math.cos(a)) ** (2 / 3.2), math.cos(a)); y = float(half(x)) * (1 if math.sin(a) >= 0 else -1) if abs(x) < L_ * .999 else 0.
        nx, ny = math.copysign(3.2 * (abs(x) / L_) ** 2.2 / L_, x), 2 * y / B_ ** 2; l = math.hypot(nx, ny); nx, ny = nx / l, ny / l; sides.append(((nx, ny, -.30), (nx * x + ny * y) / math.sqrt(1 + .09)))
    top = lambda q, m: m[:, 2] > .9
    into = lambda q, m, by: top(q, m) & (np.abs(q[:, 1]) < half(q[:, 0] * 1.09) + .8 - by) & (np.abs(q[:, 0]) < L_ * .91)
    far = lambda q, m: into(q, m, 1.0) & (q[:, 1] < -half(q[:, 0] * 1.09) + 4.4)                                  # (the inside of its far side)
    S = [Hull((0, 0, 0), sides, of='plank', marks=[('hold', lambda q, m: into(q, m, 1.0)), ('dark', lambda q, m: into(q, m, 1.0) & (q[:, 1] > half(q[:, 0] * 1.09) - 2.2)), ('inner', far), ('wood', lambda q, m: into(q, m, 1.0) & (np.abs(q[:, 0] + 5) < 1.7)), ('wood', lambda q, m: into(q, m, 1.0) & (np.abs(q[:, 0] - 5.5) < 1.7))]),
         Limb((-13.5, 4.6, 5.6), (8, 1.0, 5.6), .7, .6, of='bark'), Limb((13.2, 0, 4), (13.2, 0, 11), .8, .7, of='bark'), Round((13.2, 1.0, 12.4), 2.2, 2.1, 2.6, of='lamp'), Round((13.2, .9, 15.4), 2.0, 1.8, .9, of='bark')]
    return see(S, STUFF, (-20, 21, -22, 9))


def stump(k):
    S = [drum((0, 0, 0), 5.4, 7.5, of='bark', top='wood', lean=.10, over='moss', share=0)] + [Limb((math.cos(a) * 3, math.sin(a) * 3, 1.4), (math.cos(a) * 8.5, math.sin(a) * 7, -.4), 2.0, .8, of='bark', over='moss', share=.34) for a in (.35, 1.45, 2.75, 4.0, 5.6)] + [Round((-3.6, 1.8, 7.2), 2.9, 2.4, 1.3, of='moss'), Round((3.9, 2.9, 3.6), 2.0, 1.5, 2.6, of='moss')]
    return see(S, STUFF, (-13, 14, -18, 10))


# ------------------------------------------------------------------------------------------------------------ the low plants
def tones(s_): return [tuple(int(c[i:i + 2], 16) for i in (1, 3, 5)) for c in s_.split()]


PALS = {"marsh": tones("#39462c #48582f #5c6e38 #768845 #96a457 #bcc278 #e0dfa4"), "straw": tones("#5a5234 #736a3e #91864a #b0a45c #cdc178 #e6dca0 #f8f2cc"), "rush": tones("#2c4434 #375640 #476c48 #5f8650 #82a25c #aebf78 #d6dca4")}


def greens():
    import greenery as G; G.G.update(PALS); return G


def spikes(k, bloom="loose"):
    """Flowers in spikes, as loosestrife has them: two or three stalks, each a column of small blooms, darker below, a bud at the top."""
    from greenery import Plant; G = greens(); p = Plant(); rng = random.Random(500 + k); at = [[(-4, 15), (3, 19), (0.6, 11)], [(-3, 18), (4, 14)], [(-5, 12), (0, 20), (5, 15)], [(1, 17), (-4, 12), (5, 10)]][k % 4]
    for x, high in sorted(at, key=lambda q: -q[1]):
        p.leaf([(x * .3, 0), (x * .7, high * .5), (x, high - 5)], 1, .2, .3, dark=.2)
        for s_, y in ((-1, .30), (1, .38), (-1, .50)): p.leaf([(x * .5, high * y * .8), (x * .6 + s_ * 2.4, high * y + 2), (x * .6 + s_ * 4.6, high * y + 1.2)], 1, .3, .9, dark=.1)
        for n in range(int(high * .52)):
            y = high - n; w = 0 if n == 0 else 1
            for c in range(-w, w + 1):
                if w and abs(c) == 1 and (n + c + k) % 3 == 0: continue
                a, b = p.oy - int(y), p.ox + int(round(x)) + c; p.on[a, b] = True; p.pal[a, b] = 1; p.t[a, b] = max(0, min(5, 4.3 - 2.6 * n / (high * .52) + (1 if c < 0 else -1 if c > 0 else .5)))
    p.settle(); return p.sheet(PALS["rush"], tones(dict(loose="#6a2a66 #8e3a86 #b453a4 #d278bd #eaa6d4 #f9d3ea #ffffff", flag="#3c3c86 #5252ac #7070cc #9797e2 #bcc0f2 #dfe4fb #ffffff")[bloom]))


def cups(k):
    """Marsh marigolds: round leaves low on the ground, yellow cups over them."""
    from greenery import Plant; G = greens(); p = Plant(); rng = random.Random(600 + k)
    for x, y, r in ((-5, 2.6, 3.1), (5, 2.4, 3.2), (-1.6, 4.4, 3.2), (2.6, 5.0, 2.9), (0, 1.9, 2.8)): p.disc(x + rng.uniform(-.6, .6), y, r, 0, -.2)
    at = [[(-3.6, 7.4), (1, 9.4), (4.6, 6.6)], [(-1, 8.6), (4, 7.4)], [(-4.2, 6.8), (-.4, 9.6), (4.4, 8.0)]][k % 3]
    for x, y in at: p.leaf([(x * .4, 1), (x * .8, y * .5), (x, y)], 1, .2, .2, dark=.2)
    for n, (x, y) in enumerate(at): p.stamp([(".yY.", "yYoY", "dyyd", ".dd."), (".Yy.", "YoYy", ".yd.")][(n + k) % 2], x, y, {"d": 1, "y": 3, "Y": 5, "o": 2}, 1)
    p.settle(); return p.sheet(PALS["rush"], tones("#8a5a14 #b47a1a #d89c22 #f4c236 #ffdc5c #fff09c #fffad8"))


def tufts(k):
    """Cotton grass: thin stalks that bow, each with a tuft of white at its end."""
    from greenery import Plant; G = greens(); p = Plant(); rng = random.Random(700 + k); at = [[(-5.4, 13), (-1, 17), (4.6, 14.5)], [(-3.4, 16), (3, 18), (6, 11)], [(-6, 11), (-2, 15), (2.4, 18), (6.4, 13)]][k % 3]
    for s_, h_ in ((-4, 7), (4, 6.4), (-2, 9), (2.4, 8.6)): p.leaf([(s_ * .3, 0), (s_ * .5, h_ * .6), (s_, h_)], 1, -.1, 1.0, dark=.2)
    for x, y in at: p.leaf([(x * .2, 0), (x * .35, y * .7), (x * .8, y + .6), (x, y - .4)], 1, .3, .4, dark=.2)
    for n, (x, y) in enumerate(at): p.stamp([(".WW.", "WWWw", "wWww", ".ws."), (".Ww", "WWw", "wws")][n % 2], x + .6, y - .6, {"W": 6, "w": 5, "s": 3}, 1)
    p.settle(); return p.sheet(PALS["straw"], tones("#8e8c82 #aeaca2 #c9c8be #dfded6 #efeee8 #f8f8f4 #ffffff"))


def cattails(k): G = greens(); return G.reeds(k, 1.0 + .06 * (k % 3), "marsh" if k % 3 else "rush", 3 - (k % 4 == 1))
def grass(k): G = greens(); return G.tuft(k, "marsh" if k % 3 else "straw", .86)
def tussock(k): G = greens(); return G.low(k, "marsh" if k % 2 else "straw", 9)
def dock(k): G = greens(); return G.broad(k, "rush")


def lily(k):
    """White water lilies: round leaves that lie flat, each with its slit, and a flower or two between them."""
    from kit import Sheet; s = Sheet(16, 16, 8, 16); T = tones("#41603a #587c40 #76994a #9ab85e #bdd27e"); rng = random.Random(820 + k)
    leaves = [[(4.0, 5.0, 3.8, 2.7, 2), (11.6, 8.6, 3.9, 2.8, 5)], [(10.6, 4.2, 3.8, 2.7, 4), (4.6, 10.4, 4.1, 3.0, 1), (12.4, 12.2, 2.6, 1.9, 3)], [(7.0, 8.2, 4.4, 3.2, 1)], [(3.6, 11.8, 3.4, 2.5, 6), (9.8, 6.4, 4.2, 3.0, 3)], [(12.0, 11.0, 3.6, 2.6, 2), (5.6, 4.2, 3.2, 2.3, 7), (4.4, 12.6, 2.5, 1.8, 0)], [(8.6, 11.4, 4.3, 3.0, 4), (12.4, 4.6, 2.8, 2.0, 1)]][k % 6]
    for x0, y0, w, h, turn in leaves:
        for y in range(16):
            for x in range(16):
                u, v = (x + .5 - x0) / w, (y + .5 - y0) / h; d = u * u + v * v; a = (math.atan2(v, u) / 6.2832 * 8 - turn) % 8
                if d > 1 or (a < .9 and d > .06): continue
                s.put(x - 8, y - 16, T[4 if d > .62 and u + v < -.55 else 1 if d > .62 and u + v > .6 else 3 if u + v < -.1 else 2])
    F = {"w": "#d9e2de", "W": "#ffffff", "y": "#f4c548", "s": "#a9bcb6"}
    for x, y in ([(8, 1)], [(4, 3)], [], [(1, 3)], [(7, 6)], [])[k % 6]:
        for j, r in enumerate(("..w.w..", ".wWWWw.", "wWWyWWw", "swWyWws", ".swwws.")):
            for i, c in enumerate(r):
                if c != "." and 0 <= x + i < 16 and 0 <= y + j < 16: s.put(x + i - 8, y + j - 16, tones(F[c])[0])
    return s


def weed(k):
    """Duckweed: small round leaves that lie on the water side by side, in a drift as broad as its tile, parted here and there."""
    from kit import Sheet; rng = random.Random(800 + k); s = Sheet(16, 16, 8, 16); T = tones("#5e7c34 #7a9a3e #96b64a #b4cf62 #d2e488"); cx, cy, rx, ry = 7.5 + rng.uniform(-1, 1), 8 + rng.uniform(-1, 1), 6.5 + rng.uniform(-.5, 1), 4.8 + rng.uniform(-.5, 1)
    for n in range(46):
        a, d = rng.uniform(0, 6.28), math.sqrt(rng.random()); x, y = int(cx + math.cos(a) * rx * d), int(cy + math.sin(a) * ry * d)
        if d > .82 and rng.random() < .5: continue
        big = rng.random() < .55; lift = rng.random()
        for dx, dy in (((0, 0), (1, 0), (0, 1), (1, 1)) if big else ((0, 0),)):
            if 0 <= x + dx < 16 and 0 <= y + dy < 16: s.put(x + dx - 8, y + dy - 16, T[min(4, max(0, (3 if dx + dy == 0 else 1 if dx + dy == 2 else 2) + (lift > .7)))])
    return s


WRITTEN = [
    ("Willows", lambda: [sheet(willow(3), STUFF), sheet(willow(8, 30, 18, strands=40), STUFF), sheet(willow(5, 32, 19, strands=42), STUFF), sheet(willow(12, 31, 19, of="gold", strands=42), STUFF)], "Willows: three green ones and one gone golden."),
    ("Drowned", lambda: [sheet(drowned(k), STUFF) for k in (1, 2, 3, 6)], "Trees that died standing in the water, moss hanging from them."),
    ("MarshLogs", lambda: [sheet(log(0), STUFF)], "A trunk half sunk, over two tiles."),
    ("MarshStumps", lambda: [sheet(stump(0), STUFF)], "A stump with moss on it."),
    ("Punts", lambda: [sheet(punt(0), STUFF)], "A flat boat with a lamp at its bow, over two tiles."),
    ("Cattails", lambda: [cattails(k) for k in range(5)], "Cattails."),
    ("MarshTufts", lambda: [grass(k) for k in range(4)] + [tussock(k) for k in range(4)], "Long grass and low tussocks, green and straw."),
    ("Docks", lambda: [dock(k) for k in range(2)], "A plant with broad leaves."),
    ("Loosestrife", lambda: [spikes(k) for k in range(4)], "Spikes of purple flowers."),
    ("Flags", lambda: [spikes(k, "flag") for k in range(4)], "And of blue."),
    ("Marigolds", lambda: [cups(k) for k in range(3)], "Yellow cups over round leaves."),
    ("CottonGrass", lambda: [tufts(k) for k in range(3)], "White tufts on thin stalks."),
    ("MereLilies", lambda: [lily(k) for k in range(6)], "White water lilies, which lie flat."),
    ("Duckweed", lambda: [weed(k) for k in range(4)], "Duckweed, which lies on the water."),
]


if __name__ == "__main__":
    one = [colours(willow(3), STUFF), colours(willow(8, 30, 18, strands=40), STUFF), colours(willow(5, 32, 19, of='gold', strands=42), STUFF)]
    two = [colours(drowned(k), STUFF) for k in (1, 2, 3)] + [colours(log(0), STUFF), colours(stump(0), STUFF), colours(punt(0), STUFF)]
    flat = lambda q: {(y - q.oy, x - q.ox): tuple(q.rgb[y, x]) for y in range(q.on.shape[0]) for x in range(q.on.shape[1]) if q.on[y, x]}
    low = [flat(f(k)) for f, n in ((cattails, 4), (grass, 3), (tussock, 2), (dock, 2), (spikes, 3), (lambda k: spikes(k, "flag"), 2), (cups, 2), (tufts, 3)) for k in range(n)]; print(board(low[:11], "/tmp/probe/lands/r3.png", 6, ground=(150, 158, 90)), board(low[11:], "/tmp/probe/lands/r4.png", 6, ground=(150, 158, 90)))
    print(board(one, "/tmp/probe/lands/r1.png", 6, ground=(128, 138, 86)), board(two, "/tmp/probe/lands/r2.png", 6, ground=(128, 138, 86)))
