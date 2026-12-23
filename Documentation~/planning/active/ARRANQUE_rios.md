# Arranque: ríos, siguiente tanda

Se abre con «sigamos con los ríos». Escrito el 2026-12-23, tras cerrar R1 y R2 (gargantas, rápidos, pozas y contracorriente, NoiseLab 0.14.19).

1. `git status` en Islands: si otra sesión tiene cambios en `Samples/.../NoiseLab`, esperar.
2. Las respuestas de «El río se cierra» (https://claude.ai/artifact/SXSvnjePw8jj3ZZcReTyaC) ya están leídas (23-dic): garganta, agua blanca y fuerza del rápido, ME GUSTA; las dos propuestas, ACEPTAR. No volver a preguntarlas.
3. Leer `research/2026-12-23-river-reach.md` §5 y §9, y `Hydrology_Module_Design.md` §7d. **La investigación y el diseño de R2b ya están hechos (23-dic, sin código): `research/2026-12-23-river-legible.md`; se programa desde ahí.**

## Primero: que el agua se lea (R2b)

Aceptado por Claudio el 23-dic, o pedido en sus comentarios:

| Pieza | Qué dijo | Qué hay hoy | Qué se haría (propuesta del agente) |
| --- | --- | --- | --- |
| **Contracorriente que se note** | ACEPTAR | Constante `EddyBack` en `NarrowRule`: −0,17 del chorro en la orilla | Mando con el doble (−0,34) por defecto. La cuenta que conserva el agua ya admite otro valor; repetir `eddy.py` con él |
| **Ver la corriente** | ACEPTAR | Corriente por celda, legible solo como texto | Motas de espuma y hojas que viajan con el agua, solo en la vista |
| **Madera a la deriva** | «Podríamos agregar drift wood para ilustrar al jugador el movimiento del agua» | No existe; los troncos quedaron «para después» en D-HZ-29 | Troncos que bajan por el centro y giran en la poza: la misma pieza que las motas, en grande y con menos cantidad |
| **Rocas en el rápido** | El agua blanca «se entiende bien. Tal vez si agregamos un par de rocas» | La roca (`Boulder`) existe en la cobertura, solo en tierra | Unas pocas por rápido, sorteadas con la sal del tramo |

**Por decidir al programarlo**
- Las rocas: ¿cortan el paso al nadador, como la roca grande en tierra, o son solo dibujo? Recomendado: cortan el paso, sin desviar la corriente en la primera versión.
- Los troncos: solo dibujo al principio. Agarrarse a uno pide objetos como entidades y va con supervivencia.
- El movimiento: que dependa de la hora y del lugar, no de un estado guardado, para que mover la ventana no lo cambie. Buscar antes cómo lo hacen otros (paso de investigación) y medir el coste en PC y S22.

**Hecho cuando:** mandos a 0, mismos bits; C# = Burst; ventana movida, 0 distintas; agua por sección conservada; batería con la poza vista desde arriba y a nado, y wrapped.

## Después

R3, el vado de temporada (aceptado; números de Chile en §5 de la nota). Luego R4, islas, y R5, cañón submarino. Paredes, sin fecha.

**Pendiente de R1+R2:** build y coste en el S22; que Claudio la pruebe a mano.
**No repetir:** con anchos variables, el punto más cercano se busca en todo el tramo; por línea suelta, mover la ventana cambia píxeles.
