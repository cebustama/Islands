# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-12, al cerrar PL-14 H1 (ríos y lagos).

---

Proyecto Islands.PCG — PL-14 H2: erosión con edad en NoiseLab (los ríos tallan el relieve).

**Antes de nada: el foco.** Leer `_comun/foco.md`. Hasta el 18-dic manda ALWTTT; desde entonces,
Carrera. H2 es un paso grande: proponerlo solo como rato acotado, partido como H1, o si Claudio cambia
el foco. La otra opción de Islands es H0 de `D:\Projects\mundo-islas\ARRANQUE.md` (caminar por una
isla), que no necesita cambios aquí.

**Material (leer primero):**
- `Documentation~/planning/active/Hydrology_Module_Design.md` §5 (H2) y §10 (D-H2-1…4).
- `Documentation~/planning/archive/NoiseLab_H1_Startup.md` (lo que deja H1 y sus límites).
- `Samples/0.1.0-preview/NoiseLab/NoiseLab.Rivers.cs` (`RiverFlowJob` deja `order`, `dir` y `flow`: lo
  que pide FastScape).
- Braun y Willett 2013: leerlo antes del código (sin leer todavía).

**Verificado (con evidencia, 2026-12-12):** H1 completa en el editor y el S22 (`changelog-ssot.md`,
«NoiseLab H1b»); suite 415/415 con todo.

**Sin verificar:**
- Los controles de vista nuevos en pantalla: *Map > View*, y `< ×4 >` y `< Colour >` dentro de la
  vista grande (que quepan en el editor y en el S22). Preguntarlo al empezar.

**Decisiones abiertas (recomendación en el diseño):** D-H2-1 difusión de ladera (después), D-H2-2
`n = 1` (sí), D-H2-3 en vivo o precalculado (medir en el S22), D-H2-4 cobertura vegetal (dial apagado).
Y una nueva, **la más importante:** H1 vive en una rejilla de 39 km; ¿la erosión se calcula ahí y la
vista la hereda (valles anchos, coherente al arrastrar), o hace falta una rejilla más fina? Además, si
el relieve cambia, cambian costa, clima y océano: decidir el orden y si se itera.

**Fuera de alcance:** H3, H4, cambios en `Runtime/`, que los lagos cambien el clima (PL-16 punto 6).

**No rehacer:** H1a, H1b.

**Código de prueba:**
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=1.4;y=-1.6;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;ov=rivers:1;v=4:map,rivers,basins,moisture`

**Ritual de arranque:**
1. `git log --oneline -4` (último: el cierre de H1 o posterior).
2. Suite: por el puente si el anfitrión está abierto; si no, por línea de comandos. 415/415.
3. Preguntar por los controles de vista y el foco.
4. Proponer el diseño de H2 en lenguaje sencillo y confirmar las decisiones antes del código.
