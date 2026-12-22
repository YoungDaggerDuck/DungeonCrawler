# What the ruins and the temple are built of, second round (22 December 2026, the owner: "a lot of the art doesn't fully match/play into our semi-3D
# visual design as well as the tile setup"). Every thing here is made of solids and drawn by view.py, so all of it is seen from the one place the game is
# seen from; and each stands on whole tiles: a column on one, a well and a statue on two by two, a gateway on four by one.
#
# A sheet's origin is the middle of the thing's tiles at their south edge, on the ground.

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from places import *  # noqa: E402,F403
from view import *  # noqa: E402,F403
import view  # noqa: E402

DARK = [hexc("#0c1220"), hexc("#111a2c"), hexc("#18283c"), hexc("#21384e"), hexc("#2c4c62"), hexc("#3c667c"), hexc("#5c90a4")]


def up(tiles_deep, depth=0.8):
    """Where the middle of a thing so many tiles deep lies, up the screen from its south edge."""
    return -tiles_deep * TILE / 2 / depth + (1 / depth - 1) * 0


# A carving down the front of a tall pillar, seven across: a leaf opening on its stem, over and over. "d" is cut in, "l" stands out.
STEM = ["...l...", "..dld..", ".dl.ld.", "dl.d.ld", "d.ldl.d", ".d.l.d.", "..dld..", "d..l..d", ".dd.dd."]


def carve(s, rows, x0, y0, y1, stone):
    """Cuts a pattern into what is already painted: each pixel goes down two tones of its own stone, or up one. Moss is left as it is."""
    for y in range(y0, y1):
        for x, ch in enumerate(rows[(y - y0) % len(rows)]):
            c = s.get(x0 + x, y)
            if ch == "." or c is None: continue
            k = [i for i in range(len(stone)) if np.abs(c - stone[i]).sum() < 3]
            if k: s.put(x0 + x, y, stone[max(0, min(6, k[0] + (-2 if ch == "d" else 1)))])


def pillar(stone=OLD, high=24, broken=False, moss=0.0, seed=0, round_=False, carved_=False):
    """A column on one tile: a square foot, a shaft, a square head whose top is seen whole. A broken one ends in its rough heart."""
    m = Model(40, 76, 20, 66)
    cy = -8 / 0.8 - 0.4
    a = m.material(stone, mixed(framed(0, cy, 16, 16, 2, 1.2, seed), ashlar(9, 30, seed, wear=0)), moss=moss, seed=seed)
    r = 5.6
    shaft = m.material(stone, drums(8, 5 if round_ else None, (0, cy)) if round_ else mixed(drums(18), lambda q: 0 if carved_ else np.where(q["side"] & (np.abs(q["x"]) < 2.6) & (q["z"] > 8) & (q["z"] < high - 6), np.where(np.abs(q["x"] + 2) < 0.6, -1.4, np.where(np.abs(q["x"] - 2) < 0.6, 0.7, -0.5)), 0)), moss=moss * 0.9, seed=seed + 1)
    m.solid(box(0, cy, 0, 4, 15.6, 15.6), a, 4)
    m.solid(box(0, cy, 4, 6, 13, 13), shaft, 6)
    if broken:
        rag = lambda x, y: high - 3 + 5 * field(x + 50, y + 50, 4, seed) - 0.35 * (x + y - cy) * (1 if seed % 2 else -1) * 0.5
        heart = m.material(stone, lambda q: np.where(q["top"], np.where(hashes(np.floor(q["x"] / 2 + 40), np.floor(q["y"] / 2 + 40), seed) > 0.6, 0.6, -0.5), 0), moss=moss, seed=seed + 2)
        body = drum(0, cy, 6, high + 4, r) if round_ else box(0, cy, 6, high + 4, 11, 11)
        m.solid(lambda x, y, z: np.maximum(body(x, y, z), z - rag(x, y)), shaft, high + 4)
        t = (m.mat == shaft) & (m.n[..., 2] > 0.5) & (m.z > high * 0.6)
        m.mat[t] = heart
    else:
        m.solid(drum(0, cy, 6, high - 4, r) if round_ else box(0, cy, 6, high - 4, 11, 11), shaft, high - 4)
        m.solid(box(0, cy, high - 4, high - 2, 13, 13), shaft, high - 2)
        m.solid(box(0, cy, high - 2, high + 2, 15.6, 15.6), a, high + 2)
    m.fill(-7, 8, -13, -1, 0, min(30, high))
    s, _ = m.paint(MOSS)
    if carved_:
        foot = int(round((cy + 5.5) * 0.8)) - 7                             # the lowest row of the shaft's front
        top = foot - (high - 11) if not broken else foot - (high - 13)
        carve(s, STEM, -3, top, foot, stone)
        for x in range(-5, 6):                                              # a band of studs under it
            c = s.get(x, foot + 1)
            if c is not None and x % 3 != 1: s.put(x, foot + 1, stone[1])
    return s


