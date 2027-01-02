# The backs in the game (decision 0170): the four beasts of Mossdeep and their four cousins of the Cinderways, as the owner chose them on 27 December 2026 (mossback.py), written out:
#
#   src/Game.Client/Art/BackDrawings.g.cs    each of them from four sides in everything it does (BackPose), packed: its tones, each with whether it shines, its pictures, and which picture is which (BackPictures.cs unpacks them)
#
#   python3 -W ignore tools/mockups/export_backs.py        (some two minutes)

import base64
import os
import sys
import zlib

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import mossback as M  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); WAYS = (0, 90, 270, 180)                                    # south, east, west, north: the order of BackPictures
POSES = (("Stand", "stand"), ("Breath", "breath"), *(("Walk%d" % k, k) for k in range(M.POSES)), ("Warns", -0.5), ("Rears", -1.0), ("Lunges", 0.5), ("Bites", 1.0), ("Stone", "stone"), ("Looks", "looks"), *(("Charge%d" % k, ("low", k)) for k in range(M.POSES)))      # as BackPose has them
NAMES = (("mossback", 0, False), ("stoneback", 1, False), ("plateback", 2, False), ("hornback", 3, False), ("cinderback", 0, True), ("slagback", 1, True), ("emberback", 2, True), ("scorchback", 3, True), ("oreback", 4, False))


def looked(which, burnt, yaw, what):
    """{(row, column): (red, green, blue, whether it shines)} of one of them doing something; nothing for what it never does."""
    if what in ("stone", "looks") and which not in (1, 4) or isinstance(what, tuple) and which != 3: return None
    beast, rest = M.pose(which, what, burnt); im, lit = M.seen(beast, yaw, rest); hot = {tuple(int(v) for v in q) for q in (np.concatenate([M.CINDERS[:3], M.LAVA[2:]]) if burnt else M.ORE[:0] if which == 4 else M.CAP[2:])}
    return {p: (*(int(v) for v in q[:3]), int(p in lit or tuple(int(v) for v in q[:3]) in hot)) for p, q in im.items()}


def packed(which, burnt):
    tones, seen, pictures, table = {}, {}, [], bytearray()
    for yaw in WAYS:
        stand = 0
        for name, what in POSES:
            im = looked(which, burnt, yaw, what)
            if im is None: table.append(stand); continue
            r0, r1, c0, c1 = min(p[0] for p in im), max(p[0] for p in im), min(p[1] for p in im), max(p[1] for p in im); w, h = c1 - c0 + 1, r1 - r0 + 1; body = bytearray(w * h)
            for (r, c), q in im.items(): body[(r - r0) * w + c - c0] = tones.setdefault(q, len(tones) + 1)
            told = bytes((c0 & 255, r0 & 255, w, h)) + bytes(body)
            if told not in seen: seen[told] = len(pictures); pictures.append(told)
            table.append(seen[told])
            if name == "Stand": stand = seen[told]
    assert len(tones) < 256 and len(pictures) < 256, (len(tones), len(pictures))
    raw = bytes([len(tones)]) + b"".join(bytes(q) for q in tones) + bytes([len(pictures)]) + b"".join(p[:4] for p in pictures) + bytes(table) + b"".join(p[4:] for p in pictures)
    c = zlib.compressobj(9, zlib.DEFLATED, -15); return base64.b64encode(c.compress(raw) + c.flush()).decode(), len(tones), len(pictures)


def main():
    out = []
    for name, which, burnt in NAMES: text, tones, pictures = packed(which, burnt); out.append((name, text)); print("%-11s %3d tones, %2d pictures, %5d letters" % (name, tones, pictures, len(text)), flush=True)
    with open(os.path.join(ROOT, "src", "Game.Client", "Art", "BackDrawings.g.cs"), "w") as f:
        f.write("// The backs (decision 0170), packed: of each its tones and whether they shine, its pictures from four sides, and which picture is which (BackPictures.cs unpacks them). Written by tools/mockups/export_backs.py from their sculptures (mossback.py).\n// Never edited by hand: change them there and run the script again.\n\nnamespace Game.Art;\n\nstatic class BackDrawings\n{\n    /// <summary>One of them, deflated and written in letters.</summary>\n    public static ReadOnlySpan<byte> Of(string name) => name switch\n    {\n")
        for name, text in out: f.write('        "%s" => "%s"u8,\n' % (name, text))
        f.write("        _ => default,\n    };\n}\n")


if __name__ == "__main__": main()
