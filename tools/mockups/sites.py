#!/usr/bin/env python3
"""
What stands at the sites (milestone 29), as it is in the game: the pictures of smallplaces.py and newplaces.py gone over once more, each in as many ways as the game shows it. export_sites.py writes them out.

    python3 -W ignore tools/mockups/sites.py out.png [names]
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from beds import BARK, STRAW, Thing, ball, pad, rod  # noqa: E402
from block import ramp  # noqa: E402
from smallplaces import GILL, GLOWCAP, STALK, TIMBER  # noqa: E402

DRY = ramp("#2a1a16", "#46301f", "#6a4a28", "#916a36", "#b88f4c", "#dcb870", "#f6e2a8")
PETAL = ramp("#4e1216", "#8a1e18", "#c8341a", "#f05a22", "#ff8a34", "#ffbe58", "#ffeaa0")
HEART = ramp("#a8420e", "#e07a14", "#ffb02c", "#ffd85a", "#fff0a0", "#fffbe0", "#ffffff")
BUD = ramp("#2c1216", "#4c1c1c", "#702822", "#96382a", "#b8503a", "#d8785a", "#f0a884")
CAPDIM = ramp("#0c2029", "#143440", "#1d4b56", "#2b6570", "#43808a", "#6a9fa4", "#9cc4c2")
GILLDIM = ramp("#0e2630", "#163a44", "#214f58", "#33686e", "#4e8488", "#76a4a4", "#a4c6c0")


def lit_only(s, ramps, least):
    """Marks what of a picture gives light: where it is of one of these ramps, from this tone up."""
    s.lit = np.zeros(s.on.shape, bool)
    for r in ramps:
        for c in np.asarray(r, int)[least:]: s.lit |= s.on & (np.abs(np.asarray(s.rgb, int) - c).sum(-1) < 3)
    return s


# Fire poppies are too small for shapes: each is put down pixel by pixel. A bowl of petals like flames, seen from a little above, with the glow in it; thin stems, and low feathery leaves of the dry gold everything has that grows on ash.
POPPY = dict(a="#6e1418", b="#a8221a", c="#dc3e1c", d="#f8702a", e="#ffa844", f="#ffd86c", g="#fff4b4", s="#5c3c22", t="#8c6634", u="#c09650", v="#e8c882", p="#3c1a1c", q="#5e2824", r="#8a3e30")
OPEN = (
    (".......dd.cd......", ".....dddcdccd.....", "....dccbeebccd....", "....cbefggfebc....", "....cbbefffebb....", "...dcccbeebccca...", "....bccccccccb....", ".....abccccba.....", ".......abba.......", "........s.........", "........t....dd...", "........s...dcfc..", "..v....tt...cfgfb.", "...uv..s....bccca.", "....tu.s..u..aba..", "..v..tts.tu..ts...", "...uttstttuut.....", ".....sttsts.......", "......sts........."),
    ("...dcdd...........", "..dccdcd..........", ".dcbefebc.........", ".cbefggfb...dc....", ".cbbfgfeb..dcdcd..", "..bccecca.dcefecb.", "...abbba..cbfgfeb.", ".....s....bccecca.", ".....t.....abbba..", ".....s......s.....", ".v...st.....t.....", "..u...s....s...v..", "...tu.st..ts..u...", "....tt.s.ts.tu....", ".v...tts.sttt.....", "..uuttttststuuv...", ".....sttstts......", "......sttss......."),
    ("......d..cd.......", "....ddcdcccd......", "...dcccbeccdd.....", "...cbbefgfebcd....", "..dcbefgggfebc....", "...cbbefgfebbb....", "...bcccbebccca....", "....abccccccb.....", "......abbba.......", "........s.........", "........t.........", "..v.....s.....v...", "...u....ts...u....", "....tu...s.tu.....", "..v..tut.stt..uv..", "...uuttttstttuu...", "......sttsts......", ".......sts........"),
    ("..........cdd.....", "...dcd...dcdcd....", "..dcfcd.dcbefbc...", "..cfgfb.cbefgfb...", "..bccca.cbbfeeb...", "...aba..bcccbca...", "....s....abbba....", "....t......s......", "....st..dcdt......", ".v...s.dcfcd......", "..u..stcfgfb..v...", "...tu.sbccca.u....", "....tt.sabastu....", ".v...tts.sttt.....", "..uuttttststtuuv..", ".....sttstts......", "......sttss......."))
SHUT = (
    ("..................", "..................", "..................", "..................", ".......pq.........", ".......qrq........", "......pqrr........", "......pqqrp.......", ".......pqp........", "........s.........", "........t.........", "........s....qq...", "..v....tt...pqr...", "...uv..s....pqq...", "....tu.s..u..sp...", "..v..tts.tu..ts...", "...uttstttuut.....", ".....sttsts.......", "......sts........."),
    ("..................", "..................", "...pq.............", "...qrq............", "..pqrr............", "..pqqp.....pq.....", "...ps.....pqrq....", ".....s....pqrr....", ".....t.....pqp....", ".....s......s.....", ".v...st.....t.....", "..u...s....s...v..", "...tu.st..ts..u...", "....tt.s.ts.tu....", ".v...tts.sttt.....", "..uuttttststuuv...", ".....sttstts......", "......sttss......."),
    ("..................", "..................", "..................", ".......pq.........", ".......qrq........", "......pqrrq.......", "......pqrrp.......", ".......pqp........", "........s.........", "........s.........", "........t.........", "..v.....s.....v...", "...u....ts...u....", "....tu...s.tu.....", "..v..tut.stt..uv..", "...uuttttstttuu...", "......sttsts......", ".......sts........"),
    ("..................", "...........q......", "....q.....qrq.....", "...qrq...pqrr.....", "...pqr...pqqp.....", "...pqp....ps......", "....s......s......", "....t......s......", "....st...qqt......", ".v...s..pqr.......", "..u..st.pqq...v...", "...tu.s..ps..u....", "....tt.s..sstu....", ".v...tts.sttt.....", "..uuttttststtuuv..", ".....sttstts......", "......sttss......."))


def by_rows(rows, tones, lit=""):
    """A picture put down pixel by pixel, a letter to a tone, its foot the middle of its lowest row."""
    from kit import Sheet; w, h = len(rows[0]), len(rows); s = Sheet(w, h, w // 2, h); s.lit = np.zeros((h, w), bool)
    for y, row in enumerate(rows):
        for x, c in enumerate(row):
            if c != ".": s.on[y, x] = True; s.rgb[y, x] = [int(tones[c][i:i + 2], 16) for i in (1, 3, 5)]; s.lit[y, x] = c in lit
    return s


def fire_poppy(k=0, open_=True): return by_rows((OPEN if open_ else SHUT)[k], POPPY, "efg" if open_ else "")


def skep(k=0):
    """A hive of straw in coils on a stand of three legs, its door toward us. 0 full, 1 one whose honey is taken, its lid of straw askew."""
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.hypot(x, (y + 6) * 1.1) - 8.4, np.abs(z - 5.4) - 1.0), TIMBER, lambda x, y, z, n: np.where(n[..., 2] > 0.7, 0.2, -0.3))
    for (a, b) in ((-6, -8), (6, -8), (0, 0)): v.add(lambda x, y, z, a=a, b=b: rod(x, y, z, (a, b, 0), (a * 0.8, b, 5), 1.1), TIMBER, lambda x, y, z, n: -0.4)
    coil = lambda z: np.abs(np.mod(z, 2.5) - 1.25)
    v.add(lambda x, y, z: np.maximum(pad(x, y, z, (0, -6, 6.0), (7.8, 6.9, 12.6), 2.3) - 0.35 * np.cos(np.mod(z, 2.5) / 2.5 * 2 * np.pi), 6.2 - z), STRAW, lambda x, y, z, n: np.where(coil(z) > 0.9, -1.3, -0.1) - 0.55 * k)
    v.add(lambda x, y, z: np.maximum(np.hypot(x, z - 8.6) - 1.7, np.abs(y - 0.6) - 1.4), BARK, lambda x, y, z, n: -2.4)
    return v.picture(w=22, back=15, front=4, high=21)


COMB = dict(c="#5e300a", d="#8c4c0c", e="#b86a10", f="#e8981c", g="#ffc648", h="#fff0a8")
HONEYCOMB = ("...eeee..eeee...", "..ehggfeehggfe..", "..egddfeegddfe..", ".eefdcfeefdcfee.", "ehggfeehggfeehge", "egddfeegddfeegfe", "efdcfeefdcfeefce", ".eeeeeeeeeeeeee.", "..ehggfeehggfe..", "..egddfeegddfe..", "..efdcfeefdcfe..", "...eeee..eege...", "...........hg...", "...........gf...", "............g...")


def honey():
    """A piece of comb with honey running out of it."""
    return by_rows(HONEYCOMB, COMB)


TRACK = dict(a="#2a1a16", b="#5a3c2a", c="#8c6440", d="#b88a58", r="#33222a", s="#6a4a48", t="#c8ac9a", u="#a78678")
RAIL_HELD = ("...cd...cd...cd..", ".tttttttttttttttt", ".usssssssssssssss", ".rrrrrrrrrrrrrrrr", "...bc...bc...bc..", "...bc...bc...bc..", "...bc...bc...bc..", ".tttttttttttttttt", ".usssssssssssssss", ".rrrrrrrrrrrrrrrr", "...ab...ab...ab..")
WAGON = dict(d="#1f1418", e="#38241f", a="#573a2a", b="#7b5538", c="#a07648", h="#2b2d3e", i="#8d91a6", j="#5f6378", k="#454860", w="#4a4e62", v="#b4b8c8", z="#23202c")
CART_HELD = (".iiiiiiiiiiiiii.", "ijkkkkkkkkkkkkji", "ijdddddddddddeji", "ijddddddddddeeji", "ijiiiiiiiiiiiiji", "hjjjjjjjjjjjjjjh", ".hbcbkjbbjkbcbh.", ".habbkjbbjkbbah.", "..hkkkkhhkkkkh..", "..kwwk.hh.kwwk..", ".kwvvwk..kwvvwk.", ".kwvvwk..kwvvwk.", "..kwwk....kwwk..")


def rail_held(): return by_rows(RAIL_HELD, TRACK)


def cart_held(): return by_rows(CART_HELD, WAGON)


# What export_sites.py writes out, in this order: a name, its pictures, and what they are.
WRITTEN = [
    ("FirePoppies", lambda: [fire_poppy(k) for k in range(4)], "Fire poppies, open."), ("FirePoppiesShut", lambda: [fire_poppy(k, False) for k in range(4)], "And shut."),
    ("Hives", lambda: [skep(0)], "A hive."), ("HivesEmpty", lambda: [skep(1)], "One whose honey is taken."),
]
HELD = [("honey", honey), ("rail", rail_held), ("mine cart", cart_held)]

THINGS = dict(poppy=lambda: [fire_poppy(k) for k in range(4)] + [fire_poppy(k, False) for k in range(4)], skep=lambda: [skep(0), skep(1)], held=lambda: [honey(), rail_held(), cart_held()], honey=lambda: [honey()])

if __name__ == "__main__":
    from PIL import Image
    k = 7; names = sys.argv[2:] or list(THINGS); rows = [THINGS[n]() for n in names]; w = max(sum(s.on.shape[1] + 4 for s in r) for r in rows); hs = [max(s.on.shape[0] for s in r) + 4 for r in rows]; o = np.zeros((sum(hs), w, 3)); o[:] = (86, 78, 84); y0 = 0
    for r, hh in zip(rows, hs):
        x0 = 2
        for s in r:
            for y, x in zip(*np.nonzero(s.on)): o[y0 + hh - 2 - s.on.shape[0] + y, x0 + x] = s.rgb[y, x]
            x0 += s.on.shape[1] + 4
        y0 += hh
    im = Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)); im.resize((im.width * k, im.height * k), 0).save(sys.argv[1]); print(im.size)
