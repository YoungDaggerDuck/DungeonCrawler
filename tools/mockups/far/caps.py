# The mushrooms of the Underglow, gone over on 1 January 2027 (the owner: "take a round realle reviewing and stress testing all designs etc."). What was there was bright and round with hard white dots, as toys have them. These are caps of soft skin: a boss in the middle, folds that run out to a wavy edge, pale scales torn and lifting off the crown, and light that comes from the gills under
# them: it shows as a line along the edge, falls on the stalk and hangs in drops. A parasol, a bell and a pair, as high as trees; the same in little.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/far/caps.py <out.png> [great|middling|small|puff]

import os
import sys

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__)); MOCK = os.path.dirname(HERE); sys.path[:0] = [HERE, MOCK]
import numpy as np  # noqa: E402
from brush import field  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402
from solid import join, limbs, seen  # noqa: E402

F = np.float64
SKIN = dict(blue=ramp("#1c2c52", "#283f72", "#375a94", "#4d7eb4", "#70a6ce", "#9ccbe2", "#cfeaf2"), violet=ramp("#2a214e", "#3f3373", "#594b98", "#786ab8", "#9c8cd2", "#c2b4e6", "#e6dcf6"), teal=ramp("#143843", "#1d5057", "#296c6c", "#3f9084", "#68b59c", "#9cd6ba", "#d4f2e0"), rose=ramp("#432043", "#642e5a", "#894374", "#b0618e", "#d088a8", "#e8b2c6", "#f8dce4"))
SCALE = dict(blue=ramp("#5d7ba6", "#86a8c8", "#b3d2e2", "#dcf0f4"), violet=ramp("#7c70ac", "#a497cc", "#cbc0e6", "#ece4f6"), teal=ramp("#5b9690", "#88bbac", "#b6dac8", "#dff4e6"), rose=ramp("#a06f94", "#c698b0", "#e4c0cc", "#f8e4e8"))
GLOW = dict(blue=ramp("#57c4ee", "#9ae8ff", "#e6fdff"), violet=ramp("#a67cf6", "#cfb0ff", "#f4e8ff"), teal=ramp("#4fdcb8", "#98fbdc", "#e8fff6"), rose=ramp("#ff82b8", "#ffb4d2", "#ffeaf2"))
LITSTEM = dict(blue=ramp("#55709c", "#7ba0c4", "#a8d0e4", "#d8f2fa"), violet=ramp("#6f609e", "#9784c6", "#bfabe6", "#e4d6fa"), teal=ramp("#4c8084", "#70aca2", "#9cd6c0", "#d2f6e4"), rose=ramp("#8c5c86", "#b884a6", "#dcacc4", "#f6d6e2"))
STEM = ramp("#4a4666", "#615d7f", "#7d7a99", "#9d9ab2", "#bebccc", "#dedbe2", "#f4f1f2")
Y0 = -6.0


def cap(at, R, H, sag, seed, bell=False):
    """A cap: where its middle lies, how broad and how high it is, and how far its edge hangs. Gives its skin, and for a place on it how far out it is, which way, and how far over its edge."""
    cx, cy, cz = at; j = [h(seed, k, 31) * 6.2832 for k in range(4)]
    def polar(x, y): u, v = x - cx, (y - cy) / .92; return np.hypot(u, v) + 1e-6, np.arctan2(v, u)
    def edge(th): return R * (1 + .035 * np.cos(3 * th + j[0]) + .025 * np.cos(5 * th + j[1]) + .018 * np.cos(9 * th + j[2]))
    def hang(th): return cz - sag * (.5 + .5 * np.cos(4 * th + j[3]) * .6 + .2 * np.cos(7 * th + j[1]))
    def f(x, y, z):
        r, th = polar(x, y); q = r / edge(th); up = np.clip(1 - q ** (1.55 if bell else 2.1), 0, 1) ** (.80 if bell else .62) + (0 if bell else .14 * np.exp(-(q / .24) ** 2)); top = hang(th) + H * up + (1.5 * np.exp(-(r / 3.0) ** 2) if bell else 0)
        slope = .55 if not bell else .42; return np.maximum(np.maximum((z - top) * slope, (q - 1) * R * .72), (hang(th) - 1.4 - z))
    return f, polar, edge, hang


