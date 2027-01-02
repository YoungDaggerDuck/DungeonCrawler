# What grows and stands in Whitefell, the snow land (milestone 30): firs bowed under snow, tall, middling and young; what else is there follows them. space.py is the kit.

import math
import os
import random
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import winter  # noqa: E402
from space import Hull, Limb, Round, Stuff, board, colours, crystal, drum, ragged, see, shade, sheet, stone  # noqa: E402,F401

STUFF = dict(
    snow=Stuff("#6f8cc6 #93addb #b9cdec #dbe7f6 #f2f7fd #ffffff", base=2.1, gain=3.3, dark=2.0, shut=1.1, vary=.2, edge=3),
    cap=Stuff("#6f8cc6 #93addb #b4c9ea #d3e1f4 #f2f7fd #ffffff", base=2.1, gain=3.3, dark=2.0, shut=1.1, vary=.2, edge=2),
    fir=Stuff("#14252f #1a3640 #234a4e #32645d #4a8370 #6fa585", base=1.15, gain=4.1, dark=1.3, shut=1.6),
    rock=Stuff("#232a44 #323c5c #465275 #5f6c90 #7f8cae #a7b2cc", base=.7, gain=4.0, dark=1.0, shut=1.2, vary=.3),
    ice=Stuff("#2a62a0 #3f84c2 #5fa8dc #8fcbee #c2e8f9 #ffffff", base=1.0, gain=4.2, dark=.5, shut=.6, vary=.9),
    block=Stuff("#6d8ac2 #8ba7d6 #adc2e5 #c9d8f0 #dfe9f8 #f1f6fd #ffffff", base=.75, gain=5.3, dark=1.5, shut=1.7, vary=.3), seam=Stuff("#5c7ab6 #7592c9 #8fa9d8 #a6bce3 #bccdec #cbd9f1", base=.5, gain=4.8, dark=1.3, shut=1.4),
    glow=Stuff("#4a3f68 #7f5260 #c07a52 #f2b868", base=0, gain=1, shines=True), **{"in": Stuff("#eaf1fb #d6e2f5 #b3c8ea #8ca9da #6484be #455f98 #2f4377 #222f58", base=0, gain=1)},
    crate=Stuff("#5a3c2c #7c5638 #a07448 #c4985e", base=.6, gain=3.0), sack=Stuff("#5c5148 #7c6e5e #9e8e76 #c2b292 #e0d2b2", base=.8, gain=3.6, vary=.2), red=Stuff("#6a1e2a #9a2c34 #c84840 #e8745a", base=.7, gain=2.9), cream=Stuff("#a8977c #d6c6a4 #f4e8cc", base=.6, gain=2.0),
    carrot=Stuff("#b0501e #e8842c #ffb45a", base=.6, gain=2), pot=Stuff("#33364a #474c66 #636a88 #8a92b0", base=.5, gain=3.2), coal=Stuff("#2c2c3c #34344a"),
    wood=Stuff("#6a4630 #93643e #bd8a54 #dcb27a", base=1.0, gain=2.4),
    bark=Stuff("#22161a #3a2622 #57382a #795034 #9a6c42", base=.6, gain=3.2, dark=1.0, shut=.8),
)


PALS = {"rime": [tuple(int(c[i:i + 2], 16) for i in (1, 3, 5)) for c in "#4c566e #66708a #858f9c #a7ae9f #c9ccae #e6e8cd #ffffff".split()]}


