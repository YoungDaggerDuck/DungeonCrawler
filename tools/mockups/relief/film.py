import sys, os, time; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from things import *
RR=open('/home/claude/dungeoncrawler/tools/mockups/relief-room.txt').read().split('\n\n'); WALLS=RR[0].split('\n'); THINGS=[(l.split()[2],int(l.split()[0]),int(l.split()[1])) for l in RR[3].split('\n') if l.strip()]; WAY=[tuple(float(v) for v in l.split()) for l in RR[2].split('\n') if l.strip()]
KIND={'#':1,'O':1,'E':2}; kinds=np.array([[KIND.get(c,0) for c in r] for r in WALLS],np.uint8)
def place(gone):
    k=0
    while True:
        (x,y),(u,v)=WAY[k],WAY[(k+1)%len(WAY)]; dx,dy=u-x,v-y; far=(dx*dx+dy*dy)**.5
        if gone<=far: return x+dx*gone/far,y+dy*gone/far,("East" if dx>0 else "West") if abs(dx)>=abs(dy) else ("South" if dy>0 else "North")
        gone-=far; k=(k+1)%len(WAY)
AT={h:[int(v) for v in open(SP+f'flame-at-{h}.txt').read().split()] for h in ("North","South","East","West")}
def make(**q):
    fl=np.asarray(Image.open(HERE+'floors/relief-room.png').convert('RGB')).astype(F32); s=Stage(room=WALLS,floor=fl,kinds=kinds,**q); s.set=[(n+'-0',x*T+8,(y+1)*T,{}) for (n,x,y) in THINGS]; s.broken(s.set); return s
def shot(s,f,rate=30,pace=3.0,k=None,ambient=(0.055,0.060,0.10),power=0.92):
    clock=f/rate; gone=clock*pace; tx,ty,h=place(gone); x,y=round(tx*T),round(ty*T); step=int(gone*4)%8+1; fx,fy=AT[h]; lean={"East":"w","West":"e"}.get(h,""); fr=int(clock*12)%len([1 for i in range(20) if pic(f'flame-{i}') is not None])
    fk=1+0.035*np.sin(clock*13)+0.03*np.sin(clock*7.3+1)
    im=s.frame([(x+fx*0.6,y-4,7.5,1.0,0.80,0.56,power*fk)],s.set+[(f"bearer-{h}-{step}",x,y,dict(own=0.12,noshadow=1))],k=k,ambient=ambient,flames=[(x+fx,y+fy-3,30,(70,38,14),1.0)])
    p=pic(f'flame-{fr}{lean}') or pic(f'flame-{fr}'); a,ox,oy=p; X,Y=x+fx-ox,y+fy-oy+s.M; hh,ww=a.shape[:2]; b=s.base()[Y:Y+hh,X:X+ww]; on=(a[...,3]>127)&(b<=y); im[Y:Y+hh,X:X+ww][on]=a[...,:3][on]; return im
BOX=(1,0.9,18,10.6)
if __name__=="__main__":
    s=make(); t=time.time(); fr=[0,60,120,170]; cells=[]
    for f in fr:
        n=np.asarray(Image.open(f'/home/claude/dungeoncrawler/build/shots/light/now/{f:04d}.png').convert('RGB')); x0,y0,x1,y1=[int(v*T) for v in BOX]; a=big(n[y0:y1,x0:x1],3); b=big(crop(shot(s,f),BOX,s.M),3); h=min(a.shape[0],b.shape[0]); cells.append(np.concatenate([a[:h],np.full((h,8,3),12,np.uint8),b[:h]],1))
    print('per frame',(time.time()-t)/len(fr)); o=np.concatenate([np.concatenate([c,np.full((8,c.shape[1],3),12,np.uint8)]) for c in cells]); Image.fromarray(o).save('RELIEF/f1.png'); print(o.shape)
