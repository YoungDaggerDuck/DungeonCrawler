# The bones of a dragon (milestone 31; the owner, 30 December 2026: "I like a field with large old dragon skeleton. It has to look a LOT nicer though. more Coherent as one skeleton and not shapes plastered together."): one animal, laid down once to sleep, from the horns of its skull to the end of its tail. Its back is one line, and every bone begins at that line.
#
#   python3 -W ignore tools/mockups/open/dragon.py out.png
#
# Lengths are the game's own pixels. A place is (column, row of the ground, how high over it).

import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
import swift  # noqa: E402
from space import K, Limb, Round, Stuff  # noqa: E402

STUFF = {
    "bone": Stuff("#6e625c #94877a #b9ac98 #dacfb8 #f4ecd8", base=.6, gain=3.9, dark=1.0, shut=1.1, vary=.35), "old": Stuff("#5c544e #7c7264 #9c907c #bcb096 #d8ccb0", base=.5, gain=3.8, dark=1.0, shut=1.1, vary=.35),
    "horn": Stuff("#4a3f3c #6a5a4e #8c7860 #b09a78 #d0bc98", base=.5, gain=3.8, dark=1.0, shut=1.0, vary=.3), "dark": Stuff("#2a2328 #3a3036", base=.3, gain=1), "tooth": Stuff("#a89c88 #d8ccb4 #f8f2e2", base=.8, gain=1.8, dark=.5, shut=.6, vary=.2),
    "moss": Stuff("#2e4a30 #41643a #5a8042 #789c50 #98b866", 1.0, 3.6, 1.0, 1.2, .9),
}


def at(x, r, z): return np.array([x, r / K, z], float)


def smooth(points, step):
    """Places along a line through given ones, each so far from the last, and how far along it is (0 to 1)."""
    P = np.array(points, float); n = len(P); fine = []
    for i in range(n - 1):
        a, b, c, d = P[max(i - 1, 0)], P[i], P[i + 1], P[min(i + 2, n - 1)]
        for k in range(40): t = k / 40; fine.append(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    fine.append(P[-1]); fine = np.array(fine); long = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(fine[:, :3], axis=0), axis=1))]); out = []; s = 0
    while s < long[-1]: out.append(np.array([np.interp(s, long, fine[:, j]) for j in range(fine.shape[1])])); s += step(s / long[-1]) if callable(step) else step
    return np.array(out)


def chain(points, r0, r1, of="bone", own=.5, over=None, share=0.):
    """A bone that bends: through places, thick at one end and thin at the other."""
    n = len(points) - 1; return [Limb(a, b, r0 + (r1 - r0) * i / n, r0 + (r1 - r0) * (i + 1) / n, of=of, own=own, over=over, share=share) for i, (a, b) in enumerate(zip(points, points[1:]))]


def long_bone(a, b, r, own=.5, of="bone"):
    """A bone of a leg: slender in the middle, with two knuckles at each end."""
    a, b = np.array(a, float), np.array(b, float); e = b - a; e /= np.linalg.norm(e); s = np.cross(e, (0, 0, 1)); s = s / max(np.linalg.norm(s), 1e-6); m = (a + b) / 2
    return [Limb(a, m, r * 1.02, r * .74, of=of, own=own), Limb(m, b, r * .74, r * .98, of=of, own=own)] + [Round(p + s * r * .62 * d, r * 1.12, r * 1.12, r * 1.08, of=of, own=own) for p in (a, b) for d in (-1, 1)]


def foot(p, way, long, own=.5, toes=4, spread=.42):
    """A foot on the ground: toes with two joints each, and a claw."""
    S = [Round(p, 3.2, 3.0, 2.2, of="bone", own=own)]
    for i in range(toes):
        a = way + (i - (toes - 1) / 2) * spread; d = np.array([math.cos(a), math.sin(a), 0]); q = p + d * long * .48 + (0, 0, .9); e = p + d * long * .86; c = p + d * long * 1.22; e[2], c[2] = .9, .3
        S += [Limb(p, q, 1.5, 1.15, of="bone", own=own), Round(q, 1.55, 1.55, 1.45, of="bone", own=own + .1), Limb(q, e, 1.1, 1.0, of="bone", own=own), Limb(e, c, 1.15, .35, of="horn", own=.5)]
    return S


