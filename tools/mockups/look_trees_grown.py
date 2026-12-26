# Trees grown from the owner's own crowns: mock-ups only (20 December 2026, 10:02-10:04, after variants that only squeezed
# the crowns: "Be a bit more creative please. Also different tallness, etc." ... "Try again in max mode! Really research
# and make it good!").
#
# Each kind keeps the leaves the owner chose (look_trees_final.kinds): the jungle tree's are the first tree's, the regular
# tree's the third tree's smaller leaves in the second tree's dark greens, the birch's the second tree's crown in our birch
# greens on its trunk; all with the softer outline.
#
# A new crown is grown from the chosen one by texture by numbers, after image quilting (Efros and Freeman, "Image Quilting
# for Texture Synthesis and Transfer", 2001) guided as in image analogies (Hertzmann and others, 2001):
#   - the guide of a crown, at each pixel: its light (the crown's own lightness, softened and ranked, 0 to 1), how far it is
#     inside the crown's edge (or outside it), and which way the edge faces there;
#   - a new crown is planned as lobes (round lumps of leaves), laid back to front, and round its edge small clumps three to
#     four and a half pixels across about six apart, as the owner's outlines are made (`scallops`); each lit as a ball from
#     the upper left, the crown lighter toward its top; its guide is worked out from that plan the same way (`plan_guide`);
#   - the new crown is then laid as tiles eight pixels square, overlapping three, each cut whole from the chosen crown where
#     its guide is nearest the plan's and its overlap nearest what is already laid, among the nearest a few chosen by
#     chance; where two tiles overlap they meet along the seam where they differ least (`quilt`). Tiles carry their edge
#     too, so the new crown's outline is the chosen crown's outline, lobe by lobe;
#   - lone pixels and pinholes are tidied, and any pixel on the edge that is not a tone of the chosen crown's edge takes
#     its outline tone.
# Every pixel is the owner's; the shape is new. A trunk is the owner's too: longer or shorter by rows of its straight
# middle (`trunk_rows`), thinner by seams (`carve`).
#
# Not chosen (10:11, the owner): "you need to iterate and view the leaf structures in their whole. The new ones are not
# nearly as good as original ones! And the silhouettes nowhere near as good. Too "shapey" now like circles, etc. Not
# natural". Tiles eight pixels square cut the owner's leaf bursts apart, and the planned lobes drew round outlines; the next
# study is look_trees_bursts.py, the bursts moved whole.
#
#   python3 -I tools/mockups/look_trees_grown.py [folder]      (build/mockups/trees-grown by default)

import importlib.util
import math
import os
import sys

import numpy as np
from scipy import ndimage

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


fin = load_module("look_trees_final")
own, ta = fin.own, fin.ta
LUM = fin.LUM
N4 = ((1, 0), (-1, 0), (0, 1), (0, -1))
LIGHT = np.array([-0.45, -0.68, 0.58])
LIGHT = LIGHT / np.linalg.norm(LIGHT)
PAD = 6
# how much each part of the guide counts: the light, the depth inside the edge, the edge's facing
WL, WD, WN = 3.0, 1.4, 1.0


def ranked(values, mask):
    """Each value in the mask as its rank among them, 0 to 1."""
    out = np.zeros(values.shape)
    v = values[mask]
    order = np.argsort(np.argsort(v, kind="stable"), kind="stable")
    out[mask] = order / max(1, len(v) - 1)
    return out


def signed_depth(mask):
    inside = ndimage.distance_transform_cdt(np.pad(mask, 1), metric="taxicab")[1:-1, 1:-1]
    outside = ndimage.distance_transform_cdt(np.pad(~mask, 1), metric="taxicab")[1:-1, 1:-1]
    return np.where(mask, inside, -outside).astype(float)


def guide(light, mask):
    """The guide: light (0 to 1, carried a little past the edge), depth inside the edge (-3 to 4), the edge's facing."""
    D = np.clip(signed_depth(mask), -3, 4)
    soft = ndimage.gaussian_filter(mask.astype(float), 1.5)
    gy, gx = np.gradient(soft)
    n = np.hypot(gx, gy) + 1e-6
    fade = np.exp(-np.clip(D, 0, None) / 1.5)
    # light outside the crown: the light of the nearest pixel inside, so a tile across the edge is matched on both sides
    idx = ndimage.distance_transform_edt(~mask, return_distances=False, return_indices=True)
    L = light[idx[0], idx[1]]
    return np.stack([L * WL, D / 2 * WD, -gx / n * fade * WN, -gy / n * fade * WN], -1)


