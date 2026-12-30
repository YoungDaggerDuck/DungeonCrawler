#!/usr/bin/env python3
"""
What the useful things out of the lands' chests look like out of the bag (decision 0236; what lies in the bag is usefuls.py): a stick that turns as it flies, darts and knives in sixteen ways, a bomb with its fuse burning, a jar of fire, a berry that sticks and glows, the straw man upright and struck, the tiles of a bridge that was rolled
out and the roll itself. Exact shapes seen from the game's own angle, but for the bridge, whose boards are put down pixel by pixel so that they meet from tile to tile.

    python3 -W ignore tools/mockups/usefulbits.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import trinkets as T  # noqa: E402
import usefuls as U  # noqa: E402
from beds import LINEN, STRAW, Thing, ball, pad, rod  # noqa: E402
from chests import HIDE, IRON  # noqa: E402
from kit import Sheet  # noqa: E402
from newplaces import BLACK_IRON, BLOOD, BONE  # noqa: E402
from sites import by_rows  # noqa: E402
from smallplaces import CLAY, EMBER, FLAME, GLOWCAP, TIMBER  # noqa: E402
from trinkets import LEAF, flat  # noqa: E402

RGB = lambda h: tuple(int(h[i:i + 2], 16) for i in (1, 3, 5))
WOOD = [RGB(h) for h in ("#2c1c1a", "#4a3026", "#6c4a34", "#8c6644", "#a88258", "#c6a272", "#e2c694")]; ROPE = [RGB(h) for h in ("#5a4028", "#94703e", "#caa25c", "#f0d490")]


def close(s):
    """Only what there is of it, its foot where it was."""
    ys, xs = np.nonzero(s.on); a, b, c, d = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1; o = Sheet(d - c, b - a, s.ox - c, s.oy - a); o.on[:], o.rgb[:] = s.on[a:b, c:d], np.asarray(s.rgb)[a:b, c:d]; o.lit = np.array(getattr(s, "lit", np.zeros(s.on.shape, bool)))[a:b, c:d]; return o


def middle(s):
    """And its middle for its place, for what turns in the air."""
    s = close(s); s.ox, s.oy = s.on.shape[1] // 2, s.on.shape[0] // 2; return s


def turned(parts, a, high=3.0):
    """Rods that lie in the air, seen from the game's height, turned about."""
    v = Thing(); c, s = np.cos(a), np.sin(a); at = lambda p: (c * p[0] - s * p[1], s * p[0] + c * p[1], high)
    for p, q, r, tones, t in parts: v.add(lambda x, y, z, p=at(p), q=at(q), r=r: rod(x, y, z, p, q, r), tones, flat(t))
    return middle(v.picture(w=26, back=13, front=13, high=9))


def sticks():
    e, a, b = (-0.6, -3.6), (-6.2, 2.6), (6.4, 1.4); near = lambda p, q, t: (p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t)
    return [turned([(e, a, 1.7, TIMBER, -0.2), (e, b, 1.7, TIMBER, 0.2), (near(e, a, 0.72), a, 1.95, BLOOD, 0.0), (near(e, b, 0.74), b, 1.95, BLOOD, 0.3), (near(e, a, 0.46), near(e, a, 0.50), 1.9, BONE, 0.4), (near(e, b, 0.46), near(e, b, 0.50), 1.9, BONE, 0.4)], k * np.pi / 4) for k in range(8)]


def darts(): return [turned([((-4.0, 0), (1.6, 0), 0.62, STRAW, 0.4), ((1.6, 0), (3.8, 0), 0.62, IRON, 1.8), ((-4.2, 0), (-2.8, 0), 1.0, BLOOD, 0.4), ((0.8, 0), (1.8, 0), 0.9, LEAF, 0.8)], k * np.pi / 8) for k in range(16)]


def knives(): return [turned([((-0.6, 0), (4.6, 0), 0.95, IRON, 2.4), ((4.6, 0), (5.6, 0), 0.5, IRON, 3.4), ((-4.4, 0), (-1.6, 0), 0.9, HIDE, 0.8), ((-1.2, -1.2), (-1.2, 1.2), 0.7, U.GOLD, 1.0)], k * np.pi / 8) for k in range(16)]


