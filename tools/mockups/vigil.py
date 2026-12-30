#!/usr/bin/env python3
"""
The place of five fires (milestone 29, decision 0226; of picture 121): a bowl of black iron on three legs with coals in it that still glow, burning, and burnt out; the chest of pale stone and gold in the middle, five seals on it, as many of them lit as fires burn, and open; and what is cut into the floor: a round about each fire, a channel from it to the
chest, and rings. The floor's is written out for the painter as numbers, a digit a pixel (0 nothing, 1 a groove, 2 the light along its edge, 3 the bed of a channel).

    python3 -W ignore tools/mockups/vigil.py out.png [floor.g.cs]
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402

import newplaces as N  # noqa: E402
import tavern_yard as Y  # noqa: E402
from beds import GOLD, Thing  # noqa: E402
from newplaces import FLAME, SLATE_, box  # noqa: E402
from kit import ramp  # noqa: E402

FRAMES = 6
# Where the fires stand, in tiles from the middle: Content's VigilPlan.cs has the same.
FIRES = ((0, -4), (6, -1), (4, 4), (-4, 4), (-6, -1))
FLAMES = ((-6.0, 2.8, 8.0), (-2.4, 3.8, 17.0), (2.6, 3.6, 14.0), (6.2, 2.6, 7.5), (0.4, 3.2, 10.0))


def first(s): return s[0] if isinstance(s, tuple) else s


def warm(s): return s.on & (s.rgb[..., 0] > 190) & (s.rgb[..., 0] > s.rgb[..., 2] * 1.5)


STONE = ramp("#20283c", "#33405a", "#4a5c7a", "#667c98", "#8aa2b8", "#b4c8d4", "#e0ecee")
IRON = ramp("#17161f", "#25242f", "#383744", "#53525e", "#77767f", "#a3a2a6", "#d6d4d0")
COALS = {0: ramp("#22131a", "#3c1a1e", "#662722", "#963c26", "#cc6430", "#f8a850", "#ffe2a0"), 1: ramp("#8a3426", "#d8642c", "#f5943a", "#ffbe54", "#ffdc80", "#fff2b8", "#fffbe6"), 2: ramp("#201e26", "#302d38", "#45414c", "#5e5964", "#7c767e", "#a09a9c", "#c8c2be")}


def brazier(state, k=0):
    """A broad bowl of black iron on a foot of the hall's own stone. 0 its coals still glow under their ash; 1 burning, a frame of it; 2 burnt out."""
    v = Thing(); y0 = -7.6; R = lambda x, y: np.hypot(x, (y - y0) * 1.22)
    eight = lambda x, y, r: np.maximum(np.maximum(np.abs(x), np.abs((y - y0) * 1.22)), (np.abs(x) + np.abs((y - y0) * 1.22)) * 0.7071) - r
    v.add(lambda x, y, z: np.maximum(eight(x, y, 8.2), np.maximum(z - 2.6, -z)), STONE, lambda x, y, z, n: 0.2)
    v.add(lambda x, y, z: np.maximum(eight(x, y, 6.0 - 0.10 * np.clip(z - 2, 0, 9)), np.maximum(z - 9.4, 2.0 - z)), STONE, lambda x, y, z, n: np.where(np.abs(z - 6.0) < 0.5, -1.0, 0.0))
    v.add(lambda x, y, z: np.maximum(eight(x, y, 7.2), np.abs(z - 9.4) - 1.0), STONE, lambda x, y, z, n: 0.6)
    bowl = lambda z: 6.6 + 4.2 * np.sqrt(np.clip((z - 9.8) / 6.4, 0, 1))
    v.add(lambda x, y, z: np.maximum(np.maximum(R(x, y) - bowl(z), np.maximum(z - 16.4, 9.8 - z)), np.where(z > 14.0, 8.8 - R(x, y), -9.0)), IRON, lambda x, y, z, n: np.where(np.abs(z - 12.6) < 0.5, 1.2, np.where(z > 15.6, 1.4, 0.3)))
    v.add(lambda x, y, z: np.maximum(R(x, y) - 9.0, np.abs(z - 13.8) - 1.0) - 0.9 * (N.field(x + 40, y + 40, 2.6, 3) - 0.5), COALS[state], lambda x, y, z, n: np.where(N.field(x + 60, y + 60, 2.2, 9) > 0.55, 1.6, -0.9) + (0.8 * np.exp(-(R(x, y) / 5.5) ** 2) if state == 0 else 0))
    s = first(v.picture(w=28, back=18, front=3, high=20)); s.rgb = np.asarray(s.rgb, float); s.lit = np.zeros(s.on.shape, bool); X = np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]][1] - s.ox + 0.5
    if state == 0: s.lit = s.on & (s.rgb[..., 0] > 180) & (s.rgb[..., 0] > s.rgb[..., 2] * 2)
    if state == 1: Y.flames(s, 0, -19, k / FRAMES, FLAMES); s.rgb = np.asarray(s.rgb, float); s.lit = warm(s) & (np.abs(X) < 11)
    return s


