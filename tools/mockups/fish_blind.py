# The fish of the blind lake (decision 0213): three that live nowhere else, each in one skin as the forty are (fish_forty.py). None has a mouth, and none has eyes that see anything.

import math

import numpy as np

import fish_forty as F
from fish_forty import P, draw, fan, tail
from fish_forty_more import lit_by
from oneskin import Body, Puffs, bars, gill, region, shine, spots, step, strewn
from sculpt import ramp

F.R.update(
    clear=ramp("5c86a8 84aeca aed2e4 d2ecf4 ecfafc fcffff ffffff"), inside=ramp("9c3450 c84e64 ec7a80 ffaea2 ffd8c8 fff2ea ffffff"), blackness=ramp("121a34 1e2a4e 2e3e6c 46588a 6a7eac 9cb0d2 dae6f4"), cold=ramp("2a6c9c 3e98c6 66c4e6 a0e6f8 d2f8ff f4ffff ffffff"),
    bone=ramp("6a6478 8e889a b2acb8 d2ccd2 e8e4e6 f7f4f4 ffffff"), plate=ramp("4a4860 68667e 8c8a9e b2b0be d2d2da eeeef0 ffffff"),
)


def glass_eel(s):
    """All of it is glass, but for its spine and a small red heart."""
    b = Body(s, [(6.9, 1.2), (4.6, 3.4), (1.9, 2.4), (0.2, -0.9), (-2.2, -3.3), (-5.2, -2.0), (-6.6, 1.6)], [(0, 0.5), (0.03, 0.95), (0.09, 1.2), (0.30, 1.1), (0.65, 0.9), (0.90, 0.55), (1, 0.25)], [(0, 0.5), (0.03, 0.85), (0.09, 1.1), (0.30, 1.05), (0.65, 0.85), (0.90, 0.5), (1, 0.25)], 1.0)
    s.fin(*s.along(b, 0.42, 0.99, [(0, 0.2), (0.3, 0.75), (0.8, 0.95), (1, 0.5)], lean=0.5), "clear", "clear", rays=0, tone=0.5); s.fin(*s.along(b, 0.55, 0.99, [(0, 0.2), (0.4, 0.7), (0.8, 0.85), (1, 0.5)], side=-1, lean=0.5), "clear", "clear", rays=0, tone=-0.3)
    s.body(b, "clear", None, tone=-0.1, marks=(region(lambda u, v: (np.abs(v + 0.02) < 0.17) & (u > 0.13) & (u < 0.93), -2.2), spots(((0.14, -0.10, 0.60),), 0.4, "inside"), shine(0.62, (0.16, 0.30, 0.36, 0.52), 1.0)), gloss=1.3)
    fan(s, P(b, 0.15, -0.55), 232, 50, [(0, 0.8), (0.5, 1.5), (1, 0.7)], "clear", "clear", 0.4, 3, shadow=0.4, tone=0.9); return [dict(x=5.9, z=2.4, size=4, white=(214, 238, 250))]


def lamp_carp(s):
    """Black as the water, a cold light on a stalk before its brow, and small ones down its side."""
    b = Body(s, [(5.6, -0.9), (2.8, -0.4), (-0.6, 0.0), (-4.6, 0.2)], [(0, 0.6), (0.05, 1.7), (0.16, 2.9), (0.36, 3.7), (0.62, 2.8), (0.86, 1.3), (1, 0.9)], [(0, 0.6), (0.05, 1.5), (0.18, 2.6), (0.40, 3.1), (0.64, 2.3), (0.87, 1.1), (1, 0.8)], 0.92)
    s.fin(*s.along(b, 0.28, 0.76, [(0, 1.4), (0.2, 3.2), (0.6, 2.8), (1, 1.4)], lean=[(0, 0.3), (1, 1.2)]), "blackness", "cold", rays=7, web=0.10, tone=0.0, fade=(0.3, 1.2)); tail(s, b, 180, 118, [(0, 4.9), (0.2, 4.3), (0.5, 2.2), (0.8, 4.3), (1, 4.9)], "blackness", "cold", rays=9, web=0.08, tone=0.0, fade=(0.3, 1.2))
    s.fin(*s.along(b, 0.60, 0.84, [(0, 1.0), (0.4, 2.5), (1, 0.9)], side=-1, lean=1.0, sink=0.6), "blackness", "cold", rays=4, web=0.08, fade=(0.3, 1.2)); s.tube([(3.0, 2.5), (3.7, 4.6), (5.0, 5.9), (6.9, 5.5)], 0.42, 0.22, "blackness", tone=1.2)
    s.body(b, "blackness", None, tone=-0.6, marks=(gill(0.29), spots(((0.40, 0.04, 0.36), (0.51, 0.09, 0.34), (0.62, 0.12, 0.31), (0.73, 0.13, 0.28), (0.84, 0.13, 0.24)), 2.6, "cold"), shine(0.58, (0.32, 0.44, 0.50, 0.64), 0.9)), shade=lambda q: -0.7 * step(-0.1, -0.95, q.v))
    fan(s, P(b, 0.36, -0.38), 216, 58, [(0, 1.9), (0.4, 3.1), (1, 1.4)], "blackness", "cold", 0.8, 4, shadow=0.8, tone=0.6, fade=(0.3, 1.2)); s.lay((q := Puffs(s, [(7.0, 4.6, 1.15)])).on, s.light(q.y, 0.6) + 1.5, "cold"); s.after.append(lambda out: lit_by(out, s, 7.0, 4.6, "cold", 6.0, 3.4)); return [dict(x=4.1, z=0.55, size=5, white=(190, 236, 250))]


