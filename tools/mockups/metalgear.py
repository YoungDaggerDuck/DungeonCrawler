# Gear with a head of its own: a lamp, a candle, a mole; a crest, an owl, the night watch; a visor, a bear, a tower. It was drawn for the metals, and the owner keeps it for what is unique ("why the animal heads hahah.. it's fucking great for unique armors and boss drops etc. leather armors, etc. but metal should just be the basic
# baseline", 29 December 2026): plain metal is plate.py. None of it is in the game; into_the_game puts it into the explorer's layers as it was. As all that is worn (decision 0136) each has three stuffs and one thing to look at.
#
#   python3 -W ignore tools/mockups/metalgear.py out.png [copper|bronze|steel] [times]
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

THEIRS = {**E.DRESS, **E.TONES}                                                                                                             # what the explorer has already: no colour here may take the name of one of theirs
E.TONES.update(j="#2a2a4e")
E.DRESS.update(copper=ramp("4a1c28 7a2f38 a8462f d0693a ec8d4c fbb478 ffe0a8"), bronze=ramp("33221e 5a3b24 84592a ad7d34 cfa04a ecc872 fbeba8"), jacket=ramp("38202a 57322f 7c4a33 a0683f bf8a54 d8ae78 ecd2a6"), quilt=ramp("5a3a3a 85583c b07c44 d2a052 e9c06a f6d98e fdeec0"),
               work=ramp("28283e 3a3e58 505874 6c7690 8c98ac b0bac6 d6dcdf"), rope=ramp("6a4a34 94703e bd9850 d8ba6c ead494 f6e8bc fdf6dc"), lamp=ramp("e08a2a f6b440 ffd766 ffeb98 fff6c8 fffbe6 ffffff"), wax=ramp("a08a78 c8b49c e4d6bc f4ead6 fcf6e8 fffcf4 ffffff"),
               crest=ramp("4c1430 7c1e38 b02c3c d8423e f0664c fa9468 ffc89c"), blue=ramp("1c2450 27387a 3452a4 4a72c6 6a98de 98c0f0 cce4fc"), strap=ramp("2e1a24 4a2a2c 6c4034 8c5a40 ac7a54 c89c74 e2c4a0"), horn=ramp("5a4a48 84705e aa957a cbb898 e4d6b8 f4ead2 fffaf0"), fell=ramp("4a3a44 6e5a5c 947e78 b8a596 d6c8b6 ece2d2 fdf8ec"),
               beak=ramp("8a3a1c b8561e e07a28 f49a3c ffba5c ffd68a fff0c4"), steel=ramp("1e2a44 34486c 557298 82a2c4 b2cee4 e0f2fa ffffff"), mail=ramp("26283a 3c4058 5a6080 7e86a4 a4acc4 ccd2e0 f0f2f8"), pelt=ramp("2a1a1c 46292a 68403a 8c5c4c b07e64 d2a486 eeccb0"), cream=ramp("6a5a68 9a8890 c4b4b0 e2d6c8 f4ecdc fdf8ee ffffff"), flame=ramp("c8401c e8642a ff8c34 ffb444 ffd45c ffe88c fff8d0"), moss=ramp("1e2c22 2e4430 446040 5f7e50 80a064 a6c27e d2e0a6"), snout=ramp("8a3a4a b4586a d87e88 f0a4a4 fcc6c0 ffe0d8 fff2ec"))
assert all({**E.DRESS, **E.TONES}[k] is v for k, v in THEIRS.items()), "a colour here has the name of one the explorer has"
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
    s.group(h, 0.5); s.bent((0, 6.0, 4.6, 0.9), (0, 0.2, 10.6, 1.25), (0, -7.8, 4.8, 0.9), "copper", tone=1.0)
    if way != "back": s.group(h, 0.4); s.egg((0, 7.0, 6.2), (2.9, 1.8, 2.9), "brass", tone=0.2); s.group(h, 0.2); s.egg((0, 8.5, 6.3), (1.9, 0.9, 1.9), "lamp", tone=1.5)
    else: s.group(h, 0.3); s.egg((0, -8.4, 3.4), (1.5, 1.0, 1.5), "brass", tone=0.4)


