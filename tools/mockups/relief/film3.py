import sys; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import film as FM
from film import *
from real3 import *
RAD={"furnace":(7,20),"anvil":(6,14),"lump-middle":(7,11),"lump-middle-earth":(7,11),"lump-small":(5,7),"lump-small-earth":(5,7)}
def make3(**q):
    fl=np.asarray(Image.open(HERE+'floors/relief-room.png').convert('RGB')).astype(F32); ore=np.array([[1 if c=='O' else 0 for c in r] for r in WALLS],np.uint8); s=Stage(room=WALLS,floor=fl,kinds=kinds,ore=ore,M=24,**q); s.set=[(n+'-0',x*T+8,(y+1)*T,dict(i=k)) for k,(n,x,y) in enumerate(THINGS)]; s.broken(s.set); s.cyl=[(x*T+8,y*T+11,)+RAD[n] for (n,x,y) in THINGS]; return s
def shot3(s,f,rate=30,pace=3.0,gain=1.6,wrap=0.0,lz=30,still=()):
    clock=f/rate; gone=clock*pace; tx,ty,h=place(gone); x,y=round(tx*T),round(ty*T); step=int(gone*4)%8+1; fx,fy=AT[h]; lean={"East":"w","West":"e"}.get(h,""); fr=int(clock*12)%8; fk=1+0.035*np.sin(clock*13)+0.03*np.sin(clock*7.3+1)
    lm=[(x+fx*0.6,y-4,lz,7.5,1.0,0.80,0.56,fk)]+list(still); im,Et=real(s,lm,s.cyl,wrap,gain=gain,amb=(0.075,0.080,0.125)); im=putthings(s,im,Et,s.set+[(f"bearer-{h}-{step}",x,y,dict(plain=1))],[(x+fx,y+fy-3,30,(70,38,14),1.0)],lm,s.cyl,0.35,gain,(0.12,0.12,0.17))
    p=pic(f'flame-{fr}{lean}') or pic(f'flame-{fr}') or pic('flame-0'); a,ox,oy=p; X,Y=x+fx-ox,y+fy-oy+s.M; hh,ww=a.shape[:2]; b=s.base()[Y:Y+hh,X:X+ww]; on=(a[...,3]>127)&(b<=y); im[Y:Y+hh,X:X+ww][on]=a[...,:3][on]; return im
if __name__=="__main__":
    s=make3(); s1=make(); fr=[0,60,120,170,235]; cells=[]
    for f in fr:
        n=np.asarray(Image.open(f'/home/claude/dungeoncrawler/build/shots/light/now/{f:04d}.png').convert('RGB')); x0,y0,x1,y1=[int(v*T) for v in BOX]; a=big(n[y0:y1,x0:x1],3); b=big(crop(shot3(s,f),BOX,s.M),3); h=min(a.shape[0],b.shape[0]); cells.append(np.concatenate([a[:h],np.full((h,8,3),12,np.uint8),b[:h]],1))
    o=np.concatenate([np.concatenate([c,np.full((8,c.shape[1],3),12,np.uint8)]) for c in cells[1:]]); Image.fromarray(o).save('RELIEF/f3.png'); print(o.shape)
