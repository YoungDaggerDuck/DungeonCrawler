# What the sea brings and what lies hidden at it (milestone 23, step 1; the owner, 27 December 2026, of the coast: "love the rocks and pickets of sand etc. Maybe some chests and other cool finds too!"): a chest half in the
# sand, shut and open, a cask, a letter in a bottle, the cross where something is buried, an oyster and its pearl, a great shell, a net with its glass floats, an old boat, an anchor, a trunk the sea has bleached, a crab and
# the gulls. Mock-ups, for the owner to choose from: what stands is built of cubes (block.py), what grew or lives is one skin (solid.py), all of it seen as the game sees (docs/art/view.md), in the light of the coast.
#
#   python3 tools/mockups/finds.py <out folder>       writes finds-on-the-beach.png (on the game's own beach, stages/beach.png: a frame of the game with no interface, seed 1 at -105, 1000) and finds-close-by.png

import math
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import numpy as np  # noqa: E402
from block import F, Vox, mix, wood  # noqa: E402
from brush import field, specks  # noqa: E402
from folk import BRASS, IRON, LEATHER, OAKEN, WALNUT  # noqa: E402
from kit import Sheet, ramp  # noqa: E402
import solid as So  # noqa: E402

SAND = ramp("#9a6f46", "#b58757", "#cb9c69", "#dcae7c", "#e6bd8d", "#f0cda0", "#f8dfb8")
WEED = ramp("#173a33", "#22523f", "#32704b", "#4b8f55", "#74b063", "#a6cf80", "#d8eeb0")
RUST = ramp("#3a1f22", "#5a2d28", "#7e3f2d", "#a35735", "#c47844", "#de9d62", "#f2c690")
BLEACH = ramp("#5e524c", "#7d6f64", "#9c8d7d", "#b9aa96", "#d3c6ae", "#e9dfc9", "#f7f0de")
PAINT = ramp("#20404c", "#2f5c66", "#417b80", "#5c9c9a", "#84bdb2", "#b3dacb", "#e2f4e6")
GLASS = ramp("#0f4a4a", "#1a6c68", "#2a938a", "#48b8a8", "#7fdac6", "#bdf3e2", "#f4fff8")
AMBER = ramp("#6a3412", "#944e18", "#bf7222", "#e09a36", "#f4c25c", "#ffe298", "#fffbe0")
ROPE = ramp("#54402f", "#735a40", "#937653", "#b1946b", "#cbb188", "#e0cca6", "#f3e6c8")
PEARL = ramp("#8f7f96", "#b3a4b8", "#d0c4d2", "#e6dde6", "#f4eef2", "#fdfaf8", "#ffffff")
SHELL = ramp("#7a4038", "#a35c48", "#c97f5e", "#e3a47d", "#f2c6a0", "#fbe2c4", "#fff6e6")
PINK = ramp("#a04a5c", "#c66876", "#e38b92", "#f2adae", "#fbcdc8", "#ffe6e0", "#fff6f2")
GEM = ramp("#6a1236", "#98204a", "#c93a5e", "#ec6a7c", "#ff9ca0", "#ffd0cc", "#fff0ee")


def drift(v, x, y, rx, ry, h, seed=0):
    """Sand that has blown up against a thing, told for whoever sets it down (set_down): where, how broad and deep, and how high."""
    if not hasattr(v, "heaps"): v.heaps = []
    v.heaps.append((x, y, rx, ry, h, seed))


def made(v, **k):
    s = v.sheet(**k); s.heaps = getattr(v, "heaps", []); return s


def ball(v, x, y, z, r): return v.ball(x, y, z, r, r * 0.72, r * 0.74)             # round to the eye: its top and its front are seen at once, so it is less deep and less high than it is wide


def strands(v, paths, seed=0):
    for k, p in enumerate(paths): v.add(v.tube(p, 0.75), WEED, tone=0.2 + 0.5 * (k % 2), soft=0.6)


def barnacles(v, places):
    for (x, y, z) in places: v.add(v.ball(x, y, z, 1.05, 1.0, 1.0) & ~v.full | v.ball(x, y, z, 1.05, 1.0, 1.0), PEARL, tone=-0.9, soft=0.8)


