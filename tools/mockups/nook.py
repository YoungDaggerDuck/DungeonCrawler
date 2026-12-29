#!/usr/bin/env python3
"""
What stands in the hermit's house (milestone 29, decision 0215): his furniture is the tavern's and the tea house's own (tavern_rooms.py, tearoom.py, taproom.py, beds.py), as in picture 114, which the owner chose; and the kettle one puts three things in, an iron pot on its feet over a few embers, drawn once for each colour what is in it
can have. export_sites.py writes them out.

    python3 -W ignore tools/mockups/nook.py out.png [names]
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import beds as B  # noqa: E402
import stoves  # noqa: E402
import tavern_rooms as R  # noqa: E402
import taproom as T  # noqa: E402
import tearoom as E  # noqa: E402
from beds import Thing, ball, box, log, rod  # noqa: E402
from block import ramp  # noqa: E402
from kit import Sheet  # noqa: E402
from smallplaces import EMBER  # noqa: E402

POT = ramp("#14141e", "#23242f", "#363845", "#50535f", "#72767f", "#9da0a4", "#d2d2cc")
# What is in it: water with nothing in it yet, and each kind of drink that can come of it (in the order of Content's MealKind), and what tastes of boots.
BREWS = dict(water=ramp("#1c3a48", "#28525e", "#3a6e78", "#558e92", "#7ab0ac", "#a8d0c6", "#e0f2e6"), mends=ramp("#4e1224", "#7c1c30", "#ae2e40", "#d84e54", "#f4807a", "#ffb4a6", "#ffe8dc"),
             sight=ramp("#0e3c46", "#146068", "#20908e", "#3cc0b0", "#74e6ce", "#b4fae6", "#f0fffa"), glow=ramp("#1c2260", "#2c3a92", "#445cc4", "#6a8aea", "#9cb8fc", "#cce0ff", "#f6fbff"),
             stout=ramp("#2c2a34", "#45424e", "#625e6a", "#847f88", "#a9a4a6", "#cecac4", "#f2efe6"), digs=ramp("#3c2410", "#643c16", "#925c1e", "#c0842c", "#e4b04c", "#fad688", "#fff4d0"),
             blows=ramp("#561408", "#8c260c", "#c84414", "#f27024", "#ffa04a", "#ffd088", "#fff2d4"), strides=ramp("#1e4224", "#2f6630", "#4a8e3e", "#74b850", "#a6dc72", "#d2f4a4", "#f6ffdc"),
             feast=ramp("#4a1c56", "#74308a", "#a24cb8", "#cc76d8", "#eca6ee", "#ffd4fa", "#fff4ff"), luck=ramp("#4e3a0c", "#806014", "#b48c20", "#e2ba3a", "#fadc6e", "#fff2ae", "#fffbe6"),
             sprouts=ramp("#3a3414", "#565020", "#7a7030", "#a09644", "#c6bc66", "#e6de9c", "#fbf8d8"), boots=ramp("#2e2018", "#463224", "#624834", "#806248", "#a28464", "#c8ae8c", "#ecdcc0"))


def kettle(brew="water", k=0):
    """An iron pot on three feet over embers, its mouth toward us, and what is in it."""
    v = Thing(); brown = BREWS[brew]
    def belly(x, y, z): return (np.sqrt((x / 9.4) ** 2 + ((y + 7.4) / 7.4) ** 2 + ((z - 9.6) / 7.2) ** 2) - 1) * 7.6
    v.add(lambda x, y, z: np.maximum(belly(x, y, z), z - 14.6), POT, lambda x, y, z, n: np.where(np.abs(z - 9.4) < 0.7, 0.8, 0.0) - 0.2)
    lip = lambda x, y: np.hypot(x / 8.6, (y + 7.4) / 6.6)
    v.add(lambda x, y, z: np.maximum(np.abs(lip(x, y) - 1) * 7.4 - 1.1, np.abs(z - 14.6) - 1.0), POT, lambda x, y, z, n: np.where(n[..., 2] > 0.6, 0.7, 0.2))
    v.add(lambda x, y, z: np.maximum((lip(x, y) - 0.92) * 7.4, np.abs(z - 14.5) - 0.5), brown, lambda x, y, z, n: -1.0 + 1.6 * (np.sin(x * 0.9 + 1.3 * k + 0.6 * y) + np.sin(y * 1.1 - 0.5 * x + 0.8 * k) > 1.05) - 0.8 * (y < -11.6) - 0.8 * (lip(x, y) > 0.72) + 0.5 * (y > -5.0))
    for (a, b) in ((-6.4, -4.4), (6.4, -4.4), (0, -12.6)): v.add(lambda x, y, z, a=a, b=b: rod(x, y, z, (a * 0.8, b, 5.6), (a * 1.08, b + 0.6, 0.6), 1.25), POT, lambda x, y, z, n: -0.3)
    for e in (-1, 1): v.add(lambda x, y, z, e=e: np.maximum(np.abs(np.hypot(y + 7.4, z - 12.8) - 2.2) - 0.7, np.abs(x - e * 9.8) - 0.8), POT, lambda x, y, z, n: 0.6)
    for i, (a, b, r) in enumerate(((-3.6, -5.4, 1.8), (0.4, -4.2, 2.0), (3.8, -6.0, 1.7), (-0.8, -8.4, 1.9), (6.0, -3.2, 1.1), (-6.2, -2.8, 1.2))): v.add(lambda x, y, z, a=a, b=b, r=r: ball(x, y, z, (a, b, 0.7), r), EMBER, lambda x, y, z, n, i=i: 1.0 - 1.5 * (i % 2) - 0.4 * (z > 1.6))
    for (a, b, c, d) in ((-8.4, -3.4, -1.6, -1.2), (8.6, -4.6, 2.2, -1.6)): log(v, (a, b, 1.0), (c, d, 1.0), 1.3, ends=True, seed=int(a + 20))
    s = v.picture(w=26, back=18, front=3, high=18)
    s.lit = np.zeros(s.on.shape, bool)
    for r_, least in ((EMBER, 3), (brown, 4 if brew == "water" else 3)):
        for c in np.asarray(r_, int)[least:]: s.lit |= s.on & (np.abs(np.asarray(s.rgb, int) - c).sum(-1) < 3)
    return s


def candles():
    """Three stubs of candle on a stump, grown into each other with their own wax: low (the owner, 29 December 2026, of a tall iron stand: "Also the tall candle thing is too tall")."""
    v = Thing(); Y = -6.6; from_ = lambda x, y: np.arctan2(y - Y, x)
    side = lambda x, y, z: 6.3 + 0.35 * np.cos(from_(x, y) * 7) + 1.5 * np.clip(1 - z / 4.0, 0, 1) ** 2 * (0.6 + 0.6 * np.cos(from_(x, y) * 5 + 0.7))
    v.add(lambda x, y, z: np.maximum(np.hypot(x, (y - Y) / 0.94) - side(x, y, z), np.maximum(-z, z - 9.0)) * 0.8, B.BARK, lambda x, y, z, n: 0.5 - 1.0 * (np.cos(from_(x, y) * 13) > 0.78) + 0.3 * (z > 7.6))
    v.add(lambda x, y, z: np.maximum(np.hypot(x, (y - Y) / 0.94) - 5.5, np.abs(z - 9.1) - 0.5), B.CUT, lambda x, y, z, n: -0.9 - 0.8 * (np.abs(np.mod(np.hypot(x + 0.6, y - Y) + 0.2, 2.2) - 1.1) > 0.78))
    for (a, b, r, up) in ((-2.4, -8.2, 1.7, 7.0), (2.6, -7.4, 1.6, 4.8), (0.2, -4.6, 1.5, 3.2)):
        v.add(lambda x, y, z, a=a, b=b, r=r, up=up: np.maximum(np.hypot(x - a, y - b) - r - 0.5 * np.clip(1 - (z - 9.4) / 2.0, 0, 1), np.maximum(9.0 - z, z - 9.4 - up)), stoves.WAX, lambda x, y, z, n, up=up: 0.5 + 0.6 * (z > 8.8 + up))
        def flame(x, y, z, a=a, b=b, z0=9.6 + up):
            u = np.clip((z - z0) / 4.4, 0, 1); return np.maximum(np.hypot(x - a, y - b) - 1.35 * np.sqrt(np.clip(u * 3.2, 0, 1)) * (1 - u) ** 0.7 - 0.1, np.maximum(z0 - z, z - z0 - 4.4)) * 0.8
        v.add(flame, stoves.FLAME, lambda x, y, z, n, z0=9.6 + up: 2.4 - 0.6 * (z - z0))
    for (a, b, r) in ((-4.6, -4.4, 0.9), (3.9, -4.0, 0.9), (0.9, -1.2, 0.8)): v.add(lambda x, y, z, a=a, b=b, r=r: ball(x, y, z, (a, b, 9.2), r), stoves.WAX, lambda x, y, z, n: 0.4)
    return stoves.glows(v.picture(w=22, back=16, front=3, high=24), (stoves.FLAME, 1))


def lit(s, least=(236, 176)):
    """What of a picture is flame or glow by its colours: warm, and bright."""
    rgb = np.asarray(s.rgb, int); s.lit = s.on & (rgb[..., 0] > least[0]) & (rgb[..., 1] > least[1]) & (rgb[..., 2] < 170); return s


def first(s): return s[0] if isinstance(s, tuple) else s


def rug(): return first(T.wool_rug(48, 32))


WRITTEN = [
    ("Stoves", lambda: [stoves.potbelly()], "His stove, of iron, squat and round (stoves.py): the second of the four the owner was shown on 29 December 2026."), ("Bookcases", lambda: [first(E.bookcase())], "Books, a fern and an egg nobody has asked about."), ("Desks", lambda: [lit(first(R.writing_table(w=32)))], "A table he writes at."),
    ("Candles", lambda: [candles()], "Candles, low, on a stump."), ("Sacks", lambda: [first(E.sack())], "A sack."), ("Beds", lambda: [first(B.straw())], "His bed."), ("Rugs", lambda: [rug()], "A rug, which lies on the floor."),
    ("Kettles", lambda: [kettle(b) for b in BREWS], "The kettle, by what is in it: " + ", ".join(BREWS) + "."),
]
THINGS = {n: f for n, f, _ in WRITTEN}

if __name__ == "__main__":
    from PIL import Image
    k = 5; names = sys.argv[2:] or list(THINGS); row = [s for n in names for s in THINGS[n]()]; w = sum(s.on.shape[1] + 4 for s in row); h = max(s.on.shape[0] for s in row) + 4; o = np.zeros((h, w, 3)); o[:] = (120, 96, 70); x0 = 2
    for s in row:
        for y, x in zip(*np.nonzero(s.on)): o[h - 2 - s.on.shape[0] + y, x0 + x] = s.rgb[y, x]
        x0 += s.on.shape[1] + 4
    im = Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)); im.resize((im.width * k, im.height * k), 0).save(sys.argv[1]); print(im.size)
