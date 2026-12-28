import sys; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from t9 import *
from things import shape_of
def real(s,lamps,cyl,wrap=0.0,amb=(0.15,0.15,0.21),gain=1.0,high=None,bounce=0.30):
    w,h=s.w,s.h; yy,xx=np.mgrid[0:h,0:w].astype(F32); gy=yy-s.M+0.5; gx=xx+0.5; fr=(s.part==1)|(s.part==4); tp=(s.part==2)|(s.part==3); fl=s.part==0; hi=float(high or s.R)
    X=gx.copy(); Y=gy.copy(); Z=np.zeros((h,w),F32); N=np.zeros((h,w,3),F32); N[...,2]=1; n=np.sqrt(s.gx**2+s.gy**2+1); H_=20.0; lean=float(s.F-s.R); be=np.arctan2(lean,H_); cb,sb=np.cos(be),np.sin(be); L.leans(f_(lean),f_(H_))
    foot=gy+(s.F-s.vrow); f=np.clip((s.F-s.vrow)/s.F,0,1.2); Y[fr]=(foot-lean*f+np.clip(s.z,0,6)*0.8)[fr]; Z[fr]=np.clip(H_*f,0.5,H_+3)[fr]; up_=-s.gy; N[fr]=np.stack([s.gx/n,(cb-up_*sb)/n,(sb+up_*cb)/n],-1)[fr]; Y[tp]=(gy+s.R)[tp]; Z[tp]=H_+0.5; N[tp]=np.stack([s.gx/n,s.gy/n,1/n],-1)[tp]
    dy_,dx_=np.gradient(cv2.GaussianBlur(s.top,(0,0),1.2)); nn=np.sqrt(dx_**2+dy_**2)+1e-4; nr=np.clip(s.top,0,9)+2.5; ex,ey=-dx_/nn,-dy_/nn; X[tp]=(gx+ex*nr)[tp]; Y[tp]=(gy+ey*nr)[tp]; dn=tp&(ey>0.6); Y[dn]=(gy+np.clip(s.top,0,9)+s.F+4)[dn]; Z[tp]=14.0   # (the edge of a top is lit as what is in the air just beside it is)
    lum=s.floor@np.array([.3,.59,.11],F32); hy,hx=np.gradient(cv2.GaussianBlur(lum,(0,0),0.6)); k=0.017; m=np.sqrt((hx*k)**2+(hy*k)**2+1); N[fl]=np.stack([-hx*k/m,-hy*k/m,1/m],-1)[fl]
    live=(s.part!=3).astype(np.uint8); E=np.zeros((h,w,3),F32); A=np.ones((h,w),F32); Fl=np.zeros((h,w,4),F32); lp=np.array(lamps,F32); cy=np.array(cyl,F32).reshape(-1,4)
    L.light3(s.W,s.H,P(s.wall),w,h,f_(hi),P(X),P(Y),P(Z),P(np.ascontiguousarray(N)),P(live),len(lp),P(lp),len(cy),P(cy),-1,20,f_(wrap),P(E),P(A),P(Fl))
    out=np.zeros((h,w,3),F32)
    for kd,q in ROCK.items():
        on=(s.kind==kd)&(fr|(s.part==2)); t=np.clip(((s.tone%4.0)*3).astype(int),0,2); a=q["alb"][t]; a=np.where((s.id<0)[...,None],q["inn"][t],a); gap=(s.z<0.3)&on; a=np.where(gap[...,None],a*q["gap"],a); out[on]=a[on]
    # hollows of the rock are darker whatever the light, its worn edges a little lighter
    zz=np.where(fr,s.z,0); wear=np.clip((zz-cv2.GaussianBlur(zz,(0,0),1.3))*0.17,-0.12,0.24); cav=(1-0.62*np.clip(s.shut*1.35-0.05,0,1)**0.9)*(1+wear); cav=np.where(fr|(s.part==2),np.round(cav/0.07)*0.07,1.0); out*=cav[...,None]
    mt=(s.id>=(1<<30))&(fr|(s.part==2)); pass
    out[fl]=s.floor[fl]; m=fl.astype(F32); gb=lambda a,sg: cv2.GaussianBlur(a,(0,0),sg); Eb=gb(E*m[...,None],22)/(gb(m,22)+0.12)[...,None]; Et=E*gain*(0.72+0.28*A[...,None])+(np.array(amb,F32)+bounce*gain*Eb)*A[...,None]; v=out*Et/255; v=np.where(v>0.5,0.5+0.5*(1-np.exp(-(v-0.5)/0.5)),v); v=v*255
    if mt.any():   # metal: a few tones by how squarely the light falls on it, and a glint where it looks from the light to us
        F3=Fl[...,:3]*gain; full=F3.sum(-1)+1e-4; c=(E.sum(-1)*gain/full); own=np.clip(N@np.array([-0.35,0.62,0.70],F32),0,1); lit=np.clip(full/0.9,0,1); tone_=lit*c+(1-lit)*own*0.75; grn=(s.id&1).astype(bool); met=METALS[s.metal]; m_=met[np.digitize(tone_,(0.30,0.52,0.72,0.88,0.965))]; g_=GREEN_[np.digitize(tone_,(0.42,0.68,0.90))]; col=np.where(grn[...,None],g_,m_); q=col*(F3*0.80+np.array(amb,F32)*1.5+bounce*gain*Eb)*(1-0.35*np.clip(s.shut*1.3,0,1))[...,None]/255; q=np.where(q>0.5,0.5+0.5*(1-np.exp(-(q-0.5)/0.5)),q); v[mt]=(q*255)[mt]
    return np.clip(v,0,255),Et
