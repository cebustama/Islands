import numpy as np
from PIL import Image, ImageDraw, ImageFont
import proto
from proto import classify, render, TYPES, COL, orig
T=336; M=120; rows=[(1,"Llanura con meandros"),(4,"Montaña fría"),(6,"Costa con arena")]
zs=[(0.015625,"20 km"),(0.00390625,"4,9 km"),(0.0009765625,"1,2 km")]
try: f=ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf",17); fb=ImageFont.truetype("C:/Windows/Fonts/segoeuib.ttf",19)
except: f=fb=ImageFont.load_default()
Wd=M+3*(T+6); Ht=40+len(rows)*2*(T+6)+90
img=Image.new("RGB",(Wd,Ht),(24,24,26)); d=ImageDraw.Draw(img)
for k,(z,nm) in enumerate(zs): d.text((M+k*(T+6)+T//2-30,10),nm,font=fb,fill=(235,235,235))
res={}
for r,(i,nm) in enumerate(rows):
    y0=40+r*2*(T+6)
    d.text((8,y0+8),nm.replace(" ","\n",1),font=fb,fill=(235,235,235)); d.text((8,y0+T//2),"hoy",font=f,fill=(170,170,170)); d.text((8,y0+T+6+T//2),"prototipo",font=f,fill=(170,170,170))
    for k,(z,_) in enumerate(zs):
        R=classify(i,z,q0=1.0); res[(i,z)]=R
        img.paste(Image.open(f"d1/p{i}_{z}.png").convert("RGB").resize((T,T),Image.LANCZOS),(M+k*(T+6),y0))
        img.paste(render(R).resize((T,T),Image.LANCZOS),(M+k*(T+6),y0+T+6))
y=Ht-80
for k,t in enumerate(TYPES):
    x=12+(k%6)*((Wd-24)//6); yy=y+(k//6)*34
    d.rectangle([x,yy,x+22,yy+22],fill=tuple(int(v) for v in COL[k]),outline=(200,200,200)); d.text((x+30,yy),t,font=f,fill=(225,225,225))
img.save("celdas_prototipo.png"); print(img.size)
# the same place seen from two pictures: does it get the same type?
for i in (1,3,4,6):
    for (za,zb) in ((0.015625,0.00390625),(0.00390625,0.0009765625)):
        A=res.get((i,za)) or classify(i,za,q0=1.0); B=res.get((i,zb)) or classify(i,zb,q0=1.0)
        oa=orig[f"p{i}_{za}"]; ob=orig[f"p{i}_{zb}"]; sa=za/512; sb=zb/512
        yy,xx=np.mgrid[0:512,0:512]; wx=ob[0]+(xx+.5)*sb; wy=ob[1]+(yy+.5)*sb
        ax=np.clip(((wx-oa[0])/sa).astype(int),0,511); ay=np.clip(((wy-oa[1])/sa).astype(int),0,511)
        same=(A["ty"][ay,ax]==B["ty"]).mean()*100
        print(f"p{i} {za}->{zb}: {same:.1f}% of the pixels of the closer picture have the type of the farther one")
