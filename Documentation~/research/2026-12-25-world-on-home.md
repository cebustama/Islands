# El mundo, desde la pantalla de inicio (NoiseLab 0.14.36)

Pedido por Claudio el 2026-12-25, tras enseñar la app a otra persona: el apartado de herramientas es demasiado complejo para mostrar la experiencia que importa, que es **crear un mundo, elegir un punto y explorarlo**. Propuso un apartado plegable bajo el mapa, con pocos mandos (unos cinco) ordenados por cuánto cambian el mundo. Las herramientas se quedan.

## Medida: cuánto cambia el planeta cada mando
Planeta del inicio (32 vistas), mapa de prueba, un mando cada vez. PC, 2026-12-25. «Costa»: parte del mapa que pasa de mar a tierra o al revés. «Tierra repintada»: parte de la tierra común que cambia claramente de color.

| Mando | Valores probados | Costa | Tierra repintada | Dónde quedó |
| --- | --- | --- | --- | --- |
| Semilla | 1, 2, 2026 | 32–41 % | 74–80 % | Mundo, 1.º |
| Tamaño de los continentes (frecuencia de Continent) | 0,08 / 0,3 / 0,6 | 32–37 % | 71–80 % | Mundo, 2.º |
| Nivel del mar (Water %) | 40 / 55 / 85 | 13–20 % | 39–51 % | Mundo, 3.º |
| Temperatura (Base) | 0,55 / 0,7 / 0,95 | 1–2 % | 43–75 % | Mundo, 4.º |
| Tiempo (Age) | 0 / 0,5 | 2–4 % | 24–45 % | Mundo, 5.º |
| Humedad (Moisture noise) | 0 / 0,8 | 2–4 % | 40–67 % | Más clima |
| Polos (Latitude) | 0,15 / 0,85 | 1–2 % | 47–49 % | Más clima |
| Frío de la altura (Altitude) | 0 | 1 % | 64 % | fuera: se parece a Temperatura |
| Franjas de lluvia | 0 / 1 | 2 % | 29–58 % | fuera: se parece a Humedad |
| Sea rise | 0 / 0,15 | 5–7 % | 10–15 % | fuera: solo sube |
| Dirección y fuerza del viento, humedad de la costa, aridez | extremos | 0–2 % | 8–17 % | fuera: apenas se notan |

El tamaño de los continentes no estaba en la lista de Claudio: entró por la medida. Tiempo va antes que Humedad, aunque repinta algo menos, porque él lo pidió y porque cambia el relieve que se camina, cosa que esta medida no ve.

## Decisiones
- **Al abrir «Mundo», sus mandos ocupan el sitio de Comienzo, Dificultad y Hora**, y Jugar se queda. No caben las dos cosas a la vez en vertical, y son dos momentos: primero el mundo, después la partida.
- **Son los mismos campos que los de las herramientas**: lo que se crea en el inicio es lo que se ve allí.
- **Se rehace al soltar**, con el aviso «Haciendo el mundo…». Va en el hilo principal.
- **Los valores se dicen en palabras** («islas», «viejo»), menos el agua y la temperatura. La temperatura es la media de la tierra firme, por área.
- **El móvil recuerda el mundo** hasta que una build traiga otro mapa de prueba. «Original» vuelve al de la app.
- **«La misma» solo aparece si el mundo es el de la última partida**; antes solo miraba la semilla.

## Lo que encontró la prueba en mundos extremos
- En un planeta casi helado, la partida empezaba en el mar: ningún sitio pasaba el mínimo de 6 °C. Ahora busca el sitio menos duro y lo dice. Solo actúa donde antes no se encontraba nada, así que las aventuras de siempre empiezan donde empezaban.
- En un mundo sin tierra, la partida no empieza y el inicio lo explica. El mando del mar llega al 85 %.
- Los puntos blancos en mares helados no son un error: son islotes de una meseta hundida. Salen también en templado, con otro color.

## Coste
En el PC, entre 0,7 y 4,8 s por cambio; lo normal, 2 o 3. Lo caro es la erosión. **En el S22, sin medir**: la app escribe `World made in … ms` en el registro. Si pesa, la salida es enseñar primero el planeta sin erosión y afinarlo después.
