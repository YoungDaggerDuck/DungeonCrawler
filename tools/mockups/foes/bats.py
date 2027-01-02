# Bats, small (the owner, 31 December 2026: "Let's make smaller - we try to add too much detail for their small size!"): drawn by hand, a body of seven pixels, wings of plain planes, one mark for a land. From the front and from behind ("VERY good!") and, turned forty degrees, from a side.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
from kin import *
BODY = dict(
    S=["3.....2", "33...22", "3433322", "3443322", "3E333E2", "2F222F1", ".2t2t1.", "..2.1.."],
    E=[".3...2.", ".33..22", "3433322", "3443322", "33E333E", "22F222F", "..2t2t.", "..2.1.."],
    N=["3.....2", "33...22", "3344322", "3444322", "3343322", "2332221", ".22211.", "..2.1.."])
ROUND = dict(  # small round ears, a longer nose: the one that eats fruit
    S=[".......", "33...22", "3433322", "3443322", "3E333E2", "2F343F1", ".24441.", "..2.1.."],
    E=[".......", ".33..22", "3433322", "3443322", "33E333E", "22F343F", "..2444.", "..2.1.."],
    N=[".......", "33...22", "3344322", "3444322", "3343322", "2332221", ".22211.", "..2.1.."])
# a wing, as the one on the left: up, spread, down; (rows, how far above the shoulder it begins)
WING = dict(
    up=(["c.....", "cc....", "bcc...", "bbcc..", ".bbbcc", "..b.bb"], 4),
    mid=(["..ccc.", ".cbbbc", "cbbbbb", "cb.bbb", "c...b."], 2),
    down=([".....c", "...ccb", "..cbbb", ".cbbbb", ".cbb.b", "cb.b..", "c....."], 0))

def bat(way='S', wing='up', body=None, coat=None, arm=None, skin=None, eyes=('#fff0a0', '#f0922a'), tooth='#fff6dc', tips=None, edge=None, spot=None, belly=None):
    """One of them: {(row, column): colour} and what of it shines. Its foot is where its shade is."""
    im, shine = {}, {}; rows = (body or BODY)[way]; x0 = -3; y0 = -len(rows); sh = y0 + 4
    def lay(name, side, table, dark, at):
        got, over = table[name]; w = max(len(r) for r in got)
        for j, r in enumerate(got):
            for i, ch in enumerate(r):
                if ch == '.': continue
                c = at - w + i if side < 0 else at + i; q = (arm if ch == 'c' else skin)[(3 if ch == 'c' else 2) - dark + (1 if ch == 'b' and (j == 0 or got[j - 1][i:i + 1] in ('c',)) and not dark else 0)]; k = (sh - over + j, c); im[k] = q
                low = j + 1 >= len(got) or got[j + 1][i:i + 1] in ('.', '')
                if edge is not None and low: im[k] = shine[k] = edge[1 if dark else 0]
        if spot is not None:
            for j, i in ((2, 2),): k = (sh - over + j, at - w + i if side < 0 else at + w - 1 - i); (im.__setitem__(k, spot), shine.__setitem__(k, spot)) if k in im else None
    flip = {n: ([r[::-1] for r in g], o) for n, (g, o) in WING.items()}
    lay(wing, -1, WING, 0, x0 + 1); lay(wing, 1, flip, 1, x0 + 6)
    for j, r in enumerate(rows):
        for i, ch in enumerate(r):
            if ch == '.': continue
            k = (y0 + j, x0 + i); shine.pop(k, None)
            if ch in 'EF': im[k] = shine[k] = hx(eyes[0 if ch == 'E' else 1])
            elif ch == 't': im[k] = hx(tooth)
            elif ch == 'k': im[k] = coat[0]
            else: im[k] = coat[int(ch)]
            if tips is not None and j < 2 and ch in '23': im[k] = tips[1 if ch == '2' else 0]
            if belly is not None and j >= len(rows) - 3 and ch in '12' and way != 'N': im[k] = belly[1 if ch == '1' else 0]
    return {k: tuple(int(v) for v in q[:3]) for k, q in im.items()}, {k: tuple(int(v) for v in q[:3]) for k, q in shine.items()}


