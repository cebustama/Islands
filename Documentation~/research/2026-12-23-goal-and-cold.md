# Un destino en cada aventura y el frío ajustable

2026-12-23, NoiseLab 0.14.18. Pedido por Claudio (22-dic, respuestas a «Ya puedes morir»). Código: `NoiseLab.Goal.cs` (nuevo), y cambios en `Adventure`, `Body`, `Battery`, `Trace` y `Walk`.

## El destino

- **Qué es:** un punto a unos 300 m en línea recta. Una flecha dorada gira alrededor de quien camina y dice los metros; cuando entra en la ventana, un marco dorado. Llegar (a una celda o menos) termina la aventura.
- **De dónde sale:** de la semilla del mapa, el número de la aventura y el mando *Goal* (0 a 600 m; 0 = sin destino). El mismo número y el mismo mando dan el mismo sitio.
- **Se puede llegar a pie:** se busca el camino más rápido (A*) sobre las baldosas que contienen los dos extremos, con los costes de `StepRule`, andando y vadeando, **nunca nadando**. Las baldosas tienen el mar en su punto más alto: ninguna marea cierra el camino. No se mira si la fuerza o el calor del cuerpo alcanzan.
- **Si no hay camino:** otra dirección, hasta seis. Si ninguna sirve, la celda seca más lejana a la que se llegó. Con menos de 30 m, no hay destino y se dice.

| Opción | A favor | En contra |
| --- | --- | --- |
| Un punto al azar, sin comprobar | gratis | puede quedar al otro lado de un río hondo o en una isla |
| Inundar todo lo alcanzable y elegir ahí | siempre sirve | hay que hacer baldosas en todas las direcciones |
| **Elegir dirección y comprobar el camino (elegida)** | hace solo las baldosas que luego se pisan | un sitio encerrado cuesta varios intentos |

## El frío

**Antes** una sola velocidad (0,35 °C por hora y grado), ajustada con agua fría, valía también en el aire. **Ahora** hay dos: 0,35 en el agua y **0,095 en el aire**, mezcladas según lo sumergido que se está.

| Aire | Publicado: desnudo, quieto, viento de 1 km/h | Regla (medida en *Run all tests*) |
| --- | --- | --- |
| −30 °C | 1,8 h | 1,9 h |
| −20 °C | 2,5 h | 2,6 h |
| −10 °C | 4,1 h | 3,9 h |
| 0 °C | 9,0 h | 8,2 h |

Horas hasta 30 °C de cuerpo, el final que usa el modelo publicado.

- **Mando *Cold*** (0 a 4): 1 = lo publicado; 0 = el frío no hace nada; 4 = fuera del agua, casi como hasta la 0.14.17.
- **Mando *Warmth*** (0 a 60 °C): lo que abriga la ropa. Solo suma contra el frío y hasta sentir 20 °C (si no, uno se desabrocha). Empapada conserva una quinta parte. Vive en `Body.warmth`, para que después lo ponga la ropa, y sirve igual para un animal.
- **Con ropa la regla es aproximada:** con *Warmth* 30 sale 2,6 / 3,9 / 8,2 h a −50, −40 y −30 °C, y lo publicado para dos capas holgadas con viento de 5 km/h es 4,0 / 5,6 / 8,6 h. La ropa real también frena la pérdida; la nuestra solo mueve el umbral.

**Límites de la fuente:** el propio autor llama especulativas a sus predicciones, las calibró con agua fría y aconseja usarlas para comparar, no como horas exactas.

**Chile:** se buscó la tragedia de Antuco (18-may-2005, 45 muertos en una marcha con viento blanco) como caso de prueba. La búsqueda no dio temperatura, viento ni horas de marcha del informe oficial, así que **no se usa ningún número**. Queda como referencia por leer: la tesis «Antuco, héroes de qué» (U. de Chile) y el especial de BioBío.

## Medido (PC, editor)

- **84 aventuras seguidas** (16 y 68; las últimas 24 con *Goal* 600): todas con camino a la primera dirección. Empezar una aventura con su destino, 0,65 s de mediana y 1,6 s la peor de las 68.
- **Diez caminos recorridos enteros** por la batería (bosque, pradera, playa, dos ríos; 300 y 500 m): todos llegan. En la playa, la primera dirección caía al mar y eligió otra. En una boca de río, empezando en agua honda, no hay destino.
- **Cuatro horas quieto en la nieve, de −10 a −14 °C:** con *Cold* 4, inconsciente a los 74 min; con 1, 28,8 °C al acabar; con *Warmth* 30 o *Cold* 0, 37 °C.
- Dos pasadas de la batería `un-lugar`: los mismos sucesos en los diez registros. `walk:`, `door:` y calor, 0 de 4.096 celdas distintas.
- **Sin medir:** nada en el S22.

Wrapped con preguntas: «Un lugar al que llegar», https://claude.ai/artifact/4nszz5txoLjSjVofJLhKTi (`2026-12-23_un-lugar-al-que-llegar_wrapped/`).

## Fuentes

| Dato | Fuente | Cómo se leyó |
| --- | --- | --- |
| Horas de supervivencia, desnudo y con ropa | Tikuisis, 1995, [DOI](https://doi.org/10.1007/BF01212587), [PubMed](https://pubmed.ncbi.nlm.nih.gov/8530210/) | **resumen original entero**, con `curl` por la API pública de NCBI (la página pedía cookies); el artículo no |
| Antuco | [Radio U. de Chile](https://radio.uchile.cl/2025/05/17/antuco-20-anos-de-una-tragedia-evitable/), [BioBío](https://www.biobiochile.cl/especial/antuco/), [tesis](https://repositorio.uchile.cl/bitstream/handle/2250/150512/Antuco-h%C3%A9roes-de-qu%C3%A9.pdf?sequence=1) | solo resultado de búsqueda |
