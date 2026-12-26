# The sound of the evening in the hall (little_film.py): Ebbe's tune, ours, on a lute, with a pipe that joins in and a hand on a drum; and what is heard in a room full of people: talk one cannot make out, the fire, steps on boards, a mug set down, the door, Ulf laughing. Steps, door, fire and cups are the game's own sounds
# (build/sounds/effects); the rest is a sketch in Python, the tune to be written for the game's own instruments (src/Game.Client/Audio) if the owner likes it.
#
#   python3 -W ignore tools/mockups/little_sound.py film.mp4 out.mp4 [crf]

import math
import os
import subprocess
import sys
import wave

import numpy as np
from scipy.signal import butter, fftconvolve, lfilter, sosfilt

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import little_film as F  # noqa: E402

R, LONG = 44100, 20.0; rng = np.random.default_rng(12); OWN = {}
def hz(n): return 440.0 * 2 ** ((n - 69) / 12)
def band(y, a, b): return sosfilt(butter(2, (a, b), "band", fs=R, output="sos"), y)


def pluck(n, long=2.2, soft=0.5, seed=0):
    """A plucked string: a burst of noise that goes round and round and loses its edge."""
    f = hz(n); N = int(R * long); d = R / f; k = int(d - 0.5); fr = d - 0.5 - k; x = np.zeros(N); b = np.random.default_rng(seed + n).uniform(-1, 1, k); b = lfilter([1 - soft], [1, -soft], b); x[:k] = b - b.mean(); g = 0.5 ** (1 / (f * long * 0.24)); a = np.zeros(k + 3); a[0] = 1; a[k] -= g * 0.5 * (1 - fr); a[k + 1] -= g * 0.5; a[k + 2] -= g * 0.5 * fr
    y = lfilter([1.0], a, x); t = np.arange(N) / R; y = y / (np.abs(y).max() + 1e-9) + 0.30 * np.sin(2 * np.pi * f * t) * np.exp(-t * 3.6); return y * np.minimum(1, t / 0.0015) * np.minimum(1, (long - t) / 0.15)


def pipe(n, long):
    """A wooden pipe: nearly one tone, with breath in it, and a tremble once it is held."""
    t = np.arange(int(R * long)) / R; f = hz(n) * (1 + 0.0045 * np.sin(2 * np.pi * 5.2 * t) * np.clip((t - 0.16) / 0.2, 0, 1)); p = 2 * np.pi * np.cumsum(f) / R; air = band(rng.normal(size=len(t)), hz(n) * 1.4, min(9000, hz(n) * 4)) * 0.10; return (np.sin(p) + 0.20 * np.sin(2 * p + 0.4) + 0.07 * np.sin(3 * p) + air) * np.minimum(1, t / 0.03) * np.clip((long - t) / 0.06, 0, 1)


def thump(low=True): t = np.arange(int(R * 0.4)) / R; f = 92 if low else 210; return np.sin(2 * np.pi * (f * t + 9 * (1 - np.exp(-t * 30)) / 30 * 3)) * np.exp(-t * (16 if low else 34)) + band(rng.normal(size=len(t)), 900, 4200) * np.exp(-t * 70) * (0.12 if low else 0.4)


class Mix:
    def __init__(self): self.a = np.zeros((int(R * (LONG + 3)), 2))
    def add(self, y, at, loud, side=0.0): i = int(max(0, at) * R); y = y[:max(0, len(self.a) - i)]; self.a[i:i + len(y), 0] += y * loud * math.sqrt(0.5 - side / 2) * 1.41; self.a[i:i + len(y), 1] += y * loud * math.sqrt(0.5 + side / 2) * 1.41


def of(name):
    """One of the game's own sounds."""
    if name not in OWN:
        with wave.open(os.path.join(os.path.dirname(os.path.dirname(F.HERE)), "build", "sounds", "effects", name + ".wav")) as f: a = np.frombuffer(f.readframes(f.getnframes()), np.int16).astype(float) / 32768; a = a.reshape(-1, f.getnchannels()).mean(1); r = f.getframerate(); OWN[name] = np.interp(np.arange(0, len(a) / r, 1 / R), np.arange(len(a)) / r, a)
    return OWN[name]


