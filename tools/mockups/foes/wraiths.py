# Ten wraiths: cloaks with nobody in them, or somebody one would rather not have met. Made exactly as the little folk, the Stranger and the lantern-keeper are, in their size, their colours and their light (the owner, 1 January 2027, of four rounds that were not: "shading and details way different than other characters ... 10 wraiths from
# scratch for me to choose from! Top down 3 D perfect balance of simple, detail and matching our game!"). So: little_folk.One, its rounds and its stuffs; a round hood with nothing standing up from it; folds and a torn hem in the sculpture; and by hand only what is smaller than a fold: the eyes, and the edge of a hood, a pixel broad and
# without a gap.
#
#   python3 -W ignore tools/mockups/foes/wraiths.py out.png [which]
import math
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path[:0] = [p for p in (HERE, os.path.dirname(HERE)) if p not in sys.path]
import numpy as np
import aslant
import little_folk as L
from little_folk import One, Pose, BRASS, WOOD, cuff, plumes, ramp
from sculpt import BENT, BOX, CUT, DISC, EGG, IRON, KEEP, LIMB, RING, TURNED, place, turn

hx = L.hx; pi2 = 2 * math.pi
DARK = ramp("15122a 17142e 1a1732 1e1b38 231f40 282448 2e2a50"); GOLD = [hx(c) for c in ("#5a2f2a", "#8a5228", "#bd7d2c", "#e6ad3c", "#fcd35c", "#fff098")]
COLD, AMBER, ROSY = ("#f2fffd", "#8ef0f2", "#58c8ec", "#2c86c4"), ("#fff6c0", "#ffd257", "#ffb040", "#e07a2c"), ("#fff0e8", "#ff9c8c", "#f0605c", "#b03048")
BLUE, DEEPER = ramp("1f2146 29305e 354379 475a96 6379b2 8ea3cc c6d3e6"), ramp("1b2044 243060 2f457e 3e5f9c 5a80b8 86a8d2 c0d8ea")
WINE, FLAME = ramp("341428 501c34 74283e 983a46 b85a56 d68c74 f0c4a6"), ramp("1a3a9a 2660cc 3a92e8 5cc2f8 98e6fd d2f8ff ffffff")
MOSS, MOSSY, BONE = ramp("1f2b2c 2b4038 3e5a48 567659 76956e a3b78a d6dcb6"), ramp("24402c 33592f 4c7c36 6fa042 97bf56 c2d880 e8f0b6"), ramp("54405a 7c6470 a88e88 ceb8a2 e8d8bc f6ecd4 fffaea")
PLUM, LEAF, HORN, MASK = ramp("271b3e 372752 4e386e 6a508c 8c72a8 b49fc6 dfd2e6"), ramp("1f3a30 2d5434 437538 639644 8cb656 bcd480 e6eeb8"), ramp("3c2830 5c3e36 80593f a67c50 c8a26c e4c894 f8e8c4"), ramp("5c4650 84685e ae9078 d2ba98 ead8b6 f6ecd0 fffae8")
MOTH, FEELER, FUR, SPOT, PUPIL = ramp("2e2028 48323a 6a4c46 8f6c56 b39272 d2b894 eee0c0"), ramp("4a3438 6e4f48 96705a be9874 dcbf98 f0dfc0 fffaea"), ramp("5e4c50 84706a ae9a86 d2c2a4 eadfc2 f8f2dc ffffff"), ramp("2a1830 3c2038 542c40 703c40 8c5040 ac6c48 d09c64"), ramp("1a1226 1c142a 20182e 2a2038 3a2e4a 4a3c5c 5c4c70")
ASH, EMBERS = ramp("1f1d27 2c2a36 3c3a46 524f5a 6f6b72 96908e c6bdb0"), [hx(c) for c in ("#7a1c1c", "#b83420", "#ec6a24", "#ffab3c", "#ffe08a")]
SNOW, SNOWFUR, ICE = ramp("33406a 4a6496 6a8fb8 94b6d2 bcd6e4 deeef2 fbffff"), ramp("5c6a94 8494b6 b0bed2 d4dee6 ecf2f2 fafcf8 ffffff"), ramp("2a5a9c 3c86c4 5cb4de 8cd8f0 bcf0fa e4fcff ffffff")
UMBER, RED, BLADE = ramp("211a26 302630 443640 5e4a50 7e6666 a68c80 d4bea6"), ramp("4a1028 741c34 a82e3e d24a46 ee7a5c fbb088 ffe0bc"), ramp("3a4058 565e7a 7c86a0 a2adc0 c6d0dc e4ebf0 ffffff")


# ---- what they are put together from ------------------------------------------------------------------------------------------------------

def rags(n=8, deep=1.0, top=13.0, sharp=.2): return lambda p, nn, a: -deep * np.clip((top - p[:, 2]) / top, 0, 1) * (np.sin(np.arctan2(p[:, 0], p[:, 1]) * n) > sharp)
def pleat(n=8, deep=1.0, top=17.0, low=8.0, phase=0.0, sharp=.25): return lambda p, nn, a: -deep * np.clip(.25 + (top - p[:, 2]) / (top - low), 0, 1) * (np.sin(np.arctan2(p[:, 0], p[:, 1]) * n + phase) > sharp)
def seams(k=8.0, deep=1.0): """The seam over the middle of a hood, and a fold to either side of it."""; return lambda p, n, a: np.where(np.abs(p[:, 0]) < .45, -deep, np.where((np.abs(np.abs(p[:, 0]) - k * .52) < .5) & (p[:, 2] < k * .7), -.7, 0.0))
def cushion(p, n, a): return np.where(np.sin(p[:, 0] * 2.6) * np.sin(p[:, 1] * 2.6 + 1) > .35, .8, -.2)


def torn(s, r, z, of, n=10, turned_=9, wide=1.7, high=(2.4, 1.3), deep=.9, k=.4):
    """Notches round a hem, each of another height."""
    for i in range(n): a = math.radians(360 / n * i + turned_); s.egg(((r + .4) * math.sin(a), (r + .4) * deep * math.cos(a), z - .6), (wide, wide, high[0] + ((i * 5) % 3) * high[1]), of, op=CUT, k=k)


