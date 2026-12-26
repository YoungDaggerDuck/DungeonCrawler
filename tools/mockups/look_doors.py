# Mock-ups of the doors a house has (22 December 2026, the owner: "Do doors please"). A door to each tree's wood, and one of a
# castle. A door stands in a wall as the wall's own face does (decision 0021): in a wall that runs across the screen it is seen
# from the front, in a frame as high as the wall; in one that runs down the screen it is seen end on, a leaf
# between two posts. Open, a leaf seen from the front swings away from us and one seen end on turns its face to us. Two side by
# side are one double door.
#
#   python3 -I tools/mockups/look_doors.py [out folder]

import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
sys.path.insert(0, HERE)
import kit  # noqa: E402
from kit import Sheet, TILE, h, hexc, ramp  # noqa: E402
import look_house as lh  # noqa: E402
import look_fences as lf  # noqa: E402

PALE = ramp("#4a3426", "#7a5836", "#a07e4e", "#c0995c", "#d9b876", "#ecd394", "#fbeec0")          # palm
CHERRY = ramp("#2e1418", "#5c2a24", "#7f3e2c", "#9f5536", "#b96c42", "#d08a56", "#e6ae78")
PINE = ramp("#22131a", "#3f2524", "#57352c", "#6f4736", "#875b42", "#a07352", "#bd936a")
OAK = ramp("#3a1f1c", "#6b3f26", "#8f5a2e", "#ad7438", "#c68c46", "#dba65a", "#efc67c")
DARK = ramp("#24161c", "#3e2626", "#573529", "#714632", "#8a593c", "#a5714a", "#c08f62")             # a castle's oak
IRON = ramp("#262436", "#3e3c54", "#5c5b78", "#8a8aa8", "#c2c4d8")
BRASS = ramp("#6a3f1e", "#b0742a", "#e8b548", "#fff0a8")
PAPER = ramp("#a88a72", "#d9c2a0", "#f2e4c6", "#fffaf0")
GLASS = ramp("#7a4a22", "#d98a34", "#ffcf6a", "#fff2b8")                                              # a lit room behind it
STONE = lf.CASTLE

HIGH, WIDE = 17, 12          # a leaf, seen from the front


class Door:
    def __init__(self, name, wood, frame, leaf):
        self.name, self.wood, self.frame, self.leaf = name, wood, frame, leaf


def grid(): return [[None] * WIDE for _ in range(HIGH)]


def planks(g, wood, wide=4, seed=1):
    """Upright planks, each lit on its left with a dark line between, two tones laid flat."""
    for y in range(HIGH):
        for x in range(WIDE):
            k, u = divmod(x, wide)
            t = 4 + (1 if h(k, seed, 3) > 0.62 else -1 if h(k, seed, 3) < 0.3 else 0)
            t = 1 if u == wide - 1 and x < WIDE - 1 else min(6, t + 1) if u == 0 else t
            g[y][x] = wood[t]


def rail(g, y, wood, high=3):
    for x in range(WIDE):
        for j in range(high): g[y + j][x] = wood[(6, 5, 3, 3)[j] if j < high - 1 else 2]


def edge(g, wood):
    """The leaf's own edge: light along its top and its left, dark down its right."""
    for x in range(WIDE): g[0][x] = wood[2]
    for y in range(HIGH): g[y][WIDE - 1] = wood[2]
    for x in range(WIDE): g[HIGH - 1][x] = wood[1]


def knob(g, x, y, c=BRASS):
    g[y][x], g[y][x + 1], g[y + 1][x], g[y + 1][x + 1] = c[3], c[2], c[2], c[1]


def farmhouse(wood):
    g = grid()
    planks(g, wood)
    edge(g, wood)
    rail(g, 2, wood), rail(g, 12, wood)
    for i in range(7):                      # the brace, from the hinge's foot up to the latch
        y = 11 - i
        for d in range(3):
            x = 1 + int(i * 1.35) + d
            if x < WIDE - 1: g[y][x] = wood[(6, 5, 2)[d]]
    for y in (3, 13):                       # strap hinges
        for x in range(5): g[y][x] = IRON[1 if x else 2]
        g[y][5] = IRON[3]
    knob(g, 8, 9)
    return g


