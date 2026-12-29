# What is worn of the metals as it lies in the bag (decision 0196): each piece by itself, seen from the front, made from the very sculpture that is worn, as large as a slot takes. Written out as letters for the game:
#
#   python3 -W ignore tools/mockups/gearbag.py out.png        a look at them, beside what the bag had already
#   python3 -W ignore tools/mockups/gearbag.py --export       src/Game.Client/Art/ItemArt.Metal.g.cs

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import explorer as E  # noqa: E402
import little_folk as L  # noqa: E402
import metalgear as G  # noqa: E402,F401
import sculpt as S  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); L.S.SHELF = S.SHELF = os.path.join(ROOT, "build", "sculpt", "seen")
PIECES = (("LampCap", "head", "lampcap"), ("CandleHat", "head", "candlehat"), ("MoleCap", "head", "molecap"), ("LampJacket", "body", "lampjacket"), ("QuiltedJacket", "body", "quilted"), ("DiggersApron", "body", "digger"), ("CopperBoots", "legs", "copperlegs"),
          ("CrestedHelmet", "head", "crested"), ("OwlHelmet", "head", "owlhelm"), ("WatchHat", "head", "watchhat"), ("Breastplate", "body", "cuirass"), ("FeatherMail", "body", "scales"), ("WatchCoat", "body", "greatcoat"), ("BronzeGreaves", "legs", "bronzelegs"))
PARTS = dict(head=("hat",), body=("body",), legs=("legs", "feet")); SLOT = 16; SIZES = {}


def alone(family, kind, size):
    """One piece of what is worn by itself: {(row, column): colour}."""
    E.BUILD.update(size=size, big=1.0, wide=1.0, deep=1.0, thin=1.0, arms=0.0, goggles=0.0)
    o, dress = E.explorer("front", L.Pose(), **{family: kind}); o.hold(); s = o.s; keep = [k for k, r in enumerate(s.rounds) if s.parts[int(r[1])] in PARTS[family]]
    s.rounds, s.what = [s.rounds[k] for k in keep], [s.what[k] for k in keep]; o.marks = [m for m in o.marks if m[5] is None]; o.hold = lambda: None
    return dict(o.draw(dress))


# A coat worn is mostly arms and shoulders, and by itself it looks like a loaf: a slot shows it laid out instead, as the bag has shown coats since decision 0136, its sleeves to either side, a belt, the light from the upper left. Letters: a b d f the stuff from light to dark, c e collar and cuffs, g h i the belt and its buckle.
RAMP = {k: [tuple(int(v) for v in c) for c in np.asarray(v)] for k, v in E.DRESS.items()}
BASE = ["................","....abccccbd....","..aabbceecddff..",".aabbbbccdddddf.","aabbbbbccddddddf","abbbbbbcceddddff","abbbfbbbccdfddff","cebf.bbbbcd.fdce","....ghhhihhg....","....ghhiiihg....","....bbbbfddd....","...abbbbfddddf..","...abbbbfddddf..","...abbbdfdddff..","...dddddffffff..","................"]
COATS = {}


def ramp4(n,s=0): r=RAMP[n]; return dict(a=r[5+s],b=r[4+s],d=r[3+s],f=r[2+s],z=r[1+s])
def piece(main,trim,belt,over,extra,shift=0,trimtones=(5,4),belttones=(2,3),buckle=("lamp",3)):
    pal=ramp4(main,shift); pal.update(c=RAMP[trim][trimtones[0]],e=RAMP[trim][trimtones[1]],g=RAMP[belt][belttones[0]],h=RAMP[belt][belttones[1]],i=RAMP[buckle[0]][buckle[1]]); pal.update({k:RAMP[n][t] for k,(n,t) in extra.items()})
    rows=[list(r) for r in BASE]
    for y,x,t in over:
        for i,ch in enumerate(t):
            if ch==' ': continue
            rows[y][x+i]=ch
    return rows,pal


