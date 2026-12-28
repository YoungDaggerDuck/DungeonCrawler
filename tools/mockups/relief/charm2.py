import sys, copy; sys.path.insert(0,'RELIEF')
import five; from five import *
BASE=copy.deepcopy(ROCK)
def caveq(k,fl,box,step=0.085,S=4,**q):
    r=[v.replace('R','E') if k==2 else v for v in ROOM]; o=np.zeros((len(r),len(r[0])),np.uint8)
    for (x,y) in ORE: o[y,x]=1
    kinds=np.array([[0 if c=='F' else k for c in v] for v in r],np.uint8)
    if k==2: kinds[(o>0)&(kinds>0)]=1
    s=Stage(kinds=kinds,room=r,floor=fl,ore=o,R=8,F=20); s.metal='tin' if k==4 else 'copper'; th=[at("torch-0",4,5,noshadow=1,light=0.3,own=0.7),at("torch-0",13,5,noshadow=1,light=0.3,own=0.7),at("torch-0",12,11,noshadow=1,light=0.3,own=0.7)]
    im=s.frame([TORCH(4,5),TORCH(13,5),TORCH(12,11)],th,k=dict(step=step),flames=[(x*T+8,y*T-1,30,(64,34,12),1.0) for (x,y) in ((4,5),(13,5),(12,11))]); return big(crop(im,box,s.M),S)
CALM={1:dict(pitch=15.5,jag=0.7,out0=3.2,out1=4.6,side0=2.6,side1=3.6,cleft=1.3,closed=0.20,ridge=0.05,cracks=0.42,ledge=1.3,hangs=0.0,cap=2.0,stones=0,clods=0,rubble=0.22,tall=2.2),
      2:dict(pitch=13.0,jag=1.0,out0=2.4,out1=3.6,side0=3.0,side1=4.4,cleft=0.8,closed=1.0,ridge=0.08,cracks=0.50,ledge=1.2,hangs=0.0,cap=1.4,stones=0.22,clods=0.62,rubble=0.35,tall=1.6)}
if __name__=="__main__":
    box=(3.4,1.4,15.2,6.0); C=[]
    for k,fl in ((1,"stone"),(2,"earth")):
        for n,m,st in (("A",None,0.085),("B",CALM[k],0.085),("C",CALM[k],0.17)):
            ROCK[k]=copy.deepcopy(BASE[k])
            if m: ROCK[k]["mass"]=m
            C.append(label(caveq(k,fl,box,st),n,34))
    L_=dict(up=0.55,down=0.75,side=0.45,tall=1.8,lip=0.9)
    for k,fl in ((3,"loam"),(4,"rim"),(5,"ash")): ROCK[k]=copy.deepcopy(BASE[k]); ROCK[k]["front"]=(7,0,0,0,0,0,0); ROCK[k]["lumps"]=L_; ROCK[k].pop("moss",None); C.append(caveq(k,fl,box,0.12))
    h,w=C[0].shape[:2]; H_=[np.concatenate([c,np.full((8,w,3),12,np.uint8)]) for c in C]; Image.fromarray(np.concatenate(H_[:6])).save('charm2a.png'); Image.fromarray(np.concatenate(H_[6:])).save('charm2b.png'); print(C[0].shape)
