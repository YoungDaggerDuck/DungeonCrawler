# Writes the keepers' house into the game, from the mock-ups the owner chose on 23 December 2026 ("I like 1 and 2. Keep those!", "Then implement!"):
#
#   src/Game.Client/Art/HouseDrawings.g.cs     the flower in the floor of its hall, asleep, lit by each room, and its hatch; the sun under the sand; the bottom of the court and its kerb; the murals; the mirror as it turns; the lid
#   src/Game.Sim/Content/KeepersPlan.cs        the house as a map: its ground, what stands there, its moss, and what grows where the daylight has been
#
# keepers.py and murals.py draw them. Run from the repository's root, after tools/mockups/stage_maps.py keepers and tools/check.sh --plain StageShots:
#   python3 -I tools/mockups/export_house.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import murals as U  # noqa: E402
import keepers as K  # noqa: E402
from export_temple import drawing, many  # noqa: E402
from kit import h  # noqa: E402
from stonework import Sheet  # noqa: E402

HEAD = "// Written by tools/mockups/export_house.py from the mock-ups the owner chose (23 December 2026). Never edited by hand: change the\n// mock-ups and run the script again. KeepersArt.cs says what each is."


def sheet(img, on, ox=0, oy=0):
    s = Sheet(img.shape[1], img.shape[0], ox, oy); s.rgb[:], s.on[:] = np.round(img), on; return s


def differs(a, b, on): return on & (np.abs(a - b).sum(2) > 1)


def pictures():
    out = [HEAD, "", "namespace Game.Art;", "", "static class HouseDrawings", "{"]
    yy, xx = np.mgrid[0:144, 0:144]; mid = 71.5; whole = (0, 0, 144, 144)
    bloom = lambda **k: U.bloomfloor(xx, yy, mid, mid, **k)
    base, on, _ = bloom()
    out += drawing("Bloom", sheet(base, on), box=whole, note="The flower in the floor of the hall, asleep: nine tiles across.")
    rooms = ("leaf", "sun", "root")
    for name in rooms:
        lit, _, g = bloom(awake={name: 1.0})
        out += drawing("Bloom" + name.capitalize(), sheet(lit, differs(lit, base, on)), box=whole, note=f"What of it the {dict(leaf='garden', sun='room of the sun', root='water court')[name]} lights.")
    every = {n: 1.0 for n in rooms}
    full, _, _ = bloom(awake=every); some = base.copy()
    for name in rooms: q, _, _ = bloom(awake={name: 1.0}); d = differs(q, base, on); some[d] = q[d]
    out += drawing("BloomWhole", sheet(full, differs(full, some, on)), box=whole, note="What lights once all three are awake: the pale petal by the door, and the ribs between.")
    box = (54, 54, 90, 90); hatch = []
    for o in (0.2, 0.45, 0.7, 1.0): w, _, g = bloom(awake=every, open_=o, power=1.0); r = np.hypot(xx - mid, yy - mid) < 15.4; hatch.append((o, w, r, g))
    names = []
    for k, (o, w, r, g) in enumerate(hatch): names.append(f"Hatch{k}"); out += drawing(f"Hatch{k}", sheet(w, r), sheet(w, r & (g > 0.5)), box=box)
    out += ["    /// <summary>The blades in its middle as they draw aside: four frames, and light under them.</summary>", f"    public static Drawing[] Hatch => [{', '.join(names)}];", ""]
    dark, son, _ = U.sunfloor(xx, yy, mid, mid); lit, _, g = U.sunfloor(xx, yy, mid, mid, lit=1.0); box = (24, 24, 120, 120)
    out += drawing("Sun", sheet(dark, son), box=box, note="The sun in the floor of its room, that lies under the sand.") + drawing("SunLit", sheet(lit, son & (g > 0.2)), box=box, note="The same alight: what of it shines.")
    # the court: a room of eleven tiles by five, its corners cut, an island of three by three and the way to it
    class P: pass
    p = P(); p.H, p.W = 37 * 16, 47 * 16; p.yy, p.xx = np.mgrid[0:p.H, 0:p.W]; p.img = np.zeros((p.H, p.W, 3), np.float32)
    def area(tiles):
        m = np.zeros((p.H, p.W), bool)
        for x, y in tiles: m[y * 16:y * 16 + 16, x * 16:x * 16 + 16] = True
        return m
    p.area = area; p.stone, p.gone = np.ones((p.H, p.W), bool), np.zeros((p.H, p.W), bool)
    p.floor = {(x, y) for x in range(17, 30) for y in range(4, 11)}
    K.pool(p)
    x0, y0, x1, y1 = 17 * 16, 4 * 16, 30 * 16, 11 * 16; cut = (slice(y0, y1), slice(x0, x1)); m = p.water[cut]
    out += drawing("CourtFloor", sheet(p.bottom[cut] * 1.0, m), box=(0, 0, x1 - x0, y1 - y0), note="The bottom of the court's water, from the corner of the tile north-west of it: waves, and two long fish round the island.")
    kerb = (p.img[cut].sum(2) > 0) & ~m
    out += drawing("CourtKerb", sheet(p.img[cut], kerb), box=(0, 0, x1 - x0, y1 - y0), note="The kerb round it, and round the island.")
    out += drawing("CourtWay", sheet(p.wayimg[9 * 16:10 * 16, 23 * 16:24 * 16], np.ones((16, 16), bool)), box=(0, 0, 16, 16), note="The stones of the way to the island, that come up as the water sinks.")
    for name, seed, gone in (("leaf", 1, 0.06), ("sun", 2, 0.09), ("root", 3, 0.05)):
        s, _ = U.KINDS[name](seed, gone, 0.0); _, g = U.KINDS[name](seed, gone, 1.0)
        both = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); both.rgb[:], both.on[:] = np.round(s.rgb), s.on
        lit = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); lit.rgb[:], lit.on[:] = np.round(g.rgb), g.on & s.on
        out += drawing("Mural" + name.capitalize(), both, note="A mural, asleep.") + drawing("Mural" + name.capitalize() + "Lit", lit, note="What of it shines once its room is awake.", box=box_of(both), move=(0, 0))
    turns = [K.glass(-1.42 + k * np.pi / 8) for k in range(16)]
    out += many("Glass", turns, "The mirror, by which way it sends the daylight: a sixteenth of a turn each, the first onto the mural.")
    out += drawing("Lid", K.lid(), note="The stone that stops the grate in the room of the sun.")
    while out[-1] == "": out.pop()
    open("src/Game.Client/Art/HouseDrawings.g.cs", "w").write("\n".join(out + ["}", ""]))
    print("pictures", len(out))


