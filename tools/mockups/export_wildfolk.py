# Those one meets out in the world who are no beasts (milestone 29, decision 0215): the hermit, the four sorts of raven thieves, each from four sides, standing, walking, at a blow, sat down and beaten; packed as the friends of the tavern are (export_friends.py).
# hermit.py, ravenfolk.py and oddfolk.py have them.
#
#   src/Game.Client/Art/WildFolkDrawings.g.cs    WildFolkPictures.cs unpacks it
#
#   python3 -W ignore tools/mockups/export_wildfolk.py [name,name] [sheet.png]      (a sculpture that has been looked at is kept in build/sculpt)

import base64
import hashlib
import multiprocessing
import os
import pickle
import sys
import zlib

import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import little_folk as L  # noqa: E402

L.S.SHELF = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), "build", "sculpt", "seen")
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), "foes"))
import aslant  # noqa: E402
import hermit as H  # noqa: E402,F401
import ravenfolk as R  # noqa: E402,F401

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(HERE)); SHELF = os.path.join(ROOT, "build", "sculpt"); WAYS = ("front", "side", "west", "back", "U", "V")
WALK = 6
ACTS = ("Stand", "Shut") + tuple("Walk%d" % k for k in range(WALK)) + ("Ready", "Blow0", "Blow1", "Blow2", "Blow3", "Down", "Down1", "Sits", "Talks")
NAMES = ("hermit", "thief", "bowman", "brute", "captain")

L.PEOPLE["thief"], L.PEOPLE["bowman"] = L.PEOPLE["rook_thief"], L.PEOPLE["rook_bow"]; L.PEOPLE["brute"], L.PEOPLE["captain"] = L.PEOPLE["rook_brute"], L.PEOPLE["rook_captain"]

DOWN = dict(sit=True, eyes="shut", nod=15, low=0.8, lift=-3.6, hands={-1: ("belly", (-1.0, 0.4, -1.0)), 1: ("belly", (1.0, 0.4, -1.0))})
SITS = dict(sit=True, low=0.6, lift=-3.2, nod=4, hands={-1: ("belly", (-1.6, 1.0, -0.6)), 1: ("belly", (1.6, 1.0, -0.6))})
# A blow in four: drawn back, on its way, there, and coming home; and how somebody stands who means to.
BLOWS = {
    "thief": dict(Ready=dict(hands={1: ("chest", (3.0, 3.0, 0.0)), -1: ("chest", (-2.4, 2.0, 0.6))}, stance=1.6, lean=6), Blow0=dict(hands={1: ("wide", (0.6, -2.6, 2.4)), -1: ("chest", (-2.6, 3.4, 1.0))}, stance=1.6, lean=-3),
                  Blow1=dict(hands={1: ("chest", (3.4, 3.4, 1.0)), -1: ("wide", (0.6, 0.0, 0.0))}, stance=2.2, lean=6), Blow2=dict(hands={1: ("give", (0.4, 5.2, 0.6)), -1: ("wide", (0.8, -2.0, 0.4))}, stance=2.9, lean=13),
                  Blow3=dict(hands={1: ("give", (0.2, 1.0, -1.0)), -1: ("wide", (0.4, -1.0, 0.0))}, stance=2.2, lean=6)),
    "bowman": dict(Ready=dict(hands={1: ("chest", (3.6, 3.4, 0.6)), -1: ("chest", (-1.0, 4.6, 0.0))}, stance=1.4, lean=2), Blow0=dict(hands={1: ("give", (-1.4, -0.6, 0.6)), -1: ("chest", (0.6, 5.0, 0.6))}, stance=1.8, lean=3),
                   Blow1=dict(hands={1: ("give", (-1.4, 0.4, 1.6)), -1: ("chest", (0.8, 6.0, 1.4))}, stance=2.0, lean=5), Blow2=dict(hands={1: ("give", (-1.4, -1.8, 2.6)), -1: ("chest", (0.8, 3.6, 2.4))}, stance=2.0, lean=-4),
                   Blow3=dict(hands={1: ("chest", (3.8, 3.6, 0.0)), -1: ("chest", (-0.6, 4.4, -0.4))}, stance=1.6, lean=0)),
    "brute": dict(Ready=dict(hands={1: ("chest", (4.4, 2.6, 0.6)), -1: ("chest", (-3.6, 2.6, 0.0))}, stance=1.8, lean=4), Blow0=dict(hands={1: ("up", (0.6, -2.6, -2.0)), -1: ("up", (-1.0, -1.6, -4.0))}, stance=1.4, lean=-7, far=1.1),
                  Blow1=dict(hands={1: ("up", (-1.0, 3.4, -1.0)), -1: ("up", (1.0, 3.0, -3.0))}, stance=1.8, lean=3, far=1.15), Blow2=dict(hands={1: ("give", (0.0, 5.0, -7.0)), -1: ("give", (0.4, 4.6, -7.4))}, stance=2.4, lean=16, far=1.2),
                  Blow3=dict(hands={1: ("give", (0.4, 2.4, -5.0)), -1: ("chest", (-3.0, 3.0, -2.0))}, stance=2.0, lean=9)),
    "captain": dict(Ready=dict(hands={1: ("wide", (-1.4, 2.6, 2.0)), -1: ("hip", (0, 0, 0))}, stance=1.8, lean=2), Blow0=dict(hands={1: ("up", (1.6, -1.6, -1.6)), -1: ("wide", (0, 0, 1.0))}, stance=1.6, lean=-5),
                    Blow1=dict(hands={1: ("wide", (0.6, 3.6, 5.0)), -1: ("wide", (0, -1.0, 0.6))}, stance=2.2, lean=4), Blow2=dict(hands={1: ("give", (0.0, 5.0, 0.0)), -1: ("wide", (0.4, -2.4, 0.6))}, stance=2.8, lean=12),
                    Blow3=dict(hands={1: ("belly", (-3.6, 4.0, -1.0)), -1: ("wide", (0, -1.0, 0.0))}, stance=2.4, lean=8)),
    # The hermit at his kettle, round and round.
    "hermit": dict(Ready=dict(hands={-1: ("give", (0.0, 0.0, 0.0))}, lean=4), Blow0=dict(hands={-1: ("give", (-2.4, 0.6, 1.0))}, lean=5, beat=0.0), Blow1=dict(hands={-1: ("give", (0.0, 3.0, 0.6))}, lean=7, beat=0.25),
                   Blow2=dict(hands={-1: ("give", (2.6, 0.8, 1.0))}, lean=6, beat=0.5), Blow3=dict(hands={-1: ("give", (0.0, -1.4, 1.4))}, lean=4, beat=0.75)),
}


