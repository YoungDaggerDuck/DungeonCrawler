# Mock-ups of the meadow's birds, for the owner to choose from (19 December 2026: "Now let's work on like 10 different
# birds / colors and shapes! that roam this area, actually sit in trees, etc. Let's work on looks first! then animation!
# Then behavior"). Looks only (docs/art/process.md, "Looks first"): nothing here is in the game until the owner picks. The
# names are working names; nothing is copied from any game.
#
# A bird is drawn as a map of its parts, a letter a pixel, facing right and perched: H head, C cap, R crest, F face or
# cheek, M mask, E eye, K beak, T throat or breast, N bib or necklace, U belly, B back, W wing, X wing bar, A tail, L legs.
# Each bird gives each part a colour; the shading is worked out from the map: a part's pixel lit where the bird's outline
# faces up or left, a tone down where it faces down or right and along the belly's underside, as everything is lit here.
# No outline and never black: the eye is a deep blue-grey.
#
#   python3 -I tools/mockups/look_birds.py [out folder]   writes birds-close.png (numbered, each on a branch) and
#                                                           birds-scene.png (at game size in the owner's tree and on grass)

import colorsys
import importlib.util
import os
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


f = load_module("look_foliage")
lv = f.lv
hexc = lv.hexc
lic = f.lic


def tones(hex_, spread=0.16):
    """A part's three tones: its shade, its own and its light, by lightness, the shade a little bluer."""
    r, g, b = hexc(hex_) / 255
    hh, l, s = colorsys.rgb_to_hls(r, g, b)
    out = []
    for dl, dh in ((-spread, 0.03), (0, 0), (spread * 0.8, -0.02)):
        rr, gg, bb = colorsys.hls_to_rgb((hh + dh) % 1, max(0.08, min(0.95, l + dl)), s)
        out.append(np.array([rr, gg, bb]) * 255)
    return out


EYE = hexc("#2c2f45")

# Each bird: its rows, facing right and perched, and its parts' colours (a part not named is not drawn in it).
BIRDS = [
    ("bluebird", [
        "......HHH....",
        ".....HHHHH...",
        ".....HHHEHK..",
        "....BHHHHTT..",
        "...BBWWWTTT..",
        "..BBWWWWTTU..",
        "AAWWWWWUUU...",
        "A...WWUUU....",
        "......L.L....",
    ], {"H": "#4f86d8", "B": "#3f74c4", "W": "#2f62b0", "A": "#2a5498", "T": "#e8843a", "U": "#f2eee2", "K": "#46465a", "L": "#8a6a50"}),
    ("robin", [
        ".......HHH....",
        "......HHHHH...",
        "......HHFEHK..",
        ".....BHHHHTT..",
        "....BBBWWTTT..",
        "...BBWWWWTTT..",
        "..BBWWWWWTTT..",
        "AABWWWWWTTUU..",
        "AA...WWWUUU...",
        ".......L.L....",
    ], {"H": "#4e4640", "F": "#f2ece0", "B": "#7a6a5a", "W": "#66584a", "A": "#4a423c", "T": "#dc5e2a", "U": "#f0e8da", "K": "#e8b040", "L": "#9a7a5a"}),
    ("goldfinch", [
        ".....CHH...",
        "....CHHHEK.",
        "...BHHHHTT.",
        "..BWXWXTTT.",
        ".AWWWWXTUU.",
        "AA..WWUUU..",
        ".....L.L...",
    ], {"C": "#3c3c48", "H": "#f6d43a", "B": "#f0c830", "W": "#3c3c48", "X": "#f4f0e2", "A": "#363642", "T": "#f8de4c", "U": "#faf0bc", "K": "#ec9e8e", "L": "#b08a6a"}),
    ("cardinal", [
        ".......R.....",
        "......RRR....",
        "......HHHH...",
        ".....HHHHHH..",
        ".....HHHEMKK.",
        "....BHHHMMK..",
        "...BBWWWTTT..",
        "..BBWWWWTTU..",
        "AAWWWWWUUU...",
        "A...WWUUU....",
        "......L.L....",
    ], {"R": "#d6342e", "H": "#dc3c32", "M": "#3e2c32", "B": "#b42a28", "W": "#9a2424", "A": "#882020", "T": "#e44c3a", "U": "#ea6a54", "K": "#f4903c", "L": "#8a5a4a"}),
    ("jay", [
        "........R.....",
        ".......RRH....",
        "......HHHHH...",
        "......HFFEHK..",
        ".....BHFFFNK..",
        "....BBWWNNTT..",
        "...BBWXWXTTT..",
        "..BWWXWXWTTU..",
        "AXAWWXWXUUU...",
        "AXA..WWUUU....",
        ".......L.L....",
    ], {"R": "#5a90e2", "H": "#4a7ed2", "F": "#eef0f4", "N": "#363a50", "B": "#4878c8", "W": "#3a68b6", "X": "#f0f2f6", "A": "#3462a8", "T": "#e4e6ec", "U": "#f4f4f6", "K": "#40404e", "L": "#6a6a78"}),
    ("wren", [
        "AA.......",
        ".A..HHH..",
        ".AAHHHHEK",
        "..BBHHHTT",
        "..BWXWXTT",
        "...WWWUU.",
        "....L.L..",
    ], {"A": "#7a5838", "H": "#8c6642", "B": "#8c6642", "W": "#765638", "X": "#b48c5c", "T": "#dcbc8c", "U": "#c8a478", "K": "#6a5040", "L": "#9a7a5a"}),
    ("chickadee", [
        "....CCC...",
        "...CCCCC..",
        "...CFFFEK.",
        "..BFFFFNN.",
        ".BBWWNNTT.",
        "ABWWWTTTU.",
        "AA.WWWUU..",
        "....L.L...",
    ], {"C": "#3c3c48", "F": "#f4f2ec", "N": "#3c3c48", "B": "#8c929e", "W": "#767c88", "A": "#666c78", "T": "#f2f0e8", "U": "#e8c6a0", "K": "#3c3c48", "L": "#6a6a78"}),
    ("magpie", [
        "...........HHH..",
        "..........HHHEK.",
        ".........BHHHTT.",
        ".......BBXXWTTT.",
        "AAAAAABBWXXWTTU.",
        "AAAA....WWWUUU..",
        ".........L.L....",
    ], {"H": "#30364a", "B": "#343a52", "W": "#2c4c6e", "X": "#f2f2f0", "A": "#2a4668", "T": "#32384c", "U": "#f4f4f2", "K": "#3c3c48", "L": "#4a4a56"}),
    ("kingfisher", [
        "...HHHH......",
        "..HHHHHH.....",
        "..HHFEHHKKKK.",
        "..HHFFHKK....",
        "..BHHHTT.....",
        ".BBXWWTT.....",
        "ABBXWWTUU....",
        "A..WWUUU.....",
        "....L.L......",
    ], {"H": "#2a9cb2", "F": "#f2a24c", "B": "#3cbcca", "X": "#7ae0e8", "W": "#2a88a8", "A": "#22789a", "T": "#f4e8d2", "U": "#ea8c3c", "K": "#3c3c48", "L": "#e2724c"}),
    ("swallow", [
        "...........HH..",
        "..........HHEK.",
        ".....BBBBHFFT..",
        "...BBWWWWWTTU..",
        "AABBWWWWWUUU...",
        "A..A..WWUU.....",
        "A...A...L......",
    ], {"H": "#2c3e78", "F": "#cc643c", "B": "#30448a", "W": "#283a74", "A": "#24366a", "T": "#cc643c", "U": "#f2e8da", "K": "#3c3c48", "L": "#4a4a56"}),
]


