# What belongs to our world: made as the beasts are, of the land they live in, two small amber lights for eyes, at most two small teeth, earth colours and one bright accent.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
from kit4 import *
from sculpt import folds, grain, rings
FUR = ramp("241a26 3a2830 583c3c 7a564a 9c745c bc9676 dcc09c"); STONE_ = ramp("23222f 35353f 4c4d53 686a69 878981 a9a999 cccbb4"); SLATE = ramp("20243a 2e3650 445270 607490 8096ac a8bcc8 d4e0e0"); BURNT = ramp("100e17 1c1925 2c2836 413c4e 5f596f 8f8aa0 d2cfdd")
CLAYP = ramp("5a2a2c 8a4234 b8603e dc8650 f0ac6c fbd094 fff0c8"); SAND_ = ramp("4a3034 74503e a0744c c89c62 e4c488 f6e2b0 fff8dc"); BARK = ramp("241a26 3a2830 583c3c 7a564a 9c745c bc9676 dcc09c"); IVORY = ramp("54404c 80666a b4988a dcc6ac f4e6cc fffaea ffffff")
MOSSG = M.MOSS if hasattr(M, 'MOSS') else MOSSY; LEAFG = ramp("16302e 24503a 387444 5c9a48 8cc054 bcdc74 ecf4b0"); VIOLETC = ramp("2c1a4a 46307a 6c4cac 9874d0 c0a2ea e2d0fa ffffff"); GLOWT = M.CAP; EMBER = M.EMBERS
ALIGHT = [hx(c) for c in ('#fff0a0', '#ffc848', '#ffb040', '#e8842a')]


class Lights:
    """Two small lights for eyes, as the beasts and the raven thieves have them: two pixels by two from the front, one by two from a side."""
    def __init__(e, f, places, tones=None): e.places, e.f, e.t = [f(p) for p in places], f, [hx(c) for c in tones.split()] if tones else ALIGHT
    def lay(e, im, shine, T, way):
        if way == 'north': return
        for p, q in zip(e.places, [np.asarray(T(p), float) for p in e.places]):
            other = [np.asarray(T(o), float) for o in e.places]
            if way != 'south' and len(e.places) > 1 and q[1] < max(o[1] for o in other) - .5: continue
            r, c = S.place(q); wide = 2 if way == 'south' else 1; out = -1 if way == 'south' and q[0] < 0 else 0
            for dr in (0, 1):
                for dc in range(wide): im[(r + dr, c + out + dc)] = shine[(r + dr, c + out + dc)] = e.t[(0 if dc == 0 else 1) if dr == 0 else (2 if dc == 0 else 3)] if wide == 2 else e.t[1 if dr == 0 else 3]


def teeth(f, p, wide=2, long=2, tones='#e8cfa2 #fffbea'):
    """Two small teeth, set by hand: (their place, how far apart, how long)."""
    a, b = tones.split(); rows = [('a' if j == 0 else 'b') + '.' * wide + ('a' if j == 0 else 'b') for j in range(long)]; return mark(f, p, rows, [r[0] for r in rows], at=(0, (wide + 1) // 2), sat=(0, 0), tones=dict(a=a, b=b), out='ab')


class Sail:
    """A bat's wing told flat on the screen in plain panels: shoulder, wrist, the tips of its fingers, and where it is grown to the body. raised: 1 up, 0 down."""
    FRONT = dict(S=((0, 0), (0, 0)), E=((4.5, 5.5), (5.5, 1.5)), W=((8.0, 11.5), (10.5, 2.0)), T1=((16.5, 7.0), (16.0, -7.5)), T2=((12.0, -.5), (10.0, -9.5)), T3=((6.0, -3.5), (4.8, -7.5)), B=((0, -5.0), (0, -5.0)))
    SIDE = dict(S=((1.5, 0), (1.5, 0)), E=((-1.0, 5.5), (-.5, -2.5)), W=((-1.0, 12.0), (-1.0, -7.5)), T1=((-8.5, 21.0), (-7.0, -16.0)), T2=((-13.5, 12.0), (-12.0, -10.5)), T3=((-11.0, 4.0), (-10.5, -3.5)), B=((-6.0, -2.0), (-5.5, -.5)))
    def __init__(w, f, at, k, raised, skin, arm, big=1.0, edge=None, spots=None, veins=None): w.f, w.at, w.k, w.r, w.skin, w.arm, w.big, w.edge, w.spots, w.veins = f, at, k, raised, skin, arm, big, edge, spots, veins
    def lay(w, im, shine, T, way):
        end = way in ('south', 'north'); at = w.at if end else (w.k * 1.2, *w.at[1:]); q = np.asarray(T(w.f(at)), float); r, c = S.place(q); shape = Sail.FRONT if end else Sail.SIDE; side = (w.k if way == 'south' else -w.k) if end else (1 if way == 'east' else -1)
        near = way == 'north' or (not end and q[1] > np.asarray(T(w.f((0, *w.at[1:]))), float)[1])
        P = {n: np.array((r + .5 - (a[1] * w.r + b[1] * (1 - w.r)) * w.big, c + .5 + side * (a[0] * w.r + b[0] * (1 - w.r)) * w.big)) for n, (a, b) in shape.items()}; L_ = lambda a, b, t: tuple(P[a] * (1 - t) + P[b] * t)
        panels = [([P['W'], P['T1'], *bow(P['T1'], P['T2'], P['W'], .42)], 4.2), ([P['E'], P['W'], P['T2'], *bow(P['T2'], P['T3'], P['E'], .42)], 3.1), ([P['S'], P['E'], P['T3'], *bow(P['T3'], P['B'], P['S'], .42)], 2.2)]; got = {}
        for poly, tone in panels:
            for k in filled([tuple(q) for q in poly]): got[k] = tone
        low = {k for k in got if (k[0] + 1, k[1]) not in got}; dark = 0 if near or end else 1.3
        out = {k: w.skin[int(np.clip(round(v - dark - (.9 if k in low else 0)), 0, 6))] for k, v in got.items()}; lit = {}
        if w.veins is not None:
            for a, b in (('W', 'T2'), ('E', 'T3')):
                for k in line(tuple(P[a]), tuple(P[b])):
                    if k in out: out[k] = w.veins[4 if not dark else 2]
        for a, b in (('S', 'E'), ('E', 'W')):
            for k in line(tuple(P[a]), tuple(P[b])): out[k] = w.arm[4 if not dark else 2]; out[(k[0] + 1, k[1])] = w.arm[2 if not dark else 1]
        for k in line(tuple(P['W']), tuple(P['T1'])): out[k] = w.arm[3 if not dark else 1]
        if w.edge is not None and not dark:
            for i, k in enumerate(sorted(low, key=lambda k: k[1])): out[k] = lit[k] = w.edge[4 if i % 3 else 5]
        if w.spots is not None and not dark:
            for u, v in ((.45, .5), (.7, .3), (.62, .75)): p = P['W'] * (1 - u) + (P['T1'] * (1 - v) + P['T2'] * v) * u; k = (int(p[0]), int(p[1])); (out.__setitem__(k, w.spots[5]), lit.__setitem__(k, w.spots[5])) if k in out else None
        for k, q in out.items():
            if near or k not in im:
                im[k] = tuple(int(v) for v in q); shine.pop(k, None)
                if k in lit: shine[k] = im[k]


class Tuft:
    """Fur, straw or thorns that stick out past the edge of somebody: short lines, darker at the root."""
    def __init__(t, f, places, tones): t.h = Threads(f, places, tones)
    def lay(t, *a): t.h.lay(*a)
