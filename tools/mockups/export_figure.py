# Writes the player into the game from their sculpture (explorer.py), as the owner approved it on 24 December 2026:
#
#   src/Game.Client/Art/FigureDrawings.g.cs     legs, body, head and what hangs over the back apart (and the body once more as it is under that), each in everything there is to wear, from four sides in everything they do (FigurePose); packed, and FigureParts.cs unpacks it
#
# A part is looked at with the rest of them there, which shade it but are not seen, and every pixel keeps how near us it lies: the game lays them together, the nearest seen, so any piece goes with any other and an arm may pass before the face or behind the hair.
#
#   python3 -W ignore tools/mockups/export_figure.py [sheet.png]        (some two minutes; a sheet: put together from parts as the game does it, and how many pixels differ from the whole)

import base64
import multiprocessing
import os
import sys
import zlib

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import explorer as E  # noqa: E402
import little_folk as L  # noqa: E402
import sculpt as S  # noqa: E402

L.S.SHELF = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), "build", "sculpt", "seen")      # a sculpture that has been looked at is kept there (sculpt.py)

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
STUFF = [*E.DRESS, "_mug", "_foam"]; RAMPS = {**E.DRESS, "_mug": S.WOOD, "_foam": S.WHITE}; CODED = {n: np.array([[i, t, 0] for t in range(7)], float) for i, n in enumerate(STUFF)}; HANDS = ("mitts", "skin", "gloves"); BARE = ("face", "skin", "mitts", "gloves", "glass", "caps", "_mug", "_foam")      # BARE: what nothing settles on (SettleMap.cs): a face, hands, and what shines
PARTS = dict(legs=E.LEGS, body=E.BODIES, head=E.HEADS, back=E.BACKS, under=E.BODIES); LEVEL = 20                                                  # what is told of how near a pixel is: twice it, from so far behind
LEGS_OF = lambda n: "Stance" if n.startswith("Blow") or n == "Draw" else "Sit" if n.startswith("Sit") else n if n.startswith("Walk") else "Stand"


def somebody(way, pose, **worn): o, _ = E.explorer(way, L.Pose(**pose), **worn); o.hold(); o.pose.holds = {}; o.real = lambda v: RAMPS[STUFF[int(v[0])]][int(v[1])] if v[2] == 0 and v[0] < len(STUFF) else v; return o      # real: what a pixel told as a stuff and a tone looks like, for what is mixed into it


