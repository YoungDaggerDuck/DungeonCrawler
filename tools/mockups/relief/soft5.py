import sys, copy; sys.path.insert(0,'RELIEF')
from soft2 import *
if __name__=="__main__":
    box=(3.4,1.4,13.4,5.9); S=5; C=[]; v=DT2[1]
    for n,m in (("now",dict(clods=0.0,tall=1.8)),("1",dict(clods=0.0,tall=1.8,jag=1.7,stray=0.33,cracks=0.85,brim=0.9,stones=0.16)),("2",dict(clods=0.0,tall=2.2,jag=1.5,stray=0.30,cracks=0.9,brim=1.1,stones=0.2,pitch=12.5,side0=3.4,side1=5.2,out0=2.4,out1=3.4,ledge=1.5)),("3",dict(clods=0.0,tall=2.2,jag=2.1,stray=0.34,cracks=1.0,brim=1.2,stones=0.2,pitch=11.5,side0=2.6,side1=4.2,ledge=1.4,hangs=0.3))):
        C.append(label(show(2,"earth",m,v["gap"],box,S,False,**v["kw"]),n,32))
    h,w=C[0].shape[:2]; Image.fromarray(np.concatenate([np.concatenate([c,np.full((8,w,3),12,np.uint8)]) for c in C])[:-8]).save('soft5.png')
