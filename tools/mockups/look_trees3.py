# Mock-ups of trees, round 3 (look_trees2.py is round 2, look_trees.py round 1), for the owner to choose from. Looks only: nothing here is in the game until the owner picks
# (docs/art/process.md, "Looks first"). Round 1 is look_trees.py.
#
# After round 1 (crowns of many small round clumps) the owner, 19 December 2026: "We are getting there, but we have to
# improve the leaves a lot! Look carefully at especially the first image here! Much much closer to that!"
#
# That picture (other people's work: followed in how it is built, never copied), read at its own pixels:
#   - a crown of five greens and no more, the darkest only along its foot; a rounded block of a silhouette, its rim
#     jagged with leaf tips a pixel or two long, never smooth and never round clumps;
#   - inside, a few big masses in tiers (a top, a middle band, a lower band), each lit broadly on its upper left, with a
#     dark seam where one runs under the one in front;
#   - the leaves are the texture: little slanted dabs two or three pixels across, a tone above or below the light there,
#     so a tone's edge is a staircase of leaf tips, not a gradient and not a dither;
#   - the rim a dark green, the foot the darkest, leaf tips hanging a pixel or two;
#   - a broad trunk, straight or with a short fork, lit on its left, streaked, flared at the foot. A birch's is white
#     with a blue cast and dark marks, and its crown often opens on a gap where its branches show.
#
# Round 3, after the owner ("This is not good! ... take this one exactly 1:1 for starters"): the same picture read again.
# Its lit patches are broad, six to twelve pixels across, not specks; each is a spray of leaves whose rim is teeth, and the
# crown's own outline is nothing but the rim of the sprays along its edge. So: big sprays stamped back to front, each
# toothed, lit on its upper left, a tone down along its foot; the outline is their union.
#
# Two kinds, ten of each: a broadleaf and a birch (in its own greens, spring, lime and gold).
#
#   python3 -I tools/mockups/look_trees3.py [out folder]

import importlib.util
import math
import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
spec = importlib.util.spec_from_file_location("look_variants", os.path.join(HERE, "look_variants.py"))
lv = importlib.util.module_from_spec(spec)
spec.loader.exec_module(lv)

h, hexc = lv.h, lv.hexc


def ramp(*hexes):
    return [hexc(x) for x in hexes]


# Five tones a crown, as the owner's picture has: its foot (the darkest), its rim and seams, then three of its body, dark to lit.
LEAVES = {
    "deep": ramp("#032c18", "#073d23", "#0d5b2a", "#1a7e3b", "#249c4c"),
    "forest": ramp("#0e2a10", "#183e18", "#245a22", "#3e8632", "#52a03c"),
    "emerald": ramp("#03281f", "#083b2e", "#0f5640", "#1f8159", "#2c9c68"),
    "olive": ramp("#1e260a", "#2e3a0e", "#435614", "#6c8420", "#88a02c"),
    "birch": ramp("#043523", "#0a4a32", "#16593f", "#388d5e", "#44af66"),
    "spring": ramp("#163010", "#204416", "#33621e", "#5e982c", "#7cb63a"),
    "lime": ramp("#24360c", "#344c10", "#4c6c16", "#7ea024", "#a0be34"),
    "gold": ramp("#3e2608", "#5a380c", "#7e5412", "#c48c22", "#e0b032"),
    "amber": ramp("#3e1a08", "#5a280c", "#7e3c12", "#c46c22", "#e0902e"),
}
OAK = ramp("#2e180e", "#4a2616", "#61341e", "#785129", "#855a2f", "#96693d")
BIRCH = ramp("#1b2033", "#434965", "#6d758d", "#8b93af", "#b3b9d1", "#cdd2e6")
GROUND = ramp("#2f6a2a", "#3e7f2e", "#4d9433", "#62a73a", "#86c450")
L = np.array([-0.5, -0.65, 0.57])
L = L / np.linalg.norm(L)


