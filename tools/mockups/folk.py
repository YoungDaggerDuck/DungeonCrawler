# The people of the tavern (24 December 2026; the owner: "Actual lively NPCs that come and go ... feel alive with REAL people almost!!"). Each is somebody: a build, clothes of their own, a face, and hands that hold things. Drawn as the old man of the tea house is, whom the owner
# likes: the body a solid (block.py), so that one looks down on it and every part shades the next, and the head laid over it pixel by pixel. A body is told in its own terms, right and forward and up, so that it is seen from the front, from behind and from either side by turning it,
# and a pose is no more than where its hands are. The head is a picture of its own on a neck that a pose moves: so somebody may sit facing us and look to their neighbour, blink, laugh and talk whatever their hands do. What is in their hands before their face is drawn over the head.
#
#   python3 -W ignore tools/mockups/folk.py out.png            all of them, standing
#   python3 -W ignore tools/mockups/folk.py out.png poses 0 1  what the first two of them can do

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import F, Vox, field, h, ramp, specks  # noqa: E402,F401
from kit import Sheet, hexc  # noqa: E402

# ------------------------------------------------------------------------------------------------------------ colours, seven tones each: their darks go to plum, their lights to gold

SKINS = dict(
    fair=ramp("#a35a48", "#c67e5e", "#dea075", "#f0b98a", "#f9cfa2", "#ffe2bc", "#fff0d8"),
    rosy=ramp("#a04e46", "#c8715c", "#e29376", "#f2ad8c", "#fbc6a4", "#ffdcbe", "#fff0dc"),
    tan=ramp("#7a3f34", "#9c5a43", "#bd7a55", "#d4976b", "#e6b283", "#f3cc9e", "#fde3bf"),
    brown=ramp("#4e2c2c", "#693f35", "#875641", "#a47050", "#bd8a64", "#d5a57c", "#eac39a"),
    deep=ramp("#36222c", "#4c3033", "#66423c", "#815746", "#9b6e57", "#b5886c", "#d0a789"),
)
HAIRS = dict(
    ginger=ramp("#6e2a1e", "#96401f", "#bd5a24", "#dd7a31", "#f29b48", "#fcbf70", "#ffe0a4"),
    chestnut=ramp("#38202a", "#51302f", "#6e4335", "#8d5a3e", "#ad774c", "#cb9862", "#e4bd86"),
    black=ramp("#25202f", "#322c3f", "#433c52", "#585069", "#746b84", "#9790a3", "#c1bcc6"),
    grey=ramp("#4e4958", "#6a6472", "#88818c", "#a59fa5", "#c1bcbd", "#dad6d2", "#f2efe8"),
    white=ramp("#7e7680", "#9f979b", "#bdb5b4", "#d7d0ca", "#ebe5dc", "#f8f4ea", "#fffdf6"),
    straw=ramp("#76502c", "#9c6f36", "#c29143", "#dfb055", "#f2cc71", "#fce296", "#fff4c8"),
    russet=ramp("#4b2028", "#6d2f2d", "#8f4433", "#b05e3c", "#cd7d4c", "#e5a068", "#f7c792"),
    plum=ramp("#33203c", "#492d52", "#633f69", "#80557f", "#9e7197", "#bd94b2", "#dcbccd"),
)
CEDAR = ramp("#3e2229", "#5c3331", "#7a4739", "#985e46", "#b57854", "#d1976b", "#edc194")
HONEY = ramp("#452a24", "#68412c", "#8a5c35", "#aa7a43", "#c89855", "#e2b871", "#f8db9b")
WALNUT = ramp("#35262e", "#48302f", "#5e3e38", "#775043", "#926852", "#ad8567", "#cca987")
LACQUER = ramp("#4a1a2c", "#6e2131", "#9a2f37", "#c34540", "#df6651", "#f39070", "#ffc49e")
ROSE = ramp("#70304c", "#964460", "#bb5d76", "#da7e90", "#efa1ab", "#fbc7c9", "#ffe7e3")
CREAM = ramp("#80686c", "#a48a86", "#c5ac9c", "#dec9b2", "#f0e0c7", "#fbf1dc", "#fffbf2")
INDIGO = ramp("#282c54", "#363f6e", "#48578a", "#6076a8", "#8199c4", "#aabfdc", "#d8e4f2")
TEAL = ramp("#1b3f45", "#275a60", "#397b7b", "#549d95", "#7bbeae", "#aadbc8", "#daf5e4")
MUSTARD = ramp("#5f3722", "#8a5325", "#b6752b", "#d99c3b", "#f1c057", "#fcdd87", "#fff3c1")
IRON = ramp("#2b293a", "#3b384c", "#4f4c62", "#67647b", "#858298", "#aaa8b9", "#d6d5de")
STEEL = ramp("#3d4358", "#565f76", "#758096", "#97a3b4", "#b9c4cf", "#d9e1e6", "#f6f9f9")
BRASS = ramp("#52301f", "#7f4d22", "#ae722a", "#d79c38", "#f1c152", "#fbe187", "#fff7c8")
MOSSY = ramp("#2a4434", "#395c3e", "#4d7449", "#688f57", "#8cab69", "#b7ca8a", "#e3ebbb")
FOREST = ramp("#1d3a35", "#275040", "#366a4b", "#4c8858", "#6da769", "#9bc686", "#cfe5b2")
RUSSET = ramp("#4c2228", "#70332e", "#954936", "#b86441", "#d58453", "#ecab74", "#fbd4a4")
PLUM = ramp("#38203f", "#523057", "#714671", "#916190", "#b183aa", "#cfaac5", "#ebd3df")
SLATE = ramp("#2e3346", "#40485f", "#57627c", "#73809a", "#94a2b6", "#b9c5d2", "#e0e8ec")
LEATHER = ramp("#3c2628", "#58372f", "#784c38", "#9a6545", "#ba8356", "#d6a673", "#eecb9d")
FUR = ramp("#4e302a", "#6b4436", "#895b43", "#a57352", "#c08f67", "#d8b086", "#eed4ad")
PAPERLIT = ramp("#8c3f2f", "#ba633c", "#e08d4c", "#f7b466", "#fdd287", "#ffe7ab", "#fff7d8")
FIRE = ramp("#5a1c24", "#8f2c22", "#cf4a1e", "#f27a22", "#ffae3e", "#ffd86c", "#fff6c0")
STRAW = ramp("#5c4230", "#7f5f3c", "#a38049", "#c39f5a", "#dbbd74", "#eed898", "#fdf1c6")
ALE = ramp("#7c3a1a", "#a8561c", "#d07c24", "#ee9f34", "#fcc252", "#ffe08a", "#fff8dc")


# ------------------------------------------------------------------------------------------------------------ a body, told in its own terms

class Body(Vox):
    """A block of space with somebody in it who faces `way`: "front" us, "back" away from us, "east" or "west". Places are (r, f, z): r to our right as they face us, f forward, z up; the foot is at (0, 0, 0)."""
    def __init__(self, way="front", w=52, back=26, high=40, front=16):
        super().__init__(w, back, high, front); self.way = way; X, Y = self.X, self.Y
        self.R, self.U = {"front": (X, Y), "back": (-X, -Y), "east": (-Y, X), "west": (Y, -X)}[way]; self.side = way in ("east", "west")

    def at(self, r, f, z): return {"front": (r, f, z), "back": (-r, -f, z), "east": (f, -r, z), "west": (-f, r, z)}[self.way]

    def egg(self, r, f, z, a, b, c, p=2.0):
        """A ball so wide across, so deep forward, so high."""
        x, y, z = self.at(r, f, z); return self.ball(x, y, z, *((b, a) if self.side else (a, b)), c, p)

    def limb(self, points, r=2.0): return self.tube([(*self.at(*q[:3]), *q[3:]) for q in points], r)

    def loft(self, profile, grow=0.0, r=0.0, f=0.0, p=2.3):
        """Round in plan and of another width at every height: (height, how wide from its middle, how deep) from the foot up; `f` how far forward its middle is, a number or one to each height."""
        zs = np.array([q[0] for q in profile], float); a, b = (np.interp(self.Z, zs, [q[k] for q in profile]).astype(F) + grow for k in (1, 2)); fw = np.interp(self.Z, zs, f) if np.ndim(f) else f
        return (np.abs((self.R - r) / np.maximum(a, 1e-3)) ** p + np.abs((self.U - fw) / np.maximum(b, 1e-3)) ** p < 1) & (self.Z > zs[0] - grow * 0) & (self.Z < zs[-1] + grow)

    def block(self, r0, r1, f0, f1, z0, z1): return (self.R > r0) & (self.R < r1) & (self.U > f0) & (self.U < f1) & (self.Z > z0) & (self.Z < z1)


def told(v, fn):
    """A pattern told in the body's own terms (r, f, z, top), for a part's `tex`."""
    way = v.way
    def tex(x, y, z, top): r, f = {"front": (x, y), "back": (-x, -y), "east": (-y, x), "west": (y, -x)}[way]; return fn(r, f, z, top)
    return tex


stripes = lambda every=3.0, wide=1.0, much=1.2: lambda r, f, z, top: np.where(np.mod(z + 60, every) < wide, much, 0)
pleats = lambda every=2.6, much=0.9: lambda r, f, z, top: much * np.sin(np.arctan2(r, f + 0.01) * 16 / every)
checks = lambda a=3.0, much=0.9: lambda r, f, z, top: much * ((np.mod(r + 60, a) < 1) | (np.mod(z + 60, a) < 1))


# ------------------------------------------------------------------------------------------------------------ what one can do: where the feet, the seat and the hands are

# A pose: how high the hips are, how far the body leans forward, how far each foot is forward and off the ground, whether one sits; then the two hands, ours on the left and on the right, from the shoulder: (out, forward, down). Out is away from the body.
REST = ((0.6, 1.0, -6.6), (0.6, 1.0, -6.6))
POSES = dict(
    stand=dict(hands=REST),
    folded=dict(hands=((-3.6, 4.4, -4.6), (-3.6, 4.4, -4.8))),
    hips=dict(hands=((1.0, 1.4, -5.4), (1.0, 1.4, -5.4)), out=2.6),
    talk=dict(hands=((0.6, 1.0, -6.4), (2.6, 4.2, -2.2))),
    talk2=dict(hands=((2.2, 4.0, -2.6), (2.6, 4.0, -3.0))),
    point=dict(hands=((0.6, 1.0, -6.4), (4.6, 4.2, 0.4))),
    cheer=dict(hands=((0.6, 1.4, -6.2), (1.8, 2.4, 6.6)), hold=(None, "mug")),
    arms=dict(hands=((2.4, 1.0, 7.0), (2.4, 1.0, 7.0))),
    clap=dict(hands=((-3.8, 5.6, -1.8), (-3.8, 5.6, -1.8))),
    clap2=dict(hands=((-1.4, 5.4, -1.6), (-1.4, 5.4, -1.6))),
    wave=dict(hands=((0.6, 1.0, -6.6), (3.6, 1.6, 6.0))),
    wave2=dict(hands=((0.6, 1.0, -6.6), (1.8, 1.6, 6.6))),
    mug=dict(hands=((0.6, 1.0, -6.4), (-1.6, 5.4, -3.4)), hold=(None, "mug")),
    drink=dict(hands=((0.6, 1.0, -6.4), (-4.4, 5.4, 4.2)), hold=(None, "mug"), over=True),
    carry=dict(hands=((-0.4, 4.4, -2.6), (-0.4, 4.4, -2.6)), hold=(None, "tray"), over=True),
    lift=dict(hands=((0.6, 1.0, -6.4), (1.4, 1.4, 6.2)), hold=(None, "high tray"), over=True),
)


def lute_in_hand(v, who, q):
    """A lute across the chest, its neck to our right."""
    z = q["hip"] + 2.4; f = q["d"] + 0.8 + (1.2 if q["seat"] else 0); v.add(v.egg(-2.2, f, z, 4.9, 2.2, 4.1, 2.2), HONEY, soft=1.0, tone=0.5); v.add(v.egg(-1.4, f + 1.9, z + 0.6, 1.5, 0.9, 1.4), WALNUT, tone=-0.6); v.add(v.limb([(1.6, f + 0.6, z + 1.8, 1.05), (8.6, f - 0.2, z + 5.8, 0.95)]), WALNUT, tone=1.0); v.add(v.limb([(8.6, f - 0.2, z + 5.8, 1.35), (10.0, f - 1.0, z + 6.0, 1.2)]), OAKEN, tone=1.0)


OAKEN = ramp("#3a2523", "#54352b", "#714a35", "#906342", "#ae7f52", "#ca9c68", "#e6c18c")
POSES.update(
    strum=dict(hands=((-3.4, 7.4, -4.4), (3.6, 5.6, -0.6)), wear=(lute_in_hand,)),
    strum2=dict(hands=((-3.0, 7.2, -6.4), (2.2, 6.0, -1.4)), wear=(lute_in_hand,)),
)
WALK = (dict(feet=((3.2, 0.0), (-2.6, 0.6)), swing=2.2, bob=0.0), dict(feet=((0.6, 0.0), (0.4, 1.8)), swing=0.0, bob=1.0), dict(feet=((-2.6, 0.6), (3.2, 0.0)), swing=-2.2, bob=0.0), dict(feet=((0.4, 1.8), (0.6, 0.0)), swing=0.0, bob=1.0))


