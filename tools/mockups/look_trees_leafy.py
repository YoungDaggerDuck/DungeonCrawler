# The owner's trees (C of look_trees_owner.py: their own few tones, half way to our colours) with their crowns built of
# leaves: mock-ups only (20 December 2026, 08:53, showing a tree whose crown is all leaves: "go back to original C, but then
# make the crowns MORE LIKE THIS. Really be carefull and detailed"). That picture is studied for its manner and nothing of
# it is copied; it is not in the repository.
#
# What it shows, read at its own pixels (5.735 screen pixels each):
#   - the crown is leaves and nothing else, and a leaf is a shape of many pixels, not one: a pointed oval six or seven
#     pixels long and four wide (08:56, the owner: "the leaves from the reference are not ONE PIXEL each. They are the
#     leaf shapes clusters"), most lying on a diagonal, some level or upright, each seen whole or nearly;
#   - a leaf is a lit core toward its upper left, a body, and a darker edge on its lower right;
#   - under each leaf, along its lower right, a gap a pixel wide two steps darker, where the leaf over the next one casts
#     its shade: the leaves read as laid like scales;
#   - where the light falls fullest, the leaves gather in crosses of four (an X), their arms parted by dark;
#   - the light lies on the crown's upper left and dies to its lower right, by whole leaves;
#   - its edge is a dark rim a pixel wide, broken by leaf tips standing out.
#
# So here, for each tree, inside its own crown (C's silhouette), with C's colours and trunk:
#   - the light at each pixel is C's own shading made soft (its tones' ranks, averaged over seven by seven) leaning to the
#     upper left (`light_field`);
#   - a ramp of six from C's tones: its rim, its shade, a step between, its curls' tone, its light, a step lighter;
#   - the crown is filled with the shade, then leaves about seven by four, 4.6 pixels apart (so a third of one at most
#     lies under the next), at angles mostly diagonal, darkest first so the lit ones lie on top; a leaf's tone is its
#     light (and only a leaf in the light has a lit core); then up to three crosses of four big leaves, eleven pixels
#     apart, in the brightest third of the crown; each leaf lays its shade along its lower right before it is drawn;
#   - leaf tips may stand a pixel past the crown, never over the trunk; every pixel on the edge then takes the rim.
#   F  as above;
#   G  as F, and the owner's curls drawn back over the leaves, so the puffs keep their lines.
#
#   python3 -I tools/mockups/look_trees_leafy.py [folder]      (build/mockups/trees-leafy by default)

import importlib.util
import math
import os
import sys
from collections import deque

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


own = load_module("look_trees_owner")
ta = own.ta
LUM = np.array([0.3, 0.59, 0.11])
NEIGHBOURS = ((1, 0), (-1, 0), (0, 1), (0, -1))


def ramp_of(rgb, leaf):
    """Six tones from C's four (or five): its rim, its shade, a step between, its curls', its light, a step lighter."""
    tones = sorted({tuple(rgb[y, x]) for y, x in zip(*np.nonzero(leaf))}, key=lambda c: np.array(c) @ LUM)
    t = [np.array(c, float) for c in tones]
    rim, shade, curl, light = t[0], t[1], t[-2], t[-1]
    high = np.clip(light + (light - curl) * 0.9, 0, 255)
    return [rim, shade, np.round((shade + curl) / 2), curl, light, np.round(high)], tones


def light_field(rgb, leaf, tones):
    """Light at each pixel of the crown, 0 to 1: C's own shading (its tones' ranks) averaged over seven by seven, leaning
    to the upper left."""
    H, W = leaf.shape
    rank = {c: i / max(1, len(tones) - 1) for i, c in enumerate(tones)}
    v = np.zeros((H, W))
    for y, x in zip(*np.nonzero(leaf)):
        v[y, x] = rank[tuple(rgb[y, x])]
    ys, xs = np.nonzero(leaf)
    y0, y1, x0, x1 = ys.min(), ys.max(), xs.min(), xs.max()
    out = np.zeros((H, W))
    for y, x in zip(ys, xs):
        a, b = max(0, y - 3), min(H, y + 4)
        c, d = max(0, x - 3), min(W, x + 4)
        m = leaf[a:b, c:d]
        soft = v[a:b, c:d][m].mean()
        lean = 1 - (0.62 * (y - y0) / max(1, y1 - y0) + 0.38 * (x - x0) / max(1, x1 - x0))
        out[y, x] = 0.55 * soft + 0.45 * lean
    vals = out[leaf]
    lo, hi = np.percentile(vals, 3), np.percentile(vals, 97)
    out[leaf] = np.clip((out[leaf] - lo) / max(1e-6, hi - lo), 0, 1)
    return out


