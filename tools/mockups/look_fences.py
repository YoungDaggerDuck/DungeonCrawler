# Mock-ups of the fences the player builds (22 December 2026, 12:20, the owner: "I want a couple of different types - wooden
# (more farm-like), stone (more "castle-like") ... they should be able to connect to other fences, etc. to look nice! Just
# one fence in the world looks like a "pole"."). Eight kinds, four of wood and four of stone. Each kind is sixteen pieces, by
# which of its four sides has a neighbour of its kind (N 1, E 2, S 4, W 8); piece 0 is the pole alone. A straight run
# leaves out every other post, so rails run long.
#
#   python3 -I tools/mockups/look_fences.py [out folder]

import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
sys.path.insert(0, HERE)
import kit  # noqa: E402
from kit import Sheet, TILE, box, h, hexc, ramp  # noqa: E402

N, E, S, W = 1, 2, 4, 8

OAK = ramp("#2a1620", "#4b2a28", "#734429", "#9a6330", "#c0853f", "#dcaa5c", "#f4d592")       # new-cut oak
GREY = ramp("#26202c", "#443a42", "#665a58", "#8b7d70", "#ad9f88", "#ccc0a2", "#e8dfc0")      # old, weathered
CHALK = ramp("#3b3a56", "#6a6b88", "#9a9fb4", "#c6cad2", "#e4e4e0", "#f6f3e8", "#ffffff")     # painted white
HAZEL = ramp("#2a1a1e", "#4a2f26", "#6e4a2c", "#94693a", "#b88b4c", "#d8b06a", "#f0d699")     # withies
CASTLE = ramp("#1f1d30", "#37384f", "#525a74", "#737e97", "#98a4b6", "#bfc9d1", "#e6ebe6")    # dressed stone, cool
FIELD = ramp("#28232c", "#47403f", "#6a6158", "#8f8474", "#b3a78f", "#d2c8ac", "#ece5cc")     # field stone, warm
MOSS = ramp("#2c4a22", "#437028", "#649631", "#8ebc40", "#bcdc62")
IRON = ramp("#14131f", "#272a3c", "#434a61", "#717c93", "#b4c0cc")
ROPE = ramp("#6b4a2c", "#a67c48", "#d8b478", "#f2dcaa")


def sheet():
    return Sheet(48, 64, 16, 32)


# ------------------------------------------------------------------------------------------------------------- wood

FRONT = 12     # the row a post's foot stands on


def post(s, x, top, foot, wood, cut=None, wide=6, seed=0):
    """A round post from row `top` to row `foot`, its cut end showing: lit from the left, a crack down it."""
    cut = cut or wood
    side = {6: "254321", 7: "2554321", 5: "25431", 4: "2531"}[wide]
    for y in range(top + 2, foot + 1):
        for i, t in enumerate(side):
            t = int(t)
            if y >= foot - 1 and t > 1:
                t -= 1
            s.put(x + i, y, wood[t])
    # grain: two long strokes and a check in the wood
    a = top + 5 + int(h(seed, 1) * 2)
    for y in range(a, min(foot - 1, a + 5)):
        s.put(x + 2, y, wood[3])
    for y in range(foot - 5, foot - 1):
        s.put(x + wide - 3, y, wood[2])
    # the cut end: a bright ring round a darker heart
    end = {6: [".2552.", "256652", "264565", ".2552."], 7: [".25552.", "2566652", "2654562", ".25552."], 5: [".252.", "25662", "26452", ".252."], 4: [".55.", "2662", "2552"]}[wide]
    for j, row in enumerate(end):
        for i, ch in enumerate(row):
            if ch != ".":
                s.put(x + i, top - 1 + j, cut[int(ch)])
    for i in range(1, wide - 1):
        s.put(x + i, top + len(end) - 1, wood[2])
    s.fill(x, x + wide, FRONT - 4, FRONT + 1, 0, foot - top - 2)


RAIL = [
    "55665555544555666555554455566555",
    "44555444433444555444455444433445",
    "33344433223333344443332233333444",
    "12222211122222112222211122221221",
]


def rail(s, x0, x1, y, wood, phase=0, rows=RAIL, z=0, bow=True):
    """A rail along the screen from x0 to x1: split wood, its top lit, its grain running long, its underside dark."""
    for x in range(x0, x1):
        u = (x + phase) % 32
        for j, row in enumerate(rows):
            s.put(x, y + j, wood[int(row[u])])
    s.fill(x0, x1, FRONT - 2, FRONT, z, z + len(rows))


# A pair of rails running away up the screen, seen from above: the upper rail near and sunlit, and beside it, a pixel of
# ground between, the lower rail in its shade.
AWAY = [
    "652.31", "652.31", "642.31", "552.31", "652.31", "652.21", "642.21", "652.31",
    "652.31", "652.31", "552.31", "642.21", "642.21", "652.31", "652.31", "552.31",
]


