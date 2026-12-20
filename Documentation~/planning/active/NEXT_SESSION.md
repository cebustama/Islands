# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-20 (noche), tras cerrar «leer el mapa» (*Tap: reads* y *Signs* de 20 a 313 km) con las pruebas de Claudio en el editor y en el S22.

---

Proyecto Islands.PCG — PL-14: el detalle que se pisa. Toca **elegir el siguiente paso** entre los de la cola, con una recomendación (el paso 5: caminar).

El foco general está en `_comun/foco.md` (Carrera y ALWTTT): recordárselo en **una línea**.

**Criterio de Claudio (D-HZ-38, 2026-12-20):** el sistema debe ser expresivo, interesante y sorprendente; no hace falta simular la Tierra 1:1. Condiciones: control (cada mando con
0 = apagado), observabilidad y pruebas con números. Más adelante quiere elementos fantásticos o de ciencia ficción sobre los mismos sistemas.

**Material (leer primero):**
- `Documentation~/research/2026-12-20-reading-the-map.md`: formas comparadas, lo construido, lo medido y los límites. Batería en `research/2026-12-20-reading-the-map/battery-far-signs.json`. Explicado en «Tocar y leer», https://claude.ai/artifact/Qr8DxV9Wzmt3bpzvHbeEVF (fuente: `research/2026-12-20_leer_el_mapa/`).
- `Samples/0.1.0-preview/NoiseLab/NoiseLab.Read.cs` (el cuadro de lectura), `PaintFarGlyphs` en `NoiseLab.Zoom.cs` y `SquareSign` en `NoiseLab.Cells.cs`.
- `Documentation~/research/2026-12-20-chilean-forms.md` y `NoiseLab.CoverJob.cs` (`CoverRule.Kind`: todas las reglas de qué crece dónde), si se elige más paisaje.
- **Usar *Tap: reads* desde ya** para saber qué es un punto, en vez de volcar `cellThings` con la sonda.

**Las herramientas, en dos líneas (para usarlas desde ya en cada prueba):**
- **Grabar:** botón redondo junto a cada play (un solo interruptor). Deja `NoiseLab-outputs/<fecha>/<versión>_<mando>_<hora>/` con las fotos, `list.txt` e `info.txt`, y en el editor el `.mp4`.
- **Batería:** *Run battery* (página de *Run all tests*) lee el JSON del portapapeles o `NoiseLab-outputs/battery.json`. **El agente escribe el JSON de cada tanda de pruebas y lo deja en
  ese archivo** (en el S22, con `adb push` a `…/files/NoiseLab-outputs/battery.json`); Claudio solo pulsa el botón y dice «listo»; el agente lee `battery.txt` y los fotogramas.
  Las carpetas del S22 se sacan con `adb pull` y se unen con la orden de `ffmpeg` de la nota.

**1. Elegir (pedir la decisión a Claudio, con una recomendación):**
- **Paso 5 (recomendado):** la vista de celdas de 305 m y el modo caminar (técnica nueva: fase de investigación primero). Es el que da nombre a PL-14, y ya se puede leer cada casilla.
- **Más paisaje chileno:** el campo de la estación seca (lo piden el ñadi y el matorral esclerófilo); pomponal (pide historia de fuego); helecho arborescente (queda un tipo de cosa libre, el 15); quila contra colihue (la regla no sabe la altura); suelo removido de verdad (derrumbes) en vez de «toda ladera empinada» para la nalca.
- **Rematar la lectura** (pequeño): medir lo que cuesta *reads* y el trazado extra de ríos (PC y S22); que una batería pueda pedir una lectura; la leyenda de lejos solo con los signos que salen; buscar el «Leak Detected» y la línea celeste lisa de la captura de 78 km.
- Además en cola: la ladera soleada de matorral cae directo a suelo desnudo (escalones de 0,25 en la tabla de biomas) y la niebla da bosque y no lomas bajas; agua subterránea, viento, sal, suelo volcánico, nieve que dura; elementos fantásticos (idea de Claudio, sin fecha).
- **Editor contra S22:** buscar la causa (qué función da otro último bit en ARM) solo si Claudio lo pide; no tocar `Runtime/` por esto sin hablarlo.
- Mejoras posibles de las herramientas, solo si las pide: una lámina con el primer y el último fotograma de cada prueba; borrar salidas viejas; grabar la vista de paneles con su leyenda; subir la versión de la app (sigue 0.14.5: hacerlo con Unity cerrado).

