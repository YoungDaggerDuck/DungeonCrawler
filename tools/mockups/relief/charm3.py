import sys, copy; sys.path.insert(0,'RELIEF')
from charm2 import *
L0=dict(up=0.55,down=0.75,side=0.40,tall=2.0,lip=0.9,wide=15,high=15,bevel=0,joint=0.95,stray=0.33,pebbles=0,clods=0,face=0.9)
def lumps(k,gap=None,dark=1.0,**q):
    ROCK[k]=copy.deepcopy(BASE[k]); ROCK[k]["front"]=(7,0,0,0,0,0,0); ROCK[k]["lumps"]=dict(L0,**q); ROCK[k].pop("moss",None); ROCK[k]["alb"]=ROCK[k]["alb"]*dark
    if gap is not None: ROCK[k]["gap"]=np.array(gap,F32)
if __name__=="__main__":
    box=(3.4,1.4,15.2,6.0); C=[]
    g=(0.42,0.42,0.48); lumps(1,g,bevel=1.6,joint=0.8,tall=2.6); C.append(label(caveq(1,"stone",box,0.12),"stone",30))
    lumps(1,g,bevel=2.0,joint=0.8,tall=2.8,wide=15,high=19,stray=0.28); C.append(label(caveq(1,"stone",box,0.12),"stone, taller stones",30))
    g=(0.66,0.60,0.56); lumps(2,g,bevel=1.6,joint=0.7,clods=0.6,pebbles=0.24,tall=1.4,wide=13,high=11); C.append(label(caveq(2,"earth",box,0.12),"dirt",30))
    for k,fl,n in ((3,"loam","mossy rock"),(4,"rim","rimstone"),(5,"ash","basalt")): lumps(k,(0.40,0.40,0.42),dark=0.86,bevel=0,joint=0.85); C.append(label(caveq(k,fl,box,0.12),n,30))
    h,w=C[0].shape[:2]; Image.fromarray(np.concatenate([np.concatenate([c,np.full((8,w,3),12,np.uint8)]) for c in C])).save('charm3.png'); print(C[0].shape)
