# The sound of the Blushgrove's film: a small tune of our own, plucked, five notes to the octave, over long soft chords, and what is heard there: footsteps on grass, stone and boards, the fire and the kettle, tea poured, leaves picked, the bamboo that knocks, water, birds while it is light and crickets when it is not, a chime as each
# lantern comes on, the cat. Steps, birds, leaves and the chest are the game's own sounds (build/sounds/effects); the rest is a sketch in Python, to be made again with the game's own instruments (src/Game.Client/Audio) if the owner likes it. Every moment is taken from the film's own scenes (blushgrove_film.py).
#
#   python3 -W ignore tools/mockups/blushgrove_sound.py film.mp4 out.mp4 [crf]

import os
import subprocess
import sys
import wave

import numpy as np
from scipy.signal import butter, fftconvolve, lfilter, sosfilt

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from blushgrove import POSTS, POURS  # noqa: E402
from blushgrove_film import END, FLAME, INTO, OFFER, OUT, OVER, PICK, RUNG, TUNE, UP, along, at_  # noqa: E402

R, LONG = 44100, END
rng = np.random.default_rng(8)
hz = lambda n: 440.0 * 2 ** ((n - 69) / 12)


def pluck(n, long=2.6, soft=0.5, seed=0):
    """A plucked string: a burst of noise that goes round and round and loses its edge."""
    f = hz(n); N = int(R * long); d = R / f; k = int(d - 0.5); fr = d - 0.5 - k; x = np.zeros(N); b = np.random.default_rng(seed + n).uniform(-1, 1, k); b = lfilter([1 - soft], [1, -soft], b); x[:k] = b - b.mean(); g = 0.5 ** (1 / (f * long * 0.26)); a = np.zeros(k + 3); a[0] = 1; a[k] -= g * 0.5 * (1 - fr); a[k + 1] -= g * 0.5; a[k + 2] -= g * 0.5 * fr
    y = lfilter([1.0], a, x); t = np.arange(N) / R; y = y / (np.abs(y).max() + 1e-9) + 0.35 * np.sin(2 * np.pi * f * t) * np.exp(-t * 3.2); return y * np.minimum(1, t / 0.002) * np.minimum(1, (long - t) / 0.2)


def bell(n, long=2.4): t = np.arange(int(R * long)) / R; f = hz(n); return (np.sin(2 * np.pi * f * t) * np.exp(-2.2 * t) + 0.35 * np.sin(2 * np.pi * f * 2.76 * t) * np.exp(-5 * t) + 0.12 * np.sin(2 * np.pi * f * 5.4 * t) * np.exp(-9 * t)) * np.minimum(1, t / 0.003)


def pad(notes, long):
    t = np.arange(int(R * long)) / R; y = sum(np.sin(2 * np.pi * hz(n) * (1 + d) * t + p) * a for n in notes for d, p, a in ((0, 0, 1), (0.0017, 1.3, 0.7), (-0.0015, 2.2, 0.7), (1.0, 0.4, 0.10))); return y / len(notes) * np.minimum(1, t / 1.2) * np.minimum(1, (long - t) / 1.6)


class Mix:
    def __init__(self): self.a = np.zeros((int(R * (LONG + 4)), 2))
    def add(self, y, at, loud, side=0.0): i = int(at * R); y = y[:max(0, len(self.a) - i)]; self.a[i:i + len(y), 0] += y * loud * np.sqrt(0.5 - side / 2) * 1.41; self.a[i:i + len(y), 1] += y * loud * np.sqrt(0.5 + side / 2) * 1.41


