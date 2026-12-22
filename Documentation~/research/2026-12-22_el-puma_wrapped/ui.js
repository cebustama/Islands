{const P = PUMA, $ = i => document.getElementById(i), T = 20, D8 = [[-1,-1],[0,-1],[1,-1],[-1,0],[0,0],[1,0],[-1,1],[0,1],[1,1]];
const co = n => n.toFixed(1).replace('.', ',');
// --- dibujo del suelo
const azar = (x, y, k) => { const v = Math.sin(x * 127.1 + y * 311.7 + k * 74.7) * 43758.5; return v - Math.floor(v); };
function celda(c, x, y) { const X = x * T, Y = y * T; let o = `<rect x="${X}" y="${Y}" width="${T + .4}" height="${T + .4}" fill="${azar(x, y, 1) > .5 ? '#dcbf74' : '#d6b768'}"/>`;
  const mata = (n, col, h, w) => { let s = ''; for (let k = 0; k < n; k++) { const a = X + 3 + azar(x, y, k + 2) * 14, b = Y + 9 + azar(x, y, k + 9) * 10; s += `M${a} ${b}l${(azar(x, y, k + 20) - .5) * 6} ${-h}`; } return `<path d="${s}" stroke="${col}" stroke-width="${w}" stroke-linecap="round" fill="none"/>`; };
  if (c === ',') o += mata(9, '#a87f2c', 7, 1.4);
  if (c === 'q') o += `<rect x="${X}" y="${Y}" width="${T + .4}" height="${T + .4}" fill="#7f9152"/>` + mata(9, '#3f5a2c', 10, 1.8);
  if (c === 'T') o += `<circle cx="${X + 10}" cy="${Y + 10}" r="11" fill="#2f5140"/><circle cx="${X + 8}" cy="${Y + 8}" r="6" fill="#426b52"/>`;
  if (c === 'O') o += `<path d="M${X + 1} ${Y + 17}L${X + 4} ${Y + 5}L${X + 12} ${Y + 1}L${X + 19} ${Y + 8}L${X + 18} ${Y + 18}Z" fill="#7d7a78"/><path d="M${X + 4} ${Y + 5}L${X + 12} ${Y + 1}L${X + 11} ${Y + 9}Z" fill="#a5a19d"/>`;
  if (c === 'r') o += `<circle cx="${X + 6}" cy="${Y + 13}" r="3.4" fill="#76726f"/><circle cx="${X + 13}" cy="${Y + 8}" r="2.8" fill="#8f8a86"/><circle cx="${X + 14}" cy="${Y + 15}" r="2.4" fill="#76726f"/>`;
  return o; }
const persona = (x, y) => `<g transform="translate(${x * T + 10} ${y * T + 10})"><circle r="8.5" fill="#1f4f73"/><circle cy="-1" r="4" fill="#f4e3c4"/></g>`;
const puma = (x, y, hx, hy, bajo) => `<g transform="translate(${x * T + 10} ${y * T + 10}) rotate(${Math.atan2(hy, hx) * 57.3}) scale(${bajo ? '1.05 .8' : '1'})"><path d="M-8 0Q-14 1 -15 6" stroke="#8f4319" stroke-width="2.4" fill="none" stroke-linecap="round"/><ellipse cx="-2" rx="8.5" ry="5" fill="#b85a22"/><circle cx="7" r="4.4" fill="#cf6e30"/><circle cx="8.6" cy="-1.7" r=".9" fill="#1b1207"/><circle cx="8.6" cy="1.7" r=".9" fill="#1b1207"/><circle cx="4.6" cy="-3.8" r="1.5" fill="#8f4319"/><circle cx="4.6" cy="3.8" r="1.5" fill="#8f4319"/></g>`;
const fuego = (x, y) => `<circle cx="${x * T + 10}" cy="${y * T + 10}" r="50" fill="#ffd35a" opacity=".33"/><path d="M${x * T + 4} ${y * T + 17}Q${x * T + 1} ${y * T + 9} ${x * T + 10} ${y * T + 1}Q${x * T + 19} ${y * T + 9} ${x * T + 16} ${y * T + 17}Z" fill="#e2571f"/><path d="M${x * T + 7} ${y * T + 17}Q${x * T + 6} ${y * T + 12} ${x * T + 10} ${y * T + 7}Q${x * T + 14} ${y * T + 12} ${x * T + 13} ${y * T + 17}Z" fill="#ffd35a"/>`;
// --- el encuentro
let s = P.nuevo(0), atras = false, S = $('tablero'); S.setAttribute('viewBox', `0 0 ${P.N * T} ${P.N * T}`);
const fondo = [0, 1, 2].map(i => { let o = ''; for (let y = 0; y < P.N; y++) for (let x = 0; x < P.N; x++) { const c = P.at({i}, x, y); o += celda(c, x, y); } return o; });
$('sitios').innerHTML = P.SITIOS.map((e, i) => `<button type="button" data-i="${i}">${e.nombre}</button>`).join('');
$('cruz').innerHTML = D8.map(([x, y], k) => `<button type="button" data-k="${k}" aria-label="${k === 4 ? 'Esperar' : ['', 'norte', 'sur'][y === 0 ? 0 : y < 0 ? 1 : 2] + (x && y ? ' ' : '') + (x ? (x < 0 ? 'oeste' : 'este') : '')}">${k === 4 ? '<svg viewBox="0 0 24 24"><circle cx="12" cy="12" r="4" fill="currentColor"/></svg>' : `<svg viewBox="0 0 24 24" style="transform:rotate(${Math.atan2(y, x) * 57.3}deg)"><path d="M4 12H19M13 6l6 6-6 6" fill="none" stroke="currentColor" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round"/></svg>`}</button>`).join('');
const accion = k => k === 4 ? {t: 'espera'} : {t: 'paso', x: D8[k][0], y: D8[k][1], atras: atras && !s.oculto};
function pinta() { const f = P.fuego(s); let o = fondo[s.i] + fuego(...f);
  if (s.salto) for (const [x, y] of s.salto) o += `<rect class="roja" x="${x * T + 1}" y="${y * T + 1}" width="18" height="18" rx="2"/>`;
  if (s.oculto) o += `<g opacity=".9"><circle cx="${s.puma[0] * T + 10}" cy="${s.puma[1] * T + 10}" r="9" fill="#22321c"/><text x="${s.puma[0] * T + 10}" y="${s.puma[1] * T + 15}" text-anchor="middle" font-size="14" font-weight="700" fill="#fff3d2">?</text></g>`;
  else o += puma(...s.puma, s.d < 30 && s.fin ? s.puma[0] - s.yo[0] : s.yo[0] - s.puma[0], s.d < 30 && s.fin ? s.puma[1] - s.yo[1] : s.yo[1] - s.puma[1], !!s.salto);
  S.innerHTML = o + persona(...s.yo); S.classList.toggle('golpe', !!s.golpe);
  $('palabra').textContent = s.fin ? s.fin.t : s.oculto ? 'Algo se mueve' : 'El puma ' + (s.salto ? 'se agazapa' : P.animo(Math.min(s.d, 89)));
  $('nota').textContent = s.fin ? s.fin.x : s.nota; $('tiempo').textContent = `${co(s.seg)} s · heridas ${s.heridas} de 3`;
  $('aguja').style.left = s.d + '%'; $('cuentas').hidden = !$('vercuenta').checked;
  $('porque').textContent = s.porque.length ? s.porque.map(([v, r]) => (v > 0 ? '+' : '−') + Math.abs(v) + ' por ' + r).join(', ') + `. Va en ${Math.round(s.d)}.` : `Va en ${Math.round(s.d)}.`;
  document.querySelectorAll('#sitios button').forEach((b, i) => b.setAttribute('aria-pressed', i === s.i));
  document.querySelectorAll('#cruz button').forEach((b, k) => { const a = accion(k); b.disabled = !!P.puede(s, a); b.classList.toggle('tarde', !!s.salto && !b.disabled && P.tiempo(s, a) > P.AVISO); });
  $('caminar').setAttribute('aria-pressed', !atras); $('retro').setAttribute('aria-pressed', atras); $('retro').disabled = s.oculto || !!s.fin;
  for (const [id, t, n, sg] of [['plantarse', 'planta', 'Parecer más grande', 3], ['tirar', 'piedra', 'Tirar una piedra', 2]]) { const no = P.puede(s, {t}), b = $(id); b.disabled = !!no; b.classList.toggle('tarde', !!s.salto && !no && sg > P.AVISO); b.innerHTML = `${n}<small>${no && no !== 'terminado' ? no : sg + ' s'}</small>`; } }
const haz = a => { s = P.juega(s, a); pinta(); }, otra = i => { s = P.nuevo(i); atras = false; pinta(); };
$('cruz').onclick = e => { const b = e.target.closest('button'); if (b) haz(accion(+b.dataset.k)); };
$('sitios').onclick = e => { const b = e.target.closest('button'); if (b) otra(+b.dataset.i); };
$('plantarse').onclick = () => haz({t: 'planta'}); $('tirar').onclick = () => haz({t: 'piedra'}); $('caminar').onclick = () => { atras = false; pinta(); }; $('retro').onclick = () => { atras = true; pinta(); };
$('otra').onclick = () => otra(s.i); $('vercuenta').onchange = pinta;
S.onclick = e => { const r = S.getBoundingClientRect(), x = Math.floor((e.clientX - r.left) / r.width * P.N) - s.yo[0], y = Math.floor((e.clientY - r.top) / r.height * P.N) - s.yo[1]; const k = D8.findIndex(d => d[0] === x && d[1] === y); if (k >= 0) haz(accion(k)); };
pinta();
// --- portada
{ const t = {i: 2}, yo = [6, 9], pu = [6, 4]; let o = ''; for (let y = 2; y < 11; y++) for (let x = 0; x < 13; x++) o += celda(P.at(t, x, y), x, y);
  for (const [x, y] of P.linea(pu, yo, 1)) o += `<rect class="roja" x="${x * T + 1}" y="${y * T + 1}" width="18" height="18" rx="2"/>`; $('portada').setAttribute('viewBox', '0 40 260 180'); $('portada').innerHTML = o + puma(...pu, 0, 1, true) + persona(...yo); }
// --- casillas de Tangledeep
const cuad = (n, marca, quien) => { let o = ''; for (let y = 0; y < n; y++) for (let x = 0; x < n; x++) { const m = marca.some(p => p[0] === x && p[1] === y); o += `<rect x="${x * T + 1}" y="${y * T + 1}" width="18" height="18" rx="2" class="${m ? 'roja' : 'suelo'}"/>`; }
  for (const [x, y, c, r] of quien) o += `<circle cx="${x * T + 10}" cy="${y * T + 10}" r="${r || 7}" class="${c}"/>`; return `<svg viewBox="0 0 ${n * T} ${n * T}" aria-hidden="true">${o}</svg>`; };
document.querySelectorAll('[data-cuad]').forEach(e => { const d = JSON.parse(e.dataset.cuad); e.insertAdjacentHTML('afterbegin', cuad(d.n, d.m, d.q)); });
// --- turno extra
const ct = () => { const g = +$('ct').value; let t = 0, o = '', ex = 0; for (let k = 1; k <= 20; k++) { t += g - 100; const e = t >= 100; if (e) { t -= 100; ex++; } o += `<i class="${e ? 'x' : ''}"></i>` + (e ? '<i class="x"></i>' : ''); } $('ctv').textContent = g; $('tira').innerHTML = o; $('ctx').textContent = ex ? `En 20 turnos ganas ${ex} turno${ex > 1 ? 's' : ''} extra.` : 'Sin velocidad de más, no hay turnos extra.'; }; $('ct').oninput = ct; ct();
// --- el golpe de Rogue
let nivel = 1; const rogue = caido => { const min = 14 - nivel; $('d20').innerHTML = Array.from({length: 20}, (_, k) => `<i class="${k >= min ? 'da' : ''}${k === caido ? ' ya' : ''}">${k + 1}</i>`).join(''); $('rpct').textContent = `${(20 - min) * 5} %`; $('rdice').textContent = caido == null ? '' : caido >= min ? `Sale ${caido + 1}: le das.` : `Sale ${caido + 1}: fallas.`; document.querySelectorAll('#rniv button').forEach(b => b.setAttribute('aria-pressed', +b.dataset.n === nivel)); };
$('rniv').onclick = e => { const b = e.target.closest('button'); if (b) { nivel = +b.dataset.n; rogue(); } }; $('rtira').onclick = () => rogue(Math.floor(Math.random() * 20)); rogue();}
