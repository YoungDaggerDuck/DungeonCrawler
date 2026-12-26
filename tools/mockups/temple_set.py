# The overgrown temple of Mossdeep as a stage (22 December 2026, second round): everything on whole tiles and in the game's own view.
#
# Its story, told by what stands in it: people once lived under something old and gentle that slept here as a mossy hill. They grew afraid, carved her a face
# of stone and a cuff for each wrist, and bound her with them. Two watchers still guard the great stone face the mask was copied from; the ring in the floor
# is the lock. look_temple.py draws the stills, film_temple.py the fight.

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mother import *  # noqa: E402,F403
from stagecraft import *  # noqa: E402,F403
from stagecraft import Set, sprite, bough  # noqa: E402

CX, CY, R = 18.0, 14.0, 74              # the ring: its middle in tiles, and how far out its signs lie, in pixels
SIGNS = 28

ROWS = ["HFFFFFFFFFFFFFFFFFFFFH",
        "F....................F",
        "F....................F",
        "H....................F",
        "L....................F",
        ".....................H",
        "L....................L",
        "H.....................",
        "F.....................",
        "F....................L",
        "F....................H",
        "H....................F",
        "L....................F",
        ".....................F",
        "L....................H",
        "H....................L",
        "FHL................LHF",
        ".FFFFHL........LHFFF.."]
X0, Y0 = 7, 3


def sign(k, u, v):
    """The cut signs of the ring, four of them, over and over: a leaf, a sun, a hand's mark, a root forking. No letter of any script."""
    d = np.hypot(u, v)
    leaf = (abs(u) / 3.1) ** 1.3 + (abs(v) / 5.0) ** 1.6
    return [0.62 < leaf < 1.15 or abs(u) < 0.6 and abs(v) < 4,
            2.9 < d < 4.4 or d < 1.4,
            abs(u) < 0.8 and -1.5 < v < 4.6 or (abs(abs(u) - 2.6) < 0.8 and 0 < v < 3.8) or (d < 3.2 and -2.8 < v < -1.0),
            abs(u) < 0.8 and v < 0.5 or (abs(abs(u) - v * 0.8) < 0.9 and 0 <= v < 4.6)][k % 4]


def ring(img):
    """The lock, cut into the floor: a band of pale stone, signs between two lines. Gives where each sign is, and its lines."""
    where, lines = [[] for _ in range(SIGNS)], []
    for y in range(-R - 12, R + 13):
        for x in range(-R - 12, R + 13):
            d = np.hypot(x + 0.5, y + 0.5)
            if not R - 11 < d < R + 11: continue
            X, Y = int(CX * TILE) + x, int(CY * TILE) + y
            a = (np.arctan2(y + 0.5, x + 0.5) / (2 * np.pi) + 1) % 1
            k = int(a * SIGNS) % SIGNS
            u, v = (a * SIGNS - k - 0.5) * 2 * np.pi * R / SIGNS, d - R
            worn = noise(X, Y, 12, 60) > 0.74
            seam = abs(u) > np.pi * R / SIGNS - 0.6
            t = 3.4 + (0.6 if h(k, 5, 61) > 0.6 else 0) - (0.5 if x + y > 0 else 0)
            if d < R - 9.6 or d > R + 9.6: t = 1
            elif seam: t = 2
            elif d < R - 8.4 or d > R + 8.4: t = 4.4 if x + y < 0 else 3
            c = JADE[int(round(t))] * np.array([0.92, 0.92, 0.94])
            line = abs(abs(v) - 6.6) < 0.7
            if line and not worn: c = JADE[1] * 0.8; lines.append((Y, X))
            if sign(k, u, v): c = JADE[0] * 1.1; where[k].append((Y, X))
            elif sign(k, u - 1, v - 1): c = JADE[5] * 0.92
            if worn and not sign(k, u, v): c = MOSS[2 if h(X, Y, 4) < 0.7 else 3] * 0.9 if noise(X, Y, 12, 60) > 0.80 else c
            img[Y, X] = c
    return [tuple(np.array(w).T) for w in where], tuple(np.array(lines).T)


