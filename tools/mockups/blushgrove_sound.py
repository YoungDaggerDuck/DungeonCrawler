# The sound of the Blushgrove's film: a small tune of our own, plucked, five notes to the octave, over long soft chords, and what is heard there: footsteps on grass, stone and boards, the key as it is pressed, leaves picked, tea poured, crumbs on the water, somebody stepping into the spring, the bells one after the other, the fire,
# the bamboo that knocks, birds while it is light and crickets when it is not, a chime for every lantern that is lit, the cat. Steps, birds, leaves, flames and the chest are the game's own sounds (build/sounds/effects); the rest is a sketch in Python, to be made again with the game's own instruments (src/Game.Client/Audio) if
# the owner likes it. Every moment is taken from the film's own scenes (blushgrove_film.py).
#
#   python3 -W ignore tools/mockups/blushgrove_sound.py film.mp4 out.mp4 [crf]

import os
import subprocess
import sys
import wave

import numpy as np
from scipy.signal import butter, fftconvolve, lfilter, sosfilt

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import blushgrove as BG  # noqa: E402
from blushgrove_film import BATHE, BESIDE, COME, DOWN, DRINK, END, FLAME, FOXWAY, GIVE, HAT, HEART, HUNG, INTO, LAST, LATER, LIGHTS, LIT_, OFFER, OPEN, OUT, OVER, PEARL, PICK, PICKS, POLE, ROBE, RUNG, SHOES, START, TAKE, THROW, TUNE, UP, WAKE, WHOLE, along, at_  # noqa: E402
from gifts import HOLD  # noqa: E402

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
    m = Mix(); beat = LONG / 32 / 4; D, Bm, G, A, Em = (50, 57, 62, 66), (47, 54, 62, 66), (43, 55, 59, 62), (45, 57, 61, 64), (40, 55, 59, 64)
    bars = (D, Bm, G, A, D, Bm, G, A, Em, A, G, D, G, None, None, None, D, G, D, G, Em, A, Bm, G, A, D, Bm, G, Em, A, D, D)
    song = ("74 . 78 . 83 . 76 .|81 . . . 78 . 76 .|74 . 71 . 69 . 71 .|76 . . . 73 . . .|74 . 78 . 83 . 76 .|81 . 83 81 78 . 74 .|71 . 74 . 76 . 74 71|69 . . . . . . .|67 . 71 . 74 . 71 .|73 . 76 . 81 . 76 .|71 . 74 76 . 78 . .|81 . 78 76 . 74 . .|71 . . . . . . .|. . . . . . . .|. . . . . . . .|. . . . . . . .|"
            "62 . 66 . 69 . . .|71 . . 69 66 . 64 .|62 . 66 . 71 . 69 .|67 . 66 . 64 . 62 .|67 . 71 . 74 . 71 .|73 . 76 . . . 69 .|74 . 78 . 81 . 78 .|78 . 76 . 74 . 71 .|76 . 78 . 81 . 85 .|74 . 78 . 83 . 86 .|81 . 78 . 83 . 86 .|83 . 81 . 78 . 74 .|76 . 83 . 88 . 83 .|76 . 78 . 81 . 85 .|86 . . . 81 . 78 .|74 . . . . . . .").split("|")
    for b, (ch, line) in enumerate(zip(bars, song)):
        T = b * 4 * beat + 0.3; late = b >= 25; low = 16 <= b < 20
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
    m = Mix(); N = len(m.a); t = np.arange(N) / R; band = lambda y, a, b: sosfilt(butter(2, (a, b), "band", fs=R, output="sos"), y); noise = lambda n: rng.normal(size=n); slow = lambda a, s: np.interp(t, np.arange(0, LONG + 5, a), np.random.default_rng(s).random(int((LONG + 5) / a) + 1)[:len(np.arange(0, LONG + 5, a))])
    def through(**how):
        """How loud something is, scene by scene, going over from each to the next in half a second."""
        k = []; last = 0.0
        for n, T in START.items(): v = how.get(n, 0.0); k += [(T - 0.2, last), (T + 0.3, v)]; last = v
        return np.interp(t, [q[0] for q in k], [q[1] for q in k])
    def puff(q, long, a, b, loud, side=0.0, shape=2.0): n = int(R * long); m.add(band(noise(n), a, b) * np.sin(np.pi * np.arange(n) / n) ** shape, q, loud, side)
    # water, near and far; the breath of the place
    near = through(way=0.12, tea=0.07, house=0.03, koi=1.0, source=1.0, bath=0.75, bells=0.12, evening=0.02, lanterns=0.16, shrine=0.08, wakes=0.20, all=0.55); w = noise(N)
    m.add((band(noise(N), 300, 2600) * (0.75 + 0.25 * slow(0.09, 5)) + 0.45 * band(noise(N), 2600, 6500) * slow(0.05, 6)) * through(koi=0.05, source=1.0, bath=0.06), 0, 0.085, 0.1)        # the fall itself, a broad soft rush
    m.add((band(w, 500, 1400) * slow(0.11, 1) ** 2 + 0.6 * band(w, 1500, 3200) * slow(0.07, 2) ** 3) * near, 0, 0.075, 0.2); m.add(band(noise(N), 180, 620) * (0.3 + slow(2.3, 3)), 0, 0.020); tt = np.arange(int(R * 0.5)) / R
    for q in BG.POURS:
        if q > LONG - 3: break
        k = float(np.interp(q + 1.1, t[::4410], near[::4410])); tok = np.sin(2 * np.pi * 540 * tt) * np.exp(-26 * tt) + 0.6 * np.sin(2 * np.pi * 905 * tt) * np.exp(-40 * tt) + 0.3 * np.sin(2 * np.pi * 1490 * tt) * np.exp(-70 * tt); m.add(tok * np.minimum(1, tt / 0.001), q + 1.11, 0.16 * (0.10 + 0.70 * k), 0.15); puff(q + 0.3, 0.8, 700, 2600, 0.05 * k, 0.15, 1.0)
    # feet: one step to fourteen pixels of the way, on whatever lies there
    for path, end, kind in ((UP, "tea", lambda x, y: "stone"), (PICK, "house", lambda x, y: "grass"), (INTO, "koi", lambda x, y: "stone" if 400 < y < 446 or y > 470 else "wood" if y <= 432 else "grass"), (OVER, "source", lambda x, y: "wood" if y < 606 else "grass"), (BESIDE, "bath", lambda x, y: "grass"), (DOWN, "bells", lambda x, y: "stone"), (RUNG, "evening", lambda x, y: "grass"),
                            (OUT, "lanterns", lambda x, y: "wood" if y < 432 else "stone"), (FLAME, "shrine", lambda x, y: "stone" if y > 510 or x < 420 else "grass"), (OFFER, "wakes", lambda x, y: "stone"), (COME, "all", lambda x, y: "grass")):
        gone, last, n = 0.0, np.array(path[0][1]), 0
        for q in np.arange(path[0][0], min(at_(end, -0.2), path[-2][0]), 0.02):
            p = np.array(along(q, *path)); gone += float(np.hypot(*(p - last))); last = p
            if gone > 14: gone = 0; n += 1; k = kind(*p); m.add(of("step.%s-%d" % (k, 1 + n % 4)), q, 0.20 if k != "wood" else 0.26, 0.12 * (-1) ** n)
    for k, q in enumerate((0.8, 3.1, 5.6, at_("tea", 1.2), at_("tea", 4.4), at_("house", 1.0), at_("koi", 0.9), at_("koi", 4.8), at_("bath", 0.7), at_("bath", 3.8))): m.add(of("bird.song-%d" % (1 + k % 4) if k % 2 else "bird.far-%d" % (1 + k % 4)), q, 0.32, (-0.6, 0.5, -0.2, 0.7)[k % 4])
    # every press of the key, every click: a small dry tap
    tap = np.sin(2 * np.pi * 1750 * tt[:4000]) * np.exp(-190 * tt[:4000]) + 0.7 * np.sin(2 * np.pi * 620 * tt[:4000]) * np.exp(-90 * tt[:4000])
    for q in [at_("way", 4.75), at_("house", GIVE), at_("house", DRINK), at_("house", HAT), at_("koi", THROW), at_("bath", BATHE), at_("bells", OPEN), at_("evening", TAKE), at_("lanterns", POLE), at_("lanterns", HUNG), at_("shrine", LIT_), at_("shrine", LAST), at_("wakes", WAKE)] + [at_("tea", q) for q in PICKS] + [at_("bells", q) for q, _ in TUNE] + [at_("lanterns", q) for q, _ in LIGHTS.values()]: m.add(tap * np.minimum(1, tt[:4000] / 0.0006), q, 0.075)
    # what comes of it: a thought, leaves, tea, crumbs, a splash
    for n_, q in ((79, 0.10), (83, 0.20)): m.add(bell(n_, 0.9), at_("way", 4.75 + q), 0.030)
    for q in PICKS:
        for k in range(3): m.add(of("pick.leaf-%d" % (1 + k)), at_("tea", q + 0.02 + 0.11 * k), 0.27, 0.15)
    for k in range(3): m.add(of("pick.leaf-%d" % (1 + k)), at_("house", GIVE + 0.05 + 0.12 * k), 0.22)
    n = int(R * 1.6); u = np.arange(n) / n; m.add(band(noise(n), 500, 1500) * np.sin(np.pi * u) ** 0.5 * (0.6 + 0.4 * np.sin(2 * np.pi * (14 + 10 * u) * u * 1.6)) + 0.25 * np.sin(2 * np.pi * np.cumsum(420 + 520 * u) / R) * np.sin(np.pi * u) * (0.5 + 0.5 * np.sin(2 * np.pi * 17 * u)), at_("house", GIVE + 0.75), 0.09, -0.1); m.add(bell(93, 0.5), at_("house", 7.35), 0.035, 0.1)
    for n_, q in ((74, 0.45), (78, 0.60), (81, 0.75)): m.add(bell(n_, 1.4), at_("house", DRINK + q), 0.035)
    e = np.arange(int(R * 0.16)) / R
    for k, (q, x, _) in enumerate(BG.PLOPS): m.add(np.sin(2 * np.pi * np.cumsum(900 + 500 * (k % 3) + 2600 * e) / R) * np.exp(-34 * e) * np.minimum(1, e / 0.002), q, 0.045, -0.3 + 0.05 * k)
    puff(at_("bath", BATHE + 0.55), 0.55, 260, 1900, 0.20, 0.0, 0.7); puff(at_("bath", BATHE + 0.62), 1.3, 900, 4200, 0.055, 0.0, 0.5)
    # a gift: five notes up as it is held up, a rustle and a small chime as it is put on; the koi that brings the pearl; the last piece, and the petals; the old cherry's heart, which beats twice
    for scene, T_, worn in (("house", HAT, True), ("koi", PEARL, False), ("bells", ROBE, True), ("shrine", SHOES, True), ("wakes", HEART, False)):
        for k, n_ in enumerate((74, 78, 81, 86, 90)): m.add(bell(n_, 2.6), at_(scene, T_ + 0.42 + 0.085 * k), 0.066, -0.3 + 0.15 * k); m.add(pluck(n_ - 12, 1.8, 0.5, k), at_(scene, T_ + 0.42 + 0.085 * k), 0.075, 0.2 - 0.1 * k)
        puff(at_(scene, T_ + 0.05), 0.5, 700, 3600, 0.035, 0.0, 1.2); m.add(bell(93, 1.8), at_(scene, T_ + HOLD + 0.12), 0.045)
        if worn: puff(at_(scene, T_ + HOLD + 0.04), 0.35, 500, 2600, 0.075, 0.0, 1.0)
    puff(at_("koi", PEARL - 0.42), 0.4, 300, 2200, 0.15, -0.2, 0.7); puff(at_("koi", PEARL + 0.40), 0.6, 260, 1900, 0.19, -0.25, 0.7); m.add(bell(69, 3.2), at_("shrine", WHOLE), 0.06)
    for k, n_ in enumerate((74, 78, 81, 83, 86, 90, 93, 95, 98)): m.add(bell(n_, 2.4), at_("shrine", WHOLE + 0.07 * k), 0.040, -0.5 + 0.12 * k)
    for q in (0.06, 0.40): n = int(R * 0.30); u = np.arange(n) / R; m.add(np.sin(2 * np.pi * np.cumsum(46 + 50 * np.exp(-u * 26)) / R) * np.exp(-11 * u) * np.minimum(1, u / 0.004), at_("wakes", HEART + HOLD + q), 0.42)
    for scene, T_, many, each in (("house", DRINK + 0.35, 3, 0.42), ("bath", BATHE + 0.9, 4, 0.75)):                                # a heart that fills
        for k in range(many): m.add(bell((81, 83, 86, 90)[k], 1.0), at_(scene, T_ + each * (k + 1)), 0.030)
    # the hearth and the kettle, twice; the cloth in the door; the flame that is taken
    fire = through(house=0.45, evening=0.6); crack = np.zeros(N); at = (rng.random(700) * LONG) * R; crack[at.astype(int)] = rng.random(700) ** 3; m.add((band(crack, 900, 5000) * 9 + band(noise(N), 90, 400) * 0.06 + band(noise(N), 2600, 5200) * 0.012) * fire, 0, 0.5, 0.05)
    for q in (at_("house", 1.4), at_("evening", 4.7)): puff(q, 0.45, 900, 3800, 0.055)
    m.add(of("lamp.flares-1"), at_("evening", TAKE + 0.05), 0.5)
    for (q, k) in TUNE: y = bell((74, 76, 78, 81, 83)[k], 3.4); m.add(y, at_("bells", q), 0.15, (0, 0.5, 0.35, -0.35, -0.5)[k]); m.add(bell((74, 76, 78, 81, 83)[k] - 12, 3.0), at_("bells", q), 0.05)
    up = TUNE[-1][0] + 0.75; puff(at_("bells", up), 1.1, 50, 220, 0.35, 0.0, 1.0); m.add(of("stone.grinds-1"), at_("bells", up), 0.4); m.add(of("coffer.opens-1"), at_("bells", OPEN + 0.03), 0.5)
    for k, n_ in enumerate((81, 86, 90, 93)): m.add(bell(n_, 2.2), at_("bells", OPEN + 0.35 + 0.10 * k), 0.035, (-0.3, 0.3)[k % 2])
    night = through(bells=0.7, evening=0.35, lanterns=1.0, shrine=1.0, wakes=0.8, all=0.9)
    for f, r, s_, sd in ((4150, 17, 0.9, -0.6), (4480, 15, 1.3, 0.6)): m.add(np.sin(2 * np.pi * f * t) * np.clip(np.sin(2 * np.pi * r * t), 0, 1) ** 2 * (np.sin(2 * np.pi * t / s_) > 0.1) * night, 0, 0.0055, sd)
    # a flame and a chime for each lantern as it is lit; along a cord they run one after the other
    chime = lambda j, q, loud=0.034: m.add(bell((86, 88, 90, 93, 95)[(j * 3) % 5], 1.6), q, loud, (-0.5, 0.4, 0, 0.6)[j % 4])
    for j, (q, _) in LIGHTS.items(): chime(j, at_("lanterns", q + 0.04)); m.add(of("lamp.flares-%d" % (1 + j % 2)), at_("lanterns", q + 0.02), 0.24)
    for q0, many, long in ((POLE, 6, 1.2), (HUNG, 6, 0.7)):
        m.add(of("lamp.flares-1"), at_("lanterns", q0 + 0.02), 0.24)
        for k in range(many): m.add(bell((81, 83, 86, 88, 90, 93)[k], 1.6), at_("lanterns", q0 + 0.08 + long * k / many), 0.030, -0.4 + 0.16 * k)
    # the altar; the fox of light, that comes with a breath of high notes and whose feet ring where they are set
    m.add(of("lamp.flares-2"), at_("shrine", LIT_ + 0.03), 0.55); m.add(bell(62, 4.0), at_("shrine", LIT_ + 0.05), 0.10); m.add(bell(69, 3.4), at_("shrine", LIT_ + 0.05), 0.05)
    for n_, q in ((1200, 0.55), (1600, 0.72), (2100, 0.90), (2400, 1.15)): e = np.arange(int(R * 1.8)) / R; m.add(np.sin(2 * np.pi * n_ * e * (1 + 0.004 * np.sin(2 * np.pi * 6 * e))) * np.exp(-2.4 * e) * np.minimum(1, e / 0.05), at_("shrine", LIT_ + q), 0.022, -0.4)
    for k, q in enumerate(np.arange(FOXWAY[0][0] + 0.2, FOXWAY[1][0], 0.36)): m.add(bell((98, 102, 95, 100)[k % 4], 0.8), q, 0.010, -0.4 + 0.08 * k)
    chime(17, at_("shrine", LAST + 0.04), 0.045); m.add(of("lamp.flares-1"), at_("shrine", LAST + 0.02), 0.3)
    for k in range(14): m.add(bell((74, 78, 81, 83, 86, 90, 93, 95, 98)[min(8, k)], 2.6), at_("wakes", WAKE + 0.10 + 0.17 * k), 0.042, (-0.6, 0.6, -0.3, 0.3)[k % 4])
    purr = band(noise(N), 60, 260) * (0.35 + 0.65 * np.clip(np.sin(2 * np.pi * 24 * t), 0, 1)) * (0.6 + 0.4 * np.sin(2 * np.pi * t / 2.6)) * np.interp(t, [at_("wakes", 7.6 + LATER), at_("wakes", 8.4 + LATER), at_("all", 0), at_("all", 3)], [0, 1, 0.6, 0]); m.add(purr, 0, 0.13, -0.05); return m


