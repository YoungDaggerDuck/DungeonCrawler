# The pencil the swords are drawn with. A sword lies from the lower right (its knob) to the upper left (its point), and is drawn along the pixels' own diagonals: `a` counts them from the knob to the point, `c` across, less than nothing on the side the light falls on. So every edge is a clean stair, whatever its breadth.
import math
from PIL import Image


def rgb(h): h = h.lstrip("#"); return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))


def hexs(s): return [("#" + t.lstrip("#")) for t in s.split()]


def mix(p, q, t): p, q = rgb(p), rgb(q); return "#%02x%02x%02x" % tuple(round(p[i] + (q[i] - p[i]) * t) for i in range(3))


def lum(h): r, g, b = rgb(h); return .299 * r + .587 * g + .114 * b


class Art:
    def __init__(s, n, m=None, up=0):
        s.up = up; s.w, s.h = n, m or n; s.px = {}; s.rims = {}; s.part = None; s.shine = {}

    # ---- places ----
    def xy(s, a, c): return s.w - 1 - (a + c) // 2, s.h - 1 - s.up - (a - c) // 2

    def ac(s, x, y): u, v = s.w - 1 - x, s.h - 1 - s.up - y; return u + v, u - v

    # ---- one pixel ----
    def put(s, x, y, col, part=None):
        if col is None: return
        if col == "-": s.px.pop((x, y), None); return
        s.px[(x, y)] = (col, part or s.part)

    def dot(s, a, c, col, part=None):
        if (a + c) % 2: return
        s.put(*s.xy(a, c), col, part)

    # Whatever lies between two edges, from a0 to a1; `paint(a, k, m, c)` says its colour: k lines in from the light edge, m from the dark one.
    def blade(s, a0, a1, up, lo, paint, part=None):
        for a in range(a0, a1 + 1):
            u, l = up(a), lo(a)
            cs = [c for c in range(math.floor(u) - 1, math.ceil(l) + 2) if (a + c) % 2 == 0 and u - .001 <= c <= l + .001]
            for c in cs:
                k, m = c - math.ceil(u - .001), math.floor(l + .001) - c
                s.dot(a, c, paint(a, k, m, c), part)

    # Small things are written out as they are seen; a letter is a tone. `at` is where their first letter lies.
    def stamp(s, x, y, rows, tones, part=None, under=False):
        for j, r in enumerate(rows.strip("\n").split("\n")):
            for i, ch in enumerate(r):
                if ch in " .": continue
                if under and (x + i, y + j) in s.px: continue
                s.put(x + i, y + j, tones[ch], part)

    # An arm of a guard is written once, for the side the light falls on (up and to the right of (cx, cy), which is the lower left letter's place); the other is the same turned over the blade, in tones of its own.
    def arms(s, cx, cy, rows, tones, dark, part=None, under=False, off=0):
        R = rows.strip("\n").split("\n"); h = len(R)
        for j, r in enumerate(R):
            for i, ch in enumerate(r):
                if ch in " .": continue
                dx, dy = i, h - 1 - j
                for x, y, t in ((cx + off + dx, cy - off - dy, tones), (cx - off - dy, cy + off + dx, dark)):
                    if under and (x, y) in s.px: continue
                    s.put(x, y, t[ch], part)

    # ---- its rim ----
    # A rim of its own colour, never black: `of` says for each part how it is on the light side and on the dark one.
    def rim(s, of):
        out = {}
        for (x, y) in list(s.px):
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                q = (x + dx, y + dy)
                if q in s.px: continue
                out.setdefault(q, []).append((x, y))
        for q, by in out.items():
            best = None
            for b in by:
                part = s.px[b][1]
                if part not in of: continue
                best = part if best is None else best
                if of[part][2:] and of[part][2] == "first": best = part
            if best is None: continue
            light, dark = of[best][0], of[best][1]
            # which way does it lie from what it goes round?
            sx = sum(b[0] - q[0] for b in by); sy = sum(b[1] - q[1] for b in by)
            lit = sy > 0 or (sy == 0 and sx > 0)
            s.rims[q] = light if lit else dark

    def image(s, bg=None):
        im = Image.new("RGBA", (s.w, s.h), (0, 0, 0, 0) if bg is None else rgb(bg) + (255,))
        for d in (s.rims, {k: v[0] for k, v in s.px.items()}):
            for (x, y), col in d.items():
                if 0 <= x < s.w and 0 <= y < s.h: im.putpixel((x, y), rgb(col) + (255,))
        return im


