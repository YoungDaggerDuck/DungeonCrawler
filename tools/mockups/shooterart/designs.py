"""
The five things that shoot which there is only one of (decision 0247), as the owner picked them on 30 December 2026: a crossbow of black iron, a bow with the wings of a moon moth, a plate off the old shell, cranes of lantern paper, and
a bow of a spider's two legs. Each a relief that the light falls on as it is turned (swordart/hand.py). The strings of the bows, and what lies on them, are drawn by the game (ShooterArt.cs), since they are never still.
"""

from pencil import *

BLACK = ramp("24222e 3c3a4c 5c5a70 8a88a0 c4c4d8"); RED = ramp("5a1424 9c2434 dc4444 ff9478"); CORD = ramp("b4a898 e8e0d0 ffffff"); SHAFT = ramp("8c7466 c4ac90 ecdcb8 fffaf0")
LUNA = ramp("2c6c60 4cac84 8cdca4 ccf8c4 f8fff0"); MOON = ramp("6c74b8 a8b4e8 dce4ff fbfcff ffffff"); PINK = ramp("8c3c7c d074ac f8b4d4"); FUR = ramp("a08c88 d8c8bc f8f0e4 ffffff")
TURTLE = ramp("2c3e34 44604a 6c8c58 a0bc70 dcecaa"); SEAM = ramp("4a3a2c 8a6c44 c8a468 f0dca0")
PAPER = ramp("c8602c f49a40 ffcc6c fff0b4 ffffff"); BEAK = ramp("8c1c2c cc3038 f8645c")
LEG = ramp("241830 40284c 6a4478 a06cb0 dcb4e4"); BAND = ramp("b08838 e8c458 fff0a8"); EYE = ramp("7a1420 cc2838 ff6c5c")


def blackbeak(loaded=True):
    """Black iron and red cord. Nothing on it that is not for shooting."""
    h = Hand(34, 18)
    for k in (-1, 1): tube(h, bend([(17.6, 0, 2.3), (18.0, 5.6 * k, 2.0), (15.2, 11.6 * k, 1.6), (10.6, 15.6 * k, 1.05)]), BLACK, keen=.8); h.ball(10.4, 15.7 * k, 1.5, RED, own=2)
    for x in (4.4, 6.4):
        for k in (-1, 1): tube(h, [(17.4 - .3 * (x - 4), (x - .9) * k, 2.3), (17.4 - .3 * (x - 4), (x + .1) * k, 2.3)], RED)
    # (Its string: drawn back while there is a bolt before it, and across the front of it once that is gone.)
    nock = .6 if loaded else 9.6; tube(h, [(10.8, -15.4, .6), (nock, 0, .6)], CORD, own=1); tube(h, [(nock, 0, .6), (10.8, 15.4, .6)], CORD, own=2)
    h.lay((h.A > -10) & (h.A < 22) & (np.abs(h.C) < np.interp(h.A, (-10, -8, -2, 2, 22), (3.0, 3.4, 1.8, 2.1, 2.3))), BLACK, nc=h.C / 3.6, keen=.4); h.lay((h.A > -8) & (h.A < 21) & (np.abs(h.C) < .55), BLACK, own=0)
    if loaded:
        h.rod(2.0, 22.0, .85, SHAFT)
        for k in (-1, 1): h.lay((h.A > 1.6) & (h.A < 6.2) & (k * h.C > .4) & (k * h.C < 2.3 - .30 * np.abs(h.A - 3.6)), RED, nc=k * .5)
        h.lay((h.A >= 21.4) & (h.A <= 26.4) & (np.abs(h.C) <= (26.4 - h.A) * .52), STONE, nc=np.sign(h.C) * .6, keen=.8)
    h.rod(-3.4, -1.0, 2.6, RED); h.rod(11.4, 13.2, 2.9, BRASS); h.rod(20.6, 22.6, 2.8, BLACK, up=.5); return h


def moonbow():
    """Wings of a moon moth. It opens them when it is drawn."""
    h = Hand(24, 21, 15)
    for k in (-1, 1):
        P = bend([(8.8, .8 * k), (10.8, 7.0 * k), (8.2, 13.6 * k), (1.6, 17.0 * k), (-3.0, 15.6 * k), (-1.0, 11.0 * k), (1.4, 6.0 * k), (3.4, 1.0 * k)], closed=True); on = inside(h, P); vein = np.abs((np.degrees(np.arctan2(h.C * k, h.A - 3.0)) / 17) % 1 - .5) < .07
        h.lay(on, LUNA, nc=k * .32, na=.20, up=np.where(vein, -.7, .1)); h.lay(on & (np.hypot(h.A - 2.0, h.C) > 15.8), LUNA, own=1)
        P = bend([(3.6, 1.0 * k), (1.4, 7.2 * k), (-2.8, 9.8 * k), (-7.6, 10.6 * k), (-13.4, 13.6 * k), (-13.8, 12.0 * k), (-8.6, 7.8 * k), (-4.4, 4.6 * k), (-.6, 1.0 * k)], closed=True); h.lay(inside(h, P), LUNA, nc=k * .3, na=-.35, up=-.2)
        tube(h, bend([(8.4, .6 * k, 1.25), (11.2, 7.0 * k, 1.15), (8.4, 14.0 * k, 1.0), (1.4, 17.6 * k, .7)]), PINK, keen=.4); h.ball(5.8, 9.0 * k, 2.0, PINK, own=1); h.ball(5.9, 9.0 * k, 1.25, BRASS, own=3); h.ball(6.1, 9.2 * k, .5, MOON, own=4)
    u = (h.A - 4.0) / 6.8; h.lay(u * u + (h.C / 2.5) ** 2 <= 1, FUR, nc=h.C / 3, na=u * .4, up=np.where((h.A % 2.4) < .8, -.7, .2)); return h


