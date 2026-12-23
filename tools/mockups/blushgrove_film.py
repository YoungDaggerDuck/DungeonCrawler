# The film of the Blushgrove, third round: an afternoon and an evening there, scene by scene, each showing one thing one can do (blushgrove.py is the place, teahouse.py the house, blushgrove_sound.py the sound). Up the way under the cherries, where the old man waits with his cane; into his tea house,
# where he brews; his tea garden; the koi; the hot spring; the fox's shrine; the bells; then evening by his hearth, a flame taken from it, the lanterns lit one after the other, and the old cherry that wakes over all of them round one table.
#
#   python3 -W ignore tools/mockups/blushgrove_film.py out-folder [film | scene name | shots when ... | stills]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from blushgrove import *  # noqa: E402,F403
import blushgrove as BG  # noqa: E402

LONG = (("way", 7.4), ("house", 9.8), ("tea", 6.0), ("koi", 7.2), ("bath", 5.4), ("shrine", 7.4), ("bells", 7.2), ("evening", 7.0), ("lanterns", 11.0), ("wakes", 13.0), ("all", 7.0))
START = dict(zip((n for n, _ in LONG), np.cumsum([0.0] + [d for _, d in LONG[:-1]]).tolist())); END = float(sum(d for _, d in LONG)); at_ = lambda n, u: START[n] + u
SAY = {"way": (0.7, 6.4, "Blushgrove", "Twice as large, and petals everywhere"), "house": (0.6, 8.6, "The old man's tea house", "Walk right in. He brews what you bring"), "tea": (0.4, 5.2, "The tea garden", "Pick the new leaves. They grow back"), "koi": (0.6, 6.4, "The koi pond", "Stop at the water, and they come"),
       "bath": (0.4, 4.8, "The hot spring", "A soak keeps you warm for a while"), "shrine": (0.4, 6.6, "The fox's shrine", "Leave dumplings. Somebody will show you the way"), "bells": (0.4, 6.4, "The bells", "Ring the tune, and the stone opens"), "evening": (0.5, 6.2, "Evening", "Take a flame from his fire"), "lanterns": (0.5, 9.2, "The lanterns", "Every one is yours to light"), "wakes": (1.6, 10.6, "The old cherry wakes", "When the last one is lit")}
SAID = tuple((at_(n, a), at_(n, b), c, d) for n, (a, b, c, d) in SAY.items())
SMALL, MID, WIDE = (240, 135), (288, 162), (480, 270)


def going(points, start, pace=48.0):
    """A path of (when, where) at an even pace along places."""
    c = curve(points); out = [(start, tuple(map(float, c[0])))]; t = start
    for a, b in zip(c[:-8:8], c[8::8]): t += float(np.hypot(*(b - a))) / pace; out.append((t, tuple(map(float, b))))
    return out + [(500.0, out[-1][1])]


UP = going([(640, 880), (628, 806), (660, 736), (672, 716)], 0.3)
INTO = going([(272, 492), (272, 446), (273, 418), (291, 402), (300, 388), (299, 352), (292, 334), (270, 323)], at_("house", 0.3), 40)
PICK = going([(272, 560), (254, 577), (162, 578)], at_("tea", 0.2), 30)
OVER = going([(950, 650), (960, 620), (960, 524)], at_("koi", 0.2), 48)
OFFER = going([(488, 280), (478, 198)], at_("shrine", 0.3), 30)
RUNG = going([(936, 694), (936, 716)], at_("bells", 0.3), 30)
OUT = going([(272, 398), (272, 470)], at_("evening", 4.6), 36)
FLAME = going([(272, 456), (304, 474), (364, 494), (456, 530), (536, 574), (588, 662), (664, 716), (706, 690), (692, 596), (654, 560), (640, 548)], at_("lanterns", 0.3), 74)
TUNE = tuple((at_("bells", 1.8) + 0.55 * k, b) for k, b in enumerate((0, 2, 4, 1, 3)))
side, back, front = (figure(LOOKS[1], w, None, None) for w in ("side", "back", "front"))


def carrying(f):
    """Whoever carries a flame: a torch held out at the side of the figure."""
    t = kept("torch", lambda: sprite("sprites/torch-0.*.png")); return C.onto((f, 0, 0), (t, 8, -4))


def sitting(f):
    """Somebody sitting on a cushion: legs folded under."""
    o = Sheet(f.on.shape[1], f.on.shape[0], f.ox, f.oy - 4); o.on[:], o.rgb[:] = f.on, f.rgb; o.on[f.oy - 4:] = False; return o


LAST = {}


