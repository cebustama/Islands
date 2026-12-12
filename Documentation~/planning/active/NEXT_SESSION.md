# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-06, al cerrar PL-16 puntos 1 y 4.

---

Proyecto Islands.PCG — elegir el siguiente frente: PL-14 H1 (ríos en NoiseLab) o empezar la
migración NoiseLab → motor para el «primer paseo».

**Material (leer primero):**
- `Documentation~/changelog-ssot.md`: «NoiseLab PL-16 items 1 and 4» y «NoiseLab v8».
- `Documentation~/planning/active/PCG_Roadmap.md`: PL-14, PL-15, PL-16.
- `Documentation~/planning/active/Hydrology_Module_Design.md` (H1; nueve decisiones abiertas, §10).
- `Documentation~/planning/active/NoiseLab_Migration_Matrix.md` (MD-1…MD-5 sin decidir; C10, C11
  nuevas).
- `D:\Projects\mundo-islas\ideas\2026-12-05-primer-paseo.md`: Claudio quiere el roguelike dentro
  del mundo y llevar NoiseLab al motor por capas (decisiones abiertas: cuándo, orden, motor).

**Verificado (con evidencia):**
- PL-16 puntos 1 y 4 cerrados (commit de cierre del 2026-12-06): *Latitude* (cos 6φ) y *Aridity*
  (T ≥ 0,25). Suite 415/415 por el puente (2026-12-04 22:18). Editor: código B viejo, Burst check
  biomas 0,000 %; World ×16, franjas claras (PASS de Claudio). S22 (2026-12-06 23:19): Burst check
  0 de 327 680, Burst dos veces 0.

**Sin verificar:**
- Los tres valores por defecto juntos (*Latitude* 0,5, *Aridity* 0,5, *Sea → coast moisture* 1,5)
  en una sola imagen.
- Un código viejo en el S22 (solo en el editor).
- El código D (`pl=1,1,1,40`) en el S22; el viento de la prueba de borde en vistas casi todo mar.

**Decisión de arranque (preguntar a Claudio antes de todo):**
- A) PL-14 H1, el orden acordado (ríos en NoiseLab con caudal por la lluvia nueva).
- B) Empezar el camino al «primer paseo»: decidir MD-1…MD-5 de la matriz y la primera migración.
  `mundo-islas` sigue en espera hasta la demo de ALWTTT (18-dic); desde entonces Carrera es el foco
  principal: comprobarlo en `_comun/foco.md`.
- C) (añadida el 2026-12-12) El primer paso por la vía roguelike **no necesita cambios en Islands**: usa el paquete tal como está (`Walkable` + adaptador a Tilemap). Se arranca desde `D:\Projects\mundo-islas\ARRANQUE.md`, no desde aquí. Lo que mundo-islas pedirá más adelante: Phase N (lugares) y un campo de sustento por casilla.
- Por defecto, si dice «dale»: A.

**Fuera de alcance:** PL-16 puntos 2, 3, 5, 7, 8; PL-19 punto 2; PL-20; cambios en `Runtime/` sin
batch propio.

**No rehacer:** v6, v7, v8, PL-16 puntos 1 y 4, la receta oficial.

**Códigos de prueba:** A, B, C y D en `planning/archive/NoiseLab_v8_Startup.md`, «Códigos de
prueba». Con `cl=` de 11 números, *Latitude* y *Aridity* leen 0; para los valores nuevos, terminar
`cl=` en `…,10,1.5,0.5,0.5`.

**Ritual de arranque:**
1. `git log --oneline -4` en `D:\Projects\Islands` (último: el commit de cierre de PL-16 o posterior).
2. Leer el material de la opción que elija Claudio.
3. Suite por el puente (`ClaudeTests/run.trigger` en el anfitrión): 415/415. Si no la recoge,
   pedirle a Claudio que dé el foco a Unity (hay dos Unity abiertos a veces).
4. Proponer el diseño en lenguaje sencillo y confirmar las decisiones antes del código.
