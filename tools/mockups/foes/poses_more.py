# What the rest of the enemies do, as the game shows it (decisions 0265 and after): the pots, the other dead, the living plants, the spiders, and two of their own kind. poses.py takes them in among its figures; export_foes.py writes them out.
#
# One that stands on two legs is seen from six sides, as the goblins are (aslant.py); a plant, a pot and a spider from four, turned half to a side.
import math, os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import numpy as np
import aslant, critters, graves, peeper, potfolk, undead
from living import dark, shot
from little_folk import Pose

SIX, WAYS = 'SEWNUV', 'SEWN'
SIDE = dict(S='front', E='side', W='west', N='back')
ROUND = dict(S=0, E=45, W=-45, N=180)                                                                                       # one turned half to a side, as its painter has it
SQUARE = dict(S=0, E=90, W=270, N=180)
GO = [math.sin(2 * math.pi * k / 8) for k in range(8)]


def seen(w, draw): """Somebody from one of those six."""; return aslant.seen(w, draw) if w in aslant.UP else draw(SIDE[w])
def sunk(p, rows): """The same so many rows deeper, and nothing of it under the ground."""; im, sh = p; return {(r + rows, c): q for (r, c), q in im.items() if r + rows <= 0}, {(r + rows, c): q for (r, c), q in sh.items() if r + rows <= 0}
def whole(p, least=7):
    """The same without what hangs in the air beside it: every bit of it that touches nothing else of it and is smaller than so many pixels."""
    im, sh = p; left, keep = set(im), set()
    while left:
        todo = [left.pop()]; bit = set(todo)
        while todo:
            r, c = todo.pop()
            for k in ((r + a, c + b) for a in (-1, 0, 1) for b in (-1, 0, 1)):
                if k in left: left.remove(k); bit.add(k); todo.append(k)
        keep |= bit if len(bit) >= least else set()
    return {k: q for k, q in im.items() if k in keep}, {k: q for k, q in sh.items() if k in keep}
def over(a, b): """One picture laid over another."""; return {**a[0], **b[0]}, {**{k: q for k, q in a[1].items() if k not in b[0]}, **b[1]}


# ---- the pots ----

POTS = dict(crockling=(potfolk.crock, True, 1.8), vase=(potfolk.vase, True, 1.6), flowerpot=(potfolk.flowerpot, False, 1.5), pile=(potfolk.pile, False, 1.4),
            **{'pile-of-two': (lambda way=0, **k: potfolk.pile(way, stands=2, **k), False, 1.5), 'pile-of-one': (lambda way=0, **k: potfolk.pile(way, stands=1, **k), False, 1.6)})    # (what is left of a pile as it is struck down)
SHARDS = dict(crockling=(dict(clay=potfolk.CLAY, glaze=potfolk.GLAZE), ('clay', 'clay', 'glaze', 'clay')), vase=(dict(porc=potfolk.PORC, blue=potfolk.COB, gold=potfolk.GOLDP), ('porc', 'porc', 'blue', 'porc', 'porc', 'gold')), flowerpot=(dict(terra=potfolk.TERRA, soil=potfolk.SOIL), ('terra', 'terra', 'soil')),
              pile=(dict(clay=potfolk.CLAY4, slate=potfolk.SLATEU, terra=potfolk.TERRA), ('clay', 'slate', 'terra')), **{n: (dict(clay=potfolk.CLAY4, glaze=potfolk.GLAZE4), ('clay', 'clay', 'glaze', 'clay')) for n in ('pile-of-two', 'pile-of-one')}, crabjar=(dict(clay=potfolk.JARC, glaze=potfolk.JARG), ('clay', 'clay', 'glaze', 'clay')))


def broken(out, kind):
    for i, q in enumerate((.12, .42, .74, 1.0)): out['S', f'Down{i}'] = potfolk.shards(q, SHARDS[kind], high=dict(vase=16.0, pile=18.0).get(kind, 12.0))


