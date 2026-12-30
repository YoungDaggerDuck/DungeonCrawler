# The explorer in any pose, kept once made; and where their fists are, as they are seen.
import math
import os
import pickle
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(os.path.dirname(HERE))); sys.path[:0] = [HERE, os.path.dirname(HERE)]
import numpy as np, explorer as X, little_folk as LF, sculpt as SC
from little_folk import Pose, DEEP
PATH = os.path.join(ROOT, 'build', 'sculpt', 'figs.pkl'); KEPT = pickle.load(open(PATH, 'rb')) if os.path.exists(PATH) else {}; NEW = [0]; S = X.SCALE
def save():
    if NEW[0]: pickle.dump(KEPT, open(PATH, 'wb')); NEW[0] = 0
def figure(way, **pose):
    """The explorer so: (picture, where their feet are in it, x and y, where each fist is: {-1 or 1: (x, y, how near)})."""
    key = (way, repr(sorted((k, repr(v)) for k, v in pose.items())))
    if key not in KEPT:
        o, d = X.explorer(way, Pose(**pose)); q = o.draw(d); ys = [int(k[0]) for k in q]; xs = [int(k[1]) for k in q]; y0, x0 = min(ys), min(xs); im = np.zeros((max(ys) - y0 + 1, max(xs) - x0 + 1, 4), np.uint8)
        for (r, c), v in q.items(): im[int(r) - y0, int(c) - x0, :3] = v; im[int(r) - y0, int(c) - x0, 3] = 255
        fists = {}
        for k in o.palms: w = o.wrist(k)((k * 7.5, 4.9, 5.0)); r, c = SC.place(w); fists[k] = (int(c), int(r), float(w[1]) / S)
        KEPT[key] = (im, -x0, -y0, fists); NEW[0] += 1
        if NEW[0] > 40: save()
    return KEPT[key]
def seen(x, y, near): return ("seen", (x * S, y * S, near * S))
