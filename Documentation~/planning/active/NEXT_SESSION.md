# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-20 (mañana), tras cerrar los campos que pide Chile (orientación, encharcamiento y niebla) con las pruebas de Claudio en el editor y en el S22.

---

Proyecto Islands.PCG — PL-14: el detalle que se pisa. Toca **las herramientas de prueba que pidió Claudio (2026-12-20)**, porque harán más fáciles todas las pruebas que vienen:
grabar un video al dar a play a un mando, y una batería de pruebas que se importa y se graba sola. Antes, un arreglo pequeño: la leyenda de los signos no debe tapar el mapa.

El foco general está en `_comun/foco.md` (Carrera y ALWTTT): recordárselo en **una línea**.

**Criterio de Claudio (D-HZ-38, 2026-12-20):** el sistema debe ser expresivo, interesante y sorprendente; no hace falta simular la Tierra 1:1. Se cubren las posibilidades reales y, si
salen demasiado raras, se suben los pesos internos para que se vean. Condiciones: control (cada mando con 0 = apagado), observabilidad y pruebas con números. Más adelante quiere
elementos fantásticos o de ciencia ficción sobre los mismos sistemas.

**Material (leer primero):**
- `Documentation~/research/2026-12-20-aspect-fog-waterlogging.md`: lo investigado, lo construido y lo medido de los tres campos, con sus límites. Explicado en
  https://claude.ai/artifact/7gQ7r13Q4c6b8ohtZ7UJq8 (fuente: `research/2026-12-20_campos_chile/`).
- Capturas con sus dibujos: `C:\Users\cebus\Desktop\Islands\Islands Audiovisual\Capturas\2026-12-20\` (`turbera_1.2km_idea-leyenda-a-la-izquierda.png`,
  `idea_casilla-para-grabar-junto-al-play.png`), descritas en `INDICE.md`.
- `Samples/0.1.0-preview/NoiseLab/`: `NoiseLab.Play.cs` (el botón de play de cada mando), `NoiseLab.Cells.cs` (`DrawGlyphLegend`, `GlyphsButton`; los tres mandos nuevos),
  `NoiseLab.TestMap.cs`, y cómo guarda hoy la app el informe y la foto de *Run all tests* (`noiselab-tests-<fecha>.txt`, `noiselab-snapshot-<fecha>.png` en `persistentDataPath`).

**Lo pedido, en sus palabras y sin diseñar todavía:**
1. **Leyenda sin tapar el mapa.** «Con signs, mover el mapa a la derecha y legend a la izquierda para no cubrir el mapa». En el móvil (373 × 800 unidades) no cabe al lado: decidir allí.
2. **Grabar al dar a play.** «Con un toggle, grabar un video al darle a play a algún parámetro y guardarlo etiquetado correctamente (versión, parámetro, fecha) en una carpeta de outputs
   de NoiseLab». En su dibujo, una casilla a la izquierda del botón de play de cada mando.
3. **Baterías programadas.** «Importar parámetros de tests (puede ser por JSON), incluyendo los parámetros que irán variando, y poder programar la grabación de este o estos videos para
   automáticamente cubrir una batería de tests y parámetros».

**Es técnica nueva: fase de investigación primero** (`project_instructions.md`). Preguntas que resolver antes de proponer:
- Cómo se graba en Unity 6 sin dependencias nuevas, en el editor **y** en el S22: fotogramas PNG a una carpeta (y `ffmpeg` en el PC para unirlos), Unity Recorder (solo editor),
  `MediaEncoder` (solo editor), o un GIF propio. Qué pesa cada uno y cuánto frena el play.
- Qué se graba: solo la imagen del mapa, o también el mando y su valor (para que el video se explique solo). Propuesta del agente: imagen + una franja con versión, mando, valor y código.
- Nombre y carpeta: `NoiseLab-outputs/<fecha>/<versión>_<mando>_<hora>`; junto al video, un `.txt` con el código NL1 y el resumen de `cells:` al principio y al final.
- El formato de la batería: una lista de {nombre, código NL1, colour, escala, mandos que varían con desde/hasta/pasos}. Las 7 pruebas del 20-dic son el primer caso (abajo).
- La sonda (`ClaudeNoiseLabProbe`) ya hace baterías en modo batch para el agente: ver qué se puede compartir y qué no (la sonda no es parte de la app).

**Decisiones que pedir:** si el video sale de la app en los dos sitios o solo del editor; si la batería vive en la app (botón «Run battery») o es una herramienta del editor; y el orden
(recomendado: leyenda → grabar al dar a play → batería).

**Verificado (2026-12-20):** suite 415/415 (06:34, por el puente). Con los tres mandos a 0, las 70 imágenes de referencia idénticas (`research/2026-12-17-stream-prototype/hb_hashes.txt`).
Sonda: C# = Burst en 262.144 celdas con los tres mandos puestos; imagen movida al este, al norte y en diagonal, a 4,9 y 1,2 km, en ventanas de los tres campos: 0 cambios. Claudio:
prueba 2 PASS con captura; pruebas 1, 3, 4 y 5 en video (leídos fotograma a fotograma: el cambio esperado está en cada uno). Informe del editor: `cells:` 0 distintas, 0 cambios, tipos
11 ms (Burst). Informe del S22 por adb (07:17, `app: NoiseLab 0.14.5`, el `TestCode`): `cells:` 42 ms, tipos 27 ms (Burst), 0 de 262.144 distintas, 0 cambios.

**Sin verificar:** el coste del campo de niebla del planeta (no se cronometró). La parte del planeta que es turbera (la humedad de cerca no es la del barrido de 9,8 km). El informe del
editor que pegó Claudio no traía la línea `app:`. La escala de temperatura a grados es nuestra. Las páginas del 18 y el 20-dic, sin revisar en el ancho del móvil.

**Batería del 20-dic** (todas con el código de abajo, cambiando *View x* / *View y*; es el primer contenido para el punto 3):
| # | Ventana | Escala | Mando | Qué sale |
| --- | --- | --- | --- | --- |
| 1 | `x=14.621;y=2.879` (38°N) | 4,9 km | *Aspect* 0 → 0,75 | matorral 70 % → matorral 35 %, bosque 36 % |
| 2 | `x=-11.512;y=-3.668` (36°S) | 1,2 km, signos | *Aspect* 0 → 1 | puyas (84 % de las cosas a 0,75) |
| 3 | `x=-12.496;y=-6.168` (64°S) | 4,9 km | *Waterlogging* 0 → 0,5 | bosque → turbera 87 % |
| 4 | `x=-1.871;y=0.949` (16°N, 3.700 m) | 4,9 y 1,2 km | *Waterlogging* 0 → 1 | franjas de pantano, 2 % y 4 % |
| 5 | `x=5.301;y=-3.160` (30°S) | 4,9 km | *Fog* 0 → 0,5 | pasto 100 % → bosque 38 % |

**En cola, después:**
- Formas chilenas que faltan: coirón, llareta, quila, tillandsia, nalca y los cojines del bofedal (hoy lleva juncos); ñadi, hualve y pomponal. Con D-HZ-38, se pueden hacer más visibles
  de lo que serían.
- La ladera soleada de matorral cae directo a suelo desnudo (escalones de 0,25 en la tabla de biomas); la niebla da bosque y no lomas bajas, por lo mismo.
- El campo de la estación seca (lluvia de invierno contra lluvia de verano); agua subterránea, viento, sal, suelo volcánico, nieve que dura.
- Las tres ideas del 20-dic de madrugada para leer el mapa: información de la casilla bajo el ratón; *Signs* por defecto según la escala; *Signs* a 20, 78 y 313 km.
- Elementos fantásticos o de ciencia ficción sobre los sistemas del motor (idea de Claudio, sin fecha).

**Los pasos** (detalle en el diseño §5c): 1 qué es cada celda ✔ · 2 el río por dentro ✔ · 3 arroyos menores ✔ · 4 cubierta y objetos ✔ · 4b Atacama ✔ · campos de Chile ✔ · 5 la vista
de celdas de 305 m y modo caminar · 6 patrones por bioma, a elegir.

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

**Código de prueba** (es el `TestCode` actual, con *Colour: Ground*, *Cover* 0,5, *Aspect* 0,75, *Waterlogging* 0,5 y *Fog* 0,5; *Map > View > Open 1.2 km* u *Open 4.9 km*):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=14.621;y=2.879;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;ch=1;sd=0.6;mo=0.5;me=0.6;gu=0.7;gd=0.5;cv=0.5;as=0.75;wl=0.5;fg=0.5;sh=1;ov=rivers:1;v=2:relief,waves`

