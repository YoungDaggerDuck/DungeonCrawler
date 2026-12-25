# The heads of the Sleepy Mole's people from the side, drawn by hand (24 December 2026; the owner, of profiles that were worked out: "Hair missing, beard missing, noses shapes, eyes! Ultrathink, iterate UNTIL PERFECT SCORE!"). A round of cubes makes a good hat and a good robe, but at this size a nose is four pixels and each of them counts.
# So here is one good profile, in three noses; and hair, beards and moustaches as shapes to lay over it, each drawn pixel for pixel and then shaded by one rule, light from the upper left, a few locks in it. Hats stay what they were (everybody.py) and go on top.
#
# Rows of letters: twenty across, the head's middle at the tenth (x 0), the first row nine over its middle. Everything looks to the east.

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import h, hexc  # noqa: E402

MIDX, TOP = 9, 9                                                                 # where the middle of the head is in the rows

# ------------------------------------------------------------------------------------------------------------ skin: h its light, s itself, S its shade, d a line, n a nose's warm tone, b a blush

FACE = [
    "....................",
    "....................",
    "......ssssss........",
    "....sshhsssssS......",
    "...sshhhhsssssS.....",
    "...shhhhhhssssS.....",
    "..sshhhhhsssssS.....",
    "..sshhhhssssssS.....",
    "..ssshhssssssss.....",
    "..sssssssssssss.....",
    "..sssssssssssss.....",
    "..sssssssssssss.....",
    "...ssssssssssss.....",
    "...sssssssssssS.....",
    "....ssssssssssS.....",
    ".....SsssssssS......",
    "......SSSssSS.......",
]
# what stands out of it: (x, y, tone), from the head's middle. A nose is round at its end, never a spike
NOSES = dict(
    broad=[(6, 0, "s"), (6, 1, "s"), (7, 1, "s"), (6, 2, "n"), (7, 2, "n"), (6, 3, "S"), (5, 3, "n")],
    plain=[(6, 0, "s"), (6, 1, "s"), (6, 2, "n"), (5, 3, "n")],
    snub=[(6, 1, "s"), (6, 2, "n")],
    sharp=[(6, -1, "s"), (6, 0, "s"), (6, 1, "s"), (7, 1, "s"), (7, 2, "n"), (6, 2, "n"), (5, 3, "n")],
)
EAR = [(-3, 0, "S"), (-2, 0, "h"), (-1, 0, "h"), (-3, 1, "d"), (-2, 1, "S"), (-1, 1, "h"), (-3, 2, "S"), (-2, 2, "n"), (-1, 2, "s"), (-2, 3, "S")]


# ------------------------------------------------------------------------------------------------------------ hair, A where it is, a where it lies in its own shade

