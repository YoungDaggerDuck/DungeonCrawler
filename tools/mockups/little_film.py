# An evening in the hall with the little folk in it, moving (the owner's to judge, 24 December 2026): the player comes in, a small knight salutes him, Liv serves, Ebbe plays and Rosa dances, Birger tells how long the fish was, and in the corner somebody watches. The hall is the game's own picture of it by evening
# (build/shots/tavern/whole/evening.png); the fire is the hearth's own twelve frames (taproom.py).
#
#   python3 -W ignore tools/mockups/little_film.py out.mp4 [seconds] [still.png,time ...]

import hashlib
import math
import multiprocessing
import os
import pickle
import subprocess
import sys

import numpy as np
from PIL import Image, ImageFilter

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import little_folk as L  # noqa: E402
import taproom as T  # noqa: E402

HERE = os.path.dirname(os.path.abspath(__file__)); HALL = os.path.join(os.path.dirname(os.path.dirname(HERE)), "build", "shots", "tavern", "whole", "evening.png")
BOX = (378, 82, 636, 312); FIRE_AT = (568, 122); SPEED = 30.0; WARM = np.array((1.02, 0.96, 0.88))


# ------------------------------------------------------------------------------------------------------------ pictures of people, each made once

class Drawn:
    """A picture of somebody in a pose, as numbers: what is on, its colours, and where their feet are in it."""
    def __init__(self, im, kept=None):
        if kept: self.top, self.left, self.on, self.rgb, self.mid, self.wide = kept; return
        r, c = zip(*im); self.top, self.left = min(r), min(c); h, w = max(r) - self.top + 1, max(c) - self.left + 1; self.on, self.rgb = np.zeros((h, w), bool), np.zeros((h, w, 3))
        for (a, b), t in im.items(): self.on[a - self.top, b - self.left] = True; self.rgb[a - self.top, b - self.left] = t
        low = [b for a, b in im if a > -9]; self.mid, self.wide = ((max(low) + min(low)) / 2, max(low) - min(low) + 1) if low else (0, 1)


MARK = hashlib.sha1(b"".join(open(os.path.join(HERE, f), "rb").read() for f in ("little_folk.py", "sculpt.py", "sculpt.c"))).hexdigest(); SHELF = os.path.join(os.path.dirname(os.path.dirname(HERE)), "build", "sculpt", "kept.pkl"); KEPT = {}
if os.path.exists(SHELF): _m, _k = pickle.load(open(SHELF, "rb")); KEPT = {k: Drawn(None, v) for k, v in _k.items()} if _m == MARK else {}


def make(key): name, way, pose = key; o, dress = L.PEOPLE[name](way, pose=L.Pose(**dict(pose))); return Drawn(o.draw(dress))
def key_of(name, way, pose): return name, way, tuple(sorted((k, tuple(sorted(v.items())) if isinstance(v, dict) else v) for k, v in pose.items() if v is not None))
def dict_of(pose): return tuple((k, dict(v) if k in ("hands", "holds") else v) for k, v in pose)


def drawn(name, way, **pose):
    key = key_of(name, way, pose)
    if key not in KEPT: KEPT[key] = make((name, way, dict_of(key[2])))
    return KEPT[key]


def _one(key): d = make((key[0], key[1], dict_of(key[2]))); return key, (d.top, d.left, d.on, d.rgb, d.mid, d.wide)


def all_of(keys):
    """Every picture that will be wanted, made on both cores and kept on the shelf for the next time."""
    want = [k for k in dict.fromkeys(keys) if k not in KEPT]
    if want:
        with multiprocessing.Pool(2) as pool: KEPT.update({k: Drawn(None, v) for k, v in pool.imap_unordered(_one, want, 4)})
        pickle.dump((MARK, {k: (d.top, d.left, d.on, d.rgb, d.mid, d.wide) for k, d in KEPT.items()}), open(SHELF, "wb"))


# ------------------------------------------------------------------------------------------------------------ small pictures: what they say, notes, sparks

