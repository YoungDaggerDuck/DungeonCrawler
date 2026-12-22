# Mock-ups of the birds in flight seen as the game sees the world (19 December 2026, 17:13, the owner: "Birds look flat like
# they are flying 2D.. how can we make it look more 3d?"). The game's camera looks down at an angle: what stands rises up
# the screen as far as it is high, and the ground runs down the screen as far as it is near. A bird drawn from the side
# can only fly in the plane of the screen. So here each bird is a small model in three dimensions (a body, a head, a beak,
# a tail, a crest, and two jointed wings that sweep and fold as round 4's drawn wing did) and every frame is that model
# drawn through the game's own camera as pixel art: each part in the bird's own three tones, lit from the upper left, the
# underside of a wing (seen on the upstroke) a duller tone, no outline. So a bird may fly any way across the ground, the
# top of its back and both wings seen as it goes, its shadow on the grass beneath it. Perched, it is round 4's picture.
#
#   python3 -I tools/mockups/look_birds_3d.py [out folder]   writes birds-3d-headings.png, birds-3d-beat.png and
#                                                             birds-3d-circling.mp4

import importlib.util
import math
import os
import subprocess
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


lb = load_module("look_birds")
f, hexc = lb.f, lb.hexc

# Each bird's shape, in pixels: its body's half length, half width and half height, its head's radius, its beak's length,
# its wing's span and chord, its tail's length and its width at the end, whether it has a crest and a forked tail, and how
# far its tail is cocked up (degrees).
SHAPES = {
    "bluebird": dict(body=(3.4, 1.8, 1.7), head=1.5, beak=1.2, wing=6.5, chord=2.8, tail=3.2, tailw=1.6),
    "robin": dict(body=(3.8, 2.0, 1.8), head=1.6, beak=1.3, wing=7.0, chord=3.0, tail=3.6, tailw=1.8),
    "goldfinch": dict(body=(2.8, 1.5, 1.4), head=1.3, beak=0.9, wing=5.2, chord=2.3, tail=2.6, tailw=1.4),
    "cardinal": dict(body=(3.6, 1.9, 1.8), head=1.6, beak=1.2, wing=6.6, chord=2.9, tail=4.0, tailw=1.7, crest=True),
    "jay": dict(body=(4.0, 2.0, 1.9), head=1.7, beak=1.3, wing=7.6, chord=3.1, tail=4.4, tailw=1.9, crest=True),
    "wren": dict(body=(2.6, 1.5, 1.4), head=1.3, beak=1.0, wing=4.6, chord=2.2, tail=2.2, tailw=1.1, cock=35),
    "chickadee": dict(body=(2.7, 1.6, 1.5), head=1.5, beak=0.7, wing=4.9, chord=2.3, tail=2.8, tailw=1.3),
    "magpie": dict(body=(3.8, 1.9, 1.8), head=1.6, beak=1.4, wing=7.6, chord=3.2, tail=7.6, tailw=1.4),
    "kingfisher": dict(body=(3.0, 1.8, 1.7), head=1.8, beak=2.8, wing=5.4, chord=2.5, tail=1.8, tailw=1.3),
    "swallow": dict(body=(3.2, 1.5, 1.4), head=1.4, beak=0.7, wing=8.8, chord=2.0, tail=4.6, tailw=2.6, fork=True),
}

LIGHT = np.array([-0.55, -0.55, 1.0]) / np.linalg.norm([-0.55, -0.55, 1.0])  # from the upper left and above
# The bird's own shape is seen a little more from above than the game's 45 degrees: its height counts 0.6 up the screen
# (ZK), so a raised wing is seen from above, not edge on. How high it flies over the ground still counts 1:1, so its
# shadow is where it should be.
ZK = 0.6
TOWARD = np.array([0.0, ZK, 1.0]) / math.hypot(ZK, 1.0)  # toward the camera

# Part codes for the model's points
PARTS = ["cap", "face", "throat", "back", "breast", "belly", "wing", "bar", "flight", "under", "tail", "beak", "eye",
         "crest"]


def palette(colours):
    """Each part's three tones (shade, mid, light) from the bird's own colours."""
    c = dict(colours)
    get = lambda *keys: next(c[k] for k in keys if k in c)
    w = hexc(c["W"])
    deep = "#%02x%02x%02x" % tuple(int(v * 0.7) for v in w)
    u = hexc(get("U", "T"))
    under = "#%02x%02x%02x" % tuple(int(0.55 * a + 0.45 * b) for a, b in zip(w * 1.25, u))
    src = {
        "cap": get("C", "R", "H"), "face": get("F", "M", "H", "C"), "throat": get("N", "T"), "back": c["B"],
        "breast": c["T"], "belly": c["U"], "wing": c["W"], "bar": get("X", "W"), "flight": deep, "under": under,
        "tail": c["A"], "beak": c["K"], "eye": "#2c2f45", "crest": get("R", "H", "C"),
    }
    if "M" in c:  # the cardinal's mask is on its face, round the beak
        src["face"] = c["M"]
    if "C" in c and "F" not in c and "M" not in c:  # a goldfinch's cap is black, its face yellow
        src["face"] = c["H"]
    return {k: lb.tones(v, 0.15) for k, v in src.items()}


