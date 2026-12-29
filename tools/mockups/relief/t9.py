import sys; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from things import *
def at(n,x,y,**k): return (n,x*T+8,(y+1)*T,k)
ORE={(5,3),(6,3),(7,3),(6,2),(7,2),(8,2),(7,1),(17,5),(18,5),(18,6),(18,7),(19,6),(19,7),(8,14),(9,14),(10,14),(9,15),(9,7),(10,7),(10,8),(14,10),(1,8),(1,9)}
def cave(k,fl,room=ROOM,box=(2.0,1.2,17.6,13.4),S=4,things=True,lamps=None,extra=()):
    r=[q.replace('R','E') if k==2 else q for q in room]; o=np.zeros((len(r),len(r[0])),np.uint8)
    for (x,y) in ORE: o[y,x]=1
    kinds=np.array([[0 if c=='F' else k for c in q] for q in r],np.uint8)
    if k==2: kinds[(o>0)&(kinds>0)]=1
    s=Stage(kinds=kinds,room=r,floor=fl,ore=o); e="-earth" if k==2 else ""
    th=[at("torch-0",4,5,noshadow=1,light=0.3,own=0.7),at("torch-0",13,5,noshadow=1,light=0.3,own=0.7),at("torch-0",12,11,noshadow=1,light=0.3,own=0.7),at("lump-middle"+e+"-0",5,8),at("lump-middle"+e+"-1",16,11),at("lump-small"+e+"-0",4,10),at("lump-small"+e+"-1",16,8),at("furnace-lit-0",9,10),at("anvil-0",11,10)] if things else []
    th+=list(extra); s.broken(th); im=s.frame(lamps or [TORCH(4,5),TORCH(13,5),TORCH(12,11),(9*T+8,10*T+12,3.5,1.0,0.6,0.25,0.5)],th,flames=[(x*T+8,y*T-1,30,(64,34,12),1.0) for (x,y) in ((4,5),(13,5),(12,11))]); return big(crop(im,box,s.M),S)
if __name__=="__main__":
    for k,fl in ((1,"stone"),(2,"earth")): Image.fromarray(cave(k,fl)).save(f'a9{fl[0]}.png')
