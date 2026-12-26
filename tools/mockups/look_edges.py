# Mock-ups of two meetings of the new grass (19 December 2026, 20:41, the owner: "1. Grade around edges of pond - can be
# more lush and natural 2. Base where logs and rocks meet grass - since grass was updated, we have to refine this - a
# lot! More lush, pushing grass to the sides a little etc. like nice!! Show me suggestions for these two!").
#
# The pond: the game's own picture of a pond (build/shots/worlds/seed-06-pond.png, made by TenWorldsTests), taken back to
# one pixel a pixel, its shore painted over three ways: A, a lush rim (the corners of the water rounded, the grass by the
# water a shade darker and damp, its blades hanging out over the water and the bank); B, A with clumps of sedge-like grass
# and stones along the shore; C, light and soft (rounder, the blades over the water, no damp band).
#
# The bases: rocks, a stump and a log from look_foliage.py, as the game has them now (their grass in the old, darker green)
# and three ways in the new grass's own tones: A, tufts fanning out at their ends and blades over the foot; B, A with the
# grass pressed down round the foot (a ring of the darker grass); C, B with taller clumps, lush.
#
#   python3 -I tools/mockups/look_edges.py [out folder]      writes edges-pond.png, edges-bases.png
# (run TenWorldsTests first: tools/check.sh TenWorlds)

import importlib.util
import math
import os
import sys
from collections import deque

import numpy as np
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


lf = load_module("look_foliage")
g4 = load_module("look_grass4")
hexc = g4.g1.hexc


def h(*a):
    """A hash of whole numbers to [0, 1)."""
    v = 2166136261
    for x in a:
        v = ((v ^ (int(x) & 0xFFFFFFFF)) * 16777619) & 0xFFFFFFFF
    v ^= v >> 13
    v = (v * 0x5BD1E995) & 0xFFFFFFFF
    v ^= v >> 15
    return v / 2 ** 32


LIGHT = [hexc(c) for c in g4.LIGHT_TONES]
DARK = [hexc(c) for c in g4.DARK_TONES]
try:
    FONT = ImageFont.load_default(size=22)
except TypeError:
    FONT = ImageFont.load_default()


def label(img, text, x, y):
    ImageDraw.Draw(img).text((x, y), text, fill=(240, 244, 232), font=FONT, stroke_width=3, stroke_fill=(24, 36, 30))


# ------------------------------------------------------------------------------------------------------------ the pond

def is_grass(c):
    r, g, b = c
    return g >= r and g > b + 10 and g > 70


def lum(c):
    return 0.299 * c[0] + 0.587 * c[1] + 0.114 * c[2]


