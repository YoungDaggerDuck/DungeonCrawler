# What warm water builds of itself (27 December 2026; for the border of moss and ash, borderland.py). Water that comes up hot is full of stone, and leaves it wherever it runs over: a pale lip, another below it, a curtain of drips down every side. What lives in it is coloured by how warm it is: rust and gold at the edge, green farther in, and blue where nothing lives.
# Three things are made of it: a block of the cave's wall (`wall`), its top all shallow basins, some full and some dry; a basin on a tile of its own (`bowl`); and the great terrace (`terrace`), basin under basin, each running over into the next.
#
#   python3 -W ignore tools/mockups/sinter.py out.png          all of it, large, beside the explorer

import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import field  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402
from solid import F, seen  # noqa: E402

LIME = ramp("#54474a", "#6d5c59", "#8b766c", "#aa9382", "#c7b09a", "#dfcbb2", "#f0e2ca", "#fbf3e0")
RUSTY = ramp("#4e2e2c", "#6e3d32", "#93523a", "#b56d44", "#d08f55", "#e6b371", "#f4d59c")
WATER = ramp("#8e4128", "#c06c34", "#dda24c", "#cfc470", "#86b880", "#3fa594", "#238b9b", "#1a7195", "#155480")


def tones(r, t): return np.asarray(r, F)[np.clip(np.round(t), 0, len(r) - 1).astype(int)]


def smooth(a, b, x): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)


def shining(s, kind=2):
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:] = s.on & (s.kind == kind); o.rgb[:] = s.rgb; return o


def tiers(basins, wide, back, front, high, seed=0, base=1.55):
    """A picture of basins that stand on the ground, each (x, y, how wide, how deep, how high its rim is, whether it is full), one skin where they touch."""
    B = basins; round_ = lambda x, y, b, k: np.hypot((x - b[0]) / b[2], (y - b[1]) / b[3]) * (1 - 0.045 * np.cos(5 * np.arctan2((y - b[1]) / b[3], (x - b[0]) / b[2]) + 1.7 * k + seed) - 0.03 * np.cos(9 * np.arctan2((y - b[1]) / b[3], (x - b[0]) / b[2]) + 2.6 * k))
    def each(x, y, z):
        D, K, R = np.full(x.shape, 99.0, F), np.zeros(x.shape, int), np.zeros(x.shape, F)
        for k, b in enumerate(B):
            r = round_(x, y, b, k); q = (r - 1) * min(b[2], b[3]); down = b[4] - z; out = 1.1 * np.sqrt(np.clip(down, 0, 60) / 6.0) + 0.55 * np.cos(np.arctan2(y - b[1], x - b[0]) * round(b[2] * 1.15) + k) * np.clip(down / 3, 0, 1); d = np.maximum(q - out, z - b[4]) * 0.80      # it broadens toward its foot, in drips
            d = np.maximum(d, -np.maximum(q + 1.9, (b[4] - 1.8) - z)); m = d < D; D[m], K[m], R[m] = d[m], k, q[m]                                                                                                                                                                     # and is hollow on top
        return D, K, R
    f = lambda x, y, z: each(x, y, z)[0]
    def dress(x, y, z, n):
        D, K, R = each(x, y, z); b = np.array(B, F)[K]; top = n[:, 2] > 0.75; floor_ = top & (R < -1.4) & (z < b[:, 4] - 0.9); full = floor_ & (b[:, 5] > 0.5); deep = -R / 1.55 + 0.9 * (field(x * 1.0 + 40, y * 1.0 + 40, 6, 41 + seed) - 0.5) - 0.7; down = b[:, 4] - z; a = np.arctan2(y - b[:, 1], x - b[:, 0])
        t = np.where(top, 0.7, 0.0) + 0.5 * (~top & (down < 1.4)) - 0.050 * np.clip(down, 0, 20) + 0.9 * (field(a * b[:, 2] * 0.9 + 50, z * 0.20 + 50, 2.6, 42 + seed) - 0.5); which = np.zeros(len(x), int)
        rust = ~top & (field(a * b[:, 2] * 0.55 + 70, z * 0.10 + 70, 3.4, 43 + seed) + 0.012 * down > 0.60); t = np.where(rust, t + 0.2, t); which = np.where(rust, 1, which); t = np.where(floor_ & ~full, -0.9 + 0.8 * (field(x + 9, y + 9, 3.4, 44) - 0.5), t)
        t = np.where(full, deep - base - 1.3, t); which = np.where(full, 2, which); return t, which
    return seen(f, wide, back, front, high, [LIME, RUSTY, WATER], dress, base=base, sun=2.7, fill=1.4, close=1.3)


