# More travellers (24 December 2026; the owner: "we need at least 3x as many travelers (and the travelers can also sometimes trade or have other interactions!)"). Sixteen of them, told as folk.py tells everybody, each with something of their own to do with whoever talks to them (docs/work/m21-tavern/people.md).
#
#   python3 -W ignore tools/mockups/folk_more.py out.png

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import F, ramp, specks  # noqa: E402,F401
from folk import *  # noqa: E402,F401,F403
from folk import BRASS, CREAM, FOREST, FUR, HAIRS, HONEY, INDIGO, IRON, LACQUER, LEATHER, MOSSY, MUSTARD, PLUM, ROSE, RUSSET, SKINS, SKIRT, SLATE, STEEL, STRAW, TEAL, WALNUT, apron, beads, belt, braces, buttons, cloak, collar, one, pack, pauldrons, plate, posy, sash, scarf, scrolls, shawl, strap, stripes, told, vest  # noqa: E402

NIGHT = ramp("#1d2040", "#282d55", "#363e6c", "#4a5586", "#6572a2", "#8c98be", "#c0c8de")
NAVY = ramp("#1e2740", "#2a3757", "#3a4b72", "#50658f", "#7086aa", "#99abc6", "#cdd8e4")
FELT = ramp("#4a4340", "#635955", "#7f736c", "#9b8e83", "#b7aa9c", "#d2c7b8", "#ece4d6")
WOOL = ramp("#94867c", "#b3a599", "#cfc2b4", "#e4d9ca", "#f3ebdf", "#fcf7ee", "#fffefa")


# ------------------------------------------------------------------------------------------------------------ what these wear and carry

def pans():
    """What a tinker has on his back: a kettle, two pans, a ladle, all of it ringing."""
    def on(v, who, q):
        z, d = q["hip"], q["d"]; v.add(v.egg(0, -d - 3.0, z + 4.4, 5.0, 3.4, 5.4, 2.6), LEATHER, soft=1.0, tone=0.0)
        for r, h_, c in ((-5.4, 6.4, STEEL), (5.6, 5.2, BRASS)): v.add(v.egg(r, -d - 3.0, z + h_, 3.4, 1.6, 3.4), c, soft=0.9, tone=0.4); v.add(v.limb([(r, -d - 3.0, z + h_ + 3.0), (r * 1.1, -d - 3.0, z + h_ + 7.4)], 0.7), c, tone=0.9)
        v.add(v.egg(0, -d - 3.4, z + 10.6, 3.6, 3.0, 2.6), IRON, soft=0.9, tone=0.7); v.add(v.limb([(-2.6, -d - 3.4, z + 12), (0, -d - 3.4, z + 14.6), (2.6, -d - 3.4, z + 12)], 0.6), IRON, tone=1.2)
        for s in (-1, 1): v.add(v.loft(q["shape"], 0.5, 0, q["fw"]) & (np.abs(v.R - s * 3.4) < 0.8) & (v.Z > z + 2.6), LEATHER, tone=-0.3)
    return on


def cheese():
    """A whole wheel of it, on straps."""
    def on(v, who, q):
        z, d = q["hip"], q["d"]; m = (np.hypot(v.R, v.Z - z - 2.6) < 7.8) & (v.U < -d - 0.6) & (v.U > -d - 5.6); v.add(m, MUSTARD, soft=1.2, tone=0.4, tex=told(v, lambda r, f, z_, top: np.where(np.abs(np.hypot(r, z_ - z - 2.6) - 6.0) < 0.5, -0.9, 0)))
        for s in (-1, 1): v.add(v.loft(q["shape"], 0.5, 0, q["fw"]) & (np.abs(v.R - s * 3.6) < 0.9) & (v.Z > z + 2.0), LEATHER, tone=0.0)
    return on


def satchel(cloth=LEATHER):
    """A postman's bag, letters in it."""
    def on(v, who, q):
        z, H, a = q["hip"], q["high"], q["a"]; v.add(v.loft(q["shape"], 0.5, 0, q["fw"]) & (np.abs(v.R * 0.95 - (v.Z - z - H * 0.42)) < 0.95), cloth, tone=0.2, soft=0.6); v.add(v.egg(-a - 1.0, 1.0, z - 0.2, 2.6, 4.0, 3.4, 3.0), cloth, soft=0.8, tone=0.4); v.add(v.egg(-a - 1.6, 1.6, z + 1.6, 2.6, 4.2, 1.6, 3.0), cloth, soft=0.7, tone=1.0)
        for k in range(3): v.add(v.block(-a - 2.6 + 0.9 * k, -a - 2.0 + 0.9 * k, -0.8 + 1.0 * k, 2.4 + 0.8 * k, z + 2.0, z + 5.4 - 0.5 * k), CREAM, tone=0.9 - 0.8 * (k % 2))
    return on


