# Look variants for milestone 18 (decision 0088): the same small meadow scene, a pond, a path of earth and a few things
# growing, painted eight ways, so the owner can choose a look before anything is built into the game. A mock-up only:
# nothing here is the game's code, and every picture is painted from these lines (no picture is read).
#
#   python3 -I tools/mockups/look_variants.py [out folder]     (default build/mockups/looks)
#
# Each variant is a recipe: how grass is textured, how its edge meets earth, how the pond is sunk, what grows at its
# edge, and how light lies over it all. One scene, one tile size (16), drawn at four times.

import math
import os
import sys

import numpy as np
from PIL import Image

TS = 16
MAP = [
    "gggggggggggggggggggggg",
    "gggggggggggggggggggggg",
    "gggggggggwwwwwgggggggg",
    "gggggggwwwwwwwwggggggg",
    "ggggggwwwwwwwwwwgggggg",
    "ggggggwwwwwwwwwggggggg",
    "gggggggwwwwwwwgggggggg",
    "gggggggggwwwgggggggggg",
    "gggggggggggggggggggggg",
    "dddddggggggggggggggggg",
    "gggdddddddgggggggggggg",
    "gggggggggdddddddgggggg",
    "gggggggggggggggddddddd",
]
W, H = len(MAP[0]), len(MAP)
PW, PH = W * TS, H * TS


def tile(tx, ty):
    if 0 <= ty < H and 0 <= tx < W:
        return MAP[ty][tx]
    return "g"


def h(x, y, s=0):
    # A hash of whole numbers to [0, 1): the same on every run.
    n = (x * 374761393 + y * 668265263 + s * 2147483647) & 0xFFFFFFFF
    n = ((n ^ (n >> 13)) * 1274126177) & 0xFFFFFFFF
    n ^= n >> 16
    return (n & 0xFFFFFF) / float(0x1000000)


def noise(x, y, size, s=0):
    # Smooth value noise, cells `size` pixels across.
    fx, fy = x / size, y / size
    ix, iy = math.floor(fx), math.floor(fy)
    tx, ty = fx - ix, fy - iy
    tx, ty = tx * tx * (3 - 2 * tx), ty * ty * (3 - 2 * ty)
    a, b = h(ix, iy, s), h(ix + 1, iy, s)
    c, d = h(ix, iy + 1, s), h(ix + 1, iy + 1, s)
    return (a * (1 - tx) + b * tx) * (1 - ty) + (c * (1 - tx) + d * tx) * ty


def hexc(s):
    return np.array([int(s[i:i + 2], 16) for i in (1, 3, 5)], dtype=float)


def ramp(*cs):
    return [hexc(c) for c in cs]


def is_water(tx, ty):
    return tile(tx, ty) == "w"


def dist_to(px, py, kind, reach=2):
    # Distance in pixels from a pixel to the nearest tile of a kind within `reach` tiles (0 inside it).
    tx, ty = px // TS, py // TS
    best = 99.0
    for oy in range(-reach, reach + 1):
        for ox in range(-reach, reach + 1):
            if tile(tx + ox, ty + oy) != kind:
                continue
            x0, y0 = (tx + ox) * TS, (ty + oy) * TS
            dx = max(x0 - px - 0.5, 0, px + 0.5 - (x0 + TS))
            dy = max(y0 - py - 0.5, 0, py + 0.5 - (y0 + TS))
            best = min(best, math.hypot(dx, dy))
    return best


# ---------------------------------------------------------------------------------------------------- grass textures

def grass_plain(G, flowers=True):
    def f(x, y):
        lx, ly, tx, ty = x % TS, y % TS, x // TS, y // TS
        c = G[2]
        if flowers:
            # Tiny four-petal flowers, none in the middle; a dash of light; a speck.
            for i in range(2):
                if h(tx, ty, 50 + i) < 0.55:
                    fx, fy = 2 + int(h(tx, ty, 60 + i) * 12), 2 + int(h(tx, ty, 70 + i) * 12)
                    if (abs(lx - fx) + abs(ly - fy) == 1):
                        return G[4] if not (ly > fy and h(tx, ty, 80 + i) < 0.4) else G[1]
            dx, dy = int(h(tx, ty, 90) * 13), int(h(tx, ty, 91) * 16)
            if ly == dy and dx <= lx < dx + 2:
                return G[3]
            if h(x, y, 92) < 0.008:
                return G[1]
        return c
    return f


