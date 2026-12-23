// node reaccion.js: ir en sigilo y cambiar al notar al puma. Con la regla ya aceptada: agacharse no lo tienta.
const S = require('./sentidos.js'), SEM = 150;
for (const [nombre, luego] of [['anda siempre', 'siempre'], ['sigilo siempre', 'sigilo'], ['al notarlo, anda', 'paso'], ['al notarlo, corre', 'corre'], ['al notarlo, de pie y lo mira', 'mira'], ['lo mira; si se aleja, anda', 'mira y anda']]) { let pilla = 0, cruza = 0, at = 0, noto = 0, seg = 0;
  for (let s = 0; s < SEM; s++) { const m = S.mundo(s), a = S.azar(s, 50) * 6.283; S.pon(m, 'persona', 3, 16); const p = S.pon(m, 'puma', 12 + Math.round(4 * Math.cos(a)), 16 + Math.round(8 * Math.sin(a)), {hambre: .6 + .4 * S.azar(s, 51)}); let n = false;
    for (let t = 0; t < 120 && !m.yo.presa && m.yo.x < 29; t++) { const k = m.yo.cree[p.id], ya = k && k.c >= S.ALGO && k.hace < 5, d = ya ? S.metros(m.yo, k) : 99; if (ya) n = true;
      if (ya && (luego === 'mira' && d < 14 || luego === 'mira y anda' && (d < 8 || k.ataque && k.hace < 3))) { m.yo.dx = Math.sign(k.x - m.yo.x); m.yo.dy = Math.sign(k.y - m.yo.y); k.ataque = false; S.espera(m, 2); continue; }
      const q = S.camino(m, m.yo, x => x >= 29), g = luego === 'siempre' ? 'paso' : !ya ? 'sigilo' : luego.startsWith('mira') ? 'paso' : luego; if (!q || !S.anda(m, q.x - m.yo.x, q.y - m.yo.y, g)) S.espera(m, 1); }
    pilla += !!m.yo.presa; cruza += m.yo.x >= 29; noto += n; seg += m.t; at += m.sucesos.some(e => e.a === 'atacar'); }
  console.log(nombre.padEnd(30), 'lo nota', noto, '· ataca', at, '· alcanza', pilla, '· cruza', cruza, 'de', SEM, '· dura', Math.round(seg / SEM), 's'); }
