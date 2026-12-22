// node sigilo.js: ¿por qué el sigilo sale peor que andar frente al puma? Se quita una causa cada vez.
const fs = require('fs'), src = fs.readFileSync(__dirname + '/../2026-12-22_sentidos_wrapped/sentidos.js', 'utf8');
const hace = f => { const m = {exports: {}}; new Function('module', f(src))(m); return m.exports; };
const cambia = (a, b) => s => { if (!s.includes(a)) throw a; return s.replace(a, b); };
const agacha = cambia("'sigilo' ? 1.2", "'sigilo' ? 1");
const casos = {'como está': s => s, 'sigilo igual de rápido que andar': cambia('db: -10, t: 2, bajo', 'db: -10, t: 1, bajo'), 'agacharse no tienta': agacha, 'las dos': s => agacha(cambia('db: -10, t: 2, bajo', 'db: -10, t: 1, bajo')(s))};
const SEM = 150;
for (const [n, f] of Object.entries(casos)) { const S = hace(f); for (const andar of ['paso', 'sigilo']) { let pilla = 0, sabe = 0, at = 0, seg = 0, cruza = 0;
  for (let s = 0; s < SEM; s++) { const m = S.mundo(s), a = S.azar(s, 50) * 6.283; S.pon(m, 'persona', 3, 16); const p = S.pon(m, 'puma', 12 + Math.round(4 * Math.cos(a)), 16 + Math.round(8 * Math.sin(a)), {hambre: .6 + .4 * S.azar(s, 51)});
    for (let t = 0; t < 90 && !m.yo.presa && m.yo.x < 29; t++) { const q = S.camino(m, m.yo, x => x >= 29); if (!q || !S.anda(m, q.x - m.yo.x, q.y - m.yo.y, andar)) S.espera(m, 1); }
    pilla += !!m.yo.presa; cruza += m.yo.x >= 29; seg += m.t; sabe += m.sucesos.some(e => e.quien === p.id && e.q === 'sabe'); at += m.sucesos.some(e => e.a === 'atacar'); }
  console.log(n.padEnd(33), andar.padEnd(7), 'te descubre', sabe, '· ataca', at, '· alcanza', pilla, '· cruza', cruza, '· dura', Math.round(seg / SEM), 's'); } }