def fir(seed, high=46, wide=17., tiers=7, low=10, snow=1.0):
    rng = random.Random(seed); S = []
    for i in range(tiers):
        f = i / (tiers - 1); z = low + (high - low) * f ** .92; R = wide * (1 - f) ** .82 + 2.2; n = max(1, round(2 * math.pi * R * .74 / 5.6)) if i < tiers - 1 else 1; off = rng.random() * 6.283
        for k in range(n):
            a = off + 6.283 * k / n + rng.uniform(-.18, .18); r = R * rng.uniform(.92, 1.07) * (1 - .16 * max(0, math.sin(a)) ** 2); half = .56 * r; out = r - half; pitch = .36 + .20 * (1 - f) + rng.uniform(-.07, .07)
            S.append(Round((out * math.cos(a) * .96, out * math.sin(a), z - .42 * out * math.tan(pitch) + rng.uniform(-.5, .5)), half * 1.12, 3.3 * (.72 + .42 * (1 - f)) * rng.uniform(.9, 1.15), 2.0, a, pitch, of='fir', over='snow', share=snow * rng.uniform(.30, .62) * .9, own=rng.random()))
    S += [Limb((0, 0, high - 1), (0, 0, high + 4.5), 1.9, .45, of='fir'), Round((-.5, .3, high + 1.0), 2.0, 1.8, 1.5, of='fir', over='snow', share=.8), Limb((0, 0, -1), (0, 0, low + 3), 2.4, 2.0, of='bark')]
    b = int(wide + 6); return ragged(see(S, STUFF, (-b, b + 1, -int(high + 14), 12)), 'fir', seed)


def boulder(k):
    """Rock that has snow on its back."""
    P = [[stone((0, 0, 2.5), 8.5, 6.5, 8, 5, of='rock', over='cap', share=.40)], [stone((-3, 0, 4), 7, 5.5, 8, 11, of='rock', over='cap', share=.42), stone((5, 2, 2), 5, 4, 5, 12, of='rock', over='cap', share=.38)], [stone((0, 0, 3), 7.5, 5.5, 6.5, 21, of='rock', over='cap', share=.45)], [stone((-4, 1, 2), 4.5, 3.8, 5, 31, of='rock', over='cap', share=.42), stone((3, 0, 3), 6, 5, 7.5, 32, of='rock', over='cap', share=.40), stone((6, 4, 1), 3, 2.6, 3, 33, of='rock', over='cap', share=.35)]][k]
    return see([p for p in P], STUFF, (-16, 17, -24, 12))


def ice(k):
    """Ice that stands up out of the snow in spikes."""
    sets = [[(0, 0, 15, 3.0, 0, 0), (-4, 1, 10, 2.4, 2.8, .42), (4, 1, 11, 2.4, .3, .38), (1, 3, 7, 2.0, 1.4, .5)], [(-2, 0, 13, 2.8, 3.2, .18), (3, 0, 9, 2.4, .1, .30), (0, 3, 6, 1.9, 1.2, .55), (-5, 2, 6, 1.8, 2.7, .6)], [(1, 0, 11, 2.6, .2, .14), (-3, 1, 8, 2.2, 3.0, .40), (4, 2, 5, 1.8, .6, .55)]][k]
    S = [crystal((x, y, -1), l, w, a, e, of='ice', own=.2 + .6 * (i % 2), turn=.2 + .5 * i) for i, (x, y, l, w, a, e) in enumerate(sets)]; S.append(Round((0, 2, -1.2), 8, 4, 2.4, of='snow')); return see(S, STUFF, (-14, 15, -26, 10))


def hole(k):
    """A hole cut in the ice of a pond, a tile wide: one looks down the far side of it, as thick as the ice is, to dark water; chips of ice lie round it."""
    from kit import Sheet; import numpy as np; s = Sheet(16, 16, 8, 16); hx = lambda q: tuple(int(q[i:i + 2], 16) for i in (1, 3, 5)); rng = random.Random(40 + k)
    for y in range(16):
        for x in range(16):
            u, v = (x - 7.5) / 6.6, (y - 8.4) / 5.0; d = u * u + v * v + .10 * math.sin(3 * math.atan2(v, u) + k * 2)
            if d > 1.30: continue
            if d > 1: q = "#f4fbff" if u + v < 0 else "#d3edf8"
            else:
                deep = (y - 8.4) / 5.0 + math.sqrt(max(0, 1 - u * u)); q = "#a9dcf1" if deep < .22 else "#6fb2dc" if deep < .44 else "#3f7fb4" if deep < .60 else "#1f4f80" if deep < 1.25 else "#183f6c" if deep < 1.7 else "#22578a"
            s.put(x - 8, y - 16, hx(q))
    for x, y in ((5, 9), (6, 9), (9, 11)): s.put(x - 8, y - 16, hx("#8cc8e8"))
    for n in range(4): a = rng.uniform(0, 6.28); x, y = int(7.5 + 7.2 * math.cos(a)), int(8.4 + 6.2 * math.sin(a)); s.put(min(15, max(0, x)) - 8, min(15, max(0, y)) - 16, hx("#ffffff"))
    return s


