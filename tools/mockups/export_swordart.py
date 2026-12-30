#!/usr/bin/env python3
"""
Writes out the swords as they are in the hand (decision 0244; tools/mockups/swordart/: common.py those anybody can make, s01.py to s12.py those there is only one of, living.py the two that are never still) and the twelve as the bag shows them (bag.py) into
src/Game.Client/Art/SwordDrawings.g.cs, pixel for pixel, each held at its own pixel. SwordPicture.cs turns them.

    PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/export_swordart.py
"""

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(HERE, "swordart")]
import numpy as np  # noqa: E402
from export_temple import drawing  # noqa: E402
from kit import Sheet  # noqa: E402
import bag, common, living, s01, s02, s03, s04, s05, s06, s07, s08, s09, s10, s11, s12  # noqa: E402,E401
from lattice import rgb  # noqa: E402

ART = os.path.join(os.path.dirname(os.path.dirname(HERE)), "src", "Game.Client", "Art"); LEAST = 41.0
ALL = None                                                                                                                                   # every colour of a part shines

# Each of those there is only one of: what it is called, its pictures, how far along it the hand is, and what of it gives light (a part, and which of its colours).
RELICS = [
    ("Tooth", "Old Stone's Tooth: stones held by light.", [s01.tooth_b], 13, dict(light=ALL)),
    ("Quill", "The Stranger's Quill: one long feather.", [s02.quill_a], 11, dict(vane=("#58a0ff", "#b4e4ff"))),
    ("Gulper", "Gulper: a sword it swallowed.", [s03.gulper_a], 11, {}),
    ("Lamp", "The Warden's Lamp: lit windows.", [s04.lamp_b], 11, dict(blade=("#ffe894", "#ffc44a", "#f08c28"), flame=ALL)),
    ("Ember", "The Fifth Ember: it burns; the flames that stand up from it are SwordPicture.Flames.", [lambda t=t: living.ember_3(t) for t in range(living.NF)], 11, dict(fire=ALL)),
    ("Geode", "The Geode Heart: one great crystal.", [s06.geode_a], 6, dict(crystal=("#e0c4ff", "#ffffff", "#ffe8fa"), small=("#90ecff", "#e4fdff"), gem=("#ffb0e4", "#ffe8fa"))),
    ("Starfall", "Starfall: a night sky and a moon.", [s07.star_a], 11, dict(blade=("#ffffff", "#4376e8"), moon=ALL, gold=("#fff0a4", "#ffffff"))),
    ("Tide", "Tidecutter: waves that roll along it and break at its point.", [lambda t=t: living.tide_2(t) for t in range(living.NW)], 8, dict(blade=("#ffffff", "#c6f8e8"), spray=ALL)),
    ("Petal", "Petalfall: a flowering branch.", [s09.petal_b], 9, {}),
    ("Honey", "Honeysting: a bee.", [s10.honey_a], 10, dict(sting=("#ffea98", "#fffce8", "#ffc84c"))),
    ("Rail", "The Railcutter: a length of track, its lamp lit.", [s11.rail_b], 9, dict(lamp=ALL)),
    ("Bone", "Whalebone: a backbone on a blue cord.", [s12.bone_b], 10, dict(cord=ALL, gem=ALL)),
]


def lighter(c):
    """Nothing near black: in the bag it lies on a dark well, and in the hand before a dark cave."""
    v = np.array(rgb(c), float); light = float(v @ np.array([0.299, 0.587, 0.114])); return np.clip(np.round(v * (LEAST / max(light, 1.0) if light < LEAST else 1)), 0, 255).astype(int)


def sheets(art, held, shines):
    """One as a sheet, its foot the pixel that is held, and what of it shines."""
    x0, y0 = art.xy(held - held % 2, 0); pad = 3; a, g = (Sheet(art.w + 2 * pad, art.h + 2 * pad, x0 + pad, y0 + pad) for _ in range(2))
    for (x, y), c in art.rims.items(): a.on[y + pad, x + pad] = True; a.rgb[y + pad, x + pad] = lighter(c)
    for (x, y), (c, part) in art.px.items():
        a.on[y + pad, x + pad] = True; a.rgb[y + pad, x + pad] = lighter(c)
        if part in shines and (shines[part] is ALL or c in shines[part]): g.on[y + pad, x + pad] = True; g.rgb[y + pad, x + pad] = lighter(c)
    return a, g


if __name__ == "__main__":
    text = ["// Written by tools/mockups/export_swordart.py from tools/mockups/swordart. Never edited by hand: change those and run it again. SwordPicture.cs turns those for the hand, SwordArt.cs says which is which.", "", "namespace Game.Art;", "", "static class SwordDrawings", "{"]
    names = []
    for kind, f in common.ALL: names.append(kind.capitalize()); text += drawing(names[-1], *sheets(f(), 8, {}), note="One anybody can make: %s." % kind)
    text += ["    /// <summary>Of wood, stone, copper, bronze, iron and steel.</summary>", "    public static Drawing[] Common => [%s];" % ", ".join(names), ""]
    for name, note, pictures, held, shines in RELICS: text += [q for k, f in enumerate(pictures) for q in drawing("%s%d" % (name, k), *sheets(f(), held, shines), note=note if k == 0 else "")]
    text += ["    /// <summary>Those there is only one of, each in as many pictures as it takes to be alive.</summary>", "    public static Drawing[][] Relics =>", "    ["] + ["        [%s]," % ", ".join("%s%d" % (name, k) for k in range(len(p))) for name, _, p, _, _ in RELICS] + ["    ];", ""]
    for k, (n, f) in enumerate(bag.ALL):
        a, _ = sheets(f(), 0, {}); a.ox, a.oy = 9 + 3, 9 + 3; text += drawing("Held%d" % k, a, note="As the bag shows them, eighteen pixels square." if k == 0 else "")
    text += ["    public static Drawing[] Held => [%s];" % ", ".join("Held%d" % k for k in range(len(bag.ALL))), "}"]
    open(os.path.join(ART, "SwordDrawings.g.cs"), "w", newline="\n").write("\n".join(text) + "\n"); print(len(text), "lines,", sum(len(q) for q in text), "letters")
