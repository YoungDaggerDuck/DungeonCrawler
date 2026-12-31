"""
The same five as they lie in the bag: eighteen pixels square, so drawn again for that size, fewer things and each larger than it is, every part one or two flat tones, with a rim in its own colour that is never black. They point up and to the left, as everything does that is held.
"""

from designs import *
from hand import Q

N = 18


def small(h, size=1.0, deg=-135, need=.5, K=7, wide=34, dx=0.0, dy=0.0):
    """As one sees it, a pixel what most of it is, in the middle of the eighteen, with room for a rim; and which of its ramps each is of, for that."""
    sub = (np.arange(K) - K // 2) / K; g = np.arange(wide) - (wide - 1) / 2; x = g[None, :, None, None] + sub[None, None, None, :] - dx; y = g[:, None, None, None] + sub[None, None, :, None] - dy; x, y = np.broadcast_arrays(x / size, y / size)
    turn = math.radians(deg); al = x * np.cos(turn) + y * np.sin(turn); ac = -x * np.sin(turn) + y * np.cos(turn); i = np.floor((al + h.back) * Q).astype(int); j = np.floor((ac + h.wide) * Q).astype(int); I, J = h.of.shape; ok = (i >= 0) & (i < I) & (j >= 0) & (j < J); i, j = np.clip(i, 0, I - 1), np.clip(j, 0, J - 1)
    key = np.where(ok & (h.of[i, j] >= 0), h.of[i, j] * 16 + h.tones(deg)[i, j], -1).reshape(wide, wide, K * K); px, of = {}, {}
    for yy, xx in zip(*np.nonzero((key >= 0).sum(-1) >= K * K * need)):
        v = key[yy, xx]; v = v[v >= 0]; c, m = np.unique(v, return_counts=True); best = c[m == m.max()]; md = key[yy, xx, K * K // 2]; b = int(md if md in best else best[0]); px[(xx, yy)] = h.ramps[b // 16][b % 16]; of[(xx, yy)] = b // 16
    x0, x1, y0, y1 = min(q[0] for q in px), max(q[0] for q in px), min(q[1] for q in px), max(q[1] for q in px); assert x1 - x0 < N and y1 - y0 < N, (x1 - x0 + 1, y1 - y0 + 1)
    ox, oy = x0 - (N - 1 - (x1 - x0)) // 2, y0 - (N - 1 - (y1 - y0)) // 2; return {(a - ox, b - oy): c for (a, b), c in px.items()}, {(a - ox, b - oy): c for (a, b), c in of.items()}


def rimmed(px, of, rims):
    """A rim round all of it: for each ramp a tone where the light falls on it and one where it does not. None for what has none (a string)."""
    out = dict(px)
    for (x, y) in {(a + i, b + j) for a, b in px for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))} - set(px):
        by = [(x + i, y + j) for i, j in ((0, 1), (1, 0), (0, -1), (-1, 0)) if (x + i, y + j) in px]; own = [p for p in by if rims.get(of[p])]
        if not own or not (0 <= x < N and 0 <= y < N): continue
        lit = any(p[1] > y for p in by) and not any(p[1] < y for p in by); out[(x, y)] = rims[of[own[0]]][0 if lit else 1]
    return out


def tone(s): return tuple(int(s[i:i + 2], 16) for i in (0, 2, 4))


def of_ramp(h, tones): return h.ramps.index(tones)


