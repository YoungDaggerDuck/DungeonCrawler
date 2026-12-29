import sys; sys.path.insert(0,'/tmp/probe/relief')
from ore4 import *
from ore3 import strip
if __name__=="__main__":
    S=8; w=int(6.2*16)*S; b=strip(box=(1.2,1.2,7.6,3.9),S=S,lodge=2)[:,:w]; c=strip(box=(5.4,1.2,11.8,3.9),S=S,lodge=2)[:,:w]
    Image.fromarray(np.concatenate([b,np.full((8,w,3),12,np.uint8),c])).save('ore6.png'); print(b.shape)
