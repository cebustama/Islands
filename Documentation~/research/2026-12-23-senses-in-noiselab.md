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
- **Sin medir en el S22** el coste de la vista ni el de los animales.
- La piedra parece demasiado segura; el cazador solo lanza a lo que ve, casi siempre desprevenido.
- Entre una dificultad y otra, los animales no cambian: pregunta abierta para Claudio.
- De noche y sin luna, fuera del círculo propio casi todo es negro.
