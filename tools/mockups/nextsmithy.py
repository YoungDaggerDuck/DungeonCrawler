#!/usr/bin/env python3
"""
What iron and steel need at the smithy, and gems (step 5 of the plan; nothing of it chosen yet): a bellows on a tile of its own, to be set beside the furnace there is, whose fire then goes white; and a jeweller's bench. Carved as the furnace and the anvil are (firstsmithy.py), each on one tile.

    python3 -W ignore tools/mockups/nextsmithy.py out.png [made]
"""

import os
import sys

_B = sys.argv[1:]; sys.argv = [sys.argv[0], "none"]; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import carve as K  # noqa: E402
import firstsmithy as FS  # noqa: E402
import lumps as V  # noqa: E402
import orelumps as U  # noqa: E402
import tavern_looks as L  # noqa: E402
from tavern_looks import R, TAU  # noqa: E402

D = FS.D
STUFF = {**FS.STUFF, "hide": R("3a1c20", "5c2d2a", "854234", "ad5e42", "cc8258", "e6ab7c", "f8d9ac"), "board": R("3c2418", "5c3820", "835328", "ab7434", "cc9848", "e6bd6c", "f8e2a4"), "white": R("d86a2a", "f49a3a", "ffc860", "ffe898", "fff8d4", "ffffff", "ffffff"),
         "ruby": R("5a1430", "9c2240", "d43c56", "f27080", "ffb0b0", "ffe6e0", "ffffff"), "sapphire": R("1a2a6a", "2c4eac", "4a80e0", "84b2fa", "c2deff", "f0f8ff", "ffffff"), "emerald": R("104a34", "1c7e4c", "36b06a", "70dc94", "b4f6c0", "ecffee", "ffffff"), "velvet": R("241436", "3c2054", "5a3278", "7c4c9c", "a474c0", "ceaae0", "f0def8"), "glass": R("4a6a80", "7098a8", "a0c8d0", "cce8e8", "ecfcfa", "ffffff", "ffffff")}


def bellows(t=0.0):
    """Two boards hinged at the spout, a hide between them in folds, on a low stand: the upper one is lifted by its lever and pressed down again. The spout of copper looks toward the furnace."""
    c = K.Carve(); y0 = -4.9; z = 3.0; A = np.radians(17.0 + 9.0 * np.cos(TAU * t)); hinge = (-6.6, z + 1.4); base = 1.6
    plank = lambda p, nn, along: np.where((nn[:, 2] > 0.6) & (np.mod(p[:, 1] - y0 + 41.0, 3.0) < 0.5), -1.1, 0.0)
    for x in (-4.4, 5.4): c.group(k=0.3).block(x - 1.3, x + 1.3, y0 - 3.0, y0 + 3.8, -1, z, "bark", soft=0.4, tone=0.9)
    c.group(k=0.4).block(-6.4, 7.0, y0 - 4.2, y0 + 4.4, z - 0.4, z + 1.0, "board", soft=0.5, tone=-0.1)
    def leaf(f, half, y1, thick, of, tone, tex=None, over=0.0):
        """Something flat between the boards, `f` of the way from the lower to the upper."""
        a = A * f; L_ = 6.6 + over; at = (hinge[0] + L_ * np.cos(a), y0 + (y1 - half) / 1.0, hinge[1] + base * f + L_ * np.sin(a)); c.box(at, (L_, half, thick), of, soft=0.35, tone=tone, tex=tex, roll=-np.degrees(a), k=0.1)
    for i in range(3):
        f = (i + 0.62) / 3.3; c.group(k=0.1); leaf(f, 4.0, 4.4, 0.85, "hide", 1.1)
        c.group(k=0.1); leaf(f + 0.15, 3.4, 2.4, 0.7, "hide", -2.6)
    c.group(k=0.3).limb((-5.6, y0 + 1.6, z + 1.8, 1.7), (-9.6, y0 + 2.2, z + 1.0, 1.0), "copper", tone=0.9); c.group(k=0.2).egg((-9.5, y0 + 2.2, z + 1.0), (0.9, 1.4, 1.5), "copper", tone=1.4)
    c.group(k=0.3); leaf(1.0, 4.6, 4.7, 0.8, "board", 0.6, plank, 0.3)
    for q in (0.16, 0.38, 0.60, 0.82): x, zz = 2 * 6.9 * q, 0.0; c.group(k=0.15).egg((hinge[0] + x * np.cos(A), y0 + 4.9, hinge[1] + base + x * np.sin(A)), (0.7, 0.6, 0.7), "brass", tone=1.6)
    x, zz = hinge[0] + 13.4 * np.cos(A), hinge[1] + base + 13.4 * np.sin(A); c.group(k=0.3).limb((x - 2.4, y0 - 0.6, zz + 0.4, 0.95), (x + 2.4, y0 - 0.4, zz + 1.8, 0.85), "bark", tone=1.6); c.group(k=0.2).egg((x + 2.6, y0 - 0.4, zz + 2.0), (1.4, 1.3, 1.3), "brass", tone=0.9)
    return K.seen(c, STUFF, 26, 16, 4, 24)


