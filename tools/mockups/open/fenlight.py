# The fen light of Reedmere (milestone 31), by hand, pixel for pixel: a flame with nobody's candle under it, pale within and green at its edge, and two dark eyes in it. Its tip sways and now and then lets a spark go; nothing of it is solid.
#
#   python3 -W ignore tools/mockups/open/fenlight.py out.png

import math
import sys

TONES = {"a": (30, 104, 102), "b": (44, 150, 132), "c": (88, 202, 160), "d": (152, 238, 188), "e": (212, 255, 222), "f": (250, 255, 244), "k": (16, 52, 58)}
FLAME = (
    "........b......",
    ".......bc......",
    ".......cb......",
    "......bcc......",
    "..b...bcdc.....",
    "..b..bcddc..b..",
    "..cb.bcddcb.b..",
    "..bcbcdddccbc..",
    "..bccdddedccb..",
    ".bccdddeeddccb.",
    ".bcdddeeeeddcb.",
    "bccddeeffeeddcb",
    "bcddekeffekedcb",
    "bcddekeffekedcb",
    "bccddeeffeeddcb",
    ".bccddeeeeddcb.",
    ".abccdddddccba.",
    "..abbccccccba..",
    "...aabbbbbaa...",
)


def picture(step=0.0):
    """{(row, column): colour}, its middle at the column 0 and its foot at the row 0; all of it shines."""
    out = {}; n = len(FLAME)
    for y, line in enumerate(FLAME):
        high = (n - 1 - y) / (n - 1); dx = round(2.0 * high ** 1.6 * math.sin(2 * math.pi * (step - .55 * high)))
        for x, ch in enumerate(line):
            if ch != ".": out[(y - n + 1, x - 7 + dx)] = TONES[ch]
    f = step % 1; r = int(-n - 1 - 7 * f); c = round(2.2 * math.sin(2 * math.pi * (step - .7)))
    if f < .8: out[(r, c)] = TONES["d" if f < .4 else "b"]
    out[(3 if f < .5 else 4, -2)] = TONES["b"]; out[(2, 3)] = TONES["a"]
    return out, dict(out)


if __name__ == "__main__":
    from PIL import Image
    im = Image.new("RGB", (4 * 26, 38), (62, 56, 46))
    for k in range(4):
        for (r, c), q in picture(k / 4)[0].items(): im.putpixel((13 + k * 26 + c, 30 + r), q)
    im.resize((im.width * 10, im.height * 10), 0).save(sys.argv[1])