def bowl(seed=0, full=True):
    """One basin on a tile of its own."""
    r = 6.2 + 1.2 * h(seed, 1, 45); up = 5.0 + 3.5 * h(seed, 2, 45); more = [(6.4 * (1 if h(seed, 3, 45) > 0.5 else -1), -4.6, 3.6, 3.0, up * 0.5, float(full))] if h(seed, 4, 45) > 0.45 else []; return tiers([(0, -8.0, r, r * 0.86, up, float(full))] + more, 30, 20, 5, 14, seed)


def terrace(seed=0):
    """The great one: some four tiles across and three deep. Water comes up in the highest and runs over into the next below, and the next, down to the ground."""
    B = [(2, -34, 13, 9.5, 27, 1), (-15, -31, 9.5, 7.5, 21, 1), (17, -29, 9.0, 7.5, 19, 1), (-4, -22, 11.5, 8.0, 17, 1), (12, -19, 9.5, 7.0, 12.5, 1), (-20, -20, 9.0, 7.0, 12, 1), (-9, -11.5, 10.0, 6.6, 8.0, 1), (24, -18, 7.5, 6.0, 8, 1), (5, -8.5, 8.6, 5.8, 5.6, 1), (-25, -10.5, 7.0, 5.4, 5.4, 1), (18, -8.5, 6.6, 5.0, 4.4, 1)]
    return tiers(B, 84, 50, 10, 34, seed)


def vent(k=0):
    """A chimney of it, open at its top; now and then it breathes."""
    H = 11 + 5 * h(k, 1, 46); f = lambda x, y, z: np.maximum(np.maximum((np.hypot(x, (y + 6.5) / 0.9) - (3.2 + 4.6 * (1 - np.clip(z / H, 0, 1)) ** 1.4 + 0.5 * np.cos(np.arctan2(y + 6.5, x) * 7 + k))) * 0.8, z - H), -np.maximum(np.hypot(x, (y + 6.5) / 0.9) - 2.0, (H - 6) - z))
    def dress(x, y, z, n): a = np.arctan2(y + 6.5, x); inside = (np.hypot(x, y + 6.5) < 2.5) & (z < H - 0.6); rust = field(a * 5 + 50, z * 0.14 + 50, 3.0, 47 + k) > 0.60; return np.where(inside, -2.6, 0.7 * (n[:, 2] > 0.75) - 0.05 * (H - z) + 0.8 * (field(a * 6 + 20, z * 0.3 + 20, 2.6, 48 + k) - 0.5)), np.where(rust & ~inside, 1, 0)
    return seen(f, 24, 16, 5, int(H) + 3, [LIME, RUSTY, WATER], dress, base=1.55, sun=2.7, fill=1.4, close=1.3)


# ------------------------------------------------------------------------------------------------------------ the wall

MOSS = ramp("#23382c", "#2d4c30", "#3b6436", "#517d3e", "#709b49", "#98bd5c")


