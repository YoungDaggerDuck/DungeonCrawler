#!/usr/bin/env python3
"""
Marble: what it is made of, drawn many ways to choose from.

The owner: "maybe some sort of sheen? Or cleaner way to imitate real marble better? Think our "plates" are maybe not quite
it as I imagine marble as larger coherent chunks? Not sure, help me evaluate and draw many options!"

What makes marble marble: it is one mass, and what is in it runs on through it; its colour lies deep in the stone and is no
line on it; and it is polished, so that light lies on top of it, in long soft streaks and in a faint picture of whatever
stands there. So here nothing is cut into plates unless an option says so, and every floor has the same polish over it:
`streaks` of light, broken where one chunk ends and the next begins, for no two were ever ground to quite the same slope;
the walls' and the things' own pictures in it (`Hall`). For the game: a ground is worked out from its place alone, so a block
may be dug anywhere; the walls' picture is of the ground's; things' pictures are made once.

    python3 -W ignore marble.py <folder> [white|rose|walls] [names ...]
"""

import os
import sys

import cv2
import numpy as np

import deepwall as W_
import grounds as N
import shells
import stonefloors as S
import torches as torches_
from deepwall import number, pair, pieces
from stonefloors import F, H, bit, field, over, plated, smoke, tone, turned
from wonderkit import *  # noqa: F401,F403

TILT = {}                                                                                            # how far each chunk's streaks lie from where its neighbour's do; nothing in it: one mass
R = S.STONES
WARM = dict(white=np.asarray(S.ROW("#cdb492")[0]), rose=np.asarray(S.ROW("#e0bb92")[0]))


# ------------------------------------------------------------------------------------------------------------ what lies in the stone

def mass(X, Y, seed, clouds=1.0, turn=-0.50):
    """The stone itself: clouds in it, broad and soft, all drawn out one way."""
    c, s = np.cos(turn), np.sin(turn); p, q = X * c + Y * s, -X * s + Y * c; q = q + 13 * bit(X, Y, 71, seed) * 0.5 + 6 * bit(X, Y, 27, seed + 1) * 0.5; return 4.35 + clouds * (3.4 * (0.62 * field(p / 3.2, q, 18.0, seed + 2) + 0.38 * field(p / 2.7, q, 8.0, seed + 3) - 0.5) + 0.45 * bit(X, Y, 83, seed + 4))


def veined(t, X, Y, kind, seed, broad=6.5, main=0.85, fine_=0.30, turn=-0.45, long=165.0, wide=54.0):
    """The veins in it: bands of smoke in the white and of milk in the rose, a thread or two in each, and a finer net across them."""
    d, one, two_, q, honey = smoke(X, Y, turn, seed, long, wide, main, broad); d2, one2, *_ = smoke(X, Y, turn + 1.15, seed + 300, 120.0, 47.0, fine_, 2.0); d = np.maximum(d, 0.8 * d2); step = np.where(d > 0.62, 2.7, np.where(d > 0.30, 1.8, np.where(d > 0.04, 0.9, 0.0)))
    if kind == "rose": return t + 1.2 * step + 1.7 * one + 1.1 * two_
    return t - 0.95 * step - 1.5 * one - 1.0 * two_


def chunks(X, Y, long, wide, turn, seed, warp=(5.0, 1.8, 0.5), jitter=0.92):
    """Great pieces drawn out one way: a number for the piece, one for its edge that both sides agree on, how far the edge is in pixels, the light on it, and the place from the piece's middle."""
    x, y = X + warp[0] * bit(X, Y, 37, seed + 1) + warp[1] * bit(X, Y, 12, seed + 2) + warp[2] * bit(X, Y, 4, seed + 3), Y + warp[0] * bit(X, Y, 37, seed + 4) + warp[1] * bit(X, Y, 12, seed + 5) + warp[2] * bit(X, Y, 4, seed + 6); c, s = np.cos(turn), np.sin(turn); a, b = (x * c + y * s) / long, (-x * s + y * c) / wide; own, other, e, dx, dy, u, v = pieces(a, b, 1.0, seed + 7, jitter, 0.0); gx, gy = dx / long * c - dy / wide * s, dx / long * s + dy / wide * c; n = np.hypot(gx, gy) + 1e-9
    return own, pair(own, other), e / n, -(0.6 * gx + 0.8 * gy) / n, (u * long * c - v * wide * s), (u * long * s + v * wide * c), other


# ------------------------------------------------------------------------------------------------------------ the floors

def one_mass(X, Y, r, kind, seed=3401):
    """No joint anywhere: one mass, and its veins."""
    return tone(r, veined(mass(X, Y, seed), X, Y, kind, seed + 60))


def seams(X, Y, r, kind, seed=3401):
    """The same, with a few long seams, a hair wide, some six or eight tiles from each other. One hardly sees them: one sees that the streaks of light jump there."""
    own, q, e, lit, u, v, _ = chunks(X, Y, 118.0, 88.0, 0.35, seed + 400, (6.0, 1.6, 0.3)); TILT["at"] = 74 * (own - 0.5); t = veined(mass(X, Y, seed) + 0.7 * (own - 0.5), X + 3.0 * (number(own, 2) - 0.5), Y + 3.0 * (number(own, 3) - 0.5), kind, seed + 60); return tone(r, np.where(e < 0.62, t - 1.7, np.where((e < 1.6) & (lit > 0.1), t + 1.2, t)))


