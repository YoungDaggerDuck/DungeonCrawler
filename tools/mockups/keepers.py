# The keepers' house (23 December 2026, milestone 20; second round, after the owner chose it: "improve art even more for those, make super nice and unique mechanics!"). A round hall and
# three rooms, and in each room one thing that behaves as it does in the world, and wakes when it is let:
#
#   the garden   daylight falls through a crack on a mirror. Turned, it sends the daylight round the room, and whatever it touches grows and opens; at last it lies on the mural.
#   the sun      the room is full of sand that came in where the wall fell. Under it a stone stops a grate: struck out, the sand runs away through it, and a sun lies in the floor.
#   the water    a court of water with an island. Its sluice struck open, the water runs down the hall's channel and sinks in the court, until there is a way to the island.
#
# From each room its own light runs to the hall, and wakes the stars of its colour in the floor. The floor is a map: every star is a place in this world, where it truly lies from here.
# Whoever steps on one turns the needle to it. (murals.wayfinder)
#
#   python3 -I tools/mockups/stage_maps.py keepers && tools/check.sh --plain StageShots && python3 -I tools/mockups/keepers.py out-folder [film]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
from wonderkit import SHADE_PLUM, WARM  # noqa: E402
import look_house as lh  # noqa: E402
import masonry as M  # noqa: E402
import murals as U  # noqa: E402
from brush import Canvas  # noqa: E402
from glade import FLOOR, LAV, WALL, block, keeper  # noqa: E402
from overgrowth import MOSS, cushions, painted, slab, sunk  # noqa: E402
from sanctuary import whole  # noqa: E402
from stonework import FIRE, bowl  # noqa: E402

CX, CY = 23, 18                                                                 # the hall's middle tile
HUB = (CX * 16 + 8, CY * 16 + 8)
POOL = {(x, y) for x in range(18, 29) for y in range(5, 10)} - {(18, 5), (28, 5), (18, 9), (28, 9)}
ISLE = {(x, y) for x in (22, 23, 24) for y in (6, 7, 8)}
CAUSE = {(23, 9)}
BEDS = {(x, y) for x in (6, 7) for y in range(15, 22)} | {(x, y) for x in range(8, 14) for y in (20, 21)} | {(13, 14), (12, 14), (13, 15)}
GLASS_AT = (9.0 * 16, 18.3 * 16)                                                 # the mirror's foot
SUN_AT = (37.4 * 16, 18.5 * 16)                                                  # the grate in the middle of the sun's floor
RUNS = {"leaf": [(x, CY) for x in range(11, 19)], "sun": [(x, CY) for x in range(34, 27, -1)], "root": [(CX, y) for y in range(10, 14)]}
TINT = {"leaf": U.JADE, "sun": U.GOLD, "root": U.NIGHT}
GLOWS = {"leaf": (0.50, 1.10, 0.55), "sun": (1.25, 0.86, 0.35), "root": (0.36, 0.70, 1.25)}
SANDS = U.GOLD


class House(Place):
    def __init__(self):
        super().__init__("keepers")
        self.wall, self.ruin, self.floor = self.at_("wv"), self.at_("v"), self.at_("xv")
        self.inside = {t for t in self.floor if t[1] <= 23}


def dist(x, y, pts): return min(np.hypot(x - a, y - b) for a, b in pts)


def hurt_at(p, x, y):
    n = float(field(np.array(x * 1.0), np.array(y * 1.0), 2.8, 41))
    if (x, y) in p.ruin: return 0.92
    if (x, y) not in p.inside: return 0.18 + (y - 23) * 0.05 + (h(x, y, 3) - 0.4) * 0.4
    a = 0.95 - dist(x, y, [(40, 21), (41, 19)]) * 0.17 + (n - 0.5) * 0.5
    a = max(a, 0.78 - dist(x, y, [(5.5, 13.5)]) * 0.17 + (n - 0.5) * 0.4, 0.70 - dist(x, y, [(19.6, 23.4)]) * 0.24)
    b = (n - 0.60) * 1.8 + (h(x, y, 4) - 0.5) * 0.4
    if y == CY and (x < 19 or x > 27): return min(max(a, b), 0.22)
    if 21 < x < 25: b -= 0.15
    return max(a, b, 0)


def grown_at(p, x, y):
    walls = sum((x + dx, y + dy) in p.wall for dx in (-1, 0, 1) for dy in (-1, 0, 1))
    n = float(field(np.array(x * 1.0), np.array(y * 1.0), 3.2, 55))
    g = 0.02 + walls * 0.07 + (n - 0.5) * 0.7
    g += 0.62 * np.clip(1 - np.hypot(x - 8.5, y - 17.5) / 6, 0, 1) + 0.34 * np.clip(1 - np.hypot(x - 23, y - 7.5) / 6.5, 0, 1)
    g -= 0.6 * np.clip(1 - np.hypot(x - 38, y - 18) / 7, 0, 1) + 0.5 * np.clip(1 - np.hypot(x - CX, y - CY) / 4.6, 0, 1)
    if y == CY or 22 <= x <= 24 and y > 9: g -= 0.3
    return float(np.clip(g, 0, 1))


def smooth(p, fn):
    a, known = np.zeros((p.th, p.tw), np.float32), np.zeros((p.th, p.tw), np.float32)
    for (x, y) in p.floor: a[y, x], known[y, x] = fn(p, x, y), 1
    w = cv2.GaussianBlur(known, (3, 3), 0.8)
    a = np.where(known > 0, a, cv2.GaussianBlur(a * known, (3, 3), 0.8) / np.maximum(w, 1e-3))
    return cv2.resize(a, (p.tw * 16, p.th * 16), interpolation=cv2.INTER_LINEAR)[:p.H, :p.W]


# ------------------------------------------------------------------------------------------------------------ the floor

