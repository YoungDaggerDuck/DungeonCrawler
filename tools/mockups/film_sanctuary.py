# The fight with the waking stone, in the temple of the fifth round (22 December 2026). The fight is the one the owner loves (docs/work/m18-tiles/temple-fight.md); the boss
# is their choice of the four; the hall is sanctuary.py. A mock-up: nothing of it is in the game yet. Everything goes by tiles:
#
#   1  its hands     a sign burns on a hand, one square of shade follows you, and the hand falls on that tile and sticks: mine the stone cuff off it. The slab breaks, moss grows.
#   2  its moss      it sinks, and slides wherever moss grows. Moss draws back from torches: strand it, and mine the mask.
#   3  its hunger    it drinks every light. Where two signs of the lock flash, the floor's own blocks shoot up between them, tile by tile. It comes for a torch: be there.
#   4  free          the mask breaks. The light comes back, and the moss is in flower.
#
#   tools/check.sh --plain StageShots && python3 -I tools/mockups/film_sanctuary.py [out.mp4] [first last [step]]      (about two minutes on two cores)

import functools
import glob
import os
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
os.chdir(os.path.dirname(os.path.dirname(HERE)))
sys.path.insert(0, HERE)
import multiprocessing as mp  # noqa: E402

from PIL import ImageDraw, ImageFont  # noqa: E402
from filmcraft import burst, drawn, ease, key, line, mix, puff, since  # noqa: E402
from look_player import LOOKS, figure, tool  # noqa: E402
from sanctuary import *  # noqa: E402,F403
from sanctuary import CX, CY, HOME, RING, lights, moss_floor, sanctuary, whole  # noqa: E402
from stagecraft import flipped  # noqa: E402
from waking_stone import PALE, Pose, hand, stone  # noqa: E402

FPS, LONG = 20, 52.0
VW, VH, ZOOM = 480, 270, 3
HX, HY = HOME
WARM_, TEAL_, GOLD_ = (1.18, 0.82, 0.50), (0.42, 1.02, 0.92), (1.2, 0.74, 0.30)
FONT = os.path.join("assets", "fonts", "Tiny5.ttf")
at_tile = lambda x, y: (x * 16 + 8, y * 16 + 14)                                 # where a thing stands on a tile

# ---- what happens, and when ----

WALK = [(0, (328, 446)), (3.6, (328, 322)), (6.95, (328, 322)), (7.4, (328, 330)), (7.9, (328, 330)), (8.9, (376, 306)), (9.72, (376, 306)), (10.06, (410, 305)), (10.5, (410, 305)), (10.8, (394, 304)),
        (12.25, (394, 304)), (13.5, (280, 306)), (13.92, (280, 306)), (14.25, (326, 312)), (15.12, (326, 312)), (15.46, (290, 308)), (15.65, (290, 308)), (15.9, (310, 304)), (17.4, (310, 304)), (18.3, (303, 263)),
        (20.1, (303, 263)), (20.7, (316, 324)), (22.5, (316, 324)), (23.3, (370, 320)), (23.8, (370, 320)), (24.55, (424, 266)), (25.1, (398, 212)), (25.5, (356, 226)), (26.3, (344, 244)), (26.7, (344, 244)),
        (27.3, (312, 230)), (27.7, (312, 236)), (28.4, (272, 290)), (28.8, (276, 296)), (29.6, (372, 318)), (30.3, (372, 318)), (30.9, (357, 286)), (32.5, (357, 286)), (33.1, (352, 324)), (35.9, (352, 324)),
        (36.4, (326, 302)), (36.9, (326, 302)), (37.5, (242, 298)), (38.2, (242, 298)), (38.7, (302, 286)), (39.0, (302, 286)), (39.5, (296, 322)), (40.4, (296, 322)), (41.0, (346, 330)), (41.7, (346, 312)), (42.1, (340, 304)),
        (43.7, (340, 304)), (44.5, (344, 322)), (60, (344, 322))]
SWINGS = [(10.95, -1), (11.4, -1), (11.85, -1), (16.05, 1), (16.5, 1), (16.95, 1), (18.6, 1), (19.05, 1), (19.5, 1), (31.05, -1), (31.5, -1), (31.95, -1), (42.2, -1), (42.65, -1), (43.1, -1)]
HIT = 0.2                                                             # how long after a swing begins its blow lands
SLAMS = [(10.1, (23, 18), 1), (14.25, (17, 18), 0), (15.5, (20, 18), 0)]        # when, on which tile, which hand
TORCHES = [(26.5, (22, 14)), (27.6, (18, 14)), (28.7, (18, 18)), (29.8, (22, 18)), (40.3, (19, 19))]
WAVES = [(36.5, 37.4, 38.5, [(16, 14), (17, 15), (18, 16), (19, 17), (20, 18), (21, 17), (22, 16), (23, 15), (24, 14)]),                # the signs at its ends flash, the blocks shoot up, they sink again
         (38.6, 39.4, 40.4, [(17, 17), (18, 17), (19, 17), (20, 17), (21, 17), (22, 17), (23, 17)])]
ROARS = [(6.9, 0.8), (20.5, 0.7), (25.5, 0.5), (33.0, 0.6)]
LANDS = [41.05, 41.55]                                                # it hops: when it comes down


