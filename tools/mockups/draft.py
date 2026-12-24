# One person drawn by hand, large, before anything of them is a pixel: the base that everybody at the Sleepy Mole is to be built from (the owner, 24 December 2026: "Draw by hand first - THEN in game art!", "I suggest we start
# creating a "base" with and without beard! Once approved we scale to the people").
#
# Drawn with cairo in curves through points; one unit is one pixel of the game, so what is drawn here is as large as it will be there: the head's top at 0, the feet at 25, x from the middle. The game's own picture of them is base.py.

import math
import os
import sys

import cairocffi as cairo

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))


def rgb(s): return tuple(int(s[i:i + 2], 16) / 255 for i in (1, 3, 5))


class Pen:
    """A sheet of paper, and a hand that draws curves on it."""
    lines = True

    def __init__(self, w, h, k, paper=None):
        self.k = k; self.sheet = cairo.ImageSurface(cairo.FORMAT_ARGB32, int(w * k), int(h * k)); self.c = cairo.Context(self.sheet); self.c.scale(k, k); self.c.set_line_cap(cairo.LINE_CAP_ROUND); self.c.set_line_join(cairo.LINE_JOIN_ROUND)
        if paper: self.c.set_source_rgb(*rgb(paper)); self.c.paint()

    def at(self, x, y): self.c.save(); self.c.translate(x, y); return self
    def done(self): self.c.restore()

    def way(self, pts, closed=True, pull=1.0):
        """A smooth line through points; a point with a third value of 0 is a corner."""
        n = len(pts); c = self.c; c.new_path(); c.move_to(*pts[0][:2])
        def tangent(i):
            p = pts[i % n]
            if len(p) > 2 and p[2] == 0: return 0.0, 0.0
            a, b = (pts[(i - 1) % n], pts[(i + 1) % n]) if closed else (pts[max(0, i - 1)], pts[min(n - 1, i + 1)]); return (b[0] - a[0]) * pull / 6, (b[1] - a[1]) * pull / 6
        for i in range(n if closed else n - 1): a, b = pts[i], pts[(i + 1) % n]; t, u = tangent(i), tangent(i + 1); c.curve_to(a[0] + t[0], a[1] + t[1], b[0] - u[0], b[1] - u[1], b[0], b[1])
        if closed: c.close_path()

    def fill(self, pts, tone, a=1.0): self.way(pts); self.c.set_source_rgba(*rgb(tone), a); self.c.fill()
    def line(self, pts, tone, w=0.3, closed=False, a=1.0): self.way(pts, closed); self.c.set_line_width(w); self.c.set_source_rgba(*rgb(tone), a); self.c.stroke()

    def shape(self, pts, base, inside=(), edge=None, w=0.26):
        """A shape: its colour, what lies inside it (shade, light) kept to it, and the line round it."""
        edge = edge if self.lines else None
        if edge: self.c.save(); self.c.translate(0.09, 0.11); self.line(pts, edge, w * 1.35, True); self.c.restore()
        self.fill(pts, base); self.c.save(); self.way(pts); self.c.clip()
        for q in inside: self.fill(*q)
        self.c.restore()
        if edge: self.line(pts, edge, w, True)

    def oval(self, x, y, rx, ry, turn=0.0): return [(x + rx * math.cos(a) * math.cos(turn) - ry * math.sin(a) * math.sin(turn), y + rx * math.cos(a) * math.sin(turn) + ry * math.sin(a) * math.cos(turn)) for a in (i * math.pi / 6 for i in range(12))]
    def save(self, path): self.sheet.write_to_png(path)


def both(half): return half + [(-x, *r) for x, *r in reversed(half) if abs(x) > 1e-6]                                 # the right half of a shape and the same mirrored


S = dict(light="#ffe3c2", base="#f6c79c", shade="#e3a37c", deep="#c07a5e", line="#8a4a42", blush="#ef9680")
H = dict(light="#b98252", base="#8f5f3e", shade="#6b432f", deep="#4d2d26", line="#3a2222")
B = dict(light="#e9a45a", base="#cf7c38", shade="#a9572c", deep="#833c26", line="#5c2820")
T = dict(light="#a9c088", base="#7fa06a", shade="#5c8053", deep="#446345", line="#2f4636")
L = dict(light="#a57e5e", base="#80593f", shade="#614133", deep="#472e2a", line="#33201f")
P = dict(light="#7d8fae", base="#5f7193", shade="#4a5878", deep="#39435f", line="#2a3047")
EYE, MOUTH = "#3a2430", "#a8483f"


