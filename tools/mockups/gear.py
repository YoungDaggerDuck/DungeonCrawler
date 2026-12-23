# What is worn, on the explorer and as items (23 December 2026). First the Blossom set and what else the Blushgrove gives (the owner: "The place should also be rewarding, so doing some of the quests should provide something useful. Maybe an armor set or something"); then, after the owner's word on it ("New armor way better than old! Fix old in a better style
# like the new one!"), the moss set, the pebble charm and the glowcap crown again. What makes the new ones better, and holds for all of them now: three materials to a thing, each in four clean tones with its light on the upper left (straw, ribbon, blossom; moss, leather, fleece), one thing on it to look at, and a shape one knows at a glance.
#
# The items of the game's own armour are drawn in look_items.py, from where export_items.py takes them; here are the ones that are new, and all of them as worn. A figure is put together as look_player.py does it, from a head, a body with its arms, and legs; a piece of gear brings its own, in letters of its own, so any piece goes with any other.
#
# The sheets for the owner are laid out by gear_sheet.py.

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import look_player as P  # noqa: E402
from kit import Sheet, hexc, ramp  # noqa: E402

EXPLORER = P.LOOKS[1]


def of(letters, *hexes): return dict(zip(letters, ramp(*hexes)))


def over(rows, small, x, y):
    """A few pixels laid over others, both written out."""
    out = [list(r) for r in rows]
    for j, r in enumerate(small):
        for i, c in enumerate(r):
            if c != ".": out[y + j][x + i] = c
    return ["".join(r) for r in out]


STRAWED, RIBBON, PETAL = of("01234", "#8a5630", "#b97c38", "#dba54a", "#f3cb70", "#fdeaa8"), of("rR", "#9c3a62", "#d8688c"), of("wWk", "#f29ab4", "#ffe9ee", "#ffd04a")
SILK, FLEECE, SASH = of("utTV", "#b3577c", "#e085a0", "#f5afc0", "#ffd8df"), of("cyY", "#c2a08e", "#ecd6bb", "#fff6e6"), of("bBG", "#74294e", "#a53f6b", "#ffd95a")
MOSS, WOOL, HIDE, LEAF = of("12345", "#1d4a3a", "#2f6e3e", "#549a3f", "#86c046", "#c3e268"), of("yY", "#c9ab7c", "#f5e6bd"), of("bBlLgG", "#46242a", "#7a4129", "#8f5630", "#bd7d43", "#d08a2c", "#ffd95a"), of("zxv", "#2f6e3e", "#74b845", "#e2f58c")
GLOW, STEM = of("utTq", "#2b8a8c", "#4fc7b4", "#8eecc8", "#e2fff0"), of("sS", "#9aa3bd", "#e9edf4")
FACE = {**P.SKIN, **P.EYE, **P.HAIR}
FLOWER, FLOWER5, FLOWER3 = ["..WW..", "WwWWwW", "WWkkWW", ".wkkw.", ".WwwW."], [".WW..", "WWkWW", "WwkwW", ".WwW.", ".w.w."], [".W.", "WkW", ".w."]


# ------------------------------------------------------------------------------------------------------------ worn: heads

_BRIM = [".....233321.....", "....23444321....", "....23443321....", "....rRRRRRrr....", ".223rRRRRRrr221.", "2344333333333221", "2443333333332211", "1233333333322110", ".00111111111100."]
HAT = (-8, -24, {
    "front": over(_BRIM + ["..nnNnsNnsNnnn..", "..nNssesseSnn...", "...nssesseSd....", "....xssssxS.....", ".....sSSSd......"], FLOWER5, 2, 2),
    "side": over(_BRIM + ["..nnNNNnnnsnn...", "..nNNNnSssses...", "..rnNNndssses...", "..RrnnndxsssS...", "..R...ddsSS....."], FLOWER5, 8, 2),
    "back": _BRIM[:5] + ["2344333RR3333221", "244333RrRr332211", "12333RR3rR322110", ".0011R111R11100.", "..nnNRNNNRnnnn..", "..nNNRnNNrNnn...", "...nNNnnNNnn....", "....nnnnnnn.....", ".....dSSdd......"]}, {**FACE, **STRAWED, **RIBBON, **PETAL})

