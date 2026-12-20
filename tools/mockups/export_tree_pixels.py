# The three trees the owner landed on, as plain pixel art for them to draw more variants from (20 December 2026, 10:32:
# "We have landed on 3 trees now! Give me the PIXEL art image of those so I can draw some additional variants myself!").
#
# The three are the owner's own art (docs/art/licensed/07-trees.png), as chosen in look_trees_final.kinds:
#   - jungle: the first tree 1:1, its yellow-green;
#   - regular: the third tree's smaller leaves in the second tree's dark greens;
#   - birch: the second tree in our birch greens, its trunk white bark with near-black marks;
# each crown with the softer outline (its darkest tone moved half way to its next), each with its trunk and its patch of
# darker grass. One pixel of art is one pixel of the file, the rest see-through, so they open as they are in any pixel
# editor. Also the three side by side, and the same eight times the size on a plain ground to look at.
#
#   python3 -I tools/mockups/export_tree_pixels.py [folder]      (build/mockups/trees-pixels by default)

import importlib.util
import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


fin = load_module("look_trees_final")
ta = fin.ta


def is_green(col):
    r, g, b = (int(v) for v in col)
    return g > r + 6 and g >= b - 6


def trees():
    """The three as chosen: name, picture, what is there."""
    owner = fin.pieces(fin.grid("07-trees.png", 4.302, 4.316, 0.894, 3.92), 3)
    crowns = [fin.crown_mask(rgb, on) for rgb, on in owner]
    regular = fin.recolour(owner[2][0], crowns[2], fin.tones_in(owner[1][0], crowns[1]))
    greens = [ta.hexc(h) for h in ("#043523", "#0f4a34", "#23674e", "#388d5e", "#44af66", "#6cc47e")]
    bark = [ta.hexc(h) for h in ("#3e4048", "#8e9098", "#c4c6c0", "#d8dcbf", "#f0f0e6")]
    rgb, on = owner[1]
    crown = crowns[1]
    green = np.zeros_like(on)
    for y, x in zip(*np.nonzero(on)):
        green[y, x] = is_green(rgb[y, x])
    birch = fin.recolour(rgb, crown, greens)
    barkm = on & ~green
    birch = fin.recolour(birch, barkm, bark)
    rows = [y for y in range(on.shape[0]) if crown[y].any()]
    trunk_only = barkm.copy()
    trunk_only[:max(rows) + 1] = False
    birch = fin.birch_marks(birch, trunk_only, ta.hexc("#2b2b30"))
    return [
        ("jungle", fin.softened(owner[0][0], crowns[0]), owner[0][1]),
        ("regular", fin.softened(regular, fin.crown_mask(regular, owner[2][1])), owner[2][1]),
        ("birch", fin.softened(birch, crown), on),
    ]


def rgba(rgb, on):
    out = np.zeros(on.shape + (4,), np.uint8)
    out[..., :3] = np.clip(np.round(rgb), 0, 255).astype(np.uint8)
    out[..., 3] = np.where(on, 255, 0)
    out[~on, :3] = 0
    return out


def main(folder):
    os.makedirs(folder, exist_ok=True)
    made = trees()
    pictures = []
    for name, rgb, on in made:
        ys, xs = np.nonzero(on)
        pic = rgba(rgb, on)[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
        Image.fromarray(pic, "RGBA").save(os.path.join(folder, f"{name}.png"))
        tones = {tuple(p[:3]) for p in pic.reshape(-1, 4) if p[3]}
        print(f"export_tree_pixels: {name}.png, {pic.shape[1]} by {pic.shape[0]}, {len(tones)} colours")
        pictures.append(pic)
    gap = 4
    H = max(p.shape[0] for p in pictures)
    W = sum(p.shape[1] for p in pictures) + gap * (len(pictures) - 1)
    sheet = np.zeros((H, W, 4), np.uint8)
    x = 0
    for p in pictures:
        sheet[H - p.shape[0]:, x:x + p.shape[1]] = p
        x += p.shape[1] + gap
    Image.fromarray(sheet, "RGBA").save(os.path.join(folder, "three-trees.png"))
    big = np.full((H + 4, W + 4, 3), 232, np.uint8)
    inner = big[2:-2, 2:-2]
    inner[sheet[..., 3] > 0] = sheet[sheet[..., 3] > 0][:, :3]
    Image.fromarray(big).resize(((W + 4) * 8, (H + 4) * 8), Image.NEAREST).save(
        os.path.join(folder, "three-trees-x8.png"))
    print(f"export_tree_pixels: three-trees.png, {W} by {H}; three-trees-x8.png")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "trees-pixels"))
