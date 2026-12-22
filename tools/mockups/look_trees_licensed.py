# Mock-ups of trees from the picture licensed to the owner (docs/art/licensed/01-trees.png; the owner, 19 December 2026:
# "Licensed to me", and "take this one exactly 1:1 for starters! And then work a little from there"). Looks only: nothing
# here is in the game until the owner picks (docs/art/process.md, "Looks first").
#
# The broadleaf and the birch are taken from the picture at its own pixels (it is seven screen pixels to one), the
# checkerboard behind them left out. Version 1 of each is the tree exactly. The others are worked from it by ways that keep
# its pixels as they are drawn: the crown made wider or taller by laying in again a few of its own columns or rows away from
# the trunk, the trunk longer by a few of its own rows, the crown smaller by taking some out, and its greens turned to
# other leaves (each green to the tone of the same rank in a ramp of as many). None is mirrored: its light would change side.
#
#   python3 -I tools/mockups/look_trees_licensed.py [out folder]

import importlib.util
import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
spec = importlib.util.spec_from_file_location("look_variants", os.path.join(HERE, "look_variants.py"))
lv = importlib.util.module_from_spec(spec)
spec.loader.exec_module(lv)

GROUND = [lv.hexc(c) for c in ("#2f6a2a", "#3e7f2e", "#4d9433", "#62a73a", "#86c450")]
BACK = [(0x80, 0x7b, 0x7a), (0xb3, 0xb0, 0xaf)]
BAYER = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]

# Each tree's box in the picture at its own pixels.
BOXES = {"birch": (16, 50, 64, 125), "broadleaf": (65, 50, 112, 125)}