def one(k, parts, wide, back, high, seed, fine=3):
    """The picture of one or more that stand together: parts of (cap, its stalk as limbs, how thick, whether it has a skirt)."""
    made = []
    for n, (c, stalk, thick, skirt) in enumerate(parts): made.append((cap(*c, seed + n * 5), c, stalk, thick, skirt))
    def stalks(x, y, z):
        d = np.full(np.shape(x), 99.)
        for (_, c, stalk, thick, skirt) in made:
            d = np.minimum(d, limbs((x, y, z), stalk, 1.4))
            if skirt: sx, sy, sz, sr = skirt; r, th = np.hypot(x - sx, (y - sy) / .92), np.arctan2(y - sy, x - sx); fall = sz - .34 * (r - thick) - .5 * np.cos(th * 6 + seed); d = np.minimum(d, np.maximum(np.abs(z - fall) - .7, (r - sr * (1 + .06 * np.cos(th * 5 + seed))) * .8))
        return d
    f = lambda x, y, z: np.minimum(stalks(x, y, z), np.minimum.reduce([m[0][0](x, y, z) for m in made]))
    def dress(x, y, z, n):
        t, which = np.zeros(np.shape(x)), np.zeros(np.shape(x), int); under = np.full(np.shape(x), 99.)
        for (_, c, stalk, thick, skirt) in made: under = np.where(np.hypot(x - c[0][0], (y - c[0][1]) / .92) < c[1] * 1.05, np.minimum(under, np.maximum(c[0][2] - z, -9)), under)
        which[:] = 3; near = (under < 13) & (under > -4); which[near] = 4; t[near] += 1.5 * np.clip(1 - under[near] / 13, 0, 1) - .6; t -= .5 * (np.abs(np.mod(x * .9 + 40, 2.6) - 1.3) < .3)
        for m, ((g, polar, edge, hang), c, _, _, _) in enumerate(made):
            on = g(x, y, z) < .45; r, th = polar(x, y); q = r / edge(th); R, H = c[1], c[2]; bell = len(c) > 4 and c[4]; s_ = seed + m * 5
            own = np.where(on, .0, 0); many = max(9, int(R * .95)); fold = np.cos(th * many + 2.2 * field(np.cos(th) * 2 + 9, np.sin(th) * 2 + 9, 1.0, s_)); own = own - .95 * ((fold < -.72) & (q > (.50 if bell else .66))) + .45 * ((fold > .6) & (q > (.55 if bell else .72))) - .55 * np.exp(-((q - .0) / .30) ** 2) + .35 * np.clip((q - .55) / .4, 0, 1)
            scale, lift = np.zeros(np.shape(x), bool), np.zeros(np.shape(x), bool)
            for ring, (at, many_, long) in enumerate((((.17, 4, .13), (.37, 8, .13), (.57, 12, .11), (.75, 15, .08)) if not bell else ((.22, 4, .12), (.42, 6, .12), (.62, 8, .10))) if R > 12 else ((.0, 1, .20), (.48, 6, .13))):
                cell = np.floor((th / 6.2832 + .5 + .37 * ring + .11 * (s_ % 7)) * many_); a = (th / 6.2832 + .5 + .37 * ring + .11 * (s_ % 7)) * many_ - cell - .5; w1, w2, w3 = (np.vectorize(lambda c_, m=m_: h(int(c_), ring + 5 * m, s_))(cell) for m_ in range(3)); mid = at + .05 * (w1 - .5); d = ((q - mid) / (long * (.75 + .5 * w2))) ** 2 + (a / (.30 + .12 * w3)) ** 2; there = w2 > (.10 if ring < 2 else .24 + .10 * ring)
                if at == 0: d = (q / .20) ** 2; there = np.ones(np.shape(x), bool)
                scale |= on & there & (d < 1); lift |= on & there & (((q - mid - .055 * 21 / max(R, 8)) / (long * (.75 + .5 * w2))) ** 2 + (a / (.30 + .12 * w3)) ** 2 < 1)
            lift &= ~scale
            # pores near its edge, each a grain of light; and the skin there so thin that the light is in it
            n_ = max(5, int(R * .62)); c_ = np.floor((th / 6.2832 + .5) * n_); a = ((th / 6.2832 + .5) * n_ - c_ - .5) * 6.2832 * R * .8 / n_; w4 = np.vectorize(lambda v_: h(int(v_), 9, s_))(c_); at = .70 + .13 * w4; pore = on & (np.hypot(a + 1.6 * (w4 - .5), (q - at) * R) < (1.05 if R > 9 else .72)) & (w4 > (.22 if R > 12 else .58)) if not bell else np.zeros(np.shape(x), bool); own = own + (.9 if R > 12 else .5) * np.clip((q - .80) / .2, 0, 1)
            rim = on & (z < hang(th) + (1.0 if R > 12 else .35) + .35 * np.cos(th * many)) & (q > .80); t = np.where(on, own, t); which = np.where(on, 0, which)
            if not bell: t = np.where(scale, t - 1.35, t); t = np.where(lift, t + .55, t)
            t = np.where(rim | pore, 0, t); which = np.where(rim, 2, np.where(pore, 1, which))
        return t, which
    ramps = [SKIN["blue"], SCALE["blue"], GLOW["blue"], STEM, LITSTEM["blue"]]; s = seen(f, wide, back, 12, high, ramps, dress, fine=fine, base=.55, sun=3.9, fill=1.2, close=1.5, shade=.46, cast=False, stride=.72, steps=130); return s