def divided(X, Y, r, kind, seed=3401):
    """The veins are the only borders there are: they go all round each chunk, broad here and a thread there, and grew it together again."""
    own, q, e, lit, u, v, _ = chunks(X, Y, 92.0, 58.0, -0.42, seed + 500, (9.0, 3.0, 0.7)); TILT["at"] = 60 * (own - 0.5); W = 5.6 * (0.18 + 1.0 * number(q, 1)) * np.clip(0.25 + 1.5 * (field(*turned(X, Y), 27, seed + 20) - 0.22), 0.15, 1.4); rag = 1.5 * bit(X, Y, 7, seed + 21) + 0.8 * bit(X, Y, 3.4, seed + 22); d = np.clip(1 - np.maximum(e + rag * np.clip(W / 4, 0.15, 1), 0) / np.maximum(W, 0.8), 0, 1); step = np.where(d > 0.62, 2.7, np.where(d > 0.30, 1.8, np.where(d > 0.04, 0.9, 0.0))); thread = (e < 0.6) & (field(*turned(X, Y), 17, seed + 42) > 0.36)
    t = mass(X + 700 * number(own, 6), Y + 400 * number(own, 7), seed, 0.8) + 1.1 * (own - 0.5); t = t + (1.2 * step + 1.3 * thread if kind == "rose" else -0.95 * step - 1.3 * thread); d2, one2, *_ = smoke(X, Y, -0.9, seed + 300, 100.0, 40.0, 0.35, 1.8); return tone(r, t + (0.8 if kind == "rose" else -0.7) * (np.where(d2 > 0.3, 1.0, 0.0) + one2) * (d < 0.04))


def breccia(X, Y, r, kind, seed=3401):
    """Broken once into chunks, large and small, and grown together again: between them lies what filled the gaps, darker and a little warm. All of it ground flat and polished as one."""
    x, y = X + 1.6 * bit(X, Y, 13, seed + 7) + 0.5 * bit(X, Y, 4, seed + 8), Y + 1.6 * bit(X, Y, 13, seed + 9) + 0.5 * bit(X, Y, 4, seed + 10); own, other, e, dx, dy, px, py, qx, qy, big = plated(x, y * 1.05, 25.0, seed + 600, 0.52, (15.0, 29.0), (1.0, 11.0)); TILT["at"] = 66 * (own - 0.5); lit = -(0.6 * dx + 0.8 * dy); gap = 0.55 + 2.3 * np.clip(field(X, Y, 21, seed + 611) - 0.30, 0, 1) * 1.6; t = mass(X + 700 * number(own, 6), Y + 400 * number(own, 7), seed, 1.15, -0.5 + 2.4 * (0.5 - 0.5)) + 1.7 * (own - 0.5)
    fill = e < gap; t = np.where(fill, (4.1 if kind == "rose" else 3.3) - 1.6 + 1.2 * (field(X, Y, 6, seed + 612) - 0.5), np.where((e < gap + 1.0) & (lit > 0.05), t + 1.3, t)); img = tone(r, t); return over(img, fill, WARM[kind] * 0.86, 0.42)


def folded(X, Y, r, kind, seed=3601):
    """It was soft once and flowed: long folds of light and grey side by side, close here and wide there, with a vein along a fold's edge."""
    c, s = np.cos(-0.52), np.sin(-0.52); p, q = X * c + Y * s, -X * s + Y * c; q = q + 21 * bit(X, Y, 67, seed) * 0.5 + 7 * bit(X, Y, 25, seed + 1) * 0.5; n = 0.72 * field(p / 3.8, q, 13.0, seed + 3) + 0.28 * field(p / 3.4, q, 6.0, seed + 4); gx, gy = np.gradient(n, axis=1), np.gradient(n, axis=0); g = np.maximum(np.hypot(gx, gy), 0.010); along = np.abs(gx * c + gy * s) / g < 0.5; t = 4.45 + np.clip((n - 0.50) * 13.0, -2.7, 1.9) + 0.6 * (field(p / 5.0, q, 2.8, seed + 5) - 0.5); sign = 1.0 if kind == "rose" else -1.0
    jag = 0.8 * bit(X, Y, 5, seed + 6); d = np.abs((n - 0.44) / g + jag); on = along * N.smooth(0.42, 0.50, field(X, Y, 31, seed + 8)); t = t + sign * on * np.where(d < 0.6, 2.1, np.where(d < 1.8, 1.2, np.where(d < 3.4, 0.6, 0.0))); d2 = np.abs((n - 0.60) / g + jag); return tone(r, t + sign * along * (d2 < 0.55) * (field(X, Y, 19, seed + 9) > 0.52))


def sugar(X, Y, r, kind, seed=3401):
    """As it comes out of the hill: calm, hardly a vein, all of it fine grains, and here and there one that lies so that it catches the light. (In the game these come on and go out as one walks.)"""
    t = 4.7 + 0.5 * (mass(X, Y, seed) - 4.35) + 0.55 * (H(X, Y, seed + 700) - 0.5) + 0.7 * (field(X, Y, 2.6, seed + 701) - 0.5); d, one, *_ = smoke(X, Y, -0.45, seed + 60, 190.0, 80.0, 0.8, 4.5); t = t + (0.9 if kind == "rose" else -0.8) * np.where(d > 0.4, 1.6, np.where(d > 0.05, 0.8, 0)); i, j = np.floor(X / 5).astype(int), np.floor(Y / 5).astype(int); near = field(X, Y, 24, seed + 702); a, b = (X % 5).astype(int), (Y % 5).astype(int); ia, ib = (H(i, j, seed + 703) * 5).astype(int), (H(i, j, seed + 704) * 5).astype(int); bright = H(i, j, seed + 705) < 0.30 * N.smooth(0.40, 0.62, near) + 0.03; d_ = np.abs(a - ia) + np.abs(b - ib); star = H(i, j, seed + 706) < 0.18; return tone(r, np.where(bright & (d_ == 0), 8.0, np.where(bright & star & (d_ == 1), t + 1.7, t)))


