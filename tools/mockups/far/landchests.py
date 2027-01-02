# The chests of the far lands (milestone 30; the owner, 1 January 2027, of picture 345: "Very good!"), on the body of the chests for a home that the owner approved (chests.py). One to a land, of what its people had: pine under snow, woven reed, the cap of a mushroom,
# black glass that is hot inside yet, marble with ivy on it, bamboo, and blue paint with flowers. `chest(kind, turn, small)`: how far its lid is up, from 0 to 1; and as it lies in the bag. What lies on a lid is there while it is shut. found.py hands them on to export_home.py.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/far/landchests.py <out.png>

import os
import sys

sys.dont_write_bytecode = True
sys.path[:0] = [os.path.dirname(os.path.dirname(os.path.abspath(__file__)))]
import numpy as np  # noqa: E402
import chests as C  # noqa: E402
from block import field, ramp  # noqa: E402

FROST=ramp("#5f79b2","#86a1d4","#b2c6ea","#d3e0f6","#ebf2fd","#fbfdff","#ffffff"); INLAY=ramp("#123240","#1c4c5c","#2a7080","#3e98a0","#6cc2be","#aee4d8","#eefcf2")
REED=ramp("#241a10","#48351c","#6f5529","#987a3a","#bf9f54","#dfc680","#f8ecb8")
DUCK=ramp("#123024","#1d4a2c","#2f6a33","#4d8f3c","#7ab648","#b2d862","#e6f49a")
SHROOM=ramp("#141236","#232058","#37347e","#5352a6","#7a7ccc","#aab0ea","#e0e6ff")
CAPS=ramp("#0c2c4c","#12486e","#1a6c94","#2a98b8","#54c8d6","#98ecec","#e2fffa")
BASALT=ramp("#121016","#201d28","#322e3c","#4a4554","#67616f","#8d8692","#c2bcc4")
EMBER=ramp("#5c1612","#96281a","#d04a1e","#f2782a","#ffac44","#ffd97a","#fff6c8")
MARBLE=ramp("#4e4a58","#7a7480","#a69fa6","#c9c2c2","#e2dcd6","#f3efe8","#ffffff")
GOLDEN=ramp("#3c2414","#6c4418","#a06c1e","#d09a30","#f0c456","#fce690","#fffbe0")
BAMBOO=ramp("#22240f","#414a18","#647024","#8c9a38","#b6c254","#dadf84","#f8f7c4")
PAINT=ramp("#12203a","#1e3558","#2f5078","#47719a","#6c98bb","#9fc2d8","#dceef6")
IVY=ramp("#0f2a1e","#1a4428","#286033","#3f8340","#64a84e","#98cc62","#d4ec94")
def noise(a,b,s,k): return field(np.asarray(a,float)+40,np.asarray(b,float)+60,s,k)
def put(s,rows,x0,y0,pal,only=None):
    """Something small drawn by hand upon it: (x0, y0) from the middle of its foot, up is less. `only`: the stuffs it may lie on; none: anywhere, and beyond its edge."""
    for i,r in enumerate(rows):
        for j,c in enumerate(r):
            y,x=s.oy+y0+i,s.ox+x0+j
            if c in pal and 0<=y<s.on.shape[0] and 0<=x<s.on.shape[1] and (only is None or (s.on[y,x] and s.kind[y,x] in only)): s.rgb[y,x]=pal[c]; s.on[y,x]=True
