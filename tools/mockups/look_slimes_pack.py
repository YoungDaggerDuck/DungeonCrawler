# Mock-ups of the owner's five slimes built on the pack they are licensed (22 December 2026: "we can work closer to the art from
# the folder i Shared with you! I think that was really clean! So take that as a base please!"): moss, puddle, petal, ember, bone.
#
# THE PACK IS NOT IN THIS REPOSITORY AND MUST NOT BE, nor any frame of it written out as code, while the repository is public:
# its licence allows games and reworked versions and forbids passing its files on. This script reads it from a folder given to
# it, outside the repository, and writes its pictures to another:
#
#   python3 -I tools/mockups/look_slimes_pack.py <the pack's PNG folder> <where the pictures go>
#
# What is ours: the colours of three of them, what grows on their heads, which frames make up each trick, the small halves of
# the petal slime (slimes.py), and the rooms (StageShots). A slime faces as the pack draws it: front, back, left and right.

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
import look_slimes as ls
from look_slimes import H, W, HURT, WHITE, Room, droplets, image, spark, stars, step, wave
from look_player import slash
from slimes import *

PACK, OUT = (sys.argv + ["", ""])[1:3]
FRONT, BACK, LEFT, RIGHT = range(4)
SIDE = 64

# The pack's first slime's tones: edge, shade, body, light, gloss, low, rim; and what ours have in their place.
MINT = "#264547 #51a38a #63c99f #98f0bf #ceffc0 #5bc6b8 #65e3f9".split()
OURS = {
    "moss": "#1f4a36 #3f9a4e #62c05a #9ee472 #e2ffa6 #4cb882 #86f2b4".split(),
    "puddle": "#1f3a6c #3a78c8 #56a2ea #94d2fc #e8fbff #48b2e4 #7cf2ff".split(),
    "petal": "#6c2850 #cc5c8e #f088ae #ffbccd #fff2ee #f29ab4 #ffd6ac".split(),
}
KINDS["petal"] = ramp(*[OURS["petal"][i] for i in (0, 1, 2, 3, 4, 6)])
KINDS["puddle"] = ramp(*[OURS["puddle"][i] for i in (0, 1, 2, 3, 4, 6)])
KINDS["moss"] = ramp(*[OURS["moss"][i] for i in (0, 1, 2, 3, 4, 6)])
# The great ghost of the second slime's attack, in the puddle's blue.
GHOST = {}
FIRE.update(dict(zip("oyYW", ramp("#a95738", "#dc9334", "#fdd34c", "#ffff8c"))))
DARK = {(23, 23, 48), (43, 46, 82), (61, 70, 106)}

_strips = {}


