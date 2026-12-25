# The second form of the Stranger (raven_king.py; decision 0152), from four sides in every pose of the fight, packed as the first is (export_stranger.py).
#
#   src/Game.Client/Art/KingDrawings.g.cs    him; and his quill alone, standing in the floor
#
#   python3 -W ignore tools/mockups/export_king.py [sheet.png]

import hashlib
import multiprocessing
import os
import pickle
import sys

import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import export_stranger as X  # noqa: E402
import raven_king as K  # noqa: E402

P = K.P; HERE, ROOT, SHELF, WAYS = X.HERE, X.ROOT, X.SHELF, X.WAYS
UP, BACK, SIDE = K.HELD, ((13.0, 3.0, 27.0), (0.55, -0.75, 0.65)), dict(long=39.0, short=9.0)
# How he is made in each, and how he holds the quill: at his side as he hangs in the air; swung, its feather for a blade, from over his shoulder across to the other side and back; its nib to the floor as he writes; up as he bursts out of it.
POSES = (("Hover0", dict(flap=0.34, high=1.0, pen=UP)), ("Hover1", dict(flap=0.08, high=2.0, pen=UP)), ("Hover2", dict(flap=-0.24, high=3.0, pen=UP)), ("Hover3", dict(flap=-0.02, high=2.0, pen=UP)),
         ("Reap0", dict(pose=P(lean=-8), flap=0.55, reach=-0.3, high=1.0, pen=((15.0, 1.0, 35.0), (0.80, -0.45, 0.50), 39.0, 9.0))), ("Reap1", dict(pose=P(lean=12), flap=0.10, reach=0.2, high=1.0, pen=((4.0, 15.0, 23.0), (0.10, 1.0, -0.12), 39.0, 9.0))),
         ("Reap2", dict(pose=P(lean=12, look=10), flap=-0.15, reach=0.2, high=1.0, pen=((-9.0, 12.0, 24.0), (-0.95, 0.35, 0.10), 39.0, 9.0))), ("Reap3", dict(pose=P(lean=12, look=-10), flap=-0.15, reach=0.2, high=1.0, pen=((14.0, 10.0, 24.0), (0.95, 0.35, 0.10), 39.0, 9.0))),
         ("Write0", dict(pose=P(lean=16), flap=0.55, reach=-0.55, pen=((8.0, 14.0, 17.0), (0.30, -0.22, 1.0), 31.0, 18.5))), ("Write1", dict(pose=P(lean=16), flap=0.20, reach=-0.55, pen=((8.0, 14.0, 17.0), (0.36, -0.22, 1.0), 31.0, 18.5))),
         ("Fold", dict(spread=0.0, pen=((8.0, 11.0, 27.0), (0.06, -0.05, 1.0)))), ("Burst", dict(pose=P(lean=-4), flap=0.98, reach=-0.1, high=4.0, under=0.45, pen=((13.0, 5.0, 40.0), (0.28, 0.0, 1.0)))),
         ("Sweep0", dict(pose=P(lean=-9), flap=0.95, reach=-0.35, high=2.0, pen=BACK)), ("Sweep1", dict(pose=P(lean=16), flap=0.30, reach=0.9, high=1.0, pen=BACK)), ("Sweep2", dict(pose=P(lean=20, nod=10), spread=0.62, flap=-0.65, reach=1.3, pen=BACK)),
         ("Throw0", dict(pose=P(lean=-6), spread=0.75, flap=0.6, reach=-0.8, high=2.0, pen=UP)), ("Throw1", dict(pose=P(lean=9), flap=-0.1, reach=0.95, high=1.0, pen=((9.0, 14.0, 30.0), (0.10, -1.0, 0.25)))),
         ("Dazed0", dict(pose=P(lean=8, nod=26, tip=7), spread=0.34, flap=-0.8, open_=0.25)), ("Dazed1", dict(pose=P(lean=8, nod=22, tip=-7), spread=0.30, flap=-0.7, open_=0.25)))


def look(job):
    way, k = job; K.quick(); name, q = POSES[k]; q = dict(q); open_ = q.pop("open_", 1.0); return job, K.drawn(*K.crowned(way, **q), open_=open_)


def mark(): return hashlib.sha1(b"".join(open(os.path.join(HERE, f), "rb").read() for f in ("raven_king.py", "little_folk.py", "sculpt.py", "sculpt_quick.c", "export_king.py"))).hexdigest()


def drawn():
    path = os.path.join(SHELF, "king.pkl")
    if os.path.exists(path):
        m, kept = pickle.load(open(path, "rb"))
        if m == mark(): return kept
    jobs = [(w, k) for w in WAYS for k in range(len(POSES))]
    with multiprocessing.Pool() as pool: kept = dict(pool.imap_unordered(look, jobs, 1))
    pickle.dump((mark(), kept), open(path, "wb")); return kept


def main():
    k = drawn(); him = X.packed([k[w, n] for w in WAYS for n in range(len(POSES))])
    lines = ["// The Stranger's second form (decision 0152), packed as the first is (StrangerPictures.cs unpacks both). Written by tools/mockups/export_king.py from its sculptures (tools/mockups/raven_king.py). Never edited by hand.", "", "namespace Game.Art;", "", "static class KingDrawings", "{",
             "    /// <summary>How many poses of his there are from each side.</summary>", "    public const int Poses = %d;" % len(POSES), "", '    public static ReadOnlySpan<byte> Him => "%s"u8;' % him, "}", ""]
    path = os.path.join(ROOT, "src/Game.Client/Art/KingDrawings.g.cs"); open(path, "w", newline="\n").write("\n".join(lines)); print(len(k), "pictures,", os.path.getsize(path) // 1024, "KB")
    if len(sys.argv) > 1:
        cw, ch, across = 132, 116, 7; rows = (len(POSES) + across - 1) // across; im = np.zeros((4 * rows * ch, across * cw, 3), np.uint8); im[:] = (62, 44, 56)
        for w, way in enumerate(WAYS):
            for n in range(len(POSES)):
                x, y = (n % across) * cw + cw // 2, (w * rows + n // across) * ch + ch - 14
                for (r, c), t in k[way, n].items():
                    if 0 <= y + r < im.shape[0] and 0 <= x + c < im.shape[1]: im[y + r, x + c] = t
        Image.fromarray(im).resize((im.shape[1] * 2, im.shape[0] * 2), Image.NEAREST).save(sys.argv[1])


if __name__ == "__main__": main()
