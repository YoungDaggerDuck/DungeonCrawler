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
# What our leaves are, measured (08:44, the owner: "D E just apply even more static noise - please don't do that ...
# analyze leaf pattern!"). The first broadleaf's crown (docs/art/licensed/01-trees.png) holds five tones: its lightest
# 13% of the crown in lit cores of about 15 pixels, star-shaped, their edges stepped diagonally into leaf tips; round
# them a body a step darker; between clusters a web of seams a pixel or two wide; deep pockets between the masses, mostly
# low; the outer rim darkest. Only 6% of its pixels stand alone (no neighbour of their tone); 77% of neighbouring tones
# are one step apart; going down a pixel the tone stays half the time, darkens a little more often than it lightens.
# The owner's new trees, cleanly read, are four leaf tones each (a dark rim, a shade, a mid green or gold drawing the
# curls, a light): their light is about half the crown, in one sheet that the curls shape; 7 to 13% of pixels stand alone.
# The rounds before this one read them as 16 tones from the JPEG's blur, 37% standing alone: that, and not the trees,
# was the noise; C and D before laid more pixels over it. So now:
#
#   - each tree is brought back to the few tones the owner drew (`true_tones`: eight centres, near ones merged, blends
#     under 6% let go), its leaves and its trunk apart;
#   C  its leaves half way to our colours (`toward`: each tone by its rank in lightness finds its place on our ramp, the
#      birch's greens for the white-trunked green trees, the first broadleaf's for brown trunks, the game's gold for the
#      gold ones); a brown-trunked tree has its trunk on the broadleaf's bark (`browned`);
#   D  and our pattern in the light (`clustered`), never a pixel alone: the broadleaf's lit cores, whole, each just under a
#      top edge or a curl, where a puff's upper part is, a step lighter; and the light's lower edge stepped into leaf tips
#      and notches where the broadleaf has them;
#   E  as D, each core bringing its shadow below and to its right: whole leaf clusters.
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


def kmeans(px, k, iters=40):
    l = px @ np.array([0.3, 0.59, 0.11])
    cent = np.array([px[(l >= np.quantile(l, i / k)) & (l <= np.quantile(l, (i + 1) / k))].mean(0) for i in range(k)])
    for _ in range(iters):
        lab = np.argmin(((px[:, None] - cent[None]) ** 2).sum(-1), 1)
        cent = np.array([px[lab == i].mean(0) if (lab == i).any() else cent[i] for i in range(k)])
    return cent


def true_tones(px, k=8, near=30, least=0.06):
    """The few tones the owner drew, found again under the JPEG's blur: eight centres, those nearer than `near` merged,
    then any holding under `least` of the pixels (a blend of two, at their edges) let go."""
    cent = list(kmeans(px, k))
    lab = np.argmin(((px[:, None] - np.array(cent)[None]) ** 2).sum(-1), 1)
    w = list(np.bincount(lab, minlength=len(cent)).astype(float))
    while True:
        best = None
        for i in range(len(cent)):
            for j in range(i + 1, len(cent)):
                d = np.sqrt(((cent[i] - cent[j]) ** 2).sum())
                if d < near and (best is None or d < best[0]):
                    best = (d, i, j)
        if not best:
            break
        _, i, j = best
        cent[i] = (cent[i] * w[i] + cent[j] * w[j]) / (w[i] + w[j])
        w[i] += w[j]
        del cent[j], w[j]
    cent = np.array(cent)
    lab = np.argmin(((px[:, None] - cent[None]) ** 2).sum(-1), 1)
    share = np.bincount(lab, minlength=len(cent)) / len(px)
    return np.round(cent[share >= least])


def snapped(parts):
    """Each tree's leaves and the rest (trunk, knots) brought each to the few tones the owner drew."""
    out = []
    for rgb, on in parts:
        rgb = rgb.copy()
        leaf = leaves_of(rgb, on)
        for mask in (leaf, on & ~leaf):
            if mask.sum() < 10:
                continue
            tones = true_tones(rgb[mask])
            for y, x in zip(*np.nonzero(mask)):
                rgb[y, x] = tones[np.argmin(((tones - rgb[y, x]) ** 2).sum(-1))]
        out.append(cleaned(rgb, on))
    return out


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


