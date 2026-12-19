# The birch from the picture licensed to the owner, its gaps worked on (the owner, 19 December 2026: "Regular tree perfect!
# For the birch, the holes in the tree are a tad too unrealistic and look copied up for some of them! ... iterate on this
# part specifically!"). Looks only (docs/art/process.md, "Looks first"); the rest is look_trees_licensed.py.
#
# What was wrong: every version had the picture's one gap, in the same place, with the same branch; stretching a crown laid
# its branch in twice; and in gold or amber the gap's darkest greens became a brown cave.
#
# How the picture's gap is drawn, read at its own pixels: it is no hole. It is the crown's own leaves gone two or three
# tones darker in a pocket, the leaf pattern still there in the dark (its darkest greens with a few mid ones among them),
# its rim ragged where lit leaves in front lie over it; a pale limb of the birch crosses it on a slant, broken where leaves
# hang in front, and a stub of another shows on the far side.
#
# So, here: the picture's gap is first filled with leaves of its own crown (copied from below it, where the leaves are of
# the same light, along a ragged rim), so every version starts from a whole crown. Stretching happens then, with nothing to
# lay in twice. Then each version's gaps are made: where, how big, how many (none to two), and whether a limb crosses one
# on a slant or the trunk goes up into it and forks, all from the version's own numbers. A gap darkens the leaves in it by
# their rank in the crown's own ramp, so it is the same in any colour, and in a light ramp it never goes to the darkest.
#
#   python3 -I tools/mockups/look_birch.py [out folder]

import importlib.util
import math
import os
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


lic = load_module("look_trees_licensed")
lv = lic.lv


def is_leaf(c):
    """A leaf of any colour: not the birch's bark, which is grey to blue (its blue at least its green), nor a grey mark."""
    r, g, b = c
    return b < g - 2 and max(r, g, b) - min(r, g, b) > 25


lic.is_leaf = is_leaf
h, hexc = lv.h, lv.hexc

# The birch's bark from the picture, light to dark.
BARK = {"white": hexc("#cdd2e6"), "pale": hexc("#b3b9d1"), "mid": hexc("#8b93af"), "shade": hexc("#6d758d"),
        "dark": hexc("#434965"), "mark": hexc("#1b2033")}


def leaf_ranks(rgb, on):
    """The crown's greens, dark to light, and each pixel's rank among them (-1 where no leaf)."""
    greens = sorted({tuple(rgb[y, x]) for y in range(rgb.shape[0]) for x in range(rgb.shape[1]) if on[y, x] and lic.is_leaf(rgb[y, x])},
                    key=lambda c: 0.3 * c[0] + 0.59 * c[1] + 0.11 * c[2])
    rank = -np.ones(on.shape, dtype=int)
    for i, g in enumerate(greens):
        rank[(rgb == np.array(g)).all(-1) & on] = i
    return [np.array(g, dtype=float) for g in greens], rank


