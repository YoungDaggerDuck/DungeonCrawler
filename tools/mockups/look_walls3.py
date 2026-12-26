# Mock-ups of how much a built wall hides (22 December 2026, the owner: "examine how core keeper handles covering of tiles with
# walls - can we learn anything?").
#
# What the references show (docs/art/walls.md, "What stands behind a wall"): a wall there hides only the near half of the tile behind it,
# a torch stands in the middle of its tile and a figure stops half a tile short, so neither is ever hidden; and its tops are black with
# a thin rim, so that nobody sees that a run across is half as thick as a run down. Three ways of ours, the same house in each:
#
#   now     a wall a tile thick, its top 16 both ways: the whole tile behind it is hidden, and what stands there shows through
#   black   the references' way: 8 across and 16 down, the middle of the top dark, one rim all round
#   thin    a wall half a tile thick, 8 both ways: half a tile is hidden
#
#   python3 -I tools/mockups/look_walls3.py [out folder]

import os
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
os.chdir(REPO)
sys.path.insert(0, HERE)
import kit  # noqa: E402
from kit import Sheet, TILE, h, hexc, words  # noqa: E402
import look_house as lh  # noqa: E402
import look_doors as ld  # noqa: E402
from look_player import LOOKS, figure  # noqa: E402
from look_items import goods, sprite, BENCH  # noqa: E402

GOODS = dict(goods())
HIGH = 16  # how high a wall stands


def plan(tiles, tw, th, thick, doors=()):
    """Where walls stand on the ground: a run across along the near side of its tiles, a run down along their middle."""
    m = np.zeros((th * TILE, tw * TILE), dtype=bool)
    a = (TILE - thick) // 2
    joins = tiles | set(doors)          # a wall runs up to a door's frame
    for (tx, ty) in tiles:
        n, e, w = (tx, ty - 1) in tiles, (tx + 1, ty) in joins, (tx - 1, ty) in joins
        X, Y = tx * TILE, ty * TILE
        m[Y + TILE - thick:Y + TILE, X + (0 if w else a):X + TILE - (0 if e else a)] = True
        if n: m[Y:Y + TILE, X + a:X + TILE - a] = True
        if (tx, ty + 1) in tiles and not (e or w): m[Y + TILE - thick:Y + TILE, X + a:X + TILE - a] = True
    return m


def depths(m, most=8):
    """How far in from the edge of the plan each of its pixels is, corners too, and which side that edge is on: n, s, w or e."""
    d = np.full(m.shape, most)
    side = np.full(m.shape, "-")
    p = np.pad(m, most)
    H, W = m.shape
    for k in range(1, most + 1):
        for name, dy, dx in (("s", 1, 0), ("n", -1, 0), ("w", 0, -1), ("e", 0, 1), ("c", 1, 1), ("c", -1, 1), ("c", 1, -1), ("c", -1, -1)):
            out = ~p[most + dy * k:most + dy * k + H, most + dx * k:most + dx * k + W] & m & (d > k - 1)
            d[out] = k - 1
            side[out] = name
    return d, side


