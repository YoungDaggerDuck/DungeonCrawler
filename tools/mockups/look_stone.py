# The five more detailed looks for the waking stone (stone_versions.py), set in its own hall beside the player, and the one the game has now (waking_stone.py), for the owner to choose from.
#
#   by-day.png       all of them awake, by day
#   in-the-dark.png  all of them angry, in the dark it makes
#   N.png            each by itself, near
#
#   tools/check.sh --plain StageShots && python3 -I tools/mockups/look_stone.py [out folder]

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
os.chdir(os.path.dirname(os.path.dirname(HERE)))
sys.path.insert(0, HERE)
import numpy as np  # noqa: E402
from PIL import Image  # noqa: E402

from kit import hexc, image, words  # noqa: E402
from look_player import LOOKS, figure, tool  # noqa: E402
from sanctuary import HOME, REPO, lights, sanctuary  # noqa: E402
from stone_versions import VERSIONS, Pose  # noqa: E402
from waking_stone import stone  # noqa: E402

REST = dict(left=(-50, 12, 0), right=(50, 12, 0))
NOW = ("As it is now", stone)
WIDE, TALL = 176, 152                                                            # what of the hall is shown, in art pixels


def seen(p, fn, eyes, dark):
    """The hall with one of them in it."""
    s, g = fn(Pose(eyes=eyes, **(REST if fn is not stone else dict(left=(-46, 10, 0), right=(46, 10, 0)))))
    x, y = HOME
    who = figure(LOOKS[1], "back", 0, None)
    keep = list(p.lamps)
    if dark:
        tone = (1.02, 0.62, 0.24) if eyes == "cross" else (0.42, 1.02, 0.92)
        lamp = lambda X, Y, reach, tone_, a: p.lamp(X / 16, Y / 16, reach, tone_, a)
        lamp(x, y + 6, 5.4, tone, 0.55); lamp(x + 20, y + 34, 3.4, (0.95, 0.85, 0.7), 0.55)
        for k in (-50, 50): lamp(x + k, y + 14, 2.6, (0.42, 1.02, 0.92), 0.4)
        if fn is VERSIONS[2][1]: lamp(x + 20, y - 58, 4.6, (0.42, 1.02, 0.92), 0.8)
    im = p.frame([(y, s, x, y, g), (y + 40, who, x + 20, y + 40, None)], day=0.0 if dark else 1.0, ambient=(0.34, 0.37, 0.54) if dark else (0.10, 0.11, 0.17), lamps=1.0 if dark else 0.18, paint=lights(p, [1.0] * 24, 0.9))
    p.lamps = keep
    return im[y - 104:y - 104 + TALL, x - WIDE // 2:x + WIDE // 2]


def sheet(p, eyes, dark, k=4):
    gap, head = 6, 13
    W, H = 2 * WIDE + 3 * gap, 3 * (TALL + head) + gap
    im = np.zeros((H, W, 3), np.float32) + hexc("#17121f")
    at = []
    for n, (name, fn) in enumerate(VERSIONS + [NOW]):
        X, Y = gap + (n % 2) * (WIDE + gap), head + (n // 2) * (TALL + head)
        im[Y:Y + TALL, X:X + WIDE] = seen(p, fn, eyes, dark); at.append((name, X + WIDE // 2, Y - head // 2))
    pic = image(im, k)
    for (name, X, Y) in at: words(pic, X * k, Y * k, name, 34, "#fdeea8", anchor="mm")
    return pic


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "stone")
    os.makedirs(out, exist_ok=True)
    p = sanctuary()
    p.lamps = list(p.lamps)
    sheet(p, "calm", False).save(os.path.join(out, "by-day.png"))
    sheet(p, "cross", True).save(os.path.join(out, "in-the-dark.png"))
    for n, (name, fn) in enumerate(VERSIONS): image(seen(p, fn, "calm", False), 6).save(os.path.join(out, f"{n + 1}.png"))
