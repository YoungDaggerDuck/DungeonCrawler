# The Peeper (the owner, 31 December 2026: "Like dea of peeper but improve visual drastically", and of this one: "58-62 good!"): one round lamp of an eye in a ball of fur, small, drawn by hand as the small bats are; from the side it is the front turned forty degrees. Change it only at his word.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
from kin import *


T = lambda s: [hx('#' + c) for c in s.split()]
S_ = ["...3...2...", "..333.222..", ".33433322..", ".3443332221", "344.bbb.221", "34.babbc.21", "33.bbkbc.21", "33.bbkcd.11", "322.ccd.111", ".322...111.", "..2221111..", "...21.1...."]
E_ = ["...3...2...", "..333.222..", ".334333222.", ".344333322.", "3443.bbb.21", "343.babbc.1", "333.bbbkc.1", "332.bbckd.1", "3222.ccd.11", ".3222...11.", "..2221111..", "...21.1...."]
W_ = ["...3...2...", "..333.222..", ".334333222.", ".344333322.", "34.bbb.3221", "3.babbc.221", "3.bkbbc.211", "3.bkbcd.211", "32.ccd.2111", ".32...2111.", "..2221111..", "...21.1...."]
N_ = ["...3...2...", "..333.222..", ".334333222.", ".3444333221", "34444333221", "34443333221", "33433332221", "33333322211", "32222222111", ".322221111.", "..2221111..", "...21.1...."]
WING = dict(up=(["c...", "cc..", "bcc.", "bbcc", ".bbb"], 4), mid=([".ccc", "cbbb", "cbbb", "c.b."], 1), down=(["...c", "..cb", ".cbb", ".cbb", "cb.b", "c..."], -1))
NEAR_ = dict(up=(["c..", "cc.", "bcc", "bbc", ".bb"], 3), mid=(["..c", ".cb", "cbb", "cbb", "c.b"], 1), down=(["..c", ".cb", ".cb", "cbb", "cb.", "c.."], -1)); FAR_ = dict(up=(["c..", "cc.", "bc.", "bcc", ".bb"], 6), mid=(["cc.", "cbb", "cb.", "c.."], 3), down=([".cc", "cbb", "cbb", "c.b"], 1))
LOOKS = dict(cave=dict(coat=T('2a2236 3e3350 584a70 7a6a94 a89ac0'), arm=T('3a2630 5a3c40 7e584e a47c64 c4a084'), skin=T('2e1c34 46284a 663a64 865080 a870a0')), cinder=dict(coat=T('241c26 382a34 503c46 705660 9c828a'), arm=T('2c1a22 48222a 6a2c2e 8e3a30 b04c34'), skin=T('24141e 3c1822 5a1e26 7a282a 963430')), moss=dict(coat=T('22301f 34482a 4e6a34 729244 a8c468'), arm=T('24402c 366038 508444 74aa50 a0cc68'), skin=T('1e3a2c 2c5a38 407c42 5c9c4a 88c05c')), frost=dict(coat=T('5a74a0 88a6ca bad2e6 e4f0f8 ffffff'), arm=T('5a7cac 86aace b4d2e8 dcecf6 ffffff'), skin=T('466aa0 6890c0 90b6da b4d4ea d8ecf6')))
EYE_ = dict(a='#fffbe0', b='#ffd050', c='#f0962c', d='#b85a1c', k='#3a1a16')


def peeper(kind='cave', way='S', wing='mid', blink=False):
    L_ = LOOKS[kind]; rows = dict(S=S_, E=E_, W=W_, N=N_)[way]; coat = L_['coat']; im, shine = {}, {}; x0, y0 = -5, -12; sh = y0 + 5
    def lay(table, dark, at, left):
        got, over = table[wing]; w = len(got[0])
        for j, r in enumerate(got):
            for i, ch in enumerate(r):
                if ch == '.': continue
                k = (sh - over + j, at - (w - 1 - i) if left else at + (w - 1 - i)); im[k] = (L_['arm'] if ch == 'c' else L_['skin'])[(3 if ch == 'c' else 2) - dark]
    if way in 'SN': lay(WING, 0, x0 - 0, True); lay(WING, 1, x0 + 10, False)
    elif way == 'E': lay(FAR_, 1, x0 + 10, False)
    else: lay(FAR_, 0, x0, True)
    for j, r in enumerate(rows):
        a, b = min(i for i, c in enumerate(r) if c != '.'), max(i for i, c in enumerate(r) if c != '.')
        for i in range(a, b + 1):
            ch = r[i]; k = (y0 + j, x0 + i); shine.pop(k, None)
            if ch in EYE_ and not blink: im[k] = shine[k] = hx(EYE_[ch]); (shine.pop(k) if ch == 'k' else None)
            elif ch in EYE_: im[k] = coat[1 if j == 6 else 2 if ch in 'ab' else 1]
            elif ch == '.' and j > 2: im[k] = coat[0]
            elif ch != '.': im[k] = coat[int(ch)]
    if way == 'E': lay(NEAR_, 0, x0 + 1, True)
    if way == 'W': lay(NEAR_, 1, x0 + 9, False)
    return {k: tuple(int(v) for v in q[:3]) for k, q in im.items()}, {k: tuple(int(v) for v in q[:3]) for k, q in shine.items()}
