# The other half of the forty fish (fish_forty.py has the first, the eyes and the colours): those that are not quite fish, the rare ones, and Grandfather. Each in one skin.

import math

import numpy as np

import fish_forty as F
from fish_forty import INK, WHITE, P, draw, fan, starry, tail
from oneskin import curve as K_curve
from oneskin import Body, Flat, Glider, Joined, Puffs, Round, bars, gill, region, scales, shine, spots, step, strewn
from sculpt import ramp

F.R.update(
    wine=ramp("341630 541f40 7a2f52 a24664 c86a78 e89a96 fad2c2"), abyss=ramp("2a1530 42203e 5c2f4e 7a4460 9c627a c08a98 e6c0c0"), spark=ramp("1c7a74 30a892 5cd6b4 96f4d2 ccfee6 f2fff8 ffffff"), violetdusk=ramp("3c2a64 5a3e88 7e58a8 a478c4 c89edc e6c8ee faeefa"), rose=ramp("7c2a56 a43e66 cc5c76 ec828a fcb0a4 fed8c6 fff2e6"),
    clay=ramp("4c3a30 6a5240 8c7054 ae9070 cbb08c e4cfac f8ecd4"), wave=ramp("28508c 3a70b2 5694d4 7ebaec aedafa d8f0fe f8feff"), bee=ramp("9a5a1c c8821e f0ae30 fcd050 ffe67c fff5b4 fffde4"), fuzz=ramp("3a2a2c 503a3c 6a4e4e 886a66 aa8c84 ccb4a8 eee0d4"),
    glass=ramp("7c98c4 9eb8dc c0d6ee dcebf8 f0f8fe ffffff ffffff"), puff=ramp("7a5424 a47a2e cea040 ecc258 fadc82 fff0b4 fffce0"), jelly=ramp("5c3a94 7e54b4 a478d0 c69ee6 e0c2f4 f3e2fc fffaff"), inner=ramp("b05094 d678b0 f29cc6 ffc4dc ffe0ec fff2f8 ffffff"),
    axo=ramp("a8566e cc7a8c ea9ca6 fabec0 ffd8d4 ffeae4 fff8f4"), frill=ramp("7c2450 a83a62 d05878 ee7e92 fca6a8 fecccc fff0ec"), coralf=ramp("8c2c38 b84642 e06650 f88c68 feb48a ffd8b4 fff2e0"), sunny=ramp("9c6018 c88a22 f0b83a fcd85c ffec8c fff8c0 fffee8"), leaf=ramp("1c5a4a 2a7e5c 46a470 72c68a a4e0a4 d0f2c4 f2fee8"), azure=ramp("1c4c8c 2c6eb4 4896d8 74bcf0 a8dcfc d6f2fe f6feff"),
    murk=ramp("382a38 4e3c4c 685264 866e7e a68e9a c8b4ba ece0e2"), wood=ramp("4e3228 744a34 9c6a42 c08c56 dcb078 f0d4a2 fdf2d4"), lure=ramp("228468 36b088 64d8a4 9cf2c4 d0fcdf f2fff6 ffffff"), ghost=ramp("6c88bc 90aeda b6d0ee d6e6f8 ecf5fd fafdff ffffff"), spirit=ramp("4a6cb0 6c92d0 96b8e8 c0d8f6 e0eefc f6fbff ffffff"),
    emerald=ramp("164a40 226c50 369062 5cb47c 8ed29a c0ecbe ecfce4"), clover=ramp("2c6430 409040 62b84c 92d85e c2f07c e4fcac fafee4"),
)


def blind_cray(s):
    b = Body(s, [(5.4, 0.8), (2.6, 1.6), (-0.6, 1.7), (-3.6, 0.6), (-5.4, -1.8)], [(0, 0.35), (0.06, 1.0), (0.20, 1.8), (0.42, 2.0), (0.70, 1.55), (0.90, 1.2), (1, 1.0)], [(0, 0.35), (0.06, 0.9), (0.20, 1.7), (0.42, 1.9), (0.70, 1.4), (0.90, 1.05), (1, 0.9)], 1.0)
    for x, z, k in ((2.4, 0.2, 0), (0.9, 0.1, 1), (-0.6, 0.1, 2), (-2.1, -0.1, 3)): s.tube([(x, z), (x + 0.9, z - 2.0), (x + 0.1 - 0.25 * k, z - 4.6)], 0.46, 0.20, "pale", "ribbon", tone=0.2 - 0.25 * k, fade=(0.2, 1.0), rings=3)
    def claw(x, z, way, big, tone, shadow=0.0):                                                                    # two fingers, the lower one the smaller, open
        q = math.radians(way); f, n = np.array((math.cos(q), math.sin(q))), np.array((-math.sin(q), math.cos(q))); at = lambda a, b: tuple(np.array((x, z)) + big * (a * f + b * n))
        low = Flat(s, [at(0.4, -0.4), at(1.4, -1.1), at(2.7, -1.0), at(3.3, -0.3), at(2.1, -0.3), at(1.2, 0.0)], 0.7 * big, 0.8 * big); s.body(low, "ribbon", None, tone=tone - 0.5, gloss=0.3, shadow=shadow)
        high = Flat(s, [at(-0.5, 0.0), at(0.1, 1.1), at(1.5, 1.5), at(3.0, 1.0), at(3.7, 0.1), at(2.5, 0.35), at(1.3, 0.2), at(0.6, -0.6)], 0.9 * big, 1.1 * big); s.body(high, "ribbon", None, tone=tone, gloss=0.6)
    s.tube([(3.8, 0.9), (5.2, 0.6), (5.6, 1.6)], 0.46, 0.44, "pale", "ribbon", tone=-0.4); claw(5.6, 1.9, 62, 0.62, -0.3)
    end = P(b, 1.0, 0.0); fan(s, end - b.way[-1] * 0.8, 236, 118, [(0, 2.6), (0.2, 3.1), (0.5, 3.4), (0.8, 3.1), (1, 2.6)], "pale", "ribbon", 1.8, 5, web=0.22, fade=(0.0, 0.9), deep=1.2)
    s.tube([(4.6, 1.9), (4.9, 5.6), (1.6, 7.6)], 0.26, 0.17, "pale", "ribbon", fade=(0.0, 0.4)); s.tube([(4.9, 1.7), (6.6, 5.2), (5.0, 7.7)], 0.26, 0.17, "pale", "ribbon", fade=(0.0, 0.4))
    s.body(b, "pale", None, marks=(bars((0.50, 0.62, 0.74, 0.86), 0.016, low=-1.0, dt=-1.5, taper=0.0, bend=0.02), bars((0.46, 0.58, 0.70, 0.82, 0.94), 0.016, low=-1.0, dt=0.7, taper=0.0, bend=0.02), gill(0.34, 0.03, -0.9, 0.95, -1.2), shine(0.45, (0.14, 0.30), 0.9)), shade=lambda q: -1.0 * step(0.1, -0.95, q.v))
    s.tube([(3.2, 0.4), (4.0, -1.8), (4.7, -2.3)], 0.62, 0.58, "pale", "ribbon", tone=0.4, shadow=0.8); claw(4.9, -2.5, -14, 0.84, 0.4, 0.8)
    if s.fine: s.after.append(lambda out: draw(out, s, 4.6, 1.75, ("d",), {"d": (170, 108, 120)}))
    return []


def puddle_jumper(s):
    trunk = Body(s, [(5.6, 0.6), (2.6, 0.4), (-1.4, -0.7), (-5.0, -2.2)], [(0, 1.0), (0.08, 2.0), (0.22, 2.5), (0.45, 2.1), (0.75, 1.2), (1, 0.75)], [(0, 1.2), (0.08, 2.1), (0.22, 2.4), (0.45, 1.9), (0.75, 1.1), (1, 0.7)], 1.0); brow = Body(s, [(5.0, 2.8), (3.8, 3.0)], [(0, 1.1), (1, 1.2)], [(0, 1.2), (1, 1.3)], 1.1)
    tail(s, trunk, 204, 84, [(0, 2.8), (0.5, 3.3), (1, 2.8)], "clay", "wave", rays=6, web=0.08, fade=(0.0, 0.6)); s.fin(*s.along(trunk, 0.34, 0.72, [(0, 2.6), (0.2, 4.2), (0.6, 3.8), (1, 1.2)], lean=[(0, 0.0), (1, 0.9)]), "clay", "wave", rays=8, web=0.16, fade=(0.0, 0.35), tone=0.2, lit=lambda w, r: np.where((np.abs(np.mod(w * 8, 1) - 0.5) < 0.24) & (np.abs(r - 0.62) < 0.10), 1.6, 0))
    s.tube([(1.0, -1.0), (0.2, -3.2), (1.6, -4.6)], 0.80, 0.55, "clay", tone=-0.7); b = Joined(s, [trunk, brow], 1.8, 0.35); s.body(b, "clay", "cream", line=-0.40, soft=0.5, marks=(strewn(6, 0.34, -1.1, None, 2, (0.30, 0.92), (0.05, 0.75), 1.4),))
    s.tube([(2.6, -0.8), (1.9, -3.2), (3.6, -5.0)], 0.95, 0.62, "clay", tone=0.7, shadow=0.8); fan(s, (3.3, -4.8), 338, 96, [(0, 2.1), (0.5, 2.5), (1, 1.9)], "clay", "wave", 0.7, 4, web=0.14, fade=(0.0, 0.5), tone=0.9)
    return [dict(x=4.6, z=3.0)]


