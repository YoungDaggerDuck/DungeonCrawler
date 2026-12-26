# Palms, round 2: the owner's own palms copied 1:1, then small adjustments (20 December 2026, 08:16: "Have something closer
# to the end stages of these two! My art - for now copy 1:1 and THEN make small adjustments!"). Mock-ups only.
#
# The picture is docs/art/licensed/05-palms.jpg: two palms in five stages each, about 3.4 screen pixels to a pixel. Its grid
# is 3.425 screen pixels from x 0.02 and y 0.62 (found by where the colour changes fall). Each pixel of the art is the mean
# of the two by two screen pixels at its cell's middle; the plain ground round them, as far as it joins the picture's edge,
# is let go; the four end stages are the
# four largest pieces right of x 120 (a broad-leaved palm and the same in flower, a feather palm and the same in fruit).
# Their colours are brought back from the JPEG's blur to a palette of 36 (median cut over all four), and a colour in
# fewer than three pixels is snapped to its nearest common one.
#
# Three ways each:
#   A  1:1, on the owner's own ground;
#   B  1:1, set on our grass with its own ground patch, lit as ours are (its shadow cast from its own pixels);
#   C  small adjustments: the patch of ground under it is our foot (decision 0097: a deep green down its sides and a skirt
#      of blades), and its dark rim is the thing's own darkest tone a step lighter on its top and left, where the light
#      falls, so it reads as ours do (decision 0015: nothing has an outline), dark still below and on the right.
#
#   python3 -I tools/mockups/look_palms2.py [folder]      (build/mockups/palms2 by default)

import importlib.util
import os
import sys
from collections import Counter, deque

import numpy as np
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
PICTURE = os.path.join(REPO, "docs", "art", "licensed", "05-palms.jpg")
PITCH, OX, OY = 3.425, 0.02, 0.62
NAMES = ["broad palm", "broad palm in flower", "feather palm", "feather palm in fruit"]


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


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