# An edge through points (a, c): straight between them, or round.
def line(*pts):
    def f(a):
        if a <= pts[0][0]: return pts[0][1]
        for (a0, c0), (a1, c1) in zip(pts, pts[1:]):
            if a <= a1: return c0 + (c1 - c0) * (a - a0) / (a1 - a0)
        return pts[-1][1]
    return lambda a: round(f(a))


def curve(*pts):
    def f(a):
        n = len(pts)
        if a <= pts[0][0]: return pts[0][1]
        if a >= pts[-1][0]: return pts[-1][1]
        for i in range(n - 1):
            if a <= pts[i + 1][0]: break
        p0, p1, p2, p3 = pts[max(i - 1, 0)], pts[i], pts[i + 1], pts[min(i + 2, n - 1)]
        t = (a - p1[0]) / (p2[0] - p1[0]); m1 = (p2[1] - p0[1]) / max(p2[0] - p0[0], 1e-6) * (p2[0] - p1[0]); m2 = (p3[1] - p1[1]) / max(p3[0] - p1[0], 1e-6) * (p2[0] - p1[0])
        return (2 * t ** 3 - 3 * t * t + 1) * p1[1] + (t ** 3 - 2 * t * t + t) * m1 + (-2 * t ** 3 + 3 * t * t) * p2[1] + (t ** 3 - t * t) * m2
    return lambda a: round(f(a))