def bumblefish(s):
    b = Body(s, [(5.9, -0.7), (2.6, -0.3), (-0.8, -0.3), (-4.2, -0.4)], [(0, 1.0), (0.06, 2.5), (0.20, 4.0), (0.42, 4.7), (0.66, 3.9), (0.88, 1.8), (1, 1.0)], [(0, 1.0), (0.06, 2.3), (0.20, 3.6), (0.42, 4.1), (0.66, 3.4), (0.88, 1.7), (1, 0.95)], 0.72)
    fan(s, (-0.2, 3.4), 128, 56, [(0, 3.6), (0.5, 4.6), (1, 3.4)], "glass", "glass", 0.9, 4, web=0.03, tone=0.7, deep=1.4); fan(s, (1.2, 3.6), 76, 54, [(0, 3.2), (0.5, 4.4), (1, 3.4)], "glass", "glass", 0.9, 4, web=0.03, tone=1.1, deep=1.4)
    tail(s, b, 180, 84, [(0, 2.9), (0.5, 3.1), (1, 2.9)], "fuzz", "fuzz", rays=6, web=0.16, tone=0.6); s.tube([(4.4, 2.6), (5.0, 4.6), (6.4, 5.2)], 0.28, 0.22, "fuzz", tone=0.6); s.lay((q := Puffs(s, [(6.7, 5.2, 0.62)])).on, s.light(q.y) + 0.6, "fuzz")
    s.body(b, "bee", None, marks=(bars((0.43, 0.64, 0.84), 0.062, low=-1.0, dt=-0.8, stuff="fuzz", taper=0.0, bend=0.05), shine(0.55, (0.24, 0.35, 0.51, 0.57), 0.9)), shade=lambda q: -0.6 * step(-0.2, -0.95, q.v)); fan(s, P(b, 0.40, -0.40), 204, 60, [(0, 1.7), (0.4, 2.6), (1, 1.3)], "glass", "glass", 0.8, 3, shadow=1.0, tone=0.8)
    s.patch(3.2, -1.3, 0.85, 0.55, "rosy", 0.3)
    return [dict(x=4.0, z=0.7, size=6)]


def sulker(s):
    at = [math.radians(q) for q in (22, 48, 73, 98, 123, 148, 212, 236, 260, 285, 310, 335)]; ball = lambda a: 5.0 + 0.0 * a + sum(1.75 * np.exp(-(np.abs(np.mod(a - q + math.pi, 2 * math.pi) - math.pi) / 0.085) ** 1.2) for q in at); fan(s, (-4.3, -0.3), 180, 66, [(0, 3.0), (0.5, 3.1), (1, 3.0)], "puff", "tan", 1.2, 6, web=0.12); s.fin([(-2.4, 4.1), (0.0, 4.9)], [(-3.4, 6.2), (-1.0, 6.6)], "puff", "tan", rays=4, web=0.12)
    b = Round(s, 0.6, -0.2, ball, 0.70, 2.0); s.body(b, "puff", None, marks=(region(lambda u, v: s.z < -1.5 - 0.10 * (s.x - 2), 0.9, "cream"),), shade=lambda q: -1.0 * step(-1.5, -5.4, s.z), gloss=0.8)
    for x, z, r in ((-1.4, 2.4, 0.75), (0.9, 3.5, 0.55), (-2.8, 0.4, 0.55)): s.patch(x, z, r, r * 0.8, "clay", -0.4)
    for x, z in ((-0.6, 2.1), (-1.8, -0.3), (0.9, -2.6), (-1.4, -3.0), (2.4, -3.4)):
        if s.fine: s.stroke([(x, z), (x + 0.1, z + 0.75)], 0.40, None, 1.5); s.stroke([(x + 0.35, z - 0.1), (x + 0.45, z + 0.5)], 0.36, None, -1.3)
    fan(s, (0.6, -0.7), 206, 62, [(0, 1.7), (0.4, 2.5), (1, 1.3)], "puff", "tan", 0.8, 4, shadow=0.9, tone=0.9)
    return [dict(x=3.7, z=1.3, size=6, lid="stern")]


def lantern_jelly(s):
    """A lamp that drifts: a bell one can nearly see through, a glow in it, frills under it, and long threads that trail after with a light at the end of each."""
    trail = lambda x, far: [(x, 2.0), (x + 0.12, 0.2), (x - 0.32, -2.2), (x - 0.42, -4.4), (x - 1.25, far)]
    for x, far, k in ((-4.5, -6.6, -0.4), (4.5, -6.9, -0.5), (-3.1, -7.5, 0.1), (3.3, -7.6, 0.0)): s.tube(trail(x, far), 0.34 if s.fine else 0.55, 0.20 if s.fine else 0.45, "jelly", "inner", tone=0.7 + k, fade=(0.05, 0.7)); s.lay((q := Puffs(s, [(*trail(x, far)[-1], 0.44)])).on, np.full(s.x.shape, 3.2), "glow")
    for x, far, k in ((-1.55, -4.3, -0.2), (1.85, -4.6, -0.3), (0.15, -6.2, 0.4)):                                   # frills: ribbons whose edges run to and fro
        line = K_curve([(x, 2.2), (x + 0.1, 0.0), (x - 0.40, -2.2), (x - 0.75, far)], 200); w = np.linspace(0, 1, 200); d = np.gradient(line, axis=0); d /= np.linalg.norm(d, axis=1, keepdims=True); n = np.stack([-d[:, 1], d[:, 0]], 1); wide = 0.88 * (1 - 0.62 * w ** 1.5); wave = 0.34 * np.sin(2 * math.pi * 2.5 * w + x)
        s.fin(line - n * (wide + wave)[:, None], line + n * (wide - wave)[:, None], "inner", "inner", rays=0, tone=k, rise=0.0, tip=0.0, lit=lambda a, r: 1.5 * (r < 0.24) - 0.5 * (r > 0.62) - 0.6 * a)
    dome = Flat(s, [(-5.2, 2.2), (-5.5, 3.9), (-4.2, 6.3), (-1.8, 7.35), (0.0, 7.65 if s.fine else 7.3), (1.8, 7.35), (4.2, 6.3), (5.5, 3.9), (5.2, 2.2), (0.0, 1.5)], 3.4, 4.8, 0.4); hem = Puffs(s, [(x, 1.95 + 0.022 * x * x, 1.05) for x in (-4.4, -2.65, -0.9, 0.9, 2.65, 4.4)], 2.6); b = Joined(s, [dome, hem], 2.0, 0.0); warm = np.exp(-(((s.x - 0.1) / 2.6) ** 2 + ((s.z - 5.2) / 1.9) ** 2)); rib = np.zeros(s.x.shape, bool)
    for k in (-0.80, -0.36, 0.36, 0.80): rib |= (np.abs(s.x - 5.2 * k * np.sqrt(np.clip(1 - ((s.z - 2.4) / 5.4) ** 2, 0, 1))) < 0.20) & (s.z > 5.2) & (s.z < 7.2)
    t = s.light(b.y, 0.5) - 0.6 + 1.1 * warm + 0.8 * rib * s.fine - 0.8 * step(2.9, 2.5, s.z) + 2.0 * (b.on & ~np.roll(b.on, -int(0.5 / s.cell), 0)) * s.fine; s.lay(b.on, t, "jelly", "inner", 0.75 * step(0.20, 0.95, warm)); s.patch(-2.7, 6.35, 1.15, 0.45, "inner", 2.0); s.patch(-3.15, 3.55, 0.62, 0.36, "inner", -0.4); s.patch(3.35, 3.55, 0.62, 0.36, "inner", -0.4)

    def face(out):
        if s.fine: draw(out, s, -2.55, 5.0, ("lk         lk", "kk         kk", "kk         kk"), {"k": INK, "l": WHITE})
        else: draw(out, s, -1.9, 4.6, ("k  k", "k  k"), {"k": INK})
    s.after.append(face); return []