def tune():
    """The grove's tune: five notes, which its bells have too; it goes round, gets a second voice, keeps still for the bells, comes home low by the hearth, and opens out when the old tree wakes."""
    m = Mix(); beat = LONG / 28 / 4; D, Bm, G, A, Em = (50, 57, 62, 66), (47, 54, 62, 66), (43, 55, 59, 62), (45, 57, 61, 64), (40, 55, 59, 64)
    bars = (D, Bm, G, A, D, Bm, G, A, G, D, Em, A, Bm, G, None, None, D, G, Em, A, Bm, A, D, Bm, G, A, D, D)
    song = ("74 . 78 . 83 . 76 .|81 . . . 78 . 76 .|74 . 71 . 69 . 71 .|76 . . . 73 . . .|74 . 78 . 83 . 76 .|81 . 83 81 78 . 74 .|71 . 74 . 76 . 74 71|69 . . . . . . .|71 . 74 76 . 78 . .|81 . 78 76 . 74 . .|71 . 74 . 76 . 78 76|76 . . . 73 . 69 .|74 . . . 78 . . .|71 . . . . . . .|. . . . . . . .|. . . . . . . .|"
            "62 . 66 . 69 . . .|71 . . 69 66 . 64 .|67 . 71 . 74 . 71 .|73 . 76 . . . 69 .|74 . 78 . 81 . 78 .|76 . 78 . 81 . 85 .|74 . 78 . 83 . 86 .|81 . 78 . 83 . 86 .|83 . 81 . 78 . 74 .|76 . 78 . 81 . 85 .|86 . . . 81 . 78 .|74 . . . . . . .").split("|")
    for b, (ch, line) in enumerate(zip(bars, song)):
        T = b * 4 * beat + 0.3; late = b >= 22; low = 16 <= b < 18
        if ch:
            m.add(pad(ch[1:], 4 * beat + 1.6), T, 0.075 + 0.035 * late); m.add(pluck(ch[0], 3.4, 0.8), T, 0.20, -0.1); m.add(pluck(ch[0] + 12, 2.4, 0.75), T + 2 * beat, 0.09, -0.1)
            for k, n in enumerate((1, 2, 3, 2)): m.add(pluck(ch[n], 2.0, 0.72, k), T + (k + 0.5) * beat + 0.012 * rng.random(), 0.060, -0.35)
            if late:
                for k in range(8): m.add(bell(ch[1 + k % 3] + 12 + 12 * (k > 3), 1.6), T + k * beat / 2, 0.020, (-0.5, 0.5)[k % 2])
        for k, n in enumerate(line.split()):
            if n != ".": u = T + k * beat / 2 + 0.010 * rng.random(); m.add(pluck(int(n), 2.8, 0.42 + 0.2 * low, b), u, 0.17 + 0.03 * (k == 0), 0.22); m.add(bell(int(n) + 12, 1.8), u, 0.012 + 0.012 * late, 0.4)
    return m


OWN = {}


def of(name):
    """One of the game's own sounds."""
    if name not in OWN:
        with wave.open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "build", "sounds", "effects", name + ".wav")) as f: a = np.frombuffer(f.readframes(f.getnframes()), np.int16).astype(float) / 32768; a = a.reshape(-1, f.getnchannels()).mean(1); r = f.getframerate(); OWN[name] = np.interp(np.arange(0, len(a) / r, 1 / R), np.arange(len(a)) / r, a)
    return OWN[name]