class Canvas:
    def __init__(self, w, hgt):
        self.w, self.h = w, hgt
        self.rgb = np.zeros((hgt, w, 3))
        self.on = np.zeros((hgt, w), dtype=bool)

    def put(self, x, y, c):
        x, y = int(round(x)), int(round(y))
        if 0 <= x < self.w and 0 <= y < self.h:
            self.rgb[y, x] = c
            self.on[y, x] = True


# ------------------------------------------------------------------------------------------------------------ trunks

def bark_pixel(kind, u, x, y, seed):
    """A pixel of bark, u from 0 at the trunk's left edge to 1 at its right."""
    if kind == "birch":
        c = BIRCH[5] if u < 0.3 else BIRCH[4] if u < 0.62 else BIRCH[3] if u < 0.85 else BIRCH[2]
        # dark marks across: short irregular patches, darker in their middles
        band = h(0, y // 2, seed + 11)
        if band < 0.22 and h(x // 2, y // 2, seed + 12) < 0.75:
            c = BIRCH[0] if h(x, y, seed + 13) < 0.45 else BIRCH[1]
        elif h(x, y // 3, seed + 14) < 0.07:
            c = BIRCH[1]
        return c
    c = OAK[5] if u < 0.22 else OAK[4] if u < 0.45 else OAK[3] if u < 0.72 else OAK[2] if u < 0.9 else OAK[1]
    # streaks down the bark, a few pixels long
    if h(x, y // 4, seed + 15) < 0.16 and 0.15 < u < 0.9:
        c = OAK[2] if u > 0.4 else OAK[3]
    return c


def trunk(cv, kind, x0, y0, top, width, seed, fork=False, lean=0.0, shade_from=None):
    """A trunk from its foot up to `top` (inside the crown), tapering a little, flared at the foot into roots; a short fork
    if asked. Under the crown's foot (`shade_from`) it is in the crown's shade for a few rows."""
    for y in range(int(top), y0 + 1):
        t = (y0 - y) / max(1, y0 - top)
        w = width * (1 - 0.18 * t) + (3.0 if y0 - y < 1 else 2.0 if y0 - y < 3 else 1.0 if y0 - y < 5 else 0.0)
        cx = x0 + lean * (y0 - y)
        for x in range(int(math.floor(cx - w / 2)), int(math.ceil(cx + w / 2))):
            u = (x + 0.5 - (cx - w / 2)) / w
            if 0 <= u <= 1:
                c = bark_pixel(kind, u, x, y, seed)
                if shade_from is not None and shade_from <= y < shade_from + 4:
                    ramp_ = BIRCH if kind == "birch" else OAK
                    i = next((j for j, r in enumerate(ramp_) if (r == c).all()), 3)
                    c = ramp_[max(0, i - (2 if y < shade_from + 2 else 1))]
                cv.put(x, y, c)
    # roots: a toe or two at each side of the foot, a pixel lower than the flare
    for side in (-1, 1):
        for k in range(1 + int(h(seed, side, 503) * 2)):
            rx = x0 + side * (width / 2 + 1.5 + k)
            ramp_ = BIRCH if kind == "birch" else OAK
            cv.put(rx, y0, ramp_[2 if side > 0 else 4])
    # a stub of a broken branch on one side
    if h(seed, 1, 500) < 0.7:
        sy = int(y0 - (y0 - top) * (0.35 + 0.2 * h(seed, 2, 501)))
        side = 1 if h(seed, 3, 502) < 0.5 else -1
        sx = x0 + lean * (y0 - sy) + side * (width / 2 + 0.5)
        cv.put(sx, sy, bark_pixel(kind, 0.1 if side < 0 else 0.8, int(sx), sy, seed))
        cv.put(sx + side, sy - 1, bark_pixel(kind, 0.5, int(sx), sy - 1, seed))
    if fork:
        fy = top + (y0 - top) * 0.25
        for side in (-1, 1):
            for k in range(1, 9):
                x = x0 + lean * (y0 - fy) + side * (k * 0.8 + 1)
                y = fy - k
                for dx in range(-1, 2):
                    cv.put(x + dx, y, bark_pixel(kind, (dx + 1) / 2.5, int(x + dx), int(y), seed))


def branches_in(cv, kind, x0, y0, x1, y1, seed):
    """The trunk going on up through a gap in the crown, from the gap's foot, forking into two branches toward its top."""
    cx, mid = (x0 + x1) / 2 + (h(seed, 0, 512) - 0.5) * 2, y0 + (y1 - y0) * 0.55
    for y in range(int(mid), y1 + 2):
        for dx in range(4):
            cv.put(cx - 2 + dx, y, bark_pixel(kind, (dx + 0.5) / 4, int(cx - 2 + dx), y, seed))
    for side in (-1, 1):
        x, y = cx + side * 0.5, mid
        while y > y0 - 2:
            x += side * (0.6 + 0.3 * h(int(y), side, seed + 513))
            y -= 1
            for dx in range(2):
                cv.put(x + dx - 1, y, bark_pixel(kind, 0.25 + 0.5 * dx, int(x + dx), int(y), seed))


# ------------------------------------------------------------------------------------------------------------ crowns

def crown(cv, cx, cy, W, H, leaves, seed, squarish=2.3, tiers=3, gap=None):
    """The crown: a jagged rounded block of five greens and a foot, lit in big masses, textured by slanted leaf dabs."""
    a, b = W / 2, H / 2
    phase = [h(seed, k, 520) * 6.283 for k in range(3)]
    freq = [3 + int(h(seed, 9, 521) * 3), 6 + int(h(seed, 8, 522) * 3)]

    inside = np.zeros((cv.h, cv.w), dtype=bool)
    for y in range(cv.h):
        for x in range(cv.w):
            dx, dy = (x + 0.5 - cx) / a, (y + 0.5 - cy) / b
            ang = math.atan2(dy, dx)
            rr = (abs(dx) ** squarish + abs(dy) ** squarish) ** (1 / squarish)
            lobes = 0.045 * math.sin(freq[0] * ang + phase[0]) + 0.03 * math.sin(freq[1] * ang + phase[1])
            # leaf tips along the rim: a pixel or two in and out by the place along it
            # teeth a few pixels apart: each a little triangle, a pixel or two out, never a hair
            along = (ang + math.pi) * (a + b) * 0.5
            k = int(along // 3)
            frac = along / 3 - k
            height = (0.6 + h(k, seed, 523) * 1.6) * (1 - abs(frac - 0.5) * 2)
            tip = (height - 0.6) / a
            # the sides bulge a little at each tier's middle, as the masses do
            bulge = 0.035 * math.cos(tiers * math.pi * (dy + 1)) * min(1.0, abs(dx) * 1.2)
            inside[y, x] = rr <= 1 + lobes + tip - bulge

    # The masses: tiers from the top down, each a few broad ellipses side by side, the lower ones in front.
    masses = []
    for t in range(tiers):
        ty = cy - b + (t + 0.5) * (2 * b / tiers) + (h(seed, t, 530) - 0.5) * 3
        count = 1 if t == 0 and h(seed, t, 531) < 0.5 else 2 if t < tiers - 1 else 2 + (1 if h(seed, t, 532) < 0.4 else 0)
        for k in range(count):
            mx = cx + (k - (count - 1) / 2) * (W / max(count, 1.6)) * 0.85 + (h(seed, t * 7 + k, 533) - 0.5) * 6
            rx = W / count * 0.62 + 4 + h(seed, t * 7 + k, 534) * 4
            ry = b / tiers * 1.35 + 3 + h(seed, t * 7 + k, 535) * 3
            masses.append((mx, ty, rx, ry))
    own = -np.ones((cv.h, cv.w), dtype=int)
    nxy = np.zeros((cv.h, cv.w, 2))
    for y in range(cv.h):
        for x in range(cv.w):
            if not inside[y, x]:
                continue
            best, bestd = -1, 9.0
            for i, (mx, my, rx, ry) in enumerate(masses):
                dx, dy = (x + 0.5 - mx) / rx, (y + 0.5 - my) / ry
                if dx * dx + dy * dy <= 1:
                    best = i  # the last that holds it is in front
                    nxy[y, x] = (dx, dy)
            if best < 0:
                # outside every mass: the nearest one's, its shading held at its rim
                for i, (mx, my, rx, ry) in enumerate(masses):
                    dx, dy = (x + 0.5 - mx) / rx, (y + 0.5 - my) / ry
                    d = dx * dx + dy * dy
                    if d < bestd:
                        best, bestd = i, d
                        n = math.sqrt(d)
                        nxy[y, x] = (dx / n * 0.98, dy / n * 0.98)
            own[y, x] = best

    # The light over the crown, from its masses: broad, lit on the upper left, a seam where one runs under the next.
    T = len(leaves)
    light = np.zeros((cv.h, cv.w))
    for y in range(cv.h):
        for x in range(cv.w):
            if not inside[y, x]:
                continue
            dx, dy = nxy[y, x]
            dz = math.sqrt(max(0.0, 1 - dx * dx - dy * dy))
            lam = max(0.0, dx * L[0] + dy * L[1] + dz * L[2])
            gx, gy = (x + 0.5 - cx) / a, (y + 0.5 - cy) / b
            t = -0.3 + 1.05 * lam + 0.35 * (-0.15 * gx - 0.5 * gy)
            me = own[y, x]
            for oy, deep in ((1, 0.6), (2, 0.55), (3, 0.4), (4, 0.25), (5, 0.1)):
                if y + oy < cv.h and inside[y + oy, x] and own[y + oy, x] > me:
                    t -= deep
                    break
            light[y, x] = t

    # The leaves: broad sprays stamped back to front, top to bottom, each toothed all round, lit on its upper left and a
    # tone down along its foot, its tone the light at its middle. The crown's outline is the sprays' union.
    body = np.full((cv.h, cv.w), -1)
    spots = []
    for gy in range(int(cy - b) + 2, int(cy + b) - 1, 5):
        for gx in range(int(cx - a) + 2, int(cx + a) - 1, 6):
            jx = gx + (h(gx, gy, seed + 590) - 0.5) * 3 + (3 if (gy // 5) % 2 else 0)
            jy = gy + (h(gx, gy, seed + 591) - 0.5) * 2
            ix, iy = int(round(jx)), int(round(jy))
            if 0 <= ix < cv.w and 0 <= iy < cv.h and inside[iy, ix]:
                spots.append((jy, jx))
    spots.sort()
    painted = np.zeros((cv.h, cv.w), dtype=bool)
    for jy, jx in spots:
        ix, iy = int(round(jx)), int(round(jy))
        k = int(round(1 + light[iy, ix] * (T - 2) + (h(ix, iy, seed + 592) - 0.5) * 0.4))
        rx = 4.2 + h(ix, iy, seed + 593) * 1.8
        ry = rx * 0.78
        for dy in range(-7, 8):
            for dx in range(-8, 9):
                x, y = ix + dx, iy + dy
                if not (0 <= x < cv.w and 0 <= y < cv.h):
                    continue
                ex, ey = dx / rx, dy / ry
                ang = math.atan2(ey, ex)
                # teeth round the rim, a leaf tip every two or three pixels
                along = (ang + math.pi) * rx * 0.45
                frac = along - math.floor(along)
                teeth = 0.32 * (1 - abs(frac - 0.5) * 2) * (0.6 + 0.8 * h(int(along), ix * 7 + iy, seed + 595))
                if ex * ex + ey * ey > (0.82 + teeth) ** 2:
                    continue
                s_ = ex + ey
                tone = k
                r2 = ex * ex + ey * ey
                if s_ < -0.35 and r2 < 0.6:
                    tone = k + 1
                elif r2 > 0.62 and (ey > 0.35 or s_ > 0.7):
                    # its foot: a dark crevice against what lies under it
                    tone = k - 2
                elif ey > 0.3 or s_ > 0.6:
                    tone = k - 1
                # a leaf or two lit inside its lit half
                elif s_ < 0 and h(x, y, seed + 596) < 0.08:
                    tone = k + 1
                body[y, x] = max(1, min(T - 1, tone))
                painted[y, x] = True
    inside = painted

    # A gap in the crown, where its dark inside and its branches show.
    if gap is not None:
        gx0, gy0, gr = gap
        for y in range(cv.h):
            for x in range(cv.w):
                ang = math.atan2(y - gy0, x - gx0)
                teeth = 0.25 * (h(int((ang + math.pi) * gr * 0.6), seed, 551) - 0.5)
                if inside[y, x] and ((x - gx0) / (gr * 1.15)) ** 2 + ((y - gy0) / gr) ** 2 <= 1 + teeth:
                    body[y, x] = -2

    for y in range(cv.h):
        for x in range(cv.w):
            if not inside[y, x] or body[y, x] == -2:
                continue
            gy = (y + 0.5 - cy) / b
            edge = x == 0 or y == 0 or x == cv.w - 1 or y == cv.h - 1 or not (inside[y - 1, x] and inside[y + 1, x] and inside[y, x - 1] and inside[y, x + 1])
            tone = body[y, x]
            if edge:
                tone = 0 if gy > 0.35 else 1
            elif gy > 0.55 and y + 2 < cv.h and not inside[y + 2, x]:
                # the foot: the row inside the rim is dark too, in leaf tips
                tone = 0 if h(x, y, seed + 560) < 0.5 else 1
            cv.rgb[y, x] = leaves[tone]
            cv.on[y, x] = True
    # leaf tips hanging from the foot, a pixel or two
    for y in range(cv.h - 2):
        for x in range(cv.w):
            if inside[y, x] and not inside[y + 1, x] and (y + 0.5 - cy) / b > 0.4 and h(x, y, seed + 570) < 0.3:
                cv.put(x, y + 1, leaves[0])
                if h(x, y, seed + 571) < 0.35:
                    cv.put(x, y + 2, leaves[0])
    return body == -2


def tree(kind, version, seed):
    cv = Canvas(80, 100)
    foot_x, foot_y = 40, 95
    bark = Canvas(cv.w, cv.h)
    top = Canvas(cv.w, cv.h)
    if kind == "broadleaf":
        palette = ["deep", "forest", "deep", "emerald", "olive", "deep", "forest", "emerald", "deep", "forest"][version]
        W = 44 + int(h(seed, 1, 600) * 10)
        H = 44 + int(h(seed, 2, 601) * 10)
        trunk_h = 20 + int(h(seed, 3, 602) * 10)
        cy = foot_y - trunk_h - H / 2 + 4
        trunk(bark, "oak", foot_x, foot_y, cy, 8 + int(h(seed, 4, 603) * 3), seed, fork=False, lean=(h(seed, 5, 604) - 0.5) * 0.08,
              shade_from=int(cy + H / 2) - 1)
        gap = None
        gap_mask = crown(top, foot_x + (h(seed, 7, 606) - 0.5) * 4, cy, W, H, LEAVES[palette], seed,
                         squarish=1.8 + h(seed, 8, 607) * 0.4, tiers=3 if H > 46 else 2 + (1 if h(seed, 9, 608) < 0.5 else 0), gap=gap)
    else:
        palette = ["birch", "spring", "birch", "lime", "gold", "birch", "spring", "amber", "lime", "birch"][version]
        W = 38 + int(h(seed, 1, 610) * 12)
        H = 44 + int(h(seed, 2, 611) * 14)
        trunk_h = 22 + int(h(seed, 3, 612) * 8)
        cy = foot_y - trunk_h - H / 2 + 4
        trunk(bark, "birch", foot_x, foot_y, cy, 5 + int(h(seed, 4, 613) * 2), seed, fork=version in (1, 6), lean=(h(seed, 5, 614) - 0.5) * 0.12,
              shade_from=int(cy + H / 2) - 1)
        gap = (foot_x + (h(seed, 6, 615) - 0.5) * 6, cy + H * (0.08 + 0.12 * h(seed, 7, 616)), 5.5 + h(seed, 8, 617) * 2.5) if version not in (3, 8) else None
        gap_mask = crown(top, foot_x + (h(seed, 9, 618) - 0.5) * 4, cy, W, H, LEAVES[palette], seed,
                         squarish=1.9 + h(seed, 10, 619) * 0.5, tiers=3, gap=gap)
    out = Canvas(cv.w, cv.h)
    out.rgb[bark.on] = bark.rgb[bark.on]
    out.on |= bark.on
    out.rgb[top.on] = top.rgb[top.on]
    out.on |= top.on
    if gap_mask.any():
        # the gap: the crown's darkest inside, its branches across it
        ys, xs = np.nonzero(gap_mask)
        leaves = LEAVES[palette]
        for y, x in zip(ys, xs):
            out.rgb[y, x] = leaves[0] if h(int(x), int(y), seed + 580) < 0.7 else leaves[1]
            out.on[y, x] = True
        inner = Canvas(cv.w, cv.h)
        branches_in(inner, "oak" if kind == "broadleaf" else "birch", xs.min(), ys.min(), xs.max(), ys.max(), seed)
        sel = inner.on & gap_mask
        # in the crown's shade: a tone darker than in the open
        ramp_ = OAK if kind == "broadleaf" else BIRCH
        for y, x in zip(*np.nonzero(sel)):
            c = inner.rgb[y, x]
            i = next((j for j, r in enumerate(ramp_) if (r == c).all()), 3)
            out.rgb[y, x] = ramp_[max(0, i - 1)]
    return out, (foot_x, foot_y), palette


# ------------------------------------------------------------------------------------------------------------ showing

BAYER = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]


def scene(trees, cols, scale):
    cell_w, cell_h = 82, 102
    rows = (len(trees) + cols - 1) // cols
    W, H = cols * cell_w, rows * cell_h
    grass = lv.grass_plain(GROUND)
    img = np.zeros((H, W, 3))
    for y in range(H):
        for x in range(W):
            img[y, x] = grass(x + 7, y + 3)
    for i, (cv, (fx, fy), _) in enumerate(trees):
        ox, oy = (i % cols) * cell_w + 1, (i // cols) * cell_h + 1
        sx, sy = ox + fx + 3, oy + fy - 2
        for y in range(sy - 7, sy + 6):
            for x in range(sx - 24, sx + 25):
                if 0 <= x < W and 0 <= y < H:
                    q = ((x - sx) / 23) ** 2 + ((y - sy) / 5.5) ** 2
                    if q <= 1 and (q < 0.75 or (BAYER[y % 4][x % 4] + 0.5) / 16 < 0.5):
                        img[y, x] = img[y, x] * 0.62 + np.array([10, 30, 14]) * 0.38
        for y in range(cv.h):
            for x in range(cv.w):
                if cv.on[y, x] and 0 <= oy + y < H and 0 <= ox + x < W:
                    img[oy + y, ox + x] = cv.rgb[y, x]
    im = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8), "RGB")
    return im.resize((W * scale, H * scale), Image.NEAREST)


def main(folder):
    os.makedirs(folder, exist_ok=True)
    for kind, base in (("broadleaf", 3000), ("birch", 4000)):
        trees = []
        for v in range(10):
            t = tree(kind, v, base + v * 23)
            trees.append(t)
            scene([t], 1, 5).save(os.path.join(folder, f"r3-{kind}-{v + 1:02d}-{t[2]}.png"))
        scene(trees, 5, 3).save(os.path.join(folder, f"r3-{kind}.png"))
        print("look_trees3:", kind)


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "trees"))
