# Leer una cuesta (NoiseLab 0.14.37)

Notas de Claudio tras jugar la 0.14.36 en una cuesta (2026-12-26): «Cuesta entender dónde está empinada y en qué dirección, y por lo tanto me es imposible subir "manualmente"». Pidió que el jugador pudiera leer el suelo y preguntó cómo se forma la ruta.

## Por qué no se entendía
- El signo de «empinado» era **siempre la misma raya**, subiera el terreno hacia donde subiera. Decía que era difícil, no hacia dónde.
- Resbalar movía al caminante dos celdas de golpe, sin nada entre medias.

## Cómo se forma la ruta
Busca el camino más rápido celda a celda dentro de la ventana, con el tiempo de cada paso según la pendiente y el suelo, y se rehace en cada paso. Un paso en el que resbalarías cuenta 30 s más. Por eso sube en diagonal: la misma subida se reparte en 1,41 veces más distancia. De frente se resbala desde una pendiente de 0,18; en diagonal, solo si el terreno pasa de 0,255.

## Qué hacen los mapas
Leído en resúmenes de búsqueda, no en los originales.
- **Hachuras de Lehmann (1799):** trazos en la línea de máxima pendiente, más gruesos cuanto más empinado; lo llano queda en blanco ([Wikipedia](https://en.wikipedia.org/wiki/Hachure_map)).
- **Orientación y pendiente juntas:** pocas clases de pendiente, y gris para lo llano ([Esri](https://www.esri.com/arcgis-blog/products/imagery/imagery/new-aspect-slope-raster-function-now-available)).

| Manera | A favor | En contra | Decisión |
| --- | --- | --- | --- |
| Sombrear cada baldosa según su orientación | no añade signos | de noche no se ve, y no dice si resbalas | solo la luz que ya había |
| Puntas que miran cuesta abajo | dirección y fuerza en un signo | llena el suelo | sí, en una celda de cada dos |
| Vista «Relieve», con colores por pendiente | se lee de un vistazo | tapa el paisaje | sí, opcional |
| Decir qué pasos resbalan | es la pregunta exacta del jugador | solo vale para donde estás | sí: marco y cruceta en rojo |

## Qué se hizo
- **En Mixta:** puntas dobles hacia abajo donde se resbala; lo demás, limpio.
- **Relieve** (botón de la vista): sin color, llano; ocre, sube; naranja, resbalas de frente; rojo, también en diagonal.
- **Marco del caminante y cruceta:** en rojo, los lados por los que resbalarías. Con el palo en la mano no hay ninguno. El texto dice por dónde se sube («sube por el este o el suroeste»).
- **Resbalón** a la vista: la figura baja, levanta polvo y deja dos surcos.
- **Ruta en zigzag:** el texto lo dice mientras se anda.

## Coste
Todo se calcula por celda al redibujar la ventana, con la pendiente que ya había; el polvo son 26 rectángulos durante el resbalón. No medido en el S22.
Capas del mapa del inicio, en el PC: 13–280 ms cada una; una vez, 1,4 s, la primera a 313 km. Mundo con el mar al 0–3 %: 5,8–6,5 s en rehacerse; con el 71 %, 0,1 s con lo ya calculado.

## Piedras que ruedan (para su tanda)
No encontré un ángulo único desde el que rueda una piedra: depende de la forma y del suelo ([Rocscience](https://rocscience.com/help/rocfall/documentation/slope/materials/reference-tables/dynamic-friction-and-rolling-friction-coefficients-table), tabla dudosa; [estudio sobre la forma](https://www.mdpi.com/2076-3417/13/20/11351/html)). Nuestras cuestas (0,18–0,36) son suaves para eso: sería expresivo, no realista.
