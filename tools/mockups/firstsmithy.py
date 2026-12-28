#!/usr/bin/env python3
"""
The first smithy (milestone 26): the furnace and the anvil the owner chose on 28 December 2026 ("Furnace 3", "Anvil work with 4 but better", and at 17:39 "both furnace and anvil need to fit within one tile, so redo furnace"), each on one tile, carved as the tavern's hearth is (carve.py). And both at work in a cave with ore in
its walls and on its floor.

    python3 -W ignore tools/mockups/firstsmithy.py out.png|folder [frame]        a picture, or 240 frames of them at work
    python3 -W ignore tools/mockups/firstsmithy.py out.png tiles                 each on its tile
"""

import os
import sys

_B = sys.argv[1:]; sys.argv = [sys.argv[0], "none"]; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import carve as K  # noqa: E402
import orelumps as U  # noqa: E402
import ores as O  # noqa: E402
import picks as P_  # noqa: E402
import smithy as S  # noqa: E402
import tavern_looks as L  # noqa: E402
from block import field  # noqa: E402
from oreblocks import F, Ore, twinkle  # noqa: E402
from tavern_looks import R, TAU  # noqa: E402

# The stump is in the browns of the owner's own stumps (ObjectArt.Foliage.g.cs).
BARK=R("35221f","432a25","553629","6d4833","875d41","a57a58","c49c76")
CUT=R("553a2c","75543d","957150","b28d68","c8a680","dbc09c","ecd8b8")
BRONZE=R("23171f","4a2d20","7c5026","b07c36","dcab52","f6d584","fff5c8")
STEEL=R("12121b","20212d","343745","4e5365","72798c","a2a9ba","dde2ea")
DARK=R("17141c","231f29","322d39","464050","5f586a","7e778a","a49db0")
STUFF = {**S.STUFF, "bark": BARK, "cut": CUT, "bronze": (BRONZE, S.BRONZE_HOT), "steel": STEEL, "iron": DARK}
D = 0.82


PALE=1.25
def stump(c,y0,r,h):
    turn=lambda p: np.arctan2(p[:,1]-y0,p[:,0])*2.3+20.4
    bark=lambda p,n,along: 0.9*(np.mod(np.floor(turn(p))*0.618,1.0)-0.5)-0.8*(np.mod(turn(p),1.0)<0.2)
    c.group(k=1.0).turned((0,y0,0),((-1,r+0.9),(0.4,r+0.7),(1.3,r+0.2),(h,r)),"bark",deep=D,tone=0.9,tex=bark)
    q=lambda p: np.hypot(p[:,0]-0.6,(p[:,1]-y0)/D)
    c.group(k=0.2).disc((0,y0,h),r-0.05,0.4,"cut",narrow=D,tone=PALE,tex=lambda p,n,along: np.where(np.hypot(p[:,0],(p[:,1]-y0)/D)>r-0.8,0.5,np.where(np.abs(q(p)-4.6)<0.40,-0.8,0.0)))


