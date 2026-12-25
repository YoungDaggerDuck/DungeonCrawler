# Five new ways of drawing everybody, the player too, to choose one from (the owner, 24 December 2026: "We need 5 new versions! Learn from online, core keeper, etc.! Think we can overhaul character incl player design in general!", "Also learn from these. Do some in each style!
# Especially the dwarf and archer"). Each is shown on three people: the explorer, Holger who keeps the tavern, and Liv who serves there. Set pixel by pixel; the edge round a figure is laid on by rule, one dark for all, or each stuff's own dark.
#
# Rows are 26 wide, the middle of the feet between columns 12 and 13, the last row on the ground. `.` is nothing, `X` a dark line within.
#
#   python3 -W ignore tools/mockups/looks.py out.png [numbers]

import os
import sys

import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

W = 26
TONES = dict(h="#ffe3bd", s="#ffc588", n="#f6aa72", S="#e8955f", d="#b5633f",                                        # skin
    A="#e2a24e", B="#a8602f", C="#7f4227", D="#5c2e25",                                                  # hair
    T="#fff6e0", t="#e6d3b4", u="#b59c86", U="#8d7469",                                                  # shirt
    L="#b87a48", l="#8a5634", k="#5e3a2c", K="#45292a",                                                  # leather
    P="#7f9ad8", p="#5570b4", q="#3c4c8c",                                                               # trousers
    R="#ff7a5c", r="#d8433f", Q="#97283f",                                                               # neckerchief
    Y="#ffe08a", y="#d99a3c", Z="#94602c",                                                               # brass
    G="#f0fffa", g="#5fd6d0", c="#2b8a9c",                                                               # glass
    O="#7a4c3a", o="#523030", w="#ffffff", W="#cfc8de", e="#33202e", i="#3f7fb8", b="#f59a7c", m="#a5533f", X="#33262f")
GINGER = dict(A="#ffc05e", B="#ee8a32", C="#c65a26", D="#8e3a24"); BLOND = dict(A="#fff3a0", B="#f7cc58", C="#d99a38", D="#a0662c")
HOLGER = dict(GINGER, T="#fff6e0", t="#e6d3b4", u="#b59c86", L="#c08a5a", l="#96643e", k="#6a4230", P="#8fb068", p="#66894e", q="#48663f", R="#8fb068", r="#66894e", Q="#48663f")
LIV = dict(BLOND, P="#e07a4c", p="#b85538", q="#843a32", R="#fff6e0", r="#e6d3b4", Q="#b59c86", L="#c08a5a", l="#96643e", k="#6a4230", O="#8a5a44", o="#5c3834")


def rows(text): return [r for r in text.strip("\n").split("\n")]


