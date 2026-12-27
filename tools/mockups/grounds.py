# The plain grounds of the caves drawn again, third round (27 December 2026). The first was told by shapes ("Loam is almost there. RIMSTONE fx is not "tile" enough. The others (stone, earth, ash) almost have too much variance and not coherent and "smooth"/fluid enough like our beaches and meadows"), the second was too much like those two ("I may have
# limited your creativity too much! The old dirt suggestion and loam suggestions were actually pretty close! ... we finetune and reiterate! Not everything has to look like sand and grass!"). So each ground has a character of its own and one thing it says, the same all over, in steps of tone half as large as a wall's; and in it lie patches, by the tile, soft at their edge.
#
#   earth       clods that have run together, clay here and there                   (the first round's, calmer)
#   loam        softer clods, bits of leaf, moss here and there                     (the first round's, calmer)
#   stone       A layers that flow      B broad slabs worn smooth, hardly parted
#   ash         A powder, soft drifts   B long curves
#   rimstone    A pans by the tile, one, two or four tiles to a pan, each with its rim, water in some   B smooth, with small cups where drops fell
#
#   python3 -W ignore tools/mockups/grounds.py out.png          as it is now beside the new, for each

import os
import re
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import field, shifted, specks  # noqa: E402
from kit import h, ramp  # noqa: E402
from overgrowth import cushions, painted  # noqa: E402

F = np.float32
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
_cs = open(os.path.join(REPO, "src", "Game.Client", "Art", "Terrain", "TerrainLooks.cs"), encoding="utf-8").read()
rows_of = lambda name: np.array([[int(c) for c in r] for r in re.findall(r'"([0-4]{16})"', _cs[_cs.index("static string[] " + name):][:1400])[:16]])
GRASS, DARK_GRASS = rows_of("GrassRows"), rows_of("DarkGrassRows")


def tones(r, t): return np.asarray(r, F)[np.clip(np.round(t), 0, len(r) - 1).astype(int)]


def hash_(i, j, seed):
    """A number between 0 and 1 for each pair of whole numbers."""
    x = (np.asarray(i).astype(np.int64) * 374761393 + np.asarray(j).astype(np.int64) * 668265263 + seed * 2147483647 + 12345) & 0xffffffff; x = ((x ^ (x >> 13)) * 1274126177) & 0xffffffff; x = x ^ (x >> 16); return (x & 0xffff).astype(F) / 65536.0


def smooth(a, b, x): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)


# ------------------------------------------------------------------------------------------------------------ what each has all over it

SHEET = 128                                                                    # eight tiles across: a sheet that fits itself on every side
_sheets, _middle = {}, {}


def sheet(name, make):
    if name not in _sheets: _sheets[name] = make()
    return _sheets[name]


def spread(seed, apart, n=9000):
    """Places strewn evenly over a sheet, none nearer to another than `apart`, and in no rows."""
    rng = np.random.default_rng(seed); P = np.zeros((0, 2)); cell = {}; g = max(1, int(SHEET / apart))
    for x, y in rng.random((n, 2)) * SHEET:
        a, b = int(x / SHEET * g), int(y / SHEET * g); ok = True
        for p in range(-2, 3):
            for q in range(-2, 3):
                for (u, v) in cell.get(((a + p) % g, (b + q) % g), ()): dx, dy = abs(u - x), abs(v - y); dx, dy = min(dx, SHEET - dx), min(dy, SHEET - dy); ok = ok and dx * dx + dy * dy * 1.2 >= apart * apart
        if ok: cell.setdefault((a, b), []).append((x, y))
    return [p for c in cell.values() for p in c]


def crumbs(seed, apart=3.7):
    """Soft ground trodden: crumbs, small and all alike, evenly all over: most catch a little light on their upper side, some stand in their own shade. In finer steps than the ramp's own, from the body."""
    e = np.zeros((SHEET, SHEET), F)
    for k, (x, y) in enumerate(spread(seed, apart)):
        x, y, q, w = int(x), int(y), h(k, 1, seed), h(k, 2, seed); put = lambda dx, dy, v: e.__setitem__(((y + dy) % SHEET, (x + dx) % SHEET), v)
        if q < 0.44: put(0, 0, 1.0); w > 0.35 and put(1, 0, 1.0)
        elif q < 0.58: put(0, 0, 2.0); put(1, 0, 1.0); put(0, 1, -1.0); put(1, 1, -1.0)
        elif q < 0.90: put(0, 0, -1.0); w > 0.45 and put(1, 0 if w < 0.8 else 1, -1.0)
        else: put(0, 0, -2.0); put(-1, 0, -1.0)
    return e