def log(k):
    """A trunk that fell long ago, over two tiles, snow along its back."""
    S = [Limb((-14, 0, 3.2), (11, 1.5, 3.0), 4.2, 3.7, of='bark', over='cap', share=.50), Hull((14.2, 1.7, 3.0), [((1, .1, 0), .6), ((-1, -.1, 0), 3)] + [((0, math.cos(6.283 * q / 12), math.sin(6.283 * q / 12)), 3.5) for q in range(12)], of='wood'),
         Limb((1, 2, 5), (4, 6, 9.5), 1.5, 1.0, of='bark', over='cap', share=.45), Round((-6, 4.5, -.9), 9, 2.6, 2.2, of='snow'), Round((8, 5, -1.1), 6, 2.2, 1.9, of='snow')]
    return see(S, STUFF, (-22, 24, -20, 10))


def stump(k):
    S = [drum((0, 0, 0), 5.0, 6.5, of='bark', top='wood', lean=.10), Round((-.4, -.3, 6.2), 4.6, 4.4, 2.4, of='cap')] + [Limb((math.cos(a) * 3, math.sin(a) * 3, 1.2), (math.cos(a) * 7.5, math.sin(a) * 6.5, -.3), 1.8, .8, of='bark') for a in (.5, 1.5, 2.7)] + [Round((0, 5.5, -1.1), 7, 2.2, 1.8, of='snow')]
    return see(S, STUFF, (-13, 14, -18, 10))


def box(c, a, b, h, of='x', over=None, share=0., own=.5, marks=None, turn=0.):
    """A box: so long, broad and high to each side of its middle; its foot at c's height."""
    u, v = (math.cos(turn), math.sin(turn), 0), (-math.sin(turn), math.cos(turn), 0); neg = lambda q: tuple(-w for w in q)
    return Hull((c[0], c[1], c[2] + h), [(u, a), (neg(u), a), (v, b), (neg(v), b), ((0, 0, 1), h), ((0, 0, -1), h)], of, over, share, own, marks)


def joint(P, pts, darker=2, only=lambda q: True):
    """A joint between two blocks: the pixels under a line in space, without a gap, each so many tones darker than what it runs over, so that it has the light of its place."""
    done = set()
    for a, b in zip(pts, pts[1:]):
        n = int(6 * max(abs(a[i] - b[i]) for i in range(3))) + 2
        for i in range(n + 1):
            x, y, z = (a[j] + (b[j] - a[j]) * i / n for j in range(3)); q = int(math.floor(.64 * y - z + .5)), int(math.floor(x + .5))
            if q in done or q not in P or not only(q) or P[q][0] not in ('block', 'seam'): continue
            done.add(q); P[q] = ('block', max(0, P[q][1] - darker), P[q][2])


# The fire in a house of snow, which flickers (the owner: "Can you make the fire flicker a little bit in the igloo?"): where its middle is, how broad and deep its light lies on the snow there, and how much of that is its brightest, picture by picture, in no even order.
FLICKERS = ((.5, 11.8, 6.5, 3.6, .34), (1.2, 11.9, 7.3, 4.4, .46), (.3, 11.6, 6.0, 3.2, .22), (-.6, 11.9, 7.0, 4.1, .40), (.6, 11.7, 6.4, 3.4, .26), (.1, 12.0, 7.6, 4.8, .50), (1.0, 11.6, 6.2, 3.7, .30), (-.2, 11.7, 6.7, 3.9, .38))