def pond_dragon(s):
    """It looks at us, as pleased as it always is: a wide face with three feathers to each side of it, and the rest of it trailing off behind."""
    def feather(x, z, way, long, tone, bend):
        q = math.radians(way); stem = K_curve([(x, z), (x + long * 0.55 * math.cos(q - bend), z + long * 0.55 * math.sin(q - bend)), (x + long * math.cos(q + 0.5 * bend), z + long * math.sin(q + 0.5 * bend))]); d = np.gradient(stem, axis=0); d /= np.linalg.norm(d, axis=1, keepdims=True); n = np.stack([-d[:, 1], d[:, 0]], 1); w = np.linspace(0, 1, len(stem)); wide = (0.30 + 0.95 * np.sin(np.pi * np.clip(0.10 + 0.78 * w, 0, 1))) * (0.72 + 0.28 * np.abs(np.sin(np.pi * 3.5 * w)))
        s.fin(stem - n * wide[:, None] + d * wide[:, None] * 0.7, stem + n * wide[:, None] + d * wide[:, None] * 0.7, "berry", "berry", rays=0, tone=tone, rise=0.0, zones=[(0.0, "berry"), (0.55, "berry"), (1.0, "frill")], lit=lambda a, r: 0.9 * a - 0.9 * (np.mod(a * 3.5 + 0.5, 1.0) < 0.26) * (np.abs(r - 0.5) > 0.16)); s.tube([tuple(stem[0]), tuple(stem[70]), tuple(stem[-14])], 0.40, 0.18, "axo", "frill", tone=tone + 0.9, fade=(0.0, 0.9))
    trunk = Body(s, [(1.2, -0.8), (-0.8, -2.4), (-2.8, -3.2), (-4.8, -3.1), (-6.4, -1.9), (-7.3, 0.6)], [(0, 2.2), (0.20, 1.9), (0.36, 1.25), (0.55, 0.68), (0.80, 0.34), (1, 0.04)], [(0, 2.2), (0.20, 1.9), (0.36, 1.25), (0.55, 0.66), (0.80, 0.32), (1, 0.04)], 1.0); leaf = [(0, 0.05), (0.18, 0.75), (0.40, 1.15), (0.62, 0.85), (0.84, 0.34), (1, 0.0)]
    for side, u, k in ((1, 0.30, 0.3), (-1, 0.36, -0.1)): s.fin(*s.along(trunk, u, 1.0, leaf, side=side, lean=0.30, sink=0.25), "frill", "frill", rays=9, web=0.0, tone=k, deep=0.9, tip=1.0, rise=0.9)
    s.tube([(-2.4, -3.4), (-3.2, -5.0), (-2.4, -6.3)], 0.72, 0.44, "axo", tone=-0.4); toes(s, (-2.4, -6.3), -58, -0.2); s.body(trunk, "axo", None, tone=-0.2, shade=lambda q: -0.7 * step(-0.1, -0.95, q.v), gloss=0.6)
    s.tube([(0.5, -2.6), (-0.1, -4.6), (0.9, -6.0)], 0.82, 0.50, "axo", tone=0.3, shadow=0.6); toes(s, (0.9, -6.0), -52, 0.4); s.tube([(3.2, -1.8), (4.8, -3.0), (6.0, -2.3)], 0.80, 0.48, "axo", tone=0.2); toes(s, (6.0, -2.3), 38, 0.5)
    for way, tone, bend in ((170, -0.4, -0.25), (142, 0.0, -0.22), (114, 0.4, -0.18), (10, -0.4, 0.25), (38, 0.0, 0.22), (66, 0.4, 0.18)): q = math.radians(way); feather(1.4 + 3.3 * math.cos(q), 1.6 + 2.5 * math.sin(q), way, 3.7 if way > 90 else 3.1, tone, bend)
    face = Round(s, 1.4, 1.2, lambda a: 4.0 * 3.0 / (np.abs(3.0 * np.cos(a)) ** 2.4 + np.abs(4.0 * np.sin(a)) ** 2.4) ** (1 / 2.4), 0.72, 2.4); s.body(face, "axo", None, tone=0.3, gloss=0.8, shadow=0.7, shade=lambda q: -0.6 * step(-0.5, -2.1, s.z)); s.patch(-1.2, 0.15, 0.85, 0.52, "frill", 1.2); s.patch(4.0, 0.15, 0.85, 0.52, "frill", 1.2)
    if s.fine:
        for x, z in ((0.6, 3.4), (1.7, 3.7), (2.6, 3.2)): s.patch(x, z, 0.27, 0.24, "frill", 0.9)

    def look(out):
        filled(out, s)
        if s.fine: draw(out, s, -1.35, 2.25, ("lk           lk", "kk           kk", "kk           kk", "    d     d    ", "     ddddd     "), {"k": INK, "l": WHITE, "d": (168, 74, 96)})
        else: draw(out, s, -0.25, 1.6, ("k   k", "k   k"), {"k": INK})
    s.after.append(look); return []


def filled(out, s, most=3):
    """Fills the small holes there are between two parts of one thing, which would read as dark spots on it: each with the darker of what lies about it."""
    seen = set()
    for r in range(s.n):
        for c in range(s.n):
            if (r, c) in out or (r, c) in seen: continue
            hole, todo, closed = [], [(r, c)], True; seen.add((r, c))
            while todo:
                a, b = todo.pop(); hole.append((a, b))
                for i, k in ((a + 1, b), (a - 1, b), (a, b + 1), (a, b - 1)):
                    if not (0 <= i < s.n and 0 <= k < s.n): closed = False
                    elif (i, k) not in out and (i, k) not in seen: seen.add((i, k)); todo.append((i, k))
            if closed and len(hole) <= most:
                for a, b in hole: near = [out[q] for q in ((a + 1, b), (a - 1, b), (a, b + 1), (a, b - 1)) if q in out] or [out[q] for q in out if abs(q[0] - a) + abs(q[1] - b) <= 2]; out[(a, b)] = min(near, key=sum)


def toes(s, at, way, tone):
    """Three small toes, spread."""
    if s.fine:
        for a in (-46, 0, 46): g = math.radians(way + a); s.tube([at, (at[0] + 0.95 * math.cos(g), at[1] + 0.95 * math.sin(g))], 0.24, 0.20, "axo", "frill", tone=tone + 0.6, fade=(0.3, 1.2))


def parrotfin(s):
    b = Body(s, [(6.9, -0.3), (3.6, 0.0), (0.0, 0.1), (-4.1, 0.0)], [(0, 0.7), (0.05, 1.8), (0.16, 3.0), (0.38, 3.9), (0.64, 3.0), (0.86, 1.4), (1, 0.95)], [(0, 0.7), (0.05, 1.6), (0.17, 2.7), (0.42, 3.4), (0.66, 2.6), (0.87, 1.25), (1, 0.9)], 0.85)
    s.fin(*s.along(b, 0.26, 0.82, [(0, 0.8), (0.2, 2.0), (0.7, 1.9), (1, 0.9)], lean=[(0, 0.3), (1, 1.1)]), "coralf", "azure", rays=9, web=0.08, fade=(0.1, 0.9)); s.fin(*s.along(b, 0.52, 0.84, [(0, 0.8), (0.4, 1.8), (1, 0.8)], side=-1, lean=0.9, sink=0.7), "leaf", "azure", rays=5, web=0.08); tail(s, b, 180, 100, [(0, 5.0), (0.25, 3.6), (0.5, 2.4), (0.75, 3.6), (1, 5.0)], "azure", "azure", rays=8, web=0.05, tone=0.2)
    s.body(b, "coralf", None, zones=[(0.0, "coralf"), (0.30, "coralf"), (0.50, "sunny"), (0.70, "leaf"), (0.92, "azure"), (1.0, "azure")], marks=(scales(6, -0.7, (0.34, 0.92), (-0.70, 0.80), 1.4), gill(0.285), region(lambda u, v: u < 0.075 + 0.02 * v, 0.5, "sunny"), shine(0.55, (0.34, 0.50, 0.56, 0.68), 0.8)), shade=lambda q: -0.6 * step(-0.2, -0.95, q.v))
    s.patch(3.9, 0.55, 1.75, 1.35, "cream", 0.4); fan(s, P(b, 0.37, -0.30), 206, 58, [(0, 1.9), (0.4, 3.0), (1, 1.4)], "sunny", "azure", 0.9, 4, shadow=0.9, tone=0.7, fade=(0.1, 0.9))
    return [dict(x=4.2, z=0.8)]