def coloured(s, of, k, drops=()):
    """The same in a colour, its edge lit: brightest in front, where the gills look at us."""
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:] = s.on; T = s.tone; sets = [SKIN[of], SCALE[of], GLOW[of], STEM, LITSTEM[of]]
    for n, r in enumerate(sets):
        m = s.on & (s.kind == n); R = np.asarray(r, F); v = np.clip(T - (1 if n in (1, 4) else 0), 0, len(R) - 1) if n != 2 else None
        if n == 2: a = np.argwhere(m); continue
        o.rgb[m] = R[v[m].astype(int)]
    G = np.asarray(GLOW[of], F); lit = np.zeros_like(s.on); rim = s.on & (s.kind == 2)
    for a, b in np.argwhere(s.on & (s.kind == 1)): o.rgb[a, b] = G[1 if s.kind[a - 1, b] == 1 or s.kind[a, b - 1] == 1 else 0]; lit[a, b] = True
    for a, b in np.argwhere(rim): below = not s.on[a + 1, b] or s.kind[a + 1, b] >= 3; o.rgb[a, b] = G[1 if below else 0]; lit[a, b] = True
    for a, b in np.argwhere(rim):
        if h(int(b) // 2, k, 77) < .16 and (not s.on[a + 1, b] or s.kind[a + 1, b] >= 3): o.rgb[a, b] = G[2]
    for x, long in drops:                                                                                  # (light that has gathered and hangs from it)
        b = s.ox + x; at = np.nonzero(rim[:, b])[0]
        if len(at) == 0: continue
        a = at.max() + 1
        for n in range(long): o.on[a + n, b] = True; o.rgb[a + n, b] = G[0 if n < long - 2 else 1]; lit[a + n, b] = True
        o.on[a + long, b] = True; o.rgb[a + long, b] = G[2]; lit[a + long, b] = True
    o.lit = lit; return o


SHAPES = {}


def shape(kind, k):
    if (kind, k) in SHAPES: return SHAPES[kind, k]
    if kind == "great":
        if k == 0: P = [(((0, Y0, 32), 21, 6.5, 2.4), [(0, Y0, -2, 6.4), (-.6, Y0, 5, 4.8), (.8, Y0, 18, 3.7), (0, Y0, 34, 3.5)], 3.6, (.5, Y0, 24, 8.2)), (((-15, Y0 + 7, 11), 7.6, 3.4, 1.0), [(-12, Y0 + 6, -2, 2.6), (-14, Y0 + 7, 5, 1.8), (-15, Y0 + 7, 11, 1.6)], 1.6, None)]; q = (62, 40, 62)
        elif k == 1: P = [(((0, Y0, 27), 14.5, 24, 3.4, True), [(0, Y0, -2, 6.2), (.6, Y0, 6, 4.6), (-.4, Y0, 16, 3.8), (0, Y0, 30, 3.6)], 3.8, None), (((12.5, Y0 + 6, 11), 6.4, 10.5, 1.6, True), [(10, Y0 + 5, -2, 2.6), (12, Y0 + 6, 5, 1.8), (12.5, Y0 + 6, 12, 1.6)], 1.6, None)]; q = (52, 30, 66)
        else: P = [(((-8, Y0 - 1, 36), 15.5, 5.6, 2.0), [(0, Y0, -2, 6.8), (-1.6, Y0, 7, 4.6), (-6, Y0 - 1, 20, 3.3), (-8, Y0 - 1, 37, 3.0)], 3.1, (-6.6, Y0 - 1, 26, 6.6)), (((11, Y0 + 2, 23), 12.4, 4.6, 1.6), [(1, Y0, -2, 6.0), (4, Y0 + 1, 7, 3.8), (9.5, Y0 + 2, 15, 2.8), (11, Y0 + 2, 24, 2.6)], 2.7, None)]; q = (62, 34, 64)
    elif kind == "middling":
        if k == 0: P = [(((-2, Y0, 16), 10.5, 3.6, 1.3), [(-1, Y0, -2, 3.6), (-1.6, Y0, 6, 2.4), (-2, Y0, 16, 2.0)], 2.1, None), (((8, Y0 + 4, 7), 5.4, 2.4, .7), [(6.6, Y0 + 3, -2, 2.0), (8, Y0 + 4, 7, 1.3)], 1.3, None)]; q = (34, 22, 30)
        elif k == 1: P = [(((0, Y0, 14), 7.4, 12, 1.8, True), [(0, Y0, -2, 3.4), (.4, Y0, 6, 2.3), (0, Y0, 16, 1.9)], 2.0, None), (((-8, Y0 + 4, 6), 4.2, 6.4, 1.0, True), [(-6.6, Y0 + 3, -2, 1.9), (-8, Y0 + 4, 7, 1.2)], 1.3, None)]; q = (34, 18, 36)
        else: P = [(((-5, Y0, 18), 8.0, 3.0, 1.0), [(-1, Y0, -2, 3.4), (-3.4, Y0, 7, 2.2), (-5, Y0, 18, 1.8)], 1.9, None), (((6, Y0 + 2, 11), 6.6, 2.6, .8), [(0, Y0, -2, 3.2), (4, Y0 + 1, 5, 1.9), (6, Y0 + 2, 12, 1.5)], 1.6, None), (((-9, Y0 + 5, 4), 3.4, 1.8, .4), [(-8, Y0 + 4, -2, 1.5), (-9, Y0 + 5, 4, 1.0)], 1.0, None)]; q = (34, 20, 32)
    else:
        S = [[(-5.4, 0, 7.4, 3.8, 3.2), (.2, -2, 10.4, 4.2, 3.4), (5.6, .6, 6.4, 3.6, 3.0), (-1.6, 3.2, 3.6, 2.8, 2.4)], [(-4.6, -1, 9.4, 4.0, 3.2), (3.8, -1.4, 7.0, 4.0, 3.2), (-.2, 2.6, 4.2, 3.0, 2.4), (7.4, 2.4, 3.2, 2.4, 2.2), (-7.6, 2.8, 3.0, 2.4, 2.0)], [(0, -1.4, 9.0, 4.4, 3.6), (-6.2, 1, 5.4, 3.2, 2.8), (6.2, .6, 7.6, 3.4, 2.8), (2.6, 3.4, 3.2, 2.6, 2.2)]][k]
        P = [(((x, Y0 + y, z), r, t, .6), [(x * .7, Y0 + y, -1.5, 1.5), (x, Y0 + y, z + .5, 1.0)], 1.0, None) for x, y, z, r, t in S]; q = (26, 16, 20)
    SHAPES[kind, k] = one(k, P, q[0], q[1], q[2], 300 + 17 * k + dict(great=0, middling=100, small=200)[kind], fine=3 if kind == "great" else 4); return SHAPES[kind, k]


PUFF = ramp("#564c6c", "#756a8a", "#9a8ea6", "#bfb2be", "#ded2d2", "#f3e9e2", "#fffaf4")
PUFFS = [[(-3.0, 0, 6.2, 4.6, 1), (5.6, 2.8, 4.0, 3.0, 0)], [(.6, -.8, 7.2, 5.2, 1), (-7.2, 2.6, 3.6, 2.7, 0), (7.4, 3.6, 2.9, 2.2, 0)], [(-4.8, .4, 4.8, 3.6, 0), (3.2, -1.6, 5.8, 4.3, 1), (7.6, 3.4, 3.0, 2.3, 0), (-.8, 4.2, 2.8, 2.1, 0)]]


def puff(k):
    """Puffballs: round and pale, as soft as bread, small warts all over them in rows that come together at the top, where the old ones have torn open and what is in them is dark."""
    P = PUFFS[k]
    def parts(x, y, z): return [(x - a, (y - Y0 - b) / .80, z - t * .74, r, t, old) for a, b, r, t, old in P]
    def f(x, y, z):
        d = np.full(np.shape(x), 99.)
        for u, v, w, r, t, old in parts(x, y, z):
            s_ = np.sqrt(u * u + v * v + (w * r / t) ** 2) - r
            if old: hole = np.hypot(u, v) - r * .20 * (1 + .45 * np.cos(5 * np.arctan2(v, u) + k)); s_ = np.maximum(s_, -np.maximum(hole, t * .45 - w))
            d = np.minimum(d, s_)
        return d
    def dress(x, y, z, n):
        t, which = np.zeros(np.shape(x)), np.zeros(np.shape(x), int)
        for m, (u, v, w, r, top, old) in enumerate(parts(x, y, z)):
            on = np.abs(np.sqrt(u * u + v * v + (w * r / top) ** 2) - r) < .6; up = np.arccos(np.clip(w / top, -1, 1)); row = np.floor(up * r / 2.1 + .5); many = np.maximum(3, np.round(6.2832 * np.sin(np.clip(row * 2.1 / r, .2, 3)) * r / 2.3)); a = (np.arctan2(v, u) / 6.2832 + .5 * np.mod(row, 2) / many) * many; wart = (np.abs(np.mod(a, 1) - .5) < .24) & (np.abs(up * r / 2.1 - row) < .26) & (up > .30)
            t = np.where(on & wart, t - 1.15, t)
            if old: rim = np.hypot(u, v) - r * .20 * (1 + .45 * np.cos(5 * np.arctan2(v, u) + k)); t = np.where((rim < 1.1) & (rim > -.2) & (w > 0), t + .7, t); within = (rim < .1) & (w > 0); t = np.where(within, -1.2, t); which = np.where(within, 1, which)
        return t, which
    s = seen(f, 28, 16, 8, 16, [PUFF, ramp("#3a2f4c", "#4a3d5e", "#5e4f72", "#74648a")], dress, fine=4, base=.7, sun=3.9, fill=1.3, close=1.6, shade=.46, cast=False, stride=.7, steps=110); return s


def great(k, of): return coloured(shape("great", k), of, k, ((-12, 2), (-7, 4), (-2, 3), (4, 5), (9, 2)) if k == 1 else ())
def middling(k, of): return coloured(shape("middling", k), of, k)
def small(k, of): return coloured(shape("small", k), of, k)


if __name__ == "__main__":
    from crowns import board
    what = sys.argv[2] if len(sys.argv) > 2 else "great"; big = what == "great"; f = globals()[what]; L = [(f(k), .1) for k in range(3)] if what == "puff" else [(f(k, of), .1) for of in (("blue", "violet") if big else SKIN) for k in range(3)]; print(board(L, sys.argv[1], ground="/tmp/edit/trees/thread.png", apart=62 if big else 34 if what == "middling" else 26, zoom=4 if big else 5, high=92 if big else 52 if what == "middling" else 36))