def anvil(hot=None,t=0.0,hammer=0,metal="bronze",h=2.8,kind=1):
    """One tile broad: a cut stump, on it the anvil: spread feet, a narrow neck, a flat face whose edges catch the light, a round horn a little lower than the face, a square heel."""
    c=K.Carve(); y0=-6.4; m=metal; stump(c,y0,6.4,h); ya=y0-0.7; z=h+0.2; top=z+8.2
    # feet and neck
    side=lambda p,n,along: np.where(p[:,0]<-0.2,1.5,np.where(p[:,0]>0.9,-0.2,0.6))-0.6*(p[:,2]>z+4.6)
    c.group(k=0.25).block(-3.5,4.0,ya-0.6,ya+2.3,z,z+1.5,m,soft=0.3,tone=lambda p,n,along: np.where(n[:,2]>0.5,2.9,0.5)-0.8*(p[:,0]>2.4))
    c.group(k=0.3).block(-1.5,2.0,ya-1.0,ya+0.7,z+1.2,z+5.6,m,soft=0.5,tone=side).block(-2.4,2.9,ya-0.7,ya+1.0,z+1.2,z+2.1,m,soft=0.5,tone=lambda p,n,along: 1.6-1.2*(p[:,0]>1.4))
    # the head
    x0,x1,half=((-2.9,5.2,2.5),(-2.4,5.6,2.9))[kind-1]
    flat=lambda p,n,along: np.where(n[:,2]>0.7,-0.45,0.25); shine=lambda p,n,along: np.where(n[:,2]>0.55,1.5*(p[:,1]>ya+half-1.35)+0.7*(p[:,0]<x0+1.1)+0.35*(((p[:,0]-x0)*0.8+(p[:,1]-ya)*1.1)<2.2),0.7*(p[:,2]>z+6.7)-0.5*(p[:,2]<z+6.0)-0.4*(p[:,0]>x1-1.0))
    c.group(k=0.25).block(x0,x1,ya-half,ya+half,z+5.2,z+8.2,m,soft=0.25,tone=flat,tex=shine)
    c.group(k=0.45).bent((x0+0.2,ya+0.2,z+6.2,2.0),(-5.6,ya+0.2,z+6.7,1.5),(-8.5,ya+0.1,z+7.8,0.4),m,tone=0.35)
    c.group(k=0.25).block(x1-0.4,7.3,ya-1.6,ya+1.7,z+6.2,z+7.9,m,soft=0.25,tone=lambda p,n,along: np.where(n[:,2]>0.7,-0.6,-0.1),tex=lambda p,n,along: 0.9*(n[:,2]>0.55)*(p[:,1]>ya+0.5))
    cx=(x0+x1)/2-0.2
    if hot is not None: c.group(k=0.3).block(cx-2.5,cx+2.3,ya-1.0,ya+0.7,top+0.1,top+1.3,"molten",soft=0.3,tone=0.6+0.4*np.sin(TAU*t)); c.fire((cx,ya+1,top+2.6),8)
    if hammer: c.group(k=0.3).limb((cx+3.4,ya+1.8,top+0.8,0.6),(cx-1.0,ya-0.2,top+1.2,0.55),"oak",tone=0.8); c.group(k=0.3).block(cx-2.9,cx-0.7,ya-1.9,ya+1.6,top+0.2,top+2.3,"iron",soft=0.4,tone=0.9)
    return K.seen(c,STUFF,24,16,4,22,warm=2.2 if hot is not None else 0.0)


def melt(x,y,t,r):
    d=np.hypot(x,y); a=field(x*0.8+50,y*0.8+50,5.2,77); b=field(x*0.8+90,y*0.8+20,4.2,12)
    n=0.44+0.22*np.cos(TAU*(t-d/13.0)+9.0*(a-0.5))+0.70*(b-0.5)
    return -1.35-1.3*(n>0.58)-0.9*(n>0.74)+0.8*(d<r*0.32)*(n<0.62)-1.4*np.clip((d-r*0.72)/(r*0.28),0,1)


S._skin = melt


