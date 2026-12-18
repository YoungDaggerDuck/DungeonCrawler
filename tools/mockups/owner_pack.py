#!/usr/bin/env python3
"""The side-by-side pictures of milestone 17's owner page (docs/work/m17-meadow-art/owner.md), set together from what the
tests and the art lab paint. Nothing here is painted: every picture of ours comes from the game's own painters.

    tools/check.sh && tools/artlab.sh                 # first: the shots and the lab's sheets
    python3 -I tools/mockups/owner_pack.py            # writes docs/shots/meadow/ and docs/shots/places/critters.png

It writes, each with a line of words over each picture:
    docs/shots/meadow/beside-first.png         a screen of our meadow beside the owner's first picture (the overall look)
    docs/shots/meadow/beside-second.png        the same screen beside their second picture (the colouring and the pond)
    docs/shots/meadow/light-beside-study.png   our meadow's north rim, its shafts and pools, beside the study of light
    docs/shots/meadow/creature-beside.png      the owner's little creature beside ours, from the side and from in front
    docs/shots/meadow/meadow-pool.png          a meadow's pool beside the owner's pond
    docs/shots/meadow/critters.png             every critter in every facing and frame, a row a kind
    docs/shots/places/critters.png             the same

The screens are found on the lab's sheets by their size, the critters on the tests' strip by its gaps, so the script
reads no position written down. Needs Python 3, Pillow and NumPy.
"""
import os
import sys

import numpy
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PAPER = (38, 34, 52)
INK = (236, 226, 200)
FONT = ImageFont.truetype(os.path.join(ROOT, "assets", "fonts", "Tiny5.ttf"), 16)


def path(*parts):
    return os.path.join(ROOT, *parts)


def panels(image, least_wide, least_high):
    """The rectangles of a sheet that are pictures: blocks of anything but paper at least so wide and so high."""
    a = numpy.asarray(image.convert("RGB")).astype(int)
    solid = numpy.abs(a - a[0, 0]).sum(axis=2) > 0
    high, wide = solid.shape
    taken = numpy.zeros_like(solid)
    found = []
    for y in range(high):
        row, x = solid[y], 0
        while x < wide:
            if row[x] and not taken[y, x]:
                end = x
                while end < wide and row[end]:
                    end += 1
                if end - x >= least_wide:
                    foot = y
                    while foot < high and solid[foot, x:end].mean() > 0.98:
                        foot += 1
                    if foot - y >= least_high:
                        found.append((x, y, end - x, foot - y))
                        taken[y:foot, x:end] = True
                x = end
            else:
                x += 1
    return found


def screens(sheet_path, least_wide=900, least_high=500):
    sheet = Image.open(sheet_path).convert("RGB")
    return [sheet.crop((x, y, x + w, y + h)) for (x, y, w, h) in panels(sheet, least_wide, least_high)]


def labelled(pictures, words, gap=16):
    """Pictures side by side on paper, a line of words over each."""
    line = 28
    wide = sum(p.width for p in pictures) + gap * (len(pictures) + 1)
    high = max(p.height for p in pictures) + line + 2 * gap
    out = Image.new("RGB", (wide, high), PAPER)
    draw = ImageDraw.Draw(out)
    x = gap
    for picture, said in zip(pictures, words):
        draw.text((x, gap), said, font=FONT, fill=INK)
        out.paste(picture, (x, gap + line))
        x += picture.width + gap
    return out


def enlarged(picture, times):
    return picture.resize((picture.width * times, picture.height * times), Image.NEAREST)


