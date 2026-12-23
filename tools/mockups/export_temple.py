# Writes the temple into the game, from the mock-ups the owner chose on 22 December 2026 ("This is fucking amazing! ... Then implement!"):
#
#   src/Game.Client/Art/TempleDrawings.g.cs             what stands in it, and the waking stone by its parts, as rows of letters
#   src/Game.Client/Art/Terrain/SlabDesigns.g.cs        its floor: slabs from whole to gone, the four signs, the star, channels, sills and the basin, as rows of tones
#
# sanctuary.py, masonry.py, overgrowth.py and waking_stone.py draw them. Run from the repository's root, after tools/check.sh --plain StageShots:
#   python3 -I tools/mockups/export_temple.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import masonry as M  # noqa: E402
import sanctuary as S  # noqa: E402
from glade import *  # noqa: E402,F403
from glade import GLOW, Glade, keeper  # noqa: E402
from film_sanctuary import riser  # noqa: E402
from overgrowth import slab  # noqa: E402
from stone_versions import carved, fist  # noqa: E402
from waking_stone import Pose, cuff_tag, mask_tag, moss_shut  # noqa: E402

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!#$%&()*+,-/:;<=>?@[]^_`{|}~"
HEAD = "// Written by tools/mockups/export_temple.py from the mock-ups the owner chose (22 December 2026). Never edited by hand: change the\n// mock-ups and run the script again."


def hexof(c): return "%02x%02x%02x" % tuple(int(round(float(v))) for v in c)


def drawing(name, sheet, glow=None, box=None, move=(0, 0), note=""):
    """One picture as C#: its foot, its rows, its colours, and which letters shine."""
    ys, xs = np.nonzero(sheet.on)
    x0, y0, x1, y1 = box or (xs.min(), ys.min(), xs.max() + 1, ys.max() + 1)
    seen, rows = {}, []
    for y in range(y0, y1):
        row = ""
        for x in range(x0, x1):
            if not (0 <= y < sheet.on.shape[0] and 0 <= x < sheet.on.shape[1]) or not sheet.on[y, x]: row += "."; continue
            shines = glow is not None and glow.on[y, x]
            k = (hexof((glow if shines else sheet).rgb[y, x]), shines)
            if k not in seen: seen[k] = LETTERS[len(seen)]
            row += seen[k]
        rows.append(row)
    tones, lit = " ".join(ch + c for (c, _), ch in seen.items()), "".join(ch for (_, s), ch in seen.items() if s)
    out = [f"    /// <summary>{note}</summary>"] if note else []
    out += [f"    public static readonly Drawing {name} = new({sheet.ox - x0 + move[0]}, {sheet.oy - y0 + move[1]},", "    ["] + [f'        "{r}",' for r in rows]
    return out + [f'    ], "{tones}", "{lit}");', ""]


def half(sheet, east):
    """One half of a thing two tiles long, its foot at its own tile's middle."""
    out = Sheet(sheet.on.shape[1], sheet.on.shape[0], sheet.ox + (8 if east else -8), sheet.oy)
    out.rgb[:], out.on[:] = sheet.rgb, sheet.on
    cols = np.arange(sheet.on.shape[1]) - sheet.ox
    out.on[:, (cols < 0) if east else (cols >= 0)] = False
    return out


def many(name, items, note):
    """A list of pictures under one name."""
    out, names = [], []
    for k, it in enumerate(items):
        s, g = it if isinstance(it, tuple) else (it, None)
        names.append(f"{name}{k}"); out += drawing(f"{name}{k}", s, g)
    return [f"    // {note}"] + out + [f"    public static Drawing[] {name} => [{', '.join(names)}];", ""]


def amber(sheet, glow):
    """The same lamp with fire in it."""
    s, g = Sheet(sheet.on.shape[1], sheet.on.shape[0], sheet.ox, sheet.oy), Sheet(sheet.on.shape[1], sheet.on.shape[0], sheet.ox, sheet.oy)
    s.rgb[:], s.on[:], g.rgb[:], g.on[:] = sheet.rgb, sheet.on, glow.rgb, glow.on
    for a, b in zip(GLOW, FLAME):
        for q in (s, g): q.rgb[(np.abs(q.rgb - np.array(a)).sum(2) < 1)] = b
    return s, g


