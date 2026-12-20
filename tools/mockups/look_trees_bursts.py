# Trees grown from whole leaf bursts of the owner's own crowns: mock-ups only (20 December 2026, after the owner on the
# crowns grown by tiles, 10:11: "We are getting there but you need to iterate and view the leaf structures in their whole.
# The new ones are not nearly as good as original ones! And the silhouettes nowhere near as good. Too "shapey" now like
# circles, etc. Not natural").
#
# Each kind keeps the leaves the owner chose (look_trees_final.kinds): the jungle tree's are the first tree's, the regular
# tree's the third tree's smaller leaves in the second tree's dark greens, the birch's the second tree's crown in our birch
# greens on its white trunk; all with the softer outline.
#
# Seen whole, the owner's crowns are made of leaf bursts: each a fan of leaves out from a middle, lit on its upper left, the
# dark between one burst and the next, and the crown's outline the tips of the outer bursts' leaves. A new crown is made of
# those bursts, each moved whole, never cut, squeezed or turned:
#   - the bursts are found as the peaks of the crown's light, softened, at least five pixels apart, and each takes the
#     pixels whose light falls away from its peak (a watershed), so a burst ends in the dark between it and the next
#     (`Crown`). The one over the trunk keeps the branches that show under the crown (its foot); in every other the bark is
#     leaves. Each burst also carries two pixels of what lay round it, to fill between bursts;
#   - where the new crown is to be is the chosen crown's own outline carried over: stretched, leaning, set beside a smaller
#     copy or turned round (`Shape`), only ever a guide: the outline drawn is the bursts' own;
#   - bursts are laid on it as close as they lay in the chosen crown: those along its edge about as far in from it, each
#     the burst whose outline faced that way, the rest inside; the foot over the trunk (`lay`);
#   - then the layout is bettered a step at a time (moved a pixel, a burst changed, one taken away or one more laid in front
#     or behind; a step kept only if it does better, `better`) towards no burst's cut side on the outline (the outline is
#     only ever leaves' tips as the owner drew them), no hole, each burst as whole as it can be, the dark between bursts no
#     wider than in the chosen crown, each burst lit as its place in the crown is, and the shape kept;
#   - lower bursts are in front of higher ones; holes are the dark between bursts.
# The trunk is the kind's own, met by the foot as in the owner's picture, longer or shorter by rows of its straight middle,
# thinner by seams, or leaning a pixel a few rows.
#
#   python3 -I tools/mockups/look_trees_bursts.py [folder]      (build/mockups/trees-bursts by default)
#
# A study, never shown: its steps were tried one by one on the three crowns (every cut on the outline gone, bursts whole),
# but at 10:32 the owner chose to draw more variants themselves ("New plan! We have landed on 3 trees now! Give me the
# PIXEL art image of those so I can draw some additional variants myself!"), before this script had run in full. The three
# went to them as plain pixel art (export_tree_pixels.py).

import heapq
import importlib.util
import math
import os
import sys
import time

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
ta = fin.ta
LUM = fin.LUM
N4 = ((1, 0), (-1, 0), (0, 1), (0, -1))


def is_green(col):
    r, g, b = (int(v) for v in col)
    return g > r + 6 and g >= b - 6


# ---- the chosen trees

class Kind:
    """A kind's chosen tree: the whole of it, its crown part (and where it sat in the whole), its trunk part (and where it
    meets the crown, in the whole's frame)."""

    def __init__(self, name, rgb, on):
        self.name = name
        self.whole = (rgb, on)
        (crgb, top), (trgb, bottom), at = fin.split(rgb, on)
        c, co, x0, y0 = fin.crown_box(crgb, top)
        self.crown = (c.astype(np.uint8), co)
        self.crown_at = (x0, y0)
        self.trunk = (trgb, bottom)
        self.trunk_at = at


