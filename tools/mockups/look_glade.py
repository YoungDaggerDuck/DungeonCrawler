# The simple temple and four simple bosses, for the owner to choose from (22 December 2026, fourth round). glade.py is the temple, simple_bosses.py the four.
#
#   temple.png    the temple by day, among the game's own trees, grass, flowers and rocks: the boss asleep in it, one more statue grown over
#   bosses.png    the four in it, awake, the player before each
#   states.png    each of them asleep, awake, angry with a hand over a tile, under the moss, and free
#   night.png     the same temple in the dark, in the middle of the fight
#   close.png     the back of the hall at twice the size
#
#   tools/check.sh --plain StageShots && python3 -I tools/mockups/look_glade.py [out folder]

import glob
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
os.chdir(os.path.dirname(os.path.dirname(HERE)))
sys.path.insert(0, HERE)
import simple_bosses as B  # noqa: E402
from glade import *  # noqa: E402,F403
from glade import HOME, RING, Glade, signs_lit, temple  # noqa: E402
from kit import image, words  # noqa: E402
from stagecraft import flipped  # noqa: E402
from look_player import LOOKS, figure  # noqa: E402
from simple_bosses import Pose  # noqa: E402

FOUR = [("1  The great keeper", B.great_keeper, "The statue itself wakes. Its lamp is shut, and it is the lamp that drinks light."),
        ("2  The mother slime", B.mother_slime, "The mother of the moss slimes, in a mask of stone."),
        ("3  The old mossback", B.old_mossback, "A mossback as old as the temple. Asleep it is a hill."),
        ("4  The waking stone", B.waking_stone, "A block of the temple itself. Its hands fall on whole tiles.")]
STATUE = dict(left=(-36, 5, 0), right=(36, 5, 0))


def asleep(fn): return Pose(rise=0, eyes="off", **(STATUE if fn in (B.great_keeper, B.waking_stone) else dict(left=None, right=None)))


def hero(facing="back"): return figure(LOOKS[1], facing, None, None)


def day(fn, pose, at=(264, 291), lit=0.0, crop=None):
    p = temple()
    (s, g), (X, Y) = fn(pose), HOME
    im = p.frame([(Y, s, X, Y, g), (at[1], hero(), at[0], at[1], None)], lamps=0.18, paint=signs_lit(p, [lit] * 24))
    x0, y0, x1, y1 = crop or (48, 8, 496, 392)
    return im[y0:y1, x0:x1]


