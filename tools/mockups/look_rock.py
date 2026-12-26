# Mock-ups of the owner's rock and how it sits in the grass (19 December 2026, 21:06, the owner, with a drawing of their
# own: "Get closer to this. This is more clean and natural for how objects place in the grass! Not copy rest of grass -
# just this aspect which is done VERY nice here. Copy this rock design as well. I love it! My design, so get VERY close.
# Show me examples before implementing").
#
# Their drawing, read: a squat rounded pyramid of a rock, its top a pale lavender lit on the upper left, a ridge of pale
# pink light across it where the top turns to the front, the front a plum a step darker, its sides dark; a line of deep
# green down each side from the ridge to the ground, where the grass stands in its shade; and along its foot a fringe
# of the grass's blades, clumps of two light blades (lighter and cooler than the ground) with a single dark blade
# between, the outer corners dark roots reaching out and down. No outline, no cast shadow beyond that.
#
# The rock is written here pixel by pixel, the fringe made for any width (so the same foot serves a stump and a log).
#
#   python3 -I tools/mockups/look_rock.py [drawing.png] [out folder]   writes rock-beside.png, rock-family.png

import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
sys.path.insert(0, HERE)


def hexc(s):
    s = s.lstrip("#")
    return np.array([int(s[i:i + 2], 16) for i in (0, 2, 4)], dtype=float)


# The rock's own tones, from the drawing
ROCK = {
    "h": "#cec4d8",  # the lit corner of its top
    "T": "#a99db6",  # its top, lit
    "t": "#8f84a0",  # its top, turning away
    "R": "#c09fb2",  # the ridge of light where top meets front
    "M": "#7b586d",  # its front
    "m": "#624659",  # its front, lower and in shade
    "D": "#4d4552",  # its sides
    "d": "#3f3a46",  # its sides, lowest
}

# The grass at its foot: in the drawing's green, and in ours
FOOT_THEIRS = {"L": "#6ccfa0", "l": "#5cc092", "g": "#2f845c", "G": "#145c2c", "S": "#2e6e4c"}
FOOT_OURS = {"L": "#d0f27a", "l": "#bce466", "g": "#5f8f2c", "G": "#35622a", "S": "#4a7a2e"}

# The rock, row by row ('.' is what lies behind it). Rows 0 to 8; its lowest two rows go under the fringe.
BOULDER = [
    "....tTTTt...",
    "...tThhTTt..",
    "..tThhTTTtt.",
    "..tTTTTTTtD.",
    ".DtTTTTTttDD",
    ".DmRRRRRRmDD",
    "DDmMMMMMMmmD",
    "DdmmMMMMmmdD",
    "DddmmmmmmddD",
]

SMALL = [
    "...tTTt..",
    "..tThTTt.",
    ".DtTTTTtD",
    ".DmRRRRmD",
    "DdmMMMmmD",
    "DddmmmmdD",
]

WIDE = [
    ".....tTTTTt.....",
    "...ttThhTTTTt...",
    "..tThhTTTTTTttD.",
    ".DtTTTTTTTTTttDD",
    ".DmRRRRRRRRRRmDD",
    "DDmMMMMMMMMMMmmD",
    "DdmmMMMMMMMMmmdD",
    "DddmmmmmmmmmmddD",
]


def fringe(width, seed=0):
    """The foot's fringe for a thing `width` pixels across: rows from one over its lowest row to one under it, columns
    from one outside its left edge to one outside its right. Clumps of two light blades, the first a pixel taller, a dark
    blade between; the outer columns dark roots."""
    cols = width + 2
    rows = ["." * cols for _ in range(4)]
    grid = [list(r) for r in rows]
    # outer roots: dark, reaching down and out
    for x in (0, cols - 1):
        grid[1][x] = "G"
        grid[2][x] = "G"
    grid[3][0] = "G" if width > 6 else "."
    grid[3][cols - 1] = "G" if width > 6 else "."
    # inside: L L g repeated, starting a pixel in; the pattern shifted by the seed
    pattern = "LLg"
    x = 1
    k = seed % 3
    while x < cols - 1:
        ch = pattern[k % 3]
        if ch == "L":
            first = pattern[(k - 1) % 3] != "L"
            if first:
                grid[0][x] = "L"          # the taller blade's tip, over the thing's lowest-but-one row
            grid[1][x] = "L" if first else "l"
            grid[2][x] = "l"
        else:
            grid[1][x] = "g"
            grid[2][x] = "g"
        x += 1
        k += 1
    # a dark blade under the clumps, the grass's shade beneath them, every other column
    for x in range(1, cols - 1):
        if grid[2][x] == "l" and x % 2 == 0:
            grid[3][x] = "g"
    return ["".join(r) for r in grid]