def pond_mask(img):
    H, W, _ = img.shape
    # the pond: what is not grass, joined to the water's middle (the darkest blue near the middle)
    blue = [(y, x) for y in range(H // 3, 2 * H // 3) for x in range(W // 3, 2 * W // 3) if img[y, x, 2] > img[y, x, 1] + 20]
    sy, sx = blue[len(blue) // 2]
    mask = np.zeros((H, W), bool)
    q = deque([(sy, sx)])
    mask[sy, sx] = True
    while q:
        y, x = q.popleft()
        for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            ny, nx = y + dy, x + dx
            if 0 <= ny < H and 0 <= nx < W and not mask[ny, nx] and not is_grass(img[ny, nx]):
                mask[ny, nx] = True
                q.append((ny, nx))
    # holes in it (pads, lilies) are the pond's
    outside = np.zeros((H, W), bool)
    q = deque([(0, 0)])
    outside[0, 0] = True
    while q:
        y, x = q.popleft()
        for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            ny, nx = y + dy, x + dx
            if 0 <= ny < H and 0 <= nx < W and not outside[ny, nx] and not mask[ny, nx]:
                outside[ny, nx] = True
                q.append((ny, nx))
    return ~outside


def distance(mask, most=8):
    """Steps (a chamfer, 3 across, 4 corner to corner, in thirds) from each pixel to the nearest pixel of mask."""
    H, W = mask.shape
    d = np.where(mask, 0, 10 ** 6).astype(np.int64)
    for _ in range(2):
        for y in range(H):
            for x in range(W):
                if y > 0:
                    d[y, x] = min(d[y, x], d[y - 1, x] + 3, d[y - 1, max(0, x - 1)] + 4, d[y - 1, min(W - 1, x + 1)] + 4)
                if x > 0:
                    d[y, x] = min(d[y, x], d[y, x - 1] + 3)
        for y in range(H - 1, -1, -1):
            for x in range(W - 1, -1, -1):
                if y < H - 1:
                    d[y, x] = min(d[y, x], d[y + 1, x] + 3, d[y + 1, max(0, x - 1)] + 4, d[y + 1, min(W - 1, x + 1)] + 4)
                if x < W - 1:
                    d[y, x] = min(d[y, x], d[y, x + 1] + 3)
    return d / 3.0


def grass_like(img, keep, y, x):
    """A grass pixel of the same place in the tile (16 pixels off), from the picture itself, so it is lit as it."""
    for dy, dx in ((0, 16), (0, -16), (16, 0), (-16, 0), (16, 16), (-16, -16), (16, -16), (-16, 16), (0, 32), (0, -32), (32, 0), (-32, 0)):
        ny, nx = y + dy, x + dx
        if 0 <= ny < img.shape[0] and 0 <= nx < img.shape[1] and keep[ny, nx]:
            return img[ny, nx].copy()
    return img[y, x].copy()


def pond_version(base, mask, which):
    img = base.copy()
    H, W, _ = img.shape
    dout = distance(mask)   # how far outside the pond
    din = distance(~mask)   # how far inside it
    rr = {"A": 3.0, "B": 3.0, "C": 4.2}[which]
    # rounded: the pond's outer corners give way to grass, the grass's corners into it to water
    shrunk = din > rr
    opened = distance(shrunk) <= rr  # the pond opened: its corners round
    grown = dout <= rr
    closed = ~(distance(~grown) <= rr)  # the pond closed: the grass's corners round
    pond = (opened | (mask & ~shrunk & opened)) & mask | (closed & ~mask)
    # the clean grass: grass not within three of the old pond (its old dark rim) nor of the new
    clean = ~mask & (dout > 3) & np.array([[is_grass(img[y, x]) and lum(img[y, x]) > 110 for x in range(W)] for y in range(H)])
    # the old dark rim of blades and what the rounding gave to grass: grass again
    for y in range(H):
        for x in range(W):
            if not pond[y, x] and (mask[y, x] or (dout[y, x] <= 3 and lum(img[y, x]) < 125 and is_grass(img[y, x]))):
                img[y, x] = grass_like(img, clean, y, x)
    # what the rounding gave to the pond: the pond's own colour spread in
    todo = [(y, x) for y in range(H) for x in range(W) if pond[y, x] and not mask[y, x]]
    filled = mask.copy()
    for _ in range(8):
        left = []
        for y, x in todo:
            near = [img[y + dy, x + dx] for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)) if 0 <= y + dy < H and 0 <= x + dx < W and filled[y + dy, x + dx]]
            if near:
                img[y, x] = np.mean(near, axis=0)
                filled[y, x] = True
            else:
                left.append((y, x))
        todo = left
    d = distance(pond)
    # the damp band: the grass a shade darker by the water, softly
    if which in ("A", "B"):
        band = 3.5 if which == "A" else 4.5
        for y in range(H):
            for x in range(W):
                if pond[y, x] or d[y, x] > band:
                    continue
                k = 1 - (d[y, x] - 1) / band
                if h(x, y, 7) < k * 1.15:
                    img[y, x] = img[y, x] * np.array([0.74, 0.82, 0.70])
    # blades over the water and the bank, from the grass along the shore
    shore = [(y, x) for y in range(H) for x in range(W) if not pond[y, x] and d[y, x] <= 1.0]
    for y, x in shore:
        if h(x, y, 11) > (0.55 if which != "C" else 0.45):
            continue
        ny = sum(dy for dy in range(-2, 3) for dx in range(-2, 3) if 0 <= y + dy < H and 0 <= x + dx < W and pond[y + dy, x + dx])
        nx = sum(dx for dy in range(-2, 3) for dx in range(-2, 3) if 0 <= y + dy < H and 0 <= x + dx < W and pond[y + dy, x + dx])
        n = math.hypot(nx, ny)
        if n == 0:
            continue
        ux, uy = nx / n, ny / n
        # top-down: a blade over the near bank leans up the screen, over the far bank it hangs down its face
        length = 2 + int(h(x, y, 12) * (3 if which != "C" else 2))
        bend = (h(x, y, 13) - 0.5) * 1.2
        base_c = img[y, x]
        for k in range(1, length + 1):
            px = int(round(x + ux * k + (-uy) * bend * k / length))
            py = int(round(y + uy * k + ux * bend * k / length))
            if not (0 <= px < W and 0 <= py < H) or not pond[py, px]:
                continue
            tip = k == length
            c = base_c * (np.array([1.18, 1.14, 1.12]) if tip else np.array([0.86, 0.92, 0.84]) if k == 1 else np.array([1.0, 1.02, 0.96]))
            img[py, px] = np.clip(c, 0, 255)
    if which == "B":
        # clumps of sedge-like grass and a stone or two along the shore, here and there
        spots = [s for s in shore if h(s[1] // 9, s[0] // 9, 21) < 0.16 and h(s[1], s[0], 22) < 0.05]
        for y, x in spots[:14]:
            for b in range(5):
                lean = (b - 2) * 0.6
                tall = 5 + int(h(x, y, b, 23) * 4)
                for k in range(tall):
                    px, py = int(round(x + lean * k / tall)), y - k
                    if 0 <= px < W and 0 <= py < H:
                        img[py, px] = DARK[1] if k == 0 else DARK[3] if k < tall - 1 else LIGHT[3]
        for y, x in shore[::37][:8]:
            if 0 < x < W - 2 and 0 < y < H - 1:
                img[y, x], img[y, x + 1], img[y + 1, x + 1] = hexc("#c9c3b1"), hexc("#9a9484"), hexc("#6f6a5d")
    return img


def ponds(folder):
    path = os.path.join(REPO, "build", "shots", "worlds", "seed-06-pond.png")
    big = np.asarray(Image.open(path).convert("RGB")).astype(float)
    base = big[1::3, 1::3]
    # the pond with a little grass round it
    mask = pond_mask(base)
    ys, xs = np.nonzero(mask)
    y0, y1, x0, x1 = max(0, ys.min() - 18), min(base.shape[0], ys.max() + 18), max(0, xs.min() - 22), min(base.shape[1], xs.max() + 22)
    base, mask = base[y0:y1, x0:x1], mask[y0:y1, x0:x1]
    panels = [("now (the game)", base)] + [(name, pond_version(base, mask, w)) for w, name in
                                           (("A", "A: lush rim"), ("B", "B: lush, sedge and stones"), ("C", "C: soft and round"))]
    S = 4
    ph, pw = base.shape[0] * S, base.shape[1] * S
    sheet = Image.new("RGB", (pw * 2 + 8, ph * 2 + 8), (24, 28, 26))
    for i, (name, img) in enumerate(panels):
        im = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((pw, ph), Image.NEAREST)
        label(im, name, 10, 8)
        sheet.paste(im, ((i % 2) * (pw + 8), (i // 2) * (ph + 8)))
    sheet.save(os.path.join(folder, "edges-pond.png"))


# ------------------------------------------------------------------------------------------------------------ the bases

def objects():
    c = lf.TILE_X + 8
    out = []

    def rocky(name, seed, parts):
        t = lf.Thing(name)
        for cx, rx, ry, stone, kw in parts:
            lf.rock(t.obj, cx, lf.FOOT - 0.9 * ry, rx, ry, stone, seed, **kw)
            seed += 1
        out.append((t, seed, "rock"))

    rocky("boulder", 113, [(c, 5.6, 4.6, lf.STONE_WARM, dict(facets=4, cracks=1))])
    rocky("stones", 117, [(c - 4, 3, 2.4, lf.STONE_WARM, dict(facets=2, cracks=0)), (c + 1, 4.2, 3.6, lf.STONE, dict(facets=3, cracks=1)),
                          (c + 6, 2.2, 1.8, lf.STONE, dict(facets=2, cracks=0))])
    t = lf.Thing("stump")
    lf.stump(t.obj, c, lf.FOOT, 5, 8, 301)
    out.append((t, 351, "stump"))
    t = lf.Thing("log", tiles=2)
    lf.log(t.obj, lf.TILE_X - 15, lf.FOOT - 5, 27, 4, 308, stubs=2)
    out.append((t, 358, "log"))
    return out


def copy_thing(t):
    n = lf.Thing(t.name, t.tiles)
    n.obj.rgb, n.obj.on = t.obj.rgb.copy(), t.obj.on.copy()
    return n


def now(t, seed, kind):
    t = copy_thing(t)
    if kind == "rock":
        return lf.settle(t, seed, dirt=0.6, pebbles=2)
    if kind == "stump":
        return lf.settle(t, seed, dirt=0.75, pebbles=0, chips=2, sides=2, front=0.6)
    return lf.settle(t, seed, dirt=0.7, pebbles=1, sides=2, front=0.55, behind_top=4)


def blade_up(cv, x, y, tall, lean, ramp, over=True, shaded=False, clump=False):
    """A blade from its root (x, y) up the screen, leaning by `lean` pixels at its tip. In the grass's own tones, its root
    the ground's body and its tip lit; a clump's blade is darker in its body (a tuft standing out of the turf), lit at
    its tip; one in the thing's shade is a step darker all along."""
    for k in range(tall):
        px = int(round(x + lean * (k / max(1, tall - 1)) ** 1.6))
        py = y - k
        top = k == tall - 1
        if clump:
            col = (DARK[1] if k == 0 else DARK[3]) if not top else (DARK[4] if shaded else LIGHT[3])
        elif shaded:
            col = DARK[3] if not top else DARK[4]
        else:
            col = ramp[1] if k == 0 else ramp[3] if top else ramp[2]
        if over or not cv.get(px, py):
            cv.put(px, py, col)


def tuft_v(cv, x, y, tall, ramp, shaded, seed):
    """A little tuft of two or three blades from one root, fanning apart: the grass grown up in front of a thing."""
    blade_up(cv, x, y, tall, -1.2 - h(seed, 1) * 0.6, ramp, shaded=shaded)
    blade_up(cv, x + 1, y, tall, 1.2 + h(seed, 2) * 0.6, ramp, shaded=shaded)
    if h(seed, 3) < 0.5:
        blade_up(cv, x, y, tall + 1, 0.2, ramp, shaded=shaded)


def lush(t, seed, kind, which):
    """The thing set into the new grass: A, tufts fanning out at its ends and blades over its foot; B, with the grass
    pressed down round its foot; C, with taller clumps besides."""
    t = copy_thing(t)
    body = t.obj.on.copy()
    feet = lf.feet_of(body)
    xs = sorted(feet)
    x0, x1 = xs[0], xs[-1]
    mid, half = (x0 + x1) / 2, max(1, (x1 - x0) / 2)
    rows = np.nonzero(body.any(axis=1))[0]
    height = rows.max() - rows.min()
    gr = t.ground
    if which in ("B", "C"):
        # the grass pressed down round the foot: a ring of the darker grass, widest at the ends, dithered out
        for y in range(lf.CH):
            for x in range(lf.CW):
                if body[y, x]:
                    continue
                fx = min(max(x, x0), x1)
                f = feet[min(feet, key=lambda q: abs(q - fx))]
                dx = max(0, x0 - x, x - x1)
                dy = y - f
                if dy < -2 - (2 if dx > 0 else 0) or dy > 3:
                    continue
                r = math.hypot(dx / 1.3, max(0, dy) / 0.9)
                if r <= 1.2:
                    gr.put(x, y, DARK[1] if h(x, y, seed, 1) < 0.5 else DARK[2])
                elif r <= 2.4 and h(x, y, seed, 2) < 0.75:
                    gr.put(x, y, DARK[2] if h(x, y, seed, 3) < 0.5 else DARK[3])
                elif r <= 3.4 and h(x, y, seed, 4) < 0.35:
                    gr.put(x, y, DARK[3])
    # tufts fanning out at its ends: blades leaning away from it, the outer ones further, pushed aside
    for side in (-1, 1):
        end = x0 if side < 0 else x1
        f = feet[end]
        n = 3 + int(h(seed, side, 5) * 2) + (2 if which == "C" else 0)
        for b in range(n):
            x = end + side * b
            tall = 4 + int(h(seed, side, b, 6) * (3 if which != "C" else 5)) - b // 3
            lean = side * (0.6 + b * 0.55)
            blade_up(t.obj, x, f + 1 - (b % 2), max(2, tall), lean, LIGHT, over=b < 2, shaded=side > 0 and b < 2, clump=True)
    # the turf over its foot: its lowest row (two for a tall thing) is the grass itself, the same texture as the ground
    # round it, carried up in front (t.turf, filled from the ground when laid), a step darker in the thing's shade; its
    # top pointed with blade tips here and there, so it is sunk in and nothing of its underside shows
    sink = 1 if height < 9 else 2
    t.turf = np.zeros((lf.CH, lf.CW), dtype=np.int8)
    run = 0
    for n, x in enumerate(xs):
        f = feet[x]
        shaded = (x - mid) / half > 0.35
        # the edge waves in runs of three: one run a pixel higher than the next, a lit tip at a higher run's middle
        cell = (x + int(h(seed, 42) * 3)) // 3
        higher = h(cell, seed, 41) < 0.45
        up = sink + (1 if higher else 0)
        for i in range(up):
            t.turf[f - i, x] = 2 if shaded else 1
            t.obj.put(x, f - i, (0, 0, 0))
        if higher and (x + int(h(seed, 42) * 3)) % 3 == 1:
            t.obj.put(x, f - up, DARK[4] if shaded else LIGHT[4])
    # a tuft or two in front, never a row of them (a row stripes it like a comb): near its ends, and one in the middle
    # of a long thing
    spots = [x0 + 1 + int(h(seed, 30) * 2), x1 - 2 - int(h(seed, 31) * 2)]
    if x1 - x0 > 14:
        spots.append(int(mid + (h(seed, 32) - 0.5) * 6))
    count = {"A": 1, "B": 2, "C": 3}[which]
    for k, xi in enumerate(spots[:count]):
        f = feet[min(feet, key=lambda q: abs(q - xi))]
        tuft_v(t.obj, xi, f, sink + 2 + int(h(seed, k, 7) * 2), LIGHT, (xi - mid) / half > 0.35, seed * 31 + k)
    if kind == "log":
        # a few blades behind, over its far edge
        for b in range(5):
            x = x0 + 3 + int(h(seed, b, 10) * (x1 - x0 - 6))
            col = np.nonzero(body[:, x])[0]
            top = int(col.min())
            tall = 2 + int(h(seed, b, 11) * 2)
            for i in range(tall):
                if not t.obj.get(x, top - 1 - i):
                    t.obj.put(x, top - 1 - i, LIGHT[4] if i == tall - 1 else LIGHT[3])
    if which == "C":
        # a taller clump at one end, behind, and a little daisy in the grass by it
        side = -1 if h(seed, 12) < 0.5 else 1
        end = x0 if side < 0 else x1
        f = feet[end]
        for b in range(6):
            blade_up(t.obj, end + side * (1 + b // 2), f - 1, 6 + int(h(seed, b, 13) * 3), side * (b - 1) * 0.5, LIGHT, over=False, clump=True)
        dx = int(mid - side * (half + 4))
        dy = f + 2
        for (ox, oy), col in (((0, -1), "#f6f3e4"), ((-1, 0), "#f6f3e4"), ((1, 0), "#f6f3e4"), ((0, 1), "#dcd8c6"), ((0, 0), "#c9d860")):
            gr.put(dx + ox, dy + oy, hexc(col))
    return t


def bases(folder):
    things = objects()
    versions = [("now (the game)", None), ("A: tufts", "A"), ("B: pressed ring", "B"), ("C: lush clumps", "C")]
    TOP, SHOWN = 16, 44
    S = 6
    cw = lf.CW
    # the new grass under every cell
    g4.TW, g4.TH, g4.W, g4.H = 3 * len(versions), 3, cw * len(versions), 48
    g4.g1.TW, g4.g1.TH, g4.g1.W, g4.g1.H = g4.TW, g4.TH, g4.W, g4.H
    v = dict(name="standard", light=g4.LIGHT_TONES, dark=g4.DARK_TONES, scale=5, cut=9, designs=4, pebbles=False)
    rows = []
    for t, seed, kind in things:
        img = g4.ground(v, 7 + seed)[: SHOWN, :].astype(float)
        img = np.concatenate([img, img[: max(0, SHOWN - img.shape[0])]], axis=0)[:SHOWN]
        strip = np.zeros((SHOWN, cw * len(versions), 3))
        for i, (name, which) in enumerate(versions):
            done = now(t, seed, kind) if which is None else lush(t, seed, kind, which)
            cell = img[:, i * cw:(i + 1) * cw].copy()
            canvas = np.zeros((lf.CH, cw, 3))
            canvas[TOP:TOP + SHOWN] = cell
            lf.lay(canvas, done, 0, 0, None)
            turf = getattr(done, "turf", None)
            if turf is not None:
                for y, x in zip(*np.nonzero(turf)):
                    canvas[y, x] = cell[min(SHOWN - 1, max(0, y - TOP)), x] * (1.0 if turf[y, x] == 1 else 0.84) if TOP <= y < TOP + SHOWN else canvas[y, x]
            strip[:, i * cw:(i + 1) * cw] = canvas[TOP:TOP + SHOWN]
        rows.append(strip)
    W, H = cw * len(versions) * S, SHOWN * S
    sheet = Image.new("RGB", (W + (len(versions) - 1) * 6, H * len(rows) + (len(rows) - 1) * 6), (24, 28, 26))
    for r, strip in enumerate(rows):
        for i, (name, _) in enumerate(versions):
            im = Image.fromarray(np.clip(strip[:, i * cw:(i + 1) * cw], 0, 255).astype(np.uint8)).resize((cw * S, H), Image.NEAREST)
            if r == 0:
                label(im, name, 8, 6)
            sheet.paste(im, (i * (cw * S + 6), r * (H + 6)))
    sheet.save(os.path.join(folder, "edges-bases.png"))


def main(folder):
    os.makedirs(folder, exist_ok=True)
    bases(folder)
    ponds(folder)


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "edges"))
