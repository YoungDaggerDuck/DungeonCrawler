# The meadow's trees as puffs on branches: mock-ups only (the owner, 20 December 2026, 08:30, showing a picture of three
# trees: "For the regular trees - work more with this design but with our first leave design adapted to this"). The
# picture is studied for its manner and nothing of it is copied: a tree is a trunk that forks into branches one can see,
# and on them separate puffs of leaves, each lit on its top and dark beneath, with a dark rim; one tree may be all one
# round of puffs.
#
# Here each puff is filled with the owner's own leaves (look_trees_angle.texture_of: the first broadleaf's and birch's
# crowns, docs/art/licensed/01-trees.png, as tones of their ramps), its tone shifted by the light on it: from above and a
# little from the left, its top lightest (one lighter green above the owner's ramp, where the light falls full), its lower
# third falling into shade. Its edge is scalloped in small bumps and
# rimmed in the darkest tone. A branch is a tapered stroke lit on its left. Puffs are laid highest first, so each lower one
# sits in front of the one above, its lit top over the other's shaded underside. Each tree stands on the palms' own patch
# of ground.
#
#   python3 -I tools/mockups/look_trees_puffs.py [folder]      (build/mockups/trees-puffs by default)

import importlib.util
import math
import os
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


ta = load_module("look_trees_angle")
LIGHT = np.array([-0.35, -0.8, 0.5])
LIGHT = LIGHT / np.linalg.norm(LIGHT)
BAYER = ta.BAYER
# The owner's ramps with one lighter green above, for the tops of the puffs where the light falls.
BROAD = ta.BROAD[:5] + [ta.hexc("#46b558"), ta.hexc("#7cc95e")]
BIRCH = ta.BIRCH[:5] + [ta.hexc("#6cc47e"), ta.hexc("#9bd894")]


def puff(cv, cx, cy, rx, ry, ramp, texture, seed, bias=0.0):
    ph = (seed * 2.3) % 6.28
    top = len(ramp) - 1
    th_, tw_ = texture.shape
    ox, oy = (seed * 7) % tw_, (seed * 5) % th_
    rim = 1.05 / min(rx, ry)
    for y in range(int(cy - ry * 1.2) - 1, int(cy + ry * 1.2) + 2):
        for x in range(int(cx - rx * 1.2) - 1, int(cx + rx * 1.2) + 2):
            dx, dy = (x + 0.5 - cx) / rx, (y + 0.5 - cy) / ry
            th = math.atan2(dy, dx)
            edge = 1 + 0.08 * math.cos(9 * th + ph) + 0.05 * math.cos(5 * th + 2 * ph)
            r = math.hypot(dx, dy) / edge
            if r > 1:
                continue
            if r > 1 - rim:
                cv.put(x, y, ramp[0])
                continue
            nx, ny = dx / edge, dy / edge
            nz = math.sqrt(max(0.0, 1 - min(1.0, nx * nx + ny * ny)))
            lit = nx * LIGHT[0] + ny * LIGHT[1] + nz * LIGHT[2]
            leaf = texture[(y + oy) % th_, (x + ox) % tw_]
            t = leaf + (lit - 0.45) * 3.2 + bias
            if ny > 0.3:
                t -= (ny - 0.3) * 2.6
            if ny < -0.25:
                t += (-0.25 - ny) * 3.0  # a cap of light over its top
            if lit > 0.78 and leaf >= 3:
                t += 1.0
            t += (BAYER[y % 4, x % 4] - 0.5) * 0.7
            cv.put(x, y, ramp[int(np.clip(round(t), 1, top))])


