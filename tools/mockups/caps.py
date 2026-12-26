# Giant caps (23 December 2026, milestone 20; second round, after the owner: "be strict with yourself ... perfect the artstyle in line with our game"). The first were shiny balls in three
# sweet colours. These are drawn as the game draws its own small mushrooms and glowcaps, only larger:
#
#   - a cap is low and broad, flat along its foot, two thirds as high as it is wide, on a short thick stalk;
#   - it is dark. Four flat tones make it (its edge, its shade to the right and below, its body, its lit shoulder), with no grain and no gloss;
#   - its spots are few, in one paler tone, large on its crown and small toward its edge, and only on top;
#   - its light comes from under it: a thin band of gills shines, and falls on the stalk and on the ground. What is bright on the screen is the ground round it and not the cap.
#
# Two kinds: teal, the glowcap's own colours, as tall as a young tree; and amber, the amber cap's, knee high, which throw whoever steps on them.

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import Canvas, shifted, tidy  # noqa: E402
from kit import h, ramp  # noqa: E402

#            edge       shade      body       shoulder   spot       gills      a glint
CAPS = {
    "teal": ramp("#143638", "#1d4b4a", "#29645d", "#378072", "#62cfae", "#a6f2d6", "#eafff4"),
    "amber": ramp("#4a1f1c", "#74301e", "#a34a20", "#cc6c26", "#f4b04a", "#ffd97a", "#fff3c4"),
}
STALK = ramp("#4a3f4c", "#7a6c74", "#a39794", "#d3c6b4", "#f1e8d6")
LIGHTS = {"teal": (0.34, 1.00, 0.80), "amber": (1.18, 0.68, 0.26)}