def source_of(rgb, on):
    """A chosen crown made ready: padded, the bark showing inside it filled with the leaves beside it, and its guide."""
    rgb = np.pad(rgb, ((PAD, PAD), (PAD, PAD), (0, 0)))
    on = np.pad(on, PAD)
    green = np.zeros_like(on)
    for y, x in zip(*np.nonzero(on)):
        r, g, b = rgb[y, x]
        green[y, x] = g > r + 6 and g >= b - 6
    if (on & ~green).any():
        idx = ndimage.distance_transform_edt(~green, return_distances=False, return_indices=True)
        fill = on & ~green
        rgb[fill] = rgb[idx[0][fill], idx[1][fill]]
    lum = rgb @ LUM
    soft = ndimage.gaussian_filter(lum * on, 2.0) / np.maximum(ndimage.gaussian_filter(on.astype(float), 2.0), 1e-3)
    light = ranked(soft, on)
    return rgb, on, guide(light, on)


def scallops(lobes, H, W, rng, period=6.0, radius=(3.0, 4.5)):
    """Small round clumps round a planned crown's edge, about `period` apart and a pixel out, as the owner's crowns have:
    their outline is made of small lobes on the big ones."""
    win = np.zeros((H, W), bool)
    for cx, cy, rx, ry in lobes:
        yy, xx = np.mgrid[0:H, 0:W]
        win |= ((xx + 0.5 - cx) / rx) ** 2 + ((yy + 0.5 - cy) / ry) ** 2 <= 1
    edge = win & ~ndimage.binary_erosion(win)
    soft = ndimage.gaussian_filter(win.astype(float), 1.5)
    gy, gx = np.gradient(soft)
    pts = list(zip(*np.nonzero(edge)))
    rng.shuffle(pts)
    chosen = []
    for y, x in pts:
        if all((y - a) ** 2 + (x - b) ** 2 >= period * period for a, b in chosen):
            chosen.append((y, x))
    out = []
    for y, x in chosen:
        n = math.hypot(gx[y, x], gy[y, x]) + 1e-6
        ox, oy = -gx[y, x] / n, -gy[y, x] / n
        r = rng.uniform(*radius)
        out.append((x + 0.5 + ox * 1.2, y + 0.5 + oy * 1.2, r, r * 0.9))
    return out


def plan_guide(lobes, H, W):
    """A planned crown: lobes (cx, cy, rx, ry) laid back to front, each lit as a ball from the upper left, the crown
    lighter toward its top; gives its mask and its guide."""
    win = -np.ones((H, W), int)
    nx = np.zeros((H, W))
    ny = np.zeros((H, W))
    nz = np.zeros((H, W))
    for i, (cx, cy, rx, ry) in enumerate(lobes):
        for y in range(max(0, int(cy - ry) - 1), min(H, int(cy + ry) + 2)):
            for x in range(max(0, int(cx - rx) - 1), min(W, int(cx + rx) + 2)):
                u, v = (x + 0.5 - cx) / rx, (y + 0.5 - cy) / ry
                r2 = u * u + v * v
                if r2 <= 1:
                    win[y, x] = i
                    nx[y, x], ny[y, x], nz[y, x] = u, v, math.sqrt(1 - r2)
    mask = win >= 0
    shade = nx * LIGHT[0] + ny * LIGHT[1] + nz * LIGHT[2]
    ys, xs = np.nonzero(mask)
    y0, y1, x0, x1 = ys.min(), ys.max(), xs.min(), xs.max()
    yy, xx = np.mgrid[0:H, 0:W]
    shade = 1.25 * shade + 0.5 * (1 - (yy - y0) / max(1, y1 - y0)) - 0.15 * (xx - x0) / max(1, x1 - x0)
    light = ranked(ndimage.gaussian_filter(shade * mask, 0.8) / np.maximum(ndimage.gaussian_filter(mask * 1.0, 0.8), 1e-3), mask)
    return mask, guide(light, mask)


