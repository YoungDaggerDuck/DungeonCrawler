# The three fences the owner chose (22 December 2026, 12:58: "I love braided, white, and the one with x's - but there is a
# see-through line from the vertical artwork for the x one - remove that. Also, for the fences, please compare to regular
# world walls/block etc. to make sure the top-down angle is similarly high"), drawn again at the height of the game's view.
#
# Measured on the game's own blocks (build/shots/walls/blocks-1x.png, BuildKitShots): a block a tile wide shows eight
# pixels of its top over sixteen of its face. The first fences stood seventeen to twenty-two pixels up, as high as a wall
# and higher, with hardly a top to them, so they looked seen from the side. Here a fence is twelve or thirteen pixels high, half
# a block (top and face), its posts sixteen, and everything that has a top shows it: a rail's upper side, a post's cap at half its breadth
# as a block's is, the rim of the wattle. The ranch's boards running north are one solid plank from above.
#
# These are the shapes the game's painter follows (ObjectArt.Fences.cs).
#
#   python3 -I tools/mockups/look_fences2.py [out folder]          writes angle.png and fences-again.png

import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
sys.path.insert(0, HERE)
import kit  # noqa: E402
from kit import TILE, h, hexc  # noqa: E402
import look_fences as lf  # noqa: E402
from look_fences import CHALK, E, HAZEL, N, OAK, S, W  # noqa: E402

FOOT = 12


# ---- 2: boards with crosses

RAIL_TOP = "56655565555655565556655565555655"     # a board's upper side, in the light
PLANK = [                                         # the top board from above, running away: solid, a line of grain down it
    "354431", "354431", "354421", "355431", "355431", "354431", "344431", "322221",
    "355431", "354431", "354431", "354421", "355431", "354431", "344431", "354431",
]


