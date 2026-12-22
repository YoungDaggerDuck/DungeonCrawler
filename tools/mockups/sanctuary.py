# The temple of Mossdeep, fifth round (22 December 2026). The owner of the simple one: "This is great! I think we can add some more complexity though! And instead of
# reusing grass tiles have some broken tiles/moss etc. And then not just a square!", and: "Don't use stairs please - don't work with height like that".
#
# So everything lies flat on the game's ground, and depth comes from what stands on it alone. The plan (stages/sanctuary.layers) is a hall with an apse at its head and a
# wing to each side, a paved way up to its door, and trees and flowers round it that are the game's own (StageShots.StagesInLayers). Inside:
#
#   - slabs, a tile each or two or four together, whole where feet went and broken where the wall fell in, with moss along their joints (overgrowth.py);
#   - the lock, twenty-four carved slabs in a round, and the light in the floor that runs to it from the dish on the altar;
#   - the two lamp keepers the owner likes, on either side of the altar (glade.py);
#   - a basin in the west wing; the east wing open to the meadow where its wall came down, its stones lying as they fell;
#   - columns where the wings meet the hall, some of them broken, one fallen.
#
#   tools/check.sh --plain StageShots && python3 -I tools/mockups/look_sanctuary.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from glade import *  # noqa: E402,F403
from glade import Glade, lh  # noqa: E402
import masonry as M  # noqa: E402
from overgrowth import MOSS, cushions, painted, slab, sunk  # noqa: E402,F401

CX, CY = 20, 14                                                               # the middle tile of the lock
RING = [(CX + dx, CY + dy) for dx, dy in
        [(k, -4) for k in range(-2, 3)] + [(3, -3)] + [(4, k) for k in range(-2, 3)] + [(3, 3)] + [(k, 4) for k in range(2, -3, -1)] + [(-3, 3)] + [(-4, k) for k in range(2, -3, -1)] + [(-3, -3)]]
HOME = (CX * 16 + 8, CY * 16 + 22)                                            # where the boss sleeps: its foot, in pixels
BREACH = (31.5, 11.5)                                                         # where the wall came down
STREAM = [(CX, 8), (CX, 9)] + [(x, CY) for x in range(12, 16)] + [(x, CY) for x in range(25, 28)]
BASIN = (9, 13)                                                               # its north-west tile; it is three by three
SILLS = [(x, y) for x in (12, 28) for y in range(11, 17) if y != CY] + [(x, 22) for x in (19, 20, 21)]


def whole(kind=WALL):
    """The face of a built wall as long as the stage: any wall's front is a piece of it."""
    strip = np.zeros((16, 64, 3), np.float32)
    for tx in range(4):
        s = lh.paint_wall(kind, {(q, 0) for q in range(-1, 6)}, tx, 0)
        for y in range(16):
            for x in range(16): strip[y, tx * 16 + x] = s.get(x, y)
    return strip


class Sanctuary(Glade):
    def __init__(self, name="sanctuary"):
        super().__init__(name)
        load = lambda f: np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", name, f + ".png")).convert("RGB")).astype(np.float32)[8:]
        self.earth, self.grass = load("earth"), load("grass")
        self.tw, self.th = len(self.map[0]), len(self.map)
        at = lambda letters: {(x, y) for y, row in enumerate(self.map) for x, c in enumerate(row) if c in letters}
        self.wall, self.ruin = at("wv"), at("v")
        self.floor = at("xv")
        self.inside = {t for t in self.floor if t[1] <= 22}
        self.own = np.abs(self.img - self.plain).sum(2) < 3

    def area(self, tiles):
        m = np.zeros((self.H, self.W), bool)
        for x, y in tiles: m[y * 16:y * 16 + 16, x * 16:x * 16 + 16] = True
        return m


# ------------------------------------------------------------------------------------------------------------ what time has done, a number to a tile

