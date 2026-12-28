#!/usr/bin/env python3
"""
Ore in the rock's own blocks (the owner, 28 December 2026: "I think I like it in the Blocks! But we have to model it better visually ... Maybe smaller nubs? More lodged into it and less poking out? Give me 5 options"). The cave of ores.py, the game's own walls, five ways:

    one     small nubs close together, each in a hollow of its own
    two     nuggets wedged in the joints between the rock's stones, long the way the joint runs
    three   metal run into the joints, thicker where three of them meet
    four    cut flush with the stone, in two planes, the joints running on across
    five    the rock broken up in small stones, some of them metal

What holds for all of them: metal never lies *over* a joint of the rock nor over the edge of its top, or it looks glued on: it is in the stones or in the joints. The rock's lip shades its upper left side and is lit on the other. What lies at the brim of a block goes over it, and is brightest there.
On copper there is green in the hollows (what time puts on it) and now and then a tear of it down the front.

    python3 -W ignore tools/mockups/oreblocks.py out.png close|cave|strip [ways ...]
"""

import os
import sys

ARGS = sys.argv[1:]; sys.argv = [sys.argv[0], "none"]; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import cv2  # noqa: E402
import numpy as np  # noqa: E402
import ores as O  # noqa: E402
from ores import A, F, H, field, pieces, number, shifted as sh  # noqa: E402

# Copper and tin from their shade to the light on them, and the green.
CU = A("#3a1a1c", "#6a2f26", "#9c4a31", "#c86d42", "#e99a62", "#ffcf9c", "#fff3da")
SN = A("#333a52", "#586683", "#8a9ab6", "#bac9dc", "#dfe9f3", "#f7fbff", "#ffffff")
PATINA = A("#14292a", "#1f4642", "#2f6a5c", "#4a8d77", "#6fae92", "#8abfa3", "#9ccbb1")
RAMP = dict(copper=CU, tin=SN)


