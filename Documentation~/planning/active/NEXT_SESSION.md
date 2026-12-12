# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-12, al cerrar PL-14 H1 y preparar H2.

---

Proyecto Islands.PCG — PL-14 H2a: erosión con edad en NoiseLab (los ríos de H1 tallan el relieve).

Claudio pidió el 2026-12-12 que «continuemos» empiece H2 directamente. El foco general sigue en
`_comun/foco.md` (ALWTTT hasta el 18-dic; desde entonces, Carrera): recordárselo en **una línea** si
aplica y seguir.

**Material (leer primero):**
- `Documentation~/planning/active/NoiseLab_H2_Startup.md` (**el arranque completo**: de qué se parte,
  diseño propuesto, decisiones, riesgos y pruebas).
- `Documentation~/planning/active/Hydrology_Module_Design.md` §5 y §10.
- `Samples/0.1.0-preview/NoiseLab/NoiseLab.Rivers.cs` (`ComputeRivers`, `RiverFlowJob`) y, en
  `NoiseLab.cs`, `CombineHeight` y `HeightKey`.
- Braun y Willett 2013 (*Geomorphology* 180–181): **sin leer**; leerlo antes del código.

**Verificado (con evidencia, 2026-12-12):** H1 completa en el editor y el S22 (`changelog-ssot.md`,
«NoiseLab H1b», `f9add67`); suite 415/415.

**Sin verificar:** los controles de vista nuevos en pantalla (*Map > View*; `< ×4 >` y `< Colour >`
dentro de la vista grande). Todo el diseño de H2 es propuesta.

**Fuera de alcance:** H2b, H3, H4, `Runtime/`. **No rehacer:** H1.

**Código de prueba** (el gran lago de la portada de H1; mirar también en ×4 y ×32):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=1.4;y=-1.6;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;ov=rivers:1;v=4:map,rivers,basins,moisture`

**Ritual de arranque:**
1. `git log --oneline -4` y `git status` (último: el arranque de H2 o posterior; árbol limpio).
2. Suite: por el puente si el anfitrión está abierto; si no, por línea de comandos. 415/415.
3. Leer el material y la fuente.
4. En **un solo mensaje**: preguntar si los botones de vista se ven bien, explicar H2a en lenguaje
   sencillo y pedir el visto bueno a D-H2-5, D-H2-6, D-H2-1, D-H2-2 y D-H2-3 con su recomendación. Si
   dice «dale», valen todas las recomendaciones.
5. Sacar las huellas de las vistas actuales **antes** de tocar el código, y empezar.