def quarry(X, Y, r, kind, seed=3401):
    """As men leave it: cut out in great blocks, by the tile, a row of holes along a cut where the wedges went in, and the faint lines of the saw. The veins go through it all."""
    own, other, e, dx, dy, px, py, qx, qy = S.by_block(X + 0.35 * bit(X, Y, 9, seed + 7), Y + 0.35 * bit(X, Y, 9, seed + 8), 0.05, seed + 800, 0.62, 0.0, 0.0); TILT["at"] = 70 * (own - 0.5); lit = -(0.6 * dx + 0.8 * dy); q = pair(own, other); t = veined(mass(X, Y, seed, 0.8) + 1.0 * (own - 0.5), X + 2.4 * (number(own, 2) - 0.5), Y + 2.4 * (number(own, 3) - 0.5), kind, seed + 60); up = number(own, 4) < 0.5; saw = np.mod(np.where(up, X, Y) + 1.5 * bit(X, Y, 30, seed + 801), 7.0) < 1.0; t = t + np.where(saw & (field(X, Y, 21, seed + 802) > 0.5) & (e > 3), 0.55, 0)
    run = np.where(np.abs(dx) > np.abs(dy), Y, X); hole = (q < 0.45) & (np.mod(run, 6.0) < 2.0) & (e >= 0.6) & (e < 2.6); return tone(r, np.where(e < 0.7, t - 1.9, np.where(hole & (dx + dy < 0), t - 2.0, np.where((e < 1.7) & (lit > 0.1), t + 1.4, np.where((e < 1.6) & (lit < -0.3), t - 0.5, t)))))


# ------------------------------------------------------------------------------------------------------------ the floors that are of tiles
#
# The owner: "I am a little afraid we are going too much off the rails and losing the "tile feel" of the game!" So: the
# same mass and the same polish, and the tiles in it. A chunk is made of whole tiles, its corners round and its edges a
# little restless, as the patches of every other ground are; and nothing is asked of a tile farther than the next.

def of_tiles(X, Y, ids, seed, soft_=3.4, sway=1.5):
    """Which piece each pixel is of, when every tile belongs to one: the one that weighs most near it. So an edge runs along the tiles, a corner is round, and a tile alone is a pebble of one. The piece's number, its neighbour's, how far the edge is in pixels, and the light on it."""
    i0, j0 = int(np.floor(X.min() / 16)) - 3, int(np.floor(Y.min() / 16)) - 3; w, h_ = int(np.floor(X.max() / 16)) - i0 + 4, int(np.floor(Y.max() / 16)) - j0 + 4; jj, ii = np.mgrid[j0:j0 + h_, i0:i0 + w]; T = ids(ii, jj); x, y = X + sway * bit(X, Y, 11, seed + 1) + 0.4 * sway * bit(X, Y, 4, seed + 2), Y + sway * bit(X, Y, 11, seed + 3) + 0.4 * sway * bit(X, Y, 4, seed + 4); i, j = np.floor(x / 16).astype(int), np.floor(y / 16).astype(int); fx, fy = x - 16 * i, y - 16 * j; cdf = lambda d: 1 / (1 + np.exp(-1.7 * d / soft_)); C = []
    for q in (-1, 0, 1):
        for p in (-1, 0, 1): C.append((T[np.clip(j + q - j0, 0, h_ - 1), np.clip(i + p - i0, 0, w - 1)], (cdf(fx - 16 * p) - cdf(fx - 16 * p - 16)) * (cdf(fy - 16 * q) - cdf(fy - 16 * q - 16))))
    best, second, own, other = (np.zeros(X.shape, F) for _ in range(4)); total = [sum(np.where(o == n, a, 0) for (o, a) in C) for (n, _) in C]
    for (n, _), s in zip(C, total): m = s > best + 1e-6; best, own = np.where(m, s, best), np.where(m, n, own)
    for (n, _), s in zip(C, total): m = (n != own) & (s > second); second, other = np.where(m, s, second), np.where(m, n, other)
    third = np.zeros(X.shape, F)
    for (n, _), s in zip(C, total): third = np.where((n != own) & (n != other) & (s > third), s, third)
    TILT["corner"] = third                                                                           # where a third piece has a say: a corner
    e = (best - second) * soft_ / 0.85; gx, gy = cv2.GaussianBlur(np.gradient(np.where(own > other, e, -e), axis=1).astype(F), (0, 0), 0.8), cv2.GaussianBlur(np.gradient(np.where(own > other, e, -e), axis=0).astype(F), (0, 0), 0.8); n = np.hypot(gx, gy) + 1e-6; s = np.where(own > other, 1, -1); return own, other, e, s * (0.6 * gx + 0.8 * gy) / n


def chunk_ids(seed, size=3.3, flat=1.25):
    """Tiles that go together: about ten to a chunk, broader than deep, some of three or four."""
    def ids(I, J):
        x, y = (I + 0.5) / (size * flat), (J + 0.5) / size; a, b = np.floor(x).astype(int), np.floor(y).astype(int); best, own = np.full(I.shape, 1e9), np.zeros(I.shape)
        for q in range(-2, 3):
            for p in range(-2, 3): A, B = a + p, b + q; u, v = np.abs(x - (A + 0.5 + 0.85 * (H(A, B, seed) - 0.5))), np.abs(y - (B + 0.5 + 0.85 * (H(A, B, seed + 1) - 0.5))); d = 0.55 * np.hypot(u, v) + 0.45 * np.maximum(u, v) - 0.22 * H(A, B, seed + 2); m = d < best; best, own = np.where(m, d, best), np.where(m, H(A, B, seed + 3) + 1e-3, own)
        return own.astype(F)
    return ids