def platter(v, x, y, z):
    """A round tray with three mugs on it, foam on every one."""
    v.add(v.cyl(x, y, 8.2, z, z + 1.6, ry=5.4), WALNUT, soft=0.5, flat=True, tone=0.9)
    for dx, dy in ((-4.2, -1.4), (4.2, -1.4), (0, 2.0)): v.add(v.turned(x + dx, y + dy, [(z + 1.6, 2.1), (z + 5.6, 2.3)]), HONEY, soft=0.6, flat=True, tone=0.4, tex=lambda X, Y, Z, top: np.where(~top & (np.abs(Z - z - 3.4) < 0.6), -1.8, 0)); v.add(v.ball(x + dx, y + dy, z + 6.0, 2.3, 1.9, 1.4), CREAM, soft=0.8, tone=1.0)


def held(v, what, r, f, z, sd, t=0.0):
    """What a hand holds, at that hand."""
    if what == "mug":
        x, y, z = v.at(r + 0.2 * sd, f + 1.2, z - 0.6); v.add(v.turned(x, y, [(z - 1.6, 2.2), (z + 3.4, 2.4)]), HONEY, soft=0.6, flat=True, tex=lambda X, Y, Z, top: np.where(~top & (np.abs(Z - z - 0.6) < 0.6), -1.6, 0.3)); v.add(v.ball(x, y, z + 3.6, 2.3, 1.9, 1.3), CREAM, soft=0.8, tone=1.0)
    elif what == "tray":
        x, y, z = v.at(0, f + 2.4, z + 0.4); platter(v, x, y, z)
    elif what == "high tray": x, y, z = v.at(r + 0.6 * sd, f + 0.6, z + 1.4); platter(v, x, y, z)
    elif what == "bowl": x, y, z = v.at(r - 1.0 * sd, f + 1.4, z - 0.4); v.add(v.turned(x, y, [(z - 1, 1.8), (z + 1.6, 3.4)]), TEAL, soft=0.7, flat=True); v.add(v.cyl(x, y, 2.6, z + 1.2, z + 1.8), MUSTARD, flat=True)
    elif what == "spoon": x, y, z0 = v.at(r, f + 0.8, z); v.add(v.tube([(x, y, z0 - 1), (x - 0.8 * sd, y, z0 + 3.4)], 0.6), HONEY, tone=1.0)
    elif what == "ladle": a, b = v.at(r, f + 0.6, z), v.at(r - 1.0 * sd, f + 2.0, z - 5.5); v.add(v.tube([(a[0], a[1], a[2] + 3), b], 0.75), IRON, tone=1.6); v.add(v.ball(*b, 1.8, 1.6, 1.4), IRON, soft=0.6, tone=1.4)
    elif what == "cloth": x, y, z = v.at(r, f + 1.0, z - 1.2); v.add(v.ball(x, y, z, 3.0, 2.2, 1.6, 2.4), CREAM, soft=0.9, tone=0.5)
    elif what == "broom": a, b = v.at(r + 0.5 * sd, f + 1.2, z + 9), v.at(r + 0.8 * sd, f + 3.4, 3.4); v.add(v.tube([a, b], 0.8), HONEY, tone=0.9); x, y, z = v.at(r + 0.9 * sd, f + 3.8, 2.0); v.add(v.box(x - 3.2, x + 3.2, y - 1.4, y + 1.6, 0, 3.8), MUSTARD, tex=lambda X, Y, Z, top: np.where(np.mod(X + 60, 2) < 1, -1.3, 0.3) - 1.4 * (np.abs(Z - 3.0) < 0.5))
    elif what == "book": x, y, z = v.at(0, f + 1.8, z + 0.6); v.add(v.box(x - 4.4, x + 4.4, y - 2.4, y + 1.6, z, z + 1.4), LACQUER); v.add(v.box(x - 3.8, x + 3.8, y - 2.2, y + 1.2, z + 1.0, z + 2.0), CREAM, tone=0.8, tex=lambda X, Y, Z, top: np.where(np.abs(X - x) < 0.6, -2.0, np.where((np.mod(Y + 60, 2) < 1) & (np.abs(X - x) < 3.2), -1.2, 0)))
    elif what == "staff": a, b = v.at(r + 0.4 * sd, f + 1.0, 0.4), v.at(r + 0.2 * sd, f + 0.8, z + 15); v.add(v.tube([a, b], 0.85), WALNUT, tone=0.9); v.add(v.ball(b[0], b[1], b[2] + 1.2, 2.0, 1.8, 2.0), MUSTARD, soft=0.7, tone=0.4)
    elif what == "cards":
        for k in range(3): x, y, z0 = v.at(r - 2.4 * sd + 1.7 * k * sd, f + 1.4, z + 0.6); v.add(v.box(x - 1, x + 1, y - 0.6, y + 0.6, z0, z0 + 3.4), CREAM, tone=0.6 - 0.8 * (k % 2))
    elif what == "pipe": x, y, z0 = v.at(r - 0.6 * sd, f + 1.4, z + 0.8); v.add(v.tube([(x, y, z0), (x - 2.0 * sd, y - 1, z0 + 1.4)], 0.6), WALNUT, tone=0.3); v.add(v.ball(x, y, z0 + 0.4, 1.4, 1.2, 1.4), WALNUT, soft=0.6, tone=0.6)


def arm(v, who, sd, hand, sh, out=0.0, over=False):
    """An arm from its shoulder `sh` to a hand that is so far out, forward and up from it; the sleeve down to the wrist or rolled up over the elbow."""
    a = who["arm"]; r0, f0, z0 = sh; hr, hf, hz = r0 + sd * hand[0], f0 + hand[1], z0 + hand[2]; far = np.linalg.norm([hr - r0, hf - f0, hz - z0]); bend = np.sqrt(max(0.0, 8.6 ** 2 - far ** 2)) * 0.5
    er, ef, ez = (r0 + hr) / 2 + sd * (0.55 * bend + out), (f0 + hf) / 2 - 0.45 * bend, (z0 + hz) / 2 - 0.35 * bend + (0.6 * bend if hand[2] > 1 else 0); s = who["sleeve"]; w = a["w"]
    if a.get("rolled"): v.add(v.limb([(r0, f0, z0, w), (er, ef, ez, w - 0.1)]), s, soft=0.9, tone=0.35, tex=told(v, a["tex"]) if a.get("tex") else None); v.add(v.limb([(er, ef, ez, w - 0.45), (hr, hf, hz, w - 0.7)]), who["skin"], soft=0.9, tone=0.45); v.add(v.limb([(er, ef, ez, w + 0.1), (er + (hr - er) * 0.16, ef + (hf - ef) * 0.16, ez + (hz - ez) * 0.16, w + 0.1)]), s, soft=0.7, tone=0.9)
    else: v.add(v.limb([(r0, f0, z0, w), (er, ef, ez, w + 0.05), (hr, hf, hz, w - 0.35)]), s, soft=0.9, tone=0.35, tex=told(v, a["tex"]) if a.get("tex") else None); v.add(v.limb([(er + (hr - er) * 0.80, ef + (hf - ef) * 0.80, ez + (hz - ez) * 0.80, w - 0.1), (hr, hf, hz, w - 0.1)]), a.get("cuff", s), soft=0.6, tone=0.9)
    v.add(v.egg(hr, hf + 0.5, hz - 0.3, 1.5, 1.5, 1.5), a.get("glove", who["skin"]), soft=0.8, tone=0.5); return hr, hf, hz


def body(who, pose="stand", t=0.0, way="front", step=None, seat=False, hold=None):
    """
    Somebody without a head: (what is under the head, what is over it or None, where the head's chin is on the picture from the foot). `step` a step of the walk, `seat` how high they sit or False, `hold` what is in the hands on our left and on our right, instead of what the pose holds.
    """
    P = dict(POSES[pose]) if isinstance(pose, str) else dict(pose); hold = hold or P.get("hold", (None, None)); b = who["body"]; tall, wide = b.get("tall", 0.0), b.get("wide", 0.0); br = 0.35 + 0.35 * np.sin(t * 1.9 + who.get("beat", 0.0)); W = WALK[step % 4] if step is not None else None; up = W["bob"] if W else 0.0; lean = P.get("lean", 0.0)
    v = Body(way); hip = (seat if seat else 5.9 + tall * 0.4) + up; boots, legs = who["boots"], who["legs"]; dress = b.get("skirt")
    # legs and feet
    feet = W["feet"] if W else ((0.6, 0), (0.6, 0))
    for sd, (ff, fz) in zip((-1, 1), feet):
        x = sd * (2.5 + wide * 0.35)
        if seat:
            if not dress: v.add(v.limb([(x, 0.0, hip + 0.4, 2.5), (x * 1.12, 5.4, hip + 0.2, 2.4), (x * 1.12, 6.0, 2.4, 1.9)]), legs, soft=0.8, tone=0.1)
            v.add(v.egg(x * 1.12, 6.8, 1.3, 2.1, 2.9, 1.7), boots, soft=0.7, tone=0.2)
        else: v.add(v.limb([(x, 0.0, hip + 0.6, 2.2), (x, ff * 0.8, fz + 2.2, 1.9)]), legs, soft=0.7); v.add(v.egg(x, ff + 0.7, fz + 1.3, 2.05, 2.8, 1.75), boots, soft=0.7, tone=0.2); v.add(v.limb([(x, ff * 0.8, fz + 1.6, 2.1), (x, ff * 0.7 * 0.9, fz + 3.2, 2.15)]), boots, soft=0.6, tone=0.45)
    # the trunk: hips, waist, chest, shoulders, neck
    a, d = 5.3 + wide, 4.1 + 0.62 * wide; belly = b.get("belly", 0.0); chest = b.get("chest", 0.0); high = 8.2 + tall * 0.6; z = hip; shape = [(z - 0.8, a - 0.5, d - 0.4), (z + 1.2, a + 0.1 + belly * 0.7, d + belly), (z + 3.0, a - 0.1 + belly * 0.5, d + 0.1 + belly * 0.9 + br * 0.3), (z + 5.6, a + 0.5 + chest * 0.3, d + 0.3 + chest + br * 0.4), (z + high - 1.0, a - 0.3, d - 0.4), (z + high, a - 2.4, d - 1.6)]
    fw = [lean * (q[0] - z) / high + (0.35 * belly if 0 < q[0] - z < 4 else 0) for q in shape]; trunk = v.loft(shape, 0, 0, fw)
    if dress:
        k = dress; n = k.get("wide", 1.6); foot = 1.4 if not seat else 0.6; sk = [(foot, a + n, d + n * 0.9 + (2.6 if seat else 0)), ((foot + z) / 2 + 0.5, a + n * 0.62, d + n * 0.6 + (2.4 if seat else 0)), (z + 1.4, a + 0.1, d + 0.1)]; sway = 0.0 if not W else 0.8 * (1 if step % 4 == 0 else -1 if step % 4 == 2 else 0); v.add(v.loft(sk, 0, 0, [sway + (2.0 if seat else 0), sway * 0.5 + (1.6 if seat else 0), 0]), k["cloth"], soft=1.1, tone=k.get("tone", 0.0), tex=told(v, k.get("tex", pleats())))
        if k.get("hem") is not None: v.add(v.loft(sk, 0.12, 0, [sway + (2.0 if seat else 0), sway * 0.5, 0]) & (v.Z < foot + 1.4), k["hem"], soft=0.8, tone=0.5)
    v.add(trunk, who["cloth"], soft=1.2, tone=b.get("tone", 0.0), tex=told(v, b["tex"]) if b.get("tex") else None)
    for q in (*who.get("over", ()), *P.get("wear", ())): q(v, who, dict(shape=shape, fw=fw, hip=z, high=high, a=a, d=d, t=t, seat=seat, step=step, way=way, lean=lean))
    v.add(v.limb([(0, lean * 0.95, z + high - 1.0, 2.3), (0, lean * 1.05, z + high + 1.4, 2.1)]), who["skin"], soft=0.8, tone=-0.7)
    # arms: the far one first; what is before the face is kept for later
    top = z + high - 2.2; hands = P["hands"]; first = (-1, 1) if way != "west" else (1, -1); late = None; cast = None
    def one(v, sd):
        k = 0 if sd < 0 else 1; hd = hands[k]; hd = (hd[0], hd[1] + (W["swing"] * (1 if sd < 0 else -1) if W and not hold[k] and pose == "stand" else 0), hd[2]); q = arm(v, who, sd, hd, (sd * (a - 0.4), lean * 0.85, top), P.get("out", 0.0))
        if hold[k]: held(v, hold[k], *q, sd, t)
    for sd in first:
        if P.get("over") and sd > 0: continue
        one(v, sd)
    s = v.sheet(); s.glow = None
    if P.get("over"): o = Body(way); one(o, 1); late = o.sheet(cast=False); late.glow = None
    cx, cy, cz = v.at(0, lean * 1.1, z + high + 0.4); return s, late, (int(round(cx)), int(round(cy - cz)))


