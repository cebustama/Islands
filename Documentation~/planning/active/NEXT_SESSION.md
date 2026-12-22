# Próxima sesión (arranque)

Este archivo guarda siempre el arranque de la **próxima** sesión de Islands. Cuando Claudio dice
«continuemos», el agente lo lee y sigue su ritual. Al cerrar cada sesión se **sustituye** por el
arranque nuevo (no se acumula: el historial está en `changelog-ssot.md` y en `planning/archive/`).

Escrito: 2026-12-22, noche, con la **0.14.16 probada por Claudio en el S22** y la sesión siguiente ya decidida por él.

---

Proyecto Islands.PCG — PL-14, en NoiseLab: **telemetría de partidas y un modo Aventura mínimo**.

**Decidido por Claudio (22-dic); no volver a preguntar qué hilo sigue.** En sus palabras: «URGENTE: Deberíamos implementar una forma de obtener telemetría detallada de todas las acciones y eventos de una partida para poder analizarla correctamente»; «(1) tener herramientas de telemetría robustas para las pruebas y (2) implementar un modo Aventura básico con comienzo (spawn en un lugar del mundo) y fin (morir). Por ejemplo, quedarse sin energía nadando causaría que el personaje se ahogue y game over. Podríamos partir con eso (en base a las mecánicas ya existentes) y de a poco vamos iterando».

**Orden:** telemetría → los tres arreglos de abajo, comprobados con ella → Aventura mínima → build. Si no cabe todo, se recorta la Aventura, no la telemetría.

### Lo que falló en el S22, con su causa
Leída en el código y calculada aparte con las mismas fórmulas; **no reproducida todavía en la app**.
1. **Quedarse pegado en el agua fría sin recuperar energía** (paso 2). Flotar cuesta 2,5 MET y tiritar 1,0: 3,5, más que los 3,3 que el cuerpo sostiene (`BodyRule.Float`, `Shiver`, `Sustained`). En agua de 11 y 14 °C la barra no vuelve **nunca**; a 18 °C se mueve otra vez a los 78 s reales; a 24 °C, a los 4 s. `BodyCheck` no lo vio porque solo mide la recuperación en tierra a 22 °C.
   - **El objetivo marcado:** al volver a un cuarto, el paseo sigue solo y vuelve a agotarse; y agotado no hay forma de cancelarlo (`BodyStep` corta antes que `WalkStep`). Que además impida recuperar no se ve en el código: comprobarlo con la telemetría.
   - Propuesta: agotarse borra el objetivo, y un toque sobre uno mismo lo cancela siempre.
2. **Desmayarse junto al fuego** (paso 4). *Rest* pasa 20 minutos del mundo por segundo real y no para por calor (*Sleep* sí para, pero solo por frío). Sintiendo 40 °C: 38 °C por dentro a los 6 s reales, 40 °C a los 18 s, inconsciente a los 30 s. Sintiendo 60 °C, a los 3 s. Al pasar de 38 °C la barra ya se encoge: es la energía que perdía.
   - El fuego da 60 °C a 1 m y cae con el cuadrado: +42 en la celda de al lado (1,19 m) y +11 a dos celdas, **sobre** el aire y el sol de mediodía. Claudio: «a 2 cuadros hay 40 grados. Creo que es demasiado».
   - Propuesta: *Rest* se para al empezar a ganar calor o a perderlo, y dice por qué; fuego más suave, con mando. Buscar antes números reales de una fogata.
3. **Inconsciente no tiene salida:** `BodyRule.Out` para todo y solo se arregla con *Body* apagado y encendido. En Aventura es la muerte; fuera de ella, que haya un botón o que despierte.

**PASS de Claudio (0.14.16, S22):** el cansancio al nadar, la recuperación, *Time* y *Sleep*, el otoño («hermoso») y la noche («hermoso»). *Run all tests* de las 17:40, con «(Burst)»: copia en `<anfitrión>/NoiseLabPerf/s22-noiselab-tests-20261222-174046.txt`.

