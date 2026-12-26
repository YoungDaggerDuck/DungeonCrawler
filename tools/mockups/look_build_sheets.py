# Sprite templates of the fences, walls and floors (22 December 2026, the owner: "Give me some sprite templates for each"):
# for each kind the piece alone, large; its sixteen pieces, each on its tile with a small mark of the sides it joins; and a
# little of it built. The pieces also go out as plain pixel art, see-through, a piece to a cell of 32 by 48.
#
#   python3 -I tools/mockups/look_build_sheets.py [out folder]

import os
import sys

import numpy as np
from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
sys.path.insert(0, HERE)
import kit  # noqa: E402
from kit import TILE, hexc  # noqa: E402
import look_fences as lf  # noqa: E402
import look_house as lh  # noqa: E402

BACK, TILEC, PAGE, INK, SOFT = hexc("#86b13e"), hexc("#93bd47"), "#231c2c", "#f4e9d2", "#b9a9a0"
S = 4
WORDS = {
    "Split rail": "Split logs through round posts. The classic farm fence.",
    "Ranch cross": "Sawn boards with a cross between posts. Paddocks and lanes.",
    "Picket": "Painted white, pointed. Gardens and front yards.",
    "Wattle": "Woven branches round stakes. The oldest farm fence there is.",
    "Battlement": "Castle parapet with teeth, a turret at ends and corners.",
    "Courtyard": "Low wall with a coping, stone balls on its piers.",
    "Dry stone": "Field stones stacked without mortar, mossy.",
    "Iron railing": "Spears of wrought iron between stone piers.",
    "Castle stone": "Big cut blocks, cool grey-blue.",
    "Field stone": "Rounded stones with moss creeping in.",
    "Stone and timber": "Stone below, oak beams above and at the corners.",
    "Sandstone": "Warm cut blocks. Fits the desert.",
}


def cell(img, s, ox, oy):
    for Y, X in zip(*np.nonzero(s.on)):
        y, x = Y - s.oy + oy, X - s.ox + ox
        if 0 <= y < img.shape[0] and 0 <= x < img.shape[1]:
            img[y, x] = s.rgb[Y, X]


def tile_mark(img, ox, oy):
    img[oy:oy + TILE, ox:ox + TILE] = TILEC


