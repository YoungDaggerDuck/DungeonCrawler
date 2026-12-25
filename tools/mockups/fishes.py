# What belongs to the fish of the game besides themselves (fish_forty.py draws those; decisions 0157 and 0159): each off a fire; the rods, the tackle and Birger's things, sculpted as all that belongs to the tavern is (sculpt.py), small for a slot of the bag and large for the book;
# Grandfather in oils and the ship's bell as they hang in the tavern. NAMES has every fish in the order of the game's own table (Content's Fishes), Grandfather last.
#
#   python3 -W ignore tools/mockups/fishes.py sheet.png            all the fish, small and large, raw and grilled
#   python3 -W ignore tools/mockups/fishes.py sheet.png gear       the things

import math
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import sculpt as S  # noqa: E402
from sculpt import ramp, seen  # noqa: E402
import fish_forty as F  # noqa: E402

F.all_of(); fish = F.fish; SMALL, LARGE, INK, WHITE = F.SMALL, F.LARGE, F.INK, F.WHITE

NAMES = ["mudwink", "lampfish", "pale-blindling", "reed-perch", "copperback", "moss-tench", "cloudlet", "sunscale", "dusk-eel", "saltnose", "little-sailor", "flatlet", "brook-needle", "blush-trout", "whistler", "gloomgill", "blind-cray", "pond-dragon", "ghost-koi", "black-moon",
         "puddle-jumper", "bumblefish", "reed-pike", "clover-carp", "parrotfin", "dawnray", "pinchling", "little-mare", "sulker", "lantern-jelly", "other-angler", "sword-duke", "old-first", "pebbleback", "homecomer", "silkfin", "starling", "moon-ray", "last-wish", "grandfather"]
GEAR = ["old-rod", "good-rod", "ships-bell", "whisker", "campfire", "sailors-knot", "cork-float", "sharp-hook", "lead-sinker", "silver-hook", "whisker-line", "landing-net", "rod-bell", "fishers-hat", "waders", "lucky-coin", "fish-soup", "fish-bowl", "birgers-rod"]

R = dict(
    tan=ramp("4c3428 705038 9a744a c29a64 dfbd86 f2dcb0 fdf2d8"), cream=S.CREAM, copper=ramp("4c2222 7a3626 ab5530 d47c40 f0a45a fbcb86 ffecc0"), blue=ramp("16264a 22406e 335f96 4a83ba 74aad6 a6cfec dcf0fa"), red=S.RED,
    wood=ramp("38202a 5a3430 84523a ad7848 cf9f62 e8c68c f8e6bc"), brass=S.BRASS, verdigris=ramp("24403e 345e58 4c8274 6ea690 9cc8ac cae4c8 f0f8ea"), iron=S.IRON, stone=ramp("3c3844 545062 726e80 9490a0 b6b2be d4d0d8 f0eef0"), ember=ramp("5a1a1c 98301c d8561e f88a2c ffbe48 ffe684 fffbd2"),
    old=ramp("201e26 322f34 4a4844 666456 868470 aaa892 d2d0ba"), steel=ramp("3c4660 566684 7a8ea8 a2b4c6 c8d6e0 e6eef2 ffffff"), silver=ramp("5a6890 7e90b4 a6b8d2 cad8e8 e6eff6 f8fcfe ffffff"), lead=ramp("30344a 464c64 626a82 8088a0 a2aabc c6ccd6 eaecee"), hum=ramp("1e5a5e 2c847c 4cb09a 7cd6b6 b2f0d0 dcfce8 ffffff"),
    olive=ramp("2e3428 444c34 616a42 828b56 a6ac72 cbce9a ecebc8"), rubber=ramp("22362e 30503e 446e50 5f8f64 84b07e b0cf9e deecc4"), dark=ramp("2c1a24 46282e 683c38 8e5644 b47a58 d8a67a f4d6aa"), soup=ramp("9a4c26 c66e30 e89a48 f8c26c fede98 fff0c4 fffae4"),
    glass=ramp("5a86a8 7eaac8 a4cbe0 c8e4f0 e4f4fa f8fdff ffffff"), water=ramp("1c5a7e 2a7ea2 42a4c0 6cc6d6 9ee2e6 ccf4f0 f0fffa"), gravel=ramp("6a5038 8e6e48 b2925e d2b47c e8d2a0 f6e8c4 fffaea"), leaf=ramp("1e4a3a 2c6e4a 48945a 70b86c 9cd688 c8eeb0 eefcdc"), gold=ramp("6a3a1c 9c6420 cf9428 f0bf3c fddf66 fff09c fffbd8"),
)


BROWN = ramp("2e1512 4c2417 74391e a05a2a c9843c e6ae58 f6d58c"); CHAR = (52, 28, 24)


