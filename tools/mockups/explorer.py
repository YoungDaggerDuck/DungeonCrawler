# The player, one of the little folk (little_folk.py says how those are made; the owner, 24 December 2026: "This is SO FUCKING GOOD! Yes, please proceed with the rest!"): a small bundle of a coat, wild hair, a scarf, and all they own on their back. They are made in three parts, legs, body and head, so that whatever is worn on
# one goes with whatever is worn on the others: export_figure.py writes the parts out and the game puts them together, whatever is nearest seen.
# With nothing worn they are pixel for pixel the one the owner approved (little_folk.py's `explorer`), and stay so (the owner: "The approved characters were fucking perfect already! Let's not change up on that!"); only their steps are longer, which he likes.
#
#   python3 -W ignore tools/mockups/explorer.py out.png [times]        a sheet: everything worn, from every side, and everything they do

import math
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from little_folk import *  # noqa: E402,F401,F403
import little_folk as L  # noqa: E402

HEADS, BODIES, LEGS, BACKS = ("bare", "blossom", "hood", "crown", "towel", "fisher", "wreath", "tricorn"), ("coat", "robe", "tunic", "skin"), ("boots", "sandals", "leggings", "waders"), ("ravens",)

# The layers the game puts them together from (decision 0177; the owner, 27 December 2026: "maybe we already now implement the 'paper doll'... I don't want to change the look of ANYTHING"), each with the names of what there is of it, and which layers were sculpted as one: a family. Of hair there is every style in four forms, for
# what is on the head says what it does to the hair: it lies free, it lies round under a ring or a cap, it is pressed flat under a hat, or no more than a fringe of it is seen. And a face sits a little lower under a hat.
FAMILY = dict(feet="legs", legs="legs", body="body", neck="body", pack="body", face="head", hair="head", hat="head", cloak="back"); FORMS = ("free", "round", "pressed", "fringe"); STYLES = ("own",)
LAYERS = dict(feet=("boots", "sandals", "woolboots", "waders"), legs=("breeches", "stockings", "leaves", "waders"), body=("coat", "robe", "tunic", "skin"), neck=("scarf", "shawl", "wool"), pack=("pack",), face=("open", "shaded"), hair=tuple("%s %s" % (s, f) for s in STYLES for f in FORMS),
              hat=("goggles", "blossom", "hood", "crown", "towel", "fisher", "wreath", "tricorn"), cloak=("ravens",))
UNDER = dict(goggles=("open", "free"), blossom=("shaded", "pressed"), hood=("shaded", "fringe"), crown=("open", "round"), towel=("open", "round"), fisher=("shaded", "pressed"), wreath=("open", "round"), tricorn=("shaded", "pressed"))      # what each does to the face and the hair under it

# What the explorer was sculpted in as one, layer by layer: these look in the game as they were sculpted, to the pixel (export_figure.py). What is new needs none of this: it is a layer alone.
SETS = dict(legs=dict(boots=dict(feet="boots", legs="breeches"), sandals=dict(feet="sandals", legs="stockings"), leggings=dict(feet="woolboots", legs="leaves"), waders=dict(feet="waders", legs="waders")),
            body=dict(coat=dict(body="coat", neck="scarf", pack="pack"), robe=dict(body="robe", neck="shawl", pack="pack"), tunic=dict(body="tunic", neck="wool", pack="pack"), skin=dict(body="skin")),
            head={h: dict(face=UNDER[t][0], hair="own " + UNDER[t][1], hat=t) for h, t in zip(HEADS, ("goggles", *HEADS[1:]))}, under={b: dict(body=b, cloak="ravens") for b in ("coat", "robe", "tunic")}, back=dict(ravens=dict(cloak="ravens")))

LEAF = ramp("1f3f3a 2a5d40 3a8045 58a546 86c850 b8e468 e6f8a4"); STRAW = ramp("7a4c30 a87438 d09c44 eabf5c f8dc82 fff0b0 fffbe0"); PINK = ramp("6e2a52 9e4470 cc6a90 ee94ac fbbcc2 ffdcd8 fff2ec"); PLUMS = ramp("3a1c40 54284e 7c3460 a84872 cc6c8c e698a8 f8c8c8")
CAPS = ramp("17505c 1f7d80 35aca0 62d6bc 9cf0d4 d2fcec ffffff"); STOCK = ramp("30244a 3e3056 4e3e68 685884 8876a2 aca0c0 d4cce0"); STEM = ramp("5c5870 86839a b2b0c0 d6d4da ece8e4 fbf8f0 ffffff"); EARTH = ramp("38202a 57322f 80492f ae6a38 cf8f4c e8b872 f8dca4")

DRESS = dict(face=SKIN, skin=SKIN, hair=CHESTNUT, coat=PETROL, fur=CREAM, scarf=RED, mitts=RED, legs=LEATHER, boot=BOOT, brass=BRASS, glass=GLASS, pack=WOOD, roll=MOSS,
             straw=STRAW, ribbon=PLUMS, robe=PINK, shawl=ramp("9c6a80 c090a0 e2b8bc f6dcd6 fdf0e6 fffaf2 ffffff"), stock=STOCK,
             leaf=LEAF, sprig=ramp("245238 35783c 58a545 8fce50 c2ea6a e8fa9c fcffd4"), hide=EARTH, wool=MUSTARD, gloves=LEATHER, caps=CAPS, stem=STEM, gloom=ramp("33304e 3a345c 433b6c 4e467e 5d5494 7c74ae a49ecb"), feather=ramp("30365a 384066 44547c 54688e 6484a2 8caabe c8dade"), bone=ramp("544a62 7a7086 a39aa8 c6bebf dfd9ca f1ecda fbf7ea"),
             felt=ramp("3a4030 545c3a 727a48 939a5c b2b67c d2d29e f0eec8"), rubber=ramp("22362e 30503e 446e50 5f8f64 84b07e b0cf9e deecc4"),
             navy=ramp("1e2340 283058 354074 465494 6474b4 8f9ed0 c6d0ec"), gilt=ramp("7a4416 a8671f d29130 efbb46 ffdc6e fff0ac fffbe4"), plume=ramp("8c8ea8 b0b2c6 d0d2de e8e8ee f8f6f4 ffffff ffffff"))


# What is too small to be sculpted is set by hand, a pixel at a time, as eyes are: a cherry blossom and a smaller one, from their middle.
TONES = dict(w="#fffaf4", p="#ffd6d8", d="#cf5a7c", y="#ffd45c", s="#e2ecff", b="#a3b8f4", n="#6a80d8", e="#ff9c38", f="#dc561c", k="#f2689e", t="#fab8d8", v="#c6a6fb", u="#8f68d6", r="#f6646c", q="#b82c48"); BLOOM = (".ww.w.", "wwpwww", "wwyypw", ".pyyww", "wwwpwp", ".w.wp."); BUD = (".w.", "wyw", ".p.")

# What of them is only a colour (decision 0177): each pixel is told as a stuff and one of its seven tones, so skin, hair and eyes of another colour are the same pictures. The first of each is their own; the others are the tavern people's (little_folk.py).
SKINS = dict(fair=SKIN, rosy=ROSY, tan=TAN, brown=BROWN, dark=ramp("24141c 3f2426 5e3730 7c4d3e 9c6a52 c08e6e e2ba94")); HAIRS = dict(chestnut=CHESTNUT, ginger=GINGER, blond=BLOND, raven=RAVEN, silver=STONEHAIR, white=WHITE); EYES = {n: IRIS[n] for n in ("brown", *(n for n in IRIS if n != "brown"))}


