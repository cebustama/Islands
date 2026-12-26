const P = require('./palmar.js'), N = 300;
const corre = (pasos, g) => { let s = 0, cero = 0; for (let i = 0; i < N; i++) { const m = P.nuevo(1000 + i); for (let k = 0; k < pasos; k++) P.paso(m, g(k)); const o = P.ocupados(m); s += o; cero += !o; } return (s / N).toFixed(1) + ' valles de 7; sin palmas ' + Math.round(100 * cero / N) + ' %'; };
for (const [l, q] of [[0.02, 0.03], [0.01, 0.03], [0.04, 0.03], [0.02, 0.015], [0.02, 0.06]]) { P.lejos = l; P.quema = q;
  console.log('lejos', l, 'quema', q); for (const y of [2000, 5000, 10000]) console.log('  ', y, 'años | con:', corre(y / 50, () => true), '| sin:', corre(y / 50, () => false)); }