def fallen_pillar(stone=OLD, long=28, moss=0.0, seed=0):
    """Three drums of a round one, on their side, over two tiles."""
    m = Model(64, 36, 32, 28)
    cy = -9.5
    t = m.material(stone, lambda q: np.where((q["x"] + 40) % 9 < 1, -1.7, np.where((q["x"] + 40) % 9 > 8, 0.5, 0)) + np.where(np.abs(((np.arctan2(q["z"] - 5.6, q["y"] - cy) / np.pi * 5) % 1) - 0.2) < 0.18, -0.6, 0), moss=moss, seed=seed)
    end = m.material(stone, lambda q: np.where(np.hypot(q["y"] - cy, q["z"] - 5.6) < 2.2, -1.0, 0.6))
    a = -long / 2
    m.solid(lying(cy, 5.6, a, a + long - 10.5, 5.6), t, 12)
    m.solid(turn(lying(cy, 5.6, a + long - 8, a + long + 1, 5.6), a + long - 3, cy, 0.22), t, 12)
    m.solid(lying(cy, 5.6, a - 0.9, a + 0.2, 5.4), end, 12)
    m.fill(int(a), int(a + long), -12, -3, 0, 9)
    return m.paint(MOSS)[0]


def blocks(stone=OLD, n=5, seed=0, moss=0.0, wide=15, deep=11):
    """Fallen blocks: squared stones, each turned its own way."""
    m = Model(48, 40, 24, 32)
    for k in range(n):
        x, y = (h(k, seed, 1) - 0.5) * wide, -8 - (h(k, seed, 2) - 0.5) * deep
        w, d, t = 5 + h(k, seed, 3) * 4, 5 + h(k, seed, 4) * 3, 3 + h(k, seed, 5) * 3
        q = m.material(stone, plain, lift=(h(k, seed, 7) - 0.5) * 0.8, moss=moss, seed=seed + k)
        m.solid(turn(box(x, y, 0, t, w, d), x, y, (h(k, seed, 6) - 0.5) * 1.5), q, t + 0.5, step=0.34)
        m.fill(int(x - w / 2), int(x + w / 2), int(y * 0.8 - 3), int(y * 0.8 + 3), 0, int(t))
    return m.paint(MOSS)[0]


def gateway(stone=OLD, moss=0.25, seed=0, broken=False):
    """An archway over a way two tiles wide, on two piers of a tile each. Its top is a road of stones one could walk; under it is shade."""
    m = Model(92, 84, 46, 74)
    cy = -8 / 0.8 - 0.2
    pier = m.material(stone, mixed(ashlar(6, 10, seed)), moss=moss, seed=seed)
    head = m.material(stone, mixed(ashlar(6, 10, seed + 1), lambda q: np.where(q["top"], np.where((q["x"] + 64) % 11 < 1, -1.8, np.where(np.abs(q["y"] - cy) < 3.6, -0.9, -0.1)), 0)), moss=moss, seed=seed + 2)
    ring = m.material(stone, lambda q: np.where((np.arctan2(q["z"] - 15, q["x"]) / np.pi * 11) % 1 < 0.20, -2.0, 0.9), moss=moss * 0.4, seed=seed + 3)
    foot = m.material(stone, framed(24, cy, 17, 17, 1, 0.3))
    for side in (-1, 1):
        m.solid(box(side * 24, cy, 0, 3, 17, 16.6), foot, 3)
        if broken and side > 0:                                              # what is left of a pier: broken off course by course, its rough heart seen
            heart = m.material(stone, lambda q: np.where(hashes(np.floor(q["x"] / 2 + 60), np.floor(q["y"] / 2 + 60), seed) > 0.55, 0.3, -1.1), moss=moss, seed=seed + 7)
            rag = lambda x, y: 11 + 2.5 * np.floor(2.6 * field(x + 50, y + 50, 8, seed)) + np.where(x + y * 0.4 > 21, -4, 2)
            body = box(24, cy, 3, 20, 14.6, 14)
            m.solid(lambda x, y, z: np.maximum(body(x, y, z), z - rag(x, y)), pier, 20)
            m.mat[(m.mat == pier) & (m.n[..., 2] > 0.5) & (m.z > 7)] = heart
        else: m.solid(box(side * 24, cy, 3, 30, 14.6, 14), pier, 30)
        m.fill(side * 24 - 7, side * 24 + 8, -12, -1, 0, 26)
    hole = lambda x, y, z: np.hypot(x / 16.8, np.maximum(0, z - 15) / 12.5) - 1
    limit = (lambda x, y, z: x - (3 + 6 * field(z + 20, y + 40, 5, seed) - (z - 28) * 0.8)) if broken else None
    span = cut(box(0, cy, 14, 33, 63, 13), hole)
    voussoir = cut(both(lambda x, y, z: np.hypot(x / 21.6, np.maximum(0, z - 15) / 17.0) - 1, box(0, cy, 14, 33, 63, 14.6)), hole)
    if broken: span, voussoir = both(span, limit), both(voussoir, limit)
    m.solid(span, head, 33)
    m.solid(voussoir, ring, 33)
    if not broken: m.fill(-16, 17, -11, -2, 24, 30)
    if broken:
        for (x, y, w) in ((13, -3.5, 8), (4, 2, 6)): m.solid(turn(box(x, y, 0, 5, w, 6), x, y, 0.4), pier, 5.5)
    return m.paint(MOSS)[0]