def rails_away(s, y0, y1, wood, x=5, rows=AWAY):
    """Rails running away from ground row y0 to y1 of the tile (their tops nine pixels up)."""
    for y in range(y0, y1):
        for i, ch in enumerate(rows[y % 16]):
            if ch != ".":
                s.put(x + i, y, wood[int(ch)])
    s.fill(x, x + 3, y0 + 9, y1 + 9, 7, 9)
    s.fill(x + 4, x + 6, y0 + 3, y1 + 3, 1, 3)


def split_rail(mask, odd=0, plain=False, wood=OAK):
    s = sheet()
    if plain and mask == N | S:
        rails_away(s, 0, 16, wood)
        return s
    if mask & N:
        rails_away(s, -3, 0, wood)
    if mask & W:
        rail(s, 0, 8, 1, wood, odd * 16, z=8)
        rail(s, 0, 8, 7, wood, odd * 16 + 9, z=2)
    if mask & E:
        rail(s, 8, 16, 1, wood, odd * 16, z=8)
        rail(s, 8, 16, 7, wood, odd * 16 + 9, z=2)
    if plain:
        return s
    if mask & S:
        rails_away(s, 13, 16, wood)
    post(s, 5, -4, FRONT, wood, wide=6, seed=mask + odd * 7)
    # where a rail goes into the post: a dark line on its lit side, a peg
    for side, x in ((W, 4), (E, 11)):
        if mask & side:
            for y in (1, 2, 3, 4, 7, 8, 9, 10):
                s.put(x, y, wood[1])
    if mask & (E | W):
        for y in (3, 9):
            s.put(7, y, wood[1])
            s.put(7, y - 1, wood[6])
    return s


def sawn_post(s, x, top, foot, wood, wide=6, cap=True):
    """A square post of sawn wood under a flat cap board, its left edge caught by the light."""
    side = {6: "354432", 5: "35432"}[wide]
    for y in range(top + 3, foot + 1):
        for i, ch in enumerate(side):
            t = int(ch)
            s.put(x + i, y, wood[max(1, t - (1 if y >= foot - 1 or y == top + 3 else 0))])
    for y in range(top + 6, foot - 3):
        if (y * 7 + x) % 5 < 3:
            s.put(x + 2, y, wood[3])
    if cap:
        w = wide + 2
        s.tones(x - 1, top, ["." + "5" * (w - 2) + ".", "5" + "6" * (w - 2) + "4", "4" + "5" * (w - 3) + "43", "2" * w], wood)
    s.fill(x, x + wide, FRONT - 4, FRONT + 1, 0, foot - top - 2)


BOARD = ["5565555655555565", "4444344444443444", "2222222222222222"]


def brace(s, xa, ya, xb, yb, wood, lit, x0, x1):
    """A board nailed on aslant from (xa, ya) to (xb, yb), three pixels thick, clipped to x0..x1."""
    for x in range(x0, x1):
        f = (x + 0.5 - xa) / (xb - xa)
        if 0 <= f <= 1:
            y = int(round(ya + (yb - ya) * f))
            s.put(x, y - 1, wood[5 if lit else 4])
            s.put(x, y, wood[4 if lit else 3])
            s.put(x, y + 1, wood[2])


def ranch(mask, odd=0, plain=False, wood=OAK, span=(1, 1)):
    """Sawn boards: a top and a bottom rail and a cross between each two posts."""
    s = sheet()
    if plain and mask == N | S:
        rails_away(s, 0, 16, wood)
        return s
    if mask & N:
        rails_away(s, -3, 0, wood)
    for side, x0, x1, n in ((W, 0, 8, span[0]), (E, 8, 16, span[1])):
        if not mask & side:
            continue
        # the cross runs from post to post, whichever part of it lies on this tile
        if plain:
            a, b = 8 - 16 * span[0], 8 + 16 * span[1]
        else:
            a, b = (8 - 16 * n, 8) if side == W else (8, 8 + 16 * n)
        brace(s, a + 3, 1, b - 3, 10, wood, False, x0, x1)
        brace(s, a + 3, 10, b - 3, 1, wood, True, x0, x1)
        for y, ph in ((-2, 0), (9, 5)):
            rail(s, x0, x1, y, wood, ph, BOARD + ["1" * 16] if False else [r * 2 for r in BOARD], z=9 if y < 0 else 1)
    if plain:
        mid = 8 + 8 * (span[1] - span[0])
        if 0 <= mid < 16:
            s.put(mid, 5, wood[6]), s.put(mid - 1, 6, wood[1])
        return s
    if mask & S:
        rails_away(s, 13, 16, wood)
    sawn_post(s, 5, -5, FRONT, wood)
    for side, x in ((W, 4), (E, 11)):
        if mask & side:
            for y in range(-1, 11):
                if s.get(x, y) is not None:
                    s.put(x, y, wood[2])
    if mask & (E | W):
        for y in (0, 10):
            s.put(7, y, wood[6]), s.put(8, y, wood[1])
    return s


