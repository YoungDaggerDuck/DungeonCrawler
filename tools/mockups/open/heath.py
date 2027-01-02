# The heath over the rift (milestone 31; its heather is wild.py's): a nest as large as a room with eggs in it, and what the bird has lost.
#
#   python3 -W ignore tools/mockups/open/heath.py out.png

import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
from space import Hull, Limb, Round, Stuff, see, sheet, stone  # noqa: E402

STUFF = {
    "twig": Stuff("#3e2f2c #5a4438 #7a5e48 #9c7e5e #bea07a #dcc49c", 1.0, 3.9, 1.2, 1.4, 1.6), "pale": Stuff("#6c6050 #948468 #bca886 #dccaa4", 1.0, 2.8, 1.0, 1.2, 1.2), "down": Stuff("#8c8490 #b4acb4 #d8d2d2 #f2eeea", 1.1, 2.6, .8, .9, .8), "egg": Stuff("#4a7c94 #6a9eb2 #90c0cc #b8dce0 #dcf2f0", 1.0, 3.6, 1.0, 1.1, .3), "fleck": Stuff("#3c5a74 #4c7088 #64899c", .9, 2.0, .6, .7, .2),
    "gold": Stuff("#7c5228 #b0802e #dcb044 #f8dc7c", .9, 2.9, .8, .9, .3), "steel": Stuff("#4a566c #76869c #a8b6c4 #dce6ec", .9, 3.0, .8, .9, .2), "heath": Stuff("#33503c #47684a #62845a #84a06c", .9, 3.0, .9, 1.0, .9), "bloom": Stuff("#6a3a78 #94529c #bc76bc #dca4d8 #f4d4ee", 1.0, 3.4, .8, 1.0, 1.3), "rosebloom": Stuff("#843c68 #b05c88 #d488a8 #f0bccc #fce0e4", 1.0, 3.4, .8, 1.0, 1.3),
    "quill": Stuff("#a89c8c #d4ccbc #f4f0e4", 1.0, 1.8, .6, .7, .2), "blue": Stuff("#26385c #375684 #5079ac #7ca4cc #b0cce0", .9, 3.5, 1.0, 1.1, .5), "white": Stuff("#9098a8 #bcc4ce #e2e8ec #ffffff", 1.0, 2.8, .8, .9, .3),
}


def nest(k=0):
    """A nest, three tiles broad and two deep: branches laid round and round, soft down in it, three eggs; and somebody's sword, which shone."""
    rng = random.Random(6); S = []
    for i in range(210):
        a = rng.uniform(0, 6.283); q = rng.random(); r = 15.5 + 6.5 * q; z = 1.0 + 7.4 * math.sin(math.pi * min(1, q * 1.15)) * rng.uniform(.55, 1.05); t = a + math.pi / 2 + rng.uniform(-.42, .42); long = rng.uniform(5, 11)
        c = (math.cos(a) * r, math.sin(a) * r * .92, z); d = (math.cos(t) * long / 2, math.sin(t) * long / 2, rng.uniform(-1.6, 1.8)); S.append(Limb([u - v for u, v in zip(c, d)], [u + v for u, v in zip(c, d)], rng.uniform(.8, 1.35), rng.uniform(.5, .9), of="twig" if rng.random() < .82 else "pale", own=rng.random()))
    S.append(Round((0, 0, 1.2), 15.0, 13.4, 2.6, of="down", own=.4))
    for i in range(40): a, r = rng.uniform(0, 6.283), 13.5 * math.sqrt(rng.random()); S.append(Round((math.cos(a) * r, math.sin(a) * r * .9, 3.2 - r * .05), rng.uniform(1.8, 3.2), rng.uniform(1.2, 2.0), .9, yaw=rng.uniform(0, 3), of="down", own=rng.random()))
    def flecked(seed): return lambda q, n: np.sin(q[:, 0] * 7 + seed) * np.sin(q[:, 1] * 8 + seed * 2) * np.sin(q[:, 2] * 7 + seed) > .42
    for x, y, lean, seed in ((-5.6, -1.6, .25, 1), (4.6, -3.0, -.2, 2), (-.2, 5.2, .05, 3)): S.append(Round((x, y, 7.4), 6.2, 4.7, 4.6, yaw=0, pitch=-1.35 + lean, of="egg", own=.5, marks=[("fleck", flecked(seed))]))
    S += [Limb((11.0, 3.0, 4.6), (16.6, 7.6, 15.0), .9, .8, of="steel", own=.8), Limb((14.0, 8.4, 11.2), (17.6, 4.4, 11.6), .9, .9, of="gold"), Limb((16.2, 7.2, 14.0), (18.0, 8.6, 17.4), .8, .9, of="gold", own=.7)]
    return see(S, STUFF, (-28, 29, -26, 18))


def feather(k=0):
    """One that it has lost, as long as somebody is tall, stuck in the ground by its quill."""
    S = [Limb((-3.0, 0, 0), (-2.4, 0, 8), .7, .7, of="quill"), Limb((-2.4, 0, 8), (1.4, 0, 30), .7, .5, of="quill")]
    for i in range(17):
        f = i / 16; x, z = -2.6 + 4.2 * f ** 1.4, 7.4 + 24 * f; w = 5.4 * math.sin(math.pi * (.16 + .74 * f)) ** .7
        for s in (-1, 1): S.append(Limb((x, .2, z), (x + s * w, .6, z + 4.4), 1.05, .6, of="white" if f > .74 or (f > .36 and f < .46) else "blue", own=.3 + .4 * (i % 2)))
    return see(S, STUFF, (-11, 12, -40, 5))


def things(f, n): return lambda: [sheet(f(k), STUFF) for k in range(n)]


WRITTEN = [("GreatNests", things(nest, 1), "A nest, three tiles broad and two deep."), ("GreatFeathers", things(feather, 1), "A feather as long as somebody is tall.")]

if __name__ == "__main__":
    exec(compile(open(os.path.join(HERE, "farm.py")).read().split('if __name__ == "__main__":')[1].replace("\n    ", "\n"), "farm.py", "exec"), {"WRITTEN": WRITTEN, "sys": sys})
