# Those of the tavern who walk with the player for some days (decision 0148), in a fight: the same six people as everywhere (little_folk.py), as the owner approved them on 24 December 2026, in a few poses more, with what each fights with in their hands.
#
#   src/Game.Client/Art/FriendDrawings.g.cs    each of them from four sides: four pictures of a blow, ready for one, and two of them sat down on the ground, beaten; packed as the people are (export_folk.py)
#
#   python3 -W ignore tools/mockups/export_friends.py [name,name] [sheet.png]

import base64
import hashlib
import inspect
import math
import multiprocessing
import os
import pickle
import sys
import zlib

import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import little_folk as L  # noqa: E402

L.S.SHELF = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), "build", "sculpt", "seen")      # a sculpture that has been looked at is kept there (sculpt.py)

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(HERE)); SHELF = os.path.join(ROOT, "build", "sculpt"); WAYS = ("front", "side", "west", "back")
ACTS = ("Blow0", "Blow1", "Blow2", "Blow3", "Ready", "Down", "Down1"); NAMES = ("signe", "rune", "dagny", "ulf", "freja", "villads"); V = lambda *q: np.array(q, float); unit = L.unit


def sword(o, k, d, long=13.0):
    """A sword in a hand, that points some way."""
    p, d = o.palms[k], unit(V(*d)); a = np.cross(d, V(0.25, 1, 0.3)); a = unit(a); s = o.s; q = lambda v, r: (*v, r)
    s.group(o.body, 0.25); s.limb(q(p + d * 1.0, 1.05), q(p + d * long, 0.75), "_steel", tone=0.9); s.limb(q(p + d * 1.3 - a * 2.4, 0.8), q(p + d * 1.3 + a * 2.4, 0.8), "_gold", tone=0.6).limb(q(p, 0.75), q(p - d * 2.6, 0.85), "_mug", tone=-0.4)


def pick(o, k, d, h=(0.7, 1, 0)):
    """A pick in a hand: its handle points some way, and its iron lies across it."""
    p, d = o.palms[k], unit(V(*d)); h = V(*h); h = unit(h - d * (h @ d)); s = o.s; q = lambda v, r: (*v, r); e = p + d * 11.0
    s.group(o.body, 0.3); s.limb(q(p - d * 4.0, 0.85), q(e, 0.95), "wood", tone=0.9); s.group(o.body, 0.2); s.bent(q(e - h * 6.2 - d * 2.2, 0.5), q(e + d * 0.8, 1.5), q(e + h * 6.2 - d * 2.2, 0.5), "iron", tone=1.2)


def bow(o, act):
    """Rune's bow, held out before him, and its string as far back as his other hand has drawn it."""
    # His other arm, which is under his cape else, comes out of it to draw.
    s = o.s; s.group(o.body, 1.6); o.sleeve(1, (4.0, -0.2, 15.0, 2.5), (7.4, 1.0, 12.0, 2.4), (6.6, 3.8, 9.6, 1.9), "cape", tone=0.2); s.group(o.wrist(1), 0.7); s.limb((6.8, 3.4, 10.0, 1.8), (6.4, 4.8, 8.6, 1.7), "leather", tone=0.8).egg((6.2, 5.4, 8.0), (1.7, 1.6, 1.7), "skin", tone=0.4)
    p, r = o.palms[-1], o.palms[1]; up, f = unit(V(-0.30, 0, 1)), V(0, 1, 0); s = o.s; q = lambda v, w: (*v, w); a, b = p + up * 12.6 - f * 2.6, p - up * 11.6 - f * 2.6
    s.group(o.body, 0.2); s.bent(q(a, 0.55), q(p + f * 3.0, 1.0), q(b, 0.55), "wood", tone=1.2)
    if act in ("Blow0", "Blow1", "Blow2"):
        n = r if act != "Blow0" else (a + b) / 2; s.limb(q(a, 0.3), q(n, 0.3), "white", tone=0.6).limb(q(b, 0.3), q(n, 0.3), "white", tone=0.6)
        if act != "Blow0": s.group(o.body, 0.1); s.limb(q(n, 0.5), q(p + f * 6.4, 0.5), "wood", tone=2.4).egg(p + f * 7.4, (0.9, 1.6, 0.9), "white", tone=1.0); s.egg(n + f * 1.2, (0.9, 1.7, 0.9), "red", tone=0.8)
    else: s.limb(q(a, 0.3), q(b, 0.3), "white", tone=0.6)