def chest(open_=False, bare=False):
    """1. A sea chest that has lain long: half in the sand, weed over its lid, a brass lock. Open, one sees into it."""
    v = Vox(34, 26, 24, front=6)
    v.add(v.box(-10, 10, -11, 0, 0, 5.2), WALNUT, tone=0.2, tex=wood("x", 3, 3))
    if not open_:
        lid = 6.0 + 4.4 * np.sqrt(np.clip(1 - ((v.Y + 5.5) / 6.3) ** 2, 0, 1))
        v.add((np.abs(v.X) < 10.6) & (v.Y > -11.6) & (v.Y < 0.6) & (v.Z > 5.2) & (v.Z < lid), WALNUT, soft=1.0, tone=0.6, tex=wood("x", 4, 5))
        for x in (-8, 6): v.add((v.X > x) & (v.X < x + 2) & (v.Y > -12.2) & (v.Y < 1.0) & (v.Z < lid + 0.7), IRON, tone=0.8)
        v.add(v.box(-1.7, 1.7, 0, 1.6, 3.4, 7.2), BRASS, tone=0.9)
        strands(v, [[(-11, 1, 0.8), (-9.5, 0.5, 5.8), (-6, -4, 10.6), (-4, -9, 9.0)], [(-10.5, -2, 5.5), (-7.5, -5.5, 10.6), (-6.5, -9.5, 8.6)], [(-7.2, 1.2, 1.0), (-7.0, 0.8, 5.0), (-5.0, -1.5, 9.4)]])
        barnacles(v, [(9.4, 0.8, 4.2), (7.6, 1.2, 2.6), (10.6, -2.0, 6.6)])
    else:
        v.cut(v.box(-8.6, 8.6, -9.6, -1.4, 1.4, 6.0)); v.add(v.box(-8.6, 8.6, -9.6, -1.4, 0, 1.4), WALNUT, tone=-2.4)
        back = (np.abs(v.X) < 10.5) & (v.Y < -10.4) & (v.Y > -12.8 - 2.4 * np.sqrt(np.clip(1 - ((v.Z - 11.2) / 6.2) ** 2, 0, 1))) & (v.Z > 5.2) & (v.Z < 17.4)
        v.add(back, WALNUT, soft=1.0, tone=-0.3, tex=wood("x", 4, 5))
        for x in (-8, 6):
            v.add((v.X > x) & (v.X < x + 2) & (v.Y > -11.8) & (v.Y < 1.0) & (v.Z < 5.8) & ~((v.Y > -9.6) & (v.Y < -1.4) & (v.Z > 1.4)), IRON, tone=0.8)
            v.add((v.X > x) & (v.X < x + 2) & back, IRON, tone=0.6)
        v.add(v.box(-1.7, 1.7, 0, 1.6, 2.2, 5.4), BRASS, tone=0.9)
        if not bare:
            heap = 2.4 + 2.6 * np.clip(1 - (v.X / 8.4) ** 2, 0, 1) * np.clip(1 - ((v.Y + 5.5) / 4.6) ** 2, 0, 1) + 1.4 * (field(v.X + 30, v.Y + 30 + 0 * v.Z, 2.2, 8) - 0.5)
            v.add((np.abs(v.X) < 8.6) & (v.Y > -9.6) & (v.Y < -1.4) & (v.Z > 1.0) & (v.Z < heap), BRASS, tone=0.9, tex=lambda x, y, z, top: np.where(specks((x + 50).astype(int), (y * 1.3 + 50).astype(int), 4) > 0.62, 1.2, np.where(specks((x + 50).astype(int), (y * 1.3 + 50).astype(int), 9) < 0.28, -1.5, 0)))
            v.add(v.ball(-4.2, -4.6, 5.2, 1.7, 1.5, 1.4), GEM, soft=0.9, tone=0.6); v.add(v.ball(3.6, -6.8, 5.2, 1.4, 1.3, 1.3), PEARL, soft=0.9, tone=0.5); v.add(v.ball(5.2, -3.2, 4.4, 1.3, 1.2, 1.2), PEARL, soft=0.9, tone=0.4)
    drift(v, -9, 1.4, 6.2, 3.0, 3.2, 1); drift(v, 8.6, 1.6, 7.0, 2.8, 2.4, 2); drift(v, 11, -6, 2.8, 5.0, 2.2, 3)
    return made(v)


def cask():
    """2. A cask washed up, on its side, its head toward us: staves, two hoops, weed and barnacles, the sand blown up against it."""
    v = Vox(32, 26, 18, front=6); r = np.hypot(v.X, v.Z - 5.2); belly = 6.2 + 0.9 * np.sin((v.Y + 16) / 14.0 * np.pi)
    v.add((r < belly) & (v.Y > -16) & (v.Y < -2) & (v.Z > 0), OAKEN, soft=1.0, tone=0.4, tex=lambda x, y, z, top: np.where(np.mod(np.arctan2(z - 5.2, x) * 4.4 + 20, 1) < 0.24, -1.1, 0.25 * np.sin(y * 1.7)))
    for y in (-14.4, -5.6): v.add((r < belly + 0.7) & (v.Y > y) & (v.Y < y + 1.8) & (v.Z > 0), IRON, tone=0.8)
    v.add((r < 5.3) & (v.Y >= -2) & (v.Y < -1.0) & (v.Z > 0), WALNUT, tone=1.0, tex=lambda x, y, z, top: np.where(np.mod(x + 40, 2.6) < 0.7, -1.0, 0)); v.add((np.hypot(v.X - 0.5, v.Z - 7.6) < 1.1) & (v.Y >= -1.2) & (v.Y < -0.4), BLEACH, tone=0.6)
    strands(v, [[(5.2, -1.5, 0.8), (6.0, -4.5, 6.5), (2.5, -8.5, 11.4), (-2.0, -9.5, 11.0)], [(6.6, -2.0, 1.0), (6.8, -7, 6.0), (4.0, -11, 10.2)]]); barnacles(v, [(-5.6, -8.5, 7.6), (-4.4, -10.4, 9.2), (-6.4, -10.4, 5.4)])
    drift(v, -6.5, -1.0, 5.0, 4.0, 3.0, 4); drift(v, 5.5, 0.2, 5.6, 2.6, 2.0, 5); return made(v)


def bottle():
    """3. A letter in a bottle, lying in the sand: green glass, one sees through it to the roll of paper in it, a shoulder, a neck, a cork."""
    v = Vox(34, 20, 14, front=6); up = lambda x: 3.6 + 0.10 * (x + 9); yy = lambda x: -3.2 - 0.16 * (x + 9)
    def rod(x0, x1, r0, r1=None): k = np.clip((v.X - x0) / max(1e-6, x1 - x0), 0, 1); r = r0 + ((r0 if r1 is None else r1) - r0) * k; return (v.X > x0) & (v.X < x1) & (((v.Y - yy(v.X)) / (r * 0.80)) ** 2 + ((v.Z - up(v.X)) / (r * 0.80)) ** 2 < 1)
    round_ = lambda x, y, z, top: -1.0 + 1.0 * np.clip((-(y - yy(x)) + (z - up(x))) / 5.0, -1, 1)                    # glass: darkest low down on its near side, and one long light along its back
    v.add(rod(-9.5, 3.0, 4.6), GLASS, soft=1.0, tone=round_, edge=0.0); v.add(rod(3.0, 6.0, 4.6, 2.0), GLASS, soft=1.0, tone=round_, edge=0.0); v.add(rod(6.0, 10.4, 1.9), GLASS, soft=1.0, tone=round_, edge=0.0); v.add(rod(9.4, 10.8, 2.6), GLASS, soft=0.8, tone=0.6, edge=0.0)
    v.add(rod(10.8, 13.2, 1.9), LEATHER, soft=0.6, tone=1.0)
    paper = (v.X > -7.4) & (v.X < 1.4) & (np.abs((v.Y - yy(v.X)) - (v.Z - up(v.X)) - 0.6) < 2.5); skin = rod(-9.5, 3.0, 4.6) & ~rod(-9.5, 3.0, 3.4)
    v.add(skin & paper, ramp("#6f9a80", "#9db894", "#c6d0a8", "#e2dfbc", "#f4edd0", "#fff9e4", "#ffffff"), soft=1.0, tone=0.1, tex=lambda x, y, z, top: np.where(np.abs(x + 3.0) < 0.9, -9.0, np.where(np.abs((y - yy(x)) - (z - up(x)) - 2.2) < 0.7, -1.2, 0)), edge=0.0)
    v.add(skin & (v.X > -8.4) & (v.X < 2.2) & (np.abs((v.Y - yy(v.X)) - (v.Z - up(v.X)) + 3.4) < 0.75), GLASS, soft=0.5, tone=3.4, edge=0.0)
    drift(v, -9.0, 1.2, 5.0, 2.8, 1.8, 6); drift(v, 1.5, 1.6, 6.5, 2.2, 1.0, 7); return made(v)