def single_ids(seed, join=0.42, broad=0.12):
    """Each tile a piece of its own; now and then two, three or four are one."""
    def ids(I, J): h, a, b = H(I, J, seed + 5), np.floor_divide(I, 2), np.floor_divide(J, 2); four = H(a, b, seed + 11) < broad; return (H(np.where(four, 2 * a, np.where(h < join / 2, I + 1, I)), np.where(four, 2 * b, np.where((h >= join / 2) & (h < join), J + 1, J)), seed + 4) + 1e-3).astype(F)
    return ids


def tiled_chunks(X, Y, r, kind, seed=3401):
    """Great chunks, each of whole tiles, a hair apart. Every one was ground to a slope of its own: a hint of its own shade, and the streaks of light jump at its edge; the veins go through them all, broken by a pixel or two."""
    own, other, e, lit = of_tiles(X, Y, chunk_ids(seed + 900), seed + 901); TILT["at"] = 70 * (own - 0.5); t = veined(mass(X, Y, seed) + 1.15 * (own - 0.5), X + 3.2 * (number(own, 2) - 0.5), Y + 3.2 * (number(own, 3) - 0.5), kind, seed + 60); return tone(r, np.where(e < 0.62, t - 1.9, np.where((e < 1.6) & (lit > 0.1), t + 1.5, np.where((e < 1.6) & (lit < -0.3), t - 0.4, t))))


def tiled_veins(X, Y, r, kind, seed=3401):
    """The same chunks of whole tiles, but grown together: what lies between them is a vein, broad here and a thread there."""
    own, other, e, lit = of_tiles(X, Y, chunk_ids(seed + 900), seed + 901, 4.2, 2.6); TILT["at"] = 70 * (own - 0.5); q = pair(own, other); W = 5.2 * (0.25 + 1.0 * number(q, 1)) * np.clip(0.30 + 1.5 * (field(*turned(X, Y), 27, seed + 20) - 0.22), 0.2, 1.4); rag = 1.4 * bit(X, Y, 7, seed + 21) + 0.8 * bit(X, Y, 3.4, seed + 22); d = np.clip(1 - np.maximum(e + rag * np.clip(W / 4, 0.15, 1), 0) / np.maximum(W, 0.8), 0, 1); step = np.where(d > 0.62, 2.7, np.where(d > 0.30, 1.8, np.where(d > 0.04, 0.9, 0.0))); thread = (e < 0.6) & (field(*turned(X, Y), 17, seed + 42) > 0.33)
    t = mass(X + 700 * number(own, 6), Y + 400 * number(own, 7), seed, 0.8) + 1.1 * (own - 0.5); d2, one2, *_ = smoke(X, Y, -0.6, seed + 300, 120.0, 46.0, 0.6, 2.4); t = t + (0.8 if kind == "rose" else -0.75) * (np.where(d2 > 0.3, 1.2, np.where(d2 > 0.05, 0.6, 0.0)) + one2) * (d < 0.04); return tone(r, t + (1.2 * step + 1.3 * thread if kind == "rose" else -0.95 * step - 1.3 * thread))


def in_the_light(X, Y, r, kind, seed=3401):
    """One mass, and yet of tiles: each was ground on its own, and one sees it only where light lies on the floor. There every tile's streak is a little off its neighbour's, and its edge shines; elsewhere the joint is hardly a shade."""
    own, other, e, lit = of_tiles(X, Y, single_ids(seed + 920, 0.30, 0.10), seed + 921, 2.0, 0.5); TILT["at"], TILT["edge"] = 15 * (own - 0.5), np.where(lit > 0, e, 9.0); t = veined(mass(X, Y, seed) + 0.75 * (own - 0.5), X, Y, kind, seed + 60); return tone(r, np.where(e < 0.62, t - 0.75, t))


def soft_squares(X, Y, r, kind, seed=3401):
    """Tiles, laid and polished, worn round at their corners; some have grown together to two, three or four, and here and there a joint is worn away. The veins of the block they were all cut from still run through them."""
    own, other, e, lit = of_tiles(X, Y, single_ids(seed + 940), seed + 941, 2.6, 0.9); TILT["at"] = 26 * (own - 0.5); worn = N.smooth(0.55, 0.64, field(*turned(X, Y), 25, seed + 942)); k = 1 - 0.85 * worn; t = veined(mass(X, Y, seed, 0.9) + 1.3 * (own - 0.5) * k, X + 2.2 * (number(own, 2) - 0.5), Y + 2.2 * (number(own, 3) - 0.5), kind, seed + 60); return tone(r, np.where(e < 0.62, t - 1.7 * k, np.where((e < 1.6) & (lit > 0.1), t + 1.4 * k, np.where((e < 1.6) & (lit < -0.3), t - 0.45 * k, t))))


# ------------------------------------------------------------------------------------------------------------ from sugar on
#
# The owner, of `sugar` as it was first drawn: "Although I think this one got really fucking close! So start from this
# point". So all of these are it: one calm mass of fine grains, hardly a vein, glints, the streaks of light. What differs
# is how much one feels the tiles, and by what. Every one has patches of another shade by the tile, as ash and earth have.