CLASSES = {}


def broadleaf_classes():
    """The first broadleaf's leaves as what each pixel is in its pattern: 3 a lit core (its lightest), 2 the body of a
    cluster, 1 a seam between clusters, 0 a crescent of shadow under one (its two darkest). Taken from inside its crown,
    clear of its rim."""
    if "c" in CLASSES:
        return CLASSES["c"]
    lic = load_module("look_trees_licensed")
    rgb, on = lic.load()["broadleaf"]
    ramp = np.array(ta.BROAD[:5])
    win = rgb[7:41, 6:41]
    cls = np.zeros(win.shape[:2], int)
    for y in range(win.shape[0]):
        for x in range(win.shape[1]):
            t = int(np.argmin(((ramp - win[y, x]) ** 2).sum(-1)))
            cls[y, x] = {4: 3, 3: 2, 2: 1}.get(t, 0)
    CLASSES["c"] = cls
    return cls


def components(mask):
    H, W = mask.shape
    seen = np.zeros_like(mask)
    out = []
    for y0, x0 in zip(*np.nonzero(mask)):
        if seen[y0, x0]:
            continue
        comp = []
        q = deque([(y0, x0)])
        seen[y0, x0] = True
        while q:
            y, x = q.popleft()
            comp.append((y, x))
            for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                ny, nx = y + dy, x + dx
                if 0 <= ny < H and 0 <= nx < W and mask[ny, nx] and not seen[ny, nx]:
                    seen[ny, nx] = True
                    q.append((ny, nx))
        out.append(comp)
    return out


