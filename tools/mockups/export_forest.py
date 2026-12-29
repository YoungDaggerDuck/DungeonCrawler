# Writes the forest path into the game, from the mock-up the owner chose on 23 December 2026 ("Love it! ... Then show me again, then implement"):
#
#   src/Game.Client/Art/ForestDrawings.g.cs    the keepers' two waystones, and what of them shines; the stones one steps over the brook on
#   src/Game.Sim/Content/ForestPlan.cs         the forest as a map: its grass, its path and its brook, its rock; and what stands and grows there
#
# forest.py draws them. Run from the repository's root:
#   python3 -I tools/mockups/export_forest.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import lively as V  # noqa: E402
import masonry as M  # noqa: E402
from brush import field, shifted  # noqa: E402
from export_temple import drawing  # noqa: E402
from forest import FLAT, Forest  # noqa: E402
from kit import h, ramp  # noqa: E402
from stonework import Sheet  # noqa: E402

HEAD = "// Written by tools/mockups/export_forest.py from the mock-up the owner chose (23 December 2026). Never edited by hand: change the\n// mock-up and run the script again. ObjectArt.Forest.cs says what each is."
out = [HEAD, "", "namespace Game.Art;", "", "static class ForestDrawings", "{"]
names = []
for k in range(2):
    s = M.pillar(k=k, seed=k, moss=0.45); o = M.pillar(k=2 + k, seed=k, moss=0.45); s, o = (q[0] if isinstance(q, tuple) else q for q in (s, o)); names.append(f"Mark{k}")
    sign = s.on & o.on & (s.rgb.sum(2) < o.rgb.sum(2) - 12); g = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); g.on[:] = sign; g.rgb[:] = np.where((shifted(sign, 0, 1) & shifted(sign, 0, -1))[..., None], np.array([224, 255, 246]), np.array([110, 240, 226])); print("sign", sign.sum())     # its sign: what sets it off from another's
    out += drawing(f"Mark{k}", s) + drawing(f"Mark{k}Lit", g)
out += [f"    /// <summary>The keepers' waystones, and what of each shines when somebody is near.</summary>", f"    public static (Drawing Colour, Drawing Lit)[] Marks => [{', '.join(f'({n}, {n}Lit)' for n in names)}];", ""]
names = []; yy, xx = np.mgrid[0:20, 0:16]
for k in range(4):                                                              # a stepping stone, one to a tile of water: its top, and its near side under it
    a, b, r = 7.5, 7.0 + (k % 2), 7.2 - 0.4 * (k % 2); u, w = (xx - a) / r, (yy - b) / (r * 0.70); rr = np.abs(u) ** 2.5 + np.abs(w) ** 2.5 + 0.35 * (field(xx * 1.0 + 30 * k, yy * 1.0, 5, 40 + k) - 0.5); top = rr < 1; f = np.zeros_like(top)
    for j in range(1, 5): f |= shifted(top, 0, j) & ~top
    tone = 3.6 - 0.5 * (u + w) + 0.8 * (field(xx * 1.0, yy * 1.0, 4, 50 + k) - 0.5) + 1.0 * (top & ~shifted(top, 0, 1)) - 0.9 * (top & ~shifted(top, -1, 0)); rgb = V.pick(FLAT, tone); mo = top & (field(xx * 1.0 + 20 * k, yy * 1.0, 5, 60 + k) + 0.25 * (-u - w) > 0.72)
    rgb[mo] = V.pick(ramp("#2f5a2c", "#4a7c34", "#74a23e", "#a2c650"), tone - 1.4)[mo]; rgb[f] = V.pick(FLAT, 0.8 - 0.8 * shifted(f, 0, -1))[f] * 0.9; s = Sheet(16, 20, 0, 0); s.on[:], s.rgb[:] = top | f, rgb; names.append(f"Step{k}"); out += drawing(f"Step{k}", s, box=(0, 0, 16, 20))
out += [f"    /// <summary>Stones to step on, over a tile of water and a little of the next.</summary>", f"    public static Drawing[] Steps => [{', '.join(names)}];", ""]
while out[-1] == "": out.pop()
open("src/Game.Client/Art/ForestDrawings.g.cs", "w", newline="\n").write("\n".join(out + ["}", ""]))

