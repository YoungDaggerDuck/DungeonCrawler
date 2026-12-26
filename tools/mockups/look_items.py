# Mock-ups of the items (22 December 2026): everything gathered and worn drawn again on a square of sixteen (they are ten to
# twelve in the game), after the owner's tools (look_tools.py), and all of it in the real inventory's slots.
#
# A picture is written out as rows, a letter to a pixel, in tones of the game's own ramps (Palette.cs): the light comes from
# the upper left, an edge is the darkest tone of the thing's own colour and never black, and a tone is laid in clusters.
# Writes build/mockups/items/.

import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
from look_tools import MATERIALS, tool

WOOD = ramp("#2e1a26", "#54302a", "#80492c", "#aa6a34", "#cf9548", "#ecc474")
STONE = ramp("#332d49", "#4c4767", "#6b6a8a", "#8f92ad", "#b6bccc", "#dde3ea")
LEATHER = ramp("#2c1626", "#532a2c", "#82482e", "#ac6c3a", "#d39a54")
LEAF = ramp("#153040", "#1f5548", "#33803f", "#62ab3c", "#a5d14a", "#dcec7c")
BONE = ramp("#5a4a60", "#9a8c90", "#d3c6b4", "#f6eedc", "#ffffff")

BASE = {}
for i, ch in enumerate("abcdef"): BASE[ch] = WOOD[i]
for i, ch in enumerate("ABCDEF"): BASE[ch] = STONE[i]
for i, ch in enumerate("12345"): BASE[ch] = LEATHER[i]
for i, ch in enumerate("pqrstu"): BASE[ch] = LEAF[i]
for i, ch in enumerate("vwxyz"): BASE[ch] = BONE[i]

# R, M and Q are the lashing: plant fibre, from light to dark.
LASH = {"R": hexc("#ecd9a6"), "M": hexc("#b4935a"), "Q": hexc("#7a5a3a")}


# ---- What is gathered, and what is worn ----
#
# Drawn again after the owner's word (22 December: "you are adding too much detail/pixels that can read as noise ... Let's
# simplify some a tad"): three or four flat tones in large clusters, as in their tools, and one thing to look at.

MUSH = dict(zip("67890", ramp("#7a2f2c", "#b13e3f", "#dd5f42", "#f58a58", "#ffc08c")))
VIOLET = dict(zip("oOpPw", ramp("#4a2a78", "#6a40a4", "#8f62cc", "#b68fe6", "#e2ccfa")))
VIOLET.update(dict(zip("yY", ramp("#e8962c", "#ffe36a"))))
PINK = dict(zip("oOpPw", ramp("#8e3a62", "#c25a80", "#e88aa6", "#f8b6c8", "#ffe6ec")))
PINK.update(dict(zip("yY", ramp("#c8503c", "#ffd95a"))))
SOIL = dict(zip("mnoOP", ramp("#4a2c26", "#6b432c", "#8d5f38", "#ad7c48", "#cda068")))


def bark(*tones):
    """Wood of a tree: four tones of bark, then the cut end's rim, its ring and its heart."""
    return dict(zip("hijkmno", ramp(*tones)))


# A log is one log, and says whose it is by what still grows on it: an oak leaf, a palm's frond, a blossom, a pine's needles.
LOG = [
    "...mmkkkkkkkkk..",
    "..mnnmkkkkkkkkk.",
    ".mnnnnmjjjjjjjj.",
    ".mnoonmjjjjiijj.",
    ".mnoonmjjjjjjjj.",
    ".mnnnnmiiiiiiii.",
    ".mnnnnmiiiiiiii.",
    "..mnnmhhhhhhhhh.",
    "...mmhhhhhhhhh..",
]
LEAFY = [
    "................",
    "................",
    ".......tt..tt...",
    "......tsss.tss..",
    "......rsssjssr..",
    "........rrjsr...",
]
FROND = [
    "................",
    "....ttt.ttt.....",
    "..ttsssttsstt...",
    ".tsrr.rsr.rsst..",
    ".s....tjs...rs..",
    "......sjr....r..",
]
BLOOMING = [
    ".......PP.Pw....",
    "......PwwPwP....",
    ".......wYywP....",
    "......PwyYpp.PP.",
    "......pPwPpOPwwp",
    ".......OpjO.pwP.",
]
NEEDLES = [
    "........t.......",
    ".......tst......",
    "......t.s.t.t...",
    "......stststst..",
    ".......rsjsrs...",
    "........rjr.r...",
]

