#!/usr/bin/env python3
"""
The oasis in sandstone, and how sand and stone can both be had. The owner: "Although this looks fucking amazing! TBD with
sandstone floor? Maybe sand is fine? Let's see and discuss how we could potentially have both", and then: "Not seen
through sand though. Just this softer look!"

One rule: sand is what the wind leaves, and sandstone is what lies under it. In the open there is sand, as it is now.
Along the walls, where the wind sweeps, lie patches of the stone's own floor, bare and clean, whole plates at their edge.
And where somebody digs a block of the wall away there is that floor too, for no wind ever came there: so a cave in it,
or a room one has dug, is stone.

    python3 -W ignore sandstone_oasis.py <out.png> [x0 y0 w h]
"""

import sys

import cv2
import numpy as np

import deepwall as W
import grounds as N
import lively as V
import oasis as O
import shells
import stonefloors as S
from wonderkit import *  # noqa: F401,F403

F = np.float32
DUG = {(x, y) for y in (1, 2, 3) for x in range(27, 34)} | {(x, y) for y in (4, 5, 6) for x in (30, 31)}      # a room somebody dug into the north wall, and the way in


class Sandstone(O.Oasis):
    def still(self):
        X, Y = self.xx.astype(F), self.yy.astype(F); rock_t = np.array([[c == "e" and (x, y) not in DUG for x, c in enumerate(row)] for y, row in enumerate(self.map)]); up = lambda T: np.repeat(np.repeat(T, 16, 0), 16, 1)[:self.H, :self.W]; self.map = ["".join(";" if (x, y) in DUG else c for x, c in enumerate(row)) for y, row in enumerate(self.map)]; self.blocks &= rock_t; rock = up(rock_t); wall = rock | shifted(rock, 0, -8); face = rock & ~shifted(rock, 0, -16); floor = ~wall
        room = up(np.array([[(x, y) in DUG for x in range(self.tw)] for y in range(self.th)])) & floor; plates = lambda i: (lambda x, y: S.stone_plates(x, y, S.STONES["sandstone"][i])); self.stone[room] = True
        # the stone that lies bare: patches by the tile, close to the walls, none under the camp and none in the green; in the room it is all there is
        sand_t = np.array([[c == "-" for c in row] for row in self.map]); far = cv2.distanceTransform((~rock_t).astype(np.uint8), cv2.DIST_L2, 5); camp = np.zeros_like(sand_t); camp[10:18, 13:24] = True; T = N.blobs(self.tw, self.th, 31, 5, 0.9, 1.1, 2.0, sand_t & (far < 4.2) & ~camp) | np.array([[(x, y) in DUG or (y in (6, 7) and 28 <= x <= 32) for x in range(self.tw)] for y in range(self.th)])
        green = self.img[..., 1] > self.img[..., 0] * 1.02; ok = floor & ~green & ~self.pool; c = S.laid(self.img, T, plates(0), X, Y, 2221); shade = N.blobs(self.tw, self.th, 77, 4, 0.7, 1.0, 1.6, cv2.erode(T.astype(np.uint8), np.ones((2, 2), np.uint8)) > 0); red = N.blobs(self.tw, self.th, 90, 5, 0.6, 1.0, 1.6, (cv2.erode(T.astype(np.uint8), np.ones((2, 2), np.uint8)) > 0) & ~shade)
        for (what, i) in ((shade, 1), (red, 3)): c = S.laid(c, what, plates(i), X, Y, 2251 + i)
        self.img[ok] = c[ok]; self.img[room] = np.where(room[..., None], S.laid(S.laid(plates(0)(X, Y), shade, plates(1), X, Y, 2252), red, plates(3), X, Y, 2254), self.img)[room]
        depth = cv2.distanceTransform(wall.astype(np.uint8), cv2.DIST_L2, 5); depth = np.where(face, 0, np.minimum(depth, cv2.distanceTransform((~face).astype(np.uint8), cv2.DIST_L2, 5))); dark = np.clip((18.5 - depth + 2.5 * (N.hash_(X, Y // 2, 41) - 0.5)) / 5.0, 0, 1); self.img[wall] = 0; W.dressed(self.img, X, Y, wall, face, floor, wall & (depth < 20), dark, V.sand(X, Y, 30), "sandstone")
        for (x, y) in ((28.4, 2.9), (29.1, 6.8)): self.put(sprite("sprites/torch-0.*.png"), x, y, shade=False); self.light(x * 16, y * 16 - 13, 7.5, (1.20, 0.80, 0.46), 0.95, 0.14, see=False)
        self.miner = shells.Shells.digging(None, 32 * 16 + 4, 3 * 16 + 8, "East", 5, "stone"); super().still()

    def picture(self, x0, y0, w, high, t, things, lamps, ambient, **k): return super().picture(x0, y0, w, high, t, list(things) + [self.miner], list(lamps) + [(self.miner[2], self.miner[3] - 8, 5.0, (0.9, 0.74, 0.56), 0.35)], ambient, **k)


if __name__ == "__main__":
    out, box = sys.argv[1], [int(a) for a in sys.argv[2:6]] or [250, 0, 420, 300]; p = Sandstone(); key = O.key; O.key = lambda t, *a: float(box[0]) if a[0][1] == 164.0 else float(box[1]) if a[0][1] == 158.0 else key(t, *a); save(p.frame(1.0, box[2], box[3]), out, 1)