def pot(kind):
    """A pot with somebody in it: a pot among pots; up on its feet; running with its lid up; leaning back, and butting; struck; in pieces."""
    make, new, far = POTS[kind]; out = {}
    draw = (lambda w, tip=(0, 0), up=0.0, **k: shot(make(ROUND[w], **k), 180 if w == 'N' else 0, tip=tip, up=up)) if new else (lambda w, tip=(0, 0), up=0.0, **k: potfolk.seen(make, ROUND[w], tip, up, **k))
    hits = dict(mood='swings') if kind == 'flowerpot' else {}
    for w in WAYS:
        out[w, 'Stand'] = draw(w)
        for k, g in enumerate(GO): out[w, f'Walk{k}'] = draw(w, (3.5 * g, 4), 1.0 * abs(g), step=far * math.cos(2 * math.pi * k / 8))
        for name, tip, up, how in (('Ready0', (0, -6), 0, {}), ('Ready', (0, -12), .4, {}), ('Strike0', (0, 9), .8, {}), ('Strike1', (0, 21), 0, hits), ('Strike2', (0, 10), 0, {}), ('Hurt', (7, -12), .6, {})): out[w, name] = draw(w, tip, up, **how)
    out['S', 'Hides'] = draw('S', mood='hides'); broken(out, kind); return out


def jarred(_):
    """Somebody in a large jar, whoever it is (decision 0284): with the lid up a little; shut; and on the way."""
    draw = lambda w, tip=(0, 0), up=0.0, **k: shot(potfolk.bigjar(ROUND[w], **k), 180 if w == 'N' else 0, tip=tip, up=up); out = {}
    for w in WAYS:
        out[w, 'Stand'] = draw(w); out[w, 'Hides'] = draw(w, mood='hides')
        for k, g in enumerate(GO): out[w, f'Walk{k}'] = draw(w, (4.0 * g, 2), .8 * abs(g), mood='walks', step=1.7 * math.cos(2 * math.pi * k / 8))
    return out


def crab(_):
    """A crab in a jar: a jar; walking; its claw up, and shut on something."""
    draw = lambda w, tip=(0, 0), up=0.0, **k: shot(potfolk.crabjar(SQUARE[w] if w != 'W' else -90, **k), SQUARE[w] if w != 'W' else -90, tip=tip, up=up); out = {}
    for w in WAYS:
        out[w, 'Stand'] = draw(w)
        for k, g in enumerate(GO): out[w, f'Walk{k}'] = draw(w, (1.6 * g, 0), .5 * abs(g), step=g)
        for name, tip, how in (('Ready0', (0, -4), {}), ('Ready', (0, -9), dict(mood='snaps')), ('Strike0', (0, 3), dict(mood='snaps')), ('Strike1', (0, 10), dict(mood='snaps')), ('Strike2', (0, 4), {}), ('Hurt', (6, -9), {})): out[w, name] = draw(w, tip, **how)
    out['S', 'Hides'] = draw('S', mood='hides'); broken(out, 'crabjar'); return out


def potling(kind):
    """Who lives in them, without a pot: it runs, in the lower half of it, or with its lid on."""
    make, how = dict(half=(potfolk.halfpot, {}), terra=(potfolk.halfpot, dict(clay=potfolk.TERRA, glaze=potfolk.SOIL)), lid=(potfolk.lidded, dict(lid=('porc', 'blue'))))[kind]; out = {}
    draw = lambda w, tip=(0, 0), up=0.0, **k: shot(make(ROUND[w], **{**how, **k}), 180 if w == 'N' else 0, tip=tip, up=up)
    for w in WAYS:
        out[w, 'Stand'] = draw(w, t=0.0, runs=False)
        for k in range(8): out[w, f'Walk{k}'] = draw(w, (0, 4), t=k / 8)
        out[w, 'Ready'] = draw(w, (0, -6), 1.4, t=.25, runs=False); out[w, 'Hurt'] = draw(w, (9, -13), 1.2, t=.6, runs=False)
    return out


# ---- the other dead ----

