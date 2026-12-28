# Basalt as it stands where it cooled slowly: six-sided columns, close together, each broken off at a height of its own; moss on the heads of those that catch the damp, and a glow low down between those that are near the fire (27 December 2026; for the border of moss and ash, borderland.py).
# Two things are made of them: a stand on its own tiles (`stand`: one function of place, solid.py, hard at its edges, since stone that cracked has edges), and a wall (`wall`): a block of the game's own size, a tile high under half a tile of top, four columns to a tile, so that it is dug out tile by tile.
#
#   python3 -W ignore tools/mockups/basalt.py out.png          a few stands and a stretch of wall, large, beside the explorer

import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import field  # noqa: E402
from kit import h, ramp  # noqa: E402
from solid import F, seen  # noqa: E402

STONE = ramp("#2c2a35", "#383644", "#474556", "#5a586b", "#706e83", "#8b89a0", "#aba9be", "#cbc9da")
GLOW = ramp("#6e2019", "#a8321c", "#dc541c", "#fa8226", "#ffb440", "#ffe48c")
MOSS = ramp("#23382c", "#2d4c30", "#3b6436", "#517d3e", "#709b49", "#98bd5c", "#c4dc80")
S3 = np.sqrt(3.0) / 2


def shining(s):
    """Of a picture the part that glows by itself."""
    from kit import Sheet
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:] = s.on & (s.kind == 1); o.rgb[:] = s.rgb; return o


def six(x, y, r):
    """How far a place lies from the side of a six-sided column about the middle, a flat side to the south."""
    x, y = np.abs(x), np.abs(y); return np.maximum(y, x * S3 + y * 0.5) - r


