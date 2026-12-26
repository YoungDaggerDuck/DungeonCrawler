# How a gift is given (23 December 2026; the owner: "The place should also be rewarding, so doing some of the quests should provide something useful"). It goes in an arc from whoever gives it to over the explorer's head, who holds up both arms to it; light turns behind it; then it is worn, and a card says what it is and what it does, in the interface's own frame and
# letters (InterfaceArt.cs, decision 0032). Hearts are the game's own too: shown while something fills them. The film (blushgrove_film.py) uses it; the sheet for the owner is gear_sheet.py's.

import os
import sys
from functools import lru_cache

import numpy as np
from PIL import Image, ImageDraw, ImageFont

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import gear as W  # noqa: E402
from kit import Sheet, hexc, ramp  # noqa: E402
from look_player import LOOKS, figure  # noqa: E402
from wonderkit import FONT  # noqa: E402

STONE, FLAME = ramp("#1e1a2e", "#332d49", "#4c4767", "#6b6a8a", "#8f92ad", "#b6bccc", "#dde3ea"), ramp("#7a1f2b", "#c8381f", "#f26a1c")
HEART = (".ee...ee.", "eLme.emme", "eLmmmmmmd", "emmmmmmmd", ".emmmmmd.", "..emmmd..", "...emd...", "....d....")
WHAT = {
    "Blossom hat": "3 armour, and your light reaches further",
    "Blossom robe": "5 armour, and Glow fills twice as fast",
    "Blossom sandals": "4 armour, and you walk a tenth faster",
    "The Blossom set": "All three worn: hearts come back by themselves",
    "Koi pearl": "What you dig and what falls flies to you",
    "Heart of the old cherry": "One more heart, for good",
}

BASE = len(LOOKS); LOOKS += W.BLOSSOM                                                      # the explorer as they are dressed piece by piece: 1 with nothing, then BASE and on
DRESSED = (1, BASE, BASE + 1, BASE + 2)


def ease(q): q = np.clip(q, 0, 1); return q * q * (3 - 2 * q)


def cheer(who):
    """Facing us, both arms up."""
    w = dict(LOOKS[who]); arms = w["arms"]; w["arms"] = None; s = figure(w, "front", None, None); c = w["colours"]; up = [arms[4], arms[3], arms[2], arms[1], arms[0], arms[0]]; s.rows(-7, -18, up, c); s.rows(5, -18, [r if r == "sS" else r.replace("V", "T") for r in up], c); s.cast = s.glow = None; return s


@lru_cache(None)
def halo(k, n=16):
    """Light that turns behind a gift: a soft round of it, and eight clean rays, long and short in turn."""
    R = 23; s = Sheet(2 * R + 1, 2 * R + 1, R, R); y, x = np.mgrid[-R:R + 1, -R:R + 1].astype(float); r = np.hypot(x, y); a = np.arctan2(y, x) + 6.2832 / 4 * k / n; q = np.mod(a, 6.2832 / 8) - 6.2832 / 16; long = np.mod(np.floor(np.mod(a, 6.2832) / (6.2832 / 8)), 2) < 1; ray = (np.abs(q) * r < 2.5 - 0.055 * r) & (r < np.where(long, R, R - 5))
    s.on[:] = (r < 11.5) | ray; s.rgb[:] = np.where((r < 8.5)[..., None], hexc("#fff6d2"), np.where((r < 11.5)[..., None], hexc("#ffe9a8"), hexc("#ffe08e"))); return s


_item = lru_cache(None)(W.item)
HOLD = 2.0                                                                                 # how long after it was given it is worn