_SPROUT = [".......xvvv...", "......xvvxxz..", ".xvx..xxxxz...", "..zxx.xzzz....", "....zzz.......", "....44zz33...."]
HOOD = (-7, -26, {
    "front": _SPROUT + ["..4455443332..", ".445544433332.", ".455YYYYYY332.", "455YnNNNNnY322", "455YNnNNsnY322", "444YnsNNssY322", "444YsesseSY321", "344YsesseSY321", ".34YxssssxY21.", "..33yYYYYy22.."],
    "side": _SPROUT + ["..4455443332..", ".4455444333YY.", ".455444333YYn.", "455444333YNNn.", "45544433YNNNn.", "44444332YNssn.", "4444333Yssses.", "3444332Yssses.", ".344332YxsssS.", "..333322yYYy.."],
    "back": _SPROUT + ["..4455443332..", ".445544433332.", ".455544433332.", "45554443333322", "45554443333322", "44554443333222", "44544433333221", "34444333332221", ".344433333221.", "..3333322222.."]}, {**FACE, **MOSS, **WOOL, **LEAF})


def crown():
    """The glowcap crown, on the explorer's own hair."""
    ring = ["....tTTt....", ".tT.TqTt.tT.", "tTqTuttutTqT", "uttu.Ss.uttu", ".Ss..Ss..Ss.", "4Ss45Ss44Ss3", "3444334433.2"]; heads = {}
    for k, (x, y, rows) in EXPLORER["head"].items(): heads[k] = [a.translate(_HAIRY) for a in ["." * 12] * 4 + list(rows)]; heads[k] = over(heads[k], ring, 0, 0)
    c = {**EXPLORER["colours"]}; return (-6, -26, heads, {**{chr(0x2460 + i): c[a] for i, a in enumerate(_LETTERS) if a in c}, **GLOW, **STEM, **MOSS})


_LETTERS = "bBGdSsxezoyYnNMglLhuTtV"; _HAIRY = str.maketrans({a: chr(0x2460 + i) for i, a in enumerate(_LETTERS)})


# ------------------------------------------------------------------------------------------------------------ worn: bodies and arms, legs

ROBE = ({"front": (-4, -10, ["TYYyyYYt", "VTYYyYtu", "VTTYYttu", "bBBGGBBb", "VTTTuttu", "VTTTuttu", ".TTTutt."]), "side": (-3, -10, ["TYYyYt", "VTTYYu", "VTTTYu", "bBBBGb", "VTTTuu", "VTTTtu", ".TTtu."]),
         "back": (-4, -10, ["tyYYYYyt", "VTTyyttu", "VTTWWttu", "bBBGGBBb", "VTTBBttu", "VTTTtttu", ".TTTttu."])}, ["VT", "VT", "Tt", "Yy", "sS"], {**P.SKIN, **SILK, **FLEECE, **SASH, **PETAL})
JERKIN = ({"front": (-4, -10, ["45YyyY33", "454LLl32", "4LLYyLl2", "bBBGGBBb", "45443332", "45433432", "4.43.3.2"]), "side": (-3, -10, ["45yYy3", "45543l", "4L43Ll", "bBBBGb", "454332", "454332", "4.43.2"]),
           "back": (-4, -10, ["45444332", "45544332", "4L43L3l2", "bBBBBBBb", "45443332", "45433432", "4.43.3.2"])}, ["VT", "Tt", "Tt", "Yy", "sS"], {**P.SKIN, **MOSS, **WOOL, **HIDE, **of("utTV", "#2f6e3e", "#549a3f", "#86c046", "#c3e268")})
SANDALS = {**of("qpP", "#4e3350", "#6d4a6c", "#8f6888"), **of("jKJ", "#6a3e2c", "#a86c40", "#ee8fac")}
BOOTS = {**of("qpP", "#1b3f3a", "#28594a", "#3b7a5a"), **of("jKJ", "#5a3226", "#9a6036", "#ecd9a6")}


def wearing(head=None, body=None, legs=None):
    """The explorer in these pieces, a look as look_player.py has them. Each part keeps letters of its own: they are moved to signs no other part uses (but the arms', which look_player.py shades by their letters)."""
    c = dict(EXPLORER["colours"]); o = dict(EXPLORER)
    def moved(rows, colours, base): t = str.maketrans({a: chr(base + i) for i, a in enumerate(colours)}); c.update({chr(base + i): v for i, v in enumerate(colours.values())}); return [r.translate(t) for r in rows]
    if head: x, y, rows, colours = head; o["head"] = {k: (x, y, moved(r, colours, 0x4E00)) for k, r in rows.items()}
    if body: rows, arms, colours = body; o["body"] = {k: (x, y, moved(r, colours, 0x5000)) for k, (x, y, r) in rows.items()}; o["arms"] = arms; c.update({a: colours[a] for a in "utTVyY" if a in colours})
    if legs: c.update(legs)
    o["colours"] = c; return o


