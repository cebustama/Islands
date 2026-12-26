# Arranque: las placas hacen el mundo (Fase K en NoiseLab)

Escrito el 2026-12-26. Pedido de Claudio, al contestar el one-pager «Placas antes que mapas»: «Yo definiría la sesión siguiente de Island a una que conecte las placas con la generación del mundo, se podría comprobar directamente mediante el mapa del inicio del juego en la pestaña de placas». Diseño **propuesto**, leído del código (0.14.41) y sin ejecutar; los números son puntos de partida. Tabla y orden aceptados: `PCG_Roadmap.md`, Fase K.

**Meta:** que la frase que ya enseña el mapa del inicio, «Placas: donde chocan se levantan las cordilleras» (`NoiseLab.HomeMap.cs`, `HomeLayerSays`), sea verdad. Hoy no lo es: el terreno no lee las placas.

## Para qué (Claudio, 26-dic)
«Me parece importante para introducir volcanes con calderas, cordilleras reales, archipielados, relieve en el fondo marino en fosas, etc y terremotos, que serían eventos muy inspirados en Chile y quiero que existan en el juego».

El modelo es Chile: una placa oceánica que se hunde bajo un continente da a la vez la fosa, la cordillera, los volcanes y los terremotos. **Ese borde es el primero que tiene que salir bien.**

| Lo que quiere | Cuándo |
| --- | --- |
| Cordilleras reales, fosas y archipiélagos de borde | esta sesión |
| Islas de punto caliente | PL-23 |
| Volcanes con caldera | PL-24, sobre los bordes de esta sesión |
| Terremotos | PL-25, con la pieza de sucesos de la sesión 4 (la cuesta viva) |

## Lo que hay hoy
- **Orden al revés:** `EnsurePlates` (`NoiseLab.cs`) llama continental a la placa que ya tiene más de la mitad de tierra. Lee `worldValues`, y su clave lleva `HeightKey()`.
- **Una sola puerta:** toda altura pasa por `CombineHeight(target, src, w, originY, step)`: la vista, sus márgenes, la referencia del mundo, el mar, los ríos y la erosión, y las ventanas de cerca. Si las placas entran ahí, llegan a todo, como `PolarSea`. Falta pasarle `originX`; `PolarSea` solo necesitaba la latitud.
- **`BorderKind`** no mira la corteza y usa la línea entre semillas en vez de la normal del borde en ese punto.
- **La rejilla de placas** es de 192 × 96 (unos 210 km por celda); la de los ríos, de 1024 × 512 (unos 39 km).

## Pasos
1. **Corteza antes que tierra.** Continental u oceánica por la semilla de la placa; las más grandes, con más probabilidad de ser oceánicas. `EnsurePlates` deja de leer las alturas: sin esto hay un círculo (placas → alturas → placas).
2. **Tierra a partir de la corteza.** La base de `C` sube en la corteza continental y baja en la oceánica. El ruido de continentes sigue dando la costa irregular, y una placa continental también lleva mar: la costa no debe calcar el borde (así hay costas tranquilas, como la atlántica).
3. **Relieve de los bordes,** con la tabla de la Fase K: un campo con la distancia al borde, su tipo, la corteza de cada lado y la velocidad con que chocan. La normal, la del borde en ese punto. El ruido de picos rompe la cordillera, para que no sea un muro. El campo se guarda (distancia, tipo, corteza y velocidad en cada punto): volcanes y terremotos lo leerán después.
4. **Un mando, «Placas»,** de 0 a 1, en la pestaña «Mundo» del inicio (`Knobs`, `NoiseLab.World.cs`) y en las herramientas. **0 = los mismos bits que hoy.** Entra en `HeightKey`, en el código del mapa y en lo que recuerda el dispositivo.
5. **El mapa del inicio lo enseña:** en «Relieve», los bordes de placa encima, finos y con los colores de la capa «Placas», para ver las dos cosas a la vez.

**Si no cabe:** caen las dorsales y el paso 5, nunca las pruebas, la cordillera ni la fosa. Si el 2 se resiste, se cierra con el 1 y el 3 sobre los continentes de hoy, y se dice.

## Trampas
- El campo tiene que ser **suave entre celdas** (interpolación cúbica, no lineal): si no, a pie se ven pliegues rectos cada 39 km.
- El planeta se cierra de este a oeste: distancia y normal, con `WrapX`.
- El nivel del mar es un porcentaje: subir cordilleras no cambia cuánta agua hay, pero sí dónde. El mando «Continentes» se cruza con el paso 2; hay que mirar los dos extremos.
- Con «Placas» por encima de 0 cambian los lugares, las historias y el sitio elegido de una semilla ya jugada.

## Hecho cuando
- **A ojo (Claudio):** inicio, pasar de «Placas» a «Relieve» en la misma semilla; las cordilleras siguen los bordes rojos, y frente a una costa como la de Chile hay fosa. Hay que comprobar que «Relieve» enseña el fondo del mar; si no, se le añade. Con el mando a 0 y a 1.
- **Con número:** en 20 semillas, qué parte del 5 % de tierra más alta cae a menos de 300 km de un choque con corteza continental, con el mando a 0 y a 1, y comparado con la parte de toda la tierra que ocupa esa franja (lo que saldría por azar).
- **Con el mando a 0:** 0 valores distintos de los de hoy. Placas y alturas hechas dos veces, 0 distintas. Burst sí y no, 0 distintas. El mismo punto, igual en la vista y en la ventana de cerca. Sin costura en el meridiano de unión.
- Suite, *Run all tests*, pantallas y batería, como siempre; tiempo de hacer el mundo en el editor y en el S22.

## Decisiones (valen las propuestas si Claudio no dice otra cosa)
- **D-PLACAS-1:** de fábrica, el mando empieza a 0 hasta que Claudio compare; después se decide el valor.
- **D-PLACAS-2:** la rejilla del campo es la de los ríos (39 km), no la de 210 km.

## Fuera
Punto caliente (PL-23, la tanda siguiente de esta línea), edad de cada borde y duración del choque, volcanes (PL-24), terremotos (PL-25), corrientes que siguen el fondo del mar (PL-19, punto 2) y `Runtime/`.
