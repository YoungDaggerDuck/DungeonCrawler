# Two swords that are alive while they are held: three ways of each beside the sword as it is. Everything else of the stroke is as it was.
import sys

from film import *
import living as LV
from turn import Blade


class Living(Blade):
    """A blade that may bend: `bend` degrees at its point, nothing at the hand."""
    def bent(s, deg, bend=0.0, size=1.0, mirrored=False):
        key = (round(deg / 3) * 3 % 360, round(bend / 3) * 3, round(size, 2), mirrored)
        if key in s.cache: return s.cache[key]
        deg, bend = key[0], key[1]; R = int(s.long * max(1, size) + 16); n = 2 * R + 1; sub = (np.arange(3) - 1) / 3.0; g = np.arange(n) - R
        X = g[None, :, None, None] + sub[None, None, None, :]; Y = g[:, None, None, None] + sub[None, None, :, None]; X, Y = np.broadcast_arrays(X, Y)
        r = np.hypot(X, Y); t = np.radians(deg + bend * np.clip((r - 6) / s.long, 0, 1.3) ** 1.5); al = (X * np.cos(t) + Y * np.sin(t)) / size; ac = -X * np.sin(t) + Y * np.cos(t)
        if mirrored: ac = -ac
        b = math.radians(-135); ox = al * math.cos(b) - ac * math.sin(b); oy = al * math.sin(b) + ac * math.cos(b); ix = np.floor((ox + s.hx) * 8).astype(int); iy = np.floor((oy + s.hy) * 8).astype(int); H_, W_ = s.big.shape; ok = (ix >= 0) & (ix < W_) & (iy >= 0) & (iy < H_)
        v = np.where(ok, s.big[np.clip(iy, 0, H_ - 1), np.clip(ix, 0, W_ - 1)], -1).reshape(n, n, 9); out = np.zeros((n, n, 4), np.uint8)
        for yy, xx in zip(*np.nonzero((v >= 0).sum(-1) >= 5)): q = v[yy, xx]; q = q[q >= 0]; c, k = np.unique(q, return_counts=True); best = c[k == k.max()]; col = v[yy, xx, 4] if v[yy, xx, 4] in best else best[0]; out[yy, xx] = (col >> 16, col >> 8 & 255, col & 255, 255)
        s.cache[key] = (out, R); return s.cache[key]


WAYS = dict(fire=("Fifth Ember", LV.FIRE, 4.3, 14), water=("Tidecutter", LV.WATER, 4.0, 20)); BLADES = {}
def blade(which, j, beat):
    name, ways, pace, _ = WAYS[which]; n = 1 if j == 0 else LV.NF if which == "fire" else LV.NW; t = int(beat / pace) % n
    if (which, j, t) not in BLADES: BLADES[which, j, t] = Living(ways[j][1]() if j == 0 else ways[j][1](t), arm(name).blade_held)
    return BLADES[which, j, t], t
for n_, h_ in (("Fifth Ember", 11), ("Tidecutter", 8)): arm(n_).blade_held = h_
FL = [[[None if ch == "." else np.array(rgb(LV.F[int(ch)]), float) for ch in r] for r in f.split("\n")] for f in LV.FLAMES]
def put(im, x, y, c, a=1.0):
    if 0 <= x < W and 0 <= y < H: im[y, x] = im[y, x] * (1 - a) + np.asarray(c, float) * a


def scene(im, which, j, a, s, t, prev, beat):
    """One stroke at `t`, in the way `j`; what is held lives by `beat`."""
    name, _, _, soft = WAYS[which]; w = arm(name); m = cut(w, a, s, t, prev); arr, ox, oy, hx, hy, near = stand(m, w, a, s); X, Y = CX + m.dx, CY + m.dy; cy = Y - CHEST - 1; yy, xx = np.mgrid[:H, :W]; go, fly = times(w); k = t - go
    for o in m.round: sh = np.roll(o[..., 3] > .5, 9, 0); sh[:9] = False; im[sh] *= .84
    im[((xx - X) / 7.2) ** 2 + ((yy - Y) / 2.9) ** 2 <= 1] *= .68; beyond = np.broadcast_to(yy < cy, (H, W))
    for o in m.round: lay(im, o, beyond)
    b, tt = blade(which, j, beat); bend = 0.0
    if j >= 2 and m.sword: bend = s * soft * math.sin(math.pi * smooth((t + 1) / go)) if k < 0 else s * soft * 1.2 * math.exp(-(k - fly) / 5.0) * math.cos((k - fly) * .5)
    def sword():
        d = a + s * m.sword[0]; px, py = round(X) + hx, round(Y - m.up) + hy
        if which == "fire" and j == 3:
            for x, y, g, turned in LV.flames(tt, d + bend * .6, b.long):
                rows = FL[g]; x0, y0 = int(round(px + x)) - 2, int(round(py + y)) - len(rows) + 1
                for q, r in enumerate(rows):
                    for i, c in enumerate(r[::-1] if turned else r):
                        if c is not None: put(im, x0 + i, y0 + q, c)
        p, R = b.bent(d, bend, m.sword[1], s < 0); blit(im, p, px - R, py - R)
        if which == "water" and j == 3:
            for x, y, g in LV.drips(tt, d + bend * .6, b.long):
                f = .16 * g * g; Yf = py + y + 10                                    # as it falls, and where it meets the floor
                if py + y + f < Yf: put(im, int(round(px + x)), int(round(py + y + f)), rgb(LV.T[5])); put(im, int(round(px + x)), int(round(py + y + f)) - 1, rgb(LV.T[3]))
                elif g < 11:
                    for dx in (-2, 2) if g % 2 else (-1, 1): put(im, int(round(px + x)) + dx, int(round(Yf)), rgb(LV.T[4]))
    front = near > -1.0
    if m.sword and not front: sword()
    blit(im, arr, round(X) - ox, round(Y - m.up) - oy)
    if m.sword and front: sword(); q = arr.copy(); q[..., 3] = 0; i, l = hx + ox, hy + oy; q[max(0, l - 1):l + 2, max(0, i - 1):i + 2, 3] = arr[max(0, l - 1):l + 2, max(0, i - 1):i + 2, 3]; blit(im, q, round(X) - ox, round(Y - m.up) - oy)
    for o in m.round: lay(im, o, ~beyond)
    for x, y, c, z in m.bits:
        for q in range(z):
            for i in range(z): put(im, int(round(x)) + i, int(round(y)) + q, c)
    return m


