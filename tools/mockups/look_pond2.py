# Mock-ups of the pond's shore, round 2 (19 December 2026, 21:29, the owner, with a picture: "Now for grass on pond edge, work
# with something like this instead of the current one! And the dirt wall going down into pond make a little less contrast
# to the 'grooves'").
#
# Their picture, read top to bottom through the far bank: the grass; a lip of leafy tufts hanging over the edge, lighter
# toward their tips, in uneven points; a dark green under them, two or three pixels, where the overhang is in its own shade;
# a deep shade on the bank under that, fading over four or five pixels; the bank's plain earth; the light line where it
# meets the water. A dotted row of dark green specks in the grass just above the lip. Here the same lip is painted on the
# game's own pond (build/shots/worlds/seed-06-pond.png, made by TenWorldsTests) all round its shore, hanging over the far
# bank's face, the sides and the near bank alike, and the face's grooves are softened to half their contrast.
#
#   python3 -I tools/mockups/look_pond2.py [out folder]     writes pond2.png (now beside the suggestion) and pond2-close.png

import importlib.util
import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


le = load_module("look_edges")
h, hexc, label = le.h, le.hexc, le.label

# The lip in our grass's tones: tufts lightening to their tips, the dark green under them, the shade they cast
TUFT = [hexc(c) for c in ("#9fc23c", "#b2d444", "#c4e650", "#d8f466")]
UNDER = [hexc(c) for c in ("#4f7a26", "#36581e")]
SPECK = hexc("#557f26")


def runs(mask, y, x):
    """How far up, down, left and right from (y, x) the pond goes before grass."""
    H, W = mask.shape
    out = []
    for dy, dx in ((-1, 0), (1, 0), (0, -1), (0, 1)):
        k = 0
        while 0 <= y + dy * (k + 1) < H and 0 <= x + dx * (k + 1) < W and mask[y + dy * (k + 1), x + dx * (k + 1)]:
            k += 1
            if k > 12:
                break
        out.append(k)
    return out


def tuft_depth(along, seed):
    """How far the lip hangs at a place along the shore: tufts three to six pixels wide, each a point, two to four deep."""
    start = 0
    k = 0
    while True:
        w = 3 + int(h(k, seed, 1) * 4)
        if along < start + w:
            peak = 2 + int(h(k, seed, 2) * 2.6)
            off = abs((along - start) - (w - 1) / 2) / max(1, (w - 1) / 2)
            return max(1, int(round(peak - off * (peak - 1)))), along - start, w
        start += w
        k += 1


