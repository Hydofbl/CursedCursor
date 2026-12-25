from draw import *
F=lambda s:ImageFont.truetype(T+'Assets/Fonts/DejaVuSansCondensed-Bold.ttf',s); im=lambda n:Image.open(O+n+'.png')
W0=1880; P=Image.new('RGB',(W0,2300),'#F6F6F6'); d=ImageDraw.Draw(P); d.text((30,22),'Kurtlar, toplayıcı araç, pencere salyangozu',font=F(44),fill=INK); y=96
def paste(a,x,y): P.paste(a,(int(x),int(y)),a)
for bg,r,lab in(('#1B1430','_r','Koyu zemin, beyaz kenarlı sürüm (_r)'),('#A9D3EE','','Açık mavi zemin'),('#7DBB2E','','Yeşil zemin')):
    d.text((30,y),lab,font=F(26),fill=INK); y+=38; d.rectangle((30,y,W0-30,y+390),fill=bg)
    for i in range(4): paste(im('d%d'%(i+1)),50+i*175,y+14)
    for i,n in enumerate(('kurt_a','kurt_b')): paste(im(n+r),800+i*160,y+60)
    for i,n in enumerate(('arac_a','arac_b')): paste(im(n+r),60+i*300,y+215)
    for i,n in enumerate(('salyangoz_a','salyangoz_b')): paste(im(n+r),1250+i*280,y+30)
    q=im('kurt_a'+r); paste(q.resize((332,180),LZ),740,y+195)
    q=im('salyangoz_b'+r); paste(q.resize((300,212),LZ),1240,y+176); q=im('arac_a'+r); paste(q.resize((312,180),LZ),1545,y+205); y+=410
# in use: a desktop with a window
d.text((30,y),'Kullanımda: oyunun masaüstü, gerçek boy',font=F(26),fill=INK); y+=38
b=Image.open(G+'Windows/windows xp backgorund.png').convert('RGBA').resize((1820,1024),LZ).crop((0,340,1820,1024)); b.alpha_composite(Image.open(G+'Windows/uzun taskbar.png').convert('RGBA').resize((1820,68),LZ),(0,616))
D=ImageDraw.Draw(b); D.rounded_rectangle((520,60,1200,440),12,fill='#1457E0'); D.rectangle((526,100,1194,434),fill='#F2EFDF'); D.text((556,150),'Kurtlar döndü.',font=F(46),fill=INK); D.rounded_rectangle((760,340,960,400),8,fill='#FFFFFF',outline='#1B3A80',width=3); D.text((860,370),'Yine mi',font=F(28),fill=INK,anchor='mm')
for f,w,x,yy in(('Windows/recycle bin.png',110,90,80),('Windows/notepad icon.png',110,90,260)): a=Image.open(G+f).convert('RGBA'); a=a.crop(a.getbbox()); b.alpha_composite(a.resize((w,int(w*a.height/a.width)),LZ),(x,yy))
for n,x,yy in(('d1',1030,40),('d2',600,220),('d3',900,150),('d4',540,300),('d4',70,250)): b.alpha_composite(im(n) if x>200 else im(n).resize((110,110),LZ),(x,yy))
b.alpha_composite(im('kurt_a'),(1130,240)); b.alpha_composite(im('kurt_b'),(690,400) if 0 else (800,84))
r=np.random.default_rng(2)
for i,ch in enumerate('Kurtlar döndü'):
    if ch!=' ': t=Image.new('RGBA',(70,70)); ImageDraw.Draw(t).text((35,35),ch,font=F(44),fill=INK,anchor='mm'); b.alpha_composite(t.rotate(int(r.integers(-80,80)),Image.BICUBIC),(560+i*34,556+int(r.integers(-14,8))))
b.alpha_composite(im('arac_b'),(290,474)); b.alpha_composite(im('salyangoz_a'),(1350,460))
P.paste(b.convert('RGB'),(30,y)); y+=b.height+30; P=P.crop((0,0,W0,y)); [P.crop((30,134,1180,524)).resize((2300,780),LZ).save('_z0.png'),P.crop((500,1500,1330,1990)).resize((1660,980),LZ).save('_z1.png')]; P.save(T+'Docs/design/raporlar/gorseller/art7_pano.png'); print(P.size)
