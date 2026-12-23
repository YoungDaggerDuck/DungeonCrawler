# The other old foliage, two looks of each to choose from (the owner, 23 December 2026: "Next let's improve looks of mushrooms and other old foliage! Show me similar graphics style and something to choose from"): leaf clumps, the four tall
# grasses with heads, the pale lily of the ponds, moss, roots; and what is left of a plant that is cut. Drawn as the low plants are (greenery.py, decision 0133): a tile wide, light from the upper left, soft edges of each thing's own colour.
#
#   python3 -I tools/mockups/oldleaf.py out.png

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from fungi import CAPS, over, old, paste, glow, grounds, stalk  # noqa: E402
from greenery import CAT, G, HEART, Plant, put, smooth  # noqa: E402
from kit import h, ramp  # noqa: E402

PLUME = ramp("#a98a7c", "#c2a590", "#d8bfa4", "#e9d5b8", "#f5e8cf", "#fdf6e4", "#ffffff")
TAN = ramp("#8a5a26", "#a8722e", "#c48e3a", "#dcab4e", "#eec66c", "#f9de94", "#fff2c4")
RUST = ramp("#6e2a22", "#8e3a2a", "#ae5034", "#cc6c42", "#e48c58", "#f4b07c", "#ffd6ae")
ICE = ramp("#4a8c96", "#62aab0", "#82c6c6", "#a6deda", "#c8f0e8", "#e6fbf4", "#ffffff")
MOSS = ramp("#1d4a3a", "#246046", "#2f7a52", "#44985e", "#66b66c", "#94d284", "#c8eea8")
BARK = ramp("#4e2a1e", "#6a3a26", "#885030", "#a66a3e", "#c48852", "#deaa70", "#f2cc98")


def head(p, x, y, high, wide, lean, pal, feather=True):
    """A seed head: widest a third of the way up, to a point, light on its left; `feather`: its edge ragged. `lean`: how far its tip hangs over."""
    M, T = np.zeros_like(p.on), np.zeros_like(p.t)
    for r in range(high):
        f = r / max(high - 1, 1); w = max(1, int(round(wide * (1 - abs(f - 0.34) ** 1.5 * 1.7)))); c = x + lean * f * f; a = int(np.floor(p.ox + c - w / 2 + 0.5)) + (1 if feather and r % 3 == 2 and w > 2 else 0); b = p.oy - y - r - 1 + (int(round(abs(lean) * 0.35 * f * f)) if abs(lean) > 2 else 0)
        for k in range(w): M[b, a + k] = True; T[b, a + k] = 4.9 - 1.9 * (k + 0.5) / w - 0.5 * ((r + k) % 3 == 0) + 0.4 * (f > 0.6)
    over(p, M, T, pal)


