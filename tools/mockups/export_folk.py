# Writes the people of the tavern into the game, from their sculptures (little_folk.py), as the owner approved them on 24 December 2026:
#
#   src/Game.Client/Art/FolkDrawings.g.cs      every one of them from four sides in everything they do (FolkAct), packed; FolkArt.cs unpacks it
#
# Each picture takes near half a second to look at, so they are made on every core there is and kept (build/sculpt/folk-*.pkl) for as long as who is drawn, and how, is the same.
#
#   python3 -W ignore tools/mockups/export_folk.py [name,name]        (all of them, some ten minutes the first time; or those alone that are named, each into their own line)

import base64
import hashlib
import inspect
import multiprocessing
import os
import pickle
import re
import sys
import zlib

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import little_folk as L  # noqa: E402

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(HERE)); SHELF = os.path.join(ROOT, "build", "sculpt"); WAYS = ("front", "side", "west", "back"); L.S.SHELF = os.path.join(SHELF, "seen")      # a sculpture that has been looked at is kept there: after a change to a face alone, everybody takes a minute
MUG = dict(holds={-1: "mug"})

# What each of them can be seen doing: the order is FolkAct's.
ACTS = [("Stand", {})] + [("Walk%d" % k, dict(step=k / 6, beat=k / 6)) for k in range(6)] + [
    ("Shut", dict(eyes="shut")), ("Say", dict(mouth="open")), ("Tell", dict(mouth="open", hands={1: "give"}, roll=1.0)), ("Point", dict(hands={1: "give"}, roll=1.0)), ("Laugh", dict(mouth="open", eyes="smile", nod=-5, lift=0.6)), ("Glad", dict(eyes="smile")),
    ("Drink", dict(MUG, hands={-1: "mouth"}, eyes="shut", nod=-4)), ("Hold", dict(MUG, hands={-1: "chest"})), ("Cheer", dict(hands={1: "up"}, holds={1: "mug"}, mouth="open", eyes="smile")), ("Wave", dict(hands={1: "wave"}, mouth="smile")), ("Waves", dict(hands={1: ("wave", (1.6, 0, 1.0))}, mouth="smile", tip=5)),
    ("Sit", dict(sit=True)), ("SitShut", dict(sit=True, eyes="shut")), ("SitSay", dict(sit=True, mouth="open")), ("SitTell", dict(sit=True, mouth="open", hands={1: "give"}, roll=1.0)), ("SitPoint", dict(sit=True, hands={1: "give"}, roll=1.0)), ("SitLaugh", dict(sit=True, mouth="open", eyes="smile", nod=-5)),
    ("SitDrink", dict(MUG, sit=True, hands={-1: "mouth"}, eyes="shut", nod=-4)), ("SitHold", dict(MUG, sit=True, hands={-1: "table"})), ("SitCheer", dict(sit=True, hands={1: "up"}, holds={1: "mug"}, mouth="open", eyes="smile")),
    # and as the Stranger gets up (decision 0149): they run with both arms in the air, and hide behind their hands
    ("Flee", dict(step=0.0, beat=0.0, hands={-1: "up", 1: "up"}, mouth="open")), ("Flee1", dict(step=0.5, beat=0.5, hands={-1: ("up", (-1.0, 0, -2.0)), 1: ("up", (-1.0, 0, 1.0))}, mouth="open")), ("Cower", dict(hands={-1: "brow", 1: "brow"}, eyes="shut", nod=10, lift=-2.4))]
OWN = 6                                                                                                             # and so many pictures of what is only theirs
LEFT, GESTURES = {"villads", "nils", "freja", "eske", "osvald", "ida", "pernille", "linnea"}, {"Tell", "Point", "Wave", "Waves", "SitTell", "SitPoint"}      # those who have something in the hand one points and waves with that would come before their face (a staff, a goose, a chain of daisies): they do it with the other
NO_FACE = {"Shut", "Say", "Glad", "Laugh", "SitShut", "SitSay", "SitLaugh"}                                         # which from behind are as they are