def louvre(wood):
    g = grid()
    for y in range(HIGH):
        for x in range(WIDE): g[y][x] = wood[4]
    for y in range(HIGH):
        for x in range(WIDE):
            if x in (0, 1): g[y][x] = wood[6 if x == 0 else 4]
            elif x in (WIDE - 2, WIDE - 1): g[y][x] = wood[4 if x == WIDE - 2 else 2]
    for (y0, y1) in ((2, 8), (10, 15)):     # slats, each lit along its top
        for y in range(y0, y1):
            for x in range(2, WIDE - 2): g[y][x] = wood[(5, 2)[(y - y0) % 2]] if (y - y0) % 2 == 0 or x > 1 else wood[1]
    for x in range(WIDE): g[0][x], g[1][x], g[8][x], g[9][x], g[15][x], g[16][x] = wood[2], wood[5], wood[5], wood[3], wood[4], wood[1]
    knob(g, 9, 8)
    return g


def paper(wood):
    """Paper in a lattice, with a spray of blossom painted on it."""
    g = grid()
    for y in range(HIGH):
        for x in range(WIDE):
            bar = x in (0, WIDE - 1) or y in (0, 1, 11, HIGH - 1) or x == 6 and y < 11 or y == 6
            g[y][x] = wood[3] if bar else PAPER[2]
    for y in range(HIGH):
        for x in range(1, WIDE - 1):
            if tuple(g[y][x]) == tuple(PAPER[2]) and (tuple(g[y - 1][x]) == tuple(wood[3]) or x and tuple(g[y][x - 1]) == tuple(wood[3])): g[y][x] = PAPER[1]
    for y in range(12, HIGH - 1):           # a panel of wood at its foot
        for x in range(1, WIDE - 1): g[y][x] = wood[5 if y == 12 or x == 1 else 4]
    for x in range(WIDE): g[1][x], g[11][x] = wood[5], wood[5]
    for y in range(HIGH): g[y][0] = wood[5]
    for x in range(WIDE): g[HIGH - 1][x] = wood[1]
    P, Q, Y = hexc("#f08aa8"), hexc("#d65a80"), hexc("#ffd95a")
    for (x, y, c) in [(3, 7, P), (2, 8, P), (3, 8, Y), (4, 8, P), (3, 9, Q), (9, 3, P), (8, 4, P), (9, 4, Y), (10, 4, P), (9, 5, Q)]: g[y][x] = c
    return g


def cabin(wood):
    """Broad planks with a window of four panes, a lit room behind it."""
    g = grid()
    planks(g, wood, 6, 5)
    edge(g, wood)
    for y in range(2, 9):
        for x in range(2, 10):
            rim = y in (2, 8) or x in (2, 9)
            g[y][x] = wood[6 if y == 2 or x == 2 else 1] if rim else wood[5] if x in (5, 6) and x == 5 or y == 5 else GLASS[3 if x + y < 9 else 2]
    rail(g, 11, wood)
    for y in range(9, 11): g[y][5] = wood[1]
    knob(g, 9, 10)
    return g


def castle(wood):
    g = grid()
    planks(g, wood, 3, 9)
    edge(g, wood)
    for y in (3, 4, 11, 12):                # iron bands, a stud to a plank
        for x in range(WIDE): g[y][x] = IRON[2 if y in (3, 11) else 1]
    for y in (3, 11):
        for x in (1, 4, 7, 10): g[y][x] = IRON[4]
    for (x, y) in [(8, 7), (9, 7), (7, 8), (10, 8), (7, 9), (10, 9), (8, 10), (9, 10)]: g[y][x] = IRON[3 if y < 9 else 2]     # a ring
    return g


DOORS = [
    Door("Farmhouse door", OAK, "wood", farmhouse(OAK)),
    Door("Louvred door", PALE, "wood", louvre(PALE)),
    Door("Paper door", CHERRY, "wood", paper(CHERRY)),
    Door("Cabin door", PINE, "log", cabin(PINE)),
    Door("Castle door", DARK, "arch", castle(DARK)),
]


