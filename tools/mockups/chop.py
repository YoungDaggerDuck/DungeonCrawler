# A pick swung up or down the screen (decision 0193; the owner, 29 December 2026: "Can picking/hacking up and down not be more that direction pickaxes instead of sideways pickaxe? Like overhead?", "likely just one [hand]? I just wanted narrow side and that angle you know?").
#
# Dug to a side, a pick is seen from its broad side, and turns round the hand as the owner drew it. Dug toward us or away from us it is swung over the head in a plane we look along, so one sees its narrow side: the handle, longer or shorter as it points across our sight or along it, and the head a
# narrow curved bar over it. So it is made here as the round thing it is, of the owner's own measures (look_tools.py: a handle of ten pixels from the hand to the head, a head of fifteen from tip to tip that bends back toward the hand), and seen from where everything is seen from, at each place of the
# stroke. It is written out in the letters of their tools, so each pick is these pictures in its own colours.
#
#   python3 -W ignore tools/mockups/chop.py out.png            a look at it, in the explorer's hand
#   python3 -W ignore tools/mockups/chop.py --export           src/Game.Client/Art/ToolArt.Chops.g.cs

import math
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
DEEP = 0.64; SIDE, MIDDLE, FINE = 37, 18, 4
LONG, REACH, BENDS = 10.0, 7.7, 2.5                                # from the hand to the head; from its middle to a tip; how far a tip bends back
ASIDE = 13.0                                                       # how far the swing is turned from our sight, in degrees: a hint of its broad side
SUN = np.array([-0.50, 0.40, 0.77])

# Each stroke in five places, from lifted to struck: how far over the pick is, in degrees from straight up, the way they look; and where it is before them (True) or behind.
STROKE = dict(front=(-18, 20, 56, 90, 115), back=(-108, -62, -16, 26, 60))