def wing_pose(ph):
    """Round 4's beat: the arm's angle (degrees up from level), how far the hand is folded in (0 open), the sweep back."""
    down = 0.42
    if ph < down:
        u = lb.ease(ph / down)
        return 72 - 122 * u, 0.0, 0.0
    u = (ph - down) / (1 - down)
    fold = math.sin(math.pi * u)
    return -50 + 122 * lb.ease(u), 0.5 * fold, 1.6 * fold


class Model:
    """A bird as points on its surfaces, each with a normal and a part, made afresh for each pose."""

    def __init__(self, name, colours):
        self.name = name
        self.s = SHAPES[name]
        self.tones = palette(colours)
        self.has_bar = "X" in colours

    def points(self, ph, glide=False):
        s = self.s
        a, b, c = s["body"]
        pts, nrm, part = [], [], []

        def add(p, n, k):
            pts.append(p)
            nrm.append(n)
            part.append(k)

        # the body, an egg a little deeper at the breast
        for i in range(28):
            th = math.pi * (i + 0.5) / 28
            for j in range(36):
                ph2 = 2 * math.pi * j / 36
                dx, dy, dz = math.cos(th), math.sin(th) * math.cos(ph2), math.sin(th) * math.sin(ph2)
                fat = 1.0 + 0.12 * dx
                p = (a * dx, b * dy * fat, c * dz * fat)
                n = np.array([dx / a, dy / b, dz / c])
                k = "back" if dz > 0.25 else ("breast" if dx > 0.15 else "belly")
                add(p, n / np.linalg.norm(n), k)
        # the head, forward and up
        r = s["head"]
        hx, hz = a * 0.82, c * 0.55
        for i in range(18):
            th = math.pi * (i + 0.5) / 18
            for j in range(24):
                ph2 = 2 * math.pi * j / 24
                dx, dy, dz = math.cos(th), math.sin(th) * math.cos(ph2), math.sin(th) * math.sin(ph2)
                if dz > 0.3:
                    k = "cap"
                elif dx > 0.55 and dz < -0.1:
                    k = "throat"
                else:
                    k = "face"
                if abs(dy) > 0.55 and 0.2 < dx < 0.6 and 0.05 < dz < 0.55:
                    k = "eye"
                add((hx + r * dx, r * dy, hz + r * dz), np.array([dx, dy, dz]), k)
        # the beak, a short cone
        L = s["beak"]
        for i in range(10):
            t = i / 9
            rr = 0.55 * (1 - t) + 0.1
            for j in range(10):
                ang = 2 * math.pi * j / 10
                add((hx + r * 0.85 + L * t, rr * math.cos(ang), hz - 0.15 + rr * math.sin(ang)),
                    np.array([0.3, math.cos(ang), math.sin(ang)]), "beak")
        # a crest, back from the top of the head
        if s.get("crest"):
            for i in range(14):
                t = i / 13
                for w in np.linspace(-0.45 * (1 - t), 0.45 * (1 - t), 4):
                    add((hx - 0.6 * t * r, w, hz + r * (0.8 + 1.1 * t)), np.array([-0.4, 0, 1]), "crest")
        # the tail, a fan behind, cocked up for the wren
        cock = math.radians(s.get("cock", 0))
        tl, tw = s["tail"], s["tailw"]
        for i in range(int(tl * 5) + 1):
            t = i / max(1, tl * 5)
            half = 0.7 + (tw - 0.7) * t
            for w in np.linspace(-half, half, max(3, int(half * 6))):
                if s.get("fork") and t > 0.55 and abs(w) < half * (t - 0.55) * 2.2:
                    continue
                d = a * 0.85 + tl * t
                add((-d * math.cos(cock), w, 0.25 + d * math.sin(cock) - a * 0.85 * math.sin(cock)),
                    np.array([math.sin(cock) * -1, 0, 1]), "tail")
        # the wings: a root along the back's shoulders, the arm then the hand, swept and folded through the beat
        lift, fold, sweep = (6, 0.0, 0.0) if glide else wing_pose(ph)
        th = math.radians(lift)
        span, chord = s["wing"], s["chord"]
        for side in (1, -1):
            root = np.array([0.6, side * b * 0.75, c * 0.45])
            ny = -side * math.sin(th)
            n = np.array([0.0, ny, math.cos(th)])
            for i in range(int(span * 6) + 1):
                u = i / (span * 6)
                reach = span * u * (1 - fold * max(0, u - 0.35) / 0.65)
                # the chord: full on the arm, tapering on the hand to a point
                ch = chord * (1.0 if u < 0.45 else max(0.25, 1 - (u - 0.45) / 0.55 * 0.8))
                # the leading edge bowed forward to the wrist (u 0.45), then swept back to the tip
                bow = 0.7 * math.sin(math.pi * min(1.0, u / 0.45)) if u < 0.45 else -1.9 * ((u - 0.45) / 0.55) ** 1.4
                back = sweep * u * u - bow
                for v in np.linspace(0, 1, max(3, int(ch * 6))):
                    x = root[0] + chord * 0.3 - back - v * ch
                    p = root + np.array([x - root[0], side * reach * math.cos(th), reach * math.sin(th)])
                    if u > 0.45 and v > 0.55:
                        k = "flight"
                        # the long feathers' tips apart: a notch between them
                        if u > 0.7 and int(u * 14) % 2 == 0 and v > 0.85:
                            continue
                    elif self.has_bar and 0.45 < v < 0.7:
                        k = "bar"
                    else:
                        k = "wing" if v < 0.55 else "flight"
                    add(tuple(p), n, k)
        return np.array(pts), np.array(nrm), part

    def draw(self, heading, ph, glide=False, bob=0.0):
        """The bird drawn through the game's camera, flying along `heading` (degrees from east toward south): its pixels,
        what is on, and where its body's middle over the ground falls (the anchor)."""
        p, n, part = self.points(ph, glide)
        hd = math.radians(heading)
        rot = np.array([[math.cos(hd), -math.sin(hd), 0], [math.sin(hd), math.cos(hd), 0], [0, 0, 1]])
        p = p @ rot.T
        n = n @ rot.T
        p[:, 2] += bob
        # a wing seen from beneath shows its underside, duller
        facing = n @ TOWARD
        under = facing < 0
        n[under] *= -1
        lit = n @ LIGHT
        sx = p[:, 0]
        sy = p[:, 1] - ZK * p[:, 2]
        depth = p @ TOWARD
        R = 16
        img = np.zeros((2 * R, 2 * R, 3))
        on = np.zeros((2 * R, 2 * R), dtype=bool)
        zb = np.full((2 * R, 2 * R), -1e9)
        X = np.floor(sx + R).astype(int)
        Y = np.floor(sy + R).astype(int)
        order = np.argsort(depth)
        for i in order:
            x, y = X[i], Y[i]
            if not (0 <= x < 2 * R and 0 <= y < 2 * R) or depth[i] < zb[y, x]:
                continue
            k = part[i]
            if under[i] and k in ("wing", "bar", "flight"):
                k = "under"
            t = self.tones[k]
            tone = 2 if lit[i] > 0.72 else (1 if lit[i] > 0.3 else 0)
            if k == "eye":
                tone = 1
            img[y, x] = t[tone]
            on[y, x] = True
            zb[y, x] = depth[i]
        self.last = p
        return img, on, (R, R)

    def shadow(self, h):
        """Where the bird's shadow falls on the grass when it flies `h` over it, cast as the game casts every shadow
        (ObjectArt.Cast: each pixel at height z falls 0.6 z to the right and 0.32 z down): pixel offsets from the point on
        the ground under its middle."""
        p = self.last
        z = p[:, 2] + h
        X = np.floor(p[:, 0] + 0.6 * z).astype(int)
        Y = np.floor(p[:, 1] + 0.32 * z).astype(int)
        return sorted(set(zip(X.tolist(), Y.tolist())))