def front(door, open=False, pair=0):
    """
    A door seen from the front; the origin is its tile's top left. `pair` is 0 for one alone, 1 for the left half of a double
    door and 2 for the right.
    """
    s = Sheet(40, 48, 12, 28)
    w, f = door.wood, door.frame
    flip = pair == 2
    # ---- the leaf
    leaf_x = 2 if pair == 0 else 3 if pair == 1 else 1
    if not open:
        for y in range(HIGH):
            for x in range(WIDE):
                c = door.leaf[y][x]
                s.put(leaf_x + (WIDE - 1 - x if flip else x), y - 1, c)
        for y in range(HIGH):               # a double door's leaves meet in the middle
            if pair == 1: s.put(15, y - 1, w[3]), s.put(14, y - 1, w[4]), s.put(2, y - 1, w[2])
            if pair == 2: s.put(0, y - 1, w[1]), s.put(13, y - 1, w[2])
        if f == "arch":                     # and an arched one's planks go on up into the arch
            for y in range(-5, 0):
                for x in range(2 if pair != 2 else 0, 14 if pair != 1 else 16):
                    c = s.get(x, 1)
                    s.put(x, y, c if c is not None else w[4])
        for x in range(2 if pair != 2 else 0, (14 if pair != 1 else 16) if f != "arch" else 0):          # the lintel's shade on it
            c = s.get(x, -1)
            if c is not None: s.put(x, -1, w[0]); s.put(x, 0, s.get(x, 0) * 0.72)
    else:
        # The leaf has swung away: its edge is all that is seen of it.
        hx = [2, 3, 4] if not flip else [13, 12, 11]
        for y in range(HIGH):
            for i, x in enumerate(hx): s.put(x, y - 1, w[(3, 5, 2)[i]] if y < HIGH - 1 else w[1])
        if f == "arch":
            for y in (-2, -3):
                for i, x in enumerate(hx): s.put(x, y, w[(3, 5, 2)[i]])
        for y in (3, 11): s.put(hx[1], y, IRON[3])
    # ---- the frame: two posts and a lintel, four pixels over the wall
    posts = ([0] if pair != 2 else []) + ([14] if pair != 1 else [])
    if f == "arch":
        st = STONE
        for px in posts:
            for y in range(-4, 16):
                for i in range(2):
                    stone = (y + 4 + (3 if px else 0)) // 5
                    t = (5, 4)[i] if px == 0 else (4, 2)[i]
                    if (y + 4 + (3 if px else 0)) % 5 == 4: t = 2 if i == 0 else 1
                    s.put(px + i, y, st[t])
        # the arch: stones wedged round over the leaf's rounded top, as deep as the wall's own top is
        off = 16 if pair == 2 else 0
        span = 16 if pair == 0 else 32
        mid, r = span / 2, span / 2 - 2
        for y in range(-8, 2):
            for x in range(16):
                X = x + off
                d = np.hypot((X + 0.5 - mid) / r, (y - 1.5) / 6.2)
                if y > -4 and (d < 1 or X < 2 or X >= span - 2): continue
                t = {-8: 5, -7: 6, -6: 6, -5: 4, -4: 3}.get(y, 4)
                if y >= -4: t = 5 if d >= 1.16 or X < mid - 3 else 4
                if d < 1.16 and y >= -4: t = 2
                if y > -8 and abs(X + 0.5 - mid) > 2 and (int(abs(X + 0.5 - mid) + 1.5)) % 5 == 0: t = max(1, t - 3)
                s.put(x, y, st[t])
        for x in range(16):                 # the keystone
            X = x + off
            if abs(X + 0.5 - mid) < 2:
                for y in range(-8, -2): s.put(x, y, st[6 if y < -5 else 5 if y < -3 else 3])
            elif abs(X + 0.5 - mid) < 3:
                for y in range(-7, -3): s.put(x, y, st[2])
    else:
        dark = w[1]
        for px in posts:
            for y in range(-4, 16):
                lit = px == 0
                a, b = (w[6], w[4]) if lit else (w[5], w[2])
                if f == "log" and y % 6 == 3: a, b = w[4], w[2]
                s.put(px, y, a if y < 15 else dark), s.put(px + 1, y, b if y < 15 else dark)
        out = 1                                                                   # the lintel reaches past the posts
        a, b = (-out if pair != 2 else 0), (16 + out if pair != 1 else 16)
        for x in range(a, b):
            for y, t in ((-8, 5), (-7, 6), (-6, 5), (-5, 5), (-4, 4), (-3, 3), (-2, 2)):
                if f == "log" and (x + (0 if pair != 2 else 16)) % 9 == 4 and y < -4: t -= 1
                if x == a and pair != 2 and y > -7: t = min(6, t + 1)
                if x == b - 1 and pair != 1: t = max(1, t - 1)
                s.put(x, y, w[t])
        if f == "log":
            for x in ((a, a + 1) if pair != 2 else ()) + ((b - 2, b - 1) if pair != 1 else ()):
                for y in (-5, -4, -3): s.put(x, y, w[6 if y == -4 else 5])
    return s


