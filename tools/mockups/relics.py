# The twelve swords there is only one of, as they lie in the hand (decision 0238; the owner, 30 December: "make better and more clean semi 3D"): solid things (blades.py), of the make their pictures in the bag have (bagswords.py). Each has one blade of clear planes, one thing of its own in its outline and one spot of
# another colour. In the hand they are little longer than an ordinary sword, so that they suit whoever carries them; how far they reach is seen in the stroke, where the blade is drawn out (swings.py).
#
#   python3 -W ignore tools/mockups/relics.py out.png "title" "0,1,2" [k]

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from blades import Sword  # noqa: E402

LEATHER = "#3a2222 #5a3626 #80502e #a8713c #cc9a58 #ecca8c"; GOLD = "#6a421c #9c6a24 #d09a34 #f2c650 #ffe48c #fff8d0"; SILVER = "#4c5478 #7480a6 #a2aecc #ccd6ea #ecf2fc #ffffff"


def swept(s, stuff, t=9.6, wide=5.6, up=3.6, r=1.35):
    """A guard whose ends are drawn up toward the point."""
    for k in (-1, 1): s.tube(((0, t), (wide * 0.62 * k, t - 0.2), (wide * k, t + up * 0.45), (wide * 1.02 * k, t + up)), (r, r * 0.92, r * 0.5), stuff)


def horns(s, stuff, t=9.8, wide=5.4, r=1.35):
    """One whose ends curl back over the hand."""
    for k in (-1, 1): s.tube(((0, t), (wide * 0.62 * k, t + 0.8), (wide * k, t - 0.4), (wide * 0.86 * k, t - 3.0)), (r, r * 0.95, r * 0.55), stuff)


def old_stone():
    s = Sword(40, 5.6, stone="#46415a #68627e #918ba6 #bab4ca #dedaea #ffffff", sign="#3aa88c #58cca8 #7ce8c4 #a6fbdc #d8fff2 #f6fffa*", moss="#2f5230 #467c34 #68a63c #94d052 #bee66c #e2f69c", rope=LEATHER)
    s.blade(((11, 5.0), (12.4, 5.6), (34.0, 5.2), (34.2, 0)), ((11, "stone"),), right=((11, 5.0), (12.4, 5.6), (37.6, 4.9), (39.6, 1.0)), lean=0.62, flat=2.0, edge=1.2, steep=1.5)
    s.put((s.stuff >= 0) & (s.T > 38.2 + 0.62 * (s.X - 4.6) - 1.6), "stone", -0.3, 1.0)                                   # where it broke
    for t, rows in ((16.6, ("x.x", ".x.", "x.x")), (23.2, ("xxx", "x.x", "x.x")), (29.8, (".x.", "xxx", ".x."))):
        for j, row in enumerate(rows):
            for i, c in enumerate(row):
                if c == "x": s.flat((np.abs(s.X - (i - 1) * 1.2) <= 0.62) & (np.abs(s.T - (t + (1 - j) * 1.35)) <= 0.70), "sign")
    s.grip(1.8, 8.6, "rope", "rope", 1.55, 2.6); s.tube(((-6.4, 9.9), (0, 10.3), (6.4, 9.9)), (1.7, 2.2, 1.7), "stone"); s.gem(0, 10.2, 1.4, "sign"); s.ball(0, 1.6, 2.1, "stone")
    for x, t, q in ((-5.0, 12.6, 2.0), (-5.7, 15.4, 1.7), (-3.4, 11.6, 1.5)): s.ball(x, t, q, "moss")
    return s