def headed(seed, look, kind):
    """A tall grass with heads. A: a full clump, its heads standing close over it. B: a loose one, long stalks that part and hang, a few blades at the foot."""
    p = Plant(44, 52, 10); j = lambda k, n: h(k, n, seed) - 0.5; body, pal, (hh, w), feather = {"pampas": ("deep", PLUME, (9, 4), True), "foxtails": ("leaf", TAN, (8, 3), True), "seed-grass": ("leaf", RUST, (6, 3), True), "sedge": ("teal", CAT, (6, 2), False)}[kind]; tall = {"pampas": 13, "foxtails": 12, "seed-grass": 13, "sedge": 11}[kind]
    if look == "A":
        for k, (x, y) in enumerate(((-5.0, tall - 4.5), (5.0, tall - 3.0), (0.0, tall + 1.5))): y = int(round(y + 1.6 * j(k, 1))); p.leaf([(x * 0.4, 0), (x * 0.7, y * 0.5), (x, y)], 1, 0.2, 0.2, dark=0.3); head(p, x, y, hh, w, 0.9 * np.sign(x), 1, feather)
        for k, (x, y, hx) in enumerate(((-2.2, 12, -2), (2.4, 11, 2), (-4.6, 9, -2.2), (4.8, 8.4, 2.2), (0.2, 9.5, 0.6), (-3.8, 5, -3.0), (4.0, 4.6, 3.0))): p.leaf([(x * 0.4, 0), (x * 0.6, y * 0.6), (x, y + 0.8 * j(k, 2)), (x + hx, y - 1.2 - 0.25 * abs(x))], 2, 0.1 - 0.4 * (k < 2), 1.2, dark=0.28, thin=0.62)
    else:
        for k, (x, y, lean) in enumerate(((-4.4, tall - 3, -2.8), (4.2, tall - 0.5, 2.8), (-0.8, tall + 3, 1.6))): y = int(round(y + 1.8 * j(k, 1))); p.leaf([(x * 0.15, 0), (x * 0.35, y * 0.6), (x, y)], 1, 0.6, 0.3, dark=0.2); head(p, x, y, hh, max(2, w - 1), lean, 1, feather)
        for k, (x, y, hx) in enumerate(((-3.2, 6.6, -3.2), (3.4, 6.0, 3.2), (0.6, 8.0, 1.4), (-2.0, 3.6, -3.4), (2.4, 3.2, 3.2))): p.leaf([(x * 0.3, 0), (x * 0.6, y * 0.7), (x, y + 0.8 * j(k, 2)), (x + hx, y - 1.6)], 2, 0.15, 1.2, dark=0.25, thin=0.55)
    return p.rim().sheet(G[body], pal)


TREFOIL = ["..lbl..", "..bwm..", "lb.d.lm", "bwldbwm", ".lm.lm."]


def clump(seed, look):
    """What covers the ground. A: clover, leaves of three with a pale mark on each. B: a low rosette of round leaves, seen well from above."""
    p = Plant(40, 40, 12); j = lambda k, n: h(k, n, seed) - 0.5
    if look == "A":
        p.lay((p.X / 4.6) ** 2 + ((p.Y - 4.4) / 3.4) ** 2 < 1, np.full(p.t.shape, 0.9, np.float32))
        spots = ((1, 9), (-5, 6), (5, 4), (-2, 1)) if seed % 2 else ((-3, 8), (4, 7), (0, 2))
        for x, y in spots:
            M, T = np.zeros_like(p.on), np.zeros_like(p.t)
            for b, row in enumerate(TREFOIL):
                for a, c in enumerate(row):
                    if c != ".": M[p.oy - y - 4 + b, p.ox + x - 3 + a] = True; T[p.oy - y - 4 + b, p.ox + x - 3 + a] = dict(w=5.4, b=4.4, l=3.8, m=3.0, d=1.9)[c] - 0.3 * (x > 2)
            over(p, M, T, 0, 1.2)
    else:
        for k, (a, r) in enumerate(((95, 5.6), (150, 5.8), (35, 5.6), (195, 5.2), (-15, 5.2), (240, 3.8), (300, 3.8), (90, 1.2))):
            a = np.radians(a + 16 * j(k, 1)); x, y = np.cos(a) * r * 1.02, 5.2 + np.sin(a) * r * 0.82; R = 2.7 + 0.4 * j(k, 2); u, v = p.X - x, p.Y - y; q = np.hypot(u, v * 1.1); rib = np.abs(u * np.sin(a) - v * np.cos(a)) < 0.55
            over(p, q < R, 3.7 - 0.32 * u + 0.36 * v + (0.9 if k == 7 else 0) - 1.0 * (rib & (q < R - 0.8)) + 0.3 * j(k, 3), 0, 1.5)
    return p.rim().sheet(G["deep" if seed % 2 else "leaf"])


def pad(p, x, y, w, hh, cut, t=0.0):
    u, v = (p.X - x) / (w / 2), (p.Y - y) / (hh / 2); a = np.degrees(np.arctan2(v, u)); M = (np.hypot(u, v) < 1) & ~((np.abs((a - cut + 180) % 360 - 180) < 20) & (np.hypot(u, v) > 0.15)); vein = (np.abs(((a - cut) % 60) - 30) < 6) & (np.hypot(u, v) > 0.3); over(p, M, 3.4 - 0.5 * u + 0.5 * v + 0.9 * (np.hypot(u, v) > 0.78) * (v > -0.2) + 0.5 * vein + t, 0, 1.4)


