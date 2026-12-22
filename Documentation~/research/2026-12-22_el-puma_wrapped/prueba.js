// node prueba.js: cuatro maneras de jugar, tres sitios, y dos pasadas que deben dar lo mismo.
const P = require('./puma.js'), D8 = [[0,-1],[1,0],[0,1],[-1,0],[1,-1],[1,1],[-1,1],[-1,-1]];
const pasos = (s, atras) => D8.map(([x, y]) => ({t: 'paso', x, y, atras})).filter(a => !P.puede(s, a));
const ir = s => { const f = P.fuego(s), d = {}, q = [f]; d[f] = 0; while (q.length) { const p = q.shift(); for (const [x, y] of D8) { const n = [p[0]+x, p[1]+y]; if (n in d || !P.pisa(P.at(s, ...n))) continue; d[n] = d[p] + 1; q.push(n); } }
  return pasos(s).sort((a, b) => (d[[s.yo[0]+a.x, s.yo[1]+a.y]] ?? 99) - (d[[s.yo[0]+b.x, s.yo[1]+b.y]] ?? 99))[0]; };
const lejos = (s, atras) => pasos(s, atras).sort((a, b) => P.larga([s.yo[0]+b.x, s.yo[1]+b.y], s.puma) - P.larga([s.yo[0]+a.x, s.yo[1]+a.y], s.puma))[0];
const esquiva = s => pasos(s).filter(a => P.tiempo(s, a) <= P.AVISO && !s.salto.some(p => p[0] === s.yo[0]+a.x && p[1] === s.yo[1]+a.y))[0];
const M = { correr: s => lejos(s) || {t: 'espera'}, quieto: () => ({t: 'espera'}), 'a la fogata sin mirar': s => ir(s) || {t: 'espera'},
  'CONAF': s => { const p = {t: 'piedra'}, g = {t: 'planta'}; if (s.salto) return P.puede(s, p) ? esquiva(s) || {t: 'espera'} : p; if (s.oculto) return {t: 'espera'}; if (s.planta < 2) return g; return lejos(s, true) || g; },
  'solo esquivar': s => s.salto ? esquiva(s) || {t: 'espera'} : ir(s) || {t: 'espera'} };
for (const m in M) for (let i = 0; i < 3; i++) { const una = () => { let s = P.nuevo(i), saltos = 0; for (let k = 0; k < 80 && !s.fin; k++) { const h = !!s.salto; s = P.juega(s, M[m](s)); if (s.salto && !h) saltos++; } return [s.fin ? s.fin.t : 'sin acabar', s.heridas + ' heridas', saltos + ' avisos', s.turnos + ' turnos', Math.round(s.seg) + ' s'].join(' · '); };
  const a = una(), b = una(); console.log(m.padEnd(22), P.SITIOS[i].nombre.padEnd(17), a, a === b ? '' : 'NO REPITE'); }
let malos = 0, s; for (let g = 0; g < 3000; g++) { s = P.nuevo(g % 3); for (let k = 0; k < 60 && !s.fin; k++) { const o = [...pasos(s), ...pasos(s, true), ...['planta', 'piedra', 'espera'].map(t => ({t})).filter(a => !P.puede(s, a))]; s = P.juega(s, o[(g * 7919 + k * 104729) % o.length]); if (P.at(s, ...s.puma) === 'X' || !P.pisa(P.at(s, ...s.yo)) || (s.puma + '' === s.yo + '')) malos++; } }
console.log('estados imposibles en 3000 partidas:', malos);