def hurt_at(p, x, y):
    """How broken the slab of a tile is."""
    d = np.hypot(x - BREACH[0], (y - BREACH[1]) * 1.1)
    n = float(field(np.array(x * 1.0), np.array(y * 1.0), 2.6, 21))
    a = 0.98 - d * 0.135 + (n - 0.5) * 0.5 if d < 7 else 0
    if (x, y) in p.ruin: return 0.9
    if (x, y) not in p.inside: return 0.12 + (y - 23) * 0.03 + (h(x, y, 3) - 0.4) * 0.34
    b = (n - 0.62) * 1.9 + (h(x, y, 4) - 0.5) * 0.35                                # here and there
    if (x, y) in RING or abs(x - CX) <= 1 and y < 11: return min(max(a, b), 0.26)
    if np.hypot(x - CX, y - CY) < 4: b -= 0.22
    return max(a, b, 0)


def grown_at(p, x, y):
    """How far moss has grown on it: most in corners, along walls and round the basin; least where the light in the floor runs."""
    walls = sum((x + dx, y + dy) in p.wall for dx in (-1, 0, 1) for dy in (-1, 0, 1))
    n = float(field(np.array(x * 1.0), np.array(y * 1.0), 3.4, 33))
    g = 0.10 + walls * 0.10 + (n - 0.5) * 0.95
    g += 0.34 * np.clip(1 - np.hypot(x - 10, y - 13.5) / 5, 0, 1)
    g += 0.22 * np.clip(1 - np.hypot(x - BREACH[0], y - BREACH[1]) / 6, 0, 1)
    d = np.hypot(x - CX, y - CY)
    g -= 0.42 * np.clip(1 - (d - 3.4) / 2.6, 0, 1)
    if abs(x - CX) <= 1 and y > 17: g -= 0.25
    return float(np.clip(g, 0, 1))


def smooth(p, fn, default=0.0):
    """A number to a tile, as a field over every pixel."""
    a = np.full((p.th, p.tw), default, np.float32)
    for (x, y) in p.floor: a[y, x] = fn(p, x, y)
    known = np.zeros_like(a)
    for (x, y) in p.floor: known[y, x] = 1
    w = cv2.GaussianBlur(known, (3, 3), 0.8)
    a = np.where(known > 0, a, cv2.GaussianBlur(a * known, (3, 3), 0.8) / np.maximum(w, 1e-3))
    return cv2.resize(a, (p.tw * 16, p.th * 16), interpolation=cv2.INTER_LINEAR)[:p.H, :p.W]


# ------------------------------------------------------------------------------------------------------------ the floor

