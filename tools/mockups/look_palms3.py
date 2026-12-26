# Palms, round 3 (the owner, 20 December 2026, 08:30: "A fifth more is fine! And remove fruit from round leaves version.
# And then the [leaves] on the palm[s] are a tad too 'washed out' - sharpen up a tad"). Mock-ups only.
#
# Round 2's B (look_palms2.py: the owner's palms 1:1 with their patch of ground, on our grass), now:
#   - three palms: the broad palm (its flowering stage left out), the feather palm and the feather palm in fruit;
#   - leaves a fifth more saturated (look_trees_angle.saturated, 1.2);
#   - leaves sharpened: each leaf pixel pushed away from the mean of the leaf pixels round it (an unsharp mask of
#     `amount`), then the crown's colours brought back to a palette of 20 by median cut, so the bands are crisp again
#     after the JPEG's blur. Shown "a tad" (0.6) and "a little more" (1.0);
#   - leaves that end at their dark rim (08:36: "they still bleed beyond their 'edges' for the leaves.. clean up"): the
#     pale pixels the JPEG blurred out past the rim are let go (`cleaned`).
#
#   python3 -I tools/mockups/look_palms3.py [folder]      (build/mockups/palms3 by default)

import importlib.util
import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
KEEP = [0, 2, 3]
NAMES = ["broad palm", "feather palm", "feather palm in fruit"]


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


def leafy(rgb, on, patch):
    m = np.zeros_like(on)
    for y, x in zip(*np.nonzero(on & ~patch)):
        r, g, b = rgb[y, x]
        m[y, x] = g > r and g > b
    return m


def sharpened(rgb, on, patch, amount, colours=20):
    leaf = leafy(rgb, on, patch)
    out = rgb.copy()
    H, W = on.shape
    for y, x in zip(*np.nonzero(leaf)):
        near = [rgb[y + dy, x + dx] for dy in (-1, 0, 1) for dx in (-1, 0, 1)
                if (dy or dx) and 0 <= y + dy < H and 0 <= x + dx < W and leaf[y + dy, x + dx]]
        if near:
            out[y, x] = np.clip(rgb[y, x] + amount * (rgb[y, x] - np.mean(near, axis=0)), 0, 255)
    pix = out[leaf]
    q = Image.fromarray(pix.reshape(1, -1, 3).astype(np.uint8)).quantize(colors=colours, method=Image.Quantize.MEDIANCUT)
    pal = np.array(q.getpalette()[:colours * 3]).reshape(-1, 3).astype(float)
    for y, x in zip(*np.nonzero(leaf)):
        out[y, x] = pal[np.argmin(((pal - out[y, x]) ** 2).sum(-1))]
    return out


def cleaned(rgb, on, patch, passes=2, dark=72):
    """Leaves that end at their dark rim: twice over, a pixel of the crown on its edge (beside the ground) that is not dark
    is let go, for it is the JPEG's blur of rim and ground, not the owner's."""
    on = on.copy()
    H, W = on.shape
    lum = rgb @ np.array([0.3, 0.59, 0.11])
    crown = leafy(rgb, on, patch)
    for _ in range(passes):
        drop = []
        for y, x in zip(*np.nonzero(on & ~patch)):
            if lum[y, x] <= dark:
                continue
            r, g, b = rgb[y, x]
            if not (crown[y, x] or g >= r):  # the trunk's browns stay
                continue
            if any(not (0 <= y + dy < H and 0 <= x + dx < W) or not on[y + dy, x + dx]
                   for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                drop.append((y, x))
        for y, x in drop:
            on[y, x] = False
    # and a lone pixel of the crown standing out of its edge, held by one neighbour or none, goes too
    for y, x in zip(*np.nonzero(on & crown)):
        n = sum(1 for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)) if 0 <= y + dy < H and 0 <= x + dx < W and on[y + dy, x + dx])
        if n <= 1:
            on[y, x] = False
    return on


def rimmed(rgb, on, patch, dark=72):
    """Where the cleaning took the rim too, the leaf's edge takes the rim's own tone: the commonest dark of the crown's edge."""
    out = rgb.copy()
    H, W = on.shape
    lum = rgb @ np.array([0.3, 0.59, 0.11])
    crown = leafy(rgb, on, patch)

    def edge(y, x):
        return any(not (0 <= y + dy < H and 0 <= x + dx < W) or not on[y + dy, x + dx]
                   for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)))

    darks = [tuple(rgb[y, x]) for y, x in zip(*np.nonzero(on & ~patch)) if lum[y, x] <= dark and edge(y, x)]
    if not darks:
        return out
    rim = np.array(max(set(darks), key=darks.count))
    for y, x in zip(*np.nonzero(crown)):
        if lum[y, x] > dark and edge(y, x):
            out[y, x] = rim
    return out


def made(amount):
    p2 = load_module("look_palms2")
    ta = load_module("look_trees_angle")
    raw, _ = p2.pieces(p2.grid())
    parts, _ = p2.snapped(raw)
    out = []
    for k in KEEP:
        rgb, on = parts[k]
        patch = p2.patch_of(rgb, on)
        rgb = ta.saturated(rgb, on, 1.2, patch)
        if amount:
            rgb = sharpened(rgb, on, patch, amount)
        on = cleaned(rgb, on, patch)
        rgb = rimmed(rgb, on, patch)
        out.append((rgb, on, patch))
    return out


def main(folder):
    os.makedirs(folder, exist_ok=True)
    rock = load_module("look_rock")
    palms1 = load_module("look_palms")
    ta = load_module("look_trees_angle")
    rows = [(0, "a fifth more saturated (as chosen)"), (0.6, "and sharpened a tad"), (1.0, "sharpened a little more")]
    cell, Hrow = 80, 96
    W = cell * 3
    sheet = np.zeros((Hrow * len(rows), W, 3))
    for r, (amount, _) in enumerate(rows):
        sub = rock.our_grass(W, Hrow, seed=3 + r)
        for k, (rgb, on, patch) in enumerate(made(amount)):
            h, w = on.shape
            ox, oy = k * cell + (cell - w) // 2, Hrow - 4 - h
            palms1.shadow_of(sub, rgb, on & ~patch, ox, oy, oy + h - 2)
            palms1.lay(sub, rgb, on, ox, oy)
        sheet[r * Hrow:(r + 1) * Hrow] = sub
    im = ta.to_image(sheet, 3)
    for r, (_, title) in enumerate(rows):
        ta.label(im, title, 6, r * Hrow * 3 + 4)
    im.save(os.path.join(folder, "palms3-sheet.png"))
    # close: the feather palm and the broad palm, before and after a tad, at 6x
    a, b = made(0), made(0.6)
    for k in (0, 1):
        (r1, o1, _), (r2, o2, _) = a[k], b[k]
        h = o1.shape[0] + 6
        w = o1.shape[1] * 2 + 20
        img = rock.our_grass(w, h, seed=k)
        palms1.lay(img, r1, o1, 4, h - 3 - o1.shape[0])
        palms1.lay(img, r2, o2, o1.shape[1] + 14, h - 3 - o2.shape[0])
        im = ta.to_image(img, 6)
        ta.label(im, f"{NAMES[k]}: as it was  /  sharpened a tad", 6, 4)
        im.save(os.path.join(folder, f"palm3-{k + 1}.png"))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "palms3"))
