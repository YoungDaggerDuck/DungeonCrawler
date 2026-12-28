# New walls for the rocks that still had the old flat stones: each a spec, shown in the lab's room, by a torch. python3 -W ignore kinds.py <rock> [out]
import sys, copy; sys.path.insert(0,'/tmp/probe/relief'); sys.path.insert(0,'/tmp/probe/torch')
from soft6 import *
from whole import Stage, KEEP
import small as SM, foot as FT
L.slabs(1)
def torchpic(k=0,name='small'):
    s,g=SM.small(name,k); a=SM.rgba(s).astype(F32); b=SM.rgba(g).astype(F32); KEEP['st']=(a,s.ox,s.oy+0); KEEP['st-glow']=(b,s.ox,s.oy); KEEP['st-ground']=None; KEEP['st-cast']=None
torchpic()
K0=dict(SQ["kw"],slabs=1)
def room_(k,room=ROOM): return np.array([[0 if c=='F' else k for c in r] for r in room],np.uint8)
def pic_(spec,floor,box,S,lamps=((5.6,5.35),(12.2,4.3)),k=6,day=None,power=0.86,reach=7.5,amb=(0.085,0.085,0.125),room=ROOM,things=(),**kw):
    """one rock, by torches standing at places in tiles"""
    q=copy.deepcopy(ROCK[1]); q.update(front=(20,0,0,0,0,0,0)); q.pop('q',None); q.update(copy.deepcopy(spec))
    for n in ('alb','inn','cov','crust','lip','topalb','fill','rim','flat'):
        if n in q and isinstance(q[n],str): q[n]=hexc(q[n])
    if 'fams' in q: q['fams']=[hexc(v) for v in q['fams']]
    q['gap']=np.array(q['gap'],F32); ROCK[k]=q; s=Stage(kinds=room_(k,room),room=room,floor=floor,R=8,F=20,rim=5.7)
    th=[('st',x*T,y*T,dict(noshadow=1,light=0.2,own=0.86)) for (x,y) in lamps]+list(things); kk=dict(K0,**spec.get('kw',{}),**kw)
    if day is None: im=s.frame([(x*T,y*T-5,reach,1.0,0.84,0.63,power) for (x,y) in lamps],th,k=kk,ambient=amb,flames=[(x*T,y*T-8,15,(52,28,10),1.0) for (x,y) in lamps])
    else: im=s.frame([],list(things),k=dict(kk,**{}),ambient=day)
    del ROCK[k]; return big(crop(im,box,s.M),S)
def day_(spec,floor,box,S,k=6,room=ROOM,E=(0.985,0.975,0.945),V=(-0.55,0.22),reach=10,**kw):
    """the same under the open sky: light from the west and a little from before, rock throws a short shade to the east"""
    q=copy.deepcopy(ROCK[1]); q.update(front=(20,0,0,0,0,0,0)); q.pop('q',None); q.update(copy.deepcopy(spec))
    for n in ('alb','inn','cov','crust','lip','topalb','fill','rim','flat'):
        if n in q and isinstance(q[n],str): q[n]=hexc(q[n])
    if 'fams' in q: q['fams']=[hexc(v) for v in q['fams']]
    q['gap']=np.array(q['gap'],F32); ROCK[k]=q; s=Stage(kinds=room_(k,room),room=room,floor=floor,R=8,F=20,rim=5.7)
    im=s.lit([],(0.0,0.0,0.0),dict(dict(K0,bounce=0.0,floor=0.0,knee=0),**spec.get('kw',{}),**kw),day=(np.array(E,F32),V,reach)); del ROCK[k]; return big(crop(im,box,s.M),S)
BEF='/tmp/probe/before/build/shots/walls/plain-'
def was_(name,box,S,k=6,lamps=((5.6,5.35),(12.2,4.3)),power=0.86,reach=7.5,amb=(0.085,0.085,0.125),floor='g-stone',root=BEF):
    """the game's own picture of the same room as it was, by the same torches"""
    a=np.asarray(Image.open(root+name+'.png').convert('RGB')).astype(F32); q=copy.deepcopy(ROCK[1]); q.update(front=(20,0,0,0,0,0,0),gen=0); ROCK[k]=q; s=Stage(kinds=room_(k),room=ROOM,floor=floor,R=8,F=16,rim=8); del ROCK[k]
    pic=np.zeros((s.h,s.w,3),F32); pic[8:8+min(s.h-8,a.shape[0])]=a[:s.h-8,:s.w]; ROCK[k]=q
    im=s.frame([(x*T,y*T-5,reach,1.0,0.84,0.63,power) for (x,y) in lamps],[('st',x*T,y*T,dict(noshadow=1,light=0.2,own=0.86)) for (x,y) in lamps],k=dict(K0,paint=pic),ambient=amb,flames=[(x*T,y*T-8,15,(52,28,10),1.0) for (x,y) in lamps]); del ROCK[k]; return big(crop(im,box,s.M),S)