def cross(dug=False):
    """4. Where something is buried: two sticks laid crosswise in the sand, and one that stands with a rag on it. Dug up: the hole, and the chest in it."""
    v = Vox(44, 26, 26, front=8)
    if not dug:
        for a, b in (((-9, -8.5, 1.0), (9.5, 2.2, 1.2)), ((-9.0, 2.8, 1.0), (9.0, -9.2, 2.6))): v.add(v.tube([(*a, 1.8), (*b, 1.4)]), BLEACH, soft=0.7, tone=0.5, tex=lambda x, y, z, top: np.where(field(x * 0.4 + 40, y * 1.6 + 40, 1.8, 5) < 0.36, -1.0, 0))
        v.add(v.tube([(-1.2, -4.4, 3.4), (1.6, -2.6, 3.6)], 1.3), ROPE, soft=0.6, tone=0.2); v.add(v.tube([(1.4, -4.6, 3.4), (-0.9, -2.4, 3.4)], 1.2), ROPE, soft=0.6, tone=-0.6)
        v.add(v.tube([(-13, -9, 0), (-12.2, -9.6, 10), (-12.8, -9.8, 20)], 1.15), BLEACH, soft=0.6, tone=0.0); w = 0.9 * np.sin(v.X * 0.9)
        v.add((v.X > -12.6) & (v.X < -4.4) & (np.abs(v.Y + 9.4 + 0.5 * w) < 0.8) & (v.Z > 12.2 + 0.36 * (v.X + 12) + 0.5 * w) & (v.Z < 18.4 - 0.12 * (v.X + 12) + 0.5 * w), ramp("#6e1f2c", "#97303a", "#c0484a", "#dc6c60", "#f0957e", "#fbc0a4", "#ffe4d0"), tone=0.3, tex=lambda x, y, z, top: 0.5 * np.sin(x * 0.9 + 0.6))
        drift(v, -12.8, -8.4, 3.4, 2.0, 1.6, 8)
    return made(v)


def oyster(open_=True):
    """5. An oyster on the bed of the shallows: shut it is a grey thing one goes by; open it shows a pearl."""
    v = Vox(28, 20, 20, front=6); dark = ramp("#343a48", "#4a5262", "#646d7a", "#828b94", "#a2abae", "#c4cac8", "#e4e8e0"); rib = lambda x, y, z, top: np.where(np.mod(np.hypot(x, (y + 9) * 1.2) * 0.9, 2.0) < 0.8, -0.9, 0.2)
    v.add(v.ball(0, -4.4, 0.6, 9.0, 5.6, 2.8) & (v.Z > 0), dark, soft=0.9, tone=0.2, tex=rib)
    if open_:
        v.add(v.ball(0, -4.2, 2.4, 7.4, 4.4, 1.5), PEARL, soft=0.9, tone=-1.4); v.add(v.ball(0.2, -4.6, 2.7, 6.0, 3.5, 1.3), ramp("#3c3450", "#4e4666", "#665c80", "#80759a", "#9c92b2", "#bab0c8", "#dcd4e2"), soft=0.9, tone=-1.0)
        up = ((v.X / 8.8) ** 2 + ((v.Z - 6.4) / 6.0) ** 2 < 1) & (v.Z > 1.0); y = -9.0 - 0.30 * (v.Z - 2); v.add(up & (v.Y < y) & (v.Y > y - 1.7), dark, soft=0.6, tone=0.2, tex=rib); v.add(((v.X / 7.5) ** 2 + ((v.Z - 6.2) / 4.9) ** 2 < 1) & (v.Z > 1.6) & (np.abs(v.Y - y - 0.4) < 0.8), PEARL, soft=0.4, tone=-1.0, tex=lambda x, y, z, top: 0.7 * np.sin(z * 1.3 + 0.12 * x * x))
        v.add(ball(v, 0.2, -3.6, 5.0, 2.7), ramp("#a87f94", "#cfa6b2", "#ecccd0", "#fae8e6", "#fffaf6", "#ffffff", "#ffffff"), soft=1.0, tone=0.5, edge=0.0)
    else: v.add(v.ball(0, -4.8, 2.6, 9.0, 5.4, 2.6), dark, soft=0.9, tone=0.5, tex=rib)
    return made(v)


