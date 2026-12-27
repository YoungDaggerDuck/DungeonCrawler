# What a fire leaves of a wood, and what comes up after it (27 December 2026; for the border of moss and ash, borderland.py). A trunk the fire took is one skin (solid.py), as a living one is: burnt through at its top into splinters, its bark gone to coal that has split up and down as it dried, and here and there in the splits
# it still glows. What comes back first is moss, in cushions on the side the damp comes from; and fireweed, tall and rose-coloured, which grows where it has burnt and nowhere else.
#
#   python3 -W ignore tools/mockups/burnt.py out.png          all of it, large, beside the explorer

import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import FILL, SUN  # noqa: E402
from brush import field  # noqa: E402
from greenery import G, Plant  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402
from solid import F, egg, join, limb, limbs, seen  # noqa: E402

COAL = ramp("#2b2731", "#37323d", "#45404c", "#57515d", "#6d6671", "#898189", "#aba2a5")
GLOW = ramp("#6e2019", "#a8321c", "#dc541c", "#fa8226", "#ffb440", "#ffe48c")
PATINA = ramp("#263a2c", "#30502f", "#3f6836", "#568040", "#76a04c", "#a0c464")
ROSE = ramp("#6a1f52", "#93306c", "#c04488", "#e064a2", "#f58cba", "#ffb8d2", "#ffe0ea")
GREEN = ramp("#1f4a3c", "#286048", "#367c52", "#4e9c5a", "#76bc66", "#a8d880", "#d8f0ac")


def smooth(a, b, x): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)


def own_light(t, n):
    """What a place that glows is to be told, so that it has the tone `t` whichever way it faces: light from outside adds nothing to it."""
    return t - (0.78) - 2.1 * np.maximum(n @ SUN.astype(F), 0) - 1.5 * np.maximum(n @ FILL.astype(F), 0) + 0.45


def shining(s):
    """Of a picture the part that glows by itself."""
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:] = s.on & (s.kind == 1); o.rgb[:] = s.rgb; return o


