# Arranque · El sol cruza el cielo y las sombras se mueven

Pedido por Claudio el 2026-12-26: «habría que planificar una sesión para implementar el paso del sol por el cielo y el movimiento de las sombras a través de las horas del día». Es planificación, no autoridad. Nada está programado.

**Por qué importa en el juego:** hoy el calor se combate con la copa de un árbol, el agua o esperando. Con sombras que se mueven, buscar sombra pasa a ser una decisión que cambia con la hora: la cara sur de una ladera, el lado de una roca grande, el fondo de una quebrada.

## Lo que ya hay
- El sol tiene posición por hora, fecha y latitud (`SunHere`), y la luz de una ladera cambia con él.
- El calor lo usa: `HeatRule.Sun` según la pendiente y la hora; una copa deja pasar el 25 % y un alero, nada (`HeatRule.Sky`).
- La vista ya calcula qué tapa el terreno desde un punto (`viewShade`).

## Lo que falta
1. **Sombra proyectada** por el relieve, las copas, las rocas grandes y los aleros.
2. **La misma sombra para las dos cosas:** la que se ve es la que enfría. Entra en `HeatRule.Sky` y no en una regla aparte.
3. **Que se note el paso del tiempo:** largas y tibias por la mañana y la tarde, cortas a mediodía.
4. Al planear una ruta con calor, quizá preferir la sombra. Por decidir.

## Antes de programar (regla de investigación)
- **Leer:** mapas de horizonte (ángulo del horizonte en unas direcciones fijas, guardado por baldosa) frente a barrer la altura en la dirección del sol cada vez. El barrido por filas es paralelo y de una pasada.
- **Números reales:** cuánto baja la temperatura sentida a la sombra; Chile primero (Atacama, valle central). Lo que hay hoy, `SunMost` = 12 °C, es nuestro.
- **Coste:** ventana de 64 celdas más un margen (con el sol a 10°, un árbol de 15 m da 85 m de sombra: unas 70 celdas). Burst, por filas; rehacer solo cuando el sol se mueva lo bastante. Medir en el PC y en el S22 antes de elegir.
- **Aspecto:** dos o tres maneras en un prototipo, para que Claudio elija. En el ×2 cada celda es grande: borde duro por celda o degradado.

## Decisiones para Claudio (cuando toque)
| # | Pregunta | Propuesta |
| --- | --- | --- |
| D-SOL-1 | ¿Cuándo? | después de las placas y antes de la cuesta viva, o junto al cuerpo (hambre, sed), donde el calor pesa más. Propuesta: **con el cuerpo** |
| D-SOL-2 | ¿La luna da sombra? | no en la primera versión |
| D-SOL-3 | ¿Sombra de las nubes? | no: no hay tiempo atmosférico al caminar |

## Hecho cuando
- La sombra de un árbol gira en un día adelantado, y a la misma hora y sitio es siempre la misma.
- `Heat` muestra más fresca la celda en sombra, y la sombra dibujada y la de la regla son las mismas en toda la ventana (0 distintas).
- Fila «Sun» de `reference/systems-matrix.md` escrita antes de empezar.
- Coste medido en el S22.
