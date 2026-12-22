# Telemetría de partidas y modo Aventura mínimo

2026-12-22, NoiseLab 0.14.17. Pedido por Claudio como urgente tras probar la 0.14.16 en el S22. Código: `NoiseLab.Trace.cs` (el registro), `NoiseLab.Adventure.cs` (la aventura), y cambios en `Body`, `Heat`, `Exposure`, `Walk` y `Battery`.

## Decisiones

- **De Claudio (22-dic):** se aparece en cualquier tierra habitable; ahogarse avisa unos segundos antes de matar; el mundo corre ×10.
- **Del agente:** el registro viene encendido; el fuego calienta 25 °C a un metro en vez de 60; flotar cuesta 2,0 MET en vez de 2,5; 130 s de cuerpo para ahogarse (6,5 s en pantalla).

## La telemetría

- **Un archivo por partida**, una línea JSON por suceso, entregada al sistema en el momento. Editor: `NoiseLab-outputs/partidas/`; S22: `…/files/NoiseLab-outputs/partidas/`, se saca por adb. En una batería, junto a sus fotos. No sale del aparato.
- **Cada línea** lleva segundos reales y del mundo, hora, día, celda, suelo, hondura, corriente, el cuerpo entero y **el calor por partes**: aire + sol + nieve + fuego + viento + agua = lo que da el sitio; + mojado + esfuerzo = lo que se siente.
- **Sucesos:** `start`, `tap`, `step`, `stand` (uno de cada cinco, y siempre si la corriente arrastra), `arrived`, `goal dropped`, `blocked`, `spent`, `recovered`, `state`, `rest`, `rest ends`, `sleep`, `sleep ends`, `source`, `put out`, `control`, `map`, `moved`, `mark`, `woken`, `left`, `death`, `end`. Lo que termina algo dice por qué.
- **Botones:** *Log* (encendido de fábrica) y *Mark* (señala el momento raro).
- **Leerla:** `python partida.py <archivo o carpeta>` da un resumen y una gráfica SVG; `--igual A B` compara dos pasadas de una batería.
- Ideas tomadas de ALWTTT (`DevRunTelemetryLogger`) y Bird Boxing (`FightTelemetry`): JSON por líneas, formato numerado, un fallo del registro no rompe la partida. Aquella escribe al acabar; esta, al momento. No se copió código.

| Opción | A favor | En contra |
| --- | --- | --- |
| Un registro al acabar la partida (ALWTTT) | un solo objeto, fácil de tabular | si la app se cierra, se pierde |
| Guardar todas las fotos | se ve todo | no dice por qué, y pesa |
| **Una línea por suceso (elegida)** | sobrevive a un cierre; se compara línea a línea | hay que leerla con un guion |

## Los tres fallos de la 0.14.16

| Fallo | Causa | Ahora |
| --- | --- | --- |
| En agua fría no volvía la energía | flotar + tiritar = 3,5 MET, más que los 3,3 sostenibles | 3,0 MET: se vuelve a nadar a los 500 s del cuerpo en agua de 11 y 14 °C (10 s en pantalla), 280 s a 18 °C, 120 s a 24 °C |
| El objetivo seguía puesto | agotado, el paseo esperaba y volvía a agotarse | agotarse lo borra; un toque sobre uno mismo (a dos celdas o menos) para |
| *Rest* junto al fuego hasta el desmayo | no paraba por calor, y el fuego daba 60 °C a un metro | para a medio grado de 37 °C si se sigue alejando, y dice por qué; el fuego da +17 °C en la celda de al lado y +4 a dos (antes +42 y +11); mando *Fire heat* |
| Inconsciente, sin salida | — | botón *Wake up*; en la aventura es la muerte |

**El tamaño del fuego es un cálculo nuestro**, no una medida: una fogata de unos 30 kW que irradia cerca de un tercio da unos 0,7 kW/m² a un metro, algo menos que un sol vertical (1 kW/m²). En esta escala el sol vertical son 12 °C sobre el suelo; a quien mira al fuego le da de frente, y por eso 25. La búsqueda no encontró ninguna medida de una fogata a 1 y 2 m.

## La aventura

- *Adventure* pone el cuerpo nuevo, las 8:00, un día y una luna al azar y el mundo a ×10. El lugar, el día y la luna salen de la semilla del mapa y del número de aventura: el mismo número repite el comienzo.
- **Habitable:** en la rejilla del planeta (39 km), tierra seca con media del día entre 6 y 26 °C; después se hace la ventana y se exige que el cuerpo mantenga solo su calor en esa celda. No promete nada sobre la noche.
- **Muertes:** frío (< 28 °C), calor (> 42 °C) y ahogarse: energía a 0 donde no se hace pie. Agotado en el agua no se flota; solo salva la corriente, si lleva a donde se toca fondo.
- **Al final:** la causa, qué quitó o dio más calor, un consejo, el tiempo vivido y los metros, y «otro lugar», «el mismo» o «salir».

## Medido (PC, editor)