ICONS = dict(fish=("........", ".bbb..b.", "bwbbbbb.", "bbbbbbb.", ".bbb..b.", "........"), note=("..rrrr..", "..r..r..", "..r..r..", ".rr.rr..", ".rr.rr..", "........"), coin=("..gggg..", ".gyyygo.", ".gygyGo.", ".gyyygo.", "..oooo..", "........"), pick=(".sssss..", "s..w..s.", "...w....", "...w....", "...w....", "........"),
             heart=(".rr.rr..", "rrrrrrr.", "rrrrrrr.", ".rrrrr..", "..rrr...", "...r...."), beer=(".wwwww..", ".yyyyyo.", ".yyyyyo.", ".yyyyy..", ".ooooo..", "........"), dots=("........", "........", "k..k..k.", "k..k..k.", "........", "........"), sword=("......s.", ".....s..", ".o..s...", "..os....", "..oo....", ".b..o..."), up=("...k....", "...k....", "...k....", "........", "...k....", "........"))
TINTS = dict(b="#4f7fa8", w="#c98f55", r="#d8483e", y="#ffd25a", g="#e6a836", G="#e6a836", o="#a8652a", s="#8d92ab", k="#4a3444")


def bubble(im, x, y, icon, grown=1.0):
    """What somebody says, over their head: a small cream cloud with a picture in it, its tail to them. It pops up."""
    if grown < 0.35: return
    h, w = (10, 14) if grown > 0.75 else (7, 9); x0, y0 = int(x - w // 2), int(y - h - 3); cream, edge = np.array(L.hx("#fbf0d6")), np.array(L.hx("#b98a62"))
    for r in range(h):
        for c in range(w):
            corner = (r in (0, h - 1)) and (c in (0, w - 1))
            if corner: continue
            im[y0 + r, x0 + c] = edge if r in (0, h - 1) or c in (0, w - 1) else cream
    im[y0 + h - 1, x0 + w // 2 - 1:x0 + w // 2 + 1] = cream; im[y0 + h, x0 + w // 2 - 1:x0 + w // 2 + 1] = cream; im[y0 + h, x0 + w // 2 - 2] = edge; im[y0 + h, x0 + w // 2 + 1] = edge; im[y0 + h + 1, x0 + w // 2 - 1] = edge
    if grown > 0.75:
        for r, line in enumerate(ICONS[icon]):
            for c, q in enumerate(line):
                if q != ".": im[y0 + 2 + r, x0 + 3 + c] = L.hx(TINTS[q])


NOTE = ("..b", "..b", "..b", "bbb", "bb.")


# ------------------------------------------------------------------------------------------------------------ who does what, and when

def path(points, t0, speed):
    """Along places from a time on, at so many pixels a second: where, which way, how far gone, whether still going. A place may be a number: so many seconds of rest."""
    def at(t):
        left = (t - t0); x, y = points[0]; way = "front"; gone = 0.0; last = points[0]
        if left <= 0: return x, y, None, 0.0, False
        for q in points[1:]:
            if isinstance(q, (int, float)):
                if left < q: return *last, None, gone, False
                left -= q; continue
            dx, dy = q[0] - last[0], q[1] - last[1]; l = math.hypot(dx, dy); need = l / speed; way = ("side" if dx > 0 else "west") if abs(dx) > abs(dy) else ("front" if dy > 0 else "back")
            if left < need: k = left / need; return last[0] + dx * k, last[1] + dy * k, way, gone + l * k, True
            left -= need; gone += l; last = q
        return *last, None, gone, False
    return at


def round8(t, long=1.0, n=8): return (int(t / long * n) % n) / n
def blink(t, k): return (t * 0.37 + k * 0.618) % 1.0 < 0.045


LIV = path([(484, 152), (484, 210), (500, 210), 2.2, (484, 210), (484, 176), 1.4, (484, 152), 2.0, (484, 210), (500, 210), 9.0], 0.4, 26.0)
YOU = path([(520, 318), (520, 284), 2.8, (502, 284), (502, 206), (533, 206), 0.2], 0.5, 30.0)
TIL = path([(588, 262), (549, 266), 3.2, (524, 284), (502, 284), (502, 238), 0.9, (502, 262), (560, 262), 1.4, (486, 262), (486, 300), 1.6, (486, 262), (586, 262), 9.0], 0.7, 42.0)


def cast(t):
    """Everybody at a time: (name, way, pose, column, row, the row they are hidden from, what they say)."""
    out = []; q = round8(t, 0.9)
    def put(name, way, x, y, hid=None, say=None, **pose): out.append((name, way, pose, int(round(x)), int(round(y)), hid, say))
    def says(icon, a, b): return (icon, min(1.0, (t - a) / 0.16, (b - t) / 0.16)) if a < t < b else None
    # behind the bar: a mug is polished, and now and then he looks who came
    a = 2 * math.pi * q; look = 16 if 3.0 < t < 5.0 else -14 if 8 < t < 10 else 0; put("holger", "front", 432, 124, 114, says("beer", 11.2, 13.0), hands={-1: ("chest", (1.0, 0.6, 7.0)), 1: ("chest", (round(-2.2 + 1.5 * math.cos(a), 1), 1.6, round(8.4 + 1.2 * math.sin(a), 1)))}, holds={-1: "mug", 1: "cloth"}, look=look, eyes="shut" if blink(t, 1) else None)
    # at the bar
    laugh = 4.4 < t < 6.6 or 13.0 < t < 15.0; b = round8(t, 0.5, 4); put("ulf", "back", 452, 166, None, None, roll=round(3.0 * math.sin(2 * math.pi * b), 1) if laugh else 0, lift=round(0.9 * abs(math.sin(2 * math.pi * b)), 1) if laugh else 0, hands={1: "up"} if 6.8 < t < 8.6 else {}, holds={1: "mug"} if 6.8 < t < 8.6 else {})
    wide = 2.6 < t < 4.6 or 10.6 < t < 13.0; put("birger", "side", 398, 167, None, says("fish", 2.4, 4.8) or says("fish", 10.4, 13.2), beat=round8(t, 0.6), look=0, tip=4 if wide and round8(t, 0.6, 2) else 0, eyes="shut" if blink(t, 2) else None)
    # at the long table
    sip = 5.0 < t < 6.6 or 12.4 < t < 14.0; put("signe", "front", 416, 188, 181, says("sword", 7.0, 8.8), hands={-1: "mouth"} if sip else {-1: ("table", (0, 0, 5.0))}, holds={-1: "mug"}, nod=-8 if sip else 0, look=14 if 6.8 < t < 11 else 0, eyes="shut" if sip or blink(t, 3) else None)
    talk = 8.8 < t < 11.4; put("rune", "front", 446, 188, 181, says("dots", 9.0, 11.0), look=-16 if t > 6.8 else 0, tip=3 if talk and round8(t, 0.7, 2) else 0, eyes="shut" if blink(t, 4) else None)
    # she who serves
    x, y, way, gone, on = LIV(t)
    if on: put("liv", way, x, y, step=round8(gone, 15.0))
    else: put("liv", "back" if y < 160 else "side", x, y, None, None, hands={1: ("give", (1.0, 0, 2.0))} if x > 495 else {}, eyes="shut" if blink(t, 5) else None)
    # dice at the round table
    nap = min(1.0, max(0.0, (math.sin(t * 0.62 - 0.6) + 0.25) * 1.6)); put("knud", "west", 566, 236, None, None, beat=round8(t, 0.8), nod=round(16 * nap / 4) * 4, low=round(nap), eyes="shut" if nap > 0.45 else None); put("gudrun", "side", 516, 236, None, says("heart", 14.6, 16.6), own=True, beat=round8(t, 0.7), eyes=None)
    # by the fire
    new = 8.6 < t < 10.4; put("agnete", "west", 575, 184, 174, says("heart", 9.0, 10.6), nod=0 if new else round(4 * math.sin(t * 0.9)), eyes="shut" if blink(t, 7) else None)
    glow = 8.8 < t < 11.4; put("villads", "front", 597, 220, None, says("up", 11.4, 12.8), beat=round8(t, 1.6), hands={1: ("up", (2.0, 4.0, -4.0))} if glow else {}, eyes="shut" if blink(t, 8) else None)
    s_ = round8(t, 1.0); put("magnus", "front", 621, 207, 197, None, roll=round(2.4 * math.sin(2 * math.pi * s_), 1), hands={-1: "up"} if int(t / 2.0) % 2 else {-1: "chest"}, holds={-1: "mug"}, eyes="shut" if blink(t, 9) else None)
    # music and dance
    put("ebbe", "front", 570, 299, None, None, own=True, beat=round8(t, 0.5), roll=round(2.2 * math.sin(2 * math.pi * round8(t, 1.0)), 1), eyes="shut" if (t % 5) > 3.4 else None)
    d = t % 8.0; w = round8(t, 1.0)
    if d < 3.0: put("rosa", "front", 594, 270, roll=round(6 * math.sin(2 * math.pi * w), 1), lift=round(1.0 * abs(math.sin(2 * math.pi * w)), 1), eyes="shut" if blink(t, 10) else None)
    elif d < 5.0: put("rosa", ("front", "side", "back", "west")[int((d - 3.0) / 0.125) % 4], 594, 270, hands={-1: "wide", 1: "wide"}, lift=0.8)
    else: put("rosa", "front", 594, 270, roll=round(5 * math.sin(2 * math.pi * w), 1), hands={-1: ("up", (2.0, 0, 0)), 1: ("up", (-2.0, 0, 0))}, eyes="smile" if d < 7 else None)
    # those by the door
    greet = 1.2 < t < 3.4; put("mikkel", "front", 474, 300, None, says("coin", 1.4, 3.6), hands={-1: "wave"} if greet and round8(t, 0.5, 2) else {-1: ("wave", (1.6, 0, 1.0))} if greet else {}, tip=3 if greet else 0, eyes="shut" if blink(t, 11) else None)
    tells = 6.0 < t < 9.4 or 14 < t < 17; put("dagny", "side", 442, 300, None, says("pick", 6.2, 8.2), hands={-1: "wave" if round8(t, 0.8, 2) else "wide"} if tells else {}, roll=2 if tells and round8(t, 0.8, 2) else 0, mouth="open" if tells and round8(t, 0.4, 2) else None, eyes="shut" if blink(t, 12) else None)
    put("stranger", "front" if t < 12.6 else "side", 402, 306, None, None, lift=round(0.8 + 0.8 * math.sin(t * 1.4)), eyes="shut" if blink(t, 13) or 12.4 < t < 12.75 else None)
    # the small knight, and you
    x, y, way, gone, on = TIL(t); hop = abs(math.sin(math.pi * gone / 11.0))
    if on: put("tilde", way, x, y, step=round8(gone, 15.0), beat=round8(gone, 15.0), lift=round(1.6 * hop, 1))
    else: put("tilde", "west" if t < 5 else "back" if y < 245 else "front", x, y, None, says("sword", 2.6, 4.4), lift=round(3.0 * abs(math.sin(2 * math.pi * round8(t, 0.6)))) if 2.4 < t < 4.2 else 0, beat=round8(t, 0.6), mouth="open" if 2.4 < t < 4.2 else None, eyes="shut" if blink(t, 14) else None)
    x, y, way, gone, on = YOU(t); there = 0.5 + (34 + 18 + 78 + 31) / 30.0 + 2.8
    if on: put("explorer", way, x, y, step=round8(gone, 16.0), beat=round8(gone, 16.0))
    elif y > 262: hi = 2.2 < t < 4.0; put("explorer", "front" if t < 2.1 else "side", x, y, None, None, hands={-1: "wave" if round8(t, 0.44, 2) else ("wave", (1.8, 0, 1.2))} if hi else {}, beat=round8(t, 1.6), eyes="shut" if blink(t, 15) else None)
    else:
        k = min(1.0, (t - there) / 0.36)
        if k < 1: put("explorer", "side", 533 - 9 * k, 206 - 25 * k - 9 * math.sin(math.pi * k), 174 if k > 0.7 else None, None, hands={-1: "wide", 1: "wide"})
        else: drink = (t - there) % 4.2 > 2.4; put("explorer", "side", 524, 184, 174, None, hands={-1: "mouth"} if drink else {-1: ("chest", (0, 0, 2.6))}, holds={-1: "mug"}, nod=-8 if drink else 0, beat=round8(t, 2.4), eyes="shut" if drink or blink(t, 15) else None)
    return out


def main():
    src = Image.open(HALL).convert("RGB"); hall = np.asarray(src, float).copy(); level = np.clip(np.asarray(src.filter(ImageFilter.GaussianBlur(16)), float).mean(-1) / 66.0, 0.62, 1.06)
    # the hearth without its fire, and its twelve fires
    keep = T.flames; T.flames = lambda *a, **k: None; bare = T.fireplace(0.0); T.flames = keep; fires = [T.fireplace(k / 4.0) for k in range(12)]; still = fires[0].glow.on; ys, xs = np.nonzero(still); rows, cols = ys - bare.oy + FIRE_AT[1], xs - bare.ox + FIRE_AT[0]; hall[rows, cols] = bare.rgb[ys, xs] * np.array((0.86, 0.72, 0.56)) * 0.8
    yy, xx = np.mgrid[0:hall.shape[0], 0:hall.shape[1]]; heat = np.exp(-(((xx - 566) / 78.0) ** 2 + ((yy - 128) / 64.0) ** 2))[..., None]
    a, b, c, d = BOX

    def frame(t):
        flick = 0.5 * math.sin(t * 9.0) + 0.3 * math.sin(t * 15.7 + 1) + 0.2 * math.sin(t * 23.1 + 2); im = hall * (1 + heat * 0.045 * flick); f = fires[int(t * 8) % 12].glow; y, x = np.nonzero(f.on); im[y - fires[0].oy + FIRE_AT[1], x - fires[0].ox + FIRE_AT[0]] = f.rgb[y, x]; words = []
        for name, way, pose, x, y, hid, say in sorted(cast(t), key=lambda q: q[4]):
            p = drawn(name, way, **pose); l = level[min(y, 831), min(x, 1199)] * WARM
            if hid is None:
                m, w = p.mid + x, p.wide / 2 + 0.8; r0, r1, c0, c1 = y - 4, y + 4, int(m - w - 3), int(m + w + 5); q = ((xx[r0:r1, c0:c1] - m - 1.5) / w) ** 2 + ((yy[r0:r1, c0:c1] - y + 0.4) / 2.9) ** 2 <= 1; im[r0:r1, c0:c1][q] *= 0.60
            r0, c0 = y + p.top, x + p.left; on = p.on
            if hid is not None: on = on & (np.arange(r0, r0 + on.shape[0])[:, None] < hid)
            im[r0:r0 + on.shape[0], c0:c0 + on.shape[1]][on] = p.rgb[on] * l
            if say: words.append((x + 1, y + p.top - 1, *say))
        # notes from the lute, sparks from the staff
        for k in range(3):
            u = ((t + k * 0.8) % 2.4) / 2.4; x, y = int(578 + 7 * math.sin(u * 7 + k * 2) + 9 * u), int(272 - 26 * u); tone = np.array(L.hx(("#ffe07e", "#ffb0a0", "#a8e8d8")[k]))
            if u < 0.92:
                for r, line in enumerate(NOTE):
                    for q, ch in enumerate(line):
                        if ch == "b": im[y + r, x + q] = im[y + r, x + q] * u ** 2 + tone * (1 - u ** 2)
        if 8.8 < t < 11.6:
            for k in range(9):
                u = ((t * 0.9 + k * 0.37) % 1.0); an = k * 2.4 + t; x, y = int(610 + (4 + 9 * u) * math.cos(an)), int(184 + (3 + 7 * u) * math.sin(an) - 5 * u); im[y, x] = im[y, x] * u + np.array((190, 255, 240)) * (1 - u)
        for w in words: bubble(im, *w)
        return np.clip(im[b:d, a:c], 0, 255).astype(np.uint8)

    out = sys.argv[1]; long = float(sys.argv[2]) if len(sys.argv) > 2 else 20.0; k = 4
    for q in sys.argv[3:]: p, when = q.split(","); Image.fromarray(frame(float(when))).resize(((c - a) * 6, (d - b) * 6), 0).save(p)
    if out == "-": return
    all_of(key_of(n, w, p) for q in range(int(long * SPEED)) for n, w, p, *_ in cast(q / SPEED))
    w, h = (c - a) * k, (d - b) * k; ff = subprocess.Popen(["ffmpeg", "-y", "-loglevel", "error", "-f", "rawvideo", "-pix_fmt", "rgb24", "-s", f"{w}x{h}", "-r", str(int(SPEED)), "-i", "-", "-c:v", "libx264", "-crf", "17", "-preset", "slow", "-pix_fmt", "yuv420p", "-movflags", "+faststart", out], stdin=subprocess.PIPE)
    for n in range(int(long * SPEED)): ff.stdin.write(np.repeat(np.repeat(frame(n / SPEED), k, 0), k, 1).tobytes())
    ff.stdin.close(); ff.wait(); print(len(KEPT), "pictures of people")


if __name__ == "__main__": main()
