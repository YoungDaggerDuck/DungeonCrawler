# An idea for the last of them all (milestone 31): the island you have lived on is the largest of the backs (decision 0170), and it has been asleep. First look: its head as it comes up out of the sea by the north shore. It is the second mossback's face, eight times as large: a shell of
# stone with the land's own turf and trees on it, a brown head out of the dark under its rim, two amber eyes, two pale jaws. Built as the far lands' things are (far/space.py, swift.py); the trees that stand on it are the game's own.
#
#   python3 -W ignore tools/mockups/open/sleeper.py out.png

import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
import swift  # noqa: E402
from space import Hull, Limb, Round, Stuff, stone  # noqa: E402

STUFF = dict(
    rock=Stuff("#2c2b38 #43434c #5e5f63 #7d7f7b #9fa095 #c2c0aa #dedac2", base=.55, gain=4.6, dark=1.2, shut=1.5, vary=1.1),
    turf=Stuff("#2f5a2c #447a34 #5f9a3e #82b84a #a8d258", base=1.0, gain=2.8, dark=.9, shut=1.0, vary=.5),
    moss=Stuff("#1f3c28 #2f5831 #467a3b #639a48 #88ba58 #b2d67c", base=.7, gain=4.0, dark=1.0, shut=1.2, vary=.8),
    shell=Stuff("#331f30 #532d3a #78403f #9e5a42 #c27e4b #dfa661 #f4d28c", base=.5, gain=5.0, dark=1.1, shut=1.4, vary=.5),
    jaw=Stuff("#6e5a58 #98857a #c4b49c #e6dabc #faf3da", base=.8, gain=3.6, dark=.8, shut=.8, vary=.3),
    dark=Stuff("#1b1626 #241d30 #30263a", base=.3, gain=.8, dark=.5, shut=.4),
    eye=Stuff("#b85a1c #ee9a2c #ffc850 #ffe892 #fff8d4", base=1.4, gain=2.4, dark=0, shut=0, shines=True), slit=Stuff("#2c1420 #4a2026", base=.2, gain=.4, dark=0, shut=0),
    barn=Stuff("#5e5a60 #8c8882 #bab4a2 #e0dac4 #f8f4e2", base=.8, gain=3.4, dark=.8, shut=.9, vary=.9),
)
BOX = (-196, 197, -176, 74)


