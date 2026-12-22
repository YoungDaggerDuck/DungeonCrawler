# The birch in versions that differ a little (the owner, 19 December 2026, of the picture's birch and its gap filled:
# "Love these two! Work with versions that have MINOR changes to leaves and holes and leaf color!"). Looks only
# (docs/art/process.md, "Looks first"); the birch and its filling are look_birch.py's.
#
# Three small changes, mixed differently in each version:
#   - leaves: a few patches of the crown laid over with leaves from elsewhere in it, where the light is the same, along a
#     ragged rim, so the clusters fall a little differently and nothing is drawn anew;
#   - the gap: none, the picture's own, or the picture's own moved a few pixels or made fainter. It is moved as it is drawn:
#     how much darker each leaf of it is than the filled crown there (in ranks of the crown's greens) and its limbs' own
#     pixels, laid at the new place;
#   - the green: turned a few degrees toward yellow or blue, a little lighter or darker, a little more or less vivid.
#
#   python3 -I tools/mockups/look_birch_minor.py [out folder]

import colorsys
import importlib.util
import os
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
spec = importlib.util.spec_from_file_location("look_birch", os.path.join(HERE, "look_birch.py"))
lb = importlib.util.module_from_spec(spec)
spec.loader.exec_module(lb)
lic, lv = lb.lic, lb.lv
h = lv.h


def gap_of(exact, filled_rgb, on):
    """The picture's gap as a change to its filled crown: for each pixel, how many ranks darker, or the limb's pixel."""
    greens, rank_f = lb.leaf_ranks(filled_rgb, on)
    index = {tuple(int(v) for v in g): i for i, g in enumerate(greens)}
    change = {}
    for y in range(on.shape[0]):
        for x in range(on.shape[1]):
            a, b = tuple(int(v) for v in exact[y, x]), tuple(int(v) for v in filled_rgb[y, x])
            if not on[y, x] or a == b:
                continue
            if lb.is_leaf(exact[y, x]) and a in index and rank_f[y, x] >= 0:
                change[(x, y)] = ("darker", rank_f[y, x] - index[a])
            elif not lb.is_leaf(exact[y, x]):
                change[(x, y)] = ("limb", exact[y, x])
    return change


def lay_gap(rgb, on, change, dx, dy, strength=1.0, limbs=True):
    greens, rank = lb.leaf_ranks(rgb, on)
    out = rgb.copy()
    for (x, y), (what, v) in change.items():
        qx, qy = x + dx, y + dy
        if not (0 <= qx < on.shape[1] and 0 <= qy < on.shape[0]) or rank[qy, qx] < 0:
            continue
        if what == "darker":
            d = int(round(v * strength))
            out[qy, qx] = greens[max(0, min(len(greens) - 1, rank[qy, qx] - d))]
    if limbs:
        for (x, y), (what, v) in change.items():
            qx, qy = x + dx, y + dy
            if what == "limb" and 0 <= qx < on.shape[1] and 0 <= qy < on.shape[0] and rank[qy, qx] >= 0:
                out[qy, qx] = v
    return out


