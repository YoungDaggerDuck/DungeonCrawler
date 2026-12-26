# Mock-ups of the top of the stone-and-timber wall (22 December 2026, the owner: "go back to our thicker and thinner - just our old
# version! And refine top texture of the wooden one - don't like that too much!"). The wall's shape is decision 0111's: eight of top where
# it runs across the screen, sixteen where it runs down. What was wrong with its top is that it was made of planks four pixels wide with
# broken grain, which reads as noise. The new ones are made of few, large pieces.
#
#   python3 -I tools/mockups/look_walls4.py [out folder]

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
os.chdir(REPO)
sys.path.insert(0, HERE)
import kit  # noqa: E402
from kit import TILE, h, hexc, words  # noqa: E402
import look_house as lh  # noqa: E402
import look_doors as ld  # noqa: E402
from look_player import LOOKS, figure  # noqa: E402

KIND = lh.WALLS[2]
T, ST = KIND.timber, KIND.stone


def streak(u, lane, every=22, long=9):
    """True where a long line of grain lies: one in most stretches of a lane, never two side by side."""
    k = u // every
    at = int(h(k, lane, 61) * (every - long))
    return h(k, lane, 62) < 0.7 and at <= u - k * every < at + long + int(h(k, lane, 63) * 4)


# Each painter is asked for a pixel by: how far across the beam it lies (b, 0 on the side the light comes from), how wide the piece is, which
# beam of the wall it is in, whether it runs across the screen, and how far along (u). It gives a tone of the oak, or a colour.

def boards(b, wide, which, across, u):
    """Short boards laid across the wall, five pixels to a board."""
    k, v = u // 6, u % 6
    x = b if across else b + which * 8
    last = 7 if across else 15
    light = 1 if h(k, 7, 71) > 0.62 else 0
    if across and b == last: return 6
    if v == 5: return 1
    if x == 0: return 5
    if not across and x == last: return 2
    return (5 if v == 0 else 3) + (light if v else 0)


def plain(b, wide, which, across, u):
    """One plain beam, lit along its edge and otherwise almost flat."""
    x = b if across else b + which * 8
    last = 7 if across else 15
    if across and b == last: return 6
    if x == 0: return 5
    if x == last: return 2
    if x == 1: return 4
    if x == last - 1: return 2 if across else 3
    lane = x if across else x
    return 2 if lane in ((4,) if across else (5, 10)) and streak(u, lane, 30, 12) else 3


def framed(b, wide, which, across, u):
    """Field stones seen between two rails of oak: the wall as it is made."""
    x = b if across else b + which * 8
    last = 7 if across else 15
    if across and b == last: return 6
    if x == 0: return 5
    if x == 1: return 3
    if x == last: return 2
    if x == last - 1: return 4
    inner = last - 3
    y = x - 2
    if inner <= 5:
        k, v = u // 7, u % 7
        t = 4 if h(k, 1, 81) > 0.6 else 3
        return ST[1] if v == 6 or (y == inner - 1 and v in (0, 5)) else ST[t + (1 if y == 0 and v < 4 else 0)]
    row = 0 if y < 6 else 1
    uu = u + row * 4
    k, v = uu // 8, uu % 8
    yy = y - row * 6
    t = 4 if h(k, row, 82) > 0.6 else 3
    return ST[1] if v == 7 or yy == 5 else ST[t + (1 if v == 0 or yy == 0 else 0)] if (v, yy) not in ((0, 0), (6, 0), (0, 4), (6, 4)) else ST[2]