@low
def candlehat(o, way):
    """A hat of copper with a brim all round, and on top of it a stump of candle in its own wax, burning."""
    s, h = o.s, o.head; under(o); s.part = "hat"; s.group(h, 1.0); s.disc((0, -1.0, 3.2), 9.8, 0.85, "copper", hang=1.7, pitch=-7 if way != "back" else 7, tone=0.05); s.group(h, 0.8); s.egg((0, -1.2, 4.2), (6.5, 6.1, 4.4), "copper", tone=0.4)
    s.group(h, 0.3); s.ring((0, -1.2, 4.4), 6.4, 0.75, "strap", tone=0.3, pitch=-5)
    s.group(h, 0.5); s.egg((0, -0.8, 8.2), (3.3, 3.0, 1.3), "wax", tone=-0.3); s.limb((1.6, 1.6, 8.2, 0.9), (2.6, 3.4, 5.8, 0.8), "wax", tone=0.0); s.limb((0, -0.8, 8.4, 1.55), (0, -0.8, 11.0, 1.45), "wax", tone=0.6)
    s.group(h, 0.2); s.egg((0, -0.8, 13.6), (1.9, 1.8, 1.9), "flame", tone=0.6).limb((0, -0.8, 14.2, 1.3), (0.3 + o.wave(0.1, 0.5), -0.8, 17.0, 0.5), "flame", tone=-0.4); E.stamp(o, h((0, -0.6, 13.4)), ("w", "w"), 2.0)


@low
def molecap(o, way):
    """A cap like a mole's head: its long snout the peak, pink at the end, two small round ears low at the sides, its eyes shut."""
    s, h = o.s, o.head; under(o); s.part = "hat"; dome(o, "copper", r=(7.8, 7.6, 6.6)); s.group(h, 1.6); s.egg((0, 3.6, 5.4), (4.6, 6.6, 3.2), "copper", tone=0.6).egg((0, 9.6, 4.2), (2.5, 2.8, 2.0), "copper", tone=0.8)
    s.group(h, 0.3); s.egg((0, 12.2, 4.6), (1.9, 1.3, 1.6), "snout", tone=1.0)
    for x in SIDES: s.group(h, 0.3); s.egg((x * 7.4, -1.6, 6.4), (1.3, 1.9, 1.9), "copper", tone=-0.4); s.group(h, 0.2); s.egg((x * 8.1, -1.2, 6.4), (0.8, 1.2, 1.2), "snout", tone=0.2)
    s.group(h, 0.3); s.ring((0, -1.0, 2.4), 7.9, 0.95, "strap", tone=0.5, narrow=0.95, pitch=-5)
    if way != "back": o.marks += [("at", h((x * (3.4 + k), 7.4, 6.8 - 0.4 * k)), None, None, "#3a1820", None, None) for x in SIDES for k in (0, 1)]


