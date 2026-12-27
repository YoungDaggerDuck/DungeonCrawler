# The plain grounds of the caves drawn again (27 December 2026; the owner, of the grounds of the border: "A lot of the new ground tiles are also more interesting that old, so we can update old ones as well where needed. Although I believe grass/meadows, sand, and water are confirmed as is"; and: "what makes areas more alive is also mixing patches of
# tiles occasionally and only in a capacity that makes sense! As we do in meadows and sand/beaches"). So each ground is told by shapes, not by grain, and each has two others that lie in it here and there, a few tiles at a time, where it makes sense: gravel under a wall that crumbles, clay where water stood, moss where it is damp, crust where it was hot.
# Every one is a function of the place alone (where a pixel lies), so the game's painter can do the same; a patch is a set of tiles, its corners round, its edge a little restless.
#
#   python3 -W ignore tools/mockups/grounds.py out.png          old beside new, for each

import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import field, shifted, specks  # noqa: E402
from kit import h, ramp  # noqa: E402
from overgrowth import cushions, painted  # noqa: E402

F = np.float32
EARTH = ramp("#6e3f3c", "#8a5048", "#a56252", "#b8705c", "#c67f67", "#d59478", "#e4ac8c")
CLAY = ramp("#7c4a42", "#a2614e", "#bf775c", "#cf8a69", "#dd9f7a", "#eab893", "#f4d0ad")
STONE = ramp("#403f58", "#50506c", "#5f5f7e", "#6b6b8c", "#78789a", "#8989aa", "#9f9fbd")
RIME = ramp("#2b444a", "#365358", "#416166", "#4b6c70", "#577a7c", "#6a8f8d", "#86aba4")
LOAM = ramp("#3a3d2c", "#464a33", "#51563a", "#5b6141", "#676e4a", "#778056", "#8e9869")
LITTER = ramp("#5c4630", "#755738", "#8e6c44", "#a78454")
PEAT = ramp("#241f1b", "#2e2822", "#393129", "#453b31", "#52473a", "#635646")
MOSS = ramp("#26402c", "#315230", "#3f6636", "#527c3c", "#6d9747", "#8fb558", "#b4d072")
ASH = ramp("#4a4e5c", "#5a5f6e", "#686e7e", "#747b8b", "#818999", "#929aa9", "#a9b0bc")
CRUST = ramp("#2c2d38", "#383a46", "#454855", "#535665", "#636777", "#777c8c")
CINDER = ramp("#3a3942", "#46434d", "#544e58", "#655b63", "#7a6b70", "#94817f")
GRAVEL = ramp("#7c4b48", "#8d5c58", "#a0706a", "#b48780", "#c9a199", "#e0bfb4")


def tones(r, t): return np.asarray(r, F)[np.clip(np.round(t), 0, len(r) - 1).astype(int)]


def cells(X, Y, size, seed, jitter=0.86, flat=1.0):
    """Which of many points, strewn one to a square of `size`, is nearest to each place: how far the nearest and the next are, a number of its own for the nearest, and which way it lies."""
    i, j = np.floor(X / size).astype(int), np.floor(Y / size).astype(int); a, b = np.full(X.shape, 1e9, F), np.full(X.shape, 1e9, F); own, U, V = np.zeros(X.shape, F), np.zeros(X.shape, F), np.zeros(X.shape, F)
    for q in range(-1, 2):
        for p in range(-1, 2):
            I, J = i + p, j + q; px, py = (I + 0.5 + jitter * (hash_(I, J, seed) - 0.5)) * size, (J + 0.5 + jitter * (hash_(I, J, seed + 1) - 0.5)) * size; u, v = X - px, (Y - py) * flat; d = np.hypot(u, v); m = d < a; b = np.where(m, a, np.minimum(b, d)); a = np.where(m, d, a); own = np.where(m, hash_(I, J, seed + 2), own); U, V = np.where(m, u, U), np.where(m, v, V)
    return a, b, own, U, V


def hash_(i, j, seed):
    """A number between 0 and 1 for each pair of whole numbers."""
    x = (i.astype(np.int64) * 374761393 + j.astype(np.int64) * 668265263 + seed * 2147483647 + 12345) & 0xffffffff; x = ((x ^ (x >> 13)) * 1274126177) & 0xffffffff; x = x ^ (x >> 16); return (x & 0xffff).astype(F) / 65536.0


