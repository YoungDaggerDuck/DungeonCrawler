# The owner's trunks under crowns of leaf stars: mock-ups only (20 December 2026, 08:58, showing a tree whose crown is big
# clusters of jagged leaves: "Hate it! Try to take our trunks and work with crowns like this - but different shapes and
# closer to our tree wishes"). That picture is studied for its manner and nothing of it is copied; it is not in the
# repository.
#
# What it shows, read at its own pixels (ten screen pixels each), as shapes:
#   - the crown is a few big clusters, each a star of six to eight narrow pointed leaves fanning out from its middle, a leaf
#     two or three pixels wide and five to seven long; dark green shows between the leaves;
#   - a leaf is lit along its upper side (lime) and darker along its lower; leaves pointing down are darker still;
#   - clusters overlap: the lower ones darker and behind, the upper and front ones brightest, the light from the upper left;
#   - the crown's edge is the leaves' own tips standing out, a zigzag of points, with no dark rim; its foot is a dark band
#     of smaller clusters over the trunk.
#
# Here: the owner's trunks from round C of look_trees_owner.py (white birch trunks and brown ones), and crowns of leaf
# stars in our own ramps of seven (RAMPS: the first broadleaf's greens rising to two yellow-green lights, the birch's
# greens rising to two pale ones, the game's gold), in four shapes:
#   round     a dome, as the picture's;
#   tall      an oval, for a birch;
#   wide      broader than high, spreading;
#   open      separate clumps on branches drawn from the trunk's top in its own bark, sky between them.
# The crown is first filled with its dark; a cluster is laid as: a disc of the dark under it, then its leaves, those pointing down first, lit along their upper
# side; clusters are laid lowest first, so the upper ones lie over them.
#
#   python3 -I tools/mockups/look_trees_rosettes.py [folder]      (build/mockups/trees-rosettes by default)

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


own = load_module("look_trees_owner")
ta = own.ta
LUM = np.array([0.3, 0.59, 0.11])


RAMPS = {
    # the first broadleaf's greens, rising to two yellow-green lights
    "broad": ["#032c18", "#0d5b2a", "#1a7e3b", "#249c4c", "#46b558", "#7cc95e", "#b4e070"],
    # the birch's greens, rising to two pale lights
    "birch": ["#0f4a34", "#23674e", "#388d5e", "#44af66", "#6cc47e", "#9bd894", "#c8eeb0"],
    # the game's gold (Palette.Gold)
    "gold": ["#484a27", "#6c6a2e", "#948c35", "#c0ae3c", "#e4cf47", "#f8ec5c", "#ffff86"],
}


def ramp_of(tones):
    """Seven tones from C's four: its rim, its shade, between, its curls', between, its light, and a lime above."""
    t = [np.array(c, float) for c in sorted(tones, key=lambda c: np.array(c) @ LUM)]
    r0, r1, r2, r3 = t[0], t[1], t[-2], t[-1]
    high = np.clip(r3 + (r3 - r2) * 0.75, 0, 255)
    return [np.round(c) for c in (r0, r1, (r1 + r2) / 2, r2, (r2 + r3) / 2, r3, high)]


class Crown:
    def __init__(self, w, h):
        self.w, self.h = w, h
        self.rgb = np.zeros((h, w, 3))
        self.on = np.zeros((h, w), bool)

    def put(self, x, y, c):
        if 0 <= x < self.w and 0 <= y < self.h:
            self.rgb[y, x] = c
            self.on[y, x] = True


def leaf(cr, cx, cy, angle, length, width, lit_tone, shade_tone, base_tone):
    """A narrow pointed leaf from near (cx, cy) out along `angle`, lit along its upper side."""
    a = math.radians(angle)
    ux, uy = math.cos(a), math.sin(a)
    px, py = -uy, ux
    if py > 0 or (py == 0 and px > 0):  # the second axis toward up (and left)
        px, py = -px, -py
    r = int(length) + 2
    for y in range(int(cy) - r, int(cy) + r + 1):
        for x in range(int(cx) - r, int(cx) + r + 1):
            dx, dy = x + 0.5 - cx, y + 0.5 - cy
            s = dx * ux + dy * uy
            v = dx * px + dy * py
            if s < 0.6 or s > length:
                continue
            f = s / length
            w = width / 2 * math.sin(math.pi * min(1.0, f * 1.1)) ** 0.7 + 0.2
            if abs(v) > w:
                continue
            if f < 0.25:
                c = base_tone
            elif v >= 0:
                c = lit_tone
            else:
                c = shade_tone
            cr.put(x, y, c)