def P(hands=None, lean=0.0, step=None, turns=None): p = Pose(hands=hands or {}, lean=lean, step=step); p.turns = turns or {}; return p
FISTS = dict(up=P({1: (6.2, 4.0, 18.5), -1: (-6.2, 4.0, 18.5)}, -8), half=P({1: (5.0, 9.4, 14.0), -1: (-5.0, 9.4, 14.0)}, 5), hit=P({1: (3.4, 12.6, 6.4), -1: (-3.4, 12.6, 6.4)}, 18)); THROW = dict(up=P({1: (6.6, -1.0, 15.0), -1: (-5.0, 8.0, 10.0)}, -6), hit=P({1: (4.4, 12.0, 8.6)}, 16)); STAB = dict(up=P({1: (6.6, 1.0, 10.0)}, -4), hit=P({1: (4.0, 10.6, 9.0)}, 14))
FLUNG = P({1: (9.4, -1.6, 12.6), -1: (-9.4, -.6, 12.2)}, -17)
def reach(k): return P({1: (3.6, 11.6, 11.4 + .6 * math.sin(k)), -1: (-3.6, 11.6, 11.4 - .6 * math.sin(k))}, 6, k / 8)


def coils(q=1.0):
    """What is left of a mummy: its wrapping in loose coils, and the gold it wore."""
    from kit4 import new, look
    from gob import BRASS
    s = new(); f = Frame((0, 0, 0)); s.part = 'body'; w = lambda p, n, a: np.where(np.mod(a * 5.0, 1.0) < .22, -1.4, .2); s.marks = []
    for i, (x, y, z, r, t, yaw) in enumerate(((-1.2, 0, 1.2, 6.2, 1.5, 10), (1.6, .8, 2.6 * q, 4.6, 1.4, -14), (-.6, -.6, 4.6 * q, 3.2, 1.3, 20))): s.group(f, .3); s.ring((x, y, z), r, t, 'linen', tone=.2 - .1 * i, tex=w, yaw=yaw, pitch=4 - 6 * i, roll=5 * (i - 1))
    s.group(f, .3); s.bent((5.0, 3.4, 1.0, 1.2), (8.6, 4.4, 1.6, 1.3), (11.6, 2.4, .7, .8), 'linen', tone=.4, tex=w); s.group(f, .3); s.bent((-6.4, 2.4, 1.2, 1.2), (-8.6, 5.2, 1.4, 1.2), (-6.0, 7.4, .7, .7), 'linen', tone=.4, tex=w); s.group(f, .2); s.ring((.8, 2.6, 5.4 * q), 2.4, .7, 'gold', tone=.6, pitch=26); s.group(f, .1); s.egg((1.0, 4.8, 4.4 * q), (1.0, .8, 1.0), 'gem', tone=.8)
    return look((s, dict(linen=undead.LINEN, gold=BRASS, gem=undead.TEALG)), 0, (110, 90, 60, 55))
from sculpt import Frame


def shroud(_):
    """A mummy: slow, its arms before it; both fists over its head, and down; and its wrapping, when there is nobody in it any more."""
    draw = lambda w, p=None: seen(w, lambda way: undead.look(way, kind='shroud', pose=p)); out = {}
    for w in SIX:
        out[w, 'Stand'] = draw(w)
        for k in range(8): out[w, f'Walk{k}'] = draw(w, reach(k))
        for name, p in (('Ready0', FISTS['half']), ('Ready', FISTS['up']), ('Strike0', FISTS['half']), ('Strike1', FISTS['hit']), ('Strike2', FISTS['half']), ('Hurt', FLUNG)): out[w, name] = draw(w, p)
    for i, (rows, q) in enumerate(((3, None), (8, 1.9), (13, 1.45), (99, 1.0))): a = sunk(draw('S', FISTS['hit']), rows); out['S', f'Down{i}'] = a if q is None else over(a, coils(q))
    return out


