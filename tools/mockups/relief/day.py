import sys; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from things import *
import film as FM
from film import WALLS, KIND
G=np.asarray(Image.open('/home/claude/dungeoncrawler/build/shots/stages/ores/grass.png').convert('RGB')).astype(F32)
def dayroom(dV=(-0.45,-0.30),reach=11,k=None,kinds=None,things=True,box=(1,0.9,18,10.6),S=3,E=(0.95,0.95,0.86)):
    kd=FM.kinds if kinds is None else kinds; s=Stage(room=WALLS,floor=G[:19*16+80],kinds=kd,ore=np.array([[1 if c=='O' else 0 for c in r] for r in WALLS],np.uint8)); t=lambda n,x,y,**q:(n,x*T+8,(y+1)*T,q); th=[t("boulder-0",6,8),t("boulder-1",13,7),t("sunburst-0",4,4),t("starbloom-0",5,4),t("bush-0",12,4),t("tallgrass-0",8,6)] if things else []; s.broken(th)
    im=s.lit([],(0.04,0.05,0.07),dict(dict(bounce=0.05,floor=0.03),**(k or {})),things=[q for q in th if q[0][:4] in("boul","bush")],day=(E,dV,reach)); b=s.base(); q=s.last
    for (n,x,y,kw) in sorted(th,key=lambda v:v[2]): a,ox,oy=pic(n); hh,ww=a.shape[:2]; X,Y=x-ox,y-oy+s.M; r=im[Y:Y+hh,X:X+ww]; on=(a[...,3]>127)&(b[Y:Y+hh,X:X+ww]<=y); r[on]=np.clip(a[...,:3]*np.array(E),0,255)[on]
    return big(crop(im,box,s.M),S)
if __name__=="__main__":
    t=np.asarray(Image.open('RELIEF/day/today.png').convert('RGB')); a=label(big(t[int(0.9*16):int(10.6*16),16:18*16],3),"Today",28); C=[a,label(dayroom(),"New: sun behind left",28),label(dayroom((-0.55,0.22)),"New: sun before left",28)]; h=min(c.shape[0] for c in C); Image.fromarray(np.concatenate([np.concatenate([c[:h],np.full((8,c.shape[1],3),12,np.uint8)]) for c in C])).save('RELIEF/d1.png'); print(h)
