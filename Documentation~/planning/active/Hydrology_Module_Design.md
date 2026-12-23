# Diseño: módulo de hidrología (ríos, erosión, meandros, deltas)

Documento de diseño, **propuesta**: no es autoridad hasta que cada paso tenga su arranque y Claudio lo cierre. Manda el código; el estado del paquete está en `CURRENT_STATE.md` y en `Phase_L_Design.md`.

- **Origen:** la captura de los mapas de Harold Fisk (1944) y el lab web «El río que se mueve», publicado el 2026-11-17 (https://claudiobustamante.com/labs/islands/meanders/). Claudio, al cerrarlo: «más que cerrar la tangente, me gustaría incluirla en la planificación para el diseño de NoiseLab e Islands, en el componente de hidrología del motor».
- **Orden aceptado por Claudio (2026-11-17):** H1 ríos → H2 erosión con edad → H3 meandros → H4 deltas. Va **después de NoiseLab v6** (actualizado el 2026-11-22: después de la v7, planeta y placas, y de PL-16 puntos 1 y 4; H1 usa la rejilla del planeta) (2b y 2c del módulo de fluidos), y el foco general sigue en ALWTTT.
- **Entrada en el roadmap:** PL-14 (`PCG_Roadmap.md`).
- **Investigación:** [`../../research/2026-11-17-meanders-deltas-hydrology.md`](../../research/2026-11-17-meanders-deltas-hydrology.md) (fuentes y técnicas) y `../../research/fisk-1944/` (texto del informe).

## 1. Qué hay hoy (comprobado el 2026-11-17)

| Dónde | Qué | Estado |
| --- | --- | --- |
| Paquete, Phase L (`Runtime/PCG/Layout/Maps/Stages/Stage_Hydrology2D.cs`, `Operators/HeightFieldHydrologyOps2D.cs`) | Priority-Flood+ε desde la costa (Barnes 2014, `SortedSet` como montículo), D8 con orden fijo de vecinos (0=N, horario), acumulación de flujo de alto a bajo (`MapFieldId.FlowAccumulation`, cuenta de celdas), ríos por umbral (`totalLandCells × riverThresholdFraction` → `MapLayerId.Rivers`), lagos = agua que no es mar profundo ni anillo costero (`MapLayerId.Lakes`, filtro por área opcional). Sin RNG. Contratos L-1..L-4. | Hecho, con goldens. Detrás de `enableHydrologyStage`. |
| Paquete, Phase M | `riverMoistureBonus` y `riverFlowNorm`: los ríos suben la humedad del bioma. Bit a bit igual con L apagada. | Hecho. |
| Paquete, tilemap | Ríos y lagos en la capa base; los lagos bloquean el paso, los ríos no (L-fix.a). | Hecho. |
| Paquete, Q2 (roadmap) | Rasgos compuestos: cascada (`Rivers ∧ HillsL2`), marmitas, vado, puente, humedal (`Vegetation ∧ adyacente(Rivers ∨ Lakes)`), desembocadura. | Idea. |
| NoiseLab (`Samples/0.1.0-preview/NoiseLab/NoiseLab.cs`) | Altura C + E·PV con splines; clima: temperatura por latitud, humedad con viento y sombra de lluvia, viento que rodea el relieve (proyección de presión), nubes; corrientes marinas (Stommel) y giros; vista World ×16. | Hecho (v3–v6). Siguiente: 2b, temperatura del mar y Humboldt. |
| NoiseLab, tierra | **Nada de agua en tierra:** ni ríos, ni lagos, ni erosión. El campo «Erosion» es un spline de rugosidad (E en C + E·PV), no erosión física. | **Hueco que cubre este módulo.** |
| Web | Modelo de meandros en JS puro y portable (`web/claudiobustamante-site/src/scripts/islands/meander.js`), banco (`tools/islands/meander-bench.mjs`) y lab publicado. | Hecho el 2026-11-17. |

## 2. La idea en una línea

El agua de la lluvia que NoiseLab ya calcula baja por el relieve (H1), lo talla con el tiempo (H2), serpentea donde la pendiente se acaba (H3) y deposita lo que lleva al llegar al mar (H4). Cada paso lee el anterior y deja capas que el juego puede usar: ríos con caudal, valles, lagos, humedales, deltas y un **campo de edad del terreno**.

## 3. Escala: por qué cada paso vive en un nivel distinto

NoiseLab pone los polos a ±8 anchos de vista del ecuador (`LatitudeSpan = 8`), así que de polo a polo hay 16 anchos. **Si** el mundo fuera del tamaño de la Tierra (~20.000 km de polo a polo; supuesto, no decidido), un ancho de vista mide ~1.250 km, y a 256² una celda mide ~5 km (a 64², al arrastrar, ~20 km).

| Fenómeno | Tamaño típico | Dónde se ve |
| --- | --- | --- |
| Cuencas y red de ríos (H1) | 100–1.000 km | Vista normal y World ×16 |
| Valles tallados (H2) | 1–50 km | Vista normal |
| Cinturón de meandros (H3) | ~8 km de ancho (banco: 26 × 7,8 km con W = 200 m) | **Solo con zoom** ×16 o más: nivel país → celda |
| Delta (H4) | 10–200 km | Vista normal, con más detalle al acercarse |

Consecuencia: H1 y H2 son mapas de mundo; H3 necesita el zoom de tres niveles (mundo → país → celda; PL-7, la idea de después de la v6) o una vista propia de «acercarse a un tramo». Es la decisión D-H3-1.

## 3b. El plan completo (Claudio, 2026-12-13: «agreguemos el zoom, los deltas y arena movida por las olas»)

| Paso | Qué es | Necesita | Estado |
| --- | --- | --- | --- |
| H1 | Ríos, lagos, salares | — | Hecho (2026-12-12) |
| H2a, H2b | Erosión con edad, sedimento | H1 | Hecho (2026-12-13) |
| H2m (+ H2g, H2h) | La tierra que deja el río | H2b | Hecho (2026-12-13); la parte d, pendiente |
| H2c-a | Mares encerrados como lagos | H2b | Hecho (2026-12-13) |
| H2c-b | Nivel del mar: la costa se mueve | H2b | Hecho (2026-12-14); solo sube |
| H2d | Levantamiento con las placas | H2c mejor antes | Planificado |
| **HZ** | **Zoom: acercarse a una región** (§5c; recoge H2e) | H1, H2b | Hecho: HZa y HZb (2026-12-14), HZc y pasos 1 y 2 del detalle que se pisa (2026-12-17). Sigue: arroyos menores (§5c) |
| H3 | Meandros (§6) | HZ | Hecho en NoiseLab (2026-12-16) |
| **H4** | **Deltas** (§7) | H2c; H4b, también HZ | Hecho: H4a (2026-12-15) y H4b (2026-12-16) |
| **H5d** | **Bocas de los ríos** (§7c) | H4b, H5a, HZ | Hecho (2026-12-16) |
| **H5** | **Arena movida por las olas** (§7b) | H2c, HZ; mejor con H4 | Hecho: H5a (2026-12-15) y H5b (2026-12-16). H5c, opcional |

El orden respeta el que Claudio aceptó (H3 antes que H4). **Elegido el atajo (D-H-2, 2026-12-13):** el Guadalquivir (§5b) solo pide H2c → HZ → H4 → H5;
H2d y H3 van después.

## 4. H1 — Ríos en NoiseLab (lluvia → caudal → ríos y lagos)

**Estado (2026-12-12):** **H1 hecha**, en H1a (ríos) y H1b (lagos, salares, cuencas). Lo implementado y sus decisiones, en `../archive/NoiseLab_H1_Startup.md`.

**Objetivo:** ver en NoiseLab por dónde va el agua: ríos con caudal, cuencas y lagos, alimentados por la lluvia del clima de la v6 (no solo por el área que drena).

**Algoritmo (port de Phase L, mismo orden de operaciones):**

1. **Relleno de depresiones**, Priority-Flood+ε desde la costa, con los mismos vecinos y desempates que `HeightFieldHydrologyOps2D.FillDepressions`. En Burst el `SortedSet` no sirve: montículo binario sobre `NativeArray` con clave (altura, índice), que da el mismo orden. Variante a medir: Priority-Flood con cola simple para las celdas planas (Barnes 2014, mejora 2).
2. **D8** igual que `ComputeFlowDirectionsD8` (vecino de mayor pendiente; diagonales a √2; no-tierra = nivel del mar).
3. **Acumulación ponderada:** en vez de contar celdas, cada celda aporta su **escorrentía** `r = max(0, lluvia − evaporación(temperatura))`, con la lluvia del campo de humedad del clima (`moist`, que ya incluye viento y sombra de lluvia). Con `r = 1` en todas partes da exactamente la acumulación del paquete (prueba de paridad).
4. **Ríos** por umbral de caudal (fracción del total, como el paquete, o absoluto); ancho visual ∝ √caudal. En World ×4/×16 un río es más fino que una celda: al reducir, conservar la cobertura (que la celda gruesa sea río si lo es alguna fina con caudal suficiente) en vez de promediar, o desaparece como el tallo de una flor lejana (captura del 2026-11-22 en `../../research/2026-11-capturas.md`).
5. **Lagos:** dos fuentes. (a) Las del paquete (agua interior por la máscara). (b) **Nuevas:** depresiones rellenadas con profundidad `relleno − altura > umbral`. Si la cuenca de un lago recibe menos escorrentía que lo que evapora su superficie, el lago **no desagua**: cuenca endorreica, lago salado o salar (enlaza con PL-3, salares, y con la 2b: el desierto costero de Humboldt).

**Capas nuevas en NoiseLab:** *Rivers* (líneas con grosor por caudal), *Flow* (log del caudal, como mapa de calor), *Basins* (cada cuenca de un color, con la paleta del sitio), *Lakes* (con los endorreicos de otro tono). Encajan en el sistema de capas superpuestas de la v4.

**El problema del borde (D-H1-1):** el caudal de un punto depende de todo lo que hay aguas arriba, que puede quedar fuera de la vista. Opciones:
- **A.** Rejilla gruesa fija al mundo, como las corrientes de la 2a: cuencas y caudal se calculan una vez por región, y la vista fina solo dibuja. El mapa no cambia al arrastrar (la regla de la v5).
- **B.** Margen fuera de la vista, como el viento de la v5. Más simple, pero un río largo puede venir de más lejos que cualquier margen.
- Recomendación: **A**, con la vista fina rellenando el D8 local y heredando el caudal de entrada de la rejilla gruesa.

**Medir:** ms por paso en el PC y en el S22 a 64² y 256²; paridad con el paquete (`r = 1`, misma rejilla → misma `FlowAccumulation` celda a celda, comparando con `HeightFieldHydrologyOps2D` desde un test o una exportación); % de tierra que drena al mar frente a endorreica; ríos del lado húmedo frente al lado de sombra de lluvia (debería haber diferencia clara).

**Contratos:** determinista (sin RNG; la misma semilla y los mismos ajustes dan el mismo mapa), ríos ⊆ tierra, cada celda de tierra drena a la costa o a un lago endorreico, Burst = C# gestionado bit a bit (como en la v5).

**Web (opcional):** capítulo de Islands Lab «Adónde va la lluvia» (D8, relleno, caudal), antes o después del port.

## 5. H2 — Erosión con edad (FastScape)

**H2a y H2b hechas (2026-12-12 y 2026-12-13).** Arranque, ya archivado: `../archive/NoiseLab_H2_Startup.md`, con la partición H2a / H2b y dos decisiones nuevas (D-H2-5, la rejilla; D-H2-6, la costa).

**Objetivo:** que el relieve tenga **edad**: valles tallados por los ríos de H1, montañas gastadas, llanuras donde se acumula sedimento. Un solo parámetro visible: la edad (número de pasos de tiempo).

**Algoritmo:** ley de potencia de la corriente, resuelta de forma implícita en O(n) por paso (Braun y Willett 2013):

- `∂h/∂t = U − K · A^m · S^n` (+ difusión de ladera `κ ∇²h`, opcional).
- `A` = caudal de H1 (ponderado por la lluvia: así la sombra de lluvia también erosiona menos). Los receptores son los del D8 y el orden es la pila de aguas abajo a aguas arriba que ya da la acumulación.
- Con `n = 1` cada celda se resuelve directamente a partir de su receptor ya actualizado; sin iteración ni inestabilidad para cualquier `dt`.
- Cada paso: relleno → D8 → acumulación → actualización implícita. Repetir N pasos (la edad).

**En NoiseLab:** una capa más sobre C + E·PV: `altura_erosionada = FastScape(C + E·PV, edad)`. Todo lo que lee la altura (biomas, clima, viento, costa) lee la versión erosionada. Antes / después con un deslizador de edad (como el del lab de meandros).

**Coste a medir:** 256² = 65.536 celdas por paso, con varias decenas o cientos de pasos. El relleno es lo caro; medir si basta con rellenar cada K pasos. Presupuesto: S22 al soltar, como el muestreo de la v5 (13–35 ms); si no cabe, precálculo al cambiar la semilla o la receta, y caché.

**Hacia el paquete:** es la propuesta 4 de PL-12 («erosión con ríos temporales y una edad») y lo que recomienda la matriz de técnicas: erosión hidráulica **antes** de Phase L. Sería una etapa nueva (`Stage_Erosion2D`, nombre provisional) antes de `Stage_Hydrology2D`, detrás de un interruptor y bit a bit igual apagada. Mueve goldens cuando se encienda: pasa por gobernanza (diseño de fase propio).

**Cobertura vegetal (propuesta, 2026-12-08, captura de las supermontañas):** la constante de erosión baja donde hay vegetación: `K_ef = K · (1 − c · cobertura)`, con `cobertura` ∈ [0, 1] sacada de los biomas (o de Phase M2 en el paquete) y `c` un dial (0 = apagado, bit a bit igual). Motivo: una ladera sin raíces se lava como un monte recién talado (la supermontaña transgondwánica era así: no había plantas en tierra). Da tres cosas gratis: un mundo «sin plantas» que se gasta deprisa, bosques que conservan el relieve y una isla talada (por el afuerino del videojuego) que pierde suelo. Como la lluvia ya entra por `A` y los cinturones de lluvia por latitud están hechos (PL-16), los trópicos sin bosque serán lo que más se gaste. Fuente: `../../research/2026-11-capturas.md`, «Supermountains» (nota del 2026-12-08). Decisión D-H2-4.

**Decisiones:** D-H2-1, ¿difusión de ladera desde el principio o después? D-H2-2, ¿`n = 1` fijo (rápido y estable) o `n ≠ 1` con Newton (más fiel)? Recomendación: `n = 1` y sin difusión en la primera versión.

## 5b. Lo que sigue en el relieve (registrado el 2026-12-12)

H2a (erosión con edad) y H2b (sedimento) están en `NoiseLab.Erosion.cs`, probadas por Claudio en el editor y el S22. Todo lo de
abajo es **propuesta**, sin decidir. Fuentes y lectura de los artículos: `../../research/2026-12-12-erosion-state-of-the-art.md`.

| Id | Mejora | Qué da | Qué pide | Coste |
| --- | --- | --- | --- | --- |
| **H2c** | **Nivel del mar durante la erosión** | Tallar con el mar bajo y subirlo: rías y valles inundados. Mar que baja: cañones y terrazas | Reabrir D-H2-6 (costa fija): el océano y el clima se recalculan con la costa nueva | Bajo |
| **H2d** | **Levantamiento con las placas** (Schott 2023; Phase K) | Cordilleras que nacen del choque de placas, asimétricas, talladas mientras suben | Un mapa de levantamiento desde los bordes convergentes de PL-18; *Age* pasa a ser un equilibrio, no solo desgaste | Medio |
| **H2e** | **Detalle en la vista** (idea de Schott 2024; o el filtro de surcos de Johansen 2026) | Barrancos y cárcavas que una celda de 39 km no puede mostrar | Ahora es parte de **HZ** (§5c); uno o dos niveles guiados por los ríos gruesos | Medio |
| H2f | Vegetación que protege el suelo (D-H2-4) | El monte talado se lava | `K · (1 − c · cobertura)` desde los biomas | Bajo |
| H2g | Ríos que riegan su orilla (PL-16, punto 6) | Corredores verdes en el desierto, como el Nilo. Hoy ni los ríos ni los lagos cambian la humedad ni el bioma en NoiseLab: el valle es verde solo por ser más bajo y cálido. El paquete sí suma humedad, pero solo en la propia celda del río (`Stage_Biome2D`, `riverMoistureBonus`) | Sumar humedad cerca de ríos y lagos, también en la vista | Bajo |
| H2h | Roca bajo el sedimento | Sedimento más blando que la roca (K_fs de Yuan 2019): los ríos vuelven a abrir sus llanuras | Un factor más en `Cut` | Bajo |
| H2i | Agua repartida entre varios vecinos | Menos sesgo de la rejilla que con *Wander* solo, que se nota poco | Reparto con exponente 1,1 a 1,3 | Medio |
| H2j | Velocidad | Tanda de ~2,5 s en el PC con sedimento; S22: 0,9 s (2026-12-13) | Recalcular las rutas cada k pasos, o la tanda en segundo plano | Medir antes |
| H2k | Calibrar | *Age* en años, K y sedimento en unidades reales | Comparar con cuencas reales | Medio |
| H2l | Lagos cerrados | Hoy se gastan como si rebosaran | Usar el balance de H1b dentro de la tanda | Medio |
| H2m ✔ (con H2g y H2h) | La tierra que deja el río (2026-12-13, preguntas de Claudio al ver el lago relleno) | El sedimento como suelo: llanos fértiles, lechos de lago, arcilla y grava | Ver abajo | Bajo a medio |

**Orden que recomiendo (2026-12-13):** H2m con H2g y H2h → H2c → H2d → HZ; el plan completo, en §3b. La tierra va primero porque usa datos
que ya existen y no mueve la costa. H4 (deltas) puede usar el sedimento que H2b entrega en cada desembocadura.

### Lagos que duran (pregunta de Claudio, 2026-12-13)

Medido en la semilla 88775, lagos de al menos 0,03 de hondo: 233 con *Age* 0; 43 con 0,1; 15 con 0,3; 1 con 1. Sin sedimento y
*Age* 1 quedan 52 (4 abiertos, 48 cerrados, 44 de ellos secos). O sea, dos causas: el río corta la salida de los lagos abiertos
y el sedimento rellena los demás. Ningún proceso del modelo **crea** cuencas nuevas. Propuesto, sin decidir:

| Vía | Qué da | Dónde |
| --- | --- | --- |
| Mares interiores: el agua bajo el nivel del mar sin conexión con el océano (hoy se trata como océano, con corrientes) | Lago salado con balance propio, como el Caspio | Hecho en H2c-a (2026-12-13): duran los que rebosan y los salados |
| Terreno que sube o se hunde mientras se erosiona | Lagos que duran porque la cuenca se renueva (Baikal, Tanganica) | H2d |
| H2l: balance de los lagos cerrados dentro de la tanda | Que un lago que no rebosa no corte su salida | Junto con H2d |

### H2c-a — Mares encerrados (hecha, 2026-12-13)

Código: `NoiseLab.Seas.cs`, mando *Inland seas*. Corrige la tabla de arriba: con *Evaporation* 0,5 no sale un lago salado, sino uno
dulce que rebosa; el Caspio sale hacia 0,75 y una depresión casi seca con 1. Son de 26 a 37 por planeta (semillas 88775, 0 y 777), casi todos de
una o dos celdas. **La salida se talla (D-H2-14, 2026-12-13):**
el lecho del mar que rebosa queda fijo a nivel del mar, el agua lo cruza como un lago y el sobrante corta su salida desde la costa.
Con *Evaporation* 0,5, el de prueba pasa de 1,46 millones de km² con *Age* 0,12 a 0,47 con 0,98. Su nivel acaba en +0,041 y no a ras
del mar, porque con *Sediment* 1 los ríos rellenan el valle nuevo. Es el primer **lago que dura**: su fondo hundido no se gasta.
El sedimento que le llega cuenta como perdido en el mar, así que no se colmata; con relieve en el lecho, se podría cambiar.

### H2c-b — El mar sube (hecha, 2026-12-14)

Código: `NoiseLab.Rise.cs`, mando *Sea rise* (`sr=`, 0 a 0,15; 0 = los mismos bits). Dos niveles: `carveLevel`, el de Flood, que leen la erosión,
los cortes, el rango de altura y las placas; y `threshold`, donde está el agua, que lee todo lo demás. La base y la erosión corren dentro de
un `CarveScope`, que devuelve `threshold` al original mientras dura. El océano lee el relieve gastado solo con el mar subido.
**Hallazgo:** la rejilla gruesa inundaba valles de una celda que la vista, suavizada, deja secos: con +0,06 y *Age* 0,98, 140 de 291
desembocaduras acababan en tierra. Ahora decide qué celda es mar la altura que enseña la vista en su centro: 0.
Página: https://claude.ai/artifact/4DfPivanTZVJH3M6M2pXHx (fuente en `../../research/2026-12-13_nivel_del_mar_noiselab.html`).

### H2m — La tierra que deja el río

**Estado (2026-12-13): partes a, b y c hechas, con PASS de Claudio.** Código: `NoiseLab.Soil.cs` (a y b) y `Cut` en
`NoiseLab.Erosion.cs` (c). Color *Sediment*; mandos *Fertile* (cuarto valor de `rv=`) y *Soft soil* (séptimo de `er=`),
los dos a 0 por defecto. La humedad añadida solo la leen los biomas, nunca la lluvia de los ríos ni de la erosión; los lagos
cerrados y su sal no riegan; la tierra fría no cambia (más humedad sería nieve). Las partes d siguen pendientes.
Lo que sigue es la propuesta original.

Hoy el sedimento solo cambia la **altura** y borra el relieve fino donde es grueso (`BuryDepth`). El bioma no sabe que
el suelo es distinto. Y *Worn* compara con la altura original: el sedimento del fondo de un cañón no se ve en verde.

| Rasgo real | Cómo entraría | Parte |
| --- | --- | --- |
| Llano y sin rocas | Ya está: el relieve fino se entierra | Hecho |
| Se sabe dónde está y cuánto hay | Color *Sediment* en las vistas grandes (grosor, de `sedimentAt`) | a |
| Suelo profundo que guarda agua: más fértil | El grosor suma humedad al bioma, con tope; un dial, 0 = los mismos bits. Junto con H2g | b |
| Blando: el río lo vuelve a abrir | H2h: terrazas y barrancos en el llano | c |
| Grueso cerca de la montaña, fino lejos | Tamaño de grano según la pendiente donde se posó: grava, arena, arcilla | d, después |
| Lago cerrado: deja sal, no huerta | Cruzar con los salares de H1b (pide H2l) | d, después |
| El río cambia de curso | H3, meandros, sobre estos llanos | H3 |

Para el juego (idea): cultivo y arcilla en el llano, suelo que se hunde o se inunda, y restos antiguos enterrados.
Ejemplos reales: el lago Agassiz (llanura del río Rojo), el lago de Texcoco (Ciudad de México) y el *lacus Ligustinus*
(marismas del Guadalquivir). Enlaces: North Dakota Geological Survey, https://www.dmr.nd.gov/dmr/ndgs/agassiz ; CORDIS 798529,
https://cordis.europa.eu/project/id/798529/es ; suelo blando de México, https://link.springer.com/article/10.1007/s10518-023-01812-w
(leídos solo en el resumen del buscador).

**Caso de prueba para H2c y H4, el Guadalquivir (2026-12-13):** en unos 6.500 años, una bahía que llegaba a Sevilla pasó a
marisma: mar alto → llanos de marea → laguna tras una flecha de arena → marisma cerrada. Pide que la costa se mueva
(H2c), sedimento en la desembocadura (H4) y arena arrastrada a lo largo de la costa (H5). Toda la
marisma cabe en una celda de 39 km: pide el zoom (HZ). Fuentes y fechas: `../../research/2026-12-capturas.md`.

**Decisiones (Claudio, 2026-12-13):** D-H2-8, H2m va antes que H2c. D-H2-9, la fertilidad entra como **humedad del bioma** en
NoiseLab. **Pendiente a propósito:** separar «suelo fértil» de «lluvioso» en un campo propio cuando haga falta (al pasar al
motor, o antes si el juego lo pide para cultivos o arcilla). El dato ya está aparte (`soilWater`): solo se suma al final.

## 5c. HZ — Zoom: acercarse a una región (propuesta, 2026-12-13)

**Objetivo:** tocar un punto y ver ese trozo del **mismo** mundo más de cerca, con detalle que de lejos no cabe: barrancos,
meandros, un delta, una flecha de arena. Es la «vista de detalle propia» de D-H3-1, en NoiseLab, y un primer paso de PL-7.

**Medidas** (una vista mide 1.250 km; a 256²):

| Zoom | Ancho | Celda | Para qué |
| --- | --- | --- | --- |
| ×1 | 1.250 km | 4,9 km | La vista de hoy |
| ×4 | 313 km | 1,2 km | Valles, deltas grandes |
| ×16 | 78 km | 0,3 km | El estuario del Guadalquivir (~60 km), meandros |

Ojo con los nombres: en NoiseLab, *World ×4/×16/×32* ya significa **alejarse**. El zoom necesita otro nombre en pantalla.

**Regla de oro:** acercarse añade detalle, **no cambia el mundo**. La costa, los ríos grandes y el clima de lejos siguen ahí.
1. La región toma de la rejilla del planeta lo que ya está decidido: proporción de roca que queda, sedimento, clima, nivel del mar.
2. El agua que entra por el borde (caudal y sedimento) la pone la rejilla gruesa; dentro, relleno y D8 en la rejilla fina.
3. Detalle de la erosión: unos pocos pasos finos, guiados por los ríos gruesos (era H2e; idea de Schott 2024).
4. Sobre esa rejilla trabajan H3, H4b y H5. Cada proceso, con su semilla por región: no depende de por dónde se entró.

**El obstáculo conocido (PL-7, 2026-08-19):** lo que se mide en celdas (distancia a la costa, umbral de río) cambia de
significado al acercarse. Antes de programar, una tabla: qué mando va en km, cuál en celdas y cuál no depende de la escala.

**Hecho cuando:** promediar la vista ×4 da la vista ×1 dentro de una tolerancia fijada antes; los ríos gruesos entran y
salen por el mismo sitio; mover la ventana no cambia lo que se solapa; Burst = C#; tiempo medido en el S22.

**HZa, hecha (2026-12-14, editor y S22; 313 km en 30 ms en el móvil):** `NoiseLab.Zoom.cs`. Es una escala más de las vistas grandes: 313 y 78 km. En *Map > View*,
*Open 313 km / 78 km*; un toque mueve la ventana. Medido: la ventana de 313 km promediada contra la vista da |Δ| medio de 0,00002 a 0,00006, y como
mucho 13 de 4.096 puntos cambian entre tierra y mar; mover la ventana, 0 cambios. El terreno sale liso a propósito: el detalle es HZb.

| Qué | Al acercarse |
| --- | --- |
| Alturas, nivel del mar, *Age*, *Sediment*, lagos | No dependen de la escala: se leen del planeta |
| Temperatura y lluvia | Se leen del planeta; la altura local enfría. Calcularlas en la ventana tomaría por interior lo que no ve mar |
| *River from* | En m³/s; de cerca se baja hasta 100 para ver ríos menores |
| Ancho del río | En metros, 5·√Q (a ojo), cuando supera el del dibujo |
| Distancia a la costa, viento | En km, en la rejilla del planeta; no se recalculan |
| Erosión fina, barrancos (HZb) | En baldosas de 156 km fijas al mundo, celdas de 0,61 km (abajo) |

**Partes:** HZa, la ventana y la tabla de escalas, sin erosión fina · HZb, erosión fina guiada. H3, H4b y H5 solo piden HZa.

**HZb, hecha (2026-12-14):** `NoiseLab.Gullies.cs` y `NoiseLab.GulliesJob.cs`, mando *Gullies* (`gu=`). Relieve fino (ondas de 15 a 2 km) y 8 pasos de la misma ley
que Age, con el mar, los lagos y los ríos desde 100 m³/s como datos. Tras cada paso el terreno recupera su altura media, así que los valles bajan y las
crestas suben. Tolerancia fijada antes (media 0,005, máximo 0,03): se cumple con el mando a 1 también en las ventanas más abruptas (0,0049 y 0,023).
Lecciones: sin relieve fino el agua baja en rayas paralelas; la altura de los ríos en la rejilla está hasta 0,18 por debajo de lo que enseñan los mapas, así
que el cauce se hunde como mucho 0,04 · *Gullies*; y las ventanas de prueba se eligen por ser las peores del planeta, no a ojo.
**Para H4b y H5:** las baldosas, su caché y `CutFine` sirven tal cual; de cada celda hay altura, caudal (m³/s) y dirección.
Explicado en una página: https://claude.ai/artifact/1Mjw9dXXWgsAMVRQcrhQ44.

**HZc, hecha (2026-12-17, editor y S22): coordenadas enteras y vistas de 4,9 y 1,2 km.** `NoiseLab.Ground.cs` y `NoiseLab.GroundJob.cs`, mando *Ground* (`gd=`).
Nació de la pregunta de Claudio del 2026-12-16 (¿por qué el verde se ve plano a 78 km?) y del arranque del zoom hacia la vista de personaje.
- **Coordenadas:** la unidad es 2⁻²¹ de vista (0,596 m). La posición es el `offset` de siempre (`float`, redondeado a 1/1000 de vista) más un resto entero
  (`xf=dx,dy` en el código). Los códigos de antes no llevan resto y dan los mismos bits. Las flechas y los toques mueven unidades enteras en todas las vistas cercanas.
- **Baldosas de suelo:** toda la cadena de alturas de la vista de 20 km (ruido, erosión, canales, cárcavas, arena, barras) se calcula en celdas de 38 m, en baldosas de
  256 celdas con margen de 16, fijas al mundo; se guardan 16. Las imágenes cercanas se leen de ahí con una curva B-spline. La costa se lee aparte (tierra o agua) para que no salga en escalera.
- **Relieve de *Ground*:** ruido de gradiente sobre la rejilla entera del mundo, de ondas de 1,2 km hasta 8 píxeles, más alto en las laderas y nulo bajo el agua. Es ruido, no erosión.
- **Orillas:** solo en el sombreado; la tierra queda por encima del agua del río, que se ve lisa.
- **Escalas:** 4,9 km (píxel de 9,5 m) y 1,2 km (píxel de 2,4 m). La de 305 m se abrió el 20-dic (paso 5) como **256 celdas de 2 unidades (1,19 m)**, que sí caben en `float`, sin pasar lo pintado a unidades enteras; con *Walk*, una ventana de 64 celdas cortada de baldosas de 256 fijas al mundo ([`../../research/2026-12-20-cell-view-and-walking.md`](../../research/2026-12-20-cell-view-and-walking.md)). Píxeles de 0,6 m siguen sin caber.
- **Medido:** 31 imágenes de referencia de las vistas de antes, idénticas. C# contra Burst, 0 de 262.144 puntos; mover un cuarto con las baldosas rehechas, 0 cambios; sin escalón en el borde de baldosa.
  PC: una baldosa 15–30 ms, leer la imagen 10 ms. S22: baldosa 19–23 ms, lectura 12–14 ms. Un paso de flecha a 1,2 km junto a un río ancho, 140–200 ms en el PC (sin desglosar).
- **Límites:** no hay contenido nuevo, solo forma: el verde sigue plano y el río tiene ancho constante. Los cauces viejos enseñan lados rectos a 1,2 km.
- Investigación: [`../../research/2026-12-16-closer-than-20-km.md`](../../research/2026-12-16-closer-than-20-km.md).

**Lo que sigue: el detalle que se pisa (propuesta, 2026-12-17; nada construido).** Investigación en dos rondas sobre cómo lo hacen diez juegos, tres charlas de la industria y la
ciencia del paisaje: [`../../research/2026-12-17-detail-at-walking-scale.md`](../../research/2026-12-17-detail-at-walking-scale.md); explicada en https://claude.ai/artifact/VC1DozRgd2jmw2ioWZyDax.
Una función pura `celda(x, y)` (tipo de suelo, profundidad del agua, objeto), por pasadas con hash de (semilla, pasada, x, y). Pasos, en orden:
1. **Qué es cada celda. Hecho (2026-12-17, editor y S22):** `NoiseLab.Cells.cs` y `NoiseLab.CellsJob.cs`, color *Ground* en las vistas de 4,9 y 1,2 km.
   - Campos por celda: pendiente sobre el suelo liso de 38 m; distancia exacta al agua dibujada, hasta 76 m, con un margen igual alrededor de la imagen; y altura sobre el agua a la que drena
     (`FineTile.drain`: cada celda de 610 m sigue su bajada hasta el primer arroyo de 1 m³/s). Con *Gullies* a 0 no hay altura sobre el agua. Orientación y curvatura, sin hacer: ninguna regla las pide todavía.
   - Bioma por celda: la tabla del paquete con temperatura y humedad movidas por ruido fijo al mundo y por lo bajo del terreno. Cascada: agua, arena, roca y grava por pendiente, barro, pantano y la cubierta del bioma con sus claros.
   - Signos (paso 1b): *Signs: off / small / large*, 12 signos de 8 × 8 bits en el código. Y *View x* / *View y* para escribir a dónde ir.
   - Leer el mapa (2026-12-20): *Tap: reads* da en un cuadro lo que es la casilla y lo que leyeron sus reglas, y *Signs* funciona también a 20, 78 y 313 km (mar, lagos, ríos y la cubierta de cada bioma; «la vista de 20 km no tiene celdas» sigue valiendo). Formas comparadas y lo medido: [`../../research/2026-12-20-reading-the-map.md`](../../research/2026-12-20-reading-the-map.md).
   - Umbrales del prototipo, sin ajustar a ojo. La vista de 20 km no tiene celdas. Medido: `changelog-ssot.md` e investigación, sección «Step 1».
2. **El río por dentro. Hecho (2026-12-17, editor y S22):** `NoiseLab.RiverBed.cs` y `NoiseLab.RiverBedJob.cs`. En *Ground*, los ríos del planeta y los brazos de los deltas ya no se pintan con pincel: las celdas los hacen desde dentro.
   - Por píxel: punto más cercano del eje (curva Catmull-Rom por los puntos del tramo, en piezas rectas con error menor de un cuarto de píxel), lado, ancho 5·√Q m y hondura media 0,27·Q^(3/8) m.
   - Más hondo por fuera de la curva (curvatura «sentida» 1,5 anchos aguas arriba), rápidos cada 6 anchos, barras alternas en lo recto. El agua queda 0,35 de la hondura bajo las orillas: lo seco dentro del cauce es barra (tipo *sand*).
   - En la llanura: dique junto a la orilla, cauces viejos como suelo húmedo (pantano) y curvas cortadas como charca. Toda el agua se pinta por su hondura. Solo cambian tipo y color: ninguna altura.
   - Coste: PC 2–7 ms por imagen (6–7 en el editor), S22 15 ms. Medido D-HZ-16: 99,4–100 %. Detalle en `changelog-ssot.md` y en la investigación, secciones «Step 2».
   - Sin hacer: el interior de los arroyos y del agua de las bocas (paso 3); el afluente a trozos con *Meanders* a 0; los rápidos reinician en cada tramo; umbrales de pantano y tinte del dique, sin ajustar a ojo.
3. **Arroyos menores. Hecho (2026-12-18, editor y S22):** `NoiseLab.Streams.cs` y el tipo `Stream` de `RiverBedJob`. En *Ground*, los arroyos de las cárcavas ya no son pincel: son líneas del mismo trabajo que hace el río por dentro.
   - Eje: una curva de Bézier por celda de las cárcavas (610 m), del punto medio con la celda de la que llega el arroyo mayor al punto medio con la siguiente; los afluentes terminan en el tramo principal y el último tramo acaba en el eje del río.
   - Ancho 5·√Q m, nunca menos de un píxel; hondura como los ríos; sin barras ni diques. Curvas por fórmula: ondas enteras de 7,5·w^(9/8) m, plenas bajo un 0,5 % de pendiente y nulas desde un 3 %.
   - Se ven desde 1 m³/s a 4,9 km y desde 0,1 m³/s a 1,2 km. Con signos, el cuadro de tierra que el agua cruza conserva su suelo y lleva la onda del agua.
   - Coste: PC 0,4–0,6 ms el trazado; ríos y arroyos por dentro, 3–4 ms en el editor y 5 ms en el S22. Medido D-HZ-16: 97,4 % (97 % pedido). Investigación y medidas: [`../../research/2026-12-17-small-streams.md`](../../research/2026-12-17-small-streams.md).
   - Sin hacer: a 4,9 km las curvas miden 1–2 píxeles (serrucho); un arroyo que acaba en mar o lago puede quedarse corto; los ríos del planeta bajo el umbral de los tramos y el agua ancha de las bocas siguen con pincel; el afluente a trozos con *Meanders* a 0.
4. **Cubierta y objetos. Hecho (2026-12-18, editor y S22):** `NoiseLab.Cover.cs`, `NoiseLab.CoverJob.cs` y `CellJob.Thing`. Mando *Cover* (`cv=`): 0 = los mismos bits de antes; 0,5 = densidades de la Tierra.
   - Candidatos en tres rejillas fijas al mundo (19,1, 9,5 y 4,8 m), movidos dentro de su casilla por hash, con rango y tamaño. Existe si su rango queda bajo la densidad del lugar: el zoom añade cosas y no mueve ninguna. A 4,9 km, solo el nivel grande; a 1,2 km, los tres.
   - Ocho cosas, por aptitud con ganador (tipo de suelo, temperatura, humedad, distancia al agua, ruido de rodal): frondosa, conífera, palmera, árbol de ribera, arbusto, cactus, juncos y roca. Los 12 tipos de suelo no cambian: es una capa encima.
   - Cada píxel pregunta con su propio suelo y clima a los cuatro candidatos más cercanos de cada nivel; lo grande se pinta sobre lo pequeño. Con signos, el cuadro lleva el signo de la cosa cuando dice algo que su suelo no dice. Leyenda de los signos (*Legend*), con los 12 suelos, el arroyo y las 8 cosas.
   - Coste: tabla de candidatos 0,7–5 ms (PC); tipos y cosas 12 ms en el editor y 20 ms en el S22 (Burst). Investigación, prototipo y medidas: [`../../research/2026-12-18-cover-and-objects.md`](../../research/2026-12-18-cover-and-objects.md); explicado en https://claude.ai/artifact/GjaiqiTdbzjYs8S8gDEAZo.
   - **Paso 4b, «que salga Atacama»: construido el 2026-12-19, falta la prueba de Claudio en pantalla.** El cactus ya salía en costas secas sin río (el buscador enseñaba primero las ventanas con río, de suelo regado); el fallo era el interior seco y llano, que salía bosque. Hecho: el agua pequeña no moja el desierto (`WetFrom`, `WetFull`), y umbrales de cactus y palma con Chile primero (D-HZ-32 a 34). Medido en `research/2026-12-18-cover-and-objects.md`, última sección. A 4,9 km los árboles grandes casi no se notan (aceptado por Claudio). Bosque: 240 cosas por hectárea, 380 buscadas.
   - Chile primero (regla del 2026-12-18): base en [`../../research/2026-12-18-chile-biomes-and-flora.md`](../../research/2026-12-18-chile-biomes-and-flora.md). Faltan formas (coirón, llareta, quila, puya, tillandsia, nalca) y campos (orientación de la ladera, niebla costera, estación seca).
   - **Los campos que pide Chile: hechos el 2026-12-20 (editor y S22).** Tres mandos, cada uno a 0 con los bits de antes: *Aspect* (el sol del mediodía contra la ladera; la puya), *Waterlogging* (turbera, tipo 13; pradera húmeda en las hondonadas del altiplano seco) y *Fog* (campo del planeta: tierra junto a mar frío; franja de la nube por altitud y latitud). Investigación y medidas en [`../../research/2026-12-20-aspect-fog-waterlogging.md`](../../research/2026-12-20-aspect-fog-waterlogging.md). Siguen faltando formas (coirón, llareta, quila, tillandsia, nalca, cojines de bofedal) y el campo de la estación seca.
   - **Las formas que pide Chile: hechas el 2026-12-20 (editor y S22).** Cinco tipos de cosa nuevos en `CoverRule` (coirón, cojín, quila, tillandsia, nalca; 15 de 15 posibles salvo uno) y el bosque pantanoso (hualve) como árboles de ribera sobre el pantano. La nalca cubre además las laderas empinadas de clima fresco y lluvioso, que hacen de derrumbe (pedido de Claudio). Sin mando ni tipo de suelo nuevos: con *Cover* a 0, los bits de antes. Umbrales puestos sobre el clima de este planeta, no el de la Tierra. Investigación, reglas y medidas en [`../../research/2026-12-20-chilean-forms.md`](../../research/2026-12-20-chilean-forms.md); explicado en https://claude.ai/artifact/VxF3pxMBBpjQVWS1ZLhLUn. Faltan ñadi, pomponal y el campo de la estación seca.
5. **La vista de celdas:** zona de 256 × 256 celdas de 1,19 m y modo caminar.
   - **5d, el suelo cuenta al caminar: hecho el 2026-12-21 (editor y S22).** Una sola regla (`NoiseLab.StepRule.cs`) dice cómo se está en cada celda (caminando, vadeando, nadando, bloqueada) y los milisegundos del paso. El agua de menos de 1,2 m se vadea; desde 1,2 m, o si profundidad × velocidad pasa de 0,8 m²/s, se nada y la corriente arrastra. La corriente sale del propio río (Q / (w H), más rápida donde es más hondo), sin simular. Bloquean el tronco de un árbol grande y un peñasco grande. El toque busca el camino más rápido (A* sobre la ventana). Mando *Current* (off, x1, x2). Es el hito H0 de `mundo-islas`. Investigación y medidas en [`../../research/2026-12-21-walking-cost-water-and-current.md`](../../research/2026-12-21-walking-cost-water-and-current.md).
   - **La puerta (H0b de `mundo-islas`): hecha el 2026-12-21 en el editor (`door:` con 0 diferencias en 4.096 celdas y la vista en su sitio; falta el S22).** `NoiseLab.Door.cs`: la interfaz `IGroundSource` (`Tile(tx, ty)`, `Key`, celdas por baldosa, metros por celda, baldosas alrededor y de polo a polo, metros por unidad de altura, nombres de tipos y cosas), la baldosa `GroundCellTile` (tipos, cosas, profundidad, alturas, corriente; los mismos arreglos que lee *Walk*, sin copiar y sin colores) y `GroundCell` para leer el byte de una cosa. `NoiseLab` la implementa de forma explícita: mira la caché de *Walk*; si falta la baldosa la hace como siempre (lleva la vista a su esquina) y devuelve vista, color, escala e imagen a su sitio. Con `StepRule` da «qué es esta celda» y «se pisa y cuánto cuesta» a otro ensamblado. **Por qué así:** separar «hacer una baldosa» de «la vista» toca lo que pinta el mapa; eso es de la migración (H6), y con la interfaz delante el juego no lo notará. **Límites:** la baldosa nueva se hace en el hilo principal (77–130 ms en el PC); la media vista junto a cada polo no tiene baldosas; quien guarde baldosas debe mirar `Key`; la interfaz vive en `Islands.Samples` hasta H6. **Prueba:** `DoorCheck`, una clase que no es `NoiseLab`, pide por la interfaz las celdas de la ventana de *Walk* (hechas de nuevo) y las compara: línea `door:` de *Run all tests*.
   - **Aleros y altura a la vista: hechos el 2026-12-22 (editor y S22).** `NoiseLab.Roof.cs`: capa propia `roofs` (cielo o alero) en la baldosa y en la puerta, al pie de la roca, 2,4–9,5 m de fondo, uno de cada diez tramos; mando *Shelters*. `NoiseLab.Height.cs`: cinco formas de dibujar la altura que se mezclan; Claudio prefiere *Levels* con *Text*. Un nivel z aquí solo se dibuja: no hay dos suelos en una celda. Notas: [`aleros`](../../research/2026-12-21-caves-overhangs-and-roofs.md) y [`altura`](../../research/2026-12-22-height-in-signs.md), esta con la idea del mapa de calor.
6. **Patrones por bioma** (a elegir): manchas con cadenas, sabana, matorral en franjas, montículos, festones de playa, dunas.

## 6. H3 — Meandros (el lab web, portado)

**Objetivo:** donde un río de H1 / H2 llega a una llanura, que serpentee, corte cuellos y deje lagos en herradura y cursos fósiles, como en las láminas de Fisk. Deja el **campo de edad del terreno**.

**Lo que ya existe:** `meander.js` (web), que sigue a meanderpy paso a paso: curvatura con diferencias centrales, tasa nominal `R0 = kl·W·curv`, convolución aguas arriba `R1 = ω·R0 + γ·ΣR0·G/ΣG` con `G = exp(−α·s)`, `α = 2Cf/D`, ω = −1, γ = 2,5, corte a 1e-4 y precálculo de `decay`; `R1 · sinuosidad^(−2/3)`; desplazamiento por la normal con tope 0,5Δs; corte del cuello con `crdist` y banda diagonal; remuestreo Catmull-Rom a Δs. Búsqueda de cortes por **hash espacial** (misma respuesta que la fuerza bruta). Semilla con `SmallXXHash`. Huella FNV-1a con redondeo al mm. Medido: 12 curvas y 3.000 pasos → 521 → 1.086 puntos, **0,31 ms por paso** en Node, 29 cortes, sinuosidad 1,00 → 2,09.

**Hecha (2026-12-16; PASS de Claudio en el editor y el S22 el mismo día):** `NoiseLab.Meanders.cs` y `NoiseLab.MeandersJob.cs`, mando *Meanders* (`me=`, 0 = los mismos bits; cuánto
han serpenteado: 0,5 es el mismo río que 1, más joven). Pedida por Claudio para tenerla antes de seguir con el zoom. Solo en 313, 78 y 20 km. Lo que cambia frente al plan de abajo:
- **Tramos:** de nacimiento o confluencia a la siguiente, al mar, a un lago o a un delta, con un máximo de 160 km; extremos fijos y semilla propia. Los brazos de H4b también, de bifurcación a bifurcación.
- **Sin `exp` ni `pow`:** los puntos van a distancia fija, así que lo que llega de aguas arriba es una suma que se arrastra con un factor fijo. Mismos bits en C# y Burst, y un coste
  que no depende del alcance. Por eso **no** hay paridad con las huellas del lab web: es el mismo modelo con otros números.
- **Dónde:** libre con pendiente menor de 0,0008 por 1,2 km y quieto desde 0,003; quieto en la orilla y en los lagos (valores elegidos). Cinturón de 8 anchos a cada lado, y nada a partir de 16.
- **Ancho:** 5·√Q; los de menos de 150 m usan las curvas de uno de 150, o no se verían.
- **Salidas:** cauce, lagos en herradura (agua durante 110 pasos, después humedal) y cauces viejos, pintados desde 78 km. *Gullies* toma el cauce nuevo como río. `TerrainAge` y `Wetland` siguen sin hacer.
- **Límites:** dos ríos vecinos no se ven entre sí; un cauce nuevo no borra las herraduras que pisa; los cauces viejos son solo color, no relieve.
- **Después de la primera prueba de Claudio:** los arroyos de *Gullies* son siempre curvos, también con *Meanders* a 0 (antes pasaban de zigzag a curvas en 0,01, y el mando parecía saltar).
  Ríos y cauces viejos se pintan tramo a tramo, por distancia, y no con una brocha cada 0,4 píxeles: un paso a 20 km baja de ~1.150 a ~240 ms en el PC.
- **Segunda prueba:** los brazos de los deltas no se rehacían al mover *Meanders* (se quedaban con el primer valor; visto por Claudio). Corregido, y *Run all tests* lo vigila. El valor ya no es el
  tiempo sino **cuánto más largo es el río**: ~1 + 2 × *Meanders* veces, de media. Con el tiempo como valor no pasaba casi nada hasta 0,25 ni desde 0,7. Los códigos de antes dan otro río con el mismo número.

**Port a C#:**
- Funciones estáticas puras sobre arrays planos, como `HeightFieldHydrologyOps2D`. Gestionado primero; Burst solo si hace falta.
- **`double`, no `float`:** el JS usa `double`, y el modelo es **caótico**: el orden de las operaciones en coma flotante cambia el resultado (pasó con la semilla 2 al optimizar la convolución). Para la paridad, el mismo orden de operaciones y `double`.
- **Paridad JS = C#:** goldens desde el banco (`tools/islands/meander-bench.mjs`): huella de la semilla 1 (`2ae3a22e`) y de otras semillas y ajustes, a 100, 1.000 y 3.000 pasos. Si una huella diverge, el primer paso en que lo hace dice qué operación cambió de orden.

**Acoplamiento con el mapa:**
1. **Dónde:** tramos de río con pendiente < `s_min` y caudal > `Q_min` (de H1 / H2). Fuera de ellos el río sigue el D8.
2. **Curso inicial:** el camino D8 del tramo, suavizado y remuestreado a Δs, con los extremos anclados (entrada y salida del tramo no se mueven).
3. **Ancho:** `W` desde el caudal con la geometría hidráulica (`W ∝ Q^0,5`, Leopold y Maddock 1953; ⚠ exponente por comprobar en la fuente).
4. **Confinamiento:** meanderpy no tiene valle; aquí el cinturón debe quedarse en la llanura. Propuesta: `kl` local escalado por la pendiente lateral (casi cero en la ladera), como hace Paris et al. 2023 con la erodabilidad (⚠ leer el artículo antes; pendiente en la nota de investigación).
5. **Semilla por tramo:** `SmallXXHash(semilla, idTramo)` (propuesta 2 de PL-12), para que un tramo no cambie al cambiar otro.

**Salidas (rasterizadas a la rejilla del nivel de zoom):**
- *Rivers*: el curso actual.
- *Lakes*: los lagos en herradura, con su edad (se rellenan de arcilla en ~120 años en el lab, por Fisk p. 20).
- *Wetland*: herraduras recientes, cursos fósiles y tierra baja junto al cauce. Alimenta el `Wetland` de Q2.
- **`TerrainAge`** (campo nuevo): años desde que el cauce pasó por cada celda. Para el juego: suelos fértiles, humedales, lugares con historia («aquí estuvo el río»).

**Tiempo:** 4.000 pasos ≈ 1,2 s en JS para un tramo; precalcular por tramo al generar y guardar en caché. No se simula en vivo salvo en la vista de detalle.

**Decisión D-H3-1 (escala):** ¿vista de detalle propia («acercarse a un tramo») en NoiseLab, o esperar al zoom de tres niveles (PL-7)? Recomendación: vista de detalle propia primero (no bloquea), migrar al zoom cuando exista.

**Web:** el lab tiene pendiente el modo «valle» (un río desde un camino D8 sobre un mapa de NoiseLab; meandros solo donde la pendiente es baja), que es H3 en pequeño y sirve de prototipo.

## 7. H4 — Deltas (DeltaRCM-lite) y lo que viene después

**Objetivo:** en las desembocaduras con poca energía de olas y corrientes, el río deposita su sedimento y forma un delta con canales que se bifurcan y lóbulos que cambian.

**Algoritmo:** DeltaRCM (Liang, Voller y Paola 2015): paquetes de agua y sedimento que caminan al azar por la rejilla, con pesos por profundidad y dirección, y depositan donde el flujo se frena. Canales, bifurcaciones y cambios de lóbulo **emergen**. Hay port en Python (pyDeltaRCM, MIT). Es de rejilla, como Islands. Las reglas de pyDeltaRCM, leídas en su documentación el 2026-12-13 (resumen abajo).

**En dos partes (2026-12-13):**
- **H4a, en la rejilla del planeta:** el sedimento que hoy se pierde en el mar (96–99 % de lo arrancado) se posa frente a la
  desembocadura, en mar poco profundo, y la costa avanza si llega a la superficie. Pide H2c. Solo lo notarán los ríos
  grandes: una celda son 1.500 km².
- **H4b, en el zoom (HZa):** el delta con sus canales, con una versión mínima de DeltaRCM.

**H4a, hecha (2026-12-14; PASS de Claudio en el editor y el S22 el 2026-12-15, con H5a):** `NoiseLab.Deltas.cs`, mando *Deltas* (`dl=`, 0 = los mismos bits).
Decisiones de Claudio, 2026-12-14: H4a antes que H4b; la costa puede avanzar, con un mando; solo ríos desde 500 m³/s; DeltaRCM mínimo en H4b.
- **Corrección de lo escrito arriba:** el sedimento que llega al mar no cabe frente a las costas. Se queda una parte, `1 % · Deltas²`; con 0,3
  (0,09 %) el delta mayor se acerca al del Ganges. El resto va a mar abierto.
- Va **después** de la erosión y con el mar donde está ahora, como *Sea rise*: no se vuelve a tallar, y una ría se rellena desde su río.
- Las desembocaduras salen del relieve gastado con la lluvia que lo talló. Con la lluvia mostrada harían falta el océano y el clima dos veces.
- Cada río rellena hacia fuera por el camino más corto y somero: una llanura casi a ras de agua y un frente. El tamaño sale de conservar la masa.
- El océano, el clima, los ríos, el suelo fértil y *Gullies* leen la costa nueva. El cauce cruza el delta hasta el mar.
- **Coste:** ~90 ms de ríos (en caché; mover *Deltas* no los repite) y ~13 ms de relleno, en el PC. Las vistas y baldosas sin deltas no copian nada.
- **Arreglo del cierre (2026-12-15):** en el S22, con `dl=0.36;wv=1.38`, una celda de costa quedó justo al nivel del mar (el móvil redondea
  distinto). Sin vecina más baja, no tenía dirección y su agua se contaba dos veces: se perdía el 0,9 % del agua. Ahora `LandHeight` la sube
  `RiverEpsilon`, y *Run all tests* cuenta esas celdas y las de tierra sin salida. Confirmado en el S22: 1 celda subida, 2,6·10⁻⁸ de pérdida.
- Explicado en una página, con las olas: https://claude.ai/artifact/Kiwi3m2Yc2dEbeusth2RMe (fuente `research/2026-12-15_deltas_oleaje.html`).
- **Para H4b:** `deltaTop` (superficie), `deltaMouths` y `deltaLoad` (dónde entra cada río y cuánto trae) dicen dónde dibujar los canales.

**H4b, hecha (PASS de Claudio en el editor y el S22 el 2026-12-16):** `NoiseLab.Channels.cs` y `NoiseLab.ChannelsJob.cs`, mando *Channels* (`ch=`,
0 = los mismos bits). Decisiones de Claudio, 2026-12-15: el reparto directo del agua en lugar de DeltaRCM (cambia D-H4-1), en 313 y 78 km, el oleaje decide también la
forma, un mando propio y una tolerancia de 2 % de área y 20 km de costa. Investigación: `research/2026-12-15-delta-simulation-state-of-the-art.md`.
- **Una red por delta**, en celdas de 4,9 km fijas al mundo; los que se tocan son uno. Incluye las celdas por las que sus ríos siguen hasta el mar.
- **El agua:** su nivel es una lámina entre los ríos y el mar (ecuación de Laplace, Ke et al. 2019). Cada celda reparte la suya entre las vecinas más bajas, según
  la pendiente y la hondura del canal, y el canal se ahonda donde pasa mucha. Sin azar. 40 pasadas; la llanura se abre desde los ríos hacia fuera.
- **Los brazos** son las crestas de ese tráfico, de cada boca hacia arriba. Llevan toda el agua de los ríos de más de 100 m³/s que entran.
- **La costa** avanza ante cada brazo y retrocede entre ellos; un solo número por delta conserva el área.
- **El oleaje:** muchos brazos mientras las olas mueven menos del 10 % del sedimento (Broaddus et al. 2022) y pocos desde el 50 %, que es elección nuestra.
- *Gullies* lee la costa nueva y toma los brazos como ríos. La vista, las imágenes lejanas y la rejilla del planeta no lo ven.
- **Medido en el PC:** 15 configuraciones, 10 semillas (9 con la versión final): C# = Burst; agua perdida, 0; costa, 18,3 km como mucho; ángulo medio de las bifurcaciones, 55–75° (en deltas
  reales, 70–74°). El delta más lento, ~80–110 ms en Burst; una imagen nueva de 313 km cuesta ~120–140 ms más, y mover la ventana, nada.