BLOSSOM = [wearing(HAT), wearing(HAT, ROBE), wearing(HAT, ROBE, SANDALS)]                      # as one comes by them in the Blushgrove
MOSSY = wearing(HOOD, JERKIN, BOOTS)
CROWNED = wearing(crown(), JERKIN, BOOTS)


# ------------------------------------------------------------------------------------------------------------ the items that are new

ITEMS = {
    "Blossom hat": (over(over(["................", ".....233321.....", "....23444321....", "...2344433211...", "...2343333211...", "...rRRRRRRrrr...", ".22rrRRRRRrrr11.", "2344333333222211", "2443333333332211", "1233333333322110", ".01222222222110.", "...0011111100...", "................", "................", "................", "................"], FLOWER, 1, 4), ["zx", "x."], 7, 8), {**STRAWED, **RIBBON, **PETAL, **of("xz", "#3f7c48", "#86bb5c")}),
    "Blossom robe": (over(["................", "....VTYYYYTt....", "..VVTTYyyYttuu..", ".VVTTTTYYtttttu.", "VVTTTTTYYttttttu", "VTTTTTTYYyttttuu", "VTTTuTTTYYtuttuu", "YyTu.TTTTYt.utYy", "....bBBBGBBb....", "....bBBGGGBb....", "....TTTTuttt....", "...VTTTTuttttu..", "...VTTTTuttttu..", "...VTTTtutttuu..", "...tttttuuuuuu..", "................"], FLOWER3, 4, 11), {**SILK, **FLEECE, **SASH, **PETAL}),
    "Blossom sandals": (over(over(["................", "................", "..2332....2332..", ".233321..233321.", ".233R21..233R21.", ".2RRRr1..2RRRr1.", ".RR33rr..RR33rr.", ".R3332r..R3332r.", ".R3332r..R3332r.", ".233321..233321.", ".233321..233321.", ".123321..123321.", ".112211..112211.", "..1111....1111..", "..0000....0000..", "................"], FLOWER3, 2, 3), FLOWER3, 11, 3), {**STRAWED, **RIBBON, **PETAL}),
    "Koi pearl": (["....RR....rr....", "...R........r...", "..R..........r..", "..R..........r..", "...R........r...", "....RR....rr....", "......RGGr......", "......GGGa......", ".....WWWOOo.....", "....WVVWOOOo....", "...WVVWWOOOOq...", "...WVWWWWOOoq...", "...WWWWWWWwwq...", "...wOOWWWwwqq...", "....oOOwwwqq....", ".....oqqqqq....."], {**RIBBON, **of("VWwqOoGa", "#ffffff", "#fbf0f0", "#dccfdf", "#a193b8", "#ff9248", "#d4552c", "#ffd95a", "#c98a34")}),
    "Flask of tea": (over(["................", "......cYYc......", "......cyyc......", ".....RrrrrR.....", "....LLLgggg.....", "....LLLgggg.....", "....gggGGGG.....", "....LLLgggg.....", "....LLLgggg.....", "....LLLgggg.....", "....LLLgggg.....", "....gggGGGG.....", "....LLLgggg.....", "....LLLgggg.....", ".....gggGG......", "................"], FLOWER3, 6, 8), {**FLEECE, **RIBBON, **PETAL, **of("gLG", "#4f8a4a", "#8cc05a", "#2f6440")}),
    "Heart of the old cherry": (over(["................", "...hhh...hhh....", "..hHHHh.hHHhh...", ".hHPPHHhHHHHhh..", ".hHPPHHHHHHHhh..", ".hHPHHHHHHHHhh..", ".hHHHHHHHHHHhh..", "..hHHHHHHHHhh...", "...hHHHHHHhh....", "....hHHHHhh.....", ".....hHHhh......", "......hhh.......", ".......h........", "................", "................", "................"], FLOWER, 7, 6), {**PETAL, **of("hHP", "#a82a48", "#e8485c", "#ffa0a0")}),
}


def item(name): rows, colours = ITEMS[name]; s = Sheet(16, 16, 8, 16); s.rows(-8, -16, rows, colours); s.cast = s.glow = None; return s