def chimney(seed=0, R=6.4, H=30, strands=5, turn=0.9, lean=3.0, hot=1.0, slits=2, door=False, boughs=(), reach=1.0):
    """
    A trunk the fire took from the inside. One idea from the ground to its top: it is a few strong strands that go up side by side and turn a little, as the old cherry's do; each runs out into a root of its own and each broke off at a height of its own. Between them is what is left of the fire: one looks into it from above, and
    where two strands have burnt apart (`slits`) one sees it from the side. `door`: the two in front have burnt away at their foot, and one sees the coals. `hot`: 0 for one that has gone out.
    """
    MID = -(R * 1.1 + 3); PI2 = 2 * np.pi; own = [h(k, 1, 31 + seed) for k in range(strands)]; first = np.pi / 2 + (np.pi / strands if door else 0.0)                          # with a door, a gap between two strands looks south
    mx = lambda z: lean * (np.clip(z, 0, H) / H) ** 1.5; prof = lambda z: R * (1.0 + 0.62 * np.exp(-np.maximum(z, 0) / (0.12 * H + 2.0)) - 0.05 * np.clip(z / H, 0, 1) + 0.10 * smooth(0.65, 1.0, z / H))
    def about(x, y, z): u, v = x - mx(z), (y - MID) / 0.88; return np.hypot(u, v) + 1e-6, np.arctan2(v, u) - first - turn * (np.clip(z, 0, H * 1.2) / H) ** 1.2
    def strand(th): q = th / PI2 * strands; k = np.round(q).astype(int); return k % strands, np.abs(q - np.round(q)) * 2                                                  # which one, and how far from its crest: 0 to 1
    tops = np.array([H * (0.74 + 0.34 * o) for o in own], F)
    wide = lambda z: R * 0.50 * (1 - np.clip(z / (0.60 * H), 0, 1) ** 2.0) if door else np.zeros_like(z)
    def f(x, y, z):
        r, th = about(x, y, z); k, off = strand(th); p = prof(z); skin = (r - p * (1.06 - 0.26 * off ** 2.2)) * 0.80; top = tops[k] - R * 0.62 * off ** 1.6 + 0.5 * (r - p * 0.8); d = np.maximum(skin, (z - top) * 0.66)
        for i in range(strands):                                                                                                    # each runs out into a root
            a = first + PI2 * i / strands
            if door and np.sin(a) > 0.80: a += 0.32 * np.sign(-np.cos(a))                                                           # those beside the door stand a little out of its way
            L = R * (1.05 + 0.6 * own[(i + 2) % strands]) * reach; q = lambda w, b, zz, t: (w * np.cos(b), MID + 0.86 * w * np.sin(b), zz, t); d = join(d, limbs((x, y, z), [q(R * 0.75, a, 0.22 * H * 0.5 + 3.0, R * 0.42), q(R * 1.25, a - 0.05, 2.4, R * 0.36), q(R * 1.0 + L, a - 0.22, -1.2, R * 0.16)], 1.5), R * 0.34)
        for b in boughs: d = join(d, limbs((x, y, z), b, 2.0), R * 0.5)
        d = np.maximum(d, -np.maximum(np.maximum(r - p * 0.60, (0.18 * H if door else H * 0.40) - z), -99))                         # hollow from above
        if door: w = wide(z); d = np.maximum(d, -np.maximum(np.maximum(np.abs(x - mx(z) + 0.5) - w, z - 0.62 * H), MID - y)); d = np.maximum(d, -np.maximum(r - p * 0.60, z - 0.70 * H)); d = np.minimum(d, coals(x, y, z))
        return d
    def coals(x, y, z): return np.minimum.reduce([egg((x, y, z), (0, MID + 0.5, 0.0), (R * 0.66, R * 0.80, 1.8))] + [egg((x, y, z), (R * a, MID + R * b, 0.6), (R * c, R * c * 0.9, R * c * 1.1)) for a, b, c in ((-0.34, 0.30, 0.20), (0.30, 0.20, 0.22), (-0.05, 0.02, 0.24), (0.04, 0.58, 0.17), (-0.42, -0.10, 0.20), (0.44, -0.16, 0.18))])
    open_ = [int(q) for q in np.argsort([h(k, 2, 32 + seed) - 0.6 * (np.sin(first + PI2 * (k + 0.5) / strands) > 0.1) for k in range(strands)])[:slits]]
    def dress(x, y, z, n):
        r, th = about(x, y, z); k, off = strand(th); p = prof(z); q = th / PI2 * strands; side = np.floor(q).astype(int) % strands; inner = (r < p * 0.72) & (z > (0.0 if door else H * 0.36)) & (z < tops[k] + 1); head = ~inner & (z > tops[k] - R * 0.62 * off ** 1.6 - 1.6) & (n[:, 2] > 0.30)
        line = field(th * 5.0 + 40 + 7 * seed, z * 0.10 + 40, 2.2, 33 + seed); t = 0.25 - 1.35 * smooth(0.62, 1.0, off) + 0.55 * (line > 0.64) - 0.5 * (line < 0.34); which = np.zeros(len(x), int); t = np.where(head, 1.9, t)
        deep = np.clip((tops[k] - z) / (0.62 * H), 0, 1); g = (np.where(z < 0.62 * H, 4.4 - 4.0 * np.clip(z / (0.50 * H), 0, 1), 0.6 + 4.2 * np.clip((tops[k] - z) / (0.40 * H), 0, 1)) if door else 0.8 + 4.4 * deep) + 1.2 * (field(th * 3 + 20, z * 0.35 + 20, 2.8, 34 + seed) - 0.5); g = g + 0.0
        if hot > 0: t = np.where(inner, own_light(g * hot, n), t); which = np.where(inner, 1, which)
        else: t = np.where(inner, -1.6, t)
        slit = np.isin(side, open_) & (off > 0.80) & ~inner & (z > 0.16 * H) & (z < 0.70 * H) & (np.abs(z / H - 0.40) < 0.10 + 0.24 * np.array([h(int(v), 3, 35 + seed) for v in range(strands)])[side]); warm = np.isin(side, open_) & (off > 0.55) & ~inner & (np.abs(z / H - 0.40) < 0.30)
        if hot > 0: t = np.where(slit, own_light(3.6 - 3.0 * np.abs(z / H - 0.40) / 0.3, n), np.where(warm, t + 0.5, t)); which = np.where(slit, 1, which)
        if door:
            bed = coals(x, y, z) < 0.3; up_ = n[:, 2] * 0.8 - n[:, 0] * 0.4 + 0.5 * (field(x * 0.9 + 40, y * 0.9 + 40, 2.6, 36 + seed) - 0.5) > 0.80; crust = bed & up_ & (z > 1.6); t = np.where(bed, np.where(crust, 0.0, own_light(4.6 - 1.0 * np.clip(z / 3.0, 0, 1.6) - 1.3 * (y > MID + R * 0.62), n)), t); which = np.where(bed, np.where(crust, 0, 1), which)
            lip = (np.abs(np.abs(x - mx(z) + 0.5) - wide(z)) < 1.3) & (z < 0.60 * H) & (y > MID + R * 0.3) & ~bed & ~inner & (n[:, 1] < 0.45); t = np.where(lip, own_light(3.0 - 2.6 * z / (0.6 * H), n), t); which = np.where(lip, 1, which)
        return t, which
    w = int(2 * (R * 2.0 + R * 1.7 * reach + 3 + (max(abs(q[0]) for b in boughs for q in b) if boughs else 0) * 0.9)); return seen(f, w + w % 2, int(-MID + R * 2.6 + 4), int(R * 0.9 + 6), int(H * 1.1 + 8), [COAL, GLOW, PATINA], dress, base=1.25 - (0.75 if door else 0.25), sun=3.0, fill=1.5, close=1.35)