def parts(open_=1.0, seed=5):
    """All of it: over the water, for what is under it nobody sees. The water lies at the height 0, and the beach is toward us."""
    rng = random.Random(seed); S = []; C, A = np.array((0., -66., 4.)), np.array((168., 86., 74.))
    # the shell: one great round, and over it plates of stone as they lie on the back of the small one, the larger toward its rim; turf where they look up
    S.append(Round(C, A[0] * .95, A[1] * .95, A[2] * .95, of="rock", own=.1)); golden = math.pi * (3 - math.sqrt(5)); N = 330
    for i in range(N):
        z = 1 - 1.02 * (i + .5) / N; r = math.sqrt(max(0, 1 - z * z)); a = i * golden + rng.uniform(-.2, .2); n = np.array((r * math.cos(a), r * math.sin(a), z))
        if n[1] < -.55: continue                                                                     # (behind it nobody looks)
        p = C + A * n * .97; big = 17 * (1.18 - .45 * z) * rng.uniform(.8, 1.2)
        if z > .60 and rng.random() < .55: continue                                                  # up there it is land, and stones only now and then
        S.append(stone(tuple(p), big, big * .86, big * .62, seed * 1000 + i, 15, of="rock", over="moss", share=.05 if z < .4 else .30, own=rng.random(), rough=.16))
    # the land on it
    for x, y, a, b in ((0, -74, 128, 54), (-64, -60, 58, 38), (66, -62, 60, 38), (4, -42, 66, 26)): k = 1 - (x / A[0]) ** 2 - ((y - C[1]) / A[1]) ** 2; S.append(Round((x, y, C[2] + A[2] * math.sqrt(max(.1, k)) - 5.0), a, b, 9.0, of="turf", own=.5))
    # its rim toward us: a row of great blocks, and dark under them
    for i in range(13): t = -1.18 + i * 2.36 / 12; x, y = math.sin(t) * 150, -58 + math.cos(t) * 92; h = 30 - 9 * (abs(t) / 1.18) ** 2; S.append(stone((x, y, h), 19 * rng.uniform(.9, 1.15), 15, 14 * rng.uniform(.9, 1.15), 77 + i, 16, of="rock", over="moss", share=.16, own=rng.random(), rough=.14))
    S.append(Round((0, 22, 14), 88, 22, 24, of="dark"))
    # the head: brown, three plates over the brow, cheeks
    S += [Round((0, 46, 15), 52, 38, 28, of="shell", own=.4), Round((0, 62, 26), 36, 22, 17, of="shell", own=.7), Round((0, 78, 14), 27, 16, 15, of="shell", own=.9)]
    for k in (-1, 1):
        S += [Round((k * 30, 60, 20), 20, 18, 17, of="shell", own=.5), Limb((k * 9, 78, 35), (k * 40, 66, 30), 6.4, 5.0, of="shell", own=1.0), Limb((k * 40, 66, 30), (k * 52, 48, 22), 5.0, 3.4, of="shell", own=.8)]
        # an eye under its brow, and its lid
        lid = 1 - open_
        if open_ > .05: S += [Round((k * 25, 80.5, 23.5 - 5.0 * lid), 10.5, 5.6, 8.2 * (1 - .72 * lid), of="eye", own=.5), Round((k * 25, 85.0, 23.2 - 5.0 * lid), 2.3, 2.2, 6.6 * (1 - .72 * lid), of="slit")]
        S.append(Round((k * 25, 81.0 + .8 * lid, 30.0 - 7.4 * lid), 12.4, 7.6, 5.4 + 3.6 * lid, of="shell", own=.3))
        # the jaws, pale, their ends in the water; a feeler
        S += [Limb((k * 15, 90, 6), (k * 27, 104, 5), 8.0, 7.0, of="jaw", own=.5), Limb((k * 27, 104, 5), (k * 24, 119, 2.5), 7.0, 5.0, of="jaw", own=.6), Limb((k * 24, 119, 2.5), (k * 11, 127, .5), 5.0, 2.0, of="jaw", own=.7)]
        S += [Limb((k * 14, 74, 40), (k * 34, 92, 62), 3.0, 2.3, of="shell", own=.9), Limb((k * 34, 92, 62), (k * 62, 108, 66), 2.3, 1.5, of="shell", own=.9)]
        # its claws, to both sides, set down in the shallows
        S += [Limb((k * 126, -6, 26), (k * 142, 42, 26), 23, 18, of="rock", own=.4), Limb((k * 142, 42, 26), (k * 134, 84, 4), 18, 11, of="rock", own=.6)]
        for i in range(22): f = (i // 2) / 10; d = (i % 2 - .5) * (20 - 8 * f); x, y, z = k * (126 + 18 * math.sin(f * 2.2)) + d, -6 + 88 * f + 3 * (i % 2), 36 - 24 * f * f; S.append(stone((x + rng.uniform(-3, 3), y, z), 14 - 4 * f, 12 - 3 * f, 12 - 5 * f, 400 + i + (k > 0) * 40, 15, of="rock", over="moss", share=.20 * (1 - f), own=rng.random(), rough=.15))
        for j in (-1, 0, 1): S.append(Limb((k * 134 + 8 * j, 86, 5), (k * 133 + 12 * j, 104, 1.0), 5.4, 2.2, of="jaw", own=.5))
    # barnacles where the sea has had it: by handfuls along the foot of the blocks and on the claws
    for i in range(26):
        k = rng.choice((-1, 1)); f = rng.uniform(.35, .95); x, y, z = k * (126 + 18 * math.sin(f * 2.2)) + rng.uniform(-12, 12), 2 + 88 * f, max(2., 30 - 26 * f * f)
        for _ in range(3): r = rng.uniform(1.4, 2.8); S.append(Round((x + rng.uniform(-5, 5), y + 9 + rng.uniform(-2, 2), z * rng.uniform(.3, .8)), r, r, r * .9, of="barn", own=rng.random()))
    return S, C, A


def picture(open_=1.0):
    """Its pixels, {(row, column): (stuff, tone, part, row of the water under it)}, and where the land lies on it."""
    S, C, A = parts(open_); return swift.see(S, STUFF, BOX), C, A


if __name__ == "__main__":
    import time
    from PIL import Image
    t = time.time(); P, C, A = picture(float(sys.argv[2]) if len(sys.argv) > 2 else 1.0); W, H = BOX[1] - BOX[0], BOX[3] - BOX[2]; im = Image.new("RGB", (W, H), (70, 128, 150))
    for (r, c), v in P.items(): im.putpixel((c - BOX[0], r - BOX[2]), STUFF[v[0]].tones[v[1]])
    im.resize((W * 4, H * 4), 0).save(sys.argv[1]); print(im.size, round(time.time() - t, 1), "s")