def lay(p):
    """Every slab of the floor, what is missing of it, the signs of the lock, the shade of the walls. Gives the signs' own pixels."""
    T, gone = np.zeros((p.H, p.W), np.float32), np.zeros((p.H, p.W), bool)
    rose = {(x, y) for (x, y) in p.inside if abs(x - CX) <= 3 and abs(y - CY) <= 3}
    pool = {(BASIN[0] + i, BASIN[1] + j) for i in range(3) for j in range(3)}
    single = set(RING) | set(STREAM) | set(SILLS) | rose | pool | (p.floor - p.inside) | p.ruin
    taken, joints = set(), np.zeros((p.H, p.W), bool)
    for (x, y) in sorted(p.floor, key=lambda t: (t[1], t[0])):
        if (x, y) in taken: continue
        free = lambda *q: all(t in p.inside and t not in taken and t not in single for t in q)
        n, w, high = h(x, y, 31), 1, 1
        if n < 0.10 and free((x, y), (x + 1, y), (x, y + 1), (x + 1, y + 1)): w, high = 2, 2
        elif n < 0.27 and free((x, y), (x + 1, y)): w = 2
        elif n < 0.40 and free((x, y), (x, y + 1)): high = 2
        for j in range(high):
            for i in range(w): taken.add((x + i, y + j))
        hurt = max(hurt_at(p, x + i, y + j) for i in range(w) for j in range(high)) * (1.0 if w * high == 1 else 0.9)
        seed = x * 131 + y * 1013
        q = (slice(y * 16, (y + high) * 16), slice(x * 16, (x + w) * 16))
        if w * high == 1 and 0.40 <= n < 0.46 and (x, y) not in single and hurt < 0.36:
            for j in (0, 1):
                for i in (0, 1):
                    r = (slice(y * 16 + j * 8, y * 16 + j * 8 + 8), slice(x * 16 + i * 8, x * 16 + i * 8 + 8))
                    T[r], gone[r] = slab(8, 8, 0, seed + i + j * 2)
        else: T[q], gone[q] = slab(w * 16, high * 16, hurt, seed)
    medallion(p, T, gone)
    for (x, y) in STREAM: channel(p, T, gone, x, y)
    for (x, y) in SILLS:                                                      # where one room ends and the next begins: a sill between two lines
        if hurt_at(p, x, y) > 0.55: continue
        q = T[y * 16:y * 16 + 16, x * 16:x * 16 + 16]; gone[y * 16:y * 16 + 16, x * 16:x * 16 + 16] = False
        q = q if x in (12, 28) else q.T
        q[:, :] = 4.3; q[:, 0] = 5.2; q[:, 2] = 2.2; q[:, 3] = 5.0; q[:, 11] = 2.4; q[:, 12] = 5.0; q[:, 14] = 2.8; q[:, 15] = 1.5
        q[15, :] = 1.6; q[0, 1:14] += 0.6
    signs = []
    for k, (tx, ty) in enumerate(RING):
        where = []
        for y in range(16):
            for x in range(16):
                d = min(x, y, 14 - x, 14 - y)
                t = {0: 5.0 if y == 0 or x == 0 else 2.6, 1: 4.2, 2: 1.4 if (y == 2 or x == 2) else 4.6}.get(d, 2.8) if x < 15 and y < 15 else 1.3
                if d >= 3:
                    if sign(k, x - 7, y - 7): t = 0.6; where.append((ty * 16 + y, tx * 16 + x))
                    elif sign(k, x - 8, y - 8): t = 4.4
                T[ty * 16 + y, tx * 16 + x] = t
        signs.append(tuple(np.array(where).T)); gone[ty * 16:ty * 16 + 16, tx * 16:tx * 16 + 16] = False
    stone = p.area(p.floor) & (p.own | p.area(p.inside - p.ruin))
    # grass laps over the floor only where the floor meets grass out of doors
    img = p.img
    rgb = np.asarray(FLOOR, np.float32)[np.clip(np.round(T), 0, 7).astype(int)]
    m = stone & ~gone
    img[m] = rgb[m]
    hole = stone & gone
    under = np.where(p.area(p.inside)[..., None], p.earth, p.grass)
    sunk(img, hole, under, FLOOR, stone)
    p.stone |= stone
    p.gone = hole
    return signs


