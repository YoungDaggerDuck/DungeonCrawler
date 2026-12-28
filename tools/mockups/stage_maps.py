# Writes the maps of the places of milestone 20 to stages/*.layers (docs/art/view.md, "How it is done in a mock-up"): the ground, a blank line, what stands, and on what its floor lies.
# A cave's edge is a field, so it wanders as the game's own do; what is built is laid over it by the tile.
#
#   python3 -I tools/mockups/stage_maps.py [name ...]     then   tools/check.sh --plain StageShots

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import field  # noqa: E402
from kit import h  # noqa: E402

HERE = os.path.dirname(os.path.abspath(__file__))


class Map:
    def __init__(self, w, high, rock="e", floor="."):
        self.w, self.h, self.rock, self.floor = w, high, rock, floor
        self.g = [[rock] * w for _ in range(high)]
        self.t = [["."] * w for _ in range(high)]

    def cave(self, cx, cy, rx, ry, seed=0, rough=0.55, size=5.0, letter=None):
        for y in range(1, self.h - 1):
            for x in range(1, self.w - 1):
                n = float(field(np.array(x + 40.0 + seed * 17), np.array(y + 40.0 + seed * 7), size, seed)) - 0.5
                if ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2 < 1 + n * 2 * rough: self.g[y][x] = letter or self.floor
        return self

    def box(self, x0, y0, x1, y1, letter):
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1): self.g[y][x] = letter
        return self

    def room(self, x0, y0, x1, y1):
        """A floor from (x0, y0) to (x1, y1), and walls round it where there is no floor yet."""
        for y in range(y0 - 1, y1 + 2):
            for x in range(x0 - 1, x1 + 2):
                inside = x0 <= x <= x1 and y0 <= y <= y1
                if inside: self.g[y][x] = "x"
                elif self.g[y][x] != "x": self.g[y][x] = "w"
        return self

    def smooth(self, times=2):
        """Rock a tile thin, or a bay a tile wide, reads as a slip: a tile goes the way of most round it."""
        for _ in range(times):
            old = [r[:] for r in self.g]
            for y in range(1, self.h - 1):
                for x in range(1, self.w - 1):
                    if old[y][x] not in (self.rock, self.floor): continue
                    n = sum(old[y + j][x + i] == self.rock for i in (-1, 0, 1) for j in (-1, 0, 1) if i or j)
                    self.g[y][x] = self.rock if n >= 5 else self.floor if n <= 3 else old[y][x]
        return self

    def put(self, letter, *places):
        for x, y in places: self.t[y][x] = letter
        return self

    def strew(self, letters, share, seed, on=None, clear=()):
        for y in range(self.h):
            for x in range(self.w):
                if self.g[y][x] in (on or self.floor) and self.t[y][x] == "." and h(x, y, seed) < share and all(np.hypot(x - a, y - b) > r for a, b, r in clear):
                    self.t[y][x] = letters[int(h(x, y, seed + 1) * len(letters))]
        return self

    def write(self, name, under):
        with open(os.path.join(HERE, "stages", name + ".layers"), "w") as f:
            f.write("\n".join("".join(r) for r in self.g) + "\n\n" + "\n".join("".join(r) for r in self.t) + "\nunder " + under + "\n")


def keepers():
    """The keepers' house: a round hall with the wayfinder in its floor, a garden to the west, a room of the sun to the east that has come down, and to the north the water court."""
    m = Map(47, 37)
    m.cave(23, 20, 21.5, 15.5, 3, 0.34)
    m.cave(23, 31, 9, 5.5, 5, 0.3)
    m.smooth(3)
    m.room(18, 14, 28, 22).room(6, 14, 13, 21).room(33, 14, 40, 21).room(17, 4, 29, 10)
    for (x, y) in ((18, 14), (28, 14), (18, 22), (28, 22)): m.g[y][x] = "w"
    m.box(14, 17, 17, 19, "x").box(29, 17, 32, 19, "x").box(22, 11, 24, 13, "x")
    m.box(14, 16, 17, 16, "w").box(14, 20, 17, 20, "w").box(29, 16, 32, 16, "w").box(29, 20, 32, 20, "w").box(21, 11, 21, 13, "w").box(25, 11, 25, 13, "w")
    m.box(22, 23, 24, 23, "x")                                                          # the door
    for y in range(24, 33):
        for x in range(22, 25): m.g[y][x] = "x" if h(x, y, 5) > (y - 24) * 0.085 else "."
    # what has come down: the sun room's far corner, a stretch of the garden's wall, the hall by the door
    for (x, y) in ((41, 17), (41, 18), (41, 19), (41, 20), (41, 21), (41, 22), (40, 22), (39, 22), (38, 22), (37, 22), (5, 13), (6, 13), (5, 14), (5, 15), (19, 23), (20, 23)):
        if m.g[y][x] == "w": m.g[y][x] = "v"
    # beds of the garden and drifts of sand are laid by the mock-up
    m.strew("4435", 0.05, 9)
    m.write("keepers", ".")