def player(t):
    """Where he is, how he stands, and whether he strikes."""
    x, y = line(t, *WALK)
    for (t0, side) in SWINGS:
        u = t - t0
        if 0 <= u < 0.40: return x, y, "side", side < 0, "up" if u < 0.14 else "over" if u < 0.22 else "down", True
    x1, y1 = line(t + 0.04, *WALK)
    dx, dy = x1 - x, y1 - y
    if abs(dx) + abs(dy) > 0.3:
        gone = sum(np.hypot(b[1][0] - a[1][0], b[1][1] - a[1][1]) * max(0, min(1, (t - a[0]) / (b[0] - a[0]))) for a, b in zip(WALK, WALK[1:]) if t > a[0])
        return x, y, "side" if abs(dx) > abs(dy) * 0.8 else "back" if dy < 0 else "front", dx < 0, int(gone / 7) % 4, False
    near = [s for (t0, s) in SWINGS if -0.3 < t - t0 < 0.8]
    if near: return x, y, "side", near[0] < 0, None, False
    return x, y, "back", False, None, False


def where(t):
    """Its foot."""
    return key(t, (22.2, (HX, HY)), (23.0, (314, 268)), (24.0, (346, 298)), (25.0, (392, 288)), (25.35, (404, 276)), (26.2, (404, 276)), (27.2, (380, 294)), (28.1, (336, 288)), (28.9, (322, 268)), (29.6, (328, 268)), (33.6, (328, 268)), (35.4, (328, 240)),
               (40.65, (328, 240)), (41.05, (326, 266)), (41.15, (326, 266)), (41.55, (324, 292)), (45.8, (324, 292)), (48.0, (328, 262)))


def lift(t):
    """How high it is off the ground, as it hops."""
    up = 0.0
    for t0, t1 in ((40.65, 41.05), (41.15, 41.55)):
        u = since(t, t0, t1 - t0)
        if u >= 0: up = 13 * np.sin(np.pi * u)
    return up


def hand_at(t, i):
    """Where a hand is in the world, (x, y, z); None while it is under the moss."""
    s = 1 if i else -1
    mx, my = where(t)
    wide = key(t, (0, 38), (17.6, 38), (18.3, 56), (20.1, 56), (20.7, 40), (30.5, 56), (32.5, 56), (33.3, 40), (35.4, 36), (40.7, 36), (41.6, 48), (43.6, 48), (45.0, 40))
    rest = (mx + s * wide, my + 5 - lift(t) * 0.0, lift(t) * 0.8)
    if t < 4.6: return (mx + s * 38, my + 5, 0)
    if t < 6.6: return (mx + s * 38, my + 5, key(t, (4.6, 0), (5.6, 10), (6.4, 0)))
    if 21.1 < t < 30.6: return None if 21.8 < t < 30.3 else (mx + s * (40 if t < 25 else 52), my + 5, key(t, (21.1, 0), (21.8, -30)) if t < 25 else key(t, (30.3, -30), (30.6, 0)))
    for (t0, tile, side) in SLAMS:
        if side != i: continue
        X, Y = tile[0] * 16 + 8, tile[1] * 16 + 15
        first = not (side == 0 and t0 > 15)
        rise = t0 - 2.3 if first else 14.75
        stay = 2.2 if (side == 1 or not first) else 0.5
        if rise <= t < t0 + stay + (0.6 if stay > 1 else 0):
            px, py = line(max(0, t - 0.12), *WALK)
            if t < t0 - 0.5:
                e = ease((t - rise) / (0.9 if first else 0.35))
                start = rest if first else (SLAMS[1][1][0] * 16 + 8, SLAMS[1][1][1] * 16 + 15, 0)
                aim = (round(px / 1) if t < t0 - 0.6 else X, min(Y, py), 64)
                return tuple(mix(np.array(start, float), np.array(aim, float), e))
            if t < t0 - 0.13: return (X, Y, 64 + 4 * ease((t - t0 + 0.5) / 0.3))
            if t < t0: return (X, Y, 68 * (1 - (t - t0 + 0.13) / 0.13) ** 0.7)
            if t < t0 + stay: return (X, Y, 0)
            return tuple(mix(np.array((X, Y, 0.0)), np.array(rest, float), ease((t - t0 - stay) / 0.6))[:2]) + (14 * np.sin(np.pi * (t - t0 - stay) / 0.6),)
    return rest


def burning(t, i):
    """How bright the sign on a hand burns: from before it rises until it has struck."""
    return max([key(t, (t0 - 2.5 if k != 2 else 14.8, 0), (t0 - 2.1 if k != 2 else 15.0, 1), (t0, 1), (t0 + 0.3, 0)) for k, (t0, _, side) in enumerate(SLAMS) if side == i] + [0])


def shade_of(t, i):
    """How dark the square under a raised hand is: it comes as the hand reaches whoever it is after, and closes as it falls."""
    for k, (t0, _, side) in enumerate(SLAMS):
        if side == i and t < t0: return key(t, (t0 - 1.7 if k != 2 else 14.9, 0), (t0 - 1.2 if k != 2 else 15.1, 0.55), (t0 - 0.13, 0.7), (t0, 1.0)) if t > t0 - 2.3 else 0
    return 0