def lily(seed, look):
    """The pale lily that lights a pond. A: an open star on its pad. B: a tall cup, closed at the top, over two pads."""
    p = Plant(40, 40, 12)
    if look == "A":
        pad(p, 0.5 if seed else -1, 3.0, 14, 9.6, -30 if seed else 215); pad(p, -5 if seed else 6, 8.0, 5.4, 4, 90) if seed else None; x, y = (0.5, 5.0) if seed else (-1.0, 5.4)
        for k, (a, r, L) in enumerate(((90, 4.4, 0), (35, 4.6, -0.3), (145, 4.6, 0.3), (-5, 4.6, -0.5), (185, 4.6, 0.2), (235, 3.6, 0.6), (305, 3.6, 0.3))): a = np.radians(a); p_ = [(x, y), (x + np.cos(a) * r * 0.5, y + np.sin(a) * r * 0.42), (x + np.cos(a) * r, y + np.sin(a) * r * 0.80 + 0.6)]; p.leaf(p_, 2, L + 0.6, 0.8, dark=0.18, pal=1, thin=0.80, gap=1.6)
        for a, b, t in ((0, 0, 5.2), (-1, 0, 6), (0, 1, 4.6), (-1, 1, 5.4)): p.on[p.oy - int(y) - b, p.ox + int(x) + a] = True; p.t[p.oy - int(y) - b, p.ox + int(x) + a] = t; p.pal[p.oy - int(y) - b, p.ox + int(x) + a] = 2
    else:
        pad(p, -2.5, 2.4, 11, 7, 200); pad(p, 5.0, 4.4 if seed else 1.0, 6.4, 4.4, 60, -0.3); x, y = -0.5, 4.0
        for k, (a, high, w, L) in enumerate(((-3.0, 7.0, 3, -0.3), (3.0, 7.0, 3, -0.8), (0.0, 9.6, 3, 0.0), (-1.8, 6.6, 3, 0.7), (1.8, 6.4, 3, 0.2))): p.leaf([(x + a * 0.2, y), (x + a * 1.5, y + high * 0.45), (x + a * (0.55 if seed else 1.0), y + high)], w, L + 0.4, 0.9, dark=0.15, pal=1, thin=0.70, gap=1.6)
    return p.rim().sheet(G["deep"], ICE, CAPS["amber"])


def moss(seed, look):
    """Moss that is growing up into a glowcap. A: a soft cushion with small lights on hairs. B: feathery fronds, a light at the tip of some."""
    p = Plant(40, 40, 12)
    if look == "A":
        for k, (x, y, r) in enumerate(((-2.6, 4.6, 4.4), (3.4, 4.2, 4.0), (0.4, 3.0, 4.4)) if seed else ((0.0, 5.0, 4.8), (-4.2, 3.2, 3.6), (4.2, 3.0, 3.6), (0.2, 2.4, 3.6))): q = np.hypot(p.X - x, (p.Y - y) * 1.25); s = ((p.xx * 3 + p.yy * 5 + k) % 7 == 0) * 0.9 - ((p.xx * 2 + p.yy * 3) % 5 == 0) * 0.6; over(p, (q < r) & (p.Y > 0), 3.4 - 0.22 * (p.X - x) + 0.34 * (p.Y - y) + s, 0, 1.6)
    else:
        for k, (P, b) in enumerate((([(0, 0), (-0.4, 6), (-1.4, 11)], 0), ([(0, 0), (-2.6, 5), (-5.6, 8.0)], -0.2), ([(0, 0), (2.4, 5), (5.6, 8.6)], -0.4), ([(0, 0), (-3, 2.6), (-7, 3.6)], 0.4), ([(0, 0), (3, 2.4), (7, 3.2)], 0.2), ([(0, 0), (0.8, 3.6), (1.6, 6.6)], 0.5))): p.leaf([(x * (1 if seed else -1), y) for x, y in P], 1, b + 0.6, 0.9, dark=0.2, comb=2.0, gap=1.4)
    for (x, y) in ((-3, 9.6), (2.6, 10.4), (5.4, 7.2)) if look == "A" else ((-1.4, 11.4), (5.6, 9.0), (-5.8, 8.2)):
        x = x if seed else -x
        if look == "A": p.leaf([(x * 0.7, 4), (x * 0.8, 6), (x, y)], 1, 1.6, 0.5)
        p.stamp(["cb", "ba"], x, y + 1, dict(a=2.6, b=4.0, c=5.6), 1)
    return p.rim().sheet(MOSS, CAPS["teal"])