def igloo(k=0):
    """
    A house of snow: blocks laid in rings, each ring smaller and its joints over the middles of those under it; and its way in, a vault of blocks that comes out toward us, upright for a way and round above, with a ring of them set on edge about the door (the owner, 1 January 2027, of a door that was a round of
    light: "seems like an image plastered on? I want it to actual show the snow below etc. Like an actual entance 3d top down good quality!"). Through it one sees what is there from above: the snow goes in, as light as outside where the sun reaches, then bluer the farther in it lies; and where the way ends, a fire.
    """
    import numpy as np; A, B, H, ring = 21.0, 18.5, 20.0, 5.0; front, back, R, out, r, up0, deep, many = 34.0, 12.0, 11.6, 13.0, 8.0, 4.0, 5.5, 5
    def joints(q, n):
        z = q[:, 2] * H; at = np.clip(np.floor(z / ring), 0, 3).astype(int); many = np.array([17, 15, 11, 6])[at]; r = np.maximum(.05, np.hypot(q[:, 0], q[:, 1])) * A; w = np.arctan2(q[:, 1], q[:, 0]) / 6.2832 * many + .5 * (at % 2) + .17 * at; f = w - np.floor(w)
        return ((z - at * ring < 1.0) & (at > 0)) | (f < 1.35 / (r * 6.2832 / many))
    def vault(R, y0, y1, cut=1.0, n=25):
        h = (y1 - y0) / 2; W = [(math.cos(math.pi * i / (n - 1)), math.sin(math.pi * i / (n - 1))) for i in range(n)]
        return Hull((0, (y0 + y1) / 2, up0), [((a, 0, b), R) for a, b in W] + [((0, 1, 0), h), ((0, -1, 0), h), ((0, 0, -1), up0)] + [((a, .9, b), (R + .9 * h - cut) / math.hypot(a, .9, b)) for a, b in W], of='block')
    S = [Round((0, 0, 0), A, B, H, of='block', marks=[('seam', joints)]), vault(R, back, front - deep + .5), vault(out, front - deep, front)]
    if k == "shade": return shade(S, (-26, 42, -16, 40))
    P = dict(see(S + [Round((-18.5, 9, -1), 9, 5, 3, of='snow'), Round((18.5, 8, -1), 9, 5, 3, of='snow')], STUFF, (-31, 32, -28, 31), sub=4)); foot = max(q[0] for q in P if P[q][2] == 2); mid = (back + front - deep) / 2 + 3; step = 180 / many
    up = lambda q: foot + .5 - q[0]; far = lambda q: abs(q[1]) if up(q) < up0 else math.hypot(q[1], up(q) - up0); roof = lambda q: P[q][2] == 1; face = lambda q: P[q][2] == 2; on = lambda R, a, y: (R * math.cos(math.radians(a)), y, up0 + R * math.sin(math.radians(a)))
    # Where the way in meets the house it is shut in, and has a line of shade.
    for q in [q for q in P if P[q][2] == 0 and any(P.get((q[0] + dy, q[1] + dx), (0, 0, 9))[2] == 1 for dy, dx in ((1, 0), (0, -1), (0, 1), (1, 1), (1, -1)))]: P[q] = ('block', max(0, P[q][1] - (2 if q[1] < 5 else 1)), 0)
    joint(P, [on(R, 8 + 4 * i, mid) for i in range(42)], only=roof); joint(P, [on(R + .2, 4 * i, front - deep - .3) for i in range(46)], only=roof)
    for a, y0, y1 in ((62, mid + .5, front - deep), (112, mid + .5, front - deep), (88, back, mid - .5), (138, back, mid - .5)): joint(P, [on(R, a, y0), on(R, a, y1)], only=roof)
    # The ring about the door, block by block: lit along its upper edge, darker where it turns in.
    for q in [q for q in P if face(q) and far(q) <= out - .15]:
        side = min(many - 1, int((180 - math.degrees(math.atan2(max(.001, up(q) - up0), q[1]))) / step)); P[q] = ('block', (4, 3, 3, 3, 2)[side] + 2 * (far(q) > out - 1.25 and up(q) >= up0) - (far(q) < r + 1), 2)
    for i in range(1, many): a = step * i; joint(P, [on(r - .2, a, front), on(out - .9, a, front)], only=face); joint(P, [on(out, a, front - deep + .3), on(out, a, front - .8)], only=lambda q: face(q) and far(q) > out - .3)
    for s in (-1, 1): joint(P, [(s * (r - .2), front, up0 - .2), (s * (out - .3), front, up0 - .2)], only=face)
    # Through the door. What of the ground the sun reaches is worked out: from there to the sun the way is clear if it goes out under the arch.
    inside = lambda x, z: z >= 0 and (abs(x) < r if z < up0 else math.hypot(x, z - up0) < r)
    for q in [q for q in P if q[0] <= foot and inside(q[1], up(q) - .3)]:
        y = (up(q) - .5) / .64; sun = inside(q[1] - 1.24 * y, 1.76 * y); t = (0 if y < 1.5 else 1) if sun else 2 + sum(y >= d for d in (2.6, 5, 8, 11.5, 15)); fx, fz, wide, high, hot = FLICKERS[k]; fire = math.hypot((q[1] - fx) / wide, (up(q) - fz) / high)
        P[q] = ('glow', 3 - sum(fire >= d for d in (hot, hot + .28, .84)), 7) if fire < 1 and t > 3 else ('in', min(7, t + (not sun and r - far(q) < 1.2)), 7)
    for at, high in ((-17, 5.5), (17.4, 4.6)):                                                              # what has blown against it
        for c in range(int(at - 5.5), int(at + 5.5) + 1):
            h = min(high - .7, high * max(0, 1 - ((c - at) / 5.5) ** 2) ** .6)
            for row in range(int(round(foot + 1 - h)), foot + 2): t = (foot + 1 - row) / max(1, h); P[row, c] = ('block', 6 if t > .55 and c < at + 1.75 else 5 if t > .28 else 4 if row < foot + 1 else 3, 9)
    for i, (c, row) in enumerate(((-3, 2), (2, 3), (-4, 5), (1, 7))):                                        # and whoever lives there goes in and out
        for dx in (0, 1): P.setdefault((foot + row, c + dx), ('block', 3, 9)); P.setdefault((foot + row + 1, c + dx), ('block', 5 if i == 3 else 4, 9))
    return P