def grilled(name, size=SMALL):
    """The same off a fire: browned, a grate's marks across it, a stick through it."""
    raw = fish(name, size); big = size / 16.0; lum = {k: 0.3 * t[0] + 0.59 * t[1] + 0.11 * t[2] for k, t in raw.items()}; lo, hi = np.percentile(list(lum.values()), [4, 96]); out = {}
    for (r, c), t in raw.items():
        if t in (INK, WHITE): out[(r, c)] = CHAR if t == INK else tuple(int(v) for v in BROWN[5]); continue
        v = np.clip((lum[(r, c)] - lo) / max(1, hi - lo), 0, 1); own = np.array(t, float); k = int(np.clip(round(1.4 + 4.2 * v), 1, 6)); out[(r, c)] = tuple(int(q) for q in BROWN[k] * 0.86 + own * 0.14)
    rows = [r for r, _ in out]; mid = (min(rows) + max(rows)) / 2; step = 4.0 * big; wide = 0.9 * big
    for (r, c), t in list(out.items()):
        if (c + 0.7 * (r - mid)) % step < wide and all((r + a, c + b) in out for a, b in ((-1, 0), (1, 0))): out[(r, c)] = tuple(int(v) for v in np.array(t, float) * 0.55 + np.array(CHAR, float) * 0.3)
    thick = max(1, int(round(0.9 * big))); y = int(round(mid)); wood = R["wood"]; n = size
    for c in range(0, n):
        for k in range(thick):
            if (y + k, c) not in out: out[(y + k, c)] = tuple(int(v) for v in wood[4 if k == 0 else 2])
    return out


