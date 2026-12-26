# Living, clear water for the skywell's spring: mock-ups only, as films (20 December 2026, 19:16, the owner: "Make the
# water more dynamic and alive! And a bit see through showing eg seashells below!").
#
# The spring as the game lays it (tiles in the rippled sand, flat on it, the pale rim where they meet; decisions 0105 and
# 0106), now clear: under it the sand floor goes on, wet and tinted by the water, with seashells, small pebbles and a
# starfish lying on it; the nearer the shore, the more of the floor shows (the water's own colour deepens with its depth,
# by the chessboard distance from the rim). Over it, all moving and all looping in a few seconds:
#   - light from the surface netted over the floor (caustics), drifting, only where the floor shows;
#   - ripples: short lit strokes over a pixel of shade, drifting with the breeze and winking in and out;
#   - glints: a pixel of white, now and then a small cross, for a moment;
#   - (the rim lapping was taken off at the owner's word, 19:39: the rim is still).
# Every colour is one of a few: the floor seen through the water is quantised to the water's ramp and the floor's tinted
# ramp, so the frames stay pixel art.
#   A clear: the floor shows all over, most near the shore, a third of it still in the middle;
#   B deeper: the floor shows near the shore and only faintly in the middle;
#   A2 clear and calm: A without the net of light (the owner, 19:36: "I like A, but remove those huge griddy waves");
#   A3: A2 with natural edges (the owner, 19:39 and 19:43: "remove the animation around the very edges", "less square more
#       natural! Like our actual in game blocks and corners", "Go back to this water and centre.. just the edges needed
#       fixing"): the same tiles, their corners and steps rounded as the game's blocks are (`natural`), the rim still.
# Only A3 is made now; A, B and A2 were made by the same code with the tiles' square edges and a lapping rim.
#
#   python3 -I tools/mockups/look_water_alive.py [folder]      (build/mockups/water-alive by default)

import importlib.util
import math
import os
import subprocess
import sys

import numpy as np
from PIL import Image
from scipy import ndimage

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


lw = load_module("look_water")
ta, h, hexc = lw.ta, lw.h, lw.hexc
W, H, TILE = lw.W, lw.H, lw.TILE
FRAMES = 48
RIM = hexc("#a6e2d6")
COOL = np.array([0.55, 0.93, 0.95])   # what the floor's colours become seen through the water
SHELL_COOL = np.array([0.86, 0.98, 0.98])   # a shell, pale and near, keeps more of its own colour
WATER = [hexc(c) for c in ("#1f8f98", "#27a0a6", "#32adb0", "#42bab9", "#58c6c2", "#74d3cc")]

# Things on the floor: letters to colours.
SHELL_COLOURS = {"a": hexc("#f2d9c4"), "b": hexc("#e0a98f"), "c": hexc("#b97a68"), "d": hexc("#fff1e0"),
                 "e": hexc("#e8b84f"), "f": hexc("#c4833a"), "g": hexc("#9aa0a2"), "h": hexc("#c8ccc8"), "i": hexc("#6e7476")}
SHELLS = [
    ["..aaa..", ".abbba.", "abcbcba", "abcbcba", ".bcbcb.", "..ccc.."],   # a scallop
    ["..dd...", ".daad..", "dabbad.", ".dbcbd.", "..dcc.d", "....dd."],   # a curled shell
    ["...e...", "..eee..", "eeefeee", ".eefee.", ".ee.ee.", "e.....e"],   # a starfish
    [".hhh.", "hhggh", "hgggi", ".iii."],                                 # a pebble
    ["hh.", "hgi", ".i."],                                                # a small pebble
    [".aa.", "abba", "abca", ".cc."],                                     # a small shell
]


def floor_things(water, rng_seed=7):
    """Where shells and pebbles lie: a few in the floor of the spring, most near the shore, none on the rim."""
    d = ndimage.distance_transform_cdt(water, metric="chessboard")
    out = []
    ys, xs = np.nonzero(water & (d >= 4))
    rng = np.random.default_rng(rng_seed)
    taken = []
    for k in rng.permutation(len(ys))[:4000]:
        y, x = ys[k], xs[k]
        if len(out) >= 12:
            break
        near = d[y, x] <= 14
        if not near and rng.random() > 0.25:
            continue
        if any(abs(y - a) < 14 and abs(x - b) < 14 for a, b in taken):
            continue
        s = SHELLS[int(rng.integers(len(SHELLS)))]
        if all(water[y + yy, x + xx] and d[y + yy, x + xx] >= 3 for yy in range(len(s)) for xx in range(len(s[0]))):
            out.append((y, x, s))
            taken.append((y, x))
    return out