def things():
    out = [HEAD, "// ObjectArt.Temple.cs says what each is; StoneArt.cs puts the waking stone together from its parts.", "", "namespace Game.Art;", "", "static class TempleDrawings", "{"]
    out += drawing("Keeper", *keeper(1.0), note="The lamp keeper: two tiles by two, its foot at the middle of its south edge.")
    out += many("Altar", [M.altar(1.0, t) for t in (0.0, 0.06, 0.12, 0.18)], "The altar, three tiles by two, its water falling: four frames.")
    out += many("Pillars", [M.pillar(32, k, n, m) for k, n, m in ((0, 0, 0), (1, 1, 0.7), (2, 2, 0.85), (3, 3, 0), (1, 8, 0.5), (0, 11, 0.4), (2, 12, 0), (3, 13, 0.6))], "Whole pillars, each with one of the four signs.")
    out += many("BrokenPillars", [M.pillar(21, 0, 5, 0.7, True), M.pillar(12, 3, 3, 0.7, True, 0.5), M.pillar(9, 1, 6, 0, True, -0.5), M.pillar(25, 2, 9, 0.8, True, -0.6), M.pillar(13, 3, 12, 0.6, True)], "Pillars that broke.")
    lamp, lit = M.post(1.0)
    out += drawing("Lamp", lamp, lit, note="The temple's lamp on its post.") + drawing("FireLamp", *amber(lamp, lit), note="The same with fire in it.") + drawing("DeadLamp", M.post(0.0)[0], note="The same, out.")
    for kind in M.POTS: out += many("Pot" + kind.capitalize(), [M.pot(kind, 1), M.pot(kind, 2), M.pot(kind, 11, 0.8)], f"The {kind} pot: two turned a little apart, and one with moss on it.")
    out += drawing("PotOfTorches", M.pot_of_torches(), note="A round pot with torches put away in it, none of them lit.")
    out += many("Sherds", [M.sherds(1), M.sherds(2), M.sherds(3, True), M.sherds(4, True)], "What a pot leaves: two of clay, two glazed.")
    out += many("Stones", [M.chunk(12, 8, 5, 0.06, 1, 0.6), M.chunk(11, 8, 6, 0.19, 2), M.chunk(12, 7, 5, 0.94, 3), M.chunk(9, 7, 5, 0.30, 5, 0.7), M.chunk(10, 7, 5, 0.12, 4), M.chunk(11, 8, 5, 0.42, 6)], "Stones out of a wall, as they fell.")
    for n, d in enumerate((M.drum(31, 1), M.drum(31, 2, 0.7))):
        out += drawing(f"DrumWest{n}", half(d, False)) + drawing(f"DrumEast{n}", half(d, True))
    out += ["    // A length of a fallen pillar, over two tiles: its west half and its east, plain and mossy.", "    public static Drawing[] DrumWest => [DrumWest0, DrumWest1];", "    public static Drawing[] DrumEast => [DrumEast0, DrumEast1];", ""]
    p = S.sanctuary()
    stubs = []
    for (x, y) in ((30, 10), (31, 10), (33, 13), (33, 14), (33, 15), (16, 22), (17, 22), (18, 22)):
        s = next(i[2] for i in p.items if i[0] == y * 16 + 16 and i[3] == x * 16 and i[4] == y * 16 and i[2].on.shape == (64, 48))
        q = Sheet(48, 64, s.ox + 8, s.oy + 16); q.rgb[:], q.on[:] = s.rgb, s.on
        stubs.append(q)
    out += many("Stubs", stubs, "Walls that came down in part, by the tile: two running east and falling; three running south, rising; three running east to a door, falling.")
    out += drawing("Coffer", *M.coffer(), note="The temple's chest.") + drawing("CofferOpen", M.coffer(True)[0], note="The same, open.")
    out += many("Thickets", [M.thicket(n) for n in range(3)], "Moss heaped in a way.") + many("ThicketsLow", [M.thicket(n, 0.5) for n in range(3)], "The same, drawing back.")
    out += many("Risers", [riser(24, k) for k in range(4)], "A block of the floor at its full height, each with a sign burning on top. Lower, its foot is under the floor.")
    # the waking stone, by its parts
    faces = [("Asleep", 0, "off"), ("Calm", 0, "calm"), ("Shut", 0, "shut"), ("Cross", 0, "cross"), ("CrackedCross", 1, "cross"), ("CrackedShut", 1, "shut"), ("ChippedCross", 2, "cross"), ("ChippedShut", 2, "shut"), ("HalfCross", 3, "cross"), ("HalfShut", 3, "shut"), ("ShardCross", 4, "cross"), ("ShardShut", 4, "shut"), ("Free", 5, "soft"), ("FreeShut", 5, "off")]
    for name, mask, eyes in faces: out += drawing("Stone" + name, *carved(Pose(rise=1, mask=mask, eyes=eyes, left=None, right=None)), note="The waking stone" + ["", ", its mask cracked", ", a corner of its mask gone", ", half its mask gone", ", a shard of its mask left", ", free"][mask] + f", its eyes {eyes}.")
    c = Canvas(110, 60, 55, 40)
    c.lay((np.abs(c.x + 0.5) < 30) & (c.y <= 0) & (c.y > -8), 3, LAV, 0)
    k = c.of(LAV); moss_shut(c, 1, 1.0); c.ramp[c.ramp == k] = -1
    out += drawing("StoneMoss", c.done()[0], note="The moss that lies over its foot where it goes into the ground.")
    fists = []
    for i in (0, 1):
        for st in (0, 1, 2):
            for burn in (0.0, 0.62):
                c = Canvas(34, 46, 17, 38); fist(c, 0, 0, i, Pose(cuffs=(st, st), warn=(burn, burn)), None); fists.append(c.done())
    out += many("Hands", fists, "Its hands: the west one, then the east; its cuff whole, cracked and gone; and each as it is, then with its sign burning.")
    out += many("CuffTags", [cuff_tag(i, st) for i in (0, 1) for st in (0, 1, 2)], "Its cuffs as the corner of the screen shows them: the west one whole, cracked and gone, then the east one.")
    out += many("MaskTags", [mask_tag(st) for st in range(6)], "And its mask, a piece fewer each time: whole, cracked, a corner gone, half gone, a shard, gone.")
    while out[-1] == "": out.pop()
    out += ["}", ""]
    open("src/Game.Client/Art/TempleDrawings.g.cs", "w").write("\n".join(out))
    print("things", len(out))


