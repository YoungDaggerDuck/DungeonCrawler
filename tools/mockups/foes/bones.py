# How a skeleton falls apart, lies there, and is put together again: every bone is a piece of its own, with a place while they stand and one where it comes to lie, so the heap is made of the very bones that stood there.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math, os, sys
import undead as D2, sculpt as S_
from undead import *
from sculpt import Frame, turn
SHADE_ = '#1c1626'


def along(d, roll=0.0):
    """Axes whose upright runs along d."""
    z = np.asarray(d, float); z = z / np.linalg.norm(z); x = np.cross((0, 1, 0), z) if abs(z[1]) < .95 else np.cross((0, 0, 1), z); x = x / np.linalg.norm(x); y = np.cross(z, x); A = np.stack([x, y, z], 1); return A @ turn(yaw=roll)
def between(A, B, t):
    """Axes part of the way from one to another, the short way round."""
    R = A.T @ B; c = max(-1, min(1, (np.trace(R) - 1) / 2)); a = math.acos(c)
    if a < 1e-4: return A
    v = np.array((R[2, 1] - R[1, 2], R[0, 2] - R[2, 0], R[1, 0] - R[0, 1])); n = np.linalg.norm(v); v = v / n if n > 1e-6 else np.array((0, 1, 0.)); K = np.array([[0, -v[2], v[1]], [v[2], 0, -v[0]], [-v[1], v[0], 0]]); a *= t; return A @ (np.eye(3) + math.sin(a) * K + (1 - math.cos(a)) * K @ K)


class Bit:
    """One piece: how it is made, in a frame of its own; where it is while they stand and where it lies; when it goes and when it is down (of the whole fall); how high it is thrown."""
    def __init__(b, make, up, down, big, go=(0.0, .7), hop=0.0, k=.3): b.make, b.up, b.down, b.big, b.go, b.hop, b.k = make, up, down, big, go, hop, k
    def frame(b, q):
        t = min(1, max(0, (q - b.go[0]) / (b.go[1] - b.go[0]))); (p, A), (r, B) = b.up, b.down; p, r = np.asarray(p, float), np.asarray(r, float); at = p + (r - p) * t; at[2] = p[2] + (r[2] - p[2]) * t * t + b.hop * 4 * t * (1 - t)
        if t >= 1 and q < b.go[1] + .16: at[2] += 1.6 * math.sin(math.pi * (q - b.go[1]) / .16)                                # it jumps once as it lands
        return Frame(at, between(A, B, t * t * (3 - 2 * t)), big=b.big)


def long(L=5.0, r=.85, of='bone', tone=.4, knob=1.4, seam=True):
    """A bone as anybody would draw one: a shaft, and two knobs at either end."""
    def make(s, f, o): s.limb((0, 0, -L / 2, r), (0, 0, L / 2, r), of, tone=tone); [s.egg((a, 0, k * (L / 2 + .3)), (r * knob * .82, r * knob * .8, r * knob * .8), of, tone=tone + .25) for k in (-1, 1) for a in (-r * .75, r * .75)]
    return make
def cage(s, f, o):
    """The chest in one: three hoops, what holds them behind and before."""
    w = 1 + .28 * o.q; s.egg((0, -.2, 0), (3.3, 2.6, 3.4 * w), 'pit', tone=0); s.group(f, .3)
    for i, (z, r) in enumerate(((2.7, 4.0), (.1, 4.4), (-2.5, 3.9))): o.piece(); s.group(f, .3); s.ring((0, .1, z * w), r, .95 - .12 * o.q, 'bone', tone=.5 - .15 * i, narrow=1.14)
    o.piece(); s.group(f, .25); s.limb((0, 3.4, 3.0 * w, .8), (0, 3.9, -2.1 * w, .7), 'bone', tone=.6); s.group(f, .25); s.limb((0, -3.6, 4.0 * w, 1.0), (0, -3.8, -3.6 * w, .9), 'bone', tone=.1); s.group(f, .25); s.limb((-4.4, -.4, 4.0 * w, 1.0), (4.4, -.4, 4.0 * w, 1.0), 'bone', tone=.5)