def lighting(p):
    """When each lantern of stone is lit: as whoever carries the flame comes near it; those they do not pass, in their turn."""
    if not hasattr(p, "order_"):
        a = at_("lanterns", 0.4); T_ = np.arange(a, a + 9.6, 0.05); W_ = np.array([along(q, *FLAME) for q in T_]); p.order_ = {}
        for j, (x, y) in enumerate(POSTS): d = np.hypot(W_[:, 0] - x, W_[:, 1] - y); i = int(d.argmin()); p.order_[j] = float(T_[i]) if d[i] < 62 else a + 0.8 + 0.46 * j
    return p.order_


def shot(p, t):
    """The film at a moment; each scene gives a picture of whole pixels, brought to one size."""
    n = [q for q, _ in LONG if START[q] <= t + 1e-6][-1]; u = t - START[n]; long = dict(LONG)[n]; size = WIDE; p.force = {}; p.wakes = 0.0; p.picked = {}; p.ringing = {}; p.found = 0.0; p.who_ = {}; p.fox_at = None; extra = None; on = lambda q, s=0.4: float(np.clip((u - q) / s, 0, 1))
    at = lambda w, x, y: (int(np.clip(x - w[0] / 2, 0, p.W - w[0])), int(np.clip(y - w[1] / 2, 0, p.H - w[1])))
    if n == "way":
        p.walk = UP; x, y, f = walker(t, UP); f = side if t > UP[-2][0] + 0.1 else f; p.who_ = dict(keeper=None, says=[("tea", 706, 690)] if u > 4.6 else [])
        def extra(things): j = int(t * 6) % 60; things.append((720, kept(("cane", j), lambda: T.old_man("cane", j / 6.0)), 706, 720, None, True))
        im = p.frame(t, at(size, 664, key(u, (0.4, 770.0), (5.2, 672.0))), (x, y, f), 0.0, extra=extra)
    if n == "house":
        size = MID; p.walk = INTO; x, y, f = walker(t, INTO); there = t > INTO[-2][0]; f = back if there else f; d = np.hypot(x - DOOR[0], (y - DOOR[1] + 2)); p.who_ = dict(cloth=float(np.clip(1.7 - d / 18, 0, 1)), keeper="pour" if u > 6.4 else "stand", says=[("tea", HX + 160, HY + 7)] if 4.7 < u < 7.6 else [("heart", x, y - 25)] if u > 8.0 else [])
        im = p.frame(t, at(size, key(u, (0.0, 272.0), (4.5, 264.0)), key(u, (0.6, 424.0), (4.6, 306.0))), (x, y, f), 0.0, *size)
    if n == "tea":
        size = SMALL; p.walk = PICK; x, y, f = walker(t, PICK); row = 2; tx, ty, tn = TEA[row]; done = max(0, min(tn, int((tx + tn * 8 - x + 4) / 16))) if t > PICK[1][0] and x < tx + tn * 8 else 0; p.picked = {row: -done}
        def extra(things):
            for k in range(26):
                xx = tx + tn * 8 - 4 - k * 3.6; T0 = float(np.interp(-xx, [-q[1][0] for q in PICK[:-1]], [q[0] for q in PICK[:-1]])); v_ = (t - T0) / 0.7
                if 0 < v_ < 1 and T0 > at_("tea", 0.7): s = kept(("leaf", k % 2), lambda: V.drawn(["gG", ".g"] if k % 2 else ["G.", "gG"], dict(g="#7cb048", G="#c8e474"))); things.append((900, s, xx + (x - xx) * v_ + 3 * np.sin(k), ty - 18 - 16 * np.sin(np.pi * v_) + (y - 12 - ty + 18) * v_, s, False, 1.0, 0.9))
        p.who_ = dict(says=[("leaf", x, y - 25)] if u > 3.7 else []); im = p.frame(t, at(size, 208, 582), (x, y, f), 0.0, *size, extra=extra)
    if n == "koi":
        p.walk = OVER; x, y, f = walker(t, OVER); f = flipped(side) if t > OVER[-2][0] else f; near = u > 3.2; size = MID if near else size; im = p.frame(t, at(size, 924 if near else 960, 522 if near else 534), (x, y, f), 0.05, *size)
    if n == "bath": size = MID; im = p.frame(t, at(size, SPRING[0] + 8, key(u, (0, 247.0), (long, 238.0))), (640, 700, None), float(key(u, (0, 0.06), (long, 0.40))), *size, soaks=BATH)
    if n == "shrine":
        size = MID; p.walk = OFFER; x, y, f = walker(t, OFFER); f = back if OFFER[-2][0] < t < at_("shrine", 4.6) else side if u >= 4.6 else f; q = u - 3.1
        def extra(things):
            if u > 2.6: s = kept("plate", G.plate); things.append((SHRINE[1] + 5, s, SHRINE[0], SHRINE[1] + 5, None, False))
            if q > 0:
                k = float(np.clip(q / 0.9, 0, 1)); fx, fy = SHRINE[0] + 30, SHRINE[1] + 26
                if u < 5.2: s = kept("ghost", lambda: G.fox("light")); things.append((fy, s, fx, fy, s, False, 0.92 * k, 0.80)); p.fox_at = (fx, fy, k)
                else: v_ = u - 5.2; j = int(v_ * 14) % 12; s = kept(("run", j), lambda: G.fox_run(j / 12.0)); X_, Y_ = fx + 66 * v_, fy + 22 * v_; things.append((Y_ + 30, s, X_, Y_, s, False, 0.94, 0.80)); p.fox_at = (X_, Y_, 1.0)
        p.force = {("post", j): 1.0 for j in (16, 17, 18)}; im = p.frame(t, at(size, 488, key(u, (0, 206.0), (2.4, 172.0))), (x, y, f), 0.62, *size, extra=extra)
    if n == "bells":
        size = SMALL; p.walk = RUNG; x, y, f = walker(t, RUNG); y = y + 26 * float(ease((u - 4.6) / 0.5)); f = (front if u < 5.1 else back) if u > 4.6 else f
        for T0, b_ in TUNE:
            if t > T0: p.ringing[b_] = float(np.exp(-1.5 * (t - T0)))
        now = [b_ for T0, b_ in TUNE if T0 <= t < T0 + 0.5]; f = (back, side, side, flipped(side), flipped(side))[now[0]] if now else f; p.found = float(np.clip((u - 5.0) / 1.0, 0, 1)); p.force = {("post", 13): 1.0, ("post", 14): 1.0}; p.who_ = dict(says=[("note", x, y - 26)] if 0.9 < u < 1.8 else []); im = p.frame(t, at(size, BELLS[0], BELLS[1] - 16), (x, y, f), 0.66, *size)
    if n == "evening":
        size = MID; p.walk = OUT; up = u > 4.2; x, y, f = walker(t, OUT); f = carrying(f if u > 4.6 else back) if up else sitting(back); y = y if up else 393; p.force = {("post", j): 0.0 for j in range(len(POSTS))}; p.force.update({("string", j): 0.0 for j in range(9)}); p.force.update({("hung", 0): 0.0, ("boats", 0): 0.0, ("glass", 0): 1.0, ("lamp", 0): 1.0}); d = np.hypot(x - DOOR[0], (y - DOOR[1] + 2)); p.who_ = dict(keeper="sit", torch=0.6 * float(up), cloth=float(np.clip(1.7 - d / 18, 0, 1)) if up else 0.0)
        im = p.frame(t, at(size, 268, key(u, (0, 336.0), (4.0, 344.0), (6.6, 366.0))), (x, y, f), 0.86, *size)
    if n == "lanterns":
        p.walk = FLAME; x, y, f = walker(t, FLAME); order = lighting(p)
        for j in range(len(POSTS)): p.force[("post", j)] = float(np.clip((t - order[j]) / 0.25, 0, 1))
        for j, q in enumerate((6.4, 8.2, 8.6, 1.3, 2.4)): p.force[("string", j)] = on(q)
        p.force[("glass", 0)] = p.force[("lamp", 0)] = 1.0; p.force[("hung", 0)] = on(9.3, 0.5); p.force[("boats", 0)] = on(7.4, 0.6); p.who_ = dict(torch=1.0, keeper="sit"); f = carrying(f); cx = key(u, (0.4, 300.0), (3.8, 480.0), (6.6, 660.0), (9.8, 640.0)); cy = key(u, (0.4, 480.0), (3.8, 566.0), (6.4, 664.0), (10.0, 480.0)); im = p.frame(t, at(size, cx, cy), (x, y, f), float(key(u, (0, 0.86), (5.0, 1.0))))
    if n == "all":                                                                                               # and back, until the whole of it is seen, every light lit: the place six times a second, the camera at every frame
        b = np.floor((t + 1e-4) * 6) / 6
        if LAST.get("t") != b: p.wakes = 1.0; p.who_ = dict(party=True, keeper=None, guest=False, cat="table"); LAST["im"] = cv2.resize(np.clip(p.frame(b, (0, 0), (640, 700, None), 1.0, p.W, p.H, sits=REST), 0, 255).astype(np.uint8), None, fx=3, fy=3, interpolation=cv2.INTER_NEAREST); LAST["t"] = b
        k = float(ease(u / 5.4)); w = 480 * (1280 / 480) ** k; high = w * 9 / 16; cx, cy = 640.0, 388 + 52 * k; x0, y0 = int(round(3 * np.clip(cx - w / 2, 0, p.W - w))), int(round(3 * np.clip(cy - high / 2, 0, p.H - high))); im = LAST["im"][y0:y0 + int(round(3 * high)), x0:x0 + int(round(3 * w))]; f = min(1.0, (long - u) / 0.7); return np.clip(cv2.resize(im, (1440, 810), interpolation=cv2.INTER_AREA).astype(F) * max(0.0, f), 0, 255).astype(np.uint8)
    if n == "wakes":
        p.wakes = float(ease((u - 1.8) / 3.2)); a, b = TABLE; way_ = [(at_(n, 4.6), (a + 84, b + 44)), (at_(n, 6.8), (a + 3, b + 12)), (500, (a + 3, b + 12))]; c = along(t, *way_); s = C.flip(C.cat("walk", int(t * 6))) if u < 6.8 else C.flip(C.cat("sit")) if u < 8.4 else C.cat("sleep", int(t * 0.9) % 2); p.who_ = dict(party=True, keeper=None, guest=False, cat=None)
        def extra(things):
            if u > 4.6: things.append((c[1] + 4, s, c[0], c[1] - (3 if u > 6.8 else 0), None, u < 6.8))
        size = MID if 4.4 < u < 8.6 else WIDE; im = p.frame(t, at(size, a, 472 if size == MID else key(u, (0, 446.0), (4.2, 398.0), (8.6, 402.0), (long - 0.2, 388.0))), (640, 700, None), 1.0, *size, sits=REST if u > 8.6 or (t * 0.7) % 1 < 0.08 else FRONT, extra=extra)
    k = min(1.0, u / 0.35, (long - u) / 0.30 if n != "wakes" else 1.0); return cv2.resize(np.clip(im * max(0.0, float(k)), 0, 255).astype(np.uint8), (1440, 810), interpolation=cv2.INTER_NEAREST)


