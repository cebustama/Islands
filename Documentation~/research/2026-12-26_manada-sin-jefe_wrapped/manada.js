// Réplica de juguete de la huida de los guanacos de NoiseLab (0.14.42): Act, Flee, Graze y Learn (solo la vista) de
// NoiseLab.Animals.cs y SenseRule.cs, en un prado llano con matas que no dejan pasar. Los términos junta y rumbo son la propuesta.
const Manada=(()=>{
const M=1.19,TICK=.5,STEP=Math.exp(3.5*.05);
const dir=d=>[d===0||d===3||d===5?-1:d===2||d===4||d===7?1:0,d<3?-1:d<5?0:1];
function rnd(s){let a=s>>>0;return()=>{a=a+0x6D2B79F5>>>0;let t=Math.imul(a^a>>>15,1|a);t=t+Math.imul(t^t>>>7,61|t)^t;return((t^t>>>14)>>>0)/4294967296}}
function nueva(seed,op={}){
 const r=rnd(seed),N=op.N||260,W={seed,r,N,t:0,rest:0,wall:new Uint8Array(N*N),a:[],junta:op.junta||0,rumbo:op.rumbo||0,vuelve:op.vuelve||0,p:{},chase:op.chase??30};
 const c=N/2,matas=op.matas??60;
 for(let m=0;m<matas;m++){const x=r()*N|0,y=r()*N|0,R=1+r()*4;for(let j=-5;j<=5;j++)for(let i=-5;i<=5;i++){const X=x+i,Y=y+j;if(i*i+j*j<=R*R&&X>=0&&Y>=0&&X<N&&Y<N&&Math.hypot(X-c,Y-c)>8)W.wall[Y*N+X]=1}}
 const n=op.n||3+(r()*3|0);let g=0;
 while(W.a.length<n&&g++<200){const x=c+(W.a.length?(r()*11|0)-5:0),y=c+(W.a.length?(r()*11|0)-5:0);if(W.wall[y*N+x]||W.a.some(o=>o.x===x&&o.y===y))continue;
  W.a.push({id:W.a.length+1,x,y,fx:r()<.5?-1:1,fy:0,turns:r()*8|0,wait:r()*2,does:'pasta',warned:false,run:false,k:{sure:0,x:0,y:0}})}
 const ang=r()*Math.PI*2,far=(op.far||35)/M;W.p={x:c+Math.cos(ang)*far,y:c+Math.sin(ang)*far,move:true};return W}
const free=(W,x,y)=>x>=0&&y>=0&&x<W.N&&y<W.N&&!W.wall[y*W.N+x];
const stepOf=(W,a,dx,dy)=>!free(W,a.x+dx,a.y+dy)||W.a.some(o=>o!==a&&o.x===a.x+dx&&o.y===a.y+dy)?0:M*(dx&&dy?Math.SQRT2:1)*STEP/1.35;
const mid=(W,a)=>{let x=0,y=0;for(const g of W.a){x+=g.x-a.x;y+=g.y-a.y}return[x/W.a.length,y/W.a.length]};
function go(a,dx,dy,run,s){a.x+=dx;a.y+=dy;a.fx=dx;a.fy=dy;a.run=run;return s}
function flee(W,a){const k=a.k,kx=k.x-a.x,ky=k.y-a.y,now=Math.hypot(kx,ky),[mx,my]=mid(W,a);let hx=0,hy=0;
 for(const g of W.a)if(g!==a&&g.does==='huye'){const l=Math.hypot(g.fx,g.fy)||1;hx+=g.fx/l;hy+=g.fy/l}const hl=Math.hypot(hx,hy)||1;
 let best=-1e9,b=null;for(let d=0;d<8;d++){const[dx,dy]=dir(d),s=stepOf(W,a,dx,dy)*.45;if(!s)continue;let shut=0;for(let q=2;q<=4;q++)if(!free(W,a.x+dx*q,a.y+dy*q))shut++;
  let v=Math.hypot(kx-dx,ky-dy)-now-.4*s-.3*shut+(dx===a.fx&&dy===a.fy?.15:0);
  if(W.junta){const w=Math.hypot(mx,my),z=Math.hypot(mx-dx,my-dy);if(z>3)v+=W.junta*(w-z)}
  if(W.rumbo)v+=W.rumbo*(dx*hx+dy*hy)/hl/Math.hypot(dx,dy);
  if(v>best){best=v;b=[dx,dy,s]}}
 if(!b){a.run=false;return .5}return go(a,b[0],b[1],true,b[2])}
function graze(W,a){a.turns++;a.run=false;const[mx,my]=mid(W,a);if(a.turns%5&&!(W.vuelve&&Math.hypot(mx,my)*M>W.vuelve))return 1.5;let best=-1e9,b=null;
 for(let d=0;d<8;d++){const[dx,dy]=dir(d),s=stepOf(W,a,dx,dy);if(!s)continue;const v=1+.6*(W.r()*16|0)/15-.15*Math.max(0,Math.hypot(mx-dx,my-dy)-5)-.1*s;if(v>best){best=v;b=[dx,dy,s]}}
 return b?go(a,b[0],b[1],false,b[2]):1}
function act(W,a){const k=a.k,s=Math.min(1,k.sure/100);let best=.28,does='pasta';const w=(n,v)=>{if(v>best){best=v;does=n}};
 if(k.sure>=25){const far=Math.max(M,M*Math.hypot(k.x-a.x,k.y-a.y)),near=Math.min(1,Math.max(0,1.25-far/42));
  if(k.sure<75)w('mira',.3+.35*s);else{w('vigila',.35*s+.12);if(!a.warned)w('avisa',.98*.7*s)}
  w('huye',.7*s*near+(a.does==='huye'?.3:0))}
 a.does=does;
 if(does==='huye')return flee(W,a);if(does==='pasta'){a.warned=false;return graze(W,a)}
 a.run=false;const dx=Math.sign(Math.round(k.x-a.x)),dy=Math.sign(Math.round(k.y-a.y));if(dx||dy){a.fx=dx;a.fy=dy}
 if(does==='avisa'){a.warned=true;for(const g of W.a)if(g!==a){g.warned=true;if(g.k.sure<75){g.k.sure=80;g.k.x=k.x;g.k.y=k.y}}}
 return 1}
function learn(W,a){const dx=W.p.x-a.x,dy=W.p.y-a.y,d=Math.max(1,Math.hypot(dx,dy)),far=d*M,still=!a.run&&a.does!=='pasta';
 const faces=still||(a.fx*dx+a.fy*dy)/(Math.hypot(a.fx,a.fy)*d)>=-.90631,see=faces?75*(W.p.move?1:.35)/far:0,k=a.k;
 if(see>1){k.sure=Math.min(100,k.sure+28*Math.min(see-1,2)*TICK);k.x=Math.round(W.p.x);k.y=Math.round(W.p.y)}else k.sure=Math.max(0,k.sure-2.5*TICK)}
function tick(W){W.t+=TICK;W.p.move=W.t<W.chase;
 if(W.p.move){let n=W.a[0],m=1e9;for(const a of W.a){const d=Math.hypot(a.x-W.p.x,a.y-W.p.y);if(d<m){m=d;n=a}}if(m>2){const v=TICK/STEP/M;W.p.x+=(n.x-W.p.x)/m*v;W.p.y+=(n.y-W.p.y)/m*v}}
 for(const a of W.a)learn(W,a);for(const a of W.a){a.wait-=TICK;for(let q=0;a.wait<=0&&q<4;q++)a.wait+=act(W,a)}}
const ancho=W=>{let m=0;for(const a of W.a)for(const b of W.a)m=Math.max(m,Math.hypot(a.x-b.x,a.y-b.y));return m*M};
const solo=W=>Math.max(...W.a.map(a=>Math.min(...W.a.filter(b=>b!==a).map(b=>Math.hypot(a.x-b.x,a.y-b.y)))))*M;
const lejos=W=>Math.min(...W.a.map(a=>Math.hypot(a.x-W.p.x,a.y-W.p.y)))*M;
return{nueva,tick,ancho,solo,lejos,M}})();
if(typeof module!=='undefined')module.exports=Manada;