# ------------------------------------------------------------------------------------------------------------ the floor

def toned(t, gone=None, water=None, lit=None):
    """Rows of tones, a digit each. Where a slab is gone: `e` earth, `s` earth in a little shade, `d` in deep shade. `w` is where light runs in the floor, `*` a sign that can burn."""
    H, W = t.shape
    a = np.clip(np.round(t), 0, 7).astype(int).astype(str).astype(object)
    if gone is not None and gone.any():
        solid = ~gone
        face = gone & shifted(solid, 0, 1, True)
        dim = gone & ~face & (shifted(solid, 0, 2, True) | shifted(solid, 1, 0, True) | shifted(face, 1, 0))
        soft = gone & ~face & ~dim & (shifted(solid, 0, 3, True) | shifted(solid, 2, 0, True))
        a[gone] = "e"; a[soft] = "s"; a[dim] = "d"; a[face] = "1"
        for y in range(2, H - 2):
            for x in range(1, W - 4):
                w = 2 + int(h(x, y, 72, W) * 2.4)
                if h(x, y, 71, int(t.sum()) % 97) > 0.955 and gone[y - 1:y + 2, x:x + w + 1].all():
                    a[y, x:x + w] = "5"; a[y + 1, x:x + w] = "2"
    if water is not None: a[water] = "w"
    if lit is not None: a[lit] = "*"
    return ["".join(r) for r in a]


def designs(name, items, note):
    out = [f"    /// <summary>{note}</summary>", f"    public static readonly string[][] {name} =", "    ["]
    for rows in items: out += ["        ["] + [f'            "{r}",' for r in rows] + ["        ],"]
    return out + ["    ];", ""]