# ------------------------------------------------------------------------------------------------------------ the map
X0, X1, Y0, Y1 = 3, 55, 6, 32; W, H = 58, 40
cx, cy = np.meshgrid(np.arange(W) * 16 + 8.0, np.arange(H) * 16 + 8.0); jit = np.array([[h(x, y, 77) for x in range(W)] for y in range(H)]) - 0.5
way, run = Forest.way(cx), Forest.run(cy); trod = V.whole(np.abs(cy - way) < 23 + 9 * jit); wet = V.whole(np.abs(cx - run) < 18 + 7 * jit); off = cy - way
thick = field(cx.astype(np.float32), (cy * 1.2).astype(np.float32), 74, 11) * 0.7 + field(cx.astype(np.float32), (cy * 1.2).astype(np.float32), 26, 12) * 0.3 + 0.10 * np.clip((np.abs(off) - 40) / 60, 0, 1); dk = V.whole(thick > 0.50)
beside = wet | np.roll(wet, 1, 1) | np.roll(wet, -1, 1) | np.roll(wet, 2, 1) | np.roll(wet, -2, 1); dk &= ~beside                       # the grass by the brook is all of one kind
edge = lambda a, k: int(round(2.6 * h(a // 3, k, 5) + 0.8 * h(a, k, 6)))
inside = np.zeros((H, W), bool)
for y in range(Y0 + 1, Y1 - 1):
    for x in range(X0 + 1, X1 - 1):
        corner = max(0, 5 - min(x - X0, X1 - 1 - x)) + max(0, 5 - min(y - Y0, Y1 - 1 - y))
        inside[y, x] = (y > Y0 + edge(x, 1) and y < Y1 - 1 - edge(x, 2) and x > X0 + edge(y, 3) and x < X1 - 1 - edge(y, 4) and corner < 7) or trod[y, x]
inside = V.whole(inside)
for x in (X0 + 1, X1 - 2):                                                      # the way in and the way out
    ys = [y for y in range(H) if trod[y, x]]; inside[ys, x] = True
g = [["?"] * W for _ in range(H)]; t = [["."] * W for _ in range(H)]
near = np.zeros_like(inside)
for dy in (-1, 0, 1):
    for dx in (-1, 0, 1): near |= np.roll(np.roll(inside, dy, 0), dx, 1)
for y in range(H):
    for x in range(W): g[y][x] = ("w" if wet[y, x] else "s" if trod[y, x] else "*" if dk[y, x] else "^") if inside[y, x] else "W" if near[y, x] else "?"
mid = int(Forest.run(np.float32(Forest.way(566.0)))) // 16; row = int(float(Forest.way(np.float32(mid * 16)))) // 16
for x in range(W):
    if wet[row, x] and abs(x - mid) < 5: g[row][x] = "y"                         # stones to step on, one to a tile of water
ends = []
for x, out_x in ((X0 + 1, X0), (X1 - 2, X1 - 1)): ys = [y for y in range(H) if trod[y, x] and inside[y, x]]; y = ys[len(ys) // 2]; g[y][out_x] = "+"; ends.append((x, y))
g[ends[0][1]][ends[0][0]] = "@"
free = lambda x, y: 0 < x < W and 0 < y < H and g[y][x] in "^*" and t[y][x] == "."
def by(x, y, what, r): return any(g[b][a] in what for a in range(max(0, x - r), min(W, x + r + 1)) for b in range(max(0, y - r), min(H, y + r + 1)))
rng = np.random.default_rng(23); trees = []
def tree(c, x, y): t[y][x] = c; trees.append((x, y))
for (x, y) in ((25, 14), (29, 15), (22, 12)):
    if free(x, y): tree("D", x, y)
for k in range(4000):                                                           # the wood: thick away from the path, its kinds in stands
    x, y = int(rng.integers(X0, X1)), int(rng.integers(Y0, Y1)); o = off[y, x] / 16
    if not free(x, y) or -2.4 < o < 3.2 or by(x, y, "w", 1) or 0 < o < 8 and abs(x - 38) < 5: continue
    if any(abs(x - a) < 3 and abs(y - b) < 2 for a, b in trees) or field(np.float32(x * 16), np.float32(y * 16), 95, 31) > 0.66: continue
    z = float(field(np.float32(x * 16), np.float32(y * 16), 80, 33)); tree("a" if z < 0.62 else "B" if z < 0.80 else "D", x, y)
def put(c, x, y, n=1, r=1):
    """So many of a thing near a place, on the grass."""
    left = n; spots = sorted(((a, b) for a in range(x - r, x + r + 1) for b in range(y - r, y + r + 1)), key=lambda q: (abs(q[0] - x) + abs(q[1] - y), h(q[0], q[1], 7)))
    for (a, b) in spots:
        if left and free(a, b) and not (c in "AgM" and any(t[b + j][a] in "AgM" for j in (-1, 1))): t[b][a] = c; left -= 1       # (mushrooms, as reeds, never one right behind another: they would read as one)
    if left: print("no room for", left, c, "at", x, y)
def reeds(x, y):
    """A clump of reeds at the brook, never one behind another."""
    left = 2
    for (a, b) in sorted(((a, b) for a in range(x - 4, x + 5) for b in range(y - 2, y + 3)), key=lambda q: abs(q[0] - x) + abs(q[1] - y)):
        if left and free(a, b) and by(a, b, "w", 1) and not any(t[b + j][a] == "q" for j in (-1, 1)): t[b][a] = "q"; left -= 1
Wy = lambda x: float(Forest.way(np.float32(x * 16 + 8))) / 16
put("1", 31, int(Wy(31) - 2.3)); put("2", 39, int(Wy(39) + 2.2))
for (x, o, things) in ((9, 2.6, "cF"), (12, -2.6, "FF"), (16, 2.6, "iFv"), (20, -2.5, "cFU"), (24, 2.8, "cFi"), (28, -2.6, "cix"), (33, 3.6, "Fi"), (41, -2.6, "FFR"), (43, 2.8, "civ"), (48, -2.4, "cFi"), (37, 5.4, "Fi"), (47, 5.0, "cFx"), (41, 7.4, "iF"), (20, 5.4, "FF"), (13, 6.4, "cF"), (8, -4.6, "Fi")):
    for j, c in enumerate(things): put(c, x + (j % 2), int(Wy(x) + o), 1, 2)
for (x, o) in ((37, -4.8), (33, -4.4), (37, 6.6), (34, 9.0)): reeds(x, int(Wy(x) + o))
for (x, o, c, n) in ((18, 3.4, "M", 2), (44, -3.4, "A", 2), (14, -4.4, "g", 2), (38, -3.6, "g", 2), (23, 7.4, "g", 2), (46, 7.0, "g", 2), (16, 3.6, "K", 1), (33, 2.4, "K", 1), (42, -2.6, "K", 1), (50, 3.0, "K", 1)): put(c, x, int(Wy(x) + o), n, 3)
for (x, o) in ((18, 4.0), (43, -3.4)):
    y = int(Wy(x) + o); at = next(((a, b) for b in (y, y - 1, y + 1, y + 2, y - 2) for a in (x, x + 1, x - 1, x + 2, x - 2) if free(a, b) and free(a + 1, b)), None)
    if at: t[at[1]][at[0]], t[at[1]][at[0] + 1] = "5", "4"
# The brook, laid tile by tile (the owner, 29 December 2026: "use one of our newly established waterfall things here and make the water better ad more tile-based matching other waters"): row by row from the rock it comes out of to the rock it goes into, from which tile to
# which; a pool where it lands, two tiles or three on from there, and a tile to a side at the most from one row to the next. In the plan's own rows and columns.
COURSE = {3: (31, 34), 4: (31, 34), 5: (31, 34), 6: (31, 33), 7: (31, 32), 8: (31, 32), 9: (31, 32), 10: (30, 31), 11: (30, 31), 12: (29, 30), 13: (29, 30), 14: (29, 30), 15: (28, 30), 16: (28, 30), 17: (28, 30), 18: (29, 31), 19: (30, 32), 20: (30, 32), 21: (31, 33), 22: (32, 33)}
SPRINGS = (32, 33); STONES = ((34, 3), (31, 4), (28, 16), (32, 19))
for y in range(Y0, Y1):
    for x in range(X0, X1):
        if g[y][x] == "w": g[y][x] = "s" if trod[y, x] else "^"
for r, (a, b) in COURSE.items():
    for x in range(a, b + 1):
        if g[Y0 + r][X0 + x] != "y": g[Y0 + r][X0 + x] = "w"
        if t[Y0 + r][X0 + x] != ".":                                            # what grew there grows beside it
            c = t[Y0 + r][X0 + x]; t[Y0 + r][X0 + x] = "."; to = next((X0 + x + d for d in (1, -1, 2, -2, 3, -3, 4, -4) if free(X0 + x + d, Y0 + r) and not a <= x + d <= b), None)
            if to: t[Y0 + r][to] = c
for x in SPRINGS: g[Y0 + min(COURSE) - 1][X0 + x] = "Y"
for (x, r) in STONES: t[Y0 + r][X0 + x] = "H"
cut = lambda m: "".join('        "%s",\n' % "".join(r[X0:X1]) for r in m[Y0:Y1])
open("src/Game.Sim/Content/ForestPlan.cs", "w", newline="\n").write('''// The forest path as a map (milestone 20, decision 0131): its grass, light and dark, its path, its brook and its rock; and what stands and grows there. Written by tools/mockups/export_forest.py from the owner's choice of the mock-ups
// (tools/mockups/forest.py). What the letters mean is in Structures.Forest.cs.

namespace Game.Content;

public static class ForestPlan
{
    internal static readonly string[] Rows =
    [
%s    ];

    internal static readonly string[] Things =
    [
%s    ];
}
''' % (cut(g), cut(t)))
for a, b in zip(g[Y0:Y1], t[Y0:Y1]): print("".join(a[X0:X1]), "".join(b[X0:X1]))
print(X1 - X0, Y1 - Y0, len(trees), "trees")
