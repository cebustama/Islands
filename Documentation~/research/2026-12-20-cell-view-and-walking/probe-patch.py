import sys,io
nl,pr=sys.argv[1],sys.argv[2]
s=io.open(nl,newline='',encoding='utf-8').read()
a="        int n = BigN, bh = bigScale == PlanetScale ? BigN / 2 : BigN, cells = n * bh;"
assert s.count(a)==1
s=s.replace(a,"        int n = ProbeN, bh = bigScale == PlanetScale ? BigN / 2 : ProbeN, cells = n * bh; // PROBE 5a")
b="    const int BigN = 512, WorldScale = 16;"
assert s.count(b)==1
s=s.replace(b,b+"\n    internal static int ProbeN = BigN; // PROBE 5a: not in the repo")
p=io.open(pr,newline='',encoding='utf-8').read()
hook='                else if (p[1] == "path") log += PathOut(nl);'
assert p.count(hook)==1
p=p.replace(hook,'                else if (p[1] == "walk") log += Walk(nl, dir, p[0]);\n'+hook)
fn=io.open(sys.argv[3],encoding='utf-8').read()
i=p.rindex('}')
p=p[:i]+fn+p[i:]
io.open(nl,'w',newline='',encoding='utf-8').write(s)
io.open(pr,'w',newline='',encoding='utf-8').write(p)
