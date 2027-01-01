# What stands on the isle of fire, gone over on 1 January 2027 (the owner: "take a round realle reviewing and stress testing all designs etc."): trees that burnt and are not out yet, black glass, and the mouths the ground breathes through. The horned skull stays as it is ("amazing though!!! Leave that as is"); the lava, its rocks and the giant's sword are isles.py and giantsword.py.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/far/ember.py <out.png> [tree|glass|vent]

import os
import sys

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__)); MOCK = os.path.dirname(HERE); sys.path[:0] = [HERE, MOCK]
import random

import numpy as np  # noqa: E402
import stems as S  # noqa: E402
from brush import field  # noqa: E402
from crowns import Boughs  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402

F = np.float64
CHAR = ramp("#2c232a", "#3a2e34", "#4c3d3f", "#63504c", "#7e6960", "#9c877a", "#bba898")
EMBER = ramp("#7c2418", "#b8381a", "#e8601e", "#ff932e", "#ffc552", "#ffeaa0")
TREES = [dict(seed=41, r=5.0, tall=19, lean=2.6, turn=1.5, strands=4, roots=6, deep=.44), dict(seed=42, r=5.2, tall=18, lean=-2.2, turn=-1.5, strands=4, roots=6, deep=.44),
         dict(seed=43, r=7.0, tall=25, lean=2.0, turn=1.3, strands=5, roots=7, deep=.36, thick=.40), dict(seed=46, r=7.2, tall=17, lean=-1.4, turn=-1.4, strands=6, roots=7, deep=.36, thick=.40)]


