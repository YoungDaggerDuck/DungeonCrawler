# The fox of the shrine, drawn again with care (the owner, 23 December 2026: "A few things seem like they went a little too fast! E.g., the fox"). One body, one skin (solid.py): a deep chest, a narrow waist, a long brush of a tail, a broad head with great ears and a fine nose; its face is set on by hand, where the eyes would be seen. It can look any way,
# sit, stand and walk, and is made in two stuffs: granite, for the two that sit before the shrine, and light.
#
#   python3 -W ignore tools/mockups/fox.py out.png

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import Vox, lumps, mix, together  # noqa: E402
from kit import Sheet, hexc, ramp  # noqa: E402
from solid import F, egg, join, limbs, seen  # noqa: E402

GRANITE = ramp("#443f55", "#5e586e", "#7b7488", "#9a93a3", "#b8b1bc", "#d6d0d4", "#f1ede9")
LIGHT = ramp("#3c54b0", "#5676d0", "#7aa0e8", "#a2c8f6", "#c8e6fd", "#e9f8ff", "#ffffff")
RED = ramp("#4a1a2c", "#6e2131", "#9a2f37", "#c34540", "#df6651", "#f39070", "#ffc49e")
SEA = np.pi * 2


def bones(pose="sit", k=0.0, look=0.0, wag=0.0, side=1, up_=False):
    """
    Where everything is, forward, aside and up from under its middle: a list of (limbs or eggs), by name. `k` where it is in its step, 0 to 1; `look` how far its head is turned aside; `wag` where the tail is. Sitting, its tail lies round its feet on the `side` given, or stands up beside it (`up_`).
    """
    B = {}
    if pose == "sit":
        B["body"] = [("l", [(-3.6, 0, 5.0, 5.0), (-1.4, 0, 9.0, 4.7), (1.8, 0, 13.4, 3.9), (3.6, 0, 17.0, 3.0)], 2.5)]; B["ruff"] = [("e", (3.9, 0, 12.6), (3.0, 3.0, 4.6)), ("e", (4.2, 0, 16.2), (2.8, 3.3, 3.0))]
        for s in (-1, 1): B["thigh%d" % s] = [("e", (-1.8, 3.2 * s, 4.7), (4.8, 2.7, 4.4))]; B["leg%d" % s] = [("l", [(3.0, 1.9 * s, 11, 2.2), (4.6, 1.9 * s, 5.4, 1.45), (4.9, 1.9 * s, 1.5, 1.25)], 1.0)]; B["foot%d" % s] = [("e", (5.8, 1.9 * s, 0.9), (2.0, 1.4, 1.2)), ("l", [(-0.8, 4.4 * s, 1.1, 1.3), (3.0, 4.3 * s, 1.0, 1.2)], 1.0)]
        q = side; B["tail"] = [("l", [(-6.4, 0.6 * q, 3.0, 2.0), (-8.6, 4.4 * q, 4.4, 3.0), (-8.4, 8.6 * q, 9.0, 3.9), (-6.6, 10.4 * q + wag, 14.4, 3.7), (-5.6, 9.6 * q + 1.6 * wag, 18.4, 2.5)], 2.5)] if up_ else [("l", [(-6.4, 0.8 * q, 2.6, 2.0), (-7.0, 5.0 * q, 2.7, 2.7), (-2.4, 8.4 * q, 3.0, 3.1), (3.4, 8.0 * q, 2.8, 2.8)], 2.2)]; B["tip"] = [("l", [(-5.6, 9.4 * q + 1.6 * wag, 19.0, 2.2), (-7.0, 7.6 * q + 2.2 * wag, 22.6, 0.7)], 1.5)] if up_ else [("l", [(4.2, 7.8 * q, 2.7, 2.5), (8.4, 5.4 * q + 0.4 * wag, 2.2, 0.8)], 1.5)]; neck, hx, hz = (3.6, 0, 17.4), 5.6, 21.6
    else:
        up = 0.5 * np.cos(2 * SEA * k) if pose == "walk" else 0.0; z = 10.4 + up
        B["body"] = [("l", [(-6.0, 0, z - 0.2, 3.5), (-1.0, 0, z + 0.3, 3.1), (4.6, 0, z + 0.2, 3.9), (7.4, 0, z + 2.6, 3.1)], 2.5)]; B["ruff"] = [("e", (7.6, 0, z + 0.4), (2.6, 2.9, 3.4))]
        for s in (-1, 1):
            q = SEA * (k + (0.0 if s > 0 else 0.5)); step = np.sin(q) if pose == "walk" else (0.12 if s > 0 else -0.35); lift = 1.8 * max(0.0, np.cos(q)) if pose == "walk" else 0.0
            B["leg%d" % s] = [("l", [(5.2, 2.0 * s, z - 0.6, 2.2), (5.2 + 1.3 * step + 0.3 * lift, 2.0 * s, 5.2 + 0.25 * lift, 1.35), (5.2 + 3.7 * step, 2.0 * s, 1.4 + 0.7 * lift, 1.15)], 1.0)]; B["foot%d" % s] = [("e", (6.1 + 3.7 * step, 2.0 * s, 0.9 + 0.7 * lift), (1.7, 1.2, 1.1))]
            q = SEA * (k + (0.5 if s > 0 else 0.0) + 0.06); step = np.sin(q) if pose == "walk" else (-0.3 if s > 0 else 0.25); lift = 1.7 * max(0.0, np.cos(q)) if pose == "walk" else 0.0
            B["thigh%d" % s] = [("l", [(-5.4, 1.9 * s, z - 0.6, 3.1), (-4.9 + 1.4 * step, 2.1 * s, 6.4 + 0.2 * lift, 2.0), (-7.0 + 2.4 * step, 2.1 * s, 3.8 + 0.5 * lift, 1.15), (-6.0 + 3.6 * step, 2.1 * s, 1.3 + 0.7 * lift, 1.1)], 1.2)]; B["foot%d" % (2 * s)] = [("e", (-5.2 + 3.6 * step, 2.1 * s, 0.9 + 0.7 * lift), (1.7, 1.2, 1.1))]
        w = wag; B["tail"] = [("l", [(-8.8, 0, z + 0.4, 1.8), (-12.4, 0.5 * w, z + 0.9, 3.0), (-17.0, 1.4 * w, z + 0.4, 3.7), (-21.6, 2.6 * w, z - 0.6, 2.9)], 2.2)]; B["tip"] = [("l", [(-22.4, 2.8 * w, z - 0.7, 2.5), (-26.6, 3.8 * w, z - 0.9, 0.5)], 1.5)]; neck, hx, hz = (7.4, 0, z + 2.8), 11.0, z + 6.2
    c, s_ = np.cos(look), np.sin(look); H = lambda f, a, u: (hx + f * c - a * s_, f * s_ + a * c, hz + u); r = lambda p, q: (*p, q)
    B["neck"] = [("l", [(*neck, 3.0), r(H(-1.0, 0, -1.0), 3.2)], 1.5)]; B["head"] = [("l", [r(H(-0.8, 0, 0.3), 4.2), r(H(1.2, 0, 0.0), 3.8)], 2.0)]; B["cheek"] = [("l", [r(H(0.4, 2.6, -1.5), 2.2), r(H(-0.8, 4.1, -2.2), 0.9)], 1.0), ("l", [r(H(0.4, -2.6, -1.5), 2.2), r(H(-0.8, -4.1, -2.2), 0.9)], 1.0)]; B["nose"] = [("l", [r(H(3.0, 0, -0.9), 2.5), r(H(5.4, 0, -1.5), 1.7), r(H(7.4, 0, -1.8), 0.95)], 1.2)]
    B["ear1"], B["ear-1"] = [[("l", [r(H(-0.8, 2.5 * s, 2.4), 2.5), r(H(-1.0, 3.0 * s, 4.6), 1.65), r(H(-1.2, 3.5 * s, 7.0), 0.7)], 0.8)] for s in (1, -1)]; B["face"] = dict(eyes=[H(3.5, 2.15 * s, 0.7) for s in (1, -1)], nose=H(8.3, 0, -1.5), mid=H(0, 0, 0)); return B