def pelvis(s, f, o): [s.egg((k * 2.1, 0, .2), (2.3, 1.7, 1.9), 'bone', tone=.2) for k in (-1, 1)]; s.group(f, .1); s.egg((0, .9, .2), (.9, 1.2, 1.0), 'pit', tone=-1)
def small(r=1.0): return lambda s, f, o: s.egg((0, 0, 0), (r, r * .9, r * .9), 'bone', tone=.5)
def rag(name, w=6.4, h_=1.0, d=4.6):
    """Cloth: a skirt or a cloak while they stand, a flat fold once it is down."""
    return lambda s, f, o: (s.egg((0, 0, 0), (w, d, h_), name, tone=.0, tex=folds(5, .9, 9)), s.egg((-w * .5, d * .35, h_ * .3), (w * .5, d * .5, h_ * .8), name, tone=.35))


def the_skull(kind):
    """The same skull as they wear, with what is on it. The two lights burn on while they mean to get up again."""
    def make(s, f, o):
        s.egg((0, -.2, .8), (6.7, 6.4, 6.0), 'bone', tone=.1); s.egg((0, 2.4, -3.4), (4.6, 4.2, 3.0), 'bone', tone=.1); s.group(f, .15); [s.egg((k * 2.7, 5.5, .4), (2.05, 1.5, 1.95), 'pit', tone=-1) for k in (-1, 1)]; s.group(f, .1); s.egg((0, 6.5, -2.0), (.85, .7, .9), 'pit', tone=-1)
        if kind == 'candle':
            s.group(f, .8); s.egg((0, -.4, 4.4), (6.4, 6.0, 3.4), 'wax', tone=.0); [s.bent((x, y, 4.6, 1.5), (x * 1.06, y + .5, 2.6, 1.3), (x * 1.08, y + .5, z, .9), 'wax', tone=t) for x, y, z, t in ((-4.6, 3.6, .6, .3), (4.8, 3.2, -.6, -.2), (.4, 5.4, 2.4, .2), (-6.0, -1.0, -.4, .1), (6.0, -1.2, .8, -.3))]; s.group(f, .3); s.turned((0, -.2, 6.6), [(0, 2.8), (1.2, 2.2), (4.4, 2.0)], 'wax', tone=.3)
            if o.burns: s.group(f, .1); s.egg((0, -.1, 13.2), (1.4, 1.2, 2.4), 'fire', tone=.9)
        if kind == 'guard': s.group(f, .5); s.egg((0, -.6, 2.8), (7.3, 7.0, 5.4), 'plate', tone=.0); s.egg((0, 7.8, -1.6), (6.6, 6.0, 5.0), 'plate', op=CUT, k=.2); s.group(f, .2); s.ring((0, -.4, 3.2), 7.2, .7, 'plate', tone=.9); s.group(f, .2); s.limb((0, 6.9, 4.0, .8), (0, 7.4, .2, .6), 'plate', tone=.8)
        if kind == 'archer': s.group(f, .9); s.egg((0, -1.0, 1.4), (7.5, 7.0, 6.6), 'hood', tone=.0, tex=folds(6, .7, 9)); s.egg((0, 7.2, -1.4), (6.0, 6.0, 5.6), 'hood', op=CUT, k=.4); s.group(f, .4); s.bent((0, -3.4, 5.6, 2.8), (0, -6.4, 7.0, 1.8), (.8, -9.4, 6.0, .5), 'hood', tone=.2)
        if kind == 'hexer': s.group(f, .3); s.turned((0, -.4, 4.2), [(0, 6.2), (1.5, 6.3)], 'gold', tone=.1); [(s.group(f, .2), s.limb((6.0 * math.sin(a), -.4 + 5.8 * math.cos(a), 5.4, 1.1), (6.4 * math.sin(a), -.4 + 6.1 * math.cos(a), 8.4, .4), 'gold', tone=.4 + .4 * math.cos(a))) for a in np.linspace(0, 2 * math.pi, 8)[:-1]]
        o.eyes_ = []
        o.lamps = [(f, (k * 2.7, 7.0, .2)) for k in (-1, 1)] if o.burns else []
        [o.eyes_.append((f, (a, 6.5 - .1 * abs(a), -4.6), '#6a5450')) for a in (-2.3, 0, 2.3)]
    return make