def figure(parts, over={}, edge="#33262f", own=None):
    """Every pixel of somebody, {(row over the ground, column from the middle): colour}; and the edge round them."""
    pal = {**TONES, **over}; im, stuff = {}, {}
    for text in parts:
        q = rows(text)
        for j, r in enumerate(q):
            assert len(r) == W, (len(r), r)
            for i, c in enumerate(r):
                if c == "_": im.pop((j - len(q), i - W // 2), None); stuff.pop((j - len(q), i - W // 2), None)
                elif c != ".": im[(j - len(q), i - W // 2)] = pal[c]; stuff[(j - len(q), i - W // 2)] = c
    if edge or own:
        out = {}
        for (r, c), s in stuff.items():
            for a, b in ((-1, 0), (1, 0), (0, -1), (0, 1)):
                if (r + a, c + b) not in im: out.setdefault((r + a, c + b), []).append(s)
        for at, near in out.items():
            if own: k = max(set(own[s] for s in near), key=[own[s] for s in near].count); im[at] = pal.get(k, k)
            else: im[at] = edge
    return im


LOOKS = {}


def show(rows_, path, k=14, cell=28, high=32, dim=0.8):
    import tavern as V
    w, h = cell * max(map(len, rows_)), high * len(rows_); yy, xx = np.mgrid[0:h, 0:w]; im = V.boards(xx, yy).astype(np.float64) * dim
    for q, row in enumerate(rows_):
        for i, f in enumerate(row):
            if not f: continue
            x0, y0 = cell * i + cell // 2, high * (q + 1) - 4; low = [c for r, c in f if r > -8]; mid, wide = (max(low) + min(low)) / 2, max(low) - min(low) + 1
            for r in range(-3, 3):
                for c in range(-14, 15):
                    if ((c - mid - 1) / (wide / 2 + 0.6)) ** 2 + ((r + 0.4) / 2.2) ** 2 <= 1 and 0 <= y0 + r < h and 0 <= x0 + c < w: im[y0 + r, x0 + c] *= 0.62
            for (r, c), t in f.items():
                if 0 <= y0 + r < h and 0 <= x0 + c < w: im[y0 + r, x0 + c] = [int(t[a:a + 2], 16) for a in (1, 3, 5)]
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((w * k, h * k), 0).save(path)


# ------------------------------------------------------------------------------------------------------------ the five

SKIN_EDGE = "#8c5150"
OWN = {**{c: SKIN_EDGE for c in "hsnSdbmewWi"}, **{c: "HE" for c in "ABCD"}, **{c: "#7c6464" for c in "TtuU"}, **{c: "#432a2c" for c in "LlkKOo"}, **{c: "PE" for c in "Ppq"}, **{c: "RE" for c in "RrQ"}, **{c: "#6e4726" for c in "YyZ"}, **{c: "#1f4a5c" for c in "Ggc"}, "X": "#432a2c"}
WHO = dict(explorer=dict(HE="#45211f", PE="#232a58", RE="#5e1d38"), holger=dict(HOLGER, HE="#6b2820", PE="#2c4030", RE="#2c4030"), liv=dict(LIV, HE="#7a4a28", PE="#571f28", RE="#7c6464"))


def person(n, who, way):
    """Somebody in one of the looks: 1 and 2 with one dark edge round them, 3 and 5 with each stuff's own, 4 with none."""
    from looks_rows import ROWS
    over = dict(WHO[who]); n == 4 and over.update(O="#a06a4c", o="#74483a"); return figure([ROWS[n][who][way]], over, edge="#33262f" if n < 3 else None, own=OWN if n in (3, 5) else None)


def all_of(n): return [person(n, "explorer", w) for w in ("front", "side", "back")] + [person(n, "holger", w) for w in ("front", "side")] + [person(n, "liv", w) for w in ("front", "side")]


def sheet(path, k=9):
    """All five for the owner, and how large they are beside the explorer as they are now and the old man."""
    import tavern as V
    from PIL import ImageDraw, ImageFont
    from bases import explorer, old_man
    from looks_rows import ROWS
    left, cell, highs = 11, 27, [35, 35, 41, 34, 37]; w, h = left + 7 * cell + 4, sum(highs) + 44; yy, xx = np.mgrid[0:h, 0:w]; im = V.boards(xx, yy).astype(np.float64) * 0.74; words = []; im[sum(highs):] *= 0.80
    def stand(f, x, y):
        low = [c for r, c in f if r > -8]; mid, wide = (max(low) + min(low)) / 2, max(low) - min(low) + 1
        for r in range(-3, 2):
            for c in range(-15, 16):
                if ((c - mid - 1) / (wide / 2 + 0.4)) ** 2 + ((r + 0.5) / 2.2) ** 2 <= 1 and 0 <= y + r < h and 0 <= x + c < w: im[y + r, x + c] *= 0.62
        for (r, c), t in f.items():
            if 0 <= y + r < h and 0 <= x + c < w: im[y + r, x + c] = [int(t[a:a + 2], 16) for a in (1, 3, 5)]
    y = 0
    for n in range(1, 6):
        y += highs[n - 1]
        for i, f in enumerate(all_of(n)): stand(f, left + cell * i + cell // 2 + (1 if i > 2 else 0) + (1 if i > 4 else 0), y - 6)
        words.append((str(n), 6.5, y - 26, 2, "#f6cd70")); words.append((ROWS[n]["name"].upper(), w / 2 + 4, y - 4.6, 0, "#e8c69c"))
    foot = h - 8; line = [explorer(0), old_man()] + [person(n, "explorer", "front") for n in range(1, 6)]; names = ["NOW", "OLD MAN", "1", "2", "3", "4", "5"]; step = (w - 4) / 7
    line = [{(r - 1, c): t for (r, c), t in f.items()} if i < 2 else f for i, f in enumerate(line)]
    for i, f in enumerate(line): x = int(2 + step * (i + 0.5)); stand(f, x, foot); words.append((names[i], x, foot + 1.6, 0, "#f6cd70" if i > 1 else "#e8c69c"))
    words.append(("HOW LARGE THEY ARE", w / 2, y + 2.4, 0, "#f6e6c8"))
    big = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((w * k, h * k), 0); d = ImageDraw.Draw(big); font = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), "assets", "fonts", "Tiny5.ttf")
    for t, x, yy_, size, c in words: f = ImageFont.truetype(font, {0: 32, 1: 48, 2: 120}[size]); q = d.textlength(t, font=f); d.text((x * k - q / 2 + 3, yy_ * k + 3), t, font=f, fill="#1c1118"); d.text((x * k - q / 2, yy_ * k), t, font=f, fill=c)
    big.save(path)


if __name__ == "__main__":
    if len(sys.argv) > 2: show([all_of(int(n)) for n in sys.argv[2].split(",")], sys.argv[1], 13, 28, 36)
    else: sheet(sys.argv[1])