def grains(X, Y, kind, seed, more=0.0):
    """The stone as it comes out of the hill: calm, of fine grains that lie in little heaps, a vein or two as faint as breath. The tone; and how bright a glint lies there (0: none), most of them where many are."""
    d, one, *_ = smoke(X, Y, -0.45, seed + 60, 190.0, 80.0, 0.8, 5.0); sign = 1.0 if kind == "rose" else -0.9; t = 4.65 + 0.55 * (mass(X, Y, seed) - 4.35) + 0.45 * (H(X, Y, seed + 700) - 0.5) + 0.65 * (field(X, Y, 2.7, seed + 701) - 0.5) + sign * (np.where(d > 0.45, 1.6, np.where(d > 0.20, 1.0, np.where(d > 0.04, 0.5, 0.0))) + 0.5 * one)
    i, j = np.floor(X / 6).astype(int), np.floor(Y / 6).astype(int); a, b = (X - 6 * i).astype(int), (Y - 6 * j).astype(int); u, v = a - 1 - (H(i, j, seed + 703) * 4).astype(int), b - 1 - (H(i, j, seed + 704) * 4).astype(int); k = H(i, j, seed + 705); crowd = N.smooth(0.42, 0.66, field(*turned(X, Y), 26, seed + 702)); there = k < 0.05 + 0.34 * crowd + more; how = H(i, j, seed + 706); flat = np.abs(u) + np.abs(v)
    return t, np.where(there & (flat == 0), 1.0, np.where(there & (how < 0.17) & (flat == 1), 0.45, np.where(there & (how < 0.035) & (flat == 2) & ((u == 0) | (v == 0)), 0.25, 0.0)))


def sprinkled(r, t, g): c = tone(r, t); return c + (np.asarray((255, 253, 252), F) - c) * np.clip(g, 0, 1)[..., None]


def sugar_patches(X, Y, r, kind, seed=3401):
    """Only the patches: the tiles are felt as in ash and in sand."""
    t, g = grains(X, Y, kind, seed); return sprinkled(r, t, g)


def sugar_light(X, Y, r, kind, seed=3401):
    """And its tiles are to be seen where light falls: a joint hardly a shade darker, that shines where a streak of light goes over it, and each tile's streak a little off its neighbour's."""
    own, other, e, lit = of_tiles(X, Y, single_ids(seed + 920, 0.40, 0.14), seed + 921, 2.2, 0.6); TILT["at"], TILT["edge"] = 13 * (own - 0.5), np.where(lit > 0, e, 9.0); t, g = grains(X, Y, kind, seed); t = t + 0.55 * (own - 0.5); return sprinkled(r, np.where(e < 0.62, t - 0.85, np.where((e < 1.6) & (lit > 0.1), t + 0.45, t)), g * (e > 1.0))


def slab_ids(seed):
    """Slabs two tiles deep and two to four long, laid so that no four of them meet; now and then one is parted lengthwise."""
    def ids(I, J):
        b = np.floor_divide(J, 2); off = (H(b, 5, seed) * 4).astype(int); a = np.floor_divide(I + off, 2); a = np.where((H(a, b, seed + 1) < 0.36) & (a % 2 == 0), a + 1, a); low = (H(a, b, seed + 2) < 0.16) * (J - 2 * b); return (H(a, b + 1000 * low, seed + 3) + 1e-3).astype(F)
    return ids


def sugar_slabs(X, Y, r, kind, seed=3401):
    """And it was cut, once, in great slabs along the tiles; a hair between them, worn away in many places. Each has a hint of its own shade, and the streaks of light jump from one to the next."""
    own, other, e, lit = of_tiles(X, Y, slab_ids(seed + 960), seed + 961, 2.0, 0.9); TILT["at"] = 44 * (own - 0.5); k = 1 - 0.9 * N.smooth(0.50, 0.60, field(*turned(X, Y), 23, seed + 962)); t, g = grains(X, Y, kind, seed); t = t + 0.95 * (own - 0.5); return sprinkled(r, np.where(e < 0.62, t - 1.5 * k, np.where((e < 1.6) & (lit > 0.1), t + 1.0 * k, t)), g * (e > 1.0))


def sugar_tiles(X, Y, r, kind, seed=3401):
    """And it is tiles, plainly: worn round at the corners, some of them grown together, their joints soft and in many places gone."""
    own, other, e, lit = of_tiles(X, Y, single_ids(seed + 940, 0.44, 0.16), seed + 941, 2.8, 1.0); TILT["at"] = 22 * (own - 0.5); k = 1 - 0.9 * N.smooth(0.50, 0.62, field(*turned(X, Y), 24, seed + 942)); t, g = grains(X, Y, kind, seed); t = t + 0.95 * (own - 0.5) * (0.4 + 0.6 * k); return sprinkled(r, np.where(e < 0.62, t - 1.5 * k, np.where((e < 1.6) & (lit > 0.1), t + 1.1 * k, np.where((e < 1.6) & (lit < -0.3), t - 0.3 * k, t))), g * (e > 1.0))


# ------------------------------------------------------------------------------------------------------------ in pixels
#
# The owner: "What concerns me the most is how out of place the torch looks .. that flowing has lost a bit of its pixel
# tile game charm". What earth, ash and sand have, and a grain on every pixel, a blur and a soft gradient have not: a few
# flat tones, clean edges between them, and calm. So here is the same marble with nothing in it that is not drawn: a tone
# for the stone, one lighter and one darker for its clouds, two for a vein, streaks that run a pixel to a pixel, a star
# here and there; and the picture of a thing in the floor is the thing, turned over, in steps and not in a mist.