def disc(m, cx, cy, rx, ry, letter, seed=0, rough=0.0, size=4.0, on=None):
    for y in range(1, m.h - 1):
        for x in range(1, m.w - 1):
            n = (float(field(np.array(x + 90.0 + seed * 13), np.array(y + 30.0 + seed * 5), size, seed + 40)) - 0.5) * 2 * rough
            if ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2 < 1 + n and (on is None or m.g[y][x] in on): m.g[y][x] = letter
    return m


def starwell():
    """A round cavern and a sheet of water in it, wide and shallow, so black and so still that the lights of its roof lie in it."""
    m = Map(46, 34, "#", ",").cave(23, 16, 19, 13, 2, 0.22).cave(23, 28, 5, 5, 4, 0.2).smooth(3)
    disc(m, 23, 15.4, 14.6, 9.0, "~", 3, 0.16, on=",")
    m.strew("4o4", 0.05, 3)
    m.write("starwell", ",")


def grove():
    m = Map(48, 36, "k", "j").cave(24, 16, 20, 14, 7, 0.18).cave(24, 31, 4, 5, 2, 0.2).smooth(3)
    disc(m, 24, 16, 17.6, 11.6, "^", 5, 0.12, on="j")
    disc(m, 17, 20, 4, 2.6, "*", 6, 0.3, on="^"); disc(m, 33, 12, 4.4, 2.4, "*", 8, 0.3, on="^")
    disc(m, 24, 14.6, 5.4, 3.2, "&", 9, 0.12, on="^*")
    for k, a in enumerate(np.linspace(0, 2 * np.pi, 15, endpoint=False)):
        r = 0.86 + 0.10 * (h(k, 1, 8) - 0.5)
        x, y = int(round(24 + 15.4 * r * np.cos(a + 0.2))), int(round(16.6 + 10.2 * r * np.sin(a + 0.2)))
        if m.g[y][x] in "^*" and not (21 < x < 27 and y > 20): m.t[y][x] = "B" if k % 3 != 1 else "T"
    for (x, y) in ((14, 13), (33, 17), (17, 9), (31, 22)):
        if m.t[y][x] == "." and m.g[y][x] in "^*": m.t[y][x] = "B"
    m.strew("wwswo", 0.045, 12, on="^", clear=((24, 14.6, 6.4), (24, 22, 2)))
    m.write("grove", "^")


def hollow():
    """Loam with the cave's own grass over most of it, in patches as the game lays them, thicker with plants toward its walls."""
    m = Map(48, 34, "k", "j").cave(24, 16, 20, 12.5, 11, 0.22).cave(24, 28, 4.5, 5, 2, 0.2).smooth(3)
    for y in range(m.h):
        for x in range(m.w):
            n = float(field(np.array(x + 10.0), np.array(y * 1.25 + 20.0), 4.2, 34)) * 0.7 + 0.3 * float(field(np.array(x + 70.0), np.array(y + 5.0), 2.4, 35))
            if m.g[y][x] == "j" and n + 0.12 * (np.hypot(x - 24, (y - 16) * 1.4) > 9) - 0.10 * (y > 25) > 0.47: m.g[y][x] = '"'
    for _ in range(3):                                                              # a patch a tile thin is a slip
        old = [r[:] for r in m.g]
        for y in range(1, m.h - 1):
            for x in range(1, m.w - 1):
                if old[y][x] not in 'j"': continue
                near = [old[y + j][x + i] for i in (-1, 0, 1) for j in (-1, 0, 1) if i or j]
                if near.count(old[y][x]) < 4 and near.count("k") < 4: m.g[y][x] = "j" if old[y][x] == '"' else '"'
    seen = set()
    for y in range(m.h):                                                              # and one of a few tiles reads as a mark somebody made
        for x in range(m.w):
            if m.g[y][x] != "j" or (x, y) in seen: continue
            lot, todo = [], [(x, y)]; seen.add((x, y))
            while todo:
                a, b = todo.pop(); lot.append((a, b))
                for c, d in ((a + 1, b), (a - 1, b), (a, b + 1), (a, b - 1)):
                    if m.g[d][c] == "j" and (c, d) not in seen: seen.add((c, d)); todo.append((c, d))
            if len(lot) < 10:
                for a, b in lot: m.g[b][a] = '"'
    m.strew("f1f2F3g5", 0.17, 15, on='"', clear=((24, 16, 7.5), (24, 24, 3)))
    m.strew("345", 0.05, 16, clear=((24, 16, 7.5), (24, 24, 3)))
    m.write("hollow", "j")


def ember():
    m = Map(46, 32, "b", "h").cave(23, 15, 19.5, 12, 13, 0.2).cave(8, 24, 6, 5, 2, 0.2).smooth(3)
    disc(m, 24, 14, 15.0, 9.4, "x", 14, 0.16, 6.0, on="h")
    m.box(27, 10, 33, 12, "h").box(28, 9, 32, 13, "h")
    m.strew("4", 0.05, 4)
    m.write("ember", "h")


