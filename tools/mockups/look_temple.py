# Mock-ups of the overgrown temple of Mossdeep and its keeper, the Moss Mother (22 December 2026; the owner agreed to the ruins and
# this temple first, a boss that can be called again by an offering, and a torn map in the ruins that points here).
#
#   temple.png   the temple as one comes upon it: she sleeps in the middle of the ring, a mossy hill and no more
#   fight.png    she wakes: the ring in the floor lights up, she leaps, roots break through the stones
#   mother.png   what she does, drawn apart; the offering that calls her back; the torn map
#
#   tools/check.sh --plain StageShots && python3 -I tools/mockups/look_temple.py [out folder]

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
os.chdir(os.path.dirname(os.path.dirname(HERE)))
sys.path.insert(0, HERE)
from mother import *  # noqa: E402,F403
from look_player import LOOKS, figure  # noqa: E402
from slimes import slime  # noqa: E402

BARK = ramp("#241a1e", "#3c2a28", "#5a4030", "#7a5a3c", "#9c7a50", "#c0a070")
CX, CY, R = 15.0, 13.6, 74          # the ring: its middle in tiles, how far out in pixels


def ring(img, awake=False):
    """The carved ring in the floor: two lines, and signs between them. Awake, they shine; gives what shines."""
    glow = Sheet(200, 200, 100, 100)
    for y in range(-R - 10, R + 11):
        for x in range(-R - 10, R + 11):
            d = np.hypot(x + 0.5, y + 0.5)
            X, Y = int(CX * TILE) + x, int(CY * TILE) + y
            if d > R + 9 or d < R - 13: continue
            a = (np.arctan2(y, x) / (2 * np.pi) + 1) % 1
            line = None
            for r0 in (R + 6, R - 9):
                if abs(d - r0) < 0.9: line = "cut"
                elif abs(d - r0 - 1.6) < 0.8 and x + y > 0 or abs(d - r0 + 1.6) < 0.8 and x + y < 0: line = line or "lit"
            k = int(a * 28)
            u, v = (a * 28 - k - 0.5) * 2 * np.pi * R / 28, d - (R - 1.5)
            sign = [abs(u) < 0.8 and abs(v) < 4.2 or abs(v) < 0.8 and abs(u) < 3,
                    abs(np.hypot(u, v) - 3.4) < 0.7 or np.hypot(u, v) < 1,
                    abs(abs(u) - 2.4) < 0.7 and abs(v) < 4 or abs(v - u * 1.2) < 0.7 and abs(u) < 2.4,
                    abs(v + abs(u) * 1.2 - 2) < 0.9 and abs(u) < 4][k % 4]
            worn = noise(X, Y, 13, 60) > 0.66
            if line == "cut" or sign:
                if awake and not (worn and not sign):
                    glow.put(x, y, GLOW[3] if sign and noise(X, Y, 5, 3) > 0.4 else GLOW[2])
                elif not worn: img[Y, X] = JADE[1] * 0.8 if not sign else GLOW[0] * 0.62
            elif line == "lit" and not worn: img[Y, X] = JADE[4]
    return glow


