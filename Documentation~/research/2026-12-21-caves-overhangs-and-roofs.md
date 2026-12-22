# Cuevas, aleros y techos: lo que está encima (investigación corta)

2026-12-21, noche. Hilo elegido por Claudio al arrancar. Fase de investigación de `project_instructions.md`, Chile primero.

## Lo que hay en el código

- `GroundCell.Overhead(thing)` dice hoy «copa de árbol». La vista bajo la copa y el renglón «under a …» lo leen.
- **El byte de las cosas está lleno.** Usa 4 bits para el tipo (`KindBits = 15`) y hay 14 tipos ocupados. Un techo no cabe como «otra cosa». Además, no compite con lo que hay debajo, porque puede haber un arbusto bajo un alero. Hace falta su propia capa.
- **El relieve no da acantilados.** El 99 % de una montaña queda bajo 11° y la roca sale desde 7° (`RockSlope = 0.1228`). Ningún alero sale de la geometría, así que hace falta una regla.
- No hay capa de geología ni de volcanes; «suelo volcánico» está en la cola. Un tubo de lava no tiene hoy de dónde colgarse.

## Casos chilenos

Tabla completa con fuentes en el informe del agente, resumida aquí. Acceso: O = leído en el original; R = solo un resumen automático de búsqueda, por verificar antes de fijar valores.

| Sitio | Tipo | Medidas | Acceso |
| --- | --- | --- | --- |
| Cueva Fell, 52° S | alero o cueva, río Chico, Pali Aike | 9 m de fondo, 10 m de ancho y 3 m de alto | R |
| Alero Cerro Castillo, Magallanes | alero | ~5 m de fondo, ~30 m de largo y 3 m de alto en la boca | R |
| Cueva Pali Aike | cueva en basalto | 46 m de fondo, 6–13,5 m de alto | R (Urbipedia) |
| Cueva del Milodón, 51,6° S | gran cueva | 200 m de largo (O); 80 m de ancho y 30 m de alto (R) | O/R |
| Roiho, Rapa Nui | tubos de lava | ~1.000 bocas, casi todas en 4 km²; 6,5 km en un solo sistema; techo a pocos metros | O (zientzia.eus) |
| Rapa Nui, en general | tubos de lava | 2–5 m de alto y 3–10 m de ancho (estimación de un visitante) | O |
| Ana Kai Tangata, Rapa Nui | cueva marina | 10 m de alto, 5 m de ancho y 15 m de fondo | O (Wikipedia) |
| Cuevas Volcánicas del Villarrica | tubo de lava | 300–700 m, según la fuente | R |
| Capillas de Mármol, 46,6° S | cavernas de orilla de lago | ~300 m de costa; cavernas sin medir | R |
| Cuevas de Anzota, Arica | cuevas marinas al pie de un morro | sin medidas | R |
| Tafoni de la costa central | cavidades en granito | de menos de 1 cm a más de 1 m (dato mundial, O); de Chile, nada | — |
| Madre de Dios, 50° S | karst en caliza y mármol | densidad no encontrada | R |

## Reglas de formación que se pueden volver condiciones

1. **Alero.** Una capa dura queda sobre una blanda; el agua o la helada se lleva la blanda y deja la visera (Wikipedia y U. de Arkansas, O). También lo abre el río o el oleaje al socavar. Condición: el pie de una roca, más agua. Fondo/ancho: 0,9 en Fell y 0,17 en Cerro Castillo, con la boca a ~3 m.
2. **Tubo de lava.** Colada basáltica con pendiente baja. En Kīlauea, tubos de 5 × 3 m. Por debajo de 1° salen rellenos, anchos y bajos (USGS, R). Profundidad: 1–15 m (O). Cada cuánto hay una claraboya: no encontrado.
3. **Cueva marina o de lago.** El oleaje abre una debilidad en la roca, a la altura del agua. Lo que sigue una falla es recto (NPS, R).
4. **Tafoni.** Pared empinada de roca granular, con sal o en desierto (O). Por tamaño, a 1,19 m por celda casi todo cae bajo una celda.
5. **Karst.** Caliza más lluvia. Sin datos chilenos.