# ---- parts many of them have ----
def grip(s, a0, a1, tones, band=None, every=3, wide=1, part="grip", lean=1):
    # A round haft: light along one side, dark along the other, and bound round if `band` says with what.
    n = len(tones)
    for a in range(a0, a1 + 1):
        for c in range(-wide, wide + 1):
            if (a + c) % 2: continue
            i = min(n - 1, int((c + wide) / (2 * wide) * (n - 1) + .5)); on = band is not None and ((a + lean * c) // 2) % every == 0
            t = band if on else tones; s.dot(a, c, t[min(len(t) - 1, i)], part)


def gem(s, x, y, size, t, part="gem"):
    # A cut stone, t from dark to light (four tones).
    G = {3: "ab.\nbbc\n.cd".replace("a", "3").replace("b", "2").replace("c", "1").replace("d", "0"),
         4: ".32.\n3221\n2211\n.10.", 5: "..3..\n.332.\n32221\n.211.\n..0..", 6: "..33..\n.3322.\n332221\n322211\n.2110.\n..10.."}[size]
    s.stamp(x, y, G, {str(i): t[i] for i in range(4)}, part)


STONE = hexs("3d3955 5b5676 807b9c aaa5c2 d6d2e6 fbfaff")
MOSS = hexs("2c5630 45803a 72b548 aee266 dcf79a")
MINT = hexs("147a78 2fc4a8 7cf2d0 dcfff4 ffffff")
LEATHER = hexs("4c2c28 744432 a86c44 d8a068")
GOLD = hexs("7a4420 b8762c ecb040 ffdc72 fff6c4")
STEEL = hexs("3a4468 5c6a94 8a9ac0 bccae2 e8f0fc ffffff")


def blossom(s, x, y, R, t, turn=-90, part="bloom", heart=None, n=5):
    # A blossom of five petals seen from above, light at their edge, deeper toward the middle, a dark line where two meet. t: five tones from deep to light.
    heart = heart or ["#d8922c", "#ffd45c", "#fff4b8"]; r = int(R) + 1
    for dy in range(-r, r + 1):
        for dx in range(-r, r + 1):
            d = math.hypot(dx, dy); ang = math.degrees(math.atan2(dy, dx)) - turn; k = round(ang / (360 / n)); off = ang - k * 360 / n
            reach = R * (.60 + .46 * math.cos(math.radians(off * n / 2.35)) ** .8 if abs(off * n / 2.35) < 90 else .6)
            if abs(off) < 7 and R > 4: reach -= .8
            if d > reach + .25: continue
            px = math.degrees(math.atan2(dy, dx)); lit = (-dx * .5 - dy * .8) / max(d, 1)
            if d < R * .2 + .3: c = heart[2] if dx + dy < 0 else heart[1]
            elif d < R * .34 + .3: c = heart[1] if (dx + dy) % 2 == 0 else heart[0]
            elif abs(off) > 180 / n - 9 and d > R * .3: c = t[1]
            elif d < R * .56: c = t[2]
            elif d > reach - .9: c = t[4] if lit > -.35 else t[3]
            else: c = t[3] if lit > -.5 else t[2]
            s.put(x + dx, y + dy, c, part)


def petal(s, x, y, t, way=0, part="bloom"):
    P = [".43\n432\n32.", "43.\n332\n.21", ".4.\n432\n.2.", "443\n.32"][way % 4]
    s.stamp(x, y, P, {"4": t[4], "3": t[3], "2": t[2], "1": t[1]}, part)


# ---- shapes with sides and curves of any kind, told in pixels along (from the knob to the point) and across ----
R2 = math.sqrt(2)


def bend(pts, n=8, closed=False):
    """A round line through points."""
    P = list(pts); m = len(P); out = []; rng = range(m if closed else m - 1)
    for i in rng:
        p0, p1, p2, p3 = (P[(i - 1) % m], P[i], P[(i + 1) % m], P[(i + 2) % m]) if closed else (P[max(i - 1, 0)], P[i], P[i + 1], P[min(i + 2, m - 1)])
        for k in range(n): t = k / n; out.append(tuple(.5 * (2 * p1[j] + (p2[j] - p0[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t * t + (3 * p1[j] - p0[j] - 3 * p2[j] + p3[j]) * t ** 3) for j in (0, 1)))
    return out if closed else out + [P[-1]]


def inside(poly, x, y):
    n = len(poly); r = False; j = n - 1
    for i in range(n):
        xi, yi = poly[i]; xj, yj = poly[j]
        if (yi > y) != (yj > y) and x < (xj - xi) * (y - yi) / (yj - yi) + xi: r = not r
        j = i
    return r


def shape(s, poly, paint, part=None, need=13, under=False, only=None):
    """Fill what lies within `poly`; `paint` is a colour, or says it for a place (along, across). only: just where these parts are already."""
    A = [p[0] * R2 for p in poly]; C = [p[1] * R2 for p in poly]; q = list(zip(A, C)); a0, a1, c0, c1 = min(A) - 2, max(A) + 2, min(C) - 2, max(C) + 2
    for y in range(s.h):
        for x in range(s.w):
            a, c = s.ac(x, y)
            if not (a0 <= a <= a1 and c0 <= c <= c1): continue
            if under and (x, y) in s.px: continue
            if only is not None and s.px.get((x, y), (0, None))[1] not in only: continue
            n = 0
            for i in range(5):
                for j in range(5): dx, dy = (i - 2) / 5, (j - 2) / 5; n += inside(q, a - dx - dy, c - dx + dy)
            if n >= need: s.put(x, y, paint(a / R2, c / R2) if callable(paint) else paint, part)


def stroke_(s, pts, wide, paint, part=None, need=12, under=False, only=None):
    """A line of some breadth along points (along, across); wide: a number, or one for each point."""
    W_ = wide if isinstance(wide, (list, tuple)) else [wide] * len(pts); L = []; R = []
    for i, (p, w) in enumerate(zip(pts, W_)):
        a, b = pts[max(i - 1, 0)], pts[min(i + 1, len(pts) - 1)]; dx, dy = b[0] - a[0], b[1] - a[1]; l = math.hypot(dx, dy) or 1; nx, ny = -dy / l, dx / l; L.append((p[0] + nx * w / 2, p[1] + ny * w / 2)); R.append((p[0] - nx * w / 2, p[1] - ny * w / 2))
    shape(s, L + R[::-1], paint, part, need, under, only)