def shuffle_leaves(rgb, on, seed, patches=4):
    """A few patches of the crown laid over with leaves from elsewhere in it, of the same light, along a ragged rim."""
    greens, rank = lb.leaf_ranks(rgb, on)
    out = rgb.copy()
    H, W = on.shape
    leafy = rank >= 0

    def inner(x, y, r):
        return all(0 <= x + i < W and 0 <= y + j < H and leafy[y + j, x + i] for i in (-r, 0, r) for j in (-r, 0, r))

    def mean_rank(x, y):
        return np.mean([rank[y + j, x + i] for i in range(-3, 4) for j in range(-2, 3)])

    done = 0
    for k in range(60):
        if done >= patches:
            break
        tx, ty = int(h(seed, k, 801) * W), int(h(seed, k, 802) * H)
        if not inner(tx, ty, 5):
            continue
        want = mean_rank(tx, ty)
        best = None
        for j in range(40):
            sx, sy = int(h(seed + k, j, 803) * W), int(h(seed + k, j, 804) * H)
            if abs(sx - tx) + abs(sy - ty) < 8 or not inner(sx, sy, 5):
                continue
            d = abs(mean_rank(sx, sy) - want)
            if best is None or d < best[0]:
                best = (d, sx, sy)
        if best is None or best[0] > 0.35:
            continue
        _, sx, sy = best
        for j in range(-3, 4):
            for i in range(-4, 5):
                rag = (h((tx + i + (ty + j) // 2) // 3, (ty + j) // 2, seed + 805) - 0.5) * 0.5
                if (i / 4.5) ** 2 + (j / 3.5) ** 2 > 1 + rag:
                    continue
                if leafy[ty + j, tx + i] and leafy[sy + j, sx + i]:
                    out[ty + j, tx + i] = rgb[sy + j, sx + i]
        done += 1
    return out


def shade(rgb, on, hue_deg=0.0, light=0.0, vivid=0.0):
    """Every green of the crown turned a little: its hue by degrees, its lightness and its saturation by shares."""
    out = rgb.copy()
    seen = {}
    for y in range(on.shape[0]):
        for x in range(on.shape[1]):
            if not on[y, x] or not lb.is_leaf(rgb[y, x]):
                continue
            key = tuple(int(v) for v in rgb[y, x])
            if key not in seen:
                hh, ll, ss = colorsys.rgb_to_hls(*(v / 255 for v in key))
                hh = (hh + hue_deg / 360) % 1
                ll = min(1, max(0, ll * (1 + light)))
                ss = min(1, max(0, ss * (1 + vivid)))
                seen[key] = np.array(colorsys.hls_to_rgb(hh, ll, ss)) * 255
            out[y, x] = seen[key]
    return out


def versions():
    trees = lic.load()
    exact, on = trees["birch"]
    filled_rgb, f_on = lb.filled(exact, on)
    change = gap_of(exact, filled_rgb, on)
    # (name, gap: None, or (dx, dy, strength, limbs), leaves shuffled (seed or None), hue, light, vivid)
    plan = [
        ("exact", "exact", None, 0, 0, 0),
        ("filled", None, None, 0, 0, 0),
        ("gap-left-yellower", (-4, -2, 1.0, True), 11, 8, 0.03, 0.05),
        ("no-gap-bluer", None, 12, -8, 0.0, -0.05),
        ("gap-right-faint", (5, 1, 0.65, True), 13, 0, 0, 0),
        ("no-gap-fresh", None, 14, 5, 0.07, 0.1),
        ("gap-deeper-green", (0, 0, 1.0, True), 15, -3, -0.06, 0.05),
        ("gap-low-yellower", (-3, 5, 0.9, True), 16, 10, 0.0, 0.08),
        ("no-gap-leaves", None, 17, 0, 0, 0),
        ("shade-only-lighter", (2, -1, 0.7, False), 18, 3, 0.05, 0),
    ]
    out = []
    for name, gap, leaves, hue, light, vivid in plan:
        if gap == "exact":
            out.append((name, exact, on))
            continue
        r = filled_rgb.copy()
        if leaves is not None:
            r = shuffle_leaves(r, on, 9100 + leaves * 13)
        if gap is not None:
            dx, dy, s, limbs = gap
            r = lay_gap(r, on, change, dx, dy, s, limbs)
        if hue or light or vivid:
            r = shade(r, on, hue, light, vivid)
        out.append((name, r, on))
    return out


def main(folder):
    os.makedirs(folder, exist_ok=True)
    vs = versions()
    for i, t in enumerate(vs):
        lic.scene([t], 1, 5).save(os.path.join(folder, f"birch3-{i + 1:02d}-{t[0]}.png"))
    lic.scene(vs, 5, 3).save(os.path.join(folder, "birch3.png"))
    print("look_birch_minor:", [t[0] for t in vs])


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "trees"))