def grain(seed, apart=5.2):
    """What the wind sorts, or feet have worn: a body, and few grains."""
    e = np.zeros((SHEET, SHEET), F)
    for k, (x, y) in enumerate(spread(seed, apart)): e[int(y) % SHEET, int(x) % SHEET] = 1.0 if h(k, 1, seed) < 0.5 else -1.0
    return e


def over(e, X, Y): return e[Y.astype(int) % SHEET, X.astype(int) % SHEET]


def fine(r, n=2):
    """A ramp in steps half as large."""
    r = np.asarray(r, F); t = np.linspace(0, len(r) - 1, (len(r) - 1) * n + 1); a = np.floor(t).astype(int).clip(0, len(r) - 2); return r[a] + (r[a + 1] - r[a]) * (t - a)[:, None]


# ------------------------------------------------------------------------------------------------------------ shapes that lie side by side

def cells(X, Y, size, seed, jitter=0.86, flat=1.0):
    """Which of many points, strewn one to a square of `size`, is nearest to each place: how far the nearest and the next are, a number of its own for the nearest, and which way it lies."""
    i, j = np.floor(X / size).astype(int), np.floor(Y / size).astype(int); a, b = np.full(X.shape, 1e9, F), np.full(X.shape, 1e9, F); own, U, V = np.zeros(X.shape, F), np.zeros(X.shape, F), np.zeros(X.shape, F)
    for q in range(-1, 2):
        for p in range(-1, 2):
            I, J = i + p, j + q; px, py = (I + 0.5 + jitter * (hash_(I, J, seed) - 0.5)) * size, (J + 0.5 + jitter * (hash_(I, J, seed + 1) - 0.5)) * size; u, v = X - px, (Y - py) * flat; d = np.hypot(u, v); m = d < a; b = np.where(m, a, np.minimum(b, d)); a = np.where(m, d, a); own = np.where(m, hash_(I, J, seed + 2), own); U, V = np.where(m, u, U), np.where(m, v, V)
    return a, b, own, U, V


def clods(X, Y, ramp_, seed, size, vary=0.9, dark=2.0, light=1.5, there=0.40, sway=2.6, body=4.0):
    """Soft ground trodden down: clods that have run together, all of one tone and nearly one size. Where they part there is a thin line a little darker, and the light on the next one's shoulder; here and there that is trodden out and it is smooth."""
    a, b, own, u, v = cells(X + sway * (field(X, Y, 6, seed + 3) - 0.5) * 2, Y + sway * (field(X, Y, 6, seed + 4) - 0.5) * 2, size, seed, 0.86); edge = (b - a) * 0.5; much = smooth(there - 0.07, there + 0.07, field(X, Y, 13, seed + 6)); t = np.full(X.shape, body, F) + vary * (own - 0.5) * much
    split = edge < 0.55; t = np.where(split, t - dark * much, t); t = np.where((edge < 1.6) & ~split & (u + v < -1.0), t + light * much, t); t = np.where((edge < 1.5) & ~split & (u + v > 1.4), t - 0.7 * much, t); return tones(fine(ramp_), t)


def slabs(X, Y, ramp_, seed, size, vary=1.0, joint=1.6, light=1.0, body=4.0, flat=1.0, wobble=1.6, soft=0.75):
    """Broad pieces worn smooth by feet: all of one tone, or nearly; a joint a step darker, no wider than a pixel, worn away in places."""
    x, y = X + wobble * (field(X, Y, 9, seed + 7) - 0.5) * 2, Y + wobble * (field(X, Y, 9, seed + 8) - 0.5) * 2; a, b, own, u, v = cells(x, y, size, seed, 0.74, flat); edge = (b - a) * 0.5; worn = smooth(0.30, 0.42, field(X, Y, 14, seed + 9)); t = body + np.where(own > 0.86, 0.9, np.where(own < 0.14, -0.9, 0.0)) * vary; t = np.where(edge < soft, t - joint * worn, t); t = np.where((edge >= soft) & (edge < soft + 1.0) & (u + v < -1.5), t + light * worn, t); return tones(fine(ramp_), t), (u, v / flat, edge)


