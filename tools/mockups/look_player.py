# Mock-ups of the character (22 December 2026), for the owner to choose from: four looks, each seen from the front, the side
# and the back, each with a walk of four steps (the game has none yet: its figure stands still and bobs).
#
# A figure is put together from parts, as FigureArt.cs does it: legs, body, arms, head, on a frame whose feet stand at
# (0, 0), 21 pixels high and 12 wide, half of it head. A part is rows of letters in the look's own colours. No outline: where
# a figure ends, its own colours end a shade darker. Writes build/mockups/player/.

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *

SKIN = dict(zip("dSsx", ramp("#a5544a", "#d99468", "#f6c391", "#ef9a7c")))
EYE = {"e": hexc("#2e1a2c"), "z": hexc("#ffffff")}


def tones(letters, *hexes):
    return dict(zip(letters, ramp(*hexes)))


BLUE = tones("01234", "#1b2350", "#25448a", "#2f72b8", "#4aa6d8", "#9ce0f0")
GOLD = tones("oyY", "#e07a1c", "#fcb12e", "#ffe06a")
RED = tones("oyY", "#8a2338", "#cc3a42", "#f4705a")
HAIR = tones("nNM", "#5a2a20", "#96502a", "#cf8440")
STRAP = tones("bBG", "#532a2c", "#8a4e30", "#ffd95a")
BOOT = tones("jKJ", "#38202a", "#5a3230", "#84503a")

# ---- Legs: from the front and the back a foot comes up as the other goes down; from the side they stride ----

LEGS = {
    "front": [
        [(-4, -4, ["pPp..Ppq", "pPp..Ppq", "KJK..JKj", "KKj..KKj"])],
        [(-4, -4, ["pPp..Ppq", "pPp..KJj", "KJK..jjj", "KJK.....", "KKj....."])],
        [(-4, -4, ["pPp..Ppq", "pPp..Ppq", "KJK..JKj", "KKj..KKj"])],
        [(-4, -4, ["pPp..Ppq", "KJK..Ppq", "jjj..JKj", ".....JKj", ".....KKj"])],
    ],
    "side": [
        [(-3, -4, [".pPPq.", ".pPPq.", ".KJKj.", ".KJJKj"])],
        [(-5, -4, ["...pPPq...", "..qpq.PPp.", "jjKq..KJJ.", ".jj...KJJK"])],
        [(-3, -4, [".pPPq.", ".pPqq.", ".KJKj.", ".KJJKj"])],
        [(-5, -4, ["...pPPq...", "..PPp.qpq.", ".JJK..qKj.", ".KJ...jjjj"])],
    ],
}

# How far the body and head come down with each step, and how far each arm swings.
BOB = [0, 0, -1, 0]


def look(name, colours, head, body, arms, extra=None):
    return dict(name=name, colours={**SKIN, **EYE, **STRAP, **BOOT, **colours}, head=head, body=body, arms=arms, extra=extra or {})


LOOKS = []

# 1. The delver the game has, drawn finer: the blue hood, a fringe of hair, a scarf whose end flies behind.
LOOKS.append(look("Delver", {**BLUE, **GOLD, **HAIR, **tones("uTtV", "#1f2a5e", "#2f72b8", "#25448a", "#4aa6d8"), **tones("qpP", "#43242c", "#6e3c30", "#955a3a")},
    head={
        "front": (-6, -21, [
            "....2233....",
            "..22344322..",
            ".2234433221.",
            ".2343332221.",
            "234332222211",
            "2332nNNnn211",
            "232NMNNNnn11",
            "221NessesN11",
            "121sessesd11",
            ".11xssssxd1.",
            "..11sSSd11..",
        ]),
        "side": (-6, -21, [
            "...223322...",
            "..23443322..",
            ".234433222..",
            ".2343332221.",
            "2343332221n.",
            "233322221nMN",
            "23322221nNss",
            "2232221nNses",
            "1222221dsses",
            ".122221dxssS",
            "..11111dsS..",
        ]),
        "back": (-6, -21, [
            "....2233....",
            "..22344322..",
            ".2234433221.",
            ".2343332221.",
            "234333222211",
            "233332122211",
            "233322122111",
            "223222121111",
            "122222111111",
            ".1222111111.",
            "..11111111..",
        ]),
    },
    body={
        "front": (-4, -10, ["oyYYYYyo", "TtoyYott", "VTtyyotu", "bBBGGBbb", "VTTtttuu", ".uttttu."]),
        "side": (-3, -10, ["oyYYyo", "VTTttu", "VTTttu", "bBBBGb", "VTTttu", ".uttu."]),
        "back": (-4, -10, ["oyYYYYyo", "TtyYyTtu", "VTtyoTtu", "bBBbbbbb", "VTTtttuu", ".uttttu."]),
    },
    arms=["2V", "Tt", "Tt", "tu", "sS"],
    extra={"side": [(-8, -10, [".yYy", "oyo.", "oo.."]), (-9, -10, ["yYyyy", "ooo..", "....."]), (-8, -10, ["yyYy", ".ooy", "o.o."]), (-9, -10, [".yYyy", "yoo..", "o...."])]}))

