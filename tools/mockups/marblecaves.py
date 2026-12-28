#!/usr/bin/env python3
"""
Marble for the caves. What the owner asked of it, after many rounds that had too much in them: "really close to [SUGAR],
just more pixelated, and veins closer to the other reference" (the tile he drew himself); "don't show actual lines between
the tiles, they should be drawn so they blend nicely"; "some specs here and there (minor) but just a great pixel art feel";
"too much shading that we don't need to replicate".

So there is one light tone, flat, and in it veins as he draws them (`marbletile.net`) and a few specks. That is all of the
floor. The wall is the same stone broken: large flat faces, each of one tone, a bright line a pixel wide where two meet, the
same veins through them. No clouds, no blotches, nothing blurred, no light lying about in pools.

    python3 -W ignore marblecaves.py <folder> <white|ice|rose|night> [names ...]
"""

import os
import sys

import numpy as np

import deepwall as W_
import marbletile as T_
import shells
import torches as torches_
from deepwall import F, H, ROW, number, pair, pieces
from wonderkit import save

# the floor: the stone, a vein faint, plain and dark, a speck, a white speck. The wall: nine tones, and a second row of them a hint warmer
FLOOR = dict(white=ROW("#ebe8ed #d6d3e0 #b5b4cd #8788ae #dad7e2 #ffffff"), ice=ROW("#e7eef1 #cfdbe4 #a9bfd1 #7899b6 #d5e0e7 #ffffff"), rose=ROW("#f4dcd9 #e8c5c8 #d09dac #a96b8a #ebcccd #fffbf6"), night=ROW("#36395f #4c588a #7d8dbf #dbe2f6 #454b77 #b9c4e4"))
WALL = dict(white=(ROW("#2b2942 #45435f #66647f #8987a0 #aba9bd #c9c6d4 #deDBE4 #f0eef2 #ffffff"), ROW("#302a43 #4b435e #6c637d #90879d #b1a9b9 #cdc6cf #e1dce1 #f2efef #ffffff")), ice=(ROW("#22304a #38496a #556a8b #7a90ac #9fb3c8 #c0cfdc #d9e3ea #eef3f6 #ffffff"), ROW("#273049 #3f4967 #5e6b88 #8391a8 #a7b4c4 #c6d0d9 #dce4e8 #f0f4f5 #ffffff")),
            rose=(ROW("#351a36 #562e4c #7d4a65 #a46d80 #c5939c #dcb3b5 #ecccc9 #f8e4dd #ffffff"), ROW("#3a1b32 #5e3245 #87505c #ae7577 #cd9b94 #e2baae #f0d2c4 #faE8DB #ffffff")), night=(ROW("#0d0d1c #181931 #252748 #343a62 #495483 #6573a4 #8f9cc6 #c3cce8 #f4f6fd"), ROW("#100d1d #1c1733 #2c254b #403761 #585080 #7770a3 #9e9ac6 #cbc9e6 #f6f4fc")))
MIRROR = [0.0]                                                                                      # and how much one sees of what stands on it
LIT = {}                                                                                            # how much of a sheen it has; nothing: none
STAND = dict(white=(5.80, 4.62), ice=(5.75, 4.60), rose=(5.72, 4.50), night=(3.30, 2.25))                      # how light a top is and a front: a step under the floor, and two
SETS = dict(fine=dict(apart=25.0, power=(0.32, 0.98), on=(10, 30), off=(2, 7)), bold=dict(apart=33.0, power=(0.36, 1.10), on=(12, 36), off=(2, 7), links=0.62, thick=1.2))


# the sheen: how light the stone is where light lies on it, and a vein under it, faint, plain, dark
SHEEN = dict(white=ROW("#f8f6fa #e6e3ec #cbcadd #a3a4c3"), ice=ROW("#f5f9fa #dfe8ee #c3d3e0 #99b4cb"), rose=ROW("#fcebe6 #f2d6d6 #dfb6c0 #bf879f"), night=ROW("#4a4f7c #5f6ca0 #93a2cf #e6ebfa"))


def sheen(X, Y, seed, cell=(70, 52), share=0.66, steep=2, large=1.0):
    """
    Light on a polished floor, a very little of it: here and there a broad stroke and a thin one beside it, shorter; now and then a thin one alone. They stand steeper than the veins run, so that nobody takes one for a vein; and a vein under one is seen through it, a step lighter.
    """
    i, j = np.floor(X / cell[0]).astype(int), np.floor(Y / cell[1]).astype(int); out = np.zeros(X.shape, int)
    for dj in (-1, 0, 1):
        for di in (-1, 0, 1):
            I, J = i + di, j + dj + 0 * i; h = lambda k: H(I, J, seed + k); cx, cy = np.floor((I + 0.12 + 0.76 * h(1)) * cell[0]), np.floor((J + 0.12 + 0.76 * h(2)) * cell[1]); u, v = (X - cx).astype(int), (Y - cy).astype(int); up = np.floor((6 + 6 * h(3)) * large).astype(int); w = 2 + np.floor(2.99 * h(4)).astype(int); s = u + np.floor_divide(v, steep); on = h(5) < share; broad = on & (h(6) < 0.80); two = h(7) < 0.45
            a = broad & (np.abs(v) <= up) & (s >= 0) & (s < w); c = on & (v >= -up + 2 + 2 * two) & (v <= up - 4 + 4 * two) & (s >= w + 2) & (s < w + 3 + (w > 3)); out = np.where(a | c, 1, out)
    return out