def its(t):
    """Its pose, and where it stands."""
    mx, my = where(t)
    hits = lambda n: sum(t >= t0 + HIT for (t0, _) in SWINGS[:n])
    right, left = min(3, hits(3)), hits(6) - min(3, hits(6)) if hits(6) > 3 else 0
    cuffs = tuple(0 if k == 0 else 2 if k == 3 else 1 for k in (left, right))
    struck = sum(t >= t0 + HIT for (t0, _) in SWINGS[6:])
    broken = 0 if struck < 2 else 1 if struck < 6 else 2 if struck < 9 else 3
    sink = key(t, (21.3, 0), (22.2, 1), (25.2, 1), (25.42, 0.25), (25.8, 0.25), (26.2, 1), (30.0, 1), (30.5, 0))
    bow = key(t, (17.6, 0), (18.3, 1), (19.9, 1), (20.5, 0), (30.5, 0), (30.9, 1), (32.4, 1), (33.0, 0), (41.6, 0), (41.9, 1), (43.6, 1), (44.6, 0), (47.4, 0), (49.0, 0.5))
    for (t0, _) in SWINGS[6:]:
        if t0 + HIT <= t < t0 + HIT + 0.16: bow -= 0.3                     # it jolts at a blow
    roar = max([np.sin(np.pi * since(t, a, b)) if since(t, a, b) >= 0 else 0 for (a, b) in ROARS])
    eyes = "off" if t < 6.5 or 43.3 < t < 44.2 else "calm" if broken == 0 and t < 20.4 else "cross" if broken < 3 else "soft"
    if eyes in ("calm", "cross") and (t * 0.31) % 1 < 0.03: eyes = "shut"          # it blinks
    light = key(t, (6.4, 0.3), (7.0, 1.0))
    pose = Pose(rise=key(t, (4.7, 0), (6.4, 1)), sink=sink, bow=bow - roar * 0.35, left=None, right=None, cuffs=cuffs, mask=broken, eyes=eyes, light=light, t=t if not 41.6 < t < 43.7 else 0)
    return pose, mx, my, roar


def dark_at(t): return key(t, (33.7, 0), (35.8, 1), (43.4, 1), (45.2, 0))


def grown(t, tw, th):
    """How far moss has grown on each tile beyond what was there, and how far it has drawn back from the torches."""
    yy, xx = np.mgrid[0:th, 0:tw]
    X, Y = xx * 16 + 8, yy * 16 + 8
    m = np.zeros(X.shape, np.float32)
    around = lambda x, y, r: np.clip((r - np.hypot(X - x, Y - y)) / 22, 0, 1)
    for (t0, tile, _) in SLAMS:
        if t >= t0: m = np.maximum(m, 0.62 * around(tile[0] * 16 + 8, tile[1] * 16 + 8, key(t, (t0, 4), (t0 + 0.9, 42))))
    if t > 20.9: m = np.maximum(m, 0.95 * around(HX, HY - 6, key(t, (20.9, 0), (23.6, 158))))
    back = np.ones(X.shape, np.float32)
    for (t0, tile) in TORCHES[:4]:
        if t < t0: continue
        back = np.minimum(back, np.clip((np.hypot(X - tile[0] * 16 - 8, Y - tile[1] * 16 - 8) - key(t, (t0, 0), (t0 + 0.8, 50))) / 14, 0, 1))
    if t > 34: back = np.maximum(back, key(t, (34.0, 0), (36.0, 1)))
    m = m * key(t, (33.6, 1), (35.8, 0.0))                                      # it withers with the light
    if t > 43.8: m = np.maximum(m, 0.9 * around(324, 280, key(t, (43.8, 0), (47.4, 190))))
    return m, back


def torch_level(t, n):
    t0 = TORCHES[n][0]
    if t < t0: return 0
    if n < 4: return max(key(t, (34.3 + n * 0.12, 1), (35.0 + n * 0.12, 0)), key(t, (44.0, 0), (45.4, 1)))
    return key(t, (41.7, 1), (43.1, 0.25), (43.28, 0), (44.6, 0), (45.4, 1))


# ---- pieces ----

@functools.lru_cache(maxsize=None)
def riser(high, k=0):
    """A block of the floor that has shot up: a slab for its top with one of the lock's signs burning in it, courses of stone under it."""
    c = Canvas(28, 60, 14, 46)
    top, face = block(c, -8, 8, 0, 15, high, FLOOR, 5.0)
    c.lay(face, 3.4 - 1.5 * np.clip((c.y + high) / max(8, high), 0, 1) - 0.9 * (c.x > 5) + 0.9 * (c.x < -7), LAV, 0)
    for v in (6, 12, 18, 24):
        if v < high: c.tone[face & (np.abs(c.y + high - v) < 0.6)] = 0.9; c.tone[face & (np.abs(c.y + high - v - 1) < 0.6)] += 0.7
    for n, v in enumerate((0, 6, 12, 18)):
        c.tone[face & (np.abs(c.x - (-3 if n % 2 else 3)) < 0.6) & (c.y >= v - high) & (c.y < v + 6 - high)] = 1.0
    c.tone[face & (c.y < -high + 1)] = 0.6
    q = top & (np.abs(c.x + 0.5) < 6) & (c.y > -high - 13) & (c.y < -high - 2)
    c.tone[q & ~(q & shifted(q, 1, 1) & shifted(q, -1, -1))] -= 1.4
    c.tone[face & (c.y >= -1)] = 0.4
    for v in range(-5, 6):
        for u in range(-5, 6):
            if sign(k, u, v * 1.05): c.dot(u - 1, -high - 8 + v, 3.2, GLOW, True)
    return c.done()


