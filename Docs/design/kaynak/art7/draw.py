"""art7: worm holes, worm, collector car, window snail. Sources only read. Writes T/Temp/art7 and the board."""
import numpy as np,os,math
from PIL import Image,ImageDraw,ImageFont
from scipy import ndimage as nd
T='C:/Archive/Dosya Yedek/Projects/Game Engine Files/Unity/Freelance n Commercial/2D/Cursed Cursor/CursedCursor/'; O=T+'Temp/art7/'; G=T+'Assets/Sprites/'
INK='#0A0014'; W='#F6F6F6'; PAPER='#ECE9D8'; GREY='#B9BECC'; BLUE='#2B5BD0'; SKY='#A9D3EE'; YEL='#FFD700'; OCH='#C09A50'; LG='#B9E58C'; GR='#4E9B2E'; LZ=Image.LANCZOS; K=6
h=np.asarray(Image.open(G+'Virus/Interface/hedge_3.png').convert('RGBA')); q=h[(h[...,3]>250)&(h[...,2]>120)][:,:3]; PUR='#%02X%02X%02X'%tuple(int(v) for v in np.median(q,0)); print('checker',PUR)
def wob(p,seed,amp=.7,step=14,closed=True):
    r=np.random.default_rng(seed); o=[]; q=p[1:]+(p[:1] if closed else [])
    for (x,y),(X,Y) in zip(p,q):
        n=max(1,int(math.hypot(X-x,Y-y)/step)); o+=[(x+(X-x)*i/n+r.normal()*amp*(i>0),y+(Y-y)*i/n+r.normal()*amp*(i>0)) for i in range(n)]
    return o+([] if closed else [p[-1]])
def circ(x,y,r,q=1,n=30,a=0): return [(x+r*math.cos(t+a),y+r*q*math.sin(t+a)) for t in np.linspace(0,2*np.pi,n,endpoint=False)]
def rot(p,a,c): a=math.radians(a); return [(c[0]+(x-c[0])*math.cos(a)-(y-c[1])*math.sin(a),c[1]+(x-c[0])*math.sin(a)+(y-c[1])*math.cos(a)) for x,y in p]
def box(x,y,w,h): return [(x,y),(x+w,y),(x+w,y+h),(x,y+h)]
def spline(P,n=60):
    from scipy.interpolate import CubicSpline
    P=np.array(P,float); t=np.r_[0,np.cumsum(np.hypot(*np.diff(P,axis=0).T))]; u=np.linspace(0,t[-1],n); return [tuple(v) for v in np.c_[CubicSpline(t,P[:,0])(u),CubicSpline(t,P[:,1])(u)]]