def branch(cv, x0, y0, x1, y1, w0, w1, bark):
    n = int(max(abs(x1 - x0), abs(y1 - y0)) * 3) + 1
    for i in range(n + 1):
        f = i / n
        x, y = x0 + (x1 - x0) * f, y0 + (y1 - y0) * f
        w = w0 + (w1 - w0) * f
        half = w / 2
        for xx in range(int(math.floor(x - half)), int(math.ceil(x + half))):
            u = (xx + 0.5 - x) / max(half, 0.5)
            if abs(u) > 1.05:
                continue
            tone = 3 if u < -0.35 else 2 if u < 0.25 else 1
            if abs(u) > 0.8 and w > 2.5:
                tone = 0 if u > 0 else 1
            cv.put(xx, int(round(y)), bark[tone])


def trunk_foot(cv, cx, top, foot, w, bark):
    """The trunk from `top` down to its foot, flaring a little, lit as a column, its foot curved."""
    for y in range(top, foot + 2):
        f = (y - top) / max(1, foot - top)
        ww = w + 3 * max(0.0, f - 0.75) / 0.25
        half = ww / 2
        for x in range(int(math.floor(cx - half)), int(math.ceil(cx + half))):
            u = (x + 0.5 - cx) / half
            if abs(u) > 1 or y > foot - 1 + 1.8 * math.sqrt(max(0.0, 1 - u * u)):
                continue
            nz = math.sqrt(max(0.0, 1 - u * u))
            t = 0.5 + (-u * 0.55 + nz * 0.8) * 3.0 + (BAYER[y % 4, x % 4] - 0.5) * 0.8
            if abs(u) > 0.82:
                t = min(t, 1)
            cv.put(x, y, bark[int(np.clip(round(t), 0, len(bark) - 1))])


SIZE, SPREAD = 1.35, 1.15


def tree(spec, ramp, bark, kind, seed):
    """spec: trunk (foot y, top y, width), branches [(x0, y0, x1, y1, w0, w1)], puffs [(x, y, rx, ry)] about x 45. Puffs
    are drawn SIZE times as big as written, and spread SPREAD times as wide, with the branches that hold them."""
    cv = ta.Canvas(110, 110)
    tex = ta.texture_of(kind, ramp[:5])
    (foot, top, w), branches, puffs = spec
    sh = 6
    foot -= 10
    trunk_foot(cv, 55, top + sh, foot + sh, w + 1, bark)
    for (x0, y0, x1, y1, w0, w1) in branches:
        branch(cv, 55 + x0 * SPREAD, y0 + sh, 55 + x1 * SPREAD, y1 + sh, w0, w1, bark)
    for k, (x, y, rx, ry) in enumerate(sorted(puffs, key=lambda p: p[1])):
        puff(cv, 55 + x * SPREAD, y + sh, rx * SIZE, ry * SIZE, ramp, tex, seed * 13 + k, bias=0.5)
    return cv.crop()


# Three broadleaves: branchy and open, tall in tiers, and one round of puffs; two birches, branchy and tall.
BRANCHY = ((92, 58, 5),
           [(0, 60, -10, 40, 3.5, 2), (0, 60, 9, 44, 3.5, 2), (-1, 52, 3, 28, 3, 1.5), (-10, 42, -16, 36, 2, 1)],
           [(3, 22, 10, 8), (-11, 34, 9, 7), (12, 38, 10, 8), (-18, 42, 7, 6), (-2, 40, 7, 6), (16, 50, 7, 5)])
TIERS = ((92, 60, 5),
         [(0, 62, -11, 50, 3, 1.5), (0, 62, 10, 52, 3, 1.5), (0, 62, 0, 26, 4, 2), (0, 44, -9, 34, 2.5, 1.2),
          (0, 42, 9, 36, 2.5, 1.2)],
         [(0, 18, 11, 9), (-10, 34, 10, 8), (10, 33, 10, 8), (-12, 52, 9, 7), (12, 53, 9, 7), (0, 44, 8, 6)])
ROUND = ((88, 66, 6),
         [(0, 66, -6, 54, 3, 2), (0, 66, 6, 55, 3, 2)],
         [(-14, 54, 9, 7), (14, 54, 9, 7), (0, 58, 9, 6), (-9, 42, 10, 8), (9, 41, 10, 8), (0, 30, 11, 9),
          (-17, 46, 7, 6), (17, 46, 7, 6), (0, 46, 9, 7)])