- **Medido el 2026-12-16** (S22, informe de 09:52, y PC): 0 diferencias entre C# y Burst; en el S22, el delta más lento 66 ms y los 125 del planeta 859 ms.
  *Channels* no es gradual en el número de brazos: 417 bocas en el planeta a 0,02, 444 a 0,5 y 490 a 1 (a 0, el río de la rejilla sin abrir). Lo que crece es el
  lóbulo: la costa se mueve 2,4 km como mucho a 0,02 y 16,3 desde 0,5. Con *Waves* 0 / 1 / 3: 559 / 490 / 269 bocas.
- **Coste al mover el mando:** ~1 s por paso en el PC, casi todo por rehacer las baldosas de *Gullies* (12 baldosas, 807 ms). Posible mejora: rehacer solo las que
  tocan un delta que ha cambiado.
- **Detalle visto, menor:** algún lóbulo acaba en un tramo recto de unos 16 km (`x=-10.922;y=-6.65`, cerca de x = −10,97). No es el límite entre celdas
  de cada delta: con permiso en todas, la imagen sale idéntica. Sospecha sin comprobar: las celdas de 4,9 km.
- Explicado en una página: https://claude.ai/artifact/78SdHHviF3zq2AVWssZwS5 (fuente `research/2026-12-16_brazos_delta.html`).
- **Límites:** no simula sedimento; los brazos no serpentean (H3); un delta sin salida al mar se queda con la línea del planeta (1 de 129 en una semilla).