# ------------------------------------------------------------------------------------------------------------ what is worn over the trunk, each a function of the body it goes on

def vest(cloth, open_=2.0, tone=0.1, tex=None, low=-0.4):
    """A waistcoat, open down the front."""
    def on(v, who, q): v.add(v.loft(q["shape"], 0.35, 0, q["fw"]) & (v.Z > q["hip"] + low) & (v.Z < q["hip"] + q["high"] - 1.2) & ~((np.abs(v.R) < open_ + 0.10 * (v.Z - q["hip"])) & (v.U > 0)), cloth, soft=1.1, tone=tone, tex=told(v, tex) if tex else None)
    return on


def belt(cloth=LEATHER, buckle=BRASS, at=1.2, high=1.6):
    def on(v, who, q):
        z = q["hip"] + at; v.add(v.loft(q["shape"], 0.45, 0, q["fw"]) & (v.Z > z) & (v.Z < z + high), cloth, soft=0.8, tone=0.1)
        if buckle is not None: v.add(v.loft(q["shape"], 0.9, 0, q["fw"]) & (v.Z > z - 0.2) & (v.Z < z + high + 0.2) & (np.abs(v.R) < 1.1) & (v.U > 0), buckle, tone=1.2)
    return on


def apron(cloth=CREAM, bib=True, wide=4.0, long=1.8, tone=0.3):
    """An apron, tied behind: over the lap to the shins, a bib on the chest."""
    def on(v, who, q):
        z = q["hip"]; dress = who["body"].get("skirt"); n = (dress.get("wide", 1.6) if dress else 0.4) + 0.5; sh = [(long, q["a"] + n, q["d"] + n * 0.9 + (2.6 if q["seat"] else 0)), (z + 1.0, q["a"] + 0.4, q["d"] + 0.5 + who["body"].get("belly", 0))]; fw = [2.0 if q["seat"] else 0.2, 0.2]
        v.add(v.loft(sh, 0.3, 0, fw) & (np.abs(v.R) < wide + 0.8) & (v.U > 0.6), cloth, soft=1.1, tone=tone, tex=told(v, lambda r, f, z_, top: 0.5 * np.sin(r * 1.3)))
        if bib: v.add(v.loft(q["shape"], 0.5, 0, q["fw"]) & (np.abs(v.R) < wide - 1.0) & (v.U > 0) & (v.Z < z + q["high"] - 1.6), cloth, soft=1.0, tone=tone + 0.2)
        v.add(v.loft(q["shape"], 0.6, 0, q["fw"]) & (v.Z > z + 0.6) & (v.Z < z + 1.9), cloth, soft=0.7, tone=tone - 0.5); v.add(v.egg(-1.6, -q["d"] - 1.0, z + 1.4, 1.9, 1.0, 1.4) | v.egg(1.6, -q["d"] - 1.0, z + 1.4, 1.9, 1.0, 1.4), cloth, soft=0.6, tone=tone + 0.5)
    return on


def scarf(cloth=LACQUER, tail=0, tex=None):
    def on(v, who, q):
        z = q["hip"] + q["high"] - 0.9; v.add(v.loft([(z - 1.3, 3.9, 3.5), (z + 0.2, 4.1, 3.7), (z + 1.5, 3.2, 2.9)], 0, 0, q["lean"]), cloth, soft=1.0, tone=0.3, tex=told(v, tex) if tex else None)
        if tail: v.add(v.limb([(tail * 1.8, q["d"] + 0.2, z - 0.6, 1.5), (tail * 2.6, q["d"] + 0.9, z - 5.4, 1.3)]), cloth, soft=0.7, tone=0.5, tex=told(v, tex) if tex else None)
    return on


def cloak(cloth=FOREST, long=2.0, clasp=BRASS, tone=0.0, wide=1.6, tex=None):
    """A cloak off both shoulders, open before."""
    def on(v, who, q):
        z, H = q["hip"], q["high"]; back = 0.8; sh = [(long, q["a"] + 1.4 + wide, q["d"] + 0.6 + wide), (z + 2, q["a"] + 1.0 + wide * 0.4, q["d"] + 1.0), (z + H - 1.4, q["a"] + 0.9, q["d"] + 0.4), (z + H + 0.2, 3.6, 3.2)]; off = 0.0 if q["step"] is None else (-1.0 if q["step"] % 2 == 0 else -0.4)
        v.add(v.loft(sh, 0, 0, [-back + off, -back * 0.8, -0.3 + q["lean"] * 0.8, q["lean"]]) & ~((v.U > 0.4) & (np.abs(v.R) < 3.4 + 0.22 * np.maximum(z + H - 2 - v.Z, 0))), cloth, soft=1.2, tone=tone, tex=told(v, tex or (lambda r, f, z_, top: 0.7 * np.sin(np.arctan2(r, f) * 7))))
        if clasp is not None: v.add(v.egg(0, q["d"] + 0.4 + q["lean"], z + H - 1.0, 1.2, 0.9, 1.2), clasp, soft=0.5, tone=1.2)
    return on


def pauldrons(metal=STEEL):
    def on(v, who, q): [v.add(v.egg(s * (q["a"] + 0.2), q["lean"] * 0.8, q["hip"] + q["high"] - 1.6, 3.2, 3.0, 2.3), metal, soft=0.9, tone=0.4) for s in (-1, 1)]
    return on


def plate(metal=STEEL):
    """A breastplate, a ridge down its middle."""
    def on(v, who, q): v.add(v.loft(q["shape"], 0.5, 0, q["fw"]) & (v.Z > q["hip"] + 2.6) & (v.Z < q["hip"] + q["high"] - 1.0), metal, soft=1.0, tone=0.1, tex=told(v, lambda r, f, z, top: np.where((np.abs(r) < 0.6) & (f > 0), 1.2, 0)))
    return on


def strap(cloth=LEATHER, sd=1):
    """A strap from a shoulder to the other hip, and a bag at it."""
    def on(v, who, q): z, H = q["hip"], q["high"]; m = v.loft(q["shape"], 0.5, 0, q["fw"]) & (np.abs(v.R * sd * 0.95 - (v.Z - z - H * 0.42)) < 0.95); v.add(m, cloth, tone=0.0, soft=0.6); v.add(v.egg(-sd * (q["a"] + 0.9), 0.2, z + 0.2, 2.0, 2.8, 2.6, 2.6), cloth, soft=0.8, tone=0.3)
    return on


def collar(cloth=FUR, big=1.0):
    def on(v, who, q): z = q["hip"] + q["high"] - 1.4; v.add(v.loft([(z - 1.2, 4.4 + big, 3.9 + big), (z + 0.6, 4.6 + big, 4.0 + big), (z + 1.9, 3.4, 3.0)], 0, 0, q["lean"]), cloth, soft=0.9, tone=0.3, tex=told(v, lambda r, f, z_, top: 1.6 * (specks(np.round(r * 1.0).astype(int), np.round(f + z_ * 2).astype(int), 5) - 0.5)))
    return on


def pack(cloth=LEATHER, roll=LACQUER, more=None):
    """What a traveller has on their back."""
    def on(v, who, q):
        z = q["hip"]; v.add(v.egg(0, -q["d"] - 2.8, z + 3.6, 4.8, 3.2, 4.8, 2.8), cloth, soft=1.0, tone=0.1, tex=told(v, lambda r, f, z_, top: np.where(np.abs(np.abs(r) - 2.4) < 0.5, -1.2, 0)))
        if roll is not None: x = v.limb([(-5.4, -q["d"] - 2.6, z + 9.4, 1.9), (5.4, -q["d"] - 2.6, z + 9.4, 1.9)]); v.add(x, roll, soft=0.8, tone=0.3, tex=told(v, lambda r, f, z_, top: np.where(np.abs(np.abs(r) - 3) < 0.6, -1.8, 0)))
        for s in (-1, 1): v.add(v.loft(q["shape"], 0.5, 0, q["fw"]) & (np.abs(v.R - s * 3.4) < 0.8) & (v.Z > z + 2.6), cloth, tone=-0.3)
        if more: more(v, who, q)
    return on


def towel(cloth=CREAM, sd=1):
    """A cloth over a shoulder."""
    def on(v, who, q): z, H = q["hip"], q["high"]; v.add(v.loft(q["shape"], 1.0, 0, q["fw"]) & (np.abs(v.R - sd * (q["a"] - 1.9)) < 1.5) & (v.Z > z + 3.4) & (v.Z < z + H + 0.8), cloth, soft=0.8, tone=0.8, tex=told(v, lambda r, f, z_, top: np.where(np.abs(z_ - z - 4.4) < 0.5, -1.4, 0)))
    return on


def shawl(cloth=PLUM, tex=None):
    def on(v, who, q): z, H = q["hip"], q["high"]; v.add(v.loft([(z + 2.0, q["a"] + 0.7, q["d"] + 0.7), (z + H - 2.6, q["a"] + 1.7, q["d"] + 1.0), (z + H + 0.2, 3.6, 3.2)], 0, 0, q["lean"] * 0.8) & (v.Z > z + 3.0 + 0.62 * np.abs(v.R) * (v.U > 0) * -0.4), cloth, soft=1.1, tone=0.2, tex=told(v, tex or (lambda r, f, z_, top: 0.9 * (np.mod(r + z_ + 60, 4) < 1) - 0.3 * (np.mod(r - z_ + 60, 4) < 1))))
    return on


def braces(cloth=LACQUER, shirt=None):
    """Two straps over the shoulders; with `shirt`, overalls: the chest over the bib is of that."""
    def on(v, who, q):
        z, H = q["hip"], q["high"]; ring = v.loft(q["shape"], 0.35, 0, q["fw"])
        if shirt is not None: v.add(ring & (v.Z > z + 2.6) & ~((np.abs(v.R) < 3.4) & (v.Z < z + 5.6)), shirt, soft=1.1, tone=0.2)
        for s_ in (-1, 1): v.add(v.loft(q["shape"], 0.55, 0, q["fw"]) & (np.abs(v.R - s_ * (2.6 + 0.10 * (v.Z - z))) < 0.8) & (v.Z > z + (4.6 if shirt is not None else 0.8)), cloth, soft=0.6, tone=0.5)
    return on


def quiver(cloth=LACQUER):
    """Arrows on the back, their feathers over the left shoulder."""
    def on(v, who, q):
        z, d = q["hip"], q["d"]; a, b = (3.0, -d - 1.8, z - 0.5), (-2.6, -d - 1.8, z + 9.4); v.add(v.limb([(*a, 1.7), (*b, 2.0)]), cloth, soft=0.8, tone=0.2)
        for k in range(3): r = b[0] - 1.6 + 1.5 * k; v.add(v.limb([(r, b[1] + 0.4 * (k - 1), b[2]), (r - 1.6, b[1] + 0.4 * (k - 1), b[2] + 4.4)], 0.5), STRAW, tone=0.8); v.add(v.limb([(r - 1.2, b[1] + 0.4 * (k - 1), b[2] + 3.4), (r - 2.0, b[1] + 0.4 * (k - 1), b[2] + 5.8)], 0.95), CREAM, tone=0.8)
    return on


def sprouts():
    """What grows out of a seedswoman's basket."""
    def on(v, who, q):
        for k, (r, f, c, z) in enumerate(((-3.0, 0.4, MOSSY, 5.6), (0.4, -0.8, FOREST, 7.4), (3.2, 0.2, MOSSY, 5.0), (-1.2, 1.0, ROSE, 6.2), (2.0, 1.2, MUSTARD, 6.6))):
            b = (r, -q["d"] - 2.8 + f, q["hip"] + 8.2); v.add(v.limb([b, (r * 1.25, b[1], b[2] + z * 0.7)], 0.7), FOREST, tone=0.6); v.add(v.egg(r * 1.25, b[1], b[2] + z * 0.7 + 0.8, 2.0, 1.7, 1.6), c, soft=0.8, tone=0.7)
    return on


def lantern():
    """A lamp that swings from a pack."""
    def on(v, who, q): r, f, z = 5.4, -q["d"] - 3.4, q["hip"] + 6.6; v.add(v.limb([(1.0, f, z + 5.4), (r, f, z + 5.8)], 0.7), WALNUT, tone=0.6); x, y, z0 = v.at(r, f, z); v.add(v.box(x - 1.9, x + 1.9, y - 1.6, y + 1.6, z0 - 1.6, z0 + 2.6), PAPERLIT, tone=1.6); v.add(v.box(x - 2.3, x + 2.3, y - 2, y + 2, z0 + 2.4, z0 + 4.0), IRON, tone=0.6); v.add(v.box(x - 2.3, x + 2.3, y - 2, y + 2, z0 - 2.6, z0 - 1.4), IRON, tone=0.4)
    return on