def floor(water, things):
    """The sand under the water, wet (a step darker), with the things on it; as colours, and a mask of the things."""
    sand_tones = [hexc(t) * 0.82 for t in lw.sand.WARM]
    st = lw.sand.sand_tile(True)
    yy, xx = np.mgrid[0:H, 0:W]
    img = np.array(sand_tones)[st[yy % TILE, xx % TILE]]
    thing = np.zeros((H, W), bool)
    for y, x, s in things:
        for a, row in enumerate(s):
            for b, ch in enumerate(row):
                if ch != ".":
                    img[y + a, x + b] = SHELL_COLOURS[ch]
                    thing[y + a, x + b] = True
        # a small shade under each, down and to the right
        for b in range(len(s[0])):
            if not thing[y + len(s), x + b + 1]:
                img[y + len(s), x + b + 1] = img[y + len(s), x + b + 1] * 0.85
    return img, thing


def palette(things_colours):
    """Every colour a frame may hold: the water's ramp, the floor's sand and things tinted by shallow and deeper water."""
    cols = list(WATER) + [RIM, hexc("#c8f0e8"), hexc("#ffffff"), hexc("#8fd8cf")]
    for base, cool in [(hexc(t) * 0.82, COOL) for t in lw.sand.WARM] + [(c, SHELL_COOL) for c in things_colours]:
        seen = base * cool
        for a in (0.0, 0.3, 0.55):
            for wcol in (WATER[2], WATER[4]):
                cols.append(seen * (1 - a) + wcol * a)
    return np.array(cols)


def quantise(img, pal):
    flat = img.reshape(-1, 3)
    d = ((flat[:, None, :] - pal[None, :, :]) ** 2).sum(-1)
    return pal[np.argmin(d, 1)].reshape(img.shape)


def frame(base, water, d, fl, thing, pal, t, clear, inner, caustics=True):
    """One frame of the water at time t (0..1 over the loop)."""
    T = 2 * math.pi * t
    yy, xx = np.mgrid[0:H, 0:W].astype(float)
    # how much of the floor shows: all at the shore, fading to none `clear` pixels in
    least = 0.32 if clear > 8 else 0.14
    show = np.clip(0.85 - (d - 2) / (clear * 1.6), least, 0.85)
    show = np.where(thing, np.maximum(0.85, show), show)
    depth = np.clip((d - 2) / 18.0, 0, 1)
    wc = np.array(WATER)
    lvl = (5 - depth * 4.6)
    lo = np.floor(lvl).astype(int).clip(0, 5)
    hi = (lo + 1).clip(0, 5)
    f = (lvl - lo)[..., None]
    wcol = wc[lo] * (1 - f) + wc[hi] * f
    seen = np.where(thing[..., None], fl * SHELL_COOL, fl * COOL)
    img = seen * show[..., None] + wcol * (1 - show[..., None])
    # caustics: a net of light over the floor where it shows, drifting
    a1 = np.sin(xx / 6.0 + np.sin(yy / 7.0 + T) * 1.3 + T)
    a2 = np.sin(yy / 5.0 + np.sin(xx / 8.0 - T) * 1.3 - T)
    if caustics:
        net = ((np.abs(a1) < 0.11) | (np.abs(a2) < 0.11)) & (show > 0.2) & ~thing
        img[net] = img[net] * 0.62 + hexc("#d2f6ee") * 0.38
    img = quantise(img, pal)
    # ripples: short lit strokes over a pixel of shade, in rows, drifting right by a tile over the loop, winking
    for row in range(2, H, 8):
        for k in range(0, W, 11):
            ph = h(k, row, 31)
            if ph > 0.4:
                continue
            x0 = int(k + 16 * t + 5 * h(k, row, 32)) % W
            on = math.sin(T * 2 + ph * 12) > -0.1
            if not on:
                continue
            n = 3 + int(h(k, row, 33) * 3)
            for j in range(n):
                x = (x0 + j) % W
                y = row + int(h(k, row, 34) * 3)
                if y + 1 < H and water[y, x] and d[y, x] > 3 and water[y + 1, x]:
                    img[y, x] = hexc("#a6e2d6") if 0 < j < n - 1 else hexc("#6cc9c4")
                    if 0 < j < n - 1 and d[y + 1, x] > 3:
                        img[y + 1, x] = WATER[0] if depth[y + 1, x] > 0.3 else WATER[2]
    # glints: a moment of white, now and then a small cross
    for k in range(40):
        gy, gx = int(h(k, 1, 41) * H), int(h(k, 2, 42) * W)
        if not water[gy, gx] or d[gy, gx] < 4:
            continue
        p = (t * 3 + h(k, 3, 43)) % 1.0
        if p < 0.06:
            img[gy, gx] = hexc("#ffffff")
            if p < 0.03 and k % 3 == 0:
                for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    if water[gy + dy, gx + dx]:
                        img[gy + dy, gx + dx] = hexc("#c8f0e8")
    # the rim, lapping: a pixel wider where a slow wave along the shore is high
    # (the owner, 19:39: "remove the animation around the very edges": the rim no longer laps; it is still)
    img[d == 1] = RIM
    out = base.copy()
    m = water & ~inner
    out[m] = img[m]
    return out


