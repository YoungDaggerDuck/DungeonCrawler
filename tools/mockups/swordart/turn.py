# A sword's picture turned any way: made eight times as large first by the old rule for pixels (each corner takes its neighbours' colour where they agree), so that its edges stay clean, then each pixel is what most of it is.
import math

import numpy as np
from lattice import hexs, rgb


def larger(a):
    """Twice as large: EPX. `a` holds colours as whole numbers, -1 for nothing."""
    p = np.pad(a, 1, constant_values=-1); u, d, l, r = p[:-2, 1:-1], p[2:, 1:-1], p[1:-1, :-2], p[1:-1, 2:]; h, w = a.shape; o = np.empty((h * 2, w * 2), a.dtype)
    e = a
    o[0::2, 0::2] = np.where((l == u) & (l != d) & (u != r), u, e); o[0::2, 1::2] = np.where((u == r) & (u != l) & (r != d), r, e)
    o[1::2, 0::2] = np.where((d == l) & (d != r) & (l != u), l, e); o[1::2, 1::2] = np.where((r == d) & (r != u) & (d != l), d, e); return o


class Blade:
    """A sword to be swung: its picture, where on it the hand is, and how far from there to its point (pixels)."""
    def __init__(s, art, held=11, tip=None):
        s.art = art; im = np.full((art.h + 4, art.w + 4), -1, int); pal = {}
        for layer in (art.rims, {k: v[0] for k, v in art.px.items()}):
            for (x, y), c in layer.items():
                if -2 <= x < art.w + 2 and -2 <= y < art.h + 2: r, g, b = rgb(c); im[y + 2, x + 2] = r * 65536 + g * 256 + b
        s.small = im; big = im
        for _ in range(3): big = larger(big)
        s.big = big; x, y = art.xy(held - held % 2, 0); s.hx, s.hy = x + 2.5, y + 2.5; a = max((art.ac(x, y)[0] for x, y in art.px), default=60); s.long = (a - held) / math.sqrt(2); s.cache = {}

    def turned(s, deg, size=1.0, mirrored=False):
        """(picture as colours, how far its held pixel is from its corner): pointing `deg` degrees (0 to the right, 90 down). As drawn it points up and to the left: -135."""
        key = (round(deg / 3) * 3 % 360, round(size, 2), mirrored)
        if key in s.cache: return s.cache[key]
        deg = key[0]; R = int(s.long * max(1, size) + 14); n = 2 * R + 1; sub = (np.arange(3) - 1) / 3.0; g = np.arange(n) - R
        X = g[None, :, None, None] + sub[None, None, None, :]; Y = g[:, None, None, None] + sub[None, None, :, None]; X, Y = np.broadcast_arrays(X, Y)
        t = math.radians(deg); al = X * math.cos(t) + Y * math.sin(t); ac = -X * math.sin(t) + Y * math.cos(t); al = al / size
        if mirrored: ac = -ac
        b = math.radians(-135); ox = al * math.cos(b) - ac * math.sin(b); oy = al * math.sin(b) + ac * math.cos(b)
        ix = np.floor((ox + s.hx) * 8).astype(int); iy = np.floor((oy + s.hy) * 8).astype(int); H, W = s.big.shape; ok = (ix >= 0) & (ix < W) & (iy >= 0) & (iy < H); v = np.where(ok, s.big[np.clip(iy, 0, H - 1), np.clip(ix, 0, W - 1)], -1)
        v = v.transpose(0, 1, 2, 3).reshape(n, n, 9); out = np.zeros((n, n, 4), np.uint8)
        on = (v >= 0).sum(-1) >= 5
        for yy, xx in zip(*np.nonzero(on)):
            q = v[yy, xx]; q = q[q >= 0]; c, k = np.unique(q, return_counts=True); m = k.max(); best = c[k == m]; col = v[yy, xx, 4] if v[yy, xx, 4] in best else best[0]; out[yy, xx] = (col >> 16, col >> 8 & 255, col & 255, 255)
        s.cache[key] = (out, R); return s.cache[key]
