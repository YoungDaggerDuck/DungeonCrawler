# The second of the five looks, moving: Liv brings a tray, the explorer comes in at the door, walks up to the bar and pulls his goggles down (the owner's to judge, 24 December 2026). The hall is the game's own picture of it by evening (build/shots/tavern/whole/evening.png).
#
#   python3 -W ignore tools/mockups/looks_film.py out.mp4

import os
import subprocess
import sys

import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from looks import LIV, HOLGER, W, figure  # noqa: E402
from looks_rows import ROWS  # noqa: E402

EDGE = "#33262f"


def of(n, who, way): return ROWS[n][who][way].strip("\n").split("\n")
def shifted(q, dx): return ("." * dx + q)[:W] if dx > 0 else (q[-dx:] + "." * -dx) if dx < 0 else q
def over(a, b): return "".join(y if y != "." else x for x, y in zip(a, b))
def mirror(f): return {(r, -1 - c): t for (r, c), t in f.items()}


STAND = ["pPPppppqq.", "pPPppppqq.", "pPPp.pqqq.", "OOOo.OOoo.", "Oooo.oooo."]
LEFT = ["pPPppppqq.", "pPPppppqq.", "pPPpXpqqX.", "OOOo.ooo..", "Oooo......"]
RIGHT = ["pPPppppqq.", "pPPppppqq.", "XPPp.pqqq.", ".ooo.OOoo.", ".....oooo."]
SIDE = dict(stand=["..pPPppppq..", "..pPPppppq..", "..pPppppqq..", ".OOOOoOOOo..", ".OoooooOooo."], near=["..pPPppppq..", ".pPPppppqqq.", "pPPp..ppPPq.", "OOo....OOOo.", "Ooo....Ooooo"], together=["..pPPppppq..", "..pPPppppq..", "...pPPppq...", "...OOOOo....", "...Oooooo..."], far=["..pPPppppq..", ".pPPppppqqq.", "pPPp..pqqqq.", "OOOo...oooo.", "Oooo...ooooo"])


def explorer(way, step=None, down=False, blink=False, breath=0):
    """The explorer, standing or at one of the four moments of a step; his goggles up or down."""
    q = of(2, "explorer", way); n = len(q); body = 13; head = q[:body]
    if down: h = of(1, "explorer", way)[:11]; head = ["." * W] * 2 + h
    if blink and way != "back" and not down: head = [r.replace("e", "d") if k == 10 else r.replace("e", "s") if k == 11 else r for k, r in enumerate(head)]
    up = 1 if step in (1, 3) else 0; trunk = q[body:]; grid = [list("." * W) for _ in range(n + 1)]
    def lay(row, text, only=None):
        for i, c in enumerate(text):
            if c != "." and 0 <= row < len(grid) and 0 <= i < W and (only is None or only(i)): grid[row][i] = c
    legs_at = n + 1 - 5; a, b = (8, 18) if way != "side" else (7, 19)
    if way == "side":
        for k, r in enumerate(SIDE[("near", "together", "far", "together")[step] if step is not None else "stand"]): lay(legs_at + k, "." * 7 + r)
    else:
        for k, r in enumerate((LEFT, STAND, RIGHT, STAND)[step] if step is not None else STAND): lay(legs_at + k, "." * 8 + r)
    swing = {0: 1, 2: -1}.get(step, 0)
    for k, r in enumerate(trunk):
        row = body + 1 + k - up; mid = lambda i: (7 <= i <= 17) if way != "side" else (8 <= i <= 17)
        if k < 7: lay(row, r, mid)
        if way == "side":
            low = k >= 5; near = "".join(c if i < 8 else "." for i, c in enumerate(r)); farr = "".join(c if i > 17 else "." for i, c in enumerate(r)); lay(row, shifted(farr, (swing if low else 0)), lambda i: i > 16); lay(row, shifted(near, (-swing if low else 0)))
        else:
            lay(row + (swing if k > 1 else 0), "".join(c if i < 7 else "." for i, c in enumerate(r))); lay(row - (swing if k > 1 else 0), "".join(c if i > 17 else "." for i, c in enumerate(r)))
    for k, r in enumerate(head): lay(1 + k - up + breath, r)
    return figure(["\n".join("".join(r) for r in grid)], {}, edge=EDGE)