# ------------------------------------------------------------------------------------------------------------ the grounds

def curves(X, Y, seed, apart=7.0, slope=0.42, strong=1.0, lean=26.0, broad=1.0, there=(0.42, 0.62)):
    """The beach's long curves (lively.sand): they run together and apart, strong here and gone there, over broad light and dark. Gives the tone they add."""
    wide = 0.62 * field(X, Y * 1.25, 66, 3 + seed) + 0.38 * field(X, Y * 1.2, 25, 4 + seed) - 0.5; way = Y + slope * X + lean * field(X, Y, 58, 5 + seed) + 0.27 * lean * field(X, Y, 19, 6 + seed); wave = np.sin(way * 2 * np.pi / apart); on = smooth(*there, field(X, Y * 1.3, 40, 7 + seed)); return broad * wide + strong * on * (1.0 * (wave > 0.66) - 1.0 * (wave < -0.72)), on


# (their tones: darkest to lightest, the body the third; and the same ground a shade darker and a shade lighter, for the patches)
RAMPS = dict(
    earth=(ramp("#a2604f", "#b26c58", "#bf7a63", "#cb8a71", "#d89b81"), ramp("#925447", "#a05f4f", "#ad6b59", "#b97a65", "#c68a74"), ramp("#b4705b", "#c48069", "#d08f76", "#db9f86", "#e6b199")),
    loam=(ramp("#454a33", "#50563b", "#5a6142", "#677049", "#7a8456"), ramp("#3a3e2c", "#444933", "#4e543a", "#5a6142", "#69714d"), ramp("#515839", "#5d6543", "#69724b", "#778156", "#8a9565")),
    stone=(ramp("#58576f", "#636280", "#6c6b8b", "#777698", "#8584a6"), ramp("#4e4d65", "#585773", "#61607e", "#6b6a8a", "#787798"), ramp("#62617d", "#6e6d8c", "#787798", "#8483a6", "#9291b4")),
    rimstone=(ramp("#3a5458", "#446064", "#4d6b6e", "#5b7c7c", "#6f938f"), ramp("#334b50", "#3c565b", "#456266", "#517073", "#638683"), ramp("#425d61", "#4d6a6d", "#577777", "#668887", "#7b9f9a")),
    ash=(ramp("#63666f", "#6e717a", "#797c85", "#858891", "#94979f"), ramp("#575a63", "#61646d", "#6b6e77", "#767982", "#84878f"), ramp("#6f727a", "#7b7e86", "#878a92", "#94979e", "#a5a8ae")),
)


def earth(X, Y, ramp_=None, seed=1): return clods(X, Y, ramp_ or RAMPS["earth"][0], 1, 9.0)


CLAY = ramp("#a86450", "#b9745c", "#c88468", "#d59478", "#e2a88c")
def clay(X, Y): c, at = slabs(X, Y, CLAY, 21, 11.5, 0.8, 2.6, 1.5, 4.0, 1.0, 1.8, 0.60); _middle["at"] = at; return c


def stone(X, Y, ramp_=None, seed=1):
    """A: its layers, seen where the floor cuts them: they flow."""
    t, on = curves(X, Y, 31, 9.0, 0.16, 1.15, 30.0, 1.6, (0.34, 0.58)); return tones(fine(ramp_ or RAMPS["stone"][0]), 4.0 + t + 0.9 * over(sheet("stone", lambda: grain(6, 7.0)), X, Y) * (1 - on))


def stone_b(X, Y, ramp_=None, seed=1): return slabs(X, Y, ramp_ or RAMPS["stone"][0], 41, 21.0, 0.9, 1.7, 1.1, 4.0, 1.12, 1.6, 0.70)[0]


