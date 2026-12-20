# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-20 (madrugada), tras cerrar el paso 4b («que salga Atacama») con PASS de Claudio en el editor. **El S22 quedó sin probar.**

---

Proyecto Islands.PCG — PL-14: el detalle que se pisa. Toca **los campos que faltan para más paisajes chilenos**, pedido por Claudio (2026-12-20): investigar, diseñar e implementar
**orientación de la ladera, niebla y encharcamiento**. Es técnica nueva: empieza por la fase de investigación de `project_instructions.md` (qué existe, cifras reales, coste, dos o tres
maneras comparadas, nota en `research/`), con **Chile primero**.

El foco general está en `_comun/foco.md` (Carrera y ALWTTT): recordárselo en **una línea**.

**Material (leer primero):**
- `Documentation~/research/2026-12-18-chile-biomes-and-flora.md`: 16 zonas, «Fields the rule does not have and Chile asks for» y la franja de niebla (200–1.000 m en laderas que miran al
  mar; encima, desierto absoluto). Casi todos sus rangos de lluvia y temperatura son de memoria del modelo: provisionales. Fuente por abrir: el shapefile de Zenodo (doi 10.5281/zenodo.60800).
- `Documentation~/research/2026-12-18-cover-and-objects.md`, última sección (paso 4b: lo encontrado y lo medido). Explicado en https://claude.ai/artifact/CxwZKLJGP3jPpQsUDBMsoy
  (fuente: `research/2026-12-20_atacama/`).
- `Documentation~/research/2026-12-17-detail-at-walking-scale.md`: el paso 1 anotó «aspect and curvature, not done: no rule asks for them yet».
- `Documentation~/planning/active/Hydrology_Module_Design.md` §5c y §10 (D-HZ-12 a 34, todas cerradas).
- `Samples/0.1.0-preview/NoiseLab/`: `NoiseLab.CellsJob.cs` (`CellJob.Execute`: ya calcula `gx`, `gy`, la pendiente, `over`, `toWater`, `wet`; `WetFrom`, `WetFull`; pantano y barro),
  `NoiseLab.CoverJob.cs` (`CoverRule.Kind`), `NoiseLab.Cells.cs` (`PaintCells`: la humedad pasa por `Watered`, el riego del suelo por los ríos, antes de llegar a las celdas).

**Verificado (2026-12-19 y 20):** suite 415/415 (19-dic 14:39, por el puente). Con *Cover* a 0, las 70 imágenes de referencia idénticas (`research/2026-12-17-stream-prototype/hb_hashes.txt`).
Sonda, dos ventanas con *Cover* 0,5: C# = Burst en 262.144 celdas, 0 cambios al mover. Informe de Claudio en el editor (20-dic 04:35, `app: NoiseLab 0.14.4`, `x=1.192;y=-2.309`, *Cover*
0,47): 0 celdas distintas, 0 cambios, 17.385 cosas. PASS de Claudio en el editor con el video `NoiseLab-PaisajesChilenos.mp4` (palmar, desierto fresco, interior seco, costa seca, oasis).

**Sin verificar:** el S22 con el paso 4b (no cambia la versión: 0.14.4; hace falta *Build And Run*). El oasis `x=1.176;y=-2.309`, solo en cifras. La escala de temperatura a grados
(t 0,25 = 5 °C, t 0,75 = 23 °C) es nuestra. Sigue sin explicar: dos tablas de candidatos tardaron 31–32 ms el 18-dic. Las páginas del 18 y el 20-dic, sin revisar en el ancho del móvil.

**Qué pide cada campo (punto de partida, sin investigar aún):**
1. **Orientación de la ladera.** En Chile central, la ladera que mira al norte (al sol) es seca, con espinos, cactus y puya; la que mira al sur, bosque esclerófilo. `gx` y `gy` ya están
   en `CellJob`. Falta decidir: hacia dónde está el sol según la latitud y el hemisferio, a qué escala se mide la pendiente (regla aprendida: a escala fija en metros) y cuánto mueve la
   humedad o la temperatura. Cambia imágenes de *Ground* aprobadas en toda ladera: huellas antes y después.
2. **Niebla (camanchaca).** Una franja de altitud en laderas que miran al mar, con corriente fría y viento del mar. Hay que ver qué da ya el clima del planeta (temperatura del mar,
   surgencia, viento) y a qué escala existe. Es lo que falta para el desierto costero con tillandsias y lomas.
3. **Encharcamiento.** Suelo que no drena: turberas magallánicas, bofedales, ñadis, mallines. Hoy hay pantano (`Marsh`: bajo, llano, húmedo y junto al agua) y barro. Falta el agua que se
   queda por lluvia alta, frío y poca pendiente, lejos de un río, y el bofedal, que vive de agua del suelo en clima seco.

**Otros campos que ayudarían (propuestos por el agente el 20-dic, por decidir con Claudio):** la estación seca (lluvia de invierno contra lluvia de verano: separa el matorral
mediterráneo del altiplano), el agua subterránea (tamarugal, oasis, bofedal), el viento (estepa patagónica, árboles bandera, límite del bosque), la sal (salares), el suelo volcánico
reciente (araucaria, escoriales) y la nieve que dura.

