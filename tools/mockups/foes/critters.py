# Insects and small animals (decision 0270), as the owner chose them on 31 December 2026 (sheet 259: "Love almost all critters and Linnea."): small and plain, as the bats are. Each is a map of letters, each letter a stuff; the light on it is worked out from its shape, always from the
# upper left, so that one that looks the other way is no mirror picture. poses.py takes them in among its figures; export_foes.py writes them out. They are seen from the side, whichever way they go: a figure's picture from the front is the one that looks east, from behind the one that looks west.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/foes/critters.py out.png        a sheet of all of them

import os
import sys


def hx(s): s = s.lstrip('#'); return tuple(int(s[i:i + 2], 16) for i in (0, 2, 4))
def T5(s): """Five tones, dark to light."""; return [hx(c) for c in s.split()]


S_ = dict(
    ink=T5('2a2230 3a3040 4e4254 6a5c6c 8e8088'), brown=T5('3e2a22 5e4030 865e42 b08860 d8b88c'), cream=T5('8a7460 b49c7e d8c4a0 f2e4c4 fffaea'), bone=T5('7a6e6a a89a8a d0c2a6 eee2c4 fffaea'), leg=T5('3a2c2c 4e3c36 66503e 846a4c a88a62'),
    grass=T5('2c4a26 44702e 68983a 94c04e c8e478'), olive=T5('343a22 505a2c 747e3a 9ca250 c8ca7c'), red=T5('6a1620 a02430 d43e36 f47050 ffb08a'), orange=T5('8a3418 c45420 f08030 ffb050 ffe09a'), yellow=T5('a8701c d89c28 f8c83e ffe878 fffacc'), blue=T5('223a78 3260aa 4e8cd6 86bef0 d0ecff'),
    teal=T5('144850 1e6e70 2e9a90 62c8b0 b8f0d4'), pink=T5('8e3458 c0507a ea7c9c ffb0be ffe2e2'), violet=T5('3c2a66 5a4494 7e68be aa98de dccff6'), white=T5('8a96ae b4c0d2 dbe4ec f6fafc ffffff'), ash=T5('302c38 48424e 666068 8c868a bab4b2'), slate=T5('28344a 3c4e68 587088 829cae b4ccd4'),
    ice=T5('4676a8 6ca4cc 9ccfe6 cdeef6 ffffff'), sand=T5('8a6238 b48a4e d8b270 f0d69c fff2cc'), gold=T5('8a5a1c c08a28 eebc3c ffe272 fffcd0'), clay=T5('6a2e22 9c4c30 cc7448 eea070 ffd0a4'), moss=T5('24402c 366038 508444 74aa50 a8d470'), wing=T5('6a8a9a 8cb0bc b4d4da d8f0f0 ffffff'), glow=T5('a8c832 d0e84a f0ff86 fbffc4 ffffff'), ember=T5('c43a14 f0641c ff9c34 ffcc62 fff4c0'), aqua=T5('2aa0a0 58d0c4 96f0de d0fff2 ffffff'))
S_['mouse'] = T5('6a5448 8e7460 b29678 d4b998 f0dcc0'); S_['navy'] = T5('232a44 343e5e 4a5880 6c7ea4 9cb0cc')
S_['snow'] = T5('8296bc a9badb d3def0 f2f6fc ffffff')
S_['fleece'] = T5('9a968e bdb8ac dcd8ca f2efe4 fffef8'); S_['fen'] = T5('2f4a34 46683c 6a8f48 94b65c c4dc88'); S_['heron'] = T5('56667c 7a8ca2 a0b2c4 c6d4de eaf2f6')
LIT = ('glow', 'ember', 'aqua')


