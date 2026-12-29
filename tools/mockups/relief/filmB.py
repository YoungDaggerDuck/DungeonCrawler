import sys; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from both import *
from film3 import make3, shot3
from film import *
def shotB(s,f,rate=30,pace=3.0,power=0.94,lz=30,k=None,amb=(0.055,0.060,0.10),extra=()):
    clock=f/rate; gone=clock*pace; tx,ty,h=place(gone); x,y=round(tx*T),round(ty*T); step=int(gone*4)%8+1; fx,fy=AT[h]; lean={"East":"w","West":"e"}.get(h,""); fr=int(clock*12)%8; fk=1+0.035*np.sin(clock*13)+0.03*np.sin(clock*7.3+1)
    lm=[(x+fx*0.6,y-4,lz,7.5,1.0,0.80,0.56,power*fk)]+list(extra); im=paint(s,lm,s.cyl,s.set+[(f"bearer-{h}-{step}",x,y,dict(plain=1))],[(x+fx,y+fy-3,30,(70,38,14),1.0)],amb,dict(dict(low=0.8),**(k or {})))
    p=pic(f'flame-{fr}{lean}') or pic(f'flame-{fr}') or pic('flame-0'); a,ox,oy=p; X,Y=x+fx-ox,y+fy-oy+s.M; hh,ww=a.shape[:2]; b=s.base()[Y:Y+hh,X:X+ww]; on=(a[...,3]>127)&(b<=y); im[Y:Y+hh,X:X+ww][on]=a[...,:3][on]; return im
if __name__=="__main__":
    import subprocess, glob
    out=sys.argv[1]; which=sys.argv[2].split(','); S=4; n=311 if len(sys.argv)<4 else int(sys.argv[3]); s3=make3(); s1=make(); x0,y0,x1,y1=[int(v*T) for v in BOX]; w=(x1-x0)*S; h=(y1-y0)*S; gap=12; N=len(which); H=h*N+gap*(N-1); H+=H%2; NAME=dict(today="Today",first="First try",three="Real 3D light",both="Both together")
    def tag(t):
        i=Image.new("RGBA",(420,70)); d=ImageDraw.Draw(i); d.text((16,12),t,fill=(240,234,222,255),font=ImageFont.truetype(FONT,38),stroke_width=4,stroke_fill=(16,14,22,255)); return np.asarray(i).astype(F32)
    TG={k:tag(v) for k,v in NAME.items()}; p=subprocess.Popen(["ffmpeg","-y","-loglevel","error","-f","rawvideo","-pix_fmt","rgb24","-s",f"{w}x{H}","-r","30","-i","-","-c:v","libx264","-crf","17","-preset","medium","-pix_fmt","yuv420p","-movflags","+faststart",out],stdin=subprocess.PIPE)
    def put(o,y,L_): r=o[y:y+70,0:420].astype(F32); a=L_[...,3:]/255; o[y:y+70,0:420]=(r*(1-a)+L_[...,:3]*a).astype(np.uint8)
    for f in range(n):
        o=np.full((H,w,3),12,np.uint8)
        for k,q in enumerate(which):
            im=big(np.asarray(Image.open(f'/home/claude/dungeoncrawler/build/shots/light/now/{f:04d}.png').convert('RGB'))[y0:y1,x0:x1],S) if q=="today" else big(crop(shot(s1,f),BOX,s1.M),S) if q=="first" else big(crop((shotB if q=="both" else shot3)(s3,f),BOX,s3.M),S)
            y=k*(h+gap); im=im[:h]; o[y:y+im.shape[0]]=im; put(o,y,TG[q])
        p.stdin.write(o.tobytes())
    p.stdin.close(); p.wait(); print(n,w,H)