round_ = lambda k, r=1.6: (r * float(np.sin(2 * np.pi * k / 6)), 0.0, 0.7 * r * float(np.cos(2 * np.pi * k / 6)))
ONLY = {  # what is only theirs: six pictures that go round, from the sides that are named
    "holger": (("front",), lambda k: dict(hands={-1: ("chest", (1.0, 0.6, 7.0)), 1: ("chest", (-1.6 + round_(k)[0], 1.6, 8.4 + round_(k)[2]))}, holds={-1: "mug", 1: "cloth"})),
    "berit": (("front", "back"), lambda k: dict(hands={1: ("belly", (round_(k, 1.4)[0], 2.0, 3.0 + round_(k, 1.4)[2]))}, beat=k / 6)),
    "ebbe": (("front", "side", "west"), lambda k: dict(own=True, beat=k / 6, roll=2.0 * float(np.sin(2 * np.pi * k / 6)), mouth="open" if k in (1, 2, 4) else None)),
    "gudrun": (("front", "side", "west"), lambda k: dict(own=True, beat=k / 6, sit=True)),
    "rosa": (WAYS, lambda k: dict(step=k / 6, beat=k / 6, hands={-1: ("up", (-1.0, 0, -2.0 + 1.6 * (k % 3))), 1: ("wide", (0.6, 0, 1.0 - 1.2 * (k % 2)))}, roll=5 * float(np.sin(2 * np.pi * k / 6)), eyes="smile")),
    "mo": (WAYS, lambda k: dict(step=k / 6, beat=k / 6, hands={-1: ("wide", (0, 0, 2.0)), 1: ("up", (0.6, 0, -1.0 + 1.2 * (k % 2)))}, roll=4 * float(np.sin(2 * np.pi * k / 6)))),
    "nils": (("front", "side", "west", "back"), lambda k: dict(hands={1: ("up", (0, 0, -3.0 + 0.7 * min(k, 6 - k)))}, nod=-6)),
    "villads": (("front",), lambda k: dict(hands={-1: ("wave", (0, 0, round_(k)[2])), 1: ("wide", (round_(k)[0], 1.0, 3.0))}, mouth="open" if k % 3 == 1 else None, beat=k / 6)),
    "tilde": (("front", "side", "west"), lambda k: dict(hands={1: ("brow", (0, 0, 0.3 * k))} if k < 3 else {1: ("up", (0, 1.0, -2.0 + 1.4 * (k - 3)))}, mouth="smile")),
    "liv": (("front", "side", "west", "back"), lambda k: dict(hands={-1: ("give", (0, 0, 0.6 * min(k, 6 - k)))}, eyes="smile" if k in (2, 3) else None)),
    "frode": (("front", "side"), lambda k: dict(sit=True, hands={1: ("table", (1.2 * float(np.sin(2 * np.pi * k / 3)), 1.0, 2.4 if k < 4 else 0.0))})),
    "agnete": (("front", "west"), lambda k: dict(sit=True, nod=3.0 * float(np.sin(2 * np.pi * k / 6)), eyes="smile" if k > 3 else None)),
    "edda": (("front", "side", "west"), lambda k: dict(sit=True, hands={1: ("table", (0.9 * k - 2.4, 0.6, 0.6 * (k % 2)))}, nod=3)),
    "lone": (("front", "side", "west", "back"), lambda k: dict(hands={1: ("give", (0.4, 1.0, 1.4 - 0.9 * abs(k - 3) + 2.0))}, tip=5 if k == 3 else 0)),
    "asta": (("front",), lambda k: dict(sit=True, hands={-1: ("table", (round_(k)[0], 0.6, 3.6)), 1: ("table", (round_(k + 3)[0], 0.6, 3.6))}, eyes="shut" if k in (2, 3) else None)),
    "jonas": (("front",), lambda k: dict(sit=True, eyes="shut", lift=0.8 + 0.7 * float(np.sin(2 * np.pi * k / 6)))),
    "ulf": (("front", "side", "west"), lambda k: dict(sit=True, hands={1: ("table", (round_(k, 0.8)[0], 1.4, 4.6))}, roll=1.4 * float(np.sin(2 * np.pi * k / 6)))),
    "stranger": (("front",), lambda k: dict(look=(-16, 16, 0, 0, 0, 0)[k], nod=(0, 0, 4, 0, 0, 0)[k], hands={-1: "beard"} if k in (3, 4) else {}, eyes="shut" if k == 5 else None)),
}
STILL = {"stranger"}                                                                                                # he sits, and that is all


