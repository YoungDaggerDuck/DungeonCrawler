import sys, copy; sys.path.insert(0,'RELIEF')
from foot6 import *
def show(k,fl,m,gap,box,S,mix,**kw):
    mass(k,MA if k==1 else D2,**m); ROCK[k]["gap"]=np.array(gap,F32); return frame_(k,fl,box,S=S,mix=mix,**kw)
# as seen, a tad softer, softer still
ST=[dict(gap=(0.24,0.24,0.31),kw=dict(G1,wear=.45)),
    dict(gap=(0.44,0.43,0.50),kw=dict(step=0.10,foot=[0.80,0.88,0.95,1.0],ground=[0.48,0.67,0.82,0.93],front=0.84,contrast=1.12,wear=.35,ao=0.55,A=0.40,B=0.96)),
    dict(gap=(0.54,0.53,0.59),kw=dict(step=0.09,foot=[0.82,0.90,0.96,1.0],ground=[0.54,0.70,0.84,0.94],front=0.80,contrast=1.0,wear=.25,ao=0.42,A=0.50,B=0.84))]
DT=[dict(gap=(0.26,0.20,0.17),kw=dict(G2,step=0.14,wear=.45)),
    dict(gap=(0.50,0.44,0.40),kw=dict(step=0.10,foot=[0.80,0.88,0.95,1.0],ground=[0.52,0.68,0.83,0.93],front=0.82,contrast=1.10,wear=.35,ao=0.55,A=0.40,B=0.94)),
    dict(gap=(0.60,0.55,0.50),kw=dict(step=0.09,foot=[0.82,0.90,0.96,1.0],ground=[0.56,0.71,0.85,0.94],front=0.78,contrast=1.0,wear=.25,ao=0.42,A=0.50,B=0.82))]
if __name__=="__main__":
    box=(3.4,1.4,13.4,5.9); S=5; NM=["2 as you saw it","a tad softer","softer still"]
    for k,fl,q,f in ((1,"stone",ST,"soft1.png"),(2,"earth",DT,"soft2.png")):
        C=[]
        for i,v in enumerate(q):
            m=dict(P) if k==1 else (dict() if i==0 else dict(clods=0.0,tall=1.8)); C.append(label(show(k,fl,m,v["gap"],box,S,k==1,**v["kw"]),NM[i],32))
        h,w=C[0].shape[:2]; Image.fromarray(np.concatenate([np.concatenate([c,np.full((8,w,3),12,np.uint8)]) for c in C])[:-8]).save(f)
