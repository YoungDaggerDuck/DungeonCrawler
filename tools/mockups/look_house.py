# Mock-ups of what a house is built of (22 December 2026, the owner: "stone walls that player can build to build a house as
# well as wooden floors"). Three stone walls and five wooden floors, each laid from its neighbours: a wall is the game's
# block (decision 0021), its top half a tile up the screen from its own tile and its face a tile high where the ground
# south of it is open; what is ours to choose is how the top and the face are made. Unlike rock's, a built wall's top is
# never black: it is the wall's own coping, so a house reads as a house.
#
#   python3 -I tools/mockups/look_house.py [out folder]

import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
sys.path.insert(0, HERE)
import kit  # noqa: E402
from kit import Sheet, TILE, h, hexc, ramp  # noqa: E402
import look_fences as lf  # noqa: E402

RISE = 8

HONEY = ramp("#3a1f1c", "#6b3f26", "#8f5a2e", "#ad7438", "#c68c46", "#dba65a", "#efc67c")       # oiled oak
WALNUT = ramp("#22131a", "#3f2524", "#57352c", "#6f4736", "#875b42", "#a07352", "#bd936a")      # dark
ASH = ramp("#3d3236", "#6d5d54", "#8d7a69", "#a8957e", "#bfae94", "#d4c6aa", "#e8dec6")         # pale, scrubbed
CHERRY = ramp("#2e1418", "#5c2a24", "#7f3e2c", "#9f5536", "#b96c42", "#d08a56", "#e6ae78")      # red
SANDSTONE = ramp("#3a2a28", "#6b4f3c", "#927050", "#b48f64", "#cfae7e", "#e4ca9c", "#f5e4be")


# ------------------------------------------------------------------------------------------------------------ walls