def patches():
    """Pieces of every colour, sewn on."""
    def on(v, who, q):
        z = q["hip"]; C = (ROSE, MUSTARD, INDIGO, CREAM, LACQUER, MOSSY); ring = v.loft(q["shape"], 0.3, 0, q["fw"]) & (v.Z > z - 0.4); a = np.arctan2(v.R, v.U); i, j = np.floor((a + 3.3) / 0.75).astype(int), np.floor((v.Z - z) / 2.8).astype(int)
        for k, c in enumerate(C): v.add(ring & (np.mod(i * 5 + j * 3 + 7, 6) == k) & (np.mod(i + j, 4) != 3), c, soft=1.0, tone=0.2)
    return on


def scrolls():
    """Maps, rolled, that stick up out of a bag at the hip."""
    def on(v, who, q):
        for k, (dr, h_) in enumerate(((-0.6, 8.6), (1.2, 7.0), (0.2, 6.0))): v.add(v.limb([(q["a"] + 0.9 + dr, -0.8 + 1.1 * k, q["hip"] + 1.0), (q["a"] + 1.8 + dr, -1.4 + 1.1 * k, q["hip"] + h_)], 1.05), CREAM, soft=0.6, tone=0.7 - 0.5 * (k % 2))
    return on


def buttons(metal=BRASS):
    def on(v, who, q): ring = v.loft(q["shape"], 0.7, 0, q["fw"]) & (v.U > 0); [v.add(ring & (np.abs(v.R) < 0.9) & (np.abs(v.Z - q["hip"] - z) < 0.6), metal, tone=1.4) for z in (3.6, 5.6)]
    return on


def sash(cloth=LACQUER, sd=1):
    """A broad band from a shoulder to the other hip."""
    def on(v, who, q): z, H = q["hip"], q["high"]; v.add(v.loft(q["shape"], 0.5, 0, q["fw"]) & (np.abs(v.R * sd * 0.95 - (v.Z - z - H * 0.42)) < 2.0), cloth, tone=0.1, soft=0.9)
    return on


def beads(wood=WALNUT):
    def on(v, who, q): z = q["hip"] + q["high"]; [v.add(v.egg(3.4 * np.sin(a), q["d"] + 0.3 - 0.8 * abs(np.sin(a)), z - 1.0 - 3.4 * np.cos(a) ** 2, 0.85, 0.85, 0.85), wood, soft=0.4, tone=0.7) for a in np.linspace(-1.35, 1.35, 9)]
    return on


def posy():
    """A flower in a buttonhole."""
    def on(v, who, q): v.add(v.egg(-3.0, q["d"] + 0.4, q["hip"] + 5.8, 1.3, 1.0, 1.3), ROSE, tone=1.2); v.add(v.egg(-3.0, q["d"] + 1.2, q["hip"] + 5.8, 0.6, 0.6, 0.6), MUSTARD, tone=1.6)
    return on


def paint():
    """A painter's smock: a little of every picture."""
    def on(v, who, q): ring = v.loft(q["shape"], 0.25, 0, q["fw"]) & (v.U > 0); [v.add(ring & (np.hypot(v.R - r, v.Z - q["hip"] - z) < 0.9), c, tone=0.5) for r, z, c in ((-2.6, 5.0, TEAL), (1.6, 3.4, LACQUER), (3.0, 5.6, MUSTARD), (-0.6, 1.6, INDIGO), (-3.4, 2.0, MUSTARD))]
    return on


def chick():
    """A chick, asleep on a shoulder."""
    def on(v, who, q): r, z = -(q["a"] + 0.4), q["hip"] + q["high"] - 0.4; v.add(v.egg(r, 0.6, z + 1.6, 1.9, 1.9, 1.7), MUSTARD, soft=0.8, tone=1.0); v.add(v.egg(r + 0.3, 1.5, z + 3.4, 1.3, 1.2, 1.2), MUSTARD, soft=0.6, tone=1.4); v.add(v.egg(r + 0.3, 2.8, z + 3.2, 0.6, 0.7, 0.5), LACQUER, tone=1.6)
    return on


# ------------------------------------------------------------------------------------------------------------ the head

# Letters of a head: skin `h s S d` from light to dark, `n` the nose, `b` a cheek, `r` lips; hair `A B C D` and beard and brows `J K L M` from dark to light; a hat `P Q R T` and its band `U V W`; `w` white, `e` an eye (two pixels, one over the other), `x y z` three colours of their own. The chin's
# lowest row is the last; the picture's middle is its column 8.
def palette(who):
    s, a, b = who["skin"], who["hair"], who.get("beard", who["hair"]); mix = lambda p, q, k: p * (1 - k) + q * k; o = dict(h=s[5], s=s[4], S=s[3], d=s[1], n=mix(s[3], hexc("#e07858"), 0.30), b=mix(s[4], hexc("#e8705c"), 0.42), r=mix(s[1], hexc("#a83a3a"), 0.4), A=a[1], B=a[2], C=a[3], D=a[4], J=b[1], K=b[2], L=b[3], M=b[4], w=hexc("#fffaf0"), e=hexc("#33222e"), m=mix(s[1], hexc("#7a2430"), 0.55), o=hexc("#5c1a2a"), t=hexc("#fff2e0"))
    for c, k in zip("PQRT", (1, 2, 3, 4)): o[c] = who["hat"][k] if who.get("hat") is not None else a[k]
    for c, k in zip("UVW", (2, 3, 5)): o[c] = who["band"][k] if who.get("band") is not None else a[k]
    for c, k in who.get("more", {}).items(): o[c] = hexc(k) if isinstance(k, str) else k
    return o


def head(who, facing="front", eyes="open", mouth=None, tilt=0):
    """The head on its own, the middle of its chin at the origin. `facing` front, back, east or west; `eyes` open, shut, glad, wide or aside; `mouth` None as it is, talk, laugh, oh."""
    rows = who["head"][{"west": "side", "east": "side"}.get(facing, facing)] if facing != "back" or "back" in who["head"] else behind(who); n = len(rows); wide = max(map(len, rows)); mid = who["head"].get("mid", 8); chin = who["head"].get("chin", n - 1); s = Sheet(wide + 2, n, mid + 1, chin); c = palette(who); rows = [r.ljust(wide, ".") for r in rows]; g = [list(r) for r in rows]
    E = [(j, i) for j in range(n) for i in range(wide) if g[j][i] == "e"]; tops = [q for q in E if (q[0] - 1, q[1]) not in E]; skin = lambda j, i: next((g[j][k] for k in (i - 1, i + 1, i - 2, i + 2) if 0 <= k < wide and g[j][k] in "hsSb"), "s")
    for (j, i) in tops:
        if eyes == "shut": g[j][i] = skin(j, i)
        elif eyes == "glad":
            for k in (i - 1, i, i + 1):                                                                                                                # brows lift out of the way of a laughing eye
                for u in (j - 1, j - 2):
                    if facing == "front" and u > 0 and 0 <= k < wide and g[u][k] in "ABJKL" and g[u - 1][k] in "hsSb": g[u][k] = skin(u, k)
            g[j + 1][i] = skin(j + 1, i); [g[j + 1].__setitem__(k, "e") for k in (i - 1, i + 1) if 0 <= k < wide and g[j + 1][k] in "hsSbn" and facing == "front"]
        elif eyes == "wide" and j > 0 and g[j - 1][i] in "hsS": g[j - 1][i] = "w"
    M = [(j, i) for j in range(n) for i in range(wide) if g[j][i] == "m"]
    if mouth and M:
        j = max(q[0] for q in M); a, b = min(q[1] for q in M), max(q[1] for q in M)
        if mouth == "talk": [g[j].__setitem__(i, "o") for i in range(a, b + 1)]; [g[j + 1].__setitem__(i, "r") for i in range(a, b + 1) if j + 1 < n and g[j + 1][i] != "."]
        elif mouth == "laugh": [g[j].__setitem__(i, "t") for i in range(a, b + 1)]; [g[j + 1].__setitem__(i, "o") for i in range(a, b + 1) if j + 1 < n and g[j + 1][i] != "."]
        elif mouth == "oh": [g[j].__setitem__(i, "o") for i in range(a, b + 1)]
        elif mouth == "smile": [g[j - 1].__setitem__(i, "m") for i in (a - 1, b + 1) if 0 <= i < wide and g[j - 1][i] in "hsSbrJKLM"]
    for j in range(n):
        for i in range(wide):
            if g[j][i] != ".": s.put(i - mid, j - chin, c[g[j][i]])
    if facing == "west": o = Sheet(s.on.shape[1], n, s.on.shape[1] - 1 - s.ox, s.oy); o.on[:], o.rgb[:] = s.on[:, ::-1], s.rgb[:, ::-1]; s = o
    s.cast = s.glow = None; return s


def behind(who):
    """The back of a head, out of its front: the same outline turned over, round and lit from the upper left, with a few locks in it; a hat as it is; a bald crown where there is one; the nape under it."""
    H = who["head"]; wide = max(map(len, H["front"])); rows = [r.ljust(wide, ".")[::-1] for r in H["front"]]; n = len(rows); chin = H.get("chin", n - 1); nape = H.get("nape", chin - 2); hat = "PQRTUVWxyz"; on = [[c != "." and (c in hat and c not in H.get("facial", "") or j <= nape) for c in r] for j, r in enumerate(rows)]; top = min(j for j in range(n) if any(on[j][i] and rows[j][i] not in hat for i in range(wide))); out = [["."] * wide for _ in range(n)]; round_ = H.get("bald")
    for j in range(n):
        q = [i for i in range(wide) if on[j][i]]
        if not q: continue
        a, b = min(q), max(q); half = max(1.0, (b - a + 1) / 2)
        for i in q:
            if rows[j][i] in hat and rows[j][i] not in H.get("facial", ""): out[j][i] = rows[j][i]; continue
            u, v = (i + 0.5 - (a + b + 1) / 2) / half, (j - top) / max(1.0, nape - top); t = 2.45 - 1.05 * u - 1.5 * (v - 0.30) - 1.3 * (abs(u) > 0.88) - 0.9 * ((v > 0.45) & (min(abs(u + 0.42), abs(u - 0.10), abs(u - 0.58)) < 0.5 / half)); out[j][i] = "ABCD"[int(np.clip(round(t), 0, 3))]
            if round_ and ((i + 0.5 - (a + b + 1) / 2) / round_[0]) ** 2 + ((j - top - round_[1]) / round_[2]) ** 2 < 1: out[j][i] = "dSsh"[int(np.clip(round(2.6 - 1.1 * u - 1.2 * (v - 0.3)), 0, 3))]
    mid = wide // 2
    for j in range(nape + 1, chin): [out[j].__setitem__(i, "S" if j == nape + 1 else "s") for i in range(mid - 3, mid + 3) if out[j][i] == "."]
    return ["".join(r) for r in out]


# ------------------------------------------------------------------------------------------------------------ all of somebody

def over(under, s, x, y):
    """A sheet laid over another at a place told from its foot: one sheet, as large as both."""
    x0, y0 = min(-under.ox, x - s.ox), min(-under.oy, y - s.oy); x1, y1 = max(under.on.shape[1] - under.ox, x - s.ox + s.on.shape[1]), max(under.on.shape[0] - under.oy, y - s.oy + s.on.shape[0]); o = Sheet(x1 - x0, y1 - y0, -x0, -y0)
    for q, a, b in ((under, 0, 0), (s, x, y)): sl = (slice(b - q.oy - y0, b - q.oy - y0 + q.on.shape[0]), slice(a - q.ox - x0, a - q.ox - x0 + q.on.shape[1])); o.rgb[sl][q.on] = q.rgb[q.on]; o.on[sl] |= q.on
    c = getattr(under, "cast", None); o.cast = None
    if c is not None: k = np.zeros((max(o.on.shape[0], c.shape[0] + o.oy - under.oy), max(o.on.shape[1], c.shape[1] + o.ox - under.ox)), bool); k[o.oy - under.oy:o.oy - under.oy + c.shape[0], o.ox - under.ox:o.ox - under.ox + c.shape[1]] |= c; o.cast = k
    o.glow = getattr(under, "glow", None); return o


def figure(who, pose="stand", t=0.0, way="front", step=None, seat=False, looks=None, eyes="open", mouth=None, hold=None):
    """All of somebody, their foot at the origin: which way the body faces and, if it is not the same, which way they look."""
    s, late, (x, y) = body(who, pose, t, way, step, seat, hold); q = head(who, looks or way, eyes, mouth); dx = {"east": 1, "west": -1}.get(looks or way, 0); o = over(s, q, x + dx, y + 1); return over(o, late, 0, 0) if late is not None else o


# ------------------------------------------------------------------------------------------------------------ who they are

FOLK = []


