# Little folk, each one flowing shape (the owner, 24 December 2026: "Arms look attached, not as a fluid smooth part of the body! I want you to go over the top! The old man front is already great! But we need character variety! Please try to come up with a cozy, unique style?"). Somebody is sculpted from
# rounds that flow into each other (sculpt.c looks at them), seen from high up as everything in the game is, from any side; what they are of has seven tones, from a warm light to a dark that leans to purple; wool is knitted, hair lies in locks, cloth has folds; and only the eyes and the mouth are set by hand, a pixel at a
# time, where the face is. A place is (x, y, z): to our right, towards us as they face us, and up, in pixels of the game from between their feet.

import ctypes
import hashlib
import inspect
import math
import os
import subprocess
import sys
import types

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
HERE = os.path.dirname(os.path.abspath(__file__)); LIB = os.path.join(os.path.dirname(os.path.dirname(HERE)), "build", "sculpt", "libsculpt.so"); SRC = os.path.join(HERE, "sculpt.c")
if not os.path.exists(LIB) or os.path.getmtime(LIB) < os.path.getmtime(SRC): os.makedirs(os.path.dirname(LIB), exist_ok=True); subprocess.run(["gcc", "-O3", "-march=native", "-ffast-math", "-shared", "-fPIC", "-o", LIB, SRC, "-lm"], check=True)
C = ctypes.CDLL(LIB); P = np.ctypeslib.ndpointer(np.float32, flags="C"); C.hide.argtypes = [np.ctypeslib.ndpointer(np.int32, flags="C"), ctypes.c_int]; C.look.argtypes = [P, ctypes.c_int, ctypes.c_int, ctypes.c_int, ctypes.c_int, ctypes.c_float, ctypes.c_float, ctypes.c_float, P, P]
DEEP = 0.64; LIMB, EGG, BENT, DISC, RING, BOX, TURNED = range(7); JOIN, CUT, KEEP = range(3)
SUN = np.array([-0.52, 0.42, 0.74]); SUN = SUN / np.linalg.norm(SUN)


def ramp(s): return np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in s.split()], float)


def turn(yaw=0, pitch=0, roll=0):
    """Axes turned: yaw to our right, pitch forward, roll to our right, in degrees."""
    a, b, c = (math.radians(q) for q in (yaw, pitch, roll)); Y = np.array([[math.cos(a), math.sin(a), 0], [-math.sin(a), math.cos(a), 0], [0, 0, 1]]); X = np.array([[1, 0, 0], [0, math.cos(b), math.sin(b)], [0, -math.sin(b), math.cos(b)]]); R = np.array([[math.cos(c), 0, math.sin(c)], [0, 1, 0], [-math.sin(c), 0, math.cos(c)]]); return Y @ X @ R


class Frame:
    """Where a part of somebody is and how it is turned: what is told in it is carried along."""
    def __init__(self, at=(0, 0, 0), axes=None, within=None, big=1.0):
        A = np.eye(3) if axes is None else axes; at = np.asarray(at, float)
        self.A, self.at, self.big = (A, at, big) if within is None else (within.A @ A, within.at + within.A @ (at * within.big), big * within.big)
    def __call__(self, p): return self.at + self.A @ (np.asarray(p, float) * self.big)
    def back(self, p): return ((p - self.at) @ self.A) / self.big


