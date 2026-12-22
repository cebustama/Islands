// node prueba.js: distancias a las que se nota, y qué sale cuando nadie lo escribió.
const S = require('./sentidos.js'), f = v => v.toFixed(1);
const alcance = (op, o, b, dir) => { const m = S.mundo(1, {llano: true, rio: false, rumbo: 0, u: 3, ...op}); if (op.suelo) m.mapa.fill(op.suelo); if (op.rio2) m.rio.fill(op.rio2); let r = {};
  for (const k of ['ve', 'oye', 'huele']) { r[k] = 0; for (let d = 1; d <= 90; d += 1) { const O = {sp: o, x: 0, y: 0, andar: 'quieto', dx: 1, dy: 0, cree: {}}, B = {sp: b[0], x: d * dir, y: 0, andar: b[1], dx: 1, dy: 0}; m.mapa.length; 
    const D = d * S.M, v = k === 've' ? S.ESPECIES[o].vista * Math.pow(S.LUZ[m.luz], S.ESPECIES[o].noche) * S.ANDAR[b[1]].v * S.ESPECIES[b[0]].tam * (S.ANDAR[b[1]].bajo ? S.SUELO[m.mapa[0]].agacha : S.SUELO[m.mapa[0]].tapa) * Math.pow(S.SUELO[m.mapa[0]].ve, d - 1) : k === 'oye' ? (B.x = 0, S.oido(m, O, B)) : S.olfato(m, O, {...B, x: d * dir}); if (v >= D) r[k] = D; } }
  return `ve ${f(r.ve)}  oye ${f(r.oye)}  huele ${f(r.huele)}`; };
console.log('— ¿desde dónde te nota? (m; llano, viento de 3 m/s)');
for (const o of ['guanaco', 'puma', 'persona']) for (const a of ['corre', 'paso', 'sigilo', 'quieto']) if (o !== 'persona') console.log(o.padEnd(8), 'a ti,', a.padEnd(7), 'viento hacia él:', alcance({}, o, ['persona', a], -1), '| al revés:', alcance({}, o, ['persona', a], 1));
for (const a of ['corre', 'paso', 'sigilo', 'quieto']) console.log('tú a un puma,', a.padEnd(7), alcance({}, 'persona', ['puma', a], 1), '| en quila', alcance({suelo: 'q'}, 'persona', ['puma', a], 1), '| de noche', alcance({luz: 'luna'}, 'persona', ['puma', a], 1));
console.log('puma a ti con luna  ', alcance({luz: 'luna'}, 'puma', ['persona', 'paso'], 1)); 
for (const s of ['.', ',', 'h', 'm', 'q']) console.log('guanaco oye tu paso en', S.SUELO[s].n.padEnd(9), alcance({suelo: s}, 'guanaco', ['persona', 'paso'], 1), '| junto al río', alcance({suelo: s, rio2: 2}, 'guanaco', ['persona', 'paso'], 1));

const cuenta = {}, suma = k => cuenta[k] = (cuenta[k] || 0) + 1;
console.log('\n— puma y tres guanacos, sin nadie más: 200 semillas, 5 minutos');
let huella = 0, dist = {}, t0 = performance.now(), seg = 0;
const corre = s => { const m = S.mundo(s), a = S.azar(s, 40) * 6.28; const cx = 16 + Math.round(9 * Math.cos(a)), cy = 16 + Math.round(9 * Math.sin(a)); S.pon(m, 'puma', 32 - cx, 32 - cy, {hambre: .5 + .5 * S.azar(s, 41)}); for (let g = 0; g < 3; g++) S.pon(m, 'guanaco', cx + g * 2 - 2, cy + g % 2 * 2); S.pasa(m, 300); return m; };
for (let s = 0; s < 200; s++) { const m = corre(s), n = corre(s); if (JSON.stringify(m.sucesos) !== JSON.stringify(n.sucesos)) huella++; seg += 600; const q = new Set(m.sucesos.map(e => e.q + (e.a ? ':' + e.a : '') + (m.seres[e.quien].sp[0]))); for (const k of q) suma(k);
  const p = m.sucesos.find(e => e.q === 'sabe' && m.seres[e.quien].sp === 'guanaco'); if (p) (dist[p.por] = dist[p.por] || []).push(p.d); }
console.log(cuenta, 'partidas distintas al repetir:', huella); for (const k in dist) { dist[k].sort((a, b) => a - b); console.log('el primer guanaco que lo sabe, por', k, dist[k].length, 'veces, mediana', f(dist[k][dist[k].length >> 1]), 'm'); }
console.log('coste (JavaScript):', ((performance.now() - t0) / seg * 1000).toFixed(1), 'µs por segundo del mundo, 4 animales');