T = lambda s: [hx('#' + c) for c in s.split()]
LOOKS = dict(  # coat: 0 dark to 4 light; arm and skin of the wing likewise
    cave=dict(coat=T('2e2028 4a3236 6e4c46 96705c c09a7c'), arm=T('3a2630 5a3c40 7e584e a47c64 c4a084'), skin=T('2e1c34 46284a 663a64 865080 a870a0')),
    leaf=dict(coat=T('2a2c20 40442a 5e6438 868a50 b4b478'), arm=T('24402c 366038 508444 74aa50 a0cc68'), skin=T('1e3a2c 2c5a38 407c42 5c9c4a 88c05c')),
    cinder=dict(coat=T('2a2633 3c3646 524b5a 726a78 9c95a2'), arm=T('2c1a22 48222a 6a2c2e 8e3a30 b04c34'), skin=T('24141e 3c1822 5a1e26 7a282a 963430'), edge=T('ff9a3a e0601e')),
    slate=dict(coat=T('24304a 34466a 4e6688 7490aa a6bccc'), arm=T('28365a 3c5078 567296 7a98b4 a2bccc'), skin=T('222c4e 303f68 435884 5c76a0 7e9abc'), tips=T('d8b8ff 9a70dc')),
    date=dict(body=ROUND, coat=T('6a3420 94522a c47e38 eab050 ffdc8c'), arm=T('5a2e22 7e442a a8683a cc9050 e8b878'), skin=T('48241e 663626 8a5032 ac6e44 cc9460')),
    frost=dict(coat=T('56709a 86a4c8 b8d0e4 e2eef6 ffffff'), arm=T('5a7cac 86aace b4d2e8 dcecf6 ffffff'), skin=T('466aa0 6890c0 90b6da b4d4ea d8ecf6')),
    glow=dict(coat=T('3e3860 5a5484 8078a8 aaa4c8 d8d4e8'), arm=T('24485c 32687a 488e98 6cb4b4 9cd8cc'), skin=T('1e3c54 2a566c 3a7684 4e9698 70b8b0'), spot=hx('#a8fff0')),
    marsh=dict(coat=T('24302a 384a38 566a4a 7e905e b0bc84'), arm=T('2c3c30 445840 64784e 8a9c62 b2c084'), skin=T('24342e 364c3c 4e6848 6a8456 8ca26c'), belly=T('d8c898 a89a70')))

# From a side, worked out from the front: the same body, turned forty degrees. A round of radius 3.5 keeps its outline; what lies on it moves: an eye 35 degrees off the middle goes to 5 and to 75, so one is in the middle and one is the last pixel, and since we look down from
# above the farther is a row higher. A side 6.5 long becomes 5 long; the near one's end comes toward us (2 rows lower) and lies over the body's edge, the far one's goes away (2 rows higher) and is half hidden. The light is from the left whichever way it flies: nothing is mirrored.
E_BODY = [".3...2.", ".33..22", "3433322", "344333E", "333E33F", "222F221", ".222t1.", "..2.1.."]
W_BODY = [".3...2.", "33..22.", "3433322", "E443322", "F33E322", "222F221", ".2t221.", "..2.1.."]
E_ROUND = [".......", ".33..22", "3433322", "344333E", "333E33F", "222F342", ".22444.", "..2.1.."]
W_ROUND = [".......", "33..22.", "3433322", "E443322", "F33E322", "243F221", ".44422.", "..2.1.."]
# rows are told from the shoulder's row; a wing's own column 0 is its end, its last column is at the body
NEAR = dict(up=(["c....", "cc...", "bcc..", "bbccc", ".bbbb", "..b.b"], -3), mid=(["...cc", ".ccbb", "cbbbb", "cbbbb", "cb.bb", "c..b."], -2), down=(["...cc", "..cbb", ".cbbb", ".cbbb", "cbb.b", "cb.b.", "c...."], 0))
FAR = dict(up=(["c...", "cc..", "bc..", "bcc.", "bbc.", "bbcc", ".bbb", "...b"], -6), mid=(["ccc.", "cbbc", "cbbb", "cb.b", "c..b"], -3), down=(["..cc", ".cbb", "cbbb", "cbbb", "cb.b", "c..."], -1))


