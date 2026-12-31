# The goblins (the owner chose these, 31 December 2026: "Much better! ... rest is amazing"; change none but at his word): lean, bent, long-eared, sharp in the face, in leather and iron they found or took; six trades, and a dress for each land. On the same bones as the little folk (gob.py).
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math, os, sys
import aslant
import gob as G
from gob import *
ASHEN = ramp("26301f 3d4e33 5c7446 7f9a55 a6be70 cbd998 eef2cc"); GREYG = ramp("24272c 383e42 525a5a 707a74 929a8c b8bca8 dedfd0"); OCHREG = ramp("2c2620 443a2c 62543c 847250 a8946a ccb890 ebdfc0")
MAILC = ramp("262833 3b3f4b 555c69 757e8a 9aa3a9 c2c8c4 eaeade"); HIDED = ramp("1e1718 2f2422 453530 5f4a40 7e6552 a28870 ccb69c"); RAGS = ramp("2a1a20 42262c 5e383a 7c504a 9c6e60 c0957f e2c4aa"); IVORYT = "#f6ecd0"
GREENF = ramp("0c4a34 14784c 28ac64 5cda84 a0f4ac d8ffd8 ffffff")


def sharp(o, h_, x=2.6, y=5.6, z=.9, teeth=True, brow=True):
    """Eyes that slant, a nose of two pixels, a wide mouth with small teeth."""
    way = o.way
    o.near = (x, y, z)
    if way == 'back': return
    for k in (-1, 1):
        far = way != 'front' and (k > 0) == (way == 'side')
        if o.pose.eyes == 'shut': [o.at(h_, (k * x + a, y, z - .2), '#20261c') for a in (-.5, .5)]; continue
        if far: o.at(h_, (k * (x - .2), y, z + .8), AMB[1]); o.at(h_, (k * (x - .2), y, z - .3), AMB[3])
        else:                                                                                                               # the outer pixel stands a row higher than the inner: a slant
            inn, out_ = k * (x - .65), k * (x + .5); o.at(h_, (out_, y - .1, z + .95), AMB[1]); o.at(h_, (out_, y - .1, z - .1), AMB[2]); o.at(h_, (inn, y + .1, z + .0), AMB[0]); o.at(h_, (inn, y + .1, z - 1.05), AMB[3]); o.at(h_, (k * (x + 1.6), y - .4, z + 1.2), '#1c2018'); o.at(h_, (inn, y + .1, z + 1.0), '#1c2018')
    if teeth: [o.at(h_, (a, y + .1 - .06 * abs(a), z - 4.2 + .16 * abs(a)), '#221619') for a in (-2.9, -1.9, -.95, 0, .95, 1.9, 2.9)]; [o.at(h_, (a, y + .2, z - 4.9), IVORYT) for a in (-1.9, 0, 1.9)]


def lean_head(o, skin='skin', ears=1.0, up=1.0, thin=1.0):
    """A wedge: broad at the brow, narrow at the chin; ears laid back and up to a point; hardly a nose."""
    s, h_ = o.s, o.head; s.group(h_, 1.4); s.egg((0, -.3, 1.0), (6.3 * thin, 6.1, 4.9), skin, tone=.0); s.egg((0, 1.7, -2.6), (4.4 * thin, 4.3, 3.5), skin, tone=.05); [s.egg((k * 4.0 * thin, 2.6, -.9), (2.1, 2.2, 1.5), skin, tone=.25) for k in (-1, 1)]
    s.group(h_, .4); s.bent((0, 5.0, 1.4, .8), (0, 6.6, -.4, 1.0), (0, 6.2, -1.5, .8), skin, tone=.55)
    if ears:
        v = o.wave(0, .8)
        # Half from behind an ear that stands out to the side would point straight at us, and the other straight away: there both are laid back, and one sees them whole (aslant.py).
        if aslant.drawing:
            for k in (-1, 1): rise = 1.0 if h_((k * 5.0, 0, 0))[1] > h_((-k * 5.0, 0, 0))[1] else .25; s.group(h_, .5); s.bent((k * 5.4 * thin, -.6, 0.4, 2.0), (k * 7.8 * ears, -5.6, (2.4 + 3.6 * rise) * up, 1.9), (k * 8.6 * ears, (-12.0 - 2.6 * rise) * ears, (5.0 + 7.4 * rise) * up + v * k, .3), skin, tone=.3)
            return
        for k in (-1, 1): s.group(h_, .5); s.bent((k * 5.0 * thin, -.6, 1.0, 2.0), (k * 9.2 * ears, -2.4, 3.6 * up, 1.7), (k * 14.0 * ears, -4.6, 7.0 * up + v * k, .3), skin, tone=.2); s.group(h_, .1); s.bent((k * 6.2 * thin, .8, 1.2, .7), (k * 9.0 * ears, -.8, 3.2 * up, .8), (k * 12.0 * ears, -2.8, 5.4 * up + v * k, .3), 'ear', tone=-.1)