def lightof(s,name,x,y,lamps,cyl,skip,wrap,hi):
    """What light falls on each pixel of a thing that stands at (x, y): its pixels in space, by how high each is and which way it faces."""
    a,ox,oy=pic(name); h,w=a.shape[:2]
    if name not in SH: SH[name]=shape_of(a)
    gx,gy=SH[name]; up=-gy+0.30; n=np.sqrt(gx**2+1+up**2); yy,xx=np.mgrid[0:h,0:w].astype(F32); foot=np.nonzero((a[...,3]>127).any(1))[0].max(); X=(x-ox+xx+0.5).astype(F32); Z=np.clip(foot-yy+0.5,0.5,99).astype(F32); Y=np.full((h,w),y-2.0,F32); N=np.stack([gx/n,1/n,up/n],-1).astype(F32); live=(a[...,3]>127).astype(np.uint8); E=np.zeros((h,w,3),F32); A=np.ones((h,w),F32); lp=np.array(lamps,F32); cy=np.array(cyl,F32).reshape(-1,4)
    L.light3(s.W,s.H,P(s.wall),w,h,f_(hi),P(X),P(Y),P(Z),P(np.ascontiguousarray(N)),P(live),len(lp),P(lp),len(cy),P(cy),skip,8,f_(wrap),P(E),P(A),None); return E
