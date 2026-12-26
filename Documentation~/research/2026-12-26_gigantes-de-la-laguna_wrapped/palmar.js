/* Modelo de juguete, del agente: un palmar en siete valles separados, con y sin gonfoterios. Un paso = 50 años; mapa de 1.600 x 900 m.
   Cerca cae casi todo (coquitos, degú); lejos solo llega lo que un gigante se come y suelta. Ningún número está medido. */
var PALMAR = {
  W: 160, H: 90,
  valles: [[24,22,13],[66,16,11],[112,24,14],[142,62,12],[96,68,14],[48,66,13],[14,74,9]],
  lejos: 0.02, cerca: 0.25, muere: 0.06, quema: 0.03,
  azar(s) { return () => { s = s + 0x6D2B79F5 | 0; let t = Math.imul(s ^ s >>> 15, 1 | s); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; },
  valle(x, y) { return this.valles.findIndex(v => (x - v[0]) ** 2 + (y - v[1]) ** 2 < v[2] ** 2); },
  nuevo(semilla) { const r = this.azar(semilla), p = []; for (const v of [0, 2, 4]) for (let i = 0; i < 25; i++) { const a = r() * 6.283, d = Math.sqrt(r()) * (this.valles[v][2] - 1); this.planta(p, this.valles[v][0] + Math.cos(a) * d, this.valles[v][1] + Math.sin(a) * d, 1 + Math.floor(r() * 8)); }
    return {r, p, t: 0, quemado: -1}; },
  planta(p, x, y, edad) { const v = this.valle(x, y); if (v < 0 || p.some(q => (q.x - x) ** 2 + (q.y - y) ** 2 < 4)) return; p.push({x, y, v, edad}); },
  paso(m, gigantes) { const r = m.r, hijos = []; m.t += 50; m.quemado = -1;
    for (const q of m.p) { q.edad++; if (q.edad < 2) continue; // da fruto tarde
      if (r() < this.cerca) { const a = r() * 6.283, d = 2 + r() * 3; hijos.push([q.x + Math.cos(a) * d, q.y + Math.sin(a) * d]); }
      if (gigantes && r() < this.lejos) { const w = this.valles[Math.floor(r() * 7)], a = r() * 6.283, d = Math.sqrt(r()) * w[2]; hijos.push([w[0] + Math.cos(a) * d, w[1] + Math.sin(a) * d]); } }
    m.p = m.p.filter(() => r() >= this.muere);
    for (let v = 0; v < 7; v++) if (r() < this.quema) { m.quemado = v; m.p = m.p.filter(q => q.v !== v); }
    for (const h of hijos) this.planta(m.p, h[0], h[1], 0); },
  ocupados(m) { return new Set(m.p.map(q => q.v)).size; }
};
if (typeof module !== 'undefined') module.exports = PALMAR;