def lampjacket(o, way, pack, scarf):
    """A jacket of thick leather, plates of copper on its shoulders, a rope over it."""
    s, b = o.s, o.body; s.group(b, 2.2); s.turned((0, 0, 0), [(4.8, 6.8), (6.2, 6.5), (10.0, 5.6), (14.0, 4.8), (16.2, 3.0)], "jacket", tex=folds(5, 0.6, 9), tone=0.1); sleeves(o, "jacket", "fell", "strap")
    s.group(b, 0.5); s.ring((0, 0.1, 7.6), 6.2, 1.0, "strap", tone=0.0, narrow=0.92); s.box((0, 6.3, 7.7), (1.5, 0.7, 1.3), "copper", soft=0.3, tone=1.0)
    for x in SIDES: s.group(b, 0.4); s.egg((x * 6.8, 0.4, 12.6), (3.6, 4.0, 2.5), "copper", tone=0.2, roll=x * 40); s.group(b, 0.2); s.egg((x * 6.4, 0.3, 14.4), (3.2, 3.5, 2.0), "copper", tone=0.9, roll=x * 34)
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
def owlhelm(o, way):
    """A helmet like an owl's head, for who keeps watch: two great round eyes over the brow, a beak between them, a tuft over each."""
    s, h = o.s, o.head; under(o); s.part = "hat"; dome(o, "bronze", r=(7.8, 7.7, 6.8)); s.group(h, 0.4); s.ring((0, -1.0, 2.2), 7.8, 0.95, "strap", tone=0.4, narrow=0.95, pitch=-6)
    for x in SIDES: s.group(h, 0.4); s.bent((x * 3.8, 2.6, 9.2, 1.6), (x * 6.2, 0.6, 10.4, 1.4), (x * 7.8, -1.0, 12.6, 0.5), "bronze", tone=0.7)
    if way == "back": return
    round_ = (".yy.", "yvwy", "yvvy", ".yy."); s.group(h, 0.3); s.egg((0, 6.4, 6.2), (6.6, 2.0, 3.0), "bronze", tone=0.9)
    for x in SIDES: E.stamp(o, h((x * 3.2 + (0.5 if x < 0 else 0.5), 8.4, 6.9)), tuple(q.replace("v", "j") for q in round_), 2.0)
    s.group(h, 0.2); s.limb((0, 8.2, 6.0, 1.0), (0, 9.4, 3.6, 0.6), "beak", tone=0.6)


@low
def watchhat(o, way):
    """The broad hat of a night watchman, of bronze, a band of green about it and a white feather in that."""
    s, h = o.s, o.head; under(o); s.part = "hat"; s.group(h, 1.0); s.disc((0, -1.0, 3.4), 10.6, 0.9, "bronze", hang=1.9, pitch=-7 if way != "back" else 7, tone=0.1); s.group(h, 0.8); s.egg((0, -1.2, 4.6), (6.4, 6.0, 5.4), "bronze", tone=0.4)
    s.group(h, 0.3); s.ring((0, -1.2, 4.8), 6.4, 1.05, "moss", tone=0.4, pitch=-5)
    x = {"front": -5.6, "back": 5.6}.get(way, 0.0); y = {"front": 1.0, "back": -2.0}.get(way, 4.4)
    s.group(h, 0.3); s.bent((x, y, 5.0, 0.9), (x * 1.35, y - 1.6, 9.4, 1.5), (x * 1.1 + o.wave(0.1, 0.6), y - 5.6, 13.0, 0.5), "fell", tone=1.3)
    s.group(h, 0.2); s.egg((x, y + 0.6, 5.0), (1.2, 1.2, 1.2), "bronze", tone=1.6)


def cuirass(o, way, pack, scarf):
    """A breastplate over a tunic of blue, strips of leather below it, and a short red cape."""
    s, b = o.s, o.body; s.group(b, 2.0); s.turned((0, 0, 0), [(4.8, 6.6), (6.4, 6.4), (10.0, 5.6), (14.0, 4.8), (16.2, 3.0)], "blue", tex=folds(6, 0.8, 9), tone=0.1); sleeves(o, "blue", "bronze", "strap")
    s.group(b, 0.3)
    for n in range(11): a = 2 * math.pi * (n + 0.5) / 11; c, d = math.sin(a), math.cos(a); s.limb((c * 6.0, d * 5.6, 8.0, 1.35), (c * 6.9, d * 6.3, 4.2, 1.25), "strap", tone=0.7 if n % 2 else 0.1)
    s.group(b, 0.8); s.turned((0, 0, 0), [(7.6, 6.1), (9.6, 5.9), (12.4, 6.0), (14.6, 5.0), (15.4, 3.6)], "bronze", tone=0.8); s.egg((-2.1, 4.6, 12.4), (2.6, 1.8, 2.1), "bronze", tone=0.4).egg((2.1, 4.6, 12.4), (2.6, 1.8, 2.1), "bronze", tone=0.2)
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