def tones(r,letters="0123456"): return {c:tuple(int(v) for v in r[k]) for k,c in enumerate(letters)}
def snow(turn, small):
    """Of pine in iron that is white with frost. Snow lies on its lid, thick, with a blue edge, and icicles hang from it."""
    W=FROST
    def over(lid,x,arc,z): edge=.98+.34*(noise(x*1.0,0*x,5.2,3)-.5)*2+.16*np.sin(x*.9+1); top=lid&(arc>edge); low=top&(arc<edge+.20); lump=noise(x*.8,arc*6,5.4,7)-.5; return top,np.where(low,-2.3,-.05+1.3*lump-.12*np.clip(x-8,0,9)-.5*np.clip(edge+.45-arc,0,.5)*2)
    s=C.chest(C.PINE,C.STEEL,C.BRASS,over=(W,over),turn=turn,small=small); P=tones(W)
    if small: return s
    for y,x in zip(*np.nonzero(s.on)):                                       # its edge against the snow behind it
        if (not s.on[y-1,x] or not s.on[y,x-1]) and s.rgb[y,x].min()>150: s.rgb[y,x]=W[1 if not s.on[y-1,x] else 2]
    for x,l in ((-10,3),(-8,2),(-5,4),(5,2),(7,4),(10,3)) if turn==0 else ():
        for k in range(l): put(s,["4" if k==0 else "5" if k<l-1 else "2"],x,-9+k,P)
    put(s,["..454..",".45665.","4566654","3455443"],-18,-2,P); put(s,["..454.",".45665","456654","344543"],11,-2,P); return s
