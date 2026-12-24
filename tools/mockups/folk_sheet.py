# Everybody of the Sleepy Mole on one sheet, from the front, the side and behind, by what they are there for, for the owner to look at (24 December 2026).
#
#   python3 -W ignore tools/mockups/folk_sheet.py out.png

import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import cast as C  # noqa: E402
import everybody as E  # noqa: E402

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
WHAT = dict(Holger="the keeper", Berit="his sister, cooks", Liv="serves", Ebbe="plays and sings", Nils="the stable", Knud="old miner", Gudrun="wins at dice", Frode="loses at dice", Agnete="mushroom doctor", Villads="failed wizard", Signe="guard", Rune="archer", Dagny="miner", Freja="healer", Ulf="giant, and chick", Pernille="seeds", Mikkel="lamps", Yrsa="cloth", Bo="maps", Torben="gems and ore", Odd="odd things",
            Jonas="pilgrim", Ida="newly wed", Emil="newly wed", Lone="painter", Stranger="says nothing", Asta="fortune teller", Birger="fisherman", Tilde="asks why", Kaj="tinker, her father", Rosa="dancer", Balder="retired knight", Edda="pays for stories", Osvald="and his cheese", Mo="keeps bees", Viggo="brings letters", Alma="looks for stars", Theo="hard to please", Hjalmar="hunter, and liar", Nanna="71, just set out", Eske="and one lamb", Magnus="wants the sea")
GROUPS = [("THE HOUSE", "Holger Berit Liv Ebbe Nils"), ("THE REGULARS", "Knud Gudrun Frode Agnete Villads"), ("FOR HIRE", "Signe Rune Dagny Freja Ulf"), ("TRADERS", "Pernille Mikkel Yrsa Bo Torben Odd"), ("TRAVELLERS", "Jonas Ida Emil Lone Stranger Asta Birger Tilde Kaj Rosa Balder Edda Osvald Mo Viggo Alma Theo Hjalmar Nanna Eske Magnus")]


def sheet(out, times=5, across=3, wide=74, cell=48):
    import tavern as V
    rows = []
    for title, names in GROUPS:
        names = names.split()
        for k in range(0, len(names), across): rows.append((title if k == 0 else "", names[k:k + across]))
    y, tops = 6, []
    for title, _ in rows: tops.append(y + (11 if title else 0)); y += cell + (11 if title else 0)
    H, W = y + 4, wide * across; yy, xx = np.mgrid[0:H, 0:W]; im = V.boards(xx, yy).astype(np.float64) * 0.76; words = []
    for (title, names), top in zip(rows, tops):
        if title: im[top - 10:top - 1] *= 0.60; words.append((title, W / 2, top - 9, "#f4c96a"))
        for i, name in enumerate(names):
            x0 = int(wide * i + (W - wide * len(names)) / 2 * 0); mid = x0 + wide // 2
            for j, way in enumerate(("front", "east", "back")):
                s = E.figure(C.WHO[name], way, mouth="smile" if way != "back" and name not in ("Stranger", "Theo", "Signe", "Torben") else None); x, foot = x0 + 13 + 24 * j, top + cell - 14
                p = np.argwhere(s.cast) + [foot - s.oy, x - s.ox]; p = p[(p[:, 0] >= 0) & (p[:, 0] < H) & (p[:, 1] >= 0) & (p[:, 1] < W)]; im[p[:, 0], p[:, 1]] *= 0.66; a, b = np.nonzero(s.on); im[a - s.oy + foot, np.clip(b - s.ox + x, 0, W - 1)] = s.rgb[a, b]
            words.append(((name if name != "Stranger" else "the Stranger").upper(), mid, top + cell - 11, "#fbf0dc")); words.append((WHAT[name], mid, top + cell - 6, "#e0bd96"))
    big = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * times, H * times), 0); d = ImageDraw.Draw(big); f = ImageFont.truetype(os.path.join(REPO, "assets", "fonts", "Tiny5.ttf"), 8 * times // 2)
    for t, x, y, c in words: w = d.textlength(t, font=f); d.text((x * times - w / 2 + 2, y * times + 2), t, font=f, fill="#1c1118"); d.text((x * times - w / 2, y * times), t, font=f, fill=c)
    big.save(out)


if __name__ == "__main__": sheet(sys.argv[1])
