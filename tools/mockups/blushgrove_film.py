# The film of the Blushgrove, sixth round (the owner, 23 December 2026: "I also want the player to have to interact instead of things happening by themselves. Click E to pick up fire, click E to light alter (og click the thing itself?)", and: "The place should also be rewarding, so doing some of the quests should provide something useful"). An afternoon and an evening there; nothing happens but what the player does, with E for
# the thing they stand before, or a click on the thing itself. What the old man thinks of; his tea, picked tile by tile and brought to him; crumbs for the koi; into the spring; the bells and what they open; a flame from his fire, and with it the lanterns, the altar and, when the fox of light has shown the last one, the old cherry. Each gives something (gifts.py): his tea the hat, the koi a pearl, the bells' chest the robe, the fox the sandals, the old cherry one more heart. The sixth round: where the brook begins is a waterfall (waterfall.py), and a flame is carried in a raised hand (torch.py).
#
#   python3 -W ignore tools/mockups/blushgrove_film.py out-folder [film | scene name | shots when ... | stills]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from blushgrove import *  # noqa: E402,F403
import blushgrove as BG  # noqa: E402
import gifts as Q  # noqa: E402

LONG = (("way", 6.6), ("tea", 6.8), ("house", 14.0), ("koi", 10.0), ("source", 5.6), ("bath", 7.0), ("bells", 11.8), ("evening", 6.4), ("lanterns", 11.0), ("shrine", 14.4), ("wakes", 16.4), ("all", 7.0))
START = dict(zip((n for n, _ in LONG), np.cumsum([0.0] + [d for _, d in LONG[:-1]]).tolist())); END = float(sum(d for _, d in LONG)); at_ = lambda n, u: START[n] + u
SAY = {"way": (0.6, 6.0, "Blushgrove", "Press E, or click the thing itself"), "tea": (0.4, 6.2, "The tea garden", "Pick the young leaves. They grow back"), "house": (0.6, 9.4, "The old man's tea house", "Give him leaves, and he brews for you"), "koi": (0.6, 6.0, "The koi pond", "Throw them crumbs, and they come"),
       "source": (0.4, 5.0, "The brook", "It comes out of the dark, and falls into the light"), "bath": (0.4, 6.4, "The hot spring", "Step in, and your hearts fill up"), "bells": (0.4, 7.8, "The bells", "Click the tune, then open what comes up"), "evening": (0.5, 5.8, "Evening", "Take a flame from his fire"), "lanterns": (0.5, 10.2, "The lanterns", "Every one is yours to light"), "shrine": (0.5, 10.0, "The altar", "Light it, and somebody shows you the last lantern"), "wakes": (0.5, 14.0, "The old cherry", "Wake it, once every lantern burns")}
SAID = tuple((at_(n, a), at_(n, b), c, d) for n, (a, b, c, d) in SAY.items())
SMALL, MID, WIDE = (240, 135), (288, 162), (480, 270)


def going(points, start, pace=48.0):
    """A path of (when, where) at an even pace along places."""
    c = curve(points); d = np.r_[0, np.cumsum(np.hypot(*np.diff(c, axis=0).T))]; out = [(start + q / pace, (float(np.interp(q, d, c[:, 0])), float(np.interp(q, d, c[:, 1])))) for q in np.linspace(0, d[-1], max(1, int(np.ceil(d[-1] / 14))) + 1)]
    return out + [(500.0, out[-1][1])]


def stops(start, *legs):
    """A path with halts in it: legs of (places, pace, how long one stands at its end)."""
    out = []; t = start
    for (points, pace, rest) in legs: leg = going(points, t, pace)[:-1]; out += leg if not out else leg[1:]; t = leg[-1][0] + rest; out.append((t, leg[-1][1]))
    return out + [(500.0, out[-1][1])]