def roots(seed, look="A"):
    """Roots that come up out of the ground and go down again, that give wood: two arches, one behind the other, with air under them. (A knot of arms and a winding root were tried and dropped: a spider, and a croissant.)"""
    p = Plant(44, 40, 12)
    for P, w, b in (([(1.6, 1), (3.0, 9), (6.4, 9), (7.2, 0)], 2, -0.5), ([(-7, 0), (-6.4, 14), (2.4, 14), (3.0, 0)], 2, 0.3)): p.leaf([((x if not seed else -x), y) for x, y in P], w, b + 0.35, -0.2, dark=0.0001, gap=1.3, thin=0.9, foot=0)
    q = p.on & ((p.xx + 2 * p.yy) % 6 == 0); p.t[q] -= 0.8; p.t[p.on] = np.maximum(p.t[p.on], 1.0); return p.rim().sheet(BARK)


def stub(kind):
    """What is left of a plant that is cut: its foot, a few short stalks with pale cut ends, in the plant's own colours. It lies in its tile, low."""
    p = Plant(40, 36, 12); pal, n, tall, w = {"cut-grass": ("leaf", 6, 4.2, 1), "cut-fern": ("deep", 5, 3.6, 2), "cut-reeds": ("deep", 4, 5.4, 2), "cut-fanleaf": ("teal", 4, 3.4, 2), "cut-bush": ("leaf", 5, 5.0, 2), "mushroom-spawn": ("leaf", 0, 0, 1)}[kind]
    if kind == "mushroom-spawn":
        for (x, y, r) in ((-3, 1.4, 1.7), (1.2, 2.8, 2.0), (4.4, 1.0, 1.5)): over(p, np.hypot(p.X - x, (p.Y - y) * 1.2) < r, 4.4 - 0.5 * (p.X - x) + 0.4 * (p.Y - y), 1)
        return p.rim().sheet(G["leaf"], ramp("#8a5a44", "#a8765a", "#c49676", "#dab494", "#ecd0b2", "#f8e6d0", "#ffffff"))
    woody = kind == "cut-bush"; wide = 2 if w == 2 else 1
    places = ((-5, 2, 0), (-2, 3, 1), (1, 3, 1.4), (4, 2, 0.4), (-3, 0, 0), (0, 0, 0.6), (3, 0, -0.2)) if w == 1 else ((-5, 2, 0), (-1, 3, 1), (3, 2, 0.6), (-3, 0, 0), (1, 0, 0.4)) if n > 4 else ((-4, 2, 0), (0, 3, 1), (3, 1, 0.2), (-1, 0, -0.4))
    for x, y, more in places:                                                                 # each a short stalk by itself: light down its left, a pale cut end
        top = int(round(tall + more)); a, b = p.oy - y - 1, p.ox + x
        for r in range(top):
            for c in range(wide + 1): p.on[a - r, b + c] = True; p.t[a - r, b + c] = 6 if r == top - 1 and c < wide else 4.6 if r == top - 1 else (3.7 if c == 0 else 2.2 if c == wide else 3.0) - (1.0 if r == 0 else 0); p.pal[a - r, b + c] = 1 if woody or (r == top - 1 and kind != "cut-grass") else 0
    if kind in ("cut-bush", "cut-fern"):
        for s_, y in ((-1, 1.6), (1, 1.2)): p.leaf([(s_ * 3.4, 0), (s_ * 5.4, y + 1.4), (s_ * 7.4, y - 0.4)], 2, 0.3, 0.9, dark=0.1)
    return p.sheet(G[pal], BARK if woody else PALEGREEN)


