# Writes what lies along the shore into the game (decision 0168), from the drawings the owner chose on 27 December 2026 ("Let's proceed with all"; "Bottle perfect! New anchor B firm! Clam a and c good!"):
#
#   src/Game.Client/Art/FindDrawings.g.cs       the finds as they lie in the sand and in the shallows (finds.py), the lamps made of glass floats and the jelly out of its jar (treasure.py)
#   src/Game.Client/Art/ItemArt.Shore.g.cs      what they give, as it lies in a slot of the bag, sixteen pixels each way (treasure.py)
#
# A find is written as three pictures with one corner: itself with the sand that lies before it, the sand behind it, and its shade, which lies on the sand before it too.
#
# Run from the repository's root:
#   python3 -W ignore tools/mockups/export_finds.py [sheet.png]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import finds as Q  # noqa: E402
import treasure as T  # noqa: E402
from export_temple import drawing  # noqa: E402
from kit import Sheet  # noqa: E402

HEAD = "// Written by tools/mockups/export_finds.py from finds.py and treasure.py, as the owner chose them (27 December 2026). Never edited by hand: change the\n// script and run it again. ObjectArt.Finds.cs says what each is."
LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789+*/=<>!?;:~@#$%&|"
OPEN = (0.0, 0.16, 0.34, 0.56, 0.78, 1.0)                                          # how far a clam is open, picture by picture
out, seen = [HEAD, "", "namespace Game.Art;", "", "static class FindDrawings", "{"], []


def fewer(s, most=60):
    """No more colours than there are letters: the two nearest each other become one, the rarer giving way, until they fit."""
    on = np.argwhere(s.on); tones, at, many = np.unique(np.round(s.rgb[s.on]).astype(int), axis=0, return_inverse=True, return_counts=True); at = at.ravel(); keep = tones.astype(float); many = many.astype(float); to = np.arange(len(tones))
    live = list(range(len(tones)))
    while len(live) > most:
        a = keep[live]; d = ((a[:, None] - a[None]) ** 2).sum(-1) * np.minimum(many[live][:, None], many[live][None]) ** 0.5; np.fill_diagonal(d, 1e18); i, j = np.unravel_index(np.argmin(d), d.shape); i, j = live[i], live[j]
        if many[i] < many[j]: i, j = j, i
        many[i] += many[j]; to[to == j] = i; live.remove(j)
    for (r, c), k in zip(on, at): s.rgb[r, c] = keep[to[k]]
    return s


def shade(name, mask, box):
    """A shade as rows, '#' where it lies."""
    x0, y0 = box; ys, xs = np.nonzero(mask); return [f"    static readonly string[] {name} =", "    ["] + ['        "' + "".join("#" if 0 <= x < mask.shape[1] and mask[y, x] else "." for x in range(x0, xs.max() + 1)) + '",' for y in range(y0, ys.max() + 1)] + ["    ];", ""]


def find(name, s, ground=True):
    """One find: what is seen of it, the sand behind it, its shade."""
    o = Q.dressed(s) if ground else s; fewer(o); masks = [o.on] + ([o.back.on] if getattr(o, "back", None) is not None else []) + ([o.cast] if o.cast is not None else [])
    x0, y0 = min(np.nonzero(m)[1].min() for m in masks if m.any()), min(np.nonzero(m)[0].min() for m in masks if m.any()); x1, y1 = max(np.nonzero(m)[1].max() for m in masks[:2] if m.any()) + 1, max(np.nonzero(m)[0].max() for m in masks[:2] if m.any()) + 1
    out.extend(drawing(name + "Itself", o, box=(x0, y0, x1, y1))); behind = getattr(o, "back", None) is not None and o.back.on.any()
    if behind: out.extend(drawing(name + "Behind", o.back, box=(x0, y0, x1, y1)))
    if o.cast is not None: out.extend(shade(name + "Shade", o.cast, (x0, y0)))
    out.extend([f"    public static readonly FindDrawing {name} = new({name}Itself, {name + 'Behind' if behind else 'null'}, {name + 'Shade' if o.cast is not None else 'null'});", ""]); seen.append(s)