class Sculpt:
    """Somebody under way: rounds in groups."""
    def __init__(self): self.rounds, self.what, self.g, self.f, self.k, self.part, self.parts = [], [], 0, Frame(), 1.5, "", {}
    def group(self, frame=None, k=1.5): self.g += 1; self.f = frame or self.f; self.k = k; self.parts[self.g] = self.part; return self
    def apart(self, part, of=None): """The groups of everything but one part of them (what `part` was as each began; of: which part each of those belongs to, if it was told more finely)."""; return [g for g, p in self.parts.items() if (of or {}).get(p, p) != part]
    def at(self, frame): """What follows is told in another frame, still in the same group."""; self.f = frame; return self
    def _add(self, kind, a, of, tone, tex, k, op): r = np.zeros(40, np.float32); r[:4] = kind, self.g, op, (self.k if k is None else k) * self.f.big; r[4:4 + len(a)] = a; self.rounds.append(r); self.what.append((of, tone, tex, self.f)); return self
    def _of(self, c, yaw, pitch, roll): return [*self.f(c), *(self.f.A @ turn(yaw, pitch, roll)).T.ravel()]
    def limb(self, a, b, of, tone=0.0, tex=None, k=None, op=JOIN): return self._add(LIMB, [*self.f(a[:3]), a[3] * self.f.big, *self.f(b[:3]), b[3] * self.f.big], of, tone, tex, k, op)
    def bent(self, a, b, c, of, tone=0.0, tex=None, k=None, op=JOIN): b3 = 2 * np.asarray(b[:3], float) - (np.asarray(a[:3], float) + np.asarray(c[:3], float)) / 2; r3 = 2 * b[3] - (a[3] + c[3]) / 2; return self._add(BENT, [*self.f(a[:3]), a[3] * self.f.big, *self.f(b3), r3 * self.f.big, *self.f(c[:3]), c[3] * self.f.big], of, tone, tex, k, op)      # goes through b
    def egg(self, c, r, of, tone=0.0, tex=None, k=None, op=JOIN, yaw=0, pitch=0, roll=0): return self._add(EGG, self._of(c, yaw, pitch, roll) + [q * self.f.big for q in r], of, tone, tex, k, op)
    def disc(self, c, r, thick, of, hang=0.0, tone=0.0, tex=None, k=None, op=JOIN, yaw=0, pitch=0, roll=0, narrow=1.0): return self._add(DISC, self._of(c, yaw, pitch, roll) + [r * self.f.big, thick * self.f.big, hang * self.f.big, 1 / narrow ** 2], of, tone, tex, k, op)
    def ring(self, c, r, thick, of, tone=0.0, tex=None, k=None, op=JOIN, yaw=0, pitch=0, roll=0, narrow=1.0): return self._add(RING, self._of(c, yaw, pitch, roll) + [r * self.f.big, thick * self.f.big, 1 / narrow ** 2], of, tone, tex, k, op)
    def box(self, c, r, of, soft=0.6, tone=0.0, tex=None, k=None, op=JOIN, yaw=0, pitch=0, roll=0): return self._add(BOX, self._of(c, yaw, pitch, roll) + [q * self.f.big for q in r] + [soft * self.f.big], of, tone, tex, k, op)
    def turned(self, c, profile, of, deep=0.9, tone=0.0, tex=None, k=None, op=JOIN, yaw=0, pitch=0, roll=0): return self._add(TURNED, self._of(c, yaw, pitch, roll) + [deep, len(profile)] + [q * self.f.big for p in profile for q in p], of, tone, tex, k, op)


W, H, FOOT = 56, 60, 50


SHELF = None                                                                                                      # a folder: what has been looked at once is kept there, by everything it is made of. The exporters set it, so that a change to what is only painted on a face costs next to nothing


def _told(q):
    """Everything something is, as bytes: a number, an array, a frame, or a weave with all it was made with."""
    if isinstance(q, np.ndarray): return str(q.shape).encode() + np.ascontiguousarray(q).tobytes()
    if isinstance(q, Frame): return _told(q.at) + _told(q.A) + _told(float(q.big))
    if isinstance(q, (list, tuple)): return b"(" + b",".join(_told(v) for v in q) + b")"
    if isinstance(q, dict): return b"{" + b",".join(_told(k) + b":" + _told(q[k]) for k in sorted(q, key=str)) + b"}"
    if isinstance(q, types.CodeType): return q.co_code + _told(q.co_consts) + _told(q.co_names)
    if callable(q) and hasattr(q, "__code__"): return _told(q.__code__) + _told([c.cell_contents for c in q.__closure__ or ()]) + _told(list(q.__defaults__ or ()))
    return repr(q).encode()


