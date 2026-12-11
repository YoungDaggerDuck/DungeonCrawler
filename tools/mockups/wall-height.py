#!/usr/bin/env python3
"""The mock-up that settles the wall height WallH (engine guide section 5.1), drawn before any art.

    python3 tools/mockups/wall-height.py docs/shots/m3/wall-height-mockup.png

Flat colours only: floor, wall tops, wall faces and plain figures, for several wall heights side by side.
A wall hides WallH art pixels of the floor north of it, so the thing to look at is the corridor one tile
wide that runs east to west (the lowest one), and the figures standing in it.

A body is a box 8 pixels deep centred on the feet, so in a corridor the feet are between 4 and 12 pixels
south of the corridor's north edge. The figures stand:
    A  pressed against the wall south of them (as hidden as a figure in a room can be)
    B  pressed against the wall north of them (in front of its face)
    C  in the middle of the corridor that runs north to south
    D  in the middle of the corridor that runs east to west
    E  pressed against the south wall of that corridor (as hidden as a figure can ever be)
The decision it led to is docs/decisions/0008-wall-height.md.
"""
import sys
from PIL import Image, ImageDraw

TS = 16
MAP = [
    "##########",
    "#........#",
    "#.....A..#",
    "####.#####",
    "#.B.C....#",
    "##########",
    "#..D..E..#",
    "##########",
]
FLOOR, FLOOR_DARK = (122, 84, 58), (104, 70, 50)
TOP, TOP_EDGE, FACE, FACE_DARK = (92, 86, 110), (112, 108, 128), (58, 52, 76), (44, 38, 60)
SKIN, CLOTH, HAIR, INK = (232, 190, 150), (70, 130, 190), (90, 56, 36), (26, 19, 32)
FEET = {"A": 12, "B": 4, "C": 8, "D": 8, "E": 12}  # how far south of the tile's north edge the feet are


def figure(draw, cx, feet):
    """A plain figure 12 wide and 21 tall, its feet at (cx, feet)."""
    draw.rectangle([cx - 4, feet - 9, cx + 3, feet - 1], fill=CLOTH)        # body and legs
    draw.rectangle([cx - 4, feet - 2, cx - 1, feet - 1], fill=INK)          # boots
    draw.rectangle([cx + 1, feet - 2, cx + 3, feet - 1], fill=INK)
    draw.rectangle([cx - 5, feet - 19, cx + 4, feet - 10], fill=SKIN)       # head
    draw.rectangle([cx - 5, feet - 21, cx + 4, feet - 17], fill=HAIR)       # hair


def scene(wall_h):
    w, h = len(MAP[0]) * TS, len(MAP) * TS
    image = Image.new("RGB", (w, h + 16), INK)
    draw = ImageDraw.Draw(image)
    oy = 16  # room above the top row for the northmost wall tops
    for ty, row in enumerate(MAP):
        for tx, letter in enumerate(row):
            if letter != "#":
                colour = FLOOR if (tx + ty) % 2 == 0 else FLOOR_DARK
                draw.rectangle([tx * TS, oy + ty * TS, tx * TS + TS - 1, oy + ty * TS + TS - 1], fill=colour)
    # Everything that stands, from north to south: what a depth buffer would give.
    for ty, row in enumerate(MAP):
        for tx, letter in enumerate(row):
            if letter == "#":
                x0, base = tx * TS, oy + (ty + 1) * TS
                draw.rectangle([x0, base - wall_h - TS, x0 + TS - 1, base - wall_h - 1], fill=TOP)
                draw.line([x0, base - wall_h - 1, x0 + TS - 1, base - wall_h - 1], fill=TOP_EDGE)
                south_is_wall = ty + 1 < len(MAP) and MAP[ty + 1][tx] == "#"
                if not south_is_wall:
                    draw.rectangle([x0, base - wall_h, x0 + TS - 1, base - 1], fill=FACE)
                    draw.line([x0, base - 1, x0 + TS - 1, base - 1], fill=FACE_DARK)
        for tx, letter in enumerate(row):
            if letter in FEET:
                figure(draw, tx * TS + TS // 2, oy + ty * TS + FEET[letter])
    return image


def main(out):
    heights = [8, 10, 12, 14, 16]
    scale = 3
    scenes = [scene(h) for h in heights]
    gap = 12
    sw, sh = scenes[0].size
    sheet = Image.new("RGB", (len(scenes) * (sw * scale + gap) + gap, sh * scale + gap * 2 + 14), (42, 36, 56))
    draw = ImageDraw.Draw(sheet)
    for i, (image, wall_h) in enumerate(zip(scenes, heights)):
        x = gap + i * (sw * scale + gap)
        draw.text((x, 3), f"WallH = {wall_h}", fill=(246, 238, 220))
        sheet.paste(image.resize((sw * scale, sh * scale), Image.NEAREST), (x, gap + 10))
    sheet.save(out)


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "wall-height-mockup.png")
