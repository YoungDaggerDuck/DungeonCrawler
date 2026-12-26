# Mock-ups of the meadow's grass, round 1 (19 December 2026, 18:59, the owner, with a screenshot of another game's grass:
# "one more iteration on the games grass! I feel like it is too flat! Give me 5-10 versions to review ... With a few
# pebbles maybe (very rare, maybe 1/20 tiles), some darker patches here and there etc."). The screenshot is studied for
# what makes grass feel alive, never copied or traced: the ground is covered all over with tiny blades, each lit at its
# tip and dark at its root, so it is never one flat colour; it is bright; darker, longer grass lies in patches whose
# edges are made of whole blades; and a pebble lies in it now and then. Everything here is painted by these rules.
#
# Laid by place over the whole meadow here: a tile's shared margin (decision 0088) repeats every sixteen pixels, and with
# blades this fine the eye finds it as a grid. Built into the game, the tiles' edges must vary (more than one margin, met
# edge to edge), or the grass be painted by place as grass once was (decision 0079). Eight versions, each a stretch of meadow with the
# owner's broadleaf and birch and a figure for scale.
#
#   python3 -I tools/mockups/look_grass.py [out folder]     writes grass-01-....png to grass-08-....png and grass-all.png

import importlib.util
import math
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


f = load_module("look_foliage")
lic = f.lic
TILE = 16
TW, TH = 24, 14
W, H = TW * TILE, TH * TILE
SCALE = 4


def hexc(s):
    s = s.lstrip("#")
    return np.array([int(s[i:i + 2], 16) for i in (0, 2, 4)], dtype=float)


def h(*k):
    """A hash of whole numbers to [0, 1)."""
    x = 0x9E3779B9
    for v in k:
        x = (x ^ (int(v) & 0xFFFFFFFF)) * 0x85EBCA6B & 0xFFFFFFFF
        x ^= x >> 13
        x = x * 0xC2B2AE35 & 0xFFFFFFFF
        x ^= x >> 16
    return x / 2 ** 32


def field(x, y, scale, seed):
    """Smooth value noise."""
    gx, gy = x / scale, y / scale
    x0, y0 = math.floor(gx), math.floor(gy)
    fx, fy = gx - x0, gy - y0
    sx, sy = fx * fx * (3 - 2 * fx), fy * fy * (3 - 2 * fy)
    a, b = h(x0, y0, seed), h(x0 + 1, y0, seed)
    c, d = h(x0, y0 + 1, seed), h(x0 + 1, y0 + 1, seed)
    return (a + (b - a) * sx) * (1 - sy) + (c + (d - c) * sx) * sy


# ---------------------------------------------------------------------------------------------------- the versions

BRIGHT = ["#2f6d22", "#4a8d22", "#73b226", "#98cd2c", "#bfe23e", "#e0f070"]  # root to tip, a bright yellow green
MEADOW = ["#2a6426", "#3b7c2b", "#549a32", "#6cb23a", "#8cca4a", "#b2de6a"]  # ours, a little richer
SPRING = ["#326e1e", "#4f9020", "#7ab424", "#a0cc2a", "#c4df3a", "#e6ef78"]  # yellower still, as in early summer
DEEP = ["#24582a", "#33702e", "#4a8c32", "#63a53a", "#80bd46", "#a4d462"]   # cooler and deeper

