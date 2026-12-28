import sys, copy; sys.path.insert(0,'RELIEF')
from foot4 import *
D=dict(B2,foot=2.2,big=1.35)
if __name__=="__main__":
    box=(3.4,1.4,13.4,5.9); C=[]; S=5; G=[0.44,0.64,0.80,0.92]; Q=dict(step=0.12,foot=[0.76,0.86,0.94,1.0],ground=G,front=0.92,contrast=1.3)
    setup(2,"B"); C.append(label(frame_(2,"earth",box,S=S,step=0.12,mix=False),"B",40))
    mass(2,D); C.append(label(frame_(2,"earth",box,S=S,mix=False,**Q),"1",40))
    mass(2,D,stones=0.12,clods=0.5,rubble=0.28,big=1.5,cracks=0.55,jag=1.0,pitch=14.5); C.append(label(frame_(2,"earth",box,S=S,mix=False,**dict(Q,step=0.14)),"2",40))
    mass(2,D,stones=0.10,clods=0.34,rubble=0.22,big=1.6,cracks=0.38,jag=0.8,pitch=16,hangs=0); C.append(label(frame_(2,"earth",box,S=S,mix=False,**dict(Q,step=0.17)),"3",40))
    h,w=C[0].shape[:2]; Image.fromarray(np.concatenate([np.concatenate([c,np.full((8,w,3),12,np.uint8)]) for c in C])).save('foot5.png'); print(C[0].shape)