def filled(rgb, on):
    """The picture's birch with its gap filled by leaves of its own crown, copied from below it along a ragged rim."""
    rgb, on = rgb.copy(), on.copy()
    cx, cy, rx, ry = 22.5, 23.0, 13.5, 10.5
    src = rgb.copy()
    src_on = on.copy()
    bottom, _ = lic.crown_rows(src, src_on)
    for y in range(rgb.shape[0]):
        for x in range(rgb.shape[1]):
            if y > bottom - 2:
                continue
            e = ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2 + (h(x // 2, y // 2, 701) - 0.5) * 0.35
            if e > 1:
                continue
            for dx, dy in ((2, 13), (-3, 12), (4, -13), (0, 14)):
                sx, sy = x + dx, y + dy
                if 0 <= sx < rgb.shape[1] and 0 <= sy < bottom - 1 and src_on[sy, sx] and lic.is_leaf(src[sy, sx]):
                    # never copy from the gap itself
                    if ((sx - cx) / rx) ** 2 + ((sy - cy) / ry) ** 2 <= 1.15:
                        continue
                    rgb[y, x] = src[sy, sx]
                    on[y, x] = True
                    break
    return rgb, on


def seg_dist(x, y, a, b):
    """From (x, y) to the segment a-b: the distance, and how far along it (0 to 1) the nearest point is."""
    vx, vy = b[0] - a[0], b[1] - a[1]
    t = max(0.0, min(1.0, ((x - a[0]) * vx + (y - a[1]) * vy) / max(1e-6, vx * vx + vy * vy)))
    return math.hypot(x - a[0] - vx * t, y - a[1] - vy * t), t


def gap(rgb, on, kind, seed, floor_rank, trunk_x, crown_foot, crown_top, side, depth=3.0, scale=1.0):
    """A gap where the birch's limbs show, as the picture's is drawn: the limbs are laid first, grown from the trunk's line
    inside the crown; the gap is the shade round them (a band along each limb, wider toward its outer end, its rim ragged
    by whole leaf clusters), where the leaves go darker by their rank, so the leaf pattern stays in the dark; then the
    limbs are drawn where the gap is deep, broken here and there by a leaf in front. The lower part of a limb is hidden in
    leaves, so it comes out of the crown, never floats."""
    greens, rank = leaf_ranks(rgb, on)
    n = len(greens)
    out = rgb.copy()
    rnd = lambda k: h(seed, k, 720)
    height = crown_foot - crown_top
    limbs = []  # each: (points, width at start, width at end, from which share of its length it may be seen)
    if kind == "limb":
        s0 = (trunk_x + side * 1.0, crown_foot - height * (0.18 + 0.1 * rnd(1)))
        reach = (8 + 5 * rnd(2)) * scale
        rise = (13 + 6 * rnd(3)) * scale
        bend = (rnd(4) - 0.5) * 4
        m = (s0[0] + side * reach * 0.45 + bend, s0[1] - rise * 0.5)
        e = (s0[0] + side * reach, s0[1] - rise)
        limbs.append(([s0, m, e], 3.6, 1.8, 0.3))
        # a twig off it, short, more upright, at a point along its upper half
        t = 0.55 + 0.2 * rnd(5)
        p = (m[0] + (e[0] - m[0]) * (t - 0.5) * 2, m[1] + (e[1] - m[1]) * (t - 0.5) * 2)
        limbs.append(([p, (p[0] - side * (1.5 + 2 * rnd(6)), p[1] - (4 + 2 * rnd(7)))], 1.8, 1.0, 0.0))
    elif kind == "fork":
        f = (trunk_x + (rnd(1) - 0.5) * 2, crown_foot - height * (0.3 + 0.08 * rnd(2)))
        limbs.append(([(trunk_x, crown_foot - 1), f], 3.6, 3.0, 0.55))
        for k, sgn in enumerate((-1, 1)):
            reach = (5 + 5 * rnd(10 + k)) * scale
            rise = (9 + 6 * rnd(12 + k)) * scale
            mid = (f[0] + sgn * reach * 0.5 + (rnd(14 + k) - 0.5) * 2, f[1] - rise * 0.5)
            limbs.append(([f, mid, (f[0] + sgn * reach, f[1] - rise)], 2.8, 1.4, 0.0))
    else:  # a twig high in the crown, a little gap round it
        a = (trunk_x + side * (6 + 4 * rnd(1)) * scale, crown_top + height * (0.3 + 0.15 * rnd(2)))
        limbs.append(([a, (a[0] + side * 3 * scale, a[1] - 5 * scale)], 2.2, 1.2, 0.0))

    # The gap: a band round each limb's seen part, wider toward its outer end, ragged by whole leaf clusters.
    strength = np.zeros(on.shape)
    for y in range(rgb.shape[0]):
        for x in range(rgb.shape[1]):
            if rank[y, x] < 0 or y > crown_foot - 3:
                continue
            best = 0.0
            for points, w0, w1, seen in limbs:
                total = len(points) - 1
                for i, (a, b) in enumerate(zip(points, points[1:])):
                    d, t = seg_dist(x, y, a, b)
                    along = (i + t) / total
                    if along < seen:
                        continue
                    band = (2.5 + 3.5 * along) * scale
                    rag = (h((x + (y // 2)) // 3, y // 2, seed + 721) - 0.5) * 2.2
                    best = max(best, min(1.0, (band + rag - d) / 2.5))
            if best <= 0:
                continue
            r = rank[y, x]
            if r >= n - 1 and best < 0.5:
                continue
            drop = int(round(best * depth + (h(x, y, seed + 711) - 0.5) * 0.9))
            out[y, x] = greens[max(floor_rank, r - drop)]
            strength[y, x] = best
    greens, rank = leaf_ranks(out, on)

    def bark_at(x, y, u):
        # in the crown's shade: mid and shaded more than pale
        c = BARK["white"] if u < 0.2 else BARK["pale"] if u < 0.5 else BARK["mid"] if u < 0.8 else BARK["shade"]
        if h(x, y // 2, seed + 712) < 0.12:
            c = BARK["mark"] if h(x, y, seed + 713) < 0.5 else BARK["dark"]
        return c

    for points, w0, w1, seen in limbs:
        total = sum(math.hypot(b[0] - a[0], b[1] - a[1]) for a, b in zip(points, points[1:]))
        done = 0.0
        for a, b in zip(points, points[1:]):
            seg = math.hypot(b[0] - a[0], b[1] - a[1])
            steps = int(seg * 2) + 1
            for i in range(steps + 1):
                t = i / steps
                x, y = a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t
                w = w0 + (w1 - w0) * (done + seg * t) / max(1e-6, total)
                ww = max(1, int(round(w)))
                for k in range(ww):
                    qx, qy = int(round(x + k - (ww - 1) / 2)), int(round(y))
                    if not (0 <= qx < out.shape[1] and 0 <= qy < out.shape[0]) or rank[qy, qx] < 0:
                        continue
                    if strength[qy, qx] < 0.35 or rank[qy, qx] > len(greens) // 2:
                        continue
                    # a leaf in front, now and then: a whole cluster across the limb
                    if h((qx + qy // 2) // 3, qy // 2, seed + 722) < 0.14:
                        continue
                    out[qy, qx] = bark_at(qx, qy, (k + 0.5) / ww)
            done += seg
    return out


def birch_versions(rgb, on):
    base, base_on = filled(rgb, on)
    bottom, _ = lic.crown_rows(base, base_on)
    w = base.shape[1]
    left, right = w // 4, w - w // 4
    mid_crown = bottom // 2
    trunk_mid = (bottom + base.shape[0]) // 2

    def shape(name, r, o):
        if name == "wide":
            r, o = lic.widen(r, o, 3, right)
            return lic.widen(r, o, 3, left)
        if name == "tall-crown":
            return lic.stretch_rows(r, o, 6, mid_crown)
        if name == "tall-trunk":
            return lic.stretch_rows(r, o, 6, trunk_mid)
        if name == "small":
            r, o = lic.narrow(r, o, 3, right - 3)
            r, o = lic.narrow(r, o, 3, left)
            return lic.shrink_rows(r, o, 4, mid_crown)
        return r, o

    # (name, shape, colour, gaps: each (kind, side, depth, scale))
    plan = [
        ("exact", None, None, None),
        ("spring", "same", "spring", [("limb", -1, 2.6, 1.0)]),
        ("lime", "same", "lime", [("limb", 1, 2.4, 0.9)]),
        ("gold", "same", "gold", [("fork", 1, 2.4, 1.0)]),
        ("taller-trunk", "tall-trunk", None, [("limb", 1, 3.0, 1.0)]),
        ("wider-crown", "wide", None, [("fork", -1, 3.0, 1.1), ("twig", 1, 2.0, 1.0)]),
        ("taller-crown", "tall-crown", None, [("limb", -1, 3.0, 1.15)]),
        ("amber", "same", "amber", [("twig", 1, 2.2, 1.0), ("twig", -1, 2.0, 0.8)]),
        ("spring-small", "small", "spring", []),
        ("gold-tall", "tall-trunk", "gold", [("limb", -1, 2.4, 1.0)]),
    ]
    out = []
    for i, (name, form, colour, gaps) in enumerate(plan):
        if form is None:
            out.append((name, rgb, on))
            continue
        r, o = shape(form, base, base_on)
        b, (t0, t1) = lic.crown_rows(r, o)
        top = min(y for y in range(r.shape[0]) if o[y].any())
        if colour:
            r = lic.recolour(r, o, lic.RAMPS[colour])
        light = colour in ("gold", "amber", "lime", "spring")
        for k, (kind, side, depth, scale) in enumerate(gaps):
            r = gap(r, o, kind, 9000 + i * 31 + k * 7, 1 if light else 0, (t0 + t1) / 2, b, top, side, depth, scale)
        out.append((name, r, o))
    return out


def main(folder):
    os.makedirs(folder, exist_ok=True)
    trees = lic.load()
    rgb, on = trees["birch"]
    versions = birch_versions(rgb, on)
    for i, t in enumerate(versions):
        lic.scene([t], 1, 5).save(os.path.join(folder, f"birch2-{i + 1:02d}-{t[0]}.png"))
    lic.scene(versions, 5, 3).save(os.path.join(folder, "birch2.png"))
    base, base_on = filled(rgb, on)
    lic.scene([("exact", rgb, on), ("filled", base, base_on)], 2, 5).save(os.path.join(folder, "birch2-filled.png"))
    print("look_birch:", [t[0] for t in versions])


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "trees"))
