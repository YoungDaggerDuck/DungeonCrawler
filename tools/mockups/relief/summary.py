# every wall block there is, on two sheets: what is in the game from the game, what was picked from the lab, all in the same plain light
import sys; sys.path.insert(0,'/tmp/probe/relief'); sys.path.insert(0,'/tmp/probe/rev')
from kinds import *
from sheets import font,BG,INK,DIM
from PIL import Image, ImageDraw
A='/home/claude/dungeoncrawler/build/shots/walls/'; SH='/home/claude/dungeoncrawler/build/shots/'; K=7; HI=3.8; BOX=(6.5,1.75,12.7,1.75+HI)
PL=dict(E=(1,1,1),V=(-0.22,0.52),reach=0)
def game(n,box=BOX,k=K): im=Image.open(A+f'plain-{n}.png').convert('RGB'); x0,y0,x1,y1=[int(round(v*16)) for v in box]; q=im.crop((x0,y0,x1,y1)); return q.resize((q.width*k,q.height*k),0)
def house(n,k=K): im=Image.open(A+f'built-{n}.png').convert('RGB'); q=im.crop((8,20,8+99,20+61)); q=im.crop((14,24,14+99,24+61)) ; return q.resize((q.width*k,q.height*k),0)
def lab(q,fl): y=0.5; b=(BOX[0],BOX[1]-0.5+0.0,BOX[2],BOX[3]-0.5+0.0); a=Image.fromarray(day_(q,fl,b,K,**PL)); return a
def cut(f,x,y,k=K): im=Image.open(SH+f).convert('RGB').crop((x,y,x+99,y+61)); return im.resize((99*k,61*k),0)
TAG={'in':("in the game",(122,190,120)),'up':("in the game, taller goes in next",(122,190,120)),'new':("your pick, goes in next",(236,178,84)),'go':("another round is coming",(236,178,84)),'not':("not in the world yet",(170,160,190))}
def sheet(out,cells,title):
    w=max(c[0].width for c in cells); h=max(c[0].height for c in cells); g=16; head=74; th=104; rows=(len(cells)+1)//2; W=Image.new('RGB',(w*2+g*3,head+rows*(h+th+g)+g),BG); d=ImageDraw.Draw(W); d.text((g+2,head/2+4),title,font=font(42),fill=INK,anchor='lm')
    for i,(im,name,where,tag) in enumerate(cells):
        x=g+(i%2)*(w+g); y=head+(i//2)*(h+th+g); d.text((x+2,y+22),name,font=font(34),fill=INK,anchor='lm'); d.text((x+2,y+58),where,font=font(25),fill=DIM,anchor='lm'); t,c=TAG[tag]; d.ellipse((x+3,y+80,x+17,y+94),fill=c); d.text((x+26,y+87),t,font=font(22),fill=c,anchor='lm'); W.paste(im,(x,y+th))
    W.save(out); print(W.size)
R=[(game("stone"),"Stone","the start area","new"),(game("dirt"),"Dirt","the start area","new")]
import kinds as Kd
R+=[(lab(Kd.A,'g-loam'),"Mossy rock","the moss land",'new'),(lab(Kd.CA,'g-ash'),"Dark rock","the ash land",'new'),(game('columns'),"Basalt","where moss and ash meet",'up'),(lab(Kd.RA,'g-rimstone'),"Rimstone","round the start area, and outermost layer",'go'),
 (game('slate'),"Slate","the layer inside rimstone",'up'),(game('deeprock'),"Deeprock","the innermost layer",'up'),(game('sandstone'),"Sandstone","round the oases",'up'),(lab(Kd.SB,'g-strand'),"Coast rock","beaches and grottos",'new'),
 (game('white-marble'),"White marble","marble halls",'up'),(game('rose-marble'),"Rose marble","marble halls",'up'),
 (lab(Kd.TA,'g-grass'),"Turf rock 1: earth","for the edge of meadows?",'not'),(lab(Kd.TB,'g-grass'),"Turf rock 2: cobbles","for groves and round ponds?",'not'),(lab(Kd.TC,'g-grass'),"Turf rock 3: blocks","for the sides of valleys?",'not'),(game('navy-marble'),"Navy marble","for a third marble hall, later",'not')]
ORE=(3.6,1.75,9.8,1.75+HI)
S2=[(game('stone',ORE),"Copper in the rock","in stone, mossy rock and dark rock",'new'),(game('slate-shells',ORE),"Slate with a shell","slate hollows",'up'),(game('slate-opal',ORE),"Slate with an opal shell","slate hollows, rare",'up'),(game('deeprock-crystals-2',ORE),"Deeprock with crystals","deeprock hollows, four colours",'up'),
 (cut('borders/whole-warmwater-1.png',322,298),"Spring stone","the warm lagoon; water falls from it",'in'),(house('temple'),"Temple wall","the overgrown temple",'in'),
 (house('castle'),"Castle wall","you build it",'in'),(house('timber'),"Timbered wall","you build it",'in'),(house('stonewood'),"Stonewood wall","you build it",'in'),(cut('tavern/plain.png',196,420),"Tavern wall","the Sleepy Mole",'in'),(cut('blushgrove/whole/day.png',150,318),"Cedar wall","the tea house",'in')]
if __name__=="__main__":
    O='/home/claude/out/m26/'; sheet(O+'41-every-wall-block-1-rock.png',R,"Every wall block, 1: rock"); sheet(O+'42-every-wall-block-2-special-and-built.png',S2,"Every wall block, 2: with something in it, and built")