def blade(s, f, o): s.limb((0, 0, -4.6, .75), (0, 0, -2.0, .75), 'leather', tone=.3); s.group(f, .2); s.limb((-2.2, 0, -1.7, .65), (2.2, 0, -1.7, .65), 'rust', tone=.1); s.group(f, .2); s.limb((0, 0, -1.4, 1.1), (.3, 0, 7.0, .6), 'rust', tone=.7)
def mattock(s, f, o): s.limb((0, 0, -6.0, .8), (0, 0, 6.0, .8), 'wood', tone=.2); s.group(f, .2); s.bent((-5.0, 0, 4.2, .45), (0, 0, 6.8, 1.35), (5.0, 0, 4.2, .45), 'steel', tone=.5)
def round_shield(s, f, o): s.disc((0, 0, 0), 5.6, .8, 'wood', pitch=78, hang=.8, tone=.0); s.group(f, .15); s.ring((0, .8, .1), 5.2, .75, 'plate', pitch=78, tone=.3); s.group(f, .2); s.egg((0, 1.6, .1), (1.7, 1.2, 1.7), 'plate', tone=.7)
def hatchet(s, f, o): s.limb((0, 0, -5.0, .8), (0, 0, 5.0, .8), 'wood', tone=.2); s.group(f, .2); s.egg((1.8, 0, 3.8), (2.5, .9, 2.6), 'steel', tone=.4)
def the_bow(s, f, o): s.bent((-1.0, 0, -7.0, .5), (2.6, .3, 0, 1.0), (-1.0, 0, 7.0, .5), 'bow', tone=.5); s.group(f, .1); s.limb((-1.0, 0, -7.0, .3), (-1.0, 0, 7.0, .3), 'bone', tone=.8)
def quiver(s, f, o): s.limb((0, 0, -3.0, 1.5), (0, 0, 3.0, 1.6), 'leather', tone=.2); s.group(f, .15); [s.limb((q, 0, 3.0, .35), (1.6 * q, 0, 6.2, .55), 'bone', tone=.5) for q in (-.8, .5)]
def rod(s, f, o): s.limb((0, 0, -9.0, .75), (0, 0, 8.6, .8), 'wood', tone=.2); s.group(f, .2); [s.bent((0, 0, 8.0, .6), (k * 2.4, 0, 9.8, .6), (k * 1.4, 0, 12.6, .35), 'gold', tone=.6) for k in (-1, 1)]; s.group(f, .1); s.egg((0, .3, 10.6), (1.4, 1.3, 1.7), 'gem' if o.burns else 'dim', tone=.9 if o.burns else .3)
def scarf(s, f, o): s.ring((0, 0, 0), 3.9, 1.35, 'scarf', tone=.3); s.group(f, .3); s.bent((-2.6, 2.8, -.8, 1.2), (-4.2, 4.2, -1.6, 1.4), (-5.4, 5.8, -1.8, .7), 'scarf', tone=.4)


