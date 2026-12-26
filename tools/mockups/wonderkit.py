# The stage the ruins and the wonders of milestone 20 are drawn and filmed on (23 December 2026). The cave, its rock, its trees and flowers are the game's own, handed over in layers
# (StageShots.StagesInLayers, stage_maps.py); this holds what a place in the dark needs besides: lights that walls stop, things that shine, a bloom round what shines, motes and shafts.
# A frame costs only what it shows, so that a film of a place is made in a minute or two.
#
# What the game can do is all that is used: light on the ground and on things by their foot, pictures that glow, and light added in the air (docs/engine-guide.md §5).

import glob
import multiprocessing as mp
import os
import subprocess
import sys

import cv2
import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import field, shifted, specks  # noqa: E402,F401
from glade import Glade, REPO, SHADE_PLUM, cast  # noqa: E402,F401
from kit import Sheet, h, hexc, ramp  # noqa: E402,F401
from look_player import LOOKS, figure, tool  # noqa: E402

cv2.setNumThreads(1)
WARM = (1.18, 0.82, 0.50)
ROCK = "e#kbd%wv"


def flipped(s):
    o = Sheet(s.on.shape[1], s.on.shape[0], s.on.shape[1] - 1 - s.ox, s.oy)
    o.rgb[:], o.on[:] = s.rgb[:, ::-1], s.on[:, ::-1]
    return o


def tones(ramp_, t): return np.asarray(ramp_, np.float32)[np.clip(np.round(t), 0, len(ramp_) - 1).astype(int)]


def ease(t): t = np.clip(t, 0, 1); return t * t * (3 - 2 * t)


def key(t, *keys):
    """A value that goes from one key to the next, (when, what), slowly at both ends of each."""
    if t <= keys[0][0]: return keys[0][1]
    for (a, u), (b, v) in zip(keys, keys[1:]):
        if t < b: k = float(ease((t - a) / (b - a))); return tuple(p + (q - p) * k for p, q in zip(u, v)) if isinstance(u, tuple) else u + (v - u) * k
    return keys[-1][1]


def along(t, *keys):
    """The same at an even pace: somebody walking."""
    if t <= keys[0][0]: return keys[0][1]
    for (a, u), (b, v) in zip(keys, keys[1:]):
        if t < b: k = (t - a) / (b - a); return tuple(p + (q - p) * k for p, q in zip(u, v))
    return keys[-1][1]


def sprite(pattern):
    f = sorted(glob.glob(os.path.join(REPO, "build", "shots", pattern)))[0]
    b = os.path.basename(f)[:-4].split(".")
    return Glade.sprite(f, int(b[-2]), int(b[-1]))