def kinds():
    trees = fin.pieces(fin.grid("07-trees.png", 4.302, 4.316, 0.894, 3.92), 3)
    crowns = [fin.crown_mask(rgb, on) for rgb, on in trees]
    regular = fin.recolour(trees[2][0], crowns[2], fin.tones_in(trees[1][0], crowns[1]))
    greens = [ta.hexc(h) for h in ("#043523", "#0f4a34", "#23674e", "#388d5e", "#44af66", "#6cc47e")]
    bark = [ta.hexc(h) for h in ("#3e4048", "#8e9098", "#c4c6c0", "#d8dcbf", "#f0f0e6")]

    def birchy(rgb, on):
        crown = fin.crown_mask(rgb, on)
        green = np.zeros_like(on)
        for y, x in zip(*np.nonzero(on)):
            green[y, x] = is_green(rgb[y, x])
        b2 = fin.recolour(rgb, crown, greens)
        barkm = on & ~green
        b2 = fin.recolour(b2, barkm, bark)
        rows = [y for y in range(on.shape[0]) if crown[y].any()]
        trunk_only = barkm.copy()
        trunk_only[:max(rows) + 1] = False
        b2 = fin.birch_marks(b2, trunk_only, ta.hexc("#2b2b30"))
        return fin.softened(b2, crown), on

    return {
        "regular": Kind("regular", fin.softened(regular, fin.crown_mask(regular, trees[2][1])), trees[2][1]),
        "jungle": Kind("jungle", fin.softened(trees[0][0], crowns[0]), trees[0][1]),
        "birch": Kind("birch", *birchy(*trees[1])),
    }


# ---- the bursts of a crown

class Burst:
    pass


def soft_light(c, co, sigma):
    lum = (c @ LUM).astype(float)
    return ndimage.gaussian_filter(lum * co, sigma) / np.maximum(ndimage.gaussian_filter(co.astype(float), sigma), 1e-3)


def watershed(S, mask, markers):
    """Each pixel of the mask to the marker it is reached from first, flooding from the brightest down."""
    H, W = mask.shape
    lab = np.zeros(mask.shape, int)
    heap = []
    for i, (y, x) in enumerate(markers, 1):
        lab[y, x] = i
        heapq.heappush(heap, (-S[y, x], y, x))
    while heap:
        _, y, x = heapq.heappop(heap)
        for dy, dx in N4:
            ny, nx = y + dy, x + dx
            if 0 <= ny < H and 0 <= nx < W and mask[ny, nx] and lab[ny, nx] == 0:
                lab[ny, nx] = lab[y, x]
                heapq.heappush(heap, (-S[ny, nx], ny, nx))
    return lab


class Crown:
    """A chosen crown found as its bursts."""

    def __init__(self, c, co, sigma=1.5, radius=4, apart=5, halo=2):
        self.c, self.co = c, co
        H, W = co.shape
        S = soft_light(c, co, sigma)
        depth = ndimage.distance_transform_cdt(np.pad(co, 1), metric="taxicab")[1:-1, 1:-1]
        fp = np.zeros((2 * radius + 1, 2 * radius + 1), bool)
        yy, xx = np.mgrid[-radius:radius + 1, -radius:radius + 1]
        fp[yy * yy + xx * xx <= radius * radius] = True
        top = ndimage.maximum_filter(np.where(co, S, -1e9), footprint=fp)
        peaks = [(int(y), int(x)) for y, x in zip(*np.nonzero(co & (S >= top - 1e-9) & (depth >= 2)))]
        peaks.sort(key=lambda p: -S[p])
        kept = []
        for p in peaks:
            if all((p[0] - q[0]) ** 2 + (p[1] - q[1]) ** 2 > apart * apart for q in kept):
                kept.append(p)
        lab = watershed(S, co, kept)
        self.lab = lab
        green = np.zeros_like(co)
        for y, x in zip(*np.nonzero(co)):
            green[y, x] = is_green(c[y, x])
        bark = co & ~green
        idx = ndimage.distance_transform_edt(~green, return_distances=False, return_indices=True)
        leafy = c.copy()
        leafy[bark] = c[idx[0][bark], idx[1][bark]]
        ys, xs = np.nonzero(co)
        self.box = t, b, l, r = ys.min(), ys.max(), xs.min(), xs.max()
        self.mid = ((t + b) / 2, (l + r) / 2)
        self.half = (max(1, (b - t) / 2), max(1, (r - l) / 2))
        soft = ndimage.gaussian_filter(co.astype(float), 1.5)
        gy, gx = np.gradient(soft)
        outline = co & ~ndimage.binary_erosion(co)
        barks = [int((bark & (lab == i)).sum()) for i in range(1, len(kept) + 1)]
        foot = int(np.argmax([n + kept[i][0] / H for i, n in enumerate(barks)])) if max(barks) else \
            int(np.argmax([p[0] for p in kept]))
        self.bursts = []
        for i, (py, px) in enumerate(kept, 1):
            bu = Burst()
            bu.i = i - 1
            bu.y, bu.x = py, px
            bu.foot = bu.i == foot
            reg = lab == i
            src = c if bu.foot else leafy
            ring = ndimage.binary_dilation(reg, iterations=halo) & co & ~reg
            for name, m, s in (("core", reg, src), ("halo", ring, leafy)):
                ry, rx = np.nonzero(m)
                setattr(bu, name, (ry - py, rx - px, s[ry, rx].astype(np.uint8), depth[ry, rx]))
            o = outline & reg
            if o.sum() >= 4:
                ny, nx = -gy[o].sum(), -gx[o].sum()
                n = math.hypot(nx, ny) + 1e-9
                bu.facing = (nx / n, ny / n)
            else:
                bu.facing = None
            bu.u = (px - self.mid[1]) / self.half[1]
            bu.v = (py - self.mid[0]) / self.half[0]
            bu.size = int(reg.sum())
            self.bursts.append(bu)
        self.foot = self.bursts[foot]
        tones = sorted({tuple(int(v) for v in c[y, x]) for y, x in zip(*np.nonzero(green))}, key=lambda t: np.dot(t, LUM))
        self.dark = tones[1]
        # how close the bursts lie, and how far the edge ones are in from the outline
        pts = np.array([(bu.y, bu.x) for bu in self.bursts], float)
        d = np.sqrt(((pts[:, None] - pts[None]) ** 2).sum(-1)) + np.eye(len(pts)) * 1e9
        self.spacing = float(np.median(d.min(1)))
        inside = ndimage.distance_transform_edt(co)
        self.inset = float(np.median([inside[bu.y, bu.x] for bu in self.bursts if bu.facing is not None]))


