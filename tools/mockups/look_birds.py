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
# The owner, 16:23: "Now lets work on some animations for each!" Every frame is made from the bird's own map by one rule,
# so the ten move alike and each keeps its shape: perched (idle, a blink, the tail flicked up), pecking (its front tilted
# down), hopping (crouched, then off its feet) and flying (its far wing up over the back, level, down under the belly; its
# feet tucked).

HEADISH = set("HCRFEKMN")


def grid(rows):
    w = max(len(r) for r in rows)
    return [list(r.ljust(w, ".")) for r in rows]


def rows_of(g):
    return ["".join(r) for r in g]


def pad(g, top=0, bottom=0, left=0, right=0):
    w = len(g[0]) + left + right
    out = [["."] * w for _ in range(top)]
    for r in g:
        out.append(["."] * left + r + ["."] * right)
    out += [["."] * w for _ in range(bottom)]
    return out


def blink(rows):
    g = grid(rows)
    for r in g:
        for i, c in enumerate(r):
            if c == "E":
                r[i] = "H" if "H" in "".join(rows) else "C"
    return rows_of(g)


def tail_up(rows):
    """The tail flicked a pixel up."""
    g = pad(grid(rows), top=1)
    h, w = len(g), len(g[0])
    for y in range(1, h):
        for x in range(w):
            if g[y][x] == "A":
                g[y - 1][x], g[y][x] = "A", "."
    return rows_of(g)


def peck(rows, depth):
    """Pecking: its head and beak dipped forward and down by `depth`, its body and feet where they were."""
    g = grid(rows)
    h, w = len(g), len(g[0])
    fwd = (depth + 1) // 2
    out = pad([[c if c not in HEADISH else "." for c in r] for r in g], right=fwd)
    for y in range(h):
        for x in range(w):
            if g[y][x] in HEADISH and y + depth < h - 1:
                out[y + depth][x + fwd] = g[y][x]
    # the neck: where the head left a hole above the body, the back's colour
    for y in range(h - 1):
        for x in range(w + fwd):
            if out[y][x] == "." and any(out[y + 1][x] in "BTW" for _ in [0]) and any(g[yy][x] in HEADISH for yy in range(h)):
                if y > 0 and out[y - 1][x] in HEADISH:
                    out[y][x] = "B"
    return rows_of(out)


def no_legs(rows):
    return [r for r in rows if set(r) - set(".L")]


def crouch(rows):
    """Its legs folded: the body down onto its feet."""
    g = [r for r in rows if not (set(r) <= set(".L"))]
    feet = [r for r in rows if set(r) <= set(".L") and "L" in r]
    return g + [feet[0].replace("L", "L")] if feet else g


def wings(rows, pose):
    """Its far wing in flight, as long as its wing is: 'up', a tapering blade raised over its back and swept back; 'mid',
    level behind it; 'down', the same blade under its belly. The wing's own pixels on the body are kept, the feet tucked."""
    body = no_legs(rows)
    g = grid(body)
    h, w = len(g), len(g[0])
    wing_px = [(x, y) for y in range(h) for x in range(w) if g[y][x] in "WX"]
    if not wing_px:
        return body
    xs = sorted(x for x, _ in wing_px)
    x0, x1 = xs[0], xs[-1]
    xc = (x0 + x1 + 1) // 2
    top = min(y for _, y in wing_px)
    bot = max(y for _, y in wing_px)
    span = max(4, x1 - x0 + 1)
    blade = max(3, span - 1)  # how far it reaches from the body
    bar = "X" if any(g[y][x] == "X" for x, y in wing_px) else "W"
    if pose == "up":
        g = pad(g, top=blade)
        top += blade
        for k in range(1, blade + 1):
            y = top - k
            width = max(1, span - k - 1)
            start = xc - width // 2 - k // 2  # swept back toward the tail as it rises
            for x in range(max(0, start), min(len(g[0]), start + width)):
                g[y][x] = bar if (x == start and k % 2 == 0) else "W"
    elif pose == "down":
        g = pad(g, bottom=blade - 1)
        for k in range(1, blade):
            y = bot + k
            width = max(1, span - k - 1)
            start = xc - width // 2 - k // 2
            for x in range(max(0, start), min(len(g[0]), start + width)):
                if g[y][x] == ".":
                    g[y][x] = bar if (x == start and k % 2 == 0) else "W"
    else:
        g = pad(g, top=1, left=2)
        for x in range(x0, x1 + 3):
            if g[top][x] in ".":
                g[top][x] = "W"
            if g[top + 1][x] == "." and x < x0 + 2:
                g[top + 1][x] = "W"
    return rows_of(g)