def one(name, way, act):
    if act == "Stand": pose = {}
    elif act == "Shut": pose = dict(eyes="shut")
    elif act.startswith("Walk"): k = int(act[4:]); pose = dict(step=k / WALK, beat=k / WALK)
    elif act.startswith("Down"): pose = dict(DOWN, **(dict(nod=7, lift=-3.2) if act == "Down1" else {}))
    elif act == "Sits": pose = SITS
    elif act == "Talks": pose = dict(hands={-1: ("wave", (0, 0, -2.0))}, nod=-4, beat=0.3)
    else: pose = BLOWS[name][act]
    p = L.Pose(**pose)
    return L.PEOPLE[name](way, pose=p)


def look(job):
    name, way, act = job
    def draw(way): o, dress = one(name, way, act); return aslant.lit(o, o.draw(dress))
    # (The hermit is nobody's enemy: up the screen he is seen as from a side.)
    try: return job, aslant.seen(way, draw) if way in aslant.UP and name != "hermit" else draw({"U": "side", "V": "west"}.get(way, way))
    except Exception as e: raise RuntimeError("%s %s %s: %s" % (name, way, act, e))


def mark(): return hashlib.sha1(b"".join(open(os.path.join(HERE, f), "rb").read() for f in ("little_folk.py", "sculpt.py", "sculpt.c", "hermit.py", "oddfolk.py", "ravenfolk.py", "foes/aslant.py"))).hexdigest()


def drawn(names):
    path = os.path.join(SHELF, "wildfolk.pkl"); kept = {}
    if os.path.exists(path): m, kept = pickle.load(open(path, "rb")); kept = kept if m == mark() else {}
    told = lambda n, a: repr(BLOWS[n].get(a))
    jobs = [(n, w, a) for n in names for w in WAYS for a in ACTS if kept.get((n, w, a), (None,))[0] != told(n, a)]
    if jobs:
        with multiprocessing.Pool() as pool:
            for job, im in pool.imap_unordered(look, jobs, 2): kept[job] = (told(job[0], job[2]), im)
        pickle.dump((mark(), kept), open(path, "wb"))
    return {n: {(w, a): kept[n, w, a][1] for w in WAYS for a in ACTS} for n in names}


