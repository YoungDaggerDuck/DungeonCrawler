"""
Swords that stick in something until somebody pulls them out (decision 0238; ObjectArt.Props.cs says which tile is which): Whalebone in the sand of the hidden beach, and Honeysting in a hive. They are the swords' own pictures
(tools/mockups/swordart), turned and cut off where they go in.

    PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/stuckswords.py out.png          a look at them; export_props.py writes them out
"""

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(HERE, "swordart")]
import numpy as np  # noqa: E402
import s10  # noqa: E402
import s12  # noqa: E402
import sites  # noqa: E402
from kit import Sheet  # noqa: E402
from turn import Blade  # noqa: E402

SAND = ["a06e44", "b98350", "cf9c62", "e2b478", "f0cb92"]
HONEY = ["9a5a12", "d98a1c", "ffc648", "fff0a8"]
LEAST = 41.0


def tone(h): return np.array([int(h[i:i + 2], 16) for i in (0, 2, 4)])


def lighter(v):
    """Nothing near black, as the swords are written out for the hand."""
    light = float(np.asarray(v, float) @ np.array([0.299, 0.587, 0.114])); return np.clip(np.round(np.asarray(v, float) * (LEAST / max(light, 1.0) if light < LEAST else 1)), 0, 255)


def lay(sheet, art, held, deg, at, shown, mirrored=False):
    """A sword laid over a sheet: the pixel it is held at at `at` (from the sheet's foot), pointing `deg` degrees, and of it only what lies less than `shown` pixels from there along it."""
    b = Blade(art, held); im, r = b.turned(deg, 1.0, mirrored); t = np.radians(round(deg / 3) * 3 % 360); n = im.shape[0]; yy, xx = np.mgrid[0:n, 0:n]; along = (xx - r) * np.cos(t) + (yy - r) * np.sin(t)
    for y, x in zip(*np.nonzero((im[..., 3] > 0) & (along < shown))):
        u, v = sheet.ox + at[0] + x - r, sheet.oy + at[1] + y - r
        if 0 <= u < sheet.on.shape[1] and 0 <= v < sheet.on.shape[0]: sheet.on[v, u] = True; sheet.rgb[v, u] = lighter(im[y, x, :3])
    return along


def dots(sheet, tones, *rows):
    """Pixels by hand: (x from the foot, y from the foot, which tone)."""
    for x, y, k in rows: sheet.on[sheet.oy + y, sheet.ox + x] = True; sheet.rgb[sheet.oy + y, sheet.ox + x] = tone(tones[k])


def heap(sheet, tones, wide, high, mid=0, seed=3):
    """What was thrown up as it went in: a low heap about its foot, lit from the upper left, its edge uneven."""
    h = np.random.default_rng(seed); rough = h.uniform(-0.16, 0.16, 2 * wide + 3)
    for x in range(-wide, wide + 1):
        for y in range(-high, 2):
            q = (x / (wide + 0.5)) ** 2 + ((y - 0.2) / (high + 0.5 if y < 0 else 1.7)) ** 2 + rough[x + wide]
            if q > 1: continue
            lit = -0.55 * x / wide - 0.9 * (y + high * 0.3) / high; k = 4 if lit > 0.62 else 3 if lit > 0.15 else 2 if lit > -0.5 else 1
            sheet.on[sheet.oy + y - 1, sheet.ox + mid + x] = True; sheet.rgb[sheet.oy + y - 1, sheet.ox + mid + x] = tone(tones[k])


def bone():
    """Whalebone, driven into the sand to a third of its length, leaning."""
    s = Sheet(64, 64, 32, 60); s.lit = np.zeros((64, 64), bool); lay(s, s12.bone_b(), 10, 99, (5, -33), 31, False); heap(s, SAND, 9, 3, 1); return s


def hive():
    """A hive with a sword in it: its honey has run out round the blade."""
    own = sites.skep(0); s = Sheet(64, 56, 32, 50); s.lit = np.zeros((56, 64), bool); a, b = 50 - own.oy, 32 - own.ox; h, w = own.on.shape
    s.on[a:a + h, b:b + w] = own.on; s.rgb[a:a + h, b:b + w] = own.rgb
    lay(s, s10.honey_a(), 10, 123, (16, -38), 26, False)
    dots(s, HONEY, (1, -17, 2), (2, -17, 3), (3, -17, 2), (4, -17, 1), (1, -16, 1), (2, -16, 2), (3, -16, 2), (4, -16, 1), (2, -15, 2), (3, -15, 1), (2, -14, 1), (2, -13, 2), (4, -15, 0), (0, -16, 0)); return s


WRITTEN = [("SandSwords", lambda: [bone()], "Whalebone, in the sand."), ("HiveSwords", lambda: [hive()], "A hive with a sword in it.")]

if __name__ == "__main__":
    from PIL import Image
    Z = 8; row = [bone(), hive(), sites.skep(0)]; W = Image.new("RGB", (sum(s.on.shape[1] for s in row) * Z, 64 * Z), (214, 168, 108)); x0 = 0
    for k, s in enumerate(row):
        h, w = s.on.shape
        for y in range(h):
            for x in range(w):
                if s.on[y, x]: W.paste(tuple(int(q) for q in s.rgb[y, x]), ((x0 + x) * Z, (64 - s.oy - 4 + y) * Z, (x0 + x + 1) * Z, (64 - s.oy - 4 + y + 1) * Z))
        x0 += w
    W.save(sys.argv[1] if len(sys.argv) > 1 else "stuck.png")