def sixteen(piece):
    cw, ch = 30, 42
    img = np.zeros((2 * ch, 8 * cw, 3)) + BACK
    for m in range(16):
        ox, oy = (m % 8) * cw + 7, (m // 8) * ch + 22
        tile_mark(img, ox, oy)
        cell(img, piece(m), ox, oy)
    im = kit.image(img, S)
    d = ImageDraw.Draw(im)
    for m in range(16):                       # which sides it joins: a small square with its arms
        x, y = (m % 8) * cw * S + 14, (m // 8) * ch * S + 14
        for bit, dx, dy in ((lf.N, 0, -1), (lf.E, 1, 0), (lf.S, 0, 1), (lf.W, -1, 0)):
            c = "#fff6d0" if m & bit else "#6f9634"
            d.rectangle([x + dx * 7 - 3, y + dy * 7 - 3, x + dx * 7 + 3, y + dy * 7 + 3], fill=c)
        d.rectangle([x - 3, y - 3, x + 3, y + 3], fill="#fff6d0")
    return im


def alone(s, tall=44, wide=30, k=8):
    img = np.zeros((tall, wide, 3)) + BACK
    tile_mark(img, 7, tall - 20)
    cell(img, s, 7, tall - 20)
    return kit.image(img, k)


def built_fence(kind, tw=8, th=5):
    sc = kit.Scene(tw, th)
    sc.img[:] = BACK
    t = [(x, 1) for x in range(0, 6)] + [(0, 2), (0, 3), (5, 2), (5, 3), (0, 4), (1, 4), (2, 4), (4, 4), (5, 4), (7, 3)]
    lf.lay(sc, kind, t)
    return kit.image(sc.draw(lambda c: c * 0.74), S)


def built_wall(kind, floor, tw=8, th=5):
    sc = kit.Scene(tw, th)
    sc.img[:] = BACK
    w = {(x, 0) for x in range(0, 7)} | {(0, y) for y in range(4)} | {(6, y) for y in range(4)} | {(x, 3) for x in (0, 1, 2, 4, 5, 6)}
    w = {(x, y + 1) for x, y in w if y + 1 < th}
    name, paint, wood = lh.FLOORS[floor]
    lh.lay_floor(sc.img, paint, wood, {(x, y) for x in range(1, 6) for y in (2, 3)} | {(3, 4)}, w)
    for (x, y) in w:
        sc.add(lh.paint_wall(kind, w, x, y), x * TILE, y * TILE, y * TILE + 16)
    return kit.image(sc.draw(lambda c: c * 0.72), S)


def wall_piece(kind):
    def piece(m):
        t = {(40, 40)} | {p for bit, p in ((lf.N, (40, 39)), (lf.E, (41, 40)), (lf.S, (40, 41)), (lf.W, (39, 40))) if m & bit}
        return lh.paint_wall(kind, t, 40, 40)
    return piece


def band(page, y, label, name, big, pieces, built):
    kit.words(page, 24, y + 6, f"{label}  {name}", 30, INK)
    kit.words(page, 24 + 520, y + 14, WORDS[name], 21, SOFT, bold=False)
    x = 24
    for im in (big, pieces, built):
        page.paste(im, (x, y + 52))
        x += im.width + 14


def page_of(rows, title, out):
    w = 24 + 240 + 14 + 960 + 14 + 512 + 24
    page = Image.new("RGB", (w, 84 + len(rows) * 416 + 10), PAGE)
    kit.words(page, 24, 20, title, 36, "#ffd98a")
    for k, (label, name, piece, built) in enumerate(rows):
        big = alone(piece(0)).resize((240, 352), 0)
        big = big.crop((0, 352 - 336, 240, 352))
        band(page, 84 + k * 416, label, name, big, sixteen(piece), built.crop((0, 0, 512, 336)) if built.height >= 336 else built)
    page.save(out)
    return page.size


def raw(rows, out):
    """The pieces as they are, see-through: sixteen across, a kind to a row, each in 32 by 48 with its tile at (8, 28)."""
    im = Image.new("RGBA", (16 * 32, len(rows) * 48))
    for j, (_, _, piece, _) in enumerate(rows):
        for m in range(16):
            s = piece(m)
            c = np.zeros((48, 32, 3)), np.zeros((48, 32), dtype=bool)
            for Y, X in zip(*np.nonzero(s.on)):
                y, x = Y - s.oy + 28, X - s.ox + 8
                if 0 <= y < 48 and 0 <= x < 32:
                    c[0][y, x], c[1][y, x] = s.rgb[Y, X], True
            im.paste(kit.image(c[0], 1, c[1]), (m * 32, j * 48))
    im.save(out)


def floors(out):
    tw, th = 7, 6
    page = Image.new("RGB", (24 + 3 * (tw * TILE * 5 + 20), 84 + 2 * (th * TILE * 5 + 70)), PAGE)
    kit.words(page, 24, 20, "Wooden floors", 36, "#ffd98a")
    for k, (name, paint, wood) in enumerate(lh.FLOORS):
        img = np.zeros((th * TILE, tw * TILE, 3)) + BACK
        lh.lay_floor(img, paint, wood, {(x, y) for x in range(0, 5) for y in range(0, 5)} | {(6, 1), (5, 4), (6, 4)})
        im = kit.image(img, 5)
        x, y = 24 + (k % 3) * (im.width + 20), 84 + (k // 3) * (im.height + 70)
        kit.words(page, x, y + 6, f"F{k + 1}  {name}", 28, INK)
        page.paste(im, (x, y + 48))
    page.save(out)


def main(out):
    os.makedirs(out, exist_ok=True)
    fences = [(name.split(" ", 1)[0], name.split(" ", 1)[1], kind, built_fence(kind)) for name, kind in lf.KINDS.items()]
    walls = [(f"W{k + 1}", kind.name, wall_piece(kind), built_wall(kind, [2, 1, 0, 3][k])) for k, kind in enumerate(lh.WALLS)]
    print(page_of(fences[:4], "Wooden fences, for the farm", os.path.join(out, "1-wooden-fences.png")))
    print(page_of(fences[4:], "Stone fences, for the castle", os.path.join(out, "2-stone-fences.png")))
    print(page_of(walls, "Stone walls, to build a house", os.path.join(out, "3-house-walls.png")))
    floors(os.path.join(out, "4-wooden-floors.png"))
    raw(fences, os.path.join(out, "fences-pixel-art.png"))
    raw(walls, os.path.join(out, "walls-pixel-art.png"))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "build-sheets"))
