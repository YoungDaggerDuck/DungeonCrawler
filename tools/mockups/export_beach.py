# Writes the hidden beach into the game, from the mock-up the owner chose on 23 December 2026 ("Love it! ... Then show me again, then implement"):
#
#   src/Game.Client/Art/BeachDrawings.g.cs     the old whale: its skull in three pieces, its ribs, and the bones of its back cut into tiles; the shore's rocks; the crab and the small turtles
#   src/Game.Sim/Content/BeachPlan.cs          the beach as a map: its ground and rock, and what stands and lies there
#
# cove.py and fossil.py draw them. Run from the repository's root, after tools/check.sh --plain StageShots:
#   python3 -I tools/mockups/export_beach.py

import glob
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import cove as C  # noqa: E402
from export_temple import drawing  # noqa: E402
from fossil import whale  # noqa: E402
from kit import h  # noqa: E402
from stonework import Sheet  # noqa: E402
sprite = C.sprite

HEAD = "// Written by tools/mockups/export_beach.py from the mock-up the owner chose (23 December 2026). Never edited by hand: change the\n// mock-up and run the script again. ObjectArt.Beach.cs says what each is."
X0, Y0 = 2, 3                                                                   # the stage's tile that is the plan's first
CX, CY = 500, 160                                                               # the middle of the whale's chest, in the stage's pixels
rows = [r for r in open("tools/mockups/stages/cove.layers").read().split("\n\n")[0].split("\n")]
H, W = len(rows), len(rows[0]); T = 16

out = [HEAD, "", "namespace Game.Art;", "", "static class BeachDrawings", "{"]
g = [["?"] * W for _ in range(H)]; t = [["."] * W for _ in range(H)]; state = {}
floor = np.array([[c in "-^" for c in r] for r in rows])
BOTTOM = 31                                                                     # the sea ends in rock here
floor[BOTTOM:] = False; floor[:, :4] = False; floor[:, 54:] = False              # a plot is 64 tiles, and what stands in one keeps off its edge
from lively import whole  # noqa: E402
sea = whole(np.array([[float(C.Cove.line(np.float32(x * 16 + 8), np.float32(y * 16 + 8))) > 0 for x in range(W)] for y in range(H)]))
near = np.zeros_like(floor)
for dy in range(-1, 2):
    for dx in range(-1, 2): near |= np.roll(np.roll(floor, dy, 0), dx, 1)
for y in range(H):
    for x in range(W):
        if floor[y, x]: g[y][x] = "w" if sea[y, x] else "^" if rows[y][x] == "^" else "s"
        elif near[y, x]: g[y][x] = "W"

# ------------------------------------------------------------------------------------------------------------ the whale
parts = whale(); big_h, big_w = H * T, W * T
shade, back, back_rgb = np.zeros((big_h, big_w), bool), np.zeros((big_h, big_w), bool), np.zeros((big_h, big_w, 3), np.float32)
at = lambda s, x, y: (int(round(CY + y)) - s.oy, int(round(CX + x)) - s.ox)
for s, x, y, sh, w in parts: a, b = at(s, x, y); shade[a:a + sh.shape[0], b:b + sh.shape[1]] |= sh
for s, x, y, sh, w in parts:
    if w == "back": a, b = at(s, x, y); q = (slice(a, a + s.on.shape[0]), slice(b, b + s.on.shape[1])); back[q] |= s.on; back_rgb[q][s.on] = s.rgb[s.on]
stands = []                                                                     # (sheet over the whole stage's box, tile, west, east, what)
skull = [p for p in parts if p[4] == "skull"][0]; ribs = [p for p in parts if p[4] == "rib" and p[0].on.sum() > 60]


def piece(name, on, rgb, box, tx, ty, west, east, note=""):
    """One standing piece: its picture and its share of the shade, over one box, its foot at its tile."""
    x0, y0, x1, y1 = box; s = Sheet(x1 - x0, y1 - y0, tx * T + 8 - x0, (ty + 1) * T - y0); s.on[:], s.rgb[:] = on[y0:y1, x0:x1], rgb[y0:y1, x0:x1]
    sh = np.zeros((big_h, big_w), bool); sh[:, west:east] = shade[:, west:east]; sh &= ~taken; sh[:y0] = False; k = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); k.on[:] = sh[y0:y1, x0:x1]; taken[y0:y1, x0:x1] |= k.on; k.rgb[:] = 255
    whole_ = (0, 0, x1 - x0, y1 - y0); return drawing(name, s, box=whole_, note=note) + drawing(name + "Shade", k, box=whole_)