**Verificado (2026-12-20, noche):** suite 415/415 (21:24, por el puente, con el código final). Sonda: 45 huellas de las imágenes de cerca iguales antes y después (42 de *Ground* y 3 con signos: `0d3982e5`, `a4625f82`, `c6d6aea5`). **Claudio, editor:** batería `far-signs` 5 de 5 y lectura a mano a 1,2 y 78 km, PASS; vio el río a trozos a 78 km, corregido y PASS. **S22** (build de las 22:10): *Run all tests* de las 22:12 (`app: NoiseLab 0.14.5`, `cells:` 0 de 262.144, Burst 29 ms) y batería 5 de 5, leída por adb. **Juicio de Claudio sobre las formas de Chile (pendiente del cierre anterior): «todo OK, todo PASS».**

**Sin verificar:** el coste de *reads* (7 números por celda, 7,3 MB por imagen) y del trazado extra de ríos con signos de lejos. El veredicto de Claudio sobre la lectura por toques en el S22 (dijo «listo»). De dónde sale un «Leak Detected: Persistent allocates 295» que apareció una vez en el editor (lo nuevo solo usa `TempJob`). Qué es la línea celeste lisa sobre la imagen de 78 km de su captura. De antes: la causa de la diferencia entre x64 y ARM; el coste del campo de niebla del planeta; la parte del planeta que es turbera; la escala de temperatura a grados es nuestra; las páginas del 18 y el 20-dic, sin revisar en el ancho del móvil; la leyenda de 28 signos dentro del panel del móvil.

**Baterías del 20-dic.** La última, `far-signs` (`research/2026-12-20-reading-the-map/battery-far-signs.json`; es la copia que hay en `NoiseLab-outputs/battery.json` del anfitrión y del S22): el río `x=5.141;y=0.156` a 313 km (signos grandes), 78 y 20 km (pequeños), `x=-1.871;y=0.949` a 313 km y la nalca a 1,2 km con signos grandes. La de las formas (`research/2026-12-20-chilean-forms/battery-chile-forms.json`; la de los campos, en `research/2026-12-20-recording-and-batteries/battery-chile-fields.json`):
| # | Ventana | Escala | Mando | Qué sale |
| --- | --- | --- | --- | --- |
| 1 | `x=-1.871;y=0.949` (16°N, 3.700 m) | 1,2 km | *Cover* 0 → 0,5 | coirón 59 %, cojines de bofedal 15 % |
| 2 | `x=-1.684;y=-1.848` (15°S) | 1,2 km | *Aspect* 0 → 1 | llareta 32 → 49 %, coirón 46 → 4 % |
| 3 | `x=-10.301;y=-4.480` (45°S) | 1,2 km, signos | foto fija | coirón 98 % |
| 4 | `x=-12.496;y=-6.168` (64°S) | 1,2 km | *Cover* 0 → 0,5 | cojines de turbera 95 % |
| 5 | `x=-4.277;y=-6.699` (70°S) | 1,2 km | *Cover* 0 → 0,5 | quila 25 % |
| 6 | `x=5.301;y=-3.160` (30°S) | 1,2 km | *Fog* 0 → 0,5 | tillandsia 34 %, en hileras |
| 7 | `x=-14.941;y=-7.355` (77°S) | 4,9 km | *Cover* 0 → 0,5 | hualve: 6,1 árboles grandes por hectárea |
| 8, 9 | `x=-4.363;y=-6.605` (69°S, ladera) | 1,2 km; con signos | *Cover* 0 → 0,5; foto fija | nalca 45 % |

**Los pasos** (detalle en el diseño §5c): 1 qué es cada celda ✔ · 2 el río por dentro ✔ · 3 arroyos menores ✔ · 4 cubierta y objetos ✔ · 4b Atacama ✔ · campos de Chile ✔ ·
herramientas de prueba ✔ · formas de Chile ✔ · leer el mapa ✔ · 5 la vista de celdas de 305 m y modo caminar · 6 patrones por bioma, a elegir.

**Versión de la app:** `0.<PL>.<paso>` en `ProjectSettings/ProjectSettings.asset` del anfitrión (sin git). Hoy 0.14.5, código de Android 5.
Los informes del S22 están en `/storage/emulated/0/Android/data/com.ClaudioBustamante.NoiseLab/files/`.

**Pendiente menor (medido, sin arreglar):** un cactus mide menos que un píxel a 1,2 km. Bosque con 240 cosas por hectárea (380 buscadas). Un arroyo que acaba en mar o lago puede
quedarse corto. `cellDepths` existe y nada lo lee. El signo del árbol parece una flecha. El título de la imagen, cortado en el móvil. Los bordes de la franja de niebla se ven rectos.
Las 75 capturas rescatadas del 12 al 17-dic, sin describir (`Islands Audiovisual\Capturas\INDICE.md`).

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