SPINE = [(112, 33, 1, 1.0), (106, 23, 1.4, 1.3), (94, 15, 2, 1.7), (80, 12, 4, 2.1), (66, 15, 9, 2.6), (52, 21, 17, 3.1), (38, 26, 25, 3.6), (22, 28.5, 31, 3.9), (4, 29, 33, 4.0), (-14, 28, 30, 3.9), (-29, 26, 24, 3.4), (-43, 26, 17, 3.1), (-56, 30, 11.5, 2.9), (-67, 37, 8.6, 2.9)]


def skull(c, yaw):
    """Its skull, as long as two people, on the ground with its chin: a broad back of the head, a long face, brows that stand out, two horns that go back, and the lower jaw fallen a little aside."""
    cy, sy = math.cos(yaw), math.sin(yaw); M = np.array([[cy, -sy, 0], [sy, cy, 0], [0, 0, 1]]); g = lambda x, y, z: c + M @ np.array([x, y, z], float); S = []
    eye = lambda q, n: (np.abs(q[:, 1]) > .26) & ((q[:, 0] - .40) ** 2 / .105 + (q[:, 2] - .18) ** 2 / .125 < 1)
    S += [Round(g(0, 0, 9.0), 11.5, 10.2, 7.8, yaw=yaw, of="bone", own=.5, marks=[("dark", eye)]), Round(g(-7.5, 0, 9.6), 6.8, 9.2, 6.0, yaw=yaw, of="bone", own=.3)]
    S += [Round(g(12.0, 0, 7.2), 11.5, 6.6, 5.0, yaw=yaw, pitch=.10, of="bone", own=.6), Round(g(22.5, 0, 5.8), 6.2, 5.4, 4.3, yaw=yaw, of="bone", own=.55, marks=[("dark", lambda q, n: (np.abs(np.abs(q[:, 1]) - .42) < .20) & (np.abs(q[:, 0] - .46) < .26) & (q[:, 2] > .35))])]
    S += chain([g(2, 0, 16.0), g(10, 0, 12.6), g(19, 0, 10.0)], 1.5, 1.1, own=.8)                                                                                                     # (the ridge of its nose)
    for d in (-1, 1):
        S += chain([g(-4, d * 7.6, 13.6), g(3, d * 8.6, 14.6), g(8.4, d * 6.8, 12.2)], 2.0, 1.3, own=.85) + [Limb(g(-5, d * 8.6, 6.8), g(9, d * 7.0, 4.6), 1.9, 1.5, of="bone", own=.45)]   # (its brow, its cheek)
        S += chain([g(-8, d * 6.4, 14.2), g(-15, d * 9.6, 18.6), g(-23, d * 12.4, 20.4), g(-31, d * 13.4, 18.6), g(-37.5, d * 12.4, 14.6)], 3.1, .7, of="horn", own=.5 + .2 * d)
        S += [Limb(g(-9.5, d * 9.0, 8.0), g(-18, d * 14.4, 8.6), 1.9, .5, of="horn", own=.4), Limb(g(-4.5, d * 9.6, 5.0), g(-11.5, d * 15.2, 4.0), 1.6, .45, of="horn", own=.4)]
        for i in range(8): x = 5 + i * 2.75; w = 6.2 - .18 * i - (.0 if i < 6 else (i - 5) * .9); S.append(Limb(g(x, d * w, 3.9), g(x + .5, d * (w + .7), .4 + .7 * (i % 2)), 1.15, .35, of="tooth", own=.5))
    for d in (-1, 1): S += chain([g(-7, d * 9.0 + 2.6, 1.8), g(6, d * 8.2 + 3.4, 1.3), g(18, d * 5.6 + 4.2, 1.2), g(26.5, d * 1.8 + 4.6, 1.3)], 2.1, 1.5, of="old", own=.4)
    return S


