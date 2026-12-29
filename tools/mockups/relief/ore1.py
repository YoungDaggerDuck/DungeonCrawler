import sys, copy; sys.path.insert(0,'RELIEF')
from soft6 import *
import relief
def soft(k):
    if k==1: mass(1,MA,**P); ROCK[1]["gap"]=np.array(SQ["gap"],F32); return SQ["kw"]
    mass(1,MA,**P); ROCK[1]["gap"]=np.array(SQ["gap"],F32); mass(2,D2,**DIRT); ROCK[2]["gap"]=np.array(DQ["gap"],F32); return DQ["kw"]
if __name__=="__main__":
    box=(3.4,1.6,10.6,4.9); S=7; C=[]
    for k,fl in ((1,"stone"),(2,"earth")):
        for lo in (False,True): kw=soft(k); Scene.lodge=lo; C.append(label(frame_(k,fl,box,S=S,**kw),"now" if not lo else "lodged",32))
    h,w=C[0].shape[:2]; Image.fromarray(np.concatenate([np.concatenate([c,np.full((8,w,3),12,np.uint8)]) for c in C])[:-8]).save('ore1.png'); print(C[0].shape)