def suggestion(base, mask):
    img = base.copy()
    H, W, _ = img.shape
    # the near bank's deep green line is the game's, not the water's: grass, so the lip and the grass reach the water
    mask = mask.copy()
    din = le.distance(~mask)
    for y in range(H):
        for x in range(W):
            c = img[y, x]
            if mask[y, x] and din[y, x] <= 4 and c[1] >= c[0] and c[1] > c[2] and c[0] > 0.4 * c[1]:
                mask[y, x] = False
    dout = le.distance(mask)
    clean = ~mask & (dout > 3) & np.array([[le.is_grass(img[y, x]) and le.lum(img[y, x]) > 110 for x in range(W)] for y in range(H)])
    # the old dark rim of blades, and the darkening of the bank toward the water over six pixels (21:39, the owner: "remove
    # the pixel row of dark shading between regular grass and this"): grass again, as it is a tile away
    clean = ~mask & (dout > 7) & np.array([[le.is_grass(img[y, x]) and le.lum(img[y, x]) > 110 and img[y, x][0] > 0.4 * img[y, x][1]
                                             for x in range(W)] for y in range(H)])
    for y in range(H):
        for x in range(W):
            c = img[y, x]
            # (the grass's own yellow-greens only, darkened or not: never a tree's crown, which is bluer)
            # (however dark: the near bank's deep green line and the shade under it go too; 21:46, the owner: "what is this
            # darker patch???")
            if not mask[y, x] and dout[y, x] <= 7 and c[1] >= c[0] and c[1] > c[2] and c[0] > 0.4 * c[1]:
                img[y, x] = le.grass_like(img, clean, y, x)
    out = img.copy()
    # the far bank's face: its grooves at half their contrast (the face is the brown run under the grass on the north)
    face = np.zeros((H, W), bool)
    for y in range(H):
        for x in range(W):
            c = img[y, x]
            if mask[y, x] and c[0] > c[2] + 8 and c[0] >= c[1]:
                face[y, x] = True
    for y in range(H):
        for x in range(W):
            if face[y, x]:
                near = [img[y + dy, x + dx] for dy in range(-2, 3) for dx in range(-3, 4)
                        if 0 <= y + dy < H and 0 <= x + dx < W and face[y + dy, x + dx]]
                mean = np.mean(near, axis=0)
                out[y, x] = mean + (img[y, x] - mean) * 0.5
    img = out
    out = img.copy()
    # the lip: tufts along the shore, each lightening toward the edge over the grass's last pixels and hanging over it
    # by a pixel or two at its point; between tufts a dark gap at the edge and a dark speck behind it; under a tuft its
    # dark green underside, then on the far bank's face the shade it casts, fading; elsewhere a shade on the water
    def side_and_steps(mask_from, y, x, most):
        best = (most + 1, None)
        for dy, dx, sd in ((-1, 0, "n"), (1, 0, "s"), (0, -1, "w"), (0, 1, "e")):
            for k in range(1, most + 1):
                yy, xx = y + dy * k, x + dx * k
                if not (0 <= yy < H and 0 <= xx < W):
                    break
                if mask_from[yy, xx]:
                    if k < best[0]:
                        best = (k, sd)
                    break
        return best

    flip = {"n": "s", "s": "n", "w": "e", "e": "w"}

    # The near bank's lip (the bottom of the pond) is closer to the grass round it (21:43, the owner: "Reduce contrast to
    # regular grass on bottom part of pond specifically"): its tufts halfway to the grass under them.
    def near_grass(y, x, shore):
        dy, dx = {"n": (-1, 0), "s": (1, 0), "w": (0, -1), "e": (0, 1)}[shore]
        k = 1
        while 0 <= y + dy * k < H and 0 <= x + dx * k < W and mask[y + dy * k, x + dx * k]:
            k += 1
        yy, xx = min(H - 1, max(0, y + dy * (k + 2))), min(W - 1, max(0, x + dx * (k + 2)))
        return img[yy, xx]

    cur = {"shore": "n"}

    def soft(tone, under):
        return tone * 0.25 + under * 0.75 if cur["shore"] == "s" else tone
    for y in range(H):
        for x in range(W):
            if mask[y, x]:
                k, sd = side_and_steps(~mask, y, x, 6)
                if sd is None:
                    continue
                pos, shore = k - 1, sd
                # the far bank's face is hung over from the grass above it alone: a side's tufts stop where it begins
                # (21:39, the owner circled tufts of a side lying on the face at an inner corner)
                if face[y, x] and shore != "n":
                    k = 1
                    while k <= 6 and y - k >= 0 and mask[y - k, x]:
                        k += 1
                    if k > 6 or y - k < 0:
                        continue
                    pos, shore = k - 1, "n"
            else:
                k, sd = side_and_steps(mask, y, x, 4)
                if sd is None:
                    continue
                pos, shore = -k, flip[sd]
            cur["shore"] = shore
            along = x if shore in "ns" else y
            depth, at, w = tuft_depth(along, {"n": 3, "s": 5, "w": 7, "e": 9}[shore])
            p = 1 - abs(at - (w - 1) / 2) / max(1, (w - 1) / 2)
            light = 1 + int(round(2 * p))
            hang = int(round(2.2 * p))
            if shore == "s":
                # (21:45, the owner: "More like blend better with regular grass color shape, etc. a middle way") the near
                # bank's lip is the grass's own texture to its edge, a little lighter, its points a pixel (two at most)
                light, hang = 1 + int(round(p)), int(round(1.4 * p))
            if pos < 0:
                if p < 0.25:
                    if pos == -1:
                        out[y, x] = img[y, x] * 0.9 if shore == "s" else UNDER[0]
                    elif pos == -3 and h(x, y, 33) < 0.6 and shore != "s":
                        out[y, x] = SPECK
                elif -pos <= light:
                    t = TUFT[min(3, light + pos + 1)]
                    if p > 0.6 and h(x, y, 34) < 0.25:
                        t = TUFT[3]
                    out[y, x] = soft(t, img[y, x])
                continue
            if pos < hang:
                out[y, x] = soft(TUFT[3] if pos == hang - 1 else TUFT[2], near_grass(y, x, shore))
            elif pos == hang and shore == "s":
                out[y, x] = img[y, x] * 0.88   # the near bank: no dark underside, a faint shade on the water
            elif pos == hang:
                out[y, x] = UNDER[1] if shore == "n" else UNDER[0]
            elif shore == "n" and pos <= hang + 2:
                out[y, x] = img[y, x] * (0.45 if pos == hang + 1 else 0.72)
            elif shore not in "ns" and pos == hang + 1:
                out[y, x] = img[y, x] * 0.75
    return out