def film(name, base, water, palms_layer, things, clear, folder, caustics=True):
    d = ndimage.distance_transform_cdt(water, metric="chessboard").astype(float)
    fl, thing = floor(water, things)
    pal = palette(SHELL_COLOURS.values())
    over, cover = palms_layer
    frames = []
    for i in range(FRAMES):
        img = frame(base, water, d, fl, thing, pal, i / FRAMES, clear, cover, caustics)
        img[cover] = over[cover]
        frames.append(img)
    # the films crop to the spring and its palms, three times the size
    ys, xs = np.nonzero(water)
    y0, y1 = max(0, ys.min() - 70), min(H, ys.max() + 50)
    x0, x1 = max(0, xs.min() - 60), min(W, xs.max() + 60)
    ims = [ta.to_image(f[y0:y1, x0:x1], 3) for f in frames]
    ims[0].save(os.path.join(folder, f"{name}.gif"), save_all=True, append_images=ims[1:], duration=110, loop=0, disposal=1)
    tmp = os.path.join(folder, f"{name}-frames")
    os.makedirs(tmp, exist_ok=True)
    for i, im in enumerate(ims):
        im.save(os.path.join(tmp, f"{i:03d}.png"))
    subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-framerate", "9", "-i", os.path.join(tmp, "%03d.png"),
                    "-vf", "loop=2:48:0,pad=ceil(iw/2)*2:ceil(ih/2)*2", "-c:v", "libx264", "-preset", "veryfast", "-crf", "16",
                    "-pix_fmt", "yuv420p", os.path.join(folder, f"{name}.mp4")], check=True)
    ims[0].save(os.path.join(folder, f"{name}-still.png"))
    print(f"look_water_alive: {name}.gif, {name}.mp4")


def natural(water, reach=0.9, seed=11):
    """The spring's tiles with the corners the game's blocks have: its tiles weighed by a smooth bump reaching `reach` tiles
    either side of each pixel (as the game's round shore weighs them, TerrainPainter.RoundShore), the shore where half the
    weight is water, moved in or out a pixel by a slow wobble, so its sides keep the tiles' runs and only their corners
    and steps are rounded."""
    k = np.arange(-2 * TILE, 2 * TILE + 1)
    t = np.abs(k / TILE) / reach * 1.5
    w = np.where(t <= 0.5, 0.75 - t * t, np.where(t <= 1.5, 0.5 * (1.5 - t) ** 2, 0.0))
    w /= w.sum()
    occ = water.astype(float)
    occ = ndimage.convolve1d(ndimage.convolve1d(occ, w, axis=0, mode="constant"), w, axis=1, mode="constant")
    yy, xx = np.mgrid[0:H, 0:W]
    wobble = 0.06 * (np.sin(xx / 9.0 + np.sin(yy / 13.0) * 2 + seed) + np.sin(yy / 7.0 - xx / 17.0))
    return occ + wobble > 0.5


def main(folder):
    os.makedirs(folder, exist_ok=True)
    base, tiles, st, tones = lw.ground()
    water = natural(tiles)
    with_palms = lw.palms(base.copy(), water)
    # the palms over the water: what the palms drew where the water is
    cover = water & (np.abs(with_palms - base).sum(-1) > 0)
    things = floor_things(water)
    for name, clear, caustics in (("A3-natural-edges", 12.0, False),):
        film(name, with_palms, water, (with_palms, cover), things, clear, folder, caustics)


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "water-alive"))