def conch():
    """6. A great shell: its whorls run up to a point, its lip turned to us, rose within."""
    spire = [(2.5, -4.6, 5.4, 3.6), (6.2, -5.6, 7.2, 2.3), (9.0, -6.3, 8.6, 1.3), (11.2, -6.9, 9.7, 0.45)]
    def skin(x, y, z):
        q = (x, y, z); d = So.join(So.egg(q, (-1.6, -4.4, 4.6), (6.4, 4.8, 4.5)), So.limbs(q, spire, 1.0), 1.6); d = So.join(d, So.limb(q, (-6.5, -3.6, 3.4, 2.2), (-9.6, -2.8, 2.4, 0.7)), 1.4)
        a = np.arctan2(z - 5.4, y + 4.8); u = x - 0.30 * a; return d + 0.42 * np.cos(u * 2.1) * np.clip((x + 1) / 5, 0, 1) - 0.7 * np.clip(1 - np.hypot(x + 0.5 - 2.2 * np.round((x + 0.5) / 2.2), z - 8.4) / 1.0, 0, 1) * (x > -5) * (x < 3)
    def dress(x, y, z, n):
        a = np.arctan2(z - 5.4, y + 4.8); band = np.where(np.mod(x * 0.9 - 0.4 * a + 40, 3.0) < 1.0, -0.8, 0.2); lip = ((x + 3.4) / 4.6) ** 2 + ((y - z * 0.0 + 0.6) / 3.0) ** 2 + ((z - 3.2) / 2.7) ** 2 < 1.0
        return np.where(lip, 0.3 - 1.7 * (((x + 3.0) / 2.9) ** 2 + ((z - 3.2) / 1.5) ** 2 < 1.0), band), np.where(lip, 1, 0)
    s = So.seen(skin, 34, 14, 6, 16, [SHELL, PINK], dress, base=1.4, sun=2.7, fill=1.6, close=1.1); s.heaps = [(-3, 1.0, 7, 2.4, 1.2, 3)]; return s


def floats():
    """7. A heap of old net, and the glass floats that carried it: round, green, amber and blue, the light going through them and lying in their far side; a cord about each."""
    v = Vox(48, 28, 22, front=8); heap = 3.0 * np.clip(1 - ((v.X - 1) / 16) ** 2 - ((v.Y + 5) / 9.0) ** 2, 0, 1) ** 0.5 + 0.9 * (field(v.X + 40, v.Y + 40 + 0 * v.Z, 3.0, 3) - 0.5)
    v.add((v.Z < heap) & (v.Z > 0), ROPE, soft=0.8, tone=-0.4, tex=lambda x, y, z, top: np.where((np.mod(x + y * 1.2 + 80, 3.0) < 1.0) | (np.mod(x - y * 1.2 + 80, 3.0) < 1.0), 1.1, -1.5))
    blue = ramp("#17365e", "#224f84", "#2f70a6", "#4a98c6", "#7cc2e0", "#b6e4f4", "#f6ffff")
    for (x, y, z, r, tones) in ((-6.4, -8.4, 6.2, 6.4, GLASS), (6.6, -9.6, 5.6, 5.6, AMBER), (1.2, -1.8, 5.0, 5.0, blue), (12.4, -2.6, 3.6, 3.6, GLASS)):
        # Glass: dark where it turns away at its rim, the light that has gone through it lying low on the side away from the sun, and a spark where the sun is.
        def lit(X, Y, Z, top, x=x, y=y, z=z, r=r):
            a, b = (X - x) / r, ((Y - y) - (Z - z)) / (1.03 * r); d = np.hypot(a, b); return -1.7 + 0.2 * (d < 0.5) - 0.9 * np.clip((d - 0.72) / 0.28, 0, 1) + 3.0 * np.clip(1 - np.hypot(a - 0.34, b - 0.40) / 0.42, 0, 1) + np.where(np.hypot(a + 0.36, b + 0.40) < 0.20, 4.0, 0)
        m = ball(v, x, y, z, r); v.add(m, tones, soft=1.0, tone=0.0, tex=lit, edge=0.0); a, b = (v.X - x) / r, ((v.Y - y) - (v.Z - z)) / (1.03 * r)
        v.add(m & (np.abs(a + 0.10 - 0.42 * b * b) < 0.62 / r) , ROPE, soft=1.0, tone=0.2, edge=0.0); v.add(m & (np.abs(b - 0.02 - 0.34 * (1 - a * a)) < 0.62 / r), ROPE, soft=1.0, tone=0.0, edge=0.0)
    v.add(v.tube([(14, 2, 0.8), (18, 3.0, 0.8), (20.0, -1.5, 0.8), (16.5, -4.0, 0.8)], 0.95), ROPE, soft=0.6, tone=0.3); drift(v, -13, 0.5, 6, 3, 1.8, 9); return made(v)