def furnace(t=0.0,lit=True,v=0):
    """Furnace 3 on one tile: stones close round a fire, on them a bowl of clay as broad as the tile, the metal in it molten; over its lip a thread of it falls into the one mould before it."""
    c=K.Carve(); r=np.random.default_rng(6+v); y0=-10.0
    c.group(k=0.3).turned((0,y0,0),((-1,5.0),(4.4,4.8)),"soot",deep=D)
    for k,(off,of,big) in enumerate(((46,"warm",1.0),(-46,"stone",1.0),(92,"blue",0.95),(-92,"warm",0.95),(138,"stone",1.0),(-138,"blue",1.0),(180,"slab",1.0))):
        a=np.radians(90+off); c.group(k=0.4).egg((5.7*np.cos(a),y0+6.4*D*np.sin(a),2.1),(2.7*big,2.3,3.5+0.5*r.random()),of,tone=0.55+r.uniform(-0.1,0.2),tex=L.rough(0.4,2.4,4+k))
    c.group(k=0.8).egg((0,-6.2,1.6),(3.4,2.4,3.0),"ember" if lit else "coal",tone=0.5 if lit else 0.0,tex=lambda p,n_,along: L.embers(p,t,0.6) if lit else 0*along)
    c.group(k=0.4).turned((0,y0,0),((4.2,3.6),(5.6,5.8),(7.4,6.9),(8.6,7.2),(9.1,6.9)),"clay",deep=D,tone=0.15).turned((0,y0,0),((5.6,4.4),(7.4,5.7),(13,6.1)),"soot",deep=D,op=K.CUT); c.limb((0,y0+4.0,9.0,1.25),(0,y0+9,8.0,1.25),"soot",op=K.CUT,k=0.2)
    if lit: c.group().disc((0,y0,7.9),6.05,0.4,"molten",tex=lambda p,n_,along: S._skin(p[:,0],(p[:,1]-y0)/D,t,6.3),narrow=D)
    else:                                                       # (cold it is empty: soot, and on its floor what stuck to it the last time)
        c.group().disc((0,y0,6.0),5.2,0.4,lambda p,n_,along: np.where(field(p[:,0]*1.1+40,(p[:,1]-y0)*1.4+40,3.2,23)+0.020*(p[:,1]-y0)>0.60,"copper","soot"),tone=lambda p,n_,along: 0.9-0.2*(p[:,1]<y0-1.5),narrow=D)
    c.group(k=0.5).limb((0,y0+4.6,7.3,1.5),(0,y0+6.9,6.7,1.35),"clay",tone=0.2)
    if lit: c.group(k=0.3).limb((0,y0+4.4,8.3,1.0),(0,y0+6.7,7.7,0.95),"molten",tone=-0.4).limb((0,y0+6.9,7.4,0.95),(0,-1.9,2.0,0.95),"molten",tone=lambda p,n_,along: -0.7+1.2*np.cos(TAU*(1.5*along-2*t)))
    c.group(k=0.3).block(-5.8,5.8,-3.9,0.6,-1,2.2,"slab",soft=0.6,tone=0.25); c.block(-4.5,4.5,-3.0,-0.5,1.0,6,"soot",op=K.CUT,k=0.12,soft=0.4)
    if lit: c.group(k=0.3).block(-4.3,4.3,-2.9,-0.6,0.5,1.9,"molten",soft=0.3,tone=-0.5,tex=lambda p,n_,along: 0.9*(field(p[:,0]+40,p[:,1]+40,2.0,27)-0.5))
    else: c.group(k=0.3).block(-4.3,4.3,-2.9,-0.6,0.3,0.9,"soot",soft=0.3,tone=0.9)
    if lit: c.fire((0,y0,11.6),12).fire((0,-3.4,3.4),7).fire((0,-1,4),5)
    return K.seen(c,STUFF,24,18,4,18,warm=1.9 if lit else 0.0)


HAMMER=(".....ll.........","....lwml........","...lwmmml.......","..lwmmmdd.......",".lwmmmdd........","lwmmmddr........","lmmmdd.or.......",".mmdd...or......","..dd.....or.....","..........or....","...........or...","............or..",".............or.","..............p.")
tool=P_.pick("iron",HAMMER)
def points(s,most=3):
    """Where a star may stand on a lump: the lightest place of each of its rounds."""
    on=(s.kind==1)&(s.tone>=5); ys,xs=np.nonzero(on); out=[]
    for k in np.argsort(-s.value[ys,xs]):
        if len(out)>=most: break
        if all(abs(ys[k]-b)+abs(xs[k]-a)>7 for (a,b) in out): out.append((xs[k],ys[k]))
    return [(a-s.ox,b-s.oy) for (a,b) in out]
def build(lumps=((5.4,8.9,1,0),(6.6,12.3,2,0),(15.7,11.9,1,3),(16.4,8.9,0,1),(4.6,10.9,0,2)),torch=((4.6,5.6),(13.5,5.3))):
    c=Ore("stone","copper","two"); n=len(c.items); U.standing(c,lumps); c.on_lumps=[]
    for it in c.items[n:]: c.on_lumps+=[(it[3]+a,it[4]+b,it[3],it[4]) for (a,b) in points(it[2],3)]
    c.light(FX*16,FY*16-8,5.6,(1.0,0.68,0.38),1.0,0.10)
    for k,(x,y) in enumerate(torch): c.light(x*16,y*16-13,7.0,(1.0,0.82,0.60),0.95); s,g=O.torches_.standing("high",3*k+2); c.put(s,x,y,glow=g)
    c.light(10*16,9*16,13.0,(0.74,0.74,0.90),0.44,see=False); c.still(); return c
FX,FY,AX,AY=9.5,11.0,11.5,11.0
def stars(c,v,t):
    twinkle(c,v,t); keep=c.stars,c.fade; c.stars=[(a,b) for (a,b,_,_) in c.on_lumps]; c.fade=np.ones_like(c.fade); twinkle(c,v,t+1.3,share=0.72); c.stars,c.fade=keep
