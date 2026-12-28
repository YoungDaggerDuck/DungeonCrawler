#!/usr/bin/env python3
"""
The torch that stands, drawn again. The owner, of a torch on the first marble floors: "What concerns me the most is how out
of place the torch looks. No doubt torch needs a new look too!"

What was the matter: the one in the game is a stick three pixels wide with a cup of iron on it, all of one tone down its
length, and it ends where it meets the floor, as if it had been pushed through it. So these have a body: something to burn
that one can see, light down one side and shade down the other, and a foot that stands on any floor, on stone as on earth.
The flame is the one the explorer carries (`torch.FIRE`, which the owner has approved), so that what one sets down is what
one had in the hand.

    python3 -W ignore torches.py <folder>
"""

import os
import sys

import numpy as np

import torch as T
from kit import Sheet, hexc

INK = {k: hexc(v) for k, v in dict([
    ("1", "#3b2230"), ("2", "#5b3530"), ("3", "#7f4d38"), ("4", "#a56c48"), ("5", "#cb945f"), ("6", "#e6bd86"),                  # wood
    ("A", "#4a2530"), ("B", "#72343a"), ("C", "#9c4a40"), ("D", "#c46a48"), ("E", "#e39a62"),                                    # cloth, soaked and singed
    ("a", "#2a2a3a"), ("b", "#44465c"), ("c", "#646a84"), ("d", "#8e98b0"), ("e", "#c2cddc"),                                    # iron
    ("p", "#46424f"), ("q", "#65616f"), ("r", "#8a8694"), ("s", "#b1aebb"), ("t", "#d4d2da"),                                    # stone
    ("g", "#2f5a3a"), ("h", "#4a8244"), ("i", "#7cae52"),                                                                        # moss
    ("u", "#a8401c"), ("v", "#e8782a"), ("w", "#ffb84a"), ("x", "#ffe9a6"),                                                      # what glows
    ("y", "#7d5c42"), ("z", "#b8915f"), ("Y", "#e8cf9a")]).items()}                                                              # rope

# Each: its rows, where its foot is in them (column), where the flame's foot is (column, row), and which of its pixels glow.
# They are seen as all that stands is, from high up (docs/art/view.md): one looks into what burns, and the flame comes out of the middle of it.
STANDS = dict(
    bound=(("...BCCBA...", "..C1uvu1A..", "..DuvwvuA..", "..DC1u1BA..", "..EDDCCBA..", "..DBEDCBA..", "..CEDBDCA..", "..BCDECBA..", "...YYzzy...", "....CDBC...", "....542B...", "....532....", "....642....", "...s542q...", "..tss42rqp.", "..rqtsrpqp.", "...ppqqpp.."), 5, (5, 2), "uvwx"),
    basket=(("...ceedc...", "..evvwvvc..", "..dvwxwvb..", "..euvwvub..", "..cduuubb..", "..bdeedcb..", "..dvbwbva..", "..dubvbua..", "...deccb...", "....dcb....", "....542....", "....532....", "....edb....", "...e542b...", "..ed.2.cb..", "..c..b..b.."), 5, (5, 2), "uvwx"),
    branch=(("...4.5.3...", "..5vvwvv3..", "..5vwxwu3..", "..54wwvu32.", "..554vu332.", "...i54432..", "..ihh432g..", "...h5432...", "....5432.3.", "....54232..", "...5432....", "...5432....", "...6432....", "..i5432hg..", "..hggghgg.."), 5, (5, 2), "uvwx"),
    bundle=(("...65654...", "..6vwxwv4..", "..5u1v1u3..", "..6565443..", "..5454332..", "..YYYzzyy..", "..5454332..", "...54432...", "...YYzzy...", "...54432...", "..5.543.3..", "..5.532.2..", ".54.542.32.", ".5..532..2.", "54..542..32", "4...532...2"), 5, (5, 1), "uvwx"),
)


def torch_(name, k):
    """One of them at a frame of its flame: the thing, and what of it shines."""
    rows, foot, (fx, fy), hot = STANDS[name]; w, h_ = max(len(r) for r in rows), len(rows); f = T.fire(k); up = f.oy + 1; s, g = Sheet(w + 10, h_ + up + 2, foot + 5, h_ + up), Sheet(w + 10, h_ + up + 2, foot + 5, h_ + up)
    for j, row in enumerate(rows):
        for i, c in enumerate(row):
            if c != ".":
                s.put(i - foot, j - h_ + 1, INK[c])
                if c in hot: g.put(i - foot, j - h_ + 1, INK[c])
    for j, i in zip(*np.nonzero(f.on)): x, y = i - f.ox + fx - foot, j - f.oy + fy - h_ + 3; s.put(x, y, f.rgb[j, i]); g.put(x, y, f.rgb[j, i])
    return s, g


if __name__ == "__main__":
    from PIL import Image
    z = 14; W = Image.new("RGB", (len(STANDS) * 24 * z, 40 * z), (86, 74, 84))
    for n, name in enumerate(STANDS):
        s, _ = torch_(name, 0); a = np.zeros(s.on.shape + (4,), np.uint8); a[..., :3] = np.clip(s.rgb, 0, 255); a[..., 3] = s.on * 255; im = Image.fromarray(a).resize((s.on.shape[1] * z, s.on.shape[0] * z), 0); W.paste(im, ((n * 24 + 2) * z, 4 * z), im)
    W.save(os.path.join(sys.argv[1], "torches.png")); print(W.size)