PICKETS = [0, 5, 11, 16, 21, 27]        # where each stands in two tiles


def picket(mask, odd=0, plain=False, wood=CHALK, dark=None):
    """Pointed boards close together on two rails: what goes round a farmhouse."""
    s = sheet()
    dark = dark or wood

    # The boards seen from their edge, one behind the other: a tip, the board, and the dark between it and the next.
    EDGE = [".56.", "3665", "3554", "3443", "2332"]

    def edgewise(y0, y1):
        for y in range(y0, y1):
            row = EDGE[[0, 1, 2, 3, 4, 0, 1, 2, 3, 4, 0, 1, 2, 3, 3, 4][y % 16]]
            for i, ch in enumerate(row):
                s.put(6 + i, y, dark[1] if ch == "." else wood[int(ch)])
        s.fill(6, 10, y0 + 9, y1 + 9, 0, 12)

    def boards(x0, x1):
        for y in (2, 3, 8, 9):
            for x in range(x0, x1):
                s.put(x, y, dark[3 if y in (2, 8) else 2])
        for p in PICKETS:
            x = p - odd * 16
            for i in range(4):
                if x0 <= x + i < x1:
                    for y in range(-3, 13):
                        t = [5, 4, 4, 3][i]
                        if y == -3:
                            t = [None, 6, 5, None][i]
                        elif y == -2:
                            t = [6, 5, 5, 3][i]
                        elif y in (4, 10):
                            t -= 1
                        elif y >= 11:
                            t -= 1 if y == 11 else 2
                        if t is not None:
                            s.put(x + i, y, wood[t])
            for y in (3, 9):
                if x0 <= x + 1 < x1:
                    s.put(x + 1, y, dark[2])
        s.fill(x0, x1, FRONT - 2, FRONT + 1, 0, 14)

    def cornerpost():
        for y in range(-4, 13):
            for i, ch in enumerate("354432"):
                t = int(ch) - (2 if y == 12 else 1 if y in (-4, 11) else 0)
                s.put(5 + i, y, wood[max(1, t)])
        s.tones(4, -9, ["...65...", "..6554..", ".655443.", "55544432", ".222211."], wood)
        s.fill(5, 11, 8, 13, 0, 17)

    if plain:
        if mask == N | S:
            edgewise(0, 16)
        else:
            boards(0, 16)
        return s
    if mask & N:
        edgewise(-3, 0)
    if mask & W:
        boards(0, 8)
    if mask & E:
        boards(8, 16)
    cornerpost()
    if mask & S:
        edgewise(13, 16)
    return s


def wattle(mask, odd=0, plain=False, wood=HAZEL):
    """Withies woven in and out of stakes: the oldest farm fence there is."""
    s = sheet()
    stake = OAK

    # A withy over a stake swells into the light; under one it goes into the dark. Four of them, three pixels each.
    OVER = ["2455654.", "24555543", ".2334432"]
    LIT = {0: (3, 2, 1), 1: (4, 3, 2), 2: (5, 4, 2), 3: (6, 5, 3), 4: (6, 5, 3), 5: (5, 4, 2), 6: (4, 3, 2), 7: (3, 2, 1)}

    def woven(x0, x1):
        for k in range(4):
            for x in range(x0, x1):
                u = (x + 8 * (k % 2)) % 16           # over the stake at 4, under the one at 12, and the next the other way
                tones = LIT[u] if u < 8 else (2, 2, 1) if u in (11, 12) else (3, 2, 1)
                for j in range(3):
                    s.put(x, 1 + k * 3 + j, wood[tones[j]])
        for cx in (3, 11):                            # the stakes, where no withy goes over them
            for i, t in enumerate((5, 3)):
                if x0 <= cx + i < x1:
                    for y in range(-3, 13):
                        k = (y - 1) // 3
                        if not (0 <= k < 4 and (cx == 3) == (k % 2 == 0)):
                            s.put(cx + i, y, stake[6 if y == -3 else t])
        s.fill(x0, x1, 9, 13, 0, 12)

    # From above: the withies' bends, one after another, and a stake's cut end every half tile.
    RIM = ["244431", "355542", "244431", ".2332."]

    def away(y0, y1):
        for y in range(y0, y1):
            for i, ch in enumerate(RIM[y % 4]):
                s.put(5 + i, y, wood[1] if ch == "." else wood[int(ch)])
            if y % 8 in (2, 3, 4):
                a, b = {2: (6, 5), 3: (5, 4), 4: (3, 2)}[y % 8]
                s.put(7, y, stake[a]), s.put(8, y, stake[b])
        s.fill(5, 11, y0 + 9, y1 + 9, 0, 10)

    if plain:
        away(0, 16) if mask == N | S else woven(0, 16)
        return s
    if mask & N:
        away(-3, 0)
    if mask & W:
        woven(0, 8)
    if mask & E:
        woven(8, 16)
    post(s, 5, -6, FRONT, stake, wide=6, seed=mask)
    # a withy bound round the post, twice
    for y in (0, 6):
        s.tones(4 if mask & W else 5, y, ["4565432"[: 7 if mask & W else 6], "2343211"[: 7 if mask & W else 6]], wood)
    if mask & S:
        away(13, 16)
    return s