def star_r(dx, dy, radius, n, phase, reach):
    """The star's outline at the pixel's bearing: valleys at about half of `radius`, each point as far as its own reach."""
    th = math.atan2(dy, dx)
    t = (th / (2 * math.pi) * n + phase) % n
    k = int(t) % n
    p = t - int(t)
    tri = 1 - abs(2 * p - 1)
    return radius * (0.48 + 0.52 * tri * reach[k])


def star(cr, cx, cy, radius, n, phase, tone, reach, only=None):
    r = int(radius * 1.2) + 2
    for y in range(int(cy) - r, int(cy) + r + 1):
        for x in range(int(cx) - r, int(cx) + r + 1):
            dx, dy = x + 0.5 - cx, y + 0.5 - cy
            if math.hypot(dx, dy) <= star_r(dx, dy, radius, n, phase, reach) and (only is None or only(dx, dy)):
                cr.put(x, y, tone)


def cluster(cr, cx, cy, radius, light, ramp, rng):
    """A cluster of leaves seen as stars one in another: its shade a pixel down and right of it (so it parts from what is
    behind), its body (a star of seven to nine points, darker on its lower right), a lime star inside turned half a point
    and set a pixel toward the light, and a bright core."""
    b = int(np.clip(round(light * 3.0), 0, 3))  # its place on the ramp, by its light
    n = int(rng.integers(5, 8))
    ph = rng.random()
    reach = rng.uniform(0.7, 1.15, n)       # each point of its own length, as leaves are
    inner = rng.uniform(0.6, 1.2, n)
    star(cr, cx + 1, cy + 1, radius, n, ph, ramp[max(0, b - 1)], reach)
    star(cr, cx, cy, radius, n, ph, ramp[b + 1], reach)
    star(cr, cx, cy, radius, n, ph, ramp[b], reach, only=lambda dx, dy: dx * 0.5 + dy > radius * 0.35)
    star(cr, cx - 0.8, cy - 0.9, radius * 0.66, n, ph + 0.5 + rng.uniform(-0.15, 0.15), ramp[min(6, b + 3)], inner)
    if light > 0.5:
        star(cr, cx - 1.2, cy - 1.3, radius * 0.32, n, ph, ramp[min(6, b + 4)], inner)


def branch(cr, x0, y0, x1, y1, w0, w1, bark):
    """A branch from (x0, y0) to (x1, y1), w0 wide narrowing to w1, lit on its left: bark is dark, mid, light."""
    n = int(max(abs(x1 - x0), abs(y1 - y0)) * 3) + 1
    for i in range(n + 1):
        f = i / n
        x, y = x0 + (x1 - x0) * f, y0 + (y1 - y0) * f
        half = (w0 + (w1 - w0) * f) / 2
        for xx in range(int(math.floor(x - half)), int(math.ceil(x + half))):
            u = (xx + 0.5 - x) / max(half, 0.5)
            if abs(u) <= 1.05:
                cr.put(xx, int(round(y)), bark[2] if u < -0.3 else bark[1] if u < 0.4 else bark[0])


