# Los sentidos, el guanaco y la piedra, ya en NoiseLab (PL-14, 0.14.27)

Fecha: 2026-12-23. Sigue a [`2026-12-22-senses-and-behaviour.md`](2026-12-22-senses-and-behaviour.md) (la regla) y a [`2026-12-23-senses-view-and-guanaco.md`](2026-12-23-senses-view-and-guanaco.md) (la vista, la dieta y la piedra), donde están las fuentes. Aquí, lo que se resolvió al programarlo y lo que se midió. Sin fuentes nuevas.

## 1. Dos cosas que faltaba resolver

**Dos relojes.** El sol, el frío y la marea pueden ir a ×10; los animales, no: viven por los segundos de quien camina. Mientras algo huye a la vista del juego, el mundo también va a ×1 (`WorldFast`). La alternativa, todo a ×10, hace que un guanaco cruce la ventana en un paso.

**Viento tierra adentro.** La brisa solo existe en la costa, y sin viento el olfato no decide nada. Se suman 3 m/s que giran cada día. **Es un invento nuestro**, sin medida detrás.

## 2. Cómo quedó
- **Vista:** una línea por celda que se apaga (la opción elegida en la nota anterior), en Burst.
- **Manadas:** por baldosa, con la semilla; una de cada tres, donde no pasa de 22 °C y a 34 celdas o más. En «guanaco», una manada a 38–62 celdas.
- **Huida con inercia:** quien ya huye necesita menos motivo para seguir (`KeepsFleeing`). Sin eso, una manada cambió 127 veces entre huir y vigilar en una prueba.
- **Piedra:** tres; 10 m, seguras a menos de 6; aturden 5 s.

## 3. Medido (PC, editor, *Run all tests* de las 17:22)
| Qué | Resultado |
| --- | --- |
| Vista, C# contra Burst | 0 de 4.096 celdas distintas |
| Líneas iguales de ida y de vuelta | 2.000 de 2.000 |
| Los mismos dos minutos vividos dos veces | iguales |
| Coste de la vista | 0,31 ms (mediana de 9, con copias) |
| Coste de los animales | 0,04 ms por segundo suyo (mediana); 7,76 ms el peor |

| Un guanaco… | Metros |
| --- | --- |
| oye andar en pradera / matorral / bosque / quila | 9 / 27 / 43 / 68 |
| lo mismo, a dos metros de un río | 1 / 3 / 4 / 6 |
| ve en pradera, de día: corriendo / andando / en sigilo / quieto | 120 / 75 / 28 / 26 |

Batería `sentidos` (10 pruebas, `2026-12-23_el-guanaco-y-la-piedra_wrapped/battery.json`): el cazador automático tocó un guanaco en 4 de 7 cacerías (39 a 66 pasos); no lo logró en cumbre, costa ni bosque, en 90 turnos. Las nueve piedras lanzadas dieron.

## 4. Límites
- El coste en el S22 se midió después: §5.
- La piedra parece demasiado segura; el cazador solo lanza a lo que ve, casi siempre desprevenido.
- Entre una dificultad y otra, los animales no cambian. Claudio aceptó que cambien (§6), sin hacer.
- De noche y sin luna, fuera del círculo propio casi todo es negro.

## 5. En el S22, jugada por Claudio (23-dic, 18:21 a 18:25)
Ficha de «Pendientes por probar»: **bien**, sus siete pasos. Datos en `<anfitrión>/NoiseLab-outputs/2026-12-23/s22-0.14.27/` (tres partidas, informe, imagen y logcat).

**Coste** (*Run all tests*, 23,2 s): vista, 0,17 ms (mediana de 9); animales, 0,01 ms por segundo suyo (mediana) y 0,03 el peor; paso al caminar, 3,3 ms de mediana y 100,9 el más lento, con dos baldosas nuevas. Sentidos: 0 de 4.096 celdas distintas, 2.000 líneas iguales de ida y vuelta, dos vidas iguales.

