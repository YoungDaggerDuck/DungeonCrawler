# What stands and grows in Reedmere, gone over on 1 January 2027 (the owner: "take a round realle reviewing and stress testing all designs etc."): trees that drowned where they stood, silver, moss hanging from their boughs; the owner's own logs and stumps with moss along their backs; a real iris, kingcups, loosestrife and dock; a punt one looks down into. Willows, cattails, long grass, cotton
# grass, lilies and duckweed were good and are reedmere.py's.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/far/mere.py <out.png> [drowned|log|stump|iris|kingcup|loose|dock|punt]

import os
import sys

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__)); MOCK = os.path.dirname(HERE); sys.path[:0] = [HERE, MOCK]
import numpy as np  # noqa: E402
import stems as S  # noqa: E402
import winter  # noqa: E402
from crowns import Boughs  # noqa: E402
from greenery import Plant  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402

F = np.float64
SILVER = ramp("#37353d", "#4b494e", "#64625f", "#827f76", "#a29e90", "#c2bca9", "#dfd8c2")
BEARD = ramp("#2f4e49", "#436a58", "#5f8a66", "#86ac76", "#b6cf92")
MOSS = [np.array([int(c[i:i + 2], 16) for i in (1, 3, 5)], F) for c in ("#37592f", "#507a35", "#74993f", "#9dba58")]
RUSH = ramp("#2c4434", "#37573f", "#476c46", "#5f8a4c", "#82a95a", "#aec674", "#dbe4a8")
DROWNED = [dict(seed=51, r=4.6, tall=19, lean=2.4, turn=1.4, strands=4, roots=6, deep=.40), dict(seed=52, r=4.8, tall=18, lean=-2.6, turn=-1.4, strands=4, roots=6, deep=.40),
           dict(seed=53, r=4.4, tall=21, lean=-1.0, turn=1.5, strands=4, roots=5, deep=.40), dict(seed=54, r=5.0, tall=17, lean=1.6, turn=-1.3, strands=5, roots=6, deep=.40)]


