// Bandada al modo de la serie (partes 2 a 7): vecinos a 1,5; evitar a 0,75; empuje 10; tope 5; quedarse a 15 del centro.
// El giro suave de la cohesión (parte 5B) es una versión simple, con memoria propia de cada una.
const Bandada=(()=>{
function rnd(s){let a=s>>>0;return()=>{a=a+0x6D2B79F5>>>0;let t=Math.imul(a^a>>>15,1|a);t=t+Math.imul(t^t>>>7,61|t)^t;return((t^t>>>14)>>>0)/4294967296}}
function nueva(n,seed){const r=rnd(seed||1),a=[];for(let i=0;i<n;i++){const q=Math.sqrt(r())*11,t=r()*6.2832,u=r()*6.2832;a.push({x:q*Math.cos(t),y:q*Math.sin(t),ux:Math.cos(u),uy:Math.sin(u)})}return a}
const tope=(x,y,w)=>{const l=Math.hypot(x,y);return l>1?[x/l*w,y/l*w]:[x*w,y*w]};
function paso(A,o,dt){const M=A.map(a=>{let n=0,cx=0,cy=0,ax=0,ay=0,k=0,ex=0,ey=0;
 for(const b of A){if(b===a)continue;const dx=b.x-a.x,dy=b.y-a.y,d=dx*dx+dy*dy;if(d>2.25)continue;n++;cx+=dx;cy+=dy;ax+=b.ux;ay+=b.uy;if(d<.5625){k++;ex-=dx;ey-=dy}}
 let mx=0,my=0;const mas=(x,y,w)=>{const p=tope(x,y,w);mx+=p[0];my+=p[1]};
 if(o.junta&&n){const s=o.rumbo?.25:1;mas(a.ux*(1-s)+cx/n*s,a.uy*(1-s)+cy/n*s,o.junta)}
 if(o.rumbo)n?mas(ax/n,ay/n,o.rumbo):mas(a.ux,a.uy,o.rumbo);
 if(o.evita&&k)mas(ex/k,ey/k,o.evita*1);
 const R=Math.hypot(a.x,a.y)/15;if(o.centro&&R>.9)mas(-a.x*R*R,-a.y*R*R,o.centro);
 mx*=10;my*=10;const l=Math.hypot(mx,my);return l>5?[mx/l*5,my/l*5]:[mx,my]});
 A.forEach((a,i)=>{const[x,y]=M[i],l=Math.hypot(x,y);if(l>1e-6){a.ux=x/l;a.uy=y/l}a.x+=x*dt;a.y+=y*dt})}
function mira(A){let s=0,v=0,n=0;for(const a of A){let x=0,y=0,k=0,m=1e9;for(const b of A){if(a===b)continue;const d=Math.hypot(a.x-b.x,a.y-b.y);if(d<m)m=d;if(d<1.5){k++;x+=b.ux;y+=b.uy}}v+=m;if(k){s+=(x*a.ux+y*a.uy)/k;n++}}return{rumbo:n?s/n:0,cerca:v/A.length,con:n/A.length,lejos:Math.max(...A.map(a=>Math.hypot(a.x,a.y)))}}
return{nueva,paso,mira}})();
if(typeof module!=='undefined')module.exports=Bandada;