def clustered(rgb, on, leaf, strength, seed):
    """Our leaf pattern brought into the owner's light: the first broadleaf's lit cores (its star-shaped clusters of six
    pixels or more, whole), each just under a top edge or a curl, where a puff's upper part is, clear of the light's edge
    and nine pixels or more from the next, a step lighter; the light's lower edge stepped into leaf
    tips and notches where the broadleaf has them; with `strength` 2 each core brings its shadow too (the broadleaf's
    darker pixels within two of it, below or right of its middle), half way to the curls' green: a whole leaf cluster. The owner's curls and rims are left as drawn."""
    H, W = on.shape
    tones = sorted({tuple(rgb[y, x]) for y, x in zip(*np.nonzero(leaf))}, key=lambda c: lum(np.array(c)))
    light, curl = np.array(tones[-1]), np.array(tones[-2])
    rim = np.array(tones[0])
    seam = np.round((light + curl) / 2)
    high = np.round(np.clip(light + (light - curl) * 0.8, 0, 255))
    area = leaf & (rgb == light).all(-1)
    rel = np.zeros((H, W))
    for comp in components(area):
        top, foot = min(c[0] for c in comp), max(c[0] for c in comp)
        for y, x in comp:
            rel[y, x] = (y - top) / max(1, foot - top)
    cls = broadleaf_classes()
    ch, cw = cls.shape

    def at(y, x):
        return cls[(y + seed * 5) % ch, (x + seed * 11) % cw]

    # the broadleaf's longer seams, and its cores, as whole shapes in its own place
    seams = np.zeros((ch, cw), bool)
    for comp in components(cls == 1):
        if len(comp) >= 4:
            for y, x in comp:
                seams[y, x] = True
    out = rgb.copy()

    def edge_of(y, x):
        return any(not (0 <= y + dy < H and 0 <= x + dx < W) or not area[y + dy, x + dx]
                   for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)))

    def inside(y, x, d=1):
        return all(0 <= y + dy < H and 0 <= x + dx < W and area[y + dy, x + dx]
                   for dy in range(-d, d + 1) for dx in range(-d, d + 1))

    # the broadleaf's lit cores, whole, each just under a top edge or a curl (the upper part of a puff), where it fits clear
    # of the light's edge, nine pixels or more from the next
    stamps = []
    for comp in components(cls == 3):
        if len(comp) < 6:
            continue
        cy, cx = np.mean([p[0] for p in comp]), np.mean([p[1] for p in comp])
        y0, x0 = min(p[0] for p in comp), min(p[1] for p in comp)
        core = {(y - y0, x - x0) for y, x in comp}
        # its shadow: the broadleaf's seam and dark pixels within two of it, below or right of its middle
        shade = set()
        for y in range(y0 - 2, max(p[0] for p in comp) + 3):
            for x in range(x0 - 2, max(p[1] for p in comp) + 3):
                if 0 <= y < ch and 0 <= x < cw and cls[y, x] <= 1 and (y - y0, x - x0) not in core and \
                        (y > cy or x > cx + 1) and any(abs(y - p[0]) + abs(x - p[1]) <= 2 for p in comp):
                    shade.add((y - y0, x - x0))
        stamps.append((sorted(core), sorted(shade)))
    up = np.zeros((H, W), int)
    for x in range(W):
        run = 0
        for y in range(H):
            run = run + 1 if area[y, x] else 0
            up[y, x] = run
    placed = []
    cands = sorted(zip(*np.nonzero(area)), key=lambda p: (p[0] + p[1] * 0.3))
    for n, (y0, x0) in enumerate(cands):
        core, shade = stamps[(len(placed) + seed) % len(stamps)]
        cy = y0 + np.mean([p[0] for p in core])
        cx = x0 + np.mean([p[1] for p in core])
        if any((cy - py) ** 2 + (cx - px) ** 2 < 64 for py, px in placed):
            continue
        need = core + (shade if strength >= 2 else [])
        if all(0 <= y0 + dy < H and 0 <= x0 + dx < W and area[y0 + dy, x0 + dx] and not edge_of(y0 + dy, x0 + dx)
               for dy, dx in need) and all(2 <= up[y0 + dy, x0 + dx] <= 8 for dy, dx in core):
            for dy, dx in core:
                out[y0 + dy, x0 + dx] = high
            if strength >= 2:
                for dy, dx in shade:
                    out[y0 + dy, x0 + dx] = seam
            placed.append((cy, cx))
    # the light's lower edge in leaf tips and notches, where the broadleaf has light below or dark at the edge
    for y, x in zip(*np.nonzero(area)):
        if y + 1 >= H or area[y + 1, x] or not leaf[y + 1, x]:
            continue
        below = rgb[y + 1, x]
        if (below == rim).all():
            continue
        if at(y + 1, x) >= 2 and y + 2 < H and leaf[y + 2, x] and not (rgb[y + 2, x] == rim).all():
            out[y + 1, x] = light          # a leaf tip hanging over the darker leaves below
        elif at(y, x) == 0:
            out[y, x] = below              # a notch
    return out


def toward(rgb, on, ramp, share, seed=0, leaf=None):
    """Its leaves `share` of the way to our ramp: each leaf tone, by its rank in lightness among the tree's leaf tones,
    finds its place on the ramp, and the leaf is the mix of its own colour and that."""
    if leaf is None:
        leaf = leaves_of(rgb, on)
    tones = sorted({tuple(rgb[y, x]) for y, x in zip(*np.nonzero(leaf))}, key=lambda c: lum(np.array(c)))
    n = len(tones)
    place = {t: int(round(i / max(1, n - 1) * (len(ramp) - 1))) for i, t in enumerate(tones)}
    out = rgb.copy()
    for y, x in zip(*np.nonzero(leaf)):
        out[y, x] = rgb[y, x] * (1 - share) + ramp[place[tuple(rgb[y, x])]] * share
    return out


def leaves_of(rgb, on):
    leaf = np.zeros_like(on)
    for y, x in zip(*np.nonzero(on)):
        leaf[y, x] = is_leaf(rgb[y, x])
    return leaf


