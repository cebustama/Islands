import sys
from PIL import Image, ImageDraw, ImageFont
import re
src=open(sys.argv[1],encoding='utf8').read(); cov=open(sys.argv[2],encoding='utf8').read()
def arr(t,name):
    b=t[t.index(name):]; b=b[:b.index('};')]
    return b
cg=[int(x,16) for x in re.findall(r'0x([0-9A-F]{16})UL',arr(src,'ulong[] CellGlyphs'))]
kg=[int(x,16) for x in re.findall(r'0x([0-9A-F]{16})UL',arr(cov,'ulong[] KindGlyphs'))]
cc=re.findall(r'Hex\("([0-9A-Fa-f]{6})"\)',arr(src,'Color32[] CellColours'))
kc=re.findall(r'Hex\("([0-9A-Fa-f]{6})"\)',arr(cov,'Color32[] KindColours'))
cn=["agua profunda","agua somera","arena","grava","barro","pantano","suelo desnudo","pasto","matorral","bosque","roca","nieve"]
kn=["frondosa","conífera","palmera","árbol de ribera","arbusto","cactus","juncos","roca suelta"]
h=lambda s:tuple(int(s[i:i+2],16) for i in (0,2,4))
mix=lambda a,b,t:tuple(round(a[i]+(b[i]-a[i])*t) for i in range(3))
items=[(cn[i],cg[i],h(cc[i]),h(cc[i])) for i in range(12)]
items.append(("arroyo",cg[1],h(cc[7]),h(cc[1])))
items+=[(kn[i],kg[i+1] if len(kg)==9 else kg[i],h(cc[7]),h(kc[i+1])) for i in range(8)]
P=14; S=8*P; cols=7; rows=3; W=cols*(S+40)+40; H=rows*(S+70)+50
im=Image.new('RGB',(W,H),(24,28,36)); d=ImageDraw.Draw(im)
f=ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf",17); fs=ImageFont.truetype("C:/Windows/Fonts/consola.ttf",11)
for k,(name,g,ground,ink) in enumerate(items):
    x=40+(k%cols)*(S+40); y=30+(k//cols)*(S+70)
    dark=mix((0,0,0),ground,0.55); light=mix(ink,(255,255,255),0.45)
    for r in range(8):
        line=(g>>(8*(7-r)))&0xFF
        for b in range(8):
            d.rectangle([x+b*P,y+r*P,x+b*P+P-2,y+r*P+P-2],fill=light if (line>>(7-b))&1 else dark)
    d.text((x,y+S+4),name,font=f,fill=(230,230,230)); d.text((x,y+S+28),"%016X"%g,font=fs,fill=(140,150,165))
im.save(sys.argv[3])
