# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-17 (anochecer), tras cerrar el paso 2 del detalle que se pisa (el río por dentro) con PASS de Claudio en el editor y el S22.

---

Proyecto Islands.PCG — PL-14: el detalle que se pisa. Primero, **el nombre y la versión de la app**; después, paso 3 de seis: **arroyos menores**.

El foco general sigue en `_comun/foco.md` (desde el 18-dic, Carrera): recordárselo en **una línea**.

**Material (leer primero):**
- `Documentation~/research/2026-12-17-detail-at-walking-scale.md`: secciones «Step 2» (lo investigado, lo construido y lo medido) y la tabla «Landscape rules with numbers».
  Explicado para Claudio en https://claude.ai/artifact/XXWuhgPay5FpUT6NPoNpWY (fuente: `research/2026-12-17_rio/`). Imágenes del resultado: `research/2026-12-17-river-prototype/built_*.png`.
- `Documentation~/planning/active/Hydrology_Module_Design.md` §5c (pasos 1 a 6) y §10 (D-HZ-10 a D-HZ-22).
- `Samples/0.1.0-preview/NoiseLab/`: `NoiseLab.RiverBed.cs` (`BedOf`, `BedReaches`, `RiverBed`, `Course`), `NoiseLab.RiverBedJob.cs` (`BedBinJob`, `RiverBedJob`), `NoiseLab.Cells.cs`
  (`CellTypes`, `WideCover`, `coverLeavesBeds`), `NoiseLab.CellsJob.cs`; para los arroyos, `FineStreams` y `FineTile.drain` en `NoiseLab.Gullies*.cs`, `DrawRivers` en `NoiseLab.Rivers.cs` y
  `PaintMouths`.
- `Documentation~/project_instructions.md`, «Research before a new technique».

**Verificado (2026-12-17):** suite 415/415 (15:23Z). 70 imágenes de referencia: las 58 sin río en *Ground* idénticas; las 12 de *Ground* con agua cambian. `cells:` con C# = Burst en 262.144
celdas y 0 cambios al mover, en tres casos (sonda), en el editor (18:22; el río 6–7 ms) y en el S22 (18:28, por adb; el río 15 ms, celdas 48 ms). D-HZ-16 medida: 99,4–100 % en seis ventanas.
PASS de Claudio, que lo vio en vídeo a 4,9 y 1,2 km.

**Sin verificar:** por qué, con *Meanders* a 0, un afluente sale a trozos (`x=5.053;y=0.132;me=0;xf=0,49`, abajo a la izquierda; sale igual en *Colour: Rivers*, así que parece anterior al
paso 2; no se comprobó contra el commit de antes). Los tiempos del PC bailan hasta el doble de una tanda a otra. Diques y cauces viejos: los números con menos apoyo de la nota.

**Trabajo propuesto, en este orden:**
1. **Nombre y versión de la app (pedido por Claudio, 2026-12-17).** La build del anfitrión se instala como «SnakeCave» (`com.ClaudioBustamante.SnakeCave`, versión sin criterio). Proponerle, antes
   de tocar nada: nombre visible, identificador del paquete y regla de versionado (y si el informe de *Run all tests* debe llevar la versión). Mirar `ProjectSettings/ProjectSettings.asset` del
   anfitrión (`D:\Projects\Islands - Dungeon Generation Pipeline`, sin git). **Ojo:** cambiar el identificador instala una app nueva en el S22 y cambia la carpeta de los informes; hay que
   actualizar la memoria `adb-movil` y desinstalar la vieja. El anfitrión no tiene git: decir qué se cambió.
2. **Paso 3, arroyos menores (1–5 m de ancho):** hoy los arroyos de las cárcavas y los ríos bajo el umbral se pintan con pincel, sin interior. Llevarlos al cauce nuevo (`RiverBed`) o a una
   versión ligera; y de paso el afluente a trozos y el agua ancha de las bocas, que tampoco tiene interior.
3. **Ajustes a ojo, con Claudio delante:** umbrales del paso 1 (pantano en manchas grandes, grava 5°, roca 7°), ancho y claridad del tinte del dique, grosor de las barras (nivel del agua
   bajo las orillas, hoy 0,35 de la hondura).

**Fase de investigación que falta, corta:** ancho y hondura de arroyos de 0,1 a 10 m³/s (las fórmulas del paso 2 están ajustadas a ríos); cómo sacar su eje de las baldosas de las cárcavas
(`FineTile`, celdas de 610 m) sin que cambie con el zoom; coste por imagen en el PC y el S22.

**Decisiones que pedir, en un solo mensaje, con imagen:** nombre, identificador y versión de la app · ¿los arroyos usan el mismo cauce que los ríos o uno más simple? · ¿desde qué caudal se
ve un arroyo a 4,9 y a 1,2 km? · ¿se ajustan ya los umbrales a ojo?

