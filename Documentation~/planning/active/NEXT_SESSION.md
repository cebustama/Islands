# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-18 (mañana), tras cerrar el paso 3 del detalle que se pisa (arroyos menores) y el nombre de la app, con PASS de Claudio en el editor y el S22.

---

Proyecto Islands.PCG — PL-14: el detalle que se pisa. Primero, **dos pedidos de Claudio** (leyenda de los signos y una página de los parámetros de ríos y arroyos); después, ajustes a ojo y el paso 4 de seis: **cubierta y objetos**.

El foco general está en `_comun/foco.md` (desde el 18-dic, **Carrera**): recordárselo en **una línea**.

**Material (leer primero):**
- `Documentation~/research/2026-12-17-small-streams.md` (lo investigado, lo construido, lo medido y lo flojo del paso 3). Explicado para Claudio en https://claude.ai/artifact/Abh8V96dXBXrs8nX85XFyU
  (fuente: `research/2026-12-18_arroyos/`). Imágenes: `research/2026-12-17-stream-prototype/`.
- `Documentation~/planning/active/Hydrology_Module_Design.md` §5c (pasos 1 a 6) y §10 (D-HZ-10 a D-HZ-26).
- `Samples/0.1.0-preview/NoiseLab/`: `NoiseLab.Cells.cs` (`PaintGlyphs`, `CellGlyphs`, `CellSigns`, `GlyphsButton`: lo que toca la leyenda), `NoiseLab.Streams.cs`, `NoiseLab.RiverBed*.cs`,
  `NoiseLab.CellsJob.cs`; para la página de parámetros, los mandos de `NoiseLab.cs` y sus claves del código NL1 (`rv=`, `er=`, `sr=`, `dl=`, `wv=`, `ch=`, `sd=`, `mo=`, `me=`, `gu=`, `gd=`).
- «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr; fuente `research/2026-12-13_relieve_noiselab.html`): ya explica muchos mandos; la página nueva no debe repetirla, sino ordenar por mando.
- `Documentation~/project_instructions.md`, «Research before a new technique» (para el paso 4).

**Verificado (2026-12-18):** suite 415/415 (10:26, por el puente, tras el cambio de los signos). 70 imágenes de referencia: 68 idénticas, cambian las 2 de *Ground* con arroyo
(`research/2026-12-17-stream-prototype/hb_hashes.txt` es la referencia nueva). `cells:` con C# = Burst en 262.144 celdas y 0 cambios al mover: en tres mapas (sonda), en el editor (10:41) y en
el S22 (10:52, por adb). Informes con `app: NoiseLab 0.14.3`. PASS de Claudio en editor y S22; vio los signos a 4,9 y 1,2 km. *Player Settings* confirmado por él.

**Sin verificar:** el coste propio de los arroyos en el S22 (solo el total: celdas 35 ms, ríos y arroyos por dentro 5 ms). D-HZ-16 quedó en 97,4 %, en el límite del 97 %. Los límites de
pendiente (0,5 % y 3 %) y la sinuosidad 1,3 son nuestros. Por qué, con *Meanders* a 0, un afluente sale a trozos (`x=5.053;y=0.132;me=0;xf=0,49`). El cambio de los signos no pasó por las huellas
(los signos no entran en ellas) ni se miró junto a un río ancho o una costa: puede salir una fila de ondas en la orilla.

**Trabajo propuesto, en este orden:**
1. **Leyenda de los signos (pedido por Claudio, 2026-12-18):** qué significa cada signo, que se pueda mostrar y ocultar, sobre el mapa o en la sección *View*. Proponerle antes dónde va y cómo se ve
   en el móvil (373 × 800 unidades). Incluir la onda azul sobre suelo (arroyo). Es IMGUI: corto.
2. **Página de los parámetros de ríos y arroyos (pedido por Claudio, 2026-12-18):** un one-pager con cada mando que afecta a ríos o arroyos: qué representa y cómo cambia el mapa con su valor.
   Leer cada mando en el código antes de escribirlo (no de memoria); con imágenes de la app a dos valores si caben. Receta: `~/.claude/skills/capturar/onepager.md`; fila en `_comun/capturas/wrappeds.md`.
3. **Ajustes a ojo, con Claudio delante:** las curvas en serrucho a 4,9 km (amplitud mínima en píxeles o quitar la onda si no cabe), umbrales del paso 1 (pantano, grava 5°, roca 7°), tinte del
   dique, grosor de las barras.
4. **Paso 4, cubierta y objetos** (aptitud por especie con ganador; puntos con rango fijo; **como signos**, D-HZ-17): con su fase de investigación y decisiones en un solo mensaje.

**Decisiones que pedir:** dónde va la leyenda · qué mandos entran en la página (¿solo *Rivers* y de cerca, o también clima y erosión?) · ¿se desinstala ya la app vieja SnakeCave del S22?
(`adb uninstall com.ClaudioBustamante.SnakeCave`, solo con su OK) · ¿ajustes a ojo antes del paso 4?

**Los seis pasos** (detalle en el diseño §5c): 1 qué es cada celda ✔ · 2 el río por dentro ✔ · 3 arroyos menores ✔ · 4 cubierta y objetos · 5 la vista de celdas de 305 m y modo caminar ·
6 patrones por bioma, a elegir.

