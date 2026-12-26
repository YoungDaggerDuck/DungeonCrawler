#!/usr/bin/env python3
"""Cuts the measured parts out of the reference pictures and reduces them to art pixels.

    python3 -I tools/artlab/prepare_references.py            # writes docs/art/references/parts/*.png
    python3 -I tools/artlab/prepare_references.py --check    # fails if a written part is out of date

The reference pictures (docs/art/references) come as WebP, JPEG, GIF and PNG, at whatever size they were
saved. The art lab (tools/ArtLab) is C# and reads only PNG, and it measures art pixel by art pixel. So this
script does the one job that needs an image library: it reads docs/art/references/parts.json, cuts each part
out, and writes it as a PNG in which one pixel is one art pixel. The parts are committed, so nothing else
needs Python or Pillow, and the lab measures the references and our own art with the same code.

A part of the owner's own pictures (the group 'owner', decision 0077) may have a mask: its thing's outline, a polygon
drawn by hand in parts.json in the part's art pixels. It is cut as parts/<name>.mask.png, white inside and empty
outside, so that the lab can compare our thing's shape with the owner's.

The script also writes parts/cut.json, which records the SHA-256 of the parts.json the parts were cut from. A test
compares it with the file as it is, so that a part moved in parts.json and not cut again is seen at once, with no
Python needed by the tests.

Needs Python 3 and Pillow. Run it again only when parts.json or a reference picture changes.
"""

import hashlib
import json
import os
import sys
from collections import Counter

from PIL import Image, ImageDraw

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
REFERENCES = os.path.join(ROOT, "docs", "art", "references")


def reduce_exact(picture, scale, keys):
    """One art pixel from each scale x scale block: the colour most of the block has."""
    wide, high = picture.width // scale, picture.height // scale
    source = picture.load()
    out = Image.new("RGBA", (wide, high))
    pixels = out.load()
    for y in range(high):
        for x in range(wide):
            block = Counter(source[x * scale + i, y * scale + j][:3] for j in range(scale) for i in range(scale))
            (colour, count), = block.most_common(1)
            if count < scale * scale // 2:  # a lossy picture: no one colour fills the block, so take the middle one
                channels = list(zip(*block.elements()))
                colour = tuple(sorted(c)[len(c) // 2] for c in channels)
            is_key = any(sum(abs(a - b) for a, b in zip(colour, key)) <= 24 for key in keys)
            pixels[x, y] = (0, 0, 0, 0) if is_key else colour + (255,)
    return out


def reduce_averaged(picture, wide, high):
    """Art pixels by averaging: for pictures whose art pixels do not sit on whole pixels of the file."""
    return picture.resize((wide, high), Image.BOX).convert("RGBA")


def make(part):
    picture = Image.open(os.path.join(REFERENCES, part["picture"]))
    picture.seek(0)
    picture = picture.convert("RGB")
    if "box" in part:
        x, y, w, h = part["box"]
        picture = picture.crop((x, y, x + w, y + h))
    if part.get("exact"):
        return reduce_exact(picture, int(part["scale"]), part.get("keys", []))
    if "width" in part:
        wide = part["width"]
        return reduce_averaged(picture, wide, round(picture.height * wide / picture.width))
    scale = part["scale"]
    return reduce_averaged(picture, round(picture.width / scale), round(picture.height / scale))


def make_mask(part, size):
    """The thing's outline as a picture the size of its part: white inside the polygon, empty outside."""
    mask = Image.new("RGBA", size, (0, 0, 0, 0))
    ImageDraw.Draw(mask).polygon([tuple(point) for point in part["mask"]], fill=(255, 255, 255, 255))
    return mask


def cut_record():
    """What parts/cut.json holds: the SHA-256 of parts.json, its line ends taken as plain new lines."""
    with open(os.path.join(REFERENCES, "parts.json"), "rb") as f:
        digest = hashlib.sha256(f.read().replace(b"\r", b"")).hexdigest()
    return json.dumps({"about": "Written by tools/artlab/prepare_references.py: the parts.json these parts were cut from.",
                       "partsJson": digest}, indent=2) + "\n"


def main():
    check = "--check" in sys.argv
    with open(os.path.join(REFERENCES, "parts.json"), encoding="utf-8") as f:
        parts = json.load(f)["parts"]
    os.makedirs(os.path.join(REFERENCES, "parts"), exist_ok=True)
    stale = 0
    for part in parts:
        made = [(part["name"] + ".png", make(part))]
        if "mask" in part:
            made.append((part["name"] + ".mask.png", make_mask(part, made[0][1].size)))
        for name, picture in made:
            path = os.path.join(REFERENCES, "parts", name)
            if check:
                same = os.path.exists(path) and Image.open(path).convert("RGBA").tobytes() == picture.tobytes()
                if not same:
                    stale += 1
                    print(f"out of date: parts/{name}")
                continue
            picture.save(path, optimize=True)
            digest = hashlib.sha256(picture.tobytes()).hexdigest()[:12]
            print(f"parts/{name}  {picture.width} x {picture.height}  {digest}")
    record = os.path.join(REFERENCES, "parts", "cut.json")
    if check:
        if not os.path.exists(record) or open(record, encoding="utf-8").read() != cut_record():
            stale += 1
            print("out of date: parts/cut.json")
    else:
        with open(record, "w", encoding="utf-8", newline="\n") as f:
            f.write(cut_record())
    if check and stale:
        sys.exit(f"{stale} part(s) are out of date. Run tools/artlab/prepare_references.py and commit the result.")


if __name__ == "__main__":
    main()
