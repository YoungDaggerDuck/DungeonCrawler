import sys, copy; sys.path.insert(0,'RELIEF')
from soft5 import *
DIRT=dict(clods=0.0,tall=1.8,jag=1.7,stray=0.33,cracks=0.85,brim=0.9,stones=0.16)
SQ=dict(gap=(0.50,0.49,0.56),kw=dict(step=0.105,foot=FS,ground=[0.49,0.68,0.83,0.93],front=0.94,contrast=1.15,lift=0.38,wear=.30,ao=0.56))
DQ=dict(gap=(0.56,0.50,0.46),kw=dict(step=0.105,foot=FS,ground=[0.52,0.69,0.84,0.93],front=0.93,contrast=1.15,lift=0.38,wear=.30,ao=0.56))
if __name__=="__main__":
    box=(3.4,1.4,13.4,5.9); S=5; C=[]
    C.append(label(show(1,"stone",dict(P),ST[0]["gap"],box,S,True,**ST[0]["kw"]),"Stone 2 as you saw it",32)); C.append(label(show(1,"stone",dict(P),SQ["gap"],box,S,True,**SQ["kw"]),"Stone, softer",32))
    C.append(label(show(2,"earth",dict(),DT[0]["gap"],box,S,False,**DT[0]["kw"]),"Dirt 2 as you saw it",32)); C.append(label(show(2,"earth",DIRT,DQ["gap"],box,S,False,**DQ["kw"]),"Dirt, softer, no clods on top",32))
    h,w=C[0].shape[:2]; Image.fromarray(np.concatenate([np.concatenate([c,np.full((8,w,3),12,np.uint8)]) for c in C])[:-8]).save('soft6.png')
    box=(1.0,1.2,19.6,14.6); a=show(1,"stone",dict(P),SQ["gap"],box,4,True,**SQ["kw"]); mass(1,MA,**P); ROCK[1]["gap"]=np.array(SQ["gap"],F32); b=show(2,"earth",DIRT,DQ["gap"],box,4,True,**DQ["kw"]); Image.fromarray(np.concatenate([a,np.full((12,a.shape[1],3),12,np.uint8),b])).save('soft7.png')