# ------------------------------------------------------------------------------------------------------------ the tune, in six quick beats to the bar

G, C_, Am, D, Em = (43, 55, 59, 62), (48, 55, 60, 64), (45, 57, 60, 64), (50, 54, 57, 62), (40, 55, 59, 64)
BARS = (G, C_, Am, D, G, C_, D, G, Em, C_, G, D, Em, C_, D, G)
SONG = "74 . 71 67 . 71|72 . 76 74 . 71|72 . 69 69 71 72|71 . 69 62 . .|74 . 71 67 . 71|72 . 76 79 . 76|74 . 72 71 . 69|67 . . 67 69 71|76 . 79 79 . 78|76 . 74 76 . .|74 . 79 79 . 81|83 . 81 81 . .|79 . 78 76 . 74|76 . 72 74 . 71|72 71 69 71 . 69|67 . . . . .".split("|")
BEAT = 19.2 / 16 / 6


def tune():
    m = Mix()
    for b, (ch, line) in enumerate(zip(BARS, SONG)):
        T = b * 6 * BEAT + 0.05; late = b >= 8
        m.add(pluck(ch[0], 1.8, 0.72), T, 0.20, 0.25); m.add(pluck(ch[2] - 12, 1.4, 0.72), T + 3 * BEAT, 0.11, 0.25)
        for k in (2, 5): [m.add(pluck(n, 0.9, 0.62, k + i), T + k * BEAT + 0.012 * i + 0.004 * rng.random(), 0.050 + 0.012 * (k == 5), 0.32) for i, n in enumerate(ch[1:])]
        if b >= 4: m.add(thump(True), T, 0.13 + 0.03 * late, 0.1); m.add(thump(False), T + 3 * BEAT, 0.06, 0.1)
        if late: [m.add(thump(False), T + k * BEAT, 0.022, 0.1) for k in (2, 5)]
        notes = line.split()
        for k, n in enumerate(notes):
            if n == ".": continue
            held = 1
            while k + held < len(notes) and notes[k + held] == ".": held += 1
            m.add(pluck(int(n), 2.0, 0.36, b), T + k * BEAT + 0.006 * rng.random(), 0.17 + 0.03 * (k == 0), 0.30)
            if late: m.add(pipe(int(n) + (0 if int(n) > 76 else 12), held * BEAT * 0.96), T + k * BEAT, 0.030, -0.1)
    [m.add(pluck(n, 2.6, 0.5, 9), 19.25 + 0.03 * i, 0.12, 0.3) for i, n in enumerate((43, 55, 59, 62, 67))]; return m


# ------------------------------------------------------------------------------------------------------------ people one hears but cannot make out

VOWELS = ((700, 1150), (420, 1900), (320, 860), (520, 1650), (600, 980), (380, 2100))


def said(f0, long, vowel, breath=0.05):
    """One syllable of nobody's language."""
    N = int(R * long); t = np.arange(N) / R; f = f0 * (1 + 0.05 * np.sin(np.pi * t / long) - 0.05 * t / long); p = np.cumsum(f) / R; x = 2 * np.mod(p, 1) - 1 + rng.normal(size=N) * breath; y = np.zeros(N)
    for c, w, g in ((vowel[0], 90, 1.0), (vowel[1], 140, 0.45), (2600, 260, 0.12)): r = math.exp(-math.pi * w / R); y += g * lfilter([1 - r], [1, -2 * r * math.cos(2 * math.pi * c / R), r * r], x)
    return y / (np.abs(y).max() + 1e-9) * np.sin(np.pi * np.clip(t / long, 0, 1)) ** 0.7