# 2. The explorer: no hood, a shock of chestnut hair, brass goggles pushed up, a red neckerchief, a leather waistcoat.
LOOKS.append(look("Explorer", {**RED, **HAIR, **tones("uTtV", "#9a8c90", "#e6d9c2", "#c4b3a2", "#fbf3df"), **tones("qpP", "#1f2450", "#2f3f7c", "#4a62a8"),
                               **tones("glLh", "#1f6d78", "#3fb4b8", "#b4f2ea", "#c98a34")},
    head={
        "front": (-6, -22, [
            "...nN..nN...",
            "..NMMNNMNNn.",
            ".NMMNNMMNNn.",
            "NMMNNNNMNNNn",
            "NMbbbbbbbbNn",
            "bhlLhbhlLhbb",
            "bhglhbhglhbn",
            "NNnsNNssNnnn",
            "nNssesseSnn.",
            ".nssesseSd..",
            "..xssssxS...",
            "...sSSSd....",
        ]),
        "side": (-6, -22, [
            "..nN.nN.....",
            ".NMMNMMNNn..",
            "NMMNNMMNNNn.",
            "NMNNNNMMNNN.",
            "NNbbbbbbbbNn",
            "NbbbbbbhlLhb",
            "nNNNNbbhglh.",
            "nNNNnNNNssn.",
            "nNNNnSssses.",
            ".nNNndssses.",
            "..nnndxsssS.",
            "....ddsSS...",
        ]),
        "back": (-6, -22, [
            "...nN..nN...",
            "..NMMNNMNNn.",
            ".NMMNNMMNNn.",
            "NMMNNNNMNNNn",
            "NMNNNNNNNNNn",
            "bbbbbbbbbbbb",
            "bbbbbbbbbbbn",
            "NNMNNNNMNNnn",
            "nNNNNnNNNnn.",
            ".nNNnnNNnn..",
            "..nnnnnnn...",
            "...dSSdd....",
        ]),
    },
    body={
        "front": (-4, -10, ["oyYyyYyo", "BVoyYotb", "BVTyotTb", "BVTTTTtb", "bBBGGBBb", ".BbbbbB."]),
        "side": (-3, -10, ["oyYYyo", "BBVTTu", "BBVTTu", "BBVTtu", "bBBBGb", ".Bbbb."]),
        "back": (-4, -10, ["oyYYYYyo", "BBoyyoBb", "BBBooBBb", "BBBBBBbb", "bBBBBBbb", ".BbbbbB."]),
    },
    arms=["VT", "VT", "Tt", "sS", "sS"]))

# 3. The hare: a cream hood with ears, a plum cloak, a lilac light at the throat.
LOOKS.append(look("Hare", {**tones("01234", "#6f5d7c", "#a695ac", "#d6c9c6", "#f3e9d8", "#fffdf6"), **tones("oyY", "#6d4fb0", "#a585ea", "#e6d6ff"), **HAIR,
                           **tones("uTtV", "#3c1d48", "#7c4585", "#5a2f68", "#a466a6"), **tones("qpP", "#33283c", "#52435e", "#75638a"), "i": hexc("#e79aa4"), "I": hexc("#b9667e")},
    head={
        "front": (-6, -25, [
            ".33......32.",
            ".3i2....3i2.",
            ".3iI2..23I1.",
            ".23I233232 1.".replace(" ", "")[:12],
            "..23444332..",
            ".2344433321.",
            ".3443333221.",
            "234333332221",
            "2332nnnn2221",
            "232nNMNNn211",
            "222NessesN11",
            "122sessesd11",
            ".11xssssxd1.",
            "..12sSSd11..",
        ]),
        "side": (-6, -25, [
            "..33........",
            "..3332......",
            "...33i2.....",
            "...233I2....",
            "..23344332..",
            ".2344433332.",
            ".3443333322.",
            "23433333321n",
            "2333333321nN",
            "233333221nNs",
            "22333221nNse",
            "12222211dsse",
            ".122221dxssS",
            "..11111dsS..",
        ]),
        "back": (-6, -25, [
            ".23......32.",
            ".332....332.",
            ".3332..2331.",
            ".2333332331.",
            "..23444332..",
            ".2344433321.",
            ".3443333221.",
            "234333332221",
            "233333322221",
            "233333222211",
            "223332222211",
            "122222222111",
            ".1222222111.",
            "..11111111..",
        ]),
    },
    body={
        "front": (-5, -10, [".2133yy312.".replace(" ", "")[:10], "VTtuYyuTtu", "VTttuuTTtu", "VTtttTTttu", "VTtttTTttu", "uttutttutu"]),
        "side": (-4, -10, [".12332..", "VTTttuyu", "VTTtttuu", "VTTttttu", "VTTTtttu", "uttuttu."]),
        "back": (-5, -10, [".21332211.", "VTttttTttu", "VTTtttTttu", "VTTttttTtu", "VTTtttttuu", "uttutttutu"]),
    },
    arms=None))

