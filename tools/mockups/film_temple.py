# The fight with the Moss Mother, as a film (22 December 2026). A mock-up: nothing of it is in the game yet, but each thing she does is a rule that the
# game could keep, and each answer to it is something the player can already do: walk, dig, place a torch.
#
#   1  her hands     a shadow follows you, a hand comes down in it and sticks: mine the stone cuff off her wrist. Moss grows where it struck.
#   2  her moss      she sinks, and swims wherever moss grows, only her antlers above it. Moss draws back from torches: strand her, and mine the mask.
#   3  her hunger    she drinks every light in the hall. The signs in the ring light up where roots will break through. She comes for a torch: be there.
#   4  free          the mask breaks. There is somebody under it.
#
#   tools/check.sh --plain StageShots && python3 -I tools/mockups/film_temple.py [out.mp4] [first last [step]]      (about three minutes on two cores)

import os
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
os.chdir(os.path.dirname(os.path.dirname(HERE)))
sys.path.insert(0, HERE)
import multiprocessing as mp  # noqa: E402

from PIL import ImageDraw, ImageFont  # noqa: E402
from temple_set import *  # noqa: E402,F403
from temple_set import flipped, sprite, thorn  # noqa: E402
from look_player import LOOKS, figure, tool  # noqa: E402

FPS, LONG = 15, 51.0
VW, VH, ZOOM = 426, 240, 3
HX, HY = 288, 238                                                     # where she sleeps: her foot, in pixels
WARM_, TEAL_ = (1.18, 0.82, 0.50), (0.42, 1.02, 0.92)
FONT = os.path.join("assets", "fonts", "Tiny5.ttf")


def key(t, *keys):
    """A value that moves from key to key, (time, value or values), easing in and out."""
    if t <= keys[0][0]: return keys[0][1]
    for (t0, a), (t1, b) in zip(keys, keys[1:]):
        if t < t1:
            e = ease((t - t0) / max(1e-6, t1 - t0))
            return tuple(p + (q - p) * e for p, q in zip(a, b)) if isinstance(a, tuple) else a + (b - a) * e
    return keys[-1][1]


def line(t, *keys):
    """The same, at an even pace."""
    if t <= keys[0][0]: return keys[0][1]
    for (t0, a), (t1, b) in zip(keys, keys[1:]):
        if t < t1:
            e = (t - t0) / max(1e-6, t1 - t0)
            return tuple(p + (q - p) * e for p, q in zip(a, b)) if isinstance(a, tuple) else a + (b - a) * e
    return keys[-1][1]


def since(t, t0, long): return -1 if not t0 <= t < t0 + long else (t - t0) / long


# ---- what happens, and when ----

WALK = [(0, (288, 402)), (3.0, (288, 310)), (6.9, (288, 310)), (7.5, (288, 318)), (7.8, (288, 318)), (8.7, (332, 294)), (9.55, (332, 294)), (10.0, (376, 292)), (10.7, (376, 292)), (11.0, (356, 291)),
        (12.6, (356, 291)), (13.8, (240, 292)), (14.0, (240, 292)), (14.35, (298, 302)), (15.0, (298, 302)), (15.45, (256, 304)), (15.7, (256, 304)), (15.9, (281, 303)), (17.4, (281, 303)), (18.4, (257, 278)),
        (20.0, (257, 278)), (20.6, (276, 322)), (22.4, (276, 322)), (23.4, (346, 306)), (24.0, (346, 306)), (24.9, (352, 236)), (25.2, (352, 236)), (25.8, (300, 208)), (26.5, (312, 214)), (27.0, (312, 214)),
        (27.7, (256, 226)), (28.0, (256, 226)), (28.7, (246, 284)), (29.0, (246, 284)), (29.9, (318, 302)), (30.3, (318, 302)), (31.0, (330, 281)), (32.6, (330, 281)), (33.2, (330, 306)), (36.2, (322, 290)),
        (37.1, (322, 290)), (37.6, (262, 296)), (38.5, (262, 296)), (39.0, (322, 298)), (40.0, (312, 298)), (40.3, (312, 298)), (40.9, (258, 281)), (43.4, (258, 281)), (44.2, (276, 304)), (60, (276, 304))]