SIZE = 0.92


def body(way, pose="sit", k=0.0, look=0.0, wag=0.0, up=0.0, side=1, up_=False):
    """Its skin, looking `way` round (0 east, a quarter of a turn south, toward us), and where on it what is."""
    B = bones(pose, k, look, wag, side, up_); c, s = np.cos(way), np.sin(way); T = lambda x, y, z: ((x * c + y / 0.88 * s) / SIZE, (-x * s + y / 0.88 * c) / SIZE, (z - up) / SIZE)
    def one(p, parts):
        d = None
        for q in parts: e = limbs(p, q[1], q[2]) if q[0] == "l" else egg(p, q[1], q[2]); d = e if d is None else join(d, e, 1.6)
        return d
    K = (("body", 0), ("ruff", 2.2), ("neck", 2.2), ("thigh1", 1.6), ("thigh-1", 1.6), ("leg1", 1.4), ("leg-1", 1.4), ("foot1", 1.0), ("foot-1", 1.0), ("foot2", 1.0), ("foot-2", 1.0), ("tail", 1.6), ("tip", 1.2), ("head", 1.6), ("cheek", 1.4), ("nose", 1.4), ("ear1", 0.9), ("ear-1", 0.9)); K = [(n, j) for n, j in K if n in B]
    def f(x, y, z):
        p = T(x, y, z); d = one(p, B["body"])
        for n, j in K[1:]: d = join(d, one(p, B[n]), j)
        return d * SIZE
    def which(x, y, z): p = T(x, y, z); D = np.stack([one(p, B[n]) for n, _ in K]); return D.argmin(0), [n for n, _ in K]
    to = lambda q: ((q[0] * c - q[1] * s) * SIZE, (q[0] * s + q[1] * c) * 0.88 * SIZE, q[2] * SIZE + up); return f, which, B["face"], to