**Los seis pasos** (detalle en el diseño §5c): 1 qué es cada celda ✔ · 2 el río por dentro ✔ · 3 arroyos menores · 4 cubierta y objetos (aptitud por especie; puntos con rango; **como signos**,
D-HZ-17) · 5 la vista de celdas de 305 m y modo caminar · 6 patrones por bioma, a elegir.

**Pendiente menor (medido, sin arreglar):** los rápidos reinician en cada tramo (cada 160 km y en cada confluencia). Las barras miden 1–2 píxeles a 4,9 km. La hondura por celda (`cellDepths`)
existe y nada la lee. Pintar los biomas en *Rivers* y *Biomes* tarda 23–25 ms y no se sabe por qué. El barro de las bocas (`PaintMouths`), 20–40 ms en costa. Leer alturas (12–22 ms) y clima
(8–12 ms) se repite en cada paso de flecha. El signo del árbol parece una flecha. Rayas verticales en el mar cerca de las bocas. ~50 ms por río nuevo de *Sand* en el hilo principal. El título
de la imagen, cortado en el móvil. La primera imagen cerca de un tramo de río paga 1,5 ms por tramo, una vez.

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
- **Antes de leer un informe del S22, comprobar que es de la build nueva:** su línea `cells:` debe nombrar lo que se acaba de construir y su `code:` ser el `TestCode` actual. El 17-dic el
  primer informe era de la build anterior.
- **`xf=` no es un mando:** es la parte fina de la posición dentro del código. A Claudio se le dan *View x* / *View y* con cinco decimales, o el código entero.
- Una estimación de coste se da con su margen: el río se estimó en 1–3 ms y salió en 2–7 (PC) tras tres atajos; la primera versión, 13–40.
- Potencias con exponente no entero, solo con raíces cuadradas encadenadas (Q^(3/8) = √√√(Q³)): así Burst y C# dan los mismos bits.
- La imagen que se enseña para decidir debe ser del caso que se va a construir: `cmp_8` era un brazo de delta y obligó a ampliar el alcance.

**Código de prueba** (es el `TestCode` actual, con *Colour: Ground*: la app ya abre con él; *Map > View > Open 4.9 km* u *Open 1.2 km*; un brazo de delta de 2.566 m³/s):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=5.113;y=0.18;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;ch=1;sd=0.6;mo=0.5;me=0.6;gu=0.7;gd=0.5;sh=1;ov=rivers:1;v=2:relief,waves;xf=377,-797`

**Otras ventanas útiles, con el mismo código** (*View x* / *View y*): `5.05267` / `0.13270` (río de 80 m, 255 m³/s) · `x=5.078;y=0.172` (río de 13.700 m³/s, llanura de cauces viejos) ·
`x=6.124;y=5.809` (boca entre barras) · `x=5.053;y=0.132` con *Meanders* a 0 (el afluente a trozos) · `x=-2.484;y=-2.359` (montaña seca, sin agua) · `x=-4.172;y=-0.141` (río de 26.000 m³/s) ·
`x=-14.547;y=5.453` (ladera abrupta: grava y roca) · `x=-12.925;y=-4.706` (barras de arena y lagunas). Falta elegir una ventana semiárida con río para el segundo bioma (D-HZ-13).

**Ritual de arranque:**
1. `git log --oneline -5` y `git status`.
2. Suite: por el puente si el anfitrión está abierto (no arranca si Unity está en *Play*); si no, por línea de comandos. 415/415.
3. Leer el material.
4. Proponer a Claudio nombre, identificador y versión de la app, y aplicarlo con su OK (es corto; no mezclarlo con el paso 3 en el mismo cambio).
5. La fase de investigación del paso 3 y un prototipo sobre una imagen volcada (`research/2026-12-17-river-prototype/river.py` como base; trabajos `rdump` y `tdump` de la sonda); después,
   en **un solo mensaje**, explicar el paso en sencillo y pedir las decisiones.
6. Huellas **antes** de tocar el código, con la sonda (método en `../archive/NoiseLab_H2_Startup.md`, «Cómo probar sin molestar a Claudio»): las 34 de siempre y *Rivers* y *Ground* a 4,9 y
   1,2 km en las seis ventanas; referencia de hoy en `research/2026-12-17-river-prototype/hb_hashes.txt` (las de *Ground* con agua ya no valen: sacarlas de nuevo). No debe llamarse como el
   proyecto de Claudio. Puede quedar una sonda en `AppData/Local/Temp/claude/s/*/scratchpad/u`; copiarla con `robocopy /MT`.
7. Antes de cada prueba de Claudio, poner su código en `TestCode`, `TestName` y `TestColour` (`NoiseLab.TestMap.cs`) y pegarlo también en el mensaje.
8. Al pedir el informe de *Run all tests*, comprobar la línea `cells:` y la línea `code:`, en el editor y en el S22 (por adb).
9. Al cerrar, una página nueva con la receta de one-pager (`~/.claude/skills/capturar/onepager.md`, con imágenes y mandos), su fila en `_comun/capturas/wrappeds.md`, y actualizar
   «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr; fuente en `research/2026-12-13_relieve_noiselab.html`).
