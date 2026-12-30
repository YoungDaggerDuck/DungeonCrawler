#!/usr/bin/env python3
"""
The old shell (milestone 29, decision 0229; the owner chose it of picture 124: "Feed the mossy hill glowcaps, and it stands up. It walks off through the rock and leaves a tunnel behind it. Follow it: it knows a place"): a tortoise as large as a house, that has slept for so long that it is a hill. Sculpted as the backs are (mossback.py: the same sun, the same tones, a walk that is a body that moves), from the south,
the east, the west and the north: asleep, breathing, its head out a little, looking up, half up, standing, and six steps of a walk.

    python3 -W ignore tools/mockups/oldshell.py out.png          a sheet of it
    python3 -W ignore tools/mockups/oldshell.py out.png export   and OldShellDrawings.g.cs, for the game
"""

import base64
import math
import os
import sys
import zlib

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import mossback as M  # noqa: E402
import sculpt as S  # noqa: E402
from sculpt import Frame, Sculpt, ramp, turn  # noqa: E402

CANVAS = (104, 100, 76, 52)
SHELL = ramp("25242e 383840 505046 6d6a52 8f8765 b5a87f dccfa4"); SKIN = ramp("26272c 3a3f3a 555c48 747a58 979a6e bdbb8c e4deb4"); CLAW = ramp("3a3230 5a4c42 7e6c58 a69274 c8b692 e4d6b4 fbf2d8"); LEAF = M.LEAF; MOSS = M.MOSS; CAP = M.CAP; STALK = M.STALK
DRESS = dict(shell=SHELL, skin=SKIN, claw=CLAW, moss=MOSS, leaf=LEAF, cap=CAP, stalk=STALK, dark=M.DARK, beard=MOSS)
RX, RY, RZ = 27.0, 24.5, 21.0
# Its plates: five down the middle of its back, four to either side; in parts of its round.
PLATES = [(0, 0.80), (0, 0.40), (0, 0.0), (0, -0.40), (0, -0.80)] + [(e * 0.52, y) for e in (-1, 1) for y in (0.56, 0.18, -0.22, -0.60)] + [(e * 0.90, y) for e in (-1, 1) for y in (0.34, -0.04, -0.42)]
STEPS = 6


class Heavy:
    """What its parts do in a step of its walk: it is heavy, and nothing of it hurries."""
    def __init__(s, k):
        at = k / STEPS; b = math.cos(4 * math.pi * at); w = math.cos(2 * math.pi * at); s.body = M.Motion(squash=(1.0 + 0.008 * b, 1.0, 1.0 - 0.018 * b), yaw=1.6 * w, roll=2.6 * w, pitch=0.8 * b, by=(0.9 * w, 0, -0.9 * b)); s.head = M.Two(M.Motion(yaw=3.0 * math.cos(2 * math.pi * (at - 0.06)), pitch=2.4 * math.cos(4 * math.pi * (at - 0.10)), by=(0, 0.8 * math.cos(4 * math.pi * (at - 0.08)), -0.7 * b), about=(0, 20.0, 12.0)), s.body)
        s.cap = M.Two(M.Motion(by=(0.5 * math.cos(2 * math.pi * (at - 0.12)), 0, -0.4 * math.cos(4 * math.pi * (at - 0.12)))), s.body)


def step(k, side, front, pose):
    """How far ahead and how high a foot is: each half of its feet carries while the other goes."""
    if pose is None: return 0.0, 0.0
    u = (pose / STEPS + 0.5 * ((side > 0) != front)) % 1.0; return (6.0 * (1 - 4 * u), 0.0) if u < 0.5 else (6.0 * (4 * u - 3), 3.4 * math.sin(math.pi * (2 * u - 1)))


