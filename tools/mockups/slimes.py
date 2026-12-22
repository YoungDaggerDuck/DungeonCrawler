# Slimes for mock-ups (22 December 2026; the owner: "Try to work on some different slime enemies"). Every pixel here is ours.
# What was learnt from the pack the owner showed (it is licensed to them, and its files stay out of this repository, which is
# public and may not pass them on) is how a slime moves: it squats before it leaps, is drawn long as it goes up, hangs, and
# lands as a pancake that gathers itself again.
#
# One body does it all: a dome, a drop or a puddle of any width and height, painted in six tones of its kind in large clusters,
# the light from the upper left, a light rim low on the right where it shines through, its edge the darkest tone of its own colour.
# A kind adds what it carries: on its head, in its body, or over it.

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *

# edge, shade, body, light, gloss, rim
KINDS = {
    "moss": ramp("#1f5a4c", "#2f8a5e", "#4fb873", "#90e08e", "#e8ffc6", "#74e6cc"),
    "petal": ramp("#8c3062", "#c25086", "#ec82a8", "#ffb6c8", "#fff2f4", "#ffcfa6"),
    "puddle": ramp("#20407c", "#3069b2", "#509ce2", "#92d2fa", "#f0fdff", "#7eeef0"),
    "shroom": ramp("#2a2c62", "#3d4690", "#5a6cbc", "#8ea6e2", "#dceaff", "#74e0d8"),
    "ember": ramp("#3e252b", "#4d3032", "#66423d", "#8a5e50", "#b88a6c", "#c8481e"),
    "bone": ramp("#3b2c68", "#5b47a2", "#826ace", "#b29cf0", "#f0e8ff", "#d48ef2"),
    "geode": ramp("#3c3a56", "#59587a", "#8080a2", "#aeb1ca", "#e2e6f0", "#c79af0"),
    "soft": ramp("#4a2d74", "#6c48a6", "#9470d2", "#bfa0f2", "#efe2ff", "#d8b0ff"),          # a geode out of its shell
}
EYE, SHINE = hexc("#231a38"), hexc("#ffffff")

GROW = {  # what grows on its head: rows, and the letters' colours; the middle of the last row sits on its top
    "moss": (["tt...uu", "tss.tss", ".tsssr.", "...s...", "...r..."], dict(zip("rstu", ramp("#2a6a34", "#4fa23c", "#9ad44c", "#c8ec70")))),
    "petal": (["..WW...", ".WWWW..", "WWyyWWw", "WWyYWWw", ".wWWww.", "..ws...", "...s..."], dict(zip("wWyYs", ramp("#d8c4e6", "#fffaff", "#ffd95a", "#f0962c", "#3f9a4a")))),
}
CAP = (["......AAAAA......", "...AAAWWAAAAAA...", "..AAWWWAAAAWAAa..", ".AAAWWAAAAWWWAAa.", "AAAAAAAAAAAWAAAaa", "AAWWAAAAAAAAAAaaa", ".aaaaaaaaaaaaaaa.", "..ccBcBcBcBcBcc.."],
       dict(zip("caAWB", ramp("#1f6a70", "#3aa892", "#6ee6b8", "#eafff0", "#cfe8d0"))))
SKULL = (["..wwww..", ".wwwwwv.", "wwwwwwwv", "wkkwwkkv", "wkRwwRkv", "wwwkkwwv", ".vwwwwv.", ".w.w.wv."],
         dict(k=hexc("#2a1c44"), v=hexc("#b9a6c8"), w=hexc("#fff8ee"), R=hexc("#ff5a7a")))
FLAME = [["...y....", "..yy.y..", ".yYy.yy.", ".yYYyYyo", "oYWYYWyo", ".oYWWYo."],
         ["..y..y..", "..yy.yy.", ".oYyyYy.", "oyYYYYyo", "oYWWYWYo", ".oYWWYo."],
         [".y...y..", ".yy.yy..", ".yYyYYy.", "oyYYYYyo", "oYYWWYYo", ".oYWWYo."]]
FIRE = dict(zip("oyYW", ramp("#e0481c", "#f98a26", "#ffd04a", "#fff8c8")))
MOLTEN = ramp("#c23c18", "#f47a22", "#ffc43e", "#fff3b0")
CRYSTAL = dict(zip("pPqQ", ramp("#6a329c", "#a558da", "#d694ff", "#f8e2ff")))


def lerp(a, b, t): return a + (b - a) * t