def other_angler(s):
    """It fishes too: a rod grows from its brow, and what hangs on the line shines on its own face."""
    b = Body(s, [(6.2, -1.1), (2.6, -0.7), (-0.8, -0.3), (-4.8, 0.5)], [(0, 0.3), (0.015, 1.5), (0.05, 2.6), (0.11, 3.5), (0.22, 4.25), (0.38, 4.4), (0.60, 3.2), (0.84, 1.3), (1, 0.85)], [(0, 0.3), (0.015, 1.5), (0.05, 2.6), (0.11, 3.5), (0.22, 4.1), (0.38, 4.1), (0.60, 2.9), (0.84, 1.2), (1, 0.8)], 0.80, 2.0)
    how = dict(spiny=True, web=0.24, fade=(0.1, 1.1)); w = np.linspace(0, 1, 60)

    def lit(root, edge, many, tone=0.0, shine_=True, **kw):
        s.fin(root, edge, "wine", "rose", rays=many, tone=tone, **how, **kw)
        if shine_: lights(s, root, edge, many)
    lit(*s.along(b, 0.50, 0.82, [(0, 1.2), (0.3, 2.8), (0.7, 2.2), (1, 1.0)], lean=0.8), 5, -0.3); end = P(b, 1.0, 0.0) - b.way[-1] * 0.5; q = np.radians(172 + 92 * (w - 0.5)); lit(end + np.stack([0 * w, (w - 0.5) * 1.5], 1), end + np.stack([np.cos(q[::-1]), np.sin(q[::-1])], 1) * (3.5 + 0.3 * np.cos(2 * math.pi * w))[:, None], 6, -0.3)
    lit(*s.along(b, 0.56, 0.82, [(0, 1.2), (0.4, 2.5), (1, 1.0)], side=-1, lean=0.9, sink=0.7), 4, -0.5, False); s.tube([(0.9, 2.9), (1.3, 5.4), (2.8, 7.2), (6.3, 7.1)], 0.66, 0.30, "wine", "wood", tone=0.8, fade=(0.10, 0.26))
    s.body(b, "wine", "rose", line=[(0, -0.66), (0.3, -0.70), (1, -0.55)], soft=0.5, lift=0.5, tone=-0.9, marks=(gill(0.35, 0.05), shine(0.50, (0.38, 0.50, 0.56, 0.68), 0.9), spots(((0.47, 0.02, 0.34), (0.58, 0.08, 0.32), (0.69, 0.12, 0.29), (0.79, 0.14, 0.26), (0.89, 0.14, 0.23)), 2.4, "spark"), strewn(5, 0.40, -0.9, None, 9, (0.44, 0.88), (0.30, 0.80), 1.8)))
    base = P(b, 0.46, -0.30); q = np.radians(212 + 74 * (w - 0.5)); lit(base + np.stack([(w - 0.5) * 0.9, (0.5 - w) * 0.9], 1), base + np.stack([np.cos(q), np.sin(q)], 1) * (2.5 + 1.2 * np.sin(math.pi * np.clip(w * 0.9 + 0.05, 0, 1)))[:, None], 5, 0.4, shadow=1.0)
    s.tube([(6.3, 7.0), (6.7, 5.4)], 0.17, 0.17, "silver", tone=0.8); s.lay((q := Puffs(s, [(6.75, 3.9, 1.25)])).on, s.light(q.y, 0.6) + 1.3, "spark"); s.patch(6.75, 5.15, 0.55, 0.34, "gold", 0.8)
    s.after.append(lambda out: lit_by(out, s, 6.75, 3.9, "spark", 6.6, 3.55)); return [dict(x=3.5, z=0.45, size=7 if s.fine else 6)]


def lights(s, root, edge, many):
    """A small light just inside the end of each of a fin's bones."""
    if s.fine:
        for k in range(many + 1): i = int(round(k * (len(edge) - 1) / many)); x, z = np.asarray(root)[i] * 0.10 + np.asarray(edge)[i] * 0.90; s.patch(x, z, 0.30, 0.30, "spark", 1.2)


def lit_by(out, s, x, z, stuff, reach, under):
    """What a small lamp does to the skin that is turned to it (what is lower than `under`): a bright line along its edge, paler the farther off, and a breath of the same colour just inside."""
    r0, c0 = s.pixel(x, z); far = reach / s.px; me = 1.9 / s.px; own = dict(out); tones = F.R[stuff]
    for (r, c), t in own.items():
        dy, dx = r0 - r, c0 - c; d = math.hypot(dy, dx)
        if d >= far or d <= me or t in (INK, WHITE) or r < s.pixel(0, under)[0]: continue
        a, b = (0 if abs(dy) < 0.38 * d else int(math.copysign(1, dy))), (0 if abs(dx) < 0.38 * d else int(math.copysign(1, dx))); k = d / far
        if (r + a, c + b) not in own:
            if k > 0.74: continue
            tone = tones[4 if k < 0.55 else 3 if k < 0.80 else 2]; out[(r, c)] = tuple(int(v) for v in tone)
        elif (r + 2 * a, c + 2 * b) not in own and k < 0.75: tone = tones[2]; out[(r, c)] = tuple(int(0.62 * v + 0.38 * q) for v, q in zip(t, tone))


def ghost_koi(s):
    b = Body(s, [(7.2, -0.6), (3.8, -0.1), (0.2, 0.2), (-3.0, 0.1)], [(0, 0.5), (0.05, 1.3), (0.17, 2.1), (0.40, 2.8), (0.66, 2.0), (0.88, 1.0), (1, 0.7)], [(0, 0.5), (0.05, 1.2), (0.18, 2.0), (0.42, 2.5), (0.66, 1.8), (0.88, 0.9), (1, 0.65)], 0.95)
    s.fin(*s.along(b, 0.30, 0.72, [(0, 1.4), (0.2, 3.2), (0.6, 3.0), (1, 1.6)], lean=[(0, 0.4), (1, 1.5)]), "ghost", "spirit", rays=7, web=0.08, tone=0.4, fade=(0, 1.2)); tail(s, b, 180, 128, [(0, 5.4), (0.2, 4.9), (0.5, 2.5), (0.8, 4.9), (1, 5.4)], "ghost", "spirit", rays=11, web=0.05, tone=0.3, fade=(0, 1.2)); s.fin(*s.along(b, 0.60, 0.84, [(0, 1.0), (0.4, 2.9), (1, 1.0)], side=-1, lean=1.1, sink=0.6), "ghost", "spirit", rays=4, web=0.06, tone=0.3, fade=(0, 1.2))
    s.tube([(6.7, -1.3), (7.6, -2.3), (7.0, -3.6)], 0.24, 0.12, "ghost", tone=0.5); s.body(b, "ghost", None, tone=-0.2, marks=(spots(((0.38, 0.62, 1.05), (0.46, 0.35, 0.75), (0.64, 0.50, 0.80), (0.84, 0.30, 0.50), (0.20, 0.75, 0.60)), -0.4, "spirit"), gill(0.26, dt=-1.1), shine(0.32, (0.30, 0.46, 0.52, 0.72), 0.8)), shade=lambda q: -0.8 * step(-0.1, -0.95, q.v))
    fan(s, P(b, 0.36, -0.40), 222, 58, [(0, 2.2), (0.4, 4.0), (1, 1.8)], "ghost", "spirit", 0.9, 5, shadow=0.8, tone=0.9, fade=(0, 1.2)); return [dict(x=5.0, z=0.65, white=(150, 204, 255))]


def clover_carp(s):
    b = Body(s, [(7.0, -0.8), (3.7, -0.1), (0.0, 0.2), (-3.9, 0.1)], [(0, 0.5), (0.05, 1.6), (0.16, 2.8), (0.38, 3.9), (0.63, 3.1), (0.86, 1.4), (1, 0.95)], [(0, 0.55), (0.05, 1.4), (0.18, 2.4), (0.42, 3.0), (0.66, 2.3), (0.87, 1.2), (1, 0.85)], 0.92)
    lobes = lambda n, h_: lambda w: h_ * (0.45 + 0.55 * np.abs(np.sin(math.pi * n * w)) ** 0.55); s.fin(*s.along(b, 0.26, 0.76, lobes(3, 3.0), lean=[(0, 0.2), (1, 0.8)]), "emerald", "clover", rays=6, web=0.0, tone=0.3); tail(s, b, 180, 116, lobes(3, 4.3), "emerald", "clover", rays=6, web=0.0, tone=0.3); s.fin(*s.along(b, 0.62, 0.84, lobes(1, 2.2), side=-1, lean=0.7, sink=0.7), "emerald", "clover", rays=3, web=0.0, tone=0.2)
    s.tube([(6.5, -1.7), (7.5, -2.7), (7.1, -4.1)], 0.28, 0.16, "gold", tone=0.6); s.body(b, "emerald", "gold", line=[(0, -0.28), (0.3, -0.42), (1, -0.45)], soft=0.45, marks=(gill(0.27), shine(0.62, (0.30, 0.42, 0.48, 0.60), 0.8)))
    if s.fine:
        lucky = lambda x, z: lambda out: draw(out, s, x, z, (" a a ", "aabaa", " bbb ", "aabaa", " a a "), {"a": (214, 246, 140), "b": (150, 216, 104)})
        for u, v in ((0.44, 0.52), (0.62, 0.22), (0.80, 0.55)): s.after.append(lucky(*(P(b, u, v) + np.array((-0.8, 0.8)))))
    fan(s, P(b, 0.37, -0.36), 208, 62, [(0, 1.9), (0.4, 2.9), (1, 1.4)], "emerald", "clover", 0.9, 4, shadow=0.9, tone=0.8); s.tube([(5.6, -1.9), (6.0, -3.2), (5.0, -4.2)], 0.28, 0.16, "gold", tone=0.9); return [dict(x=4.7, z=0.85)]


