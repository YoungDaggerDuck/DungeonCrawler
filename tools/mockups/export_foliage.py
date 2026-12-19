# Writes the meadow's smaller things and its flowers, as the owner chose them on 19 December 2026 ("This is so fucking good! Implement in
# game"), into the game as code: src/Game.Client/Art/ObjectArt.Foliage.g.cs (decision 0091). Each design is a mock-up of
# look_foliage.py's second round, or the same made again from moved seeds (more versions of a design the owner chose, so
# that a field of them is no row of copies): its colours, its picture's rows and its ground's rows (the earth and
# pebbles painted with the ground under it), and where its tile is in them. Its shadow is not here: the light casts it
# in the game, from the picture (ObjectArt.Cast). Run it again when the mock-ups change; never edit the file it writes.
#
#   python3 -I tools/mockups/export_foliage.py           writes the file, and build/mockups/foliage/exported.png

import importlib.util
import os
import string
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


f = load_module("look_foliage")
fl = load_module("look_flowers")
tg = load_module("look_tallgrass")
rk = load_module("look_rock")
CHARS = string.ascii_letters + string.digits + "!#$%&*+-:;<=>?@^_~"

# What each kind of the game is drawn as: (group, mock-up's name, seed shift). A kind's group says which of its
# designs go together by a slow field (rocks: grey, warm, mossy) or by nothing (0 for all).
KINDS = {
    # The owner's rocks (decision 0097; 19 December 2026, from their own drawing, look_rock.py: "Amazing! Let's try to
    # implement these"): one colouring, lavender with no blue, ten models; the smallest three lie as pebbles.
    "Boulder": [(0, "rock-yours", "r"), (0, "rock-wide slab", "r"), (0, "rock-tall", "r"), (0, "rock-leaning", "r"),
                (0, "rock-broad", "r"), (0, "rock-big", "r"), (0, "rock-two", "r")],
    "Pebbles": [(0, "rock-pebble", "r"), (0, "rock-small", "r"), (0, "rock-three", "r")],
    # The flowers are the owner's eight single blooms (look_flowers.py; 19 December 2026, 15:01: "1, 2 can be meadow flowers!
    # Rest elsewhere in game"), a species to a kind, each drawn four ways ("v" and its variant): the starbloom and the
    # sunburst are the meadow's; the others' kinds grow elsewhere, and the lanternflower is kept for a place of its own.
    "Flowers": [(0, "sunburst", "v0"), (0, "sunburst", "v1"), (0, "sunburst", "v2"), (0, "sunburst", "v3")],
    # The starbloom small (the owner, 15:28: "Try meadow with small ones!"), whitened (15:33: "whiten it up a tad").
    "WhiteFlowers": [(0, "starbloom-small-white", "v0"), (0, "starbloom-small-white", "v1"), (0, "starbloom-small-white", "v2"), (0, "starbloom-small-white", "v3")],
    "PinkFlowers": [(0, "veilorchid", "v0"), (0, "veilorchid", "v1"), (0, "veilorchid", "v2"), (0, "veilorchid", "v3")],
    "VioletFlowers": [(0, "nightshade", "v0"), (0, "nightshade", "v1"), (0, "nightshade", "v2"), (0, "nightshade", "v3")],
    "MagentaFlowers": [(0, "bloodthorn", "v0"), (0, "bloodthorn", "v1"), (0, "bloodthorn", "v2"), (0, "bloodthorn", "v3")],
    "PeachFlowers": [(0, "dewbud", "v0"), (0, "dewbud", "v1"), (0, "dewbud", "v2"), (0, "dewbud", "v3")],
    "BlueSpikes": [(0, "auroralotus", "v0"), (0, "auroralotus", "v1"), (0, "auroralotus", "v2"), (0, "auroralotus", "v3")],
    "Lanternflower": [(0, "lanternflower", "v0"), (0, "lanternflower", "v1"), (0, "lanternflower", "v2"), (0, "lanternflower", "v3")],
    # The tall grasses the owner chose (19 December 2026, 15:51 and 15:58: the five they circled, grown out of the meadow's
    # own green), each drawn four ways ("g" and its variant): short-dense is the tall grass that was.
    "TallGrass": [(0, "short-dense", "g0"), (0, "short-dense", "g1"), (0, "short-dense", "g2"), (0, "short-dense", "g3")],
    "SeedGrass": [(0, "seed-heads", "g0"), (0, "seed-heads", "g1"), (0, "seed-heads", "g2"), (0, "seed-heads", "g3")],
    "Pampas": [(0, "pampas", "g0"), (0, "pampas", "g1"), (0, "pampas", "g2"), (0, "pampas", "g3")],
    "Foxtails": [(0, "foxtails", "g0"), (0, "foxtails", "g1"), (0, "foxtails", "g2"), (0, "foxtails", "g3")],
    "Sedge": [(0, "sedge", "g0"), (0, "sedge", "g1"), (0, "sedge", "g2"), (0, "sedge", "g3")],
    # Stumps and logs with the owner's rock's foot, the mossy ones with the moss of look_rock.py (decision 0097).
    "TreeStump": [(0, "stump", "r"), (1, "old-mossy-stump", "r"), (0, "broken-stump", "r"), (2, "birch-stump", "r"), (0, "stump-with-fungus", "r")],
    "ShortLog": [(0, "fallen-log", "r"), (1, "mossy-log", "r"), (0, "hollow-log", "r"), (2, "birch-log", "r"), (0, "log-with-fungus", "r")],
}


