# Resbalar al bajar y cosas que ruedan (NoiseLab 0.14.39)

Sesión 1 de la ruta aceptada el 2026-12-26. Lo pidió Claudio al jugar la 0.14.37 y la 0.14.38. Sigue a `2026-12-26-reading-a-slope.md`.

## Lo que ya existe
- **Línea de energía** (Heim, 1932; «Fahrböschung»): se traza una recta desde donde sale la piedra con una pendiente fija, que hace de rozamiento; la piedra se para donde la recta corta el suelo. La altura entre la recta y el suelo es la energía que le queda. Es una fórmula cerrada, sin simular el movimiento.
- La pendiente de esa recta, en desprendimientos reales: **23–27°** en un estudio de los terremotos de Christchurch, es decir, 0,42–0,51 de altura por metro.
- **Rozamiento de rodadura** en simuladores: 0,5 como valor habitual; 0,45–0,65 para tierra con hierba, en una tabla cuyas columnas no quedan claras.

**En la Tierra, en nuestras cuestas (0,18–0,36) no rodaría casi nada.** Lo nuestro es expresivo, a propósito: 0,14.

| Fuente | Cómo se leyó |
| --- | --- |
| [Póster EGU26-19539](https://presentations.copernicus.org/EGU26/EGU26-19539_supplement.pdf), línea de energía y ángulo de sombra | resumen de búsqueda |
| [Landslides 2023, s10346-023-02199-0](https://link.springer.com/article/10.1007/s10346-023-02199-0) | solo apareció en la búsqueda; sin abrir |
| [Rocscience, tabla de rozamientos](https://rocscience.com/help/rocfall/documentation/slope/materials/reference-tables/dynamic-friction-and-rolling-friction-coefficients-table) | resumen de búsqueda |
| Heim (1932); Evans y Hungr (1993) | sin leer: citados por otros |

El resumen no dice qué estudio da cada ángulo: el 23–27° está sin comprobar en el original.

## Medido antes de programar
Editor, sin palo: seis comienzos «cuesta» y tres «valle», ventanas de 64 × 64 celdas.

| Ladera | Pasos de bajada que resbalarían | Celdas sin otra bajada |
| --- | --- | --- |
| cuesta 0 | 60 % | 27 % |
| cuesta 1 | 38 % | 1 % |
| cuesta 2 | 49 % | 0 % |
| cuesta 3 | 13 % | 0 % |
| cuesta 4 | 75 % | 4 % |
| cuesta 5 | 19 % | 0 % |
| los tres valles | 0 % | 0 % |

**Lectura:** la regla solo pesa en las cuestas, y ahí casi siempre queda una bajada en diagonal que sostiene. No obliga a ir en Sigilo por todo el mundo.

**Cuánto rueda una piedra:** con 0,10, 0,14 o 0,18 por metro la mitad de las que paran a la vista ruedan 1–17 celdas. En cuatro de las seis laderas, la mayoría sale de la ventana: las cifras se quedan cortas. En los valles no rueda ninguna con 0,14.

## Decidido
| Manera | A favor | En contra | Decisión |
| --- | --- | --- | --- |
| Simular velocidad y tiempo | más real | hay que elegir paso de tiempo; más caro | no |
| Bajar con `SlipDown`, como la caída | ya estaba | se para en seco donde se suaviza: sin inercia | no |
| Línea de energía, celda a celda | cerrada, la inercia sale sola | una cifra nuestra | **sí** |

- **La energía son metros de altura:** suma lo que baja, resta 0,14 por metro recorrido, con tope de 1 m (4,4 m/s). Donde nada cae lo bastante, sigue recto con lo que le queda. Una planta le quita 0,5 m; a la roca, 0,2. Se para contra un tronco, una roca grande o un animal, y acaba en el agua o en un fuego. Tope de 80 celdas.
- **Nada ocurre antes de verse:** el camino se sabe al lanzar, pero cada celda suena, espanta y mira si hay un animal cuando la piedra pasa por ella. No gasta tiempo del mundo ni detiene a quien la lanzó.
- **Suena cada cuatro celdas** a la mitad de lo que suena al caer. Quien no sabe de ti mira hacia ahí. Un animal en medio huye, sin daño.
- **Resbalar, por causa:** subir sin palo; bajar andando sin palo (en Sigilo, no); correr, siempre. El palo sostiene al subir y al bajar andando.
- **La ruta automática va con cuidado:** si un paso resbala tal como vas, lo da andando o en Sigilo, lo que sostenga, y cuenta ese tiempo.
- **La roca:** 20 kg, en suelo de roca o junto a una roca enorme. Ocupa las dos manos (sin palo, sin antorcha, sin correr), cada paso tarda la mitad más y se arroja a 2,5 m, 4 como mucho. Nadando se pierde. Números nuestros.
- **Lo que cae también cuenta:** un palo o bosta lanzados a una fogata la avivan; lo que cae o rueda calla ranas y apaga luciérnagas.
- **El surco** baja a la quinta parte en una hora del mundo y ahí se queda.

## Medido al terminar
- **Batería `rodar`, doce casos:** sin palo resbala al subir y al bajar; con palo o en Sigilo, no; corriendo resbala siempre, con palo también. El palo arrojado aviva la fogata.
- **Siempre el mismo final:** 693 piedras, desde dos ventanas separadas diez celdas, en seis laderas: ninguna acaba en otra celda. Lo comprueba `hill.trigger` con `check`. *Run all tests* llama a la misma prueba (`RollCheck`), pero en su ventana el suelo es llano y no rueda nada (0 de 0): ahí no garantiza nada.
- **Ruta automática cuesta abajo, sin palo:** cuatro laderas, 20–26 pasos, ningún resbalón; en la más dura, 11 con cuidado. Buscar el camino: 0,6–3,9 ms en el PC.
- **Rodar:** 340 caminos en 0,2–20 ms en el PC, es decir, menos de 0,1 ms por piedra. La estela son hasta siete rectángulos por fotograma. **Sin medir en el S22.**
- **Trampa encontrada:** la primera pasada de `RollCheck` daba 250 de 250 distintas. No era la regla: `StoryCheck` deja la ventana en otro sitio, y hay que rehacerla antes de comparar.

Wrapped: «Lo que rueda», https://claude.ai/artifact/X4D5QGWTJQaxd2SQxfVFU3 (`2026-12-26_lo-que-rueda_wrapped/`).