# How they are built (decision 0195; the owner, 28 December 2026: "redo character a tad slimmer and smaller"). They were sculpted at a size of 0.84, as broad as the bundle they are; every number below is still of that. size: how large they are made; big: their head, of that; wide, deep and thin: how broad
# their body is, how thick from front to back, and how thick an arm or a leg; arms: how much higher their hands hang; goggles: how much higher those sit on their hair, but from behind. EXPLORER="size=0.84,wide=1" tries another.
BUILD = dict(size=0.76, big=0.99, wide=0.86, deep=0.92, thin=0.92, arms=1.0, goggles=0.5)
BUILD.update({k: float(v) for k, v in (q.split("=") for q in os.environ.get("EXPLORER", "").split(",") if q)})
SCALE = BUILD["size"] / 0.84                                                                                                         # what is told in pixels from their feet, a hand's place in a swing, is told of the size they were sculpted at


class Built(L.Sculpt):
    """The same rounds, those of the body narrower, from front to back too, and a limb thinner; the head is as it is told."""
    way = ""
    def _slim(self): return self.part in ("legs", "body", "neck", "pack", "cloak")
    def _to(self, q): return (q[0] * BUILD["wide"], q[1] * BUILD["deep"], q[2], *(v * BUILD["thin"] for v in q[3:]))
    def _up(self, c): return (c[0], c[1], c[2] + BUILD["goggles"]) if self.part == "hat" and self.bare and self.way != "back" else c
    def limb(self, a, b, of, **k): return super().limb(*((self._to(q) for q in (a, b)) if self._slim() else (a, b)), of, **k)
    def bent(self, a, b, c, of, **k): return super().bent(*((self._to(q) for q in (a, b, c)) if self._slim() else (a, b, c)), of, **k)
    def egg(self, c, r, of, **k):
        if self._slim(): c, r = self._to(c), (r[0] * (BUILD["wide"] + BUILD["thin"]) / 2, r[1] * (BUILD["deep"] + BUILD["thin"]) / 2, r[2])
        return super().egg(self._up(c), r, of, **k)
    def ring(self, c, r, thick, of, **k):
        if self._slim(): c, r, thick = self._to(c), r * BUILD["wide"], thick * BUILD["thin"]
        return super().ring(self._up(c), r, thick, of, **k)
    def box(self, c, r, of, **k):
        if self._slim(): c, r = self._to(c), (r[0] * BUILD["wide"], r[1] * BUILD["deep"], r[2])
        return super().box(c, r, of, **k)
    def turned(self, c, profile, of, **k):
        if self._slim(): c, profile = self._to(c), [(z, r * BUILD["wide"]) for z, r in profile]
        return super().turned(c, profile, of, **k)


class Explorer(L.One):
    """Somebody from one side, built so."""
    def __init__(self, way, head, bare, **k): super().__init__(way, head, size=BUILD["size"], big=BUILD["big"], **k); self.s = Built(); self.s.way, self.s.bare = way, bare
    def sleeve(self, m, a, e, w, of, free=False, **k): up = BUILD["arms"]; return super().sleeve(m, a, (*e[:2], e[2] + up / 2, e[3]), (*w[:2], w[2] + up, w[3]), of, free, **k)
    def wrist(self, m): f = super().wrist(m); f.at = f.at + self.body.A @ np.array([0, 0, BUILD["arms"] * self.body.big]); return f


# What is not worn in the game yet, by name: a function each, of somebody, their side, and the pack and the scarf to put on or leave (metalgear.py draws what is to be chosen from). A hat that hangs low says so (`low`).
MORE = {}