if __name__ == "__main__":
    out = sys.argv[1]; p = Blushgrove(); what = sys.argv[2] if len(sys.argv) > 2 else "film"
    if what == "stills":                                                                                        # the pictures: the house by day and of an evening, the old cherry, the pond, the spring, and the whole of it by day and by night
        def still(name, scale, *a, **k): Image.fromarray(np.clip(p.frame(*a, **k), 0, 255).astype(np.uint8)).resize([int(q) * scale for q in (k.get("w", 480), k.get("high", 270))], 0).save(os.path.join(out, "blushgrove-%s.png" % name))
        p.who_ = dict(keeper="pour"); still("tea-house-day", 4, 12.0, (64, 196), (270, 325, back), 0.0); p.who_ = dict(keeper="sit"); still("tea-house-evening", 4, 12.0, (64, 196), (272, 393, sitting(back)), 0.92); p.who_ = {}
        still("old-cherry-day", 4, 8.0, (400, 282), (640, 700, None), 0.0, sits=FRONT); still("pond-day", 4, 26.6, (724, 388), (960, 524, flipped(side)), 0.05); p.force = {("boats", 0): 1.0}; still("spring-dusk", 4, 33.0, (790, 134), (640, 700, None), 0.55, soaks=BATH); p.force = {}
        j = T.old_man("cane", 5.0); p.who_ = dict(keeper=None); still("whole-day", 2, 8.0, (0, 0), (672, 716, side), 0.0, w=p.W, high=p.H, extra=lambda q: q.append((720, j, 706, 720, None, True))); p.wakes = 1.0; p.who_ = dict(party=True, keeper=None, guest=False, cat="table"); still("whole-night", 2, 80.0, (0, 0), (640, 700, None), 1.0, w=p.W, high=p.H, sits=REST)
    if what == "scene":                                                                                         # one scene again, from its first frame to its last: put into the film by frame numbers
        n = sys.argv[3]; a, b = int(np.ceil(START[n] * 24 - 1e-6)), int(np.ceil((START[n] + dict(LONG)[n]) * 24 - 1e-6)); film(lambda t: shot(p, t), (b - a) / 24.0 + 1e-6, os.path.join(out, "scene-%s.mp4" % n), scale=1, said=SAID, first=a / 24.0); print(n, a, b)
    if what == "film": film(lambda t: shot(p, t), END, os.path.join(out, "blushgrove.mp4"), scale=1, said=SAID)
    if what == "shots":
        for q in sys.argv[3:]: t = at_(q.split(":")[0], float(q.split(":")[1])) if ":" in q else float(q); Image.fromarray(shot(p, t)).save(os.path.join(out, "blush-at-%s.png" % q.replace(":", "-")))