def strips(o, r, z, of, n=7, turned_=20, long=(3.0, 1.2), wide=1.5, tone=-.5, out=.4, w=.8):
    """Ends of cloth that hang below a hem."""
    s, b = o.s, o.body; s.group(b, .6)
    for i in range(n): a = math.radians(360 / n * i + turned_); l = long[0] + ((i * 4) % 3) * long[1]; v = o.wave(i * .21, w); s.bent((r * math.sin(a), r * .9 * math.cos(a), z + 1.4, wide), ((r + out * .5) * math.sin(a) + v * .4, (r + out * .5) * .9 * math.cos(a), z - l * .45, wide * .8), ((r + out) * math.sin(a) + v, (r + out) * .9 * math.cos(a), z - l, .3), of, tone=tone - .25 * (i % 2))


def skirt(o, of="cloak", z=1.6, R=(7.6, 7.9, 7.5, 7.0, 5.2), tone=-.5, n=8, deep=1.1, notches=9, high=(3.0, 1.8), long=(3.0, 1.2), turned_=14):
    """What hangs under the mantle: hollow, in rags toward the floor, and not quite down to it."""
    s, b = o.s, o.body; s.group(b, 2.4); s.turned((0, 0, 0), [(z, R[0]), (z + 2.4, R[1]), (z + 7.4, R[2]), (13.0, R[3]), (17.0, R[4])], of, tone=tone, tex=rags(n, deep, 15)); torn(s, R[0] + .2, z, of, notches, turned_, 1.8, high); strips(o, R[0] - 1.0, z + .4, of, 7, 20, long)


def mantle(o, of="cloak", low=8.4, R=(10.2, 10.0, 8.8, 5.8), top=17.4, tone=.0, n=7, deep=1.0, hem="gold", notches=8, high=(1.6, 1.0), tex=None, turned_=30, band=1.1, phase=0.0):
    """A short mantle over the shoulders, its folds deeper toward the hem, which is torn; a narrow band sewn round that."""
    s, b = o.s, o.body; s.group(b, 1.4); s.turned((0, -.4, 0), [(low, R[0]), (low + 1.6, R[1]), (low + 5.2, R[2]), (top, R[3])], of, tone=tone, tex=tex or pleat(n, deep, top, low, phase)); torn(s, R[0], low, of, notches, turned_, 1.6, high)
    if hem: s.group(b, .15); s.turned((0, -.4, 0), [(low - .2, R[0] + .15), (low - .2 + band, R[0] + .05)], hem, tone=.2); torn(s, R[0], low, hem, notches, turned_, 1.7, (high[0] + .2, high[1]), k=.1)


def hooded(o, of="cloak", r=(7.4, 7.2, 7.2), tone=.0, mouth=((0, 7.4, -1.8), (5.2, 6.4, 5.8)), folded=True, tex=None):
    """A hood as the lantern-keeper's: round, folded over behind; the dark in it."""
    s, h = o.s, o.head; s.group(h, 1.6); s.egg((0, -1.0, .8), r, of, tone=tone, tex=tex)
    if folded: s.bent((0, -2.8, 3.4, 4.4), (0, -6.2, 3.0, 3.6), (0, -8.8, -.8, 1.7), of, tone=tone)
    s.egg(*mouth, of, op=CUT, k=.5); s.group(h, .3); s.egg((0, 2.0, mouth[0][2] + .2), (mouth[1][0] - .3, 3.8, mouth[1][2] - .4), "dark"); o.mouth = mouth


def eyes(o, x, y, z, tones=COLD, kind="two"): """Two lights in the dark of a hood (finish sets them, pixel for pixel)."""; o.looks = (x, y, z, tones, kind)


def hand(o, k, at, to, elbow, shoulder=(5.0, .2, 14.8), of="cloak", wide=2.9, tone=.1, grip=False):
    """An arm in a wide sleeve, and out of it a hand of bone: one that holds something, or one with its fingers up, which is set by hand."""
    s, b = o.s, o.body; s.group(b, 1.8); o.sleeve(k, (k * shoulder[0], shoulder[1], shoulder[2], 2.9), (k * elbow[0], elbow[1], elbow[2], 3.0), (k * at[0], at[1], at[2], wide), of, tone=tone, tex=cuff(.88, 1.1)); f = o.wrist(k); a = np.array((k * at[0], at[1], at[2]), float); d = np.array((k * to[0], to[1], to[2]), float); d /= np.linalg.norm(d); side = np.cross(d, (0, 0, 1.0)); side /= max(1e-6, np.linalg.norm(side)); up = np.cross(side, d)
    s.group(f, .3); s.egg(tuple(a + d * (wide * .7)), (wide * .74,) * 3, "dark", tone=-.2)
    if grip: s.group(f, .5); s.egg(tuple(a + d * (wide + .9)), (1.9, 1.7, 1.6), "bone", tone=.2); [s.egg(tuple(a + d * (wide + 1.6) + up * (.9 * j)), (1.5, 1.2, .7), "bone", tone=.5) for j in (-1, 0, 1)]
    else: o.hands = getattr(o, "hands", []) + [(k, f(a + d * (wide + 1.0)))]


HAND = ("l.l.m", "l.m.m", "lmmmd", ".lmd.", "..d.."); HANDS = dict(l=hx("#fbf0d2"), m=hx("#dcc4a0"), d=hx("#9a8070"))