def lay(p):
    T, gone = np.zeros((p.H, p.W), np.float32), np.zeros((p.H, p.W), bool)
    single = {t for r in RUNS.values() for t in r} | POOL | BEDS | p.ruin | (p.floor - p.inside)
    taken = set()
    for (x, y) in sorted(p.floor, key=lambda t: (t[1], t[0])):
        if (x, y) in taken: continue
        free = lambda *q: all(t in p.inside and t not in taken and t not in single for t in q)
        n, w, high = h(x, y, 61), 1, 1
        if n < 0.12 and free((x, y), (x + 1, y), (x, y + 1), (x + 1, y + 1)): w, high = 2, 2
        elif n < 0.30 and free((x, y), (x + 1, y)): w = 2
        elif n < 0.42 and free((x, y), (x, y + 1)): high = 2
        for j in range(high):
            for i in range(w): taken.add((x + i, y + j))
        hurt = max(hurt_at(p, x + i, y + j) for i in range(w) for j in range(high)) * (1.0 if w * high == 1 else 0.9)
        q = (slice(y * 16, (y + high) * 16), slice(x * 16, (x + w) * 16))
        T[q], gone[q] = slab(w * 16, high * 16, hurt, x * 131 + y * 1013)
    for name, run in RUNS.items():
        for (x, y) in run:
            q = (slice(y * 16, y * 16 + 16), slice(x * 16, x * 16 + 16))
            T[q], gone[q] = slab(16, 16, 0, x * 7 + y)
            s = T[q] if name != "root" else T[q].T
            for k, t in ((3, 2.4), (4, 5.2), (5, 0.6), (6, 0.8), (7, 0.8), (8, 0.8), (9, 0.8), (10, 5.8), (11, 4.4)): s[k, :] = t
    stone = p.area(p.floor) & (p.own | p.area(p.inside - p.ruin))
    rgb = tones(FLOOR, T)
    m = stone & ~gone
    p.img[m] = rgb[m]
    # a small colour here and there: a slab in twenty has a tessera of glaze let into it
    for (x, y) in p.inside:
        if h(x, y, 63) < 0.10 and (x, y) not in single and hurt_at(p, x, y) < 0.3:
            t = [U.JADE, U.GOLD, U.NIGHT, U.CORAL][int(h(x, y, 64) * 4)]
            for v in range(5, 11):
                for u in range(5, 11):
                    if abs(u - 7.5) + abs(v - 7.5) <= 3: p.img[y * 16 + v, x * 16 + u] = t[int(np.clip(3.2 - (u + v - 15) * 0.35, 1, 5))]
    hole = stone & gone
    sunk(p.img, hole, p.earth, FLOOR, stone)
    p.stone |= stone; p.gone = hole
    w, on, g = U.sunfloor(p.xx, p.yy, SUN_AT[0] - 0.5, SUN_AT[1] - 0.5)
    p.img[on] = w[on]; p.gone[on] = False; p.sunround = on
    w, on, g = U.wayfinder(p.xx, p.yy, HUB[0] - 0.5, HUB[1] - 0.5)
    p.round = on
    p.img[on] = w[on]
    p.gone[on] = False