def cap(kind="teal", wide=42, stalk=17, seed=0, glow=1.0, press=0.0, bend=0.0):
    """`wide` across, on a stalk `stalk` high to its gills; `press` how far it is squashed (below 0 it stretches), `bend` how many pixels its top leans."""
    T = CAPS[kind]
    st = max(1, stalk * (1 - 0.7 * press))
    w = wide / 2 * (1 + 0.12 * press)
    tall = wide * 0.62 * (1 - 0.30 * press)
    W, H = int(wide * 1.3 + abs(bend) * 2 + 10), int(st + tall + 16)
    c = Canvas(W | 1, H, W // 2, H - 6)
    up = np.clip(-c.y / (st + tall), 0, 1)
    X = c.x + 0.5 - np.round(bend * up ** 1.6)
    Y = c.y
    # the stalk: a little wider at its foot, three tones across, brightest under the gills
    s0 = max(2.6, wide * 0.15)
    half = s0 + np.where(Y > -2, 1.6, np.where(Y > -4, 0.8, 0))
    m = (np.abs(X) < half) & (Y <= 0) & (Y > -st - 4)
    c.lay(m, np.where(X < -half * 0.35, 3.2, np.where(X < half * 0.45, 2.4, 1.2)) - (Y > -2) * 0.8, STALK, 0)
    near = np.clip((-Y - st + 6) / 6, 0, 1)
    q = m & (near > 0.35) & (glow > 0.2); c.ramp[q] = c.of(T); c.tone[q] = np.where(X < half * 0.45, 4.8, 3.6)[q]; c.shine[q] = True
    # the gills: a shallow dish under the cap
    foot = -st
    dish = w * 0.30
    g = (np.abs(X) < w - 1.5) & (Y > foot - 3) & (Y < foot - 1 + dish * np.sqrt(np.clip(1 - (X / (w - 1.5)) ** 2, 0, 1)) * 0.62)
    c.lay(g, np.where(np.round(X * 0.9) % 3 == 0, 3.6, 4.6) if glow > 0.2 else 0.8, T, 0, shine=glow > 0.2)
    c.tone[g & (Y > foot + dish * 0.30)] -= 0.6
    # the cap
    k = np.clip(np.abs(X) / w, 0, 1)
    top = foot - tall * (1 - k ** 2.5) ** 0.56
    low = foot + dish * 0.40 * np.sqrt(np.clip(1 - k * k, 0, 1)) - 1.2
    m = (np.abs(X) < w) & (Y >= top) & (Y < low)
    v = (Y - top) / np.maximum(low - top, 1)
    # its planes: how far down and to the right of its shoulder a place lies
    d = 0.95 * (X / w) + 1.25 * (v - 0.30) + 0.10 * np.sin(X * 0.45 + seed)
    t = np.where(d < -0.52, 3.0, np.where(d < 0.46, 2.0, 1.0))
    c.lay(m, tidy(t.astype(np.float32), m, 8), T, 0)
    c.tone[m & ~shifted(m, 0, -1)] = 0.0
    c.tone[m & (~shifted(m, -1, 0)) & (X > 0)] = 0.0
    c.tone[m & ~shifted(m, 0, 1) & (X < w * 0.35)] = 3.0
    # its spots: one on the crown, five round it, some small ones by the edge, each foreshortened as the cap falls away
    spots = [(-0.10, 0.30, 0.17)] + [(np.cos(a) * 0.50 - 0.04, 0.36 + np.sin(a) * 0.27, 0.105 + 0.03 * h(q, seed, 3)) for q, a in enumerate(np.linspace(0, 6.28, 6)[:5] + 0.5 + h(seed, 1) * 1.2)]
    if wide < 32: spots = [(-0.12, 0.30, 0.17), (0.34, 0.34, 0.10), (-0.58, 0.52, 0.10), (0.06, 0.70, 0.09)]
    else: spots += [(x_, 0.66 + 0.10 * h(q, seed, 5), 0.06) for q, x_ in enumerate((-0.74, -0.30, 0.22, 0.70))]
    for (sx, sv, r) in spots:
        cy = np.interp(sx * w, X[0] if False else np.arange(-60, 61), foot - tall * (1 - np.clip(np.abs(np.arange(-60, 61)) / w, 0, 1) ** 2.5) ** 0.56)
        cl = foot + dish * 0.40 * np.sqrt(max(0, 1 - sx * sx)) - 1.2
        y_ = cy + sv * (cl - cy)
        rx, ry = max(1.3, r * wide * 0.72 * (1 - 0.35 * abs(sx))), max(1.0, r * wide * 0.50)
        o = m & (((X - sx * w) / rx) ** 2 + ((Y - y_) / ry) ** 2 < 1)
        far = 0.95 * sx + 1.25 * (sv - 0.30) > 0.40
        c.tone[shifted(o, 0, 1) & m & ~o] -= 0.9
        c.tone[o] = 3.2 if far else 4.0
        c.tone[o & ~shifted(o, 0, 1) & (not far) & (r > 0.1)] = 5.0
        if glow > 0.5: c.shine[o] = True
    return c.done()


if __name__ == "__main__":
    from PIL import Image
    im = np.zeros((92, 380, 3), np.float32) + np.array([62, 74, 44])
    x = 32
    for a in (dict(), dict(seed=3, wide=50, stalk=21), dict(seed=5, wide=34, stalk=13), dict(bend=12), dict(kind="amber", wide=24, stalk=5), dict(kind="amber", wide=28, stalk=6, seed=2), dict(kind="amber", wide=24, stalk=5, press=1.0), dict(glow=0.0, seed=1)):
        s, g = cap(**a); ys, xs = np.nonzero(s.on); im[ys - s.oy + 72, xs - s.ox + x] = s.rgb[ys, xs]; x += 48 if a.get("kind") != "amber" else 32
    for k, n in enumerate(("mushrooms-1", "glowcap-0", "amber-0")):
        import glob
        f = glob.glob(os.path.join("build", "shots", "sprites", n + ".*.png"))[0]; a = np.asarray(Image.open(f).convert("RGBA")); on = a[..., 3] > 128; im[84 - a.shape[0] + 6:90, 8 + k * 16:8 + k * 16 + a.shape[1]][on] = a[..., :3][on]
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((1900, 460), 0).save(sys.argv[1])