def hearths():
    """What is seen through its door, in each picture of its fire."""
    return [sheet({q: v for q, v in igloo(k).items() if v[2] == 7}, STUFF) for k in range(len(FLICKERS))]


def sled(k=0):
    """A sled that somebody has loaded for the day: a sack, a box, a blanket over it."""
    import numpy as np; S = []
    for y in (-4.4, 5.4): S += [Limb((-14, y, .9), (9, y, .9), .9, .9, of='wood'), Limb((9, y, .9), (13.4, y, 3.4), .9, .8, of='wood'), Limb((13.4, y, 3.4), (14.0, y, 8.0), .8, .7, of='wood')] + [Limb((x, y, 1), (x, y, 6), .75, .75, of='bark') for x in (-10.5, -2, 6.5)]
    S += [Limb((14, -4.4, 8), (14, 5.4, 8), .7, .7, of='wood'), box((-1.5, 0, 6.4), 12, 4.9, .6, of='wood', marks=[('bark', lambda q, n: (n[:, 2] > .9) & (np.abs((q[:, 1] + 4.9) % 3.2) < .6))]), box((-7.0, -.4, 7.2), 4.4, 3.6, 2.7, of='crate', marks=[('bark', lambda q, n: (np.abs(np.abs(q[:, 0]) - 2.9) < .5) & (n[:, 1] > .9))]),
          Round((3.4, 0, 10.6), 5.0, 4.2, 4.4, of='sack', yaw=.2), Limb((6.0, .6, 13.4), (7.2, .9, 15.8), 1.3, 1.7, of='sack'), Round((-7.0, -.2, 12.6), 5.0, 4.3, 1.7, of='red', marks=[('cream', lambda q, n: np.abs(np.abs(q[:, 0]) - .55) < .11)])]
    return see(S, STUFF, (-20, 22, -24, 10))