def wiry(o, w=1.0, t=0.0, vest='leather', legs='rag', plate=True, sleeves=False):
    """Bent over, all elbows: a strip of leather, rags to the knee, bare arms with iron on one shoulder."""
    s, b = o.s, o.body; boots(o, 2.6 * w, 1.6, 'skin', (2.0 * w, 3.7, 1.3), 'skin', 4.8, 1.35 * w, tone=-.1); s.group(b, 1.4); s.turned((0, 0, 0), [(4.0, 4.4 * w), (6.2, 4.3 * w), (9.4 + .5 * t, 5.1 * w), (11.6 + t, 4.3 * w), (13.0 + t, 2.6 * w)], vest, tone=-.1, tex=folds(5, .7, 7)); s.group(b, .5); s.turned((0, 0, 0), [(2.4, 5.9 * w), (4.2, 5.4 * w), (6.4, 4.5 * w)], legs, tone=-.1, tex=folds(6, 1.4, 8)); s.group(b, .3); s.ring((0, .1, 6.5), 4.5 * w, .9, 'belt', tone=.3); s.egg((0, 4.7 * w, 6.5), (1.2, .7, 1.1), 'iron', tone=.8)
    for k in (-1, 1): s.group(b, .5); o.sleeve(k, (k * 4.4 * w, 0, 11.6 + t, 1.9 * w), (k * 7.6 * w, 1.6, 8.6 + .6 * t, 1.35 * w), (k * 6.6 * w, 6.0, 6.6 + .6 * t, 1.25 * w), 'skin' if not sleeves else sleeves, tone=.1)
    s.group(b, .4); [s.at(o.wrist(k)).egg((k * 6.4 * w, 7.2, 6.4 + .6 * t), (1.6 * w, 1.6 * w, 1.6 * w), 'skin', tone=.45) for k in (-1, 1)]; s.group(b, .2); [s.at(o.wrist(k)).ring((k * 6.8 * w, 5.0, 7.0 + .6 * t), 1.5 * w, .6, 'belt', pitch=72, tone=.5) for k in (-1, 1)]
    if plate: s.group(b, .4); s.egg((-4.9 * w, -.2, 12.4 + t), (3.3 * w, 3.2 * w, 2.4), 'iron', tone=.2); s.group(b, .2); s.limb((-5.6 * w, 0, 13.6 + t, .9), (-7.6 * w, -.4, 16.2 + t, .25), 'iron', tone=.8)
    s.group(b, .4); s.bent((3.8 * w, 3.0, 12.6 + t, 1.1), (0, 5.4, 10.2 + .7 * t, 1.2), (-3.6 * w, 4.4, 7.2, 1.1), 'sash', tone=.3); return (6.4 * w, 7.9, 6.4 + .6 * t)


def jag(o, p, big=1.0):
    """A blade beaten out of something else."""
    X, Y, Z = p; f = o.grip(1); s = o.s; s.group(f, .2); s.limb((X, Y, Z - 1.4, .7), (X, Y + .2, Z + 1.2, .7), 'belt', tone=.4); s.group(f, .2); s.bent((X, Y + .3, Z + 1.4, 1.1 * big), (X + .8, Y + 1.4, Z + 6.0 * big, 1.35 * big), (X + 3.4 * big, Y + 2.4, Z + 11.0 * big, .35), 'iron', tone=.8); s.group(f, .15); [s.limb((X + a, Y + .8, Z + z, .6), (X + a - 1.7, Y + .8, Z + z + 1.0, .25), 'iron', tone=1.1) for a, z in ((-.2, 4.0), (.4, 7.0))]