def ranch(mask, odd=0, plain=False, span=(1, 1), wood=OAK, post=True):
    s = lf.sheet()

    def away(y0, y1):
        for y in range(y0, y1):
            for i, ch in enumerate(PLANK[y % 16]):
                s.put(5 + i, y, wood[int(ch)])
        s.fill(5, 11, y0 + 8, y1 + 8, 6, 9), s.fill(6, 9, y0 + 2, y1 + 2, 0, 3)

    def boards(x0, x1, a, b):
        """The boards from x0 to x1 of the tile, on a span from post middle a to post middle b."""
        # a cross to each tile of the span, a batten between two
        n = max(1, (b - a) // 16)
        for k in range(n):
            ca, cb = a + (b - a) * k // n, a + (b - a) * (k + 1) // n
            la, lb = ca + (3 if k == 0 else 1), cb - (3 if k == n - 1 else 1)
            for lit in (False, True):
                for x in range(max(x0, la), min(x1, lb)):
                    f = (x + 0.5 - la) / (lb - la)
                    y = int(np.floor(1.5 + 7.0 * (1 - f if lit else f) + 0.5))
                    s.put(x, y, wood[5 if lit else 4]), s.put(x, y + 1, wood[3 if lit else 2])
        for x in range(x0, x1):
            u = (x + odd * 16) % 32
            for y, t in ((-1, int(RAIL_TOP[u])), (0, 4 if u % 11 else 3), (1, 2)):          # the top board: its upper side, its face
                s.put(x, y, wood[t])
            for y, t in ((9, int(RAIL_TOP[(u + 13) % 32]) - 1), (10, 3), (11, 2)):
                s.put(x, y, wood[t])
        for k in range(1, n):
            m = a + (b - a) * k // n
            for i, t in ((-1, 5), (0, 3), (1, 1)):
                if x0 <= m + i < x1:
                    for y in range(0, 12):
                        s.put(m + i, y, wood[t if y < 11 else 1])
        s.fill(x0, x1, 10, 13, 9, 12), s.fill(x0, x1, 10, 13, 0, 3)

    if plain:
        if mask == N | S:
            away(0, 16)
        else:
            boards(0, 16, 8 - 16 * span[0], 8 + 16 * span[1])
        return s
    if mask & N:
        away(-3, 0)
    if mask & W:
        boards(0, 8, 8 - 16 * span[0], 8)
    if mask & E:
        boards(8, 16, 8, 8 + 16 * span[1])
    if mask & S:
        away(12, 16)
    if not post:
        return s
    # the post: a flat cap board from above, its front edge, the shaft in its shade
    for y in range(1, FOOT + 1):
        for i, ch in enumerate("354432"):
            t = int(ch) - (1 if y in (1, FOOT) else 0)
            s.put(5 + i, y, wood[max(1, t)])
    for y in (4, 5, 7, 8):
        s.put(7, y, wood[3])
    s.tones(4, -3, [".555555.", "56666664", "45555543", "22222222"], wood)
    s.fill(5, 11, 7, 13, 0, 14)
    if mask & (E | W):                    # the bolts that hold the boards
        for y in (2, 9):
            s.put(6, y, wood[6]), s.put(6, y + 1, wood[1])
    return s


# ---- 3: white pickets

def picket(mask, odd=0, plain=False, wood=CHALK, post=True):
    s = lf.sheet()
    # running away: the boards from above and behind, each tip a small roof, the next one's board under it
    EDGE = [".56.", "3665", "3554", "3443", "2332"]

    def away(y0, y1):
        for y in range(y0, y1):
            row = EDGE[[0, 1, 2, 3, 4, 0, 1, 2, 3, 4, 0, 1, 2, 3, 3, 4][y % 16]]
            for i, ch in enumerate(row):
                s.put(6 + i, y, wood[1] if ch == "." else wood[int(ch)])
        s.fill(6, 10, y0 + 8, y1 + 8, 0, 9)

    def boards(x0, x1):
        for x in range(x0, x1):                                       # the rails behind, their upper sides lit
            for y, t in ((5, 4), (6, 2), (9, 3), (10, 1)):
                s.put(x, y, wood[t])
        for p in lf.PICKETS:
            x = p - odd * 16
            for i in range(4):
                if not x0 <= x + i < x1:
                    continue
                for y in range(1, FOOT + 1):
                    if y == 1:
                        t = [None, 6, 5, None][i]
                    elif y == 2:
                        t = [6, 6, 5, 4][i]
                    else:
                        t = [5, 4, 4, 3][i]
                        if y == 3:
                            t = [6, 5, 5, 3][i]
                        if y == FOOT:
                            t -= 2
                        elif y == FOOT - 1:
                            t -= 1
                    if t is not None:
                        s.put(x + i, y, wood[t])
            for y in (6, 9):
                if x0 <= x + 1 < x1:
                    s.put(x + 1, y, wood[2])
        s.fill(x0, x1, 10, 13, 0, 10)

    if plain:
        away(0, 16) if mask == N | S else boards(0, 16)
        return s
    if mask & N:
        away(-3, 0)
    if mask & W:
        boards(0, 8)
    if mask & E:
        boards(8, 16)
    if mask & S:
        away(12, 16)
    if not post:
        return s
    for y in range(1, FOOT + 1):
        for i, ch in enumerate("354432"):
            t = int(ch) - (2 if y == FOOT else 1 if y in (1, FOOT - 1) else 0)
            s.put(5 + i, y, wood[max(1, t)])
    # a low pyramid seen from above: its four sides, the near one in half shade
    s.tones(4, -4, ["...65...", "..6654..", ".665543.", "55544432", ".222211."], wood)
    s.fill(5, 11, 7, 13, 0, 14)
    return s


# ---- 4: wattle

def wattle(mask, odd=0, plain=False, wood=HAZEL, stake=OAK, post=True):
    s = lf.sheet()
    LIT = {0: (3, 2, 1), 1: (4, 3, 2), 2: (5, 4, 2), 3: (6, 5, 3), 4: (6, 5, 3), 5: (5, 4, 2), 6: (4, 3, 2), 7: (3, 2, 1)}

    def woven(x0, x1):
        for x in range(x0, x1):                               # its rim from above: the last withy, wound over the stakes
            u = (x + 2) % 8
            s.put(x, 2, wood[[4, 5, 5, 6, 5, 5, 4, 3][u]]), s.put(x, 3, wood[[3, 4, 4, 5, 4, 4, 3, 2][u]])
        for k in range(3):
            for x in range(x0, x1):
                u = (x + 8 * (k % 2)) % 16
                tones = LIT[u] if u < 8 else (2, 2, 1) if u in (11, 12) else (3, 2, 1)
                for j in range(3):
                    s.put(x, 4 + k * 3 + j, wood[tones[j]])
        for cx in (3, 11):
            for i, t in enumerate((5, 3)):
                if x0 <= cx + i < x1:
                    for y in range(-1, FOOT + 1):
                        k = (y - 4) // 3
                        if y < 3 or (y > 3 and not (cx == 3) == (k % 2 == 0)):
                            s.put(cx + i, y, stake[6 if y == -1 else t])
        s.fill(x0, x1, 9, 13, 0, 10)

    RIM = ["244431", "355542", "244431", "123321"]

    def away(y0, y1):
        for y in range(y0, y1):
            for i, ch in enumerate(RIM[y % 4]):
                s.put(5 + i, y, wood[int(ch)])
            if y % 8 in (2, 3, 4):
                a, b = {2: (6, 5), 3: (5, 4), 4: (3, 2)}[y % 8]
                s.put(7, y, stake[a]), s.put(8, y, stake[b])
        s.fill(5, 11, y0 + 8, y1 + 8, 0, 9)

    if plain:
        away(0, 16) if mask == N | S else woven(0, 16)
        return s
    if mask & N:
        away(-3, 0)
    if mask & W:
        woven(0, 8)
    if mask & E:
        woven(8, 16)
    if mask & S:
        away(12, 16)
    if not post:
        return s
    for y in range(0, FOOT + 1):
        for i, ch in enumerate("254321"):
            t = int(ch) - (1 if y >= FOOT - 1 and ch != "1" else 0)
            s.put(5 + i, y, stake[t])
    s.tones(5, -3, [".2552.", "256652", "264565", ".2552.", ".2222."], stake)
    for y in (3, 8):                                          # a withy wound round it
        s.tones(5, y, ["456543", "233321"], wood)
    s.fill(5, 11, 8, 13, 0, 12)
    return s


ranch.long = picket.long = wattle.long = False
KINDS = {"Ranch cross": ranch, "Picket": picket, "Wattle": wattle}


def lay(scene, kind, tiles, joins=()):
    """As look_fences.lay: a fence joins its own kind, other fences and walls; the ranch has a post every other tile."""
    tiles, every = set(tiles), set(tiles) | set(joins)

    def bare(x, y):
        m = lf.sides(every, x, y)
        if m not in (E | W, N | S) or m != lf.sides(tiles, x, y):
            return False
        if kind is ranch:
            return (x if m == E | W else y) % (2 if m == E | W else 3) != 0
        return True
    for (x, y) in tiles:
        m = lf.sides(every, x, y)
        extra = {}
        if kind is ranch:
            reach = lambda dx: next((k for k in range(1, 5) if (x + dx * k, y) not in tiles or not bare(x + dx * k, y)), 1)
            extra["span"] = (reach(-1), reach(1))
        scene.add(kind(m, x % 2, bare(x, y), **extra), x * TILE, y * TILE, y * TILE + FOOT)


def yard(kind, back, tw=12, th=8):
    sc = kit.Scene(tw, th)
    sc.img[:] = back
    t = [(x, 1) for x in range(1, 9)] + [(1, y) for y in range(1, 7)] + [(8, y) for y in range(1, 7)] + [(x, 6) for x in range(1, 4)] + [(6, 6), (7, 6), (5, 1), (5, 2), (5, 3), (10, 2), (10, 5), (11, 5)]
    lay(sc, kind, t)
    return sc.draw(lambda c: c * 0.72)


def angle(out):
    """The game's own blocks, and beside them the first fences and these, and the house walls."""
    import look_house as lh
    game = np.asarray(Image.open(os.path.join(REPO, "build", "shots", "walls", "blocks-1x.png")).convert("RGB")).astype(float)[8:]
    sc = kit.Scene(20, 14)
    sc.img[:112] = game[:112, :320]
    sc.img[112:] = game[96:112][np.arange(112) % 16][:, :320]
    old, new = (lf.ranch, lf.picket, lf.wattle), (ranch, picket, wattle)
    for k in range(3):
        lf.lay(sc, old[k], [(1 + k * 4, 8), (2 + k * 4, 8), (3 + k * 4, 8)])
        lay(sc, new[k], [(1 + k * 4, 10), (2 + k * 4, 10), (3 + k * 4, 10)])
        lay(sc, new[k], [(1 + k * 4, 12)])
    for k, kind in enumerate((lh.WALLS[0], lh.WALLS[2])):
        w = {(14 + k * 3, 8), (14 + k * 3, 10), (15 + k * 3, 10), (14 + k * 3, 11), (14 + k * 3, 12)}
        for (x, y) in w:
            sc.add(lh.paint_wall(kind, w, x, y), x * TILE, y * TILE, y * TILE + 16)
    p = kit.player(os.path.join(REPO, "src", "Game.Client", "Art", "FigureArt.cs"))
    sc.add(p, 12 * TILE + 8, 13 * TILE + 8, 13 * TILE + 8, 2)
    kit.image(sc.draw(lambda c: c * np.array([0.60, 0.66, 0.62])), 5).save(os.path.join(out, "angle.png"))


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "fences2")
    os.makedirs(out, exist_ok=True)
    back = hexc("#86b13e")
    ims = [kit.image(yard(k, back), 6) for k in KINDS.values()]
    page = Image.new("RGB", (ims[0].width, sum(i.height + 10 for i in ims)))
    y = 0
    for im in ims:
        page.paste(im, (0, y))
        y += im.height + 10
    page.save(os.path.join(out, "fences-again.png"))
    angle(out)