def well(stone=OLD, moss=0.3, seed=0, frame=True):
    """A well on two tiles by two: a thick ring of stones, and down inside it the far wall of its shaft and the water."""
    m = Model(52, 72, 26, 58)
    cy = -16 / 0.8
    R, r, high = 15.4, 10.0, 8
    rim = m.material(stone, mixed(segments(0, cy, 13, 0.3), ashlar(4, 8.5, seed, (0, cy, R))), moss=moss, seed=seed)
    # down inside: shaft and water, drawn first and nearer things over it
    deep = m.material([c * 0.62 for c in stone], lambda q: ashlar(4, 7, seed + 1, (0, cy, r))(q) - np.clip((2 - q["z"]) / 3.4, 0, 2.6), moss=moss * 0.8, seed=seed + 4)
    water = m.material(DARK, lambda q: np.where(field(q["x"] + 60, q["y"] * 1.7 + 60, 5, 8) > 0.70, 1.2, 0) + np.where(q["y"] < cy - r + 6, -1.0, 0), lift=-2.6)
    inside = np.hypot(m.sx, (m.sy + high) / 0.8 - cy) < r - 0.2
    keep = (m.z.copy(), m.mat.copy())
    m.solid(cut(drum(0, cy, -9, high, r + 1.4), drum(0, cy, -20, 20, r)), deep, high, foot=-9)
    m.solid(drum(0, cy, -12, -8, r), water, -8, foot=-9)
    m.z[~inside], m.mat[~inside] = keep[0][~inside], keep[1][~inside]
    m.solid(cut(drum(0, cy, 0, high, R), drum(0, cy, -1, high + 1, r)), rim, high)
    if frame:                                                            # two posts, a beam, and a bucket let down
        tim = m.material(OAK, wood("y", 5, 2)); beam = m.material(OAK, wood("x", 3, 3), lift=0.3)
        for side in (-1, 1): m.solid(box(side * 13, cy, high, high + 17, 3, 3.4), tim, high + 17)
        m.solid(lying(cy, high + 17, -16, 16, 1.9), beam, high + 20)
        rope = m.material(PAPER, plain, lift=0.0)
        m.solid(box(1, cy, 4, high + 16, 1.0, 1.2), rope, high + 16)
        pail = m.material(OAK, lambda q: np.where(np.abs(q["z"] - 5) < 0.6, -1.6, np.where((q["x"] + 20) % 3 < 1, -0.8, 0)))
        m.solid(cut(drum(1, cy, 1, 8, 3.2, 3.9), drum(1, cy, 6, 9, 2.6)), pail, 8)
    m.fill(-14, 15, -26, -1, 0, 8)
    return m.paint(MOSS)[0]


def bowl(stone=OLD, fire=FIRE, frame=0, low=False, big=False):
    """A fire bowl on a foot, one tile: the coals are seen in it. Gives it and its fire."""
    m = Model(40, 60, 20, 48)
    cy = -8 / 0.8
    st = m.material(stone, framed(0, cy, 11, 11, 1, 0.0))
    m.solid(box(0, cy, 0, 3, 11, 11), st, 3)
    m.solid(drum(0, cy, 3, 8, 3.0), st, 8)
    iron = m.material(IRON, plain, lift=-0.9)
    m.solid(cut(turned(0, cy, [(6, 2.5), (8, 4.6), (10, 6.2), (12, 6.8)]), turned(0, cy, [(9.4, 3.5), (12.5, 5.6)])), iron, 12)
    coal = m.material([hexc("#2a1220"), hexc("#5a1c1c"), hexc("#a3301c"), hexc("#e8661e"), hexc("#ffb02e"), hexc("#ffe07a"), hexc("#fff6c8")] if fire is FIRE else [hexc("#0e2a34"), hexc("#14566a"), hexc("#1b8290"), hexc("#2db3a8"), hexc("#5fdcbc"), hexc("#a9f6d4"), hexc("#f0fff6")],
                      lambda q: hashes(np.floor(q["x"] / 2 + 30), np.floor(q["y"] / 2 + 30) + frame, 4) * 3.4 - 3.0, glow=True)
    m.solid(drum(0, cy, 8, 10, 5.4), coal, 10)
    m.fill(-5, 6, -10, -3, 0, 11)
    s, g = m.paint(MOSS)
    if not low: g.rows(-4, int(cy * 0.8) - 21, FLAMES[frame % 2], fire)
    return s, g


