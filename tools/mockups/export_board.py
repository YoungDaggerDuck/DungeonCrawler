"""The tavern's notice board as the window shows it, written out for the game (decision 0147): the board itself with its red roof, the sheets of paper that are pinned to it, each a little askew, and the one that is held up. From little_talk.py, as the owner saw it.
    python3 -W ignore tools/mockups/export_board.py [sheet.png]   writes src/Game.Client/Art/BoardDrawings.g.cs"""
import base64
import os
import sys
import zlib

import numpy as np
from PIL import Image

import little_talk as T

HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "..", "..", "src", "Game.Client", "Art", "BoardDrawings.g.cs")
WIDE, HIGH = 272, 204                                                                   # the board within its frame; its roof stands out over it
SHEETS = ((48, 52, 1, 0, "#d8483a"), (46, 50, -2, -1, "#f0b43c"), (46, 48, -1, -1, "#4a86c8"), (50, 54, 2, 1, "#d8483a"), (50, 50, 2, 0, "#f0b43c"), (46, 50, -1, 0, "#6fa84a"))  # each: how broad, how high, how askew, how pale, its pin
LARGE = (128, 185)


class Blank:
    """Something to paint on that knows where it was painted."""

    def __init__(self, w, h): self.W, self.H = w, h; self.a = np.full((h, w, 3), np.nan)


def packed(p):
    tones, n = {}, np.zeros((p.H, p.W), np.uint8)
    for r in range(p.H):
        for c in range(p.W):
            if not np.isnan(p.a[r, c, 0]): n[r, c] = tones.setdefault(tuple(int(np.clip(round(v), 0, 255)) for v in p.a[r, c]), len(tones) + 1)
    assert len(tones) < 255, len(tones)
    z = zlib.compressobj(9, zlib.DEFLATED, -15); raw = bytes([len(tones)]) + b"".join(bytes(t) for t in tones) + bytes([p.W & 255, p.W >> 8, p.H & 255, p.H >> 8]) + n.tobytes(); return base64.b64encode(z.compress(raw) + z.flush()).decode()


def sheet(w, h, tilt, tone, pin):
    p = Blank(w + 8, h + 8); T.sheet_of_paper(p, 4, 4, w, h, tilt * 1.2, tone, pin); return p


def main():
    wood = Blank(WIDE + 12, HIGH + 21); T.wall_of_boards(wood, 6, 21, WIDE, HIGH); sheets = [sheet(*s) for s in SHEETS]; large = sheet(*LARGE, 0, 1, "#d8483a")
    out = ["// Written by tools/mockups/export_board.py: change little_talk.py and run it again, never this file. The tavern's notice board as the window shows it, the sheets pinned to it, and the one that is held up (decision 0147).", "", "#nullable enable", "",
           "using Engine.Graphics;", "", "namespace Game.Art;", "", "static class BoardDrawings", "{",
           "    /// <summary>What a sheet's picture has round it, for one that hangs askew; and how far the board's roof stands out over its frame, across and up.</summary>", "    public const int Round = 4, RoofAcross = 6, RoofUp = 21;", "",
           "    public static PixelCanvas Board() => PackedPicture.Of(\"%s\"u8);" % packed(wood), "", "    public static PixelCanvas Large() => PackedPicture.Of(\"%s\"u8);" % packed(large), "", "    public static PixelCanvas[] Sheets() =>", "    ["]
    out += ["        PackedPicture.Of(\"%s\"u8)," % packed(p) for p in sheets] + ["    ];", "}"]
    open(OUT, "w").write("\n".join(out) + "\n"); print(len(sheets), "sheets,", os.path.getsize(OUT) // 1024, "KB")
    if len(sys.argv) > 1:
        im = np.zeros((HIGH + 30, WIDE + 160, 3)); im[:] = (60, 60, 80); show = lambda p, x, y: im.__setitem__((slice(y, y + p.H), slice(x, x + p.W)), np.where(np.isnan(p.a), im[y:y + p.H, x:x + p.W], p.a)); show(wood, 2, 2); show(large, WIDE + 20, 4)
        for n, p in enumerate(sheets): show(p, 12 + 56 * (n % 2), 30 + 62 * (n // 2))
        Image.fromarray(im.astype(np.uint8)).resize((im.shape[1] * 3, im.shape[0] * 3), Image.NEAREST).save(sys.argv[1])


if __name__ == "__main__": main()