# ------------------------------------------------------------------------------------------------------------ stone


def block(s, x, y, w, high, t, stone, clip=None, seed=0, soft=False, moss=0):
    """
    A cut stone w by high: flat, its top and left edge caught by the light, its foot and right side a tone down, now and
    then a chip or a crack in it. The joint round it is whatever lies there already.
    """
    x0, x1 = clip or (-99, 99)

    def p(i, j, tone):
        if x0 <= x + i < x1:
            s.put(x + i, y + j, stone[int(max(0, min(6, tone)))])
    for j in range(high):
        for i in range(w):
            tone = t
            if j == 0:
                tone = t + 1
            elif i == 0 and j < high - 1:
                tone = t + 1
            if j == high - 1 and high > 2:
                tone = t - 1
            elif i == w - 1 and j > 0:
                tone = t - 1
            if soft and (i in (0, w - 1)) and (j in (0, high - 1)):
                tone = 1 if not (i == 0 and j == 0) else t
            p(i, j, tone)
    r = h(seed, w, 3)
    if w >= 6 and high >= 4:
        if r < 0.22:                               # a crack from the top edge
            c = 2 + int(h(seed, 5) * (w - 4))
            p(c, 0, t - 1), p(c, 1, t - 2), p(c + 1, 2, t - 2)
        elif r < 0.42:                             # a chip out of a corner
            p(w - 2, 0, t - 1), p(w - 1, 0, 1), p(w - 1, 1, t - 2)
        elif r < 0.62:                             # two pits
            c = 1 + int(h(seed, 6) * (w - 4))
            p(c, 2, t - 1), p(c + 1, 2, t - 1)
        elif r < 0.75:                             # a worn, paler patch
            c = 1 + int(h(seed, 7) * (w - 4))
            p(c, 1, t + 1), p(c + 1, 1, t + 1), p(c, 2, t + 1)


def slab(s, x, y, w, deep, t, stone, clip=None, clip_y=None):
    """The top of a stone, seen from above: paler than its front, a line of light on its far and left edges."""
    x0, x1 = clip or (-99, 99)
    y0, y1 = clip_y or (-99, 99)
    for j in range(deep):
        for i in range(w):
            if x0 <= x + i < x1 and y0 <= y + j < y1:
                tone = t + 1 if (j == 0 or i == 0) else t - 1 if i == w - 1 else t
                s.put(x + i, y + j, stone[int(min(6, tone))])


def course(s, y, high, cuts, period, stone, clip, base=3, seed=0, joint=1, x_from=0):
    """A row of cut stones along the screen: `cuts` are where each begins within `period`."""
    x0, x1 = clip
    for x in range(x0, x1):
        for j in range(high):
            s.put(x, y + j, stone[joint])
    ends = cuts[1:] + [cuts[0] + period]
    for k in range(-2, 4):
        for i, (a, b) in enumerate(zip(cuts, ends)):
            bx = a + k * period - x_from
            t = base + (1 if h(i, y, seed, 9) > 0.72 else -1 if h(i, y, seed, 9) < 0.16 else 0)
            block(s, bx, y, b - a - 1, high - 1, t, stone, clip, seed=seed * 31 + i * 7 + y)