def grass_soft(G):
    # Broad soft patches of lighter grass checkered into the body, and tiny flowers: calm, Core-Keeper-like floors.
    base = grass_plain(G)

    def f(x, y):
        c = base(x, y)
        if c is not G[2]:
            return c
        n = noise(x, y, 22, 3)
        if n > 0.62 and (x + y) % 2 == 0:
            return G[3]
        if n > 0.72:
            return G[3]
        if n < 0.30 and (x + y) % 2 == 0:
            return G[1]
        return c
    return f


def grass_weave(G):
    def f(x, y):
        stroke = (y + (x & 1)) >> 1
        r = h(x, stroke, 7)
        n = noise(x, y, 30, 4)
        t = 1 if r < 0.16 else 2 if r < 0.55 else 3 if r < 0.9 else 4
        if n < 0.35 and t > 1:
            t -= 1
        return G[t]
    return f


def grass_leafy(G):
    # Rounded clumps of leaves, each lit on its upper left and dark at its foot: a lusher, painterly floor.
    def f(x, y):
        cx, cy = x // 5, y // 5
        best, tone = 99, 2
        for oy in (-1, 0, 1):
            for ox in (-1, 0, 1):
                ux, uy = cx + ox, cy + oy
                ccx = ux * 5 + 1 + h(ux, uy, 11) * 3
                ccy = uy * 5 + 1 + h(ux, uy, 12) * 3
                d = math.hypot(x - ccx, (y - ccy) * 1.15)
                if d < 2.6 and d < best:
                    best = d
                    # light on the upper left of each clump
                    lit = (x - ccx) + (y - ccy) < -0.8
                    dark = (y - ccy) > 1.2
                    tone = 4 if lit and d < 2 else 1 if dark else 3
        if best == 99:
            return G[1] if h(x, y, 13) < 0.3 else G[2]
        return G[tone]
    return f


def grass_streaks(G):
    # The owner's tile sheet: long soft streaks across each tile on a slant, and a few specks.
    def f(x, y):
        v = math.sin((x * 0.55 + y * 0.9) + noise(x, y, 9, 5) * 4.0)
        if v > 0.75:
            return G[3]
        if v < -0.8:
            return G[1]
        if h(x, y, 14) < 0.01:
            return G[4]
        return G[2]
    return f


# ---------------------------------------------------------------------------------------------------- scene parts