def bather(who, t=0.0, looks=None, eyes="open", mouth=None):
    """Somebody in the tub, up to the chest in hot water: what one sees of them, its foot where the water closes over them."""
    b = {k: v for k, v in who["body"].items() if k in ("wide", "tall", "belly", "chest")}; bare = {**who, "cloth": who["skin"], "sleeve": who["skin"], "legs": who["skin"], "over": (), "body": b, "arm": dict(w=who["arm"]["w"])}; s = figure(bare, dict(hands=((3.0, 2.6, -2.4), (3.0, 2.6, -2.4))), t, looks=looks, eyes=eyes, mouth=mouth); cut = -int(round(9.4 + b.get("tall", 0) * 0.7)); o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy + cut); o.on[:], o.rgb[:] = s.on, s.rgb; o.on[s.oy + cut:] = False; o.cast = o.glow = None; return o


def one(name, **k): k["name"] = name; k.setdefault("over", ()); k.setdefault("beat", 1.7 * len(FOLK)); FOLK.append(k); return k


SKIRT = lambda cloth, wide=1.6, hem=None, tex=None: dict(cloth=cloth, wide=wide, hem=hem, **(dict(tex=tex) if tex else {}))

# Holger keeps the tavern: as broad as his door, a beard like a fire, a cloth over his shoulder.
one("Holger", skin=SKINS["rosy"], hair=HAIRS["ginger"], cloth=FOREST, sleeve=CREAM, legs=WALNUT, boots=LEATHER, arm=dict(w=2.7, rolled=True), body=dict(wide=2.4, belly=1.3, tall=1.0, chest=0.5), over=(apron(LEATHER, True, 5.2, 3.0, 0.5), towel(CREAM, 1)), head=dict(chin=13, bald=(4.6, 2.6, 3.4), front=[
    "......CCCC......",
    "....CCDDDCCB....",
    "...CDDhhhsCCB...",
    "..CCDhhhhsssCB..",
    "..CChhhhssssSB..",
    "..CshKKssKKsSA..",
    ".sCshhssssssSAS.",
    ".sSssessssesSAS.",
    ".sSbsesnnsesbAS.",
    "..LbsLnnnnLsbJ..",
    "..LLLLMnnMLLLK..",
    "..LMMMLLLLMMLK..",
    "..LLMLLmmLLMLJ..",
    "..KLLMMLLMMLKJ..",
    "...KLLMMMMLKJ...",
    "....KLLLLLKJ....",
    "......KKKJ......",
], side=[
    ".....CCCCC......",
    "...CCDDDDCCC....",
    "..CCDDDhhhhss...",
    ".BCCCDhhhhsssS..",
    ".BCCCChhhsssss..",
    ".ABCCCshssssss..",
    ".ABCCssSssKKKs..",
    ".AABCsSssssess..",
    "..ABBsSsssbesnn.",
    "..AKLLsssbbsnnn.",
    "...KLLLsLLMMMn..",
    "...KLMLLLMMMMM..",
    "...JKLMMLLLLmm..",
    "....KLLMMMLLLL..",
    "....JKLLMMMMLK..",
    ".....JKLLLLLK...",
    ".......JKKKK....",
]))

# Berit, his sister, cooks, and nobody comes into her kitchen with boots on.
one("Berit", skin=SKINS["rosy"], hair=HAIRS["ginger"], hat=LACQUER, cloth=INDIGO, sleeve=INDIGO, legs=WALNUT, boots=LEATHER, arm=dict(w=2.4, rolled=True), body=dict(wide=1.5, belly=0.7, chest=0.6, tall=-0.4, skirt=SKIRT(INDIGO, 1.8)), over=(apron(CREAM, True, 4.2, 2.6),), head=dict(front=[
    "......RR.RR.....",
    ".....QRRRRRQ....",
    "....RRTTRRRRQ...",
    "...RTTwRRRwRRQ..",
    "...RTRRRRRRRRQ..",
    "..RRRwRRwRRwRQP.",
    "..QCCBhsssBCCQP.",
    "..CChhhssssSCB..",
    "..CssKsssKssSB..",
    "..CssessssesSB..",
    "...bsesnnsesb...",
    "...bbssnnssbb...",
    "....sssmmssS....",
    ".....ssssSS.....",
], side=[
    "...RR...........",
    "..QRRQRRRR......",
    "...QRRTTTRRR....",
    "..QRRTTwRRRRR...",
    "..QRRRRRRRwRR...",
    "..PQRwRRRRRRRR..",
    "..PQQRRRQQCBhs..",
    "...BCCCCCBhhss..",
    "...BBCCsSssKKs..",
    "....BCsSSsssess.",
    "....ABsSsssbesn.",
    "......sssbbsssn.",
    "......Sssssmm...",
    ".......SSssss...",
]))

# Liv carries four mugs in each hand and knows what everybody drinks.
one("Liv", skin=SKINS["fair"], hair=HAIRS["straw"], cloth=CREAM, sleeve=CREAM, legs=CREAM, boots=LEATHER, arm=dict(w=2.0, rolled=True), body=dict(wide=-0.5, chest=0.3, skirt=SKIRT(RUSSET, 1.8, hem=CREAM)), over=(vest(RUSSET, 1.4, 0.2), apron(CREAM, False, 3.4, 4.2)), head=dict(chin=12, front=[
    ".....CCCCCC.....",
    "...CCDDDDDCCB...",
    "..CCDDDDDDCCCB..",
    "..CDDDCCDDDCCB..",
    ".CCDDCChCCDDCCB.",
    ".CCDChhhsCCDCCB.",
    ".CCCshhssssSCBB.",
    ".BCCsKssssKsCBA.",
    ".BCssessssesSBA.",
    "..CbsesnnsesbB..",
    "..BbbssnnssbbB..",
    "...CsssmmsssB...",
    "...CDssssssSA...",
    "..CDB.sSSS......",
    "..DCB...........",
    "..CDB...........",
    "...U............",
    "...C............",
], side=[
    "....CCCCCC......",
    "..CCDDDDDCCC....",
    ".CCDDDDDDDCCC...",
    ".CDDDDDDDCCCCC..",
    "BCDDDCCDDDCChh..",
    "BCCDDDCCCCChss..",
    "BCCCDDDCCBhsss..",
    "ABCCCCCsSssKKs..",
    "ABCCCCsSSsssess.",
    ".ABCCCsSsssbesn.",
    ".ABBCCssssbbssn.",
    "..ABCDCssssmm...",
    "..ABCDDBSsss....",
    "...ACDCB........",
    "....CDDB........",
    "....BCCB........",
    ".....U..........",
    ".....C..........",
], nape=11), band=LACQUER)

# Ebbe sings for his supper, and has a verse about everybody.
one("Ebbe", skin=SKINS["tan"], hair=HAIRS["black"], hat=TEAL, band=MUSTARD, cloth=MUSTARD, sleeve=MUSTARD, legs=PLUM, boots=LEATHER, arm=dict(w=2.0, cuff=CREAM), body=dict(wide=-0.6, tall=0.6), over=(vest(TEAL, 1.6, 0.2), belt(LEATHER, BRASS, 0.8, 1.4), scarf(LACQUER, 1)), more=dict(x="#df6651", y="#9a2f37"), head=dict(front=[
    "..........xx....",
    ".........xxy....",
    "....QRRRRxyQ....",
    "..QRRTTRRyRRQ...",
    ".QRRTTRRRRRRRQ..",
    ".PQRRRRRRRRRQQP.",
    "..UVVVVVVVVVVU..",
    "..BChhsssssSCB..",
    ".BCCsKKssKKsCBA.",
    ".BCssessssesSBA.",
    ".ABbsesnnsesbAB.",
    "..BbbssnnssbbA..",
    "...BsKKmmKKSA...",
    "....ssKssKsS....",
    "......KKKS......",
], side=[
    ".xx.............",
    "..xyx...........",
    "...xyQRRRRQ.....",
    "..QRyRTTRRRRQ...",
    ".QRRRTTRRRRRRQ..",
    ".PQRRRRRRRRRRRQ.",
    "..UVVVVVVVVVVVV.",
    ".BBCCCCCBhsss...",
    ".ABCBCCsSssKKs..",
    ".ABCCBsSSsssess.",
    "..ABCBsSsssbesn.",
    "..AABCssssbbssn.",
    "...ABBsssssKmm..",
    "......SssssKsK..",
    ".......SSssKKK..",
]))

# Old Knud has dug every tunnel there is, if one believes him, and sits on the same stool.
one("Knud", skin=SKINS["rosy"], hair=HAIRS["white"], hat=SLATE, cloth=LEATHER, sleeve=LEATHER, legs=SLATE, boots=WALNUT, arm=dict(w=2.1, cuff=LEATHER), body=dict(wide=0.2, belly=0.5, tall=-0.8, skirt=None), over=(vest(MOSSY, 1.8, 0.0), scarf(LACQUER, 0, stripes(2.2, 1.0, 1.3))), head=dict(chin=12, front=[
    "....QRRRRRQ.....",
    "..QRRTTRRRRRQ...",
    ".QRRTTRRRRRRRQ..",
    ".QRRRRRRRRRRRQP.",
    "PQQRRRRRRRRRQQPP",
    ".PPQQQQQQQQQPPP.",
    "..LshhssssssLK..",
    ".LMLLLLssLLLLLK.",
    ".LMssessssesSLK.",
    ".LMbsesnnsesbLK.",
    ".LMLbsnnnnsbLLK.",
    "..LMLssnnssLLK..",
    "..KLMLsmmsLLKJ..",
    "...KLLssssLKJ...",
    "....K......J....",
], side=[
    ".....QRRRRQ.....",
    "...QRRTTRRRRQ...",
    "..QRRTTRRRRRRQ..",
    "..QRRRRRRRRRRRQ.",
    "..PQQRRRRRRRRQQQ",
    "...PPPQQQQQPPPP.",
    "...KLLLsSsssss..",
    "...KLMLsSsLLLL..",
    "...JKLMLssssess.",
    "....KLMLLssbesnn",
    "....JKLMMLsbsnnn",
    ".....KLMMMLssnn.",
    ".....JKLLLLsmm..",
    "......JKKLKss...",
]))

# Signe stood guard for a prince who did not pay. Now one pays first.
one("Signe", skin=SKINS["brown"], hair=HAIRS["black"], cloth=LACQUER, sleeve=LACQUER, legs=SLATE, boots=WALNUT, arm=dict(w=2.2, cuff=STEEL, glove=LEATHER), body=dict(wide=0.7, tall=1.0, chest=0.4), over=(cloak(SLATE, 3.0, None), plate(STEEL), belt(LEATHER, BRASS, 1.0, 1.6), pauldrons(STEEL)), head=dict(front=[
    ".....CCCCC......",
    "...BCCDDCCCB....",
    "..BCCDDDCCCCB...",
    "..BCDDCCCCCCBA..",
    ".BCCDCCCCCCCCBA.",
    ".BCCCBhhsBCCCBA.",
    ".ABChhhhsssCCBA.",
    ".ABsKKKssKKKSBA.",
    ".ABssessssesSBA.",
    "..AsseSnnsesSA..",
    "..AsssSnnsSssA..",
    "...ssssmmsssS...",
    "....sssssSSS....",
    ".....SsssSS.....",
], side=[
    "....CCCCCC......",
    "..BCCDDDCCCC....",
    ".BCCDDDDDCCCC...",
    ".BCDDDDDCCCCCC..",
    "ABCCDDDCCCCCCC..",
    "ABCCCCCCCCBhss..",
    "ABBCCCCCCBhhsss.",
    ".ABBCCCsSssKKKs.",
    ".AABCCsSSssses..",
    "..AABBsSsssSesn.",
    "...AABsssssSssn.",
    "......sssssmm...",
    "......SSsssss...",
    ".......SSSss....",
]))


# Nils sees to the beasts in the yard, and talks to them more than to people.
one("Nils", skin=SKINS["fair"], hair=HAIRS["straw"], hat=STRAW, band=LACQUER, cloth=INDIGO, sleeve=CREAM, legs=INDIGO, boots=LEATHER, arm=dict(w=2.0, rolled=True), body=dict(wide=-0.3, tall=0.4), over=(braces(INDIGO, CREAM),), head=dict(mid=9, front=[
    ".....QRRRRRQ......",
    "....QRTTRRRRQ.....",
    "....RTTRRRRRQ.....",
    "....VVVVVVVVVU....",
    "..QRRTRRRRRRRRQ...",
    ".QRRTRRRRRRRRRRRQ.",
    "PQRRRRQQQQQQRRRRQP",
    ".PPQQCBhhsBCQQPPP.",
    "....BChhssssSB....",
    "....BsKKssKKsB....",
    "....ssessssesS....",
    "....bsesnnsesb....",
    "....sbssnnssbS....",
    ".....sssmmssS.....",
    "......ssssSS......",
], side=[
    "......QRRRRQ......",
    ".....QRTTRRRQ.....",
    ".....RTTRRRRQ.....",
    ".....VVVVVVVVU....",
    "...QRRTTRRRRRRQ...",
    ".QRRRTRRRRRRRRRRQ.",
    "PQQRRRRRQQQQRRRRQQ",
    ".PPQQCCCBhhsQQPPP.",
    "....BCCCChhsss....",
    "....BCCsSssKKs....",
    "....ABCsSSsssess..",
    ".....ABsSsssbesn..",
    "......ssssbbsssn..",
    ".......sssssmm....",
    "........SSsss.....",
]))