class Place(Glade):
    def __init__(self, name, solid=ROCK):
        super().__init__(name)
        load = lambda f: np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", name, f + ".png")).convert("RGB")).astype(np.float32)[8:]
        self.earth, self.grass = load("earth"), load("grass")
        self.tw, self.th = len(self.map[0]), len(self.map)
        self.blocks = np.array([[c in solid for c in row] for row in self.map])
        self.lights, self.seen = [], {}
        self.own = np.abs(self.img - self.plain).sum(2) < 3

    def at_(self, letters): return {(x, y) for y, row in enumerate(self.map) for x, c in enumerate(row) if c in letters}

    def area(self, tiles):
        m = np.zeros((self.H, self.W), bool)
        for x, y in tiles: m[y * 16:y * 16 + 16, x * 16:x * 16 + 16] = True
        return m

    def light(self, x, y, reach, colour, a=1.0, flicker=0.0, see=True):
        """A lamp that stands: its place in pixels, how far it reaches in tiles."""
        self.lights.append((x, y, reach * 16, np.array(colour, np.float32), a, flicker, see)); return len(self.lights) - 1

    def view_of(self, lx, ly, r, x0, y0, w, high):
        """How much of a light each pixel of a window sees past the walls, worked out a quarter as fine. Walls themselves are lit by what reaches their foot."""
        q = 4
        yy, xx = np.mgrid[0:high // q + 2, 0:w // q + 2].astype(np.float32)
        X, Y = x0 + xx * q + 2, y0 + yy * q + 2
        dx, dy = lx - X, ly - Y
        d = np.hypot(dx, dy)
        near = d < r
        out = np.zeros_like(X)
        if not near.any(): return np.zeros((high, w), np.float32)
        X, Y, dx, dy, d = X[near], Y[near], dx[near], dy[near], d[near]
        hit = np.zeros(X.shape, np.float32)
        steps = max(8, int(r / 6))
        i, j = np.clip((X // 16).astype(int), 0, self.tw - 1), np.clip((Y // 16).astype(int), 0, self.th - 1)
        skip = np.minimum(np.where(self.blocks[j, i], 18.0, 3.0) / np.maximum(d, 1), 1)          # only what is in a wall itself is lit through it
        for k in np.linspace(0, 0.97, steps):
            u = skip + (1 - skip) * k
            i, j = ((X + dx * u) // 16).astype(int), ((Y + dy * u) // 16).astype(int)
            ok = (i >= 0) & (j >= 0) & (i < self.tw) & (j < self.th)
            b = np.zeros(X.shape, bool); b[ok] = self.blocks[j[ok], i[ok]]
            hit += b
        out[near] = np.clip(1 - hit * 0.75, 0, 1)
        out = cv2.GaussianBlur(out, (5, 5), 1.1)
        return cv2.resize(out, None, fx=q, fy=q, interpolation=cv2.INTER_LINEAR)[2:high + 2, 2:w + 2]

    def of_light(self, k):
        if k not in self.seen:
            x, y, r, c, a, f, see = self.lights[k]
            fall = np.clip(1 - np.hypot(self.xx - x, self.yy - y) / r, 0, 1).astype(np.float32) ** 1.5
            self.seen[k] = fall * (self.view_of(x, y, r, 0, 0, self.W, self.H)[:self.H, :self.W] if see else 1)
        return self.seen[k]

    def still(self):
        """Everything's shadow goes down, and every light is worked out: from here on only frames are made."""
        self.ready()
        for k in range(len(self.lights)): self.of_light(k)
        return self

    def picture(self, x0=0, y0=0, w=None, high=None, t=0.0, things=(), lamps=(), ambient=(0.11, 0.12, 0.19), day=1.0, levels=None, paint=None, air=None, bloom=0.55, shines=None, hide=()):
        """
        A frame of the place through a window of it. `things`: (line, sheet, X, Y, glow, casts[, alpha]) in the place's pixels; `lamps`: (x, y, reach in tiles, colour, strength) that
        move; `levels`: how bright each standing light is; `paint(v)` draws on the ground before the light, `v.img`, `v.glow`; `air(v)` adds light after, `v.out`.
        """
        w, high = w or self.W, high or self.H
        x0, y0 = int(np.clip(x0, 0, self.W - w)), int(np.clip(y0, 0, self.H - high))
        q = (slice(y0, y0 + high), slice(x0, x0 + w))
        class V: pass
        v = V(); v.p, v.q, v.x0, v.y0, v.W, v.H, v.t = self, q, x0, y0, w, high, t
        v.xx, v.yy, v.img, v.stone = self.xx[q], self.yy[q], self.img[q].copy(), self.stone[q]
        v.glow = np.zeros((high, w), np.float32)
        for th in things:
            if th[5]: Glade.shadow(v, v.img, th[1], int(round(th[2])) - x0, int(round(th[0])) - y0)
        if paint: paint(v)
        total = self.day[q] * day + np.array(ambient, np.float32)
        for k, (x, y, r, c, a, f, see) in enumerate(self.lights):
            level = a * (levels[k] if levels is not None and k in levels else 1.0)
            if f: level *= 1 - f * (0.5 + 0.5 * np.sin(t * 13 + k * 2.1) * np.sin(t * 7.3 + k))
            if level > 0.01: total = total + self.of_light(k)[q][..., None] * (c * level)
        for (x, y, r, c, a) in lamps:
            if a <= 0.01: continue
            r = r * 16
            if x + r < x0 or x - r > x0 + w or y + r < y0 or y - r > y0 + high: continue
            fall = np.clip(1 - np.hypot(v.xx - x, v.yy - y) / r, 0, 1).astype(np.float32) ** 1.5 * self.view_of(x, y, r, x0, y0, w, high)
            total = total + fall[..., None] * (np.asarray(c, np.float32) * a)
        light = np.minimum(total, 1.0 + 0.16 * (1 - np.exp(-np.maximum(0, total - 1) / 0.4)))
        g = np.clip(v.glow, 0, 1)[..., None]
        out = v.img * (light * (1 - g) + np.maximum(light, 1.0) * g)
        lit = np.zeros((high, w), np.float32); lit[:] = v.glow
        order = []
        for (ln, k, s, X, Y, shines_, _, foot) in self.items:
            if k in hide or X - s.ox >= x0 + w or X - s.ox + s.on.shape[1] <= x0 or Y - s.oy >= y0 + high or Y - s.oy + s.on.shape[0] <= y0: continue
            order.append((ln, k, s, X, Y, (shines(k, X, Y) if shines else 1.0) if shines_ else 0, foot or (X, Y - 5), 1.0))
        for k, th in enumerate(things):
            ln, s, X, Y, gl = th[:5]; al = th[6] if len(th) > 6 else 1.0
            X, Y = int(round(X)), int(round(Y))
            foot = ("wall", 0, False) if getattr(s, "wall", False) else (X, int(ln) - 4)                                # a wall that was built is lit along its length
            order.append((ln, 10000 + k, s, X, Y, 0, foot, al))
            if gl is not None and gl.on.any(): order.append((ln + 0.1, 10000 + k, gl, X, Y, th[7] if len(th) > 7 else 1, foot, al))
        for (_, _, s, X, Y, sh, foot, al) in sorted(order, key=lambda i: (i[0], i[1])):
            ys, xs = np.nonzero(s.on)
            V_, U = ys - s.oy + Y - y0, xs - s.ox + X - x0
            ok = (V_ >= 0) & (V_ < high) & (U >= 0) & (U < w)
            if not ok.any(): continue
            V_, U = V_[ok], U[ok]
            if foot[0] == "wall":                                                    # a wall is lit along its length, its front by the floor before it, its top by its own place
                here = light[np.clip(np.where(V_ + y0 >= ln - 16, ln + 12, V_ + y0 + 9) if not foot[2] else V_ + y0 + 8, y0, y0 + high - 1).astype(int) - y0, U]
            else: here = light[max(0, min(high - 1, foot[1] - y0)), max(0, min(w - 1, foot[0] - x0))]
            c = s.rgb[ys[ok], xs[ok]] * np.maximum(here, sh)
            out[V_, U] = c if al >= 1 else out[V_, U] * (1 - al) + c * al
            lit[V_, U] = sh if al >= 1 else lit[V_, U] * (1 - al) + sh * al
        out += self.rays[q] * day
        v.out, v.light = out, light
        if air: air(v)
        if bloom:                                                                  # what shines lights the air round it a little
            e = np.where(lit[..., None] > 0, v.out * lit[..., None], 0).astype(np.float32)
            small = cv2.resize(e, (max(1, w // 4), max(1, high // 4)), interpolation=cv2.INTER_AREA)
            soft = cv2.GaussianBlur(small, (0, 0), 1.6) * 0.55 + cv2.GaussianBlur(small, (0, 0), 5.0) * 0.6
            v.out = v.out + cv2.resize(soft, (w, high), interpolation=cv2.INTER_LINEAR) * bloom
        return np.clip(v.out, 0, 255)


# ------------------------------------------------------------------------------------------------------------ what is in the air

def add(v, x, y, c, a=1.0):
    X, Y = int(round(x)) - v.x0, int(round(y)) - v.y0
    if 0 <= X < v.W and 0 <= Y < v.H: v.out[Y, X] += np.asarray(c, np.float32) * a


def motes(v, n, seed, box, colour, rise=6.0, sway=5.0, a=1.0, twinkle=1.4, big=0.0):
    """Specks of light that drift up in a box of the place (x0, y0, x1, y1), each at its own pace, coming on and going out."""
    x0, y0, x1, y1 = box
    for k in range(n):
        s = 0.5 + h(k, 1, seed)
        x = x0 + h(k, 2, seed) * (x1 - x0) + np.sin(v.t * 0.6 * s + k) * sway
        y = y1 - ((h(k, 3, seed) * (y1 - y0) + v.t * rise * s) % (y1 - y0))
        b = a * max(0, np.sin(v.t * twinkle * s + k * 2.4)) ** 1.5
        if b < 0.05: continue
        add(v, x, y, colour, b)
        if h(k, 4, seed) < big:
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)): add(v, x + dx, y + dy, colour, b * 0.35)


def shaft(v, x, y, wide, long, colour, a=1.0, lean=0.42, seed=0, steps=7):
    """Daylight come down through a crack: a beam from up to the left to the pool it makes at (x, y), in steps as the game's own rays are."""
    up = y - v.yy
    cx = x - up * lean
    half = wide * (0.62 + 0.38 * np.clip(1 - up / long, 0, 1))
    d = np.abs(v.xx - cx) / half
    u = v.xx + up * lean
    streak = 0.80 + 0.24 * np.sin(u * 0.30 + seed) * np.sin(u * 0.13 + v.t * 0.25 + seed) + 0.10 * np.sin(u * 0.8 + seed * 3 + v.t * 0.1)
    k = np.clip(1.15 - d ** 2.2, 0, 1) * streak * np.clip(1 - np.maximum(up, 0) / long, 0, 1) ** 0.9
    foot = ((v.xx - x) / (half * 1.05)) ** 2 + ((v.yy - y) / (half * 0.62)) ** 2
    k = np.maximum(k * np.clip((up + half * 0.4) / (half * 0.4), 0, 1) * (d < 1.06), np.clip(1.15 - foot, 0, 1) * 0.62)
    v.out += (np.floor(np.clip(k, 0, 1) * steps + 0.35) / steps)[..., None] * np.asarray(colour, np.float32) * a


# ------------------------------------------------------------------------------------------------------------ somebody who walks there

def walker(t, path, swings=(), who=1):
    """Where somebody is on a path of (when, (x, y)), and how they stand: x, y, picture."""
    x, y = along(t, *path)
    for (t0, side) in swings:
        u = t - t0
        if 0 <= u < 0.40:
            f = figure(LOOKS[who], "side", "up" if u < 0.14 else "over" if u < 0.22 else "down", tool("pick", "Stone"))
            return x, y, flipped(f) if side < 0 else f
    x1, y1 = along(t + 0.05, *path)
    dx, dy = x1 - x, y1 - y
    if abs(dx) + abs(dy) > 0.3:
        gone = sum(np.hypot(b[1][0] - a[1][0], b[1][1] - a[1][1]) * max(0, min(1, (t - a[0]) / (b[0] - a[0]))) for a, b in zip(path, path[1:]) if t > a[0])
        f = figure(LOOKS[who], "side" if abs(dx) > abs(dy) * 0.8 else "back" if dy < 0 else "front", int(gone / 7) % 4, None)
        return x, y, flipped(f) if dx < 0 and abs(dx) > abs(dy) * 0.8 else f
    back = 0.05
    x2, y2 = x, y
    while back < 60 and abs(x2 - x) + abs(y2 - y) < 0.3 and t - back > path[0][0]: x2, y2 = along(t - back, *path); back += 0.1
    dx, dy = x - x2, y - y2
    f = figure(LOOKS[who], "side" if abs(dx) > abs(dy) * 0.8 else "back" if dy <= 0 else "front", None, None)
    return x, y, flipped(f) if dx < 0 and abs(dx) > abs(dy) * 0.8 else f


def save(im, path, scale=3): Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((im.shape[1] * scale, im.shape[0] * scale), 0).save(path)


FONT = os.path.join(REPO, "assets", "fonts", "Tiny5.ttf")


def caption(im, t, said):
    """What is said on the screen: (from, to, a title, a line under it), low on the left."""
    from PIL import ImageDraw, ImageFont
    for (a, b, title, under) in said:
        if not a <= t <= b: continue
        k = float(min(1, (t - a) / 0.4, (b - t) / 0.4))
        pic = Image.fromarray(im); layer = Image.new("RGBA", pic.size, (0, 0, 0, 0)); d = ImageDraw.Draw(layer)
        H = pic.size[1]
        for (text, y, size, c) in ((title, H - 118, 48, (255, 236, 170)), (under, H - 62, 32, (238, 232, 244))):
            f = ImageFont.truetype(FONT, size)
            for dx, dy in ((3, 3), (0, 3), (3, 0)): d.text((42 + dx, y + dy), text, font=f, fill=(14, 8, 24, int(230 * k)))
            d.text((42, y), text, font=f, fill=(*c, int(255 * k)))
        pic.paste(layer, (0, 0), layer); im = np.asarray(pic)
    return im


def fades(t, seconds, a=0.6, b=0.8): return float(min(1, t / a, max(0, (seconds - t) / b)))


def film(frame, seconds, out, fps=24, scale=3, jobs=2, first=0.0, said=()):
    """Films `frame(t)` on both cores and joins it with ffmpeg: every frame a picture of whole pixels, `scale` times as large."""
    global _FRAME
    _FRAME = (frame, fps, scale, first, said)
    n = int(seconds * fps)
    im = frame(first)
    size = f"{im.shape[1] * scale}x{im.shape[0] * scale}"
    pipe = subprocess.Popen(["ffmpeg", "-y", "-loglevel", "error", "-f", "rawvideo", "-pix_fmt", "rgb24", "-s", size, "-r", str(fps), "-i", "-", "-c:v", "libx264", "-preset", "medium", "-crf", "17", "-pix_fmt", "yuv420p", "-movflags", "+faststart", out], stdin=subprocess.PIPE)
    with mp.get_context("fork").Pool(jobs) as pool:
        for b in pool.imap(_one, range(n), chunksize=4): pipe.stdin.write(b)
    pipe.stdin.close(); pipe.wait()
    return out


def _one(n):
    frame, fps, scale, first, said = _FRAME
    im = np.clip(frame(first + n / fps), 0, 255).astype(np.uint8)
    return caption(cv2.resize(im, None, fx=scale, fy=scale, interpolation=cv2.INTER_NEAREST), first + n / fps, said).tobytes()