def starry(cloth=NIGHT):
    """A cloak with the night sky on it."""
    base = cloak(cloth, 1.6, BRASS, 0.0, 1.8)
    def on(v, who, q):
        base(v, who, q); z, H = q["hip"], q["high"]; ring = v.loft([(1.6, q["a"] + 3.7, q["d"] + 2.9), (z + 2, q["a"] + 2.3, q["d"] + 1.6), (z + H - 1.4, q["a"] + 1.4, q["d"] + 0.9)], 0.35, 0, [-0.9, -0.6, -0.3]) & ~((v.U > 0.4) & (np.abs(v.R) < 4.2 + 0.24 * np.maximum(z + H - 2 - v.Z, 0)))
        a = np.floor(np.arctan2(v.R, v.U) * 7.4 + 40).astype(int); k = np.floor(v.Z / 1.6).astype(int); v.add(ring & (specks(a, k, 8) > 0.90), MUSTARD, tone=1.4)
    return on


def telescope():
    def on(v, who, q): z, d = q["hip"], q["d"]; v.add(v.limb([(4.4, -d - 2.0, z - 1.0, 1.5), (-1.0, -d - 2.4, z + 7.0, 1.9)]), BRASS, soft=0.8, tone=0.3); v.add(v.limb([(-1.0, -d - 2.4, z + 7.0, 2.4), (-4.0, -d - 2.6, z + 11.4, 2.4)]), LACQUER, soft=0.8, tone=0.2); v.add(v.egg(-4.4, -d - 2.6, z + 12.0, 2.3, 2.0, 1.2), BRASS, tone=1.0)
    return on


def lamb():
    """A lamb in his arms, that has seen everything from up there."""
    def on(v, who, q):
        z, f = q["hip"] + 3.4, q["d"] + 1.8; v.add(v.egg(0.4, f, z, 5.6, 2.9, 3.4), WOOL, soft=1.1, tone=0.3, tex=told(v, lambda r, u, z_, top: 1.5 * (specks(np.round(r / 1.4).astype(int), np.round((u + z_) / 1.4).astype(int), 5) - 0.5))); v.add(v.egg(-4.6, f + 2.4, z + 3.8, 2.2, 2.2, 2.4), WALNUT, soft=0.8, tone=1.2); v.add(v.egg(-4.4, f + 1.6, z + 6.0, 2.3, 2.0, 1.3), WOOL, soft=0.8, tone=0.8); [v.add(v.egg(-4.6 + sx * 2.8, f + 1.8, z + 4.4, 1.3, 0.8, 0.8), WALNUT, tone=0.8) for sx in (-1, 1)]; [v.add(v.egg(-4.6 + sx * 1.0, f + 4.4, z + 4.2, 0.55, 0.5, 0.8), CREAM, tone=1.4) for sx in (-1, 1)]
        for r in (-2.0, 2.6): v.add(v.limb([(r, f + 1.6, z - 2.0, 1.0), (r + 0.4, f + 2.0, z - 5.0, 0.9)]), WALNUT, tone=0.7)
    return on


def parrot():
    def on(v, who, q): r, z = -(q["a"] + 0.2), q["hip"] + q["high"] - 0.6; v.add(v.egg(r, 0.2, z + 2.4, 1.8, 1.8, 2.8), FOREST, soft=0.9, tone=1.0); v.add(v.egg(r + 0.2, 0.8, z + 5.2, 1.6, 1.5, 1.5), LACQUER, soft=0.7, tone=0.9); v.add(v.egg(r + 0.4, 2.2, z + 5.0, 0.7, 0.9, 0.7), MUSTARD, tone=1.2); v.add(v.limb([(r, -0.8, z + 1.0, 1.0), (r - 0.6, -2.4, z - 3.6, 0.8)]), MUSTARD, tone=0.4)
    return on


def oilskin():
    """A coat that has been out in it: a flap down the front, its toggles."""
    def on(v, who, q): z = q["hip"]; ring = v.loft(q["shape"], 0.6, 0, q["fw"]) & (v.U > 0); v.add(ring & (np.abs(v.R + 0.2) < 1.1), MUSTARD, tone=0.9); [v.add(ring & (np.abs(v.R - 1.8) < 0.8) & (np.abs(v.Z - z - k) < 0.6), WALNUT, tone=0.4) for k in (1.8, 4.2, 6.4)]
    return on


def cravat(cloth=LACQUER):
    def on(v, who, q): z = q["hip"] + q["high"]; v.add(v.egg(0, q["d"] + 0.4, z - 1.6, 2.4, 1.3, 1.7), cloth, soft=0.9, tone=0.7); v.add(v.egg(0, q["d"] + 0.7, z - 3.4, 1.4, 0.9, 1.4), cloth, soft=0.9, tone=0.3)
    return on


def ruff(cloth=CREAM):
    def on(v, who, q): z = q["hip"] + q["high"] - 0.6; v.add(v.loft([(z - 1.0, 5.4, 4.6), (z + 0.6, 5.6, 4.8), (z + 1.2, 3.4, 3.0)], 0, 0, q["lean"]), cloth, soft=0.8, tone=0.5, tex=told(v, lambda r, f, z_, top: 1.0 * np.sin(np.arctan2(r, f) * 13)))
    return on


def honeypot():
    def on(v, who, q): z, a = q["hip"], q["a"]; v.add(v.egg(a + 1.4, 1.2, z - 0.2, 2.5, 2.4, 2.8, 2.4), HONEY, soft=0.8, tone=0.7); v.add(v.egg(a + 1.4, 1.2, z + 2.6, 2.4, 2.2, 0.9), CREAM, soft=0.6, tone=0.4); v.add(v.egg(a + 1.4, 3.4, z - 0.4, 1.1, 0.7, 1.1), MUSTARD, tone=1.0)
    return on