BIRCH_BRANCHY = ((94, 48, 3),
                 [(0, 52, -9, 34, 2.5, 1), (0, 56, 8, 40, 2.5, 1), (0, 50, 1, 20, 2.5, 1)],
                 [(1, 18, 8, 7), (-10, 32, 8, 6), (9, 38, 8, 6), (-4, 46, 6, 5), (12, 52, 6, 5)])
BIRCH_TALL = ((94, 54, 3),
              [(0, 56, -8, 44, 2, 1), (0, 56, 8, 46, 2, 1), (0, 56, 0, 18, 3, 1.5)],
              [(0, 14, 8, 7), (-8, 26, 8, 6), (8, 28, 8, 6), (-9, 42, 7, 6), (9, 44, 7, 6), (0, 34, 7, 6)])


def main(folder):
    os.makedirs(folder, exist_ok=True)
    rock = load_module("look_rock")
    palms1 = load_module("look_palms")
    p2 = load_module("look_palms2")
    p3 = load_module("look_palms3")
    raw, _ = p2.pieces(p2.grid())
    parts, _ = p2.snapped(raw)

    def only(rgb, mask):
        ys, xs = np.nonzero(mask)
        return rgb[ys.min():ys.max() + 1, xs.min():xs.max() + 1], mask[ys.min():ys.max() + 1, xs.min():xs.max() + 1]

    patch = only(parts[0][0], p2.patch_of(*parts[0]))
    trees = [("branchy", tree(BRANCHY, BROAD, ta.BROAD_BARK, "broadleaf", 1)),
             ("in tiers", tree(TIERS, BROAD, ta.BROAD_BARK, "broadleaf", 2)),
             ("round", tree(ROUND, BROAD, ta.BROAD_BARK, "broadleaf", 3)),
             ("birch, branchy", tree(BIRCH_BRANCHY, BIRCH, ta.BIRCH_BARK, "birch", 4)),
             ("birch, tall", tree(BIRCH_TALL, BIRCH, ta.BIRCH_BARK, "birch", 5))]
    placed = [(name, ta.patched(rgb, on, *patch)) for name, (rgb, on) in trees]
    palms = [(n, (rgb, on)) for n, (rgb, on, _) in zip(p3.NAMES, p3.made(0.6))]
    cell, Hrow = 96, 124
    W = cell * 5
    sheet = np.zeros((Hrow * 2, W, 3))
    for r, line in enumerate((placed, palms)):
        sub = rock.our_grass(W, Hrow, seed=21 + r)
        for k, (name, (rgb, on)) in enumerate(line):
            h, w = on.shape
            ox, oy = k * cell + (cell - w) // 2, Hrow - 4 - h
            palms1.shadow_of(sub, rgb, on, ox, oy, oy + h - 6)
            palms1.lay(sub, rgb, on, ox, oy)
        sheet[r * Hrow:(r + 1) * Hrow] = sub
    im = ta.to_image(sheet, 3)
    for r, line in enumerate((placed, palms)):
        for k, (name, _) in enumerate(line):
            ta.label(im, name, k * cell * 3 + 6, r * Hrow * 3 + 4)
    im.save(os.path.join(folder, "trees-puffs.png"))
    for i in (0, 2, 3):
        name, (rgb, on) = placed[i]
        h, w = on.shape
        img = rock.our_grass(w + 20, h + 6, seed=i)
        palms1.shadow_of(img, rgb, on, 6, 3, 3 + h - 6)
        palms1.lay(img, rgb, on, 6, 3)
        im = ta.to_image(img, 6)
        ta.label(im, name, 6, 4)
        im.save(os.path.join(folder, f"tree-puffs-{i + 1}.png"))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "trees-puffs"))