Z, X0, Y0, CW, CH, HEAD = 5, 34, 31, 108, 108, 96
SAY = dict(fire=("The fire sword", ("As it is", "1  Flames lick off it", "2  All of it is one flame", "3  Burns upward, like a torch")), water=("The wave sword", ("As it is", "1  Light and foam run down it", "2  Waves roll along it", "3  A ribbon of water, dripping")))
@lru_cache(None)
def title(which, line):
    im = Image.new("RGB", (2 * CW * Z, HEAD), (22, 22, 28)); d = ImageDraw.Draw(im); d.text((20, 8), SAY[which][0], font=ImageFont.truetype(FB, 42), fill=(250, 226, 164)); d.text((22, 60), line, font=ImageFont.truetype(FB, 24), fill=(200, 196, 212)); return np.asarray(im)
@lru_cache(None)
def label(which, j):
    im = Image.new("RGBA", (CW * Z, 44), (0, 0, 0, 0)); d = ImageDraw.Draw(im); f = ImageFont.truetype(FB, 26); d.rectangle((0, 4, 24 + d.textlength(SAY[which][1][j], font=f), 44), fill=(22, 22, 28, 215)); d.text((12, 8), SAY[which][1][j], font=f, fill=(255, 255, 255, 255)); return np.asarray(im)
def picture(job):
    which, line, a, s, t, prev, beat, g = job; out = np.zeros((2 * CH * Z, 2 * CW * Z, 3), np.uint8)
    for j in range(4):
        im = ground(g).copy(); scene(im, which, j, a, s, t, prev, beat); q = np.kron(np.clip(im, 0, 255).astype(np.uint8)[Y0:Y0 + CH, X0:X0 + CW], np.ones((Z, Z, 1), np.uint8)); l = label(which, j).astype(float); al = l[..., 3:] / 255; q[-44:] = (q[-44:] * (1 - al) + l[..., :3] * al).astype(np.uint8); y, x = j // 2 * CH * Z, j % 2 * CW * Z; out[y:y + CH * Z, x:x + CW * Z] = q
    out[CH * Z - 2:CH * Z + 2] = (22, 22, 28); out[:, CW * Z - 2:CW * Z + 2] = (22, 22, 28); return np.concatenate([title(which, line), out], 0).tobytes()


def story(which):
    w = arm(WAYS[which][0]); g = "stone" if which == "fire" else "grass"; jobs = []; beat = [0.0]
    def go(a, s, prev, line, pace, hold):
        t = 0.0
        while t < w.lasts: jobs.append((which, line, a, s, t if pace < 1 else int(t), prev, beat[0], g)); t += pace; beat[0] += pace
        for i in range(hold): jobs.append((which, line, a, s, w.lasts - 1, prev, beat[0], g)); beat[0] += 1
        E = end_of(a, s); return E
    def pair(a, line, pace, hold, first=1):
        E = go(a, first, None, line, pace, 0); prev = tuple(wrap(-first * (a + first * q - a)) for q in E); go(a, -first, prev, line, pace, hold)
    pair(20, "right, left, and held", 1, 80); pair(110, "right, left, and held", 1, 80); pair(180, "right, left, and held", 1, 80, -1); pair(20, "slow", .3, 110); return jobs
if __name__ == "__main__":
    if sys.argv[1] == "sheet":
        which = sys.argv[3]; w = arm(WAYS[which][0]); ts = [int(q) for q in sys.argv[4].split(",")]; aims = [int(q) for q in sys.argv[5].split(",")]; z = 4; cw, ch = CW * z, CH * z; out = Image.new("RGB", (len(ts) * cw, 4 * ch + 40), (26, 25, 33)); d = ImageDraw.Draw(out); d.text((10, 6), "Rough: %s, as it is and three ways" % SAY[which][0].lower(), font=ImageFont.truetype(FB, 24), fill=(246, 224, 160))
        for j in range(4):
            for i, (t, a) in enumerate(zip(ts, aims)): im = ground("stone" if which == "fire" else "grass").copy(); scene(im, which, j, a, 1, min(t, w.lasts - 1), None, t); q = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)[Y0:Y0 + CH, X0:X0 + CW]).resize((cw, ch), Image.NEAREST); out.paste(q, (i * cw, 40 + j * ch))
        save(); out.save(sys.argv[2]); print(out.size)
    else:
        which = sys.argv[3]; jobs = story(which); print(len(jobs), "frames")
        for q in jobs: stand(cut(arm(WAYS[which][0]), q[2], q[3], q[4], q[5]), arm(WAYS[which][0]), q[2], q[3])
        save(); p = subprocess.Popen(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', '%dx%d' % (2 * CW * Z, 2 * CH * Z + HEAD), '-r', '60', '-i', '-', '-c:v', 'libx264', '-preset', 'medium', '-crf', '18', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', sys.argv[2]], stdin=subprocess.PIPE)
        with Pool(2) as pool:
            for b in pool.imap(picture, jobs, chunksize=6): p.stdin.write(b)
        p.stdin.close(); p.wait(); print("done")
