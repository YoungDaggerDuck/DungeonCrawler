# Gear of the first two metals, to be chosen from (milestone 26; the plan: "Miner's, of copper. Guard's, of bronze"): each three ways, on the explorer, from every side. As all that is worn (decision 0136) each has three stuffs and one thing to look at.
#
#   python3 -W ignore tools/mockups/metalgear.py out.png [copper|bronze] [times]
#
# Once chosen, a shape goes into explorer.py as it stands here, and is written out by export_figure.py.

import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
import explorer as E  # noqa: E402
import little_folk as L  # noqa: E402
from explorer import CUT, KEEP, Frame, folds, grain, ramp, ribbed, rings, tilt, turn  # noqa: E402

E.DRESS.update(copper=ramp("4a1c28 7a2f38 a8462f d0693a ec8d4c fbb478 ffe0a8"), bronze=ramp("33221e 5a3b24 84592a ad7d34 cfa04a ecc872 fbeba8"), jacket=ramp("38202a 57322f 7c4a33 a0683f bf8a54 d8ae78 ecd2a6"), quilt=ramp("5a3a3a 85583c b07c44 d2a052 e9c06a f6d98e fdeec0"),
               work=ramp("28283e 3a3e58 505874 6c7690 8c98ac b0bac6 d6dcdf"), rope=ramp("6a4a34 94703e bd9850 d8ba6c ead494 f6e8bc fdf6dc"), lamp=ramp("e08a2a f6b440 ffd766 ffeb98 fff6c8 fffbe6 ffffff"), wax=ramp("a08a78 c8b49c e4d6bc f4ead6 fcf6e8 fffcf4 ffffff"),
               crest=ramp("4c1430 7c1e38 b02c3c d8423e f0664c fa9468 ffc89c"), blue=ramp("1c2450 27387a 3452a4 4a72c6 6a98de 98c0f0 cce4fc"), strap=ramp("2e1a24 4a2a2c 6c4034 8c5a40 ac7a54 c89c74 e2c4a0"), horn=ramp("5a4a48 84705e aa957a cbb898 e4d6b8 f4ead2 fffaf0"), fell=ramp("4a3a44 6e5a5c 947e78 b8a596 d6c8b6 ece2d2 fdf8ec"),
               snout=ramp("8a3a4a b4586a d87e88 f0a4a4 fcc6c0 ffe0d8 fff2ec"))
SIDES = (-1, 1)


def low(f): f.low = True; return f


def under(o, back=-2.6):
    """Hair as it lies pressed under a helmet: a fringe before, and what comes out behind and at the sides."""
    s, h = o.s, o.head; s.egg((0, -1.0, 0.6), (7.3, 6.7, 5.6), "hair").egg((0, 6.8, -2.6), (6.3, 6.0, 5.0), "hair", op=CUT, k=0.6)
    for a, l, w, up in ((-150, 8.0, 2.2, -3.0), (-120, 8.8, 2.1, -2.2), (-92, 9.2, 2.0, -1.6), (-60, 8.6, 1.8, -0.4), (-34, 8.3, 1.7, 0.6), (-10, 8.1, 1.7, 1.0), (14, 8.2, 1.7, 0.9), (38, 8.4, 1.7, 0.4), (62, 8.8, 1.9, -0.6), (92, 9.2, 2.0, -1.8), (120, 8.8, 2.1, -2.4), (150, 8.0, 2.2, -3.0), (180, 7.8, 2.2, -3.2)):
        c, d = math.sin(math.radians(a)), math.cos(math.radians(a)); s.bent((c * 2.0, -1.4 + d * 2.0, 5.0, 1.9), (c * 6.2, -0.6 + d * 5.4, 3.6, w), (c * l, -0.4 + d * (l - 1.2), up, 0.5), "hair", tone=0.25 if a < 0 else -0.05)


def dome(o, of, z=3.4, r=(7.7, 7.3, 6.8), cut=2.2, tone=0.3, **k):
    """A cap of metal: round, cut off level at the brow."""
    s = o.s; s.group(o.head, 1.0); s.egg((0, -1.1, z), r, of, tone=tone, **k).box((0, -1.1, cut - 6.0), (12, 12, 6.0), of, op=CUT, soft=0.4, k=0.5)


