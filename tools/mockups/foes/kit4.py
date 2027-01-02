# Small creatures of our own: a few soft rounds in seven tones, and what matters of them (eyes, teeth, quills, strings) set by hand, pixel for pixel.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import sys, glob
from kitf import *
WOODY = ramp("3a2028 603828 8c5830 b88040 dcaa5c f4d08a fff0c4"); LEATH = ramp("2c1a24 4c2e2c 744a34 9e6e44 c4965e e2bf88 f8e4bc"); MOSSY = ramp("1c3436 285038 3e7238 62983e 8fbe4c c0dc6c eef4a8")
CAPS = ramp("0e4654 16707a 28a0a0 58ccbc 98ecd4 d4fcec ffffff"); STALK = ramp("5a6a6a 86968c b4c0a8 d6dcc0 ecf0d8 f8faec ffffff"); DARK = ramp("2b1530 331a3a 3d2046 482852 54305e 603a6a 6c4476")
GOLD = ramp("5a2f2a 8a5228 bd7d2c e6ad3c fcd35c fff098 fffce0"); FIRE = ramp("c8401c e8641e ff8a2c ffb040 ffd468 fff0a8 fffce0"); IRON = ramp("2f2a40 464158 635f78 85839a a9a9bc cccddb eef0f6"); COPPER = ramp("4a1c24 7c342a b05434 d87e48 f0a868 fcd098 fff0d0")
CREAM = ramp("5e5060 8c7c82 bcaea6 dcd2c2 f2ead8 fcf8ec ffffff"); BONEY = ramp("54344a 86606a b68e7e dcb996 f2d9b0 fff0cf ffffff"); REDS = ramp("4a1024 7a1c30 ac2e3c d44a46 ee7258 fb9e7c ffd0b4"); TOES = ramp("2c1a2c 44263a 5e3848 7c5060 9c6e7c c096a0 e4c8cc")
INK = dict(k='#2b1530', K='#3d2046', w='#fffaf0', y='#ffd65a', Y='#fff2b4', o='#ff8a2c', O='#ffb040', r='#d8561e', g='#7af0d2', G='#eafff6', p='#f0928c', n='#e86a78', t='#c8c4b0', c='#9af6ff', W='#ffffff', m='#8a3040', d='#5a1c34')
VIEW = math.atan(S.DEEP); ROOM = (110, 110, 78, 55)


class On(Mark):
    """A mark that lies on somebody: it is drawn only where there is something of them, but for the letters in `out`, which may stick out."""
    out = ''
    def lay(m, im, shine, T, way):
        rows = {'south': m.front, 'north': m.back}.get(way, m.side)
        if not rows: return
        r, c = S.place(T(m.p)); ar, ac = m.at if way in ('south', 'north') else m.sat
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                if ch in '. ': continue
                k = (r + j - ar, c + ((i - ac) if way != 'west' else -(i - ac)))
                if k not in im and ch not in m.out: continue
                if ch == '-': im.pop(k, None); shine.pop(k, None); continue
                im[k] = hx(m.tones[ch]); shine.pop(k, None)
                if ch in m.shines: shine[k] = im[k]


def mark(f, p, front, side=None, at=(0, 0), sat=None, tones=None, shines='', back=None, on=True, out=''):
    q = (On if on else Mark)(f(p), front, side, {**INK, **(tones or {})}, at=at, sat=sat, shines=shines, back=back)
    if on: q.out = out
    return q


class Behind(Mark):
    """A mark that stands behind somebody: it is drawn only where there is nothing of them."""
    def lay(m, im, shine, T, way):
        rows = {'south': m.front, 'north': m.back}.get(way, m.side)
        if not rows: return
        r, c = S.place(T(m.p)); ar, ac = m.at if way in ('south', 'north') else m.sat
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                k = (r + j - ar, c + ((i - ac) if way != 'west' else -(i - ac)))
                if ch in '. ' or k in im: continue
                im[k] = hx(m.tones[ch])
                if ch in m.shines: shine[k] = im[k]


class Threads:
    """Lines one pixel broad between two places of somebody: quills, strings, a whisker. What lies behind them is hidden by them. tones: from the root to the tip."""
    def __init__(h, f, lines, tones, shines=False, over=None): h.lines, h.tones, h.shines, h.over = [(f(a), f(b)) for a, b in lines], [hx(t) for t in tones.split()], shines, over
    def lay(h, im, shine, T, way):
        todo = sorted(((np.asarray(T(a), float), np.asarray(T(b), float)) for a, b in h.lines), key=lambda ab: ab[1][1]); body = set(im)
        for a, b in todo:
            see = lambda p: (S.DEEP * p[1] - p[2], p[0]); px = line(see(a), see(b)); near = h.over if h.over is not None else b[1] >= a[1] - .3
            for i, k in enumerate(px):
                if k in body and not near: continue
                im[k] = h.tones[min(len(h.tones) - 1, int(i * len(h.tones) / max(1, len(px))))]; shine.pop(k, None)
                if h.shines: shine[k] = im[k]


def head(c, r, down=0.0, out=0.0):
    """Where the middle of what one sees of a round lies: the place on it that is turned to whoever looks down on it from the front."""
    return (c[0], c[1] + r[1] * math.cos(VIEW) + out, c[2] + r[2] * math.sin(VIEW) - down)


def feet(s, f, x=2.4, y=1.0, r=(1.7, 2.2, 1.1), of='foot', tone=0.0, step=0.0):
    for k in (-1, 1): s.group(f, .4); s.egg((k * x, y + k * step, r[2] - .1), r, of, tone=tone)