def dais():
    """Two steps, six tiles by two and a half, and on them the great stone face that the mask was copied from."""
    m = Model(140, 110, 70, 100)
    a = m.material(JADE, mixed(ashlar(6, 16, 5), lambda q: np.where(q["top"] & (((q["x"] + 200) % 16 < 1) | ((q["y"] + 200) % 14 < 1)), -1.6, 0)), moss=0.16, seed=6)
    m.solid(box(0, -24, 0, 6, 112, 46), a, 6)
    m.solid(box(0, -28, 6, 12, 84, 32), a, 12)
    b = m.material(JADE, ashlar(9, 40, 8, wear=0.1), moss=0.18, seed=12)
    m.solid(box(0, -35, 12, 16, 48, 14), b, 16)
    m.solid(box(0, -36, 16, 50, 38, 9), b, 50)
    m.fill(-56, 57, -42, -1, 0, 6); m.fill(-20, 21, -36, -26, 6, 30)
    s, _ = m.paint(MOSS)
    face, eyes = mask(0, "off", 100, wide=34, high=40)
    y = -47
    for Y, X in zip(*np.nonzero(face.on)):
        for d in (1, 2): s.put(X - face.ox + d, Y - face.oy + y + d, JADE[1])
    for Y, X in zip(*np.nonzero(face.on)):
        c = face.rgb[Y, X]
        k = float(c.mean()) / 255                                        # cut of the temple's own stone, older and greener than hers
        c = JADE[int(np.clip(round(k * 7.2 - 0.4), 0, 6))] if not (c[1] > c[0] * 1.25 and c[1] > c[2] * 1.2) else MOSS[2 if k < 0.42 else 3]
        s.put(X - face.ox, Y - face.oy + y, c)
    return s


def offering_bowl():
    """The broad bowl before it, one tile and a half: here a new mask is laid to call her again."""
    m = Model(56, 60, 28, 48)
    st = m.material(JADE, plain, moss=0.2, seed=4)
    m.solid(drum(0, -12, 0, 3, 8), st, 3)
    m.solid(drum(0, -12, 3, 8, 5), st, 8)
    m.solid(cut(turned(0, -12, [(7, 5), (10, 10), (14, 13.4)]), turned(0, -12, [(9.6, 8), (14.6, 11.2)])), st, 14)
    water = m.material([hexc("#0f3038"), hexc("#17505a"), hexc("#1f6f74"), hexc("#2c9690"), hexc("#5fdcbc"), hexc("#a9f6d4"), hexc("#f0fff6")], lambda q: np.where((np.floor(q["sx"] + q["sy"] * 2) % 9 < 2), 0.6, -0.8))
    m.solid(drum(0, -12, 8, 11, 9.6), water, 11)
    m.fill(-9, 10, -16, -5, 0, 12)
    return m.paint(MOSS)[0]