def sleeves(o, of, cuff, hand, tone=0.2, thick=3.0):
    s, b = o.s, o.body
    for x in SIDES: o.sleeve(x, (x * 4.0, -0.4, 14.0, thick), (x * 8.2, 0.2, 10.8, thick + 0.1), (x * 8.0, 3.4, 7.4, thick - 0.5), of, True, tone=tone)
    if cuff: s.group(b, 0.7); [s.at(o.wrist(x)).ring((x * 7.8, 3.8, 6.8), 2.0, 1.15, cuff, tone=0.6, pitch=34, roll=x * -8) for x in SIDES]
    s.group(b, 0.6); [s.at(o.wrist(x)).egg((x * 7.5, 4.9, 5.0), (2.2, 2.1, 2.1), hand, tone=0.4) for x in SIDES]


# ---- Copper: the Miner's ----

@low
def lampcap(o, way):
    """A round cap beaten out of one sheet, a comb along its top, and a small lamp at the brow."""
    s, h = o.s, o.head; under(o); s.part = "hat"; dome(o, "copper", tex=None); s.group(h, 0.4); s.ring((0, -1.0, 2.6), 7.7, 1.05, "strap", tone=0.6, narrow=0.95, pitch=-5)
    s.group(h, 0.5); s.bent((0, 6.2, 5.4, 0.9), (0, 0.6, 12.0, 1.2), (0, -8.0, 5.6, 0.9), "copper", tone=0.9)
    if way != "back": s.group(h, 0.4); s.egg((0, 7.0, 6.2), (2.9, 1.8, 2.9), "brass", tone=0.2); s.group(h, 0.2); s.egg((0, 8.5, 6.3), (1.9, 0.9, 1.9), "lamp", tone=1.5)
    else: s.group(h, 0.3); s.egg((0, -8.4, 3.4), (1.5, 1.0, 1.5), "brass", tone=0.4)


@low
def candlehat(o, way):
    """A hat of copper with a brim all round, and a candle stuck on it with its own wax."""
    s, h = o.s, o.head; under(o); s.part = "hat"; s.group(h, 1.0); s.disc((0, -1.0, 3.6), 10.2, 0.85, "copper", hang=1.5, pitch=-7 if way != "back" else 7, tone=0.1); s.group(h, 0.7); s.egg((0, -1.1, 4.6), (6.7, 6.4, 5.6), "copper", tone=0.4)
    s.group(h, 0.3); s.ring((0, -1.1, 4.8), 6.6, 0.75, "strap", tone=0.4, pitch=-6)
    x = -4.6 if way in ("front", "west") else 4.6; y = 5.2 if way != "back" else -6.4
    s.group(h, 0.5); s.egg((x, y, 5.0), (2.5, 2.1, 1.2), "wax", tone=0.2).limb((x, y, 5.0, 1.35), (x, y, 9.6, 1.25), "wax", tone=0.8); E.stamp(o, h((x, y + 0.6, 12.0)), (".w.", ".y.", "yey", ".f."), 2.0)


@low
def molecap(o, way):
    """A cap like a mole's head: its snout the peak, two small round ears."""
    s, h = o.s, o.head; under(o); s.part = "hat"; dome(o, "copper", r=(7.9, 7.6, 7.0)); s.group(h, 1.4); s.egg((0, 3.4, 5.6), (5.2, 6.4, 3.4), "copper", tone=0.5).egg((0, 9.2, 4.6), (2.6, 2.6, 2.0), "copper", tone=0.7)
    s.group(h, 0.3); s.egg((0, 11.6, 5.2), (1.6, 1.2, 1.3), "snout", tone=1.0)
    for x in SIDES: s.group(h, 0.3); s.egg((x * 6.2, -1.4, 8.6), (2.2, 1.2, 2.3), "copper", tone=0.2, yaw=x * 20); s.group(h, 0.2); s.egg((x * 6.3, -0.4, 8.6), (1.2, 0.8, 1.3), "snout", tone=0.0)
    s.group(h, 0.3); s.ring((0, -1.0, 2.6), 7.9, 0.95, "strap", tone=0.5, narrow=0.95, pitch=-5)
    if way != "back": o.marks += [("at", h((x * 3.0, 8.4, 7.4)), None, None, "#2a1420", None, None) for x in SIDES]


