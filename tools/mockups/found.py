#!/usr/bin/env python3
"""
The chests one finds out in the lands (decision 0212; the owner, 29 December 2026: "Dont think we need this many chest mechanics! ... Most are just fine, and some rarer ones can be!"), two tiles broad as those of a home (chests.py), so that whoever has emptied one can take it
home. Most just open: one of oak, one a land has a look of its own for, a golden one now and then. Three have a catch: the camp's strongbox has a lock, the moon's opens by night, and one has legs.

    python3 -W ignore tools/mockups/found.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import chests as C  # noqa: E402
from beds import GOLD  # noqa: E402
from block import field, ramp  # noqa: E402

sys.path.append(os.path.join(os.path.dirname(os.path.abspath(__file__)), "far"))
import landchests  # noqa: E402

MOSSWOOD = ramp("#1a1712", "#33291c", "#50402a", "#6f5a3a", "#927a50", "#b89f70", "#dccaa0")
MOSS = ramp("#14301c", "#1f4a22", "#33692a", "#4f8c34", "#77b144", "#a8d364", "#dcf29a")
BASALT = ramp("#16151c", "#26242e", "#393643", "#504c5a", "#6d6875", "#928c97", "#c4bdc4")
EMBERS = ramp("#7a1c10", "#b8330f", "#ec6114", "#fc9628", "#ffc84e", "#ffe88c", "#fffbe0")
DEEP = ramp("#131a2e", "#1f2c48", "#304466", "#46618a", "#6484ac", "#90b0cf", "#cfe4f2")
VIOLET = ramp("#2a1450", "#472487", "#6d3dbe", "#9763e4", "#c094fa", "#e2c8ff", "#ffffff")
NIGHT = ramp("#0f1030", "#1a1d4c", "#29306e", "#3d4992", "#5b69b4", "#8b98d4", "#cdd6f4")
SILVER = ramp("#20222e", "#3e4254", "#646a80", "#9198ac", "#bcc3d2", "#e0e6ee", "#ffffff")
MOONLIGHT = ramp("#3c4a78", "#6076a8", "#90a8d2", "#c0d2ee", "#e2ecfa", "#f8fcff", "#ffffff")


def grown(lid, x, arc, z):
    """Moss over its lid in patches, thickest at its back, and hanging down its front."""
    n = np.where(lid, field(x + 40, arc * 7 + 60, 4.6, 3), field(x + 40, 0 * z + 31, 2.7, 8)); up = np.where(lid, n + 0.16 * (arc - 1.3) > 0.50, z > 8.6 - 9.0 * np.clip(n - 0.36, 0, 1))
    return up, np.where(lid, 0.3 + 2.4 * (n - 0.5), np.where(z > 6.4, 0.5, -0.5))


def cracked(lid, x, arc, z):
    """Cracks with fire in them."""
    n = np.where(lid, field(x + 40, arc * 7 + 60, 6.4, 9), field(x + 40, z * 1.2 + 20, 6.4, 12)); return (np.abs(n - 0.5) < np.where(lid, 0.034, 0.040)) & (lid | (z > 1.4)), 1.6 + 0 * x


RUSTED = ramp("#1a1218", "#33222a", "#503640", "#735058", "#9c7270", "#c89c8c", "#f0d4c0")
GREY = ramp("#1a1418", "#342828", "#524038", "#735c4c", "#967c64", "#bca284", "#e6d2b0")
PELT = ramp("#22130f", "#45271c", "#6e4230", "#9a6246", "#c08862", "#deb08a", "#f8dcb8")


def pelt(lid, x, arc, z):
    """A hide thrown over half of its lid and nailed down, sewn of two, its hem hanging over the front (the goblins', decision 0258)."""
    edge = 0.8 + 0.8 * np.sin(arc * 3.2 + 0.6) + 0.5 * np.sin(arc * 7.0); up = lid & (x > edge - 5.2) & (x < 9.2 + 0.7 * np.sin(arc * 5.0)) & (arc > 0.35); hang = ~lid & (x > -3.0) & (x < 8.0 + 0.4 * np.sin(z * 2)) & (z > 5.6 - 1.5 * np.sin((x + 3) * 0.62))
    seam = up & (np.abs(x - 3.4 - 0.4 * np.sin(arc * 4)) < 0.5); return up | hang, np.where(seam, np.where(np.mod(arc * 5, 1) < 0.55, -1.5, 0.9), np.where(up & (x < edge - 4.2), 1.1, 0.25 + 0.5 * np.sin(x * 1.1)))


KINDS = dict(oak=C.KINDS["oak"], mossy=dict(tones=MOSSWOOD, bands=C.VERDIGRIS, lock=C.BRASS, over=(MOSS, grown)), ember=dict(tones=BASALT, bands=C.WROUGHT, lock=EMBERS, over=(EMBERS, cracked), rim=EMBERS),
             deep=dict(tones=DEEP, bands=C.STEEL, lock=C.STEEL, lining=VIOLET), golden=dict(tones=np.asarray(GOLD), bands=C.CHERRY, lock=C.GEM, lining=C.SILK), strong=dict(tones=C.WROUGHT, bands=C.BRASS, lock=C.BRASS, held="rivets", iron=True),
             moon=dict(tones=NIGHT, bands=SILVER, lock=SILVER, lining=MOONLIGHT), restless=dict(tones=C.OAK, bands=C.BRONZE, lock=C.BRASS), goblin=dict(tones=GREY, bands=RUSTED, lock=RUSTED, held="rivets", over=(PELT, pelt), rim=RUSTED),
             **{k: dict(tones=of, bands=with_) for k, (_, of, with_) in landchests.LOOKS.items()})             # (those of the far lands: far/landchests.py)
SEALED = [("oak", {}), ("mossy", {}), ("ember", {}), ("deep", {}), ("golden", {}), ("strong", {}), ("moon", {}), ("moon", dict(night=True)), ("restless", {}), ("goblin", dict(locked=False)), ("goblin", {}), *((k, {}) for k in landchests.LOOKS)]          # in the order of Content's FoundChests
LOCK = ("..eee..", ".e...d.", ".e...d.", "eddddcb", "edckcdb", "edckcdb", "dcckccb", "cbbbbba")
CRESCENT = ("...eeee.", "..eeed..", ".eeed...", ".eeed...", ".eeed...", ".eeedd..", "..eeeddd", "...eedd.")


# The skull of a beast that the goblins nail to theirs, its horns before the lid; and the lock it holds in its teeth.
HORNED = ("i.................h", "ih...............hg", "ihg.............hgg", ".hhg...sttts...hgf.", ".hhhggsttttrrgggff.", "..hhggttttttrggff..", "....ppskktkkrqp....", "......skkskkr......", ".......sttrr.......", ".......srsrq.......", ".......q.q.q.......")
HORNED_ = dict(i="#fff3d2", h="#e2bd80", g="#b08650", f="#7a5836", t="#fbf3e0", s="#e4d3b6", r="#c2aa8c", q="#8e7664", p="#5e4a44", k="#2a1e24")
BITTEN = ("..b.b..", ".eeddc.", ".edkkc.", ".eddkb.", ".cccbb.")
HORNED_SMALL = ("i.......h", "hh.tts.gg", ".hhktkgg.", "...ttr...", "...srq...")


def chest(kind, turn=0.0, locked=True, night=False, small=False):
    if kind in landchests.LOOKS: return landchests.chest(kind, turn, small, home=not locked)
    s = C.chest(turn=turn, small=small, **KINDS[kind]); s.lit = np.zeros(s.on.shape, bool)
    if kind == "ember": s.lit = s.on & (np.abs(s.rgb.astype(float) - np.asarray(EMBERS, float)[:, None, None]).sum(-1).min(0) < 3)
    if kind == "goblin":
        rows = HORNED_SMALL if small else HORNED; C.stamp(s, rows, s.ox - len(rows[0]) // 2 - 1, s.oy + (-3 if small else -5) - len(rows) + 1, {c: [int(v[i:i + 2], 16) for i in (1, 3, 5)] for c, v in HORNED_.items()})
        if locked and turn == 0 and not small: C.stamp(s, BITTEN, s.ox - 4, s.oy - 7, dict(zip("bcdek", [*C.BRASS[2:6], (30, 18, 26)])), False)
    if small: return s
    if kind == "strong" and turn == 0 and locked: C.stamp(s, LOCK, s.ox - 4, s.oy - 13, dict(zip("abcdek", [*C.BRASS[1:6], (30, 18, 26)])), False)
    if kind == "moon" and turn < 0.3:
        up = 0 if turn == 0 else 1; C.stamp(s, CRESCENT, s.ox - 4, s.oy - 24 - up, dict(zip("de", MOONLIGHT[4:6] if night else SILVER[3:5])))
        if night:
            for j, row in enumerate(CRESCENT):
                for i, c in enumerate(row):
                    if c != ".": s.lit[s.oy - 24 - up + j, s.ox - 4 + i] = True
    return s


# ---- The one that runs --------------------------------------------------------------------------------------
# Its body is looked at once from each side, its lid shut and twice ajar, and moved as a whole; its legs are small things of a few tones that go with it (decision 0170: a walk is a body that moves, and its colours stay with it).

LEG = np.asarray(C.BRONZE)
AJAR = (0.0, 0.10, 0.24)                                                                                                # its lid shut, as it claps when it runs, and as it gasps for breath
UP = 5                                                                                                                  # how many pixels it stands off the ground
SIDE = 10.4, -21.4, -1.0, 8.6, 8.8                                                                                      # what it measures seen from its side: stout, or it is a plank on end (the owner, 29 December 2026: "Side view of the chest needs to be substantially thicker")
_bodies = {}


def leg(o, hx, hy, x, y, near):
    """One of its legs, from under the chest at (hx, hy) to its foot at (x, y): a short stout leg of bronze as an old bath has them, with a paw."""
    q = 0 if near else -1
    for r in range(hy, y - 1):
        m = hx + int(round((x - hx) * (r - hy + 1) / max(1, y - 1 - hy)))
        for k, t in ((-1, 5), (0, 4), (1, 2)): o(m + k, r, LEG[max(1, t + q)])
    for k, t in ((-2, 4), (-1, 6), (0, 5), (1, 4), (2, 2)): o(x + k, y - 1, LEG[max(1, t + q)])
    for k, t in ((-2, 2), (-1, 4), (0, 3), (1, 3), (2, 1)): o(x + k, y, LEG[max(1, t + q)])


# Where the foot of a pair is at each of the six steps, along the way it goes and off the ground: down and back, down and back, then lifted and brought forward. The other pair is three steps on.
RUN = ((4, 0), (0, 0), (-4, 0), (-3, 2), (0, 3), (3, 2))


def legged(way, step=None, lid=0, up=1.0):
    """The chest with legs from one side (0 toward us, 1 east, 2 away, 3 west): standing, or at one of the six steps of its run; `lid` how far it is open; `up` how far it has got up. 44 wide, 52 high, its foot at (22, 44)."""
    if (way, lid) not in _bodies: _bodies[way, lid] = C.chest(turn=AJAR[lid], way=way, size=SIDE if way % 2 else None, **KINDS["restless"])
    b = _bodies[way, lid]; low = max((r - b.oy for r in np.nonzero(b.on.any(1))[0]), default=0) if way % 2 else 0; from kit import Sheet; s = Sheet(44, 52, 22, 44); rises = int(round(UP * up)); bob = 0 if step is None else (0, 1, 0)[step % 3]
    def put(x, y, c):
        if 0 <= s.oy + y < 52 and 0 <= s.ox + x < 44: s.rgb[s.oy + y, s.ox + x] = np.asarray(c, int); s.on[s.oy + y, s.ox + x] = True
    fw = ((0, 1), (1, 0), (0, -1), (-1, 0))[way]; squash = (1.0, 0.62)[1 - way % 2]                                    # down the screen a stride is shorter, for it is seen from above
    hips = [(-7, -12), (7, -12), (-7, 0), (7, 0)] if way % 2 else [(-10, -6), (10, -6), (-10, 0), (10, 0)]
    def pair(i):
        (hx, hy), n = hips[i], None if step is None else RUN[(step + (0 if i in (0, 3) else 3)) % 6]; along, lift = n or (0, 0); return hx, hy - rises - bob - 1, hx + int(round(along * squash * fw[0])), hy + int(round(along * squash * fw[1])) - lift
    for i in (0, 1):
        if rises > 1: leg(put, *pair(i), False)
    for r, c in zip(*np.nonzero(b.on)): put(c - b.ox, r - b.oy - low - rises - bob, b.rgb[r, c])
    for i in (2, 3):
        if rises > 1: leg(put, *pair(i), True)
    return s


if __name__ == "__main__":
    from PIL import Image
    k, w, h_ = 6, 40, 36; names = list(KINDS); cols = [("shut", {}), ("a", dict(turn=C.TURNS[0])), ("b", dict(turn=C.TURNS[1])), ("c", dict(turn=C.TURNS[2])), ("open", dict(turn=1.0))]; o = np.zeros((len(names) * h_, (len(cols) + 1) * w, 3)); o[:] = (92, 84, 92)
    for r, n in enumerate(names):
        for c, (_, a) in enumerate(cols + [("small", dict(small=True))]):
            s = chest(n, night=c == 1, **a); y0, x0 = r * h_ + h_ - 5 - s.oy, c * w + w // 2 - s.ox
            for y, x in zip(*np.nonzero(s.on)):
                if 0 <= y + y0 < o.shape[0] and 0 <= x + x0 < o.shape[1]: o[y + y0, x + x0] = s.rgb[y, x]
    im = Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)); im.resize((im.width * k, im.height * k), 0).save(sys.argv[1])