RIM=3
class C:
    def __init__(s,w,h): s.w,s.h=w,h; s.i=Image.new('RGBA',(w*K,h*K)); s.d=ImageDraw.Draw(s.i)
    def line(s,p,w=5,c=INK,vary=.16,seed=0):
        """brush line: width drifts, so the contour is never even"""
        r=np.random.default_rng(seed); q=[]
        for (x,y),(X,Y) in zip(p,p[1:]):
            n=max(1,int(math.hypot(X-x,Y-y)*K/3)); q+=[(x+(X-x)*i/n,y+(Y-y)*i/n) for i in range(n)]
        q+=[p[-1]]; ph=r.uniform(0,6); L=0
        for i,(x,y) in enumerate(q):
            z=w*K/2*(1+vary*math.sin(ph+i*.5/K)+vary*.6*math.sin(ph*2+i*.17/K)); s.d.ellipse((x*K-z,y*K-z,x*K+z,y*K+z),fill=c)
    def poly(s,p,c,w=5,seed=1,amp=.7):
        q=wob(p,seed,amp); s.d.polygon([(x*K,y*K) for x,y in q],fill=c)
        if w: s.line(q+q[:1],w,seed=seed)
    def tube(s,p,R,c,w=5,stripes=None,seed=1):
        """body along a path with radius list, optional stripes"""
        rr=np.interp(np.linspace(0,1,len(p)),np.linspace(0,1,len(R)),R)
        for e,col in((w,INK),(0,c)):
            for (x,y),r in zip(p,rr): z=(r+e)*K; s.d.ellipse((x*K-z,y*K-z,x*K+z,y*K+z),fill=col)
        if stripes:
            for a,b in stripes[1]:
                i=range(int(a*(len(p)-1)),int(b*(len(p)-1))+1); up=[];dn=[]
                for k in i:
                    (x,y),(X,Y)=p[max(0,k-1)],p[min(len(p)-1,k+1)]; n=math.hypot(X-x,Y-y) or 1; nx,ny=-(Y-y)/n,(X-x)/n; z=rr[k]+.3; up.append((p[k][0]+nx*z,p[k][1]+ny*z)); dn.append((p[k][0]-nx*z,p[k][1]-ny*z))
                s.d.polygon([(x*K,y*K) for x,y in up+dn[::-1]],fill=stripes[0])
    def put(s,f,w,x,y,r=0):
        a=Image.open(G+f).convert('RGBA'); a=a.crop(a.getbbox()); a=a.resize((int(w*K),int(w*K*a.height/a.width)),LZ).rotate(r,Image.BICUBIC,expand=True); t=Image.new('RGBA',s.i.size); t.paste(a,(int(x*K-a.width/2),int(y*K-a.height/2))); s.i=Image.alpha_composite(s.i,t); s.d=ImageDraw.Draw(s.i)
    def save(s,n,rim=False):
        a=np.asarray(s.i).astype(float); a[...,:3]*=a[...,3:]/255; im=Image.merge('RGBA',[Image.fromarray(a[...,k].astype('uint8')).resize((s.w,s.h),Image.BOX) for k in range(4)]); b=np.asarray(im).astype(float).copy(); b[...,:3]=np.where(b[...,3:]>0,np.clip(b[...,:3]*255/np.maximum(b[...,3:],1),0,255),0); im=Image.fromarray(b.astype('uint8'))
        bb=im.getbbox(); m=min(bb[0],bb[1],s.w-bb[2],s.h-bb[3]); print(n,im.size,bb,'margin',m); im.save(O+n+'.png')
        if rim:
            d=nd.distance_transform_edt(np.asarray(s.i)[...,3]<128)/K; u=Image.new('RGBA',s.i.size,W); u.putalpha(Image.fromarray(((d<=RIM)*255).astype('uint8'))); Image.alpha_composite(u,s.i).resize((s.w,s.h),Image.BOX).save(O+n+'_r.png')