def held(parts, a):
    """What is pointed out of a hand: its place is where the hand has it."""
    v = Thing(); c, s_ = np.cos(a), np.sin(a); at = lambda p: (c * p[0] - s_ * p[1], s_ * p[0] + c * p[1], 3.0)
    for p, q, r, tones, t in parts: v.add(lambda x, y, z, p=at(p), q=at(q), r=r: rod(x, y, z, p, q, r), tones, flat(t))
    s = close(v.picture(w=30, back=16, front=16, high=9)); s.oy -= 3; return s


def blowpipes(): return [held([((-2.4, 0), (9.6, 0), 0.95, STRAW, 0.6), ((2.6, 0), (3.8, 0), 1.25, BLOOD, 0.6), ((6.6, 0), (7.4, 0), 1.25, LEAF, 0.6), ((-2.8, 0), (-1.8, 0), 1.2, TIMBER, 0.6)], k * np.pi / 8) for k in range(16)]


def spark_sticks():
    out = []
    for k in range(16):
        s = held([((-2.0, 0), (6.6, 0), 0.9, TIMBER, 0.4), ((6.8, 0), (7.4, 0), 1.7, U.YELLOW, 1.6)], k * np.pi / 8); rgb = np.asarray(s.rgb, float); s.lit = s.on & (rgb[..., 0] > 200) & (rgb[..., 2] < 200); out.append(s)
    return out


SLING = dict(a="#c89a66", b="#96683e", c="#63402a", d="#3e2620", r="#d0463c", R="#8c2430", s="#c4c4d4")
SLINGS = [["a.....a", "ab...ab", ".b...b.", ".rb.bR.", "..rsR..", "..bbc..", "...b...", "...bc..", "...cd.."]]

ROCK = dict(l="#d8d8e2", m="#a4a4b6", d="#74748a", k="#4c4a60")
PEBBLES = [[".lm.", "llmd", "lmdk", ".dk."], [".ll.", "lmmd", "mmdk", ".kd."]]
ZAP = dict(w="#ffffff", y="#fff09a", o="#ffc848", b="#ffe25c")
SPARKS = [["..w..", "..y..", "wywyw", "..y..", "..w.."], ["y...y", ".wyw.", ".yyy.", ".wyw.", "y...y"], [".w...", "..yw.", ".wyy.", ".y...", "..w.."], ["...w.", ".wy..", ".yyw.", "...y.", "..w.."]]


def bomb(k):
    v = Thing(); v.add(lambda x, y, z: pad(x, y, z, (0, 0, 3.7), (4.6, 2.9, 3.6), 2.1), BLACK_IRON, lambda x, y, z, n: np.where(np.hypot(x + 1.9, z - 5.4) < 1.1, 4.0, 0.7)); v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x - 1.0) - 1.6, np.abs(y) - 1.2), np.abs(z - 7.4) - 1.0), IRON, flat(1.2))
    for j in range(4): t = j / 3; v.add(lambda x, y, z, p=(1.2 + 2.6 * t, 0, 8.4 + 2.0 * np.sin(t * 2.0)), j=j: ball(x, y, z, p, 0.7), STRAW, flat(1.8 if j % 2 else 0.4))
    s = close(v.picture(w=18, back=8, front=6, high=16)); return sparked(s, [(4, -12), (5, -12), (4, -12)][k], k)