def paint(rows, colours):
    """A bird's picture from its map: each part's own tone, lit where its outline faces up or left, shaded where it faces
    down or right or where the part below is another (a fold), the eye its deep blue-grey."""
    h, w = len(rows), max(len(r) for r in rows)
    rows = [r.ljust(w, ".") for r in rows]
    rgb = np.zeros((h, w, 3))
    on = np.zeros((h, w), dtype=bool)

    def at(x, y):
        return rows[y][x] if 0 <= x < w and 0 <= y < h else "."

    for y in range(h):
        for x in range(w):
            p = rows[y][x]
            if p == ".":
                continue
            on[y, x] = True
            if p == "E":
                rgb[y, x] = EYE
                continue
            if p not in colours:
                on[y, x] = False
                continue
            t = tones(colours[p], spread=0.12 if p in "KL" else 0.15)
            # lit along the top of the bird, a tone down along its underside; each part otherwise its own tone
            k = 1
            if at(x, y - 1) == "." and p not in "KL":
                k = 2
            elif at(x, y + 1) == "." and p not in "KL":
                k = 0
            rgb[y, x] = t[k]
    return rgb, on


def stamp(img, rgb, on, ox, oy):
    for y in range(on.shape[0]):
        for x in range(on.shape[1]):
            if on[y, x] and 0 <= oy + y < img.shape[0] and 0 <= ox + x < img.shape[1]:
                img[oy + y, ox + x] = rgb[y, x]


BARK = [hexc(c) for c in ("#4a2616", "#61341e", "#785129", "#96693d")]


def branch(img, x0, x1, y):
    """A branch to perch on, lit along its top, its end cut."""
    for x in range(x0, x1):
        img[y, x] = BARK[3] if x % 5 else BARK[2]
        img[y + 1, x] = BARK[1]
        img[y + 2, x] = BARK[0] if x % 3 else BARK[1]
    img[y, x1 - 1] = hexc("#d2a866")
    img[y + 1, x1 - 1] = hexc("#b98a4c")


def sky(W, H):
    img = np.zeros((H, W, 3))
    for y in range(H):
        for x in range(W):
            img[y, x] = np.array([214, 230, 214]) - y * 0.6
    return img


