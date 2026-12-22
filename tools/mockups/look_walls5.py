# Ten tops for the stone-and-timber wall (22 December 2026, the owner: "Try some more tops! Give me 10 to choose from"). The wall's shape is the
# game's: eight of top where it runs across the screen, sixteen where it runs down (decision 0119).
#
# Each is laid by the same rule: a piece across lies in the far half of its tile, over the ends of what runs down. A style is asked for a
# pixel by the way its piece runs, how far along the world it is (u) and how far across the piece (v: 0 to 7 across, 0 to 15 down).
#
#   python3 -I tools/mockups/look_walls5.py [out folder]

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
os.chdir(REPO)
sys.path.insert(0, HERE)
import kit  # noqa: E402
from kit import TILE, h, hexc, ramp, words  # noqa: E402
import look_fences as lf  # noqa: E402
import look_house as lh  # noqa: E402
import look_doors as ld  # noqa: E402
from look_player import LOOKS, figure  # noqa: E402

OAK, STONE, IRON = lf.OAK, lf.FIELD, lf.IRON
DARK = ramp("#1f1218", "#3a2224", "#53322b", "#6c4535", "#875a40", "#a87850", "#cda274")
CEDAR = ramp("#34171d", "#5d2a29", "#823d32", "#a4543c", "#c06f48", "#d88f5c", "#efb981")
STRAW = ramp("#4d3420", "#7d592b", "#a88038", "#cba24a", "#e2be66", "#f2d98a", "#fdf0bd")
LIME = ramp("#6d5a4a", "#a08c74", "#c9b698", "#ded0b2", "#ebe0c6", "#f5eedb", "#fffbef")
TURF = ramp("#24491f", "#3c6b26", "#5a922d", "#7fb236", "#a4cc44", "#c9e468")


class Piece:
    """Where a pixel of a top lies."""
    def __init__(self, across, u, v, west, east, lip, shaded, lane):
        self.across, self.u, self.v = across, u, v              # u along the world, v across the piece
        self.west, self.east = west, east                       # it is the end of a piece that runs across
        self.lip, self.shaded, self.lane = lip, shaded, lane    # its last row over a face; its first in the shade of a piece over it; which wall it is


# The big beams, the owner's pick: "but darken it a bit more", then "a little too dark now". An eighth darker than the front, whose lip keeps its own light.
BEAM = ramp("#27151e", "#452626", "#693d27", "#8b582c", "#ae7639", "#cb9850", "#eac781")


