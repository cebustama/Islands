# Rastros, agua y encontrar al guanaco (NoiseLab 0.14.29)

Fecha: 2026-12-24. Pedido por Claudio tras jugar la 0.14.28: 1.754 pasos en bosque sin ver un guanaco. Código: `NoiseLab.Tracks.cs`, `NoiseLab.Insight.cs`, y cambios en `Animals`, `Hunt`, `Near`, `Start`.

## 1. Lo que se buscó, y cómo se leyó
Cuatro búsquedas web. **Todo lo de esta tabla viene de resúmenes del buscador**: ningún artículo se abrió entero.

| Dato | Fuente | Dónde |
|---|---|---|
| Bosteaderos y revolcaderos comunales, usados por uno o varios grupos; se estudió su densidad en el suroeste de Chubut | [Revista Ecología Austral / UNNE](https://revistas.unne.edu.ar/index.php/eco/article/view/7111), [CONICET](https://core.ac.uk/download/343665468.pdf) | Argentina |
| Huella de unos 5 × 4 cm (la maqueta de la guía está desordenada: dato dudoso) | [27 huellas del desierto](https://www.produccion-animal.com.ar/fauna/Fauna_Argentina_general/27-huellas_desierto.pdf) | Argentina |
| En la Puna desértica, las vegas son la única agua libre todo el año; son críticas y peligrosas: el guanaco se fía de la vista y allí ve mal | [Cappa et al. 2014](https://ri.conicet.gov.ar/handle/11336/5274) | Argentina |
| «No necesita beber»: el agua le llega con la comida (en cautiverio) | [San Diego Zoo](https://animals.sandiegozoo.org/node/247) | zoológico |
| En el sotobosque de lenga prefiere hojas y ramillas de lenga | [Quinteros et al. 2017](https://fs.revistas.csic.es/index.php/fs/article/view/9164) | Tierra del Fuego, Argentina |
| El ramoneo de lenga es mayor en bosque explotado | [tesis, U. de Chile](https://repositorio.uchile.cl/handle/2250/188700) | Chile |
| La densidad es mayor en zonas bajas con pasto y poca nieve; usa el bosque, empujado por las ovejas | [Moraga et al., Oryx](https://www.cambridge.org/core/product/C447477077C8DA5092B0A30FAD090D47/core-reader) | Tierra del Fuego |
| La huella envejece según el suelo: en barro dura más; sol, calor y viento la borran antes | [Nature Mentor](https://nature-mentor.com/how-to-tell-if-animal-tracks-are-fresh/) | guía |
| Queja repetida en juegos: huellas que no dicen hacia dónde ni de cuándo | [foro de itch.io](https://itch.io/post/1249109) | juego |

**No encontrado:** cada cuánto bebe un guanaco silvestre, a qué distancia del agua vive, tamaño del territorio. Fuentes chilenas: solo la tesis.

## 2. Por qué no aparecían
La manada de la caza nacía una vez y se anunciaba una vez. Las demás pedían comida ≥ 0,5 y el bosque vale 0,3. Que ramonee en bosque está en la bibliografía: la regla era demasiado estricta.

## 3. Maneras comparadas
| Manera | Coste | Pega |
|---|---|---|
| Mapa de olor que se difunde (roguelikes) | cada celda, cada tic | dice «cerca», no cuenta una historia |
| Simular horas de vida antes de nacer | segundos | imposible al andar |
| **Señales sueltas en un diccionario, con su hora, y un camino pasado trazado al nacer** | solo donde hay señal | el camino pasado es verosímil, no vivido |

## 4. La regla
- **Señal:** una por celda: huella, rama mordida, bosta o revolcadero, con su hora (reloj del mundo) y hacia dónde iba. La huella dura 48 h en barro, 24 en arena, nieve o tierra, 12 en pasto y bosque, 6 en grava y nada en roca (nuestro).
- **Al nacer**, hasta 220 celdas de camino ya andado. El de la caza pasa a unos 12 m de quien camina; el de las demás viene de su agua, si la hay a menos de 95 m.
- **Se encuentra** de cerca (7 m una huella, 14 la bosta), en una celda que se ve; de noche, a la mitad.
- **Manadas:** dos de cada tres baldosas de 305 m, también en bosque. En una caza, si la más cercana está a más de 110 m, a los 4 min de los suyos pasa otra.
- **Sed:** cada 4 h del mundo (nuestro, para que se vea en una partida), por el camino más corto. Junto al río oye menos, por la regla que ya había.
- **Por qué te descubren:** todos los sentidos que contaron desde la primera sospecha, en palabras y con puntos sobre el animal. Desde ahora también se avisa si te ve uno que tú no ves: antes callaba a propósito.
- **Mirar a un guanaco:** amarillo, donde te vería; azul, donde te oiría; naranja, donde te olería, con la misma función que decide (`SensesOf`).
- **Piedra:** hasta 10 m, sin dados, como antes. De 10 a 20 m, del 70 al 30 % y solo si no sabe de ti; el juego dice el porcentaje antes de tirar.

## 5. Medido

En el editor (PC), 0.14.29. El móvil, sin medir.
- **Coste:** buscar el agua de una manada, una vez cada una: 4–8 ms (161 × 161 celdas). Vivir un segundo: 0,02 ms de mediana; el segundo más lento, 4,85 ms, en la primera prueba de la serie. La vista, 0,36 ms.
- **Mismo resultado:** los mismos dos minutos vividos dos veces dan los mismos animales y las mismas señales, con huidas incluidas (44 segundos de carrera). Empezar otra vez la misma partida da la misma manada.
- **Rastrear:** un programa que solo usa lo que se ve encontró la manada en cinco de cinco partidas de rastreo y tocó un guanaco en cuatro (62 a 136 pasos); en la costa, no en 260. Todas empiezan con una manada a 48–62 m: no mide encontrar una desde cero.
- **Otra manada:** alejándose 360 celdas, a los 2.407 s nació a 70 m; el programa dio con su rastro y tocó uno.
- **Beber:** en la partida 7 beben los cuatro.
- **Piedra:** de 2.000 sorteos, 65,7 % a 11 m (regla, 66), 49,3 a 15 (50) y 31,0 a 20 (30). Tres tiros en partida: falla, acierta, falla.

## 6. Límites
- La flecha mantenida y el toque en el planeta se probaron por dentro, no con un dedo.
- Sin caza, una partida de 313 m no encontró ninguna señal: ahí las manadas son solo las de las baldosas.
- Las señales no sobreviven al cerrar la partida; a más de 512 celdas se olvidan si pasan de 4.000.
- Solo dejan rastro los guanacos. `Sign` lleva la manada y la clase: para el puma faltan sus clases y sus textos.