def bow_(o, p): X, Y, Z = p; f = o.grip(1); s = o.s; s.group(f, .2); s.bent((X - 1.4, Y + 1.0, Z - 5.6, .4), (X + 2.6, Y + 1.8, Z + .8, .95), (X - 1.4, Y + 1.0, Z + 7.2, .4), 'wood', tone=.4); s.group(f, .1); s.limb((X - 1.4, Y + 1.0, Z - 5.6, .3), (X - 1.4, Y + 1.0, Z + 7.2, .3), 'bone', tone=.6); b = o.body; s.group(b, .3); s.limb((2.6, -4.2, 6.4, 1.4), (4.6, -4.8, 12.6, 1.5), 'leather', tone=.3); [s.limb((4.6 + q, -4.8, 12.6, .35), (5.2 + 1.4 * q, -5.0, 15.8, .55), 'red', tone=.8) for q in (-.8, .4)]
def iron_hat(o, form='pot'):
    s, h_ = o.s, o.head; s.group(h_, .5); s.egg((0, -.8, 2.6), (6.9, 6.7, 4.7), 'iron', tone=.0); s.egg((0, 7.4, -1.6), (7.0, 5.4, 4.4), 'iron', op=CUT, k=.2); s.group(h_, .2); s.ring((0, -.6, 2.4), 6.7, .65, 'iron', tone=.9)
    if form == 'pot': s.group(h_, .2); s.limb((0, 5.2, 2.6, .75), (0, 6.0, -.4, .5), 'iron', tone=.7); s.group(h_, .3); s.bent((0, -1.6, 6.8, 1.3), (0, -2.6, 9.4, .9), (.4, -4.0, 11.4, .3), 'iron', tone=.6)
    if form == 'horns': [(s.group(h_, .3), s.bent((k * 4.6, -.8, 5.2, 1.5), (k * 7.6, -1.2, 7.6, 1.2), (k * 7.4, .4, 11.6, .3), 'bone', tone=.4)) for k in (-1, 1)]