def pale_sturgeon(s):
    """Older than the roof over it: plates of bone along its back, long feelers, and white eyes that have never been used."""
    b = Body(s, [(7.0, -1.6), (3.8, -0.4), (0.0, 0.3), (-5.2, 0.9)], [(0, 0.35), (0.06, 0.9), (0.18, 1.8), (0.34, 2.6), (0.60, 2.1), (0.84, 1.1), (1, 0.65)], [(0, 0.35), (0.06, 0.8), (0.18, 1.5), (0.36, 2.1), (0.62, 1.7), (0.85, 0.9), (1, 0.55)], 1.0)
    tail(s, b, 176, 104, [(0, 3.0), (0.3, 1.9), (0.5, 2.0), (0.8, 5.0), (1, 6.2)], "plate", "bone", rays=8, web=0.06, tone=0.1); s.fin(*s.along(b, 0.70, 0.86, [(0, 0.7), (0.3, 2.6), (1, 0.7)], lean=1.0), "plate", "bone", rays=4, web=0.06); s.fin(*s.along(b, 0.68, 0.84, [(0, 0.6), (0.3, 1.9), (1, 0.6)], side=-1, lean=1.0, sink=0.6), "plate", "bone", rays=3, web=0.06, tone=-0.2)
    s.body(b, "bone", "plate", line=[(0, 0.24), (0.3, 0.30), (1, 0.30)], soft=0.25, lift=0.4, tone=-0.1, marks=(gill(0.29, 0.05), bars((0.38, 0.47, 0.56, 0.65, 0.74, 0.83), 0.020, top=0.95, low=0.30, dt=-1.6, taper=0.2), spots(((0.40, 0.02, 0.42), (0.50, 0.04, 0.40), (0.60, 0.05, 0.37), (0.70, 0.06, 0.33), (0.80, 0.06, 0.29)), 1.3), shine(0.62, (0.32, 0.42, 0.48, 0.58), 0.9)))
    for u in (0.34, 0.45, 0.56, 0.67): s.fin(*s.along(b, u, u + 0.09, [(0, 0.2), (0.4, 0.95), (1, 0.2)], lean=0.5, sink=0.2), "bone", "bone", rays=0, tone=0.8)
    for x, z, dx in ((6.0, -2.3, 0.6), (5.2, -2.4, 0.0)): s.tube([(x, z), (x + dx, z - 1.5), (x + dx - 0.8, z - 3.2)], 0.24, 0.14, "bone", tone=0.8)
    fan(s, P(b, 0.36, -0.50), 212, 44, [(0, 2.0), (0.4, 3.6), (1, 1.4)], "plate", "bone", 0.9, 4, shadow=0.8, tone=0.6); return [dict(x=4.6, z=0.35, size=4, white=(250, 250, 252), rim=(150, 146, 164))]


BLIND = {"glass-eel": glass_eel, "lamp-carp": lamp_carp, "pale-sturgeon": pale_sturgeon}

if __name__ == "__main__":
    import sys
    from PIL import Image
    F.all_of(); z = 9; im = np.zeros((46, 62 * 3, 3), np.uint8); im[:] = (38, 34, 54)
    for k, name in enumerate(BLIND):
        F.FISH[name] = BLIND[name]
        for dx, dy, q in ((1, 2, F.fish(name, F.LARGE)), (44, 26, F.fish(name))):
            for (r, c), t in q.items(): im[dy + r, 62 * k + dx + c] = t
    Image.fromarray(im).resize((im.shape[1] * z, im.shape[0] * z), 0).save(sys.argv[1])
