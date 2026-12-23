# The keepers' house (23 December 2026, milestone 20): the ruins to the standard of the temple. A round hall with the wayfinder in its floor and three rooms, each with a sign of its own,
# its mural, and what the sign is about still going on in it: a garden under a crack of daylight, a room of the sun that has half come down, a court of water with a coffer on an island.
# From each room light runs in the floor to the hall, in the room's own colour. When all three run the needle turns and points to a temple.
#
#   python3 -I tools/mockups/stage_maps.py keepers && tools/check.sh --plain StageShots && python3 -I tools/mockups/keepers.py out-folder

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
BEDS = {(x, y) for x in (6, 7, 8) for y in range(16, 21)} | {(x, 21) for x in range(6, 11)} | {(12, 21), (13, 21), (13, 15), (13, 14)}
RUNS = {"leaf": [(x, CY) for x in range(11, 19)], "sun": [(x, CY) for x in range(35, 27, -1)], "root": [(CX, y) for y in range(10, 14)]}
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


def drift(p):
    """Sand that came in where the wall fell: the game's own sand tones, in long low waves, thin over the slabs at its edge."""
    d = np.minimum(np.hypot(p.xx / 16 - 41.5, (p.yy / 16 - 21.5) * 1.05), np.hypot(p.xx / 16 - 42, p.yy / 16 - 17.5) + 1.2)
    n = field(p.xx, p.yy, 26, 5) * 2.6 + field(p.xx, p.yy, 9, 6) * 0.9
    a = 6.7 - d + n - 1.8
    inn = p.area(p.floor) & ~p.round
    wave = np.sin((p.xx * 0.35 + p.yy * 0.9 + 9 * field(p.xx, p.yy, 30, 8)) * 0.62)
    t = 3.0 + 0.9 * wave * (np.abs(wave) > 0.45) + (specks(p.xx, p.yy, 9) > 0.93) * 0.9 - (specks(p.xx, p.yy, 10) > 0.95) * 0.9
    m = inn & (a > 0) & ~p.area({t_ for t_ in RUNS["sun"] if t_[0] < 34})
    edge = m & (a < 0.55)
    m &= ~(edge & (specks(p.xx, p.yy, 11) > 0.45 + a))
    tone = np.where(m & ~shifted(m, 0, 1), 4.6, np.where(m & ~shifted(m, 0, -1), 1.8, t))
    SAND = ramp("#6b4a3a", "#93694a", "#bd8d5a", "#dcb374", "#efcf94", "#fbe7ba")
    p.img[m] = tones(SAND, tone)[m]
    p.sand = m; p.gone &= ~m


WATER = ramp("#070d22", "#0c1a3a", "#123059", "#1c4f7e", "#3380a8", "#6fbfd0", "#d6f8f4")


