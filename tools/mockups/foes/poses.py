# What the enemies do, as the game shows it: for each of them the names of its poses (FoePose in the game's code) and how each is drawn. export_foes.py writes them out.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import aslant, bats, bones, goblins, poses_more, undead
from little_folk import Pose

SIX = 'SEWNUV'                                                                                                              # and whoever stands on two legs: up the screen to the east, and to the west (aslant.py)
WAYS = 'SEWN'                                                                                                               # south, east, west, north: the order of FoePictures
SIDE = dict(S='front', E='side', W='west', N='back')
HELD = undead.HELD                                                                                                          # where a hand is that does nothing


def seen(w, draw): """Somebody from one of those six."""; return aslant.seen(w, draw) if w in aslant.UP else draw(SIDE[w])


def pose(hands=None, lean=0.0, turns=None, step=None, nocked=False): p = Pose(hands=hands or {}, lean=lean, step=step); p.turns, p.nocked = turns or {}, nocked; return p


def mix(a, b, t):
    """Part of the way from one pose to another: a place for each hand that either of them wants somewhere, how far what it holds is turned, and how far they lean."""
    part = lambda p, q: tuple(u + (v - u) * t for u, v in zip(p, q)); ha, hb = a.hands or {}, b.hands or {}
    return pose({k: part(ha.get(k, HELD[k]), hb.get(k, HELD[k])) for k in {*ha, *hb}}, a.lean + (b.lean - a.lean) * t, {k: part(a.turns.get(k, (0, 0, 0)), b.turns.get(k, (0, 0, 0))) for k in {*a.turns, *b.turns}})


STAND = pose()
UP = dict(sword=pose({1: (8.2, 1.0, 18.4)}, -7, {1: (-52, 0, 10)}), axe=pose({1: (8.2, 1.0, 18.4), -1: (-6.8, 6.8, 9.6)}, -7, {1: (-42, 0, 8)}), pick=pose({1: (7.4, 2.4, 18.6), -1: (3.4, 3.4, 16.4)}, -8, {1: (-44, 0, 0)}),
          bow=pose({1: (3.4, 12.2, 11.4), -1: (.6, 4.2, 12.2)}, -2, {1: (0, -84, 0)}, nocked=True), staff=pose({1: (7.4, 6.4, 16.0), -1: (-7.6, 6.0, 15.0)}, -6, {1: (-8, 0, 6)}))
HIT = dict(sword=pose({1: (2.6, 12.0, 7.4)}, 15, {1: (92, 0, -34)}), axe=pose({1: (2.8, 11.8, 7.2), -1: (-7.8, 3.6, 8.4)}, 15, {1: (84, 0, -22)}), pick=pose({1: (3.2, 10.6, 9.4), -1: (-.6, 8.6, 8.8)}, 13, {1: (72, 0, -14)}),
           bow=pose({1: (3.4, 12.2, 11.4), -1: (-5.8, 2.0, 12.6)}, -3, {1: (0, -84, 0)}), staff=pose({1: (5.4, 10.6, 12.6), -1: (-6.4, 10.2, 12.6)}, 9, {1: (26, 0, 0)}))
HURT = pose({1: (9.4, -1.6, 12.6), -1: (-9.4, -.6, 12.2)}, -17, {1: (-30, 0, 34)})                                              # struck: thrown back, its arms flung out, its face to whoever did it (the owner, 31 December: "enemies don't look at the player? They look down?")
HOW = dict(rattler='sword', candle='pick', guard='axe', archer='bow', hexer='staff')
FALLS = 12                                                                                                                  # how many pictures of their fall there are, the last as they lie


def skeleton(kind):
    """One of the five: walks, makes ready, strikes; falls apart and lies there, with its lights on or out."""
    how = HOW[kind]; bear = pose({-1: (-3.4, 9.6, 8.6)}) if kind == 'guard' else STAND; out = {}
    acts = [('Stand', bear), *((f'Walk{k}', pose(bear.hands, 0, bear.turns, k / 8)) for k in range(8)), ('Ready0', mix(bear, UP[how], .55)), ('Ready', UP[how]), ('Strike0', mix(UP[how], HIT[how], .55)), ('Strike1', HIT[how]), ('Strike2', mix(HIT[how], bear, .55)), ('Hurt', HURT)]
    for w in SIX:
        for name, p in acts: out[w, name] = seen(w, lambda way: undead.look(way, kind=kind, pose=p))
    for i in range(1, FALLS + 1): out['S', f'Down{i - 1}'] = bones.fallen(kind, i / FALLS, True)
    out['S', 'Lies'] = bones.fallen(kind, 1.0, True); out['S', 'Out'] = bones.fallen(kind, 1.0, False); return out


# The goblins stand bent; what each of them does with what it holds. (Their hands rest lower than those of the dead.)
BENT = 9; G_HELD = {1: (6.4, 7.9, 6.4), -1: (-6.4, 7.2, 6.4)}; WIDE = {1: (9.6, 7.9, 7.5), -1: (-9.6, 7.2, 7.5)}
G_UP = dict(club=pose({1: (7.8, 1.0, 17.6)}, 1, {1: (-58, 0, 12)}), brute=pose({1: (4.6, 2.4, 22.4), -1: (-1.4, 3.6, 20.4)}, 0, {1: (-54, 0, 6)}), sling=pose({1: (3.2, 11.8, 9.6), -1: (.4, 4.4, 10.6)}, 5, {1: (0, -84, 0)}, nocked=True),
            witch=pose({1: (6.8, 5.4, 14.2), -1: (-8.0, 5.0, 13.4)}, 2, {1: (-6, 0, 4)}), runt=pose({1: (2.0, 9.0, 9.4), -1: (-1.2, 8.8, 9.0)}, -2, {1: (-30, 0, -20)}), chief=pose({1: (8.0, 1.0, 18.4), -1: (-7.6, 6.0, 9.0)}, 1, {1: (-58, 0, 12)}),
            coal=pose({1: (8.0, -1.4, 16.4)}, 1, {1: (-70, 0, 10)}), pick=pose({1: (6.6, 1.4, 18.2), -1: (2.6, 2.8, 16.4)}, 0, {1: (-50, 0, 0)}),
            spear=pose({1: (8.6, 1.6, 11.4), -1: (-5.8, 8.8, 8.6)}, 0, {1: (74, 0, -6)}))