**Reglas de DeltaRCM para la versión mínima:** en cada paso, primero el agua y después el sedimento.
1. Cada paquete de agua elige entre sus 8 vecinos con peso `h^θ · max(0, F·d) / Δ` (h, profundidad; F, dirección del flujo y de
   la pendiente; Δ, 1 o √2). Con los paquetes se calculan el nivel del agua y la velocidad.
2. La **arena** se posa donde lleva más de lo que la corriente puede mover (capacidad ∝ velocidad³). El **barro** viaja
   suspendido y se posa solo donde el agua casi se para.
3. Cada paquete cambia el fondo como mucho 1/4 de la profundidad local.
- Por defecto: celdas de 50 m, unas 100 × 200 (deducido), 2.000 paquetes de agua y 2.000 de sedimento por paso. Admite subida
  del mar; no trae olas ni mareas. Los de sedimento van **en serie**: en Burst, un solo hilo por delta. Coste sin medir.
- Sin leer en el código: los umbrales exactos de erosión.

**¿Delta, o costa lisa?** Cociente `R = sedimento del río ÷ arena que mueven las olas` (Nienhuis et al. 2015). Mayor que 1: manda el río
y el delta se ramifica. Cerca de 0: las olas lo reparten y queda una costa lisa. Enlaza con H5 y completa la idea de
abajo, que solo contaba con las corrientes.