# ---- where one walks, and when one presses: seconds of the scene
PICKS = (1.75, 2.80, 3.85, 4.90); GIVE, DRINK = 5.35, 8.5; THROW, BATHE, OPEN, TAKE = 3.3, 2.1, 7.4, 2.3; LIT_, LAST, WAKE = 3.1, 9.4, 1.7
HAT, PEARL, ROBE, SHOES, WHOLE, HEART = 10.7, 5.7, 8.1, 10.5, 12.9, 3.0                      # when each gift is given; when the set is whole
LATER = 2.6                                                                                 # how much longer one stands under the old cherry than before it gave anything
TUNE = tuple((2.4 + 0.62 * k, b) for k, b in enumerate((0, 2, 4, 1, 3)))
UP = going([(640, 880), (628, 806), (660, 736), (680, 717)], 0.3)
PICK = stops(at_("tea", 0.1), ([(274, 566), (268, 594), (256, 611), (246, 612)], 44, PICKS[0] + 0.35 - 1.42), ([(246, 612), (230, 612)], 34, 0.58), ([(230, 612), (214, 612)], 34, 0.58), ([(214, 612), (198, 612)], 34, 9))
INTO = going([(272, 492), (272, 446), (273, 418), (291, 402), (300, 388), (299, 352), (292, 334), (270, 323)], at_("house", 0.3), 44)
OVER = going([(950, 650), (960, 620), (960, 526)], at_("koi", 0.2), 50)
BESIDE = going([(740, 125), (760, 127), (777, 134)], at_("source", 0.1), 30)
DOWN = going([(1010, 344), (1022, 318), (1014, 302)], at_("bath", 0.2), 34)
RUNG = going([(888, 690), (900, 724), (914, 748), (936, 750)], at_("bells", 0.2), 52)
OUT = going([(272, 398), (272, 470)], at_("evening", 3.4), 36)
LIGHTS = {7: (1.2, "E"), 6: (2.65, "E"), 5: (5.7, "click"), 1: (6.8, "click"), 3: (8.55, "E")}; POLE, HUNG = 4.55, 9.75
FLAME = stops(at_("lanterns", 0.1), ([(272, 452), (258, 474), (246, 483)], 60, 0.65), ([(246, 483), (276, 494), (304, 484)], 66, 0.50), ([(304, 484), (352, 496), (410, 488)], 74, 0.45), ([(410, 488), (452, 520), (506, 556), (556, 588), (590, 556), (588, 516)], 72, 0.45), ([(588, 516), (584, 480), (586, 442)], 72, 9))
OFFER = stops(at_("shrine", 0.2), ([(484, 290), (482, 240), (478, 206)], 34, 4.9), ([(478, 206), (502, 204), (529, 214)], 44, 9))
FOXWAY = ((at_("shrine", 4.9), (428.0, 232.0)), (at_("shrine", 8.4), (506.0, 229.0)))
COME = stops(at_("wakes", 0.1), ([(676, 470), (668, 446), (652, 438)], 40, 1.6 + LATER), ([(652, 438), (668, 444), (660, 452), (641, 459)], 44, 9))
BG.CALLS = ((at_("koi", THROW + 0.7), at_("koi", 7.0), 914, 524),)                       # the koi come for the crumbs, and only for them
CRUMBS = tuple((914 + 13 * (h(k, 1, 91) - 0.5) * 2, 524 + 9 * (h(k, 2, 91) - 0.5) * 2, 0.42 + 0.25 * h(k, 3, 91)) for k in range(12)); BG.PLOPS = tuple((at_("koi", THROW + 0.05 + d), x, y) for x, y, d in CRUMBS)


def pose(way, who=1):
    """The explorer standing, dressed as `who`: from the side, the back or the front, or looking west."""
    return kept(("pose", way, who), lambda: flipped(figure(LOOKS[who], "side", None, None)) if way == "west" else figure(LOOKS[who], way, None, None))


side, back, front, west = (pose(w) for w in ("side", "back", "front", "west"))


def leaping(v):
    """A koi out of the water, `v` from 0 to 1 of its leap: up, over, down."""
    k = ("up", "over", "down")[min(2, int(v * 3))]; c = dict(o="#e8622c", O="#ff9a50", w="#fff3e6", W="#d8c2bc", d="#a83c22", e="#2e1a2c"); rows = {"up": ("......OO.", ".....Oweo", "....OwwoW", "...OOwoW.", "d..OooW..", "dd.ooW...", ".ddoo....", ".dd......"), "over": ("....OOOO....", "..OOwwwOOO..", "ddOwwwwoooeo", ".dooWWWWoow.", "dd..WW..WW.."), "down": (".dd......", ".ddOO....", "dd.OOO...", "d..OwwO..", "...OOwwO.", "....oowwO", ".....ooeo", "......oo.")}[k]
    return kept(("leap", k), lambda: V.drawn(rows, c))


def bearer(t, path, who, still=None):
    """Whoever carries a flame along a path (torch.py): where they are and how they look; standing, they look the way they came, or `still`. The flame leans back from the way they go."""
    x, y = along(t, *path); (x1, y1), (x0, y0) = along(t + 0.05, *path), along(t - 0.05, *path); dx, dy = x1 - x, y1 - y; k = int(t * 10) % 8; goes = abs(dx) + abs(dy) > 0.3
    if goes: step = int(sum(np.hypot(b[1][0] - a[1][0], b[1][1] - a[1][1]) * max(0, min(1, (t - a[0]) / (b[0] - a[0]))) for a, b in zip(path, path[1:]) if t > a[0]) / 7) % 4
    else:
        step, ago = None, 0.05
        while ago < 60 and abs(x0 - x) + abs(y0 - y) < 0.3 and t - ago > path[0][0]: x0, y0 = along(t - ago, *path); ago += 0.1
        dx, dy = x - x0, y - y0
    way = "side" if abs(dx) > abs(dy) * 0.8 else "back" if dy <= 0 else "front"
    if not goes and still: way = still
    lean = (-2.4 if way == "side" else 0.0) if goes else 0.0; west_ = way == "side" and dx < 0; return x, y, kept(("bears", who, way, step, k, lean, west_), lambda: TO.turned(TO.bearing(who, way, step, k, lean)) if west_ else TO.bearing(who, way, step, k, lean))


def sitting(f):
    """Somebody sitting on a cushion: legs folded under."""
    o = Sheet(f.on.shape[1], f.on.shape[0], f.ox, f.oy - 4); o.on[:], o.rgb[:] = f.on, f.rgb; o.on[f.oy - 4:] = False; return o