def crown_of(shape, ramp, seed, bark=None):
    """A crown of leaf stars in one of four shapes; gives the picture and where its trunk meets it (x, y)."""
    rng = np.random.default_rng(seed)
    if shape == "round":
        W, H, R, spacing = 58, 50, 7.0, 8.2
        inside = lambda x, y: ((x - 29) / 25) ** 2 + ((y - 26) / 20) ** 2 <= 1
    elif shape == "tall":
        W, H, R, spacing = 48, 60, 6.2, 7.4
        inside = lambda x, y: ((x - 24) / 17) ** 2 + ((y - 30) / 26) ** 2 <= 1
    elif shape == "wide":
        W, H, R, spacing = 68, 44, 7.0, 8.4
        inside = lambda x, y: ((x - 34) / 30) ** 2 + ((y - 23) / 17) ** 2 <= 1 and y < 38
    else:  # open: three clumps, sky between
        W, H, R, spacing = 72, 56, 6.4, 7.2
        clumps = [(14, 34, 10, 8), (54, 30, 11, 9), (33, 13, 11, 9)]
        inside = lambda x, y: any(((x - a) / c) ** 2 + ((y - b) / d) ** 2 <= 1 for a, b, c, d in clumps)
    # the stars' middles, a little over a radius apart, over the shape
    pts = []
    for _ in range(4000):
        x, y = rng.uniform(0, W), rng.uniform(0, H)
        if inside(x, y) and all((x - a) ** 2 + (y - b) ** 2 >= spacing ** 2 for a, b in pts):
            pts.append((x, y))
    ys = [p[1] for p in pts]
    xs = [p[0] for p in pts]
    y0, y1, x0, x1 = min(ys), max(ys), min(xs), max(xs)
    cr = Crown(W + 16, H + 16)
    if shape == "open" and bark is not None:
        # its branches first, from the trunk's top to each clump, behind the leaves
        fx, fy = W / 2 + 8, y1 + 8 + R * 0.4
        for a, b, c, d in clumps:
            branch(cr, fx, fy, a + 8, b + 8 + d * 0.3, 3.6, 1.6, bark)
    # the crown first filled with its dark, so dark shows between the leaves and nothing shows through
    for y in range(cr.h):
        for x in range(cr.w):
            if any((x + 0.5 - a - 8) ** 2 + (y + 0.5 - b - 8) ** 2 <= (R * 1.05) ** 2 for a, b in pts):
                cr.put(x, y, ramp[1])
    if shape == "open":
        foot = (W / 2 + 8, y1 + 8 + R * 0.4)
    # lowest first: the upper ones lie over them; the light from the upper left
    pts.sort(key=lambda p: -p[1])
    for x, y in pts:
        ty = (y - y0) / max(1, y1 - y0)
        tx = (x - x0) / max(1, x1 - x0)
        light = np.clip(1.05 - 0.72 * ty - 0.28 * tx + rng.uniform(-0.08, 0.08), 0, 1)
        cluster(cr, x + 8, y + 8, R, light, ramp, rng)
    if shape != "open":
        foot = (W / 2 + 8, y1 + 8 + R * 0.4)
    return cr, foot


def trunk_of(rgb, on, leaf_mask):
    """The owner's trunk from C: what is not leaf, below the crown's middle, and where the crown met it."""
    H, W = on.shape
    trunk = on & ~leaf_mask
    rows = [y for y in range(H) if trunk[y].any()]
    # the trunk's top: the highest row of the run of trunk rows that reaches the foot
    top = H - 1
    while top - 1 >= 0 and trunk[top - 1].any():
        top -= 1
    # where the crown sat on it: the lowest row with leaves over the trunk's columns
    cols = np.nonzero(trunk[H - 6:].any(0))[0]
    mid = int(cols.mean()) if len(cols) else W // 2
    meet = max(y for y in range(H) if leaf_mask[y, max(0, mid - 3):mid + 4].any())
    keep = trunk.copy()
    keep[:max(0, meet - 6)] = False
    # only the piece that reaches the foot: the old crown's dark rim and stray bits are let go
    pieces = own.components(keep)
    foot = [c for c in pieces if max(p[0] for p in c) >= H - 2]
    keep = np.zeros_like(keep)
    for c in foot:
        for y, x in c:
            keep[y, x] = True
    return keep, mid, meet