**Acoplamiento:** caudal y sedimento de H1 / H2 en la desembocadura; las corrientes de la v6 deciden si hay delta (corriente débil) o estuario (corriente fuerte que se lleva el sedimento). Aleatorio, pero con semilla por desembocadura: determinista.

**Nutrientes en la costa (propuesta especulativa, 2026-12-08):** el sedimento que llega a cada desembocadura deja un campo `CoastNutrients` que decae con la distancia y lo dispersan las corrientes de la v6. Un mar rico frente a los ríos grandes da pesca y puede guiar dónde se asientan los pueblos del agua (Phase N, sitios). La idea viene de la hipótesis de Squire (2006): la erosión de una cordillera abona el mar. La hipótesis está debatida como causa de la explosión cámbrica, pero que los ríos llevan nutrientes al mar es básico. Decisión D-H4-2.

**Después de H4 (sin orden):** inundaciones y lagos que se llenan con tuberías virtuales (Mei, Decaudin y Hu 2007; Šťava et al. 2008), en Burst como el viento; ríos trenzados (Murray y Paola 1994); redes de ríos como grafo que crece desde la costa (Génevaux et al. 2013) como alternativa a la rejilla.

## 7b. H5 — Arena movida por las olas (propuesta, 2026-12-13)

**Objetivo:** que la costa tenga playas, flechas de arena, barras y lagunas cerradas, como Doñana. Hoy la costa sale del ruido y del
nivel del mar; nada la trabaja.