def casting():
    """An ordinary cave of earth, for showing what a spell does in one."""
    m = Map(44, 30, "e", ".").cave(22, 14.5, 18.5, 11.5, 15, 0.26).smooth(3)
    m.strew("435", 0.05, 21, clear=((21, 15, 7.5), (16.4, 15.6, 5), (29.6, 13.4, 6)))
    m.write("casting", ".")


def jungle():
    """A green way between two walls of trees, with a brook beside it. The trees themselves are the owner's jungle tree, which the mock-up stands there."""
    m = Map(46, 30, "k", "^").cave(23, 15, 21, 12.5, 9, 0.16).smooth(3)
    way = lambda x: 17.5 - 4.6 * np.sin((x - 5) / 36 * np.pi * 1.6)
    for y in range(m.h):
        for x in range(m.w):
            if m.g[y][x] != "^": continue
            d = abs(y - way(x))
            if d < 1.25: m.g[y][x] = "Z"
            elif float(field(np.array(x + 3.0), np.array(y * 1.2 + 8.0), 4.0, 12)) > 0.48: m.g[y][x] = "*"
            b = y - way(x) - 5.0 - 0.8 * np.sin(x * 0.5)
            if abs(b) < 1.3 and 7 < x < 39: m.g[y][x] = "&"
    m.strew("111f12", 0.15, 31, on="*", clear=())
    m.strew("pbv1o", 0.035, 33, on="^", clear=())
    for y in range(m.h):
        for x in range(m.w):
            if m.t[y][x] != "." and any(m.g[min(m.h - 1, max(0, y + j))][min(m.w - 1, max(0, x + i))] in "Z&" for i in (-1, 0, 1) for j in (0, 1)): m.t[y][x] = "."
    m.write("jungle", "^")


def beach():
    """Sand under an opening in the roof, and a warm water that comes up to it: rock round all of it, so that nobody sees it from outside."""
    m = Map(48, 31, "%", "-").cave(24, 14.5, 21.5, 12.5, 11, 0.15).smooth(3)
    for y in range(m.h):
        for x in range(m.w):
            if m.g[y][x] == "-" and y > 19.4 + 2.2 * np.sin(x / 6.5 + 0.6) - 0.10 * (x - 24): m.g[y][x] = "="
    m.put("P", (10, 8), (13, 6), (37, 7), (40, 10), (8, 13))
    m.write("beach", "-")


def snow():
    """A hollow of stone the snow comes down into, with a pond in it that has frozen."""
    m = Map(46, 31, "#", ",").cave(23, 15, 20.5, 12.5, 8, 0.18).smooth(3)
    m.strew("4", 0.006, 5, clear=((23, 15, 8),))
    m.write("snow", ",")


def spring():
    """A cave of loam and moss with a round basin in the middle, which is laid by the mock-up."""
    m = Map(44, 29, "k", "j").cave(22, 14, 18.5, 11.5, 13, 0.2).smooth(3)
    for y in range(m.h):
        for x in range(m.w):
            if m.g[y][x] == "j" and np.hypot((x - 22) / 1.45, y - 14) > 7.2 and float(field(np.array(x + 11.0), np.array(y + 5.0), 3.6, 17)) > 0.44: m.g[y][x] = '"'
    m.strew("f13", 0.13, 41, on='"', clear=((22, 14, 7.5),)); m.strew("4g", 0.03, 43, clear=((22, 14, 9),))
    m.write("spring", "j")


def forest():
    """Grass under the sky and nothing else, the lighter and the darker: the forest path is laid on them by the pixel (forest.py), not by the tile."""
    for name, g in (("forest", "^"), ("forest-dark", "*")):
        m = Map(58, 36, g, g); m.put("L", (17, 21), (43, 13)).put("l", (18, 21), (44, 13)).put("u", (24, 14), (47, 22)); m.write(name, "^")


def cove():
    """The hidden beach, its second round: a bay under an opening in the roof, rock to the north and down both sides; from the sand's end on it is sea, which the mock-up lays (cove.py)."""
    m = Map(60, 38, "e", "-")
    for y in range(m.h):
        for x in range(m.w):
            n = lambda a, k: float(field(np.array(x + 20.0), np.array(y + 20.0), a, k)) - 0.5
            top = 6.0 + 2.6 * np.cos((x - 30) / 30 * np.pi) * -1 + 7 * n(7.0, 4); left, right = 4.5 + 3.0 * np.sin(y / 5.0) + 6 * n(6.0, 5), 55.5 + 2.2 * np.sin(y / 4.0 + 2) + 6 * n(6.0, 6)
            if y > max(3, top) and left < x < right: m.g[y][x] = "-"
    m.smooth(3)
    rock = lambda x, y: any(m.g[min(m.h - 1, max(0, y + j))][min(m.w - 1, max(0, x + i))] == "e" for i in range(-3, 4) for j in range(-3, 3))
    for y in range(m.h):
        for x in range(m.w):
            if m.g[y][x] == "-" and y < 17 and rock(x, y) and float(field(np.array(x + 3.0), np.array(y + 9.0), 4.2, 21)) > 0.46: m.g[y][x] = "^"
    m.put("P", (12, 12), (16, 10), (46, 11), (49, 14), (42, 9))
    m.strew("16f", 0.16, 9, on="^")
    m.write("cove", "-")