def load():
    picture = Image.open(os.path.join(REPO, "docs", "art", "licensed", "01-trees.png")).convert("RGB")
    small = np.array(picture.resize((picture.width // 7, picture.height // 7), Image.NEAREST)).astype(int)
    trees = {}
    for kind, (x0, y0, x1, y1) in BOXES.items():
        part = small[y0:y1, x0:x1]
        on = np.ones(part.shape[:2], dtype=bool)
        for c in BACK:
            on &= ~(part == c).all(-1)
        trees[kind] = (part, on)
    return trees


def is_leaf(c):
    r, g, b = c
    return g > r + 8 and g > b - 4


def crown_rows(rgb, on):
    """The last row that holds leaves, and the trunk's columns (from the foot)."""
    leafy = [y for y in range(rgb.shape[0]) if any(on[y, x] and is_leaf(rgb[y, x]) for x in range(rgb.shape[1]))]
    foot = rgb.shape[0] - 1
    cols = [x for x in range(rgb.shape[1]) if on[foot - 3, x]]
    return max(leafy), (min(cols), max(cols))


def widen(rgb, on, n, at):
    """Lay in again n columns of its own beside column `at` (a column of the crown, away from the trunk)."""
    src = slice(at - n, at)
    return (np.concatenate([rgb[:, :at], rgb[:, src], rgb[:, at:]], axis=1),
            np.concatenate([on[:, :at], on[:, src], on[:, at:]], axis=1))


def narrow(rgb, on, n, at):
    keep = [x for x in range(rgb.shape[1]) if not (at <= x < at + n)]
    return rgb[:, keep], on[:, keep]


def stretch_rows(rgb, on, n, at):
    src = slice(at - n, at)
    return (np.concatenate([rgb[:at], rgb[src], rgb[at:]], axis=0), np.concatenate([on[:at], on[src], on[at:]], axis=0))


def shrink_rows(rgb, on, n, at):
    keep = [y for y in range(rgb.shape[0]) if not (at <= y < at + n)]
    return rgb[keep], on[keep]


def recolour(rgb, on, ramp):
    """Each green of the crown to the tone of the same rank in `ramp` (dark to light), spread over as many as it has."""
    greens = sorted({tuple(rgb[y, x]) for y in range(rgb.shape[0]) for x in range(rgb.shape[1]) if on[y, x] and is_leaf(rgb[y, x])},
                    key=lambda c: 0.3 * c[0] + 0.59 * c[1] + 0.11 * c[2])
    target = [lv.hexc(c) for c in ramp]
    out = rgb.copy()
    for i, g in enumerate(greens):
        t = i / max(1, len(greens) - 1) * (len(target) - 1)
        k = int(t)
        f = t - k
        c = target[k] * (1 - f) + target[min(k + 1, len(target) - 1)] * f
        mask = (rgb == np.array(g)).all(-1) & on
        out[mask] = c
    return out


RAMPS = {
    "forest": ("#0e2a10", "#183e18", "#245a22", "#3e8632", "#52a03c", "#6cb648"),
    "olive": ("#1e260a", "#2e3a0e", "#435614", "#6c8420", "#88a02c", "#a2b83a"),
    "emerald": ("#03281f", "#083b2e", "#0f5640", "#1f8159", "#2c9c68", "#3cb47a"),
    "spring": ("#163010", "#204416", "#33621e", "#5e982c", "#7cb63a", "#98cc4a"),
    "lime": ("#24360c", "#344c10", "#4c6c16", "#7ea024", "#a0be34", "#bcd44a"),
    "gold": ("#3e2608", "#5a380c", "#7e5412", "#c48c22", "#e0b032", "#f2cc4c"),
    "amber": ("#3e1a08", "#5a280c", "#7e3c12", "#c46c22", "#e0902e", "#f0ac44"),
}


def versions(kind, rgb, on):
    """Ten trees from one: (name, rgb, on)."""
    bottom, (t0, t1) = crown_rows(rgb, on)
    w = rgb.shape[1]
    left, right = w // 4, w - w // 4
    mid_crown = bottom // 2
    trunk_mid = (bottom + rgb.shape[0]) // 2
    out = [("exact", rgb, on)]

    def wide(r, o, n=3):
        r, o = widen(r, o, n, right)
        return widen(r, o, n, left)

    def tall_crown(r, o, n=5):
        return stretch_rows(r, o, n, mid_crown)

    def tall_trunk(r, o, n=6):
        return stretch_rows(r, o, n, trunk_mid)

    def small(r, o):
        r, o = narrow(r, o, 3, right - 3)
        r, o = narrow(r, o, 3, left)
        return shrink_rows(r, o, 4, mid_crown)

    if kind == "broadleaf":
        steps = [
            ("taller-trunk", lambda r, o: tall_trunk(r, o)),
            ("wider-crown", lambda r, o: wide(r, o)),
            ("taller-crown", lambda r, o: tall_crown(r, o)),
            ("smaller", small),
            ("forest", lambda r, o: (recolour(r, o, RAMPS["forest"]), o)),
            ("olive-wide", lambda r, o: (recolour(*wide(r, o), RAMPS["olive"]), wide(r, o)[1])),
            ("emerald-tall", lambda r, o: (recolour(*tall_crown(r, o), RAMPS["emerald"]), tall_crown(r, o)[1])),
            ("wide-tall-trunk", lambda r, o: tall_trunk(*wide(r, o, 4), 4)),
            ("forest-small", lambda r, o: (recolour(*small(r, o), RAMPS["forest"]), small(r, o)[1])),
        ]
    else:
        steps = [
            ("spring", lambda r, o: (recolour(r, o, RAMPS["spring"]), o)),
            ("lime", lambda r, o: (recolour(r, o, RAMPS["lime"]), o)),
            ("gold", lambda r, o: (recolour(r, o, RAMPS["gold"]), o)),
            ("taller-trunk", lambda r, o: tall_trunk(r, o)),
            ("wider-crown", lambda r, o: wide(r, o)),
            ("taller-crown", lambda r, o: tall_crown(r, o, 6)),
            ("amber", lambda r, o: (recolour(r, o, RAMPS["amber"]), o)),
            ("spring-small", lambda r, o: (recolour(*small(r, o), RAMPS["spring"]), small(r, o)[1])),
            ("gold-tall", lambda r, o: (recolour(*tall_trunk(r, o), RAMPS["gold"]), tall_trunk(r, o)[1])),
        ]
    for name, step in steps:
        r, o = step(rgb, on)
        out.append((name, r, o))
    return out


def scene(trees, cols, scale):
    cell_w, cell_h = 60, 92
    rows = (len(trees) + cols - 1) // cols
    W, H = cols * cell_w, rows * cell_h
    grass = lv.grass_plain(GROUND)
    img = np.zeros((H, W, 3))
    for y in range(H):
        for x in range(W):
            img[y, x] = grass(x + 7, y + 3)
    for i, (_, rgb, on) in enumerate(trees):
        th, tw = on.shape
        ox, oy = (i % cols) * cell_w + (cell_w - tw) // 2, (i // cols) * cell_h + cell_h - th - 3
        sx, sy = ox + tw // 2 + 2, oy + th - 2
        for y in range(sy - 5, sy + 5):
            for x in range(sx - 20, sx + 21):
                if 0 <= x < W and 0 <= y < H:
                    q = ((x - sx) / 19) ** 2 + ((y - sy) / 4.5) ** 2
                    if q <= 1 and (q < 0.75 or (BAYER[y % 4][x % 4] + 0.5) / 16 < 0.5):
                        img[y, x] = img[y, x] * 0.62 + np.array([10, 30, 14]) * 0.38
        for y in range(th):
            for x in range(tw):
                if on[y, x] and 0 <= oy + y < H and 0 <= ox + x < W:
                    img[oy + y, ox + x] = rgb[y, x]
    im = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8), "RGB")
    return im.resize((W * scale, H * scale), Image.NEAREST)


def main(folder):
    os.makedirs(folder, exist_ok=True)
    for kind, (rgb, on) in load().items():
        trees = versions(kind, rgb, on)
        for i, t in enumerate(trees):
            scene([t], 1, 5).save(os.path.join(folder, f"lic-{kind}-{i + 1:02d}-{t[0]}.png"))
        scene(trees, 5, 3).save(os.path.join(folder, f"lic-{kind}.png"))
        print("look_trees_licensed:", kind, [t[0] for t in trees])


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "trees"))