def heard():
    m = Mix(); N = len(m.a); t = np.arange(N) / R; cut = lambda *keys: np.interp(t, [k[0] for k in keys], [k[1] for k in keys]); band = lambda y, a, b: sosfilt(butter(2, (a, b), "band", fs=R, output="sos"), y); noise = lambda n: rng.normal(size=n); slow = lambda a, s: np.interp(t, np.arange(0, LONG + 5, a), np.random.default_rng(s).random(int((LONG + 5) / a) + 1)[:len(np.arange(0, LONG + 5, a))])
    # water, near and far; the breath of the place
    near = cut((0, 0.12), (at_("house", -0.4), 0.18), (at_("house", 0), 0.03), (at_("tea", 0), 0.03), (at_("tea", 0.3), 0.08), (at_("koi", -0.2), 0.10), (at_("koi", 0.2), 1), (at_("bath", 0), 0.9), (at_("bath", 0.3), 0.7), (at_("shrine", -0.2), 0.7), (at_("shrine", 0.2), 0.08), (at_("evening", 0), 0.08), (at_("evening", 0.3), 0.02), (at_("lanterns", 0), 0.02), (at_("lanterns", 0.4), 0.10), (at_("lanterns", 8), 0.25), (at_("wakes", 0), 0.42), (LONG, 0.42)); w = noise(N)
    m.add((band(w, 500, 1400) * slow(0.11, 1) ** 2 + 0.6 * band(w, 1500, 3200) * slow(0.07, 2) ** 3) * near, 0, 0.075, 0.2); m.add(band(noise(N), 180, 620) * (0.3 + slow(2.3, 3)), 0, 0.020); tt = np.arange(int(R * 0.5)) / R
    for q in POURS:
        if q > LONG - 3: break
        k = float(np.interp(q + 1.1, t[::4410], near[::4410])); tok = np.sin(2 * np.pi * 540 * tt) * np.exp(-26 * tt) + 0.6 * np.sin(2 * np.pi * 905 * tt) * np.exp(-40 * tt) + 0.3 * np.sin(2 * np.pi * 1490 * tt) * np.exp(-70 * tt); m.add(tok * np.minimum(1, tt / 0.001), q + 1.11, 0.16 * (0.12 + 0.85 * k), 0.15); n = int(R * 0.8); m.add(band(noise(n), 700, 2600) * np.sin(np.pi * np.arange(n) / n), q + 0.3, 0.06 * k, 0.15)
    # feet: one step to fourteen pixels of the way, on whatever lies there
    for path, end, kind in ((UP, 7.0, lambda x, y: "stone"), (INTO, at_("tea", -0.3), lambda x, y: "stone" if 400 < y < 446 or y > 470 else "wood" if y <= 432 else "grass"), (PICK, at_("koi", -0.3), lambda x, y: "grass"), (OVER, at_("bath", -0.3), lambda x, y: "wood" if y < 606 else "grass"), (OFFER, at_("bells", -0.3), lambda x, y: "stone"), (RUNG, at_("evening", -0.3), lambda x, y: "stone"), (OUT, at_("lanterns", -0.3), lambda x, y: "wood" if y < 416 else "stone"), (FLAME, at_("wakes", -0.4), lambda x, y: "grass")):
        gone, last, n = 0.0, np.array(path[0][1]), 0
        for q in np.arange(path[0][0], min(end, path[-2][0]), 0.02):
            p = np.array(along(q, *path)); gone += float(np.hypot(*(p - last))); last = p
            if gone > 14: gone = 0; n += 1; k = kind(*p); m.add(of("step.%s-%d" % (k, 1 + n % 4)), q, 0.20 if k != "wood" else 0.26, 0.12 * (-1) ** n)
    for k, q in enumerate((0.8, 3.1, 5.6, at_("tea", 0.8), at_("tea", 3.4), at_("koi", 0.9), at_("koi", 4.6), at_("bath", 0.7), at_("bath", 3.6))): m.add(of("bird.song-%d" % (1 + k % 4) if k % 2 else "bird.far-%d" % (1 + k % 4)), q, 0.32, (-0.6, 0.5, -0.2, 0.7)[k % 4])
    # the hearth and the kettle, twice; tea poured; the cloth in the door
    fire = cut((0, 0), (at_("house", 0.4), 0), (at_("house", 2.4), 0.8), (at_("tea", -0.3), 0.8), (at_("tea", 0), 0), (at_("evening", 0), 0), (at_("evening", 0.4), 1), (at_("evening", 5.6), 1), (at_("lanterns", 0), 0)); crack = np.zeros(N); at = (rng.random(700) * LONG) * R; crack[at.astype(int)] = rng.random(700) ** 3; m.add((band(crack, 900, 5000) * 9 + band(noise(N), 90, 400) * 0.06 + band(noise(N), 2600, 5200) * 0.012 * (0.5 + slow(0.2, 7))) * fire, 0, 0.10, 0.1)
    for a, long in ((at_("house", 6.6), 1.5),): n = int(R * long); u = np.arange(n) / n; m.add(band(noise(n), 500, 1500) * np.sin(np.pi * u) ** 0.5 * (0.6 + 0.4 * np.sin(2 * np.pi * (14 + 10 * u) * u * long)) + 0.25 * np.sin(2 * np.pi * np.cumsum(420 + 520 * u) / R) * np.sin(np.pi * u) * (0.5 + 0.5 * np.sin(2 * np.pi * 11 * u * long)), a, 0.09, -0.1)
    for q in (at_("house", 1.5), at_("evening", 5.9)): n = int(R * 0.45); m.add(band(noise(n), 900, 3800) * np.sin(np.pi * np.arange(n) / n) ** 2, q, 0.055)
    m.add(of("lamp.flares-1"), at_("evening", 4.2), 0.5)
    for k in range(9): m.add(of("pick.leaf-%d" % (1 + k % 3)), at_("tea", 1.4) + 0.37 * k, 0.26, 0.2)
    for n_, q in ((1200, 3.1), (1600, 3.25), (2100, 3.4), (2400, 5.2)): e = np.arange(int(R * 1.8)) / R; m.add(np.sin(2 * np.pi * n_ * e * (1 + 0.004 * np.sin(2 * np.pi * 6 * e))) * np.exp(-2.4 * e) * np.minimum(1, e / 0.05), at_("shrine", q), 0.022, 0.4)
    for (q, k) in TUNE: y = bell((74, 76, 78, 81, 83)[k], 3.4); m.add(y, q, 0.15, (0, 0.5, 0.35, -0.35, -0.5)[k]); m.add(bell((74, 76, 78, 81, 83)[k] - 12, 3.0), q, 0.05)
    n = int(R * 1.1); m.add(band(noise(n), 50, 220) * np.sin(np.pi * np.arange(n) / n), at_("bells", 5.0), 0.35); m.add(of("stone.grinds-1"), at_("bells", 5.0), 0.4); m.add(of("coffer.opens-1"), at_("bells", 6.1), 0.5)
    night = cut((0, 0), (at_("shrine", -2), 0), (at_("shrine", 1), 0.5), (at_("bells", 0), 0.8), (at_("evening", 0), 0.35), (at_("lanterns", 0), 0.35), (at_("lanterns", 0.4), 1), (LONG, 1))
    for f, r, s_, sd in ((4150, 17, 0.9, -0.6), (4480, 15, 1.3, 0.6)): m.add(np.sin(2 * np.pi * f * t) * np.clip(np.sin(2 * np.pi * r * t), 0, 1) ** 2 * (np.sin(2 * np.pi * t / s_) > 0.1) * night, 0, 0.0055, sd)
    # a chime for each lantern as it is lit
    a = at_("lanterns", 0.4); T_ = np.arange(a, a + 9.6, 0.05); W_ = np.array([along(q, *FLAME) for q in T_])
    for j, (x, y) in enumerate(POSTS):
        d = np.hypot(W_[:, 0] - x, W_[:, 1] - y); i = int(d.argmin()); by = d[i] < 62; q = float(T_[i]) if by else a + 0.8 + 0.46 * j; m.add(bell((86, 88, 90, 93, 95)[(j * 3) % 5], 1.6), q, 0.032 if by else 0.014, (-0.5, 0.4, 0, 0.6)[j % 4]); m.add(of("lamp.flares-%d" % (1 + j % 2)), q, 0.22) if by else None
    for k in range(14): m.add(bell((74, 78, 81, 83, 86, 90, 93, 95, 98)[min(8, k)], 2.6), at_("wakes", 1.8) + 0.17 * k, 0.040, (-0.6, 0.6, -0.3, 0.3)[k % 4])
    purr = band(noise(N), 60, 260) * (0.35 + 0.65 * np.clip(np.sin(2 * np.pi * 24 * t), 0, 1)) * (0.6 + 0.4 * np.sin(2 * np.pi * t / 2.6)) * cut((0, 0), (at_("wakes", 6.8), 0), (at_("wakes", 7.6), 1), (at_("all", 0), 0.6), (at_("all", 3), 0)); m.add(purr, 0, 0.13, -0.05); return m