def snowman(k=0):
    """Somebody made it, and gave it a pot for a hat."""
    S = [Round((0, 0, 4.4), 7.6, 6.8, 6.4, of='snow'), Round((0, -.2, 13.6), 5.6, 5.0, 4.9, of='snow'), Round((0, 0, 20.4), 4.3, 4.0, 3.9, of='snow'), Limb((-4.6, 0, 14.6), (-11, 2, 18.6), .8, .6, of='bark'), Limb((4.6, 0, 14.6), (11.2, 1, 12.0), .8, .6, of='bark'), Limb((-9, 1.6, 17.6), (-12, 1, 16.2), .6, .5, of='bark'),
         Limb((.3, 3.6, 19.9), (1.2, 7.4, 18.9), 1.05, .5, of='carrot'), drum((0, -.4, 22.8), 4.1, 5.0, of='pot', n=12, lean=.16), drum((0, -.4, 22.4), 4.9, 1.1, of='pot', n=14), Round((0, 2.3, 16.6), 4.7, 3.4, 1.5, of='red'), Limb((2.6, 4.9, 16.2), (3.4, 5.4, 11.6), 1.2, 1.1, of='red'), Round((0, 5.6, -1), 9, 2.6, 2.0, of='snow')]
    P = see(S, STUFF, (-15, 16, -32, 10)); put = {k_: v for k_, v in P.items()}
    for r, c in ((-18, -2), (-18, 2), (-10, 0), (-7, 0)): put[r, c] = ('coal', 1, 0)
    return put


OPEN, HALF, SHUT = (".d...d.", "dVv.vVd", "vVVoVVv", ".vVoVv.", "..dVd.."), (".d.d.", "vVdVd", "vVVVd", ".vVd."), (".V.", "vVd", "vVd", ".d.")
CROCUS = {"violet": ("#6a45b8", "#9468e0", "#c9a6ff", "#ffb648"), "blue": ("#3f66c4", "#6c98ee", "#b4d2ff", "#ffd878")}


def crocus(k, kind="violet"):
    """Crocuses that come up through the snow, two or three of them, each with its own blades."""
    from greenery import Plant; from kit import ramp; import numpy as np; p = Plant(); rng = random.Random(900 + k); d, v, V, o = CROCUS[kind]
    at = [[(-4, 7), (3, 9), (0, 5)], [(-3, 9), (4, 6)], [(-5, 5), (0, 9), (5, 7)], [(2, 9), (-4, 6)]][k % 4]; rows = []
    for n, (x, y) in enumerate(sorted(at, key=lambda q: -q[1])):
        base = 2.5 - (9 - y) * .5; p.leaf([(x, base - 1), (x - 1.6, base + 3), (x - 3.4, base + 4.2)], 1, .6, .8, dark=.1); p.leaf([(x, base - 1), (x + 1.6, base + 3), (x + 3.2, base + 3.4)], 1, .2, .8, dark=.1); p.leaf([(x, base - 1), (x, base + 2), (x, y - 1)], 1, .2, .4, dark=.1); rows.append((x, y, (OPEN, HALF, SHUT, HALF)[(n + k) % 4]))
    for x, y, r in rows: p.stamp(r, x, y + 1, {"d": 1, "v": 2, "V": 3, "o": 4}, 1)
    p.settle(); leaf = ramp("#1f4a44", "#27584c", "#306a54", "#438664", "#68a97e", "#a2d0a6", "#d8f0d4"); bloom = ramp("#3c2a70", d, v, V, o, o, "#ffffff"); return p.sheet(leaf, bloom)