def lay_wing(im, shine, table, wing, L_, dark, at, left, sh):
    """One wing. at: the column of its last pixel at the body; left: it goes to the left from there."""
    got, top = table[wing]; w = len(got[0]); arm, skin = L_['arm'], L_['skin']
    for j, r in enumerate(got):
        for i, ch in enumerate(r):
            if ch == '.': continue
            c = at - (w - 1 - i) if left else at + (w - 1 - i); k = (sh + top + j, c); under_arm = j > 0 and got[j - 1][i] == 'c'
            im[k] = (arm if ch == 'c' else skin)[(3 if ch == 'c' else 2) - dark + (1 if ch == 'b' and under_arm and not dark else 0)]; shine.pop(k, None)
            if L_.get('edge') is not None and (j + 1 >= len(got) or got[j + 1][i] == '.'): im[k] = shine[k] = L_['edge'][1 if dark else 0]
    if L_.get('spot') is not None:
        j, i = dict(up=(3, 1), mid=(2, 2), down=(3, 2))[wing] if table is NEAR else dict(up=(4, 1), mid=(2, 2), down=(3, 2))[wing]; k = (sh + top + j, at - (w - 1 - i) if left else at + (w - 1 - i))
        if k in im: im[k] = shine[k] = L_['spot']


def side(kind, wing='mid', to='E'):
    L_ = LOOKS[kind]; coat = L_['coat']; round_ = kind == 'date'; rows = (E_ROUND if round_ else E_BODY) if to == 'E' else (W_ROUND if round_ else W_BODY); im, shine = {}, {}; x0, y0 = -3, -8; sh = y0 + 4; e = to == 'E'
    lay_wing(im, shine, FAR, wing, L_, 1 if e else 0, x0 + (6 if e else 0), not e, sh - 1); body = {}
    for j, r in enumerate(rows):
        for i, ch in enumerate(r):
            if ch == '.': continue
            k = (y0 + j, x0 + i); shine.pop(k, None)
            if ch in 'EF': im[k] = shine[k] = hx('#fff0a0' if ch == 'E' else '#f0922a')
            elif ch == 't': im[k] = hx('#fff6dc')
            else: im[k] = coat[int(ch)]
            if L_.get('tips') is not None and j < 2 and ch in '23': im[k] = L_['tips'][1 if ch == '2' else 0]
            if L_.get('belly') is not None and j >= 5 and ch in '12': im[k] = L_['belly'][1 if ch == '1' else 0]
    lay_wing(im, shine, NEAR, wing, L_, 0 if e else 1, x0 + (0 if e else 6), e, sh)
    return {k: tuple(int(v) for v in q[:3]) for k, q in im.items()}, {k: tuple(int(v) for v in q[:3]) for k, q in shine.items()}


# The leaf bat with its wings folded round it: a leaf that lies on the ground, its rib and all. Only its two ears, at the thick end, are none of a leaf's.
FOLDED = (".......kd.",
          "....ccbbk.",
          "..cbbdbbb.",
          ".cbbdbbba.",
          "cbbdbbba..",
          "cbdbbaa...",
          "bdbaa.....",
          "s.........")
def folded():
    L_ = LOOKS['leaf']; tones = dict(k=L_['coat'][1], d=L_['skin'][1], c=L_['arm'][4], b=L_['skin'][3], a=L_['skin'][2], s=L_['arm'][1]); return {(r - len(FOLDED), c - 5): tuple(int(v) for v in tones[ch][:3]) for r, row in enumerate(FOLDED) for c, ch in enumerate(row) if ch != '.'}, {}


def look(kind, way='S', wing='mid'):
    """One of them from a side of the four."""
    return side(kind, wing, way) if way in 'EW' else bat(way, wing, **LOOKS[kind])
