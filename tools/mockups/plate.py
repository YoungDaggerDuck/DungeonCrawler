# Armour of plain metal, the baseline of all armour (the owner, 29 December 2026: "why the animal heads hahah.. it's fucking great for unique armors and boss drops etc. ... but metal should just be the basic baseline of armor progression! And then I want it to be more visually clear! Cover the character better, incl
# arms and legs etc."): copper, bronze, iron, steel, each from head to foot.
#
#   python3 -W ignore tools/mockups/plate.py out.png floor=room.png [times=7]
#
# A plate is a stuff of its own ("copper#chest"), so that it never runs into the one beside it, and is looked at harder than cloth is (`hard`): it is lighter along its upper edge, darker along its foot, and between two plates what is under them is seen, dark.

import hashlib
import inspect
import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
import explorer as E  # noqa: E402
import little_folk as L  # noqa: E402
import metalgear as G  # noqa: E402
import sculpt as S  # noqa: E402
from explorer import CUT, KEEP, Frame, folds, ramp, rings  # noqa: E402

SIDES = (-1, 1)
SOFT = S.seen
E.DRESS.update(steel=ramp("1a243c 2c3f60 48668c 7192b6 a0c0da d2e6f2 ffffff"), iron=ramp("22222e 3a3b4a 565969 777b8c 9b9fae c2c6d0 eceef2"), teal=ramp("12303c 1c4a54 286a6c 3a8f88 5cb4a2 94d8c0 d4f6e4"), wine=ramp("2c1230 4a1c40 702a50 983c5c c05a6c e08a88 f8c4b4"), pine=ramp("16282a 22403a 34604c 508464 78ab82 aed0a4 e2f0cc"), azure=ramp("202c62 2a4088 3658b0 5480d8 82acf0 b8d6fc eaf6ff"), under=ramp("2a2638 342e44 42384e 54465a 6e5c6c 8c7884 b4a0a4"), slit=ramp("1c1a2a 24233a 2e2e48 3a3a58 484868 58587a 6c6c8c"))


