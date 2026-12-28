import sys, glob, re; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from relief import *
from scipy.ndimage import distance_transform_edt as edt
SP='/home/claude/dungeoncrawler/build/shots/sprites/'; KEEP={}
def pic(name):
    if name not in KEEP:
        g=[f for f in glob.glob(SP+name+'.*.png') if re.fullmatch(re.escape(name)+r'\.\d+\.\d+\.png',f.split('/')[-1])]
        if not g: KEEP[name]=None
        else: ox,oy=[int(v) for v in g[0].split('/')[-1][len(name)+1:-4].split('.')]; KEEP[name]=(np.asarray(Image.open(g[0]).convert('RGBA')).astype(F32),ox,oy)
    return KEEP[name]
def shape_of(a,round_=4.5,detail=0.035):
    """The shape of a picture that was only ever drawn: round toward its outline, and its lights a little higher than its darks. In flat bits."""
    m=np.pad(a[...,3]>127,1); d=edt(m)[1:-1,1:-1].astype(F32); q=np.clip(d/round_,0,1); h=round_*np.sqrt(np.clip(1-(1-q)**2,0,1)); lum=(a[...,:3]@np.array([.3,.59,.11],F32))*(a[...,3]>127); h=cv2.GaussianBlur(h,(0,0),0.8)+detail*cv2.GaussianBlur(lum,(0,0),0.8)
    gy,gx=np.gradient(h); gx,gy=-gx,-gy; st=np.sqrt(gx*gx+gy*gy); an=np.round(np.arctan2(gy,gx)/(np.pi/4))*(np.pi/4); s=np.select([st<0.16,st<0.45,st<0.9],[0.0,0.32,0.7],1.2); return np.cos(an)*s,np.sin(an)*s
SH={}
class Stage(Scene):
    def base(s):
        yy=np.arange(s.h)[:,None]-s.M+np.zeros((1,s.w),int); b=np.full((s.h,s.w),-999); fr=(s.part==1)|(s.part==4); foot=(np.floor((yy+s.F-s.vrow)/T)).astype(int)*T; b[fr]=foot[fr]; tp=(s.part==2)|(s.part==3); b[tp]=((np.floor((yy+s.R)/T).astype(int)+1)*T)[tp]; return b
    def broken(s,things):
        for (name,x,y,kw) in things:
            g=pic(name+'-ground')
            if g is None: continue
            a,ox,oy=g; X,Y=int(round(x))-ox,int(round(y))-oy+s.M; h,w=a.shape[:2]; r=s.floor[Y:Y+h,X:X+w]; al=a[:r.shape[0],:r.shape[1],3:]/255; r[:]=r*(1-al)+a[:r.shape[0],:r.shape[1],:3]*al
    def frame(s,lamps,things=(),k=None,ambient=(0.085,0.085,0.125),flames=(),t=0.0):
        k=dict(k or {}); im=s.lit(lamps,ambient,k,things=things); b=s.base(); q=s.last; out=im.copy()
        for (name,x,y,kw) in sorted(things,key=lambda v:v[2]):
            p=pic(name); a,ox,oy=p; hh,ww=a.shape[:2]; X,Y=int(round(x))-ox,int(round(y))-oy+s.M; x0,y0=max(0,X),max(0,Y); x1,y1=min(s.w,X+ww),min(s.h,Y+hh)
            if x1<=x0 or y1<=y0: continue
            c=a[y0-Y:y1-Y,x0-X:x1-X]; on=(c[...,3]>127)&(b[y0:y1,x0:x1]<=y); fx,fy=int(np.clip(round(x),0,s.w-1)),int(np.clip(round(y)-2+s.M,0,s.h-1)); E,V=q["Et"][fy,fx],q["Vx"][fy,fx]
            if name not in SH: SH[name]=shape_of(a)
            gx,gy=[g_[y0-Y:y1-Y,x0-X:x1-X] for g_ in SH[name]]; D=float(np.hypot(*V)); ux,uy=V/(D+1e-4); el=0.42; ce=np.sqrt(1-el*el); n=np.sqrt(gx*gx+gy*gy+1); lam=np.clip(gx/n*ux*ce+1/n*uy*ce+(-gy+0.35)/n*el,0,None); flat=max(0,uy*ce+0.35*el); rel=0.62+0.62*(D*lam+(1-D)*0.62); rel=np.where(D>0.05,rel,1.0); rel=np.round(rel/0.08)*0.08
            rel=rel*(1.0+0.0*flat); lit=c[...,:3]*rel[...,None]*(E*kw.get("light",1.16)+kw.get("own",0)); v=out[y0:y1,x0:x1]; v[on]=np.clip(lit,0,255)[on]
            gl=pic(name+'-glow')
            if gl is not None: ga,gox,goy=gl; G=ga[max(0,-(int(round(x))-gox)):,:]; Xg,Yg=int(round(x))-gox,int(round(y))-goy+s.M; h2,w2=ga.shape[:2]; r=out[Yg:Yg+h2,Xg:Xg+w2]; g3=ga[:r.shape[0],:r.shape[1]]; al=g3[...,3:]/255; r[:]=np.clip(r*(1-al)+g3[...,:3]*al,0,255)
        for (x,y,r,c,p) in flames:
            yy,xx=np.mgrid[0:s.h,0:s.w].astype(F32); d=np.sqrt((xx-x)**2+(yy-s.M-y)**2)/r; g=np.clip(1-d,0,1)**2*p; out=np.clip(out+np.array(c,F32)*np.round(g[...,None]*12)/12,0,255)
        return out
# the shadow a thing throws: away from the light, as broad as it is at each height, longer the lower the light comes in
def shadows(s,things,Vx):
    m=np.zeros((s.h,s.w),F32)
    for (name,x,y,kw) in things:
        if kw.get("noshadow"): continue
        a,ox,oy=pic(name); on=a[...,3]>127; fx,fy=int(np.clip(round(x),0,s.w-1)),int(np.clip(round(y)-2+s.M,0,s.h-1)); V=Vx[fy,fx]; D=float(np.hypot(*V)); 
        if D<0.12: continue
        ux,uy=-V/D; L_=0.30+0.45*D; one=np.zeros((s.h,s.w),np.uint8); foot=np.nonzero(on.any(1))[0].max(); deep=kw.get("deep",2.0)
        for r in range(foot,-1,-1):
            c=np.nonzero(on[r])[0]
            if len(c)==0: continue
            hh=foot-r; cx=(c.min()+c.max())/2-ox; w=min((c.max()-c.min()+1)/2,kw.get("wide",7)); px,py=x+cx*abs(uy)+ux*hh*L_,y-deep+uy*hh*L_+cx*0.0; cv2.ellipse(one,((float(px),float(py+s.M)),(max(1.0,2*w*(0.62+0.38*abs(uy))),max(1.0,2*w*(0.38+0.40*abs(ux)))),0),1,-1)
        m=np.maximum(m,one*np.float32(min(0.46,0.55*D)))
    return m
