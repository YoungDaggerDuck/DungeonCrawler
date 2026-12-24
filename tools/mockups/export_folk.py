# Writes everybody of the Sleepy Mole into the game, from the drawings shown to the owner on 24 December 2026 (folk.py, folk_more.py): src/Game.Client/Art/FolkDrawings.g.cs, for each of them a palette, their body without its head in every pose from the front, the back and the side, and
# their head with what its eyes and its mouth do. FolkArt.cs says how a frame is written and puts somebody together. West is east turned over, as every figure of the game is.
#
#   python3 -W ignore tools/mockups/export_folk.py

import os
import sys
from multiprocessing import Pool

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import export_grove as XG  # noqa: E402
import folk as K  # noqa: E402
import folk_more  # noqa: E402,F401
from folk import CREAM, HONEY, IRON, LACQUER, WALNUT  # noqa: E402,F401

SIGNS = [c for c in "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz!#$%&()*+,-/:;<=>?@[]^{|}~"]                                    # digits count, '.' is nothing or as in the frame it goes by, '_' a pixel taken away
WAYS = dict(F="front", B="back", S="east")
LAP = dict(hands=((-0.6, 4.4, -5.0), (-0.6, 4.4, -5.0))); EAT = dict(hands=((-1.4, 5.0, -4.6), (-4.0, 5.6, 2.4)), hold=(None, "spoon"), over=True); WITH = lambda what, *k: dict(hands=k or ((-2.4, 5.0, -2.8), (-2.4, 5.0, -2.8)), hold=(what, None))
KNEEL = dict(hands=((0.8, 3.0, -6.6), (-0.8, 4.0, -5.6)))


def poses(name):
    """(key, ways, pose, seat, step), in the order FolkPose.cs lists them."""
    out = [("Stand", "FBS", "stand", False, None)] + [("Walk%d" % k, "FBS", "stand", False, k) for k in range(4)] + [("Sit", "FBS", LAP, 6.0, None)]
    out += [("Talk", "FBS", "talk", False, None), ("Talks", "FBS", "talk2", False, None), ("Mug", "FBS", "mug", False, None), ("Drink", "FBS", "drink", False, None), ("Cheer", "FBS", "cheer", False, None), ("Clap", "FBS", "clap", False, None), ("Claps", "FBS", "clap2", False, None), ("Arms", "FBS", "arms", False, None), ("Hips", "FBS", "hips", False, None),
            ("Wave", "FBS", "wave", False, None), ("Waves", "FBS", "wave2", False, None), ("Point", "FBS", "point", False, None), ("Folded", "FBS", "folded", False, None)]
    out += [("SitTalk", "FBS", "talk", 6.0, None), ("SitTalks", "FBS", "talk2", 6.0, None), ("SitMug", "FBS", "mug", 6.0, None), ("SitDrink", "FBS", "drink", 6.0, None), ("SitEat", "FBS", EAT, 6.0, None), ("SitCheer", "FBS", "cheer", 6.0, None), ("SitClap", "FBS", "clap", 6.0, None), ("SitClaps", "FBS", "clap2", 6.0, None), ("SitPoint", "FBS", "point", 6.0, None),
            ("SitBook", "FS", WITH("book", (-1.4, 5.0, -3.2), (-1.4, 5.0, -3.2)), 6.0, None), ("SitCards", "FBS", WITH("cards"), 6.0, None)]
    own = dict(
        Liv=[("Carry", "FBS", "lift", False, None)] + [("Carry%d" % k, "FBS", "lift", False, k) for k in range(4)],
        Holger=[("Work", "FB", dict(hands=((-1.0, 5.2, -4.8), (2.6, 5.6, -4.4)), hold=(None, "cloth")), False, None), ("Works", "FB", dict(hands=((-1.0, 5.2, -4.8), (-1.6, 6.4, -4.4)), hold=(None, "cloth")), False, None)],
        Berit=[("Work", "FB", dict(hands=((-1.0, 5.0, -5.0), (1.6, 6.0, -2.6)), hold=(None, "ladle")), False, None), ("Works", "FB", dict(hands=((-1.0, 5.0, -5.0), (-0.8, 6.6, -2.2)), hold=(None, "ladle")), False, None)],
        Ebbe=[("Work", "FS", "strum", 6.0, None), ("Works", "FS", "strum2", 6.0, None)],
        Nils=[("Work", "FBS", dict(hands=((-1.0, 3.6, -3.4), (0.4, 4.6, -5.2)), hold=(None, "broom")), False, None), ("Works", "FBS", dict(hands=((-1.0, 4.6, -3.0), (1.6, 5.8, -5.4)), hold=(None, "broom")), False, None)],
        Lone=[("Work", "FS", dict(hands=((0.6, 3.4, -4.6), (2.6, 5.4, 0.6)), hold=(None, "spoon")), False, None), ("Works", "FS", dict(hands=((0.6, 3.4, -4.6), (0.6, 6.0, -1.6)), hold=(None, "spoon")), False, None)],
        Knud=[("Work", "FBS", dict(hands=((-0.6, 4.4, -5.0), (-2.4, 5.4, 1.4)), hold=(None, "pipe")), 6.0, None)], Magnus=[("Work", "FBS", dict(hands=((-0.6, 4.4, -5.0), (-2.4, 5.4, 1.4)), hold=(None, "pipe")), 6.0, None)],
    ); out += own.get(name, [])
    if name in ("Signe", "Rune", "Dagny", "Villads", "Freja", "Ulf"): out += [("Kneel", "FBS", KNEEL, 3.0, None)]
    return out


