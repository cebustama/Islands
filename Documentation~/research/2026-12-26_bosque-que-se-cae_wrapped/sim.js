/* Réplica del bosque de la serie (reglas y orden de los videos). La hierba es un número; cada conejo y cada lobo, su hambre.
   Coincide con sus pantallas: turno 85 (86.702 / 4 / 22) y turno 100 (456.768 / 468 / 33). */
function bosque(o){
  const T=o.T||200, cap=o.cap||20000, jit=o.azar?5:0; let s=(o.seed||1)>>>0;
  const rnd=()=>{s=(s+0x6D2B79F5)>>>0;let t=Math.imul(s^s>>>15,1|s);t=t+Math.imul(t^t>>>7,61|t)^t;return((t^t>>>14)>>>0)/4294967296};
  const hambre=()=>5+(jit?(Math.floor(rnd()*3)-1)*jit:0);
  let g=o.g??20, R=Array(o.r??10).fill(0), W=Array(o.w??5).fill(0); const h=[[g,R.length,W.length]];
  for(let t=1;t<=T;t++){
    if(t%5===0) g+=o.fija?o.fija:Math.floor(g/6)*6;
    if(t%10===0){const n=Math.floor(R.filter(x=>x<50).length/o.padres)*o.crias;for(let i=0;i<n;i++)R.push(0)}
    const r2=[]; for(let x of R){x+=hambre(); if(x>=100)continue; if(x>=25&&g>0){g--;x-=20} r2.push(x)} R=r2;
    if(t%20===0){const n=Math.floor(W.filter(x=>x<100).length/2);for(let i=0;i<n;i++)W.push(0)}
    let k=0; const L=W.map(x=>({x})), M=new Set();
    for(let i=0;i<L.length;i++){const w=L[i];w.x+=hambre(); if(w.x>=200){M.add(w);continue}
      if(w.x>=o.umbral){ if(R.length-k>(o.refugio||0)){k++;w.x-=40} else if(R.length-k===0){M.delete(L[0]);L.shift();w.x-=75} } }
    R=R.slice(k); W=L.filter(w=>!M.has(w)).map(w=>w.x);
    h.push([g,R.length,W.length]);
    if(R.length>cap||W.length>cap||(!R.length&&!W.length)) break;
  }
  return h;
}
if(typeof module!=='undefined') module.exports=bosque;