def windows(a, P):
    w = np.lib.stride_tricks.sliding_window_view(a, (P, P), axis=(0, 1))  # (Hc, Wc, C, P, P)
    Hc, Wc = w.shape[:2]
    return np.ascontiguousarray(w.transpose(0, 1, 3, 4, 2)).reshape(Hc * Wc, P * P, -1), Hc, Wc


def min_cut(err, axis):
    """The path of least error across an overlap: down it (axis 0) or along it (axis 1); gives, for each row (or column),
    the first index on the new tile's side."""
    E = err if axis == 0 else err.T
    R, C = E.shape
    cost = E.copy()
    back = np.zeros((R, C), int)
    for r in range(1, R):
        for c in range(C):
            lo, hi = max(0, c - 1), min(C, c + 2)
            k = lo + int(np.argmin(cost[r - 1, lo:hi]))
            back[r, c] = k
            cost[r, c] += cost[r - 1, k]
    c = int(np.argmin(cost[-1]))
    path = [c]
    for r in range(R - 1, 0, -1):
        c = back[r, c]
        path.append(c)
    return path[::-1]


def quilt(src, tmask, tguide, rng, P=8, O=3, tol=0.06, overlap_weight=1.0):
    srgb, son, sguide = src
    Sg, Hc, Wc = windows(sguide, P)
    Sc, _, _ = windows(np.concatenate([srgb / 255.0, son[..., None] * 2.0], -1), P)
    H, W = tmask.shape
    out = np.zeros((H, W, 4))
    filled = np.zeros((H, W), bool)
    step = P - O
    ys = list(range(0, max(1, H - P + 1), step))
    if ys[-1] != H - P:
        ys.append(H - P)
    xs = list(range(0, max(1, W - P + 1), step))
    if xs[-1] != W - P:
        xs.append(W - P)
    depth = tguide[..., 1] / WD * 2
    for ty in ys:
        for tx in xs:
            if depth[ty:ty + P, tx:tx + P].max() < -2:
                continue
            tg = tguide[ty:ty + P, tx:tx + P].reshape(P * P, -1)
            cost = ((Sg - tg[None]) ** 2).sum((1, 2))
            f = filled[ty:ty + P, tx:tx + P].reshape(P * P)
            if f.any():
                tc = out[ty:ty + P, tx:tx + P].reshape(P * P, 4)
                cost = cost + overlap_weight * (((Sc - tc[None]) ** 2).sum(2) * f[None]).sum(1)
            best = cost.min()
            pick = np.nonzero(cost <= best + tol * (abs(best) + 1e-3))[0]
            k = int(rng.choice(pick))
            tile = Sc[k].reshape(P, P, 4)
            old = filled[ty:ty + P, tx:tx + P]
            keep = np.zeros((P, P), bool)
            cur = out[ty:ty + P, tx:tx + P]
            err = ((tile - cur) ** 2).sum(2)
            if old[:, :O].any():
                path = min_cut(np.where(old[:, :O], err[:, :O], 0), 0)
                for r, c in enumerate(path):
                    keep[r, :c] = True
            if old[:O, :].any():
                path = min_cut(np.where(old[:O, :], err[:O, :], 0), 1)
                for c, r in enumerate(path):
                    keep[:r, c] = True
            keep &= old
            region = out[ty:ty + P, tx:tx + P]
            region[~keep] = tile[~keep]
            filled[ty:ty + P, tx:tx + P] = True
    rgb = np.round(out[..., :3] * 255)
    on = out[..., 3] > 1.0
    return rgb, on