def flat_mass(X, Y, kind, seed, turn=-0.46):
    """The stone in flat tones: 4 is itself; clouds a step lighter and a step darker, drawn out one way; the veins two steps, their edges clean. And how bright a star is where one lies."""
    c, s = np.cos(turn), np.sin(turn); p, q = X * c + Y * s, -X * s + Y * c; q = q + 7 * bit(X, Y, 61, seed + 1) + 2.5 * bit(X, Y, 23, seed + 2); n = 0.68 * field(p / 3.0, q, 17.0, seed + 3) + 0.32 * field(p / 2.6, q, 8.0, seed + 4); t = 4.0 + np.where(n > 0.635, 0.9, 0.0) - np.where(n < 0.365, 0.9, 0.0); sign = 1.0 if kind == "rose" else -1.0
    d, one, two_, vq, _ = smoke(X, Y, turn + 0.02, seed + 60, 170.0, 62.0, 0.88, 5.0); t = np.where(d > 0.12, 4.0 + sign * 1.25, t); t = np.where(d > 0.58, 4.0 + sign * 2.1, t); t = np.where(one > 0.6, 4.0 + sign * 3.0, t)
    i, j = np.floor(X / 19).astype(int), np.floor(Y / 19).astype(int); u, v = np.abs((X - 19 * i).astype(int) - 3 - (H(i, j, seed + 703) * 12).astype(int)), np.abs((Y - 19 * j).astype(int) - 3 - (H(i, j, seed + 704) * 12).astype(int)); k = H(i, j, seed + 705); far = u + v; star = np.where(k < 0.30, np.where(far == 0, 1.0, np.where((k < 0.15) & (far == 1), 0.55, np.where((k < 0.05) & (far == 2) & ((u == 0) | (v == 0)), 0.35, 0.0))), 0.0); return t, star


def streak(X, Y, own, share=0.5):
    """The light on a slab: one broad streak aslant and a thin one beside it, a pixel over for each pixel up, so that its edges are clean; on some slabs only."""
    s = np.mod(X + Y + np.floor(64 * number(own, 5)), 64.0); on = number(own, 4) < share; return np.where(on & (s < 9), 1.0, np.where(on & (s >= 12) & (s < 14), 1.0, 0.0))


def bent(X, Y, seed, loose):
    """The same tiles, and the same of them grown together, but not quite square: the middle of each has strayed a little, so that a joint runs a touch aslant and bends, and a corner is worn round; seldom a small stone lies where four meet. `loose` says how far; at 0.15 one hardly knows why it looks laid by hand."""
    k = 0.45 + 2.4 * loose; x, y = X + k * bit(X, Y, 13, seed + 951) + 0.45 * k * bit(X, Y, 5, seed + 952), Y + k * bit(X, Y, 13, seed + 953) + 0.45 * k * bit(X, Y, 5, seed + 954); own, other, e, dx, dy, *_ = S.by_tile(x, y, loose, seed + 940, 0.44, 0.30 * loose, 0.24); e2 = S.MIDDLE["corner"]; w = 3.0 + 4.0 * loose; h_ = np.maximum(w - np.abs(e2 - e), 0); return own, other, e - h_ * h_ / (4 * w), -(0.6 * dx + 0.8 * dy), np.where(e2 < 2.6, 0.16, np.where(e2 < 3.6, 0.11, 0.0))


def laid_flat(X, Y, r, kind, seed, ids, worn, round_=2.0, sway=0.0, share=0.5, chips=0.30, mixed=1.0, loose=None):
    """Slabs of it, by the tile. Each is whole of one shade: most of the stone's own, some a shade darker or lighter, one in fifteen of its other colour. A joint one pixel wide, with the light on the slab's edge beside it, gone in many places; a corner chipped here and there; and on some the streak that belongs to it."""
    own, other, e, lit, corner = bent(X, Y, seed, loose) if loose is not None else (*of_tiles(X, Y, ids, seed + 961, round_, sway), None); corner = TILT["corner"] if corner is None else corner; sort = lambda o: np.where(number(o, 6) < 0.20 * mixed, 1, np.where((number(o, 6) > 0.80 - 0.18 * mixed) & (number(o, 6) < 0.80), 2, np.where(number(o, 6) > 1 - 0.065 * mixed, 3, 0))); mine = sort(own); k = (field(*turned(X, Y), 23, seed + 962) < worn) | (mine != sort(other)); t, star = flat_mass(X + np.round(3 * (number(own, 2) - 0.5)), Y + np.round(3 * (number(own, 3) - 0.5)), kind, seed); t = t + 1.35 * streak(X, Y, own, share) * (e > 1.8); TILT["flat"] = TILT["slabs"] = True
    chip = (corner > 0.135) & (number(own, 8) < chips); rim = (corner > 0.095) & (number(own, 8) < chips) & ~chip; t = np.where(chip, t - 2.0, np.where((e < 0.60) & k, t - 2.3, np.where(rim | ((e >= 0.60) & (e < 1.65) & (lit > 0.1) & k), t + 1.7, t))); star = star * (e > 1.7) * ~chip; rows = R[kind]; out = sprinkled(rows[0], t, star)
    for i in (1, 2, 3): out = np.where((mine == i)[..., None], sprinkled(rows[i], t, star), out)
    return out


def p_slabs(X, Y, r, kind, seed=3401):
    """Great slabs, two tiles deep and two to four long."""
    return laid_flat(X, Y, r, kind, seed, slab_ids(seed + 960), 0.62)


def p_tiles(X, Y, r, kind, seed=3401):
    """A tile to a slab; now and then two, three or four are one."""
    return laid_flat(X, Y, r, kind, seed, single_ids(seed + 940, 0.44, 0.24), 0.60, 2.2, 0.0, 0.30, 0.25, 0.55)


def p_tiles_a(X, Y, r, kind, seed=3401):
    """The tiles, a touch rugged."""
    return laid_flat(X, Y, r, kind, seed, None, 0.60, share=0.30, chips=0.25, mixed=0.55, loose=0.10)


def p_tiles_b(X, Y, r, kind, seed=3401):
    """The tiles, a little more so."""
    return laid_flat(X, Y, r, kind, seed, None, 0.60, share=0.30, chips=0.25, mixed=0.55, loose=0.19)


