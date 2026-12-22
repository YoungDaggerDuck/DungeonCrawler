# Mock-ups of built walls whose tops are as thick across the screen as down it (22 December 2026, the owner: "the 'vertical' pieces
# are thicker than the horizontal ones ... I would ideally like it to be the same (so thicker top on the horizontal ones)").
#
# A wall's top is its own tile, sixteen pixels square, drawn up the screen by how high the wall is. In the game that is eight,
# and its face, sixteen, hides the near half of the top. So a run across the screen shows eight of top and one down it sixteen. The tops
# are alike only if a wall is drawn up by as much as its face is high. `rise` is that number, and what is behind a wall is hidden by it.
#
#   python3 -I tools/mockups/look_walls2.py [out folder]

import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
sys.path.insert(0, HERE)
import kit  # noqa: E402
from kit import Sheet, TILE, h, hexc, words  # noqa: E402
import look_house as lh  # noqa: E402
import look_doors as ld  # noqa: E402
from look_player import LOOKS, figure  # noqa: E402
from look_items import goods  # noqa: E402

GOODS = dict(goods())


def wall(kind, tiles, tx, ty, rise, face):
    """A wall tile, its origin its tile's top left: its top drawn `rise` up, over a face so many rows high."""
    s = Sheet(48, 72, 16, 32)
    timber = kind.style == "timber"
    st, t = kind.stone, kind.timber
    has = lambda x, y: (x, y) in tiles
    n, e, so, w = has(tx, ty - 1), has(tx + 1, ty), has(tx, ty + 1), has(tx - 1, ty)
    ne, nw, se, sw = has(tx + 1, ty - 1), has(tx - 1, ty - 1), has(tx + 1, ty + 1), has(tx - 1, ty + 1)
    X, Y = tx * TILE, ty * TILE
    rows = TILE if so else TILE - face + rise          # what is seen of its top
    near = TILE - face + rise                          # where a face beside it would begin
    along = (e or w) and not so
    for y in range(rows):
        for x in range(TILE):
            dn, ds, dw, de = (99 if n else y), (99 if so else rows - 1 - y), (99 if w else x), (99 if e else 15 - x)
            if n and w and not nw: dn = min(dn, max(y, x))
            if n and e and not ne: dn = min(dn, max(y, 15 - x))
            if so and w and not sw: ds = min(ds, max(near - 1 - y, x))
            if so and e and not se: ds = min(ds, max(near - 1 - y, 15 - x))
            d = min(dn, ds, dw, de)
            gx, gy = X + x, Y + y
            if timber:
                if d == 0: c = 6 if ds == 0 else 5 if dn == 0 or dw == 0 else 3
                elif d == 1: c = 4
                elif d == 2: c = 2
                else:
                    u, v = (gx, gy) if along else (gy, gx)
                    c = 1 if u % 24 == (v // 4 * 9) % 24 else (2 if v % 4 == 0 else 3) + (1 if h(u // 4, v, 3) < 0.25 else 0)
                s.put(x, y - rise, t[c])
                continue
            if d < 4:
                across = d in (dn, ds)
                run = (gx if across else gy) + (0 if d == dn else 5 if d == ds else 3 if d == dw else 8)
                if run % 10 == 0: c = 2 if d > 0 else 4
                else:
                    c = (6 if across or d == dw else 4) if d == 0 else 4 if d == 3 else 5
                    if d > 0 and h(run // 10, (gy if across else gx) // 16, 8) < 0.3: c -= 1
            elif min(dn, dw) == 4: c = 1
            else:
                col = gx // 8
                down = gy + (col % 2) * 4
                f = 3 if h(col, down // 8, 7) > 0.3 else 2
                c = f - 1 if gx % 8 == 0 or down % 8 == 0 else f
            s.put(x, y - rise, st[c])
    if so: return s
    # Its face: today's, with the middle rows left out of a shorter one.
    whole = lh.paint_wall(kind, tiles, tx, ty)
    keep = {16: range(16), 14: [0, 1, 2, 4, 5, 6, 7, 8, 9, 10, 11, 12, 14, 15], 12: ([0, 1, 2, 4, 5, 6, 7, 8, 9, 10, 14, 15] if timber else [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 15])}[face]
    for i, v in enumerate(keep):
        for x in range(TILE):
            c = whole.get(x, v)
            if c is not None: s.put(x, TILE - face + i, c)
    return s


def scene(rise, face, night=False):
    sc = kit.Scene(27, 12)
    sc.img[:] = hexc("#b77a58")
    for k, (kind, x0, door, floor) in enumerate([(lh.WALLS[2], 2, ld.DOORS[0], 0), (lh.WALLS[0], 14, ld.DOORS[4], 2)]):
        w = {(x0 + x, y) for x in range(11) for y in (2, 9)} | {(x0 + x, y) for x in (0, 10) for y in range(2, 10)} | {(x0 + 6, y) for y in range(3, 9)}
        doors = [(x0 + 3, 9, False), (x0 + 6, 6, True)] + ([(x0 + 8, 9, False)] if k == 0 else [])
        w -= {(x, y) for x, y, _ in doors}
        name, fl, wood = lh.FLOORS[floor]
        lh.lay_floor(sc.img, fl, wood, {(x0 + x, y) for x in range(1, 10) for y in range(3, 9)} | {(x, y) for x, y, _ in doors} - w, w)
        for (x, y) in w: sc.add(wall(kind, w, x, y, rise, face), x * TILE, y * TILE, y * TILE + 16)
        for (x, y, end) in doors:
            open_ = (x, y) == (x0 + 8, 9)
            if open_: sc.add(ld.sill(door), x * TILE, y * TILE, 0, shadow=False)
            sc.add(ld.side(door) if end else ld.front(door, open_), x * TILE, y * TILE, y * TILE + 16, order=1, shadow=False)
        hero = LOOKS[1]
        for (x, y, facing) in [(x0 + 1.6, 8.97, "front"), (x0 + 4.6, 10.6, "front"), (x0 + 8.5, 9.5 if k == 0 else 6.2, "back" if k == 0 else "side")]:
            sc.add(figure(hero, facing, None, None), int(x * TILE), int(y * TILE), y * TILE, order=2, shadow=False)
        for (x, y) in [(x0 + 1, 3), (x0 + 9, 3), (x0 + 5, 8)]: sc.add(kit.torch(), x * TILE, y * TILE, y * TILE + 16, order=1, shadow=False)
        for i, (x, name) in enumerate([(x0 + 3.1, "wood"), (x0 + 7.2, "stone")]):
            sc.add(GOODS[name], int(x * TILE), 8 * TILE - 1, 9 * TILE - 2, order=1, shadow=False)
    return sc.draw(lambda c: c * 0.72)


OPTIONS = [("Now: 8 across, 16 down", 8, 16), ("A: 16 and 16, the face as high as now", 16, 16), ("B: 16 and 16, a face 14 high", 14, 14), ("C: 16 and 16, a face 12 high", 12, 12)]

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "walls2")
    os.makedirs(out, exist_ok=True)
    for i, (name, rise, face) in enumerate(OPTIONS):
        im = kit.image(scene(rise, face), 4)
        words(im, 12, 6, name, 28)
        im.save(os.path.join(out, f"option-{i}.png"))
    print(im.size)
