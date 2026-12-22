# Mock-ups of the tools, grown from the owner's own drawing (owner_tools.py; 22 December 2026): their shapes in every
# material, and a bow, a hammer and a spear drawn by the same rules.
#
# The rules, read from their drawing: a tool lies along the diagonal, its head to the upper left; its head is three flat tones in
# large clusters and a white cutting edge two pixels wide; its handle is three pixels wide, bound in slanting stripes with
# one bright band in the middle; its butt is of the head's own stuff; a bigger tool gains a horn, then a ring. No grain, no
# speckle. A material is eight colours put in the place of theirs. Writes build/mockups/tools/.

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
from owner_tools import OWN

# d m l w: the head; p r o y: the handle.
MATERIALS = {
    "Wood": "#6b3a2c #9c6234 #d09a50 #f6dc98 #43262c #744434 #9a6240 #c4935a",
    "Stone": "#413c5c #67658a #9395b4 #dcdde8 #40263a #84463a #b87a48 #e4cb92",
    "Copper": "#7a2f38 #b4512f #ec8d4c #ffe0a8 #1d3550 #2b7180 #4fb4a4 #b6f0cc",
    "Iron": "#333c57 #566c86 #94b0c2 #f4f4f4 #5d275d #b13e53 #ef7d57 #ffcd75",
    "Gold": "#94501f #d08a2c #fbcb4a #fffbd0 #2a2a62 #4058b0 #6aa2ea #cfeaff",
}
SIZE = {"Wood": 1, "Stone": 2, "Copper": 2, "Iron": 3, "Gold": 3}

# s is a bow's string.
BOW = {
    ("bow", 1): [
        ".......orrrml...",
        ".....orrppp.s...",
        "....yyrp...s....",
        "...oyyp...s.....",
        "...rrp...s......",
        "..orp...s.......",
        "..rp...s........",
        "..rp..s.........",
        "..rp.s..........",
        "..m.s...........",
        "..ls............",
    ],
    ("bow", 2): [
        "......orrrrmlw..",
        "....oorrppppm...",
        "...oyyrp....s...",
        "..oyyrp....s....",
        "..oyrp....s.....",
        ".orrp....s......",
        ".orp....s.......",
        ".rrp...s........",
        ".rp...s.........",
        ".rp..s..........",
        ".mp.s...........",
        ".lms............",
        ".w..............",
    ],
    ("bow", 3): [
        "..........mlw...",
        ".w....orrrmmlw..",
        "..l.orrrrppp.s..",
        "...myyrpp...s...",
        "..oyyyrp...s....",
        "..ryyrp...s.....",
        ".orrrp...s......",
        ".rrpp...s.......",
        ".rrp...s........",
        ".rp...s.........",
        "mmp..s..........",
        "lmp.s...........",
        "wl.s............",
        ".ws.............",
    ],
}

IDEAS = {
    ("hammer", 1): [
        "......ww........",
        ".....wllm.......",
        "....wlllmm......",
        "...wlllmmmd.....",
        "..wlllmmmdp.....",
        "..wllmmmdprr....",
        "...mmmmd.pyy....",
        "....mmd...oyy...",
        ".....d.....orr..",
        "............plw.",
        ".............ml.",
    ],
    ("spear", 1): [
        ".w..............",
        ".llw............",
        "..llww..........",
        "..mlllw.........",
        "...mllmo........",
        "....mmprr.......",
        "....o.pyy.......",
        ".......oyy......",
        "........orr.....",
        ".........prr....",
        "..........prr...",
        "...........prr..",
        "............plw.",
        ".............ml.",
    ],
}

# Stone is knapped, never ground: where a flake is gone from its edge. A place in the shape's own rows, and what is there.
CHIPS = {
    "sword": [(6, 2, "l"), (7, 3, "."), (6, 3, "l"), (8, 5, "l"), (9, 5, "l"), (10, 6, "."), (1, 3, "."), (4, 6, "l")],
    "pick": [(9, 0, "l"), (12, 1, "."), (6, 1, "m"), (2, 2, "m"), (1, 9, "l"), (5, 0, ".")],
    "axe": [(1, 5, "l"), (1, 3, "."), (5, 9, "l"), (8, 9, ".")],
    "shovel": [(6, 0, "."), (2, 3, "l"), (10, 3, "."), (3, 6, "l")],
    "hoe": [(1, 6, "l"), (2, 9, ".")],
    "hammer": [(4, 2, "l"), (2, 5, ".")],
    "spear": [(4, 2, "l"), (6, 3, ".")],
}

SHAPES = {**OWN, **BOW, **IDEAS}


def tool(name, material, size=None):
    rows = SHAPES[name, size or (SIZE[material] if (name, SIZE[material]) in SHAPES else 1)]
    colours = dict(zip("dmlwproy", ramp(*MATERIALS[material].split())))
    colours["s"] = hexc("#efe6d2")
    s = Sheet(16, 16)
    if material == "Stone":
        rows = [list(r) for r in rows]
        for x, y, ch in CHIPS.get(name, []): rows[y][x] = ch
        rows = ["".join(r) for r in rows]
    s.rows(0, (16 - len(rows)) // 2, rows, colours)
    return s


NIGHT, WELL = (26, 28, 44), (32, 34, 54)


def well(im, s, x, y, k, side=18, back=WELL):
    im.paste(Image.new("RGB", (side * k, side * k), back), (x, y))
    pic = image(s.rgb, k, s.on)
    im.paste(pic, (x + (side * k - pic.width) // 2, y + (side * k - pic.height) // 2), pic)


def sheet():
    k, gap = 10, 10
    cell = 18 * k + gap
    names = ["sword", "pick", "axe", "shovel", "hoe", "bow", "hammer", "spear"]
    im = Image.new("RGB", (150 + 5 * cell + 10, 96 + 8 * cell + 46), NIGHT)
    words(im, 20, 16, "Your tools, in every material", 32)
    for i, m in enumerate(MATERIALS):
        words(im, 150 + i * cell + 9 * k, 76, m if m != "Iron" else "Iron (yours, 1:1)", 18, "#ffcd75" if m == "Iron" else "#b8c0d8", anchor="mm")
    for j, name in enumerate(names):
        y = 92 + j * cell + (40 if j > 5 else 0)
        if j == 6: words(im, 20, y - 32, "Ideas, by the same rules", 22, "#94b0c2")
        words(im, 20, y + 9 * k, name.capitalize(), 24, anchor="lm")
        for i, m in enumerate(MATERIALS): well(im, tool(name, m), 150 + i * cell, y, k)
    return im


if __name__ == "__main__":
    os.makedirs("build/mockups/tools", exist_ok=True)
    sheet().save("build/mockups/tools/1-tools.png")