def greatcoat(o, way, pack, scarf):
    """A watchman's long green coat with a cape of its own over the shoulders, two rows of bronze buttons and a broad buckle."""
    s, b = o.s, o.body; s.group(b, 2.2); s.turned((0, 0, 0), [(2.6, 7.6), (5.0, 7.0), (9.0, 5.9), (13.6, 4.9), (16.2, 3.0)], "moss", tex=folds(6, 0.8, 9), tone=0.0); sleeves(o, "moss", "bronze", "strap", tone=0.1)
    s.group(b, 0.4); s.ring((0, 0.1, 8.0), 6.2, 1.05, "strap", tone=0.2, narrow=0.93); s.box((0, 6.4, 8.1), (1.7, 0.7, 1.5), "bronze", soft=0.3, tone=1.4)
    s.group(b, 0.6); s.turned((0, 0, 0), [(11.6, 7.4), (13.2, 6.7), (15.4, 4.8), (16.6, 3.2)], "moss", tex=folds(7, 0.6, 9), tone=0.7)
    if way != "back": o.marks += [("at", b((x, 7.6, z)), None, None, "#ffe08a", None, None) for x in (-2.0, 2.0) for z in (4.4, 6.4)]
    pack(); scarf("scarf")


def bronzelegs(o, way, of="strap"):
    """Greaves of bronze from the knee to the foot, over leather."""
    s, b = o.s, o.body; s.group(b, 1.2)
    for k in SIDES: f = o.foot(k); s.at(f).limb((*f.back(o.body((k * 2.8, -0.2, 7.0))), 2.6), (k * 3.1, 0.2, 3.0, 2.3), of, tone=0.2).egg((k * 3.3, 1.7, 1.8), (2.9, 4.0, 2.3), "strap", tone=0.6)
    for k in SIDES: s.group(o.foot(k), 0.4); s.limb((k * 3.15, 1.3, 5.6, 2.2), (k * 3.2, 1.2, 2.6, 2.2), "bronze", tone=0.6).box((k * 3.2, -3.4, 4.0), (4.0, 2.6, 5.0), "bronze", op=CUT, k=0.3)


# ---- Steel: the Knight's ----

@low
def visorhelm(o, way):
    """A knight's helmet with its visor thrown up over the brow, slits in it, and a long blue plume."""
    s, h = o.s, o.head; under(o); s.part = "hat"; dome(o, "steel", r=(7.8, 7.5, 7.0), cut=1.4)
    for x in SIDES: s.group(h, 0.6); s.bent((x * 7.0, 0.2, 3.4, 1.5), (x * 7.3, 2.2, -0.8, 1.7), (x * 5.8, 4.6, -4.0, 0.9), "steel", tone=0.2)
    if way != "back":
        slits = lambda p, n, a: np.where(np.mod(p[:, 0] + 40.9, 2.6) < 0.8, -2.4, 0.0)
        s.group(h, 0.4); s.egg((0, 5.6, 7.6), (6.6, 3.6, 2.4), "steel", tone=0.8, pitch=-34, tex=slits); s.group(h, 0.2); s.ring((0, 4.6, 5.6), 6.6, 0.6, "brass", tone=0.9, pitch=-18, narrow=0.8)
    for x in SIDES: s.group(h, 0.2); s.egg((x * 7.5, 1.6, 5.0), (1.2, 1.7, 1.7), "brass", tone=0.8)
    s.group(h, 0.4); s.bent((0, -1.0, 11.0, 1.5), (0, -7.0, 14.6, 2.4), (0 + o.wave(0.1, 0.8), -12.6, 8.0, 1.0), "blue", tone=0.5, tex=lambda p, n, a: np.where(np.mod(p[:, 1] * 0.8 + p[:, 2] * 0.5 + 40, 2.2) < 0.8, -0.8, 0.2))