- **El buscador ordena por «más río», y junto a un río grande el suelo está regado (*Fertile*):** para una ventana seca, pedir `river==0`. Su `m` es la del clima sola. El 18-dic esto
  llevó a un diagnóstico falso (el cactus sí salía).
- **Un diagnóstico leído en el código se comprueba con un prototipo antes de darlo por causa:** «el mar moja la costa» era falso; quitarlo no cambió ningún tipo en 13 ventanas.
- La humedad que leen las celdas se puede volcar con el trabajo `cdump` a 0,00390625 (`temp.bin`, `moist.bin`: son las del clima, antes de `Watered`).
- **Una regla que pide algo que el planeta no tiene no sale:** el bofedal pedía un arroyo y en el altiplano seco no hay ninguno en la ventana. Antes de dar una regla por hecha, verla
  salir en una ventana.
- **La humedad de cerca no es la del barrido de 9,8 km:** cuatro ventanas «húmedas» del buscador tenían 0,29–0,39 de cerca. Volcar con `cdump` antes de fiarse.
- **La rejilla del planeta (39 km) empieza en x = 0; el barrido del buscador, en x = −16.** Para cruzarlos, girar las columnas media vuelta (`np.roll(a, 512, 1)`).
- **Una ventana con y bajo −8 está más allá del polo:** la vista se recorta y la prueba de «imagen movida» falla entera, también sin cambios. No es una ventana.
- Un número por fila que necesite trigonometría (tangente de la latitud, techo de la nube) se calcula en C# y se pasa al trabajo en un arreglo: Burst y C# leen el mismo valor.
- Un mando nuevo: 0 = apagado con los bits de antes (guardar con `if (mando > 0)` en el trabajo), 0,5 = la regla tal cual, y `CellCheck` lo enciende para comprobarlo.
- Los archivos `.cs` de NoiseLab mezclan finales de línea (`Rivers.cs` usa CRLF): al editar con un guion, leer y escribir respetando el de cada archivo.
- Trabajos de la sonda para los campos: `fogdump` (campo de niebla y clima del planeta), `cdump` (clima y suelo liso de una ventana), `cpan` (imagen movida), `ccheck`.
- La sonda de esta sesión quedó en `AppData/Local/Temp/claude/s/123879385307/scratchpad` (`u`, `pc`, `mk.py`, `find.py`, `planet.py`, `run.sh`), al día con el repo; `planet.py` y
  `wins.py` están también en `research/2026-12-20-fields-prototype/`.
- **Claudio manda videos sin veredicto escrito:** sacar fotogramas con `ffmpeg` y decir qué se ve; si algo no es lo esperado, preguntarlo.

- **Las herramientas de prueba (20-dic):** el resumen de «antes» de un play se toma en su primer fotograma, no antes de pulsar. En `ffmpeg concat`, el último archivo se repite y
  lleva la mitad de la duración que se quiere. `Unity -batchmode` falla si el anfitrión está abierto: entonces, por el puente (`ClaudeTests/run.trigger`); el puente compila antes.
- Un archivo `.cs` nuevo en el paquete: Unity crea su `.meta` al compilar; va en el mismo commit.
- Una batería deja unos 30 MB por cada 100 fotos de 512 px; `NoiseLab-outputs/` está en el anfitrión (sin git) y nada lo borra.

- **Las formas de Chile (20-dic):** el clima de este planeta no es el de la Tierra: sus alturas secas tienen t 0,35–0,43 y no la puna de 0–5 °C. Antes de poner un umbral, volcar t y humedad de las ventanas con `cdump`. Dos reglas no salieron a la primera (llareta, nalca).
- **El resumen solo nombra las cosas con 1 % o más:** una forma que vive en una franja fina (la nalca junto al agua) no aparece aunque esté. Contarla con el trabajo `tdump` de la sonda, que desde el 20-dic deja también `_things.bin` y el `.png` (`kinds.py`).
- **Lo que Claudio ha visto con sus ojos pesa más que la regla prudente:** la nalca salía poco hasta que contó la Carretera Austral. Preguntarle por los paisajes que conoce antes de fijar densidades.
- `robocopy` desde Git Bash destroza los `/E`: copiar la sonda desde PowerShell. Los `.cs` de NoiseLab tienen finales LF en el disco (git avisa de CRLF, pero no lo son).
- `mk.py` escribe un archivo al importarlo: darle `sys.argv` antes (`wj2.py`, `wj3.py` de la sonda lo hacen).
- La sonda de esta sesión quedó en `AppData/Local/Temp/claude/s/832378187973/scratchpad` (`u`, `pc`, `mk.py`, `wj2.py`, `wj3.py`, `kinds.py`, `sumr.py`, `find.py`, `find2.py` con `steep`, `cmp.py` y `where.py` para comparar dos carpetas de una batería), al día con el repo.