def picture(body, foot_colours, shade_sides=True, seed=0):
    """The thing with its foot: a canvas of RGBA, the fringe over its two lowest rows, a deep green line down each side
    from the ridge."""
    w, h = len(body[0]), len(body)
    W, H = w + 2, h + 2
    rgb = np.zeros((H, W, 3))
    on = np.zeros((H, W), bool)

    def put(x, y, c):
        if 0 <= x < W and 0 <= y < H:
            rgb[y, x] = c
            on[y, x] = True

    for y, row in enumerate(body):
        for x, ch in enumerate(row):
            if ch != ".":
                put(x + 1, y, hexc(ROCK.get(ch, ch)))
    if shade_sides:
        # the grass in its shade along each side, from the ridge down: the first open pixel left and right of each row
        ridge = next((y for y, r in enumerate(body) if "R" in r), h // 2)
        for y in range(ridge, h):
            row = body[y]
            left = next(i for i, c in enumerate(row) if c != ".")
            right = len(row) - 1 - next(i for i, c in enumerate(reversed(row)) if c != ".")
            put(left, y, hexc(foot_colours["S"]))
            put(right + 2, y, hexc(foot_colours["S"]))
    f = fringe(w, seed)
    for j, row in enumerate(f):
        for i, ch in enumerate(row):
            if ch != ".":
                put(i, h - 3 + j, hexc(foot_colours[ch]))
    return rgb, on


def ground(w, h, colour, specks=None, seed=1):
    img = np.tile(hexc(colour), (h, w, 1))
    if specks is not None:
        rng = np.random.default_rng(seed)
        for _ in range(w * h // 40):
            x, y = rng.integers(0, w), rng.integers(0, h)
            img[y, x] = hexc(specks)
    return img


def our_grass(w, h, seed=3):
    import importlib.util
    spec = importlib.util.spec_from_file_location("g4", os.path.join(HERE, "look_grass4.py"))
    g4 = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(g4)
    tw, th = (w + 15) // 16, (h + 15) // 16
    g4.TW, g4.TH, g4.W, g4.H = tw, th, tw * 16, th * 16
    g4.g1.TW, g4.g1.TH, g4.g1.W, g4.g1.H = tw, th, tw * 16, th * 16
    v = dict(name="standard", light=g4.LIGHT_TONES, dark=g4.DARK_TONES, scale=5, cut=9, designs=4, pebbles=False)
    return g4.ground(v, seed)[:h, :w].astype(float)


def lay(img, pic, ox, oy):
    rgb, on = pic
    for y in range(rgb.shape[0]):
        for x in range(rgb.shape[1]):
            if on[y, x] and 0 <= oy + y < img.shape[0] and 0 <= ox + x < img.shape[1]:
                img[oy + y, ox + x] = rgb[y, x]


def cast(img, pic, ox, oy, colour="#2f4c1e", alpha=0.42):
    """Our soft shadow, down and to the right, under the picture (for the one version that keeps it)."""
    rgb, on = pic
    H, W = on.shape
    sh = np.zeros_like(on)
    for y in range(H):
        for x in range(W):
            if on[y, x]:
                for k in range(1, 4):
                    yy, xx = y + k // 2 + 1, x + k
                    if yy < H + 3 and 0 <= oy + yy < img.shape[0] and 0 <= ox + xx < img.shape[1]:
                        sh_y, sh_x = oy + yy, ox + xx
                        img[sh_y, sh_x] = img[sh_y, sh_x] * (1 - alpha * 0.4) + hexc(colour) * alpha * 0.4


try:
    FONT = ImageFont.load_default(size=20)
except TypeError:
    FONT = ImageFont.load_default()


def label(im, text, x, y):
    ImageDraw.Draw(im).text((x, y), text, fill=(240, 244, 232), font=FONT, stroke_width=3, stroke_fill=(24, 36, 30))


def to_image(img, s):
    return Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((img.shape[1] * s, img.shape[0] * s), Image.NEAREST)


def beside(drawing, folder):
    S = 10
    cell = 32
    panels = []
    # the owner's drawing, at the size of one of our pixels to about three of its own
    if drawing and os.path.exists(drawing):
        d = Image.open(drawing).convert("RGB")
        d = d.resize((d.width * S * cell // 95 // 1, d.height * S * cell // 95), Image.NEAREST)
        panels.append(("your drawing", d.crop((0, 0, cell * S, cell * S))))
    g = ground(cell, cell, "#39d96f", "#4ee084")
    lay(g, picture(BOULDER, FOOT_THEIRS), 9, 9)
    panels.append(("ours, in your green", to_image(g, S)))
    g = our_grass(cell, cell)
    lay(g, picture(BOULDER, FOOT_OURS), 9, 9)
    panels.append(("ours, in our grass", to_image(g, S)))
    g = our_grass(cell, cell)
    p = picture(BOULDER, FOOT_OURS)
    cast(g, p, 9, 9)
    lay(g, p, 9, 9)
    panels.append(("in our grass, with a soft shadow", to_image(g, S)))
    out = Image.new("RGB", (len(panels) * (cell * S + 8) - 8, cell * S), (24, 28, 26))
    for i, (name, im) in enumerate(panels):
        label(im, name, 8, 6)
        out.paste(im, (i * (cell * S + 8), 0))
    out.save(os.path.join(folder, "rock-beside.png"))


def family(folder):
    """The same foot under other things: a small and a wide rock, warm and mossy colourings, a stump and a log, in a
    stretch of our grass."""
    import importlib.util
    spec = importlib.util.spec_from_file_location("lf", os.path.join(HERE, "look_foliage.py"))
    lf = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(lf)
    W, H = 128, 48
    g = our_grass(W, H, seed=9)
    lay(g, picture(SMALL, FOOT_OURS, seed=1), 6, 20)
    lay(g, picture(BOULDER, FOOT_OURS, seed=0), 22, 16)
    lay(g, picture(WIDE, FOOT_OURS, seed=2), 42, 18)
    global ROCK
    keep = dict(ROCK)
    # warm: the same shapes in a sandstone colouring; mossy: grey with a green cap
    ROCK = {"h": "#e2d2b8", "T": "#c4ad8e", "t": "#a99274", "R": "#d8b89a", "M": "#8c6a50", "m": "#6e523e", "D": "#55453a", "d": "#463a31"}
    lay(g, picture(BOULDER, FOOT_OURS, seed=1), 64, 16)
    ROCK = {"h": "#9fcf5a", "T": "#7fb04a", "t": "#6a9a44", "R": "#b8b4ae", "M": "#7a7882", "m": "#605f6a", "D": "#4b4a55", "d": "#3e3d47"}
    lay(g, picture(SMALL, FOOT_OURS, seed=2), 82, 22)
    ROCK = keep
    # a stump, its own picture from look_foliage, its foot this one
    t = lf.Thing("stump")
    lf.stump(t.obj, 24, lf.FOOT, 5, 8, 301)
    on = t.obj.on
    ys, xs = np.nonzero(on)
    body = []
    for y in range(ys.min(), ys.max() + 1):
        body.append("".join("#%02x%02x%02x" % tuple(int(v) for v in t.obj.rgb[y, x]) if on[y, x] else "." for x in range(xs.min(), xs.max() + 1)))
    # write it as a picture of its own: (the body's colours are its own, not the rock's)
    rgb = t.obj.rgb[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    msk = on[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    pic = thing_with_foot(rgb, msk, FOOT_OURS)
    lay(g, pic, 98, 14)
    out = to_image(g, 6)
    label(out, "small, round, wide; sandstone; mossy; a stump with the same foot", 8, 6)
    out.save(os.path.join(folder, "rock-family.png"))


def thing_with_foot(rgb_in, on_in, foot_colours, seed=0):
    """Any picture (a stump, a log) given the same foot: the side shade from half its height, the fringe over its
    lowest two rows."""
    h, w = on_in.shape
    W, H = w + 2, h + 2
    rgb = np.zeros((H, W, 3))
    on = np.zeros((H, W), bool)
    rgb[:h, 1:w + 1] = rgb_in
    on[:h, 1:w + 1] = on_in
    for y in range(h // 2, h):
        xs = np.nonzero(on_in[y])[0]
        if len(xs):
            for x in (xs.min(), xs.max() + 2):
                if not on[y, x]:
                    rgb[y, x] = hexc(foot_colours["S"])
                    on[y, x] = True
    f = fringe(w, seed)
    for j, row in enumerate(f):
        for i, ch in enumerate(row):
            if ch != "." and 0 <= h - 3 + j < H:
                rgb[h - 3 + j, i] = hexc(foot_colours[ch])
                on[h - 3 + j, i] = True
    return rgb, on


# ---------------------------------------------------------------------------------------- round 2: the drawing transcribed
# The drawing read cell by cell (a cell of its about 2.7 pixels to a pixel of ours), each cell given the nearest of a few
# tones: the rock and its foot as one picture, sixteen by fifteen, '.' the ground.
DRAWN = [
    "................",
    "....arrra.......",
    "....rr22r.......",
    "...ar1332ra.....",
    "...R124432ra....",
    "...R123342rR....",
    "..rku222222rR...",
    "..RkPp5556pkR...",
    ".rRkpP6336pkR...",
    ".DdgkPuuuPggd...",
    ".DdLgdDllggl.s..",
    ".dd.LddLLgds.sS.",
    "..sSsd...dSSsss.",
    "...sss..sSsss...",
    ".......sSs......",
]

# its tones: the rock's own, then the grass's at its foot in the drawing's green and in ours
DRAWN_ROCK = {
    "1": "#86a2a0", "2": "#7f8a9a", "3": "#9a8daa", "4": "#8c7aa2", "5": "#a89ab2", "6": "#a48ea2",
    "p": "#78586e", "P": "#664c62", "k": "#4f4a52", "u": "#565a64",
}
DRAWN_THEIRS = {
    "a": "#45cd77", "r": "#4f8f6a", "R": "#2f6a4e", "g": "#66927c", "L": "#6ccfa0", "l": "#5eb08f",
    "d": "#2c7c4e", "D": "#145c2c", "s": "#26ad5c", "S": "#1a8f4c",
}
DRAWN_OURS = {
    "a": "#9fbf3c", "r": "#7a9a4e", "R": "#4f7038", "g": "#8a9a6e", "L": "#cdee78", "l": "#b2d468",
    "d": "#577f2a", "D": "#355a22", "s": "#8aa634", "S": "#728f2e",
}


def drawn(greens, rows=DRAWN):
    H, W = len(rows), len(rows[0])
    rgb = np.zeros((H, W, 3))
    on = np.zeros((H, W), bool)
    for y, row in enumerate(rows):
        for x, ch in enumerate(row):
            if ch == ".":
                continue
            rgb[y, x] = hexc(DRAWN_ROCK.get(ch) or greens[ch])
            on[y, x] = True
    return rgb, on


def round2(drawing, folder):
    S = 12
    cell = 24
    panels = []
    if drawing and os.path.exists(drawing):
        d = Image.open(drawing).convert("RGB")
        k = S / 2.67
        d = d.resize((int(d.width * k), int(d.height * k)), Image.NEAREST)
        # the rock's top left at about (28, 17) in the drawing: put it where ours stands
        ox, oy = int(28 * k) - 4 * S, int(17 * k) - 5 * S
        panels.append(("your drawing", d.crop((ox, oy, ox + cell * S, oy + cell * S))))
    g = ground(cell, cell, "#39d96f")
    lay(g, drawn(DRAWN_THEIRS), 4, 4)
    panels.append(("ours, in your green", to_image(g, S)))
    g = our_grass(cell, cell, seed=4)
    lay(g, drawn(DRAWN_OURS), 4, 4)
    panels.append(("ours, in our grass", to_image(g, S)))
    out = Image.new("RGB", (len(panels) * (cell * S + 8) - 8, cell * S), (24, 28, 26))
    for i, (name, im) in enumerate(panels):
        label(im, name, 8, 6)
        out.paste(im, (i * (cell * S + 8), 0))
    out.save(os.path.join(folder, "rock2-beside.png"))
    # at the game's own size, among our grass: a few of them, as they would lie in a meadow (1:1 then enlarged 4 times)
    g = our_grass(112, 56, seed=6)
    for x, y in ((8, 6), (44, 22), (80, 8), (24, 34), (88, 36)):
        lay(g, drawn(DRAWN_OURS), x, y)
    to_image(g, 5).save(os.path.join(folder, "rock2-meadow.png"))


# ---------------------------------------------------------------------------------------- round 3: the drawing seen whole
# The owner sent it again, less enlarged (21:10: "no look again - maybe image was too zoomed! CLOSER to the image"). Seen
# whole: a steep trapezoid, its top flat and narrow, its left side nearly upright, its right sloping out further, widest
# at a ridge of pink light two thirds down; a band of plum under that, a slate underside; a thin deep green edge down its
# sides. Under it a skirt wider than itself: three pale mint clumps (paler and cooler than the ground, not brighter),
# dark gaps between, a dark leg at each outer corner, a dark stroke under each clump, the middle one lowest.
ROCK3 = [
    "......rrrr......",
    ".....r1334r.....",
    ".....R13342r....",
    "....R133442r....",
    "....R1f34422r...",
    "...R1ff344222r..",
    "...RPP555555pkR.",
    "...RPPpppppppkR.",
    "...RkPppppppkkR.",
    "..DDWuuuWuuuWuRD",
    ".DLLWLDLWLLDLWLD",
    ".DLLLdDLLLdDLLLD",
    "..DDDd.dLLd.dDD.",
    ".......DDD......",
]
ROCK3_TONES = {
    "1": "#9ba6a4", "3": "#9580a2", "4": "#8a74a2", "2": "#7a9296", "f": "#7b687d", "5": "#ad95ac",
    "P": "#6a4460", "p": "#70606f", "k": "#545058", "u": "#4f5157",
}
ROCK3_THEIRS = {"r": "#4f8a66", "R": "#1d5a3a", "L": "#62bf93", "W": "#7bd5a8", "d": "#2a9553", "D": "#0f5428"}
ROCK3_OURS = {"r": "#6f8a5e", "R": "#3d5f2e", "L": "#b9d488", "W": "#cfe6a0", "d": "#5c8a34", "D": "#2f5626"}


def rock3(greens, rows=ROCK3):
    H, W = len(rows), len(rows[0])
    rgb = np.zeros((H, W, 3))
    on = np.zeros((H, W), bool)
    for y, row in enumerate(rows):
        for x, ch in enumerate(row):
            if ch != ".":
                rgb[y, x] = hexc(ROCK3_TONES.get(ch) or greens[ch])
                on[y, x] = True
    return rgb, on


def round3(drawing, folder):
    S = 10
    cell = 28
    panels = []
    if drawing and os.path.exists(drawing):
        d = Image.open(drawing).convert("RGB")
        k = S / 2.7
        d = d.resize((int(d.width * k), int(d.height * k)), Image.NEAREST)
        ox, oy = int(30 * k) - 6 * S, int(20 * k) - 7 * S
        panels.append(("your drawing", d.crop((ox, oy, ox + cell * S, oy + cell * S))))
    g = ground(cell, cell, "#39d96f")
    lay(g, rock3(ROCK3_THEIRS), 6, 7)
    panels.append(("ours, in your green", to_image(g, S)))
    g = our_grass(cell, cell, seed=4)
    lay(g, rock3(ROCK3_OURS), 6, 7)
    panels.append(("ours, in our grass", to_image(g, S)))
    out = Image.new("RGB", (len(panels) * (cell * S + 8) - 8, cell * S), (24, 28, 26))
    for i, (name, im) in enumerate(panels):
        label(im, name, 8, 6)
        out.paste(im, (i * (cell * S + 8), 0))
    out.save(os.path.join(folder, "rock3-beside.png"))
    # as your second picture shows it: the whole view, the rock in a field of your green, then ours the same
    if drawing and os.path.exists(drawing):
        d = Image.open(drawing).convert("RGB")
        dw, dh = d.size
        k = 4
        left = d.resize((dw * k, dh * k), Image.NEAREST)
        W, H = int(dw / 2.7) + 1, int(dh / 2.7) + 1
        g = ground(W, H, "#39d96f")
        lay(g, rock3(ROCK3_THEIRS), int(30 / 2.7) - 1, int(18 / 2.7) - 1)
        mid = to_image(g, int(2.7 * k))
        g = our_grass(W, H, seed=5)
        lay(g, rock3(ROCK3_OURS), int(30 / 2.7) - 1, int(18 / 2.7) - 1)
        right = to_image(g, int(2.7 * k))
        hh = max(left.height, mid.height)
        out = Image.new("RGB", (left.width + mid.width + right.width + 16, hh), (24, 28, 26))
        for i, (im, name) in enumerate(((left, "your drawing"), (mid, "ours, your green"), (right, "ours, our grass"))):
            label(im, name, 8, 6)
            out.paste(im, (sum(p.width + 8 for p in (left, mid, right)[:i]), 0))
        out.save(os.path.join(folder, "rock3-whole.png"))


# ---------------------------------------------------------------------------------------- round 4: the drawing reduced
# The drawing reduced to our pixels by averaging (2.7 of its pixels to one of ours), each pixel snapped to the nearest of
# its own colours, then cleaned of blur alone: a cone, three pixels at its top widening to twelve, blue-grey at its sides
# and lavender down its middle, a ridge of pale light and a band of plum and dark below; a skirt of thin blades, pale
# and dark, with a dark leg at each side.
ROCK4 = [
    ".....eee.......",
    "....e132e......",
    "...e233322e....",
    "...e133322e....",
    "..ep2222222e...",
    "..epf33333fpe..",
    ".rRPP555555kR..",
    "dRRkPpkkkPprR..",
    "dRLkkkrrkkLLd..",
    "dRdLlRrWLrrlLd.",
    ".ddlrdLLlrdd.d.",
]
# (the averaging greyed every tone toward the ground's green; these are the drawing's own, crisper: a lavender middle, a
# pale pink ridge, a rich plum, a deep green edge, bright mint blades)
ROCK4_TONES = {
    "1": "#b4c0c4", "3": "#a08ab8", "5": "#d0b4cc", "2": "#8fa4b0", "f": "#8a6a88",
    "P": "#6e3a5e", "p": "#7c5470", "k": "#4a3a4c",
}
ROCK4_THEIRS = {"r": "#3f7a58", "R": "#0f4a2a", "d": "#1f8a48", "L": "#78dcaa", "W": "#9aeec4", "l": "#5cc48e"}
ROCK4_OURS = {"r": "#5e7f40", "R": "#2a4f20", "d": "#557f26", "L": "#cde69a", "W": "#e2f2b8", "l": "#a2c060"}


def round4(drawing, folder):
    global ROCK3_TONES
    ROCK3_TONES = ROCK4_TONES
    S = 10
    cell = 28
    panels = []
    if drawing and os.path.exists(drawing):
        d = Image.open(drawing).convert("RGB")
        k = S / 2.7
        d = d.resize((int(d.width * k), int(d.height * k)), Image.NEAREST)
        # the reading's column 4, row 5 of (0.9, 0.9) is our (0, 0): in the drawing (0.9 + 4 * 2.7, 0.9 + 5 * 2.7)... less 6
        ox, oy = int((0.9 + 10 * 2.7) * k) - 6 * S, int((0.9 + 9 * 2.7) * k) - 7 * S
        panels.append(("your drawing", d.crop((ox, oy, ox + cell * S, oy + cell * S))))
    g = ground(cell, cell, "#39d96f")
    lay(g, rock3(ROCK4_THEIRS, ROCK4), 6, 7)
    panels.append(("ours, in your green", to_image(g, S)))
    g = our_grass(cell, cell, seed=4)
    lay(g, rock3(ROCK4_OURS, ROCK4), 6, 7)
    panels.append(("ours, in our grass", to_image(g, S)))
    out = Image.new("RGB", (len(panels) * (cell * S + 8) - 8, cell * S), (24, 28, 26))
    for i, (name, im) in enumerate(panels):
        label(im, name, 8, 6)
        out.paste(im, (i * (cell * S + 8), 0))
    out.save(os.path.join(folder, "rock4-beside.png"))
    # in a stretch of our meadow at the game's scale, enlarged four times
    g = our_grass(96, 48, seed=6)
    for x, y in ((6, 6), (40, 20), (70, 4), (20, 30), (76, 30)):
        lay(g, rock3(ROCK4_OURS, ROCK4), x, y)
    to_image(g, 4).save(os.path.join(folder, "rock4-meadow.png"))


# ---------------------------------------------------------------------------------------- round 5: more of them, no blue
# The owner (21:13): "Amazing! Make more different models! And remove the blue from the stones?" The sides' blue-grey
# becomes a mauve-grey and the lit corner a warm pale grey; then more shapes grown by the drawing's own grammar, row by row
# from the top: a top edge; the top, lit on its left, lavender down its middle, mauve-grey to its right; a band of
# lavender closed in plum; the ridge of pale pink; a row of plum and dark; the skirt of blades.
NO_BLUE = {"1": "#c6bac8", "2": "#867a8c", "e": "#6f6476"}
# (21:15, the owner: "The dark green edge around top edges of the rock not needed. This is anything is a slightly darker
# grey/rock-color." So the edge above the ridge is the rock's own, a step under its side; the deep green is kept from the
# ridge down, where the grass stands in its shade.)


def grown(top, bottom, height, lean=0.5, seed=0, ridge=True):
    """A rock `top` pixels across at its top and `bottom` at its widest, its top part `height` rows; `lean` is how much of
    its widening is to the right (the drawing's is about 0.7). Returns rows of letters, skirt and all."""
    rng = np.random.default_rng(seed)
    W = bottom + 4
    rows = []

    def span(y, n):
        # rounded shoulders: wide quickly near the top, slowly below (the square root of the way down)
        w = top + (bottom - top) * (y / max(1, n - 1)) ** 0.5
        grow = w - top
        left = int(round(2 + (bottom - top) * (1 - lean) - grow * (1 - lean)))
        return left, int(round(left + w)) - 1

    n = height + 2
    for y in range(n):
        l, r = span(y, n)
        row = ["."] * W
        if y == 0:
            for x in range(l + 1, r):
                row[x] = "e"
        else:
            row[l] = "e"
            row[r] = "e"
            inside = list(range(l + 1, r))
            for i, x in enumerate(inside):
                k = len(inside)
                if y == n - 1:
                    # the band closing the top: lavender closed in plum
                    row[x] = "p" if i == 0 or i == k - 1 else "f" if i == 1 or i == k - 2 else "3"
                elif (i == 0 and y < n - 2) or (i == 1 and 1 <= y <= 2) or (i == 2 and y == 1 and k > 5):
                    row[x] = "1"
                elif bottom >= 11 and y >= 1 and i == int(k * 0.58) + y // 2 and i < k - 2:
                    # a crease down the larger rocks, from the top toward the ridge on the right: a face turning away
                    row[x] = "2"
                elif i >= k - 2 - (1 if y > n // 2 else 0):
                    row[x] = "2"
                else:
                    row[x] = "3"
            if y >= 3 and y < n - 1 and len(inside) > 5:
                row[inside[0]] = "p" if y == n - 2 else row[inside[0]]
        rows.append(row)
    # the ridge, the plum row
    l, r = span(n - 1, n)
    ridge_row = ["."] * W
    ridge_row[l - 1], ridge_row[l], ridge_row[r] = "r", "R", "R"
    for i, x in enumerate(range(l + 1, r)):
        ridge_row[x] = "P" if i < 2 else "k" if x == r - 1 else ("5" if ridge else "3")
    plum = ["."] * W
    plum[l - 2], plum[l - 1], plum[l] = "d", "R", "R"
    plum[r] = "R"
    inside = list(range(l + 1, r))
    for i, x in enumerate(inside):
        plum[x] = "k" if i == 0 else "P" if i == 1 else "p" if i in (2, len(inside) - 2) else "r" if i == len(inside) - 1 else "k"
    rows += [ridge_row, plum]
    # the skirt: the body's lowest row with blades over it, then two rows of blades, wider than the rock
    a = ["."] * W
    a[l - 2], a[l - 1] = "d", "R"
    for i, x in enumerate(range(l, r + 1)):
        a[x] = "L" if i in (1, r - l - 1) or (i == r - l - 2 and rng.random() < 0.5) else "r" if rng.random() < 0.25 else "k"
    a[min(W - 1, r + 1)] = "d"
    b = ["."] * W
    b[l - 2], b[l - 1] = "d", "R"
    for x in range(l, min(W - 1, r + 2)):
        b[x] = rng.choice(list("LLlrrdRW"), p=[0.2, 0.15, 0.15, 0.15, 0.1, 0.1, 0.05, 0.1])
    b[min(W - 1, r + 2)] = "d"
    c = ["."] * W
    for x in range(l - 1, min(W, r + 2)):
        c[x] = rng.choice(list("dlrL."), p=[0.35, 0.2, 0.15, 0.15, 0.15])
    c[min(W - 1, r + 2)] = "d"
    rows += [a, b, c]
    return ["".join(rw) for rw in rows]


def pair(a, b, gap=1):
    """Two rocks side by side, their feet run together, the second lower by a row."""
    h = max(len(a), len(b) + 1)
    wa = len(a[0])
    out = []
    for y in range(h):
        ra = list(a[y]) if y < len(a) else ["."] * wa
        yb = y - (h - len(b))
        rb = list(b[yb]) if 0 <= yb < len(b) else ["."] * len(b[0])
        row = ra + ["."] * gap
        for i, ch in enumerate(rb):
            x = wa - 3 + gap + i
            while len(row) <= x:
                row.append(".")
            if ch != ".":
                row[x] = ch
        out.append("".join(row))
    w = max(len(r) for r in out)
    return [r.ljust(w, ".") for r in out]


def models():
    return [
        ("yours", ROCK4),
        ("small", grown(4, 9, 3, lean=0.7, seed=1)),
        ("pebble", grown(4, 7, 2, lean=0.6, seed=2)),
        ("wide slab", grown(7, 15, 3, lean=0.5, seed=3)),
        ("tall", grown(4, 10, 7, lean=0.6, seed=4)),
        ("leaning", grown(4, 12, 5, lean=0.95, seed=5)),
        ("broad", grown(5, 14, 5, lean=0.6, seed=6)),
        ("big", grown(5, 17, 7, lean=0.7, seed=7)),
        ("two", pair(grown(4, 10, 5, lean=0.7, seed=8), grown(4, 7, 3, lean=0.6, seed=9), gap=-2)),
        ("three", pair(pair(grown(3, 6, 2, lean=0.6, seed=10), grown(4, 8, 3, lean=0.7, seed=11), gap=-2), grown(3, 6, 2, lean=0.5, seed=12), gap=-2)),
    ]


def round5(folder):
    global ROCK3_TONES
    ROCK3_TONES = dict(ROCK4_TONES, **NO_BLUE)
    ms = models()
    S = 8
    cw, ch = 30, 24
    cells = []
    for i, (name, rows) in enumerate(ms):
        g = our_grass(cw, ch, seed=20 + i)
        w, h = len(rows[0]), len(rows)
        lay(g, rock3(ROCK4_OURS, rows), (cw - w) // 2, (ch - h) // 2 + 1)
        im = to_image(g, S)
        label(im, name, 6, 4)
        cells.append(im)
    cols = 5
    out = Image.new("RGB", (cols * (cw * S + 6) - 6, 2 * (ch * S + 6) - 6), (24, 28, 26))
    for i, im in enumerate(cells):
        out.paste(im, ((i % cols) * (cw * S + 6), (i // cols) * (ch * S + 6)))
    out.save(os.path.join(folder, "rock5-models.png"))
    # strewn in a stretch of meadow at the game's scale, enlarged four times
    g = our_grass(160, 80, seed=31)
    spots = [(8, 8), (44, 4), (84, 10), (122, 6), (20, 36), (62, 32), (100, 40), (136, 34), (34, 60), (86, 62)]
    for (x, y), (name, rows) in zip(spots, ms):
        lay(g, rock3(ROCK4_OURS, rows), x, y)
    to_image(g, 4).save(os.path.join(folder, "rock5-meadow.png"))


# ---------------------------------------------------------------------------------------- round 6: the same foot elsewhere
def footed(rgb_in, on_in, seed=0, greens=None):
    """Any picture (a stump, a log) given the rock's foot: the deep green down each side from halfway, the skirt of blades
    over its lowest row and two rows under it, wider than it, a dark leg at each side."""
    greens = greens or ROCK4_OURS
    rng = np.random.default_rng(seed)
    h, w = on_in.shape
    W, H = w + 6, h + 3
    rgb = np.zeros((H, W, 3))
    on = np.zeros((H, W), bool)
    rgb[:h, 3:w + 3] = rgb_in
    on[:h, 3:w + 3] = on_in

    def put(x, y, ch):
        if 0 <= x < W and 0 <= y < H:
            rgb[y, x] = hexc(greens[ch])
            on[y, x] = True

    for y in range(h // 2, h):
        xs = np.nonzero(on_in[y])[0]
        if len(xs):
            put(xs.min() + 2, y, "R")
            put(xs.max() + 4, y, "R")
    xs = np.nonzero(on_in[h - 1])[0]
    l, r = xs.min() + 3, xs.max() + 3
    # over its lowest row: blades near each end, the rest of it showing
    put(l - 2, h - 1, "d")
    put(l + 1, h - 1, "L")
    put(r - 1, h - 1, "L")
    for x in range(l + 2, r - 1):
        if rng.random() < 0.18:
            put(x, h - 1, "L")
    put(r + 2, h - 1, "d")
    # two rows of blades under it
    put(l - 2, h, "d")
    put(l - 1, h, "R")
    for x in range(l, r + 2):
        put(x, h, rng.choice(list("LLlrrdRW"), p=[0.2, 0.15, 0.15, 0.15, 0.1, 0.1, 0.05, 0.1]))
    put(r + 2, h, "d")
    for x in range(l - 1, r + 2):
        ch = rng.choice(list("dlrL."), p=[0.35, 0.2, 0.15, 0.15, 0.15])
        if ch != ".":
            put(x, h + 1, ch)
    put(r + 2, h + 1, "d")
    return rgb, on


# (21:16, the owner: "Revise mossy stump moss look a tad". The moss was the trees' emerald in blobs; now a ramp of its own
# in the new grass's yellow-greens, a cushion over the rim of a stump's cut and along a log's top, lit along its top,
# darker under, with uneven drips down the bark and a speck or two below.)
MOSS = [hexc(c) for c in ("#3c6428", "#4f7a2c", "#669234", "#82ac3c", "#a2c64c")]


def mossed(rgb_in, on_in, seed, cover=0.55, from_x=0.25, drips=3):
    rng = np.random.default_rng(seed)
    rgb, on = rgb_in.copy(), on_in.copy()
    h, w = on.shape
    tops = {x: int(np.nonzero(on[:, x])[0].min()) for x in range(w) if on[:, x].any()}
    xs = sorted(tops)
    x0 = xs[0] + int((xs[-1] - xs[0]) * from_x)
    x1 = x0 + int((xs[-1] - xs[0]) * cover)
    moss = np.zeros((h, w), bool)
    for x in range(x0, x1 + 1):
        if x not in tops:
            continue
        # the cushion: thicker in its middle, its lower edge wavy
        mid = 1 - abs((x - x0) / max(1, x1 - x0) * 2 - 1)
        thick = 1 + int(mid * 2.4 + rng.random() * 1.2)
        for k in range(thick):
            if on[tops[x] + k, x]:
                moss[tops[x] + k, x] = True
        # a pixel of moss raised over the top here and there: a cushion stands proud of the wood
        if mid > 0.3 and rng.random() < 0.45 and tops[x] - 1 >= 0:
            moss[tops[x] - 1, x] = True
    # drips down the bark
    for _ in range(drips):
        x = int(rng.integers(x0, x1 + 1))
        if x not in tops:
            continue
        y = tops[x] + 2
        for k in range(1 + int(rng.integers(1, 4))):
            if y + k < h and on[y + k, x]:
                moss[y + k, x] = True
    # specks below
    for _ in range(2):
        x = int(rng.integers(x0, x1 + 1))
        y = int(rng.integers(h // 2, h - 1))
        if on[y, x]:
            moss[y, x] = True
    for y in range(h):
        for x in range(w):
            if not moss[y, x]:
                continue
            above = y > 0 and moss[y - 1, x]
            below = y + 1 < h and moss[y + 1, x]
            lit_side = (x - x0) / max(1, x1 - x0) < 0.6
            if not above:
                c = MOSS[4] if lit_side else MOSS[3]
            elif below:
                c = MOSS[3] if lit_side else MOSS[2]
            else:
                c = MOSS[1] if lit_side else MOSS[0]
            rgb[y, x] = c
            on[y, x] = True
    return rgb, on


def round6(folder):
    import importlib.util
    spec = importlib.util.spec_from_file_location("lf", os.path.join(HERE, "look_foliage.py"))
    lf = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(lf)

    def cut(t):
        on = t.obj.on
        ys, xs = np.nonzero(on)
        return t.obj.rgb[ys.min():ys.max() + 1, xs.min():xs.max() + 1], on[ys.min():ys.max() + 1, xs.min():xs.max() + 1]

    things = []
    c = lf.TILE_X + 8
    for name, seed, kw in (("stump", 301, dict(r=5, tall=8)), ("mossy stump", 303, dict(r=5, tall=8, hollow=True)),
                           ("birch stump", 306, dict(r=4, tall=7, ramp_=lf.BIRCH))):
        t = lf.Thing(name)
        lf.stump(t.obj, c, lf.FOOT, seed=seed, **kw)
        things.append((name, mossed(*cut(t), seed=seed, cover=0.5, from_x=0.45, drips=3) if "mossy" in name else cut(t)))
    for name, seed, kw in (("log", 308, dict(stubs=2)), ("mossy log", 309, dict()), ("birch log", 311, dict(r=3, birch=True, stubs=2))):
        t = lf.Thing(name, tiles=2)
        r = kw.pop("r", 4)
        lf.log(t.obj, lf.TILE_X - 15, lf.FOOT - r - 1, 27, r, seed, **kw)
        things.append((name, mossed(*cut(t), seed=seed, cover=0.62, from_x=0.08, drips=4) if "mossy" in name else cut(t)))
    S = 7
    cw, ch = 40, 26
    cells = []
    for i, (name, (rgb, on)) in enumerate(things):
        for j, foot in enumerate((False, True)):
            g = our_grass(cw, ch, seed=40 + i)
            pic = footed(rgb, on, seed=i) if foot else (rgb, on)
            H, W = pic[1].shape
            lay(g, pic, (cw - W) // 2, (ch - H) // 2 + 2)
            im = to_image(g, S)
            label(im, f"{name}{', the rock’s foot' if foot else ', bare'}", 6, 4)
            cells.append(im)
    cols = 4
    rows = (len(cells) + cols - 1) // cols
    out = Image.new("RGB", (cols * (cw * S + 6) - 6, rows * (ch * S + 6) - 6), (24, 28, 26))
    for i, im in enumerate(cells):
        out.paste(im, ((i % cols) * (cw * S + 6), (i // cols) * (ch * S + 6)))
    out.save(os.path.join(folder, "foot-stumps-logs.png"))


# ---------------------------------------------------------------------------------------- for the game
def game_things():
    """What tools/mockups/export_foliage.py writes into the game (decision 0097): the rocks, stumps and logs as the owner
    chose them on 19 December 2026 (21:20: "Amazing! Let's try to implement these"), each a look_foliage Thing on its
    canvas, its foot (the skirt's row over its lowest row) on look_foliage's FOOT, in the middle of its tile across; a log
    over its tile and the one west of it as before. None casts a shadow (the owner's drawing has none): cast_reach -1."""
    import importlib.util
    spec = importlib.util.spec_from_file_location("lf", os.path.join(HERE, "look_foliage.py"))
    lf = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(lf)
    global ROCK3_TONES
    ROCK3_TONES = dict(ROCK4_TONES, **NO_BLUE)
    out = {}

    def thing(name, rgb, on, ox, oy, tiles=1):
        t = lf.Thing(name, tiles)
        for y in range(on.shape[0]):
            for x in range(on.shape[1]):
                if on[y, x]:
                    t.obj.put(ox + x, oy + y, rgb[y, x])
        t.cast_reach = -1
        out[name] = t

    for name, rows in models():
        rgb, on = rock3(ROCK4_OURS, rows)
        w = len(rows[0])
        thing("rock-" + name, rgb, on, lf.TILE_X + 8 - w // 2, lf.FOOT - (len(rows) - 3))

    def cut(t):
        on = t.obj.on
        ys, xs = np.nonzero(on)
        return t.obj.rgb[ys.min():ys.max() + 1, xs.min():xs.max() + 1], on[ys.min():ys.max() + 1, xs.min():xs.max() + 1], xs.min(), ys.min()

    c = lf.TILE_X + 8
    for i, (name, seed, kw) in enumerate((("stump", 301, dict(r=5, tall=8)), ("old-mossy-stump", 303, dict(r=5, tall=8, hollow=True)),
                                          ("broken-stump", 304, dict(r=5, tall=9, broken=True)), ("birch-stump", 306, dict(r=4, tall=7, ramp_=lf.BIRCH)),
                                          ("stump-with-fungus", 307, dict(r=5, tall=9, fungus=True)))):
        t = lf.Thing(name)
        lf.stump(t.obj, c, lf.FOOT, seed=seed, **kw)
        rgb, on, x0, y0 = cut(t)
        if "mossy" in name:
            rgb, on = mossed(rgb, on, seed=seed, cover=0.5, from_x=0.45, drips=3)
        rgb, on = footed(rgb, on, seed=i)
        thing(name, rgb, on, x0 - 3, y0)
    for i, (name, seed, kw) in enumerate((("fallen-log", 308, dict(stubs=2)), ("mossy-log", 309, dict()), ("hollow-log", 310, dict(hollow=True)),
                                          ("birch-log", 311, dict(r=3, birch=True, stubs=2)), ("log-with-fungus", 312, dict(fungus=True, stubs=0)))):
        t = lf.Thing(name, tiles=2)
        r = kw.pop("r", 4)
        lf.log(t.obj, lf.TILE_X - 15, lf.FOOT - r - 1, 27, r, seed, **kw)
        rgb, on, x0, y0 = cut(t)
        if "mossy" in name:
            rgb, on = mossed(rgb, on, seed=seed, cover=0.62, from_x=0.08, drips=4)
        rgb, on = footed(rgb, on, seed=10 + i)
        thing(name, rgb, on, x0 - 3, y0, tiles=2)
    return out


def main(drawing, folder):
    os.makedirs(folder, exist_ok=True)
    round5(folder)
    round6(folder)


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "", sys.argv[2] if len(sys.argv) > 2 else os.path.join(REPO, "build", "mockups", "rock"))