**Cómo funciona:** las olas llegan torcidas y empujan la arena **a lo largo** de la orilla. Donde llega más de la que sale, la
costa crece; donde sale más, retrocede. Si las olas llegan muy de lado, una punta pequeña crece sola y se vuelve flecha.

**Algoritmo:** el modelo de una sola línea de costa de Ashton y Murray (2001, 2006; CEM), que va en rejilla:
1. Arena que pasa por cada tramo de costa: `Q = K · T^(1/5) · H^(12/5) · cos^(6/5)(φ−θ) · sin(φ−θ)`, con H y T la altura y el periodo de la ola
   y φ−θ el ángulo con la costa. Es máxima a unos **42°**; más de lado, la costa se vuelve inestable y nacen las flechas.
2. Cada celda de costa gana o pierde lo que entra menos lo que sale, repartido en la profundidad de la playa.
3. **Sombra:** un tramo tapado de las olas por otro no recibe. Así se curvan las flechas.
4. **Rotura:** si la barra queda más fina que un ancho mínimo, las olas pasan por encima y la ensanchan hacia dentro. Detrás
   queda la laguna, que después rellena el río (H4b).

**De dónde salen los datos:** la dirección y la fuerza de las olas, del viento de la v5 sobre el tramo de mar abierto que tiene
delante; la arena, de H4 y de los acantilados que retroceden. El viento de NoiseLab es uno por sitio, y el modelo pide un **reparto**
de direcciones: un abanico alrededor, con un mando.

