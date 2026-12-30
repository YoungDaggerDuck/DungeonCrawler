# A film of the arc: who strikes, those round them, what is said over it.
import os

from arc import *
from figs import ROOT
import subprocess
from multiprocessing import Pool
B_ = os.path.join(ROOT, 'build', 'shots', 'stages', '')
def pic_(d, n): return np.asarray(Image.open(B_ + d + '/' + n + '.png').convert('RGB')).astype(float)
@lru_cache(None)
def ground(kind):
    if kind == 'grass':
        g = pic_('glade', 'ground') * np.clip(pic_('glade', 'light') / 128, 0, 1); rng = np.random.default_rng(5); n = 12; o = np.zeros((n * 16, n * 16, 3)); tiles = [(x, y) for x in range(5, 8) for y in range(9, 17)] + [(x, y) for x in range(26, 30) for y in range(9, 17)]
        for j in range(n):
            for i in range(n): x, y = tiles[rng.integers(len(tiles))]; o[j * 16:j * 16 + 16, i * 16:i * 16 + 16] = g[y * 16:y * 16 + 16, x * 16:x * 16 + 16]
        return o[4:4 + H, 4:4 + W]
    d, x, y, l = dict(stone=('floor-stone', 24, 160, (1.10, .98, .82)), loam=('floor-loam', 144, 220, (1.12, 1.0, .84)))[kind]; g = pic_(d, 'ground')[y:y + H, x:x + W] * np.array(l); yy, xx = np.mgrid[:H, :W]; q = np.hypot((xx - CX) / 108, (yy - CY) / 96); f = np.clip(1.08 - 0.5 * np.floor(q * 7) / 7, .50, 1.06); return np.clip(g * f[..., None], 0, 255)
@lru_cache(None)
def slime(kind, w, h): s = SL.slime(kind, w, h, t=0, ring=False); return s.on.copy(), s.rgb.copy(), s.ox, s.oy
KIND = ['moss']
def beast(x, y, age, beat, j):
    def one(im):
        w, h = 15, 12; hue = None
        if age is not None and 0 <= age < 13: k = age; w, h = (19, 9) if k < 4 else (13, 14) if k < 9 else (16, 11); hue = (1, 1, 1) if k < 3 else (1.0, .30, .24) if k < 7 else None
        elif math.sin(beat * .11 + j * 1.7) > .2: w, h = 14, 13
        on, c, ox, oy = slime(KIND[0], w, h); ys, xs = np.nonzero(on); c = c[ys, xs].astype(float)
        if hue: q = .85 if hue == (1, 1, 1) else .55; c = c * (1 - q) + np.array(hue) * 255 * q
        Y, Z = ys + int(round(y)) - oy, xs + int(round(x)) - ox; ok = (Y >= 0) & (Y < H) & (Z >= 0) & (Z < W); im[Y[ok], Z[ok]] = c[ok]
    return one


def meets(w, kind, a, s, g):
    """How many ticks into a stroke it meets whoever stands that way; None if it does not."""
    d = wrap(g - a); go, fly = times(w)
    if kind == "cut": return go + 1 + d * s / 75 if abs(d) < 82 else None
    if kind == "lunge": return go + 3 if abs(d) < 20 else None
    if kind == "smash": return go + 5 + 2 if abs(d) < 28 else None
    n = 10 + round(3 * w.heavy)
    for k in np.arange(0, n, .25):
        v = (k + 1) / n; on = -140 + 372 * (.25 * v + .75 * ease(v))
        if on >= ((d * s + 140) % 360) - 140: return go + 2 + k
    return None


OUTW, OUTH, TOP = 960, 912, 104; CROPS = {8: (28, 28, 148, 142), 6: (8, 8, 168, 160)}
@lru_cache(None)
def head(text):
    im = Image.new('RGB', (OUTW, TOP), (22, 22, 28)); d = ImageDraw.Draw(im); d.text((20, 10), text[0], font=ImageFont.truetype(FB, 42), fill=(250, 226, 164)); d.text((22, 64), text[1], font=ImageFont.truetype(FB, 25), fill=(200, 196, 212)); return np.asarray(im)


