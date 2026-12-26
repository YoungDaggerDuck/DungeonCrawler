# The overgrown temple of Mossdeep and the Moss Mother, second round (22 December 2026). The stills; film_temple.py makes the film of the fight.
#
#   temple.png    the temple as one comes upon it: she sleeps in the middle of the ring, a mossy hill and no more
#   mother.png    what she looks like: asleep, waking, up, striking, her mask cracked, bowed with half of it gone, under the moss, and free
#   pieces.png    everything the ruins and the temple are built of, on its tiles, with the player for scale
#
#   tools/check.sh --plain StageShots && python3 -I tools/mockups/look_temple.py [out folder]

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
os.chdir(os.path.dirname(os.path.dirname(HERE)))
sys.path.insert(0, HERE)
from temple_set import *  # noqa: E402,F403
from look_player import LOOKS, figure  # noqa: E402


def asleep():
    p = temple().ready()
    s, g = mother(Pose(**ASLEEP))
    X, Y = int(CX * TILE), int((CY + 0.9) * TILE)
    hero = (320, figure(LOOKS[1], "back", None, None), 288, 320, (288, 323), None)
    return p.frame([(Y, s, X, Y, (X, Y + 3), g), hero], lights=[(X, Y - 8, 7, (0.92, 1.05, 0.72), 0.85), (288, 314, 4.6, (1.18, 0.82, 0.50), 0.4)], over=lambda im: daylight(p, im, CX, CY + 0.6, 84, 0.2))


def poses():
    rest = dict(left=(-46, 24, 0), right=(46, 24, 0))
    said = [("Asleep: a hill", Pose(**ASLEEP)), ("Waking", Pose(rise=.5, eyes="off")), ("Bound by three stones", Pose(grip=1, **rest)), ("Her hand comes down", Pose(left=(-46, 24, 0), right=(50, 34, 52))),
            ("Bowed: her mask in reach", Pose(bow=1, left=(-54, 24, 0), right=(54, 24, 0), grip=1, cuffs=(2, 1), stage=1, eyes="amber")), ("Under the moss", Pose(sink=.95, stage=1, eyes="amber")),
            ("Half the mask gone", Pose(cuffs=(2, 2), stage=2, eyes="amber", **rest)), ("Free", Pose(stage=3, eyes="soft", cuffs=(2, 2), bloom=1, bow=.35, **rest))]
    w, d = 12, 11
    sc = Scene(4 * w, 2 * d)
    sc.img[:] = JADE[1] * 0.6
    flags(sc.img, {(x, y): 1.0 for x in range(4 * w) for y in range(2 * d)}, JADE, seed=5, worn=0.0, moss=0.0, dark=0.50)
    for k, (_, q) in enumerate(said):
        x, y = (k % 4 + 0.5) * w * TILE, (k // 4 + 0.70) * d * TILE
        if q.sink > 0:
            yy, xx = np.mgrid[0:sc.h, 0:sc.w]
            r = np.hypot((xx - x) / 74, (yy - y + 4) / 46) + field(xx, yy, 5, 3) * 0.3
            m = r < 1.05
            sc.img[m] = np.array(MOSS)[np.clip(1.2 + field(xx, yy, 6, 51) * 2.2, 0, 3).astype(int)][m] * 0.8
            r2 = np.hypot(xx - x, (yy - y + 4) / 0.85)
            for a, c in ((17, 1.3), (20, 0.62), (27, 1.2), (30, 0.7)): sc.img[np.abs(r2 - a) < 1.2] *= c
        s, g = mother(q, (290, 240), (145, 160))
        sc.add(s, int(x), int(y), int(y)); sc.add(g, int(x), int(y), int(y), order=1, shadow=False)
    sc.add(figure(LOOKS[1], "back", None, None), int(2.02 * w * TILE), int(0.80 * d * TILE), int(0.80 * d * TILE))
    im = image(sc.draw(lambda c: c * 0.7), 3)
    for k, (name, _) in enumerate(said): words(im, int((k % 4 + 0.5) * w * TILE * 3), int((k // 4 + 0.965) * d * TILE * 3), name, 30, "#fdeea8", anchor="mm")
    return im


def pieces():
    sc = Scene(30, 17)
    ground = np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", "field-earth.png")).convert("RGB")).astype(float)[8 + 7 * 16:8 + 10 * 16, 5 * 16:15 * 16]
    for y in range(0, sc.h, 48):
        for x in range(0, sc.w, 160): sc.img[y:y + 48, x:x + 160] = ground[:min(48, sc.h - y), :min(160, sc.w - x)]
    at = lambda s, x, y: sc.add(s, int(x * TILE), int(y * TILE - 1), int(y * TILE))
    flags(sc.img, {(x, y): 1 for x in range(1, 11) for y in range(12, 16)}, OLD, seed=4, moss=0.12, fine={(2, 13), (3, 13)}, dark=1.0)
    flags(sc.img, {(x, y): 1 for x in range(12, 19) for y in range(12, 16)}, JADE, seed=9, moss=0.24, fine={(13, 13), (14, 13)}, dark=0.92)
    medallion(sc.img, 8.5, 14, 24)
    for k, q in enumerate([pillar(OLD, 36, carved_=True, moss=0.12), pillar(OLD, 20, True, 0.2, 4, carved_=True), pillar(OLD, 26, moss=0.12, round_=True, seed=3), pillar(OLD, 13, True, 0.2, 3, round_=True), pillar(JADE, 40, moss=0.24, seed=2, carved_=True)]): at(q, 1.5 + k * 2, 5)
    at(gateway(moss=0.15), 13, 5); at(gateway(moss=0.3, seed=4, broken=True), 18, 5)
    at(well(), 22.6, 5); at(well(frame=False, seed=5), 25.4, 5); at(fallen_pillar(moss=0.2), 28, 5)
    at(watcher(), 2.5, 10); at(watcher(broken=True, moss=0.2), 5.5, 10); at(watcher(JADE, 0.28, 5), 8.5, 10); at(great_head(moss=0.32), 12.5, 10); at(great_head(JADE, 0.5, 9), 17, 10)
    at(coffer(), 20.5, 10); at(coffer(True), 22.5, 10)
    for k in range(3): at(jar(k, k), 24.5 + k, 10)
    s, g = bowl(OLD, FIRE); at(s, 27.9, 10); at(g, 27.9, 10); s, g = bowl(JADE, TEAL); at(s, 29.1, 10); at(g, 29.1, 10)
    at(offering_bowl(), 21, 15); at(blocks(n=5, seed=2, moss=0.2), 23.5, 15); at(blocks(JADE, 5, 8, 0.3), 25.5, 15); at(thorn(28, 1), 27, 15); at(thorn(28, 2), 28.5, 15)
    at(figure(LOOKS[1], "front", None, None), 20.8, 5); at(figure(LOOKS[1], "side", None, None), 5.5, 14.4)
    return image(sc.draw(lambda c: c * 0.72), 4)


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "places")
    os.makedirs(out, exist_ok=True)
    image(asleep(), 3).save(os.path.join(out, "temple.png"))
    poses().save(os.path.join(out, "mother.png"))
    pieces().save(os.path.join(out, "pieces.png"))
