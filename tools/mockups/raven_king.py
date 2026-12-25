"""
What the Stranger is when he has had enough of being the Stranger: the second form of his fight (the owner, 25 December 2026: "Really good boss fight! Keep all existing - add a second harder phase and more different attacks here! He should be quite a bit more difficult!!"). The same skull, the same cloak and the same two coals of eyes, half as large again; a second pair of wings under the first, and in the feathers of all four other eyes, cold ones, that open; a crown of black horn; and in a long pale hand the quill he writes with, as tall as he is.

Sculpted as the little folk are (little_folk.py, sculpt.py); export_stranger.py draws him from four sides in every pose of the fight.
"""
import ctypes
import math
import os
import subprocess
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import little_folk as L  # noqa: E402
from little_folk import CUT, GLOOM, RAVENS, One, ramp  # noqa: E402

def quick():
    """The sculptor's core for a figure of very many rounds (sculpt_quick.c): the same pictures in a tenth of the time."""
    src = os.path.join(L.S.HERE, "sculpt_quick.c"); lib = os.path.join(os.path.dirname(L.S.LIB), "libquick.so")
    if not os.path.exists(lib) or os.path.getmtime(lib) < os.path.getmtime(src): os.makedirs(os.path.dirname(lib), exist_ok=True); subprocess.run(["gcc", "-O3", "-march=native", "-ffast-math", "-shared", "-fPIC", "-o", lib, src, "-lm"], check=True)
    c = ctypes.CDLL(lib); c.hide.argtypes, c.look.argtypes = L.S.C.hide.argtypes, L.S.C.look.argtypes; L.S.C = c


BIG = dict(canvas=(176, 196, 128, 98)); P = L.Pose
COLD = ("#f4fbff", "#9fc8ff", "#4f7cf0"); WARM = ("#fff6c0", "#ffc84e", "#ffb040", "#e07a2c")
BONE = ramp("544a62 7a7086 a39aa8 c6bebf dfd9ca f1ecda fbf7ea"); DARK = ramp("1c1630 1e1834 221b3a 262042 2b254a 302a52 36305a"); PALE = ramp("6e6c8c 918fac b2b1c8 cfcfdd e6e6ee f4f4f8 fafafc"); HORN = ramp("211c38 2b2548 3a335e 4d4577 675f96 8d86b8 c2bde0")
VANE = ramp("4a4c78 6a6f9c 9298bc bcc2d8 dce0ea f2f3f4 ffffff"); NIB = ramp("5a3a22 7e5328 a87434 d09a44 ecc062 fadf94 fff6d0")
SEEN = dict(front=(-1, 1), side=(-1,), west=(1,), back=())


def quill(o, hand, way, long=33.0, short=15.0):
    """The quill in his hand: `hand` where he holds it, `way` to where its feather points; its nib is at the other end."""
    s, b = o.s, o.body; h, d = np.array(hand, float), L.unit(np.array(way, float)); A = o.body.A; side = A.T @ L.unit(np.cross(A @ d, np.array((0.0, -1.0, -0.64)))); tip, end = h - d * short, h + d * long
    s.group(b, 0.3); s.limb((*(h - d * (short - 4.6)), 0.95), (*end, 0.55), "bone", tone=0.7); s.limb((*tip, 0.25), (*(h - d * (short - 5.4)), 1.35), "nib", tone=0.5)
    for k in range(13):                                                                                             # the vane: barbs that sweep up to its end from both sides of the shaft, one side broader; split where it is worn
        v = k / 12; at = h + d * (6.0 + (long - 7.0) * v); broad = 6.6 * math.sin(math.pi * (0.16 + 0.80 * v)) ** 0.8
        for e, m in ((1, 1.0), (-1, 0.62)):
            if (k, e) in ((4, 1), (8, -1)): continue
            q = at + side * e * broad * m + d * (5.2 + 1.4 * m); s.bent((*(at - d * 0.6), 1.05), (*(at + side * e * broad * m * 0.55 + d * 1.8), 1.25), (*q, 0.35), "vane", tone=(0.55 if e > 0 else -0.45) + (0.35 if k % 2 else 0.0))
    s.group(b, 0.4); [s.egg(tuple(h + side * 0.6 + d * (1.5 * q - 1.5) + np.array((0, 0.9, 0))), (1.7, 1.25, 1.05), "pale", tone=0.5 - 0.25 * q) for q in range(3)]