def gift(things, t, v, name, src, x, y):
    """A gift, `v` seconds after it was given from `src` to somebody whose feet are at (x, y)."""
    if not 0 <= v < HOLD + 0.25: return
    s = _item(name); k = float(ease(v / 0.5)); a, b = src[0] + (x - src[0]) * k, src[1] + (y - 29 - src[1]) * k - 13 * np.sin(np.pi * k); down = float(np.clip((v - HOLD) / 0.25, 0, 1)); b += 14 * down + (round(0.9 * np.sin(v * 5)) if 0.5 < v < HOLD else 0)
    lit = float(np.clip((v - 0.35) / 0.2, 0, 1) * np.clip((HOLD + 0.1 - v) / 0.2, 0, 1))
    if lit > 0: h_ = halo(int(t * 10) % 16); things.append((955, h_, x, y - 37, h_, False, 0.62 * lit, 1.0))
    things.append((956, s, a, b, s, False, min(1.0, v / 0.12) * (1.0 - 0.8 * down), 1.0))


def dressed(v, was):
    """Who they are now, `v` seconds after a gift that is worn, `was` how many pieces they had on."""
    return DRESSED[was + (v >= HOLD + 0.12)]


# ------------------------------------------------------------------------------------------------------------ on the window's own pixels, three to one

def _stamp(im, rows, x, y, colours, k, till=99):
    for j, row in enumerate(rows):
        for i, c in enumerate(row):
            if c != "." and i < till: im[(y + j) * k:(y + j + 1) * k, (x + i) * k:(x + i + 1) * k] = colours[c]


def hearts(im, have, most=10, k=3, pop=0.0, a=1.0):
    """The row of hearts up on the left, `have` of `most` full, part of one as far as it is; the last as it is new, `pop` from 1 down to 0."""
    o = im if a >= 1 else im.copy(); full, none = dict(zip("Lmde", (FLAME[2], FLAME[1], FLAME[0], FLAME[1]))), dict(zip("Lmde", (STONE[2], STONE[1], STONE[0], STONE[2])))
    for i in range(most):
        x, y = 5 + 10 * i, 5 - (round(3 * pop) if i == most - 1 and pop > 0 else 0); _stamp(o, HEART, x + 1, y + 1, {c: np.array([14, 10, 22]) for c in "Lmde"}, k); _stamp(o, HEART, x, y, none, k)
        q = have - i
        if q > 0: _stamp(o, HEART, x, y, full if not (i == most - 1 and pop > 0.35) else {c: np.array([255, 236, 200]) for c in "Lmde"}, k, 99 if q >= 1 else int(round(9 * q)))
    if a < 1: im[:] = (im * (1 - a) + o * a).astype(im.dtype)


def card(im, u, name, last=3.2):
    """The card that says what was given, `u` seconds after it came: down on the right, sliding in and out."""
    if not 0 <= u < last: return im
    out = float(1 - ease(u / 0.28) + ease((u - last + 0.28) / 0.28)); H, W_ = im.shape[:2]; big, small = ImageFont.truetype(FONT, 40), ImageFont.truetype(FONT, 32); line = WHAT[name]; wide = int(max(big.getlength(name), small.getlength(line))) + 104 + 30; high = 102; x, y = W_ - 30 - wide + int((wide + 40) * out), H - 34 - high; pic = Image.new("RGB", (wide, high), tuple(int(v) for v in STONE[0])); d = ImageDraw.Draw(pic)
    d.rectangle((0, 0, wide - 1, high - 1), outline=tuple(int(v) for v in STONE[3]), width=3); d.rectangle((3, 3, wide - 4, high - 4), outline=tuple(int(v) for v in STONE[1]), width=3); d.rectangle((14, 14, 14 + 73, 14 + 73), fill=(16, 12, 26), outline=tuple(int(v) for v in STONE[2]), width=3)
    s = W.item(name if name in W.ITEMS else "Blossom hat"); a = np.asarray(pic).copy(); q = np.kron(s.on, np.ones((4, 4), bool)); a[19:83, 19:83][q] = np.kron(s.rgb, np.ones((4, 4, 1)))[q]; pic = Image.fromarray(a); d = ImageDraw.Draw(pic)
    d.text((104, 8), name, font=big, fill=(255, 236, 170)); d.text((104, 54), line, font=small, fill=(222, 216, 236)); x0, x1 = max(0, x), min(W_, x + wide)
    if x1 > x0: im = im.copy(); im[y:y + high, x0:x1] = np.asarray(pic)[:, x0 - x:x1 - x]
    return im