def putthings(s,im,Et,things,flames=(),lamps=(),cyl=(),wrap=0.35,gain=1.0,amb=(0.23,0.23,0.30)):
    b=s.base(); out=im.copy()
    for (name,x,y,kw) in sorted(things,key=lambda v:v[2]):
        a,ox,oy=pic(name); hh,ww=a.shape[:2]; X,Y=int(round(x))-ox,int(round(y))-oy+s.M; r=out[Y:Y+hh,X:X+ww]; on=(a[...,3]>127)&(b[Y:Y+hh,X:X+ww]<=y); E=lightof(s,name,x,y,lamps,cyl,kw.get("i",-1),wrap,s.R)*gain; E=np.round(E/0.05)*0.05; fx,fy=int(np.clip(round(x),8,s.w-9)),int(np.clip(round(y)+s.M,8,s.h-9)); near=Et[fy-10:fy+8,fx-12:fx+13].mean((0,1)); v=a[...,:3]*(E*kw.get("light",1.0)+np.array(amb,F32)+0.42*near*kw.get("light",1.0)+kw.get("own",0))/255; v=np.where(v>0.5,0.5+0.5*(1-np.exp(-(v-0.5)/0.5)),v); v=a[...,:3]/255 if kw.get('plain') else v; r[on]=np.clip(v*255,0,255)[on]
        gl=pic(name+'-glow')
        if gl is not None: ga,gox,goy=gl; Xg,Yg=int(round(x))-gox,int(round(y))-goy+s.M; h2,w2=ga.shape[:2]; q=out[Yg:Yg+h2,Xg:Xg+w2]; al=ga[...,3:]/255; q[:]=np.clip(q*(1-al)+ga[...,:3]*al,0,255)
    for (x,y,r,c,p) in flames:
        yy,xx=np.mgrid[0:s.h,0:s.w].astype(F32); d=np.sqrt((xx-x)**2+(yy-s.M-y)**2)/r; g=np.clip(1-d,0,1)**2*p; out=np.clip(out+np.array(c,F32)*np.round(g[...,None]*12)/12,0,255)
    return out
def scene3(k,fl,R,F,box,S=4,wrap=0.0,lz=20,gain=1.0):
    r=[q.replace('R','E') if k==2 else q for q in ROOM]; o=np.zeros((len(r),len(r[0])),np.uint8)
    for (x,y) in ORE: o[y,x]=1
    kinds=np.array([[0 if c=='F' else k for c in q] for q in r],np.uint8)
    if k==2: kinds[(o>0)&(kinds>0)]=1
    s=Stage(kinds=kinds,room=r,floor=fl,ore=o,R=R,F=F,M=24); e="-earth" if k==2 else ""
    th=[at("torch-0",4,5,light=0.3,own=0.7),at("torch-0",13,5,light=0.3,own=0.7),at("torch-0",12,11,light=0.3,own=0.7),at("lump-middle"+e+"-0",5,8,i=0),at("lump-middle"+e+"-1",16,11,i=1),at("lump-small"+e+"-0",4,10,i=2),at("lump-small"+e+"-1",16,8,i=3),at("furnace-lit-0",9,10,i=4),at("anvil-0",11,10,i=5)]
    s.broken(th); cyl=[(5*T+8,8*T+11,7,12),(16*T+8,11*T+11,7,10),(4*T+8,10*T+12,5,7),(16*T+8,8*T+12,5,6),(9*T+8,10*T+11,7,18),(11*T+8,10*T+11,6,13)]
    lm=[(x*T+8,y*T+12,lz,7.5,1.0,0.80,0.56,1.0) for (x,y) in ((4,5),(13,5),(12,11))]+[(9*T+8,10*T+15,8,3.5,1.0,0.6,0.25,0.5)]
    im,Et=real(s,lm,cyl,wrap,gain=gain); im=putthings(s,im,Et,th,[(x*T+8,y*T-1,30,(64,34,12),1.0) for (x,y) in ((4,5),(13,5),(12,11))],lm,cyl,max(wrap,0.35),gain); return big(crop(im,box,s.M),S)
if __name__=="__main__":
    box=(2.0,1.2,17.6,12.6); C=[]
    for n,a in (("lamp 22 up",(10,20,0.0,22,1.75)),("lamp 30 up",(10,20,0.0,30,1.6)),("lamp 30 up, wrap",(10,20,0.18,30,1.45)),("lamp 40 up",(10,20,0.0,40,1.45))): C.append(label(scene3(1,"stone",a[0],a[1],box,3,a[2],a[3],a[4]),n,24))
    h,w=C[0].shape[:2]; o=np.full((h*2+10,w*2+10,3),12,np.uint8)
    for q,c in enumerate(C): y,x=(q//2)*(h+10),(q%2)*(w+10); o[y:y+c.shape[0],x:x+w]=c[:h]
    Image.fromarray(o).save('RELIEF/r3.png'); print(o.shape)