def tortoise(out=1.0, up=1.0, pose=None, breath=0.0, eyes=2, look=0.0):
    """`out`: how far its head and its legs are out of its shell, from none (a hill) to 1; `up`: how far it has got up; `breath`: how far it has drawn breath; `eyes`: 0 shut, 1 half, 2 open; `look`: how far it has its head up."""
    s = Sculpt(); s.far = {}; s.motion = {}; rise = 7.5 * up; f = Frame((0, 0, rise - 2.2 * (1 - up)), turn()); m = Heavy(pose) if pose is not None else None; big = 1 + 0.030 * breath
    if m: s.motion = dict(body=m.body, head=m.head, cap=m.cap, moss=m.body)
    body = m.body if m else M.STILL
    if up > 0.05 or out > 0.4:
        s.part = "legs"
        for side in (-1, 1):
            for front in (True, False):
                y = 11.0 if front else -14.0; go, lift = step(0, side, front, pose); go *= 1.0; a = body((side * 15.0, y * 0.8, 6.0 + rise * 0.8)); c = np.array((side * (20.5 if front else 19.5), y * 1.16 + go, 2.4 + lift)); b = (np.asarray(a) + c) / 2 + np.array((side * 3.2, 0.2 * go, 2.2 + 0.3 * lift))
                s.group(k=1.6); s.far[s.g] = side; fold = lambda p, n, along: np.where(np.mod(p[:, 2] * 0.9 + 0.12 * p[:, 0] + 40, 3.1) < 0.8, -0.8, 0.0); s.limb((*a, 7.2), (*b, 6.6), "skin", tex=fold); s.limb((*b, 6.6), (*c, 5.6), "skin", tex=fold); s.egg((c[0], c[1] + 0.6, 1.8 + lift), (6.4, 6.6, 2.4), "skin", tone=-0.2)
                for q in (-1, 0, 1): s.group(k=0.3); s.far[s.g] = side; s.egg((c[0] + q * 3.6 + side * 0.6, c[1] + 5.4 - 0.9 * abs(q), 1.5 + lift), (1.7, 1.9, 1.5), "claw", tone=0.3)
        s.group(k=1.0); s.limb((*body((0, -22, 5 + rise * 0.7)), 3.4), (*body((0.6, -30.5, 2.6 + rise * 0.35)), 1.5), "skin")
    def plates(p, n, along):
        a, b = p[:, 0] / RX, (p[:, 1] + 1.0) / RY; d = np.stack([np.hypot((a - q) * 1.05, b - r) for q, r in PLATES], -1); near = np.sort(d, -1); gap = near[:, 1] - near[:, 0]
        return np.where(gap < 0.055, -2.1, np.where(np.abs(near[:, 0] - 0.15) < 0.022, -0.8, np.where(near[:, 0] < 0.09, 0.55, 0.0))) + np.where((gap > 0.055) & (gap < 0.10), 0.5, 0.0)
    s.part = "body"; s.group(f, k=1.2); s.egg((0, -1.0, 4.2), (RX * big, RY * big, RZ * big), "shell", tex=plates); s.box((0, -1, -20.0), (40, 40, 20.6), "shell", soft=0.4, op=S.CUT)
    rim = lambda p, n, along: np.where(np.mod(np.arctan2(p[:, 1] + 1.0, p[:, 0]) * 24 / (2 * np.pi) + 40, 1.0) < 0.11, -1.9, 0.0); s.group(f, k=0.5); s.disc((0, -1.0, 2.6), RX * 1.03 * big, 2.3, "shell", tone=0.75, narrow=RY / RX, tex=rim)
    s.part = "moss"; ed = lambda x: 0.36 + 0.30 * np.sin(5.2 * x + 0.6) - 0.10 * x * x; M.cushion(s, f, (-1.0, -3.0, 4.6 + 0.4 * breath), (RX * 0.955 * big, RY * 0.95 * big, RZ * 0.985 * big), 178, 3.3, 5, low=0.13, edge=ed, sink=0.34, deep=1.25, vary=0.22)
    for x, y, r in ((13, 13.4, 3.4), (-17, 10.5, 3.6), (4, 17.2, 2.8)):
        z = 4.6 + RZ * math.sqrt(max(0, 1 - (x / RX) ** 2 - ((y + 1) / RY) ** 2)); s.group(f, k=0.4); s.egg((x, y, z - r * 0.5), (r, r, r * 0.8), "moss", tone=0.1)
    top = lambda x, y: 4.4 + RZ * big * math.sqrt(max(0, 1 - (x / RX) ** 2 - ((y + 1) / RY) ** 2)) + 0.5 * breath
    for x, y, tall, wide, lean in ((-9.5, -7.0, 8.0, 6.2, -0.9), (-16.2, -10.6, 5.0, 4.2, -0.8), (-4.0, -13.4, 4.2, 3.4, 0.4), (12.6, -9.0, 6.2, 5.0, 0.9), (18.6, -4.4, 3.8, 3.2, 0.8), (-19.0, -2.0, 3.0, 2.6, -0.6)): M.glowcap(s, f, x, y, top(x, y) - 1.4, tall, wide, lean)
    for k in range(7):                                                                                                 # a fern, that has grown there for years
        a = -1.25 + 0.42 * k; fx, fy, fz = 3.4, -4.6, top(3.4, -4.6) - 0.8; s.part = "cap"; s.group(f, k=0.15); s.bent((fx, fy, fz, 0.8), (fx + 3.6 * math.sin(a), fy + 0.8, fz + 5.2 - 0.5 * abs(k - 3), 0.95), (fx + 7.4 * math.sin(a), fy + 2.2, fz + 4.0 - 1.2 * abs(k - 3), 0.5), "leaf", tone=0.6 - 0.12 * k)
    s.part = "head"; s.jaws = ("", 0, 0, (0, 0, 0)); s.eyes = []; s.lids = eyes
    if out > 0.12:
        hz = 7.6 + 3.8 * up + 3.4 * look; hy = 33.5 - 13.5 * (1 - out); fold = lambda p, n, along: np.where(np.mod(p[:, 1] * 0.66 + 40, 3.1) < 0.8, -0.9, 0.0); s.group(f, k=1.6); s.limb((0, 15.5, 6.4 + up, 7.4), (0, hy - 6.0, hz - 2.0, 6.6), "skin", tone=-0.25, tex=fold)
        s.group(f, k=1.4); s.egg((0, hy, hz), (8.8, 8.6, 7.2), "skin", tone=0.1); s.egg((0, hy + 4.8, hz - 2.4), (6.6, 4.8, 4.4), "skin", tone=0.35)                          # its skull, and its blunt old nose
        for e in (-1, 1): s.egg((e * 5.0, hy + 3.4, hz + 3.6), (3.7, 3.4, 2.3), "skin", tone=0.8); s.egg((e * 6.8, hy - 0.8, hz + 0.4), (3.0, 4.6, 3.4), "skin", tone=0.05)                # heavy brows, and cheeks
        for e in (-1, 1): s.group(f, k=0.1); s.egg((e * 2.0, hy + 9.3, hz - 1.4), (0.8, 0.7, 0.6), "dark", tone=0.6)
        for e, l in ((-3.6, 3.0), (-1.2, 5.4), (1.4, 6.2), (3.8, 3.4)): s.group(f, k=0.5); s.limb((e, hy + 4.4, hz - 5.6, 2.1), (e * 1.15, hy + 4.0, hz - 6.2 - l, 0.8), "beard", tone=-0.1)
        for x, y, r in ((-2.6, -1.4, 3.4), (1.4, -3.4, 3.6), (3.6, 0.2, 2.4)): s.group(f, k=0.4); s.egg((x, hy + y, hz + 6.0 - 0.1 * abs(x)), (r, r, r * 0.62), "moss", tone=0.1)
        s.eyes = [f((e * 5.0, hy + 6.6, hz + 0.9)) for e in (-1, 1)]
    return s, DRESS