**Versión de la app:** `0.<PL>.<paso>` en `ProjectSettings/ProjectSettings.asset` del anfitrión (sin git; copia del original de antes del cambio: no se guardó fuera del temporal). Al cerrar el
paso 4, subir a 0.14.4 y `AndroidBundleVersionCode` a 4. Los informes del S22 están en `/storage/emulated/0/Android/data/com.ClaudioBustamante.NoiseLab/files/`.

**Pendiente menor (medido, sin arreglar):** un arroyo que acaba en mar o lago puede quedarse corto de la orilla. Los ríos del planeta bajo el umbral de los tramos y el agua ancha de las bocas
siguen con pincel. Los rápidos reinician en cada tramo. Las barras miden 1–2 píxeles a 4,9 km. La hondura por celda (`cellDepths`) existe y nada la lee. Pintar los biomas en *Rivers* y *Biomes*
tarda 23–25 ms. El barro de las bocas (`PaintMouths`), 20–40 ms en costa. Leer alturas y clima se repite en cada paso de flecha. El signo del árbol parece una flecha. Rayas verticales en el mar
cerca de las bocas. ~50 ms por río nuevo de *Sand* en el hilo principal. El título de la imagen, cortado en el móvil.

**Fuera de alcance:** `Runtime/`, la vista de 305 m (paso 5), aldeas y población, jugabilidad (es de `mundo-islas`).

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
- **Antes de leer un informe del S22, comprobar que es de la build nueva:** su línea `cells:` debe nombrar lo que se acaba de construir y su `code:` ser el `TestCode` actual. El 17-dic el
  primer informe era de la build anterior.
- **`xf=` no es un mando:** es la parte fina de la posición dentro del código. A Claudio se le dan *View x* / *View y* con cinco decimales, o el código entero.
- Una estimación de coste se da con su margen: el río se estimó en 1–3 ms y salió en 2–7 (PC) tras tres atajos; la primera versión, 13–40.
- Potencias con exponente no entero, solo con raíces cuadradas encadenadas (Q^(3/8) = √√√(Q³)): así Burst y C# dan los mismos bits.
- La imagen que se enseña para decidir debe ser del caso que se va a construir: `cmp_8` era un brazo de delta y obligó a ampliar el alcance.
- **Con signos, un cuadro es lo que sea el píxel de su centro:** todo lo que mida menos que un cuadro (arroyos, y mañana caminos u objetos) necesita su regla para verse (D-HZ-26).
- Mover una ventana de prueba: con `x`/`y` en pasos de 0,001 y un `xf` pequeño; un `xf` grande se sale de rango. Comprobar dónde cae con el trabajo `zdump` de la sonda.
- En la sonda, mirar si el nombre de un trabajo ya existe antes de añadirlo (`sdump` y `fdump` existían; el de los arroyos es `zdump`).
- Si un sub-agente de investigación descarga con `curl` lo que la herramienta no pudo abrir, decírselo a Claudio y anotarlo en el registro de acceso.

**Código de prueba** (es el `TestCode` actual, con *Colour: Ground*: la app ya abre con él; *Map > View > Open 4.9 km* u *Open 1.2 km*; tres arroyos de 5 a 15 m que se juntan):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=5.141;y=0.156;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;ch=1;sd=0.6;mo=0.5;me=0.6;gu=0.7;gd=0.5;sh=1;ov=rivers:1;v=2:relief,waves;xf=-767,-562`

**Otras ventanas útiles, con el mismo código** (*View x* / *View y*): `5.05267` / `0.13270` (río de 80 m, 255 m³/s) · `x=5.078;y=0.172` (río de 13.700 m³/s, llanura de cauces viejos) ·
`x=6.124;y=5.809` (boca entre barras) · `x=5.053;y=0.132` con *Meanders* a 0 (el afluente a trozos) · `x=-2.484;y=-2.359` (montaña seca, sin agua) · `x=-4.172;y=-0.141` (río de 26.000 m³/s) ·
`x=-14.547;y=5.453` (ladera abrupta: grava y roca) · `x=-12.925;y=-4.706` (barras de arena y lagunas). Falta elegir una ventana semiárida con río para el segundo bioma (D-HZ-13).

**Ritual de arranque:**
1. `git log --oneline -5` y `git status`.
2. Suite: por el puente si el anfitrión está abierto (no arranca si Unity está en *Play*); si no, por línea de comandos. 415/415.
3. Leer el material.
4. Proponer a Claudio la leyenda (dónde y cómo) y el alcance de la página de parámetros, en un solo mensaje; hacerlas con su OK.
5. Para el paso 4: fase de investigación y prototipo sobre una imagen volcada; después, en **un solo mensaje**, explicar el paso en sencillo y pedir las decisiones.
6. Huellas **antes** de tocar el código que pinta, con la sonda (método en `../archive/NoiseLab_H2_Startup.md`, «Cómo probar sin molestar a Claudio»): referencia en
   `research/2026-12-17-stream-prototype/hb_hashes.txt`. Puede quedar una sonda en `AppData/Local/Temp/claude/s/*/scratchpad/u`; copiarla con `robocopy /MT`.
7. Antes de cada prueba de Claudio, poner su código en `TestCode`, `TestName` y `TestColour` (`NoiseLab.TestMap.cs`) y pegarlo también en el mensaje.
8. Al pedir el informe de *Run all tests*, comprobar las líneas `app:`, `cells:` y `code:`, en el editor y en el S22 (por adb).
9. Al cerrar, una página nueva con la receta de one-pager, su fila en `_comun/capturas/wrappeds.md`, y actualizar «Relieve de NoiseLab».