def floor(X, Y, kind, name, seed=5):
    c = FLOOR[kind]; x0, y0 = int(X.min()), int(Y.min()); v = T_.net(x0, y0, X.shape[1], X.shape[0], seed, **SETS[name]).astype(int); a, b = H(X, Y, seed + 5), H(X, Y, seed + 6); speck = (v == 0) & (a < 1 / 230.0); two = (v == 0) & (H(X - 1, Y, seed + 5) < 1 / 520.0); lit = (v == 0) & (b < 1 / 330.0); img = np.where(lit[..., None], c[5], np.where((speck | two)[..., None], c[4], c[v])); return np.where((sheen(X, Y, seed + 40, **LIT) > 0)[..., None], SHEEN[kind][v], img) if LIT else img


def wall(kind, seed=9851, size=19.0):
    def rock(X, Y):
        c, s = np.cos(0.62), np.sin(0.62); x, y = (X * c + Y * s) * 0.62, (-X * s + Y * c) * 1.05; own, other, e, dx, dy, u, w = pieces(x, y, size, seed, 0.92, 0.0); gx, gy = dx * 0.62 * c - dy * 1.05 * s, dx * 0.62 * s + dy * 1.05 * c; n = np.hypot(gx, gy) + 1e-6; lit = -(0.6 * gx + 0.8 * gy) / n; e = e / n; q = pair(own, other); T = np.round(2.9 * (number(own, 7) - 0.5)) * 0.62
        v = T_.net(int(X.min()), int(Y.min()), X.shape[1], X.shape[0], seed, 30.0, power=(0.30, 0.95), on=(8, 22), off=(2, 8)).astype(int); T = T + (1.0 if kind == "night" else -1.0) * np.array([0, 0.55, 1.05, 1.7])[v] * (e > 1.0); T = np.where((e < 0.95) & (lit > 0.10), np.where(q < 0.72, 2.7, np.maximum(T, 0) + 1.0), np.where((e < 0.95) & (lit < -0.10), T - 1.15, T)); return T, np.where(number(own, 6) < 0.66, 0, 1), own, np.zeros(X.shape, bool), u
    return rock


class Cave(shells.Other):
    def __init__(self, name, kind): self.kind, self.name = kind, name; key = "mc_" + kind; W_.ROCKS[key] = (wall(kind), WALL[kind], 0.0); W_.STAND[key] = STAND[kind]; super().__init__(key, lambda X, Y, land: floor(X, Y, kind, name))
    def turned_over(self, v, things, strong=1.0):
        """What stands on it, seen again in it, very faintly: in four steps, fainter the farther from its foot."""
        bare = self.floor & ~W_.LAST["all"]
        for (s, X, Y) in sorted([(i[2], i[3], i[4]) for i in self.items] + [(th[1], th[2], th[3]) for th in things], key=lambda q: q[2]):
            if not s.on.any(): continue
            a, b = np.nonzero(s.on); low = a.max(); up = low - a
            if low - s.oy < -1: continue                                                               # what only shines of a thing is not the thing
            R_, B = np.round(int(Y) + low - s.oy + 1 + up * 0.80).astype(int) - v.y0, b - s.ox + int(X) - v.x0; ok = (R_ >= 0) & (R_ < v.H) & (B >= 0) & (B < v.W) & (up < 24); R_, B, a, b, up = R_[ok], B[ok], a[ok], b[ok], up[ok]; ok = bare[v.q][R_, B]; R_, B, a, b, up = R_[ok], B[ok], a[ok], b[ok], up[ok]; z = np.where(up < 4, 0.26, np.where(up < 9, 0.19, np.where(up < 15, 0.12, 0.07)))[:, None] * strong; v.img[R_, B] = v.img[R_, B] * (1 - z) + s.rgb[a, b] * z

    def floors(self): self.shade = np.where(self.shade > 0.86, 1.0, np.maximum(self.shade, 0.80)); super().floors()                      # hardly a shade on it but at the foot of a wall


LIGHT = dict(day=((0.95, 0.95, 0.96), 0.07), dark=((0.20, 0.20, 0.28), 0.95))


def room(name, out, kind="white", light="day", torches=((132, 158), (268, 236)), window=(36, 28, 300, 230), frame=0):
    b = Cave(name, kind); around, fire = LIGHT[light]
    for (k, (x, y)) in enumerate(torches): s, g = torches_.standing("high", frame + 3 * k); b.put(s, x / 16, y / 16, glow=g); b.light(x, y - 13, 4.6, (1.0, 0.80, 0.55), fire, see=light == "dark")
    b.still(); things = [b.digging(246, 150, "North", 4, "bronze")]; save(b.picture(window[0], window[1], window[2], window[3], 2.0, things, [(246, 142, 7.0, (0.78, 0.68, 0.56), 0.05)], around, day=0.0, paint=(lambda v: b.turned_over(v, things, MIRROR[0])) if MIRROR[0] else None, air=None, bloom=0.12), out, 1)


if __name__ == "__main__":
    folder, kind, names = sys.argv[1], sys.argv[2], sys.argv[3:]; light = os.environ.get("LIGHT", "day")
    for n in SETS:
        if not names or n in names: room(n, os.path.join(folder, "m_%s_%s%s.png" % (kind[0], n, "" if light == "day" else "_dark")), kind, light); print(n)
