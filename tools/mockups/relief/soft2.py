import sys, copy; sys.path.insert(0,'RELIEF')
from soft import *
GS=[0.46,0.66,0.82,0.93]; FS=[0.82,0.90,0.96,1.0]
ST2=[ST[0],dict(gap=(0.46,0.45,0.52),kw=dict(step=0.11,foot=FS,ground=GS,front=0.95,contrast=1.2,lift=0.30,wear=.35,ao=0.62)),dict(gap=(0.56,0.55,0.61),kw=dict(step=0.10,foot=FS,ground=[0.52,0.69,0.84,0.94],front=0.93,contrast=1.1,lift=0.48,wear=.25,ao=0.50))]
GD=[0.50,0.68,0.83,0.93]
DT2=[DT[0],dict(gap=(0.52,0.46,0.42),kw=dict(step=0.11,foot=FS,ground=GD,front=0.94,contrast=1.2,lift=0.30,wear=.35,ao=0.62)),dict(gap=(0.62,0.57,0.52),kw=dict(step=0.10,foot=FS,ground=[0.55,0.71,0.85,0.94],front=0.92,contrast=1.1,lift=0.48,wear=.25,ao=0.50))]
if __name__=="__main__":
    box=(3.4,1.4,13.4,5.9); S=5; NM=["2 as you saw it","a tad softer","softer still"]
    for k,fl,q,f in ((1,"stone",ST2,"soft3.png"),(2,"earth",DT2,"soft4.png")):
        C=[]
        for i,v in enumerate(q):
            m=dict(P) if k==1 else (dict() if i==0 else dict(clods=0.0,tall=1.8)); C.append(label(show(k,fl,m,v["gap"],box,S,k==1,**v["kw"]),NM[i],32))
        h,w=C[0].shape[:2]; Image.fromarray(np.concatenate([np.concatenate([c,np.full((8,w,3),12,np.uint8)]) for c in C])[:-8]).save(f)
        lum=np.stack([c@np.array([.3,.59,.11]) for c in C]); print(f,[ (round(float(np.percentile(l[110:200,60:520],5))),round(float(np.percentile(l[110:200,60:520],25))),round(float(np.percentile(l[110:200,60:520],50))),round(float(np.percentile(l[110:200,60:520],75))),round(float(np.percentile(l[110:200,60:520],95)))) for l in lum],[round(float(l[260:340,200:500].mean())) for l in lum])