def finished(path):
    a, b = tune().a, heard().a; n = int(R * 2.6); t = np.arange(n) / R; room = np.stack([np.random.default_rng(k).normal(size=n) * np.exp(-2.6 * t) for k in (1, 2)], 1); room = np.stack([lfilter([0.35], [1, -0.65], room[:, k]) for k in (0, 1)], 1); room /= np.sqrt((room ** 2).sum(0)); wet = np.stack([fftconvolve(a[:, k] + 0.35 * b[:, k], room[:, k])[:len(a)] for k in (0, 1)], 1); y = (a + b + 0.42 * wet)[:int(R * LONG)]; t = np.arange(len(y)) / R; y *= np.clip(np.minimum(t / 0.5, (LONG - t) / 1.6), 0, 1)[:, None]; y *= 0.72 / np.abs(y).max(); print("rms %.1f dB, dc %.5f" % (20 * np.log10(np.sqrt((y ** 2).mean())), y.mean()))
    for k in range(0, int(LONG), 8): q = y[k * R:(k + 8) * R]; print("%3d s: %.1f dB" % (k, 20 * np.log10(np.sqrt((q ** 2).mean()) + 1e-9)))
    with wave.open(path, "wb") as f: f.setnchannels(2); f.setsampwidth(2); f.setframerate(R); f.writeframes((y * 32767).astype(np.int16).tobytes())


if __name__ == "__main__":
    finished("/tmp/blush.wav")
    if len(sys.argv) > 2: subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", sys.argv[1], "-i", "/tmp/blush.wav", *(["-c:v", "libx264", "-preset", "medium", "-crf", sys.argv[3], "-pix_fmt", "yuv420p"] if len(sys.argv) > 3 else ["-c:v", "copy"]), "-c:a", "aac", "-b:a", "160k", "-movflags", "+faststart", "-shortest", sys.argv[2]], check=True)