def eye(d, x, y, w=1.0, h=2.0): d.fill([(x - w / 2, y - h / 2 + 0.3), (x, y - h / 2), (x + w / 2, y - h / 2 + 0.3), (x + w / 2, y + h / 2 - 0.3), (x, y + h / 2), (x - w / 2, y + h / 2 - 0.3)], EYE); d.fill(d.oval(x - 0.12, y - h / 2 + 0.55, 0.20, 0.28), "#ffffff", 0.9)
def ear(d, x, y, s=1): d.shape(d.oval(x, y, 1.35, 1.75), S["base"], [(d.oval(x + 0.25 * s, y + 0.25, 0.75, 1.05), S["shade"])], S["line"], 0.22)


def legs(d, way):
    """Trousers and boots."""
    for x in ((-2.7, 2.7) if way != "side" else (-1.5, 1.7)):
        d.shape([(x - 1.9, 20.6), (x + 1.9, 20.6), (x + 1.9, 23.2), (x - 1.9, 23.2)], P["base"], [([(x + 0.5, 20), (x + 3, 20), (x + 3, 24), (x + 0.8, 24)], P["shade"])], P["line"])
        q = [(x - 1.95, 22.9), (x + 1.9, 22.9), (x + (2.2 if way != "side" else 3.0), 24.0), (x + (1.7 if way != "side" else 2.8), 25.0), (x - 1.8, 25.0), (x - 2.2, 24.1)]
        d.shape(q, L["base"], [([(x + 0.3, 22), (x + 4, 22), (x + 4, 26), (x - 0.4, 26)], L["shade"]), (d.oval(x - 0.9, 23.5, 0.6, 0.4), L["light"])], L["line"])


def trunk(d, way):
    """A plain tunic with a belt."""
    if way == "side": q = [(-0.6, 13.0), (2.4, 13.6), (3.9, 15.4), (3.9, 18.2), (4.6, 21.4), (3.0, 21.9), (0.0, 22.1), (-3.2, 21.9), (-4.7, 21.4), (-4.1, 18.2), (-4.5, 15.6), (-3.2, 13.6)]
    else: q = both([(0, 12.8), (3.0, 13.2), (5.4, 14.4), (6.1, 16.4), (5.6, 18.4), (6.2, 21.3), (3.6, 22.0), (0, 22.2)])
    m = 0.6 if way == "side" else 0
    d.shape(q, T["base"], [([(2.4 - m, 12), (9, 12), (9, 24), (1.8 - m, 24), (2.6 - m, 18)], T["shade"]), ([(-9, 20.6), (0, 21.5), (9, 20.4), (9, 24), (-9, 24)], T["shade"]), ([(-5.2 + m, 14.4), (-2.6 + m, 13.6), (-2.4 + m, 15.4), (-3.6 + m, 17.6), (-5.4 + m, 17.4)], T["light"])], T["line"])
    y = 18.2; d.shape([(-6.2, y - 0.4, 0), (6.2, y - 0.4, 0), (6.2, y + 0.9, 0), (0, y + 1.3), (-6.2, y + 0.9, 0)] if way != "side" else [(-4.35, y - 0.4, 0), (4.1, y - 0.4, 0), (4.2, y + 0.8, 0), (0, y + 1.15), (-4.4, y + 0.8, 0)], L["base"], [([(1.5, 17), (8, 17), (8, 21), (1.5, 21)], L["shade"])], L["line"], 0.22)
    if way == "front": d.shape([(-0.9, y - 0.3, 0), (0.9, y - 0.3, 0), (0.9, y + 1.3, 0), (-0.9, y + 1.3, 0)], "#f2c254", [([(0, 17), (2, 17), (2, 21), (0, 21)], "#c98f35")], "#7a4a24", 0.2)


