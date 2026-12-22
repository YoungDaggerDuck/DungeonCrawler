# The fences, walls and floors of look_fences.py and look_house.py standing in our meadow (22 December 2026), for the owner
# to judge them where they will be seen: a farmstead of the wooden kinds, a keep of the stone ones, by day and by
# torchlight, at the game's own scale with the player beside them.
#
#   python3 -I tools/mockups/look_build_scenes.py [out folder]

import os
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
sys.path.insert(0, HERE)
import kit  # noqa: E402
from kit import TILE, h  # noqa: E402
import look_fences as lf  # noqa: E402
import look_grass4 as g4  # noqa: E402
import look_house as lh  # noqa: E402

ART = os.path.join(REPO, "src", "Game.Client", "Art")
TW, TH = 30, 17


def grass(tw, th, seed):
    g4.TW, g4.TH, g4.W, g4.H = tw, th, tw * TILE, th * TILE
    v = dict(light=g4.LIGHT_TONES, dark=g4.DARK_TONES, scale=5, cut=1.05, designs=4, pebbles=False)
    return g4.ground(v, seed)


def shade(c):
    """Shade on grass leans to green, on wood and stone to violet."""
    green = (c[:, 1] > c[:, 0] * 0.98)[:, None]
    return np.where(green, c * np.array([0.60, 0.66, 0.62]), c * np.array([0.62, 0.55, 0.62]))


class Stage:
    def __init__(self, seed):
        self.sc = kit.Scene(TW, TH)
        self.sc.img[:] = grass(TW, TH, seed)
        self.floors = []
        self.walls = set()
        self.torches = []
        self.fences = []
        fol, tre = os.path.join(ART, "ObjectArt.Foliage.g.cs"), os.path.join(ART, "ObjectArt.Trees.g.cs")
        self.art = {k: kit.drawn(fol, t) for k, t in dict(sun="FlowersTable", star="WhiteFlowersTable", pink="PinkFlowersTable", violet="VioletFlowersTable",
                                                           peach="PeachFlowersTable", rock="BoulderTable", pebble="PebblesTable", tall="TallGrassTable").items()}
        self.art["tree"], self.art["birch"] = kit.drawn(tre, "BroadleafDesignsTable"), kit.drawn(tre, "BirchDesignsTable")

    def house(self, kind, walls, floor, tiles):
        name, paint, wood = lh.FLOORS[floor]
        walls = set(walls)
        self.walls |= walls
        lh.lay_floor(self.sc.img, paint, wood, set(tiles) - walls, walls)
        for (x, y) in walls:
            self.sc.add(lh.paint_wall(lh.WALLS[kind], walls, x, y), x * TILE, y * TILE, y * TILE + 16)

    def fence(self, kind, tiles):
        self.fences.append((kind, set(tiles)))

    def put(self, what, tx, ty, which=0):
        s = self.art[what][which % len(self.art[what])]
        x, y = int((tx + 0.5) * TILE), int(ty * TILE + 12)
        if what in ("tree", "birch"):
            s.space = [(-3, 4, -3, 1, 0, 14), (-16, 17, -10, 4, 18, 26)]
        elif what == "rock":
            s.space = []
        self.sc.add(s, x, y, y, 1)

    def player(self, tx, ty, facing="Front"):
        s = kit.player(os.path.join(ART, "FigureArt.cs"), facing)
        x, y = int((tx + 0.5) * TILE), int(ty * TILE + 12)
        self.sc.add(s, x, y, y, 2)

    def torch(self, tx, ty):
        x, y = int((tx + 0.5) * TILE), int(ty * TILE + 11)
        self.sc.add(kit.torch(), x, y, y, 1)
        self.torches.append((x, y - 6))

    def draw(self):
        for kind, tiles in self.fences:
            others = set().union(*[t for k, t in self.fences if k is not kind], self.walls) - tiles
            lf.lay(self.sc, kind, tiles, others)
        return self.sc.draw(shade)


def line(x0, y0, x1, y1):
    if y0 == y1:
        return [(x, y0) for x in range(min(x0, x1), max(x0, x1) + 1)]
    return [(x0, y) for y in range(min(y0, y1), max(y0, y1) + 1)]


def room(x0, y0, x1, y1, doors=()):
    return [t for t in set(line(x0, y0, x1, y0) + line(x0, y1, x1, y1) + line(x0, y0, x0, y1) + line(x1, y0, x1, y1)) if t not in doors]


def rect(x0, y0, x1, y1):
    return [(x, y) for x in range(x0, x1 + 1) for y in range(y0, y1 + 1)]