def made(shift):
    if shift == "r":  # the owner's rocks, and stumps and logs with their foot
        return rk.game_things()
    if isinstance(shift, str) and shift[0] == "g":  # a tall grass drawn its n-th way
        tg.VARIANT = int(shift[1:])
        return {t.name: t for t in tg.refined()}
    if isinstance(shift, str):  # a flower species drawn its n-th way
        fl.VARIANT = int(shift[1:])
        return {t.name: t for t in fl.species()}
    f.SHIFT = shift
    return {t.name: t for t in f.rocks() + f.flowers() + f.trunks()}


def encode(t):
    """A design: its colours, its picture's rows and its ground's rows over one box, and its tile's middle foot in them."""
    on = t.obj.on | t.ground.on
    ys, xs = np.nonzero(on)
    x0, x1, y0, y1 = xs.min(), xs.max(), ys.min(), ys.max()
    table = {}

    def rows_of(cv):
        rows = []
        for y in range(y0, y1 + 1):
            row = []
            for x in range(x0, x1 + 1):
                if not cv.on[y, x]:
                    row.append(".")
                    continue
                c = tuple(int(round(v)) for v in cv.rgb[y, x])
                if c not in table:
                    if len(table) >= len(CHARS):
                        raise SystemExit(f"too many colours in {t.name}")
                    table[c] = CHARS[len(table)]
                row.append(table[c])
            rows.append("".join(row))
        return rows

    picture, ground = rows_of(t.obj), rows_of(t.ground)
    # The tile's middle across, and its south edge, in the box: the tile the thing stands on is (16..31, 32..47).
    origin_x, origin_y = f.TILE_X + f.TILE // 2 - x0, f.TILE_Y + f.TILE - y0
    return {v: k for k, v in table.items()}, picture, ground, int(origin_x), int(origin_y)


def cs_design(label, palette, picture, ground, ox, oy, group, reach=0):
    colours = ", ".join(f"('{ch}', \"#{r:02x}{g:02x}{b:02x}\")" for ch, (r, g, b) in palette.items())
    pic = ",\n".join(f"            \"{row}\"" for row in picture)
    gro = ",\n".join(f"            \"{row}\"" for row in ground)
    return (f"        // {label}\n        new([{colours}],\n        [\n{pic},\n        ],\n        [\n{gro},\n        ], {ox}, {oy}, {group}{f", {reach}" if reach else ""}),")


def main():
    shifts = {s for designs in KINDS.values() for _, _, s in designs}
    things = {s: made(s) for s in shifts}
    out = [
        "// <auto-generated> by tools/mockups/export_foliage.py from the mock-ups the owner chose (decision 0091). Never edit it",
        "// by hand: change the mock-ups (tools/mockups/look_foliage.py) and run the script again. ObjectArt.Foliage.cs draws them.",
        "",
        "namespace Game.Art;",
        "",
        "public static partial class ObjectArt",
        "{",
    ]
    sheet = []
    for kind, designs in KINDS.items():
        out.append(f"    static readonly Foliage[] {kind}Table =")
        out.append("    [")
        for group, name, shift in designs:
            t = things[shift][name]
            palette, picture, ground, ox, oy = encode(t)
            label = name if shift in (0, "v0", "g0", "r") else f"{name} (drawn way {shift[1:]})" if isinstance(shift, str) else f"{name} (seeds moved by {shift})"
            out.append(cs_design(label, palette, picture, ground, ox, oy, group, getattr(t, "cast_reach", None) or 0))
            sheet.append(t)
        out.append("    ];")
        out.append("")
    out[-1] = "}"
    path = os.path.join(REPO, "src", "Game.Client", "Art", "ObjectArt.Foliage.g.cs")
    with open(path, "w", newline="\n") as fh:
        fh.write("\n".join(out) + "\n")
    folder = os.path.join(REPO, "build", "mockups", "foliage")
    os.makedirs(folder, exist_ok=True)
    cols = 8
    rows = (len(sheet) + cols - 1) // cols
    img = f.grassed(cols * f.CW, rows * 48)
    for i, t in enumerate(sheet):
        f.lay(img, t, (i % cols) * f.CW, (i // cols) * 48 - 16, None)
    f.save(img, 4, os.path.join(folder, "exported.png"))
    print(f"export_foliage: {len(sheet)} designs of {len(KINDS)} kinds")


if __name__ == "__main__":
    main()