@functools.lru_cache(maxsize=None)
def broken_slab(x, y):
    """A slab that has been struck: its tones."""
    t, gone = slab(16, 16, 0.44, x * 17 + y * 5)
    return np.asarray(FLOOR, np.float32)[np.clip(np.round(t), 0, 7).astype(int)]


@functools.lru_cache(maxsize=None)
def stands(facing, step, held): return figure(LOOKS[1], facing, step, tool("pick", "Stone") if held else None)


def sprite(pattern):
    f = sorted(glob.glob(pattern))[0]
    b = os.path.basename(f)[:-4].split(".")
    return Glade.sprite(f, int(b[-2]), int(b[-1]))


def sprouting(s, k):
    """A flower as far as it has grown, `k` from 0 to 1: its upper part come out of the ground."""
    n = int(round((s.oy) * k))
    if n + 1 >= min(s.oy, s.on.shape[0]): return s
    out = Sheet(s.on.shape[1], n + 1, s.ox, n)
    out.rgb[:], out.on[:] = s.rgb[:n + 1], s.on[:n + 1]
    return out


# ---- the stage, once ----

def staged():
    p = sanctuary()
    keep, items = p.img, p.items
    p.img = np.zeros_like(keep); p.ready(); C = p.img                            # what the still things' shadows do to any floor: out = floor * M + C
    p.img = np.ones_like(keep); p.ready(); p.M, p.C = p.img - C, C
    p.img = keep
    p.room = p.area(p.floor)
    p.torch, p.flame = sprite("build/shots/sprites/torch-0.*.png"), sprite("build/shots/sprites/torch-0-glow.*.png")
    p.stick = Sheet(p.torch.on.shape[1], p.torch.on.shape[0], p.torch.ox, p.torch.oy)                             # one that has gone out
    p.stick.rgb[:], p.stick.on[:] = p.torch.rgb, p.torch.on & ~p.flame.on
    p.blooms = [sprite("build/shots/stages/sanctuary/thing-*.%d.%d.*.png" % at) for at in ((8, 24), (24, 27), (30, 8))]
    rng = np.random.default_rng(5)
    p.beds = [(int(x), int(y), int(k)) for x, y, k in zip(rng.integers(13, 28, 60), rng.integers(9, 21, 60), rng.integers(0, 3, 60)) if (x, y) in p.inside and (x, y) not in p.wall and np.hypot(x - 20, y - 16) > 3.4 and np.hypot(x - 21, y - 20) > 1.6][:22]
    return p


class View:
    """What of the stage a frame shows: every layer cut to it, so that a frame costs only what is seen. Its `xx` and `yy` are still the stage's own pixels."""

    def __init__(self, p, x0, y0):
        q = (slice(y0, y0 + VH), slice(x0, x0 + VW))
        self.x0, self.y0, self.q, self.p = x0, y0, q, p
        for n in ("xx", "yy", "gone", "mossy", "stone", "day", "rays", "M", "C", "grown"): setattr(self, n, getattr(p, n)[q])
        self.floor = p.clean[q].copy()
        self.streams = tuple(a[q] for a in p.streams)
        self.signs = []
        for ys, xs in p.signs:
            ok = (ys >= y0) & (ys < y0 + VH) & (xs >= x0) & (xs < x0 + VW)
            self.signs.append((ys[ok] - y0, xs[ok] - x0))
        self.H, self.W = VH, VW

    shadow = Glade.shadow