def medallion(p, T, gone):
    """The round in the middle of the lock, seven tiles across: a star of eight points in a ring, each point with a lit half and a dark one. The slabs' joints run through it."""
    X, Y = p.xx - (CX * 16 + 7.5), p.yy - (CY * 16 + 7.5)
    r, a = np.hypot(X, Y), np.arctan2(Y, X)
    m = (r < 56) & p.area(p.inside)
    t = np.full(T.shape, 3.4, np.float32)
    t[(specks(p.xx, p.yy, 13) > 0.978)] -= 1.0
    for tip, base, wide, turn in ((31.5, 11.0, 6.4, 0.5), (42.0, 12.0, 8.2, 0.0)):                             # the short points, and the long ones over them
        for k in range(4):
            q = (k + turn) * np.pi / 2
            along, across = X * np.cos(q) + Y * np.sin(q), -X * np.sin(q) + Y * np.cos(q)
            half = np.where(along < base, along / base, (tip - along) / (tip - base)) * wide
            on = (along > 0) & (np.abs(across) < half)
            rim_ = (along > 0) & (np.abs(across) < half + 1.1) & (along < tip + 1) & ~on
            t[rim_] = 1.7
            for side in (-1, 1):                                               # which half looks to the upper left
                nx, ny = -np.sin(q) * side, np.cos(q) * side
                t[on & (across * side >= 0)] = 5.2 if nx * -0.6 + ny * -0.8 > 0 else 2.5
    t[r < 8.4] = 1.7; t[r < 7.4] = 4.8; t[r < 4.6] = 2.0; t[r < 3.4] = 4.4
    band = (r >= 44) & (r < 51)
    t[band] = 2.8
    q = np.abs(((a / (np.pi / 12) + 0.5) % 1) - 0.5) * (np.pi / 12) * r
    t[band & (q + np.abs(r - 47.6) * 0.9 < 2.7)] = 4.9
    t[(r >= 42.8) & (r < 44)] = 5.3; t[(r >= 41.8) & (r < 42.8)] = 1.7
    t[(r >= 51) & (r < 52)] = 1.7; t[(r >= 52) & (r < 55)] = 4.9; t[(r >= 52) & (r < 53) & (X + Y < 0)] = 5.8; t[(r >= 55)] = 1.6
    joint = (p.xx % 16 == 15) | (p.yy % 16 == 15)
    t[joint] -= 1.1; t[((p.xx % 16 == 0) | (p.yy % 16 == 0)) & ~joint] += 0.4
    for (x0, y0, x1, y1, n) in ((-50, 18, -8, 36, 3), (20, -48, 34, -6, 5)):                                    # two cracks through it
        for k in np.linspace(0, 1, 90):
            cx = x0 + (x1 - x0) * k + (field(np.array(k * 40.0), np.array(n * 9.0), 7, n) - 0.5) * 11; cy = y0 + (y1 - y0) * k + (field(np.array(k * 40.0), np.array(n * 5.0), 6, n + 1) - 0.5) * 9
            i, j = int(round(cx + CX * 16 + 7.5)), int(round(cy + CY * 16 + 7.5))
            t[j, i] = 1.2; t[j + 1, i] = np.maximum(t[j + 1, i], 4.0)
    T[m] = t[m]; gone[m] = False


def channel(p, T, gone, x, y):
    """A groove in a slab for the light to run in, down or across: its near edge pale, its far side in the shade."""
    T[y * 16:y * 16 + 16, x * 16:x * 16 + 16], gone[y * 16:y * 16 + 16, x * 16:x * 16 + 16] = slab(16, 16, 0, x * 7 + y)
    q = T[y * 16:y * 16 + 16, x * 16:x * 16 + 16]
    lines = ((3, 2.4), (4, 5.2), (5, 0.6), (6, 0.8), (7, 0.8), (8, 0.8), (9, 0.8), (10, 5.8), (11, 4.4))
    for k, t in lines:
        if (x, y) in STREAM[:2]: q[:, k] = t
        else: q[k, :] = t


def streams(p):
    """The pixels of the floor where light runs, and how far along its way each lies."""
    m, along = np.zeros((p.H, p.W), bool), np.zeros((p.H, p.W), np.float32)
    for (x, y) in STREAM:
        if (x, y) in STREAM[:2]:
            q = (slice(y * 16, y * 16 + 16), slice(x * 16 + 6, x * 16 + 10)); along[q] = p.yy[q] - 128
        else:
            q = (slice(y * 16 + 6, y * 16 + 10), slice(x * 16, x * 16 + 16)); along[q] = 32 + np.abs(p.xx[q] - CX * 16 - 8)
        m[q] = True
    return m, along


WATER = ramp("#0d3346", "#124a5a", "#186674", "#268b8c", "#52bda8", "#b4efd8", "#f2fff4")