def drowned(k):
    """A tree that drowned where it stood: bare, silver, its foot dark with wet, and moss hanging from its boughs in strands that stir."""
    q = DROWNED[k]; seed = q["seed"]; made = S.stem(**q, reach=12.0); t = S.look(made, SILVER, base=1.1, sun=3.9, close=1.7); c = Boughs(100, 96, 12); T = np.asarray(SILVER, F); ax = q["lean"] * .8
    for n, (x, y, a, w) in enumerate(made[2]): end = n % 2; c.grow(x, y, a * (1.15 if end else 1.6) + .24 * (h(seed, n, 92) - .5), (16 if end else 13) + 4 * (h(seed, n, 93) - .5), w * (1.3 if end else 1.0), 1 if end else 2, seed * 23 + n * 7 + 5)
    wood = c.on.copy(); s = Sheet(c.W, c.H, c.ox, c.oy); s.on[:] = c.on; s.rgb[c.on] = T[np.clip(np.round(c.t[c.on] + .3).astype(int), 0, 6)]; a, d = np.nonzero(t.on); i, j = a - t.oy + c.oy, d - t.ox + c.ox; s.on[i, j] = True; s.rgb[i, j] = t.rgb[a, d]
    # its foot is dark as far as the water has come
    for a in range(s.oy - 5, c.H):
        m = s.on[a]; up = s.oy - a - 1; s.rgb[a][m] = np.asarray(s.rgb, F)[a][m] * (.60 + .07 * max(0, up)) * np.array([.96, 1.02, .96])
    # the moss: strands from under the boughs, in bunches, the longer the farther out
    B = np.asarray(BEARD, F); under = wood & ~np.roll(wood, -1, 0); xs = np.arange(c.W)
    for x in xs:
        for y in np.nonzero(under[:, x])[0]:
            up = s.oy - y
            if up < 19 or s.on[y + 1, x]: continue
            bunch = h(x // 4, y // 9, seed + 1); own = h(x, y // 9, seed + 2)
            if bunch < .34 or own < .12: continue
            long = int(3 + 10 * (bunch - .34) / .66 * (.55 + .6 * own) * np.clip((up - 14) / 14, .5, 1.1)); side = 1.0 if h(x // 4, y // 9, seed + 3) < .5 else 0
            for n in range(long):
                if s.on[y + 1 + n, x] and n > 0 and wood[y + 1 + n, x]: break
                v = 3.3 - 2.0 * n / max(6, long) + (.8 if x % 3 == 0 else -.5 if x % 3 == 2 else 0); s.on[y + 1 + n, x] = True; s.rgb[y + 1 + n, x] = B[int(np.clip(round(v), 0, 4))]
            # and a little of it on top of the bough
            top = y
            while top > 0 and wood[top - 1, x]: top -= 1
            if own > .55: s.rgb[top, x] = B[4 if x % 2 else 3]
    return s


def mossy(rgb, on, seed, deep=2.6, rise=1.0):
    """Damp wood with moss along whatever of it looks up, thick in one place and gone in the next."""
    g = rgb @ np.array([.3, .59, .11]); damp = rgb * .80 + g[..., None] * .14 * np.array([1.0, 1.06, .92]); o, n = winter.laden(damp, on, seed, deep, rise, 2.2, MOSS); H, W = on.shape
    for x in range(W):                                                                                      # (gone where a slow field says so)
        bare = (h(x // 5, seed, 71) * (1 - (x % 5) / 5) + h(x // 5 + 1, seed, 71) * (x % 5) / 5) < .30
        if bare: o[:, x] = np.where(on[:, x, None], damp[:, x], o[:, x]); n[:, x] = on[:, x]
    return o, n


def log(k):
    lf = winter.old(); seed, kw = ((308, dict(stubs=2)), (312, dict(stubs=0)), (309, dict(stubs=1)))[k]; t = lf.Thing("log", tiles=2); lf.log(t.obj, lf.TILE_X - 15, lf.FOOT - 6, 27, 5, seed, **kw); rgb, on = winter.padded(*winter.cut(t)); return winter.sheet(*mossy(rgb, on, seed))


def stump(k):
    lf = winter.old(); seed, kw = ((301, dict(r=5, tall=8)), (304, dict(r=5, tall=9, broken=True)), (307, dict(r=6, tall=8)))[k]; t = lf.Thing("stump"); lf.stump(t.obj, lf.TILE_X + 8, lf.FOOT, seed=seed, **kw); rgb, on = winter.padded(*winter.cut(t)); return winter.sheet(*mossy(rgb, on, seed, 2.0, 1.0))


FLAG = ramp("#34357c", "#4848a8", "#6262cc", "#8484e4", "#acb0f6", "#d6dcff", "#ffffff")
BLOOM = ["..sS..S..", ".sSSsSSs.", ".sSSSSss.", "fFsSSsfFf", "FFfyYyfFF", "FfFyYfFfF", "fF.fyf.Ff", ".f..f..f."]
SIDE = ["..sS...", ".sSSs..", "..SSsfF", "fFsYyFf", "FFfyfF.", "fF.f.f.", ".f....."]


def iris(k):
    """A blue flag: a fan of stiff leaves like swords, and over them one flower or two, three petals that stand and three that hang, a yellow tongue on each of those."""
    p = Plant(); fans = [[(-8.0, 11.5, -1.6), (8.4, 13, 1.6), (-4.6, 17, -.8), (4.6, 19, .8), (-1.2, 13, -.2), (1.8, 10.5, .6)], [(-7.2, 14.5, -1.6), (8.2, 10, 1.6), (-3.4, 19, -.8), (5.4, 16, .8), (.4, 12.5, 0), (-2.4, 8.5, -.6)]][k % 2]
    for n, (x, high, foot) in enumerate(fans): x *= 1 if k < 2 else -1; foot *= 1 if k < 2 else -1; p.leaf([(foot * .9, 0), (foot + (x - foot) * .30, high * .58), (x, high)], 2, -.5 if n < 2 else 0 if n < 4 else .5, 1.3, dark=.26, thin=.66, gap=.6)
    at = [[(.5, 22.5, 0), (-5.0, 15.5, 1)], [(-1.5, 22.0, 0)], [(-.8, 23.5, 0), (5.2, 17.0, 1)], [(1.4, 21.0, 0)]][k]
    for x, y, small in at: p.leaf([(x * .2, 0), (x * .5, y * .55), (x, y - 3)], 1, .2, .2, dark=.2)
    for x, y, small in at: p.stamp([r[::-1] for r in SIDE] if small and x < 0 else SIDE if small else BLOOM, x, y, {"s": 3, "S": 5, "f": 1, "F": 2, "y": 0, "Y": 1}, 1)
    s = p.bare().sheet(RUSH, FLAG); Y = (np.array([238, 168, 44]), np.array([255, 216, 92]))
    for x, y, small in at:                                                                                 # (the yellow tongues, in tones of their own)
        rows = [r[::-1] for r in SIDE] if small and x < 0 else SIDE if small else BLOOM
        for j, row in enumerate(rows):
            for i, c in enumerate(row):
                if c in "yY": s.rgb[p.oy - int(round(y)) - len(rows) // 2 + j, p.ox + int(round(x)) - len(row) // 2 + i] = Y[c == "Y"]
    return s


CUP = ramp("#9a5c12", "#c47f16", "#e6a31e", "#fac52c", "#ffe052", "#fff29a", "#fffbe0")
CUPS = {"open": [".YyY.", "YYeYY", "yeoey", "dYeYd", ".dyd."], "side": [".yYy.", "YYeYy", "dyyyd", ".ddd."], "bud": [".Y.", "Yyd", ".d."]}


def kingcup(k):
    """Kingcups: a cushion of round leaves that shine, each with its notch, and cups of yellow as bright as anything in the marsh over them."""
    p = Plant(); j = lambda n: h(n, k, 801) - .5
    for n, (x, y, r, l) in enumerate([(-6.0, 4.2, 3.3, -.5), (6.2, 4.0, 3.3, -.7), (-2.4, 7.2, 3.2, -.2), (3.0, 7.4, 3.2, -.3), (-4.6, 2.2, 3.2, .3), (4.8, 2.0, 3.2, 0), (.2, 3.6, 3.6, .5)]):
        x, y = x + 1.2 * j(n), y + .8 * j(n + 9); d = np.hypot(p.X - x, (p.Y - y) * 1.15); p.lay(d < r, 3.3 + l - 2.7 * ((p.X - x) * .55 - (p.Y - y) * .75) / r, 0, .9, True); a, b = int(p.oy - y + .5), int(p.ox + x); p.t[a, b] = 1.2; p.t[a + 1, b] = 1.4
    at = [[("open", -3.4, 9.4), ("open", 3.8, 11.0), ("side", 6.4, 5.4), ("bud", -.4, 13.4), ("side", -6.6, 5.6)], [("open", .4, 11.4), ("side", -5.4, 8.2), ("open", 5.0, 8.0), ("bud", -2.6, 13.2)], [("open", -4.2, 10.8), ("open", 2.2, 9.0), ("side", 6.6, 9.2), ("bud", 3.4, 14.0), ("side", -5.8, 4.8)]][k]
    for what, x, y in sorted(at, key=lambda q: -q[2]): p.leaf([(x * .4, 1), (x * .8, y * .55), (x, y - 1)], 1, .2, .2, dark=.2)
    for what, x, y in sorted(at, key=lambda q: -q[2]): p.stamp(CUPS[what], x, y, {"d": 1, "y": 3, "Y": 4, "e": 5, "o": 2}, 1)
    return p.bare().sheet(RUSH, CUP)


LOOSE = ramp("#5e2560", "#86347f", "#ae4a9e", "#d16cba", "#e99ad2", "#f8caea", "#ffffff")


def loose(k):
    """Loosestrife: spikes of purple, thick and long, three blooms round at each step, over leaves in pairs."""
    p = Plant(); at = [[(-4.6, 17), (4.6, 20), (0, 24)], [(-3.4, 22), (3.8, 18)], [(-5.4, 15), (5.0, 17), (-.6, 23)], [(3.6, 22), (-3.6, 17), (6.6, 13)]][k]
    for x, high in sorted(at, key=lambda q: -q[1]):
        p.leaf([(x * .25, 0), (x * .7, high * .5), (x, high - 3)], 1, .1, .2, dark=.2)
        for n, y in enumerate((.17, .33)):
            for d in (-1, 1): bx = x * (.25 + .75 * y); p.leaf([(bx, high * y), (bx + d * 2.6, high * y + 2.4), (bx + d * 5.0, high * y + .4)], 2, .1 if d < 0 else -.3, .9, dark=.1, thin=.6)
        long = int(high * .50)
        for n in range(long):
            y, w = high - n, 0 if n < 2 else 1 if n < long * .45 else 2; cx = x * (1 - .18 * n / high)
            for c in range(-w, w + 1):
                if w == 2 and abs(c) == 2 and (n + (c > 0) + k) % 3 != 0: continue
                if w == 1 and abs(c) == 1 and (n + (c > 0)) % 4 == 3: continue
                a, b = p.oy - int(y), p.ox + int(round(cx)) + c; p.on[a, b] = True; p.pal[a, b] = 1; p.t[a, b] = np.clip(4.6 - 2.0 * n / long + (.9 if c < 0 else -1.1 if c > 0 else .2) - (1.1 if n % 3 == 2 else 0), 0, 5)
    return p.bare().sheet(RUSH, LOOSE)


RUST = ramp("#4e2a22", "#733c29", "#9a5330", "#be713c", "#dc9652", "#f0bc7c", "#fbe0b0")


def dock(k):
    """Great dock: leaves as long as an arm that stand up out of one foot and bend over, a pale rib down each; in some a rusty spike of seed."""
    p = Plant(); flip = -1 if k % 2 else 1; sets = [[((-.6, 0), (-1.4, 15), (-4.6, 20.5), -.2), ((.8, 0), (2.2, 13), (6.0, 18.5), -.6), ((-1.0, 0), (-4.4, 13.5), (-10.4, 10.0), .1), ((1.0, 0), (4.8, 12), (10.4, 8.4), -.4), ((0, 0), (.2, 9), (.9, 13.6), .5), ((-.6, 0), (-3.4, 7.2), (-8.6, 3.0), .6), ((.8, 0), (3.6, 6.4), (8.6, 2.2), .2)],
                                                    [((.2, 0), (.8, 15), (1.6, 21.5), -.3), ((-.8, 0), (-3.0, 15), (-7.8, 16.0), 0), ((1.0, 0), (4.4, 14), (9.8, 12.4), -.5), ((-1.0, 0), (-4.2, 9.5), (-10.0, 5.2), .5), ((1.0, 0), (4.0, 8.0), (9.2, 3.6), .1), ((-.2, 0), (-.8, 7.4), (-2.2, 12.0), .6)]][k // 2]
    if k in (1, 2):
        x = 2.0 if k == 1 else -2.0; p.leaf([(0, 0), (x * .6, 14), (x, 25)], 1, 0, .2, pal=1, dark=.1)
        for n in range(15): y = 26 - n; w = 0 if n < 2 else 1; [(p.on.__setitem__((p.oy - y, p.ox + int(round(x * (1 - .01 * n))) + c), True), p.pal.__setitem__((p.oy - y, p.ox + int(round(x * (1 - .01 * n))) + c), 1), p.t.__setitem__((p.oy - y, p.ox + int(round(x * (1 - .01 * n))) + c), np.clip(3.9 - .10 * n + (.9 if c < 0 else -1 if c > 0 else 0) - (n % 3 == 1) * .9, 0, 6))) for c in range(-w, w + 1) if not (w and abs(c) == 1 and (n + (c > 0)) % 4 == 0)]
    for P0, P1, P2, back in sets:
        P = [(x * flip, y) for x, y in (P0, P1, P2)]; p.leaf(P, 3, back - .1, .9, dark=.34, thin=.80, gap=.3); u = np.linspace(.18, .86, 40)[:, None]; P = np.asarray(P, F); C = (1 - u) ** 2 * P[0] + 2 * u * (1 - u) * P[1] + u * u * P[2]                # (its rib)
        for x, y in C: a, b = int(np.floor(p.oy - y)), int(np.floor(p.ox + x)); p.t[a, b] = min(6, 4.6 + back)
    return p.bare().sheet(RUSH, RUST)


PLANK = ramp("#3a2a28", "#54392f", "#704d39", "#8f6746", "#b08558", "#d0a874", "#ebcd9c")
HOLD = ramp("#33262a", "#483532", "#5f463b", "#7a5c49", "#96755a", "#b3926f")
LAMP = ["..k..", ".kkk.", ".kYk.", "kYWYk", "kYWYk", "koYok", ".kkk."]


def punt(k=0):
    """A punt: a long flat boat for shallow water, tarred planks, a bench at either end, its pole laid along it, and a lamp on an iron at its bow. One looks down into it: its near side hides a little of its floor, and one sees the whole of the far one from within."""
    L_, B_ = 15.2, 6.6; rim = lambda x: 4.4 + 2.6 * np.clip(x / L_, 0, 1.1) ** 2.0 + 1.3 * np.clip(-x / L_, 0, 1.1) ** 2.6; beam = lambda x: B_ * (1 - .42 * np.clip((x - 1) / (L_ - 1), 0, 1) ** 1.7)
    def plan(x, y, off, z): s_ = .80 + .20 * np.clip(z / 5.0, 0, 1.2); return ((np.abs(x) / (L_ * (.94 + .06 * np.clip(z / 5, 0, 1.2)) - off)) ** 3.4 + (np.abs(y) / np.maximum(beam(x) * s_ - off, .4)) ** 2.2) ** (1 / 2.6) - 1
    def shell(x, y, z):
        y = y + 6.0; out = np.maximum(plan(x, y, 0, z) * 5.5, z - rim(x)); inn = np.maximum(plan(x, y, 1.35, z) * 5.0, 1.3 - z); return np.maximum(out, -inn)
    def seats(x, y, z):
        y = y + 6.0; d = np.full(np.shape(x), 99.)
        for at, half in ((-7.4, 1.6), (6.2, 1.6)): d = np.minimum(d, np.maximum(np.maximum(np.abs(x - at) - half, np.abs(z - 3.3) - .55), plan(x, y, .9, z) * 5))
        return d
    def coil(x, y, z): u, v = x + .6, y + 6.0; r = np.hypot(u, v / .9); return np.maximum(np.hypot(r - 2.5, (z - 2.1) * .9) - 1.0, -99)
    f = lambda x, y, z: np.minimum(np.minimum(shell(x, y, z), seats(x, y, z)), coil(x, y, z))
    def dress(x, y, z, n):
        v = y + 6.0; t = np.zeros(np.shape(x)); inside = (plan(x, v, 1.0, z) < 0) & (z < rim(x) - .35); seat = seats(x, y, z) < .25; rod = coil(x, y, z) < .25; side = ~inside & (np.abs(n[:, 2]) < .75); t -= 1.5 * (side & (np.abs(z - 2.5) < .42)); t += .8 * (~inside & (n[:, 2] > .6)); ends_ = side & (np.abs(np.mod(x + 40, 9.0) - 4.5) < .40); t -= .9 * ends_
        floor = inside & (n[:, 2] > .7) & ~seat; t -= 1.1 * (floor & (np.abs(np.mod(v + 40.4, 2.4) - 1.2) < .36)); wall = inside & ~floor & ~seat; t -= 1.2 * (wall & (np.abs(z - 2.9) < .40)); rib = wall & (np.abs(np.mod(x + 40, 5.2) - 2.6) < .5); t += .9 * rib; t = np.where(seat, .9 - .8 * (np.abs(np.mod(x + 40, 3.2) - 1.6) < .2), t); turn = np.arctan2(v, x + .6); t = np.where(rod, 1.5 - 1.2 * (np.abs(np.mod(turn * 3.2 + z, 1.0) - .5) < .16), t); t += .55 * (side & (z > 2.9)); return t, np.where(inside & ~seat & ~rod, 1, 0)
    s = S.seen(f, 40, 18, 6, 22, [PLANK, HOLD], dress, fine=4, base=1.15, sun=3.3, fill=1.4, close=1.3, shade=.42, cast=False, stride=.7, steps=90); s.lit = np.zeros_like(s.on); IRON = (np.array([58, 50, 58]), np.array([92, 82, 88]))
    x0, foot = s.ox + 11, s.oy - 13
    for y in range(foot - 9, foot + 1): s.on[y, x0] = True; s.rgb[y, x0] = IRON[0]
    s.on[foot - 10, x0:x0 + 4] = True; s.rgb[foot - 10, x0:x0 + 4] = IRON[1]; C = {"k": (70, 56, 54), "Y": (255, 205, 96), "W": (255, 246, 206), "o": (244, 150, 58)}
    for j, row in enumerate(LAMP):
        for i, c in enumerate(row):
            if c != ".": a, b = foot - 9 + j, x0 + 1 + i; s.on[a, b] = True; s.rgb[a, b] = C[c]; s.lit[a, b] = c in "YWo"
    low = np.nonzero(s.on.any(1))[0].max(); s.oy = low + 1; return s


if __name__ == "__main__":
    from crowns import board
    what = sys.argv[2] if len(sys.argv) > 2 else "drowned"; n = dict(drowned=4, log=3, stump=3, iris=4, kingcup=3, loose=4, dock=4, punt=1)[what]; big = what == "drowned"; print(board([(globals()[what](k), .1) for k in range(n)], sys.argv[1], ground="/tmp/edit/trees/marsh.png", apart=64 if big else 48 if what in ("log", "punt") else 34, zoom=6 if big else 8, high=72 if big else 40))