WOODS = {
    "wood": (LEAFY, bark("#5c3329", "#84502e", "#b0723a", "#d39a50", "#8a5630", "#e0b36a", "#f8e0a4"), dict(r=LEAF[2], s=LEAF[3], t=LEAF[4])),
    "palm wood": (FROND, bark("#75593a", "#a07e4e", "#c9a566", "#e6cb8e", "#a07e4e", "#f0dca6", "#fff6d8"), dict(zip("rst", ramp("#2c7a4a", "#4aa65a", "#8fd46a")))),
    "cherry wood": (BLOOMING, bark("#46202e", "#6e3040", "#97484e", "#bd6c62", "#6e3040", "#edb588", "#fbdcae"), PINK),
    "pine wood": (NEEDLES, bark("#33232a", "#4e3635", "#6d4e40", "#906c50", "#4e3635", "#c69c70", "#e6c698"), dict(zip("rst", ramp("#1d4f4a", "#2f7a5e", "#58ac74")))),
}

ROCK = [
    "................",
    "......EEEE......",
    ".....EEEEEDD....",
    "....EFFEEEDDD...",
    "...EFFEEEDDDDC..",
    "..EEFEEEEDDDCC..",
    "..EEEEEEDDDDCC..",
    ".EEEEEEEDDDCCC..",
    ".DDDEEEDDDCCCCC.",
    ".DDDDDEDDCCEECB.",
    ".DDDDDDCCCEEEDC.",
    ".CCDDDCCCEEDDDC.",
    "..CCCCCBBDDDDCC.",
    "..BBBBBBBCCCCCB.",
    "...BBBBBBBCCCB..",
    "................",
]

CLOD = [
    "................",
    "................",
    "......PPP.......",
    ".....PPOOOo.....",
    "....PPOOOooo....",
    "...POOOOooonn...",
    "..POOOOOoonnnn..",
    "..OOOOooonDDnn..",
    ".OOOOooooDCnnnm.",
    ".OOoooooonnnnmm.",
    ".ooooonnnnnnnmm.",
    ".ooonnnnmmnnmmm.",
    "..nnnnmmmmmmmm..",
    "...mmmmmmmmm....",
    "................",
    "................",
]

TUFT = [
    "................",
    "................",
    ".....tttt.......",
    "....tuuttsss....",
    "...ttuttsssss...",
    "...tttssssssr...",
    "..ttssssssrrtt..",
    ".tuuttssrrtuttss",
    "tuuttsssrttttsss",
    "tttsssssrttssssr",
    "ttssssssrssssssr",
    "sssssssrrsssssrr",
    "rsssssrrqrsssrrq",
    ".rrrrrrqqqrrrrq.",
    "..qqqqqq..qqqq..",
    "................",
]

CAP = [
    "................",
    ".....99998......",
    "...999999988....",
    "..9zz99999887...",
    ".99zz999zz8887..",
    ".9999999zz88877.",
    "9999999888888877",
    "99zz988888888877",
    "88zz888888zz7777",
    ".7777777777z777.",
    "...66xwwwwx66...",
    ".....yyyxxw.....",
    ".....yyyxxw.....",
    ".....yyyxxw.....",
    ".....yyyxxw.....",
    "......yxxw......",
]