def oasis():
    """An oasis of the cinderways, livelier (23 December, after the owner's two pictures): sand to its rock, whose edge wanders; its water is laid by the mock-up (oasis.py)."""
    m = Map(52, 36, "e", "-").cave(26, 18.5, 22, 14, 21, 0.24, 6.0).smooth(3)
    rock = lambda x, y: any(m.g[min(m.h - 1, max(0, y + j))][min(m.w - 1, max(0, x + i))] == "e" for i in range(-2, 3) for j in range(-2, 3))
    for y in range(m.h):
        for x in range(m.w):
            if m.g[y][x] == "-" and rock(x, y) and float(field(np.array(x + 3.0), np.array(y + 9.0), 4.2, 33)) > 0.52: m.g[y][x] = "^"
    m.put("o", (26, 6)); m.write("oasis", "-")


def blush():
    """The Blushgrove, twice as large as its first round (blushgrove.py): mossrock round it, and grass to its rock, with a bay to the west where the tea house stands; the trees, the paths, the water, the house and all else are laid by the mock-up."""
    m = Map(80, 56, "k", "^").cave(40, 27.5, 35.5, 23.4, 31, 0.12, 9.0).cave(40, 52, 5, 6, 2, 0.15).cave(12.5, 20, 9.4, 9.0, 6, 0.10, 7.0).smooth(3)
    m.strew("wpwpwwv", 0.022, 14, on="^", clear=((40, 27, 7),)); m.write("blush", "^")