def cave(o, D, w, t, job):
    """The one everybody meets first."""
    s, b, h_ = o.s, o.body, o.head; D.update(red=RUST)
    if job == 'witch':
        D.update(robe=ramp("1e1a2e 2e2846 443c64 605686 8076a8 a89ecc dad4ee"), gem=GREENF, horn=BONE); wiry(o, vest='robe', legs='robe', plate=False, sleeves='robe'); s.group(b, 1.0); s.turned((0, -.6, 0), [(8.6, 6.8), (11.0, 6.0), (13.4, 3.6)], 'fur', tone=-.1, tex=plumes(3.2, 3.0, 6.6, 1.5)); s.egg((0, 8.0, 9.6), (4.0, 5.2, 5.0), 'fur', op=CUT, k=.4); lean_head(o); sharp(o, h_); s.group(h_, .9); s.egg((0, -1.4, 1.8), (7.2, 6.6, 5.8), 'robe', tone=-.1, tex=folds(6, .6, 8)); s.egg((0, 6.6, -1.2), (6.0, 5.8, 5.0), 'robe', op=CUT, k=.4); v = o.wave(0, .8)
        s.group(h_, .3); [s.bent((k * 2.8, -.6, 6.6, .9), (k * 4.6, -1.6, 9.8, .7), (k * 3.0, -1.4, 12.8, .3), 'horn', tone=.4) for k in (-1, 1)]; f, (X, Y, Z) = staff(o, (6.4, 7.9, 6.4), up=11.4, down=6.4); s.group(f, .2); [s.bent((X, Y, Z - .8, .6), (X + k * 2.6, Y, Z + 1.0, .6), (X + k * 1.0, Y, Z + 4.6, .3), 'wood', tone=.3) for k in (-1, 1)]; s.group(f, .1); s.egg((X, Y + .5, Z + 1.7), (1.6, 1.5, 1.9), 'gem', tone=.9); o.shines = ('gem',); return
    p = wiry(o, w, t); 
    if job == 'chief':
        s.group(b, 1.0); s.turned((0, -1.2, 0), [(6.0, 7.4), (9.6, 7.2), (12.6, 5.8), (14.6, 3.6)], 'fur', tone=-.2, tex=plumes(3.6, 3.2, 7.4, 1.6)); s.egg((0, 8.2, 8.4), (5.4, 6.4, 8.0), 'fur', op=CUT, k=.4)
    lean_head(o, thin=1.0 if job != 'brute' else 1.12, ears=1.0 if job != 'runt' else 1.12); sharp(o, h_)
    if job == 'club': iron_hat(o); jag(o, p)
    elif job == 'sling': s.group(h_, .8); s.egg((0, -1.2, 2.2), (6.9, 6.5, 5.2), 'leather', tone=-.2, tex=folds(6, .6, 8)); s.egg((0, 6.8, -1.0), (6.2, 5.6, 4.6), 'leather', op=CUT, k=.4); v = o.wave(0, 1.0); s.group(h_, .4); s.bent((0, -4.0, 4.6, 2.4), (0, -6.8, 5.0, 1.5), (.8 + v, -9.4, 3.6, .4), 'leather', tone=.1); bow_(o, p)
    elif job == 'brute': iron_hat(o, 'plain'); D.update(cloth=HIDED); X, Y, Z = p; f = o.grip(1); s.group(f, .4); s.limb((X + .4, Y + .4, Z - 3.0, .9), (X + 1.6, Y + 1.6, Z + 6.0, 1.2), 'wood', tone=-.2); s.group(f, .3); s.box((X + 2.2, Y + 2.0, Z + 9.0), (3.4, 2.6, 2.8), 'iron', tone=.3, soft=.8, pitch=8); s.group(f, .1); [s.limb((X + 2.2 + a, Y + 4.4, Z + 9.0 + q, .7), (X + 2.2 + a * 1.2, Y + 6.2, Z + 9.0 + q * 1.2, .25), 'iron', tone=1.1) for a, q in ((-1.8, 1.4), (1.8, 1.4), (0, -1.2))]
    elif job == 'runt': v = o.wave(0, 1.2); s.group(h_, .4); [s.bent((q * .5, -1.2, 5.2, .8), (q, -2.4, 8.4, .8), (q * 1.8 + v, -4.0, 9.6, .3), 'hair', tone=.3 * q) for q in (-1.0, 0, 1.0)]; X, Y, Z = p; f = o.grip(1); s.group(f, .4); s.bent((X, Y + .6, Z, .7), (X + 1.2, Y + 3.0, Z + 3.0, 1.3), (X + 3.8, Y + 4.4, Z + 6.0, 2.4), 'bone', tone=.3); s.group(f, .1); s.egg((X + 4.4, Y + 4.9, Z + 6.9), (1.6, 1.4, 1.4), 'dark', tone=-1)
    else: iron_hat(o, 'horns'); jag(o, p, 1.2)


def cinders(o, D, w, t, job):
    s, b, h_ = o.s, o.body, o.head; D.update(skin=GREYG, coal=EMB, glass=EMB, belt=SOOT, leather=SOOT); p = wiry(o, w, t); lean_head(o); sharp(o, h_); s.group(h_, .7); s.egg((0, -1.0, 2.4), (6.7, 6.4, 4.7), 'leather', tone=.1); s.egg((0, 6.8, -1.2), (6.6, 5.4, 4.4), 'leather', op=CUT, k=.3); s.group(h_, .2); [s.egg((k * 2.5, 5.0, 4.4), (1.9, 1.2, 1.7), 'brass', tone=-.4) for k in (-1, 1)]; s.group(h_, .1); [s.egg((k * 2.5, 5.9, 4.5), (1.1, .7, 1.0), 'dark', tone=0) for k in (-1, 1)]; X, Y, Z = p; f = o.grip(1); s.group(f, .2); [s.limb((X + a, Y + .4, Z - 2.0, .5), (X + 1.6 - a, Y + 3.4, Z + 5.4, .5), 'iron', tone=.8) for a in (-.7, .7)]; (None if getattr(o.pose, 'empty', False) else (s.group(f, .2), s.egg((X + 1.8, Y + 4.2, Z + 7.2), (2.1, 1.9, 2.0), 'coal', tone=.5))); o.shines = ('coal',)