HAIR = dict(
    crop=[                                                                       # a man's: short behind, over the brow, the ear free
        "",
        "......AAAAAA........",
        "....AAAAAAAAAA......",
        "...AAAAAAAAAAAA.....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAAAAA.....",
        "..AAAAAAAAAAA.A.....",
        "..AAAAAAAAA.........",
        "..AAAAaa............",
        "..AAAa..............",
        "..AAAa..............",
        "..AAAa..............",
        "...AAa..............",
        "....Aa..............",
    ],
    mop=[                                                                        # longer and looser: over the ear
        "......AAAAAA........",
        "....AAAAAAAAAA......",
        "...AAAAAAAAAAAA.....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAAAAA.....",
        "..AAAAAAAAAA.A......",
        "..AAAAAAAAA.........",
        "..AAAAAAAAA.........",
        "..AAAAAAAa..........",
        "..AAAAAAAa..........",
        "...AAAAAa...........",
        "...AAAAa............",
        "....A.a.............",
    ],
    bob=[                                                                        # to the jaw, a fringe
        "......AAAAAA........",
        "....AAAAAAAAAA......",
        "...AAAAAAAAAAAA.....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAA........",
        "..AAAAAAAAA.........",
        "..AAAAAAAAA.........",
        "..AAAAAAAAa.........",
        "..AAAAAAAAa.........",
        "..AAAAAAAAa.........",
        "..AAAAAAAAa.........",
        "...AAAAAAa..........",
        "....AAAAa...........",
    ],
    long=[                                                                       # down over the shoulder
        "......AAAAAA........",
        "....AAAAAAAAAA......",
        "...AAAAAAAAAAAA.....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAAAAA.....",
        "..AAAAAAAAAAAA......",
        "..AAAAAAAAAA........",
        "..AAAAAAAAA.........",
        "..AAAAAAAAa.........",
        "..AAAAAAAAa.........",
        "..AAAAAAAAa.........",
        "..AAAAAAAAa.........",
        "..AAAAAAAAa.........",
        "..AAAAAAAAa.........",
        "..AAAAAAAAa.........",
        "...AAAAAAAa.........",
        "...AAAAAAa..........",
        "....AAAAAa..........",
        "....AAAAa...........",
        ".....AAa............",
    ],
    swept=[                                                                      # drawn up off the brow and the neck, the ear free
        "......AAAAAA........",
        "....AAAAAAAAAA......",
        "...AAAAAAAAAAAA.....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAAAAAA....",
        "..AAAAAAAAAAAAA.....",
        "..AAAAAAAAAAAA......",
        "..AAAAAAAAAAA.......",
        "..AAAAAAAAAA........",
        "..AAAAaa............",
        "..AAAa..............",
        "..AAAa..............",
        "...AAa..............",
        "....a...............",
    ],
    thin=[                                                                       # high over a broad brow
        ".....AAAAA..........",
        "...AAAAAAAA.........",
        "..AAAAAAAAAA........",
        "..AAAAAAAAAA........",
        "..AAAAAAAAA.........",
        "..AAAAAAAAA.........",
        "..AAAAAAAA..........",
        "..AAAAAAAA..........",
        "..AAAAAAAA..........",
        "..AAAAaa.A..........",
        "..AAAa...A..........",
        "..AAAa..............",
        "..AAAa..............",
        "...AAa..............",
        "....Aa..............",
    ],
    tufts=[                                                                      # none on top, a good deal over the ear and behind
        "", "", "", "", "", "", "",
        "..AA................",
        ".AAAAA..............",
        ".AAAAAAA............",
        ".AAAAAAAA...........",
        ".AAAAAAAa...........",
        ".AAAAAAa............",
        "..AAAAa.............",
        "...AAa..............",
    ],
)

BEARDS = dict(
    full=[                                                                       # from the ear round the jaw, down onto the chest; the mouth is in it
        "", "", "", "", "", "", "", "", "",
        ".........A..........",
        "........AA..........",
        "........AA..........",
        "........AAA..AA.....",
        "........AAAAAAAAA...",
        "........AAAAAAAA....",
        "........AAAAAAAA....",
        "........AAAAAAAAA...",
        ".........AAAAAAAA...",
        ".........AAAAAAAA...",
        "..........AAAAAA....",
        "...........AAAAA....",
        "............AAA.....",
        ".............A......",
    ],
    long=[
        "", "", "", "", "", "", "", "", "",
        ".........A..........",
        "........AA..........",
        "........AA..........",
        "........AAA..AA.....",
        "........AAAAAAAAA...",
        "........AAAAAAAA....",
        "........AAAAAAAA....",
        "........AAAAAAAAA...",
        ".........AAAAAAAA...",
        ".........AAAAAAAA...",
        "..........AAAAAAA...",
        "..........AAAAAA....",
        "...........AAAAA....",
        "...........AAAAA....",
        "............AAA.....",
        "............AAA.....",
        ".............A......",
    ],
    short=[
        "", "", "", "", "", "", "", "", "",
        ".........A..........",
        "........AA..........",
        "........AA..........",
        "........AAA..AA.....",
        "........AAAAAAAA....",
        "........AAAAAAA.....",
        "........AAAAAAA.....",
        ".........AAAAAA.....",
        "...........AAA......",
    ],
    goatee=[
        "", "", "", "", "", "", "", "", "", "", "", "", "", "", "",
        "............AAA.....",
        "............AAA.....",
        ".............AA.....",
        ".............A......",
    ],
    walrus=[                                                                     # it hides the mouth
        "", "", "", "", "", "", "", "", "", "", "", "",
        ".............AAA....",
        "...........AAAAAA...",
        "..........AAAAAAA...",
        "..........AAAAAA....",
        "..........A.........",
    ],
    brush=[
        "", "", "", "", "", "", "", "", "", "", "", "",
        "............AAAA....",
        "...........AAAAA....",
    ],
    fine=[
        "", "", "", "", "", "", "", "", "", "", "", "",
        "",
        "...........AAAAA....",
    ],
)
PLAIT = [""] * 14 + ["....AAA.............", "....AAAA............", ".....AAA............", ".....AAAA...........", "......AAA...........", "......AAAA..........", ".......AAA..........", ".......AAA..........", "........AA..........", "........A..........."]
VEIL = [""] * 5 + ["..AAAAAAAAA.........", "..AAAAAAAAA.........", "..AAAAAAAAA.........", "..AAAAAAAAA.........", "..AAAAAAAAa.........", "..AAAAAAAAa.........", "..AAAAAAAAa.........", "..AAAAAAAAa.........", "..AAAAAAAAa.........", "..AAAAAAAAa.........", "...AAAAAAAa.........", "...AAAAAAa..........", "....AAAAa..........."]
PIGTAIL = [""] * 5 + [".AA.................", "AAAA................", "AAAA................", "AAAAA...............", ".AAA................", ".AA................."]
BUN = ["......AAA...........", ".....AAAAA..........", ".....AAAAA..........", ".....AAAAA..........", "......AAA..........."]                 # over the crown: its first row is thirteen over the head's middle
CHICK = dict(                                                                     # the chick on the giant's head: its light, itself, its shade, its eye, its beak; its foot is the last row
    front=["..YYy...", ".YYyyy..", ".YeyeyO.", ".YykkyO.", "YYyyyyO.", "YYyyyyOO", ".yyyyOO.", "..OOOO.."], side=["...YYy..", "..YYyyy.", "..Yyyey.", "..Yyyykk", "Y.YyyyO.", "YYYyyyO.", ".YyyyOO.", "..OOOO.."], back=["..YYy...", ".YYyyO..", ".YyyyO..", ".YyyyO..", "YYyyyyO.", "YYyyyyOO", ".yyyyOO.", "..OOOO.."])