# ------------------------------------------------------------------------------------------------------------ and who they are

# Asta reads what is coming out of cards, tea and the way people hold their cups.
one("Asta", skin=SKINS["tan"], hair=HAIRS["black"], hat=PLUM, band=LACQUER, cloth=TEAL, sleeve=LACQUER, legs=PLUM, boots=LEATHER, arm=dict(w=2.2, cuff=MUSTARD), body=dict(wide=0.2, tall=0.0, skirt=SKIRT(PLUM, 2.0, hem=MUSTARD)), over=(shawl(LACQUER), beads(MUSTARD)), more=dict(y="#f8cf62"), head=dict(front=[
    ".....RRRRRR.....",
    "...QRRTTRRRQ....",
    "..QRRTTRRRRRQ...",
    "..QRRRRRRRRRRQ..",
    ".QRRRRRRRRRRRQP.",
    ".UVyVyVyVyVyVUP.",
    ".CCshhssssssSBQQ",
    ".CCsKKssssKKSBQP",
    ".CCssessssesSBBP",
    ".CBbsesnnsesbAB.",
    ".CBssssnnsssSAB.",
    ".yCBsssmmsssABy.",
    ".yBCCsssSSSCBAy.",
    "..CBA.sSSS.BBA..",
    "..BB........AB..",
], side=[
    "....RRRRRR......",
    "..QRRTTRRRQ.....",
    ".QRRTTRRRRRQ....",
    ".QRRRRRRRRRRQ...",
    "PQRRRRRRRRRRRQ..",
    "PUVyVyVyVyVyVV..",
    "QQCCCCCCBhsss...",
    "PQBCCCCCsSssKK..",
    ".PBCCCCsSSssess.",
    "..BBCCCsSsssbesn",
    "..ABCCCCssssssn.",
    "..ABCCCyssssmm..",
    "..AABCCCBsSSs...",
    "...ABBCCB.......",
    "...AAB..........",
], chin=13))

# Birger has fished in water nobody else believes in.
one("Birger", skin=SKINS["rosy"], hair=HAIRS["grey"], hat=MUSTARD, cloth=MUSTARD, sleeve=MUSTARD, legs=NAVY, boots=LACQUER, arm=dict(w=2.6, cuff=MUSTARD), body=dict(wide=1.2, belly=0.7, tall=0.2, skirt=SKIRT(MUSTARD, 0.6)), over=(oilskin(),), head=dict(mid=9, front=[
    "......RRRRRR......",
    "....QRRTTTRRRQ....",
    "...QRRTTRRRRRRQ...",
    "...QRTTRRRRRRRQ...",
    "..QQRRRRRRRRRRQQ..",
    ".QRRTTRRRRRRRRRRQ.",
    "QRRRRRRRRRRRRRRRRQ",
    "PPQQQQQQQQQQQQQQPP",
    "...BshhhsssssSB...",
    "..LBsKKssssKKSBL..",
    "..LMssessssesSMK..",
    "..LMbsesnnsesbMK..",
    "..LLMssnnnnssMLK..",
    "...LMMssmmssMMLK..",
    "...KLMMMMMMMMLK...",
    "....KLLMMMMLLK....",
    "......KLLLLK......",
], side=[
    "......RRRRRR......",
    "....QRRTTRRRQ.....",
    "...QRRTTRRRRRQ....",
    "...QRTTRRRRRRQ....",
    "..QQRRRRRRRRRQ....",
    "QQRRTTRRRRRRRRQQ..",
    "QRRRRRRRRRRRRRRRQ.",
    "PQQQRRQQQQQQQQQQP.",
    ".PPBCCCBshhsss....",
    "....BCCsSssKKs....",
    "....BLLsSSssess...",
    "....KLMLssssbesn..",
    "....KLMMMsbbssnn..",
    ".....KLMMMMssmm...",
    ".....KLLMMMMMMM...",
    "......KLLMMMML....",
    "........KLLL......",
], chin=13))

# Tilde is eight, and asks why.
one("Tilde", skin=SKINS["fair"], hair=HAIRS["ginger"], cloth=MOSSY, sleeve=MOSSY, legs=CREAM, boots=LACQUER, arm=dict(w=1.8, cuff=CREAM), body=dict(wide=-1.7, tall=-4.6, skirt=SKIRT(MOSSY, 1.3, hem=CREAM)), over=(apron(CREAM, True, 2.9, 2.0, 0.4),), more=dict(x="#5fa39a"), head=dict(chin=9, front=[
    "......CCCC......",
    "....CCDDDCCB....",
    "...CDDDDCCCCB...",
    ".x.CDDCCCCCCB.x.",
    "CDxCDhhhhhsCBxCB",
    "DDCCshhhhssSBCCB",
    "DCBssessssesSBCB",
    "CC.bsesnnsesb.CB",
    "CB.sbssssssbS.BB",
    "B...sssmmssS...B",
    "......sSSS......",
], side=[
    "....CCCCC.......",
    "..CCDDDDCCC.....",
    ".CDDDDDDCCCC....",
    ".CDDDDDCCCCCB...",
    ".CDDDCCCCBhhs...",
    ".BCCxCCCBhhhss..",
    "..CDCBsSSsssess.",
    "..DDCB.Ssssbesn.",
    "..DCB..ssssbsss.",
    "..CB...SsssSmm..",
    ".......SSSss....",
]))