F.R.update(
    duke=ramp("1c2654 2a3a7c 3f58a6 5c7cc6 86a4de b6ccf0 e4effc"), cape=ramp("6c1430 981e38 c83446 ea585a fc8a78 febcaa ffe8dc"), silk=ramp("3e1c5c 5e2c7c 84409c ac5cb4 cf84c8 eab4dc fbe4f0"), veil=ramp("5c1844 88285c b83c6c de5c78 f68c8c fec0b0 fff0e2"),
    umbra=ramp("1c1c3e 2a2a5a 3a3a78 504e98 7270b6 a09ed4 d6d4f0"), rim=ramp("a8702c d49c3c f4c858 ffe48c fff4bc fffce4 ffffff"), dawn=ramp("842e64 b4486e de6c74 f69678 fdc08c ffe4b4 fffae6"), blaze=ramp("b24c22 de7630 f8a044 ffc868 ffe694 fff7cc ffffff"),
    cosmos=ramp("1a1c4c 282c6c 3c4492 5866b4 8292d2 b4c0ea e4eafa"), foam=ramp("6c80b8 90a4d2 b6c6e8 d6e2f6 edf4fc fcfeff ffffff"), first=ramp("22384e 32506a 48708a 6892a8 94b6c4 c4dade f0f6f4"), wish=ramp("d88a6c f2aa78 fecb8c ffe6a8 fff6cc fffdea ffffff"), blossom=ramp("b45a9c d880b4 f2a8c8 fdcadc ffe4ea fff6f6 ffffff"), skylight=ramp("5078c8 74a0e4 a0c8f6 cce6fd eaf6ff fbfeff ffffff"),
    old=ramp("2c3230 40483e 5a6250 787e66 9a9e82 c0c2a6 e6e6d2"), shell=ramp("8a5a5c b07c74 d4a290 eec8ac fbe4c8 fff5e4 ffffff"), clawed=ramp("8c2c30 b8443a de6844 f6905c fdba86 ffdcb8 fff4e4"), teal=ramp("1c5058 2a7278 409a98 68c0b2 9adcca caf0de f2fcf2"), mane=ramp("8a3466 b44c78 da6e8a f29aa4 fcc6c2 ffe4de fff8f4"),
)


def sword_duke(s):
    b = Body(s, [(3.8, 0.0), (1.0, 0.1), (-2.0, 0.2), (-5.9, 0.0)], [(0, 0.60), (0.06, 1.3), (0.18, 2.0), (0.38, 2.5), (0.62, 1.8), (0.86, 0.75), (1, 0.45)], [(0, 0.55), (0.06, 1.2), (0.18, 1.8), (0.40, 2.2), (0.64, 1.6), (0.86, 0.70), (1, 0.42)], 1.0)
    s.fin(*s.along(b, 0.22, 0.66, [(0, 3.6), (0.12, 6.4), (0.35, 4.0), (0.7, 1.6), (1, 0.6)], lean=[(0, 0.30), (0.2, 0.62), (1, 1.8)]), "cape", "cape", rays=7, web=0.05, tone=-0.2); s.fin(*s.along(b, 0.82, 0.90, [(0, 0.4), (0.4, 1.0), (1, 0.3)], lean=0.9), "duke", "duke", rays=0); tail(s, b, 180, 124, [(0, 6.0), (0.2, 3.0), (0.5, 1.5), (0.8, 3.0), (1, 5.8)], "duke", "duke", rays=7, web=0.03, tone=0.2)
    s.fin(*s.along(b, 0.62, 0.76, [(0, 1.0), (0.3, 2.5), (1, 0.4)], side=-1, lean=1.1, sink=0.6), "duke", "duke", rays=0, tone=0.2); s.tube([(3.0, 0.45), (5.4, 0.9), (7.95, 1.5)], 0.56, 0.21 if s.fine else 0.34, "duke", "silver", tone=0.8, fade=(0.0, 0.30))
    s.body(b, "duke", "silver", line=[(0, -0.10), (0.3, -0.15), (1, -0.10)], soft=0.18, lift=1.1, marks=(gill(0.28, 0.04), bars((0.41,), 0.024, low=-0.12, dt=0.6, stuff="gold", taper=0.0), shine(0.58, (0.30, 0.37, 0.50, 0.72), 0.8)), gloss=1.1)
    fan(s, P(b, 0.35, -0.34), 224, 32, [(0, 2.6), (0.4, 4.4), (1, 1.6)], "cape", "cape", 0.9, 3, shadow=0.9, tone=0.6); return [dict(x=2.3, z=0.75)]


def silkfin(s):
    b = Body(s, [(7.3, 0.6), (4.5, 0.8), (1.6, 0.6), (-1.4, 0.2)], [(0, 0.4), (0.06, 1.1), (0.20, 1.9), (0.42, 2.2), (0.70, 1.6), (0.90, 1.0), (1, 0.85)], [(0, 0.4), (0.06, 1.0), (0.20, 1.8), (0.42, 2.0), (0.70, 1.5), (0.90, 0.95), (1, 0.8)], 1.0)
    tail(s, b, 186, 108, [(0, 5.4), (0.2, 6.6), (0.5, 6.4), (0.8, 7.2), (1, 6.4)], "silk", "veil", rays=9, web=0.12, tone=-0.1, fade=(0.0, 0.8), deep=1.2, tip=0.9, bow=0.05); s.fin(*s.along(b, 0.34, 0.74, [(0, 1.8), (0.25, 5.4), (0.7, 5.6), (1, 2.6)], lean=[(0, 0.25), (1, 0.75)]), "silk", "veil", rays=6, web=0.12, fade=(0.0, 0.8), deep=1.2, tip=0.9, tone=0.2)
    s.fin(*s.along(b, 0.36, 0.80, [(0, 1.8), (0.3, 5.6), (0.7, 6.6), (1, 3.6)], side=-1, lean=[(0, 0.3), (1, 0.75)], sink=0.6), "silk", "veil", rays=7, web=0.12, fade=(0.0, 0.8), deep=1.2, tip=0.9, tone=-0.1); s.body(b, "silk", None, tone=0.3, marks=(gill(0.30), shine(0.40, (0.34, 0.52, 0.58, 0.80), 0.8)), shade=lambda q: -0.6 * step(-0.1, -0.95, q.v))
    fan(s, P(b, 0.38, -0.46), 246, 34, [(0, 2.4), (0.5, 4.8), (1, 2.0)], "silk", "veil", 0.8, 3, shadow=0.8, tone=1.1, fade=(0.0, 0.8)); return [dict(x=5.0, z=1.25)]


