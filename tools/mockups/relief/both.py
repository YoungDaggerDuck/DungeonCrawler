import sys; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from t9 import *
from things import shape_of, SH, pic
def spots(s):
    """Where in space every pixel lies: floor, the front that leans back, and the edge of a top, which is lit as the air beside it is."""
    w,h=s.w,s.h; yy,xx=np.mgrid[0:h,0:w].astype(F32); gy=yy-s.M+0.5; gx=xx+0.5; fr=(s.part==1)|(s.part==4); tp=(s.part==2)|(s.part==3); X=gx.copy(); Y=gy.copy(); Z=np.full((h,w),0.5,F32); H_=20.0; lean=float(s.F-s.R); L.leans(f_(lean),f_(H_)); foot=gy+(s.F-s.vrow); f=np.clip((s.F-s.vrow)/s.F,0,1.2); Y[fr]=(foot-lean*f+np.clip(s.z,0,6)*0.8+1.2)[fr]; Z[fr]=np.clip(H_*f,0.5,H_+3)[fr]
    dy_,dx_=np.gradient(cv2.GaussianBlur(s.top,(0,0),1.2)); nn=np.sqrt(dx_**2+dy_**2)+1e-4; nr=np.clip(s.top,0,9)+2.5; ex,ey=-dx_/nn,-dy_/nn; X[tp]=(gx+ex*nr)[tp]; Y[tp]=(gy+ey*nr)[tp]; dn=tp&(ey>0.6); Y[dn]=(gy+np.clip(s.top,0,9)+s.F+4)[dn]; Z[tp]=14.0
    return [np.ascontiguousarray(a) for a in (X,Y,Z)]
def space(s,lamps,cyl,X,Y,Z,live,skip=-1):
    h,w=X.shape; E=np.zeros((h,w,3),F32); V=np.zeros((h,w,2),F32); lp=np.array(lamps,F32); cy=np.array(cyl,F32).reshape(-1,4); L.light4(s.W,s.H,P(s.wall),w,h,f_(float(s.R)),P(X),P(Y),P(Z),P(live),len(lp),P(lp),len(cy),P(cy),skip,P(E),P(V)); return E,V