def coast():
    """The island's edge, where the green country comes down to the sea (the plan's step 1): an open valley with a way worn down it and a bay of sand across its mouth; rock to the west with a cave's mouth on the sand;
    and to the east rock that stands in the sea, with a cleft through it to a pocket of sand nobody sees from the land. From the sand's end on it is sea, which the mock-up lays (coast.py)."""
    m = Map(84, 66, "e", "^")
    n = lambda x, y, a, k: float(field(np.array(x + 20.0), np.array(y + 20.0), a, k)) - 0.5
    shore = lambda x: 31.0 + 1.8 * np.sin(x / 9.0 + 0.6) + 1.0 * np.sin(x / 3.7 + 2) - 2.6 * np.exp(-((x - 40) / 13.0) ** 2)
    for y in range(m.h):
        for x in range(m.w):
            west = 19.0 + 3.0 * np.sin(y / 6.0) + 9 * n(x, y, 7.0, 4) - max(0, y - 22) * 0.8                     # the western rock, which draws back toward the water
            east = 63.0 + 2.4 * np.sin(y / 5.0 + 1) + 9 * n(x, y, 7.0, 5) + max(0, 14 - y) * 0.5                  # the eastern rock, which goes on down into the sea
            north = 2.5 + 7 * n(x, y, 8.0, 6)
            rock = x < west or (x > east and y < 40 + 5 * n(x, y, 6.0, 8)) or (y < north and abs(x - 44.5) > 2.6)   # a pass through the rock to the north: the way comes down it
            m.g[y][x] = "e" if rock else "^"
    m.smooth(3)
    for y in range(m.h):
        for x in range(m.w):
            if m.g[y][x] != "^": continue
            s_ = shore(x); wide = 3.0 + 4.6 * np.exp(-((x - 41) / 12.0) ** 2) + 3 * n(x, y, 5.0, 9)                # the beach: broad across the valley's mouth, a strip under the rock
            if y > s_ - wide: m.g[y][x] = "-"
    # the pocket of sand in the eastern rock, and the cleft the sea comes in by; stacks off the rock's corner
    disc(m, 73.5, 30.5, 5.2, 3.6, "-", 3, 0.25, 3.0, on="e")
    for y in range(32, 46):
        for x in range(71, 75):
            if abs(x - (72.6 + 0.8 * np.sin(y / 2.2))) < 1.4: m.g[y][x] = "-"
    # darker grass in round drifts, and a way worn down the valley two tiles wide; sand and grass run into each other where they meet
    for k, (x, y, rx, ry) in enumerate(((27, 9, 5.0, 3.2), (30, 17, 6.5, 3.0), (24, 23, 4.0, 3.0), (53, 9, 5.5, 3.4), (56, 17, 4.6, 4.0), (50, 22, 3.6, 2.4), (35, 5, 3.4, 2.0), (60, 6, 3.0, 2.4))):
        disc(m, x, y, rx, ry, "*", 20 + k, 0.35, 3.0, on="^")
    for _ in range(3):                                                              # a drift reads as one: no tile of it sticks out alone
        old = [r[:] for r in m.g]
        for y in range(1, m.h - 1):
            for x in range(1, m.w - 1):
                if old[y][x] not in "^*": continue
                near = [old[y + j][x + i] for i in (-1, 0, 1) for j in (-1, 0, 1) if i or j]
                if near.count(old[y][x]) < 4 and near.count("e") < 3: m.g[y][x] = "*" if old[y][x] == "^" else "^"
    way = lambda y: 41.0 + 4.6 * np.sin(y / 8.5 + 0.9) + 1.2 * np.sin(y / 3.4)
    for y in range(m.h):
        for x in range(m.w):
            if m.g[y][x] in "^*" and abs(x + 0.5 - way(y)) < 1.25 + 0.35 * np.sin(y / 2.1): m.g[y][x] = "Z"
    grassy = lambda x, y: 0 <= x < m.w and 0 <= y < m.h and m.g[y][x] in "^*"
    sandy = lambda x, y: 0 <= x < m.w and 0 <= y < m.h and m.g[y][x] == "-"
    for k, (x, y, rx, ry) in enumerate(((31, 23.5, 3.2, 1.8), (22, 27.5, 3.0, 1.6), (51, 24.5, 3.4, 2.2), (57, 27.6, 2.6, 1.5), (44, 21.8, 1.8, 1.2), (26, 25.0, 2.2, 1.4), (16.5, 29.2, 2.4, 1.3))):
        disc(m, x, y, rx, ry, "^", 40 + k, 0.30, 2.6, on="-")
    for k, (x, y, rx, ry) in enumerate(((36.5, 21.6, 2.4, 1.5), (47.5, 22.4, 2.2, 1.4), (54.5, 25.6, 1.8, 1.2))):
        disc(m, x, y, rx, ry, "-", 50 + k, 0.30, 2.6, on="^*")
    for _ in range(3):                                                              # a patch a tile thin is a slip
        old = [r[:] for r in m.g]
        for y in range(1, m.h - 1):
            for x in range(1, m.w - 1):
                if old[y][x] not in "-^": continue
                near = [old[y + j][x + i] for i in (-1, 0, 1) for j in (-1, 0, 1) if i or j]
                if near.count(old[y][x]) < 3 and near.count("e") < 3: m.g[y][x] = "-" if old[y][x] == "^" else "^"
    # the cave's mouth: a way of loam into the western rock from the sand, lit by what grows in it
    for (x, y) in [(a, b) for a in range(9, 19) for b in range(24, 28)]:
        if abs(y - (25.5 + 1.2 * np.sin(x / 3.0))) < 1.6 and m.g[y][x] == "e": m.g[y][x] = "j"
    for (x, y) in [(a, b) for a in range(5, 12) for b in range(19, 27)]:
        if np.hypot(x - 8, (y - 23) * 1.2) < 3.4 and m.g[y][x] == "e": m.g[y][x] = "j"
    m.put("g", (7, 21), (10, 24), (14, 26), (6, 24))
    # what stands: trees by kinds, each to its side of the valley; palms on the sand; plants in the darker grass; stones lie where they fell
    for (x, y, t) in ((27, 8, "T"), (30, 12, "T"), (25, 15, "T"), (33, 6, "Y"), (29, 19, "T"), (24, 21, "Y"), (50, 7, "B"), (54, 11, "B"), (49, 14, "B"), (56, 17, "B"), (52, 20, "Y"), (47, 4, "B"), (35, 16, "T"), (58, 22, "T"), (22, 11, "T")):
        if grassy(x, y): m.t[y][x] = t
    for (x, y) in ((33, 26), (37, 25), (48, 25), (52, 27), (27, 28), (75, 29)):
        if m.g[y][x] == "-": m.t[y][x] = "P"
    m.strew("1f21f6", 0.10, 31, on="*")
    m.strew("swp1", 0.03, 33, on="^")
    for y in range(m.h):
        for x in range(m.w):
            if m.t[y][x] in "1f26swp" and (abs(x + 0.5 - way(y)) < 2.6 or any(m.t[min(m.h - 1, y + j)][min(m.w - 1, max(0, x + i))] in "TBYP" for i in (-1, 0, 1) for j in (0, 1) if (i, j) != (0, 0))): m.t[y][x] = "."
    m.put("u", (31, 22)).put("L", (42, 30)).put("l", (43, 30))
    m.write("coast", "^")