def pool(p):
    """The court's water: a kerb, its far side seen going down, dark, and clear to the slabs on its bottom near the edge."""
    m = p.area(POOL - ISLE - CAUSE)
    p.water = m
    p.stone &= ~m; p.gone &= ~m
    far = np.zeros_like(m)
    for d in range(1, 7): far |= shifted(~m, 0, d)
    far &= m
    top = m & shifted(~m, 0, 1)
    d = cv2.distanceTransform(m.astype(np.uint8), cv2.DIST_L2, 5)
    p.deep = d
    T = 2.2 - 1.5 * np.clip(d / 26, 0, 1) + (specks(p.xx // 8, p.yy // 6, 71) - 0.5) * 0.5 * (d < 20)
    joint = ((p.xx % 16 == 15) | (p.yy % 12 == 11)) & (d < 22); T[joint] -= 0.6
    p.img[m] = tones(WATER, T)[m]
    p.img[far] = tones(LAV, np.where((p.xx % 11 == 0), 0, np.where(shifted(~m, 0, 3) & far, 2, 1)))[far]
    edge = far & ~shifted(far, 0, -1); p.img[edge] = WATER[4]
    west = m & ~far & shifted(~m, 2, 0); p.img[west] = p.img[west] * 0.6
    ring = (shifted(m, 1, 0) | shifted(m, -1, 0) | shifted(m, 0, 1) | shifted(m, 0, -1)) & ~m
    ring2 = (shifted(ring, 1, 0) | shifted(ring, -1, 0) | shifted(ring, 0, 1) | shifted(ring, 0, -1)) & ~m & ~ring
    ring3 = (shifted(ring2, 1, 0) | shifted(ring2, -1, 0) | shifted(ring2, 0, 1) | shifted(ring2, 0, -1)) & ~m & ~ring & ~ring2
    fl = p.area(p.floor)
    j = (p.xx + p.yy) % 12 == 0
    p.img[ring & fl] = tones(LAV, np.where(j, 3, 6.3))[ring & fl]; p.img[ring2 & fl] = tones(LAV, np.where(j, 2.4, 4.8))[ring2 & fl]; p.img[ring3 & fl] = np.array(LAV[1])
    p.wet_edge = far


def mirror(p, v, things):
    """What stands beyond the water and shines or is lit is seen in it, upside down, broken by the ripples: `things` (sheet, X, Y of its foot, how strongly)."""
    w = (p.water & ~p.wet_edge)[v.q]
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


def house(lit=(1, 1, 1)):
    p = House()
    lay(p); beds(p); drift(p); pool(p)
    walls_up(p)
    p.mossy = p.stone & p.area(p.floor) & ~p.round & ~p.sand & ~p.bed & ~p.water
    p.grown = smooth(p, grown_at)
    import sanctuary as S
    on, tone = S.moss_floor(p, p.grown)
    S.lay_moss(p.img, on, tone); p.mossed = on
    foot = lambda y: y - 1 / 16
    p.murals = {}
    for (name, x, y, seed, gone) in (("leaf", 10.0, 15, 1, 0.07), ("sun", 37.0, 15, 2, 0.13), ("root", 23.5, 5, 3, 0.05)):
        s, g = U.KINDS[name](seed, gone, 1.0)
        p.put(s, x, foot(y), glow=g); p.murals[name] = (s, int(x * 16), int(foot(y) * 16))
    kg = keeper(1.0)
    for x in (20.0, 27.0): p.put(kg[0], x, foot(15.0), glow=kg[1]); p.light(x * 16, 14.2 * 16, 4.2, (0.42, 1.02, 0.92), 0.55)
    co, cg = M.coffer(); p.put(co, 23.5, 8.0, glow=cg); p.light(23.5 * 16, 7.2 * 16, 3.2, (0.42, 1.02, 0.92), 0.45)
    for (x, y, how) in ((19.5, 22.9, (32, 0, 1, 0.5)), (27.5, 22.9, (32, 1, 2, 0.3)), (21.5, 26.0, (20, 2, 5, 0.6, True)), (25.5, 26.0, (32, 3, 4, 0.4)), (21.5, 30.0, (9, 0, 6, 0.4, True, -0.5)), (25.5, 30.0, (14, 1, 7, 0.3, True)),
                        (34.5, 21.6, (24, 2, 8, 0.0, True)), (17.7, 10.8, (32, 2, 10, 0.5)), (29.3, 10.8, (32, 3, 11, 0.4))): p.put(M.pillar(*how), x, foot(y))
    p.put(M.drum(28, 1), 28.2, 26.4); p.put(M.drum(18, 2), 36.0, 21.6)
    pl, pg = M.post(1.0)
    for (x, y) in ((20.1, 4.95), (26.9, 4.95)): p.put(pl, x, foot(y), glow=pg); p.light(x * 16, y * 16 + 6, 5.4, (0.40, 0.80, 1.15), 0.95)
    p.post = (pl, pg)
    p.fires, p.bowls = [], []
    for (x, y) in ((34.4, 16.6), (39.4, 16.6)):
        b, g = bowl(LAV, FIRE, 0); p.put(coldbowl(b, g), x, foot(y)); p.bowls.append((b, g, int(x * 16), int(foot(y) * 16))); p.fires.append(len(p.lights)); p.light(x * 16, y * 16 + 2, 6.6, WARM, 0.95, 0.10)
    for (x, y, k, how) in ((33.7, 15.0, "round", {}), (40.4, 15.1, "tall", dict(tones=U.GOLD)), (39.7, 15.6, "small", {}), (33.6, 20.6, "wide", dict(fill=U.GOLD)), (13.4, 17.0, "small", {}), (11.6, 15.0, "tall", {}) if False else (6.6, 15.2, "tall", dict(moss=0.6)),
                           (17.6, 4.95, "tall", {}), (29.4, 4.95, "round", dict(moss=0.4)), (28.6, 4.6, "small", {}), (27.4, 21.4, "round", dict(moss=0.3))): p.put(M.pot(k, int(x * 3), **how), x, foot(y))
    p.put(M.pot_broken("tall", 2), 18.8, 21.6); p.put(M.pot_broken("round", 5), 36.2, 19.9)
    for (x, y, w, d, z, turn, n) in STONES: p.put(M.chunk(w, d, z, turn, n, 0.5 if n in (9, 10, 11) else 0), x, y)
    for (x, y, n) in CRUMBS: p.put(M.chips(n), x, y)
    # the garden: a birch of the game's own and its flowers
    p.put(sprite("stages/sanctuary/thing-0.*.png") if False else birch(), 7.5, 19.0)
    blooms = [sprite("stages/sanctuary/thing-*.%d.%d.*.png" % at) for at in ((8, 24), (24, 27))]
    for (x, y, k) in ((6.5, 17.4, 0), (8.5, 20.0, 0), (6.6, 20.9, 1), (8.6, 17.0, 0), (9.5, 21.9, 0), (13.5, 15.0, 0), (12.5, 21.9, 0)): p.put(blooms[k], x, y)
    ferns = [sprite("sprites/fern-%d.*.png" % k) for k in range(3)]
    for k, (x, y) in enumerate(((8.4, 18.5), (6.5, 21.95), (13.5, 21.95))): p.put(ferns[k], x, y)
    # daylight on the garden
    p.light(7.9 * 16, 18.8 * 16, 7.2, (1.10, 1.06, 0.74), 1.0)
    p.light(10.2 * 16, 15.6 * 16, 4.0, (0.7, 1.0, 0.6), 0.55)
    p.light(37 * 16, 15.4 * 16, 4.4, (1.2, 0.7, 0.4), 0.30)
    p.run_lamps, p.bowl_frames, p.open_ = len(p.lights), [bowl(LAV, FIRE, 0), bowl(LAV, FIRE, 1)], M.coffer(True)
    for k, name in enumerate(RUNS):
        a, b = RUNS[name][1], RUNS[name][-2]
        for (x, y) in (a, b): p.light(x * 16 + 8, y * 16 + 8, 2.8, GLOWS[name], 0.42 * lit[k])
    p.light(HUB[0], HUB[1], 6.4, (0.62, 0.86, 1.0), 0.62)
    p.light(23.5 * 16, 9.0 * 16, 5.0, (0.40, 0.72, 1.15), 0.45)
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


def run_light(v, levels, needle=0.0, turn=-0.9):
    """Light in the floor: from each room to the hall, and in the wayfinder."""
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
            v.img[q] = np.where(head[..., None], tones(TINT[name], tone), v.img[q]); v.glow[q] = np.where(head, 1.0, v.glow[q])
    w, on, g = U.wayfinder(v.xx, v.yy, HUB[0] - 0.5, HUB[1] - 0.5, turn=turn, lit=needle)
    if on.any():
        still = getattr(p, "round")[v.q]
        shade_ = v.img / np.maximum(p.round_rgb[v.q], 1) if hasattr(p, "round_rgb") else 1
        m = on & still
        v.img[m] = (w * shade_)[m] if not np.isscalar(shade_) else w[m]
        v.glow[m & g] = np.maximum(v.glow[m & g], 0.35 + 0.65 * needle)


def ripples(v):
    """Slow light on the court's water, and now and then a ring."""
    p, t = v.p, v.t
    w = (p.water & ~p.wet_edge)[v.q]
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


def shot(p, t=0.0, x0=0, y0=0, w=None, high=None, who=None, levels=None, needle=1.0, ambient=(0.115, 0.12, 0.20), turn=-0.9, carried=0.8, fire=(1, 1), more=(), opened=False, over=None):
    levels = levels if levels is not None else dict(leaf=1, sun=1, root=1)
    things, lamps, L = list(more), [], {}
    for k, (b, g, X, Y) in enumerate(p.bowls):
        L[p.fires[k]] = fire[k]
        if fire[k] > 0.05:
            b2, g2 = p.bowl_frames[int(t * 9 + k) % 2]
            things.append((Y + 0.1, b2, X, Y, g2, False))
    if who:
        x, y, f = who
        things.append((y + 1, f, x, y, None, True)); lamps.append((x, y - 6, 5.2, WARM, carried))
    for k, name in enumerate(RUNS):
        for q in (0, 1): L[p.run_lamps + k * 2 + q] = float(np.clip(levels.get(name, 0) * 2 - q, 0, 1))
    if opened: things.append((8 * 16 + 0.2, p.open_[0], int(23.5 * 16), 8 * 16, p.open_[1], False))
    def paint(v):
        mirror(p, v, [(p.murals["root"][0], p.murals["root"][1], p.murals["root"][2], 1.0), (p.post[0], int(20.1 * 16), 79, 1.0), (p.post[0], int(26.9 * 16), 79, 1.0)])
        ripples(v)
        run_light(v, levels, needle, turn)
    def air(v):
        shaft(v, 7.9 * 16, 18.9 * 16, 25, 118, (92, 88, 52), 1.0)
        motes(v, 34, 5, (90, 190, 170, 320), (255, 244, 170), 5, 5, 0.8)
        motes(v, 22, 6, (290, 70, 470, 165), (120, 200, 255), 4, 6, 0.7)
        motes(v, 26, 7, (530, 200, 660, 290), (255, 170, 80), 14, 4, 0.9 * max(fire))
        motes(v, 24 if needle > 0.3 else 0, 8, (310, 230, 440, 360), (170, 250, 230), 9, 4, 0.8 * needle)
        if over: over(v)
    return p.picture(x0, y0, w, high, t, things, lamps, ambient, paint=paint, air=air, levels=L, bloom=0.34)


# ------------------------------------------------------------------------------------------------------------ the film: the house is woken with a torch and a pick

PATH = [(0, (376, 486)), (2.6, (376, 398)), (3.7, (322, 352)), (4.4, (296, 304)), (6.0, (208, 306)), (7.8, (208, 306)), (10.6, (440, 308)), (12.2, (552, 286)), (12.7, (552, 286)), (13.7, (628, 288)), (14.6, (628, 288)), (17.6, (440, 312)),
        (18.6, (394, 252)), (19.4, (394, 204)), (21.3, (394, 204)), (22.2, (392, 262)), (25.4, (392, 262)), (27.2, (376, 196)), (28.6, (376, 142)), (40, (376, 142))]
SWING = [(19.7, -1), (20.15, -1), (20.6, -1)]
LONG = 33.0
SAID = [(0.6, 3.6, "The keepers' house", "Three rooms, three signs. All of it asleep."), (5.0, 8.0, "The leaf", "Moss chokes the channel. Fire drives it back."), (11.4, 14.8, "The sun", "Its bowls want lighting."), (18.6, 21.2, "The root that drinks", "Clear the stone, and the water runs."),
        (22.4, 25.8, "The needle wakes", "It points to the nearest temple."), (28.8, 32.4, "And the coffer opens", "")]


def torn(k=1.0):
    """The torn map, as it rises out of the coffer."""
    c = Canvas(20, 18, 10, 9)
    P = U.PALE
    m = c.shape([(-7, -5), (-3, -6.4), (2, -5.4), (7, -6), (6.4, -1), (7.4, 4), (3, 5), (0, 4), (-4, 5.6), (-7.4, 4), (-6.4, 0)])
    c.lay(m, 4.6 - 0.12 * c.y, P, 0, edge=(2.4, 6))
    for pts in ([(-5, 2), (-2, -1), (1, 0), (4, -3)],): c.line(pts, 2.0, only=m, tones=U.CORAL)
    for (x, y) in ((4, -3), (4, -2), (5, -3), (3, -3), (4, -4)): c.dot(x, y, 3.4, U.JADE)
    return c.done()[0]


def film_frame(p, t, w=480, high=270):
    x, y, f = walker(t, PATH, SWING)
    grown = key(t, (5.6, 1.0), (6.9, 0.0))
    levels = dict(leaf=key(t, (6.6, 0), (8.2, 1)), sun=key(t, (14.2, 0), (15.6, 1)), root=key(t, (20.9, 0), (21.7, 1)))
    fire = (key(t, (12.45, 0), (12.6, 1)), key(t, (13.95, 0), (14.1, 1)))
    needle = key(t, (22.4, 0), (23.6, 1))
    u = t - 22.2
    turn = 1.9 if u < 0 else -0.9 + (2.8) * np.exp(-u * 1.5) * np.cos(u * 5.2)
    things = []
    if grown > 0.05:
        for (tx, ty, k) in ((11, 18, 1), (12, 18, 2), (13, 18, 4)):
            g = min(1, max(0, grown * 1.6 - (13 - tx) * 0.0 - (0.3 if tx == 11 else 0)))
            if g > 0.1: s = M.thicket(k, g); things.append((ty * 16 + 15, s, tx * 16 + 8, ty * 16 + 15, None, True))
    if t < 20.8:
        for k, (dx, dy, how) in enumerate(((0, 13, (13, 9, 8, 0.1, 21)), (-4, 6, (9, 7, 6, 0.6, 22)))): c = M.chunk(*how); things.append((11 * 16 + dy + 3, c, 23 * 16 + 8 + dx, 11 * 16 + dy + 3, None, True))
    opened = t > 29.0
    shake = sum(2.0 * max(0, 1 - (t - a - 0.2) / 0.15) for a, _ in SWING if t >= a + 0.2) + (3.0 * np.exp(-(t - 22.2) * 1.5) if t > 22.2 else 0)
    if opened: things.append((8 * 16 + 40, torn(), 376, int(8 * 16 - 14 - 13 * float(ease((t - 29.2) / 1.0)) - 1.5 * np.sin(t * 2.4)), None, False, 1.0))
    cx = key(t, (0, 376.0), (3.0, 376.0), (5.6, 262.0), (8.2, 262.0), (11.8, 500.0), (15.0, 520.0), (18.8, 376.0), (40, 376.0))
    cy = key(t, (0, 392.0), (3.4, 306.0), (15.5, 290.0), (18.8, 226.0), (21.6, 226.0), (22.4, 268.0), (25.2, 268.0), (28.4, 150.0), (40, 150.0))
    x0, y0 = int(round(cx - w / 2 + shake * np.sin(t * 90))), int(round(cy - high / 2 + shake * np.cos(t * 70)))
    def over(v):
        for a, _ in SWING:
            q = t - a - 0.2
            if 0 <= q < 0.5:
                for k in range(16 if a < 20.5 else 40):
                    an, sp = h(k, 1, int(a * 9)) * 6.28, 30 + 60 * h(k, 2, 3)
                    X, Y = 380 + np.cos(an) * sp * q, 186 + np.sin(an) * sp * q * 0.6 - 60 * q + 170 * q * q
                    i, j = int(X) - v.x0, int(Y) - v.y0
                    if 0 <= i < v.W and 0 <= j < v.H: v.out[j, i] = LAV[3 + k % 4]
        if opened:
            q = t - 29.0
            r = np.hypot(v.xx - 376, (v.yy - 116) * 1.0); a_ = np.arctan2(v.yy - 116, v.xx - 376)
            rays = np.clip(np.sin(a_ * 9 + t * 0.7) * 0.5 + 0.5, 0, 1) * np.clip(1 - r / 62, 0, 1) ** 1.4 * ease(q / 0.6)
            v.out += (np.floor(rays * 6) / 6)[..., None] * np.array([70, 110, 100])
            for k in range(26):
                an, sp = h(k, 5, 1) * 6.28, 14 + 30 * h(k, 6, 1)
                z = (q * (0.5 + 0.5 * h(k, 7, 1)) + h(k, 8, 1)) % 1
                add(v, 376 + np.cos(an) * sp * z, 118 - 34 * z + np.sin(an) * 6, (190, 255, 225), (1 - z) * min(1, q))
        if 0 < t - 22.9 < 1.4:                                                       # the needle comes to rest: one ring of light goes out over the floor
            q = t - 22.9; r = np.hypot(v.xx - HUB[0], v.yy - HUB[1])
            v.out += np.clip(1 - np.abs(r - q * 150) / 5, 0, 1)[..., None] * np.array([90, 170, 150]) * (1 - q / 1.4)
    im = shot(p, t, x0, y0, w, high, (x, y, f), levels, needle, turn=turn, fire=fire, more=things, opened=opened, over=over)
    return im * fades(t, LONG)


if __name__ == "__main__":
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    p = house()
    save(shot(p, 3.0, who=(23.5 * 16, 23.8 * 16, figure(LOOKS[1], "back", None, None))), os.path.join(out, "house.png"), 2)
    if len(sys.argv) > 2: film(lambda t: film_frame(p, t), LONG, os.path.join(out, "house.mp4"), said=SAID)