def little(what):
    """Small things that are carried or thrown: a leaf, a crumb, a cup of tea."""
    if what == "cup": v = R.Vox(12, 10, 10); R.cup(v, 0, -3, 0, R.CREAM, r=2.8); return v.sheet()
    return V.drawn(*{"leaf": (["gG", ".g"], dict(g="#7cb048", G="#c8e474")), "leaf2": (["G.", "gG"], dict(g="#7cb048", G="#c8e474")), "crumb": (["a"], dict(a="#f3d9a2"))}[what])


# ------------------------------------------------------------------------------------------------------------ what one can use

def over(s): return int(np.nonzero(s.on.any(1))[0][0]) - s.oy - 3                         # where the key goes: just above the top of a thing


def thing(p, name):
    """What is about to be used: its picture, where it stands, and where the key is shown over it."""
    kind, _, k = name.partition(" "); k = int(k) if k else 0
    if kind == "lantern": x, y = POSTS[k]; s = p.lantern(k, 0); return dict(s=s, x=x, y=y, line=y, at=(x, y + over(s)))
    if kind == "tea": x, y, n = TEA[2]; s = G.tea_row(n, 0, -k); i = np.arange(s.on.shape[1]) - s.ox; e = n * 8 - 16 * k; return dict(s=s, x=x, y=y, line=y, at=(x + e - 8, y - 24), only=np.broadcast_to((i < e) & (i >= e - 16), s.on.shape))
    if kind == "man": return dict(s=T.old_man("cane", 0.0), x=706, y=720, line=720, at=(706, 684)) if k else dict(s=T.old_man("stand", 0.0), x=HX + 160, y=HY + 45, line=HY + 45, at=(HX + 160, HY + 19))
    if kind == "cup": return dict(s=little("cup"), x=HX + 176, y=HY + 57, line=HY + 72.4, at=(HX + 176, HY + 46))
    if kind == "crumbs": s = G.crock(); return dict(s=s, x=950, y=520, line=521, at=(950, 520 + over(s)))
    if kind == "spring": return dict(s=None, x=SOAK[0], y=SOAK[1], line=SOAK[1], at=(SOAK[0], SOAK[1] - 8))
    if kind == "bell": s = G.bell(k); x, y = RING[k]; return dict(s=s, x=x - 4, y=y, line=y, at=(x + 4, y - 44))
    if kind == "chest": s = G.chest(0.0); return dict(s=s, x=BELLS[0], y=BELLS[1] + 7, line=BELLS[1] + 6, at=(BELLS[0], BELLS[1] - 27))
    if kind == "hearth": s = R.hearth(0.0); return dict(s=s, x=HX + 176, y=HY + 138, line=HY + 138, at=(HX + 176, HY + 84))
    if kind == "pole": s = pole(); x, y = POLES[k]; return dict(s=s, x=x, y=y, line=y, at=(x, y + over(s)))
    if kind == "paper": a, b, long, c = p.hung[k]; return dict(s=p.paper(c, 0.0), x=a, y=b + long, line=TREE[1] + 1.1, at=(a, b + long - 4))
    if kind == "altar": s = G.altar(); return dict(s=s, x=ALTAR[0], y=ALTAR[1], line=ALTAR[1] + 0.1, at=(ALTAR[0], ALTAR[1] - 24))
    if kind == "tree": return dict(s=p.old, x=TREE[0], y=TREE[1], line=TREE[1], at=(TREE[0] + 4, TREE[1] - 46), only=p.old.trunk, whole=True)


def acts(p, u, listed, before=0.75):
    """What of `listed`, (when, what, "E" or "click"), is about to be used now: the light round it, the key, the pointer that goes from one to the next."""
    p.uses, p.points = [], None; clicks = []
    for (T_, name, how) in listed:
        q = thing(p, name); a = float(np.clip((u - T_ + before) / 0.20, 0, 1) * np.clip((T_ + (0.08 if name[:4] == "bell" else 0.40) - u) / (0.05 if name[:4] == "bell" else 0.25), 0, 1)); q.update(name=name, a=a if q["s"] is not None else 0.0, down=T_ <= u < T_ + 0.16, how=how)      # a bell swings away from its rim of light
        if q["s"] is None and a > 0: q.update(s=Sheet(1, 1, 0, 0), a=a)
        if a > 0: p.uses.append(q)
        if how == "click": s = q["s"]; ys, xs = np.nonzero(s.on); clicks.append((T_, (q["x"] + float(xs.mean()) - s.ox + 1, q["y"] + float(ys.min() + 0.45 * (ys.max() - ys.min())) - s.oy)))
    if clicks and clicks[0][0] - 0.75 < u < clicks[-1][0] + 0.55:
        keys = [(clicks[0][0] - 0.75, (clicks[0][1][0] + 34, clicks[0][1][1] + 30))]
        for (T_, q) in clicks: keys += [(T_ - 0.12, q), (T_ + 0.14, q)]
        x, y = key(u, *keys); p.points = (x, y, any(T_ <= u < T_ + 0.14 for T_, _ in clicks))


