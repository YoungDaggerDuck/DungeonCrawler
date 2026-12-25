# The Stranger once somebody has sat down across from him (decision 0149): risen, with his sleeves for wings; the ravens he comes apart into; and the one of them that has his eyes. From the sculptures the owner approved on 24 December 2026 (little_folk.py: stranger, risen, raven).
#
#   src/Game.Client/Art/StrangerDrawings.g.cs    him from four sides in every pose of the fight; a raven from four sides in five beats of its wings, and the same with his eyes; packed as the people are (export_folk.py)
#
#   python3 -W ignore tools/mockups/export_stranger.py [sheet.png]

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

L.S.SHELF = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), "build", "sculpt", "seen")      # a sculpture that has been looked at is kept there (sculpt.py)

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(HERE)); SHELF = os.path.join(ROOT, "build", "sculpt"); WAYS = ("front", "side", "west", "back"); BIG = dict(canvas=(110, 130, 88, 65)); P = L.Pose
# Each: how he is made, and with what. Up from his table; over the floor, his wings going; drawn back, thrown forward, spent; feathers drawn back and let go; his wings about him; dazed on the floor.
POSES = (("Rise0", lambda w: L.stranger(w, up=3.0, mug=False)), ("Rise1", lambda w: L.stranger(w, up=8.0, mug=False)), ("Rise2", lambda w: L.risen(w, spread=0.12)), ("Rise3", lambda w: L.risen(w, spread=0.55, flap=0.3, high=1.0)),
         ("Hover0", lambda w: L.risen(w, flap=0.34, high=1.0)), ("Hover1", lambda w: L.risen(w, flap=0.08, high=2.0)), ("Hover2", lambda w: L.risen(w, flap=-0.24, high=3.0)), ("Hover3", lambda w: L.risen(w, flap=-0.02, high=2.0)),
         ("Sweep0", lambda w: L.risen(w, pose=P(lean=-9), flap=0.95, reach=-0.35, high=2.0)), ("Sweep1", lambda w: L.risen(w, pose=P(lean=16), flap=0.30, reach=0.9, high=1.0)), ("Sweep2", lambda w: L.risen(w, pose=P(lean=20, nod=10), spread=0.62, flap=-0.65, reach=1.3)),
         ("Throw0", lambda w: L.risen(w, pose=P(lean=-6), spread=0.75, flap=0.6, reach=-0.8, high=2.0)), ("Throw1", lambda w: L.risen(w, pose=P(lean=9), flap=-0.1, reach=0.95, high=1.0)),
         ("Fold", lambda w: L.risen(w, spread=0.0)), ("Dazed0", lambda w: L.risen(w, pose=P(lean=8, nod=26, tip=7), spread=0.34, flap=-0.8)), ("Dazed1", lambda w: L.risen(w, pose=P(lean=8, nod=22, tip=-7), spread=0.30, flap=-0.7)))
FLAPS = (0.9, 0.4, -0.2, -0.7, 0.1)


def look(job):
    kind, way, k = job
    if kind == "him": o, d = POSES[k][1](way); return job, o.draw(d, **BIG)
    o, d = L.raven(way, FLAPS[k], eyes=kind == "eyes", big=1.34 if kind == "eyes" else 1.0); return job, o.draw(d)


def mark(): return hashlib.sha1(b"".join(open(os.path.join(HERE, f), "rb").read() for f in ("little_folk.py", "sculpt.py", "sculpt.c", "export_stranger.py"))).hexdigest()


def drawn():
    path = os.path.join(SHELF, "stranger.pkl")
    if os.path.exists(path):
        m, kept = pickle.load(open(path, "rb"))
        if m == mark(): return kept
    jobs = [("him", w, k) for w in WAYS for k in range(len(POSES))] + [(q, w, k) for q in ("raven", "eyes") for w in WAYS for k in range(len(FLAPS))]
    with multiprocessing.Pool() as pool: kept = dict(pool.imap_unordered(look, jobs, 2))
    pickle.dump((mark(), kept), open(path, "wb")); return kept


def packed(pictures):
    """How many colours, the colours; how many pictures; of each its left, top, width and height; and all their pixels, in the order given."""
    colours, frames, often = {}, [], {}
    for im in pictures:
        for t in im.values(): t = tuple(int(v) for v in t); often[t] = often.get(t, 0) + 1
    by = sorted(often, key=lambda t: -often[t]); keep = np.array(by[:240], int); same = {t: t if n < 240 else tuple(int(v) for v in keep[np.argmin(((keep - np.array(t)) ** 2).sum(1))]) for n, t in enumerate(by)}
    for im in pictures:
        r, c = zip(*im); top, left = min(r), min(c); h, w = max(r) - top + 1, max(c) - left + 1; a = np.zeros((h, w), np.uint8)
        for (y, x), t in im.items(): a[y - top, x - left] = colours.setdefault(same[tuple(int(v) for v in t)], len(colours) + 1)
        frames.append((left, top, w, h, a))
    head = bytearray([len(colours)])
    for t in colours: head += bytes(t)
    head.append(len(frames))
    for left, top, w, h, _ in frames: assert -128 <= left and -128 <= top and w < 256 and h < 256; head += bytes([left & 255, top & 255, w, h])
    z = zlib.compressobj(9, zlib.DEFLATED, -15); return base64.b64encode(z.compress(bytes(head) + b"".join(a.tobytes() for *_, a in frames)) + z.flush()).decode()


def main():
    k = drawn(); him = packed([k["him", w, n] for w in WAYS for n in range(len(POSES))]); birds = packed([k[q, w, n] for q in ("raven", "eyes") for w in WAYS for n in range(len(FLAPS))])
    lines = ["// The Stranger risen, and the ravens he comes apart into (decision 0149), packed (StrangerPictures.cs unpacks them). Written by tools/mockups/export_stranger.py from their sculptures (tools/mockups/little_folk.py). Never edited by hand.", "", "namespace Game.Art;", "", "static class StrangerDrawings", "{",
             "    /// <summary>How many poses of his there are from each side, and how many beats of a raven's wings.</summary>", "    public const int Poses = %d, Flaps = %d;" % (len(POSES), len(FLAPS)), "", '    public static ReadOnlySpan<byte> Him => "%s"u8;' % him, "", '    public static ReadOnlySpan<byte> Ravens => "%s"u8;' % birds, "}", ""]
    path = os.path.join(ROOT, "src/Game.Client/Art/StrangerDrawings.g.cs"); open(path, "w", newline="\n").write("\n".join(lines)); print(len(k), "pictures,", os.path.getsize(path) // 1024, "KB")
    if len(sys.argv) > 1:
        cw, ch = 92, 84; im = np.zeros((4 * ch + 2 * 60, len(POSES) * cw, 3), np.uint8); im[:] = (88, 60, 62)
        def put(p, x, y):
            for (r, c), t in p.items():
                if 0 <= y + r < im.shape[0] and 0 <= x + c < im.shape[1]: im[y + r, x + c] = t
        for w, way in enumerate(WAYS):
            for n in range(len(POSES)): put(k["him", way, n], n * cw + cw // 2, w * ch + ch - 12)
            for q, kind in enumerate(("raven", "eyes")):
                for n in range(len(FLAPS)): put(k[kind, way, n], (w * len(FLAPS) + n) * 46 + 26, 4 * ch + q * 60 + 36)
        Image.fromarray(im).resize((im.shape[1] * 2, im.shape[0] * 2), Image.NEAREST).save(sys.argv[1])


if __name__ == "__main__": main()