## Juegos y PCG

- **RimWorld** (informe propio, `Games Worldgen/RimWorld Worldgen.md`, código descompilado): por elevación, roca desde 0,70, techo fino desde 0,728 y techo de montaña desde 0,798. Quita los grupos de menos de 20 celdas con techo.
- **Minecraft 1.18:** en una pasada y sin simulación. Las cuevas «cheese» son ruido sobre un umbral; las «spaghetti» y «noodle» son la franja estrecha donde el ruido cruza cero (Minecraft Wiki, R).
- **Autómatas celulares** (Johnson, Yannakakis y Togelius, 2010): cuevas 2D en pocas pasadas. El PDF dio 404; los parámetros se citaron de memoria, sin verificar.
- **Dwarf Fortress y Cataclysm:** capas en z. Aquí no se aplican, porque tenemos una sola capa.

## Tres formas, comparadas

| | A. Alero al pie de la roca | B. Galería por la franja de un ruido | C. Techo por altura (RimWorld) |
| --- | --- | --- | --- |
| Qué es | Una banda de 1 a 8 celdas (1–9 m) con techo, al pie de una mancha de roca, del lado que baja o que da al agua | Un pasillo de 2 a 8 celdas donde un ruido cruza cero, dentro de una máscara; paredes bloqueadas y claraboyas por hash | Todo lo que pasa un umbral de altura queda techado; dentro, se talla |
| Chile | Fell, Cerro Castillo; con agua, Anzota y Mármol | Roiho y Villarrica (necesitan volcanes) | No hay caso: es un artificio de juego |
| Encaja con el relieve suave | Sí: solo pide que haya roca | Sí, pero sin capa volcánica la máscara sería arbitraria | Mal: los techos saldrían enormes y sin forma |
| Coste por baldosa (65.536 celdas) | Vecindad de 8 más un hash por celda de borde: < 1 ms en el PC, 1–3 ms en el S22 (estimado) | Un ruido más por celda: ~1–2 ms en el PC, 3–6 ms en el S22 (estimado) | Barato, pero inútil sin un relieve que lo pida |
| Toca lo que existe | No, si va en un trabajo aparte **después** de `CellJob`: las 70 huellas no cambian | Lo mismo, pero bloquea celdas, y eso cambia los paseos | — |

**Recomendado: empezar por A**, con la variante de orilla. Va en un trabajo propio después de las celdas y deja una capa `roof` nueva (un byte por celda: 0 = cielo, 1 = alero, 2 = cueva). B queda para cuando exista el suelo volcánico, y C se descarta.

## Decisiones (de Claudio, 2026-12-21)

Decidido: **A, el alero**; **capa `roof` propia** en la baldosa y la puerta; valores **expresivos** (fondo de 2–8 celdas, ~1 de cada 10 bordes de roca). Lo que se preguntó:

1. Si empezamos por A, o por A y B juntas.
2. La capa nueva: `roof` en `GroundCellTile` y en la puerta. Cambia el contrato y `Overhead` pasaría a leer dos cosas.
3. Valores por defecto: fondo de 2–8 celdas (2,4–9,5 m) y qué parte del borde de la roca lleva alero (¿1 de cada 10?). Un mando *Shelters* con 0 = apagado.

## Medido

- **Sonda (PC, proyecto de pruebas), 7 ventanas:** C# contra Burst, 0 celdas distintas; ventana movida un cuarto, 0 cambios. A 16° S (`x=6.388;y=-1.911`): 35 % de roca, 218–221 celdas bajo ella, el 9 % del pie de roca con techo. A 59° S, 6 %; a 15° S, 2 %; a 4° N hay roca y ningún alero; tres ventanas no tenían roca.
- **S22, 0.14.10 (22-dic, 10:58):** `roof:` 0 de 65.536 celdas distintas, 84 bajo roca, 6 % del pie; 8,5 ms con Burst y 35,5 en C#. `walk:` y `door:` con 0 techos distintos, pero su ventana de 32 × 32 no tenía ninguno: **esa comparación sigue sin hacerse con techos dentro.**
- **Claudio, en el S22:** «Se nota bien» cuándo se entra y se sale de debajo.