def crowned(way="front", pose=None, spread=1.0, flap=0.0, reach=0.0, high=0.0, pen=None, open_=1.0, under=None):
    """
    spread: how far his wings are out (0: about him); flap: how far up they are; reach: how far they are thrown forward; high: how far he is off the floor; pen: (hand, way) of his quill, or none seen; open_: how many of the eyes in his feathers are open, 0 to 1; under: how far up the lower pair is, if not as the upper.
    """
    u = high; o = One(way, (0, 6.0, 38.0 + u), pose=pose, size=1.10, big=1.12, nod=-8); s, b, h_, n_ = o.s, o.body, o.head, o.neck; o.glows = 0.16; e = spread; low = flap * 0.55 - 0.22 if under is None else under
    folds = lambda p, n, a: -1.1 * np.clip((30 + u - p[:, 2]) / 26, 0, 1) * (np.sin(np.arctan2(p[:, 0], p[:, 1]) * 9 + 0.16 * p[:, 2]) > 0.25)
    s.group(b, 3.4); s.turned((0, 0, 0), [(3.0 + u, 10.6), (7.0 + u, 9.6), (14.0 + u, 7.4), (23.0 + u, 6.6), (30.0 + u, 8.2), (35.0 + u, 5.6)], "cloak", tone=-0.2, tex=folds)
    for k in range(11): a = math.radians(360 / 11 * k + 9); l = 4.0 + 4.6 * ((k * 4) % 3) / 2; s.bent((8.8 * math.sin(a), 8.0 * math.cos(a), 7.0 + u, 2.7), (11.0 * math.sin(a), 9.8 * math.cos(a), 3.6 + u, 2.0), (13.6 * math.sin(a + 0.2), 11.8 * math.cos(a + 0.2), 4.4 + u - l, 0.25), "cloak", tone=-0.3 - 0.5 * (k % 2), k=1.2)
    places = []
    for x in (-1, 1):
        for pair, (rise, wide, lift, long, f) in enumerate(((21.0, 11.6, 4.6, 0.86, low), (32.0, 13.4, 20.0, 1.16, flap))):                    # the lower wings, and the upper before them
            A = np.array((x * 4.4, -1.6 + 1.8 * pair, rise + u)); back_ = -2.2 * (1 - pair)
            W_ = np.array((x * (9.6 + wide * 0.72 * e), 7.0 * reach + 3.4 * (1 - e) + back_, rise - 7.0 + (7.0 + lift * 0.55) * e + 8.0 * f + u)); F_ = W_ + np.array((x * (-4.2 + (9.0 + 6.4 * pair) * e), 3.0 * reach + 4.4 * (1 - e), -5.6 * (1 - e) + (0.8 * pair - 2.6 * (1 - pair)) * e + 3.4 * f)); down = lambda t: np.array((x * math.sin(t), 0.16 * reach, -math.cos(t)))
            s.group(b, 0.3); n = 9 if pair else 7
            for k in range(n):                                                                                     # the long ones, their ends apart like fingers
                v = k / (n - 1); t = math.radians(6 + (12 + 74 * v) * e + 26 * f * v); l = (14.0 + 6.4 * math.sin(math.pi * (0.35 + 0.5 * v))) * (0.82 + 0.18 * e) * long; p0 = W_ + (F_ - W_) * v; d = down(t); p1, p2 = p0 + d * l * 0.55, p0 + d * l + np.array((x * 1.4 * v * e, 0, 1.2 * v * e)); s.bent((*p0, 2.0), (p1[0], p1[1] - 0.4, p1[2], 1.85), (p2[0], p2[1] - 0.6, p2[2], 0.35), "feather", tone=-0.8 + (0.55 if k % 2 else 0.0) + 0.5 * v - 0.5 * (1 - pair))
            for k in range(6):                                                                                     # those along the arm
                v = (k + 0.4) / 6; t = math.radians(2 + 14 * v * e); l = (10.4 + 3.0 * v) * long; p0 = A + (W_ - A) * v; d = down(t); p1, p2 = p0 + d * l * 0.55, p0 + d * l; s.bent((*p0, 2.1), (p1[0], p1[1] - 0.2, p1[2], 2.0), (p2[0], p2[1] - 0.4, p2[2], 0.6), "feather", tone=-0.7 + (0.5 if k % 2 else 0.0) - 0.5 * (1 - pair))
            for k in range(11):                                                                                    # a row over the roots of both
                v = (k + 0.5) / 11; p0 = A + (W_ - A) * v / 0.62 if v < 0.62 else W_ + (F_ - W_) * (v - 0.62) / 0.38; t = math.radians(4 + (8 if v < 0.62 else 12 + 62 * (v - 0.62) / 0.38) * e); d = down(t); p2 = p0 + d * (6.4 + 1.6 * (k % 2)) * long; s.limb((p0[0], p0[1] + 1.4, p0[2], 1.8), (p2[0], p2[1] + 1.0, p2[2], 0.95), "feather", tone=0.6 + (0.45 if k % 2 else 0.0) - 0.4 * (1 - pair))
            s.group(b, 2.6); s.bent((*A, 3.8), (*((A + W_) / 2 + np.array((0, 1.0, 1.6))), 2.8), (*W_, 2.1), "feather", tone=1.3 - 0.5 * (1 - pair)).limb((*W_, 2.1), (*F_, 0.9), "feather", tone=1.6 - 0.5 * (1 - pair))
            for k, v in enumerate((0.34, 0.68, 1.0) if pair else (0.45, 0.92)):                                      # and where the eyes in them are: over the roots, one after the other
                p0 = A + (W_ - A) * v / 0.75 if v < 0.75 else W_ + (F_ - W_) * (v - 0.75) / 0.40; places.append((x, tuple(p0 + down(math.radians(4 + 30 * v * e)) * 4.6 * long + np.array((0, 2.6, 0)))))
    s.group(b, 0.35); [s.egg((r * math.sin(math.radians(a + q)), 0.4 + (r - 0.6) * math.cos(math.radians(a + q)), z + u), (2.0, 1.0, l), "feather", tone=(0.8 if k % 2 else 0.0) + t_, yaw=a + q, pitch=-26) for r, z, l, q, t_ in ((10.0, 28.8, 4.4, 11, -0.5), (8.8, 33.0, 4.0, 0, 0.3)) for k, a in enumerate(range(-156, 157, 24))]
    # the hood behind the skull; the skull; the crown on it
    s.group(h_, 1.8); s.egg((0, -2.6, 0.6), (7.2, 6.2, 7.2), "cloak", tone=-0.4).egg((0, 5.0, 0.2), (6.2, 5.6, 6.8), "cloak", op=CUT, k=0.8)
    s.group(h_, 1.4); s.egg((0, 1.2, 1.4), (5.7, 5.6, 5.5), "bone").bent((0, 5.6, -0.4, 3.1), (0, 10.4, -1.2, 2.2), (0, 14.2, -6.6, 0.4), "bone", tone=0.4); [s.egg((x * 2.9, 6.2, 1.2), (2.1, 2.3, 2.0), "bone", op=CUT, k=0.4) for x in (-1, 1)]; s.group(h_, 0.2); [s.egg((x * 2.9, 4.4, 1.2), (2.1, 1.4, 2.0), "dark") for x in (-1, 1)]
    s.group(h_, 0.5)
    for x, l, a in ((-1, 15.0, 0.62), (1, 15.0, 0.62), (-1, 11.5, 1.30), (1, 11.5, 1.30), (0, 12.5, 0.0)):
        r0 = np.array((x * 4.0 * a / 0.9 if x else 0.0, 1.6 - 2.2 * a, 5.4 - 1.3 * a)); out = np.array((x * (0.34 + 0.52 * a), -0.30, 1.0)); s.bent((*r0, 1.55), (*(r0 + out * l * 0.55 + np.array((x * 1.6, 0, 0))), 1.15), (*(r0 + out * l + np.array((-x * 1.4, 1.2, 0))), 0.25), "horn", tone=0.5)
    s.group(h_, 0.4)                                                                                                 # small feathers down the back of the hood
    for j, (z, r, l) in enumerate(((4.6, 5.2, 2.6), (1.4, 7.0, 2.9), (-2.0, 7.2, 3.1))):
        for k in range(7): a = math.radians(-78 + 26 * k + (13 if j % 2 else 0)); s.egg((r * math.sin(a), -2.4 - (r - 0.4) * math.cos(a) * 0.92, z), (1.9, 0.9, l), "feather", tone=(0.5 if (j + k) % 2 else -0.3), yaw=-math.degrees(a), pitch=16)
    if pen: quill(o, *pen)
    [o.at(h_, (x * a, 6.2, z), c) for x in SEEN[way] for (a, z), c in zip(((3.1, 1.8), (2.2, 1.8), (3.1, 0.8), (2.2, 0.8)), WARM)]; o.lit = [h_((x * 2.8, 6.4, 1.2)) for x in SEEN[way]]
    o.eyes_ = places if way != "back" else []; return o, dict(cloak=GLOOM, feather=RAVENS, bone=BONE, dark=DARK, pale=PALE, horn=HORN, vane=VANE, nib=NIB)