_middle = {}


def pebbles(X, Y, ramp_, seed, size=4.9, base=2.3):
    """Small stones side by side, each lit on its upper left."""
    a, b, own, u, v = cells(X, Y, size, seed, 0.9); _middle["at"] = (u, v, (b - a) * 0.5); edge = (b - a) * 0.5; t = base + 1.6 * (own - 0.5) + 0.9 * (u + v < -0.9) - 0.9 * (u + v > 1.2); t = np.where(edge < 0.55, 0.3, t); return tones(ramp_, t)


def plates(X, Y, ramp_, seed, size=13.0, base=3.0, broad=0.62, bevel=1.7, vary=1.4, flat=1.0, wobble=2.0):
    """Ground that has split: broad pieces, each of its own tone, a thin dark split between, a light edge toward the light."""
    x, y = X + wobble * (field(X, Y, 7, seed + 7) - 0.5) * 2, Y + wobble * (field(X, Y, 7, seed + 8) - 0.5) * 2; a, b, own, u, v = cells(x, y, size, seed, 0.80, flat); _middle["at"] = (u, v / flat, (b - a) * 0.5); edge = (b - a) * 0.5; t = base + vary * (own - 0.5) + 0.8 * ((edge < bevel) & (u + v < 0)) - 0.7 * ((edge < bevel) & (u + v > 0)); return tones(ramp_, np.where(edge < broad, 0.6, t)), edge, own


def marks(X, Y, seed, size, share):
    """Small things strewn: which pixels are within a hand of one, and where in it they lie."""
    i, j = np.floor(X / size).astype(int), np.floor(Y / size).astype(int); there = hash_(i, j, seed) < share; px, py = np.floor((i + 0.2 + 0.6 * hash_(i, j, seed + 1)) * size), np.floor((j + 0.2 + 0.6 * hash_(i, j, seed + 2)) * size); return there, (X - px).astype(int), (Y - py).astype(int), hash_(i, j, seed + 3)


# ------------------------------------------------------------------------------------------------------------ the grounds

def handfuls(c, X, Y, seed, size, share, ramp_, most=4):
    """Pebbles by handfuls: two to four together, each two or three pixels broad with a little shade under it, and then a stretch with none."""
    i, j = np.floor(X / size).astype(int), np.floor(Y / size).astype(int); there = hash_(i, j, seed) < share; mx, my = (i + 0.3 + 0.4 * hash_(i, j, seed + 1)) * size, (j + 0.3 + 0.4 * hash_(i, j, seed + 2)) * size
    for n in range(most):
        on = there & (hash_(i, j, seed + 3) * most > n - 0.5); px, py = np.floor(mx + 9 * (hash_(i, j, seed + 10 + n) - 0.5)), np.floor(my + 6 * (hash_(i, j, seed + 20 + n) - 0.5)); w = 1 + (hash_(i, j, seed + 30 + n) > 0.45).astype(int); p, q = (X - px).astype(int), (Y - py).astype(int); m = on & (p >= 0) & (p <= w) & (q >= 0) & (q <= np.minimum(w, 1)); t = 4.4 - 1.3 * ((p == w) | (q == np.minimum(w, 1))) - 0.8 * ((p == w) & (q == np.minimum(w, 1))); c = np.where(m[..., None], tones(ramp_, t), c)
        m = on & (p >= 1) & (p <= w + 1) & (q == np.minimum(w, 1) + 1) | on & (p == w + 1) & (q >= 1) & (q <= np.minimum(w, 1)); c = np.where(m[..., None], c * 0.80, c)
    return c


