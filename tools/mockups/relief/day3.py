import sys; sys.path.insert(0,'/tmp/probe/relief')
from ore1 import *
import foot4, dayfix2
from things import *
import film as FM
from film import WALLS
PS=foot4.P; T_=np.asarray(Image.open('/tmp/probe/relief/day/today.png').convert('RGB')).astype(F32)
G=np.asarray(Image.open('/home/claude/dungeoncrawler/build/shots/stages/ores/grass.png').convert('RGB')).astype(F32)
def soft_field(floor,h,w,M):
    """How light the day lies on the grass in the game as it is: its clouds and its shade, with none of the dark rims."""
    t=T_[:h-M] if T_.shape[0]>=h-M else T_; H=t.shape[0]; g=floor[M:M+H,:w]; t=t[:,:w]; R,Gn,B=t[...,0],t[...,1],t[...,2]; ok=((np.abs(Gn-R-15)<13)&(B<80)&(Gn>95)).astype(F32); ok=cv2.erode(ok,np.ones((3,3)))
    a=cv2.GaussianBlur(t*ok[...,None],(0,0),7); b=cv2.GaussianBlur(g*ok[...,None],(0,0),7); f=(a+1e-3)/(b+1e-3); far=cv2.GaussianBlur(ok,(0,0),7); m=(f*ok[...,None]).sum((0,1))/ok.sum(); f=np.where(far[...,None]>0.02,f,m); f=cv2.GaussianBlur(f,(0,0),3); return np.pad(f,((M,h-M-H),(0,w-f.shape[1]),(0,0)),mode='edge'),m
def dayroom(dV,kw,box=(1,0.9,18,10.6),S=4,reach=11):
    ore=np.array([[1 if c=='O' else 0 for c in r] for r in WALLS],np.uint8); s=Stage(room=WALLS,floor=G[:19*16+80],kinds=FM.kinds,ore=ore); dayfix2.install(); t=lambda n,x,y,**q:(n,x*T+8,(y+1)*T,q)
    th=[t("d-boulder",6,8),t("d-boulder",13,7),t("sunburst-1",4,4),t("d-star",5,4),t("bush-1",12,4),t("d-tall",8,6)]; f,m=soft_field(s.floor,s.h,s.w,s.M); print("today's day on the grass",m.round(3))
    E=np.array((0.985,0.985,0.985),F32); im=s.lit([],(0.0,0.0,0.0),dict(dict(bounce=0.0,floor=0.0,knee=0),**kw),things=[q for q in th if q[0] in("d-boulder","bush-1","d-tall")],day=(E,dV,reach)); b=s.base()
    im=im*f
    for (n,x,y,k) in sorted(th,key=lambda v:v[2]):
        a,ox,oy=pic(n); hh,ww=a.shape[:2]; X,Y=x-ox,y-oy+s.M; r=im[Y:Y+hh,X:X+ww]; on=(a[...,3]>127)&(b[Y:Y+hh,X:X+ww]<=y); r[on]=np.clip(a[...,:3]*(1.0 if n[0]=='d' else m),0,255)[on]
    return big(crop(np.clip(im,0,255),box,s.M),S)
if __name__=="__main__":
    kw=dict(soft(2)); mass(1,MA,**PS); ROCK[1]["gap"]=np.array(SQ["gap"],F32); mass(2,D2,**DIRT); ROCK[2]["gap"]=np.array(DQ["gap"],F32); Scene.lodge=True; Scene.metal="copper2"; kw["ground"]=[0.56,0.74,0.87,0.95]
    S=4; t=T_.astype(np.uint8); a=label(big(t[int(0.9*16):int(10.6*16),16:18*16],S),"Today",36); b=label(dayroom((-0.55,0.22),kw,S=S),"New",36); h=min(a.shape[0],b.shape[0]); w=min(a.shape[1],b.shape[1])
    Image.fromarray(np.concatenate([a[:h,:w],np.full((10,w,3),12,np.uint8),b[:h,:w]])).save('/tmp/probe/relief/d3.png'); print(h,w)