def on_the_ground(name, lying, standing):
    """A find that lies flat, with something that stands by it: all of the first is ground, with the sand about it; both throw their shade on the sand, and not on the first itself."""
    W, H, ox, oy = 104, 76, 52, 52; g = Q.dressed(lying); flat, up = Sheet(W, H, ox, oy), Sheet(W, H, ox, oy); flat.on[:] = up.on[:] = False; dark = np.zeros((H, W), bool)
    def lay(on, part, to=None):
        for y, x in zip(*np.nonzero(on)): a, b = y - part.oy + oy, x - part.ox + ox; (dark if to is None else to.on)[a, b] = True; to is None or to.rgb.__setitem__((a, b), part.rgb[y, x])
    for part in (g.back, g):
        if part is not None: lay(part.on, part, flat)
    for part in (g, standing):
        if part.cast is not None: lay(part.cast, part)
    for y, x in zip(*np.nonzero(g.on)): dark[y - g.oy + oy, x - g.ox + ox] = False
    if getattr(standing, "back", None) is not None: lay(standing.back.on, standing.back, flat)
    lay(standing.on, standing, up); fewer(flat); masks = (flat.on, up.on, dark); x0, y0 = min(np.nonzero(m)[1].min() for m in masks if m.any()), min(np.nonzero(m)[0].min() for m in masks if m.any()); x1, y1 = max(np.nonzero(m)[1].max() for m in masks[:2]) + 1, max(np.nonzero(m)[0].max() for m in masks[:2]) + 1
    out.extend(drawing(name + "Itself", up, box=(x0, y0, x1, y1))); out.extend(drawing(name + "Behind", flat, box=(x0, y0, x1, y1))); out.extend(shade(name + "Shade", dark, (x0, y0)))
    out.extend([f"    static readonly FindDrawing {name} = new({name}Itself, {name}Behind, {name}Shade);", ""]); seen.append(lying)


def finds(name, items, note, ground=True):
    if note: out.append(f"    // {note}")
    for k, s in enumerate(items): find(f"{name}{k}", s, ground)
    out.extend([f"    public static readonly FindDrawing[] {name} = [{', '.join(f'{name}{k}' for k in range(len(items)))}];", ""])


def pictured(pic):
    """A picture told as {(row, column): colour} from its foot, on a sheet."""
    s = Sheet(64, 64, 32, 48); s.on[:] = False
    for (r, c), t in pic.items(): s.on[r + 48, c + 32] = True; s.rgb[r + 48, c + 32] = t
    return s


SWINGS = (16, 42, 72)
CHEST = lambda **how: [Q.chest(**how)] + [Q.chest(swing=k, **how) for k in SWINGS] + [Q.chest(True, **how)] + [Q.chest(swing=k, bare=True, **how) for k in SWINGS] + [Q.chest(True, True, **how)]
finds("Chest", CHEST(), "A chest as it stands in sand: shut, its lid on the way up three times, and open, with what shines in it; then those four with nothing that does.")
finds("Captain", CHEST(captain=True), "The captain's own, from under a cross.")
finds("ChestIndoors", CHEST(clean=True), "And both as they stand on any other ground, with no sand about them.", ground=False)
finds("CaptainIndoors", CHEST(captain=True, clean=True), "", ground=False)
finds("Cask", [Q.cask()], "A cask.")
finds("Bottle", [Q.bottle()], "A letter in a bottle.")
flying = Q.dressed(Q.flag()); fewer(flying); out.append("    // The cross, and the hole one digs there, three times: all of it lies in the sand, and one walks over it; what stands is its flag.")
for k, lying in enumerate((Q.cross(), Q.pit(1), Q.pit(2), Q.pit(3))): on_the_ground(f"Cross{k}", lying, flying)
out.extend(["    public static readonly FindDrawing[] Cross = [Cross0, Cross1, Cross2, Cross3];", ""])
finds("Conch", [Q.conch()], "A great shell.")
finds("Net", [Q.floats()], "A net with its glass floats.")
finds("Boat", [Q.boat()], "An old boat.")
finds("Anchor", [Q.anchor()], "An anchor.")
finds("Drift", [Q.driftwood(0, k) for k in range(3)], "Trunks the sea has bleached.")
for look, name in (("coral", "Coral"), ("royal", "Violet")):
    for pearl, more in ((True, "Clam"), (False, "Bare")):
        names = []
        for k, o in enumerate(OPEN):
            if k == 0 and not pearl: names.append(f"{name}Clam0"); continue                # shut, one cannot tell
            s = Q.clam(look, o, pearl); above, under = Q.waded(s); fewer(above); fewer(under); both = s.on; box = (int(np.nonzero(both)[1].min()), int(np.nonzero(both)[0].min()), int(np.nonzero(both)[1].max()) + 1, int(np.nonzero(both)[0].max()) + 1)
            names.append(f"{name}{more}{k}"); out.extend(drawing(f"{name}{more}{k}Above", above, box=box)); out.extend(drawing(f"{name}{more}{k}Under", under, box=box)); out.extend([f"    static readonly FindDrawing {name}{more}{k} = new({name}{more}{k}Above, {name}{more}{k}Under, null);", ""]); seen.append(s)
        out.extend([f"    /// <summary>The {look if look == 'coral' else 'violet'} clam {'with its pearl' if pearl else 'whose pearl has been taken'}, from shut to open: what of it is above the water, and what is under it.</summary>", f"    public static readonly FindDrawing[] {name}{more} = [{', '.join(names)}];", ""])