def rune(way, pose, act):
    """The hunter himself, but for his bow, which he holds as he shoots and not as he stands."""
    src = inspect.getsource(L.rune).split("\n"); at = [n for n, l in enumerate(src) if l.strip().startswith("s.group(o.grip(-1), 0.2); s.bent(")]; assert len(at) == 1; src[at[0]] = "    BOW(o)"; ns = dict(vars(L), BOW=lambda o: bow(o, act)); exec("\n".join(src), ns); return ns["rune"](way, pose)


DOWN = dict(sit=True, eyes="shut", nod=15, low=0.8, lift=-3.6, hands={-1: ("belly", (-1.0, 0.4, -1.0)), 1: ("belly", (1.0, 0.4, -1.0))})
POSES = {
    "signe": (dict(Blow0=dict(hands={-1: ("up", (-1.0, -1.0, -2.0)), 1: ("chest", (3.0, 0.0, 1.0))}, stance=1.4, lean=-5, roll=2), Blow1=dict(hands={-1: ("wide", (0.4, 4.0, 6.0)), 1: ("chest", (3.4, 0.0, 0.0))}, stance=2.0, lean=4),
                   Blow2=dict(hands={-1: ("give", (0.6, 1.6, 0.4)), 1: ("wide", (-1.6, 0.0, 0.0))}, stance=2.6, lean=10, mouth="open"), Blow3=dict(hands={-1: ("belly", (5.0, 3.6, -1.0)), 1: ("wide", (-0.6, -1.0, -1.0))}, stance=2.6, lean=8),
                   Ready=dict(hands={-1: ("wide", (2.6, 3.0, -1.0)), 1: ("chest", (2.2, 1.0, 1.0))}, stance=1.6, lean=4)),
              dict(Blow0=(-0.30, -0.55, 0.9), Blow1=(-0.85, 0.35, 0.65), Blow2=(-0.15, 1.0, 0.05), Blow3=(0.75, 0.75, -0.35), Ready=(-0.35, 0.55, 0.9))),
    "dagny": (dict(Blow0=dict(hands={1: ("up", (0.6, -1.0, -3.4))}, stance=1.2, lean=-5, roll=-2), Blow1=dict(hands={1: ("wide", (-1.0, 4.0, 6.0))}, stance=1.8, lean=4),
                   Blow2=dict(hands={1: ("give", (0.4, 1.0, -1.0))}, stance=2.4, lean=11, mouth="open"), Blow3=dict(hands={1: ("belly", (0.4, 3.4, -2.0))}, stance=2.4, lean=9), Ready=dict(hands={1: ("wide", (-2.6, 3.0, -1.0))}, stance=1.4, lean=4)),
              dict(Blow0=(0.30, -0.6, 0.9), Blow1=(0.6, 0.45, 0.75), Blow2=(0.1, 1.0, 0.10), Blow3=(-0.3, 0.95, -0.35), Ready=(0.3, 0.4, 0.95))),
    "ulf": (dict(Blow0=dict(hands={-1: ("up", (-1.0, 0.0, -4.0)), 1: ("up", (1.0, 0.0, -4.0))}, stance=1.0, lean=-6, mouth="open", far=1.1), Blow1=dict(hands={-1: ("give", (0.0, 3.0, 9.0)), 1: ("give", (0.0, 3.0, 9.0))}, stance=1.6, lean=4, mouth="open", far=1.1),
                 Blow2=dict(hands={-1: ("give", (-0.4, 5.0, -8.0)), 1: ("give", (0.4, 5.0, -8.0))}, stance=2.0, lean=15, eyes="shut", far=1.25), Blow3=dict(hands={-1: ("give", (-1.6, 3.0, -7.0)), 1: ("give", (1.6, 3.0, -7.0))}, stance=2.0, lean=11, far=1.15),
                 Ready=dict(hands={-1: ("chest", (-3.0, 4.0, -2.0)), 1: ("chest", (3.0, 4.0, -2.0))}, stance=1.4, lean=3)), None),
    "freja": (dict(Blow0=dict(hands={1: ("up", (-1.0, 1.0, -6.0)), -1: ("chest", (0, 1.0, 1.0))}, eyes="shut", beat=0.1), Blow1=dict(hands={1: ("up", (-1.6, 2.0, -3.4)), -1: ("give", (0.0, 0.0, 4.0))}, eyes="shut", beat=0.35, lift=0.4),
                   Blow2=dict(hands={1: ("give", (4.6, 1.0, 4.0)), -1: ("give", (-1.0, 1.6, 3.0))}, eyes="smile", lean=6, beat=0.6), Blow3=dict(hands={1: ("give", (5.0, 0.0, 2.0)), -1: ("give", (-1.4, 0.6, 1.0))}, eyes="smile", lean=3, beat=0.85), Ready=dict(hands={-1: ("chest", (0, 1.6, 2.0))}, beat=0.2)), None),
    "villads": (dict(Blow0=dict(hands={1: ("up", (-1.0, 0.6, -4.0)), -1: ("wave", (0.0, 0.0, 1.0))}, mouth="open", lean=-4, beat=0.1), Blow1=dict(hands={1: ("up", (0.6, 2.0, -2.0)), -1: ("up", (0.0, 1.0, -4.0))}, mouth="open", lean=-6, roll=3, beat=0.4),
                     Blow2=dict(hands={1: ("give", (4.0, 2.0, 5.0)), -1: ("give", (-1.6, 2.0, 5.0))}, mouth="open", lean=10, beat=0.65), Blow3=dict(hands={1: ("give", (4.8, 0.6, 2.0)), -1: ("wave", (-1.0, 1.0, -2.0))}, lean=4, beat=0.9), Ready=dict(hands={-1: ("wave", (0.0, 1.0, -3.0))}, beat=0.2)), None),
    "rune": (dict(Blow0=dict(hands={-1: ("give", (-2.6, 1.0, 2.0)), 1: ("hip", (-1.0, 2.0, 2.0))}, stance=1.0), Blow1=dict(hands={-1: ("give", (-1.6, 5.6, 6.0)), 1: ("chest", (0.4, 0.6, 3.4))}, stance=1.6, far=1.25),
                  Blow2=dict(hands={-1: ("give", (-1.6, 6.4, 6.4)), 1: ("chest", (3.4, -4.4, 4.2))}, stance=1.8, lean=-2, far=1.25), Blow3=dict(hands={-1: ("give", (-1.8, 6.0, 4.4)), 1: ("wide", (-3.4, -5.0, 6.0))}, stance=1.8, far=1.25), Ready=dict(hands={-1: ("give", (-3.4, 0.6, 0.0)), 1: ("hip", (-1.0, 2.0, 2.0))}, stance=1.2)), None),
}