def plain(n, who, way, over_, step=None, blink=False, breath=0, feet=2):
    """Somebody whose legs are hardly seen: they bob, and their feet take turns."""
    q = of(n, who, way); cut = len(q) - feet; top = q[:cut]; legs = q[cut:]
    if blink: top = [r.replace("e", "d") if any("e" in p for p in top[:k]) is False and "e" in r else r.replace("e", "s") for k, r in enumerate(top)]
    if step in (0, 2): legs = ["".join(("." if (i < W // 2) == (step == 0) and k == feet - 1 else c) for i, c in enumerate(r)) for k, r in enumerate(legs)]
    if step in (1, 3): top, legs = top + [top[-1]], legs
    return figure(["\n".join(top + legs)], over_, edge=EDGE)


BOX = (370, 92, 602, 324)                                                                                         # what of the whole picture is seen


def walk(path, t0, speed=38.0):
    """Where somebody on a path of places is at a time, which way they face and how far they have gone; None before and the end after."""
    def at(t):
        d = max(0.0, (t - t0) * speed); gone = d
        for a, b in zip(path, path[1:]):
            l = abs(b[0] - a[0]) + abs(b[1] - a[1])
            if d < l: k = d / l; way = "side" if a[1] == b[1] else "front" if b[1] > a[1] else "back"; return a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, way, b[0] < a[0], gone, True
            d -= l
        return (*path[-1], None, False, 0, False)
    return at


def film(out, seconds=16.0, fps=30, k=5):
    hall = np.asarray(Image.open(os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), "build", "shots", "tavern", "whole", "evening.png")).convert("RGB"))[BOX[1]:BOX[3], BOX[0]:BOX[2]].astype(np.float64); h, w = hall.shape[:2]
    he = walk([(150, 262), (150, 186), (117, 186), (117, 82), (110, 82)], 3.2); she = walk([(118, 70), (118, 172), (200, 172), (200, 186)], 0.4)
    pipe = subprocess.Popen(["ffmpeg", "-y", "-loglevel", "error", "-f", "rawvideo", "-pix_fmt", "rgb24", "-s", f"{w * k}x{h * k}", "-r", str(fps), "-i", "-", "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "16", "-movflags", "+faststart", out], stdin=subprocess.PIPE)
    ends = 3.2 + (76 + 33 + 104 + 7) / 38.0
    for i in range(int(seconds * fps)):
        t = i / fps; im = hall.copy(); put = []; breath = 1 if (t % 2.4) > 1.5 else 0; step = lambda gone: int(gone / 4.6) % 4
        x, y, way, left, gone, going = he(t)
        if t > 3.2:
            if going: f = explorer(way, step(gone)); f = mirror(f) if left else f
            else: s = t - ends; f = mirror(explorer("side", breath=breath, blink=0.9 < s < 1.0)) if s < 2.0 else explorer("front", down=4.4 < s < 6.4, blink=(s % 2.1) < 0.13, breath=breath)
            put.append((y, x, f, None))
        x, y, way, left, gone, going = she(t)
        f = plain(5, "liv", way if way in ("front", "side") else "front", LIV, step(gone) if going else None, blink=(t + 0.7) % 2.7 < 0.13); put.append((y, x, mirror(f) if left else f, None))
        there = t > ends - 1.0 and t < ends + 2.4; put.append((33, 60, plain(5, "holger", "side" if there else "front", HOLGER, None, blink=(t % 3.1) < 0.13), 24))
        for y, x, f, cut in sorted(put, key=lambda q: q[0]):
            x, y = int(round(x)), int(round(y)); low = [c for r, c in f if r > -8]; mid, wide = (max(low) + min(low)) / 2, max(low) - min(low) + 1; warm = np.array([1.0, 0.95, 0.88])
            if cut is None:
                for r in range(-3, 2):
                    for c in range(-14, 15):
                        if ((c - mid - 1) / (wide / 2 + 0.4)) ** 2 + ((r + 0.4) / 2.2) ** 2 <= 1 and 0 <= y + r < h and 0 <= x + c < w: im[y + r, x + c] *= 0.6
            for (r, c), tone in f.items():
                if 0 <= y + r < h and 0 <= x + c < w and (cut is None or y + r < cut): im[y + r, x + c] = np.array([int(tone[a:a + 2], 16) for a in (1, 3, 5)]) * warm
        pipe.stdin.write(np.repeat(np.repeat(np.clip(im, 0, 255).astype(np.uint8), k, 0), k, 1).tobytes())
        if i in (45, 140, 190, 290, 345, 430): Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((w * 3, h * 3), 0).save(f"/tmp/probe/fig/film-{i}.png")
    pipe.stdin.close(); pipe.wait()


if __name__ == "__main__": film(sys.argv[1])