# Gudrun knits, wins at dice, and has been married to Frode for forty-one years.
one("Gudrun", skin=SKINS["fair"], hair=HAIRS["white"], cloth=SLATE, sleeve=PLUM, legs=SLATE, boots=WALNUT, arm=dict(w=2.0, cuff=PLUM), body=dict(wide=0.4, belly=0.5, tall=-1.4, skirt=SKIRT(SLATE, 1.8)), over=(shawl(PLUM),), more=dict(z="#a8743c"), head=dict(facial="z", front=[
    "......CDDC......",
    ".....CDDDCB.....",
    ".....BCCCCB.....",
    "...CCDDDDDCCB...",
    "..CDDDCCDDDCCB..",
    "..CDDCChhCDDCB..",
    "..CDChhhhssDCB..",
    "..CCshhssssSCB..",
    "..BssKKssKKsSB..",
    "..sSzzzsszzzSS..",
    "..szwewzzwewzS..",
    "..szwewnnwewzS..",
    "..bszzznnzzzsb..",
    "...bsssSSsssb...",
    "....ssSmmSsS....",
    ".....sssssS.....",
], side=[
    "....CDDC........",
    "...CDDDCB.......",
    "...BCCCCB.......",
    "..CCDDDDDCC.....",
    ".CDDDDDDDDCCC...",
    ".CDDDDDDDCCChh..",
    ".CCDDDDDCCChhs..",
    ".BCCCDDCCChhsss.",
    ".ABCCCCsSssKKs..",
    "..ABBCsSSsszzz..",
    "...ABBsSzzzwewz.",
    "....ABsSsszwewn.",
    "......sssbbzzzn.",
    "......ssssbsSs..",
    "......SsssSmm...",
    ".......SSsss....",
], back=[
    "......CDDC......",
    ".....CDDDCB.....",
    ".....CDDCCB.....",
    ".....BCCCBA.....",
    "...CDCBBBCDCB...",
    "..CDDDCCCDCCCB..",
    "..CDDCDCCDCCCB..",
    "..DDCCDCCCDCCB..",
    "..DDCCDCCCDCCBA.",
    "..CDCCDCCCDCBBA.",
    "..CCCDCCCDCCBA..",
    "..BCCCCCCCCBBA..",
    "...BBCCBCBBAA...",
    ".....BBBABA.....",
    "......ssSS......",
    ".....sssSSS.....",
]))

# Frode has lost at dice for forty-one years, and says he lets her.
one("Frode", skin=SKINS["rosy"], hair=HAIRS["white"], cloth=CREAM, sleeve=CREAM, legs=RUSSET, boots=WALNUT, arm=dict(w=2.2, cuff=CREAM), body=dict(wide=1.1, belly=1.2, tall=-0.8), over=(braces(LACQUER, None), belt(LEATHER, BRASS, 0.6, 1.4)), head=dict(bald=(6.6, 4.0, 6.0), front=[
    "......ssss......",
    "....sshhsssS....",
    "...shhhhhsssS...",
    "..sshhhhsssssS..",
    "..shhhhssssssS..",
    "..sshhsssssssS..",
    ".LsLLLssssLLLSK.",
    ".MsssessssesSSK.",
    ".LsbsesnnsesbSK.",
    "..sbbsnnnnsbbS..",
    "..sMMLLnnLLMMK..",
    "..MMMMLLLLMMMK..",
    "..LMLssmmssLLK..",
    "...sssssssssS...",
    "....sssssSSS....",
], side=[
    ".....sssss......",
    "...sshhhssss....",
    "..sshhhhhsssS...",
    ".sshhhhhsssssS..",
    ".sshhhhssssssS..",
    ".SsshhsssssssS..",
    ".KLLssssSsLLLs..",
    ".KLMLsSSssssess.",
    "..KLLsSssssbesn.",
    "...Sssssbbssnnn.",
    "...SssssssMMMMn.",
    "....SsssssLMMMM.",
    ".....SssssLLmm..",
    "......SSssssss..",
    ".......SSSSs....",
]))

# Rune says little. An arrow of his has never needed a second.
one("Rune", skin=SKINS["tan"], hair=HAIRS["black"], hat=FOREST, cloth=LEATHER, sleeve=MOSSY, legs=WALNUT, boots=LEATHER, arm=dict(w=2.0, cuff=LEATHER, glove=LEATHER), body=dict(wide=-0.5, tall=1.0), over=(quiver(), cloak(FOREST, 3.2, BRASS), belt(WALNUT, BRASS, 0.8, 1.5)), head=dict(front=[
    "......QRRQ......",
    "....QRRTRRRQ....",
    "...QRRTTRRRRQ...",
    "..QRRTTRRRRRRQ..",
    "..QRTTRQQQRRRQ..",
    ".QRRTQPPPPQRRRQ.",
    ".QRRQCCBCCCQRRQ.",
    ".QRQCChCCsCCQRP.",
    ".QRQsKKssKKSQRP.",
    ".QRQsessssesQRP.",
    ".PQQsesnnsesQQP.",
    "..PQQssnnssQQP..",
    "...PQssmmsSQP...",
    "....QQssSSQP....",
    ".....PQQQQP.....",
], side=[
    "......QRRRQ.....",
    "....QRRTTRRQ....",
    "...QRRTTTRRRQ...",
    "..QRRTTTRRRRRQ..",
    "..QRRTTRRRRRRQ..",
    ".QRRRTRRRRRQPP..",
    ".QRRRRRRRRQPCCB.",
    ".QRRRRRRRQPCCss.",
    ".PQRRRRRRQPsKKs.",
    ".PQRRRRRRQPsesS.",
    "..PQRRRRRQPbesn.",
    "...PQRRRRRQPssn.",
    "....PQRRRRQsmm..",
    ".....PQQRRQQss..",
    ".......PPQQP....",
], back=[
    "......QRRQ......",
    "....QRRRTRRQ....",
    "...QRRTTTRRRQ...",
    "..QRRTTTRRRRRQ..",
    "..QRTTTRRRRRRQ..",
    ".QRRTTTRRRRRRQP.",
    ".QRRTTRRRRRRRQP.",
    ".QRRTTRRRRRRRQP.",
    ".QRRTRRRRRRRRQP.",
    ".PQRTRRRRRRRQQP.",
    ".PQRRRRRRRRRQP..",
    "..PQRRRRRRRQQP..",
    "...PQQRRRRQQP...",
    "....PPQQQQPP....",
    ".....PPPPPP.....",
]))

# Dagny can smell iron through ten feet of rock, and hums while she digs.
one("Dagny", skin=SKINS["fair"], hair=HAIRS["russet"], hat=LEATHER, band=WALNUT, cloth=MUSTARD, sleeve=MUSTARD, legs=SLATE, boots=LEATHER, arm=dict(w=2.4, rolled=True), body=dict(wide=1.2, tall=-1.0, chest=0.4), over=(vest(LEATHER, 1.8, 0.0), belt(WALNUT, BRASS, 0.8, 1.8)), more=dict(z="#ffe27a", x="#f79a34"), head=dict(front=[
    ".......zz.......",
    ".......xz.......",
    ".......ww.......",
    ".....QRwwRQ.....",
    "...QRRTRRRRQ....",
    "..QRRTTRRRRRQ...",
    "..QRRRRRRRRRQP..",
    ".UVVVVVVVVVVVUU.",
    "..BCChsssSCCBA..",
    "..CCsKKssKKsCB..",
    "..CssessssesSB..",
    "..BbsesnnsesbB..",
    "..BsbssnnssbsA..",
    "...CsssmmsssB...",
    "....CsssssSB....",
], side=[
    "..........z.....",
    "..........zx....",
    "..........w.....",
    ".....QRRRRwQ....",
    "...QRRTTRRRRQ...",
    "..QRRTTRRRRRRQ..",
    "..QRRRRRRRRRRQ..",
    "..UVVVVVVVVVVVVU",
    "..BCCCCCCBhss...",
    "..BCCCCsSssKKs..",
    "..ABCCsSSsssess.",
    "...ABCsSsssbesn.",
    "...ABBssssbbssn.",
    "....ABsssssmm...",
    "......SSssss....",
]))

# Villads was sent away from the school of magic, twice. It was only a small fire.
one("Villads", skin=SKINS["fair"], hair=HAIRS["grey"], hat=PLUM, band=MUSTARD, cloth=PLUM, sleeve=PLUM, legs=PLUM, boots=WALNUT, arm=dict(w=2.3, cuff=MUSTARD), body=dict(wide=-0.2, tall=0.8, skirt=SKIRT(PLUM, 1.5, hem=MUSTARD)), over=(belt(MUSTARD, None, 0.8, 1.4),), more=dict(y="#d99c3b", z="#4e4958"), head=dict(chin=17, facial="z", front=[
    "..........QQ....",
    ".........QRQ....",
    "........QRRQ....",
    ".......QRTRQ....",
    "......QRTRRQ....",
    ".....QRTTRyRQ...",
    "....QRRTRRRRQ...",
    "....UVVVVVVVU...",
    ".PQRRRTRRRRRRQP.",
    "PQQRRRRRRRRRRQQP",
    ".PPPQQQQQQQQPPP.",
    "..KshhssssssSK..",
    "..LLLKssssKLLL..",
    "..LssessssesSK..",
    "..LbsesnnsesbK..",
    "..LLbssnnssbLK..",
    "..LMLLLMMLLLLK..",
    "..KLMMLmmLMLLJ..",
    "...LMMMMMMMLK...",
    "...KLMMMMMLLJ...",
    "....LLMMMLLK....",
    ".....KLMLKJ.....",
    "......zKz.......",
], side=[
    "..QQ............",
    "..QRQ...........",
    "...QRRQ.........",
    "....QRTRQ.......",
    "....QRRTRQ......",
    ".....QRTTRQ.....",
    "....QRRTRRRQ....",
    "....UVVVVVVVU...",
    "..PQRRTTRRRRRQ..",
    ".PQQRRRRRRRRRQQP",
    "..PPPQQQQQQQPPP.",
    "....LKssSsssss..",
    "....LLKsSssLLL..",
    "....KLLsSsssess.",
    "....KLLLsssbesn.",
    ".....KLLLssssnn.",
    ".....KLLMLLMMMn.",
    ".....JKLMMMLmmL.",
    "......KLLMMMMML.",
    "......JKLLMMMLK.",
    ".......JKLMMLK..",
    "........JKLLK...",
    "..........zK....",
]))

# Freja walks where somebody hurts, and is paid in soup as often as in coin.
one("Freja", skin=SKINS["deep"], hair=HAIRS["black"], hat=CREAM, band=MUSTARD, cloth=TEAL, sleeve=TEAL, legs=CREAM, boots=LEATHER, arm=dict(w=2.1, cuff=CREAM), body=dict(wide=-0.2, tall=0.6, skirt=SKIRT(TEAL, 1.6, hem=CREAM)), over=(belt(CREAM, None, 0.8, 1.6), strap(LEATHER, 1)), head=dict(chin=13, front=[
    ".....QRRRRQ.....",
    "...QRRTTRRRQ....",
    "..QRRTTRRRRRQ...",
    "..RRTTRRQRRRRQ..",
    ".QRRTRRQRRRRRQ..",
    ".QRRRRQRRRRRRQP.",
    ".UVVVVWVVVVVVUU.",
    "..QshhsssssSQP..",
    "..QsKKssssKKQP..",
    "..QssessssesSP..",
    "..PssesnnsesSP..",
    "...sssSnnSssS...",
    "...QsssmmsssP...",
    "..QRQsssssSQP...",
    "..QRQ.sSSS......",
    "..QRP...........",
], side=[
    "....QRRRRRQ.....",
    "..QRRTTTRRRRQ...",
    ".QRRTTTRRRRRRQ..",
    ".QRTTRRRRRRRRQ..",
    "QRRTRRRRQRRRRRQ.",
    "QRRRRRRQRRRRRRQ.",
    "UVVVVVVVVVVVVWV.",
    "PQRRRRRQshhsss..",
    ".PQRRRQsSssKKs..",
    ".PQRRRQsSsssess.",
    "..PQRRQsSssSesn.",
    "..PQRRQssssssSn.",
    "..QRRQ.Sssssmm..",
    "..QRQ...SSssss..",
    "..QRQ...........",
    "..QP............",
], back=[
    ".....QRRRRQ.....",
    "...QRRRTTRRQ....",
    "..QRRRTTRRRRQ...",
    ".QRRRTTRRQRRRQ..",
    ".QRRTTRRQRRRRQ..",
    ".QRRTRRQRRRRRRP.",
    ".UVVVVVVVVVVVUU.",
    ".PQRRTRRRRRRRQP.",
    ".PQRTRRRRRRRQQP.",
    "..QRTRRRQRRRQP..",
    "..PQRRRRRQRQQP..",
    "...PQRRRRRQQP...",
    "....PQRTRQQP....",
    ".....QRTRQ......",
    ".....QRTRQ......",
    "......QRP.......",
]))

