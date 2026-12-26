// node medir.js : las tablas de la página. 300 partidas por fila; unos 20 s.
const S=require('./manada.js'),q=(v,p)=>{v=[...v].sort((a,b)=>a-b);return v[v.length*p|0].toFixed(0)},G=300;
for(const[c,far,chase]of[['de lejos (35 m)',35,30],['por sorpresa (8 m)',8,30],['3 minutos detras',35,180]])
for(const[n,junta,vuelve]of[['hoy',0,0],['junta .25',.25,0],['junta .5',.5,0],['junta .25 y vuelve',.25,12],['junta .5 y vuelve',.5,12]]){
 let rota=0,suelta=0;const re=[],ce=[];for(let s=1;s<=G;s++){const W=S.nueva(s*7919,{junta,vuelve,far,chase,matas:60,N:400});let so=0,last=0,m=1e9;for(let t=0;t<1200;t++){S.tick(W);so=Math.max(so,S.solo(W));m=Math.min(m,S.lejos(W));if(S.ancho(W)>15)last=W.t}if(so>25)rota++;if(last>=599)suelta++;re.push(last);ce.push(m)}
 console.log(c,'|',n,'| se rompe',(100*rota/G).toFixed(0)+'%','| suelta a los 10 min',(100*suelta/G).toFixed(0)+'%','| vuelve a estar junta, mediana s',q(re,.5),'| lo mas cerca, mediana m',q(ce,.5))}