def drawn(o, dress, open_=1.0):
    """The picture of him, and the eyes in his feathers laid on it: each two pixels, a white one and a blue, its lid under it; those that are shut are a line."""
    im = dict(o.draw(dress, **BIG)); feathers = {tuple(int(v) for v in t) for t in RAVENS}
    for n, (x, p) in enumerate(getattr(o, "eyes_", ())):
        q = o.body(p); c, r = int(round(q[0])), int(round(L.DEEP * q[1] - q[2]))
        at = next(((r + dr, c + dc) for dr, dc in ((0, 0), (-1, 0), (1, 0), (0, -x), (0, x), (-1, x), (1, x)) if all(tuple(int(v) for v in im.get((r + dr, c + dc + i), (0, 0, 0))) in feathers for i in (0, 1))), None)
        if at is None: continue
        r, c = at; shut = (n * 5 % 10) / 10 >= open_
        hexed = lambda s: tuple(int(s[i:i + 2], 16) for i in (1, 3, 5))
        if shut: im[r, c] = im[r, c + 1] = tuple(int(v) for v in RAVENS[0]); continue
        a, b_ = (COLD[0], COLD[1]) if x < 0 else (COLD[1], COLD[0]); im[r, c], im[r, c + 1] = hexed(a), hexed(b_)
        for i in (0, 1):
            if (r + 1, c + i) in im: im[r + 1, c + i] = hexed(COLD[2])
            if (r - 1, c + i) in im: im[r - 1, c + i] = tuple(int(v) for v in RAVENS[0])
    return im


HELD = ((13.4, 9.6, 27.0), (0.30, -0.10, 1.0))
if __name__ == "__main__":
    from PIL import Image
    import time
    quick()
    t = time.time(); jobs = [(w, dict(flap=f, high=2.0, pen=HELD)) for f in (0.34, -0.2) for w in ("front", "side", "back")]; cw, ch = 150, 130; im = np.zeros((ch * 2, cw * 3, 3), np.uint8); im[:] = (62, 44, 56)
    for n, (w, k) in enumerate(jobs):
        for (y, x), c in drawn(*crowned(w, **k)).items():
            Y, X = (n // 3) * ch + ch - 24 + y, (n % 3) * cw + cw // 2 + x
            if 0 <= Y < im.shape[0] and 0 <= X < im.shape[1]: im[Y, X] = c
    out = sys.argv[1] if len(sys.argv) > 1 else "/tmp/probe/king.png"; Image.fromarray(im).resize((im.shape[1] * 4, im.shape[0] * 4), 0).save(out); print(out, round(time.time() - t, 1), "s")