def stamp(o, at, rows, near=1.6):
    """Sets a small picture where a place of the world is seen, if nothing is before it."""
    for j, row in enumerate(rows): [o.marks.append(("at", np.asarray(at) + np.array([i - len(row) // 2, near, near * DEEP - (j - len(rows) // 2)]), None, None, TONES[c], None, None)) for i, c in enumerate(row) if c != "."]


def explorer(way="front", pose=None, head="bare", body="coat", legs="boots", back=None):
    """The player from one side, doing something, in what they wear."""
    o = Explorer(way, (0, 1.4, 20.8), head in ("bare", "crown"), pose=pose, nod=-16, gait=(3.7, 2.6, 1.2, 4.0, 30.0)); s, b, h_, n_ = o.s, o.body, o.head, o.neck; sides = (-1, 1)

    s.part = "legs"
    if legs == "boots": boots(o, 3.1, 1.6, "boot", (2.9, 3.9, 2.5), "legs", 7.0, 2.8, 1.2)
    elif legs == "sandals":                                                                                                          # stockings, and straw under them with a strap
        s.group(b, 1.0)
        for k in sides: f = o.foot(k); s.at(f).limb((*f.back(o.body((k * 2.8, -0.2, 7.0))), 2.7), (k * 3.1, 0.2, 2.6, 2.3), "stock", tone=0.5).egg((k * 3.3, 1.5, 2.2), (2.3, 3.0, 1.8), "stock", tone=0.9)
        for k in sides: s.group(o.foot(k), 0.3); s.egg((k * 3.3, 1.8, 0.7), (2.9, 4.1, 0.95), "straw", tone=0.5); s.group(o.foot(k), 0.2); s.bent((k * 3.3 - 2.5, 1.6, 1.0, 0.75), (k * 3.3, 2.9, 3.6, 0.85), (k * 3.3 + 2.5, 1.6, 1.0, 0.75), "ribbon", tone=1.0)
    elif legs == "waders":                                                                                                           # Birger's: green rubber up under the coat, heavy boots with brown soles
        s.group(b, 1.0)
        for k in sides: f = o.foot(k); s.at(f).limb((*f.back(o.body((k * 2.8, -0.2, 7.2))), 3.0), (k * 3.2, 0.2, 3.2, 2.9), "rubber", tone=0.2, tex=rings(7, 0.7, 0.3)).egg((k * 3.4, 1.8, 2.1), (3.2, 4.3, 2.6), "rubber", tone=0.7)
        for k in sides: s.group(o.foot(k), 0.2); s.egg((k * 3.4, 1.9, 0.2), (3.4, 4.6, 0.9), "boot", tone=0.8)
    elif legs in MORE: MORE[legs](o, way)
    else:                                                                                                                            # leaf-green, tucked into boots with wool at the top
        s.group(b, 1.2)
        for k in sides: f = o.foot(k); s.at(f).limb((*f.back(o.body((k * 2.8, -0.2, 7.0))), 2.8), (k * 3.1, 0.2, 3.0, 2.5), "leaf", tone=0.4).egg((k * 3.3, 1.6, 1.8), (3.0, 4.0, 2.4), "hide", tone=0.5)
        for k in sides: s.group(o.foot(k), 0.3); s.ring((k * 3.1, 0.3, 3.7), 2.5, 0.95, "fur", tone=0.9)

    s.part = "body"; over = back == "ravens"                                                                                         # under a cloak neither pack nor scarf is seen (the owner, 25 December 2026)
    def of(part): s.part = part
    pack = lambda: (of("pack"), s.group(b, 1.0), s.box((0, -6.6, 11.6), (5.4, 3.0, 5.0), "pack", soft=2.0, tone=0.3), s.limb((-5.8, -6.8, 17.6, 2.4), (5.8, -6.8, 17.6, 2.4), "roll", tone=0.2, tex=rings(6, 1.0, 0.3)), s.group(b, 0.3), s.box((0, -9.4, 10.4), (2.6, 0.9, 2.2), "pack", soft=0.6, tone=1.2),
                                     s.egg((0, -10.4, 11.6), (0.8, 0.6, 0.8), "brass", tone=1.0))
    def scarf(of): s.part = "neck"; s.group(b, 1.0); s.ring((0, 0.8, 15.6), 4.7, 2.7, of, tex=ribbed(1.4, 0.9), narrow=0.95).bent((-3.0, 4.4, 15.0, 1.9), (-3.4 + o.wave(0, 0.5), 6.6, 11.4, 1.9), (-3.0 + o.wave(0.15, 1.2), 6.8, 7.4, 1.7), of, tex=rings(6, 0.9, 0.42)).bent((3.4, -4.6, 16.0, 1.9), (8.4, -6.8, 15.6 + o.wave(0.2, 1.2), 2.2), (12.6, -8.0, 17.6 + o.wave(0, 2.4), 1.7), of, tex=rings(6, 0.9, 0.42))
    if body == "coat":
        s.group(b, 2.2); s.turned((0, 0, 0), [(4.4, 7.4), (6.0, 7.0), (10.0, 5.7), (14.0, 4.8), (16.2, 3.0)], "coat", tex=folds(6, 0.8, 10), tone=0.2)
        for x in sides: o.sleeve(x, (x * 4.0, -0.4, 14.0, 3.0), (x * 8.2, 0.2, 10.8, 3.2), (x * 8.0, 3.4, 7.4, 2.6), "coat", True, tone=0.2)
        s.group(b, 0.7); s.ring((0, 0, 4.8), 6.7, 1.35, "fur", tone=0.8, narrow=0.9); [s.at(o.wrist(x)).ring((x * 7.8, 3.8, 6.8), 2.0, 1.15, "fur", tone=0.8, pitch=34, roll=x * -8) for x in sides]
        s.group(b, 0.6); [s.at(o.wrist(x)).egg((x * 7.5, 4.9, 5.0), (2.2, 2.1, 2.1), "mitts", tone=0.4) for x in sides]
        s.group(b, 0.4); [s.limb((x * 3.6, 4.4, 14.4, 0.9), (x * 3.4, 5.6, 8.6, 0.9), "boot", tone=1.0) for x in sides]; s.box((0, 5.9, 8.6), (3.2, 0.7, 0.9), "boot", soft=0.3, tone=1.0); s.box((0.2, 6.6, 8.7), (1.2, 0.6, 1.2), "brass", soft=0.3, tone=0.9)
        over or (pack(), scarf("scarf"))
    elif body == "robe":                                                                                                             # wide sleeves, a collar laid over itself, a broad sash with a knot of gold
        s.group(b, 2.2); s.turned((0, 0, 0), [(3.6, 7.0), (5.4, 6.8), (9.6, 5.5), (14.0, 4.8), (16.2, 3.0)], "robe", tex=folds(5, 0.9, 40), tone=0.3)
        for x in sides: o.sleeve(x, (x * 4.0, -0.4, 14.0, 3.0), (x * 8.0, 0.2, 10.8, 3.4), (x * 7.8, 3.0, 7.6, 3.3), "robe", True, tone=0.3)
        s.group(b, 0.5); s.ring((0, 0, 4.0), 6.5, 0.9, "ribbon", tone=1.2, narrow=0.9); [s.at(o.wrist(x)).ring((x * 7.7, 3.5, 6.9), 2.7, 0.8, "fur", tone=0.7, pitch=34, roll=x * -8) for x in sides]
        s.group(b, 0.6); [s.at(o.wrist(x)).egg((x * 7.4, 4.7, 5.2), (1.9, 1.9, 1.9), "skin", tone=0.4) for x in sides]
        s.group(b, 0.3); s.limb((3.6, 3.6, 14.6, 1.0), (-1.6, 5.9, 9.6, 1.1), "fur", tone=0.9).limb((-3.6, 3.6, 14.6, 1.0), (0.6, 5.8, 11.4, 1.0), "fur", tone=0.6)
        s.group(b, 0.4); s.ring((0, 0.2, 9.4), 5.3, 1.35, "ribbon", tone=0.3, narrow=0.95); s.group(b, 0.2); s.egg((0.4, 6.4, 9.4), (1.5, 0.9, 1.3), "brass", tone=1.0)
        over or (pack(), scarf("shawl"))
    elif body == "skin":                                                                                                             # nothing on, for the hot spring
        s.group(b, 2.0); s.turned((0, 0, 0), [(4.4, 5.0), (10.0, 4.6), (14.0, 4.4), (16.2, 2.6)], "skin", tone=0.2)
        for x in sides: o.sleeve(x, (x * 3.8, -0.4, 13.8, 2.4), (x * 6.6, 0.4, 10.8, 2.2), (x * 6.4, 2.6, 7.4, 2.0), "skin", True, tone=0.2)
    elif body in MORE: MORE[body](o, way, (lambda: None) if over else pack, (lambda of: None) if over else scarf)
    else:                                                                                                                            # leaves over leaves, a hide laced across the chest, wool at the hands
        s.group(b, 2.0); s.turned((0, 0, 0), [(5.4, 6.8), (7.0, 6.6), (10.0, 5.7), (14.0, 4.8), (16.2, 3.0)], "leaf", tex=folds(6, 0.7, 70), tone=0.2)
        for x in sides: o.sleeve(x, (x * 4.0, -0.4, 14.0, 3.0), (x * 8.2, 0.2, 10.8, 3.2), (x * 8.0, 3.4, 7.4, 2.5), "leaf", True, tone=0.1)
        s.group(b, 0.5)
        for n in range(10): a = 2 * math.pi * (n + 0.5) / 10; c, d = math.sin(a), math.cos(a); s.bent((c * 5.6, d * 5.2, 7.6, 1.9), (c * 7.0, d * 6.4, 5.4, 1.9), (c * 7.3, d * 6.7, 3.0 + 0.7 * (n % 2), 0.5), "leaf", tone=0.5 if n % 2 else 0.05)
        s.group(b, 0.5); s.egg((0, 1.0, 11.8), (5.4, 5.3, 3.6), "hide", tone=0.4).box((0, 5.0, 12.0), (4.6, 5.0, 4.6), "hide", soft=1.0, op=KEEP, k=0.3)
        s.group(b, 0.3); s.ring((0, 0.1, 8.7), 5.9, 0.95, "hide", tone=-0.8, narrow=0.94); s.box((0, 6.0, 8.8), (1.2, 0.7, 1.2), "brass", soft=0.3, tone=0.9)
        s.group(b, 0.7); [s.at(o.wrist(x)).ring((x * 7.8, 3.8, 6.8), 2.0, 1.1, "fur", tone=0.8, pitch=34, roll=x * -8) for x in sides]
        s.group(b, 0.6); [s.at(o.wrist(x)).egg((x * 7.5, 4.9, 5.0), (2.2, 2.1, 2.1), "gloves", tone=0.5) for x in sides]
        for x in sides: s.group(b, 0.3); s.egg((x * 6.0, 0.0, 14.2), (3.2, 3.4, 1.6), "sprig", tone=-0.3, roll=x * 34)
        over or (pack(), scarf("wool"))
        for n, (x, z) in enumerate(((-1.4, 12.4), (1.4, 12.4), (0, 11.0))): o.marks.append(("at", o.body((x, 6.5, z)), None, None, "#fdf4de", None, None))

    if back == "ravens":                                                                                                             # the Stranger's cloak: heavy and violet over all that is on their back, his feathers over the shoulders, open before the chest, and on one shoulder a raven's skull
        s.part = "cloak"; w = 0.35 * o.wave(0.1, 1.0); front = lambda wide, of: s.egg((0, 12.0, 8.0), (wide, 11.6, 14.0), of, op=CUT, k=0.8)
        s.group(b, 2.0); s.turned((0, -1.6, 0), [(1.6, 11.8), (5.0, 11.2), (10.0, 9.8), (15.0, 7.4), (17.2, 4.6)], "gloom", tex=folds(7, 1.3, 7), tone=0.4).egg((0, -6.8, 10.0), (8.0, 5.8, 6.6), "gloom", tone=0.4); front(8.4, "gloom")
        [s.egg((11.6 * math.sin(math.radians(a)), -1.6 + 11.4 * math.cos(math.radians(a)), 0.6), (1.7, 1.7, 1.4 + 1.1 * (k % 3)), "gloom", op=CUT, k=0.4) for k, a in enumerate(range(76, 290, 28))]
        s.group(b, 1.2); s.turned((0, -0.8, 0), [(11.4, 11.6), (13.0, 11.0), (15.0, 9.0), (16.6, 6.8), (18.2, 4.4)], "feather", tone=-1.2).egg((0, -6.4, 14.6), (7.4, 6.0, 3.4), "feather", tone=-1.2); front(4.4, "feather")
        for n, (r, z, l, many, back_) in enumerate(((11.6, 11.8, 3.0, 13, 1.6), (10.6, 14.2, 2.6, 11, 1.8), (8.0, 16.6, 2.2, 9, 2.0))):          # three rows of feathers, each over the next like tiles on a roof
            s.group(b, 0.2)
            for k in range(many): a = math.radians(30 + 300 * (k + 0.5 * (n % 2)) / (many - 1 + 0.5 * (n % 2))); d = math.cos(a); s.egg((r * math.sin(a), -0.9 + (r - 0.4 + back_ * max(0, -d)) * d, z - 0.4 * l + (w if k % 2 else -w) * (n == 0)), (1.9, 1.1, l), "feather", tone=(1.0 if k % 2 else -0.1) + 0.3 * n, yaw=math.degrees(a), pitch=-20)
        if way == "side": s.group(b, 0.3)                                                                                              # from there it is behind their chin, and would be read as a beak of their own
        else: s.group(b, 0.3); s.egg((9.2, 4.6, 15.4), (2.4, 2.0, 1.9), "bone", tone=1.0).limb((10.2, 6.4, 14.4, 1.2), (11.4, 8.6, 12.0, 0.5), "bone", tone=0.6); o.marks.append(("at", b((9.8, 7.4, 15.6)), None, None, "#2a1826", None, None))
    s.part = "face"; skull(s, h_, (6.7, 6.3, 6.0), (1.0, 0.9, 0.8), -1.9, 0.0 if head == "hood" else 1.0, 2.6); s.part = "hair"; s.group(h_, 0.8)
    if head in ("bare", "crown", "towel"):
        s.egg((0, -1.0, 1.2), (7.3, 6.7, 6.3), "hair").egg((0, 6.8, -2.0), (6.5, 6.0, 5.6), "hair", op=CUT, k=0.6)
        for a, l, w, up in ((-150, 8.6, 2.2, -1.0), (-120, 9.4, 2.2, 0.0), (-92, 9.8, 2.1, 1.4), (-64, 9.2, 2.0, 2.0), (-38, 8.8, 1.9, 2.4), (-14, 8.6, 1.9, 2.8), (12, 8.8, 1.9, 2.8), (36, 9.0, 1.9, 2.2), (62, 9.6, 2.1, 1.6), (92, 10.0, 2.1, 1.0), (120, 9.6, 2.2, -0.4), (150, 8.8, 2.2, -1.2), (180, 8.6, 2.3, -1.6)):
            c, d = math.sin(math.radians(a)), math.cos(math.radians(a)); s.bent((c * 2.0, -1.4 + d * 2.0, 7.0, 1.9), (c * 6.4, -0.6 + d * 5.6, 5.4, w), (c * l, -0.4 + d * (l - 1.2), up, 0.5), "hair", tone=0.25 if a < 0 else -0.05)
        if head == "towel": s.part = "hat"; s.group(h_, 0.5); s.box((0.2, 0.4, 9.0), (4.6, 3.4, 1.3), "fur", soft=1.0, tone=0.7, roll=-4).box((0.4, 0.2, 11.0), (4.2, 3.1, 1.1), "fur", soft=0.9, tone=1.0, roll=3); s.group(h_, 0.2); s.box((-2.6, 0.4, 10.0), (0.7, 3.6, 2.4), "scarf", soft=0.4, tone=0.9)
        if head == "bare": s.bent((-1.0, -2.0, 7.4, 1.6), (1.6, -2.4, 10.2, 1.3), (4.6, -1.6, 10.6, 0.4), "hair", tone=0.4)
        if head != "towel": s.part = "hat"; s.group(h_, 0.4); s.ring((0, 0, 2.4), 7.5, 0.95, "boot", tone=0.6, narrow=0.94, pitch=-8); [s.egg((x * 2.9, 6.3, 3.5), (2.8, 1.7, 2.5), "brass", tone=0.4, pitch=-20, yaw=x * 16).egg((x * 3.05, 7.4, 3.9), (1.9, 1.2, 1.7), "glass", tone=0.5, pitch=-20, yaw=x * 16) for x in sides]
    if head == "crown":                                                                                                              # a wreath of moss, and caps that shine out of it
        s.group(h_, 0.8); s.ring((0, -0.9, 6.8), 6.0, 1.6, "leaf", tone=0.5, narrow=0.95, pitch=-4, tex=grain(0.9))
        for x, y, z, r in ((0.2, 0.2, 14.0, 3.2), (-5.4, 0.6, 11.0, 2.5), (5.6, 0.2, 11.6, 2.4)): s.group(h_, 0.2); s.limb((x * 0.86, y * 0.94, 6.4, 1.0), (x, y, z - 0.8, 0.85), "stem", tone=0.6); s.group(h_, 0.2); s.egg((x, y, z), (r, r, r * 0.84), "caps", tone=0.1).egg((x, y, z - r * 1.1), (r * 1.3, r * 1.3, r), "caps", op=CUT, k=0.1)
    if head == "blossom":                                                                                                            # hair under a hat of straw, a ribbon round it that hangs down behind, and blossoms
        s.egg((0, -1.0, 0.6), (7.3, 6.7, 5.6), "hair").egg((0, 6.8, -2.6), (6.3, 6.0, 5.0), "hair", op=CUT, k=0.6)
        for a, l, w, up in ((-150, 8.0, 2.2, -3.0), (-120, 8.8, 2.1, -2.2), (-92, 9.2, 2.0, -1.6), (-60, 8.6, 1.8, -0.4), (-34, 8.3, 1.7, 0.6), (-10, 8.1, 1.7, 1.0), (14, 8.2, 1.7, 0.9), (38, 8.4, 1.7, 0.4), (62, 8.8, 1.9, -0.6), (92, 9.2, 2.0, -1.8), (120, 8.8, 2.1, -2.4), (150, 8.2, 2.2, -3.0), (180, 8.0, 2.3, -3.4)):
            c, d = math.sin(math.radians(a)), math.cos(math.radians(a)); s.bent((c * 2.0, -1.4 + d * 2.0, 5.0, 1.9), (c * 6.2, -0.6 + d * 5.4, 3.6, w), (c * l, -0.4 + d * (l - 1.2), up, 0.5), "hair", tone=0.25 if a < 0 else -0.05)
        braid = lambda p, n, a: np.where(np.mod(np.hypot(p[:, 0], p[:, 1]) * 0.62 + 40, 2.0) < 0.9, -0.55, 0.2)
        s.part = "hat"; s.group(h_, 1.4); s.disc((0, -1.2, 4.4), 12.0, 0.85, "straw", hang=1.8, pitch=-9 if way != "back" else 9, tone=0.4, tex=braid).egg((0, -1.2, 5.8), (6.5, 6.1, 4.8), "straw", tone=0.5, tex=lambda p, n, a: np.where(np.mod(p[:, 2] * 0.8 + 40, 2.0) < 0.9, -0.45, 0.2)); s.group(h_, 0.3); s.ring((0, -1.1, 5.9), 6.6, 1.15, "ribbon", pitch=-9 if way != "back" else 9, tone=-0.1)
        s.group(h_, 0.4); [s.bent((x * 1.0, -7.4, 5.0, 1.0), (x * 1.8, -10.4 - o.wave(0.1, 0.4), 1.8, 1.0), (x * 2.6 + o.wave(0.2, 0.8), -10.0, -3.2, 0.8), "ribbon", tone=0.7) for x in sides]
        stamp(o, h_((-3.6, 5.6, 6.6)), BLOOM); stamp(o, h_((1.4, 6.8, 5.4)), BUD)
    if head == "fisher":                                                                                                             # hair under a hat of felt that has been inside a pike: a brim that hangs, a dent in the crown, a band of leather, two feathers
        s.egg((0, -1.0, 0.6), (7.3, 6.7, 5.6), "hair").egg((0, 6.8, -2.6), (6.3, 6.0, 5.0), "hair", op=CUT, k=0.6)
        for a, l, w, up in ((-150, 8.0, 2.2, -3.0), (-120, 8.8, 2.1, -2.2), (-92, 9.2, 2.0, -1.6), (-60, 8.6, 1.8, -0.4), (-34, 8.3, 1.7, 0.6), (-10, 8.1, 1.7, 1.0), (14, 8.2, 1.7, 0.9), (38, 8.4, 1.7, 0.4), (62, 8.8, 1.9, -0.6), (92, 9.2, 2.0, -1.8), (120, 8.8, 2.1, -2.4), (150, 8.2, 2.2, -3.0), (180, 8.0, 2.3, -3.4)):
            c, d = math.sin(math.radians(a)), math.cos(math.radians(a)); s.bent((c * 2.0, -1.4 + d * 2.0, 5.0, 1.9), (c * 6.2, -0.6 + d * 5.4, 3.6, w), (c * l, -0.4 + d * (l - 1.2), up, 0.5), "hair", tone=0.25 if a < 0 else -0.05)
        tip = -8 if way != "back" else 8
        s.part = "hat"; s.group(h_, 1.4); s.disc((0, -1.0, 4.4), 10.4, 0.95, "felt", hang=2.0, pitch=tip, tone=-0.6); s.group(h_, 0.8); s.turned((0, -1.2, 4.6), [(0.0, 6.7), (3.4, 6.3), (6.4, 5.7), (8.0, 4.6)], "felt", tone=-0.4); s.egg((0.4, 0.4, 13.9), (1.6, 6.0, 2.3), "felt", op=CUT, k=0.7)
        s.group(h_, 0.3); s.ring((0, -1.1, 6.3), 6.4, 1.05, "boot", pitch=tip, tone=0.4)
        s.group(h_, 0.3); s.bent((5.9, 2.0, 7.0, 0.6), (7.4, 0.8, 11.0, 1.15), (9.8 + o.wave(0.1, 0.5), -0.8, 14.6, 0.4), "scarf", tone=1.0); s.group(h_, 0.2); s.bent((5.2, 2.8, 7.0, 0.55), (5.9, 2.2, 10.4, 0.9), (6.6 + o.wave(0.2, 0.4), 1.4, 13.0, 0.35), "fur", tone=1.0); s.group(h_, 0.2); s.egg((5.6, 3.4, 6.6), (1.2, 1.0, 1.2), "brass", tone=1.0)
    if head == "tricorn":                                                                                                            # hair under a captain's hat: its brim turned up on three sides against the crown and trimmed with gold, a cockade, a white plume that leans back
        s.egg((0, -1.0, 0.6), (7.3, 6.7, 5.6), "hair").egg((0, 6.8, -2.6), (6.3, 6.0, 5.0), "hair", op=CUT, k=0.6)
        for a, l, w, up in ((-150, 8.0, 2.2, -3.0), (-120, 8.8, 2.1, -2.2), (-92, 9.2, 2.0, -1.6), (-60, 8.6, 1.8, -0.4), (-34, 8.3, 1.7, 0.6), (-10, 8.1, 1.7, 1.0), (14, 8.2, 1.7, 0.9), (38, 8.4, 1.7, 0.4), (62, 8.8, 1.9, -0.6), (92, 9.2, 2.0, -1.8), (120, 8.8, 2.1, -2.4), (150, 8.2, 2.2, -3.0), (180, 8.0, 2.3, -3.4)):
            c, d = math.sin(math.radians(a)), math.cos(math.radians(a)); s.bent((c * 2.0, -1.4 + d * 2.0, 5.0, 1.9), (c * 6.2, -0.6 + d * 5.4, 3.6, w), (c * l, -0.4 + d * (l - 1.2), up, 0.5), "hair", tone=0.25 if a < 0 else -0.05)
        s.part = "hat"; s.group(h_, 1.2); s.turned((0, -1.2, 4.2), [(0.0, 7.2), (3.6, 7.0), (6.6, 6.0), (8.4, 3.6)], "navy", tone=-0.6)
        fore, west, east = (0, 9.6, 4.0), (-11.0, -4.4, 7.0), (11.0, -4.4, 7.0); s.group(h_, 0.6)                                       # its three corners, and between each two the brim, turned up and leaning on the crown
        for a, m, b, t in ((west, (-7.4, 5.0, 7.4), fore, -0.1), (east, (7.4, 5.0, 7.4), fore, -0.7), (west, (0, -9.6, 8.4), east, -0.4)): s.bent((a[0] * 0.98, a[1], a[2] - 0.6, 1.2), (*m[:2], m[2] - 1.2, 2.5), (b[0] * 0.98, b[1] - 0.4, b[2] - 0.2, 1.7), "navy", tone=t)
        s.group(h_, 0.2)
        for a, m, b in ((west, (-7.7, 5.4, 10.0), fore), (east, (7.7, 5.4, 10.0), fore), (west, (0, -10.0, 11.2), east)): s.bent((a[0] * 1.02, a[1], a[2] + 0.9, 0.7), (*m, 0.8), (b[0] * 1.02, b[1] + 0.7, b[2] + 1.8, 0.8), "gilt", tone=0.6)
        s.group(h_, 0.4); s.bent((7.2, 0.6, 8.0, 1.1), (11.2 + o.wave(0.1, 0.4), -1.8, 12.4, 2.0), (8.0 + o.wave(0.2, 0.9), -5.6, 17.2, 0.6), "plume", tone=-0.5, tex=rings(3.0, 0.9, 0.35)); s.group(h_, 0.2); s.egg((7.2, 2.8, 7.8), (1.7, 1.3, 1.7), "scarf", tone=0.8); s.group(h_, 0.1); s.egg((7.7, 3.9, 8.0), (0.8, 0.7, 0.8), "gilt", tone=0.9)
    if head == "wreath":                                                                                                             # Agnete's: leaves plaited round, and the eight of the green book in it, set by hand
        s.egg((0, -1.0, 1.2), (7.3, 6.7, 6.3), "hair").egg((0, 6.8, -2.0), (6.5, 6.0, 5.6), "hair", op=CUT, k=0.6)
        for a, l, w, up in ((-150, 8.6, 2.2, -1.0), (-120, 9.4, 2.2, 0.0), (-92, 9.8, 2.1, 1.4), (-64, 9.2, 2.0, 2.0), (-38, 8.8, 1.9, 2.4), (-14, 8.6, 1.9, 2.8), (12, 8.8, 1.9, 2.8), (36, 9.0, 1.9, 2.2), (62, 9.6, 2.1, 1.6), (92, 10.0, 2.1, 1.0), (120, 9.6, 2.2, -0.4), (150, 8.8, 2.2, -1.2), (180, 8.6, 2.3, -1.6)):
            c, d = math.sin(math.radians(a)), math.cos(math.radians(a)); s.bent((c * 2.0, -1.4 + d * 2.0, 7.0, 1.9), (c * 6.4, -0.6 + d * 5.6, 5.4, w), (c * l, -0.4 + d * (l - 1.2), up, 0.5), "hair", tone=0.25 if a < 0 else -0.05)
        s.part = "hat"; s.group(h_, 0.7); s.ring((0, -0.9, 5.2), 7.4, 1.35, "leaf", tone=-0.2, narrow=0.95, pitch=-7, tex=grain(0.9))
        for n in range(16): a = 2 * math.pi * (n + 0.5) / 16; c, d = math.sin(a), math.cos(a); s.group(h_, 0.2); s.egg((c * 8.3, -0.9 + d * 7.9, 5.6 + (1.0 if n % 2 else -0.8) - d * 0.9), (1.4, 0.8, 1.8), "leaf", tone=0.1 if n % 2 else 0.9, yaw=math.degrees(a), roll=34 if n % 2 else -34)
        see = dict(front=(0, 1), back=(0, -1), side=(-1, 0.25), west=(1, 0.25))[way]
        for k, bloom in enumerate(((".ss.", "ssnb", "snbb", ".bb."), (".bb.", "byyn", "byyn", ".nn."), (".ee.", "eyyf", "eyyf", ".ff."), ("kk.k", "kkkd", ".kdd", "..d."), (".ww.", "wyys", "wyys", ".ss."), (".vv.", "vyyu", "vyyu", ".uu."), (".rr.", "rppq", "rppq", ".qq."), (".tt.", "twwt", "twtk", ".tk."))):
            a = 2 * math.pi * (k + 0.5) / 8; c, d = math.sin(a), math.cos(a)
            if c * see[0] + d * see[1] > 0.2: stamp(o, h_((c * 8.8, -0.9 + d * 8.4, 5.9 - d * 0.9)), bloom, 1.2)
    if head == "hood":                                                                                                               # a bud drawn over the head, wool round the face, and out of its top two leaves
        s.egg((0, -0.6, 1.0), (6.7, 6.2, 5.4), "hair").egg((0, 6.8, -2.6), (6.2, 6.0, 5.2), "hair", op=CUT, k=0.6)
        for a, l, up in ((-46, 7.4, 0.8), (-18, 7.5, 1.4), (10, 7.6, 1.6), (36, 7.5, 1.0)): c, d = math.sin(math.radians(a)), math.cos(math.radians(a)); s.bent((c * 2.0, -1.0 + d * 2.0, 5.0, 1.6), (c * 5.4, -0.6 + d * 5.0, 3.6, 1.7), (c * l, -0.4 + d * (l - 0.8), up, 0.5), "hair", tone=0.2 if a < 0 else 0.0)
        s.part = "hat"; s.group(h_, 1.6); s.egg((0, -1.4, 0.6), (9.0, 8.2, 8.6), "leaf", tone=0.3, tex=lambda p, n, a: np.where(np.abs(np.mod(np.degrees(np.arctan2(p[:, 0], p[:, 2] + 9.0)) + 180, 24) - 12) < 1.5, -0.7, 0)).limb((0, -6.0, -4.0, 3.6), (0, -6.0, -7.0, 2.6), "leaf", tone=0.1).egg((0, 8.4, -1.6), (6.0, 7.2, 6.0), "leaf", op=CUT, k=0.5)
        s.group(h_, 0.3); s.ring((0, 5.1, -1.3), 5.8, 1.15, "fur", tone=0.7, pitch=-83, narrow=1.0).box((0, 6.0, -9.4), (9.0, 9.0, 5.0), "fur", op=CUT, k=0.6)
        s.group(h_, 0.4); s.bent((0, -1.0, 8.4, 1.1), (0.4 + o.wave(0, 0.3), -1.2, 11.2, 0.9), (0.2 + o.wave(0, 0.6), -1.4, 13.0, 0.8), "sprig", tone=-0.8)
        for x, long, up, wide in ((1, 7.4, 3.6, 2.5), (-1, 5.0, 2.0, 1.9)): c = Frame(at=(0.2 + o.wave(0, 0.6), -1.4, 12.8), axes=turn(0, 0, x * (58 if x > 0 else 66) + o.wave(0.1, 5.0)), within=h_); s.group(c, 0.3); s.egg((0, 0.2, long * 0.56), (wide, 0.95, long * 0.56), "sprig", tone=0.9 if x > 0 else 0.5, tex=lambda p, n, a: np.where(np.abs(p[:, 0]) < 0.45, -0.9, 0))
    if head in MORE: MORE[head](o, way)
    explorers_face(o)
    if head in ("blossom", "hood", "fisher", "tricorn") or getattr(MORE.get(head), "low", False): o.up = 0                                                                                             # a hat hangs lower than hair: their eyes sit under it, not in its shade
    return o, DRESS


# ---- What they are seen doing ----

WAYS = ("front", "side", "west", "back"); STEPS, BLOWS = 8, 9


def pointing(way, k):
    """Which way what is swung points at a place of a swing, as the game counts them: sixteen, 0 to our right, then as the clock turns. From the side from up behind the head over it and down in front; from before round their right hand's side and before their feet; from behind up the right and over the head."""
    a = dict(side=10 + k, west=-2 - k, front=10 - k, back=2 - k)[way]; return a % 16


def reach(way, a):
    """Where the hand is, seen from their feet, when what is in it points that way, and how near us: round their shoulder, further off over the head than before the feet."""
    c, d = math.cos(a * math.pi / 8), math.sin(a * math.pi / 8)
    if way in ("side", "west"): m = 1 if way == "side" else -1; return (m * 1.4 + c * 9.0, -13.4 + d * (11.0 if d < 0 else 6.4), 1.0 + 3.0 * d if c * m > 0.1 else -6.5)
    if way == "front": return (-2.4 + c * 10.0, -11.0 + d * (8.0 if d < 0 else 7.4), 4.0 + 5.0 * d)
    return (2.4 + c * 9.6, -14.0 + d * (11.5 if d < 0 else 6.0), -4.0 + 3.0 * d)


# A pick swung toward us or away from us goes over the head (chop.py has the pick itself; decision 0193): where the hand is at each of five places, from lifted to struck, and how near us. Dug to a side it goes round the hand as anything swung does: there these are places of a swing.
CHOP = dict(front=((-7.8, -21.5, -3.2), (-8.2, -18.5, 1.5), (-7.0, -13.0, 8.0), (-5.2, -8.4, 10.0), (-4.2, -5.6, 9.0)), back=((5.4, -19.5, 6.0), (6.8, -22.5, 3.0), (6.6, -25.0, -4.0), (5.4, -25.5, -7.0), (4.6, -24.0, -9.0))); CHOPS = 5; SWUNG = (1, 3, 5, 6, 7)


# A pick used on rock close beside them (decision 0201): from over the shoulder forward and down until its tip meets the side of the block, and a little further as it bites; no lower, since it would hit the side before. They lean back from it all the while. At each of five places: where the hand is and
# how near us, how far over they lean, and how much of the stroke is done.
DIG = ((-4.0, -20.0, -6.5, -11.0, 0.0), (-1.2, -22.4, -5.0, -8.0, 0.2), (4.4, -21.4, 1.5, -6.0, 0.6), (7.0, -14.2, 3.0, -5.0, 1.0), (8.0, -13.4, 3.0, -3.0, 1.0))


# And on rock right before them, nearer than an arm is long (decision 0248). For two days they stood back from it, and the owner saw them "pushed back when mining": now their feet stay where they are. They lean back, the pick is lifted over the head and comes down close before the face, the elbow bent, so that again only its
# tip is in the rock. Up and down the screen, with rock beside the hand that digs, that hand is held nearer to the middle.
PECK = ((-6.0, -19.5, -6.5, -13.0, 0.0), (-4.0, -21.8, -5.5, -13.0, 0.2), (1.5, -20.5, 1.0, -12.0, 0.6), (1.0, -12.5, 5.0, -11.0, 1.0), (2.0, -11.8, 5.0, -9.0, 1.0))
PECKS = dict(front=((-4.2, -22.5, -3.2), (-4.6, -19.5, 1.5), (-4.0, -13.5, 8.0), (-3.2, -8.6, 10.0), (-2.6, -5.8, 9.0)), back=((3.0, -20.5, 6.0), (3.8, -23.5, 3.0), (3.8, -25.6, -4.0), (3.2, -26.0, -7.0), (2.8, -24.5, -9.0)))


# A bow: how many of the sixteen ways are to a side of theirs, and how far behind the hand that holds it its string lies, at rest and drawn, in the units poses are told in.
AIMS = 5; STRING, DRAWN = 5.4 / SCALE, 11.0 / SCALE


# A blade swung whichever way one aims (decision 0244; the owner, 30 December 2026: "it doesn't have to show the sword 1:1. This can help hitting at angles that are not main four directions", and, of the first of these: "we are too limited by sword art, making the animation of hitting not as natural with hand and sword placement").
# They still have four sides, but their arm goes round them, level, at the height of their chest, so half of the way it is behind them; and all of them goes with it: drawn back they turn and lean away from where it strikes, gone through they are turned and lean after it. Which way the blade points is told apart from where the arm is
# (it comes after the arm, and at the end goes on past it): swings.py plays with them, and Scene.Swings.cs in the game. So for each side of theirs, and each way round, there is a picture for each of the sixteen ways an arm can point.
HEADS = dict(side=0.0, front=90.0, west=180.0, back=-90.0); CHEST = 9.0


def level(way, deg, out):
    """Where the wrist is, seen from their feet, when the arm points that way (degrees, as seen), and how near us: on a round lying level about them."""
    c, s = math.cos(math.radians(deg)), math.sin(math.radians(deg)); m = dict(side=0.6, west=-0.6).get(way, 0.0); return m + c * out, -CHEST + s * out * (0.62 if s < 0 else 0.40 if way in ("side", "west") else 0.50), s * 8.0


def struck(way, deg, w, side, out=None):
    """Their arm there in a stroke that goes on as the clock turns (1) or against it (-1): w is how far on it is, from -1, drawn back, to 1, gone right through."""
    m, k = (-1 if way == "west" else 1), hand(way); u = (w + 1) / 2; to = lambda x, y, near: ("seen", (x * SCALE, y * SCALE, near * SCALE)); hands = {k: to(*level(way, deg, (9.4 if way in ("front", "back") else 8.6) if out is None else out))}
    if way in ("side", "west"): hands[-k] = to(m * (4.5 - 11.0 * u), -6.2 - 2.2 * u, 5.0 if w < 0 else 3.0); lean = dict(roll=m * (3 + 10 * w) if w > 0 else m * 8 * w)
    else: hands[-k] = to((8.5 if way == "front" else -8.5) * (0.8 + 0.2 * abs(w)), -5.6 - 2.2 * u, 1.5 - 3 * w if way == "front" else -1.0); lean = dict(lean=(8 if way == "front" else -7) * w, roll=-side * 4.0 * w)
    return dict(hands=hands, far=1.35, stance=2.2 + 1.8 * max(0.0, w), nod=(-2 + 6 * u) if way != "back" else 0.0, beat=round(u * 0.5, 2), twist=26.0 * w * side, **lean)


def swung(way, d, side):
    """Their arm pointing that way (of sixteen)."""
    on = side * ((d * 22.5 - HEADS[way] + 180) % 360 - 180); on = on - 360 if on > 150 else on; on = max(-180.0, min(112.5, on)); return struck(way, HEADS[way] + side * on, max(-1.0, min(1.0, round((on + 22) / 90 * 4) / 4)), side)


def raised(way):
    """A stroke that went up beyond them has come to rest: held high before their face, where the hand is seen."""
    side = 1 if way == "west" else -1; return struck(way, HEADS[way] + side * 34.0, 1.0, side, 11.5)


def lunged(way, t, n):
    """A thrust along one of the five of the sixteen ways that are to a side of theirs: drawn back (n 0), half out, or as far as an arm goes, with all of them behind it."""
    return struck(way, HEADS[way] + (t - 2) * 22.5, n - 1.0, 1, (-5.0, 3.0, 10.5)[n])


SMASH = (142.0, 92.0, 40.0, -16.0)                                                                                                                                            # how far up what comes down over the head points at each of its four places


def smashed(way, t, n):
    """Both hands over the head and down on the ground before them, toward their side or half between it and the next (t 0 to 2)."""
    m, k = (-1 if way == "west" else 1), hand(way); a = HEADS[way] + (t - 1) * 45.0; c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); q = math.radians(max(-20.0, min(128.0, SMASH[n]))); w = -1 + 2 * n / 3; to = lambda x, y, near: ("seen", (x * SCALE, y * SCALE, near * SCALE))
    out, high = 7.5 * math.cos(q), 12.5 + 10.5 * math.sin(q) - 4.0 * max(0.0, min(1.0, (50 - SMASH[n]) / 60)); x, y, near = round(out * c + dict(front=-1.5, back=1.5).get(way, 0.0)), round(out * s - high - 1.5), 6.0 if SMASH[n] < 100 and way != "back" else -6.0
    return dict(struck(way, a, round(w * 4) / 4, 1), hands={k: to(x, y, near), -k: to(x * 0.8 + dict(side=-2.0, west=2.0).get(way, 0.0), y + 1.5, near - 1)}, twist=0.0)


def hand(way): """The hand that uses: their right one from before and behind; from the side the one away from us, which is before them as they are seen and never crosses their face."""; return 1 if way == "side" else -1


def bow_hand(way): """And the hand that holds a bow: from behind it is their left one, whose arm goes up beyond their head, so that their right one draws the string at their right ear (the owner, 31 December 2026, of both arms at one side of them: "Looks like two right hands")."""; return 1 if way == "back" else hand(way)


def poses(way):
    """Everything they do, seen from one side: (name, what they do)."""
    m, k = (-1 if way == "west" else 1), hand(way); side = way in ("side", "west"); out = [("Stand", {}), ("Shut", dict(eyes="shut"))]; to = lambda x, y, near: ("seen", (x * SCALE, y * SCALE, near * SCALE))
    out += [("Walk%d" % n, dict(step=1 - n / STEPS, beat=n / STEPS)) for n in range(STEPS)]
    for n in range(BLOWS):                                                                                                   # drawn back, thrown forward, and the weight goes with it
        u = n / (BLOWS - 1); x, y, near = reach(way, pointing(way, n)); swing = -1 + 2 * u; other = dict(hands={}) if not side else dict(hands={-k: to(m * (3.0 - 9.0 * u), -7.4 - 1.4 * u, 6.0)})
        other["hands"][k] = to(x, y, near); lean = dict(roll=m * 6.0 * swing) if side else dict(lean=(5.0 if way == "front" else -5.0) * swing, roll=3.0 * swing * (1 if way == "front" else -1))
        out.append(("Blow%d" % n, dict(other, far=1.45, stance=1.9, nod=(-3.0 + 6.0 * u) if way != "back" else 0, beat=u * 0.5, **lean)))
    for n in range(CHOPS):
        if side: out.append(("Chop%d" % n, dict(out)["Blow%d" % SWUNG[n]])); continue
        u = n / (CHOPS - 1); swing = -1 + 2 * u; out.append(("Chop%d" % n, dict(hands={k: to(*CHOP[way][n])}, far=1.45, stance=1.9, nod=(-4.0 + 9.0 * u) if way != "back" else 0, beat=u * 0.5, lean=(7.0 if way == "front" else -6.0) * swing)))
    for n, (x, y, near, roll, u) in enumerate(DIG):
        if side: out.append(("Dig%d" % n, dict(hands={k: to(m * x, y, near), -k: to(m * (3.0 - 9.0 * u), -7.4 - 1.4 * u, 6.0)}, far=1.45, stance=1.9, nod=-3.0 + 6.0 * u, beat=u * 0.5, roll=m * roll)))
        else: out.append(("Dig%d" % n, dict(out)["Chop%d" % n]))
    for n in range(CHOPS):
        u = n / (CHOPS - 1); swing = -1 + 2 * u
        if side: x, y, near, roll, u = PECK[n]; out.append(("Peck%d" % n, dict(hands={k: to(m * x, y, near), -k: to(m * (1.0 - 6.0 * u), -7.4 - 1.4 * u, 6.0)}, far=1.45, stance=1.9, nod=-3.0 + 6.0 * u, beat=u * 0.5, roll=m * roll)))
        else: out.append(("Peck%d" % n, dict(hands={k: to(*PECKS[way][n])}, far=1.45, stance=1.9, nod=(-4.0 + 9.0 * u) if way != "back" else 0, beat=u * 0.5, lean=(7.0 if way == "front" else -6.0) * swing)))
    x, y, near = dict(side=(11.0, -12.0, 2.0), west=(-11.0, -12.0, 2.0), front=(-6.0, -6.0, 9.0), back=(7.0, -18.0, -8.0))[way]; out.append(("Out", dict(hands={k: to(x, y, near)}, far=1.2, roll=m * 1.5 if side else 0.0)))
    x2, y2, near2 = dict(side=(1.0, -12.0, 7.0), west=(-1.0, -12.0, 7.0), front=(3.4, -11.6, 8.0), back=(-3.0, -16.0, -6.0))[way]; out.append(("Draw", dict(hands={-k: to(x2, y2, near2), k: to(*dict(side=(11.4, -13.0, 1.0), west=(-11.4, -13.0, 1.0), front=(-4.0, -6.4, 9.0), back=(6.0, -18.6, -8.0))[way])}, far=1.35, roll=m * -2.0 if side else 0.0, stance=1.4)))
    # Shooting with a bow, any of the sixteen ways the game counts: five to a side (AIMS), from two before its own to two after it as the clock turns. The hand before them holds the bow, the other is at its string: as an arrow is laid on it (Nock), and drawn as far as it goes (Aim). Both lie on the line the arrow flies along, so that bow, arrow and hands are one thing (ToolArt.cs has the bow itself, in the same measure).
    for what in ("Nock", "Aim"):
        for t in range(AIMS):
            a = dict(side=0, front=4, west=8, back=12)[way] + (t - AIMS // 2); c, d = math.cos(a * math.pi / 8), math.sin(a * math.pi / 8)
            (cx, cy), far, near, own = dict(side=((1.0, -11.6), 12.6, 1.0, 7.0), west=((-1.0, -11.6), 12.6, 1.0, 7.0), front=((-0.6, -9.8), 11.4, 10.0, 8.0), back=((8.2, -13.6), 12.4, -9.0, -3.0))[way]
            gx, gy = cx + c * far, cy + d * far; back = STRING if what == "Nock" else DRAWN; bow = bow_hand(way)
            out.append(("%s%d" % (what, t), dict(hands={bow: to(gx, gy, near), -bow: to(gx - c * back, gy - d * back, own if what == "Aim" or way != "back" else -5.0)}, far=1.45, stance=1.4, **(dict(roll=m * (-2.0 if what == "Aim" else 1.0)) if side else dict(lean=0.0)))))
    # A torch is held close (the owner, 28 December 2026, of an arm stretched out with it: "it puts the arm far out of the tile and often messes up in front of and behind walls"): the hand before the shoulder, the flame beside the head.
    x, y, near = dict(side=(8.8, -11.5, 0.0), west=(-8.8, -11.5, 0.0), front=(-8.4, -10.5, 4.0), back=(8.4, -11.5, 0.0))[way]; bear = {k: to(x, y, near)}; out.append(("Bear", dict(hands=bear, far=1.2)))
    out.append(("Cheer", dict(hands={-1: ("up", (-1.0, 1.0, 3.4)), 1: ("up", (1.0, 1.0, 3.4))}, far=1.4, mouth="open", eyes="smile", lift=0.8, nod=-5)))
    out += [("Sit", dict(sit=True)), ("SitShut", dict(sit=True, eyes="shut")), ("SitHold", dict(sit=True, holds={k: "mug"}, hands={k: "table"})), ("SitDrink", dict(sit=True, holds={k: "mug"}, hands={k: "mouth"}, eyes="shut", nod=-4))]
    out += [("Cut%d" % d, swung(way, d, 1)) for d in range(16)] + [("Back%d" % d, swung(way, d, -1)) for d in range(16)] + [("Raised", raised(way)), ("Stepped", struck(way, HEADS[way] + 62.0, 1.0, 1)), ("SteppedBack", struck(way, HEADS[way] - 62.0, 1.0, -1))] + [("Lunge%d" % (5 * n + t), lunged(way, t, n)) for n in range(3) for t in range(5)] + [("Smash%d" % (4 * t + n), smashed(way, t, n)) for t in range(3) for n in range(4)]
    # What is drunk or eaten goes to the mouth, and what is bound on is wound round the one arm by the other hand, before them (decision 0286): so the thing itself is seen in use, and no empty arm is swung.
    if side: wound = [{k: to(m * x, y, 2.0), -k: to(m * u, v, 6.0)} for x, y, u, v in ((7.0, -8.6, 5.4, -10.6), (7.4, -8.4, 7.8, -6.6))]
    elif way == "front": wound = [{-1: to(-1.6, -7.2, 8.0), 1: to(u, v, near)} for u, v, near in ((1.6, -9.2, 8.6), (2.2, -5.6, 9.0))]
    else: wound = [{-1: to(-3.2, -10.0, -6.0), 1: to(3.2, v, -6.0)} for v in (-10.6, -9.0)]
    out += [("Sip", dict(hands={k: "mouth"}, eyes="shut", nod=-5))] + [("Bind%d" % n, dict(hands=hands, far=1.2, nod=5)) for n, hands in enumerate(wound)]
    return out


if __name__ == "__main__":
    out, times = sys.argv[1], int(sys.argv[2]) if len(sys.argv) > 2 else 4; every = []
    for head, body, legs in (("bare", "coat", "boots"), ("blossom", "robe", "sandals"), ("hood", "tunic", "leggings"), ("crown", "tunic", "boots")):
        for way, kw in (("front", {}), ("side", {}), ("west", {}), ("back", {}), ("front", dict(step=0.12, beat=0.12)), ("side", dict(step=0.0)), ("side", dict(step=0.3, beat=0.3)), ("front", dict(hands={-1: "up", 1: "up"}, mouth="open", eyes="smile"))): o, d = explorer(way, Pose(**kw), head, body, legs); every.append(o.draw(d))
    L.show(every, out, times, across=8)