def finish(o, dress, brim=None):
    """The picture, as the folk's are made; then what is set by hand: the edge of the hood, its eyes, hands, a mask. Gives {(row, column): colour} and which of its pixels shine."""
    im = o.draw(dress); told = lambda q: tuple(int(v) for v in q); dark = {told(q) for q in dress["dark"]}; shine = set(); behind = o.way == "back"
    if brim is not None and not behind:
        r0, c0 = place(o.head((0, 4.0, -1.4))); far = getattr(o, "reach", 9); hole = {k for k, q in im.items() if told(q) in dark and abs(k[0] - r0) < far and abs(k[1] - c0) < 9}
        if hole:
            k0 = min(hole, key=lambda k: abs(k[0] - r0) + abs(k[1] - c0)); part, todo = {k0}, [k0]
            while todo:
                r, c = todo.pop()
                for z in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                    if z in hole and z not in part: part.add(z); todo.append(z)
            mr, mc = sum(k[0] for k in part) / len(part), sum(k[1] for k in part) / len(part); low = max(k[0] for k in part)
            for z in {z for r, c in part for z in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)) if z not in part}:
                if getattr(o, "open", False) and z[0] > low - 1: continue
                a = ((mr - z[0]) * .74 + (mc - z[1]) * .67) / max(1, math.hypot(z[0] - mr, z[1] - mc)); im[z] = brim[int(np.clip(round(2.9 + 1.7 * a), 1, 5))]
    if getattr(o, "mask", False) and not behind:
        r, c = place(o.head((0, 7.0, .6))); K, k, O, q_ = (hx(v) for v in ("#1c1228", "#3a2632", "#ffd257", "#ff9a30")); a = dict(front=0, side=1, west=-1)[o.way]
        pts = {(0, -3): K, (0, -2): K, (1, -3): K, (1, -2): O, (2, -2): q_, (2, -3): k, (0, 1): K, (0, 2): K, (1, 2): K, (1, 1): O, (2, 1): q_, (2, 2): k} if not a else {(0, -2 * a): K, (0, -a): K, (1, -2 * a): K, (1, -a): O, (2, -a): q_, (2, -2 * a): k, (0, 2 * a): K, (1, 2 * a): O, (2, 2 * a): q_}
        for (y, x), v in pts.items():
            if (r + y, c + x) in im: im[r + y, c + x] = v; (shine.add((r + y, c + x)) if v in (O, q_) else None)
    if getattr(o, "burns", False):
        own = {k for k, q in im.items() if told(q) in {told(v) for v in dress["cloak"]}}; rim = {k for k in own if (k[0] + 1, k[1]) not in im and not ((k[0] + 1, k[1] - 1) in own and (k[0] + 1, k[1] + 1) in own)}; step = {k for k in own if (k[0] + 1, k[1]) in own and k[0] > -16 and sum(im[k]) - sum(im[(k[0] + 1, k[1])]) > 120}
        for k in sorted(rim | step):
            n = (k[1] + 30) % 6; im[k] = EMBERS[(2, 2, 3, 2, 1, 1)[n]]; shine.add(k); u = (k[0] - 1, k[1])
            if u in own and u not in rim | step and n < 4: im[u] = EMBERS[0]
    for k, at in getattr(o, "hands", []):
        r, c = place(at)
        for j, row in enumerate(HAND):
            for i, ch in enumerate(row if k < 0 else row[::-1]):
                z = (r + j - 4, c + i - 2)
                if ch != "." and not (behind and z in im): im[z] = HANDS["l" if ch == "l" and k < 0 else "m" if ch == "l" and i != 0 and j > 0 else ch]
    x, y, z, tones, kind = getattr(o, "looks", (0, 0, 0, None, None)); bright = [hx(t) for t in tones] if tones else None
    if bright and not behind and o.pose.eyes != "shut":
        far = dict(side=1, west=-1).get(o.way)
        for k in (-1, 1):
            r, c = place(o.head((k * x, y, z))); px = [(0, 0, 1), (1, 0, 3)] if k == far else [(0, 0, 0), (0, 1, 1), (1, 0, 1), (1, 1, 3)] if kind == "two" else [(0, 0 if k < 0 else 1, 0), (1, 0, 1), (1, 1, 1), (2, 1 if k < 0 else 0, 3)]
            for dy, dx, q in px:
                u = (r + dy, c + dx - (1 if k < 0 and o.way == "front" else 0))
                if u in im and told(im[u]) in dark: im[u] = bright[q]; shine.add(u)
    if bright and behind and aslant.drawing and o.pose.eyes != "shut":
        # from a side and up the screen: the near eye, the last there is of it, and the gold over and under it
        p = max((o.head((k * x, y + 1.6, z)) for k in (-1, 1)), key=lambda q: q[1]); r, c = place(p); s = 1 if aslant.drawing == "U" else -1
        for dr in range(-3, 4):
            e = next((c + s * d for d in range(4, -6, -1) if (r + dr, c + s * d) in im), None)
            if e is None: continue
            if dr in (0, 1): im[r + dr, e] = bright[1 if dr == 0 else 2]; shine.add((r + dr, e))
            elif brim is not None: im[r + dr, e] = brim[3 if s > 0 else 4]
    fire = {told(q) for q in dress.get("fire", ())}; shine |= {k for k, q in im.items() if told(q) in fire}
    return im, shine


# ---- the ten ------------------------------------------------------------------------------------------------------------------------------

def start(way, pose, head, lift=3.2): o = One(way, head, pose=pose or Pose(lift=lift), size=.90, nod=-10); return o, o.s, o.body, o.head


def hollow(way="front", pose=None):
    """1. The hollow cloak: gold round its hood and along its mantle, two cold lights, and nobody."""
    o, s, b, h = start(way, pose, (0, 3.0, 19.4)); skirt(o); mantle(o, n=7, phase=.6); hooded(o, tone=-.1, tex=seams(7.4)); s.group(b, .2); s.egg((0, 8.6, 12.4), (1.4, .9, 1.4), "gold", tone=1.0); eyes(o, 2.2, 5.0, -1.0, COLD, "slant"); return o, dict(cloak=BLUE, gold=BRASS, dark=DARK), GOLD