s = Q.clam("coral", 1.0); px, py = s.pearl
out.extend([f"    /// <summary>Where the pearl's middle is while a clam is open, from the clam's foot; and how far each picture of a clam is open.</summary>", f"    public const double PearlX = {px:.2f}, PearlY = {py:.2f};", f"    public static readonly double[] ClamOpen = [{', '.join(str(o) for o in OPEN)}];", ""])
lamps = []
for c, name in (("green", "LampGreen"), ("amber", "LampAmber"), ("blue", "LampBlue")):
    pic, shine = T.lamp(c); s = pictured(pic); g = Sheet(64, 64, 32, 48); g.on[:] = False
    for (r, k) in shine: g.on[r + 48, k + 32] = True; g.rgb[r + 48, k + 32] = pic[(r, k)]
    lamps.append(name); out.extend(drawing(name, s, g)); seen.append(s)
out.extend(["    /// <summary>A lamp of a glass float: green, amber, blue.</summary>", f"    public static readonly Drawing[] Lamps = [{', '.join(lamps)}];", ""])
crabs = []
for k, name in enumerate(("CrabStands", "CrabSteps", "CrabThreatens")): s = Q.crab(k); crabs.append(name); out.extend(drawing(name, s)); seen.append(s)
out.extend(["    /// <summary>A crab of the shore: standing, in the middle of a step, and with its claws up.</summary>", f"    public static readonly Drawing[] Crab = [{', '.join(crabs)}];", ""])
for k in range(8): s = pictured(T.jelly(k / 8.0)); out.extend(drawing(f"Jelly{k}", s, s)); seen.append(s)
out.extend(["    /// <summary>The jelly out of its jar, once round: its bell draws together and opens. All of it shines.</summary>", f"    public static readonly Drawing[] Jelly = [{', '.join(f'Jelly{k}' for k in range(8))}];"])