def whirl(things, v, x, y):
    """Petals that rise round whoever has the whole set on, `v` seconds after the last piece: two strands, wound about them, that open as they go up."""
    if not 0 < v < 1.7: return
    for k in range(44):
        q = (v - 0.014 * k) / 1.0
        if not 0 < q < 1: continue
        a = 3.1416 * (k % 2) + 6.2832 * (0.050 * k + 1.15 * q); r = 10 + 7 * np.sin(np.pi * q) + 4 * (h(k, 3, 72) - 0.5); c, n = 1 + k % 3, k % 4; s = kept(("petal", c, n), lambda c=c, n=n: flake(c, n)); b = y + 5.0 * np.sin(a); things.append((b + 0.3, s, x + r * np.cos(a), b - 34 * q + 5 * (h(k, 4, 72) - 0.5), s, False, float(min(1, (1 - q) / 0.3)), 0.75))


def trail(things, t, path):
    """Petals in the steps of whoever wears the set: one springs up at each few pixels of the way, and drifts off."""
    for k in range(1, 40):
        q = t - 0.07 * (k - 1) - (t % 0.07); age = t - q; (a, b), (c, d) = along(q, *path), along(q - 0.07, *path)
        if age > 1.5 or np.hypot(a - c, b - d) < 0.8 or q < path[0][0]: continue
        n = int(round(q / 0.07)); s = kept(("petal", n % 3, n % 4), lambda n=n: flake(n % 3, n % 4)); u = age / 1.5; things.append((b + 0.4 + 0.02 * (n % 3), s, a + 9 * (h(n, 1, 71) - 0.5) + 5 * np.sin(age * 2.4 + n) * u, b - 1 - 13 * np.sin(np.pi * min(1, u * 1.15) / 2) * (0.5 + h(n, 2, 71)) + 6 * u * u, s, False, float(min(1, (1 - u) / 0.3)), 0.6))


RESTS = at_rest(who=Q.DRESSED[3])
LAST_ = {}


