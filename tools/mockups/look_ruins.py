# Mock-ups of the ruins of the first caves (22 December 2026, the owner: "let's discuss world structures such as temples, ruins ..." and "I agree
# to 1, 2, 3": the ruins and the overgrown temple first, a boss that can be called again, a torn map in the ruins that points to the temple).
#
# Three of them, each in a cave the game painted, lit as the game lights: a fallen watchtower with a chest, a broken hall with a
# hooded watcher where bone slimes live, and an old courtyard where someone camped and left the map. None is a room of its own: a
# ruin has gaps to walk through on every side.
#
#   tools/check.sh --plain StageShots && python3 -I tools/mockups/look_ruins.py [out folder]

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
os.chdir(os.path.dirname(os.path.dirname(HERE)))
sys.path.insert(0, HERE)
from places import *  # noqa: E402,F403
from look_player import LOOKS, figure  # noqa: E402
from slimes import slime  # noqa: E402


def hero(p, x, y, facing="front"):
    p.put(figure(LOOKS[1], facing, None, None), x, y, order=2)
    p.light(x, y, 5.0, WARM, 0.7)


def wall(rows, x0, y0):
    """Heights written as a map: F full, H two courses, L one, . none."""
    return {(x0 + x, y0 + y): {"F": 16, "H": 11, "L": 5}[c] for y, row in enumerate(rows) for x, c in enumerate(row) if c in "FHL"}


def tower():
    p = Place("ruins-1")
    rows = ["FFFFFHL.",
            "F......L",
            "F......H",
            "F......F",
            "H......F",
            "L......F",
            "LL...HFF"]
    x0, y0 = 7, 3
    floor = {(x, y): 1.0 for x in range(x0 + 1, x0 + 7) for y in range(y0 + 1, y0 + 6)}
    floor.update({(x, y): 0.8 for (x, y) in [(9, 9), (10, 9), (11, 9), (13, 3), (14, 4), (10, 10), (11, 10)]})
    floor.update({(x, y): 0.4 for (x, y) in [(9, 10), (12, 10), (10, 11)]})
    slabs(p.sc.img, floor, OLD, seed=3, keep=0.90)
    p.ruin(Ruin(wall(rows, x0, y0), seed=5, moss=0.30))
    p.put(banner(1), x0 + 3, y0, line=(y0 + 1) * TILE + 1, shadow=False)
    p.put(ivy(13, 9, 2), x0 + 1.4, y0, line=(y0 + 1) * TILE + 1, shadow=False)
    p.put(chest(), x0 + 1.7, y0 + 1.95)
    p.put(pot(0), x0 + 5.5, y0 + 5.7)
    p.put(pot(1), x0 + 6.3, y0 + 5.9)
    p.put(rubble(n=6, seed=2, moss=0.2), x0 + 7, y0 + 0.8)
    p.put(rubble(n=4, seed=9), x0 + 8.4, y0 + 1.6)
    p.put(rubble(n=3, seed=5, moss=0.3), x0 - 0.9, y0 + 6.4)
    p.put(rubble(n=3, seed=12), x0 + 3.2, y0 + 7.6)
    p.put(column(broken=True, high=13, seed=4, moss=0.2), x0 + 5.6, y0 + 2.6)
    for k, (x, y) in enumerate([(8.2, 8.6), (13.6, 5.6), (6.3, 6.8), (15.7, 7.2), (9.3, 11.2), (16.6, 5)]): p.put(tuft(k), x, y, shadow=False)
    p.fire(x0 + 4.1, y0 + 2.0, low=True, reach=6.2, strength=0.95)
    p.torch(x0 + 1.9, y0 + 7.9, 8.0)
    hero(p, x0 + 3.6, y0 + 5.2, "back")
    return p