# Kaj mends what is broken, and is her father.
one("Kaj", skin=SKINS["tan"], hair=HAIRS["chestnut"], hat=LEATHER, cloth=RUSSET, sleeve=CREAM, legs=SLATE, boots=WALNUT, arm=dict(w=2.4, rolled=True), body=dict(wide=0.7, tall=0.8), over=(pans(), apron(LEATHER, True, 4.6, 3.4, 0.2)), more=dict(z="#ae722a", x="#a9d8d2", y="#ecfaf4"), head=dict(front=[
    "....RRRRRRRR....",
    "...QRTTRRRRRQ...",
    "..QRTTRRRRRRRQ..",
    "..QRRRRRRRRRRQ..",
    "..zzzzzzzzzzzz..",
    "..zzxxyzzxxyzz..",
    "..QzzzzzzzzzzQ..",
    "..BCshhssssSCB..",
    "..BsKKKssKKKsB..",
    "..sSsessssesSS..",
    "..sSbesnnsesbS..",
    "...LLLLnnLLLLS..",
    "..KLMMLLLLMMLK..",
    "...KKssmmssKK...",
    "....ssssssSS....",
    ".....sSSSSS.....",
], side=[
    "...RRRRRRRR.....",
    "..QRTTRRRRRQ....",
    ".QRTTRRRRRRRQ...",
    ".QRRRRRRRRRRQ...",
    ".zzzzzzzzzzzzz..",
    ".zzzzzzzzzxxyz..",
    ".QRRRRQQzzzzzz..",
    ".PQBCCCBshhsss..",
    "..ABCCCsSssKKK..",
    "..ABCCsSSsssess.",
    "...ABCsSsssbesnn",
    "...ABBssssLLLnn.",
    ".....SssssLMMLLK",
    ".....SsssssKmm..",
    "......SSsssss...",
    ".......SSss.....",
]))

# Rosa dances, juggles, and has not sat still since she was born.
one("Rosa", skin=SKINS["brown"], hair=HAIRS["black"], cloth=LACQUER, sleeve=SKINS["brown"], legs=CREAM, boots=MUSTARD, arm=dict(w=1.9, cuff=MUSTARD), body=dict(wide=-0.8, tall=0.4, skirt=SKIRT(LACQUER, 2.6, hem=MUSTARD)), over=(belt(MUSTARD, None, 0.6, 1.8),), more=dict(x="#ff8f8a", y="#ffe08a"), head=dict(mid=9, front=[
    ".....CCDDCCC......",
    "...CCDCCDDCCCB....",
    "..xxDCCDDCCDCCB...",
    ".xxyxCDDCCCCDCCB..",
    ".CxxCCCCCCCCCCCBB.",
    "CDCCCCBBBBBBCCCCB.",
    "CCCCBshhhsssSBCCCB",
    "CDCBsKKssssKKSBCCB",
    "CCCBssessssesSBCCA",
    "BCCBbsesnnsesbBCBA",
    "BCCCssssnnsssSCCB.",
    ".BCCCsssmmsssCCBA.",
    "..BBCCsssSSSCCBA..",
    "....BB.sSSS.BB....",
], side=[
    "....CCDDCCC.......",
    "..CCDCCDDCCCB.....",
    ".CDDCCDDCCDCCB....",
    "CDDCCDDCCCCDCCB...",
    "CDCCCCxxCCCCCCCB..",
    "CCCCCxxyxCCBBBCB..",
    "CDCCCCxxCCBshhss..",
    "CCCCCCCCCsSssKKs..",
    "BCDCCCCsSSsssess..",
    "BCCCCCCsSsssbesn..",
    "BBCCCCCCsssssssn..",
    ".BBCCCCBsssssmm...",
    "..ABBCCB.SSsss....",
    "....ABB...........",
]))

# Balder was a knight once, and is still ready.
one("Balder", skin=SKINS["rosy"], hair=HAIRS["white"], hat=STEEL, band=BRASS, cloth=INDIGO, sleeve=STEEL, legs=IRON, boots=STEEL, arm=dict(w=2.0, cuff=STEEL, glove=LEATHER), body=dict(wide=-0.6, tall=2.0), over=(plate(STEEL), sash(MUSTARD, 1), pauldrons(STEEL), belt(LEATHER, BRASS, 0.6, 1.4)), more=dict(x="#c34540", y="#f07f6c"), head=dict(front=[
    ".......xx.......",
    "......xyyx......",
    "......xyyxx.....",
    ".....RRxxRR.....",
    "...QRTTRRRRQ....",
    "..QRTTRRRRRRQ...",
    "..QRTRRRRRRRRQ..",
    "..UVVVVVVVVVVU..",
    "..LshhhssssSLK..",
    "..LsKKKssKKKSL..",
    "..LssessssesSK..",
    "..KsSesnnsesSK..",
    "...sssnnnnssS...",
    "..LMMMLnnLMMMK..",
    ".LMK.LLmmLL.KMK.",
    ".LK...sSSs...KK.",
    ".K.....KK.....K.",
], side=[
    "....xxx.........",
    "..xxyyyx........",
    ".xyyxxyxx.......",
    ".xyx.RRRRRR.....",
    ".xx.QRTTRRRQ....",
    "...QRTTRRRRRQ...",
    "..QRTRRRRRRRQ...",
    "..UVVVVVVVVVVV..",
    "..KLLLLsshhsss..",
    "..KLLMLsSssKKK..",
    "...KLMsSSsssess.",
    "...KLLsSsssSesn.",
    "....KLsssssssnnn",
    ".....SssssLLLnn.",
    ".....SssssLMMMMK",
    "......SSSsKmmKLM",
    ".......SSSss..KL",
], chin=15))