def clods(X, Y, ramp_, seed, size, base=3.0, vary=0.9, dark=1.1, light=0.9, there=0.42, blot=0.7, sway=2.6):
    """Soft ground trodden down: clods that have run together. Here one sees where they part, a thin dark line and the light on the next one's shoulder; there it is smooth."""
    a, b, own, u, v = cells(X + sway * (field(X, Y, 6, seed + 3) - 0.5) * 2, Y + sway * (field(X, Y, 6, seed + 4) - 0.5) * 2, size, seed, 0.92); edge = (b - a) * 0.5; some, rough = field(X, Y, 30, seed + 5), field(X, Y, 12, seed + 6); parted = rough > there; t = base + vary * (own - 0.5) + blot * (some > 0.62) - blot * (some < 0.38)
    split = (edge < 0.58) & parted; t = np.where(split, t - dark, t); t = np.where((edge < 1.6) & ~split & (u + v < -1.0) & parted, t + light, t); t = np.where((edge < 1.5) & ~split & (u + v > 1.4) & parted, t - 0.45, t); return tones(ramp_, t)


def earth(X, Y):
    """Home's: trodden earth, a handful of pebbles in it now and then."""
    return handfuls(clods(X, Y, EARTH, 1, 9.0), X, Y, 11, 34, 0.55, GRAVEL)


def clay(X, Y): return plates(X, Y, CLAY, 21, 12.5, 3.2)[0]
def gravel(X, Y): return pebbles(X, Y, GRAVEL, 31, 4.8, 2.3)


def stone(X, Y):
    """Bare rock underfoot: slabs of all sizes, laid by nobody, a few of them broken."""
    c, edge, own = plates(X, Y, STONE, 41, 17.0, 3.1, 0.60, 1.6, 1.5, 1.12, 1.6); d, e2, o2 = plates(X, Y, STONE, 47, 8.0, 2.8, 0.55, 1.4, 1.3, 1.0, 1.2); m = (own < 0.24) & (edge > 0.6); return np.where(m[..., None], d, c)


def rubble(X, Y): return pebbles(X, Y, STONE, 51, 5.2, 2.6)


def rime(X, Y):
    """Rimstone: what still water left, shelf over shelf, each a hair lower than the last, its edge a thin pale line."""
    f = field(X, Y * 1.15, 52, 61) * 0.88 + field(X, Y * 1.15, 18, 62) * 0.12; k = f * 9.0; n = np.floor(k); part = k - n; gx = np.abs(np.gradient(k, axis=1)) + np.abs(np.gradient(k, axis=0)) + 1e-3; far = part / gx; t = 2.7 + 1.0 * (hash_(n.astype(int), n.astype(int) * 0, 63) - 0.5) + 1.3 * (far < 1.0) - 0.7 * (((1 - part) / gx) < 1.0) + 0.5 * (field(X, Y, 9, 68) > 0.70); return handfuls(tones(RIME, t), X, Y, 67, 40, 0.40, RIME)


def pans(X, Y):
    """Shallow pans, each with the rim it left; there is still water in some."""
    x, y = X + 2.0 * (field(X, Y, 9, 61) - 0.5) * 2, Y + 2.0 * (field(X, Y, 9, 62) - 0.5) * 2; a, b, own, u, v = cells(x, y, 13.0, 64, 0.80, 1.12); _middle["at"] = (u, v / 1.12, (b - a) * 0.5); edge = (b - a) * 0.5; t = np.where(edge < 1.5, 4.4 + 0.8 * (u + v > 0) + 0.7 * (own - 0.5), 2.4 - 1.0 * ((edge < 2.9) & (u + v < 0)) + 0.7 * (own - 0.5)); c = tones(RIME, t); w = (own > 0.45) & (edge >= 2.2); g = w & (np.abs(v + 1.5) < 0.6) & (np.abs(u + 1.0) < 2.6 * own); c = np.where(w[..., None], np.array([58, 112, 126], F), c); return np.where(g[..., None], np.array([140, 196, 196], F), c)


def loam(X, Y):
    """Mossdeep's: dark and soft, what fell on it still in it: bits of leaf, twigs, a crumb of moss."""
    c = clods(X, Y, LOAM, 71, 11.0, 3.0, 0.8, 1.0, 0.8, 0.50, 0.8, 3.2)
    for (seed, size, share, ramp_, tone_) in ((73, 9, 0.34, LOAM, 5.0), (77, 11, 0.32, LOAM, 0.6), (81, 13, 0.36, MOSS, 2.6), (85, 23, 0.34, LITTER, 2.2)):
        ok, p, q, k = marks(X, Y, seed, size, share); way = (k * 4).astype(int); L = 2 + (k * 7 % 1 > 0.6); m = np.where(way == 0, (q == 0) & (p >= 0) & (p < L), np.where(way == 1, (p == q) & (p >= 0) & (p < L), np.where(way == 2, (p == -q) & (p >= 0) & (p < L), (q == 0) & (p >= 0) & (p < 2) | (q == 1) & (p == 0)))); m = m & ok; c = np.where(m[..., None], tones(ramp_, np.full(X.shape, tone_) + (p == 0) * 0.8), c)
    return c