def bits(o, kind):
    """All of somebody. In the heap: the chest on its side behind, the skull before it, long bones crossed in front, what they held stuck in at the back."""
    b, z, w = o.body, o.size, o.size; U = lambda p, d=(0, 0, 1), roll=0: (b(p), along(d, roll)); fl = lambda x, y, h, d=(0, 0, 1), roll=0: ((x, y, h), along(d, roll)); head = (o.head.at, o.head.A); hb = o.head.big; out = []
    add = lambda make, up, down, go=(0, .7), hop=0., k=.3, big=None: out.append(Bit(make, up, down, big or z, go, hop, k)); robe = kind == 'hexer'
    cloth = dict(rattler='cloth', candle='cloth', guard='cloth', archer='hood', hexer='robe')[kind]
    add(rag(cloth, 4.7 if not robe else 5.2, 2.0 if not robe else 5.0, 4.0), U((0, 0, 5.0 if not robe else 7.0)), fl(-.6, 1.2, .3), (.05, .6), k=.6, big=z * (1.0 if not robe else 1.0)); out[-1].make = (lambda lo, hi, dd: lambda s, f, o_: (lambda q: rag(cloth, lo[0] + (hi[0] - lo[0]) * q, lo[1] + (hi[1] - lo[1]) * q, dd[0] + (dd[1] - dd[0]) * q)(s, f, o_))(o_.q))((4.7 if not robe else 5.2, 2.0 if not robe else 5.2), (8.2 if not robe else 10.4, 1.3 if not robe else 1.8), (4.0, 5.6 if not robe else 6.8))
    add(cage, U((0, 0, 9.8)), ((-4.8, -1.4, 3.6), turn(yaw=10) @ turn(roll=-80) @ turn(yaw=-34)), (.06, .58), 0.4)
    add(pelvis, U((0, 0, 5.6)), ((3.0, -3.0, 1.6), turn(yaw=20) @ turn(roll=14, pitch=-20)), (.08, .5))
    add(small(1.4), U((0, -.3, 14.4)), fl(-1.8, 9.6, 1.0), (.10, .62), 3)
    add(long(5.0, .9), U((-2.3, .3, 3.2)), fl(-7.6, 7.2, 1.1, (1, .34, .06)), (.10, .56)); add(long(5.0, .9), U((2.3, .3, 3.2)), fl(5.6, 9.4, 1.1, (1, -.42, .05)), (.14, .60))
    add(long(3.6, .8), U((-6.0, .7, 11.2), (-.55, .3, -1)), ((-10.4, -.6, 3.2), along((-.55, .1, 1))), (.0, .46), 2.4); add(long(3.4, .8), U((-6.7, 3.6, 8.7), (.1, 1, -.4)), fl(-11.6, 4.0, 1.0, (.5, 1, .1)), (.0, .52), 2.0)
    add(long(3.6, .8), U((6.0, .7, 11.2), (.55, .3, -1)), fl(11.0, 3.6, 1.1, (.55, .9, .05)), (.04, .52), 2.6); add(long(3.4, .8), U((6.7, 3.6, 8.7), (-.1, 1, -.4)), ((10.4, -1.6, 2.4), along((.62, .2, .8))), (.04, .56), 1.6)
    add(the_skull(kind), head, ((2.7, 2.4, 5.4), tilt_(-14) @ turn(yaw=-9, roll=10)), (.16, .74), 3.4, k=1.4, big=hb)
    if kind == 'rattler': add(scarf, U((0, .6, 13.8)), ((-5.2, 3.2, 1.8), turn(yaw=14) @ turn(pitch=16, roll=-16)), (.1, .7)); add(blade, U((6.6, 8.4, 11.4), (.2, .3, 1)), ((8.6, -5.0, 6.6), along((.30, .02, -1))), (.0, .66), 5.5)
    if kind == 'candle': add(mattock, U((6.9, 7.6, 10.4), (.05, 0, 1)), ((7.0, -5.8, 5.4), along((.62, .1, 1))), (.0, .62), 2.5)
    if kind == 'guard': add(round_shield, U((-6.0, 9.4, 9.2)), ((-7.6, 5.4, 3.0), turn(yaw=-20) @ turn(pitch=-34, roll=16)), (.0, .5), .8); add(hatchet, U((6.9, 7.6, 10.4), (.05, 0, 1)), ((9.0, -4.6, 4.8), along((.5, .1, -1))), (.0, .62), 3.0)
    if kind == 'archer': add(the_bow, U((6.6, 8.4, 8.6), (0, 0, 1)), ((-5.4, 7.6, 1.6), along((1, .22, .10), 90)), (.0, .56), 2.0); add(quiver, U((-4.2, -4.6, 10.4), (-.26, 0, 1)), ((8.2, -4.8, 3.4), along((.9, .1, .75))), (.05, .55), 1.0)
    if kind == 'hexer': add(rod, U((6.8, 7.8, 8.6), (.05, 0, 1)), ((8.4, -5.4, 7.2), along((.36, .06, 1))), (.1, .62), .5)
    return out
