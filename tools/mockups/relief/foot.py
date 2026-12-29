import sys, copy; sys.path.insert(0,'RELIEF')
from opts import *
STONE=dict(pitch=13.5,stray=0.24,lean=0.10,jag=0.8,cleft=1.5,shut=0.18,side0=2.4,side1=3.8,turn=0.9,cracks=0.45,ledge=1.4,chips=0.55,tall=2.4,foot=2.0,boulders=0.34,big0=2.6,big1=4.2,crust=0,stones=0,bank=0,soft=0)
EARTH=dict(pitch=12.5,stray=0.24,lean=0.12,jag=1.2,cleft=0.8,shut=1.0,side0=2.8,side1=4.6,turn=0.7,cracks=0.45,ledge=1.3,chips=0.35,tall=1.6,foot=1.6,boulders=0.0,big0=2.4,big1=3.4,crust=0.62,stones=0.30,bank=0.5,soft=0)
FOOT=dict(foot=[0.50,0.62,0.78,0.90],ground=[0.46,0.60,0.76,0.90])
def frame_(k,fl,box,S=5,step=0.12,mix=True,**kw):
    r=[v.replace('R','E') if k==2 else v for v in ROOM]; o=np.zeros((len(r),len(r[0])),np.uint8)
    for (x,y) in ORE: o[y,x]=1
    kinds=np.array([[0 if c=='F' else k for c in v] for v in r],np.uint8)
    if k==2 and mix: kinds[(o>0)&(kinds>0)]=1
    s=Stage(kinds=kinds,room=r,floor=fl,ore=o if mix else None,R=8,F=20); th=[at("torch-0",4,5,noshadow=1,light=0.3,own=0.7),at("torch-0",13,5,noshadow=1,light=0.3,own=0.7),at("torch-0",12,11,noshadow=1,light=0.3,own=0.7)]
    im=s.frame([TORCH(4,5),TORCH(13,5),TORCH(12,11)],th,k=dict(dict(step=step),**kw),flames=[(x*T+8,y*T-1,30,(64,34,12),1.0) for (x,y) in ((4,5),(13,5),(12,11))]); return big(crop(im,box,s.M),S)
def block(k,d,gap=None,**q):
    ROCK[k]=copy.deepcopy(BASE[k]); ROCK[k]["front"]=(8,0,0,0,0,0,0); ROCK[k]["block"]=dict(d,**q)
    if gap is not None: ROCK[k]["gap"]=np.array(gap,F32)
if __name__=="__main__":
    box=(3.4,1.4,13.4,5.9); C=[]
    setup(1,"A"); C.append(label(frame_(1,"stone",box,step=0.085),"A as you saw",30))
    block(1,STONE); C.append(label(frame_(1,"stone",box,**FOOT,front=0.80),"new",30))
    block(2,EARTH); C.append(label(frame_(2,"earth",box,mix=False,**FOOT,front=0.80),"dirt new",30))
    h,w=C[0].shape[:2]; Image.fromarray(np.concatenate([np.concatenate([c,np.full((8,w,3),12,np.uint8)]) for c in C])).save('foot1.png'); print(C[0].shape)