def basin(p, t=0.0, lit=1.0):
    """A square pool let into the floor of the west wing: a pale kerb, its far side seen going down, and a sign on its bottom through the water."""
    x0, y0 = BASIN[0] * 16, BASIN[1] * 16
    q = (slice(y0, y0 + 48), slice(x0, x0 + 48))
    v, u = np.mgrid[0:48, 0:48].astype(np.float32)
    d = np.minimum(np.minimum(u, v), np.minimum(47 - u, 47 - v))
    img = np.zeros((48, 48, 3), np.float32)
    k = 4.6 + 0.4 * (specks(u // 12, v // 12, 5) - 0.5)
    k = np.where((d == 0), np.where((u == 0) | (v == 0), 6.4, 2.2), np.where(d == 4, np.where((u >= 43) | (v >= 43), 6.2, 3.4), k))
    side = np.minimum(u, 47 - u) < np.minimum(v, 47 - v)
    k = np.where((d > 0) & (d < 5) & (((np.where(side, v, u) + 5) % 12) == 0), 2.4, k)
    img[:] = np.asarray(LAV, np.float32)[np.clip(np.round(k), 0, 7).astype(int)]
    w = d >= 5
    X, Y = u - 23.5, v - 25.0
    web = np.abs(field(u + t * 5, v + np.sin(t) * 2, 8.5, 81) - 0.5 + (field(u, v - t * 4, 6.0, 82) - 0.5) * 0.7)
    tone = 1.9 + 0.8 * np.clip(1 - np.hypot(X, Y) / 20, 0, 1) + 1.0 * (web < 0.030)
    leaf = (np.abs(X) / 7.0) ** 1.3 + (np.abs(Y) / 11.0) ** 1.6
    tone += np.where(((leaf > 0.70) & (leaf < 1.10)) | ((np.abs(X) < 1.0) & (np.abs(Y) < 9)), 1.0 * lit, 0)
    tone = np.where(v < 14, tone - 0.8 * np.clip((14 - v) / 6, 0, 1), tone)
    tone = np.where(specks(u, v + int(t * 3), 83) > 0.988, 5.2, tone)
    img[w] = np.asarray(WATER, np.float32)[np.clip(np.round(tone), 0, 6).astype(int)][w]
    wall = w & (v < 10)                                                       # the far side of it, under the kerb: a course of stone, then the water's edge
    joint = ((u + 3) % 11 == 0) | (v == 9)
    img[wall] = np.asarray(LAV, np.float32)[np.where(v == 5, 0, np.where(joint, 0, np.where(v < 7, 1, 2)))][wall]
    img[w & (v == 10)] = WATER[4]
    img[w & (u < 7) & (v > 10)] *= 0.62
    img[w & (v == 42)] = np.array(WATER[3]); img[w & (u == 42) & (v > 10)] = np.array(WATER[3])
    p.img[q] = img
    p.water = np.zeros((p.H, p.W), bool); p.water[y0 + 5:y0 + 43, x0 + 5:x0 + 43] = True


def lights(p, levels, stream=1.0, t=0.0):
    """Light in the floor: `levels` how bright each sign of the lock is, `stream` how bright what runs to them. For `frame`'s `paint`."""
    lit_ = signs_lit(p, levels)

    def paint(img, glow):
        m, along = p.streams
        if stream > 0.04:
            v = 1.9 + 1.5 * (np.sin((along - t * 22) * 0.42) > 0.55) + 0.9 * (np.sin((along - t * 22) * 0.42 + 0.9) > 0.8) + (specks(p.xx, p.yy + int(t * 8), 51) > 0.93)
            m2 = m & ~p.mossed
            c = np.asarray(GLOW, np.float32)[np.clip(np.round(v), 0, 5).astype(int)]
            f = (stream * np.clip((27.9 * 16 - p.xx) / 22, 0, 1))[..., None]                                    # where the floor broke it runs dry
            img[m2] = (c * f + img * (1 - f))[m2]
            glow |= m2
        lit_(img, glow)
    return paint


def shade_of_walls(p, height):
    """The walls' shadow on the floor and the ground, each from how high it stands there (ObjectArt.Cast's rule), and the dark where floor and wall meet."""
    sh = np.zeros((p.H, p.W), bool)
    for z in range(1, 17): sh |= shifted(height >= z, int(round(z * 0.6)), int(round(z * 0.32)))
    on = height > 0
    m = sh & ~on
    built = p.area(p.wall)
    for tone, q in ((SHADE_PLUM, m & p.stone), (SHADE_GREEN, m & ~p.stone & p.beyond)): p.img[q] = p.img[q] * 0.58 + tone * 0.42
    near = np.zeros((p.H, p.W), np.float32)
    for d, a in ((1, 0.30), (2, 0.22), (3, 0.15), (4, 0.10), (5, 0.06)):
        near = np.maximum(near, (shifted(built, 0, d) | shifted(built, d, 0)) * a)
        if d < 4: near = np.maximum(near, shifted(built, -d, 0) * a * 0.7)
    q = p.stone & ~built
    p.img[q] = p.img[q] * (1 - near[q][:, None]) + SHADE_PLUM * near[q][:, None]


def moss_floor(p, amount):
    """Moss over the floor: `amount` a field over the pixels. Its own thin shade lies under it."""
    X, Y = p.xx, p.yy
    jx, jy = np.minimum((X + 1) % 16, 16 - (X + 1) % 16), np.minimum((Y + 1) % 16, 16 - (Y + 1) % 16)
    joint = np.clip(1 - np.minimum(jx, jy) / 3.5, 0, 1)
    A = amount * 1.1 - 0.30 + joint * 0.26 * np.clip(amount * 6, 0, 1) + (field(X, Y, 13, 2) - 0.5) * 0.75 * np.clip(amount * 2.4, 0, 1) + p.gone * 0.14 * (amount > 0.1)
    A = np.where(p.mossy, A, 0)
    on, tone = cushions(A, X, Y, 5, snap=16, bare=p.gone)
    on &= p.mossy
    return on, tone


def lay_moss(img, on, tone):
    sh = shifted(on, 0, 1) & ~on; img[sh] *= 0.66
    sh2 = shifted(on, 1, 0) & ~on & ~sh; img[sh2] *= 0.82
    img[on] = painted(tone)[on]


# ------------------------------------------------------------------------------------------------------------ the walls

def walls_up(p):
    """Every wall, a tile at a time, moss on its top and down its front; where one has fallen, what is left of it."""
    strip = whole()
    broken = {(x, y): ruins(x, y) for (x, y) in p.ruin}
    height = np.zeros((p.H + 32, p.W), np.int16)
    for (x, y) in p.wall:
        a = broken.get((x, y), 16)
        north = (x, y - 1) in p.wall
        block_ = np.zeros((16, 16), np.int16); block_[0 if north else 8:, :] = 16
        height[y * 16:y * 16 + 16, x * 16:x * 16 + 16] = np.minimum(block_, a)
    height = height[:p.H]
    p.height = height
    for (x, y) in sorted(p.wall, key=lambda t: (t[1], t[0])):
        s = lh.paint_wall(WALL, p.wall, x, y)
        if (x, y) in broken:
            s = M.fallen(height, x, y, strip, s, across=x < 33 or y == 10)
            yy, xx = np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]]
            X, Y = xx - s.ox + x * 16, yy - s.oy + y * 16
            on, tone = cushions(np.where(s.top, field(X, Y, 13, 63) * 1.5 - 0.42, 0), X, Y, 19, cell=4.4)
            on &= s.top; s.rgb[on] = painted(tone)[on]
            sh = shifted(on, 0, 1) & s.on & ~on; s.rgb[sh] *= 0.62
        else: grow_on(p, s, x, y)
        p.put(s, x, y, line=y * 16 + 16, shade=False, foot=(x * 16 + 8, min(p.H - 1, y * 16 + 22)))
    return height