def gear(name, size=SMALL):
    """What else has to do with fishing: the three rods, the bell of a ship, a whisker, a fire to sit at, the tackle, and what Birger gives."""
    big = size / 16.0; s = S.Sculpt(); f = S.Frame(big=big); g = lambda k=0.4: s.group(f, k); n = size; foot = int(round(14.4 * big)); extra = []
    if name in ("old-rod", "good-rod", "birgers-rod"):
        old, his = name == "old-rod", name == "birgers-rod"; wood = "wood" if old else "dark" if his else "copper"
        g(0.5); s.bent((-6.6, 0, 1.0, 0.95), (-1.0, 0, 8.6, 0.72), (6.0, 0, 13.2, 0.42), wood, tone=0.2 if old else 0.7)
        g(0.2); s.limb((-6.8, 0.3, 0.8, 1.25), (-4.4, 0.3, 4.4, 1.15), "tan" if old else "blue" if his else "red", tone=-0.4 if old else 0.0, tex=lambda p, _n, _a: np.where(np.mod((p[:, 0] + p[:, 2]) * 0.55 + 40, 1.0) < 0.36, -0.9, 0.2))
        if old:
            for x, z in ((-2.6, 6.8), (1.4, 10.5)): g(0.2); s.egg((x, 0.6, z), (0.95, 0.8, 0.95), "wood", tone=-0.6)
        else:
            for x, z, r in ((-3.6, 5.5, 1.2), (0.2, 9.6, 1.0), (3.6, 12.0, 0.8)): g(0.15); s.egg((x, 0.3, z), (r, 0.9, r), "silver" if his else "brass", tone=-0.4 if his else 0.7)
        g(0.2); s.disc((-1.7, 1.2, 5.4), 1.8, 1.1, "iron" if old else "silver" if his else "brass", tone=0.0 if old else -0.8 if his else 0.6, pitch=90); g(0.15); s.egg((-1.7, 2.3, 5.4), (0.7, 0.6, 0.7), "brass" if old else "blue" if his else "red", tone=0.6)
        d = dict(R); im, _ = seen(s, d, canvas=(n, n, foot, n // 2)); out = {(r + foot, c + n // 2): t for (r, c), t in im.items()}
        # The line from its tip, straight down, and the float at the end of it: red over white; the good one's blue.
        tip = min(out, key=lambda q: (q[0], -q[1])); cc = max(c for r, c in out if r <= tip[0] + 1); top = tip[0] + 1; float_ = int(round((8.4 if old else 8.0) * big))
        for r in range(top, float_): out[(r, cc)] = (206, 214, 226) if (r - top) % 3 else (236, 240, 246)
        S2 = S.Sculpt(); f2 = S.Frame(big=big); S2.group(f2, 0.3); S2.egg((0, 0, 2.0), (1.45, 1.45, 1.5), "cream", tone=0.6); S2.group(f2, 0.1); S2.egg((0, 0, 2.9), (1.5, 1.5, 1.1), "red" if old else "gold" if his else "blue", tone=1.0)
        im2, _ = seen(S2, d, canvas=(n, n, foot, n // 2))
        for (r, c), q in im2.items():
            if 0 <= c + cc < n: out[(r + float_ + int(round(3.6 * big)), c + cc)] = q
        return {k: v for k, v in out.items() if 0 <= k[0] < n and 0 <= k[1] < n}
    if name == "ships-bell":
        g(0.4); s.turned((0, 0, 0), [(0.6, 5.7), (1.8, 5.0), (4.0, 4.0), (7.6, 3.5), (9.6, 2.4), (10.6, 1.0)], "brass", tone=-1.0, tex=lambda p, _n, _a: np.where(np.sin(p[:, 0] * 1.7 + p[:, 2] * 0.9) > 0.55, -1.0, 0.1))
        g(0.5); s.turned((0, 0, 0), [(0.2, 5.9), (1.2, 5.75), (1.9, 5.0)], "verdigris", tone=0.6); g(0.4)
        for x, z, r in ((-2.8, 6.6, 1.0), (2.2, 8.0, 0.9), (1.6, 3.4, 1.0)): s.egg((x, 2.6, z), (r, 0.9, 0.8 * r), "verdigris", tone=0.6)
        g(0.2); s.ring((0, 0, 12.0), 1.5, 0.6, "verdigris", tone=0.8, pitch=90); g(0.2); s.egg((0, 3.2, -0.4), (1.2, 1.2, 1.1), "iron", tone=0.4)
    elif name == "whisker":
        g(0.6); s.bent((-6.2, 0, 1.2, 1.0), (-5.8, 0, 9.6, 0.9), (0.4, 0, 11.4, 0.66), "old", tone=0.6).bent((0.4, 0, 11.4, 0.66), (6.2, 0, 12.2, 0.52), (5.6, 0, 6.4, 0.36), "old", tone=0.8).bent((5.6, 0, 6.4, 0.36), (4.8, 0, 3.4, 0.3), (2.6, 0, 5.4, 0.22), "old", tone=0.9); g(0.3); s.egg((-6.2, 0, 1.0), (1.25, 1.2, 1.1), "tan", tone=0.2)
    elif name == "sailors-knot":
        rope = lambda p, _n, a: np.where(np.mod((p[:, 0] * 0.7 + p[:, 2]) * 0.62 + 40, 1.0) < 0.34, -0.9, 0.25)
        g(0.3); s.bent((-6.6, -0.8, 3.0, 1.05), (-1.0, -0.6, 2.0, 1.1), (3.6, -0.4, 6.4, 1.1), "tan", tone=-0.2, tex=rope).bent((3.6, -0.4, 6.4, 1.1), (6.2, 0.0, 9.4, 1.1), (3.2, 0.2, 11.6, 1.1), "tan", tone=0.0, tex=rope)
        g(0.3); s.bent((3.2, 0.2, 11.6, 1.1), (-0.6, 0.8, 12.4, 1.1), (-1.4, 1.2, 7.4, 1.1), "tan", tone=0.3, tex=rope).bent((-1.4, 1.2, 7.4, 1.1), (-1.6, 1.4, 2.4, 1.1), (1.8, 1.2, 2.6, 1.05), "tan", tone=0.2, tex=rope)
        g(0.3); s.bent((6.6, 0.6, 2.2, 1.05), (2.6, 1.8, 3.0, 1.1), (-1.0, 2.0, 6.0, 1.1), "red", tone=-0.1, tex=rope).bent((-1.0, 2.0, 6.0, 1.1), (-4.6, 1.8, 9.4, 1.1), (-4.4, 0.8, 11.4, 1.0), "red", tone=0.2, tex=rope); g(0.2); s.egg((-4.4, 0.6, 12.4), (1.2, 1.0, 0.9), "brass", tone=0.6)
    elif name == "campfire":
        for k in range(8): a = math.radians(22 + 45 * k); g(0.3); s.egg((5.6 * math.sin(a), 4.6 * math.cos(a), 0.8), (1.75, 1.5, 1.25), "stone", tone=0.1 * (k % 3))
        g(0.3); s.limb((-3.6, 1.2, 1.6, 0.95), (3.4, -1.2, 2.4, 0.9), "wood", tone=-0.2); g(0.3); s.limb((3.6, 1.4, 1.8, 0.95), (-3.2, -1.0, 2.6, 0.9), "wood", tone=0.1)
        g(0.8); s.egg((0, 0, 4.2), (2.9, 2.2, 3.0), "ember", tone=0.2).egg((-0.6, 0, 7.4), (1.8, 1.4, 2.6), "ember", tone=-0.2).egg((-1.0, 0, 10.2), (0.8, 0.7, 1.7), "ember", tone=-0.8).egg((1.8, 0, 6.6), (1.0, 0.9, 1.9), "ember", tone=-0.4); g(0.5); s.egg((0.1, 1.7, 3.6), (1.7, 1.2, 2.0), "ember", tone=2.2)
    elif name == "cork-float":
        g(0.3); s.limb((-3.4, 0, 1.0, 0.55), (3.6, 0, 13.6, 0.5), "wood", tone=0.4); q = S.Frame(at=(0, 0, 6.6 * big), axes=S.turn(0, 0, -29), big=big)
        s.group(q, 0.6); s.egg((0, 0, -1.2), (4.4, 4.2, 4.6), "cream", tone=0.4); s.group(q, 0.2); s.egg((0, 0, 1.4), (4.45, 4.3, 3.6), "red", tone=0.6); s.group(q, 0.2); s.ring((0, 0, -0.6), 4.35, 0.45, "cream", tone=1.4)
    elif name in ("sharp-hook", "silver-hook"):
        fine = name == "silver-hook"; of = "silver" if fine else "steel"
        g(0.6); s.bent((2.6, 0, 11.4, 0.75), (2.9, 0, 3.4, 0.95), (-0.8, 0, 2.0, 0.95), of, tone=0.4).bent((-0.8, 0, 2.0, 0.95), (-4.6, 0, 1.6, 0.9), (-4.4, 0, 7.6, 0.45), of, tone=0.6); g(0.3); s.limb((-4.3, 0.2, 6.6, 0.55), (-2.6, 0.4, 4.8, 0.25), of, tone=0.9)
        g(0.2); s.ring((2.6, 0, 12.9), 1.35, 0.55, of, tone=0.8, pitch=90)
        if fine: g(0.2); s.egg((2.75, 0.9, 7.2), (1.2, 0.8, 1.2), "blue", tone=1.6); g(0.2); s.ring((2.7, 0.6, 9.4), 0.9, 0.4, "gold", tone=0.8)
        else: g(0.2); s.limb((3.2, 0.4, 11.0, 0.7), (3.0, 0.4, 8.4, 0.7), "red", tone=0.3, tex=lambda p, _n, _a: np.where(np.mod(p[:, 2] * 0.8 + 40, 1.0) < 0.4, -0.9, 0.3))
    elif name == "lead-sinker":
        g(0.8); s.turned((0, 0, 0.4), [(0.0, 1.8), (1.0, 3.6), (3.0, 4.5), (5.4, 3.9), (8.2, 2.2), (10.2, 1.1)], "lead", tone=0.3); g(0.2); s.ring((0, 0, 12.0), 1.5, 0.55, "steel", tone=0.6, pitch=90); g(0.2); s.bent((0.4, 0.4, 13.2, 0.35), (2.6, 0.4, 14.6, 0.35), (5.4, 0.4, 12.4, 0.3), "cream", tone=0.6)
    elif name == "whisker-line":
        wound = lambda p, _n, _a: np.where(np.mod(p[:, 2] * 0.86 + 0.10 * p[:, 0] + 40, 1.0) < 0.34, -1.1, 0.3); g(0.3); s.turned((0, 0, 0.6), [(0.0, 4.8), (1.5, 4.8), (1.9, 3.0)], "wood", tone=0.2); g(0.5); s.turned((0, 0, 1.8), [(0.0, 3.6), (1.4, 4.1), (4.2, 4.2), (7.0, 4.1), (8.2, 3.6)], "hum", tone=0.7, tex=wound)
        g(0.3); s.turned((0, 0, 9.8), [(0.0, 3.0), (0.4, 4.8), (1.9, 4.8), (2.0, 1.2)], "wood", tone=0.6); g(0.2); s.bent((3.8, 1.6, 5.4, 0.40), (7.4, 1.8, 6.0, 0.36), (6.2, 1.8, 1.6, 0.30), "hum", tone=1.6)
    elif name == "landing-net":
        g(0.4); s.limb((-6.8, 0, 0.6, 1.0), (-1.0, 0, 6.4, 0.85), "wood", tone=0.3); g(0.2); s.limb((-6.9, 0.2, 0.5, 1.2), (-5.2, 0.2, 2.2, 1.15), "red", tone=0.2)
        mesh = lambda p, _n, _a: np.where((np.mod((p[:, 0] + p[:, 2]) * 0.52 + 40, 1.0) < 0.34) | (np.mod((p[:, 0] - p[:, 2]) * 0.52 + 40, 1.0) < 0.34), 1.3, -1.5); g(0.4); s.egg((2.7, -0.6, 8.6), (3.9, 1.2, 4.0), "verdigris", tone=0.6, tex=mesh); g(0.2); s.ring((2.6, 0.6, 9.2), 4.4, 0.62, "wood", tone=0.8, pitch=90)
    elif name == "rod-bell":
        g(0.5); s.turned((0, 0, 0.8), [(0.6, 5.0), (1.8, 4.6), (3.8, 3.9), (6.4, 3.4), (8.0, 2.2), (8.8, 0.9)], "gold", tone=0.1); g(0.2); s.turned((0, 0, 0.8), [(0.2, 5.2), (1.1, 5.1), (1.7, 4.5)], "gold", tone=0.9); g(0.2); s.egg((0, 2.6, 0.8), (1.2, 1.1, 1.1), "iron", tone=0.6); g(0.2); s.ring((0, 0, 10.9), 1.5, 0.55, "steel", tone=0.6, pitch=90)
        for a in (-1, 1): g(0.2); s.bent((0, 1.2, 11.4, 0.55), (2.2 * a, 1.6, 14.6, 0.75), (4.4 * a, 1.6, 12.0, 0.75), "red", tone=0.5).bent((4.4 * a, 1.6, 12.0, 0.75), (3.0 * a, 1.6, 10.4, 0.6), (0, 1.4, 11.2, 0.5), "red", tone=0.2)
    elif name == "fishers-hat":
        g(0.7); s.turned((0, 0, 1.6), [(0.0, 6.9), (0.8, 7.2), (1.5, 6.4), (2.2, 4.8)], "olive", tone=0.0, deep=0.95); g(0.5); s.turned((0, 0, 3.0), [(0.0, 4.9), (2.4, 4.8), (5.2, 4.2), (7.0, 2.9), (7.6, 1.0)], "olive", tone=0.4, deep=0.95); g(0.2); s.turned((0, 0, 3.4), [(0.0, 5.15), (1.7, 5.05)], "dark", tone=0.3, deep=0.98)
        g(0.2); s.bent((3.0, 4.0, 4.6, 0.55), (4.8, 3.8, 9.0, 0.85), (6.8, 3.2, 12.4, 0.3), "red", tone=1.0); g(0.2); s.bent((2.6, 4.2, 4.6, 0.5), (3.6, 4.2, 8.2, 0.65), (3.6, 3.8, 11.0, 0.25), "cream", tone=0.8); g(0.2); s.egg((2.4, 4.7, 4.4), (0.95, 0.7, 0.95), "gold", tone=1.0)
    elif name == "waders":
        for x, t in ((2.7, -0.3), (-2.9, 0.3)):
            g(0.9); s.limb((x, 0, 2.2, 2.0), (x * 0.92, 0, 9.4, 2.3), "rubber", tone=t).egg((x + (1.2 if x > 0 else -1.2), 0.8, 1.7), (3.0, 2.4, 1.6), "rubber", tone=t); g(0.2); s.egg((x + (1.2 if x > 0 else -1.2), 0.8, 0.7), (3.1, 2.5, 0.8), "dark", tone=0.2)
        g(0.6); s.turned((0, 0, 8.4), [(0.0, 4.7), (2.2, 5.0), (3.6, 5.0)], "rubber", tone=0.6, deep=0.6); g(0.2); s.turned((0, 0, 11.4), [(0.0, 5.15), (1.1, 5.1)], "dark", tone=0.6, deep=0.62)
        for a in (-1, 1): g(0.2); s.limb((3.0 * a, 2.4, 11.6, 0.6), (3.4 * a, 1.8, 14.6, 0.55), "red", tone=0.5); g(0.1); s.egg((3.0 * a, 3.1, 11.8), (0.75, 0.6, 0.75), "brass", tone=1.0)
    elif name == "lucky-coin":
        g(0.3); s.bent((0.6, -0.6, 9.6, 0.55), (3.6, -0.6, 13.2, 0.55), (5.8, -0.4, 10.6, 0.5), "red", tone=0.6).bent((5.8, -0.4, 10.6, 0.5), (7.0, -0.4, 8.0, 0.5), (6.2, -0.2, 4.6, 0.4), "red", tone=0.3)
        far = lambda p: np.hypot(p[:, 0] + 0.6, p[:, 2] - 6.6); way = lambda p: np.arctan2(p[:, 0] + 0.6, p[:, 2] - 6.6); worn = lambda p, _n, _a: np.where(np.abs(far(p) - 4.55) < 0.45, -1.5, 0.0) + np.where((far(p) > 2.3) & (far(p) < 3.9) & (np.abs(np.mod(way(p) / math.pi * 4 + 40, 1.0) - 0.5) < 0.17), -1.3, 0.0); g(0.3); s.disc((-0.6, 0.6, 6.6), 5.7, 1.0, "gold", tone=0.2, pitch=90, tex=worn)
        im, _ = seen(s, R, canvas=(n, n, foot, n // 2)); out = {(r + foot, c + n // 2): t for (r, c), t in im.items()}; cy, cx = foot - 6.6 * big - 0.5, n // 2 - 0.6 * big - 0.5; hole = 1.35 * big
        for (r, c) in list(out):
            if max(abs(r - cy), abs(c - cx)) <= hole + 0.8 * max(1, big * 0.5): out[(r, c)] = tuple(int(v) for v in R["gold"][1 if (r < cy or c < cx) else 5])
            if max(abs(r - cy), abs(c - cx)) <= hole: del out[(r, c)]
        return {k: v for k, v in out.items() if 0 <= k[0] < n and 0 <= k[1] < n}
    elif name == "fish-soup":
        g(0.6); s.turned((0, 0, 0.4), [(0.0, 4.0), (0.8, 4.0), (1.4, 4.4), (3.0, 6.0), (4.6, 6.8), (5.6, 6.9)], "dark", tone=0.5); g(0.2); s.turned((0, 0, 5.4), [(0.0, 7.0), (0.9, 7.0)], "dark", tone=1.4); g(0.1); s.disc((0, 0, 6.3), 5.9, 0.5, "soup", tone=0.4)
        g(0.3); s.bent((-1.6, -0.6, 6.0, 1.3), (-1.8, -0.8, 9.6, 1.0), (-2.8, -0.8, 11.4, 0.7), "steel", tone=0.6); g(0.2); s.egg((-4.3, -0.8, 13.0), (1.0, 0.6, 2.0), "steel", tone=0.9, roll=-38); g(0.2); s.egg((-1.7, -0.8, 13.2), (1.0, 0.6, 2.0), "steel", tone=0.5, roll=34)
        g(0.2); s.egg((2.6, 1.4, 6.6), (1.4, 1.2, 0.7), "leaf", tone=1.0); g(0.2); s.egg((0.6, 3.2, 6.6), (1.2, 1.0, 0.6), "cream", tone=0.8); g(0.2); s.egg((4.0, -1.4, 6.6), (1.0, 0.9, 0.6), "red", tone=0.9)
    elif name == "fish-bowl":
        g(0.4); s.turned((0, 0, 0.4), [(0.0, 3.6), (0.8, 4.4), (2.8, 6.2), (5.6, 6.8), (8.2, 6.0), (10.2, 4.6)], "water", tone=0.2, tex=lambda p, _n, _a: np.where(p[:, 2] > 8.9, 1.4, np.where(p[:, 2] > 8.2, 2.4, 0.0))); g(0.1); s.turned((0, 0, 0.3), [(0.0, 4.0), (0.8, 4.85), (2.4, 6.15), (2.9, 5.2)], "gravel", tone=0.5)
        g(0.2); s.ring((0, 0, 11.4), 4.5, 0.62, "glass", tone=1.0); g(0.2); s.bent((-3.0, 5.0, 2.6, 0.6), (-4.4, 5.2, 5.0, 0.7), (-2.8, 5.2, 7.6, 0.4), "leaf", tone=0.8); g(0.2); s.bent((-1.8, 5.4, 2.6, 0.55), (-1.0, 5.4, 4.2, 0.6), (-1.6, 5.4, 5.8, 0.35), "leaf", tone=0.4); g(0.1); s.egg((3.4, 4.8, 8.0), (1.1, 0.7, 1.7), "glass", tone=2.2, roll=24)
    im, _ = seen(s, R, canvas=(n, n, foot, n // 2)); out = {(r + foot, c + n // 2): t for (r, c), t in im.items()}
    return {k: v for k, v in out.items() if 0 <= k[0] < n and 0 <= k[1] < n}


def painting():
    """Grandfather in oils, in a frame of gilt wood: 30 by 21, as it hangs over the bar."""
    W, H = 30, 21; out = {}; g = R["brass"]; w = ramp("0f2a34 163c46 20545a 2f7270 4a9484 7ab89c b4dcb8")
    for r in range(H):
        for c in range(W):
            edge = min(r, c, H - 1 - r, W - 1 - c)
            if edge == 0: t = g[4] if r == 0 or c == 0 else g[1]
            elif edge == 1: t = g[5] if (r + c) % 5 else g[6]
            elif edge == 2: t = g[1] if r == 2 or c == 2 else g[3]
            else: d = (r - 3) / (H - 6.0); q = 4.6 - 4.4 * d + 0.7 * math.sin(c * 0.5 + 2.6 * math.sin(r * 0.55)) - 0.10 * abs(c - 9); t = w[int(np.clip(round(q), 0, 6))]
            out[(r, c)] = tuple(int(v) for v in t)
    him = fish("grandfather", 22)
    for (r, c), t in him.items():
        rr, cc = r - 11 + H // 2 + 1, c - 11 + W // 2
        if 3 <= rr < H - 3 and 3 <= cc < W - 3: out[(rr, cc)] = tuple(int(v) for v in t)
    return out, W, H


def hung_bell(tilt=0):
    """The ship's bell on its iron arm, as it hangs over the bar, swung so many degrees: 15 by 17, the arm's root at its left."""
    n = 17; s = S.Sculpt(); f = S.Frame(at=(1.0, 0, 13.0), axes=S.turn(0, 0, tilt), big=1.0); g = lambda k=0.3: s.group(f, k)
    g(); s.turned((0, 0, -9.6), [(0.0, 4.5), (1.0, 4.2), (2.6, 3.2), (6.0, 2.8), (7.8, 1.8), (8.6, 0.7)], "brass", tone=-0.6); g(); s.turned((0, 0, -9.8), [(0.0, 4.6), (0.7, 4.5), (1.3, 4.0)], "verdigris", tone=0.5); g(0.2); s.egg((-1.4, 2.2, -4.6), (0.9, 0.7, 0.8), "verdigris", tone=0.5); g(0.2); s.egg((0, 2.6, -10.4), (0.9, 0.9, 0.9), "iron", tone=0.2)
    still = S.Frame(); s.group(still, 0.2); s.limb((-7.4, 0.4, 13.0, 0.75), (2.4, 0.4, 13.0, 0.7), "iron", tone=0.3); s.group(still, 0.2); s.bent((-7.2, 0.4, 8.6, 0.6), (-5.6, 0.4, 11.8, 0.6), (-2.6, 0.4, 12.6, 0.5), "iron", tone=0.0)
    im, _ = seen(s, R, canvas=(n, n + 4, n + 1, n // 2)); return {(r + n + 1, c + n // 2): t for (r, c), t in im.items() if 0 <= r + n + 1 < n + 4 and 0 <= c + n // 2 < n}, n, n + 4


def bowl():
    """The fish bowl as it stands in a room, pixel by pixel: 18 by 18, its foot the picture's; and what of its glass lies before the fish in it: the front of its rim, and its lights."""
    W, H = 18, 18; w, g, s, l = R["water"], R["glass"], R["gravel"], R["leaf"]; whole, light = {}, {}; cx, cy, rx, ry = 8.5, 10.2, 8.4, 7.3
    for r in range(H):
        for c in range(W):
            dx, dy = (c - cx) / rx, (r - cy) / ry; d = math.hypot(dx, dy); top = math.hypot((c - cx) / 6.0, (r - 3.4) / 2.3)
            if d > 1.0 and top > 1.0 or r > 16: continue
            if top <= 1.0: tone = g[5] if top > 0.74 and r <= 3 else g[4] if top > 0.74 else w[1] if (r - 3.4) / 2.3 < -0.1 else w[2]        # the opening, and its rim
            elif r < 7 - 0.6 * math.cos(dx * 1.6): tone = g[4] if d > 0.86 and c < cx else g[2] if d > 0.86 else g[3]                          # glass with air behind it
            elif d > 0.86: tone = w[4] if c < cx and r < 13 else w[1] if c > cx else w[2]                                                       # its side
            elif r >= 15 - (abs(dx) < 0.5) * 0 - (c in (6, 11)): tone = s[4 if (c + r) % 3 == 0 else 3 if c < cx else 2]                         # what lies on the bottom
            else: tone = w[3] if r < 9 else w[2] if c + r < 21 else w[1]                                                                        # the water
            whole[(r, c)] = tuple(int(v) for v in tone)
    for r, c, k in ((14, 3, 3), (13, 3, 4), (12, 4, 4), (11, 4, 5), (10, 3, 4), (13, 5, 3), (12, 5, 4)): whole[(r, c)] = tuple(int(v) for v in l[k])
    for c in range(4, 14): light[(5, c)] = tuple(int(v) for v in g[5 if 5 < c < 12 else 4])
    for r, c in ((8, 13), (9, 13), (9, 14), (10, 14), (12, 14), (8, 3)): light[(r, c)] = (246, 253, 255)
    return whole, light, W, H


def tank(bread=False):
    """The glass box on the bar, 44 by 27, its foot the picture's: with bread in it, as Holger first had it, or with water, stones and green; and what of it lies before the fish: its frame's front, a stem or two and the light on the glass."""
    W, H = 44, 27; w, g, b, s, l, o = R["water"], R["glass"], R["brass"], R["gravel"], R["leaf"], R["dark"]; whole, front = {}, {}; put = lambda d, r, c, q: d.__setitem__((r, c), tuple(int(v) for v in q))
    crust = ramp("6a341c 94501e c07830 e0a04c f4c878 fde4a8 fff6d8")
    for r in range(H):
        for c in range(W):
            if r <= 5:                                                                                                                         # open above: its rim, and what is under it
                rim = r in (0, 5) or c in (0, 1, W - 2, W - 1)
                if (r in (0,)) and c in (0, W - 1): continue
                put(whole, r, c, b[5 if r == 0 else 4 if r < 5 and c < 2 else 3 if r < 5 else 5] if rim else (g[2] if bread else w[4 if (c * 3 + r * 5) % 17 < 5 else 3]) if r > 1 else (g[1] if bread else w[2]))
            elif r >= 24: put(whole, r, c, o[4 if r == 24 else 2 if r == 25 else 1])                                                           # the board it stands on
            elif c in (0, 1, W - 2, W - 1): put(front, r, c, b[4 if c == 0 else 3 if c == 1 else 2 if c == W - 2 else 1]); put(whole, r, c, b[2])
            else:
                k = (r - 6) / 17.0 + 0.10 * math.sin(c * 0.32 + 1.0); put(whole, r, c, g[3 if k < 0.35 else 2] if bread else w[4 if k < 0.10 else 3 if k < 0.42 else 2 if k < 0.80 else 1])
    if bread:
        for cx, cy, rx, ry in ((9, 19, 6.5, 4.4), (21, 18.5, 6.8, 5.0), (34, 19, 6.8, 4.4), (15.5, 13.2, 5.6, 3.6), (28, 12.8, 6.0, 3.8)):
            for r in range(H):
                for c in range(W):
                    dx, dy = (c - cx) / rx, (r - cy) / ry; d = dx * dx + dy * dy
                    if d <= 1 and 6 <= r < 24 and 2 <= c < W - 2: n = 3.0 - 2.0 * dy - 0.9 * dx - 1.2 * (d > 0.72); cut = abs(((c - cx) + 0.6 * (r - cy)) % 4.4 - 2.2) < 0.6 and dy < 0.05 and d < 0.6; put(whole, r, c, crust[int(np.clip(round(n + (1.6 if cut else 0)), 0, 6))])
    else:
        for c in range(2, W - 2):
            high = 21 - int(round(0.8 + 0.9 * math.sin(c * 0.35) + 0.5 * math.sin(c * 0.9 + 2)))
            for r in range(high, 24): put(whole, r, c, s[4 if r == high and c % 3 else 3 if (r * 7 + c * 5) % 11 < 6 else 2])
        # A little arch of stone that something can swim through.
        st = R["stone"]
        for r, row in enumerate(("  .oooo. ", " oo++oo+ ", "oo+  .oo+", "o+    .o+", "o+     o+", "oo     o+")):
            for c, q in enumerate(row):
                if q in "o+.": put(whole, 15 + r, 25 + c, st[{"o": 4, "+": 2, ".": 3}[q]])
        for root, tall, lean, tones, d in ((6, 13, 0.5, (2, 3, 4), whole), (8, 9, -0.3, (3, 4, 5), whole), (4, 7, 0.2, (3, 4, 4), front), (38, 11, -0.6, (2, 3, 4), whole), (40, 7, -0.2, (3, 4, 5), front)):
            for h_ in range(tall):
                r = 21 - h_; c = int(round(root + lean * 2.2 * math.sin(h_ * 0.55))); put(d, r, c, l[tones[min(2, h_ * 3 // tall)]])
                if h_ % 3 == 1 and h_ < tall - 1: put(d, r, c + (1 if h_ % 2 else -1), l[tones[min(2, 1 + h_ * 2 // tall)]])
    for r, c in ((8, 6), (9, 5), (10, 4), (8, 8), (9, 7), (10, 6), (11, 5), (12, 4), (9, 36), (8, 37)): put(front, r, c, (240, 251, 255))
    return whole, front, W, H


def sheet(path, what=None, back=(38, 34, 54), times=4, across=6):
    """All of them: large, and small beside it; the fish raw and off a fire."""
    from PIL import Image
    if what == "gear": rows = [((1, 2, lambda n: gear(n, LARGE)), (44, 26, gear))]; names = GEAR
    else: rows = [((1, 2, lambda n: fish(n, LARGE)), (44, 26, fish)), ((1, 48, lambda n: grilled(n, LARGE)), (44, 72, grilled))]; names = NAMES[:-1]
    high = 46 * len(rows); im = np.zeros((high * ((len(names) + across - 1) // across), 62 * across, 3), np.uint8); im[:] = back
    for k, name in enumerate(names):
        x, y = 62 * (k % across), high * (k // across)
        for dx, dy, made in (q for row in rows for q in row):
            for (r, c), t in made(name).items():
                if 0 <= y + dy + r < im.shape[0] and 0 <= x + dx + c < im.shape[1]: im[y + dy + r, x + dx + c] = t
    Image.fromarray(im).resize((im.shape[1] * times, im.shape[0] * times), 0).save(path)


if __name__ == "__main__": sheet(*(sys.argv[1:3] or ["/tmp/fishes.png"]))