class Ore(O.Cave):
    """A cave with ore in its rock. A way writes `M` (which pixels are metal), `T` (how light they are, 0 to 6) and `K` (what the rock round them is multiplied by); `done` lays it all on the picture."""

    def begun(self):
        """Where the rock has its joints, its brim (the last row of a top) and its foot; how far into the dark its top is seen."""
        z = lambda v=0.0: np.full((self.H, self.W), v, F); self.M, self.T, self.K = np.zeros((self.H, self.W), bool), z(3), z(1)
        self.up = self.wall & ~self.face; self.X_, self.Y_ = self.X + 0.5, self.Y + 0.5; lum = self.img @ np.array([.3, .59, .11], F); self.lum = lum
        self.fade = np.where(self.up, np.clip(1.25 * self.sees, 0, 1) ** 0.85 * (self.sees > 0.16), 1.0)
        med = cv2.medianBlur(np.clip(lum, 0, 255).astype(np.uint8), 5).astype(F); ox, oy = self.at0; here = self.area({(x, y) for y in range(oy, min(self.th, oy + O.HIGH)) for x in range(ox, min(self.tw, ox + O.WIDE))}) & self.face & (np.mod(self.yy, 16) < 13) & (np.mod(self.yy, 16) > 0) & (lum > 5); lo, mid_ = lum[here].min(), np.median(lum[here]); self.joint = self.wall & np.where(self.face, (lum < lo + 5) | (lum > 1.7 * mid_), (lum < 0.88 * med) & (med > 0.42 * mid_)); row = np.mod(self.yy, 16); self.joint &= ~(self.face & (row < 5)); self.edge = (self.up & sh(self.face, 0, -1)) | (self.face & (row >= 14)); self.free = self.wall & ~self.joint & ~self.edge
        row = np.mod(self.yy, 16); self.brim = self.up & sh(self.face, 0, -1); self.foot = self.face & (row >= 14); self.free = self.wall & ~self.joint & ~self.brim & ~self.foot; self.edge = self.foot; self.near = cv2.GaussianBlur(self.joint.astype(F), (0, 0), 1.5)
        own = self.area(self.ore); up8 = np.vstack([own[8:], own[-8:]]); self.own_ = ((own & self.face) | (up8 & self.up)) & ~self.foot

    def tiles_(self): return sorted(self.ore)
    def faced(self, x, y): return not self.isrock(x, y + 1)
    def q(self, a, b, k): return float(H(np.float32(a), np.float32(b), 300 + k))

    def shade(self, M):
        """Where the rock's lip shades it: the upper and left pixels of each piece."""
        n, w = M & ~sh(M, 0, 1), M & ~sh(M, 1, 0); s, e = M & ~sh(M, 0, -1), M & ~sh(M, -1, 0); return n, w, s, e

    def tidy(self, M, least=4):
        n, lab, st, _ = cv2.connectedComponentsWithStats(M.astype(np.uint8), connectivity=4); ok = st[:, 4] >= least; ok[0] = False; return ok[lab]

    def lie(self):
        """Which way the joints of the rock run, at every pixel of them."""
        g = cv2.GaussianBlur(self.joint.astype(F), (0, 0), 0.9); gx, gy = cv2.Sobel(g, cv2.CV_32F, 1, 0), cv2.Sobel(g, cv2.CV_32F, 0, 1); a, b, c = [cv2.GaussianBlur(v, (0, 0), 1.6) for v in (gx * gx, gy * gy, gx * gy)]; return 0.5 * np.arctan2(2 * c, a - b) + np.pi / 2

    K_ = {"#": 0.24, "x": 0.50, "-": 0.74, "+": 1.30}

    def stamp(self, art, X, Y, surf, over=False, worst=99):
        """A small drawing on a surface of the block, its upper left pixel at (X, Y). `over`: also over the joints of the rock. False if more than `worst` of it would be lost."""
        ok = surf & ~self.edge if over else surf & ~self.edge & ~self.joint; lost = sum(1 for j, r in enumerate(art) for i, c in enumerate(r) if c.isdigit() and not ok[Y + j, X + i])
        if lost > worst: return False
        for j, r in enumerate(art):
            for i, c in enumerate(r):
                if c == "." or not surf[Y + j, X + i] or self.edge[Y + j, X + i]: continue
                if c.isdigit():
                    if ok[Y + j, X + i] and not self.M[Y + j, X + i]: self.M[Y + j, X + i] = True; self.T[Y + j, X + i] = int(c)
                elif not self.M[Y + j, X + i]: self.K[Y + j, X + i] = self.K_[c]
        return True

    def down(self):
        m = RAMP[self.metal]; f = self.fade; img = self.img
        img[:] = np.where(self.M[..., None], img, np.minimum(255, img * self.K[..., None]))
        T = np.clip(np.round(self.T), 0, 6).astype(int); c = m[T]; k = np.where(self.face, 0.94, np.where(self.brim, 1.12, 1.0)) * f; tint = np.stack([k, k * (0.92 + 0.08 * f), k * (0.88 + 0.12 * f)], 2); img[self.M] = np.minimum(255, c * tint)[self.M]

    def done(self, lip=1.22, gap=0.74, left=False):
        """The rock's lips round all of it; and where metal goes over the brim of the block, the brim is metal, and bright."""
        M = self.M; over = self.brim & sh(M, 0, 1) & sh(M, 0, -1); self.M = M = (M & ~self.brim) | over; self.T = np.where(over, 5, self.T); self.T = np.where(M & self.up & ~over, self.T + 0.0, self.T); out = ~M & self.wall & ~self.joint & ~self.brim & ~self.foot; k = out & (sh(M, 0, 1) | sh(M, 1, 0)); self.K[k] = np.maximum(self.K[k], lip); k = ~M & self.wall & ~self.brim & ~self.foot & (sh(M, 0, -1) | (left & sh(M, -1, 0))); self.K[k] = np.minimum(self.K[k], gap); self.down(); self.aged()

    def aged(self, much=0.40):
        """What time puts on copper: green, in the hollows beside it, and here and there a tear of it down the front."""
        if self.metal != "copper": return
        M = self.M; ring = (cv2.dilate(M.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0) & ~M & self.wall & ~self.brim & ~self.foot; low = ring & (sh(M, 0, 1) | sh(M, 1, 0) | sh(M, 1, 1)); f = field(self.X, self.Y, 2.6, 5901); G = ring & (f > 1 - much) & (low | self.joint | (self.K < 0.9)); T = np.where(low, 2, 1); T = np.where(H(self.X, self.Y, 5902) > 0.72, T + 1, T); c = PATINA[np.clip(T, 0, 6)] * np.where(self.face, 0.92, 1.0)[..., None] * self.fade[..., None]; self.img[G] = c[G]; self.G = G
        for (b, a) in np.argwhere(self.face & sh(M, 0, 1) & ~M & (H(self.X, self.Y, 5903) > 0.80)):
            for j in range(1 + int(3 * float(H(np.float32(a), np.float32(b), 5904)))):
                if self.face[b + j, a] and not M[b + j, a] and not self.foot[b + j, a] and (b + j) % 16 > 1: self.img[b + j, a] = self.img[b + j, a] * (0.45 + 0.14 * j) + PATINA[3] * (0.55 - 0.14 * j)

    # ---- the five

    D1 = [[".....33...", "..3.3452..", "342.2431.3", "231..21.32", "..233..221", ".34532....", ".24421.34.", "..221..21."], ["..233.....", ".34532.34.", ".24421.221", "3.221.3...", "21..33.342", "...3452.21", "...2431...", "....21...."], ["34....233.", "221.234532", "..3..24421", ".342..221.", "3431.33...", ".21.3452..", "....2321..", ".....1...."], ["...34..33.", ".3.21.3452", "343...2431", "232.33.21.", ".1.3453...", "34.24421.3", "21..221.32", "........21"]]
    D2 = [["..233...34", ".34532.221", "..2221.3..", "34...34.21", "21..2321.."], ["34..233...", "21.34532.3", ".3..2221.2", "342.....34", ".21.34..21"], [".33...34..", "3452.2221.", "2221.3..34", "..33.21.21", ".2321....."]]

    def nest_(self, art, X, Y, surf):
        self.stamp(art, X, Y, surf & ~self.brim, True)

    def one(self):
        self.begun()
        for (x, y) in self.tiles_():
            fc = self.faced(x, y); X, Y = x * 16, y * 16; q = lambda k: self.q(x, y, 40 + k); pick = lambda L_, k: L_[int(q(k) * len(L_)) % len(L_)]
            if fc: self.nest_(pick(self.D1, 1), int(X + 1.5 + 4 * q(2)), int(Y + 2.0 + 3.6 * q(3)), self.face); self.nest_(pick(self.D2, 4), int(X + 1.5 + 4 * q(5)), Y - 6, self.up)
            else: self.nest_(pick(self.D1, 6), int(X + 1.5 + 4 * q(7)), int(Y - 6 + 5 * q(8)), self.up); self.stamp(["34", "21"], int(X + 1 + 12 * q(9)), Y + 5, self.up); self.stamp(["342", ".21"], int(X + 1 + 11 * q(10)), Y - 7, self.up)
        M = self.M; mid = ~M & self.wall & ((sh(M, 1, 0) & sh(M, -1, 0)) | (sh(M, 0, 1) & sh(M, 0, -1)) | (sh(M, 1, 1) & sh(M, -1, -1)) | (sh(M, -1, 1) & sh(M, 1, -1))); self.K[mid] = 0.46; self.done(1.26, 0.66, True)

    # 2, as the owner had it changed (17:39: "we need to better be able to differentiate top vs side of wall with ores visually. Think lighting, angle, etc."): on top it lies flat and bright, in front it is taller and a step darker; the rock itself is lighter on top and darker in front, which since then all rock is (decision 0188); nothing lies over the brim; the green runs down the front alone
    TOPS=[[".4443.","345443",".3332."],["..443.","345433",".332.."],[".443.","34543",".333."],["443.","3543"],[".443","3532"],["443","33."],[".43","342"],["43"],["4"]]
    lit_top, lit_front, rock_top, rock_front = 0.98, 1.03, 1.0, 1.0                                  # how light the metal is on top and in front, and the rock itself
    def front(self, x, y, sizes=(2.55,2.15,1.8,1.45,1.15)):
        """On the front: seen from before. It stands as high as it is broad, light lies along its upper edge alone, and it is dark below, where its own shadow falls on the rock."""
        X,Y=x*16,y*16; way,near=self.way,self.near; have=[]; ok=np.zeros_like(self.wall); ok[Y+3:Y+12,X+2:X+14]=True; ok&=self.face&self.own_; J=np.argwhere(ok&self.joint)
        if not len(J): J=np.argwhere(ok)
        s=near[J[:,0],J[:,1]]+0.45*H(J[:,1].astype(F),J[:,0].astype(F),5661); k0=0; order=[tuple(J[k]) for k in np.argsort(-s)]; rest=np.argwhere(ok&~self.joint); r_=H(rest[:,1].astype(F),rest[:,0].astype(F),5671); order+=[None]+[tuple(rest[k]) for k in np.argsort(-r_)]; few=False
        for p in order:
            if p is None: few=True; continue
            b,a=p
            if k0>=(3 if few else len(sizes)): break
            r=sizes[k0] if not few else max(1.45,sizes[k0])
            if any(np.hypot(a-c,b-d)<r+e+1.4 for (c,d,e) in have): continue
            have.append((a,b,r)); k0+=1; an=float(way[b,a]); u,v=self.X-a,self.Y-b; p_,w_=u*np.cos(an)+v*np.sin(an),-u*np.sin(an)+v*np.cos(an); d=np.sqrt((p_/1.22)**2+(w_/0.88)**2)+self.rag if self.metal!="tin" else np.maximum(np.abs(p_)/1.05,np.abs(w_)/0.86)+0.3*self.rag; M=(d<r)&self.face&self.own_&(np.mod(self.yy,16)>1)&~self.M
            n,w,s_,e_=self.shade(M); g=(u*0.55+v*0.84)/r; T=np.where(g<0.22,3,2); T=np.where(M&~sh(M,0,-1)&(g>0.5),1,T); T=np.where(n&w,1,np.where(n,2,T)); hot=M&~n&(np.abs(u+0.34*r)<0.62)&(np.abs(v+0.18*r)<0.62); T=np.where(hot,5 if r>1.5 else 4,T); T=np.where(M&~n&~hot&(u<0.1*r)&(np.abs(v+0.18*r)<0.62),4,T); self.T[M]=T[M]; self.M|=M
            above=self.face&(sh(M,0,-1)|sh(M,-1,0))&~M; self.K[above]=np.minimum(self.K[above],0.58); low=self.face&(sh(M,0,1)|sh(M,1,0))&~M&~self.foot&~self.joint&~above; self.K[low]=np.maximum(self.K[low],1.20)
            if hot.any() and r>1.5: b1,a1=np.argwhere(hot)[0]; self.stars.append((a1,b1))
            if self.metal=="copper" and self.q(a,b,71)<(0.55 if r>1.5 else 0.0):                              # and from some of them a tear of green, one, down the front
                low_=np.argwhere(M); m=low_[:,0].max(); c=low_[low_[:,0]==m,1]; self.drops.append((int(c[len(c)//2]),m+1,2+int(3*self.q(a,b,72))))
    def over(self, x, y, fc):
        """On the top: seen from above. It lies flat and broad, all of its upper side in the light, and of its south side one sees a line."""
        X,Y=x*16,y*16; q=lambda k:self.q(x,y,40+k); have=[]; spots=((4.4+2.6*q(1),-4.4),(11.6+1.6*q(2),-3.4-1.6*q(3)),(8.6+2*q(4),-5.8),(1.9+1.2*q(5),-2.9)) if fc else ((4.0+2*q(1),-4.2+q(5)),(11.2+1.6*q(2),-2.4+1.4*q(3)),(6.4+2.4*q(4),1.8+q(6)),(12.4,4.6),(2.6,4.8),(8.6,-6.0)); kinds=(0,3,5,7) if fc else (0,2,1,5,5,7)
        if q(7)<0.5: spots=[(16-a,b) for a,b in spots]
        for k,((a,b),n) in enumerate(zip(spots,kinds)):
            art=self.TOPS[min(8,n+int(q(20+k)*2.99))]; w,h_=len(art[0]),len(art); u,v=int(round(X+a-w/2)),int(round(Y+b-h_/2)); u=min(max(u,X+1),X+15-w); J=[(du,dv) for du in (0,1,-1,2,-2) for dv in (0,1,-1)]
            for (du,dv) in J:                                                # (where it covers a joint of the top, if there is one near)
                if self.joint[v+dv:v+dv+h_,u+du:u+du+w].any() and self.up[v+dv+h_,u+du:u+du+w].all() and not self.brim[v+dv:v+dv+h_,u+du:u+du+w].any(): u,v=u+du,v+dv; break
            for j,row in enumerate(art):
                for i,ch in enumerate(row):
                    if ch!="." and self.up[v+j,u+i] and not self.brim[v+j,u+i]: self.M[v+j,u+i]=True; self.T[v+j,u+i]=int(ch); self.lift[v+j,u+i]=True
            for j,row in enumerate(art):                                      # sunk in the top: the far rim of its hollow dark behind it, the near one lit
                for i,ch in enumerate(row):
                    if ch==".": continue
                    if self.up[v+j-1,u+i] and not self.M[v+j-1,u+i]: self.K[v+j-1,u+i]=0.56
                    if self.up[v+j+1,u+i] and not self.M[v+j+1,u+i] and not self.brim[v+j+1,u+i]: self.K[v+j+1,u+i]=max(self.K[v+j+1,u+i],1.22)
            if w>3: self.stars.append((u+1,v))
    def two(self):
        self.begun(); self.way=self.lie(); self.rag=0.42*(field(self.X,self.Y,1.8,5610)-0.5); self.stars=[]; self.drops=[]; self.lift=np.zeros_like(self.wall)
        for (x,y) in self.tiles_():
            fc=self.faced(x,y); self.over(x,y,fc)
            if fc: self.front(x,y)
        self.put_down()
    def put_down(self):
        img,M,f=self.img,self.M,self.fade; soft=np.clip(cv2.distanceTransform(np.pad(self.own_|~self.wall,1,constant_values=True).astype(np.uint8),cv2.DIST_L1,3)[1:-1,1:-1]/5.0,0,1)*self.own_; rk=np.where(self.up&~self.brim,self.rock_top,np.where(self.brim,self.rock_top*1.10,self.rock_front)); rk=1+(rk-1)*np.round(soft*3)/3; img[:]=np.where((self.wall&~M)[...,None],np.minimum(255,img*(self.K*rk)[...,None]),img); c=RAMP[self.metal][np.clip(np.round(self.T),0,6).astype(int)]; k=np.where(self.face,0.88*self.lit_front,1.12*self.lit_top)*f; tint=np.stack([k,k*(0.92+0.08*f),k*(0.88+0.12*f)],2); img[M]=np.minimum(255,c*tint)[M]
        if self.metal=="copper": self.tears()
    def tears(self):
        """The green is on the front alone: water takes it down."""
        ring=(cv2.dilate((self.M&self.face).astype(np.uint8),np.ones((3,3),np.uint8))>0)&~self.M&self.face&~self.foot; G=ring&(self.joint|(self.K<0.9))&(field(self.X,self.Y,2.6,5901)>0.60); self.img[G]=PATINA[1]*0.9
        for (a,b,n) in self.drops:
            for j in range(n):
                if self.face[b+j,a] and not self.M[b+j,a] and not self.foot[b+j,a]: z=0.72-0.13*j; self.img[b+j,a]=self.img[b+j,a]*(1-z)+PATINA[3 if j<2 else 2]*z*0.92

    def three(self, share=0.70):
        self.begun(); f = field(self.X, self.Y, 5.5, 5501); near = self.near; row = np.mod(self.yy, 16); mine = self.own_ & ~self.brim & (~self.face | (row < 12)); M = self.joint & mine & (f + 0.9 * (near - 0.40) > 1 - share); knot = (near + 0.24 * (field(self.X, self.Y, 2.0, 5504) - 0.5) > np.where(self.face, 0.54, 0.58)) & mine & (f > 0.30); M = self.tidy(M | knot, 5)
        for (x, y) in self.tiles_():                                                                         # (some of it on every side one sees of a block)
            for (surf, lo, hi) in ((self.face, 1, 12), (self.up, -7, -1)) if self.faced(x, y) else ((self.up, -7, 7),):
                q = (slice(y * 16 + lo, y * 16 + hi), slice(x * 16 + 1, x * 16 + 15))
                if M[q].sum() < 6: more = self.joint[q] & surf[q] & mine[q] & (np.abs(self.X[q] - x * 16 - 8) < 5.5); M[q] |= more if more.sum() < 22 else more & (f[q] > np.median(f[q]))
        M |= self.brim & sh(M, 0, 1) & sh(self.joint, 0, -1) & sh(M, 0, -1)
        n, w, s, e = self.shade(M); T = np.where(n & w, 1, np.where(n | (w & ~s), 2, 3)); T = np.where(M & (s | e) & ~(n | w), 4, T); T = np.where(knot & ~(n | w), np.where(H(self.X, self.Y, 5505) > 0.60, 5, 4), T); T = np.where(M & ~knot & (field(self.X, self.Y, 2.6, 5506) > 0.66), T + 1, T); self.T[M] = T[M]; self.M |= M; self.done(1.16, 1.0)

    def chosen(self, own, cx, cy, ok, n, salt, apart=0.0, near=False, least=6):
        got = np.zeros_like(self.wall); ids = np.round(own * 1e6).astype(np.int64)
        for (x, y) in self.tiles_():
            fc = self.faced(x, y); X, Y = x * 16, y * 16; q = lambda k: self.q(x, y, salt + k); have = []
            for (lo, hi, m, surf, j) in ((((0.5, 12.5, n[0], self.face, 0), (-6.2, -0.4, n[1], self.up, 1))) if fc else ((-6.5, 6.5, n[0], self.up, 2),)):
                k = (slice(Y - 9, Y + 17), slice(X - 2, X + 18)); w = ok[k] & surf[k] & (cx[k] > X + 1.5) & (cx[k] < X + 14.5) & (cy[k] > Y + lo) & (cy[k] < Y + hi); who, first, count = np.unique(ids[k][w], return_index=True, return_counts=True); big = count >= least; who, first = who[big], first[big]
                if not len(who): continue
                c_, d_ = cx[k][w][first], cy[k][w][first]; ax, ay = X + 5 + 6 * q(1 + j), Y + (lo + hi) / 2 + (hi - lo) * 0.24 * (q(5 + j) - 0.5) * 2; r_ = np.array([float(H(np.float32(i % 9973), np.float32(i // 9973), 5801)) for i in who]); order = np.argsort(((c_ - ax) ** 2 + ((d_ - ay) * 1.2) ** 2) if near else r_); m0 = 0
                for z in order:
                    if m0 >= m: break
                    if apart and any(np.hypot(c_[z] - a, d_[z] - b) < apart for (a, b) in have): continue
                    have.append((c_[z], d_[z])); m0 += 1; got[k] |= w & (ids[k] == who[z])
        return got

    def four(self, size=6.8):
        self.begun(); X, Y = self.X, self.Y; k_ = np.where(self.face, 1.10, 1.40); of = pieces(X, Y * 1.10, size, 5702, 0.98, 0.3); ot = pieces(X, Y * 1.40, size, 5712, 0.98, 0.3); own, e, u, v = [np.where(self.face, of[i], ot[i]) for i in (0, 2, 5, 6)]; v = v / k_; cx, cy = X + 0.5 - u, Y + 0.5 - v; ok = self.wall & ~self.joint & ~self.foot & ~self.brim; M = self.tidy(self.chosen(own, cx, cy, ok, (2, 1), 600, 7.4, False, 14), 5)
        for (x, y) in self.tiles_():                                                                         # (and a crumb or two beside them)
            fc = self.faced(x, y); q = lambda k: self.q(x, y, 640 + k); near = cv2.dilate(M.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0
            for k in range(2):
                for go in range(30):
                    a, b = int(x * 16 + 2 + 11 * q(100 * k + 2 * go)), int(y * 16 + ((1 + 11 * q(100 * k + 1 + 2 * go)) if fc else (-6 + 12 * q(100 * k + 1 + 2 * go)))); s = (slice(b, b + 2), slice(a, a + 2 + (k == 0)))
                    if ok[s].all() and not near[s].any(): M[s] = True; M[b + 1, a + 1 + (k == 0)] = k == 1; break
        a = (number(own, 6) - 0.5) * 1.2; line = u * (0.72 + 0.3 * a) + v * (0.70 - 0.3 * a) + (number(own, 8) - 0.5) * 2.4; T = np.where(line < -0.4, 4, np.where(line < 2.2, 3, 2)); T = np.where((np.abs(line + 0.4) < 0.5) & (number(own, 9) < 0.5), 5, T); n, w, s, e_ = self.shade(M); T = np.where(n & w, 2, np.where(n | w, np.minimum(T, 3), T)); self.T[M] = T[M]; self.M |= M; self.done(1.22, 0.80)

    def five(self, size=5.0):
        self.begun(); X, Y = self.X, self.Y; g = self.face; k_ = np.where(g, 1.05, 1.45); of = pieces(X, Y * 1.05, size, 4741, 0.95, 0.7); ot = pieces(X, Y * 1.45, size, 4751, 0.95, 0.5); own, e, dx, dy, u, v = [np.where(g, of[i], ot[i]) for i in (0, 2, 3, 4, 5, 6)]; v = v / k_; cx, cy = X + 0.5 - u, Y + 0.5 - v; ok = self.wall & ~self.brim & ~self.foot; cell = self.chosen(own, cx, cy, ok, (6, 3), 620, 0.0, True, 5); metal = cell & (e > np.where(g, 0.55, 0.42)) & (number(own, 3) < 0.76); metal = self.tidy(metal, 5)
        close = cv2.dilate(metal.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0; crack = cell & ~metal & close & (e < np.where(g, 0.62, 0.45)); now = np.maximum(self.lum, 4); base = np.where(g, 1.03 * np.median(self.lum[self.face & (self.lum > 5)]), 80.0 * np.clip(self.sees * 1.05, 0, 1)); self.K = np.where(crack, np.minimum(0.54 * base / now, 1.0), self.K)
        way = number(own, 5); a = (number(own, 6) - 0.5) * 1.4; line = u * (0.7 + 0.3 * a) + v * (0.7 - 0.3 * a) + (number(own, 8) - 0.5) * 1.6; T = np.where(way < 0.60, 3.0, np.where(way < 0.80, 4.0, 2.0)); T = np.where(line < -0.9, T + 1, np.where(line > 1.6, T - 1, T)); self.T[metal] = np.clip(T, 1, 5)[metal]; self.M |= metal; self.free &= ~crack; self.done(1.20, 1.0)


def twinkle(c,v,t,share=0.74,every=5.0,still=False):
    """A small white star on a nugget here and there, as on the marble: each at a moment of its own, it grows and goes, and most of the time it is not there."""
    for k,(a,b) in enumerate(c.stars):
        h=lambda n: float(H(np.float32(a),np.float32(b),6000+n))
        if h(1)>share: continue
        full=1+(h(2)<0.5); z=(t/every*(1+(h(3)<0.4))+h(4))%1.0
        arm=(full if h(5)<0.34 else -1) if still else (min(full,int(np.floor((full+1)*np.sin(np.pi*z/0.42)-0.01))) if z<0.42 else -1)
        X,Y=a-v.x0,b-v.y0
        if arm<0 or not (3<X<v.W-3 and 3<Y<v.H-3): continue
        L_=float(np.clip(v.light[Y,X].mean()*1.25,0.25,1.0))*float(c.fade[b,a])
        if L_<0.42: continue
        for du in range(-arm,arm+1):
            for dv in range(-arm,arm+1):
                if du and dv: continue
                w=1.0 if abs(du)+abs(dv)<2 else 0.55; v.out[Y+dv,X+du]=v.out[Y+dv,X+du]*(1-w)+np.array([255,252,244],F)*L_*w


WAYS = [("1   small nubs, close together", "one"), ("2   nuggets wedged between the stones", "two"), ("3   run into the cracks", "three"), ("4   cut flush with the stone", "four"), ("5   broken up: small stones, some of copper", "five")]


def scene(how, rock="stone", metal="copper"):
    c = Ore(rock, metal, how); return c.lit(air=(lambda v: twinkle(c, v, 0.0, still=True)) if hasattr(c, "stars") else None, view=(0, 0, 336, 272), torch=((3.9, 6.4), (12.0, 8.3)), dig=(15.62, 10.05, "West", 5, "stone"), ambient=(0.46, 0.46, 0.54), lamps=((6.6 * 16, 5.4 * 16, 6.5, (1.0, 0.90, 0.76), 0.62),))


def close(how, **k):
    """Three blocks of a wall, and one that stands alone."""
    im = scene(how, **k); a, b = O.big(im[22:70, 74:138], 10), O.big(im[134:182, 212:260], 10); o = O.Image.new("RGB", (a.width + b.width + 10, a.height), (20, 18, 26)); o.paste(a, (0, 0)); o.paste(b, (a.width + 10, 0)); return o


def strip(how, rock="stone", metal="copper", scale=8):
    """Nine blocks side by side, no two alike."""
    c = Ore(rock, metal, how, {(x, y) for x in range(3, 12) for y in (8, 9)}, "oredig-0"); c.still(); return O.big(c.picture(44, 126, 152, 36, 0.0, [], [(120, 172, 13.0, (1.0, 0.86, 0.68), 1.0)], (0.46, 0.46, 0.54), day=0.0, bloom=0.15), scale)


if __name__ == "__main__":
    ways = [w for w in WAYS if len(ARGS) < 3 or w[1] in ARGS[2:]]; what = ARGS[1] if len(ARGS) > 1 else "close"
    if what == "close": O.titled([(n, close(h)) for n, h in ways], 1, 16, 58, 38).save(ARGS[0])
    if what == "cave": O.titled([(n, O.big(scene(h)[14:176, 56:292], 5)) for n, h in ways], 1, 16, 54, 36).save(ARGS[0])
    if what == "strip": O.titled([(n, strip(h)) for n, h in ways], 1, 10, 40, 26).save(ARGS[0])