**Cómo entraría, por pasos (propuesta, 2026-12-14, pregunta de Claudio):** no hace falta simular cada ola, solo su fuerza y dirección en cada costa.
- **H5a, oleaje en la rejilla del planeta:** para 8 o 16 direcciones, cuánto mar abierto hay a barlovento (una pasada por dirección, en Burst). Con eso y el
  viento por latitud que ya usa el océano salen altura, periodo y dirección. Primer uso: el cociente R de §7 sobre H4a, para que una costa batida
  pierda su delta y una resguardada lo conserve.
  **Hecha (2026-12-14; PASS de Claudio en el editor y el S22 el 2026-12-15):** `NoiseLab.Waves.cs`, mando *Waves* (`wv=`, 0–3; 1 = la Tierra; 0 = los
  mismos bits) y capa *Waves* (altura, dirección y, en cada río grande, quién gana). Decisión de Claudio: antes que H4b.
  - No se guarda la distancia de mar abierto, sino la **energía** que corre en cada una de 16 direcciones: el viento del cinturón la alimenta, se apaga
    despacio como mar de fondo y la tierra la corta. Así el oleaje de los vientos del oeste llega a costas con poco viento.
  - Una pasada por dirección, las 16 a la vez: ~13 ms en el PC, con cualquier mapa. Mover *Waves* no las repite: multiplica después.
  - `R = sedimento del río ÷ arena que pueden mover las olas`. El delta se queda `R ÷ (1 + R)` de lo suyo. La constante, el ×3 y los
    exponentes son los del código de los autores (`github.com/jhnienhuis/GlobalDeltaChange`, `get_Qwave.m`); el artículo no se pudo abrir.
  - Elegido a mano, sin fuente: vientos de 9 y 12 m/s, 600 km para crecer, 6.000 km para apagarse, periodo `6·√altura`. **Por comprobar:** las 19 Gt
    de sedimento al año de todos los ríos de la Tierra (de memoria), que pasan el sedimento de NoiseLab a kg/s.
  - Las olas leen la costa **de antes** de los deltas: ellos las necesitan, y no al revés. Un delta que sobresale no recibe más ola por ello.
  - Con 16 direcciones se ven rayos suaves detrás de las islas.
  - **Para H5b:** `waveSwept` (lo que se llevan, hoy perdido) es la arena de las playas; `carried`, lo que cabe por cada costa.
- **H5b, arena en el zoom:** el modelo de abajo, sobre las baldosas de HZb. Playas, flechas y lagunas.
  **Hecha (2026-12-16; PASS de Claudio en el editor y el S22 el mismo día):** `NoiseLab.Sand.cs` y `NoiseLab.SandJob.cs`, mando *Sand* (`sd=`, 0 = los mismos bits).
  - **Cambia el algoritmo de abajo** (decisión de Claudio): la playa se tiende por el borde del mar donde cabe un disco de 78 km, y cada río la rellena desde su boca, con más esfuerzo contra las
    olas. Lo que sobra rellena las esquinas de las bahías. Comparación con CEM: `research/2026-12-16-sand-along-the-coast.md`.
  - Una solución por río, celdas de 1,2 km fijas al mundo; cada tramo de costa es de un solo río. Las bocas quedan abiertas. Va después de *Gullies*, así que moverlo no rehace baldosas.
  - **No hay** flechas que nazcan solas en una costa recta, ni *Wave spread*. La arena no pasa de 39 km de la costa vieja.
  - **La arena crece desde tierra** (tras la primera prueba de Claudio): una celda solo se llena si toca tierra o está a 2 celdas o menos de otra arena, así que cruza la salida de un río pero no nace
    en mar abierto. Antes había bancos sueltos en 120 de 275 ríos con *Sand* 0,12 y en 43 con 0,6; ahora en 0. *Run all tests* lo cuenta.
  - Vista nueva de 20 km, la primera hacia una vista jugable (Claudio): en ×4, tres pasos más dan 1,2 m por celda.
- **H5c, olas que se ven (opcional):** animación sobre el campo de H5a; no cambia el mundo.

**Mandos:** *Waves* (fuerza; 0 = la costa de hoy, los mismos bits) y *Wave spread* (abanico de direcciones).

**Dónde:** en el zoom (HZa), porque la flecha de Doñana mide unos 30 km (medido sobre el mapa), menos que una celda del planeta. En la rejilla del planeta, como mucho el cociente R de §7.

**Hecho cuando:** la arena se conserva (lo que gana un tramo lo pierde otro); una costa recta con olas de frente se queda recta;
una con olas muy de lado forma flechas; Burst = C#; y el caso del Guadalquivir cierra su laguna.

**Fuera:** mareas (los llanos de marea del Guadalquivir las piden: apuntado, sin paso) y dunas que mueve el viento.

## 7c. H5d — Las bocas de los ríos (2026-12-16)

**Objetivo (pregunta de Claudio):** que el río no acabe en seco en la costa. Tres efectos: la boca se ensancha, el agua turbia sale al mar y se tuerce con las olas, y delante crece un banco de arena.

**Hecha (2026-12-16; PASS de Claudio en el editor y el S22 el mismo día):** `NoiseLab.Mouths.cs` y `NoiseLab.MouthsJob.cs`, mando *Mouths* (`mo=`, 0 = los mismos bits). Solo en 313, 78 y 20 km. Fuentes y
alternativas: `research/2026-12-16-river-mouths.md`.
- **Qué significa el valor:** 0,5 es la Tierra. La superficie del agua turbia crece en proporción (1 = el doble) y la boca mide `1 + 2 × Mouths` veces el ancho del río, menos donde ganan las olas.
- **Agua turbia:** `km² = 4,3 × caudal^0,65` (exponente de Warrick y Fong, 2004; el número, por el Misisipi). Se calcula en cuánto tiempo puede llegar el agua a cada punto, rodeando cabos y pasando por los
  huecos de las barras, mientras el mar de H5a la arrastra. Cuanto más tarda, menos barro le queda.
- **Banco:** media luna a 5,2 anchos de la boca, donde el chorro frena; hasta un 35 % más cerca con olas, y ladeada por ellas. Sube el fondo pero nunca sale del agua. Está en las alturas, no solo en el color.
- **Ensanchamiento:** es dibujo, como el ancho de los ríos. Cae en siete anchos hacia dentro.
- **Dónde está la boca:** el último punto del cauce con tierra, ya con *Channels*, *Meanders* y *Sand*; si hay playa delante, al otro lado de ella.
- **Una solución por boca**, en su propia rejilla de 128 × 128 atada a la boca: cuesta lo mismo un río grande que uno pequeño, y todas van a la vez. Con *Meanders* o *Channels* a 0 también funciona.
- **No hay** mareas, así que tampoco grandes estuarios; ni crecidas. El banco es una forma, no arena contada. Las corrientes del océano no empujan el barro: solo las olas y su viento.