SWINGS = [(11.15, -1), (11.6, -1), (12.05, -1), (15.95, 1), (16.4, 1), (16.85, 1), (18.6, 1), (19.0, 1), (19.4, 1), (31.15, -1), (31.6, -1), (32.05, -1), (41.7, 1), (42.15, 1), (42.6, 1)]
HIT = 0.22                                                            # how long after a swing begins its blow lands
TORCHES = [(26.7, (322, 222)), (27.8, (258, 234)), (28.8, (240, 290)), (30.0, (312, 308)), (40.1, (300, 292))]
LOOKING = [(2.9, "back"), (12.6, None), (33.2, "back"), (43.4, "back")]
SLAMS = [(10.1, (334, 286)), (14.2, (240, 288)), (15.5, (302, 298))]
WAVES = [(36.7, 37.5, 38.7, 15, 105), (38.0, 38.8, 40.0, 76, 166)]    # the signs flash, the roots break up, they draw back; from which angle to which
ROARS = [(6.9, 0.8), (20.7, 0.7), (25.7, 0.5), (33.0, 0.6)]


def player(t):
    """Where he is, how he stands, and what he holds."""
    x, y = line(t, *WALK)
    for (t0, side) in SWINGS:
        u = t - t0
        if 0 <= u < 0.42: return x, y, "side", side < 0, "up" if u < 0.16 else "over" if u < 0.24 else "down", True
    x1, y1 = line(t + 0.04, *WALK)
    dx, dy = x1 - x, y1 - y
    if abs(dx) + abs(dy) > 0.3:
        gone = sum(np.hypot(b[1][0] - a[1][0], b[1][1] - a[1][1]) * max(0, min(1, (t - a[0]) / (b[0] - a[0]))) for a, b in zip(WALK, WALK[1:]) if t > a[0])
        return x, y, "side" if abs(dx) > abs(dy) * 0.8 else "back" if dy < 0 else "front", dx < 0, int(gone / 7) % 4, False
    near = [s for (t0, s) in SWINGS if -0.3 < t - t0 < 0.8]
    if near: return x, y, "side", near[0] < 0, None, False
    return x, y, "back", False, None, False


def where(t):
    """Her foot."""
    return key(t, (22.3, (HX, HY)), (23.0, (258, 252)), (24.0, (316, 272)), (25.0, (330, 262)), (25.55, (344, 248)), (26.4, (344, 254)), (27.3, (316, 268)), (28.2, (292, 262)), (28.9, (286, 254)), (29.5, (302, 262)), (30.1, (296, 252)), (30.6, (298, 246)), (35.9, (298, 246)), (36.8, (HX, HY)))


def hand(t, side, mx, my):
    """Where a hand is, from her foot: at rest, over somebody, or down; None while it is under the ground."""
    rest = (side * 46, 24, 0)
    at = lambda w, z: (w[0] - mx, (w[1] - my) / 0.9, z)
    px, py = line(t, *WALK)[:2]
    if t < 5.4: return None
    if t < 6.5: return (side * 46, 24, key(t, (5.4, -22), (6.4, 0)))
    if side > 0:
        if 8.0 < t < 13.4:
            if t < 9.85: return tuple(mix(np.array(rest, float), np.array(at((min(px, 334), 286), 66)), ease((t - 8.0) / 0.9)))
            return key(t, (9.85, at((334, 286), 66)), (10.1, at((334, 286), 0)), (12.5, at((334, 286), 0)), (12.9, at((332, 280), 12)), (13.4, rest))
    elif 12.9 < t < 18.2:
        A, B = SLAMS[1][1], SLAMS[2][1]
        return key(t, (12.9, rest), (13.5, at((A[0], A[1] - 4), 62)), (13.98, at(A, 66)), (14.2, at(A, 0)), (14.6, at(A, 0)), (15.0, at(B, 60)), (15.28, at(B, 66)), (15.5, at(B, 0)), (17.3, at(B, 0)), (17.7, at((270, 288), 12)), (18.2, (-54, 24, 0)))
    if 21.0 < t < 30.5:
        return None if t > 21.7 else (side * 46, 24, key(t, (21.0, 0), (21.7, -26)))
    wide = key(t, (17.6, 46), (18.4, 55), (20.0, 55), (20.7, 46), (30.6, 57), (32.6, 57), (33.3, 46), (40.6, 46), (41.4, 56), (44, 56), (45.2, 48))
    z = key(t, (30.5, -24), (30.9, 0)) if t < 31 else 0
    return (side * wide, 24 if t < 40 else key(t, (40.6, 24), (41.4, 26)), z)


