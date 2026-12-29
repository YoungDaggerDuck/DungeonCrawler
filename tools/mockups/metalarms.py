# Weapons of the first two metals, to be chosen from (milestone 26): in the owner's own hand (owner_tools.py, look_tools.py: along the diagonal, the head to the upper left, three flat tones and a white edge, a bound handle with a bright band, a butt of the head's stuff).
#
#   python3 -W ignore tools/mockups/metalarms.py out.png [times]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import Sheet, hexc, ramp  # noqa: E402
from look_tools import SHAPES, tool  # noqa: E402

METALS = dict(copper="#7a2f38 #b4512f #ec8d4c #ffe0a8 #1d3550 #2b7180 #4fb4a4 #b6f0cc", bronze="#4d3024 #87592a #c6963f #f7e39c #3a1230 #7c1e38 #b02c3c #f0664c", iron="#2a2a36 #565969 #9b9fae #eceef2 #2c1a26 #5f3c36 #8c5a40 #d9aa72", steel="#223050 #4c6c94 #94b6d4 #f4fbff #1a2250 #3658b0 #5480d8 #b8d6fc")          # what a hand holds is of the cloth under the armour of the same metal (plate.py)

ARMS = {
    # a leaf of a blade, broadest past its middle
    "leaf": [
        "lw..............",
        "mlw.............",
        "mllww...........",
        ".mlllw..........",
        ".mmlllww........",
        "..mmllllw.......",
        "...mmlllw.......",
        "....dmmllw......",
        ".....dmmlw.o....",
        ".......dmlro....",
        "........mrr.....",
        "......orrpyy....",
        "......o...oyy...",
        "............orr.",
        ".............plw",
        "..............ml",
    ],
    # a sickle of a sword: straight from the hilt, then bent back on itself, its edge outside
    "sickle": [
        "..lwwwww........",
        ".mllllwww.......",
        ".mm..mlllww.....",
        "........mllw....",
        ".........mllw...",
        ".........mllw...",
        "........mmllw...",
        ".......mmllw....",
        "......mmllw.o...",
        ".......mmllrr...",
        ".........rrp....",
        "........orpyy...",
        "........o..oyy..",
        "............orr.",
        ".............plw",
        "..............ml",
    ],
    # a short, broad blade for close by
    "dagger": [
        "................",
        "................",
        "...lw...........",
        "...mlww.........",
        "...mlllw........",
        "....mllllw......",
        ".....mmlllw.o...",
        "......mmllrr....",
        "........mrr.....",
        ".......orpyy....",
        "........o.oyy...",
        "...........plw..",
        "............ml..",
    ],
    "spear": [
        "ww..............",
        "mllww...........",
        "mmlllw..........",
        ".mmlllw.........",
        ".dmmlllw........",
        "...dmmllo.......",
        ".....dmpr.......",
        "......orpyy.....",
        "........oyyy....",
        "..........orr...",
        "...........prr..",
        "............prr.",
        ".............plw",
        "..............ml",
    ],
    # a hammer with a square face, bound with a band
    "hammer": [
        ".......ww.......",
        "......wllm......",
        ".....wllllm.....",
        "....yyllllmd....",
        "...wyooollmd....",
        "..wllyoorrmd....",
        ".wlllllorrpd....",
        ".mlllllmrpp.....",
        ".mmllllmdprr....",
        "..mmllmd.pyyy...",
        "...dmmd...oyy...",
        "....dd.....orr..",
        "............prr.",
        ".............plw",
        "..............ml",
    ],
}


# A spear thrust: from its side, pointing to the right, as long as it is; the hand is at its fourth band from the butt.
SPEAR_OUT = [
    "......................ml......",
    ".....................mlllw....",
    "wlooyoooyyoooooooyoyomllllww..",
    "mmrryrrrooprrrrrryrypdmlllllww",
    ".....................dmmll....",
    "......................dm......",
]


# And a dagger, the same way; the hand is round its handle.
DAGGER_OUT = [
    "....y............",
    ".o..olwww........",
    "wlroryllllwww....",
    "mmrpryllllllllww.",
    ".p..omdmmmmm.....",
    "....o............",
]


def arm(name, metal):
    if name in ("broad", "bow", "axe"):
        rows = SHAPES[{"broad": "sword"}.get(name, name), {"copper": 2, "bronze": 3, "iron": 3, "steel": 3}[metal]]
    else: rows = ARMS[name]
    c = dict(zip("dmlwproy", ramp(*METALS[metal].split()))); c["s"] = hexc("#efe6d2"); s = Sheet(16, 16); s.rows(0, (16 - len(rows)) // 2, rows, c); return s


KINDS = (("Sword", ("leaf", "broad", "sickle")), ("Dagger", ("dagger",)), ("Spear", ("spear",)), ("Hammer", ("hammer",)), ("Axe", ("axe",)), ("Bow", ("bow",)))

if __name__ == "__main__":
    import numpy as np
    from PIL import Image
    out, k = sys.argv[1], int(sys.argv[2]) if len(sys.argv) > 2 else 8
    names = [n for _, q in KINDS for n in q]; W, H = 20 * len(names) // 2 + 4, 20 * 4 + 4
    im = np.zeros((H, 20 * 5 + 4, 3), np.uint8); im[:] = (58, 54, 78)
    for m, metal in enumerate(("copper", "bronze")):
        for i, n in enumerate(names):
            s = arm(n, metal); y, x = 4 + 20 * (2 * m + i // 5), 4 + 20 * (i % 5); im[y - 1:y + 17, x - 1:x + 17] = (74, 70, 98); a, b = np.nonzero(s.on); im[y + a, x + b] = s.rgb[a, b]
    Image.fromarray(im).resize((im.shape[1] * k, im.shape[0] * k), 0).save(out)