SHADE=6; DIM='#56239A'
def hole(n,polys,teeth,seed,tile=17):
    """polys = torn, angular outlines; teeth = (x,y,angle): one pair of front teeth pressed into the edge there.
    Ink, cut thickness and shadow lie INSIDE the edge, thickness on top: reads as a hole seen from the front."""
    N=160*K; im=Image.new('L',(N,N)); d=ImageDraw.Draw(im)
    for k,p in enumerate(polys): d.polygon([(x*K,y*K) for x,y in wob(p,seed+k,.9,9)],fill=255)
    for x,y,a in teeth:
        a=math.radians(a); ux,uy=math.cos(a),math.sin(a)
        for s in(-1,1): X,Y=x-uy*8.6*s-ux*3,y+ux*8.6*s-uy*3; d.ellipse([v*K for v in(X-9.4,Y-9.4,X+9.4,Y+9.4)],fill=255)
    t=np.asarray(im)>0; yy,xx=np.mgrid[0:N,0:N]/K; q=nd.distance_transform_edt(t)/K; ang=np.arctan2(yy-80,xx-80); ink=t&(q<1.7+.4*np.sin(ang*3+seed))
    lab,nn=nd.label(t); size=np.r_[0,nd.maximum(q,lab,range(1,nn+1))]; part=lambda z,k:z&~np.roll(np.roll(z,int(k*K),0),int(k*.45*K),1)
    def sh(k):
        o=np.zeros_like(t)
        for l in range(1,nn+1): o|=part(lab==l,3+(k-3)*min(1,size[l]/16))   # small holes get a thinner cut
        return o
    ck=((xx//tile+yy//tile)%2).astype(bool); o=np.zeros((N,N,4),'uint8'); hx=lambda c:[int(c[i:i+2],16) for i in(1,3,5)]+[255]
    o[t]=np.where(ck[t][:,None],np.array(hx(PUR)),np.array(hx(INK)))
    z=sh(SHADE+11)&ck; o[z]=hx(DIM)   # the checker lies deeper: it is in shadow below the edge
    o[sh(1.5+SHADE)]=hx(INK); o[ink]=hx(INK)   # thin contour, 6 px hard shade under the upper edge
    c=C(160,160); c.i=Image.fromarray(o); c.save(n)
def kurt():
    global K
    K0,K=K,K*3//2; w=5/1.5   # K = samples per drawing unit
    for n,p,st in(('kurt_a',[(26,43),(44,45),(64,44),(80,38),(94,30)],[(.12,.24),(.38,.5),(.64,.76)]),('kurt_b',[(34,45),(46,34),(58,24),(70,34),(84,38)],[(.12,.24),(.38,.5),(.64,.76)])):
        c=C(140,76); c.w,c.h=210,114; q=spline([(u+7,v+4) for u,v in p],110); x,y=q[0]
        # tail = the mouse pointer, tip backwards
        c.poly(rot([(x-14,y),(x+9,y-19),(x+8,y-7),(x+16,y-6),(x+16,y+6),(x+8,y+7),(x+9,y+19)],-4,(x,y)),W,w,3,.2)
        q=[p for p in q if p[0]>x+13]
        c.tube(q,[7,8.5,9,9.5,10],LG,w,(GR,st)); x,y=q[-1]
        c.poly(circ(x+2,y,14,.96,24),LG,w,5,.3)
        # half shut lids: bored, busy eating
        for dx in(0,8.5): c.d.ellipse([v*K for v in(x+dx-2.8,y-7,x+dx+2.8,y+1.6)],fill=INK); c.d.rectangle([v*K for v in(x+dx-3.4,y-8,x+dx+3.4,y-3.4)],fill=LG)
        if n=='kurt_a': c.poly([(x+7,y+4),(x+24,y+1),(x+22,y+15),(x+9,y+11)],PAPER,w*.85,4,.4); c.line([(x+1,y+7),(x+8,y+7)],2.6,vary=0)
        else: c.line([(x+0,y+6),(x+6,y+8.5),(x+12,y+4)],2.8,vary=0); c.poly([(x+23,y+7),(x+30,y+5),(x+29,y+12)],PAPER,3,6,.2)
        c.save(n,True)
    K=K0
def arac():
    for n,b in(('arac_a',0),('arac_b',1)):
        c=C(260,150); dy=2*b
        # paper sticking out, bin body leaning back, recycling arrows of the game bin are not copied: three plain slats
        c.poly(rot(box(38,22+dy,34,34),-14,(55,40)),PAPER,4.5,2); c.poly(rot(box(78,16+dy,34,40),9,(95,36)),W,4.5,3)
        c.poly([(12,44+dy),(140,44+dy),(130,118+dy),(30,118+dy)],SKY,6,4); 
        for a in(44,72,100): c.line([(a,64+dy),(a+3+(72-a)*.1,102+dy)],4.5,seed=a)
        c.poly([(6,38+dy),(146,38+dy),(144,52+dy),(8,52+dy)],W,5.5,5)
        # cab = a window
        c.poly(box(136,40+dy,76,80),PAPER,6,6); c.poly(box(136,40+dy,76,18),BLUE,5,7,.4); x,y=202,49+dy
        for u in(-1,1): c.line([(x-4,y-4*u),(x+4,y+4*u)],2.8,W,0)
        c.poly(box(152,68+dy,46,26),INK,3,8,.4); c.poly([(158,72+dy),(172,72+dy),(163,90+dy),(158,90+dy)],SKY,0,9,.1)
        # beacon = hourglass, turns over
        c.put('Virus/block_hourglass.png',26,170,24+dy*1.5,0) if not b else c.put('Virus/block_hourglass.png',26,170,26+dy,90)
        # scoop = open folder
        c.poly([(210,100),(222,94),(248,92),(252,124),(212,126)] if not b else [(210,94),(220,87),(246,81),(249,110),(212,122)],OCH,5.5,10)
        c.poly([(206,112),(240,104),(254,126),(212,134)] if not b else [(206,108),(238,95),(250,114),(212,130)],'#D9B873',5.5,11)
        # wheels = discs
        for x in(48,168):
            y=122; c.poly(circ(x,y,20,1,26),GREY,5.5,x,.4); a=x*.03+b*1.05
            for q in(a,a+math.pi): c.d.polygon([(v[0]*K,v[1]*K) for v in[(x,y)]+[(x+16.5*math.cos(q+t),y+16.5*math.sin(q+t)) for t in(0,.2,.4,.55)]],fill=W)
            c.poly(circ(x,y,6,1,14),INK,0,x,.2); c.d.ellipse([v*K for v in(x-2.4,y-2.4,x+2.4,y+2.4)],fill=W)
        c.save(n,True)
def salyangoz():
    for n,b in(('salyangoz_a',0),('salyangoz_b',1)):
        c=C(240,170); e=9*b
        foot=spline([(14+e,150),(60,147),(130,148),(168+e*.6,140),(188+e,112),(196+e,84)],140); c.tube(foot,[3,10,13,13,12,11,12],LG,5.5,(GR,[(.06,.12),(.2,.26),(.34,.4),(.48,.54),(.62,.68),(.78,.83)]))
        hx_,hy=196+e,82
        for dx,dy in((-4,-46),(18,-40)):
            c.line([(hx_+dx*.3,hy-6),(hx_+dx,hy+dy)],10); c.line([(hx_+dx*.3,hy-4),(hx_+dx,hy+dy)],4,LG,0); c.poly(circ(hx_+dx,hy+dy,9.5,1.1,18),LG,4.5,int(dx)+9,.3); c.d.ellipse([v*K for v in(hx_+dx-1.5,hy+dy-5.5,hx_+dx+4.5,hy+dy+5.5)],fill=INK)
        c.line([(hx_+2,hy+7),(hx_+11,hy+6)],3.4,vary=0)
        # shell = error windows, each inside and turned a quarter further
        cx,cy=92-3*b,80+2*b; a0=-9+6*b
        for i,(w,h,ox,oy,a) in enumerate(((138,112,0,0,0),(94,70,6,13,9),(52,38,9,20,22))):
            X=cx+ox; Y=cy+oy; R=lambda p:rot(p,a+a0,(X,Y)); t=(20,15,10)[i]; lw=(6,5,4)[i]
            c.poly(R(box(X-w/2,Y-h/2,w,h)),(PAPER,GREY,W)[i],lw,20+i,.6); c.poly(R(box(X-w/2,Y-h/2,w,t)),(BLUE,PURB,BLUE)[i],lw-.8,30+i,.4)
            u,v=R([(X+w/2-t*.62,Y-h/2+t/2)])[0]; z=t*.2
            for g in(1,-1): c.line([(u-z,v-z*g),(u+z,v+z*g)],2.6-.4*i,W,0)
        X,Y=cx+9,cy+24; c.poly(rot([(X,Y-10),(X+11,Y+9),(X-11,Y+9)],a0+22,(X,Y)),YEL,3,40,.2)
        c.save(n,True)
PURB=PUR
if __name__=='__main__':
    import sys
    D=T+'Docs/design/kaynak/art7/'; os.makedirs(D,exist_ok=True); os.makedirs(T+'Temp/art7',exist_ok=True)
    for O in(D,T+'Temp/art7/'):
        hole('d1',[[(34,62),(52,36),(84,28),(104,40),(128,44),(136,74),(122,96),(126,118),(94,132),(70,122),(44,126),(26,96)]],[(134,60,-10),(30,78,190),(82,128,88)],3)
        hole('d2',[[(14,122),(20,96),(46,88),(54,66),(80,64),(88,42),(112,38),(122,18),(144,20),(148,50),(130,70),(122,88),(100,90),(92,110),(70,114),(58,134),(30,142)]],[(140,42,20),(24,118,170)],5)
        hole('d3',[[(28,48),(50,26),(82,34),(98,58),(90,82),(68,94),(42,84),(24,70)],[(100,120),(108,110),(120,112),(130,104),(139,110),(136,124),(124,128),(116,137),(103,134)]],[(96,70,20),(34,38,225)],8)
        hole('d4',[[(22,46),(30,32),(44,33),(54,23),(66,28),(63,42),(50,46),(42,58),(28,58)],[(100,34),(112,30),(120,40),(132,46),(138,62),(128,72),(118,64),(106,58),(98,46)],[(44,102),(70,90),(92,104),(86,128),(60,138),(42,122)],[(112,116),(122,108),(136,110),(139,120),(126,122),(118,131),(110,127)]],[(90,112,5)],11)
        kurt()
        if 'hepsi' in sys.argv: arac(); salyangoz()