def snows(o, D, w, t, job):
    s, b, h_ = o.s, o.body, o.head; D.update(skin=ramp("28323c 3e4e5a 5a707c 7c94a0 a0b8c0 c8d8da eef4f0"), fur=FURW, ice=ramp("2a4c7c 3e70a4 5e98c4 8cc0dc bce0ee e2f6fa ffffff"), leather=ramp("2a2430 403846 5c5064 7c7084 a098a4 c8c2c8 ecE8ea".lower())); p = wiry(o, w, t, plate=False); s.group(b, 1.0); s.turned((0, -.8, 0), [(5.4, 7.6), (9.0, 7.2), (12.4, 5.8), (14.4, 3.6)], 'fur', tone=-.1, tex=plumes(3.6, 3.2, 7.4, 1.5)); s.egg((0, 8.4, 7.8), (4.4, 6.2, 7.6), 'fur', op=CUT, k=.4); lean_head(o); sharp(o, h_); s.group(h_, .9); s.egg((0, -1.3, 1.7), (7.3, 6.7, 6.0), 'fur', tone=.0, tex=plumes(3.2, 3.0, 7.2, 1.1)); s.egg((0, 6.8, -1.2), (5.7, 6.0, 5.0), 'fur', op=CUT, k=.4); X, Y, Z = p; f = o.grip(1); s.group(f, .3); s.limb((X, Y + .4, Z - 3.0, .7), (X + 1.4, Y + 1.2, Z + 5.0, .8), 'wood', tone=.1); s.group(f, .2); [s.limb((X + 1.4, Y + 1.2, Z + 5.0 + q, 1.4 - .25 * abs(a)), (X + 2.4 + a, Y + 1.8, Z + 11.0 + q - abs(a), .3), 'ice', tone=.5) for a, q in ((0, 0), (2.2, -.4), (-2.4, -.6))]
def marshes(o, D, w, t, job):
    s, b, h_ = o.s, o.body, o.head; D.update(skin=ramp("1e2e28 2e463a 44644e 608464 84a67e b0c8a0 e0ecc8"), pad=PAD, reed=REEDS, flower=PINK); p = wiry(o, w, t, plate=False, legs='reed'); s.group(b, .8); s.turned((0, -.4, 0), [(7.4, 7.2), (10.4, 6.2), (13.4, 3.6)], 'reed', tone=.0, tex=lambda q, n, a: np.where(np.mod(np.arctan2(q[:, 0], q[:, 1] + 1e-6) * 2.8 + 40, 1.0) < .36, -1.2, .2)); s.egg((0, 8.6, 9.0), (3.8, 5.6, 6.0), 'reed', op=CUT, k=.4); lean_head(o, up=.5); sharp(o, h_); s.group(h_, .4); s.disc((0, -.8, 5.4), 9.4, .7, 'pad', hang=1.8, tone=.0, pitch=-8, tex=lambda q, n, a: np.where(np.mod(np.arctan2(q[:, 0], q[:, 1] + 1e-6) * 8 / (2 * np.pi) + .5, 1.0) < .16, 1.2, 0)); s.egg((0, -10.6, 5.4), (1.8, 6.2, 3.0), 'pad', op=CUT, k=.2); spear(o, (p[0], p[1], p[2]), 'iron')
def rocks(o, D, w, t, job):
    s, b, h_ = o.s, o.body, o.head; D.update(wax=BONE, fire=EMB); p = wiry(o, w, t); lean_head(o); sharp(o, h_); iron_hat(o, 'plain'); s.group(h_, .1); s.turned((0, 2.4, 6.4), [(0, 1.2), (2.0, 1.1)], 'wax', tone=.6); s.group(h_, .1); s.egg((0, 2.4, 9.8), (1.0, .9, 1.6), 'fire', tone=1.0); X, Y, Z = p; pick(o, (X - .4, Y, Z)); o.shines = ('fire',)


