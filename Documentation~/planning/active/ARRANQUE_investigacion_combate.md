# Arranque: investigación de combate en roguelikes

> **Cerrado el 2026-12-22.** Resultado y decisiones en [`research/2026-12-22-roguelike-combat.md`](../../research/2026-12-22-roguelike-combat.md). Lo que sigue: [`ARRANQUE_sentidos.md`](ARRANQUE_sentidos.md), antes de programar «El puma».

Escrito el 2026-12-22, tras el wrapped «Los dos azares». Sesión de lectura, sin código. No cambia el foco (ALWTTT y Carrera).

**Por qué aquí (Claudio, 22-dic):** las mecánicas se prueban en NoiseLab. Lo que se valide pasa como diseño a `mundo-islas` (D18 en su `PLAN.md`).

**Lo que pidió Claudio:** «habría que hacer una investigación más exhaustiva sobre combat design en roguelikes, tal vez no es necesario diseñar desde cero y hay problemas ya resueltos» y «requerimos una sesión de investigación. Me gusta mucho el gameplay de Tangledeep, por ejemplo».

**Qué tiene que salir:** una tabla «problema · cómo lo resolvió cada juego · qué tomamos», D17 («el mundo sorprende, el combate no miente»; `mundo-islas/PLAN.md`) confirmada, corregida o descartada, y **una primera prueba pequeña de combate para NoiseLab**, propuesta y sin programar. La nota va a `Documentation~/research/`.

## Preguntas

1. **Acertar o no.** Quién tira para acertar, quién no, y qué puso en su lugar.
2. **Qué se anuncia** antes de que actúe el enemigo, y cómo se enseña.
3. **Por qué moverse importa.** Qué evita que el combate sea chocar y pegar hasta que uno cae.
4. **El tiempo.** Turnos iguales o velocidades; qué cuesta un paso en terreno difícil (`NoiseLab.StepRule.cs` ya da segundos por paso, y el cansancio ya gasta energía).
5. **Terreno abierto.** Casi todos son mazmorras con pasillos. Qué cambia en un paisaje, y quién lo ha hecho.
6. **No pelear.** Huir, esconderse, negociar o intimidar como salidas de verdad. Pesa más aquí, por el tema del juego.
7. **Aprender al morir** y qué se conserva.

## Juegos

- **Tangledeep**, primero. Qué le gusta a Claudio de él, preguntado al empezar: es el dato que falta.
- Brogue, Caves of Qud, Cataclysm: DDA y UnReal World ya tienen ficha, pero no de combate: [`mundo-islas/ideas/2026-12-21-referencias-roguelike-y-ruta.md`](../../../../mundo-islas/ideas/2026-12-21-referencias-roguelike-y-ruta.md).
- Candidatos del agente, por comprobar: Into the Breach, Shattered Pixel Dungeon, DCSS, Cogmind, Jupiter Hell, Hoplite.

## Material propio

- Código fuente del roguelike: `D:/Projects/Project-Islands/Assets/Scripts/Entity/Action.cs:151` (no tira para acertar: poder menos defensa).
- Marco PCG, preguntas 2 y 3: `D:/Projects/_comun/capturas/marco-pcg.md`. Antes de buscar fuera, `/buscar-referencias --all`.
