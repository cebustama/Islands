// Copia de 2026-12-22_sentidos_wrapped/sentidos.js con: línea simétrica, mapas de cada sentido, piedra, aturdir y agazapo con interruptor.
// Los sentidos: una misma regla para quien juega y para los animales, en miniatura (32 x 32 celdas de 1,19 m). No es NoiseLab.
// Cada sentido es un ALCANCE en metros. Si el otro está más cerca que el alcance, la certeza sube; cuanto más adentro, más deprisa.
// Una especie es una fila de números (ESPECIES). No hay código propio de ninguna. El azar cae solo al empezar.
const SENTIDOS = (() => {
  const N = 32, M = 1.19, TIC = 0.5, ALGO = 25, SABE = 75, AVISO = 2.2;
  // s = segundos por celda; ve = parte de la vista que deja pasar; tapa/agacha = cuánto se ve a quien está dentro, de pie y agachado; ruido = dB a 1 m andando
  const SUELO = {
    '.': {n: 'pasto', s: 1.42, ve: 1, tapa: 1, agacha: .75, ruido: 34},
    ',': {n: 'coirón', s: 1.9, ve: .93, tapa: .9, agacha: .4, ruido: 38},
    m: {n: 'matorral', s: 2.2, ve: .7, tapa: .6, agacha: .25, ruido: 44},
    q: {n: 'quila', s: 4.3, ve: .35, tapa: .35, agacha: .1, ruido: 52},
    h: {n: 'hojarasca', s: 1.6, ve: .95, tapa: .9, agacha: .7, ruido: 48},
    '~': {n: 'río', s: 2.8, ve: 1, tapa: .9, agacha: .6, ruido: 50, agua: true},
    T: {n: 'árbol', ve: 0}, O: {n: 'peñasco', ve: 0}};
  const ANDAR = { // cuánto se nota, dB de más, por cuánto se divide la velocidad
    quieto: {v: .35, db: -99, t: 1}, sigilo: {v: .5, db: -10, t: 2, bajo: true}, paso: {v: 1, db: 0, t: 1}, corre: {v: 1.6, db: 10, t: .45}};
  const LUZ = {dia: 1, ocaso: .35, luna: .12, oscuro: .03};
  // vista, nariz: metros en el mejor caso; noche: exponente de la luz (0 = ve igual de noche); oido: dB de más; campo: grados a cada lado; pisa: dB; tam: cuánto se ve
  // presa / teme: qué es el otro para esta especie (0 a 1). memoria: segundos hasta olvidar.
  const ESPECIES = {
    persona: {vista: 55, noche: 1, campo: 100, oido: 0, nariz: 2, rastro: 0, pisa: 0, tam: 1, vel: 1, memoria: 60, olor: 1, presa: {}, teme: {}},
    puma: {vista: 55, noche: .3, campo: 100, oido: 8, nariz: 14, rastro: 240, pisa: -14, tam: .75, vel: 1.25, memoria: 90, olor: .7, ataca: 6, presa: {guanaco: 1, persona: .55}, teme: {persona: .45}},
    guanaco: {vista: 75, noche: .5, campo: 155, oido: 8, nariz: 45, rastro: 0, pisa: 2, tam: 1.1, vel: 1.35, memoria: 40, olor: 1, pasta: true, avisa: true, presa: {}, teme: {puma: 1, persona: .7}}};
  const dentro = (x, y) => x >= 0 && y >= 0 && x < N && y < N, cl = (v, a, b) => v < a ? a : v > b ? b : v;
  const cel = (m, x, y) => dentro(x, y) ? m.mapa[y * N + x] : 'O', suelo = (m, x, y) => SUELO[cel(m, x, y)], pisa = (m, x, y) => dentro(x, y) && !!suelo(m, x, y).s;
  const metros = (a, b) => Math.hypot(a.x - b.x, a.y - b.y) * M;
  const azar = (s, k) => { let h = Math.imul(s + 1, 0x9E3779B1) ^ Math.imul(k + 1, 0x85EBCA77); h ^= h >>> 15; h = Math.imul(h, 0x2C1B3C6D); h ^= h >>> 12; h = Math.imul(h, 0x297A2D39); return ((h ^ h >>> 15) >>> 0) / 4294967296; };

  // ---- los tres sentidos y el rastro: alcance en metros
  function linea(m, a, b) { // lo que deja pasar lo que hay en medio, sin las dos puntas
    if (a.y > b.y || a.y === b.y && a.x > b.x) { const c = a; a = b; b = c; } const n = Math.max(Math.abs(a.x - b.x), Math.abs(a.y - b.y)); let t = 1; // siempre desde el mismo extremo: si yo te veo, tú me ves
    for (let k = 1; k < n && t > .02; k++) t *= suelo(m, Math.round(a.x + (b.x - a.x) * k / n), Math.round(a.y + (b.y - a.y) * k / n)).ve;
    return t; }
  function vista(m, o, b) { const e = ESPECIES[o.sp], q = ANDAR[b.andar], s = suelo(m, b.x, b.y);
    if (o.andar !== 'quieto') { const g = Math.abs(((Math.atan2(b.y - o.y, b.x - o.x) - Math.atan2(o.dy, o.dx)) * 57.2958 + 540) % 360 - 180); if (g > e.campo) return 0; }
    const base = e.vista * Math.pow(LUZ[m.luz], e.noche) * q.v * ESPECIES[b.sp].tam * (q.bajo || b.echado ? s.agacha : s.tapa);
    return base <= M ? 0 : base * linea(m, o, b); }
  const suena = (m, b) => suelo(m, b.x, b.y).ruido + ANDAR[b.andar].db + ESPECIES[b.sp].pisa;
  function fondo(m, o) { // dB que tapan: la calma, el viento, el río y los pasos propios
    let p = 100 + Math.pow(10, (14 + 2.2 * m.viento.u) / 10); const r = m.rio[o.y * N + o.x]; if (r < 99) p += Math.pow(10, (50 - 20 * Math.log10(Math.max(1, r * M))) / 10);
    if (o.andar !== 'quieto') p += Math.pow(10, (suena(m, o) - 8) / 10); return 10 * Math.log10(p); }
  const oido = (m, o, b) => b.andar === 'quieto' ? 0 : Math.pow(10, (suena(m, b) + ESPECIES[o.sp].oido - fondo(m, o)) / 20);
  function olfato(m, o, b) { // una pluma: larga a favor del viento, estrecha de lado, nada en contra
    const S = ESPECIES[o.sp].nariz * ESPECIES[b.sp].olor, u = m.viento.u; if (u < .5) return S * .2;
    const dx = (o.x - b.x) * M, dy = (o.y - b.y) * M, x = dx * m.viento.x + dy * m.viento.y, y = Math.abs(dx * m.viento.y - dy * m.viento.x);
    if (x <= 0) return 2; const an = 1 + .22 * x; return Math.max(2, S * Math.min(1, u / 2.5) / (1 + Math.max(0, u - 6) / 6) * Math.exp(-(y / an) * (y / an))); }
  function siente(m, o, b) { const d = Math.max(M, metros(o, b)); return {d, ve: vista(m, o, b) / d, oye: oido(m, o, b) / d, huele: olfato(m, o, b) / d}; }

  // ---- lo que cree cada uno de cada otro
  const cree = (o, b) => o.cree[b.id] || (o.cree[b.id] = {c: 0, x: b.x, y: b.y, err: 0, hace: 999, por: null, sp: b.sp});
  const redondea = (v, e) => Math.floor(v / (2 * e + 1)) * (2 * e + 1) + e;
  function atiende(m, o, b) { const k = cree(o, b), s = siente(m, o, b), a = Math.max(s.ve, s.oye, s.huele), antes = k.c;
    if (a > 1) { const por = s.ve > 1 ? 've' : s.oye >= s.huele ? 'oye' : 'huele', err = por === 've' ? 0 : por === 'oye' ? cl(Math.round(s.d / M * .35 / Math.min(s.oye, 3)), 1, 5) : 6;
      k.c = Math.min(100, k.c + 28 * Math.min(a - 1, 2) * TIC); k.hace = 0;
      if (por === 've') { k.x = b.x; k.y = b.y; } else if (err <= k.err || k.c < SABE || k.por !== 've') { k.x = cl(redondea(b.x, err), 0, N - 1); k.y = cl(redondea(b.y, err), 0, N - 1); }
      k.err = err; k.por = por; if (por !== 've') k.c = Math.min(k.c, Math.max(antes, SABE + 5)); k.mira = por === 've' && k.c >= ALGO;
      k.meMira = por === 've' && b.cree && b.cree[o.id] && b.cree[o.id].c >= SABE; }
    else { k.hace += TIC; k.mira = false; k.meMira = false; k.c = Math.max(0, k.c - 100 / ESPECIES[o.sp].memoria * TIC); k.err = Math.min(9, k.err + .25 * TIC); }
    if (antes < ALGO && k.c >= ALGO) m.sucesos.push({t: m.t, quien: o.id, q: 'algo', de: b.id, por: k.por, d: s.d});
    if (antes < SABE && k.c >= SABE) m.sucesos.push({t: m.t, quien: o.id, q: 'sabe', de: b.id, por: k.por, d: s.d}); }

  // ---- qué conviene: cada acción vale de 0 a 1 y gana la mayor. Es igual para todas las especies.
  function valora(m, o) { const e = ESPECIES[o.sp], V = [['lo suyo', e.pasta ? .22 + .1 * o.hambre : .24, null]];
    for (const id in o.cree) { const k = o.cree[id]; if (k.c < ALGO || !(k.sp in e.presa || k.sp in e.teme)) continue;
      const d = Math.max(M, metros(o, k)), c = cl(k.c / 100, 0, 1), teme = e.teme[k.sp] || 0, b = m.seres[id];
      if (k.c < SABE) V.push(['mirar', .3 + .35 * c, k]);
      if (teme) { const cerca = cl(1.25 - d / 42, 0, 1), miedo = teme * c * cerca * (k.ataque ? 1.6 : 1); V.push(['huir', Math.min(1, miedo), k]); if (k.c >= SABE) V.push(['vigilar', .5 * teme * c + .12, k]);
        if (e.avisa && k.c >= SABE && !o.aviso) V.push(['avisar', teme * c * .98, k]); }
      const pr = e.presa[k.sp] || 0; if (pr) { const tienta = b && b.sp === 'persona' && k.mira ? (b.andar === 'corre' ? 1.6 : k.meMira ? .55 : 1) : 1, gana = o.hambre * pr * tienta;
        if (k.c >= SABE || k.err <= 3) V.push(['acechar', gana * c * (k.meMira ? .45 : 1), k]);
        else V.push(['buscar', gana * c * .9, k]);
        if (k.mira && d <= e.ataca * M && linea(m, o, k) > .3) V.push(['atacar', Math.min(1, gana * 1.25 * (k.meMira ? .7 : 1)), k]); } }
    if (e.rastro && !V.some(v => v[0] === 'acechar' || v[0] === 'atacar')) { const r = rastro(m, o); if (r) V.push(['seguir el rastro', o.hambre * (e.presa[r.sp] || 0) * .75, r]); }
    return V.sort((a, b) => b[1] - a[1]); }
  function rastro(m, o) { let r = null; for (let y = -1; y <= 1; y++) for (let x = -1; x <= 1; x++) { const h = m.huellas[(o.y + y) * N + o.x + x]; // la casilla guarda solo la hora del último paso
    if (dentro(o.x + x, o.y + y) && h && h.id !== o.id && ESPECIES[o.sp].presa[h.sp] && m.t - h.t < ESPECIES[o.sp].rastro && (!r || h.t > r.t) && !(x === 0 && y === 0)) r = {x: o.x + x, y: o.y + y, t: h.t, sp: h.sp}; } return r && (!o.ultimo || r.t > o.ultimo) ? r : null; }

  // ---- moverse. Para esconderse usa la misma regla al revés: cuánto me notaría el otro en cada casilla
  const D8 = [[0, -1], [1, 0], [0, 1], [-1, 0], [1, -1], [1, 1], [-1, 1], [-1, -1]];
  function camino(m, o, meta, peso, alli) { // Dijkstra corto; devuelve el primer paso. Con `alli`, elige entre las metas la que menos cuesta sumando estar en ella
    const C = new Float64Array(N * N).fill(1e9), de = new Int32Array(N * N).fill(-1), ini = o.y * N + o.x, hecho = new Uint8Array(N * N), cola = [ini]; C[ini] = 0; let fin = -1, menos = 1e9; if (alli && meta(o.x, o.y)) { fin = ini; menos = alli(o.x, o.y); }
    while (cola.length) { let j = 0; for (let k = 1; k < cola.length; k++) if (C[cola[k]] < C[cola[j]]) j = k; const p = cola[j]; cola[j] = cola[cola.length - 1]; cola.pop(); if (hecho[p]) continue; hecho[p] = 1; const x = p % N, y = (p - x) / N;
      if (C[p] >= menos) break; if (p !== ini && meta(x, y)) { if (!alli) { fin = p; break; } const c = C[p] + alli(x, y); if (c < menos) { menos = c; fin = p; } }
      for (const [i, j2] of D8) { const X = x + i, Y = y + j2, q = Y * N + X; if (!pisa(m, X, Y) || hecho[q] || ocupada(m, X, Y, o)) continue; const c = C[p] + suelo(m, X, Y).s * (i && j2 ? 1.414 : 1) * (peso ? peso(X, Y) : 1); if (c < C[q]) { if (C[q] === 1e9 || true) cola.push(q); C[q] = c; de[q] = p; } } }
    if (fin < 0) return null; if (fin === ini) return {x: o.x, y: o.y, ya: true}; while (de[fin] !== ini) fin = de[fin]; return {x: fin % N, y: (fin - fin % N) / N}; }
  const ocupada = (m, x, y, o) => m.vivos.some(s => s !== o && s.x === x && s.y === y);
  function huye(m, o, k) { let mejor = null, v = -1e9; for (const [i, j] of D8) { const x = o.x + i, y = o.y + j; if (!dentro(x, y)) { o.fuera = true; m.sucesos.push({t: m.t, quien: o.id, q: 'fuera'}); return null; } if (!pisa(m, x, y) || ocupada(m, x, y, o)) continue;
      let hondo = 0; for (let n = 2; n <= 4; n++) if (dentro(o.x + i * n, o.y + j * n) && !pisa(m, o.x + i * n, o.y + j * n)) hondo++; const w = Math.hypot(x - k.x, y - k.y) - Math.hypot(o.x - k.x, o.y - k.y) - suelo(m, x, y).s * .15 - hondo * .3 + (i === o.dx && j === o.dy ? .15 : 0); if (w > v) { v = w; mejor = {x, y}; } } return mejor; }
  function paso(m, o, p, andar) { const s = suelo(m, p.x, p.y).s * (p.x !== o.x && p.y !== o.y ? 1.414 : 1) * ANDAR[andar].t / ESPECIES[o.sp].vel; o.dx = p.x - o.x; o.dy = p.y - o.y; o.x = p.x; o.y = p.y; o.andar = andar; o.echado = false; pisada(m, o); return s; }
  const pisada = (m, o) => { if (!suelo(m, o.x, o.y).agua) m.huellas[o.y * N + o.x] = {t: m.t, id: o.id, sp: o.sp}; else m.huellas[o.y * N + o.x] = null; };
  const gira = (o, k) => { o.dx = Math.sign(k.x - o.x) || 0; o.dy = Math.sign(k.y - o.y) || 0; if (!o.dx && !o.dy) o.dx = 1; };

  function actua(m, o) { const e = ESPECIES[o.sp], V = valora(m, o), [q, , k] = V[0]; if (q !== o.hace) { m.sucesos.push({t: m.t, quien: o.id, q: 'cambia', a: q}); o.hace = q; } o.vale = V.slice(0, 4).map(v => [v[0], v[1]]); let p;
    if (q !== 'huir') o.aviso = q === 'lo suyo' ? false : o.aviso;
    if (q === 'mirar' || q === 'vigilar') { gira(o, k); o.andar = 'quieto'; o.echado = !!e.ataca; return 1; }
    if (q === 'avisar') { o.aviso = true; gira(o, k); o.andar = 'quieto'; m.sucesos.push({t: m.t, quien: o.id, q: 'relincha'}); m.grito = {x: o.x, y: o.y, t: m.t};
      for (const g of m.vivos) if (g !== o && g.sp === o.sp && metros(g, o) < 60) { const c = g.cree[k.id = idDe(m, o, k)] || cree(g, m.seres[k.id]); if (c.c < SABE + 5) { c.c = SABE + 5; c.x = k.x; c.y = k.y; c.err = k.err; c.por = 'aviso'; c.hace = 0; } g.aviso = true; } return 1; }
    if (q === 'huir') { p = huye(m, o, k); if (o.fuera) return 1; if (!p) { o.andar = 'quieto'; return 1; } return paso(m, o, p, 'corre'); }
    if (q === 'atacar') { const d = Math.max(Math.abs(o.x - k.x), Math.abs(o.y - k.y)); if (d <= 1) { const b = m.vivos.find(v => v.x === k.x && v.y === k.y); if (b) { b.presa = true; m.sucesos.push({t: m.t, quien: o.id, q: 'atrapa', de: b.id}); if (b.sp !== 'persona') b.fuera = true; o.hambre = .1; o.saciado = true; } o.carga = 0; return 2; }
      const b = m.seres[idDe(m, o, k)]; if (b && b.cree[o.id]) b.cree[o.id].ataque = true; o.carga = (o.carga || 0) + 1;
      if (o.carga === 1 && k.sp === 'persona' && m.avisa !== false) { gira(o, k); o.andar = 'quieto'; o.echado = true; m.sucesos.push({t: m.t, quien: o.id, q: 'agazapa'}); // regla del juego, no de los sentidos: contra quien juega, prepararse para saltar siempre deja una señal, sin decir dónde exactamente
        if (b) { const v = cree(b, o); v.ataque = true; if (v.c < 60) { v.c = 60; v.por = 'oye'; v.err = 2; v.x = cl(redondea(o.x, 2), 0, N - 1); v.y = cl(redondea(o.y, 2), 0, N - 1); v.hace = 0; m.sucesos.push({t: m.t, quien: b.id, q: 'algo', de: o.id, por: 'oye', d: metros(o, b)}); } } return AVISO; }
      if (o.carga > 8) { o.carga = 0; o.hambre = Math.max(.1, o.hambre - .35); m.sucesos.push({t: m.t, quien: o.id, q: 'desiste'}); return 3; }
      p = camino(m, o, (x, y) => Math.max(Math.abs(x - k.x), Math.abs(y - k.y)) <= 1); if (!p) return 1; return paso(m, o, p, 'corre'); }
    o.carga = 0;
    if (q === 'acechar' || q === 'buscar') { const b = m.seres[idDe(m, o, k)], eb = b && ESPECIES[b.sp], lejos = Math.hypot(o.x - k.x, o.y - k.y); if (k.err <= 1 && !k.mira && lejos <= 2 || lejos <= k.err) { k.c = Math.max(0, k.c - 20); o.andar = 'quieto'; return 1; }
      const yo = {sp: o.sp, x: 0, y: 0, andar: 'sigilo'}, el = {sp: b.sp, x: k.x, y: k.y, andar: 'quieto', dx: 1, dy: 0, cree: {}}, R = q === 'acechar' ? 5 : Math.max(1, k.err - 1);
      const nota = (x, y) => { yo.x = x; yo.y = y; const s = siente(m, el, yo), a = Math.max(s.ve, s.oye, s.huele); return a > 1 ? Math.min(6, 1.5 + a) : a; }, cerca = (x, y) => Math.max(Math.abs(x - k.x), Math.abs(y - k.y)) <= R;
      p = q === 'acechar' ? camino(m, o, (x, y) => cerca(x, y) && linea(m, {x, y}, k) > .3, (x, y) => 1 + 2 * nota(x, y), (x, y) => 14 * nota(x, y)) : camino(m, o, cerca, (x, y) => 1 + 2 * nota(x, y));
      if (!p || p.ya) { gira(o, k); o.andar = 'quieto'; o.echado = true; return 1; } return paso(m, o, p, 'sigilo'); }
    if (q === 'seguir el rastro') { o.ultimo = k.t; return paso(m, o, k, 'paso'); }
    // lo suyo: pastar o vagar hacia un punto propio, que sale de la semilla
    o.n = (o.n || 0) + 1; if (e.pasta && o.n % 5) { o.andar = 'quieto'; return 1.5; }
    const r = Math.floor(azar(m.semilla * 31 + o.id, 100 + Math.floor(o.n / 10)) * 8); for (let i = 0; i < 8; i++) { const [x, y] = D8[(r + i) % 8]; if (pisa(m, o.x + x, o.y + y) && !ocupada(m, o.x + x, o.y + y, o)) return paso(m, o, {x: o.x + x, y: o.y + y}, 'paso') + (e.pasta ? 1 : 0); } return 1; }
  const idDe = (m, o, k) => { for (const id in o.cree) if (o.cree[id] === k) return id; return k.id; };

  function pasa(m, seg) { m.resto = (m.resto || 0) + seg; while (m.resto >= TIC - 1e-9) { m.resto -= TIC; m.t += TIC;
      for (const o of m.vivos) { if (o.aturdido > 0) continue; for (const b of m.vivos) if (o !== b && o.sp !== b.sp) atiende(m, o, b); }
      for (const o of m.vivos) { if (o.sp === 'persona' || o.fuera) continue; if (o.aturdido > 0) { o.aturdido -= TIC; o.andar = 'quieto'; o.hace = 'aturdido'; continue; } o.espera = (o.espera || 0) - TIC; if (o.espera <= 0) o.espera += actua(m, o); }
      m.vivos = m.vivos.filter(o => !o.fuera); if (m.yo && m.yo.presa) return; } }

  // ---- el lugar: un río, manchas de quila, bosque con hojarasca y pampa
  function mundo(semilla, op = {}) { const mapa = new Array(N * N), rio = new Float64Array(N * N).fill(99), R = k => azar(semilla, k);
    const mancha = (k, f) => { const g = 6; return (x, y) => { const X = x / g, Y = y / g, i = Math.floor(X), j = Math.floor(Y), u = X - i, v = Y - j, h = (a, b) => azar(semilla * 7 + k, a * 57 + b * 131 + 9), s = t => t * t * (3 - 2 * t); return h(i, j) * (1 - s(u)) * (1 - s(v)) + h(i + 1, j) * s(u) * (1 - s(v)) + h(i, j + 1) * (1 - s(u)) * s(v) + h(i + 1, j + 1) * s(u) * s(v); }; };
    const a = mancha(1), b = mancha(2), rx = op.rio === false ? -99 : 9 + R(3) * 13, fase = R(4) * 6; 
    for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) { const va = a(x, y), vb = b(x, y), f = azar(semilla * 13, y * N + x), c = Math.abs(x - rx - 3 * Math.sin(y / 5 + fase)); let t = '.';
      if (op.llano) t = '.'; else if (c < 1.3) t = '~'; else if (va > .68) t = 'q'; else if (va > .56) t = 'm'; else if (vb > .62) t = f < .14 ? 'T' : 'h'; else if (vb > .42) t = ','; else if (f < .015) t = 'O';
      mapa[y * N + x] = t; rio[y * N + x] = op.llano || rx < 0 ? 99 : Math.max(1, c); }
    const g = R(5) * 2 * Math.PI, u = op.u ?? 1.5 + R(6) * 4; return {semilla, mapa, rio, luz: op.luz || 'dia', viento: {x: Math.cos(op.rumbo ?? g), y: Math.sin(op.rumbo ?? g), u}, t: 0, huellas: {}, seres: [], vivos: [], sucesos: [], yo: null}; }
  function pon(m, sp, x, y, mas = {}) { for (let r = 0; r < N; r++) for (let j = -r; j <= r; j++) for (let i = -r; i <= r; i++) if (Math.max(Math.abs(i), Math.abs(j)) === r && pisa(m, x + i, y + j) && !suelo(m, x + i, y + j).agua && !ocupada(m, x + i, y + j)) {
      const o = {id: m.seres.length, sp, x: x + i, y: y + j, dx: 0, dy: 1, andar: 'quieto', cree: {}, hambre: .6, hace: 'lo suyo', ...mas}; m.seres.push(o); m.vivos.push(o); if (sp === 'persona') m.yo = o; return o; } }
  function anda(m, dx, dy, andar) { const o = m.yo, p = {x: o.x + dx, y: o.y + dy}; if (!pisa(m, p.x, p.y) || ocupada(m, p.x, p.y, o)) return 0; const s = paso(m, o, p, andar); pasa(m, s); return s; }
  function espera(m, s = 2) { m.yo.andar = 'quieto'; pasa(m, s); return s; }
  // ---- la piedra. Sin dados: acierta si el animal no sabe dónde estás, o si estás a menos de 6 m; nunca si va corriendo. Hay tres. Al caer suena, y quien no sabía de ti cree que estás ahí
  const TIRO = 10, ATURDE = 5, PIEDRAS = 3;
  function piedra(m, x, y) { const yo = m.yo, d = Math.hypot(x - yo.x, y - yo.y) * M; if (d > TIRO || d < M || (m.piedras ?? PIEDRAS) < 1) return null; m.piedras = (m.piedras ?? PIEDRAS) - 1; const b = m.vivos.find(o => o !== yo && o.x === x && o.y === y); yo.andar = 'quieto'; yo.dx = Math.sign(x - yo.x); yo.dy = Math.sign(y - yo.y);
    const tapa = linea(m, yo, {x, y}) < .05, sabe = b && b.cree[yo.id] && b.cree[yo.id].c >= SABE, huye = !!b && b.andar === 'corre', da = !!b && !tapa && !huye && (!sabe || d < 6); if (da) { b.aturdido = ATURDE; b.hace = 'aturdido'; }
    const golpe = {sp: 'persona', x, y, andar: 'paso'}; for (const o of m.vivos) { if (o === yo || o === b && da) continue; const D = Math.max(M, metros(o, golpe)), k = cree(o, yo); if (Math.pow(10, (60 + ESPECIES[o.sp].oido - fondo(m, o)) / 20) > D && k.c < SABE) { k.c = Math.max(k.c, 50); k.x = x; k.y = y; k.err = 1; k.por = 'oye'; k.hace = 0; m.sucesos.push({t: m.t, quien: o.id, q: 'cae'}); } }
    pasa(m, 1); return {da, sabe, tapa, huye, b}; }
  // ---- hasta dónde llega cada sentido de `o`, celda a celda, para alguien como `b` (por defecto, una persona andando)
  function mapas(m, o, b = {sp: 'persona', andar: 'paso'}) { const R = {ve: new Float32Array(N * N), oye: new Float32Array(N * N), huele: new Float32Array(N * N)}, q = {...b, dx: 0, dy: 1};
    for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) { const i = y * N + x; if (!suelo(m, x, y).s) { continue; } q.x = x; q.y = y; const s = siente(m, o, q); R.ve[i] = s.ve; R.oye[i] = s.oye; R.huele[i] = s.huele; } return R; }
  // ---- el terreno que se ve: la línea que llega, dentro del campo; un árbol se ve, aunque tape
  function terreno(m, o) { const e = ESPECIES[o.sp], v = new Uint8Array(N * N), L = e.vista * 3 * Math.pow(LUZ[m.luz], e.noche); for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) { const p = {x, y}, d = metros(o, p); if (d > L) continue;
      if (d > 2 && o.andar !== 'quieto') { const g = Math.abs(((Math.atan2(y - o.y, x - o.x) - Math.atan2(o.dy, o.dx)) * 57.2958 + 540) % 360 - 180); if (g > e.campo) continue; } if (linea(m, o, p) > .12) v[y * N + x] = 1; } return v; }
  return {piedra, mapas, terreno, TIRO, PIEDRAS, N, M, ALGO, SABE, AVISO, SUELO, ANDAR, LUZ, ESPECIES, mundo, pon, pasa, anda, espera, siente, suena, fondo, olfato, oido, vista, linea, metros, cel, suelo, pisa, camino, azar, valora};
})();
if (typeof module !== 'undefined') module.exports = SENTIDOS;
