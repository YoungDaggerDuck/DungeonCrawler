# Writes the owner's licensed water lotus (docs/art/licensed/04-lotus.png; 19 December 2026, 23:55: "have the water lotus
# look like this 1:1", and 23:57: "Lotus licensed as well") into the game as code: src/Game.Client/Art/ObjectArt.Lotus.g.cs,
# never edited by hand.
#
# The picture is drawn fifteen screen pixels to a pixel, its grid at 65 and 81 from the left and the top. Each pixel is read
# as the commonest colour of its middle; the white ground round it (reached from the edge over white and pale grey) is
# nothing. The mark laid across the picture tints a few pixels a little: a colour found in fewer than three pixels is taken
# for its nearest colour found in more. What is left is 31 by 27 pixels.
#
# Then the owner (20 December, 00:31): "remove stalks etc. from the lotus. Just the flower and a mini green pad below! Maybe
# even tiny bit smaller flower, but almost identical!" So only the bloom is kept (the pink, white and gold round its gold
# heart, and the green showing between its petals) on the band of pad under it, no wider than the bloom and a pixel, its
# ends a pixel of the pad's darkest green and its lowest row a pixel in at each end; the buds, stalks and side leaves go.
# That is drawn 91 in a hundred its size by taking every pixel's nearest, which drops two columns and two rows: 20 by 15.
#
#   python3 -I tools/mockups/export_lotus.py

import os
from collections import Counter, deque

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
PICTURE = os.path.join(REPO, "docs", "art", "licensed", "04-lotus.png")
OUT = os.path.join(REPO, "src", "Game.Client", "Art", "ObjectArt.Lotus.g.cs")
LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"
PITCH, LEFT, TOP = 15, 65, 81


def read():
    a = np.asarray(Image.open(PICTURE).convert("RGB")).astype(int)
    W, H = (a.shape[1] - LEFT) // PITCH, (a.shape[0] - TOP) // PITCH
    cells = np.zeros((H, W, 3), int)
    for j in range(H):
        for i in range(W):
            c = a[TOP + j * PITCH + 4:TOP + j * PITCH + 11, LEFT + i * PITCH + 4:LEFT + i * PITCH + 11].reshape(-1, 3)
            vals, counts = np.unique(c, axis=0, return_counts=True)
            cells[j, i] = vals[counts.argmax()]
    sat = cells.max(axis=2) - cells.min(axis=2)
    pale = (sat < 25) & (cells.min(axis=2) > 200)
    out = np.zeros((H, W), bool)
    q = deque()
    for j in range(H):
        for i in range(W):
            if (j in (0, H - 1) or i in (0, W - 1)) and pale[j, i]:
                out[j, i] = True
                q.append((j, i))
    while q:
        j, i = q.popleft()
        for dj, di in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nj, ni = j + dj, i + di
            if 0 <= nj < H and 0 <= ni < W and not out[nj, ni] and pale[nj, ni]:
                out[nj, ni] = True
                q.append((nj, ni))
    ys, xs = np.nonzero(~out)
    cells = cells[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    on = ~out[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    return cells, on


EDGE = (0x72, 0xa8, 0x2c)
SIZE = 0.91


def joined(mask, seed):
    H, W = mask.shape
    out = np.zeros_like(mask)
    out[seed] = True
    q = deque([seed])
    while q:
        j, i = q.popleft()
        for dj in (-1, 0, 1):
            for di in (-1, 0, 1):
                nj, ni = j + dj, i + di
                if 0 <= nj < H and 0 <= ni < W and mask[nj, ni] and not out[nj, ni]:
                    out[nj, ni] = True
                    q.append((nj, ni))
    return out


def bloom(cells, on):
    """The bloom on a little pad: the picture's colours (snapped) and which pixels are there, cut to the bloom's box."""
    H, W = on.shape
    img = cells.copy()
    R, G, B = img[..., 0], img[..., 1], img[..., 2]
    green = on & (G > R + 20) & (G > B)
    petal = on & ~green
    heart = np.argwhere(petal & (R > 240) & (G > 190) & (B < 150))
    flower = joined(petal, tuple(heart[0]))
    ys, xs = np.nonzero(flower)
    pad = joined(green, (H - 2, W // 2))
    keep = flower.copy()
    for j in range(H):
        fx = np.nonzero(flower[j])[0]
        for i in range(W):
            if not pad[j, i]:
                continue
            if j >= ys.max() - 1:
                keep[j, i] = xs.min() - 1 <= i <= xs.max() + 1
            elif len(fx) and fx.min() < i < fx.max():
                keep[j, i] = True
    rows = [j for j in range(H) if j >= ys.max() - 1 and (keep[j] & green[j] & ~flower[j]).any()]
    for j in rows:
        row = np.nonzero(keep[j] & green[j])[0]
        if j == max(rows):
            keep[j, row.min()] = keep[j, row.max()] = False
            row = row[1:-1]
        for i in (row.min(), row.max()):
            if not flower[j, i]:
                img[j, i] = EDGE
    yy, xx = np.nonzero(keep)
    y0, x0, h, w = yy.min(), xx.min(), yy.max() - yy.min() + 1, xx.max() - xx.min() + 1
    nh, nw = round(h * SIZE), round(w * SIZE)
    sj = [y0 + int((j + 0.5) * h / nh) for j in range(nh)]
    si = [x0 + int((i + 0.5) * w / nw) for i in range(nw)]
    return img[np.ix_(sj, si)], keep[np.ix_(sj, si)]


def main():
    cells, on = read()
    count = Counter(tuple(c) for c in cells[on])
    common = [c for c, n in count.items() if n >= 3]
    snap = {c: (c if count[c] >= 3 else min(common, key=lambda k: sum((a - b) ** 2 for a, b in zip(k, c)))) for c in count}
    for j in range(cells.shape[0]):
        for i in range(cells.shape[1]):
            if on[j, i]:
                cells[j, i] = snap[tuple(cells[j, i])]
    cells, on = bloom(cells, on)
    letters = {}
    rows = []
    for j in range(cells.shape[0]):
        line = ""
        for i in range(cells.shape[1]):
            if not on[j, i]:
                line += "."
                continue
            key = "#%02x%02x%02x" % tuple(int(v) for v in cells[j, i])
            if key not in letters:
                letters[key] = LETTERS[len(letters)]
            line += letters[key]
        rows.append(line)
    out = ["// <auto-generated> by tools/mockups/export_lotus.py from docs/art/licensed/04-lotus.png: never edit by hand.",
           "// The owner's licensed water lotus (decision 0100): its palette and its pixels. Drawn by ObjectArt.Undergrowth.cs.",
           "", "using Engine.Graphics;", "", "namespace Game.Art;", "", "public static partial class ObjectArt", "{",
           "    static readonly IReadOnlyDictionary<char, Rgba> LotusPal = new Pal", "    {"]
    items = list(letters.items())
    for i in range(0, len(items), 6):
        out.append("        " + " ".join("{ '%s', \"%s\" }," % (l, k) for k, l in items[i:i + 6]))
    out += ["    };", "", "    static readonly string[] LotusRows =", "    ["]
    out += [f'        "{r}",' for r in rows]
    out += ["    ];", "}"]
    with open(OUT, "w", newline="\n") as f:
        f.write("\n".join(out) + "\n")
    print(f"export_lotus: {len(letters)} colours ({len(count) - len(common)} rare ones snapped), the bloom {cells.shape[1]} by {cells.shape[0]}, written to {os.path.relpath(OUT, REPO)}")


if __name__ == "__main__":
    main()
