# Our regular trees and the desert's palms: the owner's own pictures copied 1:1, with variations by colour alone and a
# birch: mock-ups (20 December 2026, 09:21: "Make 1:1 copies of these, make some minor adjustments to have variations, and
# make a birch version. Those are our regular trees. Then, similar for these four desert variants").
#
# The pictures are docs/art/licensed/07-trees.png (three trees) and 08-palms.png (four palms), both 4.30 screen pixels to
# a pixel. Each art pixel is the mean of the two by two screen pixels at its cell's middle; the plain green ground, as far
# as it joins the picture's edge, is let go (each thing keeps its own patch of darker grass, as the owner liked the palms);
# the largest pieces are the things, in reading order. Each is brought back to the few tones the owner drew
# (look_trees_owner.true_tones: ten centres, those nearer than 14 merged, blends under 2.5% let go), its greens and the
# rest apart, so a trunk's few pixels keep their shades.
#
# Variations change colours only, never a pixel's place: a leaf tone of one tree, by its rank in lightness among that
# tree's leaf tones, takes the tone at the same rank of another's (`recolour`). So:
#   - each of the three trees' shapes in each of the three trees' colourings (nine);
#   - birches on the second tree's trunk alone (09:26, the owner: "can we make that trunk 2 only? And some variations of
#     that?"): each of the three crowns (with the branches that show inside it) set on that trunk and its patch where its
#     own crown sat (`composed`), the leaves in our birch greens or in the owner's birch greens (06-trees.jpg) made fuller
#     and a little deeper ("Leaves on birch getting a bit too washed out!"), the trunk in a white bark rising to their
#     birch's cream, near-black marks across it every three rows, a third or a half its width, one side then the other;
#   - the four palms 1:1 ("Only first row of palm[s] work").
#
# The owner's choice (09:54, `board`): "different leaves for different trees": a jungle tree (the first tree 1:1, its
# yellow-green), a regular tree (the third shape in the second tree's dark greens) and a birch (the second crown on the
# second trunk, our birch greens), each in about three versions (the three crowns in its own leaves); all four palms;
# and "across the entire board, please make the outline of the leaves a little less contrasty": a crown's darkest tone
# moved half way to its next (`softened`).
#
#   python3 -I tools/mockups/look_trees_final.py [folder]          (build/mockups/trees-final by default)
#   python3 -I tools/mockups/look_trees_final.py --board [folder]  the owner's choice
#   python3 -I tools/mockups/look_trees_final.py --kinds [folder]  each kind with its chosen leaves, and variants
#
# Then (09:59, the owner: "what we want is for ALL birch trees to have the leaf texture of this one ... all regular to have
# leaves like this one ... all jungle like this one ... But then variants within each"): `kinds` keeps for each kind the
# one crown chosen (the birch: crown 2 on trunk 2; the regular: tree 3's smaller leaves in tree 2's dark greens; the
# jungle: tree 1; all with the softer outline) and makes its variants from that crown's own pixels (`PLANS`): the trunk
# longer or shorter by rows of its straight middle (`trunk_rows`), the crown smaller by seams a pixel wide through its
# flattest leaves (`carve`, never through its outline), and whole copies of the crown, shrunk, set behind it a step
# darker: a second and third tier, a broad spread, a lean; on the owner's three trunks, but the birch on trunk 2 alone.

import importlib.util
import os
import sys
from collections import deque

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
LICENSED = os.path.join(REPO, "docs", "art", "licensed")
LUM = np.array([0.3, 0.59, 0.11])
GROUND = np.array([112, 164, 79], float)


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


own = load_module("look_trees_owner")
ta = own.ta


def grid(name, px, py, ox, oy):
    a = np.asarray(Image.open(os.path.join(LICENSED, name)).convert("RGB")).astype(float)
    cols, rows = int((a.shape[1] - ox) / px), int((a.shape[0] - oy) / py)
    small = np.zeros((rows, cols, 3))
    for j in range(rows):
        for i in range(cols):
            cx, cy = ox + (i + 0.5) * px, oy + (j + 0.5) * py
            x0, y0 = int(np.floor(cx - 0.5)), int(np.floor(cy - 0.5))
            small[j, i] = a[y0:y0 + 2, x0:x0 + 2].reshape(-1, 3).mean(axis=0)
    return small