def great(way="front", pose=None):
    """2. The great hood: as if he had grown smaller in it."""
    o, s, b, h = start(way, pose, (0, 2.6, 16.8), 3.4); o.reach = 11; skirt(o, R=(6.2, 6.6, 6.6, 6.2, 5.0), notches=8, high=(2.6, 1.6)); mantle(o, low=6.6, R=(8.8, 8.7, 7.8, 5.6), top=14.6, n=6, phase=.3)
    hooded(o, r=(9.4, 8.8, 8.8), mouth=((0, 8.8, -1.6), (6.8, 7.6, 6.6)), tone=-.1, tex=seams(9.0)); s.group(b, .2); s.egg((0, 8.0, 10.2), (1.5, 1.0, 1.5), "gold", tone=1.0); eyes(o, 3.0, 6.0, -.8, COLD, "slant"); return o, dict(cloak=DEEPER, gold=BRASS, dark=DARK), GOLD


def opened(way="front", pose=None):
    """3. The open cloak: the gold runs from his hood down both edges, and between them there is nothing."""
    o, s, b, h = start(way, pose, (0, 3.0, 20.4), 2.8); o.open = True; o.reach = 40; s.group(b, .3); s.turned((0, 0, 0), [(2.6, 7.6), (8.0, 6.8), (14.0, 5.4), (19.0, 3.6)], "dark"); s.group(b, 2.0); s.turned((0, 0, 0), [(1.6, 10.6), (4.0, 10.2), (9.0, 9.0), (14.0, 7.8), (18.2, 5.6)], "cloak", tone=-.25, tex=pleat(9, 1.1, 19, 2, .9)); torn(s, 10.6, 1.6, "cloak", 11, 16, 1.7, (2.2, 1.5))
    hooded(o, tone=-.1, tex=seams(7.4)); s.group(b, .25); s.bent((0, 7.4, 15.4, 1.9), (0, 8.6, 10.2, 2.3), (0, 9.4, 6.0, 2.7), "dark"); eyes(o, 2.2, 5.0, -1.0, COLD, "slant"); return o, dict(cloak=BLUE, gold=BRASS, dark=DARK), GOLD


def flame(way="front", pose=None):
    """4. The cold flame: it found a cloak, and wears it."""
    o, s, b, h = start(way, pose, (0, 1.6, 19.6)); w = o.wave; skirt(o, turned_=4); mantle(o, hem=None, n=7, phase=2.0, notches=9, high=(2.2, 1.4), turned_=10)
    s.group(b, .7); s.turned((0, -.2, 0), [(15.6, 5.4), (17.4, 6.0), (19.4, 7.0), (20.2, 6.8)], "cloak", tone=.3); s.egg((0, .6, 21.0), (5.8, 5.6, 4.0), "cloak", op=CUT, k=.3); s.egg((0, 9.0, 20.0), (3.6, 6.0, 4.4), "cloak", op=CUT, k=.4); s.group(b, .2); s.egg((0, 7.4, 14.6), (1.5, 1.0, 1.5), "silver", tone=.8)
    s.group(h, 1.4); s.egg((0, 0, -.4), (5.4, 5.0, 5.2), "fire", tone=.2); s.bent((0, 0, 2.0, 4.4), (.5 + w(0, .6), -.8, 7.4, 2.9), (1.4 + w(.15, 1.2), -1.4, 12.6, .3), "fire", tone=-.2); s.bent((-3.2, .2, .6, 2.4), (-5.0, -.2, 4.4, 1.7), (-4.6 + w(.3, .8), -.6, 8.4, .3), "fire", tone=-.3); s.bent((3.2, .2, .6, 2.4), (5.2, -.2, 3.8, 1.6), (5.4 + w(.55, .8), -.6, 7.2, .3), "fire", tone=-.3)
    eyes(o, 2.2, 4.6, 2.8, ("#101a4c", "#101a4c", "#16245e", "#16245e"), "slant"); return o, dict(cloak=WINE, silver=IRON, fire=FLAME, dark=FLAME), None


def reaching(way="front", pose=None):
    """5. The one that reaches: hands of bone before him, and moss on his shoulders."""
    o, s, b, h = start(way, pose, (0, 3.0, 19.4)); v = o.wave(0, .5); skirt(o, turned_=22); mantle(o, hem=None, low=9.0, R=(9.2, 9.1, 8.3, 5.6), n=6, phase=1.2, notches=8, high=(2.0, 1.2)); [hand(o, k, (9.6, 5.6, 13.6 - k * v), (.12, .45, .85), (10.8, 2.0, 11.2)) for k in (-1, 1)]
    s.group(b, .8); [s.egg((x, y, z), (rx, ry, 1.3), "moss", tone=t, tex=cushion) for x, y, z, rx, ry, t in ((-5.6, .8, 16.6, 3.2, 3.0, .2), (-2.6, -4.6, 16.2, 3.6, 2.8, .1), (4.4, -3.4, 16.4, 2.8, 2.6, -.1), (-7.6, 1.0, 14.2, 2.0, 2.2, .0), (6.6, 1.6, 15.2, 1.9, 1.9, .2))]
    hooded(o, tone=-.05); s.group(h, .6); s.egg((-3.6, -1.4, 6.2), (3.0, 3.0, 1.2), "moss", tone=.1, tex=cushion); eyes(o, 2.2, 5.0, -1.0, AMBER); return o, dict(cloak=MOSS, moss=MOSSY, bone=BONE, dark=DARK), None