@low
def bearhelm(o, way):
    """A helmet like a bear's head: a broad muzzle over the brow, round ears, small dark eyes."""
    s, h = o.s, o.head; under(o); s.part = "hat"; dome(o, "steel", r=(8.1, 7.7, 6.9), tone=-0.5); s.group(h, 1.2); s.egg((0, 5.6, 5.4), (4.2, 4.0, 2.7), "steel", tone=0.0).egg((0, 8.4, 4.8), (3.0, 2.2, 2.1), "steel", tone=0.5)
    for x in SIDES: s.group(h, 0.4); s.egg((x * 5.8, -0.6, 9.8), (2.6, 1.5, 2.6), "steel", tone=-0.4, yaw=x * 16); s.group(h, 0.2); s.egg((x * 5.8, 0.5, 9.9), (1.4, 0.8, 1.4), "pelt", tone=0.6)
    s.group(h, 0.4); s.ring((0, -1.0, 2.2), 8.0, 1.25, "pelt", tone=0.7, narrow=0.95, pitch=-5, tex=grain(1.1, 0.9))
    if way != "back":
        s.group(h, 0.2); s.egg((0, 10.3, 5.6), (1.6, 0.9, 1.1), "boot", tone=-1.6)
        for x in SIDES: E.stamp(o, h((x * 3.6 + 0.5, 6.4, 8.2)), ("j", "j"), 2.0)


@low
def towerhelm(o, way):
    """A helmet like the tower of a castle: battlements round its top, a window over the brow, and a red flag that flies from it."""
    s, h = o.s, o.head; under(o); s.part = "hat"; h = Frame((0, 0, -1.7), None, o.head); courses = lambda p, n, a: np.where(np.mod(p[:, 2] + 0.4, 2.7) < 0.55, -0.9, np.where(np.mod(np.arctan2(p[:, 0], p[:, 1]) * 3.2 + np.floor((p[:, 2] + 0.4) / 2.7) * 0.5 + 40, 1.0) < 0.14, -0.8, 0.1))
    s.group(h, 0.7); s.turned((0, -1.0, 0), [(1.6, 7.7), (4.0, 7.3), (9.4, 7.1), (10.4, 7.7)], "steel", tone=0.2, tex=courses, deep=0.94); s.group(h, 0.2); s.disc((0, -1.0, 10.0), 6.4, 0.5, "steel", tone=-1.6, narrow=0.94)
    for k in range(8):
        a = 2 * math.pi * (k + 0.5) / 8; s.group(h, 0.15); s.box((math.sin(a) * 6.7, -1.0 + math.cos(a) * 6.2, 11.6), (1.5, 1.1, 1.4), "steel", soft=0.3, tone=0.7, yaw=math.degrees(a))
    if way != "back": s.group(h, 0.2); s.egg((0, 6.4, 6.4), (1.3, 0.9, 2.0), "boot", tone=-1.8)
    s.group(h, 0.2); s.limb((0, -1.0, 9.6, 0.6), (0, -1.0, 18.4, 0.5), "strap", tone=1.4); m = -1 if way == "west" else 1; w = o.wave(0.1, 0.8)
    s.group(h, 0.2); s.bent((m * 0.6, -1.0, 16.8, 1.5), (m * 3.2, -1.0, 17.0 + w, 1.35), (m * 6.0, -1.0, 16.2 - w, 0.7), "crest", tone=0.6)


