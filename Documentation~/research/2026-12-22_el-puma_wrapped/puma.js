// El puma: la prueba de combate propuesta para NoiseLab, en miniatura. Sin dados: el azar cae al empezar (sitio y hambre).
// Los números son nuestros. Segundos de un paso: 1,42 en pasto llano, como StepRule de NoiseLab.
const PUMA = (() => {
  const N = 13, AVISO = 2.2, LETRA = {'.': 'pasto', ',': 'coirón', q: 'quila', T: 'árbol', O: 'peñasco', r: 'piedras', F: 'fogata'};
  const COSTE = {'.': 1, ',': 1.35, q: 3, r: 1.24}, PASO = 1.42;
  const SITIOS = [
    {nombre: 'Pampa', yo: [2, 11], hambre: 48, puma: [8, 5], m: [
      '...,,......,.', '..,,,....,,F.', '.......,.....', '.qq......r...', '.qqq.....,...', '..q....qqq...', '......qqqq...',
      '..r....qq..,.', ',,.........,,', ',,,...T......', '....r........', '.......,,....', '.......,,.r..']},
    {nombre: 'Bosque', yo: [11, 11], hambre: 54, puma: [4, 5], m: [
      '.T.T..T......', 'TF..T...,....', '......T..,,..', 'T..T....r....', '..T.qq.T.....', '.T.qqqq...T..', '...qqq.T.....',
      'T.T.q.....,,.', '......T.O.,..', '.T.T.........', '....r..T.....', '..,,......r..', '..,,,........']},
    {nombre: 'Quilantal', yo: [6, 12], hambre: 58, puma: [6, 5], m: [
      '......F......', '.qq......qq..', 'qqqq....qqqq.', 'qqq..r..qqqqq', '.qq......qqq.', '....qqqqq....', '...qqqqqqq...',
      'q..qqq.qqq..q', 'qq....r....qq', 'qqq..T.....qq', 'qq.....qq..q.', '...r...qq....', '..........r..']}];
  const at = (s, x, y) => x < 0 || y < 0 || x >= N || y >= N ? 'X' : SITIOS[s.i].m[y][x];
  const tapa = c => c === 'T' || c === 'O' || c === 'X';
  const pisa = c => !tapa(c) && c !== 'F';
  const dist = (a, b) => Math.max(Math.abs(a[0] - b[0]), Math.abs(a[1] - b[1]));
  const larga = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]);
  const igual = (a, b) => a[0] === b[0] && a[1] === b[1];
  const fuego = s => { for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) if (at(s, x, y) === 'F') return [x, y]; };
  function linea(a, b, mas) { // las celdas de a hasta b, sin a, y `mas` después
    const n = dist(a, b), L = []; for (let k = 1; k <= n + mas; k++) L.push([Math.round(a[0] + (b[0] - a[0]) * k / n), Math.round(a[1] + (b[1] - a[1]) * k / n)]); return L; }
  const limpia = (s, a, b) => linea(a, b, 0).every(p => !tapa(at(s, ...p)));
  const animo = d => d < 30 ? 'se va' : d < 60 ? 'te observa' : d < 90 ? 'se acerca' : 'se agazapa';

  function nuevo(i) { const e = SITIOS[i]; return {i, yo: [...e.yo], puma: [...e.puma], d: e.hambre, heridas: 0, oculto: true, turnos: 0, seg: 0, sobra: 0,
    planta: 0, usadas: [], salto: null, fin: null, sube: {}, porque: [], nota: 'Algo se movió en la quila, al norte. No lo ves.'}; }
  function mueve(s, v, r) { const a = s.d; s.d = Math.max(0, Math.min(100, s.d + v)); if (s.d !== a) s.porque.push([Math.round(s.d - a), r]); if (s.d > a) s.sube[r] = (s.sube[r] || 0) + s.d - a; }
  const segundos = (s, p, atras) => PASO * COSTE[at(s, ...p)] * (p[0] !== s.yo[0] && p[1] !== s.yo[1] ? Math.SQRT2 : 1) * (atras ? 2 : 1);
  const piedra = s => { for (let y = -1; y <= 1; y++) for (let x = -1; x <= 1; x++) { const p = [s.yo[0] + x, s.yo[1] + y], c = at(s, ...p); if ((c === 'r' || c === 'O') && !s.usadas.includes(p + '')) return p; } return null; };
  function puede(s, a) { // null si vale; si no, por qué no
    if (s.fin) return 'terminado';
    if (a.t === 'piedra') return s.oculto ? 'Aún no lo ves' : piedra(s) ? null : 'No hay piedras a mano';
    if (a.t === 'planta') return s.oculto ? 'Aún no lo ves' : null;
    if (a.t === 'paso') { const p = [s.yo[0] + a.x, s.yo[1] + a.y]; if (!pisa(at(s, ...p))) return 'No se puede pisar';
      if (igual(p, s.puma)) return 'Ahí está el puma'; if (a.atras && larga(p, s.puma) < larga(s.yo, s.puma) - .01) return 'Eso es acercarse'; }
    return null; }
  const tiempo = (s, a) => a.t === 'paso' ? segundos(s, [s.yo[0] + a.x, s.yo[1] + a.y], a.atras) : a.t === 'planta' ? 3 : 2;

  function hace(s, a) {
    if (a.t === 'paso') { const p = [s.yo[0] + a.x, s.yo[1] + a.y], antes = larga(s.yo, s.puma), luego = larga(p, s.puma); s.yo = p; s.planta = 0;
      if (s.oculto) return;
      if (a.atras) mueve(s, -5, 'retroceder mirándolo');
      else if (luego > antes + .3) mueve(s, 14, 'darle la espalda');
      else if (luego < antes - .3) mueve(s, 14, 'acercarte');
      else mueve(s, 12, 'moverte sin mirarlo'); }
    if (a.t === 'planta') mueve(s, -[16, 9, 4, 1][Math.min(3, s.planta++)], 'parecer más grande');
    if (a.t === 'piedra') { s.usadas.push(piedra(s) + ''); mueve(s, -38, 'la pedrada'); }
    if (a.t === 'espera' && !s.oculto) mueve(s, 3, 'quedarte quieto'); }

  function camino(s, meta) { // primer paso hacia donde meta(p) es verdad; no entra en la luz
    const f = fuego(s), ini = s.puma, vi = {[ini]: null}, q = [ini];
    while (q.length) { const p = q.shift(); if (!igual(p, ini) && meta(p)) { let c = p; while (!igual(vi[c], ini)) c = vi[c]; return c; }
      for (const [x, y] of [[0, -1], [1, 0], [0, 1], [-1, 0], [1, -1], [1, 1], [-1, 1], [-1, -1]]) { const n = [p[0] + x, p[1] + y]; if (n in vi || !pisa(at(s, ...n)) || igual(n, s.yo) || dist(n, f) <= 2) continue; vi[n] = p; q.push(n); } }
    return null; }
  function piensa(s, seg) {
    s.sobra = Math.min(6, s.sobra + seg);
    for (let g = 0; g < 12; g++) { const D = dist(s.puma, s.yo);
      if (s.d < 30) { s.fin = {bien: true, t: 'Se va', x: 'Decidió que no valía la pena. Nadie salió herido.'}; return; }
      if (s.oculto) { if (D <= 6 || s.turnos >= 2) { s.oculto = false; s.nota = 'Un puma. Te está mirando.'; } else s.nota = `Algo se mueve en la quila, a ${Math.round(D * 1.19)} metros.`; return; }
      if (s.d >= 90 && D >= 2 && D <= 6 && limpia(s, s.puma, s.yo)) { s.salto = linea(s.puma, s.yo, 1).filter(p => !tapa(at(s, ...p))); s.sobra = 0; s.nota = 'Se agazapa. Va a saltar por la línea roja.'; return; }
      let paso = null; const lejos = s.d >= 90 ? 4 : s.d >= 60 ? 3 : 5;
      if (D > lejos || (s.d >= 90 && !limpia(s, s.puma, s.yo))) paso = camino(s, p => dist(p, s.yo) <= Math.max(2, lejos) && (s.d < 90 || limpia(s, p, s.yo)));
      else if (D < Math.min(3, lejos)) paso = camino(s, p => dist(p, s.yo) >= 3);
      if (!paso) break; const c = .5 * (at(s, ...paso) === 'q' ? 1.4 : 1); if (s.sobra < c) break; s.sobra -= c; s.puma = paso; }
    s.nota = `El puma ${animo(s.d)}.`; }
  function cae(s) { const L = s.salto, k = L.findIndex(p => igual(p, s.yo)); s.salto = null; s.sobra = 0;
    if (k >= 0) { s.heridas++; s.puma = k ? L[k - 1] : s.puma; s.d = 55; s.nota = 'Te alcanzó. Estabas en la línea.'; s.golpe = true;
      if (s.heridas >= 3) { const r = Object.entries(s.sube).sort((a, b) => b[1] - a[1])[0]; s.fin = {bien: false, t: 'Fuera de juego', x: `Lo que más lo animó: ${r ? r[0] : 'el hambre'}. ` + ((r && r[0]) === 'darle la espalda' ? 'Retroceder mirándolo cuesta el doble de tiempo, pero no lo provoca.' : 'Una piedra a mano o plantarte a tiempo lo habrían parado.')}; } }
    else { s.puma = L[L.length - 1]; mueve(s, -30, 'fallar el salto'); s.nota = 'Falló: ya no estabas en la línea.'; } }

  function juega(s0, a) { if (puede(s0, a)) return s0; const s = JSON.parse(JSON.stringify(s0)); s.porque = []; s.golpe = false; const seg = tiempo(s, a); s.turnos++; s.seg += seg;
    if (s.salto) { if (seg <= AVISO) { hace(s, a); if (s.d < 60) { s.salto = null; s.nota = 'Se le quitan las ganas: no salta.'; piensa(s, 0); } else cae(s); } else { s.nota = ''; cae(s); if (!s.fin) s.nota += ` Tu acción pedía ${seg.toFixed(1).replace('.', ',')} s y el aviso dura 2,2.`; } }
    else { hace(s, a); if (!s.oculto && dist(s.yo, s.puma) > 8) mueve(s, -4, 'quedar lejos'); piensa(s, seg); }
    if (!s.fin && dist(s.yo, fuego(s)) <= 2) s.fin = {bien: true, t: 'Llegaste a la fogata', x: 'No entra en la luz. ' + (s.heridas ? `Te costó ${s.heridas} herida${s.heridas > 1 ? 's' : ''}.` : 'Sin un rasguño.')};
    if (s.fin) s.salto = null; return s; }
  return {N, AVISO, SITIOS, LETRA, at, nuevo, juega, puede, tiempo, animo, dist, larga, piedra, fuego, pisa, linea};
})();
if (typeof module !== 'undefined') module.exports = PUMA;