EYES = {"south": {0: [(1, -1, 1), (1, 0, 1), (1, 1, 1)], 1: [(0, -1, 1), (0, 0, 1), (0, 1, 1), (1, -1, 4), (1, 0, 5), (1, 1, 1)], 2: [(-1, -1, 1), (-1, 0, 1), (-1, 1, 1), (0, -1, 5), (0, 0, 6), (0, 1, 1), (1, -1, 4), (1, 0, 5), (1, 1, 1)]}}
AMBER = ramp("1c161c 2a2024 6a3c1c c0741c f2a42c ffd45a fff2b0")


def looked(yaw, what):
    """{(row, column): (red, green, blue, whether it shines)} of it doing something, from a side."""
    told = dict(sleep=dict(out=0.0, up=0.0, breath=0.0), breath=dict(out=0.0, up=0.0, breath=1.0), peek=dict(out=0.45, up=0.0, eyes=1), look=dict(out=0.9, up=0.0, eyes=2, look=1.0), chew=dict(out=0.8, up=0.0, eyes=0, look=0.3), rise=dict(out=1.0, up=0.5, eyes=1, look=0.2), stand=dict(out=1.0, up=1.0, eyes=2))
    made = tortoise(**told[what]) if isinstance(what, str) else tortoise(out=1.0, up=1.0, pose=what, eyes=2); rest = None if isinstance(what, str) else tortoise(out=1.0, up=1.0, eyes=2)
    was = M.CANVAS; M.CANVAS = CANVAS
    try:
        eyes, lids = made[0].eyes, made[0].lids; s, dress = M.turned(made, yaw); T = s.turned; way = {0: "south", 90: "east", 180: "north", 270: "west"}[yaw]; still = None
        if rest is not None: rest[0].eyes = []; q, _ = M.turned(rest, yaw); G = M.fields(q); still = (G, M.lights(q, G))
        F = M.fields(s); im = M.cut(s, dress, F, M.lights(s, F, still)); shine = set()
        for p in s.eyes:
            if way == "north" or (way == "east" and p[0] < 0) or (way == "west" and p[0] > 0): continue
            r, c = S.place(T(p))
            if way == "south":
                for dr, dc, t in EYES["south"][lids]: q = (r + dr, c + (dc if p[0] > 0 else -dc) - (1 if p[0] < 0 else 0)); im[q] = tuple(int(v) for v in AMBER[t]); (shine.add(q) if t > 3 else None)
            else:
                d = 1 if way == "east" else -1
                for dr, dc, t in ({0: [(1, 0, 1), (1, -1, 1)], 1: [(0, 0, 1), (0, -1, 1), (1, 0, 5)], 2: [(-1, 0, 1), (-1, -1, 1), (0, 0, 6), (0, -1, 5), (1, 0, 4)]}[lids]): q = (r + dr, c + dc * d - (0 if d > 0 else 1)); im[q] = tuple(int(v) for v in AMBER[t]); (shine.add(q) if t > 3 else None)
        im = M.rimmed(im)
    finally: M.CANVAS = was
    hot = {tuple(int(v) for v in q) for q in CAP[2:]}; return {p: (*(int(v) for v in q[:3]), int(p in shine or tuple(int(v) for v in q[:3]) in hot)) for p, q in im.items()}


