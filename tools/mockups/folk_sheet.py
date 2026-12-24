# Everybody of the Sleepy Mole on one sheet, by what they are there for, for the owner to look at (24 December 2026).
#
#   python3 -W ignore tools/mockups/folk_sheet.py out.png

import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import folk as K  # noqa: E402
import folk_more  # noqa: E402,F401
import tavern as V  # noqa: E402

REPO = V.REPO
WHO = {w["name"]: w for w in K.FOLK}
GROUPS = [
    ("THE HOUSE", [("Holger", "the keeper", dict(pose="hips", mouth="smile")), ("Berit", "his sister, cooks", dict(pose="stand", mouth="smile")), ("Liv", "serves", dict(pose="lift")), ("Ebbe", "plays and sings", dict(pose="folded", mouth="talk")), ("Nils", "the stable", dict(pose="wave", mouth="smile"))]),
    ("THE REGULARS", [("Knud", "old miner", dict(pose="mug")), ("Gudrun", "wins at dice", dict(pose="point", eyes="glad", mouth="laugh")), ("Frode", "loses at dice", dict(pose="hips")), ("Agnete", "mushroom doctor", dict(pose="stand", mouth="smile")), ("Villads", "failed wizard", dict(pose="stand"))]),
    ("FOR HIRE", [("Signe", "guard", dict(pose="hips")), ("Rune", "archer", dict(pose="stand")), ("Dagny", "miner", dict(pose="stand", mouth="smile")), ("Freja", "healer", dict(pose="stand", mouth="smile")), ("Ulf", "giant, and chick", dict(pose="wave", mouth="smile"))]),
    ("TRADERS", [("Pernille", "seeds", dict(pose="stand", mouth="smile")), ("Mikkel", "lamps", dict(pose="stand", mouth="smile")), ("Yrsa", "cloth", dict(pose="talk")), ("Bo", "maps", dict(pose="stand")), ("Torben", "gems and ore", dict(pose="folded")), ("Odd", "odd things", dict(pose="point"))]),
    ("TRAVELLERS", [("Jonas", "pilgrim", dict(pose="stand", mouth="smile")), ("Ida", "newly wed", dict(pose="stand", eyes="glad", mouth="smile")), ("Emil", "newly wed", dict(pose="stand", looks="west", mouth="smile")), ("Lone", "painter", dict(pose="stand", mouth="smile")), ("Stranger", "says nothing", dict(pose="folded"))]),
    ("", [("Asta", "fortune teller", dict(pose="talk", mouth="smile")), ("Birger", "fisherman", dict(pose="hips", mouth="smile")), ("Tilde", "asks why", dict(pose="wave", mouth="laugh")), ("Kaj", "her father, tinker", dict(pose="stand")), ("Rosa", "dancer", dict(pose="arms", eyes="glad", mouth="laugh"))]),
    ("", [("Balder", "retired knight", dict(pose="hips")), ("Edda", "pays for stories", dict(pose="point", mouth="smile")), ("Osvald", "and his cheese", dict(pose="stand", mouth="smile")), ("Mo", "keeps bees", dict(pose="stand", mouth="smile")), ("Viggo", "brings letters", dict(pose="wave", mouth="smile"))]),
    ("", [("Alma", "looks for stars", dict(pose="point", mouth="smile")), ("Theo", "hard to please", dict(pose="folded")), ("Hjalmar", "hunter, and liar", dict(pose="hips", mouth="laugh")), ("Nanna", "71, just set out", dict(pose="wave", mouth="smile")), ("Eske", "and one sheep", dict(pose="stand", mouth="smile")), ("Magnus", "wants the sea", dict(pose="stand"))]),
]


def sheet(out, times=6, wide=180, cell=58):
    tops = []; y = 8
    for title, _ in GROUPS: tops.append(y); y += cell + (10 if title else 0)
    H = y; yy, xx = np.mgrid[0:H, 0:wide]; im = V.boards(xx, yy).astype(np.float64) * 0.74; words = []
    for r, (title, who) in enumerate(GROUPS):
        y = tops[r] - (0 if title else 8); step = wide / len(who)
        if title: im[y - 2:y + 6] *= 0.62; words.append((title, wide / 2, y - 2, "#f4c96a"))
        for i, (name, what, k) in enumerate(who):
            s = K.figure(WHO[name], **k); x, foot = int(step * (i + 0.5)), y + cell - 18; a, b = np.nonzero(s.on)
            if s.cast is not None: p = np.argwhere(s.cast) + [foot - s.oy, x - s.ox]; p = p[(p[:, 0] >= 0) & (p[:, 0] < H) & (p[:, 1] >= 0) & (p[:, 1] < wide)]; im[p[:, 0], p[:, 1]] *= 0.66
            im[a - s.oy + foot, b - s.ox + x] = s.rgb[a, b]; words.append((name.upper() if name != "Stranger" else "THE STRANGER", x, foot + 5, "#fbf0dc")); words.append((what, x, foot + 11, "#e0bd96"))
    big = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((wide * times, H * times), 0); d = ImageDraw.Draw(big); f = ImageFont.truetype(os.path.join(REPO, "assets", "fonts", "Tiny5.ttf"), 8 * (times - 1) // 2)
    for t, x, y, c in words: w = d.textlength(t, font=f); d.text((x * times - w / 2 + 2, y * times + 2), t, font=f, fill="#1c1118"); d.text((x * times - w / 2, y * times), t, font=f, fill=c)
    big.save(out)


if __name__ == "__main__": sheet(sys.argv[1])