def coffer(open_=False):
    """A chest on one tile: its lid seen from above, bound in bronze."""
    m = Model(40, 56, 20, 46)
    cy = -8 / 0.8 + 0.6
    wide, half = 7.5, 5.6
    band = lambda q: np.abs(np.abs(q["x"]) - 4.5) < 1.05
    grain = lambda q: np.where((q["x"] + 60) % 3.0 < 1, -0.9, 0) * q["side"] + np.where(q["top"] & (hashes(np.floor(q["x"] / 4 + 40), np.floor(q["y"] / 2.6 + 40), 3) > 0.62), 0.6, 0) + np.where(q["top"] & ((q["y"] + 60) % 3.4 < 0.9), -0.8, 0)
    plank = m.material(OAK, grain, lift=-1.35, contrast=2.9)
    brass = m.material(BRONZE, plain, lift=-0.9, contrast=2.6)
    m.solid(box(0, cy, 0, 6, wide * 2, half * 2), plank, 6)
    if open_:
        inside = m.material([c * 0.45 for c in OAK], plain)
        gold = m.material(GOLD, lambda q: np.where(hashes(np.floor(q["x"] + 40), np.floor(q["y"] + 40), 6) > 0.62, 1.0, np.where(hashes(np.floor(q["x"] + 40), np.floor(q["y"] + 40), 9) > 0.6, -1.0, 0)), lift=-1.7)
        m.solid(box(0, cy, 6, 7, wide * 2, half * 2), plank, 7)
        m.solid(box(0, cy, 6, 7.6, wide * 2 - 3.4, half * 2 - 3), inside, 7.6)
        m.solid(ball(0, cy + 0.6, 5.6, 5.6, 4.0, 4.4), gold, 10)
        shell = both(lying(cy - half - 0.4, 8.5, -wide, wide, half + 1), lambda x, y, z: y - (cy - half + 0.6))
        m.solid(cut(shell, lying(cy - half + 1.2, 8.5, -wide + 1.4, wide - 1.4, half)), plank, 15)
        m.solid(both(lying(cy - half + 0.4, 8.5, -wide + 1.4, wide - 1.4, half), lambda x, y, z: y - (cy - half + 0.2)), inside, 14)
    else:
        m.solid(both(lying(cy, 5.4, -wide, wide, half + 0.05, 0.98), lambda x, y, z: 5.8 - z), plank, 12)
    wood_ = m.mat == plank
    m.mat[wood_ & band(dict(x=m.sx))] = brass
    m.mat[(m.mat == plank) & (np.abs(m.z - 5.7) < 0.75) & (m.n[..., 1] > 0.4)] = brass
    m.fill(-7, 8, -11, -1, 0, 10)
    s, _ = m.paint(None)
    y = int(np.floor((cy + half) * 0.8 - 5.6))
    for (dx, dy, t) in [(-2, 0, 3), (-1, 0, 4), (0, 0, 3), (1, 0, 2), (-2, 1, 3), (-1, 1, 1), (0, 1, 0), (1, 1, 1), (-2, 2, 2), (-1, 2, 2), (0, 2, 1), (1, 2, 1)]: s.put(dx, y + dy, GOLD[t] if t else hexc("#2a1620"))
    return s


def jar(kind=0, seed=0, moss=0.0):
    """A clay pot, its mouth seen."""
    m = Model(28, 40, 14, 32)
    cy = -8 / 0.8 + 1
    p, mouth, belt = [([(0, 3.4), (2, 5), (5, 5.7), (8, 4.6), (9.5, 3.2)], 3.0, 5), ([(0, 2.8), (3, 4.3), (7, 4.4), (10, 2.8), (12, 2.2)], 2.2, 5), ([(0, 4), (3, 6), (6, 6.1), (8, 5.2)], 4.4, 4.4)][kind % 3]
    clay = m.material(CLAY, lambda q: np.where(q["side"] & (np.abs(q["z"] - belt) < 1.0), np.where((np.arctan2(q["y"] - cy, q["x"]) * 6 + 60) % 2 < 1, 1.0, -0.9), 0), moss=moss, contrast=2.8, lift=-0.1)
    top = p[-1][0]
    m.solid(turned(0, cy, p), clay, top)
    hole = m.material([hexc("#2c1218")] * 7, plain)
    m.solid(drum(0, cy, top - 1, top + 1.2, mouth), hole, top + 0.6)
    lip = m.material(CLAY, plain, lift=0.2, contrast=2.6)
    m.solid(cut(drum(0, cy, top - 0.5, top + 1.5, mouth + 1.3), drum(0, cy, top - 1, top + 3, mouth)), lip, top + 1.5, step=0.25)
    m.fill(-4, 5, -8, -2, 0, 8)
    return m.paint(MOSS)[0]


def pedestal(m, stone, cy, wx, wy, high, seed=0, moss=0.0, drop=0.7):
    a = m.material(stone, mixed(framed(0, cy, wx - 3, wy - 3, 2, drop, seed), ashlar(high + 6, 90, seed, wear=0)), moss=moss, seed=seed)
    m.solid(box(0, cy, 0, 3, wx, wy), a, 3)
    m.solid(box(0, cy, 3, high, wx - 3, wy - 3), a, high)
    plate = m.material(stone, lambda q: np.where((np.floor(q["x"] + 40) % 4 < 2) & (np.abs(q["z"] - high / 2 - 1) < 1), -0.9, 0.0))
    m.solid(box(0, cy + (wy - 3) / 2 + 0.4, 4, high - 1.4, wx * 0.5, 1.2), plate, high - 1)
    return a


