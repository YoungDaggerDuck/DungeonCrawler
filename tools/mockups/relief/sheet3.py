# a sheet of three takes for the phone. sheet3.py is used as a module
import sys; sys.path.insert(0,'/tmp/probe/relief'); sys.path.insert(0,'/tmp/probe/rev')
from kinds import *
from sheets import grid
def three(out,specs,names,floor,box=(4.4,1.6,12.4,5.7),S=9,**kw):
    im=grid([[Image.fromarray(pic_(q,floor,box,S,**kw))] for q in specs],names=names,name=40); im.save(out); print(im.size)
