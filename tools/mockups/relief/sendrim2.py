from sheet3 import *
box=(4.4,1.6,12.4,5.7); S=9
old=Image.open('/home/claude/out/m26/37-rimstone-three-takes.png').crop((14,68,14+1152,68+594))
rows=[[old],[Image.fromarray(pic_(RA,'g-rimstone',box,S))],[Image.fromarray(pic_(RA3,'g-rimstone',box,S))]]
im=grid(rows,names=["Before: the 1 you liked something about","A   New: great drips, small ones about them","B   New: the same, more and smaller"],name=40); im.save('/home/claude/out/m26/43-rimstone-more-natural.png'); print(im.size)