def border():
    """Where Mossdeep runs into the Cinderways (the plan's step 2): moss and glowcaps at the head of it, ash and basalt at its foot, and some twenty tiles between where each lies strewn in the other (borderland.py)."""
    W, H = 28, 50
    m = Map(W, H, rock="k", floor="j")
    f = lambda x, y, size, seed: float(field(np.array(x + 60.0), np.array(y + 60.0), size, seed)) - 0.5
    for y in range(H):
        for x in range(W):
            # one cave, broad here and narrow there, with islands of rock in it
            a = 1.15 * f(x, y * 0.8, 6.0, 301) * 2 + 0.55 * f(x, y, 3.0, 302) * 2 - 0.30 + 1.6 * max(0.0, abs(x - 13.5 - 2.5 * np.sin(y / 6.5)) - 9.5) / 4.0
            m.g[y][x] = "k" if a > 0 else "j"
    for (cx, cy, r) in ((13, 24, 5.4), (9, 31, 3.6), (17, 17, 3.8), (13, 6, 4.2), (15, 43, 4.6), (12, 37, 3.4), (12, 11, 3.0)):
        for y in range(H):
            for x in range(W):
                if np.hypot(x - cx, (y - cy) * 1.15) < r + 1.6 * f(x, y, 3.0, 305): m.g[y][x] = "j"
    m.smooth(3)
    for y in range(H):
        for x in range(W):
            land = (y - 25.0) / 11.0
            if m.g[y][x] == "k":
                if land + 1.5 * f(x, y, 7.0, 311) * 2 > 0: m.g[y][x] = "b"
            elif land + 1.5 * f(x, y, 4.4, 312) * 2 + 0.8 * f(x, y, 2.2, 313) * 2 > 0: m.g[y][x] = "h"
    # and patches of either far inside the other
    lone = [(17.5, 40.5, 2.7, "j"), (12.2, 44.6, 1.7, "j"), (11.0, 34.6, 1.9, "j"), (10.5, 9.0, 2.3, "h"), (19.5, 8.0, 1.5, "h"), (14.8, 15.4, 1.8, "h")]
    for (cx, cy, r, c) in lone:
        for y in range(H):
            for x in range(W):
                d = np.hypot(x + 0.5 - cx, (y + 0.5 - cy) * 1.1) + 1.7 * f(x, y, 3.0, 315)
                if m.g[y][x] in "jh" and d < r: m.g[y][x] = c
                elif m.g[y][x] in "kb" and d < r + 1.6: m.g[y][x] = "k" if c == "j" else "b"
    near = lambda x, y, letters: any(m.g[min(H - 1, max(0, y + j))][min(W - 1, max(0, x + i))] in letters for i in (-1, 0, 1) for j in (-1, 0, 1))
    for y in range(1, H - 1):
        for x in range(1, W - 1):
            c, by, r1, r2 = m.g[y][x], near(x, y, "kb"), h(x, y, 321), f(x, y, 3.0, 322) + 0.5
            fade = min(1.0, max(0.0, (34 - y) / 20.0)); fade = max(fade, 0.9 * any(q == "j" and np.hypot(x + 0.5 - cx, y + 0.5 - cy) < r + 1 for (cx, cy, r, q) in lone))
            if c == "j":
                if by and r1 < 0.16 * fade and r2 > 0.45: m.t[y][x] = "g"
                elif r2 > 0.56 and r1 < 0.34 * fade: m.t[y][x] = "ff33f"[int(h(x, y, 323) * 5)]
            elif c == "h" and r2 > 0.60 and r1 < 0.30: m.t[y][x] = "4"
    m.write("border", "j")

def hollowed(name, W, H, rooms, letters, things, seed=0, rough=1.5, solid=(), patches=()):
    """A cave of a few rooms run together, for a place of its own (borderland2.py): `rooms` (x, y, how wide, how deep), `letters(x, y)` what the rock and the floor are there, `things(x, y, by the wall?, two numbers)` what stands."""
    m = Map(W, H, rock="k", floor="j"); f = lambda x, y, size, q: float(field(np.array(x + 60.0), np.array(y + 60.0), size, q + seed)) - 0.5
    for y in range(1, H - 1):
        for x in range(1, W - 1):
            if any(np.hypot((x + 0.5 - cx) / rx, (y + 0.5 - cy) / ry) < 1 + rough * f(x, y, 3.4, 501) * 2 / min(rx, ry) for (cx, cy, rx, ry) in rooms): m.g[y][x] = "j"
    m.smooth(3)
    for (x0, y0, x1, y1) in solid: m.box(x0, y0, x1, y1, "k")
    for y in range(H):
        for x in range(W): rock, floor = letters(x + 2.6 * f(x, y, 5.0, 502) * 2, y + 2.6 * f(x, y, 5.0, 503) * 2); m.g[y][x] = rock if m.g[y][x] == "k" else floor
    for (cx, cy, rx, ry) in patches:                                             # darker grass, by the tile
        for y in range(H):
            for x in range(W):
                if m.g[y][x] == '"' and np.hypot((x + 0.5 - cx) / rx, (y + 0.5 - cy) / ry) < 1: m.g[y][x] = "*"
    near = lambda x, y: any(m.g[min(H - 1, max(0, y + j))][min(W - 1, max(0, x + i))] in "kb" for i in (-1, 0, 1) for j in (-1, 0, 1))
    for y in range(1, H - 1):
        for x in range(1, W - 1):
            if m.g[y][x] in "jh":
                c = things(x, y, m.g[y][x], near(x, y), h(x, y, 504 + seed), f(x, y, 3.0, 505) + 0.5, h(x, y, 506 + seed))
                if c: m.t[y][x] = c
    m.write(name, "j")