def browned(rgb, on):
    """Its trunk in the first broadleaf's bark: every tone that is not a leaf's, by its rank in lightness, on the bark ramp."""
    tones = sorted({tuple(rgb[y, x]) for y, x in zip(*np.nonzero(on)) if not is_leaf(rgb[y, x])},
                   key=lambda c: lum(np.array(c)))
    n = len(tones)
    bark = ta.BROAD_BARK
    place = {t: bark[int(round(i / max(1, n - 1) * (len(bark) - 1)))] for i, t in enumerate(tones)}
    out = rgb.copy()
    for y, x in zip(*np.nonzero(on)):
        if not is_leaf(rgb[y, x]):
            out[y, x] = place[tuple(rgb[y, x])]
    return out


def main(folder):
    os.makedirs(folder, exist_ok=True)
    rock = load_module("look_rock")
    palms1 = load_module("look_palms")
    trees = snapped(pieces(grid()))
    for (rgb, on), name in zip(trees, NAMES):
        print(f"look_trees_owner: {name}, {on.shape[1]} by {on.shape[0]}")
    # nine trees a row: the green three as birches (white trunks, the birch's greens), the green three with brown trunks
    # (the broadleaf's bark and greens), the gold three
    kinds = [(3 + k, ta.BIRCH, False, f"birch {k + 1}") for k in range(3)] + \
            [(3 + k, ta.BROAD, True, f"brown trunk {k + 1}") for k in range(3)] + \
            [(k, GOLD, False, f"gold {k + 1}") for k in range(3)]
    rows = [("C", "C  clean: the owner's few tones, half way to our colours"),
            ("D", "D  and our broadleaf's lit cores, and leaf tips along the light's edge"),
            ("E", "E  as D, each core with its shadow below and right: whole leaf clusters")]
    cell, Hrow = 58, 84
    W = cell * len(kinds)
    sheet = np.zeros((Hrow * len(rows), W, 3))
    made = {}
    for r, (mode, _) in enumerate(rows):
        sub = rock.our_grass(W, Hrow, seed=31 + r)
        for c, (k, ramp, brown, _) in enumerate(kinds):
            rgb, on = trees[k]
            leaf = leaves_of(rgb, on)
            if brown:
                rgb = browned(rgb, on)
            rr = toward(rgb, on, ramp, 0.5, seed=k, leaf=leaf)
            if mode != "C":
                rr = clustered(rr, on, leaf, 1 if mode == "D" else 2, seed=k)
            made[(mode, c)] = (rr, on)
            h, w = on.shape
            ox, oy = c * cell + (cell - w) // 2, Hrow - 3 - h
            palms1.shadow_of(sub, rr, on, ox, oy, oy + h - 2)
            palms1.lay(sub, rr, on, ox, oy)
        sheet[r * Hrow:(r + 1) * Hrow] = sub
    im = ta.to_image(sheet, 3)
    for r, (_, title) in enumerate(rows):
        ta.label(im, title, 6, r * Hrow * 3 + 4)
    im.save(os.path.join(folder, "trees-owner-sheet.png"))
    # close: a birch, a brown-trunked one and a gold one, C, D and E side by side, at 5x
    for c in (1, 4, 7):
        ims = [made[(m, c)] for m in ("C", "D", "E")]
        h = max(o.shape[0] for _, o in ims) + 6
        w = sum(o.shape[1] for _, o in ims) + 30
        img = rock.our_grass(w, h, seed=c)
        x = 4
        for rr, o in ims:
            palms1.lay(img, rr, o, x, h - 3 - o.shape[0])
            x += o.shape[1] + 10
        im = ta.to_image(img, 5)
        ta.label(im, f"{kinds[c][3]}:  C  /  D  /  E", 6, 4)
        im.save(os.path.join(folder, f"tree-owner-{c + 1}.png"))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "trees-owner"))
