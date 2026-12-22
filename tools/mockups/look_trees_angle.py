# The meadow's trees seen from the palms' angle, and the palms a little more saturated: mock-ups only (the owner, 20 December
# 2026, 08:22: "I love B but 1. Show me a little more saturated version leaves 2: the palms are a little more 'top-down'
# angle 3d looking! Can we get our old trees form the same angle? And make their trunks and crowns similar a tad more 3d
# looking? Without making them 3d").
#
# The palms are round 2's B (tools/mockups/look_palms2.py: the owner's own palms 1:1, their patch of ground and all, on our
# grass), their leaves made more saturated by a fifth and by two fifths.
#
# The broadleaf and the birch are drawn again in the owner's colours (docs/art/licensed/01-trees.png, decision 0090) as the
# palms are seen: from above and in front. A crown is a dome of leafy clumps: each clump sits on the dome, is seen where
# the dome puts it and laid back to front by how near the eye it is, and is lit as a ball (its top and upper left lit,
# its lower right in shade), more where the dome faces up; a leaf pattern of small scales lies over it, and a ring of the
# darkest tone round each clump parts it from the one behind, as the palms' lobes are parted. Its underside over the trunk
# is in shade. A trunk is lit as a column: a light strip a third in from its left, dark at both sides, bark over it
# (fissures for the broadleaf, the birch's dark marks across its white), its foot curving where it meets the ground, its
# top darkened under the crown. Each stands on the palms' own patch of ground.
#
#   python3 -I tools/mockups/look_trees_angle.py [folder]      (build/mockups/trees-angle by default)

import colorsys
import importlib.util
import math
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


def hexc(s):
    s = s.lstrip("#")
    return np.array([int(s[i:i + 2], 16) for i in (0, 2, 4)], dtype=float)


# The owner's broadleaf and birch, darkest first; each crown ramp has a lighter tip of its own for the clumps' tops.
BROAD = [hexc(c) for c in ("#032c18", "#073d23", "#0d5b2a", "#1a7e3b", "#249c4c", "#46b558")]
BROAD_BARK = [hexc(c) for c in ("#472514", "#61341e", "#785129", "#96693d", "#ab7744")]
BIRCH = [hexc(c) for c in ("#043523", "#0f4a34", "#23674e", "#388d5e", "#44af66", "#6cc47e")]
BIRCH_BARK = [hexc(c) for c in ("#2f354a", "#6b758f", "#8b93af", "#b3b9d1", "#cdd2e6")]
BIRCH_MARK = [hexc(c) for c in ("#1b2033", "#434965")]

