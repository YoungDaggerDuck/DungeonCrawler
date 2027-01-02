# How a goblin's hut meets the ground. Of half a boat, how it stands in the sand (the owner, 31 December 2026: "The tacks etc. don't seem natural! Soften and improve"; of one driven in deep behind a high bank: "No closer to before! Just a little sand and shading up the edges"; and then: "Perfect it!"): upright, all of it
# seen. Its foot is set by hand, pixel by pixel: before the door one clean line with a lit lip of sand, and at each post a small heap that has run up its edge, bright on its upper left and in shade on its lower right, in the strand's own five tones, as the finds' sand is (finds.py). And of every hut, the shade that its shape throws.
import math
import numpy as np

SANDS = {1: (188, 145, 99), 2: (205, 162, 112), 3: (218, 177, 125), 4: (230, 194, 142), 5: (241, 213, 164)}
# Of each boat: (from column, to column, the last row on which one sees its floor); then its heaps, row by row, from a column on.
FLOORS = (((-8, -5, 1), (-4, -1, 2), (0, 3, 3), (4, 7, 4)), ((-9, -6, 4), (-5, -2, 3), (-1, 2, 2), (3, 6, 1), (7, 7, 0)), ((-8, -4, 1), (-3, 3, 2), (4, 9, 3)))
HEAPS = (
    ((-5, -16, "5"), (-4, -17, "54"), (-3, -17, "545"), (-2, -18, "5444"), (-1, -19, "544445"), (0, -19, "54444455"), (1, -19, "3444444555"), (2, -19, "23344444444"), (3, -18, "2233333333"), (4, -17, "12222233"), (5, -15, "111222"),
     (-1, 13, "5"), (0, 13, "54"), (1, 12, "543"), (2, 11, "54432"), (3, 11, "544332"), (4, 11, "5443322"), (5, 7, "55554433322"), (6, 6, "544443332221"), (7, 6, "3333322221"), (8, 7, "22222111"), (9, 9, "1111")),
    ((-2, -15, "5"), (-1, -15, "54"), (0, -16, "544"), (1, -17, "54445"), (2, -18, "544444"), (3, -18, "5444445"), (4, -18, "344444555"), (5, -18, "23344444444"), (6, -17, "2233333333"), (7, -16, "12222333"), (8, -14, "111222"),
     (-6, 14, "5"), (-5, 14, "54"), (-4, 14, "543"), (-3, 14, "5432"), (-2, 14, "54332"), (-1, 13, "544332"), (0, 8, "55555443322"), (1, 7, "444444333221"), (2, 7, "33333332221"), (3, 8, "222222211"), (4, 10, "11111")),
    ((-4, -17, "5"), (-3, -18, "54"), (-2, -18, "544"), (-1, -19, "5444"), (0, -19, "54445"), (1, -19, "3444455"), (2, -19, "23444455555"), (3, -19, "2233344444"), (4, -18, "12223333"), (5, -16, "111222"),
     (-3, 14, "5"), (-2, 13, "54"), (-1, 13, "543"), (0, 13, "5432"), (1, 13, "54332"), (2, 13, "544332"), (3, 13, "5443322"), (4, 10, "5555443322"), (5, 8, "544443332221"), (6, 8, "3333322221"), (7, 9, "22222111"), (8, 11, "1111")))

# How broad a hut is at a height, half across, in art pixels: skins over bent poles, columns with a hide over them, half a boat on its end.
HIDES, COLUMNS, BOATS = ((0, 15.4), (6, 14.8), (12, 12.0), (17, 7.4), (21, 2.0)), ((0, 14.4), (9, 14.2), (14, 11.6), (18, 6.6)), ((0, 13.2), (3, 13.4), (9, 13.4), (15, 11.8), (21, 8.6))
PLUM, WARM = (38, 26, 44), (96, 58, 36); FLAT, RIM = 104, 40                                                                 # (the game makes it warm on sand itself: ArtLibrary.OnSand)


def shade(shape, front, yaw=0.0, reach=12.0, across=.6, down=.10):
    """What its shape throws, as {(row, column): how much}: what it is like at each height, seen from above, pushed over to the right and a very little down the screen by that height. Of a boat nothing comes before its door (`front`)."""
    zs, rs = [a for a, _ in shape], [b for _, b in shape]; c, s = math.cos(math.radians(-yaw)), math.sin(math.radians(-yaw)); on = set()
    for r in range(-24, 24):
        for q in range(-24, 34):
            for z in np.arange(0, reach + .01, .5):
                half = np.interp(z, zs, rs); x, y = q + .5 - across * z, (r + .5 - down * z) / .8; u, v = x * c + y * s, -x * s + y * c
                if (u / half) ** 2 + (v / (half * .92)) ** 2 <= 1 and v <= front: on.add((r, q)); break
    out = {k: FLAT for k in on}
    for r, q in on:
        for a, b in ((0, 1), (0, -1), (1, 0), (-1, 0)): out.setdefault((r + a, q + b), RIM)
    return out


def standing(p, k, thrown):
    """A boat ({(row, column): colour}, what shines) as it stands in the sand."""
    im, lit = dict(p[0]), p[1]; sand = {}
    for a, b, last in FLOORS[k]:
        for c in range(a, b + 1):
            for r in range(last + 1, last + 6): im.pop((r, c), None)
            r = last
            while (r, c) not in im and r > -12: r -= 1
            for q in range(r + 1, last + 1): im[q, c] = im[r, c]
            sand[last + 1, c] = 5 if c < b - 1 or c < 0 else 4; sand[last + 2, c] = 3
    for r, c0, row in HEAPS[k]:
        for i, t in enumerate(row): sand[r, c0 + i] = int(t)
    # Up under the bow it is one dark, with nothing to be seen in it.
    for (r, c), q in list(im.items()):
        if -30 < r < -22 and abs(c) < 7 and max(q[:3]) < 150 and all(any((r, c + s * d) in im and max(im[r, c + s * d][:3]) > 150 for d in range(1, 9)) for s in (-1, 1)): im[r, c] = (40, 29, 33)
    # Under the sand nothing is seen; and up from it the wood gets lighter, over three pixels.
    for c in {c for _, c in im}:
        rows = sorted(r for r, cc in im if cc == c); first = next((r for r in range(rows[0] + 1, 20) if (r, c) in sand), 99)
        for r in rows:
            if r >= first: del im[r, c]
    low = {c: max(r for r, cc in im if cc == c) for c in {c for _, c in im}}
    for (r, c), q in list(im.items()):
        much = {0: .26, 1: .14, 2: .05}.get(low[c] - r, 0) if low[c] > -7 else 0
        if much: im[r, c] = tuple(round(((1 - much) * a + much * b) / 14) * 14 for a, b in zip(q, (60, 36, 26)))
    for (r, c), t in sand.items(): much = thrown.get((r, c), 0) / 255; im[r, c] = tuple((1 - much) * a + much * b for a, b in zip(SANDS[t], WARM))
    return im, {k_ for k_ in im if k_ in lit and k_ not in sand}