# 4. The old miner: an iron cap with a lamp on it, a beard to the belt, a leather apron.
LOOKS.append(look("Miner", {**tones("01234", "#33364e", "#565f7a", "#8792a8", "#b8c4ce", "#eef4f2"), **tones("oyY", "#b04a24", "#e07a34", "#fbb060"), **tones("nNM", "#a83f22", "#dd6f30", "#f9a552"),
                            **tones("uTtV", "#17464e", "#2f8a86", "#1f646a", "#56b8a6"), **tones("qpP", "#2a2540", "#433e66", "#625c90"), "l": hexc("#fff6c8"), "L": hexc("#ffd95a")},
    head={
        "front": (-6, -21, [
            "....2332....",
            "..23443321..",
            ".2344LL3221.",
            ".234LllL221.",
            "2343LllL2211",
            "122222222211",
            "NnsNssNNsSnn",
            "NMnessse nNn".replace(" ", "S"),
            "NMMsessSnNNn"[:12],
            "nMMNxssNMNNn",
            ".NMMMNMMNNn.",
        ]),
        "side": (-6, -21, [
            "....2332....",
            "..23443321..",
            ".234433332L.",
            ".23433332Lll",
            "2343333222Ll",
            "12222222221.",
            "NNNnsNNNss..",
            "nNNnSssses..",
            "nNNndMssesS.",
            ".nNNMMMMMMs.",
            "..nNNMMMNMM.",
        ]),
        "back": (-6, -21, [
            "....2332....",
            "..23443321..",
            ".2344333221.",
            ".2343332221.",
            "234333222211",
            "122222222211",
            "NNMNNNNNNNnn",
            "NMNNNNMNNNnn",
            "nNNNNNNNNnn.",
            ".nNNnnNNnn..",
            "..nnnnnnn...",
        ]),
    },
    body={
        "front": (-4, -10, ["NMMMNMNn", "VNMMMNnu", "BVNMNnub", "bBBNnBbb", "BBBBBBbb", ".BBBBbb."]),
        "side": (-3, -10, ["VTNMMMN", "VTTNMMN", "VTTBNMn", "bBBBBn.", "VTTBBb.", ".uttBb."]),
        "back": (-4, -10, ["nNNNNNnn", "VBTTTTBu", "VTBTTBtu", "bBBBBBbb", "VTTtttuu", ".uttttu."]),
    },
    arms=["VT", "VT", "Tt", "BB", "bB"]))


def figure(who, facing, step=0, held=None):
    """One of the looks at one step of its walk; the origin is the ground between its feet."""
    s = Sheet(48, 48, 24, 40)
    c = who["colours"]
    bob = BOB[step] if step >= 0 else 0
    step = max(step, 0)
    legs = "side" if facing == "side" else "front"
    for x, y, rows in LEGS[legs][step]: s.rows(x, y, rows, c)
    if facing in who["extra"]:
        x, y, rows = who["extra"][facing][step]
        s.rows(x, y + bob, rows, c)
    arms = who["arms"]
    swing = [0, -1, 0, 1][step]
    x, y, rows = who["body"][facing]
    s.rows(x, y + bob, rows, c)
    if arms and facing != "side":
        s.rows(-6, -10 + bob + (1 if swing > 0 else 0), arms if swing <= 0 or True else arms, c)
        s.rows(4, -10 + bob + (1 if swing < 0 else 0), [r[0].replace("2", "T").replace("V", "T") + r[1].replace("V", "t").replace("T", "t") if r not in ("sS",) else r for r in arms], c)
    x, y, rows = who["head"][facing]
    s.rows(x, y + bob, rows, c)
    if arms and facing == "side":
        ax = -1 + [0, 2, 0, -2][step]
        for j, r in enumerate(arms[1:]):
            s.rows(ax if j > 1 else -1 + (ax + 1) // 2, -9 + bob + j, [r], c)
    s.fill(-4, 4, -3, 1, 0, 14)
    return s


if __name__ == "__main__":
    os.makedirs("build/mockups/player", exist_ok=True)
    k = 9
    cw, ch = 18 * k, 27 * k
    im = Image.new("RGB", (6 * cw + 90, len(LOOKS) * ch + 10), (96, 122, 48))
    for j, who in enumerate(LOOKS):
        words(im, 10, j * ch + 90, str(j + 1), 50)
        for i, (facing, step) in enumerate([("front", 0), ("side", 0), ("back", 0), ("front", 1), ("side", 1), ("side", 3)]):
            s = figure(who, facing, step)
            part = image(s.rgb[14:41, 15:33], k, s.on[14:41, 15:33])
            im.paste(part, (80 + i * cw, j * ch), part)
    im.save("build/mockups/player/draft.png")
