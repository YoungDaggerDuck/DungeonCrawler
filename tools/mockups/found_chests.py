#!/usr/bin/env python3
"""
The chests that lie about in the world by themselves (step 7 of the plan; the owner, 29 December 2026: "think of terraria many accessories and natural chests"): a kind to a land or a trick, each opening in a way of its own.

    python3 -W ignore tools/mockups/found_chests.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import chests as C  # noqa: E402
import newplaces as N  # noqa: E402
from beds import GOLD, STRAW, Thing, ball, box, pad, rod  # noqa: E402
from block import field, ramp, specks  # noqa: E402
from newplaces import BLACK_IRON, BONE  # noqa: E402
from smallplaces import EMBER, FLAME, GLOWCAP, MOSS_, SLATE_, STONE, TIMBER, stone  # noqa: E402

BASALT = ramp("#141318", "#232229", "#35343e", "#4c4a56", "#686672", "#8c8a94", "#c0bec4")


class Laid:
    """Pictures laid one over another about one foot."""
    def __init__(self, w=52, up=52, down=14): self.w, self.h = w, up + down; self.rgb = np.zeros((self.h, w, 3)); self.on = np.zeros((self.h, w), bool); self.ox, self.oy = w // 2, up
    def lay(self, s, dx=0, dy=0, tint=None):
        for r, c in zip(*np.nonzero(s.on)):
            R, Q = r - s.oy + self.oy + dy, c - s.ox + self.ox + dx
            if 0 <= R < self.h and 0 <= Q < self.w: self.rgb[R, Q] = s.rgb[r, c] if tint is None else tint(s.rgb[r, c]); self.on[R, Q] = True
        return self
    def dot(self, x, y, c):
        R, Q = self.oy + y, self.ox + x
        if 0 <= R < self.h and 0 <= Q < self.w: self.rgb[R, Q] = c; self.on[R, Q] = True


def plain(): return Laid().lay(C.chest(C.OAK, C.IRON, C.BRASS))


def grown():
    o = Laid().lay(N.mossy_chest()); T = np.asarray(MOSS_, float); rng = np.random.default_rng(3); ys, xs = np.nonzero(o.on)
    for x in range(xs.min(), xs.max() + 1):                                                                              # moss hanging over its front, and creepers
        n = field(np.array([x * 1.0]), np.array([7.0]), 3.0, 4)[0]
        if n > 0.42:
            for j in range(int(2 + 9 * (n - 0.42) * 3)): r = o.oy - 13 + j; o.rgb[r, x] = T[4 if j < 2 else 3 if j % 3 else 2]; o.on[r, x] = True
    v = Thing(); [v.add(lambda x, y, z, a=a, r=r: np.maximum(pad(x, y, z, (a, -7, 15 + r), (r, r * 0.8, r * 0.75), 2.1), 14.6 + r * 0.7 - z), GLOWCAP, lambda x, y, z, n: 0.8) for a, r in ((-7, 3.2), (-3.4, 2.0))]; [v.add(lambda x, y, z, a=a, r=r: rod(x, y, z, (a, -7, 12), (a, -7, 15 + r), 0.8), N.P.STALK, lambda x, y, z, n: 0.8) for a, r in ((-7, 3.2), (-3.4, 2.0))]; return o.lay(v.picture(w=30, back=14, front=2, high=22))


def ember():
    v = Thing(); a, y0, y1, up = 13.0, -14.0, -1.6, 10.0; crack = lambda x, y, z: np.abs(field(x + 40, y - z + 60, 6.0, 9) - 0.5) < 0.030; v.more = [EMBER]
    v.add(lambda x, y, z: box(x, y, z, -a, a, y0, y1, 0, up, 0.8), BASALT, lambda x, y, z, n: (np.where(crack(x, y, z), 3.0, 0.0), np.where(crack(x, y, z), 0, -1))); lid = lambda x, y, z: np.maximum(np.maximum(np.abs(x) - a - 0.8, np.abs(y - (y0 + y1) / 2) - 7.0), np.maximum(up - z, z - up - 5.6 + 0.058 * (y - (y0 + y1) / 2) ** 2)); v.add(lid, BASALT, lambda x, y, z, n: (np.where(crack(x, y, z), 2.6, 0.2), np.where(crack(x, y, z), 0, -1)))
    v.add(lambda x, y, z: np.maximum(lid(x, y, z) - 0.4, np.abs(z - up - 0.4) - 0.7), EMBER, lambda x, y, z, n: 2.6); v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) * 0.8 + np.abs(z - up) * 0.8 - 3.0, -99), np.abs(y - y1 - 0.8) - 1.0), EMBER, lambda x, y, z, n: 2.2); return Laid().lay(v.picture(w=36, back=20, front=4, high=20))


def shut_in():
    o = Laid().lay(C.chest(C.WALNUT, C.IRON, C.BRASS), 1, -3); v = Thing()
    for k, (a, b, up, r, d, h_) in enumerate(((-13, -7, 6, 6.4, 5.6, 9), (13.4, -8, 6.4, 6.0, 5.6, 9.4), (-9, -1.6, 2.6, 5.6, 4.0, 4.6), (8.6, -1.4, 2.4, 6.0, 4.0, 4.4), (-0.6, -0.2, 1.4, 4.4, 3.0, 2.6), (-12, -14, 11, 6.4, 5.4, 6.4), (11.6, -14.6, 11.6, 6.8, 5.6, 6.4))): v.add(lambda x, y, z, c=(a, b, up), r=(r, d, h_), k=k: stone(x, y, z, c, r, 61 + k), STONE, lambda x, y, z, n, k=k: 0.3 * (k % 3 - 1))
    return o.lay(v.picture(w=46, back=22, front=5, high=26))


def hung():
    o = Laid(up=60, down=6); v = Thing(); 
    for e in (-1, 1): v.add(lambda x, y, z, e=e: rod(x, y, z, (e * 11, -7, 14), (0, -7, 24), 0.8), STRAW, lambda x, y, z, n: 0.4)
    v.add(lambda x, y, z: rod(x, y, z, (0, -7, 24), (0, -7, 46), 0.8), STRAW, lambda x, y, z, n: np.where(np.mod(z, 2.6) < 0.8, -0.6, 0.8)); v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x, z - 24) - 2.0) - 0.7, np.abs(y + 7) - 0.7), C.IRON, lambda x, y, z, n: 0.8)
    o.lay(C.chest(C.CHERRY, C.IRON, C.BRASS), 0, -8).lay(v.picture(w=34, back=12, front=2, high=50), 0, -8)
    for x in range(-11, 12):
        for y in range(1, 7):
            if (x / 11.0) ** 2 + ((y - 3.4) / 2.6) ** 2 < 1 and not o.on[min(o.h - 1, o.oy + y), o.ox + x]: o.dot(x, y, (22, 19, 28))
    return o


def legs(step=0):
    o = Laid(); v = Thing(); LEG = ramp("#2a1816", "#4a2a22", "#70422f", "#9a6242", "#c08a5c", "#e2b886", "#f8e0b8")
    for k, (a, b) in enumerate(((-9, -4), (9, -4), (-8, -12), (8, -12))): d = 2.4 * (1 if (k + step) % 2 else -1); v.add(lambda x, y, z, a=a, b=b, d=d: np.minimum(rod(x, y, z, (a, b, 8), (a + d * 0.6 + np.sign(a) * 1.6, b + 0.8, 4), 1.3), rod(x, y, z, (a + d * 0.6 + np.sign(a) * 1.6, b + 0.8, 4), (a + d, b + 1.4, 1.0), 1.15)), LEG, lambda x, y, z, n: 0.4); v.add(lambda x, y, z, a=a, b=b, d=d: pad(x, y, z, (a + d + 0.8, b + 2.2, 0.9), (2.6, 1.8, 1.0), 2.2), LEG, lambda x, y, z, n: 0.9)
    o.lay(v.picture(w=34, back=18, front=6, high=12)).lay(C.chest(C.OAK, C.BRONZE, C.BRASS, turn=0.16), 0, -6)
    for e in (-6, 4):
        for a in range(4):
            for j in range(3): o.dot(e + a, -18 + j, (252, 246, 232) if not (a in (1, 2) and j in (1, 2)) else (34, 22, 40))
    return o


def burden():
    import mossback as M
    o = Laid(w=56); rgb, on, lit = M.looked(0, 90); w, h, foot, mid = M.CANVAS; T = np.asarray(MOSS_, float)
    class S: pass
    s = S(); s.rgb, s.on, s.ox, s.oy = rgb, on, mid, foot; top = foot - np.nonzero(on.any(1))[0].min(); o.lay(C.chest(C.OAK, C.IRON, C.BRASS, small=True), -2, 4 - top); o.lay(s, 0, 0)
    for x in range(-11, 8):
        for j in range(1 + (x * 7) % 3): o.dot(x, 3 - top + j, T[4 if j == 0 else 3])
    return o


def sunken():
    o = Laid(w=60, up=54, down=14); W_ = [np.array(c, float) for c in ((18, 52, 84), (28, 78, 112), (44, 112, 142), (92, 170, 186), (190, 236, 232))]
    for y in range(-30, 12):
        for x in range(-28, 29):
            if (x / 28.0) ** 2 + ((y + 9) / 20.0) ** 2 < 1 + 0.05 * np.sin(np.arctan2(y + 9, x) * 7): d = (x / 28.0) ** 2 + ((y + 9) / 20.0) ** 2; o.dot(x, y, W_[0] if d < 0.45 else W_[1] if d < 0.86 else W_[2])
    c = C.chest(C.DRIFT, C.VERDIGRIS if hasattr(C, "VERDIGRIS") else C.IRON, C.BRASS); o.lay(c, 0, 1, lambda q: np.asarray(q, float) * 0.46 + np.array([22, 66, 98]) * 0.62)
    for x, y, l in ((-20, -20, 6), (-12, -4, 5), (8, -24, 7), (14, 2, 6), (-4, -14, 4), (18, -12, 4), (-22, -8, 4)):
        for a in range(l): o.dot(x + a, y, W_[3] if a not in (1, 2) else W_[4])
    for k in range(30): t = k / 29; o.dot(int(round(2 + 20 * t * t)), int(round(-14 - 38 * t)), (236, 230, 214))
    for (x, y, q) in ((1, -14, (222, 64, 58)), (2, -14, (250, 120, 96)), (1, -15, (250, 120, 96)), (2, -15, (255, 220, 190)), (3, -14, (222, 64, 58)), (1, -13, (250, 244, 230)), (2, -13, (250, 244, 230)), (3, -13, (200, 196, 190))): o.dot(x, y, q)
    return o


def golden():
    o = Laid().lay(C.chest(np.asarray(GOLD), C.CHERRY, C.GEM))
    for x, y in ((-15, -22), (15, -17), (-3, -27), (12, -4), (-16, -6)):
        for a, b in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)): o.dot(x + a, y + b, (255, 255, 246) if a == b == 0 else (255, 232, 150))
    return o


def simple(n): return lambda: Laid().lay(N.THINGS[n]())


ALL = [("Oak chest", "Opens by hand. The first ones you meet.", plain), ("Grown shut", "Burn the moss away with a torch.", grown), ("Ember coffer", "Red hot by day. Come back in the evening.", ember), ("Shut in rock", "Stuck fast in the wall. Dig it free.", shut_in), ("Strongbox", "In every camp. The captain has the key.", simple("strongbox")), ("Hung up", "Out of reach. Shoot the rope.", hung),
       ("In thread", "Cut it down. It may not be a chest.", simple("bundle2")), ("Chest with legs", "It runs. Corner it, or dig a pit for it.", legs), ("On a beetle", "Follow it home, or fight it for it.", burden), ("Sunken", "Too deep to wade. Hook it with your rod.", sunken), ("The pale chest", "Five seals, five fires.", simple("sealed3")), ("Golden", "One in fifty, of any kind. The best there is.", golden)]

if __name__ == "__main__":
    from PIL import Image
    k, cw, ch = 6, 64, 72; o = np.zeros((2 * ch, 6 * cw, 3)); o[:] = (92, 66, 54)
    for i, (_, _, f) in enumerate(ALL):
        s = f(); r, c = divmod(i, 6)
        for y, x in zip(*np.nonzero(s.on)):
            Y, X = r * ch + ch - 14 + y - s.oy, c * cw + cw // 2 + x - s.ox
            if 0 <= Y < 2 * ch and 0 <= X < 6 * cw: o[Y, X] = s.rgb[y, x]
    im = Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)); im.resize((im.width * k, im.height * k), 0).save(sys.argv[1])