def masked(way="front", pose=None):
    """6. The mask: an old one, of wood, with the antlers of something that is no more; leaves for a mantle."""
    o, s, b, h = start(way, pose, (0, 3.0, 19.0)); skirt(o, turned_=8); mantle(o, of="leaf", hem=None, tex=plumes(3.8, 3.2, 9.6, 1.1), notches=10, high=(1.4, 1.0), tone=.05)
    hooded(o, tone=-.1, mouth=((0, 7.4, -1.6), (5.4, 6.4, 6.2))); s.group(h, 1.0); s.egg((0, 4.6, .2), (4.7, 2.4, 4.4), "mask", tone=.1); s.egg((0, 5.4, -4.4), (2.7, 2.2, 3.2), "mask", tone=-.1); s.group(h, .25); s.bent((0, 6.8, 1.6, .8), (0, 7.6, -1.0, .9), (0, 7.4, -3.4, .8), "mask", tone=.7)
    for x in (-1, 1): s.group(h, .6); s.bent((x * 3.0, -1.0, 5.6, 1.3), (x * 7.0, -1.8, 8.6, 1.1), (x * 8.4, -2.0, 14.2, .45), "horn", tone=.3); s.group(h, .4); s.limb((x * 5.4, -1.5, 7.4, .9), (x * 4.6, -1.0, 12.0, .35), "horn", tone=.5); s.limb((x * 7.6, -1.9, 10.2, .8), (x * 11.0, -1.4, 11.8, .35), "horn", tone=.2)
    o.mask = True; return o, dict(cloak=PLUM, leaf=LEAF, mask=MASK, horn=HORN, dark=DARK), None


def moth(way="front", pose=None, open_=0.0):
    """7. The moth: his cloak is two wings, and they look at you. open_: 0 folded about him, 1 spread."""
    o, s, b, h = start(way, pose, (0, 3.0, 19.0), 3.4); t = open_; bandy = lambda p, n, a: np.where(np.abs(np.mod(p[:, 2] + .5 * np.sin(np.arctan2(p[:, 0], p[:, 1]) * 9), 4.2) - 2.1) < .55, -1.1, np.where(np.sin(np.arctan2(p[:, 0], p[:, 1]) * 11) > .55, -.5, .1))
    if t < .05:
        s.group(b, .4); s.turned((0, 0, 0), [(3.4, 6.2), (9.0, 6.0), (15.0, 4.6)], "dark"); s.group(b, 2.0); s.turned((0, -.4, 0), [(2.0, 10.2), (4.6, 10.6), (9.0, 9.8), (14.0, 8.0), (17.6, 5.2)], "cloak", tone=-.1, tex=bandy); torn(s, 10.4, 2.0, "cloak", 12, 15, 1.9, (1.3, .7)); s.egg((0, 12.0, 1.0), (2.6, 7.0, 9.0), "cloak", op=CUT, k=.6)
        spots = [((x, y, z), 2.9) for x, y, z in ((-6.6, 6.2, 7.0), (6.6, 6.2, 7.0), (-5.4, -8.2, 8.0), (5.4, -8.2, 8.0))]
        for (x, y, z), r in spots: u = np.array((x, y * 1.1, 1.6)); u /= np.linalg.norm(u); _spot(s, b, np.array((x, y, z)), u, r, math.degrees(math.atan2(x, y)))
    else:
        # the body he has under it, in fur; and of each wing an upper and a lower part, banded, notched at the edge, an eye on both sides of each
        s.group(b, 1.4); s.turned((0, -.2, 0), [(1.6, 1.6), (4.0, 3.8), (8.0, 5.2), (12.0, 5.6), (15.6, 4.8)], "fur", tone=-.5, tex=lambda p, n, a: np.where(np.mod(p[:, 2] + .4, 3.0) < 1.0, -1.7, .1)); w = o.wave(0, .5)
        for x in (-1, 1):
            band = lambda p, n, a, x=x: (lambda d: np.where(np.abs(np.mod(d, 4.4) - 2.2) < .6, -1.1, np.where(np.mod(np.arctan2(p[:, 2] - 13, np.abs(p[:, 0])) * 9, 1) < .16, -.6, .15)))(np.hypot(np.abs(p[:, 0]) - 3.0, (p[:, 2] - 12.0) * 1.1))
            for (cx, cz, rx, rz, roll), tone in (((5.6 + 5.8 * t, 8.4 - 2.0 * t, 4.4 + 2.8 * t, 5.2 + .9 * t, -26), -.25), ((5.2 + 9.0 * t, 13.6 + 5.4 * t + w, 4.8 + 5.8 * t, 5.4 + 1.3 * t, 26), .15)):
                s.group(b, .3); s.egg((x * cx, -1.6, cz), (rx, 1.25, rz), "cloak", tone=tone, tex=band, roll=-x * roll)
                for j in range(5): q = math.radians(-62 + 32 * j + roll); s.egg((x * (cx + (rx + .5) * math.cos(q)), -1.6, cz + (rz + .5) * math.sin(q)), (.95, 2.4, .95), "cloak", op=CUT, k=.3)
                for y, n in ((-.2, 1), (-3.0, -1)): _spot(s, b, np.array((x * (cx + rx * .18), y, cz + .3)), np.array((0, n, .12)), 2.9 if tone > 0 else 2.1, 0 if n > 0 else 180)
    s.group(b, .8); [s.egg((7.0 * math.sin(a), 6.2 * math.cos(a), 16.2), (2.3, 2.1, 1.8), "fur", tone=.1 if k % 2 else -.3) for k, a in enumerate(np.linspace(0, pi2, 13)[:-1])]
    hooded(o, of="fur", r=(7.0, 6.8, 6.8), tone=-.5, tex=lambda p, n, a: np.where(np.sin(p[:, 0] * 2.1 + p[:, 2] * .5) * np.sin(p[:, 2] * 2.3) > .45, -.7, .0), folded=False)
    for x in (-1, 1): s.group(h, .4); s.bent((x * 2.6, 1.4, 5.6, .75), (x * 5.2, 2.4, 9.8, .7), (x * 9.8, 2.6, 11.6, .4), "feeler", tone=.4); [s.limb((x * (4.0 + j * 1.35), 2.0 + .15 * j, 8.0 + 1.0 * j, .5), (x * (3.6 + j * 1.5), 2.0, 10.8 + .9 * j, .34), "feeler", tone=.8) for j in range(4)]
    eyes(o, 2.3, 5.0, -1.0, AMBER); return o, dict(cloak=MOTH, feeler=FEELER, fur=FUR, gold=BRASS, spot=SPOT, pupil=PUPIL, dark=DARK), None