def boat():
    """8. An old boat, over on its side and half in the sand: blue-green paint coming off, planks gone, its ribs, the sand that has run in, a crab's kind of house."""
    v = Vox(84, 46, 34, front=12); yaw, roll = math.radians(9), math.radians(17); X, Y, Z = v.X, v.Y + 11.0, v.Z + 1.6
    u = X * math.cos(yaw) + Y * math.sin(yaw); w0 = -X * math.sin(yaw) + Y * math.cos(yaw); w = w0 * math.cos(roll) + (Z - 3) * math.sin(roll); h = -w0 * math.sin(roll) + (Z - 3) * math.cos(roll) + 3; u = u + 0 * Z
    long_ = np.where(u > 0, 33.0, 30.0); plan = np.where(u > 0, np.clip(1 - np.abs(u / long_) ** 1.9, 0, 1) ** 0.92, np.clip(1 - np.abs(u / 41.0) ** 2.6, 0, 1) ** 0.8); beam = 11.2 * plan * (0.66 + 0.34 * np.clip(h / 9.0, 0, 1) ** 0.7); top = 10.0 + 4.6 * np.clip(u / 33, 0, 1) ** 2 + 1.6 * np.clip(-u / 30, 0, 1) ** 2
    out = (np.abs(w) < beam) & (h > 0) & (h < top) & (np.abs(u) < long_); within = (np.abs(w) < beam - 1.5) & (h > 1.6) & (u > -28.2) & (u < 30.5)
    planks = lambda x, y, z, top_: 0 * x
    hu = np.broadcast_to(h, v.id.shape); uu = np.broadcast_to(u, v.id.shape); ww = np.broadcast_to(w, v.id.shape); gone = field(uu * 0.9 + 60, hu * 1.6 + 60, 4.0, 12)
    def told(f):
        """A tone by where a cube is in the boat itself, for a texture that only knows its place in the picture's space."""
        def tex(x, y, z, top_): i, j, k = (np.round(z + v.under - 0.5).astype(int), np.round(y + v.back - 0.5).astype(int), np.round(x + v.W / 2 - 0.5).astype(int)); return f(uu[i, j, k], ww[i, j, k], hu[i, j, k])
        return tex
    side = told(lambda a, b, c: np.where(np.mod(c + 0.2, 2.5) < 0.75, -1.3, 0) + np.where((specks((a * 0.5 + 60).astype(int), (c / 2.5 + 40).astype(int), 5) < 0.12), -0.6, 0))
    hull = out & ~within; bare = hull & (gone > 0.60); v.add(hull, PAINT, tone=0.3, tex=side); v.add(bare, BLEACH, tone=-0.2, tex=side); v.add(hull & (h > top - 1.5), BLEACH, tone=0.7)
    inside = (np.abs(w) < beam - 1.5) & (h > 1.0) & (h < top) & (u > -28.2) & (u < 30.5)
    for a in range(-24, 28, 6): v.add(inside & (np.abs(u - a) < 0.9) & ((np.abs(w) > beam - 3.0) | (h < 2.6)), BLEACH, tone=-0.5)
    for a in (-13, 9): v.add((np.abs(w) < beam - 0.6) & (np.abs(u - a) < 2.2) & (h > 6.4) & (h < 7.8), BLEACH, tone=0.4, tex=told(lambda q, b, c: np.where(np.mod(q + 40, 2.2) < 0.7, -0.8, 0)))
    # planks gone from the side that is turned to us, toward the stern; the sand that has run in
    hole = (w > 0) & (u > -22 + 2.2 * np.sin(hu * 1.9)) & (u < -5 + 2.6 * np.sin(hu * 1.3 + 1)) & (h > 4.6 + 1.2 * np.sin(uu * 0.8)) & ~(np.abs(np.mod(u + 24, 6) - 0) < 1.0); v.cut(hole & hull)
    v.add((np.abs(w) < 1.3) & (np.abs(u - 31.8) < 1.5) & (h > 0) & (h < 18.5), BLEACH, tone=0.5)
    v.add(inside & (Z - 1.6 < 3.4 - 0.11 * (Y - 0) + 1.6 * (field(X + 60, Y + 60 + 0 * Z, 7.0, 6) - 0.5)) & ~v.full, SAND, soft=1.0, tone=-0.2, edge=0.0)
    strands(v, [[(-20, 1.5, 1), (-19, -0.5, 6), (-17, -5, 9)], [(24, -1.5, 1), (25, -5, 9), (24, -8, 13)]]); barnacles(v, [(12, 0.4, 3.0), (14, 0.2, 4.6), (16.5, -0.6, 2.8), (-6, 1.0, 2.6)])
    for (x, y, rx, ry, hh, s) in ((-24, -1.5, 9, 5.5, 4.2, 1), (4, 1.0, 14, 3.4, 2.4, 2), (26, -6, 7, 5.5, 3.6, 3), (-30, -12, 4, 6, 2.6, 4)): drift(v, x, y, rx, ry, hh, s)
    return made(v)


def anchor():
    """9. An anchor left standing in the sand, rusted, a bit of rope still on its ring."""
    v = Vox(52, 28, 42, front=8); rust = lambda x, y, z, top: 1.3 * (field(x + 50, y - z + 80, 3.4, 4) - 0.5); v.add(v.tube([(-3.0, -5, 0, 2.3), (4.4, -7.6, 26, 1.8)]), RUST, soft=0.8, tone=0.2, tex=rust)
    v.add(v.tube([(-2.6, -5, 1.6, 2.4), (-7.0, -4.2, 2.2, 2.2), (-11.6, -3.4, 5.2, 1.9), (-14.2, -3.0, 10.4, 1.4)]), RUST, soft=0.8, tone=0.3, tex=rust)
    q = (v.X + 13.4) * 0.92 + (v.Z - 9.4) * 0.30; t = (v.Z - 5.2) / 8.6; v.add((np.abs(v.Y + 2.2) < 1.0) & (np.abs(q) < 3.9 * np.clip(1 - np.abs(t - 0.36) * 1.55, 0, 1)) & (t > 0) & (t < 1), RUST, tone=0.7, tex=rust)
    v.add(v.tube([(-6.6, -3.4, 22.4), (14.4, -11.8, 20.0)], 1.9), BLEACH, soft=0.6, tone=0.2, tex=lambda x, y, z, top: np.where(np.mod(x + 40, 9) < 1.0, -1.2, 0)); ring = [(5.2 + 3.3 * math.cos(a), -7.8, 29.6 + 3.3 * math.sin(a)) for a in np.linspace(0, 2 * math.pi, 17)]; v.add(v.tube(ring, 1.0), RUST, soft=0.6, tone=0.7)
    v.add(v.tube([(5.2, -7.0, 26.4), (9.0, -5.4, 20), (8.0, -3.8, 11), (11.6, -1.6, 3), (16, 0.6, 0.9), (20.5, -0.5, 0.9), (21, -4.5, 0.9), (17, -5.6, 0.9)], 1.0), ROPE, soft=0.6, tone=0.5)
    strands(v, [[(-1.0, -4.2, 9), (0.4, -3.4, 5), (1.0, -2.4, 0.8)]]); drift(v, -1, -1.6, 8.5, 4.6, 3.0, 5); drift(v, 7, -1.0, 6, 3, 1.4, 6); return made(v)