def wet(p, X, Y):
    """How mossy the tops of the walls are."""
    return field(X, Y, 26, 61) * 1.25 - 0.34 + 0.30 * np.clip(1 - np.hypot(X / 16 - 9, Y / 16 - 12) / 7, 0, 1) + 0.18 * np.clip(1 - np.hypot(X / 16 - BREACH[0], Y / 16 - BREACH[1]) / 5, 0, 1)


def grow_on(p, s, tx, ty):
    """Moss on one tile of wall: a cushion of it on the top, and tongues of it down the front."""
    south = (tx, ty + 1) in p.wall
    H, W = s.on.shape
    yy, xx = np.mgrid[0:H, 0:W]
    X, Y = xx - s.ox + tx * 16, yy - s.oy + ty * 16
    row = yy - s.oy
    top, face = s.on & (row < (8 if south else 0)), s.on & (row >= 0) & (not south)
    A = np.where(top, wet(p, X, Y), 0)
    on, tone = cushions(A, X, Y, 17)
    on &= top
    if face.any():
        lip = on[s.oy - 1] | on[s.oy - 2]
        long = np.where(lip, 2.5 + 8.5 * np.clip(field(X[0], X[0] * 0 + ty * 16, 4.2, 71) * 1.5 - 0.35, 0, 1), 0)
        hang = face & (row < long[None, :])
        o2, t2 = cushions(np.where(hang, 0.62, 0), X, Y, 23, cell=4.2, dark=0.35)
        t2 = np.where(o2, t2, 2.2) - 1.3 * np.clip(row / 9, 0, 1)
        end = hang & ~shifted(hang, 0, -1)
        t2 = np.where(end, 1.0, t2)
        below = face & ~hang & (shifted(hang, 0, 1) | shifted(hang, 0, 2))
        s.rgb[below] *= 0.62
        s.rgb[hang] = painted(t2)[hang]
        # and up from the foot, where the floor is wet
        foot = np.array([grown_at(p, tx, ty + 1) if (tx, ty + 1) in p.inside else 0.0])
        if foot[0] > 0.3:
            up = 1 + 5.0 * np.clip(field(X[0], X[0] * 0 + 9, 5, 73) * 1.5 - 0.5 + (foot[0] - 0.4), 0, 1)
            m = face & (15 - row < up[None, :]) & (up[None, :] > 1.6)
            o3, t3 = cushions(np.where(m, 0.6, 0), X, Y, 29, cell=4.2, dark=0.5)
            s.rgb[m] = painted(np.where(o3, t3, 1.6))[m]
    s.rgb[on] = painted(tone)[on]