# Ulf is the biggest man anybody has seen, and afraid of spiders.
one("Ulf", skin=SKINS["tan"], hair=HAIRS["russet"], cloth=SLATE, sleeve=SKINS["tan"], legs=WALNUT, boots=FUR, arm=dict(w=2.9, cuff=LEATHER), body=dict(wide=3.0, tall=2.6, chest=1.0, belly=0.4), over=(belt(LEATHER, BRASS, 1.2, 2.2), collar(FUR, 1.4), chick()), head=dict(front=[
    "......BCCB......",
    "....BCssssCB....",
    "...BshhhsssCB...",
    "..BshhhhssssSB..",
    "..BshhhsssssSB..",
    "..sshhsssssssS..",
    ".sssKKKssKKKsSS.",
    ".sSssessssesSSS.",
    ".ssbsesnnsesbSS.",
    "..ssssnnnnsssS..",
    "..KLLLLnnLLLLK..",
    "..KLLLLLLLLLLK..",
    "..JKLLLmmLLLKJ..",
    "...KLLLLLLLLK...",
    "....JKLLLLKJ....",
], side=[
    ".....BCCCB......",
    "...BCssssssC....",
    "..BCshhhsssssS..",
    ".BCshhhhssssssS.",
    ".BCshhhsssssssS.",
    ".BSsshssssssssS.",
    "..BSssssSssKKKs.",
    "..SSsssSSsssess.",
    "..SSssssSsssbesn",
    "...Sssssssssssnn",
    "...KLssssKLLLLn.",
    "...JKLLLLLLLLLL.",
    "....JKLLLLLLLmm.",
    ".....JKLLLLLLLK.",
    ".......JJKKKKJ..",
], bald=(6.0, 5.0, 6.0)))


# Pernille sells seeds, cuttings and good advice, and gives the last one away.
one("Pernille", skin=SKINS["brown"], hair=HAIRS["chestnut"], hat=STRAW, band=ROSE, cloth=CREAM, sleeve=CREAM, legs=CREAM, boots=LEATHER, arm=dict(w=2.0, cuff=ROSE), body=dict(wide=0.4, belly=0.3, tall=-0.4, skirt=SKIRT(ROSE, 2.0, hem=CREAM)), over=(vest(MOSSY, 1.2, 0.2), pack(STRAW, None, sprouts())), more=dict(x="#ef7f96", y="#ffd95a"), head=dict(mid=9, front=[
    ".......RRRR.......",
    ".....QRTTRRRQ.....",
    "....xRTTRRRRyQ....",
    "...xwxVVVVVywyU...",
    ".QRRxTRRRRRRyRRRQ.",
    "QRRTTRRRRRRRRRRRRQ",
    "PQRRRRQQQQQQQRRRQP",
    ".PPQCCBhhhsBCCQPP.",
    "..BCCChhssssCCBB..",
    "..BCBsKKssKKsBCB..",
    "..CBsSessssesSBC..",
    "..BCbsesnnsesbCB..",
    "..ABCsssnnsssCBA..",
    "...ABssmmmmssBA...",
    "......ssssSS......",
], side=[
    ".......RRRRR......",
    "......QRTTRRRQ....",
    ".....xRTTRRRRQ....",
    "....xwxVVVVVVVU...",
    "..QRRxTRRRRRRRRQ..",
    ".QRRTTRRRRRRRRRRRQ",
    ".PQRRRRRQQQQQRRRQP",
    "..PPQCCCCBhhsQQPP.",
    "...BCCCCCChhss....",
    "...BCBCCsSssKKs...",
    "...CBCCsSSsssess..",
    "...BCBBsSsssbesn..",
    "...ABCBssssbbssn..",
    "....ABBssssssmm...",
    "......ABSSssss....",
]))

# Mikkel makes lamps, and has never been seen without soot on his nose.
one("Mikkel", skin=SKINS["fair"], hair=HAIRS["chestnut"], hat=MUSTARD, band=MUSTARD, cloth=RUSSET, sleeve=RUSSET, legs=SLATE, boots=WALNUT, arm=dict(w=2.2, cuff=MUSTARD), body=dict(wide=0.2, tall=-0.6, belly=0.3), over=(pack(LEATHER, INDIGO, lantern()), scarf(INDIGO), belt(WALNUT, BRASS, 0.8, 1.4)), more=dict(x="#fbf1dc", z="#8d6a62"), head=dict(facial="z", front=[
    ".......xx.......",
    ".....QRxxRQ.....",
    "....QRTTRRRQ....",
    "...QRTRTRRRRQ...",
    "...QRTRTRQRRQ...",
    "..UVWVWVWVWVVU..",
    "..UVWVWVWVWVVU..",
    "..BCshhssssSCB..",
    "...BsKKssKKsB...",
    "...sSessssesSS..",
    "...szesnnsesbS..",
    "...zzssnnssbSS..",
    "....dSSmmSSd....",
    ".....dSSSSd.....",
], side=[
    ".......xx.......",
    "......QxxRQ.....",
    "....QRTTRRRQ....",
    "...QRTRTRRRRQ...",
    "...QRTRTRQRRQ...",
    "..UVWVWVWVWVWV..",
    "..UVWVWVWVWVWV..",
    "..BCCCCCBhsss...",
    "..ABCCsSssKKs...",
    "...ABCsSSsssess.",
    "....ABsSsszbesn.",
    "....dSSsszbbssn.",
    ".....dSdSSSSmm..",
    "......ddSdSSd...",
]))

# Yrsa sews, and wears whatever was left over.
one("Yrsa", skin=SKINS["tan"], hair=HAIRS["plum"], cloth=TEAL, sleeve=ROSE, legs=INDIGO, boots=LEATHER, arm=dict(w=2.2, cuff=MUSTARD), body=dict(wide=0.1, tall=0.2, skirt=SKIRT(INDIGO, 1.7, hem=MUSTARD)), over=(patches(), belt(MUSTARD, None, 0.8, 1.6)), more=dict(z="#f1c152"), head=dict(facial="z", front=[
    ".....CCCCCC.....",
    "...CCDDDDCCB....",
    "..CCDDDDDCCCB...",
    "..CDDDDDCCCCCB..",
    ".CCDDDDCCCCCCBA.",
    ".CDDDDCCCCCCCBA.",
    ".CDDCCCCCCCBCBA.",
    ".CCBBBBBBBBBBBA.",
    ".CCshhssssssSBA.",
    ".CCssessssesSBA.",
    ".BCbsesnnsesbAA.",
    ".BCsssnnssssSAA.",
    ".zBAsssmmsssAAz.",
    "..BA.ssssSS.AA..",
], side=[
    "....CCCCCC......",
    "..CCDDDDDCCC....",
    ".CCDDDDDDCCCC...",
    ".CDDDDDDCCCCCB..",
    "CCDDDDDCCCCCCCB.",
    "CDDDDDCCCCCCCCB.",
    "CDDDDCCCCCCCCCB.",
    "CCDDCCCCCBBBBBB.",
    "BCCCCCCCBshhss..",
    "BCCCCCCBsSssesS.",
    "ABCCCCCBsSsbesn.",
    "ABBCCCCBssbbssn.",
    ".ABBCCBzsssssmm.",
    "..AABBA.SSsss...",
], nape=12))

# Bo draws maps of places he has not dared to go.
one("Bo", skin=SKINS["rosy"], hair=HAIRS["chestnut"], cloth=SLATE, sleeve=SLATE, legs=LEATHER, boots=WALNUT, arm=dict(w=2.0, cuff=CREAM), body=dict(wide=-0.7, tall=1.0), over=(vest(MUSTARD, 1.4, 0.0), strap(LEATHER, -1), scrolls()), more=dict(z="#6a4a3c"), head=dict(facial="z", front=[
    ".....CCCCC......",
    "...BCCDDDCCB....",
    "..BCCDDDCCCCB...",
    "..CCDDBCCCCCBA..",
    ".BCCDBhhBCCCCBA.",
    ".BCCBhhhssBCCBA.",
    ".ABBshhssssSBBA.",
    ".ABsKKssssKKSBA.",
    "..AszzzsszzzSA..",
    "..szwewzzwewzS..",
    "..szwewnnwewzS..",
    "..sszzznnzzzsS..",
    "...ssssnnnssS...",
    "....sssmmssS....",
    ".....sssSSS.....",
], side=[
    "....CCCCCC......",
    "..BCCDDDDCCC....",
    ".BCCDDDDDDCCCB..",
    ".BCDDDDDCCCCCB..",
    "ABCDDDDCCCCBBhs.",
    "ABCCCCCCCCBhhss.",
    ".ABCCCCCBshhsss.",
    ".ABBCCCsSssKKss.",
    "..AABBsSSsszzz..",
    "...ABBsSzzzwewz.",
    "....ABsSsszwewnn",
    "......sssbbzzznn",
    "......sssssssnn.",
    "......SsssSsmm..",
    ".......SSSsss...",
]))

# Torben buys what others dig up, and polishes it on his sleeve.
one("Torben", skin=SKINS["fair"], hair=HAIRS["black"], cloth=PLUM, sleeve=PLUM, legs=SLATE, boots=WALNUT, arm=dict(w=2.4, cuff=FUR), body=dict(wide=1.9, belly=1.5, tall=0.2), over=(belt(LEATHER, BRASS, 1.0, 1.6), buttons(BRASS), collar(FUR, 0.8)), more=dict(z="#f1c152"), head=dict(facial="z", front=[
    ".....CCCCCC.....",
    "...CCDDDDCCB....",
    "..CCDDDDDCCCB...",
    "..CDDDDCCCCCCB..",
    "..CDDCCCCCCBCB..",
    "..CCCChhhsssBB..",
    "..BCshhhssssSB..",
    "..BsKKKsszzzsB..",
    "..sssesszwewzS..",
    "..bssesnzwewzS..",
    "..bbssnnszzzbz..",
    "..KsLLLnnLLLsK..",
    "..LKKLLLLLLKKL..",
    "....sssmmssS....",
    "....ssssssSS....",
], side=[
    "....CCCCCC......",
    "..CCDDDDDCCC....",
    ".CCDDDDDDCCCCB..",
    ".CDDDDDCCCCCCCB.",
    ".CDDDCCCCCCBhss.",
    ".BCCCCCCCBhhhss.",
    ".BBCCCCCsshhsss.",
    ".ABBCCCsSssKKss.",
    "..ABBCsSSsssess.",
    "..ABBCsSsssbesn.",
    "...ABBssssbbssnn",
    "....SsssssLLLnn.",
    "....SssssKLLLLLK",
    ".....SsssssSmm..",
    "......SSSssss...",
]))

# Odd has one of everything, and will not say where he got it.
one("Odd", skin=SKINS["tan"], hair=HAIRS["grey"], hat=INDIGO, band=LACQUER, cloth=LACQUER, sleeve=TEAL, legs=SLATE, boots=WALNUT, arm=dict(w=2.0, cuff=MUSTARD), body=dict(wide=-0.4, tall=1.6), over=(cloak(TEAL, 2.6, None, 0.0, 0.8), vest(MUSTARD, 1.0, -0.2), pack(LACQUER, MUSTARD)), more=dict(z="#33222e"), head=dict(chin=14, facial="z", front=[
    "....QRRRRRQ.....",
    "....RTTRRRQ.....",
    "....RTTRRRQ.....",
    "....RTTRRRQ.....",
    "....VVWVVVU.....",
    ".QRRRTTRRRRRRQ..",
    "PQRRRRRRRRRRRRQP",
    "..PBCshhsssCBP..",
    "..BCsKKsszzzzz..",
    "..BCssesszzzSz..",
    "..BbsesnnzzzbB..",
    "..AbbssnnsssbA..",
    "...ssmmmmmsSS...",
    "....sssKKssS....",
    ".....ssKKSS.....",
    "......KLLK......",
    ".......KK.......",
], side=[
    ".....QRRRRQ.....",
    ".....RTTRRQ.....",
    ".....RTTRRQ.....",
    ".....RTTRRQ.....",
    ".....VVVWVU.....",
    "..QRRRTTRRRRRQ..",
    ".PQRRRRRRRRRRRQP",
    "...PBCCCBhhssP..",
    "...ABCCsSssKKs..",
    "...ABCsSSsssess.",
    "....ABsSsssbesn.",
    "......sssbbbssnn",
    "......Sssssmmm..",
    ".......SssssK...",
    "........SSssKK..",
    "...........KLK..",
    "............K...",
]))