def leaf_pixels(cx, cy, angle, length, width):
    """A leaf: a pointed oval along `angle` (degrees) about (cx, cy), `length` long and `width` wide at its middle. Gives
    each pixel with its part of the leaf: 2 its lit core (toward the upper left, clear of its edge), 1 its body, 0 its
    edge on the lower right, where it turns from the light."""
    a = math.radians(angle)
    ux, uy = math.cos(a), math.sin(a)
    px, py = -uy, ux
    if px + py > 0:  # let the second axis point toward the upper left
        px, py = -px, -py
    half = length / 2
    out = []
    r = int(math.ceil(half)) + 1
    for y in range(int(cy) - r, int(cy) + r + 1):
        for x in range(int(cx) - r, int(cx) + r + 1):
            dx, dy = x + 0.5 - cx, y + 0.5 - cy
            u = (dx * ux + dy * uy) / half
            v = dx * px + dy * py  # positive toward the upper left
            if abs(u) > 1:
                continue
            w = width / 2 * (1 - abs(u) ** 1.6) ** 0.7
            if abs(v) > w + 0.15:
                continue
            edge = w - abs(v) < 0.9
            if edge and (v < 0 or (dx + dy) > 0.3 * half):
                part = 0
            elif v > -0.2 and abs(u) < 0.75 and not edge:
                part = 2
            else:
                part = 1
            out.append((y, x, part))
    return out


def leafy(rgb, on, leaf, seed, curls=False):
    H, W = on.shape
    ramp, tones = ramp_of(rgb, leaf)
    lf = light_field(rgb, leaf, tones)
    rng = np.random.default_rng(seed)
    trunk = on & ~leaf
    # where leaves may lie: the crown, and a pixel past it, never over the trunk
    allowed = leaf.copy()
    for y, x in zip(*np.nonzero(leaf)):
        for dy, dx in NEIGHBOURS:
            ny, nx = y + dy, x + dx
            if 0 <= ny < H and 0 <= nx < W and not trunk[ny, nx]:
                allowed[ny, nx] = True
    out = rgb.copy()
    drawn = np.zeros((H, W), bool)
    for y, x in zip(*np.nonzero(leaf)):
        out[y, x] = ramp[1]
        drawn[y, x] = True

    def light_at(y, x):
        y = min(max(int(round(y)), 0), H - 1)
        x = min(max(int(round(x)), 0), W - 1)
        if leaf[y, x]:
            return lf[y, x]
        near = [lf[y + dy, x + dx] for dy in (-2, -1, 0, 1, 2) for dx in (-2, -1, 0, 1, 2)
                if 0 <= y + dy < H and 0 <= x + dx < W and leaf[y + dy, x + dx]]
        return float(np.mean(near)) if near else 0.0

    def lay(cx, cy, angle, length, width, base):
        pix = leaf_pixels(cx, cy, angle, length, width)
        cells = {(y, x) for y, x, _ in pix}
        # its shade first, along its lower right
        for y, x, _ in pix:
            for dy, dx in ((1, 0), (0, 1), (1, 1)):
                ny, nx = y + dy, x + dx
                if (ny, nx) not in cells and 0 <= ny < H and 0 <= nx < W and allowed[ny, nx] and drawn[ny, nx]:
                    out[ny, nx] = ramp[max(0, base - 2)]
        lit = base >= 3  # only a leaf in the light has a lit core
        for y, x, part in pix:
            if part == 2 and not lit:
                part = 1
            if 0 <= y < H and 0 <= x < W and allowed[y, x]:
                out[y, x] = ramp[int(np.clip(base + part - 1, 0, 5))]
                drawn[y, x] = True

    def darts(spacing, where, tries=6000):
        pts = []
        ys, xs = np.nonzero(where)
        if len(ys) == 0:
            return pts
        for _ in range(tries):
            i = rng.integers(len(ys))
            py, px = ys[i] + rng.random(), xs[i] + rng.random()
            if all((py - qy) ** 2 + (px - qx) ** 2 >= spacing * spacing for qy, qx in pts):
                pts.append((py, px))
        return pts

    # the back layer: leaves a little over three apart, at random angles, each two-toned by its light
    back = darts(4.6, leaf)
    back.sort(key=lambda p: light_at(*p))
    for py, px in back:
        L = light_at(py, px)
        base = 2 + int(round(L * 2.6))
        angle = rng.choice([45, 135, 45, 135, 20, 160, 70, 110]) + rng.uniform(-12, 12)
        lay(px, py, angle, rng.uniform(6.2, 7.4), rng.uniform(3.6, 4.4), base)
    # crosses of four where the light is more than half, seven apart, darkest first
    bright = leaf & (lf >= np.percentile(lf[leaf], 70))
    crosses = darts(11.0, bright, tries=3000)[:3]
    crosses.sort(key=lambda p: light_at(*p))
    for py, px in crosses:
        L = light_at(py, px)
        base = 4
        turn = rng.uniform(-10, 10)
        # the lower arms first, so the upper ones lie over them
        for k, a in ((2, 45), (3, 135), (1, 315), (0, 225)):  # down-right, down-left, up-right, up-left
            ang = a + turn
            r = 3.7
            cx = px + math.cos(math.radians(ang)) * r
            cy = py + math.sin(math.radians(ang)) * r
            b = base + (0 if k <= 1 else -1)
            lay(cx, cy, ang, 7.6, 4.8, int(np.clip(b, 3, 4)))
    if curls:
        cur = np.array(tones[-2], float)
        for y, x in zip(*np.nonzero(leaf)):
            if (rgb[y, x] == cur).all() and not any(
                    not (0 <= y + dy < H and 0 <= x + dx < W) or not leaf[y + dy, x + dx] for dy, dx in NEIGHBOURS):
                out[y, x] = ramp[1]
    # the rim: every leaf pixel on the edge of what is drawn takes the darkest tone
    shape = drawn
    rim = []
    for y, x in zip(*np.nonzero(shape)):
        if any(not (0 <= y + dy < H and 0 <= x + dx < W) or not (shape[y + dy, x + dx] or trunk[y + dy, x + dx])
               for dy, dx in NEIGHBOURS):
            rim.append((y, x))
    for y, x in rim:
        out[y, x] = ramp[0]
    return out, on | shape