def ruins(tx, ty):
    """How high the walls still stand where they have come down: along the east wing's north side and its end, and at the left of the door."""
    if ty == 10: return M.heights(tx, ty, lambda X: np.interp(X, [474, 486, 510, 519], [18, 13, 6, -4]))
    if tx == 33: return M.heights(tx, ty, lambda Y: np.interp(Y, [160, 212, 222, 254], [-4, -4, 5, 17]), across=False)
    return M.heights(tx, ty, lambda X: np.interp(X, [262, 276, 302], [18, 13, 4]))


# ------------------------------------------------------------------------------------------------------------ the whole of it

STONES = [(31.2, 12.2, 12, 8, 5, 0.06, 1), (32.4, 11.6, 11, 8, 6, 0.19, 2), (33.6, 11.8, 12, 7, 5, 0.94, 3), (30.2, 11.9, 8, 6, 4, 0.12, 4), (34.6, 12.6, 9, 7, 5, 0.10, 5), (34.9, 11.2, 7, 5, 4, 0.30, 6), (33.0, 12.9, 9, 6, 4, 0.22, 7),
          (35.7, 13.3, 7, 5, 3, 0.05, 8), (29.4, 12.6, 6, 5, 3, 0.2, 9), (32.9, 10.6, 9, 6, 5, 0.07, 10), (34.4, 14.4, 6, 5, 3, 0.15, 11), (18.3, 23.6, 9, 6, 4, 0.08, 12), (17.2, 23.8, 7, 5, 3, 0.21, 13), (18.9, 24.4, 5, 4, 3, 0.4, 14),
          (27.2, 17.6, 8, 6, 4, 0.13, 15), (15.0, 19.6, 7, 5, 4, 0.1, 16)]               # where stones lie that fell: place, breadth, depth, height, how turned