def build():
    S = []; rng = random.Random(12); line = smooth(SPINE, lambda t: 3.2 + 4.0 * math.sin(math.pi * min(1, max(0, t))) ** .8); n = len(line)
    def spot(x):                                                                # (where its back is over a column, and how thick)
        k = int(np.argmin(np.abs(line[:, 0] - x))); return at(*line[k][:3]), line[k][3], k
    # The back: a body of bone to each joint, a blade on it that leans back, and two short ones to the sides.
    for i, (x, r, z, w) in enumerate(line):
        p = at(x, r, z); a, b = at(*line[max(i - 1, 0)][:3]), at(*line[min(i + 1, n - 1)][:3]); e = b - a; e /= np.linalg.norm(e); side = np.cross(e, (0, 0, 1)); side /= np.linalg.norm(side); o = .3 + .5 * (i % 2); yaw = math.atan2(e[1], e[0]); chest = math.exp(-((x + 2) / 34.) ** 2)
        S.append(Round(p, w * 1.04, w * 1.0, w * .98, yaw=yaw, of="bone", own=o))
        if i: S.append(Limb(p, a, w * .56, max(.5, w * .5), of="old", own=.4))
        if w > 1.9: up = w + 2.0 + 8.6 * chest; lean = 2.6 + 3.4 * chest; S += [Limb(p + (0, 0, w * .4), p - e * -lean * .45 + (0, 0, up * .62), w * .50, w * .36, of="bone", own=o + .15), Limb(p - e * -lean * .45 + (0, 0, up * .62), p - e * -lean + (0, 0, up), w * .36, w * .16, of="bone", own=o + .15)]
    # The ribs: each leaves the back to its side, goes out and down and in again at the ground; those in the middle are the longest. Two are broken.
    for i, x in enumerate(np.linspace(-17, 33, 9)):
        p, w, k = spot(x); size = .78 + .32 * math.sin(math.pi * (i + 1.2) / 10.5)
        for d in (1, -1):
            broken = (i, d) in ((3, 1), (7, 1), (5, -1)); pts = []; end = .46 if broken else 1.0
            for t in np.linspace(0, end, 5 if broken else 9): th = t * 1.95; pts.append(p + np.array([1.0 + 15.0 * size * math.sin(th * .86) - 7.5 * t ** 2.2, d * 31 * size * math.sin(th) * .98, -(p[2] - .3) * (1 - math.cos(th)) / (1 - math.cos(1.95))]))
            S += chain(pts, 1.95 * (.85 + .2 * size), 1.45 if broken else 1.05, own=.35 + .3 * (i % 2), of="bone")
            if broken and d > 0: q = pts[-1]; S += chain([np.array([q[0] + 2 + 4 * j, q[1] + 8 + 5 * j, 1.2]) for j in range(4)], 1.5, 1.1, of="old", own=.5)
    # What its legs hang from, and its legs: folded, as it lay down; those toward us and those away.
    for x, fore in ((-19, True), (45, False)):
        p, w, k = spot(x)
        for d in (1, -1):
            if fore:
                S += [Round(p + (1.5, d * 13, -5), 8.2, 4.2, 6.4, yaw=.5, roll=-d * .9, of="bone", own=.6)]; e = p + (12, d * 27, 0); e[2] = 7.5; h = p + (-9, d * 37, 0); h[2] = 2.6; S += long_bone(p + (0, d * 18, -9), e, 2.5, .55) + long_bone(e, h, 2.1, .45) + long_bone(e + (1.8, 2.2, -.6), h + (2.6, 2.0, -.4), 1.3, .3) + foot(h, math.pi - d * .50, 13.5, .55)
            else:
                S += [Round(p + (-1, d * 9, -2), 9.0, 4.6, 5.0, yaw=.25, roll=-d * .7, of="bone", own=.6), Round(p + (5.5, d * 8, -6), 5.2, 3.0, 3.8, yaw=.2, of="bone", own=.4)]; e = p + (-18, d * 31, 0); e[2] = 11.5; h = p + (4, d * 42, 0); h[2] = 3.0; S += long_bone(p + (-1, d * 13, -4), e, 3.0, .6) + long_bone(e, h, 2.5, .5) + long_bone(e + (1.6, 2.0, -1.2), h + (1.6, 1.8, -.4), 1.4, .3) + foot(h, math.pi - d * .30, 14.5, .55)
    # The wings: an arm, and three fingers laid out over the ground like the ribs of an umbrella.
    a = spot(-9)[0] + (0, -10, 2); e = at(4, -2, 15); h = at(-16, -22, 7); S += long_bone(a, e, 2.5, .6) + long_bone(e, h, 2.1, .5)
    for q1, q2, q3, r in (((-34, -30, 5), (-56, -30, 3), (-77, -20, .6), 1.6), ((-20, -38, 5), (-22, -50, 3), (-18, -62, .5), 1.6), ((6, -36, 5), (28, -42, 3), (50, -42, .5), 1.6), ((18, -26, 4.5), (44, -25, 2.6), (68, -18, .5), 1.5)): S += chain([h, at(*q1), at(*q2), at(*q3)], r + .5, .55, of="bone", own=.5)
    S.append(Limb(h, h + (-6, 2, 6), 1.3, .4, of="horn", own=.5))
    e = at(14, 66, 2.6); h = at(40, 73, 2.0); S += long_bone(at(-6, 57, 3), e, 2.4, .5, "old") + long_bone(e, h, 2.0, .5, "old")
    for q1, q2, r in (((58, 79, 1.6), (78, 77, .4), 1.4), ((60, 70, 1.6), (84, 64, .4), 1.4)): S += chain([h, at(*q1), at(*q2)], r + .3, .5, of="old", own=.5)
    S += skull(at(-78, 47, 0), math.pi - .98)
    return [larger(p) for p in S]


