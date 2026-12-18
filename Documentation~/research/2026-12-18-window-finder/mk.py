import re,sys
base="NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=5.141;y=0.156;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;ch=1;sd=0.6;mo=0.5;me=0.6;gu=0.7;gd=0.5;sh=1;ov=rivers:1;v=2:relief,waves;xf=-767,-562"
def code(win=None, **kv):
    c=base
    if win:
        c=re.sub(r";xf=[^;]*","",c); c=re.sub(r";x=[^;]*",";x=%s"%win[0],c); c=re.sub(r";y=[^;]*",";y=%s"%win[1],c)
    for k,v in kv.items():
        if "_" in k:
            k,i=k.split("_"); i=int(i); m=re.search(r";%s=([^;]*)"%k,c); p=m.group(1).split(","); p[i]=str(v); v=",".join(p)
        if ";%s="%k not in c: c=c.replace(";sh=",";%s=%s;sh="%(k,v))
        else: c=re.sub(r";%s=[^;]*"%k,";%s=%s"%(k,v),c)
    return c
mouth=("6.124","5.809"); bars=("-12.925","-4.706"); plain=("5.078","0.172"); steep=("-14.547","5.453")
J=[("rv","Rivers",4,None,"rv_0",500,5000),("ev","Rivers",4,None,"rv_1",0.1,0.9),("lk","Rivers",4,None,"rv_2",0.005,0.08),
("ag","Rivers",1,None,"er_0",0,0.98),("wa","Rivers",1,None,"er_1",0,1),("ca","Rivers",1,None,"er_2",0,1),("rk","Relief",4,None,"er_3",0,1),("se","Sediment",1,None,"er_5",0,1),
("rw","Rivers",1,None,"rv_0",100,5000),("ah","Relief",1,None,"er_0",0,0.98),("wr","Relief",1,None,"er_1",0,1),("cr","Relief",1,None,"er_2",0,1),
("sr","Rivers",1,None,"sr",0,0.06),("dl","Rivers",0.25,mouth,"dl",0,0.8),("wv","Rivers",0.25,mouth,"wv",0,1),("ch","Rivers",0.0625,mouth,"ch",0,1),
("sd","Rivers",0.0625,bars,"sd",0,1),("mo","Rivers",0.015625,mouth,"mo",0,1),("me","Rivers",0.0625,plain,"me",0,1),("gu","Rivers",0.015625,None,"gu",0,1),("gd","Ground",0.00390625,steep,"gd",0,1)]
only=sys.argv[2:] 
with open(sys.argv[1],"w") as f:
    for n,col,z,win,k,a,b in J:
        if only and n not in only: continue
        for s,v in (("A",a),("B",b)): f.write("%s%s|big|%s|%s|%s\n"%(n,s,z,col,code(win,**{k:v})))