def ravens_quill():
    s = Sword(37, 5.2, vane="#282258 #3e3788 #5a52b0 #7c75d6 #a49ef2 #dcdaff", ink="#3c50e0 #5468ff #7c94ff #a8beff #d4e0ff #ffffff*", shaft="#8c86bc #b0abd8 #d2ceee #ebe8fb #ffffff #ffffff", gold=GOLD, eye="#6c1424 #a4242e #dc3a3c #fa6c50 #ffac90 #fff0e0", grip="#2a1c30 #43294a #62406a #8a6094 #b48cc0 #dcbce6")
    ax = lambda T: 2.6 * np.sin(np.clip((T - 9) / 34, 0, 1) * np.pi)
    s.blade(((9.6, 1.4), (12, 3.2), (16, 4.0), (24, 4.0), (31, 2.6), (36.4, 0.2)), ((9.6, "vane"), (31, "ink")), axis=ax, right=((9.6, 1.4), (12, 3.6), (16, 4.6), (24, 4.6), (31, 3.0), (36.4, 0.2)), lean=0.52, edge=0.9, steep=1.3)
    q = s.X - ax(s.T)
    for t, side in ((18.6, 1), (24.0, -1)): s.stuff[(np.abs(s.T - (t + 0.9 * np.abs(q))) < 0.22 + 0.15 * np.abs(q)) & (q * side > 1.5)] = -1                      # where the vane has come apart
    s.tube([(ax(np.array(t)), t) for t in np.linspace(10, 32, 10)], (0.95, 0.85, 0.6), "shaft"); s.grip(1.6, 8.4, "grip", "grip", 1.35, 2.4); swept(s, "gold"); s.ball(0, 9.8, 2.2, "gold"); s.gem(0, 9.8, 1.2, "eye"); s.ball(0, 1.5, 1.8, "vane"); return s


def gulper():
    s = Sword(35, 5.2, jelly="#1f6438 #35904a #54b456 #80d864 #b4f084 #ecffc8", core="#6f9c84 #96bea6 #bcdcc8 #dcf2e2 #f4fff6 #ffffff", gold=GOLD, wood=LEATHER)
    s.blade(((10.4, 2.6), (12.4, 4.0), (22, 4.6), (28, 3.8), (32.4, 2.0), (34.6, 0.2)), ((10.4, "jelly"),), lean=0.55, flat=0.5, edge=1.3, steep=1.2)
    s.tube(((3.4, 19.0), (5.2, 17.6), (5.6, 15.4)), (1.7, 1.25, 1.15), "jelly", 0.9)                                             # one drop that runs, on the side that hangs
    s.put((s.T >= 11) & (s.T <= 28.4) & (np.abs(s.X + 0.2) <= np.interp(s.T, (11, 23, 28.4), (1.25, 1.25, 0.1))), "core", np.where(s.X < -0.2, -0.6, 0.6)); s.ball(2.5, 24.6, 1.7, "gold"); s.flat(np.hypot(s.X - 2.5, s.T - 24.6) <= 0.8, "gold")
    s.grip(1.6, 8.4, "wood", "wood", 1.45, 2.4); horns(s, "gold"); s.ball(0, 10.0, 2.0, "gold"); s.flat(np.hypot(s.X, s.T - 10.0) <= 0.8, "wood"); s.ball(0, 1.5, 1.9, "gold"); return s


def wardens_lamp():
    s = Sword(37, 5.2, iron="#34324e #4e4c6c #706e92 #9a98ba #c6c5de #f4f4ff", glass="#d8782c #f49a34 #ffc24a #ffe07c #fff4bc #ffffff*", grip="#2a2438 #43395a #625680 #887aa8 #b4a6d0 #dcd2f0")
    s.blade(((10.2, 3.6), (12, 4.2), (30.4, 3.6), (34, 1.9), (36.6, 0.2)), ((10.2, "iron"),), lean=0.70, edge=1.0, steep=1.4)
    pane = (np.abs(s.X) <= 1.75) & (s.T >= 13.4) & (s.T <= 31.0); m = np.abs(s.T - 22) / 9; s.put(pane, "glass", 0.9 * np.sign(s.X) * (np.abs(s.X) > 0.9), 1.5 * (m > 0.72)); s.flat(pane & (np.abs(s.X) <= 0.9) & (m <= 0.72), "glass")
    for t in (18.2, 25.8): s.put((np.abs(s.X) <= 2.4) & (np.abs(s.T - t) <= 0.55), "iron", np.sign(s.X) * 0.3)                                                    # two bands round the glass
    s.grip(1.6, 8.4, "grip", "grip", 1.35, 2.4); swept(s, "iron"); s.ball(0, 9.8, 2.0, "iron"); s.flat(np.hypot(s.X, s.T - 9.8) <= 1.0, "glass"); s.glass(0, 1.6, 1.8, "glass"); return s