def fox(stuff="light", way=0.6, pose="sit", k=0.0, look=0.0, wag=0.0, shut=False, side=1, up_=False):
    """The fox, whole. Of light it is pale, deeper blue toward its feet and in its ears, white at its throat, its cheeks and the tip of its tail; of stone it is one stone."""
    f, which, face, to = body(way, pose, k, look, wag, 0.0, side, up_); light = stuff == "light"
    def dress(x, y, z, n):
        i, names = which(x, y, z); t = np.zeros(x.shape, F); part = lambda *q: np.isin(i, [names.index(a) for a in q if a in names])
        if light: t += 1.15; t += 0.75 * part("ruff", "cheek", "tip", "nose") - 0.55 * part("ear1", "ear-1") - 0.9 * np.clip(1 - z / 7.0, 0, 1) + 0.30 * part("tail")
        else: t += 1.05 + 0.45 * part("ruff", "cheek", "tip", "nose") - 0.45 * part("ear1", "ear-1") - 0.35 * part("leg1", "leg-1", "thigh1", "thigh-1")
        return t
    s = seen(f, 62, 24, 14, 36, LIGHT if light else GRANITE, dress, fine=4, sun=2.6, close=1.2, cast=not light); w, oy = s.on.shape[1], s.oy
    def at(q): x, y, z = to(q); return int(np.floor(x + w / 2)), int(np.floor(y - z + oy)), y
    dark = np.asarray(hexc("#27387e") if light else hexc("#4d475b"), F); eyes = []
    for q in face["eyes"]:
        a, b, y = at(q)
        if 0 <= b < s.on.shape[0] and 0 <= a < w and s.on[b:b + 2, a - 1:a + 2].all() and s.near[b, a] < y + 1.7: eyes.append((a, b))
    mid = np.mean([a for a, _ in eyes]) if len(eyes) > 1 else at(face["mid"])[0]
    for a, b in eyes:                                                           # an eye is two pixels high; shut it is a line that turns up at its ends
        if shut or not light:
            for d in (0, 1) if a > mid else (0, -1):
                if s.on[b + 1, a + d]: s.rgb[b + 1, a + d] = dark
        else:
            for j in (0, 1):
                if s.on[b + j, a]: s.rgb[b + j, a] = dark
    a, b, y = at(face["nose"])
    for d in (0, 1) if abs(np.cos(way + look)) < 0.75 else (0,):
        for j in (0, 1):
            for e in (0, -1):
                if j == 0 and 0 <= b < s.on.shape[0] and s.on[b, a + d + e] and s.near[b, a + d + e] < y + 1.5: s.rgb[b, a + d + e] = dark; break
    s.near = None
    if light: g = Sheet(w, s.on.shape[0], s.ox, s.oy); g.on[:], g.rgb[:] = s.on, s.rgb; s.glow = g
    return s