CRUMBS = [(31.7, 13.1, 1), (33.4, 13.6, 2), (29.9, 13.2, 3), (35.4, 12.1, 4), (17.8, 24.3, 5), (26.0, 19.8, 6), (28.4, 17.6, 7), (15.8, 19.9, 8), (32.0, 10.9, 9)]
PILLARS = [((14.5, 10), (32, 0, 0)), ((26.5, 10), (32, 1, 1, 0.7)), ((12.5, 12), (32, 2, 2, 0.85)), ((12.5, 17), (12, 3, 3, 0.7, True, 0.5)), ((28.5, 12), (21, 0, 5, 0.7, True)), ((28.5, 17), (9, 1, 6, 0, True, -0.5)),
           ((16.5, 21), (32, 1, 8, 0.5)), ((24.5, 21), (25, 2, 9, 0.8, True, -0.6)), ((16.5, 31), (32, 0, 11)), ((24.5, 31), (13, 3, 12, 0.6, True))]


def sanctuary(near=1.0, lit=1.0, lamps=1.0):
    p = Sanctuary()
    p.beyond = ~p.area(p.floor) & ~p.area(p.wall)
    p.signs = lay(p)
    basin(p)
    p.streams = streams(p)
    height = walls_up(p)
    shade_of_walls(p, height)
    p.grown, p.mossy, p.clean = smooth(p, grown_at), p.stone & p.area(p.floor) & ~p.water, p.img.copy()
    on, tone = moss_floor(p, p.grown)
    p.mossed = on
    lay_moss(p.img, on, tone)
    (a, ag), (k, kg) = M.altar(lit), keeper(near)
    p.group((a, CX + 0.5, 8.0, ag), (k, CX - 3.0, 8.0, kg), (k, CX + 4.0, 8.0, kg))
    out = lambda s, y, n=0: M.rooted(s, n) if y > 23.2 else s                  # what stands in the meadow stands in its grass
    for (x, y), how in PILLARS: p.put(out(M.pillar(*how), y, int(x)), x, y)
    p.put(M.drum(30, 1), 26.3, 17.7); p.put(M.drum(20, 2, 0.7), 26.6, 19.4)
    for (x, y, w, d, z, turn, n) in STONES: p.put(out(M.chunk(w, d, z, turn, n, 0.6 if n % 4 == 1 else 0), 24 if x > 34 else y, n), x, y)
    for (x, y, n) in CRUMBS: p.put(M.chips(n), x, y)
    for (x, y, n, moss) in ((8.6, 12.1, 1, 0), (9.7, 11.8, 2, 0), (8.6, 13.2, 4, 0.8), (10.9, 12.0, 3, 0), (15.6, 8.9, 4, 0), (24.4, 9.0, 1, 0.7)): p.put(M.jar(n, moss=moss), x, y)
    p.put(M.jar(3, True), 13.7, 19.0)
    (l, lg) = M.post(lamps)
    for (x, y) in ((17.5, 26.4), (22.9, 26.4)): p.put(out(l, y, int(x)), x, y, glow=lg); p.lamp(x, y - 1.2, 3.4, (0.42, 1.02, 0.92), 0.5 * lamps)
    for x in (CX - 3.0, CX + 4.0): p.lamp(x, 8.4, 5.4, (0.42, 1.02, 0.92), 0.75)
    return p.ready()


if __name__ == "__main__":
    from kit import image
    from waking_stone import Pose, stone
    os.chdir(REPO)
    p = sanctuary()
    s, g = stone(Pose(rise=0, eyes="off", left=(-36, 5, 0), right=(36, 5, 0)))
    im = p.frame([(HOME[1], s, *HOME, g)] if len(sys.argv) < 3 else [], lamps=0.18, paint=lights(p, [0.0] * 24, 0.8))
    image(im, 3).save(sys.argv[1] if len(sys.argv) > 1 else "/home/claude/work/s.png")