def sill(door, pair=0):
    """What lies on the ground in a doorway: its sill, flat, walked over. The origin is the tile's top left."""
    s = Sheet(16, 16)
    t = STONE if door.frame == "arch" else door.wood
    for x in range(2 if pair != 2 else 0, 14 if pair != 1 else 16):
        for i, y in enumerate(range(11, 16)): s.put(x, y, t[(3, 4, 4, 3, 1)[i]] if (x + (8 if pair == 2 else 0)) % 8 != 7 or i > 3 else t[2])
    return s


def side(door, open=False, west=False):
    """A door in a wall that runs down the screen, seen end on; the origin is its tile's top left."""
    s = Sheet(56, 56, 20, 28)
    w = door.wood
    st = STONE if door.frame == "arch" else w
    post(s, st, 0)
    if open:
        for y in range(HIGH):
            for x in range(WIDE): s.put(11 + x if not west else 4 - x, y - 13, door.leaf[y][x])
        for x in range(WIDE):               # the top of the leaf
            s.put(11 + x if not west else 4 - x, -14, w[6]), s.put(11 + x if not west else 4 - x, -15, w[5])
        return s
    for y in range(-14, 0):                 # the leaf's top edge, between the posts
        for i, x in enumerate(range(6, 10)): s.put(x, y, w[(5, 6, 4, 2)[i]] if y > -14 else w[2])
        s.put(5, y, w[1]), s.put(10, y, w[0])
    metal = IRON if door.frame == "arch" else BRASS                       # a handle each side
    lit = 4 if door.frame == "arch" else 3
    for (x, y, c) in ((4, -11, lit), (4, -10, lit - 1), (11, -11, lit - 1), (11, -10, lit - 2)): s.put(x, y, metal[c])
    post(s, st, 13)
    return s


def post(s, st, y0):
    """A post of the frame of a door seen end on, six across and three deep, as high as the wall."""
    top = y0 - 16
    for y in range(3):
        for x in range(6): s.put(5 + x, top + y, st[(6, 6, 5, 5, 4, 3)[x]] if y < 2 else st[4])
    for y in range(16):
        for x in range(6): s.put(5 + x, top + 3 + y, st[(5, 4, 4, 3, 3, 1)[x]] if 0 < y < 15 else st[2] if y == 0 else st[1])


# ------------------------------------------------------------------------------------------------------------ sheets


def lay_walls(sc, kind, w):
    for (x, y) in w: sc.add(lh.paint_wall(kind, w, x, y), x * TILE, y * TILE, y * TILE + 16)


def sheet(out):
    """Each door alone, open, double, double and open, and end on shut and open, in the two walls there are."""
    walls = [lh.WALLS[2], lh.WALLS[0]]
    rows = []
    for k, door in enumerate(DOORS):
        sc = kit.Scene(26, 6)
        sc.img[:] = hexc("#b77a58")
        kind = walls[1] if door.frame == "arch" else walls[k % 2]
        w = {(x, 2) for x in range(1, 17)} - {(3, 2), (6, 2), (9, 2), (10, 2), (13, 2), (14, 2)}
        for x in (19, 23): w |= {(x, y) for y in range(0, 6)} - {(x, 3)}
        lay_walls(sc, kind, w)
        for (x, y, p) in [(6, 2, 0), (13, 2, 1), (14, 2, 2)]: sc.add(sill(door, p), x * TILE, y * TILE, 0, shadow=False)
        for (x, y, s, line) in [(3, 2, front(door), 16), (6, 2, front(door, True), 16), (9, 2, front(door, False, 1), 16), (10, 2, front(door, False, 2), 16),
                                (13, 2, front(door, True, 1), 16), (14, 2, front(door, True, 2), 16), (19, 3, side(door), 16), (23, 3, side(door, True), 3)]:
            sc.add(s, x * TILE, y * TILE, y * TILE + line, order=1, shadow=False)
        rows.append(sc.draw(lambda c: c * 0.72))
    im = kit.image(np.concatenate(rows, axis=0), 4)
    im.save(os.path.join(out, "doors.png"))
    print(im.size)


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "doors")
    os.makedirs(out, exist_ok=True)
    sheet(out)