def bosses():
    """The four, each in the same hall, its name and a line on it over the picture."""
    head, w, high = 21, 224, 200
    im = np.zeros(((head + high) * 2 + 4, w * 2 + 4, 3)) + hexc("#17121f")
    for k, (_, fn, _) in enumerate(FOUR):
        x, y = (k % 2) * (w + 4), (k // 2) * (head + high + 4) + head
        im[y:y + high, x:x + w] = day(fn, Pose(), lit=0.8, crop=(152, 112, 376, 312))
    im = image(im, 4)
    for k, (name, _, said) in enumerate(FOUR):
        x, y = (k % 2) * (w + 4) * 4 + 16, (k // 2) * (head + high + 4) * 4 + 8
        words(im, x, y, name, 40, "#fdeea8"); words(im, x, y + 47, said, 21, "#cfc6da", bold=False)
    return im


def states():
    w, high, foot = 148, 140, 112
    im = np.zeros((high * 4 + 6, w * 5, 3))
    for y in range(0, im.shape[0]):
        for x in range(0, im.shape[1]): im[y, x] = FLOOR[int(np.clip(round(slab_tone(x % 16, y % 16, x // 16 + 40, y // 16 + 40, True) - 0.3), 0, 7))]
    for k, (_, fn, _) in enumerate(FOUR):
        poses = [asleep(fn), Pose(), Pose(left=(-46, 14, 44), eyes="cross", mask=1, cuffs=(1, 0)), Pose(sink=1, left=None, right=None, eyes="cross", mask=1), Pose(mask=3, eyes="soft", cuffs=(2, 2))]
        for j, q in enumerate(poses):
            s, g = fn(q, (w + 40, 130), (w // 2 + 20, foot))
            X, Y = j * w + w // 2, k * high + foot + 6
            if q.sink:                                                       # the moss it swims in, the game's own grass
                yy, xx = np.mgrid[0:im.shape[0], 0:im.shape[1]]
                r = np.hypot((xx - X) / 64, (yy - Y + 4) / 23) + (field(xx, yy, 6, 3) - 0.5) * 0.24
                m = (r < 1) & (xx // w == j)
                v = specks(xx, yy, 9)
                im[m] = np.array(GRASS)[np.where(v > 0.8, 5, np.where(v < 0.28, 3, 4))][m]
                e = m & ~shifted(m, 0, -1); im[e] = GRASS[1]
            if q.left is not None and q.left[2] > 14:                          # where the hand will fall
                hx, hy = X + q.left[0], Y + q.left[1]
                yy, xx = np.mgrid[0:im.shape[0], 0:im.shape[1]]
                m = (np.abs(xx - hx + 0.5) < 9) & (np.abs(yy - hy + 4) < 8) if fn is B.waking_stone else ((xx - hx) / 12) ** 2 + ((yy - hy + 4) / 8.4) ** 2 < 1
                im[m] = im[m] * 0.42
            al = cast(s)
            y0, x0 = Y - s.oy, X - s.ox
            v0, u0, v1, u1 = max(0, -y0), max(0, -x0), min(al.shape[0], im.shape[0] - y0), min(al.shape[1], im.shape[1] - x0)
            a = al[v0:v1, u0:u1][..., None]
            im[y0 + v0:y0 + v1, x0 + u0:x0 + u1] = im[y0 + v0:y0 + v1, x0 + u0:x0 + u1] * (1 - a) + SHADE_PLUM * a
            ys, xs = np.nonzero(s.on)
            V, U = ys + y0, xs + x0
            ok = (V >= 0) & (V < im.shape[0]) & (U >= 0) & (U < im.shape[1])
            im[V[ok], U[ok]] = s.rgb[ys[ok], xs[ok]]
    who = hero("front")
    ys, xs = np.nonzero(who.on); im[ys - who.oy + foot + 10, xs - who.ox + w - 14] = who.rgb[ys, xs]
    pic = image(im, 3)
    for j, t in enumerate(("asleep", "awake", "a hand comes down", "under the moss", "free")): words(pic, (j * w + w // 2) * 3, 14, t, 26, "#fdeea8", anchor="mt")
    for k, (name, _, _) in enumerate(FOUR): words(pic, 14, k * high * 3 + (50 if k == 0 else 14), name, 26, "#ffffff")
    return pic


def night():
    """The same hall in the dark, in the middle of the fight: its eyes and its lamp, one side of the lock lit where roots will come, the keepers' lamps, and a torch the player set down."""
    p = temple(near=0.0, lit=0.0)
    q = Pose(left=(-52, 40, 58), eyes="cross", mask=1, cuffs=(0, 2))
    (s, g), (X, Y) = B.great_keeper(q, (190, 180), (95, 120)), HOME
    torch, flame = (Glade.sprite(f, *(int(v) for v in os.path.basename(f).split(".")[1:3])) for f in (glob.glob("build/shots/sprites/torch-0.*.png")[0], glob.glob("build/shots/sprites/torch-0-glow.*.png")[0]))
    tx, ty = 312, 286
    p.lamp(tx / 16, ty / 16 - 0.3, 6.2, (1.18, 0.82, 0.50), 1.0)
    p.lamp(X / 16, Y / 16 - 0.4, 5.6, (1.0, 0.74, 0.46), 0.24)
    for k in range(6, 13): p.lamp(RING[k][0] + 0.5, RING[k][1] + 0.5, 2.6, (0.42, 1.02, 0.92), 0.26)
    levels = [1.0 if 6 <= k <= 12 else 0.10 for k in range(24)]
    lit_ = signs_lit(p, levels)

    def paint(img, glow):
        lit_(img, glow)
        hx, hy = X + q.left[0], Y + q.left[1]                                 # the shade of its hand, on the tile where it will fall
        m = ((p.xx - hx) / 12.4) ** 2 + ((p.yy - hy + 4) / 8.6) ** 2 < 1
        img[m] *= 0.3

    im = p.frame([(Y, s, X, Y, g), (ty, torch, tx, ty, flame), (296, flipped(hero("side")), 292, 296, None)], day=0.0, ambient=(0.16, 0.17, 0.30), paint=paint)
    return im[8:392, 48:496]


def close():
    """The back of the hall, near enough to see what is top, front and side."""
    return day(B.great_keeper, Pose(), lit=0.8, crop=(168, 44, 360, 250))


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "glade")
    os.makedirs(out, exist_ok=True)
    image(day(B.great_keeper, asleep(B.great_keeper), (264, 300)), 4).save(os.path.join(out, "temple.png"))
    bosses().save(os.path.join(out, "bosses.png"))
    states().save(os.path.join(out, "states.png"))
    image(night(), 4).save(os.path.join(out, "night.png"))
    image(close(), 8).save(os.path.join(out, "close.png"))
