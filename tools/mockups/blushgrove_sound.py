# The sound of the Blushgrove's film: a small tune of our own, plucked, five notes to the octave, over long soft chords, and what is heard there: the bamboo that knocks, water, birds while it is light, crickets when it is not, a chime as each lantern
# comes on, the cat. A sketch in Python, to be made again with the game's own instruments (src/Game.Client/Audio) if the owner likes it.
#
#   python3 -W ignore tools/mockups/blushgrove_sound.py film.mp4 out.mp4

import os
import subprocess
import sys
import wave

import numpy as np
from scipy.signal import butter, fftconvolve, lfilter, sosfilt

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
R, LONG = 44100, 43.4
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
    m = Mix(); beat = 60 / 76.0; bars = ((50, 57, 62, 66), (47, 54, 62, 66), (43, 55, 59, 62), (45, 57, 61, 64), (50, 57, 62, 66), (47, 54, 59, 66), (43, 55, 59, 66), (45, 57, 62, 64), (43, 55, 62, 66), (50, 57, 62, 69), (43, 55, 59, 66), (45, 57, 61, 64), (50, 57, 62, 66))
    song = ("78 . 76 74 . 71 . .|74 . 71 69 . . 66 .|67 . 69 71 . 74 . 71|69 . . . 64 . 66 .|78 . 76 74 . 81 . .|78 . 76 74 . 71 . .|74 . 71 69 . 67 . 71|69 . . . . . . .|71 . 74 76 . 78 . .|81 . 78 76 . 74 . .|71 . 74 76 . 74 . 71|69 . 71 . 73 . 69 .|74 . . . . . . .").split("|")
    for b, (ch, line) in enumerate(zip(bars, song)):
        T = b * 4 * beat + 0.3; m.add(pad(ch[1:], 4 * beat + 1.6), T, 0.075); m.add(pluck(ch[0], 3.4, 0.8), T, 0.20, -0.1); m.add(pluck(ch[0] + 12, 2.4, 0.75), T + 2 * beat, 0.09, -0.1)
        for k, n in enumerate((1, 2, 3, 2)): m.add(pluck(ch[n], 2.0, 0.72, k), T + (k + 0.5) * beat + 0.012 * rng.random(), 0.060, -0.35)
        for k, n in enumerate(line.split()):
            if n != ".": u = T + k * beat / 2 + 0.010 * rng.random(); m.add(pluck(int(n), 2.8, 0.42, b), u, 0.17 + 0.03 * (k == 0), 0.22); m.add(bell(int(n) + 12, 1.8), u, 0.012, 0.4)
    return m


