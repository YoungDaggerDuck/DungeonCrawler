# Mock-ups of the character (22 December 2026), for the owner to choose from: four looks, each seen from the front, the side
# and the back, each with a walk of four steps and a blow (the game has neither yet: its figure stands still and bobs), and with
# the owner's tools (look_tools.py) in its hand.
#
# A figure is put together from parts, as FigureArt.cs does it: legs, body, arms, head, on a frame whose feet stand at
# (0, 0), 21 pixels high and 12 wide, half of it head. A part is rows of letters in the look's own colours. No outline: where
# a figure ends, its own colours end a shade darker. Writes build/mockups/player/.

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
from look_tools import tool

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

# ---- The walk ----
#
# Four steps: one foot down, the pass with the body a pixel up, the other foot down, the pass again. From the front a foot
# that is behind is seen shorter; from the side the legs part.

STEPS = {
    "front": [
        (-4, -4, ["pPp..Ppq", "pPp..KJj", "KJK..jjj", "KKj....."]),
        (-4, -5, ["pPp..Ppq", "pPp..Ppq", "pPp..Ppq", "KJK..JKj", "KKj..KKj"]),
        (-4, -4, ["pPp..Ppq", "KJK..Ppq", "jjj..JKj", ".....KKj"]),
        (-4, -5, ["pPp..Ppq", "pPp..Ppq", "pPp..Ppq", "KJK..JKj", "KKj..KKj"]),
    ],
    "side": [
        (-5, -4, ["...pPPq...", "..qpq.PPp.", "jjKq..KJJ.", ".jj...KJJK"]),
        (-3, -5, [".pPPq.", ".pPPq.", ".pPqq.", ".KJKj.", ".KJJKj"]),
        (-5, -4, ["...pPPq...", "..PPp.qpq.", ".JJK..qKj.", ".KJJ..jKjj"]),
        (-3, -5, [".pPPq.", ".pPPq.", ".qqPp.", ".jKJK.", ".jKJJK"]),
    ],
}
STAND = {
    "front": (-4, -4, ["pPp..Ppq", "pPp..Ppq", "KJK..JKj", "KKj..KKj"]),
    "side": (-3, -4, [".pPPq.", ".pPPq.", ".KJKj.", ".KJJKj"]),
}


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
        "front": (-6, -24, [
            ".33......32.",
            ".3i2....3i2.",
            ".3iI2..23I2.",
            ".23I233323I1",
            "..23444332..",
            ".2344433321.",
            ".3443333221.",
            "234333332221",
            "2332nnNn2221",
            "232nNMNNn211",
            "222NessesN11",
            "122sessesd11",
            ".11xssssxd1.",
            "..11sSSd11..",
        ]),
        "side": (-6, -24, [
            "..332.......",
            "..3332......",
            "...3Ii2.....",
            "....3I33....",
            "..23344332..",
            ".2344433332.",
            ".3443333322.",
            "2343333332n.",
            "233333332nMN",
            "23333332nNss",
            "2233332nNses",
            "1222222dsses",
            ".122221dxssS",
            "..11111dsS..",
        ]),
        "back": (-6, -24, [
            ".23......32.",
            ".332....332.",
            ".3332..2332.",
            ".23333323321",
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
        "front": (-5, -10, [".V33yYy32.", "VTtuYyuTtu", "VTttuuTTtu", "VTtttTTttu", "VTtttTTttu", "uttutttutu"]),
        "side": (-4, -10, [".V332yY.", "VTTttuyu", "VTTtttuu", "VTTttttu", "VTTTtttu", "uttuttu."]),
        "back": (-5, -10, [".V333322u.", "VTttttTttu", "VTTtttTttu", "VTTttttTtu", "VTTtttttuu", "uttutttutu"]),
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
            "NnNNssssNNnn",
            "NMnsessesnNn",
            "NMMsesseSNNn",
            "nMMNxSSxNMNn",
            ".NMMNNNNMNn.",
        ]),
        "side": (-6, -21, [
            "....2332....",
            "..23443321..",
            ".234433332L.",
            ".23433332Lll",
            "2343333222Ll",
            "12222222221.",
            "NNNnsNNNNs..",
            "nNNnsssses..",
            "nNNndssses..",
            ".nNNNMxsssS.",
            "..nNNMMMMMN.",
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


def figure(who, facing, step=None, held=None):
    """One of the looks, standing (None), at a step of its walk (0 to 3) or of a blow ("up", "over", "down"; from the side), with a
    tool in its hand or none; the origin is the ground between its feet."""
    s = Sheet(64, 56, 32, 44)
    c = who["colours"]
    blow = step if isinstance(step, str) else None
    walk = step if isinstance(step, int) else None
    if not blow: held = None                                    # a tool is seen only while it is used, never standing or walking
    side = facing == "side"
    x, y, rows = STAND["side" if side else "front"] if walk is None else STEPS["side" if side else "front"][walk]
    if blow: x, y, rows = STEPS["side"][0]
    bob = -1 if walk in (1, 3) else 0
    lean = {"up": -1, "over": 0, "down": 1}.get(blow, 0)
    arms = who["arms"] or ["VT", "VT", "Tt", "sS", "sS"]
    sleeve = [r.replace("2", "T").replace("V", "T") for r in arms]
    hand = None
    if facing == "back" and held: hand = (5, -5 + bob)
    if facing == "front" and held: hand = (-6, -5 + bob)

    def tool_at(sheet, X, Y, flip, turn=False):
        """The tool with its bright band in the hand; it points up and to the left as drawn."""
        for j, i in zip(*np.nonzero(sheet.on)):
            u, v = i - 9, j - 9
            if flip: u = -u
            if turn: v = -v
            s.put(X + u, Y + v, sheet.rgb[j, i])

    if hand and facing == "back": tool_at(held, *hand, True)
    s.rows(x, y, rows, c)
    if side and "side" in who["extra"]:
        ex, ey, er = who["extra"]["side"][walk or 0]
        s.rows(ex + lean, ey + bob, er, c)
    bx, by, br = who["body"][facing]
    s.rows(bx + lean, by + bob, br, c)
    if not side and (who["arms"] or held):
        left, right = {0: (0, 1), 2: (1, 0)}.get(walk, (0, 0))
        if held: left = right = 0
        s.rows(-6, -10 + bob + left, arms, c)
        s.rows(4, -10 + bob + right, [r if r == "sS" else r[0].replace("2", "T").replace("V", "T") + r[1].replace("V", "t").replace("T", "t") for r in arms], c)
    if hand and facing == "front":
        tool_at(held, *hand, False)
        s.rows(-6, -6 + bob, ["sS", "sS"][:1] if arms[-2] != "sS" else ["sS"], c)
    hx, hy, hr = who["head"][facing]
    if blow == "up":                                            # the arm goes up behind the head
        tool_at(held, -3, -16, False)
        s.rows(-3, -14, ["sS", "Tt", "Tt", "Tt"], {**c, **{"T": c.get("T"), "t": c.get("t")}})
    s.rows(hx + lean, hy + bob, hr, c)
    if side and blow is None and (who["arms"] or held):
        ax = {None: -1, 0: 1, 1: -1, 2: -3, 3: -1}[walk] if not held else 0
        if held: tool_at(held, ax + 3, -4 + bob, True)
        for j, r in enumerate(sleeve[1:]):
            s.rows((ax if j > 1 else (ax - 1) // 2) + (1 if held and j == 3 else 0), -9 + bob + j, [r], c)
    if blow == "over":
        tool_at(held, 6, -9, True)
        s.rows(0, -9, ["TTTTs", "ttttS"], c)
    if blow == "down":
        tool_at(held, 6, -4, True, True)
        s.rows(0, -8, ["TT...", "tTTT.", ".ttTs", "...tS"], c)
    s.fill(-4, 4, -3, 1, 0, 14)
    return s


def shaded(img, x, y, wide=11):
    """The soft shadow a figure stands on."""
    for v in range(-2, 2):
        for u in range(-wide // 2, wide // 2 + 1):
            if (u / (wide / 2)) ** 2 + ((v + 0.5) / 2) ** 2 <= 1.05: img[y + v, x + u] = img[y + v, x + u] * np.array([0.62, 0.70, 0.66])


def stamp(img, s, x, y, mirror=False):
    for j, i in zip(*np.nonzero(s.on)):
        u = i - s.ox
        X, Y = x + (-u - 1 if mirror else u), y + j - s.oy
        if 0 <= X < img.shape[1] and 0 <= Y < img.shape[0]: img[Y, X] = s.rgb[j, i]


def slash(img, x, y, blow):
    """The path a blow has just cut through the air: a crescent, thin where it began and broad behind the head."""
    begin, end = {"over": (-150, -52), "down": (-58, 22)}[blow]
    cx, cy, R = x + 1, y - 11, 18
    for Y in range(max(0, cy - R - 1), min(img.shape[0], cy + R + 2)):
        for X in range(max(0, cx - R - 1), min(img.shape[1], cx + R + 2)):
            d, a = np.hypot(X - cx, Y - cy), np.degrees(np.arctan2(Y - cy, X - cx))
            if not begin <= a <= end: continue
            thick = 0.6 + 4.6 * (a - begin) / (end - begin)
            if R - thick < d <= R: img[Y, X] = hexc("#ffffff") if d > R - thick * 0.5 else hexc("#cfe6ee")


def looks_sheet(back):
    """The four looks from every side, standing, and with a tool in hand."""
    k, cw, ch = 6, 34, 34
    img = back(7, 9)[:4 * ch, :6 * cw + 6].copy()
    for j, who in enumerate(LOOKS):
        y = j * ch + 31
        for i, (facing, blow, held) in enumerate([("front", None, None), ("side", None, None), ("back", None, None), ("side", "up", ("pick", "Stone")), ("side", "over", ("sword", "Stone")), ("side", "down", ("pick", "Stone"))]):
            x = i * cw + 20 + (4 if i > 2 else 0)
            shaded(img, x, y)
            stamp(img, figure(who, facing, blow, tool(*held) if held else None), x, y)
    im = Image.new("RGB", (img.shape[1] * k + 190, img.shape[0] * k), (26, 28, 44))
    im.paste(image(img, k), (190, 0))
    for j, who in enumerate(LOOKS):
        words(im, 22, j * ch * k + 50, str(j + 1), 62, "#ffcd75")
        words(im, 22, j * ch * k + 128, who["name"], 26)
    return im


def walk_film(back):
    """All four walking the four ways, and digging: eight frames, for a GIF."""
    k, cw, ch = 5, 36, 36
    ground = back(7, 14)[:4 * ch + 6, :5 * cw + 16].copy()
    frames = []
    for f in range(8):
        img = ground.copy()
        for j, who in enumerate(LOOKS):
            y = j * ch + 32
            for i, (facing, mirror) in enumerate([("front", False), ("side", False), ("back", False), ("side", True)]):
                x = i * cw + 18
                shaded(img, x, y)
                stamp(img, figure(who, facing, f % 4), x, y, mirror)
            x = 4 * cw + 16
            blow = ["up", "up", "up", "over", "down", "down", "down", None][f]
            shaded(img, x, y)
            t = tool(("pick", "sword", "axe", "pick")[j], "Stone")
            if blow in ("over", "down") and f < 5: slash(img, x, y, blow)
            stamp(img, figure(who, "side", blow, t), x, y)
        frames.append(image(img, k))
    return frames


if __name__ == "__main__":
    from look_build_scenes import grass
    os.makedirs("build/mockups/player", exist_ok=True)
    back = lambda th, tw=14: grass(max(tw, 16), 10, 5)
    looks_sheet(back).save("build/mockups/player/1-looks.png")
    frames = walk_film(back)
    # One table of colours for the whole film and no dither, so that every pixel is as it was drawn.
    every = Image.new("RGB", (frames[0].width, frames[0].height * len(frames)))
    for n, f in enumerate(frames): every.paste(f, (0, n * f.height))
    table = every.quantize(256, dither=0)
    film = [f.quantize(palette=table, dither=0) for f in frames]
    film[0].save("build/mockups/player/2-walking.gif", save_all=True, append_images=film[1:], duration=130, loop=0)
    frames[3].save("build/mockups/player/blow-over.png")
    frames[4].save("build/mockups/player/blow-down.png")
