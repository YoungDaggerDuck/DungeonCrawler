# Simpler looks for the Moss Mother (22 December 2026, fourth round; the owner: "let's start with a simpler layout and a simpler boss design! And really work on
# getting that 2.5D feel with shading"). The fight is as it was: a mask and two cuffs of stone bind her, her hands come down and stick, she goes under the moss,
# she drinks light, she is freed with the pick. What changed is how much there is to look at:
#
#   - a boss is a body, a face and two hands, and no more. It is told from across the hall by its outline alone;
#   - it is three to four tiles across, so that it lies on the floor's tiles as everything else does;
#   - it is seen from above: most of it is its top, which takes the light; its face is low in it; what is under an edge is in the shade of that edge;
#   - its moss is the game's own grass: those greens, and a lip of blades where one layer ends over the next.
#
# Each is fn(Pose) -> (sheet, what shines). The origin is the middle of its foot; hands are given from there, in pixels, with how high they are off the floor.

import glob
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from glade import *  # noqa: E402,F403
from glade import turf  # noqa: E402

MOSSY = ramp("#122c26", "#1b4730", "#2c6634", "#478636", "#70a838", "#9fc83e", "#cfe85c")                    # from the shade of the trees to the light of the grass
PALE = ramp("#2f2438", "#5a4a64", "#8a7b92", "#b8adba", "#ddd5d4", "#f5efe4", "#fffdf4")                     # the binding stone
DARK = ramp("#0c0a14", "#181320", "#271e31", "#3a2e46")


class Pose:
    """One moment of it. `rise` 0 asleep and 1 up, `sink` 1 wholly under the moss, `cuffs` 0 whole 1 cracked 2 gone, `mask` 0 whole 1 cracked 2 half gone 3 gone."""
    def __init__(self, **k):
        self.rise, self.sink, self.bow = 1.0, 0.0, 0.0
        self.left, self.right = (-38, 4, 0), (38, 4, 0)
        self.cuffs, self.mask, self.eyes, self.light, self.t = (0, 0), 0, "calm", 1.0, 0.0
        self.__dict__.update(k)


def trimmed(c, size):
    """What of a taller canvas lies in the size asked for: what has gone under the floor is drawn, and then left out."""
    out = []
    for q in c.done():
        s = Sheet(size[0], size[1], q.ox, q.oy)
        s.rgb[:], s.on[:] = q.rgb[:size[1]], q.on[:size[1]]
        out.append(s)
    return tuple(out)


def ease(t): t = max(0.0, min(1.0, t)); return t * t * (3 - 2 * t)
def mix(a, b, t): return a + (b - a) * t


def fringe_of(c, mask, tones, seed=0, long=4, tone=None, shade=1.6):
    """Blades hanging from the lower edge of what was just laid, each a pixel or two wide, and their shade on what is below."""
    H, W = mask.shape
    cols = np.nonzero(mask.any(0))[0]
    low = H - 1 - np.argmax(mask[::-1], axis=0)
    add = np.zeros_like(mask)
    for x in cols:
        g = x // 2
        n = int(round(long * (0.25 + 0.75 * h(g, seed, 31)) * (0.55 + 0.45 * ((x % 2) ^ (g % 2)))))
        for d in range(1, n + 1):
            y = low[x] + d
            if y < H: add[y, x] = True
    add &= ~mask
    under = c.on & shifted(add | mask, 0, 2) & ~add & ~mask
    c.tone[under] -= shade
    base = c.tone.copy()
    for x in cols:
        t0 = base[low[x], x] if tone is None else tone
        ys = np.nonzero(add[:, x])[0]
        for i, y in enumerate(ys):
            c.tone[y, x] = max(0.4, t0 + 0.4 - 1.7 * (i + 1) / max(1, len(ys)))
            c.ramp[y, x] = c.of(tones)
            c.shine[y, x] = False
    return add


