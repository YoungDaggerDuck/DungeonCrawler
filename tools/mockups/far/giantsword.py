# The giant's sword (milestone 30): for somebody as high as a house, left standing with its point in the magma. The owner, 1 January 2027, of the first: "The sword can look way better though (and lava going up it!)".
#
# It is told in its own measures, across (u) and along (v, up from where it goes in), and turned as it leans; each pixel of the picture asks what of it lies there. So every ridge of it is a clean line and every side of it one tone. In the middle of the blade is a broad groove, and in that a stem with marks along
# it: the magma climbs in there. Two pictures are written: as it is when nothing has climbed yet, and with all of it full; the game shows as much of the one over the other as the magma has come up (ObjectArt.Far.cs).
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/far/giantsword.py <out.png> [zoom]

import math
import os
import sys

sys.dont_write_bytecode = True
sys.path[:0] = [os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))]
import numpy as np  # noqa: E402
from kit import Sheet  # noqa: E402


def row(s): return [np.array([int(h[i:i + 2], 16) for i in (1, 3, 5)], float) for h in s.split()]


STEEL = row("#2e3048 #3e4868 #5a6c94 #7f9ac6 #a8c6f4 #d2e8ff #f8ffff")         # (bluer than steel is: what stands in the magma has only its light)
GOLD = row("#4a3028 #6f4a2c #9a6c32 #c6953e #e6be5c #f8e29a #fff8d8")
HIDE = row("#3a2830 #55353a #764a44 #986450 #b88468")
WARM = row("#5a2a30 #84393a #ab5244 #cf7450 #eb9c66 #ffc98e #ffeac0")          # steel with the fire's light on it
FIRE = row("#8e2a2c #c8442e #ec7236 #ff9f46 #ffcb70 #fff0b4")
GEM = row("#4a2030 #742a3a #a23c42 #d4685a #f6b69a")
LEAN = math.radians(8.5)
LONG, AT = 60.0, 108                                 # how long the blade is seen, and how high the picture


def half(v): return 11.0 + 2.2 * np.clip(v / LONG, 0, 1)          # half as broad as the blade is, there


# The marks along the stem, each at a height over where it goes in, laid on the picture's own pixels: 'o' is cut in.
MARKS = [
    (13, ("o.......o", ".o.....o.", "..o...o..", "...o.o...")),
    (23, ("oooo.....", ".........", "oooo.....")),
    (32, ("....o....", "...o.o...", "..o...o..", ".o.....o.", "..o...o..", "...o.o...", "....o....")),
    (42, (".....oooo", ".........", ".....oooo")),
    (50, ("o.......o", "ooooooooo", "o.......o")),
]


def stroke(u, v, a, b, c, d, wide=0.62):
    dx, dy = c - a, d - b; n = dx * dx + dy * dy; t = np.clip(((u - a) * dx + (v - b) * dy) / n, 0, 1); return np.hypot(u - a - t * dx, v - b - t * dy) < wide


def tone(r, k): return np.array(r)[np.clip(np.round(k).astype(int), 0, len(r) - 1)]