def hard(s, dress, fine=4, base=0.75, sunny=3.1, sky=1.55, close=1.35, edge=0.95, places=None, canvas=None, unseen=(), whole=None):
    """
    As sculpt._seen, but a plate (a stuff with a # in its name, and after it the plate's own; what comes after a / says which layer a part of it is of) keeps to itself: no light runs from it into the next, it has an edge of light where it begins and one of shade where it ends, and none of light where something nearer us hangs over it. What
    is beside it is told from the whole of somebody, though only a layer of them is drawn (unseen), so that it looks the same in the game, put together, as it does here.
    """
    W, H, FOOT, MID = canvas or (S.W, S.H, S.FOOT, S.W // 2); R = np.array(s.rounds, np.float32).reshape(-1); n = len(s.rounds); names = sorted({w[0] for w in s.what}); plates = ["#" + k.split("#")[1].split("/")[0] if "#" in k else k for k in names]; ids = sorted(set(plates)); same_as = np.array([ids.index(k) for k in plates] + [-1]); metal = np.array(["#" in k for k in names] + [False])
    stuff_of = np.array([names.index(w[0]) for w in s.what] or [0]); cell = lambda a: a.reshape(H, fine, W, fine).transpose(0, 2, 1, 3).reshape(H, W, fine * fine); up = lambda a, dy, dx, fill: np.pad(a, 1, constant_values=fill)[1 + dy:1 + dy + H, 1 + dx:1 + dx + W]
    def looked(hidden):
        out = np.zeros(W * H * fine * fine * 11, np.float32); S.C.hide(np.array(list(hidden) or [0], np.int32), len(hidden)); S.C.look(R, n, W, H, fine, MID, FOOT, S.DEEP, S.SUN.astype(np.float32), out); q = out.reshape(H * fine, W * fine, 11); hit = q[..., 0] > 0; who = q[..., 1].astype(int); p = q[..., 2:5].astype(float)
        of = np.where(hit, stuff_of[np.clip(who, 0, len(stuff_of) - 1)], -1); depth = np.where(hit, p[..., 1] + p[..., 2] * S.DEEP, -99.0); O, D = cell(of), cell(depth); count = np.stack([(O == k).sum(-1) for k in range(len(names))], -1); on = count.sum(-1) >= fine * fine * 0.5; best = np.where(on, count.argmax(-1), -1)
        same = O == best[..., None]; many = np.maximum(1, same.sum(-1)); far = (D * same).sum(-1) / many; far[~on] = -99; return q, hit, who, p, on, best, same, many, far
    q, hit, who, p, on, best, same, many, far = looked(unseen); N = q[..., 5:8].astype(float); open_, sun, along = q[..., 8], q[..., 9], q[..., 10]
    light = base + sunny * np.maximum(0, N @ S.SUN) * sun + sky * (0.5 + 0.5 * N[..., 2]) * (0.35 + 0.65 * open_) + 0.6 * np.maximum(0, N[..., 1]) - close * (1 - open_) * np.clip(0.4 + p[..., 2] / 16, 0.4, 1); close_to = np.zeros(hit.shape)
    for i, (stuff, tone, tex, frame) in enumerate(s.what):
        m = hit & (who == i)
        if not m.any(): continue
        if stuff.startswith("face"): light[m] = np.maximum(2.9, 4.15 + (light[m] - 3.6) * 0.62)
        light[m] += tone
        if tex: close_to[m] += tex(frame.back(p[m]), frame.back(p[m] + N[m]) - frame.back(p[m]), along[m])
    tone, own = ((cell(a) * same).sum(-1) / many for a in (light, close_to)); plate = metal[best] & on
    total, weight = tone * 3, np.full(tone.shape, 3.0)
    for dy, dx, k in ((1, 0, 1.0), (-1, 0, 1.0), (0, 1, 1.0), (0, -1, 1.0), (1, 1, 0.5), (1, -1, 0.5), (-1, 1, 0.5), (-1, -1, 0.5)): ok = k * ((up(best, dy, dx, -1) == best) & (np.abs(up(far, dy, dx, -99) - far) < 1.6)); total += ok * up(tone, dy, dx, 0.0); weight += ok
    tone = np.where(plate, np.maximum(2.1, 3.1 + (total / weight - 3.4) * 1.2), total / weight) + own; there = on if whole is None else on | whole
    for dy, dx, k in ((1, 0, 1.0), (0, 1, 1.0), (0, -1, 0.35)): tone -= edge * k * (on & ~plate & ~up(there, dy, dx, False))
    for dy, dx in ((1, 0), (0, 1), (0, -1), (-1, 0)): tone -= 0.6 * (on & ~plate & up(on, dy, dx, False) & (up(far, dy, dx, -99) - far > 2.0))
    def rims(on_, best_, far_):
        id_ = same_as[best_]; other = lambda dy, dx: up(id_, dy, dx, -1) != id_; nearer = lambda dy, dx: up(on_, dy, dx, False) & (up(far_, dy, dx, -99) > far_ + 0.6)
        return 0.95 * (other(-1, 0) & ~nearer(-1, 0)) - 0.8 * (other(-1, 0) & nearer(-1, 0)) - 1.05 * other(1, 0) + 0.35 * (other(0, -1) & ~nearer(0, -1)) - 0.75 * other(0, 1)
    rim = rims(on, best, far)
    if len(unseen): _, _, _, _, on_, best_, _, _, far_ = looked(()); rim = np.where(same_as[best_] == same_as[best], rims(on_, best_, far_), rim)
    idx = np.clip(np.round(tone + rim * plate), 0, 6).astype(int)
    for _ in range(2):                                                                                                               # no pixel alone in its tone, but on a plate
        for y in range(1, H - 1):
            for x in range(1, W - 1):
                if not on[y, x] or plate[y, x]: continue
                near = [(idx[y + a, x + b]) for a, b in ((-1, 0), (1, 0), (0, -1), (0, 1)) if on[y + a, x + b] and best[y + a, x + b] == best[y, x]]
                if len(near) >= 3 and idx[y, x] not in near: idx[y, x] = max(set(near), key=near.count)
    return {(y - FOOT, x - MID): tuple(int(c) for c in dress[names[best[y, x]]][idx[y, x]]) for y, x in np.argwhere(on)}, far


ME = hashlib.sha1((inspect.getsource(hard) + open(S.SRC).read() + repr((S.DEEP, S.SUN.tolist()))).encode()).digest()


def seen(s, dress, *a, places=None, canvas=None, unseen=(), whole=None, **k):
    """What the game shows of somebody: harder if they wear plates."""
    dress = {**dress, **{q[0]: dress[q[0].split("#")[0]] for q in s.what if "#" in q[0]}}
    if not any("#" in q[0] for q in s.what): return SOFT(s, dress, *a, places=places, canvas=canvas, unseen=unseen, whole=whole, **k)
    if not S.SHELF: return hard(s, dress, *a, canvas=canvas, unseen=unseen, whole=whole, **k)
    sign = hashlib.sha1(b"|".join((ME, S._told(s.rounds), S._told([list(q) for q in s.what]), S._told({q[0]: dress[q[0]] for q in s.what}), S._told((a, sorted(k.items()))), S._told(canvas), S._told(list(unseen)), S._told(whole)))).hexdigest(); path = os.path.join(S.SHELF, sign[:2], sign[2:] + ".npz")
    if os.path.exists(path): z = np.load(path); return {(int(r), int(c)): tuple(int(v) for v in q) for (r, c), q in zip(z["on"], z["tones"])}, z["far"].astype(float)
    im, far = hard(s, dress, *a, canvas=canvas, unseen=unseen, whole=whole, **k); os.makedirs(os.path.dirname(path), exist_ok=True); part = "%s.%d.npz" % (path[:-4], os.getpid()); np.savez_compressed(part, on=np.array(list(im) or np.zeros((0, 2)), np.int16), tones=np.array(list(im.values()) or np.zeros((0, 3)), np.uint8), far=far.astype(np.float32)); os.replace(part, path); return im, far


S.seen = L.seen = seen


# ---- what every one of them has -----------------------------------------------------------------------------------------------------------------------------------------

def arms(o, m, sleeve, thick=2.7):
    """An arm: cloth or mail to the elbow, and from there a gauntlet, one piece with the hand."""
    s, b = o.s, o.body
    for x in SIDES: o.sleeve(x, (x * 4.0, -0.4, 14.0, thick), (x * 8.2, 0.2, 10.8, thick), (x * 8.0, 3.4, 7.4, thick - 0.5), sleeve, True, tone=0.2)
    for x in SIDES: w = o.wrist(x); s.group(b, 0.9); s.at(w).limb((x * 8.2, 2.2, 8.7, 2.5), (x * 7.9, 3.8, 6.6, 2.2), m + "#arm%d" % x, tone=0.5).egg((x * 7.5, 4.9, 5.0), (2.3, 2.2, 2.1), m + "hand#arm%d" % x, tone=0.1)


def legs(o, m, cloth):
    """A leg: cloth above, and from the knee down metal, one piece with the shoe."""
    s, b = o.s, o.body; s.group(b, 1.2)
    for k in SIDES: f = o.foot(k); s.at(f).limb((*f.back(o.body((k * 2.9, -0.2, 7.2))), 2.8), (k * 3.2, 0.2, 3.6, 2.4), cloth, tone=0.2)
    for k in SIDES: s.group(o.foot(k), 0.8); s.limb((k * 3.3, 1.4, 5.4, 2.4), (k * 3.3, 1.2, 3.0, 2.3), m + "#leg%d" % k, tone=1.9).egg((k * 3.4, 1.9, 1.5), (2.9, 3.9, 2.1), m + "#leg%d/shoe" % k, tone=1.1)


def trunk(o, cloth): o.s.group(o.body, 2.0); o.s.turned((0, 0, 0), [(4.6, 6.4), (6.2, 6.2), (10.0, 5.4), (14.0, 4.8), (16.2, 3.0)], cloth, tone=0.0)


def chest(o, m, low=8.6, tone=1.5, r=6.0, keel=True):
    """A breastplate and a back plate, with a keel down the middle, and at the neck the cloth under it."""
    s, b = o.s, o.body; s.group(b, 0.6); s.turned((0, 0, 0), [(low, r - 0.6), (low + 1.6, r), (12.8, r), (14.8, r - 1.1), (15.8, r - 2.6)], m + "#chest", tone=tone)
    if keel: s.group(b, 0.2); s.limb((0, 5.4, 13.4, 0.9), (0, 5.9, low + 0.8, 0.8), m + "#keel", tone=1.6)


CLOAKED = [False]                                                                                                                    # under a cloak nothing is seen of a neck


def collar(o, of, tone=0.4):
    if CLOAKED[0]: return
    o.s.part = "neck"; o.s.group(o.body, 0.4); o.s.ring((0, 0.7, 15.8), 4.9, 1.7, of, tone=tone, narrow=0.95); o.s.part = "body"


def belt(o, of="strap", buckle=None, z=7.6):
    s, b = o.s, o.body; s.group(b, 0.3); s.ring((0, 0.1, z), 5.9, 0.95, of, tone=-0.4, narrow=0.95)
    if buckle: s.group(b, 0.2); s.box((0, 6.1, z + 0.1), (1.5, 0.8, 1.2), buckle, soft=0.3, tone=1.0)


def shoulders(o, m, r=(3.7, 4.0, 2.7), x=7.0, z=13.6, second=False):
    s, b = o.s, o.body
    for k in SIDES:
        if second: s.group(b, 0.2); s.egg((k * (x + 0.9), 0.3, z - 2.2), (r[0] * 0.92, r[1] * 0.94, r[2] * 0.8), m + "#low", tone=0.0, roll=k * 34)
        s.group(b, 0.2); s.egg((k * x, 0.2, z), r, m + "#shoulder", tone=0.6, roll=k * 26)


def kilt(o, of): o.s.group(o.body, 1.0); o.s.turned((0, 0, 0), [(3.4, 6.7), (5.2, 6.3), (8.0, 5.4)], of, tone=0.3)


def strips(o, m, z=(7.2, 4.2), r=1.35):
    """Strips that hang from the belt, the cloth seen between them."""
    s, b = o.s, o.body
    for n in range(6): a = 2 * math.pi * (n + 0.5) / 6; c, d = math.sin(a), math.cos(a); s.group(b, 0.2); s.limb((c * 5.8, d * 5.4, z[0], r), (c * 6.8, d * 6.3, z[1], r), m + "#strip", tone=0.6)


def skirt(o, m, low=4.4, wide=6.9, tone=0.4):
    """A skirt of plates from the belt to over the knees, open before."""
    s, b = o.s, o.body; s.group(b, 0.6); s.turned((0, 0, 0), [(low, wide), (low + 1.6, wide - 0.4), (8.0, 5.6)], m + "#skirt", tone=tone, tex=lambda p, n, a: np.where(np.mod(np.arctan2(p[:, 0], p[:, 1]) * 2.6 + 40.5, 1.0) < 0.2, -1.0, 0.0)); s.box((0, 7.0, low), (1.1, 4.0, 2.4), m + "#skirt", op=CUT, k=0.2)


# ---- helmets ------------------------------------------------------------------------------------------------------------------------------------------------------------

def low(f): f.low = True; return f
def masked(f): f.mask = True; return f                                                                                              # something before the face
def closed(f): f.closed = True; return f                                                                                            # nothing of a face is seen


def dome(o, m, z=3.4, r=(7.9, 7.6, 7.0), brow=2.0, tone=0.2):
    s, h = o.s, o.head; s.group(h, 0.8); s.egg((0, -1.0, z), r, m + "#dome", tone=tone).box((0, -1.0, brow - 6.0), (12, 12, 6.0), m + "#dome", op=CUT, soft=0.4, k=0.4)


def rim(o, m, z=2.3, r=7.9, thick=1.1, tone=0.5, pitch=-6, narrow=0.96): o.s.group(o.head, 0.2); o.s.ring((0, -1.0, z), r, thick, m + "#rim", tone=tone, narrow=narrow, pitch=pitch)


def cheeks(o, m, down=-4.0, broad=1.7, tone=0.2):
    s, h = o.s, o.head
    for x in SIDES: s.group(h, 0.5); s.bent((x * 6.9, 0.4, 2.6, broad), (x * 7.2, 2.2, -1.2, broad + 0.1), (x * 5.8, 4.6, down, broad * 0.6), m + "#cheek", tone=tone)


@low
def helm_copper(o, way):
    """A round cap beaten out of one sheet, a rim about it, a knob on top."""
    s, h = o.s, o.head; G.under(o); s.part = "hat"; dome(o, "copper"); rim(o, "copper", thick=1.25); s.group(h, 0.2); s.egg((0, -1.2, 10.8), (1.7, 1.7, 1.3), "copper#knob", tone=1.0)


@low
def helm_bronze(o, way):
    """Down over the cheeks, a ridge from front to back, a short brush in it."""
    s, h = o.s, o.head; G.under(o); s.part = "hat"; dome(o, "bronze"); cheeks(o, "bronze"); rim(o, "bronze", thick=1.0); s.group(h, 0.3); s.bent((0, 6.4, 7.6, 1.2), (0, 0.0, 13.2, 1.7), (0, -8.6, 6.4, 1.1), "crest", tone=0.5)


@masked
@low
def helm_iron(o, way):
    """A bar down over the nose, a hood of mail under it to the shoulders."""
    s, h = o.s, o.head; knit = lambda p, n, a: np.where((np.floor(p[:, 0] / 1.3 + 40) + np.floor(p[:, 2] / 1.1 + 40)) % 2 == 0, -0.6, 0.3)
    s.part = "hat"; s.group(h, 1.0); s.egg((0, -1.0, -1.0), (8.5, 7.4, 7.4), "mail", tone=-0.4, tex=knit).egg((0, 7.4, -1.8), (5.7, 6.0, 4.6), "mail", op=CUT, k=0.6)
    dome(o, "iron"); rim(o, "iron", thick=1.2); s.group(h, 0.2); s.bent((0, 6.6, 3.6, 1.1), (0, 8.2, 0.6, 1.1), (0, 8.4, -2.2, 0.9), "iron#nose", tone=0.8); s.group(h, 0.2); s.bent((0, 6.2, 5.0, 0.8), (0, 0.0, 10.9, 1.1), (0, -8.0, 5.0, 0.8), "iron#ridge", tone=0.8)


@closed
@low
def helm_steel(o, way):
    """Closed: a slit for the eyes, a pointed visor with holes to breathe through, a plume."""
    s, h = o.s, o.head; s.part = "hat"; darkness(o); s.group(h, 1.0)
    s.egg((0, -0.8, 2.6), (7.9, 7.5, 7.6), "steel#dome", tone=0.0)
    if way != "back":
        s.box((0, 8.0, -2.4), (12, 8.6, 4.0), "steel#dome", op=CUT, k=0.3)
        holes = lambda p, n, a: np.where((np.abs(p[:, 0]) > 1.4) & (np.mod(p[:, 0] + 40.4, 2.2) < 0.9) & (p[:, 2] < -4.4), -2.2, 0.0)
        s.group(h, 0.4); s.egg((0, 1.5, -5.0), (7.7, 7.6, 4.2), "steel#visor", tone=-0.2, tex=holes).egg((0, 7.4, -4.8), (3.2, 2.6, 3.0), "steel#visor", tone=0.4, k=1.8, tex=holes); s.group(h, 0.1); s.limb((0, 9.4, -2.9, 0.7), (0, 9.2, -7.4, 0.6), "steel#edge", tone=1.6)
        for x in SIDES: s.group(h, 0.2); s.bent((x * 7.3, 0.4, 2.0, 1.2), (x * 7.6, 0.8, -1.4, 1.3), (x * 7.2, 1.4, -5.0, 1.2), "steel#hinge", tone=0.2)
    s.group(h, 0.3); s.ring((0, -0.6, 2.4), 7.8, 1.05, "steel#brow", tone=0.7, narrow=0.95, pitch=-6)
    if not HELM_PLUME[0]: return
    m = 1 if way in ("front", "back") else 0; s.group(h, 0.3); s.bent((0, -1.0, 9.6, 1.4), (m * 2.4, -4.6, 15.0, 2.3), (m * 5.6 + o.wave(0.1, 0.8), -10.4, 9.6, 1.0), "azure", tone=0.6)


# ---- others to choose from ----

def darkness(o):
    """The dark inside a closed helmet, over all of the face, cheeks and nose too."""
    o.s.group(o.head, 0.1); o.s.egg((0, 0.2, -0.2), (7.5, 7.5, 6.6), "slit", tone=-2.2); [o.s.egg((x * 3.35, 3.4, -2.6), (2.8, 2.8, 2.8), "slit", tone=-2.2) for x in SIDES]


@low
def helm_copper_b(o, way):
    """A broad brim all round, for what falls from the roof of a cave."""
    s, h = o.s, o.head; G.under(o); s.part = "hat"; s.group(h, 0.3); s.disc((0, -1.0, 3.0), 10.4, 0.9, "copper#brim", hang=2.0, pitch=-7 if way != "back" else 7, tone=0.3); s.group(h, 0.4); s.egg((0, -1.2, 4.6), (6.5, 6.1, 5.4), "copper#dome", tone=0.3)
    s.group(h, 0.2); s.bent((0, 4.6, 6.4, 0.9), (0, -0.8, 10.6, 1.2), (0, -6.6, 6.4, 0.9), "copper#ridge", tone=1.0)


@low
def helm_copper_c(o, way):
    """A comb over the top, flaps over the ears."""
    s, h = o.s, o.head; G.under(o); s.part = "hat"; dome(o, "copper"); cheeks(o, "copper", down=-3.0, broad=1.9); rim(o, "copper", thick=1.0); s.group(h, 0.2); s.bent((0, 6.4, 6.6, 1.0), (0, 0.0, 12.8, 1.5), (0, -8.4, 5.6, 1.0), "copper#comb", tone=1.0)


@closed
@low
def helm_bronze_b(o, way):
    """All of one piece: the eyes and a slit down over the mouth are open, no more."""
    s, h = o.s, o.head; s.part = "hat"; darkness(o); s.group(h, 0.8); s.egg((0, -0.8, 0.6), (8.0, 7.7, 9.4), "bronze#dome", tone=0.1)
    if way != "back": s.box((0, 8.6, -1.3), (5.6, 4.6, 1.0), "bronze#dome", op=CUT, k=0.2).box((0, 8.6, -6.8), (0.9, 4.6, 5.0), "bronze#dome", op=CUT, k=0.1)
    s.group(h, 0.2); s.bent((0, 6.4, 7.6, 1.2), (0, 0.0, 13.6, 1.8), (0, -9.2, 5.4, 1.2), "crest", tone=0.5)
    if way != "back": s.group(h, 0.2); s.bent((-6.4, 5.0, 1.0, 0.8), (0, 8.0, 1.8, 0.9), (6.4, 5.0, 1.0, 0.8), "bronze#brow", tone=1.2); s.group(h, 0.1); s.limb((0, 8.0, 1.4, 0.95), (0, 8.4, -3.2, 0.9), "bronze#nose", tone=1.0)


def horns(o, m, out, up, thick, from_=6.2, back=-0.6):
    """A horn to each side, out and then up. From a side the nearer one would be seen from its tip and look like an ear, so there it stands up straighter."""
    s, h = o.s, o.head; near = max(SIDES, key=lambda x: h((x * 8.0, 0, 5.0))[1]) if o.way in ("side", "west") else 0
    for x in SIDES:
        s.group(h, 0.3); a = (x * 6.4, back, from_, thick)
        if x == near: s.bent(a, (x * 8.8, back - 2.2, from_ + 3.0, thick * 0.9), (x * 8.2, back - 3.6, up + 1.2, 0.6), "horn", tone=1.1)
        else: s.bent(a, (x * (out - 0.4), back + 0.3, from_ + (up - from_) * 0.22, thick * 0.84), (x * out, back + 0.9, up, 0.5), "horn", tone=0.9)
        s.group(h, 0.1); s.egg((x * 6.9, back + 0.2, from_ - 0.2), (1.5, thick + 0.1, thick + 0.1), m + "#boss", tone=0.8)


@low
def helm_bronze_c(o, way):
    """Two horns."""
    s, h = o.s, o.head; G.under(o); s.part = "hat"; dome(o, "bronze"); rim(o, "bronze", thick=1.3); s.group(h, 0.2); s.bent((0, 6.4, 5.4, 0.8), (0, 0.0, 11.0, 1.1), (0, -8.2, 5.2, 0.8), "bronze#ridge", tone=1.0)
    horns(o, "bronze", out=10.0, up=12.4, thick=2.2)


@closed
@low
def helm_iron_b(o, way):
    """A pot over the whole head, flat on top, a slit across and a bar down it."""
    s, h = o.s, o.head; s.part = "hat"; darkness(o); s.group(h, 0.4); s.turned((0, -0.4, 0), [(-8.0, 7.2), (-6.0, 7.7), (2.0, 8.0), (6.6, 7.6), (7.6, 6.6)], "iron#pot", tone=0.7, deep=0.96)
    if way != "back":
        s.box((0, 8.0, -0.6), (6.2, 6.6, 1.35), "iron#pot", op=CUT, k=0.2); s.group(h, 0.1); s.limb((0, 7.4, 6.4, 0.9), (0, 7.8, -7.0, 0.9), "iron#bar", tone=1.2)
        for x in SIDES:
            for z in (-3.6, -5.6): o.marks.append(("at", h((x * 3.4, 7.8, z)), None, None, "#2e2e40", None, None))
    s.group(h, 0.2); s.ring((0, -0.4, 6.8), 7.0, 0.8, "iron#top", tone=1.0, narrow=0.96)


@masked
@low
def helm_iron_c(o, way):
    """Rings round the eyes, a bar between them, horns."""
    helm_iron(o, way); horns(o, "iron", out=12.6, up=11.4, thick=2.3, from_=5.4)


@low
def helm_steel_b(o, way):
    """The visor thrown up, the face seen."""
    s, h = o.s, o.head; G.under(o); s.part = "hat"; dome(o, "steel", tone=0.0); cheeks(o, "steel", down=-5.0, broad=2.0); slits = lambda p, n, a: np.where(np.mod(p[:, 0] + 40.9, 2.6) < 0.8, -2.2, 0.0)
    if way != "back": s.group(h, 0.3); s.egg((0, 4.6, 7.4), (7.2, 4.2, 2.6), "steel#visor", tone=0.6, pitch=-30, tex=slits)
    rim(o, "steel", thick=1.0); m = 1 if way in ("front", "back") else 0; s.group(h, 0.3); s.bent((0, -1.4, 9.8, 1.4), (m * 2.4, -5.0, 15.0, 2.3), (m * 5.6 + o.wave(0.1, 0.8), -10.8, 9.6, 1.0), "azure", tone=0.6)


@closed
@low
def helm_steel_c(o, way):
    """Closed as well, a low wing of steel over each ear, no plume."""
    s, h = o.s, o.head; HELM_PLUME[0] = False; helm_steel(o, way); HELM_PLUME[0] = True; s.group(h, 0.2); s.bent((0, 6.6, 6.0, 0.9), (0, 0.0, 12.4, 1.4), (0, -8.2, 5.6, 0.9), "steel#comb", tone=1.0)
    near = max(SIDES, key=lambda x: h((x * 8.0, 0, 5.0))[1])
    for x in SIDES:
        if way in ("side", "west") and x != near: continue                                                                            # from a side the far one would only be a crumb behind the comb
        s.group(h, 0.5); s.egg((x * 7.9, 0.4, 3.0), (1.3, 2.0, 2.0), "steel#wing", tone=1.0)
        for up, back, r in ((12.6, -3.0, 1.5), (9.4, -6.4, 1.4)): s.bent((x * 7.9, 0.2, 3.2, r), (x * 8.8, back * 0.4, 3.2 + (up - 3.2) * 0.55, r), (x * 9.4, back, up, 0.5), "steel#wing", tone=1.0)


HELM_PLUME = [True]


# ---- four sets ----------------------------------------------------------------------------------------------------------------------------------------------------------

def body_copper(o, way, pack, scarf): trunk(o, "teal"); arms(o, "copper", "teal"); belt(o); chest(o, "copper", keel=False); collar(o, "teal"); shoulders(o, "copper", r=(3.3, 3.7, 2.4), x=6.8)
def body_bronze(o, way, pack, scarf): trunk(o, "crest"); arms(o, "bronze", "crest"); kilt(o, "crest"); strips(o, "bronze"); belt(o); chest(o, "bronze", keel=False, tone=1.2); collar(o, "crest"); shoulders(o, "bronze", x=7.4)
def body_iron(o, way, pack, scarf): trunk(o, "under"); arms(o, "iron", "mail"); skirt(o, "iron"); belt(o, buckle="brass"); chest(o, "iron", tone=1.6); collar(o, "mail", 0.0); shoulders(o, "iron", r=(3.9, 4.2, 2.8), x=7.6)
def body_steel(o, way, pack, scarf): trunk(o, "azure"); arms(o, "steel", "azure"); skirt(o, "steel"); belt(o, buckle="brass"); chest(o, "steel"); collar(o, "azure"); shoulders(o, "steel", r=(4.2, 4.4, 3.0), x=7.7, second=True)


E.DRESS.update({m + "hand": E.DRESS[m] for m in ("copper", "bronze", "iron", "steel")})                                              # a gauntlet is laid once more over what it holds (FigureParts.Fist), so its metal goes by a name of its own
CLOTH = dict(copper="teal", bronze="crest", iron="under", steel="azure"); METALS = ("copper", "bronze", "iron", "steel")
E.MORE.update({n: f for n, f in list(globals().items()) if n.startswith("helm_")})
for m_ in METALS: E.MORE.update({"helm_" + m_: globals()["helm_" + m_], "body_" + m_: globals()["body_" + m_], "legs_" + m_: (lambda m: lambda o, way: legs(o, m, CLOTH[m]))(m_)})


SEEN_WHOLE = E.explorer


def explorer(way="front", pose=None, head="bare", **k):
    """As explorer.py's; but no eye is set past the edge of what is before a face, and in a closed helmet neither face nor hair is there at all, only the dark and the eyes in it."""
    CLOAKED[0] = k.get("back") == "ravens"; o, dress = SEEN_WHOLE(way, pose, head=head, **k); f = E.MORE.get(head); CLOAKED[0] = False
    if getattr(f, "mask", False) or getattr(f, "closed", False): o.turned = False
    if getattr(f, "closed", False): keep = [n for n, r in enumerate(o.s.rounds) if o.s.parts[int(r[1])] not in ("face", "hair")]; o.s.rounds, o.s.what = [o.s.rounds[n] for n in keep], [o.s.what[n] for n in keep]
    return o, dress


E.explorer = explorer


def figure(way, pose, head, body, legs_): o, dress = E.explorer(way, L.Pose(**pose), head=head, body=body, legs=legs_); return o.draw(dress)


WAYS = (("front", {}), ("side", {}), ("west", {}), ("back", {}), ("front", dict(step=0.12, beat=0.12)), ("side", dict(step=0.0)))


def plain(rows, out, k=10, cell=32, high=40, ground=((116, 104, 116), (122, 110, 122))):
    d = np.zeros((high * len(rows), cell * len(WAYS), 3), np.uint8); yy, xx = np.mgrid[0:d.shape[0], 0:d.shape[1]]; d[:] = ground[0]; d[(xx // 16 + yy // 20) % 2 == 0] = ground[1]
    for r, wears in enumerate(rows):
        for c, (way, pose) in enumerate(WAYS):
            for (y, x), v in figure(way, pose, *wears).items():
                if 0 <= high * (r + 1) - 5 + y < d.shape[0]: d[high * (r + 1) - 5 + y, cell * c + cell // 2 + x] = v
    from PIL import Image
    Image.fromarray(d).resize((d.shape[1] * k, d.shape[0] * k), 0).save(out); print(out, d.shape)


CHOSEN = dict(copper="helm_copper_c", bronze="helm_bronze_c", iron="helm_iron_c", steel="helm_steel_c")                             # the owner, 29 December 2026: "for the armors I generally like c the most"
SAID = (("copper", "Copper", "A comb over the top, flaps over the ears. Green cloth shows between."), ("bronze", "Bronze", "Two horns, red cloth, strips of metal over the thighs."), ("iron", "Iron", "Horns, a bar before the nose, mail round the neck, a skirt of plates."), ("steel", "Steel", "Closed all round: only the eyes are seen. A wing of steel to each side."))
ARMS = dict(copper="leaf", bronze="leaf", iron="broad", steel="broad")


def shown(rows, room, out, k=7, at=(18, 58), wide=182, high=50):
    """Each from before, the side, behind, walking, and striking, on the game's own floor in its own light."""
    import gearsheet as W
    import metalarms as A
    parts = []; light = W.light_of(room)
    for r, (wears, title, says, arm) in enumerate(rows):
        x0, y0 = at[0] + (r * 23) % 60, at[1]; im = room[y0:y0 + high, x0:x0 + wide].astype(np.float32).copy(); l = light[y0:y0 + high, x0:x0 + wide]; weapon = A.arm(*arm)
        for (x, way, pose, held, n) in ((15, "front", "Stand", None, None), (41, "side", dict(step=0.12, beat=0.12), None, None), (67, "back", "Stand", None, None), (93, "west", dict(step=0.6, beat=0.6), None, None), (128, "front", "Blow2", weapon, 2), (160, "side", "Blow4", weapon, 4)): W.put(im, l, W.figure(way, pose, wears, held, n), x, high - 7)
        parts.append((title, says, im))
    W.titled(parts, k).save(out)


def into_the_game(chosen):
    """Adds the metals the game has to the explorer's layers (export_figure.py): each by its metal's name in every layer it has something in. chosen: which helmet of each."""
    E.FORMS = (*E.FORMS, "helmet"); E.LAYERS["hair"] = tuple("%s %s" % (q, f) for q in E.STYLES for f in E.FORMS)                      # hair as it lies pressed under a helmet
    if any(getattr(E.MORE[f], "closed", False) for f in chosen.values()): E.LAYERS["face"] += ("hidden",); E.FORMS = (*E.FORMS, "hidden"); E.LAYERS["hair"] = tuple("%s %s" % (q, f) for q in E.STYLES for f in E.FORMS)
    for m, helm in chosen.items():
        E.UNDER[m] = ("hidden", "hidden") if getattr(E.MORE[helm], "closed", False) else ("shaded", "helmet")
        for layer in ("hat", "body", "neck", "legs", "feet"): E.LAYERS[layer] += (m,)
        E.SETS["head"][helm] = dict(face=E.UNDER[m][0], hair="own " + E.UNDER[m][1], hat=m); E.SETS["body"]["body_" + m] = dict(body=m, neck=m); E.SETS["legs"]["legs_" + m] = dict(feet=m, legs=m); E.SETS["under"]["body_" + m] = dict(body=m, cloak="ravens")


def others(room, out, k=7, at=(18, 58), high=46):
    """Three helmets for each metal, on the same body: from before, the side, behind."""
    import gearsheet as W
    from PIL import Image, ImageDraw, ImageFont
    light = W.light_of(room); cw, g, top, left = 84, 6, 62, 14; f = ImageFont.truetype(W.FONT, 40); im = Image.new("RGB", (left * 2 + 3 * cw * k + 2 * g * k // 2, 10 + len(METALS) * (high * k + top + 12)), (242, 236, 222)); d = ImageDraw.Draw(im)
    for r, m in enumerate(METALS):
        y = 10 + r * (high * k + top + 12)
        for c, tail in enumerate(("", "_b", "_c")):
            x0, y0 = at[0] + (r * 31 + c * 67) % 150, at[1] + (c * 7 + r * 5) % 14; p = room[y0:y0 + high, x0:x0 + cw].astype(np.float32).copy(); l = light[y0:y0 + high, x0:x0 + cw]
            for (x, way) in ((15, "front"), (42, "side"), (69, "back")): W.put(p, l, W.figure(way, "Stand", ("helm_" + m + tail, "body_" + m, "legs_" + m)), x, high - 7)
            x = left + c * (cw * k + g * k // 2); d.text((x + 4, y + 8), "%s %s" % (SAID[r][1], "ABC"[c]), font=f, fill=(52, 40, 52)); im.paste(Image.fromarray(np.clip(p, 0, 255).astype(np.uint8)).resize((cw * k, high * k), 0), (x, y + top))
    im.save(out); print(out, im.size)


if __name__ == "__main__":
    from PIL import Image
    S.SHELF = L.S.SHELF = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), "build", "sculpt", "seen"); more = dict(q.split("=") for q in sys.argv[2:]); k = int(more.get("times", 7))
    if "floor" in more and "others" in more: others(np.asarray(Image.open(more["floor"]).convert("RGB")), sys.argv[1], k)
    elif "floor" in more: shown([((CHOSEN[m], "body_" + m, "legs_" + m), title, says, (ARMS[m], m)) for m, title, says in SAID], np.asarray(Image.open(more["floor"]).convert("RGB")), sys.argv[1], k)
    else: WAYS = WAYS[:int(more.get("ways", 6))]; plain([("helm_" + m, "body_" + m, "legs_" + m) for m in more.get("of", ",".join(METALS)).split(",")], sys.argv[1], k)