PALE = ramp("#2c2a3a", "#4a485c", "#6f6c82", "#9894a4", "#c0bcc2", "#e2ded8", "#fffcf0")


def seals(s, k):
    """Five round seals across its front, so many of them alight."""
    y = s.oy - 7
    s.rgb[y - 1:y + 5, s.ox - 12:s.ox + 12] = PALE[2]; s.rgb[y + 4, s.ox - 12:s.ox + 12] = PALE[1]
    for n, x in enumerate((-11, -6, -1, 4, 9)):
        on = n < k; x += s.ox
        for r, row in enumerate((".o.", "oio", "ooo", ".o.")):
            for c, ch in enumerate(row):
                if ch != ".": s.rgb[y + r, x + c - 1] = ((255, 246, 200) if ch == "i" else (255, 200, 84)) if on else ((92, 100, 130) if ch == "i" else (36, 40, 60)); s.lit[y + r, x + c - 1] = on


def chest(k, opened=False):
    """The chest, so many of its seals lit; or with its lid up, and light in it."""
    if not opened: s = first(N.sealed_chest(0)); s.rgb = np.asarray(s.rgb, float); s.lit = np.zeros(s.on.shape, bool); seals(s, k); return s
    v = Thing(); a, y0, y1, up = 14.0, -15.0, -1.8, 10.4
    v.add(lambda x, y, z: np.maximum(box(x, y, z, -a, a, y0, y1, 0, up, 0.8), -box(x, y, z, -a + 2, a - 2, y0 + 2, y1 - 2, 4, 30, 0.4)), PALE, lambda x, y, z, n: np.where((n[..., 1] > 0.6) & (np.abs(np.abs(z - 5.2) - 3.6) < 0.45), -1.1, -0.2))
    v.add(lambda x, y, z: box(x, y, z, -a - 1.4, a + 1.4, y0 - 1, y1 + 1.2, 0, 1.6, 0.6), PALE, lambda x, y, z, n: 0.3)
    v.add(lambda x, y, z: box(x, y, z, -a + 2.2, a - 2.2, y0 + 2.2, y1 - 2.2, 3, 8.4, 0.4), FLAME, lambda x, y, z, n: 1.6)
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - a - 0.9, np.abs(y - y0 + 1.6) - 2.6 + 0.02 * (z - 16) ** 2), np.maximum(up - z, z - up - 13.0)), PALE, lambda x, y, z, n: 0.4)
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - a - 1.3, np.abs(y - y0 + 0.8) - 2.8), np.abs(z - up - 12.4) - 0.9), GOLD, lambda x, y, z, n: 0.4)
    for e in (-1, 1): v.add(lambda x, y, z, e=e: np.maximum(np.maximum(np.abs(x - e * 11.0) - 1.2, np.abs(y - y1 + 0.2) - 0.9), np.maximum(-z, z - up)), GOLD, lambda x, y, z, n: 0.0)
    s = first(v.picture(w=38, back=22, front=4, high=30)); s.rgb = np.asarray(s.rgb, float); s.lit = s.on & (s.rgb[..., 0] > 225) & (s.rgb[..., 2] < 160); seals(s, 5); return s


ACROSS, DOWN, TS = 15, 11, 16


