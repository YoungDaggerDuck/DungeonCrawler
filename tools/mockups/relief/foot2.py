import sys, copy; sys.path.insert(0,'RELIEF')
from foot import *
MA=BASE[1]["mass"]
def mass(k,d,gap=None,**q):
    ROCK[k]=copy.deepcopy(BASE[k]); ROCK[k]["mass"]=dict(d,**q)
    if gap is not None: ROCK[k]["gap"]=np.array(gap,F32)
FT=dict(foot=[0.62,0.74,0.86,0.94],ground=[0.46,0.60,0.76,0.90])
if __name__=="__main__":
    box=(3.4,1.4,13.4,5.9); C=[]
    mass(1,MA,foot=2.4); C.append(label(frame_(1,"stone",box,step=0.085,**FT,front=0.84),"1",40))
    mass(1,MA,foot=2.4,cracks=0.5,ridge=0.14,rubble=0.34,big=1.25,jag=0.8,pitch=13.5,cleft=1.5,stray=0.27,hangs=0.1); C.append(label(frame_(1,"stone",box,step=0.12,**FT,front=0.84),"2",40))
    mass(1,MA,foot=2.4,cracks=0.36,ridge=0.05,rubble=0.24,big=1.4,jag=0.6,pitch=15,cleft=1.4,stray=0.24,hangs=0.0,closed=0.18); C.append(label(frame_(1,"stone",box,step=0.16,**FT,front=0.84),"3",40))
    h,w=C[0].shape[:2]; Image.fromarray(np.concatenate([np.concatenate([c,np.full((8,w,3),12,np.uint8)]) for c in C])).save('foot2.png'); print(C[0].shape)