**Otras ventanas útiles, con el mismo código:** las cinco de la batería de arriba · `x=-3.895;y=-0.223` (palmar) · `x=-4.887;y=-3.348` (desierto fresco) · `x=0.402;y=-3.324`
(interior seco) · `x=1.684;y=-3.480` (costa seca) · `x=1.176;y=-2.309` (oasis) · `x=5.141;y=0.156` (el río de siempre) · `x=-12.410;y=-6.590` (69°S, coníferas) ·
`x=6.124;y=5.809` (boca entre barras) · `x=-14.547;y=5.453` (ladera abrupta) · `x=-1.684;y=-1.848` (15°S, valles con pantano) · `x=-16.480;y=5.223` (64°N, turbera).

**Ritual de arranque:**
1. `git log --oneline -5` y `git status`.
2. Suite: por el puente si el anfitrión está abierto (no arranca si Unity está en *Play*); si no, por línea de comandos. 415/415.
3. Leer el material y las dos capturas con los dibujos de Claudio.
4. Investigación corta de cómo grabar (sub-agente con registro de acceso; mirar antes qué hay ya en el anfitrión y en `Packages/manifest.json`). En **un solo mensaje**, explicar en
   sencillo las opciones y pedir las tres decisiones.
5. Si se toca `CellJob` o lo que pinta el mapa: copiar la sonda con `robocopy /MT`, copiar los `.cs` del repo a `u/Packages/isl` y sacar las 70 huellas **antes** de tocar el código.
   La leyenda y la grabación no deberían cambiar ninguna imagen: comprobarlo igual al final.
6. Antes de cada prueba de Claudio, poner su código en `TestCode`, `TestName` y `TestColour` (`NoiseLab.TestMap.cs`) y pegarlo también en el mensaje.
7. Al pedir el informe de *Run all tests*, comprobar las líneas `app:`, `cells:` y `code:`, en el editor y en el S22 (por adb).
8. Al cerrar, una página nueva con la receta de one-pager, su fila en `_comun/capturas/wrappeds.md`, y actualizar «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr).