def stand(seed=0, n=9, wide=2.4, r=5.8, tall=30, hot=0.0, moss=0.5, deep=0.8, damp=(-0.6, -0.3)):
    """
    A stand of columns about its middle, the tallest at its back; `wide`: how many columns across; `hot`: how much still glows in the cracks low down between them; `moss`: how many of their heads are green, those toward `damp` first.
    """
    step = 2 * r + 0.25; at = []
    for j in range(-4, 5):
        for i in range(-5, 6):
            x, y = i * step * S3 + 0.0, j * step + (0.5 * step if i % 2 else 0.0); d = np.hypot(x / wide, y / (wide * deep)) / step * 1.0 + 0.34 * (h(i, j, 70 + seed) - 0.5); at.append((d, x, y, i, j))
    at.sort(); at = at[:n]; far = at[-1][0]; at = [(d / far, *q) for (d, *q) in at]; south = max(a[2] for a in at); C = []
    for (d, x, y, i, j) in at:
        back = np.clip((south - y) / (2.2 * step), 0, 1); side = min(1.0, abs(x) / (step * wide * 0.62)); up = tall * (0.30 + 0.66 * back) * (0.66 + 0.60 * h(i, j, 80 + seed)) * (1.0 - 0.52 * side ** 1.4); C.append((x, y - south - r - 1.5, max(4.0, round(up)), i, j, 0.16 * (h(i, j, 81 + seed) - 0.5), 0.16 * (h(i, j, 82 + seed) - 0.5)))
    green = [0.5 + 0.5 * h(q[3], q[4], 83 + seed) - 0.35 * ((q[0] * damp[0] + (q[1] + 12) * damp[1]) / (step * wide)) for q in C]; order = np.argsort(green); mossy = np.zeros(len(C), bool); mossy[order[: int(round(moss * len(C)))]] = True
    def each(x, y, z):
        D = np.full(x.shape, 99.0, F); K = np.zeros(x.shape, int)
        for k, (cx, cy, up, i, j, a, b) in enumerate(C): d = np.maximum(six(x - cx, y - cy, r - 0.28), (z - up - a * (x - cx) - b * (y - cy))); m = d < D; D[m] = d[m]; K[m] = k
        return D, K
    f = lambda x, y, z: each(x, y, z)[0] * 0.92
    def dress(x, y, z, n_):
        D, K = each(x, y, z); c = np.array([[q[0], q[1], q[2]] for q in C], F)[K]; top = n_[:, 2] > 0.7; edge = -six(x - c[:, 0], y - c[:, 1], r); own = np.array([h(q[3], q[4], 84 + seed) for q in C], F)[K] - 0.5; u, v = x - c[:, 0], y - c[:, 1]; down = c[:, 2] - z
        t = 0.9 * own + np.where(top, 0.35 + 0.95 * (edge < 1.1) * (u + v < -1.0) - 0.75 * (edge < 1.1) * (u + v > 2.0), np.where(np.abs(u) < r * 0.52, 0.25, 0.0) + 0.55 * (down < 1.2) - 0.055 * np.clip(down, 0, 18)); joint = np.abs((down + 5.0 * (own + 0.5)) % 8.0 - 4.0) > 3.45; t = np.where(~top & joint & (down > 3), t - 0.8, t); which = np.zeros(len(x), int)          # jointed across, every so often
        hang = 1.0 + 3.4 * field(x * 1.4 + 30, y * 1.4 + 30, 2.2, 85 + seed); m = mossy[K] & np.where(top, True, down < hang); t = np.where(m, np.where(top, 0.25 + 0.6 * (edge < 1.1) * (u + v < -1.0) - 0.5 * (edge < 1.1) * (u + v > 2.0), 0.55 - 0.25 * down) + 1.5 * (field(x * 1.3, y * 1.3 + z, 2.6, 86 + seed) - 0.5), t); which = np.where(m, 2, which)
        if hot: q = ~top & (each(x + n_[:, 0] * 3.4, y + np.maximum(n_[:, 1], 0) * 2.0, z)[0] < 1.6) & (z < 13 * (0.5 + field(x + 30, z + 30, 5, 87 + seed))) & (which == 0) & (field(x * 0.7 + 80, y * 0.7 + 80, 9, 88 + seed) > 0.62 - 0.4 * hot); t = np.where(q, 2.6 - 0.18 * z, t); which = np.where(q, 1, which)
        return t, which
    w = int(2 * (max(abs(q[0]) for q in C) + r + 4)); back = int(-min(q[1] for q in C) + r + 4); return seen(f, w + w % 2, back, 4, int(max(q[2] for q in C)) + 5, [STONE, GLOW, MOSS], dress, base=1.10, sun=2.9, fill=1.5, close=1.1)


# ------------------------------------------------------------------------------------------------------------ the wall

HX, HY = 8, 8                                                                   # a column to each eight pixels across and down, every other row of them half a step lower: four to a tile, alike from tile to tile only in where they stand


