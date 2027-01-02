# Somebody on two legs who looks to a side and up the screen (decision 0261; the owner, 31 December 2026: "If the player is standing side-up but slightly more side than up, it can be a tad confusing looking!", and of the three ways drawn for him: "I suggest c - and only for enemies for now! Not bats etc.!"). From a side they
# are seen half from before, and so they always look a little down the screen. These two are the same figure turned on: half from behind, the head turned so much further round than the body that the near eye is the last thing there is of it.
#
# To the scripts that build them it is a view from behind ("back"), only not from right behind: poses.py and export_wildfolk.py ask for it by a letter.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.dirname(os.path.abspath(__file__))),) if p not in sys.path]
import math
import little_folk as L, sculpt as S

UP = dict(U=(124, 102), V=(-124, -102))                                                                                     # up and to the east, up and to the west: how far the body is turned, and the head
AMBER = ("#ffd257", "#e8842a")                                                                                              # the light of an eye that is seen from a side: one pixel broad, two high
drawing = None


def seen(w, draw):
    """What `draw(way)` draws of somebody who looks that way."""
    global drawing
    kept, L.TURN["back"], drawing = L.TURN["back"], UP[w], w
    try: return draw("back")
    finally: L.TURN["back"], drawing = kept, None


def lit(o, im):
    """The same with the near eye alight at the edge of the head, if nothing is held before it. (Where their eyes are, whoever made them has said: o.near, in the head's own frame.)"""
    if drawing is None or not getattr(o, "near", None) or o.pose.eyes == "shut": return im
    x, y, z = o.near; eyes = [o.head((k * x, y, z)) for k in (-1, 1)]; p = max(eyes, key=lambda q: q[1]); r, c = S.place(p); s = 1 if drawing == "U" else -1; deep = p[1] + p[2] * S.DEEP; out = dict(im)
    for dr, tone in ((0, AMBER[0]), (1, AMBER[1])):
        edge = next((c + s * d for d in range(3, -5, -1) if (r + dr, c + s * d) in im), None)
        if edge is not None and o.far[r + dr + S.FOOT, edge + S.W // 2] < deep + 3.0: out[(r + dr, edge)] = L.hx(tone)
    return out