def critter_tiles():
    """The tests' strip of critters: a tile each, between gaps of paper."""
    strip = Image.open(path("build", "shots", "places", "critters.png")).convert("RGB")
    px = strip.load()
    paper = px[0, 0]
    tiles, x = [], 0
    while x < strip.width:
        if px[x, strip.height // 2] != paper:
            end = x
            while end < strip.width and px[end, strip.height // 2] != paper:
                end += 1
            tiles.append(strip.crop((x, 0, end, strip.height)))
            x = end
        else:
            x += 1
    return tiles


# The critters in the order the tests draw them (Creatures.All's critters), and how many tiles each has: three facings
# (front, side, back) of each frame.
KINDS = [("motewing", 2), ("mudhop", 1), ("fawn", 3), ("fox", 3), ("rabbit", 2), ("white rabbit", 2), ("bluebird", 4),
         ("butterfly", 2), ("leaf creature", 3)]


def main():
    out = path("docs", "shots", "meadow")
    os.makedirs(out, exist_ok=True)
    ours, second, first = screens(path("build", "artlab", "meadow.png"))[:3]
    labelled([ours, first], ["ours: a screen of the meadow, as the game lights it", "yours: your first picture, at the game's size"]).save(os.path.join(out, "beside-first.png"))
    labelled([ours, second], ["ours: the same screen", "yours: your second picture (its colouring, its pond)"]).save(os.path.join(out, "beside-second.png"))

    light = screens(path("build", "artlab", "light.png"))
    labelled([light[0], light[3]], ["ours: a meadow's north rim, gold shafts into warm pools, the shade green", "the study you sent (another game's: for study only)"]).save(os.path.join(out, "light-beside-study.png"))

    tiles = critter_tiles()
    expected = sum(3 * frames for _, frames in KINDS)
    if len(tiles) != expected:
        sys.exit(f"owner_pack: the critters' strip has {len(tiles)} tiles, not {expected}: has a critter been added?")
    rows, at = [], 0
    for name, frames in KINDS:
        rows.append((name, tiles[at:at + 3 * frames]))
        at += 3 * frames
    size = tiles[0].width // 2
    grid = Image.new("RGB", (16 + 12 * (size + 8), 16 + len(rows) * (size + 36)), PAPER)
    draw = ImageDraw.Draw(grid)
    for r, (name, row) in enumerate(rows):
        y = 16 + r * (size + 36)
        draw.text((16, y), name, font=FONT, fill=INK)
        for i, tile in enumerate(row):
            grid.paste(tile.resize((size, size), Image.NEAREST), (16 + i * (size + 8), y + 24))
    grid.save(os.path.join(out, "critters.png"))
    grid.save(path("docs", "shots", "places", "critters.png"))

    leaf = dict(rows)["leaf creature"]
    creature = Image.open(path("docs", "work", "m17-meadow-art", "owner-art", "creature.jpg")).convert("RGB")
    creature = creature.resize((leaf[0].width * 3 // 2, leaf[0].height * 3 // 2), Image.LANCZOS)
    labelled([creature, enlarged(leaf[3], 1), enlarged(leaf[0], 1), enlarged(leaf[4], 1)],
             ["yours", "ours, from the side", "from in front", "walking"]).save(os.path.join(out, "creature-beside.png"))
    # The pool: ours, found on our screen by its teal, beside the owner's pond in their second picture (its window
    # written down once here, in the picture's own art pixels: the whole picture is the lab's part, halved).
    a = numpy.asarray(ours).astype(int)
    r, g, b = a[:, :, 0], a[:, :, 1], a[:, :, 2]
    teal = (b >= g - 6) & (b <= g + 24) & (r < 80) & (g > 70)
    rows, cols = numpy.where(teal.sum(axis=1) > 60)[0], numpy.where(teal.sum(axis=0) > 30)[0]
    pool = ours.crop((max(0, cols.min() - 40), max(0, rows.min() - 40), min(ours.width, cols.max() + 40), min(ours.height, rows.max() + 40)))
    whole = Image.open(path("docs", "art", "references", "parts", "owner-whole-colour.png")).convert("RGB")
    pond = enlarged(whole.crop((350, 50, 520, 125)), 2)
    labelled([pool, pond], ["ours: a meadow's pool", "yours: the pond of your second picture"]).save(os.path.join(out, "meadow-pool.png"))
    print("owner_pack: wrote beside-first, beside-second, light-beside-study, critters, creature-beside and meadow-pool in docs/shots/meadow")


if __name__ == "__main__":
    main()