def drowned(_):
    """A sailor who came back up: only its weed out of the water; walking; its trident over its shoulder, and gone; feeling about for another; and stabbing with the one it has."""
    draw = lambda w, p=None, tool='up': seen(w, lambda way: undead.look(way, kind='drowned', pose=p, tool=tool)); out = {}
    for w in SIX:
        out[w, 'Stand'] = draw(w)
        for k in range(8): out[w, f'Walk{k}'] = draw(w, P(step=k / 8))
        for name, p, tool in (('Ready0', None, 'up'), ('Ready', THROW['up'], 'aim'), ('Strike0', THROW['hit'], 'aim'), ('Strike1', THROW['hit'], 'none'), ('Strike2', P({1: (6.3, 9.4, 4.0), -1: (-5.6, 9.0, 4.0)}, 16), 'none'), ('Other0', STAB['up'], 'thrust'), ('Other1', STAB['hit'], 'thrust'), ('Hurt', FLUNG, 'up')): out[w, name] = draw(w, p, tool)
    out['S', 'Hides'] = sunk(draw('S'), 15)
    for i, rows in enumerate((3, 8, 13, 17)): out['S', f'Down{i}'] = dark(sunk(draw('S', FLUNG), rows)) if i else sunk(draw('S', FLUNG), rows)
    return out


def miner(_):
    """An old miner: he walks with his arms before him; takes the pick out of his back, lifts it, and brings it down; goes over on his back, and his lamp is out."""
    draw = lambda w, p=None, digs=False: seen(w, lambda way: graves.drawn(graves.miner(way, p, digs))); out = {}
    UP_, HIT_ = {1: (8.6, 2.0, 20.0), -1: (-4.0, 7.0, 17.0)}, {1: (5.0, 12.8, 8.0), -1: (-2.6, 11.4, 9.4)}
    for w in SIX:
        out[w, 'Stand'] = draw(w, P(lean=6))
        for k in range(8): out[w, f'Walk{k}'] = draw(w, P(lean=8, step=k / 8))
        for name, p in (('Ready0', P({1: (9.4, 4.6, 14.0)}, 2, turns={})), ('Ready', P(UP_, -7)), ('Strike0', P({1: (7.0, 9.0, 15.0), -1: (-3.4, 9.6, 13.6)}, 6)), ('Strike1', P(HIT_, 19)), ('Strike2', P({1: (6.4, 10.0, 9.0), -1: (-4.6, 9.4, 9.6)}, 11))): out[w, name] = draw(w, p, True)
        out[w, 'Hurt'] = draw(w, P({1: (11.0, 0.0, 14.0), -1: (-11.0, .6, 13.6)}, -12))
    for i, (lean, low) in enumerate(((-26, 0), (-50, 1.6), (-70, 3.4), (-78, 4.4))):
        p = P({1: (10.4, 5.0, 13.0), -1: (-10.4, 5.0, 13.0)}, lean); p.low, p.lift = low, 1.0 * i; a = draw('S', p); out['S', f'Down{i}'] = dark(a, (74, 62, 58)) if i > 1 else a
    return out


def keeper(lit):
    """The lantern-keeper: never in a hurry; the lantern lifted high, and swung; and with its light out."""
    draw = lambda w, p=None, on=True: seen(w, lambda way: graves.drawn(graves.keeper(way, p, on))); out = {}
    for w in SIX:
        out[w, 'Stand'] = draw(w, P(lean=5)); out[w, 'Empty'] = draw(w, P(lean=5), False)
        for k in range(8): out[w, f'Walk{k}'] = draw(w, P(lean=7, step=k / 8))
        for name, p in (('Ready0', P({1: (8.8, 7.0, 20.0)}, 1)), ('Ready', P({1: (8.4, 4.0, 24.0), -1: (-7.0, 6.4, 15.0)}, -5)), ('Strike0', P({1: (7.0, 11.0, 17.0)}, 8)), ('Strike1', P({1: (4.6, 14.0, 9.0), -1: (-6.0, 8.4, 11.0)}, 17)), ('Strike2', P({1: (7.4, 11.0, 12.6)}, 10)), ('Hurt', P({1: (11.0, 2.0, 17.0), -1: (-9.0, 1.0, 14.0)}, -13))): out[w, name] = draw(w, p)
    for i, rows in enumerate((2, 8, 14, 20)): out['S', f'Down{i}'] = sunk(draw('S', P({1: (9.0, 8.0, 15.0)}, -4 + 5 * i), i < 1), rows)
    return out