def peat(X, Y): f = field(X, Y, 8, 91); g = np.abs(field(X * 0.55, Y, 9, 92) - 0.5) < 0.035; return np.where(g[..., None], tones(PEAT, 4.2 + 0.0 * f), tones(PEAT, 2.0 + 1.0 * (f > 0.62) - 1.0 * (f < 0.38)))
def moss(X, Y, amount=None):
    """The game's own moss (decision 0121): cushions, a carpet of them where much grows. Gives which places it covers, too."""
    on, tone = cushions(np.ones(X.shape, F) * 0.86 if amount is None else amount, X, Y, 9); return painted(tone), on


def ash(X, Y):
    """The Cinderways': ash that has lain and been blown about, in low ripples here and smooth there."""
    some = field(X, Y, 23, 101); wave = np.sin((Y + 5.0 * field(X * 0.7, Y, 15, 102) * 2 + 1.2 * np.sin(X / 9.0)) * 1.06); there = field(X, Y, 17, 103); t = 3.1 + 0.9 * (some > 0.60) - 0.9 * (some < 0.40); t = t + np.where(there > 0.50, 0.9 * (wave > 0.74) - 0.9 * (wave < -0.86), 0.0); c = tones(ASH, t)
    return handfuls(c, X, Y, 105, 36, 0.5, CINDER)


def crust(X, Y): return plates(X, Y, CRUST, 111, 11.5, 2.9, 0.62, 1.6, 1.4)[0]
def cinders(X, Y): return pebbles(X, Y, CINDER, 121, 4.4, 2.2)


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
    a = T.copy(); q = np.pad(T, 1); whole = np.zeros_like(T)                                                                        # only what is in a square of four
    for dy in (0, 1):
        for dx in (0, 1): sq = q[1 - dy:1 - dy + th, 1 - dx:1 - dx + tw] & q[2 - dy:2 - dy + th, 1 - dx:1 - dx + tw] & q[1 - dy:1 - dy + th, 2 - dx:2 - dx + tw] & q[2 - dy:2 - dy + th, 2 - dx:2 - dx + tw]; whole |= sq
    return a & whole


def edge_of(T, X, Y, seed, sigma=4.6, sway=(5.0, 3.0)):
    """How far each pixel lies inside a set of tiles: by the tiles, their corners round, the edge a little restless."""
    big = cv2.GaussianBlur(np.repeat(np.repeat(T, 16, 0), 16, 1).astype(F), (0, 0), sigma); on = (big > 0.5).astype(np.uint8); return cv2.distanceTransform(on, cv2.DIST_L2, 5) - cv2.distanceTransform(1 - on, cv2.DIST_L2, 5) + sway[0] * (field(X, Y, 17, seed) - 0.5) + sway[1] * (field(X, Y, 6, seed + 1) - 0.5)


