# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-13, con H2m (la tierra que deja el río) cerrada.

---

Proyecto Islands.PCG — PL-14 H2c: el nivel del mar se mueve, y los mares encerrados pasan a ser lagos, en NoiseLab.

El foco general sigue en `_comun/foco.md` (ALWTTT hasta el 18-dic; desde entonces, Carrera): recordárselo en **una línea**.

**Material (leer primero):**
- `Documentation~/planning/active/Hydrology_Module_Design.md` **§5b**: la fila H2c, «Lagos que duran» y el caso del Guadalquivir;
  en §10, D-H2-6 y D-H2-7.
- `changelog-ssot.md`, «NoiseLab H2m», «H2b» y «H2a».
- `Samples/0.1.0-preview/NoiseLab/`: `NoiseLab.Erosion.cs` (`EnsureErosion`, `Erode`, `KeepAt`, `ApplyKeep`),
  `NoiseLab.Rivers.cs` (`EnsureRivers`, `Runoff`, `LakeLoss`, `RiverLakesJob`), `NoiseLab.Soil.cs` y, en `NoiseLab.cs`,
  `Calibrate`, `Update` (orden de los pasos) y `OceanKey`.

**Verificado (2026-12-13):** H2m en el editor (Claudio) y el S22 (informe leído por adb): Burst = C#, 0 diferencias; con *Fertile*
y *Soft soil* a 0, 39 huellas iguales; suite 415/415. La erosión tarda 892 ms en el S22 y unos 2.500 en el PC.
**Comprobado en el código:** `threshold` es el único nivel del mar. Lo leen el clima, el océano, los ríos, la erosión y el dibujo, y
todo lo que queda debajo se trata como océano, también lo que no toca el océano (Claudio encontró uno en x −0,296, y −1,528).
**Medido:** lagos en la semilla 88775 con *Sediment* 1: 233 con *Age* 0, 43 con 0,1, 15 con 0,3, 1 con 1.

**Trabajo propuesto (sin decidir):**
- **a. Mares encerrados.** Marcar en la rejilla del planeta el agua bajo `threshold` que no conecta con el océano y tratarla como lago
  salado con el balance de H1b: lo que entra frente a lo que evapora. Puede quedar por debajo del nivel del mar, como el Caspio.
- **b. Mar distinto del de la erosión.** Un mando: se talla con un nivel y se mira con otro. Subirlo da rías y valles inundados;
  bajarlo, cañones hasta la costa nueva y terrazas. A 0, los mismos bits.

**Decisiones que pedir, en un solo mensaje y con recomendación:**
- D-H2-10: ¿a y b en la misma sesión? Recomiendo a primero, sola: se prueba sin mover la costa del océano.
- D-H2-11: ¿el mar cambia una vez, al final, o varias durante la tanda? Recomiendo una vez: un mando y una tanda en caché.
- D-H2-12: ¿los cortes de las bandas y el rango de altura siguen midiéndose con el nivel original? (D-H2-7). Recomiendo sí.
- D-H2-6 se reabre aquí: la costa deja de ser fija.

**Hecho cuando:** con los mandos nuevos a 0 las huellas son las mismas; Burst = C#; el agua cuadra; el mar encerrado de la prueba
se ve como lago; una costa con valles se inunda en ría; suite en verde; PASS de Claudio en el editor y el S22.

**Fuera de alcance:** H2d (placas, los lagos que duran millones de años), H2l, HZ, H3, H4, H5, tamaño de grano, separar suelo
fértil de lluvioso (D-H2-9: cuando haga falta), `Runtime/`. **No rehacer:** H1, H2a, H2b, H2m.

**Código de prueba: el mar encerrado** (abrir ×4, *Rivers* y luego *Speed*: hoy tiene corrientes):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=-0.296;y=-1.528;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;er=0.98,0.7,0.7,0.5,0,1;rv=500,0.5,0.03,1;sh=1;ov=rivers:1;v=2:map,moisture`

**Código del ex lago y los corredores verdes** (×4, *Biomes* y *Sediment*):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=2.231;y=-2.608;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;er=0.98,0.7,0.7,0.5,0,1;rv=500,0.5,0.03,1;sh=1;ov=rivers:1;v=2:map,moisture`

**Ritual de arranque:**
1. `git log --oneline -4` y `git status`.
2. Suite: por el puente si el anfitrión está abierto; si no, por línea de comandos. 415/415.
3. Leer el material.
4. En **un solo mensaje**: explicar H2c en sencillo y pedir las decisiones.
5. Huellas de las vistas **antes** de tocar el código, en un proyecto mínimo temporal (método en `../archive/NoiseLab_H2_Startup.md`,
   «Cómo probar sin molestar a Claudio»).
6. Al cerrar, actualizar también «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr; fuente en
   `research/2026-12-13_relieve_noiselab.html`, las imágenes solo en el artefacto).
