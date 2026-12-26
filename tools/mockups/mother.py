# The Moss Mother, second design (22 December 2026, the owner: "we need to improve boss look as well as fighting to make it super unique and
# engaging"). The first was a great slime that leapt, which the genre has. She is now what lies under the hill: something old and gentle that the temple's
# people bound, with a mask of stone over her face and a cuff of stone round each wrist. The fight is to free her: nothing hurts her, and the stone
# is mined off her with a pick.
#
# She is built of solids and drawn by view.py, so she is seen from above as everything is: her back is a hill with a piece of temple floor still on it, her
# foot is round on the ground, her antlers rise out of the middle of her, not off her upper edge. A pose is a few numbers, and
# every frame of the film is one.

import functools
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from stonework import *  # noqa: E402,F403

FUR = ramp("#12302f", "#1b4a40", "#2a6b49", "#3f8f55", "#68b45f", "#9fd877", "#dcf7a6")
BARK = ramp("#1e161c", "#36262a", "#533a30", "#76563c", "#9b7a50", "#c2a271", "#e6cf9d")
GLOW = ramp("#12464f", "#1c6a72", "#2f9f98", "#58d6b4", "#a4f6d4", "#d8fff0", "#ffffff")
PALE = ramp("#26283a", "#474b5e", "#747a86", "#a4a8a4", "#cfcfba", "#ebe7ce", "#fffbe8")         # the stone they carved for her
AMBER = [hexc("#7a2a10"), hexc("#e8641c"), hexc("#ffb02e"), hexc("#fff0a8")]
MILD = [hexc("#1b6a78"), hexc("#58d6c4"), hexc("#b8fff0"), hexc("#ffffff")]
SOFT = [hexc("#a8567a"), hexc("#ffa8c4"), hexc("#ffe6c8"), hexc("#ffffff")]
NIGHT_ = hexc("#0b1418")