def shot(p, t):
    """The film at a moment; each scene gives a picture of whole pixels, brought to one size."""
    n = [q for q, _ in LONG if START[q] <= t + 1e-6][-1]; u = t - START[n]; long = dict(LONG)[n]; size = WIDE; extra = None; on = lambda q, s=0.4: float(np.clip((u - q) / s, 0, 1)); T0 = START[n]
    p.force, p.wakes, p.picked, p.ringing, p.found, p.lid, p.who_, p.fox_at, p.uses, p.points, p.sparks, p.prints, p.from_east = {}, 0.0, {}, {}, 0.0, 0.0, {}, None, (), None, (), (), ()
    at = lambda w, x, y: (int(np.clip(x - w[0] / 2, 0, p.W - w[0])), int(np.clip(y - w[1] / 2, 0, p.H - w[1])))
    if n == "way":
        p.walk = UP; x, y, f = walker(t, UP); f = side if t > UP[-2][0] + 0.1 else f; T_ = 4.75; p.who_ = dict(keeper=None, says=[("leaf", 706, 690)] if u > T_ + 0.12 else []); acts(p, u, [(T_, "man 1", "E")])
        def extra(things): j = int(t * 6) % 60; things.append((720, kept(("cane", j), lambda: T.old_man("cane", j / 6.0)), 706, 720, None, True))
        im = p.frame(t, at(size, 664, key(u, (0.4, 770.0), (4.6, 672.0))), (x, y, f), 0.0, extra=extra)
    if n == "tea":
        size = SMALL; p.walk = PICK; x, y, f = walker(t, PICK); f = f if any(abs(p_ - q_) > 0.3 for p_, q_ in zip(along(t, *PICK), along(t + 0.05, *PICK))) else back; done = sum(u >= q for q in PICKS); p.picked = {2: -done}; acts(p, u, [(q, "tea %d" % k, "E") for k, q in enumerate(PICKS)], 0.5)
        def extra(things):
            for k, q in enumerate(PICKS):
                for j in range(7):
                    v_ = (u - q - 0.03 * j) / 0.42
                    if 0 < v_ < 1: s = kept(("little", j % 2), lambda: little(("leaf", "leaf2")[j % 2])); a, b = TEA[2][0] + TEA[2][2] * 8 - 16 * k - 15 + 2.2 * j, 600 - 18 + 4 * (h(j, k, 7) - 0.5); things.append((900, s, a + (x - a) * v_, b + (y - 11 - b) * v_ - 13 * np.sin(np.pi * v_), s, False, 1.0, 0.95))
        p.who_ = dict(says=[("leaf", x, y - 25)] if u > PICKS[-1] + 0.6 else []); im = p.frame(t, at(size, 216, 590), (x, y, f), 0.0, *size, extra=extra)
    if n == "house":
        size = MID; p.walk = INTO; who = Q.dressed(u - HAT, 0); x, y, f = walker(t, INTO, who=who); there = t > INTO[-2][0]; f = pose("back", who) if there else f; f = kept("cheer 0", lambda: Q.cheer(1)) if 0.4 < u - HAT < Q.HOLD + 0.12 else pose("front", who) if u > HAT + 1 else f; d = np.hypot(x - DOOR[0], (y - DOOR[1] + 2)); acts(p, u, [(GIVE, "man", "E"), (DRINK, "cup", "E"), (HAT, "man", "E")])
        p.who_ = dict(cloth=float(np.clip(1.7 - d / 18, 0, 1)), keeper="pour" if GIVE + 0.55 < u < 7.5 else "stand", says=[("leaf", HX + 160, HY + 20)] if 2.6 < u < GIVE - 0.8 else [("heart", x, y - 25)] if DRINK + 0.45 < u < DRINK + 1.05 else [("hat", HX + 160, HY + 20)] if DRINK + 1.05 < u < HAT - 0.68 else [])
        def extra(things):
            if u < HAT + 0.02: things.append((HY + 72.5, kept("hat", lambda: Q.W.item("Blossom hat")), HX + 187, HY + 65, None, False))
            Q.gift(things, t, u - HAT, "Blossom hat", (HX + 187, HY + 65), x, y)
            for j in range(7):
                v_ = (u - GIVE - 0.04 * j) / 0.5
                if 0 < v_ < 1: s = kept(("little", j % 2), lambda: little(("leaf", "leaf2")[j % 2])); things.append((900, s, x + (HX + 161 - x) * v_ + 2 * j - 7, y - 12 + (HY + 30 - y + 12) * v_ - 12 * np.sin(np.pi * v_), s, False, 1.0, 0.95))
            if u > 7.3: v_ = float(ease((u - DRINK) / 0.35)); s = kept("cup", lambda: little("cup")); (things.append((HY + 72.4 if v_ <= 0 else y + 1.5, s, HX + 176 + (x + 5 - HX - 176) * v_, HY + 57 + (y - 9 - HY - 57) * v_, None, False)) if u < HAT + 0.3 else None)
        im = p.frame(t, at(size, key(u, (0.0, 272.0), (4.5, 264.0)), key(u, (0.6, 424.0), (4.6, 306.0))), (x, y, f), 0.0, *size, extra=extra)
    if n == "koi":
        p.walk = OVER; who = Q.DRESSED[1]; x, y, f = walker(t, OVER, who=who); f = pose("west", who) if t > OVER[-2][0] else f; f = kept("cheer 1", lambda: Q.cheer(who)) if 0.4 < u - PEARL < Q.HOLD + 0.12 else f; near = u > 2.55; size = MID if near else size; acts(p, u, [(THROW, "crumbs", "E")])
        def extra(things):
            s = G.crock(); things.append((521, s, 950, 520, None, False)); v_ = (u - PEARL + 0.42) / 0.84
            if 0 < v_ < 1: things.append((900, leaping(v_), 926 - 13 * v_, 524 - 19 * np.sin(np.pi * v_), None, False))
            Q.gift(things, t, u - PEARL, "Koi pearl", (918, 512), x, y)
            for (a, b, d) in CRUMBS:
                v_ = (u - THROW - 0.05) / d; s = kept("crumb", lambda: little("crumb"))
                if 0 < v_ < 1: things.append((900, s, x - 5 + (a - x + 5) * v_, y - 14 + (b - y + 14) * v_ - 13 * np.sin(np.pi * v_), None, False))
                elif 1 <= v_ and u < THROW + 1.7: things.append((b - 40, s, a, b, None, False))
        im = p.frame(t, at(size, 924 if near else 960, 522 if near else 534), (x, y, f), 0.05, *size, extra=extra)
    if n == "source":
        size = SMALL; p.walk = BESIDE; who = Q.DRESSED[1]; x, y, f = walker(t, BESIDE, who=who); f = pose("side", who) if t > BESIDE[-2][0] else f; im = p.frame(t, at(size, 816, 106), (x, y, f), 0.05, *size)
    if n == "bath":
        size = MID; p.walk = DOWN; who_ = Q.DRESSED[1]; x, y, f = walker(t, DOWN, who=who_); f = pose("back", who_) if t > DOWN[-2][0] else f; acts(p, u, [(BATHE, "spring", "E")]); v_ = (u - BATHE - 0.08) / 0.55; who = (x, y, f); soaks = None
        if 0 < v_ < 1: x1, y1 = x + (SOAK[0] - x) * v_, y + (SOAK[1] - y) * v_; who = (x1, y1, None); hop = pose("back", who_)
        elif v_ >= 1: who = (640, 700, None); soaks = (BATH, SOAK[0], SOAK[1] + (2 if v_ < 1.35 else 0)); p.walk = [(0, (640, 560))]
        p.sparks = [(SOAK[0], SOAK[1] - 2, T0 + BATHE + 0.62, (232, 250, 246)), (SOAK[0] + 2, SOAK[1] - 1, T0 + BATHE + 0.70, (232, 250, 246))]
        def extra(things):
            if 0 < v_ < 1: things.append((y1 + 1, hop, x1, y1 - 13 * np.sin(np.pi * v_), None, False))
        im = p.frame(t, at(size, 1026, key(u, (0, 276.0), (BATHE + 0.4, 262.0), (long, 246.0))), who, float(key(u, (0, 0.06), (long, 0.34))), *size, soaks=soaks, extra=extra)
    if n == "bells":
        size = SMALL; p.walk = RUNG; who = Q.dressed(u - ROBE, 1); x, y, f = walker(t, RUNG, who=who); f = pose("back", who) if t > RUNG[-2][0] else f; f = kept("cheer 2", lambda: Q.cheer(Q.DRESSED[1])) if 0.4 < u - ROBE < Q.HOLD + 0.12 else pose("front", who) if u > ROBE + 1 else f; p.found = float(np.clip((u - TUNE[-1][0] - 0.75) / 0.9, 0, 1)); p.lid = float(ease((u - OPEN - 0.05) / 0.45)); acts(p, u, [(q, "bell %d" % b_, "click") for q, b_ in TUNE] + [(OPEN, "chest", "E")])
        for q, b_ in TUNE:
            if u > q: p.ringing[b_] = float(np.exp(-1.5 * (u - q)))
        p.sparks = [(BELLS[0] + 4 * j, BELLS[1] - 6, T0 + OPEN + 0.15 + 0.16 * j, (255, 224, 140)) for j in (-1, 0, 1)]; p.force = {("post", 13): 1.0, ("post", 14): 1.0}; im = p.frame(t, at(size, BELLS[0], BELLS[1] - 17), (x, y, f), 0.60, *size, extra=lambda things: Q.gift(things, t, u - ROBE, "Blossom robe", (BELLS[0], BELLS[1] - 1), x, y))
    if n == "evening":
        size = MID; up = u > TAKE + 0.35; p.walk = OUT if up else [(0, (272, 393))]; who = Q.DRESSED[2]; x, y, f = bearer(t, OUT, who, "back") if up else (*along(t, *OUT), sitting(pose("back", who))); y = y if up else 393; dark(p); d = np.hypot(x - DOOR[0], (y - DOOR[1] + 2)); acts(p, u, [(TAKE, "hearth", "E")])
        p.sparks = [(HX + 176, HY + 112, T0 + TAKE + 0.05, (255, 190, 90)), (x + 8, y - 14, T0 + TAKE + 0.38, (255, 200, 110))]; p.who_ = dict(keeper="sit", torch=0.6 * float(up), cloth=float(np.clip(1.7 - d / 18, 0, 1)) if up else 0.0); im = p.frame(t, at(size, 268, key(u, (0, 336.0), (TAKE + 0.6, 340.0), (5.6, 402.0))), (x, y, f), 0.86, *size)
    if n == "lanterns":
        p.walk = FLAME; x, y, f = bearer(t, FLAME, Q.DRESSED[2]); dark(p); acts(p, u, sorted([(q, "lantern %d" % j, how) for j, (q, how) in LIGHTS.items()] + [(POLE, "pole 0", "E"), (HUNG, "paper 1", "E")]))
        for j, (q, how) in LIGHTS.items(): p.force[("post", j)] = on(q + 0.04, 0.22)
        p.force[("string", 3)], p.force[("string", 4)], p.from_east = on(POLE + 0.05, 1.1), on(POLE + 0.05, 1.3), (3,); p.force[("hung", 0)] = on(HUNG + 0.05, 0.7); p.sparks = [(*POSTS[j], T0 + q + 0.05, (255, 206, 120)) for j, (q, _) in LIGHTS.items()]; p.sparks = [(a, b - 26, c, d) for a, b, c, d in p.sparks] + [(POLES[0][0], POLES[0][1] - 46, T0 + POLE + 0.05, (255, 206, 120))]
        p.who_ = dict(torch=1.0, keeper="sit"); cx = key(u, (0.4, 300.0), (3.6, 400.0), (8.0, 640.0)); cy = key(u, (0.4, 480.0), (3.6, 510.0), (6.6, 556.0), (8.6, 474.0)); im = p.frame(t, at(size, cx, cy), (x, y, f), float(key(u, (0, 0.86), (5.0, 1.0))))
    if n == "shrine":
        size = MID; p.walk = OFFER; who = Q.dressed(u - SHOES, 2); x, y, f = walker(t, OFFER, who=who); still_ = np.hypot(*(np.subtract(along(t + 0.05, *OFFER), along(t, *OFFER)))) < 0.3; f = bearer(t, OFFER, Q.DRESSED[2], "back")[2] if u < SHOES + 0.4 else kept("cheer 3", lambda: Q.cheer(Q.DRESSED[2])) if u < SHOES + Q.HOLD + 0.12 else pose("front", who); acts(p, u, [(LIT_, "altar", "E"), (LAST, "lantern 17", "E")])
        p.force = {("post", j): 1.0 for j in range(len(POSTS))}; p.force.update({("post", 17): on(LAST + 0.04, 0.22), ("altar", 0): on(LIT_ + 0.05, 0.3), ("glass", 0): 1.0, ("lamp", 0): 1.0}); p.sparks = [(ALTAR[0], ALTAR[1] - 22, T0 + LIT_ + 0.05, (255, 206, 120)), (POSTS[17][0], POSTS[17][1] - 26, T0 + LAST + 0.05, (255, 206, 120))]
        (Ta, A_), (Tb, B_) = FOXWAY; fx, fy = along(t, *FOXWAY); goes = Ta < t < Tb; form = float(ease((u - LIT_ - 0.55) / 1.0)); n_ = int(np.hypot(B_[0] - A_[0], B_[1] - A_[1]) / 9); p.prints = [(A_[0] + (B_[0] - A_[0]) * (k + 0.5) / n_ - 3, A_[1] + (B_[1] - A_[1]) * (k + 0.5) / n_ - (0 if k % 2 else 3), Ta + (Tb - Ta) * (k + 0.5) / n_) for k in range(n_)]
        def extra(things):
            if form <= 0: return
            Q.gift(things, t, u - SHOES, "Blossom sandals", (fx + 6, fy - 12), x, y); whirl(things, u - WHOLE, x, y)
            wag = round(2 * np.sin(t * 1.6)) / 2.0; shut = 0.92 < (t * 0.31) % 1
            s = kept(("fox walk", int(t * 12) % 8), lambda: FX.fox("light", 0.06, "walk", (int(t * 12) % 8) / 8.0)) if goes else kept(("fox sits", wag, shut), lambda: FX.fox("light", 0.35, "sit", wag=wag, shut=shut)); things.append((fy + 1, s, fx, fy, s, False, 0.94 * form, 0.86)); p.fox_at = (fx, fy, form)
        im = p.frame(t, at(size, key(u, (0, 486.0), (5.0, 482.0), (8.4, 500.0)), key(u, (0, 236.0), (2.8, 188.0))), (x, y, f), 1.0, *size, extra=extra)
    if n == "all":                                                                                               # and back, until the whole of it is seen, every light lit: the place six times a second, the camera at every frame
        b = np.floor((t + 1e-4) * 6) / 6
        if LAST_.get("t") != b: p.wakes = 1.0; p.who_ = dict(party=True, keeper=None, guest=False, cat="table"); LAST_["im"] = cv2.resize(np.clip(p.frame(b, (0, 0), (640, 700, None), 1.0, p.W, p.H, sits=RESTS), 0, 255).astype(np.uint8), None, fx=3, fy=3, interpolation=cv2.INTER_NEAREST); LAST_["t"] = b
        k = float(ease(u / 5.4)); w = 480 * (1280 / 480) ** k; high = w * 9 / 16; cx, cy = 640.0, 388 + 52 * k; x0, y0 = int(round(3 * np.clip(cx - w / 2, 0, p.W - w))), int(round(3 * np.clip(cy - high / 2, 0, p.H - high))); im = LAST_["im"][y0:y0 + int(round(3 * high)), x0:x0 + int(round(3 * w))]; f = min(1.0, (long - u) / 0.7); return np.clip(cv2.resize(im, (1440, 810), interpolation=cv2.INTER_AREA).astype(F) * max(0.0, f), 0, 255).astype(np.uint8)
    if n == "wakes":
        p.walk = COME; who = Q.DRESSED[3]; x, y, f = walker(t, COME, who=who); standing_ = u < WAKE + 1.2 + LATER and np.hypot(*(np.subtract(along(t + 0.05, *COME), along(t, *COME)))) < 0.3; f = pose("back", who) if standing_ else f; f = kept("cheer 4", lambda: Q.cheer(who)) if standing_ and 0.4 < u - HEART < Q.HOLD + 0.12 else f; sat = t > COME[-2][0] - 8.9; acts(p, u, [(WAKE, "tree", "E")]); p.wakes = float(ease((u - WAKE - 0.05) / 3.0)); a, b = TABLE; p.force = {("altar", 0): 1.0}
        w_ = u - LATER; way_ = [(at_(n, 5.4 + LATER), (a + 84, b + 44)), (at_(n, 7.6 + LATER), (a + 3, b + 12)), (500, (a + 3, b + 12))]; c = along(t, *way_); s = C.flip(C.cat("walk", int(t * 6))) if w_ < 7.6 else C.flip(C.cat("sit")) if w_ < 9.2 else C.cat("sleep", int(t * 0.9) % 2); p.who_ = dict(party=True, keeper=None, guest=False, cat=None)
        def extra(things):
            if w_ > 5.4: things.append((c[1] + 4, s, c[0], c[1] - (3 if w_ > 7.6 else 0), None, w_ < 7.6))
            Q.gift(things, t, u - HEART, "Heart of the old cherry", (x + 10, y - 74), x, y); trail(things, t, COME)
        size = MID if u < WAKE + 0.35 or HEART - 0.4 < u < 9.4 + LATER else WIDE; im = p.frame(t, at(size, a, (430 if u < 4 + LATER else 472) if size == MID else key(u, (WAKE, 404.0), (5.2 + LATER, 398.0), (9.4 + LATER, 402.0), (long - 0.2, 388.0))), (x, y, f if not sat else None) if not sat else (640, 700, None), 1.0, *size, sits=(RESTS if w_ > 9.4 or (t * 0.7) % 1 < 0.08 else pose("front", who)) if sat else None, extra=extra)
    k = min(1.0, u / 0.35, (long - u) / 0.30 if n != "wakes" else 1.0); return told(cv2.resize(np.clip(im * max(0.0, float(k)), 0, 255).astype(np.uint8), (1440, 810), interpolation=cv2.INTER_NEAREST), n, u, long)