def p_chunks(X, Y, r, kind, seed=3401):
    """Chunks of eight or ten tiles, their corners round and their edges a little restless."""
    return laid_flat(X, Y, r, kind, seed, chunk_ids(seed + 900), 1.0, 3.2, 1.2, 0.6)


def p_mass(X, Y, r, kind, seed=3401):
    """No joints: patches by the tile alone, and long streaks over it all."""
    t, star = flat_mass(X, Y, kind, seed); n = np.floor((X + Y) / 96.0); s = X + Y - 96 * n - np.floor(40 * H(n, 1, seed)); there = field(X - Y + 57 * n, n * 31.0, 44, seed + 5) > 0.44; TILT["flat"] = True; return sprinkled(r, t + 1.2 * there * np.where((s > 0) & (s < 17), 1.0, np.where((s > 21) & (s < 25), 1.0, 0.0)), star)


PIXELS = (("p_slabs", p_slabs, "GREAT SLABS", "two tiles deep, two to four long", 1.0), ("p_tiles", p_tiles, "TILES", "one to a tile, some grown together", 1.0), ("p_tiles_a", p_tiles_a, "A TOUCH RUGGED", "", 1.0), ("p_tiles_b", p_tiles_b, "A LITTLE MORE", "", 1.0), ("p_chunks", p_chunks, "CHUNKS", "whole tiles, round corners", 1.0), ("p_mass", p_mass, "ONE MASS", "patches by the tile, no joints", 1.0))
# name, floor, title, words, how strong the polish is
SUGARS = (("s_patches", sugar_patches, "PATCHES", "tiles as in ash and sand", 1.0), ("s_light", sugar_light, "TILES IN THE LIGHT", "they shine where light falls", 1.0), ("s_slabs", sugar_slabs, "GREAT SLABS", "a hair between them, worn", 1.0), ("s_tiles", sugar_tiles, "WORN TILES", "tiles, plainly, but soft", 1.0))
FLOORS = (("tchunks", tiled_chunks, "CHUNKS OF TILES", "whole tiles, a hair apart", 1.0), ("tveins", tiled_veins, "VEINS BETWEEN", "the same, grown together", 1.0), ("tlight", in_the_light, "TILES IN THE LIGHT", "seen where light falls", 1.25), ("tsquares", soft_squares, "SOFT SQUARES", "tiles, polished and worn", 1.0),
          ("mass", one_mass, "ONE MASS", "no joints at all", 1.0), ("seams", seams, "LONG SEAMS", "one mass, a few hairlines", 1.0), ("breccia", breccia, "BROKEN AND HEALED", "chunks in a warm fill", 1.0), ("folded", folded, "FOLDS", "it flowed once", 1.0),
          ("divided", divided, "VEINS DIVIDE IT", "chunks grown together", 1.0), ("mirror", one_mass, "MIRROR", "one mass, polished hard", 2.0), ("sugar", sugar, "SUGAR", "calm, grains that glint", 0.8), ("quarry", quarry, "QUARRY", "cut in great blocks", 0.9))


# ------------------------------------------------------------------------------------------------------------ the polish

def streaks(X, Y, tilt, seed=4001, apart=84.0):
    """Light that lies over a polished floor: long soft streaks aslant, each a broad one and a thin one beside it, far from each other; along its way a streak comes and goes. How strong, 0 to 1, in steps."""
    s, along = X * 0.80 + Y * 0.60 + tilt, -X * 0.60 + Y * 0.80; n = np.floor(s / apart); c = (n + 0.5 + 0.45 * (H(n, 1, seed) - 0.5)) * apart; w = 6.5 + 9.0 * H(n, 2, seed); d = s - c; k = N.smooth(0.30, 0.56, field(along + 57 * n, n * 31.0, 46, seed + 3)) * (H(n, 4, seed) < 0.86); k = np.round(k * 3) / 3; broad = np.where(np.abs(d) < w - 1.5, 0.80, np.where(np.abs(d) < w, 0.45, 0.0)); thin = np.where(np.abs(d - w - 4.5) < 1.1, 0.70, 0.0); return np.maximum(broad, thin) * k