def frame(n, action, facing, i):
    """A frame of the pack as it is, a square of 64 whose slime stands on its fortieth row; None if the pack was not given."""
    key = (n, action)
    if key not in _strips: _strips[key] = np.asarray(Image.open(os.path.join(PACK, f"Slime{n}", "Without_shadow", f"Slime{n}_{action}_without_shadow.png")).convert("RGBA")).astype(int)
    strip = _strips[key]
    i = min(i, strip.shape[1] // SIDE - 1)
    return strip[facing * SIDE:(facing + 1) * SIDE, i * SIDE:(i + 1) * SIDE]


def frames(n, action): frame(n, action, 0, 0); return _strips[n, action].shape[1] // SIDE


def largest(on):
    """The body itself: the largest piece of it, without what flies about it."""
    seen, best = np.zeros_like(on), []
    for y, x in zip(*np.nonzero(on)):
        if seen[y, x]: continue
        stack, part = [(y, x)], []
        seen[y, x] = True
        while stack:
            j, i = stack.pop(); part.append((j, i))
            for (v, u) in ((j + 1, i), (j - 1, i), (j, i + 1), (j, i - 1)):
                if 0 <= v < SIDE and 0 <= u < SIDE and on[v, u] and not seen[v, u]: seen[v, u] = True; stack.append((v, u))
        if len(part) > len(best): best = part
    m = np.zeros_like(on)
    for j, i in best: m[j, i] = True
    return m


SPROUT = (["ut.....tt", "tut...ttu", ".sttsetts", "...sses..", "....se..."], dict(zip("estu", ramp("#1f5a30", "#3f9a3c", "#84d04a", "#ccf27a"))))
BLOOM = (["..eWWe..", ".eWWWWe.", "eWWyyWWe", "eWWYyWWe", ".eWwwWe.", "..eege..", "...gd..."], dict(zip("eWwyYgd", ramp("#8a5c92", "#fffaff", "#dcc8ea", "#ffd95a", "#f0962c", "#5fb84a", "#2f6a3a"))))


def pack(kind, action, facing, i, grow=True, flash=None):
    """One of the five at one frame of one of the pack's actions; the origin is the ground under its middle."""
    n = {"moss": 1, "puddle": 1, "petal": 1, "bone": 2, "ember": 3}[kind]
    a = frame(n, action, facing, i)
    on = a[..., 3] > 0
    s = Sheet(96, 96, 48, 72)
    change = {tuple(int(v) for v in hexc(m)): hexc(o) for m, o in zip(MINT, OURS.get(kind, MINT))}
    own = ramp(*OURS.get(kind, MINT))
    for j, k in zip(*np.nonzero(on)):
        c = tuple(int(v) for v in a[j, k, :3])
        if n == 1 and c not in change and c not in DARK and c != (210, 221, 232):
            light = np.array(c) @ np.array([0.30, 0.59, 0.11])
            tone = 0 if light < 78 else 1 if light < 108 else 2 if light < 134 else 3 if light < 160 else 4
            if action not in ("Hurt", "Death"): s.put(k - 32, j - 40, own[tone]); continue
            s.put(k - 32, j - 40, own[tone] * 0.25 + (hexc("#d8485c") if tone < 2 else hexc("#ff7480") if tone < 4 else hexc("#ffc0bc")) * 0.75 if tone else own[0] * 0.7 + hexc("#8a1f3a") * 0.3)
            continue
        s.put(k - 32, j - 40, change.get(c, np.array(c, dtype=float)))
    if grow and kind in ("moss", "petal"):
        whole = largest(on)
        dark = [(j, k) for j, k in zip(*np.nonzero(whole)) if tuple(a[j, k, :3]) in DARK]
        xs = np.nonzero(whole.any(0))[0]
        if not (action == "Death" and i >= 3) and len(xs):
            if dark and facing != BACK:
                kx = int(round(np.mean([k for _, k in dark])))
                if facing == LEFT: kx = min(kx + 5, int(xs[-1]) - 3)
                if facing == RIGHT: kx = max(kx - 5, int(xs[0]) + 3)
            else: kx = int(round(np.mean(xs)))
            col = np.nonzero(whole[:, kx])[0]
            if len(col):
                rows, colours = SPROUT if kind == "moss" else BLOOM
                s.rows(kx - 32 - 4, col[0] - 40 - len(rows) + 1, rows, colours)
    if flash is not None:
        for j, k in zip(*np.nonzero(s.on)): s.rgb[j, k] = s.rgb[j, k] * 0.2 + flash * 0.8
    return s


def ghost(i, cracks=True, facing=FRONT):
    """The great ghost of the pack's second slime (frames 3 to 7 of its attack), in the puddle's blue."""
    a = frame(2, "Attack", facing, i)
    s = Sheet(96, 96, 48, 72)
    tone = ramp(*OURS["puddle"])
    for j, k in zip(*np.nonzero(a[..., 3] > 0)):
        c = a[j, k, :3].astype(float)
        light = c @ np.array([0.30, 0.59, 0.11])
        white = min(c) > 205
        if white and not cracks: continue
        if white: s.put(k - 32, j - 40, hexc("#e8fbff")); continue
        s.put(k - 32, j - 40, tone[0] * 0.7 if light < 52 else tone[0] if light < 95 else tone[1] if light < 150 else tone[2] if light < 188 else tone[3] if light < 222 else tone[4])
    return s


def spirit():
    """One of the little skulls that rise from the bone slime, cut from the pack's own."""
    a = frame(2, "Death", FRONT, 6)
    on = (a[..., 3] > 0) & ~largest(a[..., 3] > 0)
    m = largest(on)
    ys, xs = np.nonzero(m)
    s = Sheet(24, 24, 12, 12)
    for j, k in zip(ys, xs): s.put(k - int(round(xs.mean())), j - int(round(ys.mean())), a[j, k, :3].astype(float))
    return s


# ---- The five, each a function of the moment ----

T = 60


def leap(kind, room, t0, t, x0, x1, y, facing, slow=1.25, order=0, act="Run"):
    """A leap of the pack's: eight frames, going over the ground while it is in the air. True while it lasts."""
    i = (t - t0) / slow
    if not 0 <= i < 8: return False
    k = np.clip((i - 0.6) / 4.2, 0, 1)
    x = lerp(x0, x1, k)
    s = pack(kind, act, facing, int(i))
    under = int(round(np.mean(np.nonzero(largest(s.on[8:72, 16:80]))[1]))) - 32      # its shadow lies under it, not where it left
    room.shade(x + under, y - 1, 15 if not 1 <= i < 4 else 11)
    room.put(s, x, y, order=order)
    return x


def idle(kind, room, t, x, y, facing, order=0):
    room.put(pack(kind, "Idle", facing, (t // 2) % 6), x, y, shadow=17, order=order)


def moss(t):
    r = Room("hollows", (0.62, 0.56, 0.60))
    y = 66
    if t < 10: idle("moss", r, t, 20, y, RIGHT)
    elif t < 20: leap("moss", r, 10, t, 20, 46, y, RIGHT)
    elif t < 24: idle("moss", r, t, 46, y, RIGHT)
    elif t < 46:
        i = [0, 1, 1, 1, 2, 2, 3, 3, 4, 5, 5, 6, 6, 6, 7, 7, 7, 8, 8, 8, 9, 9][t - 24]
        x = lerp(46, 82, np.clip((t - 27) / 5, 0, 1))
        r.put(pack("moss", "Attack", RIGHT, i), x, y, shadow=16 if i not in (2, 3) else 10, order=2)
    else: idle("moss", r, t, 82, y, RIGHT)
    hit = 33
    hx = 84 if t < hit else min(106, 84 + (t - hit) * 5)
    r.hero(hx, y, mirror=True, lift=3 if hit <= t < hit + 3 else 0, tint=HURT if hit <= t < hit + 5 and t % 2 else None)
    if hit - 1 <= t < hit + 5: r.under.append(wave(82, y, 8 + (t - hit + 1) * 3.6, hexc("#cdf4a0")))
    r.light(60, y - 8, 96, (0.56, 0.46, 0.32))
    return r.draw()


def petal(t):
    r = Room("meadow", None)
    y, x, cut = 64, 62, 23
    if t < 10: leap("petal", r, 0, t, 104, 82, y, LEFT)
    elif t < 20: leap("petal", r, 10, t, 82, x, y, LEFT)
    elif t < cut: r.put(pack("petal", "Idle", LEFT, 0), x, y, shadow=16)
    elif t < cut + 7: r.put(pack("petal", "Hurt" if t < cut + 3 else "Death", LEFT, 1 + (t - cut) if t < cut + 3 else t - cut, flash=WHITE if t < cut + 2 else None), x, y, shadow=16)
    else: pass
    if t >= cut + 4:
        s = t - cut - 4
        for i, (x1, y1, bare) in enumerate([(90, 50, False), (86, 84, True)]):
            how = dict(w=13, high=11, ring=True, bare=bare, facing="side", t=t + i * 3)
            if s < 11: k = s / 11; h2 = hop(0.26 + 0.74 * k, w=13, high=11, up=16); xx, yy = lerp(x, x1, min(1, k * 1.25)), lerp(y, y1, min(1, k * 1.25))
            else:
                k = (s - 13 - i * 4) / 13
                if 0 <= k < 1: h2 = hop(k, w=13, high=11, up=10); xx, yy = lerp(x1, x1 - 16, h2["go"]), lerp(y1, y + (-6 if i == 0 else 12), h2["go"])
                else: h2 = breathe(t, 13, 11); xx, yy = (x1, y1) if k < 0 else (x1 - 16, y + (-6 if i == 0 else 12))
            r.slime("petal", xx, yy, mirror=True, order=1, **{**how, **{q: v for q, v in h2.items() if q != "go"}})
        if s < 8: r.over.append(droplets("petal", x, y - 4, s / 8, far=22))
    blow = {cut - 3: "up", cut - 2: "up", cut - 1: "over", cut: "down", cut + 1: "down", cut + 2: "down"}.get(t)
    r.hero(39, y, step=blow, held=("sword", "Stone"))
    if t in (cut - 1, cut): r.over.append(lambda room: slash(room.img, 39, y, blow))
    return r.draw()


def puddle(t):
    r = Room("wet", (0.50, 0.52, 0.62))
    y, at_, up = 68, 66, 20
    hx = lerp(8, 50, min(1, t / up))
    if t < up - 5: r.put(ls.lying(28, 12, t), at_, y - 4, order=-60)
    elif t < up: r.put(pack("puddle", "Run", LEFT, 5 if t < up - 2 else 6), at_, y, order=-20)
    if up <= t < up + 9:
        i = [3, 3, 4, 4, 5, 5, 5, 5, 5][t - up]
        k = np.clip((t - up - 2) / 6, 0, 1)
        r.put(ghost(i, facing=LEFT), lerp(at_, 52, k), y - 13 * np.sin(np.pi * min(1, k)), shadow=20, order=60)
    elif up + 9 <= t < up + 27:
        q = (t // 2) % 2
        r.put(ghost(6, cracks=t < up + 12), 51, y + q, shadow=26, order=60)
        def inside(room):
            for i in range(5):
                v = (t * 0.8 + i * 5) % 20
                room.dot(44 + (i * 5) % 15 + (t // 3 + i) % 2, y - 3 - v, hexc("#e8fbff"))
        r.over.append(inside)
    elif t >= up + 27:
        s = t - up - 27
        x = lerp(51, 70, min(1, s / 5))
        if s < 7: r.put(pack("puddle", "Attack", LEFT, min(9, 6 + s // 2)), x, y, shadow=18)
        else: idle("puddle", r, t, x, y, LEFT)
    if t < up: r.hero(hx, y, step=step(t))
    elif t < up + 9: r.hero(50, y, facing="side")
    elif t < up + 27: r.hero(51 + [-1, 0, 1, 0][(t // 2) % 4], y - 1, facing="front", lift=2, tint=KINDS["puddle"][2], amount=0.32, alpha=0.82, order=90)
    else: k = min(1, (t - up - 27) / 5); r.hero(lerp(48, 22, k), y, lift=9 * np.sin(np.pi * k), tint=HURT if t % 2 and t < up + 33 else None)
    if up + 27 <= t < up + 34: r.over.append(droplets("puddle", 51, y - 8, (t - up - 27) / 7, far=24))
    r.light(40, y - 8, 90, (0.62, 0.56, 0.46))
    return r.draw()


def ember(t):
    r = Room("cinderways", (0.22, 0.20, 0.26))
    y = 66
    spots = [(104, 2), (80, 12), (56, 22)]
    for (x, t0) in spots:
        if t > t0 and not (x == 56 and t < 60) and t - t0 < 40: r.put(ls.fire(x, y, t + int(x), 1.4), x, y - 1, order=-1); r.light(x, y - 4, 34 + t % 3, (0.72, 0.40, 0.14))
    x = 56
    if t < 10: x = leap("ember", r, 0, t, 104, 80, y, LEFT)
    elif t < 20: x = leap("ember", r, 10, t, 80, 56, y, LEFT)
    elif t < 24: idle("ember", r, t, 56, y, LEFT)
    elif t < 45:
        i = [0, 0, 1, 1, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 5, 6, 6, 7, 7, 8, 8][t - 24]
        r.put(pack("ember", "Attack", LEFT, i), 56, y, shadow=17)
    else: idle("ember", r, t, 56, y, LEFT)
    fierce = np.clip((t - 29) / 5, 0, 1) * np.clip((44 - t) / 6, 0, 1)
    burn = 32
    hx = 34 if t < burn else max(12, 34 - (t - burn) * 5)
    r.hero(hx, y, tint=HURT if burn <= t < burn + 9 and t % 2 else None, lift=4 if burn <= t < burn + 4 else 0)
    if burn + 3 <= t < burn + 18: r.over.append(lambda room: [room.dot(hx - 3 + i * 3 + (t + i) % 2, y - 20 - (t * 1.5 + i * 4) % 9, FIRE["yYo"[i % 3]]) for i in range(3)])
    r.light(x, y - 8, 58 + t % 3 + fierce * 34, (0.96 + fierce * 0.5, 0.62 + fierce * 0.25, 0.28 + fierce * 0.1))
    r.light(hx, y - 8, 54, (0.56, 0.48, 0.42))
    return r.draw()


def bone(t):
    r = Room("barrow", (0.42, 0.40, 0.52))
    y, x = 68, 86
    if t < 8: idle("bone", r, t, x, y, LEFT)
    elif t < 34:
        i = [0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 5, 5, 6, 6, 6, 7, 7, 7, 8, 8, 9, 9, 9, 10, 10][t - 8]
        r.put(pack("bone", "Attack", LEFT, i), x, y, shadow=18 if i < 3 else 26)
    else: idle("bone", r, t, x, y, LEFT)
    out, back = 22, 54
    if 21 <= t < 28: r.under.append(wave(x, y, 14 + (t - 21) * 4.4, hexc("#dff4ff"), 1.8))
    hits = []
    for i, (dy, late) in enumerate([(-15, 0), (0, 3), (14, 6)]):
        s = t - out - late
        if not 0 <= s < 28: continue
        k = s / 28
        go = np.sin(np.pi * k)
        X = x - 4 - 62 * go
        Y = y - 12 + dy * np.sin(2 * np.pi * min(k, 0.5) if k < 0.5 else np.pi * k) * (1 if k < 0.5 else 0.8) - 3 * np.sin(s * 0.9)
        r.shade(X, y - 1 + dy * 0.6, 5)
        r.put(spirit(), X, Y, mirror=k > 0.5, order=70)
        for q in range(1, 4):
            r.over.append(lambda room, X=X, Y=Y, q=q, d=1 if k < 0.5 else -1: [room.dot(X + d * (5 + q * 3), Y + u, hexc("#9ae9ff") * (1 - q * 0.2) + hexc("#4a4668") * q * 0.2) for u in range(max(1, 3 - q))])
        if abs(X - 26) < 5: hits.append(s)
    hurt = 33 <= t < 42
    r.hero(26 if t < 33 else 20, y, tint=HURT if hurt and t % 2 else None, lift=2 if 33 <= t < 36 else 0)
    if 33 <= t < 37: r.over.append(spark(28, y - 12, t - 33))
    r.light(22, 24, 58, (0.80, 0.54, 0.30)); r.light(102, 24, 58, (0.80, 0.54, 0.30))
    r.light(24, y - 8, 56, (0.52, 0.46, 0.38)); r.light(x, y - 8, 50, (0.26, 0.34, 0.52))
    return r.draw()


def together(t):
    """All five side by side, breathing."""
    r = Room("hollows", (0.62, 0.56, 0.60))
    for i, (kind, x, y) in enumerate([("moss", 22, 52), ("puddle", 60, 52), ("petal", 98, 52), ("ember", 40, 82), ("bone", 80, 82)]):
        r.put(pack(kind, "Idle", FRONT, ((t + i * 5) // 2) % 6), x, y, shadow=17)
    r.light(60, 50, 96, (0.56, 0.48, 0.36)); r.light(40, 74, 40, (0.4, 0.22, 0.08))
    return r.draw()


LIST = [
    (moss, "Moss slime", "Squats, leaps and bursts on you. The drops hurt too."),
    (puddle, "Puddle slime", "A harmless puddle, until it swallows you whole."),
    (petal, "Petal slime", "Cut it, and two small ones come out."),
    (ember, "Ember slime", "Leaves fire. Cracks the ground and lava shoots up."),
    (bone, "Bone slime", "Swells into a ghost, slams, and sends out its skulls."),
    (together, "All five", "Your pack's art as the base, side by side."),
]


def film(path):
    k, top, gap = 4, 62, 10
    shots = []
    for t in range(T):
        im = Image.new("RGB", (2 * W * k + 3 * gap, 3 * (H * k + top) + 4 * gap), (24, 22, 34))
        for n, (play, name, does) in enumerate(LIST):
            x, y = gap + n % 2 * (W * k + gap), gap + n // 2 * (H * k + top + gap)
            im.paste(image(play(t), k), (x, y + top - 6))
            words(im, x + 2, y, name, 25, "#ffcd75")
            words(im, x + 2, y + 31, does, 15, "#d8d4ea")
        shots.append(im)
    small = [f.resize((f.width // k, f.height // k), 0) for f in shots[::4]]
    every = Image.new("RGB", (small[0].width, small[0].height * len(small)))
    for n, f in enumerate(small): every.paste(f, (0, n * f.height))
    table = every.quantize(256, dither=0, kmeans=4)
    done = [f.quantize(palette=table, dither=0) for f in shots]
    done[0].save(path, save_all=True, append_images=done[1:], duration=90, loop=0)
    return shots


def sheet():
    """Each of the five through its frames: standing, leaping, its attack, hurt and dying."""
    picks = [("Idle", FRONT, 0), ("Idle", RIGHT, 5), ("Run", RIGHT, 1), ("Run", RIGHT, 2), ("Run", RIGHT, 3), ("Run", RIGHT, 5), ("Attack", FRONT, 2), ("Attack", FRONT, 4), ("Attack", FRONT, 5), ("Attack", FRONT, 6), ("Hurt", FRONT, 2), ("Death", FRONT, 5)]
    k, cw, ch = 4, 48, 46
    im = Image.new("RGB", (120 + 6 * cw * k, 60 + 5 * (2 * ch * k + 10)), (24, 22, 34))
    words(im, 16, 14, "The five, frame by frame", 30)
    for j, kind in enumerate(("moss", "puddle", "petal", "ember", "bone")):
        y = 58 + j * (2 * ch * k + 10)
        im.paste(Image.new("RGB", (6 * cw * k, 2 * ch * k), (96, 112, 76)), (112, y))
        words(im, 14, y + ch * k - 14, kind.capitalize(), 24, "#ffcd75")
        for n, (action, facing, i) in enumerate(picks):
            s = pack(kind, action, facing, i)
            if kind == "puddle" and action == "Attack": s = ghost({2: 3, 4: 4, 5: 5, 6: 6}[i])
            part = image(s.rgb[72 - 40:78, 24:72], k, s.on[72 - 40:78, 24:72])
            im.paste(part, (112 + n % 6 * cw * k, y + n // 6 * ch * k), part)
    return im


if __name__ == "__main__":
    if not PACK or not OUT: sys.exit("Say where the pack's PNG folder is and where the pictures go: both outside the repository.")
    os.makedirs(OUT, exist_ok=True)
    sheet().save(os.path.join(OUT, "2-frame-by-frame.png"))
    shots = film(os.path.join(OUT, "1-five-slimes.gif"))
    w, h = shots[0].width // 2, shots[0].height // 2
    for part in range(2):
        strip = Image.new("RGB", (w * 3, h * 2))
        for i in range(6): strip.paste(shots[(part * 6 + i) * 5].resize((w, h), 0), (i % 3 * w, i // 3 * h))
        strip.save(os.path.join(OUT, f"strip-{part}.png"))
