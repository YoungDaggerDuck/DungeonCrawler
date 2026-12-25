# Portraits of the little folk, for the window one talks to them in: the same sculptures (little_folk.py), larger, cut at the chest, their eyes and mouths drawn anew at that size, in a mood.
#
#   python3 -W ignore tools/mockups/little_faces.py out.png name,name [times]

import math
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import little_folk as L  # noqa: E402
from sculpt import place_, seen  # noqa: E402

BIG = 2.7; WIDE = HIGH = 72
def mixed(a, b, k): return tuple(int(p + (q - p) * k) for p, q in zip(a, b))


def eye(kind, u, v, m, iris, lash, light):
    """What of an eye lies so far to the right of its middle and so far down, in pixels of the small figure; None: nothing. m: which eye, -1 the one to our left."""
    if kind in ("big", "shine", "glasses"):
        a, b = (1.18, 1.66) if kind == "big" else (0.86, 1.52); q = (u / a) ** 2 + (v / b) ** 2
        if q <= 1:
            if ((u + 0.36 * a) / (0.40 * a)) ** 2 + ((v + 0.62) / 0.50) ** 2 <= 1: return light
            if ((u - 0.42 * a) / 0.24) ** 2 + ((v - 0.62) / 0.26) ** 2 <= 1: return mixed(iris, (255, 255, 255), 0.62)
            if q > 0.70 or v < 0.10: return lash
            return mixed(iris, (255, 255, 255), 0.18) if v > 0.72 else iris
        if v < 0 and q <= 1.42 and abs(u) < a * 1.25: return lash
        return None
    if kind == "smile": return lash if abs(v - (-0.55 + 0.52 * u * u)) < 0.30 and abs(u) < 1.55 else None
    if kind == "shut": return lash if abs(v - (0.95 - 0.16 * u * u)) < 0.28 and abs(u) < 1.5 else None
    return None


def mouth(kind, u, v, c):
    u -= 0.5
    if kind == "mouth": return c if abs(v + 0.05 - 0.10 * u * u) < 0.25 and abs(u) < 1.2 else None
    if kind == "smile": return c if abs(v - 0.30 + 0.26 * u * u) < 0.26 and abs(u) < 1.9 else None
    if kind in ("grin", "open"):
        w, h = (1.9, 1.5) if kind == "grin" else (1.25, 1.7)
        if abs(u) < w and -0.35 < v < h * (1 - (u / w) ** 2) - 0.1: return (255, 250, 240) if kind == "grin" and v < 0.12 else mixed(c, (60, 16, 30), 0.35) if v < 0.62 else mixed(c, (236, 110, 104), 0.6)
    return None


def portrait(name, way="front", wide=WIDE, high=HIGH, big=BIG, up=0.46, **pose):
    """Somebody's portrait: a picture as rows of colours, and what of it is filled."""
    return portraits(name, [(pose.get("eyes"), pose.get("mouth"))], way, wide, high, big, up, **{k: v for k, v in pose.items() if k not in ("eyes", "mouth")})[0]


def portraits(name, moods, way="front", wide=WIDE, high=HIGH, big=BIG, up=0.46, **pose):
    """The same in several moods, (eyes, mouth) each: they are looked at once, and their faces drawn anew."""
    L.ZOOM = big
    try: o, dress = L.PEOPLE[name](way, pose=L.Pose(**pose))
    finally: L.ZOOM = 1.0
    fr, fc = place_(o.head((0, 2.0, 0))); foot = int(round(high * up - fr)); mid = int(round(wide / 2 - fc)); o.hold(); im, far = seen(o.s, dict(dress, _mug=L.WOOD, _foam=L.WHITE, _gold=L.BRASS), canvas=(wide, high, foot, mid), fine=3); bare, out = im, []
    for o.pose.eyes, o.pose.mouth in moods: im = dict(bare); out.append(_faced(o, im, far, wide, high, foot, mid, big))
    return out