def lagoon():
    """A warm lagoon where Mossdeep runs into the Cinderways: moss and loam at its head, black sand round the water, ash at its foot."""
    def things(x, y, g, by, r1, r2, r3):
        if g == "j" and by and r1 < 0.13: return "g"
        if g == "j" and r2 > 0.56 and r1 < 0.36: return "ff33f"[int(r3 * 5)]
        if g == "h" and y > 29 and r2 > 0.62 and r1 < 0.10: return "4"
    hollowed("lagoon", 28, 37, ((11, 5, 8.4, 4.0), (6.4, 11, 2.7, 4.2), (20.2, 9.6, 2.6, 4.6), (14, 20.6, 12.4, 8.4), (18.0, 29.5, 3.6, 4.0), (15.5, 33.0, 7.6, 2.8)), lambda x, y: ("k" if y < 21 else "b", "j" if y < 12.5 else "h"), things, 3, solid=((10, 8, 15, 12), (9, 9, 9, 12), (11, 7, 13, 7), (9, 12, 16, 12), (10, 13, 15, 13)))


def silver():
    """A silver meadow: what grew where ash fell on moss long ago. Loam and moss at its head, the meadow with its darker patches, ash at its foot."""
    def things(x, y, g, by, r1, r2, r3):
        if g == "j" and by and r1 < 0.13: return "g"
        if g == "j" and r2 > 0.56 and r1 < 0.36: return "ff33f"[int(r3 * 5)]
        if g == "h" and y > 30 and r2 > 0.60 and r1 < 0.12: return "4"
    def lies(x, y):                                                              # the meadow's edge toward the ash bends in and out, some tiles either way
        return "j" if y < 11.0 else '"' if y < 27.2 + 1.9 * np.sin(x * 0.62 + 1.1) + 1.1 * np.sin(x * 1.31 + 0.4) - 0.16 * abs(x - 14) else "h"
    hollowed("silver", 28, 38, ((17, 5, 9, 4.0), (20.5, 10.5, 3.2, 4.0), (13.5, 20.5, 12.2, 8.8), (8.4, 30, 3.8, 4.0), (13, 34.4, 9.6, 3.0)), lambda x, y: ("k" if y < 24 else "b", lies(x, y)), things, 9)


# The way in through a mass of rock (milestone 25): Mossdeep's cave at the head, then rimstone, then slate, then deeprock. Rows; the pictures of shells.py are thirds of it, so that one goes on where the last ended.
# (The first round had one great hollow to a layer, with something in the middle of each. The owner: "not every room needs a 'treasure' point in middle". So: hollows of all sizes, run together as caves do, and nothing in the middle of them.)
SHELLS = (8.5, 40.0, 72.0)


def shells():
    """A tunnel somebody dug from Mossdeep into the heart of a mass of rock, and the hollows it came upon."""
    W, H = 28, 104; m = Map(W, H, rock="k", floor="j"); f = lambda x, y, size, q: float(field(np.array(x + 60.0), np.array(y + 60.0), size, q)) - 0.5
    rooms = ((12, 2.6, 8.0, 2.6),
             (8.4, 16.6, 7.4, 4.8), (19.0, 24.6, 8.0, 6.0), (6.8, 30.4, 5.0, 3.8), (22.4, 14.4, 3.6, 2.4), (13.0, 22.0, 3.0, 3.0), (12.4, 28.6, 3.0, 2.2),
             (17.8, 47.8, 8.6, 5.0), (8.4, 57.4, 7.4, 6.0), (21.6, 60.2, 5.0, 4.4), (5.6, 46.0, 3.4, 2.4), (13.0, 52.2, 3.0, 2.6), (15.2, 59.4, 3.0, 2.0),
             (9.0, 80.2, 7.8, 5.2), (19.4, 89.8, 7.6, 6.2), (6.6, 94.4, 5.2, 4.4), (22.4, 77.6, 3.8, 2.8), (15.4, 84.6, 3.0, 2.6), (12.0, 93.2, 3.0, 2.0))
    for y in range(1, H - 1):
        for x in range(1, W - 1):
            if any(np.hypot((x + 0.5 - cx) / rx, (y + 0.5 - cy) / ry) < 1 + 2.3 * f(x, y, 3.2, 501) * 2 / min(rx, ry) for (cx, cy, rx, ry) in rooms): m.g[y][x] = "j"
    m.smooth(3)
    for (x0, y0, x1, y1) in ((20, 22, 22, 23), (8, 18, 9, 18), (15, 49, 16, 49), (5, 55, 6, 56), (10, 80, 12, 81), (18, 91, 19, 91)): m.box(x0, y0, x1, y1, "k")                                      # rock that stands in a hollow
    for (x0, y0, x1, y1) in ((9, 3, 10, 13), (18, 29, 19, 44), (8, 62, 9, 76)): m.box(x0, y0, x1, y1, "j")                                                                                         # what was dug: straight, two tiles broad
    for y in range(H):
        for x in range(W):
            deep = y + 3.0 * f(x, y, 5.5, 502) * 2 + 1.6 * f(x, y, 2.4, 503)
            if deep > SHELLS[0]: m.g[y][x] = "%" if m.g[y][x] == "k" else ";"
    near = lambda x, y: any(m.g[min(H - 1, max(0, y + j))][min(W - 1, max(0, x + i))] in "k%" for i in (-1, 0, 1) for j in (-1, 0, 1))
    for y in range(1, H - 1):
        for x in range(1, W - 1):
            if m.g[y][x] == "j" and y < 6 and not (9 <= x <= 10):
                a, b, c = h(x, y, 504), f(x, y, 3.0, 505) + 0.5, h(x, y, 506)
                if near(x, y) and a < 0.16: m.t[y][x] = "g"
                elif b > 0.56 and a < 0.36: m.t[y][x] = "ff33f"[int(c * 5)]
    m.write("shells", "j")