def black_moon(s):
    b = Round(s, 0.9, 0.0, lambda a: 5.7 + 0.0 * a, 0.42, 2.4)
    s.fin(*[np.stack([0.9 + r * np.cos(q := np.radians(np.linspace(62, 118, 60))) + dx * np.linspace(0.6, 1.0, 60), r * np.sin(q) + dz * np.linspace(0.8, 1, 60)], 1) for r, dx, dz in ((5.2, 0, 0), (5.6, -4.8, 2.1))], "umbra", "umbra", rays=5, web=0.04, tone=0.2); s.fin(*[np.stack([0.9 + r * np.cos(q := np.radians(np.linspace(298, 242, 60))) + dx * np.linspace(0.6, 1.0, 60), r * np.sin(q) + dz * np.linspace(0.8, 1, 60)], 1) for r, dx, dz in ((5.2, 0, 0), (5.6, -4.8, -2.1))], "umbra", "umbra", rays=5, web=0.04, tone=0.0)
    fan(s, (-4.0, 0.0), 180, 132, [(0, 6.4), (0.18, 4.3), (0.5, 1.8), (0.82, 4.3), (1, 6.4)], "umbra", "umbra", 1.8, 7, web=0.04, tone=0.3)
    s.body(b, "umbra", None, tone=-2.0, gloss=0.4); lit = b.on & ((s.x - 0.02) ** 2 + (s.z - 0.62) ** 2 > 5.62 ** 2); s.a[lit] = s.b[lit] = s.of("rim"); s.mix[lit] = 0; s.tone[lit] = 2.5 + 1.2 * np.clip(b.t[lit] - 0.8, 0, 0.2) * 5
    fan(s, (1.0, -1.1), 206, 60, [(0, 1.8), (0.4, 3.0), (1, 1.4)], "umbra", "umbra", 0.8, 4, shadow=0.6, tone=0.5); s.after.append(lambda out: starry(out, s, 5, 0.075, (-4.4, 5.0, -4.6, 5.0))); return [dict(x=3.9, z=1.0, size=6, white=(255, 236, 150), rim=(222, 164, 70))]


def dawnray(s):
    """The morning with wings: the sun on its back, and the colours of the sky about it out to the tips, feathered behind like a bird's."""
    lead = lambda up: [(6.4, 0.0), (5.8, 0.85 * up), (4.8, 1.6 * up), (3.8, 2.7 * up), (2.7, 4.3 * up), (1.0, 6.0 * up), (-1.4, 7.2 * up), (-4.2, 7.7 * up)]; trail = lambda up: [(-4.2, 7.7 * up), (-2.8, 6.2 * up), (-1.9, 4.7 * up), (-1.5, 3.2 * up), (-1.8, 1.9 * up), (-2.7, 0.8 * up), (-3.2, 0.0)]

    def half(up):
        a, q = K_curve(lead(up), 200), K_curve(trail(up), 200); w = np.linspace(0, 1, 200); way = np.gradient(q, axis=0); way /= np.linalg.norm(way, axis=1, keepdims=True); out_ = np.stack([way[:, 1], -way[:, 0]], 1) * (1 if up < 0 else -1); lobes = np.abs(np.sin(math.pi * 5.5 * w)) ** 0.6 * np.clip(w * 8, 0, 1) * np.clip((1 - w) * 5, 0, 1); return a, q + out_ * (1.15 * lobes)[:, None]
    a, q = half(1); c, d = half(-1); b = Glider(s, np.vstack([a, q, d[::-1], c[::-1]]), 1.5, 1.1, 1.2)
    for up, tone in ((1, 0.4), (-1, 0.1)):
        way = [(-2.6, 0.3), (-4.2, 1.3), (-5.8, 0.9), (-7.4, 2.1)] if up > 0 else [(-2.6, -0.3), (-4.0, -0.5), (-5.6, -1.8), (-7.4, -1.5)]; s.tube(way, 0.52, 0.24, "blaze", "rose", tone=tone + 0.5, fade=(0.1, 0.9))
        if s.fine: s.lay((g := Puffs(s, [(*way[-1], 0.58)])).on, s.light(g.y) + 0.8, "glow"); s.tube([(5.5, 0.6 * up), (6.8, 1.35 * up), (7.7, 0.95 * up)], 0.50, 0.26, "blaze", "rose", tone=0.4 + 0.3 * up, fade=(0.1, 0.9))
    s.body(b, "blaze", None, tone=-0.1, gloss=0.6, zones=[(0.0, "glow"), (0.10, "sun"), (0.30, "blaze"), (0.52, "coralf"), (0.72, "rose"), (0.95, "violetdusk"), (1.0, "violetdusk")], marks=(lambda q, w: ((w.r < 0.5) & (w.d < 0.36) & (w.w > 0.16), 1.5, None, 1), feathers), shade=lambda q: 0.8 * np.exp(-((q.w - 0.42) / 0.14) ** 2) * (q.r < 0.5) - 1.0 * step(0.45, 1.0, q.r))
    far = np.hypot(s.x - 0.9, s.z); s.lay(b.on & (far < 1.55), np.full(s.x.shape, 1.6), "blaze"); s.lay(b.on & (far < 1.15), 3.0 + 2.4 * (far < 0.62), "glow")

    def eyes(out):
        for up in (1, -1): draw(out, s, 4.65, 1.30 if up > 0 else -0.70, ("kl", "kk") if s.fine else ("k",), {"k": INK, "l": WHITE})
    s.after.append(eyes); return []


def feathers(s, b):
    """The lines between a bird's feathers, on the back half of a wing."""
    if not s.fine: return None
    k = np.mod(b.w * 9.0 - 1.4 * b.r, 1.0); return (k < 0.17) & (b.r > 0.46) & (b.w > 0.20) & (b.w < 0.93), -0.9, None, 1


def moon_ray(s):
    """Night with wings: dark in the middle, moonlit at the tips, and a sky full of stars on its back."""
    s.tube([(-4.0, 0.0), (-5.5, 0.9), (-6.6, 0.1), (-7.7, -1.1)], 0.46, 0.17, "cosmos", "foam", tone=0.9, fade=(0.2, 1.0)); one = [(5.1, 1.0), (4.5, 1.9), (3.7, 3.1), (2.7, 4.5), (1.3, 6.1), (-0.8, 7.3), (-3.6, 7.7), (-2.5, 6.4), (-1.8, 5.0), (-1.7, 3.6), (-2.3, 2.4), (-3.4, 1.4), (-4.4, 0.7)]
    b = Glider(s, [(5.4, 0.0)] + one + [(-4.9, 0.0)] + [(x, -z) for x, z in one[::-1]], 1.5, 1.2, 1.2)
    if s.fine:
        for up in (1, -1): s.tube([(4.6, 1.15 * up), (6.2, 1.75 * up), (7.5, 1.35 * up)], 0.62, 0.30, "cosmos", "foam", tone=0.5 + 0.4 * up, fade=(0.1, 0.9))
    s.body(b, "cosmos", None, tone=-1.0 if s.fine else -0.2, gloss=0.4, zones=[(0.0, "cosmos"), (0.30, "cosmos"), (0.62, "night"), (0.90, "haze"), (1.0, "foam")], marks=(lambda q, w: ((w.r < 0.5) & (w.d < 0.40) & (w.w > 0.14), 2.0, "foam", 1),), shade=lambda q: 1.2 * q.w + 0.9 * np.exp(-((q.w - 0.46) / 0.13) ** 2) * (q.r < 0.55) - 1.3 * step(0.45, 1.0, q.r))
    s.lay(b.on & ((s.x - 0.3) ** 2 + s.z ** 2 < 1.75 ** 2) & ((s.x + 0.45) ** 2 + s.z ** 2 > 1.60 ** 2), np.full(s.x.shape, 4.0), "rim")

    def sky(out):
        if not s.fine:
            draw(out, s, 4.0, 1.3, ("w", " ", "w"), {"w": (255, 240, 190)}); return
        for x, z, big in ((-2.4, 0.9, 0), (-1.7, -1.5, 1), (3.0, 1.7, 0), (2.0, 3.0, 1), (-0.4, 3.0, 0), (1.0, 4.5, 0), (-0.9, 5.5, 1), (3.0, -1.7, 1), (1.6, -3.1, 0), (-0.3, -3.6, 1), (0.8, -4.9, 0), (-1.0, -5.8, 0)):
            r, c = s.pixel(x, z)
            if big:
                for a, d in ((1, 0), (-1, 0), (0, 1), (0, -1)): out[(r + a, c + d)] = (146, 164, 226)
            out[(r, c)] = (255, 250, 222)
        for up in (1, -1): draw(out, s, 4.05, 1.75 if up > 0 else -1.05, ("kl", "kk"), {"k": INK, "l": (255, 240, 190)})
        spark(out, s, -7.6, -1.7, 1)
    s.after.append(sky); return []


