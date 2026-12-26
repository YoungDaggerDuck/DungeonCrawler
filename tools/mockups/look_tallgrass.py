# Mock-ups of the meadow's tall grass, for the owner to choose from (19 December 2026: "Now let's focus on tall grass
# textures! Give me 20 examples art process"). Looks only (docs/art/process.md, "Looks first"): nothing here is in the game
# until the owner picks. The names are working names.
#
# A tuft is a fan of blades a tile across, each a curve from its root, laid back to front: the blades behind darkest, those
# in front lit, every blade darker at its root and lighter toward its tip, a blade that leans toward the light (the upper
# left) a tone lighter than one that leans away. Some carry seed heads, plumes, foxtails or little flowers at their tips.
# Each sits in the turf (look_foliage.settle) and the light casts its shadow (look_foliage.cast); no outline, never black.
#
#   python3 -I tools/mockups/look_tallgrass.py [out folder]   writes grass-close.png (numbered), grass-meadow.png (each
#                                                               as a patch of three at game size) and one picture each

import importlib.util
import math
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
fl = load_module("look_flowers")
lv = f.lv
h, hexc = lv.h, lv.hexc
hramp = fl.hramp
Thing = f.Thing
CX, FOOT = f.TILE_X + 8, f.FOOT

VARIANT = 0  # moves every seed: more versions of a tuft


def green(hue=110, sat=0.55, lo=0.16, hi=0.70, lean=22):
    return hramp(hue, sat, lo, hi, n=6, lean=lean)


# ------------------------------------------------------------------------------------------------------------ blades

def blade(cv, x0, y0, tall, lean, bend, ramp, layer, wide=1, top_ramp=None, tip_light=True):
    """A blade from its root (x0, y0) up `tall` pixels, leaning `lean` pixels over its height and bending a further `bend`
    toward its tip; `layer` 0 behind, 1 between, 2 in front. Its tone: the layer's, darker at the root, lighter toward the
    tip, a step lighter if it leans toward the light. Returns its tip."""
    n = len(ramp)
    pts = []
    steps = max(2, int(tall * 1.4))
    last = None
    for i in range(steps + 1):
        t = i / steps
        x = x0 + lean * t + bend * t * t
        y = y0 - tall * t
        p = (int(round(x)), int(round(y)))
        if p == last:
            continue
        last = p
        pts.append((p, t))
    toward = 1 if lean + bend < -0.5 else -1 if lean + bend > 1.5 else 0
    for (x, y), t in pts:
        k = layer + (0 if t < 0.25 else 1 if t < 0.6 else 2) + max(0, toward)
        if toward < 0:
            k -= 1
        if tip_light and t > 0.88:
            k += 1
        k = max(0, min(n - 1, k))
        r = top_ramp if (top_ramp is not None and t > 0.55) else ramp
        cv.put(x, y, r[min(len(r) - 1, k)])
        if wide > 1 and t < 0.45:
            # a broad blade: its second column a tone darker, on the side away from the light
            cv.put(x + 1, y, ramp[max(0, k - 1)])
    return pts[-1][0]


def fan(cv, seed, count, tall, spread, ramp, wide=1, droop=0.0, lean_all=0.0, top_ramp=None, base_w=5, tip_light=True):
    """A fan of blades from a tuft's foot: the outer ones lean out and droop, the middle ones stand; laid back to front.
    Returns each blade's tip and layer."""
    blades = []
    for k in range(count):
        u = (k / max(1, count - 1)) * 2 - 1 if count > 1 else 0  # -1 left .. 1 right
        u += (h(seed, k, 1) - 0.5) * 0.35
        x0 = CX + u * base_w / 2 + (h(seed, k, 2) - 0.5)
        t = tall * (1 - 0.38 * abs(u) ** 1.4) * (0.82 + 0.3 * h(seed, k, 3))
        lean = u * spread + lean_all
        bend = u * droop * t + (h(seed, k, 4) - 0.5) * 1.5
        layer = 0 if h(seed, k, 5) < 0.34 else 1 if h(seed, k, 5) < 0.67 else 2
        blades.append((layer, x0, t, lean, bend, k))
    tips = []
    for layer, x0, t, lean, bend, k in sorted(blades):
        tip = blade(cv, x0, FOOT, t, lean, bend, ramp, layer, wide=wide, top_ramp=top_ramp, tip_light=tip_light)
        tips.append((tip, layer, k))
    return tips


