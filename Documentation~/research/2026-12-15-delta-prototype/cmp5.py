import numpy as np, time
from PIL import Image, ImageDraw, ImageFont
import rcm4, mb, mfd
from v6 import setup,lobes,base,curves
s=setup('a','L'); n=s['w']*s['h']; f=ImageFont.truetype('arial.ttf',21); g=ImageFont.truetype('arial.ttf',17); P=560
im=Image.new('RGB',(3*P+40,2*P+130),'white'); dr=ImageDraw.Draw(im)
def put(a,i,j,t): im.paste(a,(10+i*(P+10),36+j*(P+46))); dr.text((10+i*(P+10),8+j*(P+46)),t,font=f,fill='black')
far=(0,0,256); near=(112,92,64); flat=np.where(s['WO']>=0,50,-50.)
q=rcm4.net(s,theta=2.0,blur=.5)[0]; a=base(s,flat,far,P); curves(a,s,q,far,P,100,.35); put(a,0,0,'A · paquetes al azar (lo de antes) · 600 ms')
mb.inlets=set((s['iy']*s['w']+s['ix']).tolist()); f0=s['phi']/s['phi'].max(); noise=.4+1.2*np.random.RandomState(9).rand(n)
r=mb.grow(f0,s['wa'],s['ou'],s['w'],s['h'],s['ix'],s['iy'],s['inl'][:,2],2.5,noise,6,1500,1.6,0,14,8); F,E=mb.arms(s,r,None); a=base(s,flat,far,P); mb.drawarms(a,s,F,E,far,P); put(a,1,0,'B · frontera móvil (Ke 2019) · 1.200 ms')
wa=s['wa']&((s['phi']>0)|s['ou']); o=np.nonzero(wa)[0]; o=o[np.argsort(-s['phi'][o],kind='stable')]
def net(th): return mfd.share(s['phi'],o,s['rank'],s['wa'],s['ou'],s['w'],s['h'],s['ix'],s['iy'],s['inl'][:,2],40,th,.6,.3,1+.6*(np.random.RandomState(9).rand(n)-.5)*2,.3,.5,mfd.DX,mfd.DY,mfd.DL).reshape(s['h'],s['w'])*s['inl'][:,2].sum()
for th,amp,c,t in((1.5,9,((2,0,far,'C · reparto directo del agua · 150 ms'),(1,1,near,'C a 313 km · manda el río')),0),(2.3,4,((0,1,far,'C · mandan las olas'),(2,1,near,'C a 313 km · mandan las olas')),0)):
    q=net(th); ld=lobes(s,q,amp)
    for i,j,b,t in c:
        a=base(s,ld,b,P); curves(a,s,q,b,P,100,.35)
        if b is far: k=P/256; ImageDraw.Draw(a).rectangle((near[0]*k,P-(near[1]+64)*k,(near[0]+64)*k,P-near[1]*k),outline='white',width=2)
        put(a,i,j,t)
dr.text((10,2*P+95),'Prototipos fuera de Unity (Numba, un hilo, PC) sobre los mismos datos del mapa de prueba. Recuadro blanco = ventana de 313 km.',font=g,fill='black')
im.save('H4b_metodos.png')