def battlement(mask, odd=0, plain=False, stone=CASTLE):
    """A castle's parapet: dressed stone, a merlon to a tile and a gap between, a turret at each end and corner."""
    s = sheet()
    px = odd * 16

    def wall_front(x0, x1):
        # its top, then two courses down to a plinth
        for x in range(x0, x1):
            for y in range(-3, 4):
                s.put(x, y, stone[5 if y == -3 else 4])
            if (x + px) % 8 == 3:
                for y in range(-2, 4):
                    s.put(x, y, stone[3])
            s.put(x, 3, stone[6 if (x + px) % 8 != 3 else 4])
        course(s, 4, 4, [0, 8], 16, stone, (x0, x1), seed=1, x_from=px)
        course(s, 8, 4, [4, 12], 16, stone, (x0, x1), seed=2, x_from=px)
        for x in range(x0, x1):
            s.put(x, 12, stone[1])
        s.fill(x0, x1, 5, 13, 0, 9)

    def merlon(x, foot_y, w=8, deep=5, up=6):
        """A tooth of the wall standing on its top, its front's foot at row foot_y."""
        slab(s, x, foot_y - up - deep, w, deep, 5, stone)
        block(s, x, foot_y - up, w, up, 3 if foot_y < 5 else 4, stone, seed=[4, 1][odd] if foot_y < 5 else [9, 2][odd])
        for i in range(w):
            s.put(x + i, foot_y - up, stone[6 if i < w - 1 else 4])
        for i in range(w):
            s.put(x + i, foot_y, stone[2])
        for j in range(3):                          # its shadow on the wall's top
            if s.get(x + w, foot_y - 1 - j) is not None:
                s.put(x + w, foot_y - 1 - j, stone[3])

    def wall_away(y0, y1):
        for y in range(y0, y1):
            for i in range(8):
                t = 5 if i == 0 else 3 if i == 7 else 4
                s.put(4 + i, y, stone[t])
        s.fill(4, 12, y0 + 9, y1 + 9, 0, 9)

    def turret():
        # a square pier a little prouder than the wall, under a slab that overhangs it
        for y in range(-5, 13):
            for x in range(3, 13):
                s.put(x, y, stone[1])
        for k, y in enumerate((-5, 0, 5)):
            wide = 5 if k % 2 else 0
            if wide:
                block(s, 3, y, 4, 4, 3, stone, seed=k + 3), block(s, 8, y, 5, 4, 4, stone, seed=k + 9)
            else:
                block(s, 3, y, 10, 4, 4 if k else 3, stone, seed=k * 5 + 2)
        block(s, 2, 10, 12, 3, 3, stone, seed=77)
        for x in range(3, 13):
            s.put(x, -5, stone[2])
        slab(s, 2, -14, 12, 6, 5, stone)
        for i in range(12):
            s.put(2 + i, -8, stone[6 if i < 11 else 5]), s.put(2 + i, -7, stone[4 if i else 5]), s.put(2 + i, -6, stone[3 if i < 11 else 2])
        # the slab's sunk middle
        for y in range(-12, -9):
            for x in range(4, 12):
                s.put(x, y, stone[3 if y == -12 or x == 4 else 4])
        s.fill(3, 13, 4, 13, 0, 18)

    if plain and mask == N | S:
        wall_away(0, 16)
        merlon(4, 8)
        return s
    if plain:
        wall_front(0, 16)
        merlon(4, 3, up=6)
        return s
    if mask & N:
        wall_away(-3, 0)
    if mask & W:
        wall_front(0, 4)
    if mask & E:
        wall_front(12, 16)
    turret()
    if mask & S:
        wall_away(13, 16)
    return s


def courtyard(mask, odd=0, plain=False, stone=CASTLE, cap=None):
    """A garden wall under a rounded coping, between piers with a stone ball on each."""
    s = sheet()
    cap = cap or stone
    px = odd * 16

    def wall_front(x0, x1):
        for x in range(x0, x1):
            u = (x + px) % 16
            for y, t in ((-1, 5), (0, 6), (1, 5), (2, 4), (3, 3)):
                if u == 7:
                    t -= 2
                elif u == 8:
                    t = min(6, t + 1)
                s.put(x, y, cap[t])
            s.put(x, 4, stone[1])
        course(s, 5, 4, [2, 10], 16, stone, (x0, x1), seed=3, x_from=px)
        course(s, 9, 4, [5, 14], 16, stone, (x0, x1), seed=4, x_from=px)
        s.fill(x0, x1, 6, 13, 0, 11)

    def wall_away(y0, y1):
        for y in range(y0, y1):
            for i, ch in enumerate("455443"):
                t = int(ch)
                if y % 16 == 7:
                    t -= 2
                elif y % 16 == 8:
                    t = min(6, t + 1)
                s.put(5 + i, y, cap[max(1, t)])
        s.fill(5, 11, y0 + 10, y1 + 10, 0, 11)

    def pier():
        for y in range(-3, 13):
            for x in range(4, 12):
                s.put(x, y, stone[1])
        block(s, 4, -2, 8, 4, 4, stone, seed=11)
        block(s, 4, 3, 5, 4, 3, stone, seed=12), block(s, 10, 3, 2, 4, 3, stone)
        block(s, 4, 8, 3, 3, 4, stone), block(s, 8, 8, 4, 3, 3, stone, seed=5)
        block(s, 3, 11, 10, 2, 3, stone)
        # its cap, stepped, and the ball
        s.tones(3, -6, ["4666666655", "3555555443", ".22222221."], cap)
        s.tones(5, -8, ["..3553..", ".455443."], cap)
        s.tones(5, -12, [".3553.", "365442", "354431", ".3321."], cap)
        s.fill(4, 12, 5, 13, 0, 20)

    if plain and mask == N | S:
        wall_away(0, 16)
        return s
    if plain:
        wall_front(0, 16)
        return s
    if mask & N:
        wall_away(-3, 0)
    if mask & W:
        wall_front(0, 4)
    if mask & E:
        wall_front(12, 16)
    pier()
    if mask & S:
        wall_away(13, 16)
    return s