def lampjacket(o, way, pack, scarf):
    """A jacket of thick leather, plates of copper on its shoulders, a rope over it."""
    s, b = o.s, o.body; s.group(b, 2.2); s.turned((0, 0, 0), [(4.8, 6.8), (6.2, 6.5), (10.0, 5.6), (14.0, 4.8), (16.2, 3.0)], "jacket", tex=folds(5, 0.6, 9), tone=0.1); sleeves(o, "jacket", "fell", "strap")
    s.group(b, 0.5); s.ring((0, 0.1, 7.6), 6.2, 1.0, "strap", tone=0.0, narrow=0.92); s.box((0, 6.3, 7.7), (1.5, 0.7, 1.3), "copper", soft=0.3, tone=1.0)
    for x in SIDES: s.group(b, 0.4); s.egg((x * 5.9, 0.1, 14.0), (3.6, 3.7, 2.1), "copper", tone=0.3, roll=x * 32); s.group(b, 0.2); s.egg((x * 6.4, 0.1, 15.0), (2.6, 2.7, 1.5), "copper", tone=0.9, roll=x * 32)
    pack(); s.part = "body"; s.group(b, 0.3); s.ring((-0.4, 0.4, 11.2), 6.4, 0.95, "rope", tone=0.4, roll=-46, tex=rings(1.6, 0.9, 0.4)); s.part = "neck"; scarf("scarf")


def quilted(o, way, pack, scarf):
    """A quilted jacket the colour of straw, and on the chest a round plate of copper."""
    s, b = o.s, o.body; sewn = lambda p, n, a: np.where((np.mod(p[:, 0] + p[:, 2] + 60, 3.6) < 0.8) | (np.mod(p[:, 0] - p[:, 2] + 60, 3.6) < 0.8), -0.7, 0.15)
    s.group(b, 2.2); s.turned((0, 0, 0), [(4.4, 7.0), (6.0, 6.7), (10.0, 5.6), (14.0, 4.8), (16.2, 3.0)], "quilt", tex=sewn, tone=0.1); sleeves(o, "quilt", "copper", "strap")
    s.group(b, 0.4); s.ring((0, 0.1, 7.2), 6.4, 0.95, "strap", tone=0.0, narrow=0.92)
    s.group(b, 0.3); s.egg((0, 4.8, 11.2), (3.5, 1.5, 3.5), "copper", tone=0.4, pitch=-8); s.group(b, 0.2); s.ring((0, 5.6, 11.3), 2.4, 0.5, "copper", tone=1.2, pitch=82); pack(); scarf("scarf")


def digger(o, way, pack, scarf):
    """A smith's apron over grey working clothes, and shoulders of copper with claws."""
    s, b = o.s, o.body; s.group(b, 2.2); s.turned((0, 0, 0), [(4.6, 6.8), (6.0, 6.6), (10.0, 5.6), (14.0, 4.8), (16.2, 3.0)], "work", tex=folds(5, 0.7, 9), tone=0.2); sleeves(o, "work", "copper", "strap")
    s.group(b, 0.5); s.egg((0, 2.6, 8.2), (5.2, 4.6, 6.2), "jacket", tone=0.3).box((0, -4.0, 8.0), (9.0, 6.4, 9.0), "jacket", op=CUT, k=0.3); s.group(b, 0.3); s.ring((0, 0.1, 8.4), 6.0, 0.8, "strap", tone=0.0, narrow=0.94); s.box((0, 6.6, 6.0), (2.0, 0.6, 1.4), "strap", soft=0.3, tone=0.6)
    for x in SIDES:
        s.group(b, 0.4); s.egg((x * 6.0, 0.2, 14.2), (3.5, 3.7, 2.2), "copper", tone=0.3, roll=x * 30)
        for y in (-2.0, 0.4, 2.8): s.group(b, 0.2); s.limb((x * 7.6, y, 14.4, 0.8), (x * 9.6, y + 0.3, 12.6, 0.3), "horn", tone=0.8)
    pack(); scarf("scarf")