**La caza** (aventura 16, valle, normal, 112 pasos, todo en Sigilo desde el quinto toque):
- Se acercó hasta 6,4 y 7,6 m y **acertó las dos piedras** que lanzó. Con las nueve de la batería, 11 de 11.
- **No llegó a tocar a ninguno.** Aturden 5 s, y un paso en Sigilo por ese matorral cuesta de 4,8 a 6 s: el guanaco despertó tras el primer paso y huyó en el primero o en el segundo. Tras un acierto a más de un par de celdas, en Sigilo no se llega.
- El cazador automático no lo mostró porque **pasa a Correr en cuanto el animal queda aturdido** (`NoiseLab.Hunt.cs:123`). El juego no se lo dice a quien juega.
- Lo descubrieron 15 veces, siempre por la vista y siempre en Sigilo, entre 3,8 y 12,5 m. La manada vuelve a pastar en pocos segundos suyos.

**Las otras dos** (17 y 18, bosque de noche, con antorcha): 68 y 15 pasos, sin ningún suceso con animales en el registro. Ninguna de las tres registra un cambio a Correr; la nota sobre correr del wrapped no se puede cruzar con una partida. Las tres acabaron en «Salir».

## 6. Respuestas de Claudio al wrapped (23-dic)
**Decisiones, las tres aceptadas:** la distancia viene encendida; la dificultad cambia a los animales; supervivencia es lo siguiente.

**Le gusta:** lo que no se ve, los anillos, sigilo/andar/correr, la antorcha y las frases («Todo ok»). **«No se nota»:** la piedra.

**Lo que pide, con sus palabras:**
1. **Piedra:** «Al seleccionar el modo piedra, habría que mostrar el rango, si no, es muy difícil saber exactamente desde dónde lanzarla».
2. **Más cerca:** «las celdas son tan pequeñas que no le doy a la que quiero. Sería posible un modo más cerca? Mismo mapa y "nivel" de representación, simplemente que se vea más grande el personaje y las celdas».
3. **Cruceta:** «una cruceta con diagonales en el móvil para poder decidir uno a uno los pasos de manera exacta».
4. **Paso:** «yo juntaría las 3 opciones en un solo botón que vaya cambiando cada vez que se aprieta y pase de Sigilo a Andar a Correr y de vuelta».
5. **Ruido:** «Al correr, podría también mostrarse hasta dónde llega el ruido, así podemos comparar con la versión anterior caminando o con sigilo».
6. **Anillos:** «Podría ser toggleable cada capa de sentidos».

## 7. Los mandos de la caza (0.14.28)

- **Zoom:** se amplía el centro del dibujo ya hecho; la ventana de cálculo no cambia. La misma caza a ×1, ×2 y ×4 da los mismos 48 pasos y los mismos dos aciertos.
- **Por qué no tocaba a ninguno:** el aviso de correr existía, pero se borraba al primer paso; además, lanzar gastaba uno de los cinco segundos de aturdimiento. En la batería, seguir en Sigilo da tres aciertos y ningún guanaco; correr, uno en 48 pasos.
- **Ruido en matorral:** se oye a 5 m en sigilo, 17 andando y 54 corriendo (capturas, en difícil).
- **Dificultad:** certeza ×0,7 / 1 / 1,4; temen a 34 / 42 / 52 m; aturdidos 8 / 5 / 3,5 s. Números nuestros. Una caza por nivel: 62 pasos, 66 y sin lograrlo en 89.
- **Sus partidas:** las 15 veces que lo notaron en el S22 (0.14.27) fue por la vista. De ahí la propuesta de dibujar hasta dónde te ven.
- Wrapped: https://claude.ai/artifact/TswC3M8TyyWwPnxqp6fwAN. Batería: `2026-12-23_las-manos-de-la-caza_wrapped/battery.json`.
