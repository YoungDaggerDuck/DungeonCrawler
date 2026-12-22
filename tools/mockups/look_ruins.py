# Mock-ups of the ruins of the first caves (22 December 2026; second round, after the owner: "we for sure need to keep the top down and semi 3d ... in
# mind"). Three of them laid by hand, each in a cave the game itself painted and lit as the game lights: a fallen watchtower with a chest, a broken hall
# with a watcher where bone slimes live, and an old courtyard under a fallen giant's head, where someone camped and left the torn map. Every piece stands on
# whole tiles and is seen from the game's own height (view.py, stonework.py, docs/art/view.md). look_stress.py lays a thousand more by rule.
#
#   tools/check.sh --plain StageShots && python3 -I tools/mockups/look_ruins.py [out folder]

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
os.chdir(os.path.dirname(os.path.dirname(HERE)))
sys.path.insert(0, HERE)
from stagecraft import *  # noqa: E402,F403
from stagecraft import Set, flipped, sprite  # noqa: E402
from look_player import LOOKS, figure  # noqa: E402
from slimes import slime  # noqa: E402

FIRELIGHT = (1.18, 0.84, 0.54)


class Site(Set):
    """A cave with a ruin in it: walls as a map of heights (F whole, H two courses, L one), and things set down by the tile."""

    def walls(self, rows, x0, y0, seed, moss=0.25, whole=()):
        self.x0, self.y0 = x0, y0
        self.back = (y0 + 1) * TILE + 1
        self.ruin(Ruin({(x0 + x, y0 + y): {"F": 16, "H": 11, "L": 5}[c] for y, row in enumerate(rows) for x, c in enumerate(row) if c in "FHL"}, OLD, moss, seed, whole={(x0 + a, y0 + b) for a, b in whole}))

    def at(self, sheet, x, y, wide=1, **more):
        """On the tiles from (x, y), the near row of them named."""
        self.put(sheet, self.x0 + x + wide / 2, self.y0 + y + 1 - 1 / 16, **more)

    kept_clear = ()

    def fire(self, x, y, frame=0, reach=8.0, a=1.0):
        s, g = bowl(OLD, FIRE, frame)
        X, Y = self.x0 + x + 0.5, self.y0 + y + 1 - 1 / 16
        self.put(s, X, Y, glow=g, lamp="fires")
        self.lamp("fires", X, Y + 0.45, reach, FIRELIGHT, a, 27)

    def torch(self, x, y, reach=8.0, a=1.0):
        s, g = sprite("torch-0")
        X, Y = self.x0 + x + 0.5, self.y0 + y + 0.8
        self.put(s, X, Y, glow=g, lamp="torches")
        self.lamp("torches", X, Y - 0.2, reach, FIRELIGHT, a, 12)

    def green(self, n, seed, w, d):
        ferns = [sprite("fern-%d" % k)[0] for k in range(3)]
        for k in range(n):
            x, y = int(h(k, seed, 1) * (w + 4)) - 2, int(h(k, seed, 2) * (d + 4)) - 2
            X, Y = self.x0 + x, self.y0 + y
            if (X, Y) in self.solid or (x, y) in self.kept_clear or not (0 <= Y < len(self.map) and 0 <= X < len(self.map[0])) or self.map[Y][X] in "e#": continue
            if k % 5 == 0 and (x < 0 or y < 0 or x > w - 1 or y > d - 1): self.put(ferns[k % 3], X + 0.5, Y + 0.9)
            else: self.put(tuft(k), X + h(k, seed, 3), Y + 0.6 + 0.4 * h(k, seed, 4), shadow=False)

    def shot(self, x, y, facing, turned=False):
        self.ready()
        X, Y = int((self.x0 + x + 0.5) * TILE), int((self.y0 + y + 0.9) * TILE)
        who = figure(LOOKS[1], facing, None, None)
        f = self.frame([(Y, flipped(who) if turned else who, X, Y, (X, Y + 2), None)], lights=[(X, Y - 6, 5.5, FIRELIGHT, 0.5)], ambient=(0.20, 0.20, 0.28))
        return np.clip(f, 0, 255)