# A: a leather jacket, copper plates on its shoulders, a strap across with brass on it
COATS['LampJacket']=piece('jacket','strap','strap',[
 (2,1,".oOOo"),(3,0,".oOOOoo"),(4,0,"oOOOoo"),(5,0,"roooor"),(2,10,"oorr"),(3,9,"oorrr"),(4,10,"oorrrR"),(5,10,"rrrrRR"),
 (3,6,"ss"),(4,7,"s"),(5,8,"sY"),(6,8,"Ys"),(7,9,"s"),(3,8,"b"),(4,8,"d"),(5,7,"b"),(6,7,"b"),(5,10,"rr"),(6,10,"d"),
],dict(O=('copper',5),o=('copper',4),r=('copper',3),R=('copper',2),s=('strap',1),Y=('lamp',2)),trimtones=(2,1))
# B: quilted: stitched in squares
COATS['QuiltedJacket']=piece('quilt','copper','strap',[(3,7,"cc"),(4,7,"cc"),(5,7,"ce"),(6,8,"c")],{},trimtones=(3,2))
# C: a blue-grey shirt, a smith's apron before it
COATS['DiggersApron']=piece('work','strap','strap',[
 (2,5,"q"),(2,10,"q"),(3,5,"q"),(3,10,"q"),(4,5,"pPPpqq"),(5,5,"PPPpqq"),(6,5,"PPppqq"),(7,5,"Ppppqq"),(8,4,"tPPpiqqt"),(9,4,"tppiiqqt"),(10,4,"PPPpqqqv"),(11,3,"PPPppqqqv"),(12,3,"PPwpwqwqv"),(13,3,"Pppppqqvv"),(14,3,"qqqqqvvvv"),(11,12,".."),(12,12,".."),(13,12,".."),(14,12,".."),
],dict(P=('jacket',4),p=('jacket',3),q=('jacket',2),v=('jacket',1),t=('strap',1),w=('copper',5)),trimtones=(3,2))
# A: a breastplate over blue
COATS['Breastplate']=piece('blue','bronze','strap',[
 (1,6,"kkkk"),(2,5,"MBBMMm"),(3,4,"MWBBMMmm"),(4,4,"MBBMMMmn"),(5,4,"MBMMmMmn"),(6,4,"MMMMmmnn"),(7,4,"nMMmmmnn"),(8,4,"NnMMmnnN"),
 (10,4,"SssSssSs"),(11,3,"SssSssSssS"),(12,3,"SssSssSssS"),(13,3,"ssSssSssS"),(14,3,"b.b.d.f.f"),(11,12,".."),(12,12,".."),(13,12,".."),(14,12,".."),
],dict(W=('bronze',6),B=('bronze',5),M=('bronze',4),m=('bronze',3),n=('bronze',2),N=('bronze',1),k=('blue',1),S=('strap',2),s=('strap',4)),trimtones=(4,3))
# B: scales like feathers, a blue scarf
COATS['FeatherMail']=piece('bronze','blue','strap',[
 (14,3,"b.b.b.f.f.f"),(1,4,"UuuuvvvV"),(2,5,"UUuuvV"),(3,7,"uvV"),(4,7,"UuV"),(5,8,"uV"),(6,8,"uV"),(7,8,"uV"),(8,8,"uV"),(9,8,"vV"),
],dict(n=('bronze',2),N=('bronze',1),U=('blue',5),u=('blue',4),v=('blue',3),V=('blue',2)),trimtones=(4,3))
# C: a long green coat, buttons down it, a high collar
COATS['WatchCoat']=piece('moss','strap','strap',[
 (1,4,"Rrrrrrrq"),(2,5,"Rrrrrq"),(3,6,"Rrrq"),(4,7,"rq"),
 (5,6,"Y"),(5,9,"y"),(7,6,"Y"),(7,9,"y"),(11,6,"Y"),(11,9,"y"),(13,6,"Y"),(13,9,"y"),(5,7,"d"),(6,7,"d"),(7,7,"d"),(10,7,"d"),(11,7,"d"),(12,7,"d"),(13,7,"d"),(5,8,"f"),(6,8,"f"),(7,8,"f"),
 (14,2,"abbbd..ffffz"),(15,2,"ddddf..zzzzz"),(13,2,"a"),(12,13,"f"),(13,13,"f"),
],dict(R=('crest',4),r=('crest',3),q=('crest',1),Y=('lamp',2),y=('lamp',1)),trimtones=(3,2),shift=0)
def pattern(name, where, light, dark):
    rows,pal=COATS[name]
    for y in range(16):
        for x in range(16):
            if rows[y][x] in 'abdf' and where(x,y): rows[y][x]=light if rows[y][x] in 'ab' else dark