def arm(d, x, y, tox, toy, dark=False):
    """A sleeve, and a hand at its end."""
    d.shape(d.oval(tox + 0.05, toy + 1.35, 1.35, 1.4), S["base"], [(d.oval(tox + 0.7, toy + 1.9, 1.0, 1.0), S["shade"])], S["line"], 0.22); a = math.atan2(toy - y, tox - x); n = (-math.sin(a), math.cos(a)); r1, r2 = 2.0, 1.9
    q = [(x + n[0] * r1, y + n[1] * r1), (x - math.cos(a) * r1, y - math.sin(a) * r1), (x - n[0] * r1, y - n[1] * r1), (tox - n[0] * r2, toy - n[1] * r2), (tox + math.cos(a) * 0.5, toy + math.sin(a) * 0.5), (tox + n[0] * r2, toy + n[1] * r2)]
    d.shape(q, T["shade"] if dark else T["base"], [([(max(x, tox) + 0.4, y - 3), (max(x, tox) + 4, y - 3), (max(x, tox) + 4, toy + 3), (max(x, tox) - 0.4, toy + 3)], T["deep"] if dark else T["shade"]), (d.oval(x - 0.7, y - 0.2, 0.8, 1.4), T["base"] if dark else T["light"])], T["line"])


SKULL = both([(0, 0.9), (3.4, 1.5), (5.9, 3.7), (6.95, 6.7), (6.9, 9.3), (6.0, 11.6), (4.1, 13.4), (1.7, 14.3), (0, 14.4)])
PROFILE = [(-0.6, 0.9), (3.2, 1.6), (5.6, 3.8), (6.55, 6.6), (6.5, 8.8), (6.9, 9.7), (7.55, 10.35), (7.5, 11.15), (6.75, 11.5), (6.55, 12.3), (6.2, 13.3), (5.2, 14.3), (3.5, 14.6), (1.4, 14.1), (-0.8, 12.9), (-2.6, 13.4), (-5.2, 11.8), (-6.9, 9.0), (-7.0, 5.6), (-5.4, 2.7), (-3.2, 1.3)]


def features(d, way, beard):
    if way == "front":
        for s in (-1, 1): d.fill(d.oval(s * 4.9, 11.35, 1.25, 0.72), S["blush"], 0.65); eye(d, s * 2.95, 9.6); d.line([(s * 1.9, 7.75), (s * 3.0, 7.45), (s * 4.0, 7.85)], (B if beard else H)["shade"], 0.62)
        d.fill([(-0.95, 11.2), (0, 10.5), (0.95, 11.2), (0, 11.85)], S["shade"]); d.fill(d.oval(-0.2, 10.75, 0.55, 0.42), S["light"])
        if not beard: d.line([(-1.2, 12.7), (0, 13.15), (1.2, 12.7)], MOUTH, 0.42)
    else:
        d.fill(d.oval(2.9, 11.5, 1.3, 0.72), S["blush"], 0.65); eye(d, 4.5, 9.6); d.line([(3.4, 7.8), (4.5, 7.45), (5.6, 7.8)], (B if beard else H)["shade"], 0.62)
        if not beard: d.line([(6.35, 12.75), (5.5, 13.05), (4.7, 12.7)], MOUTH, 0.42)