def look(job):
    """One pose from one side: all its parts in everything there is to wear. {(part, which): ({(row, column): (stuff, tone) or a colour of its own}, how near)}, the place of the hand that uses, and the whole of them as they stand at the first."""
    way, name, pose = job; o = somebody(way, pose); plain = o.draw(E.DRESS); whole = np.zeros((S.H, S.W), bool)
    for r, c in plain: whole[r + S.FOOT, c + S.W // 2] = True
    out = {}
    for part, kinds in PARTS.items():
        if part == "legs" and name not in ("Stand", "Blow4", "Sit") and not name.startswith("Walk"): continue
        if part in ("body", "back", "under") and name in ("Shut", "SitShut"): continue
        for which in kinds:
            if which in ("towel", "skin") and not (way == "front" and name == "Shut" and which == "towel" or way == "front" and name == "Stand" and which == "skin"): continue
            if part == "under" and which == "skin": continue
            p = somebody(way, pose, **(dict(body=which, back=E.BACKS[0]) if part == "under" else {part: which})); im = p.draw(CODED, unseen=p.s.apart("body" if part == "under" else part), whole=whole)      # under: the body as it is under a cloak, with neither pack nor scarf
            if im: out[part, which] = ({k: tuple(int(q) for q in v) for k, v in im.items()}, {(r, c): int(np.clip(round((p.far[r + S.FOOT, c + S.W // 2] + LEVEL) * 2), 0, 255)) for r, c in im})
    k = E.hand(way); r, c = S.place(o.body(o.palms[k])); near = o.body(o.palms[k])[1]; return way, name, out, (int(c), int(r), int(near < -2.5)), plain


def together(parts):
    """The parts laid together: whatever is nearest is seen, and what lies behind another part beside it is a tone darker. {(row, column): colour}."""
    at = {}
    for n, (im, near) in enumerate(parts):
        for k, v in im.items():
            if k not in at or near[k] >= at[k][1]: at[k] = (v, near[k], n)
    out = {}
    for (r, c), (v, d, n) in at.items():
        if v[2] == 0 and v[0] < len(STUFF):
            t = v[1]
            if t > 0 and any(q in at and at[q][2] != n and at[q][1] - d > 4 for q in ((r + 1, c), (r, c + 1), (r, c - 1), (r - 1, c))): t -= 1
            out[r, c] = tuple(int(q) for q in RAMPS[STUFF[v[0]]][t])
        else: out[r, c] = v
    return out


def pack(seen, names):
    """Everything as bytes, in the order FigureParts.cs reads it."""
    flats, pictures, which = {}, [], {}; same = {}
    for way, name, out, _, _ in seen:
        for (part, kind), (im, near) in out.items():
            r, c = zip(*im); top, left = min(r), min(c); h, w = max(r) - top + 1, max(c) - left + 1; a, d = np.zeros((h, w), np.uint16), np.zeros((h, w), np.uint8)
            for (y, x), v in im.items(): a[y - top, x - left] = 1 + v[0] * 7 + v[1] if v[2] == 0 else 1 + len(STUFF) * 7 + flats.setdefault(v, len(flats)); d[y - top, x - left] = near[y, x]
            key = (left, top, w, h, a.tobytes(), d.tobytes())
            if key not in same: same[key] = len(pictures); pictures.append((left, top, w, h, a, d))
            which[way, name, part, kind] = same[key]
    assert len(STUFF) < 256 and len(flats) < 256 and len(pictures) < 65535; two = lambda n: bytes([n & 255, n >> 8]); b = bytearray([len(STUFF)])
    for n in STUFF: b += bytes(int(q) for t in RAMPS[n] for q in t)
    b.append(len(flats)); b += b"".join(bytes(v) for v in flats); b.append(len(HANDS)); b += bytes(STUFF.index(n) for n in HANDS); b.append(len(BARE)); b += bytes(STUFF.index(n) for n in BARE); b += two(len(pictures)); b += b"".join(bytes([l & 255, t & 255, w, h]) for l, t, w, h, _, _ in pictures)
    hands = {(way, name): at for way, name, _, at, _ in seen}; b.append(len(names))
    for way in E.WAYS:
        for n in names:
            legs = {"Stance": "Blow4"}.get(LEGS_OF(n), LEGS_OF(n)); body = {"Shut": "Stand", "SitShut": "Sit"}.get(n, n)
            for part, pose in (("legs", legs), ("body", body), ("head", n), ("back", body), ("under", body)):
                for kind in PARTS[part]: b += two(which.get((way, pose, part, kind), which.get(("front", pose, part, kind), 65535)))
            x, y, beyond = hands[way, n]; b += bytes([x & 255, y & 255, beyond])
    return bytes(b) + b"".join((a & 255).astype(np.uint8).tobytes() + d.tobytes() + (a >> 8).astype(np.uint8).tobytes() for *_, a, d in pictures), len(pictures), len(flats)


def write(raw):
    z = zlib.compressobj(9, zlib.DEFLATED, -15); text = base64.b64encode(z.compress(raw) + z.flush()).decode()
    lines = ["// The player (decision 0144), packed: legs, body and head apart, in everything there is to wear, from four sides in everything they do, each pixel with how near it lies (FigureParts.cs unpacks them and lays them together). Written by tools/mockups/export_figure.py",
             "// from their sculpture (tools/mockups/explorer.py), as the owner approved it on 24 December 2026. Never edited by hand: change the sculpture and run the script again.", "", "namespace Game.Art;", "", "static class FigureDrawings", "{",
             "    /// <summary>All of it, deflated and written in letters.</summary>", '    public static ReadOnlySpan<byte> Packed => "%s"u8;' % text, "}", ""]
    open(os.path.join(ROOT, "src/Game.Client/Art/FigureDrawings.g.cs"), "w", newline="\n").write("\n".join(lines)); return len(text)


if __name__ == "__main__":
    names = [n for n, _ in E.poses("front")]; jobs = [(way, n, p) for way in E.WAYS for n, p in E.poses(way)]
    with multiprocessing.Pool() as pool: seen = pool.map(look, jobs, 2)
    raw, pictures, flats = pack(seen, names); print(pictures, "pictures,", flats, "colours of their own,", len(raw), "bytes ->", write(raw), "letters")
    if len(sys.argv) > 1:
        by = {(w, n): out for w, n, out, _, _ in seen}; cells, off = [], []
        for way, n, _, _, plain in seen:
            legs = {"Stance": "Blow4"}.get(LEGS_OF(n), LEGS_OF(n)); body = {"Shut": "Stand", "SitShut": "Sit"}.get(n, n); im = together([by[way, legs]["legs", "boots"] if ("legs", "boots") in by[way, legs] else ({}, {}), by[way, body]["body", "coat"], by[way, n]["head", "bare"]])
            off.append((sum(1 for k in set(im) | set(plain) if im.get(k) != tuple(plain.get(k, ()))), way, n)); cells.append(im)
        print("pixels that differ from the whole:", sorted(off)[-4:], "on the mean", sum(o[0] for o in off) / len(off)); L.show(cells, sys.argv[1], 2, cell=48, high=50, across=len(names))