def frame(job):
    name, ground_, a, s, t, prev, kind, hits, beat, text, foes, K = job; w = arm(name); im = ground(ground_).copy(); far = w.reach * .78 if name != "Iron sword" else w.reach * .84; who = []
    for j, g in enumerate(foes):
        age = hits[j]; push = 5.0 * ease(age / 4) * (1 - smooth((age - 9) / 12)) if age is not None and age >= 0 else 0; r = far + push; x, y = CX + r * math.cos(rad(g)), CY + r * math.sin(rad(g)) * .96; who.append((x, y, beast(x, y, age, beat, j)))
    if t is None:
        arr, ox, oy, _ = figure(way=facing(a)); yy, xx = np.mgrid[:H, :W]
        for x, y, _ in who: im[((xx - x) / 7.5) ** 2 + ((yy - y) / 3.0) ** 2 <= 1] *= .70
        im[((xx - CX) / 7.2) ** 2 + ((yy - CY) / 2.9) ** 2 <= 1] *= .68
        for x, y, one in sorted(who, key=lambda q: q[1]):
            if y <= CY: one(im)
        blit(im, arr, CX - ox, CY - oy)
        for x, y, one in sorted(who, key=lambda q: q[1]):
            if y > CY: one(im)
        m = None
    else: m = draw(im, w, a, s, t, prev, kind, who)
    im = np.clip(im, 0, 255).astype(np.uint8)
    if m is not None and m.shake > .3: q = int(round(m.shake)) * (1 if int(beat) % 2 else -1); im = np.roll(im, q, 0)
    x0, y0, x1, y1 = CROPS[K]; return np.concatenate([head(text), np.kron(im[y0:y1, x0:x1], np.ones((K, K, 1), np.uint8))], 0).tobytes()


RING = tuple(range(20, 380, 45))
class Story:
    def __init__(s): s.jobs = []; s.beat = 0
    def rest(s, name, ground_, a, n, text, foes=RING, hits=None, K=6):
        for i in range(n): s.jobs.append((name, ground_, a, 1, None, None, "cut", [None if h is None else h + i for h in (hits or [None] * len(foes))], s.beat, text, foes, K)); s.beat += 1
    def go(s, name, ground_, turns, text, pace=1.0, foes=RING, calm=10, after=14, K=6):
        """turns: (aim, side, kind) one after another."""
        w = arm(name); when = [None] * len(foes); now = 0.0; prev = None; s.rest(name, ground_, turns[0][0], calm, text, foes, None, K)
        for i, (a, side, kind) in enumerate(turns):
            n = lasts(w, kind); more = i + 1 < len(turns); n_ = n if not more else dict(cut=w.lasts - (3 if name != "Old Stone's Tooth" else 8), spin=n - 2, lunge=n - 2, smash=n - 6)[kind]; met = [meets(w, kind, a, side, g) for g in foes]; first = min([m for m in met if m is not None], default=99); t = 0.0; held = False; slow_to = times(w)[0] + times(w)[1] + dict(cut=6, spin=16, lunge=10, smash=12)[kind]
            while t < n_:
                for j, m in enumerate(met):
                    if m is not None and m <= t < m + pace + 1e-6 and (when[j] is None or now - when[j] > 6): when[j] = now
                job = (name, ground_, a, side, int(t) if pace >= 1 else t, prev, kind, [None if v is None else now - v for v in when], s.beat, text, foes, K); s.jobs += [job]
                if not held and t >= first + 1 and pace >= 1: s.jobs += [job] * (2 + round(3 * w.heavy)); held = True
                q = pace if pace >= 1 or t < slow_to else 1.0; t += q; now += q; s.beat += q
            e = ends(kind, a, side); prev = None
            if more and e: na, ns, _ = turns[i + 1]; prev = tuple(wrap(ns * (a + side * q - na)) for q in e)
        s.rest(name, ground_, turns[-1][0], after, text, foes, [None if v is None else now - v for v in when], K)


def play(story, path, crf=19):
    jobs = story.jobs; print(len(jobs), "frames", round(len(jobs) / 60, 1), "s"); keys, order, last = {}, [], []
    for j in jobs:
        k = repr(j)
        if k not in keys: keys[k] = len(order); order.append(j)
        last.append(keys[k])
    # the figures first, in one go, so that both workers have them
    for j in order:
        name, _, a, s, t, prev, kind = j[:7]
        if t is None: figure(way=facing(a))
        else: w = arm(name); stand(KINDS[kind](w, a, s, t, prev), w, a, s)
    save(); w_, h_ = OUTW, OUTH + TOP
    p = subprocess.Popen(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', '%dx%d' % (w_, h_), '-r', '60', '-i', '-', '-c:v', 'libx264', '-preset', 'medium', '-crf', str(crf), '-pix_fmt', 'yuv420p', '-movflags', '+faststart', path], stdin=subprocess.PIPE); need = {}
    for q in last: need[q] = need.get(q, 0) + 1
    with Pool(2) as pool:
        it = pool.imap(frame, order, chunksize=8); kept = {}; at = 0
        for q in last:
            while at <= q: kept[at] = next(it); at += 1
            p.stdin.write(kept[q]); need[q] -= 1
            if not need[q]: del kept[q]
    p.stdin.close(); p.wait(); print("done", path)