def her(t):
    """Her pose, and where she is."""
    mx, my = where(t)
    hits = lambda n: sum(t >= t0 + HIT for (t0, _) in SWINGS[:n])
    left, right = hits(6) - min(3, hits(6)), min(3, hits(3))
    cuffs = (0 if left == 0 else 2 if left == 3 else 1, 0 if right == 0 else 2 if right == 3 else 1)
    struck = sum(t >= t0 + HIT for (t0, _) in SWINGS[6:])
    stage = 0 if struck < 2 else 1 if struck < 6 else 2 if struck < 9 else 3
    sink = key(t, (21.4, 0), (22.3, 0.96), (25.45, 0.96), (25.7, 0.42), (26.0, 0.42), (26.5, 0.96), (30.1, 0.96), (30.7, 0))
    bow = key(t, (17.6, 0), (18.4, 1), (19.8, 1), (20.5, 0), (30.4, 0), (30.9, 1), (32.5, 1), (33.1, 0), (40.5, 0), (41.5, 1), (43.6, 1), (44.8, 0), (46.6, 0), (48.0, 0.62))
    for (t0, _) in SWINGS[6:]:
        if t0 + HIT <= t < t0 + HIT + 0.2: bow -= 0.10                # the mask jolts at a blow
    roar = max([np.sin(np.pi * since(t, a, b)) if since(t, a, b) >= 0 else 0 for (a, b) in ROARS])
    eyes = "off" if t < 6.8 or 42.8 < t < 43.9 else "mild" if stage == 0 else "amber" if stage < 3 else "soft"
    light = key(t, (4.4, 0.55), (6.9, 1.0), (33.6, 1.0), (35.6, 1.0), (36.1, 0.0), (43.6, 0.0), (45.2, 1.0))
    return Pose(rise=key(t, (4.5, 0), (6.6, 1)), sink=sink, bow=bow - roar * 0.28, left=hand(t, -1, mx, my), right=hand(t, 1, mx, my), cuffs=cuffs, stage=stage, eyes=eyes, light=light, t=t,
                grip=1 if bow > 0.6 or since(t, 10.1, 2.4) >= 0 or since(t, 15.5, 1.8) >= 0 else 0, sway=np.sin(t * 1.3) * 1.6 * (sink < 0.5) + (np.sin(t * 9) * 2.4 if sink > 0.5 else 0),
                bloom=key(t, (44.0, 0), (48.0, 1))), mx, my, roar


def grown(t, p):
    """How grown the moss of each tile is."""
    yy, xx = np.mgrid[0:p.sc.th, 0:p.sc.tw]
    X, Y = xx * 16 + 8, yy * 16 + 8
    m = np.zeros(X.shape)
    around = lambda x, y, r: np.clip((r - np.hypot(X - x, Y - y)) / 18, 0, 1)
    for (t0, (x, y)) in SLAMS:
        m = np.maximum(m, around(x, y, key(t, (t0, 0), (t0 + 0.8, 46))) * (t >= t0))
    m = np.maximum(m, around(HX, HY, key(t, (20.8, 0), (23.4, 150))) * (t > 20.8))
    near = 0
    for n, (t0, (x, y)) in enumerate(TORCHES[:4]):
        if t < t0: continue
        m = np.minimum(m, 1 - np.clip((key(t, (t0, 0), (t0 + 0.8, 46), (30.0, 46), (30.6, 60)) - np.hypot(X - x, Y - y)) / 14, 0, 1))
    if t > 30.2: m *= 1 - np.clip((key(t, (30.2, 0), (31.0, 44)) - np.maximum(0, np.hypot(X - 298, (Y - 246)) - 30)) / 30, 0, 1) * 0.0
    if t > 33.0: m *= key(t, (33.0, 1), (35.5, 0.0))                   # it withers with the light
    if t > 43.8: m = np.maximum(m, around(HX, HY, key(t, (43.8, 0), (47.6, 215))))
    return m


