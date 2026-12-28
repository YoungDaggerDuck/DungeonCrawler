import sys; sys.path.insert(0,'/tmp/probe/relief')
from ore1 import *
import day as DY
import foot4
from day import dayroom
PS=foot4.P
if __name__=="__main__":
    kw=soft(1); soft(2); mass(1,MA,**PS); ROCK[1]["gap"]=np.array(SQ["gap"],F32); mass(2,D2,**DIRT); ROCK[2]["gap"]=np.array(DQ["gap"],F32); Scene.lodge=True; Scene.metal="copper2"
    kw=dict(kw); kw["ground"]=[0.56,0.74,0.87,0.95]
    S=4; t=np.asarray(Image.open('/tmp/probe/relief/day/today.png').convert('RGB')); a=label(big(t[int(0.9*16):int(10.6*16),16:18*16],S),"Today",36); b=label(dayroom((-0.55,0.22),k=kw,S=S),"New",36); h=min(a.shape[0],b.shape[0]); w=min(a.shape[1],b.shape[1])
    Image.fromarray(np.concatenate([a[:h,:w],np.full((10,w,3),12,np.uint8),b[:h,:w]])).save('/tmp/probe/relief/d2.png'); print(h,w)