def eye(kind):
    """The one that is an eye: three beats of its wings, and the same with the eye narrowed, as it makes up its mind."""
    return {(w, name): peeper.peeper(kind, w, wing, blink) for w in WAYS for name, wing, blink in (('Fly0', 'up', False), ('Fly1', 'mid', False), ('Fly2', 'down', False), ('Ready0', 'mid', True), ('Ready', 'up', True), ('Strike1', 'down', False), ('Hurt', 'up', True), ('Hides', 'down', True))}


# ---- the living plants ----

import cactus, pitcher, rootling, snapper, stumper, toadstool


def green(make, moods, walks=0.0, hides=None, fills=0.0, **how):
    """One of the living plants: lying in wait as what grows there; standing; walking, if it does, by so much; making ready, doing it, struck; and going over. moods: what it is like as it stands, makes ready, and does it."""
    draw = lambda w, tip=(0, 0), up=0.0, **k: shot(make(ROUND[w], **{**how, **k}), 180 if w == 'N' else 0, tip=tip, up=up, fill=fills if w == 'E' else 0.0); out = {}; stands, ready, does = moods
    for w in WAYS:
        out[w, 'Stand'] = draw(w, mood=stands)
        for k, g in enumerate(GO if walks else ()): out[w, f'Walk{k}'] = draw(w, (3.0 * g, 3), .7 * abs(g), mood=stands, step=walks * math.cos(2 * math.pi * k / 8))
        for name, tip, mood in (('Ready0', (2, -4), stands), ('Ready', (0, -7), ready), ('Strike0', (0, 5), does), ('Strike1', (0, 10), does), ('Strike2', (0, 5), stands), ('Hurt', (6, -12), stands)): out[w, name] = draw(w, tip, mood=mood)
    if hides: out['S', 'Hides'] = draw('S', mood=hides)
    for i, roll in enumerate((22, 48, 72, 82)): a = whole(draw('S', (roll, 0), mood=stands)); out['S', f'Down{i}'] = a if not i else dark(a, (40, 34, 44))
    return out


def prickles(form): return green(cactus.cactus, ('stands', 'swells', 'stands'), hides='still', form=form)
def stoolie(age): return green(toadstool.toadstool, ('stands', 'swells', 'puffs'), walks=.9, age=age)
def rooty(kind): return green(rootling.rootling, ('stands', 'bawls', 'bawls'), walks=1.0, hides='still', fills=.9, kind=kind)                                # (running to the right they had the sun behind them: the owner, 1 January 2027)
def stumpy(wood): return green(stumper.stump, ('stands', 'slams', 'stands'), walks=.9, hides='still', wood=wood)
def jug(_): return green(pitcher.pitcher, ('waits', 'full', 'spits'))


def snaps(_):
    """The snapper where it grows, its head on it: waiting, drawn back; without its head, which is out on its vine; and wilted."""
    draw = lambda w, mood: shot(snapper.snapper(ROUND[w], mood), 180 if w == 'N' else 0); bare = lambda w: shot(snapper.snap_root(ROUND[w]), 180 if w == 'N' else 0); out = {}
    for w in WAYS:
        for name, mood in (('Stand', 'waits'), ('Ready0', 'waits'), ('Ready', 'draws'), ('Strike2', 'shut'), ('Hurt', 'draws')): out[w, name] = draw(w, mood)
        out[w, 'Empty'] = bare(w)
    lies = dark(shot(snapper.snap_head(45, 8), tip=(24, 0)), (40, 24, 32)); low = {(r + 3, c + 9): q for (r, c), q in lies[0].items()}
    out['S', 'Down0'] = draw('S', 'shut'); out['S', 'Down1'] = out['S', 'Down2'] = out['S', 'Down3'] = over(bare('S'), (low, {})); return out


def jaws(_):
    """Its head, as it goes out on its vine: wide open, shut, and open a little as it goes home."""
    out = {}
    for w in WAYS:
        for name, gape in (('Stand', 14), ('Strike0', 34), ('Strike1', 6), ('Hurt', 24)): out[w, name] = shot(snapper.snap_head(ROUND[w], gape), 180 if w == 'N' else 0)
    return out