def wall(tiles, open_, seed=0, full=0.40, green=None):
    """
    The picture of a wall of it on `tiles`, as the game draws a block (a front a tile high on its own tile, the top half a tile up the screen): basins side by side, one to a tile and small ones in the corners between, each with its lip, some full and some dry; those in front let their drips down to the ground.
    Gives colours, which pixels are its own, and how much each shines.
    """
    th, tw = tiles.shape; H, W = th * 16, tw * 16; big = lambda m: np.repeat(np.repeat(m, 16, 0), 16, 1); O = big(open_); rgb, on, lit = np.zeros((H, W, 3), F), np.zeros((H, W), bool), np.zeros((H, W), F)
    is_ = lambda x, y: 0 <= int(y) < th and 0 <= int(x) < tw and tiles[int(y), int(x)]
    free = lambda x, y: 0 <= int(y) < th and 0 <= int(x) < tw and open_[int(y), int(x)]
    B = []
    for y in range(th):
        for x in range(tw):
            if not tiles[y, x]: continue
            k = lambda n: h(x, y, n + seed); front = free(x, y + 1); r = 7.6 + 2.6 * k(51); B.append((y * 16 + 7.0 + (1.2 if front else 3.0 * (k(52) - 0.5)), x * 16 + 8 + 2.6 * (k(53) - 0.5), r, 11.5 + 3.0 * k(54) - 2.5 * (not front), x, y, 0))
            for n, (a, b) in enumerate(((0.0, 0.0), (0.0, 13.0))):                                                                  # a small one where four tiles meet, and one at the foot between two in front
                if n == 1 and not (front and k(56) < 0.75) or n == 0 and not (is_(x - 1, y) and k(55) < 0.8): continue
                B.append((y * 16 + b + 1.0, x * 16 + a + 1.5 * (k(57 + n) - 0.5), 4.4 + 1.4 * k(59 + n), (8.5 if n == 0 else 5.5) + 2.5 * k(61 + n), x, y, 1 + n))
    fy, fx = np.mgrid[0:H, 0:W].astype(F); front_ = big(tiles & np.vstack([open_[1:], np.zeros((1, tw), bool)])); down = fy % 16; row = np.floor(fy / 16) * 37.0; rib = field(fx, row + fy * 0.05, 2.6, 72 + seed); swell = field(fx, row, 8.0, 73 + seed); rust = field(fx * 0.8, row + fy * 0.05, 4.2, 74 + seed) + 0.010 * down > 0.66; ledge = (down + 2.6 * swell * 2 + 1.0 * np.sin(fx * 0.8)) % 6.0
    t = 3.7 + 2.4 * (rib - 0.5) + 2.0 * (swell - 0.5) - 0.10 * down + (0.9 * (ledge < 1.2) - 0.8 * ((ledge >= 1.2) & (ledge < 2.4))) * (down > 5) - 0.8 * (down > 14.4); rgb[front_] = np.where(rust[..., None], tones(RUSTY, t - 0.2), tones(LIME, t))[front_]; on |= front_
    heads = np.zeros((H, W), np.uint8)
    for (cy, cx, r, up, x, y, n) in B: cv2.ellipse(heads, (int(cx), int(cy - up)), (int(r), int(r * 0.84)), 0, 0, 360, 1, -1)
    under = (cv2.morphologyEx(heads, cv2.MORPH_CLOSE, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (13, 13))) > 0) & ~front_ & ~on; rgb[under] = tones(LIME, 1.2 + 1.2 * (field(fx, fy, 5, 75) - 0.5))[under]; on |= under                       # and between two basins it is the same stone
    for (cy, cx, r, up, x, y, n) in sorted(B):
        key = 100 * n + seed; own, wet, g = h(x, y, 63 + key), h(x, y, 64 + key) < (full if n == 0 else 0.6), green is not None and h(x, y, 65 + key) < green(x, y); ry = r * 0.84; R = int(r + 5); x0, x1 = int(cx) - R, int(cx) + R + 1; y0, y1 = int(cy - up - ry) - 2, int(cy + ry) + 4
        yy, xx = np.mgrid[y0:y1, x0:x1].astype(F); u, v = xx + 0.5 - cx, yy + 0.5 - (cy - up); a = np.arctan2(v / ry, u / r); wob = 1 - 0.05 * np.cos(3 * a + 6 * own) - 0.035 * np.cos(5 * a + 9 * own); q = (np.hypot(u / r, v / ry) * wob - 1) * min(r, ry)
        head = q < 0; down = v - ry * np.sqrt(np.clip(1 - (u / r) ** 2, 0, 1)); flare = r + 0.6 + 0.07 * np.clip(down, 0, 40); s_ = np.clip(u / flare, -1, 1); foot = (up if n == 2 else 3.2 + 3.4 * field(u + 40 * own + 30, np.zeros_like(u), 2.4, 76)) + 1.4 * np.sqrt(np.clip(1 - s_ ** 2, 0, 1)); side = ~head & (np.abs(u) < flare) & (v > 0) & (down >= -0.5) & (down < foot)
        ang = np.arcsin(s_) * r; rib = field(ang * 1.0 + 40 + 31 * own, down * 0.10 + 40, 2.3, 66 + n); rust = field(ang * 0.7 + 80 + 17 * own, down * 0.07 + 80, 3.6, 67) + 0.012 * down > 0.68; ledge = (down + 1.6 * np.sin(ang * 0.9 + 6 * own) + 2.0 * own) % 5.6
        t = 3.5 - 1.5 * s_ - 0.5 * np.abs(s_) ** 3 + 2.4 * (rib - 0.5) - 0.085 * np.clip(down, 0, 30) + 1.5 * (down < 1.3) - 0.9 * ((down >= 1.3) & (down < 2.6)) + (0.9 * (ledge < 1.2) - 0.8 * ((ledge >= 1.2) & (ledge < 2.4))) * (down > 2.8); c = np.where(rust[..., None] & (down > 1.3)[..., None], tones(RUSTY, t - 0.2), tones(LIME, t)); shine = np.zeros_like(u)
        rim = -q; far_ = (v < 0); tr = 4.7 + 0.7 * (own - 0.5) + 0.9 * (u / r + v / ry < -0.5) - 0.8 * (u / r + v / ry > 0.7); inside = rim > 1.9; ti = 2.7 + 0.8 * (own - 0.5) + 1.2 * (field(xx, yy, 4.4, 68) - 0.5) - 1.3 * (far_ & (rim < 3.4)) + 0.6 * (~far_ & (rim < 3.2)); ch = np.where(inside[..., None], tones(LIME, ti), tones(LIME, tr))
        if wet: deep = (rim - 1.9) / 1.15 + 0.9 * (field(xx, yy, 5, 69) - 0.5) + 1.3 + 0.9 * own; ch = np.where(inside[..., None], tones(WATER, np.clip(deep, 1, 5.6)) * 0.94, ch); shine = np.where(inside & head, 0.22, 0.0)
        if g:                                                                                                                      # moss has it: over its lip and a little way down, unless there is water in it
            m = field(xx, yy, 3.2, 70); tm = 2.4 + 2.4 * (m - 0.5) + 1.0 * (~inside & (u / r + v / ry < -0.4)) - 1.0 * (u / r + v / ry > 0.8); ch = np.where((~inside | (not wet))[..., None], tones(MOSS, tm), ch); hang = 1.0 + 5.0 * field(ang + 20, down * 0 + 9 * own, 2.6, 71); c = np.where((down < hang)[..., None], tones(MOSS, 2.2 - 0.28 * down - s_), c)
        for (m, col, li) in ((side, c, np.zeros_like(u)), (head, ch, shine)):
            m = m & (yy >= 0) & (yy < H) & (xx >= 0) & (xx < W)
            if n != 1 or True: b, a_ = np.nonzero(m); rgb[b + y0, a_ + x0], on[b + y0, a_ + x0], lit[b + y0, a_ + x0] = col[b, a_], True, li[b, a_]
    near_ = np.vstack([O[16:], np.zeros((16, O.shape[1]), bool)]) | O; far = cv2.distanceTransform((~near_).astype(np.uint8), cv2.DIST_L2, 5); gloom = np.clip(1.0 - np.round((far - 17.0) / 1.6) / 6.0, 0, 1); return rgb * gloom[..., None], on, lit * gloom