def _spot(s, b, q, u, big, yaw):
    """An eye on a wing: a ring of brown, one of gold, and a pupil."""
    for r, d, of, t in ((big, .4, "spot", .3), (big * .72, .8, "gold", .6), (big * .43, 1.2, "pupil", .0)): s.group(b, .1); s.egg(tuple(q + u * d), (r, .8, r * 1.05), of, tone=t, yaw=yaw)


def burnt(way="front", pose=None):
    """8. Out of the ash: what is left of a cloak that has never stopped burning."""
    o, s, b, h = start(way, pose, (0, 3.0, 19.4)); skirt(o, turned_=11, high=(3.6, 2.2)); mantle(o, hem=None, n=6, phase=.2, notches=9, high=(2.6, 1.6), turned_=12); hooded(o, tone=-.1); o.burns = True; eyes(o, 2.2, 5.0, -1.0, ("#fff2b0", "#ffc048", "#ff8a2c", "#d8481e")); return o, dict(cloak=ASH, dark=DARK), None


def snowed(way="front", pose=None):
    """9. Out of the snow: fur round his hood, and ice where others have rags."""
    o, s, b, h = start(way, pose, (0, 3.0, 19.4), 3.4); skirt(o, turned_=14, long=(1.4, .6)); s.group(b, .3)
    for k in range(10): a = math.radians(36 * k + 6); l = 3.2 + 1.5 * ((k * 3) % 4) / 2; s.limb((6.9 * math.sin(a), 6.3 * math.cos(a), 3.4, 1.15), (7.1 * math.sin(a), 6.5 * math.cos(a), 3.0 - l, .2), "ice", tone=.2 if k % 2 else -.3)
    mantle(o, hem=None, n=6, phase=.8, notches=0, tone=-.1); s.group(b, .7); [s.egg((9.9 * math.sin(a), -.4 + 8.9 * math.cos(a), 8.8), (1.9, 1.8, 1.5), "fur", tone=.1 if k % 2 else -.2) for k, a in enumerate(np.linspace(0, pi2, 19)[:-1])]
    hooded(o, tone=-.1); s.group(h, .7); [s.egg((5.5 * math.sin(a), 5.6 + .5 * math.cos(a), -1.5 + 6.0 * math.cos(a)), (1.6, 1.5, 1.6), "fur", tone=.2 if k % 2 else -.1) for k, a in enumerate(np.linspace(0, pi2, 15)[:-1])]; eyes(o, 1.9, 5.0, -1.2, ("#ffffff", "#b4f4ff", "#6cd8ff", "#3a9ae0")); return o, dict(cloak=SNOW, fur=SNOWFUR, ice=ICE, dark=DARK), None


def gleaner(way="front", pose=None, swing="hold"):
    """10. The gleaner: what others leave standing he comes for; a scythe, and a scarf as red as the day he got it. swing: where he has his scythe (SWINGS)."""
    o, s, b, h = start(way, pose, (0, 3.0, 19.4)); skirt(o, turned_=17); mantle(o, hem=None, low=8.8, R=(9.4, 9.3, 8.4, 5.6), n=6, phase=.4, notches=8, high=(2.0, 1.2)); (r, re, rd), (l, le, ld), (foot, mid, head), (neck, over, tip) = SWINGS[swing]
    for k, at, elbow, to in ((1, r, re, rd), (-1, l, le, ld)): hand(o, k, (k * at[0], *at[1:]), (k * to[0], *to[1:]), (k * elbow[0], *elbow[1:]), grip=True)
    f = o.grip(1); s.group(f, .3); s.bent((*foot, .8), (*mid, .85), (*head, .8), "wood", tone=.5); s.group(f, .2); s.bent((*neck, 1.35), (*over, 1.45), (*tip, .2), "blade", tone=.5); m = lambda p, q, v: tuple(np.array(p) * (1 - v) + np.array(q) * v); s.group(f, .15); s.bent((*(np.array(neck) + (0, .5, -.6)), .5), (*(np.array(over) + (0, .6, -.9)), .5), (*tip, .15), "edge", tone=.9)
    s.group(b, .8); s.ring((0, .6, 16.4), 5.0, 2.0, "red", tone=.3); s.group(b, .5); far = dict(hold=0, ready0=1, ready=2, strike0=-1, strike1=-3, strike2=-2, hurt=3, takes0=1.4, takes1=2.2)[swing]; s.bent((-3.0, 5.6, 15.8, 1.7), (-4.4 + o.wave(.1, .5) + far * .4, 7.4, 11.0, 1.6), (-4.0 + o.wave(.25, 1.0) + far, 7.8, 6.4 + abs(far) * .8, .7), "red", tone=.1)
    hooded(o, tone=-.05); eyes(o, 2.2, 5.0, -1.0, ROSY); return o, dict(cloak=UMBER, red=RED, bone=BONE, wood=WOOD, blade=BLADE, edge=BLADE, dark=DARK), None


