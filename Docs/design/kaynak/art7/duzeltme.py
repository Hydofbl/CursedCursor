from draw import *
F=lambda s:ImageFont.truetype(T+'Assets/Fonts/DejaVuSansCondensed-Bold.ttf',s); D=T+'Docs/design/kaynak/art7/'; im=lambda n:Image.open(D+n+'.png')
b=Image.open(G+'Windows/windows xp backgorund.png').convert('RGBA').resize((1920,1080),LZ).crop((400,200,1500,820)); w,h=860,470; x0,y0=110,70
f=Image.open(G+'Windows/literally bos frame.png').convert('RGBA'); k=f.resize((860,860),LZ); d=ImageDraw.Draw(b); d.rectangle((x0+6,y0+30,x0+w-6,y0+h-19),fill='#F2EFDF')
d.rectangle((x0+16,y0+h-20,x0+w-16,y0+h-7),fill='#F2EFDF'); top=k.crop((0,0,860,60)); bot=k.crop((0,840,860,860)); mid=k.crop((0,400,860,401)).resize((860,h-80)); b.alpha_composite(top,(x0,y0)); b.alpha_composite(mid,(x0,y0+60)); b.alpha_composite(bot,(x0,y0+h-20))
X=Image.open(G+'Windows/X BUT.png').convert('RGBA').resize((38,38),LZ); b.alpha_composite(X,(x0+w-50,y0+8))
d=ImageDraw.Draw(b); d.text((x0+60,y0+95),'Kurtlar döndü.',font=F(50),fill=INK); d.rounded_rectangle((x0+330,y0+370,x0+530,y0+432),8,fill='#FFFFFF',outline='#1B3A80',width=3); d.text((x0+430,y0+401),'Yine mi',font=F(28),fill=INK,anchor='mm')
for n,x,y in(('d1',660,-14),('d2',60,190),('d3',560,150),('d4',650,300),('kurt_a',330,190),('kurt_b',745,130)): b.alpha_composite(im(n),(x0+x,max(0,y0+y)))
b.convert('RGB').save(T+'Docs/design/raporlar/gorseller/art7_duzeltme.png'); print(b.size)