def floor():
    out = [HEAD, "// SlabLook.cs says how they are laid; TerrainPainter.Slabs.cs lays them. A digit is a tone of the temple's floor, from dark to light; `e`, `s` and `d` bare", "// earth where a slab is gone, open, in a little shade and in deep; `w` where light runs in the floor; `*` a sign of the lock.", "", "namespace Game.Art.Terrain;", "", "static class SlabDesigns", "{"]
    of = lambda w, high, hurt, n, k, **o: [toned(*slab(w * 16, high * 16, hurt(q) if callable(hurt) else hurt, 1000 * k + q * 37 + 5, **o)) for q in range(n)]
    small = []
    for q in range(3):
        t = np.zeros((16, 16), np.float32)
        for j in (0, 1):
            for i in (0, 1): t[j * 8:j * 8 + 8, i * 8:i * 8 + 8] = slab(8, 8, 0, 700 + q * 9 + i + j * 2)[0]
        small.append(toned(t))
    out += designs("Whole", of(1, 1, 0.0, 10, 1), "A slab to a tile.") + designs("Cracked", of(1, 1, 0.3, 8, 2), "One with a crack across it.") + designs("Small", small, "Four small ones to a tile.")
    out += designs("Wide", of(2, 1, 0.0, 4, 3) + of(2, 1, 0.3, 2, 4), "One slab over two tiles side by side.") + designs("Long", of(1, 2, 0.0, 4, 5) + of(1, 2, 0.3, 2, 6), "One over two tiles down.") + designs("Great", of(2, 2, 0.0, 3, 7) + of(2, 2, 0.3, 2, 8), "One over four.")
    out += designs("Broken", of(1, 1, lambda q: 0.40 + 0.028 * q, 8, 9), "Slabs in pieces, some of them gone.") + designs("Ruined", of(1, 1, lambda q: 0.70 + 0.034 * q, 8, 10), "Slabs of which little is left.")
    signs = []
    for k in range(4):
        t, lit = np.zeros((16, 16), np.float32), np.zeros((16, 16), bool)
        for y in range(16):
            for x in range(16):
                d = min(x, y, 14 - x, 14 - y)
                v = {0: 5.0 if y == 0 or x == 0 else 2.6, 1: 4.2, 2: 1.4 if (y == 2 or x == 2) else 4.6}.get(d, 2.8) if x < 15 and y < 15 else 1.3
                if d >= 3:
                    if sign(k, x - 7, y - 7): lit[y, x] = True
                    elif sign(k, x - 8, y - 8): v = 4.4
                t[y, x] = v
        signs.append(toned(t, lit=lit))
    out += designs("Signs", signs, "The four signs of the lock: a leaf, a sun, a hand, a fork.")
    class P: pass
    p = P(); p.H, p.W = 36 * 16, 41 * 16
    p.yy, p.xx = np.mgrid[0:p.H, 0:p.W]
    p.inside, p.area = {(x, y) for x in range(41) for y in range(36)}, lambda t: np.ones((p.H, p.W), bool)
    T, gone = np.zeros((p.H, p.W), np.float32), np.zeros((p.H, p.W), bool)
    for ty in range(S.CY - 3, S.CY + 4):
        for tx in range(S.CX - 3, S.CX + 4): T[ty * 16:ty * 16 + 16, tx * 16:tx * 16 + 16] = slab(16, 16, 0, tx * 31 + ty)[0]
    S.medallion(p, T, gone)
    out += designs("Star", [toned(T[(S.CY - 3) * 16:(S.CY + 4) * 16, (S.CX - 3) * 16:(S.CX + 4) * 16])], "The star in the middle of the lock, seven tiles by seven.")
    ways = []
    for (x, y) in ((S.STREAM[3]), (S.STREAM[0])):
        S.channel(p, T, gone, x, y)
        q = T[y * 16:y * 16 + 16, x * 16:x * 16 + 16]; m = np.zeros((16, 16), bool)
        if (x, y) in S.STREAM[:2]: m[:, 6:10] = True
        else: m[6:10, :] = True
        ways.append(toned(q, water=m))
    out += designs("Channels", ways, "Where the light runs in the floor: across, and down.")
    q = np.zeros((16, 16), np.float32)
    q[:, :] = 4.3; q[:, 0] = 5.2; q[:, 2] = 2.2; q[:, 3] = 5.0; q[:, 11] = 2.4; q[:, 12] = 5.0; q[:, 14] = 2.8; q[:, 15] = 1.5; q[15, :] = 1.6; q[0, 1:14] += 0.6
    out += designs("Sills", [toned(q), toned(q.T)], "A sill between two rooms: one that runs down, one that runs across.")
    while out[-1] == "": out.pop()
    # the basin has the lamps' and the walls' colours too, so it is a picture
    s = S.sanctuary(); x0, y0 = S.BASIN[0] * 16, S.BASIN[1] * 16
    clean = Sheet(48, 48, 0, 0); b = P(); b.img, b.H, b.W = np.zeros((s.H, s.W, 3), np.float32), s.H, s.W
    S.basin(b); clean.rgb[:], clean.on[:] = b.img[y0:y0 + 48, x0:x0 + 48], True
    out += [""] + drawing("Basin", clean, note="The basin, three tiles by three.")
    while out[-1] == "": out.pop()
    out += ["}", ""]
    open("src/Game.Client/Art/Terrain/SlabDesigns.g.cs", "w").write("\n".join(out))
    print("floor", len(out))


if __name__ == "__main__":
    os.chdir(REPO)
    things(); floor()