def head(d, way, beard=False, hair=True):
    K = B if beard else H
    if way == "back":
        ear(d, -7.0, 9.0, -1); ear(d, 7.0, 9.0, 1); d.shape([(-2.6, 11.5), (2.6, 11.5), (2.9, 14.2), (0, 14.7), (-2.9, 14.2)], S["shade"], (), S["line"])
        if not hair: d.shape(SKULL, S["base"], SHADE_FRONT, S["line"]); return
        q = [(0.6, -1.5, 0), (1.2, -0.9), (4.6, -0.1), (7.2, 2.4), (8.1, 5.4), (7.8, 8.6), (6.8, 11.2), (5.6, 13.3, 0), (4.4, 12.8), (2.9, 14.1, 0), (1.6, 13.1), (0.0, 14.4, 0), (-1.5, 13.1), (-3.0, 14.0, 0), (-4.4, 12.8), (-5.7, 13.2, 0), (-6.8, 11.2), (-7.8, 8.6), (-8.1, 5.4), (-7.2, 2.4), (-4.4, -0.2), (-0.4, -0.9)]
        d.shape(q, K["base"], [([(2.4, -2), (9, -2), (9, 15), (0.6, 15), (3.8, 9)], K["shade"]), ([(-9, 11.4), (-3, 12.4), (3, 12.2), (9, 10.6), (9, 15), (-9, 15)], K["shade"]), ([(-5.4, 2.6), (-2.0, 0.6), (0.2, 1.4), (-2.6, 3.4), (-4.6, 6.2), (-6.0, 6.0)], K["light"])], K["line"])
        d.line([(0.4, 3.6), (-1.6, 5.4), (-2.0, 8.4)], K["shade"], 0.34); d.line([(0.4, 3.6), (2.6, 5.0), (3.4, 8.0)], K["deep"], 0.34); d.line([(0.4, 3.6), (0.4, 7.0), (1.0, 10.6)], K["shade"], 0.34); d.line([(-4.6, 9.0), (-3.8, 11.4)], K["deep"], 0.34); d.line([(4.8, 9.2), (3.8, 11.8)], K["deep"], 0.34)
        return
    if way == "front":
        ear(d, -7.0, 9.2, -1); ear(d, 7.0, 9.2, 1); d.shape(SKULL, S["base"], SHADE_FRONT, S["line"])
    else: d.shape(PROFILE, S["base"], SHADE_SIDE, S["line"])
    features(d, way, beard)
    if way == "side": ear(d, -0.5, 9.4, -1)
    if beard:
        if way == "front":
            q = both([(0, 11.7), (2.2, 11.2), (4.3, 11.9), (5.7, 10.6), (6.5, 8.6), (7.2, 10.4), (6.7, 13.4), (4.8, 16.2), (2.0, 18.0), (0, 18.4)])
            d.shape(q, K["base"], [([(2.0, 9), (9, 8), (9, 19), (0.4, 19), (2.6, 15)], K["shade"]), ([(-6.4, 11.6), (-4.4, 12.8), (-3.6, 15.0), (-5.4, 14.6)], K["light"])], K["line"]); d.line([(-2.6, 14.4), (-1.8, 16.4)], K["shade"], 0.34); d.line([(0.6, 14.6), (0.5, 17.0)], K["shade"], 0.34); d.line([(3.4, 13.8), (2.4, 16.0)], K["deep"], 0.34)
            d.fill([(-1.0, 13.0), (0, 12.8), (1.0, 13.0), (0, 13.9)], "#7d2f33"); [d.shape([(0, 11.5), (s * 2.0, 11.2), (s * 4.7, 12.6), (s * 3.2, 13.3), (s * 1.0, 13.0)], K["light"] if s < 0 else K["base"], (), K["line"], 0.22) for s in (1, -1)]
        else:
            q = [(1.5, 7.8), (1.9, 9.6), (2.9, 11.3), (4.6, 11.9), (6.4, 11.4), (7.3, 12.4), (7.0, 14.4), (6.2, 16.6), (4.6, 18.4), (2.4, 17.0), (0.4, 14.9), (-0.6, 12.7), (0.2, 10.4), (0.6, 8.6)]
            d.shape(q, K["base"], [([(4.2, 10), (9, 9), (9, 19), (3.4, 19), (4.6, 15)], K["shade"]), ([(1.0, 9.6), (2.4, 12.2), (2.6, 14.6), (1.0, 13.8)], K["light"])], K["line"]); d.line([(2.2, 14.2), (3.4, 16.4)], K["shade"], 0.34); d.line([(5.2, 14.6), (4.9, 16.8)], K["deep"], 0.34)
            d.fill([(6.9, 13.1), (5.6, 12.9), (5.5, 13.7), (6.7, 13.9)], "#7d2f33"); d.shape([(7.3, 11.2), (6.0, 11.1), (3.6, 12.3), (4.4, 13.2), (6.6, 13.0), (7.5, 12.3)], K["light"], (), K["line"], 0.22)
    if not hair: return
    if way == "front":
        q = [(-6.5, 10.0, 0), (-7.5, 8.0), (-8.1, 5.2), (-7.0, 2.0), (-4.2, -0.2), (-0.4, -0.9), (0.6, -1.5, 0), (1.2, -0.9), (4.6, -0.1), (7.2, 2.4), (8.1, 5.4), (7.5, 8.0), (6.5, 10.0, 0), (6.2, 8.0), (5.7, 7.6, 0), (4.9, 6.2), (3.5, 7.0, 0), (2.4, 5.9), (0.9, 6.4, 0), (-0.8, 5.3), (-2.2, 3.4, 0), (-3.4, 5.6), (-5.0, 7.0, 0), (-5.9, 7.0), (-6.2, 8.2)]
        d.shape(q, K["base"], [([(3.4, -2), (10, -2), (10, 11), (5.0, 11), (5.4, 4)], K["shade"]), ([(-2.2, 3.2), (0.4, 3.6), (3.6, 3.4), (5.6, 4.4), (5.2, 6), (0, 6)], K["shade"]), ([(-6.4, 4.2), (-4.6, 1.8), (-2.0, 0.5), (0.8, 0.5), (-1.2, 1.7), (-3.4, 3.2), (-4.8, 5.0)], K["light"])], K["line"]); d.line([(-2.2, 3.2), (-1.4, 1.6), (0.6, 0.8)], K["deep"], 0.34); d.line([(1.4, 2.4), (3.2, 3.0), (4.4, 4.4)], K["deep"], 0.30)
    else:
        q = [(6.7, 6.9, 0), (7.4, 5.2), (6.9, 2.9), (5.0, 0.8), (2.0, -0.6), (0.4, -1.4, 0), (-0.8, -0.9), (-4.6, 0.2), (-7.3, 2.9), (-8.3, 6.4), (-7.8, 9.6), (-6.6, 11.8), (-5.7, 13.7, 0), (-4.4, 12.9), (-3.0, 14.0, 0), (-2.2, 12.2), (-2.1, 9.8), (-1.6, 7.8), (0.2, 7.4), (1.4, 10.0, 0), (2.0, 7.4), (2.6, 6.4), (4.2, 7.1, 0), (5.0, 6.0), (5.8, 6.0)]
        d.shape(q, K["base"], [([(-9, 8.6), (-6.2, 9.2), (-3.6, 9.0), (-1.4, 7.0), (2.0, 6.0), (4.4, 4.6), (7.4, 4.0), (8, 6), (2, 10), (-3, 15), (-9, 15)], K["shade"]), ([(-6.2, 4.6), (-4.4, 2.0), (-1.4, 0.7), (1.6, 0.9), (-0.8, 2.0), (-3.4, 3.4), (-4.8, 5.6)], K["light"])], K["line"]); d.line([(1.8, 0.9), (3.4, 2.4), (4.6, 4.4)], K["deep"], 0.32); d.line([(-1.0, 2.6), (-0.2, 4.6), (1.0, 6.2)], K["shade"], 0.34); d.line([(-3.4, 5.4), (-4.0, 8.0), (-3.6, 10.6)], K["deep"], 0.34)