def talk(m):
    for v, (f0, side) in enumerate(((112, -0.7), (178, -0.5), (128, -0.2), (205, 0.1), (98, 0.6), (165, 0.8), (142, -0.9), (222, 0.4))):
        at = rng.uniform(0, 1.5)
        while at < LONG:
            base = f0 * rng.uniform(0.94, 1.08); n = rng.integers(3, 9); up = rng.random() < 0.3
            for k in range(n):
                l = rng.uniform(0.10, 0.22); m.add(said(base * (1 + 0.10 * math.sin(k * 1.7 + v)) * (1.15 if up and k == n - 1 else 1), l, VOWELS[rng.integers(len(VOWELS))]), at, 0.012 * rng.uniform(0.6, 1.2), side); at += l * rng.uniform(0.85, 1.25)
            at += rng.uniform(0.5, 2.4)


def heard():
    m = Mix(); talk(m)
    for at, d in ((4.45, 0), (13.05, 1)): [m.add(said(118 * 0.965 ** k, 0.17, (470, 860), 0.25), at + 0.25 * k, 0.050 * (0.93 ** k), -0.55) for k in range(8 - 2 * d)]
    fire = of("fire.crackles-1"); at = 0.0
    while at < LONG: m.add(fire, at, 0.5, 0.35); at += len(fire) / R * 0.92
    hum = band(rng.normal(size=int(R * (LONG + 1))), 90, 420); m.add(hum, 0, 0.012, 0.3); m.add(of("door.opens-1"), 0.10, 0.42, 0.1); m.add(of("door.shuts-1"), 1.62, 0.34, 0.1)
    for who, long, loud, side in ((F.YOU, 8.0, 0.30, 0.0), (F.LIV, 7.5, 0.15, -0.25), (F.TIL, 7.5, 0.13, 0.15)):
        last = -1
        for q in np.arange(0, LONG, 0.01):
            _, _, _, gone, on = who(q); k = int(gone / long)
            if on and k != last: last = k; m.add(of("step.wood-%d" % (1 + k % 3)), q, loud * rng.uniform(0.8, 1.1), side)
    there = 0.5 + (34 + 18 + 78 + 31) / 30.0 + 2.8; m.add(of("cushion-1"), there + 0.34, 0.5, 0.0); [m.add(of("cup.set-1"), q, l, s) for q, l, s in ((5.4, 0.25, -0.4), (there + 1.0, 0.34, 0.05), (6.5, 0.2, -0.5), (16.2, 0.25, -0.1), (13.9, 0.2, -0.5))]; m.add(of("clank-1"), 6.95, 0.12, -0.3)
    return m


if __name__ == "__main__":
    a, b = tune().a, heard().a; t = np.arange(int(R * 0.9)) / R; room = rng.normal(size=(len(t), 2)) * np.exp(-t * 6.5)[:, None]; room = np.stack([sosfilt(butter(1, (250, 3800), "band", fs=R, output="sos"), room[:, k]) for k in (0, 1)], 1); room /= np.sqrt((room ** 2).sum(0)); dry = a * 0.72 + b * 1.9; wet = np.stack([fftconvolve(dry[:, k], room[:, k])[:len(dry)] for k in (0, 1)], 1)
    y = dry + 0.16 * wet; y = y[:int(R * LONG)]; y *= np.minimum(1, np.arange(len(y)) / (0.15 * R))[:, None] * np.clip((len(y) - np.arange(len(y))) / (0.9 * R), 0, 1)[:, None]; y = np.tanh(y / np.abs(y).max() * 1.35) * 0.80; p = "/tmp/little.wav"
    with wave.open(p, "wb") as f: f.setnchannels(2); f.setsampwidth(2); f.setframerate(R); f.writeframes((y * 32767).astype(np.int16).tobytes())
    if len(sys.argv) > 2: subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", sys.argv[1], "-i", p, "-c:v", "libx264", "-crf", sys.argv[3] if len(sys.argv) > 3 else "18", "-preset", "slow", "-pix_fmt", "yuv420p", "-c:a", "aac", "-b:a", "160k", "-shortest", "-movflags", "+faststart", sys.argv[2]], check=True)