# Agnete is a doctor of mushrooms, and carries one in her hair, to be sure of it.
one("Agnete", skin=SKINS["rosy"], hair=HAIRS["grey"], cloth=MOSSY, sleeve=MOSSY, legs=LEATHER, boots=LEATHER, arm=dict(w=2.1, cuff=CREAM), body=dict(wide=0.5, belly=0.4, tall=-0.6, skirt=SKIRT(MOSSY, 1.6, hem=LEATHER)), over=(strap(LEATHER, 1), scarf(MUSTARD)), more=dict(x="#df6651", z="#5e3e38"), head=dict(facial="z", front=[
    "...CC.CCDCxxC...",
    "..CDDCDDDxwxxB..",
    ".CDDDDDDDCwwCCB.",
    "CDDDCDDDCCCCDCCB",
    "CDDCCChhCCDCCCCB",
    "CCDCChhhsCCCCDCB",
    "BCCCshhssssCCCBB",
    "BCCsKKssssKKSCCB",
    "ABCszzzsszzzSCBA",
    ".BCzwewzzwewzCB.",
    ".ABzwewnnwewzBA.",
    "..BbzzznnzzzbB..",
    "..A.bssnnssb.A..",
    "....sssmmssS....",
    ".....ssssSS.....",
], side=[
    "...CCCCDCxx.....",
    "..CDDCDDxwxxC...",
    ".CDDDDDDDwwCCC..",
    "CDDDDDCDDDCCCCC.",
    "CDDCDDDDCCCCCCB.",
    "CDDDDCCDCCCChhs.",
    "BCDDCCDCCCChsss.",
    "BCCDCCCCsSssKKs.",
    "ABCCDCCsSSszzz..",
    ".ABCCCsSzzzwewz.",
    ".AABCCsSsszwewn.",
    "..AABBsssbbzzzn.",
    "...AA.ssssssssn.",
    "......Ssssssmm..",
    ".......SSsss....",
]))

# Jonas is walking to where the whale is, to hear it once.
one("Jonas", skin=SKINS["deep"], hair=HAIRS["black"], cloth=MUSTARD, sleeve=MUSTARD, legs=MUSTARD, boots=LEATHER, arm=dict(w=2.2, cuff=LACQUER), body=dict(wide=-0.4, tall=1.0, skirt=SKIRT(MUSTARD, 1.3)), over=(sash(LACQUER), beads()), head=dict(front=[
    "......BBBB......",
    "....BsshhsBB....",
    "...BshhhhssSB...",
    "..BshhhhssssSB..",
    "..BshhhsssssSB..",
    "..sshhsssssssS..",
    "..ssKKssssKKSS..",
    "..sssessssesSS..",
    "..sssesnnsesSS..",
    "..sSssSnnSssSS..",
    "...ssssnnsssS...",
    "...SssmmmmsSS...",
    "....sssssssS....",
    ".....SsssSS.....",
], side=[
    ".....BBBBB......",
    "...BBshhssB.....",
    "..BBshhhhsssS...",
    ".BBshhhhsssssS..",
    ".BBshhhssssssS..",
    ".ABsshsssssssss.",
    "..ABsssSssKKss..",
    "..SSssSSsssses..",
    "...SsssSsssSesn.",
    "...SssssssssSsnn",
    "....Sssssssssnn.",
    ".....SssssSmmm..",
    "......SSssssss..",
    ".......SSSSs....",
], bald=(6.4, 4.6, 6.4)))

# Ida and Emil were married on Tuesday, and want to see where the cherries flower.
one("Ida", skin=SKINS["fair"], hair=HAIRS["chestnut"], cloth=ROSE, sleeve=CREAM, legs=CREAM, boots=LEATHER, arm=dict(w=1.9, cuff=ROSE), body=dict(wide=-0.7, tall=0.0, skirt=SKIRT(ROSE, 1.9, hem=CREAM)), over=(belt(CREAM, None, 0.8, 1.4),), more=dict(x="#fff4f0", y="#ffd95a"), head=dict(chin=13, front=[
    ".....CCCCCC.....",
    "...CCDDDDCCB....",
    "..xyxCxCxyxCxB..",
    "..CxCDyDCxCCyB..",
    ".CCDDCCCDDCCCBA.",
    ".CDDCChhCCDCCBA.",
    ".CDDChhhsCCCCBA.",
    ".CCCshhssssSCBA.",
    ".CCsSSssssSSCBA.",
    ".CCssessssesSBA.",
    ".BCbsesnnsesbBA.",
    ".BCCbssnnssbCBA.",
    ".BCCsssmmsssCBA.",
    "..CCBssssSSBCB..",
    "..BCB......BCA..",
    "..BCA......CBA..",
    "...A........A...",
], side=[
    "....CCCCCC......",
    "..CCDDDDDCCC....",
    ".CxyxCxCxyxCx...",
    ".CCxDDyDDxCCyC..",
    "BCDDDDDDCCCCCC..",
    "BCDDDDDCCCChhs..",
    "BCDDDDCCCChhss..",
    "BCCDDCCCBshsss..",
    "ABCDDCCsSssSSs..",
    "ABCCDCsSSsssess.",
    "ABCCCCsSsssbesn.",
    ".ABCCCssssbbssn.",
    ".ABCCDCsssssmm..",
    "..ABCDCBSSsss...",
    "..ABCDCB........",
    "...ABCB.........",
    "....AB..........",
], nape=15))
one("Emil", skin=SKINS["rosy"], hair=HAIRS["straw"], cloth=CREAM, sleeve=CREAM, legs=INDIGO, boots=LEATHER, arm=dict(w=2.1, cuff=CREAM), body=dict(wide=0.2, tall=1.0), over=(vest(INDIGO, 1.6, 0.0), belt(LEATHER, BRASS, 0.8, 1.4), posy()), head=dict(front=[
    ".....DCDCC......",
    "...CDDDDCDCB....",
    "..CDDDDDCCCCB...",
    "..DDDCDCCDCCCB..",
    "..CDCCCCCCCBCB..",
    "..CCChhhsCCCBB..",
    "..BCshhssssSCB..",
    "..BsKKssssKKSB..",
    "..sssessssesSS..",
    "..sbsesnnsesbS..",
    "..sbbssnnssbbS..",
    "...KLsssssssLK..",
    "...KLLsmmsLLK...",
    "....KLLLLLLK....",
    ".....KKKKKK.....",
], side=[
    ".....CDCC.......",
    "...CDDDDCDC.....",
    "..CDDDDDDCDCC...",
    ".CDDDDCDDCCCCC..",
    ".CDDCDDDCCCCCC..",
    ".BCDDDCCCCBhss..",
    ".BCCDCCCBhhsss..",
    ".ABCCCCsSssKKs..",
    "..ABCCsSSsssess.",
    "...ABBsSsssbesn.",
    "....ABssssbbssn.",
    ".....KLsssssss..",
    ".....KLLLLsmm...",
    "......KLLLLLL...",
    ".......KKKKK....",
]))

# Lone paints whoever sits still.
one("Lone", skin=SKINS["fair"], hair=HAIRS["black"], hat=LACQUER, cloth=CREAM, sleeve=CREAM, legs=INDIGO, boots=LEATHER, arm=dict(w=2.1, rolled=True), body=dict(wide=0.0, tall=0.0, skirt=dict(cloth=CREAM, wide=1.2, tone=-0.2)), over=(paint(), scarf(TEAL)), more=dict(x="#6fb0c8", y="#f1c152"), head=dict(facial="xy", front=[
    ".......P........",
    "...QRRRRRRQ.....",
    "..QRRTTRRRRRQ...",
    ".QRRTTRRRRRRRQ..",
    ".QRRRRRRRRRRRQP.",
    "..PQQQQQQQQQPP..",
    "..CCBhhssBCCCB..",
    "..CChhhssssCCB..",
    "..CsKKssssKKSB..",
    "..CssessssesSB..",
    "..BbsesnnsesyA..",
    "..BxbssnnssbbA..",
    "..ABsssmmsssBA..",
    "...A.sssSSS.A...",
], side=[
    "......P.........",
    "..QRRRRRRQ......",
    ".QRRTTRRRRRQ....",
    "QRRTTRRRRRRRQ...",
    "QRRRRRRRRRRRRQ..",
    ".PQQQQQQQQQQPP..",
    "..BCCCCCCBhhs...",
    "..BCCCCCBhsss...",
    "..ABCCCsSssKKs..",
    "..ABCCsSSsssess.",
    "..ABCCsSsssbesn.",
    "...ABBssssxbssn.",
    "...ABBAssssSmm..",
    "....AA..SSsss...",
]))

# Nobody has heard the stranger's name. They pay in old coin, and sit where they can see the door.
one("Stranger", skin=SKINS["fair"], hair=HAIRS["black"], hat=INDIGO, band=LACQUER, cloth=INDIGO, sleeve=INDIGO, legs=IRON, boots=IRON, arm=dict(w=2.1, glove=IRON), body=dict(wide=0.0, tall=1.4), over=(cloak(INDIGO, 1.8, IRON),), more=dict(x="#9fd6e6"), head=dict(front=[
    "......QRRQ......",
    "....QRRTRRRQ....",
    "...QRRTTRRRRQ...",
    "..QRRTTRRRRRRQ..",
    "..QRTTRQQQRRRQ..",
    ".QRRTQPPPPQRRRQ.",
    ".QRRQPPPPPPQRRQ.",
    ".QRQPPPPPPPPQRP.",
    ".QRQPPPPPPPPQRP.",
    ".QRQPwxPPwxPQRP.",
    ".PQQPPPPPPPPQQP.",
    "..PQUVVVVVVUQP..",
    "...PVVWVVVVVP...",
    "....UVVVVVVU....",
    ".....UUVVUU.....",
], side=[
    "......QRRRQ.....",
    "....QRRTTRRQ....",
    "...QRRTTTRRRQ...",
    "..QRRTTTRRRRRQ..",
    "..QRRTTRRRRRRQ..",
    ".QRRRTRRRRRQPP..",
    ".QRRRRRRRRQPPPP.",
    ".QRRRRRRRQPPPPP.",
    ".PQRRRRRRQPPPPP.",
    ".PQRRRRRRQPPwxP.",
    "..PQRRRRRQPPPPP.",
    "...PQRRRRRQVVVV.",
    "....PQRRRRQVVWV.",
    ".....PQQRRQQUVV.",
    ".......PPQQPU...",
], back=[
    "......QRRQ......",
    "....QRRRTRRQ....",
    "...QRRTTTRRRQ...",
    "..QRRTTTRRRRRQ..",
    "..QRTTTRRRRRRQ..",
    ".QRRTTTRRRRRRQP.",
    ".QRRTTRRRRRRRQP.",
    ".QRRTTRRRRRRRQP.",
    ".QRRTRRRRRRRRQP.",
    ".PQRTRRRRRRRQQP.",
    ".PQRRRRRRRRRQP..",
    "..PQRRRRRRRQQP..",
    "...PQQRRRRQQP...",
    "....PPQQQQPP....",
    ".....PPPPPP.....",
]))


# ------------------------------------------------------------------------------------------------------------ looking at them

def shown(put, W, H, times, path, floor=None, light=None):
    from PIL import Image
    from blushgrove_stress import DAY, ground, lay
    g = np.asarray(ground(W, H, floor)).astype(F).copy(); im = lay(g, np.ones((H, W, 3), F) * (DAY if light is None else light), put); Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * times, H * times), 0).save(path)


if __name__ == "__main__":
    from blushgrove_stress import FRONT
    from teahouse import planks
    out = sys.argv[1]; who = FOLK if len(sys.argv) < 4 else [FOLK[int(i)] for i in sys.argv[3:]]
    if len(sys.argv) < 3:
        put = [(FRONT, 14, 36)]
        for i, w in enumerate(who): x = 40 + 26 * i; put += [(figure(w), x, 36), (figure(w, way="east"), x, 72), (figure(w, way="back"), x, 108), (figure(w, "drink", seat=6.0), x, 144)]
        shown(put, 40 + 26 * len(who), 152, max(4, 7 - len(who) // 6), out, planks)
    else:
        P = [dict(), dict(step=0), dict(step=2), dict(pose="lift", step=0), dict(way="east", step=0), dict(way="east", step=2), dict(way="east", pose="lift", step=0), dict(way="back", step=0), dict(pose="talk", mouth="talk"), dict(pose="talk2", mouth="laugh", eyes="glad"), dict(pose="cheer", mouth="laugh"), dict(pose="carry"), dict(pose="mug", seat=6.0), dict(pose="drink", seat=6.0, eyes="shut"), dict(pose="mug", seat=6.0, looks="east"), dict(way="back", seat=6.0, pose="mug"), dict(way="east", seat=6.0, pose="drink"), dict(pose="clap", mouth="laugh", eyes="glad"), dict(pose="hips"), dict(pose="wave", mouth="talk")]; put = []
        for j, w in enumerate(who):
            for i, q in enumerate(P): put.append((figure(w, **q), 18 + 28 * (i % 10), 38 + 40 * (2 * j + i // 10)))
        shown(put, 290, 6 + 80 * len(who), 5, out, planks)