class Hall(shells.Other):
    """A room of it, lit by two torches and what comes from above, so that one sees the polish."""

    def __init__(self, rock, paint, kind, polish=1.0):
        self.kind, self.polish = kind, polish; TILT.clear(); super().__init__(rock, S.ground(lambda x, y, r: paint(x, y, r, kind), kind, None, 9) if False else (lambda X, Y, land: self.grounded(paint, X, Y, land)))

    def grounded(self, paint, X, Y, land):
        """The ground, with patches of it a shade darker, lighter, or of its other colour, by the tile, their edges soft: it is one mass."""
        r = R[self.kind]; img = paint(X, Y, r[0], self.kind); self.tilt, self.edge = TILT.get("at", np.zeros(X.shape, F)), TILT.get("edge"); self.flat = TILT.get("flat", False); on = land.floor_t; free = np.ones_like(on)
        if TILT.get("slabs"): return img                                                              # a slab is of a patch whole: they see to that themselves
        for k, (i, share, small, large) in enumerate(((1, 0.70, 1.3, 2.3), (2, 0.62, 1.2, 2.0), (3, 0.40, 1.2, 1.8))): T = N.blobs(land.tw, land.th, 9 + 40 * k, 8, share, small, large, free); free &= ~(cv2.dilate(T.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0); D = N.inside(T, X, Y, 9 + 40 * k) + 3.4 * (H(np.floor(X / 2), Y, 16 + 40 * k) - 0.5) + 1.6 * (H(X, np.floor(Y / 2), 17 + 40 * k) - 0.5); a = np.where(D > 0, (0.85, 0.80, 0.70)[k], 0.0)[..., None]; img = img * (1 - a) + paint(X, Y, r[i], self.kind) * a
        return img

    def still(self):
        super().still(); self.solid = W_.LAST["all"]; self.bare = self.floor & ~self.solid; self.mirror_walls(0.30 * self.polish, int(13 + 5 * self.polish))

    def mirror_walls(self, strong, reach):
        """A wall's front, turned over in the floor before it: clear at its foot, fainter and more run together the farther from it."""
        far, C_ = np.zeros((self.H, self.W), F), np.zeros((self.H, self.W, 3), F); yy = np.arange(self.H)[:, None]
        for d in range(1, reach + 1): up = np.zeros_like(self.solid); up[d:] = self.solid[:-d]; m = self.bare & up & (far == 0); y, x = np.nonzero(m); C_[y, x] = self.img[np.clip(y - 2 * d + 1, 0, self.H - 1), x]; far[y, x] = d
        if self.flat: z = (np.where(far == 0, 0, np.where(far < 4, 0.34, np.where(far < 8, 0.22, np.where(far < 13, 0.11, 0)))) * self.polish)[..., None]; self.img[:] = self.img * (1 - z) + C_ * z; return
        out, total = np.zeros_like(C_), np.zeros_like(far)
        for (lo, hi, sx, sy) in ((0, 5, 0.6, 0.6), (4, 11, 1.1, 1.6), (10, 60, 1.9, 2.8)): w = np.clip(1 - far / (reach + 1), 0, 1) * np.clip(np.minimum(far - lo, hi - far) / 2.0, 0, 1) * (far > 0); out += cv2.GaussianBlur(C_ * w[..., None], (0, 0), sigmaX=sx, sigmaY=sy); total += cv2.GaussianBlur(w, (0, 0), sigmaX=sx, sigmaY=sy)
        z = np.clip(total, 0, 1) * strong * self.bare; self.img[:] = self.img * (1 - z[..., None]) + out / np.maximum(total, 1e-4)[..., None] * z[..., None]

    def turned_over(self, v, things):
        """What stands on the floor, turned over in it: the thing itself, fainter in four steps the farther from its foot, every second pair of rows a pixel aside."""
        for (s, X, Y) in sorted([(i[2], i[3], i[4]) for i in self.items] + [(th[1], th[2], th[3]) for th in things], key=lambda q: q[2]):
            if not s.on.any(): continue
            a, b = np.nonzero(s.on); low = a.max(); up = low - a; R_, B = np.round(int(Y) + low - s.oy + 1 + up * 0.80).astype(int) - v.y0, b - s.ox + int(X) - v.x0 + np.where((up // 3) % 2 == 1, 1, 0) * (up > 3); ok = (R_ >= 0) & (R_ < v.H) & (B >= 0) & (B < v.W) & (up < 17); R_, B, a, b, up = R_[ok], B[ok], a[ok], b[ok], up[ok]; ok = self.bare[v.q][R_, B]; R_, B, a, b, up = R_[ok], B[ok], a[ok], b[ok], up[ok]; z = np.where(up < 4, 0.34, np.where(up < 8, 0.25, np.where(up < 12, 0.16, 0.08)))[:, None] * self.polish; v.img[R_, B] = v.img[R_, B] * (1 - z) + s.rgb[a, b] * z

    def shone(self, v, things=()):
        if self.flat: self.turned_over(v, things); return
        q = v.q; s = streaks(self.X[q], self.Y[q], self.tilt[q]) * self.bare[q]; near = cv2.GaussianBlur(streaks(self.X[q], self.Y[q], 0 * self.tilt[q]).astype(F), (0, 0), 7.0) if self.edge is not None else 0; s = np.where((self.edge[q] < 1.2) & (near > 0.10), np.maximum(s, np.where(near > 0.28, 1.0, 0.6)) * self.bare[q], s) if self.edge is not None else s; v.img[:] = v.img + (np.asarray((255, 252, 250), F) - v.img) * (s * (0.42 if self.kind == "white" else 0.34) * min(1.5, self.polish))[..., None]; shells.Deeprock.mirrored(self, v, things, min(0.75, 0.36 * self.polish), 26.0 + 8 * self.polish)


LAMPS = ((118, 120, 7.5), (250, 120, 7.5), (330, 170, 7.5), (120, 230, 7.5), (230, 230, 7.5), (330, 290, 7.0), (120, 310, 6.0))


def hall(rock, paint, kind, out, polish=1.0, torches=((132, 158), (268, 236))):
    b = Hall(rock, paint, kind, polish)
    for (x, y, r) in LAMPS: b.light(x, y, r, (0.92, 0.90, 0.92), 0.17)
    for (k, (x, y)) in enumerate(torches): s, g = torches_.standing(TORCH, 3 * k); b.put(s, x / 16, y / 16, glow=g); b.light(x, y - 13, 6.5, (1.0, 0.80, 0.56), 0.44, see=False)
    b.still(); things = [b.digging(246, 150, "North", 4, "bronze")]; im = b.picture(0, 16, None, 22 * 16, 2.0, things, [(246, 142, 7.0, (0.78, 0.68, 0.56), 0.22)], (0.72, 0.72, 0.77), day=0.0, paint=lambda v: b.shone(v, things), air=None, bloom=0.25); save(im, out, 1)


if __name__ == "__main__":
    WALL, TORCH = os.environ.get("WALL", ""), os.environ.get("TORCH", "fork")
    folder, what, names = sys.argv[1], sys.argv[2], sys.argv[3:]
    for (n, f, _, _, k) in PIXELS + SUGARS + FLOORS:
        if not names or n in names: hall(("marble" if what == "white" else "marble_rose") + WALL, f, what, os.path.join(folder, "f_%s_%s%s.png" % (what[0], n, WALL)), k); print(n)
