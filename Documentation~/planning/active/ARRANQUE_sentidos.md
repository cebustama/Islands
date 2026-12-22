# Arranque: los sentidos (vista, oído, olfato)

> **Hecho el 2026-12-22.** Resultado en [`research/2026-12-22-senses-and-behaviour.md`](../../research/2026-12-22-senses-and-behaviour.md); cuatro decisiones de Claudio por contestar en «Lo que saben de ti» (https://claude.ai/artifact/Bbq9eXvvqsFd3HUEvnoRy3).

Escrito el 2026-12-22, al cerrar la investigación de combate. Sesión de investigación y diseño, sin código. **Va justo después de telemetría y Aventura mínima** (Claudio, 22-dic) y antes de supervivencia y de «El puma», que los necesita. No cambia el foco (ALWTTT y Carrera). Se abre con «sigamos con los sentidos».

**Lo que pidió Claudio (22-dic):** «Me gustaría que al apretar el botón simplemente te diga que hay un puma cerca, no dónde está. Podría spawnear ligeramente fuera de la vista. Con sus sentidos, debería ser capaz de olerte o percibirte de algún modo. Respecto a esto, deberíamos dedicar una sesión a los sentidos: vista, oído, olfato.» Y sobre el comportamiento: «Habría que pensar cómo generalizar este tipo de reglas de comportamiento a otros animales y entidades»; «Me interesa modelar de manera emergente los comportamientos de las entidades, con reglas propias».

**Qué tiene que salir:** una nota en `Documentation~/research/` con (1) una regla por sentido, la misma para quien juega y para los animales; (2) el modelo general de comportamiento, con el puma y el guanaco escritos en él; (3) cómo se cuenta a quien juega lo que percibe y lo que no; (4) el coste, medido o estimado.

## Preguntas

1. **Vista.** Qué tapa (quila, tronco, loma, niebla, noche) y cuánto se ve a cada hora. Hoy NoiseLab no tiene línea de visión.
2. **Oído.** Qué hace ruido (hojarasca, correr, vadear, una piedra) y qué lo tapa (río, viento). ¿Un número por suelo, como el tiempo por paso?
3. **Olfato.** El rastro que queda en el suelo y el olor que lleva el viento. NoiseLab ya tiene viento y brisa: ¿bastan para que ponerse a sotavento sirva?
4. **Lo que sabe cada uno.** Dónde cree el animal que estás, cuánto le dura y qué hace cuando duda.
5. **Contarlo.** Señales para quien juega («algo se movió en la quila»), y cómo se nota que el suelo decide si te salvas. Claudio: «Se nota, pero para mí, que lo programo. Habría que ver cómo transmitirlo al jugador».

## Punto de partida (propuesta del agente, sin decidir)

- **Un animal = lo que percibe + unas pocas ganas + lo que sabe hacer.** Ganas: hambre, miedo, defender (crías, territorio), curiosidad. En cada turno gana la acción que más conviene a sus ganas. Una especie es una tabla de números, no código propio.
- La cuenta de 0 a 100 de la miniatura es el caso más simple: hambre menos miedo.
- **Prueba de que es general:** el guanaco sale de la misma regla con otros números, y puma y guanaco reaccionan entre ellos sin escribirlo.
- **Contar el suelo:** cuando el puma se agazapa, marcar las casillas a las que llegas a tiempo.

## Dónde mirar primero

- Código ya consultado para la nota de combate: *Brogue* (`Time.c`: mapa de olor que se actualiza por lo que ve el personaje; monstruos en `MONSTER_TRACKING_SCENT`; sigilo 14 o 7) y *Cataclysm: DDA* (`monmove.cpp`: siguen vista, sonido y olor; `scent_map`). Solo localizado, sin leer a fondo.
- Fichas propias: `research/Games Worldgen/Cataclysm Worldgen and Z Levels.md` (campo de visión en 3D); `mundo-islas/ideas/2026-12-12-primer-simulaciones.md` (sentidos que evolucionan); el campo de visión de `D:/Projects/Project-Islands`.
- Datos reales, Chile primero: puma, guanaco, zorro culpeo. En la sesión de combate, dos fuentes sobre guanacos y pumas dieron 403.
