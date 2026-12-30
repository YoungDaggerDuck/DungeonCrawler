#!/usr/bin/env python3
"""
What the accessories show of themselves (decision 0235): a canary on somebody's head, from three sides, silent and singing; its notes; a grey feather as it falls; the magpie's hook on its line. Too small for shapes: each is put down pixel by pixel.

    python3 -W ignore tools/mockups/trinketbits.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from sites import by_rows  # noqa: E402

BIRD = dict(Y="#fff3b0", y="#f7cc3e", o="#dc8a2a", d="#a4641c", k="#3a2430", b="#f08a3c", l="#c4703a")
EAST = ["..yYy..", ".yYYky.", ".yyyybb", "oyyyy..", "dooyy..", "d.dyy..", "...l..."]
EAST_SINGS = ["..yYyb.", ".yYkybb", ".yyyy..", "oyyyy..", "dooyy..", "d.dyy..", "...l..."]
SOUTH = ["..yYy..", ".ykyky.", ".yybyy.", ".oyYyo.", ".oyyyo.", "..yyy..", "..l.l.."]
SOUTH_SINGS = ["..yYy..", ".ykyky.", ".ybbby.", ".oybyo.", ".oyyyo.", "..yyy..", "..l.l.."]
NORTH = ["..yYy..", ".yyyyy.", ".yyyyy.", ".ooyoo.", ".ooyoo.", "..ddd..", "..d.d.."]
FEATHER = dict(w="#f2f0f4", g="#c6c4d2", s="#9693a8", d="#66637c")
FEATHERS = [["......wg", "....wggs", "..wwggs.", ".wggss..", "dgss....", "d......."], ["........", ".wwwgg..", "wgggggss", "dsssss..", "d.......", "........"],
            ["gw......", "sggw....", ".sggww..", "..ssggw.", "....ssgd", ".......d"], ["........", "..ggwww.", "ssgggggw", "..sssssd", ".......d", "........"]]
NOTE = dict(w="#fffbe0", y="#f7d86a")
NOTES = [["..ww", "..yw", "..y.", "yyy.", "yyy."], [".wwww", ".y..y", ".y..y", "yy.yy", "yy.yy"]]
HOOK = dict(a="#e8ecf6", b="#aab2c8", c="#6c7490", g="#f0c04a", d="#8a5a20")
HOOK_ = ["....ab.", ".....ab", "gbbbbbb", "dgcccca", ".....bc", "....ab."]
DOWN = ["".join(r[x] for r in HOOK_) for x in range(7)]
HOOKS = [HOOK_, [r[::-1] for r in HOOK_], DOWN, DOWN[::-1]]


def birds(): return [by_rows(r, BIRD) for r in (EAST, EAST_SINGS, SOUTH, SOUTH_SINGS, NORTH)] + [by_rows([q[::-1] for q in r], BIRD) for r in (EAST, EAST_SINGS)]


WRITTEN = [("Canaries", birds, "A canary on somebody's head: looking east, singing, toward us, singing, away; west, singing."), ("SongNotes", lambda: [by_rows(r, NOTE, "wy") for r in NOTES], "What it sings."),
           ("GreyFeathers", lambda: [by_rows(r, FEATHER) for r in FEATHERS], "A grey feather on its way down."), ("HookHeads", lambda: [by_rows(r, HOOK) for r in HOOKS], "The magpie's hook at the end of its line, flying east, west, south and north.")]

if __name__ == "__main__":
    import numpy as np
    from PIL import Image
    o = np.zeros((14, 130, 3)); o[:] = (58, 52, 66); x = 2
    for _, f, _ in WRITTEN:
        for s in f():
            h, w = s.on.shape; o[12 - h:12, x:x + w][s.on] = np.asarray(s.rgb)[s.on]; x += w + 2
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((130 * 10, 140), 0).save(sys.argv[1])
