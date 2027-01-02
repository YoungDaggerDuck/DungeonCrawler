# What the enemies leave that one can set down (decision 0265): the lantern of a lantern-keeper on its crook, stuck in the ground. Its parts are those he carries (foes/graves.py); export_props.py writes it out.
import os, sys
sys.path[:0] = [p for p in (os.path.join(os.path.dirname(os.path.abspath(__file__)), "foes"),) if p not in sys.path]
from goblincamp import lettered, sheet


def lantern():
    from kit4 import look, new
    from sculpt import Frame, turn
    import graves as G
    s = new(); s.hot = ('lamp',); s.part = 'body'; s.marks = []; f = Frame((0, 0, 0)); X = -3.4
    s.group(f, .3); s.limb((X - .3, 0, 0, .95), (X, .2, 19.4, .85), 'wood', tone=.3); s.bent((X, .2, 19.4, .85), (X + 2.8, .2, 23.2, .8), (X + 6.2, .2, 19.8, .6), 'wood', tone=.5); s.group(f, .2); s.limb((X + 6.2, .2, 19.6, .32), (X + 6.2, .2, 17.6, .32), 'iron', tone=.8)
    s.group(f, .3); s.box((X + 6.2, .2, 14.2), (2.5, 2.3, 2.7), 'lamp', soft=.8, tone=.6); s.group(f, .2); s.box((X + 6.2, .2, 17.1), (2.9, 2.7, .6), 'iron', soft=.3, tone=.5); s.box((X + 6.2, .2, 11.2), (2.9, 2.7, .6), 'iron', soft=.3, tone=.2)
    for k in (-1, 1): s.group(f, .1); s.limb((X + 6.2 + k * 2.5, 2.3, 11.4, .35), (X + 6.2 + k * 2.5, 2.3, 17.0, .35), 'iron', tone=.3)
    # a handful of stones about its foot
    for x, y, r in ((X - 2.0, 1.0, 1.6), (X + 1.8, 1.6, 1.4), (X + .2, 2.4, 1.2)): s.group(f, .3); s.egg((x, y, r * .5), (r, r * .9, r * .7), 'rock', tone=.2)
    return look((s, dict(wood=G.WOODY, iron=G.IRON, lamp=G.LAMP, rock=G.IRON)), 0, (80, 80, 58, 40))


WRITTEN = [("KeepersLanterns", lambda: [sheet(lantern())], "The keeper's lantern on its crook, set down.")]

# ---- In the bag: the lantern alone.
LAMP = ("....kkkk....", "...k....k...", "....kmmk....", "...kmMMmk...", "..kkkkkkkk..", "..koyYYyok..", "..koYWWYok..", "..koYWWYok..", "..kooyyook..", "..kdoooodk..", "..kkkkkkkk..", "...kmmmmk...")
LAMP_ = dict(k="#4a4e5c", m="#7c8494", M="#b4bcc8", o="#e88a2c", y="#ffc048", Y="#ffe48c", W="#fffbe0", d="#a85a1c")
HELD = [("the keeper's lantern", lambda: lettered(LAMP, LAMP_))]