def laid(x, y, n, e, so, w, sw, se, X, Y, grain):
    """
    Whole beams laid as a carpenter lays them (B, the one built into the game: TerrainPainter.Built.cs). A beam across the wall lies over the two
    that run down, whose ends it covers; where a wall goes on down past one that comes in from its side, its own two run on. A dark
    seam between two beams, and where two meet end to end a joint with a peg either side.
    """
    filled = (w and sw) or (e and se)
    over = (e or w or not n) and not (n and so and not (e and w) and not filled)      # a beam across lies in its far half
    across = over if y < 8 else filled
    if across:
        b, joint = y % 8, (X + x + (y // 8) * 24) % 48
        if y == 7 and not so: return 6                                                # the lip over the face
        if x == 0 and not w: return 5
        if x == 15 and not e: return 2
        if joint == 0: return 1
        if b in (3, 4) and joint in (4, 5, 43, 44): return 6 if (b, joint) in ((3, 4), (3, 43)) else 1 if (b, joint) in ((4, 5), (4, 44)) else 3
        if b == 7: return 1
        return [5, 4, 3, 3, 3, 3, 2][b] - (1 if grain and b == 5 and streak(X + x, 5 + Y, 48, 14) else 0)
    b, which = x % 8, x // 8
    joint = (Y + y + which * 24) % 48
    if y == 7 and not so: return 6
    if y == 8 and over: return 2                                                      # in the shade of the beam over it
    if b == 7: return 1 if which == 0 else 2
    if joint == 0: return 1
    if b in (3, 4) and joint in (4, 5, 43, 44): return 6 if (b, joint) in ((3, 4), (3, 43)) else 1 if (b, joint) in ((4, 5), (4, 44)) else 3
    return [5, 4, 3, 3, 3, 3, 3][b] - (1 if grain and b == 5 and streak(Y + y, X + x, 48, 14) else 0)


def wall(tiles, tx, ty, paint, doors):
    """The game's wall with its top painted by `paint`; the old top if none."""
    s = lh.paint_wall(KIND, tiles, tx, ty)
    if paint is None: return s
    has = lambda x, y: (x, y) in tiles
    n, e, so, w = has(tx, ty - 1), has(tx + 1, ty), has(tx, ty + 1), has(tx - 1, ty)
    ne, nw, se, sw = has(tx + 1, ty - 1), has(tx - 1, ty - 1), has(tx + 1, ty + 1), has(tx - 1, ty + 1)
    X, Y = tx * TILE, ty * TILE
    rows = 16 if so else 8
    for y in range(rows):
        for x in range(TILE):
            if paint in ("beams", "grain"):
                s.put(x, y - 8, T[laid(x, y, n, e, so, w, sw, se, X, Y, paint == "grain")])
                continue
            # The way the piece here runs is the way of the edge it is nearest to; at an inner corner the two meet along the diagonal.
            best = (99, True, 0)
            def near(d, across, b):
                nonlocal best
                if d < best[0]: best = (d, across, b)
            if not so and (e or w or not n): across, b, which = True, y, 0
            elif not so: across, b, which = False, x % 8, x // 8       # the near end of a run down: its beams run on to the lip
            else:
                if not n: near(y, True, y)
                if not w: near(x, False, x)
                if not e: near(15 - x, False, x)
                if n and w and not nw: near(max(y, x), y > x, y if y > x else x)
                if n and e and not ne: near(max(y, 15 - x), y > 15 - x, y if y > 15 - x else x)
                if w and not sw: near(max(7 - y if y < 8 else 0, x), (7 - y) > x, y if (7 - y) > x else x)
                if e and not se: near(max(7 - y if y < 8 else 0, 15 - x), (7 - y) > 15 - x, y if (7 - y) > 15 - x else x)
                _, across, at = best
                b, which = at % 8, at // 8
            c = paint(b, 8, which, across, X + x if across else Y + y)
            if so and across and b == 7 and c == 6: c = 2
            if not so and y == 7: c = 6                               # the lip over the face
            s.put(x, y - 8, T[c] if isinstance(c, int) else c)
    return s


WAYS = [(None, "Before"), ("grain", "A  Beams with grain"), ("beams", "B  Plain beams, pegged"), (plain, "C  One plain beam"), (boards, "D  Short boards"), (framed, "E  Stones in a frame")]


def house(paint):
    sc = kit.Scene(10, 9)
    sc.img[:] = hexc("#b77a58")
    tiles = {(x, y) for x in range(1, 9) for y in (1, 7)} | {(x, y) for x in (1, 8) for y in range(1, 8)} | {(5, y) for y in range(2, 5)} | {(6, 4), (7, 4)}
    doors = [(3, 7)]
    tiles -= set(doors)
    _, fl, wood = lh.FLOORS[0]
    lh.lay_floor(sc.img, fl, wood, {(x, y) for x in range(2, 8) for y in range(2, 7)} | set(doors), tiles)
    for (x, y) in tiles: sc.add(wall(tiles, x, y, paint, doors), x * TILE, y * TILE, y * TILE + 16)
    for (x, y) in doors: sc.add(ld.front(ld.DOORS[0], False), x * TILE, y * TILE, y * TILE + 16, order=1, shadow=False)
    sc.add(figure(LOOKS[1], "front", None, None), int(3.6 * TILE), int(5.3 * TILE), int(5.3 * TILE), order=2, shadow=False)
    for (x, y) in [(2, 2), (7, 2)]: sc.add(kit.torch(), x * TILE, y * TILE, y * TILE + 16, order=1, shadow=False)
    return sc.draw(lambda c: c * 0.72)


if __name__ == "__main__":
    from PIL import Image
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "walls4")
    os.makedirs(out, exist_ok=True)
    k, head = 4, 44
    w, high = 10 * TILE * k, 9 * TILE * k + head
    sheet = Image.new("RGB", (2 * w, 3 * high), "#15121e")
    for i, (paint, name) in enumerate(WAYS):
        x, y = i % 2 * w, i // 2 * high
        sheet.paste(kit.image(house(paint), k), (x, y + head))
        words(sheet, x + 14, y + 7, name, 26)
    sheet.save(os.path.join(out, "tops.png"))
    print(sheet.size)