def soft(v): v=v/255; v=np.where(v>0.5,0.5+0.5*(1-np.exp(-(v-0.5)/0.5)),v); return np.clip(v*255,0,255)
def paint(s,lamps,cyl,things=(),flames=(),ambient=(0.085,0.085,0.125),k=None):
    k=dict(dict(A=0.26,B=1.12,elev=0.42,floor=0.09,ao=0.80,bounce=0.34,low=0.0),**(k or {})); w,h=s.w,s.h; g=lambda a,sg: cv2.GaussianBlur(a,(0,0),sg)
    if not hasattr(s,"xyz"): s.xyz=spots(s)
    X,Y,Z=s.xyz; live=(s.part!=3).astype(np.uint8); E,V=space(s,lamps,cyl,X,Y,Z,live); fl=s.part==0; fr=(s.part==1)|(s.part==4); tp=(s.part==2)|(s.part==3); m=fl.astype(F32); Eb=g(E*m[...,None],26)/(g(m,26)+0.15)[...,None]; amb=np.array(ambient,F32); Et=E+k["bounce"]*Eb+amb
    D=np.sqrt((V**2).sum(-1)); ux,uy=V[...,0]/(D+1e-4),V[...,1]/(D+1e-4); el=k["elev"]; ce=np.sqrt(1-el**2); nrm=np.sqrt(s.gx**2+s.gy**2+1); up=(-s.gy+0.30)/nrm; so=1/nrm; ea=s.gx/nrm
    lam=np.clip(ea*ux*ce+so*uy*ce+up*el,0,None); own=np.clip(-0.42*ea+0.52*so+0.74*up,0,None); rel=k["A"]*(0.35+0.95*own)+k["B"]*(D*lam+(1-D)*(0.55*so+0.45*np.clip(up,0,1))); lamt=np.clip(s.gx/nrm*ux*ce+s.gy/nrm*uy*ce+1/nrm*el,0,None); tilt=np.sqrt(s.gx**2+s.gy**2); relt=np.select([tilt>1.4,tilt>0.5],[1.12,0.82],0.55)*(k["A"]+k["B"]*(D*lamt+(1-D)*0.40)); rel=np.where(tp,relt,rel)
    zz=np.where(fr,s.z,0); wear=np.clip((zz-g(zz,1.3))*0.16,-0.10,0.20); wear[~fr]=0; rel=rel*(1+wear)*(1-k["ao"]*np.clip(s.shut*1.25-0.05,0,1)**0.9); rel=np.round(rel/0.085)*0.085
    out=np.zeros((h,w,3),F32); r_=rel[...,None]; r3=np.where(r_<1,1+(np.array([0.90,0.95,1.16],F32)-1)*np.clip(1-r_,0,1),1+(np.array([1.06,1.0,0.90],F32)-1)*np.clip(r_-1,0,1)*1.5)
    for kd,q in ROCK.items():
        on=(s.kind==kd)&(fr|(s.part==2)); t=np.clip(((s.tone%4.0)*3).astype(int),0,2); a=q["alb"][t]; a=np.where((s.id<0)[...,None],q["inn"][t],a); gap=(s.z<0.3)&on; c=a*r_*r3; c=np.where(gap[...,None],a*q["gap"]*0.9,c); out[on]=c[on]
    ms=(s.id==(1<<29))
    if ms.any(): c=MOSS_[np.clip(np.round(rel/0.34+1.4*(s.tone-0.5)).astype(int),0,4)]; out[ms]=c[ms]
    mt=(s.id>=(1<<30))&(fr|(s.part==2))
    if mt.any():
        met=METALS[s.metal]; grn=(s.id&1).astype(bool); ow=np.where(tp,np.clip(-0.45*s.gx/nrm-0.35*s.gy/nrm+0.80/nrm,0,None),np.clip(-0.42*ea+0.60*so+0.66*up,0,None)); lm=0.66*(D*(lamt*tp+lam*fr)+(1-D)*ow)+0.34*ow; lm*=1-0.45*np.clip(s.shut*1.3-0.05,0,1); c=met[np.digitize(lm,(0.36,0.56,0.74,0.88,0.965))]; g_=GREEN_[np.digitize(lm,(0.45,0.70,0.90))]; c=np.where(grn[...,None],g_,c); out[mt]=c[mt]
    dk=s.part==3; g3=np.clip(1-(s.top-s.rim+1.2)/3.6,0,1); g3=np.round(g3*4)/4; out[dk]=(np.array([26,24,34],F32)*g3[...,None]*0.7)[dk]
    # the floor: what is drawn on it stands out or lies deeper, and the lower the light comes in the more of that is seen
    if not hasattr(s,"bump"): lum=s.floor@np.array([.3,.59,.11],F32); s.bump=np.gradient(g(lum,0.6)); d=-s.sil; gy1,gx1=np.gradient(g(s.sil,1.0)); n1=np.sqrt(gx1**2+gy1**2)+1e-4; face=-gy1/n1; at_foot=np.interp(d,[0,1,2,3.2],[0.52,0.68,0.90,1.0]); at_side=np.interp(d,[0,1,2],[0.72,0.92,1.0]); a=np.where(face>0.6,at_foot,np.where(face>-0.6,at_side,1.0)).astype(F32); s.edge=np.round(a*12)/12
    hy,hx=s.bump; lumE=E@np.array([.3,.59,.11],F32); low=1+k["low"]*np.clip(1-lumE/0.75,0,1); fr_=np.clip(1-k["floor"]*low*(hx*V[...,0]+hy*V[...,1])/9.0*(1 if True else 0),0.70,1.30); fr_=np.round(fr_/0.06)*0.06; out[fl]=(s.floor*(fr_*s.edge)[...,None])[fl]
    im=soft(out*Et); b=s.base()
    for (name,x,y,kw) in sorted(things,key=lambda v:v[2]):
        a,ox,oy=pic(name); hh,ww=a.shape[:2]; X0,Y0=int(round(x))-ox,int(round(y))-oy+s.M; r=im[Y0:Y0+hh,X0:X0+ww]; on=(a[...,3]>127)&(b[Y0:Y0+hh,X0:X0+ww]<=y)
        if kw.get("plain"): r[on]=np.clip(a[...,:3]*np.array([1.04,0.93,0.80],F32),0,255)[on]
        else:
            if name not in SH: SH[name]=shape_of(a)
            gx_,gy_=SH[name]; one=np.ones((1,3),F32); Eh,Vh=space(s,lamps,cyl,np.array([[x-4,x,x+4]],F32),np.full((1,3),y-1.5,F32),np.array([[3.0,6.0,3.0]],F32),np.ones((1,3),np.uint8),kw.get("i",-1)); e=Eh.mean((0,1)); v=Vh.mean((0,1)); D_=float(np.hypot(*v)); vx,vy=v/(D_+1e-4); n=np.sqrt(gx_*gx_+gy_*gy_+1); lm=np.clip(gx_/n*vx*ce+1/n*vy*ce+(-gy_+0.35)/n*el,0,None); rel_=0.60+0.70*(D_*lm+(1-D_)*0.60); rel_=np.round(rel_/0.08)*0.08; fx,fy=int(np.clip(round(x),8,s.w-9)),int(np.clip(round(y)+s.M,8,s.h-9)); near=Et[fy-10:fy+8,fx-12:fx+13].mean((0,1)); r[on]=soft(a[...,:3]*rel_[...,None]*(e*kw.get("light",1.10)+0.30*near*kw.get("light",1.0)+amb+kw.get("own",0)))[on]
        gl=pic(name+'-glow')
        if gl is not None and not kw.get("plain"): ga,gox,goy=gl; Xg,Yg=int(round(x))-gox,int(round(y))-goy+s.M; h2,w2=ga.shape[:2]; q=im[Yg:Yg+h2,Xg:Xg+w2]; al=ga[...,3:]/255; q[:]=np.clip(q*(1-al)+ga[...,:3]*al,0,255)
    for (x,y,r,c,p) in flames:
        yy,xx=np.mgrid[0:s.h,0:s.w].astype(F32); d=np.sqrt((xx-x)**2+(yy-s.M-y)**2)/r; q=np.clip(1-d,0,1)**2*p; im=np.clip(im+np.array(c,F32)*np.round(q[...,None]*12)/12,0,255)
    return im
