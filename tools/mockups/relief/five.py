import sys; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from t9 import *
from relief import *
def cave1(k,fl,box,S=4,R=8,F=20):
    r=[q.replace('R','E') if k==2 else q for q in ROOM]; o=np.zeros((len(r),len(r[0])),np.uint8)
    for (x,y) in ORE: o[y,x]=1
    kinds=np.array([[0 if c=='F' else k for c in q] for q in r],np.uint8)
    if k==2: kinds[(o>0)&(kinds>0)]=1
    s=Stage(kinds=kinds,room=r,floor=fl,ore=o,R=R,F=F); s.metal='tin' if k==4 else 'copper'; e="-earth" if k==2 else ""
    th=[at("torch-0",4,5,noshadow=1,light=0.3,own=0.7),at("torch-0",13,5,noshadow=1,light=0.3,own=0.7),at("torch-0",12,11,noshadow=1,light=0.3,own=0.7),at("lump-middle"+e+"-0",5,8),at("lump-middle"+e+"-1",16,11),at("lump-small"+e+"-0",4,10),at("lump-small"+e+"-1",16,8),at("furnace-lit-0",9,10),at("anvil-0",11,10)]; s.broken(th)
    im=s.frame([TORCH(4,5),TORCH(13,5),TORCH(12,11),(9*T+8,10*T+12,3.5,1.0,0.6,0.25,0.5)],th,flames=[(x*T+8,y*T-1,30,(64,34,12),1.0) for (x,y) in ((4,5),(13,5),(12,11))]); return big(crop(im,box,s.M),S)
if __name__=="__main__":
    box=(3.4,1.4,15.2,8.2); C=[]
    for k,fl,n in ((1,"stone","Stone"),(2,"earth","Dirt"),(3,"loam","Mossy rock"),(4,"rim","Rimstone"),(5,"ash","Basalt")): C.append(label(cave1(k,fl,box),n,30))
    Image.fromarray(np.concatenate([np.concatenate([c,np.full((8,c.shape[1],3),12,np.uint8)]) for c in C])).save('RELIEF/five.png'); print(C[0].shape)