def skimmer():
    """A plate off the old shell. It was glad to be rid of it."""
    h = Hand(15, 15, 15); R = 13.0; dome(h, 0, 0, R, TURTLE, high=.80, keen=.3); ring(h, 0, 0, R - .9, 1.5, SEAM, keen=.5)
    for k in range(9): t = 2 * pi * (k + .5) / 9; tube(h, [(7.0 * math.cos(t), 7.0 * math.sin(t), .55), ((R - 2.2) * math.cos(t), (R - 2.2) * math.sin(t), .55)], TURTLE, own=0)
    P = [(6.9 * math.cos(2 * pi * k / 6), 6.9 * math.sin(2 * pi * k / 6)) for k in range(6)]; h.lay(inside(h, P), TURTLE, na=h.A / 13, nc=h.C / 13, up=.55, keen=.4)
    for k in range(6): tube(h, [(*P[k], .62), (*P[(k + 1) % 6], .62)], TURTLE, own=0)
    P2 = [(p[0] * .55, p[1] * .55) for p in P]
    for k in range(6): tube(h, [(*P2[k], .5), (*P2[(k + 1) % 6], .5)], SEAM, own=2)
    h.ball(3.4, 2.0, 1.1, TURTLE, own=4); return h


def crane():
    """Seen from its side, a little from above: folds of lantern paper, each one flat tone."""
    h = Hand(21, 19, 20); f = lambda P, own: h.lay(inside(h, P), PAPER, own=own, lit=True)
    f([(-2.0, -1.4), (-19.0, 6.6), (-7.0, -3.6)], 1); f([(-4.0, -3.0), (-19.0, 6.6), (-9.6, -4.6)], 0); f([(3.4, 1.2), (-9.0, 16.0), (-8.0, 2.0)], 1); f([(3.4, 1.2), (-9.0, 16.0), (-1.4, 5.0)], 2)
    f([(9.0, -1.6), (-8.4, -5.8), (-6.0, 1.4), (2.0, 2.6)], 2); f([(9.0, -1.6), (-8.4, -5.8), (-1.0, -6.6)], 0); f([(6.4, -.6), (16.4, 9.4), (4.6, 3.6)], 3); f([(6.4, -.6), (16.4, 9.4), (10.0, 1.4)], 1)
    h.lay(inside(h, [(15.0, 9.8), (21.0, 7.0), (14.6, 7.0)]), BEAK, own=1); h.lay(inside(h, [(15.0, 9.8), (21.0, 7.0), (16.4, 9.8)]), BEAK, own=2)
    f([(5.4, -.4), (-3.4, -18.4), (-7.4, -1.6)], 4); f([(5.4, -.4), (-3.4, -18.4), (2.6, -9.4)], 3); f([(-7.4, -1.6), (-3.4, -18.4), (-5.6, -7.0)], 2); return h


def weaver():
    """Two legs she no longer had use for."""
    h = Hand(24, 21, 15)
    for k in (-1, 1):
        J = [(6.0, 1.2 * k), (13.0, 8.6 * k), (4.4, 15.4 * k), (-6.4, 18.8 * k)]
        for (x0, y0), (x1, y1), r0, r1 in ((J[0], J[1], 2.2, 1.9), (J[1], J[2], 2.1, 1.6), (J[2], J[3], 1.6, .7)): tube(h, [(x0, y0, r0), (x1, y1, r1)], LEG, keen=.5)
        for x, y, r in ((*J[1], 2.3), (*J[2], 1.8)): h.ball(x, y, r, LEG, up=.8)
        for (x0, y0), (x1, y1), t in ((J[0], J[1], .55), (J[1], J[2], .5), (J[2], J[3], .4)): dx, dy = x1 - x0, y1 - y0; L = math.hypot(dx, dy); mx, my = x0 + dx * t, y0 + dy * t; n = (-dy / L * 1.7, dx / L * 1.7); tube(h, [(mx + n[0], my + n[1], .8), (mx - n[0], my - n[1], .8)], BAND, own=1)
    u = (h.A - 4.6) / 5.2; h.lay(u * u + (h.C / 3.0) ** 2 <= 1, LEG, na=u * .7, nc=h.C / 3.6, keen=.4); h.ball(4.8, 0, 1.4, EYE, own=1); h.ball(5.0, .2, .7, EYE, own=2); return h