def lamps(t):
    """How bright each light of the hall burns: she drinks them one after another."""
    back = key(t, (43.4, 0), (45.6, 1))
    d = lambda a: max(key(t, (a, 1), (a + 0.7, 0)), back)
    return dict(fires=d(33.7), bowls=d(34.3), caps=max(d(34.9), 0.0))


def torch_level(t, n):
    t0 = TORCHES[n][0]
    if t < t0: return 0
    if n < 4: return max(key(t, (34.4 + n * 0.12, 1), (35.1 + n * 0.12, 0)), key(t, (44.0, 0), (45.4, 1)))
    return key(t, (41.2, 1), (42.7, 0.25), (42.82, 0))


# ---- small things in the air: worked out from the time alone, so that any frame can be made by itself ----

def burst(im, t, t0, x, y, tones, n=16, speed=70, long=0.6, seed=0, big=False, up=60, dim=1.0):
    """Chips thrown from a place."""
    u = t - t0
    if not 0 <= u < long: return
    for k in range(n):
        a = h(k, seed, 1) * 2 * np.pi
        v = speed * (0.35 + 0.65 * h(k, seed, 2))
        fall = long * (0.6 + 0.4 * h(k, seed, 3))
        if u > fall: continue
        X, Y = int(x + np.cos(a) * v * u), int(y + np.sin(a) * v * 0.7 * u - up * u + 150 * u * u)
        c = tones[int(h(k, seed, 4) * len(tones))] * dim
        w = 1 + (h(k, seed, 5) > 0.55) + (2 if big and h(k, seed, 6) > 0.4 else 0)
        if 0 < X < im.shape[1] - 5 and 0 < Y < im.shape[0] - 5:
            im[Y:Y + w, X:X + w] = c
            im[Y + w - 1, X:X + w] = c * 0.6


def puff(im, t, t0, x, y, r, tones, long=0.55, dim=1.0):
    """Dust driven out over the floor in a ring."""
    u = since(t, t0, long)
    if u < 0: return
    for k in range(70):
        a = k / 70 * 2 * np.pi
        d = r * (0.35 + 0.65 * (1 - (1 - u) ** 2)) * (0.86 + 0.2 * h(k, 3, 7))
        w = int(5 * (1 - u) * (0.5 + h(k, 4, 7)))
        X, Y = int(x + np.cos(a) * d), int(y + np.sin(a) * d * 0.9 - u * 3)
        for q in range(w):
            for j in range(max(1, w - q)):
                if 0 <= X + j < im.shape[1] and 0 <= Y - q < im.shape[0]: im[Y - q, X + j] = tones[2 if q == w - q - 1 else 1 if j < 1 else 0] * dim


def drawn(im, t, t0, t1, a, b, n, tone, seed=0):
    """Motes of light drawn from one place to another."""
    for k in range(n):
        s = t0 + (t1 - t0) * h(k, seed, 11)
        u = (t - s) / 0.9
        if not 0 <= u < 1: continue
        e = u * u * (3 - 2 * u)
        x = a[0] + (b[0] - a[0]) * e + np.sin(u * 5 + k) * 9 * (1 - u) + (h(k, seed, 12) - 0.5) * 14 * (1 - u)
        y = a[1] + (b[1] - a[1]) * e + np.cos(u * 4 + k * 2) * 7 * (1 - u) - np.sin(u * np.pi) * 22
        X, Y = int(x), int(y)
        if 1 < X < im.shape[1] - 3 and 1 < Y < im.shape[0] - 3:
            im[Y, X] = tone[4]; im[Y, X + 1] = tone[3]; im[Y + 1, X] = tone[3]
            x0, y0 = int(X - (b[0] - a[0]) * 0.03), int(Y - (b[1] - a[1]) * 0.03)
            if 1 < x0 < im.shape[1] - 3 and 1 < y0 < im.shape[0] - 3: im[y0, x0] = tone[2]


def place(deg, r=R): return CX * TILE + np.cos(np.radians(deg)) * r, CY * TILE + np.sin(np.radians(deg)) * r


@functools.lru_cache(maxsize=None)
def root_at(high, seed): return thorn(high, seed)


@functools.lru_cache(maxsize=None)
def stands(facing, step, held): return figure(LOOKS[1], facing, step, tool("pick", "Stone") if held else None)


