#!/usr/bin/env python3
"""
What iron, steel and gems are made with (milestone 27, decision 0203), a tile each, carved as the furnace and the anvil are (carve.py) and seen from high up:

    bellows   set beside a furnace, its spout toward it; it breathes while the furnace makes iron or steel
    bench     a jeweller's: stones on dark cloth, a glass on an arm over them

    python3 -W ignore tools/mockups/gemsmith.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import carve as K  # noqa: E402
import tavern_looks as L  # noqa: E402
from tavern_looks import R, TAU  # noqa: E402

D = 0.8
STUFF = {
    "hide": R("3a1c22", "5a2a2c", "7e4034", "a35c42", "c47d56", "dfa377", "f2cda2"), "board": R("3e2620", "5e3a26", "865630", "ad763e", "cd9850", "e6ba70", "f6dca2"), "dark": R("2a1b20", "3c2828", "56392e", "74503a", "946c4a", "b08a60", "ccac80"),
    "velvet": R("1c2038", "28305a", "36447c", "485c9c", "6078b8", "84a0d2", "b0c8ea"), "brass": R("4e3020", "7a4d24", "a8712a", "d09a36", "ecc050", "fbe08a", "fff6cc"), "copper": L.COPPER, "glass": R("4a7894", "6ea4bc", "9accda", "c4ecf0", "e6fcfa", "ffffff", "ffffff"),
    "ruby": R("5a1430", "9c2240", "d43c56", "f27080", "ffb0b0", "ffe6e0", "ffffff"), "emerald": R("104a34", "1c7e4c", "36b06a", "70dc94", "b4f6c0", "ecffee", "ffffff"), "topaz": R("7a4410", "b87418", "eaa42c", "fccc58", "ffe898", "fff8d8", "ffffff"),
}


def bellows(t=0.0, e=1):
    """A great leaf of wood with a line of brass nails, broad behind and narrow before, on a bag of hide in folds; it breathes once as `t` goes from 0 to 1. `e`: 1 its spout looks west, -1 east."""
    c=K.Carve(); y0=-6.4; a=np.radians(7+8*np.cos(TAU*t)); lift=lambda x: 2.6+(x+7.0)*np.tan(a)
    X=lambda x: e*x
    for x in (-3.4,4.8): c.group(k=0.3).block(X(x)-1.6,X(x)+1.6,y0-4.6,y0+5.6,-1,2.0,"dark",soft=0.4,tone=0.7)
    def leaf(z,r,thick,of,tone,tex=None,tilt=0.0,long=1.0):
        f=K.Frame((0,0,z),K.turn(0,0,-e*np.degrees(tilt))); c.group(f,k=0.5)
        c.disc((X(2.4),y0,0),r,thick,of,tone=tone,tex=tex,narrow=0.86)
        for k in range(5): q=k/4.0; c.disc((X(2.4-q*8.0*long),y0,0),r*(1-0.70*q),thick,of,tone=tone,tex=tex,narrow=0.86)
    planks=lambda p,n,along: np.where((n[:,2]>0.4)&(np.minimum(np.abs(p[:,1]-y0-1.5),np.abs(p[:,1]-y0+2.6))<0.5),-1.3,0.0)
    leaf(2.9,6.7,0.8,"board",-0.5)
    folds=4
    for i in range(folds):                                                                                         # each fold stands out and goes back in: the one that stands out takes the light
        q=(i+0.8)/(folds+0.3); leaf(3.3+(lift(0)-0.8)*q,(6.3,5.3)[i%2],0.62,"hide",(1.5,-1.4)[i%2],tilt=a*q)
    leaf(3.3+lift(0)+0.3,7.0,0.7,"board",0.35,planks,tilt=a)
    top=lambda x: 3.3+lift(0)+0.3+x*np.tan(a)+0.7
    for k in range(8):
        w=TAU*((k+0.5)/8.0)*0.62-TAU*0.31; x,y=2.4+5.7*np.cos(w),5.7*0.86*np.sin(w); c.group(k=0.1).egg((X(x),y0+y,top(x)),(0.66,0.66,0.5),"brass",tone=1.4)
    c.group(k=0.3).limb((X(6.2),y0,top(6.2)+0.6,0.95),(X(10.0),y0,top(10.0)+0.9,0.85),"dark",tone=1.0); c.group(k=0.2).limb((X(10.0),y0-2.5,top(10.0)+1.1,0.9),(X(10.0),y0+2.5,top(10.0)+1.1,0.9),"dark",tone=1.5)
    c.group(k=0.3).limb((X(-4.8),y0,4.2,2.0),(X(-9.2),y0,3.4,1.2),"copper",tone=0.3); c.group(k=0.2).limb((X(-8.8),y0,3.5,1.6),(X(-9.7),y0,3.3,1.6),"copper",tone=1.0)
    return K.seen(c,STUFF,28,16,4,22)


def bench():
    """One who sets stones works at it: a stout little table with a drawer, its top let in with dark cloth; on it three stones, and a glass on an arm over them."""
    c=K.Carve(); y0=-6.8
    planks=lambda p,n,along: np.where((n[:,2]>0.5)&(np.abs(np.mod(p[:,1]-y0+20,4.6)-2.3)<0.3),-0.8,0.0)
    c.group(k=0.3).block(-6.8,6.8,y0-5.0,y0+5.8,-1,5.0,"board",soft=0.5,tone=-1.2)
    for x in (-6.5,6.5): c.group(k=0.3).block(x-1.2,x+1.2,y0+4.0,y0+6.5,-1,5.4,"board",soft=0.4,tone=-0.2)
    c.group(k=0.2).block(-4.6,4.6,y0+5.2,y0+6.3,1.2,4.7,"board",soft=0.4,tone=0.1); c.group(k=0.2).egg((0,y0+6.8,3.0),(1.0,0.8,0.85),"brass",tone=1.2)
    c.group(k=0.3).block(-8.0,8.0,y0-6.6,y0+6.8,5.0,6.8,"board",soft=0.5,tone=0.35,tex=planks)
    c.group(k=0.2).block(-6.3,6.3,y0-4.6,y0+5.0,6.2,7.0,"velvet",soft=0.3,tone=-0.5)
    for (x,y,of,r) in ((-4.0,2.2,"ruby",1.75),(0.6,3.1,"emerald",1.6),(-3.2,-2.4,"topaz",1.5)): c.group(k=0.1).egg((x,y0+y,7.9),(r,r*0.88,r*0.8),of,tone=0.5)
    c.group(k=0.3).limb((6.9,y0-4.6,6.6,1.1),(6.9,y0-4.6,11.4,0.85),"brass",tone=-0.4).limb((6.9,y0-4.6,11.4,0.85),(4.9,y0-2.6,11.8,0.75),"brass",tone=0.2)
    c.group(k=0.2).ring((3.0,y0-1.0,11.4),2.5,0.62,"brass",tone=0.2,narrow=D); c.group(k=0.2).disc((3.0,y0-1.0,11.4),2.1,0.3,"glass",tone=-1.6,narrow=D,tex=lambda p,n,along: 2.4*((p[:,0]-3.0)+(p[:,1]-y0+1.0)<-1.2))
    return K.seen(c,STUFF,24,18,4,22)


if __name__ == "__main__":
    from PIL import Image
    things, W, H, S = [bellows(0.0), bellows(0.25), bellows(0.5), bellows(0.0, -1), bench()], 34, 40, 8; o = np.full((H, W * len(things), 3), (104, 98, 120), float)
    for i, s in enumerate(things): ys, xs = np.nonzero(s.on); o[ys - s.oy + H - 9, xs - s.ox + i * W + W // 2] = s.rgb[ys, xs]
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((o.shape[1] * S, o.shape[0] * S), 0).save(sys.argv[1])