def sparked(s, at, k):
    """The spark at the end of a fuse, pixel by pixel: it shines."""
    o = Sheet(s.on.shape[1] + 6, s.on.shape[0] + 5, s.ox + 2, s.oy + 5); h, w = s.on.shape; o.on[5:5 + h, 2:2 + w], o.rgb[5:5 + h, 2:2 + w] = s.on, s.rgb; o.lit = np.zeros(o.on.shape, bool)
    for dx, dy, c in ([(0, 0, "#ffffff"), (1, 0, "#ffe08a"), (-1, 0, "#ffe08a"), (0, 1, "#ffb84a"), (0, -1, "#ffe08a")], [(0, 0, "#ffffff"), (1, 1, "#ffb84a"), (-1, -1, "#ffe08a"), (1, -1, "#ffe08a"), (-1, 1, "#ffb84a")], [(0, 0, "#fff4c0"), (1, 0, "#ffb84a"), (0, -1, "#ffffff"), (0, -2, "#ffe08a")])[k]:
        y, x = o.oy + at[1] + dy + 2, o.ox + at[0] + dx
        if 0 <= y < o.on.shape[0] and 0 <= x < o.on.shape[1]: o.on[y, x], o.rgb[y, x], o.lit[y, x] = True, RGB(c), True
    return close(o)


def jar(k):
    v = Thing(); v.add(lambda x, y, z: pad(x, y, z, (0, 0, 3.6), (4.2, 3.4, 3.5), 2.2), CLAY, lambda x, y, z, n: np.where(np.abs(z - 3.8 - 0.6 * np.sin(2.0 * x)) < 0.6, 2.8, 0.6)); v.add(lambda x, y, z: np.maximum(np.hypot(x, y) - 2.4, np.abs(z - 7.0) - 0.8), HIDE, flat(1.4)); lean = 0.7 if k else -0.5
    for w, b, h, t, tones in ((2.3, 8.6, 2.6, 2.0, EMBER), (1.4, 8.4, 1.6, 2.4, FLAME)): v.add(lambda x, y, z, w=w, b=b, h=h: np.minimum(np.hypot(x, y) / w + np.abs(z - b) / 2.6 - 1, np.maximum(np.hypot(x - lean, y) - w * 0.5, np.abs(z - b - h) - h * 0.7)) * (w if h < 0 else 1), tones, flat(t))
    s = close(v.picture(w=16, back=8, front=5, high=16)); s.lit = s.on & (np.arange(s.on.shape[0])[:, None] < s.on.shape[0] - 9); return s


BERRY = dict(w="#f4fffb", l="#a8f8e6", m="#5ce0cc", d="#2ca6a4", k="#1c6c78", g="#4c9a3c", h="#86c84e", s="#5a3c28")
BERRIES = [["..s.gh", ".gsgh.", ".lmm..", "lwlmmd", "lllmmd", "mmmmdk", ".mddk."], [".hg.....", "..gs....", ".lmms...", "lwlmd...", "lllmdlm.", "mmmdkwmd", ".ddk.mdk"], ["...sgg.", "..gshh.", ".lmmd..", "lwllmd.", "llmmmd.", "mmmmdk.", ".mddk.."]]
THROWN = [[".lm.", "lwmd", "lmmk", ".dk."]]


