# Mock-ups of trees, for the owner to choose from (19 December 2026: "work on some trees and their art! ... get very close
# to these styles ... two types of regular trees - draw like 10 versions! Really make it good and take your time!").
# Looks only: nothing here is in the game until the owner picks (docs/art/process.md, "Looks first").
#
# The style, after the owner's four pictures (other people's work: followed in how they are built, never copied):
#   - a crown of many round clumps, each lit on its upper left and dark on its lower right, the clumps in front lower down,
#     so each one's lit top stands against the shaded foot of the one behind;
#   - leaves, not smooth shading: the tones fall in little clusters of two or three pixels, with specks of light;
#   - no outline: the edge is ragged with single leaves, darker where it faces down, and leaves hang from the crown's foot
#     in short strands;
#   - gaps in the lower crown where the dark inside and a branch show;
#   - a slim dark trunk that forks into two or three branches going up into the crown, lit on its left, roots flared.
#
# Two kinds, ten of each: a broadleaf (deep greens), and a birch (a white trunk with dark marks, an airy crown that hangs,
# in spring greens, lime and gold).
#
#   python3 -I tools/mockups/look_trees.py [out folder]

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

h, noise, hexc = lv.h, lv.noise, lv.hexc


def ramp(*hexes):
    return [hexc(x) for x in hexes]


def mix(a, b, t):
    return a * (1 - t) + b * t


BAYER = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]

# ------------------------------------------------------------------------------------------------------------ palettes

LEAVES = {
    "deep": ramp("#0f3320", "#164a2a", "#1f6232", "#2a7c3a", "#3a9844", "#58b450", "#86d063"),
    "forest": ramp("#10301f", "#18452a", "#215c30", "#2d7436", "#3f8e3c", "#5ea84a", "#8cc85e"),
    "emerald": ramp("#0c2f26", "#124632", "#1a5f3c", "#237a46", "#319652", "#4fb460", "#80d27a"),
    "olive": ramp("#24300f", "#344516", "#46601e", "#5a7a26", "#719430", "#91b03e", "#bad15c"),
    "spring": ramp("#22421a", "#335e20", "#467c26", "#5c9a2c", "#78b636", "#9ccf48", "#c8e872"),
    "lime": ramp("#2c4416", "#42621a", "#5a8020", "#78a026", "#98bc30", "#bcd646", "#e0ee7a"),
    "gold": ramp("#4a3410", "#6e4c14", "#93661a", "#b88420", "#d6a42c", "#ecc646", "#fae47e"),
    "amber": ramp("#4a240e", "#6e3614", "#94501a", "#b86c22", "#d68e2e", "#ecb244", "#f8d670"),
}
BARK = ramp("#20140e", "#36241a", "#4e3424", "#664530", "#80583c")
BIRCH = ramp("#2a2622", "#58524a", "#a8a496", "#d4d0c2", "#eeeadc", "#faf8f0")
GROUND = ramp("#2f6a2a", "#3e7f2e", "#4d9433", "#62a73a", "#86c450")


# ------------------------------------------------------------------------------------------------------------ painting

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