**Medido en el S22 (informe de 22:21):** 36 bocas con 0 celdas distintas entre C# y Burst; la más lenta, 3 ms con Burst; una boca nueva, 43 ms con su terreno. En una página: https://claude.ai/artifact/8VgFciKSeFws9zwtGMDvf2

**Por qué así y no de otra forma:** la fórmula publicada más barata atraviesa la tierra y las barras, y simular el agua paso a paso cuesta cientos de vueltas para llegar al mismo dibujo. Si la rejilla no
estuviera atada a la boca, el barro cambiaría al mover el mapa.

## 7d. Mejora de los ríos (aceptada por Claudio, 2026-12-23; en investigación, sin código)

**Objetivo:** que el cauce reaccione al terreno. Hoy ancho y hondura salen solo del caudal, así que el mismo río es igual en una
llanura y entre paredes de roca. Origen: captura del río Congo ([`../../research/2026-12-capturas.md`](../../research/2026-12-capturas.md), 2026-12-23).

| Paso | Qué | Regla que no se rompe | Cómo se mide |
| --- | --- | --- | --- |
| R1. *Narrows* | Ancho y hondura por punto, según la caída del tramo y la dureza de la roca | Q = ancho × hondura × velocidad en cada punto; mando a 0 = mismos bits | Las cuatro secciones de Oberg 2009 dentro del rango del mando |
| R2. Rápido, poza y contracorriente | La caída del tramo, repartida en escalones; tras un estrechamiento, una poza; en sus orillas, agua que sube | La altura del terreno no cambia (D-HZ-18): sin cascadas visibles | Los escalones suman la caída; un nadador en la orilla de la poza acaba río arriba |
| R3. El vado tiene temporada | Lluvia de estación con signo, sumada río abajo como el caudal | El caudal medio del año no cambia | Una cuenca a los dos lados del ecuador varía menos que otra igual a un solo lado |
| R4. Islas de río | Dos o tres hilos donde el cauce se abre | Los hilos suman el caudal | Ídem |
| R5. Cañón submarino | Un río grande de cada varios, sin delta y con el fondo del mar tallado | — | Al final, sin orden: hoy nadie camina por el fondo |