def leafhat(_):
    """What somebody has over their head who stands still under a rootling's cap: its leaves, and nothing under them."""
    im, _ = shot(rootling.rootling(0, 'turnip', 'still')); three = lambda q: tuple(int(q[k:k + 2], 16) for k in (1, 3, 5)) if isinstance(q, str) else tuple(int(v) for v in q[:3])
    keep = {k: q for k, q in im.items() if three(q)[1] > max(three(q)[0], three(q)[2]) + 8}; low = max(k[0] for k in keep)
    return {('S', 'Stand'): ({(r - low, c): q for (r, c), q in keep.items()}, {})}


def roots(_): return {('S', f'Down{k}'): shot(stumper.root_up(k)) for k in range(4)}


PLANTS = {**{'cactus' + ('' if f == 'tall' else '-' + f): (prickles, f) for f in ('tall', 'barrel', 'pads')}, **{'stoolie' + n: (stoolie, a) for n, a in (('', 'old'), ('-small', 'young'), ('-glow', 'glow'))}, **{'rootling' + ('' if k == 'turnip' else '-' + k): (rooty, k) for k in ('turnip', 'carrot', 'beet')},
          **{'stumper' + ('' if k == 'oak' else '-' + k): (stumpy, k) for k in ('oak', 'birch', 'burnt')}, 'pitcher': (jug, None), 'snapper': (snaps, None), 'snapper-head': (jaws, None), 'stump-root': (roots, None), 'leaf-hat': (leafhat, None)}

# ---- the spiders (decision 0268) ----

import drizzle, hare, webfolk

WEB = dict(room=(110, 90, 62, 55))
STEP = [(math.cos(2 * math.pi * k / 8), math.sin(2 * math.pi * k / 8)) for k in range(8)]                                  # of the legs that go first: how far before the hip, and how high


def hard(p, under=(86, 92, 74)):
    """The same with every pixel wholly there or wholly not: what is mostly there is mixed with a ground of a middle tone, what is hardly there is left out, and one sees through it."""
    im, sh = p; return {k: q[:3] if len(q) < 4 else tuple(int(q[i] * q[3] + under[i] * (1 - q[3])) for i in range(3)) for k, q in im.items() if len(q) < 4 or q[3] >= .5}, {k: q[:3] for k, q in sh.items() if k in im and (len(im[k]) < 4 or im[k][3] >= .5)}


def few(p, step=22):
    """The same in fewer tones: what a bubble's skin and what lies behind it make together is rounded; everything else of it is as it was."""
    own = {tuple(int(v) for v in t) for r in (webfolk.SKAT, webfolk.ABD) for t in r}; im, sh = p; near = lambda q: tuple(min(255, int(round(v / step)) * step) for v in q)
    return {k: q if tuple(int(v) for v in q[:3]) in own or k in sh else near(q) for k, q in im.items()}, sh


def spider(make, far=3.2, high=2.4, hides=None, turns=False, **how):
    """One of them: standing; its walk, four legs and four; drawn back with its forelegs up, and down on somebody; struck; and dead on its back with its legs drawn in. turns: its sculpture is turned as a whole (the weaver's); the others turn by their own painter."""
    def draw(w, tip=(0, 0), off=0.0, **k):
        made = make(ROUND[w], **{**how, **k}); p = hard(shot(made, (ROUND[w] % 360) if turns else 180 if w == 'N' else 0, tip=tip, up=off, **WEB)); return few(p) if make is webfolk.skater else p
    rear = 'up' if turns else 'rear'; out = {}
    for w in WAYS:
        out[w, 'Stand'] = draw(w)
        for k, (go, air) in enumerate(STEP): out[w, f'Walk{k}'] = draw(w, (0, 1.5 * air), .25 * abs(air), step=far * go, air=high * air)
        for name, tip, up, r in (('Ready0', (0, -3), .0, .45), ('Ready', (0, -7), .3, 1.0), ('Strike0', (0, 5), .8, .5), ('Strike1', (0, 9), .0, .0), ('Strike2', (0, 3), .0, .0), ('Hurt', (7, -11), .4, .35)): out[w, name] = draw(w, tip, up, **{rear: r})
    if hides: out['S', 'Hides'] = draw('S', **hides)
    if not turns:
        for i, (roll, curl, up) in enumerate(((28, .25, 1.5), (80, .55, 7.0), (140, .8, 12.5), (180, .9, 14.0))): a = draw('S', (roll, 0), up, curl=curl, **(dict(glass=False) if make is webfolk.skater and i else {})); out['S', f'Down{i}'] = dark(a, (40, 30, 30)) if i else a
    return out