def driftwood(seed=0):
    """10. A tree the sea has brought and bleached: its trunk bent, lying on its side, and what is left of its roots standing up at one end like a hand."""
    trunk = [(-15, -5.4, 4.6, 3.9), (-4, -7.0, 4.2, 3.5), (9, -6.4, 3.4, 2.9), (19, -4.4, 2.8, 2.2), (27, -3.2, 2.4, 1.3)]
    roots = [[(-15, -5.4, 5.0, 3.0), (-18, -6.4, 9.6, 1.7), (-17.4, -6.8, 14.6, 0.9), (-15.4, -7.0, 17.4, 0.45)], [(-15.5, -5.2, 5.0, 3.0), (-21.5, -6.4, 8.4, 1.6), (-25.2, -7.0, 12.4, 0.8), (-26.0, -7.2, 14.6, 0.4)], [(-15.5, -5.0, 4.4, 2.8), (-23, -4.4, 4.4, 1.5), (-28.6, -3.4, 5.6, 0.7), (-30.8, -3.0, 7.4, 0.4)],
             [(-15.5, -4.6, 3.6, 2.6), (-21.4, -1.8, 1.8, 1.5), (-26.6, 0.4, 0.9, 0.7)], [(-14.5, -5.0, 4.0, 2.6), (-16.2, -0.6, 3.0, 1.4), (-18.6, 2.6, 1.0, 0.7)], [(-14, -6.4, 5.4, 2.6), (-12.6, -8.6, 10.4, 1.3), (-10.2, -9.4, 13.4, 0.5)]]
    boughs = [[(6, -6.6, 4.6, 2.2), (9.4, -9.0, 9.0, 1.4), (12.6, -10.2, 11.6, 0.6)], [(17, -4.6, 3.6, 1.6), (20.4, -2.0, 5.6, 0.9), (22.6, -1.0, 7.0, 0.45)]]
    def skin(x, y, z):
        q = (x, y, z); d = So.limbs(q, trunk, 1.8)
        for r in roots: d = So.join(d, So.limbs(q, r, 1.0), 1.7)
        for r in boughs: d = So.join(d, So.limbs(q, r, 1.0), 1.4)
        return d
    def grain(x, y, z, n):
        a = (y - z) * 1.5 + 1.2 * np.sin(x * 0.16); g = field(x * 0.16 + 40 + seed, a + 60, 1.5, 7 + seed); knot = np.hypot((x + 2) * 0.8, (y - z) + 11.0); return 0.2 + np.where(g > 0.66, 0.8, 0) - np.where(g < 0.32, 1.1, 0) - np.where((knot < 2.0) & (knot > 1.0), 1.4, 0)
    s = So.seen(skin, 76, 16, 7, 22, BLEACH, grain, base=1.0, sun=3.0, fill=1.5, close=1.2); s.heaps = [(-6, 1.0, 12, 2.6, 1.4, 1), (14, 0.8, 9, 2.4, 1.0, 2)]; return s


CRAB_TONES = dict(a="#ffd0a4", b="#fb9f70", c="#ea7350", d="#c04a40", e="#7f2734", w="#fffaf0", k="#241a28")
CRABS = [
    ["..bb...........bb..", ".bccb..w...w..bccb.", ".c.dc..k...k..cd.c.", ".c..d..c...c..d..c.", "..ccd.cbbbbbc.dcc..", "...ddcbaaabbbcdd...", "..e.dcbaabbbbcd.e..", ".e.edcbbbbbbccde.e.", ".e.e.ddcccccdd.e.e.", "e..e..eedddee..e..e", "e...e.........e...e"],
    ["...................", "..bb...w...w...bb..", ".bccb..k...k..bccb.", ".c.dc..c...c..cd.c.", ".cccd.cbbbbbc.dccc.", "...ddcbaaabbbcdd...", "..e.dcbaabbbbcd.e..", "..e.dcbbbbbbccd.e..", ".e.e.ddcccccdd.e.e.", ".e.e..eedddee..e.e.", "..e.e.........e.e.."],
]


def crab(step=0):
    """11. A shore crab, larger than the hidden beach's: a broad shell, six legs, its claws held before it, its eyes on stalks. Two steps of its run."""
    from glade import cast
    import lively; s = lively.drawn(CRABS[step], CRAB_TONES); s.heaps = []; s.cast = cast(s) > 0.2; return s


# ------------------------------------------------------------------------------------------------------------ the gulls

WHITE = ramp("#8f9ab0", "#b4bdcc", "#d4dae2", "#eaeef1", "#f8faf9", "#ffffff", "#ffffff")
MANTLE = ramp("#4d5a72", "#66748c", "#8390a4", "#9facbc", "#bac5d0", "#d4dce2", "#eef2f4")


def gull(look="stands", west=False):
    """A gull on its feet: white, a grey back, black at the ends of its wings, a yellow bill. `look`: it stands, or bows its head to what it has found."""
    dip = look == "pecks"; m = -1 if west else 1; hx, hz = (8.6, 4.0) if dip else (4.9, 12.4)
    def skin(x, y, z):
        q = (x * m, y, z); body = So.join(So.egg(q, (-0.6, -4, 6.9), (5.0, 3.0, 2.9)), So.limb(q, (-4.0, -4, 7.0, 2.0), (-9.6, -4.2, 6.6, 0.7)), 1.6); neck = So.limb(q, (2.6, -4, 8.2, 2.3), (hx, -4, hz, 2.0)); return So.join(body, neck, 1.6)
    def dress(x, y, z, n):
        a = x * m; wing = (z > 6.4 + 0.22 * a + 0.0 * y) & (a < 2.4) & (a > -7.2); tip = (a < -5.6) & (z > 5.8) & (y > -9); return np.where(tip, -3.2, np.where(wing, 0.2, 0.5)), np.where(wing | tip, 1, 0)
    s = So.seen(skin, 34, 12, 6, 20, [WHITE, MANTLE], dress, base=1.6, sun=2.5, fill=1.5, close=0.9)
    def dot(x, z, c, y=-2.0): i, j = int(math.floor(y - z)) + s.oy, int(math.floor(x * m)) + s.ox; s.on[i, j] = True; s.rgb[i, j] = np.array([int(c[k:k + 2], 16) for k in (1, 3, 5)], F)
    for k in range(3): dot(hx + (1.2 + 0.5 * k if dip else 1.9 + k), hz - (2.0 + k if dip else 0.2), "#f2b52e" if k < 2 else "#e0762a", -4)
    dot(hx + 0.7, hz + 0.6, "#2c2f3a", -3.0)
    for k in range(4): dot(-0.2, k + 0.2, "#e58a5a", -2.6); dot(1.8, k + 0.2, "#c96f48", -4.6)
    dot(0.8, 0.2, "#e58a5a", -2.6); dot(2.8, 0.2, "#c96f48", -4.6); s.heaps = []; return s