G_HIT = dict(club=pose({1: (3.0, 12.0, 6.0)}, 22, {1: (88, 0, -26)}), brute=pose({1: (3.8, 13.6, 7.0), -1: (-1.6, 10.6, 7.4)}, 22, {1: (84, 0, -8)}), sling=pose({1: (3.2, 11.8, 9.6), -1: (-5.6, 1.8, 11.4)}, 4, {1: (0, -84, 0)}),
             witch=pose({1: (4.6, 10.8, 10.6), -1: (-5.4, 9.8, 10.4)}, 16, {1: (30, 0, 0)}), runt=pose({1: (2.0, 9.6, 10.6), -1: (-1.2, 9.4, 10.0)}, -6, {1: (-42, 0, -20)}), chief=pose({1: (3.2, 12.6, 6.6), -1: (-7.4, 3.8, 8.0)}, 22, {1: (88, 0, -24)}),
             coal=pose({1: (3.4, 12.4, 9.4)}, 20, {1: (52, 0, -12)}), pick=pose({1: (3.2, 11.2, 7.6), -1: (-1.0, 8.8, 7.4)}, 20, {1: (74, 0, -12)}),
             spear=pose({1: (4.6, 14.4, 9.0), -1: (-7.4, 3.2, 7.8)}, 20, {1: (82, 0, -8)}))


G_HURT = pose({1: (9.8, 1.0, 11.2), -1: (-9.8, 1.6, 11.0)}, -13, {1: (-30, 0, 34)})


def goblin(what):
    """One of the goblins, (dress, trade): walks, makes ready, strikes; laughs; sits by the fire; falls on its back."""
    land, job = what; how = dict(cinder='coal', mine='pick', marsh='spear').get(land, job); bent = lambda p: p; out = {}; still = pose(lean=BENT)
    laugh = [pose({1: (7.0, 7.4, 8.6 + q), -1: (-3.6, 7.6, 8.4 + q)}, -4 + 5 * q) for q in (0.0, 1.0)]
    for p in laugh: p.eyes = 'shut'
    sits = pose({1: (6.2, 8.4, 6.0), -1: (-3.4, 9.6, 6.6)}, 14); sits.sit, sits.low = True, 3.6
    acts = [('Stand', still), *((f'Walk{k}', pose(lean=BENT + 3, step=k / 8)) for k in range(8)), ('Ready0', g_mix(still, G_UP[how], .55)), ('Ready', G_UP[how]), ('Strike0', g_mix(G_UP[how], G_HIT[how], .55)), ('Strike1', G_HIT[how]), ('Strike2', g_mix(G_HIT[how], still, .55)), ('Laugh0', laugh[0]), ('Laugh1', laugh[1]), ('Sits', sits), ('Hurt', G_HURT)]
    for name, p in acts: p.empty = how == 'coal' and name in ('Strike1', 'Strike2')                                            # (what it threw is in the air)
    for w in SIX:
        for name, p in acts: out[w, name] = seen(w, lambda way: goblins.look2(way, land=land, job=job, pose=p))
    # It goes over on its back, arms and legs in the air: seen from the front, whichever way it stood.
    for i, (lean, low, up) in enumerate(((-26, 0, 11.0), (-52, 2.0, 13.0), (-74, 4.4, 14.0), (-80, 5.6, 13.0))):
        p = pose({1: (8.6, 6.0, up), -1: (-8.6, 6.0, up)}, lean); p.eyes, p.low, p.lift, p.stance = 'shut', low, 1.2 * i, 2.0
        out['S', f'Down{i}'] = goblins.look2('front', land=land, job=job, pose=p)
    return out


def g_mix(a, b, t):
    """As mix, from where a goblin's hands rest."""
    global HELD
    kept, HELD = HELD, G_HELD
    try: return mix(a, b, t)
    finally: HELD = kept


def bat(kind):
    """One of the small bats: three beats of its wings."""
    out = {(w, name): bats.look(kind, w, wing) for w in WAYS for name, wing in (('Fly0', 'up'), ('Fly1', 'mid'), ('Fly2', 'down'))}
    if kind == 'leaf': out['S', 'Hides'] = bats.folded()
    return out


FIGURES = {**{f'bat-{k}': (bat, k) for k in ('cave', 'leaf', 'cinder', 'slate', 'frost', 'marsh', 'glow', 'date')}, 'rattler': (skeleton, 'rattler'), 'candlebones': (skeleton, 'candle'), 'old-guard': (skeleton, 'guard'), 'bone-archer': (skeleton, 'archer'), 'hexbones': (skeleton, 'hexer'),
           'goblin': (goblin, ('cave', 'club')), 'goblin-archer': (goblin, ('cave', 'sling')), **{f'goblin-{j}': (goblin, ('cave', j)) for j in ('brute', 'witch', 'runt', 'chief')}, 'soot-goblin': (goblin, ('cinder', 'club')), 'mine-goblin': (goblin, ('mine', 'club')), 'shore-goblin': (goblin, ('beach', 'club')), 'snow-goblin': (goblin, ('snow', 'club')), 'marsh-goblin': (goblin, ('marsh', 'club'))}
FIGURES.update(poses_more.FIGURES)
