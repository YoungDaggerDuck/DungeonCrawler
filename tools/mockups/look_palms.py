# Palms for the oasis (the skywell, in the cinderways): mock-ups only, for the owner to choose from (20 December 2026, 00:47:
# "Now for oasis! Suggest 5-10 palm like trees in line with what we have discussed!"). Nothing here is in the game yet.
#
# They are painted in code in the hand of the owner's broadleaf and birch (docs/art/licensed/01-trees.png, decision 0090):
# no outline, light from the upper left, a few clean tones a part, the leaves in the broadleaf's own greens (or a dusty
# blue-green for the date palm), the bark in its browns. Each stands on the oasis's grass with the foot the owner drew for
# rocks and logs (decision 0097: a deep green down its sides, a skirt of blades), and casts its shadow from its own pixels,
# down and to the right.
#
# A palm is a trunk and a crown. The trunk is a curve from its foot to its crown, its width narrowing, its bark lit on the
# left, banded with the scars of old fronds (the band dips at the sides, so it reads round). A crown of feather fronds is
# spines arching out and drooping, each with leaflets hanging from both sides, longest at its middle, drawn back to front:
# those behind darker, those facing the light lighter. A fan palm's crown is round fans of ribs, each on a stalk.
#
#   python3 -I tools/mockups/look_palms.py [folder]      (build/mockups/palms by default)

import importlib.util
import math
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


def hexc(s):
    s = s.lstrip("#")
    return np.array([int(s[i:i + 2], 16) for i in (0, 2, 4)], dtype=float)


# The broadleaf's own greens, darkest first, and a dusty blue-green for the date palm.
LEAF = [hexc(c) for c in ("#022614", "#073d23", "#0d5b2a", "#1a7e3b", "#249c4c", "#3daf58")]
DUSTY = [hexc(c) for c in ("#132c27", "#1f4439", "#2f5f4c", "#467c60", "#5f9a74", "#7eb48a")]
# Its bark, and a greyer bark for the date and fan palms.
BARK = [hexc(c) for c in ("#472514", "#61341e", "#835b34", "#96693d", "#ab7744")]
GREY_BARK = [hexc(c) for c in ("#3f3328", "#5a4a3b", "#77654f", "#927d62", "#ab977a")]
# Dry fronds hanging under a crown, coconuts, dates.
DRY = [hexc(c) for c in ("#5f3d1c", "#7d5a2e", "#9c7a44", "#b8975c")]
NUT = [hexc(c) for c in ("#3f3f18", "#5c5a24", "#7c7734", "#9a9446")]
DATE = [hexc(c) for c in ("#7a3416", "#a8521c", "#d27b28", "#eea540")]


class Canvas:
    def __init__(self, w, h):
        self.w, self.h = w, h
        self.rgb = np.zeros((h, w, 3))
        self.on = np.zeros((h, w), bool)

    def put(self, x, y, c):
        x, y = int(round(x)), int(round(y))
        if 0 <= x < self.w and 0 <= y < self.h:
            self.rgb[y, x] = c
            self.on[y, x] = True

    def crop(self):
        ys, xs = np.nonzero(self.on)
        return self.rgb[ys.min():ys.max() + 1, xs.min():xs.max() + 1], self.on[ys.min():ys.max() + 1, xs.min():xs.max() + 1]


def bezier(p0, p1, p2, t):
    a = (1 - t) ** 2
    b = 2 * (1 - t) * t
    c = t * t
    return a * p0[0] + b * p1[0] + c * p2[0], a * p0[1] + b * p1[1] + c * p2[1]


