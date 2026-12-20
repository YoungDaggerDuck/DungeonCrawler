# The owner's own trees copied 1:1, then their leaves brought a little toward ours: mock-ups only (20 December 2026, 08:36:
# "for the regular trees copy these designs one to one but then adjust the leaves a little bit to match our existing
# structure and color"; asked whose they are: "My own art").
#
# The picture is docs/art/licensed/06-trees.jpg: six trees with white trunks, three in autumn gold over the same three
# green, on a grey checkerboard, 3.005 screen pixels to a pixel, the grid from x 2.07 and y 2.19 (found by where the colour
# changes fall; a step of 6 also scores, but its cells do not come in pairs, so 3 is the art's own). Each art pixel is the
# mean of the two by two screen pixels at its cell's middle; the checkerboard and the dark strip, as far as they join the
# picture's edge, are let go; the six largest pieces are the trees, in reading order. Colours are brought to a palette of 40
# by median cut, and one in fewer than three pixels is snapped to its nearest.
#
# Three ways each:
#   A  1:1;
#   B  its leaves half way to our colours: each leaf tone, by its rank in lightness among the tree's leaf tones, finds its
#      place on our ramp (the birch's greens for the green trees, the game's gold, Palette.Gold, for the gold ones), and
#      the leaf is the mean of its own colour and that;
#   C  as B, and our leaf structure in them: where a leaf pixel lies inside a flat patch of one tone, the first
#      broadleaf's leaves (look_trees_angle.texture_of) lift or lower its place on our ramp a step, so the flat light
#      patches hold small leaves as ours do. The outlines and the trunks stay the owner's.
#
# The checkerboard's blur round each tree is let go (`cleaned`): a pale grey pixel on the edge above the trunk's foot.
#
#   python3 -I tools/mockups/look_trees_owner.py [folder]      (build/mockups/trees-owner by default)

import colorsys
import importlib.util
import os
import sys
from collections import Counter, deque

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
PICTURE = os.path.join(REPO, "docs", "art", "licensed", "06-trees.jpg")
PITCH, OX, OY = 3.005, 2.07, 2.19
NAMES = ["gold, open", "gold, full", "gold, round", "green, open", "green, full", "green, round"]


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


ta = load_module("look_trees_angle")
GOLD = [ta.hexc(c) for c in ("#484a27", "#6c6a2e", "#948c35", "#c0ae3c", "#e4cf47", "#f8ec5c", "#ffff86")]
GREEN = ta.BIRCH


def grid():
    a = np.asarray(Image.open(PICTURE).convert("RGB")).astype(float)
    cols, rows = int((a.shape[1] - OX) / PITCH), int((a.shape[0] - OY) / PITCH)
    small = np.zeros((rows, cols, 3))
    for j in range(rows):
        for i in range(cols):
            cx, cy = OX + (i + 0.5) * PITCH, OY + (j + 0.5) * PITCH
            x0, y0 = int(np.floor(cx - 0.5)), int(np.floor(cy - 0.5))
            small[j, i] = a[y0:y0 + 2, x0:x0 + 2].reshape(-1, 3).mean(axis=0)
    return small


def grey(c):
    r, g, b = c
    return abs(r - g) < 12 and abs(g - b) < 14 and abs(r - b) < 16


def pieces(small):
    H, W = small.shape[:2]
    back = np.zeros((H, W), bool)
    for y in range(H):
        for x in range(W):
            back[y, x] = grey(small[y, x]) and (small[y, x].mean() > 110 or small[y, x].mean() < 50)
    outside = np.zeros_like(back)
    q = deque((y, x) for y in range(H) for x in range(W) if (y in (0, H - 1) or x in (0, W - 1)) and back[y, x])
    for y, x in q:
        outside[y, x] = True
    while q:
        y, x = q.popleft()
        for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            ny, nx = y + dy, x + dx
            if 0 <= ny < H and 0 <= nx < W and back[ny, nx] and not outside[ny, nx]:
                outside[ny, nx] = True
                q.append((ny, nx))
    on = ~outside
    seen = np.zeros_like(on)
    found = []
    for j in range(H):
        for i in range(W):
            if on[j, i] and not seen[j, i]:
                q = deque([(j, i)])
                seen[j, i] = True
                cells = []
                while q:
                    y, x = q.popleft()
                    cells.append((y, x))
                    for dy in (-1, 0, 1):
                        for dx in (-1, 0, 1):
                            ny, nx = y + dy, x + dx
                            if 0 <= ny < H and 0 <= nx < W and on[ny, nx] and not seen[ny, nx]:
                                seen[ny, nx] = True
                                q.append((ny, nx))
                found.append(cells)
    big = sorted(found, key=len, reverse=True)[:6]
    big.sort(key=lambda c: (min(y for y, _ in c) > H // 2, min(x for _, x in c)))
    out = []
    for cells in big:
        ys = [y for y, _ in cells]
        xs = [x for _, x in cells]
        y0, x0 = min(ys), min(xs)
        mask = np.zeros((max(ys) - y0 + 1, max(xs) - x0 + 1), bool)
        for y, x in cells:
            mask[y - y0, x - x0] = True
        out.append((small[y0:y0 + mask.shape[0], x0:x0 + mask.shape[1]].copy(), mask))
    return out


def snapped(parts, colours=40):
    p2 = load_module("look_palms2")
    return [cleaned(rgb, on) for rgb, on in p2.snapped(parts, colours)[0]]


def cleaned(rgb, on, passes=2):
    """Its edge without the checkerboard's blur: twice over, a pale grey pixel on the edge (light, little colour) above the
    trunk's foot is let go, then any lone pixel held by one neighbour or none."""
    on = on.copy()
    H, W = on.shape

    def edge(y, x):
        return any(not (0 <= y + dy < H and 0 <= x + dx < W) or not on[y + dy, x + dx]
                   for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)))

    for _ in range(passes):
        drop = []
        for y, x in zip(*np.nonzero(on)):
            if y >= H - 12 or not edge(y, x):
                continue
            r, g, b = rgb[y, x] / 255.0
            _, sat, _ = colorsys.rgb_to_hsv(r, g, b)
            if lum(rgb[y, x]) > 110 and sat < 0.25:
                drop.append((y, x))
        for y, x in drop:
            on[y, x] = False
    for y, x in zip(*np.nonzero(on)):
        n = sum(1 for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)) if 0 <= y + dy < H and 0 <= x + dx < W and on[y + dy, x + dx])
        if n <= 1:
            on[y, x] = False
    return rgb, on