# Each version: its ramp; how far apart its blades stand (pixels); how long they are; how they lean (0 any way, 1 all to
# the right); how many have a dark root; whether blades grow in tufts of three; how much of the ground lies in darker
# patches and how big they are; and a faint broad lightening (sun-dried ground) if any.
VERSIONS = [
    dict(name="woven", ramp=BRIGHT, gap=2.6, length=(2, 3), lean=0.0, roots=0.8, tufts=False, patches=0.16, patch=44),
    dict(name="woven-meadow", ramp=MEADOW, gap=2.6, length=(2, 3), lean=0.0, roots=0.8, tufts=False, patches=0.16, patch=44),
    dict(name="combed", ramp=BRIGHT, gap=3.0, length=(3, 4), lean=1.0, roots=0.9, tufts=False, patches=0.16, patch=44),
    dict(name="fine", ramp=SPRING, gap=2.1, length=(1, 2), lean=0.0, roots=0.6, tufts=False, patches=0.14, patch=40),
    dict(name="bold", ramp=BRIGHT, gap=3.2, length=(2, 4), lean=0.0, roots=1.0, tufts=False, patches=0.18, patch=48, bold=True),
    dict(name="tufts", ramp=MEADOW, gap=4.2, length=(2, 3), lean=0.0, roots=0.9, tufts=True, patches=0.16, patch=44),
    dict(name="sunlit", ramp=SPRING, gap=2.6, length=(2, 3), lean=0.0, roots=0.8, tufts=False, patches=0.14, patch=44, sun=True),
    dict(name="deep-patches", ramp=DEEP, gap=2.6, length=(2, 3), lean=0.0, roots=0.85, tufts=False, patches=0.26, patch=56),
]
DESIGNS = 8


# --------------------------------------------------------------------------------------------------------- the tiles

def blades_in(v, seed, region):
    """Blade roots on a jittered lattice over the tile, from `seed`: those whose root lies in `region` ('margin' or
    'inner'). Each is (x, y, length, lean, root?, tuft member)."""
    out = []
    g = v["gap"]
    n = int(TILE / g) + 1
    for j in range(n):
        for i in range(n):
            x = int((i + 0.15 + 0.7 * h(i, j, seed, 1)) * g) % TILE
            y = int((j + 0.15 + 0.7 * h(i, j, seed, 2)) * g) % TILE
            inner = 3 <= x <= 12 and 4 <= y <= 13
            if (region == "inner") != inner:
                continue
            lo, hi = v["length"]
            L = lo + int(h(i, j, seed, 3) * (hi - lo + 1))
            lean = 1 if v["lean"] >= 1 else (1 if h(i, j, seed, 4) < 0.5 else -1)
            out.append((x, y, L, lean, h(i, j, seed, 5) < v["roots"]))
            if v["tufts"]:  # two more blades fanned out from the same root
                out.append((x, y, L - 1, -1, False))
                out.append((x, y, L - 1, 1, False))
    return out