def snag(k, hot=1.0): return chimney(*((3, 6.6, 34, 5, 0.9, 4.0), (5, 7.2, 24, 5, -0.8, -3.0), (8, 6.2, 44, 5, 1.1, -3.5))[k % 3], hot=hot, slits=2)


def stump(k, hot=1.0): return chimney(*((11, 6.8, 11, 5, 0.3, 0.0), (12, 6.0, 9, 5, 0.3, 0.0), (14, 7.4, 13, 6, 0.3, 0.0))[k % 3], hot=hot, slits=1, reach=0.8)


def hearth(): return chimney(21, 15.5, 54, 7, 0.6, 4.0, 1.0, 2, True, boughs=([(-6, -19, 30, 6.0), (-19, -18, 38, 4.6), (-30, -18, 42, 3.4), (-37, -18, 50, 1.6)], [(8, -19, 34, 5.6), (21, -20, 45, 4.2), (29, -20, 57, 2.4), (30, -20, 64, 1.2)]))


def wall(tiles, open_, seed=0, heat=None, green=None):
    """
    The picture of a wall of burnt trunks on `tiles`: a wood that stood so close that it is the rock there (a block of its own). Two or three trunks to a tile, each broken off, one looking into most of them from above: black inside, or still aglow (`heat(x, y)`: how many of them), or grown over with moss (`green(x, y)`).
    As the game draws a block: a front a tile high on its own tile, the top half a tile up the screen. Gives colours, which pixels are its own, and how much each shines.
    """
    th, tw = tiles.shape; H, W = th * 16, tw * 16; rgb, on, lit = np.zeros((H, W, 3), F), np.zeros((H, W), bool), np.zeros((H, W), F); heat, green = heat or (lambda x, y: 0.0), green or (lambda x, y: 0.0); tone = lambda r, t: np.asarray(r, F)[np.clip(np.round(t), 0, len(r) - 1).astype(int)]
    free = lambda x, y: 0 <= int(y) < th and 0 <= int(x) < tw and open_[int(y), int(x)]; T = []
    for y in range(th):
        for x in range(tw):
            if not tiles[y, x]: continue
            k = lambda n: h(x, y, n + seed); front = free(x, y + 1)
            for n, (a, b, r) in enumerate(((3.6, 3.2, 4.3), (11.6, 4.2, 4.7), (7.4, 9.6, 4.9), (15.4, 11.0, 4.1), (0.2, 11.2, 3.6))):
                if n == 4 and (x == 0 or not tiles[y, x - 1]): continue
                T.append((y * 16 + b + 1.4 * (k(71 + n) - 0.5), x * 16 + a + 1.8 * (k(76 + n) - 0.5), r + 1.3 * (k(81 + n) - 0.4), (10.5 if b > 8 else 8.5) + 5.0 * k(86 + n) ** 1.6, x, y, n, front and b > 8))
    for (cy, cx, r, up, x, y, n, front) in sorted(T):
        k = lambda q: h(x * 7 + n, y, q + seed); hot = k(91) < heat(x, y); g = not hot and k(92) < green(x, y); ry = r * 0.80; R = int(r + 5); x0, x1, y0, y1 = int(cx) - R, int(cx) + R + 1, int(cy - up - ry) - 2, int(cy + ry) + 5; yy, xx = np.mgrid[y0:y1, x0:x1].astype(F); u, v = xx + 0.5 - cx, yy + 0.5 - (cy - up)
        jag = 1.3 * np.round(1.4 * np.cos(np.arctan2(v / ry, u / r) * 3 + 6 * k(93))) * (np.hypot(u / r, v / ry) > 0.6); q = np.hypot(u / r, (v + 0.0) / ry); head = q < 1; down = v - ry * np.sqrt(np.clip(1 - (u / r) ** 2, 0, 1)); flare = r + 0.3 + (1.5 * np.clip((down - up + 4.0) / 4.0, 0, 1) if front else 0); s_ = np.clip(u / flare, -1, 1); foot = up + 1.0 * np.sqrt(np.clip(1 - s_ ** 2, 0, 1)); side = ~head & (np.abs(u) < flare) & (v > 0) & (down >= -0.5) & (down < foot)
        strand_ = np.abs(((np.arcsin(s_) * 1.35 + 0.02 * down + k(94)) % 1.0) - 0.5); t = 2.7 - 1.5 * s_ - 0.5 * np.abs(s_) ** 3 - 0.075 * np.clip(down, 0, 30) + 0.9 * (down < 1.2) + 0.6 * (k(95) - 0.5) - 1.1 * (strand_ < 0.10); c = tone(COAL, t); shine = np.zeros_like(u); glow_ = np.zeros_like(u)
        rim = q > 0.70; th_ = 4.4 + 0.9 * (u / r + v / ry < -0.5) - 1.3 * (u / r + v / ry > 0.5) + 0.8 * (k(96) - 0.5); ti = 0.5 + 0.9 * (v / ry > 0.2) - 0.4 * (v < 0); ch = np.where(rim[..., None], tone(COAL, th_), tone(COAL, ti))
        if hot: w = 3.9 - 3.4 * q + 0.9 * (v < 0) + 0.7 * (k(97) - 0.5); ch = np.where(rim[..., None], tone(COAL, th_ - 0.4), tone(GLOW, w)); shine = np.where(~rim & head, 0.9, 0.0); slit = (strand_ < 0.10) & (down > 3) & (down < up * 0.75) & (np.abs(s_) < 0.75) & front; c = np.where(slit[..., None], tone(GLOW, 2.6 - 0.12 * down), c); glow_ = np.where(slit, 0.9, 0.0)
        if g: m = field(xx, yy, 3.0, 98); ch = tone(PATINA, 2.3 + 2.4 * (m - 0.5) + 1.0 * (rim & (u + v < -1.5)) - 1.1 * (rim & (u + v > 2.0))); hang = 1.0 + 4.0 * field(u * 1.0 + 20 + x0, down * 0 + 9 * k(98), 2.4, 99); c = np.where((down < hang)[..., None], tone(PATINA, 2.1 - 0.3 * down - s_), c)
        for (m, col, li) in ((side, c, glow_), (head, ch, shine)): m = m & (yy >= 0) & (yy < H) & (xx >= 0) & (xx < W); b, a_ = np.nonzero(m); rgb[b + y0, a_ + x0], on[b + y0, a_ + x0], lit[b + y0, a_ + x0] = col[b, a_], True, li[b, a_]
    O = np.repeat(np.repeat(open_, 16, 0), 16, 1); near_ = np.vstack([O[16:], np.zeros((16, O.shape[1]), bool)]) | O; far = cv2.distanceTransform((~near_).astype(np.uint8), cv2.DIST_L2, 5); gloom = np.clip(1.0 - np.round((far - 17.0) / 1.6) / 6.0, 0, 1); return rgb * gloom[..., None], on, lit * (gloom > 0.7)