def pieces(small, count, near=24):
    H, W = small.shape[:2]
    close = np.sqrt(((small - GROUND) ** 2).sum(-1)) <= near
    outside = np.zeros_like(close)
    q = deque((y, x) for y in range(H) for x in range(W) if (y in (0, H - 1) or x in (0, W - 1)) and close[y, x])
    for y, x in q:
        outside[y, x] = True
    while q:
        y, x = q.popleft()
        for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            ny, nx = y + dy, x + dx
            if 0 <= ny < H and 0 <= nx < W and close[ny, nx] and not outside[ny, nx]:
                outside[ny, nx] = True
                q.append((ny, nx))
    comps = sorted(own.components(~outside), key=len, reverse=True)[:count]
    comps.sort(key=lambda c: (round(min(p[0] for p in c) / 40), min(p[1] for p in c)))
    out = []
    for comp in comps:
        ys = [p[0] for p in comp]
        xs = [p[1] for p in comp]
        y0, x0 = min(ys), min(xs)
        on = np.zeros((max(ys) - y0 + 1, max(xs) - x0 + 1), bool)
        for y, x in comp:
            on[y - y0, x - x0] = True
        rgb = small[y0:y0 + on.shape[0], x0:x0 + on.shape[1]].copy()
        # the greens (leaves and the patch) and the rest (trunk, flower, fruit) each to their own few tones, so a trunk's
        # few pixels keep their shades
        green = np.zeros_like(on)
        for y, x in zip(*np.nonzero(on)):
            r, g, b = rgb[y, x]
            green[y, x] = g > r + 6 and g >= b - 6
        for mask in (on & green, on & ~green):
            if mask.sum() < 8:
                continue
            tones = own.true_tones(rgb[mask], k=10, near=14, least=0.025)
            for y, x in zip(*np.nonzero(mask)):
                rgb[y, x] = tones[np.argmin(((tones - rgb[y, x]) ** 2).sum(-1))]
        out.append((rgb, on))
    return out


def crown_mask(rgb, on):
    """The leaves: the green pixels joined to the topmost green pixel (the crown), not the patch of grass at the foot."""
    green = np.zeros_like(on)
    for y, x in zip(*np.nonzero(on)):
        r, g, b = rgb[y, x]
        green[y, x] = g > r + 6 and g >= b
    comps = own.components(green)
    crown = min(comps, key=lambda c: min(p[0] for p in c))
    m = np.zeros_like(on)
    for y, x in crown:
        m[y, x] = True
    return m


def tones_in(rgb, mask):
    return sorted({tuple(rgb[y, x]) for y, x in zip(*np.nonzero(mask))}, key=lambda c: np.array(c) @ LUM)


def recolour(rgb, mask, palette):
    """Each tone in the mask, by its rank in lightness among the mask's tones, takes the palette's tone at that rank."""
    mine = tones_in(rgb, mask)
    n, m = len(mine), len(palette)
    to = {t: np.array(palette[int(round(i / max(1, n - 1) * (m - 1)))], float) for i, t in enumerate(mine)}
    out = rgb.copy()
    for y, x in zip(*np.nonzero(mask)):
        out[y, x] = to[tuple(rgb[y, x])]
    return out


def trunk_mask(rgb, on, crown):
    """The trunk: what is not crown and not green (the patch), from the crown down."""
    m = np.zeros_like(on)
    for y, x in zip(*np.nonzero(on & ~crown)):
        r, g, b = rgb[y, x]
        m[y, x] = r >= g - 4
    return m