def body(w, high, foot="dome"):
    """Which pixels the body has: rows from the ground up, each the half width at that height, one part in one."""
    rows = []
    for v in range(high):
        t = (v + 0.5) / high
        if foot == "drop":
            c = 0.52
            r = np.sin(t / c * np.pi / 2) ** 0.62 if t < c else np.sqrt(max(0, 1 - ((t - c) / (1 - c)) ** 2.2))
        elif foot == "ball":
            r = np.sqrt(max(0, 1 - ((t - 0.5) * 2) ** 2))
        else:
            c = 0.34
            r = np.sqrt(1 - ((c - t) / c * 0.66) ** 2) if t < c else np.sqrt(max(0, 1 - ((t - c) / (1 - c)) ** 2.2))
        rows.append(r * w / 2)
    return rows


# Head, middle and tail of a leap seen from the side, for a body 16 by 13: each across, up and how thick.
LEAPS = {
    "launch": [(4.5, 13.0, 5.6), (0.0, 8.0, 5.4), (-4.5, 3.4, 3.2)],
    "apex": [(5.0, 8.0, 6.2), (-0.5, 10.0, 5.2), (-9.0, 3.4, 1.0)],
    "fall": [(3.5, 5.6, 5.8), (1.0, 11.5, 4.6), (-5.0, 16.5, 0.9)],
}


def stroke(pose, k):
    """The pixels of a leap, and where its head is."""
    path = [(x * k, v * k, q * k) for (x, v, q) in LEAPS[pose]]
    on = {}
    n = 40
    for i in range(n + 1):
        t = i / n
        (x0, v0, q0), (x1, v1, q1), (x2, v2, q2) = path
        a, b, c = (1 - t) ** 2, 2 * t * (1 - t), t * t
        x, v, q = a * x0 + b * x1 * 1.0 + c * x2, a * v0 + b * v1 + c * v2, a * q0 + b * q1 + c * q2
        for Y in range(int(v - q) - 1, int(v + q) + 2):
            for X in range(int(x - q) - 1, int(x + q) + 2):
                if np.hypot(X + 0.5 - x, Y + 0.5 - v) <= q: on[X, Y] = True
    low = min(Y for _, Y in on)
    return {(X, Y - low) for X, Y in on}, (path[0][0], path[0][1] - low, path[0][2])