**Decisiones que pedir:** con cuál de los tres campos se empieza (recomendado: orientación, el más barato y el que más cambia Chile central); si entran ya las formas que faltan (coirón,
llareta, quila, puya, tillandsia, nalca) o después de los campos; y qué otros campos de la lista entran.

**En cola, ideas de Claudio del 20-dic («leer el mapa»), sin hacer:**
- Un toggle para mostrar la información de la casilla bajo el ratón (en el móvil, la casilla tocada): tipo, cosa, temperatura, humedad, bioma; qué datos, configurable. Hoy la imagen
  guarda tipo y cosa por píxel; temperatura, humedad y bioma se calculan y no se guardan. Captura con su dibujo: `Capturas\2026-12-20\`.
- *Signs* por defecto: *small* a 4,9 km y *large* a 1,2 km (hoy, un solo ajuste para todas las escalas).
- *Signs* también a 20, 78 y 313 km, pensando en renderizadores por tiles con un tileset por distancia. Allí no hay celdas con tipo: decidir antes qué es un cuadro (bioma dominante, río,
  lago, mar).

**Los seis pasos** (detalle en el diseño §5c): 1 qué es cada celda ✔ · 2 el río por dentro ✔ · 3 arroyos menores ✔ · 4 cubierta y objetos ✔ · 4b Atacama ✔ (S22 pendiente) · 5 la vista
de celdas de 305 m y modo caminar · 6 patrones por bioma, a elegir. Los campos nuevos alimentan el paso 6.

**Versión de la app:** `0.<PL>.<paso>` en `ProjectSettings/ProjectSettings.asset` del anfitrión (sin git). Hoy 0.14.4, código de Android 4.
Los informes del S22 están en `/storage/emulated/0/Android/data/com.ClaudioBustamante.NoiseLab/files/`.

**Pendiente menor (medido, sin arreglar):** un cactus mide menos que un píxel a 1,2 km (punto tenue en color). Bosque con 240 cosas por hectárea (380 buscadas). A 4,9 km los árboles
grandes casi no se notan (aceptado). Un arroyo que acaba en mar o lago puede quedarse corto. Los ríos bajo el umbral de los tramos y el agua ancha de las bocas siguen con pincel. Las
barras miden 1–2 píxeles a 4,9 km. `cellDepths` existe y nada lo lee. El signo del árbol parece una flecha. El título de la imagen, cortado en el móvil. Curvas en serrucho a 4,9 km. Las
75 capturas rescatadas del 12 al 17-dic, sin describir (`Islands Audiovisual\Capturas\INDICE.md`).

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
- La sonda de esta sesión quedó en `AppData/Local/Temp/claude/s/021012690488/scratchpad` (`u`, `pc`, `mk.py`, `mkw.py`, `find.py`, `run.sh`), al día con el repo.

**Código de prueba** (es el `TestCode` actual, con *Colour: Ground* y *Cover* 0,5: la app abre en el palmar; *Map > View > Open 1.2 km* u *Open 4.9 km*):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=-3.895;y=-0.223;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;ch=1;sd=0.6;mo=0.5;me=0.6;gu=0.7;gd=0.5;cv=0.5;sh=1;ov=rivers:1;v=2:relief,waves`

**Otras ventanas útiles, con el mismo código** (*View x* / *View y*): `x=-4.887;y=-3.348` (desierto fresco: cactus, arbustos y rocas) · `x=0.402;y=-3.324` (interior seco: pradera con
cactus) · `x=1.684;y=-3.480` (costa seca) · `x=1.176;y=-2.309` (oasis junto a un río grande) · `x=5.141;y=0.156` (la del río de siempre, ahora con palmas) · `x=-12.410;y=-6.590` (69°S,
coníferas) · `x=5.078;y=0.172` (río de 13.700 m³/s, cauces viejos) · `x=6.124;y=5.809` (boca entre barras) · `x=-2.484;y=-2.359` (montaña fría y seca) · `x=-14.547;y=5.453` (ladera
abrupta: grava y roca) · `x=-12.925;y=-4.706` (barras de arena y lagunas).

**Ritual de arranque:**
1. `git log --oneline -5` y `git status`.
2. Suite: por el puente si el anfitrión está abierto (no arranca si Unity está en *Play*); si no, por línea de comandos. 415/415.
3. Leer el material. Preguntar a Claudio si probó el S22; si hay informe, sacarlo por adb y comprobar `app:`, `cells:` y `code:`.
4. Sonda: copiarla con `robocopy /MT` si la sesión es otra, copiar los `.cs` del repo a `u/Packages/isl` y sacar las 70 huellas con *Cover* a 0 **antes** de tocar el código.
5. Investigación de los tres campos (sub-agentes con registro de acceso), con buscador de ventanas para cada caso chileno: una ladera norte y una sur a la misma latitud, una costa seca
   con mar frío, un llano frío y lluvioso. En **un solo mensaje**, explicar en sencillo y pedir las decisiones.
6. Antes de cada prueba de Claudio, poner su código en `TestCode`, `TestName` y `TestColour` (`NoiseLab.TestMap.cs`) y pegarlo también en el mensaje.
7. Al pedir el informe de *Run all tests*, comprobar las líneas `app:`, `cells:` y `code:`, en el editor y en el S22 (por adb).
8. Al cerrar, una página nueva con la receta de one-pager, su fila en `_comun/capturas/wrappeds.md`, y actualizar «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr).