def packed(pictures):
    """As export_friends.py packs them: how many colours, the colours; how many pictures; of each its left, top, width and height; which picture each side and act is; and all their pixels."""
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


LEAST = 42.0                                                                                                       # no edge of anything in the game is darker: nothing has an outline (the art lab's rule)


def rimmed(im):
    """The same with its edge no darker than that, in its own colour: black cloth stands off the dark, with no line round it."""
    out = dict(im)
    for (r, c), q in im.items():
        light = 0.299 * q[0] + 0.587 * q[1] + 0.114 * q[2]
        if light < LEAST and any((r + a, c + b) not in im for a, b in ((-1, 0), (1, 0), (0, -1), (0, 1))): by = LEAST / max(light, 8.0); out[(r, c)] = tuple(int(min(255, round(v * by))) for v in q[:3])
    return out


def fewer(pictures, near=17.0, most=40):
    """The same in fewer colours: one that lies near one used more often gives way to it, over all the pictures of somebody at once, so that nothing changes its colour from one to the next."""
    often = {}
    for im in pictures.values():
        for t in im.values(): t = tuple(int(v) for v in t[:3]); often[t] = often.get(t, 0) + 1
    while True:
        kept, to = [], {}
        for t in sorted(often, key=lambda t: -often[t]):
            by = [((t[0] - k[0]) * 0.8) ** 2 + (t[1] - k[1]) ** 2 + ((t[2] - k[2]) * 0.7) ** 2 for k in kept]; i = int(np.argmin(by)) if by else -1
            if by and by[i] < near ** 2: to[t] = kept[i]
            else: kept.append(t); to[t] = t
        if len(kept) <= most: return {k: {p: to[tuple(int(v) for v in t[:3])] for p, t in im.items()} for k, im in pictures.items()}
        near += 1.0


def write(all_):
    all_ = {n: q if n == "hermit" else fewer({k: rimmed(im) for k, im in q.items()}) for n, q in all_.items()}                    # (the hermit is as the owner saw him)
    lines = ["// Those one meets out in the world who are no beasts (decision 0215), packed: of each their colours, their pictures from four sides, and which picture is which (WildFolkPictures.cs unpacks them). Written by tools/mockups/export_wildfolk.py from hermit.py, ravenfolk.py and oddfolk.py. Never edited by hand.", "",
             "using Game.Content;", "", "namespace Game.Art;", "", "static class WildFolkDrawings", "{", "    /// <summary>Somebody's pictures, deflated and written in letters.</summary>", "    public static ReadOnlySpan<byte> Of(WildFolk who) => who switch", "    {"]
    for n, q in all_.items(): z = zlib.compressobj(9, zlib.DEFLATED, -15); text = base64.b64encode(z.compress(packed(q)) + z.flush()).decode(); lines.append('        WildFolk.%s => "%s"u8,' % (n.capitalize(), text))
    lines += ["        _ => default,", "    };", "}", ""]; path = os.path.join(ROOT, "src/Game.Client/Art/WildFolkDrawings.g.cs"); open(path, "w", newline="\n").write("\n".join(lines)); print("written:", os.path.getsize(path) // 1024, "KB")


def sheet(all_, path, k=3, cell=48, high=52):
    im = np.zeros((len(all_) * 4 * high, len(ACTS) * cell, 3), np.uint8); im[:] = (92, 84, 78)
    for n, (name, q) in enumerate(all_.items()):
        for w, way in enumerate(WAYS):
            for a, act in enumerate(ACTS):
                y, x = (n * 4 + w) * high + high - 8, a * cell + cell // 2
                for (r, c), t in q[way, act].items():
                    if 0 <= y + r < im.shape[0] and 0 <= x + c < im.shape[1]: im[y + r, x + c] = t
    Image.fromarray(im).resize((im.shape[1] * k, im.shape[0] * k), Image.NEAREST).save(path)


if __name__ == "__main__":
    names = [a for a in sys.argv[1:] if not a.endswith(".png")]; names = names[0].split(",") if names else list(NAMES); all_ = drawn(names)
    if tuple(names) == NAMES: write(all_)
    for a in sys.argv[1:]:
        if a.endswith(".png"): sheet(all_, a)