def floor():
    """What is cut into the floor, a digit a pixel."""
    W, H = ACROSS * TS, DOWN * TS; yy, xx = np.mgrid[0:H, 0:W]; X, Y_ = xx - W / 2 + 0.5, yy - H / 2 + 0.5; r = np.hypot(X, Y_ / 0.74); g = np.zeros((H, W), int)
    def ring(d, w): m = np.abs(d) < w; g[m] = 1; low = np.zeros_like(m); low[1:] = m[:-1] & ~m[1:]; g[low & (g == 0)] = 2
    ring(r - 110, 1.35); ring(r - 104, 0.7); ring(r - 33, 1.3); ring(r - 28, 0.7)
    # Marks between the two great rings, as a dial has them.
    ang = np.degrees(np.arctan2(Y_ / 0.74, X)) % 360
    for k in range(40): d = np.abs((ang - k * 9 + 180) % 360 - 180) * np.pi / 180 * r; m = (d < 0.75) & (r > 105) & (r < 109); g[m] = 1
    for (fx, fy) in FIRES:
        x1, y1 = fx * TS, fy * TS + 2; L = np.hypot(x1, y1); ux, uy = x1 / L, y1 / L; along = X * ux + Y_ * uy; off = np.abs(-X * uy + Y_ * ux); way = (along > 24) & (along < L - 11)
        near = np.hypot(X - x1, (Y_ - y1) / 0.74); g[(near < 15.5)] = np.where(near < 15.5, 0, g)[near < 15.5]; ring(near - 13.4, 1.0); ring(near - 9.6, 0.6)
        side = way & (off < 3.3) & (off >= 1.9); g[side] = 1; g[way & (off < 1.9)] = 3; low = np.zeros_like(side); low[1:] = side[:-1] & ~side[1:] & (g[1:] == 0); g[low] = 2
    # Six petals in the round where the chest stands.
    return g


def written():
    g = floor(); rows = ["".join(str(v) for v in row) for row in g]
    return "\n".join(['// Written by tools/mockups/vigil.py: what is cut into the floor of the place of five fires (decision 0226), a digit a pixel. Not to be edited by hand.', "", "namespace Game.Art.Terrain;", "", "static class VigilFloor", "{", f"    public const int Across = {ACROSS}, Down = {DOWN};", "", "    public static readonly string[] Rows =", "    ["] + [f'        "{r}",' for r in rows] + ["    ];", "}", ""])


WRITTEN = [("Braziers", lambda: [brazier(0)], "A bowl of coals under their ash."), ("BraziersLit", lambda: [brazier(1, k) for k in range(FRAMES)], "The same, burning, in six frames."), ("BraziersSpent", lambda: [brazier(2)], "The same, burnt out."),
           ("VigilChests", lambda: [chest(k) for k in range(6)] + [chest(5, True)], "The chest in the middle, none to all five of its seals lit; and open.")]

if __name__ == "__main__":
    from PIL import Image
    if len(sys.argv) > 2: open(sys.argv[2], "w").write(written())
    K = 4; g = floor(); H, W = g.shape; pal = np.array([(96, 116, 142), (58, 72, 98), (138, 158, 178), (40, 46, 66)], float); o = np.zeros((H + 96, W + 24, 3)); o[:] = (96, 116, 142); o[80:80 + H, 12:12 + W] = pal[g]
    def put(s, x, y):
        for r, c in zip(*np.nonzero(s.on)):
            a, b = y - s.oy + r, x - s.ox + c
            if 0 <= a < o.shape[0] and 0 <= b < o.shape[1]: o[a, b] = s.rgb[r, c]
    cx, cy = 12 + W // 2, 80 + H // 2
    things = [(fy, fx, brazier(1, k) if k in (0, 1, 4) else brazier(0)) for k, (fx, fy) in enumerate(FIRES)]
    for fy, fx, s in sorted(things, key=lambda t: t[0]): put(s, cx + fx * TS, cy + fy * TS + 8)
    put(chest(3), cx, cy + 8); put(chest(5, True), 40, 60); put(brazier(2), 90, 60); put(brazier(0), 120, 60); put(brazier(1, 3), 150, 60); put(chest(0), 200, 60)
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((o.shape[1] * K, o.shape[0] * K), 0).save(sys.argv[1])