def trunk(cv, x0, y0, top, width, bark, kind, seed, lean=0.0, forks=2, spread=1.0, fork_at=None, reach=99):
    """The trunk from its foot (x0, y0) up to `top`, tapering, a fork at two thirds into `forks` branches; roots flared.
    Gives back the branches' ends, for the crown to cover."""
    ends = []
    fork_y = fork_at if fork_at is not None else y0 - (y0 - top) * (0.55 + 0.15 * h(seed, 1, 400))

    def stroke(xa, ya, xb, yb, wa, wb, tone_shift=0):
        n = int(max(abs(xb - xa), abs(yb - ya)) * 2) + 1
        for i in range(n + 1):
            t = i / n
            x, y, w = xa + (xb - xa) * t, ya + (yb - ya) * t, wa + (wb - wa) * t
            half = w / 2
            for dx in range(int(math.floor(-half)), int(math.ceil(half)) + 1):
                px = x + dx
                if abs(dx) > half + 0.25:
                    continue
                u = (dx + half) / max(0.5, 2 * half)  # 0 at the left edge, 1 at the right
                if kind == "birch":
                    c = bark[4] if u < 0.35 else bark[3] if u < 0.75 else bark[2]
                    # dark marks across, in short dashes
                    yy = int(y)
                    if h(int(px) // 2, yy // 2, 410 + seed) < 0.2 or (h(0, yy, 411 + seed) < 0.1 and u > 0.2):
                        c = bark[0] if h(int(px), yy, 412) < 0.5 else bark[1]
                    if u >= 0.85:
                        c = bark[1] if c is not bark[0] else c
                else:
                    c = bark[3] if u < 0.3 else bark[2] if u < 0.7 else bark[1]
                    if h(int(px), int(y) // 3, 413 + seed) < 0.12:
                        c = bark[1]
                    if u > 0.85:
                        c = bark[0]
                cv.put(px, y, c)

    # roots: two or three short flares at the foot
    for k, side in enumerate((-1, 1)):
        for r in range(1, 3 + int(h(seed, k, 401) * 2)):
            cv.put(x0 + side * (width / 2 + r), y0 - (1 if r > 1 else 0) + 0, BARK[1] if kind != "birch" else bark[2])
            cv.put(x0 + side * (width / 2 + r - 1), y0 - 1, BARK[2] if kind != "birch" else bark[3])
    fx = x0 + lean * (y0 - fork_y)
    stroke(x0, y0, fx, fork_y, width, width * 0.8)
    for b in range(forks):
        a = (b - (forks - 1) / 2) * (0.9 * spread / max(1, forks - 1)) + (h(seed, b, 402) - 0.5) * 0.3
        a = max(-0.75, min(0.75, a))
        length = (fork_y - top) * (0.9 + 0.4 * h(seed, b, 403))
        ex, ey = fx + math.sin(a) * length * 0.8, max(top, fork_y - math.cos(a) * length)
        ex = max(x0 - reach, min(x0 + reach, ex))
        # a bend halfway
        mx, my = (fx + ex) / 2 + (h(seed, b, 404) - 0.5) * 4, (fork_y + ey) / 2
        stroke(fx, fork_y, mx, my, width * 0.75, width * 0.55)
        stroke(mx, my, ex, ey, width * 0.55, 1.5)
        ends.append((ex, ey))
        # a twig off the branch
        if h(seed, b, 405) < 0.7:
            tx, ty = max(x0 - reach, min(x0 + reach, mx + (1 if a > 0 else -1) * 5)), max(top, my - 4)
            stroke(mx, my, tx, ty, 1.4, 1.0)
            ends.append((tx, ty))
    return ends, fork_y


def crown(cv, cx, cy, W, H, leaves, seed, airy=0.0, drips=0.4, holes=2, weep=0.0, lumpy=1.0, size=1.0, shape="dome"):
    """A crown of round clumps in an irregular dome round (cx, cy), W across and H down."""
    rng = np.random.default_rng(seed)
    # The clumps: places in a dome (flatter below), each a radius; more at the rim so the outline is bumpy.
    clumps = []
    n = int(W * H / 70 * lumpy / (size * size)) + 8
    tries = 0
    while len(clumps) < n and tries < n * 20:
        tries += 1
        u, v = rng.uniform(-1, 1), rng.uniform(-1, 1)
        # a dome: rounder at the top, a little flatter and wider low down
        q = u * u + (v * 1.05 if v < 0 else v * 1.25) ** 2
        if shape == "lobed":
            # two domes side by side, the left a little higher, a notch between them at the top
            q = min((u + 0.42) ** 2 / 0.38 + (v + 0.08) ** 2 / 0.95, (u - 0.45) ** 2 / 0.34 + (v - 0.06) ** 2 / 0.85)
        elif shape == "wide":
            # broad and flat-topped, spreading at the sides
            q = u ** 4 * 0.9 + u * u * 0.1 + (v * 1.15 if v < 0 else v * 1.3) ** 2
        elif shape == "tall":
            q = u * u * 1.1 + (v * 0.95 if v < 0 else v * 1.2) ** 2
        if q > 1:
            continue
        # airy crowns leave lobes apart: a few broad holes in the dome
        if airy and noise(int(u * 40) + 100, int(v * 40) + 100, 9, seed + 7) < airy * 0.55:
            continue
        r = rng.uniform(5.0, 8.5) * (1.0 - 0.2 * q) * size
        clumps.append([cx + u * (W / 2 - r * 0.6), cy + v * (H / 2 - r * 0.6), r])
    # Back to front: higher on the screen is further back.
    clumps.sort(key=lambda c: c[1] + h(int(c[0]), int(c[1]), seed) * 2)

    own = -np.ones((cv.h, cv.w), dtype=int)
    nx = np.zeros((cv.h, cv.w))
    ny = np.zeros((cv.h, cv.w))
    for i, (x, y, r) in enumerate(clumps):
        for py in range(int(y - r - 1), int(y + r + 2)):
            for px in range(int(x - r - 1), int(x + r + 2)):
                if not (0 <= px < cv.w and 0 <= py < cv.h):
                    continue
                dx, dy = (px + 0.5 - x) / r, (py + 0.5 - y) / r
                # a clump is round, its rim nibbled into leaves
                rim = 1 + (h(px, py, seed + 31) - 0.5) * 0.28
                if dx * dx + dy * dy <= rim:
                    own[py, px] = i
                    nx[py, px], ny[py, px] = dx, dy

    inside = own >= 0
    # One crown: a clump that touches no other is let go.
    seen = np.zeros_like(inside)
    best = None
    for sy in range(cv.h):
        for sx in range(cv.w):
            if not inside[sy, sx] or seen[sy, sx]:
                continue
            piece, stack = [], [(sx, sy)]
            seen[sy, sx] = True
            while stack:
                x, y = stack.pop()
                piece.append((x, y))
                for qx, qy in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                    if 0 <= qx < cv.w and 0 <= qy < cv.h and inside[qy, qx] and not seen[qy, qx]:
                        seen[qy, qx] = True
                        stack.append((qx, qy))
            if best is None or len(piece) > len(best):
                best = piece
    keep = np.zeros_like(inside)
    for x, y in best or []:
        keep[y, x] = True
    own[~keep] = -1
    inside = keep
    # Holes in the lower crown, where its dark inside shows.
    hole = np.zeros_like(inside)
    for k in range(holes):
        hx = cx + (h(seed, k, 420) - 0.5) * W * 0.5
        hy = cy + H * (0.08 + 0.22 * h(seed, k, 421))
        hr = 1.6 + h(seed, k, 422) * 1.8
        for py in range(int(hy - hr - 1), int(hy + hr + 2)):
            for px in range(int(hx - hr * 1.4 - 1), int(hx + hr * 1.4 + 2)):
                if 0 <= px < cv.w and 0 <= py < cv.h and ((px - hx) / 1.4) ** 2 + (py - hy) ** 2 <= hr * hr:
                    hole[py, px] = inside[py, px]

    L = np.array([-0.55, -0.7, 0.45])
    L = L / np.linalg.norm(L)
    T = len(leaves)
    for py in range(cv.h):
        for px in range(cv.w):
            if not inside[py, px]:
                continue
            if hole[py, px]:
                # the dark inside: the darkest leaves, a speck of shade
                cv.rgb[py, px] = leaves[0] if h(px, py, seed + 40) < 0.8 else leaves[1]
                cv.on[py, px] = True
                continue
            dx, dy = nx[py, px], ny[py, px]
            dz = math.sqrt(max(0.0, 1 - dx * dx - dy * dy))
            lam = max(0.0, dx * L[0] + dy * L[1] + dz * L[2])
            # the crown as a whole: lit from its upper left, darker toward its foot and its right
            gx, gy = (px - cx) / (W / 2), (py - cy) / (H / 2)
            whole = 0.5 - 0.3 * gx - 0.45 * gy
            t = -0.18 + 0.85 * lam ** 1.4 + 0.5 * whole
            # a crevice where a clump runs under one in front of it: the clump drawn later, just below or to the right
            me = own[py, px]
            for ox, oy, deep in ((0, 1, 0.5), (0, 2, 0.3), (1, 0, 0.3), (1, 1, 0.3)):
                qx, qy = px + ox, py + oy
                if qx < cv.w and qy < cv.h and own[qy, qx] > me:
                    t -= deep
                    break
            # leaves: the tone falls in clusters of two or three pixels
            cell = h(px // 2 + (py // 2) * 3, py // 2, seed + 50) - 0.5
            t += cell * 0.26 + (h(px, py, seed + 51) - 0.5) * 0.1
            k = t * (T - 1)
            base = int(math.floor(k))
            frac = k - base
            if (BAYER[py % 4][px % 4] + 0.5) / 16 < frac:
                base += 1
            base = max(0, min(T - 1, base))
            # specks of light on the lit side
            if base >= T - 3 and h(px, py, seed + 52) < 0.1:
                base = min(T - 1, base + 1)
            cv.rgb[py, px] = leaves[base]
            cv.on[py, px] = True

    # The rim: a leaf more here and there sticking out, and leaves hanging from the crown's foot in strands.
    edge = []
    for py in range(1, cv.h - 1):
        for px in range(1, cv.w - 1):
            if inside[py, px] and not (inside[py - 1, px] and inside[py + 1, px] and inside[py, px - 1] and inside[py, px + 1]):
                edge.append((px, py))
    for px, py in edge:
        gx, gy = (px - cx) / (W / 2), (py - cy) / (H / 2)
        if h(px, py, seed + 60) < 0.18:
            ox, oy = (1 if gx > 0.3 else -1 if gx < -0.3 else 0), (-1 if gy < -0.3 else 1 if gy > 0.3 else 0)
            if (ox or oy) and not cv.on[py + oy, px + ox]:
                tone = 4 if gy < 0 and gx < 0.2 else 1
                cv.put(px + ox, py + oy, leaves[tone])
        # strands under the foot of the crown
        if gy > 0.15 and not inside[py + 1, px] and h(px, py, seed + 61) < drips:
            length = 1 + int(h(px, py, seed + 62) * (3 + weep * 8))
            for k in range(1, length + 1):
                if py + k >= cv.h:
                    break
                tone = 1 if k < length else (3 if h(px, py, seed + 63) < 0.5 else 2)
                if weep and k < length:
                    tone = 2 if k % 3 else 1
                cv.put(px, py + k, leaves[tone])
    return inside, hole


def tree(kind, version, seed):
    """One tree: (canvas, where its foot is). `kind` is broadleaf or birch."""
    cv = Canvas(84, 92)
    foot_x, foot_y = 42, 88
    if kind == "broadleaf":
        palette = ["deep", "forest", "emerald", "deep", "olive", "forest", "deep", "emerald", "forest", "deep"][version]
        shape = ["dome", "wide", "dome", "lobed", "tall", "wide", "lobed", "dome", "tall", "wide"][version]
        W = 52 + int(h(seed, 2, 430) * 12) + {"wide": 8, "tall": -10, "lobed": 6}.get(shape, 0)
        H = 42 + int(h(seed, 3, 431) * 8) + {"wide": -6, "tall": 8}.get(shape, 0)
        height = H + 16 + int(h(seed, 4, 432) * 8)
        cy = foot_y - height + H / 2
        bottom = cy + H / 2
        ends, fork = trunk(cv, foot_x, foot_y, cy - H * 0.05, 4.5 + h(seed, 5, 433) * 1.5, BARK, "oak", seed,
                           lean=(h(seed, 6, 434) - 0.5) * 0.3, forks=2 + (1 if h(seed, 7, 435) < 0.4 else 0), spread=1.3,
                           fork_at=bottom + (foot_y - bottom) * (0.1 + 0.25 * h(seed, 1, 438)), reach=W * 0.35)
        top = Canvas(cv.w, cv.h)
        inside, hole = crown(top, foot_x + (h(seed, 8, 436) - 0.5) * 6, cy, W, H, LEAVES[palette], seed,
                             drips=0.35, holes=1 + int(h(seed, 9, 437) * 3), lumpy=1.0, shape=shape)
    else:
        palette = ["spring", "lime", "spring", "gold", "lime", "spring", "amber", "lime", "gold", "spring"][version]
        W = 32 + int(h(seed, 2, 440) * 12)
        H = 50 + int(h(seed, 3, 441) * 12)
        height = H + 20 + int(h(seed, 4, 442) * 6)
        cy = foot_y - height + H / 2
        bottom = cy + H / 2
        stems = 2 if h(seed, 10, 448) < 0.3 else 1
        for k in range(stems):
            off = 0 if stems == 1 else (k - 0.5) * 5
            ends, fork = trunk(cv, foot_x + off, foot_y - k, cy - H * 0.3, 3.2 + h(seed, 5 + k, 443) - k * 0.6, BIRCH, "birch",
                               seed + k * 7, lean=(h(seed, 6 + k, 444) - 0.5) * 0.25 + off * 0.03, forks=2, spread=0.7,
                               fork_at=cy + H * (0.05 + 0.2 * h(seed, 11 + k, 449)), reach=W * 0.3)
        top = Canvas(cv.w, cv.h)
        inside, hole = crown(top, foot_x + (h(seed, 8, 446) - 0.5) * 4, cy, W, H, LEAVES[palette], seed,
                             airy=0.6, drips=0.7, holes=0, weep=1.0, lumpy=1.0, size=0.62)
    # The crown over the trunk, but in its holes the branches show.
    out = Canvas(cv.w, cv.h)
    out.rgb[cv.on] = cv.rgb[cv.on]
    out.on |= cv.on
    covered = top.on & ~hole
    out.rgb[covered] = top.rgb[covered]
    out.on |= top.on
    in_hole = hole & ~cv.on
    out.rgb[in_hole] = top.rgb[in_hole]
    return out, (foot_x, foot_y), palette


# ------------------------------------------------------------------------------------------------------------ showing

def scene(trees, cols, scale):
    """Trees standing on our grass, each with its shade, in a row or rows."""
    cell_w, cell_h = 86, 96
    rows = (len(trees) + cols - 1) // cols
    W, H = cols * cell_w, rows * cell_h
    grass = lv.grass_plain(GROUND)
    img = np.zeros((H, W, 3))
    for y in range(H):
        for x in range(W):
            img[y, x] = grass(x + 7, y + 3)
    for i, (cv, (fx, fy), _) in enumerate(trees):
        ox, oy = (i % cols) * cell_w + 2, (i // cols) * cell_h + 2
        # its shade: an oval under the crown, deep green, dithered at its rim
        sx, sy = ox + fx + 3, oy + fy - 2
        for y in range(sy - 7, sy + 6):
            for x in range(sx - 22, sx + 23):
                if 0 <= x < W and 0 <= y < H:
                    q = ((x - sx) / 21) ** 2 + ((y - sy) / 5.5) ** 2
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
    for kind, base in (("broadleaf", 1000), ("birch", 2000)):
        trees = []
        for v in range(10):
            t = tree(kind, v, base + v * 17)
            trees.append(t)
            scene([t], 1, 5).save(os.path.join(folder, f"{kind}-{v + 1:02d}-{t[2]}.png"))
        scene(trees, 5, 3).save(os.path.join(folder, f"{kind}.png"))
        print("look_trees:", kind)


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "trees"))