def frame(p, n):
    t = n / FPS
    pose, mx, my, roar = its(t)
    dark, free = dark_at(t), key(t, (43.4, 0), (46.0, 1))
    x, y, facing, turned_, step, held = player(t)
    # where the eye is
    shake = 0.0
    for (t0, *_) in SLAMS: shake += 4.0 * max(0, 1 - (t - t0) / 0.4) if t >= t0 else 0
    for t0 in LANDS: shake += 3.0 * max(0, 1 - (t - t0) / 0.3) if t >= t0 else 0
    for (t0, long) in ROARS: shake += 2.0 if since(t, t0, long) >= 0 else 0
    for t0 in [s[0] + HIT for s in SWINGS]: shake += 1.5 * max(0, 1 - (t - t0) / 0.15) if t >= t0 else 0
    if 4.7 < t < 6.4: shake += 1.0
    if since(t, 43.3, 0.6) >= 0: shake += 4 * (1 - since(t, 43.3, 0.6))
    cx = 328 + 0.22 * (key(t, (0, 328), *[(a + 0.25, float(b[0])) for a, b in WALK[1:]]) - 328) + shake * np.sin(n * 2.6)
    cy = key(t, (0, 402), (0.5, 402), (3.9, 238), (43.6, 238), (46.8, 222)) + shake * np.cos(n * 3.7) * 0.8
    x0, y0 = int(min(max(0, cx - VW / 2), p.W - VW)), int(min(max(0, cy - VH / 2), p.H - VH))
    v = View(p, x0, y0)

    # the floor: slabs that broke, then moss, then the shadows of what stands there
    img = v.floor
    for (t0, tile) in [(a, b) for a, b, _ in SLAMS] + [(up, q) for (_, up, _, tiles) in WAVES for q in tiles[1:-1]]:
        if t < t0 or tile in RING: continue
        X, Y = tile[0] * 16 - x0, tile[1] * 16 - y0
        if 0 <= X <= VW - 16 and 0 <= Y <= VH - 16: img[Y:Y + 16, X:X + 16] = broken_slab(*tile)
    m, back = grown(t, p.tw, p.th)
    big = lambda a: cv2.resize(a, (p.tw * 16, p.th * 16), interpolation=cv2.INTER_LINEAR)[v.q]
    amount = np.maximum(v.grown, big(m)) * big(back)
    on, tone = moss_floor(v, amount)
    lay_moss(img, on, tone)
    v.mossed = on
    img = img * v.M + v.C

    # what moves, each with its line: (line, picture, x, y, what shines of it, whether it casts)
    things = []
    up = lift(t)
    body, shine_ = stone(pose)
    things.append((my, body, mx, my - up, shine_, True))
    for i in (0, 1):
        at = hand_at(t, i)
        if at is None: continue
        b, bg = hand(i, pose.cuffs[i], round(burning(t, i) * 5) / 5, 1.0 if pose.eyes != "off" else 0.0)
        X, Y, Z = at
        if Z < 0:                                                               # going under the moss: what is under the floor is not seen
            k = int(-Z)
            c = Sheet(b.on.shape[1], max(1, b.oy + 1 - 0), b.ox, b.oy)
            c.rgb[:], c.on[:] = b.rgb[:c.on.shape[0]], b.on[:c.on.shape[0]]
            c.on[max(0, c.oy - k + 1):] = False
            c.oy -= k; b, bg = c, None
            things.append((Y, b, X, Y, None, False)); continue
        things.append((Y + 0.5, b, X, Y - Z, bg, Z < 3))
    f = stands(facing, step, held)
    things.append((y + 1, flipped(f) if turned_ else f, x, y, None, True))
    lamps = []
    for k, (t0, tile) in enumerate(TORCHES):
        if t < t0: continue
        a = torch_level(t, k)
        X, Y = at_tile(*tile)
        things.append((Y + 1, p.torch if a > 0.1 else p.stick, X, Y, p.flame if a > 0.1 else None, True))
        lamps.append((X, Y - 3, 5.2, WARM_, a * (0.94 + 0.06 * np.sin(t * 17 + k * 2)) * (0.55 + 0.45 * dark)))
    warned = []
    for (t0, t1, t2, tiles) in WAVES:
        inner = tiles[1:-1]
        for k, tile in enumerate(inner):
            if tile in RING: d = 0
            d = abs(k - (len(inner) - 1) / 2) / max(1, (len(inner) - 1) / 2)
            at = t1 + 0.22 * (1 - d) if len(inner) > 6 else t1 + 0.05 * k
            if at <= t < t2 + 0.3:
                high = int(key(t, (at, 2), (at + 0.10, 27), (at + 0.2, 24), (t2 - 0.05, 24), (t2 + 0.3, 1)))
                if high > 2:
                    b, bg = riser(high, k % 4)
                    things.append((tile[1] * 16 + 16, b, tile[0] * 16 + 8, tile[1] * 16 + 16, bg, True))
                    lamps.append((tile[0] * 16 + 8, tile[1] * 16 + 8, 2.7, TEAL_, 0.42 * high / 24))
            elif t0 + 0.1 <= t < at: warned.append((tile, (t - t0) / (at - t0)))
    if free > 0.1:                                                              # the moss is in flower
        for k, (fx, fy, kind) in enumerate(p.beds):
            g = key(t, (44.8 + 0.12 * k, 0), (45.4 + 0.12 * k, 1))
            if g > 0.1: things.append((fy * 16 + 14, sprouting(p.blooms[kind], g), fx * 16 + 8, fy * 16 + 14, None, True))
    for (_, s, X, Y, _, casts) in things:
        if casts: v.shadow(img, s, int(round(X)) - x0, int(round(Y)) - y0 + (int(round(up)) if s is body else 0))

    glow = np.zeros((VH, VW), bool)
    # light in the floor
    levels = np.zeros(24)
    for k in range(24):
        off = min(abs(k - 2), 24 - abs(k - 2)) / 12                                   # from the sign the stream runs to, both ways round
        a = ease((t - 3.4 - off * 1.2) / 0.3) * (0.66 + 0.2 * np.sin(t * 2.4 + k)) * (1 - 0.97 * dark)
        for (t0, t1, t2, tiles) in WAVES:
            if t0 <= t < t1 + 0.4 and RING[k] in (tiles[0], tiles[-1], *[q for q in tiles if q in RING]): a = 1.0 if int((t - t0) * 9) % 2 == 0 or t > t1 else 0.35
        levels[k] = min(1, a)
    stream = key(t, (0, 0.9), (33.8, 0.9), (34.9, 0), (43.8, 0), (45.4, 1))
    lights(v, levels, stream, t)(img, glow)
    for (tile, k) in warned:                                                          # the tiles where blocks will come: their edge burns, and they shake loose
        X, Y = tile[0] * 16 - x0, tile[1] * 16 - y0
        if not (0 <= X <= VW - 16 and 0 <= Y <= VH - 16): continue
        q = np.zeros((VH, VW), bool); q[Y:Y + 15, X:X + 15] = True; q[Y + 1:Y + 14, X + 1:X + 14] = False
        a = 0.25 + 0.75 * k * (0.6 + 0.4 * np.sin(t * 26))
        img[q] = img[q] * (1 - a) + np.array(AMBER[3]) * a; glow |= q & (a > 0.4)
    for i in (0, 1):                                                                 # the shade of a raised hand: one square, on the tile where it will fall
        at = hand_at(t, i)
        k = shade_of(t, i)
        if at is None or k < 0.05: continue
        X, Y = int(round(at[0])) - 9 - x0, int(round(at[1])) - 16 - y0
        img[max(0, Y):max(0, Y + 17), max(0, X):max(0, X + 18)] *= 1 - 0.78 * k
    if pose.sink > 0.7:                                                              # the moss heaves round it as it slides
        d = np.maximum(np.abs(v.xx - mx), np.abs(v.yy - my + 14) * 1.25)
        for r, c in ((31, 1.28), (34, 0.72), (39 + int(t * 9) % 4, 1.18), (42 + int(t * 9) % 4, 0.8)):
            img[(np.abs(d - r) < 1.1) & on & (specks(v.xx // 2, v.yy // 2, int(t * 8)) > 0.2)] *= c

    # light
    day = key(t, (0, 0.95), (4.4, 0.95), (6.8, 0.58), (33.6, 0.52), (35.8, 0.02), (43.4, 0.02), (46.2, 1.0))
    total = v.day * day + np.array(mix(np.array((0.11, 0.12, 0.18)), np.array((0.07, 0.075, 0.15)), dark), np.float32)
    static = key(t, (33.9, 1), (34.8, 0), (43.8, 0), (45.4, 1))
    for (X, Y, r, c) in p.lamps: lamps.append((X, Y, r / 16, c, static * (0.35 + 0.65 * (1 - day))))
    for (X, Y) in ((328, 146), (232, 232), (420, 232)): lamps.append((X, Y, 3.2, TEAL_, 0.35 * stream * (1 - day * 0.8)))
    for k in range(0, 24, 3): lamps.append((RING[k][0] * 16 + 8, RING[k][1] * 16 + 8, 3.4, TEAL_, 0.34 * levels[k] * (1 - day * 0.7)))
    lamps.append((x, y - 6, mix(4.4, 3.2, dark), WARM_, mix(0.30, 0.55, dark)))
    if pose.eyes != "off":
        gold = pose.eyes in ("cross", "soft")
        lamps.append((mx, my + 10, 4.6, GOLD_ if gold else TEAL_, (0.30 + 0.35 * dark + 0.3 * roar) * (1 - 0.5 * pose.sink)))
    lamps.append((mx, my - 10, 9.0, (1.0, 0.98, 0.72), 0.5 * free * (1 - ease((t - 48) / 3))))
    for (X, Y, r, c, a) in lamps:
        if a <= 0.01: continue
        r = r * 16
        f_ = np.clip(1 - np.hypot(v.xx - X, v.yy - Y) / r, 0, 1) ** 1.5
        total = total + f_[..., None] * (np.asarray(c, np.float32) * a)
    light = np.minimum(total, 1.0 + 0.16 * (1 - np.exp(-np.maximum(0, total - 1) / 0.4)))
    out = img * np.where(glow[..., None], 1, light)

    # everything that stands, from north to south
    order = []
    for (ln, k, s, X, Y, shines, _, foot) in p.items:
        if X - s.ox >= x0 + VW or X - s.ox + s.on.shape[1] <= x0 or Y - s.oy >= y0 + VH or Y - s.oy + s.on.shape[0] <= y0: continue
        order.append((ln, k, s, X, Y, static if shines else 0, foot or (X, Y - 5)))
    for k, (ln, s, X, Y, g, _) in enumerate(things):
        X, Y = int(round(X)), int(round(Y))
        order.append((ln, 10000 + k, s, X, Y, 0, (X, int(ln) - 4)))
        if g is not None and g.on.any(): order.append((ln + 0.1, 10000 + k, g, X, Y, 1, (X, int(ln) - 4)))
    for (_, _, s, X, Y, shines, foot) in sorted(order, key=lambda i: (i[0], i[1])):
        ys, xs = np.nonzero(s.on)
        V, U = ys - s.oy + Y - y0, xs - s.ox + X - x0
        ok = (V >= 0) & (V < VH) & (U >= 0) & (U < VW)
        if not ok.any(): continue
        lit = light[max(0, min(VH - 1, foot[1] - y0)), max(0, min(VW - 1, foot[0] - x0))]
        out[V[ok], U[ok]] = s.rgb[ys[ok], xs[ok]] * np.maximum(lit, shines)
    out += v.rays * day

    # what is in the air
    dim = 1 - 0.55 * dark
    X_, Y_ = lambda a: a - x0, lambda a: a - y0
    for k, (t0, side) in enumerate(SWINGS):
        tt = t0 + HIT
        px, py = line(t0, *WALK)
        bx, by = px + side * 15, py - 12
        last = k in (2, 5, 8, 11, 14)
        burst(out, t, tt, X_(bx), Y_(by), PALE[2:], 14 if not last else 44, 80 if not last else 120, 0.5 if not last else 0.95, k, big=last, up=55 if not last else 85, dim=dim if k < 14 else 1)
        if 0 <= t - tt < 0.09:                                                         # the spark of it
            for q in range(-6, 7):
                for (i, j) in ((q, 0), (0, q)) if abs(q) > 2 else ((q, q), (q, -q), (q, 0), (0, q)):
                    a, b = int(Y_(by)) + j, int(X_(bx)) + i
                    if 0 <= a < VH and 0 <= b < VW: out[a, b] = (255, 250, 220)
    for k, (t0, tile, _) in enumerate(SLAMS):
        sx, sy = tile[0] * 16 + 8, tile[1] * 16 + 10
        puff(out, t, t0, X_(sx), Y_(sy), 30, [LAV[2], LAV[4], LAV[6]], square=True)
        burst(out, t, t0, X_(sx), Y_(sy), list(LAV[2:6]) + [MOSS[3], MOSS[4]], 26, 100, 0.6, 40 + k, up=70)
    for k, t0 in enumerate(LANDS): puff(out, t, t0, X_(where(t0)[0]), Y_(where(t0)[1]) - 8, 40, [LAV[1], LAV[3], LAV[5]], dim=dim, square=True)
    for (t0, _) in ROARS: puff(out, t, t0 + 0.12, X_(mx), Y_(my) - 8, 78, [GLOW[1], GLOW[2], GLOW[3]] if t < 20 else [AMBER[0], AMBER[1], AMBER[2]], 0.6, square=True)
    if t < 7:
        for k in range(5): burst(out, t, 4.8 + k * 0.36, X_(mx) + (h(k, 1, 5) - 0.5) * 66, Y_(my) - 3, list(FLOOR[2:6]) + [MOSS[3], MOSS[4]], 15, 55, 0.7, 70 + k, up=40)
    for t0 in (21.4, 25.3, 30.1): burst(out, t, t0, X_(where(t0)[0]), Y_(where(t0)[1]) - 6, list(MOSS[2:6]) + [FLOOR[4]], 34, 95, 0.7, int(t0), up=60)
    for (t0, t1, t2, tiles) in WAVES:
        for k, tile in enumerate(tiles[1:-1]): burst(out, t, t1 + 0.04 * k, X_(tile[0] * 16 + 8), Y_(tile[1] * 16 + 10), LAV[2:6], 9, 60, 0.5, 90 + k, up=60, dim=0.8)
    if 33.6 < t < 36.4:                                                                # it drinks the light, out of every flame, into its two eyes
        teal, fire = GLOW, FLAME[1:]
        for k, (a, t0, tones) in enumerate([((272, 108), 33.7, teal), ((384, 108), 33.7, teal), ((328, 100), 33.9, teal), ((328, 150), 34.1, teal), ((240, 230), 34.2, teal), ((412, 230), 34.2, teal)] +
                                           [(at_tile(*TORCHES[q][1]), 34.3 + q * 0.1, fire) for q in range(4)]):
            drawn(out, t, t0, t0 + 0.8, (X_(a[0]), Y_(a[1]) - 6), (X_(mx) + (-9 if a[0] < mx else 9), Y_(my) - 15), 14, tones, k)
    if 41.6 < t < 43.3:
        a = at_tile(*TORCHES[4][1]); drawn(out, t, 41.7, 42.7, (X_(a[0]), Y_(a[1]) - 14), (X_(mx) - 9, Y_(my) - 8), 22, FLAME[1:], 77)
    if t > 44.8:                                                                       # petals, coming down
        for k in range(46):
            u = ((t - 44.8) * (0.10 + 0.07 * h(k, 1, 31)) + h(k, 2, 31)) % 1
            if (t - 44.8) < h(k, 2, 31) * 1.5: continue
            X, Y = int(20 + h(k, 3, 31) * (VW - 40) + np.sin(t * 1.5 + k) * 7), int(u * VH)
            if Y < VH - 1: out[Y, X] = (255, 244, 236); out[Y, X + 1] = (236, 214, 220)
    for (a, long, most) in ((43.3, 0.55, 0.9), (0.0, 0.6, -1.0), (LONG - 0.9, 0.9, -1.0)):                # a flash as the mask breaks; dark at both ends
        u = since(t, a, long)
        if u < 0: continue
        if most > 0: out[:] = out * (1 - most * (1 - u)) + np.array([246, 255, 236]) * most * (1 - u)
        else: out *= u if a == 0 else 1 - u
    return np.clip(out, 0, 255).astype(np.uint8), pose


# ---- what is said on the screen ----

SAID = [(0.5, 4.2, "The temple of Mossdeep", "A block of stone with grass on it. It is asleep."),
        (7.6, 12.3, "1  Its hands", "Each falls on one whole tile, and sticks. Mine off the stone cuff."),
        (18.0, 20.5, "It bows", "Now its mask is within reach."),
        (21.2, 26.2, "2  Its moss", "It slides wherever moss grows."),
        (26.4, 30.6, "2  Its moss", "Moss draws back from torches. Strand it."),
        (33.5, 36.4, "3  Its hunger", "It drinks every light in the temple."),
        (36.5, 40.2, "3  Its hunger", "Two signs flash: the floor shoots up between them."),
        (40.4, 43.2, "3  Its hunger", "It comes for a torch. Be there."),
        (45.6, 51.2, "Free", "It was never hurt. The mask was never its own.")]


def tag(pose):
    """Instead of a bar of health, the three stones that bind it: a cuff, the mask, a cuff."""
    a = np.zeros((22, 74, 4), np.uint8)
    def dot(x, y, c): a[y, x] = (*[int(q) for q in c], 255)
    for x0, state, k in ((2, pose.cuffs[0], 1), (56, pose.cuffs[1], 3)):
        for y in range(16):
            for x in range(16):
                edge = min(x, y, 15 - x, 15 - y)
                if state == 2: 
                    if edge == 0: dot(x0 + x, y + 3, hexc("#453a58"))
                    continue
                c = PALE[6] if edge == 0 and (x == 0 or y == 0) else PALE[2] if edge == 0 else PALE[4]
                if edge > 1 and sign(k, x - 7.5, y - 7.5): c = GLOW[2] if state == 0 else PALE[1]
                if state == 1 and abs(x - y * 0.6 - 4) < 0.8: c = PALE[0]
                dot(x0 + x, y + 3, c)
    for y in range(18):
        for x in range(30):
            edge = min(x, y, 29 - x, 17 - y)
            if pose.mask == 3 or pose.mask == 2 and x > 14 + (y // 3 % 2):
                if edge == 0: dot(22 + x, y + 2, hexc("#453a58"))
                continue
            c = PALE[6] if edge == 0 and (x == 0 or y == 0) else PALE[2] if edge == 0 else PALE[5 if x < 16 else 4]
            if 5 <= y < 12 and (5 <= x < 12 or 18 <= x < 25): c = (AMBER[3] if pose.eyes == "cross" else GLOW[3]) if 7 <= y < 11 and (7 <= x < 10 or 20 <= x < 23) else hexc("#181320")
            if pose.mask == 1 and abs(x - 16 - np.sin(y * 0.9) * 1.6) < 0.7: c = PALE[0]
            dot(22 + x, y + 2, c)
    return Image.fromarray(a)


def written(rgb, pose, t):
    im = Image.fromarray(rgb).convert("RGBA")
    if 7.0 < t < 44.6: im.alpha_composite(tag(pose), (VW - 82, VH - 30))
    for (a, b, big, small) in SAID:
        if not a <= t < b: continue
        k = min(1, (t - a) / 0.25, (b - t) / 0.25)
        lay_ = Image.new("RGBA", im.size, (0, 0, 0, 0))
        d = ImageDraw.Draw(lay_)
        d.fontmode = "1"
        f1, f2 = ImageFont.truetype(FONT, 16), ImageFont.truetype(FONT, 8)
        w = int(max(d.textlength(big, font=f1), d.textlength(small, font=f2))) + 20
        x0, y0 = (VW - w) // 2, 5
        d.rectangle((x0, y0, x0 + w, y0 + 31), fill=(20, 16, 30, int(184 * k)))
        d.text((VW // 2, y0 + 10), big, font=f1, fill=(253, 238, 168, int(255 * k)), anchor="mm")
        d.text((VW // 2, y0 + 23), small, font=f2, fill=(236, 240, 224, int(255 * k)), anchor="mm")
        im = Image.alpha_composite(im, lay_)
    return np.asarray(im.convert("RGB"))


def part(job):
    k, many, first, last, folder = job
    cv2.setNumThreads(1)
    p = staged()
    for n in range(first + k, last, many):
        rgb, pose = frame(p, n)
        cv2.imwrite(os.path.join(folder, "%04d.png" % n), written(rgb, pose, n / FPS)[..., ::-1])


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else "build/mockups/places/fight.mp4"
    if out == "--stills":                                                               # the frames at these seconds, side by side: python3 -I film_sanctuary.py --stills out.png 6.2 10.1 ...
        p = staged()
        each = [written(*frame(p, int(float(s) * FPS)), float(s)) for s in sys.argv[3:]]
        cols = 3 if len(each) > 4 else 2
        while len(each) % cols: each.append(np.zeros_like(each[0]))
        sheet = np.concatenate([np.concatenate(each[k:k + cols], 1) for k in range(0, len(each), cols)], 0)
        Image.fromarray(sheet).resize((sheet.shape[1] * (3 if cols == 3 else 4) // 2, sheet.shape[0] * (3 if cols == 3 else 4) // 2), 0).save(sys.argv[2])
        sys.exit()
    first, last = (int(sys.argv[2]), int(sys.argv[3])) if len(sys.argv) > 3 else (0, int(LONG * FPS))
    folder = "build/mockups/places/frames"
    os.makedirs(folder, exist_ok=True)
    for f in glob.glob(os.path.join(folder, "*.png")): os.remove(f)
    many = 2
    with mp.Pool(many) as pool: pool.map(part, [(k, many, first, last, folder) for k in range(many)])
    subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-framerate", str(FPS), "-start_number", str(first), "-i", os.path.join(folder, "%04d.png"), "-vf", f"scale={VW * ZOOM}:{VH * ZOOM}:flags=neighbor", "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "23",
                    "-preset", "slow", "-movflags", "+faststart", out], check=True)
    print(out, last - first, "frames")