def alone(name, W, H, rooms, solid=(), dug=(), seed=0):
    """One hollow by itself in such a layer, with a passage or two."""
    m = Map(W, H, rock="%", floor=";"); f = lambda x, y, size, q: float(field(np.array(x + 60.0 + 31 * seed), np.array(y + 60.0), size, q)) - 0.5
    for y in range(1, H - 1):
        for x in range(1, W - 1):
            if any(np.hypot((x + 0.5 - cx) / rx, (y + 0.5 - cy) / ry) < 1 + 2.3 * f(x, y, 3.2, 501) * 2 / min(rx, ry) for (cx, cy, rx, ry) in rooms): m.g[y][x] = ";"
    m.smooth(3)
    for (x0, y0, x1, y1) in solid: m.box(x0, y0, x1, y1, "%")
    for (x0, y0, x1, y1) in dug: m.box(x0, y0, x1, y1, ";")
    m.put("R", (W // 2, H // 2)); m.write(name, "j")                                 # (a stage must have something standing in it; the mock-up takes it out)


def stonewood(): alone("stonewood", 28, 24, ((11.0, 9.4, 9.4, 6.2), (19.4, 14.0, 7.2, 6.4), (8.4, 17.0, 5.6, 4.0)), ((15, 8, 16, 8),), ((25, 9, 27, 10), (0, 11, 3, 12)), 1)
def stonegarden(): alone("stonegarden", 28, 24, ((17.4, 9.6, 8.6, 6.2), (8.6, 13.4, 7.0, 6.6), (19.4, 18.0, 5.4, 3.8)), ((11, 10, 12, 11),), ((12, 0, 13, 6), (24, 18, 27, 19)), 5)


def marble():
    """A hall to try wall and floor together in: a wall that goes in and out, a niche, corners of every kind, and rock that stands alone in the light, one tile, two, a block of six."""
    rows = """
%%%%%%%%%%%%%%%%%%%%%%%%%%%%
%%%%%%%%%%%%%%%%%%%%%%%%%%%%
%%%%%%%%%%;;;;;%%%%%%%%%%%%%
%%%%%;;;;;;;;;;;;;%%%%%%%%%%
%%%%;;;;;;;;;;;;;;;;;%%%%%%%
%%%;;;;;;%%;;;;;;;;;;;;;%%%%
%%%;;;;;;%%;;;;;;;;;;;;;;%%%
%%;;;;;;;;;;;;;;;%;;;;;;;%%%
%%;;;;;;;;;;;;;;;;;;;;;;;;%%
%%;;;%;;;;;;;;;;;;;;;;;;;;%%
%%;;;;;;;;;;;;;;;;;%%%;;;;%%
%%%;;;;;;;;;;;;;;;;%%%;;;;%%
%%%;;;;;;;;;%;;;;;;;%;;;;%%%
%%%%;;;;;;;;;;;;;;;;;;;;;%%%
%%%%%;;;;;;;;;;;;;;;;;;%%%%%
%%%%%%%;;;;;;;;;;;;;%%%%%%%%
%%%%%%%%%%%%;;;;%%%%%%%%%%%%
%%%%%%%%%%%%%%%%%%%%%%%%%%%%""".split()
    m = Map(28, 18, rock="%", floor=";")
    for y, row in enumerate(rows):
        for x, c in enumerate(row): m.box(x, y, x, y, c)
    m.put("R", (13, 13)); m.write("marble", "j")


def blocks():
    """A few blocks of rock on their own ground, for somebody to stand before with a pick."""
    m = Map(14, 9, rock="%", floor=";").box(0, 0, 13, 8, ";").box(7, 3, 9, 4, "%"); m.box(10, 4, 10, 4, "%"); m.put("R", (1, 7)); m.write("blocks", "j")


if __name__ == "__main__":
    for name in sys.argv[1:] or ["keepers", "starwell", "grove", "hollow", "ember", "casting", "jungle", "beach", "snow", "spring", "forest", "cove", "oasis", "blush", "coast", "border", "lagoon", "silver", "shells", "stonewood", "stonegarden", "blocks", "marble"]: globals()[name]()