def ash(X, Y, ramp_=None, seed=1):
    """A: powder. It lies as snow does: smooth, in low drifts, each with a soft light along its back and a breath of shade behind it, none of them long."""
    t = np.full(X.shape, 4.0, F)
    for (size, q, high, long) in ((26.0, 131, 1.0, 9.5), (37.0, 141, 1.0, 13.0)):
        i, j = np.floor(X / size), np.floor(Y / (size * 0.62))
        for p in range(-1, 2):
            for r in range(-1, 2):
                I, J = i + p, j + r; there = hash_(I, J, q) < 0.72; cx, cy, L, way = (I + 0.5 + 0.7 * (hash_(I, J, q + 1) - 0.5)) * size, (J + 0.5 + 0.7 * (hash_(I, J, q + 2) - 0.5)) * size * 0.62, long * (0.6 + 0.7 * hash_(I, J, q + 3)), np.where(hash_(I, J, q + 4) < 0.5, -1.0, 1.0); u = (X - cx) / L; back = cy - 3.4 * np.sqrt(np.clip(1 - u ** 2, 0, 1)) + way * 1.6 * u; d = Y - back; on = there & (np.abs(u) < 0.97); taper = np.clip(1.3 - 1.3 * np.abs(u), 0, 1)
                t = np.where(on & (d >= 1.0) & (d < 2.0 + 2.6 * taper) & (t == 4.0), 4.7, t); t = np.where(on & (d >= 0) & (d < 1.0), 4.0 + (1.1 + 0.8 * taper) * high, t); t = np.where(on & (d < 0) & (d >= -1.0 - 0.8 * taper), 4.0 - 1.0 * high, t)
    return tones(fine(ramp_ or RAMPS["ash"][0]), t + 0.8 * over(sheet("ash", lambda: grain(7, 6.0)), X, Y) * (t == 4.0))


def ash_b(X, Y, ramp_=None, seed=1): t, on = curves(X, Y, 41, 7.0, 0.42, 1.35, 26.0, 1.3, (0.28, 0.50)); return tones(fine(ramp_ or RAMPS["ash"][0]), 4.0 + t + 0.9 * over(sheet("ash", lambda: grain(7, 5.0)), X, Y) * (1 - 0.8 * on))


def pans_at(tx, ty, seed=71):
    """Which pan a tile belongs to: pans of two by two tiles, two by one, one by two and one, laid so that they fill the floor. Gives where it begins and how large it is, in tiles."""
    X0, Y0, W_, H_ = tx.astype(F).copy(), ty.astype(F).copy(), np.ones(tx.shape, F), np.ones(tx.shape, F); a, b = np.floor(tx / 2), np.floor((ty + (np.floor(tx / 2) % 2)) / 2); oy = b * 2 - (a % 2); q = hash_(a, b, seed); big = q < 0.22; across = (q >= 0.22) & (q < 0.50); down = (q >= 0.50) & (q < 0.74)
    X0 = np.where(big | across, a * 2, X0); W_ = np.where(big | across, 2, W_); Y0 = np.where(big | down, oy, Y0); H_ = np.where(big | down, 2, H_); return X0, Y0, W_, H_