def farmstead():
    st = Stage(14)
    # the house: stone and timber, two rooms, honey boards, a step out of the door
    walls = room(16, 2, 26, 8, doors=[(20, 8)]) + [(22, 3), (22, 4), (22, 7)]
    st.house(2, walls, 0, rect(17, 3, 25, 7) + [(20, 8), (20, 9)])
    # its front garden, picket
    st.fence(lf.picket, line(16, 12, 19, 12) + line(21, 12, 26, 12) + line(16, 9, 16, 12) + line(26, 9, 26, 12))
    for i, (x, y) in enumerate([(17, 10), (18, 10), (17, 11), (18, 11), (22, 10), (23, 10), (24, 10), (25, 10), (22, 11), (23, 11), (24, 11), (25, 11)]):
        st.put(["star", "sun", "pink", "sun", "violet", "violet", "peach", "star", "pink", "sun", "violet", "peach"][i], x, y, i)
    # the paddock, split rail
    st.fence(lf.split_rail, [t for t in room(2, 2, 12, 8) if t not in ((7, 8), (8, 8))])
    st.put("tree", 4, 5), st.put("rock", 10, 4, 3), st.put("tall", 9, 6), st.put("tall", 8, 6, 1), st.put("star", 6, 4), st.put("pebble", 6, 7, 1)
    # a fold of wattle, and the ranch crosses along the lane
    st.fence(lf.wattle, [t for t in room(2, 11, 7, 15) if t != (5, 11)])
    st.put("tall", 4, 13, 2), st.put("tall", 3, 13), st.put("pebble", 5, 14, 0)
    st.fence(lf.ranch, line(10, 15, 27, 15) + [(10, 14), (10, 13), (27, 14)])
    st.put("birch", 13, 12), st.put("tree", 28, 13), st.put("star", 11, 11, 2), st.put("sun", 14, 13, 1)
    st.player(20, 13), st.player(7, 6, "Side")
    st.torch(19, 9), st.torch(21, 9), st.torch(18, 4), st.torch(24, 4), st.torch(9, 11), st.torch(3, 9)
    return st


def keep():
    st = Stage(33)
    # the keep: castle stone, herringbone and dark boards
    walls = room(11, 1, 20, 6, doors=[(15, 6), (16, 6)]) + [(11, 0), (12, 1)]
    walls = [t for t in walls if t != (11, 0)]
    st.house(0, walls, 2, rect(12, 2, 19, 5) + [(15, 6), (16, 6), (15, 7), (16, 7)])
    # its ward, the battlement
    st.fence(lf.battlement, [t for t in room(6, 4, 25, 11) if t not in ((15, 11), (16, 11)) and not (11 <= t[0] <= 20 and t[1] == 4)])
    # a garden within iron, a terrace wall
    st.fence(lf.railing, [t for t in room(0, 6, 4, 11) if t != (2, 11)])
    st.put("violet", 1, 8), st.put("violet", 3, 9, 1), st.put("star", 1, 10, 2), st.put("star", 3, 7, 3), st.put("pink", 2, 9)
    st.fence(lf.courtyard, line(18, 14, 28, 14) + [(28, 13), (18, 15), (18, 16)])
    st.fence(lf.drystone, line(1, 14, 12, 14) + [(6, 15), (6, 16)])
    st.fence(lf.split_rail, line(13, 14, 17, 14))
    st.put("tree", 3, 3), st.put("tree", 28, 4), st.put("birch", 28, 10), st.put("rock", 9, 9, 0), st.put("pebble", 22, 7, 2), st.put("tall", 9, 13), st.put("tall", 2, 16, 1)
    st.put("sun", 21, 12), st.put("sun", 22, 13, 1), st.put("star", 9, 16), st.put("rock", 25, 16, 4), st.put("pink", 8, 6), st.put("pink", 23, 6, 1)
    st.player(15, 9), st.player(17, 4, "Side")
    st.torch(14, 7), st.torch(17, 7), st.torch(13, 3), st.torch(18, 3), st.torch(14, 12), st.torch(17, 12), st.torch(3, 13), st.torch(23, 13), st.torch(8, 7), st.torch(23, 9)
    return st


def main(out):
    os.makedirs(out, exist_ok=True)
    for name, make in (("farmstead", farmstead), ("keep", keep)):
        st = make()
        img = st.draw()
        kit.image(img, 4).save(os.path.join(out, name + ".png"))
        kit.image(kit.by_torchlight(img, st.torches), 4).save(os.path.join(out, name + "-torchlight.png"))
        print(name, img.shape)


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "build-scenes"))