def tilt_(a): return turn(0, a)


def fallen(kind='rattler', q=1.0, burns=True):
    """
    Somebody part of the way down: 0 as they stand, 1 as they lie. Every piece is told apart as it is looked at (its stuff has its number with it), so that where one lies before another the farther one is dark along it: that is what makes a heap of bones and not a lump.
    """
    o, D = D2.one('front', kind=kind); o.s = S_.Sculpt(); o.marks = []; o.q = q; o.burns = burns; o.s.part = 'body'; D.setdefault('dim', ramp("22323a 304650 446068 5e7e84 80a0a2 a8c2c0 d4e2de")); n = [0]; first = [0]; s = o.s
    def piece():
        for i in range(first[0], len(s.what)): w = s.what[i]; s.what[i] = (f'{w[0]}#{n[0]}', *w[1:])
        first[0] = len(s.what); n[0] += 1
    o.piece = piece
    for b in bits(o, kind): f = b.frame(q); s.group(f, b.k); b.make(s, f, o); piece()
    names = sorted({w[0] for w in s.what}); code = {name: np.array([(i, t, 7) for t in range(7)], float) for i, name in enumerate(names)}; o.glows = .16; o.lit = []; marks, o.marks = o.marks, []; im = o.draw(code); far = o.far; H_, M_ = S_.FOOT, S_.W // 2; out = {}; shine = {}; bright = ('fire', 'gem')
    of = {k: (int(v[0]), int(v[1])) for k, v in im.items()}; bit = lambda k: names[of[k][0]].split('#')[1]
    for (r, c), (i, t) in of.items():
        d = 0; me = far[r + H_, c + M_]
        for dr, dc, m in ((-1, 0, 1.6), (0, -1, 1.2), (1, 0, .9), (0, 1, .7)):
            k = (r + dr, c + dc)
            if k in of and bit(k) != bit((r, c)) and far[k[0] + H_, k[1] + M_] - me > .45: d = max(d, m)
        stuff = names[i].split('#')[0]; t2 = int(max(0, round(t - (d * (.4 + .6 * q) if stuff not in bright else 0)))); out[(r, c)] = tuple(int(v) for v in D[stuff][t2])
        if stuff in bright and t2 >= 2 and burns: shine[(r, c)] = out[(r, c)]
    for h_, p in o.lamps:                                                                                                   # always two pixels by two, however the skull lies
        q_ = S_.place_(np.asarray(h_(p), float)); r, c = int(round(q_[0] - .5)) - 0, int(round(q_[1])) - 1; at = [(r - 1 + a, c + b) for a in (0, 1) for b in (0, 1)]
        for k, colour in zip(at, AMB):
            if k in out: out[k] = shine[k] = tuple(int(v) for v in L.hx(colour)[:3])
    for h_, p, colour in [m for m in o.eyes_]:                                                                              # the two lights, and a jaw's dark lines
        r, c = S_.place(np.asarray(h_(p), float))
        if (r, c) in out: out[(r, c)] = tuple(int(v) for v in L.hx(colour)[:3]); shine.pop((r, c), None); (shine.__setitem__((r, c), out[(r, c)]) if colour in AMB else None)
    return out, shine
