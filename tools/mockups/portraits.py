# The faces one talks to: head and shoulders of everybody at the Sleepy Mole, from the very shapes their small figures are made of (everybody.py, cast.py), seen nearer and more from the front, and only the eyes, the brows and the mouth drawn by hand on them (24 December 2026).
#
#   python3 -W ignore tools/mockups/portraits.py out.png [names]

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import cast as C  # noqa: E402
import everybody as E  # noqa: E402
from block import F  # noqa: E402
from kit import Sheet, hexc  # noqa: E402
from solid import seen  # noqa: E402

S = 2.75; WIDE, TALL = 64, 60; TIP = np.deg2rad(25.0)                             # how much larger; the picture; how far the model is tipped back, so that one looks it in the face
TALLER = 1.20                                                                    # a head is drawn low for a look from above; here it has its height


def place(m, x, y, z, turn=0.0):
    """A place before the picture as one of the person's own: tipped back about the head's middle, turned a little."""
    L = m.look; x, y, z = x / S, y / S, z / S; c, s = np.cos(TIP), np.sin(TIP); v, w = y * c + z * s, -y * s + z * c; a, b = np.cos(turn), np.sin(turn); r, u = x * a - v * b, x * b + v * a; w = np.where(w > -4.0, w / TALLER, -4.0 / TALLER + (w + 4.0) / 1.06); return r, u + L.u, w + L.z