def draw_blade(tones, roots, x, y, L, lean, root, wrap, top, bold=False):
    """A blade: from its root up, a step aside every other pixel, its tip a tone lighter; a dark root under it. `top` is
    the lightest tone it may reach. `roots` marks every pixel with the root it belongs to (for the patches)."""
    put = (lambda px, py: (px % TILE, py % TILE)) if wrap else (lambda px, py: (px, py))
    pts = []
    if root:
        pts.append((x, y, 0 if bold else 1))
        if bold:
            pts.append((x + 1, y, 1))
    for k in range(1, L + 1):
        px = x + (lean * ((k + 1) // 2) if L >= 3 else (lean if k == L else 0))
        tone = top if k == L else top - 1
        pts.append((px, y - k, tone))
    for px, py, t in pts:
        px, py = put(px, py)
        if 0 <= px < TILE and 0 <= py < TILE:
            tones[py, px] = t
            roots[py, px] = (x, y)


def designs(v, n=DESIGNS):
    """`n` designs of a tile: their margin from one seed for all, their inside each from its own."""
    out = []
    top = 4
    for d in range(n):
        tones = np.full((TILE, TILE), 2, dtype=int)
        roots = np.empty((TILE, TILE), dtype=object)
        for y in range(TILE):
            for x in range(TILE):
                roots[y, x] = (x, y)
        # a sprinkle of the tone below and above the body, so between blades it is not flat either
        for y in range(TILE):
            for x in range(TILE):
                margin = x < 2 or x > 13 or y < 2 or y > 13
                s = h(x, y, 7) if margin else h(x, y, 100 + d)
                if s < 0.10:
                    tones[y, x] = 1
                elif s > 0.93:
                    tones[y, x] = 3
        for x, y, L, lean, root in blades_in(v, 11, "margin"):
            draw_blade(tones, roots, x, y, L, lean, root, True, top, v.get("bold"))
        for x, y, L, lean, root in blades_in(v, 200 + d * 7, "inner"):
            draw_blade(tones, roots, x, y, L, lean, root, False, top, v.get("bold"))
        # the margin again, from its own seed alone, so it is the same in every design
        ref = np.full((TILE, TILE), 2, dtype=int)
        refr = np.empty((TILE, TILE), dtype=object)
        for y in range(TILE):
            for x in range(TILE):
                s = h(x, y, 7)
                ref[y, x] = 1 if s < 0.10 else (3 if s > 0.93 else 2)
                refr[y, x] = (x, y)
        for x, y, L, lean, root in blades_in(v, 11, "margin"):
            draw_blade(ref, refr, x, y, L, lean, root, True, top, v.get("bold"))
        for y in range(TILE):
            for x in range(TILE):
                if x < 2 or x > 13 or y < 2 or y > 13:
                    tones[y, x], roots[y, x] = ref[y, x], refr[y, x]
        out.append((tones, roots))
    return out


# ---------------------------------------------------------------------------------------------------- the ground

PEBBLES = [
    [".lm.", "lmmd", ".dd."],
    ["lm", "md"],
    [".lm", "lmd", "mdd"],
    ["lmm.", "mmdd"],
]
STONE = {"l": hexc("#d6d0bc"), "m": hexc("#a9a38f"), "d": hexc("#7d7867")}


def ground(v, seed=3):
    """The grass laid by place over the whole meadow (no tile's margin repeating, which with blades this fine shows as a
    grid): a sprinkle of the tones above and below, then blades on a jittered lattice, then the darker patches judged
    at each blade's root, then the pebbles."""
    ramp = [hexc(c) for c in v["ramp"]]
    dark = [c * np.array([0.80, 0.86, 0.90]) for c in ramp]  # a patch: the same ramp in the shade, a little cooler
    tones = np.full((H, W), 2, dtype=int)
    rx = np.tile(np.arange(W), (H, 1))
    ry = np.tile(np.arange(H)[:, None], (1, W))
    for y in range(H):
        for x in range(W):
            s_ = h(x, y, seed, 7)
            tones[y, x] = 1 if s_ < 0.10 else (3 if s_ > 0.93 else 2)
    g = v["gap"]
    top = 4
    for j in range(int(H / g) + 3):
        for i in range(int(W / g) + 2):
            x = int((i + 0.15 + 0.7 * h(i, j, seed, 1)) * g)
            y = int((j + 0.15 + 0.7 * h(i, j, seed, 2)) * g)
            lo, hi = v["length"]
            L = lo + int(h(i, j, seed, 3) * (hi - lo + 1))
            lean = 1 if v["lean"] >= 1 else (1 if h(i, j, seed, 4) < 0.5 else -1)
            root = h(i, j, seed, 5) < v["roots"]
            group = [(L, lean, root)]
            if v["tufts"]:
                group += [(L - 1, -1, False), (L - 1, 1, False)]
            for L_, lean_, root_ in group:
                pts = []
                if root_:
                    pts.append((x, y, 0 if v.get("bold") else 1))
                    if v.get("bold"):
                        pts.append((x + 1, y, 1))
                for k in range(1, L_ + 1):
                    px = x + (lean_ * ((k + 1) // 2) if L_ >= 3 else (lean_ if k == L_ else 0))
                    pts.append((px, y - k, top if k == L_ else top - 1))
                for px, py, t in pts:
                    if 0 <= px < W and 0 <= py < H:
                        tones[py, px], rx[py, px], ry[py, px] = t, x, y
    img = np.zeros((H, W, 3))
    for y in range(H):
        for x in range(W):
            bx, by = rx[y, x], ry[y, x]
            # a patch, judged at the blade's root, so its edge is whole blades
            p = field(bx, by, v["patch"], seed + 50) + 0.45 * field(bx, by, v["patch"] / 3, seed + 51)
            inside = p > 1.45 - v["patches"] * 2.2
            t = tones[y, x]
            c = dark[max(0, t - 1)] if inside else ramp[t]
            if v.get("sun") and not inside and field(x, y, 70, seed + 60) > 0.62:
                c = c * 0.75 + ramp[min(5, t + 1)] * 0.25
            img[y, x] = c
    # pebbles: one tile in twenty, a small stone set into the grass, a blade over its foot
    for ty in range(TH):
        for tx in range(TW):
            if h(tx, ty, seed, 90) < 0.05:
                pb = PEBBLES[int(h(tx, ty, seed, 91) * len(PEBBLES))]
                ox = tx * TILE + 3 + int(h(tx, ty, seed, 92) * 8)
                oy = ty * TILE + 4 + int(h(tx, ty, seed, 93) * 8)
                for y, row in enumerate(pb):
                    for x, ch in enumerate(row):
                        if ch != ".":
                            img[oy + y, ox + x] = STONE[ch]
                for x in range(-1, len(pb[0]) + 1):
                    Y, X = oy + len(pb), ox + x
                    if 0 <= X < W and Y < H:
                        img[Y, X] = img[Y, X] * 0.72
                bx = ox + int(h(tx, ty, seed, 94) * len(pb[0]))
                img[oy + len(pb) - 1, bx] = ramp[3]
    return img


# ------------------------------------------------------------------------------------------------------------ scene

def scene(v):
    img = ground(v)
    pics = lic.load()
    for kind, x, foot in (("broadleaf", 36, 120), ("birch", 250, 150)):
        rgb, on = pics[kind]
        hh, ww = on.shape
        for yy in range(-4, 5):  # its shade on the grass
            for xx in range(-int(ww * 0.42), int(ww * 0.42)):
                if (xx / (ww * 0.42)) ** 2 + (yy / 4.5) ** 2 <= 1:
                    Y, X = foot + yy, x + ww // 2 + 4 + xx
                    if 0 <= Y < H and 0 <= X < W:
                        img[Y, X] = img[Y, X] * 0.70
        for yy in range(hh):
            for xx in range(ww):
                if on[yy, xx] and 0 <= foot - hh + 1 + yy < H and 0 <= x + xx < W:
                    img[foot - hh + 1 + yy, x + xx] = rgb[yy, xx]
    bb = load_module("look_birds_behaviour")
    prgb, pon, ax, ay = bb.player_sprite(bb.PLAYER_ROWS)
    px, py = 180, 150
    for yy in range(-2, 3):
        for xx in range(-5, 6):
            if (xx / 5) ** 2 + (yy / 2) ** 2 <= 1:
                img[py + yy, px + xx] *= 0.7
    for yy in range(pon.shape[0]):
        for xx in range(pon.shape[1]):
            if pon[yy, xx]:
                img[py - ay + yy, px - ax + xx] = prgb[yy, xx]
    return img


def main(folder):
    os.makedirs(folder, exist_ok=True)
    try:
        font = ImageFont.load_default(size=26)
    except TypeError:
        font = ImageFont.load_default()
    crops = []
    for i, v in enumerate(VERSIONS):
        img = np.clip(scene(v), 0, 255).astype(np.uint8)
        big = Image.fromarray(img).resize((W * SCALE, H * SCALE), Image.NEAREST)
        draw = ImageDraw.Draw(big)
        draw.rectangle((0, 0, 330, 44), fill=(24, 36, 30))
        draw.text((12, 8), f"{i + 1}  {v['name']}", fill=(240, 244, 232), font=font)
        big.save(os.path.join(folder, f"grass-{i + 1:02d}-{v['name']}.png"))
        crops.append(big.crop((0, 0, W * SCALE // 2, H * SCALE // 2)))
    sheet = Image.new("RGB", (crops[0].width * 2, crops[0].height * 4))
    for i, c in enumerate(crops):
        sheet.paste(c, ((i % 2) * c.width, (i // 2) * c.height))
    sheet.save(os.path.join(folder, "grass-all.png"))
    print(f"look_grass: {len(VERSIONS)} versions")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "grass"))