taken = np.zeros((big_h, big_w), bool)
# the skull: three pieces side by side, on the line of its near side
s, x, y, sh, _ = skull; a, b = at(s, x, y); on, rgb = np.zeros((big_h, big_w), bool), np.zeros((big_h, big_w, 3), np.float32); q = (slice(a, a + s.on.shape[0]), slice(b, b + s.on.shape[1])); on[q], rgb[q] = s.on, s.rgb
ys, xs = np.nonzero(on); foot = 11; x0 = xs.min() // T * T; names = []
thirds = [(x0 + k * 48, x0 + k * 48 + 48) for k in range((xs.max() - x0) // 48 + 1)]
for k, (l, r) in enumerate(thirds):
    m = on.copy(); m[:, :l] = False; m[:, r:] = False; tx = (l + 24) // T; names.append(f"Skull{k}"); out += piece(names[-1], m, rgb, (l, ys.min() - 2, r + 30, ys.max() + 26), tx, foot, l - 40 if k == 0 else l, r + 30 if k == len(thirds) - 1 else r); t[foot][tx] = "I"; state[(tx, foot)] = k
out += [f"    public static (Drawing Colour, Drawing Shade)[] Skull => [{', '.join(f'({n}, {n}Shade)' for n in names)}];", ""]
low = np.zeros((H, W)); base = np.zeros((big_h, big_w), bool)                    # what it stands on
yy, xx = np.mgrid[0:big_h, 0:big_w]; c, d = np.cos(0.16), np.sin(0.16); u, v = xx - (CX + skull[1]), yy - (CY + skull[2]); X, Y = u * c - v * d, u * d + v * c
wide = 5.5 + 12.5 * np.clip((X + 86) / 92, 0, 1) ** 0.8; base = ((X > -88) & (X < 0) & (np.abs(Y) < wide + 2)) | (((X - 14) / 26) ** 2 + (Y / 24) ** 2 < 1)
for ty in range(H):
    for tx in range(W):
        if base[ty * T:ty * T + T, tx * T:tx * T + T].mean() > 0.34 and t[ty][tx] == ".": t[ty][tx] = "z"
names = []
for k, (s, x, y, sh, _) in enumerate(sorted(ribs, key=lambda p: (p[2] > 0, p[1]))):
    px, py = CX + x, CY + y; tx, ty = int(px // T), int((py - 1) // T)
    if t[ty][tx] != ".": tx += 1 if px % T > 8 else -1
    assert t[ty][tx] == ".", (k, tx, ty, t[ty][tx])
    a, b = at(s, x, y); on, rgb = np.zeros((big_h, big_w), bool), np.zeros((big_h, big_w, 3), np.float32); q = (slice(a, a + s.on.shape[0]), slice(b, b + s.on.shape[1])); on[q], rgb[q] = s.on, s.rgb
    ys, xs = np.nonzero(on); m = np.zeros_like(shade); m[q] = sh; sy, sx = np.nonzero(m); names.append(f"Rib{k}"); keep = shade.copy(); shade = m
    out += piece(names[-1], on, rgb, (min(xs.min(), sx.min()), ys.min(), max(xs.max(), sx.max()) + 2, max(ys.max(), sy.max()) + 2), tx, ty, 0, big_w); shade = keep; t[ty][tx] = "R"; state[(tx, ty)] = k
out += [f"    /// <summary>The ribs, the far row and then the near one, west to east.</summary>", f"    public static (Drawing Colour, Drawing Shade)[] Ribs => [{', '.join(f'({n}, {n}Shade)' for n in names)}];", ""]
# its back: cut into tiles, that lie flat
names = []
for ty in range(H):
    for tx in range(W):
        m = back[ty * T:ty * T + T, tx * T:tx * T + T]
        if m.sum() < 5 or t[ty][tx] != ".": continue
        s = Sheet(T, T, 8, T); s.on[:], s.rgb[:] = m, back_rgb[ty * T:ty * T + T, tx * T:tx * T + T]; names.append(f"Bone{len(names)}"); out += drawing(names[-1], s, box=(0, 0, T, T)); t[ty][tx] = "n"; state[(tx, ty)] = len(names) - 1
out += [f"    /// <summary>The bones of its back, a tile each.</summary>", f"    public static Drawing[] Bones => [{', '.join(names)}];", ""]
names = []
for k in range(4): names.append(f"Rock{k}"); out += drawing(names[-1], C.bare(sprite("sprites/boulder-%d.*.png" % k)))
out += [f"    /// <summary>Rocks with no grass at their foot.</summary>", f"    public static Drawing[] Rocks => [{', '.join(names)}];", ""]
for name, frames in (("Crab", C.CRAB), ("Turtle", C.TURTLE)):
    names = []
    for k, s in enumerate(frames): names.append(f"{name}{k}"); out += drawing(names[-1], s)
    out += [f"    public static Drawing[] {name} => [{', '.join(names)}];", ""]
while out[-1] == "": out.pop()
open("src/Game.Client/Art/BeachDrawings.g.cs", "w", newline="\n").write("\n".join(out + ["}", ""]))


# ------------------------------------------------------------------------------------------------------------ what grows and lies there
def put(c, *places):
    for (x, y) in places:
        if t[y][x] == "." and g[y][x] in "s^w": t[y][x] = c
        else: print("no room for", c, x, y, t[y][x], g[y][x])


put("p", (7, 14), (49, 11), (12, 11), (53, 17), (46, 8))
put("c", (32, 6), (34, 6), (39, 7), (19, 7)); put("F", (20, 7), (21, 8), (18, 9), (41, 8), (13, 13), (10, 12))
put("D", (13, 11), (51, 12), (8, 16)); put("i", (31, 7), (36, 6), (17, 8), (24, 5) if g[5][24] == "^" else (30, 7)); put("A", (42, 9), (43, 10), (9, 17), (10, 18), (52, 19)); put("E", (43, 8), (10, 16), (44, 10), (51, 19), (11, 18))
put("K", (15, 13), (16, 14), (43, 13), (47, 16), (11, 17), (38, 15)); put("K", (14, 20), (43, 22)); put("v", (19, 6), (33, 7)); put("x", (40, 7), (42, 7))
put("H", (36, 15))                                                                                    # a sword of its bones, in the sand before the ribs (decision 0238)
door = next(x for x in range(W) if g[4][x] != "?" and g[4][x] in "s^"); g[3][door] = "+"; g[4][door] = "@"; t[4][door] = "."
ys, xs = [i for i in range(H) if any(c != "?" for c in g[i])], [j for j in range(W) if any(g[i][j] != "?" for i in range(H))]
y0, y1, x0, x1 = ys[0], ys[-1] + 1, xs[0], xs[-1] + 1
cut = lambda m: "".join('        "%s",\n' % "".join(r[x0:x1]) for r in m[y0:y1])
st = "".join("        (%d, %d, %d),\n" % (x - x0, y - y0, k) for (x, y), k in sorted(state.items(), key=lambda q: (q[0][1], q[0][0])))
open("src/Game.Sim/Content/BeachPlan.cs", "w", newline="\n").write('''// The hidden beach as a map (milestone 20, decision 0130): its rock, its sand and its sea; what stands and lies there; and which piece of the old whale lies on which tile. Written by tools/mockups/export_beach.py from the owner's choice of the
// mock-ups (tools/mockups/cove.py). What the letters mean is in Structures.Beach.cs.

namespace Game.Content;

public static class BeachPlan
{
    internal static readonly string[] Rows =
    [
%s    ];

    internal static readonly string[] Things =
    [
%s    ];

    /// <summary>Which picture of its kind each piece of the whale is, from the north-west corner.</summary>
    internal static readonly (int X, int Y, int Piece)[] Pieces =
    [
%s    ];
}
''' % (cut(g), cut(t), st))
for r, q in zip(g, t): print("".join(r[x0:x1]), "".join(q[x0:x1]))
print(x1 - x0, y1 - y0, "pictures", len(out), "ribs", len(ribs))