def laid(img, T, what, X, Y, seed, where=None):
    """Another ground laid on a set of tiles: a dark line under its southern edge and a light one along the edge toward the light. Moss lies on what is there as cushions do, thinning out."""
    if what is moss:
        amount = cv2.resize(T.astype(F), (T.shape[1] * 16, T.shape[0] * 16), interpolation=cv2.INTER_LINEAR); amount = amount * 1.12 - 0.26 + (field(X, Y, 13, seed) - 0.5) * 0.75 * np.minimum(1, amount * 2.4); c, m = moss(X, Y, np.clip(amount, 0, 0.94))
        if where is not None: m = m & where
        out = np.where(m[..., None], c, img); e = ~m & shifted(m, 0, 1); out[e] *= 0.66; e = ~m & shifted(m, 1, 0) & ~e; out[e] *= 0.82; return out
    D = edge_of(T, X, Y, seed); _middle.pop("at", None); c = what(X, Y); at = _middle.pop("at", None)
    if at is None: m = D > 0
    else:                                                                                                                          # whole stones: by where the middle of each lies; the split round the last ones belongs to them
        u, v, edge = at; a, b = np.clip(np.round(X - X.min() - u).astype(int), 0, X.shape[1] - 1), np.clip(np.round(Y - Y.min() - v).astype(int), 0, X.shape[0] - 1); m = (D[b, a] > -1.5) & (edge > 0.45)
        n = m.astype(np.uint8); m |= (cv2.morphologyEx(n, cv2.MORPH_CLOSE, np.ones((3, 3), np.uint8)) > 0)
    if where is not None: m = m & where
    out = np.where(m[..., None], c, img); e = ~m & shifted(m, 0, 1); out[e] *= 0.80; e = ~m & shifted(m, 1, 0) & ~e; out[e] *= 0.90
    if at is None: e = m & (D < 1.3) & ~shifted(m, 1, 1); out[e] = np.minimum(255, out[e] * 1.10)
    return out


def patched(base, others, tw, th, seed):
    """A stretch of a ground with its others lying in it."""
    yy, xx = np.mgrid[0:th * 16, 0:tw * 16].astype(F); img = base(xx, yy); free = np.ones((th, tw), bool)
    for k, (what, every, share, small, large) in enumerate(others): T = blobs(tw, th, seed + 40 * k, every, share, small, large, free); free &= ~(cv2.dilate(T.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0); img = laid(img, T, what, xx, yy, seed + 40 * k)
    return img


SETS = dict(earth=(earth, [(clay, 8, 0.8, 1.2, 2.0), (gravel, 7, 0.55, 1.0, 1.5)]), stone=(stone, [(rubble, 7, 0.7, 1.1, 1.8)]), rimstone=(rime, [(pans, 8, 0.8, 1.2, 2.2)]), loam=(loam, [(moss, 7, 0.85, 1.2, 2.2), (peat, 8, 0.6, 1.0, 1.6)]), ash=(ash, [(crust, 8, 0.8, 1.2, 2.1), (cinders, 7, 0.55, 1.0, 1.5)]))

if __name__ == "__main__":
    from PIL import Image, ImageDraw, ImageFont
    REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); old = lambda n: np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", n + ".png")).convert("RGB")).astype(F); tw, th, k = 14, 9, 3; W, H = tw * 16, th * 16; rows = []
    src = dict(earth=("field-earth", 104, 100), stone=("field-stone", 104, 100), rimstone=("field-rimstone", 104, 100), loam=("border/ground", 16, 146), ash=("border/ground", 640, 170)); says = dict(earth=("EARTH", "clay and gravel in it"), stone=("STONE", "rubble in it"), rimstone=("RIMSTONE", "pans of water in it"), loam=("LOAM", "moss in it"), ash=("ASH", "crust and cinders in it")); font = lambda n: ImageFont.truetype(os.path.join(REPO, "assets", "fonts", "Tiny5.ttf"), n)
    for name, (base, others) in SETS.items():
        q, y0, x0 = src[name]; a = old(q)[y0:y0 + H, x0:x0 + W]; img = np.concatenate([a, np.zeros((H, 6, 3), F), patched(base, others, tw, th, dict(earth=7, stone=7, rimstone=11, loam=7, ash=5)[name])], 1); im = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((img.shape[1] * k, H * k), 0); d = ImageDraw.Draw(im)
        def say(x, y, t, ft, c): [d.text((x + p, y + r), t, font=ft, fill=(24, 18, 26)) for p in (-4, 0, 4) for r in (-4, 0, 4)]; d.text((x, y), t, font=ft, fill=c)
        say(20, 2, says[name][0] + " now", font(56), (255, 244, 222)); say((W + 6) * k + 20, 2, "NEW", font(56), (255, 226, 150)); say((W + 6) * k + 20, H * k - 52, says[name][1], font(40), (255, 244, 222)); rows += [np.asarray(im), np.zeros((18, im.size[0], 3), np.uint8)]
    Image.fromarray(np.concatenate(rows[:-1], 0)).save(sys.argv[1]); print(im.size)