### 1. Telemetría (propuesta, sin construir)
- **Antes de diseñar, mirar lo que ya funciona en casa:** `D:/Projects/ALWTTT25/Assets/Scripts/DevMode/DevRunTelemetryLogger.cs` y `Docs/telemetria/` (319 gigs en `partidas.jsonl`), y `D:/Projects/Bird Boxing/Assets/Scripts/FightTelemetry.cs`. Tomar la idea, no copiar código sin pedirlo.
- **Un archivo por partida**, una línea JSON por evento, escrita al momento (si la app se cierra, no se pierde). En el editor, `NoiseLab-outputs/partidas/`; en el S22, en la carpeta de la app, y se saca por adb. Sin subir nada a internet.
- **Cabecera:** versión, aparato, código NL1 entero, mandos (*Time*, *Hour*, *Date*, *Tides*, *Current*…), lugar de salida.
- **Eventos:** toque y destino, camino planeado, paso, bloqueo y por qué, arrastre de la corriente, agotarse y recuperarse, empezar y acabar *Rest* o *Sleep* y por qué, fuego puesto o apagado, cambio de mando, cambio de estado del cuerpo, muerte y su causa.
- **En cada línea:** segundos reales y del mundo, celda, tipo de suelo, hondura, y el cuerpo entero. **El calor, por partes** (aire, sol, fuego, viento, agua, mojado, esfuerzo): sin eso no se sabe de dónde salen los 40 °C.
- **Botón «Marcar»:** Claudio lo pulsa cuando ve algo raro y queda señalado el momento.
- **Un guion que lo lea** y saque un resumen: duración, recorrido, gráfica de energía y temperatura, causa de la muerte, minutos sin poder moverse.
- **Sitio natural:** `SpendTime`, por donde pasa todo el tiempo del caminante (`NoiseLab.Body.cs`), más `WalkTap`, `WalkOneStep`, `BodyStep` y los botones.
- **Comprobar:** apagada no cambia ningún bit; dos pasadas de la misma batería dan los mismos eventos; coste por paso medido en el S22.

### 2. Aventura mínima (propuesta, sin construir)
- **Comienzo:** botón *Adventure*; el personaje aparece en tierra, en un lugar que sale de la semilla y del número de partida, con cuerpo nuevo, hora y fecha. *Time* encendido.
- **Fin:** ahogarse (energía a 0 nadando), frío (< 28 °C) o calor (> 42 °C). Pantalla con la causa, qué la habría evitado (idea de la nota de combate), tiempo vivido, metros andados y «otra vez».
- **Fuera de esta vuelta:** hambre, sed, refugio, antorcha, combate. Vienen después, uno a uno.

**Decisiones de Claudio, a preguntar juntas al empezar** (con recomendación):
- Dónde se aparece: **cualquier tierra habitable** (recomendado), siempre una costa, o de verdad cualquier sitio.
- Ahogarse: **unos segundos de aviso en 0 antes de morir** (recomendado) o al instante.
- Velocidad del mundo en Aventura: probar **×10** (recomendado; es la que usó) o ×1.

