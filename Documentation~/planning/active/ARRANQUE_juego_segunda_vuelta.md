# Arranque: el juego, segunda vuelta (NoiseLab)

**Estado (23-dic, 0.14.26): hechos 1, 2, 3 (hora, estación y luna), 4 y 5. Quedan 6 y 7 (con los sentidos), el equipo inicial (con supervivencia) y 8, la ventana rectangular, aceptada como tanda propia después del guanaco. La distancia en el mapa, con interruptor, en la tanda de los sentidos.**

Escrito el 2026-12-23 con las respuestas de Claudio al wrapped «Un juego aparte», tras jugar la 0.14.25 en el S22 («Excelente, prueba exitosa! Está muy bien!»).

**Reparto aceptado (23-dic):** va antes que los animales. En esta tanda, 1 a 5 y, si cabe, 8. Los puntos 6 y 7 van con los sentidos; el equipo inicial, con supervivencia.

## Aceptado por Claudio
1. **Un mapa de lo andado:** añadir al mapa una vista de 1,2 km con el recorrido y la dirección del destino. Pide además **un selector de nivel de zoom** en el mapa.
2. **El juego en castellano:** inicio, partida y final (unas cincuenta frases, que él revisa). Las herramientas siguen en inglés.

## Pedido en sus notas (sin diseñar)
3. **Inicio:** elegir la hora, la estación (*Date*) y la fase de la luna. «Eventualmente», equipo y características iniciales: va con supervivencia.
4. **Partida, qué piso:** un texto con información de la celda que pisa el jugador.
5. **Partida, mirar («look at»):** un botón para elegir una celda del campo de visión y leer qué es.
6. **Partida, luz:** un botón pequeño que enciende y apaga una luz o antorcha.
7. **Partida, movimiento:** selector de sigilo, andar y correr.
8. **Sitio vertical:** pregunta si se puede ajustar en horizontal, para verlo más grande.

## Lo que se sabe de cada cosa (propuesta del agente, sin confirmar)
- **8:** la app ya gira y tiene disposición apaisada, pero la ventana es cuadrada: apaisada mide casi lo mismo (776 unidades de las 800 de alto), porque manda el lado corto del móvil. Para aprovechar la pantalla hace falta una **ventana rectangular**, con más terreno a la vista (en vertical, unas 64 × 100 celdas). `walkAcross` se usa como lado único en la ventana, el calor, el camino, el dibujo y la batería: es lo más grande de la lista. Opción barata: celdas al doble (32 a lo ancho), que ya existen como *Signs: large*.
- **4 y 5:** `WalkLines` y `NoiseLab.Read` ya tienen casi toda la información. Un solo renglón en lenguaje llano, no los números.
- **5, 6 y 7** se cruzan con los sentidos (`ARRANQUE_animales.md`): el campo de visión, la luz que te delata y el ruido al correr o ir con sigilo. La energía de andar y nadar ya existe (`BodyRule.Effort`); correr, no.
- **3:** `StartAdventure` fija la hora y saca la fecha y la luna del número de la aventura. Hay que guardar la elección en `gameLast`, para que *Again* siga siendo la misma partida.

## Registros del S22 (0.14.25)
`<anfitrión>/NoiseLab-outputs/2026-12-23/s22-0.14.25/`: dos partidas en *normal*. La 12 (valle): cinco destinos seguidos con el mismo cuerpo en 225 s, 2.015 pasos, cuerpo de 37,0 a 37,4 °C, fuerza mínima 65 %. Empezar, 0,85 y 1,12 s. Ninguna en *hard* y ninguna situación de peligro: sigue faltando reto.
