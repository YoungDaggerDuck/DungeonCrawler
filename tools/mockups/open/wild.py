# The flowers of a meadow where they have been let be (milestone 31): several to a tile, each on a stalk of its own, none in a row, so that a drift of them is a drift and no bed. Poppies, cornflowers, buttercups, lupins blue and rose, pinks.
#
#   python3 -W ignore tools/mockups/open/wild.py out.png

import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
from kit import Sheet  # noqa: E402

GREEN = {"1": "#3f6a30", "2": "#55843a", "3": "#719f42", "4": "#93ba52"}
# Of each: its colours, its heads as they are seen from above and in front, how high it grows, how many to a tile.
KINDS = {
    "poppy": ({"a": "#f2785c", "b": "#d84a3e", "c": "#a93036", "d": "#6e2230", "k": "#3e2230"}, [[".ab.", "aabb", "bkkc", ".cd."], [".aa.", "abbb", "bbcc", ".dd."], ["ab.", "bbc", ".d."]], (6, 12), (4, 6)),
    "cornflower": ({"a": "#9cc0ff", "b": "#6a90ec", "c": "#4666c4", "d": "#33468c", "k": "#5a3e96"}, [["a.b.b", ".abb.", "abkbc", ".bcc.", "b.c.c"], [".a.b", "abkb", ".bcc", "b..c"], ["ab.", "bkc", ".c."]], (6, 11), (4, 6)),
    "buttercup": ({"a": "#fff08c", "b": "#fbd24a", "c": "#dca030", "d": "#a8702a", "k": "#c88a2c"}, [[".a.", "abb", ".c."], ["ab", "bc"], [".ab.", "abkb", ".bc."]], (4, 9), (6, 8)),
    "lupin": ({"a": "#c0b0ff", "b": "#9a82ea", "c": "#7058c0", "d": "#4c3c8c", "k": "#4c3c8c"}, [[".a.", ".b.", "abb", "bab", "abc", "bbc", "bcc", ".cd"], [".a.", "ab.", "bbc", "abc", "bcc", ".d."], [".a", "ab", "bc", "bc", ".d"]], (7, 13), (3, 4)),
    "roselupin": ({"a": "#ffd0dc", "b": "#f29cb8", "c": "#cc6a92", "d": "#8c4470", "k": "#8c4470"}, [[".a.", ".b.", "abb", "bab", "abc", "bbc", "bcc", ".cd"], [".a.", "ab.", "bbc", "abc", "bcc", ".d."], [".a", "ab", "bc", "bc", ".d"]], (7, 13), (3, 4)),
    "pinks": ({"a": "#ffc4e0", "b": "#f088b8", "c": "#c4588e", "d": "#8a3c68", "k": "#fff0c8"}, [["a.b", "bkb", "b.c"], [".ab.", "abbc", ".bc."], ["ab", "bc"]], (4, 9), (5, 7)),
    "heather": ({"a": "#eec0e4", "b": "#c884c4", "c": "#985a9c", "d": "#6a3c74", "k": "#6a3c74"}, [[".a", "ab", "ab", "bb", "bc", "cc", ".d"], ["a.", "ab", "bb", "bc", "cd"], [".a", "ab", "bc", ".c"]], (2, 6), (9, 11)),
}


def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5))


def clump(name, k):
    """A tile of one sort, and its leaves at its foot."""
    tones, heads, (low, high), (few, many) = KINDS[name]; rng = random.Random(name + str(k)); P = {}; n = rng.randint(few, many)
    at = []
    while len(at) < n:                                                         # (none right beside another)
        p = (rng.uniform(-7, 7), rng.uniform(-9.5, 0)); far = min([abs(p[0] - q[0]) + .9 * abs(p[1] - q[1]) for q in at] or [9])
        if far > (3.6 if many < 9 else 2.5) - .02 * len(at): at.append(p)
    for x, y in sorted(at, key=lambda p: p[1]):
        h = rng.uniform(low, high); head = rng.choice(heads[:2] if rng.random() < .78 else heads); lean = rng.choice((-1, 0, 0, 1)); x0 = round(x); foot = round(y); top = foot - round(h)
        for dx, up, t in ((-1, 1, "1"), (-2, 2, "2"), (-2, 3, "3"), (1, 1, "1"), (2, 2, "3"), (2, 3, "4"), (0, 0, "1")):
            if rng.random() < .86: P[foot - up, x0 + dx] = GREEN[t]
        for r in range(top, foot + 1): f = (foot - r) / max(1, foot - top); P[r, x0 + round(lean * f * f)] = GREEN["3" if f > .45 else "2"]
        if h > 8 and rng.random() < .7: s = rng.choice((-1, 1)); r = foot - round(h * .45); P[r, x0 + s] = GREEN["3"]; P[r - 1, x0 + 2 * s] = GREEN["4"]
        w = len(head[0]); hx = x0 + lean - w // 2
        for i, row in enumerate(head):
            for j, c in enumerate(row):
                if c != ".": P[top - len(head) + 1 + i, hx + j] = tones[c]
    rs, cs = [r for r, _ in P], [c for _, c in P]; r0, c0 = min(rs), min(cs); s = Sheet(max(cs) - c0 + 1, max(rs) - r0 + 1, -c0, -r0)
    for (r, c), v in P.items(): s.rgb[r - r0, c - c0] = rgb(v); s.on[r - r0, c - c0] = True
    return s


WRITTEN = [("Wildflowers", lambda: [clump(n, k) for n in KINDS for k in range(5)], "Wild flowers, several to a tile: " + ", ".join(KINDS) + ", five ways each.")]

if __name__ == "__main__":
    exec(compile(open(os.path.join(HERE, "farm.py")).read().split('if __name__ == "__main__":')[1].replace("\n    ", "\n"), "farm.py", "exec"), {"WRITTEN": [(n, (lambda n: lambda: [clump(n, k) for k in range(5)])(n), "") for n in KINDS], "sys": sys})