**Investigación hecha el 2026-12-23** ([`../../research/2026-12-23-river-reach.md`](../../research/2026-12-23-river-reach.md); página: https://claude.ai/artifact/DtrGenEQCscbduxYvfdYAv). **Aceptada por Claudio el mismo día** (arranque: [`ARRANQUE_rios.md`](ARRANQUE_rios.md)): ancho suave según pendiente y roca, más
gargantas de 12 anchos sorteadas dentro de cada tramo; hondura entre el estrechamiento (1/c); R1 y R2 en una sola tanda, porque la garganta sola no acelera el agua. Paredes de garganta: más adelante, sin fecha (cambian alturas, D-HZ-18). **R1 y R2 hechas el 2026-12-23** (NoiseLab 0.14.19; nota §9) y gustaron a Claudio. **R2b, que el agua se lea, hecha el 2026-12-23** (0.14.21: motas, madera a la deriva, rocas en el rápido y mando de la contracorriente; `research/2026-12-23-river-legible.md` §5b). Sigue R3, el vado.

La aldea donde se corta el río es de `mundo-islas` (guía de asentamientos, «Fin de lo navegable»).

## 8. Cómo se conecta con lo demás

- **Módulo de fluidos (`Fluids_Module_Design.md`):** H1 lee la humedad y la temperatura que deja la 2c (evaporación según la temperatura). Por eso va después de la v6.
- **2b, Humboldt:** costa fría y seca → ríos que no llegan al mar y cuencas endorreicas (el Loa, que sí llega, es el caso que hay que poder reproducir).
- **Caso de prueba a escala de continente, el Sistema Pebas** (captura del 2026-11-17, `../../research/2026-11-capturas.md`): cordillera que sube + cuenca hundida a su lado + un arco que corta el desagüe = megahumedal en vez de río. H1 debería poder producirlo, y una divisoria baja debería decidir si desagua al norte o al este.
- **PL-3 (salares):** las cuencas endorreicas de H1 son su sitio natural.
- **PL-7 (zoom continuo) y los tres niveles:** HZ (§5c) es su primer paso en NoiseLab; H3, H4b y H5 lo necesitan.
- **PL-12, propuesta 4:** es H2. **Propuesta 2** (semilla por capa y coordenada): semillas de tramo y desembocadura.
- **PL-13 (vistas del mismo mapa):** el relieve apilado con valles tallados es la demo natural de H2.
- **Q2:** *Wetland*, desembocadura, vado y cascada salen de las capas de H1 y H3.
- **Phase L del paquete:** H1 es su port a NoiseLab con caudal ponderado; si se adopta en el paquete, la acumulación ponderada es un cambio de contrato (cuenta de celdas → caudal) y pasa por gobernanza.
- **Web (Islands Lab):** un capítulo por paso: «Adónde va la lluvia» (H1), «Montañas que envejecen» (H2), «El río que se mueve» (H3, hecho), deltas (H4).
- **mundo-islas / videojuego:** ríos navegables y vados, lagos, humedales, y la edad del terreno como historia del lugar.

## 9. Gobernanza

- H1–H5 y HZ viven primero en **NoiseLab** (`Samples/`): no tocan `Runtime/` ni mueven goldens.
- Lo que pase al paquete (H2 como etapa antes de L, el caudal ponderado en L, H3 como etapa) necesita su diseño de fase, interruptor bit a bit igual apagado y goldens nuevos.
- El LLM no entra en el paquete (regla de LLM co-diseñador).
- Cada paso con arranque propio (`NoiseLab_H1_Startup.md`…) cuando le toque, con prueba en el editor y en el S22, como las versiones de NoiseLab.

## 10. Decisiones abiertas

| Id | Pregunta | Recomendación |
| --- | --- | --- |
| D-H-1 ✔ 2026-12-12: la Tierra | ¿Escala del mundo (km por ancho de vista)? Afecta a W, caudales y si los meandros caben. | Fijarla al empezar H1; Tierra como supuesto de partida. |
| D-H1-1 ✔ 2026-12-12: A | Borde de la vista: rejilla gruesa fija al mundo o margen. | Rejilla gruesa (A). |
| D-H1-2 ✔ 2026-12-12: sí, en H1b | ¿Lagos endorreicos con balance lluvia − evaporación desde H1 o después? | Desde H1 (es poco código y da salares). |
| D-H1-3 ✔ 2026-12-12: sí | ¿La tierra helada suelta menos agua? | Rampa lineal hasta 0,25 de temperatura. |
| D-H2-1 ✔ 2026-12-12 | ¿Difusión de ladera? | Solo un desgaste pequeño de las crestas en H2a. |
| D-H2-2 ✔ 2026-12-12 | ¿`n = 1` o `n ≠ 1`? | `n = 1`. |
| D-H2-3 ✔ 2026-12-12 | ¿H2 se calcula en vivo o se precalcula por semilla y receta? | Una tanda en caché: *Age* en vivo, los demás mandos al soltar. |
| D-H2-5 ✔ 2026-12-12 | ¿Erosión en la rejilla de 39 km de H1 o en una más fina? | La de H1; la vista multiplica por la proporción que queda y suma el sedimento. |
| D-H2-6 ✔ 2026-12-12 | ¿La costa se queda fija al erosionar? | Sí en la primera versión; se reabre en H2c. |
| D-H2-7 ✔ 2026-12-12 | ¿Con qué relieve se miden el nivel del mar y los cortes? | Con el original. |
| D-H2-8 ✔ 2026-12-13 | ¿La tierra que deja el río (H2m) antes que el nivel del mar (H2c)? | Sí. |
| D-H2-9 ✔ 2026-12-13: humedad, por ahora | ¿La fertilidad como humedad del bioma o como campo propio? | Humedad en NoiseLab; separar «fértil» de «lluvioso» en un campo propio cuando sea necesario (motor, cultivos). |
| D-H2-10 ✔ 2026-12-13 | H2c: ¿mares encerrados y nivel del mar en la misma sesión? | Primero los mares encerrados. |
| D-H2-11 ✔ 2026-12-13 | H2c: ¿el mar cambia una vez o varias durante la tanda? | Una vez, al final. |
| D-H2-12 ✔ 2026-12-13 | H2c: ¿los cortes siguen midiéndose con el nivel original? | Sí. |
| D-H2-13 ✔ 2026-12-13 | ¿Qué lluvia cae sobre un mar encerrado? | La media de su orilla. |
| D-H2-14 ✔ 2026-12-13: sí | ¿El río que rebosa de un mar encerrado talla su salida en la erosión? | Primero se dejó como estaba; al verlo, Claudio pidió tallarla el mismo día. |
| D-H2-15 ✔ 2026-12-13: sí | H2c-b: ¿la lluvia que talla es la del nivel original, y el clima que se ve, el del nuevo? | Sí, como en H2a. |
| D-H2-16 ✔ 2026-12-13: solo subir | H2c-b: si el mar baja, ¿se talla la tierra que aparece? | Empezar solo por subir el mar; la bajada, después de verlo. |
| D-H2-17 ✔ 2026-12-13: 0 a 0,15 | H2c-b: ¿qué rango tiene *Sea rise*? | 0 a 0,15, en unidades de altura; se aplica al soltar. |
| D-H-2 ✔ 2026-12-13: el atajo (HZ → H4 → H5; H2d y H3 después) | ¿Seguir el orden de §3b o el atajo del Guadalquivir (H2c → HZ → H4 → H5, y H2d y H3 después)? | Decidirlo al cerrar H2c. |
| D-HZ-1 ✔ 2026-12-14: por niveles (PASS de HZa, sin objeción) | ¿Zoom continuo o por niveles (×4, ×16)? | Por niveles: cada uno se guarda en caché. |
| D-HZ-2 ✔ 2026-12-14: tabla de §5c (PASS de HZa, sin objeción) | ¿Qué mandos van en km y cuáles en celdas? | Tabla antes de programar HZa. |
| D-HZ-3 ✔ 2026-12-14: la recomendación | HZb: ¿puede la erosión fina mover los ríos grandes? | No: su cauce y su altura los pone la rejilla del planeta; lo fino talla entre ellos. |
| D-HZ-4 ✔ 2026-12-14: la recomendación | HZb: ¿de dónde sale el relieve fino que se talla? El ruido más fino mide decenas de km | Una capa de ruido nueva, fija al mundo, más fuerte donde hay pendiente y roca dura; un mando, 0 = los mismos bits. |
| D-HZ-5 ✔ 2026-12-14: la recomendación | HZb: ¿cómo se evita que el resultado dependa de la ventana? | Baldosas fijas al mundo con margen, guardadas en caché, no la ventana suelta. |
| D-HZ-6 ✔ 2026-12-14: la recomendación | HZb: ¿en qué escalas? | Primero 313 km; 78 km lee lo mismo y se decide al verlo. |
| D-HZ-7 ✔ 2026-12-14: la recomendación | HZb: ¿se talla la tierra que no da agua (41 %)? | Sí, más suave (un cuarto del agua) y sin arroyo dibujado: barrancos de lluvias raras. |
| D-H3-1 | ¿Vista de detalle propia o esperar a PL-7? | Vista propia primero: es HZ. |
| D-H3-2 | ¿Confinamiento del cinturón por pendiente lateral? | Sí, tras leer Paris 2023. |
| D-H2-4 | ¿Cobertura vegetal en la constante de erosión (`K_ef = K · (1 − c · cobertura)`)? | Sí, como dial apagado por defecto; después de la primera versión de H2. |
| D-H4-1 ✔ 2026-12-15: ninguno; reparto directo del agua | ¿DeltaRCM completo o una versión mínima? | Cambiada tras la investigación y los prototipos (§7, H4b). |
| D-HZ-8 ✔ 2026-12-17: HZc hecha como vistas de 4,9 y 1,2 km con *Ground* | HZc: ¿más detalle a 78 km, y cuándo (antes o después de H5b)? | Probar el sombreado al empezar H5b; el resto, con H3, que da los cursos abandonados. |
| D-HZ-9 ✔ 2026-12-16: 1,19 m | ¿Celda final de 1,19 m (escalera ×4) o 1 m exacto? | 1,19 m: potencias de dos y unidades enteras. |
| D-HZ-10 ✔ 2026-12-17: los 12; lo que crece, con el tinte de su bioma | Lista de tipos de celda | 12: agua honda, agua somera, arena, grava, barro, pantano, suelo desnudo, pasto, matorral, bosque, roca, nieve. |
| D-HZ-11 ✔ 2026-12-17: la recomendación | ¿Dónde vive el detalle que se pisa? | En NoiseLab, en archivos propios y como funciones puras; pasarlo al paquete es otra decisión. |
| D-HZ-12 ✔ 2026-12-18 (PASS): rejilla con hash | Puntos con rango: ¿mosaicos de Kopf o rejilla con hash? | Rejilla con hash, movida dentro de la casilla; tres niveles. |
| D-HZ-13 ✔ 2026-12-17: la recomendación; la ventana seca, en el paso 4b (hoy un llano seco sale bosque) | ¿Con qué biomas se empieza? | La llanura de río y uno seco. |
| D-HZ-14 ✔ 2026-12-17: color nuevo, sin mando | ¿El tipo de celda es un color nuevo o sustituye al de *Rivers*? | Color nuevo (*Ground*); los demás no cambian. |
| D-HZ-15 ✔ 2026-12-17: sí | ¿Una unidad de altura = 8.800 m, y umbrales de pendiente propios (grava 5°, roca 7°)? | Sí, como convención; los umbrales, a ojo más adelante. |
| D-HZ-16 ✔ 2026-12-17: aprobada; medida en el código entre 4,9 y 1,2 km: 99,4–100 % en seis ventanas | Tolerancia entre escalas: ≥ 97 % de píxeles con el mismo tipo entre 4,9 y 1,2 km, y la vista de 20 km con el mismo relieve fino | Medirla cuando la vista de 20 km tenga celdas. |
| D-HZ-17 ✔ 2026-12-17: sí (pedido por Claudio) | ¿Un renderizador de signos, como Dwarf Fortress, para no depender de arte? | Sí: signos de 8 × 8 bits en el código, por tipo de celda; los objetos del paso 4 serán signos encima. |
| D-HZ-18 ✔ 2026-12-17: solo tipo y color | ¿La hondura del río cambia las alturas? | No: tipo, color y un campo de hondura por celda. |
| D-HZ-19 ✔ 2026-12-17: tipo *sand* | ¿Las barras son un tipo nuevo? | No, el tipo *sand* que existe. |
| D-HZ-20 ✔ 2026-12-17: 5·√Q; hondo sigue en 2 m, y el agua en degradado | Ancho del río y dónde empieza el «agua honda» | Mantener 5·√Q (no 7,2); 2 m fijos; pintar el agua por su hondura. |
| D-HZ-21 ✔ 2026-12-17: después, y no | ¿Ajustar a ojo los umbrales del paso 1 antes del río? ¿Celdas a 20 km? | Después; no por ahora (D-HZ-16 ya se mide entre 4,9 y 1,2 km). |
| D-HZ-22 ✔ 2026-12-17 (PASS): ríos, tramos con meandros y brazos de delta | Alcance del río por dentro | Los brazos entraron ya, contra lo propuesto, porque la imagen de prueba era un brazo. Arroyos y agua de las bocas, en el paso 3. |
| D-HZ-23 ✔ 2026-12-17 (PASS el 18): el mismo trabajo, tipo propio | ¿Los arroyos usan el cauce de los ríos o uno más simple? | El mismo `RiverBedJob`, con un tipo `Stream` sin barras ni diques. |
| D-HZ-24 ✔ 2026-12-17 (PASS el 18): 1 y 0,1 m³/s | ¿Desde qué caudal se ve un arroyo? | Desde 1 m³/s a 4,9 km y desde 0,1 a 1,2 km, con un píxel de ancho mínimo. |
| D-HZ-25 ✔ 2026-12-17: NoiseLab, `0.<PL>.<paso>` | Nombre, identificador y versión de la app del anfitrión | «NoiseLab», `com.ClaudioBustamante.NoiseLab`, versión `0.<PL>.<paso>` (0.14.3) y línea `app:` en el informe de *Run all tests*. |
| D-HZ-26 ✔ 2026-12-18 (PASS): onda sobre el suelo | Un arroyo más fino que un cuadro de signos salía a trozos | El cuadro de tierra que el agua cruza (un cuarto de su lado o más) conserva su suelo y lleva la onda en el color del agua. |
| D-HZ-27 ✔ 2026-12-18 (PASS): capa encima, mando *Cover* | ¿Cambian los 12 tipos de celda con la cubierta? | No: capa encima; con *Cover* a 0, los mismos bits (70 imágenes de referencia idénticas). |
| D-HZ-28 ✔ 2026-12-18 (PASS): cada píxel con sus campos | ¿Con qué suelo y clima se decide una cosa? | Con los del píxel que pregunta: no se lee nada fuera de la imagen. Los candidatos, en una tabla por imagen. |
| D-HZ-29 ✔ 2026-12-18 (PASS): ocho | ¿Qué objetos primero? | Frondosa, conífera, palmera, árbol de ribera, arbusto, cactus, juncos y roca. Árboles muertos y troncos, después. |
| D-HZ-30 ✔ 2026-12-18 (PASS): solo si dice algo nuevo | ¿Cuándo un cuadro de signos muestra la cosa y no el suelo? | Cuando la cosa dice algo que su suelo no dice (un árbol de ribera en pasto, sí; una frondosa en bosque, no). |
| D-HZ-31 ✔ 2026-12-18 (PASS): lo grande encima | ¿Qué se pinta cuando dos cosas cubren el mismo píxel? | La del nivel mayor. |
| D-HZ-32 ✔ 2026-12-19 (OK de Claudio; falta su prueba en pantalla) | Paso 4b: umbrales de palmera y cactus | Chile primero: cactus desde t 0,30–0,40, mezclado con arbustos; palma desde t 0,38–0,46, en palmares, y en clima cálido también en el bosque más húmedo. La palma no podía ganarle a la frondosa con ninguna temperatura. |
| D-HZ-33 ✔ 2026-12-19 (OK de Claudio), con otra pregunta | Paso 4b: ¿qué moja la tierra baja de un desierto? | Medido: el mar no era la causa (quitarlo no cambia ningún tipo en 13 ventanas). El agua pequeña no moja el desierto: `WetGain` vale 0 con humedad del clima bajo 0,10 y entero desde 0,25 (`WetFrom`, `WetFull`). Los ríos grandes siguen regando por el suelo (*Fertile*). Con *Cover* a 0, las 70 imágenes de referencia idénticas. |
| D-HZ-34 ✔ 2026-12-19 (OK de Claudio): no se toca | Paso 4b: ¿el planeta de prueba debe tener desierto cálido? | No hace falta: Atacama es un desierto fresco y el planeta tiene mucho (desierto templado, 21 % de la tierra). Las formas chilenas que faltan (coirón, llareta, quila, puya, tillandsia, nalca), al paso 6. |
| D-HZ-35 ✔ 2026-12-20 (OK de Claudio; probado) | Orientación: ¿física o exagerada? | Mando *Aspect*: 0 apagado, 0,5 lo que da el sol, hasta cinco veces a 1. El efecto va a la humedad (menos) y a la temperatura (más), no a un solo valor. La puya entra con él. |
| D-HZ-36 ✔ 2026-12-20 (OK de Claudio; probado) | Encharcamiento: ¿tipo nuevo? | Sí: turbera (*bog*), tipo 13. El bofedal usa el pantano, en hondonadas (0,3 m bajo sus alrededores a 76 m): junto a un arroyo no podía salir, porque el altiplano seco no tiene arroyos en la ventana. |
| D-HZ-37 ✔ 2026-12-20 (probado) | Niebla: ¿dónde vive cada parte? | En dos tamaños: el planeta dice cuánta puede haber y hacia dónde está el mar frío; la celda, si está en la franja de la nube y si mira al mar. Moja el suelo, no al cactus. |
| D-HZ-38 ✔ 2026-12-20 (Claudio) | ¿Simular la Tierra 1:1 o que se vea? | Que se vea: el sistema debe ser expresivo, interesante y sorprendente. Se cubren las posibilidades reales y, si salen demasiado raras, se suben los pesos internos. Condiciones: control (mando con 0 = apagado), observabilidad y números que lo respalden. Más adelante, elementos fantásticos. |
| D-H5-1 | ¿Las olas salen del viento de la v5 o de un mando propio? | Del viento, con un abanico de direcciones. |
| D-H4-2 | ¿Campo de nutrientes en la costa a partir del sedimento? | Después de H4; solo si Phase N lo usa. |

## 11. Fuentes (estado de comprobación en la nota de investigación)

- Barnes, R., Lehman, C. y Mulla, D. (2014). Priority-flood. *Computers & Geosciences* 62, 117–127. (Ya citada en Phase L.)
- Braun, J. y Willett, S. D. (2013). A very efficient O(n), implicit and parallel method to solve the stream power equation. *Geomorphology* 180–181, 170–179.
- Howard, A. D. y Knutson, T. R. (1984). Sufficient conditions for river meandering. *Water Resources Research* 20(11), 1659–1667.
- Sylvester, Z. meanderpy (Apache-2.0), https://github.com/zsylvester/meanderpy.
- Paris, A. et al. (2023). Authoring and Simulating Meandering Rivers. *ACM TOG* 42(6). Código MIT.
- Liang, M., Voller, V. R. y Paola, C. (2015). A reduced-complexity model for river delta formation. *Earth Surface Dynamics* 3, 67–86. pyDeltaRCM (MIT), reglas leídas en https://deltarcm.org/pyDeltaRCM/info/index.html (2026-12-13); el artículo, no.
- Ashton, A., Murray, A. B. y Arnault, O. (2001). *Nature* 414, 296–300, https://www.nature.com/articles/35104541. Solo el resumen.
- Ashton, A., Murray, A. B. y Littlewood, R. (2007). The response of spit shapes to wave-angle climates. https://www.whoi.edu/cms/files/Ashton_Murray_CS07spits_29344.pdf. Fórmula y reglas, leídas por partes (2026-12-13).
- Nienhuis, J. H., Ashton, A. D. y Giosan, L. (2015). What makes a delta wave-dominated? *Geology* 43(6). ⚠ Sin leer; el cociente R, por Coastal Wiki, https://marinespecies.org/traits/wiki/Wave-dominated_river_deltas.
- Leopold, L. B. y Maddock, T. (1953). The hydraulic geometry of stream channels. USGS Prof. Paper 252. ⚠ Sin leer.
- Fisk, H. N. (1944). *Geological Investigation of the Alluvial Valley of the Lower Mississippi River.* Texto en `../../research/fisk-1944/`.