def copperlegs(o, way, of="work"):
    """Trousers of strong cloth, a cap of copper on each knee, boots shod with it."""
    s, b = o.s, o.body; s.group(b, 1.2)
    for k in SIDES: f = o.foot(k); s.at(f).limb((*f.back(o.body((k * 2.8, -0.2, 7.0))), 2.8), (k * 3.1, 0.2, 3.0, 2.5), of, tone=0.3).egg((k * 3.3, 1.7, 1.9), (3.1, 4.1, 2.5), "boot", tone=0.6)
    for k in SIDES: s.group(o.foot(k), 0.3); s.egg((k * 3.3, 4.6, 1.8), (2.6, 1.6, 1.9), "copper", tone=0.6)
    for k in SIDES: s.group(o.foot(k), 0.2); s.egg((k * 3.2, 2.6, 5.0), (1.9, 1.1, 1.7), "copper", tone=0.8)


# ---- Bronze: the Guard's ----

@low
def crested(o, way):
    """A helmet that comes down over the cheeks, and a brush of red horsehair from front to back."""
    s, h = o.s, o.head; under(o); s.part = "hat"; dome(o, "bronze", r=(7.8, 7.5, 7.0), cut=1.8)
    for x in SIDES: s.group(h, 0.6); s.bent((x * 7.0, 0.6, 3.6, 1.5), (x * 7.4, 2.6, -1.0, 1.7), (x * 5.6, 5.0, -4.4, 0.8), "bronze", tone=0.4)
    s.group(h, 0.3); s.ring((0, -1.0, 2.4), 7.8, 0.85, "bronze", tone=1.2, narrow=0.96, pitch=-6); s.group(h, 0.3); s.bent((0, 6.6, 5.6, 0.7), (0, 0.4, 11.6, 0.8), (0, -8.2, 5.0, 0.7), "bronze", tone=1.0)
    brush = lambda p, n, a: np.where(np.mod(p[:, 1] * 0.9 + 40, 2.0) < 0.8, -0.7, 0.2)
    s.group(h, 0.4); s.bent((0, 7.2, 8.4, 1.6), (0, 0.2, 15.6, 2.3), (0, -10.4, 6.6, 1.4), "crest", tone=0.4, tex=brush)


@low
def starhelm(o, way):
    """The Keepers' own: a bronze cap with a brim of blue and a star standing on it."""
    s, h = o.s, o.head; under(o); s.part = "hat"; dome(o, "bronze", r=(7.7, 7.3, 7.2)); s.group(h, 0.4); s.ring((0, -1.0, 2.8), 7.8, 1.2, "blue", tone=0.6, narrow=0.95, pitch=-6)
    s.group(h, 0.3); s.limb((0, -0.6, 9.6, 1.0), (0, -0.6, 12.2, 0.7), "bronze", tone=0.8)
    for x in SIDES: s.group(h, 0.4); s.bent((x * 6.8, -0.6, 5.0, 1.0), (x * 9.6, -1.2, 8.0, 1.4), (x * 9.2, -2.0, 12.0, 0.4), "blue", tone=0.6)
    if way == "back": E.stamp(o, h((0, -1.4, 14.6)), ("..y..", ".yyy.", "yyyyy", ".yyy.", ".y.y."), 1.6)
    else: E.stamp(o, h((0, 0.2, 14.6)), ("..w..", ".wyw.", "wyyyy", ".yyy.", ".y.y."), 1.6)


@low
def ramhelm(o, way):
    """A helmet with the horns of a ram, grown round and forward at the sides."""
    s, h = o.s, o.head; under(o); s.part = "hat"; dome(o, "bronze", r=(7.7, 7.4, 6.8)); s.group(h, 0.3); s.ring((0, -1.0, 2.5), 7.7, 0.95, "strap", tone=0.6, narrow=0.95, pitch=-6)
    if way != "back": s.group(h, 0.4); s.limb((0, 6.8, 6.4, 1.1), (0, 7.8, -0.6, 0.9), "bronze", tone=1.0)
    ringed = rings(1.1, 1.0, 0.35)
    for x in SIDES: s.group(h, 0.5); s.bent((x * 5.2, 0.6, 9.0, 1.9), (x * 11.0, -3.6, 9.0, 2.3), (x * 10.6, -1.6, 2.8, 2.0), "horn", tone=0.3, tex=ringed).bent((x * 10.6, -1.6, 2.8, 2.0), (x * 10.0, 2.6, 0.6, 1.5), (x * 11.2, 5.0, 3.6, 0.5), "horn", tone=0.6, tex=ringed)


