# La altura en la vista de signos (investigación corta)

2026-12-22. Pregunta de Claudio al hablar de los aleros: el mundo tiene altura, ¿cómo se ve en el modo signos? Le gusta D (niveles z) y pidió **todas las opciones con toggles que se puedan mezclar**; cuál se queda se decide en `mundo-islas`.

One-pager interactivo: [`2026-12-22_altura-en-signos_one-pager.html`](2026-12-22_altura-en-signos_one-pager.html) (https://claude.ai/artifact/6FsgJYV8zSZtm2fze19qcE).

## Lo que hay

Una altura por celda (2,5D). *Walk* ya la cuenta en el coste del paso y no la enseñaba. `roofs` es la única capa con algo encima del suelo.

## Opciones (en `NoiseLab.Height.cs`)

| Botón | Regla | A favor | En contra |
| --- | --- | --- | --- |
| Lines | una curva cada 1,2 m, donde *Levels* cambia, gruesa cada 5 (primero fue cada metro) | casi no tapa los signos | no dice qué lado sube |
| Tint | azul más bajo que uno, naranja más alto; lleno a 4 m, 40 % | se entiende de un vistazo | ensucia los colores; el azul puede parecer agua |
| Levels | niveles de 1,2 m (una celda es un cubo), 14 % más claros cada uno, borde oscuro al pie | lenguaje de los pisos futuros | los bordes pueden parecer muros |
| Shade | luz del noroeste, pendiente × 3 | bultos y hondonadas | una ladera pareja solo cambia de tono |
| Text | metros sobre el mar, pendiente, hacia dónde sube, z | exacto | solo la celda de uno |

Los valores son nuestros, elegidos por el aspecto. No se leyeron fuentes: Dwarf Fortress y Cataclysm se citan de memoria.

## Decisiones

- Solo cambia la imagen: ni las celdas, ni el coste del paso, ni el código del mapa.
- Curvas y niveles se cortan a alturas fijas sobre el mar, así que no se mueven al andar. El tinte y el brillo de los niveles se miden desde quien camina.
- Un nivel z es aquí una forma de dibujar. Pisos de verdad (cuevas, edificios, puentes) piden otra estructura de datos y no están hechos.
- Abre con *Levels* y *Text*.

## Medido (PC, sin el editor abierto en Play, proyecto de pruebas)

- Con todo apagado, la ventana es idéntica píxel a píxel a la de antes (16° S).
- Un paso, mediana de 7: de 4,5–5,6 ms sin nada a 5,5–7,6 ms con las cuatro que pintan. Varias medidas sueltas subieron a 17–23 ms, sin relación con lo encendido (otro Unity trabajaba a la vez).
- Suite 415/415 con el código (no cubre estos dibujos).

- S22, 0.14.10 (22-dic, 10:58), con *Levels* y *Text* y signos grandes: un paso, mediana de 1,2 ms y 2,6 el más lento.

## Veredicto de Claudio (S22, 2026-12-22)

- *Tint* y *Levels* «funcionan muy bien». **Lo que mejor funciona hoy: D con texto.** Los botones caben.
- *Lines*: no se entienden, ni por qué no coinciden con las de *Levels*. Causa: se cortaban a 1 m y los niveles a 1,2. Desde la 0.14.11 cortan donde los niveles.
- Pidió la temperatura media de lo que se ve: cuarta línea del pie, «view: 10.4 °C on average» (0.14.11). Es la media del clima en la ventana. La escala a grados es nuestra (°C = 36 t − 4, la de `CoverJob`); sin hora, estación ni sombra. A 16° S y 4.260 m salen 10,4 °C.

## Idea para después: mapa de calor (Claudio, 2026-12-22)

Una capa de temperatura por celda que se pueda ver: el calor alrededor de un fuego o de la lava, el frío de la nieve o el hielo, la sombra de un árbol frente al sol directo. Investigada después en [`2026-12-22-heat-map.md`](2026-12-22-heat-map.md). Primer esquema del agente:

- **Temperatura sentida = clima del lugar + sombra o sol + fuentes cercanas.** Cada fuente suma o resta grados y se apaga con la distancia.
- Ya existen la nieve (tipo de celda), las copas y los techos (`GroundCell.Overhead`) y la ladera al sol (*Aspect*). No existen el fuego, la lava ni la hora del día.
- Lo fijo (nieve, sombra) puede ir en la baldosa. Lo que se mueve o se apaga (fuego) y la hora son del juego (`mundo-islas`): el mapa daría la regla y el juego, las fuentes.
- Se vería como el tinte, con otro botón: tinte de altura y de calor no pueden ir a la vez.
- Antes de construir: fase de investigación, Chile primero (la sombra y el sol en el altiplano, la nieve, los volcanes).