# Edda writes down what happened, before somebody tells it better.
one("Edda", skin=SKINS["fair"], hair=HAIRS["straw"], cloth=NAVY, sleeve=NAVY, legs=NAVY, boots=LEATHER, arm=dict(w=2.0, cuff=CREAM), body=dict(wide=-0.3, tall=0.4, skirt=SKIRT(NAVY, 1.5, hem=SLATE)), over=(ruff(CREAM), strap(LEATHER, 1)), more=dict(z="#5a3a34", x="#fbf1dc"), head=dict(facial="zx", front=[
    ".....CCCCCC....x",
    "...CCDDDDCCB..xx",
    "..CDDDDDCCCCBxx.",
    ".CDDDDCCCCCCCxB.",
    ".CDDCCCCCCCCxCB.",
    ".CDCBhhhhssBxCBA",
    ".CCBhhhhsssSBCBA",
    ".CCsKKssssKKSCB.",
    ".CCzzzzsszzzzCB.",
    ".CCzwezsszewzCB.",
    ".BCzweznnzewzBA.",
    ".BCbzzsnnszzbBA.",
    "..BCsssmmsssBA..",
    "...BCssssSSBA...",
    ".....sSSSS......",
], side=[
    "x...CCCCCC......",
    "xx.CDDDDCCC.....",
    ".xxDDDDDCCCCB...",
    ".CxDDDDCCCCCB...",
    ".CDxDDCCCCCCCB..",
    ".CDDxCCCCBhhss..",
    ".CDDCxCCBhhhsss.",
    ".CCDCCCsSssKKs..",
    ".BCCCCsSSzzzzz..",
    ".BCCCCsSszsswez.",
    ".ABCCCCsszsswezn",
    "..ABCCCCsszzzzn.",
    "..ABBCCBssssmm..",
    "....ABB.SSSss...",
]))

# Osvald carries a cheese larger than himself, and will not cut it.
one("Osvald", skin=SKINS["rosy"], hair=HAIRS["chestnut"], cloth=CREAM, sleeve=CREAM, legs=LEATHER, boots=WALNUT, arm=dict(w=2.8, rolled=True), body=dict(wide=2.6, belly=2.2, tall=-0.6), over=(cheese(), braces(LACQUER), belt(WALNUT, BRASS, 0.8, 1.4)), head=dict(mid=9, front=[
    "......CC.CCC......",
    "....CDDCCDDCCB....",
    "...CDDCBBCDDCCB...",
    "..CDDChhhhCDDCBB..",
    "..CDChhhhhssCCCB..",
    "..CCshhhhsssssCB..",
    "..BssKKssssKKssB..",
    ".sSsssessssessSS..",
    ".sSbbsesnnsesbbSS.",
    "..sbbbsnnnnsbbbS..",
    "..ssssssmmssssSS..",
    "...ssssssssssSS...",
    "...dSssssssSSSd...",
    "....sssssssSSS....",
    "......SSSSSS......",
], side=[
    ".....CCCCC........",
    "...CCDDDCCC.......",
    "..CDDDDCCCCCB.....",
    "..CDDDCCCCBhhs....",
    ".CDDDCCCCBhhhss...",
    ".CDDCCCCBhhhhsss..",
    ".BCCCCCsSsssKKss..",
    ".BCCCCsSSssssess..",
    "..BBCCsSssssbesnn.",
    "...BBSsssssbbbsnn.",
    ".....Sssssbbbsmm..",
    ".....SSssssssss...",
    "......dSSsssSd....",
    ".......SssssS.....",
]))

