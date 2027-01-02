# The Cairn (milestone 31, for steel, in the harder rock), built anew of stones that are stones: cut by planes and lit a tone to a side, as the beach's boulders and the lumps of ore are. Flat ones lie one on another, as somebody lays them to mark a way; nobody laid these. Two lights look out of the
# crack under the topmost, and two more stones hang at its sides, which are its fists. Built as the far lands' things are (far/space.py, swift.py).
#
#   python3 -W ignore tools/mockups/open/cairn.py out.png

import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import swift  # noqa: E402
from oldtoad import turned  # noqa: E402
from space import Round, Stuff, stone  # noqa: E402

STUFF = dict(
    rock=Stuff("#2a2a38 #414352 #5d616d #7d828a #a0a5a6 #c4c7bf #e6e6d8", base=.5, gain=4.9, dark=1.2, shut=1.4, vary=1.1),
    moss=Stuff("#213831 #2f4f3b #446b47 #618a54 #84a768 #aac487", base=.6, gain=3.9, dark=1.0, shut=1.1, vary=.7), dark=Stuff("#15131f #1e1b2b", base=.2, gain=.6, dark=.2, shut=.2),
)
BOX = (-34, 35, -66, 22)
SIZES = ((13.6, 11.0, 5.6), (10.2, 9.0, 4.6), (11.8, 9.2, 4.4), (8.0, 7.2, 4.0), (9.4, 8.2, 6.8))
LIES = ((-13, 5.0), (14.5, 3.0), (-2, -11.5), (5.0, 12.0), (-16, -6.0))


def parts(stones=5, step=0.0, apart=0.0, seed=12, swing=0.0):
    rng = random.Random(seed); S = []; w = math.sin(2 * math.pi * step); z = 0.0; face = None
    use = list(range(5))[5 - stones:]
    for n, i in enumerate(use):
        a, b, h = SIZES[i]; sway = (1 if n % 2 else -1) * w * (.5 + .3 * n); x0, y0 = rng.uniform(-1.3, 1.3) + sway, rng.uniform(-.8, .8); zc = z + h * .80; z += h * 1.52; x, y, hc = x0 * (1 - apart) + LIES[i][0] * apart, y0 * (1 - apart) + LIES[i][1] * apart, zc * (1 - apart) + h * .62 * apart
        S.append(stone((x, y, hc), a, b, h, seed * 10 + i, 15, of="rock", over="moss" if i in (0, 2, 4) else None, share=(.10, 0, .13, 0, .20)[i], own=rng.random(), flat=.55 if i < 4 else .25, rough=.10, turn=.6 * i + .05 * w))
        if i == 3 and not apart: face = (x, y, zc + h * .78)
    for k in (-1, 1):
        lift = swing if k > 0 else 0; x, y, h = (k * 20, 5 - 2 * w * k, 13 + 1.6 * math.sin(2 * math.pi * step + k) + 20 * lift); x, y, h = x * (1 - apart) + k * 8 * apart - 3 * apart, y * (1 - apart) + (3 - 9 * k) * apart, h * (1 - apart) + 3.0 * apart
        S.append(stone((x, y, h), 5.4, 5.0, 4.9, seed * 10 + 7 + k, 13, of="rock", own=.55 + .2 * k, rough=.10))
    return S, face


EYES = {0: ("kkkkkkkkkkk", "kkYykkkYykk", ".koOkkkoOk."), 90: ("kkkkkk", "kkkkYy", ".kkkoO"), 270: ("kkkkkk", "yYkkkk", "Ookkk.")}; TONE = dict(k=(22, 18, 32), Y=(255, 246, 192), y=(255, 214, 92), o=(255, 186, 64), O=(232, 128, 42))


def picture(way=0, step=0.0, apart=0.0, stones=5, swing=0.0):
    """Its pixels as the game sees it when it looks a way: {(row, column): colour}, and which of them shine."""
    S, face = parts(stones, step, apart, swing=swing); a = -math.radians(way); P = swift.see(turned(S, a), STUFF, BOX); out = {k: STUFF[v[0]].tones[v[1]] for k, v in P.items()}; lit = {}
    if face and way % 360 != 180:
        rows = EYES[way % 360]; x, y, z = face; c, s = math.cos(a), math.sin(a); X, Y = x * c - y * s, x * s + y * c; front = {0: 7.6, 90: 4.6, 270: 4.6}[way % 360]; r0 = round(.64 * (Y + front) - z) - 1; c0 = round(X) + {0: -5, 90: 2, 270: -8}[way % 360]
        for j, line in enumerate(rows):
            for i, ch in enumerate(line):
                if ch != ".": out[(r0 + j, c0 + i)] = TONE[ch]
                if ch in "YyoO": lit[(r0 + j, c0 + i)] = TONE[ch]
    return out, lit


if __name__ == "__main__":
    from PIL import Image
    W, H = BOX[1] - BOX[0], BOX[3] - BOX[2]; shown = (picture(0), picture(90), picture(180), picture(270), picture(0, apart=1.0), picture(0, stones=3), picture(0, swing=1.0)); im = Image.new("RGB", (len(shown) * W, H), (78, 88, 110))
    for k, q in enumerate(shown):
        for (r, c), v in q[0].items():
            if 0 <= r - BOX[2] < H and 0 <= c - BOX[0] < W: im.putpixel((c - BOX[0] + k * W, r - BOX[2]), tuple(v))
    im.resize((im.width * 4, im.height * 4), 0).save(sys.argv[1]); print(im.size)
