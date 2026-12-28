from kinds import *
qs=[globals()[n] for n in sys.argv[1].split(',')]; fl=sys.argv[2]; box=tuple(float(v) for v in sys.argv[3].split(',')); S=int(sys.argv[4]); Image.fromarray(stack([pic_(q,fl,box,S) for q in qs])).save('k2.png')