def heard():
    from blushgrove import POURS, SHOTS
    m = Mix(); N = len(m.a); t = np.arange(N) / R; cut = lambda *keys: np.interp(t, [k[0] for k in keys], [k[1] for k in keys]); band = lambda y, a, b: sosfilt(butter(2, (a, b), "band", fs=R, output="sos"), y)
    near = cut((0, 0.15), (7.3, 0.4), (7.6, 1), (14.5, 1), (14.8, 0.8), (19.7, 0.8), (20, 0.1), (28, 0.35), (29.5, 0.5), (LONG, 0.45)); w = rng.normal(size=N); slow = lambda a, s: np.interp(t, np.arange(0, LONG + 5, a), np.random.default_rng(s).random(int((LONG + 5) / a) + 1)[:len(np.arange(0, LONG + 5, a))])
    m.add((band(w, 500, 1400) * slow(0.11, 1) ** 2 + 0.6 * band(w, 1500, 3200) * slow(0.07, 2) ** 3) * near, 0, 0.075, 0.2); m.add(band(rng.normal(size=N), 180, 620) * (0.3 + slow(2.3, 3)), 0, 0.020)
    tt = np.arange(int(R * 0.5)) / R
    for q in POURS:
        k = float(np.interp(q + 1.1, t[::4410], near[::4410])); tok = np.sin(2 * np.pi * 540 * tt) * np.exp(-26 * tt) + 0.6 * np.sin(2 * np.pi * 905 * tt) * np.exp(-40 * tt) + 0.3 * np.sin(2 * np.pi * 1490 * tt) * np.exp(-70 * tt); m.add(tok * np.minimum(1, tt / 0.001), q + 1.11, 0.16 * (0.25 + 0.75 * k), 0.15); n = int(R * 0.8); e = np.sin(np.pi * np.arange(n) / n); m.add(band(rng.normal(size=n), 700, 2600) * e, q + 0.3, 0.06 * k, 0.15)
    def of(name):
        with wave.open(os.path.join(os.path.dirname(__file__), "..", "..", "build", "sounds", "effects", name + ".wav")) as f: a = np.frombuffer(f.readframes(f.getnframes()), np.int16).astype(float) / 32768; a = a.reshape(-1, f.getnchannels()).mean(1); r = f.getframerate(); return np.interp(np.arange(0, len(a) / r, 1 / R), np.arange(len(a)) / r, a)
    for k, q in enumerate((0.8, 3.1, 5.6, 8.3, 13.6, 16.2, 21.0)): m.add(of("bird.song-%d" % (1 + k % 4) if k % 2 else "bird.far-%d" % (1 + k % 4)), q, 0.34, (-0.6, 0.5, -0.2, 0.7)[k % 4])
    night = cut((0, 0), (22, 0), (28, 1), (LONG, 1))
    for f, r, s, sd in ((4150, 17, 0.9, -0.6), (4480, 15, 1.3, 0.6)): m.add(np.sin(2 * np.pi * f * t) * np.clip(np.sin(2 * np.pi * r * t), 0, 1) ** 2 * (np.sin(2 * np.pi * t / s) > 0.1) * night, 0, 0.0060, sd)
    for k in range(20): m.add(bell((86, 88, 90, 93, 95)[(k * 3) % 5], 1.6), 21.0 + 0.36 * k, 0.020, (-0.5, 0.4, 0, 0.6)[k % 4])
    a = SHOTS[4]; purr = band(rng.normal(size=N), 60, 260) * (0.35 + 0.65 * np.clip(np.sin(2 * np.pi * 24 * t), 0, 1)) * (0.6 + 0.4 * np.sin(2 * np.pi * t / 2.6)) * cut((0, 0), (33.6, 0), (34.6, 1), (a[1] - 0.2, 1), (a[1] + 0.2, 0.2), (LONG, 0.2)); m.add(purr, 0, 0.16, -0.25); return m


def finished(path):
    a, b = tune().a, heard().a; n = int(R * 2.6); t = np.arange(n) / R; room = np.stack([np.random.default_rng(k).normal(size=n) * np.exp(-2.6 * t) for k in (1, 2)], 1); room = np.stack([lfilter([0.35], [1, -0.65], room[:, k]) for k in (0, 1)], 1); room /= np.sqrt((room ** 2).sum(0)); wet = np.stack([fftconvolve(a[:, k] + 0.35 * b[:, k], room[:, k])[:len(a)] for k in (0, 1)], 1); y = (a + b + 0.42 * wet)[:int(R * LONG)]; t = np.arange(len(y)) / R; y *= np.clip(np.minimum(t / 0.5, (LONG - t) / 1.6), 0, 1)[:, None]; y *= 0.72 / np.abs(y).max(); print("rms %.1f dB, dc %.5f" % (20 * np.log10(np.sqrt((y ** 2).mean())), y.mean()))
    with wave.open(path, "wb") as f: f.setnchannels(2); f.setsampwidth(2); f.setframerate(R); f.writeframes((y * 32767).astype(np.int16).tobytes())


if __name__ == "__main__":
    finished("/tmp/blush.wav"); subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", sys.argv[1], "-i", "/tmp/blush.wav", "-c:v", "copy", "-c:a", "aac", "-b:a", "192k", "-shortest", sys.argv[2]], check=True)