def old_first(s):
    b = Body(s, [(6.7, -0.4), (3.4, 0.0), (-0.6, 0.0), (-5.0, 0.1)], [(0, 1.0), (0.05, 2.0), (0.17, 3.0), (0.40, 3.6), (0.66, 3.0), (0.88, 2.0), (1, 1.6)], [(0, 1.2), (0.05, 2.1), (0.17, 2.9), (0.40, 3.3), (0.66, 2.7), (0.88, 1.9), (1, 1.5)], 0.9)

    def lobe(x, z, way, long, big=1.0, tone=0.0, shadow=0.0):                                                       # a fin on an arm of its own
        q = math.radians(way); tip = (x + long * math.cos(q), z + long * math.sin(q)); fan(s, (x + long * 0.55 * math.cos(q), z + long * 0.55 * math.sin(q)), way, 74, [(0, 2.2 * big), (0.5, 2.9 * big), (1, 2.2 * big)], "first", "first", 1.1 * big, 6, web=0.16, tone=tone + 0.5); s.tube([(x, z), tip], 0.95 * big, 0.62 * big, "first", tone=tone, shadow=shadow)
    fan(s, (-4.6, 0.1), 180, 120, [(0, 3.4), (0.25, 3.5), (0.5, 2.3), (0.75, 3.5), (1, 3.4)], "first", "first", 3.2, 10, web=0.08, tone=0.0); fan(s, (-6.2, 0.1), 180, 70, [(0, 1.5), (0.5, 1.8), (1, 1.5)], "first", "first", 0.8, 3, web=0.1, tone=1.0); lobe(-1.9, 2.4, 118, 1.7, 0.95); lobe(-2.1, -2.2, 236, 1.7, 0.95, -0.3); lobe(1.4, -2.4, 250, 1.4, 0.9, -0.5)
    s.fin(*s.along(b, 0.32, 0.50, [(0, 1.8), (0.3, 2.9), (1, 1.4)], lean=0.6), "first", "first", rays=6, web=0.24, spiny=True, tone=0.3); s.body(b, "first", None, tone=-1.1, marks=(scales(7, -0.6, (0.32, 0.94), (-0.8, 0.85), 1.3), gill(0.29, 0.05, dt=-1.6), shine(0.55, (0.34, 0.46), 0.7)))
    if s.fine:
        for u, v in ((0.36, 0.55), (0.42, 0.10), (0.38, -0.45), (0.51, 0.45), (0.54, -0.20), (0.62, 0.15), (0.64, 0.62), (0.68, -0.45), (0.75, 0.32), (0.80, -0.12), (0.88, 0.40), (0.92, -0.25), (0.17, -0.45), (0.21, 0.62)): x, z = P(b, u, v); s.patch(x, z, 0.36, 0.34, "silver", 2.4)
    lobe(1.9, -1.0, 232, 1.9, 1.05, 0.2, 0.9); return [dict(x=4.3, z=0.9, size=6, lid="sleepy", white=(206, 240, 214))]


def last_wish(s):
    b = Body(s, [(7.1, -0.2), (4.3, 0.2), (1.8, 0.3), (-0.6, 0.2)], [(0, 0.6), (0.06, 1.5), (0.20, 2.3), (0.44, 2.7), (0.72, 1.9), (0.92, 1.1), (1, 0.9)], [(0, 0.6), (0.06, 1.3), (0.20, 2.1), (0.44, 2.5), (0.72, 1.8), (0.92, 1.0), (1, 0.85)], 0.95)
    for way, long, col, tone in ((148, 8.0, "blossom", 0.1), (212, 8.0, "skylight", 0.0), (181, 7.4, "wish", 0.5)): fan(s, (0.2, 0.2), way, 30, [(0, long * 0.66), (0.35, long), (0.7, long * 0.86), (1, long * 0.60)], "wish", col, 1.3, 4, web=0.10, tone=tone, fade=(0.02, 0.42), tip=0.9, deep=1.1)
    s.fin(*s.along(b, 0.30, 0.74, [(0, 1.6), (0.3, 4.2), (0.7, 3.6), (1, 1.6)], lean=[(0, 0.4), (1, 1.2)]), "wish", "skylight", rays=5, web=0.10, tone=0.2, fade=(0.05, 0.7), deep=1.1); s.fin(*s.along(b, 0.50, 0.82, [(0, 1.0), (0.5, 3.0), (1, 1.2)], side=-1, lean=0.9, sink=0.6), "wish", "blossom", rays=4, web=0.10, tone=0.1, fade=(0.05, 0.7), deep=1.1)
    s.body(b, "wish", None, tone=-0.2, marks=(scales(5, -0.5, (0.36, 0.92), (-0.6, 0.7), 1.3), gill(0.30, dt=-1.2), shine(0.42, (0.34, 0.54, 0.60, 0.80), 0.8)), shade=lambda q: -0.9 * step(-0.1, -0.95, q.v)); fan(s, P(b, 0.40, -0.40), 218, 56, [(0, 2.0), (0.4, 3.6), (1, 1.6)], "wish", "blossom", 0.8, 4, shadow=0.8, tone=0.6, fade=(0.05, 0.7)); s.patch(4.3, -0.75, 0.75, 0.45, "rosy", 0.5)
    if s.fine: s.after.append(lambda out: [spark(out, s, x, z, k) for x, z, k in ((5.2, 5.4, 2), (-7.0, 1.9, 1), (-6.4, -6.0, 1), (1.4, -5.6, 1))])
    return [dict(x=5.0, z=0.85)]


def spark(out, s, x, z, big):
    """A small star in the water by it."""
    r, c = s.pixel(x, z)
    for a, b, t in [(0, 0, WHITE)] + [(a * k, b * k, (255, 244, 190) if k == 1 else (255, 224, 140)) for k in range(1, big + 1) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))]:
        if 0 <= r + a < s.n and 0 <= c + b < s.n and (r + a, c + b) not in out: out[(r + a, c + b)] = t


def grandfather(s):
    b = Body(s, [(6.9, -1.0), (3.6, -0.3), (-0.6, 0.0), (-5.0, -0.3)], [(0, 0.9), (0.05, 1.9), (0.16, 2.9), (0.36, 3.7), (0.60, 3.0), (0.84, 1.6), (1, 1.1)], [(0, 1.0), (0.05, 1.7), (0.16, 2.5), (0.38, 3.1), (0.62, 2.4), (0.84, 1.4), (1, 1.0)], 0.95)
    s.fin(*s.along(b, 0.34, 0.52, [(0, 1.6), (0.25, 3.0), (0.7, 2.3), (1, 0.9)], lean=0.6), "old", "moss", rays=5, web=0.18, tone=-0.1); s.fin(*s.along(b, 0.72, 0.84, [(0, 0.5), (0.5, 1.2), (1, 0.6)], lean=0.9), "old", "moss", rays=0); tail(s, b, 184, 88, [(0, 3.4), (0.2, 3.3), (0.42, 2.4), (0.5, 3.2), (0.8, 3.0), (1, 3.4)], "old", "moss", rays=8, web=0.14, tone=-0.1)
    s.fin(*s.along(b, 0.50, 0.88, [(0, 0.6), (0.4, 1.7), (0.85, 1.6), (1, 0.6)], side=-1, lean=0.8, sink=0.6), "old", "moss", rays=8, web=0.12, tone=-0.2); s.tube([(6.4, 0.3), (7.5, 1.6), (7.2, 4.4), (5.2, 6.4)], 0.38, 0.22, "old", tone=1.1); s.tube([(6.6, -2.2), (7.6, -3.4), (6.9, -5.6), (4.6, -6.6)], 0.38, 0.22, "old", tone=0.7)
    s.body(b, "old", "cream", line=[(0, -0.45), (0.3, -0.52), (1, -0.55)], soft=0.5, lift=0.7, marks=(strewn(8, 0.44, -0.9, None, 4, (0.32, 0.92), (-0.2, 0.75), 1.7), gill(0.29, 0.05), shine(0.45, (0.34, 0.46, 0.54, 0.62), 0.7)))
    for u, w, h_ in ((0.20, 0.13, 0.9), (0.55, 0.15, 0.9)): s.fin(*s.along(b, u, u + w, [(0, 0.1), (0.25, h_), (0.7, h_ * 0.9), (1, 0.1)], sink=1.3), "moss", "lime", rays=4, web=0.45, fade=(0.4, 1.6), tone=-0.4, spiny=True)
    s.tube([(5.6, -2.2), (5.6, -4.0), (3.6, -5.4), (1.2, -5.4)], 0.42, 0.22, "old", tone=1.2, shadow=0.5); fan(s, P(b, 0.36, -0.42), 214, 60, [(0, 2.2), (0.4, 3.2), (1, 1.6)], "old", "moss", 1.0, 5, shadow=0.9, tone=0.6, web=0.14)
    if s.fine: s.stroke([(0.8, 1.9), (1.6, 0.6)], 0.38, None, 1.5); s.stroke([(1.6, 2.1), (2.4, 0.9)], 0.38, None, 1.5); s.after.append(lambda out: draw(out, s, 6.3, -1.95, ("h ", "h ", "hh"), {"h": (214, 178, 96)}))
    return [dict(x=4.2, z=0.85, size=6, lid="sleepy", white=(250, 232, 176))]