def beaches(o, D, w, t, job):
    s, b, h_ = o.s, o.body, o.head; D.update(skin=ramp("20302c 32483e 4a6654 668670 8caa8a b6ceac e4ecce"), red=RUST, white=WHITEC, coral=CORAL, rag=CLOTHB); p = wiry(o, w, t, plate=False, vest='skin'); lean_head(o); sharp(o, h_); s.group(h_, .7); s.egg((0, -1.0, 2.6), (6.8, 6.5, 4.6), 'red', tone=-.2, tex=folds(5, .5, 7)); s.egg((0, 6.9, -1.2), (6.8, 5.4, 4.4), 'red', op=CUT, k=.3); s.group(h_, .15); s.turned((0, -.9, 2.2), [(0, 6.75), (1.0, 6.7)], 'white', tone=-.3); v = o.wave(0, 1.0); s.group(h_, .3); [s.bent((-5.0, -3.4, 3.2, 1.2), (-7.2, -5.2, 1.6 + q, 1.2), (-9.0 + v, -5.6, -1.0 + q, .4), 'red', tone=.2) for q in (0, 2.2)]
    X, Y, Z = p; f = o.grip(1); s.group(f, .3); s.limb((X, Y + .4, Z - 2.0, .7), (X + 1.4, Y + 1.0, Z + 3.6, .8), 'wood', tone=.0); s.group(f, .4); s.egg((X + 2.2, Y + 1.4, Z + 6.4), (2.6, 1.9, 2.7), 'coral', tone=.0); s.bent((X + .6, Y + 1.4, Z + 8.0, 1.4), (X + .2, Y + 1.6, Z + 11.0, 1.1), (X + 2.4, Y + 1.6, Z + 12.8, .4), 'coral', tone=.3); s.group(f, .3); s.bent((X + 4.2, Y + 1.4, Z + 7.6, 1.0), (X + 5.2, Y + 1.6, Z + 9.8, .8), (X + 3.8, Y + 1.6, Z + 11.8, .3), 'coral', tone=-.1)


def held(o, pose, w, t):
    """What a hand holds goes round it, as a blow does: pose.turns says how far for each hand, as (pitch, yaw, roll) in degrees (undead.py has the same)."""
    turns = getattr(pose, 'turns', None); plain = o.grip
    if not turns: return
    def grip(m):
        if m not in turns: return plain(m)
        at = np.array((m * 6.4 * w, 7.9, 6.4 + .6 * t)); R = turn(pitch=turns[m][0], yaw=turns[m][1], roll=turns[m][2]); return Frame(at=np.asarray(o.moved[m], float) + at - R @ at, axes=R, within=o.body)
    o.grip = grip


LANDS2 = dict(beach=beaches, cave=cave, cinder=cinders, snow=snows, marsh=marshes, mine=rocks)
def lean(way='front', pose=None, land='cave', job='club', half=False):
    """half: between the two kinds: the first one's roundness, this one's face."""
    brute, runt = job == 'brute', job == 'runt'; size = 1.0 if brute else .64 if runt else .88 if job == 'chief' else .82; P = pose or L.Pose(lean=9); o = One(way, (0, 4.6, 14.6 if not brute else 16.0), pose=P, size=size, big=.94 if not brute else .86, nod=-6); o.glows = .10; o.lit = []; w = 1.0 if not brute else 1.5; t = 0 if not brute else 1.8
    held(o, P, w, t); D = dict(sash=RUST, skin=ASHEN, ear=ramp("3a2226 583438 7a4e4c 9c6c62 c09484 dcbcaa f2e2d4"), leather=HIDED, belt=LEATH, iron=MAILC, rag=RAGS, wood=WOOD, bone=BONE, dark=DARK, brass=BRASS, copper=COPPER, fur=HIDED, hair=SOOT, steel=STEEL); LANDS2[land](o, D, w, t, job); return o, D
def look2(way='front', **k):
    o, D = lean(way, **k); im = aslant.lit(o, o.draw(dict(D))); hot = {tuple(int(v) for v in q) for n in getattr(o, 'shines', ()) for q in D[n][3:]} | {L.hx(c) for c in AMB}; return im, {q: im[q] for q in im if tuple(int(v) for v in im[q][:3]) in hot}