def hall():
    p = Place("ruins-2")
    rows = ["HFFFFFFFFFFFHL",
            "F............L",
            "F.............",
            "H............L",
            ".............H",
            "L............F",
            "H............F",
            "FFHL.....LHFFF"]
    x0, y0 = 6, 3
    floor = {(x, y): 1.0 for x in range(x0 + 1, x0 + 13) for y in range(y0 + 1, y0 + 7)}
    floor.update({(x, y): 0.85 for x in range(x0 + 4, x0 + 9) for y in (y0 + 7, y0 + 8)})
    floor.update({(x, y): 0.5 for (x, y) in [(5, 7), (6, 7), (9, 12), (11, 12), (13, 12)]})
    slabs(p.sc.img, floor, OLD, seed=7, keep=0.88)
    p.ruin(Ruin(wall(rows, x0, y0), seed=11, moss=0.26))
    top = (y0 + 1) * TILE + 1
    for k, x in enumerate((3.0, 10.0)): p.put(banner(k + 3), x0 + x + 0.5, y0, line=top, shadow=False)
    p.put(ivy(12, 9, 5), x0 + 8.4, y0, line=top, shadow=False)
    p.put(warden(moss=0.12), x0 + 6.75, y0 + 2.2)
    for k, (x, y, kind) in enumerate([(2.6, 3.0, "whole"), (10.9, 3.0, "whole"), (2.6, 6.2, "stump"), (10.9, 6.2, "whole"), (5.2, 6.2, "stump"), (8.3, 6.2, "none")]):
        if kind == "whole": p.put(column(seed=k, moss=0.22 if k % 2 else 0.08), x0 + x, y0 + y)
        elif kind == "stump": p.put(column(broken=True, high=[12, 19][k % 2], seed=k + 2, moss=0.15), x0 + x, y0 + y)
    p.put(fallen(long=30, seed=1, moss=0.2), x0 + 8.3, y0 + 4.9)
    p.put(rubble(n=4, seed=3), x0 + 9.9, y0 + 5.3)
    p.put(rubble(n=5, seed=6, moss=0.25), x0 + 0.4, y0 + 4.7)
    p.put(rubble(n=5, seed=8), x0 + 13.4, y0 + 2.7)
    p.put(chest(), x0 + 12.1, y0 + 1.95)
    for k, (x, y) in enumerate([(1.5, 2.0), (2.2, 1.8), (1.4, 2.7)]): p.put(pot(k, k), x0 + x, y0 + y)
    for k, (x, y) in enumerate([(5.6, 7.2), (19.6, 5.6), (4.8, 9.2), (21, 8), (11.4, 12.6), (16.2, 8.2), (12.3, 6.8)]): p.put(tuft(k), x, y, shadow=False)
    p.fire(x0 + 5.1, y0 + 2.1, reach=6.8)
    p.fire(x0 + 8.4, y0 + 2.1, reach=6.8, frame=1)
    p.put(slime("bone", mood="calm", facing="side"), x0 + 4.0, y0 + 4.6)
    p.put(slime("bone", mood="angry", w=18, high=11), x0 + 6.4, y0 + 5.6)
    p.torch(x0 + 3.5, y0 + 8.6, 7.0)
    hero(p, x0 + 6.6, y0 + 8.1, "back")
    return p


def court():
    p = Place("ruins-3")
    rows = ["FHL..LHFFH",
            "F........L",
            "H.........",
            "L........L",
            ".........H",
            "L........F",
            "H........F",
            "FHL....LHF"]
    x0, y0 = 7, 3
    floor = {(x, y): 0.62 for x in range(x0 + 1, x0 + 9) for y in range(y0 + 1, y0 + 7)}
    floor.update({(x, y): 1.0 for x in range(x0 + 3, x0 + 7) for y in range(y0 + 2, y0 + 10)})
    slabs(p.sc.img, floor, OLD, seed=12, keep=0.92)
    p.ruin(Ruin(wall(rows, x0, y0), seed=21, moss=0.34))
    p.put(arch(moss=0.26), x0 + 5.0, y0 + 7.95, line=(y0 + 8) * TILE + 1)
    p.put(well(), x0 + 5.0, y0 + 4.4)
    bed, pack, ash = camp()
    p.put(bed, x0 + 2.3, y0 + 2.0)
    p.put(pack, x0 + 1.45, y0 + 2.9)
    p.put(ash, x0 + 2.6, y0 + 3.4)
    p.put(torn_map(), x0 + 3.4, y0 + 2.6, shadow=False)
    p.halos.append(((x0 + 3.4) * TILE, (y0 + 2.6) * TILE - 5, 15, (1.0, 0.86, 0.45)))
    p.put(ivy(13, 10, 8), x0 + 7.6, y0, line=(y0 + 1) * TILE + 1, shadow=False)
    for k, (x, y) in enumerate([(7.2, 1.9), (7.9, 1.8), (8.4, 2.4)]): p.put(pot(k, k), x0 + x, y0 + y)
    p.put(rubble(n=5, seed=14, moss=0.25), x0 + 3.4, y0 + 0.9)
    p.put(rubble(n=4, seed=15), x0 + 9.5, y0 + 2.9)
    p.put(rubble(n=4, seed=17, moss=0.3), x0 + 0.3, y0 + 4.8)
    p.put(column(broken=True, high=15, seed=8, moss=0.3), x0 + 1.7, y0 + 6.3)
    for k in range(16):
        x, y = x0 + 1 + h(k, 1, 91) * 8, y0 + 1.4 + h(k, 2, 91) * 7.4
        p.put(tuft(k), x, y, shadow=False)
    p.torch(x0 + 1.5, y0 + 4.6, 7.5)
    p.torch(x0 + 8.3, y0 + 6.3, 7.5)
    p.light(x0 + 5, y0 + 9.4, 5.0, WARM, 0.55)
    hero(p, x0 + 4.2, y0 + 3.2, "side")
    return p


PLACES = [("1  The fallen watchtower", tower), ("2  The broken hall", hall), ("3  The old courtyard", court)]

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "ruins")
    os.makedirs(out, exist_ok=True)
    wide, bar = 24 * TILE * 4, 64
    pics = [(name, image(make().draw(), 4)) for name, make in PLACES]
    sheet = Image.new("RGB", (wide, sum(im.height + bar for _, im in pics)), "#15121e")
    y = 0
    for i, (name, im) in enumerate(pics):
        im.save(os.path.join(out, f"ruin-{i + 1}.png"))
        words(sheet, 20, y + 10, name, 36)
        sheet.paste(im.crop(((im.width - wide) // 2, 0, (im.width + wide) // 2, im.height)), (0, y + bar))
        y += im.height + bar
    sheet.save(os.path.join(out, "three-ruins.png"))
    print(sheet.size)
