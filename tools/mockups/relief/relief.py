import ctypes, sys, os, numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont
from scipy.special import erfinv
HERE='/tmp/probe/relief/'; L=ctypes.CDLL(HERE+'librelief.so'); T=16; F32=np.float32
class Front(ctypes.Structure): _fields_=[("kind",ctypes.c_int)]+[(n,ctypes.c_float) for n in ("pitch","tall","small","out","cut","tilt")]
class Block(ctypes.Structure): _fields_=[(n,ctypes.c_float) for n in 'pitch stray lean jag cleft shut side0 side1 turn cracks ledge chips tall foot boulders big0 big1 crust stones bank soft'.split()]
class Lumps(ctypes.Structure): _fields_=[(n,ctypes.c_float) for n in 'up down side tall lip wide high bevel joint stray pebbles clods face'.split()]
class Pill(ctypes.Structure): _fields_=[(n,ctypes.c_float) for n in 'wide high stray a b round edge joint tone upright tall crack cap pebbles drip foot'.split()]
class Bank(ctypes.Structure): _fields_=[(n,ctypes.c_float) for n in 'flute deep crust over stones roots crumbs tall bulge down sharp terrace'.split()]
class Clay(ctypes.Structure): _fields_=[(n,ctypes.c_float) for n in 'wide high out round stones roots soil tall rubble'.split()]
class KindS(ctypes.Structure): _fields_=[('gen',ctypes.c_int),('q',ctypes.c_float*24),('cover',ctypes.c_int),('c',ctypes.c_float*16)]
class Mass(ctypes.Structure): _fields_=[(n,ctypes.c_float) for n in 'pitch jag out0 out1 side0 side1 cleft closed ridge cracks ledge hangs cap stones clods rubble tall stray foot big brim'.split()]
P=lambda a: a.ctypes.data_as(ctypes.c_void_p); f_=ctypes.c_float
FONT='/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf'
def hexc(s): return np.array([[int(c[i:i+2],16) for i in (1,3,5)] for c in s.split()],F32)
def noise(w,h,c,seed):
    r=np.random.default_rng(seed); g=r.random((h//c+4,w//c+4)).astype(F32); return cv2.resize(g,((w//c+4)*c,(h//c+4)*c),interpolation=cv2.INTER_CUBIC)[:h,:w]
ROOM="""
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRFFFFFRRRRRR
RRRRFFFFFFFFFFFFRRRRR
RRRFFFFFFFFFFFFFFRRRR
RRRFFFFFFFFFFFFFFFRRR
RRFFFFFFRRRFFFFFFFRRR
RRFFFFFFRRRFFFFFFFFRR
RRFFFFFFFFFFFFFFFFFRR
RRRFFFFFFFFFFFRFFFFRR
RRRFFFFFFFFFFFFFFFRRR
RRRRFFFFFFFFFFFFFFRRR
RRRRRRFFFFFFFFFFRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR
RRRRRRRRRRRRRRRRRRRRR""".split()
# what a rock is made of: its stone in three shades, what is in it, and how its front is built
ROCK={
 1:dict(front=(3,13.0,0.52,0.22,4.6,0.86,0.09),mass=dict(pitch=12.5,jag=1.0,out0=2.8,out1=5.0,side0=2.2,side1=4.4,cleft=1.7,closed=0.22,ridge=0.26,cracks=0.72,ledge=1.5,hangs=0.22,cap=2.2,stones=0,clods=0,rubble=0.55,tall=2.6),alb=hexc("#4c4868 #56526f #615c79"),inn=hexc("#5f5a72 #6b667c #787287"),gap=np.array([0.24,0.24,0.31],F32)),
 2:dict(front=(3,5.6,0.0,0.30,3.4,0.80,0.2),mass=dict(pitch=11.0,jag=1.3,out0=2.2,out1=4.0,side0=2.6,side1=4.6,cleft=1.0,closed=0.84,ridge=0.34,cracks=0.85,ledge=1.3,hangs=0.25,cap=1.6,stones=0.34,clods=0.5,rubble=0.55,tall=2.0),
    alb=hexc("#6d4132 #774938 #825140"),inn=hexc("#6b655f #7a736c #88817a"),gap=np.array([0.26,0.20,0.17],F32)),
 3:dict(front=(1,14.5,0.62,0.30,5.0,0.80,0.10),moss=(4.2,0.62),alb=hexc("#3c4138 #454a3f #4e5447"),inn=hexc("#5f5a72 #6b667c #787287"),gap=np.array([0.24,0.26,0.24],F32)),
 4:dict(front=(3,0,0,0,0,0,0),mass=dict(pitch=8.0,jag=0.5,out0=3.0,out1=5.2,side0=2.6,side1=4.0,cleft=1.0,closed=0.55,ridge=0.10,cracks=0.22,ledge=1.2,hangs=0.1,cap=2.0,stones=0,clods=0,rubble=0.30,tall=2.8),alb=hexc("#33524f #3b5d5a #456a66"),inn=hexc("#5f5a72 #6b667c #787287"),gap=np.array([0.24,0.27,0.28],F32)),
 5:dict(front=(3,0,0,0,0,0,0),mass=dict(pitch=10.5,jag=0.5,out0=2.6,out1=5.4,side0=1.6,side1=3.4,cleft=1.5,closed=0.18,ridge=0.30,cracks=0.80,ledge=1.8,hangs=0.18,cap=2.4,stones=0,clods=0,rubble=0.62,tall=3.0),alb=hexc("#3b3f4b #444855 #4e5361"),inn=hexc("#5f5a72 #6b667c #787287"),gap=np.array([0.22,0.22,0.26],F32)),
}
MOSS_=hexc("#26401f #345426 #46702f #5f8f3b #7fae4c")
METALS=dict(copper=hexc("#54211a #8a3d26 #bb6236 #dd8a50 #f6b680 #fff0d0"),copper2=hexc("#4f1c16 #83321e #b4532c #d4713b #ec985e #ffe3c0"),tin=hexc("#3b3a58 #62648c #9093b8 #bcc2dc #e3e8f6 #ffffff"))
GREEN_=hexc("#2a5a50 #3f7f6e #62a88c #9ad6b6")
class Scene:
    metal="copper"; lodge=False
    def __init__(s,room=ROOM,floor="stone",kinds=None,ore=None,much=1.0,R=10,F=20,rim=3.4,M=16,seed=3):
        s.H,s.W=len(room),len(room[0]); s.wall=np.array([[0 if c=='F' else (2 if c=='E' else 1) for c in r] for r in room],np.uint8) if kinds is None else kinds; s.R,s.F,s.M=R,F,M; W,H=s.W,s.H; w,h=W*T,H*T+M; s.w,s.h=w,h
        A=cv2.copyMakeBorder(s.wall,2,2,2,2,cv2.BORDER_REPLICATE); fac=np.zeros_like(A,bool); fac[:-1]=(A[:-1]>0)&(A[1:]==0); pw,ph=(W+4)*T,(H+4)*T+M; sil=np.zeros((ph,pw),F32); top=np.zeros((ph,pw),F32)
        for y in range(H+4):
            for x in range(W+4):
                if not A[y,x]: continue
                X,Y=x*T,y*T+M; sil[max(0,Y-R):Y+T,X:X+T]=1; top[max(0,Y-R):(Y+T-F if fac[y,x] else Y+T-R),X:X+T]=1
        cut=(slice(2*T,2*T+h),slice(2*T,2*T+w))
        def deep(m,sg): c=np.clip(cv2.GaussianBlur(m,(0,0),sg,borderType=cv2.BORDER_REPLICATE),1e-4,1-1e-4); return np.ascontiguousarray((sg*np.sqrt(2)*erfinv(2*c-1)).astype(F32)[cut])
        s.sil=deep(sil,2.3); s.top=deep(top,1.7); sway=1.5*(noise(w,h,9,seed)-0.5)*2*0.8+0.8*(noise(w,h,4,seed+1)-0.5)*2*0.7
        s.back=(s.sil-(0.55+sway)).astype(F32); K=max(s.wall.max(),max(ROCK))+1; fr=(Front*K)(); ms=(Mass*K)(); cs=(Clay*K)(); bs=(Bank*K)(); ps=(Pill*K)(); lu=(Lumps*K)(); bl=(Block*K)() 
        for k,v in ROCK.items():
            fr[k]=Front(*[v["front"][0]]+[float(q) for q in v["front"][1:]])
            if "mass" in v: ms[k]=Mass(**dict(dict(stray=0.33,foot=0,big=1.0,brim=0),**v["mass"]))
            if "clay" in v: cs[k]=Clay(**v["clay"])
            if "bank" in v: bs[k]=Bank(**v["bank"])
            if "pill" in v: ps[k]=Pill(**v["pill"])
            if "lumps" in v: lu[k]=Lumps(**v["lumps"])
            if "block" in v: bl[k]=Block(**v["block"])
        s.part=np.zeros((h,w),np.uint8); s.kind=np.zeros((h,w),np.uint8); s.z,s.gx,s.gy,s.tone,s.vrow=[np.zeros((h,w),F32) for _ in range(5)]; s.id=np.zeros((h,w),np.int32)
        L.set_kind.argtypes=[ctypes.c_int,ctypes.c_void_p]
        for k,v in ROCK.items():
            q_=v.get('q',[]); c_=v.get('cover',[]); ks_=KindS(v.get('gen',0),(ctypes.c_float*24)(*q_),1 if c_ else 0,(ctypes.c_float*16)(*c_)); L.set_kind(k,ctypes.byref(ks_))
        s.mat=np.zeros((h,w),np.uint8); L.set_mat.argtypes=[ctypes.c_void_p]; L.set_mat(P(s.mat) if any('fams' in v for v in ROCK.values()) else None)
        L.shape(W,H,P(s.wall),M,R,F,P(s.back),P(s.top),fr,ms,cs,bs,ps,lu,bl,f_(rim),P(s.part),P(s.kind),P(s.z),P(s.gx),P(s.gy),P(s.id),P(s.tone),P(s.vrow))
        for k_,v_ in ROCK.items():
            if "moss" in v_: L.moss(W,H,P(s.wall),M,F,P(s.top),ctypes.c_uint32(1<<k_),f_(v_["moss"][0]),f_(v_["moss"][1]),P(s.part),P(s.kind),P(s.z),P(s.gx),P(s.gy),P(s.id),P(s.tone),P(s.vrow))
        L.set_mat(None); s.dim=np.ones((h,w),F32); L.set_dim.argtypes=[ctypes.c_void_p]
        for k_,v_ in ROCK.items():
            if 'basalt' in v_: L.set_mat(P(s.mat)); L.set_dim(P(s.dim)); bq_=np.array(v_['basalt'],F32); L.basalt(W,H,P(s.wall),M,F,k_,P(bq_),P(s.top),P(s.part),P(s.kind),P(s.z),P(s.gx),P(s.gy),P(s.id),P(s.tone),P(s.vrow)); L.set_mat(None); L.set_dim(None)
        if any('cover' in v for v in ROCK.values()): L.cover(W,H,P(s.wall),M,F,P(s.top),P(s.part),P(s.kind),P(s.z),P(s.gx),P(s.gy),P(s.id),P(s.tone),P(s.vrow))
        if ore is not None: s.ore=np.ascontiguousarray(ore.astype(np.uint8)); (L.grooved if s.lodge==2 else L.lodged if s.lodge else L.metal)(*([W,H,P(s.wall),P(s.ore),M,R,F,P(s.top)]+([ms] if s.lodge==2 else [] if s.lodge else [P(s.back)])+[f_(much)]),P(s.part),P(s.kind),P(s.z),P(s.gx),P(s.gy),P(s.id),P(s.tone),P(s.vrow))
        f_m=(s.part==1)|(s.part==4)|(s.part==5); s.over=np.zeros((h,w),np.int32); s.before=np.full((h,w),99,F32)
        for y_ in range(h-2,-1,-1): s.over[y_]=np.where(f_m[y_]&f_m[y_+1],s.over[y_+1]+1,0)
        ft_=f_m&(s.over<2)
        for dy_ in range(1,10):
            for dx_ in range(-5,6):
                d_=float(np.hypot(dx_,dy_)); q_=np.zeros((h,w),bool); x0_,x1_=max(0,dx_),min(w,w+dx_); q_[dy_:,x0_:x1_]=ft_[:h-dy_,x0_-dx_:x1_-dx_]; s.before=np.where(q_,np.minimum(s.before,d_),s.before)
        s.shut=np.zeros((h,w),F32); L.close_(w,h,P(s.part),P(s.z),P(s.shut)); s.rim=rim
        s.floor=s.floors(floor)
    def floors(s,name):
        big=np.asarray(Image.open(HERE+f'floors/floor-{name}/ground.png').convert('RGB')).astype(F32) if isinstance(name,str) else name
        return cv2.copyMakeBorder(big,s.M-8,64,0,0,cv2.BORDER_REFLECT)[:s.h,:s.w].copy()
    def lit(s,lamps,ambient=(0.085,0.085,0.125),k=None,things=(),day=None):
        k=dict(dict(A=0.26,B=1.12,elev=0.42,top=0.62,floor=0.09,ao=0.80,bounce=0.34),**(k or {})); w,h=s.w,s.h; yy,xx=np.mgrid[0:h,0:w].astype(F32); gy_=yy-s.M+0.5; gx_=xx+0.5
        ty=np.clip(((gy_)//T).astype(int),0,s.H-1); tx=np.clip((gx_//T).astype(int),0,s.W-1); open_=(s.wall[ty,tx]==0); sx=np.where(open_,gx_,-9999).astype(F32); sy=np.where(open_,gy_,-9999).astype(F32)
        E=np.zeros((h,w,3),F32); V=np.zeros((h,w,2),F32); lp=np.array(lamps,F32)
        G_=k.get("grid",0)
        if G_ and len(lp):   # worked out at points G_ pixels apart, and between them by what is nearest: the open ones alone
            gh,gw=h//G_,w//G_; cx=(np.arange(gw)*G_+G_/2).astype(F32); cy=(np.arange(gh)*G_+G_/2-s.M).astype(F32); X_,Y_=np.meshgrid(cx,cy); op=s.wall[np.clip((Y_//T).astype(int),0,s.H-1),np.clip((X_//T).astype(int),0,s.W-1)]==0; X_=np.where(op,X_,-9999).astype(F32); e_=np.zeros((gh,gw,3),F32); v_=np.zeros((gh,gw,2),F32); L.light(s.W,s.H,P(s.wall),gw,gh,P(np.ascontiguousarray(X_)),P(np.ascontiguousarray(Y_.astype(F32))),len(lp),P(lp),P(e_),P(v_)); o_=op.astype(F32); M_=np.float32([[G_,0,(G_-1)/2],[0,G_,(G_-1)/2]]); up=lambda a: cv2.warpAffine(a,M_,(w,h),flags=cv2.INTER_LINEAR,borderMode=cv2.BORDER_REPLICATE); den=up(o_)+1e-3; E=up(e_*o_[...,None])/den[...,None]; V=up(v_*o_[...,None])/den[...,None]; E[~open_]=0; V[~open_]=0
        elif len(lp): L.light(s.W,s.H,P(s.wall),w,h,P(sx),P(sy),len(lp),P(lp),P(E),P(V))
        
        if day is not None:
            dE,dV,reach=day; E+=np.array(dE,F32); V[...]=np.array(dV,F32); sh_=np.zeros((h,w),bool); ux0,uy0=np.array(dV)/np.hypot(*dV)
            for q_ in np.arange(1.0,reach,1.0):   # a step at a time toward the sun: rock there throws its shadow here
                X_=np.clip((gx_+ux0*q_)//T,0,s.W-1).astype(int); Y_=np.clip((gy_+uy0*q_)//T,0,s.H-1).astype(int); sh_|=(s.wall[Y_,X_]>0)
            sh_&=open_; soft_=cv2.GaussianBlur(sh_.astype(F32),(0,0),0.8); E*=(1-soft_[...,None]*np.array([0.46,0.40,0.28],F32))
        m=open_.astype(F32); g=lambda a,sg: cv2.GaussianBlur(a,(0,0),sg)
        Eb=g(E,26)/(g(m,26)+0.15)[...,None]; mm=g(m,4.5)+1e-3; Ex=g(E*m[...,None],4.5)/mm[...,None]; Vx=g(V*m[...,None],4.5)/mm[...,None]; Ex=np.where(open_[...,None],0.6*E+0.4*Ex,Ex); Vx=np.where(open_[...,None],V,Vx); amb=np.array(ambient,F32); Et=Ex+k["bounce"]*Eb+amb
        s.last=dict(Et=Et,Vx=Vx,Ex=Ex)
        # where a wall's light is taken from: the floor before a front; the floor beside the edge a top shows
        X,Y=xx.copy(),yy.copy(); fr=(s.part==1)|(s.part==4)|(s.part==5); foot=np.zeros((h,w),F32); foot[fr]=(s.F-s.vrow[fr])+5; Y[fr]=yy[fr]+foot[fr]
        dy_,dx_=np.gradient(g(s.top,1.2)); n_=np.sqrt(dx_**2+dy_**2)+1e-4; tp=(s.part==2)|(s.part==3); near=np.clip(s.top,0,12)+6; X[tp]=(xx-dx_/n_*near)[tp]; Y[tp]=(yy-dy_/n_*near)[tp]
        down=tp&((dy_/n_)<-0.6); Y[down]=yy[down]+np.clip(s.top,0,12)[down]+s.F+5
        smp=lambda a: cv2.remap(a,X,Y,cv2.INTER_LINEAR,borderMode=cv2.BORDER_REPLICATE); Es=smp(Et); Vs=smp(Vx)
        D=np.sqrt((Vs**2).sum(-1)); ux,uy=Vs[...,0]/(D+1e-4),Vs[...,1]/(D+1e-4); ce=np.sqrt(1-k["elev"]**2); nrm=np.sqrt(s.gx**2+s.gy**2+1)
        up=(-s.gy+0.30)/nrm; so=1/nrm; ea=s.gx/nrm; lam=np.clip(ea*ux*ce+so*uy*ce+up*k["elev"],0,None); own=np.clip(-0.42*ea+0.52*so+0.74*up,0,None); rel=k["A"]*(0.35+0.95*own)+k["B"]*(D*lam+(1-D)*(0.55*so+0.45*np.clip(up,0,1)))
        lamt=np.clip(s.gx/nrm*ux*ce+s.gy/nrm*uy*ce+1/nrm*k["elev"],0,None); tilt=np.sqrt(s.gx**2+s.gy**2); relt=(np.select([tilt>1.4,tilt>0.5],[1.12,0.82],0.55) if not k.get('topk') else np.select([tilt>1.4,tilt>0.5],[1.18,0.96],np.where(s.top<4.6,0.80,0.62)))*(k["A"]+k["B"]*(D*lamt+(1-D)*0.40)); rel=np.where(tp,relt,rel)
        zz=np.where(fr,s.z,0); bl=cv2.GaussianBlur(zz,(0,0),1.3); wear=np.clip((zz-bl)*0.16,-0.10,0.20); wear[~fr]=0; rel=rel*(1+wear*k.get('wear',1.0))
        bo_=(s.id>0)&((s.id&(1<<28))>0)&(s.id<(1<<29)); rel*=1-np.where(bo_,0.35,k["ao"])*np.clip(s.shut*1.25-0.05,0,1)**0.9; rel=np.where(bo_,np.where(s.id<0,1.0,1.0)*np.clip(rel,0.34,1.20),rel)
        if k.get('foot'):   # a front lies in its own shade toward its foot, more and more, in steps
            q_=s.over+1.6*(noise(w,h,5,91)-0.5)*2; sh_f=np.select([q_<1,q_<3,q_<5.5,q_<8.5],k['foot'],1.0); bo_=(s.id>0)&((s.id&(1<<28))>0)&(s.id<(1<<29)); sh_f=np.where(fr&~bo_,sh_f,1.0); g_=k.get('contrast',1.0); rel=np.where(fr,np.clip(rel,0,None)**g_,rel); rel=np.where(fr,(rel+k.get('lift',0.0)*np.clip(k.get('about',0.9)-rel,0,None))*k.get('front',1.0)*sh_f,rel*sh_f)
        ok_=(s.id>0)&(s.id<(1<<29)); rel=np.where(ok_&((s.id&(1<<26))>0),rel*0.74,rel)
        # flat steps, as a hand would put them
        st_=k.get('step',0.085); rel=np.round(rel/st_)*st_
        out=np.zeros((h,w,3),F32); r3=np.where(rel[...,None]<1,1+(np.array([0.90,0.95,1.16],F32)-1)*np.clip(1-rel[...,None],0,1),1+(np.array([1.06,1.0,0.90],F32)-1)*np.clip(rel[...,None]-1,0,1)*1.5)
        for kd,q in ROCK.items():
            on=(s.kind==kd)&(fr|(s.part==2)); tn=s.tone%4.0; t=np.clip((tn*3).astype(int),0,2); a=q["alb"][t]
            if "soil" in q: a=np.where(((s.tone>=4)&(s.tone<8))[...,None],q["soil"][t],a); a=np.where((s.tone>=8.5)[...,None],q["root"][0],a)
            if 'fams' in q:
                hf_=((s.id.astype(np.int64)*2654435761)%1000)/1000.0; fm_=np.where(s.part==2,np.select([hf_<0.68,hf_<0.86,hf_<0.96],[0,1,2],3),np.clip(s.mat.astype(int)-2,0,3))
                for j_ in range(4): a=np.where((fm_==j_)[...,None],q['fams'][j_][t],a)
            a=np.where((s.id<0)[...,None],q["inn"][t],a); gap=(s.z<0.3)&on; c=a*rel[...,None]*r3; c=np.where(gap[...,None],a*q["gap"]*0.9,c); out[on]=c[on]
        if k.get('slabs'):
            flat_=(s.part==2)&(s.top>=1.3)&(s.id!=(1<<29))
            for kd,q in ROCK.items():
                on=flat_&(s.kind==kd); t=np.clip(((s.tone%4.0)*3).astype(int),0,2); a=q.get('topalb',q['alb'])[t]
                if 'fams' in q:
                    hf_=((s.id.astype(np.int64)*2654435761)%1000)/1000.0; fm_=np.select([hf_<0.68,hf_<0.86,hf_<0.96],[0,1,2],3)
                    for j_ in range(4): a=np.where((fm_==j_)[...,None],q['fams'][j_][t],a)
                a=a*np.array([1.15,1.20,1.26],F32)*np.where(s.z<0.3,0.62,1.0)[...,None]; out[on]=a[on]
        for kd,q in ROCK.items():
            if 'flat' in q: on=(s.kind==kd)&(s.mat==1); out[on]=q['flat'][np.clip(np.round(s.tone).astype(int),0,len(q['flat'])-1)][on]
        if s.dim.min()<1: out*=s.dim[...,None]
        cov_=np.zeros((h,w),bool)
        for kd,q in ROCK.items():
            on=(s.kind==kd)&(fr|(s.part==2)); t=np.clip(((s.tone%4.0)*3).astype(int),0,2)
            if 'fill' in q: mu=0.72*noise(w,h,38,77)+0.28*noise(w,h,15,78)-q.get('fillfrom',0.50); jj=(s.kind==kd)&fr&(s.z<0.3)&(mu>0); lv=np.clip(np.round(0.8+1.6*np.minimum(1,mu/0.05)+1.6*(noise(w,h,3,79)-0.5)),0,len(q['fill'])-1).astype(int); out[jj]=q['fill'][lv][jj]
            if 'crust' in q: cr_=on&ok_&((s.id&(1<<25))>0)&(s.z>=0.3); c=q['crust'][t]*rel[...,None]*r3; out[cr_]=c[cr_]
            if 'rim' in q: rm_=on&(((s.part==2)&(s.top<1.3))|(fr&(s.gy<-0.9)))&(s.id!=(1<<29))&(s.z>=0.3)&~(ok_&((s.id&(3<<25))>0)); c=q['rim'][np.clip(np.round(rel/0.34-0.8-0.9*(s.part==2)).astype(int),0,len(q['rim'])-1)]; out[rm_]=c[rm_]
            if 'lip' in q: lp_=on&ok_&((s.id&(1<<27))>0); c=q['lip'][np.clip(np.round(rel/0.36-0.6).astype(int),0,len(q['lip'])-1)]; out[lp_]=c[lp_]
            if 'cov' in q: cv_=on&(s.id==(1<<29)); cov_|=cv_; c=q['cov'][np.clip(np.round(rel/q.get('covstep',0.30)+q.get('covvar',0.9)*(s.tone-0.5)-q.get('covlow',0.3)).astype(int),0,len(q['cov'])-1)]; out[cv_]=c[cv_]
        if ROCK.get(4,{}).get('filled') and (s.kind==4).any():   # joints that have grown shut with what dripping water leaves
            pale=hexc('#2c4e58 #41706f #669488 #97b99f #c4d8b6 #e6eecf'); mu=0.72*noise(w,h,38,77)+0.28*noise(w,h,15,78)-0.52; jj=(s.kind==4)&fr&(s.z<0.3)&(mu>0); lv=np.clip(np.round(1.2+1.7*np.minimum(1,mu/0.05)+1.8*(noise(w,h,3,79)-0.5)),1,4).astype(int); out[jj]=(pale[lv]*0.86)[jj]
        bk=s.part==5
        if bk.any(): fb=cv2.GaussianBlur(s.floor,(0,0),6); step_=np.where(s.gy<-0.8,1.04,np.where(s.over<2,0.74,0.88))*(1+0.06*(s.tone-0.5)*2); out[bk]=(fb*step_[...,None])[bk]
        ms_=(s.id==(1<<29))&~cov_
        if ms_.any(): c=MOSS_[np.clip(np.round(rel/0.34+1.4*(s.tone-0.5)).astype(int),0,4)]; out[ms_]=c[ms_]
        mt=(s.id>=(1<<30))&(fr|(s.part==2))
        if mt.any():
            met=METALS[s.metal]; grn=(s.id&1).astype(bool); ow=np.where(tp,np.clip(-0.45*s.gx/nrm-0.35*s.gy/nrm+0.80/nrm,0,None),np.clip(-0.42*ea+0.60*so+0.66*up,0,None)); lm=0.66*(D*(lamt*tp+lam*fr)+(1-D)*ow)+0.34*ow; lm*=1-(0.12 if s.lodge else 0.45)*np.clip(s.shut*1.3-0.05,0,1); i0=np.digitize(lm,(0.36,0.56,0.74,0.88,0.965)); i0=np.clip(np.select([(s.id&2)>0,(s.id&4)>0,(s.id&16)>0],[1,3,3],2)+np.digitize(lm,(0.30,0.93))-1,0,4) if s.lodge else i0; i0=np.where(((s.id&8)>0)&s.lodge,5,i0); c=met[i0]; g_=GREEN_[np.digitize(lm,(0.45,0.70,0.90))]; c=np.where(grn[...,None],g_,c); out[mt]=c[mt]
        # the dark within
        dk=s.part==3; inn=s.top-s.rim+1.2; g3=np.clip(1-inn/3.6,0,1); g3=np.round(g3*4)/4; base=np.array([26,24,34],F32); out[dk]=(base*g3[...,None]*0.7)[dk]
        # the floor: what is drawn on it stands out or lies deeper by how light it is; and the shade round what stands
        fl=s.part==0; lum=s.floor@np.array([.3,.59,.11],F32); hy,hx=np.gradient(g(lum,0.6)); fr_=1-k["floor"]*(hx*Vx[...,0]+hy*Vx[...,1])/9.0; fr_=np.clip(fr_,0.78,1.22)
        # where a wall meets the floor, a thin line of shade: at its foot, a little at its sides, none behind it. Nothing else darkens the floor but the light itself.
        d=-s.sil; gy1,gx1=np.gradient(g(s.sil,1.0)); n1=np.sqrt(gx1**2+gy1**2)+1e-4; face=-gy1/n1; at_foot=np.interp(d,[0,1,2,3.2],[0.52,0.68,0.90,1.0]); at_side=np.interp(d,[0,1,2],[0.72,0.92,1.0]); a=np.where(face>0.6,at_foot,np.where(face>-0.6,at_side,1.0)).astype(F32); a=np.round(a*12)/12; sh=0
        if k.get('ground'):
            q_=s.before+1.1*(noise(w,h,5,92)-0.5)*2; a=np.select([q_<1.5,q_<2.8,q_<4.6,q_<6.8],k['ground'],1.0).astype(F32); a=np.where((face<0.6)&(face>-0.6)&(d<1.2),np.minimum(a,k.get('side',0.80)),a)
        if len(things):
            from things import shadows; sh=shadows(s,things,Vx)
        out[fl]=(s.floor*(fr_*a*(1-sh))[...,None])[fl]
        if k.get('chips'):
            r_=np.random.default_rng(5); nm={}
            for n_ in range(int(k['chips']*w/16*8)):
                x_,y_=int(r_.integers(3,w-6)),int(r_.integers(3,h-4)); b_=s.before[y_,x_]; kk=int(s.kind[max(0,y_-10):y_,x_].max()) if y_>10 else 0
                if not fl[y_,x_] or not 2.2<b_<9.5 or r_.random()>1.15-b_/9 or kk==0: continue
                ww=int(r_.integers(2,5)) if b_<6 else 2; hh=2 if ww>2 else 1; q_=ROCK[kk]; c_=q_['alb'][int(r_.integers(0,3))]*k.get('chip',1.05)
                for j_ in range(hh+1):
                    for i_ in range(ww):
                        if (hh==2 and j_==0 and i_ in (0,ww-1) and r_.random()<0.6) or not fl[y_+j_,x_+i_]: continue
                        out[y_+j_,x_+i_]=s.floor[y_+j_,x_+i_]*0.62 if j_==hh else c_*(1.22 if j_==0 else 0.90)
        Efl=np.where(fl[...,None],Et,Es)
        if k.get('paint') is not None: out=k['paint'].astype(F32)
        v=out*Efl/255; v=np.where(v>0.5,0.5+0.5*(1-np.exp(-(v-0.5)/0.5)),v) if k.get('knee',1) else np.minimum(v,1.0); return np.clip(v*255,0,255)
def big(im,S): return cv2.resize(im.astype(np.uint8),None,fx=S,fy=S,interpolation=cv2.INTER_NEAREST)
def crop(im,box,M): x0,y0,x1,y1=box; return im[int(y0*T)+M:int(y1*T)+M,int(x0*T):int(x1*T)]
def label(im,t,size=34): i=Image.fromarray(im); d=ImageDraw.Draw(i); d.text((14,10),t,fill=(240,234,222),font=ImageFont.truetype(FONT,size),stroke_width=4,stroke_fill=(16,14,22)); return np.asarray(i)
TORCH=lambda x,y,p=0.80,r=7.5: (x*T+8,y*T+8,r,1.0,0.80,0.56,p)