def sword(full):
    """All of it: with what has climbed in it, or without."""
    W, H, ox, oy = 78, AT + 14, 30, AT + 2; yy, xx = np.mgrid[0:H, 0:W]; X, Y = xx - ox + 0.0, oy - yy + 0.0; c, s = math.cos(LEAN), math.sin(LEAN); u, v = X * c - Y * s, X * s + Y * c
    rgb, on, lit = np.zeros((H, W, 3)), np.zeros((H, W), bool), np.zeros((H, W), bool)

    def put(m, colour, shines=False):
        rgb[m] = colour[m] if np.ndim(colour) == 3 else colour; on[m] = True; lit[m] = shines

    # ---- the blade
    w = half(v); q = u / w; foot = -2.6 * (1 - np.clip(q, -1, 1) ** 2); chips = [(-1, 27.0, 3.4, 2.4), (1, 39.0, 4.4, 3.0), (1, 17.0, 2.4, 1.6)]; edge = np.ones_like(u)
    for side, at, long, deep in chips: k = np.clip(1 - np.abs(v - at) / long, 0, 1); edge = np.where(np.sign(u) == side, np.minimum(edge, 1 - deep * k / w), edge)
    blade = (np.abs(q) < edge) & (v > foot) & (v < LONG + 4); k = np.zeros_like(u)
    k = np.where(q < -0.76, 5.0, np.where(q < -0.52, 4.0, np.where(q < -0.445, 1.0, np.where(q < 0.445, 1.6, np.where(q < 0.53, 3.9, np.where(q < 0.77, 2.7, 1.5))))))
    # Worn: long scratches down its faces, the ridges chipped here and there.
    for a, b, d, e, up in ((-11.0, 48, -11.0, 37, 1), (-10.4, 20, -10.4, 14, 1)): k = np.where(stroke(u, v, a, b, d, e, 0.55), k + up, k)
    # The chips' own faces: light below, dark above.
    for side, at, long, deep in chips: near = (np.sign(u) == side) & (np.abs(q) > edge - 0.12) & (np.abs(v - at) < long); k = np.where(near & blade, np.where(v < at, 5.2 if side < 0 else 3.6, 1.0), k)
    k = np.where((v > LONG - 4.5) & (v < LONG + 4), k - 1.6, k)                                         # the guard's shade on it
    steel = tone(STEEL, k); warm = [(4.5, .86), (10.0, .60), (17.0, .36), (26.0, .17)]; much = np.zeros_like(u)
    for h, m in reversed(warm): much = np.where(v - 2.0 * (np.abs(q) < 0.445) + 1.6 * (np.abs(q) > 0.72) < h, m, much)
    hot = tone(WARM, k); put(blade, steel * (1 - much[..., None]) + hot * much[..., None])
    # The stem and its marks: cut in, a light lip under each cut.
    stem = (np.abs(u) < 1.15) & (v > -4) & (v < 55); marks = np.zeros_like(blade)
    for at, rows in MARKS:
        cy, cx = int(round(oy - at * c)), int(round(ox + at * s))
        for j, cells in enumerate(rows):
            for i_, ch in enumerate(cells):
                if ch == "o": marks[cy - len(rows) // 2 + j, cx - 4 + i_] = True
    cut = (stem | marks) & blade; lip = np.zeros_like(cut); lip[1:] = cut[:-1]; lip &= ~cut & blade & (np.abs(q) < 0.445)
    if not full: put(cut, STEEL[0]); put(lip, STEEL[2])
    else:
        glow = np.zeros_like(cut)
        for a, b in ((0, 1), (0, -1), (1, 0), (-1, 0)): glow |= np.roll(cut, (a, b), (0, 1))
        glow &= blade & ~cut & (np.abs(q) < 0.445); put(glow, FIRE[0] * .40 + STEEL[1] * .60, True); put(cut, np.where((np.abs(u) < 0.62)[..., None] & stem[..., None], FIRE[5], FIRE[3]), True)
    # And where it goes in the magma has crept up it in tongues.
    for at, high, broad in ((-8.6, 8.4, 2.6), (5.6, 6.4, 2.5), (10.0, 4.8, 1.8)): t = blade & (v < foot + high * np.clip(1 - ((u - at) / broad) ** 2, 0, 1)); put(t, FIRE[3], True); put(t & (v < foot + (high - 2.6) * np.clip(1 - ((u - at) / broad) ** 2, 0, 1)), FIRE[5], True)
    put(blade & (v < foot + 1.6), FIRE[4], True)

    # ---- the guard: a bar that comes down toward its ends, a knob on each; its top in the light, a row of cuts along its front
    bend = LONG + 5.4 - 0.0062 * u * u; thick = 4.9 - 0.055 * np.abs(u); d = v - bend; bar = (np.abs(u) < 25) & (np.abs(d) < thick)
    k = np.where(d > thick - 3.0, 4.6, np.where(d > thick - 4.0, 5.6, np.where(d > -thick + 1.4, 3.2, 1.6))) - 0.9 * np.clip((u - 6) / 18, 0, 1); k = np.where((d < thick - 4.4) & (d > -thick + 1.4) & (np.mod(np.abs(u) + 1.2, 4.0) < 1.0) & (np.abs(u) < 18), 1.4, k); put(bar, tone(GOLD, k))
    for side in (-1, 1):
        a, b = u - side * 25.4, v - (LONG + 5.4 - 0.0062 * 25.4 ** 2); r = np.hypot(a, b) / 5.0; ball = r < 1; l = (-0.62 * a + 0.70 * b) / 5.0; put(ball, tone(GOLD, 3.0 + 2.6 * l - (0.5 if side > 0 else 0) + np.where((np.hypot(a + 1.6, b - 1.8) < 1.1), 2.0, 0)))
        ring = (np.abs(u - side * 19.6) < 1.1) & (np.abs(d) < thick + 0.9); put(ring, tone(GOLD, np.where(d > thick - 2.4, 5.6, np.where(d > -thick + 1, 4.0, 2.0)) - (0.8 if side > 0 else 0)))
    # Its heart: a plate over the bar and a stone in it.
    a, b = u, v - (LONG + 4.6); plate = np.abs(a) / 8.6 + np.abs(b) / 10.2 < 1; inner = np.abs(a) / 8.6 + np.abs(b) / 10.2 < 0.80; put(plate, tone(GOLD, np.where(b - a > 0, 5.0, np.where(a + b > 0, 3.6, np.where(a < 0, 3.2, 1.8))))); put(inner, tone(GOLD, np.where(b - 0.6 * a > 0, 3.0, 2.0)))
    r = np.hypot(a, b) / 4.0; gem = r < 1; l = (-0.62 * a + 0.70 * b) / 4.0
    if full: put(gem, tone(FIRE, np.where(r < 0.45, 5, np.where(l > -0.1, 4, 3) - (r > 0.82) * 1.0)), True)
    else: put(gem, tone(GEM, 1.9 + 1.9 * l)); put(np.hypot(a + 1.4, b - 1.5) < 0.8, GEM[4])

    # ---- the grip: hide wound about it, a ring of gold at each end; and the pommel
    g0, g1 = LONG + 12.0, LONG + 31.0; r = 3.9 + 0.7 * np.sin(np.clip((v - g0) / (g1 - g0), 0, 1) * math.pi); grip = (np.abs(u) < r) & (v >= g0 - 2) & (v < g1); q = u / r; wound = np.mod(np.floor(Y + 0.5 * X + 200), 4); k = np.where(q < -0.40, 4.0, np.where(q < 0.30, 3.0, np.where(q < 0.70, 2.0, 1.0))) - 1.6 * (wound == 0); put(grip, tone(HIDE, k))
    for at in (g0 - 0.6, g1 - 0.4): ring = (np.abs(u) < 5.0) & (np.abs(v - at) < 1.7); put(ring, tone(GOLD, np.where(u < -2.4, 5.0, np.where(u < 1.6, 4.0, 2.4)) - (v < at - 0.5)))
    a, b = u, v - (g1 + 6.6); r = np.hypot(a, b) / 6.8; k = 3.0 + 3.0 * (-0.62 * a + 0.70 * b) / 6.8; put(r < 1, tone(GOLD, np.where(r > 0.80, k + 0.5, k - 0.3))); put(np.hypot(a, b) < 3.7, tone(GOLD, 2.6 - 2.2 * (-0.62 * a + 0.70 * b) / 3.7)); put(np.hypot(a, b) < 2.9, tone(GEM, 1.8 + 2.0 * (-0.62 * a + 0.70 * b) / 2.9)); put(np.hypot(a + 1.1, b - 1.1) < 0.7, GEM[4])

    # (No crumb by itself at an edge.)
    near = sum(np.roll(on, d, (0, 1)) for d in ((0, 1), (0, -1), (1, 0), (-1, 0))); on &= near > 1
    o = Sheet(W, H, ox, oy); o.rgb[:] = np.clip(np.round(rgb), 0, 255); o.on[:] = on; o.lit = lit & on; return o


if __name__ == "__main__":
    from PIL import Image
    K = int(sys.argv[2]) if len(sys.argv) > 2 else 7; a, b = sword(False), sword(True); H, W = a.on.shape; rows = []
    for o in (a, b):
        B = np.zeros((H, W, 3)); yy = np.mgrid[0:H, 0:W][0]; B[:] = (72, 54, 60); B[yy > 78] = (221, 102, 67); B[o.on] = np.asarray(o.rgb, float)[o.on]; rows.append(B)
    Image.fromarray(np.concatenate(rows, 1).astype(np.uint8)).resize((2 * W * K, H * K), 0).save(sys.argv[1])