# ---- where a new crown is to be

class Shape:
    """The chosen crown's outline carried over: across stretched by sx about its middle (turned round if flip), above
    the foot burst's middle stretched by sy and leaning by shear (pixels across a pixel up), and moved by (dx, dy)."""

    def __init__(self, crown, sx=1.0, sy=1.0, shear=0.0, dx=0, dy=0, flip=False):
        self.cr = crown
        t, b, l, r = crown.box
        self.py = crown.foot.y
        self.cx = (l + r) / 2
        self.sx, self.sy, self.shear, self.dx, self.dy, self.flip = sx, sy, shear, dx, dy, flip

    def mask(self, H, W, oy, ox):
        """Where the carried outline lies on a canvas, the chosen crown's foot middle at (oy, ox) before the move."""
        yy, xx = np.mgrid[0:H, 0:W].astype(float)
        ny = yy - oy - self.dy
        nx = xx - ox - self.dx
        up = ny < 0
        y = np.where(up, ny / self.sy, ny) + self.py
        lean = self.shear * (-ny) * up
        x = (nx - lean) / self.sx
        if self.flip:
            x = -x
        x = x + self.cr.foot.x
        iy, ix = np.round(y).astype(int), np.round(x).astype(int)
        ok = (iy >= 0) & (iy < self.cr.co.shape[0]) & (ix >= 0) & (ix < self.cr.co.shape[1])
        m = np.zeros((H, W), bool)
        m[ok] = self.cr.co[iy[ok], ix[ok]]
        return m


def target(crown, shapes, H, W, oy, ox):
    m = np.zeros((H, W), bool)
    for s in shapes:
        m |= s.mask(H, W, oy, ox)
    m = ndimage.binary_opening(m, structure=np.ones((3, 3)))
    return ndimage.binary_fill_holes(m)


# ---- painting a layout: slots (y, x, burst, layer); layer 0 behind, 1 in front; in a layer, lower is in front

def paint(cr, slots, H, W):
    rgb = np.zeros((H * W, 3), np.uint8)
    dep = np.zeros(H * W, int)
    core = np.zeros(H * W, bool)
    halo = np.zeros(H * W, bool)
    owner = np.full(H * W, -1, int)
    order = sorted(range(len(slots)), key=lambda k: (slots[k][3], slots[k][0], k))
    for layer in (0, 1):
        ks = [k for k in order if slots[k][3] == layer]
        for part in ("halo", "core"):
            for k in ks:
                y, x, i, _ = slots[k]
                dy, dx, col, d = getattr(cr.bursts[i], part)
                yy, xx = y + dy, x + dx
                ok = (yy >= 0) & (yy < H) & (xx >= 0) & (xx < W)
                idx = yy[ok] * W + xx[ok]
                c, dd = col[ok], d[ok]
                if part == "halo":
                    free = ~core[idx]
                    idx, c, dd = idx[free], c[free], dd[free]
                    halo[idx] = True
                else:
                    core[idx] = True
                    owner[idx] = k
                rgb[idx] = c
                dep[idx] = dd
    return rgb.reshape(H, W, 3), dep.reshape(H, W), core.reshape(H, W), (halo & ~core).reshape(H, W), \
        owner.reshape(H, W)