FLOWER = [
    "......PPp.......",
    ".....PPPpO......",
    "..PPp.PPpO.PPp..",
    ".PPPPpPppOPPPpO.",
    ".PPPppOYyOppppO.",
    "..ppOOYYYyOOpO..",
    "...OPpyYyyPpO...",
    "..PPPpOyyOppPO..",
    ".PPPPpOPpOOpppO.",
    ".PPPpO.PPpOOppO.",
    "..OpO..PppO.OO..",
    ".......OpO......",
    "...tt...s.......",
    "...stts.s.......",
    "....rsssr.......",
    "........r.......",
]

SPRIG = [
    "..........PP.Pw.",
    ".........PwwPwP.",
    "..PP.Pw..PwYywP.",
    ".PwwPwPp..pyYpPp",
    ".PwYywPp.PwpwPpO",
    "..pyYpP..PPOPPO.",
    ".PwPwPpO.bOp.O..",
    ".PPOPPO.cb......",
    "..O.pO.cb.PP.P..",
    "......cb.PwwPwP.",
    ".st..dcb.PwYywp.",
    ".sts.db.b.pyYpO.",
    "..rsdcb..PwpPpO.",
    "...edb....PO.O..",
    "..edb...........",
    "..db............",
]

# What is worn, a second time (the owner, 23 December, of the Blossom set in gear.py: "New armor way better than old! Fix old in a better style
# like the new one!"): three materials to a piece, moss, leather and fleece, each in clean tones lit from the upper left, one thing on it to look
# at, and a shape one knows at a glance. The hood has a sprout, the jerkin a mantle and a skirt of leaves over leather, the leggings knees and
# boots of leather, the charm a glowing mushroom cut into it; the crown of the temple has three of them, on a ring of bark and moss.
WORN = {**dict(zip("12345", ramp("#1d4a3a", "#2f6e3e", "#549a3f", "#86c046", "#c3e268"))), **dict(zip("yY", ramp("#c9ab7c", "#f5e6bd"))), **dict(zip("dD", ramp("#24404a", "#1b323e"))),
        **dict(zip("bBlLgG", ramp("#46242a", "#7a4129", "#8f5630", "#bd7d43", "#d08a2c", "#ffd95a"))), **dict(zip("utTw", ramp("#2b8a8c", "#4fc7b4", "#8eecc8", "#e2fff0"))),
        **dict(zip("sSzxv", ramp("#9aa3bd", "#e9edf4", "#2f7a3c", "#8cc94a", "#e6f78c"))), **dict(zip("mnopqrR", ramp("#4a4766", "#6d6c8c", "#9698b4", "#c3c8d8", "#f0f3f7", "#8f5630", "#d9a25a")))}

HOOD = [
    ".........xvvv...",
    "........xvvxxz..",
    "...xvx..xvxxz...",
    "....zxx.xxzz....",
    ".....zzzz.......",
    "....445z43333...",
    "..4555YYYY3332..",
    ".4555YddddY3322.",
    ".455YddDDddY322.",
    ".455YdDDDDdY322.",
    ".444YdDDDDdY221.",
    ".3444YddddY2221.",
    "..33bBBGGBBb22..",
    ".343.3bggb2.221.",
    "................",
    "................",
]

TUNIC = [
    "................",
    "....45yYYy43....",
    "..45544yy43332..",
    ".45555444333322.",
    "4555443443333222",
    "454344L34L3l3221",
    "344.LYLLLYll.221",
    "YyY.LLYLYLll.yYy",
    "....LLLYLLll....",
    "....bBBGGBBb....",
    "....44433332....",
    "...4553433322...",
    "...4543433322...",
    "...34.433.322...",
    "....3..3...2....",
    "................",
]

LEGGINGS = [
    "................",
    "...bBBBGGBBb....",
    "...455433332....",
    "...455433332....",
    "...4543.33322...",
    "...4543.33322...",
    "...4LLl.3LLl2...",
    "...4LLl.3LLl2...",
    "...3443.33222...",
    "..yYYYy.yYYYy...",
    "..LLLll.LLLll...",
    "..LLlll.LLlll...",
    ".LLLLll.LLLLlll.",
    ".LlLLLl.LlLLLll.",
    ".bbbbbb.bbbbbbb.",
    "................",
]