def top_tone(kind, d, side, gx, gy, along, thick, black):
    timber = kind.style == "timber"
    t = kind.timber if timber else kind.stone
    if black:   # the references' way: a rim, then dark
        ink = hexc("#120d14")
        if d == 0: return t[(6 if side in "sw" else 5)] if timber else t[6 if side in "swn" else 4]
        if d == 1: return t[3]
        if d == 2: return t[1]
        if d == 3: return t[0] * 0.55 + ink * 0.45
        return ink
    if timber:
        if d == 0: return t[6 if side == "s" else 5 if side in "nw" else 3]
        if d == 1: return t[4]
        if d == 2 and thick > 8: return t[2]
        u, v = (gx, gy) if along else (gy, gx)
        if thick <= 8: return t[1 if u % 24 == (v // 3 * 9) % 24 else 3 if h(u // 5, v, 3) < 0.7 else 2]
        return t[1 if u % 24 == (v // 4 * 9) % 24 else (2 if v % 4 == 0 else 3) + (1 if h(u // 4, v, 3) < 0.25 else 0)]
    run = (gx if along else gy) + (0 if side == "n" else 5)
    if thick <= 8:   # one course of coping stones, their joints across the wall
        if run % 10 == 0: return t[2 if d > 0 else 4]
        if d == 0: return t[6 if side in "nsw" else 4]
        return t[4 - (1 if h(run // 10, (gy if along else gx) // 16, 8) < 0.35 else 0)] if d > 1 else t[5]
    if d < 4:
        if run % 10 == 0: return t[2 if d > 0 else 4]
        return t[(6 if side in "nsw" else 4) if d == 0 else 4 if d == 3 else 5 - (1 if h(run // 10, (gy if along else gx) // 16, 8) < 0.3 else 0)]
    if d == 4: return t[1]
    col, down = gx // 8, gy + (gx // 8 % 2) * 4
    return t[(3 if h(col, down // 8, 7) > 0.3 else 2) - (1 if gx % 8 == 0 or down % 8 == 0 else 0)]


def walls(sc, kind, tiles, thick, rise, black, doors):
    """Every wall tile as a sheet, its top `rise` up and a face down to its foot."""
    m = plan(tiles, sc.tw, sc.th, thick, doors)
    joins = tiles | set(doors)
    d, side = depths(m)
    if rise < HIGH:      # its near half is behind its own face: the rim over the face is where the top is last seen
        near = m & ~np.roll(m, -1, axis=0)
        for y, x in zip(*np.nonzero(near)):
            for k in range(8):
                yy = y - (HIGH - rise) - k
                if yy >= 0 and m[yy, x] and k < d[yy, x]: d[yy, x], side[yy, x] = k, "s"
    a = (TILE - thick) // 2
    for (tx, ty) in tiles:
        s = Sheet(48, 72, 16, 32)
        e, w = (tx + 1, ty) in joins, (tx - 1, ty) in joins
        X, Y = tx * TILE, ty * TILE
        for y in range(TILE):
            for x in range(TILE):
                if m[Y + y, X + x]:
                    along = side[Y + y, X + x] in "ns" if side[Y + y, X + x] not in "-c" else (e or w)
                    s.put(x, y - rise, top_tone(kind, int(d[Y + y, X + x]), side[Y + y, X + x], X + x, Y + y, along, thick, black))
        face = lh.paint_wall(kind, tiles - {(tx, ty + 1)}, tx, ty)
        for x in range(TILE):
            if not m[Y + TILE - 1, X + x] or (Y + TILE < m.shape[0] and m[Y + TILE, X + x]): continue
            from_ = x - a if not w and x < a + 4 else x + a if not e and x >= TILE - a - 4 else x
            for v in range(TILE):
                c = face.get(from_, v)
                if c is not None: s.put(x, v, c)
        s.fill(0 if w else a, TILE - (0 if e else a), 0 if (tx, ty - 1) in tiles and not (e or w) else TILE - thick, TILE, 0, HIGH)
        sc.add(s, X, Y, Y + TILE)


def thinned(sheet, x, y):
    """Every other pixel of a thing, as the game draws what is behind a built wall."""
    s = Sheet(sheet.on.shape[1], sheet.on.shape[0], sheet.ox, sheet.oy)
    s.rgb = sheet.rgb
    Y, X = np.indices(sheet.on.shape)
    s.on = sheet.on & ((X - sheet.ox + x + Y - sheet.oy + y) % 2 == 0)
    return s


def scene(way):
    thick, rise, black = {"now": (16, 16, False), "black": (16, 8, True), "thin": (8, 16, False)}[way]
    clear = way != "now"                       # torches stand in the middle of their tile and figures stop short
    sc = kit.Scene(20, 10)
    sc.img[:] = hexc("#b77a58")
    bench = sprite(BENCH, {"m": hexc("#744434")})
    for k, (kind, x0, door, floor) in enumerate([(lh.WALLS[2], 1, ld.DOORS[0], 0), (lh.WALLS[0], 11, ld.DOORS[4], 2)]):
        W = 8
        tiles = {(x0 + x, y) for x in range(W) for y in (1, 5, 8)} | {(x0 + x, y) for x in (0, W - 1) for y in range(1, 9)} | {(x0 + 4, y) for y in range(2, 5)}
        doors = [(x0 + 2, 8), (x0 + 6, 5)]
        gap = (x0 + 1, 5)
        tiles -= set(doors) | {gap}
        _, fl, wood = lh.FLOORS[floor]
        inside = {(x0 + x, y) for x in range(1, W - 1) for y in range(2, 8)} | set(doors)
        lh.lay_floor(sc.img, fl, wood, inside | (tiles if thick < 16 else set()), set() if thick < 16 else tiles)
        if thick < 16:                         # outside the thin walls the ground runs on
            a = (TILE - thick) // 2
            for y in range(TILE, 9 * TILE): sc.img[y, x0 * TILE:x0 * TILE + a] = sc.img[y, (x0 + W) * TILE - a:(x0 + W) * TILE] = hexc("#b77a58")
            sc.img[TILE:TILE + TILE - thick, x0 * TILE:(x0 + W) * TILE] = hexc("#b77a58")
        walls(sc, kind, tiles, thick, rise, black, doors)
        for (x, y) in doors: sc.add(ld.front(door, False), x * TILE, y * TILE, y * TILE + 16, order=1, shadow=False)

        def stands(sheet, x, y, line, order=1):
            sc.add(sheet, int(x), int(y), line, order=order, shadow=False)
            if way == "now": sc.add(thinned(sheet, int(x), int(y)), int(x), int(y), (int(line - 1) // TILE + 2) * TILE + 0.5, order=order, shadow=False)
        up = 7 if clear else 0
        for (x, y) in [(x0 + 3, 4), (x0 + 6, 7), (x0 + 6, 2)]: stands(kit.torch(), x * TILE, y * TILE - up, y * TILE + 16 - up)
        stands(bench, (x0 + 5) * TILE, 4 * TILE - (3 if clear else 0), 5 * TILE - 3)
        feet = 8 if clear else 0
        for (x, y, facing) in [(x0 + 2.5, 5, "front"), (x0 + 4.4, 8, "side")]:
            stands(figure(LOOKS[1], facing, None, None), x * TILE, y * TILE - feet, y * TILE - feet, order=2)
    return sc.draw(lambda c: c * 0.72)


WAYS = [("now", "1  As it is now"), ("black", "2  Core Keeper's way"), ("thin", "3  Thin walls")]

if __name__ == "__main__":
    from PIL import Image
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "walls3")
    os.makedirs(out, exist_ok=True)
    ims = []
    for way, name in WAYS:
        im = kit.image(scene(way), 4)
        im.save(os.path.join(out, way + ".png"))
        head = Image.new("RGB", (im.width, im.height + 48), "#15121e")
        head.paste(im, (0, 48))
        words(head, 16, 8, name, 28)
        ims.append(head)
    sheet = Image.new("RGB", (ims[0].width, sum(i.height for i in ims)))
    y = 0
    for i in ims:
        sheet.paste(i, (0, y))
        y += i.height
    sheet.save(os.path.join(out, "three-ways.png"))
    print(sheet.size)