SHADE_FRONT = [([(3.2, 0), (9, 0), (9, 16), (0, 16), (3.4, 13.6), (5.4, 11), (5.8, 7), (4.8, 3.6)], S["shade"]), ([(-7, 12.4), (-3, 13.4), (0, 13.7), (4, 13.2), (8, 11), (8, 16), (-8, 16)], S["shade"]), ([(-5.0, 4.6), (-3.0, 2.2), (-0.6, 1.8), (0.4, 3.0), (-2.4, 4.4), (-3.8, 6.4)], S["light"])]
SHADE_SIDE = [([(-8, 9), (-4, 10.6), (-1.2, 11.6), (1.6, 13.0), (4.2, 13.7), (6.6, 12.6), (7, 16), (-9, 16)], S["shade"]), ([(6.6, 10.6), (7.8, 10.4), (7.4, 11.6), (6.2, 11.5)], S["shade"]), ([(-3.4, 4.4), (-1.0, 2.0), (2.0, 1.9), (3.6, 3.2), (1.0, 3.6), (-1.6, 5.4)], S["light"])]


def person(d, way, beard=False, hair=True):
    """All of somebody, from the feet up; the head before the shoulders, since one looks down on them."""
    legs(d, way)
    if way == "side": trunk(d, way); arm(d, -0.4, 15.4, 0.2, 18.9); head(d, way, beard, hair); return
    trunk(d, way); arm(d, -6.0, 15.3, -7.2, 18.7); arm(d, 6.0, 15.3, 7.2, 18.7, True); head(d, way, beard, hair)


def sheet(path, k=26):
    d = Pen(6 * 21, 31, k, "#efe3cf")
    for i, (way, beard) in enumerate((w, b) for b in (False, True) for w in ("front", "side", "back")): d.at(10.5 + 21 * i, 3.4); person(d, way, beard); d.done()
    d.save(path)


if __name__ == "__main__": sheet(sys.argv[1])