SIZE = 1.32


def larger(p):
    """All of it in the size it is to have."""
    if isinstance(p, Limb): return Limb(p.p * SIZE, p.q * SIZE, p.r0 * SIZE, p.r1 * SIZE, of=p.of, over=p.over, share=p.share, own=p.own, marks=p.marks)
    p.c, p.size = p.c * SIZE, p.size * SIZE; p.M = p.axes / p.size[:, None]; return p


BOX = (-162, 168, -98, 122)


def picture():
    import pickle; keep = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(HERE))), "build", "dragon.pkl"); mine = open(__file__).read().split("BOX = ")[0]
    if os.path.exists(keep):
        was = pickle.load(open(keep, "rb"))
        if was[0] == mine: return was[1], was[2]
    S = build(); pic, dark = swift.see(S, STUFF, BOX), swift.shade(S, BOX); os.makedirs(os.path.dirname(keep), exist_ok=True); pickle.dump((mine, pic, dark), open(keep, "wb")); return pic, dark


if __name__ == "__main__":
    from PIL import Image
    pic, dark = picture(); x0, x1, r0, r1 = BOX; im = Image.new("RGB", (x1 - x0, r1 - r0), (122, 158, 74)); px = im.load()
    for (r, c), k in dark.items(): a = (0, 44, 78, 104, 120)[k] / 255; b = px[c - x0, r - r0]; px[c - x0, r - r0] = tuple(int(v * (1 - a) + s * a) for v, s in zip(b, (28, 20, 48)))
    for (r, c), (s, t, w, g) in pic.items(): px[c - x0, r - r0] = STUFF[s].tones[t]
    Z = 4; im.resize((im.width * Z, im.height * Z), 0).save(sys.argv[1]); print(im.size, len(pic))
