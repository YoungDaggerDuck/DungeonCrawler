import sys; sys.path.insert(0,'../../../../tools/mockups'); sys.dont_write_bytecode=True
import numpy as np
from PIL import Image
from kit import Sheet, hexc
import torches as T
INK=T.INK; HEAT=T.HEAT
SMALL=(".665.","6vwv3","5uvu3",".543.",".542.",".532.","h542g",".hgg.")
TINY=(".65.","5vw3","4uv2",".53.",".52.","h42g")
def blaze(k,tongues,W=9,H_=12,spark=True):
    g=np.zeros((H_,W),int); t=k/8.0*2*np.pi; mid=(W-1)/2
    for (off,high,broad,ph,lean,most) in tongues:
        h_=high+0.75*np.sin(t+ph)+0.30*np.sin(2*t+ph)
        for y in range(int(np.ceil(h_))+1):
            u=y/max(1.0,h_)
            if u>1: continue
            c=mid+off+lean*y*0.6+0.95*u**1.25*np.sin(t+ph-0.8*y); w=broad*((0.60+1.40*u) if u<0.28 else (1.0-((u-0.28)/0.72)**1.15))+0.28
            for x in range(W):
                d=abs(x-c)/max(0.3,w)
                if d<=1.0: m=1+(d<0.86-0.34*u)+(d<0.72-0.60*u)+(d<0.58-1.02*max(0.0,u-0.05))+(d<0.42-1.75*abs(u-0.16)); g[H_-1-y,x]=max(g[H_-1-y,x],min(m,most))
    if spark:
        y,x=int(tongues[-1][1])+1+(k*3)%3,int(round(mid+1.6*np.sin(t*2+1)))
        if k%4!=3 and 0<=H_-1-y and not g[max(0,H_-2-y):H_+1-y,max(0,x-1):x+2].any(): g[H_-1-y,x]=2 if k%2 else 3
    return g
SET=dict(small=(SMALL,(2,7),(2,1),(2,3),((-1.1,3.2,0.95,0.9,-0.2,3),(1.2,3.9,0.95,3.3,0.2,3),(0.05,6.6,1.95,0.0,0.0,5))),
         tiny=(TINY,(1,5),(1,1),(2,3),((-0.7,2.2,0.75,0.9,-0.2,3),(1.2,2.8,0.75,3.3,0.2,3),(0.35,4.7,1.55,0.0,0.0,5))))
def small(name,k):
    rows,(fx,fy),(bx,by),before,tongues=SET[name]; s,g=Sheet(17,24,8,18),Sheet(17,24,8,18); put=lambda sh,x,y,c: sh.put(x-fx,y-fy,c)
    for part in (0,1):
        for j,row in enumerate(rows):
            if part==1 and not before[0]<=j<=before[1]: continue
            for i,c in enumerate(row):
                if c=='.': continue
                put(s,i,j,INK[c])
                if c in 'uvwx': put(g,i,j,INK[c])
        if part==0:
            b=blaze(k,tongues); mid=(b.shape[1]-1)//2
            for j,i in zip(*np.nonzero(b)): x,y=i-mid+bx,j-b.shape[0]+1+by; put(s,x,y,HEAT[b[j,i]]); put(g,x,y,HEAT[b[j,i]])
    return s,g
def rgba(s):
    a=np.zeros(s.on.shape+(4,),np.uint8); a[...,:3]=np.clip(s.rgb,0,255); a[...,3]=s.on*255; return a
def save(name,k,to):
    for tag,s in zip(("","-glow"),small(name,k)):
        a=rgba(s); ys,xs=np.nonzero(a[...,3]); y0,y1,x0,x1=ys.min(),ys.max()+1,xs.min(),xs.max()+1; Image.fromarray(a[y0:y1,x0:x1]).save(f"{to}/torch-{name}{tag if tag else ''}.{s.ox-x0}.{s.oy-y0+1}.png")
if __name__=="__main__":
    z=16; W=Image.new("RGB",(9*17*z//2+17*z,3*26*z//1),(86,74,84)); out=[]
    big=[rgba(T.high(k)[0]) for k in (0,3)]; tiles=[]
    for k in (0,3): tiles.append(big[k//3])
    for n in ("small","tiny"):
        for k in (0,2,4,6): tiles.append(rgba(small(n,k)[0]))
    x=0; im=Image.new("RGB",(sum(t.shape[1] for t in tiles)*8,40*8),(86,74,84))
    for t in tiles: q=Image.fromarray(t).resize((t.shape[1]*8,t.shape[0]*8),0); im.paste(q,(x,(40-t.shape[0])*8),q); x+=t.shape[1]*8
    im.save("./small.png"); print(im.size)