def bug(rows, of, face='E', lift=0, eyes=None, flat=()):
    """rows: letters; of: which stuff each is, '.': nothing. A capital is a tone lighter than its small letter, a letter in `flat` has one tone (stuff, tone). face W: the same shape the other way, lit anew. lift: how many rows over its shade."""
    if face == 'W': rows = [r[::-1] for r in rows]
    H, W = len(rows), max(len(r) for r in rows); at = {(r, c): ch for r, row in enumerate(rows) for c, ch in enumerate(row) if ch not in '. '}; im, sh = {}, {}; same = lambda a, b: a is not None and b is not None and a.lower() == b.lower()
    for (r, c), ch in at.items():
        key = ch if ch in of else ch.lower(); w = of[key]
        if isinstance(w, tuple) and isinstance(w[0], str): q = S_[w[0]][w[1]]; name = w[0]
        elif isinstance(w, str) and w.startswith('#'): q = hx(w); name = ''
        else:
            name = w; n = lambda a, b: at.get((r + a, c + b)); t = 2.0 + (1.0 if not same(n(-1, 0), ch) else 0) + (.6 if not same(n(0, -1), ch) else 0) - (1.0 if not same(n(1, 0), ch) else 0) - (.6 if not same(n(0, 1), ch) else 0) + (1.0 if ch.isupper() and ch not in of else 0); q = S_[w][int(max(0, min(4, round(t))))]
        k = (r - H - lift, c - W // 2); im[k] = tuple(int(v) for v in q[:3])
        if name in LIT: sh[k] = im[k]
    return im, sh


# ------------------------------------------------------------------------------------------------------------------------------ the forms
FLY = dict(
    S=dict(open=(".rr.....rr.", "rwWw.b.wWwr", "rWWWwbwWWWr", ".wWWwbwWWw.", "..wwwbwww..", "..lLlblLl..", "..lLl.lLl..", "...l...l..."), half=("..r.....r..", ".rWw...wWr.", ".wWWwbwWWw.", ".wWWwbwWWw.", "..wwwbwww..", "...lLbLl...", "...ll.ll..."), shut=("....rr...", "...wWr...", "...wWw...", "...wWb...", "....wb...", "....lb...", "....l....")),
    E=dict(open=("..rr.......", ".rWWw..rr..", ".wWWWw.wWr.", "..wWWWwWw..", "...wWWwWw.k", "....wwbbbb.", "...lLll....", "...lLl.....", "....l......"), half=("...rr......", "..rWWw.r...", "..wWWWwWw..", "..wWWWwWw..", "...wWWww..k", "....wwbbbb.", "....lLl....", "....ll....."), shut=("....rr.....", "...rWWr....", "...wWWw....", "...wWWWw...", "....wWWw..k", "....wwbbbb.", ".....ll....")))
def butterfly(wing='open', way='S', up='yellow', low='orange', body='ink', rim=None, lift=6, **more): return bug(FLY['E' if way in 'EW' else 'S'][wing], dict(w=up, l=low, b=body, r=rim or up, k=(body, 3), **more), 'W' if way == 'W' else 'E', lift)
KINDS_FLY = dict(sun=dict(up='yellow', low='orange', rim='orange'), blue=dict(up='blue', low='teal', rim='ink'), rose=dict(up='pink', low='white', rim='red'), ash=dict(up='ash', low='ember', rim='ink'), moon=dict(up='white', low='aqua', rim='wing'), frost=dict(up='ice', low='white', rim='blue'), skull=dict(up='brown', low='yellow', rim='ink'), lamp=dict(up='cream', low='sand', rim='brown', body='brown'))


def moth(wing='open', way='S', up='cream', low='sand', body='brown', eye=('ember', 2), rim='brown', lift=6):
    """Broad and furry, combs for feelers, an eye on each wing. It sits with its wings laid back."""
    rows = {'open': ("...a...a...", "rrr.aba.rrr", "rwWw.b.wWwr", ".wWowbwoWw.", ".wwWwbwWww.", "..llwbwll..", "..lL.b.Ll..", "...l...l..."), 'half': ("...a...a...", "..r.aba.r..", "..wW.b.Ww..", "..wWobowW..", "..wWwbwWw..", "...lwbwl...", "...l.b.l..."), 'sit': ("...a...a...", "....aba....", "....wbw....", "...wWbWw...", "..rwobowr..", ".rwWwbwWwr.", ".rwwl.lwwr.")}[wing]; return bug(rows, dict(w=up, l=low, b=body, r=rim, o=eye, a=(body, 3)), 'E', lift if wing != 'sit' else 0)
def firefly(on=True, way='S', of='glow', lift=8):
    """A spark with wings: what one sees of it is its tail."""
    g = of if on else 'olive' if of == 'glow' else 'ash'; rows = ("vv...vv", ".Vv.vV.", "..kbk..", "..kbk..", "..GGg..", "..Ggg..", "...g...") if way in 'SN' else (".vv....", "..Vvv..", "..kbbk.", "GGgbbke", "Ggg.l..", ".g....."); return bug(rows, dict(v=('wing', 1), V=('wing', 3), b='ink', k='ink', g=g, e='ink', l='ink'), 'W' if way == 'W' else 'E', lift)
def grasshopper(pose='sit', way='E', of='grass'):
    rows = dict(sit=("..........aa.", "....h....a...", "...hHh..bbb..", "..hhghhbBbeb.", ".hhGGgghGbbb.", "hhgGGGgghbb..", "h..gggg.l.l..", ".........l..."), leap=("...........aa", "....vv...a...", "..vvVv..bbb..", "...vVggbBbeb.", "...gGGGgbbb..", ".hhhggg.l.l..", "hh....l..l...", "h............"))[pose]
    return bug(rows, dict(g=of, b=of, h='moss', e='#231d28', a=('olive', 3), l=('moss', 1), v=('wing', 2), V=('wing', 3)), way, 0 if pose == 'sit' else 5)
def ladybird(pose='sit', way='S', of='red'):
    rows = dict(sit=("..rRkrr..", ".rRrkrkr.", ".rkrkrrr.", ".rrrkrkr.", "..hwhwh..", "...h.h..."), fly=(".rr...rr.", "rRkr.rkrr", ".rrvbvrr.", "..vVbVv..", "..vvbvv..", "...hwh..."))[pose]; return bug(rows, dict(r=of, k='#2c1d2a', h='ink', w=('white', 3), b='ink', v=('wing', 1), V=('wing', 3)), 'W' if way == 'W' else 'E', 0 if pose == 'sit' else 6)
def dragonfly(k=0, way='E', of='teal', wing='wing', lift=8):
    side = (("......vv...vv..", ".....vVv..vVv..", ".....vVv.vVv...", "......vvvvv.hh.", "bBbBbBbbBBBbHhe", "......vvvvv.hh.", ".....vVv.vVv...", ".....vVv..vVv..", "......vv...vv.."), ("......vv.vv....", "......vVvVv....", ".......vVv..hh.", "bBbBbBbbBBBbHhe", ".......vVv..hh.", "......vVvVv....", "......vv.vv...."))[k]
    if way in 'SN': side = tuple(''.join(r[i] for r in side) for i in range(15)); side = side if way == 'S' else side[::-1]
    return bug(side, dict(v=(wing, 1), V=(wing, 3), b=of, h=of, e='#231d28'), 'W' if way == 'W' else 'E', lift)
def roller(pose='walk', k=0, way='E', of='slate'):
    rows = dict(walk=("...tstst....", "..stststst..", ".tststststh.", ".tststststhe", "..l.l.l.l.a."), ball=("..tst..", ".ststs.", "tststst", "tststst", ".ststs.", "..tst.."))[pose]; rows = rows if not k or pose == 'ball' else rows[:4] + (".l.l.l.l..a.",)
    out, sh = bug(rows, dict(s=of, t=of, h='ink', e='#1c1a26', l=(of, 0), a=(of, 3)), way); H = len(rows); dome = lambda r, c: rows[r][c] if way == 'E' else rows[r][::-1][c]
    for r in range(H):                                                                                                         # its rings: a dark edge to every other column, a light one beside it
        for c in range(len(rows[0])):
            ch = dome(r, c)
            if ch in 'st': top = r == 0 or dome(r - 1, c) not in 'st'; low = r + 1 >= H or dome(r + 1, c) not in 'st'; out[(r - H, c - len(rows[0]) // 2)] = tuple(int(v) for v in S_[of][int(max(0, min(4, (3 if ch == 't' else 1) + (1 if top else 0) - (1 if low else 0) - (1 if c > len(rows[0]) * .7 else 0))))][:3])
    return out, sh
def cricket(pose='sit', way='E'):
    rows = dict(sit=("..........aa...", ".........a..a..", "...h....a....a.", "..hhh..bbbb....", ".hhChhcbBebb...", "hh.CCcccbbb....", "h...l.l.l......", "...l..l..l....."), sing=("..........aa...", "...vv....a..a..", "...hVv..a....a.", "..hhhv.bbbb....", ".hhChhcbBebb...", "hh.CCcccbbb....", "h...l.l.l......", "...l..l..l....."))[pose]; return bug(rows, dict(c='sand', b='sand', h='brown', e='#1c1a26', a=('brown', 3), l=('brown', 1), v=('wing', 2), V=('wing', 3)), way)
def glowworm(k=0, way='E'): rows = ((".....ss..", "gg..sSsh.", "GGgsSsShe", "Ggg...l.l"), ("....sSs..", "gg.sSssh.", "GGgSs.She", "Ggg....l."))[k]; return bug(rows, dict(s='olive', h='brown', g='aqua', e='#1c1a26', l=('brown', 1)), way)
def scorpling(pose='walk', k=0, way='E'):
    rows = dict(walk=("..tTt........", ".Tt.tT...cc..", ".tT..y..cc.c.", ".Tt..Y..c..c.", ".tTbBbBb.cc..", "..bBbBbbbkc..", ".bbbbbbbbbbcc", ".l.l.l.l..c.c", "l.l.l.l...cc."), sting=("...tTtT......", "..Tt..tT.....", "..tT...yy.cc.", "..Tt....Yc..c", ".tTbBbBb.cc..", "..bBbBbbbkc..", ".bbbbbbbbbbcc", ".l.l.l.l..c.c", "l.l.l.l...cc."))[pose]; rows = rows if not k else rows[:7] + ("..l.l.l.l.c.c", ".l.l.l.l..cc."); return bug(rows, dict(t='orange', T='orange', b='orange', c='orange', y=('ember', 3), Y=('ember', 4), k='#2a2230', l=('orange', 0)), way)

def hermit(house='shell', pose='walk', k=0, way='E'):
    """A crab that lives in what it finds: a shell, a cup, a skull, somebody's helmet."""
    H_ = dict(shell=("...ss.......", "..sSrs......", ".sSrSSr.....", "sSrSSrSs....", "sSSrSSrSs...", ".srSSrSss..."), cup=("............", "..mmmmm.....", "nnmMMmm.....", "n.mMMmm.....", "nnmMmmm.....", ".MMMMMMM...."), skull=("...www......", "..wWWWww....", ".wWWWWWww...", ".wkkWkkww...", ".wkkWkkww...", "..wwkwww...."), helmet=("....i.......", "...iIi......", "..iIIii.....", ".iIIiiii....", ".iIIiiii....", "JJJJjjjjj..."))[house]
    low = ((".......c.e.e", "..cccccccc.c", ".l.l.l.cCCcc", "l..l..l.cCcc"), (".......c.e.e", "..cccccccc.c", "l..l.l.cCCcc", ".l.l..l.cCcc"))[k]
    if pose == 'walk': rows = H_[:4] + tuple(''.join(b if b != '.' else a for a, b in zip(x, y)) for x, y in zip(H_[4:6], low[:2])) + low[2:]
    else: rows = H_ + ("..ccCcc.....",)
    return bug(rows, dict(s='cream', r=('clay', 2), m='blue', n=('blue', 3), w='bone', k='#2a2230', i='slate', j='slate', c='orange', e='#2a2230', l=('orange', 1)), way)
def newt(k=0, way='E'):
    """Looked down on, as one does: it wriggles."""
    rows = ((".tt.....l..hh..", "tt.tt..l..hHHe.", "...ttbbBBbbHHhh", "....obBBBBbbHhh", ".....obbbbb.he.", "......l...l....", ".....l....l...."), ("...tt..l...hh..", "..tt.t..l.hHHe.", "tt..tbbBBbbHHhh", "....obBBBBbbHhh", ".....obbbbb.he.", ".......l.l.....", "......l...l...."))[k]; return bug(rows, dict(t='olive', b='olive', h='olive', o=('orange', 2), e='#1c1a26', l=('olive', 1)), way)
def skater(k=0, way='E'): rows = (("l.........l...", ".ll.....ll....", "...lbBblb.....", "...bBBbbbbhe..", "...lbbblb.....", ".ll.....ll....", "l.........l..."), (".l.......l....", "..ll...ll.....", "...lbBblb.....", "...bBBbbbbhe..", "...lbbblb.....", "..ll...ll.....", ".l.......l...."))[k]; return bug(rows, dict(l=('slate', 1), b='slate', h='slate', e='#1c1a26'), way)
def capsnail(k=0, way='E', of='red'): rows = (("...rrrr......", "..rRRwrr.....", ".rRwRRRrr..e.", "rRRRRwRrrr.e.", "rrwrrrrrwr.bb", "..mMMmmm..bb.", "..mMmmmbbbbb.", ".bbBbbbbbbb.."), ("...rrrr......", "..rRRwrr.....", ".rRwRRRrr...e", "rRRRRwRrrr.e.", "rrwrrrrrwr.b.", "..mMMmmm.bbb.", "..mMmmmbbbb..", "bbbBbbbbbb..."))[k]; return bug(rows, dict(r=of, w=('cream', 4), m='cream', b='sand', e=('sand', 1)), way)
def sporemite(k=0, way='S'): rows = (("...g...", ".ggGgg.", ".gGGgg.", "gGGgggg", ".gegeg.", ".ggggg.", "..l.l.."), (".......", "...g...", ".gGGgg.", "gGGgggg", "ggegegg", ".ggggg.", ".l...l."))[k]; return bug(rows, dict(g='aqua', e='#1d3440', l=('teal', 1)), 'E')
def digger(k=0, way='E'): rows = ((".kkookk.....", "kKkOokKkh..a", "kKkoOkkkhha.", "kkkookkkhee.", ".l..l..l..aa"), (".kkookk.....", "kKkOokKkh..a", "kKkoOkkkhha.", "kkkookkkhee.", "l..l..l...aa"))[k]; return bug(rows, dict(k='ink', o='orange', h='ink', e='ink', a=('orange', 3), l=('ink', 1)), way)
def frosthorn(k=0, way='E'): rows = (("....iii.....n", "..iiIIii...n.", ".iIIIiiii.nn.", ".iIIiiiiihn.n", ".iIiiiiihhhn.", ".iiiiiiihhe..", "..l..l...l..."), ("....iii.....n", "..iiIIii...n.", ".iIIIiiii.nn.", ".iIIiiiiihn.n", ".iIiiiiihhhn.", ".iiiiiiihhe..", ".l..l...l...."))[k]; return bug(rows, dict(i='ice', h='slate', n=('slate', 3), e='#1c1a26', l=('slate', 1)), way)
def hedgehog(pose='walk', k=0, way='E'):
    """Spines brown at the root and pale at the tip; frightened, it is a ball."""
    if pose == 'ball': rows = ["..s.s.s..", ".sssssss.", "sssssssss", "sssssssss", "sssssssss", ".sssssss.", "..sssss.."]
    else: rows = ["...s.s.s.....", "..sssssss....", ".sssssssss...", "sssssssssff..", ".ssssssssffF.", "ssssssssffeff", "..sssssfffffn", "...ffffffff..", ("...l.l...l.l.", "..l.l...l.l..")[k]]
    rows = [''.join('S' if ch == 's' and (c + 2 * r) % 5 == 0 else 'd' if ch == 's' and (c + 2 * r) % 5 == 2 else ch for c, ch in enumerate(row)) for r, row in enumerate(rows)]; im, sh = bug([r.replace('d', 's') for r in rows], dict(s='brown', S='brown', f='cream', e='#231d28', n='#2a2230', l=('cream', 0)), way); W_ = len(rows[0])
    for r, row in enumerate(rows if way == 'E' else [q[::-1] for q in rows]):                                                   # each spine: pale at its tip, dark beside it
        for c, ch in enumerate(row):
            k_ = (r - len(rows), c - W_ // 2)
            if ch == 'S': im[k_] = (232, 206, 166) if c < W_ * .55 else (206, 172, 128)
            elif ch == 'd': im[k_] = (100, 68, 50)
    return im, sh

def mouse(k=0, way='E', of='mouse'): rows = (".........oo.", "........oOOo", "...bbbbbbOo.", "..bBBBbbbBbb", ".tbBBbbbbbeb", "t.bBbbbbbbbbn", "t..bbbbbbbb.", ".tt.l..l..l.") if not k else (".........oo.", "........oOOo", "...bbbbbbOo.", "..bBBBbbbBbb", "..bBBbbbbbeb", ".tbBbbbbbbbbn", "t..bbbbbbbb.", ".tt..l..ll.."); rows = tuple(r.ljust(13, '.') for r in rows); return bug(rows, dict(b=of, o=of, O=('pink', 3), t=('pink', 1), e='#1c1a26', n=('pink', 2), l=('pink', 1)), way)
def duck(k=0, way='E', head='moss'): rows = ("......hhh....", ".....hHHhh...", ".....hHhehoo.", ".....hhhhOo..", "b....www.....", "bb..bbbbb....", ".bBbBBBbbb...", ".bBBwwBbbb...", "..bbbbbbb...."); return bug(rows, dict(h=head, b='brown', w=('cream', 3) if head == 'moss' else ('brown', 3), e='#1c1a26', o=('orange', 2), O=('orange', 3)), way)
def duckling(k=0, way='E'): rows = ("...yy.", "..yYeo", "y.yyy.", "yYYyy.", ".yyyy."); return bug(rows, dict(y='yellow', e='#1c1a26', o=('orange', 2)), way)

DOME = (".......oo.......", "......oOoo......", ".....wWggs......", "...ww....gss....", "..w........gs...", ".wW.........gs..", ".w..........gs..", "wW...........gs.", "wW...........gs.", "w............gs.", "w............gs.", "w............gs.", "w............gs.", "w............gs.", "w............gs.", "wmmmmmmmmmmmmgs.", ".PPPPPPPPPPPPp..", "pPPPPPPPPPPPPPp.", "pppppppppppppp..", ".pp........pp...")
def dome(what, floor='moss', up=7, dx=0):
    """At home: a dome of glass on a foot of wood, and in it whoever was caught, on a bit of the ground it came from."""
    im, sh = bug(DOME, dict(o='gold', w=('wing', 4), W=('wing', 4), g=('wing', 2), s=('wing', 1), m=floor, p='brown', P='brown'), 'E'); (a, l_) = what
    for (r, c), q in a.items(): im[(r - up, c - 1 + dx)] = q; sh.pop((r - up, c - 1 + dx), None)
    for (r, c), q in l_.items(): sh[(r - up, c - 1 + dx)] = q
    for k in ((-14, -6), (-13, -7), (-12, -7)): im[k] = (255, 255, 255)
    return im, sh
def net_item():
    """In the bag and in the hand: a hoop of brass, a bag of white mesh, a pole."""
    rows = ("...ooooo........", "..oxmxmxo.......", ".oxmxmxmxo......", ".omxmxmxmo......", ".oxmxmxmxo......", ".oomxmxmoo......", "..xoooooo.......", "..mxmx..hh......", "..xmxm...hh.....", "...xm.....hh....", "...m.......hh...", "............hh..", ".............hh.", "..............hh"); return bug(rows, dict(o='gold', m=('white', 3), x=('white', 1), h='brown'), 'E')


# ------------------------------------------------------------------------------------------------------------------------------ in all they do in the game
GOLD = dict(up='gold', low='gold', rim='gold')
def penguin(k=0, way='S'):
    """Small and round (the owner, 31 December: "cute penguins too! Not tall clumsy! Small cute"). It leans from one foot to the other."""
    w = 'E' if way in 'EW' else way
    rows = dict(S=("...kkkkk...", "..kKKkkkk..", ".kKKkkkkkk.", ".kwwwkwwwk.", ".kwewwwewk.", ".kpwyyywpk.", "kKkwYywwkkk", "kKwWWWwwwkk", "kkwWWWwwwkk", ".kwWWwwwwk.", ".kkwwwwwkk.", "..yyy.yyy.."), E=("...kkkkk...", "..kKKkkkk..", ".kKKkkkkkk.", ".kKkkkwkww.", ".kKkkwwewwe", ".kkkkpwwyyy", "kKkkkkwwwy.", "kKkkkwWWww.", "kKKkkwWWww.", ".kkkkwWwww.", "..kkkwwww..", "...yyy.yy.."), N=("...kkkkk...", "..kKKkkkk..", ".kKKKkkkkk.", ".kKKKkkkkk.", ".kKKkkkkkk.", ".kKkkkkkkk.", "kKkKKkkkkkk", "kKkKKkkkkkk", "kkkKkkkkkkk", ".kkkkkkkkk.", "..kkkkkkk..", "..yy...yy.."))[w]
    if k: rows = rows[:-1] + (dict(S="..yyy......", N="..yy.......", E="...yyy.....")[w] if k == 1 else dict(S="......yyy..", N=".......yy..", E=".......yy..")[w],)
    return bug(rows, PENGUIN, 'W' if way == 'W' else 'E')
PENGUIN = dict(k='navy', w='white', y=('orange', 2), Y=('orange', 3), e='#1c1a26', p=('pink', 3))
def slides(way='E'):
    """On its belly over the ice, its feet behind it and its wings back."""
    rows = dict(E=(".......kkkkk..", ".kk..kkKKkkkk.", "..kkkKKkkkwkww", "yykKKKkkkwwewe", ".yykkkkkkpwyyy", "yykwwwwwwwwwy.", "..wwwwwwwwww.."), S=("..yy...yy..", "...kkkkk...", "k.kKKkkkk.k", "kkKKkkkkkkk", ".kKkkkkkkk.", ".kwwwkwwwk.", ".kwewwwewk.", ".kpwyyywpk.", "..wwYywww.."), N=("...kkkkk...", "..kKKkkkk..", ".kKKkkkkkk.", "kkKKkkkkkkk", "k.kKkkkkk.k", "..kkkkkkk..", "...kkkkk...", "..yy...yy.."))['E' if way in 'EW' else way]
    return bug(rows, PENGUIN, 'W' if way == 'W' else 'E')
def whoops(way='S'):
    """Its feet have gone from under it: it leans back, its wings flung out and its beak open."""
    rows = dict(S=("kk..kkkkk..kk", ".kkkKKkkkkkk.", "..kKKkkkkkk..", "..kwwwkwwwk..", "..kwewwwewk..", "..kpwYYYwpk..", "...kwyyywk...", "...wWWwwww...", "...wWWwwww...", "..yywwwwwyy..", ".yYy.....yYy."),
                E=("...kkkkk.......", "..kKKkkwww.....", ".kKKkkwewwyy...", ".kKkkkwwpwwyy..", ".kkkkkkwwwww...", "kk.kKkkwWWww...", "kk.kkkwwWWwww..", "....kkwWWwwwyy.", "....kkkwwwwyYy.", ".....kkkkwwyyy."),
                N=("kk..kkkkk..kk", ".kkkKKkkkkkk.", "..kKKkkkkkk..", "..kKKkkkkkk..", "..kKkkkkkkk..", "..kkkkkkkkk..", "...kKkkkkk...", "...kkkkkkk...", "...kkkkkkk...", "..yy.....yy.."))['E' if way in 'EW' else way]
    return bug(rows, PENGUIN, 'W' if way == 'W' else 'E')
def onback(way='S', k=0):
    """On its back, looking up; its feet are the way it is said to lie, and one of them kicks, then the other."""
    S = ["...kkkkk...", "..kkkkkkk..", ".kwwwkwwwk.", ".kwewwwewk.", ".kpwyYywpk.", "kkwwwwwwwkk", "kkwWWWwwwkk", "k.wWWWwwwk.", "..wWWwwww..", "..kwwwwwk..", "..yy...yy..", ".yYy...yYy."]
    N = [".yYy...yYy.", "..yy...yy..", "..kwwwwwk..", "..wWWwwww..", "k.wWWWwww.k", "kkwWWWwwwkk", "kkwwwwwwwkk", ".kpwyYywpk.", ".kwewwwewk.", ".kwwwkwwwk.", "..kkkkkkk..", "...kkkkk..."]
    E = ["...............", "..kkk....kk.yy.", ".kwwpwwwwwwkyYy", "kkwewwwWWwwwy..", "kkkwyYwWWWwww..", "kkwewwwWWwwwy..", ".kwwpwwwwwwkyYy", "..kkk....kk.yy."]
    if k: S[10:] = ["..yy...yy..", ".yYy......."] if k == 1 else ["..yy...yy..", ".......yYy."]
    if k: N[:2] = ([".yYy.......", "..yy...yy.."] if k == 1 else [".......yYy.", "..yy...yy.."])
    if k == 1: E[1] = "..kkk....kkyy.."; E[2] = ".kwwpwwwwwwyYy."
    if k == 2: E[6] = ".kwwpwwwwwwyYy."; E[7] = "..kkk....kkyy.."
    return bug(tuple(dict(S=S, N=N, E=E)['E' if way in 'EW' else way]), PENGUIN, 'W' if way == 'W' else 'E')
def sitsdown(way='S'):
    """And sits there, its feet before it."""
    rows = dict(S=("...kkkkk...", "..kKKkkkk..", ".kKKkkkkkk.", ".kwwwkwwwk.", ".kwewwwewk.", ".kpwyyywpk.", ".kkwYywwkk.", "kkwWWwwwwkk", "kyykwwwkyyk", ".yYy...yYy."), E=("...kkkkk....", "..kKKkkkk...", ".kKKkkkkkk..", ".kKkkkwkww..", ".kKkkwwewwe.", ".kkkkpwwyyy.", ".kKkkkwwwy..", "kKKkkwWWww..", "kkkkkwwwwyy.", ".kkkkkwwyYYy"), N=("...kkkkk...", "..kKKkkkk..", ".kKKKkkkkk.", ".kKKKkkkkk.", ".kKKkkkkkk.", ".kKkkkkkkk.", ".kKKkkkkkk.", "kKKkkkkkkkk", "kkkkkkkkkkk", "..kkkkkkk.."))['E' if way in 'EW' else way]
    return bug(rows, PENGUIN, 'W' if way == 'W' else 'E')
def waddles(_): return {(w, n): f(w) for w in 'SEWN' for n, f in (('Stand', lambda w: penguin(0, w)), ('Walk0', lambda w: penguin(1, w)), ('Walk1', lambda w: penguin(2, w)), ('Hides', slides), ('Hurt', whoops), ('Lies', onback), ('Down0', lambda w: onback(w, 1)), ('Down1', lambda w: onback(w, 2)), ('Sits', sitsdown))}
def parrot(pose='sit', way='E', of='red', low='blue', edge='yellow'):
    """A parrot with a tail as long as itself: it sits, and it flies."""
    rows = {'sit': ("....rrr...", "...rRRrr..", "...rwwekk.", "...rrrwkk.", "..rRRrr...", ".bRRRrrr..", ".bBrRrrr..", ".bBbrrr...", ".ybbrr....", "..yb.l....", "..bb......", ".bb.......", ".b........"), 'up': (".....yy.......", "....ybb.......", "...ybBb.......", "..ybBRr.......", ".ybBRRr..rrr..", "..bbRRrrrrwekk", "..bbrRRRrrrrk.", "bbbbrrrrrr....", "..............", ".............."), 'down': ("..............", "..............", ".........rrr..", "..bb.rrrrrwekk", "..bbrRRRrrrrk.", "bbbbrRRrrr....", "....bBRr......", ".....bBb......", ".....ybb......", "......yy......")}[pose]
    return bug(rows, dict(r=of, b=low, y=edge, w=('white', 3), k='ink', e='#1c1a26', l=('ash', 1)), way)
def flies(of, low, edge): return lambda _: sides(Stand=lambda w: parrot('sit', w, of, low, edge), Fly0=lambda w: parrot('up', w, of, low, edge), Fly1=lambda w: parrot('down', w, of, low, edge))
def sheep(k=0, way='E'):
    rows = (("...wwwww.....", "..wWWWwwww...", ".wWWWWwwwwkk.", ".wWWwwwwwkkkk", "wwWWwwwwwkkek", "wwwwwwwwwwkkk", ".wwwwwwwwwk..", "..wwwwwwww...", "..k.k..k.k...", "..k.k..k.k..."), ("...wwwww.....", "..wWWWwwww...", ".wWWWWwwwwkk.", ".wWWwwwwwkkkk", "wwWWwwwwwkkek", "wwwwwwwwwwkkk", ".wwwwwwwwwk..", "..wwwwwwww...", "..kk....kk...", ".k..k..k..k.."), ("...wwwww.....", "..wWWWwwww...", ".wWWWWwwww...", ".wWWwwwwwww..", "wwWWwwwwwwkk.", "wwwwwwwwwkkkk", ".wwwwwwwwkkek", "..wwwwwww.kkk", "..k.k..k.k.k.", "..k.k..k.k..."))[k]; return bug(rows, dict(w='fleece', k='ink', e=('bone', 4)), way)
def lamb(k=0, way='E'):
    rows = (("......kk.", "wwwwwkkek", "wWWwwkkkk", "wWwwwwk..", ".wwwwww..", ".k.k.k.k.", ".k.k.k.k."), ("......kk.", "wwwwwkkek", "wWWwwkkkk", "wWwwwwk..", ".wwwwww..", ".kk...kk.", "k..k.k..k"))[k]; return bug(rows, dict(w='fleece', k='ink', e=('bone', 4)), way)
def grazes(_): return sides(Walk0=lambda w: sheep(0, w), Walk1=lambda w: sheep(1, w), Other0=lambda w: sheep(2, w))
def tortoise(k=0, way='E'):
    rows = (("...ssss.....", "..sSSsss.hh.", ".sSsSSsshHh.", ".ssSSsssshe.", "sssssssssh..", ".ll.....ll.."), ("...ssss.....", "..sSSsss.hh.", ".sSsSSsshHh.", ".ssSSsssshe.", "sssssssssh..", "..ll...ll..."))[k]; return bug(rows, dict(s='moss', h='olive', e='#1c1a26', l=('olive', 1)), way)
def hare(pose='sit', way='E'):
    """White all over but the tips of its ears."""
    rows = {'sit': ("......k.k..", "......WwW..", "......wpw..", "......WwWw.", "..www.wWWww", ".wWWWwwWewn", "wWWWWwwwww.", "swWWWWwwww.", ".wwwwwwww..", "..ss...ss.."), 'leap': ("......kk.....", "......wpWw...", "..wwwwwwWWww.", ".wWWWWwwWweww", "sWWWWWwwwwwwn", ".wWWWwwwwwww.", ".wwwww...www.", "ww.........ww")}[pose]
    return bug(rows, dict(w='snow', s='snow', k=('slate', 1), p=('pink', 3), n=('pink', 2), e='#1c1a26'), way)
def hares(_): return sides(Stand=lambda w: hare('sit', w), Fly1=lambda w: down(hare('leap', w), 1))
def heron(pose='stand', way='E'):
    """A heron, as tall as a man, on legs like reeds: it stands, steps, and strikes down into the water."""
    rows = {'stand': ("......kkww...", "....kk.wwe...", ".......wwwyyy", ".......ww....", "........w....", "........w....", ".......ww....", ".......w.....", ".......ww....", "..bb....ww...", ".bBBbbb.ww...", "bBBBBbbbwW...", "bBBBBbbbwww..", ".kbBBbbbbw...", "..kkbbbb.....", "....kbb......", "......l......", "......l.l....", "......ll.....", "......l......", "......l......", ".....ll......"),
            'step': (".......kkww...", ".....kk.wwe...", "........wwwyyy", "........ww....", ".........w....", "........ww....", "........w.....", "........ww....", "..bb.....ww...", ".bBBbbb..ww...", "bBBBBbbb.wW...", "bBBBBbbbwwww..", ".kbBBbbbbww...", "..kkbbbbb.....", "....kbbb......", "......l.l.....", ".....l...l....", ".....l...l....", "....l....l....", "....l.....l...", "...ll.....ll.."),
            'strike': ("..bb..........", ".bBBbbb.......", "bBBBBbbbww....", "bBBBBbbbbwww..", ".kbBBbbbb..ww.", "..kkbbbb....w.", "....kbb....ww.", "......l....kw.", "......l.l..we.", "......l.l...y.", "......l.l...y.", "......l.l...y.", ".....ll.ll....")}[pose]
    return bug(rows, dict(b='heron', w='white', k='ink', y=('orange', 3), l=('sand', 1), e='#1c1a26'), way)
def wades(_): return sides(Stand=lambda w: heron('stand', w), Walk0=lambda w: heron('step', w), Walk1=lambda w: heron('stand', w), Strike1=lambda w: heron('strike', w))
def frog(pose='sit', way='E'):
    """A lantern frog: what it blows up to sing is a light."""
    rows = {'sit': (".....gg..", "....gGeg.", "..ggGGggg", ".gGGgggwt", "ggGgggwt.", "gg.gg.gg."), 'sings': (".....gg...", "....gGeg..", "..ggGGggg.", ".gGGgggTTt", "ggGggwTTTT", "gg.gg.TTTt", ".......tt."), 'leap': ("......gg..", "....ggGeg.", "..gGGGgggg", ".gGGggggw.", "gGggggww..", "gg...gg...", "g..... .g.")}[pose]
    return bug(rows, dict(g='fen', w='cream', t='glow', T='glow', e='#1c1a26'), way)
def frogs(_): return sides(Stand=lambda w: frog('sit', w), Other0=lambda w: frog('sings', w), Fly1=lambda w: frog('leap', w))
E_W = dict(S='E', E='E', W='W', N='W')                                                                                       # which side is shown for each of the four ways


def sides(**poses):
    """{(way, pose): picture} of one that is seen from the side whichever way it goes: each pose a function of that side."""
    return {(w, name): make(E_W[w]) for w in 'SEWN' for name, make in poses.items()}
def flutters(coat):
    """Up, half and down; and at rest, its wings shut over its back."""
    look = GOLD if coat == 'gold' else KINDS_FLY[coat]; fly = lambda k, w: butterfly(k, 'S' if w in 'SN' else w, lift=0, **look)
    return {(w, name): fly(k, w) for w in 'SEWN' for name, k in (('Fly0', 'open'), ('Fly1', 'half'), ('Fly2', 'shut'))} | {(w, 'Stand'): butterfly('shut', E_W[w], lift=0, **look) for w in 'SEWN'}
def moths(coat):
    look = dict(up='ash', low='ember', body='ink', rim='ink', eye=('ember', 3)) if coat == 'skull' else {}
    return {(w, name): moth(k, lift=0, **look) for w in 'SEWN' for name, k in (('Fly0', 'open'), ('Fly1', 'half'), ('Stand', 'sit'))}
def sparks(of): return {(w, name): firefly(on, w, of, lift=0) for w in 'SEWN' for name, on in (('Fly1', True), ('Other0', False))}
def leaps(of): return sides(Stand=lambda w: grasshopper('sit', w, of), Fly1=lambda w: down(grasshopper('leap', w, of), 5))
def spotted(of): return {(w, name): make(w) for w in 'SEWN' for name, make in (('Stand', lambda w: ladybird('sit', w, of)), ('Fly1', lambda w: down(ladybird('fly', w, of), 6)))}
def hangs(of): return {(w, name): dragonfly(k, w, of, lift=0) for w in 'SEWN' for name, k in (('Fly0', 0), ('Fly1', 1))}
def rolls(_): return sides(Walk0=lambda w: roller('walk', 0, w), Walk1=lambda w: roller('walk', 1, w), Hides=lambda w: roller('ball', 0, w))
def sings(_): return sides(Stand=lambda w: cricket('sit', w), Other0=lambda w: cricket('sing', w))
def stings(_): return sides(Walk0=lambda w: scorpling('walk', 0, w), Walk1=lambda w: scorpling('walk', 1, w), Ready=lambda w: scorpling('sting', 0, w))
def shelters(house): return sides(Walk0=lambda w: hermit(house, 'walk', 0, w), Walk1=lambda w: hermit(house, 'walk', 1, w), Hides=lambda w: hermit(house, 'hides', 0, w))
def prickles(_): return sides(Walk0=lambda w: hedgehog('walk', 0, w), Walk1=lambda w: hedgehog('walk', 1, w), Hides=lambda w: hedgehog('ball', 0, w))
def goes(make): return sides(Walk0=lambda w: make(0, w), Walk1=lambda w: make(1, w))
def floats(p):
    """On the water: a lighter line where it lies in it."""
    im, sh = p; low = max(r for r, _ in im); cs = [c for r, c in im if r == low]; return {**im, **{(low + 1, c): (150, 190, 214) for c in range(min(cs) - 1, max(cs) + 2)}}, sh
def swims(make): return sides(Stand=lambda w: floats(make(0, w)), Walk0=lambda w: make(0, w))
def down(p, rows): return {(r + rows, c): q for (r, c), q in p[0].items()}, {(r + rows, c): q for (r, c), q in p[1].items()}


CRITTERS = {**{'butterfly' + ('' if k == 'sun' else '-' + k): (flutters, k) for k in ('sun', 'blue', 'rose', 'moon', 'ash', 'gold')}, **{'ladybird' + ('' if k == 'red' else '-' + k): (spotted, k) for k in ('red', 'gold')}, **{'grasshopper' + ('' if k == 'grass' else '-' + k): (leaps, k) for k in ('grass', 'gold')},
            **{'dragonfly' + ('' if k == 'teal' else '-' + k): (hangs, k) for k in ('teal', 'blue', 'red', 'gold')}, 'hedgehog': (prickles, None), 'duck': (swims, lambda k, w: duck(k, w, 'mouse')), 'drake': (swims, duck), 'duckling': (swims, duckling), 'pond-skater': (goes, skater), 'newt': (goes, newt), 'lamp-moth': (moths, 'lamp'),
            'roller': (rolls, None), 'cave-cricket': (sings, None), 'glowworm': (goes, glowworm), 'mouse': (goes, mouse), 'mouse-gold': (goes, lambda k, w: mouse(k, w, 'gold')), 'firefly': (sparks, 'glow'), 'emberfly': (sparks, 'ember'), 'scorpling': (stings, None),
            **{'hermit-crab' + ('' if k == 'shell' else '-' + k): (shelters, k) for k in ('shell', 'cup', 'skull', 'helmet')}, 'skull-moth': (moths, 'skull'),
            'penguin': (waddles, None), 'snow-hare': (hares, None), 'frosthorn': (goes, frosthorn), 'mere-strider': (wades, None), 'lantern-frog': (frogs, None), 'cap-snail': (goes, lambda k, w: capsnail(k, w, 'blue')), 'cap-snail-rose': (goes, lambda k, w: capsnail(k, w, 'pink')), 'spore-mite': (goes, sporemite), 'parrot': (flies('red', 'blue', 'yellow'), None), 'parrot-blue': (flies('blue', 'yellow', 'orange'), None), 'parrot-green': (flies('grass', 'red', 'yellow'), None), 'tortoise': (goes, tortoise), 'sheep': (grazes, None), 'lamb': (goes, lamb)}


if __name__ == '__main__':
    from PIL import Image
    z, cell, high, across = 6, 20, 18, 12; each = [(n, k, p) for n, (f, a) in CRITTERS.items() for k, p in f(a).items() if k[0] in 'EW' or n.startswith('butterfly') or n.startswith('dragonfly')]
    sheet = Image.new('RGB', (across * cell, (len(each) // across + 1) * high), (96, 104, 74))
    for i, (n, k, (im, _)) in enumerate(each):
        for (r, c), q in im.items(): sheet.putpixel(((i % across) * cell + cell // 2 + c, (i // across) * high + high - 2 + r), tuple(int(v) for v in q[:3]))
    sheet.resize((sheet.width * z, sheet.height * z), 0).save(sys.argv[1]); print(len(each), 'pictures', sheet.size)