def rimstone(X, Y, ramp_=None, seed=1, wet=0.0):
    """
    A: what still water left. Pans side by side, by the tile, one, two or four tiles to a pan, round at their corners; between them the rim, a pale smooth ridge two or three pixels broad that catches the light and throws a little shade into the pan. `wet`: how many still hold water.
    """
    x, y = X + 1.5 * (field(X, Y, 13, 61) - 0.5) * 2, Y + 1.5 * (field(X, Y, 13, 62) - 0.5) * 2; X0, Y0, W_, H_ = pans_at(np.floor(x / 16), np.floor(y / 16)); a, b = W_ * 8 - 1.3, H_ * 8 - 1.3; u, v = x - (X0 + W_ / 2) * 16, y - (Y0 + H_ / 2) * 16; r = np.minimum(np.minimum(a, b) * 0.86, 8.5); dx, dy = np.abs(u) - (a - r), np.abs(v) - (b - r); d = np.where((dx > 0) & (dy > 0), np.hypot(np.maximum(dx, 0), np.maximum(dy, 0)) - r, np.maximum(np.abs(u) - a, np.abs(v) - b)); own = hash_(X0, Y0, 63)
    _middle["at"] = (X - (X0 + W_ / 2) * 16, Y - (Y0 + H_ / 2) * 16, np.full(X.shape, 9.0, F)); side = u / a + v / b; t = np.full(X.shape, 5.4, F) + 0.8 * (d > 0.9); t = np.where(d < 0, 3.4 + 0.7 * (own - 0.5) + 0.5 * (d < -4.5), t); t = np.where((d < 0) & (d > -1.7) & (side < -0.1), 2.2, t); t = np.where((d < 0) & (d > -1.1) & (side > 0.5), 4.4, t); t = np.where((d >= 0) & (d < 1.0) & (side > 0.2), 6.6, t); c = tones(fine(ramp_ or RAMPS["rimstone"][0]), t)
    if wet: w = (d < -1.0) & (hash_(X0, Y0, 66) < wet); deep = np.clip((-d - 1.0) / 1.6, 0, 3); c = np.where(w[..., None], tones(POOL, deep), c); g = w & (np.abs(v + b * 0.34) < 0.55) & (np.abs(u + a * 0.28) < 1.6 + 2.4 * own) & (d < -2.4); c = np.where(g[..., None], np.array([140, 190, 188], F), c)
    return c


POOL = ramp("#416a70", "#457a82", "#46828c", "#417c8c")


CUPS = (["ss", "dl"], [".s.", "sdl", ".l."], [".sss.", "sdddl", ".lll."], [".sss..", "sdddd.", "sddddl", ".dddl.", "..ll.."], ["..sss..", ".sdddd.", "sdddddl", ".ddddl.", "..lll.."])


def cups(seed):
    """Where drops have fallen from the roof for as long as there has been one: small round cups in the stone, evenly all over and in no rows, most of them small; shade along the upper left of each, light along its lower right. Two sheets: what each pixel is of a cup (1 its shade, 2 its floor, 3 its light), and which cup."""
    e, who = np.zeros((SHEET, SHEET), int), np.zeros((SHEET, SHEET), F)
    for k, (x, y) in enumerate(spread(seed, 9.0)):
        q = h(k, 1, seed); c = CUPS[0 if q < 0.34 else 1 if q < 0.62 else 2 if q < 0.84 else 3 if q < 0.93 else 4]
        for b, r in enumerate(c):
            for a, t in enumerate(r):
                if t != ".": e[(int(y) + b) % SHEET, (int(x) + a) % SHEET] = " sdl".index(t); who[(int(y) + b) % SHEET, (int(x) + a) % SHEET] = h(k, 2, seed) if len(c) > 2 else 1.0
    return e, who


def rimstone_b(X, Y, ramp_=None, seed=1, wet=0.0):
    """B: smooth, and full of small cups where drops have fallen on it. `wet`: how many of the larger ones hold water."""
    e, who = sheet("cups", lambda: cups(8)); a, b = Y.astype(int) % SHEET, X.astype(int) % SHEET; k, own = e[a, b], who[a, b]; t = 4.0 + 0.9 * (field(X, Y, 60, 65) - 0.5) + np.select([k == 1, k == 2, k == 3], [-1.7, -1.0, 1.9], 0.0) + 0.9 * over(sheet("rime", lambda: grain(8, 7.5)), X, Y) * (k == 0); c = tones(fine(ramp_ or RAMPS["rimstone"][0]), t)
    if wet: w = (k == 2) & (own < wet); g = w & (e[(a - 1) % SHEET, b] == 1) & (e[a, (b - 1) % SHEET] != 1); c = np.where(w[..., None], np.array([70, 124, 136], F), c); c = np.where(g[..., None], np.array([156, 206, 204], F), c)
    return c