if __name__ == "__main__":
    import time
    from PIL import Image
    from wonderkit import sprite
    t = time.time(); W, H = 432, 256; yy, xx = np.mgrid[0:H, 0:W]; im = np.zeros((H, W, 3), F); im[:] = np.array([80, 68, 62], F); im += (5 * (field(xx * 1.0, yy * 1.0, 5, 3) - 0.5))[..., None]
    def lay(s, x, y, dim=0.95):
        ys, xs = np.nonzero(s.on); V, U = ys - s.oy + y, xs - s.ox + x; ok = (V >= 0) & (V < H) & (U >= 0) & (U < W); c = s.rgb[ys, xs].astype(F); im[V[ok], U[ok]] = (c * dim)[ok]
    rows = ["###########################", "###########################", "###########################", "####.......####....########", "###.........##......#######", "##..................####..#", "##.......##..........##...#", "#........###..............#", "#.........##..............#", "#.........................#", "##.......................##", "##......................###", "###....................####", "####..................#####", "###########################", "###########################"]
    g = np.array([[c == "#" for c in r] for r in rows]); rgb, on, lit = wall(g, ~g, green=lambda x, y: np.clip(0.9 - x / 14.0, 0, 0.9)); im[on] = rgb[on] * 0.95
    lay(terrace(), 292, 178); lay(sprite("sprites/explorer-South-0.*.png"), 200, 190); [lay(bowl(k, k != 3), 60 + 34 * k, 208) for k in range(5)]; [lay(vent(k), 66 + 30 * k, 160) for k in range(3)]
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * 3, H * 3), 0).save(sys.argv[1]); print("%.0f s" % (time.time() - t))
