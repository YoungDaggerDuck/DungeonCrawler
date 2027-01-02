#!/usr/bin/env python3
"""
What the accessories show of themselves (decision 0235): a canary on somebody's head, from three sides, silent and singing; its notes; a grey feather as it falls; the magpie's hook on its line. Too small for shapes: each is put down pixel by pixel.

    python3 -W ignore tools/mockups/trinketbits.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from sites import by_rows  # noqa: E402

# (Round, and down in the hair with its feet under it: no legs are seen, and its foot has the hair's own shade beside it.)
BIRD = dict(Y="#fff3b0", y="#f9d04a", w="#e9b237", o="#d98f2c", d="#a8671f", k="#33202c", b="#f4803a", B="#c9562a", r="#8c4a26")
EAST = ["....yYYy..", "...yYYyky.", "...yyyyybb", "...yyyyyy.", "ddowwyyyyo", ".dowwwwyyo", "..ddwwoyo.", "...rdoor.."]
EAST_SINGS = ["....yYYy.b", "...yYYkyb.", "...yyyyyBb", "...yyyyyyb", "ddowwyyyyo", ".dowwwwyyo", "..ddwwoyo.", "...rdoor.."]
SOUTH = ["...yYy...", "..yYYYy..", "..kyyyk..", ".yyybyyy.", ".wyyyyyw.", "wwyYYyyww", "dwyyyyowd", ".doyyood.", "..rdodr.."]
SOUTH_SINGS = ["..yYYYy..", "..kyyyk..", ".yybbbyy.", ".yyyByyy.", ".wyyyyyw.", "wwyYYyyww", "dwyyyyowd", ".doyyood.", "..rdodr.."]
NORTH = ["...yYy...", "..yYYyy..", "..yyyyy..", ".yyyyyyy.", ".wwyyyww.", "wwwyyywww", "dwwwowwwd", ".dwwowwd.", "..rdodr..", "...ddd..."]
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
