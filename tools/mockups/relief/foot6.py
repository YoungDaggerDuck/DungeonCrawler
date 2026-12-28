import sys, copy; sys.path.insert(0,'RELIEF')
from foot5 import *
G1=dict(step=0.12,foot=[0.78,0.86,0.94,1.0],ground=[0.40,0.62,0.80,0.92],front=0.95,contrast=1.35)
G2=dict(step=0.13,foot=[0.76,0.86,0.94,1.0],ground=[0.44,0.64,0.80,0.92],front=0.92,contrast=1.3)
EM=hexc('#5d4a40 #67534a #735f54')
BASE[2]['inn']=EM
D2=dict(D,stones=0.12,clods=0.5,rubble=0.28,big=1.4,cracks=0.55,jag=1.0,pitch=14.5)
if __name__=="__main__":
    box=(1.0,1.2,19.6,14.6)
    mass(1,MA,**P); a=frame_(1,"stone",box,S=3,**G1); mass(2,D2); b=frame_(2,"earth",box,S=3,**G2)
    Image.fromarray(np.concatenate([a,np.full((10,a.shape[1],3),12,np.uint8),b])).save('foot6.png'); print(a.shape)
