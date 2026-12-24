// Portada: el paseo de Kazemi por 4x4 salas. 1-2 izquierda, 3-4 derecha, 5 abajo; contra el borde, baja. Las salas a oscuras se abren con una bomba.
{ const S=80, svg=document.getElementById('cueva'), txt=document.getElementById('cuenta'); let on, sale, bombas;
  const nueva=()=>{ on=new Map(); bombas=0; let x=Math.floor(Math.random()*4), y=0, d=0, prev=null;
    for(;;){ on.set(y*4+x,prev); const r=1+Math.floor(Math.random()*5); if(!d) d=r<=2?-1:1; const dx=r===5?0:d;
      prev=[x,y]; if(!dx||x+dx<0||x+dx>3){ if(y===3) break; y++; d=0; } else x+=dx; }
    sale=y*4+x; pinta(); };
  const pinta=()=>{ let h='', k=[...on.keys()], entra=k[0];
    for(let i=0;i<16;i++){ const x=i%4*S,y=Math.floor(i/4)*S,v=on.get(i);
      h+=`<rect class="${v===undefined?'roca':v==='bomba'?'rota':'sala'}" data-i="${i}" x="${x+3}" y="${y+3}" width="${S-6}" height="${S-6}" rx="7"/>`; }
    for(const [i,p] of on) if(p&&p!=='bomba') h+=`<line class="paso" x1="${p[0]*S+40}" y1="${p[1]*S+40}" x2="${i%4*S+40}" y2="${Math.floor(i/4)*S+40}"/>`;
    const t=(i,s,dy)=>`<text x="${i%4*S+40}" y="${Math.floor(i/4)*S+dy}">${s}</text>`;
    svg.innerHTML=h+t(entra,'entrada',24)+t(sale,'salida',66);
    const c=16-on.size; txt.textContent=`${on.size-bombas} salas seguidas llevan a la salida. ${c?`Las otras ${c} no prometen nada: toca una para abrirla con una bomba.`:'Ya no queda nada cerrado.'}`; };
  svg.addEventListener('click',e=>{ const i=+e.target.dataset?.i; if(e.target.dataset?.i&&!on.has(i)){ on.set(i,'bomba'); bombas++; pinta(); } });
  document.getElementById('otra').addEventListener('click',nueva); nueva(); }