def fireweed(seed=0, tall=1.0):
    """What comes first where it has burnt: two or three straight stalks, narrow leaves up to half their height, and each ends in a spike of rose-coloured flowers, broad at its foot and in bud at its point."""
    p = Plant(44, 60, 10); j = lambda k, n: h(k, n, seed + 60) - 0.5; stalks = (((-4.6, 19, -1.0), (4.8, 24, 1.0)), ((-5.6, 22, -1.2), (0.4, 28, 0.2), (5.8, 18, 1.4)), ((4.4, 20, 1.2), (-2.6, 27, -0.6)), ((-5.8, 17, -1.6), (5.4, 21, 1.2), (-0.4, 25, 0.0)))[seed % 4]
    for k, (x, y, lean) in enumerate(stalks):
        y = y * tall + 1.4 * j(k, 1); at = lambda u: (x * (0.35 + 0.65 * u) + lean * u * u, y * u); p.leaf([at(0), at(0.5), at(0.98)], 1, 0.3, 0.3, dark=0.2, pal=0)
        for i in range(5):                                                                                                          # leaves, narrow, first one side and then the other, shorter as they go up
            u = 0.08 + 0.095 * i; s = 1 if (i + k) % 2 else -1; (a, b), l = at(u), 5.4 - 0.5 * i; p.leaf([(a, b), (a + s * l * 0.5, b + 2.2), (a + s * l, b + 1.8)], 2, 0.5 - 0.7 * (s > 0), 1.2, dark=0.3, thin=0.55, pal=0)
        n = max(5, int(y * 0.46 / 1.7))
        for i in range(n):                                                                                                          # the spike: a flower to each side by turns, large below, and buds above
            u = 0.54 + 0.46 * i / (n - 1); (a, b), w = at(u), 2.5 * (1 - i / (n - 0.2)) ** 0.75; s = -1 if i % 2 else 1
            for (dx, r, l) in ((-w * 0.62, 0.62 * w + 0.35, 0.9), (w * 0.62, 0.62 * w + 0.35, -0.7)) if w > 1.0 else ((0.25 * s, 0.75, 0.2 + 0.4 * (i % 2)),): p.disc(a + dx, b + 0.5 * s * (dx > 0), r, 1, light=l + 0.5 * (i % 2) - 0.2)
    return p.rim().sheet(GREEN, ROSE)