PALEGREEN = ramp("#7f9a5a", "#93ae66", "#a8c276", "#bcd388", "#d0e29c", "#e2efb4", "#f0f7cc")


ROWS = (("leaf-clump", 27, lambda L, k: clump(k, L)), ("pampas", 36, lambda L, k: headed(k, L, "pampas")), ("foxtails", 35, lambda L, k: headed(k, L, "foxtails")), ("seed-grass", 34, lambda L, k: headed(k, L, "seed-grass")), ("sedge", 32, lambda L, k: headed(k, L, "sedge")),
        ("pale-lily", 32, lambda L, k: lily(k, L)), ("moss-clump", 30, lambda L, k: moss(k, L)), ("roots", 28, lambda L, k: roots(k, L)))
WORDS = {"leaf-clump": "Leaf clump", "pampas": "Pampas", "foxtails": "Foxtail", "seed-grass": "Seed grass", "sedge": "Sedge", "pale-lily": "Pond lily", "moss-clump": "Moss", "roots": "Roots"}
STUBS = ("cut-grass", "cut-fern", "cut-reeds", "cut-fanleaf", "cut-bush", "mushroom-spawn")


def board(path, times=5):
    from PIL import Image, ImageDraw, ImageFont
    g, m = grounds(); W, top = 236, 16; last = 46; H = top + sum(r[1] for r in ROWS) + last; im = np.zeros((H, W, 3), np.float32); im[:top] = 28; y = top; texts = []; water = np.array([24, 52, 74], np.float32)
    for name, hh, make in ROWS:
        cave = name in ("pale-lily", "moss-clump", "roots"); im[y:y + hh] = water * (1 + 0.10 * np.sin(np.arange(W) / 5.0 + np.arange(hh)[:, None] / 1.7)[..., None] * (np.arange(hh)[:, None, None] % 5 == 0)) if name == "pale-lily" else m[:hh, :W] * 0.8 if cave else g[8:8 + hh, :W]; foot = y + hh - 7; texts.append((y + 2, WORDS[name], cave)); xs = [74]
        if not cave and name != "leaf-clump": xs = [66, 86]
        if name == "leaf-clump": xs = [66, 86]
        cells = [(118 + 24 * k + 62 * n, make(L, k)) for n, L in enumerate("A" if name == "roots" else "AB") for k in (0, 1)]
        if name in ("pale-lily", "moss-clump"):
            for x in xs + [c[0] for c in cells]: glow(im, x, foot - 6, (90, 210, 200), 20, 0.45 if name == "pale-lily" else 0.25)
        for k, x in enumerate(xs): a, ox, oy = old(name, k); paste(im, a, x - ox, foot + 4 - oy)
        for x, s in cells: put(im, s, x, foot)
        y += hh
    im[y:] = g[30:30 + last, :W]; cut = y
    for k, n in enumerate(STUBS): a, ox, oy = old(n, 0); paste(im, a, 66 + k * 28 - ox, cut + 18 - oy); put(im, stub(n), 66 + k * 28, cut + 38)
    out = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * times, H * times), 0); d = ImageDraw.Draw(out); f = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 32); s = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 25)
    for x, t in ((66, "Now"), (122, "A"), (186, "B")): d.text((x * times, 20), t, font=f, fill=(240, 240, 240))
    say = lambda x, y, t: d.text((x * times, y * times), t, font=s, fill=(255, 255, 255), stroke_width=4, stroke_fill=(24, 24, 24))
    for y, t, cave in texts: say(3, y + 8, t)
    say(3, cut + 9, "Cut, now"); say(3, cut + 30, "Cut, new"); d.line([(0, cut * times), (W * times, cut * times)], fill=(28, 28, 28), width=4)
    for x in (100, 164): d.line([(x * times, top * times), (x * times, cut * times)], fill=(28, 28, 28), width=3)
    out.save(path)


if __name__ == "__main__": board(sys.argv[1])