def boardwalk(w=96, h=48, seed=5):
    """Boards of driftwood, laid as one lays them over sand: across, of every length and breadth, their upper edge worn pale, a dark thread between them, a nail near each end, a knot here and there. Rows of digits into the wood's tones, that come round again."""
    r = np.random.default_rng(seed); t = np.full((h, w), 4); y = 0; highs = [5, 6, 5, 7, 5, 6, 7, 7]; joints = [7, 31, 17, 41, 3, 27, 14, 36]
    for k, high in enumerate(highs):
        ends = sorted([joints[k] * 2, (joints[k] * 2 + 42 + int(r.integers(0, 12))) % w]); own = [(0, 1, 0, -1, 0, 1, 0, 0)[(k * 3 + q * 5) % 8] for q in range(2)]
        for x in range(w):
            which = 0 if ends[0] <= x < ends[1] else 1; base = 4 + (own[which] > 0) * 1 - (own[which] < 0) * 1
            for j in range(high):
                grain = math.sin(x * 0.23 + j * 2.1 + k * 1.9) + 0.7 * math.sin(x * 0.61 - j * 1.3 + k); v = base + (grain > 1.05) - (grain < -1.05)
                if j == 0: v = base + 1 + (math.sin(x * 0.4 + k * 2) > 0.7)
                if j == high - 2: v = base - 1
                if j == high - 1: v = 1 if (x + k) % 13 else 2
                t[y + j, x] = min(max(v, 1), 6)
        for e in ends:
            t[y:y + high - 1, e] = 1; t[y:y + high - 1, (e + 1) % w] = np.minimum(t[y:y + high - 1, (e + 1) % w] + 1, 6)
            for q in (3, -3): t[y + high // 2, (e + q) % w] = 1; t[y + high // 2 - 1, (e + q) % w] = min(base + 1, 6)
        if k % 3 == 1:                                                                                             # a knot
            x = (ends[0] + 11) % w
            for (dx, dy, v) in ((0, 0, 1), (1, 0, 2), (-1, 0, 2), (0, 1, 2), (0, -1, 3), (2, 0, 3), (-2, 0, 3), (1, -1, 3), (-1, 1, 3)): t[y + min(max(high // 2 + dy, 0), high - 2), (x + dx) % w] = v
        y += high
    return t


import math  # noqa: E402
walk = boardwalk(); out.extend(["", "    /// <summary>Boards of driftwood (TerrainLooks.Floor): rows of digits into their wood's tones, that come round again.</summary>", "    public static readonly string[] Boardwalk =", "    ["] + ['        "' + "".join(str(v) for v in row) + '",' for row in walk] + ["    ];"])
out.extend(["}", ""]); open("src/Game.Client/Art/FindDrawings.g.cs", "w", newline="\n").write("\n".join(out))

ITEMS = [("SeaLetter", "letter"), ("FloatGreen", "float green"), ("FloatAmber", "float amber"), ("FloatBlue", "float blue"), ("OldIron", "iron"), ("Driftwood", "driftwood"), ("Pearl", "pearl"), ("MoonPearl", "moon pearl"), ("CaptainsHat", "hat"), ("Cutlass", "cutlass"), ("Harpoon", "harpoon"),
         ("CaptainsCompass", "compass"), ("JellyJar", "jelly"), ("GullWhistle", "whistle"), ("CrabClaw", "claw b"), ("SeaChart", "chart"), ("ShellHorn", "horn"), ("PearlString", "string"), ("MoonPendant", "pendant"), ("LampGreen", "lamp green"), ("LampAmber", "lamp amber"), ("LampBlue", "lamp blue"),
         ("CopperOre", "copper ore"), ("TinOre", "tin ore"), ("SilverOre", "silver ore"), ("ShipBiscuit", "biscuit"), ("PiratesGun", "gun"), ("Bullets", "bullets"), ("SeaChest", "chest"), ("CaptainsChest", "chest captain")]
rows_, drawn = ["// What the shore gives, as it lies in a slot of the bag (decision 0168). Written by tools/mockups/export_finds.py from treasure.py. Never edited by hand.", "// ItemArt.cs is the hub.", "", "using Engine.Graphics;", "", "namespace Game.Art;", "", "public static partial class ItemArt", "{"], []
for name, what in ITEMS:
    im = Q.little_chest("captain" in what) if what.startswith("chest") else T.icon(what); drawn.append(im); letters, rows = {}, []; high = 1 + max(max(r for r, _ in im), 15)
    for r in range(high):
        row = ""
        for c in range(16): t = im.get((r, c)); row += "." if t is None else letters.setdefault("#%02x%02x%02x" % tuple(int(v) for v in t), LETTERS[len(letters)])
        rows.append(row)
    rows_ += ["    internal static PixelCanvas %s() => Sprites.Sprite(" % name, "    ["] + ['        "%s",' % q for q in rows] + ["    ], new Pal { " + ", ".join("{ '%s', \"%s\" }" % (ch, c) for c, ch in letters.items()) + " });", ""]
rows_[-1] = "}"; open("src/Game.Client/Art/ItemArt.Shore.g.cs", "w", newline="\n").write("\n".join(rows_) + "\n"); print(len(seen), "pictures and", len(ITEMS), "items")
if len(sys.argv) > 1:
    from PIL import Image
    im = np.zeros((22, 20 * len(drawn), 3), np.uint8); im[:] = (38, 33, 46)
    for k, q in enumerate(drawn):
        for (r, c), t in q.items():
            if 0 <= r < 20 and 0 <= c < 16: im[r + 2, 20 * k + 2 + c] = t
    Image.fromarray(im).resize((im.shape[1] * 4, 88), 0).save(sys.argv[1])