def cuirass(o, way, pack, scarf):
    """A breastplate over a tunic of blue, strips of leather below it, and a short red cape."""
    s, b = o.s, o.body; s.group(b, 2.0); s.turned((0, 0, 0), [(4.8, 6.6), (6.4, 6.4), (10.0, 5.6), (14.0, 4.8), (16.2, 3.0)], "blue", tex=folds(6, 0.8, 9), tone=0.1); sleeves(o, "blue", "bronze", "strap")
    s.group(b, 0.3)
    for n in range(11): a = 2 * math.pi * (n + 0.5) / 11; c, d = math.sin(a), math.cos(a); s.limb((c * 6.0, d * 5.6, 8.0, 1.35), (c * 6.9, d * 6.3, 4.2, 1.25), "strap", tone=0.7 if n % 2 else 0.1)
    s.group(b, 0.8); s.turned((0, 0, 0), [(7.6, 6.1), (9.6, 5.9), (12.4, 6.0), (14.6, 5.0), (15.4, 3.6)], "bronze", tone=0.3); s.egg((-2.1, 4.6, 12.4), (2.6, 1.8, 2.1), "bronze", tone=0.4).egg((2.1, 4.6, 12.4), (2.6, 1.8, 2.1), "bronze", tone=0.2)
    s.group(b, 0.3); s.ring((0, 0.1, 8.0), 6.2, 0.75, "bronze", tone=1.0, narrow=0.95)
    for x in SIDES: s.group(b, 0.4); s.egg((x * 5.9, 0.1, 14.2), (3.2, 3.4, 1.9), "bronze", tone=0.7, roll=x * 32)
    s.part = "neck"; s.group(b, 0.8); s.ring((0, 0.2, 16.0), 4.4, 1.5, "crest", tone=0.4, narrow=0.95)
    s.group(b, 1.0); s.bent((-4.6, -4.4, 14.6, 2.0), (-5.2 + o.wave(0.1, 0.6), -7.4, 9.0, 2.6), (-4.8 + o.wave(0.2, 1.2), -8.0, 3.8, 2.2), "crest", tone=0.2).bent((0, -5.2, 14.8, 2.2), (0.2 + o.wave(0.1, 0.6), -8.4, 9.0, 3.0), (0.4 + o.wave(0.2, 1.2), -9.0, 3.4, 2.6), "crest", tone=0.4).bent((4.6, -4.4, 14.6, 2.0), (5.2 + o.wave(0.1, 0.6), -7.4, 9.0, 2.6), (5.2 + o.wave(0.2, 1.2), -8.0, 3.8, 2.2), "crest", tone=0.0)


def scales(o, way, pack, scarf):
    """A coat of bronze scales, each over the next, a sash of blue."""
    s, b = o.s, o.body
    laid = lambda p, n, a: np.where(np.mod(p[:, 2] * 0.62 + 40, 1.0) < 0.30, -1.0, np.where(np.mod(np.arctan2(p[:, 0], p[:, 1]) * 5.0 + np.floor(p[:, 2] * 0.62 + 40) * 0.5 + 40, 1.0) < 0.22, -0.7, 0.35))
    s.group(b, 2.2); s.turned((0, 0, 0), [(4.0, 7.2), (6.0, 6.8), (10.0, 5.7), (14.0, 4.9), (16.2, 3.0)], "bronze", tex=laid, tone=0.1); sleeves(o, "bronze", "blue", "strap", tone=0.0)
    s.group(b, 0.4); s.ring((0, 0.1, 8.6), 6.0, 1.3, "blue", tone=0.4, narrow=0.95); s.bent((2.6, 5.6, 8.4, 1.2), (3.4, 6.8, 5.6, 1.4), (3.0 + o.wave(0.1, 0.6), 7.0, 2.6, 1.0), "blue", tone=0.6); s.group(b, 0.2); s.egg((2.2, 6.6, 8.6), (1.4, 0.8, 1.4), "bronze", tone=1.4)
    pack(); scarf("blue")


