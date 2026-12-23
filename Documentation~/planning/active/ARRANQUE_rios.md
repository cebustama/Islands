# Arranque: ríos, siguiente tanda

Se abre con «sigamos con los ríos». Escrito el 2026-12-23, tras cerrar R2b (motas, troncos, rocas y contracorriente, NoiseLab 0.14.21).

1. `git status` en Islands: si otra sesión tiene cambios en `Samples/.../NoiseLab`, esperar.
2. Ya leídas (23-dic): las cinco de ver, ME GUSTA; las dos propuestas, ACEPTAR y hechas en la 0.14.22. Sus referencias chilenas (Petrohué, Futaleufú, Baker con el Nef), en `river-legible.md` §6b. «El agua se lee» (https://claude.ai/artifact/Sc7J1jGz5cRWUXuwZhemoF, slug `cf5b6078-fb98-43d6-853f-1d10870f6672`, colección `respuestas`).
3. Leer `research/2026-12-23-river-reach.md` §5 (números de Chile para el vado), `research/2026-12-23-river-legible.md` §5b y `Hydrology_Module_Design.md` §7d.

## Ahora: R3, el vado de temporada

Aceptado por Claudio el 23-dic. El río baja con la estación y deja pasos a pie. Falta el diseño: cuánto baja, dónde se vadea y cómo se lleva con *Date* y *Seasons*.

**Hecho cuando:** mandos a 0, mismos bits; C# = Burst; ventana movida, 0 distintas; batería con el mismo río en dos estaciones, cruzado a pie en una y a nado en la otra; y wrapped.

## Pedido el 23-dic: cuánto brilla cada río
Claudio, con los destellos de la 0.14.24: «habría que pensar qué determina qué tanto brilla un río en particular y así cubrimos múltiples niveles de brillo según el río». Le gustan entre 0,3 y 0,6: ese es el tramo central.
**Hipótesis del agente, sin investigar:** agua blanca y pendiente (más facetas), sedimento (turbia, brilla menos; el Baker y el Nef como caso), ancho y copas (cuánto cielo ve el agua) y viento. *Glints* pasaría a multiplicar lo que diga cada río. Toca investigar antes de programar; cabe en la misma tanda que R3, porque la estación cambia caudal y sedimento.

## Después

R4, islas, y R5, cañón submarino. Paredes de garganta, sin fecha.

**Pendiente de R1 a R2b:** coste en el S22; que Claudio la pruebe a mano; el 1–3 % de agua de más en la poza con el remolino doble.
**No repetir:** con anchos variables, el punto más cercano se busca en todo el tramo; por línea suelta, mover la ventana cambia píxeles.