def fern(s, x, y, long, side, t):
    """A frond arching out to one side."""
    for k in range(long):
        a = k / long
        px, py = int(round(x + side * k * 0.9)), int(round(y - np.sin(a * 2.3) * long * 0.62))
        s.put(px, py, t[4])
        n = max(1, int(np.sin((a * 0.9 + 0.1) * 3.1) * long * 0.34))
        if k % 2 == 0:
            for q in range(1, n + 1): s.put(px - side * (q // 2), py + q, t[4 if q == 1 else 3 if q < n else 2])
            for q in range(1, n): s.put(px - side * (q // 3), py - q, t[6 if q == n - 1 else 5])


def mix(a, b, t): return a + (b - a) * t
def ease(t): t = max(0.0, min(1.0, t)); return t * t * (3 - 2 * t)


def tufts(cx, cy, cz, seed=0, size=7.0):
    """Moss lying in tufts over a rounded thing, as leaves do: each hangs from its own height, so that no line runs round her."""
    def tex(m):
        dx, dy, dz = m["x"] - cx, (m["y"] - cy) * 1.05, (m["z"] - cz) * 1.25
        r = np.sqrt(dx * dx + dy * dy + dz * dz) + 1e-6
        down = np.arccos(np.clip(dz / r, -1, 1)) * r
        around = np.arctan2(dy, dx) * np.maximum(7, np.hypot(dx, dy)) + 400
        col = np.floor(around / 8.0)
        down = down + hashes(col, 5, seed) * size + (field(m["sx"] + 90, m["sy"] + 90, 11, seed) - 0.5) * 5
        row = np.floor(down / size)
        q = down - row * size
        a = (around / 8.0 - col) * 2 - 1
        k = hashes(col, row, seed)
        lip = size - 1.7 - a * a * 2.6 - k * 1.2
        d = np.where(q > lip + 1.1, -1.15, np.where((q > lip) & (k > 0.25), 0.45, 0))
        d = d + np.where((q < 2.0) & (k > 0.62) & (np.abs(a) < 0.55), 0.75, 0)
        return d + (field(m["sx"] + 40, m["sy"] + 40, 13, seed + 4) - 0.5) * 1.5
    return tex


def strands(seed=0):
    """Bark, in long strands."""
    return lambda m: np.where(field(m["sx"] * 0.8 + 90, (m["sy"] + m["sx"] * 0.3) * 0.55 + 90, 2.2, seed) > 0.62, 0.9, np.where(field(m["sx"] * 0.9 + 40, m["sy"] * 0.5 + 40, 2.4, seed + 1) < 0.34, -0.9, 0))


@functools.lru_cache(maxsize=None)
def mask(stage=0, eyes="mild", squash=100, wide=40, high=44):
    """
    The mask, carved of one pale stone: a long calm face with a leaf for a brow and the temple's sign on it. Stage 0 whole, 1 cracked, 2 half of it gone, 3
    gone: then it is her own face. `squash` is how much of its height is seen, in hundredths: less as she bows it to the ground or lifts it.
    """
    s, g = Sheet(wide + 20, high + 24, wide // 2 + 10, high // 2 + 12), Sheet(wide + 20, high + 24, wide // 2 + 10, high // 2 + 12)
    lamp = {"mild": MILD, "amber": AMBER, "soft": SOFT, "off": None}[eyes]
    k = squash / 100
    for y in range(-int(high / 2 * k) - 6, int(high / 2 * k) + 3):
        for x in range(-wide // 2 - 3, wide // 2 + 4):
            u, v = (x + 0.0) / (wide / 2), y / (high / 2 * k)               # across, and down
            half = 0.98 * np.sqrt(max(0, 1 - max(0, (v - 0.05) / 1.02) ** 2.3)) if v > 0.05 else 0.98 - 0.10 * (v - 0.05) ** 2
            crest = -0.70 - 0.42 * max(0, 1 - (abs(u) / 0.19) ** 1.4) - 0.24 * max(0, 1 - (abs(abs(u) - 0.46) / 0.19) ** 1.5) - 0.08 * max(0, 1 - (abs(abs(u) - 0.82) / 0.15) ** 1.5)     # leaves along its top
            inside = abs(u) <= half and crest <= v <= 1
            gone = stage >= 3 or stage == 2 and u > 0.02 + 0.20 * np.sin(v * 7.0) * 0.5 + 0.06 * np.sin(v * 17)
            if inside and not gone:
                t = 4.3 - 1.15 * u - 0.25 * v
                edge = abs(u) > half - 0.12 or v < crest + 0.10 or v > 0.93
                if edge: t = 5.8 if u < 0.2 and v < 0.6 else 2.2 if u > 0.3 else 3.2
                eu, ev = abs(u) - 0.45, v - 0.02 + 0.26 * (abs(u) - 0.45)
                eye = (eu / 0.31) ** 2 + (ev / 0.17) ** 2
                if eye < 1: t = None
                elif eye < 1.7 and ev < 0: t = 1.6                              # under the brow
                elif eye < 1.9 and ev > 0: t += 1.0
                if t is not None:
                    if abs(u) < 0.10 and -0.18 < v < 0.46: t = 6 if u < 0.02 else 2.4                # the nose
                    elif abs(u) < 0.19 and 0.40 < v < 0.52: t = 5 if u < -0.03 else 2.2 if v > 0.45 else 3
                    elif abs(u) < 0.25 and abs(v - 0.68 - 0.10 * (u * 4) ** 2 * 0.4) < 0.032 / k: t = 1.0     # the mouth
                    elif abs(abs(u) - 0.52 + 0.1 * v) < 0.045 and 0.26 < v < 0.62: t = 2.0          # a line down each cheek
                    a, b = u / 0.23, (v + 0.45) / 0.20                          # the sign on its brow: a ring and four leaves
                    d = np.hypot(a, b)
                    if 0.80 < d < 1.08: t = 1.6
                    elif d < 0.80: t = 5.6 if min(abs(a), abs(b)) < 0.27 - abs(max(abs(a), abs(b)) - 0.42) * 0.2 else 2.4
                    if stage >= 1:
                        c1 = abs(u - 0.30 - 0.22 * np.sin(v * 5.0 + 0.6) - 0.05 * np.sin(v * 19)) < 0.05
                        c2 = abs(v + 0.10 + 0.5 * (u + 0.5) + 0.06 * np.sin(u * 17)) < 0.05 / k and u < 0.1
                        c3 = abs(u + 0.42 + 0.2 * np.sin(v * 6)) < 0.045 and v > 0.25
                        if c1 or c2 or c3: t = 0.4
                    m_ = noise(x + 60, y + 60, 6, 12)
                    if m_ > 0.70 and (abs(u) > half - 0.34 or v < -0.5): s.put(x, y, FUR[4 if t > 4 else 3 if t > 2.4 else 2]); continue
                    s.put(x, y, PALE[max(0, min(6, int(round(t))))]); continue
                s.put(x, y, NIGHT_)
                if lamp:
                    e2 = (eu / 0.17) ** 2 + ((ev - 0.02) / 0.115) ** 2
                    if e2 < 1: g.put(x, y, lamp[3 if e2 < 0.22 else 2 if e2 < 0.6 else 1])
                continue
            # her own face where the stone is gone: a soft one, pale moss lying out round two great dark eyes, as an owl's does
            if stage >= 2 and (u / 0.96) ** 2 + (v / 0.98) ** 2 < 1:
                eu, ev = abs(u) - 0.40, v + 0.02
                near = np.hypot(eu / 0.50, ev / 0.52)
                a = np.arctan2(ev, eu)
                t = 3.7 - 0.5 * u - 0.6 * v
                if near < 1: t = 5.4 - 0.5 * u - 1.4 * near + (0.9 if int((a + np.pi) * 5.2) % 2 else -0.2) * near       # strands lying away from the eye
                eye = (eu / 0.255) ** 2 + (ev / 0.265) ** 2
                if eye < 1:
                    s.put(x, y, NIGHT_)
                    if lamp:
                        L = lambda c: g.put(x, y, c)
                        if eyes == "soft":                                      # dark and mild, a ring of light low in each and two glints
                            if 0.42 < eye < 0.86 and ev > -0.06: L(lamp[1] if ev < 0.12 else lamp[2])
                            if ((u - np.sign(u) * 0.40 + 0.09) / 0.075) ** 2 + ((ev + 0.10) / 0.075) ** 2 < 1: L(lamp[3])
                            if ((u - np.sign(u) * 0.40 - 0.08) / 0.04) ** 2 + ((ev - 0.10) / 0.04) ** 2 < 1: L(lamp[3])
                        elif eye < 0.66: L(lamp[3 if eye < 0.10 else 2 if eye < 0.34 else 1])
                    continue
                if eye < 1.45: t = 1.4
                if abs(u) < 0.13 - 0.35 * max(0, v - 0.30) and 0.30 < v < 0.52: t = 0.6                                    # a small dark nose
                elif abs(u) < 0.17 and abs(v - 0.66 + 0.05 * (1 - (u / 0.17) ** 2) * (-1 if eyes == "soft" else 1)) < 0.032: t = 0.6
                elif abs(u) < 0.30 and v > 0.28: t += 0.9
                s.put(x, y, FUR[max(0, min(6, int(round(t))))])
    if stage == 2:                                                             # the broken edge of the stone, its thickness lit
        for y in range(-int(high / 2 * k) - 6, int(high / 2 * k) + 3):
            row = [x for x in range(-wide // 2 - 3, wide // 2 + 4) if s.get(x, y) is not None and any(np.abs(s.get(x, y) - c).sum() < 1 for c in PALE)]
            if row and row[-1] < wide * 0.30: s.put(row[-1], y, PALE[6]); s.put(row[-1] + 1, y, PALE[1])
    return s, g


def glow_lump(m, x, y, z, r, mats, tall=4):
    """A glowcap standing at a place: a flat dome, its gills in the shade under it."""
    stem, capm, gill = mats
    m.tube([(x, y, z, 1.5), (x, y, z + tall + 2, 1.3)], stem)
    m.ellipsoid(x, y + 0.4, z + tall + 1.2, r * 1.16, r * 0.72, r * 0.34, gill)
    m.ellipsoid(x, y - 0.8, z + tall + 2.8, r * 1.22, r * 0.66, r * 0.60, capm)


class Pose:
    """She at one moment. Lengths are pixels from the middle of her foot; a hand is (x, y, z) or None while it is under the ground."""
    def __init__(self, **k):
        self.rise = 1.0          # 0 asleep, a hill; 1 up
        self.sink = 0.0          # 1 wholly under the moss
        self.bow = 0.0           # 1 her face down at the floor in front of her
        self.left = self.right = None
        self.grip = 0.0          # how far her fingers are dug in
        self.cuffs = (0, 0)      # 0 whole, 1 cracked, 2 gone
        self.stage = 0
        self.eyes = "mild"
        self.light = 1.0         # how bright her caps are
        self.t = 0.0
        self.sway = 0.0
        self.bloom = 0.0         # flowers opened all over her
        self.__dict__.update(k)


def mother(p, size=(230, 190), origin=(115, 142)):
    """Her picture, and what of it shines."""
    m = Model(size[0], size[1], origin[0], origin[1], depth=0.9)
    r, down = ease(p.rise), -p.sink * 44
    breath = np.sin(p.t * 1.7) * (0.8 if p.rise > 0.5 else 1.1)
    fur = lambda cx, cy, cz, seed: m.material(FUR, tufts(cx, cy, cz, seed), contrast=3.1, lift=-0.15)
    bark = m.material(BARK, strands(3), contrast=3.0, moss=0.30, seed=3)
    # ---- her body: a hill, and as she wakes the hill stands up ----
    z0 = down
    big = (mix(40, 36, r), mix(30, 26, r), mix(17, 30, r) + breath)
    lumps = [(0, 0, z0 + mix(0, 4, r), *big, 1),
             (mix(-22, -23, r) + p.sway * 0.4, 5, z0 + mix(0, 12, r), 19, 17, mix(13, 17, r) + breath * 0.6, 2), (mix(22, 23, r) + p.sway * 0.4, 5, z0 + mix(0, 12, r), 19, 17, mix(13, 17, r) + breath * 0.6, 3),
             (p.sway, mix(-6, -3, r), z0 + mix(6, 26, r), mix(20, 20, r), mix(17, 16, r), mix(13, 15, r), 4)]
    head = (p.sway * 1.6, mix(18, mix(13, 30, p.bow), r), z0 + mix(2, mix(29, 13, p.bow), r))
    if r > 0.25: lumps.append((head[0], head[1] - 6, head[2], mix(12, 18, r), mix(10, 14, r), mix(8, 16, r), 5))
    for (x, y, z, a, b, c, seed) in lumps: m.ellipsoid(x, y, z, a, b, c, fur(x, y, z - c * 0.2, seed))
    skirt = m.material(FUR, plain, lift=-1.0)
    # ---- a piece of the temple's floor that came up with her, and a column still standing on it ----
    ax, ay, az = mix(-3, -27, r) + p.sway * 0.5, mix(-7, 5, r), z0 + mix(21, 31, r) + breath
    if p.sink < 0.6:
        slab = m.material(JADE, framed(ax, ay, 17, 15, 1, 0.6), moss=0.36, seed=8, lift=0.4)
        m.solid(turn(box(ax, ay, az - 6, az, 17, 15), ax, ay, mix(0.2, 0.32, r)), slab, az + 0.5, foot=max(0, az - 7))
        post = m.material(JADE, drums(6), moss=0.4, seed=9, lift=0.4)
        m.solid(drum(ax - 2, ay - 1, az, az + 10, 4.0), post, az + 10, foot=max(0, az))
        bx, by, bz = mix(17, 25, r) + p.sway * 0.5, mix(-9, 3, r), z0 + mix(14, 27, r) + breath
        m.solid(turn(box(bx, by, bz - 5, bz, 12, 11), bx, by, -0.35), slab, bz + 0.5, foot=max(0, bz - 6))
    # ---- antlers: lying over her like dead boughs while she sleeps, a crown when she is up ----
    stem = m.material(ramp("#5f8a80", "#8fb8a4", "#b9d8c4", "#dcf0dc", "#f4fff0"), plain)
    lampm = m.material([c * mix(0.34, 1.0, p.light) for c in GLOW], plain, lift=mix(-0.6, -0.1, p.light), contrast=3.0, glow=p.light > 0.35)
    gill = m.material([c * mix(0.4, 1.0, p.light) for c in GLOW], lambda q: np.where((q["sx"] + 90) % 2 < 1, -1.6, -0.4), contrast=1.5)
    hx, hy, hz = head[0], head[1] - 9, head[2] + mix(4, 11, r)
    for side in (-1, 1):
        lie = lambda a, b: tuple(mix(np.array(a, float), np.array(b, float), r))
        base = lie((side * 9, 4, z0 + 15), (hx + side * 8, hy, hz))
        a1, a2, a3 = lie((side * 20, 2, z0 + 17), (hx + side * 19, hy - 4, hz + 12)), lie((side * 31, 6, z0 + 13), (hx + side * 32, hy - 4, hz + 17)), lie((side * 41, 11, z0 + 8), (hx + side * 41, hy + 1, hz + 28))
        m.tube([(*base, 3.4), (*a1, 3.0), (*a2, 2.4), (*a3, 1.1)], bark)
        b1, b2 = lie((side * 24, -8, z0 + 17), (hx + side * 17, hy - 6, hz + 26)), lie((side * 29, -16, z0 + 13), (hx + side * 21, hy - 4, hz + 37))
        m.tube([(*a1, 2.4), (*b1, 1.9), (*b2, 0.9)], bark)
        c1 = lie((side * 36, 0, z0 + 13), (hx + side * 33, hy - 8, hz + 29))
        m.tube([(*a2, 1.9), (*c1, 0.9)], bark)
        glow_lump(m, *b2, 6.4, (stem, lampm, gill), 5)
        glow_lump(m, *a3, 5.4, (stem, lampm, gill), 4)
        glow_lump(m, *c1, 4.2, (stem, lampm, gill), 4)
        for (q, n) in ((a2, 7), (a1, 9)):                                   # moss hanging from them
            m.tube([(q[0], q[1] + 1.5, q[2] - 1, 1.3), (q[0] + side * 0.6, q[1] + 2, max(0, q[2] - n * mix(0.3, 1, r)), 0.7)], skirt)
    # ---- her arms, from the shoulder over the elbow to a hand with four fingers of root ----
    back = m.material(FUR, plain, lift=0.2)
    for n, (hand, side) in enumerate(((p.left, -1), (p.right, 1))):
        if hand is None: continue
        X, Y, Z = hand
        sh = (side * 27 + p.sway * 0.5, 8, z0 + 24)
        el = ((sh[0] + X) / 2 + side * 10, (sh[1] + Y) / 2 - 4, max(sh[2], Z) + 14)
        wr = (X - side * 1, Y - 7, Z + 9)
        path = m.tube([(*sh, 7.5), (*el, 6.2), ((el[0] + wr[0]) / 2 + side * 1.5, (el[1] + wr[1]) / 2, (el[2] + wr[2]) / 2 + 3, 5.4), (*wr, 4.8)], bark)
        for k in (0.25, 0.5):
            q = path[int(len(path) * k)]
            m.ellipsoid(q[0], q[1] - 1, q[2] + 3.4, 6.0, 5.4, 4.4, back)
        if p.cuffs[n] < 2:                                                  # the cuff: a heavy ring cut of the pale stone, signs round it
            R = 7.6
            around = lambda q, wx=wr[0], wy=wr[1]: np.arctan2(q["y"] - wy, q["x"] - wx) / np.pi
            sign = lambda q, wz=wr[2]: np.where(q["side"], np.where((np.abs((around(q) * 5) % 1 - 0.5) < 0.16) & (np.abs(q["z"] - wz - 3.6) < 1.6), -2.6, 0), 0)
            rent = lambda q: np.where(np.abs((around(q) * 2.5 + q["z"] * 0.05) % 1 - 0.5) < 0.05, -4, 0) + np.where(np.abs(around(q) * 3 - 1.6 - q["z"] * 0.12) < 0.10, -4, 0)
            stone_ = m.material(PALE, mixed(sign, rent) if p.cuffs[n] else sign, lift=0.2, contrast=3.0)
            m.solid(cut(drum(wr[0], wr[1], wr[2], wr[2] + 7, R), drum(wr[0], wr[1], wr[2] - 1, wr[2] + 9, 4.6)), stone_, wr[2] + 7, foot=max(0, wr[2]))
        m.ellipsoid(X, Y - 2, Z + 5.5, 8.6, 7.6, 5.0, bark)
        m.ellipsoid(X, Y - 4, Z + 8.6, 6.4, 5.4, 3.0, back)
        dig = p.grip * 3
        for k, (fx, fy) in enumerate([(-9.5, 3), (-3.6, 7.5), (3.6, 7.5), (9.5, 3)]):
            m.tube([(X + fx * 0.6, Y + fy * 0.4, Z + 5.4, 2.9), (X + fx * 0.98, Y + fy * 0.9, Z + 5.4 - dig * 0.4, 2.6), (X + fx * 1.22, Y + fy * 1.35, max(0, Z + 1 - dig), 1.5)], bark)
        m.tube([(X - side * 6, Y - 3, Z + 5, 2.7), (X - side * 11.5, Y + 1, Z + 4.4, 2.3), (X - side * 13.5, Y + 4.5, max(0, Z + 0.6), 1.4)], bark)
    s, g = m.paint(MOSS, edges=True)
    s.space = []
    under = (m.mat >= 0) & (m.z < 0.2)                                      # what is under the ground is not seen
    s.on[under] = False; g.on[under] = False
    furs = (m.mat >= 1) & (m.mat <= len(lumps))
    if p.sink < 0.6:
        low = {}
        for Y, X in zip(*np.nonzero(furs)): low[X] = max(low.get(X, -1), Y)
        for X, Y in low.items():
            k = 2 + int(noise(X, 3, 5, 21) * 5 + h(X, 3, 22) * 2.4)
            for q in range(k): s.put(X - origin[0], Y - origin[1] - 1 + q, FUR[(3 if h(X, 5, 23) > 0.55 else 2) if q < k - 2 else 1 if q < k - 1 else 0])
        edge = sorted(low)
        for i, X in enumerate(edge[3::9]):                                  # ferns out of her sides
            side = -1 if X < origin[0] else 1
            if abs(X - origin[0]) < 24: continue
            ys = [Y for Y in range(size[1]) if furs[Y, X]]
            fern(s, X - origin[0], ys[0] + (ys[-1] - ys[0]) // (2 + i % 2) - origin[1], 8 + i % 4, side, [FUR[1], FUR[2], FUR[3], FUR[4], FUR[5], FUR[6], FUR[6]])
    # ---- flowers, by their own places on her ----
    n = int(8 + p.bloom * 46)
    spots = [(X, Y) for Y, X in zip(*np.nonzero(furs & (m.n[..., 2] > 0.15)))]
    if spots and p.sink < 0.5:
        for i in range(n):
            X, Y = spots[int(h(i, 7, 5) * len(spots))]
            x, y = X - origin[0], Y - origin[1]
            tone = [ramp("#c05a8c", "#ff9cc0", "#fff0f4"), ramp("#c8b8e8", "#ffffff", "#ffffff"), ramp("#d89a2c", "#ffd95a", "#fff8c8")][i % 3]
            for (dx, dy, t) in ((0, -1, 2), (-1, 0, 2), (1, 0, 1), (0, 1, 0)): s.put(x + dx, y + dy, tone[t])
            s.put(x, y, GOLD[3])
    # ---- her face ----
    if r > 0.12 and p.sink < 0.95:
        q = int(mix(46, mix(100, 78, p.bow), r) // 6 * 6)
        ms, mg = mask(p.stage, p.eyes if r > 0.7 else "off", q)
        fx, fy = int(round(head[0])), int(round((head[1] + 8) * 0.9 - head[2] + mix(2, mix(-1, 2, p.bow), r)))
        cut_ = int(round(origin[1] + (head[1] + 8) * 0.9 + 6))               # the ground at her face: what is lower is in it
        for Y, X in zip(*np.nonzero(ms.on)) if p.stage < 3 else ():          # its shade on her
            if p.stage == 2 and X > ms.ox + 2: continue
            if Y - ms.oy + fy + origin[1] > cut_: continue
            for (dx, dy) in ((1, 1), (2, 2), (0, 2)):
                u_, v_ = X - ms.ox + fx + dx, Y - ms.oy + fy + dy
                if s.get(u_, v_) is not None: s.put(u_, v_, FUR[0])
        for sheet, into in ((ms, s), (mg, g)):
            for Y, X in zip(*np.nonzero(sheet.on)):
                yy = Y - sheet.oy + fy
                if yy + origin[1] <= cut_: into.put(X - sheet.ox + fx, yy, sheet.rgb[Y, X])
        for Y, X in zip(*np.nonzero(mg.on)):
            if Y - mg.oy + fy + origin[1] <= cut_: s.put(X - mg.ox + fx, Y - mg.oy + fy, mg.rgb[Y, X])
    return s, g


ASLEEP = dict(rise=0.0, eyes="off", light=0.8)