# Field stones, each written out: where it lies in a run two tiles long, and how big it is.
DRY = [
    (0, 8, 10, 5), (11, 9, 6, 4), (18, 8, 8, 5), (27, 9, 5, 4),
    (-2, 3, 7, 5), (6, 3, 8, 5), (15, 4, 5, 4), (21, 3, 8, 5),
]
RIDGE = [(0, 6, 5), (6, 5, 6), (11, 5, 4), (16, 6, 6), (22, 5, 5), (27, 5, 4)]     # the stones set on edge along the top


def cobble(s, x, y, w, high, t, stone, clip=None):
    """A rounded stone: its corners off, light along its upper left, dark under its lower right."""
    x0, x1 = clip or (-99, 99)
    for j in range(high):
        for i in range(w):
            corner = (i in (0, w - 1)) and (j in (0, high - 1))
            if corner or not x0 <= x + i < x1:
                continue
            tone = t
            if j == 0 or (i == 0 and j < high - 1):
                tone = t + 1
            if j == high - 1 or i == w - 1:
                tone = t - 1
            if j == 1 and 1 <= i <= max(1, w // 3):
                tone = t + 2 if j == 1 and i == 1 else t + 1
            s.put(x + i, y + j, stone[int(max(0, min(6, tone)))])


def mossy(s, x0, x1, y0, y1, seed, share, px=0):
    """Moss lying along the tops of what is already there, hanging down here and there."""
    for x in range(x0, x1):
        u = (x + px) % 32
        long = h(u // 3, 1, seed) * 5 * share + (h(u, 2, seed) - 0.5) * 1.6
        if h(u // 5, 3, seed) > share:
            continue
        top = next((y for y in range(y0, y1) if s.get(x, y) is not None), None)
        if top is None:
            continue
        n = max(1, int(round(long)))
        for k in range(n):
            t = 4 if k == 0 and h(u, 5, seed) < 0.45 else 3 if k == 0 else 1 if k == n - 1 else 2
            s.put(x, top + k, MOSS[t])


def drystone(mask, odd=0, plain=False, stone=FIELD, moss=0.75):
    """Stones from the field laid without mortar, a row set on edge along the top, moss getting into it."""
    s = sheet()
    px = odd * 16

    def wall_front(x0, x1):
        for x in range(x0, x1):
            for y in range(0, 13):
                s.put(x, y, stone[0 if y > 11 else 1])
        for k in (-32, 0, 32):
            for i, (a, y, w, high) in enumerate(DRY):
                cobble(s, a + k - px, y, w, high, 3 + (1 if h(i, 4) > 0.7 else -1 if h(i, 4) < 0.2 else 0), stone, (x0, x1))
            for i, (a, w, high) in enumerate(RIDGE):
                cobble(s, a + k - px, 2 - high, w, high + 1, 4 if i % 2 else 3, stone, (x0, x1))
        mossy(s, x0, x1, -6, 4, 21, moss, px)
        s.fill(x0, x1, 6, 13, 0, 13)

    # The wall from above: two rows of stones with small ones packed between, none alike, over a tile and round again.
    ABOVE = [(4, 0, 8, 5), (4, 5, 5, 5), (9, 5, 3, 5), (4, 10, 3, 6), (7, 10, 5, 6)]
    TUFTS = [(9, 3, ["443", "3321", ".21."]), (4, 9, ["34", "232", "12."])]

    def wall_away(y0, y1):
        t = Sheet(48, 80, 16, 32)
        for y in range(-16, 32):
            for x in range(4, 12):
                t.put(x, y, stone[1])
        for k in (-16, 0, 16):
            for i, (x, y, w, high) in enumerate(ABOVE):
                cobble(t, x, y + k, w, high, 4 if i in (0, 2, 4) else 3, stone)
            for x, y, rows in TUFTS:
                if h(k + odd * 5, y, 3) < moss + 0.3:
                    t.tones(x, y + k, rows, MOSS)
        for y in range(y0, y1):
            for x in range(4, 12):
                s.put(x, y, t.get(x, y))
        s.fill(4, 12, y0 + 10, y1 + 10, 0, 12)

    def pier():
        for y in range(-5, 13):
            for x in range(3, 13):
                if not (x in (3, 12) and y in (-5, 12)):
                    s.put(x, y, stone[1])
        for i, (x, y, w, high) in enumerate([(3, 8, 6, 5), (9, 9, 4, 4), (3, 4, 4, 4), (7, 4, 6, 5), (3, -1, 7, 5), (10, 0, 3, 4)]):
            cobble(s, x, y, w, high, 3 + (i % 3 == 0), stone)
        cobble(s, 2, -7, 12, 6, 4, stone)      # one great flat stone on top
        for x in range(4, 12):
            s.put(x, -6, stone[6 if x < 9 else 5])
        for x in range(3, 13):
            s.put(x, -3, stone[3])
        for x, n in ((3, 3), (4, 4), (5, 2), (6, 2), (7, 1), (10, 1), (11, 2)):
            for k in range(n):
                s.put(x, -7 + k + (1 if x == 3 else 0), MOSS[[3, 2, 2, 1][k] if x != 4 else [4, 3, 2, 1][k]])
        s.fill(3, 13, 5, 13, 0, 17)

    if plain and mask == N | S:
        wall_away(0, 16)
        return s
    if plain:
        wall_front(0, 16)
        return s
    if mask & N:
        wall_away(-3, 0)
    if mask & W:
        wall_front(0, 4)
    if mask & E:
        wall_front(12, 16)
    pier()
    if mask & S:
        wall_away(13, 16)
    return s


def railing(mask, odd=0, plain=False, stone=CASTLE, iron=IRON):
    """Wrought iron with a spear on every bar, on a low kerb, between stone piers: a keep's gate, or a graveyard's."""
    s = sheet()
    px = odd * 16

    def bars(x0, x1):
        for x in range(x0, x1):
            u = (x + px) % 8
            for y, t in ((9, 5), (10, 4), (11, 3), (12, 2)):           # the kerb
                s.put(x, y, stone[max(1, t - (2 if (x + px) % 16 == 15 else 0))])
            for y, t in ((0, 3), (1, 1), (6, 2), (7, 0)):                # its two bars across
                s.put(x, y, iron[t])
        for x in range(x0 - 2, x1 + 2):
            if (x + px) % 4 == 2:
                tall = (x + px) % 8 == 2
                top = -5 if tall else -3
                tip = [(0, 0, 4), (-1, 1, 3), (0, 1, 4), (1, 1, 2), (0, 2, 3)] if tall else [(0, 0, 4), (0, 1, 3)]
                for i, j, t in tip:
                    if x0 <= x + i < x1:
                        s.put(x + i, top + j, iron[t])
                if x0 <= x < x1:
                    for y in range(top + (3 if tall else 2), 9):
                        s.put(x, y, iron[3 if y in (-1, 2, 3) else 2 if y != 0 else 4])
        s.fill(x0, x1, 8, 13, 0, 3)
        for x in range(x0, x1):
            if (x + px) % 4 == 2:
                s.fill(x, x + 1, 10, 11, 3, 14)
        s.fill(x0, x1, 10, 11, 11, 12)

    def away(y0, y1):
        for y in range(y0, y1):
            for i, ch in enumerate("254431"):                # the kerb from above
                s.put(5 + i, y, stone[max(1, int(ch) - (1 if y % 16 == 15 else 0))])
        for y in range(y0, y1):                               # the rail along it, and each spear's point
            u = y % 4
            s.put(7, y, iron[[3, 2, 2, 2][u]]), s.put(8, y, iron[[2, 1, 1, 1][u]])
            if u == 1:
                s.put(7, y, iron[4])
        s.fill(5, 11, y0 + 3, y1 + 3, 0, 3)
        s.fill(7, 8, y0 + 10, y1 + 10, 11, 12)

    def pier():
        for y in range(-4, 13):
            for x in range(4, 12):
                s.put(x, y, stone[1])
        block(s, 4, -3, 8, 4, 4, stone, seed=21)
        block(s, 4, 2, 3, 4, 3, stone), block(s, 8, 2, 4, 4, 4, stone)
        block(s, 4, 7, 8, 3, 3, stone, seed=23)
        block(s, 3, 11, 10, 2, 3, stone)
        # a low pyramid
        s.tones(3, -10, ["....65....", "...6543...", "..655433..", ".66554332.", "5666655443", "3444433322", ".22222211."], stone)
        s.fill(4, 12, 5, 13, 0, 19)

    if plain and mask == N | S:
        away(0, 16)
        return s
    if plain:
        bars(0, 16)
        return s
    if mask & N:
        away(-3, 0)
    if mask & W:
        bars(0, 4)
    if mask & E:
        bars(12, 16)
    pier()
    if mask & S:
        away(13, 16)
    return s


KINDS = {"1 Split rail": split_rail, "2 Ranch cross": ranch, "3 Picket": picket, "4 Wattle": wattle,
         "5 Battlement": battlement, "6 Courtyard": courtyard, "7 Dry stone": drystone, "8 Iron railing": railing}


def templates(kind, back, scale=6, only=None):
    """The sixteen pieces in a square, each on a tile."""
    cw, ch = 32, 44
    im = np.zeros((4 * ch, 4 * cw, 3)) + back
    for m in range(16):
        s = kind(m)
        ox, oy = (m % 4) * cw + 8, (m // 4) * ch + 22
        for Y, X in zip(*np.nonzero(s.on)):
            y, x = Y - s.oy + oy, X - s.ox + ox
            if 0 <= y < im.shape[0] and 0 <= x < im.shape[1]:
                im[y, x] = s.rgb[Y, X]
    return kit.image(im, scale)


def sides(tiles, x, y):
    return (N if (x, y - 1) in tiles else 0) | (E if (x + 1, y) in tiles else 0) | (S if (x, y + 1) in tiles else 0) | (W if (x - 1, y) in tiles else 0)


def is_plain(tiles, x, y, of=None):
    """
    Whether a tile of a fence goes without its post: on a straight run, the tile beside an end, a corner or a crossing,
    and every other tile of what is left between, so that a rail is never longer than three tiles nor shorter than two
    where there is room.
    """
    of = of or (lambda a, b: sides(tiles, a, b))
    m = of(x, y)
    if m not in (E | W, N | S):
        return False
    dx, dy = (1, 0) if m == E | W else (0, 1)

    def far(sign):
        for k in range(1, 4):
            if of(x + sign * k * dx, y + sign * k * dy) != m:
                return k
        return 4
    back, on = far(-1), far(1)
    if back == 1 or on == 1:
        return True
    if back == 2 and on == 2:
        return False
    return (x * dx + y * dy) % 2 == 1


def span_to(tiles, x, y, dx, dy, posts):
    for k in range(1, 5):
        if (x + dx * k, y + dy * k) not in tiles or posts(x + dx * k, y + dy * k):
            return k
    return 1


def lay(scene, kind, tiles, joins=()):
    """
    Lays a fence of one kind. It joins its own kind, and whatever else stands in `joins` (other fences, a wall): there
    it reaches to the tile's edge as ever, and keeps its post, for the other to meet.
    """
    tiles = set(tiles)
    every = tiles | set(joins)

    def straight(x, y):
        m = sides(every, x, y)
        return m if m in (E | W, N | S) and m == sides(tiles, x, y) else 0

    def bare(x, y):
        m = straight(x, y)
        if not m:
            return False
        along = x if m == E | W else y
        if kind is split_rail or (kind is ranch and m == N | S):
            return is_plain(tiles, x, y, straight)
        if kind is ranch:
            return along % 2 == 1
        if kind in (courtyard, railing, drystone):         # a pier every five tiles of a long run
            return along % 5 != 0 or not (straight(x - (m == E | W), y - (m == N | S)) and straight(x + (m == E | W), y + (m == N | S)))
        return True

    for (x, y) in tiles:
        m = sides(every, x, y)
        if kind is ranch:
            posts = lambda a, b: not bare(a, b)
            s = kind(m, x % 2, bare(x, y), span=(span_to(tiles, x, y, -1, 0, posts), span_to(tiles, x, y, 1, 0, posts)))
        else:
            s = kind(m, x % 2, bare(x, y))
        scene.add(s, x * TILE, y * TILE, y * TILE + FRONT)


def yard(kind, back):
    sc = kit.Scene(12, 9)
    sc.img[:] = back
    t = [(x, 1) for x in range(1, 9)] + [(1, y) for y in range(1, 7)] + [(8, y) for y in range(1, 7)] + [(x, 6) for x in range(1, 4)] + [(6, 6), (7, 6), (5, 1), (5, 2), (5, 3), (10, 3), (10, 6), (11, 6)]
    lay(sc, kind, t)
    sc.draw(lambda c: c * 0.72)
    return sc.img


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "fences")
    os.makedirs(out, exist_ok=True)
    back = hexc("#7fae3c")
    for name, kind in KINDS.items():
        a = templates(kind, back)
        b = kit.image(yard(kind, back), 6)
        im = Image.new("RGB", (a.width + b.width + 12, max(a.height, b.height)))
        im.paste(a, (0, 0))
        im.paste(b, (a.width + 12, 0))
        im.save(os.path.join(out, "draft-" + name.split()[0] + ".png"))
        print(name, im.size)