def knightplate(o, way, pack, scarf):
    """A breastplate and shoulders of steel over a coat in two colours, cream and blue, a belt of brass."""
    s, b = o.s, o.body; s.group(b, 2.2); halves = lambda p: np.where((p[:, 0] < 0) == (p[:, 2] > 6.0), 1, 0)
    s.turned((0, 0, 0), [(3.6, 7.2), (6.0, 6.7), (10.0, 5.7), (14.0, 4.8), (16.2, 3.0)], "blue", tex=folds(6, 0.8, 9), tone=0.1); sleeves(o, "mail", "steel", "strap", tone=0.1)
    s.group(b, 0.3); s.bent((0, 6.6, 7.4, 1.9), (0, 7.4, 5.2, 2.1), (0, 7.6, 3.0, 1.9), "cream", tone=0.5)
    s.group(b, 0.7); s.turned((0, 0, 0), [(8.2, 6.1), (10.4, 6.1), (13.0, 5.9), (14.8, 4.8), (15.6, 3.5)], "steel", tone=0.5); s.group(b, 0.3); s.limb((0, 5.6, 14.4, 0.7), (0, 6.4, 9.0, 0.6), "steel", tone=1.4)
    s.group(b, 0.3); s.ring((0, 0.1, 8.0), 6.2, 0.95, "brass", tone=0.5, narrow=0.95)
    for x in SIDES: s.group(b, 0.4); s.egg((x * 6.4, 0.2, 13.4), (3.7, 4.0, 2.5), "steel", tone=0.3, roll=x * 34); s.group(b, 0.2); s.egg((x * 6.2, 0.1, 14.8), (2.9, 3.2, 1.7), "steel", tone=1.0, roll=x * 32)
    pack(); scarf("scarf")


def bearcoat(o, way, pack, scarf):
    """A shirt of mail, and over the shoulders the skin of a bear."""
    s, b = o.s, o.body; knit = lambda p, n, a: np.where((np.floor(p[:, 0] / 1.3 + 40) + np.floor(p[:, 2] / 1.1 + 40)) % 2 == 0, -0.55, 0.35)
    s.group(b, 2.2); s.turned((0, 0, 0), [(3.8, 7.1), (6.0, 6.7), (10.0, 5.7), (14.0, 4.8), (16.2, 3.0)], "mail", tex=knit, tone=0.0); sleeves(o, "mail", "pelt", "strap", tone=0.0)
    s.group(b, 0.4); s.ring((0, 0.1, 7.6), 6.3, 1.1, "strap", tone=0.2, narrow=0.93); s.group(b, 0.2); s.egg((0, 6.5, 7.7), (1.6, 0.8, 1.5), "steel", tone=1.2)
    s.group(b, 0.9); s.turned((0, 0, 0), [(10.8, 8.0), (12.6, 7.4), (15.0, 5.4), (16.6, 3.6)], "pelt", tex=grain(1.2, 1.0), tone=0.5)
    for x in SIDES: s.group(b, 0.3); s.limb((x * 2.2, 6.6, 12.6, 1.2), (x * 2.6, 7.4, 9.4, 0.9), "pelt", tone=0.6)
    pack(); scarf("scarf")


def gatecoat(o, way, pack, scarf):
    """A coat the colour of stone, on its breast a red shield with a gate in it; steel at the shoulders."""
    s, b = o.s, o.body; s.group(b, 2.2); s.turned((0, 0, 0), [(3.4, 7.3), (6.0, 6.8), (10.0, 5.7), (14.0, 4.8), (16.2, 3.0)], "work", tex=folds(6, 0.8, 9), tone=0.6); sleeves(o, "work", "steel", "strap", tone=0.6)
    s.group(b, 0.4); s.ring((0, 0.1, 7.2), 6.4, 0.95, "strap", tone=0.1, narrow=0.93)
    s.group(b, 0.2); s.egg((0, 5.9, 10.6), (2.9, 1.0, 3.0), "crest", tone=0.4, pitch=-8)
    if way != "back": E.stamp(o, b((0, 7.0, 10.4)), (".y.", "yyy", "y.y"), 1.6)
    for x in SIDES: s.group(b, 0.4); s.egg((x * 6.2, 0.2, 13.8), (3.6, 3.9, 2.3), "steel", tone=0.5, roll=x * 34)
    pack(); scarf("scarf")


