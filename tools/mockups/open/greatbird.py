# The bird of the rift (milestone 31; the owner, 30 December 2026: "LOVE the rift - maybe have eggs - if you touch you summon a boss bird - start seing shadow, then it appears for real"). She is built feather by feather, as she is in the air over somebody, and her shadow is hers: the same feathers, straight down.
#
#   python3 -W ignore tools/mockups/open/greatbird.py out.png

import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
import swift  # noqa: E402
from space import Limb, Round, Stuff  # noqa: E402

STUFF = {
    "blue": Stuff("#1f2c4c #2c4470 #40639a #5f8ac0 #8cb4dc #bcd8ee", .9, 4.0, 1.1, 1.3, .9), "deep": Stuff("#1a2340 #25345c #344c7e #4a6aa2 #6c90c2", .9, 3.7, 1.0, 1.2, .9), "white": Stuff("#8494ac #b0bece #d8e2ea #f4f8fa #ffffff", 1.0, 3.2, .9, 1.0, .5), "tip": Stuff("#171c34 #222c4c #324066", .9, 1.8, .7, .8, .5),
    "gold": Stuff("#7a4a24 #b4782c #e4ac40 #fcd870 #fff2b8", 1.0, 3.3, .9, 1.0, .3), "eye": Stuff("#ffcf4a #fff2b0", .5, .6, .1, .1, .1, shines=True), "dark": Stuff("#141828 #20263c", .4, .6, .2, .2, .1), "claw": Stuff("#3c3440 #5c505c #84767c", .9, 2.2, .8, .9, .3),
}


def feather(p, way, long, wide, of="blue", fall=.0, own=.5, band=None, z=0.):
    """One feather from its root: flat, a little hollow, its end dark; `band`: where along it there is a white bar."""
    d = np.array([math.cos(way) * math.cos(fall), math.sin(way) * math.cos(fall), -math.sin(fall)]); c = np.array(p, float) + d * long / 2 + (0, 0, z); marks = [("tip", lambda q, n: q[:, 0] > .70)]
    if band is not None: marks.append(("white", lambda q, n: np.abs(q[:, 0] - band) < .13))
    return Round(c, long / 2, wide, .95, yaw=way, pitch=fall, of=of, own=own, marks=marks)


def bird(up=0.):
    """On the wing, her head toward us. up: how high her wings are (-1 to 1)."""
    S = []; z = 30.; rng = random.Random(3)
    for d in (-1, 1):
        lift = 9 * up; a, b, c = np.array([d * 7, 3, z + 3]), np.array([d * 27, 10, z + 8 + lift]), np.array([d * 50, 3, z + 9 + 1.9 * lift]); S += [Limb(a, b, 3.2, 2.6, of="blue", own=.5), Limb(b, c, 2.6, 1.8, of="blue", own=.5)]
        side = lambda w: w if d > 0 else math.pi - w
        for i in range(9):                                                   # the long ones at the end of it, spread like fingers
            t = i / 8; w = .46 - 1.72 * t; S.append(feather(c + (d * (1.5 - 5 * t), -2 * t, -1.2 - .25 * i), side(w), 43 - 11 * t, 3.5, "deep", .05, .3 + .5 * (i % 2), .34))
        for i in range(12):                                                  # those of the arm
            t = i / 11; p = c + (b - c) * min(1, t * 1.9) if t < .53 else b + (a - b) * ((t - .53) / .47); S.append(feather(p + (0, -1, -2.2), side(-1.24 - .42 * t), 31 - 3 * t, 3.4, "deep", .05, .3 + .5 * (i % 2), .40))
        for i in range(13):                                                  # over them a row of shorter ones, and one of small ones
            t = i / 12; p = c + (b - c) * min(1, t * 1.9) if t < .53 else b + (a - b) * ((t - .53) / .47); S.append(feather(p + (0, 0, 1.0), side(-1.02 - .5 * t), 17, 3.1, "blue", .10, .3 + .5 * (i % 2)))
        for row, (n, fore, over, long, wide) in enumerate(((14, 1.4, 2.2, 11, 2.7), (16, 3.6, 3.0, 8, 2.3))):   # (down to its front edge, each row over the last)
            for i in range(n): t = (i + .5 * (row % 2)) / (n - 1); p = c + (b - c) * min(1, t * 1.9) if t < .53 else b + (a - b) * min(1, (t - .53) / .47); S.append(feather(p + (0, fore, over), side(-1.0 - .5 * t), long, wide, "blue", .16, .25 + .7 * (i % 2)))
    for i in range(9): w = -math.pi / 2 + (i - 4) * .155; S.append(feather((0, -12, z - 1 - abs(i - 4) * .3), w, 37 - 1.4 * abs(i - 4), 3.7, "deep", .06, .3 + .5 * (i % 2), .46))
    S += [Round((0, 0, z), 9.6, 18, 8.6, of="blue", own=.5), Round((0, 10, z + 2.4), 8.2, 9, 7.2, of="white", own=.5)]
    for r in range(5):
        for i in range(5 - r % 2): x = (i - (4 - r % 2) / 2) * 3.9; S.append(feather((x, 8 - r * 5.2, z + 8.6 - .05 * x * x - .4 * r), -math.pi / 2, 9, 2.6, "blue", .08, .3 + .6 * ((i + r) % 2)))
    S += [Round((0, 20.5, z + 5.0), 7.0, 7.6, 6.2, of="white", own=.6), Round((0, 17.4, z + 9.6), 5.4, 5.2, 2.8, of="blue", own=.6)]
    S += [Limb((0, 26, z + 4.0), (0, 31.5, z + 2.2), 3.0, 2.1, of="gold", own=.6), Limb((0, 31.5, z + 2.2), (0, 33.6, z - 2.2), 2.0, .7, of="gold", own=.4)]
    for i in range(5): w = -math.pi / 2 + (i - 2) * .34; S.append(feather(((i - 2) * 1.9, 16.6, z + 10.4), w, 15 - 1.6 * abs(i - 2), 1.9, "blue", -.38, .3 + .6 * (i % 2), .5))
    for d in (-1, 1): S += [Limb((d * 5.0, -4, z - 7), (d * 6.0, 2, z - 13), 2.3, 1.7, of="white", own=.3)] + [Limb((d * 6.0, 2, z - 13), (d * 6.0 + e * 3.0, 7, z - 15.5), 1.2, .5, of="claw", own=.5) for e in (-1, 0, 1)]
    return S