def temple(boughs=True):
    p = Set("temple")
    img = p.sc.img
    floor = {}
    for x in range(X0 + 1, X0 + 21):
        for y in range(Y0 + 1, Y0 + 17):
            if p.map[y][x] == "~": continue
            d = max(abs(x + 0.5 - CX) / 10.5, abs(y + 0.5 - 12) / 9)
            floor[x, y] = 1.0 if d < 0.72 else 0.93 if d < 0.9 else 0.80
    for x in range(X0 + 7, X0 + 15):
        for y in range(Y0 + 17, Y0 + 22): floor[x, y] = 0.86 - (y - Y0 - 17) * 0.17
    for t in [(6, 8), (5, 8), (6, 9), (28, 10), (29, 10), (28, 11), (30, 11)]: floor[t] = 0.6
    fine = {(13, 8), (22, 8), (13, 19), (22, 19), (17, 20), (18, 20), (17, 21), (18, 21)}
    flags(img, floor, JADE, seed=5, worn=0.24, moss=0.20, fine=fine, dark=0.80)
    p.signs, p.lines = ring(img)
    medallion(img, CX, CY, 30, JADE, seed=8)
    p.ruin(Ruin({(X0 + x, Y0 + y): {"F": 16, "H": 11, "L": 5}[c] for y, row in enumerate(ROWS) for x, c in enumerate(row) if c in "FHL"}, stone=JADE, seed=31, moss=0.36))
    p.put(dais(), CX, 7.0, on=(CX, 9.6))
    p.put(offering_bowl(), CX, 8.9)
    p.put(watcher(JADE, 0.26, 3), CX - 5, 7.0); p.put(watcher(JADE, 0.30, 5), CX + 5, 7.0)
    pillars = [(10.5, 7, 0), (25.5, 7, 0), (12.5, 11, 0), (23.5, 11, 0), (12.5, 17, 1), (23.5, 17, 0), (12.5, 20, 0), (23.5, 20, 2)]
    for k, (x, y, state) in enumerate(pillars):
        p.put(pillar(JADE, 40 if not state else 22 if state == 1 else 12, bool(state), 0.24, k + 3, carved_=state < 2), x, y)
        p.solid.add((int(x), int(y) - 1))
    p.put(fallen_pillar(JADE, 28, 0.3, 4), 26, 20)
    for k, (x, y) in enumerate([(15.5, 7.98), (20.5, 7.98)]):
        s, g = bowl(JADE, TEAL, k)
        p.put(s, x, y, glow=g, lamp="bowls")
        p.lamp("bowls", x, y - 0.3, 6.4, (0.42, 1.02, 0.92), 0.62, 15)
    for k, (x, y) in enumerate([(14.5, 20.98), (21.5, 20.98)]):
        s, g = bowl(OLD, FIRE, k)
        p.put(s, x, y, glow=g, lamp="fires")
        p.lamp("fires", x, y - 0.3, 6.6, (1.18, 0.82, 0.50), 0.95, 15)
    caps = [sprite("glowcap-%d" % k) for k in range(4)]
    for k, (x, y) in enumerate([(8.6, 5.0), (9.4, 5.6), (27.3, 5.2), (8.5, 17.4), (9.3, 18.2), (27.4, 16.2), (26.7, 17.0), (12.4, 15.4), (24.3, 9.4), (5.2, 11.6), (30.6, 13.2), (31.2, 13.9), (11.2, 22.6), (25.6, 23.2), (15.2, 4.72), (12.2, 4.8)]):
        s, g = caps[k % 4]
        p.put(s, x, y, glow=g, lamp="caps")
        p.lamp("caps", x, y, 4.2, (0.42, 1.02, 0.92), 0.55, 6 if k % 2 == 0 else 0)
    ferns = [sprite("fern-%d" % k)[0] for k in range(3)]
    for k, (x, y) in enumerate([(8.4, 7.4), (27.5, 8.6), (8.8, 11.6), (27.2, 12.2), (8.6, 15.8), (27.2, 19.0), (10.2, 19.6), (12.2, 22.2), (24.2, 22.0), (5.4, 6.4), (30.4, 8.0), (4.8, 15.6), (31.0, 18.4), (13.0, 25.2), (22.6, 25.6)]):
        p.put(ferns[k % 3], x, y)
    for k, (x, y) in enumerate([(9.6, 5.2), (13.6, 9.2), (22.4, 9.4), (26.4, 14.8), (10.2, 16.4), (24.6, 18.6), (16.2, 21.8), (19.6, 22.4), (28.4, 6.6), (6.4, 13.2), (29.6, 15.4), (11.6, 8.8), (24.8, 12.6)]): p.put(tuft(k), x, y, shadow=False)
    p.put(jar(0, 1, 0.2), 9.0, 9.4); p.put(jar(1, 2, 0.2), 9.7, 9.7); p.put(jar(2, 3, 0.2), 27.0, 10.2)
    p.put(blocks(JADE, 4, 5, 0.3), 8.4, 13.6); p.put(blocks(JADE, 5, 8, 0.3), 27.6, 10.9); p.put(blocks(JADE, 5, 3, 0.3), 14.5, 22.0)
    top = Y0 * TILE + TILE + 1
    for k, (x, long) in enumerate([(9.8, 13), (12.6, 9), (14.3, 13), (21.9, 11), (24.2, 14), (26.6, 10)]): p.put(ivy(long, 11, k + 20), x, Y0 + 0.1, line=top, shadow=False)
    if boughs:                                                             # roots as thick as a tile, over the walls and across the floor toward the ring
        for k, (pts, thick, line) in enumerate([
                ([(6, 128, 0.7), (40, 118, 1.0), (84, 112, 1.0), (122, 104, 1.0), (146, 122, 0.95), (168, 146, 0.85), (196, 152, 0.7)], 15, 9.6),
                ([(584, 246, 0.8), (550, 234, 1.0), (512, 226, 1.0), (464, 206, 1.0), (438, 224, 0.95), (416, 238, 0.85), (390, 232, 0.65)], 15, 14.8),
                ([(26, 352, 0.6), (60, 332, 1.0), (96, 316, 1.0), (124, 300, 1.0), (150, 306, 0.9), (178, 300, 0.75), (206, 286, 0.6)], 14, 19.4),
                ([(296, -6, 0.8), (330, 20, 1.0), (366, 38, 1.0), (392, 62, 0.95), (412, 96, 0.8), (404, 122, 0.6)], 14, 7.6),
                ([(84, 112, 0.5), (112, 128, 0.62), (128, 150, 0.5), (124, 172, 0.36)], 14, 9.5),
                ([(464, 206, 0.6), (446, 190, 0.6), (424, 186, 0.45), (408, 176, 0.3)], 14, 14.7),
                ([(330, 442, 0.7), (352, 408, 0.9), (384, 388, 0.8), (400, 362, 0.55)], 13, 26)]):
            s = bough(pts, thick, k + 1, (p.W, p.H))
            p.put(s, 0, 0, line=line * TILE, shadow=False)
            p.kept[-1] = p.kept[-1][:6] + (None,)                          # it is long: lit where it lies, not by its foot
            on = s.on
            for d in (1, 2, 3):
                sh = np.zeros_like(on); sh[d:, d:] = on[:-d, :-d]
                img[sh & ~on] *= 0.84
    return p