def birch_marks(rgb, trunk, dark):
    """Short dark marks across a birch's trunk, every few rows, alternating sides, above its roots."""
    out = rgb.copy()
    rows = [y for y in range(trunk.shape[0]) if trunk[y].any()]
    if not rows:
        return out
    top, foot = min(rows), max(rows)
    for i, y in enumerate(range(top + 1, foot - 3, 3)):
        xs = np.nonzero(trunk[y])[0]
        if len(xs) < 3:
            continue
        left, right = xs.min(), xs.max()
        width = right - left + 1
        length = max(2, width // 2 if i % 3 == 0 else width // 3)
        start = left + (1 if i % 2 == 0 else max(1, width - length - 1))
        for x in range(start, min(right, start + length)):
            if trunk[y, x]:
                out[y, x] = dark
    return out


def anchor(rgb, on, crown):
    """Where a tree's crown sits on its trunk: the middle of its trunk just under the crown, and the crown's lowest row
    over it."""
    trunk = on & ~crown
    H, W = on.shape
    green_rows = [y for y in range(H) if crown[y].any()]
    # the trunk's columns at its foot
    foot = [x for x in range(W) if trunk[H - 8:H - 3, x].any()]
    mid = int(round(np.mean(foot))) if foot else W // 2
    low = max(y for y in green_rows if crown[y, max(0, mid - 4):mid + 5].any())
    return mid, low


def composed(crown_tree, trunk_tree):
    """One tree's crown (and the branches showing inside it) on another's trunk and patch, the crown where the other's
    sat. Gives the picture, what is there, and which pixels are crown and which are trunk."""
    (crgb, con), (trgb, ton) = crown_tree, trunk_tree
    cc, tc = crown_mask(crgb, con), crown_mask(trgb, ton)
    cx, cy = anchor(crgb, con, cc)
    tx, ty = anchor(trgb, ton, tc)
    top = con & ((np.arange(con.shape[0])[:, None] < cy - 1) | cc)
    bottom = ton & ~tc & (np.arange(ton.shape[0])[:, None] >= ty - 2)
    dx, dy = tx - cx, ty - cy
    H = max(ton.shape[0], con.shape[0] + dy) - min(0, dy)
    W = max(ton.shape[1], con.shape[1] + dx) - min(0, dx)
    ox, oy = -min(0, dx), -min(0, dy)
    rgb = np.zeros((H, W, 3))
    on = np.zeros((H, W), bool)
    is_crown = np.zeros((H, W), bool)
    for y, x in zip(*np.nonzero(bottom)):
        rgb[y + oy, x + ox] = trgb[y, x]
        on[y + oy, x + ox] = True
    for y, x in zip(*np.nonzero(top)):
        rgb[y + oy + dy, x + ox + dx] = crgb[y, x]
        on[y + oy + dy, x + ox + dx] = True
        is_crown[y + oy + dy, x + ox + dx] = True
    ys, xs = np.nonzero(on)
    sl = (slice(ys.min(), ys.max() + 1), slice(xs.min(), xs.max() + 1))
    return rgb[sl], on[sl], is_crown[sl]


def softened(rgb, crown, share=0.5):
    """Leaves whose outline is less sharp: the crown's darkest tone, which draws its rim and the lines between its
    puffs, moved `share` of the way to its next tone."""
    tones = tones_in(rgb, crown)
    if len(tones) < 2:
        return rgb
    d0, d1 = np.array(tones[0], float), np.array(tones[1], float)
    soft = np.round(d0 * (1 - share) + d1 * share)
    out = rgb.copy()
    for y, x in zip(*np.nonzero(crown)):
        if (rgb[y, x] == d0).all():
            out[y, x] = soft
    return out


def lay_on_grass(things, cols, cell, Hrow, labels, path, seed=61):
    rock = load_module("look_rock")
    palms1 = load_module("look_palms")
    rows = (len(things) + cols - 1) // cols
    W = cell * cols
    sheet = np.zeros((Hrow * rows, W, 3))
    for r in range(rows):
        sub = rock.our_grass(W, Hrow, seed=seed + r)
        for c in range(cols):
            i = r * cols + c
            if i >= len(things):
                break
            rgb, on = things[i]
            h, w = on.shape
            ox, oy = c * cell + (cell - w) // 2, Hrow - 3 - h
            palms1.lay(sub, rgb, on, ox, oy)
        sheet[r * Hrow:(r + 1) * Hrow] = sub
    im = ta.to_image(sheet, 3)
    for i, text in enumerate(labels):
        ta.label(im, text, (i % cols) * cell * 3 + 6, (i // cols) * Hrow * 3 + 4)
    im.save(path)
    return im


def main(folder):
    os.makedirs(folder, exist_ok=True)
    trees = pieces(grid("07-trees.png", 4.302, 4.316, 0.894, 3.92), 3)
    palms = pieces(grid("08-palms.png", 4.3, 4.3, 4.2, 1.2), 4)
    for (rgb, on) in trees + palms:
        print(f"look_trees_final: {on.shape[1]} by {on.shape[0]}")
    crowns = [crown_mask(rgb, on) for rgb, on in trees]
    leaf_tones = [tones_in(rgb, m) for (rgb, _), m in zip(trees, crowns)]
    names = ["yellow-green", "dark green", "mid green"]
    # 1. each shape in each colouring
    things, labels = [], []
    for s, (rgb, on) in enumerate(trees):
        for c in range(3):
            things.append((rgb if c == s else recolour(rgb, crowns[s], leaf_tones[c]), on))
            labels.append(f"{s + 1}: {names[c]}" + (" (1:1)" if c == s else ""))
    # 2. birches: trunk 2 under each crown, in two colourings (08:26: "Leaves on birch getting a bit too washed out! And
    #    can we make that trunk 2 only? And some variations of that?")
    old = own.snapped(own.pieces(own.grid()))
    brgb, bon = old[4]
    owners_birch = tones_in(brgb, own.leaves_of(brgb, bon))
    import colorsys

    def fuller(t, sat=1.2, dark=0.92):
        r, g, b = np.array(t) / 255.0
        h, l, s_ = colorsys.rgb_to_hls(r, g, b)
        return np.round(np.array(colorsys.hls_to_rgb(h, l * dark, min(1.0, s_ * sat))) * 255)

    birch_greens = {"ours": [ta.hexc(h) for h in ("#043523", "#0f4a34", "#23674e", "#388d5e", "#44af66", "#6cc47e")],
                    "yours, fuller": [fuller(t) for t in owners_birch]}
    # a white bark: its rim a blue grey, through greys to the owner's birch cream and a near white
    birch_bark = [ta.hexc(h) for h in ("#3e4048", "#8e9098", "#c4c6c0", "#d8dcbf", "#f0f0e6")]
    dark_mark = ta.hexc("#2b2b30")
    for gname, greens in birch_greens.items():
        for s_ in range(3):
            rgb, on, is_crown = composed(trees[s_], trees[1])
            green = np.zeros_like(on)
            for y, x in zip(*np.nonzero(on)):
                r, g, b = rgb[y, x]
                green[y, x] = g > r + 6 and g >= b - 6
            leaves = is_crown & green
            bark = on & ~green
            b2 = recolour(rgb, leaves, greens)
            b2 = recolour(b2, bark, birch_bark)
            b2 = birch_marks(b2, bark & ~is_crown, dark_mark)
            things.append((b2, on))
            labels.append(f"birch {s_ + 1}: {gname}")
    lay_on_grass(things, 3, 74, 84, labels, os.path.join(folder, "trees-final.png"))
    # 3. palms: 1:1, the greens swapped between the round and the feather palms, and a drier colouring for the desert
    pcrowns = [crown_mask(rgb, on) for rgb, on in palms]
    ptones = [tones_in(rgb, m) for (rgb, _), m in zip(palms, pcrowns)]
    gold = own.GOLD
    pthings, plabels = [], []
    pnames = ["round", "round, flower", "feather", "feather, fruit"]
    for k, (rgb, on) in enumerate(palms):
        pthings.append((rgb, on))
        plabels.append(f"{pnames[k]} (1:1)")
    lay_on_grass(pthings, 4, 66, 86, plabels, os.path.join(folder, "palms-final.png"), seed=71)


def seam_energy(rgb, on, used):
    """How much a pixel would show if its seam were doubled or taken out: how much it differs from its neighbours; the
    crown's outline and the pixel inside it, far more (a seam through them makes a flat run); outside the crown, less than
    that (a seam there only shifts its row a pixel, and the outline is jagged); a pixel of a seam already used, more."""
    H, W = on.shape
    e = np.full((H, W), 5e3)  # outside: a seam may pass here, shifting that row a pixel
    for y, x in zip(*np.nonzero(on)):
        d = 0.0
        edge = False
        for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            ny, nx = y + dy, x + dx
            if 0 <= ny < H and 0 <= nx < W and on[ny, nx]:
                d += np.abs(rgb[y, x] - rgb[ny, nx]).sum()
            else:
                edge = True
        # an outline pixel (two pixels in from the edge) is never doubled nor taken: a seam would make a flat run of it
        if edge or any(0 <= y + dy < H and 0 <= x + dx < W and not on[y + dy, x + dx]
                       for dy in (-2, -1, 0, 1, 2) for dx in (-2, -1, 0, 1, 2) if abs(dy) + abs(dx) == 2):
            d += 5e4
        e[y, x] = d
    return e + used


def vertical_seam(e):
    H, W = e.shape
    cost = e.copy()
    back = np.zeros((H, W), int)
    for y in range(1, H):
        for x in range(W):
            lo, hi = max(0, x - 1), min(W, x + 2)
            k = lo + int(np.argmin(cost[y - 1, lo:hi]))
            back[y, x] = k
            cost[y, x] += cost[y - 1, k]
    x = int(np.argmin(cost[-1]))
    seam = [x]
    for y in range(H - 1, 0, -1):
        x = back[y, x]
        seam.append(x)
    return seam[::-1]


def carve_wide(rgb, on, n):
    """`n` columns more (n > 0) or fewer (n < 0): each a seam a pixel wide down the crown where it is flattest, doubled or
    taken out; so every pixel of the result is one of the crown's own."""
    used = np.zeros(on.shape)
    for _ in range(abs(n)):
        seam = vertical_seam(seam_energy(rgb, on, used))
        H, W = on.shape
        if n > 0:
            r2 = np.zeros((H, W + 1, 3))
            o2 = np.zeros((H, W + 1), bool)
            u2 = np.zeros((H, W + 1))
            for y, x in enumerate(seam):
                r2[y] = np.concatenate([rgb[y, :x + 1], rgb[y, x:]])
                o2[y] = np.concatenate([on[y, :x + 1], on[y, x:]])
                u2[y] = np.concatenate([used[y, :x + 1], used[y, x:]])
                u2[y, x:x + 2] += 400
        else:
            r2 = np.zeros((H, W - 1, 3))
            o2 = np.zeros((H, W - 1), bool)
            u2 = np.zeros((H, W - 1))
            for y, x in enumerate(seam):
                r2[y] = np.concatenate([rgb[y, :x], rgb[y, x + 1:]])
                o2[y] = np.concatenate([on[y, :x], on[y, x + 1:]])
                u2[y] = np.concatenate([used[y, :x], used[y, x + 1:]])
        rgb, on, used = r2, o2, u2
    return rgb, on


def carve(rgb, on, dw, dh):
    """The crown `dw` pixels wider and `dh` taller (either may be less than nothing), by seams of its own pixels."""
    rgb, on = carve_wide(rgb, on, dw)
    rt, ot = carve_wide(rgb.transpose(1, 0, 2), on.T, dh)
    return rt.transpose(1, 0, 2), ot.T


def split(rgb, on):
    """A tree as its crown (and what shows inside it) and its trunk with its patch, and where the crown sat."""
    crown = crown_mask(rgb, on)
    mid, low = anchor(rgb, on, crown)
    rows = np.arange(on.shape[0])[:, None]
    top = on & ((rows < low - 1) | crown)
    bottom = on & ~crown & (rows >= low - 2)
    return (rgb, top), (rgb, bottom), (mid, low)


def assemble(crown_part, trunk_part, crown_at, trunk_at):
    """A crown on a trunk: the crown's foot (its middle, its lowest row) on the trunk's meeting point."""
    (crgb, con), (trgb, ton) = crown_part, trunk_part
    (cx, cy), (tx, ty) = crown_at, trunk_at
    dx, dy = tx - cx, ty - cy
    H = max(ton.shape[0], con.shape[0] + dy) - min(0, dy)
    W = max(ton.shape[1], con.shape[1] + dx) - min(0, dx)
    ox, oy = -min(0, dx), -min(0, dy)
    rgb = np.zeros((H, W, 3))
    on = np.zeros((H, W), bool)
    for y, x in zip(*np.nonzero(ton)):
        rgb[y + oy, x + ox] = trgb[y, x]
        on[y + oy, x + ox] = True
    for y, x in zip(*np.nonzero(con)):
        rgb[y + oy + dy, x + ox + dx] = crgb[y, x]
        on[y + oy + dy, x + ox + dx] = True
    ys, xs = np.nonzero(on)
    sl = (slice(ys.min(), ys.max() + 1), slice(xs.min(), xs.max() + 1))
    return rgb[sl], on[sl]


def crown_box(rgb, on):
    ys, xs = np.nonzero(on)
    return rgb[ys.min():ys.max() + 1, xs.min():xs.max() + 1], on[ys.min():ys.max() + 1, xs.min():xs.max() + 1], \
        xs.min(), ys.min()


def darker(rgb, on, tones, steps=1):
    """Every tone a step (or more) darker along the crown's own tones: for a part set behind, deeper in the crown."""
    rank = {t: i for i, t in enumerate(tones)}
    out = rgb.copy()
    for y, x in zip(*np.nonzero(on)):
        i = rank.get(tuple(rgb[y, x]))
        if i is not None:
            out[y, x] = np.array(tones[max(0, i - steps)], float)
    return out


def trunk_rows(rgb, on, at, n):
    """The trunk `n` rows longer (or shorter): rows of its straight middle doubled or taken out, its roots and patch and
    the place it meets the crown left as they are."""
    H = on.shape[0]
    green = np.zeros_like(on)
    for y, x in zip(*np.nonzero(on)):
        r, g, b = rgb[y, x]
        green[y, x] = g > r + 6 and g >= b - 6
    patch_top = min([y for y in range(H) if green[y].any()] or [H])
    lo, hi = at[1] + 3, patch_top - 3
    if hi <= lo:
        return rgb, on
    band = (lo + hi) // 2
    if n >= 0:
        rows = list(range(band + 1)) + [band] * n + list(range(band + 1, H))
    else:
        cut = set(range(band, min(hi, band - n)))
        rows = [y for y in range(H) if y not in cut]
    return rgb[rows], on[rows]


def layered(layers):
    """Parts laid in order, each (rgb, on, x, y) at its place on one canvas; gives the canvas cut to what is there."""
    x0 = min(x for _, _, x, _ in layers)
    y0 = min(y for _, _, _, y in layers)
    x1 = max(x + o.shape[1] for _, o, x, _ in layers)
    y1 = max(y + o.shape[0] for _, o, _, y in layers)
    rgb = np.zeros((y1 - y0, x1 - x0, 3))
    on = np.zeros((y1 - y0, x1 - x0), bool)
    for r, o, x, y in layers:
        for yy, xx in zip(*np.nonzero(o)):
            rgb[yy + y - y0, xx + x - x0] = r[yy, xx]
            on[yy + y - y0, xx + x - x0] = True
    return rgb, on


def tree_variant(crown, trunk, foot, trunk_at, tones, plan):
    """A tree from the chosen crown's own pixels by a plan: the trunk lengthened or shortened, the crown shrunk by seams,
    and whole copies of it, shrunk, set behind it a step darker (their middles at offsets in crown widths and heights),
    each low enough that its foot hides behind the crown in front."""
    crgb, con = crown
    if plan.get("shrink"):
        crgb, con = carve(crgb, con, -plan["shrink"], -plan["shrink"])
        foot = (int(round(foot[0] * con.shape[1] / crown[1].shape[1])), foot[1] - plan["shrink"])
    trgb, ton = trunk
    if plan.get("trunk"):
        trgb, ton = trunk_rows(trgb, ton, trunk_at, plan["trunk"])
    H, W = con.shape
    layers = []
    # the trunk, its meeting point under the crown's foot
    layers.append((trgb, ton, foot[0] - trunk_at[0], foot[1] - trunk_at[1]))
    behind = []
    for (shrink, fx, fy, steps) in plan.get("behind", []):
        # a whole crown, its outline complete (a part cut from one would show its cut), shrunk and set behind
        r2, o2 = carve(crgb, con, -shrink, -shrink) if shrink else (crgb.copy(), con.copy())
        x = int(round(fx * W + (W - o2.shape[1]) / 2))
        y = int(round(fy * H + (H - o2.shape[0]) / 2))
        behind.append((darker(r2, o2, tones, steps), o2, x, y))
    # parts behind first, the farthest (highest) first; then the crown itself over them all
    behind.sort(key=lambda l: l[3])
    layers = behind + layers + [(crgb, con, 0, 0)]
    return layered(layers)


PLANS = [
    ("as chosen", {}),
    ("tall, a second tier", {"trunk": 4, "behind": [(10, 0.1, -0.34, 1)]}),
    ("broad, spreading", {"trunk": -2, "behind": [(8, -0.32, 0.1, 1), (10, 0.32, 0.02, 1)]}),
    ("lofty, high trunk", {"trunk": 12, "shrink": 4}),
    ("leaning crown", {"trunk": 2, "behind": [(4, 0.26, -0.28, 1)]}),
    ("young, small", {"trunk": -4, "shrink": 12}),
    ("towering, three tiers", {"trunk": 6, "behind": [(8, -0.06, -0.32, 1), (18, 0.08, -0.6, 2)]}),
]


def kinds(folder):
    """Each kind with the leaves of the one the owner chose (09:59, 10:03): every birch the leaves of the round-crowned
    birch (crown 2 on trunk 2), every regular tree the smaller leaves of the third tree in the second's dark greens, every
    jungle tree those of the first tree; and variants within each (`PLANS`, 10:02: "Be a bit more creative please. Also
    different tallness"): its trunk longer or shorter, its crown shrunk, and whole copies of it set behind a step darker
    for a second or third tier, a broad spread or a lean; on the owner's three trunks (the birch on trunk 2 alone)."""
    trees = pieces(grid("07-trees.png", 4.302, 4.316, 0.894, 3.92), 3)
    greens = [ta.hexc(h) for h in ("#043523", "#0f4a34", "#23674e", "#388d5e", "#44af66", "#6cc47e")]
    bark_tones = [ta.hexc(h) for h in ("#3e4048", "#8e9098", "#c4c6c0", "#d8dcbf", "#f0f0e6")]

    def birchy(rgb, on):
        crown = crown_mask(rgb, on)
        green = np.zeros_like(on)
        for y, x in zip(*np.nonzero(on)):
            r, g, b = rgb[y, x]
            green[y, x] = g > r + 6 and g >= b - 6
        b2 = recolour(rgb, crown, greens)
        bark = on & ~green
        b2 = recolour(b2, bark, bark_tones)
        rows = [y for y in range(on.shape[0]) if crown[y].any()]
        trunk_only = bark.copy()
        trunk_only[:max(rows) + 1] = False
        b2 = birch_marks(b2, trunk_only, ta.hexc("#2b2b30"))
        return softened(b2, crown), on

    regular = recolour(trees[2][0], crown_mask(*trees[2]), tones_in(trees[1][0], crown_mask(*trees[1])))
    sources = {
        "jungle": (softened(trees[0][0], crown_mask(*trees[0])), trees[0][1]),
        "regular": (softened(regular, crown_mask(regular, trees[2][1])), trees[2][1]),
        "birch": birchy(*trees[1]),
    }
    for kind, (rgb, on) in sources.items():
        crown_part, trunk_part, at = split(rgb, on)
        tones = tones_in(rgb, crown_mask(rgb, on))
        trunks = [(trunk_part, at)]
        if kind != "birch":
            for k in (0, 1, 2):
                if (kind == "jungle" and k == 0) or (kind == "regular" and k == 2):
                    continue
                r, o = trees[k]
                _, tp, tat = split(r, o)
                trunks.append((tp, tat))
        crgb, con, x0, y0 = crown_box(*crown_part)
        foot = (at[0] - x0, at[1] - y0)
        things, labels = [], []
        for n, (name, plan) in enumerate(PLANS):
            tp, tat = trunks[n % len(trunks)]
            things.append(tree_variant((crgb, con), tp, foot, tat, tones, plan))
            labels.append(name)
        lay_on_grass(things, 4, 84, 118, labels, os.path.join(folder, f"kind-{kind}.png"),
                     seed={"jungle": 101, "regular": 111, "birch": 121}[kind])
        print(f"look_trees_final: {kind}: {len(things)} variants")


def board(folder):
    """The owner's choice (09:54): each kind of tree its own leaves, about three versions of each, all four palms, and
    across the board the leaves' outline a little less sharp."""
    trees = pieces(grid("07-trees.png", 4.302, 4.316, 0.894, 3.92), 3)
    palms = pieces(grid("08-palms.png", 4.3, 4.3, 4.2, 1.2), 4)
    crowns = [crown_mask(rgb, on) for rgb, on in trees]
    leaf_tones = [tones_in(rgb, m) for (rgb, _), m in zip(trees, crowns)]
    things, labels = [], []
    # jungle: the first tree's yellow-green leaves, on each shape (the first 1:1); regular: the second tree's dark greens,
    # the third shape first
    for kind, colouring, order in (("jungle", 0, (0, 1, 2)), ("regular", 1, (2, 0, 1))):
        for n, sh in enumerate(order):
            rgb, on = trees[sh]
            if sh != colouring:
                rgb = recolour(rgb, crowns[sh], leaf_tones[colouring])
            things.append((softened(rgb, crowns[sh]), on))
            labels.append(f"{kind} {n + 1}")
    # birch: our birch greens, each crown on the second tree's trunk, the second crown first
    greens = [ta.hexc(h) for h in ("#043523", "#0f4a34", "#23674e", "#388d5e", "#44af66", "#6cc47e")]
    bark_tones = [ta.hexc(h) for h in ("#3e4048", "#8e9098", "#c4c6c0", "#d8dcbf", "#f0f0e6")]
    for n, sh in enumerate((1, 0, 2)):
        rgb, on, is_crown = composed(trees[sh], trees[1])
        green = np.zeros_like(on)
        for y, x in zip(*np.nonzero(on)):
            r, g, b = rgb[y, x]
            green[y, x] = g > r + 6 and g >= b - 6
        leaves = is_crown & green
        bark = on & ~green
        b2 = recolour(rgb, leaves, greens)
        b2 = recolour(b2, bark, bark_tones)
        b2 = birch_marks(b2, bark & ~is_crown, ta.hexc("#2b2b30"))
        things.append((softened(b2, leaves), on))
        labels.append(f"birch {n + 1}")
    lay_on_grass(things, 3, 74, 84, labels, os.path.join(folder, "board-trees.png"), seed=81)
    pthings = [(softened(rgb, crown_mask(rgb, on)), on) for rgb, on in palms]
    lay_on_grass(pthings, 4, 66, 86, ["round palm", "round, in flower", "feather palm", "feather, in fruit"],
                 os.path.join(folder, "board-palms.png"), seed=91)
    # close: the outline before and after, on the jungle tree and a palm
    before = [trees[0], palms[2]]
    after = [things[0], pthings[2]]
    pairs = []
    for (r1, o1), (r2, o2) in zip(before, after):
        pairs += [(r1, o1), (r2, o2)]
    lay_on_grass(pairs, 4, 66, 86, ["jungle, before", "after", "palm, before", "after"],
                 os.path.join(folder, "board-outline.png"), seed=95)


if __name__ == "__main__":
    if len(sys.argv) > 1 and sys.argv[1] == "--kinds":
        kinds(sys.argv[2] if len(sys.argv) > 2 else os.path.join(REPO, "build", "mockups", "trees-final"))
        sys.exit(0)
    if len(sys.argv) > 1 and sys.argv[1] == "--board":
        board(sys.argv[2] if len(sys.argv) > 2 else os.path.join(REPO, "build", "mockups", "trees-final"))
        sys.exit(0)
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "trees-final"))
