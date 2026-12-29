import sys, copy; sys.path.insert(0,'RELIEF')
from foot2 import *
P=dict(foot=2.4,cracks=0.5,ridge=0.16,rubble=0.34,big=1.35,jag=0.8,pitch=13.5,cleft=1.6,stray=0.27,hangs=0.1)
if __name__=="__main__":
    box=(3.4,1.4,13.4,5.9); C=[]; S=5
    setup(1,"A"); C.append(label(frame_(1,"stone",box,S=S,step=0.085),"A",40))
    G=[0.40,0.62,0.80,0.92]
    mass(1,MA,foot=2.4,big=1.2); C.append(label(frame_(1,"stone",box,S=S,step=0.10,foot=[0.78,0.86,0.94,1.0],ground=G,front=0.95,contrast=1.35,chips=0.35),"1",40))
    mass(1,MA,**P); C.append(label(frame_(1,"stone",box,S=S,step=0.12,foot=[0.78,0.86,0.94,1.0],ground=G,front=0.95,contrast=1.35,chips=0.35),"2",40))
    mass(1,MA,**dict(P,cracks=0.36,ridge=0.08,rubble=0.26,big=1.5,jag=0.6,pitch=15,stray=0.22,hangs=0.0)); C.append(label(frame_(1,"stone",box,S=S,step=0.15,foot=[0.78,0.86,0.94,1.0],ground=G,front=0.95,contrast=1.35,chips=0.25),"3",40))
    h,w=C[0].shape[:2]; Image.fromarray(np.concatenate([np.concatenate([c,np.full((8,w,3),12,np.uint8)]) for c in C])).save('foot4.png'); print(C[0].shape)