def trunk(cv, foot, top, bend, w0, w1, bark, ring=3, flare=1.5, rough=False):
    """A trunk from its foot to its crown: a curve through the bend, w0 wide at the foot and w1 at the top, lit on the left,
    banded with frond scars every `ring` pixels up it (a rough one has its scars as diamonds)."""
    steps = 400
    pts = [bezier(foot, bend, top, i / steps) for i in range(steps + 1)]
    length = 0.0
    arc = [0.0]
    for i in range(1, len(pts)):
        length += math.hypot(pts[i][0] - pts[i - 1][0], pts[i][1] - pts[i - 1][1])
        arc.append(length)
    rows = {}
    for (x, y), s in zip(pts, arc):
        t = s / length
        hw = (w0 + (w1 - w0) * t) / 2 + flare * max(0.0, 1 - t * 6) ** 2
        yy = int(round(y))
        if yy not in rows:
            rows[yy] = (x, hw, s)
    for yy, (x, hw, s) in rows.items():
        left, right = int(math.floor(x - hw + 0.5)), int(math.floor(x + hw - 0.5))
        n = max(1, right - left + 1)
        for i, xx in enumerate(range(left, right + 1)):
            u = (i + 0.5) / n
            tone = 4 if u < 0.22 else 3 if u < 0.45 else 2 if u < 0.75 else 1
            if n <= 3:
                tone = (3, 2, 1)[min(i, 2)] if n == 3 else (3, 1)[min(i, 1)]
            side = abs(u - 0.5) * 2
            phase = (s + side * 1.6) % ring
            if rough:
                # diamonds: scars offset every other band
                band = int((s + side * 1.6) // ring)
                if phase < 1 and ((i + band) % 2 == 0):
                    tone = max(0, tone - 2)
                elif phase < 1:
                    tone = max(0, tone - 1)
            elif phase < 1:
                tone = max(0, tone - 2)
            elif phase < 2 and tone < 4:
                tone = min(4, tone + (1 if u < 0.6 else 0))
            cv.put(xx, yy, bark[tone])
    return pts[-1]


def frond(cv, c, angle, length, droop, wide, ramp, depth=0, step=1.0, lift=0.0, sweep=0.35, hang=0.9, ragged=0, upper=0.4):
    """A feather frond from c: its spine sets out at `angle` (degrees, 0 east, 90 up), arches and droops by `droop`. Along
    its top short leaflets catch the light; under it long ones hang, darker, `wide` long at the frond's middle, their tips
    darker still: so it reads as an arch lit along its top with a fringe hanging below. `depth` -1 darkens a frond behind,
    +1 lightens one in front. Light comes from the upper left."""
    a = math.radians(angle)
    dx, dy = math.cos(a), -math.sin(a)
    pts = []
    n = int(length * 4)
    for i in range(n + 1):
        s = i / n * length
        f = s / length
        x = c[0] + dx * s
        y = c[1] + dy * s + droop * f * f * length - lift * f * length
        pts.append((x, y, s))
    facing = -dx * 0.75 + (-dy) * 0.55
    base = 3 + depth + (1 if facing > 0.35 else -1 if facing < -0.45 else 0)
    top, hanging = [], []
    k = 0
    s_next = 1.0
    for i in range(1, len(pts)):
        x, y, s = pts[i]
        if s < s_next:
            continue
        s_next += step
        k += 1
        px, py, _ = pts[i - 1]
        tx, ty = x - px, y - py
        tl = math.hypot(tx, ty) or 1
        tx, ty = tx / tl, ty / tl
        f = s / length
        ln = wide * (math.sin(math.pi * min(1.0, 0.12 + f * 0.95)) ** 0.6)
        if ragged and (k * 7 + ragged) % 6 == 0:
            ln *= 0.5
        for side in (-1, 1):
            nx, ny = -ty * side, tx * side
            is_top = ny < 0
            lx, ly = nx + tx * sweep, ny + ty * sweep + (0.15 if is_top else hang)
            ll = math.hypot(lx, ly)
            lx, ly = lx / ll, ly / ll
            (top if is_top else hanging).append((x, y, lx, ly, ln * (upper if is_top else 1.0), is_top, f))
    def tone_of(t):
        return ramp[max(0, min(len(ramp) - 1, t))]
    for (x, y, lx, ly, ln, is_top, f) in hanging:
        steps = max(1, int(round(ln)))
        for j in range(1, steps + 1):
            t = base - 1 - (1 if j > steps * 0.6 else 0) - (1 if f > 0.8 else 0)
            cv.put(x + lx * j, y + ly * j, tone_of(t))
    for (x, y, s) in pts:
        if s > 0.5:
            cv.put(x, y + 1, tone_of(base))
    for (x, y, lx, ly, ln, is_top, f) in top:
        steps = max(1, int(round(ln)))
        for j in range(1, steps + 1):
            cv.put(x + lx * j, y + ly * j, tone_of(base + 1 - (1 if j == steps and steps > 1 else 0)))
    for (x, y, s) in pts:
        if s > 0.5:
            cv.put(x, y, tone_of(base + 1 + (1 if s < length * 0.6 else 0)))


def fan(cv, c, angle, radius, spread, ramp, squash=0.8, depth=0, stalk=0, ribs=13, bark=None, seed=0):
    """A fan leaf on a stalk from c out at `angle`: a pleated heart, then `ribs` pointed blades splitting from it with gaps
    between their tips, over `spread` degrees, flattened by `squash`. Blades alternate a lit fold and a shaded one."""
    a = math.radians(angle)
    cx, cy = c[0] + math.cos(a) * stalk, c[1] - math.sin(a) * stalk
    if stalk and bark is not None:
        for i in range(int(stalk) + 1):
            cv.put(c[0] + math.cos(a) * i, c[1] - math.sin(a) * i, bark[2] if i % 3 else bark[1])
    half = math.radians(spread / 2)
    facing_fan = -math.cos(a) * 0.7 + math.sin(a) * 0.6
    lift = 1 if facing_fan > 0.3 else -1 if facing_fan < -0.4 else 0
    heart = radius * 0.32

    def tone(t):
        return ramp[max(0, min(len(ramp) - 1, t))]

    # the heart
    n = int(spread * 1.5)
    for k in range(n + 1):
        t = -half + 2 * half * k / n
        ang = a + t
        fold = int((t + half) / (2 * half) * ribs)
        r = 0.5
        while r <= heart + 0.5:
            cv.put(cx + math.cos(ang) * r, cy - math.sin(ang) * r * squash, tone(3 + depth + lift + (0 if fold % 2 == 0 else -1)))
            r += 0.5
    # the blades: each a strip two pixels wide narrowing to a point
    for rb in range(ribs):
        t = -half + 2 * half * (rb + 0.5) / ribs
        ang = a + t
        reach = radius + (((rb * 37 + seed) % 5) - 2) * 0.5
        ux, uy = math.cos(ang), -math.sin(ang) * squash
        px, py = -uy, ux
        pl = math.hypot(px, py) or 1
        px, py = px / pl, py / pl
        r = heart
        while r <= reach:
            f = (r - heart) / max(0.1, reach - heart)
            w = 1.6 * (1 - f) + 0.4
            for o in (-w / 2, 0.0, w / 2):
                x = cx + math.cos(ang) * r + px * o
                y = cy - math.sin(ang) * r * squash + py * o
                lit = 1 if o < 0 else -1 if o > 0 else 0
                cv.put(x, y, tone(3 + depth + lift + (0 if rb % 2 == 0 else -1) + lit - (1 if f > 0.75 else 0)))
            r += 0.5


def nuts(cv, c, offsets, ramp):
    for ox, oy in offsets:
        x, y = c[0] + ox, c[1] + oy
        for (ex, ey, t) in ((0, 0, 2), (1, 0, 1), (0, 1, 1), (1, 1, 0), (-1, 0, 2), (0, -1, 3), (-1, -1, 3), (-1, 1, 1),
                            (1, -1, 2), (2, 0, 1), (2, 1, 0), (0, 2, 0), (1, 2, 0), (-1, 2, 1), (2, -1, 1)):
            cv.put(x + ex, y + ey, ramp[t])


def dates(cv, c, strands, ramp):
    for (ox, length, lean) in strands:
        for j in range(length):
            x = c[0] + ox + lean * j * 0.35
            y = c[1] + j
            cv.put(x, y, ramp[3 if j < length * 0.4 else 2])
            cv.put(x + 1, y, ramp[2 if j % 2 else 1])
            if j % 2 == 0:
                cv.put(x - 1, y, ramp[3])


def boot(cv, c, w, ramp):
    """The knot of frond bases where the crown meets the trunk."""
    for y in range(-2, 2):
        for x in range(-w, w + 1):
            if abs(x) + abs(y) * 1.5 <= w:
                cv.put(c[0] + x, c[1] + y, ramp[2 if x < 0 else 1])


# ---- the palms
#
# A crown is a list of fronds (angle, length, droop), drawn in three layers: behind (darker), round, and in front
# (lighter, drooping toward the viewer, so they are short).


def crown(cv, c, behind, round_, front, ramp, wide=5.0, **kw):
    """Fronds behind, round and in front; every other frond round the crown a step darker, so each reads on its own."""
    kw.setdefault("step", 1.3)
    for a, L, d in behind:
        frond(cv, c, a, L, d, wide * 0.85, ramp, depth=-1, **kw)
    for i, (a, L, d) in enumerate(round_):
        frond(cv, c, a, L, d, wide, ramp, depth=-(i % 2), **kw)
    for a, L, d in front:
        frond(cv, c, a, L, d, wide * 0.8, ramp, depth=1, **kw)


COCO_BEHIND = ((118, 20, 1.0), (62, 20, 1.0), (92, 17, 0.7))
COCO_ROUND = ((178, 27, 0.95), (2, 27, 0.95), (152, 25, 1.0), (28, 25, 1.0))
COCO_FRONT = ((205, 18, 0.7), (-25, 18, 0.7), (235, 12, 0.5), (-55, 12, 0.5))


def coconut_right():
    cv = Canvas(110, 100)
    top = trunk(cv, (46, 98), (60, 46), (40, 70), 7, 5, BARK, ring=3)
    c = (top[0], top[1] - 1)
    crown(cv, c, COCO_BEHIND, COCO_ROUND, (), LEAF)
    nuts(cv, (c[0], c[1] + 2), ((-3, 0), (2, 1), (-1, 3)), NUT)
    crown(cv, c, (), (), COCO_FRONT, LEAF)
    boot(cv, c, 2, LEAF)
    return "coconut palm, leaning", cv


def coconut_left():
    cv = Canvas(110, 100)
    top = trunk(cv, (62, 98), (46, 42), (66, 68), 7, 5, BARK, ring=3)
    c = (top[0], top[1] - 1)
    crown(cv, c, ((110, 19, 1.05), (70, 18, 1.1)), ((168, 26, 1.0), (14, 25, 1.0), (142, 23, 1.05), (40, 22, 1.05), (192, 21, 0.8)), (), LEAF)
    nuts(cv, (c[0], c[1] + 2), ((-2, 1), (2, 0)), NUT)
    crown(cv, c, (), (), ((-18, 17, 0.7), (222, 15, 0.6), (-50, 11, 0.5)), LEAF)
    boot(cv, c, 2, LEAF)
    return "coconut palm, the other way", cv


def date_palm():
    cv = Canvas(110, 100)
    top = trunk(cv, (54, 98), (54, 46), (55, 72), 9, 7, GREY_BARK, ring=3, rough=True)
    c = (top[0], top[1] - 1)
    kw = dict(sweep=0.7, hang=0.45, upper=0.6)
    crown(cv, c, ((104, 20, 0.35), (76, 20, 0.35), (128, 21, 0.45), (52, 21, 0.45)), (), (), DUSTY, wide=4.5, **kw)
    dates(cv, (c[0], c[1] + 3), ((-6, 9, -1.2), (-2, 11, -0.4), (2, 11, 0.4), (6, 9, 1.2)), DATE)
    crown(cv, c, (), ((168, 25, 0.6), (12, 25, 0.6), (192, 21, 0.6), (-12, 21, 0.6), (148, 23, 0.5), (32, 23, 0.5)),
          ((218, 14, 0.4), (-38, 14, 0.4)), DUSTY, wide=5, **kw)
    boot(cv, c, 3, DUSTY)
    return "date palm, with dates", cv


def twin():
    cv = Canvas(130, 100)
    t1 = trunk(cv, (62, 98), (42, 50), (56, 76), 6, 4, BARK, ring=3)
    t2 = trunk(cv, (65, 98), (86, 40), (74, 72), 6, 4, BARK, ring=3)
    for top in (t2, t1):
        c = (top[0], top[1] - 1)
        crown(cv, c, ((105, 16, 0.9), (68, 15, 1.0)), ((172, 21, 0.9), (10, 21, 0.9), (146, 19, 1.0), (36, 18, 1.0)),
              ((206, 14, 0.6), (-28, 14, 0.6)), LEAF, wide=5)
        boot(cv, c, 2, LEAF)
    return "twin palm, two from one foot", cv


def fan_palm():
    cv = Canvas(100, 100)
    top = trunk(cv, (50, 98), (50, 44), (49, 72), 7, 6, GREY_BARK, ring=2)
    c = (top[0], top[1])
    # a skirt of dry fans hanging down the trunk under the crown
    for k, x in enumerate(range(-7, 8)):
        length = 11 + (k * 5) % 5
        for j in range(length):
            cv.put(c[0] + x + 0.22 * j * (1 if x > 0 else -1 if x < 0 else 0), c[1] + 2 + j,
                   DRY[max(0, (2 if x < 0 else 1) + (1 if j < 3 else 0) - (1 if (k + j) % 4 == 0 else 0))])
    for a, r, sp, sq, st in ((96, 12, 260, 0.7, 7), (58, 11, 250, 0.8, 8), (128, 11, 250, 0.8, 8)):
        fan(cv, c, a, r, sp, LEAF, squash=sq, depth=-1, stalk=st, bark=GREY_BARK, seed=a)
    for a, r, sp, sq, st in ((172, 12, 260, 0.85, 9), (8, 12, 260, 0.85, 9), (148, 11, 240, 0.9, 6), (32, 11, 240, 0.9, 6)):
        fan(cv, c, a, r, sp, LEAF, squash=sq, depth=0, stalk=st, bark=GREY_BARK, seed=a)
    for a, r, sp, sq, st in ((212, 9, 240, 0.8, 5), (-32, 9, 240, 0.8, 5), (88, 9, 270, 0.55, 2)):
        fan(cv, c, a, r, sp, LEAF, squash=sq, depth=1, stalk=st, bark=GREY_BARK, seed=a)
    return "fan palm, with a skirt", cv


def young():
    cv = Canvas(90, 60)
    c = (45, 52)
    crown(cv, c, ((100, 17, 0.75), (70, 16, 0.8), (126, 16, 0.85), (50, 15, 0.9)),
          ((162, 20, 0.8), (18, 20, 0.8), (142, 18, 0.75), (38, 18, 0.75)),
          ((196, 13, 0.5), (-16, 13, 0.5)), LEAF, wide=5, lift=0.25)
    boot(cv, (c[0], c[1] + 1), 3, LEAF)
    return "young palm, no trunk yet", cv


def palmetto():
    cv = Canvas(90, 60)
    c = (45, 54)
    for a, r, sp, sq, st in ((96, 10, 260, 0.75, 12), (60, 9, 250, 0.8, 11), (130, 9, 250, 0.8, 11)):
        fan(cv, c, a, r, sp, LEAF, squash=sq, depth=-1, stalk=st, bark=BARK, seed=a)
    for a, r, sp, sq, st in ((156, 10, 260, 0.85, 10), (24, 10, 260, 0.85, 10)):
        fan(cv, c, a, r, sp, LEAF, squash=sq, depth=0, stalk=st, bark=BARK, seed=a)
    for a, r, sp, sq, st in ((188, 8, 240, 0.8, 6), (-8, 8, 240, 0.8, 6), (100, 7, 260, 0.6, 4)):
        fan(cv, c, a, r, sp, LEAF, squash=sq, depth=1, stalk=st, bark=BARK, seed=a)
    return "palmetto, a low fan bush", cv


def slender():
    cv = Canvas(100, 110)
    top = trunk(cv, (44, 108), (56, 34), (38, 70), 5, 3, BARK, ring=3, flare=1.0)
    c = (top[0], top[1] - 1)
    # windswept: its fronds blown east
    crown(cv, c, ((112, 14, 0.7), (72, 16, 0.9)), ((150, 14, 1.5), (24, 23, 0.75), (4, 22, 0.85), (48, 19, 0.95)),
          ((-18, 17, 0.7), (-42, 12, 0.5)), LEAF, wide=5)
    boot(cv, c, 1, LEAF)
    return "tall slender, windswept", cv


def doum():
    cv = Canvas(120, 100)
    fork = trunk(cv, (60, 98), (60, 70), (61, 85), 7, 6, GREY_BARK, ring=3)
    t1 = trunk(cv, fork, (40, 44), (49, 58), 5, 4, GREY_BARK, ring=3, flare=0)
    t2 = trunk(cv, fork, (80, 40), (72, 56), 5, 4, GREY_BARK, ring=3, flare=0)
    for top in (t2, t1):
        c = (top[0], top[1])
        for a, r, sp, sq, st in ((96, 9, 260, 0.7, 5), (58, 8, 250, 0.8, 6), (128, 8, 250, 0.8, 6)):
            fan(cv, c, a, r, sp, LEAF, squash=sq, depth=-1, stalk=st, bark=GREY_BARK, seed=a)
        for a, r, sp, sq, st in ((166, 9, 260, 0.85, 7), (14, 9, 260, 0.85, 7), (204, 7, 240, 0.8, 5), (-24, 7, 240, 0.8, 5)):
            fan(cv, c, a, r, sp, LEAF, squash=sq, depth=0, stalk=st, bark=GREY_BARK, seed=a)
        fan(cv, c, 90, 7, 270, LEAF, squash=0.6, depth=1, stalk=1, bark=GREY_BARK, seed=7)
    return "doum palm, forked", cv


def old_skirted():
    cv = Canvas(110, 100)
    top = trunk(cv, (54, 98), (56, 44), (51, 72), 9, 7, BARK, ring=3, rough=True)
    c = (top[0], top[1])
    # dead fronds hanging down under the crown
    for a, L in ((-80, 20), (-100, 20), (-64, 17), (-116, 17), (-90, 18), (-50, 13), (-130, 13)):
        frond(cv, (c[0], c[1] + 2), a, L, 0.05, 3, DRY, depth=-1, sweep=0.15, hang=0.1, upper=1.0, step=1.2)
    crown(cv, c, ((106, 18, 0.65), (74, 18, 0.65)), ((172, 25, 0.8), (8, 25, 0.8), (146, 22, 0.8), (34, 22, 0.8)),
          ((206, 15, 0.55), (-26, 15, 0.55)), LEAF, wide=5.5, ragged=3)
    boot(cv, c, 3, LEAF)
    return "old palm, dead fronds hanging", cv


PALMS = [coconut_right, coconut_left, date_palm, twin, fan_palm, young, palmetto, slender, doum, old_skirted]


# ---- the oasis's ground, and the sheets

rock = load_module("look_rock")
SILT = [hexc(c) for c in ("#c9b99f", "#d3c4aa", "#dccfb6", "#e5d9c2")]       # the pale silt of the rim, in the sun
ASH = [hexc(c) for c in ("#8b93a2", "#939bab", "#9ba3b3", "#a3abbb")]       # the cinderways' ash under the sky
WATER = [hexc(c) for c in ("#1f8a93", "#2a979d", "#35a3a7", "#41aeb0", "#8fd4cf")]


def footed(rgb, on, seed):
    """The owner's foot (decision 0097), but the deep green down the sides only over the lowest four rows: a tall thing is
    shaded by the grass at its foot alone."""
    h = on.shape[0]
    out_rgb, out_on = rock.footed(rgb, on, seed=seed, greens=rock.ROCK4_OURS)
    shade = hexc(rock.ROCK4_OURS["R"])
    for y in range(0, h - 4):
        for x in range(out_on.shape[1]):
            if out_on[y, x] and (out_rgb[y, x] == shade).all():
                inner = x - 3
                if not (0 <= inner < on.shape[1] and on[y, inner]):
                    out_on[y, x] = False
    return out_rgb, out_on


def shadow_of(img, rgb, on, ox, oy, foot_y, alpha=0.36):
    """Its shadow from its own pixels: each lifted pixel thrown down and to the right by its height over the foot."""
    H, W = on.shape
    hit = np.zeros(img.shape[:2], bool)
    for y in range(H):
        for x in range(W):
            if not on[y, x]:
                continue
            hgt = foot_y - (oy + y)
            if hgt < 2:
                continue
            sx, sy = ox + x + int(hgt * 0.30), foot_y + int(hgt * 0.12)
            for ex in (0, 1):
                if 0 <= sy < img.shape[0] and 0 <= sx + ex < img.shape[1]:
                    hit[sy, sx + ex] = True
    img[hit] = img[hit] * (1 - alpha) + np.array([20, 46, 26]) * alpha


def textured(w, h, ramp, seed):
    rng = np.random.default_rng(seed)
    img = np.zeros((h, w, 3))
    for y in range(h):
        for x in range(w):
            v = (math.sin(x * 0.37 + y * 0.11) + math.sin(y * 0.29 - x * 0.07) + rng.random() * 0.8)
            img[y, x] = ramp[int(np.clip((v + 2) / 4.8 * len(ramp), 0, len(ramp) - 1))]
    return img


def lay(img, rgb, on, ox, oy):
    for y in range(on.shape[0]):
        for x in range(on.shape[1]):
            if on[y, x] and 0 <= oy + y < img.shape[0] and 0 <= ox + x < img.shape[1]:
                img[oy + y, ox + x] = rgb[y, x]


try:
    FONT = ImageFont.load_default(size=18)
except TypeError:
    FONT = ImageFont.load_default()


def to_image(img, s):
    return Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((img.shape[1] * s, img.shape[0] * s), Image.NEAREST)


def label(im, text, x, y):
    ImageDraw.Draw(im).text((x, y), text, fill=(240, 244, 232), font=FONT, stroke_width=3, stroke_fill=(24, 36, 30))


def made():
    out = []
    for i, f in enumerate(PALMS):
        name, cv = f()
        rgb, on = cv.crop()
        rgb, on = footed(rgb, on, seed=i)
        out.append((name, rgb, on))
    return out


def lineup(palms, broadleaf, folder):
    """Every palm in a row on the oasis's grass, the owner's broadleaf at the start for the hand, at 3x."""
    things = [("the owner's broadleaf", *broadleaf)] + palms
    cell = 92
    W, H = cell * 6, 120 * 2
    img = rock.our_grass(W, H, seed=5)
    for i, (name, rgb, on) in enumerate(things):
        col, row = i % 6, i // 6
        h, w = on.shape
        ox, oy = col * cell + (cell - w) // 2, row * 120 + 116 - h
        shadow_of(img, rgb, on, ox, oy, oy + h - 2)
        lay(img, rgb, on, ox, oy)
    im = to_image(img, 3)
    for i, (name, _, _) in enumerate(things):
        col, row = i % 6, i // 6
        label(im, f"{i}" if i else "ref", col * cell * 3 + 6, row * 360 + 6)
    im.save(os.path.join(folder, "palms-lineup.png"))
    return im


def oasis(palms, folder):
    """An oasis at game scale: a pool of spring water, its rim of pale silt, grass round it, ash beyond; palms about it."""
    W, H = 300, 236
    img = textured(W, H, ASH, 2)
    grass = rock.our_grass(W, H, seed=9)
    silt = textured(W, H, SILT, 4)
    water = textured(W, H, WATER[:4], 6)
    cx, cy = 150, 142
    for y in range(H):
        for x in range(W):
            q = ((x - cx) / 132) ** 2 + ((y - cy) / 82) ** 2
            wob = 0.05 * math.sin(x * 0.11) + 0.04 * math.sin(y * 0.17 + 1)
            if q + wob < 0.30:
                img[y, x] = water[y, x]
            elif q + wob < 0.40:
                img[y, x] = silt[y, x]
            elif q + wob < 1.0:
                img[y, x] = grass[y, x]
    # a glint on the water
    for (x, y, n) in ((128, 130, 6), (160, 148, 4), (140, 158, 5)):
        for k in range(n):
            img[y, x + k] = WATER[4]
    # the palms, north first, round the rim on the grass
    spots = [(0, 60, 104), (2, 222, 100), (4, 110, 82), (3, 166, 78), (7, 262, 150), (9, 40, 190), (1, 236, 210),
             (5, 96, 212), (6, 186, 218), (8, 22, 140)]
    spots.sort(key=lambda s: s[2])
    for (k, x, y) in spots:
        _, rgb, on = palms[k]
        h, w = on.shape
        ox, oy = x - w // 2, y - h
        shadow_of(img, rgb, on, ox, oy, y - 2)
    for (k, x, y) in spots:
        _, rgb, on = palms[k]
        h, w = on.shape
        lay(img, rgb, on, x - w // 2, y - h)
    im = to_image(img, 3)
    im.save(os.path.join(folder, "palms-oasis.png"))
    return im


def singles(palms, folder):
    """Each palm alone at 5x, for a close look."""
    for i, (name, rgb, on) in enumerate(palms, 1):
        h, w = on.shape
        img = rock.our_grass(w + 30, h + 8, seed=i)
        shadow_of(img, rgb, on, 10, 4, 4 + h - 2)
        lay(img, rgb, on, 10, 4)
        im = to_image(img, 5)
        label(im, f"{i}. {name}", 8, 6)
        im.save(os.path.join(folder, f"palm-{i:02d}.png"))


def main(folder):
    os.makedirs(folder, exist_ok=True)
    lic = load_module("look_trees_licensed")
    rgb, on = lic.load()["broadleaf"]
    broadleaf = footed(rgb.astype(float), on, seed=11)
    palms = made()
    lineup(palms, broadleaf, folder)
    oasis(palms, folder)
    singles(palms, folder)
    for i, (name, _, on) in enumerate(palms, 1):
        print(f"look_palms: {i}. {name}, {on.shape[1]} by {on.shape[0]}")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "palms"))