def berries(k):
    """A sprig with red berries, green all winter, snow on its leaves."""
    from greenery import Plant; from kit import ramp; p = Plant(); flip = -1 if k % 2 else 1; rng = random.Random(70 + k)
    for a, b, c, back in ((-6.4, 5, 7.5, -.2), (6.2, 4.4, 7, -.5), (-4.2, 8, 11.5, .1), (4.4, 8, 11, -.1), (0, 9, 14, .3)): p.leaf([(0, 0), (flip * a * .45, b), (flip * a, c)], 3, back, 1.0, dark=.14)
    for n, (x, y) in enumerate(((-2.6, 6.4), (1.8, 7.6), (-.4, 10.4), (3.6, 4.6), (-4.4, 9.0))[:4 + k % 2]): p.stamp(("rR", "dr"), flip * x, y, {"r": 2, "R": 4, "d": 1}, 1)
    for x, y in ((-5.4, 8.4), (4.6, 11.4), (0, 14.4), (5.4, 7.4)): p.stamp(("WW", ".w"), flip * x, y, {"W": 6, "w": 5}, 1)
    p.settle(); return p.sheet(ramp("#173b38", "#1d4a42", "#255a4b", "#327257", "#4f9468", "#86bd8a", "#c8e6c4"), ramp("#5c1626", "#9c2234", "#d63a42", "#f0605a", "#ffb09a", "#d3e0f3", "#ffffff"))


FIRS = [(1, dict(high=47, wide=16.5, tiers=7)), (2, dict(high=41, wide=15.5, tiers=6)), (5, dict(high=44, wide=14.5, tiers=7)), (3, dict(high=33, wide=12.5, tiers=5)), (8, dict(high=30, wide=12, tiers=5))]
YOUNG = [(4, dict(high=21, wide=9, tiers=4, low=6)), (9, dict(high=18, wide=8.5, tiers=4, low=5)), (12, dict(high=14, wide=7, tiers=3, low=4))]


def plants(f, *a, **k):
    import greenery as G; G.G.update(PALS); return f(G, *a, **k)


WRITTEN = [
    ("SnowFirs", lambda: [sheet(fir(s, **k), STUFF) for s, k in FIRS], "Firs bowed under snow: three tall and two middling."),
    ("YoungSnowFirs", lambda: [sheet(fir(s, **k), STUFF) for s, k in YOUNG], "And young ones."),
    ("SnowBoulders", lambda: [winter.boulder(k) for k in range(5)], "Rocks with snow on their backs."),
    ("IceSpikes", lambda: [winter.ice(k) for k in range(4)], "Ice that grew up out of the ground in blades."),
    ("SnowLogs", lambda: [winter.log(k) for k in range(3)], "Trunks that fell long ago, over two tiles."),
    ("SnowStumps", lambda: [winter.stump(k) for k in range(3)], "Stumps with snow on them."),
    ("SnowTrees", lambda: [winter.tree(k) for k in range(6)], "Trees that have dropped their leaves, snow along their boughs."),
    ("Igloos", lambda: [sheet(igloo(), STUFF)], "A house of snow with a fire inside, over three tiles."),
    ("IglooFires", hearths, "What is seen through its door, as its fire flickers."),
    ("IglooShades", lambda: [igloo("shade")], "And the shade it throws."),
    ("Sleds", lambda: [sheet(sled(), STUFF)], "A loaded sled, over two tiles."),
    ("Snowmen", lambda: [sheet(snowman(), STUFF)], "A snowman with a pot for a hat."),
    ("IceHoles", lambda: [hole(k) for k in range(2)], "A hole somebody cut in the ice."),
    ("RimeGrass", lambda: plants(lambda G: [G.tuft(k, "rime", .72) for k in range(3)] + [G.low(k, "rime") for k in range(3)]), "Dead grass with rime on it, long and short."),
    ("Crocuses", lambda: [crocus(k) for k in range(4)] + [crocus(k, "blue") for k in range(3)], "Crocuses that come up through the snow: four of violet, three of blue."),
    ("Frostberries", lambda: [winter.holly(k) for k in range(4)], "Holly."), ("FrostberriesPicked", lambda: [winter.holly(k, False) for k in range(4)], "The same with no berries on it."),
]


if __name__ == "__main__":
    big = [colours(f(), STUFF) for f in (igloo, sled, snowman)]
    print(board(big, "/tmp/probe/lands/w3.png", 8))