def bench():
    """A small bench with a cloth of velvet, three stones on it, and a glass on an arm over them."""
    c = K.Carve(); y0 = -4.9
    for x in (-5.8, 5.8):
        for y in (-3.6, 3.4): c.group(k=0.3).block(x - 1.0, x + 1.0, y0 + y - 1.0, y0 + y + 1.0, -1, 6.4, "bark", soft=0.3, tone=0.6)
    plank = lambda p, n, along: np.where((n[:, 2] > 0.6) & (np.mod(p[:, 1] - y0 + 40, 3.6) < 0.5), -1.0, 0.0)
    c.group(k=0.3).block(-7.4, 7.4, y0 - 4.8, y0 + 4.8, 6.2, 8.2, "board", soft=0.4, tone=0.3, tex=plank)
    c.group(k=0.3).block(-4.6, 5.6, y0 - 2.6, y0 + 5.1, 7.6, 8.6, "velvet", soft=0.4, tone=0.5)
    for (x, y, of, r) in ((-2.6, 1.6, "ruby", 1.5), (0.9, 2.9, "sapphire", 1.6), (3.8, 1.0, "emerald", 1.4)): c.group(k=0.2).egg((x, y0 + y, 9.4), (r, r * 0.9, r * 0.9), of, tone=0.6)
    c.group(k=0.3).limb((-6.2, y0 - 3.4, 8.2, 0.9), (-6.2, y0 - 3.4, 14.0, 0.75), "copper", tone=0.6).limb((-6.2, y0 - 3.4, 14.0, 0.75), (-1.6, y0 - 1.2, 15.0, 0.7), "copper", tone=0.9)
    c.group(k=0.2).ring((0.6, y0 - 0.4, 15.0), 2.7, 0.75, "copper", tone=1.0, narrow=D); c.group(k=0.2).disc((0.6, y0 - 0.4, 15.0), 2.4, 0.3, "glass", tone=0.8, narrow=D)
    return K.seen(c, STUFF, 24, 16, 4, 22)


def lumps_of(metal, stones, tones, dim=0.0):
    """A handful of broken pieces, for the bag: each cut by planes, the light on its upper left."""
    from solid import seen
    B = [(cx, cy, V.crisp(U.body(sd, r, h))) for (cx, cy, sd, r, h) in stones]; P = [U.body(sd, r, h) for (_, _, sd, r, h) in stones]
    f = lambda x, y, z: np.maximum(np.min(np.stack([g(x - cx, y - cy, z)[0] for (cx, cy, g) in B]), 0), -z)
    def dress(x, y, z, n):
        D_ = np.stack([g(x - cx, y - cy, z)[0] for (cx, cy, g) in B]); w = D_.argmin(0); t = np.zeros(x.shape, np.float32)
        for k, ((cx, cy, g), b) in enumerate(zip(B, P)): d = g(x - cx, y - cy, z)[1]; t = np.where(w == k, 1.1 * U.tones_of(b, x - cx, y - cy, z, d, k), t)
        o = np.sort(D_, 0); return np.where((o[1] - o[0] < 0.5) if len(B) > 1 else False, -1.6, t)
    return seen(f, 22, 16, 5, 14, [tones], dress, fine=4, base=1.5 - dim, sun=3.4 - 0.5 * dim, fill=1.2, close=0.7, shade=0.45, stride=0.6, steps=120)