def tidy(rgb, on, tmask, edge_tones):
    """Pixels with no neighbour and stray bits away (a leaf tip a pixel wide stays: the owner's edges have them), pinholes
    filled, nothing far past the plan; any pixel on the edge that is not a tone of the chosen crown's edge takes its
    outline tone."""
    on = on & (signed_depth(tmask) > -3)
    lab, n = ndimage.label(on)
    if n:
        sizes = ndimage.sum(on, lab, range(1, n + 1))
        keep = 1 + int(np.argmax(sizes))
        on = lab == keep
    holes = ndimage.binary_fill_holes(on) & ~on
    lab, n = ndimage.label(holes)
    for i in range(1, n + 1):
        part = lab == i
        if part.sum() <= 3:
            idx = ndimage.distance_transform_edt(~on, return_distances=False, return_indices=True)
            rgb[part] = rgb[idx[0][part], idx[1][part]]
            on = on | part
    H, W = on.shape
    lone = []
    for y, x in zip(*np.nonzero(on)):
        n8 = sum(1 for dy in (-1, 0, 1) for dx in (-1, 0, 1)
                 if (dy or dx) and 0 <= y + dy < H and 0 <= x + dx < W and on[y + dy, x + dx])
        if n8 == 0:
            lone.append((y, x))
    for y, x in lone:
        on[y, x] = False
    outline = np.array(edge_tones[0], float)
    allowed = {tuple(t) for t in edge_tones}
    for y, x in zip(*np.nonzero(on)):
        if any(not (0 <= y + dy < H and 0 <= x + dx < W) or not on[y + dy, x + dx] for dy, dx in N4):
            if tuple(rgb[y, x]) not in allowed:
                rgb[y, x] = outline
    return rgb, on


def edge_tones_of(rgb, on, most=3):
    H, W = on.shape
    count = {}
    for y, x in zip(*np.nonzero(on)):
        if any(not (0 <= y + dy < H and 0 <= x + dx < W) or not on[y + dy, x + dx] for dy, dx in N4):
            t = tuple(rgb[y, x])
            count[t] = count.get(t, 0) + 1
    return [np.array(t) for t, _ in sorted(count.items(), key=lambda kv: -kv[1])[:most]]


def grow(src, edge_tones, lobes, seed):
    """A crown grown from the chosen one to a plan of lobes (in pixels about its middle)."""
    xs = [cx - rx for cx, cy, rx, ry in lobes] + [cx + rx for cx, cy, rx, ry in lobes]
    ys = [cy - ry for cx, cy, rx, ry in lobes] + [cy + ry for cx, cy, rx, ry in lobes]
    x0, y0 = math.floor(min(xs)) - PAD - 4, math.floor(min(ys)) - PAD - 4
    W, H = math.ceil(max(xs)) - x0 + PAD + 4, math.ceil(max(ys)) - y0 + PAD + 4
    placed = [(cx - x0, cy - y0, rx, ry) for cx, cy, rx, ry in lobes]
    rng = np.random.default_rng(seed)
    # the small clumps go behind the big lobes: they make the edge, the big lobes keep their light
    placed = scallops(placed, H, W, rng) + placed
    tmask, tguide = plan_guide(placed, H, W)
    rgb, on = quilt(src, tmask, tguide, rng)
    rgb, on = tidy(rgb, on, tmask, edge_tones)
    ys_, xs_ = np.nonzero(on)
    sl = (slice(ys_.min(), ys_.max() + 1), slice(xs_.min(), xs_.max() + 1))
    return rgb[sl], on[sl]


def trunk_rows(rgb, on, at, n):
    """The trunk `n` rows longer (or shorter): a row of bare trunk (no grass beside it) just above the patch at its foot,
    doubled or taken out, so the trunk grows and the patch does not."""
    H, W = on.shape
    green = np.zeros_like(on)
    for y, x in zip(*np.nonzero(on)):
        r, g, b = rgb[y, x]
        green[y, x] = g > r + 6 and g >= b - 6
    bare = [y for y in range(at[1], H) if on[y].any() and not green[y].any()]
    if not bare or n == 0:
        return rgb, on
    band = max(bare)  # the lowest row of bare trunk, just above the patch
    if n > 0:
        rows = list(range(band + 1)) + [band] * n + list(range(band + 1, H))
    else:
        cut = set(sorted(bare, reverse=True)[:min(-n, max(0, len(bare) - 1))])
        rows = [r for r in range(H) if r not in cut]
    return rgb[rows], on[rows]