def burning(s, hot, deep=None):
    """Whatever is hot of it: brightest in the middle of a crack, red toward its ends, and the char beside it warm with it. `deep` says of a place how far down in a hollow it is, where it is in one: the deeper the hotter."""
    T = np.asarray(EMBER, F); n = sum(np.roll(hot, d, (0, 1)).astype(int) for d in ((1, 0), (-1, 0), (0, 1), (0, -1))) + .5 * sum(np.roll(hot, d, (0, 1)).astype(int) for d in ((1, 1), (-1, 1), (1, -1), (-1, -1)))
    near = np.zeros(hot.shape, bool)
    for d in ((1, 0), (-1, 0), (0, 1), (0, -1)): near |= np.roll(hot, d, (0, 1))
    m = s.on & ~hot & near; rgb = np.asarray(s.rgb, F); rgb[m] = rgb[m] * .62 + np.array([150, 52, 26]) * .38
    for a, b in np.argwhere(hot & s.on):
        t = 1.0 + .75 * min(n[a, b], 4) + .9 * (h(int(b), int(a), 5) - .5) if deep is None or deep[a, b] < 0 else deep[a, b] + .8 * (h(int(b) // 2, int(a) // 2, 6) - .5)
        rgb[a, b] = T[int(np.clip(round(t), 0, 5))]
    s.rgb[:] = np.clip(np.round(rgb), 0, 255); s.lit = hot & s.on; return s


def stub(c, x, y, a, long, w, seed):
    """A bough burnt short: it bends once and back, is as good as thick to its end, where it broke, and has one or two stubs of its own."""
    q = lambda k: h(seed, k, 43) - .5; P = [(x, y)]; at = a
    for k, f in enumerate((.42, .34, .24)): at += (.55 * q(k) if k else 0) + (.30 if (k + seed) % 2 else -.30) * (k > 0); P.append((P[-1][0] + np.sin(at) * long * f, P[-1][1] + np.cos(at) * long * f))
    for k, f in ((1, .62), (2, .46)):
        if q(5 + k) > .22: continue
        side = 1 if (k + seed) % 2 else -1; px, py = P[k]; t = a + side * (.95 + .5 * q(8 + k)); c.limb([(px, py), (px + np.sin(t) * long * f * .5, py + np.cos(t) * long * f * .5), (px + np.sin(t * .75) * long * f, py + np.cos(t * .75) * long * f)], w * .62, w * .34)
    c.limb(P, w, w * .52)


def tree(k):
    """A tree that burnt: char in strands, its boughs burnt short, and the fire still in its clefts and at the ends of what is left. Two stand whole, two are snapped off, and glow inside."""
    q = TREES[k]; seed = q["seed"]; snapped = k > 1; made = S.stem(**q, reach=12.8, boughs=1 if snapped else 3); f0, lines, ends, cleft, ax = made; tall, r = q["tall"], q["r"]; y0 = -4.0
    def top(x, y, z): u, v = x - ax(z), (y - y0) / .84; th = np.arctan2(v, u); return tall - .5 - .55 * v + 2.6 * np.abs(np.mod(th * 7 / 6.2832 + seed * .37, 1) * 2 - 1) * (1 + .6 * np.sin(th * 2 + seed)) + 1.6 * np.sin(th * 2 + 2 * seed)
    def f(x, y, z):
        d = f0(x, y, z)
        if not snapped: return d
        R = cleft(x, y, z)[1]; return np.maximum(np.maximum(d, (z - top(x, y, z)) * .6), -np.maximum(R - r * .72, (tall - 11) - z) * .8)
    def dress(x, y, z, n):
        ridge, R, th = cleft(x, y, z); t = lines(x, y, z, n); low = z < 1.0; net = np.abs(field(th * 3.4 + 50, z * .36 + 30, 1.5, seed + 3) - .5); where = field(th * 1.3 + 20, z * .13 + 20, 1.2, seed + 11); hot = (((net < .045) & (where > .50)) | ((ridge < .12) & (where > .42))) & ~low & (z < tall + 3)
        if snapped: inside = (R < r * .82) & (z > tall - 12) & (z < top(x, y, z) - .9) & (n[:, 1] > -.3); hot = hot & ~inside | inside & (z < tall - 2.4 + 1.4 * np.sin(th * 4)); t = np.where(inside & ~hot, t - 1.5, t)
        return t - 1.1 * (ridge < .28) * ~hot, hot.astype(int)
    s = S.seen(f, 50, 12, 12, 46, [CHAR, EMBER], dress, fine=4, base=.75, sun=4.0, fill=1.1, close=1.8, shade=.36, cast=False, stride=.8, steps=100); hot = s.on & (s.kind == 1)
    if snapped:
        rows = np.arange(s.on.shape[0])[:, None] + .5 - s.oy; z = s.near - rows; xs = np.arange(s.on.shape[1])[None] + .5 - s.ox; R = np.hypot(xs - ax(z), (s.near - y0) / .84); deep = np.where((R < r * .86) & (z > tall - 12.5), 5.2 - .62 * (z - (tall - 11)), -1); s.leafy = np.zeros_like(s.on); return burning(s, hot, np.where(hot, deep, -1))
    c = Boughs(100, 96, 12); T = np.asarray(CHAR, F)
    for n, (x, y, a, w) in enumerate(ends):
        if n % 2 == 0 and h(seed, n, 90) < .45: continue
        stub(c, x, y, a * (1.05 if n % 2 else 1.5) + .24 * (h(k, n, 92) - .5), (17 if n % 2 else 11) + 4 * (h(k, n, 93) - .5), w * (1.75 if n % 2 else 1.3), k * 31 + n * 7 + 5)
    o = Sheet(c.W, c.H, c.ox, c.oy); o.on[:] = c.on; o.rgb[c.on] = T[np.clip(np.round(c.t[c.on] - .2).astype(int), 0, 6)]; a, d = np.nonzero(s.on); i, j = a - s.oy + c.oy, d - s.ox + c.ox; o.on[i, j] = True; o.rgb[i, j] = s.rgb[a, d]; HOT = np.zeros_like(o.on); HOT[i, j] = hot[a, d]
    # (the ends of its boughs still glow)
    for a, b in np.argwhere(o.on):
        if o.oy - a > 20 and o.on[max(0, a - 1):a + 2, max(0, b - 1):b + 2].sum() <= 3 + (o.oy - a > 34) and h(int(a), int(b), seed + 8) < .8: HOT[a, b] = True
    o.leafy = np.zeros_like(o.on); return burning(o, HOT)


GLASS = ramp("#231d2c", "#2e2639", "#3d334e", "#534668", "#776896", "#aea2cc", "#f0ecff")
WARM = ramp("#3a2231", "#562a35", "#7e3836", "#b45634")
SHARDS = [   # each: across, along, half as broad, how it leans, which way its cut falls (and how deep), how near
    [(1.0, 28, 6.4, .06, 1, 9, 1), (-7.5, 17, 5.0, -.30, -1, 6, 2), (9.0, 14, 4.6, .34, 1, 5, 2), (-1.0, 9, 5.0, -.06, -1, 3.4, 3), (5.4, 5.5, 3.6, .20, 1, 2.0, 4)],
    [(-4.0, 24, 6.2, -.14, -1, 8, 1), (5.6, 19, 5.4, .18, 1, 7, 2), (-11, 8.5, 3.8, -.42, -1, 3.4, 3), (1.0, 8.5, 5.0, .04, 1, 3.0, 3), (11, 6.5, 3.2, .48, 1, 2.4, 3)],
    [(0, 17, 6.6, -.05, 1, 6, 1), (-8, 10.5, 4.6, -.36, -1, 4, 2), (8, 11.5, 4.4, .32, 1, 4, 2), (1.5, 6, 4.0, .10, -1, 2.2, 3)],
    [(4.4, 32, 6.0, .10, 1, 10, 1), (-5.0, 23, 6.0, -.14, -1, 8, 2), (-12, 11, 4.0, -.40, -1, 4, 3), (12, 13, 4.2, .38, 1, 5, 3), (1, 10, 5.6, 0, 1, 3.4, 4), (-6.4, 5.6, 3.6, -.2, -1, 2.2, 5)],
    [(-2, 13, 6.0, -.16, -1, 5, 1), (6.2, 8.6, 4.8, .26, 1, 3.4, 2), (-9, 5.6, 3.4, -.42, -1, 2.2, 2)],
]


def glass(k):
    """Black glass: shards that stand out of the ground at a slant, each broken off at one, so that it has a side to the light, a side away from it and a cut face that is brightest; a streak of sheen down the lit side, and the fire low in the dark one."""
    s = Sheet(44, 50, 22, 44); yy, xx = np.mgrid[0:50, 0:44]; X, Y = xx - 22 + .5, 44 - yy - .5; T = np.full((50, 44), -1.)
    for n, (x0, long, w, lean, way, cut, near) in enumerate(sorted(SHARDS[k], key=lambda q: q[-1])):
        c, d = np.cos(lean), np.sin(lean); y0 = 1.4 - 1.1 * near; u, v = (X - x0) * c - (Y - y0) * d, (X - x0) * d + (Y - y0) * c; f = np.clip(v / long, 0, 1); half = w * (1.0 - .30 * f) * np.clip(.80 + .2 * v / 4, 0, 1); e = u / np.maximum(half, .5)
        brow = long - cut * np.clip((1 - way * e) / 2, 0, 1) ** 1.15 - (way * e > .72) * 1.2; m = (np.abs(u) < half) & (v > -1.6) & (v < brow); ridge = -.10 * w + .34 * w * way * (f - .4); face = v > brow - (1.6 + .22 * cut) * np.clip(1.25 - np.abs(e), .35, 1)
        t = np.where(u < ridge, 2.5 + .7 * f, 1.0 + .5 * f); t = np.where(u < -half * .74, 1.7 + .6 * f, t); t = np.where(u > half * .70, .7, t); at = (v + 1.1 * u) / long; streak = at - (.50 + .10 * np.sin(n * 2.1 + k)); t = np.where((u < ridge - .4) & (np.abs(streak) < 1.5 / long), 5.0, np.where((u < ridge - .4) & (streak > 0) & (streak < 3.9 / long), 3.9, t))
        t = np.where(face, np.where(way * e > .0, 4.1, 3.2), t); t = np.where(face & (v > brow - .95) & (way * e > -.35), 5.0, t); t = np.where(face & (v > brow - 1.1) & (way * e > .55), 6.0, t); reach = .30 * long + 1.0 * np.sin(u * 1.9 + n); low = (u > ridge + .5) & (u < half * .8) & (v < reach) & (v > .6); o = (np.roll(m, 1, 0) | np.roll(m, 1, 1) | np.roll(m, (1, 1), (0, 1))) & s.on & ~m; T[o] = np.minimum(T[o], .2); s.on |= m; T[m] = np.clip(t, 0, 6)[m]
        W_ = np.asarray(WARM, F); warm = 3.1 * (1 - v / np.maximum(reach, 1)); s.rgb[m] = np.asarray(GLASS, F)[np.clip(np.round(T[m]), 0, 6).astype(int)]; q = m & low; s.rgb[q] = W_[np.clip(np.round(warm[q]), 0, 3).astype(int)]
    G = np.asarray(GLASS, F); dark = s.on & (T <= .25); s.rgb[dark] = G[0]
    for n in range(9):                                                                                      # crumbs of it about its foot
        x, y = int(22 + 15 * (h(k, n, 81) * 2 - 1)), int(44 + 3.4 * (h(k, n, 82) - .35)); r = h(k, n, 83) < .5
        if s.on[y, x] or s.on[y - 1, x]: continue
        s.on[y, x] = True; s.rgb[y, x] = G[4 if r else 2]; s.on[y, x + 1] = True; s.rgb[y, x + 1] = G[1]
        if r: s.on[y - 1, x] = True; s.rgb[y - 1, x] = G[5]
    low = np.nonzero(s.on.any(1))[0].max(); s.oy = low; return s


RINGS = [   # the stones about each mouth: (across, south, which stone, how broad, how high); how broad the mouth is, and where its middle lies
    ([(-6.5, -9, 7, 5, 7), (.5, -11, 19, 5, 9), (7, -9, 16, 5, 6), (-9, -4.5, 22, 4, 5), (9.5, -4, 40, 4, 4), (-5, -.5, 28, 5, 4), (5, .5, 34, 5, 4)], 5.4, -5.6),
    ([(-5, -10, 31, 6, 11), (4, -11, 8, 5, 8), (9, -7, 5, 4, 5), (-9.5, -4, 11, 4, 6), (8, -1, 1, 4, 4), (-3, .5, 40, 5, 4)], 5.0, -5.4),
    ([(-7, -10, 16, 5, 5), (1, -12, 7, 6, 6), (9, -9, 22, 5, 6), (-11, -5, 34, 4, 4), (11.5, -3.5, 13, 4, 4), (-7, .5, 5, 5, 4), (1, 1.5, 28, 4, 3), (7.5, .5, 40, 4, 4)], 7.2, -5.8),
]


COOL = (ramp("#2b232c", "#362b35", "#463843", "#584855", "#6a5966", "#83707c", "#9f8b95", "#baa7ae"), ramp("#54434d", "#6a5661", "#816c77", "#9a858e", "#b5a1a8"))   # the isle's rock where no magma is about it


def vent(k):
    """A mouth the ground breathes through: stones of the isle's own kind pushed up round it, and what is down in it lights them from below: those behind it along their feet, those before it along their backs."""
    import garden
    ring, wide, mid = RINGS[k]; s = Sheet(64, 64, 32, 46); W, H = 64, 64; yy, xx = np.mgrid[0:H, 0:W]; lit = np.zeros((H, W), bool); E = np.asarray(EMBER, F); HEAT = [(np.array([int(c[i:i + 2], 16) for i in (1, 3, 5)], F), m) for c, m in (("#ffb65e", .74), ("#e8743e", .58), ("#c8553a", .42), ("#b04c3c", .24), ("#9c4840", .10))]
    def mouth():
        bed = np.hypot((xx - s.ox + .5) / (wide + 3.4), (yy - s.oy + .5 - mid + .6) / (wide * .78 + 3.0)) < 1; n = bed & ~s.on; s.rgb[n] = (54, 38, 44); s.on |= bed; X, Y = (xx - s.ox + .5) / wide, (yy - s.oy + 1.9 - mid) / (wide * .96); r = np.hypot(X, Y) + .16 * (field(xx * 1.0, yy * 1.0, 3.0, 70 + k) - .5); m = r < 1; t = 5.2 - 4.4 * np.clip(np.hypot(X, Y + .18), 0, 1) ** 1.5 + 1.4 * (field(xx * 1.0 + 9, yy * 1.3, 2.2, 74 + k) - .5); s.rgb[m] = E[np.clip(np.round(t[m]), 0, 5).astype(int)]; s.on[m] = True; lit[m] = True
    done = False
    for (dx, dy, seed, r, high) in sorted(ring, key=lambda q: q[1]):
        if dy > mid and not done: mouth(); done = True
        st = garden.stone(seed, r, high); a, b = int(round(s.ox + dx - st.ox)), int(round(s.oy + dy - st.oy)); hh, w = st.on.shape; rgb = np.asarray(st.rgb, F); new = rgb.copy()
        for old, to in ((garden.LAVENDER, COOL[0]), (garden.RIDGE, COOL[1]), (garden.WARMER, COOL[0]), (garden.RIDGE_WARM, COOL[1])):
            for p, q in zip(np.asarray(old, F), np.asarray(to, F)): new[(np.abs(rgb - p) < 1.5).all(-1)] = q
        for x in range(w):
            on = np.where(st.on[:, x])[0]; away = abs(a + x - s.ox + .5) / (wide + 3.5)
            if len(on) == 0 or away > 1.25: continue
            for n, (hot, much) in enumerate(HEAT if dy <= mid else HEAT[1:4]):
                y = on.max() - n if dy <= mid else on.min() + n
                if y in on: q = much * np.round(np.clip(1.35 - away, 0, 1) * 4) / 4; new[y, x] = np.round((new[y, x] * (1 - q) + hot * q) / 12) * 12
        q = (slice(b, b + hh), slice(a, a + w)); s.rgb[q][st.on] = np.clip(np.round(new[st.on]), 0, 255); s.on[q] |= st.on; lit[q] &= ~st.on
    s.lit = lit & s.on; low = np.nonzero(s.on.any(1))[0].max(); s.oy = low + 1; return s


def pumice(k):
    """Stones so light that the sea carries them: pale and round, a hole or two in each; a handful to a tile."""
    from space import Round, Stuff, see, sheet as made
    P = Stuff("#5c5057 #756869 #8f8180 #a99a97 #c3b4ae #d9cbc3", base=.8, gain=4.3, dark=1.3, vary=.3); S = []
    for x, y, r in [[(-2.4, -1.0, 4.2), (4.4, 2.0, 2.1)], [(1.4, -.6, 4.8)], [(-3.6, 1.0, 2.6), (3.2, -2.0, 3.4)], [(-.6, .8, 3.3)]][k]: S.append(Round((x, y, r * .60), r, r * .86, r * .72, of='pale', own=.5))
    s = made(see(S, dict(pale=P), (-12, 12, -12, 8)), dict(pale=P)); rgb = np.asarray(s.rgb)
    # (Its holes, by hand: a dark pixel and the light on its lower edge.)
    for c, r in [[(-3, -5), (-1, -2)], [(0, -5), (3, -3)], [(3, -5)], [(-1, -2)]][k]:
        y, x = s.oy + r, s.ox + c
        if s.on[y, x] and s.on[y + 1, x]: rgb[y, x] = (104, 91, 95); rgb[y + 1, x] = (217, 203, 195)
    s.rgb[:] = rgb; return s


if __name__ == "__main__":
    from crowns import board
    what = sys.argv[2] if len(sys.argv) > 2 else "tree"; n = dict(tree=4, glass=5, vent=3)[what]; print(board([(globals()[what](k), .1) for k in range(n)], sys.argv[1], ground="/tmp/edit/trees/cinder.png", apart=64 if what == "tree" else 48, zoom=6, high=72 if what == "tree" else 44))
