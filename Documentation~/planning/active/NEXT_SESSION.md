# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-18 (tarde), tras cerrar el paso 4 del detalle que se pisa (cubierta y objetos), la leyenda de los signos y la página de los mandos de ríos, con PASS de Claudio en el editor y el S22.

---

Proyecto Islands.PCG — PL-14: el detalle que se pisa. Toca el **paso 4b, «que salga Atacama»**: que en el planeta de prueba salgan palmeras, cactus y una costa seca. Después, los ajustes a ojo que quedaron y el paso 5.

El foco general está en `_comun/foco.md` (desde el 18-dic, **Carrera**): recordárselo en **una línea**.

**Material (leer primero):**
- `Documentation~/research/2026-12-18-cover-and-objects.md`: lo investigado, lo construido, lo medido y, al final, «Window finder and what it found» (las dos causas del 4b). Explicado para
  Claudio en https://claude.ai/artifact/GjaiqiTdbzjYs8S8gDEAZo (fuente: `research/2026-12-18_cubierta/`).
- `Documentation~/research/2026-12-18-chile-biomes-and-flora.md`: 16 zonas de Chile, reglas, tamaños y densidades. **Regla Chile primero** (`project_instructions.md`). Casi todos sus rangos
  de lluvia y temperatura vienen de la memoria del modelo: provisionales. No se pudieron abrir Luebert y Pliscoff (libro), Gajardo 1994 ni el Catastro de CONAF.
- `Documentation~/planning/active/Hydrology_Module_Design.md` §5c (pasos 1 a 6, con el 4 hecho) y §10 (D-HZ-12 y D-HZ-27 a 34; las tres últimas, abiertas).
- `Samples/0.1.0-preview/NoiseLab/`: `NoiseLab.CoverJob.cs` (`CoverRule.Kind`: umbrales de palmera, t 0,65–0,80, y de cactus, t 0,50–0,60 y seco < 0,2–0,3; `Full`: densidades),
  `NoiseLab.CellsJob.cs` (`WetTop` 15 m, `WetGain` 0,3, `Over`: altura sobre el agua a la que drena; `Thing`), `NoiseLab.Cover.cs`, `NoiseLab.Cells.cs` (leyenda, signos).
- `Runtime/PCG/Layout/Maps/BiomeTable.cs` (solo leer): fila templada (t 0,5–0,75) = pradera, bosque, bosque, selva; desierto cálido solo con t ≥ 0,75 y m < 0,25.

**Verificado (2026-12-18):** suite 415/415 (13:02). Con *Cover* a 0, las 70 imágenes de referencia idénticas (`research/2026-12-17-stream-prototype/hb_hashes.txt`). `cells:` con C# = Burst
en 262.144 celdas (tipos, colores y cosas) y 0 cambios al mover: sonda, editor (14:21, 18.996 cosas con *Cover* 1) y S22 (14:28, por adb, 14.437 cosas con *Cover* 0,5, las mismas que la sonda).
Informes con `app: NoiseLab 0.14.4`. PASS de Claudio en editor y S22; vio cosas, signos y leyenda a 1,2 y 4,9 km. Coníferas: solo en cifras (`x=-12.410;y=-6.590`, 47 % de los árboles grandes a 4,9 km).

**Sin verificar:** nadie ha visto en pantalla una palmera, un cactus ni un bosque de coníferas. *Player Settings* con 0.14.4: lo escribió el agente en `ProjectSettings.asset` con el editor
abierto; el informe ya dice 0.14.4, falta que Claudio lo mire. Las páginas «Mandos de ríos y arroyos» y «Árboles uno a uno», sin revisar en el ancho del móvil. Dos tablas de candidatos
tardaron 31–32 ms sin explicación (lo normal, 0,7–5). El coste por píxel de las cosas no se midió aparte.

**El problema del 4b, medido:**
1. Este planeta no tiene desierto cálido: 0 de 2.007.045 píxeles de tierra con t > 0,75 y m < 0,2. Temperatura en tierra: mediana 0,39, 95 % bajo 0,69, máxima 0,82. Los umbrales de palmera y
   cactus se pusieron pensando en la Tierra.
2. `WetGain` moja toda tierra a menos de 15 m sobre su agua, también junto al mar: `x=0.145;y=-3.270` (t 0,61, m 0,00) sale 100 % bosque. En tres ventanas cálidas y húmedas
   (`x=-3.895;y=-0.223`, `x=6.051;y=-0.332`, `x=-4.309;y=-0.879`) no sale ninguna palmera: probablemente la humedad sube de 0,9 por lo bajo del terreno (sin comprobar).

**Trabajo propuesto, en este orden:**
1. **Decidir D-HZ-32 a 34** en un solo mensaje, con imágenes de antes y después de dos o tres ventanas (prototipo sobre volcados o con la sonda).
2. **Umbrales de palmera y cactus** a la escala del planeta (`CoverRule.Kind`). No cambia ninguna imagen con *Cover* a 0.
3. **Que el mar no moje la tierra** (`Over` / `WetGain`): cambia imágenes de *Ground* aprobadas en la costa; huellas antes y después, y referencia nueva.
4. Con el buscador, elegir la **ventana seca con río** (D-HZ-13) y ventanas de palmera y cactus; ponerlas en `TestCode` para Claudio.
5. Si sobra tiempo: los ajustes a ojo aplazados (curvas en serrucho a 4,9 km, umbrales del paso 1, tinte del dique, grosor de las barras) y que los árboles grandes se noten más a 4,9 km.

