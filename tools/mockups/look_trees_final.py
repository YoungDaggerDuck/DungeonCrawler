# Our regular trees and the desert's palms: the owner's own pictures copied 1:1, with variations by colour alone and a
# birch: mock-ups (20 December 2026, 09:21: "Make 1:1 copies of these, make some minor adjustments to have variations, and
# make a birch version. Those are our regular trees. Then, similar for these four desert variants").
#
# The pictures are docs/art/licensed/07-trees.png (three trees) and 08-palms.png (four palms), both 4.30 screen pixels to
# a pixel. Each art pixel is the mean of the two by two screen pixels at its cell's middle; the plain green ground, as far
# as it joins the picture's edge, is let go (each thing keeps its own patch of darker grass, as the owner liked the palms);
# the largest pieces are the things, in reading order. Each is brought back to the few tones the owner drew
# (look_trees_owner.true_tones: ten centres, those nearer than 14 merged, blends under 2.5% let go), its greens and the
# rest apart, so a trunk's few pixels keep their shades.
#
# Variations change colours only, never a pixel's place: a leaf tone of one tree, by its rank in lightness among that
# tree's leaf tones, takes the tone at the same rank of another's (`recolour`). So:
#   - each of the three trees' shapes in each of the three trees' colourings (nine);
#   - a birch of each shape: the leaves in the owner's birch greens (docs/art/licensed/06-trees.jpg, the green birch) and the
#     trunk in a white bark rising to their birch's cream, near-black marks across it every three rows, a third
#     or a half its width, from one side then the other;
#   - each palm 1:1, the broad palms in the feather palms' greens and the feather palms in the broad's, and all four in a
#     drier colouring half way to the game's gold, sun-bleached for the desert.
#
#   python3 -I tools/mockups/look_trees_final.py [folder]      (build/mockups/trees-final by default)

import importlib.util
import os
import sys
from collections import deque

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
LICENSED = os.path.join(REPO, "docs", "art", "licensed")
LUM = np.array([0.3, 0.59, 0.11])
GROUND = np.array([112, 164, 79], float)


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


own = load_module("look_trees_owner")
ta = own.ta


def grid(name, px, py, ox, oy):
    a = np.asarray(Image.open(os.path.join(LICENSED, name)).convert("RGB")).astype(float)
    cols, rows = int((a.shape[1] - ox) / px), int((a.shape[0] - oy) / py)
    small = np.zeros((rows, cols, 3))
    for j in range(rows):
        for i in range(cols):
            cx, cy = ox + (i + 0.5) * px, oy + (j + 0.5) * py
            x0, y0 = int(np.floor(cx - 0.5)), int(np.floor(cy - 0.5))
            small[j, i] = a[y0:y0 + 2, x0:x0 + 2].reshape(-1, 3).mean(axis=0)
    return small


def pieces(small, count, near=24):
    H, W = small.shape[:2]
    close = np.sqrt(((small - GROUND) ** 2).sum(-1)) <= near
    outside = np.zeros_like(close)
    q = deque((y, x) for y in range(H) for x in range(W) if (y in (0, H - 1) or x in (0, W - 1)) and close[y, x])
    for y, x in q:
        outside[y, x] = True
    while q:
        y, x = q.popleft()
        for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            ny, nx = y + dy, x + dx
            if 0 <= ny < H and 0 <= nx < W and close[ny, nx] and not outside[ny, nx]:
                outside[ny, nx] = True
                q.append((ny, nx))
    comps = sorted(own.components(~outside), key=len, reverse=True)[:count]
    comps.sort(key=lambda c: (round(min(p[0] for p in c) / 40), min(p[1] for p in c)))
    out = []
    for comp in comps:
        ys = [p[0] for p in comp]
        xs = [p[1] for p in comp]
        y0, x0 = min(ys), min(xs)
        on = np.zeros((max(ys) - y0 + 1, max(xs) - x0 + 1), bool)
        for y, x in comp:
            on[y - y0, x - x0] = True
        rgb = small[y0:y0 + on.shape[0], x0:x0 + on.shape[1]].copy()
        # the greens (leaves and the patch) and the rest (trunk, flower, fruit) each to their own few tones, so a trunk's
        # few pixels keep their shades
        green = np.zeros_like(on)
        for y, x in zip(*np.nonzero(on)):
            r, g, b = rgb[y, x]
            green[y, x] = g > r + 6 and g >= b - 6
        for mask in (on & green, on & ~green):
            if mask.sum() < 8:
                continue
            tones = own.true_tones(rgb[mask], k=10, near=14, least=0.025)
            for y, x in zip(*np.nonzero(mask)):
                rgb[y, x] = tones[np.argmin(((tones - rgb[y, x]) ** 2).sum(-1))]
        out.append((rgb, on))
    return out


def crown_mask(rgb, on):
    """The leaves: the green pixels joined to the topmost green pixel (the crown), not the patch of grass at the foot."""
    green = np.zeros_like(on)
    for y, x in zip(*np.nonzero(on)):
        r, g, b = rgb[y, x]
        green[y, x] = g > r + 6 and g >= b
    comps = own.components(green)
    crown = min(comps, key=lambda c: min(p[0] for p in c))
    m = np.zeros_like(on)
    for y, x in crown:
        m[y, x] = True
    return m


def tones_in(rgb, mask):
    return sorted({tuple(rgb[y, x]) for y, x in zip(*np.nonzero(mask))}, key=lambda c: np.array(c) @ LUM)


def recolour(rgb, mask, palette):
    """Each tone in the mask, by its rank in lightness among the mask's tones, takes the palette's tone at that rank."""
    mine = tones_in(rgb, mask)
    n, m = len(mine), len(palette)
    to = {t: np.array(palette[int(round(i / max(1, n - 1) * (m - 1)))], float) for i, t in enumerate(mine)}
    out = rgb.copy()
    for y, x in zip(*np.nonzero(mask)):
        out[y, x] = to[tuple(rgb[y, x])]
    return out