def told(im, n, u, long):
    """What the window itself says over a scene: hearts while something fills them, and the card of what was given."""
    on = lambda a, b: float(np.clip(min((u - a) / 0.25, (b - u) / 0.25), 0, 1)); steps = lambda T_, a, b, each=0.42: a + float(np.clip((u - T_) / each, 0, b - a))
    if n == "house" and on(DRINK - 0.3, DRINK + 2.0) > 0: Q.hearts(im, steps(DRINK + 0.35, 5, 8), a=on(DRINK - 0.3, DRINK + 2.0))
    if n == "bath" and on(BATHE - 0.5, long - 0.2) > 0: Q.hearts(im, steps(BATHE + 0.9, 6, 10, 0.75), a=on(BATHE - 0.5, long - 0.2))
    if n == "wakes" and on(HEART - 0.2, HEART + 5.0) > 0: new = u > HEART + Q.HOLD + 0.1; Q.hearts(im, 11 if new else 10, 11 if new else 10, pop=float(np.clip(1 - (u - HEART - Q.HOLD - 0.1) / 0.35, 0, 1)) if new else 0.0, a=on(HEART - 0.2, HEART + 5.0))
    for where, T_, name in (("house", HAT, "Blossom hat"), ("koi", PEARL, "Koi pearl"), ("bells", ROBE, "Blossom robe"), ("shrine", SHOES, "Blossom sandals"), ("wakes", HEART, "Heart of the old cherry")):
        if n == where: im = Q.card(im, u - T_ - 0.55, name, last=min(3.4, long - T_ - 0.6) if name != "Blossom sandals" else WHOLE - T_ - 0.45)
    return Q.card(im, u - WHOLE - 0.05, "The Blossom set", last=long - WHOLE - 0.1) if n == "shrine" else im