def tiles(path):
    """Each on its tile, cold and at work, the explorer beside them for size."""
    from PIL import ImageDraw, ImageFont
    from wonderkit import sprite
    c=Ore("stone","copper","none"); Y=12
    for x in (5,7,9,11,13):
        a,b=Y*16-16,x*16; r=c.img[a:a+16,b:b+16]; r[:]=np.minimum(255,r*1.06); r[0]=r[0]*1.10+6; r[-1]=r[-1]*1.10+6; r[:,0]=r[:,0]*1.10+6; r[:,-1]=r[:,-1]*1.10+6
    for x,s in ((5.5,furnace(lit=False)),(7.5,furnace(0.3)),(9.5,anvil(hammer=0)),(11.5,anvil(hot=1,hammer=0)),(13.5,sprite("sprites/explorer-South-0.*.png"))): c.put(s,x,Y-0.06)
    im=c.lit(view=(0,0,336,272),torch=(),ambient=(0.62,0.62,0.68),lamps=((9.5*16,11.0*16,10.0,(1.0,0.92,0.80),0.60),(7.5*16,10.8*16,3.4,(1.0,0.66,0.36),0.45),(11.5*16,10.8*16,2.6,(1.0,0.74,0.44),0.30)))
    o=O.big(im[int(9.75*16):int(12.75*16),int(4.4*16):int(14.7*16)],8); d=ImageDraw.Draw(o); f=ImageFont.truetype(O.FONT,28)
    for n,x in (("cold",5.5),("at work",7.5),("anvil",9.5),("at work",11.5)): d.text(((x-4.4)*128,26),n,fill=(240,234,222),font=f,anchor="mm",stroke_width=4,stroke_fill=(16,14,22))
    o.save(path)


if __name__=="__main__":
    c=build(); N=24; loop=[furnace(k/N) for k in range(N)]; hot=[anvil(hot=1,t=k/8) for k in range(8)]; stroke=[0,1,2,4,4,4,3,2,1,0,0,0]
    rng=np.random.default_rng(3); SPARK=[[(rng.random()*TAU,24+36*rng.random(),rng.random()) for _ in range(11)] for _ in range(5)]
    # (every light comes round in 20 seconds, as all that moves does)
    beat=lambda f: [1+(0.10 if k==0 else 0.0)*(0.5*np.sin(TAU*f/20.0)+0.3*np.sin(TAU*f/12.0+1.3)+0.2*np.sin(TAU*f/7.5+0.4)) for k in range(len(c.lights))]
    def frame(f,view=(50,30,212,178)):
        s=loop[f%N]; a=hot[(f//2)%8]; me=P_.using("West",stroke[f%12],tool,False); things=[(FY*16,s,FX*16,FY*16,s.glow,True),(AY*16,a,AX*16,AY*16,None,True),((AY-0.02)*16,me,int(AX*16+16),int(AY*16-1),None,True)]; lamps=[(AX*16,AY*16-16,3.0,(1.0,0.72,0.40),0.40)]
        def air(v):
            stars(c,v,f/12.0)
            for q in range(3):
                u=(f/N+q/3+0.17*q)%1.0; x,y=int(FX*16+(q-1)*2.6+2*np.sin(TAU*u+2*q))-v.x0,int(FY*16-23-22*u)-v.y0
                if 0<=x<v.W and 0<=y<v.H and u<0.8: v.out[y,x]=np.array([255,190-90*u,90-50*u])*(1-0.5*u)
            n=(f//12)%5; w=(f%12-3)/12.0
            if 0<=w<0.42:
                for (an,sp,l) in SPARK[n]:
                    if w>0.18+0.24*l: continue
                    X,Y=int(AX*16+1+np.cos(an)*sp*w*1.2)-v.x0,int(AY*16-20-abs(np.sin(an))*sp*w*0.8+95*w*w)-v.y0
                    if 0<=X<v.W and 0<=Y<v.H: v.out[Y,X]=np.array([255,226-150*w,140-200*w]).clip(40,255)
        return c.picture(view[0],view[1],view[2],view[3],0.0,things,lamps,(0.34,0.34,0.42),day=0.0,bloom=0.40,air=air,levels=beat(f))
    if _B[1:] == ['tiles']: tiles(_B[0])
    elif _B[0].endswith('.png'): O.big(frame(int(_B[1]) if len(_B)>1 else 28),5).save(_B[0])
    else:
        os.makedirs(_B[0],exist_ok=True)
        for f in range(240): O.big(frame(f),5).save('%s/%03d.png'%(_B[0],f),compress_level=1)