def is_leaf(c):
    r, g, b = c / 255.0
    h, s, v = colorsys.rgb_to_hsv(r, g, b)
    return s > 0.24 and v > 0.18


def lum(c):
    return c @ np.array([0.3, 0.59, 0.11])


def toward(rgb, on, ramp, share, structure=False, seed=0):
    """Its leaves `share` of the way to our ramp, by each leaf tone's rank in lightness; with `structure`, our leaves laid
    into the flat patches."""
    leaf = np.zeros_like(on)
    for y, x in zip(*np.nonzero(on)):
        leaf[y, x] = is_leaf(rgb[y, x])
    tones = sorted({tuple(rgb[y, x]) for y, x in zip(*np.nonzero(leaf))}, key=lambda c: lum(np.array(c)))
    n = len(tones)
    place = {t: int(round(i / max(1, n - 1) * (len(ramp) - 1))) for i, t in enumerate(tones)}
    out = rgb.copy()
    H, W = on.shape
    tex = ta.texture_of("broadleaf", ta.BROAD[:5]) if structure else None
    for y, x in zip(*np.nonzero(leaf)):
        k = place[tuple(rgb[y, x])]
        if structure and k > 0:
            flat = all(0 <= y + dy < H and 0 <= x + dx < W and leaf[y + dy, x + dx]
                       and (rgb[y + dy, x + dx] == rgb[y, x]).all() for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)))
            if flat:
                t = tex[(y + seed * 5) % tex.shape[0], (x + seed * 7) % tex.shape[1]]
                k = int(np.clip(k + (1 if t >= 4 else -1 if t <= 1 else 0), 1, len(ramp) - 1))
        out[y, x] = rgb[y, x] * (1 - share) + ramp[k] * share
    return out


def main(folder):
    os.makedirs(folder, exist_ok=True)
    rock = load_module("look_rock")
    palms1 = load_module("look_palms")
    trees = snapped(pieces(grid()))
    for (rgb, on), name in zip(trees, NAMES):
        print(f"look_trees_owner: {name}, {on.shape[1]} by {on.shape[0]}")
    rows = [("A  1:1", None), ("B  leaves half way to our colours", 0.5), ("C  half way, and our leaves in them", 0.5)]
    cell, Hrow = 64, 84
    W = cell * 6
    sheet = np.zeros((Hrow * 3, W, 3))
    made = {}
    for r, (_, share) in enumerate(rows):
        sub = rock.our_grass(W, Hrow, seed=31 + r)
        for k, (rgb, on) in enumerate(trees):
            ramp = GOLD if k < 3 else GREEN
            rr = rgb if share is None else toward(rgb, on, ramp, share, structure=(r == 2), seed=k)
            made[(r, k)] = (rr, on)
            h, w = on.shape
            ox, oy = k * cell + (cell - w) // 2, Hrow - 3 - h
            palms1.shadow_of(sub, rr, on, ox, oy, oy + h - 2)
            palms1.lay(sub, rr, on, ox, oy)
        sheet[r * Hrow:(r + 1) * Hrow] = sub
    im = ta.to_image(sheet, 3)
    for r, (title, _) in enumerate(rows):
        ta.label(im, title, 6, r * Hrow * 3 + 4)
    im.save(os.path.join(folder, "trees-owner-sheet.png"))
    # close: a green and a gold tree, A, B and C side by side, at 6x
    for k in (1, 4):
        ims = [made[(r, k)] for r in range(3)]
        h = max(o.shape[0] for _, o in ims) + 6
        w = sum(o.shape[1] for _, o in ims) + 30
        img = rock.our_grass(w, h, seed=k)
        x = 4
        for rr, o in ims:
            palms1.lay(img, rr, o, x, h - 3 - o.shape[0])
            x += o.shape[1] + 10
        im = ta.to_image(img, 6)
        ta.label(im, f"{NAMES[k]}:  A  /  B  /  C", 6, 4)
        im.save(os.path.join(folder, f"tree-owner-{k + 1}.png"))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "trees-owner"))
