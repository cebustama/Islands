# Places with a story: machines over ground that exists

Date: 2026-12-24. For NoiseLab 0.14.31 (PL-14). Asked for by Claudio: «encontrar técnicas para crear estas recetas e incorporar lugares reales capturados por el skill», «qué sinergias», and level machines in every design of a place. Catalogue and card: `../reference/places-catalog.md`. Code: `NoiseLab.Places.cs`.

## 1. What there is
| Technique | What it gives | Why not, or why |
| --- | --- | --- |
| **Machines of *Brogue*** (Walker, talk of 2018; `Architect.c` of BrogueCE) | a table of parts with relations; each with a least; whole or nothing; ten tries | **chosen**, for the relations |
| Templates by hand (rooms of *Spelunky*, prefabs) | exact looks | a plan on a grid does not fit ground of noise |
| Wave Function Collapse | local rules from a picture | no meaning at a distance («far from the entrance») |
| Agents that live and leave traces | the most believable cause | dear, and most of it is never seen; what the puma does will come with the puma |

**What changes from Brogue:** it shapes a dungeon and may dig. Here the ground stays as it is and a place is only accepted where it fits. So it lies over the cells, and the tiles, the Door and the maps do not change. The map is open: without a call from afar nobody finds it, so **a signal is part of the recipe**.

## 2. Numbers and cases
| Fact | Used for | Read as |
| --- | --- | --- |
| Fireflies of Chile: 20 species of 5 genera, one of them *Pyractonema* (thesis, U. de Chile, 2025) | that they are here; wetland and lagoon | summary of a search. Habitat and season by species: **not found** |
| Hunting blinds of stone in the Puna de Atacama (Moreno; Moreno and Revuelta, Tebenquiche Chico) | half a ring facing where they drink | summary |
| Guanacos dung in the same heaps, both sexes (Marino 2018) | dung heap with its herd near | summary |
| 433 kill sites: pumas leave more carrion where condors take it (Elbroch); 94 % of 102 fresh camelid carcasses in the high Andes were of puma | puma's kill, condors as signal | summary |
| Many guanacos dead together by water in hard winters, Lago Cardiel (Belardi and Rindel; Borrero) | 3 to 6 skeletons by the water | summary |
| Frogs go quiet when something moves near (midwife toad, túngara) | the hush | summary; **nothing found for Chilean frogs** |

Ours, with no source: distances of signals (130, 90, 60 m), times of the hush, one in so many tiles, 60 min for a fire of three sticks.

## 3. The choice, and its cost
- A tile of 305 m is tried once, when the window first touches it. Everything is inside it, so the result does not depend on its neighbours, the tide, the season or the order.
- Distance to water: two passes over 256 × 256 bytes. Expected 5 to 20 ms on the PC, once a tile, on the main thread; perhaps five times that on the S22. If it is felt there: a Burst job.
- Lights and condors have no state but who was startled: they are a function of the clock, as the glints of the moon.

## 4. The eight, and what they join
See the table of the catalogue. The two that change a hunt most: the **lagoon** (the lights go out where something passes: an alarm that one reads and that gives one away; the frogs cover the steps) and the **dung heap** (its herd is born near it: a place to wait).

## 5. Feedback of 0.14.30, done in the same version
- **The «teleport»** was a step of one's own lasting several ticks of theirs: it saw, called and ran within it, and the picture only had the end. The rules are the same; now it is seen going (`NoiseLab.Slide.cs`), and so is what is thrown.
- **The tap on «Recoger»**: the chip went away with the first tap and the second fell on the ground. A tap must begin on the ground, and the zone of a chip stays shut 0.9 s.
- **Mirar** gives words; the areas are drawn only with «Ver sentidos». They go away 5 s after losing the animal.
- Pebbles on gravel; tracks that fade; driftwood that strands; bag; *Arrojar* with its choice; campfire; swimming puts the torch out; wind and data; mixed view.
- **Fire that spreads** (a lit torch on a dry shrub) is a session of its own: it needs dryness, wind and what burns by biome.

## 6. How each source was read
| Source | Access |
| --- | --- |
| Talk «Procedural level design in Brogue and beyond» (https://youtu.be/Uo9-IcHhq_w) | automatic captions read whole; 19 frames looked at |
| BrogueCE, `Architect.c`, `GlobalsBrogue.c`, `Rogue.h` | original, the parts on blueprints |
| All of section 2 | **summaries of a search; no original was opened** |
| Places of the captures | notes of Claudio's projects |

## 7. Measured
On the PC, 0.14.31, 24-Dec, editor.
| What | Result |
| --- | --- |
| Making the places of a tile | 10.3 ms mean, 12.0 the slowest, once a tile |
| Made twice | 0 differ; 0 parts out of their table |
| Found by the battery, over the whole planet | the eight; a winter after 132 tiles, an old hearth after 328 |
| Soaked at 34 °C, night of 5 °C, by a fire | dry in 52 min, 36.5 °C in 110; without it, dry in 148 and never warm |

A first count (14 starts, 25 tiles each) gave a puma's kill in one of three tiles and almost no lagoon, winter or giants: kills were made rarer, and fireflies also live in marsh. **Not counted again after that. Not measured on the S22.**
