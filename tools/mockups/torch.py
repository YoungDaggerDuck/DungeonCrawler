# Whoever carries a flame (24 December 2026; the owner, of the fifth round of the Blushgrove: "My only issue is the look when the player holds the torch that can be improved"). Until then the torch that stands on the ground was set down beside the figure, and nobody held it. Now it is a torch of its own, small, a stick bound with cloth, held up in the
# right hand: the arm goes out from the shoulder and up, the hand is closed round the stick, the free arm swings as it walks. The flame is drawn frame by frame, leans back from the way one goes, and throws off a spark now and then; and it lights whoever holds it: the edges that look to it are bright, what is near it is warm.
#
#   python3 -W ignore tools/mockups/torch.py out.png

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import Sheet, hexc, ramp  # noqa: E402
from look_player import LOOKS, figure  # noqa: E402

FLAME = dict(zip("roOyYW", ramp("#b5301c", "#ec5c1e", "#ff962c", "#ffcc48", "#ffec9c", "#fffbe2")))
STICK = dict(zip("abcdefg", ramp("#3a2028", "#6b4030", "#96603c", "#4a3a44", "#a89a96", "#7a2f2a", "#c85a34")))
WARM = np.array([255, 208, 138.0])

# Eight frames, a tenth of a second each: it stands, leans, parts in two, sinks and shoots up again; the last throws off a spark.
FIRE = (
    ("...r...", "...o...", "..ror..", "..oOo..", ".roOor.", ".oOyOo.", "roOyOor", "oOyYyOo", "oOyYyOo", ".oyWyo.", "..oyo.."),
    ("....r..", "...ro..", "...oor.", "..roOo.", "..oOOor", ".roOyOo", ".oOyyOo", "roOyYOo", "oOyYyOo", ".oyWyo.", "..oyo.."),
    ("..r..r.", "..o..o.", ".ro.ro.", ".oorOor", ".oOoOo.", "roOyOo.", "oOyyOor", "oOyYyOo", "oOyYyOo", ".oyWyo.", "..oyo.."),
    (".......", "..r....", "..or...", ".roo...", ".oOor..", ".oOOoor", "roOyOOo", "oOyYyOo", "oOyWyOo", ".oyWyo.", "..oyo.."),
    (".......", ".......", "...r...", "..ror..", ".rooo.r", ".oOOooo", "roOyyOo", "oOyYyOo", "oOyWyOo", ".oyWyo.", "..oyo.."),
    ("...r...", "..ro...", "..oor..", "..oOor.", ".roOOo.", ".oOyOo.", "roOyyOr", "oOyYyOo", "oOyYyOo", ".oyWyo.", "..oyo.."),
    ("....r..", "....o..", "...oor.", "..roOo.", ".roOOor", ".oOyyOo", "roOyYOo", "oOyYYOo", "oOyYyOo", ".oyWyo.", "..oyo.."),
    ("...o...", ".......", "...r...", "..ror..", "..oOo..", ".roOor.", ".oOyOor", "oOyyyOo", "oOyYyOo", ".oyWyo.", "..oyo.."),
)


def fire(k, lean=0.0):
    """The flame at one of its frames, its foot at the origin; `lean`: how far its tip is blown aside."""
    s = Sheet(21, 14, 10, 12)
    for j, row in enumerate(FIRE[k % 8]):
        off = int(round(lean * ((10 - j) / 10.0) ** 1.3))
        for i, c in enumerate(row):
            if c != ".": s.put(i - 3 + off, j - 11, FLAME[c])
    return s


def warmed(s, fx, fy):
    """What of a figure lies in the torch's own light, in three steps, the nearest first: sheets of its pixels made warm, and how much of each is laid over the figure. The edges that look to the flame are bright."""
    H, W = s.on.shape; yy, xx = np.mgrid[0:H, 0:W]; dx, dy = fx - (xx - s.ox + 0.5), fy - (yy - s.oy + 0.5); d = np.hypot(dx, dy) + 1e-6; ux, uy = np.round(dx / d).astype(int), np.round(dy / d).astype(int); there = s.on[np.clip(yy + uy, 0, H - 1), np.clip(xx + ux, 0, W - 1)]; edge = s.on & ~there; out = []
    for lo, hi, a in ((0, 9.5, 0.80), (9.5, 14.0, 0.50), (14.0, 19.0, 0.24)):
        o = Sheet(W, H, s.ox, s.oy); o.on[:] = s.on & (d >= lo) & (d < hi); c = s.rgb * np.array([1.12, 1.0, 0.84]); c = np.where(edge[..., None], c * 0.52 + WARM * 0.48, c); o.rgb[:] = np.clip(c, 0, 255); o.cast = o.glow = None
        if o.on.any(): out.append((o, a))
    return out