def hands_of(who, pose, seat, way):
    """Where the hand on our right in front, their left, or the leading one from the side, is on the picture from the foot: what holds a tool."""
    q = dict(K.POSES[pose]) if isinstance(pose, str) else dict(pose); b = who["body"]; tall, wide = b.get("tall", 0.0), b.get("wide", 0.0); hip = seat if seat else 5.9 + tall * 0.4; v = K.Body(way); a = 5.3 + wide; top = hip + 8.2 + tall * 0.6 - 2.2; h = q["hands"][1]; x, y, z = v.at(a - 0.4 + h[0], h[1], top + h[2]); return int(round(x)), int(round(y - z))


def drawn(n):
    """Everything of one of them: sheets, not yet letters."""
    who = K.FOLK[n]; bodies = []
    for key, ways, pose, seat, step in poses(who["name"]):
        for w in ways:
            s, late, chin = K.body(who, pose, 0.0, WAYS[w], step, seat); bodies.append((key + w, s.on, s.rgb, s.ox, s.oy, chin, None if late is None else (late.on, late.rgb, late.ox, late.oy), hands_of(who, pose, seat, WAYS[w])))
    b = {k: v for k, v in who["body"].items() if k in ("wide", "tall", "belly", "chest")}; bare = {**who, "cloth": who["skin"], "sleeve": who["skin"], "legs": who["skin"], "over": (), "body": b, "arm": dict(w=who["arm"]["w"])}; s, _, chin = K.body(bare, dict(hands=((3.0, 2.6, -2.4), (3.0, 2.6, -2.4)))); cut = -int(round(9.4 + b.get("tall", 0) * 0.7)); on = s.on.copy(); on[max(0, s.oy + cut):] = False
    bodies.append(("BatheF", on, s.rgb, s.ox, s.oy + cut, (chin[0], chin[1] - cut), None, (0, 0))); heads = []
    for w in "FBS":
        looks = [(e, m) for e in ("open", "shut", "glad", "wide") for m in (None,)] + [("open", m) for m in ("talk", "laugh", "oh", "smile")] if w != "B" else [("open", None)]; got = [K.head(who, WAYS[w], e, m) for e, m in looks]; heads.append([(s.on.copy(), s.rgb.copy(), s.ox, s.oy) for s in got])
    return n, bodies, heads