# what lies in a ground now and then, painted into one plain tile in so many, as the meadow has its daisies (decision 0096)
BITS = dict(
    earth=(dict(a="#e8c9b4", b="#c9a08c", c="#9a6a5c", d="#8a4a40"), [["ab..", "bc.a", ".d.b"], [".ab.ab", "bbc.bc", ".dd..d"], ["ab...", "bc.ab", "d..bc"]]),
    stone=(dict(a="#b6b4d0", b="#9492b2", c="#5e5c78", d="#4c4a62"), [["ab...", "bbc..", ".dd.a", "....b"], [".a..", "abc.", ".bcd"], ["ab.ab", "bc.bc"]]),
    ash=(dict(a="#8a7c80", b="#66595f", c="#4a4048", d="#565d6b"), [["ab..", "bc.a", ".d.b"], ["a..ab", "b..bc"], [".ab", "abc", ".d."]]),
    rimstone=(dict(a="#a6c4bd", b="#7fa19c", c="#3c5659", d="#33494d"), [["ab..", "bc.a", ".d.b"], [".ab", "abc", ".cd"]]),
    loam=(dict(a="#8fb552", b="#66924a", c="#435f38", d="#b0c878"), [["..a..", ".aba.", "dbcb.", "..c.."], [".a.a", "abba", ".bc."], ["d.a..", "abab.", ".cc.."]]))


def bits(c, name, X, Y, seed, one_in=15):
    pal, drawn = BITS[name]; tx, ty = np.floor(X / 16).astype(int), np.floor(Y / 16).astype(int); there = hash_(tx, ty, seed) < 1.0 / one_in; k = (hash_(tx, ty, seed + 1) * len(drawn)).astype(int); px, py = (X % 16).astype(int) - 3 - (hash_(tx, ty, seed + 2) * 6).astype(int), (Y % 16).astype(int) - 3 - (hash_(tx, ty, seed + 3) * 7).astype(int); out = c.copy()
    for n, rows in enumerate(drawn):
        for b, r in enumerate(rows):
            for a, q in enumerate(r):
                if q != ".": m = there & (k == n) & (px == a) & (py == b); out[m] = np.array([int(pal[q][p:p + 2], 16) for p in (1, 3, 5)], F)
    return out


LITTER = ramp("#6b5236", "#84673f", "#a07f4e")


def loam(X, Y, ramp_=None, seed=1):
    """Dark and soft: clods broader and fainter than the earth's, and what fell on them still in them: a bit of leaf or a twig now and then."""
    c = clods(X, Y, ramp_ or RAMPS["loam"][0], 71, 11.0, 0.8, 1.7, 1.2, 0.46, 3.2)
    for (q, size, share, ramp2, tone) in ((73, 15, 0.36, RAMPS["loam"][0], 3.9), (77, 17, 0.34, RAMPS["loam"][1], 0.6), (85, 29, 0.40, LITTER, 0.8)):
        i, j = np.floor(X / size).astype(int), np.floor(Y / size).astype(int); there = hash_(i, j, q) < share; p, r, k = (X - np.floor((i + 0.2 + 0.6 * hash_(i, j, q + 1)) * size)).astype(int), (Y - np.floor((j + 0.2 + 0.6 * hash_(i, j, q + 2)) * size)).astype(int), hash_(i, j, q + 3); way, L = (k * 4).astype(int), 2 + (k * 7 % 1 > 0.6)
        m = np.where(way == 0, (r == 0) & (p >= 0) & (p < L), np.where(way == 1, (p == r) & (p >= 0) & (p < L), np.where(way == 2, (p == -r) & (p >= 0) & (p < L), (r == 0) & (p >= 0) & (p < 2) | (r == 1) & (p == 0)))) & there; c = np.where(m[..., None], tones(ramp2, np.full(X.shape, tone) + (p == 0) * 0.7), c)
    return c


def moss(X, Y, amount=None):
    """The game's own moss (decision 0121): cushions, a carpet of them where much grows. Gives which places it covers, too."""
    on, tone = cushions(np.ones(X.shape, F) * 0.86 if amount is None else amount, X, Y, 9); return painted(tone), on


# ------------------------------------------------------------------------------------------------------------ patches