def main(folder):
    os.makedirs(folder, exist_ok=True)
    path = os.path.join(REPO, "build", "shots", "worlds", "seed-06-pond.png")
    big = np.asarray(Image.open(path).convert("RGB")).astype(float)
    base = big[1::3, 1::3]
    mask = le.pond_mask(base)
    ys, xs = np.nonzero(mask)
    # painted with room round it (grass a tile and more away is copied over the old darkening), shown cropped closer
    y0, y1, x0, x1 = max(0, ys.min() - 40), min(base.shape[0], ys.max() + 40), max(0, xs.min() - 40), min(base.shape[1], xs.max() + 40)
    new = suggestion(base[y0:y1, x0:x1], mask[y0:y1, x0:x1])
    cy0, cx0 = (ys.min() - 14) - y0, (xs.min() - 18) - x0
    cy0, cx0 = max(0, cy0), max(0, cx0)
    cy1, cx1 = cy0 + (ys.max() - ys.min() + 28), cx0 + (xs.max() - xs.min() + 36)
    base, mask, new = base[y0:y1, x0:x1][cy0:cy1, cx0:cx1], mask[y0:y1, x0:x1][cy0:cy1, cx0:cx1], new[cy0:cy1, cx0:cx1]
    y0 = y0 + cy0
    S = 4
    ph, pw = base.shape[0] * S, base.shape[1] * S
    sheet = Image.new("RGB", (pw * 2 + 8, ph), (24, 28, 26))
    for i, (name, img) in enumerate((("now (the game)", base), ("your lip, softer grooves", new))):
        im = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((pw, ph), Image.NEAREST)
        label(im, name, 10, 8)
        sheet.paste(im, (i * (pw + 8), 0))
    sheet.save(os.path.join(folder, "pond2.png"))
    # the far bank close, both
    ty0 = max(0, ys.min() - y0 - 6)
    a = Image.fromarray(np.clip(base[ty0:ty0 + 40, 10:110], 0, 255).astype(np.uint8)).resize((800, 320), Image.NEAREST)
    b = Image.fromarray(np.clip(new[ty0:ty0 + 40, 10:110], 0, 255).astype(np.uint8)).resize((800, 320), Image.NEAREST)
    label(a, "now", 8, 6)
    label(b, "your lip", 8, 6)
    s = Image.new("RGB", (800, 646), (24, 28, 26))
    s.paste(a, (0, 0))
    s.paste(b, (0, 326))
    s.save(os.path.join(folder, "pond2-close.png"))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "edges"))