def one(name, way, act):
    poses, points = POSES[name]
    if act.startswith("Down"): pose = dict(DOWN, **(dict(nod=7, eyes=None, lift=-3.2) if act == "Down1" else {}))
    else: pose = poses[act]
    p = L.Pose(**pose)
    if name == "rune" and not act.startswith("Down"):
        # Seen from his other side he holds it further out, or it would be lost before him.
        if way == "side" and act != "Ready": n, (x, y, z) = p.hands[-1]; p.hands[-1] = (n, (x + 3.4, y + 3.0, z + 2.6)); p.far = 1.5
        return rune(way, p, act)
    o, dress = L.PEOPLE[name](way, pose=p)
    if points and not act.startswith("Down"): (sword if name == "signe" else pick)(o, -1 if name == "signe" else 1, points[act])
    return o, dress


def look(job): name, way, act = job; o, dress = one(name, way, act); return job, o.draw(dress)


def mark(): return hashlib.sha1(b"".join(open(os.path.join(HERE, f), "rb").read() for f in ("little_folk.py", "sculpt.py", "sculpt.c", "export_friends.py"))).hexdigest()


def drawn(names):
    path = os.path.join(SHELF, "friends.pkl"); kept = {}
    if os.path.exists(path): m, kept = pickle.load(open(path, "rb")); kept = kept if m == mark() else {}
    jobs = [(n, w, a) for n in names for w in WAYS for a in ACTS if (n, w, a) not in kept]
    if jobs:
        with multiprocessing.Pool() as pool: kept.update(dict(pool.imap_unordered(look, jobs, 4)))
        pickle.dump((mark(), kept), open(path, "wb"))
    return {n: {(w, a): kept[n, w, a] for w in WAYS for a in ACTS} for n in names}