def pieces(small):
    """The four end stages: the plain ground let go, the four largest pieces right of x 120, in reading order."""
    flat = small.reshape(-1, 3)
    keys = [tuple((c // 6).astype(int)) for c in flat]
    common = Counter(keys).most_common(1)[0][0]
    ground = flat[[k == common for k in keys]].mean(axis=0)
    near = np.sqrt(((small - ground) ** 2).sum(-1)) <= 16
    H, W = near.shape
    # the ground is what is near its colour and joins the picture's edge; a light leaf inside a crown stays
    outside = np.zeros_like(near)
    q = deque((y, x) for y in range(H) for x in range(W) if (y in (0, H - 1) or x in (0, W - 1)) and near[y, x])
    for y, x in q:
        outside[y, x] = True
    while q:
        y, x = q.popleft()
        for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            ny, nx = y + dy, x + dx
            if 0 <= ny < H and 0 <= nx < W and near[ny, nx] and not outside[ny, nx]:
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
    big = [c for c in found if len(c) > 300 and min(x for _, x in c) > 120]
    big.sort(key=lambda c: (min(y for y, _ in c) > H // 2, min(x for _, x in c)))
    out = []
    for cells in big[:4]:
        ys = [y for y, _ in cells]
        xs = [x for _, x in cells]
        y0, x0 = min(ys), min(xs)
        mask = np.zeros((max(ys) - y0 + 1, max(xs) - x0 + 1), bool)
        for y, x in cells:
            mask[y - y0, x - x0] = True
        out.append((small[y0:y0 + mask.shape[0], x0:x0 + mask.shape[1]].copy(), mask))
    return out, ground


def snapped(parts, colours=36):
    """Every part's colours brought to one palette: median cut, then a colour in fewer than three pixels to its nearest."""
    strip = np.concatenate([rgb[on] for rgb, on in parts])
    img = Image.fromarray(strip.reshape(1, -1, 3).astype(np.uint8))
    q = img.quantize(colors=colours, method=Image.Quantize.MEDIANCUT)
    pal = np.array(q.getpalette()[:colours * 3]).reshape(-1, 3).astype(float)

    def nearest(c, among):
        return among[np.argmin(((among - c) ** 2).sum(-1))]

    out = []
    for rgb, on in parts:
        r = rgb.copy()
        for y, x in zip(*np.nonzero(on)):
            r[y, x] = nearest(rgb[y, x], pal)
        out.append([r, on])
    count = Counter(tuple(r[y, x]) for r, on in out for y, x in zip(*np.nonzero(on)))
    common = np.array([c for c, n in count.items() if n >= 3])
    for r, on in out:
        for y, x in zip(*np.nonzero(on)):
            if count[tuple(r[y, x])] < 3:
                r[y, x] = nearest(r[y, x], common)
    return [(r, on) for r, on in out], len(common)


def greenish(c):
    return c[1] > c[0] + 12 and c[1] > c[2]


def patch_of(rgb, on):
    """The owner's patch of ground round its foot: the green pieces wholly below the crown."""
    H, W = on.shape
    green = np.zeros_like(on)
    for y, x in zip(*np.nonzero(on)):
        green[y, x] = greenish(rgb[y, x])
    seen = np.zeros_like(on)
    comps = []
    for j in range(H):
        for i in range(W):
            if green[j, i] and not seen[j, i]:
                q = deque([(j, i)])
                seen[j, i] = True
                cells = []
                while q:
                    y, x = q.popleft()
                    cells.append((y, x))
                    for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                        ny, nx = y + dy, x + dx
                        if 0 <= ny < H and 0 <= nx < W and green[ny, nx] and not seen[ny, nx]:
                            seen[ny, nx] = True
                            q.append((ny, nx))
                comps.append(cells)
    crown = min(comps, key=lambda c: min(y for y, _ in c))
    crown_bottom = max(y for y, _ in crown)
    patch = np.zeros_like(on)
    for cells in comps:
        if min(y for y, _ in cells) > crown_bottom - 2 and cells is not crown:
            for y, x in cells:
                patch[y, x] = True
    # below the crown only the trunk stays: its browns (red at least the green), and its dark edge beside them
    def brown(y, x):
        return 0 <= y < H and 0 <= x < W and on[y, x] and rgb[y, x][0] >= rgb[y, x][1]
    for y in range(crown_bottom + 2, H):
        for x in range(W):
            if not on[y, x] or brown(y, x):
                continue
            dark = rgb[y, x] @ np.array([0.3, 0.59, 0.11]) < 70
            if dark and any(brown(y + dy, x + dx) for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0))):
                patch[y, x] = False
            else:
                patch[y, x] = True
    return patch


def without_patch(rgb, on):
    patch = patch_of(rgb, on)
    keep = on & ~patch
    ys = np.nonzero(keep.any(1))[0]
    xs = np.nonzero(keep.any(0))[0]
    return rgb[ys[0]:ys[-1] + 1, xs[0]:xs[-1] + 1].copy(), keep[ys[0]:ys[-1] + 1, xs[0]:xs[-1] + 1].copy()


def softened(rgb, on):
    """Its dark rim on the top and left a step lighter: the darkest tone of the part it rims, where the light falls."""
    out = rgb.copy()
    H, W = on.shape
    lum = rgb @ np.array([0.3, 0.59, 0.11])
    for y, x in zip(*np.nonzero(on)):
        up = y == 0 or not on[y - 1, x]
        left = x == 0 or not on[y, x - 1]
        if not (up or left) or lum[y, x] > 60:
            continue
        # the tones just inside, below and to the right
        inner = [rgb[y + dy, x + dx] for dy, dx in ((1, 0), (0, 1), (2, 0), (0, 2), (1, 1))
                 if 0 <= y + dy < H and 0 <= x + dx < W and on[y + dy, x + dx] and lum[y + dy, x + dx] > 60]
        if inner:
            darkest = min(inner, key=lambda c: c @ np.array([0.3, 0.59, 0.11]))
            out[y, x] = darkest * 0.78
    return out


try:
    FONT = ImageFont.load_default(size=16)
except TypeError:
    FONT = ImageFont.load_default()


def to_image(img, s):
    return Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((img.shape[1] * s, img.shape[0] * s), Image.NEAREST)


def label(im, text, x, y):
    ImageDraw.Draw(im).text((x, y), text, fill=(240, 244, 232), font=FONT, stroke_width=3, stroke_fill=(24, 36, 30))


def main(folder):
    os.makedirs(folder, exist_ok=True)
    rock = load_module("look_rock")
    palms1 = load_module("look_palms")
    raw, ground = pieces(grid())
    parts, ncol = snapped(raw)
    for (rgb, on), name in zip(parts, NAMES):
        print(f"look_palms2: {name}, {on.shape[1]} by {on.shape[0]}")
    print(f"look_palms2: {ncol} colours")
    adjusted = []
    for i, (rgb, on) in enumerate(parts):
        r, o = without_patch(rgb, on)
        r = softened(r, o)
        r, o = palms1.footed(r, o, seed=i)
        adjusted.append((r, o))
    lic = load_module("look_trees_licensed")
    brgb, bon = lic.load()["broadleaf"]
    broadleaf = palms1.footed(brgb.astype(float), bon, seed=11)

    cell = 78
    rows = [("A  1:1, on the owner's ground", "plain"), ("B  1:1 on our grass", "grass"), ("C  small adjustments", "adjusted")]
    W, Hrow = cell * 5, 96
    sheet = np.zeros((Hrow * 3, W, 3))
    for r, (title, how) in enumerate(rows):
        if how == "plain":
            sheet[r * Hrow:(r + 1) * Hrow] = ground
        else:
            sheet[r * Hrow:(r + 1) * Hrow] = rock.our_grass(W, Hrow, seed=3 + r)
        things = parts if how != "adjusted" else adjusted
        if how != "plain":
            things = [broadleaf] + list(things)
        else:
            things = [None] + list(things)
        for k, t in enumerate(things):
            if t is None:
                continue
            rgb, on = t
            h, w = on.shape
            ox, oy = k * cell + (cell - w) // 2, r * Hrow + Hrow - 4 - h
            if how != "plain":
                sub = sheet[r * Hrow:(r + 1) * Hrow]
                palms1.shadow_of(sub, rgb, on, ox, oy - r * Hrow, oy - r * Hrow + h - 2)
            palms1.lay(sheet, rgb, on, ox, oy)
    im = to_image(sheet, 3)
    for r, (title, _) in enumerate(rows):
        label(im, title, 6, r * Hrow * 3 + 4)
        if r:
            label(im, "your broadleaf", 6, r * Hrow * 3 + 24)
    im.save(os.path.join(folder, "palms2-sheet.png"))

    # each adjusted palm beside its 1:1 copy, at 6x
    for i, name in enumerate(NAMES):
        (r1, o1), (r2, o2) = parts[i], adjusted[i]
        h = max(o1.shape[0], o2.shape[0]) + 6
        w = o1.shape[1] + o2.shape[1] + 24
        img = rock.our_grass(w, h, seed=i)
        img[:, :o1.shape[1] + 8] = ground
        palms1.lay(img, r1, o1, 4, h - 3 - o1.shape[0])
        x2 = o1.shape[1] + 14
        palms1.shadow_of(img, r2, o2, x2, h - 3 - o2.shape[0], h - 5)
        palms1.lay(img, r2, o2, x2, h - 3 - o2.shape[0])
        im = to_image(img, 6)
        label(im, f"{name}: 1:1 and adjusted", 6, 4)
        im.save(os.path.join(folder, f"palm2-{i + 1}.png"))

    # an oasis with the adjusted palms
    W, H = 300, 236
    img = palms1.textured(W, H, palms1.ASH, 2)
    grass = rock.our_grass(W, H, seed=9)
    silt = palms1.textured(W, H, palms1.SILT, 4)
    water = palms1.textured(W, H, palms1.WATER[:4], 6)
    cx, cy = 150, 142
    for y in range(H):
        for x in range(W):
            q = ((x - cx) / 132) ** 2 + ((y - cy) / 82) ** 2
            wob = 0.05 * np.sin(x * 0.11) + 0.04 * np.sin(y * 0.17 + 1)
            if q + wob < 0.30:
                img[y, x] = water[y, x]
            elif q + wob < 0.40:
                img[y, x] = silt[y, x]
            elif q + wob < 1.0:
                img[y, x] = grass[y, x]
    spots = [(0, 64, 104), (2, 214, 98), (1, 136, 80), (3, 262, 156), (2, 34, 172), (0, 238, 222), (3, 96, 224)]
    spots.sort(key=lambda s: s[2])
    for k, x, y in spots:
        rgb, on = adjusted[k]
        h, w = on.shape
        palms1.shadow_of(img, rgb, on, x - w // 2, y - h, y - 2)
    for k, x, y in spots:
        rgb, on = adjusted[k]
        h, w = on.shape
        palms1.lay(img, rgb, on, x - w // 2, y - h)
    to_image(img, 3).save(os.path.join(folder, "palms2-oasis.png"))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "palms2"))