CYL=[(5*T+8,8*T+11,7,11),(16*T+8,11*T+11,7,10),(4*T+8,10*T+12,5,7),(16*T+8,8*T+12,5,6),(9*T+8,10*T+11,7,17),(11*T+8,10*T+11,6,12)]
def sceneB(k,fl,box,S=4,power=0.86,lz=30,**q):
    r=[v.replace('R','E') if k==2 else v for v in ROOM]; METAL_=METALS; o=np.zeros((len(r),len(r[0])),np.uint8)
    for (x,y) in ORE: o[y,x]=1
    kinds=np.array([[0 if c=='F' else k for c in v] for v in r],np.uint8)
    if k==2: kinds[(o>0)&(kinds>0)]=1
    s=Stage(kinds=kinds,room=r,floor=fl,ore=o,M=24); s.metal='tin' if k==4 else 'copper'; e="-earth" if k==2 else ""; th=[at("torch-0",4,5,light=0.3,own=0.7),at("torch-0",13,5,light=0.3,own=0.7),at("torch-0",12,11,light=0.3,own=0.7),at("lump-middle"+e+"-0",5,8,i=0),at("lump-middle"+e+"-1",16,11,i=1),at("lump-small"+e+"-0",4,10,i=2),at("lump-small"+e+"-1",16,8,i=3),at("furnace-lit-0",9,10,i=4),at("anvil-0",11,10,i=5)]; s.broken(th)
    lm=[(x*T+8,y*T+12,lz,7.5,1.0,0.80,0.56,power) for (x,y) in ((4,5),(13,5),(12,11))]+[(9*T+8,10*T+20,9,3.2,1.0,0.6,0.25,0.42)]
    return big(crop(paint(s,lm,CYL,th,[(x*T+8,y*T-1,30,(64,34,12),1.0) for (x,y) in ((4,5),(13,5),(12,11))],**q),box,s.M),S)
if __name__=="__main__":
    box=(2.0,1.2,15.6,12.6); a=label(sceneB(1,"stone",box),"Both together",36); b=label(sceneB(2,"earth",box),"Both together",36); Image.fromarray(np.concatenate([a,np.full((12,a.shape[1],3),12,np.uint8),b])).save('RELIEF/b1.png'); print(a.shape)