def steellegs(o, way, of="work"):
    """Steel from the knee to the toe, over strong cloth."""
    s, b = o.s, o.body; s.group(b, 1.2)
    for k in SIDES: f = o.foot(k); s.at(f).limb((*f.back(o.body((k * 2.8, -0.2, 7.0))), 2.7), (k * 3.1, 0.2, 3.0, 2.4), of, tone=0.0).egg((k * 3.3, 1.7, 1.8), (3.0, 4.1, 2.4), "steel", tone=0.2)
    for k in SIDES: s.group(o.foot(k), 0.4); s.limb((k * 3.15, 1.3, 5.6, 2.2), (k * 3.2, 1.2, 2.6, 2.2), "steel", tone=0.4).box((k * 3.2, -3.4, 4.0), (4.0, 2.6, 5.0), "steel", op=CUT, k=0.3); s.group(o.foot(k), 0.2); s.egg((k * 3.2, 2.7, 5.4), (1.8, 1.1, 1.6), "steel", tone=1.2)


E.MORE.update(lampcap=lampcap, candlehat=candlehat, molecap=molecap, lampjacket=lampjacket, quilted=quilted, digger=digger, copperlegs=copperlegs, crested=crested, owlhelm=owlhelm, watchhat=watchhat, cuirass=cuirass, scales=scales, greatcoat=greatcoat, bronzelegs=bronzelegs, visorhelm=visorhelm, bearhelm=bearhelm, towerhelm=towerhelm, knightplate=knightplate, bearcoat=bearcoat, gatecoat=gatecoat, steellegs=steellegs)


def into_the_game():
    """Adds all of these to the explorer's layers (export_figure.py): the hair lies in a form of its own under them, and a face sits as low as under a hat."""
    global HATS
    HATS = ("lampcap", "candlehat", "molecap", "crested", "owlhelm", "watchhat"); E.FORMS = (*E.FORMS, "helmet"); E.LAYERS["hair"] = tuple("%s %s" % (q, f) for q in E.STYLES for f in E.FORMS)
    E.LAYERS["hat"] += HATS; E.UNDER.update({h: ("shaded", "helmet") for h in HATS}); E.SETS["head"].update({h: dict(face="shaded", hair="own helmet", hat=h) for h in HATS})
    E.LAYERS["body"] += ("lampjacket", "quilted", "digger", "cuirass", "scales", "greatcoat"); E.LAYERS["neck"] += ("redcape", "bluescarf")
    E.SETS["body"].update({b: dict(body=b, neck="scarf", pack="pack") for b in ("lampjacket", "quilted", "digger", "greatcoat")}); E.SETS["body"].update(cuirass=dict(body="cuirass", neck="redcape"), scales=dict(body="scales", neck="bluescarf", pack="pack"))
    E.LAYERS["legs"] += ("copperlegs", "bronzelegs"); E.LAYERS["feet"] += ("copperboots", "bronzeboots"); E.SETS["legs"].update(copperlegs=dict(feet="copperboots", legs="copperlegs"), bronzelegs=dict(feet="bronzeboots", legs="bronzelegs"))
    E.SETS["under"].update({b: dict(body=b, cloak="ravens") for b in ("lampjacket", "quilted", "digger", "cuirass", "scales", "greatcoat")})


SETS = dict(copper=(("lampcap", "lampjacket", "copperlegs"), ("candlehat", "quilted", "copperlegs"), ("molecap", "digger", "copperlegs")), bronze=(("crested", "cuirass", "bronzelegs"), ("owlhelm", "scales", "bronzelegs"), ("watchhat", "greatcoat", "bronzelegs")), steel=(("visorhelm", "knightplate", "steellegs"), ("bearhelm", "bearcoat", "steellegs"), ("towerhelm", "gatecoat", "steellegs")))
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