def packed(pictures):
    """As export_folk.py packs them, without what the people there have besides: how many colours, the colours; how many pictures; of each its left, top, width and height; which picture each side and act is; and all their pixels."""
    colours, frames, which, seen, often = {}, [], {}, {}, {}
    for im in pictures.values():
        for t in im.values(): t = tuple(int(v) for v in t); often[t] = often.get(t, 0) + 1
    by = sorted(often, key=lambda t: -often[t]); keep = np.array(by[:240], int); same = {t: t if n < 240 else tuple(int(v) for v in keep[np.argmin(((keep - np.array(t)) ** 2).sum(1))]) for n, t in enumerate(by)}
    for w in WAYS:
        for a_ in ACTS:
            im = pictures[w, a_]; r, c = zip(*im); top, left = min(r), min(c); h, wide = max(r) - top + 1, max(c) - left + 1; a = np.zeros((h, wide), np.uint8)
            for (y, x), t in im.items(): a[y - top, x - left] = colours.setdefault(same[tuple(int(v) for v in t)], len(colours) + 1)
            key = (left, top, wide, h, a.tobytes())
            if key not in seen: seen[key] = len(frames); frames.append((left, top, wide, h, a))
            which[w, a_] = seen[key]
    head = bytearray([len(colours)])
    for t in colours: head += bytes(t)
    head.append(len(frames))
    for left, top, wide, h, _ in frames: head += bytes([left & 255, top & 255, wide, h])
    head += bytes(which[w, a] for w in WAYS for a in ACTS); return bytes(head) + b"".join(a.tobytes() for *_, a in frames)


def write(all_):
    lines = ["// Those of the tavern who can be hired, in a fight (decision 0148), packed: of each their colours, their pictures from four sides, and which picture is which (FriendPictures.cs unpacks them). Written by tools/mockups/export_friends.py from their", "// sculptures (tools/mockups/little_folk.py). Never edited by hand: change the poses there and run the script again.", "",
             "namespace Game.Art;", "", "static class FriendDrawings", "{", "    /// <summary>Somebody's pictures, deflated and written in letters.</summary>", "    public static ReadOnlySpan<byte> Of(Game.Content.Folk who) => who switch", "    {"]
    for n, q in all_.items(): z = zlib.compressobj(9, zlib.DEFLATED, -15); text = base64.b64encode(z.compress(packed(q)) + z.flush()).decode(); lines.append('        Game.Content.Folk.%s => "%s"u8,' % (n.capitalize(), text))
    lines += ["        _ => default,", "    };", "}", ""]; path = os.path.join(ROOT, "src/Game.Client/Art/FriendDrawings.g.cs"); open(path, "w", newline="\n").write("\n".join(lines)); print("written:", os.path.getsize(path) // 1024, "KB")


def sheet(all_, path, k=4, cell=52, high=54):
    im = np.zeros((len(all_) * 2 * high, len(ACTS) * 2 * cell, 3), np.uint8); im[:] = (112, 128, 74)
    for n, (name, q) in enumerate(all_.items()):
        for w, way in enumerate(WAYS):
            for a, act in enumerate(ACTS):
                y, x = (n * 2 + w // 2) * high + high - 8, (a + w % 2 * len(ACTS)) * cell + cell // 2
                for (r, c), t in q[way, act].items():
                    if 0 <= y + r < im.shape[0] and 0 <= x + c < im.shape[1]: im[y + r, x + c] = t
    Image.fromarray(im).resize((im.shape[1] * k, im.shape[0] * k), Image.NEAREST).save(path)


if __name__ == "__main__":
    names = [a for a in sys.argv[1:] if not a.endswith(".png")]; names = names[0].split(",") if names else list(NAMES); all_ = drawn(names)
    if tuple(names) == NAMES: write(all_)
    for a in sys.argv[1:]:
        if a.endswith(".png"): sheet(all_, a)