def fifth_ember():
    s = Sword(38, 5.4, char="#33222a #4a3239 #66474f #846269 #a8868b #d2b8b2", hot="#d8482a #f06a2c #ff9434 #ffbc4c #ffe07c #fffad8*", gold="#5a3020 #874a28 #bc7636 #e4a450 #fbd084 #fff2c8", grip=LEATHER)
    s.blade(((10.4, 3.0), (12.4, 4.2), (26, 4.2), (33, 2.6), (37.6, 0.2)), ((10.4, "char"),), lean=0.55, edge=1.0, steep=1.4)
    r = np.interp(s.T, (10.4, 12.4, 26, 33, 37.6), (3.0, 4.2, 4.2, 2.6, 0.2)); on = s.stuff >= 0; s.put(on & (s.X > r - 1.5) & (s.T > 12), "hot", 0.5, 0.0); s.flat(on & (s.X > r - 0.75) & (s.T > 13), "hot"); s.flat(on & (s.T > 34.4), "hot")   # the edge that still burns
    for t in (18.0, 25.4): s.flat((np.abs(s.T - (t - 0.8 * s.X)) <= 0.62) & (s.X < 2.4) & (s.X > -2.6) & on, "hot")                                                    # two cracks the fire has got into
    s.grip(1.6, 8.6, "grip", "grip", 1.45, 2.4); horns(s, "gold", 10.0); s.ball(0, 10.2, 2.1, "gold"); s.flat(np.hypot(s.X, s.T - 10.2) <= 1.0, "hot"); s.ball(0, 1.6, 1.9, "hot"); return s


def geode_heart():
    s = Sword(35, 5.4, gem="#48288c #6838b4 #8c54dc #b482f8 #dcbcff #fff4ff", rose="#a43c9c #cc58b8 #f084d0 #ffaee2 #ffd6f2 #ffffff", rock="#3a3850 #55536e #7a7894 #a4a2bc #d0cee2 #f4f4ff", ice="#2c7cb4 #44a4dc #74d0f4 #aceaff #e0faff #ffffff", grip="#2c2a3c #46445a #66647e #8c8aa6 #b8b6ce #e0e0f0")
    s.blade(((11, 3.4), (13, 4.2), (27, 4.0), (34.6, 0.1)), ((11, "gem"), (30, "rose")), lean=0.78, flat=0.9, edge=0.0)
    for x, t, w in ((-6.4, 14.6, 1.5), (6.4, 14.6, 1.5)): s.shard(x * 0.72, 10.6, x, t, w, "ice")
    s.grip(1.8, 9.0, "grip", "grip", 1.4, 2.4); s.tube(((-5.4, 10.2), (0, 10.8), (5.4, 10.2)), (1.7, 2.3, 1.7), "rock"); s.gem(0, 10.8, 1.3, "gem"); s.ball(0, 1.7, 1.9, "rock"); s.flat(np.hypot(s.X, s.T - 1.7) <= 0.8, "ice"); return s


def starfall():
    s = Sword(38, 5.2, night="#161c52 #1f2a7c #2c3fa6 #4460d0 #7494f4 #c4dcff", dusk="#22309a #3148c0 #4a6ae4 #7298ff #a8c8ff #e4f2ff", dawn="#4a70e4 #6890f8 #90b8ff #bcdaff #e2f2ff #ffffff", star="#ffe48a #ffe99c #fff0b8 #fff8d8 #ffffff #ffffff*", silver=SILVER, gold=GOLD, grip="#1c2050 #2c3476 #44509e #6c7cc8 #9cacf0 #d0dcff")
    s.blade(((10.2, 2.2), (13, 3.4), (22, 4.0), (30, 3.0), (37.6, 0.1)), ((10.2, "night"), (20, "dusk"), (29, "dawn")), lean=0.60, edge=0.9, steep=1.4)
    for x, t in ((-1.6, 15.6), (1.8, 19.4), (-0.6, 23.6), (1.4, 27.8)): s.flat((np.abs(s.X - x) <= 0.6) & (np.abs(s.T - t) <= 0.6), "star")
    s.star(0.2, 21.4, 2.1, "star")
    s.grip(1.6, 8.4, "grip", "grip", 1.35, 2.4); swept(s, "silver", wide=6.0, up=4.2); s.ball(0, 9.8, 2.1, "gold"); s.flat(np.hypot(s.X, s.T - 9.8) <= 0.9, "star"); s.ball(0, 1.5, 1.8, "gold"); return s