- Suite 415/415 (línea de comandos) y *Run all tests* de las 19:37: calor, C# contra Burst 0 de 4.096; puerta 0 de 4.096; las partes suman lo sentido con un error de 3·10⁻⁶ °C.
- **Dos pasadas de la batería `telemetria`:** los mismos sucesos en los ocho archivos. **Con y sin registro:** 96 fotos del cruce del río, 0 distintas.
- **Coste:** 39 µs y 314 bytes por línea en caliente; de 100 a 460 µs de media en partidas cortas. Un paso, 4,5 ms de mediana (2,1 en la 0.14.9, en otra ventana y sin cuerpo ni calor: no son comparables).
- **Comienzos:** 200 aventuras, 200 lugares distintos, 5,5 celdas del planeta miradas en cada una. Las tres primeras encontraron sitio en una ventana, en 0,24 a 1,0 s.

## Límites

- Los comienzos solo se comprobaron en tres aventuras con ventana real; las 200 son de la rejilla.
- El consejo final mira solo el último instante, no la partida entera.
- *Fire* es gratis e infinito: en la aventura quita casi todo el peligro del frío.
- El tiempo solo corre al hacer algo: quien no toca nada no muere.

## Fuentes

| Dato | Fuente | Cómo se leyó |
| --- | --- | --- |
| Unos 130 s del hundimiento al paro cardiaco | [Physiological Society](https://www.physoc.org/?p=81700) (Golden y Tipton) | solo resultado de búsqueda |
| En agua fría el nadador falla entre 10 y 40 min | [PMC8928428](https://pmc.ncbi.nlm.nih.gov/articles/PMC8928428), [BoatUS](https://boatus.geico.com/expert-advice/expert-advice-archive/2023/february/the-crippling-effects-of-cold-water-immersion) | solo resultado de búsqueda; no usado en la regla |
| Fuegos de 0,4 a 200 kW, radiación medida | [NIST TN 1926](https://nvlpubs.nist.gov/nistpubs/TechnicalNotes/NIST.TN.1926.pdf) | solo resultado de búsqueda; por leer si se quiere afinar el fuego |

Wrapped con preguntas: «Ya puedes morir», https://claude.ai/artifact/J2uZrf21tqQSRChA9UWjXc (`2026-12-22_telemetria-y-aventura_wrapped/`).

## Respuestas de Claudio (22-dic, wrapped «Ya puedes morir»)

**Aceptadas** (las dos las había propuesto él antes):
- **Un destino visible en cada aventura, antes de supervivencia.** Sus ideas: «sobrevive X días», «encuentra X (un objeto)» con un marcador en pantalla que guíe en su dirección «para obligar al jugador a viajar», o ir de un punto A a un punto B.
- **Fuego que cuesta**, en la sesión de supervivencia. Lo más sencillo, una fogata al día; o, «para conectar con el mundo», necesitar madera, lo que pide **inventario y objetos como entidades**.

**«Me gusta»** a la muerte por frío, el final y el fuego nuevo. Con ideas:
- **Frío ajustable**, con factores que cambien la velocidad: ropa que abrigue, «incluso llegando a anular completamente el daño por frío».
- **Final:** texto con colores y ayudas al tocar una palabra (*the air*: cómo afecta; *fire*: cómo se hace uno).
- **Cuenta atrás al ahogarse:** poder usar objetos y hacer acciones mientras corre (comida, poción…), para recuperar energía y salvarse.
- **Comienzos opcionales:** costa de río, lago o mar; cima; cueva; valle. «Sería interesante tener cierto control expresivo respecto a este momento.»
- Que quieto no se muera: «esto se balanceará con hambre y sed».

### ¿Cuánto tarda de verdad en matar el frío?

| Caso | Hasta 30 °C de cuerpo |
| --- | --- |
| Tikuisis 1995: desnudo, quieto, −10 °C, viento de 1 km/h | 4,1 h |
| Tikuisis 1995: dos capas holgadas, quieto, −10 °C, viento de 5 km/h | más de 24 h |
| **NoiseLab 0.14.17:** ropa ligera, caminando, siente de −8 a −10 °C | **69 min** |

Vamos unas 4 veces más rápido que un modelo de una persona **desnuda y quieta**; con ropa y caminando, la distancia es mayor. La comparación no es exacta: su −10 °C es aire, el nuestro es sensación, y el propio autor llama especulativas a sus predicciones. **Causa probable:** `BodyRule.Cools` (0,35 °C por hora y grado) se ajustó con agua fría y se usa igual en el aire; el agua ya entra además como grados de menos en lo que se siente.

**Propuesta, sin construir:** una velocidad para el aire y otra para el agua, un mando para el frío y un número de abrigo (0 = desnudo; alto = el frío no hace daño) que después lleve la ropa. Decidir con pruebas si queda real o expresivo.

Fuente: [Predicting survival time for cold exposure](https://pubmed.ncbi.nlm.nih.gov/8530210/) (Tikuisis, 1995; [DOI](https://link.springer.com/doi/10.1007/BF01212587)). Leída **solo como resumen del buscador**; falta el artículo entero.