def dark(p):
    """An evening on which nobody has lit anything yet out of doors."""
    p.force = {("post", j): 0.0 for j in range(len(POSTS))}; p.force.update({("string", j): 0.0 for j in range(9)}); p.force.update({("hung", 0): 0.0, ("boats", 0): 0.0, ("glass", 0): 1.0, ("lamp", 0): 1.0})


if __name__ == "__main__":
    out = sys.argv[1]; p = Blushgrove(); what = sys.argv[2] if len(sys.argv) > 2 else "film"
    if what == "stills":                                                                                        # the pictures: the house by day and of an evening, the old cherry, the pond, the spring, and the whole of it by day and by night
        def still(name, scale, *a, **k): Image.fromarray(np.clip(p.frame(*a, **k), 0, 255).astype(np.uint8)).resize([int(q) * scale for q in (k.get("w", 480), k.get("high", 270))], 0).save(os.path.join(out, "blushgrove-%s.png" % name))
        p.who_ = dict(keeper="pour"); still("tea-house-day", 4, 12.0, (64, 196), (270, 325, back), 0.0); p.who_ = dict(keeper="sit"); still("tea-house-evening", 4, 12.0, (64, 196), (272, 393, sitting(back)), 0.92); p.who_ = {}
        still("old-cherry-day", 4, 8.0, (400, 266), (640, 700, None), 0.0, sits=FRONT); still("pond-day", 4, at_("koi", 6.4), (724, 388), (960, 526, west), 0.05); p.force = {("boats", 0): 1.0}; still("spring-dusk", 4, 33.0, (790, 134), (640, 700, None), 0.55, soaks=BATH); p.force = {}
        for name, n, u in (("altar-night", "shrine", 6.6), ("press-e", "tea", 2.7), ("bells-dusk", "bells", 8.35)): Image.fromarray(shot(p, at_(n, u))).save(os.path.join(out, "blushgrove-%s.png" % name))
        shot(p, at_("way", 0.0)); p.force = {}; p.uses, p.points = (), None
        j = T.old_man("cane", 5.0); p.who_ = dict(keeper=None); still("whole-day", 2, 8.0, (0, 0), (680, 717, side), 0.0, w=p.W, high=p.H, extra=lambda q: q.append((720, j, 706, 720, None, True))); p.wakes = 1.0; p.who_ = dict(party=True, keeper=None, guest=False, cat="table"); still("whole-night", 2, 80.0, (0, 0), (640, 700, None), 1.0, w=p.W, high=p.H, sits=REST)
    if what == "scene":                                                                                         # one scene again, from its first frame to its last: put into the film by frame numbers
        n = sys.argv[3]; a, b = int(np.ceil(START[n] * 24 - 1e-6)), int(np.ceil((START[n] + dict(LONG)[n]) * 24 - 1e-6)); film(lambda t: shot(p, t), (b - a) / 24.0 + 1e-6, os.path.join(out, "scene-%s.mp4" % n), scale=1, said=SAID, first=a / 24.0); print(n, a, b)
    if what == "film": film(lambda t: shot(p, t), END, os.path.join(out, "blushgrove.mp4"), scale=1, said=SAID)
    if what == "shots":
        for q in sys.argv[3:]: t = at_(q.split(":")[0], float(q.split(":")[1])) if ":" in q else float(q); Image.fromarray(shot(p, t)).save(os.path.join(out, "blush-at-%s.png" % q.replace(":", "-")))
