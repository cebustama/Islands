# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-17 (mediodía), tras cerrar el paso 1 del detalle que se pisa (qué es cada celda, signos y pinceles más rápidos) con PASS de Claudio en el editor y el S22.

---

Proyecto Islands.PCG — PL-14: el detalle que se pisa. Paso 2 de seis: **el río por dentro**.

El foco general sigue en `_comun/foco.md` (ALWTTT hasta el 18-dic; desde entonces, Carrera): recordárselo en **una línea**.

**Material (leer primero):**
- `Documentation~/research/2026-12-17-detail-at-walking-scale.md`: la investigación, la sección «Step 1» (lo medido y lo construido) y la tabla «Landscape rules with numbers» (ancho y hondura por
  caudal, fondo en las curvas, pozas y rápidos, barras, diques). Explicado para Claudio en https://claude.ai/artifact/CpdZAF9cj55RNBe2FsUvTB (fuente: `research/2026-12-17_celdas/`).
- `Documentation~/planning/active/Hydrology_Module_Design.md` §5c («Lo que sigue», pasos 1 a 6) y §10 (D-HZ-10 a D-HZ-17).
- `Samples/0.1.0-preview/NoiseLab/`: `NoiseLab.Cells.cs` (`CellTypes`, `WideCover`, `PaintGlyphs`, `PlaceSliders`), `NoiseLab.CellsJob.cs` (`CellJob`, `DistanceJob`),
  `Trace` y `DrawMeanders` en `NoiseLab.Meanders.cs`, `Curve` y `RiverPixels` en `NoiseLab.Rivers.cs`, `FineTile.drain` en `NoiseLab.Gullies*.cs`.
- `Documentation~/project_instructions.md`, «Research before a new technique».

**Verificado (2026-12-17):** suite 415/415 (13:06). 34 imágenes de referencia de las vistas de antes, 12 de *Rivers* y 12 de *Ground* a 4,9 y 1,2 km: idénticas tras los pinceles nuevos (sonda).
Informe del S22 de las 13:18 (por adb): línea `cells:` con «(Burst)», 0 de 262.144 celdas distintas, 0 cambios al mover, 29 ms. PASS de Claudio («está muy bien y se siente mucho más rápido»).

**Sin verificar:** que el mismo sitio dé el mismo tipo desde 20 y desde 4,9 km (la vista de 20 km no tiene celdas; D-HZ-16 pide ≥ 97 % entre 4,9 y 1,2 km y solo se midió en el prototipo:
96,5–99,6 %). *View x / View y* en el S22 (Claudio los vio en el editor). Los tiempos del PC bailan hasta el doble de una tanda a otra.

**Trabajo propuesto (paso 2, el río por dentro):**
1. **Ancho y hondura según el caudal** (w ∝ Q^0,5, d ∝ Q^0,4), en lugar del ancho constante y de la hondura por distancia a la orilla (`BedSlope` en `CellJob`, puesta a ojo).
2. **Fondo según la curvatura:** más hondo por fuera de la curva, **barra de arena por dentro** (el tipo *sand* de las celdas ya existe).
3. **Pozas y rápidos** cada 3,5–6 anchos, y ruido en el ancho.
4. **En la llanura:** cauces viejos y diques como tipo de suelo (hoy los cauces viejos solo se pintan en *Rivers*; en *Ground* no salen).
Pide primero la distancia con signo al eje del río y su curvatura por píxel: `Trace` ya calcula la distancia a cada tramo; falta guardarla en vez de solo el pincel.

**Fase de investigación que falta, corta:** el coeficiente del fondo en las curvas (K ≈ 7 solo viene de un resultado de búsqueda: abrir el original o ajustarlo a ojo y decirlo);
los coeficientes de ancho y hondura; y cómo sacar eje, lado y curvatura de los tramos de `Reach` sin recorrer sus 129.000 puntos por imagen.

**Decisiones que pedir, en un solo mensaje, con imagen:** ¿la hondura cambia las alturas o solo el tipo y el color? · ¿las barras son tipo *sand* o un tipo nuevo? ·
¿se ajustan antes a ojo los umbrales del paso 1 (pantano en manchas grandes, grava 5°, roca 7°)? · ¿celdas también en la vista de 20 km, para poder medir D-HZ-16?

**Los seis pasos** (detalle en el diseño §5c): 1 qué es cada celda ✔ · 2 el río por dentro · 3 arroyos menores · 4 cubierta y objetos (aptitud por especie; puntos con rango; **como signos**, D-HZ-17) ·
5 la vista de celdas de 305 m y modo caminar · 6 patrones por bioma, a elegir. No abrir la vista de 305 m antes del paso 2.

**Pendiente menor (medido, sin arreglar):** pintar los biomas en *Rivers* y *Biomes* tarda 23–25 ms y no se sabe por qué (no era la consulta de la tabla: se cambió y no bajó). El barro de las
bocas (`PaintMouths`), 20–40 ms en costa. Leer alturas (12–22 ms) y clima (8–12 ms) se repite en cada paso de flecha. El signo del árbol parece una flecha. Los cauces viejos enseñan lados
rectos a 1,2 km. Rayas verticales en el mar cerca de las bocas. ~50 ms por río nuevo de *Sand* en el hilo principal. El título de la imagen, cortado en el móvil.