def slime(kind, w=16, high=13, lift=0, lean=0.0, mood="calm", facing="front", t=0, foot="dome", bare=False, turn=0.0, ring=True, pose=None, blink=False):
    """A slime at one moment; the origin is the ground under its middle. `lift` is how high its foot is off it."""
    s = Sheet(96, 96, 48, 72)
    tone = KINDS[kind]
    w, high = int(round(w)), max(3, int(round(high)))
    lift = int(round(lift))
    rows = body(w, high, foot)
    off = 0.5 if w % 2 == 0 else 0.0
    on = {}
    head = None
    if pose and facing == "side":
        pixels, head = stroke(pose, w / 16)
        off = 0.5
        on = {(x, v): (x + 0.5, v) for x, v in pixels}
        rows = []
    for v, r in enumerate(rows):
        skew = int(round(lean * (v / max(1, high - 1)) ** 1.3))
        for x in range(-w, w + 1):
            if abs(x + off) <= r - 0.02: on[x + skew, v] = (x + off, v)
    if not on: return s
    half = w / 2
    if head:                                                    # lit about its head
        xs = [x for x, _ in on]
        half, high = (max(xs) - min(xs) + 1) / 2, max(v for _, v in on) + 1
        cx = (max(xs) + min(xs)) / 2 + 0.5
        on = {(x, v): (u - cx, v) for (x, v), (u, _) in on.items()}
    middle = {}
    for (x, v), (u, _) in on.items():
        a, b = u / half, ((v + 0.5) / high - 0.5) * 2
        d = np.hypot(a + 0.30, (b - 0.38) * (0.9 if high > 7 else 0.6))
        n = 4 if np.hypot(a + 0.36, b - 0.52) < (0.24 if 6 < high < 18 else 0.13) else 3 if d < 0.62 else 2 if d < 1.18 else 1
        up, down, left, right = (x, v + 1) in on, (x, v - 1) in on, (x - 1, v) in on, (x + 1, v) in on
        edge = not (up and down and left and right)
        if edge and ring: n = 0
        elif edge: n = 1 if (not up or not left) and down and right and a < 0.2 else 0
        elif a > 0.10 and b < 0.25 and not ((x + 1, v) in on and (x + 2, v) in on and (x + 1, v - 1) in on and (x, v - 2) in on): n = 5
        middle[x, v] = (n, a, b, edge)

    def at(x, v, c): s.put(x, -1 - v - lift, c)

    shell = {}
    for (x, v), (n, a, b, edge) in middle.items():
        c = tone[n]
        if kind == "ember" and not edge and n == 5: c = tone[2]
        at(x, v, c)

    def rows_at(rows_, colours, x0, top, only=False):
        for j, row in enumerate(rows_):
            for i, ch in enumerate(row):
                if ch == ".": continue
                x, v = x0 + i, top - j
                if only and ((x, v) not in middle or middle[x, v][3]): continue
                at(x, v, colours[ch])

    big = w >= 26
    # ---- what it holds within ----
    if kind == "ember":                                         # cracks, the fire showing through
        glow = MOLTEN[1 + (t // 2) % 2:]
        for (x0, y0, x1, y1) in [(-0.05, 0.9, -0.3, 0.45), (-0.3, 0.45, -0.95, 0.2), (0.35, 0.8, 0.5, 0.42), (0.5, 0.42, 0.98, 0.2), (-0.7, -0.35, -0.95, -0.8), (-0.7, -0.35, -1.0, -0.2), (0.02, -0.5, -0.15, -1.0), (0.7, -0.4, 0.62, -1.0), (0.7, -0.4, 1.0, -0.25)]:
            for k in range(33):
                a, b = lerp(x0, x1, k / 32), lerp(y0, y1, k / 32)
                x, v = int(np.floor(a * half + (0 if off else 0.5))), int((b / 2 + 0.5) * high)
                if (x, v) in middle: at(x, v, (glow[0] if (k + t) % 9 > 2 else glow[1]) if not middle[x, v][3] else MOLTEN[0])
    if kind == "puddle" and high > 6:                           # bubbles rising in it
        for i in range(3):
            v = int((t * 0.35 + i * high / 3) % high)
            x = (-3, 2, 4)[i] * w // 18
            if (x, v) in middle and middle[x, v][1] < 0.8 and not middle[x, v][3]: at(x, v, tone[4] if i == 0 else tone[3])
    if kind == "geode" and foot != "ball":                      # its shell over the upper two thirds
        for (x, v), (n, a, b, edge) in middle.items():
            if b > -0.28 + 0.22 * abs(a): shell[x, v] = (a, b, edge, n)
        for (x, v), (n, a, b, edge) in middle.items():
            if (x, v) not in shell: at(x, v, KINDS["soft"][n])
    if kind == "geode":
        seeds = [(-0.55, 0.45), (0.05, 0.75), (0.55, 0.35), (-0.1, 0.1), (0.75, -0.2), (-0.8, -0.1), (0.2, -0.45), (-0.4, -0.65)]
        cs, sn = np.cos(turn), np.sin(turn)
        cells = shell if foot != "ball" else {k: (a, b, e, n) for k, (n, a, b, e) in middle.items()}
        for (x, v), (a, b, edge, n) in cells.items():
            p, q = a * cs + b * sn, -a * sn + b * cs
            near = sorted((np.hypot(p - i, q - j), k) for k, (i, j) in enumerate(seeds))
            lit = seeds[near[0][1]]
            light = -(lit[0] * cs - lit[1] * sn) * 0.7 + (lit[0] * sn + lit[1] * cs)
            m = 3 if light > 0.55 else 2 if light > -0.1 else 1
            if near[1][0] - near[0][0] < 0.13: m = max(0, m - 1)
            if edge: m = 0
            at(x, v, tone[m])
        if foot == "ball":
            for k in range(3):
                a = turn + k * 2 * np.pi / 3
                for d in range(3):
                    X, V = int(round(np.sin(a) * (half - 1 + d))), int(round((high - 1) / 2 + np.cos(a) * (high / 2 - 1 + d)))
                    at(X, V, CRYSTAL["PqQ"[d]])
                    if d < 2: at(X + (1 if abs(np.cos(a)) > 0.7 else 0), V + (0 if abs(np.cos(a)) > 0.7 else 1), CRYSTAL["pP"[d]])

    top = high - 1
    tx = int(round(lean))
    if head:
        tx = int(round(head[0] - (1.5 if pose != "fall" else -0.5)))
        top = max(v for x, v in on if x == tx)
    # ---- on its head ----
    if not bare:
        if kind in GROW and not big:
            r, c = GROW[kind]
            sway = [0, 0, 1, 1, 0, 0, -1, -1][t % 8] if mood != "still" else 0
            for j, row in enumerate(r): rows_at([row], c, tx - len(row) // 2 + (sway if j < len(r) - 3 else 0) - (1 if off else 0), top + len(r) - 1 - j)
        if kind == "moss" and big:
            for dx in (-w // 4, 0, w // 4):
                r, c = GROW["moss"]
                rows_at(r, c, tx + dx - 4, top + len(r) - 1 - (abs(dx) > 0) * max(1, high // 9))
        if kind == "shroom":
            r, c = CAP
            sink = 4 if high > 8 else 3
            rows_at(r, c, tx - 8, top + len(r) - sink)
        if kind == "ember" and high > 5:
            rows_at(FLAME[t % 3], FIRE, tx - 4, top + 4)
        if kind == "geode" and foot != "ball" and high > 5:
            rows_at(["...q...", "q.qQ...", "qQqQP.q", "PQPQPqQ", ".PPQPQP"], CRYSTAL, tx - 4, top + 3)

    # ---- its face ----
    if facing != "back" and foot != "ball" and mood != "none":
        ev = int(round(high * (0.44 if foot != "drop" else 0.62)))
        if head: ev = int(round(head[1] + (0.3 if pose != "fall" else -0.6)))
        gap = max(2, int(round(w * 0.17)))
        ex = tx + (int(round(w * 0.17)) if facing == "side" else 0) - (1 if off else 0)
        if facing == "side": gap = max(2, gap - 1)
        if head: ex, gap = int(round(head[0])) + 1, 1
        if kind == "geode": ev = max(1, int(high * 0.20)) + 1
        if kind == "shroom": ev = int(round(high * 0.36))
        if kind == "bone":
            r, c = SKULL
            r = r if mood != "gape" else r[:6] + [".vkkkkv.", ".vkkkkv.", ".wvwvwv."]
            c = dict(c)
            if mood == "shut": c["R"] = c["k"]
            if high >= 9: rows_at(r, c, ex - 3 + (1 if facing == "side" else 0) - (0 if off else 0), min(top - 1, ev + 5), only=True)
            else: rows_at(["wwwwwwwv", "wkkwwkkv", "wkRwwRkv"], c, ex - 3, min(top - 1, 3), only=True)
        elif kind == "ember" and mood != "shut" and high > 6:
            # Two slanting eyes of white fire, straight on its own crust: only cracks that would touch them go.
            turned = facing == "side" or head
            left, right = ["W...", "WWW.", ".WWy"], ["...W", ".WWW", "yWW."]
            faces = [(ex - 4, left), (ex + 2, right)] if not turned else [(ex - 2, ["W..", "WW.", ".Wy"]), (ex + 2, [".W", "WW"])]
            v0 = ev + 2
            hot = [hexc(c) for c in ("#c23c18", "#f47a22", "#ffc43e", "#fff3b0")]
            for (fx, rows_) in faces:
                for j in range(-1, len(rows_) + 1):
                    for i in range(-1, len(rows_[0]) + 1):
                        x, v = fx + i, v0 - j
                        if (x, v) not in middle or middle[x, v][3]: continue
                        now = s.get(x, -1 - v - lift)
                        if now is not None and any(np.abs(now - c).sum() < 6 for c in hot): at(x, v, tone[middle[x, v][0]] if middle[x, v][0] < 5 else tone[2])
            for (fx, rows_) in faces: rows_at(rows_, FIRE, fx, v0, only=True)
            if mood == "gape": rows_at(["yYYy", "oYYo"], FIRE, ex - 1, v0 - 4, only=True)
        else:
            if blink and mood == "calm": mood = "shut"
            if not big and high > 6 and mood != "shut" and kind != "ember" and kind != "geode":
                # Tall eyes, two across, with one glint; the far one of a face turned aside is a pixel wide.
                small = w < 15
                tall = 3 if small or head else 4
                turned = facing == "side"
                for side in (-1, 1):
                    x0 = ex + (1 - gap - 1 if side < 0 else gap)
                    v0 = ev - 1 - (0 if small or head else 1) + (1 if small else 0)
                    wide = 1 if turned and side > 0 else 2
                    if turned: x0 = ex - (2 if side < 0 else -2) + (0 if side < 0 else 0)
                    for j in range(tall):
                        for i in range(wide):
                            inner = i if side < 0 else 1 - i
                            if mood in ("angry", "gape") and j == tall - 1 and (inner == 1 or wide == 1): continue
                            at(x0 + i, v0 + j, EYE)
                    if wide == 2: at(x0 + (0 if mood not in ("angry", "gape") or side < 0 else 1), v0 + tall - 1, SHINE)
                my = ev - 2 - (0 if small or head else 1) + (1 if small else 0)
                if my > 0:
                    if mood == "gape":
                        for j in range(3):
                            for i in range(-1, 3): at(ex + i, my - j, EYE)
                    elif not small: at(ex + (1 if turned else 0), my, tone[0]); at(ex + 1, my, tone[0])
                return s
            size = 2 if not big else 4
            tall = 3 if not big else 5
            if high <= 6: tall, ev = 2, max(1, ev)
            for side in (-1, 1):
                x0 = ex + (1 - gap - size if side < 0 else gap)
                if side < 0: x0 = ex + 1 - gap - size + 1
                eye = {"ember": ramp("#ffd04a", "#fff8d0")}.get(kind)
                if mood == "shut":
                    for i in range(-0, size + (0 if big else 1)): at(x0 + i - (0 if big or side > 0 else 1), ev, EYE)
                    continue
                for j in range(tall):
                    for i in range(size):
                        if mood in ("angry", "gape") or kind == "ember":     # a lid slanting down to the middle
                            inner = i if side < 0 else size - 1 - i
                            if j >= tall - (1 if not big else 1 + (inner + 1) // 2) and inner >= size // 2: continue
                        at(x0 + i, ev - tall // 2 + j, EYE if eye is None else eye[1 if j else 0])
                if eye is None:
                    low = 1 if side > 0 and not big and mood in ("angry", "gape") else 0
                    at(x0, ev - tall // 2 + tall - 1 - low, SHINE)
                    if big: at(x0 + 1, ev - tall // 2 + tall - 1, SHINE); at(x0, ev - tall // 2 + tall - 2, SHINE)
            my = ev - tall // 2 - 1 - (1 if big else 0)
            if my > 0 and kind != "geode":
                if mood == "gape":
                    for j in range(3 if not big else 5):
                        for i in range(-2 if big else -1, 4 if big else 3): at(ex + i, my - j, EYE)
                elif mood == "calm": at(ex, my, tone[0]); at(ex + 1, my, tone[0])
                elif mood == "shut": at(ex, my, EYE); at(ex + 1, my, EYE)
    if big and kind == "moss" and facing != "back":             # the young she carries, looking out
        for (a, b) in [(-0.56, -0.50), (0.56, -0.54), (0.42, 0.60)]:
            cx, cv = a * half, (b / 2 + 0.5) * high
            for (x, v), (n, _, _, edge) in middle.items():
                d = np.hypot((x - cx) / 4.6, (v - cv) / 3.6)
                if d <= 1 and not edge: at(x, v, tone[1] if d > 0.72 else tone[3] if (x - cx) < -0.5 and (v - cv) > 0.4 else tone[2])
            for i in (-1.6, 1.4): at(int(round(cx + i)), int(round(cv - 0.4)), EYE); at(int(round(cx + i)), int(round(cv + 0.6)), EYE)
    return s


# ---- How it moves ----

def hop(p, w=16, high=13, up=12, side=True):
    """Where a hop has got to, p from 0 to 1: width, height, lift, how far along it is, and its foot."""
    if p < 0.12: k = p / 0.12; return dict(w=lerp(w, w + 3, k), high=lerp(high, high - 4, k), lift=0, go=0, foot="dome")
    if p < 0.26: return dict(w=w + 4, high=high - 5, lift=0, go=0, foot="dome")
    if p < 0.36: k = (p - 0.26) / 0.10; return dict(w=w - 3 if not side else w, high=high + 4, lift=up * 0.30 * k, go=0.18 * k, foot="drop", pose="launch")
    if p < 0.68: k = (p - 0.36) / 0.32; return dict(w=lerp(w - 2, w, k) if not side else w, high=lerp(high + 3, high, k), lift=up * (0.40 + 0.60 * np.sin(np.pi * (0.18 + 0.72 * k))), go=lerp(0.18, 0.9, k), foot="drop" if k < 0.45 else "dome", pose="apex" if k < 0.72 else "fall")
    if p < 0.74: return dict(w=w - 1 if not side else w, high=high + 1, lift=up * 0.12, go=0.97, foot="dome", pose="fall")
    if p < 0.86: return dict(w=w + 7, high=max(4, high - 7), lift=0, go=1, foot="dome")
    k = (p - 0.86) / 0.14
    return dict(w=lerp(w + 3, w, k), high=lerp(high - 3, high, k), lift=0, go=1, foot="dome")


def breathe(t, w=16, high=13):
    k = np.sin(t / 10 * 2 * np.pi)
    return dict(w=w + (1 if k < -0.4 else 0) * 2, high=high + (1 if k > 0.4 else -1 if k < -0.4 else 0))