def _faced(o, im, far, wide, high, foot, mid, big):
    """What is drawn on them by hand, in the mood they are in."""
    def lay(centre, reach, what):
        """Colours the pixels near a place by what they are there; only where there is somebody."""
        r0, c0 = centre
        for r in range(int(r0 - reach * big) - 1, int(r0 + reach * big) + 2):
            for c in range(int(c0 - reach * big) - 1, int(c0 + reach * big) + 2):
                if (r, c) not in im: continue
                t = what((c + 0.5 - c0) / big, (r + 0.5 - r0) / big, im[(r, c)])
                if t is not None: im[(r, c)] = t
    hx = L.hx
    for kind, x, z, r, iris, lash, light in o.marks:
        if kind == "at":
            row, col = place_(x); k = (int(row) + foot, int(col) + mid)
            if 0 <= k[0] < high and 0 <= k[1] < wide and x[1] + x[2] * L.DEEP > far[k] - 1.6 * big: lay((row, col), 0.9, lambda u, v, was: hx(iris) if u * u + v * v < 0.42 else None)
            continue
        if lash is None:
            if kind in ("mouth", "smile", "grin") and o.pose.mouth: kind = o.pose.mouth
            q = o.on(x, z, r)
            if q is None: continue
            at = (q[0], q[1]); c = hx(iris)
            if kind == "blush": lay(at, 2.4, lambda u, v, was: mixed(was, c, 0.62) if (u / 1.7) ** 2 + (v / 0.95) ** 2 < 1 else None)
            elif kind == "dot": lay(at, 0.9, lambda u, v, was: mixed(was, c, 0.8) if u * u + v * v < 0.20 else None)
            else: lay(at, 3.0, lambda u, v, was, kind=kind: mouth(kind, u, v, c))
            continue
        if o.pose.eyes: kind = o.pose.eyes
        two = [(q, m) for m in ((-1, 1) if not getattr(o, "one", 0) else (o.one,)) for q in (o.on(m * x, z, r),) if q]
        if not two: continue
        row = sum(q[0] for q, m in two) / len(two)
        for (_, col, sq), m in two:
            narrow = 1.0 if sq > 0.62 else max(0.55, sq / 0.62); lay((row, col), 2.4, lambda u, v, was: eye(kind, u / narrow, v, m, hx(iris), hx(lash), hx(light)))
            if kind == "glasses":
                def lens(u, v, was): d = math.hypot(u / narrow, (v - 1.0) * 1.05); return hx("#5a3c34") if (abs(d - 1.62) < 0.20 and v > 0.45) or (abs(v - 0.55) < 0.17 and abs(u) < 1.6 * narrow) else mixed(was, (232, 250, 244), 0.38) if d < 1.62 and v > 0.55 and was != hx(lash) else None
                lay((row, col), 2.6, lens)
    for p in getattr(o, "lit", []): r0, c0 = place_(p); lay((r0, c0), 2.0, lambda u, v, was: (255, 244, 190) if u * u + v * v < 0.42 else (255, 186, 70) if u * u + v * v < 1.0 else (222, 112, 44) if u * u + v * v < 1.55 else None)
    rgb, on = np.zeros((high, wide, 3)), np.zeros((high, wide), bool)
    for (r, c), t in im.items():
        if 0 <= r + foot < high and 0 <= c + mid < wide: rgb[r + foot, c + mid] = t; on[r + foot, c + mid] = True
    return rgb, on


if __name__ == "__main__":
    from PIL import Image
    names = sys.argv[2].split(","); k = int(sys.argv[3]) if len(sys.argv) > 3 else 5; across = min(len(names), 5); rows = (len(names) + across - 1) // across; im = np.zeros((rows * (HIGH + 4), across * (WIDE + 4), 3)); im[:] = (58, 40, 44)
    for n, who in enumerate(names):
        rgb, on = portrait(who); y, x = n // across * (HIGH + 4) + 2, n % across * (WIDE + 4) + 2; yy, xx = np.mgrid[0:HIGH, 0:WIDE]; back = np.array((92, 62, 54)) + (np.array((58, 40, 34)) * np.clip(1 - np.hypot(xx - 26, yy - 22) / 62, 0, 1)[..., None] * 1.6 // 6 * 6); im[y:y + HIGH, x:x + WIDE] = np.where(on[..., None], rgb, back)
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((im.shape[1] * k, im.shape[0] * k), 0).save(sys.argv[1])