def pinchling(s):
    """A small crab in a large house: the shell stands up behind it, whorl upon whorl, and it comes out of the door, lit in front and going back into the dark behind."""
    high = [(0, 2.4), (0.08, 3.7), (0.24, 4.35), (0.40, 3.9), (0.475, 3.25), (0.50, 3.05), (0.60, 2.95), (0.69, 2.45), (0.735, 1.95), (0.81, 1.80), (0.875, 1.35), (0.90, 1.05), (0.955, 0.75), (1, 0.15)]; b = Body(s, [(-0.7, -1.4), (-3.2, 2.4), (-5.9, 7.1)], high, high, 0.90, 2.0); seams, broad = (0.485, 0.72, 0.89), ((0.27, 0.050), (0.60, 0.034), (0.805, 0.026)); lean = lambda w: 0.05 * w.v - 0.055 * (1 - w.v ** 2)
    s.body(b, "shell", None, gloss=1.2, tone=-0.1, marks=(lambda q, w: (np.any([np.abs(w.u - k - lean(w)) < m for k, m in broad], 0), -0.3, "mane", 1), lambda q, w: (np.any([np.abs(w.u - k - lean(w)) < 0.015 for k in seams], 0), -2.0, None, 1)), shade=lambda q: -0.9 * step(0.0, -0.95, q.v)); oval = lambda a, b_, turn_: lambda q: a * b_ / np.sqrt((b_ * np.cos(q - turn_)) ** 2 + (a * np.sin(q - turn_)) ** 2)
    # The door: its light rim, and the dark behind it, darkest at the back.
    door = Round(s, 1.1, -2.2, oval(3.2, 2.75, 0.8), 0.25); s.lay(door.on, s.light(door.y) + 1.0, "shell", shadow=0.4); inside = door.on & (door.t < 0.83); s.lay(inside, 0.3 + 1.0 * step(-1.0, 2.5, s.x), "lips")
    s.tube([(1.1, -3.6), (-0.1, -4.9), (0.2, -6.9)], 0.62, 0.26, "clawed", tone=-0.9); s.tube([(2.3, -3.7), (1.7, -5.0), (2.1, -7.0)], 0.68, 0.28, "clawed", tone=-0.2); s.tube([(3.6, -3.4), (3.7, -5.1), (4.5, -6.9)], 0.68, 0.28, "clawed", tone=0.0); s.tube([(4.2, -2.8), (6.0, -3.3), (6.5, -1.2)], 0.72, 0.60, "clawed", tone=-0.4)
    # Its body, from its face back into the house: one skin, which the dark takes little by little.
    body = Body(s, [(5.2, -2.3), (3.2, -2.35), (1.2, -2.2), (-0.9, -1.7)], [(0, 0.9), (0.06, 1.55), (0.20, 2.0), (0.45, 2.15), (0.75, 2.2), (1, 2.0)], [(0, 0.9), (0.06, 1.35), (0.20, 1.75), (0.45, 1.85), (0.75, 1.9), (1, 1.8)], 0.95, 2.2); body.on = body.on & (inside | (s.x > 2.2))
    s.body(body, "clawed", None, tone=-0.1, gloss=1.0, zones=[(0.0, "clawed"), (0.52, "clawed"), (0.86, "lips"), (1.0, "lips")], marks=(lambda q, w: (np.any([np.abs(w.u - k - 0.05 * (1 - w.v ** 2)) < 0.022 for k in (0.46, 0.62)], 0), -0.9, None, 1), lambda q, w: (((w.u - 0.21) / 0.10) ** 2 + ((w.v - 0.52) / 0.22) ** 2 < 1, 1.0, None, 1)), shade=lambda q: -3.4 * step(0.42, 0.92, q.u) - 0.6 * step(0.0, -0.9, q.v))
    for x, z, tx, tz, k in ((2.9, -0.6, 2.3, 1.5, -0.3), (4.2, -0.9, 4.2, 1.3, 0.0)): s.tube([(x, z), (0.5 * (x + tx) + 0.10, 0.5 * (z + tz)), (tx, tz)], 0.46, 0.36, "clawed", tone=k)

    def hand(x, z, way, big, tone, shadow=0.0):
        q = math.radians(way); f, n = np.array((math.cos(q), math.sin(q))), np.array((-math.sin(q), math.cos(q))); go = lambda a, c: tuple(np.array((x, z)) + big * (a * f + c * n)); low = Flat(s, [go(0.2, -0.7), go(1.2, -1.4), go(2.6, -1.3), go(3.4, -0.3), go(2.3, -0.45), go(1.2, 0.0)], 0.8 * big, 0.9 * big); s.body(low, "clawed", None, tone=tone - 0.9, gloss=0.4, shadow=shadow)
        up = Flat(s, [go(-0.8, -0.4), go(-0.5, 0.9), go(0.9, 1.7), go(2.6, 1.5), go(3.6, 0.5), go(2.4, 0.55), go(1.4, 0.2), go(0.6, -0.8)], 1.1 * big, 1.3 * big); s.body(up, "clawed", None, tone=tone, gloss=1.0)
    hand(6.35, -0.6, 82, 0.92, 0.1)

    def eyes(out):
        for x, z in ((2.35, 2.05), (4.25, 1.85)):
            r, c = s.pixel(x, z)
            if s.fine:
                for a, row in enumerate((" ww ", "wwkk", "wwkk", "wwkk", " ww ")):
                    for d, q in enumerate(row):
                        if q != " ": out[(r - 2 + a, c - 2 + d)] = {"k": INK, "w": (252, 252, 248)}[q]
            else: out[(r, c)] = INK
    s.after.append(eyes); return []


def little_mare(s):
    neck = Body(s, [(2.0, 4.8), (-0.6, 3.6), (-0.8, 1.2), (0.6, -1.0), (0.2, -3.6), (-1.4, -5.6), (0.6, -7.2), (2.6, -6.4), (2.2, -5.0)], [(0, 1.5), (0.10, 1.5), (0.24, 1.7), (0.40, 2.3), (0.54, 1.7), (0.70, 1.0), (0.86, 0.62), (1, 0.42)], [(0, 1.5), (0.10, 1.4), (0.24, 1.7), (0.40, 2.6), (0.54, 1.7), (0.70, 1.0), (0.86, 0.62), (1, 0.42)], 1.0)
    head = Body(s, [(6.9, 3.5), (4.9, 4.3), (2.4, 5.2)], [(0, 0.85), (0.16, 0.72), (0.40, 0.95), (0.70, 1.9), (1, 2.0)], [(0, 0.85), (0.16, 0.70), (0.40, 0.90), (0.70, 1.6), (1, 1.9)], 1.0); back = [(-1.9, 2.6), (-2.6, 1.0), (-2.2, -0.8)], [(-4.6, 3.4), (-5.4, 1.0), (-4.4, -1.6)]; s.fin(*back, "teal", "mane", rays=6, web=0.12, tone=0.5, fade=(0.0, 0.5))
    crest = [(2.4, 6.6), (0.4, 6.0), (-1.0, 4.4), (-1.9, 2.8)], [(1.6, 7.9), (-1.0, 7.6), (-2.8, 5.8), (-3.4, 3.8)]; s.fin(*crest, "teal", "mane", rays=6, web=0.40, spiny=True, tone=0.4, fade=(0.0, 0.5)); b = Joined(s, [neck, head], 2.2, 0.4)
    s.body(b, "teal", None, marks=(lambda q, w: ((np.mod(w.u * 17, 1.0) < 0.30) & (w.of == 0) & (w.u > 0.14), -0.9, None, 1) if q.fine else None, lambda q, w: ((w.of == 0) & (w.v < -0.30) & (w.u > 0.16) & (w.u < 0.62), 1.2, "cream", 1)), gloss=0.7); fan(s, (1.8, 3.0), 190, 60, [(0, 1.2), (0.5, 1.6), (1, 1.2)], "teal", "mane", 0.7, 3, shadow=0.7, tone=0.8, web=0.2); s.patch(3.9, 3.95, 0.62, 0.42, "mane", 0.8)
    return [dict(x=3.0, z=5.5)]


MORE = {"blind-cray": blind_cray, "puddle-jumper": puddle_jumper, "bumblefish": bumblefish, "sulker": sulker, "lantern-jelly": lantern_jelly, "pond-dragon": pond_dragon, "parrotfin": parrotfin, "other-angler": other_angler, "ghost-koi": ghost_koi, "clover-carp": clover_carp,
        "sword-duke": sword_duke, "silkfin": silkfin, "black-moon": black_moon, "dawnray": dawnray, "moon-ray": moon_ray, "old-first": old_first, "last-wish": last_wish, "grandfather": grandfather, "pinchling": pinchling, "little-mare": little_mare}