def gull_flying(heading=0, beat=0.15, glide=False):
    """And on the wing, by the model the game's birds were made with (look_birds_3d.py): the picture, its foot under its middle, and where its shadow falls for a height."""
    import look_birds_3d as B
    B.SHAPES["gull"] = dict(body=(5.0, 2.1, 1.9), head=1.8, beak=1.7, wing=12.0, chord=3.2, tail=3.6, tailw=2.0)
    m = B.Model("gull", dict(H="#f4f6f6", T="#fbfcfb", U="#eef1f2", B="#a9b5c2", W="#a4b0be", A="#f2f4f4", K="#f2b52e", X="#c4ced8")); m.tones["flight"] = [np.array(c, float) for c in ((44, 48, 60), (70, 76, 90), (112, 120, 134))]
    rgb, on, (ax, ay) = m.draw(heading, beat, glide=glide); s = Sheet(on.shape[1], on.shape[0], ax, ay); s.on[:] = on; s.rgb[:] = rgb; s.cast = None; s.heaps = []; s.shadow = m.shadow; return s


# ------------------------------------------------------------------------------------------------------------ setting them down

def heaped(img, x, y, heaps, front):
    """The sand blown up against a thing whose foot is at (x, y): the ground's own colours, raised, light toward the sun and dark away from it. Behind the thing first, before it once it is drawn."""
    if not heaps: return
    x0, x1 = int(min(a - r for a, _, r, _, _, _ in heaps)) - 2, int(max(a + r for a, _, r, _, _, _ in heaps)) + 3; y0, y1 = int(min(b - r for _, b, _, r, _, _ in heaps)) - 2, int(max(b + r for _, b, _, r, _, _ in heaps)) + 3
    gy, gx = np.mgrid[y0:y1, x0:x1].astype(F); high = np.zeros(gx.shape, F)
    for (a, b, rx, ry, h, seed) in heaps: d = np.clip(1 - ((gx - a) / rx) ** 2 - ((gy - b) / ry) ** 2 - 0.5 * (field(gx + 60, gy + 60, 4.0, 40 + seed) - 0.5), 0, 1); high = np.maximum(high, h * d ** 0.8)
    sx, sy = np.gradient(high, axis=1), np.gradient(high, axis=0); lit = np.clip(-(sx * 0.62 + sy * 0.42), -1, 1); k = 1 + np.select([lit > 0.42, lit > 0.12, lit < -0.42, lit < -0.12], [0.055, 0.03, -0.17, -0.09], 0.0); base = img.copy()
    for j in range(high.shape[0]):
        if (y0 + j > 0) != front: continue
        for i in np.nonzero(high[j] > 0.30)[0]:
            c = base[min(max(y + y0 + j, 0), img.shape[0] - 1), min(max(x + x0 + i, 0), img.shape[1] - 1)] * k[j, i]; r = y + y0 + j - int(round(high[j, i]))
            for q in range(r, y + y0 + j + 1):
                if 0 <= q < img.shape[0] and 0 <= x + x0 + i < img.shape[1]: img[q, x + x0 + i] = c


def set_down(img, s, x, y, light=(1.0, 1.0, 1.0), up=0, water=False):
    """A thing set on the game's own ground with its foot at (x, y): its shadow, the sand against it, itself."""
    a, b = x - s.ox, y - s.oy - up; h, w = s.on.shape; H, W = img.shape[:2]
    if s.cast is not None and not water: c = s.cast; j, i = np.nonzero(c); q = (j + b >= 0) & (j + b < H) & (i + a >= 0) & (i + a < W); img[j[q] + b, i[q] + a] *= np.array([0.66, 0.63, 0.72], F)
    heaped(img, x, y, s.heaps, False); j, i = np.nonzero(s.on); q = (j + b >= 0) & (j + b < H) & (i + a >= 0) & (i + a < W); j, i = j[q], i[q]; c = s.rgb[j, i] * np.array(light, F)
    img[j + b, i + a] = img[j + b, i + a] * 0.42 + (c * np.array([0.62, 0.86, 0.88], F) + np.array([10, 30, 30], F)) * 0.58 if water else c
    heaped(img, x, y, s.heaps, True)


# ------------------------------------------------------------------------------------------------------------ the two pictures