def joint(p, every=48, off=24):
    return (p.u + (0 if p.across else p.v // 8 * off)) % every


def beams(p):
    if p.lip: return OAK[6]
    if p.shaded: return BEAM[2]
    if p.west: return BEAM[5]
    if p.east: return BEAM[2]
    b, j = p.v % 8, joint(p)
    if b == 7: return BEAM[1 if p.across or p.v < 8 else 2]
    if j == 0: return BEAM[1]
    if (b, j) in ((3, 4), (3, 43)): return BEAM[6]
    if (b, j) in ((4, 5), (4, 44)): return BEAM[1]
    return BEAM[[5, 4, 3, 3, 3, 3, 2 if p.across else 3][b]]


def logs(p):
    """Round logs, their bark off: the light runs along the top of each."""
    b = p.v % 8
    if p.shaded: return OAK[1]
    if p.across:
        t = [4, 5, 5, 4, 4, 3, 2, 1][b]
        if p.west or p.east: t = max(1, t - 1)
    else: t = [3, 5, 5, 4, 4, 3, 2, 1][b]
    lane = p.v // 8 * 7 + b
    k = p.u // 26
    at = int(h(k, lane, 5) * 12)
    if b in (3, 5) and h(k, lane, 6) < 0.5 and at <= p.u % 26 < at + 9: t -= 1
    if (b, (p.u + p.v // 8 * 19) % 41) in ((3, 0), (3, 1), (4, 0)): t = 2       # a knot
    return OAK[t]


def strapped(p):
    """Dark beams held by iron straps."""
    if p.lip: return DARK[6]
    b, j = p.v % 8, joint(p)
    if p.shaded: return DARK[1]
    if j in (0, 1, 2, 3):
        t = {0: 4, 1: 3, 2: 2, 3: 1}[j]
        if j in (1, 2) and b in (1, 5): return IRON[4] if j == 1 else IRON[1]
        return IRON[t] if b < 7 else IRON[0]
    if p.west: return DARK[5]
    if p.east: return DARK[2]
    if b == 7: return DARK[0 if p.across or p.v < 8 else 1]
    return DARK[[6, 5, 4, 4, 4, 3, 3][b]]


def moulded(p):
    """One broad rail with a raised middle, planed smooth."""
    if p.lip: return OAK[6]
    if p.shaded: return OAK[2]
    if p.west: return OAK[5]
    if p.east: return OAK[2]
    return OAK[[5, 4, 1, 5, 4, 4, 2, 6][p.v] if p.across else [5, 4, 3, 1, 6, 5, 4, 4, 4, 4, 4, 3, 1, 4, 3, 2][p.v]]


def carved(p):
    """A row of lozenges cut into the beam."""
    if p.lip: return OAK[6]
    if p.shaded: return OAK[2]
    if p.west: return OAK[5]
    if p.east: return OAK[2]
    def side(a, b): return OAK[(6 if a < 0 else 5) if b < 0 else (4 if a < 0 else 3)]
    if p.across:
        if p.v == 0: return OAK[5]
        if p.v == 6: return OAK[3]
        a, b = p.u % 12 - 5.5, p.v - 3.5
        return OAK[2] if abs(a) / 5.6 + abs(b) / 3.4 > 1.05 else side(a, b)
    if p.v in (0, 1, 14, 15): return OAK[{0: 5, 1: 4, 14: 3, 15: 2}[p.v]]
    a, b = p.v - 7.5, p.u % 12 - 5.5
    return OAK[1 if p.v == 2 else 2] if abs(a) + abs(b) > 5.2 else side(a, b)


def cobbled(p):
    """The wall as it is made: field stones between two rails of oak."""
    if p.lip: return OAK[6]
    if p.v == 0 or p.west: return OAK[5]
    if p.east: return OAK[2]
    if p.across:
        if p.v == 6: return OAK[3]
        k, j, y = p.u // 8, p.u % 8, p.v - 1
        if j == 7: return STONE[1]
        if (j, y) in ((0, 0), (6, 0), (0, 4), (6, 4)): return STONE[1]
        t = 4 if h(k, 1, 81) > 0.55 else 3
        return STONE[t + 1 if y == 0 or j == 0 else t - 1 if y == 4 or j == 6 else t]
    if p.v == 1: return OAK[3]
    if p.v == 14: return OAK[4]
    if p.v == 15: return OAK[2]
    x = p.v - 2
    # Stones of two widths, wide and narrow by turns, so that they do not stand in two files.
    k, j = p.u // 7, p.u % 7
    cut = 7 if k % 2 else 5
    lo, hi = (0, cut - 1) if x < cut else (cut, 11)
    if j == 6 or x == hi and hi != 11: return STONE[1]
    if hi != 11: hi -= 1
    if (x in (lo, hi)) and j in (0, 5): return STONE[1]
    t = 4 if h(k, lo, 82) > 0.55 else 3
    return STONE[t + 1 if j == 0 or x == lo else t - 1 if j == 5 or x == hi else t]


def limed(p):
    """White lime between two dark rails."""
    if p.lip: return DARK[6]
    if p.west: return DARK[5]
    if p.east: return DARK[2]
    n = p.v if p.across else p.v
    last = 6 if p.across else 15
    if n == 0: return DARK[5]
    if n == 1: return DARK[3]
    if n == last: return DARK[2]
    if n == last - 1: return DARK[4]
    if n == 2: return LIME[2]
    if h(p.u // 2, n, 21) < 0.025: return LIME[3]
    if not p.across and p.u % 61 < 9 and n == 6 + (p.u % 61) // 3: return LIME[2]
    return LIME[5 if n == 3 else 4]


def shingled(p):
    """A little roof of cedar shingles, its ridge along the middle."""
    def course(first, along, tones, light):
        j = (p.u + along) % 7
        t = tones
        if j == 0: return max(0, t - 2)
        return t + (1 if h((p.u + along) // 7, first, 31) > 0.7 else 0)
    if p.across:
        if p.v == 0: return CEDAR[6]
        if p.v == 1: return CEDAR[4 if p.u % 9 else 2]
        n = p.v - 2
        c, r = n // 3, n % 3
        return CEDAR[course(c, c * 3, [4, 3, 1][r], 0)]
    if p.v == 7: return CEDAR[6]
    if p.v == 8: return CEDAR[4 if p.u % 9 else 2]
    if p.v < 7:
        n = p.v
        c, r = (0, n) if n < 4 else (1, n - 4)
        return CEDAR[course(c, c * 3, [5, 4, 4, 2][r] if c == 0 else [5, 4, 3][r], 1)]
    n = p.v - 9
    c, r = (2, n) if n < 3 else (3, n - 3)
    return CEDAR[course(c, c * 3 + 2, [3, 3, 1][r] if c == 2 else [3, 3, 2, 1][r], 0)]


def thatched(p):
    """Straw laid over the ridge and stitched down."""
    def reed(a, b, base):
        n = h(a, b, 41)
        return base + (1 if n > 0.80 else -1 if n < 0.20 else 0)
    tie = p.u % 11
    if p.across:
        if p.v < 3: return STRAW[1 if tie == 0 else reed(p.u, 7, [5, 5, 4][p.v])]
        if p.v == 3: return STRAW[2]
        return STRAW[reed(p.u, 1, 4 if p.v < 6 else 3)]
    if 6 <= p.v <= 9: return STRAW[1 if tie == 0 else reed(p.u, 7, [5, 5, 5, 4][p.v - 6])]
    if p.v in (5, 10): return STRAW[2]
    left = p.v < 5
    if p.v == 0: return STRAW[3 if h(p.u, 1, 43) < 0.5 else 4]
    if p.v == 15: return STRAW[2]
    return STRAW[reed(p.u, 2 if left else 3, 4 if left else 3)]


FLOWER = {"w": hexc("#fff8f0"), "y": hexc("#ffd34e"), "p": hexc("#f58bb4"), "v": hexc("#b48cf0")}


def turfed(p):
    """Grass and small flowers growing along the top, in a trough of oak."""
    if p.lip: return OAK[6]
    last = 6 if p.across else 15
    if p.v == 0: return OAK[5]
    if p.v == last: return OAK[2 if not p.across else 3]
    if not p.across and p.v == 14: return OAK[4]
    n = p.v
    # a flower now and then: a cross of four petals round its eye
    k = p.u // 11 + p.lane * 50
    fu, fv = int(h(k, 1, 51) * 7) + 2, (3 if p.across else 4 + int(h(k, 2, 51) * 7))
    du, dv = p.u % 11 - fu, n - fv
    if h(k, 3, 51) < 0.62:
        if (du, dv) == (0, 0): return FLOWER["y"]
        if abs(du) + abs(dv) == 1: return FLOWER["wpv"[int(h(k, 4, 51) * 3)]]
        if (du, dv) == (1, 1) or (du, dv) == (0, 2): return TURF[1]
    if n == 1: return TURF[1]
    cu, cv = p.u // 5 + p.lane * 50, n // 4
    a, b = p.u % 5 - int(h(cu, cv, 53) * 3), n % 4
    tuft = {(0, 0): 4, (2, 0): 4, (0, 1): 3, (2, 1): 3, (1, 1): 4, (1, 2): 1}.get((a, b)) if h(cu, cv, 54) < 0.72 else None
    return TURF[tuft if tuft is not None else 2]


def drops(style, s, tx, ty, X, has):
    """What hangs over the face or stands out of it."""
    n, e, w = has(tx, ty - 1), has(tx + 1, ty), has(tx - 1, ty)
    if style is logs and n:                                       # the cut ends of the logs that run down
        for x in range(TILE):
            for y in range(7): s.put(x, y, OAK[1 if y < 6 else 0])
        for x0 in (0, 8):
            for j, row in enumerate([".25552.", "2566653", "2653663", "2636563", "2566653", ".23332."]):
                for i, ch in enumerate(row):
                    if ch != ".": s.put(x0 + i + (1 if x0 else 0) - (0 if x0 else 0), j, OAK[int(ch)])
    if style is thatched:
        for x in range(TILE):
            r = h(X + x, 5, 44)
            for k in range(1 + int(r * 3)): s.put(x, k, STRAW[3 if k == 0 and r > 0.3 else 2 if k < 2 else 1])
    if style is turfed:
        for x in range(TILE):
            r = h((X + x) // 2, 5, 45)
            if r > 0.6:
                for k in range(-1, 1 + int((r - 0.6) * 6)): s.put(x, k, TURF[3 if k < 0 else 2 if (X + x) % 2 else 1])
    if style is shingled:
        for x in range(TILE):
            s.put(x, 0, CEDAR[1 if (X + x) % 7 == 0 else 3]), s.put(x, 1, CEDAR[0])


def wall(tiles, tx, ty, style):
    kind = lh.WALLS[2]
    if style in (strapped, limed): kind = lh.Wall("Stone and dark timber", STONE, lh.RUBBLE, style="timber", timber=DARK)
    s = lh.paint_wall(kind, tiles, tx, ty)
    has = lambda x, y: (x, y) in tiles
    n, e, so, w = has(tx, ty - 1), has(tx + 1, ty), has(tx, ty + 1), has(tx - 1, ty)
    sw, se = has(tx - 1, ty + 1), has(tx + 1, ty + 1)
    X, Y = tx * TILE, ty * TILE
    filled = so and ((w and sw) or (e and se))
    over = (e or w or not n) and not (n and so and not (e and w) and not filled)
    if not so: drops(style, s, tx, ty, X, has)
    for y in range(16 if so else 8):
        across = over if y < 8 else filled
        for x in range(TILE):
            p = Piece(across, X + x if across else Y + y, y % 8 if across else x, across and x == 0 and not w, across and x == 15 and not e,
                      not so and y == 7, not across and over and y == 8, ty if across else tx + 40)
            c = style(p)
            s.put(x, y - 8, c)
    return s


WAYS = [("Big beams, pegged", beams), ("Round logs", logs), ("Dark beams, iron straps", strapped), ("Smooth rail", moulded),
        ("Carved diamonds", carved), ("Stones in a frame", cobbled), ("White plaster", limed), ("Cedar shingles", shingled), ("Straw thatch", thatched), ("Grass and flowers", turfed)]


def house(style):
    sc = kit.Scene(9, 8)
    sc.img[:] = hexc("#b77a58")
    tiles = {(x, y) for x in range(1, 8) for y in (1, 6)} | {(x, y) for x in (1, 7) for y in range(1, 7)} | {(5, 2), (5, 3), (5, 4), (6, 4)}
    doors = [(3, 6)]
    tiles -= set(doors)
    _, fl, wood = lh.FLOORS[0]
    lh.lay_floor(sc.img, fl, wood, {(x, y) for x in range(2, 7) for y in range(2, 6)} | set(doors), tiles)
    for (x, y) in tiles: sc.add(wall(tiles, x, y, style), x * TILE, y * TILE, y * TILE + 16)
    for (x, y) in doors: sc.add(ld.front(ld.DOORS[0], False), x * TILE, y * TILE, y * TILE + 16, order=1, shadow=False)
    sc.add(figure(LOOKS[1], "front", None, None), int(3.5 * TILE), int(4.7 * TILE), int(4.7 * TILE), order=2, shadow=False)
    sc.add(kit.torch(), 2 * TILE + 4, 2 * TILE, 2 * TILE + 16, order=1, shadow=False)
    return sc.draw(lambda c: c * 0.72)


if __name__ == "__main__":
    from PIL import Image
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "walls5")
    os.makedirs(out, exist_ok=True)
    k, head = 5, 50
    cut = (10, 6, 9 * TILE - 6, 8 * TILE - 10)
    w, high = (cut[2] - cut[0]) * k, (cut[3] - cut[1]) * k + head
    rows = (len(WAYS) + 1) // 2
    sheet = Image.new("RGB", (2 * w + 10, rows * high), "#15121e")
    for i, (name, style) in enumerate(WAYS):
        x, y = i % 2 * (w + 10), i // 2 * high
        sheet.paste(kit.image(house(style)).crop(cut).resize((w, high - head), 0), (x, y + head))
        words(sheet, x + 12, y + 8, f"{i + 1}  {name}", 30)
    sheet.save(os.path.join(out, "ten-tops.png"))
    print(sheet.size)
