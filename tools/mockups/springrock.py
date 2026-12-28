# A spring in the rock, by the block (27 December 2026; the owner, of the lagoon's waterfall: "waterfall wont work imagine player wants to mine that block etc... Although I love the look of it? Can we figure something out? Also waterfall looks too dragged out on top").
#
# So water does not run over the rock: it comes out of it. A spring is a kind of rock, a block like every other: its top is the rock's own, and from a cleft under the edge of that top the water falls down the block's own front, a tile high, and breaks at its foot. Springs side by side run together
# into one broad fall; take one away with a pick and the fall is so much narrower; the block that was taken can be set into a wall anywhere, and water comes out of it there.
#
# What moves is a loop of sixteen frames, twelve a second. Places are pixels from the west end of the block's front and the line its top ends at, across and down; the foot is at 16.
#
#   python3 -W ignore tools/mockups/springrock.py out.png          one, two and three side by side in the game's own rock, large, in four moments

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import Sheet, h, ramp  # noqa: E402
from waterfall import noise  # noqa: E402

F = np.float32
N, RUN, TALL = 16, 48, 16                                                       # frames in the loop, how many pixels the water falls in it, and how high the front is
COOL = ramp("#123038", "#1d4854", "#2f6d78", "#4b969a", "#78bfb9", "#b2e2d6", "#e2f7ee", "#ffffff")
WARM = ramp("#143a48", "#1f5768", "#357f90", "#55a5ae", "#84c9c8", "#b6e4dc", "#e2f6ee", "#ffffff")
PAD = 14                                                                        # room round the front, for the foam and what it throws up


def sides(n, seed):
    """How far in from the end of a fall of `n` blocks its two sides lie, at each row down: it narrows a little under the cleft and spreads toward its foot."""
    v = np.arange(-2, TALL + 1) + 0.5; into = 2.7 + 0.9 * np.sin(v * 0.42 + seed) - 1.5 * np.clip(v / TALL, 0, 1) ** 1.4 + 0.9 * np.exp(-((v - 5.0) / 2.6) ** 2); return into, into * 0.9 + 0.35 * np.sin(v * 0.6 + seed * 2.1)