def tree(rgb, on, ramp_from, shape, seed, brown, kind):
    leaf_mask = own.leaves_of(rgb, on)
    if brown:
        rgb = own.browned(rgb, on)
    c = own.toward(rgb, on, ramp_from, 0.5, leaf=leaf_mask)
    ramp = [ta.hexc(h) for h in RAMPS[kind]]
    trunk, mid, meet = trunk_of(c, on, leaf_mask)
    tones = sorted({tuple(c[y, x]) for y, x in zip(*np.nonzero(trunk))}, key=lambda t: np.array(t) @ LUM)
    bark = [np.array(tones[len(tones) // 6]), np.array(tones[len(tones) // 2]), np.array(tones[-1 - len(tones) // 6])]
    cr, (fx, fy) = crown_of(shape, ramp, seed, bark)
    # a canvas holding both: the crown's foot on the trunk's meeting point
    th = on.shape[0] - meet
    H = int(fy) + th + 4
    W = max(cr.w, on.shape[1] + 20)
    out = np.zeros((H, W, 3))
    o = np.zeros((H, W), bool)
    ox = int(round(fx - mid)) + (W - cr.w) // 2
    oy = int(fy) - meet
    for y, x in zip(*np.nonzero(trunk)):
        yy, xx = y + oy, x + ox
        if 0 <= yy < H and 0 <= xx < W:
            out[yy, xx] = c[y, x]
            o[yy, xx] = True
    cx = (W - cr.w) // 2
    for y, x in zip(*np.nonzero(cr.on)):
        out[y, x + cx] = cr.rgb[y, x]
        o[y, x + cx] = True
    ys, xs = np.nonzero(o)
    return out[ys.min():ys.max() + 1, xs.min():xs.max() + 1], o[ys.min():ys.max() + 1, xs.min():xs.max() + 1]


def main(folder):
    os.makedirs(folder, exist_ok=True)
    rock = load_module("look_rock")
    palms1 = load_module("look_palms")
    trees = own.snapped(own.pieces(own.grid()))
    shapes = ["round", "tall", "wide", "open"]
    lines = [("brown trunk", 4, ta.BROAD, True, "broad"), ("birch", 5, ta.BIRCH, False, "birch"),
             ("gold", 1, own.GOLD, False, "gold")]
    cell, Hrow = 84, 104
    W = cell * len(shapes)
    sheet = np.zeros((Hrow * len(lines), W, 3))
    made = {}
    for r, (name, k, ramp, brown, kind) in enumerate(lines):
        sub = rock.our_grass(W, Hrow, seed=51 + r)
        for c, shape in enumerate(shapes):
            kk = 3 if shape == "open" and k >= 3 else (0 if shape == "open" else k)
            rgb, on = trees[kk]
            rr, oo = tree(rgb, on, ramp, shape, seed=7 * r + c, brown=brown, kind=kind)
            made[(r, c)] = (rr, oo)
            h, w = oo.shape
            ox, oy = c * cell + (cell - w) // 2, Hrow - 3 - h
            palms1.shadow_of(sub, rr, oo, ox, oy, oy + h - 2)
            palms1.lay(sub, rr, oo, ox, oy)
        sheet[r * Hrow:(r + 1) * Hrow] = sub
    im = ta.to_image(sheet, 3)
    for r, (name, *_rest) in enumerate(lines):
        for c, shape in enumerate(shapes):
            ta.label(im, f"{name}, {shape}", c * cell * 3 + 6, r * Hrow * 3 + 4)
    im.save(os.path.join(folder, "trees-rosettes-sheet.png"))
    for r in range(len(lines)):
        ims = [made[(r, c)] for c in range(len(shapes))]
        h = max(o.shape[0] for _, o in ims) + 6
        w = sum(o.shape[1] for _, o in ims) + 40
        img = rock.our_grass(w, h, seed=r)
        x = 4
        for rr, o in ims:
            palms1.lay(img, rr, o, x, h - 3 - o.shape[0])
            x += o.shape[1] + 10
        im = ta.to_image(img, 4)
        ta.label(im, lines[r][0], 6, 4)
        im.save(os.path.join(folder, f"tree-rosettes-{r + 1}.png"))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "trees-rosettes"))