def straw_man(lean):
    """Upright, or knocked to a side: he is tied to a stake, so it is he that goes and not his foot."""
    v = Thing(); b = lambda x, z: x - lean * np.maximum(z - 2.0, 0) * 0.34; put = lambda f, tones, g: v.add(lambda x, y, z: f(b(x, z), y, z) * 0.95, tones, (lambda x, y, z, n: g(b(x, z), y, z, n)))
    put(lambda x, y, z: rod(x, y, z, (0, 0, 0.4), (0, 0, 8.0), 1.0), TIMBER, flat(0.6)); arms = 2.0 * lean
    for e in (-1, 1): put(lambda x, y, z, e=e: rod(x, y, z, (e * 2.6, 0, 13.0), (e * 8.6, 0.8, 11.6 + e * arms), 1.3), STRAW, lambda x, y, z, n, e=e: np.where(np.mod(x + 60.0, 2.0) < 0.6, -0.4, 1.4)); put(lambda x, y, z, e=e: rod(x, y, z, (e * 2.0, 0, 13.2), (e * 6.0, 0.4, 12.4 + e * arms * 0.6), 2.0), BLOOD, flat(0.4))
    put(lambda x, y, z: pad(x, y, z, (0, 0, 10.2), (4.2, 3.0, 4.8), 2.6), BLOOD, lambda x, y, z, n: np.where((np.abs(x - 1.8) < 1.3) & (np.abs(z - 8.4) < 1.3), 2.8, np.where(np.abs(z - 9.8 + 0.2 * x) < 0.6, -1.0, 0.8))); put(lambda x, y, z: np.maximum(np.hypot(x, y * 1.2) - 4.0 - 0.3 * np.abs(np.sin(5 * np.arctan2(y, x))), np.abs(z - 5.2) - 1.1), STRAW, lambda x, y, z, n: np.where(np.mod(x * 1.3 + 60.0, 2.0) < 0.7, -0.4, 1.4))
    put(lambda x, y, z: pad(x, y, z, (0, 0.8, 17.0), (3.7, 3.2, 3.6), 2.2), LINEN, lambda x, y, z, n: np.where(np.abs(z - 14.4) < 0.7, -1.2, 0.8))
    for e in (-1, 1): put(lambda x, y, z, e=e: ball(x, y, z, (e * 1.6, 3.9, 18.6), 0.95), BLACK_IRON, flat(-0.8))
    put(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - 1.5, np.abs(z - 15.9 - 0.12 * x * x) - 0.45), np.abs(y - 4.4) - 0.8), BLOOD, flat(-0.8))
    put(lambda x, y, z: np.maximum(np.hypot(x, (y + 1.6) * 1.35) - 5.9, np.abs(z - 20.2 + 0.018 * (x * x)) - 0.7), STRAW, lambda x, y, z, n: np.where(np.mod(np.arctan2(y, x) * 5 + 60.0, 2.0) < 0.8, 0.0, 1.0)); put(lambda x, y, z: np.maximum(np.hypot(x, y + 1.8) - 3.4 + 0.5 * np.maximum(z - 20.6, 0), np.abs(z - 21.8) - 2.0), STRAW, lambda x, y, z, n: np.where(np.abs(z - 20.9) < 0.7, -1.6, 1.4))
    return close(v.picture(w=30, back=10, front=8, high=30))


def board(rng, tone, light): return [WOOD[int(np.clip(tone + d, 0, 6))] for d in light]


def across(k, west, east):
    """A tile of a bridge that runs across the screen: its boards lie up and down it, their ends toward us, a rope over them at either side."""
    rng = np.random.default_rng(4100 + k); o = Sheet(16, 22, 8, 19); top = 4; o.lit = np.zeros(o.on.shape, bool)
    def put(x, y, c):
        if 0 <= x < 16 and 0 <= y < 22: o.on[y, x], o.rgb[y, x] = True, c
    for b in range(4):
        t = 3 + int(rng.integers(0, 2)) + (b % 2 == k % 2); up, low = int(rng.integers(0, 2)), int(rng.integers(0, 2))
        for x in range(4 * b, 4 * b + 4):
            j = x - 4 * b
            if j == 3 and not (b == 3 and False): shade = -2
            else: shade = (1, 0, 0)[j]
            for y in range(top + up, top + 13 + low): put(x, y, WOOD[int(np.clip(t + shade - (y > top + 10), 0, 6))])
            for y in range(top + 13 + low, top + 15 + low):
                if j != 3: put(x, y, WOOD[1 if y == top + 13 + low else 0])
        knot = int(rng.integers(3, 9))
        if rng.random() < 0.5: put(4 * b + 1, top + knot, WOOD[max(0, t - 2)])
    for y, d in ((top + 2, 0), (top + 11, 0)):
        for x in range(16): put(x, y, ROPE[2 if x % 4 != 3 else 1]); put(x, y + 1, ROPE[0 if x % 4 == 3 else 1])
        for b in range(4): put(4 * b + 1, y, ROPE[3])
    for side, x0 in ((west, 0), (east, 13)):
        if side:
            for y0 in (top + 2, top + 12):
                for y in range(y0 - 5, y0 + 2):
                    for j in range(3): put(x0 + j, y, WOOD[6 if y == y0 - 5 else (5, 4, 2)[j] - (y > y0 - 1)])
    return o