def blobs(tw, th, seed, every=8, share=0.6, small=1.1, large=2.0, on=None, likely=None):
    """Where patches of another ground lie: a few discs in a run, by the tile, about one patch to a square of so many tiles and none in others; nothing under two tiles, and none a tile wide."""
    T = np.zeros((th, tw), bool); ty, tx = np.mgrid[0:th, 0:tw]
    for j in range(-1, th // every + 1):
        for i in range(-1, tw // every + 1):
            k = lambda n: h(i, j, seed + n); x, y = (i + 0.15 + 0.7 * k(1)) * every, (j + 0.15 + 0.7 * k(2)) * every
            if k(0) >= share * (likely(x, y) if likely else 1.0): continue
            way = 6.28 * k(3); r = small + (large - small) * k(4)
            for n in range(2 + int(2 * k(5))): T |= np.hypot((tx + 0.5 - x) / (r * 1.15), (ty + 0.5 - y) / r) < 1; way += 1.6 * (k(6 + n) - 0.5); x, y, r = x + np.cos(way) * r * 1.1, y + np.sin(way) * r * 0.9, r * (0.75 + 0.35 * k(10 + n))
    if on is not None: T &= on
    q = np.pad(T, 1); whole = np.zeros_like(T)                                                                                      # only what is in a square of four
    for dy in (0, 1):
        for dx in (0, 1): whole |= q[1 - dy:1 - dy + th, 1 - dx:1 - dx + tw] & q[2 - dy:2 - dy + th, 1 - dx:1 - dx + tw] & q[1 - dy:1 - dy + th, 2 - dx:2 - dx + tw] & q[2 - dy:2 - dy + th, 2 - dx:2 - dx + tw]
    return T & whole


def inside(T, X, Y, seed, sigma=4.6, sway=(5.0, 3.0)):
    """How far each pixel lies inside a set of tiles: by the tiles, their corners round, the edge a little restless."""
    big = cv2.GaussianBlur(np.repeat(np.repeat(T, 16, 0), 16, 1).astype(F), (0, 0), sigma); on = (big > 0.5).astype(np.uint8); return cv2.distanceTransform(on, cv2.DIST_L2, 5) - cv2.distanceTransform(1 - on, cv2.DIST_L2, 5) + sway[0] * (field(X, Y, 17, seed) - 0.5) + sway[1] * (field(X, Y, 6, seed + 1) - 0.5)


def laid(img, T, what, X, Y, seed, where=None, over=True):
    """
    Another ground laid on a set of tiles. Between a ground and the same a shade darker or lighter the edge is soft and toothed: grains of the one lie in the other for two or three pixels, and there is no line. Moss lies on what is there as cushions do, thinning out.
    """
    if what is moss:
        amount = cv2.resize(T.astype(F), (T.shape[1] * 16, T.shape[0] * 16), interpolation=cv2.INTER_LINEAR); amount = amount * 1.12 - 0.26 + (field(X, Y, 13, seed) - 0.5) * 0.75 * np.minimum(1, amount * 2.4); c, m = moss(X, Y, np.clip(amount, 0, 0.94))
        if where is not None: m = m & where
        out = np.where(m[..., None], c, img); e = ~m & shifted(m, 0, 1); out[e] *= 0.66; e = ~m & shifted(m, 1, 0) & ~e; out[e] *= 0.82; return out
    _middle.pop("at", None); c = what(X, Y); at = _middle.pop("at", None)
    if at is not None:                                                                                                             # pieces lie whole: by where the middle of each is; the joint round the last ones belongs to them
        D = inside(T, X, Y, seed); u, v, edge = at; a, b = np.clip(np.round(X - X.min() - u).astype(int), 0, X.shape[1] - 1), np.clip(np.round(Y - Y.min() - v).astype(int), 0, X.shape[0] - 1); m = (D[b, a] > -1.5) & (edge > 0.45); m |= cv2.morphologyEx(m.astype(np.uint8), cv2.MORPH_CLOSE, np.ones((3, 3), np.uint8)) > 0
        if where is not None: m = m & where
        out = np.where(m[..., None], c, img); e = ~m & shifted(m, 0, 1); out[e] *= 0.88; return out
    D = inside(T, X, Y, seed) + 3.4 * (hash_(np.floor(X / 2), Y, seed + 7) - 0.5) * 1.0 + 1.6 * (hash_(X, np.floor(Y / 2), seed + 8) - 0.5); m = D > 0
    if where is not None: m = m & where
    return np.where(m[..., None], c, img)


GROUNDS = dict(earth=(earth, "earth"), loam=(loam, "loam"), stone=(stone, "stone"), stone_b=(stone_b, "stone"), ash=(ash, "ash"), ash_b=(ash_b, "ash"), rimstone=(rimstone, "rimstone"), rimstone_b=(rimstone_b, "rimstone"))


def patched(name, X, Y, seed, tw, th, where=None, on=None, every=8, wet=True, own=True):
    """A ground with its patches in it: the same a shade darker, less often a shade lighter, and (`own`) what else lies in it: clay in earth, moss in loam, water in the pans of rimstone."""
    base, kind = GROUNDS[name]; r = RAMPS[kind]; img = base(X, Y); free = np.ones((th, tw), bool) if on is None else on.copy(); full = lambda x, y: base(x, y, r[1], 1, 0.60)
    lines = [((clay if kind == "earth" else moss if kind == "loam" else full if kind == "rimstone" else None) if own else None, 0.75, 1.3, 2.1), (lambda x, y: base(x, y, r[1], 1), 0.70, 1.3, 2.2), (lambda x, y: base(x, y, r[2], 1), 0.45, 1.2, 1.8)]
    for k, (what, share, small, large) in enumerate(lines):
        if what is None: continue
        T = blobs(tw, th, seed + 40 * k, every, share, small, large, free); free &= ~(cv2.dilate(T.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0); img = laid(img, T, what, X, Y, seed + 40 * k, where)
    out = bits(img, kind, X, Y, seed + 91, 18); return out if where is None else np.where(where[..., None], out, img)


if __name__ == "__main__":
    from PIL import Image, ImageDraw, ImageFont
    old = lambda n: np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", n + ".png")).convert("RGB")).astype(F); tw, th, k = 14, 9, 3; W, H = tw * 16, th * 16; rows = []; yy, xx = np.mgrid[0:H, 0:W].astype(F)
    src = dict(earth=("field-earth", 104, 100), stone=("field-stone", 104, 100), ash=("border/ground", 640, 170), rimstone=("field-rimstone", 104, 100), loam=("border/ground", 16, 146)); font = lambda n: ImageFont.truetype(os.path.join(REPO, "assets", "fonts", "Tiny5.ttf"), n)
    def say(d, x, y, t, ft, c): [d.text((x + p, y + r), t, font=ft, fill=(24, 18, 26)) for p in (-4, 0, 4) for r in (-4, 0, 4)]; d.text((x, y), t, font=ft, fill=c)
    for (left, a), (right, b) in ((("EARTH now", None), ("EARTH new", ("earth", 7))), (("LOAM now", None), ("LOAM new", ("loam", 7))), (("STONE A", ("stone", 9)), ("STONE B", ("stone_b", 9))), (("ASH A", ("ash", 5)), ("ASH B", ("ash_b", 5))), (("RIMSTONE A", ("rimstone", 7)), ("RIMSTONE B", ("rimstone_b", 7)))):
        half = []
        for (t, what) in ((left, a), (right, b)):
            if what is None: q, y0, x0 = src[t.split()[0].lower()]; half.append(old(q)[y0:y0 + H, x0:x0 + W])
            else: half.append(patched(what[0], xx, yy, what[1], tw, th))
        img = np.concatenate([half[0], np.zeros((H, 6, 3), F), half[1]], 1); im = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((img.shape[1] * k, H * k), 0); d = ImageDraw.Draw(im); say(d, 20, 2, left, font(56), (255, 244, 222) if a is None else (255, 226, 150)); say(d, (W + 6) * k + 20, 2, right, font(56), (255, 226, 150)); rows += [np.asarray(im), np.zeros((18, im.size[0], 3), np.uint8)]
    Image.fromarray(np.concatenate(rows[:-1], 0)).save(sys.argv[1]); print(im.size)