def seen(s, dress, *a, places=None, canvas=None, unseen=(), whole=None, **k):
    """What the game shows of somebody (_seen), kept if there is a place for it."""
    if not SHELF or places is not None: return _seen(s, dress, *a, places=places, canvas=canvas, unseen=unseen, whole=whole, **k)
    w, h, foot, mid = canvas or (W, H, FOOT, W // 2); sign = hashlib.sha1(b"|".join((_ME, _told(s.rounds), _told([list(q) for q in s.what]), _told({q: dress[q] for q in {q[0] for q in s.what}}), _told((a, sorted(k.items()))), _told((w, h, foot, mid)), _told(list(unseen)), _told(whole)))).hexdigest(); path = os.path.join(SHELF, sign[:2], sign[2:] + ".npz")
    if os.path.exists(path):
        try: z = np.load(path); on, tones, far = z["on"], z["tones"], z["far"]; return {(int(r), int(c)): (int(q[0]), int(q[1]), int(q[2])) for (r, c), q in zip(on, tones)}, far.astype(float)
        except Exception: pass                                                                                      # half written: made again
    im, far = _seen(s, dress, *a, canvas=canvas, unseen=unseen, whole=whole, **k); os.makedirs(os.path.dirname(path), exist_ok=True); part = "%s.%d.npz" % (path[:-4], os.getpid())
    np.savez_compressed(part, on=np.array(list(im) or np.zeros((0, 2)), np.int16), tones=np.array(list(im.values()) or np.zeros((0, 3)), np.uint8), far=far.astype(np.float32)); os.replace(part, path); return im, far.astype(np.float32).astype(float)


def _seen(s, dress, fine=4, base=0.75, sunny=3.1, sky=1.55, close=1.35, edge=0.95, places=None, canvas=None, unseen=(), whole=None):
    """
    What the game shows of somebody: {(row from the ground, column from their middle): colour}. Every pixel takes the stuff that fills most of it, in the one of its tones that fits the light there. Light is smoothed within a stuff before it is cut into tones, so that they lie in clean patches; what a stuff
    is like close to (knitting, locks, folds) is put on after. A stuff called "face…" is lit evenly: a face is never lost in the dark. unseen: groups that only shade the others; whole: where the whole of them is seen, if this is a part: it is dark at the edge of that, not at its own.
    """
    W, H, FOOT, MID = canvas or (globals()["W"], globals()["H"], globals()["FOOT"], globals()["W"] // 2)
    R = np.array(s.rounds, np.float32).reshape(-1); n = len(s.rounds); out = np.zeros(W * H * fine * fine * 11, np.float32); C.hide(np.array(list(unseen) or [0], np.int32), len(unseen)); C.look(R, n, W, H, fine, MID, FOOT, DEEP, SUN.astype(np.float32), out); q = out.reshape(H * fine, W * fine, 11); hit = q[..., 0] > 0; who = q[..., 1].astype(int); p = q[..., 2:5].astype(float); N = q[..., 5:8].astype(float); open_, sun, along = q[..., 8], q[..., 9], q[..., 10]
    light = base + sunny * np.maximum(0, N @ SUN) * sun + sky * (0.5 + 0.5 * N[..., 2]) * (0.35 + 0.65 * open_) + 0.6 * np.maximum(0, N[..., 1]) - close * (1 - open_) * np.clip(0.4 + p[..., 2] / 16, 0.4, 1); names = sorted({w[0] for w in s.what}); of = np.full(hit.shape, -1); depth = np.where(hit, p[..., 1] * 1.0 + p[..., 2] * DEEP, -99.0); close_to = np.zeros(hit.shape)
    for i, (stuff, tone, tex, frame) in enumerate(s.what):
        m = hit & (who == i)
        if not m.any(): continue
        of[m] = names.index(stuff)
        if stuff.startswith("face"): light[m] = np.maximum(2.9, 4.15 + (light[m] - 3.6) * 0.62)
        light[m] += tone
        if tex: close_to[m] += tex(frame.back(p[m]), frame.back(p[m] + N[m]) - frame.back(p[m]), along[m])
    cell = lambda a: a.reshape(H, fine, W, fine).transpose(0, 2, 1, 3).reshape(H, W, fine * fine); O, Lg, D, T = cell(of), cell(light), cell(depth), cell(close_to); count = np.stack([(O == k).sum(-1) for k in range(len(names))], -1); on = count.sum(-1) >= fine * fine * 0.5; best = np.where(on, count.argmax(-1), -1); same = O == best[..., None]; many = np.maximum(1, same.sum(-1)); tone, far, own = ((a * same).sum(-1) / many for a in (Lg, D, T)); far[~on] = -99
    up = lambda a, dy, dx, fill: np.pad(a, 1, constant_values=fill)[1 + dy:1 + dy + H, 1 + dx:1 + dx + W]
    total, weight = tone * 3, np.full(tone.shape, 3.0)
    for dy, dx, k in ((1, 0, 1.0), (-1, 0, 1.0), (0, 1, 1.0), (0, -1, 1.0), (1, 1, 0.5), (1, -1, 0.5), (-1, 1, 0.5), (-1, -1, 0.5)): ok = k * ((up(best, dy, dx, -1) == best) & (np.abs(up(far, dy, dx, -99) - far) < 1.6)); total += ok * up(tone, dy, dx, 0.0); weight += ok
    tone = total / weight + own
    for dy, dx, k in ((1, 0, 1.0), (0, 1, 1.0), (0, -1, 0.35)): tone -= edge * k * (on & ~up(on if whole is None else on | whole, dy, dx, False))                       # its own dark where it ends, most on the side away from the light
    for dy, dx in ((1, 0), (0, 1), (0, -1), (-1, 0)): tone -= 0.6 * (on & up(on, dy, dx, False) & (up(far, dy, dx, -99) - far > 2.0))         # what lies behind something is darker beside it
    idx = np.clip(np.round(tone), 0, 6).astype(int)
    for _ in range(2):                                                                                                               # no pixel alone in its tone
        for y in range(1, H - 1):
            for x in range(1, W - 1):
                if not on[y, x]: continue
                near = [(idx[y + a, x + b]) for a, b in ((-1, 0), (1, 0), (0, -1), (0, 1)) if on[y + a, x + b] and best[y + a, x + b] == best[y, x]]
                if len(near) >= 3 and idx[y, x] not in near: idx[y, x] = max(set(near), key=near.count)
    if places is not None:
        for k in (1, 2): q = cell(p[..., k]); places.append((q * same).sum(-1) / np.maximum(1, same.sum(-1)))                              # how far towards us, and how high, what is seen there lies
    return {(y - FOOT, x - MID): tuple(int(c) for c in dress[names[best[y, x]]][idx[y, x]]) for y, x in np.argwhere(on)}, far


_ME = hashlib.sha1((inspect.getsource(_seen) + open(SRC).read() + repr((DEEP, SUN.tolist()))).encode()).digest()                           # how anything is looked at: with that changed, nothing that is kept is of use


def place(p): """Which pixel a place is seen at: (row, column)."""; return int(math.floor(DEEP * p[1] - p[2])), int(math.floor(p[0]))
def place_(p): return DEEP * p[1] - p[2], p[0]


# ------------------------------------------------------------------------------------------------------------ stuffs: each from a dark that leans to purple to a light that leans to yellow

SKIN = ramp("7a3f48 b06252 db8f6c f4b98a ffd2a2 ffe3bd fff1d8"); ROSY = ramp("7d3a46 b55c54 e2866a fab08a ffcaa2 ffdfbd fff0d8"); TAN = ramp("5f2f3a 8d4b42 b8704f d99668 eeb583 fad0a0 ffe8c6"); BROWN = ramp("3d2029 5d3433 834d3e a86c4c c48b63 dcab80 f0cda4")
GINGER = ramp("6b2230 9c3626 cc5526 ee7f2e ffa53e ffc862 ffe79c"); BLOND = ramp("7a4030 a96a30 d39a38 f2c24a ffdc6a fff09a fffbd0"); CHESTNUT = ramp("3e1d26 5f2e28 86472c ae6636 d08a48 eab06a fbd79c"); WHITE = ramp("7d7492 a59db4 c9c2d0 e4dde2 f4eeec fffaf4 ffffff"); RAVEN = ramp("241d36 342c4c 4a4066 625a86 8078a6 a49dc4 cdc8e2"); STONEHAIR = ramp("4f4a66 6e6a86 9290a8 b4b3c4 d0cfdb e6e6ec f8f8fa")
CREAM = ramp("6e5866 987f80 c2a893 e0cbab f2e4c6 fdf4de fffdf4"); RED = ramp("5b1b38 86243c b33440 da4c44 f06f54 fb9a72 ffcaa0"); MOSS = ramp("243a3c 34553f 4c7446 6b9450 8fb263 b8cf80 e0e8aa"); LEATHER = ramp("38202a 57322f 7a4a36 9d6741 bd8752 d9aa72 f0d09c"); BLUE = ramp("232452 303a72 435694 5b78b4 7c9cd0 a4c2e6 d2e6f8"); MUSTARD = ramp("6a3528 955226 c17a2a e4a236 f7c552 ffe07e fff4b6"); PLUM = ramp("321f48 4c2f64 6c4684 8e62a4 b086c2 d0aedc ecd6f0"); RUST = ramp("4f1f2c 7c3230 aa4c34 d06c3c ec9250 fbb874 ffdda6")
TEAL = ramp("173a4a 215a62 2f7d7a 48a08e 72c0a6 a4dcc2 d6f4e0"); NIGHT = ramp("171634 222250 32346e 474c8e 646cae 8c96cc bcc6e8"); IRON = ramp("2f2a40 464158 635f78 85839a a9a9bc cccddb eef0f6"); BRASS = ramp("5a2f2a 8a5228 bd7d2c e6ad3c fcd35c fff098 fffcd8"); WOOD = ramp("3a2028 5c332c 825034 a87040 ca9252 e6b872 f8dca4"); BOOT = ramp("2c1a26 43282c 5f3c36 7f5644 a07458 c09876 dfc09c"); GLASS = ramp("15404e 1f6470 2f9096 52c0ba 8ee4d6 c8fbec ffffff"); ROSE = ramp("6a2346 963a58 c4586e e67f86 f8a8a0 ffcdbe ffe9dc"); INK = ramp("1e1428 241a30 2c2038 342840 40324c 4e3e5a 60506c")


# ------------------------------------------------------------------------------------------------------------ what stuffs are like, close to

def knit(p, n, along): return np.where(np.mod(p[:, 2] * 0.95 + 40, 2.0) < 1.0, 0.45, -0.45)
def ribbed(m=1.15, deep=0.8): return lambda p, n, along: np.where(np.mod(np.arctan2(p[:, 0], p[:, 1]) * 6.4 * m + 40, 2.0) < 0.9, -deep, 0.2)
def folds(k=5.0, deep=0.8, at=6.0): return lambda p, n, along: -deep * np.clip((at - p[:, 2]) / at, 0, 1) * (np.sin(np.arctan2(p[:, 0], p[:, 1]) * k) > 0.35)
def grain(m=1.0, deep=0.7): return lambda p, n, along: np.where(np.mod(np.arctan2(n[:, 0], n[:, 1] + 1e-6) * 3.2 * m + 40, 2.0) < 0.8, -deep, 0.15)
def rings(every=2.4, deep=1.0, wide=0.4): return lambda p, n, along: np.where(np.mod(along * every, 1.0) < wide, -deep, 0.0)
def checks(m=3.0, deep=1.2): return lambda p, n, along: np.where((np.floor(p[:, 0] / m) + np.floor(p[:, 2] / m)) % 2 == 0, -deep, 0.2)