# Mo keeps bees, and speaks low so as not to wake them.
one("Mo", skin=SKINS["deep"], hair=HAIRS["black"], hat=STRAW, band=WALNUT, cloth=CREAM, sleeve=CREAM, legs=CREAM, boots=LEATHER, arm=dict(w=2.3, cuff=CREAM, glove=LEATHER), body=dict(wide=0.6, belly=0.4, tall=0.6, skirt=SKIRT(CREAM, 0.9)), over=(belt(LEATHER, BRASS, 0.8, 1.6), honeypot()), more=dict(x="#d8cbb6", y="#b6a892"), head=dict(mid=9, front=[
    "......RRRRRR......",
    ".....RTTRRRRQ.....",
    ".....RTTRRRRQ.....",
    ".....VVVVVVVU.....",
    "..QRRRRRRRRRRRRQ..",
    "QRRTTRRRRRRRRRRRRQ",
    "PQRRRRRRRRRRRRRRQP",
    ".yPQQQQQQQQQQQQPy.",
    ".xyBshhhsssssSByx.",
    ".yxBsKKssssKKSBxy.",
    ".xysssessssessSyx.",
    ".yxsbsesnnsesbSxy.",
    ".xy.sssnnnnssS.yx.",
    ".yx..sssmmsss..xy.",
    ".xy...sssSSS...yx.",
    "..x....SSSS....x..",
], side=[
    "......RRRRRR......",
    ".....RTTRRRRQ.....",
    ".....RTTRRRRQ.....",
    ".....VVVVVVVU.....",
    "..QRRRRRRRRRRRRQ..",
    "QRRTTRRRRRRRRRRRRQ",
    "PQRRRRRRRRRRRRRRQP",
    ".yxyQQQQQQQQQQQPy.",
    ".xyxyBCCshhsss.yx.",
    ".yxyxyCsSssKKs.xy.",
    ".xyxyCsSSsssess.x.",
    ".yxyxBsSsssbesn.y.",
    ".xyxy.Ssssbbssnn..",
    ".yxyx.Ssssssmm....",
    ".xyx...SSSsss.....",
    "..x...............",
], back=[
    "......RRRRRR......",
    ".....RTTRRRRQ.....",
    ".....RTTRRRRQ.....",
    ".....VVVVVVVU.....",
    "..QRRRRRRRRRRRRQ..",
    "QRRTTRRRRRRRRRRRRQ",
    "PQRRRRRRRRRRRRRRQP",
    ".yPQQQQQQQQQQQQPy.",
    ".xyxyxyxyxyxyxyxy.",
    ".yxyxyxyxyxyxyxyx.",
    ".xyxyxyxyxyxyxyxy.",
    ".yxyxyxyxyxyxyxyx.",
    ".xyxyxyxyxyxyxyxy.",
    ".yxyxyxyxyxyxyxyx.",
    ".xyxyxyxyxyxyxyxy.",
    "..x.x.x.x.x.x.x...",
], chin=14))

# Viggo brings the letters, however long it takes.
one("Viggo", skin=SKINS["fair"], hair=HAIRS["straw"], hat=NAVY, band=LACQUER, cloth=NAVY, sleeve=NAVY, legs=NAVY, boots=WALNUT, arm=dict(w=2.0, cuff=LACQUER), body=dict(wide=-0.6, tall=0.8), over=(buttons(BRASS), belt(LEATHER, BRASS, 0.8, 1.4), satchel()), more=dict(y="#f8cf62", z="#2b293a"), head=dict(front=[
    ".....RRRRRRR....",
    "..QRRTTTRRRRRQ..",
    ".QRRTTRRRRRRRRQ.",
    ".PQRRRRRRRRRRQP.",
    "..PUUVVyyVVUUP..",
    "..UUVVVyyVVVUU..",
    "..zzzzzzzzzzzz..",
    "..CBzzzzzzzzBC..",
    "..CsKKssssKKSB..",
    "..sSsessssesSS..",
    "..sbsesnnsesbS..",
    "...sbsnnssbsS...",
    "....sssmmssS....",
    ".....ssssSS.....",
], side=[
    "....RRRRRR......",
    ".QRRTTTRRRRRQ...",
    "QRRTTRRRRRRRRQ..",
    "PQRRRRRRRRRRRQ..",
    ".PUUVVVVVVVVyy..",
    ".UUVVVVVVVVVyyz.",
    ".CCCCCCCBhzzzzzz",
    ".BCDCCCBshhzzz..",
    "..BCCCCsSssKKs..",
    "..ABCCsSSsssess.",
    "...ABBsSsssbesn.",
    "....ABssssbbssn.",
    "......SssssSmm..",
    ".......SSsss....",
]))

# Alma looks for stars, and has begun to look down.
one("Alma", skin=SKINS["fair"], hair=HAIRS["black"], cloth=PLUM, sleeve=NIGHT, legs=NIGHT, boots=LEATHER, arm=dict(w=2.0, cuff=MUSTARD), body=dict(wide=-0.4, tall=1.2, skirt=SKIRT(PLUM, 1.2)), over=(telescope(), starry()), more=dict(y="#f1c152", x="#dcd6dc"), head=dict(chin=13, front=[
    "......CDDC......",
    ".....CDDCCB.....",
    ".....BCCCCB.....",
    "......yyyy......",
    "....CDDDxxCB....",
    "...CDDDDxxCCB...",
    "..CDDDCCCxxCCB..",
    "..CDCBhhhssxCB..",
    "..CCshhhsssSCB..",
    "..CsKKssssKKSB..",
    "..sSsessssesSS..",
    "..ybsesnnsesby..",
    "...sssnnsssSS...",
    "....sssmmsSS....",
    ".....sssSSS.....",
], side=[
    "...CDDC.........",
    "..CDDCCB........",
    "..BCCCCB........",
    "...yyyy.........",
    "..CDDDDxxCC.....",
    ".CDDDDDDxxCCB...",
    ".CDDDDDCCxxCB...",
    ".CDDDDCCCBhxss..",
    ".BCDDCCCBhhhss..",
    ".ABCCCCsSssKKs..",
    "..ABBCsSSsssess.",
    "...ABBsSsssbesn.",
    ".....ysssssssnn.",
    "......SssssSmm..",
    ".......SSsss....",
]))