ACTS = (("Sleep", "sleep"), ("Breath", "breath"), ("Peek", "peek"), ("Look", "look"), ("Chew", "chew"), ("Rise", "rise"), ("Stand", "stand"), *(("Walk%d" % k, k) for k in range(STEPS))); WAYS = (0, 90, 270, 180)


def packed():
    tones, seen, pictures, table = {}, {}, [], bytearray()
    for yaw in WAYS:
        for _, what in ACTS:
            im = looked(yaw, what); r0, r1, c0, c1 = min(p[0] for p in im), max(p[0] for p in im), min(p[1] for p in im), max(p[1] for p in im); w, h = c1 - c0 + 1, r1 - r0 + 1; body = bytearray(w * h)
            for (r, c), q in im.items(): body[(r - r0) * w + c - c0] = tones.setdefault(q, len(tones) + 1)
            told = bytes((c0 & 255, r0 & 255, w, h)) + bytes(body)
            if told not in seen: seen[told] = len(pictures); pictures.append(told)
            table.append(seen[told])
    assert len(tones) < 256 and len(pictures) < 256, (len(tones), len(pictures))
    raw = bytes([len(tones)]) + b"".join(bytes(q) for q in tones) + bytes([len(pictures)]) + b"".join(p[:4] for p in pictures) + bytes(table) + b"".join(p[4:] for p in pictures); c = zlib.compressobj(9, zlib.DEFLATED, -15); return base64.b64encode(c.compress(raw) + c.flush()).decode(), len(tones), len(pictures)


SEAT = (0.0, 3.0, 25.5)                                                                                             # where on its back somebody sits


def seats():
    """How far that place is from where it is while it stands, in each step of a walk, from each side: across and down the screen, in whole pixels."""
    out = []
    for yaw in WAYS:
        s, _ = M.turned(tortoise(out=1.0, up=1.0, eyes=2), yaw); T = s.turned; base = np.asarray(T(SEAT))
        for k in range(STEPS): d = np.asarray(T(Heavy(k).body(SEAT))) - base; out += [int(round(float(d[0]))), int(round(float(d[1] - d[2])))]
    return out


if __name__ == "__main__":
    from PIL import Image
    K = 3; W, H, FOOT, MID = CANVAS; few = sys.argv[3].split(",") if len(sys.argv) > 3 else ["sleep", "peek", "look", "rise", "stand"]; o = np.zeros((H * len(few), W * 4, 3)); o[:] = (58, 66, 62)
    for j, what in enumerate(few):
        for i, yaw in enumerate(WAYS):
            for (r, c), q in looked(yaw, int(what) if what.isdigit() else what).items():
                if 0 <= r + FOOT < H and 0 <= c + MID < W: o[j * H + r + FOOT, i * W + c + MID] = q[:3]
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((o.shape[1] * K, o.shape[0] * K), 0).save(sys.argv[1])
    if len(sys.argv) > 2 and sys.argv[2] == "export":
        text, tones, pictures = packed(); print(tones, "tones", pictures, "pictures", len(text), "letters")
        with open(os.path.join(M.ROOT, "src", "Game.Client", "Art", "OldShellDrawings.g.cs"), "w") as f:
            f.write("// Written by tools/mockups/oldshell.py: the old shell (decision 0229) from its four sides in everything it does, packed as the backs are (BackDrawings.g.cs). Do not edit by hand.\n\nnamespace Game.Art;\n\nstatic class OldShellDrawings\n{\n    public static ReadOnlySpan<byte> All =>\n" + " +\n".join('        "' + text[k:k + 160] + '"u8' for k in range(0, len(text), 160)) + ";\n\n    public static ReadOnlySpan<sbyte> Seats => [" + ", ".join(str(q) for q in seats()) + "];\n}\n")