def blackbeak_():
    h = Hand(14, 13, 13); I = ramp("3a3950 5e5c78 8f8dab d0d0e4"); S = ramp("cfc6b4 f4eee2")
    for k in (-1, 1):
        tube(h, [(1.4, 9.9 * k, .68), (-4.2, 0, .68)], S, own=0 if k < 0 else 1)
        tube(h, bend([(6.2, 0, 1.35), (6.6, 3.6 * k, 1.3), (5.0, 7.0 * k, 1.1), (1.6, 9.8 * k, .9)]), I, own=1 if k < 0 else 2)
        tube(h, [(6.4, 2.2 * k, 1.5), (6.2, 4.0 * k, 1.5)], RED, own=1 if k < 0 else 2); h.ball(1.3, 10.0 * k, 1.05, RED, own=2)
    h.lay((h.A > -11) & (h.A < 8) & (np.abs(h.C) < 1.45), I, own=np.where(h.C > 0, 1, 0)); h.lay((h.A > -11.4) & (h.A < -8.4) & (np.abs(h.C) < 1.9), I, own=np.where(h.C > 0, 2, 1))
    h.lay((h.A > -4.4) & (h.A < 9) & (np.abs(h.C) < .62), SHAFT, own=2); h.lay((h.A > -5.6) & (h.A < -2.6) & (np.abs(h.C) < 1.5), RED, own=np.where(h.C > 0, 2, 1)); h.lay((h.A >= 8.4) & (h.A <= 12.6) & (np.abs(h.C) <= (12.6 - h.A) * .58), STONE, own=np.where(h.C > 0, 4, 2))
    h.lay((h.A > 1.6) & (h.A < 3.6) & (np.abs(h.C) < 1.7), BRASS, own=np.where(h.C > 0, 3, 2)); px, of = small(h, .80); d = ("4a4866", "322f48"); return rimmed(px, of, {of_ramp(h, I): tuple(map(tone, d)), of_ramp(h, RED): tuple(map(tone, ("7a2036", "4c1728"))), of_ramp(h, STONE): tuple(map(tone, ("6a668c", "474262"))), of_ramp(h, BRASS): tuple(map(tone, ("8a5424", "5a3420"))), of_ramp(h, SHAFT): tuple(map(tone, ("8c7466", "6a5040")))})


def moonbow_():
    h = Hand(14, 13, 13); L = ramp("2f8068 57bb8c 97e4ab d6fac8"); B = ramp("7fb8f4 dff2ff")
    for k in (-1, 1):
        tube(h, [(-3.8, 9.4 * k, .7), (-7.2, 0, .7)], B, own=0 if k < 0 else 1)
        P = bend([(1.8, .6 * k), (.4, 3.4 * k), (-2.6, 5.0 * k), (-7.6, 6.8 * k), (-7.4, 5.2 * k), (-3.8, 2.6 * k), (-1.0, .4 * k)], closed=True); h.lay(inside(h, P), L, own=0 if k < 0 else 1)
        P = bend([(5.6, .6 * k), (7.0, 4.2 * k), (4.8, 8.4 * k), (.2, 10.2 * k), (-2.6, 9.0 * k), (-.8, 5.6 * k), (1.8, 1.0 * k)], closed=True); h.lay(inside(h, P), L, own=2 if k < 0 else 3)
        tube(h, bend([(5.8, 1.0 * k, .75), (7.4, 4.4 * k, .75), (5.0, 8.8 * k, .7), (.0, 10.6 * k, .6)]), PINK, own=1 if k < 0 else 2); h.ball(3.0, 5.4 * k, 1.35, PINK, own=0); h.ball(3.0, 5.4 * k, .75, BRASS, own=3)
    h.lay((h.A > -2.4) & (h.A < 6.6) & (np.abs(h.C) < 1.25), FUR, own=np.where(h.C > 0, 3, 1)); px, of = small(h, .80, need=.46)
    return rimmed(px, of, {of_ramp(h, L): tuple(map(tone, ("2c7a66", "1d5450"))), of_ramp(h, PINK): tuple(map(tone, ("8c3c7c", "5e2a5e"))), of_ramp(h, FUR): tuple(map(tone, ("a08c88", "6e5c62")))})