FLAME = [sprite("torch-0")] if os.path.isdir("build/shots/sprites") else None


def frame(p, n):
    t = n / FPS
    pose, mx, my, roar = her(t)
    sheet, shine_ = mother(pose, (290, 240), (145, 160))
    things = [(my, sheet, mx, my, (int(mx), int(my + 6)), shine_)]
    x, y, facing, turned_, step, held = player(t)
    f = stands(facing, step, held)
    things.append((y + 1, flipped(f) if turned_ else f, x, y, (int(x), int(y) + 2), None))
    lights = []
    for k, (t0, (tx, ty)) in enumerate(TORCHES):
        if t < t0: continue
        a = torch_level(t, k)
        s, g = FLAME[0]
        things.append((ty + 1, s, tx, ty, (tx, ty + 3), g if a > 0.1 else None))
        lights.append((tx, ty - 2, 5.4, WARM_, a * (0.94 + 0.06 * np.sin(t * 17 + k * 2))))
    dark = key(t, (33.7, 0), (35.9, 1), (43.3, 1), (45.2, 0))
    free = key(t, (43.0, 0), (46.0, 1))
    lights.append((x, y - 6, mix(4.6, 3.0, dark), WARM_, mix(0.34, 0.46, dark)))
    lights.append((mx, my - 6, 7.0, mix(np.array((0.96, 1.05, 0.78)), np.array((0.86, 1.04, 0.92)), ease((t - 4.6) / 2) * (1 - free)), ((0.95 - 0.27 * free) * pose.light + 0.25 * roar) * (1 - pose.sink * 0.5)))
    if pose.eyes == "amber" and pose.sink < 0.6: lights.append((mx, my + 30, 3.6, (1.2, 0.62, 0.22), 0.34 + 0.25 * dark))
    lights.append((HX, HY, 10.5, (1.0, 1.04, 0.74), free * 0.55))
    for (t0, t1, t2, a, b) in WAVES:                                                                                          # the roots bring some of the ring's light up with them
        for k in (0.2, 0.5, 0.8): lights.append((*(np.array(place(a, R - 8)) * (1 - k) + np.array(place(b, R - 8)) * k), 3.6, TEAL_, key(t, (t0, 0), (t0 + 0.3, 0.30), (t1, 0.34), (t1 + 0.2, 0.62), (t2, 0.55), (t2 + 0.4, 0))))
    # the signs of the ring
    signs = np.zeros(SIGNS)
    for k in range(SIGNS):
        off = abs(((k + 0.5) / SIGNS * 360 - 90 + 180) % 360 - 180) / 180
        on = ease((t - 3.1 - off * 1.4) / 0.35)
        signs[k] = on * (0.62 + 0.2 * np.sin(t * 2.4 + k)) * (1 - 0.86 * dark) * (1 if t < 43 else 1 - free * 0.8)
        for (t0, t1, _, a, b) in WAVES:
            d = ((k + 0.5) / SIGNS * 360 - a) % 360
            if t0 <= t < t1 + 0.3 and (min(d, 360 - d) < 15 or abs(d - (b - a)) < 15): signs[k] = 1.0 if int((t - t0) * 8) % 2 == 0 or t > t1 else 0.45
        if pose.stage == 3: signs[k] *= key(t, (42.8, 1), (44.5, 0.25))
    base = float(np.mean(signs)) * 0.8 if t < 33.7 or t > 43 else 0.06
    # roots that break up through the floor
    for (t0, t1, t2, a, b) in WAVES:
        (xa, ya), (xb, yb) = place(a, R - 8), place(b, R - 8)
        many = int(np.hypot(xb - xa, yb - ya) // 17)
        for k in range(many + 1):
            u = k / many
            rx, ry = xa + (xb - xa) * u, ya + (yb - ya) * u + 8
            at = t1 + 0.12 * abs(u - 0.5) * 2 + 0.03 * k
            if at <= t < t2 + 0.3:
                high = int(key(t, (at, 4), (at + 0.12, 32), (at + 0.22, 28), (t2 - 0.1, 28), (t2 + 0.3, 2)) // 4 * 4)
                things.append((ry + 1, root_at(max(4, high), k + int(a) % 5), rx, ry, (int(rx), int(ry) + 3), None))
            elif t0 + 0.15 <= t < at: things.append((ry - 12, crack_open(k, 5 + int((t - t0) * 9)), rx, ry - 6, None, None))
    moss = grown(t, p)
    glow_ = shine(p, signs, base)

    def paint(img, glow):
        glow_(img, glow)
        for (hx, hy, hz) in [q for q in (pose.left, pose.right) if q is not None and q[2] > 4]:                             # the shadow of a raised hand: where it will fall
            r = 23 - hz * 0.11
            X, Y = mx + hx, my + hy * 0.9 - 4
            d = ((p.xx - X) / r) ** 2 + ((p.yy - Y) / (r * 0.82)) ** 2
            img[d < 1] *= 0.26
            img[(d >= 1) & (d < 1.22) & ((p.xx + p.yy) % 2 == 0)] *= 0.45
        d = ((p.xx - x) / 6.4) ** 2 + ((p.yy - y) / 2.6) ** 2
        img[d < 1] *= 0.66
        if pose.sink < 0.7:
            d = ((p.xx - mx - 5) / 45) ** 2 + ((p.yy - my + 5) / 26) ** 2
            img[d < 1] *= 0.62
        elif t > 22.2:                                                                                                        # the moss heaves where she swims
            q = np.hypot((p.xx - mx) / 1.0, (p.yy - my + 4) / 0.85)
            for r, c in ((17, 1.35), (20, 0.62), (26 + int(t * 9) % 4, 1.22), (29 + int(t * 9) % 4, 0.7)):
                img[(np.abs(q - r) < 1.2) & (hashes(p.xx // 3, p.yy // 2, int(t * 8)) > 0.18)] *= c

    def over(im):
        dim = 1 - 0.62 * dark
        # what blows and slams throw up
        for k, (t0, side) in enumerate(SWINGS):
            tt = t0 + HIT
            px, py = line(t0, *WALK)
            bx, by = (px + side * 17, py - 12) if k < 6 else (px + side * 15, py - 11)
            last = k in (2, 5, 11, 14)
            burst(im, t, tt, bx, by, PALE[2:], 14 if not last else 46, 80 if not last else 125, 0.5 if not last else 0.95, k, big=last or k == 7, up=55 if not last else 85, dim=dim if k < 14 else 1)
            u = t - tt
            if 0 <= u < 0.09:                                                                                                 # the spark of it
                for q in range(-6, 7):
                    for (i, j) in ((q, 0), (0, q)) if abs(q) > 2 else ((q, q), (q, -q), (q, 0), (0, q)): im[int(by) + j, int(bx) + i] = (255, 250, 220)
        for k, (t0, (sx, sy)) in enumerate(SLAMS):
            puff(im, t, t0, sx, sy - 4, 44, [FUR[1], FUR[3], FUR[5]])
            burst(im, t, t0, sx, sy - 4, FUR[2:6] + [JADE[4], JADE[5]], 26, 100, 0.6, 40 + k, up=70)
        for (t0, _) in ROARS: puff(im, t, t0 + 0.15, mx, my + 4, 104, [GLOW[1], GLOW[2], GLOW[3]] if t < 20 else [AMBER[0], AMBER[1], AMBER[2]], 0.6)
        if t < 7: 
            for k in range(5): burst(im, t, 4.6 + k * 0.42, mx + (h(k, 1, 5) - 0.5) * 70, my - 6, FUR[1:5] + [JADE[3]], 16, 55, 0.7, 70 + k, up=40)
        for t0 in (21.5, 25.6, 30.4): burst(im, t, t0, *where(t0), FUR[1:6], 34, 95, 0.7, int(t0), up=60)
        for (t0, t1, t2, a, b) in WAVES:
            (xa, ya), (xb, yb) = place(a, R - 8), place(b, R - 8)
            for k in range(7): burst(im, t, t1 + 0.03 * k, xa + (xb - xa) * k / 6, ya + (yb - ya) * k / 6, JADE[2:6], 9, 60, 0.5, 90 + k, up=60, dim=0.8)
        # she drinks the light: out of every flame, to her antlers
        if 33.6 < t < 36.4:
            for k, (a, t0, tone) in enumerate([((14.5 * 16, 318), 33.6, list(FIRE.values())[1:]), ((21.5 * 16, 318), 33.7, list(FIRE.values())[1:]), ((15.5 * 16, 112), 34.2, GLOW), ((20.5 * 16, 112), 34.3, GLOW), ((145, 86), 34.8, GLOW), ((437, 82), 34.8, GLOW), ((144, 288), 34.8, GLOW), ((438, 262), 34.9, GLOW),
                                               *[(TORCHES[q][1], 34.4 + q * 0.1, list(FIRE.values())[1:]) for q in range(4)]]):
                drawn(im, t, t0, t0 + 0.7, a, (mx + (-36 if a[0] < mx else 36), my - 84), 16, tone, k)
        if 41.2 < t < 42.8: drawn(im, t, 41.2, 42.2, (300, 280), (mx, my + 20), 22, list(FIRE.values())[1:], 77)
        if free > 0: daylight(p, im, CX, CY + 1.2, int(50 + 90 * free), 0.10 * free, t)
        elif t < 7: daylight(p, im, CX, CY + 0.6, 84, 0.18 * key(t, (4.5, 1), (6.8, 0.15)), t)
        elif t < 34: daylight(p, im, CX, CY + 0.6, 84, 0.18 * 0.15 * (1 - dark), t)
        if t > 44.5:                                                                                                          # petals, coming down
            for k in range(46):
                u = ((t - 44.5) * (0.10 + 0.07 * h(k, 1, 31)) + h(k, 2, 31)) % 1
                if (t - 44.5) < h(k, 2, 31) * 1.5: continue
                X, Y = int(170 + h(k, 3, 31) * 240 + np.sin(t * 1.5 + k) * 7), int(90 + u * 250)
                im[Y, X] = (255, 214, 228); im[Y, X + 1] = (236, 150, 186)
        for (a, long, most) in ((42.82, 0.55, 0.9), (0.0, 0.7, -1.0), (50.1, 0.9, -1.0)):                                       # a flash as the mask breaks; dark at both ends
            u = since(t, a, long)
            if u < 0: continue
            if most > 0: im[:] = im * (1 - most * (1 - u)) + np.array([246, 255, 236]) * most * (1 - u)
            else: im *= u if a == 0 else 1 - u

    im = p.frame(things, levels=lamps(t), lights=lights, ambient=tuple(mix(np.array((0.14, 0.14, 0.22)), np.array((0.045, 0.05, 0.10)), dark) + np.array((0.08, 0.09, 0.07)) * free), moss=moss, bloom=key(t, (44.6, 0), (48.4, 1)), paint=paint, over=over)
    # where the eye is
    shake = 0.0
    for (t0, _) in SLAMS: shake += 4.0 * max(0, 1 - (t - t0) / 0.4) if t >= t0 else 0
    for (t0, long) in ROARS: shake += 2.2 if since(t, t0, long) >= 0 else 0
    for t0 in [s[0] + HIT for s in SWINGS]: shake += 1.6 * max(0, 1 - (t - t0) / 0.15) if t >= t0 else 0
    if 4.4 < t < 6.6: shake += 1.2
    if since(t, 42.82, 0.6) >= 0: shake += 4 * (1 - since(t, 42.82, 0.6))
    cx = 288 + 0.22 * (key(t, (0, 288), *[(a + 0.25, float(b[0])) for a, b in WALK[1:]]) - 288) + shake * np.sin(n * 2.6)
    cy = key(t, (0, 132), (0.8, 132), (3.3, 211), (43.5, 211), (46.5, 206)) + shake * np.cos(n * 3.7) * 0.8
    x0, y0 = int(min(max(0, cx - VW / 2), p.W - VW)), int(min(max(0, cy - VH / 2), p.H - VH))
    return np.clip(im[y0:y0 + VH, x0:x0 + VW], 0, 255).astype(np.uint8), pose


# ---- what is said on the screen ----

SAID = [(0.5, 4.2, "The overgrown temple", "She sleeps here. She looks like a hill."),
        (7.6, 12.3, "1  Her hands", "A shadow follows you. The hand sticks: mine off the stone cuff."),
        (18.1, 20.6, "She bows", "Now her mask is within reach."),
        (21.2, 26.2, "2  Her moss", "She swims wherever moss grows."),
        (26.5, 30.6, "2  Her moss", "Moss draws back from torches. Strand her."),
        (33.5, 36.5, "3  Her hunger", "She drinks every light in the hall."),
        (36.6, 40.0, "3  Her hunger", "The signs flash where roots will break through."),
        (40.0, 42.7, "3  Her hunger", "She comes for a torch. Be there."),
        (45.2, 50.4, "Free", "You never hurt her. The mask was never hers.")]


def tag(pose, t):
    """Instead of a bar of health: the three stones that bind her, as they are."""
    s = Image.new("RGBA", (96, 26), (0, 0, 0, 0))
    a = np.zeros((26, 96, 4), np.uint8)
    dot = lambda x, y, c: a.__setitem__((y, x), (*[int(v) for v in c], 255))
    for x0, state in ((14, pose.cuffs[0]), (70, pose.cuffs[1])):
        for y in range(12):
            for x in range(12):
                d = np.hypot(x - 5.5, y - 5.5)
                if 3.0 < d < 5.9:
                    c = PALE[5 if x + y < 9 else 3] if state < 2 else hexc("#2c3340")
                    if state == 1 and abs(x - y + 1) < 1.1: c = PALE[0]
                    dot(x0 + x, y + 7, c)
    face, eyes = mask(pose.stage, pose.eyes, 100, 22, 24)
    for sheet in (face, eyes):
        for Y, X in zip(*np.nonzero(sheet.on)):
            x, y = X - sheet.ox + 48, Y - sheet.oy + 13
            if 0 <= x < 96 and 0 <= y < 26: dot(x, y, sheet.rgb[Y, X])
    return Image.fromarray(a)


def written(rgb, pose, t):
    im = Image.fromarray(rgb).convert("RGBA")
    if 7.0 < t < 44.2: im.alpha_composite(tag(pose, t), (VW - 92, VH - 32))
    for (a, b, big, small) in SAID:
        if not a <= t < b: continue
        k = min(1, (t - a) / 0.25, (b - t) / 0.25)
        lay = Image.new("RGBA", im.size, (0, 0, 0, 0))
        d = ImageDraw.Draw(lay)
        d.fontmode = "1"
        f1, f2 = ImageFont.truetype(FONT, 16), ImageFont.truetype(FONT, 8)
        w = int(max(d.textlength(big, font=f1), d.textlength(small, font=f2))) + 20
        x0, y0 = (VW - w) // 2, 5
        d.rectangle((x0, y0, x0 + w, y0 + 31), fill=(14, 20, 26, int(178 * k)))
        d.text((VW // 2, y0 + 10), big, font=f1, fill=(253, 238, 168, int(255 * k)), anchor="mm")
        d.text((VW // 2, y0 + 23), small, font=f2, fill=(236, 240, 224, int(255 * k)), anchor="mm")
        im = Image.alpha_composite(im, lay)
    return np.asarray(im.convert("RGB"))


def part(job):
    k, many, first, last, folder = job
    cv2.setNumThreads(1)
    p = temple().ready()
    for n in range(first + k, last, many):
        rgb, pose = frame(p, n)
        cv2.imwrite(os.path.join(folder, "%04d.png" % n), written(rgb, pose, n / FPS)[..., ::-1])


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else "build/mockups/places/fight.mp4"
    first, last = (int(sys.argv[2]), int(sys.argv[3])) if len(sys.argv) > 3 else (0, int(LONG * FPS))
    folder = "build/mockups/places/frames"
    os.makedirs(folder, exist_ok=True)
    for f in os.listdir(folder): os.remove(os.path.join(folder, f))
    many = max(1, mp.cpu_count())
    with mp.Pool(many) as pool: pool.map(part, [(k, many, first, last, folder) for k in range(many)])
    subprocess.run(["ffmpeg", "-loglevel", "error", "-y", "-framerate", str(FPS), "-start_number", str(first), "-i", folder + "/%04d.png", "-vf", "scale=%d:%d:flags=neighbor" % (VW * ZOOM, VH * ZOOM), "-r", "30",
                    "-c:v", "libx264", "-preset", "slow", "-crf", "17", "-pix_fmt", "yuv420p", "-movflags", "+faststart", out], check=True)
    print(out, last - first, "frames")
