# The stress test of the ruins (22 December 2026): a thousand plans laid by rule and checked, and a dozen of them drawn, a different rock behind each.
#
#   tools/check.sh --plain StageShots && python3 -I tools/mockups/look_stress.py [out.png] [first seed]

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
os.chdir(os.path.dirname(os.path.dirname(HERE)))
sys.path.insert(0, HERE)
import collections  # noqa: E402
import multiprocessing as mp  # noqa: E402

from ruin_rules import *  # noqa: E402,F403
from look_player import LOOKS, figure  # noqa: E402

ROCKS = [("earth", OLD, 0.20), ("stone", OLD, 0.10), ("moss", JADE, 0.36), ("rimstone", OLD, 0.06)]


def draw(seed):
    cv2.setNumThreads(1)
    name, stone, moss = ROCKS[seed % len(ROCKS)]
    plan = Plan(seed)
    p = Set("field-" + name)
    x0, y0 = (24 - plan.w) // 2, (18 - plan.d) // 2 + 0
    build(p, plan, x0, y0, stone, moss)
    s, g = sprite("torch-0")
    for (x, y) in ((plan.gate[0] - 1.5, plan.d + 0.8), (plan.w + 0.9, 1.5)):
        p.put(s, x0 + x, y0 + y, glow=g, lamp="torches")
        p.lamp("torches", x0 + x, y0 + y - 0.3, 6.4, (1.18, 0.82, 0.50), 0.95, 12)
    p.ready()
    X, Y = int((x0 + plan.gate[0] + 1) * TILE), int((y0 + plan.d + 0.7) * TILE)
    f = p.frame([(Y, figure(LOOKS[1], "back", None, None), X, Y, (X, Y + 2), None)], lights=[(X, Y - 6, 5, (1.18, 0.82, 0.50), 0.4)], ambient=(0.30, 0.30, 0.38))
    return np.clip(f, 0, 255).astype(np.uint8)


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else "build/mockups/places/stress.png"
    kinds, held, bad = collections.Counter(), collections.Counter(), []
    for seed in range(1000):
        q = Plan(seed)
        kinds[q.kind] += 1
        held.update({n for n, *_ in q.things})
        if not check(q): bad.append(seed)
        ways = sum((x, y) not in q.t and not (q.arch and (x, y) in ((q.arch[0], q.arch[1]), (q.arch[0] + 3, q.arch[1]))) for x in range(q.w) for y in range(q.d) if x in (0, q.w - 1) or y in (0, q.d - 1))
        if ways < 3 or len(q.t) < 9: bad.append((seed, ways, len(q.t)))
    print("a thousand plans:", dict(kinds), "\nhow many hold a thing of each kind:", dict(held), "\nthat break a rule:", bad)
    first = int(sys.argv[2]) if len(sys.argv) > 2 else 100
    with mp.Pool(2) as pool: pics = pool.map(draw, range(first, first + 12), chunksize=1)
    sheet = np.concatenate([np.concatenate(pics[i:i + 4], 1) for i in range(0, 12, 4)])
    Image.fromarray(sheet).resize((sheet.shape[1] * 2, sheet.shape[0] * 2), 0).save(out)