def drawn(rows, **c):
    from kit import Sheet, hexc
    s = Sheet(16, 16); s.rows(0, (16 - len(rows)) // 2, [r.ljust(16, ".") for r in rows], {k: hexc(v) for k, v in c.items()}); return s


# A lodestone, iron standing on it like hair; and the seven gems, cut.
LODE = ("....i..i........", "...i.55..i......", "....5442.i......", "..i54432i.......", "...5443221......", "..544432221.i...", ".54444322221....", "i.3331111100..i.", "...33111100.....", "..i.331100..i...", ".....310...i....", "...i..0..i......")
def gem(n, wide, high, tones, turn=0.0, point=0.0, smooth=False, onto=None, at=(8.0, 8.0)):
    """A cut stone seen from above: a flat face in the middle, `n` facets round it, each one tone by which way it looks; `point` draws its lower end out to a drop. `smooth`: a round one, polished, with a soft light in it."""
    from kit import Sheet
    q = [np.array([int(c[i:i + 2], 16) for i in (0, 2, 4)], np.float32) for c in tones.split()]; s = onto or Sheet(16, 16)
    for j in range(16):
        for i in range(16):
            x, y = (i + 0.5 - at[0]) / wide, (j + 0.5 - at[1]) / high
            if point and y < 0: x *= 1 + point * -y * 1.4
            th = np.degrees(np.arctan2(y, x)) - turn; k = int(np.floor(th / (360.0 / n))); mid = np.radians((k + 0.5) * 360.0 / n + turn); r = (x * np.cos(mid) + y * np.sin(mid)) / np.cos(np.pi / n) if not smooth else np.hypot(x, y)
            if r > 1: continue
            up = -(0.62 * np.cos(mid) + 0.78 * np.sin(mid))
            if smooth: t = 2.7 - 1.5 * (0.6 * x + 0.8 * y) - 1.0 * (r > 0.86) + (1.6 if (x + 0.36) ** 2 + (y + 0.40) ** 2 < 0.075 else 0) + (0.9 if 0.5 < r < 0.8 and x > 0.2 and y > 0.1 else 0)
            elif r < 0.56: t = 3.5 if x + y < -0.1 else 2.9
            else: t = 2.25 + 2.1 * up
            s.on[j, i] = True; s.rgb[j, i] = q[int(np.clip(np.round(t), 0, 5))]
    if not smooth:                                                                                            # its star
        j, i = int(at[1] - 0.52 * high), int(at[0] - 0.42 * wide)
        for (dj, di) in ((0, 0), (0, 1), (1, 0)) if wide > 4.5 else ((0, 0),): s.rgb[j + dj, i + di] = q[5]
    return s


CUTS = dict(ruby=(8, 5.9, 5.9, 22.5), topaz=(6, 6.4, 5.8, 0.0), emerald=(8, 5.0, 6.6, 22.5), aquamarine=(8, 5.4, 6.6, 22.5, 0.55), sapphire=(12, 6.2, 6.2, 15.0), amethyst=(5, 6.6, 6.4, 54.0), moonstone=(24, 6.4, 5.2, 0.0, 0.0, True))
GEMS = dict(ruby="4a1026 8a1c3a c8324e ec6276 ffa0a6 fff0ee", topaz="5a3210 9a601a d8962a f6be4a ffe08a fffbe6", emerald="0e4030 1a7448 30a866 64d68e acf4b8 f0fff2", aquamarine="104454 1c7c90 36b0bc 76dcd8 bcf8ec f4fffe", sapphire="16246a 2648a8 4278dc 7eaaf6 bedaff f6faff", amethyst="34186a 5e2e98 8e50cc b888ec e0c0ff fcf6ff", moonstone="56567a 8688aa b2b8d2 d8e0f0 f2f8ff ffffff")


def bar(metal):
    import export_ores as X
    X.STUFF.update(iron=R("2a2830", "42424e", "5e606e", "80848f", "a8acb4", "d2d4d6", "f6f4ee"), steel=R("1e2a44", "34486c", "557298", "82a2c4", "b2cee4", "e0f2fa", "ffffff")); return X.bar(metal)


def hot(t=0.0):
    """The furnace the owner chose, with a bellows beside it: the same, and its fire white."""
    was = FS.STUFF["molten"], FS.STUFF.get("ember"); FS.STUFF["molten"] = STUFF["white"]
    try: return FS.furnace(t)
    finally: FS.STUFF["molten"] = was[0]


def ring(stone, metal, cut):
    """A ring seen a little from above, its stone toward us at the top: the band is round and has its light on the upper left, its inside dark; the stone sits in a collar of the metal."""
    from kit import Sheet
    m = [np.array([int(c[i:i + 2], 16) for i in (0, 2, 4)], np.float32) for c in metal.split()]; s = Sheet(16, 16); cx, cy = 8.0, 10.2
    for j in range(16):
        for i in range(16):
            x, y = i + 0.5 - cx, j + 0.5 - cy; r = np.hypot(x, y); d = (r - 4.2) / 1.35
            if abs(d) > 1: continue
            up = -(0.62 * x + 0.78 * y) / max(r, 0.1); t = 2.5 + 1.9 * up * d + 0.8 * up if y < 3.2 or d > -0.2 else 3.6
            s.on[j, i] = True; s.rgb[j, i] = m[int(np.clip(np.round(t), 0, 5))]
    n, w, h, *more = cut; k = 4.0 / max(w, h); w, h = w * k, h * k
    gem(n, w + 0.95, h + 0.95, " ".join(metal.split()[i] for i in (0, 1, 1, 3, 4, 5)), *(more + [0.0, 0.0, False][len(more):]), onto=s, at=(8.0, 4.9))
    gem(n, w, h, stone, *(more + [0.0, 0.0, False][len(more):]), onto=s, at=(8.0, 4.6)); return s


BANDS = dict(copper="4a1c28 7e3230 b4522f e08a4c fcc088 fff0d8", bronze="4d3024 7a5028 b08434 d8b050 f6e09a fffae0", iron="26262e 484a56 72767f a0a6ae d0d4d8 ffffff", steel="1e2a44 3c5476 6a8cb0 a2c2dc d8eefa ffffff")
COMPASS = (".....mmmmm......", "...mmwwwlmmm....", "..mwwccccclmd...", ".mwcccrccccldd..", ".mwccrrcccccd...", "mwcccrrccccccd..", "mwcccrrbccccld..", "mlcccccbbcccld..", "mlccccccbbccld..", ".mlccccccbccd...", ".mdlccccccldd...", "..mdlllllldd....", "...ddddddddd....", ".....ddddd......")
CHARM = ("......sss.......", ".....s...s......", "....s.....s.....", "....s.....s.....", ".....s...s......", "......mlm.......", ".....m543m......", "....m54432m.....", "...m5443221m....", "...m4432211m....", "....m22110m.....", "..i..m110m..i...", ".....i.m........", "...i.....i......")
SAYS = dict(ruby=("copper", "Ruby ring", "Whatever you fell", "gives a little health back."), topaz=("bronze", "Topaz ring", "Every fifth stroke of", "a pick counts twice."), emerald=("bronze", "Emerald ring", "What you gather comes", "in larger handfuls."), aquamarine=("iron", "Aquamarine ring", "Water does not slow you,", "and mends you a little."),
            sapphire=("steel", "Sapphire ring", "Glow comes back", "half as fast again."), amethyst=("steel", "Amethyst ring", "Ore behind the rock near", "you shines through it."), moonstone=("iron", "Moonstone ring", "Your own light reaches farther,", "and is white as the moon."))


def made(out, k=9):
    """What gems and lodestone become, and what each would do."""
    from PIL import Image, ImageDraw, ImageFont
    F1 = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 30); F2 = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", 25); cell = 18 * k; rows = []
    for n, (metal, name, one, two) in SAYS.items(): rows.append((ring(GEMS[n], BANDS[metal], CUTS[n]), name, one, two))
    rows.append((drawn(CHARM, **dict(zip("012345", ("#1c1c28", "#2a2b3e", "#3d4058", "#565b7c", "#8289b0", "#d6defa")), i="#9aa2b8", s="#b89868", m="#a0683c", l="#f0c080")), "Lodestone charm", "What lies on the ground", "comes to you from far off."))
    rows.append((drawn([r.replace(" ", ".") for r in COMPASS], m="#a86a34", w="#fff0c0", l="#e8b860", d="#6a3c24", c="#f4ead2", r="#d2464a", b="#5a6488"), "Compass", "Points home, or to what", "you have marked on the map."))
    im = Image.new("RGB", (760, 70 + len(rows) * (cell + 12)), (40, 37, 56)); d = ImageDraw.Draw(im); d.text((22, 16), "Made of gems and lodestone", font=F1, fill=(244, 236, 220))
    for i, (s, name, one, two) in enumerate(rows):
        y = 66 + i * (cell + 12); d.rounded_rectangle((22, y, 22 + cell - 1, y + cell - 1), 10, fill=(62, 58, 84)); p = np.zeros((16, 16, 4), np.uint8); p[..., :3] = np.clip(s.rgb[:16, :16], 0, 255); p[..., 3] = s.on[:16, :16] * 255; q = Image.fromarray(p).resize((16 * k, 16 * k), 0); im.paste(q, (22 + k, y + k), q)
        d.text((22 + cell + 22, y + 26), name, font=F1, fill=(244, 236, 220)); d.text((22 + cell + 22, y + 70), one, font=F2, fill=(188, 180, 194)); d.text((22 + cell + 22, y + 102), two, font=F2, fill=(188, 180, 194))
    im.save(out)