CHARM = [
    "....RR....rr....",
    "...R........r...",
    "..R..........r..",
    "..R..........r..",
    "...R........r...",
    "....RR....rr....",
    "......RGGr......",
    "......GGGg......",
    "....oppppoon....",
    "...oqqpTTToon...",
    "...opqTTwTTnnm..",
    "...oppttttunnm..",
    "...ooppoTonnnm..",
    "...noopoTonnmm..",
    "....nnoonnnmm...",
    ".....nnnmmmm....",
]

CROWN = [
    "......tTTt......",
    ".....tTwTTt.....",
    ".....TTTTTt.....",
    ".tTt.uuttuu.tTt.",
    "tTwTt..Ss..tTwTt",
    "uuttu..Ss..uuttu",
    "..Ss...Ss...Ss..",
    "..SsbbbSsbbbSs..",
    ".5SsddddddddSs3.",
    "454LBBddddBBl332",
    "4555LLBBBBLl3332",
    ".44544LLLl43322.",
    "..334443443322..",
    "....33..33.2....",
    "................",
    "................",
]


# A coal of an ember slime: its crust broken open, and the fire in it.
COAL = [
    "................",
    "......dddd......",
    "....ddcccbdd....",
    "...dccccYbbbd...",
    "..dccccyWYbbbd..",
    "..dccbyYWYybbbd.",
    ".dccbboyYYybbbd.",
    ".dcbbyYyooyobbad",
    ".dbbyWYybbbobaad",
    ".dbboyYyobbbaaad",
    "..dbbboobbbbaaad",
    "..dabbbbbbbaaad.",
    "...daaaaaaaaad..",
    "....dddaaaddd...",
    ".......ddd......",
    "................",
]
COALS = dict(zip("dabcoyYW", ramp("#3e252b", "#4d3032", "#66423d", "#8a5e50", "#c23c18", "#f47a22", "#ffc43e", "#fff3b0")))


def gel():
    """A lump of jelly, as a moss slime is without its face."""
    from slimes import slime
    s = Sheet(16, 16)
    of = slime("moss", w=12, high=9, mood="none", bare=True)
    for y in range(16):
        for x in range(16):
            c = of.get(x - 8, y - 14)
            if c is not None: s.put(x, y, c)
    for x, y, c in ((10, 9, "#90e08e"), (6, 11, "#90e08e")): s.put(x, y, hexc(c))
    return s


# The workbench as it stands in the world, a tile across: nine rows of its top over its front, as a wall is seen.
BENCH = [
    ".eeeeeeeeeeeeee.",
    "eeeeEEeeeeeeeeed",
    "eeeEFEmmeeeeeeed",
    "eeeEEEeemmeeeeed",
    "eeeeEeeeeemmeeed",
    "eddddddddddddded",
    "eeeeeeeeeeeeeeed",
    "ffffffffffffffff",
    "dddddddddddddddc",
    "cccccccccccccccb",
    "bbbbbbbbbbbbbbbb",
    "ddc..........ddc",
    "ddcbbbbbbbbbbddc",
    "ddceeeeeeeeeeddc",
    "ddcccccccccccddc",
    "ddc..........ddc",
    "ccb..........ccb",
]


def sprite(rows, colours=None):
    w, high = len(rows[0]), len(rows)
    s = Sheet(w, high)
    for r in rows:
        assert len(r) == w, (len(r), r)
    s.rows(0, 0, rows, {**BASE, **LASH, **(colours or {})})
    return s


def on_well(s, scale, back=(38, 34, 52)):
    return image(s.rgb, scale, s.on, back)


def log(growing, tones, sprig):
    """A log and what grows on it, sixteen by sixteen."""
    s = Sheet(16, 16)
    s.rows(0, 6, LOG, tones)
    s.rows(0, 0, growing, {**sprig, "j": tones["j"]})
    return s