def cavern(_):
    """The plain one also hangs on its thread with its legs drawn in, head down, and comes down it with all eight of them spread."""
    out = spider(webfolk.cave)
    for w in WAYS:
        turned = 180 if w == 'N' else 0; out[w, 'Hides'] = shot(webfolk.cave(ROUND[w], curl=.7), turned, tip=(0, 72 if w != 'N' else 62), up=15, **WEB); out[w, 'Other0'] = shot(webfolk.cave(ROUND[w], rear=.6), turned, tip=(0, 34), up=9, **WEB)
    return out


def spinner(_):
    """The white weaver: besides, her hind part up as she spins, and her forelegs out as her thread goes. Dead she lies as she falls, her long legs under her."""
    out = spider(webfolk.weaver, far=3.4, high=2.8, turns=True); draw = lambda w, tip, off=0.0, **k: shot(webfolk.weaver(ROUND[w], **k), ROUND[w] % 360, tip=tip, up=off, **WEB)
    for w in WAYS: out[w, 'Other0'] = draw(w, (0, 12), .8); out[w, 'Other1'] = draw(w, (0, -6), .0)
    for i, (roll, up) in enumerate(((24, 1.5), (70, 6.0), (128, 12.0), (172, 15.0))): a = draw('S', (roll, 0), up); out['S', f'Down{i}'] = dark(a, (52, 50, 84)) if i else a
    return out


def skates(_):
    """The one on the water: besides, its legs laid back as it shoots along; and the bubble wobbles as it stops."""
    out = spider(webfolk.skater, far=3.0, high=1.6)
    for w in WAYS:
        for name, sweep, wob in (('Fly0', 9, .6), ('Fly1', 18, -1.0)): out[w, name] = few(hard(shot(webfolk.skater(ROUND[w], sweep=sweep, wob=wob), 180 if w == 'N' else 0, tip=(0, 5), **WEB)))
        for name, wob in (('Other0', 1.0), ('Other1', -1.0)): out[w, name] = few(hard(shot(webfolk.skater(ROUND[w], wob=wob), 180 if w == 'N' else 0, **WEB)))
    return out


def blooms(coat): return spider(webfolk.petal, far=2.4, high=1.8, hides=dict(shut=True), coat=coat)


# ---- two of their own kind ----

def jackalope(_):
    """The hare with antlers: sitting; drawn together; off the ground three ways; kicking; gliding on its small wings; coming down flat on its belly, which is when one gets at it; and over."""
    draw = lambda w, tip=(0, 0), up=0.0, **k: shot(hare.hare(SQUARE[w] if w != 'W' else -90, v=2, **k), SQUARE[w], tip=tip, up=up, room=(110, 90, 62, 55)); out = {}
    for w in WAYS:
        for name, tip, up, leap, step in (('Stand', (0, 0), 0, 0, 0), ('Walk0', (0, 5), 0, 0, .8), ('Walk1', (0, -5), 1.0, .30, 0), ('Walk2', (0, 0), 1.5, .45, 0), ('Walk3', (0, 7), .6, .15, 0), ('Ready0', (0, 6), 0, 0, 0), ('Ready', (0, 11), -.6, 0, 0), ('Fly0', (0, -9), 0, .6, 0), ('Fly1', (0, 0), 0, 1.0, 0), ('Fly2', (0, 9), 0, .6, 0),
                                          ('Strike0', (0, -16), 0, .8, 0), ('Strike1', (0, -24), 0, 1.0, 0), ('Strike2', (0, -6), 0, .3, 0), ('Other0', (0, 3), 0, 1.0, 0), ('Other1', (0, 13), -1.2, 0, 1.0), ('Hurt', (7, -12), .3, .2, 0)): out[w, name] = draw(w, tip, up, leap=leap, step=step)
    for i, roll in enumerate((22, 50, 74, 84)): a = whole(draw('S', (roll, 0), .6 * i)); out['S', f'Down{i}'] = dark(a, (52, 28, 34)) if i else a
    return out