def face_blocks(x0, x1, y0, rows, stone, seed, period=64):
    """The stones of a face as they lie in the world: (x, y, w, high, tone) for each that touches x0..x1."""
    out = []
    y = y0
    for r, (high, widths, start) in enumerate(rows):
        x = (x0 // period) * period - start
        k = 0
        while x < x1:
            w = widths[k % len(widths)]
            if x + w > x0:
                n = h(x % 64, r, seed, 4)          # the pattern comes round every four tiles
                out.append((x, y, w, high, 1 if n > 0.80 else -1 if n < 0.18 else 0, int(h(x % 64, r, seed, 5) * 1e6)))
            x += w
            k += 1
        y += high
    return out


class Wall:
    """A kind of wall. `face(put, x0, x1, y0, ends)` paints a face from its top row; `top(...)` a tile's top."""

    def __init__(self, name, stone, rows, base=3, style="ashlar", moss=0.0, timber=None):
        self.name, self.stone, self.rows, self.base, self.style, self.moss, self.timber = name, stone, rows, base, style, moss, timber


ASHLAR = [(5, [11, 9, 12], 3), (6, [10, 12, 10], 9), (5, [12, 9, 11], 0)]
RUBBLE = [(5, [8, 6, 10, 7, 9], 2), (6, [9, 7, 6, 10], 5), (5, [7, 10, 8, 7], 0)]

WALLS = [
    Wall("Castle stone", lf.CASTLE, ASHLAR),
    Wall("Field stone", lf.FIELD, RUBBLE, style="cobble", moss=0.5),
    Wall("Stone and timber", lf.FIELD, RUBBLE, style="timber", timber=lf.OAK),
    Wall("Sandstone", SANDSTONE, ASHLAR, base=4),
]


def paint_wall(kind, tiles, tx, ty, upright=True):
    """The picture of the wall tile (tx, ty): its origin at the tile's top left."""
    s = Sheet(48, 64, 16, 24)
    st = kind.stone
    has = lambda x, y: (x, y) in tiles
    n, e, so, w = has(tx, ty - 1), has(tx + 1, ty), has(tx, ty + 1), has(tx - 1, ty)
    ne, nw, se, sw = has(tx + 1, ty - 1), has(tx - 1, ty - 1), has(tx + 1, ty + 1), has(tx - 1, ty + 1)
    X, Y = tx * TILE, ty * TILE

    # ---- its top: rows -8 to 8 of the tile (or to 0 where it has a face), stones along every open edge
    low = 8 if so else 0
    timber = kind.style == "timber"
    for y in range(-RISE, low):
        for x in range(TILE):
            cy = y + RISE                          # down the tile's own top
            # how far in from each open side
            dn = 99 if n else cy
            ds = 99 if so else low - 1 - y
            dw = 99 if w else x
            de = 99 if e else TILE - 1 - x
            # inner corners: open ground at a corner alone
            if n and w and not nw:
                dn, dw = min(dn, max(cy, x)), dw
            if n and e and not ne:
                dn = min(dn, max(cy, TILE - 1 - x))
            if so and w and not sw:
                ds = min(ds, max(7 - cy, x))
            if so and e and not se:
                ds = min(ds, max(7 - cy, TILE - 1 - x))
            d = min(dn, ds, dw, de)
            gx, gy = X + x, Y + cy
            if timber:
                # planks along the wall's own way, a beam round its edge
                t = kind.timber
                along = (e or w) and not (n or so) or ((e or w) and not so)
                if d == 0:
                    tone = 5 if (dn == 0 or dw == 0) else 3
                    if ds == 0:
                        tone = 6
                elif d == 1:
                    tone = 4
                elif d == 2:
                    tone = 2
                else:
                    u = gx if along else gy
                    v = gy if along else gx
                    tone = 3 if v % 4 else 2
                    if u % 24 == (v // 4 * 9) % 24:
                        tone = 1
                    elif h(u // 5, v, 3) < 0.25:
                        tone = min(4, tone + 1)
                s.put(x, y, t[tone])
                continue
            rim = 4
            if d < rim:
                # the coping: a stone every eight or so along the edge, lit along its outer side
                side = [dn, ds, dw, de].index(d)
                run = gx if side in (0, 1) else gy
                cut = 10 if kind.style == "ashlar" else 7
                off = {0: 0, 1: 5, 2: 3, 3: 8}[side]
                jog = 0 if kind.style == "ashlar" else int(h((run + off) // cut, side, 5) * 3)
                joint = (run + off + jog) % cut == 0
                tone = 5
                if d == 0:
                    tone = 6 if side in (0, 1, 2) else 4
                elif d == rim - 1:
                    tone = 4
                if h((run + off) // cut, side, 8) < 0.3 and d > 0:
                    tone -= 1
                if joint and d > 0:
                    tone = 2
                elif joint:
                    tone = 4
            else:
                # the fill between, sunk a little: rubble, or paving on a broad wall
                flag = h(gx // 8, (gy + (gx // 8 % 2) * 4) // 8, 7)
                tone = 3 if flag > 0.3 else 2
                if min(dn, dw) == rim:
                    tone = 1
                elif gx % 8 == 0 or (gy + (gx // 8 % 2) * 4) % 8 == 0:
                    tone = 2 if tone == 3 else 1
                elif kind.style == "cobble" and h(gx // 2, gy // 2, 7) < 0.25:
                    tone -= 1
            s.put(x, y, st[tone])

    if so:
        s.fill(0, 16, 0, 16, 0, 24)
        return s

    # ---- its face, a tile high
    if kind.style == "timber":
        rows = [(5, r[1], r[2]) for r in kind.rows[1:]]
        top_y = 6
    else:
        rows, top_y = kind.rows, 0
    for y in range(0, TILE):
        for x in range(TILE):
            s.put(x, y, st[1])
    cl = (0, TILE)
    for (bx, by, bw, bh, dt, seed) in face_blocks(X, X + TILE, top_y, rows, st, 11):
        t = kind.base + dt
        if kind.style == "ashlar":
            lf.block(s, bx - X, by, bw - 1, bh - 1, t, st, cl, seed=seed)
        else:
            lf.cobble(s, bx - X, by, bw - 1 if bw > 6 else bw, bh, t, st, cl)
    if kind.style == "timber":
        t = kind.timber
        for x in range(TILE):
            g = X + x
            for y, tone in ((0, 6), (1, 5), (2, 4), (3, 4), (4, 2), (5, 0)):
                if y in (2, 3) and h(g % 64 // 8, y, 2) < 0.4:
                    tone -= 1
                if g % 64 == 63 and y < 5:
                    tone = 1
                s.put(x, y, t[tone])
        # an upright at each end of a run and every third tile
        if upright and (not w or not e or tx % 3 == 0):
            px = 0 if not w else 11 if not e else 5
            for y in range(5, 16):
                for i, ch in enumerate("25431"):
                    s.put(px + i, y, t[max(1, int(ch) - (1 if y in (5, 15) else 0))])
            s.put(px + 2, 7, t[1]), s.put(px + 2, 6, t[6])
            s.put(px + 2, 13, t[1]), s.put(px + 2, 12, t[6])
    # its ends: lit on the left, turned from the light on the right; its foot in shade
    for y in range(0, TILE):
        if not e:
            c = s.get(15, y)
            s.put(15, y, st[1] if kind.style != "timber" else kind.timber[1])
        if not w and kind.style != "timber":
            s.put(0, y, st[4 if y % 5 != 4 else 2])
    if kind.style != "timber":
        for x in range(TILE):              # under the coping a line of shade; it hangs over the face a pixel
            s.put(x, 0, st[2])
    for x in range(TILE):
        if s.get(x, 15) is not None:
            s.put(x, 15, s.get(x, 15) * 0.0 + (st[1] if kind.style != "timber" else (kind.timber[1] if h(X + x, 1) < 0.0 else s.get(x, 15) * 0.72)))
    # moss: up from the foot in the damp, and over the edge of the coping
    if kind.moss:
        for x in range(TILE):
            g = X + x
            up = int(h(g // 4, 1, 41) * 5 * kind.moss + h(g, 2, 41) * 1.5)
            if h(g // 9, 3, 41) < kind.moss:
                for k in range(up):
                    s.put(x, 15 - k, lf.MOSS[1 if k < up - 1 else 3 if h(g, 4) < 0.4 else 2])
            if h(g // 7, 5, 43) < kind.moss * 0.6:
                hang = 1 + int(h(g, 6, 43) * 3.4)
                for k in range(-2, hang):
                    s.put(x, k, lf.MOSS[4 if k == -2 and h(g, 7) < 0.4 else 3 if k < 0 else 2 if k < hang - 1 else 1])
    s.fill(0, 16, 0, 16, 0, 24)
    return s


# ------------------------------------------------------------------------------------------------------------ floors


def boards(gx, gy, wood, wide, lengths, seed):
    """Boards laid along the screen: `wide` pixels each, butted at places of their own."""
    row = gy // wide
    v = gy % wide
    total = sum(lengths)
    u = (gx + row * 23 + int(h(row, 1, seed) * total)) % total
    k = 0
    while u >= lengths[k]:
        u -= lengths[k]
        k += 1
    long = lengths[k]
    first = gx - u
    tint = h(first, row, seed, 2)
    t = 4 + (1 if tint > 0.78 else -1 if tint < 0.24 else 0)
    if v == wide - 1:
        return 1 if h(gx // 4, row, seed, 8) < 0.7 else 2
    if u == long - 1:
        return 1
    if v == 0:
        t += 1
    # nails at each end
    if wide > 5 and v == wide // 2 and u in (1, long - 3):
        return 1
    if wide > 5 and v == wide // 2 - 1 and u in (1, long - 3):
        return 6
    # grain: long strokes that bend round a knot
    kx, ky = first + 5 + int(h(first, row, seed, 3) * (long - 12)), wide // 2
    if wide >= 7 and h(first, row, seed, 4) < 0.38:
        dx, dy = abs(gx - kx), abs(v - ky)
        if dx <= 1 and dy == 0:
            return 1
        if (dx == 2 and dy == 0) or (dx <= 1 and dy == 1):
            return 2 if dy == 0 or v > ky else 3
        if dx <= 4 and dy == 2 - (dx > 2):
            return t - 1
    g = h((gx + int(h(first, v, seed, 6) * 9)) // 7, first + v * 13, seed, 5)
    if 0 < v < wide - 1:
        if g < 0.24:
            t -= 1
        elif g > 0.93:
            t += 1
    return max(1, min(6, t))


def wide_boards(gx, gy):
    return boards(gx, gy, None, 8, [40, 30, 46, 36], 3)


def narrow_boards(gx, gy):
    return boards(gx, gy, None, 4, [26, 34, 22, 30], 7)


def herringbone(gx, gy):
    """Blocks four by twelve laid in an L, each row of them stepped from the last."""
    w, n = 4, 3
    cx, cy = gx // w, gy // w
    # which block a cell is in: along the row for n cells, then down the column for n
    k = (cx - cy) % (2 * n)
    if k < n:
        u, v, long = (k * w + gx % w), gy % w, n * w
        ident = (cx - k, cy, 0)
        flat = True
    else:
        k2 = (cy - cx) % (2 * n)              # its place down the column
        k2 = (k2 - 1) % (2 * n)
        u, v, long = (k2 * w + gy % w), gx % w, n * w
        ident = (cx, cy - k2, 1)
        flat = False
    ident = (ident[0] % 12, ident[1] % 12, ident[2])          # it comes round every three tiles
    tint = h(ident[0], ident[1], 5, ident[2])
    t = (4 if flat else 3) + (1 if tint > 0.8 else -1 if tint < 0.15 else 0)
    if v == w - 1 or u == long - 1:
        return 1 if v == w - 1 else 1
    if v == 0:
        t += 1
    elif h(u // 4, ident[0] * 7 + ident[1] * 3 + v, 9) < 0.25:
        t -= 1
    return max(1, min(6, t))


def parquet(gx, gy):
    """Squares of four short boards, turned every other one."""
    s = 8
    cx, cy = gx // s, gy // s
    flat = (cx + cy) % 2 == 0
    u, v = (gx % s, gy % s) if flat else (gy % s, gx % s)
    k = v // 4
    tint = h(cx * 2 + k, cy, 5, 1)
    t = (4 if flat else 3) + (1 if tint > 0.75 else -1 if tint < 0.15 else 0)
    if v % 4 == 3 or u == s - 1:
        return 1 if u == s - 1 else 2
    if v % 4 == 0:
        t += 1
    elif h(u // 3, cx * 9 + cy * 5 + v, 3) < 0.25:
        t -= 1
    return max(1, min(6, t))


def framed(gx, gy):
    """A square to a tile: a narrow frame mitred at its corners round boards that turn from one tile to the next. All flat."""
    x, y = gx % 16, gy % 16
    d = min(x, y, 15 - x, 15 - y)
    tx, ty = gx // 16, gy // 16
    if x == 15 or y == 15:
        return 1
    d = min(x, y, 14 - x, 14 - y)
    if d <= 1:
        if (x == y or x == 14 - y) and d == 1:
            return 2
        return 4 if d == 0 and (x == 0 or y == 0) else 3
    if d == 2:
        return 2
    u, v = (x - 3, y - 3) if (tx + ty) % 2 else (y - 3, x - 3)
    if v % 3 == 2:
        return 3
    t = 5 if h(v // 3, tx * 3 + ty, 5) > 0.45 else 4
    if h(u // 3, v + tx * 5 + ty, 6) < 0.25:
        t -= 1
    return t


FLOORS = [("Farmhouse boards", wide_boards, HONEY), ("Cabin boards", narrow_boards, WALNUT), ("Herringbone", herringbone, CHERRY),
          ("Parquet", parquet, HONEY), ("Framed panels", framed, WALNUT)]


def lay_floor(img, floor, wood, tiles, walls=()):
    """A floor of tiles: its boards from their place in the world, a lip and a shade where it ends on open ground."""
    H, W = img.shape[:2]
    has = lambda x, y: (x, y) in tiles or (x, y) in walls
    for (tx, ty) in tiles:
        for y in range(TILE):
            for x in range(TILE):
                gx, gy = tx * TILE + x, ty * TILE + y
                if 0 <= gx < W and 0 <= gy < H:
                    t = floor(gx, gy)
                    if not has(tx - 1, ty) and x < 2:
                        t = [5, 3][x] if y % 16 != 15 else 2
                    if not has(tx + 1, ty) and x > 13:
                        t = [4, 2][x - 14]
                    if not has(tx, ty - 1) and y < 2:
                        t = [5, 3][y]
                    if not has(tx, ty + 1) and y > 11:
                        t = [6, 4, 2, 1][y - 12]
                        if (gx % 8 == 7) and y > 12:
                            t = 1
                    img[gy, gx] = wood[t]


# ------------------------------------------------------------------------------------------------------------ drafts


def draft_walls(out, back):
    for k, kind in enumerate(WALLS):
        sc = kit.Scene(16, 10)
        sc.img[:] = back
        name, floor, wood = FLOORS[k % len(FLOORS)]
        w = {(x, 1) for x in range(1, 10)} | {(1, y) for y in range(1, 8)} | {(9, y) for y in range(1, 8)} | {(x, 7) for x in range(1, 4)} | {(x, 7) for x in range(6, 10)} | {(5, 2), (5, 3)}
        w |= {(12, 2), (13, 2), (12, 3), (13, 3), (12, 6), (14, 7), (14, 6), (13, 7)}
        f = {(x, y) for x in range(2, 9) for y in range(2, 7)} | {(4, 7), (5, 7), (4, 8), (5, 8)}
        lay_floor(sc.img, floor, wood, f - w, w)
        for (x, y) in w:
            sc.add(paint_wall(kind, w, x, y), x * TILE, y * TILE, y * TILE + 16)
        sc.draw(lambda c: c * 0.72)
        kit.image(sc.img, 5).save(os.path.join(out, f"draft-wall-{k + 1}.png"))


def draft_floors(out):
    n = len(FLOORS)
    im = np.zeros((6 * 16, n * 7 * 16, 3)) + hexc("#7fae3c")
    for k, (name, floor, wood) in enumerate(FLOORS):
        lay_floor(im, floor, wood, {(k * 7 + x, y) for x in range(6) for y in range(5)})
    kit.image(im, 4).save(os.path.join(out, "draft-floors.png"))


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "house")
    os.makedirs(out, exist_ok=True)
    draft_walls(out, hexc("#7fae3c"))
    draft_floors(out)