def rim(on):
    p = np.pad(on, 1)
    out = ~p
    return (out[:-2, 1:-1] | out[2:, 1:-1] | out[1:-1, :-2] | out[1:-1, 2:]) & on


class Judge:
    """What a layout is weighed by."""

    def __init__(self, cr, tmask):
        self.cr = cr
        self.inner = ndimage.binary_erosion(tmask, iterations=3)
        self.outer = ndimage.binary_dilation(tmask, iterations=3)
        ys, xs = np.nonzero(tmask)
        self.mid = ((ys.min() + ys.max()) / 2, (xs.min() + xs.max()) / 2)
        self.half = (max(1, (ys.max() - ys.min()) / 2), max(1, (xs.max() - xs.min()) / 2))
        self.H, self.W = tmask.shape

    def __call__(self, slots):
        cr = self.cr
        rgb, dep, core, halo, owner = paint(cr, slots, self.H, self.W)
        on = core | halo
        for _ in range(3):
            peel = rim(on) & halo & (dep > 1)
            if not peel.any():
                break
            on = on & ~peel
        cut = rim(on) & (dep >= 2)
        filled = ndimage.binary_fill_holes(on)
        holes = filled & ~on
        seen = np.bincount(owner[core].ravel(), minlength=len(slots))
        hidden = 0.0
        place = 0.0
        for k, (y, x, i, layer) in enumerate(slots):
            bu = cr.bursts[i]
            hidden += 1 - seen[k] / bu.size
            u = (x - self.mid[1]) / self.half[1]
            v = (y - self.mid[0]) / self.half[0]
            place += (u - bu.u) ** 2 + (v - bu.v) ** 2
        between = int((halo & on & ~rim(on)).sum())
        m = dict(rgb=rgb, on=on, cut=int(cut.sum()), holes=int(holes.sum()), hidden=hidden, n=len(slots),
                 between=between, place=place, excess=int((on & ~self.outer).sum()),
                 lack=int((self.inner & ~filled).sum()), cutmask=cut)
        m["score"] = (12 * m["cut"] + 4 * m["holes"] + 4 * m["hidden"] + 3 * m["n"] + 0.35 * m["between"]
                      + 1.5 * m["place"] + m["excess"] + m["lack"])
        return m


def lay(cr, tmask, foot_at, rng, jitter=1.5):
    """Bursts laid on the shape as close as they lay in the chosen crown: the foot over the trunk, those along the edge
    about as far in from it as the chosen crown's, each the burst whose outline faced that way, then the rest inside."""
    s = cr.spacing
    dist = ndimage.distance_transform_edt(tmask)
    soft = ndimage.gaussian_filter(tmask.astype(float), 2.5)
    gy, gx = np.gradient(soft)
    ys, xs = np.nonzero(tmask)
    mid = ((ys.min() + ys.max()) / 2, (xs.min() + xs.max()) / 2)
    half = (max(1, (ys.max() - ys.min()) / 2), max(1, (xs.max() - xs.min()) / 2))
    slots = [(foot_at[0], foot_at[1], cr.foot.i, 1)]
    taken = [foot_at]
    band = [tuple(p) for p in np.argwhere(tmask & (np.abs(dist - cr.inset) <= 1.0))]
    inner = [tuple(p) for p in np.argwhere(tmask & (dist > cr.inset + 1.0))]
    rng.shuffle(band)
    rng.shuffle(inner)
    for pts, edge in ((band, True), (inner, False)):
        for (y, x) in pts:
            if any((y - a) ** 2 + (x - b) ** 2 < s * s for a, b in taken):
                continue
            taken.append((y, x))
            u = (x - mid[1]) / half[1]
            v = (y - mid[0]) / half[0]
            f = None
            if edge:
                n = math.hypot(gx[y, x], gy[y, x])
                f = (-gx[y, x] / n, -gy[y, x] / n) if n > 1e-6 else (0.0, -1.0)
            near = [i for (yy, xx, i, _) in slots if (yy - y) ** 2 + (xx - x) ** 2 < (1.6 * s) ** 2]
            costs = []
            for bu in cr.bursts:
                c = 0.6 * ((u - bu.u) ** 2 + (v - bu.v) ** 2)
                if f is not None:
                    c += 2.0 * (1 - (bu.facing[0] * f[0] + bu.facing[1] * f[1])) if bu.facing else 2.5
                if bu.foot:
                    c += 6
                if bu.i in near:
                    c += 0.35
                costs.append(c + rng.uniform(0, 0.1))
            j = rng.normal(0, jitter, 2) if edge else (0, 0)
            slots.append((int(round(y + j[0])), int(round(x + j[1])), int(np.argmin(costs)), 1))
    return slots