def skimmer_():
    h = Hand(12, 12, 12); R = 7.9; T = ramp("35503c 557a4e 86ad62 c4dc88 eef6c0"); S = ramp("7c5c3a b8925a e6cc92"); d = np.hypot(h.A, h.C); lit = (h.A * .5 + h.C * .5 * 0 + h.A * .5)
    up = -(h.A * -.7071 + 0) * 0; x, y = -(h.A - h.C) * .7071, -(h.A + h.C) * .7071; light = -(x * .45 + y * .75) / R
    h.lay(d <= R, S, own=np.where(light > .25, 2, np.where(light < -.35, 0, 1))); h.lay(d <= R - 1.7, T, own=np.where(light > .30, 2, np.where(light < -.30, 0, 1)))
    a = np.degrees(np.arctan2(y, x)) % 60; h.lay((d > 3.4) & (d <= R - 1.7) & (np.abs(a - 30) < 7.5), T, own=0); h.lay((d > 3.0) & (d < 3.9), T, own=0); h.lay(d <= 3.0, T, own=np.where(light > .10, 3, 2)); h.lay(np.hypot(x + 1.0, y + 1.3) < .9, T, own=4)
    px, of = small(h); return rimmed(px, of, {of_ramp(h, S): tuple(map(tone, ("8a6438", "54402c")))})


def cranes_():
    """One, from its side: its folds are what it is known by."""
    rows = """
..................
......o...........
......wo..........
......wwo.........
......wwyo........
.......wwyo.....RR
.......wwwyo...yrR
o.......wwyyo.oy..
do......wwwyyoyy..
.ddo.....wwyyyyo..
..dado..oawwyyo...
...ddaooaaawyo....
....odaaaaaao.....
......odaaad......
.......odad.......
........odo.......
.........o........
..................
"""
    T = dict(w="fffdf0", y="ffd678", a="f7a648", d="c8602c", o="a04a24", R="e04646", r="8c1c2c"); return {(i, j): tone(T[ch]) for j, r in enumerate(rows.strip("\n").split("\n")) for i, ch in enumerate(r) if ch != "."}


def weaver_():
    h = Hand(14, 13, 13); L = ramp("4c3060 7a5290 a978bc e0bcec"); S = ramp("b8b4cc eeecf6"); G = ramp("c89a44 f2d472")
    for k in (-1, 1):
        J = [(2.6, .8 * k), (7.6, 4.8 * k), (2.4, 8.6 * k), (-4.0, 10.4 * k)]; tube(h, [(-4.0, 10.2 * k, .7), (-6.8, 0, .7)], S, own=0 if k < 0 else 1)
        for (x0, y0), (x1, y1), r0, r1 in ((J[0], J[1], 1.35, 1.2), (J[1], J[2], 1.25, 1.0), (J[2], J[3], 1.0, .5)): tube(h, [(x0, y0, r0), (x1, y1, r1)], L, own=1 if k < 0 else 2)
        h.ball(*J[1], 1.35, L, own=2 if k < 0 else 3)
        for (x0, y0), (x1, y1), t in ((J[0], J[1], .60), (J[1], J[2], .55), (J[2], J[3], .35)): dx, dy = x1 - x0, y1 - y0; q = math.hypot(dx, dy); h.ball(x0 + dx * t, y0 + dy * t, .95, G, own=0 if k < 0 else 1)
    h.lay(((h.A - 1.6) / 3.2) ** 2 + (h.C / 1.9) ** 2 <= 1, L, own=np.where(h.C > 0, 2, 1)); h.ball(2.0, .1, 1.0, EYE, own=1); px, of = small(h, .76, need=.46)
    return rimmed(px, of, {of_ramp(h, L): tuple(map(tone, ("56386c", "3a2550"))), of_ramp(h, G): tuple(map(tone, ("8a6430", "5a3f2c")))})


ALL = [("blackbeak", blackbeak_), ("moonbow", moonbow_), ("skimmer", skimmer_), ("cranes", cranes_), ("weaver", weaver_)]

if __name__ == "__main__":
    from PIL import Image
    Z = 14; o = Image.new("RGB", (len(ALL) * (N * Z + 12), N * Z + 60), (38, 35, 48))
    for k, (n, f) in enumerate(ALL):
        im = Image.new("RGBA", (N, N))
        for (x, y), c in f().items(): im.putpixel((x, y), tuple(int(v) for v in c) + (255,))
        big = im.resize((N * Z, N * Z), 0); o.paste(big, (k * (N * Z + 12), 0), big); s = im.resize((N * 3, N * 3), 0); o.paste(s, (k * (N * Z + 12), N * Z + 4), s)
    o.save(sys.argv[1]); print(o.size)