def idol(moss=0.34, awake=False):
    """Her likeness in stone, built by those who fed her: a dome of blocks with her two eyes and her leaves, on two steps."""
    s, g = Sheet(120, 110, 60, 96), Sheet(120, 110, 60, 96)
    for (w, y0, y1) in ((40, -9, 0), (34, -18, -9)):                   # the steps: a top and a front each
        for y in range(y0, y1 + (1 if y1 == 0 else 0)):
            for x in range(-w, w + 1):
                k = y - y0
                t = [6, 5, 4, 4][k] if k < 4 else 3
                if k == 4: t = 4
                if y == y1 - 1 or y == 0: t = 1
                if k >= 4 and (x + 60 + (w == 34) * 7) % 15 == 0: t = 1
                if x == -w: t = min(6, t + 1)
                if x == w: t = 2
                s.put(x, y, JADE[t])
    w, high = 58, 46
    rows = body(w, high)
    for v in range(0, high + 2):                                         # its shade on the wall behind it
        n = int(rows[min(high - 1, max(0, v - 1))]) + 2
        for x in range(-n, n + 1): s.put(x + 1, -19 - v, JADE[0] * 0.75)
    for v, r in enumerate(rows):
        for x in range(-int(r), int(r) + 1):
            y = -19 - v
            a, b = x / (w / 2), (v + 0.5) / high
            c, q = v // 7, v % 7
            u = x + 100 + (c % 2) * 7
            light = -a * 0.8 + (b - 0.45) * 1.1
            t = 4 + (1 if light > 0.45 else 0) - (1 if light < -0.35 else 0) - (1 if light < -0.8 else 0)
            if h(u // 14, c, 33) < 0.18: t -= 1
            if u % 14 == 0 or q == 0: t = max(1, t - 2)
            elif q == 6: t += 1
            if abs(x) > r - 1: t = 6 if a < 0.1 and b > 0.3 else 1
            s.put(x, y, JADE[max(0, min(6, t))])
    for side in (-1, 1):                                                 # her eyes, cut deep
        for j in range(-8, 9):
            for i in range(-6, 7):
                d = (i / 5.6) ** 2 + (j / 7.6) ** 2
                x, y = side * 12 + i, -19 - 21 + j
                if d < 0.62:
                    s.put(x, y, hexc("#10202a"))
                    e = (i / 3.2) ** 2 + ((j - 1) / 4.6) ** 2
                    if e < 1: (g if True else s).put(x, y, (GLOW[3] if e < 0.45 else GLOW[2]) if awake else (GLOW[2] if e < 0.3 else GLOW[1]))
                elif d < 1: s.put(x, y, JADE[1 if j < 2 and i < 3 else 5])
    for i in range(-7, 8): s.put(i, -28 + (2 if abs(i) < 4 else 1 if abs(i) < 6 else 0), JADE[0]); s.put(i, -27 + (2 if abs(i) < 4 else 1 if abs(i) < 6 else 0), JADE[5])
    for side in (-1, 1):                                                 # her two leaves
        for k in range(15):
            n = [1, 2, 3, 4, 4, 5, 5, 5, 5, 4, 4, 3, 2, 2, 1][k]
            for q in range(-n // 2, n // 2 + 1):
                x, y = side * (2 + k), -64 - int(np.sin(k / 14 * 2.6) * 7) + q
                s.put(x, y, JADE[6 if q == -n // 2 and side < 0 else 5 if q < 0 else 2 if q == n // 2 else 3 if q == 0 else 4])
    climb(s, moss, 5)
    s.fill(-26, 27, -14, 1, 0, 30)
    return s, g


def altar():
    """The bowl before the idol, where an offering is laid."""
    s = Sheet(48, 40, 24, 32)
    for y in range(-7, 1):
        w = 8 if y < -1 else 9
        for x in range(-w, w + 1):
            t = 5 if x < -w + 2 else 2 if x > w - 3 else 4 if x < 0 else 3
            if y in (-2, -7): t = min(6, t + 1)
            if y == 0: t = 1
            if y == -1: t = 2
            s.put(x, y, JADE[t])
    for r in range(7):
        w = [12, 12, 12, 11, 10, 9, 8][r]
        for x in range(-w, w + 1): s.put(x, -13 + r, JADE[[5, 4, 3, 3, 2, 2, 1][r] - (1 if x > w * 0.5 else 0) + (1 if x < -w * 0.6 else 0)])
    for y in range(-20, -11):
        for x in range(-13, 14):
            d = (x / 12.6) ** 2 + ((y + 16) / 4.4) ** 2
            if d < 1: s.put(x, y, JADE[6 if y < -16 or x < -8 else 5] if d > 0.62 else hexc("#1c3f45") if y < -16 else hexc("#2f7a78") if (x + y) % 7 else GLOW[2])
    climb(s, 0.2, 8)
    s.fill(-9, 10, -6, 1, 0, 12)
    return s


def offering():
    """A moss heart: moss bound round a coal of light, a blossom on it."""
    s = Sheet(24, 24, 12, 18)
    rows = ["..33...33..", ".3554.3443.", "35564344432", "35544554432", "34445gg4432", ".344gGGg32.", "..34gGg32..", "...34g32...", "....332....", ".....2....."]
    for j, row in enumerate(rows):
        for i, ch in enumerate(row):
            if ch == ".": continue
            s.put(i - 5, j - 9, GLOW[4 if ch == "G" else 3] if ch in "gG" else FUR[int(ch)])
    bloom(s, 3, -9, big=True)
    return s


def root(sc, pts, thick, seed=0, line=None):
    """A root creeping over floor and wall: a thick line lit from above, thinning to its end."""
    s = Sheet(sc.w, sc.h, 0, 0)
    pts = [np.array(p, float) * TILE for p in pts]
    n = 160
    for i in range(n + 1):
        t = i / n
        q = [p.copy() for p in pts]
        while len(q) > 1: q = [a * (1 - t) + b * t for a, b in zip(q, q[1:])]
        x, y = q[0]
        x += np.sin(i * 0.12 + seed) * 2.2
        r = thick * (1 - t * 0.8) / 2
        for dy in range(-int(r) - 1, int(r) + 2):
            for dx in range(-int(r) - 1, int(r) + 2):
                if dx * dx + dy * dy > r * r + 0.6: continue
                X, Y = int(x) + dx, int(y) + dy
                k = (dy + dx * 0.4) / max(1, r)
                c = BARK[5 if k < -0.8 else 4 if k < -0.25 else 3 if k < 0.35 else 2 if k < 0.8 else 1]
                if s.on.shape[1] > X >= 0 and 0 <= Y < s.on.shape[0]:
                    s.put(X, Y, c)
    climb(s, 0.34, seed)
    if line is None:                                                     # it lies on the floor, its shade beside it
        for Y, X in zip(*np.nonzero(s.on)):
            for k in (1, 2):
                if Y + k < sc.h and X + k < sc.w and not s.on[Y + k, X + k]: sc.img[Y + k, X + k] *= 0.8
        sc.img[s.on] = s.rgb[s.on]
    else: sc.add(s, 0, 0, line, order=3, shadow=False)


def spike(high=26, seed=0):
    """A root that has broken up through the floor."""
    s = Sheet(40, 48, 20, 40)
    for x in range(-9, 10):
        for y in range(-4, 3):
            if (x / 9) ** 2 + ((y + 1) / 3.4) ** 2 < 1:
                s.put(x, y, hexc("#1c1a22") if (x / 6) ** 2 + ((y + 1) / 2.2) ** 2 < 1 else JADE[4 if h(x, y, seed) < 0.5 else 2])
    for k in range(high):
        t = k / high
        r = 4.2 * (1 - t) ** 0.8
        cx = np.sin(t * 2.6 + seed) * 4 * t
        for i in range(-int(r + 0.5), int(r + 0.5) + 1):
            a = i / max(1, r)
            s.put(int(round(cx)) + i, -k, BARK[5 if a < -0.55 else 4 if a < -0.05 else 3 if a < 0.4 else 2 if a < 0.8 else 1])
        if k in (8, 15, 20): s.put(int(round(cx)) + (int(r) + 1) * (1 if k != 15 else -1), -k - 1, BARK[4]); s.put(int(round(cx)) + (int(r) + 2) * (1 if k != 15 else -1), -k - 2, BARK[5])
    for (x, y) in [(-10, 1), (9, -2), (7, 3), (-7, -5)]:
        for (i, j, t) in [(0, 0, 5), (1, 0, 4), (0, 1, 2), (1, 1, 1)]: s.put(x + i, y + j, JADE[t])
    climb(s, 0.2, seed + 4)
    s.fill(-3, 4, -3, 1, 0, high)
    return s


def glowcaps(n=3, seed=0):
    s = Sheet(40, 40, 20, 30)
    for k in sorted(range(n), key=lambda q: h(q, seed, 2)):
        cap(s, int((h(k, seed, 1) - 0.5) * 17), -int(h(k, seed, 2) * 0) + int(h(k, seed, 3) * 3) - 2, 6 + int(h(k, seed, 4) * 6), 3 + int(h(k, seed, 5) * 4), 0, k)
    s.fill(-6, 7, -4, 1, 0, 8)
    return s


def beam(img, x, y, wide=46, strength=0.20):
    """Daylight through a hole far above, with motes in it."""
    H, W = img.shape[:2]
    X, Y = int(x * TILE), int(y * TILE)
    for yy in range(0, min(H, Y + 14)):
        lean = (Y - yy) * 0.34
        cx, half = X + lean, wide / 2 * (0.72 + 0.28 * yy / Y)
        xs = np.arange(max(0, int(cx - half - 6)), min(W, int(cx + half + 6)))
        e = np.clip((half - np.abs(xs - cx)) / 9, 0, 1)
        stripe = 0.72 + 0.28 * np.sin((xs - cx) * 0.42)
        fade = min(1, (Y + 14 - yy) / 26) * (0.55 + 0.45 * yy / Y)
        img[yy, xs] += (e * stripe * fade * strength)[:, None] * np.array([214, 255, 168])
    for k in range(26):
        yy = int(h(k, 1, 97) * Y)
        xx = int(X + (Y - yy) * 0.34 + (h(k, 2, 97) - 0.5) * wide * 0.8)
        if 0 <= xx < W: img[yy, xx] = img[yy, xx] * 0.3 + np.array([236, 255, 190]) * 0.7


def hero(p, x, y, facing="back"):
    p.put(figure(LOOKS[1], facing, None, None), x, y, order=2)
    p.light(x, y, 4.6, WARM, 0.55)


ROWS = ["....HFFFFFFFFFFFFH....",
        "...HF............FH...",
        "...F..............F...",
        "...F..............F...",
        "...F..............F...",
        "...H..............F...",
        "...L..............H...",
        "..................L...",
        "......................",
        "...L..................",
        "...H..............L...",
        "...F..............H...",
        "...F..............F...",
        "...F..............F...",
        "...H..............F...",
        "...HF............FH...",
        "....FFHL......LHFF...."]


def temple(awake=False):
    p = Place("temple")
    x0, y0 = 4, 3
    heights = {(x0 + x, y0 + y): {"F": 16, "H": 11, "L": 5}[c] for y, row in enumerate(ROWS) for x, c in enumerate(row) if c in "FHL"}
    floor = {(x, y): 1.0 for x in range(x0 + 4, x0 + 18) for y in range(y0 + 1, y0 + 17)}
    floor.update({(x, y): 0.9 for x in range(x0 + 8, x0 + 14) for y in range(y0 + 16, y0 + 21)})
    floor.update({(x, y): 0.6 for (x, y) in [(6, 10), (6, 11), (7, 11), (22, 11), (23, 11), (22, 10), (5, 11), (11, 21), (18, 20), (11, 23), (18, 22)]})
    slabs(p.sc.img, floor, JADE, seed=5, keep=0.93, worn=0.2, moss=0.24)
    glow = ring(p.sc.img, awake)
    root(p.sc, [(4.6, 13.2), (8, 12.2), (9, 15.5), (11.6, 14.6)], 8, 1)
    root(p.sc, [(25.4, 12.2), (22, 12.6), (21, 10), (18.8, 10.6)], 7, 4)
    root(p.sc, [(6.4, 20.6), (8.8, 19.8), (9.6, 18.6)], 6, 7)
    p.ruin(Ruin(heights, stone=JADE, seed=31, moss=0.40))
    s, g = idol(awake=awake)
    X, Y = p.put(s, CX, 7.35, on=(CX, 8.3))
    p.glows.append((g, X, Y, Y + 1))
    p.light(CX, 7.6, 7.0 if awake else 5.6, COLD, 0.85 if awake else 0.55, 34)
    p.put(altar(), CX, 9.0)
    top = (y0 + 1) * TILE + 1
    for k, (x, long) in enumerate([(9.6, 14), (12.0, 9), (18.4, 12), (20.2, 14)]): p.put(ivy(long, 11, k + 20), x, y0, line=top, shadow=False)
    for k, (x, y) in enumerate([(9.4, 8.0), (20.6, 8.0), (9.4, 12.6), (20.6, 12.6), (9.4, 17.4), (20.6, 17.4)]):
        if k == 2: p.put(column(JADE, broken=True, high=18, seed=6, moss=0.4), x, y)
        elif k == 5: p.put(column(JADE, broken=True, high=12, seed=9, moss=0.4), x, y)
        else: p.put(column(JADE, high=31, moss=0.34, seed=k + 11), x, y)
    p.put(fallen(JADE, 28, 0.4, 12), 18.3, 18.6)
    for (x, y, f) in ((11.3, 7.6, 0), (18.7, 7.6, 1)): p.fire(x, y, TEAL, COLD, f, JADE, reach=6.2, strength=0.72)
    for k, (x, y, n) in enumerate([(8.7, 5.6, 4), (21.4, 5.8, 3), (8.6, 15.2, 3), (21.6, 15.0, 4), (11.2, 18.6, 3), (24.4, 13.4, 3), (5.6, 15.4, 4)]):
        p.put(glowcaps(n, k + 1), x, y)
        p.light(x, y, 4.4, COLD, 0.55, 5)
    for k, (x, y) in enumerate([(12.7, 6.9), (17.2, 5.4)]): pass
    for k in range(34):
        x, y = 8.3 + h(k, 1, 95) * 13.4, 5.4 + h(k, 2, 95) * 14
        if np.hypot(x - CX, y - CY) < 3.2: continue
        p.put(tuft(k), x, y, shadow=False)
    return p, glow


def asleep():
    p, _ = temple(False)
    p.put(mother(74, 27, "asleep"), CX, CY + 0.7)
    p.light(CX, CY - 0.2, 6.0, (0.92, 1.05, 0.72), 0.9)
    for k, (x, y, f) in enumerate([(12.5, 15.4, "front"), (18.4, 13.2, "side")]): p.put(slime("moss", mood="calm", facing=f), x, y)
    p.torch(12.7, 20.6, 6.5)
    p.torch(17.2, 20.6, 6.5)
    hero(p, CX, 19.9)
    img = p.draw()
    beam(img, CX, CY)
    return img


def awake():
    p, glow = temple(True)
    p.floor_glow = (glow, int(CX * TILE), int(CY * TILE))
    p.light(CX, CY, 7.5, COLD, 0.75)
    # she is in the air, and her shadow says where she will land
    sx, sy = CX + 0.3, CY + 1.6
    for y in range(-13, 14):
        for x in range(-36, 37):
            if (x / 36) ** 2 + (y / 13) ** 2 < 1: p.sc.img[int(sy * TILE) + y, int(sx * TILE) + x] *= 0.42
    p.put(mother(60, 50, "gape", lift=30), sx, sy, shadow=False, on=(CX, CY - 2))
    for k, (x, y, high) in enumerate([(12.2, 17.2, 22), (13.3, 18.0, 27), (14.5, 18.5, 30), (10.8, 15.4, 24), (19.3, 16.4, 26)]): p.put(spike(high, k), x, y)
    for (x, y, f) in [(11.2, 11.4, "front"), (19.2, 11.6, "side"), (18.0, 17.6, "front")]: p.put(slime("moss", mood="angry", facing=f), x, y)
    hero(p, 16.6, 18.6, "back")
    p.torch(12.7, 20.9, 6.0)
    p.torch(17.6, 20.9, 6.0)
    img = p.draw()
    # the light of the ring hangs over the floor
    return img


def big_map():
    """The torn map as it is read: from the old courtyard, past the roots and the glowcaps, to her temple; its edge torn through the last of it."""
    W, H = 118, 78
    s = Sheet(W + 4, H + 4, 0, 0)
    INK, RED = hexc("#5a3a26"), CLOTH[2]
    edge = lambda k, side: int(h(k // 3, side, 71) * 3)
    torn = lambda y: int(noise(0, y, 9, 72) * 13 + noise(0, y, 3, 73) * 4)
    for y in range(H):
        for x in range(W):
            if x < edge(y, 1) or y < edge(x, 2) or y >= H - edge(x, 3) or x > W - 1 - torn(y): continue
            t = 3 if noise(x, y, 17, 74) < 0.62 else 2
            if h(x // 2, y, 75) < 0.05: t -= 1
            if (x - 39) % 40 == 0 or y == 39: t = 2 if (x + y) % 2 else 1         # where it was folded
            if x < edge(y, 1) + 2 or y < edge(x, 2) + 2: t = 4
            if y >= H - edge(x, 3) - 2 or x > W - 3 - torn(y): t = 1
            s.put(x, y, PAPER[t])
    dot = lambda x, y, c=INK: s.put(x, y, c) if s.get(x, y) is not None else None
    def draw(x, y, rows, c=INK):
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                if ch == "#": dot(x + i, y + j, c)
                elif ch == "r": dot(x + i, y + j, RED)
                elif ch == "o": dot(x + i, y + j, PAPER[4])
    draw(9, 50, ["#.#.#....", "#####....", "#ooo#....", "#o#o###..", "#ooo#oo#.", "#o##oo##.", "#o##o#o#.", "#########"])                # the ruin
    draw(38, 18, ["..##...##..", ".#oo#.#oo#.", "#oooo#oooo#", "#ooo#o#ooo#"]); draw(66, 58, [".####.", "#oooo#", "######", "..##..", "..##..", ".####."]); draw(75, 61, [".##.", "####", ".#..", ".#.."])
    draw(48, 54, ["#.......#", ".#....##.", "..####...", ".#..#....", "#....#..."])                                                                # roots
    draw(84, 16, ["....#...#....", ".....#.#.....", "...#######...", "..#ooooooo#..", ".#oo##o##oo#.", ".#oo##o##oo#.", ".#ooooooooo#.", ".#oo#ooo#oo#.", "..#oo###oo#..", "#############", "#ooooooooooo#", "#############"])
    pts = [(20, 55), (34, 60), (44, 44), (58, 46), (66, 34), (80, 34)]
    walk = 0.0
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        n = int(np.hypot(x1 - x0, y1 - y0) * 2)
        for i in range(n):
            t = i / n
            walk += 0.5
            if walk % 5 < 2.6: dot(int(x0 + (x1 - x0) * t), int(y0 + (y1 - y0) * t + np.sin(walk * 0.25) * 2), RED)
    draw(80, 31, ["r...r", ".r.r.", "..r..", ".r.r.", "r...r"])
    draw(8, 8, ["....#....", "...#o#...", "..#.o.#..", ".#..o..#.", "#ooooooo#", ".#..o..#.", "..#.o.#..", "...#o#...", "....#...."])               # which way is up
    return s


def slam(sc, x, y, wide=62):
    """Where she lands: a ring thrown up from the floor."""
    s = Sheet(200, 60, 100, 40)
    steps = 260
    for a in sorted(range(steps), key=lambda q: np.sin(q / steps * 2 * np.pi)):
        t = a / steps * 2 * np.pi
        X, Y = np.cos(t) * wide, np.sin(t) * wide * 0.30
        n = int((3 + noise(a, 0, 7, 88) * 9) * (0.55 + 0.45 * (np.sin(t) + 1) / 2))
        for k in range(n): s.put(int(X), int(Y) - k, FUR[6 if k == n - 1 else 5 if k > n * 0.6 else 4 if k > 1 else 2])
        s.put(int(X), int(Y) + 1, FUR[0])
        if h(a, 3, 88) < 0.07:
            u, v = int(X * 1.06), int(Y * 1.06) - 9 - int(h(a, 4, 88) * 9)
            for (i, j, q) in [(0, 0, 6), (1, 0, 5), (2, 0, 4), (0, 1, 4), (1, 1, 3), (2, 1, 2), (0, 2, 1), (1, 2, 1), (2, 2, 1)]: s.put(u + i, v + j, JADE[q])
    sc.add(s, x, y, y - 30, shadow=False)


def sheet_of_her():
    from PIL import Image
    k, W = 4, 1640
    sc = Scene(410 // TILE + 1, 330 // TILE + 1)
    sc.img[:] = hexc("#2c4a45")
    slabs(sc.img, {(x, y) for x in range(-1, 28) for y in range(-1, 23)}, JADE, seed=9, keep=1.1, worn=0.12, moss=0.12)
    sc.img *= 0.72
    def add(sheet, x, y, line=None, shadow=True): sc.add(sheet, x, y, y if line is None else line, shadow=shadow)
    # she herself
    add(mother(74, 27, "asleep"), 62, 78); add(mother(), 200, 78); add(mother(70, 40, "angry"), 338, 78)
    # the leap: gathers, flies, lands
    def shade(x, y, rx, ry, by=0.5):
        for j in range(-ry, ry + 1):
            for i in range(-rx, rx + 1):
                if (i / rx) ** 2 + (j / ry) ** 2 < 1: sc.img[y + j, x + i] *= by
    add(mother(80, 28, "angry"), 60, 196)
    shade(190, 192, 32, 10); add(mother(58, 50, "gape", lift=26), 190, 192, shadow=False)
    slam(sc, 334, 184, 70); add(mother(88, 22, "angry"), 334, 186)
    # the roots
    crack = Sheet(80, 30, 40, 16)
    for n, (dx, dy) in enumerate([(1, 0.1), (-1, 0.2), (0.6, -0.5), (-0.7, -0.45), (0.5, 0.6), (-0.5, 0.62)]):
        for t in range(19):
            x, y = int(dx * t + np.sin(t * 0.9 + n) * 1.2), int(dy * t * 0.62)
            crack.put(x, y, hexc("#14222a")); crack.put(x, y + 1, JADE[4])
    add(crack, 32, 288, 0, shadow=False)
    add(spike(14, 1), 82, 292); add(spike(30, 2), 120, 294)
    # her young
    add(mother(66, 44, "gape"), 222, 296)
    for (x, y, pose, lift) in ((268, 262, "apex", 26), (292, 280, "fall", 8)): add(slime("moss", mood="angry", facing="side", pose=pose, lift=lift), x, y + lift, shadow=False)
    add(slime("moss", mood="angry"), 306, 298)
    # caps she drinks from
    add(glowcaps(4, 3), 362, 296)
    im = image(sc.draw(lambda c: c * 0.62)[:316, :410], k)
    out = Image.new("RGB", (W, 1264 + 3 * 60 + 560), "#13201f")
    # three bands of the scene, each under its words
    cuts = [(0, 92), (92, 210), (210, 316)]
    names = [["Asleep: just a hill", "Awake", "Hurt: half her health gone"], ["1  The great leap", "Her shadow shows where", "Get out of the ring"], ["2  Roots: the floor cracks first", "3  Her young", "Glowcaps heal her"]]
    y = 0
    for (a, b), row in zip(cuts, names):
        xs = (22, 580, 1110) if a < 200 else (22, 720, 1290)
        for x, t in zip(xs, row): words(out, x, y + 13, t, 30)
        out.paste(im.crop((0, a * k, W, b * k)), (0, y + 60)); y += 60 + (b - a) * k
    m = big_map()
    pic = image(m.rgb, 6, m.on, hexc("#13201f"))
    words(out, 22, y + 16, "The torn map, found in the ruins", 30); out.paste(pic, (22, y + 66))
    words(out, 800, y + 16, "The offering: a moss heart", 30)
    o = offering(); o2 = image(o.rgb, 14, o.on, hexc("#13201f")); out.paste(o2, (800, y + 66))
    for i, t in enumerate(("Made at a workbench from gel,", "moss and blossoms. Lay it in", "the bowl to wake her again.")): words(out, 1130, y + 170 + i * 42, t, 28, fill="#b9d8c4", bold=False)
    return out.crop((0, 0, W, y + 560))


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "temple")
    os.makedirs(out, exist_ok=True)
    for name, make, title in (("temple", asleep, "The overgrown temple"), ("fight", awake, "She wakes")):
        im = image(make()[16:-8, 40:-24], 4)
        words(im, 18, 12, title, 34)
        im.save(os.path.join(out, name + ".png"))
        print(name, im.size)
    im = sheet_of_her()
    im.save(os.path.join(out, "mother.png"))
    print("mother", im.size)