def lattice(W, H):
    """Where the columns stand: their middles, in pixels, the farthest first, each with its place in the pattern."""
    return sorted((j * HY + 2 + (4 if i % 2 else 0), i * HX + 4, i, j) for j in range(-1, H // HY + 2) for i in range(-1, W // HX + 1))


def cut(r=4.15):
    """The head of one, as a small mask: its own pixels, those of its edge that lie toward the light, and those away from it."""
    yy, xx = np.mgrid[-6:7, -6:7].astype(F); d = six(xx, yy, r); on = d < 0; rim = on & (d > -1.15); return on, rim & (xx + yy < -1.5), rim & (xx + yy > 2.5)


def wall(tiles, open_, damp=None, heat=None, seed=0):
    """
    The picture of a wall of columns on `tiles` (rows of yes and no), as the game draws a block: its front a tile high on its own tile, its top half a tile up the screen. `open_`: which tiles are open ground; `damp(x, y)` and `heat(x, y)`: 0 to 1, how green its heads are there, and how much glows at its foot.
    Gives colours, which pixels are its own, and which of them shine.
    """
    th, tw = tiles.shape; H, W = th * 16, tw * 16; rgb, on, lit = np.zeros((H, W, 3), F), np.zeros((H, W), bool), np.zeros((H, W), F); damp = damp or (lambda x, y: 0.0); heat = heat or (lambda x, y: 0.0)
    is_ = lambda x, y: 0 <= int(y) < th and 0 <= int(x) < tw and tiles[int(y), int(x)]
    free = lambda x, y: 0 <= int(y) < th and 0 <= int(x) < tw and open_[int(y), int(x)]
    hexa, up_left, low = cut(); soft = field(np.mgrid[0:H, 0:W][1] * 1.0, np.mgrid[0:H, 0:W][0] * 1.0, 2.8, 95 + seed)
    for (y, x, i, j) in lattice(W, H):
        if not is_(x / 16, y / 16): continue
        front = free(x / 16, (y + 9) / 16) or free(x / 16, (y + 5) / 16); own = h(i, j, 90 + seed); up = 11 + int(round(4 * h(i, j, 91 + seed) ** 1.3)) if front else 8 + int(round(4 * h(i, j, 91 + seed))); g = damp(x / 16, y / 16); green = 0.55 * h(i, j, 92 + seed) + 0.45 * h(i // 3, j // 2, 96 + seed) < g; hot = heat(x / 16, y / 16) * float(np.clip(3.2 * (h((i + 1) // 3, j // 3, 97 + seed) - 0.42), 0, 1)) * (0.5 + 0.5 * h(i, j, 98 + seed)) if front else 0.0
        cx, cy = x, y - up; t0 = 3.3 + 1.7 * (own - 0.5)
        # its sides, from its head to the ground: the front, and a narrow slant to the west (lighter) and to the east (darker)
        for dx in range(-5, 5):
            u = dx + 0.5; slant = 4.0 if abs(u) < 2.4 else 4.0 - (abs(u) - 2.4) * 1.55; foot, top = y + slant, cy + slant; plane = 1.95 if u < -2.4 else 1.5 if u < 2.4 else 0.45
            for r in range(int(round(top)), int(round(foot))):
                X, down = cx + dx, r - top
                if not (0 <= r < H and 0 <= X < W): continue
                t = plane + 0.9 * (own - 0.5) + 0.7 * (down < 1) - 0.075 * down; t -= 0.9 * (abs((down + 5 * own) % 7 - 3.5) > 3.0 and down > 3); c = STONE[int(np.clip(round(t), 0, 7))]; s = 0.0; left = foot - r
                if green and down < 1.0 + 4.0 * h(cx + dx, j, 93 + seed) * (0.4 + g): c = MOSS[int(np.clip(round(2.8 - 0.45 * down - (u > 2.4)), 0, 6))]
                elif hot > 0.12 and abs(u) > 3.2 and left < 10 * hot * (0.55 + 0.45 * h(i, 5, 94 + seed)): c, s = GLOW[int(np.clip(round(3.4 * hot + 1.0 - 0.34 * left), 0, 4))], 1.0
                elif hot > 0.12 and left < 7 * hot: c = STONE[int(np.clip(round(t), 0, 7))] * np.array([1.18, 0.88, 0.80], F) + np.array([18, 4, 0], F) * hot                       # the stone beside it is warm
                rgb[r, X], on[r, X], lit[r, X] = c, True, s
        for (b, a) in zip(*np.nonzero(hexa)):                                                                                       # its head
            r, X = cy + b - 6, cx + a - 6
            if a > 10 or not (0 <= r < H and 0 <= X < W): continue
            c = STONE[int(np.clip(round(t0 + 1.2 * up_left[b, a] - 1.0 * low[b, a]), 0, 7))]
            if green: c = MOSS[int(np.clip(round(2.6 + 0.9 * (own - 0.5) + 1.2 * up_left[b, a] - 1.1 * low[b, a] + 3.2 * (soft[r, X] - 0.5)), 0, 6))]
            rgb[r, X], on[r, X], lit[r, X] = c, True, 0.0
    # the black of what is not seen: from about a tile in from open ground
    seen_ = np.repeat(np.repeat(open_, 16, 0), 16, 1); near_ = np.vstack([seen_[16:], np.zeros((16, seen_.shape[1]), bool)]) | seen_; far = cv2.distanceTransform((~near_).astype(np.uint8), cv2.DIST_L2, 5); gloom = np.clip(1.0 - np.round((far - 17.0) / 1.6) / 6.0, 0, 1); return rgb * gloom[..., None], on, lit * (gloom > 0.9)


JOINT = ramp("#34323e", "#3d3b49", "#444252")
PAVE = ramp("#403e4c", "#494756", "#535161", "#5e5c6d", "#6b697c", "#7c7a8e")
ASH = ramp("#4c4e5e", "#565a6a", "#626678", "#6e7286", "#7c8094")


def floor(tiles, damp=None, heat=None, dust=None, seed=0, lone=0.30):
    """
    The same columns broken off level with the ground: a floor of six-sided heads, a thin dark joint between them. A head belongs to the tile its middle is in, so the edge of such ground is toothed as the stone is; a few stand by themselves a tile out (`lone`).
    `damp`: how many of them are green, `heat`: where a joint still glows, `dust`: how many lie under ash.
    """
    th, tw = tiles.shape; H, W = th * 16, tw * 16; rgb, on, lit = np.zeros((H, W, 3), F), np.zeros((H, W), bool), np.zeros((H, W), F); damp, heat, dust = damp or (lambda x, y: 0.0), heat or (lambda x, y: 0.0), dust or (lambda x, y: 0.0)
    is_ = lambda x, y: 0 <= int(np.floor(y)) < th and 0 <= int(np.floor(x)) < tw and tiles[int(np.floor(y)), int(np.floor(x))]
    hexa, up_left, low = cut(4.6); body, _, _ = cut(3.75); soft = field(np.mgrid[0:H, 0:W][1] * 1.0, np.mgrid[0:H, 0:W][0] * 1.0, 2.8, 105 + seed); out = []
    for (y, x, i, j) in lattice(W, H):
        a, b = x / 16, y / 16; inside = is_(a, b); near = any(is_(a + p, b + q) for p, q in ((0.8, 0), (-0.8, 0), (0, 0.8), (0, -0.8)))
        if inside and h(i, j, 100 + seed) > 0.045 or near and h(i, j, 101 + seed) < lone: out.append((y, x, i, j, inside))
    for (y, x, i, j, inside) in out:                                                                                                # the joints first, wider than the heads
        k = JOINT[int(3 * h(i // 2, j // 2, 109 + seed))]
        for (b, a) in zip(*np.nonzero(hexa)):
            r, X = y + b - 6, x + a - 6
            if 0 <= r < H and 0 <= X < W: rgb[r, X], on[r, X] = k, True
    for (y, x, i, j, inside) in out:
        own = 0.6 * h(i, j, 103 + seed) + 0.4 * h(i // 2, (j + i) // 2, 110 + seed); g, d = damp(x / 16, y / 16), dust(x / 16, y / 16); green = 0.55 * h(i, j, 104 + seed) + 0.45 * h(i // 3, j // 2, 106 + seed) < g; under = 0.5 * h(i, j, 107 + seed) + 0.5 * h(i // 3, j // 2, 108 + seed) < d; sunk = h(i, j, 111 + seed) < 0.10
        for (b, a) in zip(*np.nonzero(body)):
            r, X = y + b - 6, x + a - 6
            if not (0 <= r < H and 0 <= X < W): continue
            u, v = a - 6, b - 6; edge = six(np.float32(u), np.float32(v), 3.75) > -1.0; t = 1.9 + 2.2 * (own - 0.5) + (0.75 * (u + v < -1) - 0.5 * (u + v > 2)) * edge
            if sunk: t = 1.2 - 1.0 * (v < -1.5) - 0.6 * (u < -2) + 0.7 * (v > 2)                                                    # one that has sunk: its far side is in shade
            c = PAVE[int(np.clip(round(t), 0, 5))]
            if green: c = MOSS[int(np.clip(round(1.5 + 0.8 * (own - 0.5) + 0.8 * edge * (u + v < -1) - 0.8 * edge * (u + v > 2) + 2.6 * (soft[r, X] - 0.5)), 0, 4))]
            elif under: c = ASH[int(np.clip(round(1.7 + 1.0 * (own - 0.5) + 0.7 * edge * (u + v < -1) - 0.5 * edge * (u + v > 2) + 1.4 * (soft[r, X] - 0.5)), 0, 4))]
            rgb[r, X], lit[r, X] = c, 0.0
    for (y, x, i, j, inside) in out:                                                                                                # and where it still glows: one or two sides of a head
        hot = heat(x / 16, y / 16) * float(np.clip(3.0 * (h((i + 2) // 4, (j + 1) // 4, 102 + seed) - 0.66), 0, 1))
        if hot < 0.25 or h(i, j, 112 + seed) > 0.55: continue
        side = int(3 * h(i, j, 113 + seed))
        for (b, a) in zip(*np.nonzero(hexa & ~body)):
            r, X, u, v = y + b - 6, x + a - 6, a - 6, b - 6
            if 0 <= r < H and 0 <= X < W and ((side == 0 and v < -2) or (side == 1 and u < -1 and v > -3) or (side == 2 and u > 1 and v > -3)): rgb[r, X], lit[r, X] = GLOW[int(np.clip(round(0.8 + 2.4 * hot), 0, 4))], 0.8
    return rgb, on, lit


if __name__ == "__main__":
    import time
    from PIL import Image
    from wonderkit import sprite
    t = time.time(); W, H = 432, 256; im = np.zeros((H, W, 3), F); yy, xx = np.mgrid[0:H, 0:W]
    def lay(s, x, y, dim=0.95):
        ys, xs = np.nonzero(s.on); V, U = ys - s.oy + y, xs - s.ox + x; ok = (V >= 0) & (V < H) & (U >= 0) & (U < W); c = s.rgb[ys, xs].astype(F); k = getattr(s, "kind", np.zeros(s.on.shape))[ys, xs] == 1; im[V[ok], U[ok]] = (c * np.where(k[:, None], 1.0, dim))[ok]
    rows = ["###########################", "###########################", "###########################", "####.......####....########", "###.........##......#######", "##..................####..#", "##.......##..........##...#", "#........###.....##.......#", "#.........##.....##.......#", "#.........................#", "##.......................##", "##......................###", "###....................####", "####..................#####", "###########################", "###########################"]
    g = np.array([[c == "#" for c in r] for r in rows]); damp, heat = (lambda x, y: np.clip(1.15 - x / 13.0, 0, 0.85)), (lambda x, y: np.clip((x - 12) / 6.0, 0, 1)); im[:] = np.where(xx[..., None] < W * 0.5, np.array([66, 62, 44], F), np.array([92, 96, 112], F)); fl = np.array([[abs(x - 13) < 7.5 + 3 * np.sin(y * 1.3) for x in range(27)] for y in range(16)]) & ~g
    rgb, on, lit = floor(fl, damp=lambda x, y: 0.8 * damp(x, y), heat=heat, dust=lambda x, y: np.clip((x - 15) / 8.0, 0, 0.8)); im[on] = rgb[on] * 0.95; im[on & (lit > 0)] = rgb[on & (lit > 0)]; rgb, on, lit = wall(g, ~g, damp=damp, heat=heat); im[on] = rgb[on] * 0.95; im[on & (lit > 0)] = rgb[on & (lit > 0)]
    lay(stand(0, 13, 2.6), 90, 196); lay(stand(1, 7, 2.0, tall=24, hot=0.9, moss=0.15), 250, 184); lay(stand(2, 4, 1.7, tall=18, moss=0.7), 60, 200); lay(sprite("sprites/explorer-South-0.*.png"), 190, 190); lay(stand(5, 2, 1.2, tall=9, moss=0.0), 330, 196); lay(stand(4, 16, 3.0, tall=42, moss=0.4, hot=0.9), 150, 204) if False else None
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * 3, H * 3), 0).save(sys.argv[1]); print("%.0f s" % (time.time() - t))