def shoot(seed=0):
    """A shoot, a day or two old."""
    p = Plant(24, 24, 8)
    for k, (x, y) in enumerate(((-2.6, 4.4), (2.8, 3.8), (0.2, 6.2))[: 2 + seed % 2]): p.leaf([(x * 0.2, 0), (x * 0.5, y * 0.7), (x, y)], 2, 0.7 - 0.4 * (k == 1), 1.0, dark=0.2, thin=0.6)
    return p.rim().sheet(GREEN)


if __name__ == "__main__":
    import time
    from PIL import Image
    from wonderkit import sprite
    t = time.time(); W, H = 420, 292; im = np.zeros((H, W, 3), F); im[:] = np.array([56, 47, 47], F); yy, xx = np.mgrid[0:H, 0:W]; im += (4 * (field(xx * 1.0, yy * 1.0, 6, 3) - 0.5))[..., None]
    def lay(s, x, y, dim=0.92):
        if getattr(s, "cast", None) is not None and hasattr(s.cast, "shape"): pass
        ys, xs = np.nonzero(s.on); V, U = ys - s.oy + y, xs - s.ox + x; ok = (V >= 0) & (V < H) & (U >= 0) & (U < W); c = s.rgb[ys, xs].astype(F); k = getattr(s, "kind", np.zeros(s.on.shape))[ys, xs] == 1; im[V[ok], U[ok]] = (c * np.where(k[:, None], 1.0, dim))[ok]
    lay(snag(0), 40, 96); lay(snag(1), 90, 96); lay(snag(2), 136, 96); lay(hearth(), 220, 104); lay(snag(0, 0.0), 340, 60); lay(snag(1, 0.0), 384, 60); [lay(stump(k, float(k != 1)), 324 + 34 * k, 108) for k in range(3)]; lay(sprite("sprites/explorer-South-0.*.png"), 286, 104)
    rows = ["###########################", "##....####.....#####...####", "#......##.......###.....###", "#...........#..............", "#..........###............#", "##........####..........###", "###########################"]
    g = np.array([[c == "#" for c in r] for r in rows] + [[False] * 27] * 5); rgb, on, lit = wall(g, ~g, heat=lambda x, y: np.clip((x - 10) / 16.0, 0, 0.35), green=lambda x, y: np.clip(0.9 - x / 12.0, 0, 0.9)); im[176:176 + 112, :420][on[:112, :420]] = rgb[:112, :420][on[:112, :420]] * 0.95
    for k in range(6): lay(fireweed(k), 30 + 26 * k, 166)
    for k in range(4): lay(shoot(k), 196 + 18 * k, 160)
    for k in range(3): lay(sprite("sprites/fern-%d.*.png" % k), 280 + 24 * k, 160)
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * 4, H * 4), 0).save(sys.argv[1]); print("%.0f s" % (time.time() - t))
