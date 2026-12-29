from kinds import *
name,q,fl=sys.argv[1],globals()[sys.argv[2]],sys.argv[3]; box=(4.4,1.5,12.4,5.7); S=9
Image.fromarray(stack([was_(name,box,S),pic_(q,fl,box,S)])).save('k2.png')