def tidecutter():
    s = Sword(35, 5.0, sea="#175468 #23808e #38a8ac #64d2c4 #a4eedc #e8fff6", foam="#74dccc #a4eee0 #ccfaf0 #e8fff8 #ffffff #ffffff", gold=GOLD, grip="#4a1828 #762438 #a83a48 #d8605c #f49888 #ffd8c8", pearl="#8c80ac #b4a8cc #d8cee6 #f0eaf8 #ffffff #ffffff")
    ax = lambda T: -5.2 * np.clip((T - 10) / 25, 0, 1) ** 2 + 1.0 * np.sin(np.clip((T - 10) / 25, 0, 1) * np.pi); l = ((9, 1.9), (13, 2.6), (24, 3.4), (30, 2.9), (34.6, 0.1))
    s.blade(l, ((9, "sea"),), axis=ax, lean=0.60, edge=0.8, steep=1.3); w = np.interp(s.T, *zip(*l)); q = s.X - ax(s.T); s.put((s.stuff == 0) & (q > w - 1.3), "foam", 0.6)                                 # foam along its edge
    s.grip(1.8, 8.2, "grip", "grip", 1.35, 2.4); s.tube(((-4.4, 9.4), (0, 9.0), (3.4, 9.0)), (1.0, 1.4, 1.2), "gold"); s.tube(((3.0, 9.0), (5.6, 7.4), (5.4, 4.0), (2.4, 1.6), (0, 1.4)), (1.25, 1.15, 0.9), "gold"); s.ball(0, 1.4, 1.7, "pearl"); return s


def petalfall():
    s = Sword(36, 5.0, pink="#a83a70 #d05c90 #f088b0 #ffb0cc #ffd6e6 #ffffff", petal="#d0608c #ec84a8 #ffaac6 #ffcadc #ffe6f0 #ffffff", gold=GOLD, grip="#4a1430 #741e44 #a03058 #cc5478 #f08ca4 #ffc8d4")
    ax = lambda T: -3.6 * np.clip((T - 10) / 26, 0, 1) ** 2 + 1.4 * np.sin(np.clip((T - 10) / 26, 0, 1) * np.pi); s.blade(((9, 1.7), (14, 2.1), (28, 2.0), (35.6, 0.1)), ((9, "pink"),), axis=ax, lean=0.62, edge=0.0)
    s.grip(1.4, 8.4, "grip", "gold", 1.3, 2.6)
    for k in range(5): a = np.radians(90 + 72 * k); s.ball(3.0 * np.cos(a), 9.8 + 3.0 * np.sin(a), 2.15, "petal", 1.0)
    s.ball(0, 9.8, 1.5, "gold"); s.ball(0, 1.3, 1.5, "gold"); return s


def honeysting():
    s = Sword(36, 5.4, amber="#9c4c14 #cc781c #f0a02c #ffca50 #ffe894 #fffbe0", needle="#3c2220 #54302a #7a4a38 #a4705a #c89c84 #ecd0bc", comb="#7a4418 #a4641e #d8902c #f8bc48 #ffe08c #fff8d8", honey="#e8962c #fcb43c #ffcc54 #ffe48c #fff6c8 #ffffff*", bee="#2c1c1a #44302a #64463a #8a6450 #b08a72 #d8b8a0", gold=GOLD)
    s.blade(((12, 3.0), (14.4, 3.4), (20, 2.7), (27, 1.4), (35.6, 0.35)), ((12, "amber"), (27.4, "needle")), lean=0.68, edge=0.0)
    # the bee it was: three stripes round what the hand holds
    s.tube(((0, 0.8), (0, 4.6), (0, 9.4)), (0.9, 2.3, 1.7), "gold"); s.put((s.stuff == s.names.index("gold")) & (((s.T + 0.2) % 3.0) < 1.45), "bee", np.clip(s.X / 2.2, -0.9, 0.9) * 1.4)
    # and a cell of comb
    dx, dt = np.abs(s.X), np.abs(s.T - 11.4); six = np.maximum(dt, dx * 0.866 + dt * 0.5); s.put(six <= 3.5, "comb", 1.3 * np.sign(s.X) * (dx > 1.6), 1.3 * np.sign(s.T - 11.4) * (dt > 2.0)); s.flat(six <= 2.2, "honey"); return s