def marsh(turn, small):
    """Woven of reed and tied with cord, a peg to shut it; duckweed has dried on its lid and along its foot."""
    def over(lid,x,arc,z): g=noise(x,arc*9+z,4.2,11); return np.where(lid,(g>.66)&(arc>.5)&(turn<.6),(g>.60-.05*(5-z))&(z<5)),.7*(noise(x*3,arc*20+z*2,1.6,5)-.3)
    s=C.chest(REED,C.CORD,C.PEG,held="cord",shut="peg",over=(DUCK,over),turn=turn,small=small); R=np.asarray(REED,float); wood=s.on&(s.kind==0)
    for y,x in zip(*np.nonzero(wood)):                                     # woven: over two, under two
        q=((x-s.ox)//2+(y-s.oy)//2)%2; c=s.rgb[y,x]; n=np.abs(R-c).sum(1).argmin(); s.rgb[y,x]=R[int(np.clip(n+(1 if q and (y-s.oy)%2==0 else -1 if not q and (y-s.oy)%2 else 0),1,6))]
    return s
def glow(turn, small):
    """Its lid the cap of a mushroom, spots and all, its gills giving light; small ones grow at its foot."""
    def over(lid,x,arc,z):
        return lid,-.6+.3*(noise(x,arc*8,4,2)-.5)
    s=C.chest(SHROOM,C.VERDIGRIS,C.BRASS,held="sewn",shut="ring",over=(CAPS,over),turn=turn,small=small); P=tones(CAPS); S=tones(SHROOM)
    if small:
        for x0,y0,rows in ((-5,-11,["66","56"]),(0,-12,["66","56"]),(3,-10,["6"]),(-2,-9,["6"])): put(s,rows,x0,y0,P,only=(0,7))
        return s
    if turn==0:
        for x0,y0,rows in ((-9,-20,[".66.","6666","5665",".55."]),(-2,-23,[".66.","5665",".55."]),(4,-19,[".666.","66666","56665",".555."]),(-4,-16,[".6.","565"]),(8,-23,["66.","566"]),(10,-15,[".6","65"]),(-12,-15,["6.","56"]),(1,-14,["66","55"])): put(s,rows,x0,y0,P,only=(0,7))
        for x in range(-11,12,2): put(s,["5"],x,-8,P,only=(0,1,4))               # its gills, that glow
    put(s,["..445..",".45664.","3456543",".2aaa2.","..bbc..","..bbc.."],-19,-6,{**P,"a":S["5"],"b":S["4"],"c":S["2"]}); put(s,[".45.","3564",".bc.",".bc."],-13,-3,{**P,"b":S["4"],"c":S["2"]}); put(s,[".45.","3564",".bc."],12,-4,{**P,"b":S["4"],"c":S["2"]}); return s
def line(x,y,P):
    """How far places lie from a line with corners."""
    best=np.full(np.shape(x),99.0)
    for (ax,ay),(bx,by) in zip(P,P[1:]):
        dx,dy=bx-ax,by-ay; t=np.clip(((x-ax)*dx+(y-ay)*dy)/(dx*dx+dy*dy),0,1); best=np.minimum(best,np.hypot(x-ax-t*dx,y-ay-t*dy))
    return best
CRACKS=[[(-13,8.2),(-8.5,10.6),(-4.5,9.4),(.5,12.4),(5.2,10.8),(9,13.4),(13,12.6)],[(-4.5,9.4),(-2.6,6.2),(-4.2,3.4)],[(5.2,10.8),(6.8,7.4),(5.0,4.6),(6.4,2.2)],[(.5,12.4),(-.8,15.2)],[(-8.5,10.6),(-10,14.4)],
        [(-13,27.4),(-9.4,24.6),(-7.6,21.0)],[(13,26.4),(9.6,24.2),(8.4,20.6)]]
def fire(turn, small):
    """Of black glass that has cracked and is hot inside yet; copper that has run a little."""
    def over(lid,x,arc,z):
        v=np.where(lid,arc*8,z+20); d=np.full(np.shape(x),99.0)
        for k,c in enumerate(CRACKS): d=np.minimum(d,line(np.asarray(x,float),v,c)+(.14 if k in (1,2,3,4,7) else 0))
        return d<.62,np.where(d<.34,2.4,-.7)
    s=C.chest(BASALT,C.COPPER,EMBER,held="rivets",over=(EMBER,over),turn=turn,small=small); E=tones(EMBER); K=tones(BASALT)
    if small: return s
    put(s,["..5..",".354.","13531","11331"],-19,-2,K); put(s,[".5.","354","131"],14,-1,K); put(s,["3"],-15,1,E); put(s,["2"],12,1,E); return s
def ruin(turn, small):
    """Of veined marble in gold, a band of small stones set into it, a gem for a lock; ivy has it by the shoulder."""
    def over(lid,x,arc,z):
        k=np.floor((x+40)/2.0).astype(int); band=(~lid)&(z>2.6)&(z<5.4); return band,np.where((k+np.floor(z/1.5).astype(int))%2==0,1.0,-1.6)
    s=C.chest(MARBLE,GOLDEN,C.GEM,held="rivets",shut="stone",over=(INLAY,over),turn=turn,small=small); P=tones(IVY)
    if small or turn>0: return s
    M=np.asarray(MARBLE,float)                                                # veins, a tone deeper, that run over it aslant
    for y,x in zip(*np.nonzero(s.on&(s.kind==0))):
        u,v=x-s.ox,y-s.oy; d=line(np.array([float(u)]),np.array([float(v)]),[(-11,-10),(-8,-13),(-4,-14),(-1,-17),(4,-18),(8,-22),(11,-23)])[0]; e=min(line(np.array([float(u)]),np.array([float(v)]),c)[0] for c in ([(4,-18),(3,-22),(5,-26)],[(-4,-14),(-3,-10)],[(-9,-4),(-5,-2),(-2,-3)],[(5,-4),(9,-2)]))
        if s.rgb[y,x].min()<130: continue
        n=np.abs(M-s.rgb[y,x]).sum(1).argmin()
        if d<.55: s.rgb[y,x]=.55*M[max(1,n-2)]+.45*M[max(1,n-1)]
        elif e<.5: s.rgb[y,x]=.35*M[max(1,n-2)]+.65*M[max(1,n-1)]
    for x0,y0,rows in ((-15,-24,["34.45..","3445.34",".3434.3","34..34.",".3.3..."]),(-16,-19,["343.","4534",".343","34.."]),(-16,-14,["34","43","34",".3","34","43"]),(8,-26,["45.34","3434.",".3..3"])): put(s,rows,x0,y0,P,only=(0,1,4,7))
    return s
def palm(turn, small):
    """Of bamboo, each cane with its joints, tied with cord; a shell to shut it."""
    s=C.chest(BAMBOO,C.CORD,C.SHELL,held="cord",shut="shell",turn=turn,small=small); B=np.asarray(BAMBOO,float); wood=s.on&(s.kind==0)
    for y,x in zip(*np.nonzero(wood)):                                     # canes with their joints
        j=(x-s.ox+((y-s.oy)//3)*5)%11; c=s.rgb[y,x]; n=np.abs(B-c).sum(1).argmin()
        if j==0: s.rgb[y,x]=B[max(0,n-1)]
        elif j==1: s.rgb[y,x]=B[min(6,n+1)]
    return s
FLOWER=["..r.r..",".rrrrr.","..ryr..",".rrrrr.","..r.r..","...g...",".g.g.g.","..ggg.."]
def quiet(turn, small):
    """Painted blue, with flowers on it: somebody has taken trouble."""
    s=C.chest(PAINT,C.OAK,C.BRASS,held="nails",rim=C.OAK,turn=turn,small=small); pal=dict(r=(226,92,74),y=(252,214,110),g=(214,232,170),w=(246,240,226))
    def putf(rows,x0,y0):
        for i,r in enumerate(rows):
            for j,c in enumerate(r):
                if c in pal and s.on[y0+i,x0+j] and s.kind[y0+i,x0+j]==0: s.rgb[y0+i,x0+j]=pal[c]
    if small:
        putf([".r.","ryr",".r."],s.ox-2,s.oy-12); return s
    if turn==0:
        putf(FLOWER,s.ox-3,s.oy-25); putf([".w.w.","w.r.w",".w.w."],s.ox-9,s.oy-23); putf([".w.w.","w.r.w",".w.w."],s.ox+5,s.oy-23)
    putf(["r...r","gr.rg",".ggg."],s.ox-9,s.oy-6); putf(["r...r","gr.rg",".ggg."],s.ox+4,s.oy-6); return s


MADE = dict(snow=snow, marsh=marsh, glow=glow, fire=fire, ruin=ruin, palm=palm, quiet=quiet)
# What each is of and bound with, for its window (export_home.py).
LOOKS = {"frosted": ("snow", C.PINE, C.STEEL), "reed": ("marsh", REED, C.CORD), "mushroom": ("glow", SHROOM, C.VERDIGRIS), "cinder": ("fire", BASALT, C.COPPER), "marble": ("ruin", MARBLE, GOLDEN), "bamboo": ("palm", BAMBOO, C.CORD), "painted": ("quiet", PAINT, C.OAK)}


def chest(kind, turn=0.0, small=False, home=False):
    """`home`: once somebody has opened it, it keeps to its two tiles, since others may stand beside it: what lies about its foot is cut there."""
    s = MADE[LOOKS[kind][0]](turn, small)
    if home: s.on[:, : s.ox - 16] = False; s.on[:, s.ox + 16 :] = False
    s.lit = np.zeros(s.on.shape, bool)
    for name, tones_ in (("glow", CAPS), ("fire", EMBER)):                                                              # what of them gives light: the gills and the caps at its foot; the cracks
        if LOOKS[kind][0] == name and not small: m = s.on & (np.abs(s.rgb.astype(float) - np.asarray(tones_, float)[3 if name == "glow" else 1:, None, None]).sum(-1).min(0) < 3); m[: s.oy - 9 if name == "glow" else 0] = False; s.lit = m
    return s


if __name__ == "__main__":
    from PIL import Image
    Z = 5; CW, CH = 50, 50; L = list(LOOKS); o = np.zeros((CH * len(L), CW * 6, 3), np.uint8) + np.array([86, 76, 70], np.uint8)
    for r, k in enumerate(L):
        for c, (q, sm) in enumerate(((0.0, False), *((t, False) for t in C.TURNS), (0.0, True))):
            s = chest(k, q, sm)
            for y, x in zip(*np.nonzero(s.on)):
                u, v = r * CH + CH - 7 + y - s.oy, c * CW + CW // 2 + x - s.ox
                if 0 <= u < o.shape[0] and 0 <= v < o.shape[1]: o[u, v] = np.clip(s.rgb[y, x], 0, 255)
    Image.fromarray(o).resize((o.shape[1] * Z, o.shape[0] * Z), 0).save(sys.argv[1]); print(o.shape)