LIGHT = np.array([-0.45, -0.6, 0.66])
LIGHT = LIGHT / np.linalg.norm(LIGHT)
BAYER = np.array([[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]) / 16.0


class Canvas:
    def __init__(self, w, h):
        self.w, self.h = w, h
        self.rgb = np.zeros((h, w, 3))
        self.on = np.zeros((h, w), bool)

    def put(self, x, y, c):
        if 0 <= x < self.w and 0 <= y < self.h:
            self.rgb[y, x] = c
            self.on[y, x] = True

    def crop(self):
        ys, xs = np.nonzero(self.on)
        return self.rgb[ys.min():ys.max() + 1, xs.min():xs.max() + 1].copy(), self.on[ys.min():ys.max() + 1, xs.min():xs.max() + 1].copy()


def hashf(x, y, s):
    n = (x * 374761393 + y * 668265263 + s * 2246822519) & 0xFFFFFFFF
    n = ((n ^ (n >> 13)) * 1274126177) & 0xFFFFFFFF
    return ((n ^ (n >> 16)) & 0xFFFF) / 65535.0


TEXTURES = {}


def texture_of(kind, ramp):
    """The owner's own leaves: the old crown's middle, each pixel as its tone's place in the ramp (0 darkest)."""
    if kind in TEXTURES:
        return TEXTURES[kind]
    lic = load_module("look_trees_licensed")
    rgb, on = lic.load()[kind]
    tones = np.array(ramp[:5])
    win = rgb[8:36, 8:38] if kind == "broadleaf" else rgb[8:34, 8:36]
    idx = np.zeros(win.shape[:2], int)
    for y in range(win.shape[0]):
        for x in range(win.shape[1]):
            idx[y, x] = int(np.argmin(((tones - win[y, x]) ** 2).sum(-1)))
    TEXTURES[kind] = idx
    return idx


def clump(cv, cx, cy, rx, ry, ramp, bias, seed, bump=0.09, scale=3, texture=None):
    """A leafy clump: a ball seen from in front, lit from the upper left and above, filled with the owner's own leaves
    (each leaf's tone shifted by the light on the ball), its edge ragged where the leaves are dark, darker along its
    lower right."""
    ph = (seed * 1.7) % 6.28
    x0, x1 = int(cx - rx * 1.2) - 1, int(cx + rx * 1.2) + 2
    y0, y1 = int(cy - ry * 1.2) - 1, int(cy + ry * 1.2) + 2
    top = len(ramp) - 1
    th_, tw_ = texture.shape
    ox, oy = (seed * 7) % tw_, (seed * 5) % th_
    for y in range(y0, y1):
        for x in range(x0, x1):
            dx, dy = (x + 0.5 - cx) / rx, (y + 0.5 - cy) / ry
            th = math.atan2(dy, dx)
            edge = 1 + bump * (0.6 * math.sin(7 * th + ph) + 0.4 * math.sin(12 * th + 2 * ph))
            r = math.hypot(dx, dy) / edge
            if r > 1.05:
                continue
            leaf = texture[(y + oy) % th_, (x + ox) % tw_]
            if r > 0.86 and leaf <= 1:
                continue  # a ragged edge: where the owner's leaves are dark at the rim, the clump ends
            if r > 1.0 and leaf < 3:
                continue
            nx, ny = dx / edge, dy / edge
            nz = math.sqrt(max(0.0, 1 - min(1.0, nx * nx + ny * ny)))
            lit = nx * LIGHT[0] + ny * LIGHT[1] + nz * LIGHT[2]
            shift = (lit - 0.5) * 2.2 + bias * 0.8
            if r > 0.8 and (dx * 0.6 + dy) > -0.1:
                shift -= 1.0
            t = leaf + shift + (BAYER[y % 4, x % 4] - 0.5) * 0.8
            cv.put(x, y, ramp[int(np.clip(round(t), 0, top))])


def dome(cv, cx, cy, radius, height, ramp, seed, tilt=55, count=26, size=(0.42, 0.52), squash=0.82, bump=0.09, kind="broadleaf"):
    """A crown: clumps on a dome `radius` wide and `height` high over its middle, seen tilted `tilt` degrees from level,
    laid back to front."""
    rng = np.random.default_rng(seed)
    st, ct = math.sin(math.radians(tilt)), math.cos(math.radians(tilt))
    lobes = []
    # rings from the rim in to the top, spaced so they cover it
    rings = [(1.0, 7), (0.55, 5), (0.0, 1)]
    k = 0
    for rr, n in rings:
        off = rng.random() * 6.28
        for i in range(n):
            a = off + i * 6.28 / n + rng.normal(0, 0.12)
            X = radius * rr * math.cos(a)
            Y = radius * rr * math.sin(a)
            Z = height * math.sqrt(max(0.0, 1 - rr * rr)) + rng.normal(0, 0.6)
            sx = cx + X
            sy = cy + Y * st - Z * ct
            depth = Y * ct + Z * st
            r = radius * rng.uniform(*size) * (1.12 if rr == 0 else 1.0)
            # the dome's own light: up and toward the light, more; down and away, less
            up = Z / max(height, 1)
            facing = (-X / radius) * 0.35 + (-Y / radius) * 0.15
            bias = (up - 0.5) * 1.4 + facing
            lobes.append((depth, sx, sy, r, bias, k))
            k += 1
    lobes.sort()
    for depth, sx, sy, r, bias, k in lobes:
        clump(cv, sx, sy, r, r * squash, ramp, bias, seed * 31 + k, bump=bump, texture=texture_of(kind, ramp))


def column(cv, x0, top, bottom, w_top, w_foot, bark, kind, seed, lean=0.0):
    """A trunk lit as a column: light a third in from its left, dark at both sides; bark over it; its foot curving down where
    it meets the ground, its top darkened under the crown."""
    rng = np.random.default_rng(seed)
    marks = [(rng.uniform(top + 2, bottom - 3), rng.uniform(-1, 1), rng.integers(2, 4)) for _ in range(9)]
    for y in range(top, bottom + 3):
        f = (y - top) / max(1, bottom - top)
        w = w_top + (w_foot - w_top) * max(0.0, f - 0.7) / 0.3
        cx = x0 + lean * (bottom - y)
        half = w / 2
        for x in range(int(math.floor(cx - half)), int(math.ceil(cx + half))):
            u = (x + 0.5 - cx) / half
            if abs(u) > 1:
                continue
            # the foot: the column's lower end seen from above is a curve, lower in the middle
            if y > bottom - 1 + 2.2 * math.sqrt(max(0.0, 1 - u * u)):
                continue
            nz = math.sqrt(max(0.0, 1 - u * u))
            lit = -u * 0.55 + nz * 0.8
            t = 0.4 + lit * 3.2 + BAYER[y % 4, x % 4] * 0.8 - 0.4
            if kind == "broad":
                # fissures running down, wandering
                fis = (x - cx) * 1.6 + math.sin(y * 0.45 + seed) * 1.2
                if abs((fis % 3.2) - 1.6) < 0.45:
                    t -= 1.2
            else:
                for (my, mu, ml) in marks:
                    if abs(y - my) < 0.6 and abs(u - mu) < ml / w:
                        t = -10
            if y < top + 3:
                t -= (top + 3 - y) * 0.7
            if abs(u) > 0.82:
                t = min(t, 1)
            if t == -10:
                cv.put(x, y, BIRCH_MARK[0 if abs(u) > 0.4 else 1])
            else:
                cv.put(x, y, bark[int(np.clip(round(t), 0, len(bark) - 1))])


def broadleaf(seed, radius=22, height=14, trunk=18):
    cv = Canvas(80, 90)
    cx = 40
    crown_cy = 36
    foot = crown_cy + int(radius * 1.25) + trunk // 2 + 6
    column(cv, cx, crown_cy + 4, foot, 6, 9, BROAD_BARK, "broad", seed)
    dome(cv, cx, crown_cy, radius, height, BROAD, seed)
    return cv.crop()


def birch(seed, radius=17, height=16, trunk=24):
    cv = Canvas(80, 96)
    cx = 40
    crown_cy = 34
    foot = crown_cy + int(radius * 1.25) + trunk // 2 + 8
    column(cv, cx, crown_cy + 4, foot, 4, 6, BIRCH_BARK, "birch", seed, lean=0.06)
    dome(cv, cx + 1, crown_cy, radius, height, BIRCH, seed, count=30, size=(0.44, 0.54), squash=0.8, bump=0.13, kind="birch")
    return cv.crop()


def saturated(rgb, on, factor, patch):
    out = rgb.copy()
    for y, x in zip(*np.nonzero(on & ~patch)):
        r, g, b = rgb[y, x] / 255.0
        if g > r and g > b:
            h, l, s = colorsys.rgb_to_hls(r, g, b)
            out[y, x] = np.array(colorsys.hls_to_rgb(h, l, min(1.0, s * factor))) * 255
    return out


try:
    FONT = ImageFont.load_default(size=16)
except TypeError:
    FONT = ImageFont.load_default()


def to_image(img, s):
    return Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((img.shape[1] * s, img.shape[0] * s), Image.NEAREST)


def label(im, text, x, y):
    ImageDraw.Draw(im).text((x, y), text, fill=(240, 244, 232), font=FONT, stroke_width=3, stroke_fill=(24, 36, 30))


def patched(rgb, on, patch_rgb, patch_on):
    """The palms' patch of ground set under a tree's foot, the tree over it."""
    ph, pw = patch_on.shape
    h, w = on.shape
    W = max(w, pw)
    H = h + ph // 2
    out = np.zeros((H, W, 3))
    o = np.zeros((H, W), bool)
    px, py = (W - pw) // 2, H - ph
    out[py:py + ph, px:px + pw][patch_on] = patch_rgb[patch_on]
    o[py:py + ph, px:px + pw] |= patch_on
    tx, ty = (W - w) // 2, H - h - ph // 3
    out[ty:ty + h, tx:tx + w][on] = rgb[on]
    o[ty:ty + h, tx:tx + w] |= on
    return out, o


def main(folder):
    os.makedirs(folder, exist_ok=True)
    rock = load_module("look_rock")
    palms1 = load_module("look_palms")
    p2 = load_module("look_palms2")
    lic = load_module("look_trees_licensed")
    raw, _ = p2.pieces(p2.grid())
    parts, _ = p2.snapped(raw)
    patches = [p2.patch_of(rgb, on) for rgb, on in parts]

    # 1. the palms, as B, and a fifth and two fifths more saturated
    rows = [(1.0, "B as it is"), (1.2, "leaves a fifth more saturated"), (1.4, "two fifths more")]
    cell, Hrow = 78, 96
    W = cell * 4
    sheet = np.zeros((Hrow * len(rows), W, 3))
    for r, (factor, _) in enumerate(rows):
        sub = rock.our_grass(W, Hrow, seed=3 + r)
        for k, ((rgb, on), patch) in enumerate(zip(parts, patches)):
            rr = saturated(rgb, on, factor, patch)
            h, w = on.shape
            ox, oy = k * cell + (cell - w) // 2, Hrow - 4 - h
            palms1.shadow_of(sub, rr, on & ~patch, ox, oy, oy + h - 2)
            palms1.lay(sub, rr, on, ox, oy)
        sheet[r * Hrow:(r + 1) * Hrow] = sub
    im = to_image(sheet, 3)
    for r, (_, title) in enumerate(rows):
        label(im, title, 6, r * Hrow * 3 + 4)
    im.save(os.path.join(folder, "palms-saturation.png"))

    # 2. the trees from the palms' angle: the old beside the new, and the palms for the angle
    old = lic.load()
    broad_patch = (parts[0][0] * 1.0, patches[0])
    feather_patch = (parts[2][0] * 1.0, patches[2])

    def only(rgb, mask):
        ys, xs = np.nonzero(mask)
        return rgb[ys.min():ys.max() + 1, xs.min():xs.max() + 1], mask[ys.min():ys.max() + 1, xs.min():xs.max() + 1]

    bp = only(*broad_patch)
    fp = only(*feather_patch)
    news = []
    for s in (1, 2, 3):
        rgb, on = broadleaf(s, radius=20 + s, height=12 + s, trunk=16 + s)
        news.append(("broadleaf", patched(rgb, on, *bp)))
    for s in (4, 5):
        rgb, on = birch(s, radius=15 + s - 4, height=15, trunk=22 + (s - 4) * 3)
        news.append(("birch", patched(rgb, on, *fp)))
    olds = [("broadleaf now", palms1.footed(old["broadleaf"][0].astype(float), old["broadleaf"][1], seed=1)),
            ("birch now", palms1.footed(old["birch"][0].astype(float), old["birch"][1], seed=2))]
    palms = [("broad palm", (saturated(parts[0][0], parts[0][1], 1.2, patches[0]), parts[0][1])),
             ("feather palm", (saturated(parts[2][0], parts[2][1], 1.2, patches[2]), parts[2][1]))]
    line1 = olds + palms
    line2 = news
    cell, Hrow = 84, 104
    W = cell * 5
    sheet = np.zeros((Hrow * 2, W, 3))
    for r, line in enumerate((line1, line2)):
        sub = rock.our_grass(W, Hrow, seed=11 + r)
        for k, (name, (rgb, on)) in enumerate(line):
            h, w = on.shape
            ox, oy = k * cell + (cell - w) // 2, Hrow - 4 - h
            shade = on.copy()
            palms1.shadow_of(sub, rgb, shade, ox, oy, oy + h - 6)
            palms1.lay(sub, rgb, on, ox, oy)
        sheet[r * Hrow:(r + 1) * Hrow] = sub
    im = to_image(sheet, 3)
    for k, (name, _) in enumerate(line1):
        label(im, name, k * cell * 3 + 6, 4)
    for k, (name, _) in enumerate(line2):
        label(im, f"{name} {k + 1}", k * cell * 3 + 6, Hrow * 3 + 4)
    im.save(os.path.join(folder, "trees-angle.png"))

    # close up: the old broadleaf and birch beside a new one each, at 6x
    pairs = [(olds[0][1], news[0][1]), (olds[1][1], news[3][1])]
    for i, (a, b) in enumerate(pairs):
        (r1, o1), (r2, o2) = a, b
        h = max(o1.shape[0], o2.shape[0]) + 6
        w = o1.shape[1] + o2.shape[1] + 30
        img = rock.our_grass(w, h, seed=20 + i)
        palms1.lay(img, r1, o1, 4, h - 3 - o1.shape[0])
        palms1.lay(img, r2, o2, o1.shape[1] + 16, h - 3 - o2.shape[0])
        im = to_image(img, 6)
        label(im, "now  /  from the palms' angle", 6, 4)
        im.save(os.path.join(folder, f"tree-angle-{i + 1}.png"))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "trees-angle"))
