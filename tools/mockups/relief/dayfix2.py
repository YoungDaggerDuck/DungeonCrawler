import sys; sys.path.insert(0,'/tmp/probe/relief')
from things import *
from scipy.ndimage import binary_fill_holes, label as lab, binary_opening
t=np.asarray(Image.open('/tmp/probe/relief/day/today.png').convert('RGB')).astype(F32)
def cut(tx,ty,l,r,u,d=2,keep=None,gain=1.05):
    x0,x1,y0,y1=tx*16+8-l,tx*16+8+r,(ty+1)*16-u,(ty+1)*16+d; q=t[y0:y1,x0:x1]; R,G,B=q[...,0],q[...,1],q[...,2]; gm=G-R; grass=(np.abs(gm-15)<14)&(B<82)&(G>62); m=~grass
    if keep is not None: m&=keep(np.arange(x1-x0)[None,:]+np.zeros((y1-y0,1),int),np.arange(y1-y0)[:,None]+np.zeros((1,x1-x0),int))
    L_,n=lab(m,np.ones((3,3))); c=np.bincount(L_.ravel()); c[0]=0; m=binary_fill_holes(L_==c.argmax()); a=np.zeros(q.shape[:2]+(4,),F32); a[...,:3]=np.clip(q*gain,0,255); a[...,3]=m*255; return a,l,u
def install():
    KEEP["d-tall"]=cut(8,6,11,11,22,1,lambda x,y:(x>5)|((x>2)&(y>11)&(y<17)&(x>3)))
    KEEP["d-boulder"]=cut(6,8,11,12,18,1); KEEP["d-star"]=cut(5,4,8,9,20,1)
if __name__=="__main__":
    install(); W=Image.new('RGB',(900,330),(150,170,50)); x=0
    for n in ("d-tall","d-boulder","d-star"):
        a=KEEP[n][0].astype(np.uint8); q=Image.fromarray(a).resize((a.shape[1]*12,a.shape[0]*12),0); W.paste(q,(x,20),q); x+=300
    W.save('tg.png')