LAMB = dict(                                                                      # in somebody's arms: its fleece, its face, its eye
    front=["...wwwwkk..", ".wwwwwwkkk.", "wwWwwwWkekk", "wwwwWwwWkkk", "wwWwwwwWWk.", "WwwwWwwWW..", ".WWvWWWv..."], side=["..wwwkk.", ".wwwkkkk", "wwWwkkek", "wwwwWkkk", "wWwwwWk.", "WwwWwW..", ".vWWv..."], back=[])
STAR = dict(front=["..y..", ".yYy.", "..y.."], side=["..y..", ".yYy.", "..y.."], back=[])
POMPOM = {k: [".wwW.", "wwwWW", "wwwWW", "wwWWv", ".WWv."] for k in ("front", "side", "back")}
PEAK = [(5, -4, 1), (6, -4, 1), (5, -3, 0), (6, -3, 0), (7, -3, 0), (8, -3, 0), (6, -2, -1), (7, -2, -1), (8, -2, -1), (9, -2, -1)]   # a cap's: (x, y, how much lighter)


def cells(rows):
    """Where a shape's letters are, from the head's middle."""
    for j, r in enumerate(rows):
        for i, c in enumerate(r):
            if c != ".": yield i - MIDX, j - TOP, c


def smaller(rows):
    """A child's: a column out of the back of the head, and two rows out of its crown and its jaw."""
    rows = [r or "." * 20 for r in rows]; rows = [r[:4] + r[5:] + "." for r in rows]; rows = [("." + r[:-1]) for r in rows]; return ["." * 20] * 2 + [r for k, r in enumerate(rows) if k not in (5, 13)]


def shaded(rows, ramp_, base=3.0, turn=1.7, locks=0.9, every=4.0, seed=0.0, beard=False, over=None):
    """A shape in a ramp's tones: lighter to the upper left of the head, darker down and to the right and along its lower edge, and two or three locks that hang. `over` a row, from which on it is seen: what is above lies under a hat."""
    at = {(x, y): c for x, y, c in cells(rows)}; out = {}; low = max(y for _, y in at)
    for (x, y), c in at.items():
        if over is not None and y < over: continue
        if beard: X, Y = (x - 3.0) / 5.5, (y - 6.5) / 6.5
        else: X, Y = (x + 1.0) / 7.2, (y + 1.0) / 8.4
        t = base - turn * (0.52 * X + 0.62 * Y); hang = (y > (4 if beard else -3)) and y < low - 0.5
        if locks and hang and np.mod(x + (0.34 if beard else 0.18) * (y - (4 if beard else -3)) + seed + 60, every) < 0.98: t -= locks
        if c == "a": t -= 1.1
        else: t -= 0.5 * ((x + 1, y) not in at and x > 0) + 0.7 * ((x, y + 1) not in at)
        if (x - 1, y) not in at and Y < 0.2: t += 0.4
        out[(x, y)] = ramp_[int(np.clip(round(t), 0, len(ramp_) - 1))]
    return out
