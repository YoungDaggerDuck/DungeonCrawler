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


def main_animation(folder):
    os.makedirs(folder, exist_ok=True)
    frames_sheet(folder)
    animated(folder)


def main(folder):
    os.makedirs(folder, exist_ok=True)
    close(folder)
    scene(folder)
    main_animation(folder)
    print(f"look_birds: {len(BIRDS)} birds, their frames and an animation")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "birds"))