def warden(o, way, pack, scarf):
    """A coat of dark leather with a round shield of a plate on the chest, wool at the neck."""
    s, b = o.s, o.body; s.group(b, 2.2); s.turned((0, 0, 0), [(4.4, 7.0), (6.0, 6.7), (10.0, 5.7), (14.0, 4.8), (16.2, 3.0)], "strap", tex=folds(5, 0.6, 9), tone=0.5); sleeves(o, "strap", "bronze", "strap", tone=0.5)
    s.group(b, 0.4); s.ring((0, 0.1, 7.2), 6.4, 1.0, "bronze", tone=0.4, narrow=0.93)
    s.group(b, 0.3); s.egg((0, 4.6, 11.6), (4.0, 1.6, 3.7), "bronze", tone=0.3, pitch=-8); s.group(b, 0.2); s.egg((0, 6.0, 11.7), (1.5, 0.9, 1.5), "bronze", tone=1.4)
    for x in SIDES: s.group(b, 0.4); s.egg((x * 5.9, 0.1, 14.1), (3.4, 3.6, 2.0), "bronze", tone=0.5, roll=x * 32)
    pack(); s.part = "neck"; s.group(b, 0.9); s.ring((0, 0.4, 15.6), 4.8, 2.4, "fell", tone=0.5, narrow=0.95, tex=grain(1.2, 0.8))


def bronzelegs(o, way, of="strap"):
    """Greaves of bronze from the knee to the foot, over leather."""
    s, b = o.s, o.body; s.group(b, 1.2)
    for k in SIDES: f = o.foot(k); s.at(f).limb((*f.back(o.body((k * 2.8, -0.2, 7.0))), 2.6), (k * 3.1, 0.2, 3.0, 2.3), of, tone=0.2).egg((k * 3.3, 1.7, 1.8), (2.9, 4.0, 2.3), "strap", tone=0.6)
    for k in SIDES: s.group(o.foot(k), 0.4); s.limb((k * 3.15, 1.3, 5.6, 2.2), (k * 3.2, 1.2, 2.6, 2.2), "bronze", tone=0.6).box((k * 3.2, -3.4, 4.0), (4.0, 2.6, 5.0), "bronze", op=CUT, k=0.3)


E.MORE.update(lampcap=lampcap, candlehat=candlehat, molecap=molecap, lampjacket=lampjacket, quilted=quilted, digger=digger, copperlegs=copperlegs, crested=crested, starhelm=starhelm, ramhelm=ramhelm, cuirass=cuirass, scales=scales, warden=warden, bronzelegs=bronzelegs)
SETS = dict(copper=(("lampcap", "lampjacket", "copperlegs"), ("candlehat", "quilted", "copperlegs"), ("molecap", "digger", "copperlegs")), bronze=(("crested", "cuirass", "bronzelegs"), ("starhelm", "scales", "bronzelegs"), ("ramhelm", "warden", "bronzelegs")))
WAYS = (("front", {}), ("side", {}), ("west", {}), ("back", {}), ("front", dict(step=0.12, beat=0.12)), ("side", dict(step=0.0)))

if __name__ == "__main__":
    from PIL import Image
    import sculpt as S
    L.S.SHELF = S.SHELF = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), "build", "sculpt", "seen")
    out, which, k = sys.argv[1], sys.argv[2], int(sys.argv[3]) if len(sys.argv) > 3 else 8; cell, high = 34, 44; d = np.zeros((high * 3, cell * len(WAYS), 3), np.uint8); yy, xx = np.mgrid[0:d.shape[0], 0:d.shape[1]]; d[:] = (142, 122, 108); d[(xx // 17 + yy // 22) % 2 == 0] = (150, 130, 115)
    for r, (head, body, legs) in enumerate(SETS[which]):
        for c, (way, pose) in enumerate(WAYS):
            o, dress = E.explorer(way, L.Pose(**pose), head=head, body=body, legs=legs)
            for (y, x), v in o.draw(dress).items(): d[high * (r + 1) - 5 + y, cell * c + cell // 2 + x] = v
    Image.fromarray(d).resize((d.shape[1] * k, d.shape[0] * k), 0).save(out)