def goods():
    """What is gathered and what is worn: a name and its picture."""
    out = [(name, log(*what)) for name, what in WOODS.items()]
    out += [("stone", sprite(ROCK)), ("earth", sprite(CLOD, SOIL)), ("moss", sprite(TUFT)), ("mushroom", sprite(CAP, MUSH)),
            ("bloom", sprite(FLOWER, VIOLET)), ("blossom", sprite(SPRIG, PINK)), ("moss hood", sprite(HOOD, WORN)),
            ("moss tunic", sprite(TUNIC, WORN)), ("moss leggings", sprite(LEGGINGS, WORN)), ("pebble charm", sprite(CHARM, WORN)), ("glowcap crown", sprite(CROWN, WORN)),
            ("gel", gel()), ("ember", sprite(COAL, COALS))]
    return out


# ---- The items as the game has them now, read from its own source (ItemArt.cs) ----

def now():
    """The pictures the game has today, by the name of the method or the item that paints each."""
    code = open("src/Game.Client/Art/ItemArt.cs").read()
    tone = dict(re.findall(r"public static readonly Rgba\[\] (\w+) = Ramp\(([^)]*)\)", open("src/Game.Client/Art/Palette.cs").read()))
    tone = {name: re.findall(r"#[0-9a-f]{6}", steps) for name, steps in tone.items()}

    def paint(rows, colours):
        s = Sheet(max(map(len, rows)), len(rows))
        s.rows(0, 0, rows, {ch: hexc(tone[r][int(i)]) for ch, (r, i) in colours.items()})
        return s

    def method(name):
        body = code[code.index("PixelCanvas " + name + "("):]
        body = body[:body.index("\n\n")]
        short = dict(re.findall(r"(\w) = Palette\.(\w+)", body))
        colours = {ch: (short.get(r.split(".")[-1], r.split(".")[-1]), i) for ch, r, i in re.findall(r"\{ '(.)', ([\w.]+)\[(\d)\] \}", body)}
        return paint(re.findall(r'^\s+"([^"]+)",$', body, re.M), colours)

    out = {name: method(name) for name in ("WoodPick", "StonePick", "WoodSword", "StoneSword", "WoodBow", "Mushroom", "Bloom", "Blossom", "PebbleCharm")}
    lump = re.findall(r'^\s+"([^"]+)",$', code[code.index("PixelCanvas Lump("):code.index("PixelCanvas Wood()")], re.M)
    logs = re.findall(r'^\s+"([^"]+)",$', code[code.index("PixelCanvas Logs("):code.index("PixelCanvas Mushroom(")], re.M)
    for name, r, at in (("Stone", "Stone", (1, 2, 3, 4)), ("Earth", "Ochre", (2, 3, 4, 5)), ("Moss", "Leaf", (1, 2, 3, 4))):
        out[name] = paint(lump, {ch: (r, i) for ch, i in zip("smML", at)})
    out["Wood"] = paint(logs, {ch: ("Wood", i) for ch, i in zip("dmlhL", (1, 2, 3, 4, 5))})
    for name in ("MossHood", "MossTunic", "MossLeggings"):
        rows = re.findall(r'"([^"]+)"', re.search("Items." + name + r" => Moss\(\[(.*?)\]\)", code).group(1))
        out[name] = paint(rows, {"a": ("Leaf", 2), "B": ("Leaf", 3), "L": ("Leaf", 4)})
    bench = open("src/Game.Client/Art/ObjectArt.cs").read()
    bench = bench[bench.index("Picture Workbench()"):]
    rows = re.findall(r'^\s+"([^"]+)",$', bench[:bench.index("return")], re.M)
    out["Workbench"] = paint(rows, dict(d=("Wood", 1), m=("Wood", 2), l=("Wood", 3), h=("Wood", 4), s=("Stone", 1), t=("Stone", 2), T=("Stone", 3)))
    return out


# ---- The sheets ----

