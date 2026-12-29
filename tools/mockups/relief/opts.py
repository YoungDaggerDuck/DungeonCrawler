import sys, copy; sys.path.insert(0,'RELIEF')
from charm3 import *
B1=dict(pitch=14.5,jag=0.6,out0=3.2,out1=4.4,side0=2.4,side1=3.2,cleft=1.2,closed=0.12,ridge=0.0,cracks=0.36,ledge=1.3,hangs=0.0,cap=1.8,stones=0,clods=0,rubble=0.16,tall=2.4,stray=0.20)
B2=dict(pitch=13.5,jag=1.3,out0=2.0,out1=3.0,side0=3.0,side1=4.6,cleft=0.8,closed=1.0,ridge=0.0,cracks=0.75,ledge=1.3,hangs=0.15,cap=1.4,stones=0.22,clods=0.60,rubble=0.35,tall=1.4,stray=0.25)
def setup(k,o):
    ROCK[k]=copy.deepcopy(BASE[k])
    if o=="B": ROCK[k]["mass"]=(B1 if k==1 else B2)
    if o=="C":
        if k==1: lumps(1,(0.42,0.42,0.48),bevel=1.6,joint=0.8,tall=2.6)
        else: lumps(2,(0.66,0.60,0.56),bevel=1.6,joint=0.7,clods=0.6,pebbles=0.24,tall=1.4,wide=13,high=11)
if __name__=="__main__":
    box=(3.4,1.4,13.4,5.5)
    for k,fl,f in ((1,"stone","o1.png"),(2,"earth","o2.png")):
        C=[]
        for o in "ABC": setup(k,o); C.append(label(caveq(k,fl,box,0.085 if o=="A" else 0.12,S=5),o,40))
        h,w=C[0].shape[:2]; Image.fromarray(np.concatenate([np.concatenate([c,np.full((10,w,3),12,np.uint8)]) for c in C])).save(f)
    print(C[0].shape)