def tower():
    p = Site("ruins-1")
    x0, y0 = 7, 4
    floor = {(x, y): 1.0 for x in range(x0 + 1, x0 + 7) for y in range(y0 + 1, y0 + 6)}
    floor.update({(x0 + 3, y): 1.0 - (y - y0 - 6) * 0.1 for y in range(y0 + 6, y0 + 9)})
    floor.update({(x0 + 4, y): 1.0 - (y - y0 - 6) * 0.1 for y in range(y0 + 6, y0 + 9)})
    floor.update({(14, 5): 0.9, (15, 6): 0.6, (14, 6): 0.9, (14, 4): 0.8})
    flags(p.sc.img, p.on_ground(floor), OLD, seed=3, worn=0.34, moss=0.12, fine={(x0 + 3, y0 + 6), (x0 + 4, y0 + 6)}, dark=1.0)
    p.walls(["FFFFFFHL", "F......L", "F.......", "F......L", "F......H", "H......F", "FFF..FFF"], x0, y0, 5, 0.30, whole=[(2, 6), (5, 6)])
    p.put(banner(1), x0 + 4.5, y0 + 0.1, line=p.back, shadow=False)
    p.put(ivy(13, 9, 2), x0 + 2.4, y0 + 0.1, line=p.back, shadow=False)
    p.at(coffer(), 2, 1); p.at(jar(0, 1), 1, 1); p.at(jar(1, 2), 1, 2)
    p.fire(5, 1)
    p.at(pillar(high=13, broken=True, seed=3, moss=0.2, round_=True), 6, 5)
    p.at(blocks(n=4, seed=9), 8, 1); p.at(blocks(n=5, seed=11, moss=0.3), 8, 3); p.at(blocks(n=3, seed=5, moss=0.3), -1, 5)
    p.torch(1, 7.2)
    p.kept_clear = {(1, 7), (1, 8), (4, 8), (3, 8), (4, 7), (3, 7)}
    p.green(26, 4, 8, 7)
    return p.shot(3.5, 4, "back")


def hall():
    p = Site("ruins-2")
    x0, y0 = 6, 3
    floor = {(x, y): 1.0 for x in range(x0 + 1, x0 + 13) for y in range(y0 + 1, y0 + 8)}
    floor.update({(x, y): 1.0 - (y - y0 - 8) * 0.1 for x in range(x0 + 6, x0 + 8) for y in range(y0 + 8, y0 + 11)})
    floor.update({(x0, y0 + 5): 0.9, (x0 - 1, y0 + 5): 0.7, (x0 + 13, y0 + 3): 0.9, (x0 + 14, y0 + 3): 0.6})
    flags(p.sc.img, p.on_ground(floor), OLD, seed=7, worn=0.30, moss=0.10, fine={(x0 + 6, y0 + k) for k in (4, 6, 8)} | {(x0 + 7, y0 + k) for k in (4, 6, 8)}, dark=1.0)
    p.walls(["FFFFFFFFFFFFHL", "F............L", "F.............", "F.............", "H............L", ".............H", "L............F", "H............F", "FFFFF....FFFFF"], x0, y0, 11, 0.24)
    p.put(gateway(seed=2, moss=0.2), x0 + 7, y0 + 9 - 1 / 16, line=(y0 + 9) * TILE + 1, on=(x0 + 7, y0 + 9.2))
    p.solid |= {(x0 + 5, y0 + 8), (x0 + 8, y0 + 8)}
    for k, x in enumerate((3.5, 10.5)): p.put(banner(k + 3), x0 + x, y0 + 0.1, line=p.back, shadow=False)
    p.at(watcher(moss=0.12), 6, 2, 2)
    p.fire(4, 1); p.fire(9, 1, 1)
    for k, (x, y, kind) in enumerate([(2, 3, 1), (11, 3, 1), (2, 6, 0), (11, 6, 1)]):
        p.at(pillar(high=36, moss=0.10 + 0.08 * (k % 2), seed=k, carved_=True) if kind else pillar(high=20, broken=True, seed=k + 2, moss=0.2, carved_=True), x, y)
        p.solid.add((x0 + x, y0 + y))
    p.at(fallen_pillar(moss=0.2, seed=2), 3, 6, 2)
    p.at(blocks(n=5, seed=6, moss=0.25), 0, 5); p.at(blocks(n=5, seed=8), 13, 2); p.at(blocks(n=4, seed=4), 14, 4); p.at(blocks(n=3, seed=15), 5, 5)
    p.at(coffer(), 12, 1)
    p.at(jar(0, 1), 1, 1); p.at(jar(1, 2), 1, 2); p.at(jar(2, 3), 2, 1)
    p.at(slime("bone", mood="calm", facing="side"), 4, 4); p.at(slime("bone", mood="angry", w=18, high=11), 9, 5)
    p.torch(3, 9.4)
    p.kept_clear = {(x, y) for x in range(2, 9) for y in range(9, 12)}
    p.green(30, 9, 14, 9)
    return p.shot(6.5, 5.4, "back")