- **Leer el mapa (20-dic):** el ritual pide las huellas **antes** de tocar `CellJob`; si se olvida, la copia del paquete dentro de la sonda sigue en el último commit y sirve de «antes».
- **Lo que la imagen dibuja no es lo que un signo debe contar:** la imagen de lejos lleva arroyos finos (1 % de *River from*); con ellos casi toda casilla lluviosa tenía onda. Para los signos, los ríos se trazan aparte sin ellos.
- **Una regla por número de píxeles parte lo que es fino:** «río de 2 píxeles o más» dejó a trozos el río de 1 píxel. Mejor decidir por importancia (qué ríos) y luego «lo cruza o no».
- Jobs de la sonda para signos: `nombre|glyph|<escala>/<1 o 2>|<código>` (escala 0.25 = 313 km, 0.0625 = 78, 0.015625 = 20, 0.00390625 = 4,9, 0.0009765625 = 1,2). Los 7 de esta sesión, en `AppData/Local/Temp/claude/s/950961745281/scratchpad/g.txt`; la sonda (`…/832378187973/scratchpad/u`) está al día con el repo.

**Código de prueba** (es el `TestCode` actual: la ventana del coirón y el bofedal, con *Colour: Ground*, *Cover* 0,5, *Aspect* 0,75, *Waterlogging* 0,5 y *Fog* 0,5; *Map > View > Open 1.2 km*):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=-1.871;y=0.949;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;ch=1;sd=0.6;mo=0.5;me=0.6;gu=0.7;gd=0.5;cv=0.5;as=0.75;wl=0.5;fg=0.5;sh=1;ov=rivers:1;v=2:relief,waves`

**Otras ventanas útiles, con el mismo código:** las de la batería de arriba · `x=14.621;y=2.879` (38°N, ladera y puya) · `x=-11.512;y=-3.668` (36°S, puyas) · `x=-15.566;y=-6.730` y `x=-3.285;y=-6.512` (70°S, bosque lluvioso con turbera) · `x=-3.895;y=-0.223` (palmar) · `x=-4.887;y=-3.348` (desierto fresco) · `x=0.402;y=-3.324`
(interior seco) · `x=1.684;y=-3.480` (costa seca) · `x=1.176;y=-2.309` (oasis) · `x=5.141;y=0.156` (el río de siempre) · `x=-12.410;y=-6.590` (69°S, coníferas) ·
`x=6.124;y=5.809` (boca entre barras) · `x=-14.547;y=5.453` (ladera abrupta) · `x=-1.684;y=-1.848` (15°S, valles con pantano) · `x=-16.480;y=5.223` (64°N, turbera).

**Ritual de arranque:**
1. `git log --oneline -5` y `git status`.
2. Suite: por el puente si el anfitrión está abierto (no arranca si Unity está en *Play*); si no, por línea de comandos. 415/415.
3. Leer el material.
4. En **un solo mensaje**: la decisión del punto 1 con una recomendación (y preguntar el veredicto de la lectura por toques en el S22, que quedó sin decir).
5. Si lo elegido es técnica nueva, fase de investigación primero (`project_instructions.md`), con Chile primero y registro de acceso.
6. Si se toca `CellJob` o lo que pinta el mapa: copiar la sonda con `robocopy /MT`, copiar los `.cs` del repo a `u/Packages/isl` y sacar las 70 huellas **antes** de tocar el código (son con *Cover* a 0: si se toca la cubierta, sacar además el «antes» con *Cover* 0,5 de las ventanas de la batería).
7. Cada prueba de Claudio, como batería: el JSON en `NoiseLab-outputs/battery.json` (y en el S22 por adb), con su código también pegado en el mensaje; `TestCode`, `TestName` y
   `TestColour` al día en `NoiseLab.TestMap.cs`.
8. Al pedir el informe de *Run all tests*, comprobar las líneas `app:`, `cells:` y `code:`, en el editor y en el S22 (por adb), y la hora de instalación de la build
   (`adb shell dumpsys package com.ClaudioBustamante.NoiseLab | grep lastUpdateTime`).
9. Al cerrar, una página nueva con la receta de one-pager, su fila en `_comun/capturas/wrappeds.md`, y actualizar «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr).
