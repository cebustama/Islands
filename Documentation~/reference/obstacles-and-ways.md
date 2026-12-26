# Obstacles and ways through

Reference, not authority. The code is `Samples/0.1.0-preview/NoiseLab/`, read on 2026-12-24 (0.14.34) and not played for this. Accepted by Claudio the same day, from the capture of Warren Spector's *Deus Ex* postmortem (`mundo-islas/ideas/2026-12-capturas.md`, «Tres puertas»). No code comes with it.

## How to use it

Before an obstacle is built, write its row. A cell holds the **rule** that lets one through that way, not a wish. Three ways is a **question**, not a quota: an obstacle with one good way can be right, if that is on purpose.

- `—` the way makes no sense here.
- **gap** it would make sense, and no rule does it.
- *design* written, not built.

## The table

| Obstacle | Force | Stealth | Go round or wait | Tool | Word |
| --- | --- | --- | --- | --- | --- |
| **Deep river** | Swim: from 1.2 m, or where depth × speed passes 0.8 m²/s; 0.4 m/s, and the current carries one (`StepRule`). It empties the strength (`BodyRule.SwimEffort`); with none left, one drowns | — | Walk the bank to a ford: under those limits one wades | A stick in the hand takes 15 % off the effort of **wading** (`StaffSaves`), not of swimming. **Gap:** nothing yet to cross on; the raft is in the queue | — |
| **Cold night** | Keep going: effort warms (`EffortGives`, 2 °C felt a MET), and tires | — | Rock stops 0.8 of the wind and a crown 0.5 (`PlaceRule`); sit until sunrise (`NoiseLab.Rest`) | A fire: three sticks, two on an old hearth; it warms and dries (`NoiseLab.Wood`). The torch gives no heat | — |
| **Guanaco** (to touch it) | Strike it when beside it, then touch it (`Strike`, `NoiseLab.Equip`) | Sneak, with the wind in one's face and cover between (`SenseRule`) | Wait by its dung heap, or at a hunter's blind near the water (`places-catalog.md`) | A stone: sure under 10 m if it does not know of one, under 6 m if it does; 70 to 30 % up to 20 m; never one that runs (`Throw`) | — |
| **Puma** (*design*) | *Stand one's ground and look bigger: less each time* | **Gap:** the design begins with it already near; nothing says how not to be noticed | *Walk backwards, facing it: twice the time* | *A stone; or stay by a fire, whose light it does not enter* | — |

The puma's row is from `research/2026-12-22-roguelike-combat.md`, «El puma».

**The column «Word» is empty on purpose.** It waits for people. The research on combat already says why: with no social layer, talking would be a button.

## What it shows

1. **Water and cold have no stealth, and that is right.** They do not perceive. It is not a gap.
2. **The river is the poorest in tools.** Once it is deep, a stick does nothing. The trunk that floats and the raft, both already asked for by Claudio, fill that cell.
3. **Fire does one thing to the cold and another to the guanaco.** To animals it is only light by which they see one (`LightAt`, `NoiseLab.Animals`). The puma would be the first to mind the fire itself. Who acts on whom, whole: `systems-matrix.md`.
4. **The puma needs a way before the meeting.** Its senses could be the guanaco's, with other numbers. To decide when it is built.

## To check when playing

Which cells one really uses. The notes of a game already say part of it: `stone`, `strike`, `fire`, `found place`. A cell nobody uses in several games is either hidden or worse than its neighbour.