pattern('QuiltedJacket',lambda x,y:(x%4==1 and y%4==3) or (x%4==3 and y%4==1),'d','f')
pattern('FeatherMail',lambda x,y:(x+y)%2==0 and y!=14,'d','f')
for y,x,ch in ((3,3,'a'),(4,2,'a'),(5,3,'a'),(11,4,'a')): COATS['FeatherMail'][0][y][x]=ch


def picture(family, kind):
    """As large as fits, in the middle of a slot; a coat laid out."""
    if family == "body":
        rows, pal = COATS[{k: n for n, _, k in PIECES}[kind]]; return {(y, x): pal[c] for y, r in enumerate(rows) for x, c in enumerate(r) if c != "."}
    best = None
    for size in np.arange(1.45, 0.40, -0.03):
        im = alone(family, kind, float(size)); r, c = zip(*im); h, w = max(r) - min(r) + 1, max(c) - min(c) + 1
        if h <= SLOT - 1 and w <= SLOT - 1: best = im, min(r), min(c), h, w; SIZES[kind] = float(size); break
    if best is None: raise SystemExit("%s does not fit a slot" % kind)
    im, top, left, h, w = best; down, across = (SLOT - h + 1) // 2, (SLOT - w) // 2; return {(r - top + down, c - left + across): tuple(int(v) for v in q) for (r, c), q in im.items()}


if __name__ == "__main__":
    made = [(name, picture(family, kind)) for name, family, kind in PIECES]
    print("  ".join("%s %.2f" % q for q in SIZES.items()))
    if sys.argv[1] == "--export":
        letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
        out = ["// Written by tools/mockups/gearbag.py: what is worn of copper and of bronze as it lies in the bag, each piece as it is sculpted, by itself (decision 0196). Never edited by hand. ItemArt.cs is the hub.", "", "using Engine.Graphics;", "", "namespace Game.Art;", "",
               "public static partial class ItemArt", "{"]
        for name, im in made:
            tones = sorted(set(im.values()), key=sum); at = {t: letters[k] for k, t in enumerate(tones)}
            out += ["    internal static PixelCanvas %s() => Sprites.Sprite(" % name, "    ["] + ['        "%s",' % "".join(at[im[r, c]] if (r, c) in im else "." for c in range(SLOT)) for r in range(SLOT)]
            out += ["    ], new Pal { %s });" % ", ".join("{ '%s', \"#%02x%02x%02x\" }" % (at[t], *t) for t in tones), ""]
        out[-1] = "}"; open(os.path.join(ROOT, "src/Game.Client/Art/ItemArt.Metal.g.cs"), "w", newline="\n").write("\n".join(out) + "\n"); print(max(len(set(im.values())) for _, im in made), "tones at most"); sys.exit()
    from PIL import Image
    k, n = 9, 7; d = np.zeros((2 * (SLOT + 4) + 4, n * (SLOT + 4) + 4, 3), np.uint8); d[:] = (44, 40, 58)
    for q, (name, im) in enumerate(made):
        y0, x0 = 4 + (q // n) * (SLOT + 4), 4 + (q % n) * (SLOT + 4); d[y0:y0 + SLOT, x0:x0 + SLOT] = (62, 57, 82)
        for (r, c), v in im.items(): d[y0 + r, x0 + c] = v
    Image.fromarray(d).resize((d.shape[1] * k, d.shape[0] * k), 0).save(sys.argv[1])
