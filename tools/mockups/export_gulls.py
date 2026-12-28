# Writes the shore's gulls into the game (decision 0168), from the drawings the owner chose on 27 December 2026 (finds.py: "Let's proceed with all"):
#
#   src/Game.Client/Art/GullArt.g.cs
#
# Standing, each way they may face: still, looking behind them, calling, bent to what they have found, and two steps of their walk. On the wing, along each of sixteen ways (0 is east, then as the clock turns): six pictures of a beat and a seventh gliding, each with its shadow, where the whole of the bird falls on the ground
# as the game casts every shadow (0.6 to the right and 0.32 down for each pixel of height), from the point under its middle.
#
# Run from the repository's root:
#   python3 -W ignore tools/mockups/export_gulls.py

import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import finds as Q  # noqa: E402
import look_birds_3d as B  # noqa: E402

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789+*/=<>!?;:~@#$%&|"
LOOKS, WAYS = ("stands", "looks", "calls", "pecks", "step a", "step b"), 16
tones = {}


def rows_of(s):
    ys, xs = np.nonzero(s.on); y0, x0 = ys.min(), xs.min(); rows = []
    for y in range(y0, ys.max() + 1): rows.append("".join(tones.setdefault("#%02x%02x%02x" % tuple(int(round(float(v))) for v in s.rgb[y, x]), LETTERS[len(tones)] if len(tones) < len(LETTERS) else "?") if s.on[y, x] else "." for x in range(x0, xs.max() + 1)))
    return rows, s.ox - x0, s.oy - y0


def footprint(pts):
    cells = {(int(math.floor(x + 0.6 * z)), int(math.floor(y + 0.32 * z))) for x, y, z in pts}; xs, ys = [c[0] for c in cells], [c[1] for c in cells]; x0, y0 = min(xs), min(ys)
    grid = [["."] * (max(xs) - x0 + 1) for _ in range(max(ys) - y0 + 1)]
    for x, y in cells: grid[y - y0][x - x0] = "x"
    for r in grid:                                                                       # whole: a hole a pixel wide is filled
        for i in range(1, len(r) - 1):
            if r[i] == "." and r[i - 1] == "x" and r[i + 1] == "x": r[i] = "x"
    return ["".join(r) for r in grid], -x0, -y0


standing, flying = [], []
for look in LOOKS:
    for west in (False, True): standing.append((rows_of(Q.gull(look, west)), None))
for way in range(WAYS):
    for k in range(7):
        s = Q.gull_flying(way * 360 / WAYS, B.BEAT6[k] if k < 6 else 0.27, glide=k == 6); m = s.shadow.__self__; flying.append((rows_of(s), footprint(m.last)))
assert len(tones) <= len(LETTERS), len(tones)
quoted = lambda rows: "[" + ", ".join(f'"{r}"' for r in rows) + "]"
out = ["// Written by tools/mockups/export_gulls.py from finds.py and look_birds_3d.py, as the owner chose them (27 December 2026). Never edited by hand: change the script and run it again. GullArt.cs says what each is.", "", "namespace Game.Art;", "", "public sealed partial class GullArt", "{",
       "    static readonly IReadOnlyDictionary<char, Engine.Graphics.Rgba> pal = new Pal { " + ", ".join("{ '%s', \"%s\" }" % (l, c) for c, l in tones.items()) + " };", ""]
for name, frames in (("standing", standing), ("flying", flying)):
    out += [f"    static readonly BirdArt.Frame[] {name} =", "    ["]
    for (rows, x, y), sh in frames: out.append(f"        new({quoted(rows)}, {x}, {y}" + (f", {quoted(sh[0])}, {sh[1]}, {sh[2]}" if sh else "") + "),")
    out += ["    ];", ""]
out[-1] = "}"
open("src/Game.Client/Art/GullArt.g.cs", "w", newline="\n").write("\n".join(out) + "\n"); print(len(standing), "standing,", len(flying), "on the wing,", len(tones), "tones")
