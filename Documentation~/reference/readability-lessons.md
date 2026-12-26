# Lo que se ve y lo que se entiende: problemas, soluciones y aprendizajes

Fichas de soluciones que Claudio ha probado con el dedo y que pueden servir en otra parte del juego o en otro proyecto. Empezadas a petición suya el 2026-12-26: «vamos a registrar el problema/solución y aprendizaje por si nos sirve en el futuro». Consultar antes de diseñar cómo se muestra algo que no se ve a simple vista. No es autoridad sobre reglas: esas están en el código y en los SSoT.

Cada ficha: **problema** (con sus palabras), **por qué pasaba**, **solución**, **aprendizaje**, **dónde más sirve** y **estado**.

## 1. Mostrar el relieve visto desde arriba
- **Problema (0.14.36):** «Cuesta entender dónde está empinada y en qué dirección, y por lo tanto me es imposible subir "manualmente"».
- **Por qué pasaba:** un solo signo decía «empinado», igual en todas direcciones. Contaba una propiedad del suelo, y la pregunta de quien juega es otra: *¿puedo ir por ahí?*
- **Solución (0.14.37), en cuatro capas, de la más discreta a la más completa:**
  1. **Curvas de nivel** negras cada 1,2 m, que ya estaban: la forma general.
  2. **Puntas que miran cuesta abajo**, una o dos según lo empinado, en una celda de cada dos. Dirección y fuerza en un solo signo. Lo llano queda limpio.
  3. **La respuesta exacta, junto al jugador:** los lados del marco y las flechas de la cruceta en rojo por donde se resbala.
  4. **Vista «Relieve»**, opcional: el suelo teñido por clases de pendiente (llano sin color, ocre, naranja, rojo).
- **Veredicto:** «Excelente, está muy bien! Me parece una forma muy elegante de mostrar el relieve desde esta perspectiva».
- **Aprendizaje:**
  - Responder a la decisión («por aquí resbalas») y no solo describir el terreno.
  - Un signo con dirección vale más que otro color.
  - El detalle, cerca; el panorama, a petición. Marcar menos celdas se lee mejor: con todas marcadas era ruido.
  - El color rojo se guarda para un solo significado: *por aquí no*.
  - Los mapas ya lo resolvieron: hachuras de Lehmann (1799), por la línea de máxima pendiente y con lo llano en blanco. Fuentes en `../research/2026-12-26-reading-a-slope.md`.
- **Dónde más sirve:** corriente de los ríos (por dónde te lleva y qué vado aguanta), viento y olor, ruido, calor del fuego, y a :4 y :8 cuando se vea de más lejos.
- **Estado:** probado por Claudio en el S22.

## 2. Que un movimiento forzado no parezca un salto
- **Problema (0.14.37):** «Sigue pareciendo que se teletransporta a otra celda antes de "caer", el rastro aparece antes que se mueva».
- **Por qué pasaba:** la regla calculaba el final de golpe y luego se *representaba* la caída encima. La cámara iba directa al final, el surco se pintaba entero y la figura llegaba después. Tres relojes distintos para un solo hecho. En el vídeo se ve en un mismo fotograma.
- **Solución (0.14.38):** la caída **es** una serie de pasos de verdad. Se pisa la celda que falla y se baja de una en una; en cada una se mueven a la vez el caminante, la cámara, el tiempo del mundo y el surco. Nada se dibuja antes de que ocurra.
- **Aprendizaje:**
  - Si la animación y la regla se calculan por separado, se acaban contradiciendo. Mejor hacer la regla en pasos que adornar un resultado.
  - Lo que mueve al jugador sin su permiso tiene que usar el mismo movimiento que él ya conoce.
  - Un vídeo mirado fotograma a fotograma encuentra en un minuto lo que las capturas sueltas no enseñan: mis capturas mostraban la figura y el surco, y no vi que la cámara saltaba.
- **Dónde más sirve:** el río que te arrastra (hoy se calcula de golpe), piedras que ruedan, un empujón de un animal.
- **Estado:** probado por Claudio en el S22 el 26-dic: «la caída en sí está genial».