def paint_ground(img, grass, dirt, edge):
    for y in range(PH):
        for x in range(PW):
            tx, ty = x // TS, y // TS
            k = tile(tx, ty)
            if k == "g":
                img[y, x] = grass(x, y)
            elif k == "d":
                # grass laps over earth by a few toothed pixels
                d = dist_to(x, y, "g", 1)
                reach = edge["reach"] + int(h(x if True else 0, y // 2 if edge.get("vertical") else 0, 33) * edge["tooth"])
                reach = edge["reach"] + int(h(x, y, 33) * edge["tooth"]) if edge.get("ragged") else reach
                if d < reach - 1:
                    img[y, x] = grass(x, y)
                elif d < reach:
                    img[y, x] = edge["rim"]
                elif d < reach + 1 and edge.get("shadow") is not None:
                    img[y, x] = edge["shadow"]
                else:
                    img[y, x] = dirt(x, y)
            else:
                img[y, x] = grass(x, y)


def dirt_plain(D):
    def f(x, y):
        r = h(x, y, 40)
        if r < 0.05:
            return D[0]
        if r > 0.93:
            return D[3]
        return D[1] if noise(x, y, 7, 41) < 0.45 else D[2]
    return f


def paint_pond(img, P, style):
    """Water tiles: the hole, its far bank's face, its sides, its body by depth, its near lip."""
    face = style["face"]
    for y in range(PH):
        for x in range(PW):
            tx, ty = x // TS, y // TS
            if not is_water(tx, ty):
                continue
            lx, ly = x % TS, y % TS
            n, s, w, e = not is_water(tx, ty - 1), not is_water(tx, ty + 1), not is_water(tx - 1, ty), not is_water(tx + 1, ty)
            # depth: distance from the nearest bank, for the water's own darkening
            dbank = dist_to(x, y, "g", 2)
            deep = min(1.0, dbank / style["deep"])
            col = P["shallow"] * (1 - deep) + P["deep"] * deep
            # gentle ripples
            # a few short ripples of light, away from the banks
            if (x % 5 < 3) and h(x // 5, y, 51) < 0.012 and dbank > 5:
                col = P["glint"]
            # the far bank's shade lies on the water below it
            if style.get("bank_shade") and dist_to(x, y, "g", 1) < 16 and not is_water(tx, ty - 1) is False:
                pass
            img[y, x] = col
            if n and ly < face:
                img[y, x] = style["bank"](x, y, lx, ly, tx, ty)
            elif n and ly < face + style["reflect"]:
                img[y, x] = img[y, x] * 0.62
            if w and lx < style["side"] and not (n and ly < face):
                img[y, x] = style["side_col"](x, y, lx, True)
            if e and lx >= TS - style["side"] and not (n and ly < face):
                img[y, x] = style["side_col"](x, y, TS - 1 - lx, False)
            if s and ly >= TS - style["lip"]:
                img[y, x] = style["lip_col"](x, y, TS - 1 - ly)


def stone_bank(S, E, M, grass, cap=6, height=11):
    # The owner's pond: a block a tile wide, a mossy cap of stone over earth, a gap between, a wave at the water.
    def f(x, y, lx, ly, tx, ty):
        if ly == 0 or (ly == 1 and h(x, ty, 1) < 0.4):
            return grass(x, y)
        if lx in (0, TS - 1):
            return S[0]
        if lx in (1, TS - 2) and ly in (1, height - 1):
            return S[0]
        if ly < cap:
            if ly == 1:
                return M[1] if h(x, y, 2) < 0.3 else M[0]
            if ly == 2:
                return M[0] if h(x, y, 3) < 0.5 else S[3]
            if ly == cap - 1:
                return S[1]
            return S[2] if lx > TS - 5 else S[3]
        if ly < height:
            if ly == height - 1 or lx > TS - 4:
                return E[0]
            return E[2] if ly == cap else E[1]
        phase = (x + 1) % 6
        return S[4] if (ly == height and phase < 3) else E[0] * 0.6
    return f


def earth_bank(E, grass, height=9, roots=True):
    # A soft bank of earth under an overhang of grass: no stones, roots hanging, darker towards the water.
    def f(x, y, lx, ly, tx, ty):
        over = 2 + int(h(x, ty, 4) * 3)
        if ly < over:
            return grass(x, y) if ly < over - 1 else grass(x, y) * 0.7
        if roots and h(x, ty, 5) < 0.12 and ly < height - 1:
            return E[0] * 0.9
        t = (ly - over) / max(1, height - over)
        return E[2] * (1 - t) + E[0] * t
    return f


def sides_stone(S):
    def f(x, y, d, west):
        if y % 8 == 7:
            return S[0]
        return S[2] if d == 0 else S[1]
    return f


def sides_grass(grass, dark):
    def f(x, y, d, west):
        return grass(x, y) if d == 0 and h(x, y, 6) < 0.6 else dark
    return f


def lip_grass(grass, dark):
    def f(x, y, d):
        if d == 0 or (d == 1 and h(x, y // 4, 7) < 0.5):
            return grass(x, y)
        return dark
    return f


# ---------------------------------------------------------------------------------------------------- things that grow

def put(img, sprite, x0, y0):
    for (dx, dy), c in sprite.items():
        x, y = x0 + dx, y0 + dy
        if 0 <= x < PW and 0 <= y < PH:
            img[y, x] = c


def tuft(G, tall=11, seed=0):
    # Blades from one foot, lit tips, dark foot: a tuft that stands on its tile.
    s = {}
    for b in range(7):
        bx = -3 + b + (1 if h(b, seed, 8) < 0.3 else 0)
        lean = (b - 3) * 0.45
        top = tall - int(h(b, seed, 9) * 3)
        for k in range(top):
            x = int(round(bx + lean * k / 2))
            c = G[4] if k >= top - 2 else G[3] if k > top // 2 else G[1]
            s[(x, -k)] = c
    return s


def clump(G, size=9, seed=0):
    # A lush clump of broad leaves fanning up from a dark foot: each leaf a long oval, lit along its upper left, its
    # underside in shade, the ones behind darker. More mass than a tuft, for the edge of water.
    s = {}
    n = 5 + int(h(seed, 0, 20) * 3)
    for i in range(n):
        ang = -math.pi / 2 + (i - (n - 1) / 2) * (1.9 / n) + (h(i, seed, 21) - 0.5) * 0.3
        length = size * (0.65 + 0.45 * h(i, seed, 22))
        back = i % 2 == 0
        for t in range(int(length * 3)):
            u = t / 3.0
            cx, cy = math.cos(ang) * u, math.sin(ang) * u * 0.9
            width = 1.6 * math.sin(math.pi * min(1, u / length)) + 0.4
            for wy in range(-2, 3):
                for wx in range(-2, 3):
                    if wx * wx + wy * wy > width * width:
                        continue
                    x, y = int(round(cx + wx)), int(round(cy + wy))
                    side = wx * math.sin(ang) - wy * math.cos(ang)
                    tone = 4 if (side < -0.3 and u > length * 0.4) else 3 if side < 0.4 else 2
                    if back:
                        tone -= 1
                    if u < 2:
                        tone = 1
                    prev = s.get((x, y))
                    if prev is None or not back:
                        s[(x, y)] = G[max(0, tone)]
    for x in range(-3, 4):
        s[(x, 1)] = G[0]
    s[(0, 0)] = G[0]
    return s


def reeds(R, seed=0):
    s = {}
    for b in range(3):
        bx = -2 + b * 2
        top = 9 + int(h(b, seed, 10) * 4)
        for k in range(top):
            s[(bx + (1 if k > top - 3 and b == 2 else 0), -k)] = R[1] if k < top - 3 else R[2]
        s[(bx, -top)] = R[3]
        s[(bx, -top - 1)] = R[3]
    return s


def bush(L, w=9):
    s = {}
    for y in range(-w, 1):
        for x in range(-w, w + 1):
            d = math.hypot(x, (y + w * 0.55) * 1.3)
            if d < w * 0.85:
                lit = x + y < -w * 0.6
                c = L[4] if lit and h(x, y, 12) < 0.6 else L[3] if d < w * 0.5 else L[2]
                if y > -2:
                    c = L[1]
                if h(x * 3, y * 5, 13) < 0.12:
                    c = L[1]
                s[(x, y)] = c
    return s


def pad(P):
    s = {}
    for y in range(-2, 3):
        for x in range(-3, 4):
            if x * x / 9 + y * y / 4 <= 1 and not (x > 0 and y == 0):
                s[(x, y)] = P[1] if y > 0 else P[0]
    return s


def lily(Pk):
    return {(0, -1): Pk[0], (-1, 0): Pk[0], (1, 0): Pk[0], (0, 0): Pk[1], (0, 1): Pk[2]}


def stone(S):
    s = {}
    for y in range(-4, 1):
        for x in range(-4, 5):
            if x * x / 16 + (y + 2) ** 2 / 5 <= 1:
                s[(x, y)] = S[3] if x + y < -2 else S[2] if y < 0 else S[1]
    return s


def flowers(F, G):
    s = {}
    for (fx, fy) in ((-3, -1), (2, -3), (0, 2)):
        for (dx, dy) in ((0, -1), (-1, 0), (1, 0), (0, 1)):
            s[(fx + dx, fy + dy)] = F[0]
        s[(fx, fy)] = F[1]
        s[(fx, fy + 2)] = G[1]
    return s


def edge_foliage(img, make, density, seed=0, north_only=False):
    """Plants along every edge of grass that meets the water, their feet on the grass, overhanging the rim."""
    placed = []
    for ty in range(H):
        for tx in range(W):
            if tile(tx, ty) != "g":
                continue
            for (ox, oy) in ((0, 1), (0, -1), (1, 0), (-1, 0)):
                if not is_water(tx + ox, ty + oy):
                    continue
                if north_only and oy != 1:
                    continue
                for k in range(3):
                    if h(tx * 7 + k, ty * 5 + ox * 3 + oy, 90 + seed) > density:
                        continue
                    a = int(h(tx, ty, 91 + k + seed) * (TS - 4)) + 2
                    if oy == 1:
                        x, y = tx * TS + a, ty * TS + TS + 1
                    elif oy == -1:
                        x, y = tx * TS + a, ty * TS + 4
                    elif ox == 1:
                        x, y = tx * TS + TS - 1, ty * TS + a + 2
                    else:
                        x, y = tx * TS + 1, ty * TS + a + 2
                    placed.append((y, x, k))
    for (y, x, k) in sorted(placed):
        put(img, make(x * 13 + y + k), x, y)


# ---------------------------------------------------------------------------------------------------- light

def light(img, sun, pools=0.0, ao=0.0, vignette=0.0, warm=(1.0, 1.0, 1.0), shade=None):
    out = img.copy()
    for y in range(PH):
        for x in range(PW):
            k = 1.0
            if pools:
                n = noise(x, y, 52, 17)
                k *= 1 - pools + pools * 2 * n
            if ao:
                d = dist_to(x, y, "w", 1)
                if not is_water(x // TS, y // TS) and d < 6:
                    k *= 1 - ao * (1 - d / 6)
            if vignette:
                dx, dy = (x - PW / 2) / (PW / 2), (y - PH / 2) / (PH / 2)
                k *= 1 - vignette * min(1.0, (dx * dx + dy * dy) * 0.7)
            if shade is not None and (x - shade[0]) ** 2 + ((y - shade[1]) * 1.6) ** 2 < shade[2] ** 2:
                k *= 0.72
            out[y, x] = out[y, x] * k * sun * np.array(warm)
    return np.clip(out, 0, 255)


# ---------------------------------------------------------------------------------------------------- the variants

def scene(grass, G, edge, pond_style, things, lit, P, dirt, foliage=None):
    img = np.zeros((PH, PW, 3))
    paint_ground(img, grass, dirt, edge)
    paint_pond(img, P, pond_style)
    if foliage:
        edge_foliage(img, *foliage)
    for th in sorted(things, key=lambda t: t[2]):
        put(img, *th)
    return lit(img)


def variants():
    S = ramp("#3f4442", "#5d605b", "#7b7d76", "#a3a39b", "#7ccbd6")
    E = ramp("#5e4027", "#9a6a39", "#83592f")
    M = ramp("#5c9e3a", "#8cc94a")
    D = ramp("#5d4433", "#7c5e45", "#8a6a4e", "#9f7d5e")
    Pk = ramp("#f2b9cc", "#ffe48a", "#c97a95")
    R = ramp("#3a6a2a", "#4f8a36", "#7fb04a", "#c79a4e")
    PadC = ramp("#4f9a3c", "#3c7a30")
    L = ramp("#2c5a2a", "#3d7530", "#4f8f36", "#68a83f", "#93c95a")
    water_cool = {"shallow": hexc("#3c8c94"), "deep": hexc("#1f5966"), "glint": hexc("#8fd3d6")}
    water_green = {"shallow": hexc("#4a8a70"), "deep": hexc("#24524e"), "glint": hexc("#a6d6b0")}

    out = []

    def common_things(G, extra=()):
        th = [
            (pad(PadC), 9 * TS + 4, 4 * TS + 6), (pad(PadC), 12 * TS + 2, 5 * TS + 3), (lily(Pk), 9 * TS + 4, 4 * TS + 5),
            (reeds(R, 1), 7 * TS + 3, 3 * TS + 2), (reeds(R, 2), 15 * TS + 5, 4 * TS + 9),
            (tuft(G, 7, 1), 5 * TS + 9, 5 * TS + 12), (tuft(G, 6, 2), 12 * TS + 8, 8 * TS + 6),
            (stone(S), 16 * TS + 8, 6 * TS + 12), (bush(L), 3 * TS + 8, 3 * TS + 13), (bush(L, 6), 18 * TS + 6, 9 * TS + 13),
            (flowers(ramp("#f4ecd2", "#f3c94e"), G), 4 * TS + 6, 8 * TS + 6),
        ]
        return th + list(extra)

    # 1 Plain and calm: tiny flowers, the owner's stone blocks, a lush lip of tufts round the pond, soft sun.
    G = ramp("#2f6a2a", "#3e7f2e", "#4d9433", "#62a73a", "#86c450")
    g = grass_plain(G)
    lush = [(tuft(G, 5, i), x * TS + 8, y * TS + 15) for i, (x, y) in enumerate([(8, 2), (14, 2), (6, 3), (16, 4), (5, 4), (6, 6), (15, 5), (8, 7), (13, 7)])]
    out.append(("1-plain-stone-blocks", scene(g, G, {"reach": 3, "tooth": 3, "rim": G[0], "shadow": D[0] * 0.8, "ragged": True},
        {"face": 12, "reflect": 3, "side": 2, "lip": 2, "deep": 22, "bank": stone_bank(S, E, M, g), "side_col": sides_stone(S), "lip_col": lip_grass(g, G[0])},
        common_things(G, lush), lambda i: light(i, 1.0, pools=0.18, ao=0.25, vignette=0.25), water_cool, dirt_plain(D), foliage=(lambda k: clump(G, 8 + int(h(k, 0, 1) * 4), k), 0.6))))

    # 2 Soft dithered patches, an earth bank under a grass overhang, green water, warm afternoon.
    G = ramp("#346628", "#447d2c", "#549232", "#6aa63b", "#92c356")
    g = grass_soft(G)
    out.append(("2-soft-patches-earth-bank", scene(g, G, {"reach": 3, "tooth": 2, "rim": G[0], "shadow": D[0] * 0.8, "ragged": True},
        {"face": 9, "reflect": 4, "side": 2, "lip": 3, "deep": 26, "bank": earth_bank(E, g), "side_col": sides_grass(g, G[0] * 0.7), "lip_col": lip_grass(g, G[0])},
        common_things(G), lambda i: light(i, 1.0, pools=0.22, ao=0.3, vignette=0.3, warm=(1.06, 1.0, 0.9)), water_green, dirt_plain(D), foliage=(lambda k: bush(L, 5) if h(k, 1, 2) < 0.4 else clump(G, 9, k), 0.6))))

    # 3 Woven blades, long grass hanging over the water all round, deep shaded water.
    G = ramp("#29563c", "#36694a", "#437d56", "#539163", "#6aa774")
    g = grass_weave(G)
    hang = [(tuft(G, 6, 10 + i), x * TS + 3 + i * 3 % 10, y * TS + 15) for i, (x, y) in enumerate([(9, 1), (11, 1), (13, 1), (7, 2), (15, 2), (6, 3), (16, 3)])]
    out.append(("3-woven-lush-overhang", scene(g, G, {"reach": 2, "tooth": 4, "rim": G[0], "shadow": D[0] * 0.75, "ragged": True},
        {"face": 6, "reflect": 6, "side": 3, "lip": 3, "deep": 18, "bank": earth_bank(E, g, 6, False), "side_col": sides_grass(g, G[0]), "lip_col": lip_grass(g, G[0])},
        common_things(G, hang), lambda i: light(i, 0.98, pools=0.12, ao=0.4, vignette=0.3), water_cool, dirt_plain(D), foliage=(lambda k: clump(G, 11 + int(h(k, 0, 1) * 4), k) if h(k, 5, 6) < 0.6 else tuft(G, 12, k), 0.95))))

    # 4 Leafy clumps: a painterly floor of rounded clumps, bushes and moss draping the stone blocks.
    G = ramp("#2c5c27", "#3b752c", "#4b8c32", "#62a33b", "#8ec455")
    g = grass_leafy(G)
    out.append(("4-leafy-clumps", scene(g, G, {"reach": 3, "tooth": 3, "rim": G[0], "shadow": D[0] * 0.8, "ragged": True},
        {"face": 12, "reflect": 3, "side": 2, "lip": 2, "deep": 22, "bank": stone_bank(S, E, M, g), "side_col": sides_stone(S), "lip_col": lip_grass(g, G[0])},
        common_things(G, [(bush(L, 5), 10 * TS, 2 * TS + 4), (bush(L, 5), 15 * TS + 2, 3 * TS + 6)]),
        lambda i: light(i, 1.0, pools=0.2, ao=0.3, vignette=0.25), water_cool, dirt_plain(D), foliage=(lambda k: bush(L, 5 + int(h(k, 2, 3) * 2)), 0.5))))

    # 5 The owner's tile sheet: slanted streaks, a rim on every patch, a rounded liquid with a pale rim.
    G = ramp("#3a7330", "#4a8a34", "#5ca13c", "#75b848", "#a3d468")
    g = grass_streaks(G)

    def rim_bank(x, y, lx, ly, tx, ty):
        return hexc("#a3e0e8") if ly == 0 else hexc("#5fb4c6") if ly < 3 else water_cool["shallow"]
    out.append(("5-owner-streaks-rimmed", scene(g, G, {"reach": 2, "tooth": 2, "rim": hexc("#2c5a26"), "shadow": None, "ragged": True},
        {"face": 3, "reflect": 0, "side": 2, "lip": 2, "deep": 30, "bank": rim_bank, "side_col": lambda x, y, d, w: hexc("#a3e0e8") if d == 0 else hexc("#5fb4c6"),
         "lip_col": lambda x, y, d: hexc("#5fb4c6") if d == 0 else water_cool["shallow"]},
        common_things(G), lambda i: light(i, 1.0, pools=0.1, ao=0.1, vignette=0.2), water_cool, dirt_plain(D), foliage=None)))

    # 6 Light does it: the plain floor under strong pools of sun, a tree's shade, deep occlusion round the water.
    G = ramp("#2f6a2a", "#3e7f2e", "#4d9433", "#62a73a", "#86c450")
    g = grass_plain(G)
    out.append(("6-light-and-shade", scene(g, G, {"reach": 3, "tooth": 3, "rim": G[0], "shadow": D[0] * 0.8, "ragged": True},
        {"face": 12, "reflect": 4, "side": 2, "lip": 2, "deep": 16, "bank": stone_bank(S, E, M, g), "side_col": sides_stone(S), "lip_col": lip_grass(g, G[0])},
        common_things(G), lambda i: light(i, 1.08, pools=0.38, ao=0.45, vignette=0.45, warm=(1.08, 1.02, 0.86), shade=(4 * TS, 10 * TS, 60)),
        water_cool, dirt_plain(D), foliage=(lambda k: clump(G, 9, k), 0.55))))

    # 7 Deep pond: a tall earth wall with roots on the far bank, dark deep water, a bright near lip.
    G = ramp("#336a2b", "#43802f", "#539535", "#69a93d", "#8fc756")
    g = grass_soft(G)
    out.append(("7-deep-earth-pond", scene(g, G, {"reach": 3, "tooth": 3, "rim": G[0], "shadow": D[0] * 0.8, "ragged": True},
        {"face": 14, "reflect": 2, "side": 3, "lip": 3, "deep": 12, "bank": earth_bank(E, g, 14, True), "side_col": lambda x, y, d, w: E[1] if d == 0 else E[0],
         "lip_col": lip_grass(g, G[0])},
        common_things(G), lambda i: light(i, 1.0, pools=0.2, ao=0.35, vignette=0.3), {"shallow": hexc("#2f7480"), "deep": hexc("#123a48"), "glint": hexc("#7fc3cc")},
        dirt_plain(D), foliage=(lambda k: reeds(R, k) if h(k, 3, 4) < 0.45 else clump(G, 10, k), 0.7))))

    # 8 Bright storybook: lighter yellow-green, plain floor with flowers, stone blocks, clear turquoise water.
    G = ramp("#4f8a2f", "#62a034", "#76b63b", "#8fca48", "#b8e070")
    g = grass_plain(G)
    out.append(("8-bright-storybook", scene(g, G, {"reach": 3, "tooth": 3, "rim": G[0], "shadow": D[0] * 0.85, "ragged": True},
        {"face": 12, "reflect": 3, "side": 2, "lip": 2, "deep": 26, "bank": stone_bank(S, E, M, g), "side_col": sides_stone(S), "lip_col": lip_grass(g, G[0])},
        common_things(G, lush), lambda i: light(i, 1.04, pools=0.14, ao=0.2, vignette=0.2), {"shallow": hexc("#47b2b8"), "deep": hexc("#25808e"), "glint": hexc("#c4f0ee")},
        dirt_plain(D), foliage=(lambda k: flowers(ramp("#fff4e0", "#f6c64e"), G) if h(k, 4, 5) < 0.25 else clump(G, 9, k), 0.65))))
    return out


def main():
    folder = sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "looks")
    os.makedirs(folder, exist_ok=True)
    pictures = []
    for name, img in variants():
        im = Image.fromarray(img.astype(np.uint8), "RGB").resize((PW * 3, PH * 3), Image.NEAREST)
        im.save(os.path.join(folder, name + ".png"))
        pictures.append(im)
        print("look_variants:", name)
    # A sheet of all eight, two across, at three times.
    cols = 2
    rows = (len(pictures) + cols - 1) // cols
    sheet = Image.new("RGB", (cols * PW * 3 + (cols + 1) * 12, rows * PH * 3 + (rows + 1) * 12), (28, 24, 34))
    for i, im in enumerate(pictures):
        sheet.paste(im, (12 + (i % cols) * (PW * 3 + 12), 12 + (i // cols) * (PH * 3 + 12)))
    sheet.save(os.path.join(folder, "all.png"))


if __name__ == "__main__":
    main()