def letters(n, bodies, heads):
    """And as text."""
    own = np.concatenate([rgb[on] for _, on, rgb, *_ in bodies] + [q[1][q[0]] for b in bodies for q in [b[6]] if q is not None] + [rgb[on] for h in heads for on, rgb, _, _ in h]); pal = XG.few(own, len(SIGNS)); worst = 0.0; signs = np.array(SIGNS); left = max([b[3] for b in bodies] + [b[6][2] for b in bodies if b[6] is not None]); up = max([b[4] for b in bodies] + [b[6][3] for b in bodies if b[6] is not None])
    right = max([b[1].shape[1] - b[3] for b in bodies] + [b[6][0].shape[1] - b[6][2] for b in bodies if b[6] is not None]); down = max([b[1].shape[0] - b[4] for b in bodies] + [b[6][0].shape[0] - b[6][3] for b in bodies if b[6] is not None]); W, H = left + right, up + down
    def cells(on, rgb, ox, oy, W, H, left, up):
        nonlocal worst
        t = np.full((H, W), ".", "<U1"); a, b = np.nonzero(on); i, d = XG.nearest(pal, rgb[on]) if on.any() else (np.zeros(0, int), np.zeros(1)); worst = max(worst, float(d.max())); t[a - oy + up, b - ox + left] = signs[i]; return t
    whole = [(k, cells(on, rgb, ox, oy, W, H, left, up), chin, None if late is None else cells(*late, W, H, left, up), hand) for k, on, rgb, ox, oy, chin, late, hand in bodies]
    # the box they all fit in, and no more
    any_ = np.zeros((H, W), bool)
    for _, t, _, l, _ in whole: any_ |= t != "."; any_ |= (l != ".") if l is not None else False
    rows, cols = np.nonzero(any_.any(1))[0], np.nonzero(any_.any(0))[0]; y0, y1, x0, x1 = rows[0], rows[-1] + 1, cols[0], cols[-1] + 1; cut = lambda t: t[y0:y1, x0:x1]; out = []; first = {}
    for k, (key, t, chin, late, hand) in enumerate(whole):
        t = cut(t); by = -1; text = runs(t)
        for j, u in first.items():                                                                                                              # told by whichever earlier frame of the same side it is most like
            d = np.where(t == u, ".", np.where(t == ".", "_", t)); q = runs(d)
            if len(q) < len(text) - 3 and key[-1] == whole[j][0][-1]: text, by = q, j
        if by < 0 or len(first) < 40: first[k] = t
        out.append((key, chin, hand, by, text, "" if late is None else runs(cut(late))))
    faces = []
    for h in heads:
        L, U = max(q[2] for q in h), max(q[3] for q in h); w, hh = max(q[0].shape[1] - q[2] for q in h) + L, max(q[0].shape[0] - q[3] for q in h) + U; g = [cells(on, rgb, ox, oy, w, hh, L, U) for on, rgb, ox, oy in h]; faces.append((w, hh, L, U, [runs(g[0])] + [runs(np.where(t == g[0], ".", np.where(t == ".", "_", t))) for t in g[1:]]))
    return dict(n=n, pal=" ".join(s + "%02x%02x%02x" % tuple(int(v) for v in c) for s, c in zip(SIGNS, pal)), W=x1 - x0, H=y1 - y0, ox=left - x0, oy=up - y0, frames=out, faces=faces, worst=worst, tones=len(pal))


def runs(t):
    """Row after row, each run of the same letter as its length and the letter; what is empty at the end left out."""
    a = t.reshape(-1); out = []; k = 0
    while k < len(a):
        j = k
        while j < len(a) and a[j] == a[k]: j += 1
        out.append(("%d" % (j - k) if j - k > 1 else "") + a[k]); k = j
    if out and out[-1][-1] == ".": out.pop()
    return "".join(out)


def one(n): return letters(*drawn(n))


if __name__ == "__main__":
    with Pool(2) as pool: folk = pool.map(one, range(len(K.FOLK)), chunksize=1)
    q = lambda s: '"' + s.replace("\\", "\\\\").replace('"', '\\"') + '"'; keys = []
    for f in folk: [keys.append(k) for k, *_ in f["frames"] if k not in keys]
    out = ["// Written by tools/mockups/export_folk.py from the drawings shown to the owner (24 December 2026). Never edited by hand: change the", "// drawings and run the script again. FolkArt.cs says how a frame is written.", "", "namespace Game.Art;", "", "static class FolkDrawings", "{", "    /// <summary>The names of the frames, in the order each has them: a pose, and from the front, the back or the side.</summary>", "    public static readonly string[] Keys =", "    ["]
    for k in range(0, len(keys), 12): out.append("        " + ", ".join(q(v) for v in keys[k:k + 12]) + ",")
    out += ["    ];", "", "    /// <summary>Everybody, in the order of Game.Content's Folk.</summary>", "    public static readonly FolkSheet[] All =", "    ["]
    for f in folk:
        out += [f'        new("{K.FOLK[f["n"]]["name"]}", {q(f["pal"])}, {f["W"]}, {f["H"]}, {f["ox"]}, {f["oy"]},', "            ["]
        for (k, chin, hand, by, text, late) in f["frames"]: out.append(f"                new({keys.index(k)}, {chin[0]}, {chin[1]}, {hand[0]}, {hand[1]}, {by}, {q(text)}{', ' + q(late) if late else ''}),")
        out += ["            ],", "            ["] + [f"                new({w}, {h}, {ox}, {oy}, [{', '.join(q(t) for t in looks)}])," for w, h, ox, oy, looks in f["faces"]] + ["            ]),"]
    out += ["    ];", "}", ""]; text = "\n".join(out); open("src/Game.Client/Art/FolkDrawings.g.cs", "w", newline="\n").write(text); print(len(folk), "people,", len(keys), "frames,", len(text) // 1024, "KB; colours", max(f["tones"] for f in folk), "off by", max(f["worst"] for f in folk))