# Theo tastes everything, writes it down, and is seldom pleased.
one("Theo", skin=SKINS["tan"], hair=HAIRS["black"], cloth=CREAM, sleeve=CREAM, legs=FELT, boots=WALNUT, arm=dict(w=1.9, cuff=LACQUER), body=dict(wide=-0.9, tall=1.4), over=(vest(FELT, 1.6, 0.2), cravat(LACQUER)), head=dict(chin=13, front=[
    ".....CCCCCC.....",
    "...CCDDDCCCB....",
    "..CDDDCCCCCCB...",
    "..CDCCCCCCCCCB..",
    "..CCCCCBBBCCCB..",
    "..CBhhhhsssBCB..",
    "..BshhhhsssSSB..",
    "..BsKKKssKKKSB..",
    "..sSsessssesSS..",
    "..sSbesnnsesbS..",
    "...sssnnnsssS...",
    "...sKKKnnKKKS...",
    "...KsssmmsssK...",
    "....ssssssSS....",
    "......sKKS......",
], side=[
    "....CCCCCC......",
    "..CCDDDDCCCC....",
    ".CDDDDDCCCCCC...",
    ".CDDDCCCCCCCCB..",
    ".CDDCCCCCCBBBB..",
    ".BCCCCCCBhhhss..",
    ".BBCCCCBshhsss..",
    "..ABCCCsSssKKK..",
    "..ABBCsSSsssess.",
    "...ABBsSsssbesn.",
    ".....Sssssssssnn",
    ".....SsssssKKKn.",
    ".....SssssKsmm..",
    "......SSssssss..",
    "........SSsKK...",
]))

# Hjalmar has shot everything there is, and it was larger every time he tells of it.
one("Hjalmar", skin=SKINS["rosy"], hair=HAIRS["russet"], hat=FOREST, band=LEATHER, cloth=MOSSY, sleeve=MOSSY, legs=LEATHER, boots=WALNUT, arm=dict(w=2.6, cuff=LEATHER, glove=LEATHER), body=dict(wide=1.4, belly=0.8, chest=0.4, tall=0.8), over=(collar(FUR, 1.4), strap(LEATHER, 1), belt(LEATHER, BRASS, 0.8, 1.8)), more=dict(x="#d8783c", y="#f6d9a0"), head=dict(mid=9, front=[
    "............xx....",
    "...........xyx....",
    "......RRRRxyx.....",
    ".....RTTRRRyxQ....",
    ".....RTTRRRxRQ....",
    "....UVVVVVVVVVU...",
    ".QRRRRRRRRRRRRRRQ.",
    "QRRTTRRRRRRRRRRRRQ",
    ".PQQQQQQQQQQQQQQP.",
    "..BCshhsssssssCB..",
    "..LMsKKKssKKKsML..",
    "..LMssessssesSMK..",
    "..LMbsesnnsesbMK..",
    "..LMMssnnnnssMMK..",
    "..KLMMMMnnMMMMLK..",
    "...KLMLLmmLLMLK...",
    "....KK.ssSS.KK....",
    ".......SSSS.......",
], side=[
    "...xx.............",
    "...xyxx...........",
    "....xyxRRRR.......",
    ".....xyTTRRRQ.....",
    ".....RxTRRRRQ.....",
    "....UVVVVVVVVU....",
    ".QRRRRRRRRRRRRRRQ.",
    "QRRTTRRRRRRRRRRRRQ",
    ".PQQQQQQQQQQQQQQP.",
    "...BCCCCBshhsss...",
    "...ABCCCsSssKKK...",
    "...ABCLsSSsssess..",
    "....ABLMsSssbesn..",
    ".....KLMMsssssnn..",
    ".....KLMMMMLLLnn..",
    "......KLMMMMMMMLK.",
    ".......KLLLsmmLL..",
    "..........SSss....",
], chin=16))

# Nanna is seventy-one and has only just set out.
one("Nanna", skin=SKINS["rosy"], hair=HAIRS["white"], band=LACQUER, hat=LACQUER, cloth=ROSE, sleeve=ROSE, legs=SLATE, boots=LEATHER, arm=dict(w=2.4, cuff=CREAM, tex=stripes(3.4, 1.3, 1.5)), body=dict(wide=0.9, belly=0.5, tall=-1.6, tex=stripes(3.4, 1.3, 1.5)), over=(pack(MOSSY, MUSTARD), belt(LEATHER, BRASS, 0.2, 1.4)), more=dict(x="#c34540"), head=dict(chin=13, front=[
    "......CDDC......",
    "....CDDDDCCB....",
    "...CDDDDDCCCB...",
    "..CDDDDCCCCCCB..",
    "..UVVVVVVVVVVU..",
    "..UVWVVVVVVVVU..",
    "..CDChhhsssCCB..",
    "..CCshhhsssSCB..",
    "..CsKKssssKKSB..",
    "..CssessssesSB..",
    "..CbsesnnsesbB..",
    "..CbbsnnnnsbbB..",
    ".CD.sssmmsss.CB.",
    ".DC..ssssSS..DC.",
    ".CB...SSSS...CB.",
    ".xx..........xx.",
    ".C............C.",
], side=[
    "....CCDDC.......",
    "..CCDDDDCCC.....",
    ".CDDDDDDDCCCB...",
    ".CDDDDDDCCCCB...",
    ".UVVVVVVVVVVVV..",
    ".UVWWVVVVVVVVV..",
    ".CDDDDDCCChhss..",
    ".CCDDDDCCshhsss.",
    ".BCCDDCsSssKKs..",
    "..BCCCsSSsssess.",
    "..BCDCsSsssbesn.",
    "...CDCBsssbbssnn",
    "...DDC.ssssSmm..",
    "...CDB..SSsss...",
    "...DCB..........",
    "...xx...........",
    "...C............",
]))