def box_of(s):
    ys, xs = np.nonzero(s.on); return xs.min(), ys.min(), xs.max() + 1, ys.max() + 1


# ------------------------------------------------------------------------------------------------------------ the map

def plan():
    rows = open("tools/mockups/stages/keepers.layers").read().split("\n\n")[0].split("\n")
    H, W = len(rows), len(rows[0]); src = [list(r) for r in rows]
    class P: pass
    p = P(); p.floor = {(x, y) for y in range(H) for x in range(W) if src[y][x] in "xv"}; p.wall = {(x, y) for y in range(H) for x in range(W) if src[y][x] in "wv"}; p.ruin = {(x, y) for y in range(H) for x in range(W) if src[y][x] == "v"}
    p.inside = {t for t in p.floor if t[1] <= 23}
    g = [["."] * W for _ in range(H)]; t = [["."] * W for _ in range(H)]; moss = [["."] * W for _ in range(H)]
    cx, cy = K.CX, K.CY
    for y in range(H):
        for x in range(W):
            c = src[y][x]
            if c == "e": g[y][x] = "W"
            elif c == ".": g[y][x] = "G"
            elif c == "w": g[y][x] = "T"
            elif c in "xv":
                a = K.hurt_at(p, x, y); g[y][x] = "z" if a > 0.66 else "y" if a > 0.34 else "x"
                if y > 23: g[y][x] = "q" if h(x, y, 77) < 0.4 else "p"
    for (x, y) in K.POOL - K.ISLE: g[y][x] = "w"
    for (x, y) in K.CAUSE: g[y][x] = "u"
    for (x, y) in K.BEDS: g[y][x] = "^"
    for (x, y) in K.RUNS["leaf"]: g[y][x] = ">"
    for (x, y) in K.RUNS["sun"]: g[y][x] = "<"
    for (x, y) in K.RUNS["root"]: g[y][x] = "v"
    for x in range(cx - 4, cx + 5):                                                    # under the flower the floor is whole
        for y in range(cy - 4, cy + 5): g[y][x] = "x"
    g[cy][cx] = "*"; g[17][41] = "T"
    for y in range(31, H): g[y][23] = "G"
    g[H - 1][23] = "+"; g[32][23] = "@"
    def put(c, *at):
        for (x, y) in at: assert t[y][x] == ".", (x, y); t[y][x] = c
    put("K", (19, 15), (26, 15)); put("D", (20, 15), (19, 14), (20, 14), (27, 15), (26, 14), (27, 14))
    put("I", (21, 25), (25, 25)); put("i", (21, 29), (25, 29)); put("[", (27, 26)); put("]", (28, 26))
    put("l", (20, 4), (26, 4), (20, 25), (26, 25)); put("n", (33, 15), (40, 15))
    put("4", (10, 14)); put("5", (37, 14)); put("6", (23, 4)); put("7", (8, 14), (9, 14), (11, 14), (35, 14), (36, 14), (38, 14), (21, 4), (22, 4), (24, 4), (25, 4))
    put("3", (9, 18)); put("2", (37, 18)); put("1", (23, 11)); put("$", (23, 7))
    put("c", (33, 21)); put("U", (34, 21), (29, 4), (19, 21)); put("a", (13, 16), (28, 4)); put("V", (6, 14), (17, 4), (27, 21)); put("J", (35, 20))
    put("s", (41, 20), (39, 21), (40, 19), (42, 21), (38, 21), (5, 13), (18, 24), (21, 24), (41, 19), (4, 14)); put("8", (37, 22)); put("9", (38, 22)); put("0", (5, 15)); put("(", (19, 23)); put(")", (20, 23))
    put("B", (6, 18)); put("F", (7, 17), (6, 16))
    for (x, y) in p.inside - set(K.RUNS["leaf"]) - set(K.RUNS["sun"]) - set(K.RUNS["root"]) - K.POOL - K.BEDS:
        if max(abs(x - cx), abs(y - cy)) <= 4 or (33 <= x <= 40 and 14 <= y <= 21): continue
        k = K.grown_at(p, x, y)
        if k > 0.24: moss[y][x] = str(int(np.clip(1 + (k - 0.24) * 9, 1, 6)))
    # where the daylight wakes what grows: from the mirror, by which eighth of its turn passes over it
    kinds = dict(sunburst="flowers-peach", starbloom="flowers-white", veilorchid="flowers-violet", nightshade="blue-spikes", lotus="flowers-pink", bloodthorn="flowers-magenta", dewbud="flowers")
    grows, seen = [], set()
    for (fx, fy, kind) in K.GROWS:
        x, y = int(fx), int(np.ceil(fy)) - 1
        if (x, y) in seen or t[y][x] != "." or g[y][x] != "^": continue
        seen.add((x, y)); a = np.arctan2(y - 18, x - 9) + 1.42
        a = a % (2 * np.pi); step = int(np.ceil(a / (np.pi / 4) - 0.02))                     # the turn after which the light has passed it
        grows.append((x - cx, y - cy, kinds[kind], min(step, 5)))
    text = lambda a: "".join('        "%s",\n' % "".join(r) for r in a)
    out = '''// The keepers' house as a map (milestone 20, decision 0126): its rock, its walls and floors; what stands there; its moss; and what grows where the daylight has been. Written by tools/mockups/export_house.py from the owner's choice
// of the mock-ups (tools/mockups/keepers.py). What the letters mean is in Structures.Keepers.cs.

namespace Game.Content;

public static class KeepersPlan
{
    internal static readonly string[] Rows =
    [
%s    ];

    internal static readonly string[] Things =
    [
%s    ];

    internal static readonly string[] Moss =
    [
%s    ];

    /// <summary>What the daylight wakes in the garden: where from the middle of the hall, which flower, and how many turns the mirror still has to go as the light comes to it.</summary>
    public static readonly (int X, int Y, string Flower, int Turn)[] Grows =
    [
%s    ];
}
''' % (text(g), text(t), text(moss), "".join('        (%d, %d, "%s", %d),\n' % q for q in sorted(grows, key=lambda q: -q[3])))
    open("src/Game.Sim/Content/KeepersPlan.cs", "w").write(out)
    print(out[out.index("Rows"):])


if __name__ == "__main__":
    pictures(); plan()
