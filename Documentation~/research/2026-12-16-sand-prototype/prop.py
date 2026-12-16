from b3 import *; import a1
f=ImageFont.truetype('arialbd.ttf',21); g=ImageFont.truetype('arial.ttf',17); P=460
W=Image.new('RGB',(4*(P+10)+10,3*(P+44)+34),'white'); dr=ImageDraw.Draw(W)
def put(I,i,j,t): W.paste(I.resize((P,P)),(10+i*(P+10),36+j*(P+44))); dr.text((10+i*(P+10),8+j*(P+44)),t,font=f,fill='black')
for j,(k,b) in enumerate((('E',(0,290,384)),('B',(300,250,384)))):
    h,s,l,riv,*_=B3(k,amount=.05); z=np.zeros_like(h)
    put(show(h,z,z,riv,P,b),0,j,'Hoy (470 km de ancho)')
    hh,F,_=a1.A(k,share=.015,T=1500); F=np.kron(F,np.ones((2,2)))*(h<0); put(show(h,F>=.5,z,None,P,b),1,j,'A · simular la arena paso a paso')
    put(show(h,s,l,None,P,b),2,j,'B · playa tendida, poca arena')
    h,s,l,*_=B3(k,amount=.2); put(show(h,s,l,None,P,b),3,j,'B · con más arena')
for i,r in enumerate((1,2,3)): put(Image.open('s3/sh%d.png'%r).convert('RGB'),i,2,'78 km · sombreado %d%s'%(r,' (hoy)' if r==1 else ''))
put(Image.open('s3/near.png').convert('RGB'),3,2,'313 km · la app hoy')
dr.text((10,3*(P+44)+6),'Costas reales del mapa de prueba, prototipo fuera de Unity. Amarillo: arena. Verde agua: laguna. Círculos rojos: ríos con arena barrida por las olas. A y B usan cantidades de arena del mismo orden.',font=g,fill='black')
W.save('H5b_propuesta.png'); print(W.size)