def close(folder):
    """Each bird on a branch, at eight times, numbered."""
    cols, cw, ch = 5, 22, 18
    img = sky(cols * cw, 2 * ch)
    scale = 10
    for i, (name, rows, colours) in enumerate(BIRDS):
        rgb, on = paint(rows, colours)
        ox, oy = (i % cols) * cw, (i // cols) * ch
        bw = on.shape[1]
        feet = on.shape[0]
        by = oy + 14
        branch(img, ox + 1, ox + cw - 2, by)
        stamp(img, rgb, on, ox + (cw - bw) // 2, by - feet + 1)
    path = os.path.join(folder, "birds-close.png")
    f.save(img, scale, path)
    from PIL import Image, ImageDraw, ImageFont
    im = Image.open(path)
    draw = ImageDraw.Draw(im)
    try:
        font = ImageFont.load_default(size=18)
    except TypeError:
        font = ImageFont.load_default()
    for i, (name, _, _) in enumerate(BIRDS):
        x0, y0 = (i % cols) * cw * scale, (i // cols) * ch * scale
        draw.rectangle([x0, y0, x0 + cw * scale - 1, y0 + ch * scale - 1], outline=(60, 80, 70), width=3)
        draw.text((x0 + 8, y0 + 6), f"{i + 1} {name}", fill=(30, 40, 36), font=font)
    im.save(path)


def scene(folder):
    """The birds at game size: perched along the top of the owner's broadleaf and a birch, and on the grass below."""
    trees = lic.load()
    W, H = 260, 110
    img = f.grassed(W, H)
    placed = []
    for name, (tx, key) in (("broadleaf", (6, "broadleaf")), ("birch", (150, "birch"))):
        rgb, on = trees[key]
        oy = H - on.shape[0] - 4
        for y in range(on.shape[0]):
            for x in range(on.shape[1]):
                if on[y, x] and 0 <= tx + x < W:
                    img[oy + y, tx + x] = rgb[y, x]
        # perches: points on the crown's upper edge
        tops = []
        for x in range(4, on.shape[1] - 4, 9):
            col = np.nonzero(on[:, x])[0]
            if len(col):
                tops.append((tx + x, oy + col.min() + 2))
        placed.append(tops)
    birds = [paint(r, c) for _, r, c in BIRDS]
    k = 0
    for tops in placed:
        for (x, y) in tops[:5]:
            rgb, on = birds[k % len(birds)]
            stamp(img, rgb, on, x - on.shape[1] // 2, y - on.shape[0] + 1)
            k += 1
    # the rest on the grass, each with a small shade at its feet
    for i in range(10):
        rgb, on = birds[i]
        x, y = 82 + (i % 5) * 13, 70 + (i // 5) * 18
        for dx in range(-3, 4):
            img[y + 1, x + dx] = img[y + 1, x + dx] * 0.7 + np.array([18, 58, 28]) * 0.3
        stamp(img, rgb, on, x - on.shape[1] // 2, y - on.shape[0] + 1)
    f.save(img, 5, os.path.join(folder, "birds-scene.png"))




# ------------------------------------------------------------------------------------------------------------ animation
# Round 2. The owner, 16:26: "The birds bodies wobble too much - their movement we handle as "moving the entire bird" - the
# animations should be more still and wings flapping etc." So the body is painted once, from the bird's map, and never
# changes in any frame: every frame is that one picture on one canvas, with only a small part changed over it. The eye
# shut, the tail flicked a pixel up, the beak opened, the wing flicked, the legs tucked, and in flight the far wing drawn
# behind the body, up, level or down. Hopping and flying move the whole picture; that is the game's to do.

def body_of(rows):
    w = max(len(r) for r in rows)
    return [r.ljust(w, ".") for r in rows]


def margin(rows):
    """How much room above and below the body its wing needs in flight."""
    g = body_of(rows)
    xs = [x for r in g for x, c in enumerate(r) if c in "WX"]
    return max(4, max(5, max(xs) - min(xs) + 1) - 1) + 1 if xs else 5


class Canvas:
    """One bird's frames: its body painted once, at a fixed place on a canvas with room for its wings."""

    def __init__(self, rows, colours):
        self.rows, self.colours = body_of(rows), colours
        self.m = margin(rows)
        rgb, on = paint(self.rows, colours)
        h, w = on.shape
        self.ox, self.oy = 3, self.m
        self.H, self.W = h + 2 * self.m, w + 5
        self.rgb = np.zeros((self.H, self.W, 3))
        self.on = np.zeros((self.H, self.W), dtype=bool)
        self.rgb[self.oy:self.oy + h, self.ox:self.ox + w] = rgb
        self.on[self.oy:self.oy + h, self.ox:self.ox + w] = on
        self.foot = self.oy + h - 1  # the row its feet stand on

    def cells(self, letters):
        return [(x, y) for y, r in enumerate(self.rows) for x, c in enumerate(r) if c in letters]

    def copy(self):
        return self.rgb.copy(), self.on.copy()

    def behind(self, rgb, on, extra):
        """Paint `extra` (a list of rows of part letters, at canvas offset) only where the body is not: the far wing."""
        rows, (ex, ey) = extra
        if not rows:
            return
        prgb, pon = paint(rows, self.colours)
        for y in range(pon.shape[0]):
            for x in range(pon.shape[1]):
                cx, cy = ex + x, ey + y
                if pon[y, x] and 0 <= cx < self.W and 0 <= cy < self.H and not self.on[cy, cx]:
                    rgb[cy, cx], on[cy, cx] = prgb[y, x], True

    # --- perched: one small part changed

    def idle(self):
        return self.copy()

    def blink(self):
        rgb, on = self.copy()
        head = "H" if self.cells("H") else "C"
        tone = tones(self.colours[head], 0.15)[1]
        for x, y in self.cells("E"):
            rgb[self.oy + y, self.ox + x] = tone
        return rgb, on

    def tail(self):
        """The tail flicked a pixel up: its pixels moved, nothing else."""
        rgb, on = self.copy()
        cells = self.cells("A")
        keep = {(x, y): self.rgb[self.oy + y, self.ox + x].copy() for x, y in cells}
        for x, y in cells:
            if (x, y + 1) not in keep:  # the tail's lowest pixels go
                rgb[self.oy + y, self.ox + x], on[self.oy + y, self.ox + x] = 0, False
        for (x, y), c in keep.items():
            cx, cy = self.ox + x, self.oy + y - 1
            if not self.on[cy, cx] or (x, y - 1) in keep:
                rgb[cy, cx], on[cy, cx] = c, True
        return rgb, on

    def chirp(self):
        """The beak opened: a pixel under its tip."""
        rgb, on = self.copy()
        k = self.cells("K")
        if k:
            x = max(x for x, _ in k)
            y = max(yy for xx, yy in k if xx == x)
            cx, cy = self.ox + x, self.oy + y + 1
            if not self.on[cy, cx]:
                rgb[cy, cx], on[cy, cx] = tones(self.colours["K"], 0.12)[0], True
        return rgb, on

    def flick(self):
        """The wings lifted a little at rest: a row of wing over the back, behind it."""
        rgb, on = self.copy()
        wing = self.cells("WX")
        if wing:
            top = min(y for _, y in wing)
            xs = [x for x, y in wing if y == top]
            row = "".join("W" if x in xs else "." for x in range(min(xs), max(xs) + 1))
            self.behind(rgb, on, ([row], (self.ox + min(xs) - 1, self.oy + top - 1)))
        return rgb, on

    # --- in flight: the legs tucked and the far wing out

    def tucked(self):
        rgb, on = self.copy()
        for x, y in self.cells("L"):
            rgb[self.oy + y, self.ox + x], on[self.oy + y, self.ox + x] = 0, False
        return rgb, on

    def flap(self, pose):
        rgb, on = self.tucked()
        wing = self.cells("WX")
        if not wing:
            return rgb, on
        xs = [x for x, _ in wing]
        x0, x1 = min(xs), max(xs)
        if x1 - x0 + 1 < 5:  # a small bird's wing still reads in flight: five across at the least
            mid = (x0 + x1) // 2
            x0, x1 = mid - 2, mid + 2
        span = x1 - x0 + 1
        blade = max(4, span - 1)
        bar = "X" if self.cells("X") else "W"
        top = min(y for _, y in wing)
        # the belly under the wing: the lowest body pixel in the wing's columns
        low = max(y for x, y in self.cells("".join(set("".join(self.rows)) - set(".L"))) if x0 <= x <= x1)
        rows = []
        if pose == "level":
            rows = ["W" * (span + 2), "WW" + "." * span]
            self.behind(rgb, on, (rows, (self.ox + x0 - 2, self.oy + top - 1)))
            return rgb, on
        for k in range(1, blade + 1):
            width = max(1, span - k)
            start = (span - width) // 2 - k // 2 + 1
            line = [".", ] * (span + blade)
            for i in range(width):
                line[blade + start + i - 1] = bar if (i == 0 and k % 2 == 0) else "W"
            rows.append("".join(line))
        if pose == "up":
            rows = rows[::-1]
            self.behind(rgb, on, (rows, (self.ox + x0 - blade + 1, self.oy + top - blade)))
        else:
            self.behind(rgb, on, (rows, (self.ox + x0 - blade + 1, self.oy + low + 1)))
        return rgb, on

    def frame(self, pose):
        if pose.startswith("wings-"):
            return self.flap(pose[6:])
        return getattr(self, pose)()


POSES = ["idle", "blink", "tail", "chirp", "flick", "tucked", "wings-up", "wings-level", "wings-down"]


def frames_sheet(folder):
    """Every bird's frames in a row, each on its canvas at the same place: the body never moves from frame to frame."""
    canvases = [Canvas(rows, colours) for _, rows, colours in BIRDS]
    cw = max(c.W for c in canvases) + 4
    ch = max(c.H for c in canvases) + 3
    W, H = (len(POSES) + 1) * cw, len(BIRDS) * ch + 4
    img = sky(W, H)
    for i, c in enumerate(canvases):
        for j, pose in enumerate(POSES):
            rgb, on = c.frame(pose)
            ox = (j + 1) * cw + (cw - c.W) // 2
            oy = 4 + i * ch + (ch - c.H) // 2
            if not pose.startswith("wings") and pose != "tucked":
                for x in range((j + 1) * cw + 2, (j + 2) * cw - 2):
                    img[oy + c.foot + 1, x] = BARK[3]
                    img[oy + c.foot + 2, x] = BARK[1]
            stamp(img, rgb, on, ox, oy)
    path = os.path.join(folder, "birds-frames.png")
    f.save(img, 6, path)
    from PIL import Image, ImageDraw, ImageFont
    im = Image.open(path)
    draw = ImageDraw.Draw(im)
    try:
        font = ImageFont.load_default(size=16)
    except TypeError:
        font = ImageFont.load_default()
    for i, (name, _, _) in enumerate(BIRDS):
        draw.text((6, (4 + i * ch + ch // 2) * 6 - 8), f"{i + 1} {name}", fill=(30, 40, 36), font=font)
    for j, pose in enumerate(POSES):
        draw.text(((j + 1) * cw * 6 + 6, 4), pose, fill=(30, 40, 36), font=font)
    im.save(path)


# Each bird's routine, a step a tenth of a second: (frame, how far the whole bird is lifted off the branch in pixels).
# The game moves the bird; the frames only flap, blink and flick.
def routine():
    r = [("idle", 0)] * 8 + [("blink", 0)] + [("idle", 0)] * 5 + [("tail", 0)] * 2 + [("idle", 0)] * 4
    r += [("chirp", 0), ("idle", 0), ("chirp", 0)] + [("idle", 0)] * 5 + [("flick", 0), ("idle", 0), ("flick", 0)] + [("idle", 0)] * 4
    r += [("idle", 1), ("idle", 2), ("idle", 2), ("idle", 1)] + [("idle", 0)] * 3  # a hop: the whole bird, nothing else
    cycle = ["wings-down", "wings-level", "wings-up", "wings-level"]
    lift = [1, 2, 3, 4, 5, 6, 7, 8, 8, 9, 9, 9, 10, 10, 10, 10]
    r += [(cycle[k % 4], h) for k, h in enumerate(lift)]
    r += [("wings-level", h) for h in (10, 9, 8, 7, 6, 5, 4, 3)]  # a glide down, the wing held
    r += [("wings-down", 2), ("wings-level", 1), ("tucked", 1), ("idle", 0)] + [("idle", 0)] * 4
    return r


def animated(folder):
    """All ten going through the routine, each a little behind the last, as an animated picture at five times."""
    from PIL import Image
    canvases = [Canvas(rows, colours) for _, rows, colours in BIRDS]
    steps = routine()
    cols = 5
    cw = max(c.W for c in canvases) + 10
    ch = max(c.H for c in canvases) + 14
    W, H = cols * cw, 2 * ch
    perch = ch - 6
    base = sky(W, H)
    for i in range(len(BIRDS)):
        ox, oy = (i % cols) * cw, (i // cols) * ch
        branch(base, ox + 4, ox + cw - 4, oy + perch + 1)
    frames = []
    cache = [{} for _ in canvases]
    for step in range(len(steps)):
        img = base.copy()
        for i, c in enumerate(canvases):
            pose, lift = steps[(step + i * 7) % len(steps)]
            if pose not in cache[i]:
                cache[i][pose] = c.frame(pose)
            rgb, on = cache[i][pose]
            ox, oy = (i % cols) * cw, (i // cols) * ch
            stamp(img, rgb, on, ox + (cw - c.W) // 2, oy + perch - c.foot - lift)
        frames.append(Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((W * 5, H * 5), Image.NEAREST))
    frames[0].save(os.path.join(folder, "birds-animated.gif"), save_all=True, append_images=frames[1:], duration=100, loop=0)


# ------------------------------------------------------------------------------------------------------- round 3: flight
# The owner, 16:28: "No the bodys can move a little! ... have the birds still in the air doing their animation! And let's
# make it more fluid please". So each bird hovers where it is, and its wings swing through a whole beat in many steps: a
# tapering blade from the shoulder, its angle eased round a circle (up, back, down, back), the far wing behind the body
# a shade darker and the near wing over it. The body rises a pixel on the downstroke. Big birds beat slowly; the small
# ones beat fast in bursts and glide with their wings shut between (`STYLE`).

import math

STYLE = {  # frames to a beat, beats in a burst, frames of glide after it (0: beats without stopping)
    "bluebird": (10, 1, 0), "robin": (10, 1, 0), "goldfinch": (6, 3, 8), "cardinal": (10, 1, 0), "jay": (12, 1, 0),
    "wren": (6, 3, 6), "chickadee": (6, 3, 6), "magpie": (12, 1, 0), "kingfisher": (8, 1, 0), "swallow": (12, 2, 12),
}


def blade(length, root, angle):
    """A wing as a map of letters, rooted at (0, 0) and reaching `length` along `angle` degrees (90 straight up, 0
    straight back toward the tail, -90 straight down), `root` pixels wide at the shoulder, tapering to its tip. Returns
    the points with their letters: the leading edge W, the trailing feathers X."""
    dx, dy = -math.cos(math.radians(angle)), -math.sin(math.radians(angle))
    px, py = -dy, dx  # across the blade
    pts = {}
    reach = int(length + root + 2)
    for y in range(-reach, reach + 1):
        for x in range(-reach, reach + 1):
            cx, cy = x + 0.5, y + 0.5
            t = cx * dx + cy * dy
            if t < -0.3 or t > length:
                continue
            u = cx * px + cy * py
            half = root * 0.5 * (1 - 0.75 * t / length) + 0.35
            # the trailing side (toward the tail as the wing moves) a little fuller than the leading
            if -half * 0.8 <= u <= half * 1.25:
                pts[(x, y)] = "X" if u > half * 0.35 and t > length * 0.35 else "W"
    return pts


class Flyer(Canvas):
    def __init__(self, name, rows, colours):
        super().__init__(rows, colours)
        self.name = name
        wing = self.cells("WX")
        xs = [x for x, _ in wing]
        span = max(5, max(xs) - min(xs) + 1)
        self.length = span + 1.0
        self.root = 3.0 if span >= 7 else 2.6
        top = min(y for _, y in wing)
        row = sorted(x for x, y in wing if y == top)
        self.shoulder = (self.ox + (row[0] + row[-1]) // 2 + 1, self.oy + top)
        self.bar = "X" if self.cells("X") else "W"

    def wing_layer(self, angle, near):
        pts = blade(self.length, self.root, angle)
        xs = [x for x, _ in pts]
        ys = [y for _, y in pts]
        x0, y0 = min(xs), min(ys)
        rows = [["."] * (max(xs) - x0 + 1) for _ in range(max(ys) - y0 + 1)]
        for (x, y), c in pts.items():
            rows[y - y0][x - x0] = c if self.bar == "X" else "W"
        rgb, on = paint(["".join(r) for r in rows], self.colours)
        if not near:
            rgb = rgb * 0.78
        sx, sy = self.shoulder
        if near:
            sx, sy = sx + 1, sy + 1
        return rgb, on, sx + x0, sy + y0

    def flying(self, angle, bob):
        """The bird in the air: legs tucked, its far wing behind, its near wing over it, the whole lifted by `bob`."""
        base_rgb, base_on = self.tucked()
        rgb = np.zeros_like(base_rgb)
        on = np.zeros_like(base_on)
        far = self.wing_layer(angle + 8, False)
        nearw = self.wing_layer(angle, True)

        def put(layer, under):
            lrgb, lon, lx, ly = layer
            for y in range(lon.shape[0]):
                for x in range(lon.shape[1]):
                    X, Y = lx + x, ly + y
                    if lon[y, x] and 0 <= X < self.W and 0 <= Y < self.H and not (under and base_on[Y, X]):
                        rgb[Y, X], on[Y, X] = lrgb[y, x], True

        put(far, True)
        rgb[base_on], on[base_on] = base_rgb[base_on], True
        put(nearw, False)
        if bob:
            rgb, on = np.roll(rgb, -bob, axis=0), np.roll(on, -bob, axis=0)
        return rgb, on

    def beat(self, k, n):
        """The k-th of n frames of a beat: the wing's angle eased round (top at 0, bottom halfway), the body up on the
        downstroke."""
        ph = k / n
        angle = 5 + 70 * math.cos(2 * math.pi * ph)  # 75 up, -65 down
        bob = 1 if 0.2 <= ph < 0.65 else 0
        return angle, bob

    def frames(self):
        """A whole loop of this bird's flight, frame by frame."""
        n, burst, glide = STYLE[self.name]
        out = [self.flying(*self.beat(k, n)) for _ in range(burst) for k in range(n)]
        if glide:
            shut = self.tucked()
            out += [shut] * glide
        return out


def flight_sheet(folder):
    """A beat of each bird, frame by frame, at its own pace."""
    flyers = [Flyer(n, r, c) for n, r, c in BIRDS]
    most = max(STYLE[f.name][0] for f in flyers)
    cw = max(f.W for f in flyers) + 8
    ch = max(f.H for f in flyers) + 8
    W, H = (most + 1) * cw, len(flyers) * ch + 4
    img = sky(W, H)
    for i, fl in enumerate(flyers):
        n = STYLE[fl.name][0]
        for k in range(n):
            rgb, on = fl.flying(*fl.beat(k, n))
            stamp(img, rgb, on, (k + 1) * cw + 4, 4 + i * ch + 4)
    path = os.path.join(folder, "birds-flight-frames.png")
    f.save(img, 5, path)
    from PIL import Image, ImageDraw, ImageFont
    im = Image.open(path)
    draw = ImageDraw.Draw(im)
    try:
        font = ImageFont.load_default(size=15)
    except TypeError:
        font = ImageFont.load_default()
    for i, fl in enumerate(flyers):
        draw.text((6, (4 + i * ch + ch // 2) * 5 - 8), f"{i + 1} {fl.name}", fill=(30, 40, 36), font=font)
    im.save(path)


def flight_gif(folder):
    """All ten hovering where they are, each flapping at its own pace and out of step, twenty frames a second."""
    from PIL import Image
    flyers = [Flyer(n, r, c) for n, r, c in BIRDS]
    loops = [fl.frames() for fl in flyers]
    cols = 5
    cw = max(fl.W for fl in flyers) + 8
    ch = max(fl.H for fl in flyers) + 6
    W, H = cols * cw, 2 * ch
    base = sky(W, H)
    total = 120
    frames = []
    for t in range(total):
        img = base.copy()
        for i, (fl, loop) in enumerate(zip(flyers, loops)):
            rgb, on = loop[(t + i * 5) % len(loop)]
            ox, oy = (i % cols) * cw, (i // cols) * ch
            stamp(img, rgb, on, ox + (cw - fl.W) // 2, oy + (ch - fl.H) // 2)
        frames.append(Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((W * 5, H * 5), Image.NEAREST))
    frames[0].save(os.path.join(folder, "birds-flying.gif"), save_all=True, append_images=frames[1:], duration=50, loop=0)


# ---------------------------------------------------------------------------------------------- round 4: a wing of its own
# The owner, 16:31: "it looks like not the birds' wings flapping but some artificial wings you attach ... now they are just
# rotating - we want them more realistic". So in flight the folded wing leaves the body (its pixels become the back and
# belly under it) and the bird's own wing opens from the shoulder: an arm, then a wrist and a hand of separate long
# feathers, in the bird's own wing colours, its bar along the trailing edge. On the downstroke the wing is stretched out,
# its feathers spread; on the upstroke the wrist folds and the hand trails back and in. The far wing follows a step behind.
# The body rises on the downstroke, the tail fans down as it pushes.

def ease(u):
    return 0.5 - 0.5 * math.cos(math.pi * max(0.0, min(1.0, u)))


def wing_pose(ph, down=0.42):
    """The wing at phase `ph` of a beat (0 top of the stroke): the arm's angle (90 up, 0 back, -90 down), how far the
    hand turns from it, how far out the hand reaches (1 full) and how much the feathers spread."""
    if ph < down:  # the downstroke: quick, the wing stretched, the tips lagging a little above
        u = ease(ph / down)
        arm = 78 - 128 * u
        return arm, 14 - 8 * u, 1.0, 1.0
    u = (ph - down) / (1 - down)  # the upstroke: slower, the wrist folding so the hand trails back and in
    arm = -50 + 128 * ease(u)
    fold = math.sin(math.pi * u)
    return arm, 14 - 70 * fold, 1.0 - 0.4 * fold, 0.35


class Winged(Canvas):
    def __init__(self, name, rows, colours):
        self.name = name
        colours = dict(colours)
        w = hexc(colours["W"])
        colours["P"] = "#%02x%02x%02x" % tuple(int(v * 0.72) for v in w)  # the long flight feathers, a deeper wing
        super().__init__(rows, colours)
        P = 4  # an open wing reaches further than the folded one: more room all round
        self.rgb = np.pad(self.rgb, ((P, P), (P, P), (0, 0)))
        self.on = np.pad(self.on, ((P, P), (P, P)))
        self.ox, self.oy, self.H, self.W, self.foot = self.ox + P, self.oy + P, self.H + 2 * P, self.W + 2 * P, self.foot + P
        wing = self.cells("WX")
        xs = [x for x, _ in wing]
        self.span = max(5, max(xs) - min(xs) + 1)
        top = min(y for _, y in wing)
        row = sorted(x for x, y in wing if y == top)
        self.shoulder = (self.ox + (row[0] + row[-1]) // 2 + 1, self.oy + top + 1)
        self.bar = "X" if self.cells("X") else None
        # the body without its folded wing: each wing pixel takes the part beside it toward the back, else above
        rows2 = [list(r) for r in self.rows]
        for x, y in sorted(wing, key=lambda p: (p[1], p[0])):
            under = None
            for nx, ny in ((x, y + 1), (x - 1, y), (x, y - 1), (x + 1, y)):
                if 0 <= ny < len(rows2) and 0 <= nx < len(rows2[0]) and rows2[ny][nx] not in "WXLE.":
                    under = rows2[ny][nx]
                    break
            rows2[y][x] = under or "B"
        for x, y in self.cells("L"):
            rows2[y][x] = "."
        rgb, on = paint(["".join(r) for r in rows2], colours)
        h, w_ = on.shape
        self.open_rgb = np.zeros((self.H, self.W, 3))
        self.open_on = np.zeros((self.H, self.W), dtype=bool)
        self.open_rgb[self.oy:self.oy + h, self.ox:self.ox + w_] = rgb
        self.open_on[self.oy:self.oy + h, self.ox:self.ox + w_] = on

    def wing_map(self, arm, turn, reach, spread, scale):
        """The open wing as letters about the shoulder: W the arm's coverts, the bar along its trailing edge, P the
        flight feathers of the hand, each a line of its own."""
        pts = {}
        la = self.span * 0.42 * scale
        lh = (self.span * 0.62 + 1) * scale * reach

        def d(angle):
            return -math.cos(math.radians(angle)), -math.sin(math.radians(angle))

        def put(x, y, c, over=True):
            k = (int(math.floor(x)), int(math.floor(y)))
            if over or k not in pts:
                pts[k] = c

        ax, ay = d(arm)
        px, py = -ay, ax  # toward the leading edge; its opposite trails
        t = 0.0
        while t <= la:
            cx, cy = 0.5 + ax * t, 0.5 + ay * t
            for w in (0.0, 0.9):
                put(cx + px * w * 0.8, cy + py * w * 0.8, "W")
            for w in (1.0, 2.0, 2.9 - 0.9 * t / max(la, 1)):
                put(cx - px * w, cy - py * w, (self.bar if self.bar and w < 1.9 else "P") if w > 0.5 else "W")
            t += 0.25
        wx, wy = 0.5 + ax * la, 0.5 + ay * la
        n = 4 if self.span >= 7 else 3
        for k in range(n):  # the primaries, from the wrist out, fanning toward the trailing side
            ang = arm + turn - k * (9 + 9 * spread)
            hx, hy = d(ang)
            length = lh - k * 0.8
            sx, sy = wx - px * k * 0.55, wy - py * k * 0.55
            t = 0.0
            while t <= length:
                put(sx + hx * t, sy + hy * t, "P" if t > length * 0.3 or k else "W", over=False)
                t += 0.25
        return pts

    def layer(self, pose, near):
        arm, turn, reach, spread = pose
        pts = self.wing_map(arm, turn, reach, spread, 1.0 if near else 0.82)
        xs = [x for x, _ in pts]
        ys = [y for _, y in pts]
        x0, y0 = min(xs), min(ys)
        rows = [["."] * (max(xs) - x0 + 1) for _ in range(max(ys) - y0 + 1)]
        for (x, y), c in pts.items():
            rows[y - y0][x - x0] = c
        rgb, on = paint(["".join(r) for r in rows], self.colours)
        sx, sy = self.shoulder
        if not near:
            rgb = rgb * 0.74
            sx, sy = sx - 1, sy - 1
        return rgb, on, sx + x0, sy + y0

    def fly(self, ph, beat_frames):
        """The bird at phase `ph` of a beat."""
        rgb = np.zeros((self.H, self.W, 3))
        on = np.zeros((self.H, self.W), dtype=bool)

        def put(layer, under):
            lrgb, lon, lx, ly = layer
            for y in range(lon.shape[0]):
                for x in range(lon.shape[1]):
                    X, Y = lx + x, ly + y
                    if lon[y, x] and 0 <= X < self.W and 0 <= Y < self.H and not (under and self.open_on[Y, X]):
                        rgb[Y, X], on[Y, X] = lrgb[y, x], True

        lag = (ph - 1.0 / beat_frames) % 1.0  # the far wing a frame behind
        put(self.layer(wing_pose(lag), False), True)
        rgb[self.open_on], on[self.open_on] = self.open_rgb[self.open_on], True
        # the tail fanned down a pixel as the wings push
        if 0.15 <= ph < 0.5:
            for x, y in self.cells("A"):
                X, Y = self.ox + x, self.oy + y + 1
                if (x, y + 1) not in self.cells("A") and not on[Y, X]:
                    rgb[Y, X], on[Y, X] = self.open_rgb[self.oy + y, X] * 0.9, True
        put(self.layer(wing_pose(ph), True), False)
        bob = 1 if 0.25 <= ph < 0.7 else 0
        if bob:
            rgb, on = np.roll(rgb, -bob, axis=0), np.roll(on, -bob, axis=0)
        return rgb, on

    def glide(self, shut):
        if shut:
            return self.tucked()
        return self.fly_held()

    def fly_held(self):
        rgb = np.zeros((self.H, self.W, 3))
        on = np.zeros((self.H, self.W), dtype=bool)
        held = (8, -6, 1.0, 0.7)
        for near in (False, True):
            lrgb, lon, lx, ly = self.layer(held, near)
            if near:
                rgb[self.open_on], on[self.open_on] = self.open_rgb[self.open_on], True
            for y in range(lon.shape[0]):
                for x in range(lon.shape[1]):
                    X, Y = lx + x, ly + y
                    if lon[y, x] and 0 <= X < self.W and 0 <= Y < self.H and (near or not self.open_on[Y, X]):
                        rgb[Y, X], on[Y, X] = lrgb[y, x], True
        return rgb, on

    def loop(self):
        n, burst, glide, shut = STYLE4[self.name]
        out = [self.fly(k / n, n) for _ in range(burst) for k in range(n)]
        if glide:
            g = self.glide(shut)
            out += [g] * glide
        return out


STYLE4 = {  # frames to a beat, beats in a burst, frames of glide after, whether it glides with its wings shut
    "bluebird": (12, 1, 0, False), "robin": (12, 1, 0, False), "goldfinch": (8, 3, 10, True), "cardinal": (12, 1, 0, False),
    "jay": (14, 1, 0, False), "wren": (8, 3, 8, True), "chickadee": (8, 3, 8, True), "magpie": (14, 1, 0, False),
    "kingfisher": (10, 1, 0, False), "swallow": (12, 2, 14, False),
}


def winged_sheet(folder):
    birds = [Winged(n, r, c) for n, r, c in BIRDS]
    cols = 12
    cw = max(b.W for b in birds) + 6
    ch = max(b.H for b in birds) + 4
    W, H = (cols + 1) * cw, len(birds) * ch + 4
    img = sky(W, H)
    for i, b in enumerate(birds):
        for k in range(cols):
            rgb, on = b.fly(k / cols, cols)
            stamp(img, rgb, on, (k + 1) * cw + 3, 4 + i * ch + 2)
    path = os.path.join(folder, "birds-wings-frames.png")
    f.save(img, 5, path)
    from PIL import Image, ImageDraw, ImageFont
    im = Image.open(path)
    draw = ImageDraw.Draw(im)
    try:
        font = ImageFont.load_default(size=15)
    except TypeError:
        font = ImageFont.load_default()
    for i, b in enumerate(birds):
        draw.text((6, (4 + i * ch + ch // 2) * 5 - 8), f"{i + 1} {b.name}", fill=(235, 240, 230) if i > 6 else (30, 40, 36), font=font)
    im.save(path)


def winged_gif(folder):
    from PIL import Image
    birds = [Winged(n, r, c) for n, r, c in BIRDS]
    loops = [b.loop() for b in birds]
    cols = 5
    cw = max(b.W for b in birds) + 10
    ch = max(b.H for b in birds) + 8
    W, H = cols * cw, 2 * ch
    base = sky(W, H)
    total = 168
    frames = []
    for t in range(total):
        img = base.copy()
        for i, (b, loop) in enumerate(zip(birds, loops)):
            rgb, on = loop[(t + i * 5) % len(loop)]
            ox, oy = (i % cols) * cw, (i // cols) * ch
            stamp(img, rgb, on, ox + (cw - b.W) // 2, oy + (ch - b.H) // 2)
        frames.append(Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((W * 5, H * 5), Image.NEAREST))
    frames[0].save(os.path.join(folder, "birds-flying.gif"), save_all=True, append_images=frames[1:], duration=45, loop=0)


# ------------------------------------------------------------------------------------------- round 4b: drawn wing poses
# A wing worked out line by line came out scratchy. So the wing's poses are drawn, as a pixel artist draws key poses,
# in two sizes, and the beat steps through them: up, half up, spread back, half down, down, then the upstroke with the
# wrist folded (the hand trailing back, then rising). `o` is the shoulder, W the coverts in the bird's wing colour, X its
# bar, P the long flight feathers a shade deeper.

WING_POSES = {
    "medium": {
        "up":      [".P.....", ".PP....", "..PW...", "..PWW..", "...XWW.", "....XWo"],
        "upmid":   ["PP......", ".PPW....", "..PXWW..", "...XXWWo"],
        "level":   ["PPPPXXWWWo", ".PPPPXXWW."],
        "downmid": ["...XXWWo", "..PXWW..", ".PPW....", "PP......"],
        "down":    ["....XWo", "....XW.", "...PW..", "...PP..", "..PP...", "..P...."],
        "fold":    ["..XXWWo", "PPPPXW.", ".PP...."],
        "rise":    ["...WW..", "..XWWo.", "PPPX...", ".PP...."],
    },
    "small": {
        "up":      [".P...", ".PW..", "..XWo"],
        "upmid":   ["PP...", ".PXWo"],
        "level":   ["PPXWWo", ".PXW.."],
        "downmid": ["..XWo", ".PW..", "PP..."],
        "down":    ["..XWo", "..PW.", ".PP..", ".P..."],
        "fold":    [".XWWo", "PPX.."],
        "rise":    ["..WW.", ".XWo.", "PP..."],
    },
}

# The beat: the downstroke quick, the upstroke slower, a moment held at the top.
SCHEDULE = {
    8: ["up", "upmid", "level", "downmid", "down", "fold", "rise", "up"],
    10: ["up", "upmid", "level", "downmid", "down", "down", "fold", "rise", "rise", "up"],
    12: ["up", "up", "upmid", "level", "downmid", "down", "down", "fold", "fold", "rise", "rise", "up"],
    14: ["up", "up", "upmid", "level", "level", "downmid", "down", "down", "fold", "fold", "rise", "rise", "rise", "up"],
}
LIFTED = {"downmid", "down", "fold"}  # the body a pixel up as the stroke pushes


class Drawn(Winged):
    def __init__(self, name, rows, colours):
        super().__init__(name, rows, colours)
        self.size = "small" if self.span <= 5 else "medium"

    def drawn_layer(self, pose, near):
        rows = WING_POSES[self.size][pose]
        sxo = syo = None
        out = []
        for y, r in enumerate(rows):
            line = ""
            for x, c in enumerate(r):
                if c == "o":
                    sxo, syo = x, y
                    c = "W"
                if c == "X" and not self.bar:
                    c = "W"
                line += c
            out.append(line)
        rgb, on = paint(out, self.colours)
        sx, sy = self.shoulder
        if not near:
            rgb = rgb * 0.74
            sx, sy = sx - 1, sy - 1
        return rgb, on, sx - sxo, sy - syo

    def drawn(self, pose, far_pose, lifted):
        rgb = np.zeros((self.H, self.W, 3))
        on = np.zeros((self.H, self.W), dtype=bool)

        def put(layer, under):
            lrgb, lon, lx, ly = layer
            for y in range(lon.shape[0]):
                for x in range(lon.shape[1]):
                    X, Y = lx + x, ly + y
                    if lon[y, x] and 0 <= X < self.W and 0 <= Y < self.H and not (under and self.open_on[Y, X]):
                        rgb[Y, X], on[Y, X] = lrgb[y, x], True

        put(self.drawn_layer(far_pose, False), True)
        rgb[self.open_on], on[self.open_on] = self.open_rgb[self.open_on], True
        if pose in ("downmid", "down"):  # the tail fans down as it pushes
            cells = set(self.cells("A"))
            for x, y in cells:
                X, Y = self.ox + x, self.oy + y + 1
                if (x, y + 1) not in cells and not on[Y, X]:
                    rgb[Y, X], on[Y, X] = self.open_rgb[self.oy + y, X] * 0.9, True
        put(self.drawn_layer(pose, True), False)
        if lifted:
            rgb, on = np.roll(rgb, -1, axis=0), np.roll(on, -1, axis=0)
        return rgb, on

    def beat_frames(self, n):
        sched = SCHEDULE[n]
        return [self.drawn(sched[k], sched[k - 1], sched[k] in LIFTED) for k in range(n)]

    def loop(self):
        n, burst, glide, shut = STYLE4[self.name]
        out = self.beat_frames(n) * burst
        if glide:
            out += [self.tucked() if shut else self.drawn("level", "level", False)] * glide
        return out


def drawn_sheet(folder):
    birds = [Drawn(n, r, c) for n, r, c in BIRDS]
    cols = 12
    cw = max(b.W for b in birds) + 2
    ch = max(b.H for b in birds) + 2
    W, H = (cols + 2) * cw, len(birds) * ch + 4
    img = sky(W, H)
    for i, b in enumerate(birds):
        for k, (rgb, on) in enumerate(b.beat_frames(12)):
            stamp(img, rgb, on, (k + 2) * cw + 1, 4 + i * ch + 1)
    path = os.path.join(folder, "birds-wings-frames.png")
    f.save(img, 6, path)
    from PIL import Image, ImageDraw, ImageFont
    im = Image.open(path)
    draw = ImageDraw.Draw(im)
    try:
        font = ImageFont.load_default(size=16)
    except TypeError:
        font = ImageFont.load_default()
    for i, b in enumerate(birds):
        draw.text((6, (4 + i * ch + ch // 2) * 6 - 8), f"{i + 1} {b.name}", fill=(235, 240, 230) if i > 5 else (30, 40, 36), font=font)
    im.save(path)


def drawn_gif(folder):
    from PIL import Image
    birds = [Drawn(n, r, c) for n, r, c in BIRDS]
    loops = [b.loop() for b in birds]
    cols = 5
    cw = max(b.W for b in birds) + 4
    ch = max(b.H for b in birds) + 2
    W, H = cols * cw, 2 * ch
    base = sky(W, H)
    total = 168
    frames = []
    for t in range(total):
        img = base.copy()
        for i, (b, loop) in enumerate(zip(birds, loops)):
            rgb, on = loop[(t + i * 5) % len(loop)]
            ox, oy = (i % cols) * cw, (i // cols) * ch
            stamp(img, rgb, on, ox + (cw - b.W) // 2, oy + (ch - b.H) // 2)
        frames.append(Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((W * 6, H * 6), Image.NEAREST))
    frames[0].save(os.path.join(folder, "birds-flying.gif"), save_all=True, append_images=frames[1:], duration=50, loop=0)


def main_animation(folder):
    os.makedirs(folder, exist_ok=True)
    frames_sheet(folder)
    animated(folder)
    drawn_sheet(folder)
    drawn_gif(folder)


def main(folder):
    os.makedirs(folder, exist_ok=True)
    close(folder)
    scene(folder)
    main_animation(folder)
    print(f"look_birds: {len(BIRDS)} birds, their frames and an animation")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "birds"))