def pick(way, over, head="pick"):
    """The pick as it is seen, round the hand: {(row, column): letter}; or another thing on the same handle: a hammer, an axe (decision 0196)."""
    f = 1 if way == "front" else -1; a, b = math.radians(over), math.radians(ASIDE) * f
    ahead = np.array([math.sin(b), f * math.cos(b), 0.0]); up = np.array([0, 0, 1.0]); h = math.sin(a) * ahead + math.cos(a) * up; t = math.cos(a) * ahead - math.sin(a) * up; w = np.cross(h, t)
    N = SIDE * FINE; near = np.full((N, N), -99.0); tone = np.zeros((N, N)); what = np.zeros((N, N), int)
    def ball(p, r, of, flat=None):
        c, y = p[0], DEEP * p[1] - p[2]; x0, y0 = (c + MIDDLE + 0.5) * FINE, (y + MIDDLE + 0.5) * FINE; R = int(r * FINE + 2); xs, ys = int(x0), int(y0)
        for j in range(ys - R, ys + R + 1):
            for i in range(xs - R, xs + R + 1):
                if not (0 <= i < N and 0 <= j < N): continue
                dx, dy = (i + 0.5 - x0) / (r * FINE), (j + 0.5 - y0) / (r * FINE); q = dx * dx + dy * dy
                if q > 1: continue
                k = math.sqrt(1 - q); high = p[1] * 0.77 + p[2] * 0.64 + r * k
                if high <= near[j, i]: continue
                n = np.array([dx, 0.77 * k + 0.64 * dy, 0.64 * k - 0.77 * dy]) if flat is None else flat; near[j, i], tone[j, i], what[j, i] = high, float(n @ SUN), of
    for s in np.arange(-3.0, LONG, 0.2): ball(h * s, 1.02 if s > -1.8 else 1.12, 2 if s > -1.6 else 3)
    if head == "pick":
        for s in np.arange(-1.0, 1.001, 0.02):
            r = 1.75 * (1 - 0.70 * abs(s) ** 1.35)
            ball(h * (LONG - BENDS * s * s + 0.6) + t * REACH * s, r, 1)
            for side in (-0.35, 0.35): ball(h * (LONG - BENDS * s * s + 0.6) + t * REACH * s + w * side, r * 0.95, 1)
    elif head == "hammer":                                         # a block, longest the way it strikes, each side of one tone; a band where the handle goes through it
        half = (4.0, 2.3, 2.3)
        for u in np.arange(-half[0], half[0] + 0.01, 0.4):
            for v in np.arange(-half[1], half[1] + 0.01, 0.38):
                for x in np.arange(-half[2], half[2] + 0.01, 0.38):
                    out_ = (abs(u) / half[0], abs(v) / half[1], abs(x) / half[2])
                    if max(out_) < 0.98: continue
                    k = out_.index(max(out_)); side = (t * np.sign(u), h * np.sign(v), w * np.sign(x))[k]; ball(h * (LONG - 0.4 + v) + t * u + w * x, 0.42, 4 if abs(u + 0.2) < 0.85 else 1, side)
    elif head == "axe":                                            # a blade as thin as a blade is, broadest at its edge, and a blunt back
        for u in np.arange(-1.8, 5.61, 0.3):
            tall = 1.3 if u < 0.6 else 1.3 + 3.1 * ((u - 0.6) / 5.0) ** 1.3; thick = 1.15 if u < 0.6 else 1.0 - 0.4 * (u - 0.6) / 5.0
            for v in np.arange(-tall, tall + 0.01, 0.35): ball(h * (LONG - 0.6 + v - (0.10 * max(0.0, u - 0.6))) + t * u, thick, 1)
    out = {}
    for r in range(SIDE):
        for c in range(SIDE):
            cell = what[r * FINE:(r + 1) * FINE, c * FINE:(c + 1) * FINE]; some = cell > 0
            if some.sum() < FINE * FINE * 0.5: continue
            of = max((1, 2, 3, 4), key=lambda k: (cell == k).sum()); lit = tone[r * FINE:(r + 1) * FINE, c * FINE:(c + 1) * FINE][cell == of].mean()
            if of == 1: letter = "d" if lit < 0.10 else "m" if lit < 0.46 else "l" if lit < 0.90 else "w"
            elif of == 2: letter = "p" if lit < 0.15 else "r" if lit < 0.62 else "o"
            elif of == 4: letter = "o" if lit < 0.45 else "y"
            else: letter = "m" if lit < 0.35 else "l" if lit < 0.8 else "w"
            out[r - MIDDLE, c - MIDDLE] = letter
    # The point that strikes is bright, as on the owner's; of an axe all its edge.
    if head == "hammer":
        block = {q for q in out if what[(q[0] + MIDDLE) * FINE + FINE // 2, (q[1] + MIDDLE) * FINE + FINE // 2] in (1, 4)}
        for q in block:
            if out[q] == "l" and ((q[0] - 1, q[1]) not in block or (q[0], q[1] - 1) not in block and (q[0] + 1, q[1]) in block): out[q] = "w"
        return out
    if head == "axe":
        for v in np.arange(-4.4, 4.41, 0.4):
            e = h * (LONG - 1.1 + v) + t * 5.9; q = int(math.floor(DEEP * e[1] - e[2] + 0.5)), int(math.floor(e[0] + 0.5))
            if out.get(q, "") and out[q] in "dml": out[q] = "w"
        return out
    tip = h * (LONG - BENDS + 0.6) + t * REACH; r, c = int(math.floor(DEEP * tip[1] - tip[2] + 0.5)), int(math.floor(tip[0] + 0.5))
    for q in sorted(out, key=lambda q: (q[0] - r) ** 2 + (q[1] - c) ** 2)[:2]:
        if out[q] in "dml": out[q] = "w"
    return out


def rows(im): return ["".join(im.get((r - MIDDLE, c - MIDDLE), ".") for c in range(SIDE)) for r in range(SIDE)]


if __name__ == "__main__":
    if sys.argv[1] == "--export":
        root = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
        out = ["// Written by tools/mockups/chop.py: a pick swung toward us and away from us, its narrow side seen, in five places from lifted to struck, in the letters of the owner's own tools (decision 0193). Never edited by hand. ToolArt.cs is the hub.", "", "namespace Game.Art;", "", "public static partial class ToolArt", "{"]
        for way, name in (("front", "Toward"), ("back", "Away")):
            out += ["    static readonly string[][] Chops%s =" % name, "    ["]
            for over in STROKE[way]:
                w = rows(pick(way, over)); out += ["        ["] + ['            "%s",' % r for r in w] + ["        ],"]
            out += ["    ];", ""]
        out[-1] = "}"; open(os.path.join(root, "src/Game.Client/Art/ToolArt.Chops.g.cs"), "w", newline="\n").write("\n".join(out) + "\n"); sys.exit()
    from PIL import Image
    import explorer as E
    import little_folk as L
    TONES = dict(d="#7a2f38", m="#b4512f", l="#ec8d4c", w="#ffe0a8", p="#1d3550", r="#2b7180", o="#4fb4a4", y="#b6f0cc"); rgb = {k: tuple(int(v[i:i + 2], 16) for i in (1, 3, 5)) for k, v in TONES.items()}
    k, cell, high = 9, 44, 58; d = np.zeros((high * 2, cell * 5, 3), np.uint8); yy, xx = np.mgrid[0:d.shape[0], 0:d.shape[1]]; d[:] = (142, 122, 108); d[(xx // 16 + yy // 16) % 2 == 0] = (150, 130, 115)
    for r, way in enumerate(("front", "back")):
        for n, over in enumerate(STROKE[way]):
            what = dict(E.poses(way))["Chop%d" % n]; o, dress = E.explorer(way, L.Pose(**what)); im = o.draw(dress); y0, x0 = high * (r + 1) - (14 if r == 0 else 6), cell * n + cell // 2
            import sculpt as S
            hand = E.hand(way); hr, hc = S.place(o.body(o.palms[hand])); near = o.body(o.palms[hand])[1]; tool = {(hr + a, hc + b): rgb[t] for (a, b), t in pick(way, over).items()}
            fist = {q: v for q, v in im.items() if abs(q[0] - hr) <= 1 and abs(q[1] - hc) <= 1}
            for part in ((tool, im) if near < -2.5 else (im, tool, fist)):
                for (y, x), v in part.items():
                    if 0 <= y0 + y < d.shape[0] and 0 <= x0 + x < d.shape[1]: d[y0 + y, x0 + x] = v
    Image.fromarray(d).resize((d.shape[1] * k, d.shape[0] * k), 0).save(sys.argv[1])