def fall(n, k, seed=0, tones=WARM):
    """The water down the front of `n` springs side by side, at frame `k`: a sheet, hard at its edges. Its place is the middle of the foot of them all."""
    W, H = n * 16 + 2 * PAD, TALL + 2 * PAD; s = Sheet(W, H, W // 2, PAD + TALL); yy, xx = np.mgrid[0:H, 0:W]; u, v = xx - PAD + 0.5, yy - PAD + 0.5; go = RUN * (k % N) / N; T = np.full((H, W), -9.0, F); L, R = sides(n, seed); row = np.clip(np.round(v + 1.5).astype(int), 0, len(L) - 1); a, b = L[row], n * 16 - R[row]; wide = n * 16.0
    # the cleft it comes out of: dark, its upper edge a row of low arches as stones make them, a gleam where the water gathers in it
    arch = 2.1 - 1.2 * np.abs(np.sin(u * 0.36 + seed + 0.6)) ** 0.8 + 1.5 * np.clip(3.4 - np.minimum(u - 0.6, wide - 0.6 - u), 0, 3.4) / 3.4; m = (v > arch) & (v < 5.4) & (u > 1.0) & (u < wide - 1.0); T[m] = 0.0; T[m & (v > arch + 1.0) & (np.sin(u * 1.3 + 0.5 * k * 0.785) > 0.86)] = 1.6
    # the fall: threads two pixels broad that lean together a little, each of its own tone; down every other one runs a light, longer than it is broad; at its edge it leaps out and is lightest, below that one sees the rock through it a little, and toward the foot it goes white
    edge = 3.4 + 0.5 * np.sin(u * 0.55 + seed * 1.7); m = (v > edge) & (v < TALL + 0.5) & (u > a) & (u < b); d = v - edge; thread = np.floor(u / 2.0 + 0.45 * np.sin(v * 0.34 + seed) + 40).astype(int).clip(0, 399); own, two = (np.array([h(q, k_, seed + 61) for q in range(400)], F)[thread] for k_ in (7, 8))
    t = 3.0 + 2.1 * (own - 0.5) + 1.5 * np.clip((v - 7.5) / 7.5, 0, 1); runs = ((d - go) / 16.0 + 7 * two) % 1.0; t = np.where((two > 0.30) & (runs < 0.40), t + 1.7 - 1.6 * runs, t); t = np.where((own < 0.16) & (d > 2.5) & (v < 12), t - 0.9, t); near = np.minimum(u - a, b - u); t = np.where(near < 1.0, t - 1.0, t); t = np.where(d < 1.1, 5.6 + 0.9 * np.sin(u * 0.9 + 0.7854 * k), np.where(d < 2.2, t + 1.0, t)); T[m] = np.clip(t, 1.2, 6.6)[m]
    return done(s, T, tones)


def foam(n, k, seed=0, tones=WARM):
    """Where it breaks: white heads that swell and sink in a low arc along its foot, drops thrown up, and rings of foam that run off."""
    W, H = n * 16 + 2 * PAD, TALL + 2 * PAD; s = Sheet(W, H, W // 2, PAD + TALL); yy, xx = np.mgrid[0:H, 0:W]; u, v = xx - PAD + 0.5, yy - PAD + 0.5; T = np.full((H, W), -9.0, F); p = (k % N) / N; wide = n * 16.0; many = 4 + 5 * n
    for j in range(8 * n):                                                       # what runs off over the pool, and goes out
        e = (p + h(j, 1, 41 + seed)) % 1.0; turn = np.pi * (0.06 + 0.88 * h(j, 2, 41 + seed)); far = 3 + 9 * e; x, y = 3 + (wide - 6) * h(j, 4, 41 + seed) + far * np.cos(turn), TALL + 1.5 + 0.8 * far * np.sin(turn); r = 1.25 * (1 - e) + 0.35; m = np.hypot(u - x, (v - y) * 1.2) < r; T[m] = 5.4 if e < 0.5 else 4.4
    for (line, r0, off) in ((TALL + 0.2, 2.3, 0), (TALL + 2.6, 1.9, 3)):
        for j in range(many - off // 2):
            f = h(j, off, 31 + seed); x = 2.2 + (wide - 4.4) * (j + 0.5 + 0.5 * (h(j, off + 1, 31 + seed) - 0.5)) / (many - off // 2); arc = 1.6 * (1 - ((x - wide / 2) / (wide / 2)) ** 2); y = line + arc + 1.3 * (f - 0.5) - 0.9 * np.sin(6.2832 * (p + f)); r = r0 * (0.66 + 0.60 * h(j, off + 2, 31 + seed)) * (0.88 + 0.20 * np.sin(6.2832 * (p + f)))
            d = np.hypot(u - x, (v - y) * 1.15) / r; m = d < 1; t = 5.0 - 2.3 * ((u - x) * 0.5 + (v - y) * 0.85) / r - 0.8 * (d > 0.84); T[m] = np.clip(t, 2.6, 6.6)[m]
    for j in range(2 + 2 * n):
        e = (p * 2 + h(j, 1, 51 + seed)) % 1.0; x, y = 2 + (wide - 4) * h(j, 2, 51 + seed) + 4 * (h(j, 3, 51 + seed) - 0.5) * e, TALL - 1 - (6 + 5 * h(j, 4, 51 + seed)) * 4 * e * (1 - e); T[(np.abs(u - x) < 0.6) & (np.abs(v - y) < 0.6)] = 6.4
    return done(s, T, tones)


def done(s, T, tones): s.on[:] = T > -8; s.rgb[:] = np.asarray(tones)[np.clip(np.round(T), 0, 7).astype(int)]; s.cast = s.glow = None; return s


def lay(things, n, k, x, y, seed=0, tones=WARM):
    """The water of frame `k` of `n` springs whose foot's middle is at (x, y), into the list of what stands in a frame."""
    things.append((y + 0.2, fall(n, k, seed, tones), x, y, None, False)); things.append((y + 6.5, foam(n, k + 3 * seed, seed, tones), x, y, None, False))


def damp(img, x0, y0, n, wall, seed=0):
    """The rock about them: dark and wet beside the water, a little moss along the edge over the cleft. Drawn once, into the place's own picture."""
    H, W = wall.shape; yy, xx = np.mgrid[0:H, 0:W]; u, v = xx - x0 + 0.5, yy - y0 + 0.5; far = np.maximum(np.maximum(-u, u - n * 16), 0); m = wall & (v > 0) & (v < TALL) & (far < 7); k = np.clip(1 - far / 7.0, 0, 1) * 0.42; img[m] = (img * (1 - k[..., None]) + np.array([20, 36, 42], F) * k[..., None])[m]


if __name__ == "__main__":
    from PIL import Image
    g = np.asarray(Image.open("build/shots/stages/lagoon/ground.png").convert("RGB")).astype(F); print(g.shape)