def sheets(out):
    from PIL import Image, ImageDraw, ImageFont
    B = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"; R = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
    base = np.asarray(Image.open(os.path.join(HERE, "stages", "beach.png")).convert("RGB")).astype(F)
    img = base.copy()
    def flying(img, hd, bt, x, y, up):
        g = gull_flying(hd, bt)
        for (a, b) in g.shadow(up):
            j, i = y + b, x + a
            if 0 <= j < img.shape[0] and 0 <= i < img.shape[1]: img[j, i] *= np.array([0.72, 0.74, 0.80], F)
        set_down(img, g, x, y - up)
    on_sand = [(4, cross(), 232, 54), (10, driftwood(), 198, 98), (7, floats(), 306, 62), (8, boat(), 440, 112), (1, chest(), 262, 104), (9, anchor(), 322, 122), (6, conch(), 210, 146), (2, cask(), 148, 176), (3, bottle(), 88, 196), (11, crab(), 292, 140)]
    for n, s, x, y in sorted(on_sand, key=lambda q: q[3]): set_down(img, s, x, y)
    set_down(img, oyster(), 190, 272, water=True); set_down(img, chest(), 402, 282, water=True)
    set_down(img, gull(), 291, 211); set_down(img, gull(west=True), 392, 160 - 6); set_down(img, gull("pecks"), 176, 198 - 4)
    flying(img, 200, 0.24, 372, 262, 34); flying(img, 160, 0.27, 452, 236, 40)
    K = 3
    im = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((512 * K, 320 * K), 0); d = ImageDraw.Draw(im); f = ImageFont.truetype(B, 26)
    labels = [(1, 262, 112), (2, 148, 184), (3, 88, 204), (4, 226, 64), (5, 190, 282), (6, 210, 155), (7, 306, 71), (8, 440, 121), (9, 318, 131), (10, 206, 107), (11, 292, 149), (12, 318, 205), (1, 402, 292)]
    for n, x, y in labels:
        X, Y = x * K, y * K + 8; d.ellipse([X - 20, Y - 20, X + 20, Y + 20], fill=(28, 24, 34), outline=(248, 226, 170), width=3); t = str(n); w = d.textlength(t, font=f); d.text((X - w / 2, Y - 16), t, font=f, fill=(255, 244, 214))
    im.save(os.path.join(out, "finds-on-the-beach.png"))

    # each of them close by
    sand = base[60:112, 262:330]
    def ground(w, h):
        t = np.concatenate([sand[16:50, 8:60], sand[16:50, 8:60][:, ::-1]], 1); t = np.concatenate([t, t[::-1]], 0); return np.tile(t, (h // t.shape[0] + 1, w // t.shape[1] + 1, 1))[:h, :w].copy()
    plain = base[96:120, 196:226]
    def smooth_ground(w, h):
        t = np.concatenate([plain, plain[:, ::-1]], 1); t = np.concatenate([t, t[::-1]], 0); return np.tile(t, (h // t.shape[0] + 1, w // t.shape[1] + 1, 1))[:h, :w].copy()
    sea = base[250:282, 210:262]
    def water(w, h):
        t = np.concatenate([sea, sea[:, ::-1]], 1); t = np.concatenate([t, t[::-1]], 0); return np.tile(t, (h // t.shape[0] + 1, w // t.shape[1] + 1, 1))[:h, :w].copy()
    cards = [
        (1, "Sea chest", "Rare. On the sand, or sunk.", lambda g: (set_down(g, chest(), 28, 44), set_down(g, chest(True), 68, 44)), 0),
        (2, "Cask", "Food, ale, torches, arrows.", lambda g: set_down(g, cask(), 48, 44), 0),
        (3, "Letter in a bottle", "Puts a cross on your map.", lambda g: set_down(g, bottle(), 46, 40), 0),
        (4, "The cross", "Dig here: the best chest of all.", lambda g: set_down(g, cross(), 52, 46), 0),
        (5, "Oyster", "Opens now and then. A pearl.", lambda g: (set_down(g, oyster(False), 28, 42), set_down(g, oyster(), 68, 44)), 1),
        (6, "Great shell", "A horn you can blow.", lambda g: set_down(g, conch(), 46, 42), 0),
        (7, "Net and glass floats", "Lamps for your house, 3 colours.", lambda g: set_down(g, floats(), 46, 44), 0),
        (8, "Old boat", "Parts for a boat of your own.", lambda g: set_down(g, boat(), 49, 47), 0),
        (9, "Anchor", "Good iron. For your boat too.", lambda g: set_down(g, anchor(), 48, 48), 0),
        (10, "Driftwood", "A pale wood to build with.", lambda g: set_down(g, driftwood(), 52, 40), 0),
        (11, "Crab", "Runs away sideways. Just life.", lambda g: (set_down(g, crab(), 30, 40), set_down(g, crab(1), 66, 42)), 0),
        (12, "Gulls", "Sit on the rocks, fly up near you.", lambda g: (set_down(g, gull(), 24, 46), set_down(g, gull("pecks"), 50, 47), flying(g, 180, 0.24, 78, 42, 14)), 0),
    ]
    CW, CH, k = 98, 56, 5; pad = 18; tw, th = CW * k, CH * k + 96; cols = 2; rows = (len(cards) + 1) // 2
    W, H = cols * tw + (cols + 1) * pad, rows * (th + pad) + pad
    sheet = Image.new("RGB", (W, H), (22, 19, 28)); d = ImageDraw.Draw(sheet); f1, f2, f3 = ImageFont.truetype(B, 28), ImageFont.truetype(R, 24), ImageFont.truetype(B, 26)
    for q, (n, name, says, put, wet) in enumerate(cards):
        g = water(CW, CH) if wet else smooth_ground(CW, CH); put(g); x, y = pad + (q % 2) * (tw + pad), pad + (q // 2) * (th + pad)
        sheet.paste(Image.fromarray(np.clip(g, 0, 255).astype(np.uint8)).resize((tw, CH * k), 0), (x, y))
        d.rectangle([x, y + CH * k, x + tw - 1, y + th - 1], fill=(38, 33, 46)); d.ellipse([x + 10, y + 10, x + 54, y + 54], fill=(28, 24, 34), outline=(248, 226, 170), width=3); t = str(n); w = d.textlength(t, font=f3); d.text((x + 32 - w / 2, y + 16), t, font=f3, fill=(255, 244, 214))
        d.text((x + 14, y + CH * k + 10), name, font=f1, fill=(255, 236, 190)); d.text((x + 14, y + CH * k + 50), says, font=f2, fill=(222, 214, 226))
    sheet.save(os.path.join(out, "finds-close-by.png")); print("written: finds-on-the-beach.png and finds-close-by.png")


if __name__ == "__main__": sheets(sys.argv[1])