def bearing(who, facing, walk=None, k=0, lean=0.0):
    """Somebody with a torch in their right hand: from the front, the side (facing east) or the back, standing or at a step of the walk, at a frame of the flame. `.warm`: what its light does to them (`warmed`), `.flame`: where it burns."""
    look = LOOKS[who] if isinstance(who, int) else who; c = look["colours"]; arms = look["arms"] or ["VT", "VT", "Tt", "sS", "sS"]; bare = dict(look); bare["arms"] = None; s = figure(bare, facing, walk, None); bob = -1 if walk in (1, 3) else 0; a, b = arms[3]; wide = a not in "sS"; brim = max(len(r) for r in look["head"]["front"][2]) > 14
    far = 2 if brim else 0; out = 1 if facing != "front" else -1; hx, hy = (8 + far // 2) if out > 0 else (-10 - far // 2), -13 + bob; tx, ty = (hx + 1 + far // 2 if out > 0 else hx - far // 2), -20 + bob
    # the free arm swings with the step, on the other side
    if facing != "side": swing = {0: 1, 2: 0}.get(walk, 0) if facing == "front" else {0: 0, 2: 1}.get(walk, 0); s.rows(4 if facing == "front" else -6, -10 + bob + swing, [r if r == "sS" else r.replace("V", "T") for r in arms] if facing == "front" else arms, c)
    # the stick, from under the hand up to the binding; then the binding, singed at its top
    n = hy + 3 - ty
    for i in range(n + 1): u = np.clip((i - 2) / max(1, n - 3.0), 0, 1); x = int(round(hx + (tx - hx) * u)); y = hy + 3 - i; s.put(x, y, STICK["c"]); s.put(x + 1, y, STICK["b"])
    s.rows(tx - 1, ty - 1, ["affa", "gffa", "gefa", ".de."], STICK)
    # the arm: out from the shoulder, up from the elbow; a wide sleeve hangs from it; the hand closed round the stick
    if facing == "side": m = hx - 1; s.rows(0, -11 + bob, [("." * (m - 2) + a + b), "VTTT" + "T" * (m - 5) + b, "TTTT" + "t" * (m - 5), ".ttt" + ("t" if wide else ".") * (m - 6)] + ([".." + "tt"] if wide else []), c)
    else:
        m = 5 + far // 2; rows = ["VT" + "." * (m - 4) + a + b, "VT" + "T" * (m - 3) + ".", "TT" + "t" * (m - 3) + ".", ".t" + ("t" if wide else ".") * (m - 3) + "."] + (["." * (m - 3) + "tt."] if wide else []); rows = [r[:m] for r in rows]
        s.rows(4 if out > 0 else -4 - m, -11 + bob, rows if out > 0 else [r[::-1] for r in rows], c)
    s.rows(hx, hy, ["sS", "sS"], c)
    fx, fy = tx + 0.5, ty - 5.0; warm = warmed(s, fx, fy); f = fire(k, lean); g = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy)
    for j, i in zip(*np.nonzero(f.on)): X, Y = i - f.ox + tx, j - f.oy + ty; s.put(X, Y, f.rgb[j, i]); g.put(X, Y, f.rgb[j, i])
    s.cast = None; s.glow = g; s.warm = warm; s.flame = (fx, fy); return s


def turned(s):
    """The same, going west."""
    from wonderkit import flipped
    o = flipped(s); o.cast = None; o.glow = flipped(s.glow); o.warm = [(flipped(q), a) for q, a in s.warm]; o.flame = (-s.flame[0], s.flame[1]); return o


def shown(things, line, s, x, y):
    """Lays somebody with a torch into a frame: the figure, what its light does to it, the flame."""
    things.append((line, s, x, y, None, False))
    for k, (o, a) in enumerate(s.warm): things.append((line + 0.01 * (k + 1), o, x, y, o, False, a, 1.0))
    things.append((line + 0.05, s.glow, x, y, s.glow, False, 1.0, 1.0))


if __name__ == "__main__":
    from wonderkit import Image, Place
    import gifts as Q
    from blushgrove_stress import ground
    W, H = 200, 118; im = ground(W, H) * np.array([0.62, 0.58, 0.70]); base = im.copy(); k = 0
    for r, who in enumerate((1, Q.DRESSED[2], Q.DRESSED[3])):
        for i, (way, walk) in enumerate((("front", None), ("side", None), ("back", None), ("front", 0), ("front", 2), ("side", 0), ("side", 2), ("back", 0))):
            s = bearing(who, way, walk, k, -2.0 if way == "side" and walk is not None else 0.0); k += 1; x, y = 16 + 24 * i, 36 + 38 * r; T = []; shown(T, y, s, x, y); yy, xx = np.mgrid[0:H, 0:W]
            for (_, q, X, Y, gl, _, *al) in T: a, b = np.nonzero(q.on); V, U = a - q.oy + Y, b - q.ox + X; ok = (V >= 0) & (V < H) & (U >= 0) & (U < W); al = al[0] if al else 1.0; c = q.rgb[a[ok], b[ok]] * (1.0 if gl is not None else np.array([0.70, 0.64, 0.70])); im[V[ok], U[ok]] = im[V[ok], U[ok]] * (1 - al) + c * al
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * 9, H * 9), 0).save(sys.argv[1])
