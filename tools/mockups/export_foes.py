# The enemies in the game (decisions 0256 and after), as the owner chose them on 31 December 2026: every figure of foes/poses.py in every pose the game shows, from four sides, or from six, written out:
#
#   src/Game.Client/Art/FoeDrawings.g.cs    of each its tones, each with whether it shines, the names of its poses, its pictures, and which picture is which (FoePictures.cs unpacks it)
#
#   python3 -W ignore tools/mockups/export_foes.py [figure ...]        draws those anew (all, if none is named) and writes everybody out; what was drawn before lies in build/foes

import base64
import os
import pickle
import sys
import zlib
from concurrent.futures import ProcessPoolExecutor

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path[:0] = [HERE, os.path.join(HERE, "foes")]
sys.dont_write_bytecode = True
ROOT = os.path.dirname(os.path.dirname(HERE)); KEPT = os.path.join(ROOT, "build", "foes")


def lifted(im):
    """Nothing in the game has an outline: a pixel on the edge of a figure that is near black is lifted until it is not, in its own colour (decision 0256)."""
    out = dict(im)
    for (r, c), q in im.items():
        light = 0.299 * q[0] + 0.587 * q[1] + 0.114 * q[2]
        if light < 41 and not all((r + a, c + b) in im for a, b in ((0, 1), (0, -1), (1, 0), (-1, 0))): out[r, c] = (*(min(255, int(v * 42 / max(12, light) + 1)) for v in q[:3]), q[3])
    return out


def drawn(name):
    """{(way, pose): {(row, column): (red, green, blue, whether it shines)}} of one of them, drawn now and kept."""
    import poses
    make, what = poses.FIGURES[name]; out = {}
    for key, (im, shine) in make(what).items(): out[key] = lifted({k: (*(int(v) for v in q[:3]), int(k in shine)) for k, q in im.items()})
    os.makedirs(KEPT, exist_ok=True); pickle.dump(out, open(os.path.join(KEPT, name + ".pkl"), "wb")); return name


def packed(pics):
    """Tones; poses by name; pictures; and which picture is which, from six sides: for one that has no pictures of its own up the screen to a side (aslant.py) those from that side, and for a side a pose was not drawn from the one from the front."""
    names = list(dict.fromkeys(n for _, n in pics)); tones, seen, pictures, table = {}, {}, [], bytearray()
    for way in "SEWNUV":
        for n in names:
            im = pics.get((way, n)) or pics.get(({"U": "E", "V": "W"}.get(way, "S"), n)) or pics["S", n]; r0, r1, c0, c1 = min(p[0] for p in im), max(p[0] for p in im), min(p[1] for p in im), max(p[1] for p in im); w, h = c1 - c0 + 1, r1 - r0 + 1; body = bytearray(w * h)
            for (r, c), q in im.items(): body[(r - r0) * w + c - c0] = tones.setdefault(q, len(tones) + 1)
            told = bytes((c0 & 255, r0 & 255, w, h)) + bytes(body)
            if told not in seen: seen[told] = len(pictures); pictures.append(told)
            table += seen[told].to_bytes(2, "little")
    assert len(tones) < 256, len(tones)
    said = ",".join(names).encode(); raw = bytes([len(tones)]) + b"".join(bytes(q) for q in tones) + len(said).to_bytes(2, "little") + said + len(pictures).to_bytes(2, "little") + b"".join(p[:4] for p in pictures) + bytes(table) + b"".join(p[4:] for p in pictures)
    c = zlib.compressobj(9, zlib.DEFLATED, -15); return base64.b64encode(c.compress(raw) + c.flush()).decode(), len(tones), len(pictures)


def main():
    import poses
    asked = sys.argv[1:] or list(poses.FIGURES)
    with ProcessPoolExecutor(2) as many:
        for name in many.map(drawn, [n for n in poses.FIGURES if n in asked or any(n.startswith(a + "-") for a in asked)]): print("drawn", name, flush=True)
    out = []
    for name in poses.FIGURES:
        at = os.path.join(KEPT, name + ".pkl")
        if not os.path.exists(at): drawn(name)
        text, tones, pictures = packed(pickle.load(open(at, "rb"))); out.append((name, text)); print("%-22s %3d tones, %3d pictures, %6d letters" % (name, tones, pictures, len(text)), flush=True)
    with open(os.path.join(ROOT, "src", "Game.Client", "Art", "FoeDrawings.g.cs"), "w") as f:
        f.write("// The enemies (decision 0256), packed: of each its tones and whether they shine, the names of its poses, its pictures, and which picture is which from six sides (FoePictures.cs unpacks them). Written by tools/mockups/export_foes.py; never edited by hand.\n\nnamespace Game.Art;\n\npublic static class FoeDrawings\n{\n    public static ReadOnlySpan<byte> Of(string name) => name switch\n    {\n")
        for name, text in out: f.write('        "%s" => "%s"u8,\n' % (name, text))
        f.write("        _ => default,\n    };\n}\n")
    print(sum(len(t) for _, t in out), "letters in all")


if __name__ == "__main__": main()