def dome(x, y, rx, ry, base=3.9, across=1.25, down=1.5):
    """The tone of a rounded mass seen from above: brightest up and to the left, darker down and to the right."""
    a, b = x / rx, y / ry
    d = a * a + b * b
    return base - across * a - down * b * (0.75 + 0.25 * abs(b)) - 0.5 * max(0, d - 0.72) * 3


def carved(s, w, rows, stone, x0, y0, mirror=False):
    for j, row in enumerate(rows):
        for i, ch in enumerate(row):
            if ch != ".": s.put(x0 + i, y0 + j, stone[int(ch)])


def watcher(stone=OLD, moss=0.16, seed=2, broken=False):
    """
    A hooded watcher asleep over his sword, two tiles by two. He has the proportions of the game's own figure, half of him hood, and is seen
    as it is: the crown of the hood and the shoulders from above, the face low in it.
    """
    m = Model(56, 92, 28, 80)
    cy = -11 / 0.8
    pedestal(m, stone, cy, 30, 26, 9, seed, moss, drop=2.3)
    m.fill(-14, 15, -21, -1, 0, 8); m.fill(-9, 10, -17, -6, 8, 34)
    s, _ = m.paint(MOSS)
    foot = -16                                                          # the row his hem stands on, on the top of the block
    put = lambda x, y, t: s.put(x, foot + y, stone[max(0, min(6, int(round(t))))])
    for x in range(-11, 12):                                            # his shade on the block
        for y in range(-4, 4):
            if ((x - 1) / 11.5) ** 2 + (y / 3.6) ** 2 < 1: put(x, y, 0.8)
    for y in range(-16, 2):                                             # the cloak, falling in broad folds
        half = 8.0 + (y + 16) * 0.13
        for x in range(-10, 11):
            if abs(x) > half or y > 1.6 * np.sqrt(max(0, 1 - (x / 10.2) ** 2)): continue
            fold = {-9: 6, -8: 6, -7: 5, -6: 3, -5: 5, -4: 6, -3: 5, -2: 3, -1: 2, 0: 2, 1: 2, 2: 4, 3: 5, 4: 4, 5: 2, 6: 4, 7: 4, 8: 3, 9: 2}.get(x, 3)
            put(x, y, fold - (1 if y > 0.6 * np.sqrt(max(0, 1 - (x / 10.2) ** 2)) else 0))
    for y in range(-21, -10):                                           # the shoulders, seen from above
        for x in range(-12, 13):
            q = (x / 11.6) ** 2 + ((y + 15.6) / 5.2) ** 2
            if q < 1: put(x, y, dome(x, y + 15.6, 11.6, 5.2, 4.9, 1.1, 1.3) if q < 0.84 or y < -15 else 1.6)
    for side in (-1, 1):                                                # sleeves, meeting at the hilt
        for k in range(8):
            x, y = side * (8 - k), -13 + k * 5 // 8
            for q, t in enumerate([6, 5, 3, 1] if side < 0 else [5, 4, 2, 1]): put(x, y + q, t)
    for y in range(-5, 2): put(-2, y, 1); put(-1, y, 6); put(0, y, 5); put(1, y, 3); put(2, y, 1)     # the sword, point down
    for x in range(-5, 6): put(x, -7, 6 if x < 3 else 5); put(x, -6, 2 if abs(x) > 1 else 5)
    for (x, y, t) in [(-3, -7, 5), (-2, -7, 6), (-1, -7, 5), (0, -7, 3), (1, -7, 6), (2, -7, 5), (3, -7, 4), (-3, -6, 4), (-2, -6, 5), (-1, -6, 4), (0, -6, 2), (1, -6, 5), (2, -6, 4), (3, -6, 3), (-2, -5, 3), (-1, -5, 2), (1, -5, 3), (2, -5, 2), (0, -5, 2), (-1, -9, 6), (0, -9, 5), (-1, -8, 5), (0, -8, 3)]: put(x, y - 3, t)
    if broken:
        for y in range(-20, -14):
            for x in range(-5, 6):
                q = (x / 5.2) ** 2 + ((y + 17) / 2.7) ** 2
                if q < 1: put(x, y, 6 if q > 0.62 and (x < 1 or y < -18) else 2 if q > 0.62 else 4 if h(x // 2, y // 2, seed) > 0.5 else 3)
        climb(s, moss, seed + 1)
        return s
    HX, HY, RX, RY = 0.0, -25.5, 9.8, 10.4
    for y in range(-40, -13):                                           # the hood: a round crown drawn to a soft point behind
        for x in range(-11, 12):
            r = RY if y > HY else RY + 1.6
            q = (abs(x) / RX) ** 2.2 + (abs(y - HY) / r) ** 2.1
            if q > 1: continue
            t = dome(x, y - HY, RX, r, 4.35, 1.35, 1.0)
            if q > 0.86: t = 5.2 if x < 0 and y < HY + 3 else 2.2 if x > 3 or y > HY + 6 else 4
            put(x, y, t)
    FX, FY, fx, fy = 0.0, -21.0, 6.0, 5.8
    for y in range(-30, -12):                                            # his face, in the shade of the hood
        for x in range(-9, 10):
            q = (x / fx) ** 2 + ((y - FY) / fy) ** 2
            if q > 1.62: continue
            if q > 1: put(x, y, 6 if x < 2 and y < FY + 2 else 5 if x < 4 else 3); continue        # the rolled edge of the hood
            t = 4.0 - 0.6 * x / fx
            if y < FY - 2.6: t = 1                                       # the hood's shade across his brow
            elif y < FY - 1.6: t = 2
            put(x, y, t)
    for side in (-1, 1):
        for i, dy in ((-1, 0), (0, 1), (1, 0)): put(side * 3 + i, -21 + dy, 1)
        put(side * 3, -19, 5 if side < 0 else 4)
    for y in (-21, -20, -19): put(0, y, 6)
    put(1, -19, 2)
    for x in (-1, 0, 1): put(x, -17, 1)
    climb(s, moss, seed + 1)
    return s


def great_head(stone=OLD, moss=0.40, seed=4, tilt=-0.24):
    """
    The head of a far greater watcher, broken off at the neck and half sunk in the turf, leaning: three tiles by three. The hood is drawn to a point and
    falls in folds from the face; pieces have gone out of its rim. One can walk behind it.
    """
    s = Sheet(92, 92, 46, 76)
    c, w = np.cos(tilt), np.sin(tilt)
    X0, Y0 = 1.0, -26.0
    bites = [(-24, -9, 5.0), (21, -20, 6.0), (25, 9, 5.5), (12, -31, 4.0)]       # where pieces have gone, across it and down it
    tones = {}
    for y in range(-70, 6):
        for x in range(-34, 36):
            a, b = (x - X0) * c + (y - Y0) * w, -(x - X0) * w + (y - Y0) * c        # along the head: a across it, b down it
            if b < 0:                                                   # up to its point, which leans back to the right
                k = -b / 37.0
                if k > 1: continue
                half, mid = 21.5 * (1 - k ** 2.1) ** 0.62, 5.0 * k * k
            else: half, mid = 21.5 + 3.6 * min(1, b / 20) ** 1.4, 0.0                # and broader where it lay on the shoulders
            a2 = a - mid
            if abs(a2) > half or b > 40: continue
            if y > -1.0 + 2.6 * np.cos(x * 0.085): continue
            near = min(np.hypot((a - p) * 1.0, (b - q)) - r - (noise(x + 70, y + 70, 3, seed) - 0.5) * 3 for (p, q, r) in bites)
            if near < 0: continue
            u, v = a2 / max(6, half), b / 30
            t = 4.5 - 1.5 * u - 0.9 * u * u * (1 if u > 0 else 0.2) - 0.7 * v
            f = (a / 13.2) ** 2 + ((b - 8.6) / 13.8) ** 2
            around = np.arctan2(b - 6, a) / np.pi * 180                    # folds of the hood, falling from its point round the face
            fold = np.sin((abs(around + 90) * 0.115 + np.sqrt(max(0, f)) * 0.9) * 2.1)
            if f > 1.36: t += 0.85 * (1 if fold > 0.55 else -1.2 if fold < -0.72 else 0)
            if near < 1.6: t = 5.4 if x < 0 or b < -12 else 2.0                       # the broken edge, its rough heart lit
            if f < 1:                                                    # the face
                t = 3.8 - 1.0 * a / 13.2 - 0.3 * (b - 8) / 13
                if b < -1.4: t = 0.8
                elif b < 0.8: t = 1.7
                e = abs(abs(a) - 6.4) / 4.6                              # shut eyes, under a heavy brow
                ey = 7.2 + 1.8 * (1 - e * e)
                if e < 1 and abs(b - ey) < 0.8: t = 0.6
                elif e < 1 and ey < b < ey + 2.0: t += 1.1
                elif e < 1 and ey - 3.6 < b < ey - 0.8: t += 0.7
                if abs(a) < 2.1 and 2.6 < b < 13.8: t = 5.7 if a < 0.3 else 1.9         # the nose
                if abs(a) < 3.2 and 12.6 < b < 14.5: t = 5 if a < -1 else 3 if b < 13.6 else 1.0
                if abs(a) < 4.8 and abs(b - 17.6 - 0.012 * a * a) < 0.75: t = 0.7        # the mouth
                elif abs(a) < 3.6 and 18.2 < b < 20: t += 0.9
                if abs(a) > 11.0: t -= 0.7
                if abs(abs(a) - 9.6 + (b - 12) * 0.2) < 0.6 and 10.5 < b < 17: t = 1.6      # a line cut down each cheek
            elif f < 1.36:                                               # the rolled edge of the hood
                t = 6 if a < 3 and b < 11 else 4.8 if a < 6 else 3.0
                if f > 1.27: t = 1.6 if a > -4 and b > -4 else t - 1.2
            crack = abs(a - 9.0 - (b + 34) * 0.16 + 3.4 * (noise(b + 60, 5, 5, seed) - 0.5)) < 0.7 and b < 1 or abs(a + 15 - (b - 4) * 0.35 + 2.4 * (noise(b + 60, 9, 4, seed) - 0.5)) < 0.6 and 2 < b < 26
            if crack: t = 0.5
            tones[x, y] = t
    for (x, y), t in tones.items():
        if (x + 1, y) not in tones: t -= 0.9
        if (x - 1, y) not in tones or (x, y - 1) not in tones: t += 0.6
        s.put(x, y, stone[max(0, min(6, int(round(t))))])
    for (x, y), t in tones.items():                                      # moss over the crown and in the folds, thinning toward the face
        a, b = (x - X0) * c + (y - Y0) * w, -(x - X0) * w + (y - Y0) * c
        f = (a / 13.2) ** 2 + ((b - 8.6) / 13.8) ** 2
        n = noise(x + 90, y + 90, 8, seed + 3) * 0.68 + noise(x + 90, y + 90, 3, seed + 4) * 0.32
        if n > 1 - moss * (1.25 if b < -8 else 0.95 if f > 1.3 else 0.36):
            k = 2 + (1 if t > 4.4 else 0) - (1 if t < 2.6 else 0) + (1 if h(x, y, 5) > 0.80 else 0)
            s.put(x, y, MOSS[max(0, min(4, k))])
    for (x, y, wd, dp, hi) in ((-33, -3, 8, 5, 4), (-27, 2, 5, 4, 3), (31, -10, 7, 5, 4)):           # pieces of it, lying where they fell
        for j in range(-dp - hi, 1):
            for i in range(wd):
                if (j in (-dp - hi, 0)) and i in (0, wd - 1): continue
                t = (5 if i < wd - 1 else 4) if j < -hi else 3 if i < wd - 2 else 2
                if j == -dp - hi or j < -hi and i == 0: t = 6
                if j == 0: t = 1
                s.put(x + i, y + j, stone[t])
    low = {}
    for (x, y) in tones: low[x] = max(low.get(x, -99), y)
    for x, y in low.items():                                             # turf grown up its sides
        n = 2 + int(h(x // 2, seed, 8) * 5)
        for k in range(n): s.put(x, y + 2 - k, MOSS[1 if k == 0 else 4 if k == n - 1 and h(x, 3, 9) > 0.4 else 2 if h(x, k, 9) > 0.35 else 3])
    s.fill(-19, 20, -34, -3, 0, 26)
    return s


# ------------------------------------------------------------------------------------------------------------ floors, tile by tile

def flags(img, tiles, stone=OLD, seed=1, worn=0.3, moss=0.0, fine=(), dark=0.84):
    """
    A floor of flagstones, a tile at a time: each tile is one flag, or two, or four, so any of them can be taken up or laid by itself. Where the floor ends
    it is bitten off unevenly, and a flag's near edge shows how thick it is. `tiles` maps a tile to how likely it is still whole; `fine` are carved.
    """
    H, W = img.shape[:2]
    tint = np.array([dark, dark, dark + 0.04])
    there = {t for t in tiles if h(t[0], t[1], seed, 1) < (tiles[t] if isinstance(tiles, dict) else 1)}
    solid = {}
    for (tx, ty) in there:
        n, s, w, e = ((tx, ty - 1) in there, (tx, ty + 1) in there, (tx - 1, ty) in there, (tx + 1, ty) in there)
        lot, bite = h(tx, ty, seed, 2), h(tx, ty, seed, 3)
        open_ = [c for c, a, b in (((0, 0), n, w), ((1, 0), n, e), ((0, 1), s, w), ((1, 1), s, e)) if not a and not b]
        corner = open_[int(h(tx, ty, seed, 5) * len(open_))] if open_ and bite < 0.75 else (int(h(tx, ty, seed, 6) * 2), int(h(tx, ty, seed, 7) * 2)) if bite < worn * 0.35 else None
        for y in range(TILE):
            for x in range(TILE):
                gx, gy = tx * TILE + x, ty * TILE + y
                ragged = lambda along, k: int(noise(along, k * 31, 3.4, seed + 9) * 3.6 - 0.9)
                if not n and y < ragged(gx, ty) or not s and 15 - y < ragged(gx, ty + 7) or not w and x < ragged(gy, tx + 3) or not e and 15 - x < ragged(gy, tx + 11): continue
                if corner:
                    cx, cy = (x if corner[0] == 0 else 15 - x), (y if corner[1] == 0 else 15 - y)
                    if cx + cy < 5 + h(tx, ty, seed, 8) * 5 + (noise(gx, gy, 3, seed) - 0.5) * 4: continue
                solid[gx, gy] = (tx, ty, lot)
    for (gx, gy), (tx, ty, lot) in solid.items():
        if not (0 <= gx < W and 0 <= gy < H): continue
        x, y = gx - tx * TILE, gy - ty * TILE
        # how the tile is parted
        if (tx, ty) in fine: parts = (0, 0, 16, 16)
        elif lot < 0.50: parts = (0, 0, 16, 16)
        elif lot < 0.68: parts = (0, 0, 16, 9) if y < 9 else (0, 9, 16, 7)
        elif lot < 0.84: parts = (0, 0, 9, 16) if x < 9 else (9, 0, 7, 16)
        else: parts = ((0 if x < 8 else 8), (0 if y < 8 else 8), 8, 8)
        i, j, pw, ph = x - parts[0], y - parts[1], parts[2], parts[3]
        k = h(tx * 4 + parts[0], ty * 4 + parts[1], seed, 4)
        t = 2 + (1 if k > 0.72 else 0) - (0.4 if k < 0.2 else 0)
        if i == pw - 1 or j == ph - 1: t = 1
        elif i == 0 or j == 0: t += 1
        elif (i, j) in ((1, 1), (pw - 2, 1), (1, ph - 2), (pw - 2, ph - 2)): t -= 0.6
        elif h(gx // 2, gy // 2, seed, 11) < 0.05: t -= 1
        if (tx, ty) in fine and 1 < x < 14 and 1 < y < 14:                  # carved: a ring, and four leaves in it
            a, b = x - 7.5, y - 7.5
            lo, hi_ = min(abs(a), abs(b)), max(abs(a), abs(b))
            leaf = hi_ < 5.4 and lo < 2.1 - abs(hi_ - 3.0) * 0.72           # four leaves standing out, in a sunk square
            edge = hi_ < 5.4 and lo < 3.1 - abs(hi_ - 3.0) * 0.72
            if hi_ > 5.4: t = 1 if (a > 0 and a == hi_) is (b > 0 and b == hi_) and a + b < 0 else 3.4 if a + b > 0 else 1
            elif leaf: t = 4.6 if a + b < 0 else 3.6
            elif edge and a + b > 0: t = 1
            else: t = 1.9
        elif k < worn and pw == 16 and ph == 16:
            c = 4 + k / worn * 7 + (y - 8) * (0.5 if lot < 0.25 else -0.45) + (1.4 if y > 8 else 0)
            if abs(x - c) < 0.6: t = 1
            elif abs(x - c - 1) < 0.5: t += 0.7
        if (gx + 1, gy) not in solid and x < 15: t = 1
        if (gx - 1, gy) not in solid or (gx, gy - 1) not in solid: t = 3.4
        c = stone[max(0, min(5, int(round(t))))] * tint
        if moss:
            m = noise(gx, gy, 8, seed + 20) * 0.7 + noise(gx, gy, 3, seed + 21) * 0.3
            seam = i == pw - 1 or j == ph - 1
            if m > 1 - moss * (1.35 if seam else 0.95): c = MOSS[(2 if h(gx, gy, 8) < 0.72 else 3) if m > 1.05 - moss else 1] * 0.94
        img[gy, gx] = c
    for (gx, gy) in solid:                                                  # how thick it is, seen along its near edge, and its shade on the earth
        for k, (c, by) in enumerate(((stone[1] * 0.8, None), (None, 0.70))):
            y = gy + 1 + k
            if (gx, gy + 1) in solid or (gx, y) in solid or not (0 <= y < H and 0 <= gx < W): break
            img[y, gx] = c if by is None else img[y, gx] * by
    return there


def medallion(img, cx, cy, r, stone=OLD, seed=3, glow=None):
    """A great round carving laid into the floor, true to the ground: its middle in tiles, r in pixels."""
    X, Y = int(cx * TILE), int(cy * TILE)
    for y in range(-r - 1, r + 2):
        for x in range(-r - 1, r + 2):
            a, b = x + 0.5, y + 0.5
            d = np.hypot(a, b) / r
            if d > 1: continue
            t = 2.4
            an = np.arctan2(b, a) / (2 * np.pi)
            def seg(n, off=0.0, w=1.1): return abs((an * n + off) % 1 - 0.5) > 0.5 - w * n / (2 * np.pi * max(3, d * r)) / 2
            if d > 0.94: t = 1 if d > 0.97 else 4
            elif d > 0.74: t = 1 if seg(20) else 3 + (0.6 if h(int((an * 20 + 40)), 3, seed) > 0.6 else 0)
            elif d > 0.70: t = 1
            elif d > 0.30:
                p = abs(((an * 8) % 1) - 0.5) * 2                             # eight petals
                q = (d - 0.30) / 0.40
                t = 4.2 if p < 0.86 * np.sin(q * np.pi) ** 0.7 and p > 0.12 else 1.4 if p <= 0.12 else 2
                if p >= 0.86 * np.sin(q * np.pi) ** 0.7 - 0.16 and p < 0.86 * np.sin(q * np.pi) ** 0.7: t = 3
            elif d > 0.25: t = 1
            else: t = 4 if d < 0.10 else 2.6 if not seg(6) else 1.2
            if a + b < 0 and t > 3: t += 0.4
            wear = noise(X + x, Y + y, 9, seed + 40)
            if wear > 0.80: t = 2 + (0.6 if h(x // 2, y // 2, seed) > 0.6 else 0)
            img[Y + y, X + x] = stone[max(0, min(6, int(round(t))))] * np.array([0.88, 0.88, 0.92])
