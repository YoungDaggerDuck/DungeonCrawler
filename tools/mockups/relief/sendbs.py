from sheet3 import *
box=(5.4,1.5,12.4,5.4); S=10
P_=lambda a: Image.fromarray(a)
rows=[[P_(was_('columns',box,S))],[P_(pic_(BAS,'g-ash',box,S))],[P_(was_('slate',box,S))],[P_(pic_(SLA,'g-slate',box,S))]]
im=grid(rows,names=["Basalt before","Basalt new","Slate before","Slate new"],name=42); im.save('/home/claude/out/m26/44-basalt-and-slate-new-shading.png'); print(im.size)