# Eske had forty sheep. This is the one that would not stay at home.
one("Eske", skin=SKINS["tan"], hair=HAIRS["chestnut"], hat=FELT, band=LEATHER, cloth=FELT, sleeve=FELT, legs=LEATHER, boots=WALNUT, arm=dict(w=2.2, cuff=CREAM), body=dict(wide=0.0, tall=0.8), over=(cloak(SLATE, 2.2, None, -0.2, 1.4), lamb()), head=dict(mid=9, front=[
    "......RRRRRR......",
    "....QRRTTRRRRQ....",
    "...QRRTTRRRRRRQ...",
    "...QRRRRRRRRRRQ...",
    "...UVVVVVVVVVVU...",
    ".QRRRRRRRRRRRRRRQ.",
    "QRTTRRRRRRRRRRRRRQ",
    ".PQQQQQQQQQQQQQQP.",
    "..CDCBhhhsssBCDC..",
    "..DCCshhssssSCCD..",
    "..CCsKKssssKKSCC..",
    "..BCssessssesSCB..",
    "..BCbsesnnsesbCB..",
    "...BsssnnsssSB....",
    ".....sssmmsSS.....",
    "......sssSSS......",
], side=[
    "......RRRRRR......",
    "....QRRTTRRRRQ....",
    "...QRRTTRRRRRRQ...",
    "...QRRRRRRRRRRQ...",
    "...UVVVVVVVVVVU...",
    ".QRRRRRRRRRRRRRRQ.",
    "QRTTRRRRRRRRRRRRRQ",
    ".PQQQQQQQQQQQQQQP.",
    "..CDCCDCCBhhsss...",
    "..DCCDCCCshhsss...",
    "..CCDCCCsSssKKs...",
    "..BCCCCsSSsssess..",
    "...BCCBsSsssbesn..",
    "....BB.ssssssssnn.",
    ".......SsssssSmm..",
    "........SSssss....",
]))

# Magnus has had four ships. He is looking for the sea.
one("Magnus", skin=SKINS["tan"], hair=HAIRS["black"], hat=WALNUT, band=MUSTARD, cloth=NAVY, sleeve=NAVY, legs=CREAM, boots=IRON, arm=dict(w=2.4, cuff=MUSTARD), body=dict(wide=0.9, chest=0.4, tall=1.2, skirt=SKIRT(NAVY, 0.7, hem=MUSTARD)), over=(vest(LACQUER, 2.4, 0.2), buttons(BRASS), sash(LACQUER, -1), parrot()), more=dict(M="#b4aeb8", y="#f1c152"), head=dict(mid=9, front=[
    "......QRRRRQ......",
    ".....QRTTRRRQ.....",
    ".VVPPQRTRRRRQPPVV.",
    "VRRVVQRRRRRRQVVRRV",
    "VRTRRVVRRRRVVRRRRV",
    ".VRRRRRVVVVRRRRRV.",
    "..VVRRRRRRRRRRVV..",
    "...BVVVRRRRVVVB...",
    "...BsKKVVVVKKSB...",
    "..CBssessssesSBC..",
    "..KLbsesnnsesbLK..",
    ".yKLLssnnnnssLLK..",
    "..KLLLLLnnLLLLLK..",
    "..KLMLLLmmLLLMLK..",
    "...KLMLLLLLLMLK...",
    "....KLLMMMMLLK....",
    "......KLLLLK......",
    "........KK........",
], side=[
    ".....QRRRRQ.......",
    "....QRTTRRRQ......",
    "VV..QRTRRRRQ......",
    "VRVVQRRRRRRRQ..VV.",
    "VRRRVVVVVVVVVVVRRV",
    ".VRTRRRRRRRRRRRRRV",
    "..VVVRRRRRRRRRVVV.",
    "....BCVVVVVVVV....",
    "....BCCCsSssKKs...",
    "...BBCCsSSsssess..",
    "....BBysSsssbesn..",
    ".....KLLsssssssnn.",
    ".....KLLLLLLLLnn..",
    ".....KLMLLLLLmmL..",
    "......KLMLLLLLLL..",
    ".......KLMMMLLK...",
    "........KLLLK.....",
], chin=14))


if __name__ == "__main__":
    import folk as K
    from teahouse import planks
    who = K.FOLK[26:]; put = []
    for i, w in enumerate(who): x = 20 + 27 * i; put += [(K.figure(w, mouth="smile"), x, 36), (K.figure(w, way="east"), x, 74), (K.figure(w, way="back"), x, 112), (K.figure(w, "drink", seat=6.0), x, 150)]
    K.shown(put, 14 + 27 * len(who), 158, 5, sys.argv[1], planks)