def down(k, north, south):
    """And one that runs down it: its boards lie across, each with its near edge toward us."""
    rng = np.random.default_rng(4200 + k); o = Sheet(16, 22, 8, 19); top = 4; o.lit = np.zeros(o.on.shape, bool)
    def put(x, y, c):
        if 0 <= x < 16 and 0 <= y < 22: o.on[y, x], o.rgb[y, x] = True, c
    for b in range(4):
        t = 3 + int(rng.integers(0, 2)) + (b % 2 == k % 2); left, right = int(rng.integers(0, 2)), int(rng.integers(0, 2))
        for y in range(top + 4 * b, top + 4 * b + 4):
            j = y - top - 4 * b
            for x in range(1 + left, 15 - right): put(x, y, WOOD[int(np.clip(t + (1, 0, 0, -2)[j] + (x == 1 + left and j < 3), 0, 6))])
        if rng.random() < 0.5: put(int(rng.integers(5, 11)), top + 4 * b + 1, WOOD[max(0, t - 2)])
    for x in (3, 12):
        for y in range(top, top + 16): put(x, y, ROPE[2 if (y - top) % 4 != 3 else 1]); put(x + 1, y, ROPE[1 if (y - top) % 4 != 3 else 0])
        for b in range(4): put(x, top + 4 * b, ROPE[3])
    for side, y0 in ((north, top + 3), (south, top + 15)):
        if side:
            for x0 in (2, 11):
                for y in range(y0 - 5, y0 + 2):
                    for j in range(3): put(x0 + j, y, WOOD[6 if y == y0 - 5 else (5, 4, 2)[j] - (y > y0 - 1)])
    if south:
        for x in range(2, 14):
            if o.on[top + 15, x]: put(x, top + 16, WOOD[1]); put(x, top + 17, WOOD[0])
    return o


def tiles(): return [across(0, True, False), across(1, False, False), across(2, False, False), across(3, False, False), across(4, False, True), across(5, True, True), down(0, True, False), down(1, False, False), down(2, False, False), down(3, False, False), down(4, False, True), down(5, True, True)]


def roll(axis, k):
    """What of it is not rolled out yet, on its way: the boards in a round, a rope about them."""
    v = Thing()
    if axis == "across":
        v.add(lambda x, y, z: np.maximum(np.hypot(x, z - 5.4) - 5.2, np.abs(y) - 7.0), TIMBER, lambda x, y, z, n: np.where(np.abs(y) > 6.4, np.where(np.mod(np.hypot(x, z - 5.4) - 0.36 * (np.arctan2(z - 5.4, x) + k * 1.05) + 60.0, 2.2) < 0.8, -1.8, 1.0), np.where(np.mod((np.arctan2(z - 5.4, x) + k * 0.26) * 5.2 + 60.0, 2.8) < 0.7, -1.4, 0.8)))
        for y0 in (-4.6, 4.6): v.add(lambda x, y, z, y0=y0: np.maximum(np.hypot(x, z - 5.4) - 5.6, np.abs(y - y0) - 0.8), STRAW, flat(1.4))
        return close(v.picture(w=18, back=12, front=10, high=14))
    v.add(lambda x, y, z: np.maximum(np.hypot(y, z - 5.4) - 5.2, np.abs(x) - 7.0), TIMBER, lambda x, y, z, n: np.where(np.mod((np.arctan2(z - 5.4, y) + k * 0.26) * 5.2 + 60.0, 2.8) < 0.7, -1.4, 0.8))
    for x0 in (-4.6, 4.6): v.add(lambda x, y, z, x0=x0: np.maximum(np.hypot(y, z - 5.4) - 5.6, np.abs(x - x0) - 0.8), STRAW, flat(1.4))
    return close(v.picture(w=20, back=10, front=10, high=14))


def in_the_bag(f):
    def g():
        T.SLOT = 18
        return f()
    return g