# ------------------------------------------------------------------------------------------------------------- sheets


def models():
    return [Model(n, c) for n, _, c in lb.BIRDS]


def headings_sheet(folder):
    """Every bird flying eight ways, its wings level-ish on the downstroke."""
    ms = models()
    heads = [0, 45, 90, 135, 180, 225, 270, 315]
    names = ["east", "south-east", "south", "south-west", "west", "north-west", "north", "north-east"]
    cw, ch = 34, 30
    W, H = (len(heads) + 2) * cw, len(ms) * ch + 10
    img = f.grassed(W, H)
    for i, m in enumerate(ms):
        for j, hd in enumerate(heads):
            pic, on, (ax, ay) = m.draw(hd, 0.22)
            ox, oy = (j + 2) * cw + cw // 2 - ax, 10 + i * ch + ch // 2 - ay - 2
            lb.stamp(img, pic, on, ox, oy)
    path = os.path.join(folder, "birds-3d-headings.png")
    f.save(img, 5, path)
    label(path, 5, [(6, (10 + i * ch + ch // 2) * 5 - 8, f"{i + 1} {lb.BIRDS[i][0]}") for i in range(len(ms))] +
          [(((j + 2) * cw) * 5 + 8, 6, names[j]) for j in range(len(heads))])


def beat_sheet(folder):
    """A beat of each bird flying east, then flying north (away), frame by frame."""
    ms = models()
    n = 12
    cw, ch = 32, 30
    W, H = (2 * n + 2) * cw // 2 + 40, len(ms) * ch + 10
    img = f.grassed(W, H)
    for i, m in enumerate(ms):
        for k in range(n):
            for half, hd in enumerate((0, 270)):
                pic, on, (ax, ay) = m.draw(hd, k / n, bob=1 if 0.25 <= k / n < 0.7 else 0)
                ox = 2 * cw // 2 + (half * n + k) * cw // 2 + half * 40 + 8 - ax
                oy = 10 + i * ch + ch // 2 - ay - 2
                lb.stamp(img, pic, on, ox, oy)
    path = os.path.join(folder, "birds-3d-beat.png")
    f.save(img, 5, path)
    label(path, 5, [(6, (10 + i * ch + ch // 2) * 5 - 8, f"{i + 1} {lb.BIRDS[i][0]}") for i in range(len(ms))] +
          [(2 * cw // 2 * 5 + 10, 6, "a beat, flying east"), ((2 * cw // 2 + n * cw // 2 + 40) * 5 + 10, 6, "flying north, away")])


def label(path, scale, texts):
    from PIL import Image, ImageDraw, ImageFont
    im = Image.open(path)
    draw = ImageDraw.Draw(im)
    try:
        font = ImageFont.load_default(size=16)
    except TypeError:
        font = ImageFont.load_default()
    for x, y, t in texts:
        draw.text((x, y), t, fill=(240, 244, 236), font=font, stroke_width=2, stroke_fill=(30, 46, 34))
    im.save(path)


def shade(img, x, y, rx, ry, k):
    H, W = img.shape[:2]
    for yy in range(int(y - ry - 1), int(y + ry + 2)):
        for xx in range(int(x - rx - 1), int(x + rx + 2)):
            if 0 <= xx < W and 0 <= yy < H:
                d = ((xx - x) / rx) ** 2 + ((yy - y) / ry) ** 2
                if d <= 1:
                    img[yy, xx] = img[yy, xx] * (1 - k)


def circling(folder):
    """The ten circling over the meadow, each at its own height, its shadow on the grass beneath it, as a film."""
    W, H, S, FPS, SECONDS = 400, 226, 3, 30, 12
    trees = lb.lic.load()
    base = f.grassed(W, H)
    rgb, on = trees["broadleaf"]
    lb.stamp(base, rgb, on, 176, 70)
    ms = models()
    rows = [lb.BIRDS[i][0] for i in range(len(ms))]
    beat = {"bluebird": 0.55, "robin": 0.55, "goldfinch": 0.33, "cardinal": 0.55, "jay": 0.65, "wren": 0.3,
            "chickadee": 0.33, "magpie": 0.7, "kingfisher": 0.45, "swallow": 0.6}
    paths = []
    for i, m in enumerate(ms):
        cx, cy = 70 + (i % 5) * 65, 70 + (i // 5) * 95
        paths.append(dict(cx=cx, cy=cy, r=22 + (i % 3) * 4, h=18 + (i * 7) % 16, w=(0.7 + 0.1 * (i % 4)) * (1 if i % 2 else -1),
                          p0=i * 0.9))
    out = os.path.join(folder, "birds-3d-circling.mp4")
    ff = subprocess.Popen(["ffmpeg", "-y", "-loglevel", "error", "-f", "rawvideo", "-pix_fmt", "rgb24", "-s", f"{W * S}x{H * S}",
                           "-r", str(FPS), "-i", "-", "-c:v", "libx264", "-preset", "veryfast", "-crf", "18", "-pix_fmt",
                           "yuv420p", out], stdin=subprocess.PIPE)
    cache = {}
    for fr in range(SECONDS * FPS):
        t = fr / FPS
        img = base.copy()
        drawn = []
        for i, m in enumerate(ms):
            pa = paths[i]
            ang = pa["p0"] + pa["w"] * t
            gx = pa["cx"] + pa["r"] * math.cos(ang)
            gy = pa["cy"] + pa["r"] * 0.75 * math.sin(ang)
            # heading along the circle, to the nearest of 16 ways
            vx, vy = -math.sin(ang) * pa["w"], 0.75 * math.cos(ang) * pa["w"]
            hd = (round(math.degrees(math.atan2(vy, vx)) / 22.5) * 22.5) % 360
            ph = ((t / beat[rows[i]]) + i * 0.13) % 1.0
            # small birds beat in bursts and glide with wings shut between (shown here as wings held)
            glide = rows[i] in ("goldfinch", "wren", "chickadee") and (t / beat[rows[i]]) % 5 > 3
            phk = 0 if glide else int(ph * 12) / 12
            key = (i, hd, phk, glide)
            h = pa["h"] + 2 * math.sin(t * 1.7 + i)
            hk = int(round(h))
            if key not in cache:
                cache[key] = (m.draw(hd, phk, glide=glide, bob=1 if 0.25 <= phk < 0.7 else 0), m.last)
            pic, m.last = cache[key]
            drawn.append((gy, gx, h, pic))
            for dx, dy in m.shadow(hk):
                X, Y = int(round(gx)) + dx, int(round(gy)) + dy
                if 0 <= X < W and 0 <= Y < H:
                    img[Y, X] = img[Y, X] * 0.62 + np.array([18, 52, 30]) * 0.38
        for gy, gx, h, (pic, on, (ax, ay)) in sorted(drawn, key=lambda d: d[0]):
            lb.stamp(img, pic, on, int(round(gx)) - ax, int(round(gy - h)) - ay)
        frame = np.clip(img, 0, 255).astype(np.uint8)
        frame = np.repeat(np.repeat(frame, S, 0), S, 1)
        if fr == 45:
            from PIL import Image
            Image.fromarray(frame).save(os.path.join(folder, "birds-3d-circling.png"))
        ff.stdin.write(frame.tobytes())
    ff.stdin.close()
    ff.wait()


def main(folder):
    os.makedirs(folder, exist_ok=True)
    headings_sheet(folder)
    beat_sheet(folder)
    if "--no-film" not in sys.argv:
        circling(folder)
    print("look_birds_3d: headings, a beat each way, and the circling film")


if __name__ == "__main__":
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    main(args[0] if args else os.path.join("build", "mockups", "birds"))


# ------------------------------------------------------------------------------------------- round 2: three views, flat
# The owner, 17:23: "now they look almost "too" real when flying compared to sitting? Can we improve sitting a bit and for
# flying have like three angles - front, behind, sides? Think that is perfect balance". So the model is no longer lit
# like a render: each pixel takes the letter of the part it shows, and the letters are painted exactly as the perched
# pictures are (look_birds.paint: each part its own tone, lit along the top of the outline, a tone down along the bottom).
# Flight is drawn three ways, side (mirrored for the other side), behind and front, six frames a beat; and a bird sits
# three ways too, side (the owner's picture), front and back, so it may turn on its perch.

FACE = {"robin": "H", "jay": "F", "chickadee": "F", "kingfisher": "F", "swallow": "F", "goldfinch": "H", "cardinal": "M"}
VIEWS = {"side": 0, "front": 90, "back": 270}
BEAT6 = [0.0, 0.14, 0.27, 0.40, 0.62, 0.82]  # up, half down, level, down, folded, rising


def letters_of(name, colours):
    c = dict(colours)
    first = lambda *ks: next(k for k in ks if k in c)
    return {
        "cap": first("C", "H"), "face": FACE.get(name, first("H", "C")), "throat": first("N", "T"), "back": "B",
        "breast": "T", "belly": "U", "wing": "W", "bar": first("X", "W"), "flight": "P", "under": "V", "tail": "A",
        "beak": "K", "eye": "E", "crest": first("R", "H", "C"), "legs": "L",
    }


class Flat(Model):
    def __init__(self, name, colours):
        super().__init__(name, colours)
        self.colours = dict(colours)
        w = hexc(colours["W"])
        u = hexc(colours.get("U", colours["T"]))
        self.colours["P"] = "#%02x%02x%02x" % tuple(int(v * 0.72) for v in w)
        self.colours["V"] = "#%02x%02x%02x" % tuple(int(min(255, 0.55 * a * 1.2 + 0.45 * b)) for a, b in zip(w, u))
        self.letter = letters_of(name, colours)

    def perched_points(self):
        """Sitting: the body tipped up, the wings folded along its sides, the tail down, the feet under it."""
        s = self.s
        a, b, c = s["body"]
        pts, nrm, part = [], [], []

        def add(p, k):
            pts.append(p)
            part.append(k)

        for i in range(28):
            th = math.pi * (i + 0.5) / 28
            for j in range(36):
                ph2 = 2 * math.pi * j / 36
                dx, dy, dz = math.cos(th), math.sin(th) * math.cos(ph2), math.sin(th) * math.sin(ph2)
                fat = 1.0 + 0.12 * dx
                k = "back" if dz > 0.35 else ("breast" if dx > 0.1 else "belly")
                if abs(dy) > 0.6 and -0.2 < dz < 0.85 and dx < 0.4:  # the folded wing on its side
                    k = "bar" if self.has_bar and 0.0 < dx < 0.25 else ("flight" if dx < -0.55 else "wing")
                add((a * dx, b * 1.8 * dy * fat, c * dz * fat * 1.15), k)
        r = s["head"] * 1.1
        hx, hz = a * 0.78, c * 0.7
        for i in range(18):
            th = math.pi * (i + 0.5) / 18
            for j in range(24):
                ph2 = 2 * math.pi * j / 24
                dx, dy, dz = math.cos(th), math.sin(th) * math.cos(ph2), math.sin(th) * math.sin(ph2)
                k = "cap" if dz > 0.3 else ("throat" if dx > 0.55 and dz < -0.1 else "face")
                if self.letter["face"] == "M" and k == "face" and dx < 0.3:
                    k = "cap"
                if abs(dy) > 0.55 and 0.2 < dx < 0.6 and 0.05 < dz < 0.55:
                    k = "eye"
                add((hx + r * dx, r * dy, hz + r * dz), k)
        L = s["beak"]
        for i in range(10):
            t = i / 9
            rr = 0.55 * (1 - t) + 0.1
            for j in range(10):
                ang = 2 * math.pi * j / 10
                add((hx + r * 0.85 + L * t, rr * math.cos(ang), hz - 0.15 + rr * math.sin(ang)), "beak")
        if s.get("crest"):
            for i in range(14):
                t = i / 13
                for w in np.linspace(-0.45 * (1 - t), 0.45 * (1 - t), 4):
                    add((hx - 0.6 * t * r, w, hz + r * (0.8 + 1.1 * t)), "crest")
        tl, tw = s["tail"] * 0.7, s["tailw"]
        droop = math.radians(-25 + s.get("cock", 0) * 2.2)
        for i in range(int(tl * 5) + 1):
            t = i / max(1, tl * 5)
            half = 0.6 + (tw * 0.7 - 0.6) * t
            for w in np.linspace(-half, half, max(3, int(half * 6))):
                d = tl * t
                add((-a * 0.8 - d * math.cos(droop), w, -c * 0.1 + d * math.sin(droop)), "tail")
        feet = []
        for side in (1, -1):  # feet, set straight down once the body is tipped
            for z in np.linspace(0.6, 4.4, 12):
                feet.append((0.2, side * 0.7, z))
        p = np.array(pts)
        # tipped up: head up, tail down
        tip = math.radians(28)
        x, z = p[:, 0].copy(), p[:, 2].copy()
        p[:, 0], p[:, 2] = x * math.cos(tip) - z * math.sin(tip), x * math.sin(tip) + z * math.cos(tip)
        low = p[:, 2].min()
        legs = np.array([(fx, fy, low + 0.4 - fz) for fx, fy, fz in feet])
        return np.vstack([p, legs]), part + ["legs"] * len(legs)

    def letters(self, heading, ph=0.0, glide=False, perched=False, bob=0.0):
        """The bird as a map of part letters through the camera, and its anchor (the point under its middle; for a perched
        bird, its feet)."""
        if perched:
            p, part = self.perched_points()
        else:
            p, _, part = self.points(ph, glide)
            p = p.copy()
        hd = math.radians(heading)
        rot = np.array([[math.cos(hd), -math.sin(hd), 0], [math.sin(hd), math.cos(hd), 0], [0, 0, 1]])
        n_under = None
        if not perched:
            _, nrm, _ = self.points(ph, glide)
            n_under = (nrm @ rot.T) @ TOWARD < 0
        p = p @ rot.T
        p[:, 2] += bob
        self.last = p
        sx, sy, depth = p[:, 0], p[:, 1] - ZK * p[:, 2], p @ TOWARD
        R = 16
        grid = [["."] * (2 * R) for _ in range(2 * R)]
        zb = np.full((2 * R, 2 * R), -1e9)
        X = np.floor(sx + R).astype(int)
        Y = np.floor(sy + R).astype(int)
        for i in np.argsort(depth):
            x, y = X[i], Y[i]
            if 0 <= x < 2 * R and 0 <= y < 2 * R and depth[i] >= zb[y, x]:
                k = part[i]
                if n_under is not None and n_under[i] and k in ("wing", "bar", "flight"):
                    k = "under"
                grid[y][x] = self.letter[k]
                zb[y, x] = depth[i]
        rows = ["".join(r) for r in grid]
        if perched:
            marked = [y for y, r in enumerate(rows) if "L" in r] or [y for y, r in enumerate(rows) if set(r) != {"."}]
            foot = max(marked)
            return rows, (R, foot)
        return rows, (R, R)

    def painted(self, heading, ph=0.0, glide=False, perched=False, bob=0.0):
        rows, anchor = self.letters(heading, ph, glide, perched, bob)
        rgb, on = lb.paint(rows, self.colours)
        return rgb, on, anchor

    def flight_view(self, view, k):
        """The k-th of six frames of a beat, seen from the side, behind or in front."""
        ph = BEAT6[k]
        return self.painted(VIEWS[view], ph, bob=1 if 2 <= k <= 4 else 0)


def views_sheet(folder):
    """Each bird: sitting three ways (side, its picture; front; back), then a beat of six frames flying each of three
    ways."""
    birds = [(n, rows, Flat(n, c)) for n, rows, c in lb.BIRDS]
    cw, ch = 26, 30
    cols = 3 + 1 + 18 + 2
    W, H = cols * cw + 60, len(birds) * ch + 14
    img = f.grassed(W, H)
    for i, (name, rows, m) in enumerate(birds):
        y0 = 14 + i * ch
        foot = y0 + ch - 9
        # sitting: the owner's side picture, then the model's front and back, on a branch
        side_rgb, side_on = lb.paint(rows, m.colours)
        lb.branch(img, 3 * cw - 6, 6 * cw - 2, foot + 1)
        lb.stamp(img, side_rgb, side_on, 3 * cw + 2, foot - side_on.shape[0] + 1)
        for j, view in enumerate(("front", "back")):
            rgb, on, (ax, ay) = m.painted(VIEWS[view], perched=True)
            lb.stamp(img, rgb, on, (4 + j) * cw + cw // 2 - ax, foot - ay)
        for vi, view in enumerate(("side", "back", "front")):
            for k in range(6):
                rgb, on, (ax, ay) = m.flight_view(view, k)
                x = (7 + vi * 6 + k) * cw + vi * 20 + cw // 2 - ax
                lb.stamp(img, rgb, on, x, y0 + ch // 2 - ay)
    path = os.path.join(folder, "birds-views.png")
    f.save(img, 5, path)
    label(path, 5, [(6, (14 + i * ch + ch // 2) * 5 - 8, f"{i + 1} {lb.BIRDS[i][0]}") for i in range(len(birds))] +
          [(3 * cw * 5, 4, "sitting: side, front, back"), (7 * cw * 5 + 10, 4, "flying, side"),
           ((13 * cw + 20) * 5 + 10, 4, "flying away (behind)"), ((19 * cw + 40) * 5 + 10, 4, "flying toward you (front)")])


if __name__ == "__main__" and "--views" in sys.argv:
    views_sheet(os.path.join("build", "mockups", "birds"))


# ---------------------------------------------------------------------------------- round 3: flight from the sitting bird
# The owner, 17:28 and 18:51: "We need to compare side with sitting and have as a natural continuation of that! and ensure
# smooth transitions - also to front view"; "When sitting - birds are always sideways"; "Flying sprite/art is more
# top-down than sitting art. Have the flying sideways art more like the sitting". So flight is seen from low, as the
# sitting pictures are (the camera EL above the horizon, not from above), and side on the body in flight IS the sitting
# picture: the owner's map with its feet tucked and its folded wing lifted off, the model's two wings beating on it, the
# far one behind and a shade darker, the near one over it. Front and behind are the model, seen from the same height.

EL = math.radians(22)
TOWARD_LOW = np.array([0.0, math.cos(EL), math.sin(EL)])


def low(p):
    """Seen from low: across as it is, up the screen mostly by height, a little by depth."""
    return p[:, 0], p[:, 1] * math.sin(EL) - p[:, 2] * math.cos(EL), p @ TOWARD_LOW


def open_rows(rows):
    """The sitting picture in flight: its feet tucked, its folded wing lifted off (each wing pixel the part beside it)."""
    w = max(len(r) for r in rows)
    g = [list(r.ljust(w, ".")) for r in rows]
    for y, r in enumerate(g):
        for x, c in enumerate(r):
            if c == "L":
                r[x] = "."
    for y in range(len(g)):
        for x in range(w):
            if g[y][x] in "WX":
                fill = None
                for nx, ny in ((x, y + 1), (x - 1, y), (x, y - 1), (x + 1, y), (x, y + 2)):
                    if 0 <= ny < len(g) and 0 <= nx < w and g[ny][nx] not in "WXE.":
                        fill = g[ny][nx]
                        break
                g[y][x] = fill or "B"
    while g and all(c == "." for c in g[-1]):
        g.pop()
    return g


def darker(colours):
    out = dict(colours)
    for k in "WXPV":
        if k in colours:
            out[k.lower()] = "#%02x%02x%02x" % tuple(int(v * 0.74) for v in hexc(colours[k]))
    return out


class Low(Flat):
    def __init__(self, name, rows, colours):
        super().__init__(name, colours)
        self.rows = rows
        self.colours = darker(self.colours)

    def wing_letters(self, ph, glide):
        """The model's wings alone at a phase: their points about each shoulder, which side, and their letters."""
        p, n, part = self.points(ph, glide)
        a, b, c = self.s["body"]
        keep = [i for i, k in enumerate(part) if k in ("wing", "bar", "flight")]
        p, n = p[keep], n[keep]
        part = [part[i] for i in keep]
        side = np.sign(p[:, 1])
        rel = p.copy()
        rel[:, 0] -= 0.6
        rel[:, 1] -= side * b * 0.75
        rel[:, 2] -= c * 0.45
        under = (n @ TOWARD_LOW) < 0
        letters = []
        for k, u, sd in zip(part, under, side):
            L = "V" if u else {"wing": "W", "bar": "X" if self.has_bar else "W", "flight": "P"}[k]
            letters.append(L if sd > 0 else L.lower())
        return rel, side, letters, p

    def side_letters(self, ph, glide=False, bob=0):
        """Flying side on: the sitting picture's body with the wings beating on it."""
        body = open_rows(self.rows)
        wing = [(x, y) for y, r in enumerate(self.rows) for x, ch in enumerate(r) if ch in "WX"]
        top = min(y for _, y in wing)
        row = sorted(x for x, y in wing if y == top)
        shx, shy = (row[0] + row[-1]) // 2 + 1, top + 1
        M = 12
        h, w = len(body), len(body[0])
        grid = [["."] * (w + 2 * M) for _ in range(h + 2 * M)]
        for y in range(h):
            for x in range(w):
                grid[y + M][x + M] = body[y][x]
        rel, side, letters, pts = self.wing_letters(ph, glide)
        sx, sy, depth = low(rel * 1.25)  # side on a wing is seen at its least: a quarter more reach, so it reads
        X = np.floor(sx + shx + M + 0.5).astype(int)
        Y = np.floor(sy + shy + M + 0.5).astype(int)
        filled = {}
        for i in np.argsort(depth):
            x, y = X[i], Y[i]
            if not (0 <= x < w + 2 * M and 0 <= y < h + 2 * M):
                continue
            if side[i] < 0:  # the far wing only where the body is not
                if body_at(body, x - M, y - M):
                    continue
            filled[(x, y)] = letters[i]
        for (x, y), L in filled.items():
            grid[y][x] = L
        # anchor: the middle of the body over where its feet were
        xs = [x for r in self.rows for x, ch in enumerate(r) if ch != "."]
        cx = (min(xs) + max(xs)) // 2
        foot = len(self.rows) - 1
        self.last = self.points(ph, glide)[0]  # the whole bird casts its shadow, not its wings alone
        return ["".join(r) for r in grid], (cx + M, foot + M - bob)

    def letters(self, heading, ph=0.0, glide=False, perched=False, bob=0.0):
        """Front and behind: the model seen from low."""
        p, nrm, part = self.points(ph, glide)
        hd = math.radians(heading)
        rot = np.array([[math.cos(hd), -math.sin(hd), 0], [math.sin(hd), math.cos(hd), 0], [0, 0, 1]])
        p = p @ rot.T
        under = (nrm @ rot.T) @ TOWARD_LOW < 0
        p[:, 2] += bob
        self.last = p
        sx, sy, depth = low(p)
        R = 18
        grid = [["."] * (2 * R) for _ in range(2 * R)]
        X = np.floor(sx + R).astype(int)
        Y = np.floor(sy + R).astype(int)
        for i in np.argsort(depth):
            x, y = X[i], Y[i]
            if 0 <= x < 2 * R and 0 <= y < 2 * R:
                k = part[i]
                if under[i] and k in ("wing", "bar", "flight"):
                    k = "under"
                grid[y][x] = self.letter[k]
        a, b, c = self.s["body"]
        return ["".join(r) for r in grid], (R, R + int(round(c * math.cos(EL))) + 1)

    def view(self, view, ph, glide=False, bob=0):
        if view == "side":
            rows, anchor = self.side_letters(ph, glide, bob)
        else:
            rows, anchor = self.letters(VIEWS[view], ph, glide, bob=bob)
        rgb, on = lb.paint(rows, self.colours)
        return rgb, on, anchor


def body_at(body, x, y):
    return 0 <= y < len(body) and 0 <= x < len(body[0]) and body[y][x] != "."


def low_sheet(folder):
    """Each bird sitting (its picture), then a beat flying side on, away and toward, all seen from the same height."""
    birds = [Low(n, rows, c) for n, rows, c in lb.BIRDS]
    cw, ch = 28, 34
    W, H = (2 + 1 + 18) * cw + 70, len(birds) * ch + 14
    img = f.grassed(W, H)
    for i, m in enumerate(birds):
        y0 = 14 + i * ch
        foot = y0 + ch // 2 + 4
        rgb, on = lb.paint(m.rows, m.colours)
        lb.branch(img, 2 * cw - 4, 3 * cw + 4, foot + 1)
        lb.stamp(img, rgb, on, 2 * cw + 4, foot - on.shape[0] + 1)
        for vi, view in enumerate(("side", "back", "front")):
            for k in range(6):
                rgb, on, (ax, ay) = m.view(view, BEAT6[k], bob=1 if 2 <= k <= 4 else 0)
                x = (4 + vi * 6 + k) * cw + vi * 24 + cw // 2 - ax
                lb.stamp(img, rgb, on, x, foot - ay)
    path = os.path.join(folder, "birds-low.png")
    f.save(img, 5, path)
    label(path, 5, [(6, (14 + i * ch + ch // 2) * 5 - 8, f"{i + 1} {lb.BIRDS[i][0]}") for i in range(len(birds))] +
          [(2 * cw * 5, 4, "sitting"), (4 * cw * 5 + 10, 4, "flying side on"),
           ((10 * cw + 24) * 5 + 10, 4, "flying away"), ((16 * cw + 48) * 5 + 10, 4, "flying toward you")])


if __name__ == "__main__" and "--low" in sys.argv:
    low_sheet(os.path.join("build", "mockups", "birds"))