def railcutter():
    s = Sword(38, 5.6, steel="#30384e #4c5872 #76849e #a2b0c8 #d0dcec #ffffff", brass="#4a3220 #70502c #a07838 #cca04c #ecc878 #fff0c0", glass="#e08c2c #f8ac38 #ffcc54 #ffe48c #fff8d0 #ffffff*", grip="#3a2222 #5a3230 #84443c #b0604c #d89070 #f4c4a0")
    s.blade(((10.6, 4.4), (12, 4.6), (36.4, 4.2), (36.6, 0)), ((10.6, "steel"),), right=((10.6, 4.4), (12, 4.6), (37.4, 4.2), (37.6, 0)), lean=0.55, edge=1.1, steep=1.5)
    g = (s.T > 13) & (s.T < 35.2); s.put(g & (np.abs(s.X) <= 1.5), "steel", np.where(s.X < 0, 1.5, -1.5)); s.put(g & (np.abs(s.X) <= 0.5), "steel", 0.0, 1.6)                                                     # the groove a rail has
    s.grip(1.8, 8.8, "grip", "grip", 1.5, 2.4); s.tube(((-6.0, 10.2), (0, 9.8), (6.0, 10.2)), (1.3, 1.8, 1.3), "brass"); s.ball(0, 10.4, 3.0, "brass"); s.glass(0, 10.4, 2.0, "glass"); s.ball(0, 1.6, 2.0, "steel"); return s


def whalebone():
    s = Sword(39, 5.6, bone="#8c7058 #b0947a #d4be9e #eedfc4 #fdf5e4 #ffffff", blue="#1f5480 #2f74a4 #4c9cc8 #7cc8ec #b4e6fc #ecfaff", sea="#2c9c9c #44bcb4 #5ce0d0 #90f4e4 #ccfff4 #ffffff*")
    ax = lambda T: -7.0 * np.clip((T - 12) / 27, 0, 1) ** 1.8 + 2.4 * np.sin(np.clip((T - 10) / 28, 0, 1) * np.pi)
    s.tube([(float(ax(np.array(t))), t) for t in np.linspace(10, 37.4, 14)], (2.5, 3.0, 2.9, 2.2, 0.6), "bone", 0.92); s.grip(3.4, 9.0, "bone", "bone", 1.4, 3.0)
    s.tube(((-2.9, 9.9), (0, 10.3), (2.9, 9.9)), (1.6, 2.2, 1.6), "blue"); s.tube(((-3.0, 13.0), (0, 13.4), (3.2, 13.0)), (1.2, 1.7, 1.2), "blue"); s.gem(0, 11.6, 1.3, "sea")
    for k in (-1, 1): s.tube(((0, 3.6), (2.2 * k, 2.2), (4.4 * k, 0.6)), (1.5, 1.35, 0.5), "blue")                                                                                                                       # and a whale's tail
    return s


ALL = [("Old Stone's Tooth", old_stone), ("The Stranger's Quill", ravens_quill), ("Gulper", gulper), ("Warden's Lamp", wardens_lamp), ("Fifth Ember", fifth_ember), ("Geode Heart", geode_heart), ("Starfall", starfall), ("Tidecutter", tidecutter), ("Petalfall", petalfall), ("Honeysting", honeysting),
       ("Railcutter", railcutter), ("Whalebone", whalebone)]


def sheet(out, title, only=None, k=5, angles=(0, 45, 90, 135, 180, 225, 270, 315)):
    """Each turned eight ways, as the light finds it."""
    import glob
    from PIL import Image, ImageDraw, ImageFont
    F = lambda n: ImageFont.truetype(glob.glob("/usr/share/fonts/**/DejaVuSans-Bold.ttf", recursive=True)[0], n); pick = [ALL[i] for i in only] if only else ALL; n = 62; im = Image.new("RGB", (len(angles) * n * k + 10, 44 + len(pick) * (n * k // 1)), (92, 84, 90)); d = ImageDraw.Draw(im); d.rectangle((0, 0, im.width, 40), fill=(26, 24, 32)); d.text((10, 7), title, fill=(244, 220, 160), font=F(22))
    for j, (name, f) in enumerate(pick):
        s = f()
        for i, a in enumerate(angles):
            q, far = s.seen(np.radians(a)); c = n // 2; x0, y0 = c - far - int(round(12 * np.cos(np.radians(a)))), c - far - int(round(12 * np.sin(np.radians(a)))); p = Image.fromarray(q, "RGBA").resize((q.shape[1] * k, q.shape[0] * k), 0); im.paste(p, (5 + (i * n + x0) * k, 44 + (j * n + y0) * k), p)
        d.text((8, 46 + j * n * k), name, fill=(255, 240, 210), font=F(15))
    im.save(out); print(im.size)


if __name__ == "__main__": sheet(sys.argv[1], sys.argv[2], [int(v) for v in sys.argv[3].split(",")] if len(sys.argv) > 3 and sys.argv[3] else None, int(sys.argv[4]) if len(sys.argv) > 4 else 5)
