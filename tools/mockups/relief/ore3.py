import sys, copy; sys.path.insert(0,'RELIEF')
from ore1 import *
STRIP=["RRRRRRRRRRRRR"]*3+["RFFFFFFFFFFFR"]*4+["RRRRRRRRRRRRR"]*2
def strip(k=1,fl="stone",S=9,box=(1.0,1.2,10.0,4.2),lodge=True,M_=None):
    kw=soft(k); Scene.lodge=lodge; r=STRIP; o=np.zeros((len(r),len(r[0])),np.uint8); o[2,1:12]=1; kinds=np.array([[0 if c=='F' else 1 for c in v] for v in r],np.uint8); s=Stage(kinds=kinds,room=r,floor=fl,ore=o,R=8,F=20); s.metal=M_ or "copper2"; im=s.frame([TORCH(3,4),TORCH(8,4)],[],k=kw); return big(crop(im,box,s.M),S)
if __name__=="__main__":
    Image.fromarray(np.concatenate([strip(box=(1.0,1.3,6.4,3.8),S=9),np.full((8,int(5.4*16)*9,3),12,np.uint8),strip(box=(6.4,1.3,11.8,3.8),S=9)[:,:int(5.4*16)*9]])).save('ore3.png')