def dart():
    v = Thing()
    for a, b, w in ((-3.4, 1.0, 0), (1.6, 0.6, 1)): c = lambda t, a=a, b=b: (a - 3.6 + 9.6 * t, 1.6 + b + 13.0 * t); v.add(lambda x, y, z, p=c(0.0), q=c(0.74): T.cap(x, y, z, p, q, 0.8), STRAW, flat(1.6)); v.add(lambda x, y, z, p=c(0.74), q=c(1.0): T.cap(x, y, z, p, q, 0.7), IRON, flat(2.6)); v.add(lambda x, y, z, p=c(0.0), q=c(0.2): T.cap(x, y - 0.3, z, p, q, 1.6), BLOOD, flat(1.2)); v.add(lambda x, y, z, p=c(0.66), q=c(0.78): T.cap(x, y - 0.4, z, p, q, 1.3), LEAF, flat(2.2))
    return U.out(v)


HELD = [(n, in_the_bag(f)) for n, f in (("throwing stick", U.throwing_stick), ("blowpipe", U.blowpipe), ("dart", dart), ("slingshot", U.slingshot), ("throwing knives", U.throwing_knives), ("spark stick", U.spark_stick), ("wren staff", U.wren_staff), ("bomb", U.bomb), ("fire jar", U.fire_jar), ("straw man", U.straw_man), ("glow berries", U.glow_berries),
                                        ("roll-out bridge", U.roll_out_bridge), ("torn map", U.torn_map), ("stoneskin", U.stoneskin), ("miner's brew", U.miners_brew), ("ore sight", U.ore_sight), ("water-walking", U.water_walking), ("horn of rage", U.berserk))]
WRITTEN = [("ThrownSticks", sticks, "A throwing stick in the air, an eighth of a turn from one to the next."), ("Darts", darts, "A dart in sixteen ways, from east round by south."), ("ThrownKnives", knives, "A knife in the same."), ("Blowpipes", blowpipes, "A blowpipe in the hand, in the same."), ("SparkSticks", spark_sticks, "A spark stick in the hand, in the same."), ("Slings", lambda: [by_rows(r, SLING) for r in SLINGS], "A slingshot in the hand."), ("Pebbles", lambda: [middle(by_rows(r, ROCK)) for r in PEBBLES], "A stone out of a slingshot."),
           ("Sparks", lambda: [middle(by_rows(r, ZAP, "wyob")) for r in SPARKS], "A spark."), ("Bombs", lambda: [bomb(k) for k in range(3)], "A bomb, its fuse burning."), ("FireJars", lambda: [jar(k) for k in range(2)], "A jar of fire on its way."),
           ("GlowBerries", lambda: [by_rows(r, BERRY, "wlm") for r in BERRIES], "A berry that sticks where it was thrown."), ("ThrownBerries", lambda: [middle(by_rows(r, BERRY, "wlmd")) for r in THROWN], "And in the air."), ("StrawMen", lambda: [straw_man(k) for k in (0, -1, 1)], "The straw man: upright, knocked to the west, to the east."),
           ("BridgeTiles", tiles, "A rolled-out bridge: across, its west end, three of its middle, its east end, one that is both; and down, north, three, south, both."), ("BridgeRollsAcross", lambda: [roll("across", k) for k in range(2)], "The roll on its way across."), ("BridgeRollsDown", lambda: [roll("down", k) for k in range(2)], "And down.")]

if __name__ == "__main__":
    from PIL import Image
    rows = [[], [], [], [], [], [], []]
    for n, f, _ in WRITTEN: rows[{"ThrownSticks": 0, "Darts": 1, "ThrownKnives": 4, "Blowpipes": 5, "SparkSticks": 6, "BridgeTiles": 3, "BridgeRollsAcross": 3, "BridgeRollsDown": 3}.get(n, 2)] += f()
    W, H, k = 320, 190, 4; o = np.zeros((H, W, 3)); o[:] = (46, 66, 78)
    for r, things in enumerate(rows):
        x, base = 3, (18, 34, 88, 122, 52, 154, 182)[r]
        for s in things: h, w = s.on.shape; y = base - h; o[y:y + h, x:x + w][s.on] = np.asarray(s.rgb)[s.on]; x += w + (0 if r == 3 and w == 16 else 3)
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((W * k, H * k), 0).save(sys.argv[1])