POSES = ["idle", "blink", "tail", "peck-1", "peck-2", "crouch", "hop", "wings-up", "wings-level", "wings-down"]


def poses(rows):
    return {
        "idle": rows,
        "blink": blink(rows),
        "tail": tail_up(rows),
        "peck-1": peck(rows, 1),
        "peck-2": peck(rows, 2),
        "crouch": crouch(rows),
        "hop": no_legs(rows),
        "wings-up": wings(rows, "up"),
        "wings-level": wings(rows, "mid"),
        "wings-down": wings(rows, "down"),
    }


def frames_sheet(folder):
    """Every bird's frames in a row, each standing on a line where its feet are (flying frames lifted)."""
    cw, ch = 20, 22
    W, H = (len(POSES) + 1) * cw, len(BIRDS) * ch
    img = sky(W, H)
    for i, (name, rows, colours) in enumerate(BIRDS):
        ps = poses(rows)
        for j, pose in enumerate(POSES):
            rgb, on = paint(ps[pose], colours)
            ox = (j + 1) * cw + (cw - on.shape[1]) // 2
            foot = i * ch + 16
            lift = {"hop": 3, "wings-up": 4, "wings-level": 5, "wings-down": 5}.get(pose, 0)
            if not lift:
                for x in range((j + 1) * cw + 2, (j + 2) * cw - 2):
                    img[foot + 1, x] = BARK[3]
                    img[foot + 2, x] = BARK[1]
            stamp(img, rgb, on, ox, foot - on.shape[0] + 1 - lift)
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
        draw.text((6, i * ch * 6 + 40), f"{i + 1} {name}", fill=(30, 40, 36), font=font)
    for j, pose in enumerate(POSES):
        draw.text(((j + 1) * cw * 6 + 6, 4), pose, fill=(30, 40, 36), font=font)
    im.save(path)


# A little routine for each bird, a frame a step, about a tenth of a second each: it sits, blinks, flicks its tail,
# pecks twice, hops, sits, then takes off, flies a few beats and comes back down.
ROUTINE = (["idle"] * 6 + ["blink"] + ["idle"] * 3 + ["tail", "tail", "idle"] + ["peck-1", "peck-2", "peck-2", "peck-1", "idle"] * 2
           + ["crouch", "hop", "hop", "crouch", "idle", "idle"] + ["crouch"]
           + ["wings-down", "wings-level", "wings-up", "wings-level"] * 4 + ["wings-down", "crouch", "idle", "idle"])
LIFTS = {"hop": [0, 3, 3, 0], "fly": 6}


def animated(folder):
    """All ten going through the routine at once, each in its cell, as an animated picture at five times."""
    from PIL import Image
    cols, cw, ch = 5, 30, 30
    W, H = cols * cw, 2 * ch
    base = sky(W, H)
    for i in range(len(BIRDS)):
        ox, oy = (i % cols) * cw, (i // cols) * ch
        branch(base, ox + 4, ox + cw - 4, oy + 22)
    painted = [{p: paint(r, colours) for p, r in poses(rows).items()} for _, rows, colours in BIRDS]
    frames = []
    for step in range(len(ROUTINE)):
        img = base.copy()
        for i in range(len(BIRDS)):
            offset = (step + i * 3) % len(ROUTINE)  # each bird a little behind the last, so they are not in step
            p = ROUTINE[offset]
            rgb, on = painted[i][p]
            ox, oy = (i % cols) * cw, (i // cols) * ch
            lift = 0
            if p == "hop":
                lift = 3
            if p.startswith("wings"):
                k = offset - ROUTINE.index("wings-down")
                lift = min(8, 2 + k) if k < 10 else max(2, 8 - (k - 10) * 2)
            x = ox + (cw - on.shape[1]) // 2
            stamp(img, rgb, on, x, oy + 22 - on.shape[0] - lift)
        frames.append(Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((W * 5, H * 5), Image.NEAREST))
    frames[0].save(os.path.join(folder, "birds-animated.gif"), save_all=True, append_images=frames[1:], duration=110, loop=0)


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