def plain_(spec,floor,box,S,**kw): return pic_(spec,floor,box,S,lamps=(),day=(0.98,0.98,0.98),**kw)
def stack(rows,gap=8,c=26): w=rows[0].shape[1]; return np.concatenate([np.concatenate([r,np.full((gap,w,3),c,np.uint8)]) for r in rows])[:-gap]
MOSSC="#1c3222 #2b4f2c #437434 #629742 #8bbd55"
MOSSROCK=dict(alb="#3d463a #475241 #525e4a",topalb="#445040 #4d5a47 #576550",gap=(0.44,0.47,0.42),cov=MOSSC,covstep=0.27,covvar=0.6,covlow=0.5)
STONEQ=dict(P)
A=dict(MOSSROCK,gen=0,mass=dict(P,pitch=15.0,jag=1.2,out0=2.8,out1=4.6,side0=3.0,side1=4.8,cleft=1.4,closed=0.35,ridge=0.12,cracks=0.35,tall=2.4,cap=1.6,brim=0.5),cover=[5.4,2.8,4.8,2.5,8.5,1.9,0.72,0.34,17.0,0.42])
B=dict(MOSSROCK,gen=1,q=[2,14.0,0.22,2.2,1.6,2.0,0.80,0.10,1.4,0.95,2.6,2.6,1.6,0.05,0.0,0],cover=[5.4,2.8,4.8,2.0,7.5,1.8,0.70,0.62,15.0,0.62])
C_=dict(MOSSROCK,gen=0,mass=dict(P,pitch=13.0,jag=1.0,out0=2.8,out1=4.6,side0=2.6,side1=4.4,cleft=1.6,closed=0.25,ridge=0.14,cracks=0.45,tall=2.4,cap=1.6,brim=0.5),cover=[3.7,1.7,2.7,3.0,15.0,1.7,0.66,0.20,13.0,0.5])
RIM=dict(alb="#2c5257 #366266 #447577",topalb="#3a6466 #447072 #4e7b7b",gap=(0.44,0.49,0.54),lip="#5c9a94 #84c2b0 #b2dfc6 #dcf3dc")
DR=dict(RIM,gen=2,alb="#33605f #487d7a #66a398",lip="#8cc7b3 #b9e2c9 #e2f5e0")
RA=dict(DR,q=[19.0,0.26,0.08,4.4,7.0,0.50,0.80,4.0,1.6,0.42,2.0,2.2,8.5])
RA3=dict(DR,q=[14.0,0.14,0.10,3.2,5.0,0.42,0.74,3.2,1.4,0.42,1.8,2.2,6.5])
RB=dict(RIM,gen=1,q=[2,14.0,0.24,0.8,1.2,1.2,0.55,0.95,4.4,1.0,1.8,2.2,1.4,0.03,0,1])
RC=dict(RIM,gen=0,mass=dict(P,pitch=9.0,jag=0.6,out0=3.0,out1=5.0,side0=2.4,side1=3.6,cleft=1.5,closed=0.18,ridge=0.10,cracks=0.25,tall=2.6,cap=1.6,brim=0.3),fill="#549089 #84c2b0 #b2dfc6 #dcf3dc",fillfrom=0.48)
CIN=dict(alb="#363944 #3f434f #494d5a",topalb="#3c404b #454955 #4f5360",gap=(0.44,0.44,0.50),cov="#3e404b #54565f #6a6b75 #7f8088 #94969c",covstep=0.27,covvar=0.35,covlow=0.5,lip="#4c505c #5e6270 #727684")
CA=dict(CIN,gen=0,mass=dict(P,pitch=13.0,jag=1.6,out0=2.6,out1=5.4,side0=2.2,side1=4.4,cleft=1.6,closed=0.2,ridge=0.28,cracks=0.8,ledge=2.0,hangs=0.12,tall=3.0,cap=1.4,stray=0.34,foot=2.6,big=1.4,rubble=0.40,brim=0.2),cover=[6.5,3.2,6.0,0.8,3.4,1.2,0.64,0.42,15.0,0.7])
CB=dict(CIN,gen=3,q=[16.0,0.22,6.5,2.6,2.0,3.0,1.0,0.35,0.46,0.74],cover=[6.5,3.2,6.0,0.6,2.4,1.1,0.46,0.0,16.0,0.8])
CC=dict(CIN,gen=0,q=[0.62,19.0,3.6],mass=dict(P,pitch=15.5,jag=1.1,out0=2.6,out1=4.2,side0=3.4,side1=5.2,cleft=1.2,closed=0.6,ridge=0.08,cracks=0.12,tall=2.2,cap=1.6,brim=0.5,stray=0.33),cover=[6.5,3.2,6.0,0.6,2.6,1.1,0.46,0.0,16.0,0.8])
SEA=dict(alb="#7d6258 #8a6d61 #987a6b",topalb="#9a8a7a #a3917f #ab9986",gap=(0.50,0.44,0.46),rim="#a48d78 #c9b295 #e4d2b0 #f3e8cc",lip="#c9b295 #e4d2b0 #f3e8cc")
SA=dict(SEA,gen=1,crust="#8f8071 #9c8c7b #a89784",q=[2,17.0,0.26,2.2,1.8,2.8,0.90,0.15,1.8,0.80,2.8,2.6,1.6,0.06,0.0,0,1])
SB=dict(SEA,gen=0,mass=dict(P,pitch=16.0,jag=1.2,out0=2.8,out1=4.6,side0=3.2,side1=5.2,cleft=1.3,closed=0.35,ridge=0.12,cracks=0.45,ledge=1.7,tall=2.8,cap=1.6,brim=0.6,foot=2.6,big=1.5))
SC=dict(SEA,gen=0,alb="#7a5a3c #886645 #96724e",topalb="#8f6e4a #997753 #a3815c",rim="#a07b52 #c29a68 #dcb781 #f0d5a2",mass=dict(P,pitch=15.0,jag=1.2,out0=2.8,out1=4.6,side0=3.0,side1=5.0,cleft=1.4,closed=0.35,ridge=0.14,cracks=0.6,ledge=1.7,tall=2.6,cap=1.6,brim=0.5,foot=2.6,big=1.4),crust="#b9a384 #cbb799 #dccbae",cover=[6,3,5,0,0,0,-1,-1,16,1,0,0,0,0.75,9.0])
TURF=dict(cov="#2c5a24 #467c28 #6ba12c #96c234 #c2dd4c",covstep=0.25,covvar=0.5,covlow=0.35,gap=(0.50,0.46,0.44))
TCOV=[4.6,2.3,4.0,2.5,6.0,1.5,1.2,0.0,14.0,0.5,1.7,0,0,0,0,0.75]
TA=dict(TURF,gen=0,alb="#6d4132 #774938 #825140",topalb="#6d4132 #774938 #825140",mass=dict(DIRT,pitch=14.5,out0=2.0,out1=3.0,side0=3.0,side1=4.6,cleft=0.8,closed=1.0,ridge=0.0,ledge=1.3,hangs=0.15,cap=1.4,foot=2.2,big=1.4,rubble=0.28,stones=0.30),cover=TCOV,inn="#77717f #878191 #9891a3")
TB=dict(TURF,gen=1,alb="#6b6580 #777190 #847e9d",topalb="#6b6580 #777190 #847e9d",q=[2,11.0,0.24,1.4,1.3,1.8,0.85,0.05,1.0,0.95,2.0,2.4,1.5,0.05,0.0,0],cover=TCOV)
TC=dict(TURF,gen=0,alb="#55503f #605b48 #6c6752",topalb="#55503f #605b48 #6c6752",mass=dict(P,pitch=14.0,jag=1.2,out0=2.8,out1=4.6,side0=2.8,side1=4.8,cleft=1.5,closed=0.3,ridge=0.14,cracks=0.5,tall=2.4,cap=1.6,brim=0.5,foot=2.5),cover=[4.6,2.3,4.0,2.5,6.0,1.5,1.2,0.30,14.0,0.5,1.7,0,0,0,0,0.75])
BAS=dict(alb="#45435a #4f4d62 #5a586d",topalb="#5a586d #5a586d #5a586d",gap=(0.5,0.5,0.55),flat="#2c2a35 #383644 #474556 #5a586b #706e83 #8b89a0 #aba9be #cbc9da",gen=0,basalt=[2.0,3.2,8.5,2.1])
SLA=dict(alb="#304663 #3b5373 #476183",fams=["#304663 #3b5373 #476183","#394062 #454c70 #525980","#344f62 #3f5e72 #4b6c81","#41445e #4d506e #5a5d7c"],topalb="#3b5373 #456080 #506c8d",gap=(0.42,0.44,0.50),lip="#566f8b #7089a5 #8da6bf",gen=6,q=[22.0,3.4,0.9,0.5,0.5,0.40])
if __name__=="__main__":
    n=sys.argv[1] if len(sys.argv)>1 else 'moss'; qs,fl=dict(moss=((A,B,C_),'g-loam'),rim=((RA,RA3,RB),'g-rimstone'),cinder=((CA,CB,CC),'g-ash'),sea=((SA,SB,SC),'g-strand'),turf=((TA,TB,TC),'g-grass'),bas=((BAS,),'g-ash'),slate=((SLA,),'g-slate'))[n]
    Image.fromarray(stack([(day_ if n in ('sea','turf') else pic_)(q,fl,(4.4,1.6,12.4,5.7),7) for q in qs])).save('k1.png')
