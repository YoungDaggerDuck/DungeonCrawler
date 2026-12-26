# The temple of the fifth round and the fight in it, as stills for the owner (22 December 2026). sanctuary.py is the temple, waking_stone.py the boss, film_sanctuary.py the
# film the stills of the fight are taken from.
#
#   temple.png      the whole of it by day, the boss asleep
#   west-wing.png   the wing with the basin, near
#   east-wing.png   the wing whose wall came down, near
#   tiles.png       the slabs from whole to gone, the moss from none to much, and every piece that stands
#   moss.png        the fight: the moss over the floor, and the torches that hold it back
#   in-the-dark.png the fight: the floor's blocks shooting up between two signs
#
#   tools/check.sh --plain StageShots && python3 -I tools/mockups/look_sanctuary.py [out folder]

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
os.chdir(os.path.dirname(os.path.dirname(HERE)))
sys.path.insert(0, HERE)
import masonry as M  # noqa: E402
from glade import keeper  # noqa: E402
from kit import image, words  # noqa: E402
from sanctuary import *  # noqa: E402,F403
from sanctuary import HOME, lay_moss, lights, sanctuary  # noqa: E402
from waking_stone import Pose, stone  # noqa: E402

ASLEEP = dict(rise=0, eyes="off", left=(-36, 5, 0), right=(36, 5, 0))


def day(p):
    s, g = stone(Pose(**ASLEEP))
    return p.frame([(HOME[1], s, *HOME, g)], lamps=0.18, paint=lights(p, [0.0] * 24, 0.8))


def near(im, x0, y0, x1, y1, scale=6): return image(im[y0 * 16 - 8:y1 * 16 - 8, x0 * 16:x1 * 16], scale)


def sample(p, k, hurt, grow):
    """Three tiles by three, as broken and as mossy as asked for."""
    n = 48
    yy, xx = np.mgrid[0:n, 0:n]
    X, Y = xx + 480 + k * 96, yy + 480
    T, gone = np.zeros((n, n), np.float32), np.zeros((n, n), bool)
    for ty in range(3):
        for tx in range(3):
            q = (slice(ty * 16, ty * 16 + 16), slice(tx * 16, tx * 16 + 16))
            T[q], gone[q] = slab(16, 16, hurt(tx, ty) if callable(hurt) else hurt, tx * 91 + ty * 1013 + k * 77)
    img = np.asarray(FLOOR, np.float32)[np.clip(np.round(T), 0, 7).astype(int)]
    sunk(img, gone, p.earth[160:160 + n, 480:480 + n], FLOOR, np.ones((n, n), bool))
    if grow > 0:
        class Q: pass
        v = Q(); v.xx, v.yy, v.gone, v.mossy = X, Y, gone, np.ones((n, n), bool)
        lay_moss(img, *moss_floor(v, np.full((n, n), grow, np.float32)))
    return img


def tiles(p):
    """Everything the temple is made of, on one sheet."""
    gap, head, W = 10, 13, 6 * 58 + 10
    H = 3 * head + 2 * (48 + 8) + 84 + 62
    im = np.zeros((H, W, 3), np.float32) + hexc("#221b30")
    slabs = [("whole", 0.0), ("cracked", 0.30), ("in pieces", 0.45), ("a corner gone", 0.58), ("half gone", 0.74), ("nearly gone", 0.93)]
    mosses = [("in the joints", 0.30), ("creeping", 0.36), ("in cushions", 0.48), ("spreading", 0.60), ("thick", 0.76), ("over all", 1.0)]
    for r, (row, name) in enumerate(((slabs, 0), (mosses, 1))):
        for k, (_, a) in enumerate(row):
            y, x = head + r * (48 + 8 + head), gap + k * 58
            im[y:y + 48, x:x + 48] = sample(p, k + r * 7, a if r == 0 else 0.0, 0.0 if r == 0 else a)
    y0 = 2 * (48 + 8 + head) + head
    for y in range(y0, H - 6):
        for x in range(gap, W - gap):
            u, v = x - gap, y - y0
            im[y, x] = FLOOR[int(np.clip(round(slab_tone(u % 16, v % 16, u // 16 + 40, v // 16 + 40, True)), 0, 7))]
    y1 = y0 + 72
    def put(s, x, y):
        if isinstance(s, tuple): s = s[0]
        al = cast(s)
        a0, b0 = y - s.oy, x - s.ox
        v0, u0, v1, u1 = max(0, -a0), max(0, gap - b0), min(al.shape[0], H - 6 - a0), min(al.shape[1], W - gap - b0)
        a = al[v0:v1, u0:u1][..., None]
        im[a0 + v0:a0 + v1, b0 + u0:b0 + u1] = im[a0 + v0:a0 + v1, b0 + u0:b0 + u1] * (1 - a) + SHADE_PLUM * a
        ys, xs = np.nonzero(s.on); im[ys + a0, xs + b0] = s.rgb[ys, xs]
    for s, x in ((M.altar(1.0), 42), (keeper(1.0), 92), (M.pillar(32, 0), 130), (M.pillar(32, 1, 1, 0.6), 162), (M.pillar(22, 2, 5, 0.7, True), 194), (M.pillar(10, 3, 3, 0.7, True, 0.5), 222), (M.post(1.0), 246), (M.jar(1), 266),
                 (M.jar(2), 287), (M.jar(3), 309), (M.jar(4), 330)): put(s, x, y1)
    y2 = y1 + 48
    for s, x in ((M.drum(30, 1), 34), (M.drum(24, 2, 0.8), 74), (M.cap(), 106)): put(s, x, y2)
    put(M.jar(1, moss=0.8), 262, y2); put(M.jar(3, True), 292, y2); put(M.pot_broken("tall", 2), 324, y2)
    for k, x in enumerate(range(134, 246, 20)): put(M.chunk(7 + k % 5, 5 + k % 3, 3 + k % 3, 0.07 + k * 0.11, k, 0.7 if k in (2, 6) else 0), x, y2 - (k % 2) * 4)
    pic = image(im, 5)
    for r, row in enumerate((slabs, mosses)):
        for k, (name, _) in enumerate(row): words(pic, (gap + k * 58 + 24) * 5, (r * (48 + 8 + head) + head // 2 + (0 if r else 1)) * 5, name, 28, "#fdeea8", anchor="mm")
    words(pic, W * 5 // 2, (y0 - head // 2 - 1) * 5, "what stands in it", 28, "#fdeea8", anchor="mm")
    return pic


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "sanctuary")
    os.makedirs(out, exist_ok=True)
    to = lambda n: os.path.join(out, n + ".png")
    p = sanctuary()
    im = day(p)
    image(im, 3).save(to("temple"))
    near(im, 6, 8, 20, 20).save(to("west-wing")); near(im, 21, 8, 36, 20).save(to("east-wing"))
    tiles(p).save(to("tiles"))
    import film_sanctuary as F
    q = F.staged()
    for name, t in (("moss", 28.75), ("in-the-dark", 37.95)): image(F.frame(q, int(t * F.FPS))[0], 4).save(to(name))