**Fuera de alcance:** `Runtime/`, la vista de 305 m, objetos y vegetación (pasos 4 y 6), aldeas y población, jugabilidad (es de `mundo-islas`).

**Reglas aprendidas:**
- **Medir antes de optimizar, y por partes.** La sospecha del «pincel ancho» era falsa: eran puntos fuera de la imagen y el orden de pintado. Costó tres intentos por suponer. La sonda tiene
  trabajos para desglosar (`ctprof`, `cellparts`, `restprof`, `mprof`); medianas de 5–9 repeticiones, porque una sola baila mucho.
- **Una optimización se acepta con los mismos bits:** huellas de antes y después de *Rivers* y *Ground* de cerca, además de las 34 de siempre.
- Lo que decide un tipo se mide a una escala fija en metros (pendiente sobre el suelo de 38 m, ruido de 76 m o más), no de píxel a píxel: si no, cambia con el zoom.
- El margen alrededor de una imagen cuesta: que sea el alcance que piden las reglas y no más (76 m hoy; subirlo si una regla lo pide).
- Leer un `NativeArray` elemento a elemento desde C# en el editor es lento: copiarlo a un arreglo o hacer el recorte dentro del trabajo.
- **Decir siempre cómo se leyó una fuente** (original, en parte, con resumen automático, solo resultado de búsqueda) y qué no se pudo abrir.
- **Probar en el S22 los valores raros que use Claudio, no solo el mapa de prueba.** Los informes del S22 se sacan con adb (memoria `adb-movil`); comprobar la línea `code:`.
- Fórmulas nuevas en `double`, con redondeo al guardar. Un trabajo de Burst por solución. En IMGUI, los cambios de valor, en el evento `Layout`.
- La pantalla del móvil mide 373 × 800 unidades de la interfaz; los botones, con `MinWidth` y `MaxWidth`.
- **S22 con *Build And Run*, nunca *Patch And Run*.** El informe debe decir «(Burst)».
- La sonda (`scratchpad/u`): si falla con `Unity.Mathematics` no encontrado, borrar `u/Library` entera. Código: `research/2026-12-16-sand-prototype/ClaudeNoiseLabProbe.cs.txt`. A `run.sh` hay que
  darle la ruta absoluta de la carpeta de trabajos. **La copia del paquete dentro de la sonda (`u/Packages/isl`) puede estar atrasada: copiar los `.cs` del repo antes de sacar huellas.**
- Los videos de Claudio están en `C:\Users\cebus\Desktop\Islands\Islands Audiovisual\Videos`; con `ffmpeg` se sacan fotogramas para ver lo que él ve.

**Código de prueba** (es el `TestCode` actual, con *Colour: Ground*: la app ya abre con él; *Map > View > Open 4.9 km* u *Open 1.2 km*):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=5.078;y=0.172;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;ch=1;sd=0.6;mo=0.5;me=0.6;gu=0.7;gd=0.5;sh=1;ov=rivers:1;v=2:relief,waves`

**Otras ventanas útiles, con el mismo código:** `x=5.078;y=0.172` (meandros en llanura: la del río por dentro) · `x=-2.484;y=-2.359` (montaña seca, sin agua) ·
`x=-4.172;y=-0.141` (río de 26.000 m³/s en una llanura) · `x=-14.547;y=5.453` (ladera abrupta: grava y roca) · `x=6.124;y=5.809` (boca entre barras) · `x=-12.925;y=-4.706` (barras de arena y lagunas).
Con *View x / View y* se escriben en el panel de la imagen. Falta elegir una ventana semiárida con río para el segundo bioma (D-HZ-13).

**Ritual de arranque:**
1. `git log --oneline -5` y `git status`.
2. Suite: por el puente si el anfitrión está abierto (no arranca si Unity está en *Play*); si no, por línea de comandos. 415/415.
3. Leer el material.
4. La fase de investigación que falta y un prototipo sobre una imagen volcada (trabajos `cdump` y `gdump` de la sonda; `research/2026-12-17-cell-prototype/proto.py` como base); después, en
   **un solo mensaje**, explicar el paso en sencillo y pedir las decisiones.
5. Huellas **antes** de tocar el código, con la sonda (método en `../archive/NoiseLab_H2_Startup.md`, «Cómo probar sin molestar a Claudio»): las 34 de siempre y *Rivers* y *Ground* a 4,9 y 1,2 km
   en las seis ventanas. No debe llamarse como el proyecto de Claudio. Puede quedar una sonda en `AppData/Local/Temp/claude/s/*/scratchpad/u`; copiarla con `robocopy /MT`.
6. Antes de cada prueba de Claudio, poner su código en `TestCode`, `TestName` y `TestColour` (`NoiseLab.TestMap.cs`) y pegarlo también en el mensaje.
7. Al pedir el informe de *Run all tests*, comprobar la línea `cells:` y la línea `code:`.
8. Al cerrar, una página nueva con la receta de one-pager (`~/.claude/skills/capturar/onepager.md`, con imágenes y mandos), su fila en `_comun/capturas/wrappeds.md`, y actualizar
   «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr; fuente en `research/2026-12-13_relieve_noiselab.html`).