## 3. Una regla justa puede dar un resultado absurdo
- **Problema:** la regla pedida, «se resbala hasta una celda en que no resbalaría», daba caídas de 68 a 183 celdas (80 a 220 m) en seis laderas medidas.
- **Por qué pasaba:** las laderas del generador son muy parejas: si una celda resbala, casi todas las de abajo también.
- **Solución (0.14.38):** se conserva la regla y se añade algo del mundo que frena: una planta, una roca o un tronco. La caída típica queda en 6–13 celdas.
- **Aprendizaje:** medir la regla en terreno de verdad antes de darla por buena, y corregir con algo que se vea en el suelo antes que con un tope escondido. Así el arbusto pasa a ser información: *por aquí caería menos*.
- **Estado:** probado por Claudio en el S22 el 26-dic: «la caída en sí está genial».

## 4. Una cosa pequeña que se mueve entre cosas iguales
- **Problema (0.14.39, visto en las capturas, no por Claudio):** la piedra que rueda se confundía con las piedras del suelo.
- **Por qué pasaba:** mismo dibujo, mismo tamaño y mismo color que una docena de cosas quietas.
- **Solución:** la que rueda es la mitad más grande y deja siete celdas de polvo que se apaga.
- **Aprendizaje:** el movimiento no basta para que se vea algo; lo que se mueve lleva una huella que dice de dónde viene y hacia dónde va.
- **Lo que dijo (0.14.41, S22):** «son demasiadas y muy seguidas. Reducir a la mitad al menos y que sea un poco irregular».
- **Aprendizaje 2:** cerrar el hueco no pide el mismo ritmo que la huella. Una señal que se ve de más lejos se pone más separada, y a mano: ni a distancias iguales ni en línea.
- **Estado:** rehecho en la 0.14.42; probado, bien (S22, 26-dic).

## 5. Lo que parece una cosa tiene que serlo
- **Problema (Claudio, 0.14.39):** «no puedo interactuar con las rocas ni levantarlas».
- **Por qué pasaba:** había rocas que se levantan y otras que son terreno. Las del terreno eran las más visibles y no contestaban; el agente había probado solo con las suyas, puestas a mano.
- **Solución (0.14.40):** las del terreno también se levantan, y las que no, dicen por qué.
- **Aprendizaje (aprobada la solución por Claudio, 26-dic):** quien juega no distingue capas del código, distingue formas. Y una prueba de una mecánica debe partir de lo que se encuentra andando, no de un objeto colocado.
- **Estado:** «perfecto, arreglado» (S22, 26-dic).

## 6. Una señal que falta justo donde haría falta
- **Problema (0.14.41, visto al medir, no por Claudio):** el rastro de huellas tenía huecos de hasta 270 celdas; en 4 de 16 tramos no había ninguna.
- **Por qué pasaba:** la regla era cierta (en la roca no quedan huellas), pero el jugador se quedaba sin nada que leer en las laderas, que es donde más se duda.
- **Solución:** donde el suelo no guarda una huella, la misma persona deja otra cosa: unas piedras apiladas.
- **Aprendizaje:** al poner una señal, medir en qué suelos desaparece y qué haría allí quien la deja. El hueco más largo dice más que el número de señales.
- **Estado:** probado, bien (0.14.42, S22, 26-dic).

## 7. Lo que se cuenta, con la cosa delante
- **Problema (Claudio, 0.14.42):** la frase de un lugar salía a diez celdas, antes de saber de qué hablaba.
- **Por qué pasaba:** una sola distancia para todos los lugares, sin mirar el zoom.
- **Solución (0.14.43):** cada lugar tiene su radio, más corto cuanto más pequeño es, y solo cuenta si está dentro de lo que se ve.
- **Aprendizaje:** un texto que explica una cosa espera a que la cosa esté a la vista. La distancia la pone el tamaño del objeto, no el texto.
- **Estado:** probado, bien (0.14.43, S22, 26-dic).

## 8. En la penumbra se oscurece, no se borra
- **Problema (Claudio, 0.14.42):** la gravilla de detrás desaparecía al andar.
- **Por qué pasaba:** el dibujo se saltaba las celdas oscuras en vez de oscurecerlas, y el borde saltaba con cada paso.
- **Solución (0.14.43):** se oscurece en la misma proporción que el suelo.
- **Aprendizaje:** lo que forma parte del suelo sigue la luz del suelo. Un corte a partir de un umbral se nota mucho más que un cambio gradual.
- **Estado:** probado, bien (0.14.43, S22, 26-dic).
