#!/usr/bin/env python3
"""
The house of yesterday (milestone 29, decision 0227; the owner chose it of picture 121 and film 128): all that stands in its hall, as it was and as it is, one list after the other in the same order (Content's YesterdayPlan.cs says where each stands); the fire on its hearth, burning; what fills the room beside it now; the stone the
lantern stands on, and the lantern; and the chest that is only there in its light, shut and open.

    python3 -W ignore tools/mockups/yesterday.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402

import chests as C  # noqa: E402
import newplaces as N  # noqa: E402
import taproom as T  # noqa: E402
import tavern_rooms as R  # noqa: E402
import tearoom as E  # noqa: E402
from beds import GOLD, Thing  # noqa: E402
from block import field, ramp  # noqa: E402
from kit import Sheet  # noqa: E402
from newplaces import SLATE_, box  # noqa: E402

MOSS = np.asarray(ramp("#12281f", "#1d412a", "#2f5f33", "#4a813d", "#70a54a", "#a2c95e", "#d8ee92"), float)
FRAMES = 6


def one(q): return q[0] if isinstance(q, tuple) else q


def fresh(s):
    """A sheet of its own, its lights told: what of it is flame."""
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:] = s.on; o.rgb[:] = np.asarray(s.rgb, float); o.lit = s.on & (o.rgb[..., 0] > 236) & (o.rgb[..., 0] > o.rgb[..., 2] * 1.45) & (o.rgb[..., 1] > 120); return o


def aged(s, seed=1, gone=0.42, moss=0.20, low=6):
    """The same after a hundred years: pieces of it gone, the more the higher up; grey; and moss where it can lie."""
    on = s.on.copy(); rgb = np.asarray(s.rgb, float).copy(); h, w = on.shape; yy, xx = np.mgrid[0:h, 0:w].astype(float)
    up = np.clip((s.oy - yy) / max(1, s.oy - np.nonzero(on)[0].min()), 0, 1); n = field(xx + 11 * seed, yy + 7 * seed, 9.0, seed + 20); fine = field(xx + 3 * seed, yy + 5 * seed, 3.0, seed + 40)
    keep = (n * 0.8 + fine * 0.2) > gone * (0.35 + 0.9 * up); keep |= (s.oy - yy) < low; on &= keep
    P = np.pad(on, 1); on &= ~(on & (P[:-2, 1:-1].astype(int) + P[2:, 1:-1] + P[1:-1, :-2] + P[1:-1, 2:] < 2))
    lum = (rgb @ np.array([0.3, 0.55, 0.15]))[..., None]; out = (lum * np.array([0.50, 0.55, 0.62]) + np.array([14, 14, 20])) * 0.80 + rgb * 0.14
    edge = on & ~np.pad(on, 1)[:-2, 1:-1]; mm = on & ((field(xx + 50 + seed, yy + 60, 5.0, seed + 3) + 0.30 * edge + 0.10 * (1 - up)) > 1 - moss - 0.12); k = np.clip(np.round(lum[..., 0] / 52 + 1), 1, 5).astype(int); out[mm] = MOSS[k[mm]]
    o = Sheet(w, h, s.ox, s.oy); o.on[:] = on; o.rgb[:] = np.clip(np.maximum(out, 0) + (out.max(-1, keepdims=True) < 44) * 14, 0, 255); o.lit = np.zeros(on.shape, bool); return o


DARK = ramp("#2c1c1e", "#422a28", "#5b3b32", "#784f3d", "#96694b", "#b4875f", "#d6ae80")


def darker(s):
    """The same of dark wood where it was honey: a table on boards of oak has to stand off them."""
    s = one(s); rgb = np.asarray(s.rgb, float); o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:] = s.on; o.rgb[:] = rgb
    for tones, by in ((T.HONEY, 0), (T.OAK, 0)):
        for k, c in enumerate(np.asarray(tones, float)): m = s.on & (np.abs(rgb - c).sum(-1) < 6); o.rgb[m] = DARK[max(0, k - by)]
    return o


def feast(w, seed):
    """A long table laid for many: a white cloth with a red hem over dark wood, candles, bread, a roast, plates and mugs."""
    v = T.Vox(w + 8, 22, 30); a = w / 2; red = T.LACQUER
    for x in (-a + 6, a - 6): v.add(v.box(x - 1.6, x + 1.6, -13, -2, 0, 9), DARK, tone=-0.2); v.add(v.box(x - 2.0, x + 2.0, -14, -1, 0, 1.8), DARK, tone=0.1)
    v.add(v.box(-a, a, -15.4, 0.4, 9, 11.4), DARK, tone=0.0, tex=T.wood("x", 4, 4 + seed, long=38, nails=True))
    v.add(v.box(-a + 5, a - 5, -15.6, 1.0, 5.2, 12.0), T.CREAM, tone=-0.1, tex=lambda x, y, z, top: np.where(~top & (np.abs(np.mod(x + 60, 9) - 4.5) < 0.6), -0.9, 0.0) + np.where(top & (np.abs(np.abs(x) - a + 8) < 0.6), -0.7, 0.0))
    v.add(v.box(-a + 5, a - 5, 0.2, 1.3, 5.2, 7.0), red, tone=0.6, tex=lambda x, y, z, top: np.where(np.mod(np.floor(x + 60), 4) < 1, 2.4, 0.0))
    top, n = 12.0, int(w / 16)
    for i in range(n):
        x = -a + 8 + 16 * i; T.plate(v, x + 1.0, -3.4, top, (i + seed) % 4) if (i + seed) % 3 else T.mug(v, x + 2.4, -3.8, top, True); T.mug(v, x - 4.4, -4.6, top, True, -1) if (i + seed) % 2 else None
        T.plate(v, x + 1.4, -12.2, top, (i * 3 + seed) % 4) if (i + seed) % 2 == 0 else T.mug(v, x - 2.0, -12.2, top, True, -1)
    T.candle(v, -a + 20, -8.0, top); T.candle(v, a - 20, -8.0, top); T.bread(v, -6.0 + 10 * (seed % 2), -8.0, top, 0.9)
    v.add(v.ball(8.0 - 18 * (seed % 2), -7.6, top + 2.4, 5.2, 3.4, 3.4, 2.4), T.CRUST, soft=1.1, tone=-1.5); v.add(v.turned(12.6 - 18 * (seed % 2), -7.2, [(top + 1.4, 0.8), (top + 3.6, 1.2)]), T.CREAM, soft=0.6)
    return v.sheet()


def worn(s):
    """The carpet after a hundred years: faded, holes in it, and moss from its edges in. (It lies flat: nothing of it goes sooner for being higher up.)"""
    s = fresh(s); H, W = s.on.shape; yy, xx = np.mgrid[0:H, 0:W].astype(float); n = field(xx + 9, yy + 31, 11.0, 5) * 0.75 + field(xx + 70, yy + 3, 4.0, 9) * 0.25; e = np.minimum(np.minimum(xx, W - 1 - xx), np.minimum(yy, H - 1 - yy))
    s.on &= n < 0.70 - 0.10 * np.clip(1 - e / 8, 0, 1); lum = (s.rgb @ np.array([0.3, 0.55, 0.15]))[..., None]; s.rgb[:] = s.rgb * 0.34 + lum * np.array([0.40, 0.42, 0.46]) + np.array([22, 22, 30])
    mm = s.on & (field(xx + 40, yy + 90, 8.0, 17) + 0.22 * np.clip(1 - e / 10, 0, 1) > 0.66); s.rgb[mm] = MOSS[np.clip(np.round(lum[..., 0] / 60 + 1), 1, 5).astype(int)][mm] * 0.9; s.lit[:] = False
    P = np.pad(s.on, 1); s.on &= ~(P[:-2, 1:-1].astype(int) + P[2:, 1:-1] + P[1:-1, :-2] + P[1:-1, 2:] < 2); return s


# In the order of YesterdayPlan.Things: the hearth, books, a vase, the piano, a stand of candles, the long table laid, its bench, the short table laid, an easy chair, the round table with its dice, the carpet, two pictures for the wall, and casks.
THINGS = (lambda: T.fireplace(0.3, 64), lambda: E.bookcase(), lambda: E.tall_vase(), lambda: R.piano(), lambda: T.candle_stand(), lambda: feast(96, 1), lambda: darker(T.bench(80)), lambda: feast(64, 3), lambda: T.armchair("front"),
          lambda: darker(T.round_table("dice")), lambda: E.carpet(150, 52), lambda: R.painting(1), lambda: R.painting(2), lambda: R.casks(2, 1))


def were(): return [fresh(one(f())) for f in THINGS]


def are():
    """(Of the candles the stand is whole, and of the flowers there is only the vase: nothing of it hangs in the air.)"""
    old = [worn(one(f())) if k == 10 else aged(fresh(one(f())), k + 2, {4: 0.10, 2: 0.16}.get(k, 0.42)) for k, f in enumerate(THINGS)]
    yy = np.mgrid[0:old[2].on.shape[0], 0:old[2].on.shape[1]][0]; old[2].on &= yy > old[2].oy - 24
    for s in old: s.rgb[:] = s.rgb * 0.90 + 2
    return old


OLD = ramp("#1e1e2c", "#353646", "#525566", "#74788a", "#999ea8", "#c0c4c4", "#ebeadc")


def rubble(k):
    """A heap of what the room beside the hall was built of."""
    v = Thing(); rng = np.random.default_rng(90 + k)
    for i in range(6 + k % 2):
        x, y, z, r = (rng.random() - 0.5) * 11, -4.5 - rng.random() * 7, rng.random() * (5.5 if i > 2 else 1.2), 3.2 + 1.8 * rng.random(); a = rng.random() * 1.6
        v.add(lambda X, Y, Z, x=x, y=y, z=z, r=r, a=a: box((X - x) * np.cos(a) + (Y - y) * np.sin(a), -(X - x) * np.sin(a) + (Y - y) * np.cos(a), Z - z, -r, r, -r * 0.8, r * 0.8, 0, r * 1.15, 0.7), OLD, lambda X, Y, Z, n, i=i: 0.35 * (i % 3) - 0.3)
    s = fresh(one(v.picture(w=24, back=16, front=3, high=18))); s.lit[:] = False; H, W = s.on.shape; yy, xx = np.mgrid[0:H, 0:W].astype(float); mm = s.on & (field(xx + 30 * k, yy + 9, 5.0, 60 + k) > 0.68) & ~np.pad(s.on & (s.rgb.max(-1) < 70), 1)[1:-1, 1:-1]
    lum = s.rgb @ np.array([0.3, 0.55, 0.15]); s.rgb[mm] = MOSS[np.clip(np.round(lum / 48), 1, 5).astype(int)][mm]; return s


def plinth(k=0):
    """The stone the lantern stands on."""
    v = Thing(); v.add(lambda x, y, z: box(x, y, z, -7.0, 7.0, -12.6, -1.0, 0, 2.6, 0.7), OLD, lambda x, y, z, n: 0.2); v.add(lambda x, y, z: box(x, y, z, -5.0, 5.0, -11.0, -2.6, 2, 10.4, 0.8), OLD, lambda x, y, z, n: np.where(np.abs(z - 6.4) < 0.5, -1.1, 0.0)); v.add(lambda x, y, z: box(x, y, z, -6.4, 6.4, -12.2, -1.6, 10.0, 12.4, 0.6), OLD, lambda x, y, z, n: 0.5)
    s = fresh(one(v.picture(w=22, back=16, front=3, high=16))); s.lit[:] = False; return s


def lantern():
    """The lantern of yesterday, of gold, alight."""
    s = fresh(one(N.hand_lamp(GOLD))); s.lit = s.on & (s.rgb[..., 0] > 236) & (s.rgb[..., 1] > 170); return s


def chest(opened):
    """The chest of the two who danced: of cherry wood, two tiles broad, a heart let into its lid. (Its foot is in the western of its two tiles.)"""
    s = C.chest(tones=C.CHERRY, bands=C.BRASS, lock=C.BRASS, logo="heart", turn=1.0 if opened else 0.0); o = fresh(s); o.lit &= opened; o.ox -= 8
    if opened: ys, xs = np.nonzero(o.on & (o.rgb.sum(-1) < 150)); inner = (ys > ys.min() + 12) & (np.abs(xs - 8 - o.ox) < 11); o.rgb[ys[inner], xs[inner]] = o.rgb[ys[inner], xs[inner]] * 0.4 + np.array([196, 140, 62]) * 0.6
    return o


WRITTEN = [("YesterWere", were, "All that stands in the hall of yesterday, as it was: in the order of YesterdayPlan.Things."), ("YesterAre", are, "The same as it is."), ("YesterFires", lambda: [fresh(one(T.fireplace(k / FRAMES, 64))) for k in range(FRAMES)], "Its hearth, burning, in six frames."),
           ("YesterRubble", lambda: [rubble(k) for k in range(4)], "What fills the room beside it."), ("YesterPlinths", lambda: [plinth()], "The stone the lantern stands on."), ("YesterLanterns", lambda: [lantern()], "The lantern of yesterday."), ("YesterChests", lambda: [chest(False), chest(True)], "The chest that is there in its light alone: shut, and open.")]

if __name__ == "__main__":
    from PIL import Image
    K = 3; W, H = 460, 330; o = np.zeros((H, W, 3)); o[:] = (112, 78, 52); o[H // 2:] = (66, 64, 78); x, y, tall = 4, 4, 0
    for row, things in enumerate((were() + [lantern(), chest(False), chest(True)], are() + [rubble(k) for k in range(4)] + [plinth()])):
        x, y, tall = 4, 4 + row * H // 2, 0
        for s in things:
            ys, xs = np.nonzero(s.on); a, b, c, d = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1
            if x + d - c > W - 2: x, y, tall = 4, y + tall + 4, 0
            q = o[y:y + b - a, x:x + d - c]; m = s.on[a:b, c:d][:q.shape[0], :q.shape[1]]; q[m] = s.rgb[a:b, c:d][:q.shape[0], :q.shape[1]][m]; x += d - c + 5; tall = max(tall, b - a)
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((W * K, H * K), 0).save(sys.argv[1])
    for s, f in zip(were(), THINGS): ys, xs = np.nonzero(s.on); print(xs.min() - s.ox, xs.max() - s.ox + 1, ys.min() - s.oy, ys.max() - s.oy + 1)