def statue(side=1):
    """One of the two that sit before the shrine and look at one another over the way, its tail round its feet, a bib of red cloth at its throat; `side` 1 looks east, -1 west."""
    v = Vox(32, 22, 12); v.add(v.box(-12, 12, -16, 0, 0, 2.6), GRANITE, tone=-0.9, soft=0.4, tex=lumps(4, 0.5, 6)); v.add(v.box(-10.4, 10.4, -14.6, -1.4, 2.6, 7.4), GRANITE, tone=-0.9, soft=0.4, tex=mix(lumps(4, 0.6, 7), lambda X, Y, Z, top: np.where(~top & (np.abs(Z - 5) < 0.6) & (np.abs(X) < 7), -0.9, 0)))
    p = v.sheet(); way = 0.42 if side > 0 else np.pi - 0.42; q = dict(side=side); s = fox("stone", way, "sit", **q); to = body(way, "sit", **q)[3]; x, y, z = to((4.4, 0, 13.6)); yy, xx = np.nonzero(s.on); u, r = (xx - s.ox + 0.5 - x) * side, yy - s.oy + 0.5 - (y - z); m = (u > -4.4 + 0.45 * r) & (u < 5) & (r > -1.6 + 0.10 * u) & (r < 4.4 - 0.10 * u * u)
    for i, j, d, e in zip(yy[m], xx[m], u[m], r[m]): s.rgb[i, j] = np.asarray(RED[int(np.clip(round(3.4 - 0.30 * d * side - 0.28 * e + (1.0 if e < -0.2 else 0)), 1, 5))], F)
    y0 = -7; s0, s.cast = s.cast, None; o = together((p, 0, 0), (s, -2 * side, y0 - 7)); c = p.cast; h_, w_ = o.on.shape; m = np.zeros((h_ + 20, w_ + 26), bool); a, b = o.oy - p.oy, o.ox - p.ox; m[a:a + c.shape[0], b:b + c.shape[1]] |= c[:m.shape[0] - a, :m.shape[1] - b]; ys, xs = np.nonzero(s0); ys, xs = ys - s.oy + o.oy + y0 + 2, xs - s.ox + o.ox + 4 - 2 * side; ok = (ys >= 0) & (ys < m.shape[0]) & (xs >= 0) & (xs < m.shape[1]); m[ys[ok], xs[ok]] = True; o.cast = m; o.glow = None; return o


if __name__ == "__main__":
    from PIL import Image
    from blushgrove_stress import DAY, FRONT, ground, lay
    W, H = 330, 176; put = [(FRONT, 14, 56), (statue(1), 48, 56), (statue(-1), 90, 56)] + [(fox("light", w, "sit", wag=0.3, shut=q, side=1 if w < 1.5 else -1), 134 + 42 * j, 54) for j, (w, q) in enumerate(((0.35, False), (0.35, True), (np.pi - 0.35, False), (1.2, False)))]
    put += [(fox("light", 0.12, "walk", j / 8.0, wag=0.6 * np.sin(j * np.pi / 4)), 30 + 40 * j, 108) for j in range(8)] + [(fox("light", np.pi / 2 - 0.2, "walk", j / 8.0), 24 + 26 * j, 160) for j in (0, 2, 4, 6)] + [(fox("light", -np.pi / 2 + 0.3, "walk", 0.2), 206, 160), (fox("light", np.pi - 0.1, "stand", look=-1.0), 246, 160), (fox("light", 0.0, "stand", look=1.0), 294, 160)]
    im = lay(ground(W, H), np.ones((H, W, 3), F) * DAY, put); Image.fromarray(im.astype(np.uint8)).resize((W * 6, H * 6), 0).save(sys.argv[1])