def court():
    p = Site("ruins-3")
    x0, y0 = 6, 3
    floor = {(x, y): 0.70 for x in range(x0 + 1, x0 + 11) for y in range(y0 + 1, y0 + 8)}
    floor.update({(x, y): 1.0 for x in range(x0 + 4, x0 + 8) for y in range(y0 + 3, y0 + 8)})
    floor.update({(x, y): 1.0 - (y - y0 - 8) * 0.12 for x in range(x0 + 5, x0 + 7) for y in range(y0 + 8, y0 + 11)})
    flags(p.sc.img, p.on_ground(floor), OLD, seed=12, worn=0.34, moss=0.24, fine={(x0 + 5, y0 + 7), (x0 + 6, y0 + 7)}, dark=1.0)
    p.walls(["FFHL....LHFF", "F..........F", "F..........H", "H..........L", "L...........", "...........L", "L..........H", "F..........F", "FFFH....FFFF"], x0, y0, 21, 0.32)
    p.put(gateway(seed=4, moss=0.3, broken=True), x0 + 6, y0 + 9 - 1 / 16, line=(y0 + 9) * TILE + 1, on=(x0 + 6, y0 + 9.2))
    p.at(great_head(moss=0.34), 4, 1.7, 3)
    p.at(well(), 7, 5, 2)
    bed, pack, ash = camp()
    p.at(bed, 1, 3, 2); p.at(pack, 1, 1.6)
    p.at(ash, 2, 4.6)
    p.at(torn_map(), 3, 4, shadow=False)
    p.lamp("sign", x0 + 3.5, y0 + 4.6, 1.8, (1.0, 0.86, 0.45), 0.5, 6)
    p.at(jar(0, 5, 0.2), 10, 1); p.at(jar(2, 6, 0.2), 9, 1); p.at(jar(1, 7), 10, 2)
    p.at(pillar(high=26, moss=0.3, seed=5, round_=True), 9, 7); p.at(pillar(high=12, broken=True, moss=0.3, seed=8, round_=True), 2, 7)
    p.at(blocks(n=5, seed=14, moss=0.25), 3, 0); p.at(blocks(n=5, seed=15), 11, 4); p.at(blocks(n=4, seed=17, moss=0.3), 0, 5)
    p.torch(0.9, 5.6); p.torch(10, 4.6); p.torch(2.6, 9.4, 7, 0.8)
    p.green(44, 6, 12, 9)
    return p.shot(4.3, 4.3, "side", True)


PLACES = [("1  The fallen watchtower", tower), ("2  The broken hall", hall), ("3  The courtyard of the fallen giant", court)]

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "places")
    os.makedirs(out, exist_ok=True)
    for i, (name, make) in enumerate(PLACES): image(make(), 4).save(os.path.join(out, f"ruin-{i + 1}.png"))