def trunk_mask(rgb, on, crown):
    """The trunk: what is not crown and not green (the patch), from the crown down."""
    m = np.zeros_like(on)
    for y, x in zip(*np.nonzero(on & ~crown)):
        r, g, b = rgb[y, x]
        m[y, x] = r >= g - 4
    return m


def birch_marks(rgb, trunk, dark):
    """Short dark marks across a birch's trunk, every few rows, alternating sides, above its roots."""
    out = rgb.copy()
    rows = [y for y in range(trunk.shape[0]) if trunk[y].any()]
    if not rows:
        return out
    top, foot = min(rows), max(rows)
    for i, y in enumerate(range(top + 1, foot - 3, 3)):
        xs = np.nonzero(trunk[y])[0]
        if len(xs) < 3:
            continue
        left, right = xs.min(), xs.max()
        width = right - left + 1
        length = max(2, width // 2 if i % 3 == 0 else width // 3)
        start = left + (1 if i % 2 == 0 else max(1, width - length - 1))
        for x in range(start, min(right, start + length)):
            if trunk[y, x]:
                out[y, x] = dark
    return out


def lay_on_grass(things, cols, cell, Hrow, labels, path, seed=61):
    rock = load_module("look_rock")
    palms1 = load_module("look_palms")
    rows = (len(things) + cols - 1) // cols
    W = cell * cols
    sheet = np.zeros((Hrow * rows, W, 3))
    for r in range(rows):
        sub = rock.our_grass(W, Hrow, seed=seed + r)
        for c in range(cols):
            i = r * cols + c
            if i >= len(things):
                break
            rgb, on = things[i]
            h, w = on.shape
            ox, oy = c * cell + (cell - w) // 2, Hrow - 3 - h
            palms1.lay(sub, rgb, on, ox, oy)
        sheet[r * Hrow:(r + 1) * Hrow] = sub
    im = ta.to_image(sheet, 3)
    for i, text in enumerate(labels):
        ta.label(im, text, (i % cols) * cell * 3 + 6, (i // cols) * Hrow * 3 + 4)
    im.save(path)
    return im


def main(folder):
    os.makedirs(folder, exist_ok=True)
    trees = pieces(grid("07-trees.png", 4.302, 4.316, 0.894, 3.92), 3)
    palms = pieces(grid("08-palms.png", 4.3, 4.3, 4.2, 1.2), 4)
    for (rgb, on) in trees + palms:
        print(f"look_trees_final: {on.shape[1]} by {on.shape[0]}")
    crowns = [crown_mask(rgb, on) for rgb, on in trees]
    leaf_tones = [tones_in(rgb, m) for (rgb, _), m in zip(trees, crowns)]
    names = ["yellow-green", "dark green", "mid green"]
    # 1. each shape in each colouring
    things, labels = [], []
    for s, (rgb, on) in enumerate(trees):
        for c in range(3):
            things.append((rgb if c == s else recolour(rgb, crowns[s], leaf_tones[c]), on))
            labels.append(f"{s + 1}: {names[c]}" + (" (1:1)" if c == s else ""))
    # 2. birches: the owner's birch greens and white bark (06-trees.jpg's green birch)
    old = own.snapped(own.pieces(own.grid()))
    brgb, bon = old[4]
    bleaf = own.leaves_of(brgb, bon)
    birch_leaves = tones_in(brgb, bleaf)
    # a white bark: its rim a blue grey, through greys to the owner's birch cream and a near white
    birch_bark = [ta.hexc(h) for h in ("#3e4048", "#8e9098", "#c4c6c0", "#d8dcbf", "#f0f0e6")]
    dark_mark = ta.hexc("#2b2b30")
    for s, (rgb, on) in enumerate(trees):
        tm = trunk_mask(rgb, on, crowns[s])
        b = recolour(rgb, crowns[s], birch_leaves)
        b = recolour(b, tm, birch_bark)
        b = birch_marks(b, tm, dark_mark)
        things.append((b, on))
        labels.append(f"{s + 1}: birch")
    lay_on_grass(things, 3, 70, 82, labels, os.path.join(folder, "trees-final.png"))
    # 3. palms: 1:1, the greens swapped between the round and the feather palms, and a drier colouring for the desert
    pcrowns = [crown_mask(rgb, on) for rgb, on in palms]
    ptones = [tones_in(rgb, m) for (rgb, _), m in zip(palms, pcrowns)]
    gold = own.GOLD
    pthings, plabels = [], []
    pnames = ["round", "round, flower", "feather", "feather, fruit"]
    for k, (rgb, on) in enumerate(palms):
        pthings.append((rgb, on))
        plabels.append(f"{pnames[k]} (1:1)")
    for k, (rgb, on) in enumerate(palms):
        other = ptones[2] if k < 2 else ptones[0]
        pthings.append((recolour(rgb, pcrowns[k], other), on))
        plabels.append(f"{pnames[k]}: " + ("feather's" if k < 2 else "round's"))
    for k, (rgb, on) in enumerate(palms):
        mine = ptones[k]
        dry = [np.round(np.array(t) * 0.55 + np.array(gold[int(round(i / max(1, len(mine) - 1) * (len(gold) - 2)))]) * 0.45)
               for i, t in enumerate(mine)]
        pthings.append((recolour(rgb, pcrowns[k], dry), on))
        plabels.append(f"{pnames[k]}: dry")
    lay_on_grass(pthings, 4, 66, 86, plabels, os.path.join(folder, "palms-final.png"), seed=71)


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "trees-final"))
