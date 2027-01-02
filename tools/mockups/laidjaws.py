# The jaws of a snapper that somebody has laid out on the ground (decision 0266; Traps.cs): open, two bowls with a hinge between them and teeth all round, and shut on something. Of the same stuff as the snapper (foes/snapper.py); export_props.py writes them out.
import os, sys
sys.path[:0] = [p for p in (os.path.join(os.path.dirname(os.path.abspath(__file__)), "foes"),) if p not in sys.path]
from goblincamp import sheet

SHINY = dict(shell=dict(gloss=1.0, sharp=(.965, .025), soft=6), throat=dict(gloss=.8, contrast=1.1))


def tones():
    import snapper as S
    from living import ramp
    return dict(shell=S.SHELLG, throat=S.THROAT, gullet=S.GULLET, lip=S.LIPG, tooth=ramp("8a6a4c b89468 dcc090 f0deb4 fbf2d8 fffbee fffff8"))


def laid():
    """Open: what steps between the two bowls has them shut on it."""
    import math
    from living import new, shot, Frame, turn
    s = new(); f = Frame((0, 0, 0)); s.part = 'body'; s.marks = []
    s.group(f, .4); s.limb((0, -4.4, .9, .9), (0, 4.6, .9, .9), 'shell', tone=-.3)
    for k in (-1, 1):
        m = Frame((k * 4.9, 0, 1.3), turn(roll=-15 * k), within=f); s.group(m, .2); s.egg((0, 0, 0), (4.9, 6.6, 1.3), 'shell', tone=.3); s.group(m, .05); s.egg((-.5 * k, 0, .55), (3.5, 5.0, 1.0), 'throat', tone=-.5); s.egg((-1.0 * k, .6, .95), (1.9, 2.9, .8), 'throat', tone=.5)
        for a in (-78, -46, -15, 15, 46, 78): d = (k * math.cos(math.radians(a)), math.sin(math.radians(a))); s.group(m, .05); s.limb((d[0] * 4.6, d[1] * 6.2, .5, .6), (d[0] * 6.5, d[1] * 7.9, 1.5, .35), 'tooth', tone=.6)
    return shot((s, tones(), SHINY))


def shut():
    """And shut, as a snapper's head is."""
    import snapper as S
    from living import new, shot, Frame, turn
    s = new(); f = Frame((0, 0, 0)); s.part = 'body'; s.marks = []; S.trap(s, Frame((0, 0, 3.4), turn(pitch=-44), within=f), 5)
    return shot((s, tones(), SHINY))


WRITTEN = [("SnapTraps", lambda: [sheet(laid()), sheet(shut())], "A snapper's jaws, laid out: open, and shut.")]