def features(o, m, eyes, mouth, turn, at):
    """What the face does. `at(r, front)` the picture's place of a place on the face: across, and how far down it from the head's middle, both in the small figure's pixels."""
    who = m.who; f = who.get("face", {}); s = who["skin"]; dark = hexc("#2e1c26"); mix = E.mixed; hairy = who.get("hair", E.BROWN); lips = mix(s[1], hexc("#a83a44"), 0.45); inside = hexc("#5c1a2a"); blush = mix(s[3], hexc("#f07a68"), 0.34); K = o.kind; bare = m.bare
    def put(x, y, c, free=False):
        x, y = int(x), int(y)
        if 0 <= y < o.on.shape[0] and 0 <= x < o.on.shape[1] and o.on[y, x] and (free or K[y, x] in bare): o.rgb[y, x] = c
    def rows(x, y, R_, pal, flip=False, free=False):
        for j, r in enumerate(R_):
            for i, c in enumerate(r[::-1] if flip else r):
                if c != ".": put(x + i, y + j, pal[c], free)
    if who.get("glows"):
        for sd in (-1, 1): x, y = at(sd * 2.6, 1.2); rows(x - 3, y - 1, (".aab.", "abbba", ".baa.") if eyes != "shut" else ("....." , "aaaaa"), dict(a=hexc("#7fc4f0"), b=hexc("#eefaff")), sd > 0, True)
        return
    apart = 2.75 + 0.35 * f.get("apart", 0)
    if not f.get("noblush"):
        for sd in (-1, 1):
            x, y = at(sd * 4.9, 3.4)
            for j, half in ((-1, 2), (0, 3), (1, 2)): [put(x + i, y + j, blush) for i in range(-half, half)]
    iris = hexc(f.get("iris", "#4a3040")); pal = dict(d=dark, i=mix(dark, iris, 0.8), w=hexc("#fffdf6"), l=mix(s[1], dark, 0.35), W=mix(s[5], hexc("#fffdf6"), 0.6))
    for sd in (-1, 1):
        x, y = at(sd * apart, 1.4)
        if f.get("patch") == sd:
            for j, (a, b) in enumerate(((-4, 4), (-4, 4), (-4, 4), (-4, 4), (-3, 3), (-2, 2), (-1, 1))): [put(x + i, y - 3 + j, dark, True) for i in range(a, b)]
            [put(x + sd * (4 + k), y - 3 - k // 2, dark, True) for k in range(9)]; [put(x - sd * (4 + k), y - 3 - (k * 2) // 3, dark, True) for k in range(12)]; continue
        if eyes == "shut": rows(x - 3, y, ("l....l", ".llll."), pal)
        elif eyes == "glad": rows(x - 3, y - 1, (".dddd.", "d....d", "d....d"), pal)
        else:
            wide = eyes == "wide"; rows(x - 2, y - 3 - wide, (".dd.", "dwwd", "dwid", "diid", "diid", ".dd.") if not wide else (".dd.", "dwwd", "dwwd", "dwid", "diid", "diid", ".dd."), pal)
            if f.get("lash", who["name"] in LASHES): put(x + (2 if sd > 0 else -3), y - 3, dark); put(x + (3 if sd > 0 else -4), y - 4, dark)
        if f.get("brow") is not False:
            b = mix(hairy[1], s[1], 0.15) if f.get("brow") is None else f["brow"]; heavy = who["name"] in HEAVY; up = 7 + (2 if eyes in ("wide",) else 1 if eyes == "glad" else 0); slope = 1 if f.get("stern") else 0
            for i in range(-4, 4): t = i if sd > 0 else -1 - i; yy = y - up + (0 if t < 2 else 1) - (slope * (1 if t > 0 else -1)); put(x + i, yy, b); (put(x + i, yy + 1, b) if heavy or -3 < i < 3 else None); (put(x + i, yy - 1, b) if heavy and -3 <= i <= 2 else None)
    if f.get("glasses") is not None:
        g = f["glasses"]; hi = mix(g, hexc("#fff6e0"), 0.5)
        for sd in (-1, 1): x, y = at(sd * apart, 1.4); ring = [(a, b) for a in range(-6, 6) for b in range(-6, 6) if 26 <= (a + 0.5) ** 2 + (b + 0.5) ** 2 < 38]; [put(x + a, y + b, hi if a + b < -5 else g, True) for a, b in ring]; [put(x + sd * (6 + k) - (sd > 0), y - 1, g, True) for k in range(4)]
        a, y = at(0, 1.4); [put(a + i, y - 1, g, True) for i in range(-2, 2)]
    x, y = at(0, 5.6 + 0.55 * f.get("lip", 0)); r_ = dict(m=lips, o=inside, t=hexc("#fff2e2"), r=mix(lips, hexc("#e87a78"), 0.5))
    if mouth is None: rows(x - 3, y, ("mmmmmm",), r_, free=True)
    elif mouth == "smile": rows(x - 5, y - 1, ("m........m", ".mm....mm.", "...mmmm..."), r_, free=True)
    elif mouth == "talk": rows(x - 3, y - 1, (".oooo.", "oooooo", ".rrrr."), r_, free=True)
    elif mouth == "oh": rows(x - 2, y - 2, (".oo.", "oooo", "oooo", ".rr."), r_, free=True)
    elif mouth == "laugh": rows(x - 5, y - 2, ("oooooooooo", "otttttttto", ".oooooooo.", "..orrrro..", "...oooo..."), r_, free=True)


LASHES = {"Berit", "Liv", "Gudrun", "Agnete", "Signe", "Dagny", "Freja", "Pernille", "Yrsa", "Ida", "Lone", "Asta", "Tilde", "Rosa", "Edda", "Alma", "Nanna"}
HEAVY = {"Holger", "Knud", "Frode", "Villads", "Ulf", "Birger", "Balder", "Hjalmar", "Magnus", "Osvald", "Torben", "Jonas"}


def portrait(who, eyes="open", mouth=None, turn=0.16, fine=3, pose="rest"):
    """Head and shoulders, turned a little to our right."""
    m = E.made(who, pose); parts = m.p.body + m.p.head; n = len(m.p.body); bare = m.bare; ramps = [q[1] for q in parts]
    def dist(x, y, z):
        p = place(m, x, y, z, turn); d = None
        for q in parts: e = q[0](p); d = e if d is None else np.minimum(d, e)
        return d * S * 0.86
    def dress(x, y, z, nn):
        p = place(m, x, y, z, turn); D = np.stack([q[0](p) for q in parts]); i = D.argmin(0); t = np.zeros(len(x), F)
        for j, q in enumerate(parts):
            k = i == j
            if k.any(): t[k] = q[2] + (q[3](*(v[k] for v in p), nn[k]) if len(q) > 3 and q[3] else 0)
        return t, i
    s = seen(dist, WIDE + 24, 60, 60, 62, ramps, dress, fine=fine, cast=False, base=1.35, sun=2.65, fill=1.5, close=1.2, shade=0.5, stride=0.75, steps=110)
    # the head's middle is at the origin: the picture is cut out about it
    cy, cx = s.oy, s.ox; up, down = 34, TALL - 34; o = Sheet(WIDE, TALL, WIDE // 2, up); a0, b0 = cy - up, cx - WIDE // 2
    for name in ("on", "rgb", "kind"):
        src = getattr(s, name); dst = np.zeros((TALL, WIDE) + src.shape[2:], src.dtype); y0, y1, x0, x1 = max(0, a0), min(src.shape[0], a0 + TALL), max(0, b0), min(src.shape[1], b0 + WIDE); dst[y0 - a0:y1 - a0, x0 - b0:x1 - b0] = src[y0:y1, x0:x1]; setattr(o, name, dst)
    m.bare = {n + k for k in bare}; look = 1.0 if m.look.big == 1.0 else m.look.big
    def at(r, down_):
        """Where on the picture a place of the face is: its row told by a small figure's, its column by how far round the head it lies."""
        a = np.arcsin(np.clip(r / 6.4, -0.98, 0.98)) + turn; return WIDE // 2 + int(np.floor(6.4 * S * look * np.sin(a) * 0.98 + 0.5)), up + int(np.floor((down_ * 0.98 - 0.4) * S * look + 0.5))
    features(o, m, eyes, mouth, turn, at); o.cast = o.glow = None; return o


if __name__ == "__main__":
    from PIL import Image
    names = sys.argv[2].split(",") if len(sys.argv) > 2 else [w["name"] for w in C.FOLK]; faces = [dict(), dict(mouth="smile"), dict(eyes="glad", mouth="laugh"), dict(mouth="talk"), dict(eyes="shut")] if len(names) < 9 else [dict(mouth="smile")]
    across = 7 if len(faces) == 1 else 5; cells = [(n, k) for n in names for k in faces]; rows = (len(cells) + across - 1) // across; im = np.zeros((rows * (TALL + 4), across * (WIDE + 4), 3)); im[:] = hexc("#5a3a30")
    for q, (n, k) in enumerate(cells): s = portrait(C.WHO[n], **k); y, x = (q // across) * (TALL + 4) + 2, (q % across) * (WIDE + 4) + 2; im[y:y + TALL, x:x + WIDE] = hexc("#8a5c40"); im[y:y + TALL, x:x + WIDE][s.on] = s.rgb[s.on]
    t = 4; Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((im.shape[1] * t, im.shape[0] * t), 0).save(sys.argv[1])