def wanted(name):
    """Every picture of somebody: ((way, act), pose)."""
    out = []
    for way in WAYS:
        if name in STILL and way != "front": continue
        for act, pose in ACTS:
            if way == "back" and act in NO_FACE: continue
            if name in STILL and act != "Stand": continue
            if name in LEFT and act in GESTURES: pose = dict(pose, hands={-k: v for k, v in pose["hands"].items()})
            out.append(((way, act), pose))
    # of him who sits behind a table of his own, what is over its board is wanted once more, alone: Sit and those after it are that, of Stand and what is only his
    if name in STILL: out += [(("front", "Sit"), {})] + [(("front", act), ONLY[name][1](k)) for k, act in enumerate(("SitShut", "SitSay", "SitTell", "SitPoint", "SitLaugh", "SitDrink"))]
    if name in ONLY: out += [((way, "Own%d" % k), ONLY[name][1](k)) for way in ONLY[name][0] for k in range(OWN)]
    return out


def mark(name):
    """What a kept picture depends on: how anything is looked at, and what is told of them."""
    text = open(os.path.join(HERE, "little_folk.py"), encoding="utf-8").read(); shared = re.sub(r"(?ms)^def (?:%s)\(way=.*?(?=^\S)" % "|".join(L.PEOPLE), "", text); shared = shared[:shared.index("PEOPLE = dict(")]
    own = "".join(inspect.getsource(f) for f in ((L.PEOPLE[name],) if name != "stranger" else (L.stranger,))); return hashlib.sha1((shared + own + open(os.path.join(HERE, "sculpt.py")).read() + open(os.path.join(HERE, "sculpt.c")).read()).encode()).hexdigest()


def look(job):
    name, key, pose = job; o, dress = L.PEOPLE[name](key[0], pose=L.Pose(**pose)); o.pose.holds = {(k if k in o.palms else -k): what for k, what in o.pose.holds.items() if k in o.palms or -k in o.palms}                                          # with a hand that is full of something else, it is the other
    return name, key, repr(sorted(pose.items(), key=str)), L.parted(o, dress)[1] if key[1].startswith("Sit") and name == "stranger" else o.draw(dress)


def drawn(names):
    """Their pictures, those kept and those made now: {name: {(way, act): picture}}."""
    os.makedirs(SHELF, exist_ok=True); out, jobs, marks = {}, [], {n: mark(n) for n in names}
    for n in names:
        path = os.path.join(SHELF, "folk-%s.pkl" % n); kept = {}
        if os.path.exists(path): m, kept = pickle.load(open(path, "rb")); kept = kept if m == marks[n] else {}
        out[n] = {}
        for key, pose in wanted(n):
            told = repr(sorted(pose.items(), key=str))
            if key in kept and kept[key][0] == told: out[n][key] = kept[key]
            else: jobs.append((n, key, pose))
    if jobs:
        print("to be drawn:", len(jobs), flush=True); left = {n: sum(1 for j in jobs if j[0] == n) for n in names}
        with multiprocessing.Pool() as pool:
            for n, key, told, im in pool.imap_unordered(look, jobs, 4):
                out[n][key] = (told, im); left[n] -= 1
                if not left[n]: pickle.dump((marks[n], out[n]), open(os.path.join(SHELF, "folk-%s.pkl" % n), "wb")); print(" ", n, flush=True)
    return {n: {k: v[1] for k, v in q.items()} for n, q in out.items()}


