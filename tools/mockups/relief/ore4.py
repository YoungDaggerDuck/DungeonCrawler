import sys, copy; sys.path.insert(0,'RELIEF'); sys.path.insert(0,'RELIEF/torch')
from ore1 import *
import things, small as SM
def put_torch(name,k=0):
    for tag,s in zip(("","-glow"),SM.small(name,k) if name!="today" else SM.T.high(k)):
        a=SM.rgba(s).astype(F32); ys,xs=np.nonzero(a[...,3]); y0,y1,x0,x1=ys.min(),ys.max()+1,xs.min(),xs.max()+1; things.KEEP[f"t-{name}{tag}"]=(a[y0:y1,x0:x1],s.ox-x0,s.oy-y0)
for n in ("today","small","tiny"): put_torch(n,2)
def room(k,fl,box,S,torch,who=True,lodge=True,extra=()):
    kw=soft(k); Scene.lodge=lodge; r=[v.replace('R','E') if k==2 else v for v in ROOM]; o=np.zeros((len(r),len(r[0])),np.uint8)
    for (x,y) in ORE: o[y,x]=1
    kinds=np.array([[0 if c=='F' else k for c in v] for v in r],np.uint8)
    if k==2: kinds[(o>0)&(kinds>0)]=1
    s=Stage(kinds=kinds,room=r,floor=fl,ore=o,R=8,F=20); s.metal="copper2"; th=[at(f"t-{torch}",x,y,noshadow=1,light=0.3,own=0.7) for (x,y) in ((4,5),(13,5),(12,11))]
    if who: th.append(at("bearer-South-0",7,5))
    th+=list(extra); up={"today":-1,"small":6,"tiny":8}[torch]; gl={"today":30,"small":24,"tiny":20}[torch]
    im=s.frame([TORCH(4,5),TORCH(13,5),TORCH(12,11)],th,k=kw,flames=[(x*T+8,y*T+up,gl,(64,34,12),1.0) for (x,y) in ((4,5),(13,5),(12,11))]); return big(crop(im,box,s.M),S)
if __name__=="__main__":
    box=(3.4,1.4,13.4,6.4); C=[label(room(1,"stone",box,5,t),n,30) for t,n in (("today","Torch as it is"),("small","A  half as tall"),("tiny","B  tiny"))]
    h,w=C[0].shape[:2]; Image.fromarray(np.concatenate([np.concatenate([c,np.full((8,w,3),12,np.uint8)]) for c in C])[:-8]).save('ore4.png'); print(C[0].shape)