def held(y, share=0.52):
    """The few loudest moments held back a little, softly, so that the whole can be heard well."""
    from scipy.ndimage import maximum_filter1d, uniform_filter1d
    e = np.abs(y).max(1); e = maximum_filter1d(e, int(R * 0.05)); g = np.minimum(1.0, share * e.max() / np.maximum(e, 1e-9)); return y * uniform_filter1d(uniform_filter1d(g, int(R * 0.05)), int(R * 0.05))[:, None]


def finished(path):
    a, b = tune().a, heard().a; n = int(R * 2.6); t = np.arange(n) / R; room = np.stack([np.random.default_rng(k).normal(size=n) * np.exp(-2.6 * t) for k in (1, 2)], 1); room = np.stack([lfilter([0.35], [1, -0.65], room[:, k]) for k in (0, 1)], 1); room /= np.sqrt((room ** 2).sum(0)); wet = np.stack([fftconvolve(a[:, k] + 0.35 * b[:, k], room[:, k])[:len(a)] for k in (0, 1)], 1); y = (a + b + 0.42 * wet)[:int(R * LONG)]; t = np.arange(len(y)) / R; y *= np.clip(np.minimum(t / 0.5, (LONG - t) / 1.6), 0, 1)[:, None]; y = held(y); y *= 0.56 / np.abs(y).max(); print("rms %.1f dB, dc %.5f" % (20 * np.log10(np.sqrt((y ** 2).mean())), y.mean()))
    for k in range(0, int(LONG), 8): q = y[k * R:(k + 8) * R]; print("%3d s: %.1f dB" % (k, 20 * np.log10(np.sqrt((q ** 2).mean()) + 1e-9)))
    with wave.open(path, "wb") as f: f.setnchannels(2); f.setsampwidth(2); f.setframerate(R); f.writeframes((y * 32767).astype(np.int16).tobytes())


if __name__ == "__main__":
    finished("/tmp/blush.wav")
    if len(sys.argv) > 2: subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", sys.argv[1], "-i", "/tmp/blush.wav", *(["-c:v", "libx264", "-preset", "medium", "-crf", sys.argv[3], "-pix_fmt", "yuv420p"] if len(sys.argv) > 3 else ["-c:v", "copy"]), "-c:a", "aac", "-b:a", "160k", "-movflags", "+faststart", "-shortest", sys.argv[2]], check=True)