NIGHT, WELL = (24, 22, 34), (38, 34, 52)


def middle(im, s, x, y, k, side=16):
    """A sprite in the middle of a well a side across."""
    im.paste(Image.new("RGB", (side * k, side * k), WELL), (x, y))
    pic = image(s.rgb, k, s.on)
    im.paste(pic, (x + (side * k - pic.width) // 2, y + (side * k - pic.height) // 2), pic)


def goods_sheet():
    k, gap = 9, 12
    old = now()
    pairs = [("Wood", "wood"), ("Stone", "stone"), ("Earth", "earth"), ("Moss", "moss"), ("Mushroom", "mushroom"), ("Bloom", "bloom"),
             ("Blossom", "blossom"), ("MossHood", "moss hood"), ("MossTunic", "moss tunic"), ("MossLeggings", "moss leggings"),
             ("PebbleCharm", "pebble charm"), ("Workbench", "workbench")]
    new = dict(goods() + [("workbench", sprite(BENCH, {"m": hexc("#744434")}))])
    side = 20
    wide = 2 * side * k + 6 + 26
    im = Image.new("RGB", (24 + 4 * wide, 92 + 3 * (side * k + 44) + side * k + 60), NIGHT)
    words(im, 24, 20, "Everything else: now, and new", 34)
    for n, (was, name) in enumerate(pairs):
        x, y = 24 + n % 4 * wide, 84 + n // 4 * (side * k + 44)
        middle(im, old[was], x, y, k, side)
        middle(im, new[name], x + side * k + 6, y, k, side)
        words(im, x + side * k + 3, y + side * k + 16, name.capitalize(), 18, "#d8d0ea", anchor="mm")
    y = 84 + 3 * (side * k + 44)
    words(im, 24, y + 70, "Each tree's\nown wood", 26)
    for n, name in enumerate(WOODS):
        x = 260 + n * (side * k + 60)
        middle(im, new[name], x, y, k, side)
        words(im, x + side * k // 2, y + side * k + 16, name.capitalize(), 18, "#d8d0ea", anchor="mm")
    return im


def in_the_bag():
    """The inventory of the real window (BuildKitShots), its slots filled with these, three game pixels to a pixel."""
    im = Image.open("build/shots/build/20-recipes.png").convert("RGB")
    well = im.crop((312, 435, 372, 495))

    def put(s, x, y, clear=True):
        if clear: im.paste(well, (x, y))
        pic = image(s.rgb, 3, s.on)
        im.paste(pic, (x + (20 - s.on.shape[1]) // 2 * 3, y + (20 - s.on.shape[0]) // 2 * 3), pic)

    new = dict(goods() + [("workbench", sprite(BENCH, {"m": hexc("#744434")}))])
    kinds = ["sword", "pick", "axe", "shovel", "hoe", "bow"]
    side = {"Wood": list(WOODS), "Stone": ["stone", "earth", "moss", "mushroom"], "Iron": ["bloom", "blossom", "workbench"]}
    for j, (material, others) in enumerate(side.items()):
        y = 435 + j * 66
        for i, kind in enumerate(kinds): put(tool(kind, material), 312 + i * 66, y)
        for i, name in enumerate(others): put(new[name], 312 + (6 + i) * 66, y)
    for i in range(10): put(tool(kinds[i % 5], ("Copper", "Gold")[i // 5]), 312 + i * 66, 645)
    dark = Image.new("RGB", (54, 54), (28, 24, 35))
    for i, name in enumerate(["moss hood", "moss tunic", "moss leggings", "pebble charm"]):
        im.paste(dark, (315 + i * 66, 339))
        put(new[name], 312 + i * 66, 336, clear=False)
    return im.crop((230, 262, 1230, 720))


if __name__ == "__main__":
    os.makedirs("build/mockups/items", exist_ok=True)
    goods_sheet().save("build/mockups/items/2-goods.png")
    in_the_bag().save("build/mockups/items/3-in-the-bag.png")