# Of each: his right hand, its elbow, the way it holds; his left; the scythe's foot, middle and head; its blade from the neck over to the tip.
SWINGS = dict(
    hold=(((9.0, 5.6, 11.4), (10.2, 1.8, 10.8), (.25, .9, .2)), ((-6.0, 7.6, 10.2), (-9.6, 2.6, 10.6), (.2, .9, .1)), ((7.6, 10.2, -1.6), (9.8, 9.6, 12.0), (11.6, 7.6, 27.4)), ((11.8, 7.4, 27.0), (5.0, 7.6, 30.8), (-3.0, 7.8, 27.0))),
    ready0=(((11.0, 3.6, 14.6), (11.0, .6, 11.6), (.35, .8, .5)), ((1.6, 9.6, 11.6), (-6.4, 5.6, 11.6), (.7, .6, .1)), ((-4.0, 12.6, 8.0), (9.0, 7.0, 14.6), (19.4, -.6, 21.6)), ((19.4, -.8, 21.4), (20.4, 2.6, 27.6), (15.6, 8.6, 30.0))),
    ready=(((11.6, .6, 18.6), (11.4, -1.0, 13.0), (.5, .5, .8)), ((5.4, 8.6, 14.0), (-4.4, 7.0, 12.6), (.8, .5, .3)), ((-2.4, 13.4, 8.6), (9.0, 5.0, 17.0), (18.4, -6.6, 25.4)), ((18.4, -6.8, 25.2), (23.4, -4.0, 29.6), (23.0, 4.4, 31.6))),
    strike0=(((8.0, 9.2, 11.4), (10.6, 3.4, 11.4), (-.1, .95, 0)), ((-3.4, 9.8, 9.8), (-8.8, 4.2, 10.8), (.5, .8, 0)), ((-12.0, 8.8, 10.0), (3.0, 11.0, 10.8), (18.4, 13.6, 8.2)), ((18.4, 13.6, 8.0), (16.0, 20.4, 7.4), (7.6, 23.4, 6.6))),
    strike1=(((2.6, 11.4, 9.4), (9.0, 6.0, 11.0), (-.7, .7, 0)), ((-9.0, 6.4, 9.0), (-10.4, 1.4, 10.6), (-.1, .9, 0)), ((-12.8, -2.0, 10.4), (-4.4, 10.0, 9.0), (-3.4, 23.4, 5.6)), ((-3.4, 23.6, 5.4), (-11.4, 24.6, 4.6), (-18.2, 19.0, 4.2))),
    strike2=(((-1.4, 11.0, 9.0), (7.6, 7.4, 10.8), (-.9, .5, 0)), ((-10.4, 3.4, 9.0), (-10.6, -.8, 10.8), (-.4, .8, 0)), ((-6.0, -6.0, 11.6), (-9.4, 6.0, 9.2), (-18.6, 15.6, 6.0)), ((-18.8, 15.6, 5.8), (-24.0, 9.4, 5.4), (-24.4, 1.6, 5.6))),
    hurt=(((12.4, .6, 15.4), (10.8, -1.2, 11.8), (.7, .6, .4)), ((-11.4, .6, 15.0), (-10.4, -1.0, 11.8), (-.7, .6, .4)), ((13.0, 4.0, 2.0), (13.6, 3.2, 15.4), (15.6, 1.0, 29.0)), ((15.8, .8, 28.6), (9.0, 1.4, 32.4), (1.2, 2.2, 29.0))),
    # (he has set it down beside him, and holds out the other hand)
    takes0=(((10.2, 3.6, 12.6), (10.8, .6, 11.2), (.3, .85, .3)), ((-6.4, 13.6, 17.0), (-9.6, 6.6, 13.6), (.1, .9, .35)), ((11.0, 5.4, -2.4), (11.6, 5.2, 12.0), (12.6, 3.4, 28.6)), ((12.8, 3.2, 28.2), (6.4, 3.6, 32.2), (-1.6, 3.8, 28.6))),
    takes1=(((10.2, 3.6, 12.8), (10.8, .6, 11.3), (.3, .85, .3)), ((-6.0, 14.8, 18.8), (-9.6, 7.2, 14.4), (.1, .85, .5)), ((11.0, 5.4, -2.2), (11.6, 5.2, 12.2), (12.6, 3.4, 28.8)), ((12.8, 3.2, 28.4), (6.4, 3.6, 32.4), (-1.6, 3.8, 28.8))))


ALL = dict(hollow=hollow, great=great, opened=opened, flame=flame, reaching=reaching, masked=masked, moth=moth, burnt=burnt, snowed=snowed, gleaner=gleaner)


# ---- how they move ------------------------------------------------------------------------------------------------------------------------

LOW = 15.0                                                                                                                  # how high a fire sits in its cloak


def squash(s, k, m):
    """A cloak with nobody to hold it up: everything of it comes down to so much of its height, and goes out to so much of its breadth. A fire in it only burns lower."""
    for r, (of, *_) in zip(s.rounds, s.what):
        kind = int(r[0]); up, wide = (max(k, .5), .5 + .5 * k) if of == "fire" else (k, m); g = (up * wide * wide) ** (1 / 3)
        for i in {LIMB: (4, 8), BENT: (4, 8, 12)}.get(kind, (4,)): r[i] *= wide; r[i + 1] *= wide; r[i + 2] = sunk(r[i + 2], k, up) if of == "fire" else r[i + 2] * k
        if kind == LIMB: r[7] *= g; r[11] *= g
        elif kind == BENT: r[7] *= g; r[11] *= g; r[15] *= g
        elif kind == EGG: r[16] *= wide; r[17] *= wide; r[18] *= max(up, .12)
        elif kind == TURNED:
            for i in range(int(r[17])): r[18 + 2 * i] *= up; r[19 + 2 * i] *= wide
        elif kind in (RING, DISC): r[16] *= wide; r[17] *= max(up, .35)
        elif kind == BOX: r[16] *= wide; r[17] *= wide; r[18] *= up


def sunk(z, k, up): return LOW * k + (z - LOW) * up


def sleeves(o, ups, rim=None, fire=False):
    """Two empty sleeves that were not there a moment ago; gold or fur round their ends, if it has any, and in them nothing, or fire. ups: of each where its end is, its elbow, and which way it opens."""
    s, b = o.s, o.body
    for k, (e, m, d) in ups.items():
        e, m, d = (np.array(q, float) for q in (e, m, d)); d /= np.linalg.norm(d); s.group(b, 1.6); s.bent((k * 5.2, .4, 15.0, 3.1), (*m, 3.2), (*e, 3.3), "cloak", tone=.1, tex=cuff(.90, .9)); s.limb((*(e + d * 2.2), 2.5), (*(e + d * 4.6), 3.2), "cloak", op=CUT, k=.2); p = e + np.array((0, 0, -2.0)); s.bent((*p, 2.2), (*(p + np.array((-k * .6, -.8, -3.0))), 1.7), (*(p + np.array((-k * 1.0, -1.4, -6.0))), .4), "cloak", tone=-.4)
        s.group(b, .15); s.egg(tuple(e + d * 1.1), (2.5, 2.5, 2.5), "dark", tone=-.2); s.group(b, .12); s.ring(tuple(e + d * 1.7), 2.9, dict(gold=.55, fur=1.1).get(rim, .5), rim or "cloak", tone=.5, yaw=math.degrees(math.atan2(d[0], d[1])), pitch=90 - math.degrees(math.asin(d[2])))
        if fire: w = o.wave(.2 * k, .8); s.group(b, .8); s.egg(tuple(e + d * 1.6), (2.5, 2.5, 2.5), "fire", tone=.3); u = e + d * 2.2 + np.array((0, 0, 1.6)); s.bent((*u, 2.1), (u[0] + w * .6, u[1], u[2] + 3.4, 1.5), (u[0] + w * 1.6, u[1], u[2] + 7.0, .25), "fire", tone=-.1)


