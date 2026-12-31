# What the enemies leave, as it lies in the bag (decision 0256): by hand, few flat tones, the light from the upper left. export_spoils.py writes it out.
BONE = dict(a="#fffaea", b="#eedfbc", c="#c9ae8e", d="#94786a", e="#6a5450")
SPOILS = {
    # A bone, as anybody would draw one: a shaft, and two knobs at either end. Small, for whoever left it is small.
    "Bone": ((".......aa...",
              "......aabb..",
              "......abbbaa",
              "......bbbabb",
              ".....abbbbbc",
              "....abbc.cc.",
              "...abbc.....",
              ".aabbc......",
              "aabbbb......",
              "abbabb......",
              ".ccbbc......",
              "...cc......."), BONE),
    # A wing: the arm to its left, a claw at the wrist, two fingers in the skin, its edge in bows between them.
    "BatWing": (("....k.......",
                 "...KLKK.....",
                 "..KLnnnKKK..",
                 "..KLjnnnnnKK",
                 ".KLnjjnnnnnm",
                 ".KLnjnjnnnm.",
                 ".KLnjnnjnm..",
                 "KLnnjnnnjm..",
                 "KLnnnjnm.m..",
                 "KLnm.jmm....",
                 "Kmm...j.....",
                 "km.........."), dict(k="#5a3c40", K="#8e6656", L="#c9a488", n="#a870a0", m="#84507e", j="#5c3760")),
    # An arrow of bone: what the archer shoots, sharp the whole way.
    "BoneArrow": (("..........ab",
                   ".........abc",
                   ".....a..abbc",
                   ".....ba.bbc.",
                   "......bbbc..",
                   "......abba..",
                   ".....abd.dc.",
                   "..h.abd.....",
                   ".hgabd......",
                   "hggbdg......",
                   ".ggggf......",
                   "..gff......."), {**BONE, 'h': "#8fb0d8", 'g': "#5c78ae", 'f': "#33476e"}),
    # The hexer's staff, which points up and to the left as every tool does: a dark pole, three claws of gold, and a light that is not quite out.
    "HexersStaff": (("....y...........",
                     "..y.T.y.........",
                     ".yTtGgty........",
                     ".yTGGgTy........",
                     "..YtgtTY........",
                     "...YtTYY........",
                     "....YYYwq.......",
                     "......wpmq......",
                     ".......wpmq.....",
                     "........wpmq....",
                     ".........YyYq...",
                     "..........wpmq..",
                     "...........wpmq.",
                     "............wpmq",
                     ".............wmq",
                     "..............q."), dict(y="#fcd878", Y="#c98a30", T="#26a8a2", t="#58d4c4", G="#ffffff", g="#a0f0de", p="#a8764c", m="#7c5236", w="#5c3a2a", q="#3a2420")),
}


def painted(name):
    """{(row, column): '#rrggbb'} of one of them."""
    rows, tones = SPOILS[name]; return {(r, c): tones[ch] for r, row in enumerate(rows) for c, ch in enumerate(row) if ch != '.'}