def packed(name, pictures):
    """Somebody's pictures as bytes: how many colours, the colours; how many pictures; of each its left, top, width and height; which picture each side and act is; the row of their chin and how broad they stand; and then all their pixels, a colour's number each and 0 for none."""
    colours, frames, which, seen = {}, [], {}, {}; often = {}
    for im in pictures.values():
        for t in im.values(): t = tuple(int(v) for v in t); often[t] = often.get(t, 0) + 1
    # more tones than a byte can tell apart (a light on somebody makes many): those seen least are taken for the nearest of the others
    by = sorted(often, key=lambda t: -often[t]); keep = np.array(by[:240], int); same = {t: t if n < 240 else tuple(int(v) for v in keep[np.argmin(((keep - np.array(t)) ** 2).sum(1))]) for n, t in enumerate(by)}
    for way in WAYS:
        for act in [a for a, _ in ACTS] + ["Own%d" % k for k in range(OWN)]:
            im = pictures.get((way, act))
            if im is None: continue
            r, c = zip(*im); top, left = min(r), min(c); h, w = max(r) - top + 1, max(c) - left + 1; a = np.zeros((h, w), np.uint8)
            for (y, x), t in im.items(): a[y - top, x - left] = colours.setdefault(same[tuple(int(v) for v in t)], len(colours) + 1)
            key = (left, top, w, h, a.tobytes())
            if key not in seen: seen[key] = len(frames); frames.append((left, top, w, h, a))
            which[way, act] = seen[key]
    assert len(colours) < 256 and len(frames) < 255, (len(colours), len(frames)); head = bytearray([len(colours)])
    for t in colours: head += bytes(t)
    head.append(len(frames))
    for left, top, w, h, _ in frames: head += bytes([left & 255, top & 255, w, h])
    fall = {"Shut": "Stand", "Say": "Stand", "Glad": "Stand", "Laugh": "Stand", "SitShut": "Sit", "SitSay": "Sit", "SitLaugh": "Sit"}
    for way in WAYS:
        for act in [a for a, _ in ACTS] + ["Own%d" % k for k in range(OWN)]:
            k = which.get((way, act)); k = which.get((way, fall.get(act, "Stand"))) if k is None else k; k = which["front", "Stand"] if k is None else k; head.append(k)
    o, _ = L.PEOPLE[name]("front"); chin = L.S.place(o.head((0, 5.2, -6.2)))[0]; low = [x for (y, x) in pictures["front", "Stand"] if y > -9 and abs(x) < 13]; head += bytes([chin & 255, max(low) - min(low) + 1])
    return bytes(head) + b"".join(a.tobytes() for *_, a in frames), len(colours), len(frames)


def write(all_):
    lines = ["// The people of the tavern (decision 0142), packed: of each their colours, their pictures from four sides in everything they do, and which picture is which (FolkArt.cs unpacks them). Written by tools/mockups/export_folk.py from their",
             "// sculptures (tools/mockups/little_folk.py), as the owner approved them on 24 December 2026. Never edited by hand: change the sculptures and run the script again.", "", "namespace Game.Art;", "", "static class FolkDrawings", "{",
             "    /// <summary>Somebody's pictures, deflated and written in letters.</summary>", "    public static ReadOnlySpan<byte> Of(Game.Content.Folk who) => who switch", "    {"]
    whole = 0
    for n, q in all_.items():
        raw, colours, frames = packed(n, q); z = zlib.compressobj(9, zlib.DEFLATED, -15); text = base64.b64encode(z.compress(raw) + z.flush()).decode(); whole += len(text); print("%-10s %3d colours %3d pictures %7d bytes -> %6d letters" % (n, colours, frames, len(raw), len(text))); lines.append('        Game.Content.Folk.%s => "%s"u8,' % (n.capitalize(), text))
    lines += ["        _ => default,", "    };", "}", ""]; open(os.path.join(ROOT, "src/Game.Client/Art/FolkDrawings.g.cs"), "w", newline="\n").write("\n".join(lines)); print("all of them:", whole)


def put(all_):
    """Those alone that were asked for, each into their own line of what is there, or a new one after the last."""
    at = os.path.join(ROOT, "src/Game.Client/Art/FolkDrawings.g.cs"); lines = open(at, encoding="utf-8").read().split("\n")
    for n, q in all_.items():
        raw, colours, frames = packed(n, q); z = zlib.compressobj(9, zlib.DEFLATED, -15); text = base64.b64encode(z.compress(raw) + z.flush()).decode(); head = "        Game.Content.Folk.%s => " % n.capitalize(); line = head + '"%s"u8,' % text
        own = [k for k, l in enumerate(lines) if l.startswith(head)]
        if own: lines[own[0]] = line
        else: lines.insert(lines.index("        _ => default,"), line)
        print("%-10s %3d colours %3d pictures, %6d letters" % (n, colours, frames, len(text)))
    open(at, "w", newline="\n").write("\n".join(lines))


if __name__ == "__main__":
    names = sys.argv[1].split(",") if len(sys.argv) > 1 else [n for n in L.PEOPLE if n != "explorer"]; all_ = drawn(names)
    write(all_) if len(sys.argv) < 2 else put(all_)