def shine(p, levels, base=0.0):
    """Lights the ring: `levels` is how bright each of its signs is, `base` its two lines. For Set.frame's `paint`."""
    def paint(img, glow):
        for k, where in enumerate(p.signs):
            a = float(levels[k])
            if a <= 0.02: continue
            lo, hi = (GLOW[0], GLOW[2]) if a < 0.5 else (GLOW[2], GLOW[4])
            q = a * 2 if a < 0.5 else a * 2 - 1
            img[where] = lo * (1 - q) + hi * q
            glow[where] = True
        if base > 0.02:
            img[p.lines] = GLOW[0] * (1 - base) + GLOW[3] * base
            glow[p.lines] = True
    return paint


def daylight(p, img, x, y, wide=60, strength=0.2, t=0.0):
    """Daylight through a hole far above, with motes in it, falling to (x, y) in tiles."""
    X, Y = int(x * TILE), int(y * TILE)
    for yy in range(0, min(p.H, Y + 18)):
        lean = (Y - yy) * 0.34
        cx, half = X + lean, wide / 2 * (0.72 + 0.28 * yy / Y)
        xs = np.arange(max(0, int(cx - half - 6)), min(p.W, int(cx + half + 6)))
        if not len(xs): continue
        e = np.clip((half - np.abs(xs - cx)) / 9, 0, 1)
        stripe = 0.74 + 0.26 * np.sin((xs - cx) * 0.36 + np.sin(t * 0.5) * 0.6)
        fade = min(1, (Y + 18 - yy) / 30) * (0.55 + 0.45 * yy / Y)
        img[yy, xs] += ((e * stripe * fade * strength)[:, None] * np.array([214, 255, 168])).astype(np.float32)
    for k in range(int(wide * 0.6)):
        yy = int((h(k, 1, 97) * Y + t * (3 + 5 * h(k, 3, 97))) % Y)
        xx = int(X + (Y - yy) * 0.34 + (h(k, 2, 97) - 0.5) * wide * 0.8 + np.sin(t + k) * 2)
        if 0 <= xx < p.W: img[yy, xx] = img[yy, xx] * 0.3 + np.array([236, 255, 190]) * min(1, strength * 4) * 0.7