def moss(c, mask, seed=0, mid=3.2, gain=3.4, flat=1.0, shade=4, dark=1.6, hang=4, least=7, tick=0.7, top=None):
    """
    A layer of moss as the game has grass: lit in broad planes, lightest where it faces up and left, with the small strokes of the grass tile in its light, a lip
    of blades along its lower edge, and the shade it throws on the layer under it.
    """
    s = c.lit(mask, flat)
    t = mid + gain * (s - 0.62)
    if top is not None: t = t + top
    t = tidy(np.clip(t, 0, 6), mask, least)
    n = specks(c.u // 2 * 1.0 + 700, c.v + 700, seed)
    t = np.where((n > 0.86) & (t > 2.4), t + tick, np.where((n < 0.13) & (t > 1.4), t - tick, t))
    c.lay(mask, t, MOSSY, shade, dark, edge=(0.4, 2.6))
    if hang: fringe_of(c, mask, MOSSY, seed + 1, hang)
    return mask


def eye(c, x, y, r, mood, light=1.0, tones=GLOW, side=1):
    """A round light in the dark. calm: whole; cross: its top cut off aslant toward the middle; shut: a line; glad: a bow."""
    if mood == "off": return
    if mood == "shut":
        for i in range(-int(r), int(r) + 1): c.dot(x + i, y + 1 - (abs(i) == int(r)), 3.0 * light, tones, light > 0.4)
        return
    if mood == "glad":
        for i in range(-int(r), int(r) + 1):
            for d in (0, 1): c.dot(x + i, y - 1 + d + round(0.22 * i * i), 4.4 * light, tones, True)
        return
    m = c.disc(x, y, r + 0.3, r + 0.5)
    if mood == "cross": m &= c.y > y - r * 0.35 - (c.x - x) * side * 0.55
    c.lay(m, 4.6 * light - 1.1 * np.hypot(c.x - x + 0.7, c.y - y + 0.7) / r, tones, 0, shine=True)
    c.dot(x - r * 0.4, y - r * 0.35, 5 * light, tones, True)


def plate(c, x, y, p, w=17.0, high=10.5, holes=7.4, r=3.9):
    """Its mask, the plainest there could be: a broad low shield of pale stone, as a face is that is seen from above, with two round holes and the lock between them."""
    if p.mask >= 3: return None
    lit_ = p.eyes != "off"
    G = AMBER if p.eyes == "cross" else GLOW
    keep = np.ones((c.H, c.W), bool)
    if p.mask == 2: keep = c.x - x < 1.0 + 1.6 * np.sign(np.sin((c.y - y) * 0.9)) + 1.2 * np.sin((c.y - y) * 0.4)
    m = c.shape(moved(mirrored([(0, -1.10), (0.52, -1.06), (0.94, -0.58), (1.0, 0.12), (0.78, 0.78), (0.34, 1.02), (0, 1.06)]), x, y, w, high)) & keep
    mass(c, m, PALE, 4.5, 1.6, 2.0, shade=4, dark=1.8, least=6, edge=(0.8, 6.2))
    c.tone[m & (c.y < y - high * 0.80)] = 5.8                                   # its upper edge, turned to the sky
    for s in (-1, 1):
        hole = c.disc(x + s * holes, y + 0.6, r, r) & keep
        if not hole.any(): continue
        ring_ = c.disc(x + s * holes, y + 0.6, r + 1.3, r + 1.2) & m & ~hole
        c.tone[ring_] = np.where((c.x - x - s * holes) + (c.y - y) > 0, 6.0, 2.6)[ring_]
        c.lay(hole, 0.6, DARK, 0)
        if lit_: eye(c, x + s * holes, y + 1.0, r - 1.3, p.eyes, p.light, G, s)
    gem = c.shape([(x, y - high * 0.62, "c"), (x + 2.8, y - high * 0.22, "c"), (x, y + high * 0.20, "c"), (x - 2.8, y - high * 0.22, "c")]) & keep
    if gem.any(): c.lay(gem, np.where(c.x < x, 4.2, 2.6) - (0 if lit_ else 2.2), G if lit_ else GLOW, 1, shine=lit_)
    if p.mask >= 1:
        for q in ([(3, -11), (5, -6), (2, -1), (5, 4), (3, 11)], [(-16, 2), (-9, 7), (-5, 11)]): c.line([(x + a_, y + b_) for a_, b_ in q], tone=0.3, only=m)
    return m


def mass(c, mask, tones, mid=4.0, gain=2.4, up=1.6, flat=0.9, shade=4, dark=1.6, least=7, edge=(0.6, None), right=0.9, bump=None):
    """
    A part as it is seen from above: what of it faces up is lightest and what faces us is darker, so it deepens from its top to its foot (`up`), and from the side
    the light is on to the other (`right`). In whole planes. Its upper left edge catches the light.
    """
    ys, xs = np.nonzero(mask)
    if len(ys) == 0: return mask
    y0, y1, x0, x1 = ys.min(), ys.max(), xs.min(), xs.max()
    Y, X = np.mgrid[0:c.H, 0:c.W]
    v, u = (Y - y0) / max(1, y1 - y0), (X - x0) / max(1, x1 - x0)
    t = mid + gain * (c.lit(mask, flat, bump) - 0.62) + up * (0.45 - v) - right * np.maximum(0, u - 0.45)
    t = tidy(np.clip(t, 0, len(tones) - 1), mask, least)
    c.lay(mask, t, tones, shade, dark, edge=None)
    lit_ = edge[1] if edge[1] is not None else min(len(tones) - 1, mid + 2.4)
    r = rim(mask)
    facing = (mask & ~shifted(mask, 1, 1)) & r
    c.tone[r] = np.maximum(edge[0], c.tone[r] - 1.6)
    c.tone[facing] = np.minimum(lit_, c.tone[facing] + 2.4)
    return mask


# ------------------------------------------------------------------------------------------------------------ 1  the great keeper

def lamp(c, x, y, p):
    """
    Its lamp, in copper as the small ones' are, and the third stone that binds it: a plate shut over the light, a sign cut through it. `p.mask` says how far the
    plate is broken; when it is gone the lamp burns gold again.
    """
    open_, a = p.mask >= 3, p.light if p.eyes != "off" else 0.0
    G = FLAME if open_ else AMBER if p.eyes == "cross" else GLOW
    ring_ = c.disc(x, y - 16.5, 4.4, 3.2) & ~c.disc(x, y - 16.3, 2.4, 1.5); c.lay(ring_, np.where(c.x < x, 4, 2), COPPER, 2, 1.2)
    frame_ = c.shape(moved(mirrored([(0, -13.4), (7.2, -12.4), (9.6, -5), (8.6, 5.6), (6.4, 8), (0, 8.6)]), x, y))
    c.lay(frame_, 1.6, COPPER, 4, 1.8, edge=(0.4, 3.0))
    glass = c.shape(moved(mirrored([(0, -10), (5.4, -9.4), (7.2, -4.4), (6.4, 4), (4.6, 5.8), (0, 6)]), x, y))
    c.lay(glass, 0.4, DARK, 0)
    if a > 0.05:
        d = np.hypot((c.x - x) / 7.0, (c.y - y + 1.5) / 8.4)
        c.lay(glass, np.clip(5.4 * a - 2.8 * d, 0.6, 5), G, 0, shine=True)
        if open_:
            for q in (-3, 3): c.lay(glass & (np.abs(c.x - x - q) < 0.6), 1.6, COPPER, 0)
    if p.mask < 3:
        keep = np.ones((c.H, c.W), bool) if p.mask < 2 else c.x - x < 0.6 + 1.8 * np.sign(np.sin((c.y - y) * 0.9 + 1))
        m = c.shape(moved(mirrored([(0, -10), (4.6, -9.4), (5.8, -4.6), (5.4, 4.0), (4.4, 5.4), (0, 5.8)]), x, y)) & keep
        mass(c, m, PALE, 4.7, 1.6, 1.8, shade=2, dark=1.4, least=4)
        for v in range(-6, 7):                                                # the leaf of the lock, cut through it
            for u in range(-4, 5):
                if sign(0, u, v * 0.95) and keep[c.oy + int(y) - 2 + v, c.ox + int(x) + u]: c.dot(x + u, y - 2 + v, 3.6 * a if a > 0.2 else 1.0, G if a > 0.2 else PALE, a > 0.2)
        if p.mask == 1: c.line([(x + 3, y - 12), (x + 1, y - 7), (x + 5, y - 3), (x + 2, y + 2), (x + 4, y + 7)], tone=0.2, only=m); c.line([(x - 8, y - 2), (x - 4, y), (x - 5, y + 4)], tone=0.2, only=m)
    cap = c.shape(moved(mirrored([(0, -15), (5.6, -14.4), (9.4, -11.6), (8.6, -10), (0, -9.4)]), x, y)); mass(c, cap, COPPER, 3.4, 1.4, 1.4, shade=1, least=3)
    foot = c.shape(moved(mirrored([(0, 6), (7.4, 5.4), (8.2, 7.6), (5.4, 9.8), (0, 10.2)]), x, y)); mass(c, foot, COPPER, 2.8, 1.4, 1.4, shade=2, least=3)


def ring_back(c, x, y, r, high, state):
    """The far side of a cuff, drawn before the arm that goes down into it."""
    if state >= 2: return
    top = c.shape([(x - r, y - high * 0.46), (x - r * 0.6, y - high * 0.84), (x, y - high * 0.96), (x + r * 0.6, y - high * 0.84), (x + r, y - high * 0.46), (x + r * 0.6, y - high * 0.10), (x, y + high * 0.02), (x - r * 0.6, y - high * 0.10)])
    c.lay(top, 5.5 - 1.3 * np.clip((c.x - x) / r, -1, 1), PALE, 3, 1.4, edge=(1.4, 5.8))


def ring_front(c, x, y, r, high, state, light=1.0):
    """The near side of it: a thick band of the pale stone with a groove cut round it, and light in the groove."""
    if state >= 2: return
    u = (c.x - x) / r
    m = c.shape([(x - r, y - high * 0.46), (x - r * 1.02, y + high * 0.40), (x - r * 0.6, y + high * 0.78), (x, y + high * 0.92), (x + r * 0.6, y + high * 0.78), (x + r * 1.02, y + high * 0.40), (x + r, y - high * 0.46), (x + r * 0.6, y - high * 0.12), (x, y + high * 0.02), (x - r * 0.6, y - high * 0.12)])
    c.lay(m, 4.6 - 1.8 * np.clip(u, -1, 1) - 1.6 * np.clip(np.abs(u) - 0.7, 0, 1) * 2, PALE, 3, 1.7, edge=(0.8, 6.0))
    for q in range(-int(r) + 1, int(r)):
        gy = y + high * (0.50 - 0.42 * (q / r) ** 2)
        if state == 1 and (q in (-4, -3, 5)): continue
        c.dot(x + q, gy, (4.2 - 1.2 * abs(q) / r) * light if light > 0.3 else 1.0, GLOW if light > 0.3 else PALE, light > 0.3)
        c.dot(x + q, gy + 1, 5.6 - 1.6 * max(0, q / r) if state < 2 else 4, PALE)
    if state == 1:
        for q in (-0.32, 0.48): c.line([(x + q * r, y - high * 0.5), (x + q * r + 1.6, y), (x + q * r - 1, y + high * 0.36), (x + q * r + 1, y + high * 0.9)], tone=0.2, only=m)


def keeper_arm(c, x, y, z, side, state, sh, light=1.0, tones=LAV):
    """
    A sleeve from the shoulder `sh` down to a wrist, a cuff of pale stone round that, and a hand of stone a tile and a half across, palm down: its back takes the
    light, four fingers bend to the floor, the thumb lies toward the body.
    """
    Y = y - z
    wx, wy = x, Y - 12
    el = ((sh[0] + wx) / 2 + side * mix(5, 2, min(1, abs(z) / 40)), min((sh[1] + wy) / 2, sh[1] + 4) - z * 0.1)
    line, ws = limb_line([(*sh, 20), (*el, 19), (wx, wy - 3, 17)])
    ring_back(c, wx, wy, 11, 10, state)
    arm = c.solid(limb_outline(line, ws))
    mass(c, arm, tones, 4.3 if side < 0 else 3.5, 2.4, 2.2, shade=4, dark=1.7, least=7, right=1.2)
    at = lambda pts, flip=False: c.shape(moved(pts, x, Y, flip=flip))
    for k, (dx, w, n) in enumerate(((-9.0, 5.6, 4.0), (-3.1, 5.8, 6.4), (3.1, 5.8, 6.4), (9.0, 5.6, 3.8))):
        q = at([(dx - w / 2, -6, "c"), (dx + w / 2, -6, "c"), (dx + w / 2, n - 2.6), (dx + w * 0.24, n), (dx - w * 0.24, n), (dx - w / 2, n - 2.6)])
        c.lay(q, np.select([c.y < Y - 2.4, c.y < Y + 0.6, c.y < Y + n - 2.4], [5.6, 4.6, 3.6], 2.4) - 0.46 * k + 0.5 * (c.x < x + dx - w * 0.2) - 0.9 * (c.x > x + dx + w * 0.26), tones, 2, 1.2)
        c.tone[q & rim(q) & (c.y > Y - 1)] -= 0.9
    for dx in (-6.1, 0, 6.1):
        for d in range(8): c.dot(x + dx, Y - 4 + d, 0.6)
    th = at([(8, -9), (12.8, -8), (15.6, -3), (15, 1.4), (12, 2.2), (9.4, -1.4)], side > 0); mass(c, th, tones, 5.0 if side > 0 else 3.4, 1.2, 1.8, shade=2, dark=1.5, least=3)
    back = at([(-9.4, -13), (0, -14.4), (9.4, -13), (12, -8.4), (11.4, -4.6), (0, -3.6), (-11.4, -4.6), (-12, -8.4)])
    c.lay(back, 5.9 - 1.5 * np.clip((c.x - x + 3) / 12, 0, 1) - 0.6 * (c.y > Y - 6.4), tones, 2, 1.4)
    c.tone[back & rim(back) & (c.y > Y - 7)] -= 1.6
    ring_front(c, wx, wy, 11, 10, state, light)


def grassy(c, mask, seed=0, hang=4):
    """A cap of the game's own grass on what lies open to the sky, its tile's tones, falling into shade as the stone under it turns away."""
    turf(c, mask, seed, hang=hang, slope=1.0)


def great_keeper(p, size=(130, 130), origin=(65, 108), tones=LAV):
    """
    The two at the altar are its likeness, cut small. Asleep it is one more statue, grown over, its eyes and its lamp dark. It has no legs and no arms: a robe that
    stands on the floor, a hood, two hands beside it, and a lamp that somebody shut.
    """
    c = Canvas(size[0], size[1] + 70, *origin)
    r = ease(p.rise)
    down = round(mix(7, 0, r) + p.sink * 48)
    br = round(np.sin(p.t * 1.7) * 0.6 * r)
    lean = round(p.bow * 10 + mix(5, 0, r))                                     # its head sinks forward
    hy = down - br + lean
    robe = c.shape(moved(mirrored([(0, -40), (16, -38), (27, -30), (32, -17), (33.4, -5), (32, 1), (17, 4), (0, 5)]), 0, down))
    u = c.x / np.maximum(0.4, 1 + 0.010 * (c.y - down))                                       # folds that open a little toward the hem
    t = np.select([u < -27, u < -21, u < -14, u < -7, u < 9, u < 16, u < 22, u < 28], [4.6, 3.4, 4.4, 3.2, 3.6, 2.4, 3.2, 1.9], 2.4)
    c.lay(robe, t - 0.9 * (c.y > down - 2.4), tones, 0)
    c.tone[robe & rim(robe) & (c.y > down - 2)] = 0.8
    cape = c.shape(moved([(-18, -48), (18, -48), (29, -40), (35, -27), (33, -18), (20, -14), (0, -11.6), (-20, -14), (-33, -18), (-35, -27), (-29, -40)], 0, down))
    th = np.arctan2(c.y - down + 47, c.x) / np.pi                                # 1 at the left, a half straight down, 0 at the right
    k = np.floor(np.clip(th, 0, 0.999) * 9)
    t = 1.9 + 3.7 * (k + 0.5) / 9 + 0.5 * (k % 2)
    c.lay(cape, t - 0.8 * (c.y > down - 18.5 - 0.0052 * c.x * c.x + 4), tones, 5, 1.9)
    c.tone[cape & rim(cape) & (c.y > down - 24)] -= 1.3
    c.tone[cape & rim(cape) & (c.x < 0) & (c.y < down - 24)] = 6.4
    hood = c.shape(moved([(3, -91), (12, -88), (21, -77), (26, -61), (25, -45), (17, -34), (0, -29.4), (-17, -34), (-25, -45), (-26, -61), (-20, -78), (-8, -90)], 0, hy))
    mass(c, hood, tones, 4.8, 3.0, 2.0, shade=8, dark=2.0, least=10, right=1.3)
    for pts in ([(-7, -84), (-14, -72), (-19, -58)], [(9, -84), (16, -71), (20, -57)]): c.line([(u, v + hy) for u, v in pts], by=-1.2, only=hood & ~rim(hood))
    hole = c.shape(moved(mirrored([(0, -69), (8, -67), (15.4, -58), (16.4, -47), (11, -37.6), (0, -34.4)]), 0, hy))
    lip = (cv2.dilate(hole.astype(np.uint8), np.ones((3, 3), np.uint8), iterations=2) > 0) & hood & ~hole
    c.tone[lip] = np.select([(c.x < 6) & (c.y < hy - 50), c.x < 2], [7, 5.4], 3.4)[lip]
    c.lay(hole, 0.0, tones, 0)
    c.tone[hole & (c.y > hy - 41.4)] = 0.9
    G = FLAME if p.mask >= 3 else AMBER if p.eyes == "cross" else GLOW
    for s in (-1, 1): eye(c, s * 6.4, hy - 48.6, 3.0, "glad" if p.eyes == "soft" else p.eyes, p.light, G, s)
    if p.eyes == "off":
        for s in (-1, 1):
            for i in range(-3, 4): c.dot(s * 6.4 + i, hy - 47.6 - (abs(i) == 3), 1.8)
    lamp(c, 0, down - 11 + lean // 3, p)
    # the grass has come up over what of it is open to the sky
    grassy(c, c.shape(moved([(3, -92), (12, -89), (19.6, -80), (24, -69), (17, -73), (9, -78), (0, -78.6), (-8, -75), (-15, -68), (-23.6, -60), (-24.6, -70), (-19, -82), (-8, -91)], 0, hy)) & c.on, 21, 5)
    if p.sink > 0: earth_over(c, p, 3)
    for hand, s, st in ((p.left, -1, p.cuffs[0]), (p.right, 1, p.cuffs[1])):
        if hand is not None: keeper_arm(c, *hand, s, st, (s * 25, down - 31), p.light if p.eyes != "off" else 0.0, tones)
    return trimmed(c, size)


# ------------------------------------------------------------------------------------------------------------ what they share where they meet the floor

def earth_over(c, p, y0, wide=40.0):
    """What is under the floor is not seen; along the line where it goes in, moss with the game's own small flowers in it has crept up while it slept."""
    line = y0 - (c.x / wide) ** 2 * 6
    g = c.y > line
    near = c.on & ~g & (c.y > line - 6)
    c.ramp[g] = -1; c.shine[g] = False
    grown = max((1 - ease(p.rise)) if p.sink <= 0 else 0.0, 0.5 * min(1.0, p.sink * 3))
    cols = np.nonzero(near.any(0))[0]
    if grown < 0.12 or len(cols) < 6: return
    x0, x1 = cols[0] - c.ox - 3, cols[-1] - c.ox + 3
    n = field(c.x + 70, c.y * 0 + 9, 8.0, 5)
    ends = np.clip(np.minimum(c.x - x0, x1 - c.x) / 9, 0, 1)
    band = (c.x > x0) & (c.x < x1) & (c.y > line - (2 + 7 * n) * grown * ends) & (c.y < line + 2.5 * ends * grown + 1)
    if band.any(): moss(c, band, 8, mid=3.6, gain=2.6, shade=2, hang=3, least=4)


# ------------------------------------------------------------------------------------------------------------ 2  the mother of the moss slimes

SLIMY = ramp("#1f5a4c", "#2f8a5e", "#4fb873", "#90e08e", "#e8ffc6", "#74e6cc")                          # the moss slime's own, as the owner chose it: edge, shade, body, light, gloss, rim


def onto(c, sheet, x, y, tones_of=None):
    """A sheet painted elsewhere, laid on this picture with its origin at (x, y)."""
    ys, xs = np.nonzero(sheet.on)
    cols = {}
    for Y, X in zip(ys, xs):
        k = tuple(int(v) for v in sheet.rgb[Y, X])
        cols.setdefault(k, []).append((Y, X))
    for k, px in cols.items():
        r = [np.array(k, float)] * 7
        i = c.of(r)
        for Y, X in px:
            V, U = Y - sheet.oy + int(y) + c.oy, X - sheet.ox + int(x) + c.ox
            if 0 <= V < c.H and 0 <= U < c.W: c.ramp[V, U], c.tone[V, U], c.shine[V, U] = i, 3, False


def mother_slime(p, size=(130, 130), origin=(65, 108)):
    """
    A moss slime four tiles across, its young looking out of it. The mask is pressed into the front of it; its hands are two of its own kind, a cuff round each. Under
    the moss it is a puddle with two lights in it. What light it drinks can be seen inside it.
    """
    from slimes import slime
    c = Canvas(size[0], size[1] + 40, *origin)
    r, b = ease(p.rise), np.sin(p.t * 2.0)
    flat = max(1 - r, p.sink)
    w, hi = round(mix(62, 74, flat) + 2 * b), max(8, round(mix(48, 17, flat) - 2 * b - p.bow * 8))
    onto(c, slime("moss", w=w, high=hi, facing="back"), 0, 2)
    y = -hi * 0.40 + 2 + p.bow * 4
    if flat < 0.6 or p.eyes != "off":
        if p.mask >= 2 and flat < 0.5:
            for s in ((1,) if p.mask == 2 else (-1, 1)):
                if p.eyes == "soft":
                    for i in range(-4, 5): c.dot(s * 11 + i, y - 1 + round(0.13 * i * i), 0, DARK); c.dot(s * 11 + i, y - 2 + round(0.13 * i * i), 0, DARK)
                else:
                    e = c.disc(s * 11, y, 3.4, 4.6); c.lay(e, 1, DARK, 0); c.dot(s * 11 - 1, y - 3, 6, PALE); c.dot(s * 11, y - 3, 6, PALE); c.dot(s * 11 - 1, y - 2, 6, PALE)
            if p.mask >= 3: c.line([(-3, y + 6), (0, y + 8), (3, y + 6)], tone=0, only=c.on, tones=DARK)
        plate(c, 0, y, p, 20, min(12.5, hi * 0.34), 9.0, min(4.6, hi * 0.16))
    elif p.mask < 3: plate(c, 0, -5, p, 20, 6.0, 9.0, 3.0)
    for hand, s, st in ((p.left, -1, p.cuffs[0]), (p.right, 1, p.cuffs[1])):
        if hand is None: continue
        X, Y, Z = hand
        onto(c, slime("moss", w=22, high=15, facing="back", bare=True), X, Y - Z + 1)
        ring_front(c, X, Y - Z - 5.5, 11.4, 8.4, st, p.light if p.eyes != "off" else 0.0)
    return trimmed(c, size)


# ------------------------------------------------------------------------------------------------------------ 3  the oldest mossback

SHELLY = ramp("#143a34", "#1c5a3c", "#2b7a40", "#469a40", "#74b83e", "#a6d244", "#d6ee6a")                  # the little ones' green
UNDER = ramp("#1c0f1a", "#341a26", "#522a30", "#74403a", "#9a5c48", "#c48660")                              # and their dark underside


def old_mossback(p, size=(130, 130), origin=(65, 108)):
    """
    A mossback as old as the temple, five tiles across: the small ones' domed back, and glowcaps have come up on it; under its edge a dark face and two broad feet,
    which are its hands. Asleep it has drawn both in, and is a hill.
    """
    c = Canvas(size[0], size[1] + 50, *origin)
    r, br = ease(p.rise), round(np.sin(p.t * 1.7) * 0.6)
    down = round(mix(15, 0, r) + p.sink * 17)
    lift = round(mix(0, 4, r)) - round(p.bow * 3)
    under = c.shape(moved(mirrored([(0, -26), (20, -26), (31, -18), (30, -5), (20, 0), (0, 1)]), 0, down))
    mass(c, under, UNDER, 2.4, 1.6, 1.4, shade=0, least=8)
    c.anchor(0, down)
    shell = c.shape(moved(mirrored([(0, -62), (17, -60), (31, -49), (39, -31), (40, -17), (35, -11), (20, -7), (0, -5.4)]), 0, down - lift - br))
    s_ = c.lit(shell, 1.0)
    t = 3.3 + 3.2 * (s_ - 0.62) + 1.8 * np.clip((-26 + down - lift - c.y) / 40, -0.8, 0.8)
    L = [(-14, -48, 13), (12, -50, 12), (-26, -32, 12), (0, -36, 13), (25, -34, 11), (-14, -20, 12), (13, -21, 12), (30, -20, 9), (-32, -19, 9)]
    for (x, y, q) in L:                                                       # the lumps of its back, each with its own light
        d = np.hypot((c.x - x) / q, (c.y - y - down + lift) / (q * 0.86))
        t = np.where(d < 1, t + 1.0 * np.clip(0.75 - np.hypot((c.x - x) / q + 0.3, (c.y - y - down + lift) / q + 0.36), -0.5, 0.6), t)
        t = np.where((d >= 1) & (d < 1.16) & (c.y > y + down - lift), t - 0.55, t)
    c.lay(shell, tidy(np.clip(t, 0, 6), shell, 6), SHELLY, 7, 2.2, edge=(0.3, 3.4))
    fringe_of(c, shell, SHELLY, 4, 5)
    for k, (x, y) in enumerate(((-15, -50), (17, -45), (2, -58))):
        for f, glow in ((k, False), (k, True)):
            path = [q for q in glob.glob(os.path.join(REPO, "build", "shots", "sprites", "glowcap-%d%s.*.png" % (f, "-glow" if glow else "")))]
            if not path: continue
            ox, oy = (int(v) for v in os.path.basename(path[0]).split(".")[1:3])
            sp = Glade.sprite(path[0], ox, oy)
            onto(c, sp, x, y + down - lift - br + 3)
            if glow and p.light > 0.3:
                ys, xs = np.nonzero(sp.on)
                for Y, X in zip(ys, xs): c.shine[Y - sp.oy + y + down - lift - br + 3 + c.oy, X - sp.ox + x + c.ox] = True
    # its face, out from under the edge
    hy = round(down - 7 + mix(-6, 3, r) + p.bow * 5)
    if r > 0.15 or p.sink > 0:
        head = c.shape(moved(mirrored([(0, -14), (12, -13), (19, -6), (18, 3), (10, 8), (0, 9)]), 0, hy))
        head &= ~shell | (c.y > down - lift - 9)
        mass(c, head, UNDER, 3.0, 2.0, 1.6, shade=3, dark=1.6, least=6)
        if p.mask >= 2:
            for s in ((1,) if p.mask == 2 else (-1, 1)):
                if p.eyes == "soft":
                    for i in range(-3, 4): c.dot(s * 8 + i, hy - 3 + round(0.2 * i * i), 4, AMBER, True)
                else: eye(c, s * 8, hy - 2, 3.0, p.eyes, p.light, AMBER, s)
            if p.mask >= 3: c.line([(-3, hy + 4), (0, hy + 5.4), (3, hy + 4)], tone=0.4, only=head)
        plate(c, 0, hy - 3, p, 18.5, 11, 8.0, 4.0)
        lipped = c.on & (c.y > down - lift - 10) & (c.y < down - lift - 4) & (np.abs(c.x) < 19) & shifted(shell, 0, 5) & ~shell; c.tone[lipped] -= 1.2
    if p.sink > 0 or r < 0.9: earth_over(c, p, 3, 60.0)
    for hand, s, st in ((p.left, -1, p.cuffs[0]), (p.right, 1, p.cuffs[1])):
        if hand is None: continue
        X, Y, Z = hand
        Y = Y - Z
        ring_back(c, X, Y - 9, 11.5, 9, st)
        leg = c.shape([(X - 9, Y - 16), (X + 9, Y - 16), (X + 11, Y - 6), (X + 12.4, Y + 1), (X + 7, Y + 4), (X, Y + 4.6), (X - 7, Y + 4), (X - 12.4, Y + 1), (X - 11, Y - 6)])
        mass(c, leg, UNDER, 3.2, 2.0, 2.2, shade=3, dark=1.6, least=5)
        for q in (-7.4, 0, 7.4):
            t_ = c.shape([(X + q - 2.6, Y + 1), (X + q, Y - 0.6), (X + q + 2.6, Y + 1), (X + q + 1.6, Y + 5.6), (X + q - 1.6, Y + 5.6)]); c.lay(t_, 4.6 - (c.x > X + q) * 1.4, PALE, 1, 1, edge=(1.4, 5.6))
        ring_front(c, X, Y - 9, 11.5, 9, st, p.light if p.eyes != "off" else 0.0)
    return trimmed(c, size)


# ------------------------------------------------------------------------------------------------------------ 4  the stone that wakes

def waking_stone(p, size=(130, 130), origin=(65, 108)):
    """
    A block of the temple three tiles by two, with grass come up on it, that opens its eyes. Its hands are blocks a tile across. Everything about it lies on the
    floor's own squares, and where a hand will fall is one square of shade.
    """
    c = Canvas(size[0], size[1] + 60, *origin)
    r, br = ease(p.rise), round(np.sin(p.t * 1.7) * 0.6)
    down = round(mix(12, 0, r) + p.sink * 13)
    up_ = down - br + round(p.bow * 6)
    top, face = block(c, -27, 27, up_, 36, 30, LAV, 4.4)
    for (x0, x1, y) in ((-27, 27, -20), (-27, 27, -9)):                       # courses, so that it is masonry and not one stone
        c.line([(x0, up_ + y), (x1, up_ + y)], by=-1.3, only=face); c.line([(x0, up_ + y + 1), (x1, up_ + y + 1)], by=0.7, only=face)
    for (x, y0, y1) in ((-15, -30, -20), (14, -30, -20), (-21, -9, 0), (-6, -9, 0), (9, -9, 0), (20, -9, 0)):
        c.line([(x, up_ + y0), (x, up_ + y1)], by=-1.3, only=face); c.line([(x + 1, up_ + y0), (x + 1, up_ + y1)], by=0.7, only=face)
    turf(c, top, 3, hang=6)
    path = glob.glob(os.path.join(REPO, "build", "shots", "stages", "glade", "thing-*.5.17.png"))
    if path:                                                                  # one of the game's own white flowers on it
        sp = Glade.sprite(path[0], 5, 17)
        onto(c, sp, -15, up_ - 40)
    brow = (np.abs(c.x) < 21) & (c.y >= up_ - 25) & (c.y < up_ - 5)
    c.lay(brow, 0.6, LAV, 0)
    if p.mask >= 2:
        for s in ((1,) if p.mask == 2 else (-1, 1)): eye(c, s * 9, up_ - 15, 3.6, "glad" if p.eyes == "soft" else p.eyes, p.light, FLAME if p.eyes == "soft" else AMBER, s)
    if p.mask < 3:
        keep = np.ones((c.H, c.W), bool) if p.mask < 2 else c.x < 1.0 + 1.8 * np.sign(np.sin((c.y - up_) * 0.8))
        m = (np.abs(c.x + 0.5) < 20) & (c.y >= up_ - 25) & (c.y < up_ - 5) & keep
        c.lay(m, 4.6 - 1.2 * np.clip(c.x / 20, 0, 1) - 0.7 * (c.y > up_ - 12), PALE, 3, 1.8, edge=(1.0, 6.0))
        for s in (-1, 1):
            h_ = (np.abs(c.x - s * 9.5 + 0.0) < 4.6) & (np.abs(c.y - up_ + 15) < 4.6) & keep
            c.lay(h_, 0.6, DARK, 0)
            c.tone[m & ((np.abs(c.x - s * 9.5) < 5.6) & (np.abs(c.y - up_ + 15) < 5.6)) & ~h_ & keep] = 2.8
            if p.eyes != "off" and h_.any(): eye(c, s * 9.5, up_ - 15, 3.0, p.eyes, p.light, AMBER if p.eyes == "cross" else GLOW, s)
        if p.mask == 1: c.line([(3, up_ - 26), (6, up_ - 20), (2, up_ - 14), (5, up_ - 5)], tone=0.2, only=m); c.line([(-20, up_ - 11), (-12, up_ - 7), (-8, up_ - 5)], tone=0.2, only=m)
    if p.sink > 0: earth_over(c, p, 3, 50.0)
    for hand, s, st in ((p.left, -1, p.cuffs[0]), (p.right, 1, p.cuffs[1])):
        if hand is None: continue
        X, Y, Z = hand
        X = X + s * 2
        t2, f2 = block(c, X - 9, X + 9, Y - Z + 2, 15, 14, LAV, 4.8)
        for q in (-4.5, 0, 4.5): c.line([(X + q, Y - Z - 6), (X + q, Y - Z + 2)], tone=0.8, only=f2)
        if st < 2:
            band = f2 & (c.y < Y - Z - 6.5)
            band |= (np.abs(c.x - X + 0.5) < 10) & (c.y >= Y - Z - 12) & (c.y < Y - Z - 6)
            c.lay(band, 4.6 - 1.5 * np.clip((c.x - X) / 9, -0.4, 1), PALE, 2, 1.5, edge=(0.8, 5.8))
            g = band & (np.abs(c.y - Y + Z + 9) < 0.6) & (np.abs(c.x - X + 0.5) < 8)
            if st == 1: g &= (np.abs(c.x - X + 3) > 1.2) & (np.abs(c.x - X - 4) > 1.2)
            L_ = p.light if p.eyes != "off" else 0.0
            c.lay(g, 4.0 * L_ if L_ > 0.3 else 1.0, GLOW if L_ > 0.3 else PALE, 0, shine=L_ > 0.3)
            if st == 1: c.line([(X - 4, Y - Z - 12), (X - 2, Y - Z - 9), (X - 4, Y - Z - 6)], tone=0.2, only=band); c.line([(X + 5, Y - Z - 12), (X + 3, Y - Z - 9), (X + 5, Y - Z - 6)], tone=0.2, only=band)
    return trimmed(c, size)