def tree(crown, trunk, trunk_at, trunk_len=0, thinner=0):
    """A crown on a trunk: the trunk's meeting point two rows inside the crown's foot, under its middle."""
    crgb, con = crown
    trgb, ton = trunk
    at = trunk_at
    if thinner:
        trgb, ton = fin.carve(trgb, ton, -thinner, 0)
        at = (at[0] - thinner // 2, at[1])
    if trunk_len:
        trgb, ton = trunk_rows(trgb, ton, at, trunk_len)
    H, W = con.shape
    mid = W // 2
    cols = range(max(0, mid - 4), min(W, mid + 5))
    foot = max(y for y in range(H) for x in cols if con[y, x])
    return fin.layered([(trgb, ton, mid - at[0], foot - 2 - at[1]), (crgb, con, 0, 0)])


# ---- the plans: lobes (cx, cy, rx, ry) about the crown's middle, back to front

def lobes_round(r=1.0):
    s = r
    return [(-10 * s, -13 * s, 11 * s, 10 * s), (10 * s, -14 * s, 11 * s, 10 * s), (0, -20 * s, 11 * s, 9 * s),
            (-17 * s, -1 * s, 11 * s, 10 * s), (17 * s, -2 * s, 11 * s, 10 * s), (0, -4 * s, 14 * s, 12 * s),
            (-9 * s, 9 * s, 12 * s, 9 * s), (9 * s, 9 * s, 12 * s, 9 * s)]


PLANS = {
    "regular": [
        ("tall", [(0, -30, 10, 9), (-8, -20, 11, 10), (8, -21, 11, 10), (-11, -7, 12, 11), (11, -8, 12, 11),
                  (0, -11, 12, 11), (-8, 5, 12, 10), (8, 5, 12, 10)], 6, 0, 1),
        ("broad", [(-22, -4, 12, 10), (22, -5, 12, 10), (-11, -13, 13, 11), (11, -14, 13, 11), (0, -17, 12, 10),
                   (-26, 6, 10, 8), (26, 5, 10, 8), (-10, 3, 14, 10), (11, 3, 14, 10)], -1, 0, 2),
        ("leaning", [(-10, -6, 11, 10), (6, -18, 12, 11), (20, -12, 11, 10), (-2, -5, 13, 11), (17, 1, 11, 9),
                     (4, 6, 13, 10)], 2, 0, 0),
        ("big, old", lobes_round(1.15), 4, 0, 2),
        ("young", [(0, -10, 9, 8), (-7, -2, 8, 7), (7, -2, 8, 7), (0, 3, 9, 6)], -4, 2, 1),
        ("forked crown", [(-15, -12, 13, 12), (15, -14, 13, 12), (-16, 2, 11, 9), (16, 1, 11, 9), (0, -4, 11, 10),
                          (0, 6, 12, 8)], 3, 0, 0),
    ],
    "jungle": [
        ("emergent", [(-24, -4, 11, 8), (24, -5, 11, 8), (-12, -11, 13, 9), (12, -12, 13, 9), (0, -14, 12, 9),
                      (-6, -2, 13, 8), (8, -2, 13, 8)], 12, 0, 1),
        ("drooping", [(-12, -14, 13, 11), (12, -15, 13, 11), (0, -22, 12, 9), (-24, 2, 10, 11), (24, 1, 10, 11),
                      (0, -4, 15, 12), (-12, 8, 12, 9), (12, 8, 12, 9)], 0, 0, 0),
        ("lopsided", [(-20, -18, 13, 11), (-6, -24, 11, 9), (-14, -4, 14, 12), (6, -10, 12, 11), (16, 0, 10, 9),
                      (-4, 5, 14, 9)], 2, 0, 2),
        ("bushy, low", [(-18, -6, 12, 10), (18, -7, 12, 10), (0, -12, 14, 11), (-26, 4, 10, 8), (26, 3, 10, 8),
                        (-9, 4, 14, 9), (10, 4, 14, 9)], -5, 0, 0),
        ("tall", [(0, -34, 11, 9), (-9, -24, 12, 10), (9, -25, 12, 10), (-12, -10, 13, 11), (12, -11, 13, 11),
                  (0, -14, 13, 12), (-9, 3, 12, 9), (9, 3, 12, 9)], 6, 0, 2),
        ("young", [(-4, -9, 10, 8), (6, -7, 9, 8), (0, 1, 10, 7)], -4, 2, 0),
    ],
    "birch": [
        ("slender", [(0, -32, 9, 8), (-6, -22, 10, 9), (6, -23, 10, 9), (-7, -9, 10, 10), (7, -10, 10, 10),
                     (0, -14, 10, 10), (0, 3, 11, 8)], 8, 1, 0),
        ("tall oval", [(0, -28, 11, 9), (-9, -16, 12, 11), (9, -17, 12, 11), (0, -12, 13, 12), (-8, 2, 12, 9),
                       (8, 2, 12, 9)], 4, 0, 0),
        ("leaning", [(-6, -8, 10, 9), (6, -20, 11, 10), (17, -12, 10, 9), (2, -5, 12, 10), (12, 2, 10, 8)], 3, 1, 0),
        ("young", [(0, -12, 8, 8), (-5, -2, 8, 7), (6, -3, 7, 7), (0, 2, 8, 6)], 2, 2, 0),
        ("two crowns", [(-9, -26, 9, 8), (-5, -16, 10, 9), (9, -6, 10, 9), (-6, -2, 11, 9), (4, 5, 11, 8)], 6, 0, 0),
        ("round", lobes_round(0.92), 0, 0, 0),
    ],
}


def sources_and_trunks():
    trees = fin.pieces(fin.grid("07-trees.png", 4.302, 4.316, 0.894, 3.92), 3)
    crowns = [fin.crown_mask(rgb, on) for rgb, on in trees]
    regular = fin.recolour(trees[2][0], crowns[2], fin.tones_in(trees[1][0], crowns[1]))
    greens = [ta.hexc(h) for h in ("#043523", "#0f4a34", "#23674e", "#388d5e", "#44af66", "#6cc47e")]
    bark = [ta.hexc(h) for h in ("#3e4048", "#8e9098", "#c4c6c0", "#d8dcbf", "#f0f0e6")]

    def birchy(rgb, on):
        crown = fin.crown_mask(rgb, on)
        green = np.zeros_like(on)
        for y, x in zip(*np.nonzero(on)):
            r, g, b = rgb[y, x]
            green[y, x] = g > r + 6 and g >= b - 6
        b2 = fin.recolour(rgb, crown, greens)
        barkm = on & ~green
        b2 = fin.recolour(b2, barkm, bark)
        rows = [y for y in range(on.shape[0]) if crown[y].any()]
        trunk_only = barkm.copy()
        trunk_only[:max(rows) + 1] = False
        b2 = fin.birch_marks(b2, trunk_only, ta.hexc("#2b2b30"))
        return fin.softened(b2, crown), on

    whole = {
        "jungle": (fin.softened(trees[0][0], crowns[0]), trees[0][1]),
        "regular": (fin.softened(regular, fin.crown_mask(regular, trees[2][1])), trees[2][1]),
        "birch": birchy(*trees[1]),
    }
    out = {}
    for kind, (rgb, on) in whole.items():
        (crgb, top), (trgb, bottom), at = fin.split(rgb, on)
        c, co, x0, y0 = fin.crown_box(crgb, top)
        trunks = []
        for k in range(3):
            if kind == "birch" and k != 1:
                continue
            r, o = trees[k]
            if kind == "birch":
                r, o = rgb, on
            _, (tr, tb), tat = fin.split(r, o)
            trunks.append(((tr, tb), tat))
        # this kind's own trunk first
        mine = {"jungle": 0, "regular": 2, "birch": 1}[kind]
        if kind != "birch":
            trunks = [trunks[mine]] + [t for i, t in enumerate(trunks) if i != mine]
        out[kind] = ((c, co), (rgb, on), trunks)
    return out


def main(folder):
    os.makedirs(folder, exist_ok=True)
    made = {}
    for kind, (crown, whole, trunks) in sources_and_trunks().items():
        src = source_of(*crown)
        edge = edge_tones_of(*crown)
        things = [whole]
        labels = [f"{kind}: as chosen"]
        for n, (name, lobes, tlen, thin, which) in enumerate(PLANS[kind]):
            c = grow(src, edge, lobes, seed=1000 + 17 * n + len(kind))
            (tr, tat) = trunks[which % len(trunks)]
            things.append(tree(c, tr, tat, tlen, thin))
            labels.append(f"{kind}: {name}")
            print(f"look_trees_grown: {kind}, {name}: crown {c[1].shape[1]} by {c[1].shape[0]}")
        made[kind] = things
        fin.lay_on_grass(things, 4, 84, 120, labels, os.path.join(folder, f"grown-{kind}.png"),
                         seed={"jungle": 201, "regular": 211, "birch": 221}[kind])
    return made


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "trees-grown"))