### Lo que sigue después, ya aceptado
- **Justo después de esta sesión, los sentidos** (orden de Claudio, 22-dic): `ARRANQUE_sentidos.md`, investigación y diseño, sin código. Al cerrar, el arranque nuevo de este archivo es ese.
- **Supervivencia** (`sed` y `refugio`, ACEPTAR; inspiración a investigar, *Fallout 4* Survival): sed, hambre, refugio; mandos para la energía total y la velocidad de gasto; antorcha con tecla (radio de luz permanente por ahora; más adelante se agota y se fabrica); hojas en el suelo en otoño. El clima extremo se queda: «refleja el mundo real y es expresivo».
- **Combate:** investigación hecha en otra sesión del 22-dic (`research/2026-12-22-roguelike-combat.md`); primera prueba propuesta, «El puma». **Aceptada por Claudio** el 22-dic en su wrapped (https://claude.ai/artifact/CKBuGoA3qBVmcMgJ7bsPxu), con la D17 corregida y que esquivar canse. Va detrás de los sentidos y de supervivencia. La telemetría y la muerte de Aventura le sirven tal cual.
- **H1 de `mundo-islas`** espera al prototipo (D18).

El foco general está en `_comun/foco.md` (Carrera y ALWTTT): recordárselo en **una línea**.

**Criterio de Claudio (D-HZ-38, 2026-12-20):** el sistema debe ser expresivo, interesante y sorprendente; no hace falta simular la Tierra 1:1. Condiciones: control (cada mando con
0 = apagado), observabilidad y pruebas con números. Más adelante quiere elementos fantásticos o de ciencia ficción sobre los mismos sistemas.

**Material (leer primero):**
- `Samples/0.1.0-preview/NoiseLab/NoiseLab.Body.cs` (entero), `NoiseLab.Heat.cs` (`HeatRule`, `FeltAt`) y `NoiseLab.Record.cs` (dónde escribe la app). Nota: `research/2026-12-22-body-clock-and-seasons.md`.
- `Samples/0.1.0-preview/NoiseLab/NoiseLab.Door.cs`: la puerta (`IGroundSource`, `GroundCellTile`, `GroundCell` con `Overhead`, `DoorCheck`). Diseño: `Hydrology_Module_Design.md` §5c, paso 5, «La puerta».
- `Samples/0.1.0-preview/NoiseLab/NoiseLab.Walk.cs` (modo caminar, renglones al pie, la vista bajo la copa) y `NoiseLab.StepRule.cs`.
- `Documentation~/research/2026-12-21-walking-cost-water-and-current.md` y `research/2026-12-20-cell-view-and-walking.md`.
- `Documentation~/planning/active/NoiseLab_Migration_Matrix.md` (MD-1 a MD-5), si se elige hablar de la migración.

**Las herramientas, en dos líneas (para usarlas desde ya en cada prueba):**
- **Grabar:** botón redondo junto a cada play. Deja `NoiseLab-outputs/<fecha>/<versión>_<mando>_<hora>/` con las fotos, `list.txt` e `info.txt`, y en el editor el `.mp4`.
- **Después de cada hito importante** (Claudio, 22-dic): batería automática + wrapped con preguntas, con la receta `D:/Projects/_comun/wrapped/RECETA_bateria-y-wrapped.md` (plantilla y guion de medios al lado).
- **Batería:** *Run battery* lee el JSON del portapapeles o `NoiseLab-outputs/battery.json`. **El agente escribe el JSON de cada tanda y lo deja en ese archivo** (en el S22, con `adb push` a `…/files/NoiseLab-outputs/battery.json`); en el editor la lanza el agente con `ClaudeTests/battery.trigger` (línea `version=…` opcional; resultado en `battery.txt`); en el S22 pulsa Claudio; el agente lee `battery.txt` y los fotogramas.
- **Informes de *Run all tests*:** en el editor, `<anfitrión>/NoiseLabPerf/noiselab-tests-<fecha>.txt`; en el S22, `…/files/noiselab-tests-*.txt` (con adb).
- **Build:** el agente la hace con `ClaudeTests/build.trigger` (`version=0.14.17`, `code=17`), con Unity abierto y fuera de *Play*; las del 21-dic tardaron de 2 a 20 minutos. Después, `adb install -r Builds/NoiseLab-claude.apk` y comprobar `versionName` y «(Burst)» en el informe.
- **adb por wifi:** Claudio enciende *Depuración inalámbrica* y da la `IP:puerto` (cambia cada vez; el 21-dic, `192.168.0.20:46379`); `adb connect`. Se desconecta solo si el móvil se bloquea mucho rato.

**0. Lo que quedó (pequeño):**
- **Del 22-dic, tarde:** Claudio dio «me gusta» a agua, fuego, hora, mareas y brisa (0.14.15); sus cambios de color y la línea negra del agua, hechos en la 0.14.16.
- **Del 22-dic:** *Lines* y la temperatura, PASS de Claudio (0.14.11). En la 0.14.12, sin mirar por él: la app abre en *Map > View*, 305 m abre caminando y con signos, el pie es más pequeño y dice «m s. n. m.». **0.14.13:** *Heat*, *Fire* y *Lava* al caminar (`research/2026-12-22-heat-map.md`); **0.14.14:** *Hour*. Con *Levels* y *Text* es como abre; la elección para el juego se toma en `mundo-islas`.
- **Hecho al cerrar:** la 0.14.9 en el S22, *Run all tests* de las 17:44 con «(Burst)» y `door:` 0 de 4.096; la hojarasca y el borde, en un pantallazo por adb. Página del paso: «La puerta y la copa», https://claude.ai/artifact/Mzk1AW9dK9tZUk5GSxzuX2 (fuente: `research/2026-12-21_la_puerta/`).
- **Rediseño del panel en el móvil** (pedido el 21-dic): con la fila propia de *Walk* ya cabe; queda ordenar el resto. Pantallazo de partida: `Islands Audiovisual/Capturas/2026-12-21/h0b_s22_fila-walk-y-renglones.png`.
- **Casos que `DoorCheck` no cubre:** una ventana sobre varias baldosas por la puerta; pedir una baldosa con una imagen abierta.

**1. Otros hilos en cola (no son para esta sesión):**
- **Cuevas de verdad, con pisos:** los aleros están hechos (`NoiseLab.Roof.cs`); cuevas, edificios y puentes piden dos suelos en una celda, otra estructura de datos sin diseñar. Nota: `research/2026-12-21-caves-overhangs-and-roofs.md`.
- **Rematar el 5d** (pequeño): corriente en lagos, mar y bocas anchas (hoy agua quieta); que la velocidad lea la pendiente del río; un camino más allá de la ventana de 76 m. Comprobar la velocidad con aforos de la DGA.
- **Rematar el paso 5** (cosmético): la línea negra de sombra en la orilla sur a 305 m; arroyos de 0,01 m³/s con curva; baldosas vecinas por adelantado para quitar el tirón de 45–130 ms (lo nota también la puerta); ventanas con orilla de lago, boca ancha y cauce viejo dentro de una zona.
- **La causa de x64 contra ARM** (unas 40 celdas de 4.096 en un paseo): primer paso sensato antes de la migración. No tocar `Runtime/` sin hablarlo.
- **Sesión de diseño de la migración** (sin código; va al final, H6 de `mundo-islas`): por dónde se corta NoiseLab detrás de la puerta.
- **Paso 6, patrones por bioma**, o **más paisaje chileno:** el campo de la estación seca (ñadi, matorral esclerófilo); pomponal; helecho arborescente (queda el tipo de cosa 15); quila contra colihue; derrumbes para la nalca.
- **Rematar la lectura** (pequeño): medir *reads* y el trazado extra de ríos; que una batería pueda pedir una lectura; la leyenda de lejos solo con los signos que salen; el «Leak Detected» y la línea celeste de la captura de 78 km.
- Además en cola: la ladera soleada de matorral cae directo a suelo desnudo y la niebla da bosque y no lomas bajas; agua subterránea, viento, sal, suelo volcánico, nieve que dura; un cuarto nivel de cosas pequeñas a 2,4 m; elementos fantásticos.
- Mejoras de las herramientas, solo si las pide: lámina con el primer y el último fotograma; borrar salidas viejas; grabar la vista de paneles con su leyenda.

**Verificado de H0b y la copa (2026-12-21):** suite 415/415 (16:44, 16:59, 17:14 y 17:31, por el puente). **Editor**, *Run all tests* de 16:50: `door:` 0 de 4.096 celdas distintas (tipos, cosas, profundidades, alturas, corrientes), la vista en su sitio, 44 ms. **S22**, 0.14.7 (17:08) y 0.14.8 (17:20), con «(Burst)»: `door:` 0 distintas en 4.096 y en 1.024 celdas; `step:` las mismas que el PC. **Claudio:** los dos renglones «funciona excelente»; botones y renglones caben en el móvil; el claro «se entiende como estoy debajo»; pidió el radio siempre activo y «under a …» en el renglón (hecho, 0.14.8); vio poco contraste en el bosque (captura `h0b_s22_bajo-la-copa-poco-contraste.png`) y eligió hojarasca + borde: en el editor, «Excelente! Mucho mejor». **S22, 0.14.9** (17:44): «(Burst)», `door:` 0 de 4.096; hojarasca y borde vistos en pantallazo.

**Verificado del 5d (2026-12-21):** sonda, 34 huellas de las imágenes iguales antes y después; suite 415/415 (11:19 por línea de comandos; 13:22 por el puente, con el último cambio). El mismo paseo cruzando un río de casi 1 m a 1,18 m/s: 65 pasos y 2 min 39 s sin corriente, 95 y 3 min 24 s con x1 (42 celdas arrastrado), 131 y 4 min 47 s con x2. **Claudio, editor:** batería `step-5d` 8 de 8 (13:06), los mismos números; a mano: «es justo lo que quería», *Current* funciona. **S22 (0.14.6):** sin fallos y batería 8 de 8; Claudio dio PASS a los troncos y a «on foot». **Sin verificar del 5d:** un paseo con *Tap: reads* encendido; arroyos; el coste de los dos arreglos de corriente en una baldosa nueva.

**Verificado del paso 5 (2026-12-20 noche y 2026-12-21 mañana):** suite 415/415 (23:20, por el puente, con el código final). Sonda: en 7 ventanas, C# contra Burst 0 de 65.536 y zona movida por celdas 0 cambios; 35 huellas de las imágenes de antes iguales; ventana de caminar contra la zona hecha como imagen, 0 de 4.096 en 5 ventanas. **Claudio, editor:** batería `step-5` 10 de 10 (23:33). **S22** (build de las 08:49 del 21): *Run all tests* de las 08:50 sin fallos (`app: NoiseLab 0.14.5`, `walk:` 0 distintas, un paso 1,0 ms) y batería `step-5` 10 de 10 (09:16), leídas por adb. **Veredicto de Claudio sobre la lectura por toques en el S22 (del paso anterior): «PASS, funciona bien, nada raro».**

**Sin verificar:** el veredicto de Claudio sobre cómo se ven la zona y el paseo, y el uso a mano (flechas, toques, *Tap: reads* caminando): corrió las baterías y no dijo más. Agua pintada con pincel dentro de una zona. Que «las cosas cubren menos celdas que píxeles» (coirón 13,4 % de los píxeles de 1,2 km contra 3,4 % de las celdas) es lectura del agente. De antes: el coste de *reads* y del trazado extra de ríos; el «Leak Detected: Persistent allocates 295»; la línea celeste de la captura de 78 km; la causa de la diferencia entre x64 y ARM; el coste del campo de niebla; la parte del planeta que es turbera; la escala de temperatura a grados es nuestra; las páginas del 18 y el 20-dic, sin revisar en el ancho del móvil; la leyenda de 28 signos dentro del panel del móvil.

**Batería del 5d** (`research/2026-12-21-walking-cost-water-and-current/battery-step-5d.json`; es la que hay en `NoiseLab-outputs/battery.json` del anfitrión, **no en el S22**): ocho pruebas. 1, foto de la zona del río que arrastra (`x=-8.176;y=-5.38;xf=-736,1033`); 2–4, el cruce `48,48` con *Current* off, x1 y x2 (esta con signos); 5–6, el vado del río somero `x=5.141;y=0.156` con x1 y off; 7, nalca con signos; 8, coirón con signos grandes. Un test puede llevar `"current": "off" | "x1" | "x2"`.

**Batería del paso 5** (`research/2026-12-20-cell-view-and-walking/battery-step-5.json`; es la que hay en `NoiseLab-outputs/battery.json` del anfitrión y del S22): diez pruebas. 1–6, fotos: el río `x=5.141;y=0.156` a 1,2 km y a 305 m (con y sin signos), la nalca, el coirón y la llanura `x=5.078;y=0.172` a 305 m. 7–10, paseos (`"walk": "este,norte"` en celdas): río 10,45 con signos pequeños; río 130,0 en colores (cruza el borde de una baldosa en el paso 87–88); nalca −45,20; coirón 30,0 con signos grandes. Salidas: editor `NoiseLab-outputs/2026-12-20/step-5_233306/`, S22 `…/2026-12-21/step-5_091603/`.

**Baterías del 20-dic.** La de leer el mapa, `far-signs` (`research/2026-12-20-reading-the-map/battery-far-signs.json`; ya no está en `battery.json`): el río `x=5.141;y=0.156` a 313 km (signos grandes), 78 y 20 km (pequeños), `x=-1.871;y=0.949` a 313 km y la nalca a 1,2 km con signos grandes. La de las formas (`research/2026-12-20-chilean-forms/battery-chile-forms.json`; la de los campos, en `research/2026-12-20-recording-and-batteries/battery-chile-fields.json`):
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
herramientas de prueba ✔ · formas de Chile ✔ · leer el mapa ✔ · 5 la zona de 305 m y caminar ✔ (5a–5c) · 5d el suelo cuenta al caminar ✔ · 6 patrones por bioma, a elegir.

**Versión de la app:** `0.<PL>.<paso>` en `ProjectSettings/ProjectSettings.asset` del anfitrión (sin git). Hoy 0.14.16, código de Android 16 (lo sube el puente de build).
Los informes del S22 están en `/storage/emulated/0/Android/data/com.ClaudioBustamante.NoiseLab/files/`.

**Pendiente menor (medido, sin arreglar):** un cactus mide menos que un píxel a 1,2 km. Bosque con 240 cosas por hectárea (380 buscadas). Un arroyo que acaba en mar o lago puede
quedarse corto. `cellDepths` existe y nada lo lee. El signo del árbol parece una flecha. El título de la imagen, cortado en el móvil. Los bordes de la franja de niebla se ven rectos.
Las 75 capturas rescatadas del 12 al 17-dic, sin describir (`Islands Audiovisual\Capturas\INDICE.md`).

**Fuera de alcance:** `Runtime/` (la tabla de biomas no se toca), píxeles de 0,6 m (no caben en `float`), aldeas y población, jugabilidad más allá de mover al caminante (es de `mundo-islas`).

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

- **El paso 5 (20/21-dic):** un `float` guarda todos los múltiplos de 2 unidades hasta x = 16: por eso la zona son celdas de 2 unidades y no píxeles de 1. Una zona centrada cae sobre cuatro baldosas: las baldosas solo compensan caminando.
- **Antes de pedir la batería en el S22, pasarla por adb y decirlo:** el 21-dic Claudio corrió la vieja (`far-signs`) porque la nueva aún no estaba en el móvil. Mirar el nombre en la primera línea de `battery.txt`.
- **Comparar las fotos del S22 con las del editor** con `cmp.py` / `cmp3.py` del scratchpad de la sesión (quitan la franja del título, que lleva otra hora): un paseo en colores salió igual al bit; el de la nalca, unas 40 celdas distintas por foto en el borde grava/bosque (x64 contra ARM).
- **El 5d (21-dic):** al editar los `.cs` con un guion de Python, abrir siempre con `encoding='utf-8'`: sin eso, lo que se escribe con ×, ° o é queda en otra codificación (pasó en cinco líneas; se arregló). Trabajo nuevo de la sonda, `step5d` (`nombre|step5d|este,norte,corriente[,signos,check,seek]|código`; `seek` pone al caminante junto al agua más rápida de la vista de 1,2 km): código en `research/2026-12-21-walking-cost-water-and-current/probe-step5d-job.cs.txt`. Un río que arrastra se encuentra con `find.py "(river>0.002)&(river<0.006)&(h>0.02)"` y `seek`; el río de siempre es somero y nunca se nada. Lo que bloquea tiene que verse y leerse: Claudio lo pidió en cuanto lo probó.
- La sonda sigue en `AppData/Local/Temp/claude/s/832378187973/scratchpad` con los trabajos nuevos `walk` y `walkwin` (código en `research/2026-12-20-cell-view-and-walking/probe-walk-job.cs.txt`); a su copia del paquete le falta `DrawWalker`: copiar los `.cs` del repo.

**Código de prueba** (es el `TestCode` actual: un valle seco a 16°S; *Map > View > Open 305 m*, *Walk: on*, se empieza bajo un alero):
`NL1;t=simplex/simplex;s=88775;f=8;o=1;l=2;g=0.5;w=%71;x=6.388;y=-1.911;pal=mapa;b=50,30,20/4,30,30,16,12,8;q=w;h=s;n1=simplex/perlin,0.15,4,2,0.5;n2=simplex/perlin,3,3,2,0.5;n3=simplex/perlin,8,4,2,0.5;c=-1:-1,0:-1,0.1:-0.3,0.2:0.25,0.5:0.4,1:0.7/-1:1,-0.2:0.6,0.3:0.15,1:0.05/-1:-0.3,-0.3:-0.05,0.2:0.1,0.6:0.45,1:0.6;k=z;n4=simplex/perlin,2,4,2,0.5;n5=simplex/perlin,3,4,2,0.5;cl=0.8,0.5,0.5,0.1,0.05,0.7,0.17,0.3,0.5,10,1.5,0.5,0.5;wd=300,0.6,0.6,0.01,0.05;wf=0.5,200;pl=1;oc=0.25,1.56,0.5;rv=500,0.5,0.03,1,1;er=0.98,0.7,0.7,0.5,0,0.5;sr=0.03;dl=0.8;wv=1;ch=1;sd=0.6;mo=0.5;me=0.6;gu=0.7;gd=0.5;cv=0.5;as=0.75;wl=0.5;fg=0.5;ro=0.5;xf=-932,751;sh=1;ov=rivers:1;v=2:relief,waves`

**Otras ventanas útiles, con el mismo código (sin el `xf`):** las de la batería de arriba · `x=-1.871;y=0.949` (coirón y bofedal) · `x=14.621;y=2.879` (38°N, ladera y puya) · `x=-11.512;y=-3.668` (36°S, puyas) · `x=-15.566;y=-6.730` y `x=-3.285;y=-6.512` (70°S, bosque lluvioso con turbera) · `x=-3.895;y=-0.223` (palmar) · `x=-4.887;y=-3.348` (desierto fresco) · `x=0.402;y=-3.324`
(interior seco) · `x=1.684;y=-3.480` (costa seca) · `x=1.176;y=-2.309` (oasis) · `x=5.141;y=0.156` (el río de siempre) · `x=-12.410;y=-6.590` (69°S, coníferas) ·
`x=6.124;y=5.809` (boca entre barras) · `x=-14.547;y=5.453` (ladera abrupta) · `x=-1.684;y=-1.848` (15°S, valles con pantano) · `x=-16.480;y=5.223` (64°N, turbera).

**Ritual de arranque:**
1. `git log --oneline -5` y `git status`.
2. Suite: por el puente si el anfitrión está abierto (no arranca si Unity está en *Play*); si no, por línea de comandos. 415/415.
3. (Después de la pregunta) Leer el material del hilo elegido.
4. **Preguntar qué hilo sigue** (ver «Lo primero», arriba), y después leer solo el material de ese hilo. Lo del punto 0, en una línea, junto a la pregunta.
5. Si lo elegido es técnica nueva, fase de investigación primero (`project_instructions.md`), con Chile primero y registro de acceso.
6. Si se toca `CellJob` o lo que pinta el mapa: copiar la sonda con `robocopy /MT`, copiar los `.cs` del repo a `u/Packages/isl` y sacar las 70 huellas **antes** de tocar el código (son con *Cover* a 0: si se toca la cubierta, sacar además el «antes» con *Cover* 0,5 de las ventanas de la batería).
7. Cada prueba de Claudio, como batería: el JSON en `NoiseLab-outputs/battery.json` (y en el S22 por adb), con su código también pegado en el mensaje; `TestCode`, `TestName` y
   `TestColour` al día en `NoiseLab.TestMap.cs`.
8. Al pedir el informe de *Run all tests*, comprobar las líneas `app:`, `cells:` y `code:`, en el editor y en el S22 (por adb), y la hora de instalación de la build
   (`adb shell dumpsys package com.ClaudioBustamante.NoiseLab | grep lastUpdateTime`).
9. Al cerrar, una página nueva con la receta de one-pager, su fila en `_comun/capturas/wrappeds.md`, y actualizar «Relieve de NoiseLab» (https://claude.ai/artifact/M34Fs8P39hH5onmfJxp6wr).