def both(e, m, d): return {k: ((k * e[0], *e[1:]), (k * m[0], *m[1:]), (k * d[0], *d[1:])) for k in (-1, 1)}
UPS = dict(half=both((11.4, 5.4, 17.6), (10.0, 1.6, 14.6), (.5, .8, .3)), rear=both((10.6, 2.6, 23.0), (10.8, .6, 16.6), (.35, .45, .85)), over=both((9.4, 8.6, 17.0), (10.6, 4.0, 15.6), (-.1, .9, .3)), hit=both((5.4, 11.4, 9.4), (9.6, 6.6, 12.0), (-.35, .9, -.35)), past=both((3.4, 10.0, 7.4), (8.6, 6.0, 10.4), (-.7, .6, -.5)), flung=both((12.6, -1.6, 17.6), (9.6, -1.4, 15.6), (.8, -.4, .45)))


def posed(make, way, pose=None, up=None, fall=0.0, **how):
    """One of them in a pose: its picture, and what of it shines. up: where its sleeves are (UPS); fall: 0 as it hangs, 1 flat on the floor."""
    o, dress, brim = make(way, pose, **how)
    if up: sleeves(o, UPS[up], next((r for r in ("gold", "fur") if r in dress), None), "fire" in dress)
    if not fall: return finish(o, dress, brim)
    k, m = 1 - .86 * fall, 1 + .30 * fall; squash(o.s, k, m); h0 = o.head; burns = "fire" in dress; o.head = lambda p: (lambda q: np.array((q[0] * (.5 + .5 * k), q[1] * (.5 + .5 * k), sunk(q[2], k, max(k, .5))) if burns else (q[0] * m, q[1] * m, q[2] * k)))(h0(p)); looks = o.__dict__.pop("looks", None); im, shine = finish(o, dress, brim)
    # its eyes, flat in what was its hood: a line of light each
    if looks and o.pose.eyes != "shut" and way != "back":
        x, y, z, tones, _ = looks
        for s in (-1, 1):
            r, c = place(o.head((s * x, y, z)))
            for d, q in ((0, 0), (1 if s < 0 else -1, 2)):
                if (r, c + d) in im: im[r, c + d] = hx(tones[q]); shine.add((r, c + d))
    return im, shine


def poses(name, seen):
    """All that one of them is seen doing, from six sides. seen: how a side up the screen is looked at (poses_more.py)."""
    make = ALL[name]; P = lambda **k: Pose(**{**dict(lift=3.2), **k}); out = {}
    for w in "SEWNUV":
        draw = lambda pose, **k: seen(w, lambda way: posed(make, way, pose, **k))
        for k in range(3): out[w, "Fly%d" % k] = draw(P(beat=k / 3))
        for k in range(4): out[w, "Walk%d" % k] = draw(P(lean=14, beat=k / 4, nod=-4))
        out[w, "Stand"] = out[w, "Fly0"]; out[w, "Out"] = draw(P(lean=4, lift=2.2, nod=12, eyes="shut"), fall=.10)
        for n, lean, up in (("Ready0", -4, "half"), ("Ready", -8, "rear"), ("Strike0", 5, "over"), ("Strike1", 14, "hit"), ("Strike2", 16, "past"), ("Hurt", -12, "flung")):
            if name == "gleaner": out[w, n] = draw(P(lean=lean * .8), swing=n.lower())
            elif name == "moth": out[w, n] = draw(P(lean=lean * .7), open_=dict(Ready0=.45, Ready=1, Strike0=.8, Strike1=.55, Strike2=.3, Hurt=.7)[n])
            else: out[w, n] = draw(P(lean=lean), up=up)
        if name == "gleaner":
            for n, lean, beat in (("Takes0", 7, .0), ("Takes1", 9, .5)): out[w, n] = draw(P(lean=lean, nod=5, beat=beat, lift=3.8), swing=n.lower())
        for n, f in (("Other0", .30), ("Other1", .62)): out[w, n] = draw(P(lift=3.2 * (1 - f)), fall=f)
    # falling for good, its eyes out; and flat on the floor with them alight, as it goes along it
    for i, f in enumerate((.34, .66, .90, 1.0)): out["S", "Down%d" % i] = posed(make, "front", P(lift=3.2 * (1 - f), eyes="shut"), fall=f)
    for i, (f, b) in enumerate(((.90, 0), (1.0, .2), (.95, .45), (1.0, .7), (.95, .95))): out["S", "Down%d" % (4 + i)] = posed(make, "front", P(lift=0, beat=b), fall=f)
    return out


if __name__ == "__main__":
    from PIL import Image
    who = sys.argv[2:] or list(ALL); z = 6; cells = [[finish(*ALL[n](w))[0] for w in ("front", "side", "west", "back")] for n in who]; W, H = 34, 46; im = Image.new("RGB", (4 * W, len(cells) * H), (96, 94, 122))
    for j, row in enumerate(cells):
        for i, pic in enumerate(row): [im.putpixel((i * W + W // 2 + c, j * H + H - 7 + r), tuple(int(v) for v in q)) for (r, c), q in pic.items() if 0 <= W // 2 + c < W and 0 <= H - 7 + r < H]
    im.resize((im.width * z, im.height * z), Image.NEAREST).save(sys.argv[1]); print(sys.argv[1], im.size)