# ------------------------------------------------------------------------------------------------------------ heads

def seedhead(cv, x, y, ramp, length=4, lean=0):
    """A seed head up a stalk's tip: grains alternating either side, lit on the left."""
    for i in range(length):
        yy = y - i
        xx = x + (lean * i) // max(1, length)
        cv.put(xx, yy, ramp[2 if i < length - 1 else 3])
        if i % 2 == 0:
            cv.put(xx - 1, yy, ramp[3])
        else:
            cv.put(xx + 1, yy, ramp[1])


def plume(cv, x, y, ramp, length=6, lean=1):
    """A soft plume: a long tuft of pale floss, broad in its middle, lit along its left, shaded down its right."""
    for i in range(length):
        t = i / (length - 1)
        w = 1 if t < 0.15 or t > 0.85 else 2 if t < 0.35 or t > 0.65 else 3
        xx = x + int(round(lean * t * 2))
        yy = y - i
        for j in range(w):
            k = 3 if j == 0 else 2 if j == 1 else 1
            if t > 0.8:
                k += 1
            cv.put(xx - w // 2 + j, yy, ramp[min(len(ramp) - 1, k)])


def foxtail(cv, x, y, ramp, length=5, lean=1):
    """A foxtail: a fuzzy cylinder of bristles, two wide, a bristle standing off it here and there."""
    for i in range(length):
        xx = x + (lean * i) // length
        yy = y - i
        cv.put(xx, yy, ramp[3])
        cv.put(xx + 1, yy, ramp[1] if i < length - 1 else ramp[2])
        if i % 2 == 1:
            cv.put(xx - 1, yy, ramp[4])
        if i % 3 == 2:
            cv.put(xx + 2, yy - 1, ramp[2])
    cv.put(x + lean, y - length, ramp[4])


def oat(cv, x, y, ramp, drops=3):
    """Wild oats: spikelets hanging off a nodding stalk."""
    for k in range(drops):
        sx, sy = x + (1 if k % 2 else -1) * (1 + k // 2), y + 1 + k
        cv.put(sx, sy, ramp[3])
        cv.put(sx, sy + 1, ramp[2])
        cv.put(sx + (1 if k % 2 else -1), sy + 2, ramp[1])


def floret(cv, x, y, petal, heart):
    cv.put(x, y, heart)
    cv.put(x - 1, y, petal)
    cv.put(x, y - 1, petal)
    cv.put(x + 1, y, petal)


# ------------------------------------------------------------------------------------------------------------ the twenty

def tufts():
    out = []

    def make(name, fn):
        t = Thing(name)
        fn(t.obj, 300 + len(out) * 17 + VARIANT * 1001)
        out.append(f.settle(t, 700 + len(out) * 11 + VARIANT * 1001, dirt=0.1, pebbles=0, front=0.45, sides=0, specks=0,
                            ground_only=True))

    # deeper and cooler than the meadow's ground at their roots, a clear yellow-green at their tips, so a tuft stands off
    # the grass it grows in (as the flowers' stalks do)
    meadow = green(122, 0.62, 0.13, 0.60, lean=26)
    cool = green(150, 0.52, 0.13, 0.60)
    straw = hramp(42, 0.55, 0.30, 0.88, n=6)
    cream = hramp(44, 0.35, 0.50, 0.95, n=6)
    tan = hramp(32, 0.45, 0.30, 0.78, n=6)
    rust = hramp(18, 0.6, 0.25, 0.65, n=6)

    # 1 Meadow tuft: a plain fan of fine blades, the classic.
    make("meadow-tuft", lambda cv, s: fan(cv, s, 9, 11, 3.5, meadow, droop=0.12))
    # 2 Short dense tuft: many blades, low and full.
    make("short-dense", lambda cv, s: fan(cv, s, 13, 7, 3.0, meadow, droop=0.05, base_w=7))
    # 3 Tall and sparse: few long blades, gaps between.
    make("tall-sparse", lambda cv, s: fan(cv, s, 6, 15, 4.5, meadow, droop=0.18, base_w=6))
    # 4 Fountain grass: long blades arching out and down on both sides.
    make("fountain", lambda cv, s: fan(cv, s, 11, 12, 5.0, cool, droop=0.55, base_w=4))
    # 5 Windswept: every blade combed to the right.
    make("windswept", lambda cv, s: fan(cv, s, 10, 10, 2.0, meadow, droop=0.2, lean_all=4.5))

    # 6 Seed heads: a tuft with three stalks carrying heads of grain.
    def seeded(cv, s):
        tips = fan(cv, s, 8, 9, 3.0, meadow, droop=0.1)
        for dx, tall in ((-2, 14), (1, 16), (3, 13)):
            x = CX + dx
            for i in range(tall):
                cv.put(x + (i * dx) // (tall * 3), FOOT - i, meadow[2 if i < tall // 2 else 3])
            seedhead(cv, x + dx // 3, FOOT - tall, straw, length=4)
    make("seed-heads", seeded)

    # 7 Pampas plumes: a broad tuft with soft cream plumes standing over it.
    def pampas(cv, s):
        fan(cv, s, 11, 9, 4.0, cool, droop=0.3)
        for dx, tall, lean in ((-2, 13, -1), (1, 15, 0), (3, 12, 1)):
            x = CX + dx
            for i in range(tall - 5):
                cv.put(x + (lean * i) // tall, FOOT - i, cool[3])
            plume(cv, x + lean // 2, FOOT - tall + 5, cream, length=7, lean=lean)
    make("pampas", pampas)

    # 8 Foxtails: fuzzy green-gold tails nodding over the blades.
    def foxtails(cv, s):
        fan(cv, s, 9, 8, 3.0, meadow, droop=0.1)
        gold = hramp(70, 0.55, 0.35, 0.85, n=6)
        for dx, tall in ((-3, 12), (0, 14), (3, 11)):
            x = CX + dx
            for i in range(tall - 4):
                cv.put(x, FOOT - i, meadow[3])
            foxtail(cv, x, FOOT - tall + 4, gold, length=5, lean=1 if dx >= 0 else -1)
    make("foxtails", foxtails)

    # 9 Wild oats: slender stalks nodding with hanging spikelets.
    def oats(cv, s):
        fan(cv, s, 8, 8, 3.0, meadow, droop=0.15)
        for dx, tall in ((-2, 14), (2, 15)):
            x = CX + dx
            for i in range(tall):
                cv.put(x + (i * 3) // tall, FOOT - i, meadow[3 if i > tall // 2 else 2])
            cv.put(x + 3, FOOT - tall, straw[3])
            oat(cv, x + 3, FOOT - tall, straw, drops=4)
    make("wild-oats", oats)

    # 10 Golden dry grass: the same fan gone to straw.
    make("golden-dry", lambda cv, s: fan(cv, s, 10, 11, 3.5, straw, droop=0.25))
    # 11 Sun-tipped: green blades turning gold toward their tips.
    make("sun-tipped", lambda cv, s: fan(cv, s, 10, 11, 3.5, meadow, droop=0.15, top_ramp=hramp(46, 0.75, 0.30, 0.74, n=6)))
    # 12 Blue fescue: a round cushion of fine blue-green blades.
    make("blue-fescue", lambda cv, s: fan(cv, s, 15, 8, 4.0, hramp(170, 0.35, 0.22, 0.80, n=6), droop=0.3, base_w=3))
    # 13 Red-tipped: green blades flushed with rust at the tips.
    make("red-tipped", lambda cv, s: fan(cv, s, 10, 11, 3.5, meadow, droop=0.15, top_ramp=rust))
    # 14 Purple fountain: burgundy blades arching, plumes of rose.
    def purple(cv, s):
        wine = hramp(340, 0.45, 0.18, 0.62, n=6)
        fan(cv, s, 10, 11, 4.5, wine, droop=0.45, base_w=4)
        rose = hramp(345, 0.4, 0.45, 0.85, n=6)
        plume(cv, CX + 1, FOOT - 9, rose, length=6, lean=1)
    make("purple-fountain", purple)

    # 15 Sedge: broad stiff blades with brown seed spikes.
    def sedge(cv, s):
        fan(cv, s, 7, 11, 3.0, cool, wide=2, droop=0.08, base_w=6)
        for dx, tall in ((-1, 14), (2, 13)):
            x = CX + dx
            for i in range(tall - 3):
                cv.put(x, FOOT - i, cool[3])
            for i in range(3):
                cv.put(x, FOOT - tall + 3 - i, tan[2 + (i == 2)])
                cv.put(x + 1, FOOT - tall + 3 - i, tan[1])
    make("sedge", sedge)

    # 16 Rush: round dark stems standing straight, brown tips.
    def rush(cv, s):
        dark = green(150, 0.5, 0.15, 0.6)
        for k in range(8):
            x = CX - 4 + k + (1 if h(s, k, 9) < 0.3 else 0)
            tall = 9 + int(h(s, k, 10) * 6)
            layer = k % 3
            for i in range(tall):
                t = i / tall
                cv.put(x, FOOT - i, dark[min(5, layer + (1 if t > 0.5 else 0) + (1 if k % 2 == 0 else 0))])
            cv.put(x, FOOT - tall, tan[3])
            cv.put(x, FOOT - tall + 1, tan[2])
    make("rush", rush)

    # 17 Flowering grass: fine blades with tiny white florets among them.
    def flowering(cv, s):
        tips = fan(cv, s, 9, 10, 3.5, meadow, droop=0.12)
        white, heart = hexc("#f2f0e6"), hexc("#f0c94a")
        for (x, y), layer, k in tips[1::3]:
            floret(cv, x, y, white, heart)
    make("flowering", flowering)

    # 18 Lit edges: broad blades, each lit along its left edge as glass is.
    make("broad-blades", lambda cv, s: fan(cv, s, 7, 12, 3.5, meadow, wide=2, droop=0.12, base_w=6))
    # 19 Wheat: stiff stalks with fat golden ears.
    def wheat(cv, s):
        fan(cv, s, 7, 8, 2.5, meadow, droop=0.08)
        ear = hramp(40, 0.65, 0.32, 0.82, n=6)
        for dx, tall, lean in ((-3, 12, -1), (0, 15, 0), (3, 13, 1)):
            x = CX + dx
            for i in range(tall - 5):
                cv.put(x + (lean * i) // tall, FOOT - i, ear[2] if i > 2 else meadow[2])
            # its ear: grains in pairs, lit left, shaded right, an awn at its tip
            ex, ey = x + lean, FOOT - tall + 5
            for i in range(5):
                cv.put(ex, ey - i, ear[3 if i % 2 else 4])
                cv.put(ex + 1, ey - i, ear[2 if i % 2 else 1])
            cv.put(ex, ey - 5, ear[4])
            cv.put(ex - 1 + lean, ey - 6, ear[3])

    make("wheat", wheat)
    # 20 Two-tone: a tuft of green blades among cream-striped ones.
    def two_tone(cv, s):
        fan(cv, s, 7, 11, 3.5, meadow, droop=0.15)
        fan(cv, s + 5, 5, 10, 4.0, hramp(95, 0.35, 0.36, 0.86, n=6), droop=0.25, base_w=4)
    make("variegated", two_tone)
    return out


# ------------------------------------------------------------------------------------------------------------ showing

def patches(things_by_way, folder, name):
    """Each tuft as a patch of three at game size, on grass, in four rows of five: each blade of a patch drawn a way of its
    own, as the game's would be. Numbered."""
    cols, cw, ch = 5, 3 * f.TILE + 8, 2 * f.TILE + 12
    n = len(things_by_way[0])
    rows = (n + cols - 1) // cols
    img = f.grassed(cols * cw, rows * ch)
    spots = [(0, 1), (1, 1), (2, 0)]
    for i in range(n):
        ox0, oy0 = (i % cols) * cw + 4, (i // cols) * ch + 4
        for j, (tx, ty) in enumerate(sorted(spots, key=lambda p: p[1])):
            t = things_by_way[j % len(things_by_way)][i]
            f.lay(img, t, ox0 + tx * f.TILE - f.TILE_X, oy0 + ty * f.TILE - f.TILE_Y + 8, None)
    path = os.path.join(folder, f"{name}.png")
    f.save(img, 5, path)
    from PIL import Image, ImageDraw, ImageFont
    im = Image.open(path)
    draw = ImageDraw.Draw(im)
    try:
        font = ImageFont.load_default(size=18)
    except TypeError:
        font = ImageFont.load_default()
    for i, t in enumerate(things_by_way[0]):
        x, y = (i % cols) * cw * 5 + 6, (i // cols) * ch * 5 + 4
        draw.text((x + 2, y + 2), f"{i + 1} {t.name}", fill=(10, 30, 14), font=font)
        draw.text((x, y), f"{i + 1} {t.name}", fill=(250, 248, 236), font=font)
    im.save(path)


# ------------------------------------------------------------------------------------------------------------ round 2
# The owner's five (19 December 2026, 15:49: "I like 20 (around ponds/water) and 1 and 2 elsewhere - and where it makes
# sense 12 and 13 - make them all blend better into the grass though! … even better and cleaner with the grass below!").
# A blade grows out of the meadow's own grass: its root is the ground's own tones, and its colour comes in only toward its
# tip; each row a single pixel, stepping at most one aside, so a blade is a clean line; nothing laid at its foot.

G = list(f.GROUND) + [hexc("#a8d866")]  # the meadow's ground, dark to light, and a lit tip


def clean_blade(cv, x0, y0, tall, lean, bend, layer, high=None, split=0.6):
    """A blade a pixel a row from its root up: the ground's greens below `split` of its height, `high` above if given."""
    x_prev = None
    for i in range(int(round(tall)) + 1):
        t = i / max(1, tall)
        x = int(round(x0 + lean * t + bend * t * t))
        if x_prev is not None and abs(x - x_prev) > 1:
            x = x_prev + (1 if x > x_prev else -1)
        x_prev = x
        toward = (lean + bend) < -0.5
        # by layer, from root to tip: the blades behind dip into the tuft's shaded core (the ground's darkest green) half
        # way up, those between rise from the ground's own green to a lighter one, those in front are lit, and only they
        # touch the lightest at their very tips; a blade leaning toward the light a step lighter, but for those behind
        if layer == 0:
            k = 1 if t < 0.25 else 0 if t < 0.6 else 1
        elif layer == 1:
            k = 2 if t < 0.6 else 3
        else:
            k = 2 if t < 0.25 else 3 if t < 0.7 else 4
            if t > 0.92:
                k = 5
        if toward and layer > 0 and 0.25 <= t <= 0.92:
            k += 1
        ramp = high if (high is not None and t >= split) else G
        cv.put(x, y0 - i, ramp[max(0, min(len(ramp) - 1, k))])
    return x_prev, y0 - int(round(tall))


def clean_fan(cv, seed, count, tall, spread, droop, high=None, split=0.6, base_w=5, picks=None):
    blades = []
    for k in range(count):
        u = (k / max(1, count - 1)) * 2 - 1 if count > 1 else 0
        u += (h(seed, k, 1) - 0.5) * 0.3
        x0 = CX + u * base_w / 2
        t = tall * (1 - 0.4 * abs(u) ** 1.5) * (0.8 + 0.32 * h(seed, k, 3))
        lean = u * spread
        bend = u * droop * t + (h(seed, k, 4) - 0.5)
        layer = 0 if h(seed, k, 5) < 0.34 else 1 if h(seed, k, 5) < 0.67 else 2
        blades.append((layer, x0, t, lean, bend, k))
    for layer, x0, t, lean, bend, k in sorted(blades):
        mine = high if (picks is None or picks(k)) else None
        clean_blade(cv, x0, FOOT, t, lean, bend, layer, high=mine, split=split)


def stalk(cv, x0, tall, lean, top=None, split=0.55):
    """A stalk a pixel a row from the foot: the ground's own greens low down, `top` above `split` if given, lit a step."""
    x_prev = None
    for i in range(tall + 1):
        t = i / max(1, tall)
        x = int(round(x0 + lean * t * t))
        if x_prev is not None and abs(x - x_prev) > 1:
            x = x_prev + (1 if x > x_prev else -1)
        x_prev = x
        ramp = top if (top is not None and t >= split) else G
        cv.put(x, FOOT - i, ramp[2 if t < 0.3 else 3])
    return x_prev, FOOT - tall


def refined():
    """The owner's five (as they circled them, 15:51): short-dense, seed-heads, pampas, foxtails and sedge, each grown out
    of the meadow's own green, its blades clean lines, its heads kept."""
    out = []

    def make(name, fn):
        t = Thing(name)
        fn(t.obj, 300 + len(out) * 17 + VARIANT * 1001)
        t.body = t.obj.on.copy()
        t.cast_reach = 3  # grass is seen through: only its lowest pixels cast, a soft shade at its foot
        out.append(t)

    straw = hramp(42, 0.55, 0.32, 0.86, n=6)
    cream = hramp(44, 0.32, 0.52, 0.94, n=6)
    gold = hramp(68, 0.50, 0.36, 0.84, n=6)
    tan = hramp(30, 0.45, 0.30, 0.74, n=6)
    teal = hramp(150, 0.42, 0.26, 0.70, n=6)

    make("short-dense", lambda cv, s: clean_fan(cv, s, 12, 7, 3.2, 0.06, base_w=7))

    def seeded(cv, s):
        clean_fan(cv, s, 8, 8, 3.0, 0.1)
        for dx, tall, lean in ((-2, 13, -1), (1, 15, 1), (3, 12, 2)):
            x, y = stalk(cv, CX + dx, tall, lean)
            seedhead(cv, x, y, straw, length=4)
    make("seed-heads", seeded)

    def pampas(cv, s):
        clean_fan(cv, s, 10, 9, 4.0, 0.3, high=teal, split=0.4)
        for dx, tall, lean in ((-2, 9, -1), (1, 10, 0), (3, 8, 1)):
            x, y = stalk(cv, CX + dx, tall, lean)
            plume(cv, x, y, cream, length=7, lean=lean)
    make("pampas", pampas)

    def foxtails(cv, s):
        clean_fan(cv, s, 8, 8, 3.0, 0.1)
        for dx, tall, lean in ((-3, 9, -1), (0, 10, 0), (3, 8, 1)):
            x, y = stalk(cv, CX + dx, tall, lean)
            foxtail(cv, x, y, gold, length=5, lean=lean)
    make("foxtails", foxtails)

    def sedge(cv, s):
        clean_fan(cv, s, 9, 11, 3.0, 0.08, high=teal, split=0.35, base_w=6)
        for dx, tall in ((-1, 11), (2, 10)):
            x, y = stalk(cv, CX + dx, tall, 0, top=teal, split=0.35)
            for i in range(3):
                cv.put(x, y - i, tan[2 + (1 if i == 2 else 0)])
                cv.put(x + 1, y - i, tan[1])
    make("sedge", sedge)
    return out


def framed(img, cols, cw, ch, scale, path, labels):
    """Saves a sheet with a dark frame round every cell and each cell's label at its top, inside its frame."""
    f.save(img, scale, path)
    from PIL import Image, ImageDraw, ImageFont
    im = Image.open(path)
    draw = ImageDraw.Draw(im)
    try:
        font = ImageFont.load_default(size=18)
    except TypeError:
        font = ImageFont.load_default()
    for i, label in enumerate(labels):
        x0, y0 = (i % cols) * cw * scale, (i // cols) * ch * scale
        draw.rectangle([x0, y0, x0 + cw * scale - 1, y0 + ch * scale - 1], outline=(18, 40, 20), width=3)
        draw.text((x0 + 8, y0 + 6), label, fill=(10, 30, 14), font=font)
        draw.text((x0 + 6, y0 + 4), label, fill=(250, 248, 236), font=font)
    im.save(path)


def round2(folder):
    """The owner's five as they circled them: before and after, close; and the new ones in patches of three at game size,
    each in a frame of its own."""
    global VARIANT
    VARIANT = 0
    before = {t.name: t for t in tufts()}
    names = ["short-dense", "seed-heads", "pampas", "foxtails", "sedge"]
    numbers = {"short-dense": 2, "seed-heads": 6, "pampas": 7, "foxtails": 8, "sedge": 15}
    ways = []
    for v in range(3):
        VARIANT = v
        ways.append(refined())
    VARIANT = 0
    after = ways[0]
    # close: before in the top row, after below, each in its frame (28 by 34 art pixels a cell)
    cw, ch = 28, 34
    img = f.grassed(5 * cw, 2 * ch)
    for row, things in enumerate(([before[n] for n in names], after)):
        for i, t in enumerate(things):
            sub = f.grassed(f.CW, f.CH)
            f.lay(sub, t, 0, 0, None)
            img[row * ch:(row + 1) * ch, i * cw:(i + 1) * cw] = sub[14:14 + ch, 10:10 + cw]
    labels = [f"{numbers[n]} {n} before" for n in names] + [f"{numbers[n]} {n} new" for n in names]
    framed(img, 5, cw, ch, 8, os.path.join(folder, "grass-round2-close.png"), labels)
    # patches of three at game size, a cell each
    cw, ch = 3 * f.TILE + 8, 2 * f.TILE + 20
    img = f.grassed(5 * cw, ch)
    spots = [(0, 1), (1, 1), (2, 0)]
    for i in range(5):
        for j, (tx, ty) in enumerate(sorted(spots, key=lambda p: p[1])):
            t = ways[j % 3][i]
            f.lay(img, t, i * cw + 4 + tx * f.TILE - f.TILE_X, 12 + ty * f.TILE - f.TILE_Y + 8, None)
    framed(img, 5, cw, ch, 5, os.path.join(folder, "grass-round2-meadow.png"), [f"{numbers[n]} {n}" for n in names])


def plain_name(t):
    return t.name


def main(folder):
    global VARIANT
    os.makedirs(folder, exist_ok=True)
    ways = []
    for v in range(3):
        VARIANT = v
        ways.append(tufts())
    VARIANT = 0
    things = ways[0]
    for i, t in enumerate(things):
        t.number = i + 1
    fl.zoom(things, folder, "grass-close")
    patches(ways, folder, "grass-meadow")
    round2(folder)
    print(f"look_tallgrass: {len(things)} tufts, and the owner's five again")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "tallgrass"))