**Decisiones que pedir:** D-HZ-32 (umbrales) · D-HZ-33 (el mar no moja) · D-HZ-34 (¿tocar el clima del planeta de prueba si aun así no hay desierto?) · ¿entran ya formas chilenas que faltan
(coirón, llareta, quila, puya, tillandsia, nalca) o se dejan para el paso 6?

**Los seis pasos** (detalle en el diseño §5c): 1 qué es cada celda ✔ · 2 el río por dentro ✔ · 3 arroyos menores ✔ · 4 cubierta y objetos ✔ (4b abierto) · 5 la vista de celdas de 305 m y
modo caminar · 6 patrones por bioma, a elegir.

**Versión de la app:** `0.<PL>.<paso>` en `ProjectSettings/ProjectSettings.asset` del anfitrión (sin git). Hoy 0.14.4, código de Android 4. El 4b no la sube, salvo que Claudio diga otra cosa.
Los informes del S22 están en `/storage/emulated/0/Android/data/com.ClaudioBustamante.NoiseLab/files/`.

**Pendiente menor (medido, sin arreglar):** bosque con 240 cosas por hectárea (380 buscadas). A 4,9 km los árboles grandes casi no se notan (aceptado por Claudio: «es normal a esta
distancia»). Un arroyo que acaba en mar o lago puede quedarse corto. Los ríos bajo el umbral de los tramos y el agua ancha de las bocas siguen con pincel. Las barras miden 1–2 píxeles a
4,9 km. `cellDepths` existe y nada lo lee. El signo del árbol parece una flecha. El título de la imagen, cortado en el móvil. Las 75 capturas rescatadas del 12 al 17-dic, sin describir
(`Islands Audiovisual\Capturas\INDICE.md`).

**Fuera de alcance:** `Runtime/` (la tabla de biomas no se toca), la vista de 305 m (paso 5), aldeas y población, jugabilidad (es de `mundo-islas`).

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
- **El buscador de ventanas** (`research/2026-12-18-window-finder/find.py "<condición>" [n]`): necesita el barrido del planeta en `pc/` junto al script (32 trabajos `cdump` de zoom 4, unos
  3 minutos; las líneas de `jobs.txt` están descritas en la nota). Nombres: `t`, `m`, `h`, `river`, `c`, `lat`. Da `x=…;y=…` listos para el código. **Comprobar siempre la ventana con una
  imagen**: lo que dice el planeta a 9,8 km no es lo que sale de cerca.
- **`x`, `y` del código son la esquina inferior izquierda de la vista; la imagen de cerca se centra en `x + 0,5`, `y + 0,5`.**
- La rejilla de 39 km de los ríos (`riverRain`) no es la humedad que leen las celdas: para buscar, usar `bigTemp` y `bigMoist` de una imagen.
- **Una regla con umbrales «de la Tierra» se comprueba contra la distribución real del planeta antes de darla por buena:** palmera y cactus pasaron todas las comprobaciones sin poder salir.
- `mk.py` (`code(win, **kv)`) añade la clave si no está; antes la ignoraba en silencio (`cv` salió a 0 en una tanda entera).
- **Las capturas que pasa Claudio se copian** a `C:\Users\cebus\Desktop\Islands\Islands Audiovisual\Capturas\<fecha>\` con nombre y fila en `INDICE.md` (memoria `guardar-capturas`).
- Solo una sonda a la vez: una segunda instancia de Unity falla con «Aborting batchmode».

**Código de prueba** (es el `TestCode` actual, con *Colour: Ground* y *Cover* 0,5: la app ya abre con él; *Map > View > Open 1.2 km* u *Open 4.9 km*):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=5.141;y=0.156;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;ch=1;sd=0.6;mo=0.5;me=0.6;gu=0.7;gd=0.5;cv=0.5;sh=1;ov=rivers:1;v=2:relief,waves;xf=-767,-562`

**Otras ventanas útiles, con el mismo código** (*View x* / *View y*): `x=-12.410;y=-6.590` (69°S, coníferas) · `x=0.145;y=-3.270` (costa seca que hoy sale bosque) ·
`x=-3.895;y=-0.223` (cálida y húmeda, sin palmeras hoy) · `x=5.078;y=0.172` (río de 13.700 m³/s, cauces viejos) · `x=6.124;y=5.809` (boca entre barras) · `x=-2.484;y=-2.359` (montaña fría y
seca) · `x=-4.172;y=-0.141` (río de 26.000 m³/s) · `x=-14.547;y=5.453` (ladera abrupta: grava y roca) · `x=-12.925;y=-4.706` (barras de arena y lagunas).

**Ritual de arranque:**
1. `git log --oneline -5` y `git status`.
2. Suite: por el puente si el anfitrión está abierto (no arranca si Unity está en *Play*); si no, por línea de comandos. 415/415.
3. Leer el material.
4. Sonda: puede quedar en `AppData/Local/Temp/claude/s/*/scratchpad/u`; copiarla con `robocopy /MT`, copiar los `.cs` del repo a `u/Packages/isl` y sacar las 70 huellas con *Cover* a 0
   **antes** de tocar el código (referencia: `research/2026-12-17-stream-prototype/hb_hashes.txt`). Rehacer el barrido del buscador si no está.
5. Prototipo del 4b y, en **un solo mensaje**, explicar el paso en sencillo y pedir D-HZ-32 a 34.
6. Antes de cada prueba de Claudio, poner su código en `TestCode`, `TestName` y `TestColour` (`NoiseLab.TestMap.cs`) y pegarlo también en el mensaje.
7. Al pedir el informe de *Run all tests*, comprobar las líneas `app:`, `cells:` y `code:`, en el editor y en el S22 (por adb).
8. Al cerrar, una página nueva con la receta de one-pager, su fila en `_comun/capturas/wrappeds.md`, y actualizar «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr).