def cloudlet(_):
    """The small cloud: in its two tempers, leaning as it goes, letting go of its bolt; and less and less of it. Its rain is the game's own."""
    draw = lambda w, tip=(0, 0), up=0.0, mood='rains', **k: shot(drizzle.drizzle(ROUND[w], mood, **{'falls': False, 'bolt': False, **k}), 180 if w == 'N' else 0, tip=tip, up=up, room=(110, 90, 62, 55)); out = {}
    for w in WAYS:
        for name, tip, mood in (('Stand', (0, 0), 'rains'), ('Walk0', (2.5, 3), 'rains'), ('Walk1', (-2.5, 3), 'rains'), ('Ready0', (0, -3), 'storms'), ('Ready', (0, -5), 'storms'), ('Strike0', (0, 8), 'storms'), ('Hurt', (8, -10), 'rains')): out[w, name] = draw(w, tip, mood=mood)
    for i, big in enumerate((.94, .80, .64, .48)): out['S', f'Down{i}'] = dark(draw('S', up=12.5 * (1 - big), big=big), (70, 80, 112))
    return out


SPIDERS = {'cave-spider': (cavern, None), 'white-weaver': (spinner, None), 'skater': (skates, None), **{'petal-spider' + ('' if k == 'rose' else '-' + k): (blooms, k) for k in ('rose', 'gold', 'white', 'violet')}, 'wolpertinger': (jackalope, None), 'drizzle': (cloudlet, None)}

import wraiths


def wraith(which):
    """A cloak with nobody in it: it hovers, comes on, lifts two empty sleeves and brings them down; falls flat to the floor, goes along it, and is up again behind somebody."""
    return wraiths.poses(which, seen)


import ghosts, stonedragons


def ghost(which):
    """One who is still about: hovering, coming on, making ready, doing it, struck; and what each has beside that: a laugh, a spade in the ground."""
    return ghosts.poses(which, seen)


def dragon(which):
    """One of stone: asleep; awake; its wings up; in the air; coming down; wrapped in its wings, stone again; and in pieces."""
    return stonedragons.poses(which)


FIGURES = {**{k: (pot, k) for k in POTS}, 'crab-jar': (crab, None), 'big-jar': (jarred, None), 'potling': (potling, 'half'), 'potling-terra': (potling, 'terra'), 'potling-lid': (potling, 'lid'), 'shroud': (shroud, None), 'drowned': (drowned, None), 'dead-miner': (miner, None), 'lantern-keeper': (keeper, None), 'wraith': (wraith, 'hollow'), 'wraith-flame': (wraith, 'flame'), 'wraith-moth': (wraith, 'moth'), 'wraith-snow': (wraith, 'snowed'), 'gleaner': (wraith, 'gleaner'), 'ghost': (ghost, 'sheet'), 'bone-hand': (lambda _: ghosts.hands(), None), 'sleepwalker': (ghost, 'sleeper'), 'grey-lady': (ghost, 'lady'), 'gravedigger': (ghost, 'digger'), 'little-ghost': (ghost, 'little'), 'gargoyle': (dragon, 'gate'), 'gargoyle-roof': (dragon, 'roof'), **{'peeper' + ('' if k == 'cave' else '-' + k): (eye, k) for k in ('cave', 'moss', 'cinder')}}
FIGURES.update(PLANTS)
FIGURES.update(SPIDERS)
FIGURES.update(critters.CRITTERS)                                                                                           # insects and small animals (decision 0270)