def better(cr, judge, slots, rng, steps):
    """The layout bettered a step at a time; a step is kept only if it does no worse."""
    cur = judge(slots)
    n = len(cr.bursts)
    edge_band = None
    for _ in range(steps):
        new = list(slots)
        move = rng.choice(["shift", "shift", "shift", "swap", "drop", "add", "layer"])
        if move in ("shift", "swap", "drop", "layer"):
            if not new:
                continue
            k = int(rng.integers(len(new)))
            y, x, i, l = new[k]
            if cr.bursts[i].foot:
                continue
            if move == "shift":
                d = ((1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (-1, -1), (1, -1), (-1, 1))[int(rng.integers(8))]
                new[k] = (y + d[0], x + d[1], i, l)
            elif move == "swap":
                j = int(rng.integers(n))
                if cr.bursts[j].foot:
                    continue
                new[k] = (y, x, j, l)
            elif move == "drop":
                if len(new) <= 3:
                    continue
                del new[k]
            else:
                new[k] = (y, x, i, 1 - l)
        else:
            cm = cur["cutmask"]
            if cm.any():
                pts = np.argwhere(cm)
            else:
                if edge_band is None:
                    edge_band = np.argwhere(judge.outer & ~ndimage.binary_erosion(judge.inner, iterations=2))
                pts = edge_band
            if len(pts) == 0:
                continue
            py, px = pts[int(rng.integers(len(pts)))]
            j = int(rng.integers(n))
            if cr.bursts[j].foot:
                continue
            off = rng.integers(-7, 8, 2)
            new.append((int(py + off[0]), int(px + off[1]), j, int(rng.integers(2))))
        m = judge(new)
        if m["score"] <= cur["score"]:
            slots, cur = new, m
    return slots, cur


def grow(cr, shapes, seed, tries=3, steps=3000, H=150, W=150):
    """A new crown: its picture and what is there, cut to it, the foot burst's middle in it, and how it was weighed."""
    oy, ox = H - 16 - (cr.box[1] - cr.foot.y), W // 2
    tmask = target(cr, shapes, H, W, oy, ox)
    # the foot where the first shape puts it
    s0 = shapes[0]
    foot_at = (oy + s0.dy, ox + s0.dx)
    judge = Judge(cr, tmask)
    best = None
    for t in range(tries):
        rng = np.random.default_rng(seed * 101 + t)
        slots = lay(cr, tmask, foot_at, rng)
        slots, m = better(cr, judge, slots, rng, steps)
        if best is None or m["score"] < best[1]["score"]:
            best = (slots, m)
    slots, m = best
    rgb, on = m["rgb"].copy(), m["on"].copy()
    lab, n = ndimage.label(on)
    if n > 1:
        sizes = ndimage.sum(on, lab, range(1, n + 1))
        on = lab == (int(np.argmax(sizes)) + 1)
    holes = ndimage.binary_fill_holes(on) & ~on
    rgb[holes] = cr.dark
    on |= holes
    ys, xs = np.nonzero(on)
    y0, x0 = ys.min(), xs.min()
    sl = (slice(y0, ys.max() + 1), slice(x0, xs.max() + 1))
    return rgb[sl], on[sl], (foot_at[0] - y0, foot_at[1] - x0), m


# ---- trunks

def lean_trunk(rgb, on, at, k):
    """The trunk leaning k pixels across a pixel up, from just above its patch; its foot and patch where they were. Gives
    the picture and where it now meets the crown."""
    H, W = on.shape
    green_rows = [y for y in range(H) if any(is_green(rgb[y, x]) for x in np.nonzero(on[y])[0])]
    patch_top = min([y for y in green_rows if y > at[1] + 2] or [H])
    base = patch_top - 1
    pad = int(math.ceil(abs(k) * H)) + 1
    r2 = np.zeros((H, W + 2 * pad, 3))
    o2 = np.zeros((H, W + 2 * pad), bool)
    for y in range(H):
        s = int(round(k * max(0, base - y)))
        r2[y, pad + s:pad + s + W] = rgb[y]
        o2[y, pad + s:pad + s + W] = on[y]
    s_at = int(round(k * max(0, base - at[1])))
    return r2, o2, (at[0] + pad + s_at, at[1])


def tree(kind, cr, crown, trunk_len=0, thinner=0, lean=0.0):
    """A new crown on the kind's own trunk, the foot burst meeting it as in the owner's picture."""
    crgb, con, foot = crown
    trgb, ton = kind.trunk
    at = kind.trunk_at
    # in the whole tree's frame, the foot burst's middle lay at:
    fx = cr.foot.x + kind.crown_at[0]
    fy = cr.foot.y + kind.crown_at[1]
    if thinner:
        trgb, ton = fin.carve(trgb, ton, -thinner, 0)
        fx -= thinner // 2
        at = (at[0] - thinner // 2, at[1])
    if trunk_len:
        trgb, ton = fin.trunk_rows(trgb, ton, at, trunk_len)
    if lean:
        trgb, ton, at2 = lean_trunk(trgb, ton, at, lean)
        fx += at2[0] - at[0]
    return fin.layered([(trgb, ton, foot[1] - fx, foot[0] - fy), (crgb.astype(float), con, 0, 0)])


# ---- the plans: name, shapes (Shape's arguments), trunk (rows longer, pixels thinner, lean)

PLANS = {
    "regular": [
        ("tall", [dict(sx=0.95, sy=1.4)], (6, 0, 0.0)),
        ("broad", [dict(sx=1.45, sy=0.95)], (-1, 0, 0.0)),
        ("big, old", [dict(sx=1.3, sy=1.3)], (3, 0, 0.0)),
        ("leaning", [dict(sx=1.0, sy=1.2, shear=0.35)], (2, 0, 0.12)),
        ("turned round", [dict(flip=True, sy=1.1)], (1, 0, 0.0)),
        ("young", [dict(sx=0.68, sy=0.7)], (-3, 2, 0.0)),
    ],
    "jungle": [
        ("emergent", [dict(sx=1.45, sy=0.8)], (14, 0, 0.0)),
        ("tall", [dict(sx=1.0, sy=1.4)], (5, 0, 0.0)),
        ("turned round", [dict(flip=True)], (2, 0, 0.0)),
        ("big", [dict(sx=1.3, sy=1.25)], (3, 0, 0.0)),
        ("leaning", [dict(sx=1.0, sy=1.15, shear=0.3)], (3, 0, 0.1)),
        ("young", [dict(sx=0.65, sy=0.68)], (-2, 2, 0.0)),
    ],
    "birch": [
        ("slender", [dict(sx=0.78, sy=1.4)], (8, 0, 0.0)),
        ("tall oval", [dict(sx=0.92, sy=1.25)], (5, 0, 0.0)),
        ("leaning", [dict(sx=0.9, sy=1.15, shear=0.3)], (4, 0, 0.18)),
        ("turned round", [dict(flip=True)], (2, 0, 0.0)),
        ("broad", [dict(sx=1.3, sy=1.0)], (1, 0, 0.0)),
        ("young", [dict(sx=0.62, sy=0.7)], (1, 1, 0.0)),
    ],
}


def main(folder):
    os.makedirs(folder, exist_ok=True)
    made = {}
    for name, kind in kinds().items():
        cr = Crown(*kind.crown)
        print(f"look_trees_bursts: {name}: {len(cr.bursts)} bursts, {cr.spacing:.1f} apart, {cr.inset:.1f} in")
        things = [kind.whole]
        labels = [f"{name}: as chosen"]
        for n, (label, shapes, (tl, thin, lean)) in enumerate(PLANS[name]):
            t0 = time.time()
            crown = grow(cr, [Shape(cr, **s) for s in shapes], seed=1000 + 17 * n + len(name))
            m = crown[3]
            things.append(tree(kind, cr, crown[:3], tl, thin, lean))
            labels.append(f"{name}: {label}")
            print(f"  {label}: {crown[1].shape[1]} by {crown[1].shape[0]}, {m['n']} bursts, cut {m['cut']}, "
                  f"holes {m['holes']}, between {m['between']} ({time.time() - t0:.0f} s)")
        made[name] = (things, labels)
        fin.lay_on_grass(things, 4, 84, 124, labels, os.path.join(folder, f"bursts-{name}.png"),
                         seed={"jungle": 201, "regular": 211, "birch": 221}[name])
    return made


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "trees-bursts"))
