# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-13, con H2 (erosión con edad y sedimento) cerrada.

---

Proyecto Islands.PCG — PL-14 H2m: la tierra que deja el río (el sedimento como suelo), en NoiseLab.

El foco general sigue en `_comun/foco.md` (ALWTTT hasta el 18-dic; desde entonces, Carrera): recordárselo en **una línea**.

**Material (leer primero):**
- `Documentation~/planning/active/Hydrology_Module_Design.md` **§5b**, sobre todo «H2m», y las filas H2g y H2h.
- `changelog-ssot.md`, «NoiseLab H2b» y «NoiseLab H2a».
- `Samples/0.1.0-preview/NoiseLab/NoiseLab.Erosion.cs` (`sedimentAt`, `WornColour`, `BigRelief`, `ErosionApplyJob`, `Cut`)
  y `NoiseLab.Rivers.cs` (`RiverClimate`).

**Verificado:** H2a y H2b en el editor y el S22 (Claudio, 12 y 13-dic); Burst = C#; lo arrancado = lo posado + lo que va al
mar; suite 415/415 (2026-12-12).
**Comprobado en el código (2026-12-13):** en NoiseLab los ríos y lagos no cambian la humedad ni el bioma; el paquete, solo en
la celda del río (`Stage_Biome2D`, `riverMoistureBonus`). Es el hueco que cubre la parte b.
**Sin medir:** lo que tarda la tanda en el S22 (~2,5 s en el PC). Pedir el resumen de *Run all tests* del móvil.

**Trabajo propuesto (sin decidir):**
- **a.** Color *Sediment* en las vistas grandes: el grosor del sedimento, también en el fondo de los cañones.
- **b.** Orillas y llanos más húmedos (H2g + H2m): un dial; a 0, los mismos bits.
- **c.** Sedimento más blando que la roca (H2h): un factor en `Cut`.

**Hecho cuando:** con los diales nuevos a 0 las huellas son las mismas; Burst = C#; el ex lago y las orillas cambian de
bioma a la vista; la suite sigue en 415/415; PASS de Claudio en el editor y el S22.

**Después de esto:** el plan completo está en el diseño, §3b: H2c → H2d → HZ (zoom) → H3 → H4 (deltas) → H5 (arena y olas).
**Fuera de alcance:** H2c (nivel del mar, lo siguiente), tamaño de grano, sal, HZ, H3, H4, H5, `Runtime/`. **No rehacer:** H1, H2a, H2b.

**Código de prueba** (el ex lago de las capturas del 13-dic: abrir ×4, *Worn*, y luego *Biomes*):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=2.231;y=-2.608;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;er=0.98,0.7,0.7,0.5,0,1;sh=1;ov=rivers:1;v=2:map,height`

**Ritual de arranque:**
1. `git log --oneline -4` y `git status`.
2. Suite: por el puente si el anfitrión está abierto; si no, por línea de comandos. 415/415.
3. Leer el material.
4. En **un solo mensaje**: explicar H2m en sencillo y pedir D-H2-8 (¿H2m antes que H2c?) y D-H2-9 (¿humedad o campo propio?),
   cada una con su recomendación.
5. Huellas de las vistas **antes** de tocar el código, en un proyecto mínimo temporal.