def beds(p):
    """The garden's beds: the game's own grass, let into the floor inside a kerb."""
    m = p.area(BEDS)
    p.img[m] = p.grass[m]
    p.stone &= ~m; p.gone &= ~m; p.bed = m
    out = p.area(p.inside) & ~m
    for d, t in ((1, 6.2), (2, 5.2), (3, 4.4), (4, 1.6)):
        ring = np.zeros_like(m)
        for dx, dy in ((d, 0), (-d, 0), (0, d), (0, -d), (d, d), (-d, d), (d, -d), (-d, -d)): ring |= shifted(m, dx, dy)
        ring &= out & ~p.round
        joint = ((p.xx + p.yy) % 11 == 0)
        done = getattr(p, "kerb", np.zeros_like(m))
        q = ring & ~done
        p.img[q] = tones(LAV, np.where(joint, 2.4, t))[q]; p.kerb = done | ring
    shade = m & (shifted(~m, 0, 1) | shifted(~m, 1, 0)); p.img[shade] = p.img[shade] * 0.62
    shade = m & ~shade & (shifted(~m, 0, 2) | shifted(~m, 2, 0)); p.img[shade] = p.img[shade] * 0.8
    lip = out & p.kerb & (specks(p.xx, p.yy // 3, 5) > 0.72) & shifted(m, 0, -1); p.img[lip] = p.grass[lip]


SAND = ramp("#6b4a3a", "#8c6248", "#b58557", "#d5ab6d", "#e9c88b", "#f7e1b0")
SX, SY, SW, SH = 32 * 16, 14 * 16, 11 * 16, 9 * 16                               # the part of the stage that sand lies on
RUNS_FOR = 9.0                                                                    # how long it takes to run out, in seconds of the film
SFPS = 24


def drift(p):
    """
    The sand: how deep it lies over every pixel of the sun's room, for every moment of its running out. It is a real heap: a pixel gives to a lower one beside it whatever stands steeper
    than sand can, and what comes to the grate is gone.
    """
    X, Y = p.xx[SY:SY + SH, SX:SX + SW], p.yy[SY:SY + SH, SX:SX + SW]
    d = np.minimum(np.hypot(X / 16 - 41.5, (Y / 16 - 20.5) * 1.05), np.hypot(X / 16 - 41, Y / 16 - 16.5) + 0.8)
    n = field(X, Y, 26, 5) * 2.6 + field(X, Y, 9, 6) * 0.9
    depth = np.clip((8.9 - d + n - 1.8) * 5.0, 0, 15).astype(np.float32)
    inn = (p.area(p.floor) & ~p.round & ~p.area({(x, y) for x in range(28, 33) for y in range(13, 24)}))[SY:SY + SH, SX:SX + SW]
    depth *= inn
    hole = np.hypot(X - SUN_AT[0] + 0.5, Y - SUN_AT[1] + 0.5) < 7.2
    near = np.hypot(X - SUN_AT[0] + 0.5, Y - SUN_AT[1] + 0.5)
    p.sandy = inn
    p.heaps = np.zeros((int(RUNS_FOR * SFPS) + 1, SH, SW), np.float16)
    p.moves = np.zeros_like(p.heaps)
    half = lambda a_: cv2.resize(a_.astype(np.float32), (SW // 2, SH // 2), interpolation=cv2.INTER_AREA)
    H, q, drain = half(depth), (half(inn) > 0.5).astype(np.float32), half(hole) > 0.4                 # worked out a cell to two pixels
    H *= q
    grain = 1 + 0.35 * (half(field(X, Y, 14, 77)) - 0.5) * 2                                     # it does not lie equally steep everywhere
    for f in range(p.heaps.shape[0]):
        p.heaps[f] = cv2.resize(H, (SW, SH), interpolation=cv2.INTER_LINEAR) * inn
        before = H.copy()
        went = -6 + 60 * float(ease(f / (SFPS * 6.2)))                                        # the funnel: its foot goes out over the floor, its side as steep as sand stands
        H = np.minimum(H, 0.60 * grain * np.clip(half(near) - 6 - went, 0, None)) if f else H
        lie = 0.62 * float(np.clip(1.15 - f / (SFPS * 6.0), 0.015, 1)) * grain                       # it shakes itself flatter as it goes
        for _ in range(46):
            H[drain] = 0
            out = np.zeros_like(H)
            for ax, by in ((0, 1), (0, -1), (1, 1), (1, -1)):
                next_, there = np.roll(H, -by, ax), np.roll(q, -by, ax)
                give = np.clip(H - next_ - lie, 0, None) * 0.22 * q * there
                out -= give; out += np.roll(give, by, ax)
            H = H + out
        p.moves[f] = cv2.resize(np.abs(H - before), (SW, SH), interpolation=cv2.INTER_LINEAR)
    p.sand = np.zeros((p.H, p.W), bool); p.sand[SY:SY + SH, SX:SX + SW] = depth > 0.7
    # the stone that stops the grate, a round lid with a ring in it, its top just out of the sand
    p.lid = lid()


def lid():
    c = Canvas(26, 26, 13, 18)
    block_ = c.disc(0, -4, 8.5, 6.6) | (c.disc(0, 0, 8.5, 6.6))| ((np.abs(c.x) < 8.5) & (c.y > -4) & (c.y < 0))
    c.lay(block_, 1.6, LAV, 0); c.lay(c.disc(0, -5, 8.5, 6.6), 4.6 - 0.10 * (c.x + c.y), LAV, 0, edge=(3.0, 6.4))
    c.lay(c.disc(0, -5, 4.4, 3.4) & ~c.disc(0, -5.2, 2.8, 1.9), 2.2, U.GOLD, 0, edge=(1.6, 5.0))
    return c.done()[0]


def lay_sand(p, v, t0, t):
    """Puts the sand down in a frame: lit by how it slopes, its long waves where it lies still, grains running where it runs. `t0` is when the lid was struck out."""
    f = int(np.clip((t - t0) * SFPS, 0, len(p.heaps) - 1))
    H = p.heaps[f].astype(np.float32); M_ = p.moves[f].astype(np.float32)
    ys, xs = slice(SY, SY + SH), slice(SX, SX + SW)
    X, Y = p.xx[ys, xs], p.yy[ys, xs]
    m = H > 0.6
    soft = cv2.GaussianBlur(H, (0, 0), 1.6)
    gx, gy = cv2.Sobel(soft, cv2.CV_32F, 1, 0, ksize=3) / 8, cv2.Sobel(soft, cv2.CV_32F, 0, 1, ksize=3) / 8
    L = np.clip((gx * 0.6 + gy * 0.8) * 4.6, -2.2, 2.0)                                 # what rises to the south-east faces the light
    wave = np.sin((X * 0.35 + Y * 0.9 + 9 * field(X, Y, 30, 8)) * 0.62)
    calm = np.clip(1 - M_ * 26, 0, 1)
    T = 2.9 + L + 0.7 * wave * (np.abs(wave) > 0.5) * calm + (specks(X, Y, 9) > 0.95) * 0.8 - (specks(X, Y, 10) > 0.96) * 0.8
    r, a = np.hypot(X - SUN_AT[0], Y - SUN_AT[1]), np.arctan2(Y - SUN_AT[1], X - SUN_AT[0])
    run = (M_ > 0.02) & (specks(np.floor(a * 34).astype(int) + 200, np.floor((r + (t - t0) * 70) / 5).astype(int), 7) > 0.80)
    T = np.where(run, T + 1.2, T)
    edge = m & ~shifted(m, 0, -1); T = np.where(edge, 1.0, T); T = np.where(m & ~shifted(m, 0, 1), np.maximum(T, 4.0), T)
    thin = m & (H < 1.5) & (specks(X, Y, 11) > (H - 0.4))
    m &= ~thin
    x0, y0 = SX - v.x0, SY - v.y0
    a0, b0, a1, b1 = max(0, y0), max(0, x0), min(v.H, y0 + SH), min(v.W, x0 + SW)
    if a1 <= a0 or b1 <= b0: return
    q = (slice(a0 - y0, a1 - y0), slice(b0 - x0, b1 - x0)); w = (slice(a0, a1), slice(b0, b1))
    sh = shifted(m, 1, 1)[q] & ~m[q]; v.img[w][sh] *= 0.72
    v.img[w][m[q]] = tones(SAND, T)[q][m[q]]


WATER = ramp("#070d22", "#0c1a3a", "#123059", "#1c4f7e", "#3380a8", "#6fbfd0", "#d6f8f4")


def pool(p):
    """The court's basin: how far under its lip each pixel lies, its bottom, and its kerb. The water itself is laid in each frame, as high as it stands (`lay_water`)."""
    m = p.area(POOL - ISLE)
    m[p.area(CAUSE)] = True
    p.water = m
    p.stone &= ~m; p.gone &= ~m
    p.below = np.zeros(m.shape, np.int32)                                         # how many pixels south of a lip, up to sixteen
    for k in range(16, 0, -1): p.below[shifted(~m, 0, k) & m] = k
    p.deep = cv2.distanceTransform(m.astype(np.uint8), cv2.DIST_L2, 5)
    p.bottom = U.poolfloor(p.xx, p.yy, 23.5 * 16, 7.6 * 16)
    ring = (shifted(m, 1, 0) | shifted(m, -1, 0) | shifted(m, 0, 1) | shifted(m, 0, -1)) & ~m
    ring2 = (shifted(ring, 1, 0) | shifted(ring, -1, 0) | shifted(ring, 0, 1) | shifted(ring, 0, -1)) & ~m & ~ring
    ring3 = (shifted(ring2, 1, 0) | shifted(ring2, -1, 0) | shifted(ring2, 0, 1) | shifted(ring2, 0, -1)) & ~m & ~ring & ~ring2
    fl = p.area(p.floor)
    j = (p.xx + p.yy) % 12 == 0
    p.img[ring & fl] = tones(LAV, np.where(j, 3, 6.0))[ring & fl]; p.img[ring2 & fl] = tones(LAV, np.where(j, 2.4, 4.6))[ring2 & fl]; p.img[ring3 & fl] = np.array(LAV[1])
    # the stones of the way to the island, that lie under the water while it is high
    c = p.area(CAUSE); p.way = c
    st = np.full(m.shape, 4.0, np.float32); st[(p.yy % 8 == 7)] = 2.0; st[(p.yy % 8 == 0)] = 5.4
    p.wayimg = tones(LAV, st)


def lay_water(p, v, level, t):
    """The water of the court: `level` 1 when it is full, 0 when it has sunk to a hand's depth. The lower it stands the more of the basin's side is seen, and the clearer its bottom."""
    q = v.q; w = p.water[q]
    if not w.any(): return
    side = int(round(4 + 9 * (1 - level)))
    b = p.below[q]
    face = w & (b > 0) & (b <= side) & ~p.way[q]
    X, Y = v.xx, v.yy
    img = p.bottom[q] * np.array([0.62, 0.80, 1.0]) * (1 + 0.55 * (1 - level))
    wob = np.round(np.sin(Y * 0.5 + t * 1.8) * 0.9).astype(int)
    yy, xx = np.mgrid[0:v.H, 0:v.W]
    img = img[yy, np.clip(xx + wob, 0, v.W - 1)]
    d = p.deep[q]
    dark = np.asarray(WATER[1]) * np.clip(1 - d / 40, 0.55, 1)[..., None] + np.asarray(WATER[0]) * np.clip(d / 40, 0, 0.45)[..., None]
    clear = 0.16 + 0.80 * (1 - level) + 0.22 * np.clip(1 - d / 12, 0, 1) * level
    out = dark * (1 - clear)[..., None] + img * clear[..., None]
    v.img[w] = out[w]
    way = p.way[q]
    if way.any():
        k = np.clip((0.55 - level) / 0.3, 0, 1)                                    # the way comes up out of it, wet
        v.img[way] = (out * (1 - k) + p.wayimg[q] * (0.45 + 0.55 * k) * k)[way]
    v.img[face] = tones(LAV, np.where(b == 1, 0, np.where((X + (b > 6) * 6) % 12 == 0, 0, np.where(b == 6, 1, np.where(b > side - 3, 1, 2)))))[face]
    line = w & (b == side + 1) & ~way; v.img[line] = np.asarray(WATER[4]); v.glow[line] = 0.25
    west = w & ~face & shifted(~w, 2, 0) & ~way; v.img[west] = v.img[west] * 0.62
    v.wet = w & ~face & ~(way & (level < 0.4))


def mirror(p, v, things):
    """What stands beyond the water and shines or is lit is seen in it, upside down, broken by the ripples: `things` (sheet, X, Y of its foot, how strongly)."""
    w = getattr(v, "wet", p.water[v.q])
    for (s, X, Y, a) in things:
        ys, xs = np.nonzero(s.on)
        up = s.oy - ys                                                          # how high it stands over its foot
        U_ = xs - s.ox + X - v.x0 + np.round(np.sin(up * 0.7 + v.t * 2.2 + (xs // 16)) * (0.5 + up * 0.03)).astype(int)
        V_ = Y + 6 + up - v.y0
        ok = (up > 0) & (U_ >= 0) & (U_ < v.W) & (V_ >= 0) & (V_ < v.H)
        U_, V_, up, c = U_[ok], V_[ok], up[ok], s.rgb[ys[ok], xs[ok]]
        on = w[V_, U_] & (((V_ + v.y0 + int(v.t * 3)) % 5) != 0)
        k = (a * np.clip(1 - up / 80, 0, 1))[..., None]
        o = v.img[V_, U_] * (1 - k * 0.8) + c * np.array([0.62, 0.85, 1.1]) * k * 0.85
        v.img[V_[on], U_[on]] = o[on]


# ------------------------------------------------------------------------------------------------------------ the walls

def stands(tx, ty):
    """How high what is left of the fallen walls stands."""
    H = M.heights
    if ty == 22: return H(tx, ty, lambda X: np.interp(X, [37 * 16, 38 * 16, 40 * 16], [17, 10, -3]))
    if tx == 41: return H(tx, ty, lambda Y: np.interp(Y, [17 * 16, 18 * 16 + 6, 20 * 16], [15, 8, -4]), across=False)
    if ty == 23: return H(tx, ty, lambda X: np.interp(X, [19 * 16, 20 * 16, 21 * 16], [12, 3, 13]))
    if ty == 13: return H(tx, ty, lambda X: np.interp(X, [5 * 16, 6 * 16 + 4, 7 * 16], [2, 6, 16]))
    return H(tx, ty, lambda Y: np.interp(Y, [13 * 16, 14 * 16, 16 * 16], [-2, 5, 16]), across=False)


def wet(p, X, Y):
    return field(X, Y, 24, 61) * 1.15 - 0.42 + 0.55 * np.clip(1 - np.hypot(X / 16 - 9, Y / 16 - 17) / 7, 0, 1) + 0.12 * np.clip(1 - np.hypot(X / 16 - 23, Y / 16 - 7) / 8, 0, 1) - 0.5 * np.clip(1 - np.hypot(X / 16 - 38, Y / 16 - 18) / 8, 0, 1)


def walls_up(p):
    import sanctuary as S
    S.wet, S.grown_at = wet, grown_at
    strip = whole()
    broken = {t: stands(*t) for t in p.ruin}
    height = np.zeros((p.H + 32, p.W), np.int16)
    for (x, y) in p.wall:
        b = np.zeros((16, 16), np.int16); b[0 if (x, y - 1) in p.wall else 8:, :] = 16
        height[y * 16:y * 16 + 16, x * 16:x * 16 + 16] = np.minimum(b, broken.get((x, y), 16))
    height = height[:p.H]
    for (x, y) in sorted(p.wall, key=lambda t: (t[1], t[0])):
        s = lh.paint_wall(WALL, p.wall, x, y)
        if (x, y) in broken: s = M.fallen(height, x, y, strip, s, across=y in (13, 22, 23))
        else: S.grow_on(p, s, x, y)
        p.put(s, x, y, line=y * 16 + 16, shade=False, foot=("wall", 0, (x, y + 1) in p.wall))
    p.beyond = ~p.area(p.floor) & ~p.area(p.wall)
    S.shade_of_walls(p, height)


# ------------------------------------------------------------------------------------------------------------ all of it

STONES = [(41.0, 21.2, 12, 8, 6, 0.1, 1), (39.6, 21.9, 10, 7, 5, 0.3, 2), (40.6, 19.6, 9, 7, 5, 0.05, 3), (42.4, 20.6, 11, 8, 6, 0.8, 4), (38.4, 22.5, 7, 5, 4, 0.2, 5), (42.8, 22.6, 7, 5, 3, 0.4, 6), (41.9, 18.4, 8, 6, 4, 0.1, 7), (40.0, 23.2, 6, 5, 3, 0.7, 8),
          (5.4, 13.4, 9, 7, 4, 0.2, 9), (4.4, 14.8, 7, 5, 3, 0.1, 10), (6.4, 15.0, 6, 5, 3, 0.3, 11), (19.4, 24.3, 9, 6, 4, 0.1, 12), (20.6, 24.8, 6, 5, 3, 0.4, 13), (18.4, 25.2, 5, 4, 2, 0.2, 14)]
CRUMBS = [(40.0, 20.4, 1), (41.6, 22.0, 2), (38.6, 21.4, 3), (20.0, 23.8, 4), (6.0, 14.2, 5), (27.0, 25.6, 6), (30.4, 18.8, 7), (36.6, 20.6, 8)]


# what grows in the garden, and where: (tile, which of the owner's flowers)
GROWS = [(6.5, 21.6, "sunburst"), (7.5, 20.6, "starbloom"), (6.4, 19.6, "veilorchid"), (8.6, 21.7, "nightshade"), (9.6, 20.8, "starbloom"), (10.6, 21.7, "lotus"), (11.6, 20.8, "sunburst"), (12.6, 21.6, "bloodthorn"), (13.4, 20.7, "starbloom"),
         (10.2, 21.0, "dewbud"), (13.4, 15.7, "starbloom"), (12.5, 14.9, "nightshade"), (13.5, 14.8, "sunburst"), (7.6, 21.8, "bloodthorn"), (12.1, 22.0, "veilorchid")]


def glass(turn):
    """The mirror: a round of polished bronze on a stone foot. It is seen broader or narrower as it turns (`turn`, the way it sends the light)."""
    c = Canvas(34, 46, 17, 40)
    block(c, -7, 7, 0, 10, 4, mid=4.0)
    c.lay((np.abs(c.x + 0.5) < 2.2) & (c.y < -4) & (c.y > -14), np.where(c.x < 0, 4.6, 2.6), LAV, 0)
    w = 4.4 + 6.0 * abs(np.sin(turn * 0.5 + 0.9))
    rim_ = c.disc(0, -22, w + 1.2, 10.6); c.lay(rim_, 1.6, U.GOLD, 0); c.tone[rim_ & (c.x + c.y * 0.6 < -14)] = 4.0
    face = c.disc(0, -22, w - 0.4, 9.0); u = (c.x * 0.8 + (c.y + 22) * 0.6)
    c.lay(face, 3.4 - u * 0.16, U.GOLD, 0); m = face & (np.abs(u + 2) < 1.4); c.tone[m] = 6.0; c.shine[m] = True
    return c.done()


def sprouting(s, k):
    """A flower as far as it has grown, `k` from 0 to 1: its upper part come up out of the ground."""
    n = int(round(s.oy * k))
    if n + 1 >= min(s.oy, s.on.shape[0]): return s
    out = Sheet(s.on.shape[1], n + 1, s.ox, n); out.rgb[:], out.on[:] = s.rgb[:n + 1], s.on[:n + 1]
    return out


def house():
    p = House()
    lay(p); beds(p); drift(p); pool(p)
    walls_up(p)
    p.mossy = p.stone & p.area(p.floor) & ~p.round & ~p.sand & ~p.sunround & ~p.bed & ~p.water
    p.grown = smooth(p, grown_at)
    import sanctuary as S
    on, tone = S.moss_floor(p, p.grown)
    S.lay_moss(p.img, on, tone); p.mossed = on
    foot = lambda y: y - 1 / 16
    p.murals, p.glows = {}, {}
    for (name, x, y, seed, gone) in (("leaf", 10.0, 15, 1, 0.06), ("sun", 37.0, 15, 2, 0.09), ("root", 23.5, 5, 3, 0.05)):
        s, g = U.KINDS[name](seed, gone, 1.0)
        p.put(s, x, foot(y), glow=g); p.murals[name] = (s, int(x * 16), int(foot(y) * 16)); p.glows[len(p.items) - 1] = name
    kg = keeper(1.0)
    for x in (20.0, 27.0): p.put(kg[0], x, foot(15.0), glow=kg[1]); p.light(x * 16, 14.2 * 16, 4.6, (0.42, 1.02, 0.92), 0.55)
    co, cg = M.coffer(); p.put(co, 23.5, 8.0, glow=cg); p.light(23.5 * 16, 7.2 * 16, 3.4, (0.42, 1.02, 0.92), 0.45)
    for (x, y, how) in ((21.5, 26.0, (20, 2, 5, 0.6, True)), (25.5, 26.0, (32, 3, 4, 0.4)), (21.5, 30.0, (9, 0, 6, 0.4, True, -0.5)), (25.5, 30.0, (14, 1, 7, 0.3, True)), (17.7, 10.8, (32, 2, 10, 0.5)), (29.3, 10.8, (32, 3, 11, 0.4))): p.put(M.pillar(*how), x, foot(y))
    p.put(M.drum(28, 1), 28.2, 26.4)
    pl, pg = M.post(1.0)
    for (x, y) in ((20.1, 4.95), (26.9, 4.95)): p.put(pl, x, foot(y), glow=pg); p.light(x * 16, y * 16 + 6, 5.8, (0.44, 0.84, 1.15), 0.95)
    p.post = (pl, pg)
    p.fires, p.bowls = [], []
    for (x, y) in ((33.6, 16.0), (40.4, 16.0)):
        b, g = bowl(LAV, FIRE, 0); p.put(coldbowl(b, g), x, foot(y)); p.bowls.append((b, g, int(x * 16), int(foot(y) * 16))); p.fires.append(len(p.lights)); p.light(x * 16, y * 16 + 2, 7.0, WARM, 0.90, 0.10)
    for (x, y, k, how) in ((33.6, 21.6, "wide", dict(fill=U.GOLD)), (34.6, 21.9, "round", {}), (13.4, 17.0, "small", {}), (6.6, 15.2, "tall", dict(moss=0.6)), (17.6, 4.95, "tall", {}), (29.4, 4.95, "round", dict(moss=0.4)), (28.6, 4.6, "small", {}),
                           (18.6, 21.6, "round", dict(moss=0.4)), (28.4, 21.5, "tall", {})): p.put(M.pot(k, int(x * 3), **how), x, foot(y))
    p.put(M.pot_broken("round", 5), 35.0, 20.6)
    for (x, y, w, d, z, turn, n) in STONES: p.put(M.chunk(w, d, z, turn, n, 0.5 if n in (9, 10, 11) else 0), x, y)
    for (x, y, n) in CRUMBS: p.put(M.chips(n), x, y)
    p.put(birch(), 6.9, 18.4)
    ferns = [sprite("sprites/fern-%d.*.png" % k) for k in range(3)]
    for k, (x, y) in enumerate(((7.6, 17.1), (6.4, 16.4))): p.put(ferns[k], x, y)
    p.flowers = [(sprite("sprites/%s-%d.*.png" % (kind, k % 3)), int(x * 16), int(y * 16)) for k, (x, y, kind) in enumerate(GROWS)]
    p.light(GLASS_AT[0], GLASS_AT[1], 6.0, (1.10, 1.04, 0.72), 0.80)                                # the daylight on the mirror, and what it gives the room
    p.leaflamp = len(p.lights); p.light(10.0 * 16, 15.8 * 16, 5.6, (0.80, 1.10, 0.62), 0.85)
    p.sunlamp = len(p.lights); p.light(*SUN_AT, 7.5, (1.25, 0.86, 0.36), 0.85)
    p.run_lamps, p.bowl_frames, p.open_ = len(p.lights), [bowl(LAV, FIRE, 0), bowl(LAV, FIRE, 1)], M.coffer(True)
    for name in RUNS:
        a, b = RUNS[name][1], RUNS[name][-2]
        for (x, y) in (a, b): p.light(x * 16 + 8, y * 16 + 8, 3.0, GLOWS[name], 0.42)
    p.light(HUB[0], HUB[1], 6.8, (0.66, 0.88, 1.0), 0.62)
    p.light(37 * 16, 17.6 * 16, 8.0, (0.86, 0.72, 0.62), 0.30)                                      # what little comes in where the wall fell
    p.light(23.5 * 16, 9.0 * 16, 5.4, (0.44, 0.76, 1.15), 0.50)
    # the floor's own shade under everything that stands on the wayfinder and the sun, so that both can be laid anew in each frame
    return p.still()


def coldbowl(b, g):
    """The same bowl with no fire in it: grey ash where the coals were, and no flame over it."""
    s = Sheet(b.on.shape[1], b.on.shape[0], b.ox, b.oy)
    s.rgb[:], s.on[:] = b.rgb, b.on
    ys, xs = np.nonzero(g.on)
    top = ys.max() - 7
    s.on[ys[ys < top], xs[ys < top]] = False
    m = ys >= top; s.rgb[ys[m], xs[m]] = tones(LAV, 1 + (specks(xs[m], ys[m], 3) > 0.6))
    return s


def birch():
    import glob as g
    best = None
    for f in g.glob(os.path.join(REPO, "build", "shots", "stages", "glade", "thing-*.png")) + g.glob(os.path.join(REPO, "build", "shots", "stages", "sanctuary", "thing-*.png")):
        _, x, y, ox, oy = os.path.basename(f)[:-4].split(".")
        st = os.path.basename(os.path.dirname(f))
        rows = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "stages", st + ".layers")).read().split("\n")
        rows = rows[rows.index("") + 1:]
        if int(y) < len(rows) and int(x) < len(rows[int(y)]) and rows[int(y)][int(x)] == "B": best = f
    _, x, y, ox, oy = os.path.basename(best)[:-4].split(".")
    return Glade.sprite(best, int(ox), int(oy))


def run_light(v, levels, open_, power):
    """Light in the floor: from each room to the hall, and in the petals of the great flower there."""
    p, t = v.p, v.t
    for name, run in RUNS.items():
        a = levels.get(name, 0)
        if a < 0.03: continue
        long = len(run) * 16
        for (x, y) in run:
            X, Y = x * 16 - v.x0, y * 16 - v.y0
            if X < 0 or Y < 0 or X + 16 > v.W or Y + 16 > v.H: continue
            q = (slice(Y, Y + 16), slice(X + 6, X + 10)) if name == "root" else (slice(Y + 6, Y + 10), slice(X, X + 16))
            s = {"leaf": v.xx[q] - run[0][0] * 16, "sun": run[0][0] * 16 + 16 - v.xx[q], "root": v.yy[q] - run[0][1] * 16}[name]
            head = s < a * long
            tone = 2.6 + 1.4 * (np.sin((s - t * 26) * 0.40) > 0.5) + 1.0 * (np.sin((s - t * 26) * 0.40 + 0.9) > 0.8) + (specks(v.xx[q], v.yy[q] + int(t * 8), 51) > 0.93)
            v.img[q] = np.where(head[..., None], tones(TINT[name], tone), v.img[q]); v.glow[q] = np.where(head, 0.9, v.glow[q])
    near = p.round[v.q]
    if near.any():
        w, on, g = U.bloomfloor(v.xx, v.yy, HUB[0] - 0.5, HUB[1] - 0.5, awake=getattr(v, "petals", levels), open_=open_, t=t, power=power)
        v.img[near] = w[near]; v.glow[near] = np.maximum(v.glow, g)[near]


def ripples(v):
    """Slow light on the court's water, and now and then a ring."""
    p, t = v.p, v.t
    w = getattr(v, "wet", p.water[v.q])
    if not w.any(): return
    X, Y = v.xx, v.yy
    row = np.floor(Y / 3).astype(int)                                              # short glints, lying across, that come and go: more of them near what shines
    cell = np.floor((X + row * 7 + t * (2 + row % 3)) / 9).astype(int)
    n, u = specks(cell, row, 81), (X + row * 7 + t * (2 + row % 3)) % 9
    on_ = w & (Y % 3 < 1) & (n > 0.80) & (u < 2 + (n - 0.80) * 26) & (np.sin(t * 1.3 + n * 90) > 0.1)
    near = np.clip(1.25 - np.minimum(np.abs(X - 322), np.abs(X - 430)) / 46, 0.0, 1)
    m = on_ & (specks(cell, row, 82) < 0.25 + near); v.img[m] = np.where((near > 0.5)[..., None], WATER[5], WATER[4])[m] * 0.9; v.glow[m] = np.maximum(v.glow[m], 0.15 + 0.35 * near[m])
    for k in range(3):
        u = (t * 0.32 + k / 3) % 1; cx, cy = [(320, 118), (424, 140), (440, 108)][k]
        r = np.hypot(X - cx, (Y - cy) * 1.25); m = w & (np.abs(r - u * 22) < 0.7) & (specks(X, Y, 3) < 1.1 - u)
        v.img[m] = np.asarray(WATER[5]) * (1 - u * 0.6)
    s = w & (specks(X, Y, 83) > 0.9975 + 0.002 * np.sin(t * 2)); v.img[s] = WATER[6]; v.glow[s] = 0.7


def sunbeam(v, a, k=1.0, wide=13.0):
    """The daylight the mirror sends out, along the floor to the first wall in its way (`a` its direction): everything it lies on is lit, in steps, with motes in it. Gives how far it goes."""
    p = v.p
    x0, y0 = GLASS_AT[0], GLASS_AT[1] - 4
    far = 12.0
    while far < 230:
        x, y = x0 + np.cos(a) * far, y0 + np.sin(a) * far
        i, j = int(x // 16), int(y // 16)
        if (i, j) in p.wall: break
        far += 3
    X, Y = v.xx - x0, v.yy - y0
    s, d = X * np.cos(a) + Y * np.sin(a), np.abs(-X * np.sin(a) + Y * np.cos(a))
    half = wide * (0.62 + 0.5 * np.clip(s / 140, 0, 1))
    m = (s > 4) & (s < far + 14)
    f = np.clip(1.25 - (d / half) ** 2, 0, 1) * m * np.clip((far + 14 - s) / 10, 0, 1) * (0.90 + 0.10 * np.sin(s * 0.16 - v.t * 1.4))
    f = np.floor(f * 5 + 0.3) / 5 * k
    v.out += v.img * f[..., None] * np.array([0.80, 0.74, 0.46]) + f[..., None] * np.array([26, 24, 12])
    for q in range(26):
        u = (h(q, 1, 3) + v.t * 0.04 * (1 + h(q, 2, 3))) % 1 * far; w = (h(q, 3, 3) - 0.5) * wide * 1.6 + np.sin(v.t + q) * 2
        add(v, x0 + np.cos(a) * u - np.sin(a) * w, y0 + np.sin(a) * u + np.cos(a) * w - 6, (255, 248, 190), 0.55 * k * max(0, np.sin(v.t * 1.6 + q * 2)))
    return far


class State:
    """One moment of the house. `sweep` where the mirror sends the daylight; `leaf`, `sun`, `root` how awake each room is; `dug` when the lid was struck out; `level` how high the court stands."""
    def __init__(self, **k):
        self.sweep, self.leaf, self.sun, self.root, self.dug, self.level = 2.6, 0.0, 0.0, 0.0, 1e9, 1.0
        self.hatch, self.petals, self.power, self.bloom, self.opened, self.more, self.over = 0.0, None, 0.0, {}, False, (), None
        self.__dict__.update(k)


AWAKE = dict(sweep=-1.12, leaf=1.0, sun=1.0, root=1.0, dug=-99.0, level=0.0, hatch=1.0, petals=dict(leaf=1.0, sun=1.0, root=1.0), power=1.0, bloom={k: 1.0 for k in range(len(GROWS))})


def shot(p, t=0.0, x0=0, y0=0, w=None, high=None, who=None, st=None, ambient=(0.125, 0.13, 0.205), carried=0.75):
    st = st or State(**AWAKE)
    things, lamps, L = list(st.more), [], {}
    fire = float(ease((st.sun - 0.02) / 0.1))
    for k, (b, g, X, Y) in enumerate(p.bowls):
        L[p.fires[k]] = fire
        if fire > 0.05: b2, g2 = p.bowl_frames[int(t * 9 + k) % 2]; things.append((Y + 0.1, b2, X, Y, g2, False))
    m, mg = glass(st.sweep); things.append((GLASS_AT[1], m, GLASS_AT[0], GLASS_AT[1], mg, True))
    for k, (s, X, Y) in enumerate(p.flowers):
        b = st.bloom.get(k, 0)
        if b > 0.06: things.append((Y, sprouting(s, b), X, Y, None, b > 0.4))
    if t < st.dug: things.append((SUN_AT[1] + 6, p.lid, SUN_AT[0], SUN_AT[1] + 5, None, True))
    if who:
        x, y, f = who
        things.append((y + 1, f, x, y, None, True)); lamps.append((x, y - 6, 5.2, WARM, carried))
    L[p.leaflamp], L[p.sunlamp] = float(ease(st.leaf / 0.2)), float(ease(st.sun / 0.2))
    runs = dict(leaf=st.leaf, sun=st.sun, root=st.root)
    for k, name in enumerate(RUNS):
        for q in (0, 1): L[p.run_lamps + k * 2 + q] = float(np.clip(runs[name] * 2 - q, 0, 1))
    if st.opened: things.append((8 * 16 + 0.2, p.open_[0], int(23.5 * 16), 8 * 16, p.open_[1], False))
    shine = {"leaf": float(ease(st.leaf / 0.2)), "sun": float(ease(st.sun / 0.2)), "root": 0.35 + 0.65 * float(ease(st.root / 0.2))}
    def paint(v):
        sun = p.sunround[v.q]
        if sun.any():
            w_, on, g = U.sunfloor(v.xx, v.yy, SUN_AT[0] - 0.5, SUN_AT[1] - 0.5, lit=float(ease(st.sun / 0.2)))
            v.img[sun] = w_[sun]; v.glow[sun] = g[sun]
        lay_sand(p, v, st.dug, t)
        lay_water(p, v, st.level, t)
        drop = int(round(9 * (1 - st.level)))
        mirror(p, v, [(p.murals["root"][0], p.murals["root"][1], p.murals["root"][2] + drop, 0.9), (p.post[0], int(20.1 * 16), 79 + drop, 0.9), (p.post[0], int(26.9 * 16), 79 + drop, 0.9)])
        ripples(v)
        v.petals = st.petals or runs
        run_light(v, runs, st.hatch, st.power)
    def air(v):
        shaft(v, GLASS_AT[0], GLASS_AT[1] - 16, 15, 118, (92, 88, 52), 1.0)
        sunbeam(v, st.sweep)
        motes(v, 26, 5, (90, 190, 230, 350), (255, 244, 170), 5, 5, 0.6)
        motes(v, 22, 6, (290, 70, 470, 165), (120, 200, 255), 4, 6, 0.7)
        if st.sun > 0.02:                                                          # out of the grate the light stands up like a breath
            k = float(ease(st.sun / 0.25)); d = np.hypot((v.xx - SUN_AT[0]) / 9.0, 0); up = SUN_AT[1] - v.yy
            col = np.clip(1.1 - ((v.xx - SUN_AT[0]) / (7 + np.maximum(up, 0) * 0.10)) ** 2, 0, 1) * np.clip(1 - up / 74, 0, 1) * (up > -4)
            v.out += (np.floor(col * 5) / 5)[..., None] * np.array([96, 66, 22]) * k
            motes(v, 34, 7, (SUN_AT[0] - 16, SUN_AT[1] - 84, SUN_AT[0] + 16, SUN_AT[1]), (255, 214, 120), 20, 4, 0.9 * k)
        motes(v, 24, 8, (310, 230, 440, 360), (170, 250, 230), 9, 4, 0.8 * st.power)
        if st.over: st.over(v)
    return p.picture(x0, y0, w, high, t, things, lamps, ambient, paint=paint, air=air, levels=L, bloom=0.30, shines=lambda k, X, Y: 0.0 + shine[p.glows[k]] if k in p.glows else 1.0)


# ------------------------------------------------------------------------------------------------------------ the film

PATH = [(0, (376, 486)), (2.4, (376, 404)), (3.6, (320, 352)), (4.4, (296, 304)), (6.4, (166, 306)), (11.2, (166, 306)), (13.2, (300, 306)), (15.0, (430, 306)), (16.9, (556, 304)), (17.2, (578, 303)), (18.7, (578, 303)), (19.6, (537, 304)), (19.8, (540, 304)),
        (25.8, (540, 304)), (28.0, (430, 306)), (29.4, (396, 250)), (30.2, (394, 206)), (31.8, (394, 206)), (32.6, (400, 214)), (36.2, (400, 214)), (37.2, (424, 268)), (38.1, (410, 322)), (38.7, (378, 336)), (38.8, (377, 334)), (60, (377, 334))]
SWING = [(17.3, 1), (17.75, 1), (18.2, 1), (30.4, -1), (30.85, -1), (31.3, -1)]
DUG, SLUICE = 18.4, 31.5
LONG = 48.0
OPEN, SIGN, TAKEN = 39.6, 41.0, 44.4                                                 # the hatch turns; the sign comes up; it is his
SAID = [(0.5, 3.8, "The keepers' house", "A stone flower lies asleep in its floor."), (5.4, 10.6, "The garden", "Turn the mirror. What the daylight touches, grows."), (16.6, 18.4, "The room of the sun", "Something stops the grate."),
        (18.9, 24.4, "Let the sand run", "It runs as sand does, until the floor is bare."), (30.2, 35.6, "The water court", "Open the sluice, and the water sinks."), (38.0, 41.6, "Daylight, sun and water", "What all three wake is a flower."),
        (42.4, 47.4, "A spell: Bloom", "What the keepers knew is yours.")]
SWEEP = ((6.7, 2.75), (10.4, -1.12))


def moment(t):
    sweep = key(t, *SWEEP)
    leaf = key(t, (10.3, 0), (11.9, 1)); sun = key(t, (24.6, 0), (26.4, 1)); root = key(t, (31.6, 0), (32.8, 1))
    level = key(t, (31.7, 1.0), (35.6, 0.0))
    bloom = {}
    for k, (x, y, _) in enumerate(GROWS):                                            # each opens as the light has come to it
        a = np.arctan2(y * 16 - 8 - GLASS_AT[1] + 4, x * 16 - GLASS_AT[0])
        if a < -1.4: a += 2 * np.pi
        when = np.interp(-a, [-SWEEP[0][1], -SWEEP[1][1]], [SWEEP[0][0], SWEEP[1][0]])
        lo, hi = SWEEP[0][0], SWEEP[1][0]
        for _ in range(12): mid = (lo + hi) / 2; lo, hi = (mid, hi) if key(mid, *SWEEP) > a else (lo, mid)
        bloom[k] = key(t, (lo, 0), (lo + 0.8, 1))
    petals = dict(leaf=key(t, (11.7, 0), (13.6, 1)), sun=key(t, (26.2, 0), (28.2, 1)), root=key(t, (32.6, 0), (37.4, 0), (39.2, 1)))
    return State(sweep=sweep, leaf=leaf, sun=sun, root=root, dug=DUG, level=level, hatch=key(t, (OPEN, 0), (OPEN + 1.5, 1)), petals=petals, power=key(t, (OPEN, 0), (OPEN + 1.2, 1)), bloom=bloom)


PETAL = (((0, -3), (1, -3), (-1, -2), (0, -2), (1, -2), (2, -2), (-1, -1), (0, -1), (1, -1), (0, 0)), ((-1, -1), (0, -1), (1, -1), (2, -1), (-2, 0), (-1, 0), (0, 0), (1, 0), (2, 0), (0, 1)), ((0, -1), (0, 0), (1, 0), (0, 1)))


def gift(v, t):
    """Light comes up out of the hatch, with petals in three colours going round in it, and in it the sign of the spell; and then it is with whoever stands there."""
    k = float(ease((t - OPEN - 0.3) / 1.4)) * (1 - 0.75 * float(ease((t - TAKEN) / 1.2))); X, Y = HUB[0], HUB[1] - 2
    hush = float(ease((t - OPEN) / 1.2)) * (1 - 0.70 * float(ease((t - TAKEN - 0.4) / 1.6))); near = np.clip(1 - np.hypot(v.xx - X, (v.yy - Y) * 1.1) / 15.5, 0, 1) > 0
    v.out *= np.where(near, 1.0, 1 - 0.58 * hush)[..., None]                                                    # everything else goes dim round it
    up = Y - v.yy; half = 13 + np.maximum(up, 0) * 0.11
    col = np.clip(1.08 - ((v.xx - X) / half) ** 2, 0, 1) * np.clip(1 - up / 128, 0, 1) ** 0.8 * (up > -5) * (0.88 + 0.12 * np.sin(v.xx * 0.8 + t * 1.2))
    v.out += (np.floor(col * 6 + 0.3) / 6)[..., None] * np.array([92, 88, 66]) * k
    from wonder_starwell import rune
    e = float(ease((t - SIGN) / 1.2)); g = float(ease((t - TAKEN) / 0.9)); hx, hy = 377, 334 - 16
    sx, sy = X + (hx - X) * g, Y - 44 * e + (hy - Y + 44) * g + 1.4 * np.sin(t * 2.2) * (1 - g)
    if e > 0 and g < 1: rune(v, sx, sy, t, "bloom", max(0.02, e * (1 - 0.7 * g)), False)
    for n in range(54):                                                             # the petals: each a few pixels, turning as it goes round and up
        c = (U.JADE, U.GOLD, U.SKY)[n % 3]; u = (t * 0.22 + h(n, 1, 71)) % 1; b = np.clip((t - OPEN - 0.4 - h(n, 5, 71)) * 1.5, 0, 1) * (1 - g * 0.6)
        a = n * 2.4 + t * (1.1 + 0.4 * h(n, 2, 71)); R = (12 + 26 * h(n, 3, 71)) * (0.55 + 0.7 * u); x, y = X + np.cos(a) * R, Y + np.sin(a) * R * 0.45 - 112 * u
        fade = min(1, u * 6, (1 - u) * 3) * b
        if fade < 0.25: continue
        for (dx, dy) in PETAL[int(t * 5 + n) % 3]:
            i, j = int(round(x)) + dx - v.x0, int(round(y)) + dy - v.y0
            if 0 <= i < v.W and 0 <= j < v.H and not (np.sin(a) < -0.2 and abs(i + v.x0 - X) < 4 and False): v.out[j, i] = np.asarray(c[5 if dy < 0 else 4], np.float32) * (0.75 + 0.35 * fade)
    q = t - TAKEN - 0.7
    if 0 < q < 1.4:                                                                   # it is his: a ring of the three colours goes out over the floor
        r = np.hypot(v.xx - hx, (v.yy - 334) * 1.55); w = np.clip(1 - np.abs(r - 10 - q * 95) / 5, 0, 1) * (1 - q / 1.4); th = np.floor((np.arctan2(v.yy - 334, v.xx - hx) + np.pi) / (2 * np.pi) * 18 + t).astype(int) % 3
        cols = np.array([U.JADE[4], U.GOLD[4], U.SKY[4]], np.float32)[th]; v.out += (np.floor(w * 4 + 0.3) / 4)[..., None] * cols * 0.8


def film_frame(p, t, w=480, high=270):
    x, y, f = walker(t, PATH, SWING)
    st = moment(t)
    if t < SLUICE:
        c = M.chunk(15, 9, 9, 0.02, 21); st.more = ((11 * 16 + 8, c, 23 * 16 + 8, 11 * 16 + 8, None, True),)
    shake = sum(2.0 * max(0, 1 - (t - a - 0.2) / 0.15) for a, _ in SWING if t >= a + 0.2) + (0.8 if DUG < t < DUG + 3 else 0)
    cx = key(t, (0, 376.0), (3.0, 376.0), (6.4, 230.0), (11.4, 230.0), (16.4, 556.0), (26.2, 556.0), (30.0, 376.0), (60, 376.0))
    cy = key(t, (0, 392.0), (3.4, 300.0), (6.4, 276.0), (16.0, 282.0), (26.0, 282.0), (30.0, 196.0), (31.6, 150.0), (35.8, 150.0), (38.0, 280.0), (60, 280.0))
    x0, y0 = int(round(cx - w / 2 + shake * np.sin(t * 90))), int(round(cy - high / 2 + shake * np.cos(t * 70)))
    def over(v):
        for a, side in SWING:
            q = t - a - 0.2
            if 0 <= q < 0.5:
                px, py = along(a, *PATH)
                for k in range(16):
                    an, sp = h(k, 1, int(a * 9)) * 6.28, 30 + 60 * h(k, 2, 3)
                    i, j = int(px + side * 15 + np.cos(an) * sp * q) - v.x0, int(py - 12 + np.sin(an) * sp * q * 0.6 - 60 * q + 170 * q * q) - v.y0
                    if 0 <= i < v.W and 0 <= j < v.H: v.out[j, i] = LAV[3 + k % 4]
        if t > OPEN: gift(v, t)
    st.over = over
    return shot(p, t, x0, y0, w, high, (x, y, f), st) * fades(t, LONG)


if __name__ == "__main__":
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    p = house()
    save(shot(p, 3.0, who=(377, 334, figure(LOOKS[1], "back", None, None))), os.path.join(out, "house.png"), 2)
    if len(sys.argv) > 2: film(lambda t: film_frame(p, t), LONG, os.path.join(out, "house.mp4"), said=SAID)