def main(folder):
    os.makedirs(folder, exist_ok=True)
    rock = load_module("look_rock")
    palms1 = load_module("look_palms")
    trees = own.snapped(own.pieces(own.grid()))
    kinds = [(3 + k, ta.BIRCH, False, f"birch {k + 1}") for k in range(3)] + \
            [(3 + k, ta.BROAD, True, f"brown trunk {k + 1}") for k in range(3)] + \
            [(k, own.GOLD, False, f"gold {k + 1}") for k in range(3)]
    rows = [("C", "C  the owner's trees, clean, half way to our colours"),
            ("F", "F  their crowns built of leaves"),
            ("G", "G  built of leaves, the owner's curls kept")]
    pad = 2
    cell, Hrow = 60, 86
    W = cell * len(kinds)
    sheet = np.zeros((Hrow * len(rows), W, 3))
    made = {}
    for r, (mode, _) in enumerate(rows):
        sub = rock.our_grass(W, Hrow, seed=41 + r)
        for c, (k, ramp, brown, _) in enumerate(kinds):
            rgb, on = trees[k]
            rgb = np.pad(rgb, ((pad, pad), (pad, pad), (0, 0)))
            on = np.pad(on, pad)
            leaf = own.leaves_of(rgb, on)
            if brown:
                rgb = own.browned(rgb, on)
            rr = own.toward(rgb, on, ramp, 0.5, seed=k, leaf=leaf)
            oo = on
            if mode != "C":
                rr, oo = leafy(rr, on, leaf, seed=100 + c, curls=(mode == "G"))
            made[(mode, c)] = (rr, oo)
            h, w = oo.shape
            ox, oy = c * cell + (cell - w) // 2, Hrow - 3 - h
            palms1.shadow_of(sub, rr, oo, ox, oy, oy + h - 2 - pad)
            palms1.lay(sub, rr, oo, ox, oy)
        sheet[r * Hrow:(r + 1) * Hrow] = sub
    im = ta.to_image(sheet, 3)
    for r, (_, title) in enumerate(rows):
        ta.label(im, title, 6, r * Hrow * 3 + 4)
    im.save(os.path.join(folder, "trees-leafy-sheet.png"))
    for c in (1, 4, 7):
        ims = [made[(m, c)] for m, _ in rows]
        h = max(o.shape[0] for _, o in ims) + 6
        w = sum(o.shape[1] for _, o in ims) + 30
        img = rock.our_grass(w, h, seed=c)
        x = 4
        for rr, o in ims:
            palms1.lay(img, rr, o, x, h - 3 - o.shape[0])
            x += o.shape[1] + 10
        im = ta.to_image(img, 6)
        ta.label(im, f"{kinds[c][3]}:  C  /  F  /  G", 6, 4)
        im.save(os.path.join(folder, f"tree-leafy-{c + 1}.png"))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "trees-leafy"))