def bag():
    """What lies in the bag of all this."""
    coal = R("14151d", "1e202c", "2b2e40", "3c4058", "6a7294", "b8c4e6", "ffffff"); rust = R("2a161a", "4a2522", "6e382a", "935032", "bb7a52", "e2b48c", "fbeeda")
    out = [("Coal", lumps_of("coal", [(-3.4, -0.6, 7, 4.8, 7.0), (3.8, 0.0, 40, 3.8, 5.0), (0.8, 1.6, 13, 2.6, 3.0)], coal, 1.3)), ("Iron ore", lumps_of("iron", [(-2.6, -0.4, 16, 5.4, 7.4), (4.2, 0.6, 31, 3.4, 4.4)], rust, 0.7)), ("Iron", bar("iron")), ("Steel", bar("steel")), ("Lodestone", drawn(LODE, **dict(zip("012345", ("#1c1c28", "#2a2b3e", "#3d4058", "#565b7c", "#8289b0", "#d6defa")), i="#9aa2b8")))]
    return out + [(n.capitalize(), gem(*CUTS[n][:3], v, *CUTS[n][3:])) for n, v in GEMS.items()]


if __name__ == "__main__":
    from PIL import Image, ImageDraw, ImageFont
    if len(_B) > 1 and _B[1] == "made": made(_B[0]); sys.exit()
    out, k = _B[0], int(_B[1]) if len(_B) > 1 else 10
    F1 = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 30); F2 = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", 23); wide = 1180
    im = Image.new("RGB", (wide, 1290), (40, 37, 56)); d = ImageDraw.Draw(im)
    def show(s, x, y, k, w, h, foot):
        p = np.zeros((h, w, 3), np.float32); p[:] = (108, 104, 134) if foot else (62, 58, 84); ys, xs = np.nonzero(s.on)
        if foot: a, b = ys - s.oy + h - 3, xs - s.ox + w // 2
        else: a, b = ys - ys.min() + (h - (ys.max() - ys.min() + 1)) // 2, xs - xs.min() + (w - (xs.max() - xs.min() + 1)) // 2
        ok = (a >= 0) & (a < h) & (b >= 0) & (b < w); p[a[ok], b[ok]] = s.rgb[ys[ok], xs[ok]]; im.paste(Image.fromarray(np.clip(p, 0, 255).astype(np.uint8)).resize((w * k, h * k), 0), (x, y))
    d.text((24, 18), "At the smithy: each on one tile", font=F1, fill=(244, 236, 220))
    for i, (s, name, says) in enumerate(((FS.furnace(0.1), "Your furnace", "as it is"), (hot(0.1), "with a bellows", "beside it: white"), (bellows(0.0), "The bellows", "goes up"), (bellows(0.5), "", "and down"), (bench(), "Jeweller's bench", "for rings, charms"))):
        x = 24 + i * 228; show(s, x, 66, 9, 24, 34, True); d.text((x + 2, 380), name, font=F2, fill=(244, 236, 220)); d.text((x + 2, 408), says, font=F2, fill=(184, 176, 190))
    d.text((24, 468), "In the bag", font=F1, fill=(244, 236, 220))
    for i, (name, s) in enumerate(bag()):
        x, y = 24 + (i % 5) * 228, 516 + (i // 5) * 256; show(s, x, y, 11, 18, 18, False); d.text((x + 99, y + 214), name, font=F2, fill=(214, 206, 214), anchor="mm")
    im.save(out)