BOX = (-102, 103, -74, 34)


def picture(up=0.):
    S = bird(up); pic = swift.see(S, STUFF, BOX); pic = {k: v[:3] for k, v in pic.items()}
    # Her eyes, each a light under a dark brow.
    from space import K
    for d in (-1, 1):
        r, c = round(K * 25.6 - 36.6), d * 4 - (1 if d < 0 else 0)
        for dr, dc, s, t in ((0, 0, "eye", 1), (0, 1, "eye", 0), (-1, -1 if d < 0 else 0, "dark", 0), (-1, 0, "dark", 0), (-1, 1, "dark", 0), (-1, 2 if d > 0 else 1, "dark", 0)): pic[r + dr, c + dc] = (s, t, 0)
    return pic, S


def shadow(S):
    """What of the ground lies under her: {(row, column)}."""
    from space import K
    x0, x1, r0, r1 = -104, 105, -44, 34; sub = 2; C, R = np.meshgrid((np.arange((x1 - x0) * sub) + .5) / sub + x0, (np.arange((r1 - r0) * sub) + .5) / sub + r0); P = np.stack([C, R / K, np.zeros_like(C)], -1).reshape(-1, 3)
    for p in S: p.held = swift.balls(p)
    dark = swift.struck(S, P, np.array([0, 0, 1.]), .2).reshape(C.shape).reshape(r1 - r0, sub, x1 - x0, sub).mean((1, 3)) > .5; return {(int(r) + r0, int(c) + x0) for r, c in zip(*np.nonzero(dark))}


if __name__ == "__main__":
    from PIL import Image
    Z = 4; ims = []
    for up in (0., 1., -.8):
        pic, S = picture(up); im = Image.new("RGB", (210, 112), (122, 158, 74)); px = im.load()
        for (r, c), (s, t, w) in pic.items():
            if 0 <= c + 105 < 210 and 0 <= r + 76 < 112: px[c + 105, r + 76] = STUFF[s].tones[t]
        ims.append(im)
    pic, S = picture(0.); im = Image.new("RGB", (210, 84), (122, 158, 74)); px = im.load()
    for r, c in shadow(S): px[c + 105, r + 46] = (80, 108, 54)
    ims.append(im); H = sum(i.height for i in ims); out = Image.new("RGB", (210, H)); y = 0
    for i in ims: out.paste(i, (0, y)); y += i.height
    out.resize((out.width * Z, out.height * Z), 0).save(sys.argv[1]); print(out.size)
